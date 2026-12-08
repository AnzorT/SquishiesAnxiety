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
        static double H840(double px_841) { return (px_841 / 52D); }
        // eo (yg-slide.js:673), called directly
        static double H2256(double x_2189) { return (1D - ((1D - x_2189) * (1D - x_2189))); }
        // SMf (yg-slide.js:117), called directly
        static double H3273(double x_3214) { x_3214 = Max(0D, Min(1D, x_3214)); return ((x_3214 * x_3214) * (3D - (2D * x_3214))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1317);
_mc = NewMC(500);
_sh = new Shape[199];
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
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill", "opacity", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-dasharray" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill", "letter-spacing" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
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
MC[] _mc3756 = _mc;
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
InvokeC(YG_16, "add", ref _mc3756[499], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_66).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[19], _ln[19], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[20], _ln[20], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[21], _ln[21], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[22], _ln[22], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self575, int _argc576, V ctx_582, V _a579, V _a580, V _a581, V[] _rest577) => {
MC[] _mc3522 = _mc;
IC[] _ic3190 = _ic;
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
V sp_645 = default;
V ARC_646 = default;
double arcL_647 = 0;
V spArc_648 = default;
V spTx_649 = default;
V tierG_650 = default;
V tierR_651 = default;
V tierTx_652 = default;
double spK_653 = 0;
V meter_654 = default;
double NLINES_655 = 0;
V lines_656 = default;
V flash_657 = default;
V AU_658 = default;
V windOn_659 = default;
V windSet_660 = default;
V windOff_661 = default;
V me_662 = default;
V C0_663 = default;
V C1_664 = default;
V RIDE0_665 = default;
V RIDE1_666 = default;
double Z0_667 = 0;
V tNow_668 = default;
V friends_669 = default;
V pool_670 = default;
V dive_671 = default;
V WINGED_672 = default;
V HUP_673 = default;
V st_674 = default;
V scr_675 = default;
V pad_676 = default;
V padOn_677 = default;
V lane_678 = default;
V reset_679 = default;
V drag_680 = default;
V api_681 = default;
V botSteer_682 = default;
V hits_683 = default;
V launch_684 = default;
V transition_685 = default;
V AC2_686 = default;
V NOAC_687 = default;
V snd_688 = default;
V beep_689 = default;
V diveScene_690 = default;
V poolScene_691 = default;
V camera_692 = default;
V place_693 = default;
V hud__694 = default;
if (_self575.IsNullish) _self575 = GlobalV;
sortIn_616 = Fn((V _self695, int _argc696, V o_702, V fr_703, V _a700, V _a701, V[] _rest697) => {
MC[] _mc709 = _mc;
IC[] _ic707 = _ic;
V par_704 = default;
V @ref_705 = default;
if (_self695.IsNullish) _self695 = GlobalV;
par_704 = (Truthy(fr_703) ? gFront_605 : gBack_601);
@ref_705 = V.Null;
{
V c_706 = default;
c_706 = GetC(par_704, "firstChild", ref _ic707[31]);
while (true) {
if (!(Truthy(c_706))) break;
if (Gt(GetC(c_706, "_d", ref _ic707[32]), GetC(o_702, "d", ref _ic707[33]))) {
@ref_705 = c_706;
break;
}
c_706 = GetC(c_706, "nextSibling", ref _ic707[34]);
}
}
SetC(GetC(o_702, "el", ref _ic707[36]), "_d", GetC(o_702, "d", ref _ic707[35]), ref _ic707[37]);
InvokeC(par_704, "insertBefore", ref _mc709[19], GetC(o_702, "el", ref _ic707[38]), @ref_705);
SetC(o_702, "fr", fr_703, ref _ic707[39]);
return default;
}, 2, "sortIn", false);
addStand_617 = Fn((V _self710, int _argc711, V html_717, V s_718, V l_719, V h_720, V[] _rest712) => {
MC[] _mc725 = _mc;
IC[] _ic724 = _ic;
V el_721 = default;
V o_722 = default;
if (_self710.IsNullish) _self710 = GlobalV;
el_721 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[23], _ln[23], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_718, l_719, (h_720 is var _t723 && Truthy(_t723) ? _t723 : ((V)(0D)))))).S(")").End()))));
SetC(el_721, "innerHTML", html_717, ref _ic724[40]);
o_722 = Lit(ref _sh[24], _ln[24], el_721, CallT(Wp_29, V.Undef, s_718, l_719, ((V)(0D))).Get(1), V.Null);
PushC(stands_614, ref _mc725[20], o_722);
Call(sortIn_616, V.Undef, o_722, (Gt(GetC(o_722, "d", ref _ic724[41]), riderD_615) ? V.True : V.False));
return o_722;
return default;
}, 4, "addStand", false);
dropStand_618 = Fn((V _self726, int _argc727, V o_733, V _a730, V _a731, V _a732, V[] _rest728) => {
MC[] _mc736 = _mc;
IC[] _ic735 = _ic;
V i_734 = default;
if (_self726.IsNullish) _self726 = GlobalV;
InvokeC(GetC(o_733, "el", ref _ic735[42]), "remove", ref _mc736[21]);
i_734 = InvokeC(stands_614, "indexOf", ref _mc736[22], o_733);
if (GeN(i_734, 0D)) {
InvokeC(stands_614, "splice", ref _mc736[23], i_734, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_625 = Fn((V _self737, int _argc738, V a_744, V b_745, V _a742, V _a743, V[] _rest739) => {
MC[] _mc760 = _mc;
IC[] _ic749 = _ic;
V L_746 = default;
JsStrBuf d_747 = null;
V R_748 = default;
if (_self737.IsNullish) _self737 = GlobalV;
L_746 = GetK(LOOK_65, look_587);
d_747 = new JsStrBuf("");
if (Le(b_745, a_744)) {
return ((V)(d_747.Str));
}
if (Truthy(GetC(L_746, "bands", ref _ic749[43]))) {
V n_750 = default;
n_750 = GetLen(GetC(L_746, "bands", ref _ic749[44]));
InvokeC(GetC(L_746, "bands", ref _ic749[45]), "forEach", ref _mc760[24], Fn((V _arrowThis759, int _argc751, V c_757, V i_758, V _a755, V _a756, V[] _rest752) => {
d_747.S("<path d=\"").V(Call(qh_623, V.Undef, a_744, b_745, ((V)(((-1D) + ((2D * ToNum(i_758)) / ToNum(n_750))))), ((V)(((-1D) + ((2D * ToNum(Add(i_758, ((V)(1D))))) / ToNum(n_750))))), ((V)(0D)))).S("\" fill=\"").V(c_757).S("\" stroke=\"").V(c_757).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_761 = 0;
s_761 = (System.Math.Floor((ToNum(a_744) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_761)), b_745))) break;
double x0_763 = 0;
double x1_764 = 0;
x0_763 = Max(s_761, ToNum(a_744));
x1_764 = Min((s_761 + 36D), ToNum(b_745));
d_747.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_763)), ((V)(x1_764)), ((V)((-1D))), ((V)(1D)), Call(HS_61, V.Undef, ((V)(x0_763))), Call(HS_61, V.Undef, ((V)(x1_764))))).S("\" fill=\"").V(GetIdx(GetC(L_746, "planks", ref _ic749[46]), ((double)(ToInt32(Round((s_761 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_746, "seam", ref _ic749[47])).S("\" stroke-width=\"1\"/>");
s_761 = (s_761 + 36D);
}
}
}
{
foreach (V _k765 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_766 = default;
lb_766 = _k765;
{
double s_767 = 0;
s_767 = (System.Math.Floor((ToNum(a_744) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_767)), b_745))) break;
double x0_769 = 0;
double x1_770 = 0;
x0_769 = Max(s_767, ToNum(a_744));
x1_770 = Min((s_767 + 42D), ToNum(b_745));
if ((x1_770 > x0_769)) {
d_747.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_769)), ((V)(x1_770)), ((V)((ToNum(lb_766) - 0.04))), Add(lb_766, ((V)(0.04))), Call(HS_61, V.Undef, ((V)(x0_769))), Call(HS_61, V.Undef, ((V)(x1_770))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_746, "lane", ref _ic749[48]) is var _t771 && Truthy(_t771) ? _t771 : ((V)(1D)))).S("\"/>");
}
s_767 = (s_767 + 70D);
}
}
}
}
{
foreach (V _k772 in new JsIter(LANES_39)) {
V lc_773 = default;
lc_773 = _k772;
{
double s_774 = 0;
s_774 = ((System.Math.Ceiling((ToNum(a_744) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_774 + 30D))), b_745))) break;
d_747.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_774)), ((V)((ToNum(lc_773) - 0.22))), Call(HS_61, V.Undef, ((V)(s_774)))), Call(Wp_29, V.Undef, ((V)((s_774 + 22D))), lc_773, Call(HS_61, V.Undef, ((V)((s_774 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_774)), Add(lc_773, ((V)(0.22))), Call(HS_61, V.Undef, ((V)(s_774)))), Call(Wp_29, V.Undef, ((V)((s_774 - 12D))), Add(lc_773, ((V)(0.22))), Call(HS_61, V.Undef, ((V)((s_774 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_774 + 10D))), lc_773, Call(HS_61, V.Undef, ((V)((s_774 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_774 - 12D))), ((V)((ToNum(lc_773) - 0.22))), Call(HS_61, V.Undef, ((V)((s_774 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_746, "arrow", ref _ic749[49]) is var _t776 && Truthy(_t776) ? _t776 : ((V)(0.55)))).S("\"/>");
s_774 = (s_774 + 210D);
}
}
}
}
{
double s_777 = 0;
s_777 = (System.Math.Ceiling((ToNum(a_744) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_777)), b_745))) break;
V seam_779 = default;
seam_779 = (((s_777 % 150D) == 0D) ? V.True : V.False);
d_747.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_777)), ((V)((-1D))), Call(HS_61, V.Undef, ((V)(s_777)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_777)), ((V)(1D)), Call(HS_61, V.Undef, ((V)(s_777)))))).S("\" stroke=\"").V(GetC(L_746, "seam", ref _ic749[50])).S("\" stroke-width=\"").N((Truthy(seam_779) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_779) ? 0.75 : 0.45)).S("\"/>");
s_777 = (s_777 + 50D);
}
}
R_748 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_744)) + 7D))));
{
double k_780 = 0;
k_780 = 0D;
while (true) {
if (!((k_780 < 4D))) break;
V s_782 = default;
double l_783 = 0;
V e_784 = default;
s_782 = Add(a_744, ((V)((ToNum(Call(R_748, V.Undef)) * (ToNum(b_745) - ToNum(a_744))))));
l_783 = ((-0.8) + (ToNum(Call(R_748, V.Undef)) * 1.6));
e_784 = Add(Add(s_782, ((V)(26D))), ((V)((ToNum(Call(R_748, V.Undef)) * 20D))));
if (Lt(Add(s_782, ((V)(40D))), b_745)) {
d_747.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_782, ((V)(l_783)), Call(HS_61, V.Undef, s_782)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_784, ((V)(l_783)), Call(HS_61, V.Undef, e_784)))).S("\" stroke=\"").V(GetC(L_746, "shine", ref _ic749[51])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_780++;
}
}
return ((V)(d_747.Str));
return default;
}, 2, "surface", false);
addGround_631 = Fn((V _self785, int _argc786, V html_792, V s_793, V l_794, V _a791, V[] _rest787) => {
MC[] _mc802 = _mc;
IC[] _ic799 = _ic;
V par_795 = default;
V d_796 = default;
V el_797 = default;
V @ref_798 = default;
if (_self785.IsNullish) _self785 = GlobalV;
par_795 = (GtN(l_794, 0D) ? gLawnFar_592 : gLawnNear_608);
d_796 = CallT(Wp_29, V.Undef, s_793, l_794, ((V)(0D))).Get(1);
el_797 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_793, l_794, ((V)(0D))))).S(")").End()))));
SetC(el_797, "innerHTML", html_792, ref _ic799[52]);
SetC(el_797, "_d", d_796, ref _ic799[53]);
@ref_798 = V.Null;
{
V c_800 = default;
c_800 = GetC(par_795, "firstChild", ref _ic799[54]);
while (true) {
if (!(Truthy(c_800))) break;
if (Gt(GetC(c_800, "_d", ref _ic799[55]), d_796)) {
@ref_798 = c_800;
break;
}
c_800 = GetC(c_800, "nextSibling", ref _ic799[56]);
}
}
InvokeC(par_795, "insertBefore", ref _mc802[25], el_797, @ref_798);
return Lit(ref _sh[26], _ln[26], el_797);
return default;
}, 3, "addGround", false);
buildChunk_634 = Fn((V _self803, int _argc804, V i_810, V _a807, V _a808, V _a809, V[] _rest805) => {
MC[] _mc879 = _mc;
IC[] _ic860 = _ic;
double s0_811 = 0;
double s1_812 = 0;
V R_813 = default;
V sec_814 = default;
JsStrBuf d_815 = null;
JsStrBuf dn_816 = null;
JsStrBuf dc_817 = null;
V dcf_818 = default;
V clear_819 = default;
V gl_820 = default;
V g_821 = default;
V gn_822 = default;
V gc_823 = default;
V gcf_824 = default;
V st_825 = default;
double n_826 = 0;
if (_self803.IsNullish) _self803 = GlobalV;
s0_811 = (ToNum(i_810) * CS_45);
s1_812 = (s0_811 + CS_45);
R_813 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_810) * 37D)))));
sec_814 = Call(secAt_58, V.Undef, ((V)(s0_811)));
d_815 = JsStrBuf.Local("");
dn_816 = JsStrBuf.Local("");
dc_817 = JsStrBuf.Local("");
dcf_818 = ((V)(""));
clear_819 = Fn((V _arrowThis835, int _argc827, V s_833, V lp_834, V _a831, V _a832, V[] _rest828) => {
return ((((LtN(s_833, 60D) && GtN(s_833, (T0_54 - 170D))) && GtN(lp_834, (-170D))) && LtN(lp_834, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_836 = 0;
k_836 = 0D;
while (true) {
if (!((k_836 < 4D))) break;
double s_838 = 0;
double lp_839 = 0;
s_838 = (s0_811 + (ToNum(Call(R_813, V.Undef)) * CS_45));
lp_839 = ((k_836 > 1D) ? ((-90D) - (ToNum(Call(R_813, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_813, V.Undef)) * 380D)));
if (Truthy(Call(clear_819, V.Undef, ((V)(s_838)), ((V)(lp_839))))) {
goto _cont837;
}
d_815.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_813, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_813, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_836)), i_810))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_838)), ((V)(H840(lp_839))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_836) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont837: ;
k_836++;
}
}
{
double k_842 = 0;
k_842 = 0D;
while (true) {
if (!((k_842 < 26D))) break;
double s_844 = 0;
double lp_845 = 0;
Tup p_846 = default;
double q_847 = 0;
s_844 = (s0_811 + (ToNum(Call(R_813, V.Undef)) * CS_45));
lp_845 = ((k_842 < 11D) ? ((-75D) - (ToNum(Call(R_813, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_813, V.Undef)) * 420D)));
p_846 = CallT(Wp_29, V.Undef, ((V)(s_844)), ((V)(H840(lp_845))), ((V)(0D)));
q_847 = (0.8 + (ToNum(Call(R_813, V.Undef)) * 0.5));
if (Truthy(Call(clear_819, V.Undef, ((V)(s_844)), ((V)(lp_845))))) {
goto _cont843;
}
d_815.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_846.Get(0)) - (4D * q_847)))))).S(" ").V(Call(r2_20, V.Undef, p_846.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_847))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_847))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_847))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_847))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_847))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_847))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_847))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_847))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont843: ;
k_842++;
}
}
{
double k_848 = 0;
k_848 = 0D;
while (true) {
if (!((k_848 < 8D))) break;
double s_850 = 0;
double lp_851 = 0;
Tup p_852 = default;
V c_853 = default;
s_850 = (s0_811 + (ToNum(Call(R_813, V.Undef)) * CS_45));
lp_851 = (LtN(Call(R_813, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_813, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_813, V.Undef)) * 380D)));
p_852 = CallT(Wp_29, V.Undef, ((V)(s_850)), ((V)(H840(lp_851))), ((V)(0D)));
c_853 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_848 % 4D));
if (Truthy(Call(clear_819, V.Undef, ((V)(s_850)), ((V)(lp_851))))) {
goto _cont849;
}
{
double j_854 = 0;
j_854 = 0D;
while (true) {
if (!((j_854 < 5D))) break;
d_815.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_852.Get(0), ((V)((FdLibm.Cos((j_854 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_852.Get(1), ((V)((FdLibm.Sin((j_854 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_853).S("\"/>");
j_854++;
}
}
_cont849: ;
k_848++;
}
}
if (SEqS(sec_814, "farm")) {
{
double k_856 = 0;
k_856 = 0D;
while (true) {
if (!((k_856 < 2D))) break;
double s_858 = 0;
double lp_859 = 0;
s_858 = (s0_811 + (ToNum(Call(R_813, V.Undef)) * CS_45));
lp_859 = (120D + (ToNum(Call(R_813, V.Undef)) * 200D));
d_815.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_856)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_858)), ((V)(H840(lp_859))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_856++;
}
}
}
if (((s0_811 < RS_47) && (s1_812 > SD0_55))) {
d_815.V(Call(shadow_628, V.Undef, ((V)(Max(s0_811, SD0_55))), ((V)(Min(s1_812, RS_47)))));
}
gl_820 = Call(ins_632, V.Undef, gLawn_591, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_810);
SetC(gl_820, "innerHTML", ((V)(d_815.Str)), ref _ic860[57]);
d_815.Set("");
if (((s0_811 < RS_47) && (s1_812 > SD0_55))) {
double a_861 = 0;
double b_862 = 0;
a_861 = Max(s0_811, SD0_55);
b_862 = Min(s1_812, RS_47);
d_815.V(Add(Call(surface_625, V.Undef, ((V)(a_861)), ((V)(b_862))), Call(farWall_629, V.Undef, ((V)(a_861)), ((V)(b_862)))));
dn_816.V(Call(nearSide_630, V.Undef, ((V)(a_861)), ((V)(b_862))));
}
g_821 = Call(ins_632, V.Undef, gGround_597, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_810);
SetC(g_821, "innerHTML", ((V)(d_815.Str)), ref _ic860[58]);
gn_822 = Call(ins_632, V.Undef, gNear_606, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_810);
SetC(gn_822, "innerHTML", ((V)(dn_816.Str)), ref _ic860[59]);
{
double k_863 = 0;
k_863 = 0D;
while (true) {
if (!((k_863 < 5D))) break;
double s_865 = 0;
V hs_866 = default;
V far_867 = default;
double l_868 = 0;
double h_869 = 0;
double q_870 = 0;
s_865 = (s0_811 + (ToNum(Call(R_813, V.Undef)) * CS_45));
hs_866 = Call(HS_61, V.Undef, ((V)(s_865)));
far_867 = (LtN(Call(R_813, V.Undef), 0.55) ? V.True : V.False);
l_868 = (Truthy(far_867) ? (1.7 + (ToNum(Call(R_813, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_813, V.Undef)) * 2.8)));
h_869 = ((ToNum(hs_866) - 70D) - (ToNum(Call(R_813, V.Undef)) * 200D));
q_870 = (0.7 + (ToNum(Call(R_813, V.Undef)) * 0.8));
if ((GtN(hs_866, 240D) && (h_869 > 60D))) {
dc_817.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_865)), ((V)(l_868)), ((V)(h_869))))).S(")\">").V(Call(cloud_633, V.Undef, ((V)(q_870)), ((V)("#d6eaf6")))).S("</g>");
}
k_863++;
}
}
Call(R_813, V.Undef);
Call(R_813, V.Undef);
Call(R_813, V.Undef);
Call(R_813, V.Undef);
Call(R_813, V.Undef);
gc_823 = Call(ins_632, V.Undef, gCloud_595, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_810);
SetC(gc_823, "innerHTML", ((V)(dc_817.Str)), ref _ic860[60]);
gcf_824 = Call(ins_632, V.Undef, gCloudF_609, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_810);
SetC(gcf_824, "innerHTML", dcf_818, ref _ic860[61]);
st_825 = Arr();
n_826 = (8D + System.Math.Floor((ToNum(Call(R_813, V.Undef)) * 4D)));
{
double k_871 = 0;
k_871 = 0D;
while (true) {
if (!((k_871 < n_826))) break;
double s_873 = 0;
V far_874 = default;
V r_875 = default;
V html_876 = default;
V lp_877 = default;
s_873 = (s0_811 + (ToNum(Call(R_813, V.Undef)) * CS_45));
far_874 = (LtN(Call(R_813, V.Undef), 0.62) ? V.True : V.False);
r_875 = Call(R_813, V.Undef);
html_876 = V.Undef;
lp_877 = V.Undef;
if (Truthy(far_874)) {
lp_877 = ((V)((95D + (ToNum(Call(R_813, V.Undef)) * 380D))));
html_876 = (SEqS(sec_814, "farm") ? (LtN(r_875, 0.6) ? Call(sunflower_76, V.Undef) : Call(tree_68, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_814, "sprinkle") ? (LtN(r_875, 0.45) ? Call(sprinkler_72, V.Undef) : (LtN(r_875, 0.7) ? Call(pinwheel_71, V.Undef, ((V)("#5cb8ff"))) : Call(tree_68, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_814, "garden") ? (LtN(r_875, 0.3) ? Call(birdhouse_73, V.Undef) : (LtN(r_875, 0.55) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_875, 0.65) && GtN(lp_877, 200D)) ? Call(shed_74, V.Undef) : Call(tree_68, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_875, 0.5) ? Call(tree_68, V.Undef, ((V)((0.8 + (ToNum(Call(R_813, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_875, 0.75) ? Call(bush_69, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_71, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_877 = ((V)(((-85D) - (ToNum(Call(R_813, V.Undef)) * 30D))));
html_876 = (LtN(r_875, 0.45) ? Call(flowers_70, V.Undef, ((V)(((ToNum(i_810) * 7D) + k_871)))) : (LtN(r_875, 0.55) ? Call(flowers_70, V.Undef, ((V)((((ToNum(i_810) * 7D) + k_871) + 3D)))) : (LtN(r_875, 0.65) ? Call(pinwheel_71, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_871 % 3D))) : ((V)("")))));
if (GeN(r_875, 0.65)) {
lp_877 = ((V)(((-140D) - (ToNum(Call(R_813, V.Undef)) * 180D))));
html_876 = (GtN(r_875, 0.9) ? Call(tree_68, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_875, 0.8) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)((SEqS(sec_814, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_875, 0.72) ? Call(fence_81, V.Undef, ((V)((84D + (Round((ToNum(Call(R_813, V.Undef)) * 3D)) * 14D))))) : Call(bed_82, V.Undef, ((V)(((ToNum(i_810) * 5D) + k_871)))))));
}
}
if (Truthy((html_876 is var _t878 && !Truthy(_t878) ? _t878 : (!(Truthy(Call(clear_819, V.Undef, ((V)(s_873)), lp_877))) ? V.True : V.False)))) {
PushC(st_825, ref _mc879[26], Call(addGround_631, V.Undef, html_876, ((V)(s_873)), ((V)(H840(ToNum(lp_877))))));
}
k_871++;
}
}
InvokeC(chunks_619, "set", ref _mc879[27], i_810, Lit(ref _sh[27], _ln[27], g_821, gn_822, gl_820, gc_823, gcf_824, st_825));
return default;
}, 1, "buildChunk", false);
dropChunk_635 = Fn((V _self880, int _argc881, V i_887, V _a884, V _a885, V _a886, V[] _rest882) => {
MC[] _mc889 = _mc;
IC[] _ic890 = _ic;
V c_888 = default;
if (_self880.IsNullish) _self880 = GlobalV;
c_888 = InvokeC(chunks_619, "get", ref _mc889[28], i_887);
if (!(Truthy(c_888))) {
return default;
}
InvokeC(GetC(c_888, "g", ref _ic890[62]), "remove", ref _mc889[29]);
InvokeC(GetC(c_888, "gn", ref _ic890[63]), "remove", ref _mc889[30]);
InvokeC(GetC(c_888, "gl", ref _ic890[64]), "remove", ref _mc889[31]);
InvokeC(GetC(c_888, "gc", ref _ic890[65]), "remove", ref _mc889[32]);
InvokeC(GetC(c_888, "gcf", ref _ic890[66]), "remove", ref _mc889[33]);
InvokeC(GetC(c_888, "st", ref _ic890[67]), "forEach", ref _mc889[34], dropStand_618);
InvokeC(chunks_619, "delete", ref _mc889[35], i_887);
return default;
}, 1, "dropChunk", false);
ensure_636 = Fn((V _self891, int _argc892, V sc_898, V z_899, V _a896, V _a897, V[] _rest893) => {
MC[] _mc903 = _mc;
double a_900 = 0;
double b_901 = 0;
if (_self891.IsNullish) _self891 = GlobalV;
a_900 = System.Math.Floor(((ToNum(sc_898) - (700D / ToNum(z_899))) / CS_45));
b_901 = System.Math.Floor((ToNum(Add(sc_898, ((V)((1300D / ToNum(z_899)))))) / CS_45));
{
foreach (V _k902 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc903[36])).V)) {
V i_904 = default;
i_904 = _k902;
if ((LtN(i_904, a_900) || GtN(i_904, b_901))) {
Call(dropChunk_635, V.Undef, i_904);
}
}
}
{
double i_905 = 0;
i_905 = a_900;
while (true) {
if (!((i_905 <= b_901))) break;
if (!(Truthy(InvokeC(chunks_619, "has", ref _mc903[37], ((V)(i_905)))))) {
Call(buildChunk_634, V.Undef, ((V)(i_905)));
}
i_905++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_637 = Fn((V _self907, int _argc908, V _a910, V _a911, V _a912, V _a913, V[] _rest909) => {
MC[] _mc956 = _mc;
IC[] _ic945 = _ic;
V L_914 = default;
JsStrBuf b_915 = null;
JsStrBuf f_916 = null;
double a_917 = 0;
double z_918 = 0;
double lN_919 = 0;
double lF_920 = 0;
double RT_921 = 0;
V bar_922 = default;
V fp_923 = default;
double N_924 = 0;
V sAt_925 = default;
JsStrBuf lip_926 = null;
V edge_927 = default;
V rev_928 = default;
V lipB_929 = default;
JsStrBuf lipF_930 = null;
V lad_931 = default;
if (_self907.IsNullish) _self907 = GlobalV;
L_914 = GetK(LOOK_65, look_587);
b_915 = new JsStrBuf("");
f_916 = JsStrBuf.Local("");
a_917 = T0_54;
z_918 = SD0_55;
lN_919 = (-1.15);
lF_920 = 1.15;
RT_921 = (HT_59 + 56D);
bar_922 = Fn((V _arrowThis940, int _argc932, V pts_938, V w_939, V _a936, V _a937, V[] _rest933) => {
MC[] _mc941 = _mc;
IC[] _ic942 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_938, "map", ref _mc941[38], P2_30), "join", ref _mc941[39], ((V)("L")))).S("\" stroke=\"").V(GetC(L_914, "postD", ref _ic942[68])).S("\" stroke-width=\"").V(Add(w_939, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_938, "map", ref _mc941[40], P2_30), "join", ref _mc941[41], ((V)("L")))).S("\" stroke=\"").V(GetC(L_914, "post", ref _ic942[69])).S("\" stroke-width=\"").V(w_939).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_915.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_917 - 14D))), ((V)((z_918 + 20D))), ((V)((lN_919 - 0.15))), ((V)((lF_920 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_621, V.Undef, L_914, ((V)(a_917)), ((V)(lF_920)), ((V)(0D)), ((V)(RT_921)), ((V)(7D)))).V(Call(post_621, V.Undef, L_914, ((V)(a_917)), ((V)(lN_919)), ((V)(0D)), ((V)(RT_921)), ((V)(7D)))).V(Call(post_621, V.Undef, L_914, ((V)(z_918)), ((V)(lF_920)), ((V)(0D)), ((V)(RT_921)), ((V)(7D))));
{
double h_943 = 0;
h_943 = 6D;
while (true) {
if (!(((h_943 + 80D) < HT_59))) break;
b_915.V(Add(Add(Add(Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lF_920)), ((V)(h_943))), Call(Wp_29, V.Undef, ((V)(z_918)), ((V)(lF_920)), ((V)((h_943 + 80D))))), ((V)(3D))), Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_918)), ((V)(lF_920)), ((V)(h_943))), Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lF_920)), ((V)((h_943 + 80D))))), ((V)(3D)))), Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lN_919)), ((V)(h_943))), Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lF_920)), ((V)((h_943 + 80D))))), ((V)(3D)))), Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lF_920)), ((V)(h_943))), Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lN_919)), ((V)((h_943 + 80D))))), ((V)(3D)))));
h_943 = (h_943 + 92D);
}
}
b_915.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_917)), ((V)(z_918)), ((V)(lN_919)), ((V)(lF_920)), ((V)(HT_59)))).S("\" fill=\"").V(GetC(L_914, "deck", ref _ic945[70])).S("\" stroke=\"").V(GetC(L_914, "postD", ref _ic945[71])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_946 = 0;
s_946 = (a_917 + 22D);
while (true) {
if (!((s_946 < (z_918 - 5D)))) break;
b_915.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_946)), ((V)(lN_919)), ((V)(HT_59))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_946)), ((V)(lF_920)), ((V)(HT_59))))).S("\" stroke=\"").V(GetC(L_914, "postD", ref _ic945[72])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_946 = (s_946 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc956[42], Fn((V _arrowThis955, int _argc948, V h_954, V _a951, V _a952, V _a953, V[] _rest949) => {
b_915.V(Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lN_919)), Add(((V)(HT_59)), h_954)), Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lF_920)), Add(((V)(HT_59)), h_954)), Call(Wp_29, V.Undef, ((V)(z_918)), ((V)(lF_920)), Add(((V)(HT_59)), h_954))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_957 = 0;
l_957 = (lN_919 + 0.38);
while (true) {
if (!((l_957 < (lF_920 - 0.1)))) break;
b_915.V(Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(l_957)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(l_957)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
l_957 = (l_957 + 0.38);
}
}
{
double s_959 = 0;
s_959 = (a_917 + 30D);
while (true) {
if (!((s_959 < (z_918 - 8D)))) break;
b_915.V(Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_959)), ((V)(lF_920)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(s_959)), ((V)(lF_920)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
s_959 = (s_959 + 30D);
}
}
b_915.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_918)), ((V)(lF_920)), ((V)((RT_921 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_918)), ((V)(lF_920)), ((V)((RT_921 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_914, "bands", ref _ic945[74])) ? GetI(GetC(L_914, "bands", ref _ic945[73]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_914, "postD", ref _ic945[75])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_917)), ((V)(lF_920)), ((V)((RT_921 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_917)), ((V)(lF_920)), ((V)((RT_921 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_914, "bands", ref _ic945[77])) ? GetI(GetC(L_914, "bands", ref _ic945[76]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_914, "postD", ref _ic945[78])).S("\" stroke-width=\"1.5\"/>");
fp_923 = Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lN_919)), ((V)(RT_921)));
b_915.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_923)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_923, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_914, "postD", ref _ic945[79])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_923, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_923, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_924 = 12D;
sAt_925 = Fn((V _arrowThis968, int _argc961, V j_967, V _a964, V _a965, V _a966, V[] _rest962) => {
return ((V)((RS_47 + (((LEN_46 - RS_47) * ToNum(j_967)) / N_924))));
}, 1, "", true);
lip_926 = new JsStrBuf("");
{
double j_969 = 0;
j_969 = 0D;
while (true) {
if (!((j_969 < N_924))) break;
V s0_971 = default;
V s1_972 = default;
V h0_973 = default;
V h1_974 = default;
s0_971 = Call(sAt_925, V.Undef, ((V)(j_969)));
s1_972 = Call(sAt_925, V.Undef, ((V)((j_969 + 1D))));
h0_973 = Call(HS_61, V.Undef, s0_971);
h1_974 = Call(HS_61, V.Undef, s1_972);
if (Truthy(GetC(L_914, "bands", ref _ic945[80]))) {
InvokeC(GetC(L_914, "bands", ref _ic945[82]), "forEach", ref _mc956[43], Fn((V _arrowThis983, int _argc975, V c_981, V i_982, V _a979, V _a980, V[] _rest976) => {
IC[] _ic985 = _ic;
V n_984 = default;
n_984 = GetLen(GetC(L_914, "bands", ref _ic985[81]));
lip_926.S("<path d=\"").V(Call(quad_33, V.Undef, s0_971, s1_972, ((V)(((-1D) + ((2D * ToNum(i_982)) / ToNum(n_984))))), ((V)(((-1D) + ((2D * ToNum(Add(i_982, ((V)(1D))))) / ToNum(n_984))))), h0_973, h1_974)).S("\" fill=\"").V(c_981).S("\" stroke=\"").V(c_981).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_926.S("<path d=\"").V(Call(quad_33, V.Undef, s0_971, s1_972, ((V)((-1D))), ((V)(1D)), h0_973, h1_974)).S("\" fill=\"").V(GetIdx(GetC(L_914, "planks", ref _ic945[83]), ((double)(ToInt32(j_969) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_914, "seam", ref _ic945[84])).S("\" stroke-width=\"1\"/>");
}
lip_926.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_971, ((V)((-1D))), h0_973))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_971, ((V)(1D)), h0_973))).S("\" stroke=\"").V(GetC(L_914, "seam", ref _ic945[85])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_969++;
}
}
edge_927 = Fn((V _arrowThis994, int _argc986, V l_992, V dh_993, V _a990, V _a991, V[] _rest987) => {
MC[] _mc998 = _mc;
V o_995 = default;
o_995 = Arr();
{
double j_996 = 0;
j_996 = 0D;
while (true) {
if (!((j_996 <= N_924))) break;
PushC(o_995, ref _mc998[44], Call(Wp_29, V.Undef, Call(sAt_925, V.Undef, ((V)(j_996))), l_992, Add(Call(HS_61, V.Undef, Call(sAt_925, V.Undef, ((V)(j_996)))), dh_993)));
j_996++;
}
}
return o_995;
return default;
}, 2, "", true);
rev_928 = Fn((V _arrowThis1006, int _argc999, V q_1005, V _a1002, V _a1003, V _a1004, V[] _rest1000) => {
MC[] _mc1007 = _mc;
return InvokeC(InvokeC(q_1005, "slice", ref _mc1007[45]), "reverse", ref _mc1007[46]);
}, 1, "", true);
lipB_929 = Call(shadow_628, V.Undef, ((V)(RS_47)), ((V)((LEN_46 + 10D))));
lipB_929 = ((V)(JsStrBuf.Begin().V(lipB_929).S(lip_926.Str).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_927, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc956[47], Call(rev_928, V.Undef, Call(edge_927, V.Undef, ((V)(1D)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_914, "face", ref _ic945[86])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_927, V.Undef, ((V)(1D)), ((V)(WH_50))), "concat", ref _mc956[48], Call(rev_928, V.Undef, Call(edge_927, V.Undef, ((V)(1.12)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_914, "top", ref _ic945[87])).S("\" stroke=\"").V(GetC(L_914, "side", ref _ic945[88])).S("\" stroke-width=\"1\"/>").End()));
lipF_930 = JsStrBuf.Local("");
lipF_930.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_927, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc956[49], Call(rev_928, V.Undef, Call(edge_927, V.Undef, ((V)((-1.12))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_914, "side", ref _ic945[89])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_927, V.Undef, ((V)((-1.12))), ((V)(WH_50))), "concat", ref _mc956[50], Call(rev_928, V.Undef, Call(edge_927, V.Undef, ((V)((-1D))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_914, "top", ref _ic945[90])).S("\" stroke=\"").V(GetC(L_914, "side", ref _ic945[91])).S("\" stroke-width=\"1\"/>");
lipF_930.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_914, "side", ref _ic945[92])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1D))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1D)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
SetC(gStart_596, "innerHTML", ((V)(b_915.Str)), ref _ic945[93]);
SetC(gEnd_598, "innerHTML", lipB_929, ref _ic945[94]);
SetC(gEndF_607, "innerHTML", ((V)(lipF_930.Str)), ref _ic945[95]);
f_916.V(Add(Call(post_621, V.Undef, L_914, ((V)(a_917)), ((V)(lN_919)), ((V)(0D)), ((V)(RT_921)), ((V)(7D))), Call(post_621, V.Undef, L_914, ((V)(z_918)), ((V)(lN_919)), ((V)(0D)), ((V)(RT_921)), ((V)(7D)))));
lad_931 = FnTup((V _arrowThis1015, int _argc1008, V s_1014, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
return new Tup(Call(Wp_29, V.Undef, s_1014, ((V)((lN_919 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1014, ((V)(lN_919)), ((V)((HT_59 + 18D)))));
}, 1, "", true);
f_916.V(Add(Call(bar_922, V.Undef, Call(lad_931, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_922, V.Undef, Call(lad_931, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1016 = 0;
h_1016 = 6D;
while (true) {
if (!(((h_1016 + 80D) < HT_59))) break;
f_916.V(Add(Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lN_919)), ((V)(h_1016))), Call(Wp_29, V.Undef, ((V)(z_918)), ((V)(lN_919)), ((V)((h_1016 + 80D))))), ((V)(3D))), Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_918)), ((V)(lN_919)), ((V)(h_1016))), Call(Wp_29, V.Undef, ((V)(a_917)), ((V)(lN_919)), ((V)((h_1016 + 80D))))), ((V)(3D)))));
h_1016 = (h_1016 + 92D);
}
}
{
double k_1018 = 0;
k_1018 = 1D;
while (true) {
if (!((k_1018 <= 38D))) break;
double h_1020 = 0;
double l_1021 = 0;
h_1020 = ((k_1018 * HT_59) / 39D);
l_1021 = ((lN_919 - 1D) + ((1D * h_1020) / (HT_59 + 18D)));
f_916.V(Call(bar_922, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1021)), ((V)(h_1020))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1021)), ((V)(h_1020)))), ((V)(3D))));
k_1018++;
}
}
SetC(gStartF_604, "innerHTML", ((V)(f_916.Str)), ref _ic945[96]);
return default;
}, 0, "buildStatic", false);
gen_641 = Fn((V _self1022, int _argc1023, V seed_1029, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
MC[] _mc1087 = _mc;
V R_1030 = default;
V @out_1031 = default;
V SW_1032 = default;
V OUT_1033 = default;
double sw_1034 = 0;
V add_1035 = default;
V LN_1036 = default;
double s_1037 = 0;
double GAP_1038 = 0;
V res_1039 = default;
V rowS_1040 = default;
double sh_1041 = 0;
if (_self1022.IsNullish) _self1022 = GlobalV;
R_1030 = Call(rnd_37, V.Undef, seed_1029);
@out_1031 = Arr();
SW_1032 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1033 = Lit(ref _sh[28], _ln[28], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1034 = 0D;
add_1035 = Fn((V _arrowThis1051, int _argc1042, V t_1048, V s_1049, V l_1050, V _a1047, V[] _rest1043) => {
MC[] _mc1052 = _mc;
if (Truthy(GetK(OUT_1033, t_1048))) {
t_1048 = GetIdx(SW_1032, (sw_1034++ % 3D));
}
PushC(@out_1031, ref _mc1052[51], Object_assign(Lit(ref _sh[29], _ln[29], t_1048, s_1049, l_1050, ((V)(0D))), GetK(DEF_64, t_1048)));
return default;
}, 3, "", true);
LN_1036 = LANES_39;
s_1037 = 740D;
while ((s_1037 < (RS_47 - 600D))) {
V sec_1053 = default;
V r_1054 = default;
double ai_1055 = 0;
V A_1056 = default;
V B_1057 = default;
V soft_1058 = default;
sec_1053 = Call(secAt_58, V.Undef, ((V)(s_1037)));
r_1054 = Call(R_1030, V.Undef);
ai_1055 = System.Math.Floor((ToNum(Call(R_1030, V.Undef)) * 3D));
A_1056 = GetIdx(LN_1036, ai_1055);
B_1057 = GetIdx(LN_1036, (((ai_1055 + 1D) + System.Math.Floor((ToNum(Call(R_1030, V.Undef)) * 2D))) % 3D));
soft_1058 = Fn((V _arrowThis1065, int _argc1059, V _a1061, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1030, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1053, "meadow")) {
if (LtN(r_1054, 0.34)) {
Call(add_1035, V.Undef, Call(soft_1058, V.Undef), ((V)(s_1037)), A_1056);
} else {
if (LtN(r_1054, 0.6)) {
Call(add_1035, V.Undef, ((V)("slick")), ((V)(s_1037)), A_1056);
} else {
if (LtN(r_1054, 0.85)) {
Call(add_1035, V.Undef, Call(soft_1058, V.Undef), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("slick")), ((V)((s_1037 + 20D))), B_1057);
} else {
Call(add_1035, V.Undef, ((V)("ramp")), ((V)(s_1037)), ((V)(0D)));
}
}
}
} else {
if (SEqS(sec_1053, "garden")) {
if (LtN(r_1054, 0.25)) {
Call(add_1035, V.Undef, ((V)("gnome")), ((V)(s_1037)), A_1056);
} else {
if (LtN(r_1054, 0.45)) {
Call(add_1035, V.Undef, ((V)("gnome")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("bucket")), ((V)((s_1037 + 200D))), B_1057);
} else {
if (LtN(r_1054, 0.6)) {
Call(add_1035, V.Undef, ((V)("mud")), ((V)(s_1037)), A_1056);
} else {
if (LtN(r_1054, 0.82)) {
Call(add_1035, V.Undef, ((V)("slick")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("gnome")), ((V)((s_1037 + 190D))), A_1056);
} else {
Call(add_1035, V.Undef, ((V)("gold")), ((V)(s_1037)), A_1056);
}
}
}
}
} else {
if (SEqS(sec_1053, "farm")) {
if (LtN(r_1054, 0.25)) {
Call(add_1035, V.Undef, ((V)("hay")), ((V)(s_1037)), A_1056);
} else {
if (LtN(r_1054, 0.45)) {
Call(add_1035, V.Undef, ((V)("hay")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("hay")), ((V)((s_1037 + 210D))), B_1057);
} else {
if (LtN(r_1054, 0.62)) {
Call(add_1035, V.Undef, ((V)("ramp")), ((V)(s_1037)), ((V)(0D)));
Call(add_1035, V.Undef, ((V)("log")), ((V)((s_1037 + 100D))), ((V)(0D)));
} else {
if (LtN(r_1054, 0.78)) {
Call(add_1035, V.Undef, ((V)("mud")), ((V)(s_1037)), A_1056);
} else {
if (LtN(r_1054, 0.92)) {
Call(add_1035, V.Undef, ((V)("hay")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("slick")), ((V)(s_1037)), B_1057);
} else {
Call(add_1035, V.Undef, ((V)("hay")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("gold")), ((V)((s_1037 + 160D))), B_1057);
}
}
}
}
}
} else {
if (SEqS(sec_1053, "sprinkle")) {
if (LtN(r_1054, 0.28)) {
Call(add_1035, V.Undef, ((V)("slick")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("slick")), ((V)((s_1037 + 200D))), B_1057);
} else {
if (LtN(r_1054, 0.45)) {
Call(add_1035, V.Undef, ((V)("rock")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("slick")), ((V)(s_1037)), B_1057);
} else {
if (LtN(r_1054, 0.62)) {
Call(add_1035, V.Undef, ((V)("rock")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("rock")), ((V)((s_1037 + 210D))), B_1057);
} else {
if (LtN(r_1054, 0.74)) {
Call(add_1035, V.Undef, ((V)("mud")), ((V)(s_1037)), A_1056);
} else {
if (LtN(r_1054, 0.86)) {
Call(add_1035, V.Undef, ((V)("gold")), ((V)(s_1037)), A_1056);
} else {
Call(add_1035, V.Undef, ((V)("ramp")), ((V)(s_1037)), ((V)(0D)));
Call(add_1035, V.Undef, ((V)("log")), ((V)((s_1037 + 100D))), ((V)(0D)));
}
}
}
}
}
} else {
if (LtN(r_1054, 0.3)) {
Call(add_1035, V.Undef, ((V)("rock")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("gnome")), ((V)((s_1037 + 210D))), B_1057);
} else {
if (LtN(r_1054, 0.55)) {
Call(add_1035, V.Undef, ((V)("slick")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("rock")), ((V)((s_1037 + 200D))), A_1056);
} else {
if (LtN(r_1054, 0.75)) {
Call(add_1035, V.Undef, ((V)("hay")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("slick")), ((V)(s_1037)), B_1057);
} else {
if (LtN(r_1054, 0.88)) {
Call(add_1035, V.Undef, ((V)("mud")), ((V)(s_1037)), A_1056);
} else {
Call(add_1035, V.Undef, ((V)("rock")), ((V)(s_1037)), A_1056);
Call(add_1035, V.Undef, ((V)("gold")), ((V)((s_1037 + 170D))), B_1057);
}
}
}
}
}
}
}
}
s_1037 = (s_1037 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1037 / LEN_46))))) * (0.88 + (ToNum(Call(R_1030, V.Undef)) * 0.3))));
}
GAP_1038 = 460D;
res_1039 = Arr();
rowS_1040 = ((V)((-1000000000D)));
sh_1041 = 0D;
InvokeC(InvokeC(@out_1031, "sort", ref _mc1087[54], Fn((V _arrowThis1085, int _argc1077, V a_1083, V b_1084, V _a1081, V _a1082, V[] _rest1078) => {
IC[] _ic1086 = _ic;
return ((V)((ToNum(GetC(a_1083, "s", ref _ic1086[103])) - ToNum(GetC(b_1084, "s", ref _ic1086[104])))));
}, 2, "", true)), "forEach", ref _mc1087[55], Fn((V _arrowThis1073, int _argc1066, V q_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
MC[] _mc1076 = _mc;
IC[] _ic1075 = _ic;
double g_1074 = 0;
OpSetC(q_1072, "s", 0, ((V)(sh_1041)), ref _ic1075[97]);
g_1074 = (ToNum(GetC(q_1072, "s", ref _ic1075[98])) - ToNum(rowS_1040));
if (SEqS(GetC(q_1072, "t", ref _ic1075[99]), "log")) {
rowS_1040 = GetC(q_1072, "s", ref _ic1075[100]);
PushC(res_1039, ref _mc1076[52], q_1072);
return default;
}
if (((g_1074 >= 40D) && (g_1074 < GAP_1038))) {
sh_1041 = (sh_1041 + (GAP_1038 - g_1074));
OpSetC(q_1072, "s", 0, ((V)((GAP_1038 - g_1074))), ref _ic1075[101]);
}
if ((g_1074 >= 40D)) {
rowS_1040 = GetC(q_1072, "s", ref _ic1075[102]);
}
PushC(res_1039, ref _mc1076[53], q_1072);
return default;
}, 1, "", true));
return InvokeC(res_1039, "filter", ref _mc1087[56], Fn((V _arrowThis1095, int _argc1088, V q_1094, V _a1091, V _a1092, V _a1093, V[] _rest1089) => {
IC[] _ic1096 = _ic;
return (LtN(GetC(q_1094, "s", ref _ic1096[105]), (RS_47 - 600D)) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_642 = Fn((V _self1097, int _argc1098, V it_1104, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
MC[] _mc1107 = _mc;
IC[] _ic1106 = _ic;
V html_1105 = default;
if (_self1097.IsNullish) _self1097 = GlobalV;
html_1105 = InvokeK(ART_67, GetC(it_1104, "t", ref _ic1106[106]), it_1104);
if (Truthy(GetC(it_1104, "flat", ref _ic1106[107]))) {
SetC(it_1104, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1104, "s", ref _ic1106[108]), GetC(it_1104, "l", ref _ic1106[109]), Call(HS_61, V.Undef, GetC(it_1104, "s", ref _ic1106[110]))))).S(")").End()))), gDecal_599), ref _ic1106[111]);
SetC(GetC(it_1104, "el", ref _ic1106[112]), "innerHTML", html_1105, ref _ic1106[113]);
} else {
SetC(it_1104, "o", Call(addStand_617, V.Undef, html_1105, GetC(it_1104, "s", ref _ic1106[114]), GetC(it_1104, "l", ref _ic1106[115]), Call(HS_61, V.Undef, GetC(it_1104, "s", ref _ic1106[116]))), ref _ic1106[117]);
SetC(it_1104, "el", GetC(GetC(it_1104, "o", ref _ic1106[118]), "el", ref _ic1106[119]), ref _ic1106[120]);
}
PushC(alive_640, ref _mc1107[57], it_1104);
return default;
}, 1, "spawn", false);
despawn_643 = Fn((V _self1108, int _argc1109, V it_1115, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
MC[] _mc1117 = _mc;
IC[] _ic1116 = _ic;
if (_self1108.IsNullish) _self1108 = GlobalV;
if (Truthy(GetC(it_1115, "o", ref _ic1116[121]))) {
Call(dropStand_618, V.Undef, GetC(it_1115, "o", ref _ic1116[122]));
} else {
if (Truthy(GetC(it_1115, "el", ref _ic1116[123]))) {
InvokeC(GetC(it_1115, "el", ref _ic1116[124]), "remove", ref _mc1117[58]);
}
}
SetC(it_1115, "el", SetC(it_1115, "o", V.Null, ref _ic1116[125]), ref _ic1116[126]);
return default;
}, 1, "despawn", false);
feed_644 = Fn((V _self1118, int _argc1119, V sc_1125, V z_1126, V _a1123, V _a1124, V[] _rest1120) => {
MC[] _mc1132 = _mc;
IC[] _ic1129 = _ic;
double lo_1127 = 0;
V hi_1128 = default;
if (_self1118.IsNullish) _self1118 = GlobalV;
lo_1127 = (ToNum(sc_1125) - (700D / ToNum(z_1126)));
hi_1128 = Add(sc_1125, ((V)((1300D / ToNum(z_1126)))));
while ((Lt(((V)(nextI_639)), GetLen(items_638)) && Lt(GetC(GetIdx(items_638, nextI_639), "s", ref _ic1129[127]), hi_1128))) {
if (GtN(GetC(GetIdx(items_638, nextI_639), "s", ref _ic1129[128]), lo_1127)) {
Call(spawn_642, V.Undef, GetIdx(items_638, nextI_639));
}
nextI_639++;
}
{
double i_1130 = 0;
i_1130 = (ToNum(GetLen(alive_640)) - 1D);
while (true) {
if (!((i_1130 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_640, i_1130), "s", ref _ic1129[129]), lo_1127)) {
Call(despawn_643, V.Undef, GetIdx(alive_640, i_1130));
InvokeC(alive_640, "splice", ref _mc1132[59], ((V)(i_1130)), ((V)(1D)));
}
i_1130--;
}
}
return default;
}, 2, "feed", false);
meter_654 = Fn((V _self1133, int _argc1134, V v_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
MC[] _mc1143 = _mc;
IC[] _ic1144 = _ic;
double k_1141 = 0;
Tup tr_1142 = default;
if (_self1133.IsNullish) _self1133 = GlobalV;
k_1141 = Round(ToNum(v_1140));
if ((k_1141 == spK_653)) {
return default;
}
spK_653 = k_1141;
tr_1142 = CallT(tierOf_63, V.Undef, ((V)(k_1141)));
InvokeC(spArc_648, "setAttribute", ref _mc1143[60], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((arcL_647 * ToNum(Call(cl_18, V.Undef, ((V)((k_1141 / 110D))), ((V)(0D)), ((V)(1D))))))))).S(" 999").End())));
InvokeC(spArc_648, "setAttribute", ref _mc1143[61], ((V)("stroke")), ((V)(((k_1141 < 42D) ? "#5cc87a" : ((k_1141 < 60D) ? "#3fc0d8" : ((k_1141 < 80D) ? "#ffb020" : ((k_1141 < 100D) ? "#ff7a3a" : "#ff4d8a")))))));
SetC(spTx_649, "textContent", ((V)(ToStrS(((V)(k_1141))))), ref _ic1144[130]);
if (!SEq(GetC(tierTx_652, "textContent", ref _ic1144[131]), tr_1142.Get(1))) {
SetC(tierTx_652, "textContent", tr_1142.Get(1), ref _ic1144[132]);
InvokeC(tierR_651, "setAttribute", ref _mc1143[62], ((V)("fill")), tr_1142.Get(2));
}
return default;
}, 1, "meter", false);
windOn_659 = Fn((V _self1145, int _argc1146, V _a1148, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1153 = _mc;
IC[] _ic1152 = _ic;
if (_self1145.IsNullish) _self1145 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1152[133]), "getItem", ref _mc1153[63], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1154) {
V e_1155 = default;
e_1155 = Caught(_ex1154);

}
if (Truthy(AU_658)) {
return default;
}
try {
V AC_1156 = default;
V c_1157 = default;
double n_1158 = 0;
V b_1159 = default;
V d_1160 = default;
V src_1161 = default;
V f_1162 = default;
V g_1163 = default;
AC_1156 = (GetC(GV("window", ref _ic1152[134]), "AudioContext", ref _ic1152[135]) is var _t1164 && Truthy(_t1164) ? _t1164 : GetC(GV("window", ref _ic1152[136]), "webkitAudioContext", ref _ic1152[137]));
c_1157 = New(AC_1156);
n_1158 = (ToNum(GetC(c_1157, "sampleRate", ref _ic1152[138])) * 2D);
b_1159 = InvokeC(c_1157, "createBuffer", ref _mc1153[64], ((V)(1D)), ((V)(n_1158)), GetC(c_1157, "sampleRate", ref _ic1152[139]));
d_1160 = InvokeC(b_1159, "getChannelData", ref _mc1153[65], ((V)(0D)));
{
double i_1165 = 0;
i_1165 = 0D;
while (true) {
if (!((i_1165 < n_1158))) break;
SetIdx(d_1160, i_1165, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1152[140]), "random", ref _mc1153[66])) * 2D) - 1D))));
i_1165++;
}
}
src_1161 = InvokeC(c_1157, "createBufferSource", ref _mc1153[67]);
SetC(src_1161, "buffer", b_1159, ref _ic1152[141]);
SetC(src_1161, "loop", (true ? V.True : V.False), ref _ic1152[142]);
f_1162 = InvokeC(c_1157, "createBiquadFilter", ref _mc1153[68]);
SetC(f_1162, "type", ((V)("bandpass")), ref _ic1152[143]);
SetC(GetC(f_1162, "Q", ref _ic1152[144]), "value", ((V)(0.9)), ref _ic1152[145]);
g_1163 = InvokeC(c_1157, "createGain", ref _mc1153[69]);
SetC(GetC(g_1163, "gain", ref _ic1152[146]), "value", ((V)(0D)), ref _ic1152[147]);
InvokeC(src_1161, "connect", ref _mc1153[70], f_1162);
InvokeC(f_1162, "connect", ref _mc1153[71], g_1163);
InvokeC(g_1163, "connect", ref _mc1153[72], GetC(c_1157, "destination", ref _ic1152[148]));
InvokeC(src_1161, "start", ref _mc1153[73]);
AU_658 = Lit(ref _sh[31], _ln[31], c_1157, f_1162, g_1163, src_1161);
} catch (System.Exception _ex1167) {
V e_1168 = default;
e_1168 = Caught(_ex1167);
AU_658 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_660 = Fn((V _self1169, int _argc1170, V v_1176, V on_1177, V _a1174, V _a1175, V[] _rest1171) => {
MC[] _mc1180 = _mc;
IC[] _ic1179 = _ic;
V t_1178 = default;
if (_self1169.IsNullish) _self1169 = GlobalV;
if (!(Truthy(AU_658))) {
return default;
}
t_1178 = GetC(GetC(AU_658, "c", ref _ic1179[149]), "currentTime", ref _ic1179[150]);
InvokeC(GetC(GetC(AU_658, "f", ref _ic1179[151]), "frequency", ref _ic1179[152]), "setTargetAtTime", ref _mc1180[74], ((V)((260D + (ToNum(v_1176) * 13D)))), t_1178, ((V)(0.12)));
InvokeC(GetC(GetC(AU_658, "g", ref _ic1179[153]), "gain", ref _ic1179[154]), "setTargetAtTime", ref _mc1180[75], (Truthy(on_1177) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1176) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1178, ((V)((Truthy(on_1177) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_661 = Fn((V _self1181, int _argc1182, V _a1184, V _a1185, V _a1186, V _a1187, V[] _rest1183) => {
MC[] _mc1190 = _mc;
IC[] _ic1189 = _ic;
V a_1188 = default;
if (_self1181.IsNullish) _self1181 = GlobalV;
if (!(Truthy(AU_658))) {
return default;
}
a_1188 = AU_658;
AU_658 = V.Null;
try {
InvokeC(GetC(GetC(a_1188, "g", ref _ic1189[157]), "gain", ref _ic1189[158]), "setTargetAtTime", ref _mc1190[76], ((V)(0D)), GetC(GetC(a_1188, "c", ref _ic1189[155]), "currentTime", ref _ic1189[156]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1189[163]), V.Undef, Fn((V _arrowThis1208, int _argc1202, V _a1204, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
MC[] _mc1210 = _mc;
IC[] _ic1209 = _ic;
try {
InvokeC(GetC(a_1188, "src", ref _ic1209[161]), "stop", ref _mc1210[79]);
InvokeC(GetC(a_1188, "c", ref _ic1209[162]), "close", ref _mc1210[80]);
} catch (System.Exception _ex1211) {
V e_1201 = default;
e_1201 = Caught(_ex1211);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1212) {
V e_1213 = default;
e_1213 = Caught(_ex1212);

}
return default;
}, 0, "windOff", false);
padOn_677 = Fn((V _self1214, int _argc1215, V on_1221, V _a1218, V _a1219, V _a1220, V[] _rest1216) => {
MC[] _mc1224 = _mc;
IC[] _ic1223 = _ic;
if (_self1214.IsNullish) _self1214 = GlobalV;
if (Truthy((on_1221 is var _t1222 && !Truthy(_t1222) ? _t1222 : (!(Truthy(pad_676)) ? V.True : V.False)))) {
pad_676 = InvokeC(ctx_582, "D", ref _mc1224[81], ((V)("div")), Lit(ref _sh[32], _ln[32], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_582, "crl", ref _ic1223[164]), "parentNode", ref _ic1223[165]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1224[89], Fn((V _arrowThis1238, int _argc1225, V _a1227, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
MC[] _mc1240 = _mc;
IC[] _ic1241 = _ic;
V b_1239 = default;
V d_1233 = default;
V side_1235 = default;
V path_1237 = default;
{ V _t1231 = ListOf(_a1227);
{ V _t1232 = GetIdx(_t1231, 0D);
d_1233 = _t1232; }
{ V _t1234 = GetIdx(_t1231, 1D);
side_1235 = _t1234; }
{ V _t1236 = GetIdx(_t1231, 2D);
path_1237 = _t1236; }
}
b_1239 = InvokeC(ctx_582, "D", ref _mc1240[82], ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1235).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_676);
SetC(b_1239, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1237).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1241[166]);
InvokeC(b_1239, "addEventListener", ref _mc1240[85], ((V)("pointerdown")), Fn((V _arrowThis1249, int _argc1242, V e_1248, V _a1245, V _a1246, V _a1247, V[] _rest1243) => {
MC[] _mc1250 = _mc;
IC[] _ic1251 = _ic;
InvokeC(e_1248, "preventDefault", ref _mc1250[83]);
InvokeC(e_1248, "stopPropagation", ref _mc1250[84]);
if (!SEqS(GetC(st_674, "phase", ref _ic1251[167]), "ride")) {
return default;
}
Call(lane_678, V.Undef, d_1233);
SetC(GetC(b_1239, "style", ref _ic1251[168]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1251[169]);
Call(GV("setTimeout", ref _ic1251[174]), V.Undef, Fn((V _arrowThis1266, int _argc1260, V _a1262, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
IC[] _ic1267 = _ic;
SetC(GetC(b_1239, "style", ref _ic1267[172]), "transform", ((V)("")), ref _ic1267[173]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1240[88], Fn((V _arrowThis1275, int _argc1268, V ev_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
MC[] _mc1285 = _mc;
return InvokeC(b_1239, "addEventListener", ref _mc1285[87], ev_1274, Fn((V _arrowThis1283, int _argc1276, V e_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
MC[] _mc1284 = _mc;
return InvokeC(e_1282, "stopPropagation", ref _mc1284[86]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_676)) {
SetC(GetC(pad_676, "style", ref _ic1223[175]), "display", ((V)((Truthy(on_1221) ? "" : "none"))), ref _ic1223[176]);
}
return default;
}, 1, "padOn", false);
lane_678 = Fn((V _self1286, int _argc1287, V d_1293, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
IC[] _ic1295 = _ic;
V o_1294 = default;
if (_self1286.IsNullish) _self1286 = GlobalV;
o_1294 = GetC(st_674, "lane", ref _ic1295[177]);
SetC(st_674, "lane", Call(cl_18, V.Undef, Add(GetC(st_674, "lane", ref _ic1295[178]), d_1293), ((V)(0D)), ((V)(2D))), ref _ic1295[179]);
SetC(st_674, "tgt", GetK(LANES_39, GetC(st_674, "lane", ref _ic1295[180])), ref _ic1295[181]);
if ((!SEq(GetC(st_674, "lane", ref _ic1295[182]), o_1294) && SEqS(GetC(st_674, "phase", ref _ic1295[183]), "ride"))) {
Tup p_1296 = default;
p_1296 = CallT(scr_675, V.Undef, GetC(st_674, "s", ref _ic1295[184]), GetC(st_674, "l", ref _ic1295[185]), GetC(st_674, "h", ref _ic1295[186]));
Invoke(ctx_582, "burst", ((V)((ToNum(p_1296.Get(0)) - 14D))), Add(p_1296.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[34], _ln[34], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_679 = Fn((V _self1297, int _argc1298, V _a1300, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
MC[] _mc1304 = _mc;
IC[] _ic1305 = _ic;
if (_self1297.IsNullish) _self1297 = GlobalV;
Object_assign(st_674, Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_640, "forEach", ref _mc1304[90], despawn_643);
alive_640 = Arr();
items_638 = Call(gen_641, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1305[187]), "random", ref _mc1304[91])) * 9000D))))));
nextI_639 = 0D;
{
foreach (V _k1306 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc1304[92])).V)) {
V i_1307 = default;
i_1307 = _k1306;
Call(dropChunk_635, V.Undef, i_1307);
}
}
Call(buildStatic_637, V.Undef);
InvokeC(me_662, "hide", ref _mc1304[93], (false ? V.True : V.False));
InvokeC(me_662, "play", ref _mc1304[94], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_682 = Fn((V _self1308, int _argc1309, V t_1315, V _a1312, V _a1313, V _a1314, V[] _rest1310) => {
MC[] _mc1330 = _mc;
IC[] _ic1320 = _ic;
V sk_1316 = default;
double ahead_1317 = 0;
V best_1318 = default;
double bs_1319 = 0;
if (_self1308.IsNullish) _self1308 = GlobalV;
if (((ToNum(t_1315) - ToNum(GetC(st_674, "botT", ref _ic1320[188]))) < (120D - (ToNum(GetC(st_674, "bot", ref _ic1320[189])) * 60D)))) {
return default;
}
SetC(st_674, "botT", t_1315, ref _ic1320[190]);
sk_1316 = GetC(st_674, "bot", ref _ic1320[191]);
ahead_1317 = (290D + (ToNum(sk_1316) * 370D));
best_1318 = GetC(st_674, "tgt", ref _ic1320[192]);
bs_1319 = (-1000000000D);
{
foreach (V _k1321 in new JsIter(LANES_39)) {
V c_1322 = default;
c_1322 = _k1321;
double sc_1323 = 0;
sc_1323 = ((-System.Math.Abs((ToNum(c_1322) - ToNum(GetC(st_674, "l", ref _ic1320[193]))))) * 0.6);
{
foreach (V _k1324 in new JsIter(alive_640)) {
V q_1325 = default;
q_1325 = _k1324;
double ds_1326 = 0;
V near_1327 = default;
double w_1328 = 0;
ds_1326 = (ToNum(GetC(q_1325, "s", ref _ic1320[194])) - ToNum(GetC(st_674, "s", ref _ic1320[195])));
if (Truthy(((((ds_1326 < (-10D)) || (ds_1326 > ahead_1317)) ? V.True : V.False) is var _t1329 && Truthy(_t1329) ? _t1329 : GetC(q_1325, "hit", ref _ic1320[196])))) {
continue;
}
near_1327 = (Lt(((V)(System.Math.Abs((ToNum(c_1322) - ToNum(GetC(q_1325, "l", ref _ic1320[197])))))), Add(Add(GetC(q_1325, "hw", ref _ic1320[198]), ((V)(RW_44))), ((V)(0.03)))) ? V.True : V.False);
w_1328 = (1D - ((ds_1326 / ahead_1317) * 0.5));
if (Truthy(near_1327)) {
sc_1323 = (sc_1323 + ((SEqS(GetC(q_1325, "k", ref _ic1320[203]), "hard") ? (-10D) : (SEqS(GetC(q_1325, "k", ref _ic1320[202]), "soft") ? (-6D) : (SEqS(GetC(q_1325, "k", ref _ic1320[201]), "mud") ? (-7D) : (SEqS(GetC(q_1325, "k", ref _ic1320[200]), "gold") ? 9D : (SEqS(GetC(q_1325, "k", ref _ic1320[199]), "boost") ? 7D : 0D))))) * w_1328));
}
}
}
if ((sc_1323 > bs_1319)) {
bs_1319 = sc_1323;
best_1318 = c_1322;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1320[204]), "random", ref _mc1330[95]), sk_1316)) {
SetC(st_674, "tgt", best_1318, ref _ic1320[205]);
SetC(st_674, "lane", InvokeC(LANES_39, "indexOf", ref _mc1330[96], best_1318), ref _ic1320[206]);
}
return default;
}, 1, "botSteer", false);
hits_683 = Fn((V _self1331, int _argc1332, V _a1334, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
MC[] _mc1347 = _mc;
IC[] _ic1344 = _ic;
V L_1338 = default;
if (_self1331.IsNullish) _self1331 = GlobalV;
L_1338 = GetK(LOOK_65, look_587);
{
foreach (V _k1339 in new JsIter(alive_640)) {
V q_1340 = default;
q_1340 = _k1339;
Tup p_1341 = default;
V hard_1342 = default;
double dv_1343 = 0;
if (Truthy(((GetC(q_1340, "hit", ref _ic1344[207]) is var _t1345 && Truthy(_t1345) ? _t1345 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1340, "s", ref _ic1344[208])) - ToNum(GetC(st_674, "s", ref _ic1344[209])))))), Add(GetC(q_1340, "hs", ref _ic1344[210]), ((V)(10D)))) ? V.True : V.False)) is var _t1346 && Truthy(_t1346) ? _t1346 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1340, "l", ref _ic1344[211])) - ToNum(GetC(st_674, "l", ref _ic1344[212])))))), Add(GetC(q_1340, "hw", ref _ic1344[213]), ((V)(RW_44)))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_674, "ha", ref _ic1344[214]), (ToNum(GetC(q_1340, "hh", ref _ic1344[215])) - 2D)) && !SEqS(GetC(q_1340, "k", ref _ic1344[216]), "ramp"))) {
continue;
}
p_1341 = CallT(scr_675, V.Undef, GetC(st_674, "s", ref _ic1344[217]), GetC(st_674, "l", ref _ic1344[218]), GetC(st_674, "h", ref _ic1344[219]));
if (SEqS(GetC(q_1340, "k", ref _ic1344[220]), "ramp")) {
if (LtN(GetC(st_674, "ha", ref _ic1344[221]), 8D)) {
SetC(q_1340, "hit", ((V)(1D)), ref _ic1344[222]);
SetC(st_674, "vh", ((V)(370D)), ref _ic1344[223]);
SetC(st_674, "ha", ((V)(Max(ToNum(GetC(st_674, "ha", ref _ic1344[224])), 1D))), ref _ic1344[225]);
InvokeC(SFX_21, "boing", ref _mc1347[97]);
InvokeC(ctx_582, "toast", ref _mc1347[98], ((V)("Hop!")), p_1341.Get(0), ((V)((ToNum(p_1341.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1340, "hit", ((V)(1D)), ref _ic1344[226]);
if ((SEqS(GetC(q_1340, "k", ref _ic1344[227]), "boost") || SEqS(GetC(q_1340, "k", ref _ic1344[228]), "gold"))) {
double dv_1348 = 0;
dv_1348 = (((SEqS(GetC(q_1340, "k", ref _ic1344[229]), "gold") ? 26D : 15D) * ToNum(GetC(L_1338, "boost", ref _ic1344[230]))) * (1D - (ToNum(GetC(st_674, "v", ref _ic1344[231])) / 240D)));
OpSetC(st_674, "v", 0, ((V)(dv_1348)), ref _ic1344[232]);
SetC(st_674, "boostT", ((V)(0.7)), ref _ic1344[233]);
SetC(st_674, "punch", ((V)(1D)), ref _ic1344[234]);
IncM(st_674, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1347[99]);
if (SEqS(GetC(q_1340, "k", ref _ic1344[235]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1347[100]);
}
InvokeC(ctx_582, "toast", ref _mc1347[101], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1340, "k", ref _ic1344[236]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1348)).End())), Add(p_1341.Get(0), ((V)(20D))), ((V)((ToNum(p_1341.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1340, "k", ref _ic1344[237]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_582, "burst", p_1341.Get(0), ((V)((ToNum(p_1341.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1340, "k", ref _ic1344[238]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[36], _ln[36], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1340, "el", ref _ic1344[239]))) {
SetC(GetC(GetC(q_1340, "el", ref _ic1344[240]), "style", ref _ic1344[241]), "opacity", ((V)(0.45)), ref _ic1344[242]);
}
continue;
}
if (SEqS(GetC(q_1340, "k", ref _ic1344[243]), "mud")) {
SetC(st_674, "mud", ((V)(0.55)), ref _ic1344[244]);
IncM(st_674, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1347[102]);
InvokeC(ctx_582, "toast", ref _mc1347[103], ((V)("Mud!")), Add(p_1341.Get(0), ((V)(20D))), ((V)((ToNum(p_1341.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_582, "burst", p_1341.Get(0), ((V)((ToNum(p_1341.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[37], _ln[37], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1342 = (SEqS(GetC(q_1340, "k", ref _ic1344[245]), "hard") ? V.True : V.False);
dv_1343 = ((Truthy(hard_1342) ? (9D + (0.25 * (ToNum(GetC(st_674, "v", ref _ic1344[246])) - VB_38))) : (5D + (0.12 * (ToNum(GetC(st_674, "v", ref _ic1344[247])) - VB_38)))) * ToNum(GetC(L_1338, "hit", ref _ic1344[248])));
SetC(st_674, "v", ((V)(Max((VB_38 * (Truthy(hard_1342) ? 0.7 : 0.85)), (ToNum(GetC(st_674, "v", ref _ic1344[249])) - dv_1343)))), ref _ic1344[250]);
SetC(st_674, "stun", ((V)((Truthy(hard_1342) ? 0.6 : 0.35))), ref _ic1344[251]);
IncM(st_674, "bonks", 1D, false);
SetC(st_674, "shake", ((V)((Truthy(hard_1342) ? 7D : 3.5))), ref _ic1344[252]);
SetC(st_674, "lv", Add((GetC(st_674, "lv", ref _ic1344[253]) is var _t1349 && Truthy(_t1349) ? _t1349 : ((V)(0D))), ((V)((Gt(GetC(st_674, "l", ref _ic1344[254]), GetC(q_1340, "l", ref _ic1344[255])) ? 2.4 : (-2.4))))), ref _ic1344[256]);
if (Truthy(hard_1342)) {
InvokeC(SFX_21, "thud", ref _mc1347[104]);
InvokeC(me_662, "play", ref _mc1347[105], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1344[259]), V.Undef, Fn((V _arrowThis1366, int _argc1360, V _a1362, V _a1363, V _a1364, V _a1365, V[] _rest1361) => {
MC[] _mc1368 = _mc;
IC[] _ic1367 = _ic;
return ((SEqS(GetC(st_674, "phase", ref _ic1367[258]), "ride") ? V.True : V.False) is var _t1369 && !Truthy(_t1369) ? _t1369 : InvokeC(me_662, "play", ref _mc1368[107], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1347[108]);
}
InvokeC(ctx_582, "toast", ref _mc1347[109], ((V)(JsStrBuf.Begin().S((Truthy(hard_1342) ? "Bonk! -" : "Oof! -")).N(Round(dv_1343)).End())), Add(p_1341.Get(0), ((V)(20D))), ((V)((ToNum(p_1341.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_582, "burst", p_1341.Get(0), ((V)((ToNum(p_1341.Get(1)) - 30D))), ((V)((Truthy(hard_1342) ? "star" : "dust"))), ((V)((Truthy(hard_1342) ? 8D : 9D))), Lit(ref _sh[38], _ln[38], ((V)(110D)), (SEqS(GetC(q_1340, "t", ref _ic1344[262]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1340, "t", ref _ic1344[261]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1340, "t", ref _ic1344[260]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1340, "el", ref _ic1344[263]) is var _t1370 && !Truthy(_t1370) ? _t1370 : (!SEqS(GetC(q_1340, "t", ref _ic1344[264]), "rock") ? V.True : V.False)) is var _t1371 && !Truthy(_t1371) ? _t1371 : (!SEqS(GetC(q_1340, "t", ref _ic1344[265]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1340, "el", ref _ic1344[266]), "classList", ref _ic1344[267]), "add", ref _mc1347[110], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_684 = Fn((V _self1372, int _argc1373, V _a1375, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
MC[] _mc1383 = _mc;
IC[] _ic1382 = _ic;
double vs_1379 = 0;
Tup p_1380 = default;
Tup tr_1381 = default;
if (_self1372.IsNullish) _self1372 = GlobalV;
SetC(st_674, "phase", ((V)("fly")), ref _ic1382[268]);
SetC(st_674, "lipV", GetC(st_674, "v", ref _ic1382[269]), ref _ic1382[270]);
SetC(st_674, "tf", tNow_668, ref _ic1382[271]);
vs_1379 = (ToNum(GetC(st_674, "v", ref _ic1382[272])) * KV_40);
SetC(st_674, "vs", ((V)((vs_1379 * 0.45))), ref _ic1382[273]);
SetC(st_674, "vh", ((V)((360D + (0.35 * vs_1379)))), ref _ic1382[274]);
SetC(st_674, "h", Call(HS_61, V.Undef, ((V)(LEN_46))), ref _ic1382[275]);
InvokeC(SFX_21, "boing", ref _mc1383[111]);
InvokeC(SFX_21, "whoosh", ref _mc1383[112]);
p_1380 = CallT(scr_675, V.Undef, GetC(st_674, "s", ref _ic1382[276]), GetC(st_674, "l", ref _ic1382[277]), GetC(st_674, "h", ref _ic1382[278]));
Invoke(ctx_582, "burst", p_1380.Get(0), p_1380.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[39], _ln[39], ((V)(170D))));
tr_1381 = CallT(tierOf_63, V.Undef, GetC(st_674, "v", ref _ic1382[279]));
Invoke(ctx_582, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_674, "v", ref _ic1382[280])))).S(" km/h!").End())), ((V)((ToNum(W_585) / 2D))), ((V)(96D)), tr_1381.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_674, "v", ref _ic1382[281]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1382[284]), V.Undef, Fn((V _arrowThis1400, int _argc1394, V _a1396, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
MC[] _mc1402 = _mc;
IC[] _ic1401 = _ic;
return ((SEqS(GetC(st_674, "phase", ref _ic1401[283]), "fly") ? V.True : V.False) is var _t1403 && !Truthy(_t1403) ? _t1403 : InvokeC(ctx_582, "toast", ref _mc1402[114], ((V)("Wheee!")), ((V)((ToNum(W_585) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_669 = InvokeC(InvokeC(ctx_582, "opponent", ref _mc1383[117], ((V)(4D))), "map", ref _mc1383[118], Fn((V _arrowThis1412, int _argc1404, V key_1410, V i_1411, V _a1408, V _a1409, V[] _rest1405) => {
MC[] _mc1414 = _mc;
V c_1413 = default;
c_1413 = InvokeC(ctx_582, "creature", ref _mc1414[115], key_1410, Lit(ref _sh[40], _ln[40], ((V)((SEqN(i_1411, 1D) ? (-20D) : (SEqN(i_1411, 2D) ? 20D : 0D))))));
InvokeC(c_1413, "hide", ref _mc1414[116], (true ? V.True : V.False));
return Lit(ref _sh[41], _ln[41], c_1413, key_1410);
return default;
}, 2, "", true));
Call(windSet_660, V.Undef, GetC(st_674, "v", ref _ic1382[285]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_685 = Fn((V _self1415, int _argc1416, V _a1418, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
MC[] _mc1425 = _mc;
IC[] _ic1424 = _ic;
V t0_1422 = default;
V fade_1423 = default;
if (_self1415.IsNullish) _self1415 = GlobalV;
SetC(st_674, "tr", ((V)(1D)), ref _ic1424[286]);
t0_1422 = InvokeC(GV("performance", ref _ic1424[287]), "now", ref _mc1425[119]);
InvokeC(SFX_21, "whoosh", ref _mc1425[120]);
fade_1423 = Fn((V _arrowThis1432, int _argc1426, V _a1428, V _a1429, V _a1430, V _a1431, V[] _rest1427) => {
MC[] _mc1437 = _mc;
IC[] _ic1436 = _ic;
double u_1433 = 0;
V t1_1434 = default;
V @out_1435 = default;
u_1433 = ((ToNum(InvokeC(GV("performance", ref _ic1436[288]), "now", ref _mc1437[121])) - ToNum(t0_1422)) / 160D);
InvokeC(flash_657, "setAttribute", ref _mc1437[122], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1433)))));
if ((u_1433 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1436[289]), V.Undef, fade_1423);
}
InvokeC(Arr(slideBg_588, wL_589, skyR_593, wB_594, wF_603, speedL_611, hud_612), "forEach", ref _mc1437[123], Fn((V _arrowThis1445, int _argc1438, V e_1444, V _a1441, V _a1442, V _a1443, V[] _rest1439) => {
IC[] _ic1446 = _ic;
return SetC(GetC(e_1444, "style", ref _ic1446[290]), "display", ((V)("none")), ref _ic1446[291]);
}, 1, "", true));
SetC(stands_614, "length", ((V)(0D)), ref _ic1436[292]);
SetC(GetC(scB_602, "style", ref _ic1436[293]), "display", ((V)("")), ref _ic1436[294]);
SetC(GetC(scF_610, "style", ref _ic1436[295]), "display", ((V)("")), ref _ic1436[296]);
Call(windOff_661, V.Undef);
if ((Round(ToNum(GetC(st_674, "lipV", ref _ic1436[297]))) >= 90D)) {
dive_671 = Call(diveScene_690, V.Undef);
SetC(st_674, "phase", ((V)("dive")), ref _ic1436[298]);
} else {
pool_670 = Call(poolScene_691, V.Undef);
SetC(st_674, "phase", ((V)("pool")), ref _ic1436[299]);
}
t1_1434 = InvokeC(GV("performance", ref _ic1436[300]), "now", ref _mc1437[124]);
@out_1435 = Fn((V _arrowThis1453, int _argc1447, V _a1449, V _a1450, V _a1451, V _a1452, V[] _rest1448) => {
MC[] _mc1456 = _mc;
IC[] _ic1455 = _ic;
double v_1454 = 0;
v_1454 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1455[301]), "now", ref _mc1456[125])) - ToNum(t1_1434)) / 320D));
InvokeC(flash_657, "setAttribute", ref _mc1456[126], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1454)))));
if ((v_1454 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1455[302]), V.Undef, @out_1435);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1436[303]), V.Undef, @out_1435);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1424[304]), V.Undef, fade_1423);
return default;
}, 0, "transition", false);
beep_689 = Fn((V _self1457, int _argc1458, V f0_1464, V f1_1465, V dur_1466, V vol_1467, V[] _rest1459) => {
MC[] _mc1478 = _mc;
IC[] _ic1476 = _ic;
V a_1471 = default;
V t_1472 = default;
V o_1473 = default;
V g_1474 = default;
V type_1468 = default;
V delay_1469 = default;
V nm_1470 = default;
if (_self1457.IsNullish) _self1457 = GlobalV;
type_1468 = (_argc1458 > 4 ? _rest1459[0] : V.Undef);
delay_1469 = (_argc1458 > 5 ? _rest1459[1] : V.Undef);
nm_1470 = (_argc1458 > 6 ? _rest1459[2] : V.Undef);
if (Truthy(NOAC_687)) {
if (Truthy((nm_1470 is var _t1475 && !Truthy(_t1475) ? _t1475 : GetK(SFX_21, nm_1470)))) {
InvokeK(SFX_21, nm_1470);
}
return default;
}
a_1471 = Call(snd_688, V.Undef);
if (!(Truthy(a_1471))) {
return default;
}
t_1472 = Add(GetC(a_1471, "currentTime", ref _ic1476[305]), (delay_1469 is var _t1477 && Truthy(_t1477) ? _t1477 : ((V)(0D))));
o_1473 = InvokeC(a_1471, "createOscillator", ref _mc1478[127]);
g_1474 = InvokeC(a_1471, "createGain", ref _mc1478[128]);
SetC(o_1473, "type", (type_1468 is var _t1479 && Truthy(_t1479) ? _t1479 : ((V)("sine"))), ref _ic1476[306]);
InvokeC(GetC(o_1473, "frequency", ref _ic1476[307]), "setValueAtTime", ref _mc1478[129], f0_1464, t_1472);
InvokeC(GetC(o_1473, "frequency", ref _ic1476[308]), "exponentialRampToValueAtTime", ref _mc1478[130], f1_1465, Add(t_1472, dur_1466));
InvokeC(GetC(g_1474, "gain", ref _ic1476[309]), "setValueAtTime", ref _mc1478[131], ((V)(0.0001)), t_1472);
InvokeC(GetC(g_1474, "gain", ref _ic1476[310]), "exponentialRampToValueAtTime", ref _mc1478[132], vol_1467, Add(t_1472, ((V)(Min(0.06, (ToNum(dur_1466) / 4D))))));
InvokeC(GetC(g_1474, "gain", ref _ic1476[311]), "setValueAtTime", ref _mc1478[133], vol_1467, Add(t_1472, ((V)((ToNum(dur_1466) * 0.8)))));
InvokeC(GetC(g_1474, "gain", ref _ic1476[312]), "exponentialRampToValueAtTime", ref _mc1478[134], ((V)(0.0001)), Add(t_1472, dur_1466));
InvokeC(o_1473, "connect", ref _mc1478[135], g_1474);
InvokeC(g_1474, "connect", ref _mc1478[136], GetC(a_1471, "destination", ref _ic1476[313]));
InvokeC(o_1473, "start", ref _mc1478[137], t_1472);
InvokeC(o_1473, "stop", ref _mc1478[138], Add(Add(t_1472, dur_1466), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_690 = Fn((V _self1480, int _argc1481, V _a1483, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
MC[] _mc1527 = _mc;
IC[] _ic1498 = _ic;
V T0_1487 = default;
double DUR_1488 = 0;
V R_1489 = default;
V gB_1490 = default;
V gF_1491 = default;
V done_1492 = default;
V cloud_1493 = default;
V layer_1494 = default;
V far_1495 = default;
V mid_1496 = default;
V near_1497 = default;
if (_self1480.IsNullish) _self1480 = GlobalV;
T0_1487 = tNow_668;
DUR_1488 = 1500D;
R_1489 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1490 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_602);
gF_1491 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
done_1492 = (false ? V.True : V.False);
SetC(GetC(scB_602, "style", ref _ic1498[314]), "display", ((V)("")), ref _ic1498[315]);
SetC(GetC(scF_610, "style", ref _ic1498[316]), "display", ((V)("")), ref _ic1498[317]);
SetC(gB_1490, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"").V(Add(H_586, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1498[318]);
cloud_1493 = Fn((V _arrowThis1507, int _argc1499, V s_1505, V o_1506, V _a1503, V _a1504, V[] _rest1500) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, s_1505)).S(")\" fill=\"#ffffff\" opacity=\"").V(o_1506).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 2, "", true);
layer_1494 = Fn((V _arrowThis1520, int _argc1508, V n_1514, V par_1515, V s0_1516, V s1_1517, V[] _rest1509) => {
MC[] _mc1526 = _mc;
IC[] _ic1525 = _ic;
V L_1521 = default;
V o_1518 = default;
V spd_1519 = default;
o_1518 = (_argc1508 > 4 ? _rest1509[0] : V.Undef);
spd_1519 = (_argc1508 > 5 ? _rest1509[1] : V.Undef);
L_1521 = Arr();
{
double j_1522 = 0;
j_1522 = 0D;
while (true) {
if (!(Lt(((V)(j_1522)), n_1514))) break;
V e_1524 = default;
e_1524 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, par_1515);
SetC(e_1524, "innerHTML", Call(cloud_1493, V.Undef, Add(s0_1516, ((V)((ToNum(Call(R_1489, V.Undef)) * (ToNum(s1_1517) - ToNum(s0_1516)))))), o_1518), ref _ic1525[319]);
PushC(L_1521, ref _mc1526[139], Lit(ref _sh[42], _ln[42], e_1524, ((V)(((ToNum(Add(((V)(j_1522)), Call(R_1489, V.Undef))) / ToNum(n_1514)) * ToNum(W_585)))), ((V)(((ToNum(Call(R_1489, V.Undef)) * ToNum(Add(H_586, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1519) * (0.8 + (ToNum(Call(R_1489, V.Undef)) * 0.4)))))));
j_1522++;
}
}
return L_1521;
return default;
}, 6, "", true);
far_1495 = Call(layer_1494, V.Undef, ((V)(9D)), gB_1490, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1496 = Call(layer_1494, V.Undef, ((V)(5D)), gB_1490, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1497 = Call(layer_1494, V.Undef, ((V)(3D)), gF_1491, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_662, "hide", ref _mc1527[140], (false ? V.True : V.False));
InvokeC(me_662, "yaw", ref _mc1527[141], ((V)(0D)));
InvokeC(me_662, "depth", ref _mc1527[142], ((V)(0D)));
InvokeC(me_662, "play", ref _mc1527[143], ((V)("idle")));
InvokeC(ctx_582, "timer", ref _mc1527[144], ((V)("")));
Call(beep_689, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1528, int _argc1529, V dt_1535, V t_1536, V _a1533, V _a1534, V[] _rest1530) => {
MC[] _mc1560 = _mc;
IC[] _ic1561 = _ic;
double u_1537 = 0;
double q_1538 = 0;
double acc_1539 = 0;
V y_1540 = default;
if (_self1528.IsNullish) _self1528 = GlobalV;
u_1537 = ((ToNum(t_1536) - ToNum(T0_1487)) / DUR_1488);
q_1538 = ((ToNum(t_1536) - ToNum(T0_1487)) / 1000D);
acc_1539 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1537 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1495, mid_1496, near_1497), "forEach", ref _mc1560[147], Fn((V _arrowThis1548, int _argc1541, V L_1547, V _a1544, V _a1545, V _a1546, V[] _rest1542) => {
MC[] _mc1559 = _mc;
return InvokeC(L_1547, "forEach", ref _mc1559[146], Fn((V _arrowThis1556, int _argc1549, V c_1555, V _a1552, V _a1553, V _a1554, V[] _rest1550) => {
MC[] _mc1558 = _mc;
IC[] _ic1557 = _ic;
OpSetC(c_1555, "y", 1, ((V)(((ToNum(GetC(c_1555, "spd", ref _ic1557[320])) * acc_1539) * ToNum(dt_1535)))), ref _ic1557[321]);
if (LtN(GetC(c_1555, "y", ref _ic1557[322]), (-220D))) {
SetC(c_1555, "y", Add(Add(H_586, ((V)(160D))), ((V)((ToNum(Call(R_1489, V.Undef)) * 120D)))), ref _ic1557[323]);
SetC(c_1555, "x", ((V)((ToNum(Call(R_1489, V.Undef)) * ToNum(W_585)))), ref _ic1557[324]);
}
InvokeC(GetC(c_1555, "e", ref _ic1557[327]), "setAttribute", ref _mc1558[145], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1555, "x", ref _ic1557[325]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1555, "y", ref _ic1557[326]))).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1540 = ((u_1537 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_586) * 0.56))), ((V)((1D - Pow((1D - (u_1537 / 0.18)), 2D))))) : ((V)(((u_1537 > 0.8) ? ((ToNum(H_586) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1537 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_586) * 0.6) + 170D))) : ((ToNum(H_586) * 0.56) + (6D * FdLibm.Sin((q_1538 * 9D))))))));
InvokeC(me_662, "set", ref _mc1560[150], ((V)((((ToNum(W_585) / 2D) + (10D * FdLibm.Sin((q_1538 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1561[328]), "random", ref _mc1560[148])) - 0.5) * 3D)))), Add(y_1540, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1561[329]), "random", ref _mc1560[149])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_662, "rot", ref _mc1560[151], ((V)((5D * FdLibm.Sin((q_1538 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_662, "pose", ref _mc1560[152], NewObj(9).Spread(Call(HUP_673, V.Undef, ((V)(q_1538)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1538 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1538 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1538 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1538 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1537 >= 1D) && !(Truthy(done_1492)))) {
V t0_1562 = default;
V fade_1563 = default;
done_1492 = (true ? V.True : V.False);
t0_1562 = InvokeC(GV("performance", ref _ic1561[330]), "now", ref _mc1560[153]);
fade_1563 = Fn((V _arrowThis1570, int _argc1564, V _a1566, V _a1567, V _a1568, V _a1569, V[] _rest1565) => {
MC[] _mc1575 = _mc;
IC[] _ic1574 = _ic;
double w_1571 = 0;
V t1_1572 = default;
V @out_1573 = default;
w_1571 = ((ToNum(InvokeC(GV("performance", ref _ic1574[331]), "now", ref _mc1575[154])) - ToNum(t0_1562)) / 110D);
InvokeC(flash_657, "setAttribute", ref _mc1575[155], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1571)))));
if ((w_1571 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1574[332]), V.Undef, fade_1563);
}
InvokeC(gB_1490, "remove", ref _mc1575[156]);
InvokeC(gF_1491, "remove", ref _mc1575[157]);
InvokeC(me_662, "rot", ref _mc1575[158], ((V)(0D)));
dive_671 = V.Null;
pool_670 = Call(poolScene_691, V.Undef);
SetC(st_674, "phase", ((V)("pool")), ref _ic1574[333]);
t1_1572 = InvokeC(GV("performance", ref _ic1574[334]), "now", ref _mc1575[159]);
@out_1573 = Fn((V _arrowThis1582, int _argc1576, V _a1578, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
MC[] _mc1585 = _mc;
IC[] _ic1584 = _ic;
double v_1583 = 0;
v_1583 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1584[335]), "now", ref _mc1585[160])) - ToNum(t1_1572)) / 280D));
InvokeC(flash_657, "setAttribute", ref _mc1585[161], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1583)))));
if ((v_1583 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1584[336]), V.Undef, @out_1573);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1574[337]), V.Undef, @out_1573);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1561[338]), V.Undef, fade_1563);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_691 = Fn((V _self1586, int _argc1587, V _a1589, V _a1590, V _a1591, V _a1592, V[] _rest1588) => {
MC[] _mc2568 = _mc;
IC[] _ic2541 = _ic;
V k_1593 = default;
V v_1594 = default;
Tup tr_1595 = default;
double pts_1596 = 0;
double PX_1597 = 0;
double PY_1598 = 0;
double RX_1599 = 0;
double RY_1600 = 0;
double TB_1601 = 0;
double IR_1602 = 0;
double WY_1603 = 0;
double LX_1604 = 0;
V ell_1605 = default;
JsStrBuf b_1606 = null;
V R_1607 = default;
V water_1608 = default;
V duck_1609 = default;
V ballS_1610 = default;
V duckG_1611 = default;
V ballG_1612 = default;
V flood_1613 = default;
double YW_1614 = 0;
V splG_1615 = default;
V wc_1616 = default;
V waterF_1617 = default;
V ringG_1618 = default;
V rings_1619 = default;
V front_1620 = default;
V spillG_1621 = default;
JsStrBuf f_1622 = null;
V spots_1623 = default;
double vr_1624 = 0;
double LV_1625 = 0;
V BIG_1626 = default;
double PLAY_1627 = 0;
V T0p_1628 = default;
V noticeAt_1629 = default;
V fallAt_1630 = default;
V hitAt_1631 = default;
V fx_1632 = default;
V pre_1633 = default;
V BIGs_1634 = default;
V hit_1635 = default;
V WO_1636 = default;
V WB_1637 = default;
V WL_1638 = default;
double km_1639 = 0;
double HSTOP_1640 = 0;
double H1_1641 = 0;
double R1_1642 = 0;
double H2_1643 = 0;
double WC_1644 = 0;
double CV_1645 = 0;
V LENS_1646 = default;
double T2_1647 = 0;
double HOLD_1648 = 0;
double T3_1649 = 0;
double POP_1650 = 0;
V Rq_1651 = default;
V ringL_1652 = default;
V backG_1653 = default;
V colG_1654 = default;
V frontG_1655 = default;
V dropG_1656 = default;
V foam_1657 = default;
V foamPatch_1658 = default;
V srings_1659 = default;
V minis_1660 = default;
V splats_1661 = default;
V drops_1662 = default;
V spawn_1663 = default;
V inPool_1664 = default;
V su_1665 = default;
V land_1666 = default;
V crowns_1667 = default;
V crownUpd_1668 = default;
V colE_1669 = default;
V colC_1670 = default;
V colH_1671 = default;
double headOut_1672 = 0;
V colD_1673 = default;
V colUpd_1674 = default;
V bow_1675 = default;
V splashUpd_1676 = default;
double U0_1677 = 0;
double F0_1678 = 0;
double F1_1679 = 0;
double CR0_1680 = 0;
double CR1_1681 = 0;
double CBR_1682 = 0;
double CH_1683 = 0;
double CD_1684 = 0;
double CTOP_1685 = 0;
V cvId_1686 = default;
V cvG_1687 = default;
V lensG_1688 = default;
V cvClip_1689 = default;
V cvBody_1690 = default;
V cvIn_1691 = default;
V cvLight_1692 = default;
V cvFoam_1693 = default;
V cvEdge_1694 = default;
V cvRim_1695 = default;
V caus_1696 = default;
V bubs_1697 = default;
V strk_1698 = default;
double nB_1699 = 0;
V blg_1700 = default;
V fng_1701 = default;
V hmp_1702 = default;
V fdr_1703 = default;
V cspr_1704 = default;
double nL_1705 = 0;
V eTop_1706 = default;
V lens_1707 = default;
double cvSfx_1708 = 0;
double cvHit_1709 = 0;
V cvB_1710 = default;
V cvUpd_1711 = default;
V plumeP_1712 = default;
V fallP_1713 = default;
V shakeOff_1714 = default;
V laugh_1715 = default;
V shakeG_1716 = default;
V preScene_1717 = default;
V bigScene_1718 = default;
V boom_1719 = default;
if (_self1586.IsNullish) _self1586 = GlobalV;
crownUpd_1668 = Fn((V _self1720, int _argc1721, V c_1727, V w_1728, V _a1725, V _a1726, V[] _rest1722) => {
MC[] _mc1739 = _mc;
IC[] _ic1738 = _ic;
double up_1729 = 0;
V fall_1730 = default;
double hk_1731 = 0;
double rr_1732 = 0;
double ry_1733 = 0;
double tr_1734 = 0;
V P_1735 = default;
V half_1736 = default;
Tup fr_1737 = default;
if (_self1720.IsNullish) _self1720 = GlobalV;
if ((!(Truthy(GetC(c_1727, "on", ref _ic1738[339]))) || LtN(w_1728, 0D))) {
InvokeC(GetC(c_1727, "b", ref _ic1738[340]), "setAttribute", ref _mc1739[162], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1727, "f", ref _ic1738[341]), "setAttribute", ref _mc1739[163], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1727, "hl", ref _ic1738[342]), "setAttribute", ref _mc1739[164], ((V)("d")), ((V)("")));
return default;
}
up_1729 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1728) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1730 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1728) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1731 = (up_1729 * (1D - (ToNum(fall_1730) * ToNum(fall_1730))));
rr_1732 = (ToNum(GetC(c_1727, "R", ref _ic1738[343])) * ((0.45 + (0.55 * up_1729)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1728) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1733 = (rr_1732 * 0.24);
tr_1734 = (2.5 + (3D * km_1639));
P_1735 = FnTup((V _arrowThis1748, int _argc1740, V a_1746, V h_1747, V _a1744, V _a1745, V[] _rest1741) => {
IC[] _ic1752 = _ic;
double x_1749 = 0;
double y_1750 = 0;
double f_1751 = 0;
x_1749 = (FdLibm.Cos(ToNum(a_1746)) * rr_1732);
y_1750 = (FdLibm.Sin(ToNum(a_1746)) * ry_1733);
f_1751 = (1D + ((0.2 * ToNum(h_1747)) / Max(1D, ToNum(GetC(c_1727, "H", ref _ic1752[344])))));
return new Tup(((V)((LX_1604 + (x_1749 * f_1751)))), ((V)(((WY_1603 + (y_1750 * f_1751)) - ToNum(h_1747)))));
return default;
}, 2, "", true);
if ((GeN(w_1728, 0.42) && !(Truthy(GetC(c_1727, "out", ref _ic1738[345]))))) {
SetC(c_1727, "out", ((V)(1D)), ref _ic1738[346]);
{
double i_1753 = 0;
i_1753 = 0D;
while (true) {
if (!((i_1753 < (2D * ToNum(GetC(c_1727, "n", ref _ic1738[347])))))) break;
double a_1755 = 0;
Tup p_1756 = default;
a_1755 = ((i_1753 / (2D * ToNum(GetC(c_1727, "n", ref _ic1738[348])))) * ToNum(TAU_22));
p_1756 = CallT(P_1735, V.Undef, ((V)(a_1755)), ((V)((ToNum(GetC(c_1727, "H", ref _ic1738[349])) * 0.9))));
Call(spawn_1663, V.Undef, p_1756.Get(0), p_1756.Get(1), ((V)(((FdLibm.Cos(a_1755) * (50D + (140D * km_1639))) * (0.6 + (ToNum(Call(Rq_1651, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1639))) * (0.5 + (ToNum(Call(Rq_1651, V.Undef)) * 0.6))))), ((V)((tr_1734 * 1.1))), ((V)(((WY_1603 + ((FdLibm.Sin(a_1755) * ry_1733) * 1.4)) + 6D))));
i_1753 = (i_1753 + 2D);
}
}
}
if ((hk_1731 < 0.02)) {
InvokeC(GetC(c_1727, "b", ref _ic1738[350]), "setAttribute", ref _mc1739[165], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1727, "f", ref _ic1738[351]), "setAttribute", ref _mc1739[166], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1727, "hl", ref _ic1738[352]), "setAttribute", ref _mc1739[167], ((V)("d")), ((V)("")));
return default;
}
half_1736 = FnTup((V _arrowThis1766, int _argc1757, V a0_1763, V a1_1764, V tips_1765, V _a1762, V[] _rest1758) => {
MC[] _mc1779 = _mc;
IC[] _ic1772 = _ic;
V N_1767 = default;
V @base_1768 = default;
V top_1769 = default;
JsStrBuf tipd_1770 = null;
JsStrBuf d_1771 = null;
N_1767 = GetC(c_1727, "n", ref _ic1772[353]);
@base_1768 = Arr();
top_1769 = Arr();
tipd_1770 = JsStrBuf.Local("");
{
double i_1773 = 0;
i_1773 = 0D;
while (true) {
if (!(Le(((V)(i_1773)), N_1767))) break;
V a_1775 = default;
V spike_1776 = default;
double h_1777 = 0;
V p_1778 = default;
a_1775 = Add(a0_1763, ((V)((((ToNum(a1_1764) - ToNum(a0_1763)) * i_1773) / ToNum(N_1767)))));
spike_1776 = (((i_1773 % 2D) == 0D) ? V.True : V.False);
h_1777 = ((ToNum(GetC(c_1727, "H", ref _ic1772[354])) * hk_1731) * (Truthy(spike_1776) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_1773 * 2.7))), GetC(c_1727, "R", ref _ic1772[355]))))))) : 0.5));
PushC(@base_1768, ref _mc1779[168], Call(P_1735, V.Undef, a_1775, ((V)(0D))));
p_1778 = Call(P_1735, V.Undef, a_1775, ((V)(h_1777)));
PushC(top_1769, ref _mc1779[169], p_1778);
if (Truthy((spike_1776 is var _t1780 && !Truthy(_t1780) ? _t1780 : tips_1765))) {
tipd_1770.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_1778, 0), ((V)(tr_1734))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_1778, 1)) - (tr_1734 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1734)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1734)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1734))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1734)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1734)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1734))))).S(" 0");
}
i_1773++;
}
}
d_1771 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_1768, "map", ref _mc1779[170], Fn((V _arrowThis1788, int _argc1781, V p_1787, V _a1784, V _a1785, V _a1786, V[] _rest1782) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1787, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1787, 1))).End()));
}, 1, "", true)), "join", ref _mc1779[171], ((V)("L")))).End());
{
V i_1789 = default;
i_1789 = N_1767;
while (true) {
if (!(GeN(i_1789, 0D))) break;
V p_1791 = default;
p_1791 = GetK(top_1769, i_1789);
if (SEq(i_1789, N_1767)) {
d_1771.S("L").V(Call(r2_20, V.Undef, GetI(p_1791, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1791, 1)));
} else {
V q_1792 = default;
q_1792 = GetK(top_1769, Add(i_1789, ((V)(1D))));
d_1771.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_1791, 0), GetI(q_1792, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_1791, 1)), ToNum(GetI(q_1792, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1791, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1791, 1)));
}
PostInc(ref i_1789, -1D);
}
}
return new Tup(((V)(string.Concat(d_1771.Str, "Z", tipd_1770.Str))), top_1769);
return default;
}, 3, "", true);
InvokeC(GetC(c_1727, "b", ref _ic1738[356]), "setAttribute", ref _mc1739[172], ((V)("d")), CallT(half_1736, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1731 > 0.5) ? V.True : V.False)).Get(0));
fr_1737 = CallT(half_1736, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1731 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1727, "f", ref _ic1738[357]), "setAttribute", ref _mc1739[173], ((V)("d")), fr_1737.Get(0));
InvokeC(GetC(c_1727, "hl", ref _ic1738[359]), "setAttribute", ref _mc1739[177], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1737.Get(1), "slice", ref _mc1739[174], ((V)(2D)), ((V)((-2D)))), "map", ref _mc1739[175], Fn((V _arrowThis1800, int _argc1793, V p_1799, V _a1796, V _a1797, V _a1798, V[] _rest1794) => {
IC[] _ic1801 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1799, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_1799, 1), ((V)(((ToNum(GetC(c_1727, "H", ref _ic1801[358])) * hk_1731) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc1739[176], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1674 = Fn((V _self1802, int _argc1803, V w_1809, V _a1806, V _a1807, V _a1808, V[] _rest1804) => {
MC[] _mc1820 = _mc;
double up_1810 = 0;
V fall_1811 = default;
double wob_1812 = 0;
double h_1813 = 0;
double wb_1814 = 0;
double wn_1815 = 0;
double rh_1816 = 0;
if (_self1802.IsNullish) _self1802 = GlobalV;
if (((H2_1643 <= 0D) || LtN(w_1809, 0D))) {
return default;
}
up_1810 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1809) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1811 = Call(cl_18, V.Undef, ((V)((((ToNum(w_1809) - HOLD_1648) + T2_1647) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_1812 = ((GtN(w_1809, 0.42) && LtN(w_1809, (HOLD_1648 - T2_1647))) ? (FdLibm.Sin((ToNum(w_1809) * 34D)) * 3D) : 0D);
h_1813 = (((H2_1643 * up_1810) * (1D - (ToNum(fall_1811) * ToNum(fall_1811)))) + wob_1812);
if ((GeN(w_1809, (HOLD_1648 - T2_1647)) && !(NumTruthy(headOut_1672)))) {
double rh_1817 = 0;
headOut_1672 = 1D;
rh_1817 = (WC_1644 * 0.7);
Call(spawn_1663, V.Undef, ((V)(LX_1604)), ((V)(((WY_1603 - H2_1643) + rh_1817))), ((V)(((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1639)))), ((V)(rh_1817)), ((V)((WY_1603 + 4D))));
{
double i_1818 = 0;
i_1818 = 0D;
while (true) {
if (!((i_1818 < (6D + (8D * km_1639))))) break;
Call(spawn_1663, V.Undef, ((V)((LX_1604 + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * WC_1644)))), ((V)(((WY_1603 - H2_1643) + rh_1817))), ((V)(((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * (160D + (200D * km_1639))))), ((V)((-(60D + (ToNum(Call(Rq_1651, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1651, V.Undef)) * 3.5)))), ((V)(((WY_1603 - 10D) + (ToNum(Call(Rq_1651, V.Undef)) * 40D)))));
i_1818++;
}
}
}
if ((h_1813 < 4D)) {
InvokeC(colE_1669, "setAttribute", ref _mc1820[178], ((V)("d")), ((V)("")));
InvokeC(colC_1670, "setAttribute", ref _mc1820[179], ((V)("d")), ((V)("")));
InvokeC(colH_1671, "setAttribute", ref _mc1820[180], ((V)("d")), ((V)("")));
return default;
}
wb_1814 = (WC_1644 * (1.1 + (0.7 * ToNum(fall_1811))));
wn_1815 = ((WC_1644 * 0.56) * (1D - (0.25 * ToNum(fall_1811))));
rh_1816 = (NumTruthy(headOut_1672) ? (wn_1815 * 0.95) : (WC_1644 * 0.7));
InvokeC(colE_1669, "setAttribute", ref _mc1820[181], ((V)("d")), Call(colD_1673, V.Undef, ((V)(h_1813)), ((V)(wb_1814)), ((V)(wn_1815)), ((V)(rh_1816)), ((V)(0D))));
InvokeC(colC_1670, "setAttribute", ref _mc1820[182], ((V)("d")), Call(colD_1673, V.Undef, ((V)((h_1813 * 0.92))), ((V)((wb_1814 * 0.4))), ((V)((wn_1815 * 0.38))), ((V)((rh_1816 * 0.42))), ((V)(((-wn_1815) * 0.2)))));
InvokeC(colH_1671, "setAttribute", ref _mc1820[183], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1604 - (wn_1815 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1603 - (h_1813 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1604 - (wn_1815 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1603 - h_1813) + (rh_1816 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1676 = Fn((V _self1821, int _argc1822, V u_1828, V dt_1829, V _a1826, V _a1827, V[] _rest1823) => {
MC[] _mc1833 = _mc;
IC[] _ic1834 = _ic;
double w_1830 = 0;
V fo_1831 = default;
double fs_1832 = 0;
if (_self1821.IsNullish) _self1821 = GlobalV;
w_1830 = (ToNum(u_1828) - HSTOP_1640);
su_1665 = u_1828;
fo_1831 = (LtN(u_1828, HSTOP_1640) ? Call(cl_18, V.Undef, ((V)((ToNum(u_1828) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_1832 = (((0.35 + (0.65 * ToNum(fo_1831))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_1830 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1639)));
InvokeC(foam_1657, "setAttribute", ref _mc1833[184], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1604).S(" ").N((WY_1603 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_1832)))).S(")").End())));
InvokeC(foam_1657, "setAttribute", ref _mc1833[185], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_1831) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1830 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1658, "setAttribute", ref _mc1833[186], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((40D + (60D * km_1639)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1830 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1658, "setAttribute", ref _mc1833[187], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((9D + (12D * km_1639)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1830 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1658, "setAttribute", ref _mc1833[188], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1830 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_1830 > 0D) ? 1D : 0D))))));
if ((w_1830 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_674, "fan", ref _ic1834[360])))) {
double n_1835 = 0;
SetC(st_674, "fan", ((V)(1D)), ref _ic1834[361]);
n_1835 = Round((10D + (40D * km_1639)));
{
double i_1836 = 0;
i_1836 = 0D;
while (true) {
if (!((i_1836 < n_1835))) break;
double a_1838 = 0;
double sp_1839 = 0;
a_1838 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 2.3));
sp_1839 = ((150D + (380D * km_1639)) * (0.4 + (ToNum(Call(Rq_1651, V.Undef)) * 0.8)));
Call(spawn_1663, V.Undef, ((V)((LX_1604 + (FdLibm.Cos(a_1838) * 12D)))), ((V)((WY_1603 - 6D))), ((V)((FdLibm.Cos(a_1838) * sp_1839))), ((V)((FdLibm.Sin(a_1838) * sp_1839))), ((V)((2.5 + (ToNum(Call(Rq_1651, V.Undef)) * (3D + (4D * km_1639)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_1838) * sp_1839)) > 220D) ? ((WY_1603 + 50D) + (ToNum(Call(Rq_1651, V.Undef)) * 90D)) : ((WY_1603 - 12D) + (ToNum(Call(Rq_1651, V.Undef)) * 36D))))));
i_1836++;
}
}
}
InvokeC(crowns_1667, "forEach", ref _mc1833[189], Fn((V _arrowThis1847, int _argc1840, V c_1846, V _a1843, V _a1844, V _a1845, V[] _rest1841) => {
IC[] _ic1848 = _ic;
return Call(crownUpd_1668, V.Undef, c_1846, ((V)(((w_1830 - ToNum(GetC(c_1846, "t0", ref _ic1848[362]))) * ToNum((GetC(c_1846, "sp", ref _ic1848[363]) is var _t1849 && Truthy(_t1849) ? _t1849 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1674, V.Undef, ((V)((w_1830 - T2_1647))));
InvokeC(srings_1659, "forEach", ref _mc1833[194], Fn((V _arrowThis1857, int _argc1850, V r_1856, V _a1853, V _a1854, V _a1855, V[] _rest1851) => {
MC[] _mc1861 = _mc;
IC[] _ic1860 = _ic;
double q_1858 = 0;
double rr_1859 = 0;
q_1858 = (w_1830 - ToNum(GetC(r_1856, "d0", ref _ic1860[364])));
if (((q_1858 < 0D) || (GtN(GetC(r_1856, "d0", ref _ic1860[365]), 0.5) && (H2_1643 <= 0D)))) {
return default;
}
rr_1859 = (14D + ((((RX_1599 - IR_1602) - 24D) * (1D - FdLibm.Exp(((-q_1858) * 2.2)))) * (GtN(GetC(r_1856, "d0", ref _ic1860[366]), 0.5) ? 0.7 : 1D)));
InvokeC(GetC(r_1856, "e", ref _ic1860[367]), "setAttribute", ref _mc1861[190], ((V)("rx")), Call(r2_20, V.Undef, ((V)(rr_1859))));
InvokeC(GetC(r_1856, "e", ref _ic1860[368]), "setAttribute", ref _mc1861[191], ((V)("ry")), Call(r2_20, V.Undef, ((V)((rr_1859 * 0.2)))));
InvokeC(GetC(r_1856, "e", ref _ic1860[369]), "setAttribute", ref _mc1861[192], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_1858 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(GetC(r_1856, "e", ref _ic1860[370]), "setAttribute", ref _mc1861[193], ((V)("stroke-width")), Call(r2_20, V.Undef, ((V)((3.5 - (2D * ToNum(Call(cl_18, V.Undef, ((V)((q_1858 / 1.5))), ((V)(0D)), ((V)(1D))))))))));
return default;
}, 1, "", true));
{
foreach (V _k1862 in new JsIter(drops_1662)) {
V q_1863 = default;
q_1863 = _k1862;
double sp_1864 = 0;
double sx_1865 = 0;
if (!(Truthy(GetC(q_1863, "on", ref _ic1834[371])))) {
continue;
}
OpSetC(q_1863, "vy", 0, ((V)((900D * ToNum(dt_1829)))), ref _ic1834[372]);
OpSetC(q_1863, "x", 0, ((V)((ToNum(GetC(q_1863, "vx", ref _ic1834[373])) * ToNum(dt_1829)))), ref _ic1834[374]);
OpSetC(q_1863, "y", 0, ((V)((ToNum(GetC(q_1863, "vy", ref _ic1834[375])) * ToNum(dt_1829)))), ref _ic1834[376]);
if ((GtN(GetC(q_1863, "vy", ref _ic1834[377]), 0D) && Ge(GetC(q_1863, "y", ref _ic1834[378]), GetC(q_1863, "ly", ref _ic1834[379])))) {
SetC(q_1863, "on", ((V)(0D)), ref _ic1834[380]);
SetC(GetC(GetC(q_1863, "g", ref _ic1834[381]), "style", ref _ic1834[382]), "display", ((V)("none")), ref _ic1834[383]);
if (!(Truthy(GetC(q_1863, "ns", ref _ic1834[384])))) {
Call(land_1666, V.Undef, GetC(q_1863, "x", ref _ic1834[385]), GetC(q_1863, "ly", ref _ic1834[386]));
}
continue;
}
sp_1864 = Hypot(ToNum(GetC(q_1863, "vx", ref _ic1834[387])), ToNum(GetC(q_1863, "vy", ref _ic1834[388])));
sx_1865 = (1D + Min(0.7, (sp_1864 / 1000D)));
InvokeC(GetC(q_1863, "g", ref _ic1834[393]), "setAttribute", ref _mc1833[195], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1863, "x", ref _ic1834[389]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_1863, "y", ref _ic1834[390]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_1863, "vy", ref _ic1834[391])), ToNum(GetC(q_1863, "vx", ref _ic1834[392]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_1865)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_1865))))).S(")").End())));
}
}
InvokeC(minis_1660, "forEach", ref _mc1833[202], Fn((V _arrowThis1873, int _argc1866, V o_1872, V _a1869, V _a1870, V _a1871, V[] _rest1867) => {
MC[] _mc1876 = _mc;
IC[] _ic1875 = _ic;
double q_1874 = 0;
q_1874 = (ToNum(su_1665) - ToNum(GetC(o_1872, "t0", ref _ic1875[394])));
if ((q_1874 > 0.6)) {
if ((q_1874 < 0.7)) {
InvokeC(GetC(o_1872, "e", ref _ic1875[395]), "setAttribute", ref _mc1876[196], ((V)("opacity")), ((V)(0D)));
}
return default;
}
InvokeC(GetC(o_1872, "e", ref _ic1875[397]), "setAttribute", ref _mc1876[197], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1872, "x", ref _ic1875[396])));
InvokeC(GetC(o_1872, "e", ref _ic1875[399]), "setAttribute", ref _mc1876[198], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1872, "y", ref _ic1875[398])));
InvokeC(GetC(o_1872, "e", ref _ic1875[400]), "setAttribute", ref _mc1876[199], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + ((20D * q_1874) / 0.6))))));
InvokeC(GetC(o_1872, "e", ref _ic1875[401]), "setAttribute", ref _mc1876[200], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((3D + ((20D * q_1874) / 0.6)) * 0.28)))));
InvokeC(GetC(o_1872, "e", ref _ic1875[402]), "setAttribute", ref _mc1876[201], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_1874 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1661, "forEach", ref _mc1833[209], Fn((V _arrowThis1884, int _argc1877, V o_1883, V _a1880, V _a1881, V _a1882, V[] _rest1878) => {
MC[] _mc1888 = _mc;
IC[] _ic1887 = _ic;
double q_1885 = 0;
V g_1886 = default;
q_1885 = (ToNum(su_1665) - ToNum(GetC(o_1883, "t0", ref _ic1887[403])));
if ((q_1885 > 1.2)) {
if ((q_1885 < 1.3)) {
InvokeC(GetC(o_1883, "e", ref _ic1887[404]), "setAttribute", ref _mc1888[203], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_1886 = Call(cl_18, V.Undef, ((V)((q_1885 / 0.08))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(o_1883, "e", ref _ic1887[406]), "setAttribute", ref _mc1888[204], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1883, "x", ref _ic1887[405])));
InvokeC(GetC(o_1883, "e", ref _ic1887[408]), "setAttribute", ref _mc1888[205], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1883, "y", ref _ic1887[407])));
InvokeC(GetC(o_1883, "e", ref _ic1887[409]), "setAttribute", ref _mc1888[206], ((V)("rx")), Call(r2_20, V.Undef, ((V)((9D * ToNum(g_1886))))));
InvokeC(GetC(o_1883, "e", ref _ic1887[410]), "setAttribute", ref _mc1888[207], ((V)("ry")), Call(r2_20, V.Undef, ((V)((3D * ToNum(g_1886))))));
InvokeC(GetC(o_1883, "e", ref _ic1887[411]), "setAttribute", ref _mc1888[208], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_1885 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1711, V.Undef, ((V)(w_1830)), dt_1829);
if (Truthy(bow_1675)) {
InvokeC(bow_1675, "setAttribute", ref _mc1833[210], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_1830 - ((CV_1645 >= 1D) ? CD_1684 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1711 = Fn((V _self1889, int _argc1890, V w_1896, V dt_1897, V _a1894, V _a1895, V[] _rest1891) => {
MC[] _mc1908 = _mc;
IC[] _ic1907 = _ic;
double tau_1898 = 0;
V body_1899 = default;
V edge_1900 = default;
V rim_1901 = default;
if (_self1889.IsNullish) _self1889 = GlobalV;
{
foreach (V _k1902 in new JsIter(lens_1707)) {
V q_1903 = default;
q_1903 = _k1902;
double tau_1904 = 0;
double s_1905 = 0;
double sc_1906 = 0;
tau_1904 = (ToNum(w_1896) - ToNum(GetC(q_1903, "ta", ref _ic1907[412])));
if ((tau_1904 < 0D)) {
continue;
}
if (Gt(((V)(tau_1904)), GetC(q_1903, "life", ref _ic1907[413]))) {
if (!(Truthy(GetC(q_1903, "gone", ref _ic1907[414])))) {
SetC(q_1903, "gone", ((V)(1D)), ref _ic1907[415]);
InvokeC(GetC(q_1903, "g", ref _ic1907[416]), "setAttribute", ref _mc1908[211], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_1905 = ((ToNum(GetC(q_1903, "v0", ref _ic1907[417])) * tau_1904) + (((0.5 * ToNum(GetC(q_1903, "a", ref _ic1907[418]))) * tau_1904) * tau_1904));
sc_1906 = ((tau_1904 < 0.08) ? (1.25 - ((0.25 * tau_1904) / 0.08)) : 1D);
InvokeC(GetC(q_1903, "g", ref _ic1907[422]), "setAttribute", ref _mc1908[212], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_1903, "x", ref _ic1907[419]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_1904 * 5D))), GetC(q_1903, "ph", ref _ic1907[420])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_1903, "y0", ref _ic1907[421]), ((V)(s_1905))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_1906)))).S(")").End())));
InvokeC(GetC(q_1903, "g", ref _ic1907[424]), "setAttribute", ref _mc1908[213], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_1903, "life", ref _ic1907[423])) - tau_1904) / 0.35))), ((V)(0D)), ((V)(1D)))));
InvokeC(GetC(q_1903, "tr", ref _ic1907[425]), "setAttribute", ref _mc1908[214], ((V)("d")), ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, ((V)((-Min(s_1905, 90D)))))).S("L0 0").End())));
}
}
if ((CV_1645 <= 0D)) {
return default;
}
if ((LtN(w_1896, CR0_1680) || GtN(w_1896, (CD_1684 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1687, "style", ref _ic1907[426]), "display", ref _ic1907[427]), "none")) {
SetC(GetC(cvG_1687, "style", ref _ic1907[428]), "display", ((V)("none")), ref _ic1907[429]);
}
return default;
}
SetC(GetC(cvG_1687, "style", ref _ic1907[430]), "display", ((V)("")), ref _ic1907[431]);
if (!(NumTruthy(cvSfx_1708))) {
cvSfx_1708 = 1D;
InvokeC(SFX_21, "splash", ref _mc1908[215]);
}
if (((!(NumTruthy(cvHit_1709)) && GeN(w_1896, CR1_1681)) && (CV_1645 > 0D))) {
cvHit_1709 = 1D;
InvokeC(SFX_21, "splash", ref _mc1908[216]);
}
tau_1898 = (ToNum(w_1896) - U0_1677);
body_1899 = ((V)(""));
edge_1900 = ((V)(""));
rim_1901 = ((V)(""));
if (LtN(w_1896, F0_1678)) {
V xt_1909 = default;
V xb_1910 = default;
double yT_1911 = 0;
double yB_1912 = 0;
double wb0_1913 = 0;
double wb_1914 = 0;
double wt_1915 = 0;
xt_1909 = Call(cl_18, V.Undef, ((V)((tau_1898 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_1910 = Call(cl_18, V.Undef, ((V)(((tau_1898 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_1911 = (WY_1603 - (((WY_1603 + (0.6 * ToNum(H_586))) * ToNum(xt_1909)) * (1.6 - (0.6 * ToNum(xt_1909)))));
yB_1912 = (WY_1603 - (((WY_1603 + (0.25 * ToNum(H_586))) * ToNum(xb_1910)) * (1.4 - (0.4 * ToNum(xb_1910)))));
wb0_1913 = (((CV_1645 >= 1D) ? 150D : 105D) * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_1898 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_1914 = (wb0_1913 * (1D - (0.55 * ToNum(xb_1910))));
wt_1915 = (wb0_1913 * (1.15 + (((CV_1645 >= 1D) ? 1.9 : 0.8) * ToNum(xt_1909))));
if ((((yB_1912 + 50D) > 0D) && ((yB_1912 - yT_1911) > 2D))) {
V P_1916 = default;
P_1916 = Call(plumeP_1712, V.Undef, ((V)(yT_1911)), ((V)(yB_1912)), ((V)(wb_1914)), ((V)(wt_1915)), w_1896, (LeN(xb_1910, 0D) ? V.True : V.False));
body_1899 = (edge_1900 = GetI(P_1916, 0));
InvokeC(cvFoam_1693, "setAttribute", ref _mc1908[217], ((V)("d")), GetI(P_1916, 1));
InvokeC(cvLight_1692, "setAttribute", ref _mc1908[218], ((V)("d")), GetI(Call(plumeP_1712, V.Undef, ((V)((yT_1911 + (0.14 * (yB_1912 - yT_1911))))), ((V)(yB_1912)), ((V)((wb_1914 * 0.5))), ((V)((wt_1915 * 0.58))), Add(w_1896, ((V)(1.7))), (LeN(xb_1910, 0D) ? V.True : V.False)), 0));
Object_assign(cvB_1710, Lit(ref _sh[43], _ln[43], ((V)(wt_1915)), ((V)(yT_1911))));
} else {
InvokeC(cvFoam_1693, "setAttribute", ref _mc1908[219], ((V)("d")), ((V)("")));
InvokeC(cvLight_1692, "setAttribute", ref _mc1908[220], ((V)("d")), ((V)("")));
SetC(cvB_1710, "top", ((V)((-999D))), ref _ic1907[432]);
}
} else {
V full_1917 = default;
V q_1918 = default;
V qd_1919 = default;
V yT_1920 = default;
V yB_1921 = default;
V F_1922 = default;
InvokeC(cvFoam_1693, "setAttribute", ref _mc1908[221], ((V)("d")), ((V)("")));
InvokeC(cvLight_1692, "setAttribute", ref _mc1908[222], ((V)("d")), ((V)("")));
SetC(cvB_1710, "top", ((V)((-999D))), ref _ic1907[433]);
full_1917 = ((CV_1645 >= 1D) ? V.True : V.False);
q_1918 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1896) - F0_1678) / (F1_1679 - F0_1678)))), ((V)(0D)), ((V)(1D)));
qd_1919 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1896) - CH_1683) / (CD_1684 - CH_1683)))), ((V)(0D)), ((V)(1D)));
yT_1920 = V.Undef;
yB_1921 = V.Undef;
if (Truthy(full_1917)) {
yB_1921 = (LtN(w_1896, F1_1679) ? ((V)(((-70D) + (ToNum(Add(H_586, ((V)(140D)))) * ((0.35 * ToNum(q_1918)) + ((0.65 * ToNum(q_1918)) * ToNum(q_1918))))))) : Add(H_586, ((V)(200D))));
yT_1920 = (LtN(w_1896, CH_1683) ? ((V)((-400D))) : Call(lerp_19, V.Undef, ((V)(CTOP_1685)), Add(H_586, ((V)(110D))), ((V)((ToNum(qd_1919) * ToNum(qd_1919))))));
} else {
double hb_1923 = 0;
double ys_1924 = 0;
hb_1923 = (0.75 * ToNum(H_586));
ys_1924 = (0.52 * ToNum(H_586));
yB_1921 = ((V)((LtN(w_1896, CH_1683) ? (((-70D) + ((ys_1924 + 70D) * ((0.35 * ToNum(q_1918)) + ((0.65 * ToNum(q_1918)) * ToNum(q_1918))))) + (GtN(w_1896, F1_1679) ? ((8D * FdLibm.Sin(((ToNum(w_1896) - F1_1679) * 30D))) * FdLibm.Exp(((-(ToNum(w_1896) - F1_1679)) * 12D))) : 0D)) : (ys_1924 + (((((ToNum(H_586) - ys_1924) + hb_1923) + 110D) * ToNum(qd_1919)) * ToNum(qd_1919))))));
yT_1920 = ((V)((ToNum(yB_1921) - hb_1923)));
}
F_1922 = Call(fallP_1713, V.Undef, ((V)((-40D))), Add(W_585, ((V)(40D))), yT_1920, yB_1921, w_1896);
body_1899 = GetC(F_1922, "body", ref _ic1907[434]);
edge_1900 = Add(GetC(F_1922, "bot", ref _ic1907[435]), GetC(F_1922, "top", ref _ic1907[436]));
rim_1901 = Add(GetC(F_1922, "botIn", ref _ic1907[437]), GetC(F_1922, "topIn", ref _ic1907[438]));
}
InvokeC(fdr_1703, "forEach", ref _mc1908[224], Fn((V _arrowThis1932, int _argc1925, V q_1931, V _a1928, V _a1929, V _a1930, V[] _rest1926) => {
MC[] _mc1936 = _mc;
IC[] _ic1935 = _ic;
double ta_1933 = 0;
double y_1934 = 0;
ta_1933 = (ToNum(w_1896) - ToNum(GetC(q_1931, "t0", ref _ic1935[439])));
if (((ta_1933 < 0D) || GtN(w_1896, (F1_1679 + 0.02)))) {
if (Truthy(GetC(q_1931, "on", ref _ic1935[440]))) {
SetC(q_1931, "on", ((V)(0D)), ref _ic1935[441]);
SetC(GetC(GetC(q_1931, "g", ref _ic1935[442]), "style", ref _ic1935[443]), "display", ((V)("none")), ref _ic1935[444]);
}
return default;
}
y_1934 = (((-20D) + (ToNum(GetC(q_1931, "v", ref _ic1935[445])) * ta_1933)) + ((700D * ta_1933) * ta_1933));
if (Gt(((V)(y_1934)), Add(H_586, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_1931, "on", ref _ic1935[446])))) {
SetC(q_1931, "on", ((V)(1D)), ref _ic1935[447]);
SetC(GetC(GetC(q_1931, "g", ref _ic1935[448]), "style", ref _ic1935[449]), "display", ((V)("")), ref _ic1935[450]);
}
InvokeC(GetC(q_1931, "g", ref _ic1935[452]), "setAttribute", ref _mc1936[223], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1931, "x", ref _ic1935[451]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1934)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_1933 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
InvokeC(cvBody_1690, "setAttribute", ref _mc1908[225], ((V)("d")), body_1899);
InvokeC(cvClip_1689, "setAttribute", ref _mc1908[226], ((V)("d")), body_1899);
InvokeC(cvEdge_1694, "setAttribute", ref _mc1908[227], ((V)("d")), edge_1900);
InvokeC(cvRim_1695, "setAttribute", ref _mc1908[228], ((V)("d")), rim_1901);
InvokeC(caus_1696, "forEach", ref _mc1908[231], Fn((V _arrowThis1944, int _argc1937, V c_1943, V _a1940, V _a1941, V _a1942, V[] _rest1938) => {
MC[] _mc1946 = _mc;
IC[] _ic1945 = _ic;
OpSetC(c_1943, "x", 0, ((V)((ToNum(GetC(c_1943, "vx", ref _ic1945[453])) * ToNum(dt_1897)))), ref _ic1945[454]);
if (LtN(GetC(c_1943, "x", ref _ic1945[455]), (-120D))) {
OpSetC(c_1943, "x", 0, Add(W_585, ((V)(240D))), ref _ic1945[456]);
}
if (Gt(GetC(c_1943, "x", ref _ic1945[457]), Add(W_585, ((V)(120D))))) {
OpSetC(c_1943, "x", 1, Add(W_585, ((V)(240D))), ref _ic1945[458]);
}
InvokeC(GetC(c_1943, "e", ref _ic1945[460]), "setAttribute", ref _mc1946[229], ((V)("cx")), Call(r2_20, V.Undef, GetC(c_1943, "x", ref _ic1945[459])));
InvokeC(GetC(c_1943, "e", ref _ic1945[463]), "setAttribute", ref _mc1946[230], ((V)("cy")), Call(r2_20, V.Undef, Add(GetC(c_1943, "y", ref _ic1945[461]), ((V)((6D * FdLibm.Sin(((ToNum(w_1896) * 3D) + (ToNum(GetC(c_1943, "x", ref _ic1945[462])) * 0.01)))))))));
return default;
}, 1, "", true));
InvokeC(bubs_1697, "forEach", ref _mc1908[234], Fn((V _arrowThis1954, int _argc1947, V b_1953, V _a1950, V _a1951, V _a1952, V[] _rest1948) => {
MC[] _mc1956 = _mc;
IC[] _ic1955 = _ic;
OpSetC(b_1953, "y", 0, ((V)((ToNum((LtN(w_1896, F1_1679) ? ((V)(700D)) : GetC(b_1953, "vy", ref _ic1955[464]))) * ToNum(dt_1897)))), ref _ic1955[465]);
if (LtN(GetC(b_1953, "y", ref _ic1955[466]), (-20D))) {
OpSetC(b_1953, "y", 0, Add(H_586, ((V)(60D))), ref _ic1955[467]);
}
if (Gt(GetC(b_1953, "y", ref _ic1955[468]), Add(H_586, ((V)(40D))))) {
OpSetC(b_1953, "y", 1, Add(H_586, ((V)(60D))), ref _ic1955[469]);
}
InvokeC(GetC(b_1953, "e", ref _ic1955[472]), "setAttribute", ref _mc1956[232], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(b_1953, "x", ref _ic1955[470]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_1896) * 7D))), GetC(b_1953, "ph", ref _ic1955[471]))))))))));
InvokeC(GetC(b_1953, "e", ref _ic1955[474]), "setAttribute", ref _mc1956[233], ((V)("cy")), Call(r2_20, V.Undef, GetC(b_1953, "y", ref _ic1955[473])));
return default;
}, 1, "", true));
InvokeC(strk_1698, "forEach", ref _mc1908[236], Fn((V _arrowThis1964, int _argc1957, V s_1963, V _a1960, V _a1961, V _a1962, V[] _rest1958) => {
MC[] _mc1968 = _mc;
IC[] _ic1967 = _ic;
V fl_1965 = default;
V L_1966 = default;
fl_1965 = (LtN(w_1896, (F1_1679 + 0.08)) ? V.True : V.False);
L_1966 = (Truthy(fl_1965) ? ((V)((ToNum(GetC(s_1963, "l", ref _ic1967[475])) * 1.8))) : GetC(s_1963, "l", ref _ic1967[476]));
OpSetC(s_1963, "y", 0, ((V)(((Truthy(fl_1965) ? 1100D : (-90D)) * ToNum(dt_1897)))), ref _ic1967[477]);
if (LtN(GetC(s_1963, "y", ref _ic1967[478]), ((-ToNum(GetC(s_1963, "l", ref _ic1967[479]))) * 2D))) {
OpSetC(s_1963, "y", 0, Add(H_586, ((V)((ToNum(GetC(s_1963, "l", ref _ic1967[480])) * 4D)))), ref _ic1967[481]);
}
if (Gt(GetC(s_1963, "y", ref _ic1967[482]), Add(H_586, GetC(s_1963, "l", ref _ic1967[483])))) {
OpSetC(s_1963, "y", 1, Add(H_586, ((V)((ToNum(GetC(s_1963, "l", ref _ic1967[484])) * 4D)))), ref _ic1967[485]);
}
InvokeC(GetC(s_1963, "e", ref _ic1967[488]), "setAttribute", ref _mc1968[235], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(s_1963, "x", ref _ic1967[486]))).S(" ").V(Call(r2_20, V.Undef, GetC(s_1963, "y", ref _ic1967[487]))).S("q").N((Truthy(fl_1965) ? 3D : 12D)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(L_1966) * 0.5))))).S(" 0 ").V(Call(r2_20, V.Undef, L_1966)).End())));
return default;
}, 1, "", true));
InvokeC(cspr_1704, "forEach", ref _mc1908[241], Fn((V _arrowThis1977, int _argc1969, V q_1975, V i_1976, V _a1973, V _a1974, V[] _rest1970) => {
MC[] _mc1982 = _mc;
IC[] _ic1979 = _ic;
double tl_1978 = 0;
tl_1978 = ((U0_1677 + 0.03) + ((0.2 * ToNum(i_1976)) / ToNum(GetLen(cspr_1704))));
if ((((!(Truthy(GetC(q_1975, "on", ref _ic1979[489]))) && LtN(w_1896, F0_1678)) && GtN(GetC(cvB_1710, "top", ref _ic1979[490]), (-10D))) && GeN(w_1896, tl_1978))) {
double x_1980 = 0;
x_1980 = (PX_1597 + ((((ToNum(Call(Rq_1651, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1710, "bw", ref _ic1979[491]))) * 0.9));
Object_assign(q_1975, Lit(ref _sh[44], _ln[44], ((V)(1D)), w_1896, ((V)(x_1980)), ((V)((ToNum(GetC(cvB_1710, "top", ref _ic1979[492])) - 6D))), ((V)((((x_1980 - PX_1597) * 1.4) + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1651, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_1975, "on", ref _ic1979[493]), 1D)) {
double g_1981 = 0;
OpSetC(q_1975, "vy", 0, ((V)((900D * ToNum(dt_1897)))), ref _ic1979[494]);
OpSetC(q_1975, "x", 0, ((V)((ToNum(GetC(q_1975, "vx", ref _ic1979[495])) * ToNum(dt_1897)))), ref _ic1979[496]);
OpSetC(q_1975, "y", 0, ((V)((ToNum(GetC(q_1975, "vy", ref _ic1979[497])) * ToNum(dt_1897)))), ref _ic1979[498]);
g_1981 = (1D + ((ToNum(w_1896) - ToNum(GetC(q_1975, "t0", ref _ic1979[499]))) * 2D));
if ((((ToNum(w_1896) - ToNum(GetC(q_1975, "t0", ref _ic1979[500]))) > 0.7) || Gt(GetC(q_1975, "y", ref _ic1979[501]), Add(H_586, ((V)(30D)))))) {
SetC(q_1975, "on", ((V)(2D)), ref _ic1979[502]);
InvokeC(GetC(q_1975, "e", ref _ic1979[503]), "setAttribute", ref _mc1982[237], ((V)("cy")), ((V)((-99D))));
} else {
InvokeC(GetC(q_1975, "e", ref _ic1979[505]), "setAttribute", ref _mc1982[238], ((V)("cx")), Call(r2_20, V.Undef, GetC(q_1975, "x", ref _ic1979[504])));
InvokeC(GetC(q_1975, "e", ref _ic1979[507]), "setAttribute", ref _mc1982[239], ((V)("cy")), Call(r2_20, V.Undef, GetC(q_1975, "y", ref _ic1979[506])));
InvokeC(GetC(q_1975, "e", ref _ic1979[510]), "setAttribute", ref _mc1982[240], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1975, "x", ref _ic1979[508])) * (1D - g_1981)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1975, "y", ref _ic1979[509])) * (1D - g_1981)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(g_1981)))).S(")").End())));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1712 = FnTup((V _self1983, int _argc1984, V yT_1990, V yB_1991, V wb_1992, V wt_1993, V[] _rest1985) => {
MC[] _mc2015 = _mc;
V P_1996 = default;
V C_1997 = default;
double hg_1998 = 0;
V hw_1999 = default;
V mid_2000 = default;
V N_2001 = default;
JsStrBuf d_2002 = null;
JsStrBuf f_2003 = null;
V w_1994 = default;
V att_1995 = default;
if (_self1983.IsNullish) _self1983 = GlobalV;
w_1994 = (_argc1984 > 4 ? _rest1985[0] : V.Undef);
att_1995 = (_argc1984 > 5 ? _rest1985[1] : V.Undef);
P_1996 = Arr();
C_1997 = Arr();
hg_1998 = Max(1D, (ToNum(yB_1991) - ToNum(yT_1990)));
hw_1999 = Fn((V _arrowThis2011, int _argc2004, V s_2010, V _a2007, V _a2008, V _a2009, V[] _rest2005) => {
return Add(Add(wb_1992, ((V)(((ToNum(wt_1993) - ToNum(wb_1992)) * Pow(ToNum(s_2010), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2010) * 8D) + (ToNum(w_1994) * 13D)))))));
}, 1, "", true);
{
double i_2012 = 0;
i_2012 = 0D;
while (true) {
if (!((i_2012 <= 12D))) break;
double a_2014 = 0;
a_2014 = ((i_2012 / 12D) * System.Math.PI);
PushC(P_1996, ref _mc2015[242], Arr(((V)((PX_1597 + (FdLibm.Cos(a_2014) * ToNum(wb_1992))))), Add(yB_1991, ((V)((FdLibm.Sin(a_2014) * (Truthy(att_1995) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2012 * 1.7) + (ToNum(w_1994) * 6D)))))))))))));
i_2012++;
}
}
{
double i_2016 = 0;
i_2016 = 1D;
while (true) {
if (!((i_2016 <= 8D))) break;
PushC(P_1996, ref _mc2015[243], Arr(((V)((PX_1597 - ToNum(Call(hw_1999, V.Undef, ((V)((i_2016 / 8D)))))))), ((V)((ToNum(yB_1991) - ((hg_1998 * i_2016) / 8D))))));
i_2016++;
}
}
{
double i_2018 = 0;
i_2018 = 0D;
while (true) {
if (!((i_2018 <= 30D))) break;
double u_2020 = 0;
double lump_2021 = 0;
double pt_2022 = 0;
V p_2023 = default;
u_2020 = (i_2018 / 30D);
lump_2021 = System.Math.Abs(FdLibm.Sin((((u_2020 * System.Math.PI) * 4.5) + (ToNum(w_1994) * 2.2))));
pt_2022 = Pow((1D - lump_2021), 10D);
p_2023 = Arr(((V)((PX_1597 + ((((u_2020 * 2D) - 1D) * ToNum(Call(hw_1999, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_1990) - (12D * FdLibm.Sin((u_2020 * System.Math.PI)))) - (20D * lump_2021)) - (26D * pt_2022)))));
PushC(P_1996, ref _mc2015[244], p_2023);
PushC(C_1997, ref _mc2015[245], p_2023);
i_2018++;
}
}
{
double i_2024 = 0;
i_2024 = 8D;
while (true) {
if (!((i_2024 >= 1D))) break;
PushC(P_1996, ref _mc2015[246], Arr(Add(((V)(PX_1597)), Call(hw_1999, V.Undef, ((V)((i_2024 / 8D))))), ((V)((ToNum(yB_1991) - ((hg_1998 * i_2024) / 8D))))));
i_2024--;
}
}
mid_2000 = Fn((V _arrowThis2034, int _argc2026, V p_2032, V q_2033, V _a2030, V _a2031, V[] _rest2027) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2032, 0), GetI(q_2033, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2032, 1), GetI(q_2033, 1))) / 2D))))).End()));
}, 2, "", true);
N_2001 = GetLen(P_1996);
d_2002 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2000, V.Undef, GetI(P_1996, 0), GetI(P_1996, 1))).End());
{
double i_2035 = 0;
i_2035 = 1D;
while (true) {
if (!(Le(((V)(i_2035)), N_2001))) break;
V p_2037 = default;
p_2037 = GetIdx(P_1996, (i_2035 % ToNum(N_2001)));
d_2002.S("Q").V(Call(r2_20, V.Undef, GetI(p_2037, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2037, 1))).S(" ").V(Call(mid_2000, V.Undef, p_2037, GetIdx(P_1996, ((i_2035 + 1D) % ToNum(N_2001)))));
i_2035++;
}
}
f_2003 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_1997, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_1997, 0), 1))).End());
{
double i_2038 = 0;
i_2038 = 1D;
while (true) {
if (!((i_2038 < (ToNum(GetLen(C_1997)) - 1D)))) break;
f_2003.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_1997, i_2038), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_1997, i_2038), 1))).S(" ").V(Call(mid_2000, V.Undef, GetIdx(C_1997, i_2038), GetIdx(C_1997, (i_2038 + 1D))));
i_2038++;
}
}
return new Tup(((V)(string.Concat(d_2002.Str, "Z"))), ((V)(f_2003.Str)));
return default;
}, 6, "plumeP", false);
fallP_1713 = Fn((V _self2040, int _argc2041, V xL_2047, V xR_2048, V yT_2049, V yB_2050, V[] _rest2042) => {
MC[] _mc2076 = _mc;
IC[] _ic2069 = _ic;
double wd_2052 = 0;
double N_2053 = 0;
V bt_2054 = default;
V tp_2055 = default;
V pl_2056 = default;
V on_2057 = default;
V bo_2058 = default;
V w_2051 = default;
if (_self2040.IsNullish) _self2040 = GlobalV;
w_2051 = (_argc2041 > 4 ? _rest2042[0] : V.Undef);
wd_2052 = (ToNum(xR_2048) - ToNum(xL_2047));
N_2053 = Round((wd_2052 / 3.5));
bt_2054 = Arr();
tp_2055 = Arr();
{
double i_2059 = 0;
i_2059 = 0D;
while (true) {
if (!((i_2059 <= N_2053))) break;
double u_2061 = 0;
V x_2062 = default;
double b_2063 = 0;
double f_2064 = 0;
double hu_2065 = 0;
u_2061 = (i_2059 / N_2053);
x_2062 = Add(xL_2047, ((V)((wd_2052 * u_2061))));
b_2063 = 0D;
f_2064 = 0D;
hu_2065 = 0D;
{
foreach (V _k2066 in new JsIter(blg_1700)) {
V q_2067 = default;
q_2067 = _k2066;
double d_2068 = 0;
d_2068 = ((u_2061 - ToNum(GetC(q_2067, "u", ref _ic2069[511]))) / ToNum(GetC(q_2067, "r", ref _ic2069[512])));
if (((d_2068 * d_2068) < 1D)) {
b_2063 = Max(b_2063, (ToNum(GetC(q_2067, "A", ref _ic2069[513])) * System.Math.Sqrt((1D - (d_2068 * d_2068)))));
}
}
}
{
foreach (V _k2070 in new JsIter(fng_1701)) {
V q_2071 = default;
q_2071 = _k2070;
double d_2072 = 0;
d_2072 = (((u_2061 - ToNum(GetC(q_2071, "u", ref _ic2069[514]))) * wd_2052) / ToNum(GetC(q_2071, "w", ref _ic2069[515])));
if (((d_2072 * d_2072) < 1D)) {
f_2064 = Max(f_2064, ((ToNum(GetC(q_2071, "L", ref _ic2069[516])) - ToNum(GetC(q_2071, "w", ref _ic2069[517]))) + (ToNum(GetC(q_2071, "w", ref _ic2069[518])) * System.Math.Sqrt((1D - (d_2072 * d_2072))))));
}
}
}
{
foreach (V _k2073 in new JsIter(hmp_1702)) {
V q_2074 = default;
q_2074 = _k2073;
double d_2075 = 0;
d_2075 = ((u_2061 - ToNum(GetC(q_2074, "u", ref _ic2069[519]))) / ToNum(GetC(q_2074, "r", ref _ic2069[520])));
if (((d_2075 * d_2075) < 1D)) {
hu_2065 = Max(hu_2065, (ToNum(GetC(q_2074, "A", ref _ic2069[521])) * System.Math.Sqrt((1D - (d_2075 * d_2075)))));
}
}
}
PushC(bt_2054, ref _mc2076[247], Arr(x_2062, Add(Add(yB_2050, ((V)(Max(b_2063, f_2064)))), ((V)((3D * FdLibm.Sin(((u_2061 * 23D) + (ToNum(w_2051) * 9D)))))))));
PushC(tp_2055, ref _mc2076[248], Arr(x_2062, ((V)(((ToNum(yT_2049) - hu_2065) + (3D * FdLibm.Sin(((u_2061 * 17D) - (ToNum(w_2051) * 6D)))))))));
i_2059++;
}
}
pl_2056 = Fn((V _arrowThis2085, int _argc2077, V a_2083, V dy_2084, V _a2081, V _a2082, V[] _rest2078) => {
MC[] _mc2095 = _mc;
return InvokeC(InvokeC(a_2083, "map", ref _mc2095[249], Fn((V _arrowThis2094, int _argc2086, V p_2092, V i_2093, V _a2090, V _a2091, V[] _rest2087) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_2093) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_2092, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2092, 1), dy_2084))).End()));
}, 2, "", true)), "join", ref _mc2095[250], ((V)("")));
}, 2, "", true);
on_2057 = (GtN(yT_2049, (-60D)) ? V.True : V.False);
bo_2058 = (Lt(yB_2050, Add(H_586, ((V)(120D)))) ? V.True : V.False);
return Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().V(Add(Call(pl_2056, V.Undef, bt_2054, ((V)(0D))), InvokeC(Call(pl_2056, V.Undef, InvokeC(InvokeC(tp_2055, "slice", ref _mc2076[251]), "reverse", ref _mc2076[252]), ((V)(0D))), "replace", ref _mc2076[253], ((V)("M")), ((V)("L"))))).S("Z").End())), (Truthy(bo_2058) ? Call(pl_2056, V.Undef, bt_2054, ((V)(0D))) : ((V)(""))), (Truthy(on_2057) ? Call(pl_2056, V.Undef, tp_2055, ((V)(0D))) : ((V)(""))), (Truthy(bo_2058) ? Call(pl_2056, V.Undef, bt_2054, ((V)((-9D)))) : ((V)(""))), (Truthy(on_2057) ? Call(pl_2056, V.Undef, tp_2055, ((V)(9D))) : ((V)(""))));
return default;
}, 5, "fallP", false);
preScene_1717 = Fn((V _self2096, int _argc2097, V LV_2103, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
MC[] _mc2124 = _mc;
IC[] _ic2123 = _ic;
V G_2104 = default;
V BG_2105 = default;
V shad_2106 = default;
V fl_2107 = default;
V fr2_2108 = default;
V pins_2109 = default;
V bEl_2110 = default;
V bR_2111 = default;
V hand_2112 = default;
V ball_2113 = default;
double tossN_2114 = 0;
double s1_2115 = 0;
V committed_2116 = default;
V mk_2117 = default;
V notes_2118 = default;
double noteN_2119 = 0;
double noteT_2120 = 0;
double splT_2121 = 0;
V eo_2122 = default;
if (_self2096.IsNullish) _self2096 = GlobalV;
G_2104 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
BG_2105 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_610, "insertBefore", ref _mc2124[254], BG_2105, GetC(scF_610, "firstChild", ref _ic2123[522]));
shad_2106 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[46], _ln[46], ((V)(LX_1604)), ((V)((WY_1603 - 7D))), ((V)(2D)), ((V)(1D)), ((V)("#0b3a78")), ((V)(0D))), scB_602);
fl_2107 = InvokeC(friends_669, "find", ref _mc2124[255], Fn((V _arrowThis2132, int _argc2125, V f_2131, V _a2128, V _a2129, V _a2130, V[] _rest2126) => {
IC[] _ic2133 = _ic;
return ((!(Truthy(GetC(f_2131, "in", ref _ic2133[523]))) && LtN(GetC(f_2131, "side", ref _ic2133[524]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2108 = InvokeC(friends_669, "find", ref _mc2124[256], Fn((V _arrowThis2141, int _argc2134, V f_2140, V _a2137, V _a2138, V _a2139, V[] _rest2135) => {
IC[] _ic2142 = _ic;
return ((!(Truthy(GetC(f_2140, "in", ref _ic2142[525]))) && GtN(GetC(f_2140, "side", ref _ic2142[526]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2109 = InvokeC(friends_669, "filter", ref _mc2124[257], Fn((V _arrowThis2150, int _argc2143, V f_2149, V _a2146, V _a2147, V _a2148, V[] _rest2144) => {
IC[] _ic2151 = _ic;
return GetC(f_2149, "in", ref _ic2151[527]);
}, 1, "", true));
bEl_2110 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2105);
SetC(bEl_2110, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2123[528]);
bR_2111 = InvokeC(bEl_2110, "querySelector", ref _mc2124[258], ((V)(".ygsBr")));
hand_2112 = FnTup((V _arrowThis2159, int _argc2152, V f_2158, V _a2155, V _a2156, V _a2157, V[] _rest2153) => {
IC[] _ic2160 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2158, "x", ref _ic2160[529]), (GetC(f_2158, "rdx", ref _ic2160[530]) is var _t2161 && Truthy(_t2161) ? _t2161 : ((V)(0D))))) - (4D * ToNum(GetC(f_2158, "side", ref _ic2160[531])))))), ((V)((ToNum(GetC(f_2158, "y", ref _ic2160[532])) - 116D))));
}, 1, "", true);
ball_2113 = Lit(ref _sh[47], _ln[47], ((V)("held")), fl_2107, ((V)(0D)), fl_2107, fr2_2108, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2114 = 0D;
s1_2115 = 0D;
committed_2116 = (false ? V.True : V.False);
mk_2117 = Fn((V _arrowThis2170, int _argc2162, V txt_2168, V col_2169, V _a2166, V _a2167, V[] _rest2163) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2169).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2168).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_669, "forEach", ref _mc2124[259], Fn((V _arrowThis2178, int _argc2171, V fr_2177, V _a2174, V _a2175, V _a2176, V[] _rest2172) => {
IC[] _ic2179 = _ic;
SetC(fr_2177, "rdx", ((V)(0D)), ref _ic2179[533]);
SetC(fr_2177, "yw", ((V)((Truthy(GetC(fr_2177, "in", ref _ic2179[535])) ? 0D : (LtN(GetC(fr_2177, "side", ref _ic2179[534]), 0D) ? 22D : (-22D))))), ref _ic2179[536]);
SetC(fr_2177, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], ((V)(0D))), G_2104), ref _ic2179[537]);
SetC(GetC(fr_2177, "mk", ref _ic2179[538]), "innerHTML", (SEqN(LV_2103, 2D) ? Call(mk_2117, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2103, 1D) ? Call(mk_2117, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2179[539]);
SetC(fr_2177, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2104), ref _ic2179[540]);
return default;
}, 1, "", true));
notes_2118 = Arr();
{
double j_2180 = 0;
j_2180 = 0D;
while (true) {
if (!((j_2180 < 4D))) break;
V e_2182 = default;
e_2182 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[50], _ln[50], ((V)(0D))), G_2104);
SetC(e_2182, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2123[541]);
PushC(notes_2118, ref _mc2124[260], Lit(ref _sh[51], _ln[51], e_2182, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2180++;
}
}
noteN_2119 = 0D;
noteT_2120 = 0D;
splT_2121 = 0D;
eo_2122 = Fn((V _arrowThis2190, int _argc2183, V x_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
return ((V)((1D - ((1D - ToNum(x_2189)) * (1D - ToNum(x_2189))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2191, int _argc2192, V t_2198, V dt_2199, V hit_2200, V _a2197, V[] _rest2193) => {
MC[] _mc2206 = _mc;
IC[] _ic2204 = _ic;
double ts_2201 = 0;
double tn_2202 = 0;
double fs_2203 = 0;
if (_self2191.IsNullish) _self2191 = GlobalV;
ts_2201 = ((ToNum(t_2198) - ToNum(T0p_1628)) / 1000D);
tn_2202 = ((ToNum(t_2198) - ToNum(noticeAt_1629)) / 1000D);
if (SEqS(GetC(ball_2113, "st", ref _ic2204[542]), "held")) {
Tup h_2205 = default;
h_2205 = CallT(hand_2112, V.Undef, GetC(ball_2113, "by", ref _ic2204[543]));
SetC(ball_2113, "x", h_2205.Get(0), ref _ic2204[544]);
SetC(ball_2113, "y", Add(h_2205.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2201 * 8D)))))), ref _ic2204[545]);
if ((((ts_2201 >= (0.2 + (tossN_2114 * 0.95))) && Lt(t_2198, noticeAt_1629)) && !(Truthy(hit_2200)))) {
SetC(ball_2113, "st", ((V)("fly")), ref _ic2204[546]);
SetC(ball_2113, "t0", t_2198, ref _ic2204[547]);
SetC(ball_2113, "from", GetC(ball_2113, "by", ref _ic2204[548]), ref _ic2204[549]);
SetC(ball_2113, "to", (SEq(GetC(ball_2113, "by", ref _ic2204[550]), fl_2107) ? fr2_2108 : fl_2107), ref _ic2204[551]);
tossN_2114++;
InvokeC(SFX_21, "tap", ref _mc2206[261]);
}
if (Truthy((hit_2200 is var _t2207 && Truthy(_t2207) ? _t2207 : ((GtN(LV_2103, 0D) && (tn_2202 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2113, "st", ((V)("fall")), ref _ic2204[552]);
SetC(ball_2113, "vx", ((V)(((-ToNum(GetC(GetC(ball_2113, "by", ref _ic2204[553]), "side", ref _ic2204[554]))) * 70D))), ref _ic2204[555]);
SetC(ball_2113, "vy", ((V)((-120D))), ref _ic2204[556]);
SetC(ball_2113, "gy", Add(GetC(GetC(ball_2113, "by", ref _ic2204[557]), "y", ref _ic2204[558]), ((V)(6D))), ref _ic2204[559]);
}
} else {
if (SEqS(GetC(ball_2113, "st", ref _ic2204[560]), "fly")) {
double a_2208 = 0;
Tup A_2209 = default;
Tup B_2210 = default;
a_2208 = ((ToNum(t_2198) - ToNum(GetC(ball_2113, "t0", ref _ic2204[561]))) / 800D);
A_2209 = CallT(hand_2112, V.Undef, GetC(ball_2113, "from", ref _ic2204[562]));
B_2210 = CallT(hand_2112, V.Undef, GetC(ball_2113, "to", ref _ic2204[563]));
if ((a_2208 < 1D)) {
SetC(ball_2113, "x", Call(lerp_19, V.Undef, A_2209.Get(0), B_2210.Get(0), ((V)(a_2208))), ref _ic2204[564]);
SetC(ball_2113, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2209.Get(1), B_2210.Get(1), ((V)(a_2208)))) - ((500D * a_2208) * (1D - a_2208))))), ref _ic2204[565]);
} else {
if ((Lt(t_2198, Add(noticeAt_1629, ((V)(150D)))) || SEqN(LV_2103, 0D))) {
SetC(ball_2113, "st", ((V)("held")), ref _ic2204[566]);
SetC(ball_2113, "by", GetC(ball_2113, "to", ref _ic2204[567]), ref _ic2204[568]);
InvokeC(SFX_21, "tap", ref _mc2206[262]);
} else {
SetC(ball_2113, "st", ((V)("fall")), ref _ic2204[569]);
SetC(ball_2113, "x", B_2210.Get(0), ref _ic2204[570]);
SetC(ball_2113, "y", B_2210.Get(1), ref _ic2204[571]);
SetC(ball_2113, "vx", ((V)((((ToNum(B_2210.Get(0)) - ToNum(A_2209.Get(0))) / 0.8) * 0.45))), ref _ic2204[572]);
SetC(ball_2113, "vy", ((V)(620D)), ref _ic2204[573]);
SetC(ball_2113, "gy", Add(GetC(GetC(ball_2113, "to", ref _ic2204[574]), "y", ref _ic2204[575]), ((V)(6D))), ref _ic2204[576]);
}
}
} else {
if (SEqS(GetC(ball_2113, "st", ref _ic2204[577]), "fall")) {
OpSetC(ball_2113, "vy", 0, ((V)((900D * ToNum(dt_2199)))), ref _ic2204[578]);
OpSetC(ball_2113, "x", 0, ((V)((ToNum(GetC(ball_2113, "vx", ref _ic2204[579])) * ToNum(dt_2199)))), ref _ic2204[580]);
OpSetC(ball_2113, "y", 0, ((V)((ToNum(GetC(ball_2113, "vy", ref _ic2204[581])) * ToNum(dt_2199)))), ref _ic2204[582]);
if (Gt(GetC(ball_2113, "y", ref _ic2204[583]), GetC(ball_2113, "gy", ref _ic2204[584]))) {
SetC(ball_2113, "y", GetC(ball_2113, "gy", ref _ic2204[585]), ref _ic2204[586]);
if (GtN(GetC(ball_2113, "vy", ref _ic2204[587]), 140D)) {
OpSetC(ball_2113, "vy", 2, ((V)((-0.42))), ref _ic2204[588]);
OpSetC(ball_2113, "vx", 2, ((V)(0.7)), ref _ic2204[589]);
InvokeC(SFX_21, "tap", ref _mc2206[263]);
} else {
SetC(ball_2113, "vy", ((V)(0D)), ref _ic2204[590]);
OpSetC(ball_2113, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2199)) * 3D)))), ref _ic2204[591]);
}
}
}
}
}
InvokeC(bEl_2110, "setAttribute", ref _mc2206[264], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2113, "x", ref _ic2204[592]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2113, "y", ref _ic2204[593]))).S(")").End())));
InvokeC(bR_2111, "setAttribute", ref _mc2206[265], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2113, "st", ref _ic2204[595]), "held") ? 0D : ((ts_2201 * 400D) + (ToNum(GetC(ball_2113, "x", ref _ic2204[594])) * 0.8))))))).S(")").End())));
noteT_2120 = (noteT_2120 - ToNum(dt_2199));
if (((!(Truthy(hit_2200)) && ((tn_2202 < 0D) || SEqN(LV_2103, 0D))) && (noteT_2120 <= 0D))) {
V f_2211 = default;
V n_2212 = default;
noteT_2120 = 0.42;
f_2211 = GetIdx(friends_669, (noteN_2119 % ToNum(GetLen(friends_669))));
n_2212 = GetIdx(notes_2118, (noteN_2119 % 4D));
noteN_2119++;
Object_assign(n_2212, Lit(ref _sh[52], _ln[52], ((V)(ts_2201)), Add(Add(GetC(f_2211, "x", ref _ic2204[596]), (GetC(f_2211, "rdx", ref _ic2204[597]) is var _t2213 && Truthy(_t2213) ? _t2213 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2204[598]), "random", ref _mc2206[266])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2211, "y", ref _ic2204[599])) - (Truthy(GetC(f_2211, "in", ref _ic2204[600])) ? 100D : 140D))))));
}
InvokeC(notes_2118, "forEach", ref _mc2206[270], Fn((V _arrowThis2221, int _argc2214, V n_2220, V _a2217, V _a2218, V _a2219, V[] _rest2215) => {
MC[] _mc2225 = _mc;
IC[] _ic2223 = _ic;
double a_2222 = 0;
a_2222 = ((ts_2201 - ToNum(GetC(n_2220, "t0", ref _ic2223[601]))) / 1D);
if (Truthy(((((a_2222 < 0D) || (a_2222 > 1D)) ? V.True : V.False) is var _t2224 && Truthy(_t2224) ? _t2224 : hit_2200))) {
InvokeC(GetC(n_2220, "e", ref _ic2223[602]), "setAttribute", ref _mc2225[267], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2220, "e", ref _ic2223[603]), "setAttribute", ref _mc2225[268], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2222 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2220, "e", ref _ic2223[606]), "setAttribute", ref _mc2225[269], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2220, "x", ref _ic2223[604]), ((V)((8D * FdLibm.Sin((a_2222 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2220, "y", ref _ic2223[605])) - (40D * a_2222)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2121 = (splT_2121 - ToNum(dt_2199));
if ((!(Truthy(hit_2200)) && (splT_2121 <= 0D))) {
splT_2121 = (((tn_2202 > 0D) && SEqN(LV_2103, 2D)) ? 0.12 : 0.28);
Invoke(ctx_582, "burst", Add(GetC(GetIdx(pins_2109, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2204[607]), "random", ref _mc2206[271])) * ToNum(GetLen(pins_2109))))), "x", ref _ic2204[608]), ((V)((LtN(InvokeC(GV("Math", ref _ic2204[609]), "random", ref _mc2206[272]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1603 - 2D))), ((V)("drop")), ((V)((((tn_2202 > 0D) && SEqN(LV_2103, 2D)) ? 3D : 2D))), Lit(ref _sh[53], _ln[53], ((V)((((tn_2202 > 0D) && SEqN(LV_2103, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2115)) && Ge(t_2198, noticeAt_1629))) {
double d_2226 = 0;
s1_2115 = 1D;
d_2226 = ((ToNum(hitAt_1631) - ToNum(noticeAt_1629)) / 1000D);
if (SEqN(LV_2103, 0D)) {
Call(beep_689, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2226)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_689, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2103, 1D)) {
Call(beep_689, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2226)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_689, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_689, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_689, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2226)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2206[273], Fn((V _arrowThis2234, int _argc2227, V j_2233, V _a2230, V _a2231, V _a2232, V[] _rest2228) => {
Call(beep_689, V.Undef, ((V)((520D + (ToNum(j_2233) * 60D)))), ((V)((1150D + (ToNum(j_2233) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2233) * 0.11)))));
Call(beep_689, V.Undef, ((V)((560D + (ToNum(j_2233) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2233) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2203 = (Truthy(hit_2200) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2198) - ToNum(noticeAt_1629)) / (ToNum(hitAt_1631) - ToNum(noticeAt_1629))))), ((V)(0D)), ((V)(1D)))), 1.6));
InvokeC(shad_2106, "setAttribute", ref _mc2206[274], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + (46D * fs_2203))))));
InvokeC(shad_2106, "setAttribute", ref _mc2206[275], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + (9D * fs_2203))))));
InvokeC(shad_2106, "setAttribute", ref _mc2206[276], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2203)))));
InvokeC(friends_669, "forEach", ref _mc2206[283], Fn((V _arrowThis2243, int _argc2235, V fr_2241, V i_2242, V _a2239, V _a2240, V[] _rest2236) => {
MC[] _mc2257 = _mc;
IC[] _ic2247 = _ic;
V show_2244 = default;
V x_2245 = default;
double top_2246 = 0;
show_2244 = (((!(Truthy(hit_2200)) && (tn_2202 > 0.08)) && GtN(LV_2103, 0D)) ? V.True : V.False);
x_2245 = Add(GetC(fr_2241, "x", ref _ic2247[610]), (GetC(fr_2241, "rdx", ref _ic2247[611]) is var _t2248 && Truthy(_t2248) ? _t2248 : ((V)(0D))));
top_2246 = (ToNum(GetC(fr_2241, "y", ref _ic2247[612])) - (Truthy(GetC(fr_2241, "in", ref _ic2247[613])) ? 112D : 150D));
if (Truthy(show_2244)) {
V a_2249 = default;
double sc_2250 = 0;
double jx_2251 = 0;
double P_2252 = 0;
double ph_2253 = 0;
double sx_2254 = 0;
double @out_2255 = 0;
a_2249 = Call(cl_18, V.Undef, ((V)(((tn_2202 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2250 = ((LtN(a_2249, 1D) ? (0.4 + (0.9 * H2256(ToNum(a_2249)))) : 1D) * (SEqN(LV_2103, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2201 * 30D))), i_2242))))) : 1D));
jx_2251 = (SEqN(LV_2103, 2D) ? (3D * FdLibm.Sin(((ts_2201 * 41D) + (ToNum(i_2242) * 2D)))) : 0D);
InvokeC(GetC(fr_2241, "mk", ref _ic2247[614]), "setAttribute", ref _mc2257[277], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2241, "mk", ref _ic2247[615]), "setAttribute", ref _mc2257[278], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2245, ((V)(jx_2251))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2246 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2201 * 6D))), i_2242)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2250)))).S(")").End())));
P_2252 = (SEqN(LV_2103, 2D) ? 0.42 : 0.9);
ph_2253 = (((ts_2201 + (ToNum(i_2242) * 0.31)) % P_2252) / P_2252);
sx_2254 = ((Truthy(GetC(fr_2241, "in", ref _ic2247[616])) ? 26D : 34D) * (NumTruthy((ToNum(i_2242) % 2D)) ? 1D : (-1D)));
@out_2255 = (SEqN(LV_2103, 2D) ? (26D * ph_2253) : (4D * ph_2253));
InvokeC(GetC(fr_2241, "sw", ref _ic2247[617]), "setAttribute", ref _mc2257[279], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2253 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2241, "sw", ref _ic2247[618]), "setAttribute", ref _mc2257[280], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2245, ((V)(sx_2254))), ((V)((Sign(sx_2254) * @out_2255)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2246 + 48D) + (SEqN(LV_2103, 2D) ? (((-10D) * FdLibm.Sin((ph_2253 * System.Math.PI))) + (18D * ph_2253)) : (16D * ph_2253))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2103, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2241, "mk", ref _ic2247[619]), "setAttribute", ref _mc2257[281], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2241, "sw", ref _ic2247[620]), "setAttribute", ref _mc2257[282], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2258, int _argc2259, V _a2261, V _a2262, V _a2263, V _a2264, V[] _rest2260) => {
MC[] _mc2276 = _mc;
if (_self2258.IsNullish) _self2258 = GlobalV;
committed_2116 = (true ? V.True : V.False);
InvokeC(friends_669, "forEach", ref _mc2276[285], Fn((V _arrowThis2272, int _argc2265, V fr_2271, V _a2268, V _a2269, V _a2270, V[] _rest2266) => {
MC[] _mc2275 = _mc;
IC[] _ic2273 = _ic;
if (!(Truthy(GetC(fr_2271, "in", ref _ic2273[621])))) {
OpSetC(fr_2271, "x", 0, (GetC(fr_2271, "rdx", ref _ic2273[622]) is var _t2274 && Truthy(_t2274) ? _t2274 : ((V)(0D))), ref _ic2273[623]);
}
SetC(fr_2271, "rdx", ((V)(0D)), ref _ic2273[624]);
InvokeC(GetC(fr_2271, "c", ref _ic2273[627]), "yaw", ref _mc2275[284], ((V)((Truthy(GetC(fr_2271, "in", ref _ic2273[626])) ? 0D : (LtN(GetC(fr_2271, "side", ref _ic2273[625]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2277, int _argc2278, V fr_2284, V i_2285, V t_2286, V dt_2287, V[] _rest2279) => {
MC[] _mc2316 = _mc;
IC[] _ic2307 = _ic;
V w_2288 = default;
double ts_2289 = 0;
double ph_2290 = 0;
V sd_2291 = default;
double tn_2292 = 0;
V nw_2293 = default;
V falling_2294 = default;
V meYn_2295 = default;
V lookX_2296 = default;
V lookY_2297 = default;
Tup bl_2298 = default;
V holds_2299 = default;
V catching_2300 = default;
V Ep_2301 = default;
V Er_2302 = default;
double dx_2303 = 0;
double dy_2304 = 0;
double rot_2305 = 0;
V E_2306 = default;
if (_self2277.IsNullish) _self2277 = GlobalV;
w_2288 = (LtN(k_1593, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2286) - (ToNum(hitAt_1631) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2286) - ToNum(hitAt_1631)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2288, 1D)) {
return V.Null;
}
ts_2289 = ((ToNum(t_2286) - ToNum(T0p_1628)) / 1000D);
ph_2290 = (ToNum(i_2285) * 1.7);
sd_2291 = GetC(fr_2284, "side", ref _ic2307[628]);
tn_2292 = ((ToNum(t_2286) - ToNum(noticeAt_1629)) / 1000D);
nw_2293 = Call(cl_18, V.Undef, ((V)((tn_2292 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2294 = (Ge(t_2286, fallAt_1630) ? V.True : V.False);
meYn_2295 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1603 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2286) - ToNum(fallAt_1630)) / (ToNum(hitAt_1631) - ToNum(fallAt_1630))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2296 = Call(cl_18, V.Undef, ((V)(((LX_1604 - ToNum(GetC(fr_2284, "x", ref _ic2307[629]))) / 260D))), ((V)((-1D))), ((V)(1D)));
lookY_2297 = (Truthy(falling_2294) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2295) - (ToNum(GetC(fr_2284, "y", ref _ic2307[630])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
bl_2298 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2113, "x", ref _ic2307[631])) - ToNum(GetC(fr_2284, "x", ref _ic2307[632]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2113, "y", ref _ic2307[633])) - (ToNum(GetC(fr_2284, "y", ref _ic2307[634])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2299 = ((SEqS(GetC(ball_2113, "st", ref _ic2307[635]), "held") && SEq(GetC(ball_2113, "by", ref _ic2307[636]), fr_2284)) ? V.True : V.False);
catching_2300 = (((SEqS(GetC(ball_2113, "st", ref _ic2307[637]), "fly") && SEq(GetC(ball_2113, "to", ref _ic2307[638]), fr_2284)) && ((ToNum(t_2286) - ToNum(GetC(ball_2113, "t0", ref _ic2307[639]))) > 480D)) ? V.True : V.False);
Ep_2301 = V.Undef;
Er_2302 = V.Undef;
dx_2303 = 0D;
dy_2304 = 0D;
rot_2305 = 0D;
if (Truthy(GetC(fr_2284, "in", ref _ic2307[640]))) {
Ep_2301 = Lit(ref _sh[54], _ln[54], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2289 * 9D) + ph_2290)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2289 * 9D) + ph_2290)))))), ((V)((5D * FdLibm.Sin(((ts_2289 * 5D) + ph_2290))))), ((V)((0.05 * FdLibm.Sin((ts_2289 * 9D))))), bl_2298.Get(0), bl_2298.Get(1));
} else {
V up_2308 = default;
double hp_2309 = 0;
up_2308 = (holds_2299 is var _t2310 && Truthy(_t2310) ? _t2310 : catching_2300);
hp_2309 = System.Math.Abs(FdLibm.Sin(((ts_2289 * 6D) + ph_2290)));
Ep_2301 = Lit(ref _sh[55], _ln[55], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2309))), ((V)(((-0.04) * hp_2309))), ((V)((Truthy(up_2308) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2289 * 5D) + ph_2290))))))), ((V)((Truthy(up_2308) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2289 * 5D) + ph_2290))))))), bl_2298.Get(0), bl_2298.Get(1));
}
if (SEqN(LV_2103, 0D)) {
Er_2302 = Lit(ref _sh[56], _ln[56], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2296, lookY_2297, ((V)((Truthy(GetC(fr_2284, "in", ref _ic2307[641])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2284, "in", ref _ic2307[642])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2289 * 7D) + ph_2290))))))), ((V)((Truthy(holds_2299) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2289 * 13D) + ph_2290))))))), ((V)((Truthy(holds_2299) ? 172D : (Truthy(GetC(fr_2284, "in", ref _ic2307[643])) ? (165D - (22D * FdLibm.Sin(((ts_2289 * 13D) + ph_2290)))) : 118D)))));
} else {
if (SEqN(LV_2103, 1D)) {
double tr_2311 = 0;
tr_2311 = FdLibm.Sin(((ts_2289 * 46D) + ph_2290));
Er_2302 = Lit(ref _sh[57], _ln[57], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2296, lookY_2297, ((V)((Truthy(GetC(fr_2284, "in", ref _ic2307[644])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2311))), ((V)(((Truthy(GetC(fr_2284, "in", ref _ic2307[645])) ? 0D : (7D * ToNum(sd_2291))) + (1.5 * tr_2311)))));
if (!(Truthy(GetC(fr_2284, "in", ref _ic2307[646])))) {
dx_2303 = ((ToNum(sd_2291) * 20D) * H2256(ToNum(Call(cl_18, V.Undef, ((V)((tn_2292 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2304 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2292 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2312 = 0;
double jp_2313 = 0;
V go_2314 = default;
fa_2312 = FdLibm.Sin(((ts_2289 * 24D) + ph_2290));
jp_2313 = System.Math.Abs(FdLibm.Sin(((ts_2289 * 10.5) + ph_2290)));
go_2314 = Call(cl_18, V.Undef, ((V)((tn_2292 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2302 = Lit(ref _sh[58], _ln[58], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2296, ((V)((0.3 * FdLibm.Sin(((ts_2289 * 7D) + ph_2290)))))), lookY_2297, ((V)((Truthy(GetC(fr_2284, "in", ref _ic2307[647])) ? 1D : 0D))), ((V)((165D + (50D * fa_2312)))), ((V)((165D - (50D * fa_2312)))), ((V)(((Truthy(GetC(fr_2284, "in", ref _ic2307[648])) ? 14D : 24D) * jp_2313))), ((V)(((jp_2313 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2313))))), ((V)((9D * FdLibm.Sin(((ts_2289 * 17D) + ph_2290))))), ((V)((16D * fa_2312))), ((V)(((-16D) * fa_2312))));
rot_2305 = ((6D * FdLibm.Sin(((ts_2289 * 12D) + ph_2290))) * ToNum(go_2314));
if (!(Truthy(GetC(fr_2284, "in", ref _ic2307[649])))) {
double yt_2315 = 0;
dx_2303 = (ToNum(sd_2291) * ((26D * H2256(ToNum(go_2314))) + ((22D * FdLibm.Sin(((ts_2289 * 6.5) + ph_2290))) * ToNum(go_2314))));
yt_2315 = (((tn_2292 > 0.1) && !(Truthy(committed_2116))) ? (((FdLibm.Cos(((ts_2289 * 6.5) + ph_2290)) * ToNum(sd_2291)) > 0D) ? 55D : (-55D)) : (LtN(sd_2291, 0D) ? 22D : (-22D)));
OpSetC(fr_2284, "yw", 0, ((V)(((yt_2315 - ToNum(GetC(fr_2284, "yw", ref _ic2307[650]))) * (1D - FdLibm.Exp(((-ToNum(dt_2287)) * 10D)))))), ref _ic2307[651]);
InvokeC(GetC(fr_2284, "c", ref _ic2307[653]), "yaw", ref _mc2316[286], GetC(fr_2284, "yw", ref _ic2307[652]));
}
}
}
E_2306 = ((tn_2292 < 0D) ? Ep_2301 : Call(Fn((V _arrowThis2323, int _argc2317, V _a2319, V _a2320, V _a2321, V _a2322, V[] _rest2318) => {
V M_2324 = default;
M_2324 = NewObj(0).V;
{
foreach (V _k2325 in ForInKeys(Ep_2301)) {
V kk_2326 = default;
kk_2326 = _k2325;
SetK(M_2324, kk_2326, ((V)((ToNum(GetK(Ep_2301, kk_2326)) * (1D - ToNum(nw_2293))))));
}
}
{
foreach (V _k2327 in ForInKeys(Er_2302)) {
V kk_2328 = default;
kk_2328 = _k2327;
SetK(M_2324, kk_2328, Add((GetK(M_2324, kk_2328) is var _t2329 && Truthy(_t2329) ? _t2329 : ((V)(0D))), ((V)((ToNum(GetK(Er_2302, kk_2328)) * ToNum(nw_2293))))));
}
}
return M_2324;
return default;
}, 0, "", true), V.Undef));
dx_2303 = (dx_2303 * ToNum(nw_2293));
dy_2304 = (dy_2304 * ToNum(nw_2293));
rot_2305 = (rot_2305 * ToNum(nw_2293));
if (!(Truthy(committed_2116))) {
SetC(fr_2284, "rdx", ((V)(dx_2303)), ref _ic2307[654]);
} else {
dx_2303 = 0D;
}
return Lit(ref _sh[59], _ln[59], E_2306, ((V)(dx_2303)), ((V)(dy_2304)), ((V)(rot_2305)), w_2288);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1718 = Fn((V _self2330, int _argc2331, V _a2333, V _a2334, V _a2335, V _a2336, V[] _rest2332) => {
MC[] _mc2396 = _mc;
IC[] _ic2395 = _ic;
V stg_2337 = default;
V hudEl_2338 = default;
V LS_2339 = default;
V FL_2340 = default;
V FS_2341 = default;
V LAUNCH_2342 = default;
V pinL_2343 = default;
V pinR_2344 = default;
Tup A_2345 = default;
V bubbles_2346 = default;
V bubble_2347 = default;
V fly_2348 = default;
if (_self2330.IsNullish) _self2330 = GlobalV;
bubble_2347 = Fn((V _self2349, int _argc2350, V x_2356, V y_2357, V txt_2358, V _a2355, V[] _rest2351) => {
MC[] _mc2363 = _mc;
IC[] _ic2362 = _ic;
V g_2359 = default;
double w_2360 = 0;
V b_2361 = default;
if (_self2349.IsNullish) _self2349 = GlobalV;
g_2359 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[60], _ln[60], ((V)(0D))), FS_2341);
w_2360 = (26D + (14D * ToNum(GetLen(txt_2358))));
SetC(g_2359, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2360) / 2D)).S("\" y=\"-46\" width=\"").N(w_2360).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2358).S("</text>").End())), ref _ic2362[655]);
b_2361 = Lit(ref _sh[61], _ln[61], g_2359, x_2356, y_2357, tNow_668);
PushC(bubbles_2346, ref _mc2363[287], b_2361);
Call(beep_689, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2346)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2346)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2361;
return default;
}, 3, "bubble", false);
fly_2348 = Fn((V _self2364, int _argc2365, V a_2371, V t_2372, V _a2369, V _a2370, V[] _rest2366) => {
MC[] _mc2383 = _mc;
IC[] _ic2382 = _ic;
double w_2373 = 0;
V c_2374 = default;
double EN_2375 = 0;
V kick_2376 = default;
V x_2377 = default;
V y_2378 = default;
V s_2379 = default;
double r_2380 = 0;
V E_2381 = default;
if (_self2364.IsNullish) _self2364 = GlobalV;
w_2373 = (((ToNum(t_2372) - ToNum(hitAt_1631)) / 1000D) - HSTOP_1640);
c_2374 = GetC(a_2371, "c", ref _ic2382[656]);
if ((w_2373 < U0_1677)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2371, "on", ref _ic2382[657])))) {
SetC(a_2371, "on", ((V)(1D)), ref _ic2382[658]);
InvokeC(FL_2340, "appendChild", ref _mc2383[288], GetC(c_2374, "host", ref _ic2382[659]));
InvokeC(c_2374, "hide", ref _mc2383[289], (false ? V.True : V.False));
InvokeC(c_2374, "yaw", ref _mc2383[290], ((V)(0D)));
InvokeC(c_2374, "depth", ref _mc2383[291], ((V)((LtN(GetC(a_2371, "sd", ref _ic2382[660]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1619, GetC(GetC(a_2371, "fr", ref _ic2382[661]), "ri", ref _ic2382[662])), "setAttribute", ref _mc2383[292], ((V)("opacity")), ((V)(0D)));
}
EN_2375 = (CD_1684 + 0.3);
kick_2376 = Lit(ref _sh[62], _ln[62], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2373 * 19D))), GetC(a_2371, "sd", ref _ic2382[663])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2373 * 19D))), GetC(a_2371, "sd", ref _ic2382[664])))))))));
x_2377 = V.Undef;
y_2378 = V.Undef;
s_2379 = V.Undef;
r_2380 = 0D;
E_2381 = V.Undef;
if ((w_2373 < F0_1678)) {
double p_2384 = 0;
double e_2385 = 0;
p_2384 = ((w_2373 - U0_1677) / (F0_1678 - U0_1677));
e_2385 = (1D - Pow((1D - p_2384), 1.6));
x_2377 = Add(GetC(a_2371, "x0", ref _ic2382[665]), ((V)(((ToNum(GetC(a_2371, "sd", ref _ic2382[666])) * 50D) * p_2384))));
y_2378 = Call(lerp_19, V.Undef, GetC(a_2371, "y0", ref _ic2382[667]), ((V)((-300D))), ((V)(e_2385)));
s_2379 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2384)));
r_2380 = ((ToNum(GetC(a_2371, "sd", ref _ic2382[668])) * 10D) * FdLibm.Sin((p_2384 * System.Math.PI)));
E_2381 = Object_assign(Lit(ref _sh[63], _ln[63], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2373 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2373 * 16D))))))), kick_2376);
} else {
if ((w_2373 < F1_1679)) {
double p_2386 = 0;
p_2386 = ((w_2373 - F0_1678) / (F1_1679 - F0_1678));
x_2377 = Call(lerp_19, V.Undef, Add(GetC(a_2371, "x0", ref _ic2382[669]), ((V)((ToNum(GetC(a_2371, "sd", ref _ic2382[670])) * 50D)))), Add(GetC(a_2371, "xE", ref _ic2382[671]), ((V)((ToNum(GetC(a_2371, "sd", ref _ic2382[672])) * 10D)))), ((V)(p_2386)));
y_2378 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_586, ((V)(20D))), ((V)(Pow(p_2386, 1.25))));
s_2379 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2386, 1.4))));
r_2380 = (((-ToNum(GetC(a_2371, "sd", ref _ic2382[673]))) * 6D) * p_2386);
E_2381 = Object_assign(Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2376);
} else {
if ((w_2373 < CH_1683)) {
double d_2387 = 0;
double im_2388 = 0;
d_2387 = (w_2373 - F1_1679);
im_2388 = (FdLibm.Exp(((-d_2387) * 12D)) * FdLibm.Cos((d_2387 * 38D)));
x_2377 = Add(GetC(a_2371, "xE", ref _ic2382[674]), ((V)((ToNum(GetC(a_2371, "sd", ref _ic2382[675])) * 10D))));
y_2378 = Add(Add(H_586, ((V)(20D))), ((V)((10D * d_2387))));
s_2379 = ((V)((430D + (14D * im_2388))));
r_2380 = ((-ToNum(GetC(a_2371, "sd", ref _ic2382[676]))) * 6D);
E_2381 = Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)((0.26 + (0.12 * im_2388)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2373 < (CD_1684 + 0.1))) {
double p_2389 = 0;
p_2389 = ((w_2373 - CH_1683) / (CD_1684 - CH_1683));
x_2377 = Add(GetC(a_2371, "xE", ref _ic2382[677]), ((V)((ToNum(GetC(a_2371, "sd", ref _ic2382[678])) * 10D))));
y_2378 = Add(Add(H_586, ((V)(24D))), ((V)((ToNum(Add(H_586, ((V)(480D)))) * Pow(p_2389, 1.8)))));
s_2379 = ((V)(430D));
r_2380 = (ToNum(GetC(a_2371, "sd", ref _ic2382[679])) * ((-6D) + (14D * p_2389)));
E_2381 = Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)((0.24 - (0.1 * p_2389)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2389)))), ((V)((100D + (40D * p_2389)))));
} else {
if ((w_2373 < EN_2375)) {
InvokeC(c_2374, "hide", ref _mc2383[293], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2390 = 0;
V b_2391 = default;
V yE_2392 = default;
e_2390 = (w_2373 - EN_2375);
b_2391 = Call(cl_18, V.Undef, ((V)((e_2390 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2392 = Add(H_586, ((V)(46D)));
InvokeC(c_2374, "hide", ref _mc2383[294], (false ? V.True : V.False));
x_2377 = GetC(a_2371, "xE", ref _ic2382[680]);
s_2379 = ((V)(236D));
if (LtN(b_2391, 1D)) {
y_2378 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_586, ((V)(300D))), yE_2392, ((V)((1D - Pow((1D - ToNum(b_2391)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2391) * System.Math.PI))))));
E_2381 = Lit(ref _sh[67], _ln[67], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2391))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2393 = 0;
double hp_2394 = 0;
h_2393 = (e_2390 - 0.42);
hp_2394 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2393 * 7D))), GetC(a_2371, "sd", ref _ic2382[681])))));
y_2378 = ((V)((ToNum(yE_2392) - (16D * hp_2394))));
E_2381 = Lit(ref _sh[68], _ln[68], ((V)(Max(0D, (1D - (h_2393 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2394 < 0.2) ? 0.1 : ((-0.06) * hp_2394)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2393 * 12D))), GetC(a_2371, "sd", ref _ic2382[682])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2393 * 12D))), GetC(a_2371, "sd", ref _ic2382[683])))))))));
}
if ((!(Truthy(GetC(a_2371, "b", ref _ic2382[684]))) && Ge(((V)(e_2390)), GetC(a_2371, "sayAt", ref _ic2382[685])))) {
SetC(a_2371, "b", Call(bubble_2347, V.Undef, x_2377, ((V)(((ToNum(yE_2392) - (236D * 0.93)) - 8D))), GetC(a_2371, "say", ref _ic2382[686])), ref _ic2382[687]);
}
}
}
}
}
}
InvokeC(c_2374, "pose", ref _mc2383[295], E_2381);
InvokeC(c_2374, "rot", ref _mc2383[296], ((V)(r_2380)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2374, "set", ref _mc2383[297], x_2377, y_2378, s_2379);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
stg_2337 = GetC(GetC(ctx_582, "crl", ref _ic2395[688]), "parentNode", ref _ic2395[689]);
hudEl_2338 = InvokeC(stg_2337, "querySelector", ref _mc2396[298], ((V)(".yg-hud")));
LS_2339 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2340 = InvokeC(GV("document", ref _ic2395[690]), "createElement", ref _mc2396[299], ((V)("div")));
SetC(FL_2340, "className", ((V)("yg-layer yg-crl")), ref _ic2395[691]);
SetC(GetC(FL_2340, "style", ref _ic2395[692]), "cssText", LS_2339, ref _ic2395[693]);
InvokeC(stg_2337, "insertBefore", ref _mc2396[300], FL_2340, hudEl_2338);
FS_2341 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[69], _ln[69], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_585).S(" ").V(H_586).End())), ((V)("none")), LS_2339));
InvokeC(stg_2337, "insertBefore", ref _mc2396[301], FS_2341, hudEl_2338);
LAUNCH_2342 = ((vr_1624 >= 100D) ? V.True : V.False);
pinL_2343 = InvokeC(friends_669, "find", ref _mc2396[302], Fn((V _arrowThis2404, int _argc2397, V f_2403, V _a2400, V _a2401, V _a2402, V[] _rest2398) => {
IC[] _ic2405 = _ic;
return (GetC(f_2403, "in", ref _ic2405[694]) is var _t2406 && !Truthy(_t2406) ? _t2406 : (LtN(GetC(f_2403, "side", ref _ic2405[695]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2344 = InvokeC(friends_669, "find", ref _mc2396[303], Fn((V _arrowThis2414, int _argc2407, V f_2413, V _a2410, V _a2411, V _a2412, V[] _rest2408) => {
IC[] _ic2415 = _ic;
return (GetC(f_2413, "in", ref _ic2415[696]) is var _t2416 && !Truthy(_t2416) ? _t2416 : (GtN(GetC(f_2413, "side", ref _ic2415[697]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2345 = new Tup(Lit(ref _sh[70], _ln[70], GetC(pinL_2343, "c", ref _ic2395[698]), pinL_2343, GetC(pinL_2343, "x", ref _ic2395[699]), GetC(pinL_2343, "y", ref _ic2395[700]), ((V)((ToNum(W_585) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[71], _ln[71], GetC(pinR_2344, "c", ref _ic2395[701]), pinR_2344, GetC(pinR_2344, "x", ref _ic2395[702]), GetC(pinR_2344, "y", ref _ic2395[703]), ((V)((ToNum(W_585) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2346 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2425, int _argc2417, V fr_2423, V t_2424, V _a2421, V _a2422, V[] _rest2418) => {
return (LAUNCH_2342 is var _t2426 && !Truthy(_t2426) ? _t2426 : (SEq(fr_2423, pinL_2343) ? Call(fly_2348, V.Undef, A_2345.Get(0), t_2424) : (SEq(fr_2423, pinR_2344) ? Call(fly_2348, V.Undef, A_2345.Get(1), t_2424) : (false ? V.True : V.False))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2427, int _argc2428, V _a2430, V _a2431, V _a2432, V _a2433, V[] _rest2429) => {
IC[] _ic2434 = _ic;
if (_self2427.IsNullish) _self2427 = GlobalV;
if (Truthy(LAUNCH_2342)) {
SetC(pinL_2343, "knock", ((V)(0D)), ref _ic2434[704]);
SetC(pinR_2344, "knock", ((V)(0D)), ref _ic2434[705]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2444, int _argc2435, V x_2441, V y_2442, V txt_2443, V _a2440, V[] _rest2436) => {
return Call(bubble_2347, V.Undef, x_2441, y_2442, txt_2443);
}, 3, "say", true)).Put("frame", Fn((V _self2445, int _argc2446, V t_2452, V dt_2453, V _a2450, V _a2451, V[] _rest2447) => {
MC[] _mc2469 = _mc;
IC[] _ic2454 = _ic;
if (_self2445.IsNullish) _self2445 = GlobalV;
SetC(GetC(FL_2340, "style", ref _ic2454[711]), "transform", SetC(GetC(FS_2341, "style", ref _ic2454[709]), "transform", GetC(GetC(GetC(ctx_582, "crl", ref _ic2454[706]), "style", ref _ic2454[707]), "transform", ref _ic2454[708]), ref _ic2454[710]), ref _ic2454[712]);
InvokeC(bubbles_2346, "forEach", ref _mc2469[306], Fn((V _arrowThis2463, int _argc2455, V b_2461, V j_2462, V _a2459, V _a2460, V[] _rest2456) => {
MC[] _mc2468 = _mc;
IC[] _ic2467 = _ic;
double a_2464 = 0;
V p_2465 = default;
double sc_2466 = 0;
a_2464 = ((ToNum(t_2452) - ToNum(GetC(b_2461, "t0", ref _ic2467[713]))) / 1000D);
p_2465 = Call(cl_18, V.Undef, ((V)((a_2464 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2466 = (LtN(p_2465, 1D) ? ((0.3 + (0.7 * ToNum(p_2465))) + (0.25 * FdLibm.Sin((ToNum(p_2465) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2461, "g", ref _ic2467[714]), "setAttribute", ref _mc2468[304], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2464 / 0.08))))));
InvokeC(GetC(b_2461, "g", ref _ic2467[717]), "setAttribute", ref _mc2468[305], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2461, "x", ref _ic2467[715]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2461, "y", ref _ic2467[716])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2464 * 4D))), j_2462))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2466)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1719 = Fn((V _self2470, int _argc2471, V t_2477, V _a2474, V _a2475, V _a2476, V[] _rest2472) => {
MC[] _mc2478 = _mc;
IC[] _ic2479 = _ic;
if (_self2470.IsNullish) _self2470 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2478[307]);
if (GtN(k_1593, 0.5)) {
Call(GV("setTimeout", ref _ic2479[720]), V.Undef, GetC(SFX_21, "splash", ref _ic2479[719]), ((V)(120D)));
}
if (GtN(k_1593, 0.85)) {
Call(GV("setTimeout", ref _ic2479[723]), V.Undef, GetC(SFX_21, "splash", ref _ic2479[722]), ((V)(260D)));
}
SetC(st_674, "shake", ((V)((3D + (26D * ToNum(k_1593))))), ref _ic2479[724]);
Invoke(ctx_582, "burst", ((V)(LX_1604)), ((V)((WY_1603 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1593)))))), Lit(ref _sh[72], _ln[72], ((V)((200D + (520D * ToNum(k_1593))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1593))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1593)))))));
Invoke(ctx_582, "burst", ((V)(LX_1604)), ((V)(WY_1603)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1593)))))), Lit(ref _sh[73], _ln[73], ((V)((100D + (150D * ToNum(k_1593))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_669, "forEach", ref _mc2478[310], Fn((V _arrowThis2488, int _argc2480, V fr_2486, V i_2487, V _a2484, V _a2485, V[] _rest2481) => {
IC[] _ic2493 = _ic;
double tx_2489 = 0;
double ty_2490 = 0;
V reach_2491 = default;
double T_2492 = 0;
tx_2489 = (ToNum(GetC(fr_2486, "x", ref _ic2493[725])) - LX_1604);
ty_2490 = ((ToNum(GetC(fr_2486, "y", ref _ic2493[726])) - 60D) - WY_1603);
reach_2491 = (Truthy(GetC(fr_2486, "in", ref _ic2493[727])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1593) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2492 = (0.42 + (System.Math.Abs(tx_2489) / 1400D));
if ((GtN(reach_2491, 0D) && (CV_1645 < 1D))) {
{
double j_2494 = 0;
double n_2495 = 0;
j_2494 = 0D;
n_2495 = Round((5D + (16D * ToNum(reach_2491))));
while (true) {
if (!((j_2494 < n_2495))) break;
double Tj_2497 = 0;
double ex_2498 = 0;
double ey_2499 = 0;
double vx_2500 = 0;
double vy_2501 = 0;
Tj_2497 = (T_2492 * (0.92 + (ToNum(Call(Rq_1651, V.Undef)) * 0.16)));
ex_2498 = (tx_2489 + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 50D));
ey_2499 = (ty_2490 + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 50D));
vx_2500 = (ex_2498 / Tj_2497);
vy_2501 = ((ey_2499 - (((0.5 * 900D) * Tj_2497) * Tj_2497)) / Tj_2497);
Call(spawn_1663, V.Undef, ((V)((LX_1604 + (Sign(tx_2489) * 14D)))), ((V)((WY_1603 - 8D))), ((V)(vx_2500)), ((V)(vy_2501)), ((V)((3D + (ToNum(Call(Rq_1651, V.Undef)) * (2D + (4D * ToNum(k_1593))))))), ((V)(((WY_1603 + ey_2499) + 4D))), ((V)(1D)));
j_2494++;
}
}
}
SetC(fr_2486, "hitAt", Add(Add(t_2477, ((V)((HSTOP_1640 * 1000D)))), ((V)((Truthy(GetC(fr_2486, "in", ref _ic2493[728])) ? 120D : ((CV_1645 >= 1D) ? ((CR1_1681 - 0.06) * 1000D) : (T_2492 * 1000D)))))), ref _ic2493[729]);
SetC(fr_2486, "knock", ((Truthy(GetC(fr_2486, "in", ref _ic2493[730])) ? GeN(k_1593, 0.5) : GeN(k_1593, 0.7)) ? V.True : V.False), ref _ic2493[731]);
SetC(fr_2486, "wetOn", (GetC(fr_2486, "in", ref _ic2493[732]) is var _t2502 && Truthy(_t2502) ? _t2502 : (GeN(k_1593, 0.3) ? V.True : V.False)), ref _ic2493[733]);
Call(GV("setTimeout", ref _ic2493[742]), V.Undef, Fn((V _arrowThis2520, int _argc2514, V _a2516, V _a2517, V _a2518, V _a2519, V[] _rest2515) => {
MC[] _mc2524 = _mc;
IC[] _ic2521 = _ic;
if (Truthy(((GetC(fr_2486, "wetOn", ref _ic2521[738]) is var _t2522 && !Truthy(_t2522) ? _t2522 : GetC(fr_2486, "knock", ref _ic2521[739])) is var _t2523 && !Truthy(_t2523) ? _t2523 : (!(Truthy(GetC(fr_2486, "in", ref _ic2521[740]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2524[309]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2486, "hitAt", ref _ic2493[741])) - ToNum(t_2477))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2479[743]), V.Undef, Fn((V _arrowThis2539, int _argc2533, V _a2535, V _a2536, V _a2537, V _a2538, V[] _rest2534) => {
MC[] _mc2540 = _mc;
Invoke(ctx_582, "toast", tr_1595.Get(1), ((V)((ToNum(W_585) / 2D))), ((V)(70D)), tr_1595.Get(2), (true ? V.True : V.False));
Invoke(ctx_582, "add", ((V)(pts_1596)), ((V)((ToNum(W_585) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1596).End())), tr_1595.Get(2));
if (GtN(k_1593, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2540[312]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1593 = SetC(st_674, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_674, "lipV", ref _ic2541[744])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2541[745]);
v_1594 = GetC(st_674, "lipV", ref _ic2541[746]);
tr_1595 = CallT(tierOf_63, V.Undef, v_1594);
pts_1596 = (Round(ToNum(v_1594)) * 10D);
PX_1597 = 390D;
PY_1598 = 244D;
RX_1599 = 186D;
RY_1600 = 44D;
TB_1601 = 19D;
IR_1602 = 24D;
WY_1603 = (PY_1598 + 9D);
LX_1604 = 370D;
ell_1605 = Fn((V _arrowThis2553, int _argc2542, V cx_2548, V cy_2549, V rx_2550, V ry_2551, V[] _rest2543) => {
V a_2552 = default;
a_2552 = (_argc2542 > 4 ? _rest2543[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2548)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2549)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2550)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2551)).S("\" ").V(a_2552).S("/>").End()));
}, 5, "", true);
b_1606 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1606.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2568[313], Fn((V _arrowThis2567, int _argc2554, V _a2556, V _a2557, V _a2558, V _a2559, V[] _rest2555) => {
V x_2562 = default;
V y_2564 = default;
V s_2566 = default;
{ V _t2560 = ListOf(_a2556);
{ V _t2561 = GetIdx(_t2560, 0D);
x_2562 = _t2561; }
{ V _t2563 = GetIdx(_t2560, 1D);
y_2564 = _t2563; }
{ V _t2565 = GetIdx(_t2560, 2D);
s_2566 = _t2565; }
}
b_1606.S("<g transform=\"translate(").V(x_2562).S(" ").V(y_2564).S(") scale(").V(s_2566).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2568[314], Fn((V _arrowThis2580, int _argc2569, V _a2571, V _a2572, V _a2573, V _a2574, V[] _rest2570) => {
V x_2577 = default;
V s_2579 = default;
{ V _t2575 = ListOf(_a2571);
{ V _t2576 = GetIdx(_t2575, 0D);
x_2577 = _t2576; }
{ V _t2578 = GetIdx(_t2575, 1D);
s_2579 = _t2578; }
}
b_1606.S("<g transform=\"translate(").V(x_2577).S(" 196) scale(").V(s_2579).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1606.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2581 = 0;
x_2581 = (-10D);
while (true) {
if (!(Lt(((V)(x_2581)), Add(W_585, ((V)(20D)))))) break;
b_1606.S("<path d=\"M").N(x_2581).S(" 210V164L").N((x_2581 + 7D)).S(" 156L").N((x_2581 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2581 = (x_2581 + 20D);
}
}
b_1606.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"").N((ToNum(H_586) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2583 = 0;
i_2583 = 0D;
while (true) {
if (!((i_2583 < 9D))) break;
b_1606.S("<path d=\"M").N(((i_2583 * 100D) - 60D)).S(" ").V(Add(H_586, ((V)(10D)))).S("L").N(((i_2583 * 100D) + 10D)).S(" 206H").N(((i_2583 * 100D) + 50D)).S("L").N(((i_2583 * 100D) - 10D)).S(" ").V(Add(H_586, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2583++;
}
}
R_1607 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2585 = 0;
i_2585 = 0D;
while (true) {
if (!((i_2585 < 70D))) break;
double x_2587 = 0;
double y_2588 = 0;
double q_2589 = 0;
x_2587 = (ToNum(Call(R_1607, V.Undef)) * ToNum(W_585));
y_2588 = (212D + (ToNum(Call(R_1607, V.Undef)) * (ToNum(H_586) - 212D)));
q_2589 = (0.7 + ((y_2588 - 206D) / 150D));
b_1606.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2587 - (3D * q_2589)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2588)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2589))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2589))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2589))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2589))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2589))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2589))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2589))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2589))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2585++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2568[315], Fn((V _arrowThis2602, int _argc2590, V _a2592, V i_2596, V _a2594, V _a2595, V[] _rest2591) => {
V x_2599 = default;
V y_2601 = default;
{ V _t2597 = ListOf(_a2592);
{ V _t2598 = GetIdx(_t2597, 0D);
x_2599 = _t2598; }
{ V _t2600 = GetIdx(_t2597, 1D);
y_2601 = _t2600; }
}
{
double j_2603 = 0;
j_2603 = 0D;
while (true) {
if (!((j_2603 < 6D))) break;
double fx_2605 = 0;
double fy_2606 = 0;
fx_2605 = (ToNum(Add(x_2599, ((V)((j_2603 * 9D))))) - 22D);
fy_2606 = ((ToNum(y_2601) - 6D) - ((j_2603 % 2D) * 5D));
b_1606.S("<path d=\"M").N(fx_2605).S(" ").V(Add(y_2601, ((V)(2D)))).S("V").N(fy_2606).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2605).S("\" cy=\"").N(fy_2606).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2596, ((V)(j_2603)))) % 5D))).S("\"/>");
j_2603++;
}
}
return default;
}, 2, "", true));
b_1606.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1606.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1606.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1606.S("<g id=\"ygpFlood\"></g>");
b_1606.V(Call(ell_1605, V.Undef, ((V)((PX_1597 + 6D))), ((V)(((PY_1598 + (3D * TB_1601)) + 6D))), ((V)((RX_1599 + 18D))), ((V)((RY_1600 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1606.S("<path d=\"M").N((PX_1597 - RX_1599)).S(" ").N(PY_1598).S("A").N(RX_1599).S(" ").N(RY_1600).S(" 0 1 1 ").N((PX_1597 + RX_1599)).S(" ").N(PY_1598).S("A").N(RX_1599).S(" ").N(RY_1600).S(" 0 1 1 ").N((PX_1597 - RX_1599)).S(" ").N(PY_1598).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1605, V.Undef, ((V)(PX_1597)), ((V)((PY_1598 - 3D))), ((V)((RX_1599 - 9D))), ((V)((RY_1600 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1606.V(Call(ell_1605, V.Undef, ((V)(PX_1597)), ((V)((PY_1598 + 2D))), ((V)((RX_1599 - IR_1602))), ((V)((RY_1600 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1608 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1608, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1605, V.Undef, ((V)(PX_1597)), ((V)(WY_1603)), ((V)(((RX_1599 - IR_1602) - 3D))), ((V)((RY_1600 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2568[316], Fn((V _arrowThis2619, int _argc2607, V _a2609, V i_2613, V _a2611, V _a2612, V[] _rest2608) => {
V x_2616 = default;
V y_2618 = default;
{ V _t2614 = ListOf(_a2609);
{ V _t2615 = GetIdx(_t2614, 0D);
x_2616 = _t2615; }
{ V _t2617 = GetIdx(_t2614, 1D);
y_2618 = _t2617; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1597)), x_2616)) - 16D)).S(" ").V(Add(((V)(WY_1603)), y_2618)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2613) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2568[317], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1597 + 60D)).S(" ").N((WY_1603 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1597 - 90D)).S(" ").N((WY_1603 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2541[747]);
duck_1609 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1610 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1611 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1597 - 112D)).S(" ").N((WY_1603 + 2D)).S(")").End()))));
ballG_1612 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[75], _ln[75], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1597 + 122D)).S(" ").N((WY_1603 + 2D)).S(")").End()))));
SetC(duckG_1611, "innerHTML", duck_1609, ref _ic2541[748]);
SetC(ballG_1612, "innerHTML", ballS_1610, ref _ic2541[749]);
SetC(scB_602, "innerHTML", ((V)(b_1606.Str)), ref _ic2541[750]);
InvokeC(scB_602, "appendChild", ref _mc2568[318], water_1608);
flood_1613 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)(PX_1597)), ((V)(((PY_1598 + (3D * TB_1601)) + 16D))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_602, "querySelector", ref _mc2568[319], ((V)("#ygpFlood"))));
YW_1614 = (WY_1603 + 2D);
splG_1615 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
wc_1616 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[77], _ln[77], ((V)("ygpWc"))), scF_610);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[78], _ln[78], ((V)((-20D))), ((V)(YW_1614)), Add(W_585, ((V)(40D))), H_586), wc_1616);
waterF_1617 = InvokeC(water_1608, "cloneNode", ref _mc2568[320], (true ? V.True : V.False));
InvokeC(waterF_1617, "setAttribute", ref _mc2568[321], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_610, "appendChild", ref _mc2568[322], waterF_1617);
ringG_1618 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
rings_1619 = InvokeC(Arr(((V)(LX_1604)), ((V)(506D)), ((V)(274D))), "map", ref _mc2568[323], Fn((V _arrowThis2627, int _argc2620, V x_2626, V _a2623, V _a2624, V _a2625, V[] _rest2621) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], x_2626, ((V)((YW_1614 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1618);
}, 1, "", true));
InvokeC(scF_610, "appendChild", ref _mc2568[324], duckG_1611);
InvokeC(scF_610, "appendChild", ref _mc2568[325], ballG_1612);
front_1620 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
spillG_1621 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
f_1622 = new JsStrBuf("");
f_1622.S("<path d=\"M").N((PX_1597 - RX_1599)).S(" ").N(PY_1598).S("A").N(RX_1599).S(" ").N(RY_1600).S(" 0 0 0 ").N((PX_1597 + RX_1599)).S(" ").N(PY_1598).S("L").N(((PX_1597 + RX_1599) - IR_1602)).S(" ").N((PY_1598 + 2D)).S("A").N((RX_1599 - IR_1602)).S(" ").N((RY_1600 - 7D)).S(" 0 0 1 ").N(((PX_1597 - RX_1599) + IR_1602)).S(" ").N((PY_1598 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1622.S("<path d=\"M").N(((PX_1597 - RX_1599) + 8D)).S(" ").N((PY_1598 + 6D)).S("A").N((RX_1599 - 8D)).S(" ").N((RY_1600 - 2D)).S(" 0 0 0 ").N(((PX_1597 + RX_1599) - 8D)).S(" ").N((PY_1598 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2568[326], Fn((V _arrowThis2639, int _argc2628, V _a2630, V _a2631, V _a2632, V _a2633, V[] _rest2629) => {
double yt_2640 = 0;
double yb_2641 = 0;
V c_2636 = default;
V j_2638 = default;
{ V _t2634 = ListOf(_a2630);
{ V _t2635 = GetIdx(_t2634, 0D);
c_2636 = _t2635; }
{ V _t2637 = GetIdx(_t2634, 1D);
j_2638 = _t2637; }
}
yt_2640 = ((PY_1598 + 4D) + (ToNum(j_2638) * TB_1601));
yb_2641 = (yt_2640 + TB_1601);
f_1622.S("<path d=\"M").N((PX_1597 - RX_1599)).S(" ").N(yt_2640).S("A").N(RX_1599).S(" ").N(RY_1600).S(" 0 0 0 ").N((PX_1597 + RX_1599)).S(" ").N(yt_2640).S("L").N((PX_1597 + RX_1599)).S(" ").N(yb_2641).S("A").N(RX_1599).S(" ").N(RY_1600).S(" 0 0 1 ").N((PX_1597 - RX_1599)).S(" ").N(yb_2641).S("Z\" fill=\"").V(c_2636).S("\" stroke=\"").S((SEqN(j_2638, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1597 - RX_1599)).S("\" cy=\"").N((yt_2640 + (TB_1601 / 2D))).S("\" r=\"").N((TB_1601 / 2D)).S("\" fill=\"").V(c_2636).S("\"/><circle cx=\"").N((PX_1597 + RX_1599)).S("\" cy=\"").N((yt_2640 + (TB_1601 / 2D))).S("\" r=\"").N((TB_1601 / 2D)).S("\" fill=\"").V(c_2636).S("\"/>").S("<path d=\"M").N(((PX_1597 - RX_1599) + 12D)).S(" ").N((yt_2640 + 5D)).S("A").N((RX_1599 - 12D)).S(" ").N(RY_1600).S(" 0 0 0 ").N(((PX_1597 + RX_1599) - 12D)).S(" ").N((yt_2640 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2638, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2568[327], Fn((V _arrowThis2650, int _argc2642, V u_2648, V i_2649, V _a2646, V _a2647, V[] _rest2643) => {
double x_2651 = 0;
double y_2652 = 0;
double sc_2653 = 0;
x_2651 = (PX_1597 + ((ToNum(u_2648) * RX_1599) * 0.92));
y_2652 = (((PY_1598 + 4D) + (TB_1601 * 1.5)) + ((RY_1600 * System.Math.Sqrt((1D - ((ToNum(u_2648) * ToNum(u_2648)) * 0.85)))) * 0.98));
sc_2653 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2648) * ToNum(u_2648)) * 0.7))));
f_1622.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2651)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2652)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2653)))).S(")\">").S((NumTruthy((ToNum(i_2649) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1622.S("<circle cx=\"").N((PX_1597 + (RX_1599 * 0.7))).S("\" cy=\"").N((((PY_1598 + 4D) + (TB_1601 * 0.5)) + (RY_1600 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1620, "innerHTML", ((V)(f_1622.Str)), ref _ic2541[751]);
spots_1623 = Arr(Lit(ref _sh[80], _ln[80], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[81], _ln[81], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[82], _ln[82], ((V)(506D)), ((V)((WY_1603 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[83], _ln[83], ((V)(274D)), ((V)((WY_1603 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_669, "forEach", ref _mc2568[328], Fn((V _arrowThis2662, int _argc2654, V fr_2660, V i_2661, V _a2658, V _a2659, V[] _rest2655) => {
return Object_assign(fr_2660, GetK(spots_1623, i_2661), Lit(ref _sh[84], _ln[84], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_669, "forEach", ref _mc2568[334], Fn((V _arrowThis2670, int _argc2663, V fr_2669, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
MC[] _mc2672 = _mc;
IC[] _ic2671 = _ic;
InvokeC(GetC(fr_2669, "c", ref _ic2671[752]), "hide", ref _mc2672[329], (false ? V.True : V.False));
InvokeC(GetC(fr_2669, "c", ref _ic2671[755]), "yaw", ref _mc2672[330], ((V)((Truthy(GetC(fr_2669, "in", ref _ic2671[754])) ? 0D : (LtN(GetC(fr_2669, "side", ref _ic2671[753]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2669, "c", ref _ic2671[759]), "set", ref _mc2672[331], GetC(fr_2669, "x", ref _ic2671[756]), GetC(fr_2669, "y", ref _ic2671[757]), GetC(fr_2669, "size", ref _ic2671[758]));
InvokeC(GetC(fr_2669, "c", ref _ic2671[760]), "depth", ref _mc2672[332], ((V)(0D)));
InvokeC(GetC(fr_2669, "c", ref _ic2671[761]), "play", ref _mc2672[333], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_662, "yaw", ref _mc2568[335], ((V)(0D)));
InvokeC(me_662, "rot", ref _mc2568[336], ((V)(0D)));
InvokeC(me_662, "depth", ref _mc2568[337], ((V)(0D)));
InvokeC(me_662, "hide", ref _mc2568[338], (false ? V.True : V.False));
InvokeC(me_662, "play", ref _mc2568[339], ((V)("idle")));
InvokeC(GetI(rings_1619, 1), "setAttribute", ref _mc2568[340], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1619, 2), "setAttribute", ref _mc2568[341], ((V)("opacity")), ((V)(0.85)));
vr_1624 = Round(ToNum(v_1594));
LV_1625 = ((vr_1624 >= 100D) ? 2D : ((vr_1624 >= 80D) ? 1D : 0D));
BIG_1626 = ((vr_1624 >= 90D) ? V.True : V.False);
PLAY_1627 = 1300D;
T0p_1628 = tNow_668;
noticeAt_1629 = Add(T0p_1628, ((V)(PLAY_1627)));
fallAt_1630 = Add(noticeAt_1629, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1625));
hitAt_1631 = Add(fallAt_1630, ((V)(560D)));
fx_1632 = Lit(ref _sh[85], _ln[85], Arr(), Arr(), Arr(), Arr());
pre_1633 = Call(preScene_1717, V.Undef, ((V)(LV_1625)));
BIGs_1634 = (Truthy(BIG_1626) ? Call(bigScene_1718, V.Undef) : V.Null);
hit_1635 = (false ? V.True : V.False);
WO_1636 = ((V)("#1a5fb0"));
WB_1637 = ((V)("#46aef0"));
WL_1638 = ((V)("#a6e3ff"));
km_1639 = Min(ToNum(k_1593), 1.1);
HSTOP_1640 = (0.06 + (0.06 * km_1639));
H1_1641 = (26D + (130D * km_1639));
R1_1642 = (30D + (92D * Min(ToNum(k_1593), 1.05)));
H2_1643 = (LtN(k_1593, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1593), 1.15))));
WC_1644 = (20D + (34D * km_1639));
CV_1645 = ((Round(ToNum(v_1594)) >= 90D) ? 1D : 0D);
LENS_1646 = (((CV_1645 <= 0D) && (Round(ToNum(v_1594)) >= 80D)) ? V.True : V.False);
T2_1647 = 0.16;
HOLD_1648 = (((T2_1647 + 0.42) + 0.16) + ((CV_1645 >= 1D) ? (0.78 + (0.08 * km_1639)) : ((CV_1645 > 0D) ? 0.25 : 0D)));
T3_1649 = (HOLD_1648 + ((CV_1645 >= 1D) ? 0.22 : 0.3));
POP_1650 = (((H2_1643 > 0D) ? (T3_1649 + 0.52) : 0.45) + HSTOP_1640);
Rq_1651 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1652 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1615);
backG_1653 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1615);
colG_1654 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1615);
frontG_1655 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1615);
dropG_1656 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
foam_1657 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)("#ffffff")), WL_1638, ((V)(1.5)), ((V)(0D))), ringL_1652);
foamPatch_1658 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], ((V)(LX_1604)), ((V)((WY_1603 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("#ffffff")), ((V)(0D))), ringL_1652);
{
JsStrBuf d_2673 = null;
d_2673 = JsStrBuf.Local("");
{
double i_2674 = 0;
i_2674 = 0D;
while (true) {
if (!((i_2674 < 16D))) break;
double a_2676 = 0;
double r_2677 = 0;
a_2676 = ((i_2674 / 16D) * ToNum(TAU_22));
r_2677 = (NumTruthy((i_2674 % 2D)) ? 0.62 : 1D);
d_2673.S((NumTruthy(i_2674) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2676) * r_2677) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2676) * r_2677) * 26D)))));
i_2674++;
}
}
InvokeC(foam_1657, "setAttribute", ref _mc2568[342], ((V)("d")), ((V)(string.Concat(d_2673.Str, "Z"))));
}
srings_1659 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2568[343], Fn((V _arrowThis2685, int _argc2678, V d0_2684, V _a2681, V _a2682, V _a2683, V[] _rest2679) => {
return Lit(ref _sh[89], _ln[89], d0_2684, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[88], _ln[88], ((V)(LX_1604)), ((V)((WY_1603 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), ringL_1652));
}, 1, "", true));
minis_1660 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[762]), V.Undef, ((V)(12D)))).V, "map", ref _mc2568[344], Fn((V _arrowThis2692, int _argc2686, V _a2688, V _a2689, V _a2690, V _a2691, V[] _rest2687) => {
return Lit(ref _sh[91], _ln[91], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(0D))), ringL_1652), ((V)((-9D))));
}, 0, "", true));
splats_1661 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[763]), V.Undef, ((V)(12D)))).V, "map", ref _mc2568[345], Fn((V _arrowThis2699, int _argc2693, V _a2695, V _a2696, V _a2697, V _a2698, V[] _rest2694) => {
return Lit(ref _sh[93], _ln[93], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[92], _ln[92], ((V)(1D)), ((V)(1D)), WL_1638, WB_1637, ((V)(1.2)), ((V)(0D))), ringL_1652), ((V)((-9D))));
}, 0, "", true));
drops_1662 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[765]), V.Undef, ((V)(Round((30D + (110D * km_1639))))))).V, "map", ref _mc2568[346], Fn((V _arrowThis2706, int _argc2700, V _a2702, V _a2703, V _a2704, V _a2705, V[] _rest2701) => {
IC[] _ic2708 = _ic;
V g_2707 = default;
g_2707 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("display:none"))), dropG_1656);
SetC(g_2707, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1637).S("\" stroke=\"").V(WO_1636).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic2708[764]);
return Lit(ref _sh[95], _ln[95], g_2707, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1663 = Fn((V _arrowThis2722, int _argc2709, V x_2715, V y_2716, V vx_2717, V vy_2718, V[] _rest2710) => {
MC[] _mc2734 = _mc;
IC[] _ic2735 = _ic;
V q_2723 = default;
V h_2724 = default;
V r_2719 = default;
V ly_2720 = default;
V ns_2721 = default;
r_2719 = (_argc2709 > 4 ? _rest2710[0] : V.Undef);
ly_2720 = (_argc2709 > 5 ? _rest2710[1] : V.Undef);
ns_2721 = (_argc2709 > 6 ? _rest2710[2] : V.Undef);
q_2723 = InvokeC(drops_1662, "find", ref _mc2734[347], Fn((V _arrowThis2732, int _argc2725, V d_2731, V _a2728, V _a2729, V _a2730, V[] _rest2726) => {
IC[] _ic2733 = _ic;
return (!(Truthy(GetC(d_2731, "on", ref _ic2733[766]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_2723))) {
return default;
}
Object_assign(q_2723, Lit(ref _sh[96], _ln[96], ((V)(1D)), x_2715, y_2716, vx_2717, vy_2718, ly_2720, ns_2721));
SetC(GetC(GetC(q_2723, "g", ref _ic2735[767]), "style", ref _ic2735[768]), "display", ((V)("")), ref _ic2735[769]);
InvokeC(GetC(GetC(q_2723, "g", ref _ic2735[770]), "firstChild", ref _ic2735[771]), "setAttribute", ref _mc2734[348], ((V)("r")), Call(r2_20, V.Undef, r_2719));
h_2724 = GetC(GetC(q_2723, "g", ref _ic2735[772]), "lastChild", ref _ic2735[773]);
InvokeC(h_2724, "setAttribute", ref _mc2734[349], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_2719) * 0.32)))));
InvokeC(h_2724, "setAttribute", ref _mc2734[350], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2719)) * 0.35)))));
InvokeC(h_2724, "setAttribute", ref _mc2734[351], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2719)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1664 = Fn((V _arrowThis2744, int _argc2736, V x_2742, V y_2743, V _a2740, V _a2741, V[] _rest2737) => {
return (((System.Math.Abs((ToNum(x_2742) - PX_1597)) < ((RX_1599 - IR_1602) - 8D)) && LtN(y_2743, (WY_1603 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1665 = ((V)(0D));
land_1666 = Fn((V _arrowThis2753, int _argc2745, V x_2751, V y_2752, V _a2749, V _a2750, V[] _rest2746) => {
MC[] _mc2765 = _mc;
V L2_2754 = default;
V q_2755 = default;
L2_2754 = (Truthy(Call(inPool_1664, V.Undef, x_2751, y_2752)) ? minis_1660 : splats_1661);
q_2755 = (InvokeC(L2_2754, "find", ref _mc2765[352], Fn((V _arrowThis2763, int _argc2756, V o_2762, V _a2759, V _a2760, V _a2761, V[] _rest2757) => {
IC[] _ic2764 = _ic;
return (((ToNum(su_1665) - ToNum(GetC(o_2762, "t0", ref _ic2764[774]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t2766 && Truthy(_t2766) ? _t2766 : GetI(L2_2754, 0));
Object_assign(q_2755, Lit(ref _sh[97], _ln[97], su_1665, x_2751, y_2752));
return default;
}, 2, "", true);
crowns_1667 = InvokeC(Arr(Lit(ref _sh[102], _ln[102], ((V)(0D)), ((V)((H1_1641 * ((CV_1645 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1642)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)(T3_1649)), ((V)((H1_1641 * 0.45))), ((V)((R1_1642 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1643 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2568[353], Fn((V _arrowThis2774, int _argc2767, V c_2773, V _a2770, V _a2771, V _a2772, V[] _rest2768) => {
return Object_assign(c_2773, Lit(ref _sh[101], _ln[101], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], WL_1638, WO_1636, ((V)(2.2)), ((V)("round"))), backG_1653), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], WB_1637, WO_1636, ((V)(2.2)), ((V)("round"))), frontG_1655), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), frontG_1655)));
}, 1, "", true));
colE_1669 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], WB_1637, WO_1636, ((V)(2.4)), ((V)("round"))), colG_1654);
colC_1670 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], WL_1638), colG_1654);
colH_1671 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), colG_1654);
headOut_1672 = 0D;
colD_1673 = Fn((V _arrowThis2786, int _argc2775, V h_2781, V wb_2782, V wn_2783, V rh_2784, V[] _rest2776) => {
V yc_2787 = default;
V yn_2788 = default;
V X_2789 = default;
V Y_2790 = default;
V dx_2785 = default;
dx_2785 = (_argc2775 > 4 ? _rest2776[0] : V.Undef);
rh_2784 = ((V)(Min(ToNum(rh_2784), (ToNum(h_2781) / 2.6))));
yc_2787 = Add(((V)((-ToNum(h_2781)))), rh_2784);
yn_2788 = Add(yc_2787, ((V)((ToNum(rh_2784) * 0.7))));
X_2789 = Fn((V _arrowThis2798, int _argc2791, V x_2797, V _a2794, V _a2795, V _a2796, V[] _rest2792) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1604)), dx_2785), x_2797));
}, 1, "", true);
Y_2790 = Fn((V _arrowThis2806, int _argc2799, V y_2805, V _a2802, V _a2803, V _a2804, V[] _rest2800) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1603)), y_2805));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_2789, V.Undef, ((V)((-ToNum(wb_2782)))))).S(" ").V(Call(Y_2790, V.Undef, ((V)(0D)))).S("C").V(Call(X_2789, V.Undef, ((V)(((-ToNum(wb_2782)) * 0.55))))).S(" ").V(Call(Y_2790, V.Undef, ((V)(((-ToNum(h_2781)) * 0.15))))).S(" ").V(Call(X_2789, V.Undef, ((V)((-ToNum(wn_2783)))))).S(" ").V(Call(Y_2790, V.Undef, ((V)(((-ToNum(h_2781)) * 0.42))))).S(" ").V(Call(X_2789, V.Undef, ((V)((-ToNum(wn_2783)))))).S(" ").V(Call(Y_2790, V.Undef, yn_2788)).S("C").V(Call(X_2789, V.Undef, ((V)((-ToNum(wn_2783)))))).S(" ").V(Call(Y_2790, V.Undef, ((V)((ToNum(yn_2788) - (ToNum(rh_2784) * 0.3)))))).S(" ").V(Call(X_2789, V.Undef, ((V)((-ToNum(rh_2784)))))).S(" ").V(Call(Y_2790, V.Undef, Add(yc_2787, ((V)((ToNum(rh_2784) * 0.3)))))).S(" ").V(Call(X_2789, V.Undef, ((V)((-ToNum(rh_2784)))))).S(" ").V(Call(Y_2790, V.Undef, yc_2787)).S("A").V(Call(r2_20, V.Undef, rh_2784)).S(" ").V(Call(r2_20, V.Undef, rh_2784)).S(" 0 0 1 ").V(Call(X_2789, V.Undef, rh_2784)).S(" ").V(Call(Y_2790, V.Undef, yc_2787)).S("C").V(Call(X_2789, V.Undef, rh_2784)).S(" ").V(Call(Y_2790, V.Undef, Add(yc_2787, ((V)((ToNum(rh_2784) * 0.3)))))).S(" ").V(Call(X_2789, V.Undef, wn_2783)).S(" ").V(Call(Y_2790, V.Undef, ((V)((ToNum(yn_2788) - (ToNum(rh_2784) * 0.3)))))).S(" ").V(Call(X_2789, V.Undef, wn_2783)).S(" ").V(Call(Y_2790, V.Undef, yn_2788)).S("C").V(Call(X_2789, V.Undef, wn_2783)).S(" ").V(Call(Y_2790, V.Undef, ((V)(((-ToNum(h_2781)) * 0.42))))).S(" ").V(Call(X_2789, V.Undef, ((V)((ToNum(wb_2782) * 0.55))))).S(" ").V(Call(Y_2790, V.Undef, ((V)(((-ToNum(h_2781)) * 0.15))))).S(" ").V(Call(X_2789, V.Undef, wb_2782)).S(" ").V(Call(Y_2790, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1675 = (GeN(k_1593, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[107], _ln[107], ((V)(0D))), scB_602) : V.Null);
if (Truthy(bow_1675)) {
SetC(bow_1675, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2568[354], Fn((V _arrowThis2815, int _argc2807, V c_2813, V i_2814, V _a2811, V _a2812, V[] _rest2808) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1604 - 300D) + (ToNum(i_2814) * 9D))).S(" ").N((WY_1603 - 10D)).S("A").N((300D - (ToNum(i_2814) * 9D))).S(" ").N((210D - (ToNum(i_2814) * 7D))).S(" 0 0 1 ").N(((LX_1604 + 300D) - (ToNum(i_2814) * 9D))).S(" ").N((WY_1603 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_2813).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2568[355], ((V)(""))), ref _ic2541[775]);
}
if (Truthy(bow_1675)) {
InvokeC(scB_602, "insertBefore", ref _mc2568[356], bow_1675, water_1608);
}
if (GeN(k_1593, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2568[358], ((V)(0D)), ((V)((GtN(k_1593, 0.7) ? 7D : 4D)))), "forEach", ref _mc2568[359], Fn((V _arrowThis2824, int _argc2816, V u_2822, V i_2823, V _a2820, V _a2821, V[] _rest2817) => {
MC[] _mc2838 = _mc;
IC[] _ic2837 = _ic;
double x_2825 = 0;
double y0_2826 = 0;
V e_2827 = default;
V pd_2828 = default;
x_2825 = (PX_1597 + (ToNum(u_2822) * RX_1599));
y0_2826 = ((PY_1598 + 4D) + ((RY_1600 * System.Math.Sqrt((1D - (ToNum(u_2822) * ToNum(u_2822))))) * 0.95));
e_2827 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(Fn((V _arrowThis2836, int _argc2829, V hw_2835, V _a2832, V _a2833, V _a2834, V[] _rest2830) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_2825 - ToNum(hw_2835)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2826)))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_2825 - ToNum(hw_2835)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2826 + 22D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((x_2825 - ToNum(hw_2835)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2826 + 40D))), hw_2835))).S("Q").V(Call(r2_20, V.Undef, ((V)(x_2825)))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2826 + 50D))), hw_2835))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(((V)(x_2825)), hw_2835)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2826 + 40D))), hw_2835))).S("Q").V(Call(r2_20, V.Undef, Add(Add(((V)(x_2825)), hw_2835), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2826 + 22D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(x_2825)), hw_2835))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2826)))).S("Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_2823) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D)), ((V)("scale(1 0.01)")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_2825)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_2826)))).S("px").End()))), spillG_1621);
pd_2828 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[109], _ln[109], Call(r2_20, V.Undef, ((V)(x_2825))), Call(r2_20, V.Undef, ((V)((y0_2826 + 50D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.7))), spillG_1621);
PushC(GetC(fx_1632, "spills", ref _ic2837[776]), ref _mc2838[357], Lit(ref _sh[110], _ln[110], e_2827, pd_2828, ((V)((0.12 + (ToNum(i_2823) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_669, "forEach", ref _mc2568[361], Fn((V _arrowThis2846, int _argc2839, V fr_2845, V _a2842, V _a2843, V _a2844, V[] _rest2840) => {
MC[] _mc2848 = _mc;
IC[] _ic2847 = _ic;
SetC(fr_2845, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], GetC(fr_2845, "x", ref _ic2847[777]), (Truthy(GetC(fr_2845, "in", ref _ic2847[779])) ? ((V)((-99D))) : Add(GetC(fr_2845, "y", ref _ic2847[778]), ((V)(2D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.75)))), ref _ic2847[780]);
InvokeC(scB_602, "insertBefore", ref _mc2848[360], GetC(fr_2845, "pud", ref _ic2847[781]), water_1608);
SetC(fr_2845, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_2845, "x", ref _ic2847[782])).S(" ").N((ToNum(GetC(fr_2845, "y", ref _ic2847[783])) - 40D)).S(")").End()))), scF_610), ref _ic2847[784]);
return default;
}, 1, "", true));
U0_1677 = 0.04;
F0_1678 = ((CV_1645 >= 1D) ? 0.72 : 0.66);
F1_1679 = (F0_1678 + ((CV_1645 >= 1D) ? 0.26 : 0.24));
CR0_1680 = U0_1677;
CR1_1681 = F1_1679;
CBR_1682 = (F0_1678 - 0.12);
CH_1683 = (CR1_1681 + ((CV_1645 >= 1D) ? (0.12 + (0.08 * km_1639)) : 0.1));
CD_1684 = (CH_1683 + ((CV_1645 >= 1D) ? 0.55 : 0.5));
CTOP_1685 = (-30D);
cvId_1686 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1651, V.Undef)) * 1000000D))).End()));
cvG_1687 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[113], _ln[113], ((V)("display:none"))), scF_610);
lensG_1688 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
SetC(cvG_1687, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1686).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient><clipPath id=\"").V(cvId_1686).S("c\"><path/></clipPath></defs>").End())), ref _ic2541[785]);
cvClip_1689 = InvokeC(cvG_1687, "querySelector", ref _mc2568[362], ((V)("clipPath path")));
cvBody_1690 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1686).S("g)").End()))), cvG_1687);
cvIn_1691 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[115], _ln[115], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1686).S("c)").End()))), cvG_1687);
cvLight_1692 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("#a6e3ff")), ((V)(0.35))), cvIn_1691);
cvFoam_1693 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), cvG_1687);
cvEdge_1694 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("none")), WO_1636, ((V)(3D)), ((V)("round"))), cvG_1687);
cvRim_1695 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], ((V)("none")), ((V)("#ffffff")), ((V)(5D)), ((V)("round")), ((V)("round")), ((V)(0.7))), cvIn_1691);
caus_1696 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[786]), V.Undef, ((V)(((CV_1645 > 0D) ? 7D : 0D))))).V, "map", ref _mc2568[363], Fn((V _arrowThis2855, int _argc2849, V _a2851, V _a2852, V _a2853, V _a2854, V[] _rest2850) => {
return Lit(ref _sh[121], _ln[121], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[120], _ln[120], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1651, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1651, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0.3))), cvIn_1691), ((V)((ToNum(Call(Rq_1651, V.Undef)) * ToNum(W_585)))), ((V)((30D + (ToNum(Call(Rq_1651, V.Undef)) * (ToNum(H_586) - 60D))))), ((V)(((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1697 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[787]), V.Undef, ((V)(((CV_1645 > 0D) ? 16D : 0D))))).V, "map", ref _mc2568[364], Fn((V _arrowThis2862, int _argc2856, V _a2858, V _a2859, V _a2860, V _a2861, V[] _rest2857) => {
return Lit(ref _sh[123], _ln[123], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[122], _ln[122], Call(r2_20, V.Undef, ((V)((2.5 + (ToNum(Call(Rq_1651, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6))), cvIn_1691), ((V)((ToNum(Call(Rq_1651, V.Undef)) * ToNum(W_585)))), ((V)((ToNum(H_586) * (0.3 + (ToNum(Call(Rq_1651, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1651, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1651, V.Undef)) * 6D))));
}, 0, "", true));
strk_1698 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[788]), V.Undef, ((V)(((CV_1645 > 0D) ? 6D : 0D))))).V, "map", ref _mc2568[365], Fn((V _arrowThis2869, int _argc2863, V _a2865, V _a2866, V _a2867, V _a2868, V[] _rest2864) => {
return Lit(ref _sh[125], _ln[125], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.45))), cvIn_1691), ((V)((ToNum(Call(Rq_1651, V.Undef)) * ToNum(W_585)))), ((V)((ToNum(H_586) * ToNum(Call(Rq_1651, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1651, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1699 = 7D;
blg_1700 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[789]), V.Undef, ((V)(nB_1699)))).V, "map", ref _mc2568[366], Fn((V _arrowThis2878, int _argc2870, V __2876, V i_2877, V _a2874, V _a2875, V[] _rest2871) => {
return Lit(ref _sh[126], _ln[126], ((V)((ToNum(Add(Add(i_2877, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 0.3))))) / nB_1699))), ((V)(((0.56 + (ToNum(Call(Rq_1651, V.Undef)) * 0.12)) / nB_1699))), ((V)((28D + (ToNum(Call(Rq_1651, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1701 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[790]), V.Undef, ((V)(3D)))).V, "map", ref _mc2568[367], Fn((V _arrowThis2888, int _argc2879, V __2885, V i_2886, V a_2887, V _a2884, V[] _rest2880) => {
return Lit(ref _sh[127], _ln[127], ((V)((ToNum(Add(Add(i_2886, ((V)(0.3))), ((V)((ToNum(Call(Rq_1651, V.Undef)) * 0.4))))) / ToNum(GetLen(a_2887))))), ((V)((11D + (ToNum(Call(Rq_1651, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1651, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1702 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[791]), V.Undef, ((V)(9D)))).V, "map", ref _mc2568[368], Fn((V _arrowThis2897, int _argc2889, V __2895, V i_2896, V _a2893, V _a2894, V[] _rest2890) => {
return Lit(ref _sh[128], _ln[128], ((V)((ToNum(Add(Add(i_2896, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1651, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1651, V.Undef)) * 9D)))));
}, 2, "", true));
fdr_1703 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[793]), V.Undef, ((V)(((CV_1645 >= 1D) ? 14D : ((CV_1645 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2568[370], Fn((V _arrowThis2904, int _argc2898, V _a2900, V _a2901, V _a2902, V _a2903, V[] _rest2899) => {
MC[] _mc2907 = _mc;
IC[] _ic2908 = _ic;
V g_2905 = default;
double r_2906 = 0;
g_2905 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[129], _ln[129], ((V)("display:none"))), cvG_1687);
r_2906 = (5D + (ToNum(Call(Rq_1651, V.Undef)) * 9D));
InvokeC(cvG_1687, "insertBefore", ref _mc2907[369], g_2905, cvBody_1690);
SetC(g_2905, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2906)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2906 * 1.25))))).S("\" fill=\"").V(WB_1637).S("\" stroke=\"").V(WO_1636).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2906 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2906) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2906) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic2908[792]);
return Lit(ref _sh[130], _ln[130], g_2905, ((V)(((CV_1645 >= 1D) ? (20D + (ToNum(Call(Rq_1651, V.Undef)) * (ToNum(W_585) - 40D))) : (PX_1597 + (((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 0.6) * ToNum(W_585)))))), ((V)(((F0_1678 - 0.14) + (ToNum(Call(Rq_1651, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1651, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1704 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[794]), V.Undef, ((V)(((CV_1645 >= 1D) ? 26D : ((CV_1645 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2568[371], Fn((V _arrowThis2915, int _argc2909, V _a2911, V _a2912, V _a2913, V _a2914, V[] _rest2910) => {
return Lit(ref _sh[132], _ln[132], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[131], _ln[131], Call(r2_20, V.Undef, ((V)((3D + (ToNum(Call(Rq_1651, V.Undef)) * 6D))))), ((V)((-99D))), WB_1637, WO_1636, ((V)(2D))), cvG_1687), ((V)(0D)));
}, 0, "", true));
nL_1705 = ((CV_1645 >= 1D) ? Round((6D + (4D * km_1639))) : ((CV_1645 > 0D) ? 4D : (Truthy(LENS_1646) ? 11D : 0D)));
eTop_1706 = Fn((V _arrowThis2923, int _argc2916, V y0_2922, V _a2919, V _a2920, V _a2921, V[] _rest2917) => {
return ((V)((CH_1683 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_2922) - CTOP_1685) / (ToNum(Add(H_586, ((V)(110D)))) - CTOP_1685)))), ((V)(0D)), ((V)(1D))))) * (CD_1684 - CH_1683)))));
}, 1, "", true);
lens_1707 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2541[797]), V.Undef, ((V)(nL_1705)))).V, "map", ref _mc2568[372], Fn((V _arrowThis2932, int _argc2924, V __2930, V i_2931, V _a2928, V _a2929, V[] _rest2925) => {
IC[] _ic2936 = _ic;
double r_2933 = 0;
V g_2934 = default;
double y0_2935 = 0;
r_2933 = (Truthy(LENS_1646) ? (15D + (ToNum(Call(Rq_1651, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1651, V.Undef)) * 12D)));
g_2934 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[133], _ln[133], ((V)(0D))), lensG_1688);
y0_2935 = ((CV_1645 >= 1D) ? (16D + (ToNum(Call(Rq_1651, V.Undef)) * (ToNum(H_586) - 66D))) : ((CV_1645 > 0D) ? ((ToNum(H_586) * 0.22) + ((ToNum(Call(Rq_1651, V.Undef)) * ToNum(H_586)) * 0.5)) : ((ToNum(H_586) * 0.1) + (ToNum(Call(Rq_1651, V.Undef)) * ((ToNum(H_586) * 0.8) - 50D)))));
SetC(g_2934, "innerHTML", ((V)(JsStrBuf.Begin().S("<path stroke=\"#e6f6ff\" stroke-opacity=\"0.5\" stroke-linecap=\"round\" fill=\"none\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.7))))).S("\"/><ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2933)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2933 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2933) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_2933)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2933 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2933) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2933) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_2933) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2933) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_2933 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2933) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic2936[795]);
return Lit(ref _sh[134], _ln[134], g_2934, GetC(g_2934, "firstChild", ref _ic2936[796]), ((V)(r_2933)), ((V)((((CV_1645 > 0D) && (CV_1645 < 1D)) ? (PX_1597 + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1651, V.Undef)) * (ToNum(W_585) - 60D)))))), ((V)(y0_2935)), ((CV_1645 >= 1D) ? Call(eTop_1706, V.Undef, ((V)(y0_2935))) : ((V)(((CV_1645 > 0D) ? ((CH_1683 + 0.06) + (ToNum(Call(Rq_1651, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1651, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1651, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1651, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1651, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1651, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1708 = 0D;
cvHit_1709 = 0D;
cvB_1710 = Lit(ref _sh[135], _ln[135], ((V)(PX_1597)), ((V)(WY_1603)), ((V)(150D)), ((V)(WY_1603)));
shakeOff_1714 = Fn((V _arrowThis2946, int _argc2937, V fr_2943, V q_2944, V E_2945, V _a2942, V[] _rest2938) => {
IC[] _ic2949 = _ic;
double s_2947 = 0;
double dec_2948 = 0;
s_2947 = (ToNum(q_2944) / 0.55);
dec_2948 = (1D - s_2947);
SetC(E_2945, "spin", Add((GetC(E_2945, "spin", ref _ic2949[798]) is var _t2950 && Truthy(_t2950) ? _t2950 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_2944) * ToNum(TAU_22)) * 6.5))) * dec_2948)))), ref _ic2949[799]);
SetC(E_2945, "sq", Add((GetC(E_2945, "sq", ref _ic2949[800]) is var _t2951 && Truthy(_t2951) ? _t2951 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_2944) * ToNum(TAU_22)) * 13D))) * dec_2948)))), ref _ic2949[801]);
SetC(E_2945, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_2944) * ToNum(TAU_22)) * 6.5))))), ref _ic2949[802]);
SetC(E_2945, "earR", ((V)((-ToNum(GetC(E_2945, "earL", ref _ic2949[803]))))), ref _ic2949[804]);
SetC(E_2945, "close", ((V)(1D)), ref _ic2949[805]);
SetC(E_2945, "open", ((V)(0.3)), ref _ic2949[806]);
SetC(fr_2943, "flT", ((V)((ToNum((GetC(fr_2943, "flT", ref _ic2949[807]) is var _t2952 && Truthy(_t2952) ? _t2952 : ((V)(0D)))) - (1D / 60D)))), ref _ic2949[808]);
if ((LeN(GetC(fr_2943, "flT", ref _ic2949[809]), 0D) && (s_2947 < 0.85))) {
double dir_2953 = 0;
SetC(fr_2943, "flT", ((V)(0.03)), ref _ic2949[810]);
dir_2953 = (LtN(Call(Rq_1651, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1663, V.Undef, Add(Add(GetC(fr_2943, "x", ref _ic2949[811]), (GetC(fr_2943, "dx", ref _ic2949[812]) is var _t2954 && Truthy(_t2954) ? _t2954 : ((V)(0D)))), ((V)((dir_2953 * 16D)))), ((V)(((Truthy(GetC(fr_2943, "in", ref _ic2949[814])) ? (WY_1603 - 24D) : (ToNum(GetC(fr_2943, "y", ref _ic2949[813])) - 44D)) + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 30D)))), ((V)((dir_2953 * (120D + (ToNum(Call(Rq_1651, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1651, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1651, V.Undef)) * 3D)))), (Truthy(GetC(fr_2943, "in", ref _ic2949[816])) ? ((V)((WY_1603 + 4D))) : Add(GetC(fr_2943, "y", ref _ic2949[815]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1715 = Fn((V _arrowThis2965, int _argc2955, V fr_2961, V q_2962, V E_2963, V i_2964, V[] _rest2956) => {
IC[] _ic2968 = _ic;
double hp_2966 = 0;
double dn_2967 = 0;
hp_2966 = (Truthy(GetC(fr_2961, "in", ref _ic2968[817])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2962) * ToNum(TAU_22)) / 0.5))), i_2964)))));
dn_2967 = (Truthy(GetC(fr_2961, "in", ref _ic2968[818])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2962) * ToNum(TAU_22)) / 0.5))), i_2964))))));
Object_assign(E_2963, Lit(ref _sh[136], _ln[136], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_2966))), ((V)((((-0.12) * hp_2966) + (0.13 * dn_2967)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2962) * 9D))), i_2964)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2962) * 14D))), i_2964))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2962) * 14D))), i_2964))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1604 - ToNum(GetC(fr_2961, "x", ref _ic2968[819]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1716 = Arr(scB_602, scF_610);
return NewObj(1).Put("update", Fn((V _self2969, int _argc2970, V dt_2976, V t_2977, V _a2974, V _a2975, V[] _rest2971) => {
MC[] _mc2980 = _mc;
IC[] _ic2986 = _ic;
double ts_2978 = 0;
V meY_2979 = default;
if (_self2969.IsNullish) _self2969 = GlobalV;
ts_2978 = ((ToNum(t_2977) - ToNum(T0p_1628)) / 1000D);
InvokeC(pre_1633, "update", ref _mc2980[373], t_2977, dt_2976, hit_1635);
if (Truthy(BIGs_1634)) {
InvokeC(BIGs_1634, "frame", ref _mc2980[374], t_2977, dt_2976);
}
if (!(Truthy(hit_1635))) {
V u_2981 = default;
V y_2982 = default;
u_2981 = Call(cl_18, V.Undef, ((V)(((ToNum(t_2977) - ToNum(fallAt_1630)) / (ToNum(hitAt_1631) - ToNum(fallAt_1630))))), ((V)(0D)), ((V)(1D)));
y_2982 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1603 + 48D))), ((V)((ToNum(u_2981) * ToNum(u_2981)))));
InvokeC(me_662, "set", ref _mc2980[375], ((V)(LX_1604)), y_2982, ((V)(128D)));
InvokeC(me_662, "rot", ref _mc2980[376], ((V)((4D * FdLibm.Sin((ts_2978 * 9D))))), ((V)(50D)), ((V)(62D)));
InvokeC(me_662, "pose", ref _mc2980[377], NewObj(6).Spread(Call(HUP_673, V.Undef, ((V)(ts_2978)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1624 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1624 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_2978 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_2978 * 19D))))))).V);
InvokeC(me_662, "hide", ref _mc2980[378], (Lt(t_2977, fallAt_1630) ? V.True : V.False));
if (Ge(t_2977, hitAt_1631)) {
hit_1635 = (true ? V.True : V.False);
InvokeC(pre_1633, "commit", ref _mc2980[379]);
Call(boom_1719, V.Undef, t_2977);
if (Truthy(BIGs_1634)) {
InvokeC(BIGs_1634, "afterBoom", ref _mc2980[380]);
}
}
} else {
double u_2983 = 0;
u_2983 = ((ToNum(t_2977) - ToNum(hitAt_1631)) / 1000D);
InvokeC(me_662, "rot", ref _mc2980[381], ((V)(0D)));
InvokeC(GetI(rings_1619, 0), "setAttribute", ref _mc2980[382], ((V)("opacity")), ((V)(((u_2983 < POP_1650) ? 0D : 0.85))));
if ((u_2983 < HSTOP_1640)) {
InvokeC(me_662, "hide", ref _mc2980[383], (false ? V.True : V.False));
InvokeC(me_662, "set", ref _mc2980[384], ((V)(LX_1604)), ((V)((WY_1603 + 30D))), ((V)(128D)));
InvokeC(me_662, "pose", ref _mc2980[385], Lit(ref _sh[137], _ln[137], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_2983 < POP_1650)) {
InvokeC(me_662, "hide", ref _mc2980[386], (true ? V.True : V.False));
} else {
double q_2984 = 0;
V E_2985 = default;
q_2984 = (u_2983 - POP_1650);
E_2985 = Lit(ref _sh[138], _ln[138], ((V)(1D)), ((V)(1D)));
InvokeC(me_662, "hide", ref _mc2980[387], (false ? V.True : V.False));
InvokeC(me_662, "set", ref _mc2980[388], ((V)(LX_1604)), ((V)((((WY_1603 + 36D) + (FdLibm.Sin((u_2983 * 3D)) * 2D)) + ((q_2984 < 0.22) ? ((0.22 - q_2984) * 60D) : 0D)))), ((V)(128D)));
if ((q_2984 < 0.22)) {
Object_assign(E_2985, Lit(ref _sh[139], _ln[139], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_2984 < 0.34)) {
Object_assign(E_2985, Lit(ref _sh[140], _ln[140], ((V)(((0.2 * (0.34 - q_2984)) / 0.12))), ((V)(0.8))));
} else {
if ((q_2984 < 0.89)) {
Call(shakeOff_1714, V.Undef, (GetC(me_662, "fr", ref _ic2986[820]) is var _t2987 && Truthy(_t2987) ? _t2987 : SetC(me_662, "fr", Lit(ref _sh[141], _ln[141], ((V)(LX_1604)), ((V)(1D))), ref _ic2986[821])), ((V)((q_2984 - 0.34))), E_2985);
} else {
Call(laugh_1715, V.Undef, Lit(ref _sh[142], _ln[142], ((V)((LX_1604 - 1D))), ((V)(1D))), ((V)((q_2984 - 0.89))), E_2985, ((V)(0D)));
}
}
}
InvokeC(me_662, "pose", ref _mc2980[389], E_2985);
}
}
}
if (Truthy(hit_1635)) {
double u_2988 = 0;
V wy_2989 = default;
V sh_2990 = default;
double sx_2991 = 0;
double sy_2992 = 0;
u_2988 = ((ToNum(t_2977) - ToNum(hitAt_1631)) / 1000D);
Call(splashUpd_1676, V.Undef, ((V)(u_2988)), dt_2976);
InvokeC(GetC(fx_1632, "sheets", ref _ic2986[825]), "forEach", ref _mc2980[392], Fn((V _arrowThis3000, int _argc2993, V q_2999, V _a2996, V _a2997, V _a2998, V[] _rest2994) => {
MC[] _mc3004 = _mc;
IC[] _ic3003 = _ic;
V w_3001 = default;
V fade_3002 = default;
w_3001 = Call(cl_18, V.Undef, ((V)(((u_2988 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3002 = Call(cl_18, V.Undef, ((V)((1D - ((u_2988 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_2999, "e", ref _ic3003[823]), "setAttribute", ref _mc3004[390], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2999, "len", ref _ic3003[822])) * ToNum(w_3001)))))).S(" 999").End())));
InvokeC(GetC(q_2999, "e", ref _ic3003[824]), "setAttribute", ref _mc3004[391], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3002))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1632, "spills", ref _ic2986[831]), "forEach", ref _mc2980[397], Fn((V _arrowThis3012, int _argc3005, V q_3011, V _a3008, V _a3009, V _a3010, V[] _rest3006) => {
MC[] _mc3016 = _mc;
IC[] _ic3015 = _ic;
V w_3013 = default;
V fade_3014 = default;
w_3013 = Call(cl_18, V.Undef, ((V)(((u_2988 - ToNum(GetC(q_3011, "dl", ref _ic3015[826]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3014 = Call(cl_18, V.Undef, ((V)((1D - ((u_2988 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3011, "e", ref _ic3015[827]), "setAttribute", ref _mc3016[393], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_3013)))))).S(")").End())));
InvokeC(GetC(q_3011, "e", ref _ic3015[828]), "setAttribute", ref _mc3016[394], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3014))))));
InvokeC(GetC(q_3011, "pd", ref _ic3015[829]), "setAttribute", ref _mc3016[395], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_3013)) * ToNum(Add(((V)(0.5)), k_1593))))))));
InvokeC(GetC(q_3011, "pd", ref _ic3015[830]), "setAttribute", ref _mc3016[396], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_3013)) * ToNum(Add(((V)(0.5)), k_1593))))))));
return default;
}, 1, "", true));
if (GtN(k_1593, 0.45)) {
V fw_3017 = default;
double fe_3018 = 0;
fw_3017 = Call(cl_18, V.Undef, ((V)(((u_2988 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3018 = (1D - Pow((1D - ToNum(fw_3017)), 3D));
InvokeC(flood_1613, "setAttribute", ref _mc2980[398], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((RX_1599 + 10D) + ((120D + (320D * (ToNum(k_1593) - 0.45))) * fe_3018))))));
InvokeC(flood_1613, "setAttribute", ref _mc2980[399], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((RY_1600 * 0.8) + ((14D + (40D * (ToNum(k_1593) - 0.45))) * fe_3018))))));
InvokeC(flood_1613, "setAttribute", ref _mc2980[400], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3017) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_2988 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1593, 0.5) && (u_2988 > 0.55)) && (u_2988 < 2.2))) {
SetC(st_674, "rainT", ((V)((ToNum((GetC(st_674, "rainT", ref _ic2986[832]) is var _t3019 && Truthy(_t3019) ? _t3019 : ((V)(0D)))) - ToNum(dt_2976)))), ref _ic2986[833]);
if (LeN(GetC(st_674, "rainT", ref _ic2986[834]), 0D)) {
SetC(st_674, "rainT", ((V)(0.03)), ref _ic2986[835]);
Invoke(ctx_582, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic2986[836]), "random", ref _mc2980[401])) * ToNum(W_585)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1593)))))), Lit(ref _sh[143], _ln[143], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1593)));
}
}
wy_2989 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_2988 * 12D)) * ToNum(k_1593)) * 5D) * FdLibm.Exp(((-u_2988) * 1.6))) + ((Max(0D, (ToNum(k_1593) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_2988 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1608, "setAttribute", ref _mc2980[402], ((V)("transform")), wy_2989);
InvokeC(waterF_1617, "setAttribute", ref _mc2980[403], ((V)("transform")), wy_2989);
InvokeC(Arr(duckG_1611, ballG_1612), "forEach", ref _mc2980[405], Fn((V _arrowThis3028, int _argc3020, V g_3026, V i_3027, V _a3024, V _a3025, V[] _rest3021) => {
MC[] _mc3031 = _mc;
double bx_3029 = 0;
double by_3030 = 0;
bx_3029 = ((((Truthy(i_3027) ? 1D : (-1D)) * 18D) * ToNum(k_1593)) * Min(1D, (u_2988 * 3D)));
by_3030 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_2988 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1593)))) * (GtN(k_1593, 0.4) ? 1D : 0.3));
InvokeC(g_3026, "setAttribute", ref _mc3031[404], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3027) ? (PX_1597 + 122D) : (PX_1597 - 112D)) + bx_3029))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1603 + 2D) + by_3030))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3030 * (Truthy(i_3027) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_2990 = Add(((u_2988 < HSTOP_1640) ? GetC(st_674, "shake", ref _ic2986[837]) : ((V)((ToNum(GetC(st_674, "shake", ref _ic2986[838])) * FdLibm.Exp(((-(u_2988 - HSTOP_1640)) * 5D)))))), ((V)((((CV_1645 > 0D) && ((u_2988 - HSTOP_1640) > CR1_1681)) ? (((CV_1645 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_2988 - HSTOP_1640) - CR1_1681)) * 8D))) : 0D))));
sx_2991 = ((ToNum(InvokeC(GV("Math", ref _ic2986[839]), "random", ref _mc2980[406])) - 0.5) * ToNum(sh_2990));
sy_2992 = ((ToNum(InvokeC(GV("Math", ref _ic2986[840]), "random", ref _mc2980[407])) - 0.5) * ToNum(sh_2990));
InvokeC(shakeG_1716, "forEach", ref _mc2980[409], Fn((V _arrowThis3039, int _argc3032, V g_3038, V _a3035, V _a3036, V _a3037, V[] _rest3033) => {
MC[] _mc3040 = _mc;
return InvokeC(g_3038, "setAttribute", ref _mc3040[408], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_2991)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_2992)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_582, "crl", ref _ic2986[841]), "style", ref _ic2986[842]), "transform", ((V)((GtN(sh_2990, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_2991 / ToNum(W_585)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_2992 / ToNum(H_586)) * 100D))))).S("%)").End() : ""))), ref _ic2986[843]);
}
meY_2979 = (!(Truthy(hit_1635)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1603 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2977) - ToNum(fallAt_1630)) / (ToNum(hitAt_1631) - ToNum(fallAt_1630))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1603)));
InvokeC(friends_669, "forEach", ref _mc2980[422], Fn((V _arrowThis3049, int _argc3041, V fr_3047, V i_3048, V _a3045, V _a3046, V[] _rest3042) => {
MC[] _mc3078 = _mc;
IC[] _ic3060 = _ic;
V c_3050 = default;
V sd_3051 = default;
double ph_3052 = 0;
V wetK_3053 = default;
V E_3054 = default;
V dx_3055 = default;
V dy_3056 = default;
V rot_3057 = default;
double u_3058 = 0;
double qh_3059 = 0;
c_3050 = GetC(fr_3047, "c", ref _ic3060[844]);
sd_3051 = GetC(fr_3047, "side", ref _ic3060[845]);
ph_3052 = (ToNum(i_3048) * 1.7);
wetK_3053 = (GetC(fr_3047, "in", ref _ic3060[846]) is var _t3061 && Truthy(_t3061) ? _t3061 : (GeN(k_1593, 0.3) ? V.True : V.False));
E_3054 = V.Undef;
dx_3055 = ((V)(0D));
dy_3056 = ((V)(0D));
rot_3057 = ((V)(0D));
u_3058 = (Truthy((hit_1635 is var _t3062 && !Truthy(_t3062) ? _t3062 : (IsFiniteV(GetC(fr_3047, "hitAt", ref _ic3060[848])) ? V.True : V.False))) ? ((ToNum(t_2977) - ToNum(GetC(fr_3047, "hitAt", ref _ic3060[847]))) / 1000D) : (-1D));
qh_3059 = (Truthy(hit_1635) ? ((ToNum(t_2977) - ToNum(hitAt_1631)) / 1000D) : (-1D));
if (((!(Truthy(hit_1635)) || (u_3058 < 0D)) || !(Truthy(GetC(fr_3047, "wetOn", ref _ic3060[849]))))) {
if (Truthy((hit_1635 is var _t3063 && !Truthy(_t3063) ? _t3063 : (!(Truthy(wetK_3053)) ? V.True : V.False)))) {
Call(laugh_1715, V.Undef, fr_3047, ((V)(qh_3059)), (E_3054 = NewObj(0).V), i_3048);
if ((qh_3059 < POP_1650)) {
Object_assign(E_3054, Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1604 - ToNum(GetC(fr_3047, "x", ref _ic3060[850]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3064 = default;
double hp_3065 = 0;
V lu_3066 = default;
brace_3064 = (Truthy(wetK_3053) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1635) ? (((CV_1645 >= 1D) && !(Truthy(GetC(fr_3047, "in", ref _ic3060[852])))) ? ((((ToNum(t_2977) - ToNum(hitAt_1631)) / 1000D) - HSTOP_1640) - CBR_1682) : (0.3 + ((ToNum(t_2977) - ToNum(GetC(fr_3047, "hitAt", ref _ic3060[851]))) / 1000D))) : (((CV_1645 >= 1D) && !(Truthy(GetC(fr_3047, "in", ref _ic3060[853])))) ? (-1D) : (((ToNum(t_2977) - ToNum(hitAt_1631)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3065 = Max(0D, FdLibm.Sin(((ts_2978 * 10D) + ph_3052)));
lu_3066 = (Truthy(((hit_1635 is var _t3067 && !Truthy(_t3067) ? _t3067 : ((CV_1645 > 0D) ? V.True : V.False)) is var _t3068 && !Truthy(_t3068) ? _t3068 : (!(Truthy(GetC(fr_3047, "in", ref _ic3060[854]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_2977) - ToNum(hitAt_1631)) / 1000D) - HSTOP_1640) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3054 = Lit(ref _sh[145], _ln[145], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1604 - ToNum(GetC(fr_3047, "x", ref _ic3060[855]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1597 - ToNum(GetC(fr_3047, "x", ref _ic3060[856]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3066), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_2979) - (ToNum(GetC(fr_3047, "y", ref _ic3060[857])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3066)) * (1D - ToNum(brace_3064))))), ((V)(((1D - ToNum(brace_3064)) * (1D - ToNum(lu_3066))))), ((V)(((1D - ToNum(brace_3064)) * (1D - ToNum(lu_3066))))), ((V)((((0.6 + (0.4 * ToNum(lu_3066))) * (1D - ToNum(brace_3064))) + (0.35 * ToNum(brace_3064))))), ((V)((0.95 * ToNum(brace_3064)))), ((V)((Truthy(GetC(fr_3047, "in", ref _ic3060[858])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_2978 * 10D) + ph_3052)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_2978 * 10D) + ph_3052)))))), ((V)((Truthy(GetC(fr_3047, "in", ref _ic3060[859])) ? 0D : (((9D * hp_3065) * (1D - ToNum(brace_3064))) * (1D - (0.7 * ToNum(lu_3066))))))), ((V)((((Truthy(GetC(fr_3047, "in", ref _ic3060[860])) ? (0.04 * FdLibm.Sin(((ts_2978 * 9D) + ph_3052))) : ((hp_3065 > 0.15) ? ((-0.08) * hp_3065) : ((0.12 * (0.15 - hp_3065)) / 0.15))) * (1D - ToNum(brace_3064))) + (0.2 * ToNum(brace_3064))))), ((V)((((Truthy(GetC(fr_3047, "in", ref _ic3060[861])) ? (6D * FdLibm.Sin(((ts_2978 * 7D) + ph_3052))) : 0D) * (1D - ToNum(brace_3064))) + ((9D * ToNum(sd_3051)) * ToNum(brace_3064))))));
}
} else {
if (Truthy(GetC(fr_3047, "in", ref _ic3060[862]))) {
E_3054 = Lit(ref _sh[146], _ln[146], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3047, "knock", ref _ic3060[863]))) {
double F_3069 = 0;
double Hf_3070 = 0;
F_3069 = (0.55 + (0.45 * Min(1D, ToNum(k_1593))));
Hf_3070 = (80D + (220D * ToNum(k_1593)));
if ((u_3058 < F_3069)) {
double a_3071 = 0;
a_3071 = (u_3058 / F_3069);
dy_3056 = ((V)(((((-Hf_3070) * 4D) * a_3071) * (1D - a_3071))));
rot_3057 = ((V)(((16D * ToNum(sd_3051)) * FdLibm.Sin((a_3071 * System.Math.PI)))));
Object_assign(E_3054, Lit(ref _sh[147], _ln[147], ((V)(((a_3071 < 0.5) ? ((-0.24) * (1D - (2D * a_3071))) : ((-0.14) * ((2D * a_3071) - 1D))))), ((V)(((720D * a_3071) * ToNum(sd_3051)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3071 > 0.25) && (a_3071 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3058 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3058 * 30D)))))), ((V)(((a_3071 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3072 = 0;
q_3072 = (u_3058 - F_3069);
if (!(Truthy(GetC(fr_3047, "dunk", ref _ic3060[864])))) {
SetC(fr_3047, "dunk", ((V)(1D)), ref _ic3060[865]);
Call(land_1666, V.Undef, GetC(fr_3047, "x", ref _ic3060[866]), ((V)((WY_1603 + 2D))));
Call(land_1666, V.Undef, ((V)((ToNum(GetC(fr_3047, "x", ref _ic3060[867])) - 20D))), ((V)((WY_1603 + 4D))));
{
double j_3073 = 0;
j_3073 = 0D;
while (true) {
if (!((j_3073 < 10D))) break;
double a2_3075 = 0;
double sp_3076 = 0;
a2_3075 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1651, V.Undef)) - 0.5) * 2.2));
sp_3076 = (140D + (ToNum(Call(Rq_1651, V.Undef)) * 160D));
Call(spawn_1663, V.Undef, Add(GetC(fr_3047, "x", ref _ic3060[868]), ((V)((FdLibm.Cos(a2_3075) * 10D)))), ((V)((WY_1603 - 4D))), ((V)((FdLibm.Cos(a2_3075) * sp_3076))), ((V)((FdLibm.Sin(a2_3075) * sp_3076))), ((V)((2.5 + (ToNum(Call(Rq_1651, V.Undef)) * 3D)))), ((V)(((WY_1603 - 6D) + (ToNum(Call(Rq_1651, V.Undef)) * 20D)))));
j_3073++;
}
}
}
dy_3056 = ((V)(((q_3072 < 0.14) ? ((34D * q_3072) / 0.14) : (34D * Max(0D, (1D - ((q_3072 - 0.14) / 0.22)))))));
if ((q_3072 < 0.36)) {
Object_assign(E_3054, Lit(ref _sh[148], _ln[148], ((V)(((q_3072 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3072 < 0.5)) {
Object_assign(E_3054, Lit(ref _sh[149], _ln[149], ((V)(((0.15 * (0.5 - q_3072)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3072 < 1.05)) {
Call(shakeOff_1714, V.Undef, fr_3047, ((V)((q_3072 - 0.5))), E_3054);
} else {
Call(laugh_1715, V.Undef, fr_3047, ((V)((q_3072 - 1.05))), E_3054, i_3048);
}
}
}
}
} else {
if ((u_3058 < 0.12)) {
Object_assign(E_3054, Lit(ref _sh[150], _ln[150], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3051))))));
} else {
if ((u_3058 < 0.6)) {
Object_assign(E_3054, Lit(ref _sh[151], _ln[151], ((V)((0.28 * Max(0D, (1D - ((u_3058 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3051)) * (1D - ((u_3058 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3058 * 20D)))))));
} else {
if ((u_3058 < 1.15)) {
Call(shakeOff_1714, V.Undef, fr_3047, ((V)((u_3058 - 0.6))), E_3054);
} else {
Call(laugh_1715, V.Undef, fr_3047, ((V)((u_3058 - 1.15))), E_3054, i_3048);
}
}
}
}
InvokeC(GetK(rings_1619, (GetC(fr_3047, "ri", ref _ic3060[869]) is var _t3077 && Truthy(_t3077) ? _t3077 : ((V)(1D)))), "setAttribute", ref _mc3078[410], ((V)("opacity")), ((V)((LtN(dy_3056, (-12D)) ? 0D : 0.85))));
} else {
double pw_3079 = 0;
E_3054 = Lit(ref _sh[152], _ln[152], ((V)(Max(0D, (1D - (Max(0D, (u_3058 - 2D)) * 0.3))))));
if (Truthy(BIG_1626)) {
double D2_3080 = 0;
double GU_3081 = 0;
D2_3080 = (ToNum(sd_3051) * 34D);
GU_3081 = Max(1.2, (((CD_1684 - CR1_1681) + 0.06) + 0.45));
if ((u_3058 < 0.35)) {
double a_3082 = 0;
double e_3083 = 0;
a_3082 = (u_3058 / 0.35);
e_3083 = (1D - ((1D - a_3082) * (1D - a_3082)));
dx_3055 = ((V)((D2_3080 * e_3083)));
dy_3056 = ((V)(((-26D) * FdLibm.Sin((a_3082 * System.Math.PI)))));
rot_3057 = ((V)(((ToNum(sd_3051) * 86D) * e_3083)));
Object_assign(E_3054, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3058 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3058 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3058 < GU_3081)) {
double q_3084 = 0;
q_3084 = (u_3058 - 0.35);
dx_3055 = ((V)(D2_3080));
rot_3057 = ((V)((ToNum(sd_3051) * (86D + ((7D * FdLibm.Exp(((-q_3084) * 9D))) * FdLibm.Cos((q_3084 * 30D)))))));
Object_assign(E_3054, Lit(ref _sh[154], _ln[154], ((V)(((q_3084 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3084 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3084 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3084 * 3D))))), ((V)(0.05))));
} else {
if ((u_3058 < (GU_3081 + 0.35))) {
double a_3085 = 0;
double e_3086 = 0;
a_3085 = ((u_3058 - GU_3081) / 0.35);
e_3086 = ((a_3085 * a_3085) * (3D - (2D * a_3085)));
dx_3055 = ((V)(D2_3080));
rot_3057 = ((V)(((ToNum(sd_3051) * 86D) * (1D - e_3086))));
dy_3056 = ((V)(((-20D) * FdLibm.Sin((a_3085 * System.Math.PI)))));
Object_assign(E_3054, Lit(ref _sh[155], _ln[155], ((V)(0.5)), ((V)((120D + (50D * a_3085)))), ((V)((120D + (50D * a_3085)))), ((V)(((a_3085 < 0.5) ? (-0.1) : (0.12 * (1D - a_3085)))))));
} else {
if ((u_3058 < (GU_3081 + 0.9))) {
dx_3055 = ((V)(D2_3080));
Call(shakeOff_1714, V.Undef, fr_3047, ((V)(((u_3058 - GU_3081) - 0.35))), E_3054);
} else {
dx_3055 = ((V)(D2_3080));
Call(laugh_1715, V.Undef, fr_3047, ((V)(((u_3058 - GU_3081) - 0.9))), E_3054, i_3048);
if (!(Truthy(GetC(fr_3047, "said", ref _ic3060[870])))) {
SetC(fr_3047, "said", ((V)(1D)), ref _ic3060[871]);
InvokeC(BIGs_1634, "say", ref _mc3078[411], Add(GetC(fr_3047, "x", ref _ic3060[872]), ((V)(D2_3080))), ((V)((ToNum(GetC(fr_3047, "y", ref _ic3060[873])) - 150D))), ((V)((Truthy(i_3048) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3047, "knock", ref _ic3060[874]))) {
double F_3087 = 0;
double D2_3088 = 0;
F_3087 = 0.5;
D2_3088 = (ToNum(sd_3051) * (20D + (40D * ToNum(k_1593))));
if ((u_3058 < F_3087)) {
double a_3089 = 0;
a_3089 = (u_3058 / F_3087);
dx_3055 = ((V)((D2_3088 * (1D - ((1D - a_3089) * (1D - a_3089))))));
dy_3056 = ((V)(((((-(30D + (30D * ToNum(k_1593)))) * 4D) * a_3089) * (1D - a_3089))));
rot_3057 = ((V)(((ToNum(sd_3051) * 22D) * FdLibm.Sin((a_3089 * System.Math.PI)))));
Object_assign(E_3054, Lit(ref _sh[156], _ln[156], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3058 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3058 * 35D)))))), ((V)(((ToNum(sd_3051) * 260D) * a_3089))), ((V)((-0.3)))));
} else {
double q_3090 = 0;
q_3090 = (u_3058 - F_3087);
dx_3055 = ((V)(D2_3088));
if ((q_3090 < 0.45)) {
Object_assign(E_3054, Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3090) * 9D))) * FdLibm.Cos((q_3090 * 30D))) + 0.04))), ((V)(((ToNum(sd_3051) * 260D) * Max(0D, (1D - (q_3090 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3090 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3090 < 1D)) {
double g_3091 = 0;
g_3091 = (q_3090 - 0.45);
Object_assign(E_3054, ((g_3091 < 0.15) ? Lit(ref _sh[158], _ln[158], ((V)((1D - (g_3091 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3091 < 0.42) ? Lit(ref _sh[159], _ln[159], ((V)((20D * FdLibm.Sin((((g_3091 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[160], _ln[160], ((V)((0.18 * (1D - ((g_3091 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3090 < 1.55)) {
Call(shakeOff_1714, V.Undef, fr_3047, ((V)((q_3090 - 1D))), E_3054);
} else {
Call(laugh_1715, V.Undef, fr_3047, ((V)((q_3090 - 1.55))), E_3054, i_3048);
}
}
}
}
} else {
double D2_3092 = 0;
D2_3092 = (ToNum(sd_3051) * (10D + (14D * ToNum(k_1593))));
if ((u_3058 < 0.1)) {
dx_3055 = ((V)((((D2_3092 * 0.4) * u_3058) / 0.1)));
Object_assign(E_3054, Lit(ref _sh[161], _ln[161], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3051))))));
} else {
if ((u_3058 < 0.6)) {
double a_3093 = 0;
a_3093 = ((u_3058 - 0.1) / 0.5);
dx_3055 = ((V)((D2_3092 * (0.4 + (0.6 * (1D - ((1D - a_3093) * (1D - a_3093))))))));
Object_assign(E_3054, Lit(ref _sh[162], _ln[162], ((V)((8D * FdLibm.Sin((Min(1D, (a_3093 * 1.6)) * System.Math.PI))))), ((V)(((a_3093 < 0.3) ? (-0.12) : (0.1 * (1D - a_3093))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3051)) * (1D - a_3093)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3058 < 1.15)) {
dx_3055 = ((V)(D2_3092));
Call(shakeOff_1714, V.Undef, fr_3047, ((V)((u_3058 - 0.6))), E_3054);
} else {
dx_3055 = ((V)(D2_3092));
Call(laugh_1715, V.Undef, fr_3047, ((V)((u_3058 - 1.15))), E_3054, i_3048);
}
}
}
}
}
pw_3079 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3058 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1593))));
InvokeC(GetC(fr_3047, "pud", ref _ic3060[875]), "setAttribute", ref _mc3078[412], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_3079))))));
InvokeC(GetC(fr_3047, "pud", ref _ic3060[876]), "setAttribute", ref _mc3078[413], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_3079))))));
InvokeC(GetC(fr_3047, "pud", ref _ic3060[878]), "setAttribute", ref _mc3078[414], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_3047, "x", ref _ic3060[877]), ((V)((ToNum(dx_3055) * 0.5))))));
}
}
if (Truthy(((GetC(fr_3047, "wetOn", ref _ic3060[879]) is var _t3094 && !Truthy(_t3094) ? _t3094 : ((u_3058 >= 0D) ? V.True : V.False)) is var _t3095 && !Truthy(_t3095) ? _t3095 : ((CV_1645 < 1D) ? V.True : V.False)))) {
V w2_3096 = default;
w2_3096 = Call(cl_18, V.Undef, ((V)((u_3058 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3047, "slap", ref _ic3060[880]), "setAttribute", ref _mc3078[415], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3096))) * ((u_3058 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3047, "slap", ref _ic3060[883]), "setAttribute", ref _mc3078[416], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3047, "x", ref _ic3060[881]), dx_3055))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3047, "y", ref _ic3060[882]), dy_3056)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3096))))))).S(")").End())));
}
{
V PR_3097 = default;
PR_3097 = InvokeC(pre_1633, "friend", ref _mc3078[417], fr_3047, i_3048, t_2977, dt_2976);
if (Truthy(PR_3097)) {
V w_3098 = default;
V M_3099 = default;
w_3098 = GetC(PR_3097, "w", ref _ic3060[884]);
M_3099 = NewObj(0).V;
{
foreach (V _k3100 in ForInKeys(GetC(PR_3097, "E", ref _ic3060[885]))) {
V kk_3101 = default;
kk_3101 = _k3100;
SetK(M_3099, kk_3101, ((V)((ToNum(GetK(GetC(PR_3097, "E", ref _ic3060[886]), kk_3101)) * (1D - ToNum(w_3098))))));
}
}
{
foreach (V _k3102 in ForInKeys(E_3054)) {
V kk_3103 = default;
kk_3103 = _k3102;
SetK(M_3099, kk_3103, Add((GetK(M_3099, kk_3103) is var _t3104 && Truthy(_t3104) ? _t3104 : ((V)(0D))), ((V)((ToNum(GetK(E_3054, kk_3103)) * ToNum(w_3098))))));
}
}
E_3054 = M_3099;
dx_3055 = Call(lerp_19, V.Undef, GetC(PR_3097, "dx", ref _ic3060[887]), dx_3055, w_3098);
dy_3056 = Call(lerp_19, V.Undef, GetC(PR_3097, "dy", ref _ic3060[888]), dy_3056, w_3098);
rot_3057 = Call(lerp_19, V.Undef, GetC(PR_3097, "rot", ref _ic3060[889]), rot_3057, w_3098);
}
}
if (Truthy((BIGs_1634 is var _t3105 && !Truthy(_t3105) ? _t3105 : InvokeC(BIGs_1634, "own", ref _mc3078[418], fr_3047, t_2977)))) {
return default;
}
SetC(fr_3047, "dx", dx_3055, ref _ic3060[890]);
InvokeC(c_3050, "pose", ref _mc3078[419], E_3054);
InvokeC(c_3050, "rot", ref _mc3078[420], rot_3057, ((V)(50D)), ((V)(92D)));
InvokeC(c_3050, "set", ref _mc3078[421], Add(GetC(fr_3047, "x", ref _ic3060[891]), dx_3055), Add(GetC(fr_3047, "y", ref _ic3060[892]), dy_3056), GetC(fr_3047, "size", ref _ic3060[893]));
return default;
}, 2, "", true));
if (Truthy(((hit_1635 is var _t3106 && !Truthy(_t3106) ? _t3106 : (((ToNum(t_2977) - ToNum(hitAt_1631)) > Max(3300D, ((POP_1650 + ((CV_1645 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3107 && !Truthy(_t3107) ? _t3107 : (!(Truthy(GetC(st_674, "done", ref _ic2986[894]))) ? V.True : V.False)))) {
SetC(st_674, "done", ((V)(1D)), ref _ic2986[895]);
InvokeC(ctx_582, "finish", ref _mc2980[423], Lit(ref _sh[163], _ln[163], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1594))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_674, "top", ref _ic2986[896])))).S(" \u00b7 ").V(GetC(st_674, "boosts", ref _ic2986[897])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__694, V.Undef, dt_2976, t_2977);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_692 = Fn((V _self3108, int _argc3109, V dt_3115, V t_3116, V _a3113, V _a3114, V[] _rest3110) => {
MC[] _mc3129 = _mc;
IC[] _ic3128 = _ic;
V fly_3117 = default;
V fk_3118 = default;
V A_3119 = default;
V B_3120 = default;
Tup ct_3121 = default;
double sx_3122 = 0;
double sy_3123 = 0;
Tup cam_3124 = default;
V zz_3125 = default;
V tr_3126 = default;
V gv_3127 = default;
if (_self3108.IsNullish) _self3108 = GlobalV;
fly_3117 = (SEqS(GetC(st_674, "phase", ref _ic3128[898]), "fly") ? V.True : V.False);
fk_3118 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_674, "v", ref _ic3128[899])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_674, "z", Call(lerp_19, V.Undef, GetC(st_674, "z", ref _ic3128[900]), ((V)(((Z0_667 * (1D - (0.1 * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_674, "v", ref _ic3128[901])) - 40D) / 70D))), ((V)(0D)), ((V)(1D))))))) * (1D + (0.07 * ToNum(GetC(st_674, "punch", ref _ic3128[902]))))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3115)) * 6D)))))), ref _ic3128[903]);
SetC(st_674, "lc", ((V)(0D)), ref _ic3128[904]);
if (!(Truthy(fly_3117))) {
SetC(st_674, "sc", GetC(st_674, "s", ref _ic3128[905]), ref _ic3128[906]);
} else {
SetC(st_674, "sc", Call(lerp_19, V.Undef, GetC(st_674, "sc", ref _ic3128[907]), ((V)((LEN_46 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3115)) * 3D)))))), ref _ic3128[908]);
}
A_3119 = (Truthy(fly_3117) ? C0_663 : RIDE0_665);
B_3120 = (Truthy(fly_3117) ? C1_664 : RIDE1_666);
ct_3121 = new Tup(Call(lerp_19, V.Undef, GetI(A_3119, 0), GetI(B_3120, 0), fk_3118), Call(lerp_19, V.Undef, GetI(A_3119, 1), GetI(B_3120, 1), fk_3118));
SetC(st_674, "cx", Call(lerp_19, V.Undef, GetC(st_674, "cx", ref _ic3128[909]), ct_3121.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3115)) * 2.5)))))), ref _ic3128[910]);
SetC(st_674, "cy", Call(lerp_19, V.Undef, GetC(st_674, "cy", ref _ic3128[911]), ct_3121.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3115)) * 2.5)))))), ref _ic3128[912]);
sx_3122 = 0D;
sy_3123 = 0D;
if (GtN(GetC(st_674, "shake", ref _ic3128[913]), 0.2)) {
sx_3122 = (((ToNum(InvokeC(GV("Math", ref _ic3128[914]), "random", ref _mc3129[424])) - 0.5) * 2D) * ToNum(GetC(st_674, "shake", ref _ic3128[915])));
sy_3123 = (((ToNum(InvokeC(GV("Math", ref _ic3128[916]), "random", ref _mc3129[425])) - 0.5) * 2D) * ToNum(GetC(st_674, "shake", ref _ic3128[917])));
OpSetC(st_674, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3115)) * 7D)))), ref _ic3128[918]);
}
if (((SEqS(GetC(st_674, "phase", ref _ic3128[919]), "ride") || SEqS(GetC(st_674, "phase", ref _ic3128[920]), "ramp")) && GtN(GetC(st_674, "v", ref _ic3128[921]), 62D))) {
double a_3130 = 0;
a_3130 = (((ToNum(GetC(st_674, "v", ref _ic3128[922])) - 62D) / 45D) * 1.4);
sx_3122 = (sx_3122 + ((ToNum(InvokeC(GV("Math", ref _ic3128[923]), "random", ref _mc3129[426])) - 0.5) * a_3130));
sy_3123 = (sy_3123 + ((ToNum(InvokeC(GV("Math", ref _ic3128[924]), "random", ref _mc3129[427])) - 0.5) * a_3130));
}
SetC(st_674, "hc", Call(lerp_19, V.Undef, (GetC(st_674, "hc", ref _ic3128[925]) is var _t3131 && Truthy(_t3131) ? _t3131 : ((V)(0D))), ((V)((SEqS(GetC(st_674, "phase", ref _ic3128[927]), "ride") ? (0.7 * ToNum(GetC(st_674, "ha", ref _ic3128[926]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3115)) * 12D)))))), ref _ic3128[928]);
cam_3124 = CallT(Wp_29, V.Undef, GetC(st_674, "sc", ref _ic3128[929]), GetC(st_674, "lc", ref _ic3128[930]), Add(((V)((ToNum(Call(HS_61, V.Undef, GetC(st_674, "sc", ref _ic3128[931]))) - (0.15 * SH_49)))), GetC(st_674, "hc", ref _ic3128[932])));
SetC(st_674, "tx", ((V)((ToNum(Add(GetC(st_674, "cx", ref _ic3128[933]), ((V)(sx_3122)))) - (ToNum(GetC(st_674, "z", ref _ic3128[934])) * ToNum(cam_3124.Get(0)))))), ref _ic3128[935]);
SetC(st_674, "ty", ((V)((ToNum(Add(GetC(st_674, "cy", ref _ic3128[936]), ((V)(sy_3123)))) - (ToNum(GetC(st_674, "z", ref _ic3128[937])) * ToNum(cam_3124.Get(1)))))), ref _ic3128[938]);
zz_3125 = InvokeC(GetC(st_674, "z", ref _ic3128[939]), "toFixed", ref _mc3129[428], ((V)(5D)));
tr_3126 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3125).S(" 0 0 ").V(zz_3125).S(" ").V(Call(r2_20, V.Undef, GetC(st_674, "tx", ref _ic3128[940]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_674, "ty", ref _ic3128[941]))).S(")").End()));
InvokeC(wB_594, "setAttribute", ref _mc3129[429], ((V)("transform")), tr_3126);
InvokeC(wF_603, "setAttribute", ref _mc3129[430], ((V)("transform")), tr_3126);
InvokeC(wL_589, "setAttribute", ref _mc3129[431], ((V)("transform")), tr_3126);
gv_3127 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_61, V.Undef, GetC(st_674, "sc", ref _ic3128[942]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3127, GetC(st_674, "gv", ref _ic3128[943]))) {
SetC(st_674, "gv", gv_3127, ref _ic3128[944]);
SetC(GetC(skyR_593, "style", ref _ic3128[945]), "display", ((V)((GeN(gv_3127, 1D) ? "none" : ""))), ref _ic3128[946]);
InvokeC(skyR_593, "setAttribute", ref _mc3129[432], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3127))))));
SetC(GetC(wL_589, "style", ref _ic3128[947]), "display", ((V)((LeN(gv_3127, 0D) ? "none" : ""))), ref _ic3128[948]);
SetC(GetC(gLawnNear_608, "style", ref _ic3128[949]), "display", ((V)((LeN(gv_3127, 0D) ? "none" : ""))), ref _ic3128[950]);
InvokeC(gLawnNear_608, "setAttribute", ref _mc3129[433], ((V)("opacity")), gv_3127);
}
Call(ensure_636, V.Undef, GetC(st_674, "sc", ref _ic3128[951]), GetC(st_674, "z", ref _ic3128[952]));
Call(feed_644, V.Undef, GetC(st_674, "sc", ref _ic3128[953]), GetC(st_674, "z", ref _ic3128[954]));
return default;
}, 2, "camera", false);
place_693 = Fn((V _self3132, int _argc3133, V t_3139, V dt_3140, V _a3137, V _a3138, V[] _rest3134) => {
MC[] _mc3148 = _mc;
IC[] _ic3147 = _ic;
V gh_3141 = default;
V gp_3142 = default;
double air_3143 = 0;
V ride_3144 = default;
double bob_3145 = 0;
Tup p_3146 = default;
if (_self3132.IsNullish) _self3132 = GlobalV;
gh_3141 = (SEqS(GetC(st_674, "phase", ref _ic3147[958]), "fly") ? (LtN(GetC(st_674, "s", ref _ic3147[956]), LEN_46) ? Call(HS_61, V.Undef, GetC(st_674, "s", ref _ic3147[955])) : ((V)(0D))) : Call(HS_61, V.Undef, GetC(st_674, "s", ref _ic3147[957])));
gp_3142 = Call(Wp_29, V.Undef, GetC(st_674, "s", ref _ic3147[959]), GetC(st_674, "l", ref _ic3147[960]), gh_3141);
air_3143 = (ToNum(GetC(st_674, "h", ref _ic3147[961])) - ToNum(gh_3141));
InvokeC(meSh_613, "setAttribute", ref _mc3148[434], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3142)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3147[962])).S(")").End())));
InvokeC(meSh_613, "setAttribute", ref _mc3148[435], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3143 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_613, "setAttribute", ref _mc3148[436], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic3147[963]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3143 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_615 = Add(CallT(Wp_29, V.Undef, GetC(st_674, "s", ref _ic3147[964]), GetC(st_674, "l", ref _ic3147[965]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3149 in new JsIter(stands_614)) {
V o_3150 = default;
o_3150 = _k3149;
V fr_3151 = default;
fr_3151 = (Gt(GetC(o_3150, "d", ref _ic3147[966]), riderD_615) ? V.True : V.False);
if (!SEq(fr_3151, GetC(o_3150, "fr", ref _ic3147[967]))) {
Call(sortIn_616, V.Undef, o_3150, fr_3151);
}
}
}
ride_3144 = ((SEqS(GetC(st_674, "phase", ref _ic3147[968]), "ride") || SEqS(GetC(st_674, "phase", ref _ic3147[969]), "ramp")) ? V.True : V.False);
bob_3145 = (Truthy((ride_3144 is var _t3152 && !Truthy(_t3152) ? _t3152 : (LeN(GetC(st_674, "ha", ref _ic3147[971]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3139) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_674, "v", ref _ic3147[970])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3146 = CallT(scr_675, V.Undef, GetC(st_674, "s", ref _ic3147[972]), GetC(st_674, "l", ref _ic3147[973]), GetC(st_674, "h", ref _ic3147[974]));
InvokeC(me_662, "set", ref _mc3148[437], p_3146.Get(0), Add(p_3146.Get(1), ((V)(((5D + bob_3145) * ToNum(GetC(st_674, "z", ref _ic3147[975])))))), ((V)((K_53 * ToNum(GetC(st_674, "z", ref _ic3147[976]))))));
InvokeC(me_662, "rot", ref _mc3148[438], (SEqS(GetC(st_674, "phase", ref _ic3147[984]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_674, "vh", ref _ic3147[977]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_674, "phase", ref _ic3147[983]), "ramp") ? (((-(ToNum(Call(HS_61, V.Undef, GetC(st_674, "s", ref _ic3147[978]))) - SH_49)) / RH_48) * 16D) : (((SEqS(GetC(st_674, "phase", ref _ic3147[980]), "ride") && GtN(GetC(st_674, "s", ref _ic3147[981]), SD0_55)) && LtN(GetC(st_674, "s", ref _ic3147[982]), DS1_60)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_674, "s", ref _ic3147[979])) - SD0_55)) / (DS1_60 - SD0_55)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_674, "phase", ref _ic3147[985]), "fly") && GeN(GetC(st_674, "lipV", ref _ic3147[986]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3144 is var _t3153 && !Truthy(_t3153) ? _t3153 : (LeN(GetC(st_674, "ha", ref _ic3147[987]), 1D) ? V.True : V.False)) is var _t3154 && !Truthy(_t3154) ? _t3154 : (GtN(GetC(st_674, "v", ref _ic3147[988]), 42D) ? V.True : V.False)))) {
OpSetC(st_674, "trail", 1, dt_3140, ref _ic3147[989]);
if (LeN(GetC(st_674, "trail", ref _ic3147[990]), 0D)) {
Tup q_3155 = default;
SetC(st_674, "trail", ((V)(0.07)), ref _ic3147[991]);
q_3155 = CallT(scr_675, V.Undef, ((V)((ToNum(GetC(st_674, "s", ref _ic3147[992])) - 14D))), GetC(st_674, "l", ref _ic3147[993]), GetC(st_674, "h", ref _ic3147[994]));
Invoke(ctx_582, "burst", q_3155.Get(0), ((V)((ToNum(q_3155.Get(1)) - 4D))), ((V)("drop")), ((V)((2D + (GtN(GetC(st_674, "v", ref _ic3147[995]), 80D) ? 1D : 0D)))), Lit(ref _sh[164], _ln[164], ((V)((60D + (ToNum(GetC(st_674, "v", ref _ic3147[996])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
if (Truthy((ride_3144 is var _t3156 && !Truthy(_t3156) ? _t3156 : (GtN(GetC(st_674, "boostT", ref _ic3147[997]), 0D) ? V.True : V.False)))) {
OpSetC(st_674, "sparkT", 1, dt_3140, ref _ic3147[998]);
if (LeN(GetC(st_674, "sparkT", ref _ic3147[999]), 0D)) {
Tup q_3157 = default;
SetC(st_674, "sparkT", ((V)(0.05)), ref _ic3147[1000]);
q_3157 = CallT(scr_675, V.Undef, ((V)((ToNum(GetC(st_674, "s", ref _ic3147[1001])) - 10D))), GetC(st_674, "l", ref _ic3147[1002]), Add(GetC(st_674, "h", ref _ic3147[1003]), ((V)(20D))));
Invoke(ctx_582, "burst", q_3157.Get(0), q_3157.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[165], _ln[165], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__694 = Fn((V _self3158, int _argc3159, V dt_3165, V t_3166, V _a3163, V _a3164, V[] _rest3160) => {
MC[] _mc3174 = _mc;
IC[] _ic3173 = _ic;
V v_3167 = default;
V go_3168 = default;
V sk_3169 = default;
double spd_3170 = 0;
double n_3171 = 0;
Tup me0_3172 = default;
if (_self3158.IsNullish) _self3158 = GlobalV;
v_3167 = GetC(st_674, "v", ref _ic3173[1004]);
Call(meter_654, V.Undef, v_3167);
SetC(GetC(hud_612, "style", ref _ic3173[1006]), "opacity", ((V)((SEqS(GetC(st_674, "phase", ref _ic3173[1005]), "ready") ? 0D : 1D))), ref _ic3173[1007]);
if ((SEqS(GetC(st_674, "phase", ref _ic3173[1008]), "ride") || SEqS(GetC(st_674, "phase", ref _ic3173[1009]), "ramp"))) {
InvokeC(ctx_582, "timer", ref _mc3174[439], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_46 - ToNum(GetC(st_674, "s", ref _ic3173[1010]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_674, "phase", ref _ic3173[1011]), "ready") || SEqS(GetC(st_674, "phase", ref _ic3173[1012]), "pool"))) {
InvokeC(ctx_582, "timer", ref _mc3174[440], ((V)("")));
}
}
if (SEqS(GetC(st_674, "phase", ref _ic3173[1013]), "pool")) {
return default;
}
go_3168 = (((SEqS(GetC(st_674, "phase", ref _ic3173[1014]), "ride") || SEqS(GetC(st_674, "phase", ref _ic3173[1015]), "ramp")) || SEqS(GetC(st_674, "phase", ref _ic3173[1016]), "fly")) ? V.True : V.False);
sk_3169 = (Truthy(go_3168) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3167) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3170 = (((ToNum(v_3167) * KV_40) * ToNum(GetC(st_674, "z", ref _ic3173[1017]))) * 1.7);
n_3171 = Round((6D + (12D * ToNum(sk_3169))));
me0_3172 = CallT(scr_675, V.Undef, GetC(st_674, "s", ref _ic3173[1018]), GetC(st_674, "l", ref _ic3173[1019]), Add(GetC(st_674, "h", ref _ic3173[1020]), ((V)(30D))));
InvokeC(lines_656, "forEach", ref _mc3174[448], Fn((V _arrowThis3183, int _argc3175, V q_3181, V i_3182, V _a3179, V _a3180, V[] _rest3176) => {
MC[] _mc3187 = _mc;
IC[] _ic3186 = _ic;
V on_3184 = default;
double len_3185 = 0;
on_3184 = ((LtN(i_3182, n_3171) && GtN(sk_3169, 0D)) ? V.True : V.False);
OpSetC(q_3181, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3170) * ToNum(dt_3165)) * ToNum(GetC(q_3181, "n", ref _ic3186[1021]))))), ref _ic3186[1022]);
OpSetC(q_3181, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3170) * ToNum(dt_3165)) * ToNum(GetC(q_3181, "n", ref _ic3186[1023]))))), ref _ic3186[1024]);
if ((((LtN(GetC(q_3181, "x", ref _ic3186[1025]), (-120D)) || LtN(GetC(q_3181, "y", ref _ic3186[1026]), (-120D))) || Gt(GetC(q_3181, "x", ref _ic3186[1027]), Add(W_585, ((V)(200D))))) || Gt(GetC(q_3181, "y", ref _ic3186[1028]), Add(H_586, ((V)(200D)))))) {
if (Truthy(GetC(q_3181, "near", ref _ic3186[1029]))) {
SetC(q_3181, "x", Add(Add(me0_3172.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3186[1030]), "random", ref _mc3187[441])) * 160D)))), ref _ic3186[1031]);
SetC(q_3181, "y", ((V)(((ToNum(me0_3172.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3186[1032]), "random", ref _mc3187[442])) * 80D)))), ref _ic3186[1033]);
} else {
SetC(q_3181, "x", ((V)((ToNum(W_585) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3186[1034]), "random", ref _mc3187[443])) * 0.9))))), ref _ic3186[1035]);
SetC(q_3181, "y", ((V)((ToNum(H_586) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3186[1036]), "random", ref _mc3187[444])) * 1.05))))), ref _ic3186[1037]);
if (((Lt(GetC(q_3181, "x", ref _ic3186[1038]), W_585) && Lt(GetC(q_3181, "y", ref _ic3186[1039]), H_586)) && LtN(InvokeC(GV("Math", ref _ic3186[1040]), "random", ref _mc3187[445]), 0.6))) {
SetC(q_3181, "x", Add(W_585, ((V)(20D))), ref _ic3186[1041]);
}
}
}
len_3185 = ((24D + (120D * ToNum(sk_3169))) * ToNum(GetC(q_3181, "n", ref _ic3186[1042])));
InvokeC(GetC(q_3181, "e", ref _ic3186[1045]), "setAttribute", ref _mc3187[446], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3181, "x", ref _ic3186[1043]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3181, "y", ref _ic3186[1044]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3185))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3185))))).End())));
InvokeC(GetC(q_3181, "e", ref _ic3186[1047]), "setAttribute", ref _mc3187[447], ((V)("opacity")), (Truthy(on_3184) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3181, "near", ref _ic3186[1046])) ? 0.85 : 0.6) * ToNum(sk_3169))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3188 = default;
V NOTUBE_3189 = default;
mk0_3188 = GetC(ctx_582, "creature", ref _ic3190[1048]);
NOTUBE_3189 = Fn((V _arrowThis3198, int _argc3191, V I_3197, V _a3194, V _a3195, V _a3196, V[] _rest3192) => {
IC[] _ic3205 = _ic;
V D_3199 = default;
V SMf_3200 = default;
double RT_3201 = 0;
V kx_3202 = default;
double pawY_3203 = 0;
V last_3204 = default;
D_3199 = (I_3197 is var _t3206 && !Truthy(_t3206) ? _t3206 : GetC(I_3197, "D", ref _ic3205[1049]));
if (Truthy((((!(Truthy(D_3199)) || !(Truthy(GetC(D_3199, "arms", ref _ic3205[1050])))) ? V.True : V.False) is var _t3207 && Truthy(_t3207) ? _t3207 : GetC(D_3199, "wing", ref _ic3205[1051])))) {
return V.Null;
}
SMf_3200 = Fn((V _arrowThis3215, int _argc3208, V x_3214, V _a3211, V _a3212, V _a3213, V[] _rest3209) => {
x_3214 = ((V)(Max(0D, Min(1D, ToNum(x_3214)))));
return ((V)(((ToNum(x_3214) * ToNum(x_3214)) * (3D - (2D * ToNum(x_3214))))));
return default;
}, 1, "", true);
RT_3201 = 7.2;
kx_3202 = (Truthy(GetC(I_3197, "mapHand", ref _ic3205[1055])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3199, "arms", ref _ic3205[1052]), 0), "e", ref _ic3205[1053]), 0)))) / 18D)))) : (GetC(I_3197, "hkx", ref _ic3205[1054]) is var _t3216 && Truthy(_t3216) ? _t3216 : ((V)(1D))));
pawY_3203 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3199, "arms", ref _ic3205[1056]), 0), "e", ref _ic3205[1057]), 1), GetI(GetC(GetI(GetC(D_3199, "arms", ref _ic3205[1058]), 1), "e", ref _ic3205[1059]), 1))) / 2D);
last_3204 = NewObj(0).V;
return Fn((V _arrowThis3224, int _argc3217, V p_3223, V _a3220, V _a3221, V _a3222, V[] _rest3218) => {
MC[] _mc3237 = _mc;
IC[] _ic3226 = _ic;
V LP_3225 = default;
if (Truthy((GetC(I_3197, "E", ref _ic3226[1060]) is var _t3227 && !Truthy(_t3227) ? _t3227 : GetC(GetC(I_3197, "E", ref _ic3226[1061]), "armT", ref _ic3226[1062])))) {
InvokeC(GetC(GetC(I_3197, "E", ref _ic3226[1067]), "armT", ref _ic3226[1068]), "forEach", ref _mc3237[449], Fn((V _arrowThis3235, int _argc3228, V e_3234, V _a3231, V _a3232, V _a3233, V[] _rest3229) => {
IC[] _ic3236 = _ic;
if (!SEqS(GetC(GetC(e_3234, "style", ref _ic3236[1063]), "display", ref _ic3236[1064]), "none")) {
SetC(GetC(e_3234, "style", ref _ic3236[1065]), "display", ((V)("none")), ref _ic3236[1066]);
}
return default;
}, 1, "", true));
}
p_3223 = Object_assign(NewObj(0).V, (p_3223 is var _t3238 && Truthy(_t3238) ? _t3238 : NewObj(0).V));
LP_3225 = (GetC(I_3197, "lastP", ref _ic3226[1069]) is var _t3239 && Truthy(_t3239) ? _t3239 : NewObj(0).V);
InvokeC(GetC(D_3199, "arms", ref _ic3226[1082]), "forEach", ref _mc3237[451], Fn((V _arrowThis3247, int _argc3240, V a_3246, V _a3243, V _a3244, V _a3245, V[] _rest3241) => {
MC[] _mc3278 = _mc;
IC[] _ic3268 = _ic;
V Lf_3248 = default;
V kA_3249 = default;
V kX_3250 = default;
V kY_3251 = default;
double av_3252 = 0;
double wr_3253 = 0;
double ang_3254 = 0;
double cs_3255 = 0;
double sn_3256 = 0;
V px_3257 = default;
V py_3258 = default;
double vx_3259 = 0;
double vy_3260 = 0;
double cx_3261 = 0;
V cy_3262 = default;
double sx_3263 = 0;
V sy_3264 = default;
double dx_3265 = 0;
double dy_3266 = 0;
double L_3267 = 0;
Lf_3248 = (LtN(GetC(a_3246, "side", ref _ic3268[1070]), 0D) ? V.True : V.False);
kA_3249 = ((V)((Truthy(Lf_3248) ? "armL" : "armR")));
kX_3250 = ((V)((Truthy(Lf_3248) ? "hLx" : "hRx")));
kY_3251 = ((V)((Truthy(Lf_3248) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3223, kX_3250) is var _t3269 && Truthy(_t3269) ? _t3269 : GetK(p_3223, kY_3251)))) {
return default;
}
av_3252 = (ToNum(Add((GetK(p_3223, kA_3249) is var _t3270 && Truthy(_t3270) ? _t3270 : ((V)(0D))), (GetK(LP_3225, kA_3249) is var _t3271 && Truthy(_t3271) ? _t3271 : ((V)(0D))))) - ToNum((GetK(last_3204, kA_3249) is var _t3272 && Truthy(_t3272) ? _t3272 : ((V)(0D)))));
wr_3253 = H3273((System.Math.Abs(av_3252) / 45D));
ang_3254 = ((((Truthy(Lf_3248) ? av_3252 : (-av_3252)) + (((Truthy(Lf_3248) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3246, "e", ref _ic3268[1071]), 4))) * wr_3253)) * System.Math.PI) / 180D);
cs_3255 = FdLibm.Cos(ang_3254);
sn_3256 = FdLibm.Sin(ang_3254);
px_3257 = GetI(GetC(a_3246, "pivot", ref _ic3268[1072]), 0);
py_3258 = GetI(GetC(a_3246, "pivot", ref _ic3268[1073]), 1);
vx_3259 = (ToNum(GetI(GetC(a_3246, "e", ref _ic3268[1074]), 0)) - ToNum(px_3257));
vy_3260 = (ToNum(GetI(GetC(a_3246, "e", ref _ic3268[1075]), 1)) - ToNum(py_3258));
cx_3261 = (((ToNum(Add(px_3257, ((V)((vx_3259 * cs_3255))))) - (vy_3260 * sn_3256)) + (ToNum((GetC(I_3197, "ed", ref _ic3268[1076]) is var _t3274 && Truthy(_t3274) ? _t3274 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3197, "mapHand", ref _ic3268[1078])) ? ((ToNum(GetC(a_3246, "side", ref _ic3268[1077])) * 7D) * wr_3253) : 0D));
cy_3262 = Add(Add(py_3258, ((V)((vx_3259 * sn_3256)))), ((V)((vy_3260 * cs_3255))));
sx_3263 = (ToNum(px_3257) - (ToNum(GetC(a_3246, "side", ref _ic3268[1079])) * 1.2));
sy_3264 = Add(py_3258, ((V)(1.5)));
dx_3265 = (cx_3261 - sx_3263);
dy_3266 = (ToNum(cy_3262) - ToNum(sy_3264));
L_3267 = Hypot(dx_3265, dy_3266);
if ((L_3267 > RT_3201)) {
double f_3275 = 0;
double ox_3276 = 0;
double oy_3277 = 0;
f_3275 = (RT_3201 / L_3267);
ox_3276 = ((sx_3263 + (dx_3265 * f_3275)) - cx_3261);
oy_3277 = (ToNum(Add(sy_3264, ((V)((dy_3266 * f_3275))))) - ToNum(cy_3262));
SetK(p_3223, kX_3250, ((V)((ox_3276 / ToNum(kx_3202)))));
SetK(p_3223, kY_3251, ((V)((Truthy((GetC(I_3197, "mapHand", ref _ic3268[1080]) is var _t3279 && !Truthy(_t3279) ? _t3279 : GetC(I_3197, "toM", ref _ic3268[1081]))) ? (ToNum(GetI(InvokeC(I_3197, "toM", ref _mc3278[450], ((V)(0D)), ((V)((pawY_3203 + oy_3277)))), 1)) - 76D) : oy_3277))));
}
return default;
}, 1, "", true));
last_3204 = Lit(ref _sh[166], _ln[166], (GetC(p_3223, "armL", ref _ic3226[1083]) is var _t3280 && Truthy(_t3280) ? _t3280 : ((V)(0D))), (GetC(p_3223, "armR", ref _ic3226[1084]) is var _t3281 && Truthy(_t3281) ? _t3281 : ((V)(0D))));
return p_3223;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_582, "creature", Fn((V _arrowThis3290, int _argc3282, V k_3288, V o_3289, V _a3286, V _a3287, V[] _rest3283) => {
MC[] _mc3292 = _mc;
IC[] _ic3293 = _ic;
V c_3291 = default;
c_3291 = InvokeC(mk0_3188, "call", ref _mc3292[452], ctx_582, k_3288, o_3289);
if (Truthy(((GetC(c_3291, "I", ref _ic3293[1085]) is var _t3294 && !Truthy(_t3294) ? _t3294 : GetC(GetC(c_3291, "I", ref _ic3293[1086]), "D", ref _ic3293[1087])) is var _t3295 && !Truthy(_t3295) ? _t3295 : GetC(GetC(GetC(c_3291, "I", ref _ic3293[1088]), "D", ref _ic3293[1089]), "wing", ref _ic3293[1090])))) {
V p0_3296 = default;
double ph_3297 = 0;
p0_3296 = InvokeC(GetC(c_3291, "pose", ref _ic3293[1091]), "bind", ref _mc3292[453], c_3291);
ph_3297 = (ToNum(InvokeC(GV("Math", ref _ic3293[1092]), "random", ref _mc3292[454])) * 6D);
SetC(c_3291, "pose", Fn((V _arrowThis3305, int _argc3298, V p_3304, V _a3301, V _a3302, V _a3303, V[] _rest3299) => {
MC[] _mc3309 = _mc;
IC[] _ic3306 = _ic;
if (Truthy((p_3304 is var _t3307 && !Truthy(_t3307) ? _t3307 : ((GtN(GetC(p_3304, "armL", ref _ic3306[1093]), 115D) || GtN(GetC(p_3304, "armR", ref _ic3306[1094]), 115D)) ? V.True : V.False)))) {
double f_3308 = 0;
f_3308 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3306[1095]), "now", ref _mc3309[455])) / 1000D) * 26D) + ph_3297))));
p_3304 = Object_assign(NewObj(0).V, p_3304);
if (GtN(GetC(p_3304, "armL", ref _ic3306[1096]), 115D)) {
SetC(p_3304, "armL", ((V)(f_3308)), ref _ic3306[1097]);
}
if (GtN(GetC(p_3304, "armR", ref _ic3306[1098]), 115D)) {
SetC(p_3304, "armR", ((V)(f_3308)), ref _ic3306[1099]);
}
}
return Call(p0_3296, V.Undef, p_3304);
return default;
}, 1, "", true), ref _ic3293[1100]);
} else {
V NT_3310 = default;
NT_3310 = (Truthy(GetC(c_3291, "I", ref _ic3293[1102])) ? Call(NOTUBE_3189, V.Undef, GetC(c_3291, "I", ref _ic3293[1101])) : V.Null);
if (Truthy(NT_3310)) {
V p0_3311 = default;
p0_3311 = InvokeC(GetC(c_3291, "pose", ref _ic3293[1103]), "bind", ref _mc3292[456], c_3291);
SetC(c_3291, "pose", Fn((V _arrowThis3319, int _argc3312, V p_3318, V _a3315, V _a3316, V _a3317, V[] _rest3313) => {
return Call(p0_3311, V.Undef, Call(NT_3310, V.Undef, p_3318));
}, 1, "", true), ref _ic3293[1104]);
if (Truthy((GetC(GetC(c_3291, "I", ref _ic3293[1105]), "E", ref _ic3293[1106]) is var _t3320 && !Truthy(_t3320) ? _t3320 : GetC(GetC(GetC(c_3291, "I", ref _ic3293[1107]), "E", ref _ic3293[1108]), "armT", ref _ic3293[1109])))) {
InvokeC(GetC(GetC(GetC(c_3291, "I", ref _ic3293[1112]), "E", ref _ic3293[1113]), "armT", ref _ic3293[1114]), "forEach", ref _mc3292[457], Fn((V _arrowThis3328, int _argc3321, V e_3327, V _a3324, V _a3325, V _a3326, V[] _rest3322) => {
IC[] _ic3329 = _ic;
return SetC(GetC(e_3327, "style", ref _ic3329[1110]), "display", ((V)("none")), ref _ic3329[1111]);
}, 1, "", true));
}
}
}
return c_3291;
return default;
}, 2, "", true), ref _ic3190[1115]);
}
{ V _t3330 = ctx_582;
if (_t3330.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3330));
{ V _t3331 = Get(_t3330, "bg");
bg_583 = _t3331; }
{ V _t3332 = Get(_t3330, "fg");
fg_584 = _t3332; }
{ V _t3333 = Get(_t3330, "W");
W_585 = _t3333; }
{ V _t3334 = Get(_t3330, "H");
H_586 = _t3334; } }
Call(css_83, V.Undef);
look_587 = (GetC(GetC(ctx_582, "G", ref _ic3190[1116]), "_opt", ref _ic3190[1117]) is var _t3335 && Truthy(_t3335) ? _t3335 : ((V)("orange")));
slideBg_588 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[167], _ln[167], ((V)((-20D))), ((V)((-20D))), Add(W_585, ((V)(40D))), Add(H_586, ((V)(40D))), ((V)("#84c35b"))), bg_583);
wL_589 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_583);
gMow_590 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
gLawn_591 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
gLawnFar_592 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_583), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3190[1118]);
{
JsStrBuf m_3336 = null;
m_3336 = JsStrBuf.Local("");
{
double s_3337 = 0;
s_3337 = (-3000D);
while (true) {
if (!((s_3337 < (LEN_46 + 3000D)))) break;
m_3336.V(Call(quad_33, V.Undef, ((V)(s_3337)), ((V)((s_3337 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3337 = (s_3337 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[168], _ln[168], ((V)(m_3336.Str)), ((V)("#8ec866"))), gMow_590);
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
meSh_613 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[172], _ln[172], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3190[1119])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3190[1120])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_600);
stands_614 = Arr();
riderD_615 = ((V)(0D));
chunks_619 = New(GV("Map", ref _ic3190[1121]));
Lp_620 = Fn((V _arrowThis3345, int _argc3339, V px_841, V _a3342, V _a3343, V _a3344, V[] _rest3340) => {
return ((V)((ToNum(px_841) / 52D)));
}, 1, "", true);
post_621 = Fn((V _arrowThis3358, int _argc3346, V L_3352, V s_3353, V l_3354, V h0_3355, V[] _rest3347) => {
IC[] _ic3359 = _ic;
V h1_3356 = default;
V w_3357 = default;
h1_3356 = (_argc3346 > 4 ? _rest3347[0] : V.Undef);
w_3357 = (_argc3346 > 5 ? _rest3347[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3353, l_3354, h0_3355))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3353, l_3354, h1_3356))).S("\" stroke=\"").V(GetC(L_3352, "postD", ref _ic3359[1122])).S("\" stroke-width=\"").V(Add((w_3357 is var _t3360 && Truthy(_t3360) ? _t3360 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3353, l_3354, h0_3355))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3353, l_3354, h1_3356))).S("\" stroke=\"").V(GetC(L_3352, "post", ref _ic3359[1123])).S("\" stroke-width=\"").V((w_3357 is var _t3361 && Truthy(_t3361) ? _t3361 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_622 = Fn((V _arrowThis3370, int _argc3362, V a_3368, V b_3369, V _a3366, V _a3367, V[] _rest3363) => {
MC[] _mc3374 = _mc;
V o_3371 = default;
V s_3372 = default;
o_3371 = Arr();
s_3372 = a_3368;
while (Lt(s_3372, b_3369)) {
double e_3373 = 0;
e_3373 = Min(ToNum(b_3369), ToNum(((LtN(s_3372, (DS1_60 + 20D)) || GtN(s_3372, (RS_47 - 20D))) ? Add(s_3372, ((V)(24D))) : b_3369)));
PushC(o_3371, ref _mc3374[458], Arr(s_3372, ((V)(e_3373))));
s_3372 = ((V)(e_3373));
}
return o_3371;
return default;
}, 2, "", true);
qh_623 = Fn((V _arrowThis3386, int _argc3375, V a_3381, V b_3382, V l0_3383, V l1_3384, V[] _rest3376) => {
MC[] _mc3399 = _mc;
V dh_3385 = default;
dh_3385 = (_argc3375 > 4 ? _rest3376[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_622, V.Undef, a_3381, b_3382), "map", ref _mc3399[459], Fn((V _arrowThis3398, int _argc3387, V _a3389, V _a3390, V _a3391, V _a3392, V[] _rest3388) => {
V x_3395 = default;
V y_3397 = default;
{ V _t3393 = ListOf(_a3389);
{ V _t3394 = GetIdx(_t3393, 0D);
x_3395 = _t3394; }
{ V _t3396 = GetIdx(_t3393, 1D);
y_3397 = _t3396; }
}
return Call(quad_33, V.Undef, x_3395, y_3397, l0_3383, l1_3384, Add(Call(HS_61, V.Undef, x_3395), dh_3385), Add(Call(HS_61, V.Undef, y_3397), dh_3385));
}, 1, "", true)), "join", ref _mc3399[460], ((V)("")));
}, 5, "", true);
strip_624 = Fn((V _arrowThis3411, int _argc3400, V a_3406, V b_3407, V l_3408, V h0_3409, V[] _rest3401) => {
MC[] _mc3424 = _mc;
V h1_3410 = default;
h1_3410 = (_argc3400 > 4 ? _rest3401[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_622, V.Undef, a_3406, b_3407), "map", ref _mc3424[461], Fn((V _arrowThis3423, int _argc3412, V _a3414, V _a3415, V _a3416, V _a3417, V[] _rest3413) => {
V x_3420 = default;
V y_3422 = default;
{ V _t3418 = ListOf(_a3414);
{ V _t3419 = GetIdx(_t3418, 0D);
x_3420 = _t3419; }
{ V _t3421 = GetIdx(_t3418, 1D);
y_3422 = _t3421; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3420, l_3408, Add(Call(HS_61, V.Undef, x_3420), h0_3409)), Call(Wp_29, V.Undef, y_3422, l_3408, Add(Call(HS_61, V.Undef, y_3422), h0_3409)), Call(Wp_29, V.Undef, y_3422, l_3408, Add(Call(HS_61, V.Undef, y_3422), h1_3410)), Call(Wp_29, V.Undef, x_3420, l_3408, Add(Call(HS_61, V.Undef, x_3420), h1_3410))));
}, 1, "", true)), "join", ref _mc3424[462], ((V)("")));
}, 5, "", true);
SHL_626 = new Tup(((V)((-3.05))), ((V)((-1.05))));
edge2_627 = Fn((V _arrowThis3435, int _argc3425, V a_3431, V b_3432, V l_3433, V dh_3434, V[] _rest3426) => {
MC[] _mc3448 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3431, l_3433, Add(Call(HS_61, V.Undef, a_3431), dh_3434)))).V(InvokeC(InvokeC(Call(spans_622, V.Undef, a_3431, b_3432), "map", ref _mc3448[463], Fn((V _arrowThis3447, int _argc3436, V _a3438, V _a3439, V _a3440, V _a3441, V[] _rest3437) => {
V x_3444 = default;
V y_3446 = default;
{ V _t3442 = ListOf(_a3438);
{ V _t3443 = GetIdx(_t3442, 0D);
x_3444 = _t3443; }
{ V _t3445 = GetIdx(_t3442, 1D);
y_3446 = _t3445; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3446, l_3433, Add(Call(HS_61, V.Undef, y_3446), dh_3434)))).End()));
}, 1, "", true)), "join", ref _mc3448[464], ((V)("")))).End()));
}, 4, "", true);
shadow_628 = Fn((V _arrowThis3457, int _argc3449, V a_3455, V b_3456, V _a3453, V _a3454, V[] _rest3450) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3455, b_3456, ((V)((ToNum(SHL_626.Get(0)) - 0.12))), Add(SHL_626.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3455, b_3456, SHL_626.Get(0), SHL_626.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_629 = Fn((V _arrowThis3466, int _argc3458, V a_3464, V b_3465, V _a3462, V _a3463, V[] _rest3459) => {
IC[] _ic3468 = _ic;
V L_3467 = default;
L_3467 = GetK(LOOK_65, look_587);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_624, V.Undef, a_3464, b_3465, ((V)(1D)), ((V)(0D)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3467, "face", ref _ic3468[1124])).S("\"/><path d=\"").V(Call(qh_623, V.Undef, a_3464, b_3465, ((V)(1D)), ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3467, "top", ref _ic3468[1125])).S("\" stroke=\"").V(GetC(L_3467, "side", ref _ic3468[1126])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3467, "ol", ref _ic3468[1129])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_627, V.Undef, a_3464, b_3465, ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3467, "ol", ref _ic3468[1127])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_627, V.Undef, a_3464, b_3465, ((V)(1D)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3467, "rim", ref _ic3468[1128])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_630 = Fn((V _arrowThis3477, int _argc3469, V a_3475, V b_3476, V _a3473, V _a3474, V[] _rest3470) => {
IC[] _ic3479 = _ic;
V L_3478 = default;
L_3478 = GetK(LOOK_65, look_587);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_624, V.Undef, a_3475, b_3476, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3478, "side", ref _ic3479[1130])).S("\"/><path d=\"").V(Call(strip_624, V.Undef, a_3475, b_3476, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3478, "under", ref _ic3479[1131]) is var _t3480 && Truthy(_t3480) ? _t3480 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3478, "under", ref _ic3479[1132])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_623, V.Undef, a_3475, b_3476, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3478, "top", ref _ic3479[1133])).S("\" stroke=\"").V(GetC(L_3478, "side", ref _ic3479[1134])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3478, "ol", ref _ic3479[1137])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_627, V.Undef, a_3475, b_3476, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_627, V.Undef, a_3475, b_3476, ((V)((-1.12))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3478, "ol", ref _ic3479[1135])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_627, V.Undef, a_3475, b_3476, ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3478, "rim", ref _ic3479[1136])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_632 = Fn((V _arrowThis3490, int _argc3481, V par_3487, V el_3488, V i_3489, V _a3486, V[] _rest3482) => {
MC[] _mc3495 = _mc;
IC[] _ic3492 = _ic;
V @ref_3491 = default;
SetC(el_3488, "_i", i_3489, ref _ic3492[1138]);
@ref_3491 = V.Null;
{
V c_3493 = default;
c_3493 = GetC(par_3487, "firstChild", ref _ic3492[1139]);
while (true) {
if (!(Truthy(c_3493))) break;
if (Gt(GetC(c_3493, "_i", ref _ic3492[1140]), i_3489)) {
@ref_3491 = c_3493;
break;
}
c_3493 = GetC(c_3493, "nextSibling", ref _ic3492[1141]);
}
}
InvokeC(par_3487, "insertBefore", ref _mc3495[465], el_3488, @ref_3491);
return el_3488;
return default;
}, 3, "", true);
cloud_633 = Fn((V _arrowThis3504, int _argc3496, V k_3502, V @base_3503, V _a3500, V _a3501, V[] _rest3497) => {
MC[] _mc3519 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3502)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3503).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3519[466], Fn((V _arrowThis3518, int _argc3505, V _a3507, V _a3508, V _a3509, V _a3510, V[] _rest3506) => {
V x_3513 = default;
V y_3515 = default;
V r_3517 = default;
{ V _t3511 = ListOf(_a3507);
{ V _t3512 = GetIdx(_t3511, 0D);
x_3513 = _t3512; }
{ V _t3514 = GetIdx(_t3511, 1D);
y_3515 = _t3514; }
{ V _t3516 = GetIdx(_t3511, 2D);
r_3517 = _t3516; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3513).S("\" cy=\"").V(y_3515).S("\" r=\"").V(r_3517).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3519[467], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_638 = Arr();
nextI_639 = 0D;
alive_640 = Arr();
sp_645 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[173], _ln[173], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_586) - 58D)).S(")").End()))), hud_612);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[174], _ln[174], ((V)((-52D))), ((V)((-50D))), ((V)(104D)), ((V)(72D)), ((V)(24D)), ((V)("#ffffff")), ((V)(0.94)), ((V)("#4a1a73")), ((V)(2.5))), sp_645);
ARC_646 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_647 = (System.Math.PI * 36D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[175], _ln[175], ARC_646, ((V)("none")), ((V)("#ece6fa")), ((V)(9D)), ((V)("round"))), sp_645);
spArc_648 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[176], _ln[176], ARC_646, ((V)("none")), ((V)("#5cc87a")), ((V)(9D)), ((V)("round")), ((V)("0 999"))), sp_645);
spTx_649 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[177], _ln[177], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#4a1a73"))), sp_645);
SetC(spTx_649, "textContent", ((V)("0")), ref _ic3190[1142]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[178], _ln[178], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#8a6ab0")), ((V)(1D))), sp_645), "textContent", ((V)("KM/H")), ref _ic3190[1143]);
tierG_650 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[179], _ln[179], ((V)("translate(0 36)"))), sp_645);
tierR_651 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[180], _ln[180], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#bfe8ff")), ((V)("#4a1a73")), ((V)(2D))), tierG_650);
tierTx_652 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[181], _ln[181], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#4a1a73"))), tierG_650);
spK_653 = (-1D);
NLINES_655 = 0D;
lines_656 = Arr();
{
double i_3520 = 0;
i_3520 = 0D;
while (true) {
if (!((i_3520 < NLINES_655))) break;
PushC(lines_656, ref _mc3522[471], Lit(ref _sh[183], _ln[183], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[182], _ln[182], ((V)("#ffffff")), ((V)((NumTruthy((i_3520 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_611), ((V)((ToNum(InvokeC(GV("Math", ref _ic3190[1144]), "random", ref _mc3522[468])) * ToNum(W_585)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3190[1145]), "random", ref _mc3522[469])) * ToNum(H_586)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3190[1146]), "random", ref _mc3522[470])) * 0.8)))), ((i_3520 < 6D) ? V.True : V.False)));
i_3520++;
}
}
flash_657 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[184], _ln[184], ((V)((-10D))), ((V)((-10D))), Add(W_585, ((V)(20D))), Add(H_586, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_584);
AU_658 = V.Null;
me_662 = InvokeC(ctx_582, "creature", ref _mc3522[472], GetC(ctx_582, "playerKey", ref _ic3190[1147]), Lit(ref _sh[185], _ln[185], ((V)(58D))));
InvokeC(me_662, "depth", ref _mc3522[473], ((V)(0D)));
C0_663 = Arr(((V)(165D)), ((V)(135D)));
C1_664 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_665 = Arr(((V)(203D)), ((V)(150D)));
RIDE1_666 = Arr(((V)(188D)), ((V)(147D)));
Z0_667 = 0.9;
tNow_668 = ((V)(0D));
friends_669 = V.Null;
pool_670 = V.Null;
dive_671 = V.Null;
WINGED_672 = (!(!(Truthy(((GetC(me_662, "I", ref _ic3190[1148]) is var _t3523 && !Truthy(_t3523) ? _t3523 : GetC(GetC(me_662, "I", ref _ic3190[1149]), "D", ref _ic3190[1150])) is var _t3524 && !Truthy(_t3524) ? _t3524 : GetC(GetC(GetC(me_662, "I", ref _ic3190[1151]), "D", ref _ic3190[1152]), "wing", ref _ic3190[1153]))))) ? V.True : V.False);
HUP_673 = Fn((V _arrowThis3532, int _argc3525, V q_3531, V _a3528, V _a3529, V _a3530, V[] _rest3526) => {
return (Truthy(WINGED_672) ? Lit(ref _sh[186], _ln[186], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3531) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3531) * 26D))))))) : Lit(ref _sh[187], _ln[187], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3531) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3531) * 13D) + 0.6))))))));
}, 1, "", true);
st_674 = Lit(ref _sh[188], _ln[188], ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_667)), ((V)(0D)), ((V)(ST0_56)), GetI(RIDE0_665, 0), GetI(RIDE0_665, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_675 = FnTup((V _arrowThis3542, int _argc3533, V s_3539, V l_3540, V h_3541, V _a3538, V[] _rest3534) => {
IC[] _ic3544 = _ic;
Tup p_3543 = default;
p_3543 = CallT(Wp_29, V.Undef, s_3539, l_3540, h_3541);
return new Tup(Add(GetC(st_674, "tx", ref _ic3544[1154]), ((V)((ToNum(GetC(st_674, "z", ref _ic3544[1155])) * ToNum(p_3543.Get(0)))))), Add(GetC(st_674, "ty", ref _ic3544[1156]), ((V)((ToNum(GetC(st_674, "z", ref _ic3544[1157])) * ToNum(p_3543.Get(1)))))));
return default;
}, 3, "", true);
pad_676 = V.Null;
drag_680 = V.Null;
api_681 = NewObj(15).Put("option", Fn((V _self3545, int _argc3546, V id_3552, V _a3549, V _a3550, V _a3551, V[] _rest3547) => {
MC[] _mc3554 = _mc;
if (_self3545.IsNullish) _self3545 = GlobalV;
look_587 = id_3552;
{
foreach (V _k3553 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc3554[474])).V)) {
V i_3555 = default;
i_3555 = _k3553;
Call(dropChunk_635, V.Undef, i_3555);
}
}
Call(buildStatic_637, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3556, int _argc3557, V _a3559, V _a3560, V _a3561, V _a3562, V[] _rest3558) => {
MC[] _mc3565 = _mc;
IC[] _ic3563 = _ic;
if (_self3556.IsNullish) _self3556 = GlobalV;
look_587 = (GetC(GetC(ctx_582, "G", ref _ic3563[1158]), "_opt", ref _ic3563[1159]) is var _t3564 && Truthy(_t3564) ? _t3564 : look_587);
Call(reset_679, V.Undef);
SetC(st_674, "phase", ((V)("ride")), ref _ic3563[1160]);
SetC(st_674, "t0", tNow_668, ref _ic3563[1161]);
InvokeC(ctx_582, "hint", ref _mc3565[475], ((V)("")));
Call(padOn_677, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc3565[476]);
Call(windOn_659, V.Undef);
Call(GV("setTimeout", ref _ic3563[1164]), V.Undef, Fn((V _arrowThis3582, int _argc3576, V _a3578, V _a3579, V _a3580, V _a3581, V[] _rest3577) => {
MC[] _mc3584 = _mc;
IC[] _ic3583 = _ic;
return ((SEqS(GetC(st_674, "phase", ref _ic3583[1163]), "ride") ? V.True : V.False) is var _t3585 && !Truthy(_t3585) ? _t3585 : InvokeC(ctx_582, "toast", ref _mc3584[478], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_585) / 2D))), ((V)((ToNum(H_586) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self3586, int _argc3587, V p_3593, V _a3590, V _a3591, V _a3592, V[] _rest3588) => {
IC[] _ic3594 = _ic;
if (_self3586.IsNullish) _self3586 = GlobalV;
drag_680 = Lit(ref _sh[189], _ln[189], GetC(p_3593, "x", ref _ic3594[1165]), GetC(p_3593, "y", ref _ic3594[1166]), GetC(st_674, "tgt", ref _ic3594[1167]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self3595, int _argc3596, V p_3602, V _a3599, V _a3600, V _a3601, V[] _rest3597) => {
IC[] _ic3604 = _ic;
double d_3603 = 0;
if (_self3595.IsNullish) _self3595 = GlobalV;
if (!(Truthy(drag_680))) {
return default;
}
d_3603 = ((ToNum(GetC(p_3602, "x", ref _ic3604[1168])) - ToNum(GetC(drag_680, "x", ref _ic3604[1169]))) - (ToNum(GetC(p_3602, "y", ref _ic3604[1170])) - ToNum(GetC(drag_680, "y", ref _ic3604[1171]))));
if ((System.Math.Abs(d_3603) > 26D)) {
Call(lane_678, V.Undef, ((V)(((d_3603 > 0D) ? 1D : (-1D)))));
SetC(drag_680, "x", GetC(p_3602, "x", ref _ic3604[1172]), ref _ic3604[1173]);
SetC(drag_680, "y", GetC(p_3602, "y", ref _ic3604[1174]), ref _ic3604[1175]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self3605, int _argc3606, V _a3608, V _a3609, V _a3610, V _a3611, V[] _rest3607) => {
if (_self3605.IsNullish) _self3605 = GlobalV;
drag_680 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self3612, int _argc3613, V k_3619, V dn_3620, V _a3617, V _a3618, V[] _rest3614) => {
double d_3621 = 0;
if (_self3612.IsNullish) _self3612 = GlobalV;
d_3621 = ((((SEqS(k_3619, "ArrowUp") || SEqS(k_3619, "ArrowRight")) || SEqS(k_3619, "w")) || SEqS(k_3619, "d")) ? 1D : ((((SEqS(k_3619, "ArrowDown") || SEqS(k_3619, "ArrowLeft")) || SEqS(k_3619, "s")) || SEqS(k_3619, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_3621))) {
return default;
}
if (Truthy(dn_3620)) {
Call(lane_678, V.Undef, ((V)(d_3621)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis3628, int _argc3622, V _a3624, V _a3625, V _a3626, V _a3627, V[] _rest3623) => {
MC[] _mc3630 = _mc;
IC[] _ic3629 = _ic;
return Lit(ref _sh[190], _ln[190], GetC(st_674, "phase", ref _ic3629[1176]), ((V)(Round(ToNum(GetC(st_674, "s", ref _ic3629[1177]))))), ((V)(ToNum(InvokeC(GetC(st_674, "l", ref _ic3629[1178]), "toFixed", ref _mc3630[479], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_674, "v", ref _ic3629[1179]), "toFixed", ref _mc3630[480], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_674, "h", ref _ic3629[1180]))))), ((V)(Round(ToNum(GetC(st_674, "top", ref _ic3629[1181]))))), GetC(st_674, "boosts", ref _ic3629[1182]), GetC(st_674, "bonks", ref _ic3629[1183]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_668) - ToNum(GetC(st_674, "t0", ref _ic3629[1184]))) / 1000D))), "toFixed", ref _mc3630[481], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_674, "k", ref _ic3629[1185]), "toFixed", ref _mc3630[482], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_674, "lipV", ref _ic3629[1186]))))), ((V)(ToNum(InvokeC(GetC(st_674, "z", ref _ic3629[1187]), "toFixed", ref _mc3630[483], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self3631, int _argc3632, V k_3638, V _a3635, V _a3636, V _a3637, V[] _rest3633) => {
IC[] _ic3639 = _ic;
if (_self3631.IsNullish) _self3631 = GlobalV;
SetC(st_674, "bot", k_3638, ref _ic3639[1188]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self3640, int _argc3641, V v_3647, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
IC[] _ic3648 = _ic;
if (_self3640.IsNullish) _self3640 = GlobalV;
SetC(st_674, "v", v_3647, ref _ic3648[1189]);
SetC(st_674, "top", ((V)(Max(ToNum(GetC(st_674, "top", ref _ic3648[1190])), ToNum(v_3647)))), ref _ic3648[1191]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis3655, int _argc3649, V _a3651, V _a3652, V _a3653, V _a3654, V[] _rest3650) => {
MC[] _mc3666 = _mc;
return InvokeC(items_638, "map", ref _mc3666[485], FnTup((V _arrowThis3663, int _argc3656, V q_3662, V _a3659, V _a3660, V _a3661, V[] _rest3657) => {
MC[] _mc3665 = _mc;
IC[] _ic3664 = _ic;
return new Tup(GetC(q_3662, "t", ref _ic3664[1192]), ((V)(Round(ToNum(GetC(q_3662, "s", ref _ic3664[1193]))))), ((V)(ToNum(InvokeC(GetC(q_3662, "l", ref _ic3664[1194]), "toFixed", ref _mc3665[484], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis3673, int _argc3667, V _a3669, V _a3670, V _a3671, V _a3672, V[] _rest3668) => {
return look_587;
}, 0, "_look", true)).Put("_ff", Fn((V _self3674, int _argc3675, V sec_3681, V _a3678, V _a3679, V _a3680, V[] _rest3676) => {
MC[] _mc3687 = _mc;
IC[] _ic3684 = _ic;
double n_3682 = 0;
double tr_3683 = 0;
if (_self3674.IsNullish) _self3674 = GlobalV;
n_3682 = Round((ToNum(sec_3681) * 60D));
tr_3683 = (ToNum(tNow_668) - ToNum(GetC(st_674, "off", ref _ic3684[1195])));
{
double i_3685 = 0;
i_3685 = 0D;
while (true) {
if (!((i_3685 < n_3682))) break;
OpSetC(st_674, "off", 0, ((V)((1000D / 60D))), ref _ic3684[1196]);
InvokeC(api_681, "update", ref _mc3687[486], ((V)((1D / 60D))), ((V)(tr_3683)));
i_3685++;
}
}
return InvokeC(api_681, "_state", ref _mc3687[487]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self3688, int _argc3689, V s_3695, V _a3692, V _a3693, V _a3694, V[] _rest3690) => {
MC[] _mc3696 = _mc;
if (_self3688.IsNullish) _self3688 = GlobalV;
InvokeC(me_662, "play", ref _mc3696[488], ((V)((GeN(s_3695, 2D) ? "happy" : "idle"))));
if (Truthy(friends_669)) {
InvokeC(friends_669, "forEach", ref _mc3696[490], Fn((V _arrowThis3704, int _argc3697, V f_3703, V _a3700, V _a3701, V _a3702, V[] _rest3698) => {
MC[] _mc3706 = _mc;
IC[] _ic3705 = _ic;
return InvokeC(GetC(f_3703, "c", ref _ic3705[1197]), "play", ref _mc3706[489], ((V)((GeN(s_3695, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self3707, int _argc3708, V _a3710, V _a3711, V _a3712, V _a3713, V[] _rest3709) => {
if (_self3707.IsNullish) _self3707 = GlobalV;
Call(windOff_661, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self3714, int _argc3715, V dt_3721, V t_3722, V _a3719, V _a3720, V[] _rest3716) => {
MC[] _mc3734 = _mc;
IC[] _ic3726 = _ic;
V L_3723 = default;
V E_3724 = default;
V fast_3725 = default;
if (_self3714.IsNullish) _self3714 = GlobalV;
t_3722 = Add(t_3722, GetC(st_674, "off", ref _ic3726[1198]));
tNow_668 = t_3722;
L_3723 = GetK(LOOK_65, look_587);
E_3724 = Lit(ref _sh[191], _ln[191], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_674, "phase", ref _ic3726[1199]), "ride") || SEqS(GetC(st_674, "phase", ref _ic3726[1200]), "ramp"))) {
double w_3727 = 0;
double nn_3728 = 0;
double hh_3729 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_674, "s", ref _ic3726[1201])) / LEN_46))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_674, "bot", ref _ic3726[1202]))) {
Call(botSteer_682, V.Undef, t_3722);
}
if (Truthy(GetC(st_674, "key", ref _ic3726[1203]))) {
SetC(st_674, "tgt", Call(cl_18, V.Undef, Add(GetC(st_674, "tgt", ref _ic3726[1204]), ((V)(((ToNum(GetC(st_674, "key", ref _ic3726[1205])) * 2.4) * ToNum(dt_3721))))), ((V)((-LMAX_43))), ((V)(LMAX_43))), ref _ic3726[1206]);
}
w_3727 = ((GtN(GetC(st_674, "stun", ref _ic3726[1207]), 0D) ? 9D : 17D) * ToNum(GetC(L_3723, "steer", ref _ic3726[1208])));
nn_3728 = Max(1D, System.Math.Ceiling((ToNum(dt_3721) / 0.008)));
hh_3729 = (ToNum(dt_3721) / nn_3728);
{
double i_3730 = 0;
i_3730 = 0D;
while (true) {
if (!((i_3730 < nn_3728))) break;
SetC(st_674, "lv", Add((GetC(st_674, "lv", ref _ic3726[1209]) is var _t3732 && Truthy(_t3732) ? _t3732 : ((V)(0D))), ((V)(((((w_3727 * w_3727) * (ToNum(GetC(st_674, "tgt", ref _ic3726[1210])) - ToNum(GetC(st_674, "l", ref _ic3726[1211])))) - ((2D * w_3727) * ToNum((GetC(st_674, "lv", ref _ic3726[1212]) is var _t3733 && Truthy(_t3733) ? _t3733 : ((V)(0D)))))) * hh_3729)))), ref _ic3726[1213]);
OpSetC(st_674, "l", 0, ((V)((ToNum(GetC(st_674, "lv", ref _ic3726[1214])) * hh_3729))), ref _ic3726[1215]);
i_3730++;
}
}
SetC(st_674, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_674, "lv", ref _ic3726[1216])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic3726[1217]);
if (LtN(GetC(st_674, "s", ref _ic3726[1218]), SD0_55)) {
SetC(st_674, "v", ((V)(Min(14D, ToNum(Add(GetC(st_674, "v", ref _ic3726[1219]), ((V)((30D * ToNum(dt_3721))))))))), ref _ic3726[1220]);
} else {
if ((LtN(GetC(st_674, "v", ref _ic3726[1221]), (VB_38 + 8D)) && LtN(GetC(st_674, "s", ref _ic3726[1222]), 1000D))) {
SetC(st_674, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_674, "v", ref _ic3726[1223]), ((V)((34D * ToNum(dt_3721))))))))), ref _ic3726[1224]);
} else {
if (LtN(GetC(st_674, "v", ref _ic3726[1225]), VB_38)) {
SetC(st_674, "v", ((V)(Min(VB_38, ToNum(Add(GetC(st_674, "v", ref _ic3726[1226]), ((V)((14D * ToNum(dt_3721))))))))), ref _ic3726[1227]);
} else {
SetC(st_674, "v", ((V)(Max(VB_38, (ToNum(GetC(st_674, "v", ref _ic3726[1228])) - (DEC_42 * ToNum(dt_3721)))))), ref _ic3726[1229]);
}
}
}
if (GtN(GetC(st_674, "mud", ref _ic3726[1230]), 0D)) {
SetC(st_674, "v", ((V)(Max((VB_38 * 0.8), (ToNum(GetC(st_674, "v", ref _ic3726[1231])) - (24D * ToNum(dt_3721)))))), ref _ic3726[1232]);
OpSetC(st_674, "mud", 1, dt_3721, ref _ic3726[1233]);
}
SetC(st_674, "v", ((V)(Min(VMAX_41, ToNum(GetC(st_674, "v", ref _ic3726[1234]))))), ref _ic3726[1235]);
SetC(st_674, "top", ((V)(Max(ToNum(GetC(st_674, "top", ref _ic3726[1236])), ToNum(GetC(st_674, "v", ref _ic3726[1237]))))), ref _ic3726[1238]);
OpSetC(st_674, "s", 0, ((V)(((ToNum(GetC(st_674, "v", ref _ic3726[1239])) * KV_40) * ToNum(dt_3721)))), ref _ic3726[1240]);
SetC(st_674, "stun", ((V)(Max(0D, (ToNum(GetC(st_674, "stun", ref _ic3726[1241])) - ToNum(dt_3721))))), ref _ic3726[1242]);
SetC(st_674, "boostT", ((V)(Max(0D, (ToNum(GetC(st_674, "boostT", ref _ic3726[1243])) - ToNum(dt_3721))))), ref _ic3726[1244]);
SetC(st_674, "punch", ((V)(Max(0D, (ToNum(GetC(st_674, "punch", ref _ic3726[1245])) - (ToNum(dt_3721) * 2.5))))), ref _ic3726[1246]);
if ((SEqS(GetC(st_674, "phase", ref _ic3726[1247]), "ride") && (GtN(GetC(st_674, "ha", ref _ic3726[1248]), 0D) || GtN(GetC(st_674, "vh", ref _ic3726[1249]), 0D)))) {
OpSetC(st_674, "vh", 1, ((V)((GA_51 * ToNum(dt_3721)))), ref _ic3726[1250]);
OpSetC(st_674, "ha", 0, ((V)((ToNum(GetC(st_674, "vh", ref _ic3726[1251])) * ToNum(dt_3721)))), ref _ic3726[1252]);
if (LeN(GetC(st_674, "ha", ref _ic3726[1253]), 0D)) {
SetC(st_674, "ha", ((V)(0D)), ref _ic3726[1254]);
SetC(st_674, "vh", ((V)(0D)), ref _ic3726[1255]);
OpSetC(st_674, "v", 0, ((V)(2D)), ref _ic3726[1256]);
InvokeSpread(ctx_582, "burst", new ArrBuilder().Spread(Call(scr_675, V.Undef, GetC(st_674, "s", ref _ic3726[1257]), GetC(st_674, "l", ref _ic3726[1258]), Call(HS_61, V.Undef, GetC(st_674, "s", ref _ic3726[1259])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[192], _ln[192], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc3734[491]);
}
}
if ((GeN(GetC(st_674, "s", ref _ic3726[1260]), RS_47) && SEqS(GetC(st_674, "phase", ref _ic3726[1261]), "ride"))) {
Call(padOn_677, V.Undef, ((V)(0D)));
SetC(st_674, "phase", ((V)("ramp")), ref _ic3726[1262]);
SetC(st_674, "ha", ((V)(0D)), ref _ic3726[1263]);
SetC(st_674, "vh", ((V)(0D)), ref _ic3726[1264]);
}
SetC(st_674, "h", Add(Call(HS_61, V.Undef, GetC(st_674, "s", ref _ic3726[1265])), GetC(st_674, "ha", ref _ic3726[1266])), ref _ic3726[1267]);
if ((!(Truthy(GetC(st_674, "toldPool", ref _ic3726[1268]))) && GtN(GetC(st_674, "s", ref _ic3726[1269]), (RS_47 - 2140D)))) {
SetC(st_674, "toldPool", ((V)(1D)), ref _ic3726[1270]);
InvokeC(ctx_582, "toast", ref _mc3734[492], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_585) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_683, V.Undef);
if (GeN(GetC(st_674, "s", ref _ic3726[1271]), LEN_46)) {
Call(launch_684, V.Undef);
}
}
if (SEqS(GetC(st_674, "phase", ref _ic3726[1272]), "fly")) {
Tup p_3735 = default;
OpSetC(st_674, "s", 0, ((V)((ToNum(GetC(st_674, "vs", ref _ic3726[1273])) * ToNum(dt_3721)))), ref _ic3726[1274]);
OpSetC(st_674, "vh", 1, ((V)((GF_52 * ToNum(dt_3721)))), ref _ic3726[1275]);
OpSetC(st_674, "h", 0, ((V)((ToNum(GetC(st_674, "vh", ref _ic3726[1276])) * ToNum(dt_3721)))), ref _ic3726[1277]);
p_3735 = CallT(scr_675, V.Undef, GetC(st_674, "s", ref _ic3726[1278]), GetC(st_674, "l", ref _ic3726[1279]), GetC(st_674, "h", ref _ic3726[1280]));
if (((LtN(p_3735.Get(1), (-90D)) || ((ToNum(t_3722) - ToNum(GetC(st_674, "tf", ref _ic3726[1281]))) > 1300D)) && !(Truthy(GetC(st_674, "tr", ref _ic3726[1282]))))) {
Call(transition_685, V.Undef);
}
}
fast_3725 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_674, "v", ref _ic3726[1283])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_674, "phase", ref _ic3726[1284]), "ready")) {
E_3724 = Lit(ref _sh[193], _ln[193], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_3722) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_3722) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_3722) / 180D))))));
} else {
if ((SEqS(GetC(st_674, "phase", ref _ic3726[1285]), "ride") || SEqS(GetC(st_674, "phase", ref _ic3726[1286]), "ramp"))) {
V sw_3736 = default;
sw_3736 = (GetC(st_674, "steer", ref _ic3726[1287]) is var _t3737 && Truthy(_t3737) ? _t3737 : ((V)(0D)));
E_3724 = Lit(ref _sh[194], _ln[194], ((V)(1D)), ((V)(((60D + (ToNum(sw_3736) * 25D)) + (ToNum(fast_3725) * 70D)))), ((V)(((60D - (ToNum(sw_3736) * 25D)) + (ToNum(fast_3725) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_674, "v", ref _ic3726[1288])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_3725) * 0.5)))), ((V)((ToNum(fast_3725) * 0.35))), ((V)((((-ToNum(sw_3736)) * 13D) + ((FdLibm.Sin((ToNum(t_3722) / 37D)) * ToNum(fast_3725)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_674, "s", ref _ic3726[1289]), SD0_55)) {
Object_assign(E_3724, Lit(ref _sh[195], _ln[195], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_3722) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_3722) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_3722) / 90D)))))));
}
if ((GtN(GetC(st_674, "boostT", ref _ic3726[1290]), 0D) || GtN(GetC(st_674, "ha", ref _ic3726[1291]), 4D))) {
Object_assign(E_3724, Lit(ref _sh[196], _ln[196], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_674, "stun", ref _ic3726[1292]), 0D)) {
double u_3738 = 0;
u_3738 = (ToNum(GetC(st_674, "stun", ref _ic3726[1293])) / 0.6);
Object_assign(E_3724, Lit(ref _sh[197], _ln[197], ((V)(((FdLibm.Sin((ToNum(t_3722) / 40D)) * 12D) * u_3738))), ((V)((0.1 * u_3738))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_674, "mud", ref _ic3726[1294]), 0D)) {
Object_assign(E_3724, Lit(ref _sh[198], _ln[198], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_674, "phase", ref _ic3726[1295]), "fly")) {
double q_3739 = 0;
q_3739 = ((ToNum(t_3722) - ToNum(GetC(st_674, "tf", ref _ic3726[1296]))) / 1000D);
E_3724 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_673, V.Undef, ((V)(q_3739)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_3739 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_3739 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_674, "phase", ref _ic3726[1297]), "dive")) {
if (Truthy(dive_671)) {
InvokeC(dive_671, "update", ref _mc3734[493], dt_3721, t_3722);
}
return default;
}
if (SEqS(GetC(st_674, "phase", ref _ic3726[1298]), "pool")) {
InvokeC(pool_670, "update", ref _mc3734[494], dt_3721, t_3722);
return default;
}
InvokeC(me_662, "pose", ref _mc3734[495], E_3724);
SetC(st_674, "yaw", Call(lerp_19, V.Undef, GetC(st_674, "yaw", ref _ic3726[1299]), ((V)((58D + (SEqS(GetC(st_674, "phase", ref _ic3726[1301]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_674, "steer", ref _ic3726[1300]) is var _t3740 && Truthy(_t3740) ? _t3740 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3721)) * 6D)))))), ref _ic3726[1302]);
InvokeC(me_662, "yaw", ref _mc3734[496], GetC(st_674, "yaw", ref _ic3726[1303]));
Call(camera_692, V.Undef, dt_3721, t_3722);
Call(place_693, V.Undef, t_3722, dt_3721);
Call(hud__694, V.Undef, dt_3721, t_3722);
Call(windSet_660, V.Undef, GetC(st_674, "v", ref _ic3726[1304]), ((SEqS(GetC(st_674, "phase", ref _ic3726[1305]), "ride") || SEqS(GetC(st_674, "phase", ref _ic3726[1306]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_686 = V.Null;
NOAC_687 = (!(Truthy((GetC(GV("window", ref _ic3190[1307]), "AudioContext", ref _ic3190[1308]) is var _t3741 && Truthy(_t3741) ? _t3741 : GetC(GV("window", ref _ic3190[1309]), "webkitAudioContext", ref _ic3190[1310])))) ? V.True : V.False);
snd_688 = Fn((V _arrowThis3748, int _argc3742, V _a3744, V _a3745, V _a3746, V _a3747, V[] _rest3743) => {
MC[] _mc3750 = _mc;
IC[] _ic3749 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic3749[1311]), "getItem", ref _mc3750[497], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex3751) {
V e_3752 = default;
e_3752 = Caught(_ex3751);

}
try {
if (!(Truthy(AC2_686))) {
AC2_686 = New((GetC(GV("window", ref _ic3749[1312]), "AudioContext", ref _ic3749[1313]) is var _t3753 && Truthy(_t3753) ? _t3753 : GetC(GV("window", ref _ic3749[1314]), "webkitAudioContext", ref _ic3749[1315])));
}
if (SEqS(GetC(AC2_686, "state", ref _ic3749[1316]), "suspended")) {
InvokeC(AC2_686, "resume", ref _mc3750[498]);
}
} catch (System.Exception _ex3754) {
V e_3755 = default;
e_3755 = Caught(_ex3754);
return V.Null;
}
return AC2_686;
return default;
}, 0, "", true);
Call(reset_679, V.Undef);
Call(camera_692, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_693, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__694, V.Undef, ((V)(0D)), ((V)(0D)));
return api_681;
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
