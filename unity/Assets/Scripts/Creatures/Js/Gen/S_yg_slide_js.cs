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
        static double H830(double px_831) { return (px_831 / 52D); }
        // eo (yg-slide.js:663), called directly
        static double H2234(double x_2167) { return (1D - ((1D - x_2167) * (1D - x_2167))); }
        // SMf (yg-slide.js:117), called directly
        static double H3251(double x_3192) { x_3192 = Max(0D, Min(1D, x_3192)); return ((x_3192 * x_3192) * (3D - (2D * x_3192))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1312);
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
MC[] _mc3734 = _mc;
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
HW_28 = 124D;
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
LANES_39 = Arr(((V)((-0.6))), ((V)(0D)), ((V)(0.6)));
KV_40 = 10D;
VMAX_41 = 135D;
DEC_42 = 5D;
LMAX_43 = 0.6;
RW_44 = ((0.2 * 80D) / HW_28);
CS_45 = 480D;
LEN_46 = 22800D;
RS_47 = (LEN_46 - 370D);
RH_48 = 40D;
SH_49 = 56D;
WH_50 = 40D;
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
a_290 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(((-HW_28) * 0.86))), ((V)(9D)));
b_291 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((HW_28 * 0.86))), ((V)(9D)));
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
w_374 = (0.88 * HW_28);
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
InvokeC(YG_16, "add", ref _mc3734[496], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_66).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[19], _ln[19], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[20], _ln[20], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[21], _ln[21], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[22], _ln[22], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self575, int _argc576, V ctx_582, V _a579, V _a580, V _a581, V[] _rest577) => {
MC[] _mc3500 = _mc;
IC[] _ic3168 = _ic;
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
V gFront_605 = default;
V gNear_606 = default;
V gEndF_607 = default;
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
V C0_653 = default;
V C1_654 = default;
V RIDE0_655 = default;
V RIDE1_656 = default;
double Z0_657 = 0;
V tNow_658 = default;
V friends_659 = default;
V pool_660 = default;
V dive_661 = default;
V WINGED_662 = default;
V HUP_663 = default;
V st_664 = default;
V scr_665 = default;
V pad_666 = default;
V padOn_667 = default;
V lane_668 = default;
V reset_669 = default;
V drag_670 = default;
V api_671 = default;
V botSteer_672 = default;
V hits_673 = default;
V launch_674 = default;
V transition_675 = default;
V AC2_676 = default;
V NOAC_677 = default;
V snd_678 = default;
V beep_679 = default;
V diveScene_680 = default;
V poolScene_681 = default;
V camera_682 = default;
V place_683 = default;
V hud__684 = default;
if (_self575.IsNullish) _self575 = GlobalV;
sortIn_616 = Fn((V _self685, int _argc686, V o_692, V fr_693, V _a690, V _a691, V[] _rest687) => {
MC[] _mc699 = _mc;
IC[] _ic697 = _ic;
V par_694 = default;
V @ref_695 = default;
if (_self685.IsNullish) _self685 = GlobalV;
par_694 = (Truthy(fr_693) ? gFront_605 : gBack_601);
@ref_695 = V.Null;
{
V c_696 = default;
c_696 = GetC(par_694, "firstChild", ref _ic697[31]);
while (true) {
if (!(Truthy(c_696))) break;
if (Gt(GetC(c_696, "_d", ref _ic697[32]), GetC(o_692, "d", ref _ic697[33]))) {
@ref_695 = c_696;
break;
}
c_696 = GetC(c_696, "nextSibling", ref _ic697[34]);
}
}
SetC(GetC(o_692, "el", ref _ic697[36]), "_d", GetC(o_692, "d", ref _ic697[35]), ref _ic697[37]);
InvokeC(par_694, "insertBefore", ref _mc699[19], GetC(o_692, "el", ref _ic697[38]), @ref_695);
SetC(o_692, "fr", fr_693, ref _ic697[39]);
return default;
}, 2, "sortIn", false);
addStand_617 = Fn((V _self700, int _argc701, V html_707, V s_708, V l_709, V h_710, V[] _rest702) => {
MC[] _mc715 = _mc;
IC[] _ic714 = _ic;
V el_711 = default;
V o_712 = default;
if (_self700.IsNullish) _self700 = GlobalV;
el_711 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[23], _ln[23], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_708, l_709, (h_710 is var _t713 && Truthy(_t713) ? _t713 : ((V)(0D)))))).S(")").End()))));
SetC(el_711, "innerHTML", html_707, ref _ic714[40]);
o_712 = Lit(ref _sh[24], _ln[24], el_711, CallT(Wp_29, V.Undef, s_708, l_709, ((V)(0D))).Get(1), V.Null);
PushC(stands_614, ref _mc715[20], o_712);
Call(sortIn_616, V.Undef, o_712, (Gt(GetC(o_712, "d", ref _ic714[41]), riderD_615) ? V.True : V.False));
return o_712;
return default;
}, 4, "addStand", false);
dropStand_618 = Fn((V _self716, int _argc717, V o_723, V _a720, V _a721, V _a722, V[] _rest718) => {
MC[] _mc726 = _mc;
IC[] _ic725 = _ic;
V i_724 = default;
if (_self716.IsNullish) _self716 = GlobalV;
InvokeC(GetC(o_723, "el", ref _ic725[42]), "remove", ref _mc726[21]);
i_724 = InvokeC(stands_614, "indexOf", ref _mc726[22], o_723);
if (GeN(i_724, 0D)) {
InvokeC(stands_614, "splice", ref _mc726[23], i_724, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_625 = Fn((V _self727, int _argc728, V a_734, V b_735, V _a732, V _a733, V[] _rest729) => {
MC[] _mc750 = _mc;
IC[] _ic739 = _ic;
V L_736 = default;
JsStrBuf d_737 = null;
V R_738 = default;
if (_self727.IsNullish) _self727 = GlobalV;
L_736 = GetK(LOOK_65, look_587);
d_737 = new JsStrBuf("");
if (Le(b_735, a_734)) {
return ((V)(d_737.Str));
}
if (Truthy(GetC(L_736, "bands", ref _ic739[43]))) {
V n_740 = default;
n_740 = GetLen(GetC(L_736, "bands", ref _ic739[44]));
InvokeC(GetC(L_736, "bands", ref _ic739[45]), "forEach", ref _mc750[24], Fn((V _arrowThis749, int _argc741, V c_747, V i_748, V _a745, V _a746, V[] _rest742) => {
d_737.S("<path d=\"").V(Call(qh_623, V.Undef, a_734, b_735, ((V)(((-1D) + ((2D * ToNum(i_748)) / ToNum(n_740))))), ((V)(((-1D) + ((2D * ToNum(Add(i_748, ((V)(1D))))) / ToNum(n_740))))), ((V)(0D)))).S("\" fill=\"").V(c_747).S("\" stroke=\"").V(c_747).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_751 = 0;
s_751 = (System.Math.Floor((ToNum(a_734) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_751)), b_735))) break;
double x0_753 = 0;
double x1_754 = 0;
x0_753 = Max(s_751, ToNum(a_734));
x1_754 = Min((s_751 + 36D), ToNum(b_735));
d_737.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_753)), ((V)(x1_754)), ((V)((-1D))), ((V)(1D)), Call(HS_61, V.Undef, ((V)(x0_753))), Call(HS_61, V.Undef, ((V)(x1_754))))).S("\" fill=\"").V(GetIdx(GetC(L_736, "planks", ref _ic739[46]), ((double)(ToInt32(Round((s_751 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_736, "seam", ref _ic739[47])).S("\" stroke-width=\"1\"/>");
s_751 = (s_751 + 36D);
}
}
}
{
foreach (V _k755 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_756 = default;
lb_756 = _k755;
{
double s_757 = 0;
s_757 = (System.Math.Floor((ToNum(a_734) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_757)), b_735))) break;
double x0_759 = 0;
double x1_760 = 0;
x0_759 = Max(s_757, ToNum(a_734));
x1_760 = Min((s_757 + 42D), ToNum(b_735));
if ((x1_760 > x0_759)) {
d_737.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_759)), ((V)(x1_760)), ((V)((ToNum(lb_756) - 0.04))), Add(lb_756, ((V)(0.04))), Call(HS_61, V.Undef, ((V)(x0_759))), Call(HS_61, V.Undef, ((V)(x1_760))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_736, "lane", ref _ic739[48]) is var _t761 && Truthy(_t761) ? _t761 : ((V)(1D)))).S("\"/>");
}
s_757 = (s_757 + 70D);
}
}
}
}
{
foreach (V _k762 in new JsIter(LANES_39)) {
V lc_763 = default;
lc_763 = _k762;
{
double s_764 = 0;
s_764 = ((System.Math.Ceiling((ToNum(a_734) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_764 + 30D))), b_735))) break;
d_737.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_764)), ((V)((ToNum(lc_763) - 0.22))), Call(HS_61, V.Undef, ((V)(s_764)))), Call(Wp_29, V.Undef, ((V)((s_764 + 22D))), lc_763, Call(HS_61, V.Undef, ((V)((s_764 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_764)), Add(lc_763, ((V)(0.22))), Call(HS_61, V.Undef, ((V)(s_764)))), Call(Wp_29, V.Undef, ((V)((s_764 - 12D))), Add(lc_763, ((V)(0.22))), Call(HS_61, V.Undef, ((V)((s_764 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_764 + 10D))), lc_763, Call(HS_61, V.Undef, ((V)((s_764 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_764 - 12D))), ((V)((ToNum(lc_763) - 0.22))), Call(HS_61, V.Undef, ((V)((s_764 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_736, "arrow", ref _ic739[49]) is var _t766 && Truthy(_t766) ? _t766 : ((V)(0.55)))).S("\"/>");
s_764 = (s_764 + 210D);
}
}
}
}
{
double s_767 = 0;
s_767 = (System.Math.Ceiling((ToNum(a_734) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_767)), b_735))) break;
V seam_769 = default;
seam_769 = (((s_767 % 150D) == 0D) ? V.True : V.False);
d_737.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_767)), ((V)((-1D))), Call(HS_61, V.Undef, ((V)(s_767)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_767)), ((V)(1D)), Call(HS_61, V.Undef, ((V)(s_767)))))).S("\" stroke=\"").V(GetC(L_736, "seam", ref _ic739[50])).S("\" stroke-width=\"").N((Truthy(seam_769) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_769) ? 0.75 : 0.45)).S("\"/>");
s_767 = (s_767 + 50D);
}
}
R_738 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_734)) + 7D))));
{
double k_770 = 0;
k_770 = 0D;
while (true) {
if (!((k_770 < 4D))) break;
V s_772 = default;
double l_773 = 0;
V e_774 = default;
s_772 = Add(a_734, ((V)((ToNum(Call(R_738, V.Undef)) * (ToNum(b_735) - ToNum(a_734))))));
l_773 = ((-0.8) + (ToNum(Call(R_738, V.Undef)) * 1.6));
e_774 = Add(Add(s_772, ((V)(26D))), ((V)((ToNum(Call(R_738, V.Undef)) * 20D))));
if (Lt(Add(s_772, ((V)(40D))), b_735)) {
d_737.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_772, ((V)(l_773)), Call(HS_61, V.Undef, s_772)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_774, ((V)(l_773)), Call(HS_61, V.Undef, e_774)))).S("\" stroke=\"").V(GetC(L_736, "shine", ref _ic739[51])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_770++;
}
}
return ((V)(d_737.Str));
return default;
}, 2, "surface", false);
addGround_631 = Fn((V _self775, int _argc776, V html_782, V s_783, V l_784, V _a781, V[] _rest777) => {
MC[] _mc792 = _mc;
IC[] _ic789 = _ic;
V par_785 = default;
V d_786 = default;
V el_787 = default;
V @ref_788 = default;
if (_self775.IsNullish) _self775 = GlobalV;
par_785 = (GtN(l_784, 0D) ? gLawnFar_592 : gLawnNear_608);
d_786 = CallT(Wp_29, V.Undef, s_783, l_784, ((V)(0D))).Get(1);
el_787 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_783, l_784, ((V)(0D))))).S(")").End()))));
SetC(el_787, "innerHTML", html_782, ref _ic789[52]);
SetC(el_787, "_d", d_786, ref _ic789[53]);
@ref_788 = V.Null;
{
V c_790 = default;
c_790 = GetC(par_785, "firstChild", ref _ic789[54]);
while (true) {
if (!(Truthy(c_790))) break;
if (Gt(GetC(c_790, "_d", ref _ic789[55]), d_786)) {
@ref_788 = c_790;
break;
}
c_790 = GetC(c_790, "nextSibling", ref _ic789[56]);
}
}
InvokeC(par_785, "insertBefore", ref _mc792[25], el_787, @ref_788);
return Lit(ref _sh[26], _ln[26], el_787);
return default;
}, 3, "addGround", false);
buildChunk_634 = Fn((V _self793, int _argc794, V i_800, V _a797, V _a798, V _a799, V[] _rest795) => {
MC[] _mc869 = _mc;
IC[] _ic850 = _ic;
double s0_801 = 0;
double s1_802 = 0;
V R_803 = default;
V sec_804 = default;
JsStrBuf d_805 = null;
JsStrBuf dn_806 = null;
JsStrBuf dc_807 = null;
V dcf_808 = default;
V clear_809 = default;
V gl_810 = default;
V g_811 = default;
V gn_812 = default;
V gc_813 = default;
V gcf_814 = default;
V st_815 = default;
double n_816 = 0;
if (_self793.IsNullish) _self793 = GlobalV;
s0_801 = (ToNum(i_800) * CS_45);
s1_802 = (s0_801 + CS_45);
R_803 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_800) * 37D)))));
sec_804 = Call(secAt_58, V.Undef, ((V)(s0_801)));
d_805 = JsStrBuf.Local("");
dn_806 = JsStrBuf.Local("");
dc_807 = JsStrBuf.Local("");
dcf_808 = ((V)(""));
clear_809 = Fn((V _arrowThis825, int _argc817, V s_823, V lp_824, V _a821, V _a822, V[] _rest818) => {
return ((((LtN(s_823, 60D) && GtN(s_823, (T0_54 - 170D))) && GtN(lp_824, (-170D))) && LtN(lp_824, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_826 = 0;
k_826 = 0D;
while (true) {
if (!((k_826 < 4D))) break;
double s_828 = 0;
double lp_829 = 0;
s_828 = (s0_801 + (ToNum(Call(R_803, V.Undef)) * CS_45));
lp_829 = ((k_826 > 1D) ? ((-90D) - (ToNum(Call(R_803, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_803, V.Undef)) * 380D)));
if (Truthy(Call(clear_809, V.Undef, ((V)(s_828)), ((V)(lp_829))))) {
goto _cont827;
}
d_805.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_803, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_803, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_826)), i_800))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_828)), ((V)(H830(lp_829))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_826) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont827: ;
k_826++;
}
}
{
double k_832 = 0;
k_832 = 0D;
while (true) {
if (!((k_832 < 26D))) break;
double s_834 = 0;
double lp_835 = 0;
Tup p_836 = default;
double q_837 = 0;
s_834 = (s0_801 + (ToNum(Call(R_803, V.Undef)) * CS_45));
lp_835 = ((k_832 < 11D) ? ((-75D) - (ToNum(Call(R_803, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_803, V.Undef)) * 420D)));
p_836 = CallT(Wp_29, V.Undef, ((V)(s_834)), ((V)(H830(lp_835))), ((V)(0D)));
q_837 = (0.8 + (ToNum(Call(R_803, V.Undef)) * 0.5));
if (Truthy(Call(clear_809, V.Undef, ((V)(s_834)), ((V)(lp_835))))) {
goto _cont833;
}
d_805.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_836.Get(0)) - (4D * q_837)))))).S(" ").V(Call(r2_20, V.Undef, p_836.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_837))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_837))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_837))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_837))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_837))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_837))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_837))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_837))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont833: ;
k_832++;
}
}
{
double k_838 = 0;
k_838 = 0D;
while (true) {
if (!((k_838 < 8D))) break;
double s_840 = 0;
double lp_841 = 0;
Tup p_842 = default;
V c_843 = default;
s_840 = (s0_801 + (ToNum(Call(R_803, V.Undef)) * CS_45));
lp_841 = (LtN(Call(R_803, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_803, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_803, V.Undef)) * 380D)));
p_842 = CallT(Wp_29, V.Undef, ((V)(s_840)), ((V)(H830(lp_841))), ((V)(0D)));
c_843 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_838 % 4D));
if (Truthy(Call(clear_809, V.Undef, ((V)(s_840)), ((V)(lp_841))))) {
goto _cont839;
}
{
double j_844 = 0;
j_844 = 0D;
while (true) {
if (!((j_844 < 5D))) break;
d_805.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_842.Get(0), ((V)((FdLibm.Cos((j_844 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_842.Get(1), ((V)((FdLibm.Sin((j_844 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_843).S("\"/>");
j_844++;
}
}
_cont839: ;
k_838++;
}
}
if (SEqS(sec_804, "farm")) {
{
double k_846 = 0;
k_846 = 0D;
while (true) {
if (!((k_846 < 2D))) break;
double s_848 = 0;
double lp_849 = 0;
s_848 = (s0_801 + (ToNum(Call(R_803, V.Undef)) * CS_45));
lp_849 = (120D + (ToNum(Call(R_803, V.Undef)) * 200D));
d_805.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_846)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_848)), ((V)(H830(lp_849))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_846++;
}
}
}
if (((s0_801 < RS_47) && (s1_802 > SD0_55))) {
d_805.V(Call(shadow_628, V.Undef, ((V)(Max(s0_801, SD0_55))), ((V)(Min(s1_802, RS_47)))));
}
gl_810 = Call(ins_632, V.Undef, gLawn_591, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_800);
SetC(gl_810, "innerHTML", ((V)(d_805.Str)), ref _ic850[57]);
d_805.Set("");
if (((s0_801 < RS_47) && (s1_802 > SD0_55))) {
double a_851 = 0;
double b_852 = 0;
a_851 = Max(s0_801, SD0_55);
b_852 = Min(s1_802, RS_47);
d_805.V(Add(Call(surface_625, V.Undef, ((V)(a_851)), ((V)(b_852))), Call(farWall_629, V.Undef, ((V)(a_851)), ((V)(b_852)))));
dn_806.V(Call(nearSide_630, V.Undef, ((V)(a_851)), ((V)(b_852))));
}
g_811 = Call(ins_632, V.Undef, gGround_597, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_800);
SetC(g_811, "innerHTML", ((V)(d_805.Str)), ref _ic850[58]);
gn_812 = Call(ins_632, V.Undef, gNear_606, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_800);
SetC(gn_812, "innerHTML", ((V)(dn_806.Str)), ref _ic850[59]);
{
double k_853 = 0;
k_853 = 0D;
while (true) {
if (!((k_853 < 5D))) break;
double s_855 = 0;
V hs_856 = default;
V far_857 = default;
double l_858 = 0;
double h_859 = 0;
double q_860 = 0;
s_855 = (s0_801 + (ToNum(Call(R_803, V.Undef)) * CS_45));
hs_856 = Call(HS_61, V.Undef, ((V)(s_855)));
far_857 = (LtN(Call(R_803, V.Undef), 0.55) ? V.True : V.False);
l_858 = (Truthy(far_857) ? (1.7 + (ToNum(Call(R_803, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_803, V.Undef)) * 2.8)));
h_859 = ((ToNum(hs_856) - 70D) - (ToNum(Call(R_803, V.Undef)) * 200D));
q_860 = (0.7 + (ToNum(Call(R_803, V.Undef)) * 0.8));
if ((GtN(hs_856, 240D) && (h_859 > 60D))) {
dc_807.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_855)), ((V)(l_858)), ((V)(h_859))))).S(")\">").V(Call(cloud_633, V.Undef, ((V)(q_860)), ((V)("#d6eaf6")))).S("</g>");
}
k_853++;
}
}
Call(R_803, V.Undef);
Call(R_803, V.Undef);
Call(R_803, V.Undef);
Call(R_803, V.Undef);
Call(R_803, V.Undef);
gc_813 = Call(ins_632, V.Undef, gCloud_595, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_800);
SetC(gc_813, "innerHTML", ((V)(dc_807.Str)), ref _ic850[60]);
gcf_814 = Call(ins_632, V.Undef, gCloudF_609, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_800);
SetC(gcf_814, "innerHTML", dcf_808, ref _ic850[61]);
st_815 = Arr();
n_816 = (8D + System.Math.Floor((ToNum(Call(R_803, V.Undef)) * 4D)));
{
double k_861 = 0;
k_861 = 0D;
while (true) {
if (!((k_861 < n_816))) break;
double s_863 = 0;
V far_864 = default;
V r_865 = default;
V html_866 = default;
V lp_867 = default;
s_863 = (s0_801 + (ToNum(Call(R_803, V.Undef)) * CS_45));
far_864 = (LtN(Call(R_803, V.Undef), 0.62) ? V.True : V.False);
r_865 = Call(R_803, V.Undef);
html_866 = V.Undef;
lp_867 = V.Undef;
if (Truthy(far_864)) {
lp_867 = ((V)((95D + (ToNum(Call(R_803, V.Undef)) * 380D))));
html_866 = (SEqS(sec_804, "farm") ? (LtN(r_865, 0.6) ? Call(sunflower_76, V.Undef) : Call(tree_68, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_804, "sprinkle") ? (LtN(r_865, 0.45) ? Call(sprinkler_72, V.Undef) : (LtN(r_865, 0.7) ? Call(pinwheel_71, V.Undef, ((V)("#5cb8ff"))) : Call(tree_68, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_804, "garden") ? (LtN(r_865, 0.3) ? Call(birdhouse_73, V.Undef) : (LtN(r_865, 0.55) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_865, 0.65) && GtN(lp_867, 200D)) ? Call(shed_74, V.Undef) : Call(tree_68, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_865, 0.5) ? Call(tree_68, V.Undef, ((V)((0.8 + (ToNum(Call(R_803, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_865, 0.75) ? Call(bush_69, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_71, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_867 = ((V)(((-85D) - (ToNum(Call(R_803, V.Undef)) * 30D))));
html_866 = (LtN(r_865, 0.45) ? Call(flowers_70, V.Undef, ((V)(((ToNum(i_800) * 7D) + k_861)))) : (LtN(r_865, 0.55) ? Call(flowers_70, V.Undef, ((V)((((ToNum(i_800) * 7D) + k_861) + 3D)))) : (LtN(r_865, 0.65) ? Call(pinwheel_71, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_861 % 3D))) : ((V)("")))));
if (GeN(r_865, 0.65)) {
lp_867 = ((V)(((-140D) - (ToNum(Call(R_803, V.Undef)) * 180D))));
html_866 = (GtN(r_865, 0.9) ? Call(tree_68, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_865, 0.8) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)((SEqS(sec_804, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_865, 0.72) ? Call(fence_81, V.Undef, ((V)((84D + (Round((ToNum(Call(R_803, V.Undef)) * 3D)) * 14D))))) : Call(bed_82, V.Undef, ((V)(((ToNum(i_800) * 5D) + k_861)))))));
}
}
if (Truthy((html_866 is var _t868 && !Truthy(_t868) ? _t868 : (!(Truthy(Call(clear_809, V.Undef, ((V)(s_863)), lp_867))) ? V.True : V.False)))) {
PushC(st_815, ref _mc869[26], Call(addGround_631, V.Undef, html_866, ((V)(s_863)), ((V)(H830(ToNum(lp_867))))));
}
k_861++;
}
}
InvokeC(chunks_619, "set", ref _mc869[27], i_800, Lit(ref _sh[27], _ln[27], g_811, gn_812, gl_810, gc_813, gcf_814, st_815));
return default;
}, 1, "buildChunk", false);
dropChunk_635 = Fn((V _self870, int _argc871, V i_877, V _a874, V _a875, V _a876, V[] _rest872) => {
MC[] _mc879 = _mc;
IC[] _ic880 = _ic;
V c_878 = default;
if (_self870.IsNullish) _self870 = GlobalV;
c_878 = InvokeC(chunks_619, "get", ref _mc879[28], i_877);
if (!(Truthy(c_878))) {
return default;
}
InvokeC(GetC(c_878, "g", ref _ic880[62]), "remove", ref _mc879[29]);
InvokeC(GetC(c_878, "gn", ref _ic880[63]), "remove", ref _mc879[30]);
InvokeC(GetC(c_878, "gl", ref _ic880[64]), "remove", ref _mc879[31]);
InvokeC(GetC(c_878, "gc", ref _ic880[65]), "remove", ref _mc879[32]);
InvokeC(GetC(c_878, "gcf", ref _ic880[66]), "remove", ref _mc879[33]);
InvokeC(GetC(c_878, "st", ref _ic880[67]), "forEach", ref _mc879[34], dropStand_618);
InvokeC(chunks_619, "delete", ref _mc879[35], i_877);
return default;
}, 1, "dropChunk", false);
ensure_636 = Fn((V _self881, int _argc882, V sc_888, V z_889, V _a886, V _a887, V[] _rest883) => {
MC[] _mc893 = _mc;
double a_890 = 0;
double b_891 = 0;
if (_self881.IsNullish) _self881 = GlobalV;
a_890 = System.Math.Floor(((ToNum(sc_888) - (700D / ToNum(z_889))) / CS_45));
b_891 = System.Math.Floor((ToNum(Add(sc_888, ((V)((1300D / ToNum(z_889)))))) / CS_45));
{
foreach (V _k892 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc893[36])).V)) {
V i_894 = default;
i_894 = _k892;
if ((LtN(i_894, a_890) || GtN(i_894, b_891))) {
Call(dropChunk_635, V.Undef, i_894);
}
}
}
{
double i_895 = 0;
i_895 = a_890;
while (true) {
if (!((i_895 <= b_891))) break;
if (!(Truthy(InvokeC(chunks_619, "has", ref _mc893[37], ((V)(i_895)))))) {
Call(buildChunk_634, V.Undef, ((V)(i_895)));
}
i_895++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_637 = Fn((V _self897, int _argc898, V _a900, V _a901, V _a902, V _a903, V[] _rest899) => {
MC[] _mc946 = _mc;
IC[] _ic935 = _ic;
V L_904 = default;
JsStrBuf b_905 = null;
JsStrBuf f_906 = null;
double a_907 = 0;
double z_908 = 0;
double lN_909 = 0;
double lF_910 = 0;
double RT_911 = 0;
V bar_912 = default;
V fp_913 = default;
double N_914 = 0;
V sAt_915 = default;
JsStrBuf lip_916 = null;
V edge_917 = default;
V rev_918 = default;
V lipB_919 = default;
JsStrBuf lipF_920 = null;
V lad_921 = default;
if (_self897.IsNullish) _self897 = GlobalV;
L_904 = GetK(LOOK_65, look_587);
b_905 = new JsStrBuf("");
f_906 = JsStrBuf.Local("");
a_907 = T0_54;
z_908 = SD0_55;
lN_909 = (-1.15);
lF_910 = 1.15;
RT_911 = (HT_59 + 56D);
bar_912 = Fn((V _arrowThis930, int _argc922, V pts_928, V w_929, V _a926, V _a927, V[] _rest923) => {
MC[] _mc931 = _mc;
IC[] _ic932 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_928, "map", ref _mc931[38], P2_30), "join", ref _mc931[39], ((V)("L")))).S("\" stroke=\"").V(GetC(L_904, "postD", ref _ic932[68])).S("\" stroke-width=\"").V(Add(w_929, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_928, "map", ref _mc931[40], P2_30), "join", ref _mc931[41], ((V)("L")))).S("\" stroke=\"").V(GetC(L_904, "post", ref _ic932[69])).S("\" stroke-width=\"").V(w_929).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_905.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_907 - 14D))), ((V)((z_908 + 20D))), ((V)((lN_909 - 0.15))), ((V)((lF_910 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_621, V.Undef, L_904, ((V)(a_907)), ((V)(lF_910)), ((V)(0D)), ((V)(RT_911)), ((V)(7D)))).V(Call(post_621, V.Undef, L_904, ((V)(a_907)), ((V)(lN_909)), ((V)(0D)), ((V)(RT_911)), ((V)(7D)))).V(Call(post_621, V.Undef, L_904, ((V)(z_908)), ((V)(lF_910)), ((V)(0D)), ((V)(RT_911)), ((V)(7D))));
{
double h_933 = 0;
h_933 = 6D;
while (true) {
if (!(((h_933 + 80D) < HT_59))) break;
b_905.V(Add(Add(Add(Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lF_910)), ((V)(h_933))), Call(Wp_29, V.Undef, ((V)(z_908)), ((V)(lF_910)), ((V)((h_933 + 80D))))), ((V)(3D))), Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_908)), ((V)(lF_910)), ((V)(h_933))), Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lF_910)), ((V)((h_933 + 80D))))), ((V)(3D)))), Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lN_909)), ((V)(h_933))), Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lF_910)), ((V)((h_933 + 80D))))), ((V)(3D)))), Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lF_910)), ((V)(h_933))), Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lN_909)), ((V)((h_933 + 80D))))), ((V)(3D)))));
h_933 = (h_933 + 92D);
}
}
b_905.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_907)), ((V)(z_908)), ((V)(lN_909)), ((V)(lF_910)), ((V)(HT_59)))).S("\" fill=\"").V(GetC(L_904, "deck", ref _ic935[70])).S("\" stroke=\"").V(GetC(L_904, "postD", ref _ic935[71])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_936 = 0;
s_936 = (a_907 + 22D);
while (true) {
if (!((s_936 < (z_908 - 5D)))) break;
b_905.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_936)), ((V)(lN_909)), ((V)(HT_59))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_936)), ((V)(lF_910)), ((V)(HT_59))))).S("\" stroke=\"").V(GetC(L_904, "postD", ref _ic935[72])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_936 = (s_936 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc946[42], Fn((V _arrowThis945, int _argc938, V h_944, V _a941, V _a942, V _a943, V[] _rest939) => {
b_905.V(Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lN_909)), Add(((V)(HT_59)), h_944)), Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lF_910)), Add(((V)(HT_59)), h_944)), Call(Wp_29, V.Undef, ((V)(z_908)), ((V)(lF_910)), Add(((V)(HT_59)), h_944))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_947 = 0;
l_947 = (lN_909 + 0.38);
while (true) {
if (!((l_947 < (lF_910 - 0.1)))) break;
b_905.V(Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(l_947)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(l_947)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
l_947 = (l_947 + 0.38);
}
}
{
double s_949 = 0;
s_949 = (a_907 + 30D);
while (true) {
if (!((s_949 < (z_908 - 8D)))) break;
b_905.V(Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_949)), ((V)(lF_910)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(s_949)), ((V)(lF_910)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
s_949 = (s_949 + 30D);
}
}
b_905.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_908)), ((V)(lF_910)), ((V)((RT_911 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_908)), ((V)(lF_910)), ((V)((RT_911 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_904, "bands", ref _ic935[74])) ? GetI(GetC(L_904, "bands", ref _ic935[73]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_904, "postD", ref _ic935[75])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_907)), ((V)(lF_910)), ((V)((RT_911 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_907)), ((V)(lF_910)), ((V)((RT_911 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_904, "bands", ref _ic935[77])) ? GetI(GetC(L_904, "bands", ref _ic935[76]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_904, "postD", ref _ic935[78])).S("\" stroke-width=\"1.5\"/>");
fp_913 = Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lN_909)), ((V)(RT_911)));
b_905.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_913)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_913, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_904, "postD", ref _ic935[79])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_913, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_913, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_914 = 12D;
sAt_915 = Fn((V _arrowThis958, int _argc951, V j_957, V _a954, V _a955, V _a956, V[] _rest952) => {
return ((V)((RS_47 + (((LEN_46 - RS_47) * ToNum(j_957)) / N_914))));
}, 1, "", true);
lip_916 = new JsStrBuf("");
{
double j_959 = 0;
j_959 = 0D;
while (true) {
if (!((j_959 < N_914))) break;
V s0_961 = default;
V s1_962 = default;
V h0_963 = default;
V h1_964 = default;
s0_961 = Call(sAt_915, V.Undef, ((V)(j_959)));
s1_962 = Call(sAt_915, V.Undef, ((V)((j_959 + 1D))));
h0_963 = Call(HS_61, V.Undef, s0_961);
h1_964 = Call(HS_61, V.Undef, s1_962);
if (Truthy(GetC(L_904, "bands", ref _ic935[80]))) {
InvokeC(GetC(L_904, "bands", ref _ic935[82]), "forEach", ref _mc946[43], Fn((V _arrowThis973, int _argc965, V c_971, V i_972, V _a969, V _a970, V[] _rest966) => {
IC[] _ic975 = _ic;
V n_974 = default;
n_974 = GetLen(GetC(L_904, "bands", ref _ic975[81]));
lip_916.S("<path d=\"").V(Call(quad_33, V.Undef, s0_961, s1_962, ((V)(((-1D) + ((2D * ToNum(i_972)) / ToNum(n_974))))), ((V)(((-1D) + ((2D * ToNum(Add(i_972, ((V)(1D))))) / ToNum(n_974))))), h0_963, h1_964)).S("\" fill=\"").V(c_971).S("\" stroke=\"").V(c_971).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_916.S("<path d=\"").V(Call(quad_33, V.Undef, s0_961, s1_962, ((V)((-1D))), ((V)(1D)), h0_963, h1_964)).S("\" fill=\"").V(GetIdx(GetC(L_904, "planks", ref _ic935[83]), ((double)(ToInt32(j_959) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_904, "seam", ref _ic935[84])).S("\" stroke-width=\"1\"/>");
}
lip_916.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_961, ((V)((-1D))), h0_963))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_961, ((V)(1D)), h0_963))).S("\" stroke=\"").V(GetC(L_904, "seam", ref _ic935[85])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_959++;
}
}
edge_917 = Fn((V _arrowThis984, int _argc976, V l_982, V dh_983, V _a980, V _a981, V[] _rest977) => {
MC[] _mc988 = _mc;
V o_985 = default;
o_985 = Arr();
{
double j_986 = 0;
j_986 = 0D;
while (true) {
if (!((j_986 <= N_914))) break;
PushC(o_985, ref _mc988[44], Call(Wp_29, V.Undef, Call(sAt_915, V.Undef, ((V)(j_986))), l_982, Add(Call(HS_61, V.Undef, Call(sAt_915, V.Undef, ((V)(j_986)))), dh_983)));
j_986++;
}
}
return o_985;
return default;
}, 2, "", true);
rev_918 = Fn((V _arrowThis996, int _argc989, V q_995, V _a992, V _a993, V _a994, V[] _rest990) => {
MC[] _mc997 = _mc;
return InvokeC(InvokeC(q_995, "slice", ref _mc997[45]), "reverse", ref _mc997[46]);
}, 1, "", true);
lipB_919 = Call(shadow_628, V.Undef, ((V)(RS_47)), ((V)((LEN_46 + 10D))));
lipB_919 = ((V)(JsStrBuf.Begin().V(lipB_919).S(lip_916.Str).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_917, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc946[47], Call(rev_918, V.Undef, Call(edge_917, V.Undef, ((V)(1D)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_904, "face", ref _ic935[86])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_917, V.Undef, ((V)(1D)), ((V)(WH_50))), "concat", ref _mc946[48], Call(rev_918, V.Undef, Call(edge_917, V.Undef, ((V)(1.12)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_904, "top", ref _ic935[87])).S("\" stroke=\"").V(GetC(L_904, "side", ref _ic935[88])).S("\" stroke-width=\"1\"/>").End()));
lipF_920 = JsStrBuf.Local("");
lipF_920.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_917, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc946[49], Call(rev_918, V.Undef, Call(edge_917, V.Undef, ((V)((-1.12))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_904, "side", ref _ic935[89])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_917, V.Undef, ((V)((-1.12))), ((V)(WH_50))), "concat", ref _mc946[50], Call(rev_918, V.Undef, Call(edge_917, V.Undef, ((V)((-1D))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_904, "top", ref _ic935[90])).S("\" stroke=\"").V(GetC(L_904, "side", ref _ic935[91])).S("\" stroke-width=\"1\"/>");
lipF_920.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_904, "side", ref _ic935[92])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1D))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1D)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
SetC(gStart_596, "innerHTML", ((V)(b_905.Str)), ref _ic935[93]);
SetC(gEnd_598, "innerHTML", lipB_919, ref _ic935[94]);
SetC(gEndF_607, "innerHTML", ((V)(lipF_920.Str)), ref _ic935[95]);
f_906.V(Add(Call(post_621, V.Undef, L_904, ((V)(a_907)), ((V)(lN_909)), ((V)(0D)), ((V)(RT_911)), ((V)(7D))), Call(post_621, V.Undef, L_904, ((V)(z_908)), ((V)(lN_909)), ((V)(0D)), ((V)(RT_911)), ((V)(7D)))));
lad_921 = FnTup((V _arrowThis1005, int _argc998, V s_1004, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
return new Tup(Call(Wp_29, V.Undef, s_1004, ((V)((lN_909 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1004, ((V)(lN_909)), ((V)((HT_59 + 18D)))));
}, 1, "", true);
f_906.V(Add(Call(bar_912, V.Undef, Call(lad_921, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_912, V.Undef, Call(lad_921, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1006 = 0;
h_1006 = 6D;
while (true) {
if (!(((h_1006 + 80D) < HT_59))) break;
f_906.V(Add(Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lN_909)), ((V)(h_1006))), Call(Wp_29, V.Undef, ((V)(z_908)), ((V)(lN_909)), ((V)((h_1006 + 80D))))), ((V)(3D))), Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_908)), ((V)(lN_909)), ((V)(h_1006))), Call(Wp_29, V.Undef, ((V)(a_907)), ((V)(lN_909)), ((V)((h_1006 + 80D))))), ((V)(3D)))));
h_1006 = (h_1006 + 92D);
}
}
{
double k_1008 = 0;
k_1008 = 1D;
while (true) {
if (!((k_1008 <= 38D))) break;
double h_1010 = 0;
double l_1011 = 0;
h_1010 = ((k_1008 * HT_59) / 39D);
l_1011 = ((lN_909 - 1D) + ((1D * h_1010) / (HT_59 + 18D)));
f_906.V(Call(bar_912, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1011)), ((V)(h_1010))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1011)), ((V)(h_1010)))), ((V)(3D))));
k_1008++;
}
}
SetC(gStartF_604, "innerHTML", ((V)(f_906.Str)), ref _ic935[96]);
return default;
}, 0, "buildStatic", false);
gen_641 = Fn((V _self1012, int _argc1013, V seed_1019, V _a1016, V _a1017, V _a1018, V[] _rest1014) => {
MC[] _mc1077 = _mc;
V R_1020 = default;
V @out_1021 = default;
V SW_1022 = default;
V OUT_1023 = default;
double sw_1024 = 0;
V add_1025 = default;
V LN_1026 = default;
double s_1027 = 0;
double GAP_1028 = 0;
V res_1029 = default;
V rowS_1030 = default;
double sh_1031 = 0;
if (_self1012.IsNullish) _self1012 = GlobalV;
R_1020 = Call(rnd_37, V.Undef, seed_1019);
@out_1021 = Arr();
SW_1022 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1023 = Lit(ref _sh[28], _ln[28], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1024 = 0D;
add_1025 = Fn((V _arrowThis1041, int _argc1032, V t_1038, V s_1039, V l_1040, V _a1037, V[] _rest1033) => {
MC[] _mc1042 = _mc;
if (Truthy(GetK(OUT_1023, t_1038))) {
t_1038 = GetIdx(SW_1022, (sw_1024++ % 3D));
}
PushC(@out_1021, ref _mc1042[51], Object_assign(Lit(ref _sh[29], _ln[29], t_1038, s_1039, l_1040, ((V)(0D))), GetK(DEF_64, t_1038)));
return default;
}, 3, "", true);
LN_1026 = LANES_39;
s_1027 = 740D;
while ((s_1027 < (RS_47 - 600D))) {
V sec_1043 = default;
V r_1044 = default;
double ai_1045 = 0;
V A_1046 = default;
V B_1047 = default;
V soft_1048 = default;
sec_1043 = Call(secAt_58, V.Undef, ((V)(s_1027)));
r_1044 = Call(R_1020, V.Undef);
ai_1045 = System.Math.Floor((ToNum(Call(R_1020, V.Undef)) * 3D));
A_1046 = GetIdx(LN_1026, ai_1045);
B_1047 = GetIdx(LN_1026, (((ai_1045 + 1D) + System.Math.Floor((ToNum(Call(R_1020, V.Undef)) * 2D))) % 3D));
soft_1048 = Fn((V _arrowThis1055, int _argc1049, V _a1051, V _a1052, V _a1053, V _a1054, V[] _rest1050) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1020, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1043, "meadow")) {
if (LtN(r_1044, 0.34)) {
Call(add_1025, V.Undef, Call(soft_1048, V.Undef), ((V)(s_1027)), A_1046);
} else {
if (LtN(r_1044, 0.6)) {
Call(add_1025, V.Undef, ((V)("slick")), ((V)(s_1027)), A_1046);
} else {
if (LtN(r_1044, 0.85)) {
Call(add_1025, V.Undef, Call(soft_1048, V.Undef), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("slick")), ((V)((s_1027 + 20D))), B_1047);
} else {
Call(add_1025, V.Undef, ((V)("ramp")), ((V)(s_1027)), ((V)(0D)));
}
}
}
} else {
if (SEqS(sec_1043, "garden")) {
if (LtN(r_1044, 0.25)) {
Call(add_1025, V.Undef, ((V)("gnome")), ((V)(s_1027)), A_1046);
} else {
if (LtN(r_1044, 0.45)) {
Call(add_1025, V.Undef, ((V)("gnome")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("bucket")), ((V)((s_1027 + 200D))), B_1047);
} else {
if (LtN(r_1044, 0.6)) {
Call(add_1025, V.Undef, ((V)("mud")), ((V)(s_1027)), A_1046);
} else {
if (LtN(r_1044, 0.82)) {
Call(add_1025, V.Undef, ((V)("slick")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("gnome")), ((V)((s_1027 + 190D))), A_1046);
} else {
Call(add_1025, V.Undef, ((V)("gold")), ((V)(s_1027)), A_1046);
}
}
}
}
} else {
if (SEqS(sec_1043, "farm")) {
if (LtN(r_1044, 0.25)) {
Call(add_1025, V.Undef, ((V)("hay")), ((V)(s_1027)), A_1046);
} else {
if (LtN(r_1044, 0.45)) {
Call(add_1025, V.Undef, ((V)("hay")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("hay")), ((V)((s_1027 + 210D))), B_1047);
} else {
if (LtN(r_1044, 0.62)) {
Call(add_1025, V.Undef, ((V)("ramp")), ((V)(s_1027)), ((V)(0D)));
Call(add_1025, V.Undef, ((V)("log")), ((V)((s_1027 + 100D))), ((V)(0D)));
} else {
if (LtN(r_1044, 0.78)) {
Call(add_1025, V.Undef, ((V)("mud")), ((V)(s_1027)), A_1046);
} else {
if (LtN(r_1044, 0.92)) {
Call(add_1025, V.Undef, ((V)("hay")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("slick")), ((V)(s_1027)), B_1047);
} else {
Call(add_1025, V.Undef, ((V)("hay")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("gold")), ((V)((s_1027 + 160D))), B_1047);
}
}
}
}
}
} else {
if (SEqS(sec_1043, "sprinkle")) {
if (LtN(r_1044, 0.28)) {
Call(add_1025, V.Undef, ((V)("slick")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("slick")), ((V)((s_1027 + 200D))), B_1047);
} else {
if (LtN(r_1044, 0.45)) {
Call(add_1025, V.Undef, ((V)("rock")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("slick")), ((V)(s_1027)), B_1047);
} else {
if (LtN(r_1044, 0.62)) {
Call(add_1025, V.Undef, ((V)("rock")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("rock")), ((V)((s_1027 + 210D))), B_1047);
} else {
if (LtN(r_1044, 0.74)) {
Call(add_1025, V.Undef, ((V)("mud")), ((V)(s_1027)), A_1046);
} else {
if (LtN(r_1044, 0.86)) {
Call(add_1025, V.Undef, ((V)("gold")), ((V)(s_1027)), A_1046);
} else {
Call(add_1025, V.Undef, ((V)("ramp")), ((V)(s_1027)), ((V)(0D)));
Call(add_1025, V.Undef, ((V)("log")), ((V)((s_1027 + 100D))), ((V)(0D)));
}
}
}
}
}
} else {
if (LtN(r_1044, 0.3)) {
Call(add_1025, V.Undef, ((V)("rock")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("gnome")), ((V)((s_1027 + 210D))), B_1047);
} else {
if (LtN(r_1044, 0.55)) {
Call(add_1025, V.Undef, ((V)("slick")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("rock")), ((V)((s_1027 + 200D))), A_1046);
} else {
if (LtN(r_1044, 0.75)) {
Call(add_1025, V.Undef, ((V)("hay")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("slick")), ((V)(s_1027)), B_1047);
} else {
if (LtN(r_1044, 0.88)) {
Call(add_1025, V.Undef, ((V)("mud")), ((V)(s_1027)), A_1046);
} else {
Call(add_1025, V.Undef, ((V)("rock")), ((V)(s_1027)), A_1046);
Call(add_1025, V.Undef, ((V)("gold")), ((V)((s_1027 + 170D))), B_1047);
}
}
}
}
}
}
}
}
s_1027 = (s_1027 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1027 / LEN_46))))) * (0.88 + (ToNum(Call(R_1020, V.Undef)) * 0.3))));
}
GAP_1028 = 460D;
res_1029 = Arr();
rowS_1030 = ((V)((-1000000000D)));
sh_1031 = 0D;
InvokeC(InvokeC(@out_1021, "sort", ref _mc1077[54], Fn((V _arrowThis1075, int _argc1067, V a_1073, V b_1074, V _a1071, V _a1072, V[] _rest1068) => {
IC[] _ic1076 = _ic;
return ((V)((ToNum(GetC(a_1073, "s", ref _ic1076[103])) - ToNum(GetC(b_1074, "s", ref _ic1076[104])))));
}, 2, "", true)), "forEach", ref _mc1077[55], Fn((V _arrowThis1063, int _argc1056, V q_1062, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
MC[] _mc1066 = _mc;
IC[] _ic1065 = _ic;
double g_1064 = 0;
OpSetC(q_1062, "s", 0, ((V)(sh_1031)), ref _ic1065[97]);
g_1064 = (ToNum(GetC(q_1062, "s", ref _ic1065[98])) - ToNum(rowS_1030));
if (SEqS(GetC(q_1062, "t", ref _ic1065[99]), "log")) {
rowS_1030 = GetC(q_1062, "s", ref _ic1065[100]);
PushC(res_1029, ref _mc1066[52], q_1062);
return default;
}
if (((g_1064 >= 40D) && (g_1064 < GAP_1028))) {
sh_1031 = (sh_1031 + (GAP_1028 - g_1064));
OpSetC(q_1062, "s", 0, ((V)((GAP_1028 - g_1064))), ref _ic1065[101]);
}
if ((g_1064 >= 40D)) {
rowS_1030 = GetC(q_1062, "s", ref _ic1065[102]);
}
PushC(res_1029, ref _mc1066[53], q_1062);
return default;
}, 1, "", true));
return InvokeC(res_1029, "filter", ref _mc1077[56], Fn((V _arrowThis1085, int _argc1078, V q_1084, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
IC[] _ic1086 = _ic;
return (LtN(GetC(q_1084, "s", ref _ic1086[105]), (RS_47 - 600D)) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_642 = Fn((V _self1087, int _argc1088, V it_1094, V _a1091, V _a1092, V _a1093, V[] _rest1089) => {
MC[] _mc1097 = _mc;
IC[] _ic1096 = _ic;
V html_1095 = default;
if (_self1087.IsNullish) _self1087 = GlobalV;
html_1095 = InvokeK(ART_67, GetC(it_1094, "t", ref _ic1096[106]), it_1094);
if (Truthy(GetC(it_1094, "flat", ref _ic1096[107]))) {
SetC(it_1094, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1094, "s", ref _ic1096[108]), GetC(it_1094, "l", ref _ic1096[109]), Call(HS_61, V.Undef, GetC(it_1094, "s", ref _ic1096[110]))))).S(")").End()))), gDecal_599), ref _ic1096[111]);
SetC(GetC(it_1094, "el", ref _ic1096[112]), "innerHTML", html_1095, ref _ic1096[113]);
} else {
SetC(it_1094, "o", Call(addStand_617, V.Undef, html_1095, GetC(it_1094, "s", ref _ic1096[114]), GetC(it_1094, "l", ref _ic1096[115]), Call(HS_61, V.Undef, GetC(it_1094, "s", ref _ic1096[116]))), ref _ic1096[117]);
SetC(it_1094, "el", GetC(GetC(it_1094, "o", ref _ic1096[118]), "el", ref _ic1096[119]), ref _ic1096[120]);
}
PushC(alive_640, ref _mc1097[57], it_1094);
return default;
}, 1, "spawn", false);
despawn_643 = Fn((V _self1098, int _argc1099, V it_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
MC[] _mc1107 = _mc;
IC[] _ic1106 = _ic;
if (_self1098.IsNullish) _self1098 = GlobalV;
if (Truthy(GetC(it_1105, "o", ref _ic1106[121]))) {
Call(dropStand_618, V.Undef, GetC(it_1105, "o", ref _ic1106[122]));
} else {
if (Truthy(GetC(it_1105, "el", ref _ic1106[123]))) {
InvokeC(GetC(it_1105, "el", ref _ic1106[124]), "remove", ref _mc1107[58]);
}
}
SetC(it_1105, "el", SetC(it_1105, "o", V.Null, ref _ic1106[125]), ref _ic1106[126]);
return default;
}, 1, "despawn", false);
feed_644 = Fn((V _self1108, int _argc1109, V sc_1115, V z_1116, V _a1113, V _a1114, V[] _rest1110) => {
MC[] _mc1122 = _mc;
IC[] _ic1119 = _ic;
double lo_1117 = 0;
V hi_1118 = default;
if (_self1108.IsNullish) _self1108 = GlobalV;
lo_1117 = (ToNum(sc_1115) - (700D / ToNum(z_1116)));
hi_1118 = Add(sc_1115, ((V)((1300D / ToNum(z_1116)))));
while ((Lt(((V)(nextI_639)), GetLen(items_638)) && Lt(GetC(GetIdx(items_638, nextI_639), "s", ref _ic1119[127]), hi_1118))) {
if (GtN(GetC(GetIdx(items_638, nextI_639), "s", ref _ic1119[128]), lo_1117)) {
Call(spawn_642, V.Undef, GetIdx(items_638, nextI_639));
}
nextI_639++;
}
{
double i_1120 = 0;
i_1120 = (ToNum(GetLen(alive_640)) - 1D);
while (true) {
if (!((i_1120 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_640, i_1120), "s", ref _ic1119[129]), lo_1117)) {
Call(despawn_643, V.Undef, GetIdx(alive_640, i_1120));
InvokeC(alive_640, "splice", ref _mc1122[59], ((V)(i_1120)), ((V)(1D)));
}
i_1120--;
}
}
return default;
}, 2, "feed", false);
windOn_649 = Fn((V _self1123, int _argc1124, V _a1126, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
MC[] _mc1131 = _mc;
IC[] _ic1130 = _ic;
if (_self1123.IsNullish) _self1123 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1130[130]), "getItem", ref _mc1131[60], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1132) {
V e_1133 = default;
e_1133 = Caught(_ex1132);

}
if (Truthy(AU_648)) {
return default;
}
try {
V AC_1134 = default;
V c_1135 = default;
double n_1136 = 0;
V b_1137 = default;
V d_1138 = default;
V src_1139 = default;
V f_1140 = default;
V g_1141 = default;
AC_1134 = (GetC(GV("window", ref _ic1130[131]), "AudioContext", ref _ic1130[132]) is var _t1142 && Truthy(_t1142) ? _t1142 : GetC(GV("window", ref _ic1130[133]), "webkitAudioContext", ref _ic1130[134]));
c_1135 = New(AC_1134);
n_1136 = (ToNum(GetC(c_1135, "sampleRate", ref _ic1130[135])) * 2D);
b_1137 = InvokeC(c_1135, "createBuffer", ref _mc1131[61], ((V)(1D)), ((V)(n_1136)), GetC(c_1135, "sampleRate", ref _ic1130[136]));
d_1138 = InvokeC(b_1137, "getChannelData", ref _mc1131[62], ((V)(0D)));
{
double i_1143 = 0;
i_1143 = 0D;
while (true) {
if (!((i_1143 < n_1136))) break;
SetIdx(d_1138, i_1143, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1130[137]), "random", ref _mc1131[63])) * 2D) - 1D))));
i_1143++;
}
}
src_1139 = InvokeC(c_1135, "createBufferSource", ref _mc1131[64]);
SetC(src_1139, "buffer", b_1137, ref _ic1130[138]);
SetC(src_1139, "loop", (true ? V.True : V.False), ref _ic1130[139]);
f_1140 = InvokeC(c_1135, "createBiquadFilter", ref _mc1131[65]);
SetC(f_1140, "type", ((V)("bandpass")), ref _ic1130[140]);
SetC(GetC(f_1140, "Q", ref _ic1130[141]), "value", ((V)(0.9)), ref _ic1130[142]);
g_1141 = InvokeC(c_1135, "createGain", ref _mc1131[66]);
SetC(GetC(g_1141, "gain", ref _ic1130[143]), "value", ((V)(0D)), ref _ic1130[144]);
InvokeC(src_1139, "connect", ref _mc1131[67], f_1140);
InvokeC(f_1140, "connect", ref _mc1131[68], g_1141);
InvokeC(g_1141, "connect", ref _mc1131[69], GetC(c_1135, "destination", ref _ic1130[145]));
InvokeC(src_1139, "start", ref _mc1131[70]);
AU_648 = Lit(ref _sh[31], _ln[31], c_1135, f_1140, g_1141, src_1139);
} catch (System.Exception _ex1145) {
V e_1146 = default;
e_1146 = Caught(_ex1145);
AU_648 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_650 = Fn((V _self1147, int _argc1148, V v_1154, V on_1155, V _a1152, V _a1153, V[] _rest1149) => {
MC[] _mc1158 = _mc;
IC[] _ic1157 = _ic;
V t_1156 = default;
if (_self1147.IsNullish) _self1147 = GlobalV;
if (!(Truthy(AU_648))) {
return default;
}
t_1156 = GetC(GetC(AU_648, "c", ref _ic1157[146]), "currentTime", ref _ic1157[147]);
InvokeC(GetC(GetC(AU_648, "f", ref _ic1157[148]), "frequency", ref _ic1157[149]), "setTargetAtTime", ref _mc1158[71], ((V)((260D + (ToNum(v_1154) * 13D)))), t_1156, ((V)(0.12)));
InvokeC(GetC(GetC(AU_648, "g", ref _ic1157[150]), "gain", ref _ic1157[151]), "setTargetAtTime", ref _mc1158[72], (Truthy(on_1155) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1154) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1156, ((V)((Truthy(on_1155) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_651 = Fn((V _self1159, int _argc1160, V _a1162, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
MC[] _mc1168 = _mc;
IC[] _ic1167 = _ic;
V a_1166 = default;
if (_self1159.IsNullish) _self1159 = GlobalV;
if (!(Truthy(AU_648))) {
return default;
}
a_1166 = AU_648;
AU_648 = V.Null;
try {
InvokeC(GetC(GetC(a_1166, "g", ref _ic1167[154]), "gain", ref _ic1167[155]), "setTargetAtTime", ref _mc1168[73], ((V)(0D)), GetC(GetC(a_1166, "c", ref _ic1167[152]), "currentTime", ref _ic1167[153]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1167[160]), V.Undef, Fn((V _arrowThis1186, int _argc1180, V _a1182, V _a1183, V _a1184, V _a1185, V[] _rest1181) => {
MC[] _mc1188 = _mc;
IC[] _ic1187 = _ic;
try {
InvokeC(GetC(a_1166, "src", ref _ic1187[158]), "stop", ref _mc1188[76]);
InvokeC(GetC(a_1166, "c", ref _ic1187[159]), "close", ref _mc1188[77]);
} catch (System.Exception _ex1189) {
V e_1179 = default;
e_1179 = Caught(_ex1189);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1190) {
V e_1191 = default;
e_1191 = Caught(_ex1190);

}
return default;
}, 0, "windOff", false);
padOn_667 = Fn((V _self1192, int _argc1193, V on_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1202 = _mc;
IC[] _ic1201 = _ic;
if (_self1192.IsNullish) _self1192 = GlobalV;
if (Truthy((on_1199 is var _t1200 && !Truthy(_t1200) ? _t1200 : (!(Truthy(pad_666)) ? V.True : V.False)))) {
pad_666 = InvokeC(ctx_582, "D", ref _mc1202[78], ((V)("div")), Lit(ref _sh[32], _ln[32], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_582, "crl", ref _ic1201[161]), "parentNode", ref _ic1201[162]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1202[86], Fn((V _arrowThis1216, int _argc1203, V _a1205, V _a1206, V _a1207, V _a1208, V[] _rest1204) => {
MC[] _mc1218 = _mc;
IC[] _ic1219 = _ic;
V b_1217 = default;
V d_1211 = default;
V side_1213 = default;
V path_1215 = default;
{ V _t1209 = ListOf(_a1205);
{ V _t1210 = GetIdx(_t1209, 0D);
d_1211 = _t1210; }
{ V _t1212 = GetIdx(_t1209, 1D);
side_1213 = _t1212; }
{ V _t1214 = GetIdx(_t1209, 2D);
path_1215 = _t1214; }
}
b_1217 = InvokeC(ctx_582, "D", ref _mc1218[79], ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1213).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_666);
SetC(b_1217, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1215).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1219[163]);
InvokeC(b_1217, "addEventListener", ref _mc1218[82], ((V)("pointerdown")), Fn((V _arrowThis1227, int _argc1220, V e_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
MC[] _mc1228 = _mc;
IC[] _ic1229 = _ic;
InvokeC(e_1226, "preventDefault", ref _mc1228[80]);
InvokeC(e_1226, "stopPropagation", ref _mc1228[81]);
if (!SEqS(GetC(st_664, "phase", ref _ic1229[164]), "ride")) {
return default;
}
Call(lane_668, V.Undef, d_1211);
SetC(GetC(b_1217, "style", ref _ic1229[165]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1229[166]);
Call(GV("setTimeout", ref _ic1229[171]), V.Undef, Fn((V _arrowThis1244, int _argc1238, V _a1240, V _a1241, V _a1242, V _a1243, V[] _rest1239) => {
IC[] _ic1245 = _ic;
SetC(GetC(b_1217, "style", ref _ic1245[169]), "transform", ((V)("")), ref _ic1245[170]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1218[85], Fn((V _arrowThis1253, int _argc1246, V ev_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
MC[] _mc1263 = _mc;
return InvokeC(b_1217, "addEventListener", ref _mc1263[84], ev_1252, Fn((V _arrowThis1261, int _argc1254, V e_1260, V _a1257, V _a1258, V _a1259, V[] _rest1255) => {
MC[] _mc1262 = _mc;
return InvokeC(e_1260, "stopPropagation", ref _mc1262[83]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_666)) {
SetC(GetC(pad_666, "style", ref _ic1201[172]), "display", ((V)((Truthy(on_1199) ? "" : "none"))), ref _ic1201[173]);
}
return default;
}, 1, "padOn", false);
lane_668 = Fn((V _self1264, int _argc1265, V d_1271, V _a1268, V _a1269, V _a1270, V[] _rest1266) => {
IC[] _ic1273 = _ic;
V o_1272 = default;
if (_self1264.IsNullish) _self1264 = GlobalV;
o_1272 = GetC(st_664, "lane", ref _ic1273[174]);
SetC(st_664, "lane", Call(cl_18, V.Undef, Add(GetC(st_664, "lane", ref _ic1273[175]), d_1271), ((V)(0D)), ((V)(2D))), ref _ic1273[176]);
SetC(st_664, "tgt", GetK(LANES_39, GetC(st_664, "lane", ref _ic1273[177])), ref _ic1273[178]);
if ((!SEq(GetC(st_664, "lane", ref _ic1273[179]), o_1272) && SEqS(GetC(st_664, "phase", ref _ic1273[180]), "ride"))) {
Tup p_1274 = default;
p_1274 = CallT(scr_665, V.Undef, GetC(st_664, "s", ref _ic1273[181]), GetC(st_664, "l", ref _ic1273[182]), GetC(st_664, "h", ref _ic1273[183]));
Invoke(ctx_582, "burst", ((V)((ToNum(p_1274.Get(0)) - 14D))), Add(p_1274.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[34], _ln[34], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_669 = Fn((V _self1275, int _argc1276, V _a1278, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
MC[] _mc1282 = _mc;
IC[] _ic1283 = _ic;
if (_self1275.IsNullish) _self1275 = GlobalV;
Object_assign(st_664, Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_640, "forEach", ref _mc1282[87], despawn_643);
alive_640 = Arr();
items_638 = Call(gen_641, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1283[184]), "random", ref _mc1282[88])) * 9000D))))));
nextI_639 = 0D;
{
foreach (V _k1284 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc1282[89])).V)) {
V i_1285 = default;
i_1285 = _k1284;
Call(dropChunk_635, V.Undef, i_1285);
}
}
Call(buildStatic_637, V.Undef);
InvokeC(me_652, "hide", ref _mc1282[90], (false ? V.True : V.False));
InvokeC(me_652, "play", ref _mc1282[91], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_672 = Fn((V _self1286, int _argc1287, V t_1293, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
MC[] _mc1308 = _mc;
IC[] _ic1298 = _ic;
V sk_1294 = default;
double ahead_1295 = 0;
V best_1296 = default;
double bs_1297 = 0;
if (_self1286.IsNullish) _self1286 = GlobalV;
if (((ToNum(t_1293) - ToNum(GetC(st_664, "botT", ref _ic1298[185]))) < (120D - (ToNum(GetC(st_664, "bot", ref _ic1298[186])) * 60D)))) {
return default;
}
SetC(st_664, "botT", t_1293, ref _ic1298[187]);
sk_1294 = GetC(st_664, "bot", ref _ic1298[188]);
ahead_1295 = (290D + (ToNum(sk_1294) * 370D));
best_1296 = GetC(st_664, "tgt", ref _ic1298[189]);
bs_1297 = (-1000000000D);
{
foreach (V _k1299 in new JsIter(LANES_39)) {
V c_1300 = default;
c_1300 = _k1299;
double sc_1301 = 0;
sc_1301 = ((-System.Math.Abs((ToNum(c_1300) - ToNum(GetC(st_664, "l", ref _ic1298[190]))))) * 0.6);
{
foreach (V _k1302 in new JsIter(alive_640)) {
V q_1303 = default;
q_1303 = _k1302;
double ds_1304 = 0;
V near_1305 = default;
double w_1306 = 0;
ds_1304 = (ToNum(GetC(q_1303, "s", ref _ic1298[191])) - ToNum(GetC(st_664, "s", ref _ic1298[192])));
if (Truthy(((((ds_1304 < (-10D)) || (ds_1304 > ahead_1295)) ? V.True : V.False) is var _t1307 && Truthy(_t1307) ? _t1307 : GetC(q_1303, "hit", ref _ic1298[193])))) {
continue;
}
near_1305 = (Lt(((V)(System.Math.Abs((ToNum(c_1300) - ToNum(GetC(q_1303, "l", ref _ic1298[194])))))), Add(Add(GetC(q_1303, "hw", ref _ic1298[195]), ((V)(RW_44))), ((V)(0.03)))) ? V.True : V.False);
w_1306 = (1D - ((ds_1304 / ahead_1295) * 0.5));
if (Truthy(near_1305)) {
sc_1301 = (sc_1301 + ((SEqS(GetC(q_1303, "k", ref _ic1298[200]), "hard") ? (-10D) : (SEqS(GetC(q_1303, "k", ref _ic1298[199]), "soft") ? (-6D) : (SEqS(GetC(q_1303, "k", ref _ic1298[198]), "mud") ? (-7D) : (SEqS(GetC(q_1303, "k", ref _ic1298[197]), "gold") ? 9D : (SEqS(GetC(q_1303, "k", ref _ic1298[196]), "boost") ? 7D : 0D))))) * w_1306));
}
}
}
if ((sc_1301 > bs_1297)) {
bs_1297 = sc_1301;
best_1296 = c_1300;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1298[201]), "random", ref _mc1308[92]), sk_1294)) {
SetC(st_664, "tgt", best_1296, ref _ic1298[202]);
SetC(st_664, "lane", InvokeC(LANES_39, "indexOf", ref _mc1308[93], best_1296), ref _ic1298[203]);
}
return default;
}, 1, "botSteer", false);
hits_673 = Fn((V _self1309, int _argc1310, V _a1312, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
MC[] _mc1325 = _mc;
IC[] _ic1322 = _ic;
V L_1316 = default;
if (_self1309.IsNullish) _self1309 = GlobalV;
L_1316 = GetK(LOOK_65, look_587);
{
foreach (V _k1317 in new JsIter(alive_640)) {
V q_1318 = default;
q_1318 = _k1317;
Tup p_1319 = default;
V hard_1320 = default;
double dv_1321 = 0;
if (Truthy(((GetC(q_1318, "hit", ref _ic1322[204]) is var _t1323 && Truthy(_t1323) ? _t1323 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1318, "s", ref _ic1322[205])) - ToNum(GetC(st_664, "s", ref _ic1322[206])))))), Add(GetC(q_1318, "hs", ref _ic1322[207]), ((V)(10D)))) ? V.True : V.False)) is var _t1324 && Truthy(_t1324) ? _t1324 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1318, "l", ref _ic1322[208])) - ToNum(GetC(st_664, "l", ref _ic1322[209])))))), Add(GetC(q_1318, "hw", ref _ic1322[210]), ((V)(RW_44)))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_664, "ha", ref _ic1322[211]), (ToNum(GetC(q_1318, "hh", ref _ic1322[212])) - 2D)) && !SEqS(GetC(q_1318, "k", ref _ic1322[213]), "ramp"))) {
continue;
}
p_1319 = CallT(scr_665, V.Undef, GetC(st_664, "s", ref _ic1322[214]), GetC(st_664, "l", ref _ic1322[215]), GetC(st_664, "h", ref _ic1322[216]));
if (SEqS(GetC(q_1318, "k", ref _ic1322[217]), "ramp")) {
if (LtN(GetC(st_664, "ha", ref _ic1322[218]), 8D)) {
SetC(q_1318, "hit", ((V)(1D)), ref _ic1322[219]);
SetC(st_664, "vh", ((V)(370D)), ref _ic1322[220]);
SetC(st_664, "ha", ((V)(Max(ToNum(GetC(st_664, "ha", ref _ic1322[221])), 1D))), ref _ic1322[222]);
InvokeC(SFX_21, "boing", ref _mc1325[94]);
InvokeC(ctx_582, "toast", ref _mc1325[95], ((V)("Hop!")), p_1319.Get(0), ((V)((ToNum(p_1319.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1318, "hit", ((V)(1D)), ref _ic1322[223]);
if ((SEqS(GetC(q_1318, "k", ref _ic1322[224]), "boost") || SEqS(GetC(q_1318, "k", ref _ic1322[225]), "gold"))) {
double dv_1326 = 0;
dv_1326 = (((SEqS(GetC(q_1318, "k", ref _ic1322[226]), "gold") ? 26D : 15D) * ToNum(GetC(L_1316, "boost", ref _ic1322[227]))) * (1D - (ToNum(GetC(st_664, "v", ref _ic1322[228])) / 240D)));
OpSetC(st_664, "v", 0, ((V)(dv_1326)), ref _ic1322[229]);
SetC(st_664, "boostT", ((V)(0.7)), ref _ic1322[230]);
SetC(st_664, "punch", ((V)(1D)), ref _ic1322[231]);
IncM(st_664, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1325[96]);
if (SEqS(GetC(q_1318, "k", ref _ic1322[232]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1325[97]);
}
InvokeC(ctx_582, "toast", ref _mc1325[98], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1318, "k", ref _ic1322[233]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1326)).End())), Add(p_1319.Get(0), ((V)(20D))), ((V)((ToNum(p_1319.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1318, "k", ref _ic1322[234]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_582, "burst", p_1319.Get(0), ((V)((ToNum(p_1319.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1318, "k", ref _ic1322[235]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[36], _ln[36], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1318, "el", ref _ic1322[236]))) {
SetC(GetC(GetC(q_1318, "el", ref _ic1322[237]), "style", ref _ic1322[238]), "opacity", ((V)(0.45)), ref _ic1322[239]);
}
continue;
}
if (SEqS(GetC(q_1318, "k", ref _ic1322[240]), "mud")) {
SetC(st_664, "mud", ((V)(0.55)), ref _ic1322[241]);
IncM(st_664, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1325[99]);
InvokeC(ctx_582, "toast", ref _mc1325[100], ((V)("Mud!")), Add(p_1319.Get(0), ((V)(20D))), ((V)((ToNum(p_1319.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_582, "burst", p_1319.Get(0), ((V)((ToNum(p_1319.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[37], _ln[37], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1320 = (SEqS(GetC(q_1318, "k", ref _ic1322[242]), "hard") ? V.True : V.False);
dv_1321 = ((Truthy(hard_1320) ? (9D + (0.25 * (ToNum(GetC(st_664, "v", ref _ic1322[243])) - VB_38))) : (5D + (0.12 * (ToNum(GetC(st_664, "v", ref _ic1322[244])) - VB_38)))) * ToNum(GetC(L_1316, "hit", ref _ic1322[245])));
SetC(st_664, "v", ((V)(Max((VB_38 * (Truthy(hard_1320) ? 0.7 : 0.85)), (ToNum(GetC(st_664, "v", ref _ic1322[246])) - dv_1321)))), ref _ic1322[247]);
SetC(st_664, "stun", ((V)((Truthy(hard_1320) ? 0.6 : 0.35))), ref _ic1322[248]);
IncM(st_664, "bonks", 1D, false);
SetC(st_664, "shake", ((V)((Truthy(hard_1320) ? 7D : 3.5))), ref _ic1322[249]);
SetC(st_664, "lv", Add((GetC(st_664, "lv", ref _ic1322[250]) is var _t1327 && Truthy(_t1327) ? _t1327 : ((V)(0D))), ((V)((Gt(GetC(st_664, "l", ref _ic1322[251]), GetC(q_1318, "l", ref _ic1322[252])) ? 2.4 : (-2.4))))), ref _ic1322[253]);
if (Truthy(hard_1320)) {
InvokeC(SFX_21, "thud", ref _mc1325[101]);
InvokeC(me_652, "play", ref _mc1325[102], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1322[256]), V.Undef, Fn((V _arrowThis1344, int _argc1338, V _a1340, V _a1341, V _a1342, V _a1343, V[] _rest1339) => {
MC[] _mc1346 = _mc;
IC[] _ic1345 = _ic;
return ((SEqS(GetC(st_664, "phase", ref _ic1345[255]), "ride") ? V.True : V.False) is var _t1347 && !Truthy(_t1347) ? _t1347 : InvokeC(me_652, "play", ref _mc1346[104], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1325[105]);
}
InvokeC(ctx_582, "toast", ref _mc1325[106], ((V)(JsStrBuf.Begin().S((Truthy(hard_1320) ? "Bonk! -" : "Oof! -")).N(Round(dv_1321)).End())), Add(p_1319.Get(0), ((V)(20D))), ((V)((ToNum(p_1319.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_582, "burst", p_1319.Get(0), ((V)((ToNum(p_1319.Get(1)) - 30D))), ((V)((Truthy(hard_1320) ? "star" : "dust"))), ((V)((Truthy(hard_1320) ? 8D : 9D))), Lit(ref _sh[38], _ln[38], ((V)(110D)), (SEqS(GetC(q_1318, "t", ref _ic1322[259]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1318, "t", ref _ic1322[258]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1318, "t", ref _ic1322[257]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1318, "el", ref _ic1322[260]) is var _t1348 && !Truthy(_t1348) ? _t1348 : (!SEqS(GetC(q_1318, "t", ref _ic1322[261]), "rock") ? V.True : V.False)) is var _t1349 && !Truthy(_t1349) ? _t1349 : (!SEqS(GetC(q_1318, "t", ref _ic1322[262]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1318, "el", ref _ic1322[263]), "classList", ref _ic1322[264]), "add", ref _mc1325[107], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_674 = Fn((V _self1350, int _argc1351, V _a1353, V _a1354, V _a1355, V _a1356, V[] _rest1352) => {
MC[] _mc1361 = _mc;
IC[] _ic1360 = _ic;
double vs_1357 = 0;
Tup p_1358 = default;
Tup tr_1359 = default;
if (_self1350.IsNullish) _self1350 = GlobalV;
SetC(st_664, "phase", ((V)("fly")), ref _ic1360[265]);
SetC(st_664, "lipV", GetC(st_664, "v", ref _ic1360[266]), ref _ic1360[267]);
SetC(st_664, "tf", tNow_658, ref _ic1360[268]);
vs_1357 = (ToNum(GetC(st_664, "v", ref _ic1360[269])) * KV_40);
SetC(st_664, "vs", ((V)((vs_1357 * 0.45))), ref _ic1360[270]);
SetC(st_664, "vh", ((V)((360D + (0.35 * vs_1357)))), ref _ic1360[271]);
SetC(st_664, "h", Call(HS_61, V.Undef, ((V)(LEN_46))), ref _ic1360[272]);
InvokeC(SFX_21, "boing", ref _mc1361[108]);
InvokeC(SFX_21, "whoosh", ref _mc1361[109]);
p_1358 = CallT(scr_665, V.Undef, GetC(st_664, "s", ref _ic1360[273]), GetC(st_664, "l", ref _ic1360[274]), GetC(st_664, "h", ref _ic1360[275]));
Invoke(ctx_582, "burst", p_1358.Get(0), p_1358.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[39], _ln[39], ((V)(170D))));
tr_1359 = CallT(tierOf_63, V.Undef, GetC(st_664, "v", ref _ic1360[276]));
Invoke(ctx_582, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_664, "v", ref _ic1360[277])))).S(" km/h!").End())), ((V)((ToNum(W_585) / 2D))), ((V)(96D)), tr_1359.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_664, "v", ref _ic1360[278]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1360[281]), V.Undef, Fn((V _arrowThis1378, int _argc1372, V _a1374, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
MC[] _mc1380 = _mc;
IC[] _ic1379 = _ic;
return ((SEqS(GetC(st_664, "phase", ref _ic1379[280]), "fly") ? V.True : V.False) is var _t1381 && !Truthy(_t1381) ? _t1381 : InvokeC(ctx_582, "toast", ref _mc1380[111], ((V)("Wheee!")), ((V)((ToNum(W_585) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_659 = InvokeC(InvokeC(ctx_582, "opponent", ref _mc1361[114], ((V)(4D))), "map", ref _mc1361[115], Fn((V _arrowThis1390, int _argc1382, V key_1388, V i_1389, V _a1386, V _a1387, V[] _rest1383) => {
MC[] _mc1392 = _mc;
V c_1391 = default;
c_1391 = InvokeC(ctx_582, "creature", ref _mc1392[112], key_1388, Lit(ref _sh[40], _ln[40], ((V)((SEqN(i_1389, 1D) ? (-20D) : (SEqN(i_1389, 2D) ? 20D : 0D))))));
InvokeC(c_1391, "hide", ref _mc1392[113], (true ? V.True : V.False));
return Lit(ref _sh[41], _ln[41], c_1391, key_1388);
return default;
}, 2, "", true));
Call(windSet_650, V.Undef, GetC(st_664, "v", ref _ic1360[282]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_675 = Fn((V _self1393, int _argc1394, V _a1396, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
MC[] _mc1403 = _mc;
IC[] _ic1402 = _ic;
V t0_1400 = default;
V fade_1401 = default;
if (_self1393.IsNullish) _self1393 = GlobalV;
SetC(st_664, "tr", ((V)(1D)), ref _ic1402[283]);
t0_1400 = InvokeC(GV("performance", ref _ic1402[284]), "now", ref _mc1403[116]);
InvokeC(SFX_21, "whoosh", ref _mc1403[117]);
fade_1401 = Fn((V _arrowThis1410, int _argc1404, V _a1406, V _a1407, V _a1408, V _a1409, V[] _rest1405) => {
MC[] _mc1415 = _mc;
IC[] _ic1414 = _ic;
double u_1411 = 0;
V t1_1412 = default;
V @out_1413 = default;
u_1411 = ((ToNum(InvokeC(GV("performance", ref _ic1414[285]), "now", ref _mc1415[118])) - ToNum(t0_1400)) / 160D);
InvokeC(flash_647, "setAttribute", ref _mc1415[119], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1411)))));
if ((u_1411 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1414[286]), V.Undef, fade_1401);
}
InvokeC(Arr(slideBg_588, wL_589, skyR_593, wB_594, wF_603, speedL_611), "forEach", ref _mc1415[120], Fn((V _arrowThis1423, int _argc1416, V e_1422, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
IC[] _ic1424 = _ic;
return SetC(GetC(e_1422, "style", ref _ic1424[287]), "display", ((V)("none")), ref _ic1424[288]);
}, 1, "", true));
SetC(stands_614, "length", ((V)(0D)), ref _ic1414[289]);
SetC(GetC(scB_602, "style", ref _ic1414[290]), "display", ((V)("")), ref _ic1414[291]);
SetC(GetC(scF_610, "style", ref _ic1414[292]), "display", ((V)("")), ref _ic1414[293]);
Call(windOff_651, V.Undef);
if ((Round(ToNum(GetC(st_664, "lipV", ref _ic1414[294]))) >= 90D)) {
dive_661 = Call(diveScene_680, V.Undef);
SetC(st_664, "phase", ((V)("dive")), ref _ic1414[295]);
} else {
pool_660 = Call(poolScene_681, V.Undef);
SetC(st_664, "phase", ((V)("pool")), ref _ic1414[296]);
}
t1_1412 = InvokeC(GV("performance", ref _ic1414[297]), "now", ref _mc1415[121]);
@out_1413 = Fn((V _arrowThis1431, int _argc1425, V _a1427, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
MC[] _mc1434 = _mc;
IC[] _ic1433 = _ic;
double v_1432 = 0;
v_1432 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1433[298]), "now", ref _mc1434[122])) - ToNum(t1_1412)) / 320D));
InvokeC(flash_647, "setAttribute", ref _mc1434[123], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1432)))));
if ((v_1432 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1433[299]), V.Undef, @out_1413);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1414[300]), V.Undef, @out_1413);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1402[301]), V.Undef, fade_1401);
return default;
}, 0, "transition", false);
beep_679 = Fn((V _self1435, int _argc1436, V f0_1442, V f1_1443, V dur_1444, V vol_1445, V[] _rest1437) => {
MC[] _mc1456 = _mc;
IC[] _ic1454 = _ic;
V a_1449 = default;
V t_1450 = default;
V o_1451 = default;
V g_1452 = default;
V type_1446 = default;
V delay_1447 = default;
V nm_1448 = default;
if (_self1435.IsNullish) _self1435 = GlobalV;
type_1446 = (_argc1436 > 4 ? _rest1437[0] : V.Undef);
delay_1447 = (_argc1436 > 5 ? _rest1437[1] : V.Undef);
nm_1448 = (_argc1436 > 6 ? _rest1437[2] : V.Undef);
if (Truthy(NOAC_677)) {
if (Truthy((nm_1448 is var _t1453 && !Truthy(_t1453) ? _t1453 : GetK(SFX_21, nm_1448)))) {
InvokeK(SFX_21, nm_1448);
}
return default;
}
a_1449 = Call(snd_678, V.Undef);
if (!(Truthy(a_1449))) {
return default;
}
t_1450 = Add(GetC(a_1449, "currentTime", ref _ic1454[302]), (delay_1447 is var _t1455 && Truthy(_t1455) ? _t1455 : ((V)(0D))));
o_1451 = InvokeC(a_1449, "createOscillator", ref _mc1456[124]);
g_1452 = InvokeC(a_1449, "createGain", ref _mc1456[125]);
SetC(o_1451, "type", (type_1446 is var _t1457 && Truthy(_t1457) ? _t1457 : ((V)("sine"))), ref _ic1454[303]);
InvokeC(GetC(o_1451, "frequency", ref _ic1454[304]), "setValueAtTime", ref _mc1456[126], f0_1442, t_1450);
InvokeC(GetC(o_1451, "frequency", ref _ic1454[305]), "exponentialRampToValueAtTime", ref _mc1456[127], f1_1443, Add(t_1450, dur_1444));
InvokeC(GetC(g_1452, "gain", ref _ic1454[306]), "setValueAtTime", ref _mc1456[128], ((V)(0.0001)), t_1450);
InvokeC(GetC(g_1452, "gain", ref _ic1454[307]), "exponentialRampToValueAtTime", ref _mc1456[129], vol_1445, Add(t_1450, ((V)(Min(0.06, (ToNum(dur_1444) / 4D))))));
InvokeC(GetC(g_1452, "gain", ref _ic1454[308]), "setValueAtTime", ref _mc1456[130], vol_1445, Add(t_1450, ((V)((ToNum(dur_1444) * 0.8)))));
InvokeC(GetC(g_1452, "gain", ref _ic1454[309]), "exponentialRampToValueAtTime", ref _mc1456[131], ((V)(0.0001)), Add(t_1450, dur_1444));
InvokeC(o_1451, "connect", ref _mc1456[132], g_1452);
InvokeC(g_1452, "connect", ref _mc1456[133], GetC(a_1449, "destination", ref _ic1454[310]));
InvokeC(o_1451, "start", ref _mc1456[134], t_1450);
InvokeC(o_1451, "stop", ref _mc1456[135], Add(Add(t_1450, dur_1444), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_680 = Fn((V _self1458, int _argc1459, V _a1461, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
MC[] _mc1505 = _mc;
IC[] _ic1476 = _ic;
V T0_1465 = default;
double DUR_1466 = 0;
V R_1467 = default;
V gB_1468 = default;
V gF_1469 = default;
V done_1470 = default;
V cloud_1471 = default;
V layer_1472 = default;
V far_1473 = default;
V mid_1474 = default;
V near_1475 = default;
if (_self1458.IsNullish) _self1458 = GlobalV;
T0_1465 = tNow_658;
DUR_1466 = 1500D;
R_1467 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1468 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_602);
gF_1469 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
done_1470 = (false ? V.True : V.False);
SetC(GetC(scB_602, "style", ref _ic1476[311]), "display", ((V)("")), ref _ic1476[312]);
SetC(GetC(scF_610, "style", ref _ic1476[313]), "display", ((V)("")), ref _ic1476[314]);
SetC(gB_1468, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"").V(Add(H_586, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1476[315]);
cloud_1471 = Fn((V _arrowThis1485, int _argc1477, V s_1483, V o_1484, V _a1481, V _a1482, V[] _rest1478) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, s_1483)).S(")\" fill=\"#ffffff\" opacity=\"").V(o_1484).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 2, "", true);
layer_1472 = Fn((V _arrowThis1498, int _argc1486, V n_1492, V par_1493, V s0_1494, V s1_1495, V[] _rest1487) => {
MC[] _mc1504 = _mc;
IC[] _ic1503 = _ic;
V L_1499 = default;
V o_1496 = default;
V spd_1497 = default;
o_1496 = (_argc1486 > 4 ? _rest1487[0] : V.Undef);
spd_1497 = (_argc1486 > 5 ? _rest1487[1] : V.Undef);
L_1499 = Arr();
{
double j_1500 = 0;
j_1500 = 0D;
while (true) {
if (!(Lt(((V)(j_1500)), n_1492))) break;
V e_1502 = default;
e_1502 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, par_1493);
SetC(e_1502, "innerHTML", Call(cloud_1471, V.Undef, Add(s0_1494, ((V)((ToNum(Call(R_1467, V.Undef)) * (ToNum(s1_1495) - ToNum(s0_1494)))))), o_1496), ref _ic1503[316]);
PushC(L_1499, ref _mc1504[136], Lit(ref _sh[42], _ln[42], e_1502, ((V)(((ToNum(Add(((V)(j_1500)), Call(R_1467, V.Undef))) / ToNum(n_1492)) * ToNum(W_585)))), ((V)(((ToNum(Call(R_1467, V.Undef)) * ToNum(Add(H_586, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1497) * (0.8 + (ToNum(Call(R_1467, V.Undef)) * 0.4)))))));
j_1500++;
}
}
return L_1499;
return default;
}, 6, "", true);
far_1473 = Call(layer_1472, V.Undef, ((V)(9D)), gB_1468, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1474 = Call(layer_1472, V.Undef, ((V)(5D)), gB_1468, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1475 = Call(layer_1472, V.Undef, ((V)(3D)), gF_1469, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_652, "hide", ref _mc1505[137], (false ? V.True : V.False));
InvokeC(me_652, "yaw", ref _mc1505[138], ((V)(0D)));
InvokeC(me_652, "depth", ref _mc1505[139], ((V)(0D)));
InvokeC(me_652, "play", ref _mc1505[140], ((V)("idle")));
InvokeC(ctx_582, "timer", ref _mc1505[141], ((V)("")));
Call(beep_679, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1506, int _argc1507, V dt_1513, V t_1514, V _a1511, V _a1512, V[] _rest1508) => {
MC[] _mc1538 = _mc;
IC[] _ic1539 = _ic;
double u_1515 = 0;
double q_1516 = 0;
double acc_1517 = 0;
V y_1518 = default;
if (_self1506.IsNullish) _self1506 = GlobalV;
u_1515 = ((ToNum(t_1514) - ToNum(T0_1465)) / DUR_1466);
q_1516 = ((ToNum(t_1514) - ToNum(T0_1465)) / 1000D);
acc_1517 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1515 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1473, mid_1474, near_1475), "forEach", ref _mc1538[144], Fn((V _arrowThis1526, int _argc1519, V L_1525, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
MC[] _mc1537 = _mc;
return InvokeC(L_1525, "forEach", ref _mc1537[143], Fn((V _arrowThis1534, int _argc1527, V c_1533, V _a1530, V _a1531, V _a1532, V[] _rest1528) => {
MC[] _mc1536 = _mc;
IC[] _ic1535 = _ic;
OpSetC(c_1533, "y", 1, ((V)(((ToNum(GetC(c_1533, "spd", ref _ic1535[317])) * acc_1517) * ToNum(dt_1513)))), ref _ic1535[318]);
if (LtN(GetC(c_1533, "y", ref _ic1535[319]), (-220D))) {
SetC(c_1533, "y", Add(Add(H_586, ((V)(160D))), ((V)((ToNum(Call(R_1467, V.Undef)) * 120D)))), ref _ic1535[320]);
SetC(c_1533, "x", ((V)((ToNum(Call(R_1467, V.Undef)) * ToNum(W_585)))), ref _ic1535[321]);
}
InvokeC(GetC(c_1533, "e", ref _ic1535[324]), "setAttribute", ref _mc1536[142], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1533, "x", ref _ic1535[322]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1533, "y", ref _ic1535[323]))).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1518 = ((u_1515 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_586) * 0.56))), ((V)((1D - Pow((1D - (u_1515 / 0.18)), 2D))))) : ((V)(((u_1515 > 0.8) ? ((ToNum(H_586) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1515 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_586) * 0.6) + 170D))) : ((ToNum(H_586) * 0.56) + (6D * FdLibm.Sin((q_1516 * 9D))))))));
InvokeC(me_652, "set", ref _mc1538[147], ((V)((((ToNum(W_585) / 2D) + (10D * FdLibm.Sin((q_1516 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1539[325]), "random", ref _mc1538[145])) - 0.5) * 3D)))), Add(y_1518, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1539[326]), "random", ref _mc1538[146])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_652, "rot", ref _mc1538[148], ((V)((5D * FdLibm.Sin((q_1516 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_652, "pose", ref _mc1538[149], NewObj(9).Spread(Call(HUP_663, V.Undef, ((V)(q_1516)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1516 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1516 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1516 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1516 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1515 >= 1D) && !(Truthy(done_1470)))) {
V t0_1540 = default;
V fade_1541 = default;
done_1470 = (true ? V.True : V.False);
t0_1540 = InvokeC(GV("performance", ref _ic1539[327]), "now", ref _mc1538[150]);
fade_1541 = Fn((V _arrowThis1548, int _argc1542, V _a1544, V _a1545, V _a1546, V _a1547, V[] _rest1543) => {
MC[] _mc1553 = _mc;
IC[] _ic1552 = _ic;
double w_1549 = 0;
V t1_1550 = default;
V @out_1551 = default;
w_1549 = ((ToNum(InvokeC(GV("performance", ref _ic1552[328]), "now", ref _mc1553[151])) - ToNum(t0_1540)) / 110D);
InvokeC(flash_647, "setAttribute", ref _mc1553[152], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1549)))));
if ((w_1549 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1552[329]), V.Undef, fade_1541);
}
InvokeC(gB_1468, "remove", ref _mc1553[153]);
InvokeC(gF_1469, "remove", ref _mc1553[154]);
InvokeC(me_652, "rot", ref _mc1553[155], ((V)(0D)));
dive_661 = V.Null;
pool_660 = Call(poolScene_681, V.Undef);
SetC(st_664, "phase", ((V)("pool")), ref _ic1552[330]);
t1_1550 = InvokeC(GV("performance", ref _ic1552[331]), "now", ref _mc1553[156]);
@out_1551 = Fn((V _arrowThis1560, int _argc1554, V _a1556, V _a1557, V _a1558, V _a1559, V[] _rest1555) => {
MC[] _mc1563 = _mc;
IC[] _ic1562 = _ic;
double v_1561 = 0;
v_1561 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1562[332]), "now", ref _mc1563[157])) - ToNum(t1_1550)) / 280D));
InvokeC(flash_647, "setAttribute", ref _mc1563[158], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1561)))));
if ((v_1561 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1562[333]), V.Undef, @out_1551);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1552[334]), V.Undef, @out_1551);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1539[335]), V.Undef, fade_1541);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_681 = Fn((V _self1564, int _argc1565, V _a1567, V _a1568, V _a1569, V _a1570, V[] _rest1566) => {
MC[] _mc2546 = _mc;
IC[] _ic2519 = _ic;
V k_1571 = default;
V v_1572 = default;
Tup tr_1573 = default;
double pts_1574 = 0;
double PX_1575 = 0;
double PY_1576 = 0;
double RX_1577 = 0;
double RY_1578 = 0;
double TB_1579 = 0;
double IR_1580 = 0;
double WY_1581 = 0;
double LX_1582 = 0;
V ell_1583 = default;
JsStrBuf b_1584 = null;
V R_1585 = default;
V water_1586 = default;
V duck_1587 = default;
V ballS_1588 = default;
V duckG_1589 = default;
V ballG_1590 = default;
V flood_1591 = default;
double YW_1592 = 0;
V splG_1593 = default;
V wc_1594 = default;
V waterF_1595 = default;
V ringG_1596 = default;
V rings_1597 = default;
V front_1598 = default;
V spillG_1599 = default;
JsStrBuf f_1600 = null;
V spots_1601 = default;
double vr_1602 = 0;
double LV_1603 = 0;
V BIG_1604 = default;
double PLAY_1605 = 0;
V T0p_1606 = default;
V noticeAt_1607 = default;
V fallAt_1608 = default;
V hitAt_1609 = default;
V fx_1610 = default;
V pre_1611 = default;
V BIGs_1612 = default;
V hit_1613 = default;
V WO_1614 = default;
V WB_1615 = default;
V WL_1616 = default;
double km_1617 = 0;
double HSTOP_1618 = 0;
double H1_1619 = 0;
double R1_1620 = 0;
double H2_1621 = 0;
double WC_1622 = 0;
double CV_1623 = 0;
V LENS_1624 = default;
double T2_1625 = 0;
double HOLD_1626 = 0;
double T3_1627 = 0;
double POP_1628 = 0;
V Rq_1629 = default;
V ringL_1630 = default;
V backG_1631 = default;
V colG_1632 = default;
V frontG_1633 = default;
V dropG_1634 = default;
V foam_1635 = default;
V foamPatch_1636 = default;
V srings_1637 = default;
V minis_1638 = default;
V splats_1639 = default;
V drops_1640 = default;
V spawn_1641 = default;
V inPool_1642 = default;
V su_1643 = default;
V land_1644 = default;
V crowns_1645 = default;
V crownUpd_1646 = default;
V colE_1647 = default;
V colC_1648 = default;
V colH_1649 = default;
double headOut_1650 = 0;
V colD_1651 = default;
V colUpd_1652 = default;
V bow_1653 = default;
V splashUpd_1654 = default;
double U0_1655 = 0;
double F0_1656 = 0;
double F1_1657 = 0;
double CR0_1658 = 0;
double CR1_1659 = 0;
double CBR_1660 = 0;
double CH_1661 = 0;
double CD_1662 = 0;
double CTOP_1663 = 0;
V cvId_1664 = default;
V cvG_1665 = default;
V lensG_1666 = default;
V cvClip_1667 = default;
V cvBody_1668 = default;
V cvIn_1669 = default;
V cvLight_1670 = default;
V cvFoam_1671 = default;
V cvEdge_1672 = default;
V cvRim_1673 = default;
V caus_1674 = default;
V bubs_1675 = default;
V strk_1676 = default;
double nB_1677 = 0;
V blg_1678 = default;
V fng_1679 = default;
V hmp_1680 = default;
V fdr_1681 = default;
V cspr_1682 = default;
double nL_1683 = 0;
V eTop_1684 = default;
V lens_1685 = default;
double cvSfx_1686 = 0;
double cvHit_1687 = 0;
V cvB_1688 = default;
V cvUpd_1689 = default;
V plumeP_1690 = default;
V fallP_1691 = default;
V shakeOff_1692 = default;
V laugh_1693 = default;
V shakeG_1694 = default;
V preScene_1695 = default;
V bigScene_1696 = default;
V boom_1697 = default;
if (_self1564.IsNullish) _self1564 = GlobalV;
crownUpd_1646 = Fn((V _self1698, int _argc1699, V c_1705, V w_1706, V _a1703, V _a1704, V[] _rest1700) => {
MC[] _mc1717 = _mc;
IC[] _ic1716 = _ic;
double up_1707 = 0;
V fall_1708 = default;
double hk_1709 = 0;
double rr_1710 = 0;
double ry_1711 = 0;
double tr_1712 = 0;
V P_1713 = default;
V half_1714 = default;
Tup fr_1715 = default;
if (_self1698.IsNullish) _self1698 = GlobalV;
if ((!(Truthy(GetC(c_1705, "on", ref _ic1716[336]))) || LtN(w_1706, 0D))) {
InvokeC(GetC(c_1705, "b", ref _ic1716[337]), "setAttribute", ref _mc1717[159], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1705, "f", ref _ic1716[338]), "setAttribute", ref _mc1717[160], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1705, "hl", ref _ic1716[339]), "setAttribute", ref _mc1717[161], ((V)("d")), ((V)("")));
return default;
}
up_1707 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1706) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1708 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1706) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1709 = (up_1707 * (1D - (ToNum(fall_1708) * ToNum(fall_1708))));
rr_1710 = (ToNum(GetC(c_1705, "R", ref _ic1716[340])) * ((0.45 + (0.55 * up_1707)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1706) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1711 = (rr_1710 * 0.24);
tr_1712 = (2.5 + (3D * km_1617));
P_1713 = FnTup((V _arrowThis1726, int _argc1718, V a_1724, V h_1725, V _a1722, V _a1723, V[] _rest1719) => {
IC[] _ic1730 = _ic;
double x_1727 = 0;
double y_1728 = 0;
double f_1729 = 0;
x_1727 = (FdLibm.Cos(ToNum(a_1724)) * rr_1710);
y_1728 = (FdLibm.Sin(ToNum(a_1724)) * ry_1711);
f_1729 = (1D + ((0.2 * ToNum(h_1725)) / Max(1D, ToNum(GetC(c_1705, "H", ref _ic1730[341])))));
return new Tup(((V)((LX_1582 + (x_1727 * f_1729)))), ((V)(((WY_1581 + (y_1728 * f_1729)) - ToNum(h_1725)))));
return default;
}, 2, "", true);
if ((GeN(w_1706, 0.42) && !(Truthy(GetC(c_1705, "out", ref _ic1716[342]))))) {
SetC(c_1705, "out", ((V)(1D)), ref _ic1716[343]);
{
double i_1731 = 0;
i_1731 = 0D;
while (true) {
if (!((i_1731 < (2D * ToNum(GetC(c_1705, "n", ref _ic1716[344])))))) break;
double a_1733 = 0;
Tup p_1734 = default;
a_1733 = ((i_1731 / (2D * ToNum(GetC(c_1705, "n", ref _ic1716[345])))) * ToNum(TAU_22));
p_1734 = CallT(P_1713, V.Undef, ((V)(a_1733)), ((V)((ToNum(GetC(c_1705, "H", ref _ic1716[346])) * 0.9))));
Call(spawn_1641, V.Undef, p_1734.Get(0), p_1734.Get(1), ((V)(((FdLibm.Cos(a_1733) * (50D + (140D * km_1617))) * (0.6 + (ToNum(Call(Rq_1629, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1617))) * (0.5 + (ToNum(Call(Rq_1629, V.Undef)) * 0.6))))), ((V)((tr_1712 * 1.1))), ((V)(((WY_1581 + ((FdLibm.Sin(a_1733) * ry_1711) * 1.4)) + 6D))));
i_1731 = (i_1731 + 2D);
}
}
}
if ((hk_1709 < 0.02)) {
InvokeC(GetC(c_1705, "b", ref _ic1716[347]), "setAttribute", ref _mc1717[162], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1705, "f", ref _ic1716[348]), "setAttribute", ref _mc1717[163], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1705, "hl", ref _ic1716[349]), "setAttribute", ref _mc1717[164], ((V)("d")), ((V)("")));
return default;
}
half_1714 = FnTup((V _arrowThis1744, int _argc1735, V a0_1741, V a1_1742, V tips_1743, V _a1740, V[] _rest1736) => {
MC[] _mc1757 = _mc;
IC[] _ic1750 = _ic;
V N_1745 = default;
V @base_1746 = default;
V top_1747 = default;
JsStrBuf tipd_1748 = null;
JsStrBuf d_1749 = null;
N_1745 = GetC(c_1705, "n", ref _ic1750[350]);
@base_1746 = Arr();
top_1747 = Arr();
tipd_1748 = JsStrBuf.Local("");
{
double i_1751 = 0;
i_1751 = 0D;
while (true) {
if (!(Le(((V)(i_1751)), N_1745))) break;
V a_1753 = default;
V spike_1754 = default;
double h_1755 = 0;
V p_1756 = default;
a_1753 = Add(a0_1741, ((V)((((ToNum(a1_1742) - ToNum(a0_1741)) * i_1751) / ToNum(N_1745)))));
spike_1754 = (((i_1751 % 2D) == 0D) ? V.True : V.False);
h_1755 = ((ToNum(GetC(c_1705, "H", ref _ic1750[351])) * hk_1709) * (Truthy(spike_1754) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_1751 * 2.7))), GetC(c_1705, "R", ref _ic1750[352]))))))) : 0.5));
PushC(@base_1746, ref _mc1757[165], Call(P_1713, V.Undef, a_1753, ((V)(0D))));
p_1756 = Call(P_1713, V.Undef, a_1753, ((V)(h_1755)));
PushC(top_1747, ref _mc1757[166], p_1756);
if (Truthy((spike_1754 is var _t1758 && !Truthy(_t1758) ? _t1758 : tips_1743))) {
tipd_1748.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_1756, 0), ((V)(tr_1712))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_1756, 1)) - (tr_1712 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1712)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1712)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1712))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1712)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1712)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1712))))).S(" 0");
}
i_1751++;
}
}
d_1749 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_1746, "map", ref _mc1757[167], Fn((V _arrowThis1766, int _argc1759, V p_1765, V _a1762, V _a1763, V _a1764, V[] _rest1760) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1765, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1765, 1))).End()));
}, 1, "", true)), "join", ref _mc1757[168], ((V)("L")))).End());
{
V i_1767 = default;
i_1767 = N_1745;
while (true) {
if (!(GeN(i_1767, 0D))) break;
V p_1769 = default;
p_1769 = GetK(top_1747, i_1767);
if (SEq(i_1767, N_1745)) {
d_1749.S("L").V(Call(r2_20, V.Undef, GetI(p_1769, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1769, 1)));
} else {
V q_1770 = default;
q_1770 = GetK(top_1747, Add(i_1767, ((V)(1D))));
d_1749.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_1769, 0), GetI(q_1770, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_1769, 1)), ToNum(GetI(q_1770, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1769, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1769, 1)));
}
PostInc(ref i_1767, -1D);
}
}
return new Tup(((V)(string.Concat(d_1749.Str, "Z", tipd_1748.Str))), top_1747);
return default;
}, 3, "", true);
InvokeC(GetC(c_1705, "b", ref _ic1716[353]), "setAttribute", ref _mc1717[169], ((V)("d")), CallT(half_1714, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1709 > 0.5) ? V.True : V.False)).Get(0));
fr_1715 = CallT(half_1714, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1709 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1705, "f", ref _ic1716[354]), "setAttribute", ref _mc1717[170], ((V)("d")), fr_1715.Get(0));
InvokeC(GetC(c_1705, "hl", ref _ic1716[356]), "setAttribute", ref _mc1717[174], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1715.Get(1), "slice", ref _mc1717[171], ((V)(2D)), ((V)((-2D)))), "map", ref _mc1717[172], Fn((V _arrowThis1778, int _argc1771, V p_1777, V _a1774, V _a1775, V _a1776, V[] _rest1772) => {
IC[] _ic1779 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1777, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_1777, 1), ((V)(((ToNum(GetC(c_1705, "H", ref _ic1779[355])) * hk_1709) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc1717[173], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1652 = Fn((V _self1780, int _argc1781, V w_1787, V _a1784, V _a1785, V _a1786, V[] _rest1782) => {
MC[] _mc1798 = _mc;
double up_1788 = 0;
V fall_1789 = default;
double wob_1790 = 0;
double h_1791 = 0;
double wb_1792 = 0;
double wn_1793 = 0;
double rh_1794 = 0;
if (_self1780.IsNullish) _self1780 = GlobalV;
if (((H2_1621 <= 0D) || LtN(w_1787, 0D))) {
return default;
}
up_1788 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1787) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1789 = Call(cl_18, V.Undef, ((V)((((ToNum(w_1787) - HOLD_1626) + T2_1625) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_1790 = ((GtN(w_1787, 0.42) && LtN(w_1787, (HOLD_1626 - T2_1625))) ? (FdLibm.Sin((ToNum(w_1787) * 34D)) * 3D) : 0D);
h_1791 = (((H2_1621 * up_1788) * (1D - (ToNum(fall_1789) * ToNum(fall_1789)))) + wob_1790);
if ((GeN(w_1787, (HOLD_1626 - T2_1625)) && !(NumTruthy(headOut_1650)))) {
double rh_1795 = 0;
headOut_1650 = 1D;
rh_1795 = (WC_1622 * 0.7);
Call(spawn_1641, V.Undef, ((V)(LX_1582)), ((V)(((WY_1581 - H2_1621) + rh_1795))), ((V)(((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1617)))), ((V)(rh_1795)), ((V)((WY_1581 + 4D))));
{
double i_1796 = 0;
i_1796 = 0D;
while (true) {
if (!((i_1796 < (6D + (8D * km_1617))))) break;
Call(spawn_1641, V.Undef, ((V)((LX_1582 + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * WC_1622)))), ((V)(((WY_1581 - H2_1621) + rh_1795))), ((V)(((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * (160D + (200D * km_1617))))), ((V)((-(60D + (ToNum(Call(Rq_1629, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1629, V.Undef)) * 3.5)))), ((V)(((WY_1581 - 10D) + (ToNum(Call(Rq_1629, V.Undef)) * 40D)))));
i_1796++;
}
}
}
if ((h_1791 < 4D)) {
InvokeC(colE_1647, "setAttribute", ref _mc1798[175], ((V)("d")), ((V)("")));
InvokeC(colC_1648, "setAttribute", ref _mc1798[176], ((V)("d")), ((V)("")));
InvokeC(colH_1649, "setAttribute", ref _mc1798[177], ((V)("d")), ((V)("")));
return default;
}
wb_1792 = (WC_1622 * (1.1 + (0.7 * ToNum(fall_1789))));
wn_1793 = ((WC_1622 * 0.56) * (1D - (0.25 * ToNum(fall_1789))));
rh_1794 = (NumTruthy(headOut_1650) ? (wn_1793 * 0.95) : (WC_1622 * 0.7));
InvokeC(colE_1647, "setAttribute", ref _mc1798[178], ((V)("d")), Call(colD_1651, V.Undef, ((V)(h_1791)), ((V)(wb_1792)), ((V)(wn_1793)), ((V)(rh_1794)), ((V)(0D))));
InvokeC(colC_1648, "setAttribute", ref _mc1798[179], ((V)("d")), Call(colD_1651, V.Undef, ((V)((h_1791 * 0.92))), ((V)((wb_1792 * 0.4))), ((V)((wn_1793 * 0.38))), ((V)((rh_1794 * 0.42))), ((V)(((-wn_1793) * 0.2)))));
InvokeC(colH_1649, "setAttribute", ref _mc1798[180], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1582 - (wn_1793 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1581 - (h_1791 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1582 - (wn_1793 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1581 - h_1791) + (rh_1794 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1654 = Fn((V _self1799, int _argc1800, V u_1806, V dt_1807, V _a1804, V _a1805, V[] _rest1801) => {
MC[] _mc1811 = _mc;
IC[] _ic1812 = _ic;
double w_1808 = 0;
V fo_1809 = default;
double fs_1810 = 0;
if (_self1799.IsNullish) _self1799 = GlobalV;
w_1808 = (ToNum(u_1806) - HSTOP_1618);
su_1643 = u_1806;
fo_1809 = (LtN(u_1806, HSTOP_1618) ? Call(cl_18, V.Undef, ((V)((ToNum(u_1806) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_1810 = (((0.35 + (0.65 * ToNum(fo_1809))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_1808 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1617)));
InvokeC(foam_1635, "setAttribute", ref _mc1811[181], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1582).S(" ").N((WY_1581 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_1810)))).S(")").End())));
InvokeC(foam_1635, "setAttribute", ref _mc1811[182], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_1809) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1808 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1636, "setAttribute", ref _mc1811[183], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((40D + (60D * km_1617)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1808 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1636, "setAttribute", ref _mc1811[184], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((9D + (12D * km_1617)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1808 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1636, "setAttribute", ref _mc1811[185], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1808 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_1808 > 0D) ? 1D : 0D))))));
if ((w_1808 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_664, "fan", ref _ic1812[357])))) {
double n_1813 = 0;
SetC(st_664, "fan", ((V)(1D)), ref _ic1812[358]);
n_1813 = Round((10D + (40D * km_1617)));
{
double i_1814 = 0;
i_1814 = 0D;
while (true) {
if (!((i_1814 < n_1813))) break;
double a_1816 = 0;
double sp_1817 = 0;
a_1816 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 2.3));
sp_1817 = ((150D + (380D * km_1617)) * (0.4 + (ToNum(Call(Rq_1629, V.Undef)) * 0.8)));
Call(spawn_1641, V.Undef, ((V)((LX_1582 + (FdLibm.Cos(a_1816) * 12D)))), ((V)((WY_1581 - 6D))), ((V)((FdLibm.Cos(a_1816) * sp_1817))), ((V)((FdLibm.Sin(a_1816) * sp_1817))), ((V)((2.5 + (ToNum(Call(Rq_1629, V.Undef)) * (3D + (4D * km_1617)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_1816) * sp_1817)) > 220D) ? ((WY_1581 + 50D) + (ToNum(Call(Rq_1629, V.Undef)) * 90D)) : ((WY_1581 - 12D) + (ToNum(Call(Rq_1629, V.Undef)) * 36D))))));
i_1814++;
}
}
}
InvokeC(crowns_1645, "forEach", ref _mc1811[186], Fn((V _arrowThis1825, int _argc1818, V c_1824, V _a1821, V _a1822, V _a1823, V[] _rest1819) => {
IC[] _ic1826 = _ic;
return Call(crownUpd_1646, V.Undef, c_1824, ((V)(((w_1808 - ToNum(GetC(c_1824, "t0", ref _ic1826[359]))) * ToNum((GetC(c_1824, "sp", ref _ic1826[360]) is var _t1827 && Truthy(_t1827) ? _t1827 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1652, V.Undef, ((V)((w_1808 - T2_1625))));
InvokeC(srings_1637, "forEach", ref _mc1811[191], Fn((V _arrowThis1835, int _argc1828, V r_1834, V _a1831, V _a1832, V _a1833, V[] _rest1829) => {
MC[] _mc1839 = _mc;
IC[] _ic1838 = _ic;
double q_1836 = 0;
double rr_1837 = 0;
q_1836 = (w_1808 - ToNum(GetC(r_1834, "d0", ref _ic1838[361])));
if (((q_1836 < 0D) || (GtN(GetC(r_1834, "d0", ref _ic1838[362]), 0.5) && (H2_1621 <= 0D)))) {
return default;
}
rr_1837 = (14D + ((((RX_1577 - IR_1580) - 24D) * (1D - FdLibm.Exp(((-q_1836) * 2.2)))) * (GtN(GetC(r_1834, "d0", ref _ic1838[363]), 0.5) ? 0.7 : 1D)));
InvokeC(GetC(r_1834, "e", ref _ic1838[364]), "setAttribute", ref _mc1839[187], ((V)("rx")), Call(r2_20, V.Undef, ((V)(rr_1837))));
InvokeC(GetC(r_1834, "e", ref _ic1838[365]), "setAttribute", ref _mc1839[188], ((V)("ry")), Call(r2_20, V.Undef, ((V)((rr_1837 * 0.2)))));
InvokeC(GetC(r_1834, "e", ref _ic1838[366]), "setAttribute", ref _mc1839[189], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_1836 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(GetC(r_1834, "e", ref _ic1838[367]), "setAttribute", ref _mc1839[190], ((V)("stroke-width")), Call(r2_20, V.Undef, ((V)((3.5 - (2D * ToNum(Call(cl_18, V.Undef, ((V)((q_1836 / 1.5))), ((V)(0D)), ((V)(1D))))))))));
return default;
}, 1, "", true));
{
foreach (V _k1840 in new JsIter(drops_1640)) {
V q_1841 = default;
q_1841 = _k1840;
double sp_1842 = 0;
double sx_1843 = 0;
if (!(Truthy(GetC(q_1841, "on", ref _ic1812[368])))) {
continue;
}
OpSetC(q_1841, "vy", 0, ((V)((900D * ToNum(dt_1807)))), ref _ic1812[369]);
OpSetC(q_1841, "x", 0, ((V)((ToNum(GetC(q_1841, "vx", ref _ic1812[370])) * ToNum(dt_1807)))), ref _ic1812[371]);
OpSetC(q_1841, "y", 0, ((V)((ToNum(GetC(q_1841, "vy", ref _ic1812[372])) * ToNum(dt_1807)))), ref _ic1812[373]);
if ((GtN(GetC(q_1841, "vy", ref _ic1812[374]), 0D) && Ge(GetC(q_1841, "y", ref _ic1812[375]), GetC(q_1841, "ly", ref _ic1812[376])))) {
SetC(q_1841, "on", ((V)(0D)), ref _ic1812[377]);
SetC(GetC(GetC(q_1841, "g", ref _ic1812[378]), "style", ref _ic1812[379]), "display", ((V)("none")), ref _ic1812[380]);
if (!(Truthy(GetC(q_1841, "ns", ref _ic1812[381])))) {
Call(land_1644, V.Undef, GetC(q_1841, "x", ref _ic1812[382]), GetC(q_1841, "ly", ref _ic1812[383]));
}
continue;
}
sp_1842 = Hypot(ToNum(GetC(q_1841, "vx", ref _ic1812[384])), ToNum(GetC(q_1841, "vy", ref _ic1812[385])));
sx_1843 = (1D + Min(0.7, (sp_1842 / 1000D)));
InvokeC(GetC(q_1841, "g", ref _ic1812[390]), "setAttribute", ref _mc1811[192], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1841, "x", ref _ic1812[386]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_1841, "y", ref _ic1812[387]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_1841, "vy", ref _ic1812[388])), ToNum(GetC(q_1841, "vx", ref _ic1812[389]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_1843)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_1843))))).S(")").End())));
}
}
InvokeC(minis_1638, "forEach", ref _mc1811[199], Fn((V _arrowThis1851, int _argc1844, V o_1850, V _a1847, V _a1848, V _a1849, V[] _rest1845) => {
MC[] _mc1854 = _mc;
IC[] _ic1853 = _ic;
double q_1852 = 0;
q_1852 = (ToNum(su_1643) - ToNum(GetC(o_1850, "t0", ref _ic1853[391])));
if ((q_1852 > 0.6)) {
if ((q_1852 < 0.7)) {
InvokeC(GetC(o_1850, "e", ref _ic1853[392]), "setAttribute", ref _mc1854[193], ((V)("opacity")), ((V)(0D)));
}
return default;
}
InvokeC(GetC(o_1850, "e", ref _ic1853[394]), "setAttribute", ref _mc1854[194], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1850, "x", ref _ic1853[393])));
InvokeC(GetC(o_1850, "e", ref _ic1853[396]), "setAttribute", ref _mc1854[195], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1850, "y", ref _ic1853[395])));
InvokeC(GetC(o_1850, "e", ref _ic1853[397]), "setAttribute", ref _mc1854[196], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + ((20D * q_1852) / 0.6))))));
InvokeC(GetC(o_1850, "e", ref _ic1853[398]), "setAttribute", ref _mc1854[197], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((3D + ((20D * q_1852) / 0.6)) * 0.28)))));
InvokeC(GetC(o_1850, "e", ref _ic1853[399]), "setAttribute", ref _mc1854[198], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_1852 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1639, "forEach", ref _mc1811[206], Fn((V _arrowThis1862, int _argc1855, V o_1861, V _a1858, V _a1859, V _a1860, V[] _rest1856) => {
MC[] _mc1866 = _mc;
IC[] _ic1865 = _ic;
double q_1863 = 0;
V g_1864 = default;
q_1863 = (ToNum(su_1643) - ToNum(GetC(o_1861, "t0", ref _ic1865[400])));
if ((q_1863 > 1.2)) {
if ((q_1863 < 1.3)) {
InvokeC(GetC(o_1861, "e", ref _ic1865[401]), "setAttribute", ref _mc1866[200], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_1864 = Call(cl_18, V.Undef, ((V)((q_1863 / 0.08))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(o_1861, "e", ref _ic1865[403]), "setAttribute", ref _mc1866[201], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1861, "x", ref _ic1865[402])));
InvokeC(GetC(o_1861, "e", ref _ic1865[405]), "setAttribute", ref _mc1866[202], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1861, "y", ref _ic1865[404])));
InvokeC(GetC(o_1861, "e", ref _ic1865[406]), "setAttribute", ref _mc1866[203], ((V)("rx")), Call(r2_20, V.Undef, ((V)((9D * ToNum(g_1864))))));
InvokeC(GetC(o_1861, "e", ref _ic1865[407]), "setAttribute", ref _mc1866[204], ((V)("ry")), Call(r2_20, V.Undef, ((V)((3D * ToNum(g_1864))))));
InvokeC(GetC(o_1861, "e", ref _ic1865[408]), "setAttribute", ref _mc1866[205], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_1863 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1689, V.Undef, ((V)(w_1808)), dt_1807);
if (Truthy(bow_1653)) {
InvokeC(bow_1653, "setAttribute", ref _mc1811[207], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_1808 - ((CV_1623 >= 1D) ? CD_1662 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1689 = Fn((V _self1867, int _argc1868, V w_1874, V dt_1875, V _a1872, V _a1873, V[] _rest1869) => {
MC[] _mc1886 = _mc;
IC[] _ic1885 = _ic;
double tau_1876 = 0;
V body_1877 = default;
V edge_1878 = default;
V rim_1879 = default;
if (_self1867.IsNullish) _self1867 = GlobalV;
{
foreach (V _k1880 in new JsIter(lens_1685)) {
V q_1881 = default;
q_1881 = _k1880;
double tau_1882 = 0;
double s_1883 = 0;
double sc_1884 = 0;
tau_1882 = (ToNum(w_1874) - ToNum(GetC(q_1881, "ta", ref _ic1885[409])));
if ((tau_1882 < 0D)) {
continue;
}
if (Gt(((V)(tau_1882)), GetC(q_1881, "life", ref _ic1885[410]))) {
if (!(Truthy(GetC(q_1881, "gone", ref _ic1885[411])))) {
SetC(q_1881, "gone", ((V)(1D)), ref _ic1885[412]);
InvokeC(GetC(q_1881, "g", ref _ic1885[413]), "setAttribute", ref _mc1886[208], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_1883 = ((ToNum(GetC(q_1881, "v0", ref _ic1885[414])) * tau_1882) + (((0.5 * ToNum(GetC(q_1881, "a", ref _ic1885[415]))) * tau_1882) * tau_1882));
sc_1884 = ((tau_1882 < 0.08) ? (1.25 - ((0.25 * tau_1882) / 0.08)) : 1D);
InvokeC(GetC(q_1881, "g", ref _ic1885[419]), "setAttribute", ref _mc1886[209], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_1881, "x", ref _ic1885[416]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_1882 * 5D))), GetC(q_1881, "ph", ref _ic1885[417])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_1881, "y0", ref _ic1885[418]), ((V)(s_1883))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_1884)))).S(")").End())));
InvokeC(GetC(q_1881, "g", ref _ic1885[421]), "setAttribute", ref _mc1886[210], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_1881, "life", ref _ic1885[420])) - tau_1882) / 0.35))), ((V)(0D)), ((V)(1D)))));
InvokeC(GetC(q_1881, "tr", ref _ic1885[422]), "setAttribute", ref _mc1886[211], ((V)("d")), ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, ((V)((-Min(s_1883, 90D)))))).S("L0 0").End())));
}
}
if ((CV_1623 <= 0D)) {
return default;
}
if ((LtN(w_1874, CR0_1658) || GtN(w_1874, (CD_1662 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1665, "style", ref _ic1885[423]), "display", ref _ic1885[424]), "none")) {
SetC(GetC(cvG_1665, "style", ref _ic1885[425]), "display", ((V)("none")), ref _ic1885[426]);
}
return default;
}
SetC(GetC(cvG_1665, "style", ref _ic1885[427]), "display", ((V)("")), ref _ic1885[428]);
if (!(NumTruthy(cvSfx_1686))) {
cvSfx_1686 = 1D;
InvokeC(SFX_21, "splash", ref _mc1886[212]);
}
if (((!(NumTruthy(cvHit_1687)) && GeN(w_1874, CR1_1659)) && (CV_1623 > 0D))) {
cvHit_1687 = 1D;
InvokeC(SFX_21, "splash", ref _mc1886[213]);
}
tau_1876 = (ToNum(w_1874) - U0_1655);
body_1877 = ((V)(""));
edge_1878 = ((V)(""));
rim_1879 = ((V)(""));
if (LtN(w_1874, F0_1656)) {
V xt_1887 = default;
V xb_1888 = default;
double yT_1889 = 0;
double yB_1890 = 0;
double wb0_1891 = 0;
double wb_1892 = 0;
double wt_1893 = 0;
xt_1887 = Call(cl_18, V.Undef, ((V)((tau_1876 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_1888 = Call(cl_18, V.Undef, ((V)(((tau_1876 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_1889 = (WY_1581 - (((WY_1581 + (0.6 * ToNum(H_586))) * ToNum(xt_1887)) * (1.6 - (0.6 * ToNum(xt_1887)))));
yB_1890 = (WY_1581 - (((WY_1581 + (0.25 * ToNum(H_586))) * ToNum(xb_1888)) * (1.4 - (0.4 * ToNum(xb_1888)))));
wb0_1891 = (((CV_1623 >= 1D) ? 150D : 105D) * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_1876 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_1892 = (wb0_1891 * (1D - (0.55 * ToNum(xb_1888))));
wt_1893 = (wb0_1891 * (1.15 + (((CV_1623 >= 1D) ? 1.9 : 0.8) * ToNum(xt_1887))));
if ((((yB_1890 + 50D) > 0D) && ((yB_1890 - yT_1889) > 2D))) {
V P_1894 = default;
P_1894 = Call(plumeP_1690, V.Undef, ((V)(yT_1889)), ((V)(yB_1890)), ((V)(wb_1892)), ((V)(wt_1893)), w_1874, (LeN(xb_1888, 0D) ? V.True : V.False));
body_1877 = (edge_1878 = GetI(P_1894, 0));
InvokeC(cvFoam_1671, "setAttribute", ref _mc1886[214], ((V)("d")), GetI(P_1894, 1));
InvokeC(cvLight_1670, "setAttribute", ref _mc1886[215], ((V)("d")), GetI(Call(plumeP_1690, V.Undef, ((V)((yT_1889 + (0.14 * (yB_1890 - yT_1889))))), ((V)(yB_1890)), ((V)((wb_1892 * 0.5))), ((V)((wt_1893 * 0.58))), Add(w_1874, ((V)(1.7))), (LeN(xb_1888, 0D) ? V.True : V.False)), 0));
Object_assign(cvB_1688, Lit(ref _sh[43], _ln[43], ((V)(wt_1893)), ((V)(yT_1889))));
} else {
InvokeC(cvFoam_1671, "setAttribute", ref _mc1886[216], ((V)("d")), ((V)("")));
InvokeC(cvLight_1670, "setAttribute", ref _mc1886[217], ((V)("d")), ((V)("")));
SetC(cvB_1688, "top", ((V)((-999D))), ref _ic1885[429]);
}
} else {
V full_1895 = default;
V q_1896 = default;
V qd_1897 = default;
V yT_1898 = default;
V yB_1899 = default;
V F_1900 = default;
InvokeC(cvFoam_1671, "setAttribute", ref _mc1886[218], ((V)("d")), ((V)("")));
InvokeC(cvLight_1670, "setAttribute", ref _mc1886[219], ((V)("d")), ((V)("")));
SetC(cvB_1688, "top", ((V)((-999D))), ref _ic1885[430]);
full_1895 = ((CV_1623 >= 1D) ? V.True : V.False);
q_1896 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1874) - F0_1656) / (F1_1657 - F0_1656)))), ((V)(0D)), ((V)(1D)));
qd_1897 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1874) - CH_1661) / (CD_1662 - CH_1661)))), ((V)(0D)), ((V)(1D)));
yT_1898 = V.Undef;
yB_1899 = V.Undef;
if (Truthy(full_1895)) {
yB_1899 = (LtN(w_1874, F1_1657) ? ((V)(((-70D) + (ToNum(Add(H_586, ((V)(140D)))) * ((0.35 * ToNum(q_1896)) + ((0.65 * ToNum(q_1896)) * ToNum(q_1896))))))) : Add(H_586, ((V)(200D))));
yT_1898 = (LtN(w_1874, CH_1661) ? ((V)((-400D))) : Call(lerp_19, V.Undef, ((V)(CTOP_1663)), Add(H_586, ((V)(110D))), ((V)((ToNum(qd_1897) * ToNum(qd_1897))))));
} else {
double hb_1901 = 0;
double ys_1902 = 0;
hb_1901 = (0.75 * ToNum(H_586));
ys_1902 = (0.52 * ToNum(H_586));
yB_1899 = ((V)((LtN(w_1874, CH_1661) ? (((-70D) + ((ys_1902 + 70D) * ((0.35 * ToNum(q_1896)) + ((0.65 * ToNum(q_1896)) * ToNum(q_1896))))) + (GtN(w_1874, F1_1657) ? ((8D * FdLibm.Sin(((ToNum(w_1874) - F1_1657) * 30D))) * FdLibm.Exp(((-(ToNum(w_1874) - F1_1657)) * 12D))) : 0D)) : (ys_1902 + (((((ToNum(H_586) - ys_1902) + hb_1901) + 110D) * ToNum(qd_1897)) * ToNum(qd_1897))))));
yT_1898 = ((V)((ToNum(yB_1899) - hb_1901)));
}
F_1900 = Call(fallP_1691, V.Undef, ((V)((-40D))), Add(W_585, ((V)(40D))), yT_1898, yB_1899, w_1874);
body_1877 = GetC(F_1900, "body", ref _ic1885[431]);
edge_1878 = Add(GetC(F_1900, "bot", ref _ic1885[432]), GetC(F_1900, "top", ref _ic1885[433]));
rim_1879 = Add(GetC(F_1900, "botIn", ref _ic1885[434]), GetC(F_1900, "topIn", ref _ic1885[435]));
}
InvokeC(fdr_1681, "forEach", ref _mc1886[221], Fn((V _arrowThis1910, int _argc1903, V q_1909, V _a1906, V _a1907, V _a1908, V[] _rest1904) => {
MC[] _mc1914 = _mc;
IC[] _ic1913 = _ic;
double ta_1911 = 0;
double y_1912 = 0;
ta_1911 = (ToNum(w_1874) - ToNum(GetC(q_1909, "t0", ref _ic1913[436])));
if (((ta_1911 < 0D) || GtN(w_1874, (F1_1657 + 0.02)))) {
if (Truthy(GetC(q_1909, "on", ref _ic1913[437]))) {
SetC(q_1909, "on", ((V)(0D)), ref _ic1913[438]);
SetC(GetC(GetC(q_1909, "g", ref _ic1913[439]), "style", ref _ic1913[440]), "display", ((V)("none")), ref _ic1913[441]);
}
return default;
}
y_1912 = (((-20D) + (ToNum(GetC(q_1909, "v", ref _ic1913[442])) * ta_1911)) + ((700D * ta_1911) * ta_1911));
if (Gt(((V)(y_1912)), Add(H_586, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_1909, "on", ref _ic1913[443])))) {
SetC(q_1909, "on", ((V)(1D)), ref _ic1913[444]);
SetC(GetC(GetC(q_1909, "g", ref _ic1913[445]), "style", ref _ic1913[446]), "display", ((V)("")), ref _ic1913[447]);
}
InvokeC(GetC(q_1909, "g", ref _ic1913[449]), "setAttribute", ref _mc1914[220], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1909, "x", ref _ic1913[448]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1912)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_1911 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
InvokeC(cvBody_1668, "setAttribute", ref _mc1886[222], ((V)("d")), body_1877);
InvokeC(cvClip_1667, "setAttribute", ref _mc1886[223], ((V)("d")), body_1877);
InvokeC(cvEdge_1672, "setAttribute", ref _mc1886[224], ((V)("d")), edge_1878);
InvokeC(cvRim_1673, "setAttribute", ref _mc1886[225], ((V)("d")), rim_1879);
InvokeC(caus_1674, "forEach", ref _mc1886[228], Fn((V _arrowThis1922, int _argc1915, V c_1921, V _a1918, V _a1919, V _a1920, V[] _rest1916) => {
MC[] _mc1924 = _mc;
IC[] _ic1923 = _ic;
OpSetC(c_1921, "x", 0, ((V)((ToNum(GetC(c_1921, "vx", ref _ic1923[450])) * ToNum(dt_1875)))), ref _ic1923[451]);
if (LtN(GetC(c_1921, "x", ref _ic1923[452]), (-120D))) {
OpSetC(c_1921, "x", 0, Add(W_585, ((V)(240D))), ref _ic1923[453]);
}
if (Gt(GetC(c_1921, "x", ref _ic1923[454]), Add(W_585, ((V)(120D))))) {
OpSetC(c_1921, "x", 1, Add(W_585, ((V)(240D))), ref _ic1923[455]);
}
InvokeC(GetC(c_1921, "e", ref _ic1923[457]), "setAttribute", ref _mc1924[226], ((V)("cx")), Call(r2_20, V.Undef, GetC(c_1921, "x", ref _ic1923[456])));
InvokeC(GetC(c_1921, "e", ref _ic1923[460]), "setAttribute", ref _mc1924[227], ((V)("cy")), Call(r2_20, V.Undef, Add(GetC(c_1921, "y", ref _ic1923[458]), ((V)((6D * FdLibm.Sin(((ToNum(w_1874) * 3D) + (ToNum(GetC(c_1921, "x", ref _ic1923[459])) * 0.01)))))))));
return default;
}, 1, "", true));
InvokeC(bubs_1675, "forEach", ref _mc1886[231], Fn((V _arrowThis1932, int _argc1925, V b_1931, V _a1928, V _a1929, V _a1930, V[] _rest1926) => {
MC[] _mc1934 = _mc;
IC[] _ic1933 = _ic;
OpSetC(b_1931, "y", 0, ((V)((ToNum((LtN(w_1874, F1_1657) ? ((V)(700D)) : GetC(b_1931, "vy", ref _ic1933[461]))) * ToNum(dt_1875)))), ref _ic1933[462]);
if (LtN(GetC(b_1931, "y", ref _ic1933[463]), (-20D))) {
OpSetC(b_1931, "y", 0, Add(H_586, ((V)(60D))), ref _ic1933[464]);
}
if (Gt(GetC(b_1931, "y", ref _ic1933[465]), Add(H_586, ((V)(40D))))) {
OpSetC(b_1931, "y", 1, Add(H_586, ((V)(60D))), ref _ic1933[466]);
}
InvokeC(GetC(b_1931, "e", ref _ic1933[469]), "setAttribute", ref _mc1934[229], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(b_1931, "x", ref _ic1933[467]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_1874) * 7D))), GetC(b_1931, "ph", ref _ic1933[468]))))))))));
InvokeC(GetC(b_1931, "e", ref _ic1933[471]), "setAttribute", ref _mc1934[230], ((V)("cy")), Call(r2_20, V.Undef, GetC(b_1931, "y", ref _ic1933[470])));
return default;
}, 1, "", true));
InvokeC(strk_1676, "forEach", ref _mc1886[233], Fn((V _arrowThis1942, int _argc1935, V s_1941, V _a1938, V _a1939, V _a1940, V[] _rest1936) => {
MC[] _mc1946 = _mc;
IC[] _ic1945 = _ic;
V fl_1943 = default;
V L_1944 = default;
fl_1943 = (LtN(w_1874, (F1_1657 + 0.08)) ? V.True : V.False);
L_1944 = (Truthy(fl_1943) ? ((V)((ToNum(GetC(s_1941, "l", ref _ic1945[472])) * 1.8))) : GetC(s_1941, "l", ref _ic1945[473]));
OpSetC(s_1941, "y", 0, ((V)(((Truthy(fl_1943) ? 1100D : (-90D)) * ToNum(dt_1875)))), ref _ic1945[474]);
if (LtN(GetC(s_1941, "y", ref _ic1945[475]), ((-ToNum(GetC(s_1941, "l", ref _ic1945[476]))) * 2D))) {
OpSetC(s_1941, "y", 0, Add(H_586, ((V)((ToNum(GetC(s_1941, "l", ref _ic1945[477])) * 4D)))), ref _ic1945[478]);
}
if (Gt(GetC(s_1941, "y", ref _ic1945[479]), Add(H_586, GetC(s_1941, "l", ref _ic1945[480])))) {
OpSetC(s_1941, "y", 1, Add(H_586, ((V)((ToNum(GetC(s_1941, "l", ref _ic1945[481])) * 4D)))), ref _ic1945[482]);
}
InvokeC(GetC(s_1941, "e", ref _ic1945[485]), "setAttribute", ref _mc1946[232], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(s_1941, "x", ref _ic1945[483]))).S(" ").V(Call(r2_20, V.Undef, GetC(s_1941, "y", ref _ic1945[484]))).S("q").N((Truthy(fl_1943) ? 3D : 12D)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(L_1944) * 0.5))))).S(" 0 ").V(Call(r2_20, V.Undef, L_1944)).End())));
return default;
}, 1, "", true));
InvokeC(cspr_1682, "forEach", ref _mc1886[238], Fn((V _arrowThis1955, int _argc1947, V q_1953, V i_1954, V _a1951, V _a1952, V[] _rest1948) => {
MC[] _mc1960 = _mc;
IC[] _ic1957 = _ic;
double tl_1956 = 0;
tl_1956 = ((U0_1655 + 0.03) + ((0.2 * ToNum(i_1954)) / ToNum(GetLen(cspr_1682))));
if ((((!(Truthy(GetC(q_1953, "on", ref _ic1957[486]))) && LtN(w_1874, F0_1656)) && GtN(GetC(cvB_1688, "top", ref _ic1957[487]), (-10D))) && GeN(w_1874, tl_1956))) {
double x_1958 = 0;
x_1958 = (PX_1575 + ((((ToNum(Call(Rq_1629, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1688, "bw", ref _ic1957[488]))) * 0.9));
Object_assign(q_1953, Lit(ref _sh[44], _ln[44], ((V)(1D)), w_1874, ((V)(x_1958)), ((V)((ToNum(GetC(cvB_1688, "top", ref _ic1957[489])) - 6D))), ((V)((((x_1958 - PX_1575) * 1.4) + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1629, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_1953, "on", ref _ic1957[490]), 1D)) {
double g_1959 = 0;
OpSetC(q_1953, "vy", 0, ((V)((900D * ToNum(dt_1875)))), ref _ic1957[491]);
OpSetC(q_1953, "x", 0, ((V)((ToNum(GetC(q_1953, "vx", ref _ic1957[492])) * ToNum(dt_1875)))), ref _ic1957[493]);
OpSetC(q_1953, "y", 0, ((V)((ToNum(GetC(q_1953, "vy", ref _ic1957[494])) * ToNum(dt_1875)))), ref _ic1957[495]);
g_1959 = (1D + ((ToNum(w_1874) - ToNum(GetC(q_1953, "t0", ref _ic1957[496]))) * 2D));
if ((((ToNum(w_1874) - ToNum(GetC(q_1953, "t0", ref _ic1957[497]))) > 0.7) || Gt(GetC(q_1953, "y", ref _ic1957[498]), Add(H_586, ((V)(30D)))))) {
SetC(q_1953, "on", ((V)(2D)), ref _ic1957[499]);
InvokeC(GetC(q_1953, "e", ref _ic1957[500]), "setAttribute", ref _mc1960[234], ((V)("cy")), ((V)((-99D))));
} else {
InvokeC(GetC(q_1953, "e", ref _ic1957[502]), "setAttribute", ref _mc1960[235], ((V)("cx")), Call(r2_20, V.Undef, GetC(q_1953, "x", ref _ic1957[501])));
InvokeC(GetC(q_1953, "e", ref _ic1957[504]), "setAttribute", ref _mc1960[236], ((V)("cy")), Call(r2_20, V.Undef, GetC(q_1953, "y", ref _ic1957[503])));
InvokeC(GetC(q_1953, "e", ref _ic1957[507]), "setAttribute", ref _mc1960[237], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1953, "x", ref _ic1957[505])) * (1D - g_1959)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1953, "y", ref _ic1957[506])) * (1D - g_1959)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(g_1959)))).S(")").End())));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1690 = FnTup((V _self1961, int _argc1962, V yT_1968, V yB_1969, V wb_1970, V wt_1971, V[] _rest1963) => {
MC[] _mc1993 = _mc;
V P_1974 = default;
V C_1975 = default;
double hg_1976 = 0;
V hw_1977 = default;
V mid_1978 = default;
V N_1979 = default;
JsStrBuf d_1980 = null;
JsStrBuf f_1981 = null;
V w_1972 = default;
V att_1973 = default;
if (_self1961.IsNullish) _self1961 = GlobalV;
w_1972 = (_argc1962 > 4 ? _rest1963[0] : V.Undef);
att_1973 = (_argc1962 > 5 ? _rest1963[1] : V.Undef);
P_1974 = Arr();
C_1975 = Arr();
hg_1976 = Max(1D, (ToNum(yB_1969) - ToNum(yT_1968)));
hw_1977 = Fn((V _arrowThis1989, int _argc1982, V s_1988, V _a1985, V _a1986, V _a1987, V[] _rest1983) => {
return Add(Add(wb_1970, ((V)(((ToNum(wt_1971) - ToNum(wb_1970)) * Pow(ToNum(s_1988), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_1988) * 8D) + (ToNum(w_1972) * 13D)))))));
}, 1, "", true);
{
double i_1990 = 0;
i_1990 = 0D;
while (true) {
if (!((i_1990 <= 12D))) break;
double a_1992 = 0;
a_1992 = ((i_1990 / 12D) * System.Math.PI);
PushC(P_1974, ref _mc1993[239], Arr(((V)((PX_1575 + (FdLibm.Cos(a_1992) * ToNum(wb_1970))))), Add(yB_1969, ((V)((FdLibm.Sin(a_1992) * (Truthy(att_1973) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_1990 * 1.7) + (ToNum(w_1972) * 6D)))))))))))));
i_1990++;
}
}
{
double i_1994 = 0;
i_1994 = 1D;
while (true) {
if (!((i_1994 <= 8D))) break;
PushC(P_1974, ref _mc1993[240], Arr(((V)((PX_1575 - ToNum(Call(hw_1977, V.Undef, ((V)((i_1994 / 8D)))))))), ((V)((ToNum(yB_1969) - ((hg_1976 * i_1994) / 8D))))));
i_1994++;
}
}
{
double i_1996 = 0;
i_1996 = 0D;
while (true) {
if (!((i_1996 <= 30D))) break;
double u_1998 = 0;
double lump_1999 = 0;
double pt_2000 = 0;
V p_2001 = default;
u_1998 = (i_1996 / 30D);
lump_1999 = System.Math.Abs(FdLibm.Sin((((u_1998 * System.Math.PI) * 4.5) + (ToNum(w_1972) * 2.2))));
pt_2000 = Pow((1D - lump_1999), 10D);
p_2001 = Arr(((V)((PX_1575 + ((((u_1998 * 2D) - 1D) * ToNum(Call(hw_1977, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_1968) - (12D * FdLibm.Sin((u_1998 * System.Math.PI)))) - (20D * lump_1999)) - (26D * pt_2000)))));
PushC(P_1974, ref _mc1993[241], p_2001);
PushC(C_1975, ref _mc1993[242], p_2001);
i_1996++;
}
}
{
double i_2002 = 0;
i_2002 = 8D;
while (true) {
if (!((i_2002 >= 1D))) break;
PushC(P_1974, ref _mc1993[243], Arr(Add(((V)(PX_1575)), Call(hw_1977, V.Undef, ((V)((i_2002 / 8D))))), ((V)((ToNum(yB_1969) - ((hg_1976 * i_2002) / 8D))))));
i_2002--;
}
}
mid_1978 = Fn((V _arrowThis2012, int _argc2004, V p_2010, V q_2011, V _a2008, V _a2009, V[] _rest2005) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2010, 0), GetI(q_2011, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2010, 1), GetI(q_2011, 1))) / 2D))))).End()));
}, 2, "", true);
N_1979 = GetLen(P_1974);
d_1980 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_1978, V.Undef, GetI(P_1974, 0), GetI(P_1974, 1))).End());
{
double i_2013 = 0;
i_2013 = 1D;
while (true) {
if (!(Le(((V)(i_2013)), N_1979))) break;
V p_2015 = default;
p_2015 = GetIdx(P_1974, (i_2013 % ToNum(N_1979)));
d_1980.S("Q").V(Call(r2_20, V.Undef, GetI(p_2015, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2015, 1))).S(" ").V(Call(mid_1978, V.Undef, p_2015, GetIdx(P_1974, ((i_2013 + 1D) % ToNum(N_1979)))));
i_2013++;
}
}
f_1981 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_1975, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_1975, 0), 1))).End());
{
double i_2016 = 0;
i_2016 = 1D;
while (true) {
if (!((i_2016 < (ToNum(GetLen(C_1975)) - 1D)))) break;
f_1981.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_1975, i_2016), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_1975, i_2016), 1))).S(" ").V(Call(mid_1978, V.Undef, GetIdx(C_1975, i_2016), GetIdx(C_1975, (i_2016 + 1D))));
i_2016++;
}
}
return new Tup(((V)(string.Concat(d_1980.Str, "Z"))), ((V)(f_1981.Str)));
return default;
}, 6, "plumeP", false);
fallP_1691 = Fn((V _self2018, int _argc2019, V xL_2025, V xR_2026, V yT_2027, V yB_2028, V[] _rest2020) => {
MC[] _mc2054 = _mc;
IC[] _ic2047 = _ic;
double wd_2030 = 0;
double N_2031 = 0;
V bt_2032 = default;
V tp_2033 = default;
V pl_2034 = default;
V on_2035 = default;
V bo_2036 = default;
V w_2029 = default;
if (_self2018.IsNullish) _self2018 = GlobalV;
w_2029 = (_argc2019 > 4 ? _rest2020[0] : V.Undef);
wd_2030 = (ToNum(xR_2026) - ToNum(xL_2025));
N_2031 = Round((wd_2030 / 3.5));
bt_2032 = Arr();
tp_2033 = Arr();
{
double i_2037 = 0;
i_2037 = 0D;
while (true) {
if (!((i_2037 <= N_2031))) break;
double u_2039 = 0;
V x_2040 = default;
double b_2041 = 0;
double f_2042 = 0;
double hu_2043 = 0;
u_2039 = (i_2037 / N_2031);
x_2040 = Add(xL_2025, ((V)((wd_2030 * u_2039))));
b_2041 = 0D;
f_2042 = 0D;
hu_2043 = 0D;
{
foreach (V _k2044 in new JsIter(blg_1678)) {
V q_2045 = default;
q_2045 = _k2044;
double d_2046 = 0;
d_2046 = ((u_2039 - ToNum(GetC(q_2045, "u", ref _ic2047[508]))) / ToNum(GetC(q_2045, "r", ref _ic2047[509])));
if (((d_2046 * d_2046) < 1D)) {
b_2041 = Max(b_2041, (ToNum(GetC(q_2045, "A", ref _ic2047[510])) * System.Math.Sqrt((1D - (d_2046 * d_2046)))));
}
}
}
{
foreach (V _k2048 in new JsIter(fng_1679)) {
V q_2049 = default;
q_2049 = _k2048;
double d_2050 = 0;
d_2050 = (((u_2039 - ToNum(GetC(q_2049, "u", ref _ic2047[511]))) * wd_2030) / ToNum(GetC(q_2049, "w", ref _ic2047[512])));
if (((d_2050 * d_2050) < 1D)) {
f_2042 = Max(f_2042, ((ToNum(GetC(q_2049, "L", ref _ic2047[513])) - ToNum(GetC(q_2049, "w", ref _ic2047[514]))) + (ToNum(GetC(q_2049, "w", ref _ic2047[515])) * System.Math.Sqrt((1D - (d_2050 * d_2050))))));
}
}
}
{
foreach (V _k2051 in new JsIter(hmp_1680)) {
V q_2052 = default;
q_2052 = _k2051;
double d_2053 = 0;
d_2053 = ((u_2039 - ToNum(GetC(q_2052, "u", ref _ic2047[516]))) / ToNum(GetC(q_2052, "r", ref _ic2047[517])));
if (((d_2053 * d_2053) < 1D)) {
hu_2043 = Max(hu_2043, (ToNum(GetC(q_2052, "A", ref _ic2047[518])) * System.Math.Sqrt((1D - (d_2053 * d_2053)))));
}
}
}
PushC(bt_2032, ref _mc2054[244], Arr(x_2040, Add(Add(yB_2028, ((V)(Max(b_2041, f_2042)))), ((V)((3D * FdLibm.Sin(((u_2039 * 23D) + (ToNum(w_2029) * 9D)))))))));
PushC(tp_2033, ref _mc2054[245], Arr(x_2040, ((V)(((ToNum(yT_2027) - hu_2043) + (3D * FdLibm.Sin(((u_2039 * 17D) - (ToNum(w_2029) * 6D)))))))));
i_2037++;
}
}
pl_2034 = Fn((V _arrowThis2063, int _argc2055, V a_2061, V dy_2062, V _a2059, V _a2060, V[] _rest2056) => {
MC[] _mc2073 = _mc;
return InvokeC(InvokeC(a_2061, "map", ref _mc2073[246], Fn((V _arrowThis2072, int _argc2064, V p_2070, V i_2071, V _a2068, V _a2069, V[] _rest2065) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_2071) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_2070, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2070, 1), dy_2062))).End()));
}, 2, "", true)), "join", ref _mc2073[247], ((V)("")));
}, 2, "", true);
on_2035 = (GtN(yT_2027, (-60D)) ? V.True : V.False);
bo_2036 = (Lt(yB_2028, Add(H_586, ((V)(120D)))) ? V.True : V.False);
return Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().V(Add(Call(pl_2034, V.Undef, bt_2032, ((V)(0D))), InvokeC(Call(pl_2034, V.Undef, InvokeC(InvokeC(tp_2033, "slice", ref _mc2054[248]), "reverse", ref _mc2054[249]), ((V)(0D))), "replace", ref _mc2054[250], ((V)("M")), ((V)("L"))))).S("Z").End())), (Truthy(bo_2036) ? Call(pl_2034, V.Undef, bt_2032, ((V)(0D))) : ((V)(""))), (Truthy(on_2035) ? Call(pl_2034, V.Undef, tp_2033, ((V)(0D))) : ((V)(""))), (Truthy(bo_2036) ? Call(pl_2034, V.Undef, bt_2032, ((V)((-9D)))) : ((V)(""))), (Truthy(on_2035) ? Call(pl_2034, V.Undef, tp_2033, ((V)(9D))) : ((V)(""))));
return default;
}, 5, "fallP", false);
preScene_1695 = Fn((V _self2074, int _argc2075, V LV_2081, V _a2078, V _a2079, V _a2080, V[] _rest2076) => {
MC[] _mc2102 = _mc;
IC[] _ic2101 = _ic;
V G_2082 = default;
V BG_2083 = default;
V shad_2084 = default;
V fl_2085 = default;
V fr2_2086 = default;
V pins_2087 = default;
V bEl_2088 = default;
V bR_2089 = default;
V hand_2090 = default;
V ball_2091 = default;
double tossN_2092 = 0;
double s1_2093 = 0;
V committed_2094 = default;
V mk_2095 = default;
V notes_2096 = default;
double noteN_2097 = 0;
double noteT_2098 = 0;
double splT_2099 = 0;
V eo_2100 = default;
if (_self2074.IsNullish) _self2074 = GlobalV;
G_2082 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
BG_2083 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_610, "insertBefore", ref _mc2102[251], BG_2083, GetC(scF_610, "firstChild", ref _ic2101[519]));
shad_2084 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[46], _ln[46], ((V)(LX_1582)), ((V)((WY_1581 - 7D))), ((V)(2D)), ((V)(1D)), ((V)("#0b3a78")), ((V)(0D))), scB_602);
fl_2085 = InvokeC(friends_659, "find", ref _mc2102[252], Fn((V _arrowThis2110, int _argc2103, V f_2109, V _a2106, V _a2107, V _a2108, V[] _rest2104) => {
IC[] _ic2111 = _ic;
return ((!(Truthy(GetC(f_2109, "in", ref _ic2111[520]))) && LtN(GetC(f_2109, "side", ref _ic2111[521]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2086 = InvokeC(friends_659, "find", ref _mc2102[253], Fn((V _arrowThis2119, int _argc2112, V f_2118, V _a2115, V _a2116, V _a2117, V[] _rest2113) => {
IC[] _ic2120 = _ic;
return ((!(Truthy(GetC(f_2118, "in", ref _ic2120[522]))) && GtN(GetC(f_2118, "side", ref _ic2120[523]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2087 = InvokeC(friends_659, "filter", ref _mc2102[254], Fn((V _arrowThis2128, int _argc2121, V f_2127, V _a2124, V _a2125, V _a2126, V[] _rest2122) => {
IC[] _ic2129 = _ic;
return GetC(f_2127, "in", ref _ic2129[524]);
}, 1, "", true));
bEl_2088 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2083);
SetC(bEl_2088, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2101[525]);
bR_2089 = InvokeC(bEl_2088, "querySelector", ref _mc2102[255], ((V)(".ygsBr")));
hand_2090 = FnTup((V _arrowThis2137, int _argc2130, V f_2136, V _a2133, V _a2134, V _a2135, V[] _rest2131) => {
IC[] _ic2138 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2136, "x", ref _ic2138[526]), (GetC(f_2136, "rdx", ref _ic2138[527]) is var _t2139 && Truthy(_t2139) ? _t2139 : ((V)(0D))))) - (4D * ToNum(GetC(f_2136, "side", ref _ic2138[528])))))), ((V)((ToNum(GetC(f_2136, "y", ref _ic2138[529])) - 116D))));
}, 1, "", true);
ball_2091 = Lit(ref _sh[47], _ln[47], ((V)("held")), fl_2085, ((V)(0D)), fl_2085, fr2_2086, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2092 = 0D;
s1_2093 = 0D;
committed_2094 = (false ? V.True : V.False);
mk_2095 = Fn((V _arrowThis2148, int _argc2140, V txt_2146, V col_2147, V _a2144, V _a2145, V[] _rest2141) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2147).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2146).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_659, "forEach", ref _mc2102[256], Fn((V _arrowThis2156, int _argc2149, V fr_2155, V _a2152, V _a2153, V _a2154, V[] _rest2150) => {
IC[] _ic2157 = _ic;
SetC(fr_2155, "rdx", ((V)(0D)), ref _ic2157[530]);
SetC(fr_2155, "yw", ((V)((Truthy(GetC(fr_2155, "in", ref _ic2157[532])) ? 0D : (LtN(GetC(fr_2155, "side", ref _ic2157[531]), 0D) ? 22D : (-22D))))), ref _ic2157[533]);
SetC(fr_2155, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], ((V)(0D))), G_2082), ref _ic2157[534]);
SetC(GetC(fr_2155, "mk", ref _ic2157[535]), "innerHTML", (SEqN(LV_2081, 2D) ? Call(mk_2095, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2081, 1D) ? Call(mk_2095, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2157[536]);
SetC(fr_2155, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2082), ref _ic2157[537]);
return default;
}, 1, "", true));
notes_2096 = Arr();
{
double j_2158 = 0;
j_2158 = 0D;
while (true) {
if (!((j_2158 < 4D))) break;
V e_2160 = default;
e_2160 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[50], _ln[50], ((V)(0D))), G_2082);
SetC(e_2160, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2101[538]);
PushC(notes_2096, ref _mc2102[257], Lit(ref _sh[51], _ln[51], e_2160, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2158++;
}
}
noteN_2097 = 0D;
noteT_2098 = 0D;
splT_2099 = 0D;
eo_2100 = Fn((V _arrowThis2168, int _argc2161, V x_2167, V _a2164, V _a2165, V _a2166, V[] _rest2162) => {
return ((V)((1D - ((1D - ToNum(x_2167)) * (1D - ToNum(x_2167))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2169, int _argc2170, V t_2176, V dt_2177, V hit_2178, V _a2175, V[] _rest2171) => {
MC[] _mc2184 = _mc;
IC[] _ic2182 = _ic;
double ts_2179 = 0;
double tn_2180 = 0;
double fs_2181 = 0;
if (_self2169.IsNullish) _self2169 = GlobalV;
ts_2179 = ((ToNum(t_2176) - ToNum(T0p_1606)) / 1000D);
tn_2180 = ((ToNum(t_2176) - ToNum(noticeAt_1607)) / 1000D);
if (SEqS(GetC(ball_2091, "st", ref _ic2182[539]), "held")) {
Tup h_2183 = default;
h_2183 = CallT(hand_2090, V.Undef, GetC(ball_2091, "by", ref _ic2182[540]));
SetC(ball_2091, "x", h_2183.Get(0), ref _ic2182[541]);
SetC(ball_2091, "y", Add(h_2183.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2179 * 8D)))))), ref _ic2182[542]);
if ((((ts_2179 >= (0.2 + (tossN_2092 * 0.95))) && Lt(t_2176, noticeAt_1607)) && !(Truthy(hit_2178)))) {
SetC(ball_2091, "st", ((V)("fly")), ref _ic2182[543]);
SetC(ball_2091, "t0", t_2176, ref _ic2182[544]);
SetC(ball_2091, "from", GetC(ball_2091, "by", ref _ic2182[545]), ref _ic2182[546]);
SetC(ball_2091, "to", (SEq(GetC(ball_2091, "by", ref _ic2182[547]), fl_2085) ? fr2_2086 : fl_2085), ref _ic2182[548]);
tossN_2092++;
InvokeC(SFX_21, "tap", ref _mc2184[258]);
}
if (Truthy((hit_2178 is var _t2185 && Truthy(_t2185) ? _t2185 : ((GtN(LV_2081, 0D) && (tn_2180 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2091, "st", ((V)("fall")), ref _ic2182[549]);
SetC(ball_2091, "vx", ((V)(((-ToNum(GetC(GetC(ball_2091, "by", ref _ic2182[550]), "side", ref _ic2182[551]))) * 70D))), ref _ic2182[552]);
SetC(ball_2091, "vy", ((V)((-120D))), ref _ic2182[553]);
SetC(ball_2091, "gy", Add(GetC(GetC(ball_2091, "by", ref _ic2182[554]), "y", ref _ic2182[555]), ((V)(6D))), ref _ic2182[556]);
}
} else {
if (SEqS(GetC(ball_2091, "st", ref _ic2182[557]), "fly")) {
double a_2186 = 0;
Tup A_2187 = default;
Tup B_2188 = default;
a_2186 = ((ToNum(t_2176) - ToNum(GetC(ball_2091, "t0", ref _ic2182[558]))) / 800D);
A_2187 = CallT(hand_2090, V.Undef, GetC(ball_2091, "from", ref _ic2182[559]));
B_2188 = CallT(hand_2090, V.Undef, GetC(ball_2091, "to", ref _ic2182[560]));
if ((a_2186 < 1D)) {
SetC(ball_2091, "x", Call(lerp_19, V.Undef, A_2187.Get(0), B_2188.Get(0), ((V)(a_2186))), ref _ic2182[561]);
SetC(ball_2091, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2187.Get(1), B_2188.Get(1), ((V)(a_2186)))) - ((500D * a_2186) * (1D - a_2186))))), ref _ic2182[562]);
} else {
if ((Lt(t_2176, Add(noticeAt_1607, ((V)(150D)))) || SEqN(LV_2081, 0D))) {
SetC(ball_2091, "st", ((V)("held")), ref _ic2182[563]);
SetC(ball_2091, "by", GetC(ball_2091, "to", ref _ic2182[564]), ref _ic2182[565]);
InvokeC(SFX_21, "tap", ref _mc2184[259]);
} else {
SetC(ball_2091, "st", ((V)("fall")), ref _ic2182[566]);
SetC(ball_2091, "x", B_2188.Get(0), ref _ic2182[567]);
SetC(ball_2091, "y", B_2188.Get(1), ref _ic2182[568]);
SetC(ball_2091, "vx", ((V)((((ToNum(B_2188.Get(0)) - ToNum(A_2187.Get(0))) / 0.8) * 0.45))), ref _ic2182[569]);
SetC(ball_2091, "vy", ((V)(620D)), ref _ic2182[570]);
SetC(ball_2091, "gy", Add(GetC(GetC(ball_2091, "to", ref _ic2182[571]), "y", ref _ic2182[572]), ((V)(6D))), ref _ic2182[573]);
}
}
} else {
if (SEqS(GetC(ball_2091, "st", ref _ic2182[574]), "fall")) {
OpSetC(ball_2091, "vy", 0, ((V)((900D * ToNum(dt_2177)))), ref _ic2182[575]);
OpSetC(ball_2091, "x", 0, ((V)((ToNum(GetC(ball_2091, "vx", ref _ic2182[576])) * ToNum(dt_2177)))), ref _ic2182[577]);
OpSetC(ball_2091, "y", 0, ((V)((ToNum(GetC(ball_2091, "vy", ref _ic2182[578])) * ToNum(dt_2177)))), ref _ic2182[579]);
if (Gt(GetC(ball_2091, "y", ref _ic2182[580]), GetC(ball_2091, "gy", ref _ic2182[581]))) {
SetC(ball_2091, "y", GetC(ball_2091, "gy", ref _ic2182[582]), ref _ic2182[583]);
if (GtN(GetC(ball_2091, "vy", ref _ic2182[584]), 140D)) {
OpSetC(ball_2091, "vy", 2, ((V)((-0.42))), ref _ic2182[585]);
OpSetC(ball_2091, "vx", 2, ((V)(0.7)), ref _ic2182[586]);
InvokeC(SFX_21, "tap", ref _mc2184[260]);
} else {
SetC(ball_2091, "vy", ((V)(0D)), ref _ic2182[587]);
OpSetC(ball_2091, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2177)) * 3D)))), ref _ic2182[588]);
}
}
}
}
}
InvokeC(bEl_2088, "setAttribute", ref _mc2184[261], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2091, "x", ref _ic2182[589]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2091, "y", ref _ic2182[590]))).S(")").End())));
InvokeC(bR_2089, "setAttribute", ref _mc2184[262], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2091, "st", ref _ic2182[592]), "held") ? 0D : ((ts_2179 * 400D) + (ToNum(GetC(ball_2091, "x", ref _ic2182[591])) * 0.8))))))).S(")").End())));
noteT_2098 = (noteT_2098 - ToNum(dt_2177));
if (((!(Truthy(hit_2178)) && ((tn_2180 < 0D) || SEqN(LV_2081, 0D))) && (noteT_2098 <= 0D))) {
V f_2189 = default;
V n_2190 = default;
noteT_2098 = 0.42;
f_2189 = GetIdx(friends_659, (noteN_2097 % ToNum(GetLen(friends_659))));
n_2190 = GetIdx(notes_2096, (noteN_2097 % 4D));
noteN_2097++;
Object_assign(n_2190, Lit(ref _sh[52], _ln[52], ((V)(ts_2179)), Add(Add(GetC(f_2189, "x", ref _ic2182[593]), (GetC(f_2189, "rdx", ref _ic2182[594]) is var _t2191 && Truthy(_t2191) ? _t2191 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2182[595]), "random", ref _mc2184[263])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2189, "y", ref _ic2182[596])) - (Truthy(GetC(f_2189, "in", ref _ic2182[597])) ? 100D : 140D))))));
}
InvokeC(notes_2096, "forEach", ref _mc2184[267], Fn((V _arrowThis2199, int _argc2192, V n_2198, V _a2195, V _a2196, V _a2197, V[] _rest2193) => {
MC[] _mc2203 = _mc;
IC[] _ic2201 = _ic;
double a_2200 = 0;
a_2200 = ((ts_2179 - ToNum(GetC(n_2198, "t0", ref _ic2201[598]))) / 1D);
if (Truthy(((((a_2200 < 0D) || (a_2200 > 1D)) ? V.True : V.False) is var _t2202 && Truthy(_t2202) ? _t2202 : hit_2178))) {
InvokeC(GetC(n_2198, "e", ref _ic2201[599]), "setAttribute", ref _mc2203[264], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2198, "e", ref _ic2201[600]), "setAttribute", ref _mc2203[265], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2200 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2198, "e", ref _ic2201[603]), "setAttribute", ref _mc2203[266], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2198, "x", ref _ic2201[601]), ((V)((8D * FdLibm.Sin((a_2200 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2198, "y", ref _ic2201[602])) - (40D * a_2200)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2099 = (splT_2099 - ToNum(dt_2177));
if ((!(Truthy(hit_2178)) && (splT_2099 <= 0D))) {
splT_2099 = (((tn_2180 > 0D) && SEqN(LV_2081, 2D)) ? 0.12 : 0.28);
Invoke(ctx_582, "burst", Add(GetC(GetIdx(pins_2087, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2182[604]), "random", ref _mc2184[268])) * ToNum(GetLen(pins_2087))))), "x", ref _ic2182[605]), ((V)((LtN(InvokeC(GV("Math", ref _ic2182[606]), "random", ref _mc2184[269]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1581 - 2D))), ((V)("drop")), ((V)((((tn_2180 > 0D) && SEqN(LV_2081, 2D)) ? 3D : 2D))), Lit(ref _sh[53], _ln[53], ((V)((((tn_2180 > 0D) && SEqN(LV_2081, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2093)) && Ge(t_2176, noticeAt_1607))) {
double d_2204 = 0;
s1_2093 = 1D;
d_2204 = ((ToNum(hitAt_1609) - ToNum(noticeAt_1607)) / 1000D);
if (SEqN(LV_2081, 0D)) {
Call(beep_679, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2204)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_679, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2081, 1D)) {
Call(beep_679, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2204)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_679, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_679, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_679, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2204)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2184[270], Fn((V _arrowThis2212, int _argc2205, V j_2211, V _a2208, V _a2209, V _a2210, V[] _rest2206) => {
Call(beep_679, V.Undef, ((V)((520D + (ToNum(j_2211) * 60D)))), ((V)((1150D + (ToNum(j_2211) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2211) * 0.11)))));
Call(beep_679, V.Undef, ((V)((560D + (ToNum(j_2211) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2211) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2181 = (Truthy(hit_2178) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2176) - ToNum(noticeAt_1607)) / (ToNum(hitAt_1609) - ToNum(noticeAt_1607))))), ((V)(0D)), ((V)(1D)))), 1.6));
InvokeC(shad_2084, "setAttribute", ref _mc2184[271], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + (46D * fs_2181))))));
InvokeC(shad_2084, "setAttribute", ref _mc2184[272], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + (9D * fs_2181))))));
InvokeC(shad_2084, "setAttribute", ref _mc2184[273], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2181)))));
InvokeC(friends_659, "forEach", ref _mc2184[280], Fn((V _arrowThis2221, int _argc2213, V fr_2219, V i_2220, V _a2217, V _a2218, V[] _rest2214) => {
MC[] _mc2235 = _mc;
IC[] _ic2225 = _ic;
V show_2222 = default;
V x_2223 = default;
double top_2224 = 0;
show_2222 = (((!(Truthy(hit_2178)) && (tn_2180 > 0.08)) && GtN(LV_2081, 0D)) ? V.True : V.False);
x_2223 = Add(GetC(fr_2219, "x", ref _ic2225[607]), (GetC(fr_2219, "rdx", ref _ic2225[608]) is var _t2226 && Truthy(_t2226) ? _t2226 : ((V)(0D))));
top_2224 = (ToNum(GetC(fr_2219, "y", ref _ic2225[609])) - (Truthy(GetC(fr_2219, "in", ref _ic2225[610])) ? 112D : 150D));
if (Truthy(show_2222)) {
V a_2227 = default;
double sc_2228 = 0;
double jx_2229 = 0;
double P_2230 = 0;
double ph_2231 = 0;
double sx_2232 = 0;
double @out_2233 = 0;
a_2227 = Call(cl_18, V.Undef, ((V)(((tn_2180 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2228 = ((LtN(a_2227, 1D) ? (0.4 + (0.9 * H2234(ToNum(a_2227)))) : 1D) * (SEqN(LV_2081, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2179 * 30D))), i_2220))))) : 1D));
jx_2229 = (SEqN(LV_2081, 2D) ? (3D * FdLibm.Sin(((ts_2179 * 41D) + (ToNum(i_2220) * 2D)))) : 0D);
InvokeC(GetC(fr_2219, "mk", ref _ic2225[611]), "setAttribute", ref _mc2235[274], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2219, "mk", ref _ic2225[612]), "setAttribute", ref _mc2235[275], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2223, ((V)(jx_2229))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2224 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2179 * 6D))), i_2220)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2228)))).S(")").End())));
P_2230 = (SEqN(LV_2081, 2D) ? 0.42 : 0.9);
ph_2231 = (((ts_2179 + (ToNum(i_2220) * 0.31)) % P_2230) / P_2230);
sx_2232 = ((Truthy(GetC(fr_2219, "in", ref _ic2225[613])) ? 26D : 34D) * (NumTruthy((ToNum(i_2220) % 2D)) ? 1D : (-1D)));
@out_2233 = (SEqN(LV_2081, 2D) ? (26D * ph_2231) : (4D * ph_2231));
InvokeC(GetC(fr_2219, "sw", ref _ic2225[614]), "setAttribute", ref _mc2235[276], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2231 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2219, "sw", ref _ic2225[615]), "setAttribute", ref _mc2235[277], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2223, ((V)(sx_2232))), ((V)((Sign(sx_2232) * @out_2233)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2224 + 48D) + (SEqN(LV_2081, 2D) ? (((-10D) * FdLibm.Sin((ph_2231 * System.Math.PI))) + (18D * ph_2231)) : (16D * ph_2231))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2081, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2219, "mk", ref _ic2225[616]), "setAttribute", ref _mc2235[278], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2219, "sw", ref _ic2225[617]), "setAttribute", ref _mc2235[279], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2236, int _argc2237, V _a2239, V _a2240, V _a2241, V _a2242, V[] _rest2238) => {
MC[] _mc2254 = _mc;
if (_self2236.IsNullish) _self2236 = GlobalV;
committed_2094 = (true ? V.True : V.False);
InvokeC(friends_659, "forEach", ref _mc2254[282], Fn((V _arrowThis2250, int _argc2243, V fr_2249, V _a2246, V _a2247, V _a2248, V[] _rest2244) => {
MC[] _mc2253 = _mc;
IC[] _ic2251 = _ic;
if (!(Truthy(GetC(fr_2249, "in", ref _ic2251[618])))) {
OpSetC(fr_2249, "x", 0, (GetC(fr_2249, "rdx", ref _ic2251[619]) is var _t2252 && Truthy(_t2252) ? _t2252 : ((V)(0D))), ref _ic2251[620]);
}
SetC(fr_2249, "rdx", ((V)(0D)), ref _ic2251[621]);
InvokeC(GetC(fr_2249, "c", ref _ic2251[624]), "yaw", ref _mc2253[281], ((V)((Truthy(GetC(fr_2249, "in", ref _ic2251[623])) ? 0D : (LtN(GetC(fr_2249, "side", ref _ic2251[622]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2255, int _argc2256, V fr_2262, V i_2263, V t_2264, V dt_2265, V[] _rest2257) => {
MC[] _mc2294 = _mc;
IC[] _ic2285 = _ic;
V w_2266 = default;
double ts_2267 = 0;
double ph_2268 = 0;
V sd_2269 = default;
double tn_2270 = 0;
V nw_2271 = default;
V falling_2272 = default;
V meYn_2273 = default;
V lookX_2274 = default;
V lookY_2275 = default;
Tup bl_2276 = default;
V holds_2277 = default;
V catching_2278 = default;
V Ep_2279 = default;
V Er_2280 = default;
double dx_2281 = 0;
double dy_2282 = 0;
double rot_2283 = 0;
V E_2284 = default;
if (_self2255.IsNullish) _self2255 = GlobalV;
w_2266 = (LtN(k_1571, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2264) - (ToNum(hitAt_1609) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2264) - ToNum(hitAt_1609)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2266, 1D)) {
return V.Null;
}
ts_2267 = ((ToNum(t_2264) - ToNum(T0p_1606)) / 1000D);
ph_2268 = (ToNum(i_2263) * 1.7);
sd_2269 = GetC(fr_2262, "side", ref _ic2285[625]);
tn_2270 = ((ToNum(t_2264) - ToNum(noticeAt_1607)) / 1000D);
nw_2271 = Call(cl_18, V.Undef, ((V)((tn_2270 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2272 = (Ge(t_2264, fallAt_1608) ? V.True : V.False);
meYn_2273 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1581 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2264) - ToNum(fallAt_1608)) / (ToNum(hitAt_1609) - ToNum(fallAt_1608))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2274 = Call(cl_18, V.Undef, ((V)(((LX_1582 - ToNum(GetC(fr_2262, "x", ref _ic2285[626]))) / 260D))), ((V)((-1D))), ((V)(1D)));
lookY_2275 = (Truthy(falling_2272) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2273) - (ToNum(GetC(fr_2262, "y", ref _ic2285[627])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
bl_2276 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2091, "x", ref _ic2285[628])) - ToNum(GetC(fr_2262, "x", ref _ic2285[629]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2091, "y", ref _ic2285[630])) - (ToNum(GetC(fr_2262, "y", ref _ic2285[631])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2277 = ((SEqS(GetC(ball_2091, "st", ref _ic2285[632]), "held") && SEq(GetC(ball_2091, "by", ref _ic2285[633]), fr_2262)) ? V.True : V.False);
catching_2278 = (((SEqS(GetC(ball_2091, "st", ref _ic2285[634]), "fly") && SEq(GetC(ball_2091, "to", ref _ic2285[635]), fr_2262)) && ((ToNum(t_2264) - ToNum(GetC(ball_2091, "t0", ref _ic2285[636]))) > 480D)) ? V.True : V.False);
Ep_2279 = V.Undef;
Er_2280 = V.Undef;
dx_2281 = 0D;
dy_2282 = 0D;
rot_2283 = 0D;
if (Truthy(GetC(fr_2262, "in", ref _ic2285[637]))) {
Ep_2279 = Lit(ref _sh[54], _ln[54], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2267 * 9D) + ph_2268)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2267 * 9D) + ph_2268)))))), ((V)((5D * FdLibm.Sin(((ts_2267 * 5D) + ph_2268))))), ((V)((0.05 * FdLibm.Sin((ts_2267 * 9D))))), bl_2276.Get(0), bl_2276.Get(1));
} else {
V up_2286 = default;
double hp_2287 = 0;
up_2286 = (holds_2277 is var _t2288 && Truthy(_t2288) ? _t2288 : catching_2278);
hp_2287 = System.Math.Abs(FdLibm.Sin(((ts_2267 * 6D) + ph_2268)));
Ep_2279 = Lit(ref _sh[55], _ln[55], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2287))), ((V)(((-0.04) * hp_2287))), ((V)((Truthy(up_2286) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2267 * 5D) + ph_2268))))))), ((V)((Truthy(up_2286) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2267 * 5D) + ph_2268))))))), bl_2276.Get(0), bl_2276.Get(1));
}
if (SEqN(LV_2081, 0D)) {
Er_2280 = Lit(ref _sh[56], _ln[56], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2274, lookY_2275, ((V)((Truthy(GetC(fr_2262, "in", ref _ic2285[638])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2262, "in", ref _ic2285[639])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2267 * 7D) + ph_2268))))))), ((V)((Truthy(holds_2277) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2267 * 13D) + ph_2268))))))), ((V)((Truthy(holds_2277) ? 172D : (Truthy(GetC(fr_2262, "in", ref _ic2285[640])) ? (165D - (22D * FdLibm.Sin(((ts_2267 * 13D) + ph_2268)))) : 118D)))));
} else {
if (SEqN(LV_2081, 1D)) {
double tr_2289 = 0;
tr_2289 = FdLibm.Sin(((ts_2267 * 46D) + ph_2268));
Er_2280 = Lit(ref _sh[57], _ln[57], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2274, lookY_2275, ((V)((Truthy(GetC(fr_2262, "in", ref _ic2285[641])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2289))), ((V)(((Truthy(GetC(fr_2262, "in", ref _ic2285[642])) ? 0D : (7D * ToNum(sd_2269))) + (1.5 * tr_2289)))));
if (!(Truthy(GetC(fr_2262, "in", ref _ic2285[643])))) {
dx_2281 = ((ToNum(sd_2269) * 20D) * H2234(ToNum(Call(cl_18, V.Undef, ((V)((tn_2270 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2282 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2270 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2290 = 0;
double jp_2291 = 0;
V go_2292 = default;
fa_2290 = FdLibm.Sin(((ts_2267 * 24D) + ph_2268));
jp_2291 = System.Math.Abs(FdLibm.Sin(((ts_2267 * 10.5) + ph_2268)));
go_2292 = Call(cl_18, V.Undef, ((V)((tn_2270 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2280 = Lit(ref _sh[58], _ln[58], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2274, ((V)((0.3 * FdLibm.Sin(((ts_2267 * 7D) + ph_2268)))))), lookY_2275, ((V)((Truthy(GetC(fr_2262, "in", ref _ic2285[644])) ? 1D : 0D))), ((V)((165D + (50D * fa_2290)))), ((V)((165D - (50D * fa_2290)))), ((V)(((Truthy(GetC(fr_2262, "in", ref _ic2285[645])) ? 14D : 24D) * jp_2291))), ((V)(((jp_2291 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2291))))), ((V)((9D * FdLibm.Sin(((ts_2267 * 17D) + ph_2268))))), ((V)((16D * fa_2290))), ((V)(((-16D) * fa_2290))));
rot_2283 = ((6D * FdLibm.Sin(((ts_2267 * 12D) + ph_2268))) * ToNum(go_2292));
if (!(Truthy(GetC(fr_2262, "in", ref _ic2285[646])))) {
double yt_2293 = 0;
dx_2281 = (ToNum(sd_2269) * ((26D * H2234(ToNum(go_2292))) + ((22D * FdLibm.Sin(((ts_2267 * 6.5) + ph_2268))) * ToNum(go_2292))));
yt_2293 = (((tn_2270 > 0.1) && !(Truthy(committed_2094))) ? (((FdLibm.Cos(((ts_2267 * 6.5) + ph_2268)) * ToNum(sd_2269)) > 0D) ? 55D : (-55D)) : (LtN(sd_2269, 0D) ? 22D : (-22D)));
OpSetC(fr_2262, "yw", 0, ((V)(((yt_2293 - ToNum(GetC(fr_2262, "yw", ref _ic2285[647]))) * (1D - FdLibm.Exp(((-ToNum(dt_2265)) * 10D)))))), ref _ic2285[648]);
InvokeC(GetC(fr_2262, "c", ref _ic2285[650]), "yaw", ref _mc2294[283], GetC(fr_2262, "yw", ref _ic2285[649]));
}
}
}
E_2284 = ((tn_2270 < 0D) ? Ep_2279 : Call(Fn((V _arrowThis2301, int _argc2295, V _a2297, V _a2298, V _a2299, V _a2300, V[] _rest2296) => {
V M_2302 = default;
M_2302 = NewObj(0).V;
{
foreach (V _k2303 in ForInKeys(Ep_2279)) {
V kk_2304 = default;
kk_2304 = _k2303;
SetK(M_2302, kk_2304, ((V)((ToNum(GetK(Ep_2279, kk_2304)) * (1D - ToNum(nw_2271))))));
}
}
{
foreach (V _k2305 in ForInKeys(Er_2280)) {
V kk_2306 = default;
kk_2306 = _k2305;
SetK(M_2302, kk_2306, Add((GetK(M_2302, kk_2306) is var _t2307 && Truthy(_t2307) ? _t2307 : ((V)(0D))), ((V)((ToNum(GetK(Er_2280, kk_2306)) * ToNum(nw_2271))))));
}
}
return M_2302;
return default;
}, 0, "", true), V.Undef));
dx_2281 = (dx_2281 * ToNum(nw_2271));
dy_2282 = (dy_2282 * ToNum(nw_2271));
rot_2283 = (rot_2283 * ToNum(nw_2271));
if (!(Truthy(committed_2094))) {
SetC(fr_2262, "rdx", ((V)(dx_2281)), ref _ic2285[651]);
} else {
dx_2281 = 0D;
}
return Lit(ref _sh[59], _ln[59], E_2284, ((V)(dx_2281)), ((V)(dy_2282)), ((V)(rot_2283)), w_2266);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1696 = Fn((V _self2308, int _argc2309, V _a2311, V _a2312, V _a2313, V _a2314, V[] _rest2310) => {
MC[] _mc2374 = _mc;
IC[] _ic2373 = _ic;
V stg_2315 = default;
V hudEl_2316 = default;
V LS_2317 = default;
V FL_2318 = default;
V FS_2319 = default;
V LAUNCH_2320 = default;
V pinL_2321 = default;
V pinR_2322 = default;
Tup A_2323 = default;
V bubbles_2324 = default;
V bubble_2325 = default;
V fly_2326 = default;
if (_self2308.IsNullish) _self2308 = GlobalV;
bubble_2325 = Fn((V _self2327, int _argc2328, V x_2334, V y_2335, V txt_2336, V _a2333, V[] _rest2329) => {
MC[] _mc2341 = _mc;
IC[] _ic2340 = _ic;
V g_2337 = default;
double w_2338 = 0;
V b_2339 = default;
if (_self2327.IsNullish) _self2327 = GlobalV;
g_2337 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[60], _ln[60], ((V)(0D))), FS_2319);
w_2338 = (26D + (14D * ToNum(GetLen(txt_2336))));
SetC(g_2337, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2338) / 2D)).S("\" y=\"-46\" width=\"").N(w_2338).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2336).S("</text>").End())), ref _ic2340[652]);
b_2339 = Lit(ref _sh[61], _ln[61], g_2337, x_2334, y_2335, tNow_658);
PushC(bubbles_2324, ref _mc2341[284], b_2339);
Call(beep_679, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2324)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2324)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2339;
return default;
}, 3, "bubble", false);
fly_2326 = Fn((V _self2342, int _argc2343, V a_2349, V t_2350, V _a2347, V _a2348, V[] _rest2344) => {
MC[] _mc2361 = _mc;
IC[] _ic2360 = _ic;
double w_2351 = 0;
V c_2352 = default;
double EN_2353 = 0;
V kick_2354 = default;
V x_2355 = default;
V y_2356 = default;
V s_2357 = default;
double r_2358 = 0;
V E_2359 = default;
if (_self2342.IsNullish) _self2342 = GlobalV;
w_2351 = (((ToNum(t_2350) - ToNum(hitAt_1609)) / 1000D) - HSTOP_1618);
c_2352 = GetC(a_2349, "c", ref _ic2360[653]);
if ((w_2351 < U0_1655)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2349, "on", ref _ic2360[654])))) {
SetC(a_2349, "on", ((V)(1D)), ref _ic2360[655]);
InvokeC(FL_2318, "appendChild", ref _mc2361[285], GetC(c_2352, "host", ref _ic2360[656]));
InvokeC(c_2352, "hide", ref _mc2361[286], (false ? V.True : V.False));
InvokeC(c_2352, "yaw", ref _mc2361[287], ((V)(0D)));
InvokeC(c_2352, "depth", ref _mc2361[288], ((V)((LtN(GetC(a_2349, "sd", ref _ic2360[657]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1597, GetC(GetC(a_2349, "fr", ref _ic2360[658]), "ri", ref _ic2360[659])), "setAttribute", ref _mc2361[289], ((V)("opacity")), ((V)(0D)));
}
EN_2353 = (CD_1662 + 0.3);
kick_2354 = Lit(ref _sh[62], _ln[62], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2351 * 19D))), GetC(a_2349, "sd", ref _ic2360[660])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2351 * 19D))), GetC(a_2349, "sd", ref _ic2360[661])))))))));
x_2355 = V.Undef;
y_2356 = V.Undef;
s_2357 = V.Undef;
r_2358 = 0D;
E_2359 = V.Undef;
if ((w_2351 < F0_1656)) {
double p_2362 = 0;
double e_2363 = 0;
p_2362 = ((w_2351 - U0_1655) / (F0_1656 - U0_1655));
e_2363 = (1D - Pow((1D - p_2362), 1.6));
x_2355 = Add(GetC(a_2349, "x0", ref _ic2360[662]), ((V)(((ToNum(GetC(a_2349, "sd", ref _ic2360[663])) * 50D) * p_2362))));
y_2356 = Call(lerp_19, V.Undef, GetC(a_2349, "y0", ref _ic2360[664]), ((V)((-300D))), ((V)(e_2363)));
s_2357 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2362)));
r_2358 = ((ToNum(GetC(a_2349, "sd", ref _ic2360[665])) * 10D) * FdLibm.Sin((p_2362 * System.Math.PI)));
E_2359 = Object_assign(Lit(ref _sh[63], _ln[63], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2351 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2351 * 16D))))))), kick_2354);
} else {
if ((w_2351 < F1_1657)) {
double p_2364 = 0;
p_2364 = ((w_2351 - F0_1656) / (F1_1657 - F0_1656));
x_2355 = Call(lerp_19, V.Undef, Add(GetC(a_2349, "x0", ref _ic2360[666]), ((V)((ToNum(GetC(a_2349, "sd", ref _ic2360[667])) * 50D)))), Add(GetC(a_2349, "xE", ref _ic2360[668]), ((V)((ToNum(GetC(a_2349, "sd", ref _ic2360[669])) * 10D)))), ((V)(p_2364)));
y_2356 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_586, ((V)(20D))), ((V)(Pow(p_2364, 1.25))));
s_2357 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2364, 1.4))));
r_2358 = (((-ToNum(GetC(a_2349, "sd", ref _ic2360[670]))) * 6D) * p_2364);
E_2359 = Object_assign(Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2354);
} else {
if ((w_2351 < CH_1661)) {
double d_2365 = 0;
double im_2366 = 0;
d_2365 = (w_2351 - F1_1657);
im_2366 = (FdLibm.Exp(((-d_2365) * 12D)) * FdLibm.Cos((d_2365 * 38D)));
x_2355 = Add(GetC(a_2349, "xE", ref _ic2360[671]), ((V)((ToNum(GetC(a_2349, "sd", ref _ic2360[672])) * 10D))));
y_2356 = Add(Add(H_586, ((V)(20D))), ((V)((10D * d_2365))));
s_2357 = ((V)((430D + (14D * im_2366))));
r_2358 = ((-ToNum(GetC(a_2349, "sd", ref _ic2360[673]))) * 6D);
E_2359 = Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)((0.26 + (0.12 * im_2366)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2351 < (CD_1662 + 0.1))) {
double p_2367 = 0;
p_2367 = ((w_2351 - CH_1661) / (CD_1662 - CH_1661));
x_2355 = Add(GetC(a_2349, "xE", ref _ic2360[674]), ((V)((ToNum(GetC(a_2349, "sd", ref _ic2360[675])) * 10D))));
y_2356 = Add(Add(H_586, ((V)(24D))), ((V)((ToNum(Add(H_586, ((V)(480D)))) * Pow(p_2367, 1.8)))));
s_2357 = ((V)(430D));
r_2358 = (ToNum(GetC(a_2349, "sd", ref _ic2360[676])) * ((-6D) + (14D * p_2367)));
E_2359 = Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)((0.24 - (0.1 * p_2367)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2367)))), ((V)((100D + (40D * p_2367)))));
} else {
if ((w_2351 < EN_2353)) {
InvokeC(c_2352, "hide", ref _mc2361[290], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2368 = 0;
V b_2369 = default;
V yE_2370 = default;
e_2368 = (w_2351 - EN_2353);
b_2369 = Call(cl_18, V.Undef, ((V)((e_2368 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2370 = Add(H_586, ((V)(46D)));
InvokeC(c_2352, "hide", ref _mc2361[291], (false ? V.True : V.False));
x_2355 = GetC(a_2349, "xE", ref _ic2360[677]);
s_2357 = ((V)(236D));
if (LtN(b_2369, 1D)) {
y_2356 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_586, ((V)(300D))), yE_2370, ((V)((1D - Pow((1D - ToNum(b_2369)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2369) * System.Math.PI))))));
E_2359 = Lit(ref _sh[67], _ln[67], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2369))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2371 = 0;
double hp_2372 = 0;
h_2371 = (e_2368 - 0.42);
hp_2372 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2371 * 7D))), GetC(a_2349, "sd", ref _ic2360[678])))));
y_2356 = ((V)((ToNum(yE_2370) - (16D * hp_2372))));
E_2359 = Lit(ref _sh[68], _ln[68], ((V)(Max(0D, (1D - (h_2371 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2372 < 0.2) ? 0.1 : ((-0.06) * hp_2372)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2371 * 12D))), GetC(a_2349, "sd", ref _ic2360[679])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2371 * 12D))), GetC(a_2349, "sd", ref _ic2360[680])))))))));
}
if ((!(Truthy(GetC(a_2349, "b", ref _ic2360[681]))) && Ge(((V)(e_2368)), GetC(a_2349, "sayAt", ref _ic2360[682])))) {
SetC(a_2349, "b", Call(bubble_2325, V.Undef, x_2355, ((V)(((ToNum(yE_2370) - (236D * 0.93)) - 8D))), GetC(a_2349, "say", ref _ic2360[683])), ref _ic2360[684]);
}
}
}
}
}
}
InvokeC(c_2352, "pose", ref _mc2361[292], E_2359);
InvokeC(c_2352, "rot", ref _mc2361[293], ((V)(r_2358)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2352, "set", ref _mc2361[294], x_2355, y_2356, s_2357);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
stg_2315 = GetC(GetC(ctx_582, "crl", ref _ic2373[685]), "parentNode", ref _ic2373[686]);
hudEl_2316 = InvokeC(stg_2315, "querySelector", ref _mc2374[295], ((V)(".yg-hud")));
LS_2317 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2318 = InvokeC(GV("document", ref _ic2373[687]), "createElement", ref _mc2374[296], ((V)("div")));
SetC(FL_2318, "className", ((V)("yg-layer yg-crl")), ref _ic2373[688]);
SetC(GetC(FL_2318, "style", ref _ic2373[689]), "cssText", LS_2317, ref _ic2373[690]);
InvokeC(stg_2315, "insertBefore", ref _mc2374[297], FL_2318, hudEl_2316);
FS_2319 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[69], _ln[69], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_585).S(" ").V(H_586).End())), ((V)("none")), LS_2317));
InvokeC(stg_2315, "insertBefore", ref _mc2374[298], FS_2319, hudEl_2316);
LAUNCH_2320 = ((vr_1602 >= 100D) ? V.True : V.False);
pinL_2321 = InvokeC(friends_659, "find", ref _mc2374[299], Fn((V _arrowThis2382, int _argc2375, V f_2381, V _a2378, V _a2379, V _a2380, V[] _rest2376) => {
IC[] _ic2383 = _ic;
return (GetC(f_2381, "in", ref _ic2383[691]) is var _t2384 && !Truthy(_t2384) ? _t2384 : (LtN(GetC(f_2381, "side", ref _ic2383[692]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2322 = InvokeC(friends_659, "find", ref _mc2374[300], Fn((V _arrowThis2392, int _argc2385, V f_2391, V _a2388, V _a2389, V _a2390, V[] _rest2386) => {
IC[] _ic2393 = _ic;
return (GetC(f_2391, "in", ref _ic2393[693]) is var _t2394 && !Truthy(_t2394) ? _t2394 : (GtN(GetC(f_2391, "side", ref _ic2393[694]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2323 = new Tup(Lit(ref _sh[70], _ln[70], GetC(pinL_2321, "c", ref _ic2373[695]), pinL_2321, GetC(pinL_2321, "x", ref _ic2373[696]), GetC(pinL_2321, "y", ref _ic2373[697]), ((V)((ToNum(W_585) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[71], _ln[71], GetC(pinR_2322, "c", ref _ic2373[698]), pinR_2322, GetC(pinR_2322, "x", ref _ic2373[699]), GetC(pinR_2322, "y", ref _ic2373[700]), ((V)((ToNum(W_585) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2324 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2403, int _argc2395, V fr_2401, V t_2402, V _a2399, V _a2400, V[] _rest2396) => {
return (LAUNCH_2320 is var _t2404 && !Truthy(_t2404) ? _t2404 : (SEq(fr_2401, pinL_2321) ? Call(fly_2326, V.Undef, A_2323.Get(0), t_2402) : (SEq(fr_2401, pinR_2322) ? Call(fly_2326, V.Undef, A_2323.Get(1), t_2402) : (false ? V.True : V.False))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2405, int _argc2406, V _a2408, V _a2409, V _a2410, V _a2411, V[] _rest2407) => {
IC[] _ic2412 = _ic;
if (_self2405.IsNullish) _self2405 = GlobalV;
if (Truthy(LAUNCH_2320)) {
SetC(pinL_2321, "knock", ((V)(0D)), ref _ic2412[701]);
SetC(pinR_2322, "knock", ((V)(0D)), ref _ic2412[702]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2422, int _argc2413, V x_2419, V y_2420, V txt_2421, V _a2418, V[] _rest2414) => {
return Call(bubble_2325, V.Undef, x_2419, y_2420, txt_2421);
}, 3, "say", true)).Put("frame", Fn((V _self2423, int _argc2424, V t_2430, V dt_2431, V _a2428, V _a2429, V[] _rest2425) => {
MC[] _mc2447 = _mc;
IC[] _ic2432 = _ic;
if (_self2423.IsNullish) _self2423 = GlobalV;
SetC(GetC(FL_2318, "style", ref _ic2432[708]), "transform", SetC(GetC(FS_2319, "style", ref _ic2432[706]), "transform", GetC(GetC(GetC(ctx_582, "crl", ref _ic2432[703]), "style", ref _ic2432[704]), "transform", ref _ic2432[705]), ref _ic2432[707]), ref _ic2432[709]);
InvokeC(bubbles_2324, "forEach", ref _mc2447[303], Fn((V _arrowThis2441, int _argc2433, V b_2439, V j_2440, V _a2437, V _a2438, V[] _rest2434) => {
MC[] _mc2446 = _mc;
IC[] _ic2445 = _ic;
double a_2442 = 0;
V p_2443 = default;
double sc_2444 = 0;
a_2442 = ((ToNum(t_2430) - ToNum(GetC(b_2439, "t0", ref _ic2445[710]))) / 1000D);
p_2443 = Call(cl_18, V.Undef, ((V)((a_2442 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2444 = (LtN(p_2443, 1D) ? ((0.3 + (0.7 * ToNum(p_2443))) + (0.25 * FdLibm.Sin((ToNum(p_2443) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2439, "g", ref _ic2445[711]), "setAttribute", ref _mc2446[301], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2442 / 0.08))))));
InvokeC(GetC(b_2439, "g", ref _ic2445[714]), "setAttribute", ref _mc2446[302], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2439, "x", ref _ic2445[712]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2439, "y", ref _ic2445[713])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2442 * 4D))), j_2440))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2444)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1697 = Fn((V _self2448, int _argc2449, V t_2455, V _a2452, V _a2453, V _a2454, V[] _rest2450) => {
MC[] _mc2456 = _mc;
IC[] _ic2457 = _ic;
if (_self2448.IsNullish) _self2448 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2456[304]);
if (GtN(k_1571, 0.5)) {
Call(GV("setTimeout", ref _ic2457[717]), V.Undef, GetC(SFX_21, "splash", ref _ic2457[716]), ((V)(120D)));
}
if (GtN(k_1571, 0.85)) {
Call(GV("setTimeout", ref _ic2457[720]), V.Undef, GetC(SFX_21, "splash", ref _ic2457[719]), ((V)(260D)));
}
SetC(st_664, "shake", ((V)((3D + (26D * ToNum(k_1571))))), ref _ic2457[721]);
Invoke(ctx_582, "burst", ((V)(LX_1582)), ((V)((WY_1581 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1571)))))), Lit(ref _sh[72], _ln[72], ((V)((200D + (520D * ToNum(k_1571))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1571))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1571)))))));
Invoke(ctx_582, "burst", ((V)(LX_1582)), ((V)(WY_1581)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1571)))))), Lit(ref _sh[73], _ln[73], ((V)((100D + (150D * ToNum(k_1571))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_659, "forEach", ref _mc2456[307], Fn((V _arrowThis2466, int _argc2458, V fr_2464, V i_2465, V _a2462, V _a2463, V[] _rest2459) => {
IC[] _ic2471 = _ic;
double tx_2467 = 0;
double ty_2468 = 0;
V reach_2469 = default;
double T_2470 = 0;
tx_2467 = (ToNum(GetC(fr_2464, "x", ref _ic2471[722])) - LX_1582);
ty_2468 = ((ToNum(GetC(fr_2464, "y", ref _ic2471[723])) - 60D) - WY_1581);
reach_2469 = (Truthy(GetC(fr_2464, "in", ref _ic2471[724])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1571) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2470 = (0.42 + (System.Math.Abs(tx_2467) / 1400D));
if ((GtN(reach_2469, 0D) && (CV_1623 < 1D))) {
{
double j_2472 = 0;
double n_2473 = 0;
j_2472 = 0D;
n_2473 = Round((5D + (16D * ToNum(reach_2469))));
while (true) {
if (!((j_2472 < n_2473))) break;
double Tj_2475 = 0;
double ex_2476 = 0;
double ey_2477 = 0;
double vx_2478 = 0;
double vy_2479 = 0;
Tj_2475 = (T_2470 * (0.92 + (ToNum(Call(Rq_1629, V.Undef)) * 0.16)));
ex_2476 = (tx_2467 + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 50D));
ey_2477 = (ty_2468 + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 50D));
vx_2478 = (ex_2476 / Tj_2475);
vy_2479 = ((ey_2477 - (((0.5 * 900D) * Tj_2475) * Tj_2475)) / Tj_2475);
Call(spawn_1641, V.Undef, ((V)((LX_1582 + (Sign(tx_2467) * 14D)))), ((V)((WY_1581 - 8D))), ((V)(vx_2478)), ((V)(vy_2479)), ((V)((3D + (ToNum(Call(Rq_1629, V.Undef)) * (2D + (4D * ToNum(k_1571))))))), ((V)(((WY_1581 + ey_2477) + 4D))), ((V)(1D)));
j_2472++;
}
}
}
SetC(fr_2464, "hitAt", Add(Add(t_2455, ((V)((HSTOP_1618 * 1000D)))), ((V)((Truthy(GetC(fr_2464, "in", ref _ic2471[725])) ? 120D : ((CV_1623 >= 1D) ? ((CR1_1659 - 0.06) * 1000D) : (T_2470 * 1000D)))))), ref _ic2471[726]);
SetC(fr_2464, "knock", ((Truthy(GetC(fr_2464, "in", ref _ic2471[727])) ? GeN(k_1571, 0.5) : GeN(k_1571, 0.7)) ? V.True : V.False), ref _ic2471[728]);
SetC(fr_2464, "wetOn", (GetC(fr_2464, "in", ref _ic2471[729]) is var _t2480 && Truthy(_t2480) ? _t2480 : (GeN(k_1571, 0.3) ? V.True : V.False)), ref _ic2471[730]);
Call(GV("setTimeout", ref _ic2471[739]), V.Undef, Fn((V _arrowThis2498, int _argc2492, V _a2494, V _a2495, V _a2496, V _a2497, V[] _rest2493) => {
MC[] _mc2502 = _mc;
IC[] _ic2499 = _ic;
if (Truthy(((GetC(fr_2464, "wetOn", ref _ic2499[735]) is var _t2500 && !Truthy(_t2500) ? _t2500 : GetC(fr_2464, "knock", ref _ic2499[736])) is var _t2501 && !Truthy(_t2501) ? _t2501 : (!(Truthy(GetC(fr_2464, "in", ref _ic2499[737]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2502[306]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2464, "hitAt", ref _ic2471[738])) - ToNum(t_2455))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2457[740]), V.Undef, Fn((V _arrowThis2517, int _argc2511, V _a2513, V _a2514, V _a2515, V _a2516, V[] _rest2512) => {
MC[] _mc2518 = _mc;
Invoke(ctx_582, "toast", tr_1573.Get(1), ((V)((ToNum(W_585) / 2D))), ((V)(70D)), tr_1573.Get(2), (true ? V.True : V.False));
Invoke(ctx_582, "add", ((V)(pts_1574)), ((V)((ToNum(W_585) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1574).End())), tr_1573.Get(2));
if (GtN(k_1571, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2518[309]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1571 = SetC(st_664, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_664, "lipV", ref _ic2519[741])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2519[742]);
v_1572 = GetC(st_664, "lipV", ref _ic2519[743]);
tr_1573 = CallT(tierOf_63, V.Undef, v_1572);
pts_1574 = (Round(ToNum(v_1572)) * 10D);
PX_1575 = 390D;
PY_1576 = 244D;
RX_1577 = 186D;
RY_1578 = 44D;
TB_1579 = 19D;
IR_1580 = 24D;
WY_1581 = (PY_1576 + 9D);
LX_1582 = 370D;
ell_1583 = Fn((V _arrowThis2531, int _argc2520, V cx_2526, V cy_2527, V rx_2528, V ry_2529, V[] _rest2521) => {
V a_2530 = default;
a_2530 = (_argc2520 > 4 ? _rest2521[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2526)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2527)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2528)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2529)).S("\" ").V(a_2530).S("/>").End()));
}, 5, "", true);
b_1584 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1584.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2546[310], Fn((V _arrowThis2545, int _argc2532, V _a2534, V _a2535, V _a2536, V _a2537, V[] _rest2533) => {
V x_2540 = default;
V y_2542 = default;
V s_2544 = default;
{ V _t2538 = ListOf(_a2534);
{ V _t2539 = GetIdx(_t2538, 0D);
x_2540 = _t2539; }
{ V _t2541 = GetIdx(_t2538, 1D);
y_2542 = _t2541; }
{ V _t2543 = GetIdx(_t2538, 2D);
s_2544 = _t2543; }
}
b_1584.S("<g transform=\"translate(").V(x_2540).S(" ").V(y_2542).S(") scale(").V(s_2544).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2546[311], Fn((V _arrowThis2558, int _argc2547, V _a2549, V _a2550, V _a2551, V _a2552, V[] _rest2548) => {
V x_2555 = default;
V s_2557 = default;
{ V _t2553 = ListOf(_a2549);
{ V _t2554 = GetIdx(_t2553, 0D);
x_2555 = _t2554; }
{ V _t2556 = GetIdx(_t2553, 1D);
s_2557 = _t2556; }
}
b_1584.S("<g transform=\"translate(").V(x_2555).S(" 196) scale(").V(s_2557).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1584.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2559 = 0;
x_2559 = (-10D);
while (true) {
if (!(Lt(((V)(x_2559)), Add(W_585, ((V)(20D)))))) break;
b_1584.S("<path d=\"M").N(x_2559).S(" 210V164L").N((x_2559 + 7D)).S(" 156L").N((x_2559 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2559 = (x_2559 + 20D);
}
}
b_1584.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"").N((ToNum(H_586) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2561 = 0;
i_2561 = 0D;
while (true) {
if (!((i_2561 < 9D))) break;
b_1584.S("<path d=\"M").N(((i_2561 * 100D) - 60D)).S(" ").V(Add(H_586, ((V)(10D)))).S("L").N(((i_2561 * 100D) + 10D)).S(" 206H").N(((i_2561 * 100D) + 50D)).S("L").N(((i_2561 * 100D) - 10D)).S(" ").V(Add(H_586, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2561++;
}
}
R_1585 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2563 = 0;
i_2563 = 0D;
while (true) {
if (!((i_2563 < 70D))) break;
double x_2565 = 0;
double y_2566 = 0;
double q_2567 = 0;
x_2565 = (ToNum(Call(R_1585, V.Undef)) * ToNum(W_585));
y_2566 = (212D + (ToNum(Call(R_1585, V.Undef)) * (ToNum(H_586) - 212D)));
q_2567 = (0.7 + ((y_2566 - 206D) / 150D));
b_1584.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2565 - (3D * q_2567)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2566)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2567))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2567))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2567))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2567))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2567))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2567))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2567))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2567))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2563++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2546[312], Fn((V _arrowThis2580, int _argc2568, V _a2570, V i_2574, V _a2572, V _a2573, V[] _rest2569) => {
V x_2577 = default;
V y_2579 = default;
{ V _t2575 = ListOf(_a2570);
{ V _t2576 = GetIdx(_t2575, 0D);
x_2577 = _t2576; }
{ V _t2578 = GetIdx(_t2575, 1D);
y_2579 = _t2578; }
}
{
double j_2581 = 0;
j_2581 = 0D;
while (true) {
if (!((j_2581 < 6D))) break;
double fx_2583 = 0;
double fy_2584 = 0;
fx_2583 = (ToNum(Add(x_2577, ((V)((j_2581 * 9D))))) - 22D);
fy_2584 = ((ToNum(y_2579) - 6D) - ((j_2581 % 2D) * 5D));
b_1584.S("<path d=\"M").N(fx_2583).S(" ").V(Add(y_2579, ((V)(2D)))).S("V").N(fy_2584).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2583).S("\" cy=\"").N(fy_2584).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2574, ((V)(j_2581)))) % 5D))).S("\"/>");
j_2581++;
}
}
return default;
}, 2, "", true));
b_1584.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1584.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1584.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1584.S("<g id=\"ygpFlood\"></g>");
b_1584.V(Call(ell_1583, V.Undef, ((V)((PX_1575 + 6D))), ((V)(((PY_1576 + (3D * TB_1579)) + 6D))), ((V)((RX_1577 + 18D))), ((V)((RY_1578 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1584.S("<path d=\"M").N((PX_1575 - RX_1577)).S(" ").N(PY_1576).S("A").N(RX_1577).S(" ").N(RY_1578).S(" 0 1 1 ").N((PX_1575 + RX_1577)).S(" ").N(PY_1576).S("A").N(RX_1577).S(" ").N(RY_1578).S(" 0 1 1 ").N((PX_1575 - RX_1577)).S(" ").N(PY_1576).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1583, V.Undef, ((V)(PX_1575)), ((V)((PY_1576 - 3D))), ((V)((RX_1577 - 9D))), ((V)((RY_1578 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1584.V(Call(ell_1583, V.Undef, ((V)(PX_1575)), ((V)((PY_1576 + 2D))), ((V)((RX_1577 - IR_1580))), ((V)((RY_1578 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1586 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1586, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1583, V.Undef, ((V)(PX_1575)), ((V)(WY_1581)), ((V)(((RX_1577 - IR_1580) - 3D))), ((V)((RY_1578 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2546[313], Fn((V _arrowThis2597, int _argc2585, V _a2587, V i_2591, V _a2589, V _a2590, V[] _rest2586) => {
V x_2594 = default;
V y_2596 = default;
{ V _t2592 = ListOf(_a2587);
{ V _t2593 = GetIdx(_t2592, 0D);
x_2594 = _t2593; }
{ V _t2595 = GetIdx(_t2592, 1D);
y_2596 = _t2595; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1575)), x_2594)) - 16D)).S(" ").V(Add(((V)(WY_1581)), y_2596)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2591) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2546[314], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1575 + 60D)).S(" ").N((WY_1581 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1575 - 90D)).S(" ").N((WY_1581 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2519[744]);
duck_1587 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1588 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1589 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1575 - 112D)).S(" ").N((WY_1581 + 2D)).S(")").End()))));
ballG_1590 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[75], _ln[75], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1575 + 122D)).S(" ").N((WY_1581 + 2D)).S(")").End()))));
SetC(duckG_1589, "innerHTML", duck_1587, ref _ic2519[745]);
SetC(ballG_1590, "innerHTML", ballS_1588, ref _ic2519[746]);
SetC(scB_602, "innerHTML", ((V)(b_1584.Str)), ref _ic2519[747]);
InvokeC(scB_602, "appendChild", ref _mc2546[315], water_1586);
flood_1591 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)(PX_1575)), ((V)(((PY_1576 + (3D * TB_1579)) + 16D))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_602, "querySelector", ref _mc2546[316], ((V)("#ygpFlood"))));
YW_1592 = (WY_1581 + 2D);
splG_1593 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
wc_1594 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[77], _ln[77], ((V)("ygpWc"))), scF_610);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[78], _ln[78], ((V)((-20D))), ((V)(YW_1592)), Add(W_585, ((V)(40D))), H_586), wc_1594);
waterF_1595 = InvokeC(water_1586, "cloneNode", ref _mc2546[317], (true ? V.True : V.False));
InvokeC(waterF_1595, "setAttribute", ref _mc2546[318], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_610, "appendChild", ref _mc2546[319], waterF_1595);
ringG_1596 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
rings_1597 = InvokeC(Arr(((V)(LX_1582)), ((V)(506D)), ((V)(274D))), "map", ref _mc2546[320], Fn((V _arrowThis2605, int _argc2598, V x_2604, V _a2601, V _a2602, V _a2603, V[] _rest2599) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], x_2604, ((V)((YW_1592 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1596);
}, 1, "", true));
InvokeC(scF_610, "appendChild", ref _mc2546[321], duckG_1589);
InvokeC(scF_610, "appendChild", ref _mc2546[322], ballG_1590);
front_1598 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
spillG_1599 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
f_1600 = new JsStrBuf("");
f_1600.S("<path d=\"M").N((PX_1575 - RX_1577)).S(" ").N(PY_1576).S("A").N(RX_1577).S(" ").N(RY_1578).S(" 0 0 0 ").N((PX_1575 + RX_1577)).S(" ").N(PY_1576).S("L").N(((PX_1575 + RX_1577) - IR_1580)).S(" ").N((PY_1576 + 2D)).S("A").N((RX_1577 - IR_1580)).S(" ").N((RY_1578 - 7D)).S(" 0 0 1 ").N(((PX_1575 - RX_1577) + IR_1580)).S(" ").N((PY_1576 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1600.S("<path d=\"M").N(((PX_1575 - RX_1577) + 8D)).S(" ").N((PY_1576 + 6D)).S("A").N((RX_1577 - 8D)).S(" ").N((RY_1578 - 2D)).S(" 0 0 0 ").N(((PX_1575 + RX_1577) - 8D)).S(" ").N((PY_1576 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2546[323], Fn((V _arrowThis2617, int _argc2606, V _a2608, V _a2609, V _a2610, V _a2611, V[] _rest2607) => {
double yt_2618 = 0;
double yb_2619 = 0;
V c_2614 = default;
V j_2616 = default;
{ V _t2612 = ListOf(_a2608);
{ V _t2613 = GetIdx(_t2612, 0D);
c_2614 = _t2613; }
{ V _t2615 = GetIdx(_t2612, 1D);
j_2616 = _t2615; }
}
yt_2618 = ((PY_1576 + 4D) + (ToNum(j_2616) * TB_1579));
yb_2619 = (yt_2618 + TB_1579);
f_1600.S("<path d=\"M").N((PX_1575 - RX_1577)).S(" ").N(yt_2618).S("A").N(RX_1577).S(" ").N(RY_1578).S(" 0 0 0 ").N((PX_1575 + RX_1577)).S(" ").N(yt_2618).S("L").N((PX_1575 + RX_1577)).S(" ").N(yb_2619).S("A").N(RX_1577).S(" ").N(RY_1578).S(" 0 0 1 ").N((PX_1575 - RX_1577)).S(" ").N(yb_2619).S("Z\" fill=\"").V(c_2614).S("\" stroke=\"").S((SEqN(j_2616, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1575 - RX_1577)).S("\" cy=\"").N((yt_2618 + (TB_1579 / 2D))).S("\" r=\"").N((TB_1579 / 2D)).S("\" fill=\"").V(c_2614).S("\"/><circle cx=\"").N((PX_1575 + RX_1577)).S("\" cy=\"").N((yt_2618 + (TB_1579 / 2D))).S("\" r=\"").N((TB_1579 / 2D)).S("\" fill=\"").V(c_2614).S("\"/>").S("<path d=\"M").N(((PX_1575 - RX_1577) + 12D)).S(" ").N((yt_2618 + 5D)).S("A").N((RX_1577 - 12D)).S(" ").N(RY_1578).S(" 0 0 0 ").N(((PX_1575 + RX_1577) - 12D)).S(" ").N((yt_2618 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2616, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2546[324], Fn((V _arrowThis2628, int _argc2620, V u_2626, V i_2627, V _a2624, V _a2625, V[] _rest2621) => {
double x_2629 = 0;
double y_2630 = 0;
double sc_2631 = 0;
x_2629 = (PX_1575 + ((ToNum(u_2626) * RX_1577) * 0.92));
y_2630 = (((PY_1576 + 4D) + (TB_1579 * 1.5)) + ((RY_1578 * System.Math.Sqrt((1D - ((ToNum(u_2626) * ToNum(u_2626)) * 0.85)))) * 0.98));
sc_2631 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2626) * ToNum(u_2626)) * 0.7))));
f_1600.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2629)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2630)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2631)))).S(")\">").S((NumTruthy((ToNum(i_2627) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1600.S("<circle cx=\"").N((PX_1575 + (RX_1577 * 0.7))).S("\" cy=\"").N((((PY_1576 + 4D) + (TB_1579 * 0.5)) + (RY_1578 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1598, "innerHTML", ((V)(f_1600.Str)), ref _ic2519[748]);
spots_1601 = Arr(Lit(ref _sh[80], _ln[80], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[81], _ln[81], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[82], _ln[82], ((V)(506D)), ((V)((WY_1581 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[83], _ln[83], ((V)(274D)), ((V)((WY_1581 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_659, "forEach", ref _mc2546[325], Fn((V _arrowThis2640, int _argc2632, V fr_2638, V i_2639, V _a2636, V _a2637, V[] _rest2633) => {
return Object_assign(fr_2638, GetK(spots_1601, i_2639), Lit(ref _sh[84], _ln[84], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_659, "forEach", ref _mc2546[331], Fn((V _arrowThis2648, int _argc2641, V fr_2647, V _a2644, V _a2645, V _a2646, V[] _rest2642) => {
MC[] _mc2650 = _mc;
IC[] _ic2649 = _ic;
InvokeC(GetC(fr_2647, "c", ref _ic2649[749]), "hide", ref _mc2650[326], (false ? V.True : V.False));
InvokeC(GetC(fr_2647, "c", ref _ic2649[752]), "yaw", ref _mc2650[327], ((V)((Truthy(GetC(fr_2647, "in", ref _ic2649[751])) ? 0D : (LtN(GetC(fr_2647, "side", ref _ic2649[750]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2647, "c", ref _ic2649[756]), "set", ref _mc2650[328], GetC(fr_2647, "x", ref _ic2649[753]), GetC(fr_2647, "y", ref _ic2649[754]), GetC(fr_2647, "size", ref _ic2649[755]));
InvokeC(GetC(fr_2647, "c", ref _ic2649[757]), "depth", ref _mc2650[329], ((V)(0D)));
InvokeC(GetC(fr_2647, "c", ref _ic2649[758]), "play", ref _mc2650[330], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_652, "yaw", ref _mc2546[332], ((V)(0D)));
InvokeC(me_652, "rot", ref _mc2546[333], ((V)(0D)));
InvokeC(me_652, "depth", ref _mc2546[334], ((V)(0D)));
InvokeC(me_652, "hide", ref _mc2546[335], (false ? V.True : V.False));
InvokeC(me_652, "play", ref _mc2546[336], ((V)("idle")));
InvokeC(GetI(rings_1597, 1), "setAttribute", ref _mc2546[337], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1597, 2), "setAttribute", ref _mc2546[338], ((V)("opacity")), ((V)(0.85)));
vr_1602 = Round(ToNum(v_1572));
LV_1603 = ((vr_1602 >= 100D) ? 2D : ((vr_1602 >= 80D) ? 1D : 0D));
BIG_1604 = ((vr_1602 >= 90D) ? V.True : V.False);
PLAY_1605 = 1300D;
T0p_1606 = tNow_658;
noticeAt_1607 = Add(T0p_1606, ((V)(PLAY_1605)));
fallAt_1608 = Add(noticeAt_1607, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1603));
hitAt_1609 = Add(fallAt_1608, ((V)(560D)));
fx_1610 = Lit(ref _sh[85], _ln[85], Arr(), Arr(), Arr(), Arr());
pre_1611 = Call(preScene_1695, V.Undef, ((V)(LV_1603)));
BIGs_1612 = (Truthy(BIG_1604) ? Call(bigScene_1696, V.Undef) : V.Null);
hit_1613 = (false ? V.True : V.False);
WO_1614 = ((V)("#1a5fb0"));
WB_1615 = ((V)("#46aef0"));
WL_1616 = ((V)("#a6e3ff"));
km_1617 = Min(ToNum(k_1571), 1.1);
HSTOP_1618 = (0.06 + (0.06 * km_1617));
H1_1619 = (26D + (130D * km_1617));
R1_1620 = (30D + (92D * Min(ToNum(k_1571), 1.05)));
H2_1621 = (LtN(k_1571, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1571), 1.15))));
WC_1622 = (20D + (34D * km_1617));
CV_1623 = ((Round(ToNum(v_1572)) >= 90D) ? 1D : 0D);
LENS_1624 = (((CV_1623 <= 0D) && (Round(ToNum(v_1572)) >= 80D)) ? V.True : V.False);
T2_1625 = 0.16;
HOLD_1626 = (((T2_1625 + 0.42) + 0.16) + ((CV_1623 >= 1D) ? (0.78 + (0.08 * km_1617)) : ((CV_1623 > 0D) ? 0.25 : 0D)));
T3_1627 = (HOLD_1626 + ((CV_1623 >= 1D) ? 0.22 : 0.3));
POP_1628 = (((H2_1621 > 0D) ? (T3_1627 + 0.52) : 0.45) + HSTOP_1618);
Rq_1629 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1630 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1593);
backG_1631 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1593);
colG_1632 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1593);
frontG_1633 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1593);
dropG_1634 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
foam_1635 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)("#ffffff")), WL_1616, ((V)(1.5)), ((V)(0D))), ringL_1630);
foamPatch_1636 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], ((V)(LX_1582)), ((V)((WY_1581 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("#ffffff")), ((V)(0D))), ringL_1630);
{
JsStrBuf d_2651 = null;
d_2651 = JsStrBuf.Local("");
{
double i_2652 = 0;
i_2652 = 0D;
while (true) {
if (!((i_2652 < 16D))) break;
double a_2654 = 0;
double r_2655 = 0;
a_2654 = ((i_2652 / 16D) * ToNum(TAU_22));
r_2655 = (NumTruthy((i_2652 % 2D)) ? 0.62 : 1D);
d_2651.S((NumTruthy(i_2652) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2654) * r_2655) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2654) * r_2655) * 26D)))));
i_2652++;
}
}
InvokeC(foam_1635, "setAttribute", ref _mc2546[339], ((V)("d")), ((V)(string.Concat(d_2651.Str, "Z"))));
}
srings_1637 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2546[340], Fn((V _arrowThis2663, int _argc2656, V d0_2662, V _a2659, V _a2660, V _a2661, V[] _rest2657) => {
return Lit(ref _sh[89], _ln[89], d0_2662, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[88], _ln[88], ((V)(LX_1582)), ((V)((WY_1581 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), ringL_1630));
}, 1, "", true));
minis_1638 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[759]), V.Undef, ((V)(12D)))).V, "map", ref _mc2546[341], Fn((V _arrowThis2670, int _argc2664, V _a2666, V _a2667, V _a2668, V _a2669, V[] _rest2665) => {
return Lit(ref _sh[91], _ln[91], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(0D))), ringL_1630), ((V)((-9D))));
}, 0, "", true));
splats_1639 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[760]), V.Undef, ((V)(12D)))).V, "map", ref _mc2546[342], Fn((V _arrowThis2677, int _argc2671, V _a2673, V _a2674, V _a2675, V _a2676, V[] _rest2672) => {
return Lit(ref _sh[93], _ln[93], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[92], _ln[92], ((V)(1D)), ((V)(1D)), WL_1616, WB_1615, ((V)(1.2)), ((V)(0D))), ringL_1630), ((V)((-9D))));
}, 0, "", true));
drops_1640 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[762]), V.Undef, ((V)(Round((30D + (110D * km_1617))))))).V, "map", ref _mc2546[343], Fn((V _arrowThis2684, int _argc2678, V _a2680, V _a2681, V _a2682, V _a2683, V[] _rest2679) => {
IC[] _ic2686 = _ic;
V g_2685 = default;
g_2685 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("display:none"))), dropG_1634);
SetC(g_2685, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1615).S("\" stroke=\"").V(WO_1614).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic2686[761]);
return Lit(ref _sh[95], _ln[95], g_2685, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1641 = Fn((V _arrowThis2700, int _argc2687, V x_2693, V y_2694, V vx_2695, V vy_2696, V[] _rest2688) => {
MC[] _mc2712 = _mc;
IC[] _ic2713 = _ic;
V q_2701 = default;
V h_2702 = default;
V r_2697 = default;
V ly_2698 = default;
V ns_2699 = default;
r_2697 = (_argc2687 > 4 ? _rest2688[0] : V.Undef);
ly_2698 = (_argc2687 > 5 ? _rest2688[1] : V.Undef);
ns_2699 = (_argc2687 > 6 ? _rest2688[2] : V.Undef);
q_2701 = InvokeC(drops_1640, "find", ref _mc2712[344], Fn((V _arrowThis2710, int _argc2703, V d_2709, V _a2706, V _a2707, V _a2708, V[] _rest2704) => {
IC[] _ic2711 = _ic;
return (!(Truthy(GetC(d_2709, "on", ref _ic2711[763]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_2701))) {
return default;
}
Object_assign(q_2701, Lit(ref _sh[96], _ln[96], ((V)(1D)), x_2693, y_2694, vx_2695, vy_2696, ly_2698, ns_2699));
SetC(GetC(GetC(q_2701, "g", ref _ic2713[764]), "style", ref _ic2713[765]), "display", ((V)("")), ref _ic2713[766]);
InvokeC(GetC(GetC(q_2701, "g", ref _ic2713[767]), "firstChild", ref _ic2713[768]), "setAttribute", ref _mc2712[345], ((V)("r")), Call(r2_20, V.Undef, r_2697));
h_2702 = GetC(GetC(q_2701, "g", ref _ic2713[769]), "lastChild", ref _ic2713[770]);
InvokeC(h_2702, "setAttribute", ref _mc2712[346], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_2697) * 0.32)))));
InvokeC(h_2702, "setAttribute", ref _mc2712[347], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2697)) * 0.35)))));
InvokeC(h_2702, "setAttribute", ref _mc2712[348], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2697)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1642 = Fn((V _arrowThis2722, int _argc2714, V x_2720, V y_2721, V _a2718, V _a2719, V[] _rest2715) => {
return (((System.Math.Abs((ToNum(x_2720) - PX_1575)) < ((RX_1577 - IR_1580) - 8D)) && LtN(y_2721, (WY_1581 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1643 = ((V)(0D));
land_1644 = Fn((V _arrowThis2731, int _argc2723, V x_2729, V y_2730, V _a2727, V _a2728, V[] _rest2724) => {
MC[] _mc2743 = _mc;
V L2_2732 = default;
V q_2733 = default;
L2_2732 = (Truthy(Call(inPool_1642, V.Undef, x_2729, y_2730)) ? minis_1638 : splats_1639);
q_2733 = (InvokeC(L2_2732, "find", ref _mc2743[349], Fn((V _arrowThis2741, int _argc2734, V o_2740, V _a2737, V _a2738, V _a2739, V[] _rest2735) => {
IC[] _ic2742 = _ic;
return (((ToNum(su_1643) - ToNum(GetC(o_2740, "t0", ref _ic2742[771]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t2744 && Truthy(_t2744) ? _t2744 : GetI(L2_2732, 0));
Object_assign(q_2733, Lit(ref _sh[97], _ln[97], su_1643, x_2729, y_2730));
return default;
}, 2, "", true);
crowns_1645 = InvokeC(Arr(Lit(ref _sh[102], _ln[102], ((V)(0D)), ((V)((H1_1619 * ((CV_1623 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1620)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)(T3_1627)), ((V)((H1_1619 * 0.45))), ((V)((R1_1620 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1621 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2546[350], Fn((V _arrowThis2752, int _argc2745, V c_2751, V _a2748, V _a2749, V _a2750, V[] _rest2746) => {
return Object_assign(c_2751, Lit(ref _sh[101], _ln[101], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], WL_1616, WO_1614, ((V)(2.2)), ((V)("round"))), backG_1631), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], WB_1615, WO_1614, ((V)(2.2)), ((V)("round"))), frontG_1633), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), frontG_1633)));
}, 1, "", true));
colE_1647 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], WB_1615, WO_1614, ((V)(2.4)), ((V)("round"))), colG_1632);
colC_1648 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], WL_1616), colG_1632);
colH_1649 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), colG_1632);
headOut_1650 = 0D;
colD_1651 = Fn((V _arrowThis2764, int _argc2753, V h_2759, V wb_2760, V wn_2761, V rh_2762, V[] _rest2754) => {
V yc_2765 = default;
V yn_2766 = default;
V X_2767 = default;
V Y_2768 = default;
V dx_2763 = default;
dx_2763 = (_argc2753 > 4 ? _rest2754[0] : V.Undef);
rh_2762 = ((V)(Min(ToNum(rh_2762), (ToNum(h_2759) / 2.6))));
yc_2765 = Add(((V)((-ToNum(h_2759)))), rh_2762);
yn_2766 = Add(yc_2765, ((V)((ToNum(rh_2762) * 0.7))));
X_2767 = Fn((V _arrowThis2776, int _argc2769, V x_2775, V _a2772, V _a2773, V _a2774, V[] _rest2770) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1582)), dx_2763), x_2775));
}, 1, "", true);
Y_2768 = Fn((V _arrowThis2784, int _argc2777, V y_2783, V _a2780, V _a2781, V _a2782, V[] _rest2778) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1581)), y_2783));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_2767, V.Undef, ((V)((-ToNum(wb_2760)))))).S(" ").V(Call(Y_2768, V.Undef, ((V)(0D)))).S("C").V(Call(X_2767, V.Undef, ((V)(((-ToNum(wb_2760)) * 0.55))))).S(" ").V(Call(Y_2768, V.Undef, ((V)(((-ToNum(h_2759)) * 0.15))))).S(" ").V(Call(X_2767, V.Undef, ((V)((-ToNum(wn_2761)))))).S(" ").V(Call(Y_2768, V.Undef, ((V)(((-ToNum(h_2759)) * 0.42))))).S(" ").V(Call(X_2767, V.Undef, ((V)((-ToNum(wn_2761)))))).S(" ").V(Call(Y_2768, V.Undef, yn_2766)).S("C").V(Call(X_2767, V.Undef, ((V)((-ToNum(wn_2761)))))).S(" ").V(Call(Y_2768, V.Undef, ((V)((ToNum(yn_2766) - (ToNum(rh_2762) * 0.3)))))).S(" ").V(Call(X_2767, V.Undef, ((V)((-ToNum(rh_2762)))))).S(" ").V(Call(Y_2768, V.Undef, Add(yc_2765, ((V)((ToNum(rh_2762) * 0.3)))))).S(" ").V(Call(X_2767, V.Undef, ((V)((-ToNum(rh_2762)))))).S(" ").V(Call(Y_2768, V.Undef, yc_2765)).S("A").V(Call(r2_20, V.Undef, rh_2762)).S(" ").V(Call(r2_20, V.Undef, rh_2762)).S(" 0 0 1 ").V(Call(X_2767, V.Undef, rh_2762)).S(" ").V(Call(Y_2768, V.Undef, yc_2765)).S("C").V(Call(X_2767, V.Undef, rh_2762)).S(" ").V(Call(Y_2768, V.Undef, Add(yc_2765, ((V)((ToNum(rh_2762) * 0.3)))))).S(" ").V(Call(X_2767, V.Undef, wn_2761)).S(" ").V(Call(Y_2768, V.Undef, ((V)((ToNum(yn_2766) - (ToNum(rh_2762) * 0.3)))))).S(" ").V(Call(X_2767, V.Undef, wn_2761)).S(" ").V(Call(Y_2768, V.Undef, yn_2766)).S("C").V(Call(X_2767, V.Undef, wn_2761)).S(" ").V(Call(Y_2768, V.Undef, ((V)(((-ToNum(h_2759)) * 0.42))))).S(" ").V(Call(X_2767, V.Undef, ((V)((ToNum(wb_2760) * 0.55))))).S(" ").V(Call(Y_2768, V.Undef, ((V)(((-ToNum(h_2759)) * 0.15))))).S(" ").V(Call(X_2767, V.Undef, wb_2760)).S(" ").V(Call(Y_2768, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1653 = (GeN(k_1571, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[107], _ln[107], ((V)(0D))), scB_602) : V.Null);
if (Truthy(bow_1653)) {
SetC(bow_1653, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2546[351], Fn((V _arrowThis2793, int _argc2785, V c_2791, V i_2792, V _a2789, V _a2790, V[] _rest2786) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1582 - 300D) + (ToNum(i_2792) * 9D))).S(" ").N((WY_1581 - 10D)).S("A").N((300D - (ToNum(i_2792) * 9D))).S(" ").N((210D - (ToNum(i_2792) * 7D))).S(" 0 0 1 ").N(((LX_1582 + 300D) - (ToNum(i_2792) * 9D))).S(" ").N((WY_1581 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_2791).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2546[352], ((V)(""))), ref _ic2519[772]);
}
if (Truthy(bow_1653)) {
InvokeC(scB_602, "insertBefore", ref _mc2546[353], bow_1653, water_1586);
}
if (GeN(k_1571, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2546[355], ((V)(0D)), ((V)((GtN(k_1571, 0.7) ? 7D : 4D)))), "forEach", ref _mc2546[356], Fn((V _arrowThis2802, int _argc2794, V u_2800, V i_2801, V _a2798, V _a2799, V[] _rest2795) => {
MC[] _mc2816 = _mc;
IC[] _ic2815 = _ic;
double x_2803 = 0;
double y0_2804 = 0;
V e_2805 = default;
V pd_2806 = default;
x_2803 = (PX_1575 + (ToNum(u_2800) * RX_1577));
y0_2804 = ((PY_1576 + 4D) + ((RY_1578 * System.Math.Sqrt((1D - (ToNum(u_2800) * ToNum(u_2800))))) * 0.95));
e_2805 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(Fn((V _arrowThis2814, int _argc2807, V hw_2813, V _a2810, V _a2811, V _a2812, V[] _rest2808) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_2803 - ToNum(hw_2813)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2804)))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_2803 - ToNum(hw_2813)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2804 + 22D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((x_2803 - ToNum(hw_2813)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2804 + 40D))), hw_2813))).S("Q").V(Call(r2_20, V.Undef, ((V)(x_2803)))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2804 + 50D))), hw_2813))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(((V)(x_2803)), hw_2813)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2804 + 40D))), hw_2813))).S("Q").V(Call(r2_20, V.Undef, Add(Add(((V)(x_2803)), hw_2813), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2804 + 22D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(x_2803)), hw_2813))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2804)))).S("Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_2801) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D)), ((V)("scale(1 0.01)")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_2803)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_2804)))).S("px").End()))), spillG_1599);
pd_2806 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[109], _ln[109], Call(r2_20, V.Undef, ((V)(x_2803))), Call(r2_20, V.Undef, ((V)((y0_2804 + 50D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.7))), spillG_1599);
PushC(GetC(fx_1610, "spills", ref _ic2815[773]), ref _mc2816[354], Lit(ref _sh[110], _ln[110], e_2805, pd_2806, ((V)((0.12 + (ToNum(i_2801) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_659, "forEach", ref _mc2546[358], Fn((V _arrowThis2824, int _argc2817, V fr_2823, V _a2820, V _a2821, V _a2822, V[] _rest2818) => {
MC[] _mc2826 = _mc;
IC[] _ic2825 = _ic;
SetC(fr_2823, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], GetC(fr_2823, "x", ref _ic2825[774]), (Truthy(GetC(fr_2823, "in", ref _ic2825[776])) ? ((V)((-99D))) : Add(GetC(fr_2823, "y", ref _ic2825[775]), ((V)(2D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.75)))), ref _ic2825[777]);
InvokeC(scB_602, "insertBefore", ref _mc2826[357], GetC(fr_2823, "pud", ref _ic2825[778]), water_1586);
SetC(fr_2823, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_2823, "x", ref _ic2825[779])).S(" ").N((ToNum(GetC(fr_2823, "y", ref _ic2825[780])) - 40D)).S(")").End()))), scF_610), ref _ic2825[781]);
return default;
}, 1, "", true));
U0_1655 = 0.04;
F0_1656 = ((CV_1623 >= 1D) ? 0.72 : 0.66);
F1_1657 = (F0_1656 + ((CV_1623 >= 1D) ? 0.26 : 0.24));
CR0_1658 = U0_1655;
CR1_1659 = F1_1657;
CBR_1660 = (F0_1656 - 0.12);
CH_1661 = (CR1_1659 + ((CV_1623 >= 1D) ? (0.12 + (0.08 * km_1617)) : 0.1));
CD_1662 = (CH_1661 + ((CV_1623 >= 1D) ? 0.55 : 0.5));
CTOP_1663 = (-30D);
cvId_1664 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1629, V.Undef)) * 1000000D))).End()));
cvG_1665 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[113], _ln[113], ((V)("display:none"))), scF_610);
lensG_1666 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
SetC(cvG_1665, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1664).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient><clipPath id=\"").V(cvId_1664).S("c\"><path/></clipPath></defs>").End())), ref _ic2519[782]);
cvClip_1667 = InvokeC(cvG_1665, "querySelector", ref _mc2546[359], ((V)("clipPath path")));
cvBody_1668 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1664).S("g)").End()))), cvG_1665);
cvIn_1669 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[115], _ln[115], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1664).S("c)").End()))), cvG_1665);
cvLight_1670 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("#a6e3ff")), ((V)(0.35))), cvIn_1669);
cvFoam_1671 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), cvG_1665);
cvEdge_1672 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("none")), WO_1614, ((V)(3D)), ((V)("round"))), cvG_1665);
cvRim_1673 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], ((V)("none")), ((V)("#ffffff")), ((V)(5D)), ((V)("round")), ((V)("round")), ((V)(0.7))), cvIn_1669);
caus_1674 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[783]), V.Undef, ((V)(((CV_1623 > 0D) ? 7D : 0D))))).V, "map", ref _mc2546[360], Fn((V _arrowThis2833, int _argc2827, V _a2829, V _a2830, V _a2831, V _a2832, V[] _rest2828) => {
return Lit(ref _sh[121], _ln[121], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[120], _ln[120], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1629, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1629, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0.3))), cvIn_1669), ((V)((ToNum(Call(Rq_1629, V.Undef)) * ToNum(W_585)))), ((V)((30D + (ToNum(Call(Rq_1629, V.Undef)) * (ToNum(H_586) - 60D))))), ((V)(((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1675 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[784]), V.Undef, ((V)(((CV_1623 > 0D) ? 16D : 0D))))).V, "map", ref _mc2546[361], Fn((V _arrowThis2840, int _argc2834, V _a2836, V _a2837, V _a2838, V _a2839, V[] _rest2835) => {
return Lit(ref _sh[123], _ln[123], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[122], _ln[122], Call(r2_20, V.Undef, ((V)((2.5 + (ToNum(Call(Rq_1629, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6))), cvIn_1669), ((V)((ToNum(Call(Rq_1629, V.Undef)) * ToNum(W_585)))), ((V)((ToNum(H_586) * (0.3 + (ToNum(Call(Rq_1629, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1629, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1629, V.Undef)) * 6D))));
}, 0, "", true));
strk_1676 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[785]), V.Undef, ((V)(((CV_1623 > 0D) ? 6D : 0D))))).V, "map", ref _mc2546[362], Fn((V _arrowThis2847, int _argc2841, V _a2843, V _a2844, V _a2845, V _a2846, V[] _rest2842) => {
return Lit(ref _sh[125], _ln[125], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.45))), cvIn_1669), ((V)((ToNum(Call(Rq_1629, V.Undef)) * ToNum(W_585)))), ((V)((ToNum(H_586) * ToNum(Call(Rq_1629, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1629, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1677 = 7D;
blg_1678 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[786]), V.Undef, ((V)(nB_1677)))).V, "map", ref _mc2546[363], Fn((V _arrowThis2856, int _argc2848, V __2854, V i_2855, V _a2852, V _a2853, V[] _rest2849) => {
return Lit(ref _sh[126], _ln[126], ((V)((ToNum(Add(Add(i_2855, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 0.3))))) / nB_1677))), ((V)(((0.56 + (ToNum(Call(Rq_1629, V.Undef)) * 0.12)) / nB_1677))), ((V)((28D + (ToNum(Call(Rq_1629, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1679 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[787]), V.Undef, ((V)(3D)))).V, "map", ref _mc2546[364], Fn((V _arrowThis2866, int _argc2857, V __2863, V i_2864, V a_2865, V _a2862, V[] _rest2858) => {
return Lit(ref _sh[127], _ln[127], ((V)((ToNum(Add(Add(i_2864, ((V)(0.3))), ((V)((ToNum(Call(Rq_1629, V.Undef)) * 0.4))))) / ToNum(GetLen(a_2865))))), ((V)((11D + (ToNum(Call(Rq_1629, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1629, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1680 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[788]), V.Undef, ((V)(9D)))).V, "map", ref _mc2546[365], Fn((V _arrowThis2875, int _argc2867, V __2873, V i_2874, V _a2871, V _a2872, V[] _rest2868) => {
return Lit(ref _sh[128], _ln[128], ((V)((ToNum(Add(Add(i_2874, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1629, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1629, V.Undef)) * 9D)))));
}, 2, "", true));
fdr_1681 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[790]), V.Undef, ((V)(((CV_1623 >= 1D) ? 14D : ((CV_1623 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2546[367], Fn((V _arrowThis2882, int _argc2876, V _a2878, V _a2879, V _a2880, V _a2881, V[] _rest2877) => {
MC[] _mc2885 = _mc;
IC[] _ic2886 = _ic;
V g_2883 = default;
double r_2884 = 0;
g_2883 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[129], _ln[129], ((V)("display:none"))), cvG_1665);
r_2884 = (5D + (ToNum(Call(Rq_1629, V.Undef)) * 9D));
InvokeC(cvG_1665, "insertBefore", ref _mc2885[366], g_2883, cvBody_1668);
SetC(g_2883, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2884)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2884 * 1.25))))).S("\" fill=\"").V(WB_1615).S("\" stroke=\"").V(WO_1614).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2884 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2884) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2884) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic2886[789]);
return Lit(ref _sh[130], _ln[130], g_2883, ((V)(((CV_1623 >= 1D) ? (20D + (ToNum(Call(Rq_1629, V.Undef)) * (ToNum(W_585) - 40D))) : (PX_1575 + (((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 0.6) * ToNum(W_585)))))), ((V)(((F0_1656 - 0.14) + (ToNum(Call(Rq_1629, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1629, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1682 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[791]), V.Undef, ((V)(((CV_1623 >= 1D) ? 26D : ((CV_1623 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2546[368], Fn((V _arrowThis2893, int _argc2887, V _a2889, V _a2890, V _a2891, V _a2892, V[] _rest2888) => {
return Lit(ref _sh[132], _ln[132], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[131], _ln[131], Call(r2_20, V.Undef, ((V)((3D + (ToNum(Call(Rq_1629, V.Undef)) * 6D))))), ((V)((-99D))), WB_1615, WO_1614, ((V)(2D))), cvG_1665), ((V)(0D)));
}, 0, "", true));
nL_1683 = ((CV_1623 >= 1D) ? Round((6D + (4D * km_1617))) : ((CV_1623 > 0D) ? 4D : (Truthy(LENS_1624) ? 11D : 0D)));
eTop_1684 = Fn((V _arrowThis2901, int _argc2894, V y0_2900, V _a2897, V _a2898, V _a2899, V[] _rest2895) => {
return ((V)((CH_1661 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_2900) - CTOP_1663) / (ToNum(Add(H_586, ((V)(110D)))) - CTOP_1663)))), ((V)(0D)), ((V)(1D))))) * (CD_1662 - CH_1661)))));
}, 1, "", true);
lens_1685 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2519[794]), V.Undef, ((V)(nL_1683)))).V, "map", ref _mc2546[369], Fn((V _arrowThis2910, int _argc2902, V __2908, V i_2909, V _a2906, V _a2907, V[] _rest2903) => {
IC[] _ic2914 = _ic;
double r_2911 = 0;
V g_2912 = default;
double y0_2913 = 0;
r_2911 = (Truthy(LENS_1624) ? (15D + (ToNum(Call(Rq_1629, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1629, V.Undef)) * 12D)));
g_2912 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[133], _ln[133], ((V)(0D))), lensG_1666);
y0_2913 = ((CV_1623 >= 1D) ? (16D + (ToNum(Call(Rq_1629, V.Undef)) * (ToNum(H_586) - 66D))) : ((CV_1623 > 0D) ? ((ToNum(H_586) * 0.22) + ((ToNum(Call(Rq_1629, V.Undef)) * ToNum(H_586)) * 0.5)) : ((ToNum(H_586) * 0.1) + (ToNum(Call(Rq_1629, V.Undef)) * ((ToNum(H_586) * 0.8) - 50D)))));
SetC(g_2912, "innerHTML", ((V)(JsStrBuf.Begin().S("<path stroke=\"#e6f6ff\" stroke-opacity=\"0.5\" stroke-linecap=\"round\" fill=\"none\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.7))))).S("\"/><ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2911)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2911 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2911) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_2911)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2911 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2911) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2911) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_2911) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2911) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_2911 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2911) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic2914[792]);
return Lit(ref _sh[134], _ln[134], g_2912, GetC(g_2912, "firstChild", ref _ic2914[793]), ((V)(r_2911)), ((V)((((CV_1623 > 0D) && (CV_1623 < 1D)) ? (PX_1575 + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1629, V.Undef)) * (ToNum(W_585) - 60D)))))), ((V)(y0_2913)), ((CV_1623 >= 1D) ? Call(eTop_1684, V.Undef, ((V)(y0_2913))) : ((V)(((CV_1623 > 0D) ? ((CH_1661 + 0.06) + (ToNum(Call(Rq_1629, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1629, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1629, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1629, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1629, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1629, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1686 = 0D;
cvHit_1687 = 0D;
cvB_1688 = Lit(ref _sh[135], _ln[135], ((V)(PX_1575)), ((V)(WY_1581)), ((V)(150D)), ((V)(WY_1581)));
shakeOff_1692 = Fn((V _arrowThis2924, int _argc2915, V fr_2921, V q_2922, V E_2923, V _a2920, V[] _rest2916) => {
IC[] _ic2927 = _ic;
double s_2925 = 0;
double dec_2926 = 0;
s_2925 = (ToNum(q_2922) / 0.55);
dec_2926 = (1D - s_2925);
SetC(E_2923, "spin", Add((GetC(E_2923, "spin", ref _ic2927[795]) is var _t2928 && Truthy(_t2928) ? _t2928 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_2922) * ToNum(TAU_22)) * 6.5))) * dec_2926)))), ref _ic2927[796]);
SetC(E_2923, "sq", Add((GetC(E_2923, "sq", ref _ic2927[797]) is var _t2929 && Truthy(_t2929) ? _t2929 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_2922) * ToNum(TAU_22)) * 13D))) * dec_2926)))), ref _ic2927[798]);
SetC(E_2923, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_2922) * ToNum(TAU_22)) * 6.5))))), ref _ic2927[799]);
SetC(E_2923, "earR", ((V)((-ToNum(GetC(E_2923, "earL", ref _ic2927[800]))))), ref _ic2927[801]);
SetC(E_2923, "close", ((V)(1D)), ref _ic2927[802]);
SetC(E_2923, "open", ((V)(0.3)), ref _ic2927[803]);
SetC(fr_2921, "flT", ((V)((ToNum((GetC(fr_2921, "flT", ref _ic2927[804]) is var _t2930 && Truthy(_t2930) ? _t2930 : ((V)(0D)))) - (1D / 60D)))), ref _ic2927[805]);
if ((LeN(GetC(fr_2921, "flT", ref _ic2927[806]), 0D) && (s_2925 < 0.85))) {
double dir_2931 = 0;
SetC(fr_2921, "flT", ((V)(0.03)), ref _ic2927[807]);
dir_2931 = (LtN(Call(Rq_1629, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1641, V.Undef, Add(Add(GetC(fr_2921, "x", ref _ic2927[808]), (GetC(fr_2921, "dx", ref _ic2927[809]) is var _t2932 && Truthy(_t2932) ? _t2932 : ((V)(0D)))), ((V)((dir_2931 * 16D)))), ((V)(((Truthy(GetC(fr_2921, "in", ref _ic2927[811])) ? (WY_1581 - 24D) : (ToNum(GetC(fr_2921, "y", ref _ic2927[810])) - 44D)) + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 30D)))), ((V)((dir_2931 * (120D + (ToNum(Call(Rq_1629, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1629, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1629, V.Undef)) * 3D)))), (Truthy(GetC(fr_2921, "in", ref _ic2927[813])) ? ((V)((WY_1581 + 4D))) : Add(GetC(fr_2921, "y", ref _ic2927[812]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1693 = Fn((V _arrowThis2943, int _argc2933, V fr_2939, V q_2940, V E_2941, V i_2942, V[] _rest2934) => {
IC[] _ic2946 = _ic;
double hp_2944 = 0;
double dn_2945 = 0;
hp_2944 = (Truthy(GetC(fr_2939, "in", ref _ic2946[814])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2940) * ToNum(TAU_22)) / 0.5))), i_2942)))));
dn_2945 = (Truthy(GetC(fr_2939, "in", ref _ic2946[815])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2940) * ToNum(TAU_22)) / 0.5))), i_2942))))));
Object_assign(E_2941, Lit(ref _sh[136], _ln[136], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_2944))), ((V)((((-0.12) * hp_2944) + (0.13 * dn_2945)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2940) * 9D))), i_2942)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2940) * 14D))), i_2942))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2940) * 14D))), i_2942))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1582 - ToNum(GetC(fr_2939, "x", ref _ic2946[816]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1694 = Arr(scB_602, scF_610);
return NewObj(1).Put("update", Fn((V _self2947, int _argc2948, V dt_2954, V t_2955, V _a2952, V _a2953, V[] _rest2949) => {
MC[] _mc2958 = _mc;
IC[] _ic2964 = _ic;
double ts_2956 = 0;
V meY_2957 = default;
if (_self2947.IsNullish) _self2947 = GlobalV;
ts_2956 = ((ToNum(t_2955) - ToNum(T0p_1606)) / 1000D);
InvokeC(pre_1611, "update", ref _mc2958[370], t_2955, dt_2954, hit_1613);
if (Truthy(BIGs_1612)) {
InvokeC(BIGs_1612, "frame", ref _mc2958[371], t_2955, dt_2954);
}
if (!(Truthy(hit_1613))) {
V u_2959 = default;
V y_2960 = default;
u_2959 = Call(cl_18, V.Undef, ((V)(((ToNum(t_2955) - ToNum(fallAt_1608)) / (ToNum(hitAt_1609) - ToNum(fallAt_1608))))), ((V)(0D)), ((V)(1D)));
y_2960 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1581 + 48D))), ((V)((ToNum(u_2959) * ToNum(u_2959)))));
InvokeC(me_652, "set", ref _mc2958[372], ((V)(LX_1582)), y_2960, ((V)(128D)));
InvokeC(me_652, "rot", ref _mc2958[373], ((V)((4D * FdLibm.Sin((ts_2956 * 9D))))), ((V)(50D)), ((V)(62D)));
InvokeC(me_652, "pose", ref _mc2958[374], NewObj(6).Spread(Call(HUP_663, V.Undef, ((V)(ts_2956)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1602 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1602 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_2956 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_2956 * 19D))))))).V);
InvokeC(me_652, "hide", ref _mc2958[375], (Lt(t_2955, fallAt_1608) ? V.True : V.False));
if (Ge(t_2955, hitAt_1609)) {
hit_1613 = (true ? V.True : V.False);
InvokeC(pre_1611, "commit", ref _mc2958[376]);
Call(boom_1697, V.Undef, t_2955);
if (Truthy(BIGs_1612)) {
InvokeC(BIGs_1612, "afterBoom", ref _mc2958[377]);
}
}
} else {
double u_2961 = 0;
u_2961 = ((ToNum(t_2955) - ToNum(hitAt_1609)) / 1000D);
InvokeC(me_652, "rot", ref _mc2958[378], ((V)(0D)));
InvokeC(GetI(rings_1597, 0), "setAttribute", ref _mc2958[379], ((V)("opacity")), ((V)(((u_2961 < POP_1628) ? 0D : 0.85))));
if ((u_2961 < HSTOP_1618)) {
InvokeC(me_652, "hide", ref _mc2958[380], (false ? V.True : V.False));
InvokeC(me_652, "set", ref _mc2958[381], ((V)(LX_1582)), ((V)((WY_1581 + 30D))), ((V)(128D)));
InvokeC(me_652, "pose", ref _mc2958[382], Lit(ref _sh[137], _ln[137], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_2961 < POP_1628)) {
InvokeC(me_652, "hide", ref _mc2958[383], (true ? V.True : V.False));
} else {
double q_2962 = 0;
V E_2963 = default;
q_2962 = (u_2961 - POP_1628);
E_2963 = Lit(ref _sh[138], _ln[138], ((V)(1D)), ((V)(1D)));
InvokeC(me_652, "hide", ref _mc2958[384], (false ? V.True : V.False));
InvokeC(me_652, "set", ref _mc2958[385], ((V)(LX_1582)), ((V)((((WY_1581 + 36D) + (FdLibm.Sin((u_2961 * 3D)) * 2D)) + ((q_2962 < 0.22) ? ((0.22 - q_2962) * 60D) : 0D)))), ((V)(128D)));
if ((q_2962 < 0.22)) {
Object_assign(E_2963, Lit(ref _sh[139], _ln[139], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_2962 < 0.34)) {
Object_assign(E_2963, Lit(ref _sh[140], _ln[140], ((V)(((0.2 * (0.34 - q_2962)) / 0.12))), ((V)(0.8))));
} else {
if ((q_2962 < 0.89)) {
Call(shakeOff_1692, V.Undef, (GetC(me_652, "fr", ref _ic2964[817]) is var _t2965 && Truthy(_t2965) ? _t2965 : SetC(me_652, "fr", Lit(ref _sh[141], _ln[141], ((V)(LX_1582)), ((V)(1D))), ref _ic2964[818])), ((V)((q_2962 - 0.34))), E_2963);
} else {
Call(laugh_1693, V.Undef, Lit(ref _sh[142], _ln[142], ((V)((LX_1582 - 1D))), ((V)(1D))), ((V)((q_2962 - 0.89))), E_2963, ((V)(0D)));
}
}
}
InvokeC(me_652, "pose", ref _mc2958[386], E_2963);
}
}
}
if (Truthy(hit_1613)) {
double u_2966 = 0;
V wy_2967 = default;
V sh_2968 = default;
double sx_2969 = 0;
double sy_2970 = 0;
u_2966 = ((ToNum(t_2955) - ToNum(hitAt_1609)) / 1000D);
Call(splashUpd_1654, V.Undef, ((V)(u_2966)), dt_2954);
InvokeC(GetC(fx_1610, "sheets", ref _ic2964[822]), "forEach", ref _mc2958[389], Fn((V _arrowThis2978, int _argc2971, V q_2977, V _a2974, V _a2975, V _a2976, V[] _rest2972) => {
MC[] _mc2982 = _mc;
IC[] _ic2981 = _ic;
V w_2979 = default;
V fade_2980 = default;
w_2979 = Call(cl_18, V.Undef, ((V)(((u_2966 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_2980 = Call(cl_18, V.Undef, ((V)((1D - ((u_2966 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_2977, "e", ref _ic2981[820]), "setAttribute", ref _mc2982[387], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2977, "len", ref _ic2981[819])) * ToNum(w_2979)))))).S(" 999").End())));
InvokeC(GetC(q_2977, "e", ref _ic2981[821]), "setAttribute", ref _mc2982[388], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_2980))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1610, "spills", ref _ic2964[828]), "forEach", ref _mc2958[394], Fn((V _arrowThis2990, int _argc2983, V q_2989, V _a2986, V _a2987, V _a2988, V[] _rest2984) => {
MC[] _mc2994 = _mc;
IC[] _ic2993 = _ic;
V w_2991 = default;
V fade_2992 = default;
w_2991 = Call(cl_18, V.Undef, ((V)(((u_2966 - ToNum(GetC(q_2989, "dl", ref _ic2993[823]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_2992 = Call(cl_18, V.Undef, ((V)((1D - ((u_2966 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_2989, "e", ref _ic2993[824]), "setAttribute", ref _mc2994[390], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_2991)))))).S(")").End())));
InvokeC(GetC(q_2989, "e", ref _ic2993[825]), "setAttribute", ref _mc2994[391], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_2992))))));
InvokeC(GetC(q_2989, "pd", ref _ic2993[826]), "setAttribute", ref _mc2994[392], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_2991)) * ToNum(Add(((V)(0.5)), k_1571))))))));
InvokeC(GetC(q_2989, "pd", ref _ic2993[827]), "setAttribute", ref _mc2994[393], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_2991)) * ToNum(Add(((V)(0.5)), k_1571))))))));
return default;
}, 1, "", true));
if (GtN(k_1571, 0.45)) {
V fw_2995 = default;
double fe_2996 = 0;
fw_2995 = Call(cl_18, V.Undef, ((V)(((u_2966 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_2996 = (1D - Pow((1D - ToNum(fw_2995)), 3D));
InvokeC(flood_1591, "setAttribute", ref _mc2958[395], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((RX_1577 + 10D) + ((120D + (320D * (ToNum(k_1571) - 0.45))) * fe_2996))))));
InvokeC(flood_1591, "setAttribute", ref _mc2958[396], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((RY_1578 * 0.8) + ((14D + (40D * (ToNum(k_1571) - 0.45))) * fe_2996))))));
InvokeC(flood_1591, "setAttribute", ref _mc2958[397], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_2995) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_2966 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1571, 0.5) && (u_2966 > 0.55)) && (u_2966 < 2.2))) {
SetC(st_664, "rainT", ((V)((ToNum((GetC(st_664, "rainT", ref _ic2964[829]) is var _t2997 && Truthy(_t2997) ? _t2997 : ((V)(0D)))) - ToNum(dt_2954)))), ref _ic2964[830]);
if (LeN(GetC(st_664, "rainT", ref _ic2964[831]), 0D)) {
SetC(st_664, "rainT", ((V)(0.03)), ref _ic2964[832]);
Invoke(ctx_582, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic2964[833]), "random", ref _mc2958[398])) * ToNum(W_585)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1571)))))), Lit(ref _sh[143], _ln[143], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1571)));
}
}
wy_2967 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_2966 * 12D)) * ToNum(k_1571)) * 5D) * FdLibm.Exp(((-u_2966) * 1.6))) + ((Max(0D, (ToNum(k_1571) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_2966 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1586, "setAttribute", ref _mc2958[399], ((V)("transform")), wy_2967);
InvokeC(waterF_1595, "setAttribute", ref _mc2958[400], ((V)("transform")), wy_2967);
InvokeC(Arr(duckG_1589, ballG_1590), "forEach", ref _mc2958[402], Fn((V _arrowThis3006, int _argc2998, V g_3004, V i_3005, V _a3002, V _a3003, V[] _rest2999) => {
MC[] _mc3009 = _mc;
double bx_3007 = 0;
double by_3008 = 0;
bx_3007 = ((((Truthy(i_3005) ? 1D : (-1D)) * 18D) * ToNum(k_1571)) * Min(1D, (u_2966 * 3D)));
by_3008 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_2966 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1571)))) * (GtN(k_1571, 0.4) ? 1D : 0.3));
InvokeC(g_3004, "setAttribute", ref _mc3009[401], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3005) ? (PX_1575 + 122D) : (PX_1575 - 112D)) + bx_3007))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1581 + 2D) + by_3008))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3008 * (Truthy(i_3005) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_2968 = Add(((u_2966 < HSTOP_1618) ? GetC(st_664, "shake", ref _ic2964[834]) : ((V)((ToNum(GetC(st_664, "shake", ref _ic2964[835])) * FdLibm.Exp(((-(u_2966 - HSTOP_1618)) * 5D)))))), ((V)((((CV_1623 > 0D) && ((u_2966 - HSTOP_1618) > CR1_1659)) ? (((CV_1623 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_2966 - HSTOP_1618) - CR1_1659)) * 8D))) : 0D))));
sx_2969 = ((ToNum(InvokeC(GV("Math", ref _ic2964[836]), "random", ref _mc2958[403])) - 0.5) * ToNum(sh_2968));
sy_2970 = ((ToNum(InvokeC(GV("Math", ref _ic2964[837]), "random", ref _mc2958[404])) - 0.5) * ToNum(sh_2968));
InvokeC(shakeG_1694, "forEach", ref _mc2958[406], Fn((V _arrowThis3017, int _argc3010, V g_3016, V _a3013, V _a3014, V _a3015, V[] _rest3011) => {
MC[] _mc3018 = _mc;
return InvokeC(g_3016, "setAttribute", ref _mc3018[405], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_2969)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_2970)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_582, "crl", ref _ic2964[838]), "style", ref _ic2964[839]), "transform", ((V)((GtN(sh_2968, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_2969 / ToNum(W_585)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_2970 / ToNum(H_586)) * 100D))))).S("%)").End() : ""))), ref _ic2964[840]);
}
meY_2957 = (!(Truthy(hit_1613)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1581 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2955) - ToNum(fallAt_1608)) / (ToNum(hitAt_1609) - ToNum(fallAt_1608))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1581)));
InvokeC(friends_659, "forEach", ref _mc2958[419], Fn((V _arrowThis3027, int _argc3019, V fr_3025, V i_3026, V _a3023, V _a3024, V[] _rest3020) => {
MC[] _mc3056 = _mc;
IC[] _ic3038 = _ic;
V c_3028 = default;
V sd_3029 = default;
double ph_3030 = 0;
V wetK_3031 = default;
V E_3032 = default;
V dx_3033 = default;
V dy_3034 = default;
V rot_3035 = default;
double u_3036 = 0;
double qh_3037 = 0;
c_3028 = GetC(fr_3025, "c", ref _ic3038[841]);
sd_3029 = GetC(fr_3025, "side", ref _ic3038[842]);
ph_3030 = (ToNum(i_3026) * 1.7);
wetK_3031 = (GetC(fr_3025, "in", ref _ic3038[843]) is var _t3039 && Truthy(_t3039) ? _t3039 : (GeN(k_1571, 0.3) ? V.True : V.False));
E_3032 = V.Undef;
dx_3033 = ((V)(0D));
dy_3034 = ((V)(0D));
rot_3035 = ((V)(0D));
u_3036 = (Truthy((hit_1613 is var _t3040 && !Truthy(_t3040) ? _t3040 : (IsFiniteV(GetC(fr_3025, "hitAt", ref _ic3038[845])) ? V.True : V.False))) ? ((ToNum(t_2955) - ToNum(GetC(fr_3025, "hitAt", ref _ic3038[844]))) / 1000D) : (-1D));
qh_3037 = (Truthy(hit_1613) ? ((ToNum(t_2955) - ToNum(hitAt_1609)) / 1000D) : (-1D));
if (((!(Truthy(hit_1613)) || (u_3036 < 0D)) || !(Truthy(GetC(fr_3025, "wetOn", ref _ic3038[846]))))) {
if (Truthy((hit_1613 is var _t3041 && !Truthy(_t3041) ? _t3041 : (!(Truthy(wetK_3031)) ? V.True : V.False)))) {
Call(laugh_1693, V.Undef, fr_3025, ((V)(qh_3037)), (E_3032 = NewObj(0).V), i_3026);
if ((qh_3037 < POP_1628)) {
Object_assign(E_3032, Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1582 - ToNum(GetC(fr_3025, "x", ref _ic3038[847]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3042 = default;
double hp_3043 = 0;
V lu_3044 = default;
brace_3042 = (Truthy(wetK_3031) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1613) ? (((CV_1623 >= 1D) && !(Truthy(GetC(fr_3025, "in", ref _ic3038[849])))) ? ((((ToNum(t_2955) - ToNum(hitAt_1609)) / 1000D) - HSTOP_1618) - CBR_1660) : (0.3 + ((ToNum(t_2955) - ToNum(GetC(fr_3025, "hitAt", ref _ic3038[848]))) / 1000D))) : (((CV_1623 >= 1D) && !(Truthy(GetC(fr_3025, "in", ref _ic3038[850])))) ? (-1D) : (((ToNum(t_2955) - ToNum(hitAt_1609)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3043 = Max(0D, FdLibm.Sin(((ts_2956 * 10D) + ph_3030)));
lu_3044 = (Truthy(((hit_1613 is var _t3045 && !Truthy(_t3045) ? _t3045 : ((CV_1623 > 0D) ? V.True : V.False)) is var _t3046 && !Truthy(_t3046) ? _t3046 : (!(Truthy(GetC(fr_3025, "in", ref _ic3038[851]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_2955) - ToNum(hitAt_1609)) / 1000D) - HSTOP_1618) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3032 = Lit(ref _sh[145], _ln[145], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1582 - ToNum(GetC(fr_3025, "x", ref _ic3038[852]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1575 - ToNum(GetC(fr_3025, "x", ref _ic3038[853]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3044), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_2957) - (ToNum(GetC(fr_3025, "y", ref _ic3038[854])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3044)) * (1D - ToNum(brace_3042))))), ((V)(((1D - ToNum(brace_3042)) * (1D - ToNum(lu_3044))))), ((V)(((1D - ToNum(brace_3042)) * (1D - ToNum(lu_3044))))), ((V)((((0.6 + (0.4 * ToNum(lu_3044))) * (1D - ToNum(brace_3042))) + (0.35 * ToNum(brace_3042))))), ((V)((0.95 * ToNum(brace_3042)))), ((V)((Truthy(GetC(fr_3025, "in", ref _ic3038[855])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_2956 * 10D) + ph_3030)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_2956 * 10D) + ph_3030)))))), ((V)((Truthy(GetC(fr_3025, "in", ref _ic3038[856])) ? 0D : (((9D * hp_3043) * (1D - ToNum(brace_3042))) * (1D - (0.7 * ToNum(lu_3044))))))), ((V)((((Truthy(GetC(fr_3025, "in", ref _ic3038[857])) ? (0.04 * FdLibm.Sin(((ts_2956 * 9D) + ph_3030))) : ((hp_3043 > 0.15) ? ((-0.08) * hp_3043) : ((0.12 * (0.15 - hp_3043)) / 0.15))) * (1D - ToNum(brace_3042))) + (0.2 * ToNum(brace_3042))))), ((V)((((Truthy(GetC(fr_3025, "in", ref _ic3038[858])) ? (6D * FdLibm.Sin(((ts_2956 * 7D) + ph_3030))) : 0D) * (1D - ToNum(brace_3042))) + ((9D * ToNum(sd_3029)) * ToNum(brace_3042))))));
}
} else {
if (Truthy(GetC(fr_3025, "in", ref _ic3038[859]))) {
E_3032 = Lit(ref _sh[146], _ln[146], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3025, "knock", ref _ic3038[860]))) {
double F_3047 = 0;
double Hf_3048 = 0;
F_3047 = (0.55 + (0.45 * Min(1D, ToNum(k_1571))));
Hf_3048 = (80D + (220D * ToNum(k_1571)));
if ((u_3036 < F_3047)) {
double a_3049 = 0;
a_3049 = (u_3036 / F_3047);
dy_3034 = ((V)(((((-Hf_3048) * 4D) * a_3049) * (1D - a_3049))));
rot_3035 = ((V)(((16D * ToNum(sd_3029)) * FdLibm.Sin((a_3049 * System.Math.PI)))));
Object_assign(E_3032, Lit(ref _sh[147], _ln[147], ((V)(((a_3049 < 0.5) ? ((-0.24) * (1D - (2D * a_3049))) : ((-0.14) * ((2D * a_3049) - 1D))))), ((V)(((720D * a_3049) * ToNum(sd_3029)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3049 > 0.25) && (a_3049 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3036 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3036 * 30D)))))), ((V)(((a_3049 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3050 = 0;
q_3050 = (u_3036 - F_3047);
if (!(Truthy(GetC(fr_3025, "dunk", ref _ic3038[861])))) {
SetC(fr_3025, "dunk", ((V)(1D)), ref _ic3038[862]);
Call(land_1644, V.Undef, GetC(fr_3025, "x", ref _ic3038[863]), ((V)((WY_1581 + 2D))));
Call(land_1644, V.Undef, ((V)((ToNum(GetC(fr_3025, "x", ref _ic3038[864])) - 20D))), ((V)((WY_1581 + 4D))));
{
double j_3051 = 0;
j_3051 = 0D;
while (true) {
if (!((j_3051 < 10D))) break;
double a2_3053 = 0;
double sp_3054 = 0;
a2_3053 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1629, V.Undef)) - 0.5) * 2.2));
sp_3054 = (140D + (ToNum(Call(Rq_1629, V.Undef)) * 160D));
Call(spawn_1641, V.Undef, Add(GetC(fr_3025, "x", ref _ic3038[865]), ((V)((FdLibm.Cos(a2_3053) * 10D)))), ((V)((WY_1581 - 4D))), ((V)((FdLibm.Cos(a2_3053) * sp_3054))), ((V)((FdLibm.Sin(a2_3053) * sp_3054))), ((V)((2.5 + (ToNum(Call(Rq_1629, V.Undef)) * 3D)))), ((V)(((WY_1581 - 6D) + (ToNum(Call(Rq_1629, V.Undef)) * 20D)))));
j_3051++;
}
}
}
dy_3034 = ((V)(((q_3050 < 0.14) ? ((34D * q_3050) / 0.14) : (34D * Max(0D, (1D - ((q_3050 - 0.14) / 0.22)))))));
if ((q_3050 < 0.36)) {
Object_assign(E_3032, Lit(ref _sh[148], _ln[148], ((V)(((q_3050 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3050 < 0.5)) {
Object_assign(E_3032, Lit(ref _sh[149], _ln[149], ((V)(((0.15 * (0.5 - q_3050)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3050 < 1.05)) {
Call(shakeOff_1692, V.Undef, fr_3025, ((V)((q_3050 - 0.5))), E_3032);
} else {
Call(laugh_1693, V.Undef, fr_3025, ((V)((q_3050 - 1.05))), E_3032, i_3026);
}
}
}
}
} else {
if ((u_3036 < 0.12)) {
Object_assign(E_3032, Lit(ref _sh[150], _ln[150], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3029))))));
} else {
if ((u_3036 < 0.6)) {
Object_assign(E_3032, Lit(ref _sh[151], _ln[151], ((V)((0.28 * Max(0D, (1D - ((u_3036 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3029)) * (1D - ((u_3036 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3036 * 20D)))))));
} else {
if ((u_3036 < 1.15)) {
Call(shakeOff_1692, V.Undef, fr_3025, ((V)((u_3036 - 0.6))), E_3032);
} else {
Call(laugh_1693, V.Undef, fr_3025, ((V)((u_3036 - 1.15))), E_3032, i_3026);
}
}
}
}
InvokeC(GetK(rings_1597, (GetC(fr_3025, "ri", ref _ic3038[866]) is var _t3055 && Truthy(_t3055) ? _t3055 : ((V)(1D)))), "setAttribute", ref _mc3056[407], ((V)("opacity")), ((V)((LtN(dy_3034, (-12D)) ? 0D : 0.85))));
} else {
double pw_3057 = 0;
E_3032 = Lit(ref _sh[152], _ln[152], ((V)(Max(0D, (1D - (Max(0D, (u_3036 - 2D)) * 0.3))))));
if (Truthy(BIG_1604)) {
double D2_3058 = 0;
double GU_3059 = 0;
D2_3058 = (ToNum(sd_3029) * 34D);
GU_3059 = Max(1.2, (((CD_1662 - CR1_1659) + 0.06) + 0.45));
if ((u_3036 < 0.35)) {
double a_3060 = 0;
double e_3061 = 0;
a_3060 = (u_3036 / 0.35);
e_3061 = (1D - ((1D - a_3060) * (1D - a_3060)));
dx_3033 = ((V)((D2_3058 * e_3061)));
dy_3034 = ((V)(((-26D) * FdLibm.Sin((a_3060 * System.Math.PI)))));
rot_3035 = ((V)(((ToNum(sd_3029) * 86D) * e_3061)));
Object_assign(E_3032, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3036 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3036 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3036 < GU_3059)) {
double q_3062 = 0;
q_3062 = (u_3036 - 0.35);
dx_3033 = ((V)(D2_3058));
rot_3035 = ((V)((ToNum(sd_3029) * (86D + ((7D * FdLibm.Exp(((-q_3062) * 9D))) * FdLibm.Cos((q_3062 * 30D)))))));
Object_assign(E_3032, Lit(ref _sh[154], _ln[154], ((V)(((q_3062 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3062 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3062 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3062 * 3D))))), ((V)(0.05))));
} else {
if ((u_3036 < (GU_3059 + 0.35))) {
double a_3063 = 0;
double e_3064 = 0;
a_3063 = ((u_3036 - GU_3059) / 0.35);
e_3064 = ((a_3063 * a_3063) * (3D - (2D * a_3063)));
dx_3033 = ((V)(D2_3058));
rot_3035 = ((V)(((ToNum(sd_3029) * 86D) * (1D - e_3064))));
dy_3034 = ((V)(((-20D) * FdLibm.Sin((a_3063 * System.Math.PI)))));
Object_assign(E_3032, Lit(ref _sh[155], _ln[155], ((V)(0.5)), ((V)((120D + (50D * a_3063)))), ((V)((120D + (50D * a_3063)))), ((V)(((a_3063 < 0.5) ? (-0.1) : (0.12 * (1D - a_3063)))))));
} else {
if ((u_3036 < (GU_3059 + 0.9))) {
dx_3033 = ((V)(D2_3058));
Call(shakeOff_1692, V.Undef, fr_3025, ((V)(((u_3036 - GU_3059) - 0.35))), E_3032);
} else {
dx_3033 = ((V)(D2_3058));
Call(laugh_1693, V.Undef, fr_3025, ((V)(((u_3036 - GU_3059) - 0.9))), E_3032, i_3026);
if (!(Truthy(GetC(fr_3025, "said", ref _ic3038[867])))) {
SetC(fr_3025, "said", ((V)(1D)), ref _ic3038[868]);
InvokeC(BIGs_1612, "say", ref _mc3056[408], Add(GetC(fr_3025, "x", ref _ic3038[869]), ((V)(D2_3058))), ((V)((ToNum(GetC(fr_3025, "y", ref _ic3038[870])) - 150D))), ((V)((Truthy(i_3026) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3025, "knock", ref _ic3038[871]))) {
double F_3065 = 0;
double D2_3066 = 0;
F_3065 = 0.5;
D2_3066 = (ToNum(sd_3029) * (20D + (40D * ToNum(k_1571))));
if ((u_3036 < F_3065)) {
double a_3067 = 0;
a_3067 = (u_3036 / F_3065);
dx_3033 = ((V)((D2_3066 * (1D - ((1D - a_3067) * (1D - a_3067))))));
dy_3034 = ((V)(((((-(30D + (30D * ToNum(k_1571)))) * 4D) * a_3067) * (1D - a_3067))));
rot_3035 = ((V)(((ToNum(sd_3029) * 22D) * FdLibm.Sin((a_3067 * System.Math.PI)))));
Object_assign(E_3032, Lit(ref _sh[156], _ln[156], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3036 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3036 * 35D)))))), ((V)(((ToNum(sd_3029) * 260D) * a_3067))), ((V)((-0.3)))));
} else {
double q_3068 = 0;
q_3068 = (u_3036 - F_3065);
dx_3033 = ((V)(D2_3066));
if ((q_3068 < 0.45)) {
Object_assign(E_3032, Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3068) * 9D))) * FdLibm.Cos((q_3068 * 30D))) + 0.04))), ((V)(((ToNum(sd_3029) * 260D) * Max(0D, (1D - (q_3068 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3068 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3068 < 1D)) {
double g_3069 = 0;
g_3069 = (q_3068 - 0.45);
Object_assign(E_3032, ((g_3069 < 0.15) ? Lit(ref _sh[158], _ln[158], ((V)((1D - (g_3069 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3069 < 0.42) ? Lit(ref _sh[159], _ln[159], ((V)((20D * FdLibm.Sin((((g_3069 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[160], _ln[160], ((V)((0.18 * (1D - ((g_3069 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3068 < 1.55)) {
Call(shakeOff_1692, V.Undef, fr_3025, ((V)((q_3068 - 1D))), E_3032);
} else {
Call(laugh_1693, V.Undef, fr_3025, ((V)((q_3068 - 1.55))), E_3032, i_3026);
}
}
}
}
} else {
double D2_3070 = 0;
D2_3070 = (ToNum(sd_3029) * (10D + (14D * ToNum(k_1571))));
if ((u_3036 < 0.1)) {
dx_3033 = ((V)((((D2_3070 * 0.4) * u_3036) / 0.1)));
Object_assign(E_3032, Lit(ref _sh[161], _ln[161], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3029))))));
} else {
if ((u_3036 < 0.6)) {
double a_3071 = 0;
a_3071 = ((u_3036 - 0.1) / 0.5);
dx_3033 = ((V)((D2_3070 * (0.4 + (0.6 * (1D - ((1D - a_3071) * (1D - a_3071))))))));
Object_assign(E_3032, Lit(ref _sh[162], _ln[162], ((V)((8D * FdLibm.Sin((Min(1D, (a_3071 * 1.6)) * System.Math.PI))))), ((V)(((a_3071 < 0.3) ? (-0.12) : (0.1 * (1D - a_3071))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3029)) * (1D - a_3071)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3036 < 1.15)) {
dx_3033 = ((V)(D2_3070));
Call(shakeOff_1692, V.Undef, fr_3025, ((V)((u_3036 - 0.6))), E_3032);
} else {
dx_3033 = ((V)(D2_3070));
Call(laugh_1693, V.Undef, fr_3025, ((V)((u_3036 - 1.15))), E_3032, i_3026);
}
}
}
}
}
pw_3057 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3036 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1571))));
InvokeC(GetC(fr_3025, "pud", ref _ic3038[872]), "setAttribute", ref _mc3056[409], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_3057))))));
InvokeC(GetC(fr_3025, "pud", ref _ic3038[873]), "setAttribute", ref _mc3056[410], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_3057))))));
InvokeC(GetC(fr_3025, "pud", ref _ic3038[875]), "setAttribute", ref _mc3056[411], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_3025, "x", ref _ic3038[874]), ((V)((ToNum(dx_3033) * 0.5))))));
}
}
if (Truthy(((GetC(fr_3025, "wetOn", ref _ic3038[876]) is var _t3072 && !Truthy(_t3072) ? _t3072 : ((u_3036 >= 0D) ? V.True : V.False)) is var _t3073 && !Truthy(_t3073) ? _t3073 : ((CV_1623 < 1D) ? V.True : V.False)))) {
V w2_3074 = default;
w2_3074 = Call(cl_18, V.Undef, ((V)((u_3036 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3025, "slap", ref _ic3038[877]), "setAttribute", ref _mc3056[412], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3074))) * ((u_3036 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3025, "slap", ref _ic3038[880]), "setAttribute", ref _mc3056[413], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3025, "x", ref _ic3038[878]), dx_3033))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3025, "y", ref _ic3038[879]), dy_3034)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3074))))))).S(")").End())));
}
{
V PR_3075 = default;
PR_3075 = InvokeC(pre_1611, "friend", ref _mc3056[414], fr_3025, i_3026, t_2955, dt_2954);
if (Truthy(PR_3075)) {
V w_3076 = default;
V M_3077 = default;
w_3076 = GetC(PR_3075, "w", ref _ic3038[881]);
M_3077 = NewObj(0).V;
{
foreach (V _k3078 in ForInKeys(GetC(PR_3075, "E", ref _ic3038[882]))) {
V kk_3079 = default;
kk_3079 = _k3078;
SetK(M_3077, kk_3079, ((V)((ToNum(GetK(GetC(PR_3075, "E", ref _ic3038[883]), kk_3079)) * (1D - ToNum(w_3076))))));
}
}
{
foreach (V _k3080 in ForInKeys(E_3032)) {
V kk_3081 = default;
kk_3081 = _k3080;
SetK(M_3077, kk_3081, Add((GetK(M_3077, kk_3081) is var _t3082 && Truthy(_t3082) ? _t3082 : ((V)(0D))), ((V)((ToNum(GetK(E_3032, kk_3081)) * ToNum(w_3076))))));
}
}
E_3032 = M_3077;
dx_3033 = Call(lerp_19, V.Undef, GetC(PR_3075, "dx", ref _ic3038[884]), dx_3033, w_3076);
dy_3034 = Call(lerp_19, V.Undef, GetC(PR_3075, "dy", ref _ic3038[885]), dy_3034, w_3076);
rot_3035 = Call(lerp_19, V.Undef, GetC(PR_3075, "rot", ref _ic3038[886]), rot_3035, w_3076);
}
}
if (Truthy((BIGs_1612 is var _t3083 && !Truthy(_t3083) ? _t3083 : InvokeC(BIGs_1612, "own", ref _mc3056[415], fr_3025, t_2955)))) {
return default;
}
SetC(fr_3025, "dx", dx_3033, ref _ic3038[887]);
InvokeC(c_3028, "pose", ref _mc3056[416], E_3032);
InvokeC(c_3028, "rot", ref _mc3056[417], rot_3035, ((V)(50D)), ((V)(92D)));
InvokeC(c_3028, "set", ref _mc3056[418], Add(GetC(fr_3025, "x", ref _ic3038[888]), dx_3033), Add(GetC(fr_3025, "y", ref _ic3038[889]), dy_3034), GetC(fr_3025, "size", ref _ic3038[890]));
return default;
}, 2, "", true));
if (Truthy(((hit_1613 is var _t3084 && !Truthy(_t3084) ? _t3084 : (((ToNum(t_2955) - ToNum(hitAt_1609)) > Max(3300D, ((POP_1628 + ((CV_1623 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3085 && !Truthy(_t3085) ? _t3085 : (!(Truthy(GetC(st_664, "done", ref _ic2964[891]))) ? V.True : V.False)))) {
SetC(st_664, "done", ((V)(1D)), ref _ic2964[892]);
InvokeC(ctx_582, "finish", ref _mc2958[420], Lit(ref _sh[163], _ln[163], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1572))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_664, "top", ref _ic2964[893])))).S(" \u00b7 ").V(GetC(st_664, "boosts", ref _ic2964[894])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__684, V.Undef, dt_2954, t_2955);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_682 = Fn((V _self3086, int _argc3087, V dt_3093, V t_3094, V _a3091, V _a3092, V[] _rest3088) => {
MC[] _mc3107 = _mc;
IC[] _ic3106 = _ic;
V fly_3095 = default;
V fk_3096 = default;
V A_3097 = default;
V B_3098 = default;
Tup ct_3099 = default;
double sx_3100 = 0;
double sy_3101 = 0;
Tup cam_3102 = default;
V zz_3103 = default;
V tr_3104 = default;
V gv_3105 = default;
if (_self3086.IsNullish) _self3086 = GlobalV;
fly_3095 = (SEqS(GetC(st_664, "phase", ref _ic3106[895]), "fly") ? V.True : V.False);
fk_3096 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_664, "v", ref _ic3106[896])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_664, "z", Call(lerp_19, V.Undef, GetC(st_664, "z", ref _ic3106[897]), ((V)(((Z0_657 * (1D - (0.1 * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_664, "v", ref _ic3106[898])) - 40D) / 70D))), ((V)(0D)), ((V)(1D))))))) * (1D + (0.07 * ToNum(GetC(st_664, "punch", ref _ic3106[899]))))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3093)) * 6D)))))), ref _ic3106[900]);
SetC(st_664, "lc", ((V)(0D)), ref _ic3106[901]);
if (!(Truthy(fly_3095))) {
SetC(st_664, "sc", GetC(st_664, "s", ref _ic3106[902]), ref _ic3106[903]);
} else {
SetC(st_664, "sc", Call(lerp_19, V.Undef, GetC(st_664, "sc", ref _ic3106[904]), ((V)((LEN_46 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3093)) * 3D)))))), ref _ic3106[905]);
}
A_3097 = (Truthy(fly_3095) ? C0_653 : RIDE0_655);
B_3098 = (Truthy(fly_3095) ? C1_654 : RIDE1_656);
ct_3099 = new Tup(Call(lerp_19, V.Undef, GetI(A_3097, 0), GetI(B_3098, 0), fk_3096), Call(lerp_19, V.Undef, GetI(A_3097, 1), GetI(B_3098, 1), fk_3096));
SetC(st_664, "cx", Call(lerp_19, V.Undef, GetC(st_664, "cx", ref _ic3106[906]), ct_3099.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3093)) * 2.5)))))), ref _ic3106[907]);
SetC(st_664, "cy", Call(lerp_19, V.Undef, GetC(st_664, "cy", ref _ic3106[908]), ct_3099.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3093)) * 2.5)))))), ref _ic3106[909]);
sx_3100 = 0D;
sy_3101 = 0D;
if (GtN(GetC(st_664, "shake", ref _ic3106[910]), 0.2)) {
sx_3100 = (((ToNum(InvokeC(GV("Math", ref _ic3106[911]), "random", ref _mc3107[421])) - 0.5) * 2D) * ToNum(GetC(st_664, "shake", ref _ic3106[912])));
sy_3101 = (((ToNum(InvokeC(GV("Math", ref _ic3106[913]), "random", ref _mc3107[422])) - 0.5) * 2D) * ToNum(GetC(st_664, "shake", ref _ic3106[914])));
OpSetC(st_664, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3093)) * 7D)))), ref _ic3106[915]);
}
if (((SEqS(GetC(st_664, "phase", ref _ic3106[916]), "ride") || SEqS(GetC(st_664, "phase", ref _ic3106[917]), "ramp")) && GtN(GetC(st_664, "v", ref _ic3106[918]), 62D))) {
double a_3108 = 0;
a_3108 = (((ToNum(GetC(st_664, "v", ref _ic3106[919])) - 62D) / 45D) * 1.4);
sx_3100 = (sx_3100 + ((ToNum(InvokeC(GV("Math", ref _ic3106[920]), "random", ref _mc3107[423])) - 0.5) * a_3108));
sy_3101 = (sy_3101 + ((ToNum(InvokeC(GV("Math", ref _ic3106[921]), "random", ref _mc3107[424])) - 0.5) * a_3108));
}
SetC(st_664, "hc", Call(lerp_19, V.Undef, (GetC(st_664, "hc", ref _ic3106[922]) is var _t3109 && Truthy(_t3109) ? _t3109 : ((V)(0D))), ((V)((SEqS(GetC(st_664, "phase", ref _ic3106[924]), "ride") ? (0.7 * ToNum(GetC(st_664, "ha", ref _ic3106[923]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3093)) * 12D)))))), ref _ic3106[925]);
cam_3102 = CallT(Wp_29, V.Undef, GetC(st_664, "sc", ref _ic3106[926]), GetC(st_664, "lc", ref _ic3106[927]), Add(((V)((ToNum(Call(HS_61, V.Undef, GetC(st_664, "sc", ref _ic3106[928]))) - (0.15 * SH_49)))), GetC(st_664, "hc", ref _ic3106[929])));
SetC(st_664, "tx", ((V)((ToNum(Add(GetC(st_664, "cx", ref _ic3106[930]), ((V)(sx_3100)))) - (ToNum(GetC(st_664, "z", ref _ic3106[931])) * ToNum(cam_3102.Get(0)))))), ref _ic3106[932]);
SetC(st_664, "ty", ((V)((ToNum(Add(GetC(st_664, "cy", ref _ic3106[933]), ((V)(sy_3101)))) - (ToNum(GetC(st_664, "z", ref _ic3106[934])) * ToNum(cam_3102.Get(1)))))), ref _ic3106[935]);
zz_3103 = InvokeC(GetC(st_664, "z", ref _ic3106[936]), "toFixed", ref _mc3107[425], ((V)(5D)));
tr_3104 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3103).S(" 0 0 ").V(zz_3103).S(" ").V(Call(r2_20, V.Undef, GetC(st_664, "tx", ref _ic3106[937]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_664, "ty", ref _ic3106[938]))).S(")").End()));
InvokeC(wB_594, "setAttribute", ref _mc3107[426], ((V)("transform")), tr_3104);
InvokeC(wF_603, "setAttribute", ref _mc3107[427], ((V)("transform")), tr_3104);
InvokeC(wL_589, "setAttribute", ref _mc3107[428], ((V)("transform")), tr_3104);
gv_3105 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_61, V.Undef, GetC(st_664, "sc", ref _ic3106[939]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3105, GetC(st_664, "gv", ref _ic3106[940]))) {
SetC(st_664, "gv", gv_3105, ref _ic3106[941]);
SetC(GetC(skyR_593, "style", ref _ic3106[942]), "display", ((V)((GeN(gv_3105, 1D) ? "none" : ""))), ref _ic3106[943]);
InvokeC(skyR_593, "setAttribute", ref _mc3107[429], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3105))))));
SetC(GetC(wL_589, "style", ref _ic3106[944]), "display", ((V)((LeN(gv_3105, 0D) ? "none" : ""))), ref _ic3106[945]);
SetC(GetC(gLawnNear_608, "style", ref _ic3106[946]), "display", ((V)((LeN(gv_3105, 0D) ? "none" : ""))), ref _ic3106[947]);
InvokeC(gLawnNear_608, "setAttribute", ref _mc3107[430], ((V)("opacity")), gv_3105);
}
Call(ensure_636, V.Undef, GetC(st_664, "sc", ref _ic3106[948]), GetC(st_664, "z", ref _ic3106[949]));
Call(feed_644, V.Undef, GetC(st_664, "sc", ref _ic3106[950]), GetC(st_664, "z", ref _ic3106[951]));
return default;
}, 2, "camera", false);
place_683 = Fn((V _self3110, int _argc3111, V t_3117, V dt_3118, V _a3115, V _a3116, V[] _rest3112) => {
MC[] _mc3126 = _mc;
IC[] _ic3125 = _ic;
V gh_3119 = default;
V gp_3120 = default;
double air_3121 = 0;
V ride_3122 = default;
double bob_3123 = 0;
Tup p_3124 = default;
if (_self3110.IsNullish) _self3110 = GlobalV;
gh_3119 = (SEqS(GetC(st_664, "phase", ref _ic3125[955]), "fly") ? (LtN(GetC(st_664, "s", ref _ic3125[953]), LEN_46) ? Call(HS_61, V.Undef, GetC(st_664, "s", ref _ic3125[952])) : ((V)(0D))) : Call(HS_61, V.Undef, GetC(st_664, "s", ref _ic3125[954])));
gp_3120 = Call(Wp_29, V.Undef, GetC(st_664, "s", ref _ic3125[956]), GetC(st_664, "l", ref _ic3125[957]), gh_3119);
air_3121 = (ToNum(GetC(st_664, "h", ref _ic3125[958])) - ToNum(gh_3119));
InvokeC(meSh_613, "setAttribute", ref _mc3126[431], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3120)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3125[959])).S(")").End())));
InvokeC(meSh_613, "setAttribute", ref _mc3126[432], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3121 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_613, "setAttribute", ref _mc3126[433], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic3125[960]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3121 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_615 = Add(CallT(Wp_29, V.Undef, GetC(st_664, "s", ref _ic3125[961]), GetC(st_664, "l", ref _ic3125[962]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3127 in new JsIter(stands_614)) {
V o_3128 = default;
o_3128 = _k3127;
V fr_3129 = default;
fr_3129 = (Gt(GetC(o_3128, "d", ref _ic3125[963]), riderD_615) ? V.True : V.False);
if (!SEq(fr_3129, GetC(o_3128, "fr", ref _ic3125[964]))) {
Call(sortIn_616, V.Undef, o_3128, fr_3129);
}
}
}
ride_3122 = ((SEqS(GetC(st_664, "phase", ref _ic3125[965]), "ride") || SEqS(GetC(st_664, "phase", ref _ic3125[966]), "ramp")) ? V.True : V.False);
bob_3123 = (Truthy((ride_3122 is var _t3130 && !Truthy(_t3130) ? _t3130 : (LeN(GetC(st_664, "ha", ref _ic3125[968]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3117) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_664, "v", ref _ic3125[967])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3124 = CallT(scr_665, V.Undef, GetC(st_664, "s", ref _ic3125[969]), GetC(st_664, "l", ref _ic3125[970]), GetC(st_664, "h", ref _ic3125[971]));
InvokeC(me_652, "set", ref _mc3126[434], p_3124.Get(0), Add(p_3124.Get(1), ((V)(((5D + bob_3123) * ToNum(GetC(st_664, "z", ref _ic3125[972])))))), ((V)((K_53 * ToNum(GetC(st_664, "z", ref _ic3125[973]))))));
InvokeC(me_652, "rot", ref _mc3126[435], (SEqS(GetC(st_664, "phase", ref _ic3125[981]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_664, "vh", ref _ic3125[974]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_664, "phase", ref _ic3125[980]), "ramp") ? (((-(ToNum(Call(HS_61, V.Undef, GetC(st_664, "s", ref _ic3125[975]))) - SH_49)) / RH_48) * 16D) : (((SEqS(GetC(st_664, "phase", ref _ic3125[977]), "ride") && GtN(GetC(st_664, "s", ref _ic3125[978]), SD0_55)) && LtN(GetC(st_664, "s", ref _ic3125[979]), DS1_60)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_664, "s", ref _ic3125[976])) - SD0_55)) / (DS1_60 - SD0_55)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_664, "phase", ref _ic3125[982]), "fly") && GeN(GetC(st_664, "lipV", ref _ic3125[983]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3122 is var _t3131 && !Truthy(_t3131) ? _t3131 : (LeN(GetC(st_664, "ha", ref _ic3125[984]), 1D) ? V.True : V.False)) is var _t3132 && !Truthy(_t3132) ? _t3132 : (GtN(GetC(st_664, "v", ref _ic3125[985]), 42D) ? V.True : V.False)))) {
OpSetC(st_664, "trail", 1, dt_3118, ref _ic3125[986]);
if (LeN(GetC(st_664, "trail", ref _ic3125[987]), 0D)) {
Tup q_3133 = default;
SetC(st_664, "trail", ((V)(0.07)), ref _ic3125[988]);
q_3133 = CallT(scr_665, V.Undef, ((V)((ToNum(GetC(st_664, "s", ref _ic3125[989])) - 14D))), GetC(st_664, "l", ref _ic3125[990]), GetC(st_664, "h", ref _ic3125[991]));
Invoke(ctx_582, "burst", q_3133.Get(0), ((V)((ToNum(q_3133.Get(1)) - 4D))), ((V)("drop")), ((V)((2D + (GtN(GetC(st_664, "v", ref _ic3125[992]), 80D) ? 1D : 0D)))), Lit(ref _sh[164], _ln[164], ((V)((60D + (ToNum(GetC(st_664, "v", ref _ic3125[993])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
if (Truthy((ride_3122 is var _t3134 && !Truthy(_t3134) ? _t3134 : (GtN(GetC(st_664, "boostT", ref _ic3125[994]), 0D) ? V.True : V.False)))) {
OpSetC(st_664, "sparkT", 1, dt_3118, ref _ic3125[995]);
if (LeN(GetC(st_664, "sparkT", ref _ic3125[996]), 0D)) {
Tup q_3135 = default;
SetC(st_664, "sparkT", ((V)(0.05)), ref _ic3125[997]);
q_3135 = CallT(scr_665, V.Undef, ((V)((ToNum(GetC(st_664, "s", ref _ic3125[998])) - 10D))), GetC(st_664, "l", ref _ic3125[999]), Add(GetC(st_664, "h", ref _ic3125[1000]), ((V)(20D))));
Invoke(ctx_582, "burst", q_3135.Get(0), q_3135.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[165], _ln[165], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__684 = Fn((V _self3136, int _argc3137, V dt_3143, V t_3144, V _a3141, V _a3142, V[] _rest3138) => {
MC[] _mc3152 = _mc;
IC[] _ic3151 = _ic;
V v_3145 = default;
V go_3146 = default;
V sk_3147 = default;
double spd_3148 = 0;
double n_3149 = 0;
Tup me0_3150 = default;
if (_self3136.IsNullish) _self3136 = GlobalV;
v_3145 = GetC(st_664, "v", ref _ic3151[1001]);
SetC(GetC(hud_612, "style", ref _ic3151[1003]), "opacity", ((V)((SEqS(GetC(st_664, "phase", ref _ic3151[1002]), "ready") ? 0D : 1D))), ref _ic3151[1004]);
if ((SEqS(GetC(st_664, "phase", ref _ic3151[1005]), "ride") || SEqS(GetC(st_664, "phase", ref _ic3151[1006]), "ramp"))) {
InvokeC(ctx_582, "timer", ref _mc3152[436], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_46 - ToNum(GetC(st_664, "s", ref _ic3151[1007]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_664, "phase", ref _ic3151[1008]), "ready") || SEqS(GetC(st_664, "phase", ref _ic3151[1009]), "pool"))) {
InvokeC(ctx_582, "timer", ref _mc3152[437], ((V)("")));
}
}
if (SEqS(GetC(st_664, "phase", ref _ic3151[1010]), "pool")) {
return default;
}
go_3146 = (((SEqS(GetC(st_664, "phase", ref _ic3151[1011]), "ride") || SEqS(GetC(st_664, "phase", ref _ic3151[1012]), "ramp")) || SEqS(GetC(st_664, "phase", ref _ic3151[1013]), "fly")) ? V.True : V.False);
sk_3147 = (Truthy(go_3146) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3145) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3148 = (((ToNum(v_3145) * KV_40) * ToNum(GetC(st_664, "z", ref _ic3151[1014]))) * 1.7);
n_3149 = Round((6D + (12D * ToNum(sk_3147))));
me0_3150 = CallT(scr_665, V.Undef, GetC(st_664, "s", ref _ic3151[1015]), GetC(st_664, "l", ref _ic3151[1016]), Add(GetC(st_664, "h", ref _ic3151[1017]), ((V)(30D))));
InvokeC(lines_646, "forEach", ref _mc3152[445], Fn((V _arrowThis3161, int _argc3153, V q_3159, V i_3160, V _a3157, V _a3158, V[] _rest3154) => {
MC[] _mc3165 = _mc;
IC[] _ic3164 = _ic;
V on_3162 = default;
double len_3163 = 0;
on_3162 = ((LtN(i_3160, n_3149) && GtN(sk_3147, 0D)) ? V.True : V.False);
OpSetC(q_3159, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3148) * ToNum(dt_3143)) * ToNum(GetC(q_3159, "n", ref _ic3164[1018]))))), ref _ic3164[1019]);
OpSetC(q_3159, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3148) * ToNum(dt_3143)) * ToNum(GetC(q_3159, "n", ref _ic3164[1020]))))), ref _ic3164[1021]);
if ((((LtN(GetC(q_3159, "x", ref _ic3164[1022]), (-120D)) || LtN(GetC(q_3159, "y", ref _ic3164[1023]), (-120D))) || Gt(GetC(q_3159, "x", ref _ic3164[1024]), Add(W_585, ((V)(200D))))) || Gt(GetC(q_3159, "y", ref _ic3164[1025]), Add(H_586, ((V)(200D)))))) {
if (Truthy(GetC(q_3159, "near", ref _ic3164[1026]))) {
SetC(q_3159, "x", Add(Add(me0_3150.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3164[1027]), "random", ref _mc3165[438])) * 160D)))), ref _ic3164[1028]);
SetC(q_3159, "y", ((V)(((ToNum(me0_3150.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3164[1029]), "random", ref _mc3165[439])) * 80D)))), ref _ic3164[1030]);
} else {
SetC(q_3159, "x", ((V)((ToNum(W_585) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3164[1031]), "random", ref _mc3165[440])) * 0.9))))), ref _ic3164[1032]);
SetC(q_3159, "y", ((V)((ToNum(H_586) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3164[1033]), "random", ref _mc3165[441])) * 1.05))))), ref _ic3164[1034]);
if (((Lt(GetC(q_3159, "x", ref _ic3164[1035]), W_585) && Lt(GetC(q_3159, "y", ref _ic3164[1036]), H_586)) && LtN(InvokeC(GV("Math", ref _ic3164[1037]), "random", ref _mc3165[442]), 0.6))) {
SetC(q_3159, "x", Add(W_585, ((V)(20D))), ref _ic3164[1038]);
}
}
}
len_3163 = ((24D + (120D * ToNum(sk_3147))) * ToNum(GetC(q_3159, "n", ref _ic3164[1039])));
InvokeC(GetC(q_3159, "e", ref _ic3164[1042]), "setAttribute", ref _mc3165[443], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3159, "x", ref _ic3164[1040]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3159, "y", ref _ic3164[1041]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3163))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3163))))).End())));
InvokeC(GetC(q_3159, "e", ref _ic3164[1044]), "setAttribute", ref _mc3165[444], ((V)("opacity")), (Truthy(on_3162) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3159, "near", ref _ic3164[1043])) ? 0.85 : 0.6) * ToNum(sk_3147))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3166 = default;
V NOTUBE_3167 = default;
mk0_3166 = GetC(ctx_582, "creature", ref _ic3168[1045]);
NOTUBE_3167 = Fn((V _arrowThis3176, int _argc3169, V I_3175, V _a3172, V _a3173, V _a3174, V[] _rest3170) => {
IC[] _ic3183 = _ic;
V D_3177 = default;
V SMf_3178 = default;
double RT_3179 = 0;
V kx_3180 = default;
double pawY_3181 = 0;
V last_3182 = default;
D_3177 = (I_3175 is var _t3184 && !Truthy(_t3184) ? _t3184 : GetC(I_3175, "D", ref _ic3183[1046]));
if (Truthy((((!(Truthy(D_3177)) || !(Truthy(GetC(D_3177, "arms", ref _ic3183[1047])))) ? V.True : V.False) is var _t3185 && Truthy(_t3185) ? _t3185 : GetC(D_3177, "wing", ref _ic3183[1048])))) {
return V.Null;
}
SMf_3178 = Fn((V _arrowThis3193, int _argc3186, V x_3192, V _a3189, V _a3190, V _a3191, V[] _rest3187) => {
x_3192 = ((V)(Max(0D, Min(1D, ToNum(x_3192)))));
return ((V)(((ToNum(x_3192) * ToNum(x_3192)) * (3D - (2D * ToNum(x_3192))))));
return default;
}, 1, "", true);
RT_3179 = 7.2;
kx_3180 = (Truthy(GetC(I_3175, "mapHand", ref _ic3183[1052])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3177, "arms", ref _ic3183[1049]), 0), "e", ref _ic3183[1050]), 0)))) / 18D)))) : (GetC(I_3175, "hkx", ref _ic3183[1051]) is var _t3194 && Truthy(_t3194) ? _t3194 : ((V)(1D))));
pawY_3181 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3177, "arms", ref _ic3183[1053]), 0), "e", ref _ic3183[1054]), 1), GetI(GetC(GetI(GetC(D_3177, "arms", ref _ic3183[1055]), 1), "e", ref _ic3183[1056]), 1))) / 2D);
last_3182 = NewObj(0).V;
return Fn((V _arrowThis3202, int _argc3195, V p_3201, V _a3198, V _a3199, V _a3200, V[] _rest3196) => {
MC[] _mc3215 = _mc;
IC[] _ic3204 = _ic;
V LP_3203 = default;
if (Truthy((GetC(I_3175, "E", ref _ic3204[1057]) is var _t3205 && !Truthy(_t3205) ? _t3205 : GetC(GetC(I_3175, "E", ref _ic3204[1058]), "armT", ref _ic3204[1059])))) {
InvokeC(GetC(GetC(I_3175, "E", ref _ic3204[1064]), "armT", ref _ic3204[1065]), "forEach", ref _mc3215[446], Fn((V _arrowThis3213, int _argc3206, V e_3212, V _a3209, V _a3210, V _a3211, V[] _rest3207) => {
IC[] _ic3214 = _ic;
if (!SEqS(GetC(GetC(e_3212, "style", ref _ic3214[1060]), "display", ref _ic3214[1061]), "none")) {
SetC(GetC(e_3212, "style", ref _ic3214[1062]), "display", ((V)("none")), ref _ic3214[1063]);
}
return default;
}, 1, "", true));
}
p_3201 = Object_assign(NewObj(0).V, (p_3201 is var _t3216 && Truthy(_t3216) ? _t3216 : NewObj(0).V));
LP_3203 = (GetC(I_3175, "lastP", ref _ic3204[1066]) is var _t3217 && Truthy(_t3217) ? _t3217 : NewObj(0).V);
InvokeC(GetC(D_3177, "arms", ref _ic3204[1079]), "forEach", ref _mc3215[448], Fn((V _arrowThis3225, int _argc3218, V a_3224, V _a3221, V _a3222, V _a3223, V[] _rest3219) => {
MC[] _mc3256 = _mc;
IC[] _ic3246 = _ic;
V Lf_3226 = default;
V kA_3227 = default;
V kX_3228 = default;
V kY_3229 = default;
double av_3230 = 0;
double wr_3231 = 0;
double ang_3232 = 0;
double cs_3233 = 0;
double sn_3234 = 0;
V px_3235 = default;
V py_3236 = default;
double vx_3237 = 0;
double vy_3238 = 0;
double cx_3239 = 0;
V cy_3240 = default;
double sx_3241 = 0;
V sy_3242 = default;
double dx_3243 = 0;
double dy_3244 = 0;
double L_3245 = 0;
Lf_3226 = (LtN(GetC(a_3224, "side", ref _ic3246[1067]), 0D) ? V.True : V.False);
kA_3227 = ((V)((Truthy(Lf_3226) ? "armL" : "armR")));
kX_3228 = ((V)((Truthy(Lf_3226) ? "hLx" : "hRx")));
kY_3229 = ((V)((Truthy(Lf_3226) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3201, kX_3228) is var _t3247 && Truthy(_t3247) ? _t3247 : GetK(p_3201, kY_3229)))) {
return default;
}
av_3230 = (ToNum(Add((GetK(p_3201, kA_3227) is var _t3248 && Truthy(_t3248) ? _t3248 : ((V)(0D))), (GetK(LP_3203, kA_3227) is var _t3249 && Truthy(_t3249) ? _t3249 : ((V)(0D))))) - ToNum((GetK(last_3182, kA_3227) is var _t3250 && Truthy(_t3250) ? _t3250 : ((V)(0D)))));
wr_3231 = H3251((System.Math.Abs(av_3230) / 45D));
ang_3232 = ((((Truthy(Lf_3226) ? av_3230 : (-av_3230)) + (((Truthy(Lf_3226) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3224, "e", ref _ic3246[1068]), 4))) * wr_3231)) * System.Math.PI) / 180D);
cs_3233 = FdLibm.Cos(ang_3232);
sn_3234 = FdLibm.Sin(ang_3232);
px_3235 = GetI(GetC(a_3224, "pivot", ref _ic3246[1069]), 0);
py_3236 = GetI(GetC(a_3224, "pivot", ref _ic3246[1070]), 1);
vx_3237 = (ToNum(GetI(GetC(a_3224, "e", ref _ic3246[1071]), 0)) - ToNum(px_3235));
vy_3238 = (ToNum(GetI(GetC(a_3224, "e", ref _ic3246[1072]), 1)) - ToNum(py_3236));
cx_3239 = (((ToNum(Add(px_3235, ((V)((vx_3237 * cs_3233))))) - (vy_3238 * sn_3234)) + (ToNum((GetC(I_3175, "ed", ref _ic3246[1073]) is var _t3252 && Truthy(_t3252) ? _t3252 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3175, "mapHand", ref _ic3246[1075])) ? ((ToNum(GetC(a_3224, "side", ref _ic3246[1074])) * 7D) * wr_3231) : 0D));
cy_3240 = Add(Add(py_3236, ((V)((vx_3237 * sn_3234)))), ((V)((vy_3238 * cs_3233))));
sx_3241 = (ToNum(px_3235) - (ToNum(GetC(a_3224, "side", ref _ic3246[1076])) * 1.2));
sy_3242 = Add(py_3236, ((V)(1.5)));
dx_3243 = (cx_3239 - sx_3241);
dy_3244 = (ToNum(cy_3240) - ToNum(sy_3242));
L_3245 = Hypot(dx_3243, dy_3244);
if ((L_3245 > RT_3179)) {
double f_3253 = 0;
double ox_3254 = 0;
double oy_3255 = 0;
f_3253 = (RT_3179 / L_3245);
ox_3254 = ((sx_3241 + (dx_3243 * f_3253)) - cx_3239);
oy_3255 = (ToNum(Add(sy_3242, ((V)((dy_3244 * f_3253))))) - ToNum(cy_3240));
SetK(p_3201, kX_3228, ((V)((ox_3254 / ToNum(kx_3180)))));
SetK(p_3201, kY_3229, ((V)((Truthy((GetC(I_3175, "mapHand", ref _ic3246[1077]) is var _t3257 && !Truthy(_t3257) ? _t3257 : GetC(I_3175, "toM", ref _ic3246[1078]))) ? (ToNum(GetI(InvokeC(I_3175, "toM", ref _mc3256[447], ((V)(0D)), ((V)((pawY_3181 + oy_3255)))), 1)) - 76D) : oy_3255))));
}
return default;
}, 1, "", true));
last_3182 = Lit(ref _sh[166], _ln[166], (GetC(p_3201, "armL", ref _ic3204[1080]) is var _t3258 && Truthy(_t3258) ? _t3258 : ((V)(0D))), (GetC(p_3201, "armR", ref _ic3204[1081]) is var _t3259 && Truthy(_t3259) ? _t3259 : ((V)(0D))));
return p_3201;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_582, "creature", Fn((V _arrowThis3268, int _argc3260, V k_3266, V o_3267, V _a3264, V _a3265, V[] _rest3261) => {
MC[] _mc3270 = _mc;
IC[] _ic3271 = _ic;
V c_3269 = default;
c_3269 = InvokeC(mk0_3166, "call", ref _mc3270[449], ctx_582, k_3266, o_3267);
if (Truthy(((GetC(c_3269, "I", ref _ic3271[1082]) is var _t3272 && !Truthy(_t3272) ? _t3272 : GetC(GetC(c_3269, "I", ref _ic3271[1083]), "D", ref _ic3271[1084])) is var _t3273 && !Truthy(_t3273) ? _t3273 : GetC(GetC(GetC(c_3269, "I", ref _ic3271[1085]), "D", ref _ic3271[1086]), "wing", ref _ic3271[1087])))) {
V p0_3274 = default;
double ph_3275 = 0;
p0_3274 = InvokeC(GetC(c_3269, "pose", ref _ic3271[1088]), "bind", ref _mc3270[450], c_3269);
ph_3275 = (ToNum(InvokeC(GV("Math", ref _ic3271[1089]), "random", ref _mc3270[451])) * 6D);
SetC(c_3269, "pose", Fn((V _arrowThis3283, int _argc3276, V p_3282, V _a3279, V _a3280, V _a3281, V[] _rest3277) => {
MC[] _mc3287 = _mc;
IC[] _ic3284 = _ic;
if (Truthy((p_3282 is var _t3285 && !Truthy(_t3285) ? _t3285 : ((GtN(GetC(p_3282, "armL", ref _ic3284[1090]), 115D) || GtN(GetC(p_3282, "armR", ref _ic3284[1091]), 115D)) ? V.True : V.False)))) {
double f_3286 = 0;
f_3286 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3284[1092]), "now", ref _mc3287[452])) / 1000D) * 26D) + ph_3275))));
p_3282 = Object_assign(NewObj(0).V, p_3282);
if (GtN(GetC(p_3282, "armL", ref _ic3284[1093]), 115D)) {
SetC(p_3282, "armL", ((V)(f_3286)), ref _ic3284[1094]);
}
if (GtN(GetC(p_3282, "armR", ref _ic3284[1095]), 115D)) {
SetC(p_3282, "armR", ((V)(f_3286)), ref _ic3284[1096]);
}
}
return Call(p0_3274, V.Undef, p_3282);
return default;
}, 1, "", true), ref _ic3271[1097]);
} else {
V NT_3288 = default;
NT_3288 = (Truthy(GetC(c_3269, "I", ref _ic3271[1099])) ? Call(NOTUBE_3167, V.Undef, GetC(c_3269, "I", ref _ic3271[1098])) : V.Null);
if (Truthy(NT_3288)) {
V p0_3289 = default;
p0_3289 = InvokeC(GetC(c_3269, "pose", ref _ic3271[1100]), "bind", ref _mc3270[453], c_3269);
SetC(c_3269, "pose", Fn((V _arrowThis3297, int _argc3290, V p_3296, V _a3293, V _a3294, V _a3295, V[] _rest3291) => {
return Call(p0_3289, V.Undef, Call(NT_3288, V.Undef, p_3296));
}, 1, "", true), ref _ic3271[1101]);
if (Truthy((GetC(GetC(c_3269, "I", ref _ic3271[1102]), "E", ref _ic3271[1103]) is var _t3298 && !Truthy(_t3298) ? _t3298 : GetC(GetC(GetC(c_3269, "I", ref _ic3271[1104]), "E", ref _ic3271[1105]), "armT", ref _ic3271[1106])))) {
InvokeC(GetC(GetC(GetC(c_3269, "I", ref _ic3271[1109]), "E", ref _ic3271[1110]), "armT", ref _ic3271[1111]), "forEach", ref _mc3270[454], Fn((V _arrowThis3306, int _argc3299, V e_3305, V _a3302, V _a3303, V _a3304, V[] _rest3300) => {
IC[] _ic3307 = _ic;
return SetC(GetC(e_3305, "style", ref _ic3307[1107]), "display", ((V)("none")), ref _ic3307[1108]);
}, 1, "", true));
}
}
}
return c_3269;
return default;
}, 2, "", true), ref _ic3168[1112]);
}
{ V _t3308 = ctx_582;
if (_t3308.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3308));
{ V _t3309 = Get(_t3308, "bg");
bg_583 = _t3309; }
{ V _t3310 = Get(_t3308, "fg");
fg_584 = _t3310; }
{ V _t3311 = Get(_t3308, "W");
W_585 = _t3311; }
{ V _t3312 = Get(_t3308, "H");
H_586 = _t3312; } }
Call(css_83, V.Undef);
look_587 = (GetC(GetC(ctx_582, "G", ref _ic3168[1113]), "_opt", ref _ic3168[1114]) is var _t3313 && Truthy(_t3313) ? _t3313 : ((V)("orange")));
slideBg_588 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[167], _ln[167], ((V)((-20D))), ((V)((-20D))), Add(W_585, ((V)(40D))), Add(H_586, ((V)(40D))), ((V)("#84c35b"))), bg_583);
wL_589 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_583);
gMow_590 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
gLawn_591 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
gLawnFar_592 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_583), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3168[1115]);
{
JsStrBuf m_3314 = null;
m_3314 = JsStrBuf.Local("");
{
double s_3315 = 0;
s_3315 = (-3000D);
while (true) {
if (!((s_3315 < (LEN_46 + 3000D)))) break;
m_3314.V(Call(quad_33, V.Undef, ((V)(s_3315)), ((V)((s_3315 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3315 = (s_3315 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[168], _ln[168], ((V)(m_3314.Str)), ((V)("#8ec866"))), gMow_590);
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
gFront_605 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gNear_606 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gEndF_607 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gLawnNear_608 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gCloudF_609 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
scF_610 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[171], _ln[171], ((V)("display:none"))), fg_584);
speedL_611 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_584);
hud_612 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_584);
meSh_613 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[172], _ln[172], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3168[1116])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3168[1117])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_600);
stands_614 = Arr();
riderD_615 = ((V)(0D));
chunks_619 = New(GV("Map", ref _ic3168[1118]));
Lp_620 = Fn((V _arrowThis3323, int _argc3317, V px_831, V _a3320, V _a3321, V _a3322, V[] _rest3318) => {
return ((V)((ToNum(px_831) / 52D)));
}, 1, "", true);
post_621 = Fn((V _arrowThis3336, int _argc3324, V L_3330, V s_3331, V l_3332, V h0_3333, V[] _rest3325) => {
IC[] _ic3337 = _ic;
V h1_3334 = default;
V w_3335 = default;
h1_3334 = (_argc3324 > 4 ? _rest3325[0] : V.Undef);
w_3335 = (_argc3324 > 5 ? _rest3325[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3331, l_3332, h0_3333))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3331, l_3332, h1_3334))).S("\" stroke=\"").V(GetC(L_3330, "postD", ref _ic3337[1119])).S("\" stroke-width=\"").V(Add((w_3335 is var _t3338 && Truthy(_t3338) ? _t3338 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3331, l_3332, h0_3333))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3331, l_3332, h1_3334))).S("\" stroke=\"").V(GetC(L_3330, "post", ref _ic3337[1120])).S("\" stroke-width=\"").V((w_3335 is var _t3339 && Truthy(_t3339) ? _t3339 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_622 = Fn((V _arrowThis3348, int _argc3340, V a_3346, V b_3347, V _a3344, V _a3345, V[] _rest3341) => {
MC[] _mc3352 = _mc;
V o_3349 = default;
V s_3350 = default;
o_3349 = Arr();
s_3350 = a_3346;
while (Lt(s_3350, b_3347)) {
double e_3351 = 0;
e_3351 = Min(ToNum(b_3347), ToNum(((LtN(s_3350, (DS1_60 + 20D)) || GtN(s_3350, (RS_47 - 20D))) ? Add(s_3350, ((V)(24D))) : b_3347)));
PushC(o_3349, ref _mc3352[455], Arr(s_3350, ((V)(e_3351))));
s_3350 = ((V)(e_3351));
}
return o_3349;
return default;
}, 2, "", true);
qh_623 = Fn((V _arrowThis3364, int _argc3353, V a_3359, V b_3360, V l0_3361, V l1_3362, V[] _rest3354) => {
MC[] _mc3377 = _mc;
V dh_3363 = default;
dh_3363 = (_argc3353 > 4 ? _rest3354[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_622, V.Undef, a_3359, b_3360), "map", ref _mc3377[456], Fn((V _arrowThis3376, int _argc3365, V _a3367, V _a3368, V _a3369, V _a3370, V[] _rest3366) => {
V x_3373 = default;
V y_3375 = default;
{ V _t3371 = ListOf(_a3367);
{ V _t3372 = GetIdx(_t3371, 0D);
x_3373 = _t3372; }
{ V _t3374 = GetIdx(_t3371, 1D);
y_3375 = _t3374; }
}
return Call(quad_33, V.Undef, x_3373, y_3375, l0_3361, l1_3362, Add(Call(HS_61, V.Undef, x_3373), dh_3363), Add(Call(HS_61, V.Undef, y_3375), dh_3363));
}, 1, "", true)), "join", ref _mc3377[457], ((V)("")));
}, 5, "", true);
strip_624 = Fn((V _arrowThis3389, int _argc3378, V a_3384, V b_3385, V l_3386, V h0_3387, V[] _rest3379) => {
MC[] _mc3402 = _mc;
V h1_3388 = default;
h1_3388 = (_argc3378 > 4 ? _rest3379[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_622, V.Undef, a_3384, b_3385), "map", ref _mc3402[458], Fn((V _arrowThis3401, int _argc3390, V _a3392, V _a3393, V _a3394, V _a3395, V[] _rest3391) => {
V x_3398 = default;
V y_3400 = default;
{ V _t3396 = ListOf(_a3392);
{ V _t3397 = GetIdx(_t3396, 0D);
x_3398 = _t3397; }
{ V _t3399 = GetIdx(_t3396, 1D);
y_3400 = _t3399; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3398, l_3386, Add(Call(HS_61, V.Undef, x_3398), h0_3387)), Call(Wp_29, V.Undef, y_3400, l_3386, Add(Call(HS_61, V.Undef, y_3400), h0_3387)), Call(Wp_29, V.Undef, y_3400, l_3386, Add(Call(HS_61, V.Undef, y_3400), h1_3388)), Call(Wp_29, V.Undef, x_3398, l_3386, Add(Call(HS_61, V.Undef, x_3398), h1_3388))));
}, 1, "", true)), "join", ref _mc3402[459], ((V)("")));
}, 5, "", true);
SHL_626 = new Tup(((V)((-3.05))), ((V)((-1.05))));
edge2_627 = Fn((V _arrowThis3413, int _argc3403, V a_3409, V b_3410, V l_3411, V dh_3412, V[] _rest3404) => {
MC[] _mc3426 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3409, l_3411, Add(Call(HS_61, V.Undef, a_3409), dh_3412)))).V(InvokeC(InvokeC(Call(spans_622, V.Undef, a_3409, b_3410), "map", ref _mc3426[460], Fn((V _arrowThis3425, int _argc3414, V _a3416, V _a3417, V _a3418, V _a3419, V[] _rest3415) => {
V x_3422 = default;
V y_3424 = default;
{ V _t3420 = ListOf(_a3416);
{ V _t3421 = GetIdx(_t3420, 0D);
x_3422 = _t3421; }
{ V _t3423 = GetIdx(_t3420, 1D);
y_3424 = _t3423; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3424, l_3411, Add(Call(HS_61, V.Undef, y_3424), dh_3412)))).End()));
}, 1, "", true)), "join", ref _mc3426[461], ((V)("")))).End()));
}, 4, "", true);
shadow_628 = Fn((V _arrowThis3435, int _argc3427, V a_3433, V b_3434, V _a3431, V _a3432, V[] _rest3428) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3433, b_3434, ((V)((ToNum(SHL_626.Get(0)) - 0.12))), Add(SHL_626.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3433, b_3434, SHL_626.Get(0), SHL_626.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_629 = Fn((V _arrowThis3444, int _argc3436, V a_3442, V b_3443, V _a3440, V _a3441, V[] _rest3437) => {
IC[] _ic3446 = _ic;
V L_3445 = default;
L_3445 = GetK(LOOK_65, look_587);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_624, V.Undef, a_3442, b_3443, ((V)(1D)), ((V)(0D)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3445, "face", ref _ic3446[1121])).S("\"/><path d=\"").V(Call(qh_623, V.Undef, a_3442, b_3443, ((V)(1D)), ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3445, "top", ref _ic3446[1122])).S("\" stroke=\"").V(GetC(L_3445, "side", ref _ic3446[1123])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3445, "ol", ref _ic3446[1126])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_627, V.Undef, a_3442, b_3443, ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3445, "ol", ref _ic3446[1124])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_627, V.Undef, a_3442, b_3443, ((V)(1D)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3445, "rim", ref _ic3446[1125])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_630 = Fn((V _arrowThis3455, int _argc3447, V a_3453, V b_3454, V _a3451, V _a3452, V[] _rest3448) => {
IC[] _ic3457 = _ic;
V L_3456 = default;
L_3456 = GetK(LOOK_65, look_587);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_624, V.Undef, a_3453, b_3454, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3456, "side", ref _ic3457[1127])).S("\"/><path d=\"").V(Call(strip_624, V.Undef, a_3453, b_3454, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3456, "under", ref _ic3457[1128]) is var _t3458 && Truthy(_t3458) ? _t3458 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3456, "under", ref _ic3457[1129])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_623, V.Undef, a_3453, b_3454, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3456, "top", ref _ic3457[1130])).S("\" stroke=\"").V(GetC(L_3456, "side", ref _ic3457[1131])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3456, "ol", ref _ic3457[1134])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_627, V.Undef, a_3453, b_3454, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_627, V.Undef, a_3453, b_3454, ((V)((-1.12))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3456, "ol", ref _ic3457[1132])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_627, V.Undef, a_3453, b_3454, ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3456, "rim", ref _ic3457[1133])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_632 = Fn((V _arrowThis3468, int _argc3459, V par_3465, V el_3466, V i_3467, V _a3464, V[] _rest3460) => {
MC[] _mc3473 = _mc;
IC[] _ic3470 = _ic;
V @ref_3469 = default;
SetC(el_3466, "_i", i_3467, ref _ic3470[1135]);
@ref_3469 = V.Null;
{
V c_3471 = default;
c_3471 = GetC(par_3465, "firstChild", ref _ic3470[1136]);
while (true) {
if (!(Truthy(c_3471))) break;
if (Gt(GetC(c_3471, "_i", ref _ic3470[1137]), i_3467)) {
@ref_3469 = c_3471;
break;
}
c_3471 = GetC(c_3471, "nextSibling", ref _ic3470[1138]);
}
}
InvokeC(par_3465, "insertBefore", ref _mc3473[462], el_3466, @ref_3469);
return el_3466;
return default;
}, 3, "", true);
cloud_633 = Fn((V _arrowThis3482, int _argc3474, V k_3480, V @base_3481, V _a3478, V _a3479, V[] _rest3475) => {
MC[] _mc3497 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3480)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3481).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3497[463], Fn((V _arrowThis3496, int _argc3483, V _a3485, V _a3486, V _a3487, V _a3488, V[] _rest3484) => {
V x_3491 = default;
V y_3493 = default;
V r_3495 = default;
{ V _t3489 = ListOf(_a3485);
{ V _t3490 = GetIdx(_t3489, 0D);
x_3491 = _t3490; }
{ V _t3492 = GetIdx(_t3489, 1D);
y_3493 = _t3492; }
{ V _t3494 = GetIdx(_t3489, 2D);
r_3495 = _t3494; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3491).S("\" cy=\"").V(y_3493).S("\" r=\"").V(r_3495).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3497[464], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_638 = Arr();
nextI_639 = 0D;
alive_640 = Arr();
NLINES_645 = 0D;
lines_646 = Arr();
{
double i_3498 = 0;
i_3498 = 0D;
while (true) {
if (!((i_3498 < NLINES_645))) break;
PushC(lines_646, ref _mc3500[468], Lit(ref _sh[174], _ln[174], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[173], _ln[173], ((V)("#ffffff")), ((V)((NumTruthy((i_3498 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_611), ((V)((ToNum(InvokeC(GV("Math", ref _ic3168[1139]), "random", ref _mc3500[465])) * ToNum(W_585)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3168[1140]), "random", ref _mc3500[466])) * ToNum(H_586)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3168[1141]), "random", ref _mc3500[467])) * 0.8)))), ((i_3498 < 6D) ? V.True : V.False)));
i_3498++;
}
}
flash_647 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[175], _ln[175], ((V)((-10D))), ((V)((-10D))), Add(W_585, ((V)(20D))), Add(H_586, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_584);
AU_648 = V.Null;
me_652 = InvokeC(ctx_582, "creature", ref _mc3500[469], GetC(ctx_582, "playerKey", ref _ic3168[1142]), Lit(ref _sh[176], _ln[176], ((V)(58D))));
InvokeC(me_652, "depth", ref _mc3500[470], ((V)(0D)));
C0_653 = Arr(((V)(165D)), ((V)(135D)));
C1_654 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_655 = Arr(((V)(203D)), ((V)(150D)));
RIDE1_656 = Arr(((V)(188D)), ((V)(147D)));
Z0_657 = 0.9;
tNow_658 = ((V)(0D));
friends_659 = V.Null;
pool_660 = V.Null;
dive_661 = V.Null;
WINGED_662 = (!(!(Truthy(((GetC(me_652, "I", ref _ic3168[1143]) is var _t3501 && !Truthy(_t3501) ? _t3501 : GetC(GetC(me_652, "I", ref _ic3168[1144]), "D", ref _ic3168[1145])) is var _t3502 && !Truthy(_t3502) ? _t3502 : GetC(GetC(GetC(me_652, "I", ref _ic3168[1146]), "D", ref _ic3168[1147]), "wing", ref _ic3168[1148]))))) ? V.True : V.False);
HUP_663 = Fn((V _arrowThis3510, int _argc3503, V q_3509, V _a3506, V _a3507, V _a3508, V[] _rest3504) => {
return (Truthy(WINGED_662) ? Lit(ref _sh[177], _ln[177], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3509) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3509) * 26D))))))) : Lit(ref _sh[178], _ln[178], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3509) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3509) * 13D) + 0.6))))))));
}, 1, "", true);
st_664 = Lit(ref _sh[179], _ln[179], ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_657)), ((V)(0D)), ((V)(ST0_56)), GetI(RIDE0_655, 0), GetI(RIDE0_655, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_665 = FnTup((V _arrowThis3520, int _argc3511, V s_3517, V l_3518, V h_3519, V _a3516, V[] _rest3512) => {
IC[] _ic3522 = _ic;
Tup p_3521 = default;
p_3521 = CallT(Wp_29, V.Undef, s_3517, l_3518, h_3519);
return new Tup(Add(GetC(st_664, "tx", ref _ic3522[1149]), ((V)((ToNum(GetC(st_664, "z", ref _ic3522[1150])) * ToNum(p_3521.Get(0)))))), Add(GetC(st_664, "ty", ref _ic3522[1151]), ((V)((ToNum(GetC(st_664, "z", ref _ic3522[1152])) * ToNum(p_3521.Get(1)))))));
return default;
}, 3, "", true);
pad_666 = V.Null;
drag_670 = V.Null;
api_671 = NewObj(15).Put("option", Fn((V _self3523, int _argc3524, V id_3530, V _a3527, V _a3528, V _a3529, V[] _rest3525) => {
MC[] _mc3532 = _mc;
if (_self3523.IsNullish) _self3523 = GlobalV;
look_587 = id_3530;
{
foreach (V _k3531 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc3532[471])).V)) {
V i_3533 = default;
i_3533 = _k3531;
Call(dropChunk_635, V.Undef, i_3533);
}
}
Call(buildStatic_637, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3534, int _argc3535, V _a3537, V _a3538, V _a3539, V _a3540, V[] _rest3536) => {
MC[] _mc3543 = _mc;
IC[] _ic3541 = _ic;
if (_self3534.IsNullish) _self3534 = GlobalV;
look_587 = (GetC(GetC(ctx_582, "G", ref _ic3541[1153]), "_opt", ref _ic3541[1154]) is var _t3542 && Truthy(_t3542) ? _t3542 : look_587);
Call(reset_669, V.Undef);
SetC(st_664, "phase", ((V)("ride")), ref _ic3541[1155]);
SetC(st_664, "t0", tNow_658, ref _ic3541[1156]);
InvokeC(ctx_582, "hint", ref _mc3543[472], ((V)("")));
Call(padOn_667, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc3543[473]);
Call(windOn_649, V.Undef);
Call(GV("setTimeout", ref _ic3541[1159]), V.Undef, Fn((V _arrowThis3560, int _argc3554, V _a3556, V _a3557, V _a3558, V _a3559, V[] _rest3555) => {
MC[] _mc3562 = _mc;
IC[] _ic3561 = _ic;
return ((SEqS(GetC(st_664, "phase", ref _ic3561[1158]), "ride") ? V.True : V.False) is var _t3563 && !Truthy(_t3563) ? _t3563 : InvokeC(ctx_582, "toast", ref _mc3562[475], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_585) / 2D))), ((V)((ToNum(H_586) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self3564, int _argc3565, V p_3571, V _a3568, V _a3569, V _a3570, V[] _rest3566) => {
IC[] _ic3572 = _ic;
if (_self3564.IsNullish) _self3564 = GlobalV;
drag_670 = Lit(ref _sh[180], _ln[180], GetC(p_3571, "x", ref _ic3572[1160]), GetC(p_3571, "y", ref _ic3572[1161]), GetC(st_664, "tgt", ref _ic3572[1162]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self3573, int _argc3574, V p_3580, V _a3577, V _a3578, V _a3579, V[] _rest3575) => {
IC[] _ic3582 = _ic;
double d_3581 = 0;
if (_self3573.IsNullish) _self3573 = GlobalV;
if (!(Truthy(drag_670))) {
return default;
}
d_3581 = ((ToNum(GetC(p_3580, "x", ref _ic3582[1163])) - ToNum(GetC(drag_670, "x", ref _ic3582[1164]))) - (ToNum(GetC(p_3580, "y", ref _ic3582[1165])) - ToNum(GetC(drag_670, "y", ref _ic3582[1166]))));
if ((System.Math.Abs(d_3581) > 26D)) {
Call(lane_668, V.Undef, ((V)(((d_3581 > 0D) ? 1D : (-1D)))));
SetC(drag_670, "x", GetC(p_3580, "x", ref _ic3582[1167]), ref _ic3582[1168]);
SetC(drag_670, "y", GetC(p_3580, "y", ref _ic3582[1169]), ref _ic3582[1170]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self3583, int _argc3584, V _a3586, V _a3587, V _a3588, V _a3589, V[] _rest3585) => {
if (_self3583.IsNullish) _self3583 = GlobalV;
drag_670 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self3590, int _argc3591, V k_3597, V dn_3598, V _a3595, V _a3596, V[] _rest3592) => {
double d_3599 = 0;
if (_self3590.IsNullish) _self3590 = GlobalV;
d_3599 = ((((SEqS(k_3597, "ArrowUp") || SEqS(k_3597, "ArrowRight")) || SEqS(k_3597, "w")) || SEqS(k_3597, "d")) ? 1D : ((((SEqS(k_3597, "ArrowDown") || SEqS(k_3597, "ArrowLeft")) || SEqS(k_3597, "s")) || SEqS(k_3597, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_3599))) {
return default;
}
if (Truthy(dn_3598)) {
Call(lane_668, V.Undef, ((V)(d_3599)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis3606, int _argc3600, V _a3602, V _a3603, V _a3604, V _a3605, V[] _rest3601) => {
MC[] _mc3608 = _mc;
IC[] _ic3607 = _ic;
return Lit(ref _sh[181], _ln[181], GetC(st_664, "phase", ref _ic3607[1171]), ((V)(Round(ToNum(GetC(st_664, "s", ref _ic3607[1172]))))), ((V)(ToNum(InvokeC(GetC(st_664, "l", ref _ic3607[1173]), "toFixed", ref _mc3608[476], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_664, "v", ref _ic3607[1174]), "toFixed", ref _mc3608[477], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_664, "h", ref _ic3607[1175]))))), ((V)(Round(ToNum(GetC(st_664, "top", ref _ic3607[1176]))))), GetC(st_664, "boosts", ref _ic3607[1177]), GetC(st_664, "bonks", ref _ic3607[1178]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_658) - ToNum(GetC(st_664, "t0", ref _ic3607[1179]))) / 1000D))), "toFixed", ref _mc3608[478], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_664, "k", ref _ic3607[1180]), "toFixed", ref _mc3608[479], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_664, "lipV", ref _ic3607[1181]))))), ((V)(ToNum(InvokeC(GetC(st_664, "z", ref _ic3607[1182]), "toFixed", ref _mc3608[480], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self3609, int _argc3610, V k_3616, V _a3613, V _a3614, V _a3615, V[] _rest3611) => {
IC[] _ic3617 = _ic;
if (_self3609.IsNullish) _self3609 = GlobalV;
SetC(st_664, "bot", k_3616, ref _ic3617[1183]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self3618, int _argc3619, V v_3625, V _a3622, V _a3623, V _a3624, V[] _rest3620) => {
IC[] _ic3626 = _ic;
if (_self3618.IsNullish) _self3618 = GlobalV;
SetC(st_664, "v", v_3625, ref _ic3626[1184]);
SetC(st_664, "top", ((V)(Max(ToNum(GetC(st_664, "top", ref _ic3626[1185])), ToNum(v_3625)))), ref _ic3626[1186]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis3633, int _argc3627, V _a3629, V _a3630, V _a3631, V _a3632, V[] _rest3628) => {
MC[] _mc3644 = _mc;
return InvokeC(items_638, "map", ref _mc3644[482], FnTup((V _arrowThis3641, int _argc3634, V q_3640, V _a3637, V _a3638, V _a3639, V[] _rest3635) => {
MC[] _mc3643 = _mc;
IC[] _ic3642 = _ic;
return new Tup(GetC(q_3640, "t", ref _ic3642[1187]), ((V)(Round(ToNum(GetC(q_3640, "s", ref _ic3642[1188]))))), ((V)(ToNum(InvokeC(GetC(q_3640, "l", ref _ic3642[1189]), "toFixed", ref _mc3643[481], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis3651, int _argc3645, V _a3647, V _a3648, V _a3649, V _a3650, V[] _rest3646) => {
return look_587;
}, 0, "_look", true)).Put("_ff", Fn((V _self3652, int _argc3653, V sec_3659, V _a3656, V _a3657, V _a3658, V[] _rest3654) => {
MC[] _mc3665 = _mc;
IC[] _ic3662 = _ic;
double n_3660 = 0;
double tr_3661 = 0;
if (_self3652.IsNullish) _self3652 = GlobalV;
n_3660 = Round((ToNum(sec_3659) * 60D));
tr_3661 = (ToNum(tNow_658) - ToNum(GetC(st_664, "off", ref _ic3662[1190])));
{
double i_3663 = 0;
i_3663 = 0D;
while (true) {
if (!((i_3663 < n_3660))) break;
OpSetC(st_664, "off", 0, ((V)((1000D / 60D))), ref _ic3662[1191]);
InvokeC(api_671, "update", ref _mc3665[483], ((V)((1D / 60D))), ((V)(tr_3661)));
i_3663++;
}
}
return InvokeC(api_671, "_state", ref _mc3665[484]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self3666, int _argc3667, V s_3673, V _a3670, V _a3671, V _a3672, V[] _rest3668) => {
MC[] _mc3674 = _mc;
if (_self3666.IsNullish) _self3666 = GlobalV;
InvokeC(me_652, "play", ref _mc3674[485], ((V)((GeN(s_3673, 2D) ? "happy" : "idle"))));
if (Truthy(friends_659)) {
InvokeC(friends_659, "forEach", ref _mc3674[487], Fn((V _arrowThis3682, int _argc3675, V f_3681, V _a3678, V _a3679, V _a3680, V[] _rest3676) => {
MC[] _mc3684 = _mc;
IC[] _ic3683 = _ic;
return InvokeC(GetC(f_3681, "c", ref _ic3683[1192]), "play", ref _mc3684[486], ((V)((GeN(s_3673, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self3685, int _argc3686, V _a3688, V _a3689, V _a3690, V _a3691, V[] _rest3687) => {
if (_self3685.IsNullish) _self3685 = GlobalV;
Call(windOff_651, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self3692, int _argc3693, V dt_3699, V t_3700, V _a3697, V _a3698, V[] _rest3694) => {
MC[] _mc3712 = _mc;
IC[] _ic3704 = _ic;
V L_3701 = default;
V E_3702 = default;
V fast_3703 = default;
if (_self3692.IsNullish) _self3692 = GlobalV;
t_3700 = Add(t_3700, GetC(st_664, "off", ref _ic3704[1193]));
tNow_658 = t_3700;
L_3701 = GetK(LOOK_65, look_587);
E_3702 = Lit(ref _sh[182], _ln[182], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_664, "phase", ref _ic3704[1194]), "ride") || SEqS(GetC(st_664, "phase", ref _ic3704[1195]), "ramp"))) {
double w_3705 = 0;
double nn_3706 = 0;
double hh_3707 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_664, "s", ref _ic3704[1196])) / LEN_46))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_664, "bot", ref _ic3704[1197]))) {
Call(botSteer_672, V.Undef, t_3700);
}
if (Truthy(GetC(st_664, "key", ref _ic3704[1198]))) {
SetC(st_664, "tgt", Call(cl_18, V.Undef, Add(GetC(st_664, "tgt", ref _ic3704[1199]), ((V)(((ToNum(GetC(st_664, "key", ref _ic3704[1200])) * 2.4) * ToNum(dt_3699))))), ((V)((-LMAX_43))), ((V)(LMAX_43))), ref _ic3704[1201]);
}
w_3705 = ((GtN(GetC(st_664, "stun", ref _ic3704[1202]), 0D) ? 9D : 17D) * ToNum(GetC(L_3701, "steer", ref _ic3704[1203])));
nn_3706 = Max(1D, System.Math.Ceiling((ToNum(dt_3699) / 0.008)));
hh_3707 = (ToNum(dt_3699) / nn_3706);
{
double i_3708 = 0;
i_3708 = 0D;
while (true) {
if (!((i_3708 < nn_3706))) break;
SetC(st_664, "lv", Add((GetC(st_664, "lv", ref _ic3704[1204]) is var _t3710 && Truthy(_t3710) ? _t3710 : ((V)(0D))), ((V)(((((w_3705 * w_3705) * (ToNum(GetC(st_664, "tgt", ref _ic3704[1205])) - ToNum(GetC(st_664, "l", ref _ic3704[1206])))) - ((2D * w_3705) * ToNum((GetC(st_664, "lv", ref _ic3704[1207]) is var _t3711 && Truthy(_t3711) ? _t3711 : ((V)(0D)))))) * hh_3707)))), ref _ic3704[1208]);
OpSetC(st_664, "l", 0, ((V)((ToNum(GetC(st_664, "lv", ref _ic3704[1209])) * hh_3707))), ref _ic3704[1210]);
i_3708++;
}
}
SetC(st_664, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_664, "lv", ref _ic3704[1211])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic3704[1212]);
if (LtN(GetC(st_664, "s", ref _ic3704[1213]), SD0_55)) {
SetC(st_664, "v", ((V)(Min(14D, ToNum(Add(GetC(st_664, "v", ref _ic3704[1214]), ((V)((30D * ToNum(dt_3699))))))))), ref _ic3704[1215]);
} else {
if ((LtN(GetC(st_664, "v", ref _ic3704[1216]), (VB_38 + 8D)) && LtN(GetC(st_664, "s", ref _ic3704[1217]), 1000D))) {
SetC(st_664, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_664, "v", ref _ic3704[1218]), ((V)((34D * ToNum(dt_3699))))))))), ref _ic3704[1219]);
} else {
if (LtN(GetC(st_664, "v", ref _ic3704[1220]), VB_38)) {
SetC(st_664, "v", ((V)(Min(VB_38, ToNum(Add(GetC(st_664, "v", ref _ic3704[1221]), ((V)((14D * ToNum(dt_3699))))))))), ref _ic3704[1222]);
} else {
SetC(st_664, "v", ((V)(Max(VB_38, (ToNum(GetC(st_664, "v", ref _ic3704[1223])) - (DEC_42 * ToNum(dt_3699)))))), ref _ic3704[1224]);
}
}
}
if (GtN(GetC(st_664, "mud", ref _ic3704[1225]), 0D)) {
SetC(st_664, "v", ((V)(Max((VB_38 * 0.8), (ToNum(GetC(st_664, "v", ref _ic3704[1226])) - (24D * ToNum(dt_3699)))))), ref _ic3704[1227]);
OpSetC(st_664, "mud", 1, dt_3699, ref _ic3704[1228]);
}
SetC(st_664, "v", ((V)(Min(VMAX_41, ToNum(GetC(st_664, "v", ref _ic3704[1229]))))), ref _ic3704[1230]);
SetC(st_664, "top", ((V)(Max(ToNum(GetC(st_664, "top", ref _ic3704[1231])), ToNum(GetC(st_664, "v", ref _ic3704[1232]))))), ref _ic3704[1233]);
OpSetC(st_664, "s", 0, ((V)(((ToNum(GetC(st_664, "v", ref _ic3704[1234])) * KV_40) * ToNum(dt_3699)))), ref _ic3704[1235]);
SetC(st_664, "stun", ((V)(Max(0D, (ToNum(GetC(st_664, "stun", ref _ic3704[1236])) - ToNum(dt_3699))))), ref _ic3704[1237]);
SetC(st_664, "boostT", ((V)(Max(0D, (ToNum(GetC(st_664, "boostT", ref _ic3704[1238])) - ToNum(dt_3699))))), ref _ic3704[1239]);
SetC(st_664, "punch", ((V)(Max(0D, (ToNum(GetC(st_664, "punch", ref _ic3704[1240])) - (ToNum(dt_3699) * 2.5))))), ref _ic3704[1241]);
if ((SEqS(GetC(st_664, "phase", ref _ic3704[1242]), "ride") && (GtN(GetC(st_664, "ha", ref _ic3704[1243]), 0D) || GtN(GetC(st_664, "vh", ref _ic3704[1244]), 0D)))) {
OpSetC(st_664, "vh", 1, ((V)((GA_51 * ToNum(dt_3699)))), ref _ic3704[1245]);
OpSetC(st_664, "ha", 0, ((V)((ToNum(GetC(st_664, "vh", ref _ic3704[1246])) * ToNum(dt_3699)))), ref _ic3704[1247]);
if (LeN(GetC(st_664, "ha", ref _ic3704[1248]), 0D)) {
SetC(st_664, "ha", ((V)(0D)), ref _ic3704[1249]);
SetC(st_664, "vh", ((V)(0D)), ref _ic3704[1250]);
OpSetC(st_664, "v", 0, ((V)(2D)), ref _ic3704[1251]);
InvokeSpread(ctx_582, "burst", new ArrBuilder().Spread(Call(scr_665, V.Undef, GetC(st_664, "s", ref _ic3704[1252]), GetC(st_664, "l", ref _ic3704[1253]), Call(HS_61, V.Undef, GetC(st_664, "s", ref _ic3704[1254])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[183], _ln[183], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc3712[488]);
}
}
if ((GeN(GetC(st_664, "s", ref _ic3704[1255]), RS_47) && SEqS(GetC(st_664, "phase", ref _ic3704[1256]), "ride"))) {
Call(padOn_667, V.Undef, ((V)(0D)));
SetC(st_664, "phase", ((V)("ramp")), ref _ic3704[1257]);
SetC(st_664, "ha", ((V)(0D)), ref _ic3704[1258]);
SetC(st_664, "vh", ((V)(0D)), ref _ic3704[1259]);
}
SetC(st_664, "h", Add(Call(HS_61, V.Undef, GetC(st_664, "s", ref _ic3704[1260])), GetC(st_664, "ha", ref _ic3704[1261])), ref _ic3704[1262]);
if ((!(Truthy(GetC(st_664, "toldPool", ref _ic3704[1263]))) && GtN(GetC(st_664, "s", ref _ic3704[1264]), (RS_47 - 2140D)))) {
SetC(st_664, "toldPool", ((V)(1D)), ref _ic3704[1265]);
InvokeC(ctx_582, "toast", ref _mc3712[489], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_585) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_673, V.Undef);
if (GeN(GetC(st_664, "s", ref _ic3704[1266]), LEN_46)) {
Call(launch_674, V.Undef);
}
}
if (SEqS(GetC(st_664, "phase", ref _ic3704[1267]), "fly")) {
Tup p_3713 = default;
OpSetC(st_664, "s", 0, ((V)((ToNum(GetC(st_664, "vs", ref _ic3704[1268])) * ToNum(dt_3699)))), ref _ic3704[1269]);
OpSetC(st_664, "vh", 1, ((V)((GF_52 * ToNum(dt_3699)))), ref _ic3704[1270]);
OpSetC(st_664, "h", 0, ((V)((ToNum(GetC(st_664, "vh", ref _ic3704[1271])) * ToNum(dt_3699)))), ref _ic3704[1272]);
p_3713 = CallT(scr_665, V.Undef, GetC(st_664, "s", ref _ic3704[1273]), GetC(st_664, "l", ref _ic3704[1274]), GetC(st_664, "h", ref _ic3704[1275]));
if (((LtN(p_3713.Get(1), (-90D)) || ((ToNum(t_3700) - ToNum(GetC(st_664, "tf", ref _ic3704[1276]))) > 1300D)) && !(Truthy(GetC(st_664, "tr", ref _ic3704[1277]))))) {
Call(transition_675, V.Undef);
}
}
fast_3703 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_664, "v", ref _ic3704[1278])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_664, "phase", ref _ic3704[1279]), "ready")) {
E_3702 = Lit(ref _sh[184], _ln[184], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_3700) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_3700) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_3700) / 180D))))));
} else {
if ((SEqS(GetC(st_664, "phase", ref _ic3704[1280]), "ride") || SEqS(GetC(st_664, "phase", ref _ic3704[1281]), "ramp"))) {
V sw_3714 = default;
sw_3714 = (GetC(st_664, "steer", ref _ic3704[1282]) is var _t3715 && Truthy(_t3715) ? _t3715 : ((V)(0D)));
E_3702 = Lit(ref _sh[185], _ln[185], ((V)(1D)), ((V)(((60D + (ToNum(sw_3714) * 25D)) + (ToNum(fast_3703) * 70D)))), ((V)(((60D - (ToNum(sw_3714) * 25D)) + (ToNum(fast_3703) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_664, "v", ref _ic3704[1283])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_3703) * 0.5)))), ((V)((ToNum(fast_3703) * 0.35))), ((V)((((-ToNum(sw_3714)) * 13D) + ((FdLibm.Sin((ToNum(t_3700) / 37D)) * ToNum(fast_3703)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_664, "s", ref _ic3704[1284]), SD0_55)) {
Object_assign(E_3702, Lit(ref _sh[186], _ln[186], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_3700) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_3700) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_3700) / 90D)))))));
}
if ((GtN(GetC(st_664, "boostT", ref _ic3704[1285]), 0D) || GtN(GetC(st_664, "ha", ref _ic3704[1286]), 4D))) {
Object_assign(E_3702, Lit(ref _sh[187], _ln[187], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_664, "stun", ref _ic3704[1287]), 0D)) {
double u_3716 = 0;
u_3716 = (ToNum(GetC(st_664, "stun", ref _ic3704[1288])) / 0.6);
Object_assign(E_3702, Lit(ref _sh[188], _ln[188], ((V)(((FdLibm.Sin((ToNum(t_3700) / 40D)) * 12D) * u_3716))), ((V)((0.1 * u_3716))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_664, "mud", ref _ic3704[1289]), 0D)) {
Object_assign(E_3702, Lit(ref _sh[189], _ln[189], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_664, "phase", ref _ic3704[1290]), "fly")) {
double q_3717 = 0;
q_3717 = ((ToNum(t_3700) - ToNum(GetC(st_664, "tf", ref _ic3704[1291]))) / 1000D);
E_3702 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_663, V.Undef, ((V)(q_3717)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_3717 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_3717 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_664, "phase", ref _ic3704[1292]), "dive")) {
if (Truthy(dive_661)) {
InvokeC(dive_661, "update", ref _mc3712[490], dt_3699, t_3700);
}
return default;
}
if (SEqS(GetC(st_664, "phase", ref _ic3704[1293]), "pool")) {
InvokeC(pool_660, "update", ref _mc3712[491], dt_3699, t_3700);
return default;
}
InvokeC(me_652, "pose", ref _mc3712[492], E_3702);
SetC(st_664, "yaw", Call(lerp_19, V.Undef, GetC(st_664, "yaw", ref _ic3704[1294]), ((V)((58D + (SEqS(GetC(st_664, "phase", ref _ic3704[1296]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_664, "steer", ref _ic3704[1295]) is var _t3718 && Truthy(_t3718) ? _t3718 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3699)) * 6D)))))), ref _ic3704[1297]);
InvokeC(me_652, "yaw", ref _mc3712[493], GetC(st_664, "yaw", ref _ic3704[1298]));
Call(camera_682, V.Undef, dt_3699, t_3700);
Call(place_683, V.Undef, t_3700, dt_3699);
Call(hud__684, V.Undef, dt_3699, t_3700);
Call(windSet_650, V.Undef, GetC(st_664, "v", ref _ic3704[1299]), ((SEqS(GetC(st_664, "phase", ref _ic3704[1300]), "ride") || SEqS(GetC(st_664, "phase", ref _ic3704[1301]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_676 = V.Null;
NOAC_677 = (!(Truthy((GetC(GV("window", ref _ic3168[1302]), "AudioContext", ref _ic3168[1303]) is var _t3719 && Truthy(_t3719) ? _t3719 : GetC(GV("window", ref _ic3168[1304]), "webkitAudioContext", ref _ic3168[1305])))) ? V.True : V.False);
snd_678 = Fn((V _arrowThis3726, int _argc3720, V _a3722, V _a3723, V _a3724, V _a3725, V[] _rest3721) => {
MC[] _mc3728 = _mc;
IC[] _ic3727 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic3727[1306]), "getItem", ref _mc3728[494], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex3729) {
V e_3730 = default;
e_3730 = Caught(_ex3729);

}
try {
if (!(Truthy(AC2_676))) {
AC2_676 = New((GetC(GV("window", ref _ic3727[1307]), "AudioContext", ref _ic3727[1308]) is var _t3731 && Truthy(_t3731) ? _t3731 : GetC(GV("window", ref _ic3727[1309]), "webkitAudioContext", ref _ic3727[1310])));
}
if (SEqS(GetC(AC2_676, "state", ref _ic3727[1311]), "suspended")) {
InvokeC(AC2_676, "resume", ref _mc3728[495]);
}
} catch (System.Exception _ex3732) {
V e_3733 = default;
e_3733 = Caught(_ex3732);
return V.Null;
}
return AC2_676;
return default;
}, 0, "", true);
Call(reset_669, V.Undef);
Call(camera_682, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_683, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__684, V.Undef, ((V)(0D)), ((V)(0D)));
return api_671;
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
