// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H116(double d_114) { return ((d_114 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:168), called directly
        static double H1015(double px_1016) { return (px_1016 / 52D); }
        // eo (yg-slide.js:727), called directly
        static double H2494(double x_2426) { return (1D - ((1D - x_2426) * (1D - x_2426))); }
        // r4 (yg-slide.js:481), called directly
        static double H3003(double x_2989) { return (Round((x_2989 * 10000D)) / 10000D); }
        // SMf (yg-slide.js:141), called directly
        static double H3724(double x_3665) { x_3665 = Max(0D, Min(1D, x_3665)); return ((x_3665 * x_3665) * (3D - (2D * x_3665))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1448);
_mc = NewMC(508);
_sh = new Shape[225];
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
new string[] { "hs", "hw", "hh" },
new string[] { "hs", "hw", "hh" },
new string[] { "hs", "hw", "hh" },
new string[] { "hw" },
new string[] { "hw" },
new string[] { "hs", "hw" },
new string[] { "hs", "hh" },
new string[] { "bands", "top", "face", "side", "under", "ol", "rim", "gut", "seam", "shine", "deck", "post", "postD", "lane", "arrow", "boost", "hit", "steer" },
new string[] { "bands", "top", "face", "side", "under", "ol", "gut", "rim", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "bands", "top", "face", "side", "ol", "rim", "gut", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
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
new string[] { "hw", "n" },
new string[] { "transform" },
new string[] { "c", "f", "g", "src" },
new string[] { "cls", "style" },
new string[] { "cls", "style" },
new string[] { "col", "v" },
new string[] { "lane", "lv", "phase", "s", "l", "tgt", "h", "ha", "vh", "v", "top", "lc", "sc", "stun", "boostT", "punch", "nitro", "mud", "boosts", "bonks", "shake", "toldPool", "k", "fan" },
new string[] { "v", "spread" },
new string[] { "col", "v" },
new string[] { "v", "col" },
new string[] { "v" },
new string[] { "opacity" },
new string[] { "e", "s", "x", "y", "spd" },
new string[] { "bw", "top" },
new string[] { "on", "t0", "x", "y", "vx", "vy" },
new string[] { "rx", "ry", "fill", "opacity" },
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
new string[] { "lx", "htilt" },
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
new string[] { "footL", "footR" },
new string[] { "hap", "smile", "open", "armL", "armR", "lean" },
new string[] { "open", "wide", "close", "bristle", "armL", "armR", "sq", "earL", "earR" },
new string[] { "open", "wide", "close", "teary", "armL", "armR", "lean", "lx", "ly", "sq" },
new string[] { "viewBox", "preserveAspectRatio", "style" },
new string[] { "c", "fr", "x0", "y0", "xE", "sd", "say", "sayAt" },
new string[] { "c", "fr", "x0", "y0", "xE", "sd", "say", "sayAt" },
new string[] { "v", "spread", "life", "g", "k" },
new string[] { "v", "spread", "life", "g", "col", "k" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "clip-path" },
new string[] { "id" },
new string[] { "cx", "cy", "rx", "ry" },
new string[] { "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "id" },
new string[] { "x", "y", "width", "height" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity", "class" },
new string[] { "x", "y", "side", "in" },
new string[] { "x", "y", "side", "in" },
new string[] { "x", "y", "side", "in", "ri" },
new string[] { "x", "y", "side", "in", "ri" },
new string[] { "size", "wet", "hitAt", "knock", "rot", "dx", "dy", "dripT" },
new string[] { "lx", "ly", "hyaw", "pitch", "htilt" },
new string[] { "ring", "drop", "sheets", "spills" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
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
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "rx", "ry", "fill", "opacity", "transform" },
new string[] { "e", "pd", "x", "y", "dl" },
new string[] { "rx", "ry", "fill", "opacity", "transform" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity", "transform" },
new string[] { "style" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "x", "y", "width", "height", "fill", "opacity" },
new string[] { "opacity" },
new string[] { "opacity" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "e", "x", "y", "vx" },
new string[] { "r", "fill", "fill-opacity", "stroke", "stroke-width", "opacity" },
new string[] { "e", "x", "y", "vy", "ph" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "e", "x", "y", "l" },
new string[] { "u", "r", "A" },
new string[] { "u", "w", "L" },
new string[] { "u", "r", "A" },
new string[] { "style" },
new string[] { "g", "x", "t0", "v", "on" },
new string[] { "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "e", "on" },
new string[] { "opacity" },
new string[] { "d", "fill", "fill-opacity", "opacity" },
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
new string[] { "s", "l", "n" },
new string[] { "v", "dir", "spread", "life", "g" },
new string[] { "armL", "armR" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "style" },
new string[] { "data-fade" },
new string[] { "style" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "transform" },
new string[] { "stroke-dasharray" },
new string[] { "stroke-dasharray", "stroke-opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-opacity", "stroke-dasharray" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill", "letter-spacing" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap", "fill", "opacity" },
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
new string[] { "armL", "armR", "smile", "open" },
new string[] { "yaw" },
new string[] { "c", "key" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc4249 = _mc;
IC[] _ic100 = _ic;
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
double VMIN_41 = 0;
double VMAX_42 = 0;
double DEC_43 = 0;
double LMAX_44 = 0;
double RW_45 = 0;
double CS_46 = 0;
double RH_47 = 0;
double SH_48 = 0;
double WH_49 = 0;
double GA_50 = 0;
double GF_51 = 0;
double K_52 = 0;
double T0_53 = 0;
double SD0_54 = 0;
double ST0_55 = 0;
double LONG_56 = 0;
V LEN_57 = default;
double RS_58 = 0;
V SECT_59 = default;
V setLen_60 = default;
V secAt_61 = default;
double HT_62 = 0;
double DS1_63 = 0;
V HS_64 = default;
V TIERS_65 = default;
V tierOf_66 = default;
V DEF_67 = default;
V LOOK_68 = default;
V ICON_69 = default;
V pOv_70 = default;
V pRr_71 = default;
V pth_72 = default;
V ART_73 = default;
V tree_74 = default;
V bush_75 = default;
V flowers_76 = default;
V pinwheel_77 = default;
V sprinkler_78 = default;
V birdhouse_79 = default;
V shed_80 = default;
V haystack_81 = default;
V sunflower_82 = default;
V lounger_83 = default;
V umbrella_84 = default;
V ball_85 = default;
V donut_86 = default;
V fence_87 = default;
V bed_88 = default;
V css_89 = default;
css_89 = Fn((V _self90, int _argc91, V _a93, V _a94, V _a95, V _a96, V[] _rest92) => {
MC[] _mc99 = _mc;
IC[] _ic98 = _ic;
V st_97 = default;
if (_self90.IsNullish) _self90 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic98[0]), "getElementById", ref _mc99[0], ((V)("ygs-css"))))) {
return default;
}
st_97 = InvokeC(GV("document", ref _ic98[1]), "createElement", ref _mc99[1], ((V)("style")));
SetC(st_97, "id", ((V)("ygs-css")), ref _ic98[2]);
SetC(st_97, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())), ref _ic98[3]);
InvokeC(GetC(GV("document", ref _ic98[4]), "head", ref _ic98[5]), "appendChild", ref _mc99[2], st_97);
return default;
}, 0, "css", false);
YG_16 = GetC(GV("window", ref _ic100[6]), "YardGames", ref _ic100[7]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic100[8]))))) {
return Call(GV("setTimeout", ref _ic100[9]), V.Undef, go_8, ((V)(30D)));
}
{ V _t101 = YG_16;
if (_t101.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t101));
{ V _t102 = Get(_t101, "S");
S_17 = _t102; }
{ V _t103 = Get(_t101, "cl");
cl_18 = _t103; }
{ V _t104 = Get(_t101, "lerp");
lerp_19 = _t104; }
{ V _t105 = Get(_t101, "r2");
r2_20 = _t105; }
{ V _t106 = Get(_t101, "SFX");
SFX_21 = _t106; }
{ V _t107 = Get(_t101, "TAU");
TAU_22 = _t107; } }
rad_23 = Fn((V _arrowThis115, int _argc108, V d_114, V _a111, V _a112, V _a113, V[] _rest109) => {
return ((V)(((ToNum(d_114) * System.Math.PI) / 180D)));
}, 1, "", true);
FA_24 = H116(17D);
LA_25 = H116((-40D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 143D;
Wp_29 = FnTup((V _arrowThis126, int _argc117, V s_123, V l_124, V h_125, V _a122, V[] _rest118) => {
return new Tup(((V)(((ToNum(s_123) * ToNum(F_26.Get(0))) + ((ToNum(l_124) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_123) * ToNum(F_26.Get(1))) + ((ToNum(l_124) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_125 is var _t127 && Truthy(_t127) ? _t127 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis135, int _argc128, V p_134, V _a131, V _a132, V _a133, V[] _rest129) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_134, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_134, 1))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis145, int _argc136, V ds_142, V lp_143, V h_144, V _a141, V[] _rest137) => {
return new Tup(((V)(((ToNum(ds_142) * ToNum(F_26.Get(0))) + (ToNum(lp_143) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_142) * ToNum(F_26.Get(1))) + (ToNum(lp_143) * ToNum(LV_27.Get(1)))) - ToNum((h_144 is var _t146 && Truthy(_t146) ? _t146 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis154, int _argc147, V pts_153, V _a150, V _a151, V _a152, V[] _rest148) => {
MC[] _mc155 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_153, "map", ref _mc155[3], P2_30), "join", ref _mc155[4], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis168, int _argc156, V s0_162, V s1_163, V l0_164, V l1_165, V[] _rest157) => {
V h0_166 = default;
V h1_167 = default;
h0_166 = (_argc156 > 4 ? _rest157[0] : V.Undef);
h1_167 = (_argc156 > 5 ? _rest157[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_162, l0_164, h0_166), Call(Wp_29, V.Undef, s1_163, l0_164, (h1_167.IsNullish ? h0_166 : h1_167)), Call(Wp_29, V.Undef, s1_163, l1_165, (h1_167.IsNullish ? h0_166 : h1_167)), Call(Wp_29, V.Undef, s0_162, l1_165, h0_166)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis175, int _argc169, V _a171, V _a172, V _a173, V _a174, V[] _rest170) => {
double a_176 = 0;
double b_177 = 0;
double c_178 = 0;
double m_179 = 0;
double d_180 = 0;
a_176 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_177 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_178 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_179 = ((a_176 + c_178) / 2D);
d_180 = System.Math.Sqrt(((((a_176 - c_178) * (a_176 - c_178)) / 4D) + (b_177 * b_177)));
return Lit(ref _sh[0], _ln[0], ((V)(System.Math.Sqrt((m_179 + d_180)))), ((V)(System.Math.Sqrt((m_179 - d_180)))), Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_177), (a_176 - c_178)) / 2D) * 180D) / System.Math.PI)))));
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis191, int _argc181, V x_187, V y_188, V r_189, V a_190, V[] _rest182) => {
IC[] _ic192 = _ic;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_187)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_188)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_189) * ToNum(GetC(EL_34, "kx", ref _ic192[10]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_189) * ToNum(GetC(EL_34, "ky", ref _ic192[11]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic192[12])).S(" ").V(Call(r2_20, V.Undef, x_187)).S(" ").V(Call(r2_20, V.Undef, y_188)).S(")\" ").V((a_190 is var _t193 && Truthy(_t193) ? _t193 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis204, int _argc194, V hs_200, V wp_201, V wob_202, V sd_203, V[] _rest195) => {
MC[] _mc211 = _mc;
V pts_205 = default;
JsStrBuf d_206 = null;
pts_205 = Arr();
{
double i_207 = 0;
i_207 = 0D;
while (true) {
if (!((i_207 < 18D))) break;
double t_209 = 0;
double k_210 = 0;
t_209 = ((i_207 / 18D) * ToNum(TAU_22));
k_210 = ((1D + ((ToNum(wob_202) * FdLibm.Sin(ToNum(Add(((V)((t_209 * 3D))), sd_203)))) * 0.6)) + ((ToNum(wob_202) * FdLibm.Sin(((t_209 * 5D) + (ToNum(sd_203) * 2D)))) * 0.4));
PushC(pts_205, ref _mc211[5], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_209) * ToNum(hs_200)) * k_210))), ((V)(((FdLibm.Sin(t_209) * ToNum(wp_201)) * k_210))), ((V)(0D))));
i_207++;
}
}
d_206 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetI(pts_205, 0))).End());
{
double i_212 = 0;
i_212 = 0D;
while (true) {
if (!(Lt(((V)(i_212)), GetLen(pts_205)))) break;
V a_214 = default;
V b_215 = default;
V m_216 = default;
a_214 = GetIdx(pts_205, i_212);
b_215 = GetIdx(pts_205, ((i_212 + 1D) % ToNum(GetLen(pts_205))));
m_216 = Arr(((V)((ToNum(Add(GetI(a_214, 0), GetI(b_215, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_214, 1), GetI(b_215, 1))) / 2D))));
d_206.S("Q").V(Call(P2_30, V.Undef, a_214)).S(" ").V(Call(P2_30, V.Undef, m_216));
i_212++;
}
}
return ((V)(string.Concat(d_206.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis224, int _argc217, V sd_223, V _a220, V _a221, V _a222, V[] _rest218) => {
return Fn((V _arrowThis231, int _argc225, V _a227, V _a228, V _a229, V _a230, V[] _rest226) => {
return ((V)((ToNum((sd_223 = ((V)((((ToNum(sd_223) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
}, 1, "", true);
VB_38 = 40D;
LANES_39 = Arr(((V)((-0.6))), ((V)(0D)), ((V)(0.6)));
KV_40 = 10D;
VMIN_41 = 30D;
VMAX_42 = 135D;
DEC_43 = 0D;
LMAX_44 = 0.6;
RW_45 = ((0.2 * 80D) / HW_28);
CS_46 = 480D;
RH_47 = 40D;
SH_48 = 56D;
WH_49 = 40D;
GA_50 = 900D;
GF_51 = 560D;
K_52 = 80D;
T0_53 = (-150D);
SD0_54 = (-40D);
ST0_55 = (-96D);
LONG_56 = 44640D;
LEN_57 = ((V)(43200D));
RS_58 = (ToNum(LEN_57) - 370D);
SECT_59 = Arr();
setLen_60 = Fn((V _arrowThis239, int _argc232, V n_238, V _a235, V _a236, V _a237, V[] _rest233) => {
double f_240 = 0;
LEN_57 = (n_238 is var _t241 && Truthy(_t241) ? _t241 : ((V)(43200D)));
RS_58 = (ToNum(LEN_57) - 370D);
f_240 = (ToNum(LEN_57) / 43200D);
SECT_59 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)((7400D * f_240))), ((V)("garden"))), Arr(((V)((16500D * f_240))), ((V)("farm"))), Arr(((V)((26000D * f_240))), ((V)("sprinkle"))), Arr(((V)((35000D * f_240))), ((V)("final"))));
return default;
}, 1, "", true);
secAt_61 = Fn((V _arrowThis249, int _argc242, V s_248, V _a245, V _a246, V _a247, V[] _rest243) => {
V n_250 = default;
n_250 = ((V)("meadow"));
{
foreach (V _k251 in new JsIter(SECT_59)) {
V a_252 = default;
V b_253 = default;
{ V _t254 = ListOf(_k251);
{ V _t255 = GetIdx(_t254, 0D);
a_252 = _t255; }
{ V _t256 = GetIdx(_t254, 1D);
b_253 = _t256; }
}
if (Ge(s_248, a_252)) {
n_250 = b_253;
}
}
}
return n_250;
return default;
}, 1, "", true);
HT_62 = 700D;
DS1_63 = 8840D;
HS_64 = Fn((V _arrowThis264, int _argc257, V s_263, V _a260, V _a261, V _a262, V[] _rest258) => {
return ((V)((GtN(s_263, RS_58) ? (SH_48 + (RH_47 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_263) - RS_58) / (ToNum(LEN_57) - RS_58)))), ((V)(0D)), ((V)(1D)))), 2D))) : (LeN(s_263, SD0_54) ? HT_62 : (GeN(s_263, DS1_63) ? SH_48 : (SH_48 + ((HT_62 - SH_48) * (0.5 + (0.5 * FdLibm.Cos(((System.Math.PI * (ToNum(s_263) - SD0_54)) / (DS1_63 - SD0_54))))))))))));
}, 1, "", true);
TIERS_65 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_66 = Fn((V _arrowThis272, int _argc265, V v_271, V _a268, V _a269, V _a270, V[] _rest266) => {
V t_273 = default;
v_271 = ((V)(Round(ToNum(v_271))));
t_273 = GetI(TIERS_65, 0);
{
foreach (V _k274 in new JsIter(TIERS_65)) {
V q_275 = default;
q_275 = _k274;
if (Ge(v_271, GetI(q_275, 0))) {
t_273 = q_275;
}
}
}
return t_273;
return default;
}, 1, "", true);
DEF_67 = Lit(ref _sh[12], _ln[12], Lit(ref _sh[1], _ln[1], ((V)(18D)), ((V)(0.3)), ((V)(26D)), ((V)("hard"))), Lit(ref _sh[2], _ln[2], ((V)(12D)), ((V)(0.24)), ((V)(46D)), ((V)("hard"))), Lit(ref _sh[3], _ln[3], ((V)(20D)), ((V)(0.3)), ((V)(30D)), ((V)("hard"))), Lit(ref _sh[4], _ln[4], ((V)(16D)), ((V)(0.95)), ((V)(28D)), ((V)("hard"))), Lit(ref _sh[5], _ln[5], ((V)(12D)), ((V)(0.2)), ((V)(22D)), ((V)("soft"))), Lit(ref _sh[6], _ln[6], ((V)(18D)), ((V)(0.3)), ((V)(12D)), ((V)("soft"))), Lit(ref _sh[7], _ln[7], ((V)(20D)), ((V)(0.3)), ((V)(10D)), ((V)("soft"))), Lit(ref _sh[8], _ln[8], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("mud")), ((V)(1D))), Lit(ref _sh[9], _ln[9], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("boost")), ((V)(1D))), Lit(ref _sh[10], _ln[10], ((V)(30D)), ((V)(0.3)), ((V)(3D)), ((V)("gold")), ((V)(1D))), Lit(ref _sh[11], _ln[11], ((V)(40D)), ((V)(0.87)), ((V)(30D)), ((V)("ramp")), ((V)(1D))));
{
foreach (V _k276 in ForInKeys(DEF_67)) {
V k_277 = default;
k_277 = _k276;
if (LtN(GetC(GetK(DEF_67, k_277), "hw", ref _ic100[13]), 0.9)) {
OpSetC(GetK(DEF_67, k_277), "hw", 2, ((V)((80D / HW_28))), ref _ic100[14]);
}
}
}
Object_assign(GetC(DEF_67, "sand", ref _ic100[15]), Lit(ref _sh[13], _ln[13], ((V)(26D)), ((V)((30D / HW_28))), ((V)(11D))));
Object_assign(GetC(DEF_67, "leaves", ref _ic100[16]), Lit(ref _sh[14], _ln[14], ((V)(26D)), ((V)((30D / HW_28))), ((V)(8D))));
Object_assign(GetC(DEF_67, "bucket", ref _ic100[17]), Lit(ref _sh[15], _ln[15], ((V)(25D)), ((V)((28D / HW_28))), ((V)(9D))));
Object_assign(GetC(DEF_67, "slick", ref _ic100[18]), Lit(ref _sh[16], _ln[16], ((V)(0.24))));
Object_assign(GetC(DEF_67, "mud", ref _ic100[19]), Lit(ref _sh[17], _ln[17], ((V)(0.22))));
Object_assign(GetC(DEF_67, "gold", ref _ic100[20]), Lit(ref _sh[18], _ln[18], ((V)(80D)), ((V)(0.27))));
Object_assign(GetC(DEF_67, "ramp", ref _ic100[21]), Lit(ref _sh[19], _ln[19], ((V)(48D)), ((V)(36D))));
LOOK_68 = Lit(ref _sh[24], _ln[24], Lit(ref _sh[20], _ln[20], Arr(((V)("#fb8a52")), ((V)("#ff9660")), ((V)("#ff9d68")), ((V)("#ff9d68")), ((V)("#ff9660")), ((V)("#fb8a52"))), ((V)("#fff3c4")), ((V)("#ffbf3d")), ((V)("#e99a2a")), ((V)("#b9741c")), ((V)("#4b3b22")), ((V)("#ffffff")), ((V)("#ffd46a")), ((V)("#e66a35")), ((V)("#fff1e6")), ((V)("#ffc94a")), ((V)("#d5dade")), ((V)("#7d8690")), ((V)(0.8)), ((V)(0.45)), ((V)(1D)), ((V)(1D)), ((V)(1.05))), Lit(ref _sh[21], _ln[21], Arr(((V)("#f59aa0")), ((V)("#f8b47c")), ((V)("#f6d77c")), ((V)("#a0d58c")), ((V)("#88c4ec")), ((V)("#b5a3e6"))), ((V)("#fffaf1")), ((V)("#ece6f4")), ((V)("#dad2ea")), ((V)("#b8afd2")), ((V)("#4b3b22")), ((V)("#fffaf1")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffc94a")), ((V)("#f4efe6")), ((V)("#9a92b0")), ((V)(1D)), ((V)(1D)), ((V)(1.1))), Lit(ref _sh[22], _ln[22], Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e"))), ((V)("#fff2c0")), ((V)("#e8b43a")), ((V)("#cf9a24")), ((V)("#4b3b22")), ((V)("#ffffff")), ((V)("#fff2c0")), ((V)("#fff6d0")), ((V)("#ffffff")), ((V)("#f3d27a")), ((V)("#f4f6fb")), ((V)("#b9a060")), ((V)(1.12)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[23], _ln[23], Arr(((V)("#d9a066")), ((V)("#cd9358"))), ((V)("#e8b67c")), ((V)("#b47740")), ((V)("#9a6232")), ((V)("#9a6232")), ((V)("#fff2dc")), ((V)("#e2ad74")), ((V)("#a46c3a")), ((V)("#6b4426")), ((V)(1D)), ((V)(0.85)), ((V)(1D))));
ICON_69 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
pOv_70 = Fn((V _arrowThis291, int _argc278, V a_284, V b_285, V h_286, V ds_287, V[] _rest279) => {
MC[] _mc302 = _mc;
V p_292 = default;
JsStrBuf d_293 = null;
V dl_288 = default;
V wob_289 = default;
V sd_290 = default;
dl_288 = (_argc278 > 4 ? _rest279[0] : V.Undef);
wob_289 = (_argc278 > 5 ? _rest279[1] : V.Undef);
sd_290 = (_argc278 > 6 ? _rest279[2] : V.Undef);
p_292 = Arr();
{
double i_294 = 0;
i_294 = 0D;
while (true) {
if (!((i_294 < 16D))) break;
double q_296 = 0;
double k_297 = 0;
q_296 = ((i_294 / 16D) * ToNum(TAU_22));
k_297 = (1D + (ToNum((wob_289 is var _t298 && Truthy(_t298) ? _t298 : ((V)(0D)))) * FdLibm.Sin(ToNum(Add(((V)((q_296 * 3D))), (sd_290 is var _t299 && Truthy(_t299) ? _t299 : ((V)(0D))))))));
PushC(p_292, ref _mc302[6], Call(G3_31, V.Undef, Add((ds_287 is var _t300 && Truthy(_t300) ? _t300 : ((V)(0D))), ((V)(((FdLibm.Cos(q_296) * ToNum(a_284)) * k_297)))), Add((dl_288 is var _t301 && Truthy(_t301) ? _t301 : ((V)(0D))), ((V)(((FdLibm.Sin(q_296) * ToNum(b_285)) * k_297)))), h_286));
i_294++;
}
}
d_293 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(GetI(p_292, 15), 0), GetI(GetI(p_292, 0), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetI(p_292, 15), 1), GetI(GetI(p_292, 0), 1))) / 2D)))))).End());
{
double i_303 = 0;
i_303 = 0D;
while (true) {
if (!((i_303 < 16D))) break;
V q_305 = default;
V n_306 = default;
q_305 = GetIdx(p_292, i_303);
n_306 = GetIdx(p_292, ((i_303 + 1D) % 16D));
d_293.S("Q").V(Call(P2_30, V.Undef, q_305)).S(" ").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(q_305, 0), GetI(n_306, 0))) / 2D))), ((V)((ToNum(Add(GetI(q_305, 1), GetI(n_306, 1))) / 2D))))));
i_303++;
}
}
return ((V)(string.Concat(d_293.Str, "Z")));
return default;
}, 7, "", true);
pRr_71 = Fn((V _arrowThis317, int _argc307, V a_313, V b_314, V h_315, V r_316, V[] _rest308) => {
V P_318 = default;
P_318 = Fn((V _arrowThis327, int _argc319, V x_325, V y_326, V _a323, V _a324, V[] _rest320) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, x_325, y_326, h_315));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(P_318, V.Undef, Add(((V)((-ToNum(a_313)))), r_316), ((V)((-ToNum(b_314)))))).S("L").V(Call(P_318, V.Undef, ((V)((ToNum(a_313) - ToNum(r_316)))), ((V)((-ToNum(b_314)))))).S("Q").V(Call(P_318, V.Undef, a_313, ((V)((-ToNum(b_314)))))).S(" ").V(Call(P_318, V.Undef, a_313, Add(((V)((-ToNum(b_314)))), r_316))).S("L").V(Call(P_318, V.Undef, a_313, ((V)((ToNum(b_314) - ToNum(r_316)))))).S("Q").V(Call(P_318, V.Undef, a_313, b_314)).S(" ").V(Call(P_318, V.Undef, ((V)((ToNum(a_313) - ToNum(r_316)))), b_314)).S("L").V(Call(P_318, V.Undef, Add(((V)((-ToNum(a_313)))), r_316), b_314)).S("Q").V(Call(P_318, V.Undef, ((V)((-ToNum(a_313)))), b_314)).S(" ").V(Call(P_318, V.Undef, ((V)((-ToNum(a_313)))), ((V)((ToNum(b_314) - ToNum(r_316)))))).S("L").V(Call(P_318, V.Undef, ((V)((-ToNum(a_313)))), Add(((V)((-ToNum(b_314)))), r_316))).S("Q").V(Call(P_318, V.Undef, ((V)((-ToNum(a_313)))), ((V)((-ToNum(b_314)))))).S(" ").V(Call(P_318, V.Undef, Add(((V)((-ToNum(a_313)))), r_316), ((V)((-ToNum(b_314)))))).S("Z").End()));
return default;
}, 4, "", true);
pth_72 = Fn((V _arrowThis336, int _argc328, V pts_334, V a_335, V _a332, V _a333, V[] _rest329) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, pts_334)).S("\" ").V(a_335).S("/>").End()));
}, 2, "", true);
ART_73 = Lit(ref _sh[25], _ln[25], Fn((V _arrowThis343, int _argc337, V _a339, V _a340, V _a341, V _a342, V[] _rest338) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true), Fn((V _arrowThis350, int _argc344, V _a346, V _a347, V _a348, V _a349, V[] _rest345) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true), Fn((V _arrowThis357, int _argc351, V _a353, V _a354, V _a355, V _a356, V[] _rest352) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true), Fn((V _arrowThis364, int _argc358, V _a360, V _a361, V _a362, V _a363, V[] _rest359) => {
double x_365 = 0;
V a_366 = default;
V b_367 = default;
V Ln_368 = default;
x_365 = (HW_28 * 0.86);
a_366 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((-x_365))), ((V)(15D)));
b_367 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(x_365)), ((V)(15D)));
Ln_368 = Fn((V _arrowThis380, int _argc369, V p_375, V q_376, V c_377, V w_378, V[] _rest370) => {
V o_379 = default;
o_379 = (_argc369 > 4 ? _rest370[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, p_375)).S("L").V(Call(P2_30, V.Undef, q_376)).S("\" stroke=\"").V(c_377).S("\" stroke-width=\"").V(w_378).S("\" stroke-linecap=\"round\"").V((o_379 is var _t381 && Truthy(_t381) ? _t381 : ((V)("")))).S("/>").End()));
}, 5, "", true);
return ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-14D))), ((V)((-x_365))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)((-x_365))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)(x_365)), ((V)(0D))), Call(G3_31, V.Undef, ((V)((-14D))), ((V)(x_365)), ((V)(0D)))), ((V)("fill=\"#2d4a22\" opacity=\"0.18\""))), Call(Ln_368, V.Undef, a_366, b_367, ((V)("#6b3f1e")), ((V)(32D)))), Call(Ln_368, V.Undef, a_366, b_367, ((V)("#a46c3a")), ((V)(25D)))), Call(Ln_368, V.Undef, Arr(Add(GetI(a_366, 0), ((V)(3D))), ((V)((ToNum(GetI(a_366, 1)) - 9D)))), Arr(((V)((ToNum(GetI(b_367, 0)) - 3D))), ((V)((ToNum(GetI(b_367, 1)) - 9D)))), ((V)("#c48a52")), ((V)(5D)))), Call(Ln_368, V.Undef, Arr(Add(GetI(a_366, 0), ((V)(6D))), Add(GetI(a_366, 1), ((V)(5D)))), Arr(((V)((ToNum(GetI(b_367, 0)) - 6D))), Add(GetI(b_367, 1), ((V)(5D)))), ((V)("#7a4a26")), ((V)(2.2)), ((V)(" opacity=\"0.7\""))))).S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_366, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_366, 1))).S("\" rx=\"11\" ry=\"15.5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_366)).S(")\" fill=\"#f0c98e\" stroke=\"#6b3f1e\" stroke-width=\"2.4\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_366, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_366, 1))).S("\" rx=\"6\" ry=\"9\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_366)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.6\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_367, 0)) - 22D))), ((V)((ToNum(GetI(b_367, 1)) - 13D)))))).S("q4 -12 12 -10\" stroke=\"#6fbf55\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_367, 0)) - 9D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_367, 1)) - 26D))))).S("\" rx=\"5\" ry=\"3\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true), Fn((V _arrowThis388, int _argc382, V _a384, V _a385, V _a386, V _a387, V[] _rest383) => {
MC[] _mc413 = _mc;
double R0_389 = 0;
double R1_390 = 0;
double H_391 = 0;
double n_392 = 0;
V A_393 = default;
JsStrBuf s_394 = null;
V hl_395 = default;
R0_389 = 27D;
R1_390 = 11D;
H_391 = 9D;
n_392 = 10D;
A_393 = FnTup((V _arrowThis405, int _argc396, V r_402, V q_403, V h_404, V _a401, V[] _rest397) => {
return CallT(G3_31, V.Undef, ((V)((FdLibm.Cos(ToNum(q_403)) * ToNum(r_402)))), ((V)((FdLibm.Sin(ToNum(q_403)) * ToNum(r_402)))), h_404);
}, 3, "", true);
s_394 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)((R0_389 + 3D))), ((V)((R0_389 + 3D))), ((V)(0D)), ((V)(4D)), ((V)(0D)))).S("\" fill=\"#2d4a22\" opacity=\"0.15\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(R0_389)), ((V)(R0_389)), ((V)(0D)))).S("\" fill=\"#b8324a\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(R0_389)), ((V)(R0_389)), ((V)((H_391 * 0.55))))).S("\" fill=\"#d94a5e\"/>").End());
{
double i_406 = 0;
i_406 = 0D;
while (true) {
if (!((i_406 < n_392))) break;
double q0_408 = 0;
double q1_409 = 0;
V p_410 = default;
q0_408 = ((i_406 / n_392) * ToNum(TAU_22));
q1_409 = (((i_406 + 1D) / n_392) * ToNum(TAU_22));
p_410 = Arr();
{
double k_411 = 0;
k_411 = 0D;
while (true) {
if (!((k_411 <= 3D))) break;
PushC(p_410, ref _mc413[7], Call(A_393, V.Undef, ((V)((R0_389 - 1D))), ((V)((q0_408 + (((q1_409 - q0_408) * k_411) / 3D)))), ((V)(H_391))));
k_411++;
}
}
{
double k_414 = 0;
k_414 = 3D;
while (true) {
if (!((k_414 >= 0D))) break;
PushC(p_410, ref _mc413[8], Call(A_393, V.Undef, ((V)(R1_390)), ((V)((q0_408 + (((q1_409 - q0_408) * k_414) / 3D)))), ((V)(H_391))));
k_414--;
}
}
s_394.V(Call(pth_72, V.Undef, p_410, ((V)(string.Concat("fill=\"", (NumTruthy(((double)(ToInt32(i_406) & ToInt32(1D)))) ? "#ffffff" : "#ff5a6e"), "\"")))));
i_406++;
}
}
hl_395 = Arr();
{
double k_416 = 0;
k_416 = 0D;
while (true) {
if (!((k_416 <= 6D))) break;
PushC(hl_395, ref _mc413[9], Call(A_393, V.Undef, ((V)((R0_389 * 0.7))), ((V)((2.3 + (k_416 * 0.22)))), ((V)((H_391 + 0.6)))));
k_416++;
}
}
return ((V)(JsStrBuf.Begin().S(s_394.Str).S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(R1_390)), ((V)(R1_390)), ((V)(H_391)))).S("\" fill=\"#000000\" opacity=\"0.12\"/><path d=\"M").V(InvokeC(InvokeC(hl_395, "map", ref _mc413[10], P2_30), "join", ref _mc413[11], ((V)("L")))).S("\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.75\"/>").End()));
return default;
}, 0, "bucket", true), Fn((V _arrowThis425, int _argc418, V it_424, V _a421, V _a422, V _a423, V[] _rest419) => {
MC[] _mc442 = _mc;
IC[] _ic427 = _ic;
double sd_426 = 0;
sd_426 = (ToNum(GetC(it_424, "s", ref _ic427[22])) % 7D);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(sd_426)))).S("\" fill=\"#d6ad60\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(25D)), ((V)(26D)), ((V)(5D)), ((V)((-1D))), ((V)(0D)), ((V)(0.12)), ((V)((sd_426 + 1D))))).S("\" fill=\"#ecca80\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(16D)), ((V)(17D)), ((V)(9D)), ((V)((-3D))), ((V)((-2D))), ((V)(0.15)), ((V)((sd_426 + 2D))))).S("\" fill=\"#f6dea0\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(7D)), ((V)(7D)), ((V)(11D)), ((V)((-5D))), ((V)((-4D))))).S("\" fill=\"#fff0c8\" opacity=\"0.9\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(12D)), ((V)((-14D))), ((V)(3D))), Arr(((V)((-14D))), ((V)(10D)), ((V)(2D))), Arr(((V)(6D)), ((V)(18D)), ((V)(4D))), Arr(((V)((-6D))), ((V)((-20D))), ((V)(1D))), Arr(((V)(20D)), ((V)(6D)), ((V)(1D)))), "map", ref _mc442[12], Fn((V _arrowThis441, int _argc428, V _a430, V _a431, V _a432, V _a433, V[] _rest429) => {
V x_436 = default;
V y_438 = default;
V h_440 = default;
{ V _t434 = ListOf(_a430);
{ V _t435 = GetIdx(_t434, 0D);
x_436 = _t435; }
{ V _t437 = GetIdx(_t434, 1D);
y_438 = _t437; }
{ V _t439 = GetIdx(_t434, 2D);
h_440 = _t439; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(2.2)), ((V)(2.2)), h_440, x_436, y_438)).S("\" fill=\"#b98a46\"/>").End()));
}, 1, "", true)), "join", ref _mc442[13], ((V)("")))).End()));
return default;
}, 1, "sand", true), Fn((V _arrowThis449, int _argc443, V _a445, V _a446, V _a447, V _a448, V[] _rest444) => {
MC[] _mc480 = _mc;
JsStrBuf s_450 = null;
s_450 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.12)), ((V)(2D)))).S("\" fill=\"#a9502a\" opacity=\"0.9\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(23D)), ((V)(24D)), ((V)(4D)), ((V)((-2D))), ((V)(0D)), ((V)(0.15)), ((V)(4D)))).S("\" fill=\"#c95f2c\"/>").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-12D))), ((V)(0.4)), ((V)("#ff9a3a")), ((V)(5D))), Arr(((V)(8D)), ((V)((-16D))), ((V)(1.9)), ((V)("#ffcf3a")), ((V)(6D))), Arr(((V)(16D)), ((V)(4D)), ((V)(2.6)), ((V)("#e8623a")), ((V)(5D))), Arr(((V)((-4D))), ((V)(14D)), ((V)(0.9)), ((V)("#ffb84a")), ((V)(6D))), Arr(((V)(2D)), ((V)((-2D))), ((V)(2.2)), ((V)("#d9482a")), ((V)(8D))), Arr(((V)((-18D))), ((V)(6D)), ((V)(1.4)), ((V)("#ffd84a")), ((V)(4D))), Arr(((V)(12D)), ((V)(18D)), ((V)(0.2)), ((V)("#ff8a3a")), ((V)(4D))), Arr(((V)((-8D))), ((V)((-24D))), ((V)(2.9)), ((V)("#e8623a")), ((V)(3D))), Arr(((V)(20D)), ((V)((-10D))), ((V)(1.1)), ((V)("#ffb84a")), ((V)(5D)))), "forEach", ref _mc480[14], Fn((V _arrowThis468, int _argc451, V _a453, V _a454, V _a455, V _a456, V[] _rest452) => {
Tup u_469 = default;
V P_470 = default;
V x_459 = default;
V y_461 = default;
V a_463 = default;
V c_465 = default;
V h_467 = default;
{ V _t457 = ListOf(_a453);
{ V _t458 = GetIdx(_t457, 0D);
x_459 = _t458; }
{ V _t460 = GetIdx(_t457, 1D);
y_461 = _t460; }
{ V _t462 = GetIdx(_t457, 2D);
a_463 = _t462; }
{ V _t464 = GetIdx(_t457, 3D);
c_465 = _t464; }
{ V _t466 = GetIdx(_t457, 4D);
h_467 = _t466; }
}
u_469 = new Tup(((V)(FdLibm.Cos(ToNum(a_463)))), ((V)(FdLibm.Sin(ToNum(a_463)))));
P_470 = Fn((V _arrowThis479, int _argc471, V p_477, V q_478, V _a475, V _a476, V[] _rest472) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((ToNum(Add(x_459, ((V)((ToNum(u_469.Get(0)) * ToNum(p_477)))))) - (ToNum(u_469.Get(1)) * ToNum(q_478))))), Add(Add(y_461, ((V)((ToNum(u_469.Get(1)) * ToNum(p_477))))), ((V)((ToNum(u_469.Get(0)) * ToNum(q_478))))), h_467));
}, 2, "", true);
s_450.S("<path d=\"M").V(Call(P_470, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Q").V(Call(P_470, V.Undef, ((V)((-2D))), ((V)(6D)))).S(" ").V(Call(P_470, V.Undef, ((V)(10D)), ((V)(0D)))).S("Q").V(Call(P_470, V.Undef, ((V)((-2D))), ((V)((-6D))))).S(" ").V(Call(P_470, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Z\" fill=\"").V(c_465).S("\" stroke=\"#8a3416\" stroke-width=\"0.9\"/><path d=\"M").V(Call(P_470, V.Undef, ((V)((-9D))), ((V)(0D)))).S("L").V(Call(P_470, V.Undef, ((V)(9D)), ((V)(0D)))).S("\" stroke=\"#8a3416\" stroke-width=\"0.8\" opacity=\"0.6\"/>");
return default;
}, 1, "", true));
return ((V)(s_450.Str));
return default;
}, 0, "leaves", true), Fn((V _arrowThis488, int _argc481, V it_487, V _a484, V _a485, V _a486, V[] _rest482) => {
IC[] _ic489 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_67, "mud", ref _ic489[23]), "hs", ref _ic489[24]), ((V)((ToNum(GetC(GetC(DEF_67, "mud", ref _ic489[25]), "hw", ref _ic489[26])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_487, "s", ref _ic489[27])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_67, "mud", ref _ic489[28]), "hs", ref _ic489[29])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_67, "mud", ref _ic489[30]), "hw", ref _ic489[31])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_487, "s", ref _ic489[32])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true), Fn((V _arrowThis497, int _argc490, V it_496, V _a493, V _a494, V _a495, V[] _rest491) => {
IC[] _ic498 = _ic;
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_67, "slick", ref _ic498[33]), "hs", ref _ic498[34]), ((V)((ToNum(GetC(GetC(DEF_67, "slick", ref _ic498[35]), "hw", ref _ic498[36])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_496, "s", ref _ic498[37])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true), Fn((V _arrowThis505, int _argc499, V _a501, V _a502, V _a503, V _a504, V[] _rest500) => {
MC[] _mc518 = _mc;
double w_506 = 0;
double a_507 = 0;
double bw_508 = 0;
JsStrBuf s_509 = null;
w_506 = (0.27 * HW_28);
a_507 = 80D;
bw_508 = (w_506 - 11D);
s_509 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(pRr_71, V.Undef, ((V)(a_507)), ((V)(w_506)), ((V)(0D)), ((V)(12D)))).S("\" fill=\"#b8641c\"/><path d=\"").V(Call(pRr_71, V.Undef, ((V)((a_507 - 3D))), ((V)((w_506 - 3D))), ((V)(0.6)), ((V)(10D)))).S("\" fill=\"#ffc531\"/><path class=\"ygs-glow\" d=\"").V(Call(pRr_71, V.Undef, ((V)((a_507 - 9D))), ((V)((w_506 - 8D))), ((V)(1D)), ((V)(7D)))).S("\" fill=\"#ffe27a\"/>").End());
InvokeC(Arr(((V)((-44D))), ((V)((-4D))), ((V)(36D))), "forEach", ref _mc518[15], Fn((V _arrowThis517, int _argc510, V d_516, V _a513, V _a514, V _a515, V[] _rest511) => {
s_509.V(Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((ToNum(d_516) - 8D))), ((V)((-bw_508))), ((V)(1.4))), Call(G3_31, V.Undef, Add(d_516, ((V)(16D))), ((V)(0D)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_516) - 8D))), ((V)(bw_508)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_516) - 22D))), ((V)(bw_508)), ((V)(1.4))), Call(G3_31, V.Undef, Add(d_516, ((V)(2D))), ((V)(0D)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_516) - 22D))), ((V)((-bw_508))), ((V)(1.4)))), ((V)("fill=\"#ff6a1a\" stroke=\"#fff4c2\" stroke-width=\"1.6\" stroke-linejoin=\"round\""))));
return default;
}, 1, "", true));
return ((V)(s_509.Str));
return default;
}, 0, "gold", true), Fn((V _arrowThis526, int _argc519, V it_525, V _a522, V _a523, V _a524, V[] _rest520) => {
IC[] _ic534 = _ic;
double w_527 = 0;
double a_528 = 0;
double H_529 = 0;
V h_530 = default;
V ln_531 = default;
V s_532 = default;
double bw_533 = 0;
w_527 = (ToNum((GetC(it_525, "hw", ref _ic534[38]) is var _t535 && Truthy(_t535) ? _t535 : ((V)(0.87)))) * HW_28);
a_528 = 48D;
H_529 = 36D;
h_530 = Fn((V _arrowThis543, int _argc536, V ds_542, V _a539, V _a540, V _a541, V[] _rest537) => {
return ((V)(((ToNum(Add(ds_542, ((V)(a_528)))) / (2D * a_528)) * H_529)));
}, 1, "", true);
ln_531 = ((V)("stroke=\"#5c3a1c\" stroke-width=\"1.6\" stroke-linejoin=\"round\""));
s_532 = Add(Add(Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_528))), ((V)((-w_527))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)((-w_527))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)((-w_527))), ((V)(H_529)))), ((V)(JsStrBuf.Begin().S("fill=\"#8a5428\" ").V(ln_531).End()))), Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(a_528)), ((V)((-w_527))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)(w_527)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)(w_527)), ((V)(H_529))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)((-w_527))), ((V)(H_529)))), ((V)(JsStrBuf.Begin().S("fill=\"#a86c38\" ").V(ln_531).End())))), Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_528))), ((V)((-w_527))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)((-w_527))), ((V)(H_529))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)(w_527)), ((V)(H_529))), Call(G3_31, V.Undef, ((V)((-a_528))), ((V)(w_527)), ((V)(0D)))), ((V)(JsStrBuf.Begin().S("fill=\"#e2ad74\" ").V(ln_531).End()))));
{
double ds_544 = 0;
ds_544 = ((-a_528) + 16D);
while (true) {
if (!((ds_544 < (a_528 - 6D)))) break;
s_532 = ((V)(JsStrBuf.Begin().V(s_532).S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_544)), ((V)(((-w_527) + 1D))), Call(h_530, V.Undef, ((V)(ds_544)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_544)), ((V)((w_527 - 1D))), Call(h_530, V.Undef, ((V)(ds_544)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>").End()));
ds_544 = (ds_544 + 16D);
}
}
bw_533 = Min((w_527 - 8D), 36D);
s_532 = Add(s_532, Add(Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((a_528 - 11D))), ((V)((-w_527))), Call(h_530, V.Undef, ((V)((a_528 - 11D))))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)((-w_527))), ((V)(H_529))), Call(G3_31, V.Undef, ((V)(a_528)), ((V)(w_527)), ((V)(H_529))), Call(G3_31, V.Undef, ((V)((a_528 - 11D))), ((V)(w_527)), Call(h_530, V.Undef, ((V)((a_528 - 11D)))))), ((V)("fill=\"#ffd84a\""))), Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-17D))), ((V)((-bw_533))), Add(Call(h_530, V.Undef, ((V)((-17D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(17D)), ((V)(0D)), Add(Call(h_530, V.Undef, ((V)(17D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-17D))), ((V)(bw_533)), Add(Call(h_530, V.Undef, ((V)((-17D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-31D))), ((V)(bw_533)), Add(Call(h_530, V.Undef, ((V)((-31D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(2D)), ((V)(0D)), Add(Call(h_530, V.Undef, ((V)(2D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-31D))), ((V)((-bw_533))), Add(Call(h_530, V.Undef, ((V)((-31D)))), ((V)(0.5))))), ((V)("fill=\"#ffffff\" opacity=\"0.9\"")))));
return s_532;
return default;
}, 1, "ramp", true));
tree_74 = Fn((V _arrowThis555, int _argc546, V k_552, V c1_553, V c2_554, V _a551, V[] _rest547) => {
MC[] _mc570 = _mc;
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_552)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_552)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_552)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_552)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_552)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _mc570[16], Fn((V _arrowThis569, int _argc556, V _a558, V _a559, V _a560, V _a561, V[] _rest557) => {
V x_564 = default;
V y_566 = default;
V r_568 = default;
{ V _t562 = ListOf(_a558);
{ V _t563 = GetIdx(_t562, 0D);
x_564 = _t563; }
{ V _t565 = GetIdx(_t562, 1D);
y_566 = _t565; }
{ V _t567 = GetIdx(_t562, 2D);
r_568 = _t567; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_564) * ToNum(k_552)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_566) * ToNum(k_552)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_568) * ToNum(k_552)))))).S("\" fill=\"").V(c1_553).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc570[17], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_552)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_552)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_552)))))).S("\" fill=\"").V(c2_554).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_552)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_552)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_552)))))).S("\" fill=\"").V(c2_554).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_75 = Fn((V _arrowThis579, int _argc571, V k_577, V c_578, V _a575, V _a576, V[] _rest572) => {
MC[] _mc594 = _mc;
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_577)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _mc594[18], Fn((V _arrowThis593, int _argc580, V _a582, V _a583, V _a584, V _a585, V[] _rest581) => {
V x_588 = default;
V y_590 = default;
V r_592 = default;
{ V _t586 = ListOf(_a582);
{ V _t587 = GetIdx(_t586, 0D);
x_588 = _t587; }
{ V _t589 = GetIdx(_t586, 1D);
y_590 = _t589; }
{ V _t591 = GetIdx(_t586, 2D);
r_592 = _t591; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_588) * ToNum(k_577)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_590) * ToNum(k_577)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_592) * ToNum(k_577)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _mc594[19], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_577)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_577)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_577)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_578) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _mc594[20], Fn((V _arrowThis606, int _argc595, V _a597, V _a598, V _a599, V _a600, V[] _rest596) => {
V x_603 = default;
V y_605 = default;
{ V _t601 = ListOf(_a597);
{ V _t602 = GetIdx(_t601, 0D);
x_603 = _t602; }
{ V _t604 = GetIdx(_t601, 1D);
y_605 = _t604; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_603) * ToNum(k_577)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_605) * ToNum(k_577)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_577)))))).S("\" fill=\"").V(c_578).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc594[21], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_76 = Fn((V _arrowThis614, int _argc607, V sd_613, V _a610, V _a611, V _a612, V[] _rest608) => {
V R_615 = default;
JsStrBuf s_616 = null;
R_615 = Call(rnd_37, V.Undef, sd_613);
s_616 = JsStrBuf.Local("");
{
double i_617 = 0;
i_617 = 0D;
while (true) {
if (!((i_617 < 5D))) break;
double x_619 = 0;
double y_620 = 0;
double h_621 = 0;
V c_622 = default;
x_619 = ((ToNum(Call(R_615, V.Undef)) - 0.5) * 30D);
y_620 = ((ToNum(Call(R_615, V.Undef)) - 0.5) * 10D);
h_621 = (8D + (ToNum(Call(R_615, V.Undef)) * 8D));
c_622 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_617 % 5D));
s_616.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_619)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_620)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_620 - h_621))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_623 = 0;
j_623 = 0D;
while (true) {
if (!((j_623 < 5D))) break;
s_616.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_619 + (FdLibm.Cos((j_623 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_620 - h_621) + (FdLibm.Sin((j_623 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_622).S("\"/>");
j_623++;
}
}
s_616.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_619)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_620 - h_621))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_617++;
}
}
return ((V)(s_616.Str));
return default;
}, 1, "", true);
pinwheel_77 = Fn((V _arrowThis632, int _argc625, V c_631, V _a628, V _a629, V _a630, V[] _rest626) => {
MC[] _mc642 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _mc642[22], Fn((V _arrowThis641, int _argc633, V a_639, V i_640, V _a637, V _a638, V[] _rest634) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_639).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_631, ((V)("#ffffff")), c_631, ((V)("#ffd84a"))), i_640)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _mc642[23], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_78 = Fn((V _arrowThis649, int _argc643, V _a645, V _a646, V _a647, V _a648, V[] _rest644) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_79 = Fn((V _arrowThis656, int _argc650, V _a652, V _a653, V _a654, V _a655, V[] _rest651) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_80 = Fn((V _arrowThis663, int _argc657, V _a659, V _a660, V _a661, V _a662, V[] _rest658) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_81 = Fn((V _arrowThis670, int _argc664, V _a666, V _a667, V _a668, V _a669, V[] _rest665) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_82 = Fn((V _arrowThis677, int _argc671, V _a673, V _a674, V _a675, V _a676, V[] _rest672) => {
MC[] _mc688 = _mc;
IC[] _ic687 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic687[39]), V.Undef, ((V)(10D)))).V, "map", ref _mc688[24], Fn((V _arrowThis686, int _argc678, V __684, V i_685, V _a682, V _a683, V[] _rest679) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_685) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _mc688[25], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_83 = Fn((V _arrowThis695, int _argc689, V _a691, V _a692, V _a693, V _a694, V[] _rest690) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_84 = Fn((V _arrowThis702, int _argc696, V _a698, V _a699, V _a700, V _a701, V[] _rest697) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_85 = Fn((V _arrowThis709, int _argc703, V _a705, V _a706, V _a707, V _a708, V[] _rest704) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_86 = Fn((V _arrowThis716, int _argc710, V _a712, V _a713, V _a714, V _a715, V[] _rest711) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_87 = Fn((V _arrowThis724, int _argc717, V len_723, V _a720, V _a721, V _a722, V[] _rest718) => {
V s_725 = default;
V a_726 = default;
V b_727 = default;
V a2_728 = default;
V b2_729 = default;
s_725 = Call(gEl_35, V.Undef, ((V)((ToNum(len_723) / 2D))), ((V)(3D)), ((V)((ToNum(len_723) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_726 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_727 = Call(G3_31, V.Undef, len_723, ((V)(0D)), ((V)(9D)));
a2_728 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_729 = Call(G3_31, V.Undef, len_723, ((V)(0D)), ((V)(18D)));
s_725 = ((V)(JsStrBuf.Begin().V(s_725).S("<path d=\"M").V(Call(P2_30, V.Undef, a_726)).S("L").V(Call(P2_30, V.Undef, b_727)).S("M").V(Call(P2_30, V.Undef, a2_728)).S("L").V(Call(P2_30, V.Undef, b2_729)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_730 = 0;
d_730 = 0D;
while (true) {
if (!(Le(((V)(d_730)), len_723))) break;
Tup q_732 = default;
q_732 = CallT(G3_31, V.Undef, ((V)(d_730)), ((V)(0D)), ((V)(0D)));
s_725 = ((V)(JsStrBuf.Begin().V(s_725).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_732.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_732.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_732.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_732.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_732.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_732.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_732.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_732.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_730 = (d_730 + 14D);
}
}
return s_725;
return default;
}, 1, "", true);
bed_88 = Fn((V _arrowThis740, int _argc733, V sd_739, V _a736, V _a737, V _a738, V[] _rest734) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_739)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_76, V.Undef, sd_739)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _mc4249[507], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_69).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self741, int _argc742, V ctx_748, V _a745, V _a746, V _a747, V[] _rest743) => {
MC[] _mc3989 = _mc;
IC[] _ic3641 = _ic;
V bg_749 = default;
V fg_750 = default;
V W_751 = default;
V H_752 = default;
V look_753 = default;
V slideBg_754 = default;
V wL_755 = default;
V gMow_756 = default;
V gLawn_757 = default;
V gLawnFar_758 = default;
V skyR_759 = default;
V wB_760 = default;
V gCloud_761 = default;
V gStart_762 = default;
V gGround_763 = default;
V gEnd_764 = default;
V gDecal_765 = default;
V gShadow_766 = default;
V gBack_767 = default;
V scB_768 = default;
V wF_769 = default;
V gStartF_770 = default;
V gFront_771 = default;
V gNear_772 = default;
V gEndF_773 = default;
V gLawnNear_774 = default;
V gCloudF_775 = default;
V scF_776 = default;
V speedL_777 = default;
V hud_778 = default;
V meSh_779 = default;
V stands_780 = default;
V riderD_781 = default;
V sortIn_782 = default;
V addStand_783 = default;
V dropStand_784 = default;
V chunks_785 = default;
V Lp_786 = default;
V post_787 = default;
V spans_788 = default;
V qh_789 = default;
V strip_790 = default;
V edge2_791 = default;
V surface_792 = default;
Tup SHL_793 = default;
V shadow_794 = default;
V farWall_795 = default;
V nearSide_796 = default;
V addGround_797 = default;
V ins_798 = default;
V cloud_799 = default;
V buildChunk_800 = default;
V dropChunk_801 = default;
V ensure_802 = default;
V buildStatic_803 = default;
V items_804 = default;
double nextI_805 = 0;
V alive_806 = default;
V gen_807 = default;
V spawn_808 = default;
V despawn_809 = default;
V feed_810 = default;
V sp_811 = default;
V ARC_812 = default;
double arcL_813 = 0;
V arc_814 = default;
V spArc_815 = default;
V spSt_816 = default;
V spSh_817 = default;
V spTx_818 = default;
V tierG_819 = default;
V tierR_820 = default;
V tierTx_821 = default;
double spK_822 = 0;
V spAt_823 = default;
V meter_824 = default;
V nStreak_825 = default;
double NLINES_826 = 0;
V lines_827 = default;
V flash_828 = default;
V AU_829 = default;
V windOn_830 = default;
V windSet_831 = default;
V windOff_832 = default;
V me_833 = default;
V C0_834 = default;
V C1_835 = default;
V RIDE0_836 = default;
V RIDE1_837 = default;
double Z0_838 = 0;
V tNow_839 = default;
V friends_840 = default;
V pool_841 = default;
V dive_842 = default;
V WINGED_843 = default;
V HUP_844 = default;
V st_845 = default;
V scr_846 = default;
V pad_847 = default;
V padOn_848 = default;
double warm_849 = 0;
V pace_850 = default;
V lane_851 = default;
V reset_852 = default;
V drag_853 = default;
V api_854 = default;
V botSteer_855 = default;
V hits_856 = default;
V launch_857 = default;
V unflash_858 = default;
V transition_859 = default;
V AC2_860 = default;
V NOAC_861 = default;
V snd_862 = default;
V beep_863 = default;
V diveScene_864 = default;
V poolScene_865 = default;
V camera_866 = default;
V place_867 = default;
V hud__868 = default;
if (_self741.IsNullish) _self741 = GlobalV;
sortIn_782 = Fn((V _self869, int _argc870, V o_876, V fr_877, V _a874, V _a875, V[] _rest871) => {
MC[] _mc883 = _mc;
IC[] _ic881 = _ic;
V par_878 = default;
V @ref_879 = default;
if (_self869.IsNullish) _self869 = GlobalV;
par_878 = (Truthy(fr_877) ? gFront_771 : gBack_767);
@ref_879 = V.Null;
{
V c_880 = default;
c_880 = GetC(par_878, "firstChild", ref _ic881[40]);
while (true) {
if (!(Truthy(c_880))) break;
if (Gt(GetC(c_880, "_d", ref _ic881[41]), GetC(o_876, "d", ref _ic881[42]))) {
@ref_879 = c_880;
break;
}
c_880 = GetC(c_880, "nextSibling", ref _ic881[43]);
}
}
SetC(GetC(o_876, "el", ref _ic881[45]), "_d", GetC(o_876, "d", ref _ic881[44]), ref _ic881[46]);
InvokeC(par_878, "insertBefore", ref _mc883[26], GetC(o_876, "el", ref _ic881[47]), @ref_879);
SetC(o_876, "fr", fr_877, ref _ic881[48]);
return default;
}, 2, "sortIn", false);
addStand_783 = Fn((V _self884, int _argc885, V html_891, V s_892, V l_893, V h_894, V[] _rest886) => {
MC[] _mc899 = _mc;
IC[] _ic898 = _ic;
V el_895 = default;
V o_896 = default;
if (_self884.IsNullish) _self884 = GlobalV;
el_895 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_892, l_893, (h_894 is var _t897 && Truthy(_t897) ? _t897 : ((V)(0D)))))).S(")").End()))));
SetC(el_895, "innerHTML", html_891, ref _ic898[49]);
o_896 = Lit(ref _sh[31], _ln[31], el_895, CallT(Wp_29, V.Undef, s_892, l_893, ((V)(0D))).Get(1), V.Null);
PushC(stands_780, ref _mc899[27], o_896);
Call(sortIn_782, V.Undef, o_896, (Gt(GetC(o_896, "d", ref _ic898[50]), riderD_781) ? V.True : V.False));
return o_896;
return default;
}, 4, "addStand", false);
dropStand_784 = Fn((V _self900, int _argc901, V o_907, V _a904, V _a905, V _a906, V[] _rest902) => {
MC[] _mc910 = _mc;
IC[] _ic909 = _ic;
V i_908 = default;
if (_self900.IsNullish) _self900 = GlobalV;
InvokeC(GetC(o_907, "el", ref _ic909[51]), "remove", ref _mc910[28]);
i_908 = InvokeC(stands_780, "indexOf", ref _mc910[29], o_907);
if (GeN(i_908, 0D)) {
InvokeC(stands_780, "splice", ref _mc910[30], i_908, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_792 = Fn((V _self911, int _argc912, V a_918, V b_919, V _a916, V _a917, V[] _rest913) => {
MC[] _mc934 = _mc;
IC[] _ic923 = _ic;
V L_920 = default;
JsStrBuf d_921 = null;
V R_922 = default;
if (_self911.IsNullish) _self911 = GlobalV;
L_920 = GetK(LOOK_68, look_753);
d_921 = new JsStrBuf("");
if (Le(b_919, a_918)) {
return ((V)(d_921.Str));
}
if (Truthy(GetC(L_920, "bands", ref _ic923[52]))) {
V n_924 = default;
n_924 = GetLen(GetC(L_920, "bands", ref _ic923[53]));
InvokeC(GetC(L_920, "bands", ref _ic923[54]), "forEach", ref _mc934[31], Fn((V _arrowThis933, int _argc925, V c_931, V i_932, V _a929, V _a930, V[] _rest926) => {
d_921.S("<path d=\"").V(Call(qh_789, V.Undef, a_918, b_919, ((V)(((-1D) + ((2D * ToNum(i_932)) / ToNum(n_924))))), ((V)(((-1D) + ((2D * ToNum(Add(i_932, ((V)(1D))))) / ToNum(n_924))))), ((V)(0D)))).S("\" fill=\"").V(c_931).S("\" stroke=\"").V(c_931).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_935 = 0;
s_935 = (System.Math.Floor((ToNum(a_918) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_935)), b_919))) break;
double x0_937 = 0;
double x1_938 = 0;
x0_937 = Max(s_935, ToNum(a_918));
x1_938 = Min((s_935 + 36D), ToNum(b_919));
d_921.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_937)), ((V)(x1_938)), ((V)((-1D))), ((V)(1D)), Call(HS_64, V.Undef, ((V)(x0_937))), Call(HS_64, V.Undef, ((V)(x1_938))))).S("\" fill=\"").V(GetIdx(GetC(L_920, "planks", ref _ic923[55]), ((double)(ToInt32(Round((s_935 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_920, "seam", ref _ic923[56])).S("\" stroke-width=\"1\"/>");
s_935 = (s_935 + 36D);
}
}
}
if (Truthy(GetC(L_920, "gut", ref _ic923[57]))) {
d_921.S("<path d=\"").V(Call(qh_789, V.Undef, a_918, b_919, ((V)((-1D))), ((V)((-0.9))), ((V)(0D)))).V(Call(qh_789, V.Undef, a_918, b_919, ((V)(0.9)), ((V)(1D)), ((V)(0D)))).S("\" fill=\"").V(GetC(L_920, "gut", ref _ic923[58])).S("\"/>");
d_921.S("<path d=\"").V(Call(edge2_791, V.Undef, a_918, b_919, ((V)((-0.9))), ((V)(0D)))).V(Call(edge2_791, V.Undef, a_918, b_919, ((V)(0.9)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V((GetC(L_920, "ol", ref _ic923[59]) is var _t939 && Truthy(_t939) ? _t939 : ((V)("#4b3b22")))).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.4\"/>");
}
{
foreach (V _k940 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_941 = default;
lb_941 = _k940;
{
double s_942 = 0;
s_942 = (System.Math.Floor((ToNum(a_918) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_942)), b_919))) break;
double x0_944 = 0;
double x1_945 = 0;
x0_944 = Max(s_942, ToNum(a_918));
x1_945 = Min((s_942 + 42D), ToNum(b_919));
if ((x1_945 > x0_944)) {
d_921.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_944)), ((V)(x1_945)), ((V)((ToNum(lb_941) - 0.04))), Add(lb_941, ((V)(0.04))), Call(HS_64, V.Undef, ((V)(x0_944))), Call(HS_64, V.Undef, ((V)(x1_945))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_920, "lane", ref _ic923[60]) is var _t946 && Truthy(_t946) ? _t946 : ((V)(1D)))).S("\"/>");
}
s_942 = (s_942 + 70D);
}
}
}
}
{
foreach (V _k947 in new JsIter(LANES_39)) {
V lc_948 = default;
lc_948 = _k947;
{
double s_949 = 0;
s_949 = ((System.Math.Ceiling((ToNum(a_918) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_949 + 30D))), b_919))) break;
d_921.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_949)), ((V)((ToNum(lc_948) - 0.22))), Call(HS_64, V.Undef, ((V)(s_949)))), Call(Wp_29, V.Undef, ((V)((s_949 + 22D))), lc_948, Call(HS_64, V.Undef, ((V)((s_949 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_949)), Add(lc_948, ((V)(0.22))), Call(HS_64, V.Undef, ((V)(s_949)))), Call(Wp_29, V.Undef, ((V)((s_949 - 12D))), Add(lc_948, ((V)(0.22))), Call(HS_64, V.Undef, ((V)((s_949 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_949 + 10D))), lc_948, Call(HS_64, V.Undef, ((V)((s_949 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_949 - 12D))), ((V)((ToNum(lc_948) - 0.22))), Call(HS_64, V.Undef, ((V)((s_949 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_920, "arrow", ref _ic923[61]) is var _t951 && Truthy(_t951) ? _t951 : ((V)(0.55)))).S("\"/>");
s_949 = (s_949 + 210D);
}
}
}
}
{
double s_952 = 0;
s_952 = (System.Math.Ceiling((ToNum(a_918) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_952)), b_919))) break;
V seam_954 = default;
seam_954 = (((s_952 % 150D) == 0D) ? V.True : V.False);
d_921.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_952)), ((V)((-1D))), Call(HS_64, V.Undef, ((V)(s_952)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_952)), ((V)(1D)), Call(HS_64, V.Undef, ((V)(s_952)))))).S("\" stroke=\"").V(GetC(L_920, "seam", ref _ic923[62])).S("\" stroke-width=\"").N((Truthy(seam_954) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_954) ? 0.75 : 0.45)).S("\"/>");
s_952 = (s_952 + 50D);
}
}
R_922 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_918)) + 7D))));
{
double k_955 = 0;
k_955 = 0D;
while (true) {
if (!((k_955 < 4D))) break;
V s_957 = default;
double l_958 = 0;
V e_959 = default;
s_957 = Add(a_918, ((V)((ToNum(Call(R_922, V.Undef)) * (ToNum(b_919) - ToNum(a_918))))));
l_958 = ((-0.8) + (ToNum(Call(R_922, V.Undef)) * 1.6));
e_959 = Add(Add(s_957, ((V)(26D))), ((V)((ToNum(Call(R_922, V.Undef)) * 20D))));
if (Lt(Add(s_957, ((V)(40D))), b_919)) {
d_921.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_957, ((V)(l_958)), Call(HS_64, V.Undef, s_957)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_959, ((V)(l_958)), Call(HS_64, V.Undef, e_959)))).S("\" stroke=\"").V(GetC(L_920, "shine", ref _ic923[63])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_955++;
}
}
return ((V)(d_921.Str));
return default;
}, 2, "surface", false);
addGround_797 = Fn((V _self960, int _argc961, V html_967, V s_968, V l_969, V _a966, V[] _rest962) => {
MC[] _mc977 = _mc;
IC[] _ic974 = _ic;
V par_970 = default;
V d_971 = default;
V el_972 = default;
V @ref_973 = default;
if (_self960.IsNullish) _self960 = GlobalV;
par_970 = (GtN(l_969, 0D) ? gLawnFar_758 : gLawnNear_774);
d_971 = CallT(Wp_29, V.Undef, s_968, l_969, ((V)(0D))).Get(1);
el_972 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_968, l_969, ((V)(0D))))).S(")").End()))));
SetC(el_972, "innerHTML", html_967, ref _ic974[64]);
SetC(el_972, "_d", d_971, ref _ic974[65]);
@ref_973 = V.Null;
{
V c_975 = default;
c_975 = GetC(par_970, "firstChild", ref _ic974[66]);
while (true) {
if (!(Truthy(c_975))) break;
if (Gt(GetC(c_975, "_d", ref _ic974[67]), d_971)) {
@ref_973 = c_975;
break;
}
c_975 = GetC(c_975, "nextSibling", ref _ic974[68]);
}
}
InvokeC(par_970, "insertBefore", ref _mc977[32], el_972, @ref_973);
return Lit(ref _sh[33], _ln[33], el_972);
return default;
}, 3, "addGround", false);
buildChunk_800 = Fn((V _self978, int _argc979, V i_985, V _a982, V _a983, V _a984, V[] _rest980) => {
MC[] _mc1054 = _mc;
IC[] _ic1035 = _ic;
double s0_986 = 0;
double s1_987 = 0;
V R_988 = default;
V sec_989 = default;
JsStrBuf d_990 = null;
JsStrBuf dn_991 = null;
JsStrBuf dc_992 = null;
V dcf_993 = default;
V clear_994 = default;
V gl_995 = default;
V g_996 = default;
V gn_997 = default;
V gc_998 = default;
V gcf_999 = default;
V st_1000 = default;
double n_1001 = 0;
if (_self978.IsNullish) _self978 = GlobalV;
s0_986 = (ToNum(i_985) * CS_46);
s1_987 = (s0_986 + CS_46);
R_988 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_985) * 37D)))));
sec_989 = Call(secAt_61, V.Undef, ((V)(s0_986)));
d_990 = JsStrBuf.Local("");
dn_991 = JsStrBuf.Local("");
dc_992 = JsStrBuf.Local("");
dcf_993 = ((V)(""));
clear_994 = Fn((V _arrowThis1010, int _argc1002, V s_1008, V lp_1009, V _a1006, V _a1007, V[] _rest1003) => {
return ((((LtN(s_1008, 60D) && GtN(s_1008, (T0_53 - 170D))) && GtN(lp_1009, (-170D))) && LtN(lp_1009, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_1011 = 0;
k_1011 = 0D;
while (true) {
if (!((k_1011 < 4D))) break;
double s_1013 = 0;
double lp_1014 = 0;
s_1013 = (s0_986 + (ToNum(Call(R_988, V.Undef)) * CS_46));
lp_1014 = ((k_1011 > 1D) ? ((-90D) - (ToNum(Call(R_988, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_988, V.Undef)) * 380D)));
if (Truthy(Call(clear_994, V.Undef, ((V)(s_1013)), ((V)(lp_1014))))) {
goto _cont1012;
}
d_990.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_988, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_988, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_1011)), i_985))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1013)), ((V)(H1015(lp_1014))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_1011) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont1012: ;
k_1011++;
}
}
{
double k_1017 = 0;
k_1017 = 0D;
while (true) {
if (!((k_1017 < 26D))) break;
double s_1019 = 0;
double lp_1020 = 0;
Tup p_1021 = default;
double q_1022 = 0;
s_1019 = (s0_986 + (ToNum(Call(R_988, V.Undef)) * CS_46));
lp_1020 = ((k_1017 < 11D) ? ((-75D) - (ToNum(Call(R_988, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_988, V.Undef)) * 420D)));
p_1021 = CallT(Wp_29, V.Undef, ((V)(s_1019)), ((V)(H1015(lp_1020))), ((V)(0D)));
q_1022 = (0.8 + (ToNum(Call(R_988, V.Undef)) * 0.5));
if (Truthy(Call(clear_994, V.Undef, ((V)(s_1019)), ((V)(lp_1020))))) {
goto _cont1018;
}
d_990.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1021.Get(0)) - (4D * q_1022)))))).S(" ").V(Call(r2_20, V.Undef, p_1021.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1022))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1022))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1022))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1022))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1022))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1022))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1022))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1022))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont1018: ;
k_1017++;
}
}
{
double k_1023 = 0;
k_1023 = 0D;
while (true) {
if (!((k_1023 < 8D))) break;
double s_1025 = 0;
double lp_1026 = 0;
Tup p_1027 = default;
V c_1028 = default;
s_1025 = (s0_986 + (ToNum(Call(R_988, V.Undef)) * CS_46));
lp_1026 = (LtN(Call(R_988, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_988, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_988, V.Undef)) * 380D)));
p_1027 = CallT(Wp_29, V.Undef, ((V)(s_1025)), ((V)(H1015(lp_1026))), ((V)(0D)));
c_1028 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1023 % 4D));
if (Truthy(Call(clear_994, V.Undef, ((V)(s_1025)), ((V)(lp_1026))))) {
goto _cont1024;
}
{
double j_1029 = 0;
j_1029 = 0D;
while (true) {
if (!((j_1029 < 5D))) break;
d_990.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1027.Get(0), ((V)((FdLibm.Cos((j_1029 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1027.Get(1), ((V)((FdLibm.Sin((j_1029 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1028).S("\"/>");
j_1029++;
}
}
_cont1024: ;
k_1023++;
}
}
if (SEqS(sec_989, "farm")) {
{
double k_1031 = 0;
k_1031 = 0D;
while (true) {
if (!((k_1031 < 2D))) break;
double s_1033 = 0;
double lp_1034 = 0;
s_1033 = (s0_986 + (ToNum(Call(R_988, V.Undef)) * CS_46));
lp_1034 = (120D + (ToNum(Call(R_988, V.Undef)) * 200D));
d_990.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1031)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1033)), ((V)(H1015(lp_1034))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1031++;
}
}
}
if (((s0_986 < RS_58) && (s1_987 > SD0_54))) {
d_990.V(Call(shadow_794, V.Undef, ((V)(Max(s0_986, SD0_54))), ((V)(Min(s1_987, RS_58)))));
}
gl_995 = Call(ins_798, V.Undef, gLawn_757, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_985);
SetC(gl_995, "innerHTML", ((V)(d_990.Str)), ref _ic1035[69]);
d_990.Set("");
if (((s0_986 < RS_58) && (s1_987 > SD0_54))) {
double a_1036 = 0;
double b_1037 = 0;
a_1036 = Max(s0_986, SD0_54);
b_1037 = Min(s1_987, RS_58);
d_990.V(Add(Call(surface_792, V.Undef, ((V)(a_1036)), ((V)(b_1037))), Call(farWall_795, V.Undef, ((V)(a_1036)), ((V)(b_1037)))));
dn_991.V(Call(nearSide_796, V.Undef, ((V)(a_1036)), ((V)(b_1037))));
}
g_996 = Call(ins_798, V.Undef, gGround_763, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_985);
SetC(g_996, "innerHTML", ((V)(d_990.Str)), ref _ic1035[70]);
gn_997 = Call(ins_798, V.Undef, gNear_772, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_985);
SetC(gn_997, "innerHTML", ((V)(dn_991.Str)), ref _ic1035[71]);
{
double k_1038 = 0;
k_1038 = 0D;
while (true) {
if (!((k_1038 < 5D))) break;
double s_1040 = 0;
V hs_1041 = default;
V far_1042 = default;
double l_1043 = 0;
double h_1044 = 0;
double q_1045 = 0;
s_1040 = (s0_986 + (ToNum(Call(R_988, V.Undef)) * CS_46));
hs_1041 = Call(HS_64, V.Undef, ((V)(s_1040)));
far_1042 = (LtN(Call(R_988, V.Undef), 0.55) ? V.True : V.False);
l_1043 = (Truthy(far_1042) ? (1.7 + (ToNum(Call(R_988, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_988, V.Undef)) * 2.8)));
h_1044 = ((ToNum(hs_1041) - 70D) - (ToNum(Call(R_988, V.Undef)) * 200D));
q_1045 = (0.7 + (ToNum(Call(R_988, V.Undef)) * 0.8));
if ((GtN(hs_1041, 240D) && (h_1044 > 60D))) {
dc_992.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1040)), ((V)(l_1043)), ((V)(h_1044))))).S(")\">").V(Call(cloud_799, V.Undef, ((V)(q_1045)), ((V)("#d6eaf6")))).S("</g>");
}
k_1038++;
}
}
Call(R_988, V.Undef);
Call(R_988, V.Undef);
Call(R_988, V.Undef);
Call(R_988, V.Undef);
Call(R_988, V.Undef);
gc_998 = Call(ins_798, V.Undef, gCloud_761, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_985);
SetC(gc_998, "innerHTML", ((V)(dc_992.Str)), ref _ic1035[72]);
gcf_999 = Call(ins_798, V.Undef, gCloudF_775, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_985);
SetC(gcf_999, "innerHTML", dcf_993, ref _ic1035[73]);
st_1000 = Arr();
n_1001 = (8D + System.Math.Floor((ToNum(Call(R_988, V.Undef)) * 4D)));
{
double k_1046 = 0;
k_1046 = 0D;
while (true) {
if (!((k_1046 < n_1001))) break;
double s_1048 = 0;
V far_1049 = default;
V r_1050 = default;
V html_1051 = default;
V lp_1052 = default;
s_1048 = (s0_986 + (ToNum(Call(R_988, V.Undef)) * CS_46));
far_1049 = (LtN(Call(R_988, V.Undef), 0.62) ? V.True : V.False);
r_1050 = Call(R_988, V.Undef);
html_1051 = V.Undef;
lp_1052 = V.Undef;
if (Truthy(far_1049)) {
lp_1052 = ((V)((95D + (ToNum(Call(R_988, V.Undef)) * 380D))));
html_1051 = (SEqS(sec_989, "farm") ? (LtN(r_1050, 0.6) ? Call(sunflower_82, V.Undef) : Call(tree_74, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_989, "sprinkle") ? (LtN(r_1050, 0.45) ? Call(sprinkler_78, V.Undef) : (LtN(r_1050, 0.7) ? Call(pinwheel_77, V.Undef, ((V)("#5cb8ff"))) : Call(tree_74, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_989, "garden") ? (LtN(r_1050, 0.3) ? Call(birdhouse_79, V.Undef) : (LtN(r_1050, 0.55) ? Call(bush_75, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1050, 0.65) && GtN(lp_1052, 200D)) ? Call(shed_80, V.Undef) : Call(tree_74, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1050, 0.5) ? Call(tree_74, V.Undef, ((V)((0.8 + (ToNum(Call(R_988, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1050, 0.75) ? Call(bush_75, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_77, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1052 = ((V)(((-85D) - (ToNum(Call(R_988, V.Undef)) * 30D))));
html_1051 = (LtN(r_1050, 0.45) ? Call(flowers_76, V.Undef, ((V)(((ToNum(i_985) * 7D) + k_1046)))) : (LtN(r_1050, 0.55) ? Call(flowers_76, V.Undef, ((V)((((ToNum(i_985) * 7D) + k_1046) + 3D)))) : (LtN(r_1050, 0.65) ? Call(pinwheel_77, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1046 % 3D))) : ((V)("")))));
if (GeN(r_1050, 0.65)) {
lp_1052 = ((V)(((-140D) - (ToNum(Call(R_988, V.Undef)) * 180D))));
html_1051 = (GtN(r_1050, 0.9) ? Call(tree_74, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1050, 0.8) ? Call(bush_75, V.Undef, ((V)(1D)), ((V)((SEqS(sec_989, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1050, 0.72) ? Call(fence_87, V.Undef, ((V)((84D + (Round((ToNum(Call(R_988, V.Undef)) * 3D)) * 14D))))) : Call(bed_88, V.Undef, ((V)(((ToNum(i_985) * 5D) + k_1046)))))));
}
}
if (Truthy((html_1051 is var _t1053 && !Truthy(_t1053) ? _t1053 : (!(Truthy(Call(clear_994, V.Undef, ((V)(s_1048)), lp_1052))) ? V.True : V.False)))) {
PushC(st_1000, ref _mc1054[33], Call(addGround_797, V.Undef, html_1051, ((V)(s_1048)), ((V)(H1015(ToNum(lp_1052))))));
}
k_1046++;
}
}
InvokeC(chunks_785, "set", ref _mc1054[34], i_985, Lit(ref _sh[34], _ln[34], g_996, gn_997, gl_995, gc_998, gcf_999, st_1000));
return default;
}, 1, "buildChunk", false);
dropChunk_801 = Fn((V _self1055, int _argc1056, V i_1062, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
MC[] _mc1064 = _mc;
IC[] _ic1065 = _ic;
V c_1063 = default;
if (_self1055.IsNullish) _self1055 = GlobalV;
c_1063 = InvokeC(chunks_785, "get", ref _mc1064[35], i_1062);
if (!(Truthy(c_1063))) {
return default;
}
InvokeC(GetC(c_1063, "g", ref _ic1065[74]), "remove", ref _mc1064[36]);
InvokeC(GetC(c_1063, "gn", ref _ic1065[75]), "remove", ref _mc1064[37]);
InvokeC(GetC(c_1063, "gl", ref _ic1065[76]), "remove", ref _mc1064[38]);
InvokeC(GetC(c_1063, "gc", ref _ic1065[77]), "remove", ref _mc1064[39]);
InvokeC(GetC(c_1063, "gcf", ref _ic1065[78]), "remove", ref _mc1064[40]);
InvokeC(GetC(c_1063, "st", ref _ic1065[79]), "forEach", ref _mc1064[41], dropStand_784);
InvokeC(chunks_785, "delete", ref _mc1064[42], i_1062);
return default;
}, 1, "dropChunk", false);
ensure_802 = Fn((V _self1066, int _argc1067, V sc_1073, V z_1074, V _a1071, V _a1072, V[] _rest1068) => {
MC[] _mc1078 = _mc;
double a_1075 = 0;
double b_1076 = 0;
if (_self1066.IsNullish) _self1066 = GlobalV;
a_1075 = System.Math.Floor(((ToNum(sc_1073) - (700D / ToNum(z_1074))) / CS_46));
b_1076 = System.Math.Floor((ToNum(Add(sc_1073, ((V)((1300D / ToNum(z_1074)))))) / CS_46));
{
foreach (V _k1077 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_785, "keys", ref _mc1078[43])).V)) {
V i_1079 = default;
i_1079 = _k1077;
if ((LtN(i_1079, a_1075) || GtN(i_1079, b_1076))) {
Call(dropChunk_801, V.Undef, i_1079);
}
}
}
{
double i_1080 = 0;
i_1080 = a_1075;
while (true) {
if (!((i_1080 <= b_1076))) break;
if (!(Truthy(InvokeC(chunks_785, "has", ref _mc1078[44], ((V)(i_1080)))))) {
Call(buildChunk_800, V.Undef, ((V)(i_1080)));
}
i_1080++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_803 = Fn((V _self1082, int _argc1083, V _a1085, V _a1086, V _a1087, V _a1088, V[] _rest1084) => {
MC[] _mc1132 = _mc;
IC[] _ic1121 = _ic;
V L_1089 = default;
JsStrBuf b_1090 = null;
JsStrBuf f_1091 = null;
double a_1092 = 0;
double z_1093 = 0;
double lN_1094 = 0;
double lF_1095 = 0;
double RT_1096 = 0;
V bar_1097 = default;
V fp_1098 = default;
double N_1099 = 0;
V sAt_1100 = default;
JsStrBuf lip_1101 = null;
V edge_1102 = default;
V rev_1103 = default;
V endArt_1104 = default;
V lipB_1105 = default;
JsStrBuf lipF_1106 = null;
V lad_1107 = default;
if (_self1082.IsNullish) _self1082 = GlobalV;
L_1089 = GetK(LOOK_68, look_753);
b_1090 = new JsStrBuf("");
f_1091 = JsStrBuf.Local("");
a_1092 = T0_53;
z_1093 = SD0_54;
lN_1094 = (-1.15);
lF_1095 = 1.15;
RT_1096 = (HT_62 + 56D);
bar_1097 = Fn((V _arrowThis1116, int _argc1108, V pts_1114, V w_1115, V _a1112, V _a1113, V[] _rest1109) => {
MC[] _mc1117 = _mc;
IC[] _ic1118 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1114, "map", ref _mc1117[45], P2_30), "join", ref _mc1117[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1089, "postD", ref _ic1118[80])).S("\" stroke-width=\"").V(Add(w_1115, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1114, "map", ref _mc1117[47], P2_30), "join", ref _mc1117[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1089, "post", ref _ic1118[81])).S("\" stroke-width=\"").V(w_1115).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1090.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1092 - 14D))), ((V)((z_1093 + 20D))), ((V)((lN_1094 - 0.15))), ((V)((lF_1095 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_787, V.Undef, L_1089, ((V)(a_1092)), ((V)(lF_1095)), ((V)(0D)), ((V)(RT_1096)), ((V)(7D)))).V(Call(post_787, V.Undef, L_1089, ((V)(a_1092)), ((V)(lN_1094)), ((V)(0D)), ((V)(RT_1096)), ((V)(7D)))).V(Call(post_787, V.Undef, L_1089, ((V)(z_1093)), ((V)(lF_1095)), ((V)(0D)), ((V)(RT_1096)), ((V)(7D))));
{
double h_1119 = 0;
h_1119 = 6D;
while (true) {
if (!(((h_1119 + 80D) < HT_62))) break;
b_1090.V(Add(Add(Add(Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lF_1095)), ((V)(h_1119))), Call(Wp_29, V.Undef, ((V)(z_1093)), ((V)(lF_1095)), ((V)((h_1119 + 80D))))), ((V)(3D))), Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1093)), ((V)(lF_1095)), ((V)(h_1119))), Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lF_1095)), ((V)((h_1119 + 80D))))), ((V)(3D)))), Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lN_1094)), ((V)(h_1119))), Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lF_1095)), ((V)((h_1119 + 80D))))), ((V)(3D)))), Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lF_1095)), ((V)(h_1119))), Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lN_1094)), ((V)((h_1119 + 80D))))), ((V)(3D)))));
h_1119 = (h_1119 + 92D);
}
}
b_1090.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1092)), ((V)(z_1093)), ((V)(lN_1094)), ((V)(lF_1095)), ((V)(HT_62)))).S("\" fill=\"").V(GetC(L_1089, "deck", ref _ic1121[82])).S("\" stroke=\"").V(GetC(L_1089, "postD", ref _ic1121[83])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1122 = 0;
s_1122 = (a_1092 + 22D);
while (true) {
if (!((s_1122 < (z_1093 - 5D)))) break;
b_1090.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1122)), ((V)(lN_1094)), ((V)(HT_62))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1122)), ((V)(lF_1095)), ((V)(HT_62))))).S("\" stroke=\"").V(GetC(L_1089, "postD", ref _ic1121[84])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1122 = (s_1122 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1132[49], Fn((V _arrowThis1131, int _argc1124, V h_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
b_1090.V(Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lN_1094)), Add(((V)(HT_62)), h_1130)), Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lF_1095)), Add(((V)(HT_62)), h_1130)), Call(Wp_29, V.Undef, ((V)(z_1093)), ((V)(lF_1095)), Add(((V)(HT_62)), h_1130))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1133 = 0;
l_1133 = (lN_1094 + 0.38);
while (true) {
if (!((l_1133 < (lF_1095 - 0.1)))) break;
b_1090.V(Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(l_1133)), ((V)(HT_62))), Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(l_1133)), ((V)((HT_62 + 54D))))), ((V)(2.8))));
l_1133 = (l_1133 + 0.38);
}
}
{
double s_1135 = 0;
s_1135 = (a_1092 + 30D);
while (true) {
if (!((s_1135 < (z_1093 - 8D)))) break;
b_1090.V(Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1135)), ((V)(lF_1095)), ((V)(HT_62))), Call(Wp_29, V.Undef, ((V)(s_1135)), ((V)(lF_1095)), ((V)((HT_62 + 54D))))), ((V)(2.8))));
s_1135 = (s_1135 + 30D);
}
}
b_1090.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1093)), ((V)(lF_1095)), ((V)((RT_1096 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1093)), ((V)(lF_1095)), ((V)((RT_1096 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1089, "bands", ref _ic1121[86])) ? GetI(GetC(L_1089, "bands", ref _ic1121[85]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1089, "postD", ref _ic1121[87])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lF_1095)), ((V)((RT_1096 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lF_1095)), ((V)((RT_1096 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1089, "bands", ref _ic1121[89])) ? GetI(GetC(L_1089, "bands", ref _ic1121[88]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1089, "postD", ref _ic1121[90])).S("\" stroke-width=\"1.5\"/>");
fp_1098 = Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lN_1094)), ((V)(RT_1096)));
b_1090.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1098)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1098, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1089, "postD", ref _ic1121[91])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1098, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1098, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1099 = 12D;
sAt_1100 = Fn((V _arrowThis1144, int _argc1137, V j_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
return ((V)((RS_58 + (((ToNum(LEN_57) - RS_58) * ToNum(j_1143)) / N_1099))));
}, 1, "", true);
lip_1101 = new JsStrBuf("");
{
double j_1145 = 0;
j_1145 = 0D;
while (true) {
if (!((j_1145 < N_1099))) break;
V s0_1147 = default;
V s1_1148 = default;
V h0_1149 = default;
V h1_1150 = default;
s0_1147 = Call(sAt_1100, V.Undef, ((V)(j_1145)));
s1_1148 = Call(sAt_1100, V.Undef, ((V)((j_1145 + 1D))));
h0_1149 = Call(HS_64, V.Undef, s0_1147);
h1_1150 = Call(HS_64, V.Undef, s1_1148);
if (Truthy(GetC(L_1089, "bands", ref _ic1121[92]))) {
InvokeC(GetC(L_1089, "bands", ref _ic1121[94]), "forEach", ref _mc1132[50], Fn((V _arrowThis1159, int _argc1151, V c_1157, V i_1158, V _a1155, V _a1156, V[] _rest1152) => {
IC[] _ic1161 = _ic;
V n_1160 = default;
n_1160 = GetLen(GetC(L_1089, "bands", ref _ic1161[93]));
lip_1101.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1147, s1_1148, ((V)(((-1D) + ((2D * ToNum(i_1158)) / ToNum(n_1160))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1158, ((V)(1D))))) / ToNum(n_1160))))), h0_1149, h1_1150)).S("\" fill=\"").V(c_1157).S("\" stroke=\"").V(c_1157).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1101.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1147, s1_1148, ((V)((-1D))), ((V)(1D)), h0_1149, h1_1150)).S("\" fill=\"").V(GetIdx(GetC(L_1089, "planks", ref _ic1121[95]), ((double)(ToInt32(j_1145) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1089, "seam", ref _ic1121[96])).S("\" stroke-width=\"1\"/>");
}
lip_1101.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1147, ((V)((-1D))), h0_1149))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1147, ((V)(1D)), h0_1149))).S("\" stroke=\"").V(GetC(L_1089, "seam", ref _ic1121[97])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1145++;
}
}
edge_1102 = Fn((V _arrowThis1170, int _argc1162, V l_1168, V dh_1169, V _a1166, V _a1167, V[] _rest1163) => {
MC[] _mc1174 = _mc;
V o_1171 = default;
o_1171 = Arr();
{
double j_1172 = 0;
j_1172 = 0D;
while (true) {
if (!((j_1172 <= N_1099))) break;
PushC(o_1171, ref _mc1174[51], Call(Wp_29, V.Undef, Call(sAt_1100, V.Undef, ((V)(j_1172))), l_1168, Add(Call(HS_64, V.Undef, Call(sAt_1100, V.Undef, ((V)(j_1172)))), dh_1169)));
j_1172++;
}
}
return o_1171;
return default;
}, 2, "", true);
rev_1103 = Fn((V _arrowThis1182, int _argc1175, V q_1181, V _a1178, V _a1179, V _a1180, V[] _rest1176) => {
MC[] _mc1183 = _mc;
return InvokeC(InvokeC(q_1181, "slice", ref _mc1183[52]), "reverse", ref _mc1183[53]);
}, 1, "", true);
endArt_1104 = Fn((V _arrowThis1190, int _argc1184, V _a1186, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
V P_1191 = default;
double FZ_1192 = 0;
JsStrBuf e_1193 = null;
V pc_1194 = default;
P_1191 = FnTup((V _arrowThis1203, int _argc1195, V s_1201, V l_1202, V _a1199, V _a1200, V[] _rest1196) => {
return CallT(Wp_29, V.Undef, s_1201, l_1202, Add(Call(HS_64, V.Undef, s_1201), ((V)(0.6))));
}, 2, "", true);
FZ_1192 = (RS_58 - 1080D);
e_1193 = JsStrBuf.Local("");
{
double r_1204 = 0;
r_1204 = 0D;
while (true) {
if (!((r_1204 < 2D))) break;
{
double k_1206 = 0;
k_1206 = 0D;
while (true) {
if (!((k_1206 < 10D))) break;
e_1193.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1191, V.Undef, ((V)((FZ_1192 + (r_1204 * 26D)))), ((V)(((-1D) + (k_1206 / 5D))))), Call(P_1191, V.Undef, ((V)((FZ_1192 + ((r_1204 + 1D) * 26D)))), ((V)(((-1D) + (k_1206 / 5D))))), Call(P_1191, V.Undef, ((V)((FZ_1192 + ((r_1204 + 1D) * 26D)))), ((V)(((-1D) + ((k_1206 + 1D) / 5D))))), Call(P_1191, V.Undef, ((V)((FZ_1192 + (r_1204 * 26D)))), ((V)(((-1D) + ((k_1206 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1204 + k_1206)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1206++;
}
}
r_1204++;
}
}
pc_1194 = Fn((V _arrowThis1215, int _argc1208, V q_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
MC[] _mc1223 = _mc;
V o_1216 = default;
o_1216 = Arr();
{
double j_1217 = 0;
j_1217 = 0D;
while (true) {
if (!(Lt(((V)(j_1217)), GetLen(q_1214)))) break;
V A_1219 = default;
V B_1220 = default;
A_1219 = GetIdx(q_1214, j_1217);
B_1220 = GetIdx(q_1214, ((j_1217 + 1D) % ToNum(GetLen(q_1214))));
{
double m_1221 = 0;
m_1221 = 0D;
while (true) {
if (!((m_1221 < 4D))) break;
PushC(o_1216, ref _mc1223[54], Call(P_1191, V.Undef, Call(lerp_19, V.Undef, GetI(A_1219, 0), GetI(B_1220, 0), ((V)((m_1221 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1219, 1), GetI(B_1220, 1), ((V)((m_1221 / 4D))))));
m_1221++;
}
}
j_1217++;
}
}
return o_1216;
return default;
}, 1, "", true);
{
double s0_1224 = 0;
s0_1224 = (ToNum(LEN_57) - 246D);
while (true) {
if (!((s0_1224 > (FZ_1192 + 60D)))) break;
e_1193.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1194, V.Undef, Arr(Arr(((V)(s0_1224)), ((V)((-0.92)))), Arr(((V)((s0_1224 + 170D))), ((V)(0D))), Arr(((V)(s0_1224)), ((V)(0.92))), Arr(((V)((s0_1224 + 64D))), ((V)(0.92))), Arr(((V)((s0_1224 + 234D))), ((V)(0D))), Arr(((V)((s0_1224 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1224 = (s0_1224 - 260D);
}
}
return ((V)(e_1193.Str));
return default;
}, 0, "", true);
lipB_1105 = Call(shadow_794, V.Undef, ((V)(RS_58)), Add(LEN_57, ((V)(10D))));
lipB_1105 = ((V)(JsStrBuf.Begin().V(lipB_1105).S(lip_1101.Str).V(Call(endArt_1104, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1102, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1132[55], Call(rev_1103, V.Undef, Call(edge_1102, V.Undef, ((V)(1D)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1089, "face", ref _ic1121[98])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1102, V.Undef, ((V)(1D)), ((V)(WH_49))), "concat", ref _mc1132[56], Call(rev_1103, V.Undef, Call(edge_1102, V.Undef, ((V)(1.12)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1089, "top", ref _ic1121[99])).S("\" stroke=\"").V(GetC(L_1089, "side", ref _ic1121[100])).S("\" stroke-width=\"1\"/>").End()));
lipF_1106 = JsStrBuf.Local("");
lipF_1106.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1102, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1132[57], Call(rev_1103, V.Undef, Call(edge_1102, V.Undef, ((V)((-1.12))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1089, "side", ref _ic1121[101])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1102, V.Undef, ((V)((-1.12))), ((V)(WH_49))), "concat", ref _mc1132[58], Call(rev_1103, V.Undef, Call(edge_1102, V.Undef, ((V)((-1D))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1089, "top", ref _ic1121[102])).S("\" stroke=\"").V(GetC(L_1089, "side", ref _ic1121[103])).S("\" stroke-width=\"1\"/>");
{
V hE_1226 = default;
V cap_1227 = default;
hE_1226 = Call(HS_64, V.Undef, LEN_57);
cap_1227 = Fn((V _arrowThis1236, int _argc1228, V l0_1234, V l1_1235, V _a1232, V _a1233, V[] _rest1229) => {
IC[] _ic1237 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, LEN_57, l0_1234, ((V)((ToNum(hE_1226) - 9D)))), Call(Wp_29, V.Undef, LEN_57, l1_1235, ((V)((ToNum(hE_1226) - 9D)))), Call(Wp_29, V.Undef, LEN_57, l1_1235, Add(hE_1226, ((V)(WH_49)))), Call(Wp_29, V.Undef, LEN_57, l0_1234, Add(hE_1226, ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1089, "side", ref _ic1237[104])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1105 = ((V)(JsStrBuf.Begin().V(lipB_1105).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, LEN_57, ((V)((-1.12))), ((V)((ToNum(hE_1226) - 9D)))), Call(Wp_29, V.Undef, LEN_57, ((V)(1.12)), ((V)((ToNum(hE_1226) - 9D)))), Call(Wp_29, V.Undef, LEN_57, ((V)(1.12)), hE_1226), Call(Wp_29, V.Undef, LEN_57, ((V)((-1.12))), hE_1226)))).S("\" fill=\"").V(GetC(L_1089, "side", ref _ic1121[105])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, LEN_57, ((V)((-1D))), Add(hE_1226, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, LEN_57, ((V)(1D)), Add(hE_1226, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1227, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1106.V(Call(cap_1227, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_762, "innerHTML", ((V)(b_1090.Str)), ref _ic1121[106]);
SetC(gEnd_764, "innerHTML", lipB_1105, ref _ic1121[107]);
SetC(gEndF_773, "innerHTML", ((V)(lipF_1106.Str)), ref _ic1121[108]);
f_1091.V(Add(Call(post_787, V.Undef, L_1089, ((V)(a_1092)), ((V)(lN_1094)), ((V)(0D)), ((V)(RT_1096)), ((V)(7D))), Call(post_787, V.Undef, L_1089, ((V)(z_1093)), ((V)(lN_1094)), ((V)(0D)), ((V)(RT_1096)), ((V)(7D)))));
lad_1107 = FnTup((V _arrowThis1245, int _argc1238, V s_1244, V _a1241, V _a1242, V _a1243, V[] _rest1239) => {
return new Tup(Call(Wp_29, V.Undef, s_1244, ((V)((lN_1094 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1244, ((V)(lN_1094)), ((V)((HT_62 + 18D)))));
}, 1, "", true);
f_1091.V(Add(Call(bar_1097, V.Undef, Call(lad_1107, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1097, V.Undef, Call(lad_1107, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1246 = 0;
h_1246 = 6D;
while (true) {
if (!(((h_1246 + 80D) < HT_62))) break;
f_1091.V(Add(Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lN_1094)), ((V)(h_1246))), Call(Wp_29, V.Undef, ((V)(z_1093)), ((V)(lN_1094)), ((V)((h_1246 + 80D))))), ((V)(3D))), Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1093)), ((V)(lN_1094)), ((V)(h_1246))), Call(Wp_29, V.Undef, ((V)(a_1092)), ((V)(lN_1094)), ((V)((h_1246 + 80D))))), ((V)(3D)))));
h_1246 = (h_1246 + 92D);
}
}
{
double k_1248 = 0;
k_1248 = 1D;
while (true) {
if (!((k_1248 <= 38D))) break;
double h_1250 = 0;
double l_1251 = 0;
h_1250 = ((k_1248 * HT_62) / 39D);
l_1251 = ((lN_1094 - 1D) + ((1D * h_1250) / (HT_62 + 18D)));
f_1091.V(Call(bar_1097, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1251)), ((V)(h_1250))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1251)), ((V)(h_1250)))), ((V)(3D))));
k_1248++;
}
}
SetC(gStartF_770, "innerHTML", ((V)(f_1091.Str)), ref _ic1121[109]);
return default;
}, 0, "buildStatic", false);
gen_807 = Fn((V _self1252, int _argc1253, V seed_1259, V _a1256, V _a1257, V _a1258, V[] _rest1254) => {
MC[] _mc1333 = _mc;
V R_1260 = default;
V @out_1261 = default;
V SW_1262 = default;
V OUT_1263 = default;
double sw_1264 = 0;
V add_1265 = default;
V LN_1266 = default;
V rampRow_1267 = default;
double s_1268 = 0;
double GAP_1269 = 0;
double GAPL_1270 = 0;
V res_1271 = default;
V rowS_1272 = default;
double sh_1273 = 0;
double aft_1274 = 0;
if (_self1252.IsNullish) _self1252 = GlobalV;
R_1260 = Call(rnd_37, V.Undef, seed_1259);
@out_1261 = Arr();
SW_1262 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1263 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1264 = 0D;
add_1265 = Fn((V _arrowThis1285, int _argc1275, V t_1281, V s_1282, V l_1283, V x_1284, V[] _rest1276) => {
MC[] _mc1286 = _mc;
if (Truthy(GetK(OUT_1263, t_1281))) {
t_1281 = GetIdx(SW_1262, (sw_1264++ % 3D));
}
PushC(@out_1261, ref _mc1286[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1281, s_1282, l_1283, ((V)(0D))), GetK(DEF_67, t_1281), x_1284));
return default;
}, 4, "", true);
LN_1266 = LANES_39;
rampRow_1267 = Fn((V _arrowThis1294, int _argc1287, V s_1293, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
V r_1295 = default;
double n_1296 = 0;
double a_1297 = 0;
r_1295 = Call(R_1260, V.Undef);
n_1296 = (LtN(r_1295, 0.4) ? 1D : (LtN(r_1295, 0.8) ? 2D : 3D));
a_1297 = System.Math.Floor((ToNum(Call(R_1260, V.Undef)) * (4D - n_1296)));
Call(add_1265, V.Undef, ((V)("ramp")), s_1293, ((V)((ToNum(Add(GetIdx(LN_1266, a_1297), GetIdx(LN_1266, ((a_1297 + n_1296) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1296) - 0.03))))), ((V)(n_1296))));
Call(add_1265, V.Undef, ((V)("log")), Add(s_1293, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1268 = 740D;
while ((s_1268 < (RS_58 - 1150D))) {
V sec_1298 = default;
V r_1299 = default;
double ai_1300 = 0;
V A_1301 = default;
V B_1302 = default;
V soft_1303 = default;
sec_1298 = Call(secAt_61, V.Undef, ((V)(s_1268)));
r_1299 = Call(R_1260, V.Undef);
ai_1300 = System.Math.Floor((ToNum(Call(R_1260, V.Undef)) * 3D));
A_1301 = GetIdx(LN_1266, ai_1300);
B_1302 = GetIdx(LN_1266, (((ai_1300 + 1D) + System.Math.Floor((ToNum(Call(R_1260, V.Undef)) * 2D))) % 3D));
soft_1303 = Fn((V _arrowThis1310, int _argc1304, V _a1306, V _a1307, V _a1308, V _a1309, V[] _rest1305) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1260, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1298, "meadow")) {
if (LtN(r_1299, 0.34)) {
Call(add_1265, V.Undef, Call(soft_1303, V.Undef), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.6)) {
Call(add_1265, V.Undef, ((V)("slick")), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.85)) {
Call(add_1265, V.Undef, Call(soft_1303, V.Undef), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("slick")), ((V)((s_1268 + 20D))), B_1302);
} else {
if ((s_1268 > 3000D)) {
Call(rampRow_1267, V.Undef, ((V)(s_1268)));
} else {
Call(add_1265, V.Undef, Call(soft_1303, V.Undef), ((V)(s_1268)), A_1301);
}
}
}
}
} else {
if (SEqS(sec_1298, "garden")) {
if (LtN(r_1299, 0.25)) {
Call(add_1265, V.Undef, ((V)("gnome")), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.45)) {
Call(add_1265, V.Undef, ((V)("gnome")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("bucket")), ((V)((s_1268 + 200D))), B_1302);
} else {
if (LtN(r_1299, 0.6)) {
Call(add_1265, V.Undef, ((V)("mud")), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.8)) {
Call(add_1265, V.Undef, ((V)("slick")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("gnome")), ((V)((s_1268 + 190D))), A_1301);
} else {
if (LtN(r_1299, 0.9)) {
Call(add_1265, V.Undef, ((V)("gold")), ((V)(s_1268)), A_1301);
} else {
Call(rampRow_1267, V.Undef, ((V)(s_1268)));
}
}
}
}
}
} else {
if (SEqS(sec_1298, "farm")) {
if (LtN(r_1299, 0.25)) {
Call(add_1265, V.Undef, ((V)("hay")), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.45)) {
Call(add_1265, V.Undef, ((V)("hay")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("hay")), ((V)((s_1268 + 210D))), B_1302);
} else {
if (LtN(r_1299, 0.62)) {
Call(rampRow_1267, V.Undef, ((V)(s_1268)));
} else {
if (LtN(r_1299, 0.78)) {
Call(add_1265, V.Undef, ((V)("mud")), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.92)) {
Call(add_1265, V.Undef, ((V)("hay")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("slick")), ((V)(s_1268)), B_1302);
} else {
Call(add_1265, V.Undef, ((V)("hay")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("gold")), ((V)((s_1268 + 160D))), B_1302);
}
}
}
}
}
} else {
if (SEqS(sec_1298, "sprinkle")) {
if (LtN(r_1299, 0.28)) {
Call(add_1265, V.Undef, ((V)("slick")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("slick")), ((V)((s_1268 + 200D))), B_1302);
} else {
if (LtN(r_1299, 0.45)) {
Call(add_1265, V.Undef, ((V)("rock")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("slick")), ((V)(s_1268)), B_1302);
} else {
if (LtN(r_1299, 0.62)) {
Call(add_1265, V.Undef, ((V)("rock")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("rock")), ((V)((s_1268 + 210D))), B_1302);
} else {
if (LtN(r_1299, 0.74)) {
Call(add_1265, V.Undef, ((V)("mud")), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.86)) {
Call(add_1265, V.Undef, ((V)("gold")), ((V)(s_1268)), A_1301);
} else {
Call(rampRow_1267, V.Undef, ((V)(s_1268)));
}
}
}
}
}
} else {
if (LtN(r_1299, 0.3)) {
Call(add_1265, V.Undef, ((V)("rock")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("gnome")), ((V)((s_1268 + 210D))), B_1302);
} else {
if (LtN(r_1299, 0.55)) {
Call(add_1265, V.Undef, ((V)("slick")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("rock")), ((V)((s_1268 + 200D))), A_1301);
} else {
if (LtN(r_1299, 0.75)) {
Call(add_1265, V.Undef, ((V)("hay")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("slick")), ((V)(s_1268)), B_1302);
} else {
if (LtN(r_1299, 0.82)) {
Call(add_1265, V.Undef, ((V)("mud")), ((V)(s_1268)), A_1301);
} else {
if (LtN(r_1299, 0.92)) {
Call(rampRow_1267, V.Undef, ((V)(s_1268)));
} else {
Call(add_1265, V.Undef, ((V)("rock")), ((V)(s_1268)), A_1301);
Call(add_1265, V.Undef, ((V)("gold")), ((V)((s_1268 + 170D))), B_1302);
}
}
}
}
}
}
}
}
}
s_1268 = (s_1268 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1268 / ToNum(LEN_57)))))) * (0.88 + (ToNum(Call(R_1260, V.Undef)) * 0.3))));
}
GAP_1269 = 460D;
GAPL_1270 = 1150D;
res_1271 = Arr();
rowS_1272 = ((V)((-1000000000D)));
sh_1273 = 0D;
aft_1274 = 0D;
InvokeC(InvokeC(@out_1261, "sort", ref _mc1333[62], Fn((V _arrowThis1331, int _argc1323, V a_1329, V b_1330, V _a1327, V _a1328, V[] _rest1324) => {
IC[] _ic1332 = _ic;
return ((V)((ToNum(GetC(a_1329, "s", ref _ic1332[116])) - ToNum(GetC(b_1330, "s", ref _ic1332[117])))));
}, 2, "", true)), "forEach", ref _mc1333[63], Fn((V _arrowThis1318, int _argc1311, V q_1317, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
MC[] _mc1322 = _mc;
IC[] _ic1321 = _ic;
double g_1319 = 0;
double gp_1320 = 0;
OpSetC(q_1317, "s", 0, ((V)(sh_1273)), ref _ic1321[110]);
g_1319 = (ToNum(GetC(q_1317, "s", ref _ic1321[111])) - ToNum(rowS_1272));
if (SEqS(GetC(q_1317, "t", ref _ic1321[112]), "log")) {
rowS_1272 = GetC(q_1317, "s", ref _ic1321[113]);
aft_1274 = 1D;
PushC(res_1271, ref _mc1322[60], q_1317);
return default;
}
gp_1320 = (NumTruthy(aft_1274) ? GAPL_1270 : GAP_1269);
if (((g_1319 >= 40D) && (g_1319 < gp_1320))) {
sh_1273 = (sh_1273 + (gp_1320 - g_1319));
OpSetC(q_1317, "s", 0, ((V)((gp_1320 - g_1319))), ref _ic1321[114]);
}
if ((g_1319 >= 40D)) {
rowS_1272 = GetC(q_1317, "s", ref _ic1321[115]);
aft_1274 = 0D;
}
PushC(res_1271, ref _mc1322[61], q_1317);
return default;
}, 1, "", true));
return InvokeC(res_1271, "filter", ref _mc1333[64], Fn((V _arrowThis1341, int _argc1334, V q_1340, V _a1337, V _a1338, V _a1339, V[] _rest1335) => {
IC[] _ic1342 = _ic;
return ((LtN(GetC(q_1340, "s", ref _ic1342[118]), (RS_58 - 1150D)) && (!SEqS(GetC(q_1340, "t", ref _ic1342[119]), "slick") || LtN(Call(R_1260, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_808 = Fn((V _self1343, int _argc1344, V it_1350, V _a1347, V _a1348, V _a1349, V[] _rest1345) => {
MC[] _mc1353 = _mc;
IC[] _ic1352 = _ic;
V html_1351 = default;
if (_self1343.IsNullish) _self1343 = GlobalV;
html_1351 = InvokeK(ART_73, GetC(it_1350, "t", ref _ic1352[120]), it_1350);
if (Truthy(GetC(it_1350, "flat", ref _ic1352[121]))) {
SetC(it_1350, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1350, "s", ref _ic1352[122]), GetC(it_1350, "l", ref _ic1352[123]), Call(HS_64, V.Undef, GetC(it_1350, "s", ref _ic1352[124]))))).S(")").End()))), gDecal_765), ref _ic1352[125]);
SetC(GetC(it_1350, "el", ref _ic1352[126]), "innerHTML", html_1351, ref _ic1352[127]);
} else {
SetC(it_1350, "o", Call(addStand_783, V.Undef, html_1351, GetC(it_1350, "s", ref _ic1352[128]), GetC(it_1350, "l", ref _ic1352[129]), Call(HS_64, V.Undef, GetC(it_1350, "s", ref _ic1352[130]))), ref _ic1352[131]);
SetC(it_1350, "el", GetC(GetC(it_1350, "o", ref _ic1352[132]), "el", ref _ic1352[133]), ref _ic1352[134]);
}
PushC(alive_806, ref _mc1353[65], it_1350);
return default;
}, 1, "spawn", false);
despawn_809 = Fn((V _self1354, int _argc1355, V it_1361, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
MC[] _mc1363 = _mc;
IC[] _ic1362 = _ic;
if (_self1354.IsNullish) _self1354 = GlobalV;
if (Truthy(GetC(it_1361, "o", ref _ic1362[135]))) {
Call(dropStand_784, V.Undef, GetC(it_1361, "o", ref _ic1362[136]));
} else {
if (Truthy(GetC(it_1361, "el", ref _ic1362[137]))) {
InvokeC(GetC(it_1361, "el", ref _ic1362[138]), "remove", ref _mc1363[66]);
}
}
SetC(it_1361, "el", SetC(it_1361, "o", V.Null, ref _ic1362[139]), ref _ic1362[140]);
return default;
}, 1, "despawn", false);
feed_810 = Fn((V _self1364, int _argc1365, V sc_1371, V z_1372, V _a1369, V _a1370, V[] _rest1366) => {
MC[] _mc1378 = _mc;
IC[] _ic1375 = _ic;
double lo_1373 = 0;
V hi_1374 = default;
if (_self1364.IsNullish) _self1364 = GlobalV;
lo_1373 = (ToNum(sc_1371) - (700D / ToNum(z_1372)));
hi_1374 = Add(sc_1371, ((V)((1300D / ToNum(z_1372)))));
while ((Lt(((V)(nextI_805)), GetLen(items_804)) && Lt(GetC(GetIdx(items_804, nextI_805), "s", ref _ic1375[141]), hi_1374))) {
if (GtN(GetC(GetIdx(items_804, nextI_805), "s", ref _ic1375[142]), lo_1373)) {
Call(spawn_808, V.Undef, GetIdx(items_804, nextI_805));
}
nextI_805++;
}
{
double i_1376 = 0;
i_1376 = (ToNum(GetLen(alive_806)) - 1D);
while (true) {
if (!((i_1376 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_806, i_1376), "s", ref _ic1375[143]), lo_1373)) {
Call(despawn_809, V.Undef, GetIdx(alive_806, i_1376));
InvokeC(alive_806, "splice", ref _mc1378[67], ((V)(i_1376)), ((V)(1D)));
}
i_1376--;
}
}
return default;
}, 2, "feed", false);
meter_824 = Fn((V _self1379, int _argc1380, V v_1386, V _a1383, V _a1384, V _a1385, V[] _rest1381) => {
MC[] _mc1394 = _mc;
IC[] _ic1398 = _ic;
double k_1387 = 0;
Tup tr_1388 = default;
V fl_1389 = default;
JsStrBuf sd_1390 = null;
if (_self1379.IsNullish) _self1379 = GlobalV;
k_1387 = Round(ToNum(v_1386));
if (Truthy((((k_1387 == spK_822) ? V.True : V.False) is var _t1393 && Truthy(_t1393) ? _t1393 : ((((V)(k_1387)) is var _t1391 && !Truthy(_t1391) ? _t1391 : (((ToNum(tNow_839) - ToNum(spAt_823)) < 125D) ? V.True : V.False)) is var _t1392 && !Truthy(_t1392) ? _t1392 : (Ge(tNow_839, spAt_823) ? V.True : V.False))))) {
return default;
}
spK_822 = k_1387;
spAt_823 = tNow_839;
tr_1388 = CallT(tierOf_66, V.Undef, ((V)(k_1387)));
fl_1389 = Call(r2_20, V.Undef, ((V)((arcL_813 * ToNum(Call(cl_18, V.Undef, ((V)((k_1387 / 110D))), ((V)(0D)), ((V)(1D))))))));
InvokeC(spArc_815, "setAttribute", ref _mc1394[68], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(fl_1389).S(" 999").End())));
InvokeC(spArc_815, "setAttribute", ref _mc1394[69], ((V)("stroke")), ((V)(((k_1387 < 42D) ? "#3aa774" : ((k_1387 < 60D) ? "#2fa9c4" : ((k_1387 < 80D) ? "#f0a020" : ((k_1387 < 100D) ? "#f06a30" : "#e8407e")))))));
sd_1390 = JsStrBuf.Local("");
{
double q_1395 = 0;
q_1395 = 3D;
while (true) {
if (!(Lt(((V)((q_1395 + 3D))), fl_1389))) break;
sd_1390.V(Call(r2_20, V.Undef, ((V)(Min(3D, ((ToNum(fl_1389) - q_1395) - 3D)))))).S(" 2.4 ");
q_1395 = (q_1395 + 5.4);
}
}
InvokeC(spSt_816, "setAttribute", ref _mc1394[70], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V((((V)(sd_1390.Str)) is var _t1397 && Truthy(_t1397) ? _t1397 : ((V)("0 ")))).S("999").End())));
InvokeC(spSh_817, "setAttribute", ref _mc1394[71], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(Max(0D, ((ToNum(fl_1389) * 0.93) - 4D)))))).S(" 999").End())));
SetC(spTx_818, "textContent", ((V)(ToStrS(((V)(k_1387))))), ref _ic1398[144]);
if (!SEq(GetC(tierTx_821, "textContent", ref _ic1398[145]), tr_1388.Get(1))) {
SetC(tierTx_821, "textContent", tr_1388.Get(1), ref _ic1398[146]);
InvokeC(tierR_820, "setAttribute", ref _mc1394[72], ((V)("fill")), ((V)(((k_1387 < 42D) ? "#5fb8ff" : ((k_1387 < 60D) ? "#3c9fdc" : ((k_1387 < 80D) ? "#2ba7a6" : ((k_1387 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_830 = Fn((V _self1399, int _argc1400, V _a1402, V _a1403, V _a1404, V _a1405, V[] _rest1401) => {
MC[] _mc1407 = _mc;
IC[] _ic1406 = _ic;
if (_self1399.IsNullish) _self1399 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1406[147]), "getItem", ref _mc1407[73], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1408) {
V e_1409 = default;
e_1409 = Caught(_ex1408);

}
if (Truthy(AU_829)) {
return default;
}
try {
V AC_1410 = default;
V c_1411 = default;
double n_1412 = 0;
V b_1413 = default;
V d_1414 = default;
V src_1415 = default;
V f_1416 = default;
V g_1417 = default;
AC_1410 = (GetC(GV("window", ref _ic1406[148]), "AudioContext", ref _ic1406[149]) is var _t1418 && Truthy(_t1418) ? _t1418 : GetC(GV("window", ref _ic1406[150]), "webkitAudioContext", ref _ic1406[151]));
c_1411 = New(AC_1410);
n_1412 = (ToNum(GetC(c_1411, "sampleRate", ref _ic1406[152])) * 2D);
b_1413 = InvokeC(c_1411, "createBuffer", ref _mc1407[74], ((V)(1D)), ((V)(n_1412)), GetC(c_1411, "sampleRate", ref _ic1406[153]));
d_1414 = InvokeC(b_1413, "getChannelData", ref _mc1407[75], ((V)(0D)));
{
double i_1419 = 0;
i_1419 = 0D;
while (true) {
if (!((i_1419 < n_1412))) break;
SetIdx(d_1414, i_1419, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1406[154]), "random", ref _mc1407[76])) * 2D) - 1D))));
i_1419++;
}
}
src_1415 = InvokeC(c_1411, "createBufferSource", ref _mc1407[77]);
SetC(src_1415, "buffer", b_1413, ref _ic1406[155]);
SetC(src_1415, "loop", (true ? V.True : V.False), ref _ic1406[156]);
f_1416 = InvokeC(c_1411, "createBiquadFilter", ref _mc1407[78]);
SetC(f_1416, "type", ((V)("bandpass")), ref _ic1406[157]);
SetC(GetC(f_1416, "Q", ref _ic1406[158]), "value", ((V)(0.9)), ref _ic1406[159]);
g_1417 = InvokeC(c_1411, "createGain", ref _mc1407[79]);
SetC(GetC(g_1417, "gain", ref _ic1406[160]), "value", ((V)(0D)), ref _ic1406[161]);
InvokeC(src_1415, "connect", ref _mc1407[80], f_1416);
InvokeC(f_1416, "connect", ref _mc1407[81], g_1417);
InvokeC(g_1417, "connect", ref _mc1407[82], GetC(c_1411, "destination", ref _ic1406[162]));
InvokeC(src_1415, "start", ref _mc1407[83]);
AU_829 = Lit(ref _sh[39], _ln[39], c_1411, f_1416, g_1417, src_1415);
} catch (System.Exception _ex1421) {
V e_1422 = default;
e_1422 = Caught(_ex1421);
AU_829 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_831 = Fn((V _self1423, int _argc1424, V v_1430, V on_1431, V _a1428, V _a1429, V[] _rest1425) => {
MC[] _mc1434 = _mc;
IC[] _ic1433 = _ic;
V t_1432 = default;
if (_self1423.IsNullish) _self1423 = GlobalV;
if (!(Truthy(AU_829))) {
return default;
}
t_1432 = GetC(GetC(AU_829, "c", ref _ic1433[163]), "currentTime", ref _ic1433[164]);
InvokeC(GetC(GetC(AU_829, "f", ref _ic1433[165]), "frequency", ref _ic1433[166]), "setTargetAtTime", ref _mc1434[84], ((V)((260D + (ToNum(v_1430) * 13D)))), t_1432, ((V)(0.12)));
InvokeC(GetC(GetC(AU_829, "g", ref _ic1433[167]), "gain", ref _ic1433[168]), "setTargetAtTime", ref _mc1434[85], (Truthy(on_1431) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1430) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1432, ((V)((Truthy(on_1431) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_832 = Fn((V _self1435, int _argc1436, V _a1438, V _a1439, V _a1440, V _a1441, V[] _rest1437) => {
MC[] _mc1444 = _mc;
IC[] _ic1443 = _ic;
V a_1442 = default;
if (_self1435.IsNullish) _self1435 = GlobalV;
if (!(Truthy(AU_829))) {
return default;
}
a_1442 = AU_829;
AU_829 = V.Null;
try {
InvokeC(GetC(GetC(a_1442, "g", ref _ic1443[171]), "gain", ref _ic1443[172]), "setTargetAtTime", ref _mc1444[86], ((V)(0D)), GetC(GetC(a_1442, "c", ref _ic1443[169]), "currentTime", ref _ic1443[170]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1443[177]), V.Undef, Fn((V _arrowThis1462, int _argc1456, V _a1458, V _a1459, V _a1460, V _a1461, V[] _rest1457) => {
MC[] _mc1464 = _mc;
IC[] _ic1463 = _ic;
try {
InvokeC(GetC(a_1442, "src", ref _ic1463[175]), "stop", ref _mc1464[89]);
InvokeC(GetC(a_1442, "c", ref _ic1463[176]), "close", ref _mc1464[90]);
} catch (System.Exception _ex1465) {
V e_1455 = default;
e_1455 = Caught(_ex1465);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1466) {
V e_1467 = default;
e_1467 = Caught(_ex1466);

}
return default;
}, 0, "windOff", false);
padOn_848 = Fn((V _self1468, int _argc1469, V on_1475, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
MC[] _mc1478 = _mc;
IC[] _ic1477 = _ic;
if (_self1468.IsNullish) _self1468 = GlobalV;
if (Truthy((on_1475 is var _t1476 && !Truthy(_t1476) ? _t1476 : (!(Truthy(pad_847)) ? V.True : V.False)))) {
pad_847 = InvokeC(ctx_748, "D", ref _mc1478[91], ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_748, "crl", ref _ic1477[178]), "parentNode", ref _ic1477[179]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1478[99], Fn((V _arrowThis1492, int _argc1479, V _a1481, V _a1482, V _a1483, V _a1484, V[] _rest1480) => {
MC[] _mc1494 = _mc;
IC[] _ic1495 = _ic;
V b_1493 = default;
V d_1487 = default;
V side_1489 = default;
V path_1491 = default;
{ V _t1485 = ListOf(_a1481);
{ V _t1486 = GetIdx(_t1485, 0D);
d_1487 = _t1486; }
{ V _t1488 = GetIdx(_t1485, 1D);
side_1489 = _t1488; }
{ V _t1490 = GetIdx(_t1485, 2D);
path_1491 = _t1490; }
}
b_1493 = InvokeC(ctx_748, "D", ref _mc1494[92], ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1489).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_847);
SetC(b_1493, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1491).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1495[180]);
InvokeC(b_1493, "addEventListener", ref _mc1494[95], ((V)("pointerdown")), Fn((V _arrowThis1503, int _argc1496, V e_1502, V _a1499, V _a1500, V _a1501, V[] _rest1497) => {
MC[] _mc1504 = _mc;
IC[] _ic1505 = _ic;
InvokeC(e_1502, "preventDefault", ref _mc1504[93]);
InvokeC(e_1502, "stopPropagation", ref _mc1504[94]);
if (!SEqS(GetC(st_845, "phase", ref _ic1505[181]), "ride")) {
return default;
}
Call(lane_851, V.Undef, d_1487);
SetC(GetC(b_1493, "style", ref _ic1505[182]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1505[183]);
Call(GV("setTimeout", ref _ic1505[188]), V.Undef, Fn((V _arrowThis1520, int _argc1514, V _a1516, V _a1517, V _a1518, V _a1519, V[] _rest1515) => {
IC[] _ic1521 = _ic;
SetC(GetC(b_1493, "style", ref _ic1521[186]), "transform", ((V)("")), ref _ic1521[187]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1494[98], Fn((V _arrowThis1529, int _argc1522, V ev_1528, V _a1525, V _a1526, V _a1527, V[] _rest1523) => {
MC[] _mc1539 = _mc;
return InvokeC(b_1493, "addEventListener", ref _mc1539[97], ev_1528, Fn((V _arrowThis1537, int _argc1530, V e_1536, V _a1533, V _a1534, V _a1535, V[] _rest1531) => {
MC[] _mc1538 = _mc;
return InvokeC(e_1536, "stopPropagation", ref _mc1538[96]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_847)) {
SetC(GetC(pad_847, "style", ref _ic1477[189]), "display", ((V)((Truthy(on_1475) ? "" : "none"))), ref _ic1477[190]);
}
return default;
}, 1, "padOn", false);
pace_850 = Fn((V _self1540, int _argc1541, V n_1547, V m_1548, V _a1545, V _a1546, V[] _rest1542) => {
MC[] _mc1564 = _mc;
IC[] _ic1550 = _ic;
V P_1549 = default;
if (_self1540.IsNullish) _self1540 = GlobalV;
P_1549 = GetC(GV("window", ref _ic1550[191]), "__ygPace", ref _ic1550[192]);
if (Truthy((n_1547 is var _t1551 && !Truthy(_t1551) ? _t1551 : P_1549))) {
n_1547 = ((V)(System.Math.Floor((ToNum(P_1549) / 10D))));
m_1548 = ((V)((ToNum(P_1549) % 10D)));
}
InvokeC(friends_840, "forEach", ref _mc1564[100], Fn((V _arrowThis1560, int _argc1552, V f_1558, V i_1559, V _a1556, V _a1557, V[] _rest1553) => {
IC[] _ic1562 = _ic;
V I_1561 = default;
I_1561 = GetC(GetC(f_1558, "c", ref _ic1562[193]), "I", ref _ic1562[194]);
if (Truthy(I_1561)) {
SetC(I_1561, "sqHold", (!(Truthy(n_1547)) ? V.True : V.False), ref _ic1562[195]);
SetC(I_1561, "sqEvery", (n_1547 is var _t1563 && Truthy(_t1563) ? _t1563 : ((V)(2D))), ref _ic1562[196]);
SetC(I_1561, "sqK", i_1559, ref _ic1562[197]);
}
return default;
}, 2, "", true));
if (Truthy(GetC(me_833, "I", ref _ic1550[198]))) {
SetC(GetC(me_833, "I", ref _ic1550[199]), "sqEvery", (m_1548 is var _t1565 && Truthy(_t1565) ? _t1565 : ((V)(1D))), ref _ic1550[200]);
SetC(GetC(me_833, "I", ref _ic1550[201]), "sqK", ((V)(0D)), ref _ic1550[202]);
}
return default;
}, 2, "pace", false);
lane_851 = Fn((V _self1566, int _argc1567, V d_1573, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
IC[] _ic1575 = _ic;
V o_1574 = default;
if (_self1566.IsNullish) _self1566 = GlobalV;
o_1574 = GetC(st_845, "lane", ref _ic1575[203]);
SetC(st_845, "lane", Call(cl_18, V.Undef, Add(GetC(st_845, "lane", ref _ic1575[204]), d_1573), ((V)(0D)), ((V)(2D))), ref _ic1575[205]);
SetC(st_845, "tgt", GetK(LANES_39, GetC(st_845, "lane", ref _ic1575[206])), ref _ic1575[207]);
if ((!SEq(GetC(st_845, "lane", ref _ic1575[208]), o_1574) && SEqS(GetC(st_845, "phase", ref _ic1575[209]), "ride"))) {
Tup p_1576 = default;
p_1576 = CallT(scr_846, V.Undef, GetC(st_845, "s", ref _ic1575[210]), GetC(st_845, "l", ref _ic1575[211]), GetC(st_845, "h", ref _ic1575[212]));
Invoke(ctx_748, "burst", ((V)((ToNum(p_1576.Get(0)) - 14D))), Add(p_1576.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[42], _ln[42], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_852 = Fn((V _self1577, int _argc1578, V _a1580, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
MC[] _mc1585 = _mc;
IC[] _ic1584 = _ic;
if (_self1577.IsNullish) _self1577 = GlobalV;
Call(setLen_60, V.Undef, GetC(GetC(ctx_748, "G", ref _ic1584[213]), "_len", ref _ic1584[214]));
Object_assign(st_845, Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), Call(HS_64, V.Undef, ((V)(ST0_55))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_806, "forEach", ref _mc1585[101], despawn_809);
alive_806 = Arr();
items_804 = Call(gen_807, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1584[215]), "random", ref _mc1585[102])) * 9000D))))));
nextI_805 = 0D;
{
foreach (V _k1586 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_785, "keys", ref _mc1585[103])).V)) {
V i_1587 = default;
i_1587 = _k1586;
Call(dropChunk_801, V.Undef, i_1587);
}
}
Call(buildStatic_803, V.Undef);
InvokeC(me_833, "hide", ref _mc1585[104], (false ? V.True : V.False));
InvokeC(me_833, "play", ref _mc1585[105], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_855 = Fn((V _self1588, int _argc1589, V t_1595, V _a1592, V _a1593, V _a1594, V[] _rest1590) => {
MC[] _mc1610 = _mc;
IC[] _ic1600 = _ic;
V sk_1596 = default;
double ahead_1597 = 0;
V best_1598 = default;
double bs_1599 = 0;
if (_self1588.IsNullish) _self1588 = GlobalV;
if (((ToNum(t_1595) - ToNum(GetC(st_845, "botT", ref _ic1600[216]))) < (120D - (ToNum(GetC(st_845, "bot", ref _ic1600[217])) * 60D)))) {
return default;
}
SetC(st_845, "botT", t_1595, ref _ic1600[218]);
sk_1596 = GetC(st_845, "bot", ref _ic1600[219]);
ahead_1597 = (290D + (ToNum(sk_1596) * 370D));
best_1598 = GetC(st_845, "tgt", ref _ic1600[220]);
bs_1599 = (-1000000000D);
{
foreach (V _k1601 in new JsIter(LANES_39)) {
V c_1602 = default;
c_1602 = _k1601;
double sc_1603 = 0;
sc_1603 = ((-System.Math.Abs((ToNum(c_1602) - ToNum(GetC(st_845, "l", ref _ic1600[221]))))) * 0.6);
{
foreach (V _k1604 in new JsIter(alive_806)) {
V q_1605 = default;
q_1605 = _k1604;
double ds_1606 = 0;
V near_1607 = default;
double w_1608 = 0;
ds_1606 = (ToNum(GetC(q_1605, "s", ref _ic1600[222])) - ToNum(GetC(st_845, "s", ref _ic1600[223])));
if (Truthy(((((ds_1606 < (-10D)) || (ds_1606 > ahead_1597)) ? V.True : V.False) is var _t1609 && Truthy(_t1609) ? _t1609 : GetC(q_1605, "hit", ref _ic1600[224])))) {
continue;
}
near_1607 = (Lt(((V)(System.Math.Abs((ToNum(c_1602) - ToNum(GetC(q_1605, "l", ref _ic1600[225])))))), Add(Add(GetC(q_1605, "hw", ref _ic1600[226]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1608 = (1D - ((ds_1606 / ahead_1597) * 0.5));
if (Truthy(near_1607)) {
sc_1603 = (sc_1603 + ((SEqS(GetC(q_1605, "k", ref _ic1600[232]), "hard") ? (-10D) : (SEqS(GetC(q_1605, "k", ref _ic1600[231]), "soft") ? (-6D) : (SEqS(GetC(q_1605, "k", ref _ic1600[230]), "mud") ? (-7D) : (SEqS(GetC(q_1605, "k", ref _ic1600[229]), "gold") ? 9D : (SEqS(GetC(q_1605, "k", ref _ic1600[228]), "boost") ? 7D : (SEqS(GetC(q_1605, "k", ref _ic1600[227]), "ramp") ? 8D : 0D)))))) * w_1608));
}
}
}
if ((sc_1603 > bs_1599)) {
bs_1599 = sc_1603;
best_1598 = c_1602;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1600[233]), "random", ref _mc1610[106]), sk_1596)) {
SetC(st_845, "tgt", best_1598, ref _ic1600[234]);
SetC(st_845, "lane", InvokeC(LANES_39, "indexOf", ref _mc1610[107], best_1598), ref _ic1600[235]);
}
return default;
}, 1, "botSteer", false);
hits_856 = Fn((V _self1611, int _argc1612, V _a1614, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
MC[] _mc1632 = _mc;
IC[] _ic1620 = _ic;
V L_1618 = default;
double sP_1619 = 0;
if (_self1611.IsNullish) _self1611 = GlobalV;
L_1618 = GetK(LOOK_68, look_753);
sP_1619 = Min(ToNum((GetC(st_845, "ps", ref _ic1620[236]) is var _t1621 && Truthy(_t1621) ? _t1621 : GetC(st_845, "s", ref _ic1620[237]))), ToNum(GetC(st_845, "s", ref _ic1620[238])));
{
foreach (V _k1622 in new JsIter(alive_806)) {
V q_1623 = default;
q_1623 = _k1622;
V bo_1624 = default;
Tup p_1625 = default;
V hard_1626 = default;
double dv_1627 = 0;
V v0_1628 = default;
bo_1624 = ((SEqS(GetC(q_1623, "k", ref _ic1620[239]), "boost") || SEqS(GetC(q_1623, "k", ref _ic1620[240]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1623, "hit", ref _ic1620[241]) is var _t1629 && Truthy(_t1629) ? _t1629 : (LtN(GetC(q_1623, "s", ref _ic1620[242]), ((sP_1619 - ToNum(GetC(q_1623, "hs", ref _ic1620[243]))) - 10D)) ? V.True : V.False)) is var _t1630 && Truthy(_t1630) ? _t1630 : (Gt(GetC(q_1623, "s", ref _ic1620[244]), Add(Add(GetC(st_845, "s", ref _ic1620[245]), GetC(q_1623, "hs", ref _ic1620[246])), ((V)(10D)))) ? V.True : V.False)) is var _t1631 && Truthy(_t1631) ? _t1631 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1623, "l", ref _ic1620[247])) - ToNum(GetC(st_845, "l", ref _ic1620[248])))))), Add(Add(GetC(q_1623, "hw", ref _ic1620[249]), ((V)(RW_45))), ((V)((Truthy(bo_1624) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_845, "ha", ref _ic1620[250]), (Truthy(bo_1624) ? 12D : (ToNum(GetC(q_1623, "hh", ref _ic1620[251])) - 2D))) && !SEqS(GetC(q_1623, "k", ref _ic1620[252]), "ramp"))) {
continue;
}
p_1625 = CallT(scr_846, V.Undef, GetC(st_845, "s", ref _ic1620[253]), GetC(st_845, "l", ref _ic1620[254]), GetC(st_845, "h", ref _ic1620[255]));
if (SEqS(GetC(q_1623, "k", ref _ic1620[256]), "ramp")) {
if (LtN(GetC(st_845, "ha", ref _ic1620[257]), 8D)) {
SetC(q_1623, "hit", ((V)(1D)), ref _ic1620[258]);
SetC(st_845, "vh", ((V)(470D)), ref _ic1620[259]);
SetC(st_845, "ha", ((V)(Max(ToNum(GetC(st_845, "ha", ref _ic1620[260])), 1D))), ref _ic1620[261]);
InvokeC(SFX_21, "boing", ref _mc1632[108]);
InvokeC(ctx_748, "toast", ref _mc1632[109], ((V)("Hop!")), p_1625.Get(0), ((V)((ToNum(p_1625.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1623, "hit", ((V)(1D)), ref _ic1620[262]);
if ((SEqS(GetC(q_1623, "k", ref _ic1620[263]), "boost") || SEqS(GetC(q_1623, "k", ref _ic1620[264]), "gold"))) {
double dv_1633 = 0;
dv_1633 = (((SEqS(GetC(q_1623, "k", ref _ic1620[265]), "gold") ? 12D : 6D) * ToNum(GetC(L_1618, "boost", ref _ic1620[266]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_845, "v", ref _ic1620[267])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_845, "v", 0, ((V)(dv_1633)), ref _ic1620[268]);
SetC(st_845, "boostT", ((V)(1D)), ref _ic1620[269]);
SetC(st_845, "punch", ((V)(1D)), ref _ic1620[270]);
SetC(st_845, "nitro", ((V)(1D)), ref _ic1620[271]);
SetC(st_845, "nk", ((V)((SEqS(GetC(q_1623, "k", ref _ic1620[272]), "gold") ? 1D : 0.65))), ref _ic1620[273]);
SetC(st_845, "shake", ((V)(Max(ToNum(GetC(st_845, "shake", ref _ic1620[274])), (SEqS(GetC(q_1623, "k", ref _ic1620[275]), "gold") ? 4D : 2.5)))), ref _ic1620[276]);
IncM(st_845, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1632[110]);
if (SEqS(GetC(q_1623, "k", ref _ic1620[277]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1632[111]);
}
InvokeC(ctx_748, "toast", ref _mc1632[112], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1623, "k", ref _ic1620[278]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1633)).End())), Add(p_1625.Get(0), ((V)(20D))), ((V)((ToNum(p_1625.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1623, "k", ref _ic1620[279]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_748, "burst", p_1625.Get(0), ((V)((ToNum(p_1625.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1623, "k", ref _ic1620[280]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1623, "el", ref _ic1620[281]))) {
SetC(GetC(GetC(q_1623, "el", ref _ic1620[282]), "style", ref _ic1620[283]), "opacity", ((V)(0.45)), ref _ic1620[284]);
}
continue;
}
if (SEqS(GetC(q_1623, "k", ref _ic1620[285]), "mud")) {
SetC(st_845, "mud", ((V)(0.55)), ref _ic1620[286]);
IncM(st_845, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1632[113]);
InvokeC(ctx_748, "toast", ref _mc1632[114], ((V)("Mud!")), Add(p_1625.Get(0), ((V)(20D))), ((V)((ToNum(p_1625.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_748, "burst", p_1625.Get(0), ((V)((ToNum(p_1625.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[45], _ln[45], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1626 = (SEqS(GetC(q_1623, "k", ref _ic1620[287]), "hard") ? V.True : V.False);
dv_1627 = ((Truthy(hard_1626) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_845, "v", ref _ic1620[288])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_845, "v", ref _ic1620[289])) - VB_38))))) * ToNum(GetC(L_1618, "hit", ref _ic1620[290])));
v0_1628 = GetC(st_845, "v", ref _ic1620[291]);
SetC(st_845, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_845, "v", ref _ic1620[292])) - dv_1627)))), ref _ic1620[293]);
SetC(st_845, "stun", ((V)((Truthy(hard_1626) ? 0.6 : 0.35))), ref _ic1620[294]);
IncM(st_845, "bonks", 1D, false);
SetC(st_845, "shake", ((V)((Truthy(hard_1626) ? 7D : 3.5))), ref _ic1620[295]);
SetC(st_845, "lv", Add((GetC(st_845, "lv", ref _ic1620[296]) is var _t1634 && Truthy(_t1634) ? _t1634 : ((V)(0D))), ((V)((Gt(GetC(st_845, "l", ref _ic1620[297]), GetC(q_1623, "l", ref _ic1620[298])) ? 2.4 : (-2.4))))), ref _ic1620[299]);
if (Truthy(hard_1626)) {
InvokeC(SFX_21, "thud", ref _mc1632[115]);
InvokeC(me_833, "play", ref _mc1632[116], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1620[302]), V.Undef, Fn((V _arrowThis1651, int _argc1645, V _a1647, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
MC[] _mc1653 = _mc;
IC[] _ic1652 = _ic;
return ((SEqS(GetC(st_845, "phase", ref _ic1652[301]), "ride") ? V.True : V.False) is var _t1654 && !Truthy(_t1654) ? _t1654 : InvokeC(me_833, "play", ref _mc1653[118], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1632[119]);
}
InvokeC(ctx_748, "toast", ref _mc1632[120], ((V)(string.Concat((Truthy(hard_1626) ? "Bonk!" : "Oof!"), (((ToNum(v0_1628) - ToNum(GetC(st_845, "v", ref _ic1620[304]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1628) - ToNum(GetC(st_845, "v", ref _ic1620[303]))))).End() : "")))), Add(p_1625.Get(0), ((V)(20D))), ((V)((ToNum(p_1625.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_748, "burst", p_1625.Get(0), ((V)((ToNum(p_1625.Get(1)) - 30D))), ((V)((Truthy(hard_1626) ? "star" : "dust"))), ((V)((Truthy(hard_1626) ? 8D : 9D))), Lit(ref _sh[46], _ln[46], ((V)(110D)), (SEqS(GetC(q_1623, "t", ref _ic1620[307]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1623, "t", ref _ic1620[306]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1623, "t", ref _ic1620[305]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1623, "el", ref _ic1620[308]) is var _t1655 && !Truthy(_t1655) ? _t1655 : (!SEqS(GetC(q_1623, "t", ref _ic1620[309]), "rock") ? V.True : V.False)) is var _t1656 && !Truthy(_t1656) ? _t1656 : (!SEqS(GetC(q_1623, "t", ref _ic1620[310]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1623, "el", ref _ic1620[311]), "classList", ref _ic1620[312]), "add", ref _mc1632[121], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_857 = Fn((V _self1657, int _argc1658, V _a1660, V _a1661, V _a1662, V _a1663, V[] _rest1659) => {
MC[] _mc1668 = _mc;
IC[] _ic1667 = _ic;
double vs_1664 = 0;
Tup p_1665 = default;
Tup tr_1666 = default;
if (_self1657.IsNullish) _self1657 = GlobalV;
SetC(st_845, "phase", ((V)("fly")), ref _ic1667[313]);
SetC(st_845, "lipV", GetC(st_845, "v", ref _ic1667[314]), ref _ic1667[315]);
SetC(st_845, "tf", tNow_839, ref _ic1667[316]);
vs_1664 = (ToNum(GetC(st_845, "v", ref _ic1667[317])) * KV_40);
SetC(st_845, "vs", ((V)((vs_1664 * 0.45))), ref _ic1667[318]);
SetC(st_845, "vh", ((V)((360D + (0.35 * vs_1664)))), ref _ic1667[319]);
SetC(st_845, "h", Call(HS_64, V.Undef, LEN_57), ref _ic1667[320]);
InvokeC(SFX_21, "boing", ref _mc1668[122]);
InvokeC(SFX_21, "whoosh", ref _mc1668[123]);
p_1665 = CallT(scr_846, V.Undef, GetC(st_845, "s", ref _ic1667[321]), GetC(st_845, "l", ref _ic1667[322]), GetC(st_845, "h", ref _ic1667[323]));
Invoke(ctx_748, "burst", p_1665.Get(0), p_1665.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[47], _ln[47], ((V)(170D))));
tr_1666 = CallT(tierOf_66, V.Undef, GetC(st_845, "v", ref _ic1667[324]));
Invoke(ctx_748, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_845, "v", ref _ic1667[325])))).S(" km/h!").End())), ((V)((ToNum(W_751) / 2D))), ((V)(96D)), tr_1666.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_845, "v", ref _ic1667[326]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1667[329]), V.Undef, Fn((V _arrowThis1685, int _argc1679, V _a1681, V _a1682, V _a1683, V _a1684, V[] _rest1680) => {
MC[] _mc1687 = _mc;
IC[] _ic1686 = _ic;
return ((SEqS(GetC(st_845, "phase", ref _ic1686[328]), "fly") ? V.True : V.False) is var _t1688 && !Truthy(_t1688) ? _t1688 : InvokeC(ctx_748, "toast", ref _mc1687[125], ((V)("Wheee!")), ((V)((ToNum(W_751) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
Call(windSet_831, V.Undef, GetC(st_845, "v", ref _ic1667[330]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
unflash_858 = Fn((V _self1689, int _argc1690, V ms_1696, V _a1693, V _a1694, V _a1695, V[] _rest1691) => {
MC[] _mc1702 = _mc;
IC[] _ic1701 = _ic;
V t1_1697 = default;
double n_1698 = 0;
V t2_1699 = default;
V @out_1700 = default;
if (_self1689.IsNullish) _self1689 = GlobalV;
t1_1697 = InvokeC(GV("performance", ref _ic1701[331]), "now", ref _mc1702[126]);
n_1698 = 0D;
t2_1699 = ((V)(0D));
@out_1700 = Fn((V _arrowThis1709, int _argc1703, V _a1705, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
MC[] _mc1713 = _mc;
IC[] _ic1712 = _ic;
V now_1710 = default;
double v_1711 = 0;
now_1710 = InvokeC(GV("performance", ref _ic1712[332]), "now", ref _mc1713[127]);
if (!(Truthy(t2_1699))) {
if (Truthy((((!SEq(GetC(GV("window", ref _ic1712[333]), "__ygBusy", ref _ic1712[334]), V.Undef) && ((ToNum(now_1710) - ToNum(t1_1697)) < 700D)) ? V.True : V.False) is var _t1715 && !Truthy(_t1715) ? _t1715 : (((++n_1698 < 4D) ? V.True : V.False) is var _t1714 && Truthy(_t1714) ? _t1714 : GetC(GV("window", ref _ic1712[335]), "__ygBusy", ref _ic1712[336]))))) {
return Call(GV("requestAnimationFrame", ref _ic1712[337]), V.Undef, @out_1700);
}
t2_1699 = now_1710;
}
v_1711 = (1D - ((ToNum(now_1710) - ToNum(t2_1699)) / ToNum(ms_1696)));
InvokeC(flash_828, "setAttribute", ref _mc1713[128], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1711)))));
if ((v_1711 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1712[338]), V.Undef, @out_1700);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1701[339]), V.Undef, @out_1700);
return default;
}, 1, "unflash", false);
transition_859 = Fn((V _self1716, int _argc1717, V _a1719, V _a1720, V _a1721, V _a1722, V[] _rest1718) => {
MC[] _mc1726 = _mc;
IC[] _ic1725 = _ic;
V t0_1723 = default;
V fade_1724 = default;
if (_self1716.IsNullish) _self1716 = GlobalV;
SetC(st_845, "tr", ((V)(1D)), ref _ic1725[340]);
t0_1723 = InvokeC(GV("performance", ref _ic1725[341]), "now", ref _mc1726[129]);
InvokeC(SFX_21, "whoosh", ref _mc1726[130]);
fade_1724 = Fn((V _arrowThis1733, int _argc1727, V _a1729, V _a1730, V _a1731, V _a1732, V[] _rest1728) => {
MC[] _mc1736 = _mc;
IC[] _ic1735 = _ic;
double u_1734 = 0;
u_1734 = ((ToNum(InvokeC(GV("performance", ref _ic1735[342]), "now", ref _mc1736[131])) - ToNum(t0_1723)) / 160D);
InvokeC(flash_828, "setAttribute", ref _mc1736[132], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1734)))));
if ((u_1734 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1735[343]), V.Undef, fade_1724);
}
InvokeC(Arr(slideBg_754, wL_755, skyR_759, wB_760, wF_769, speedL_777, hud_778), "forEach", ref _mc1736[133], Fn((V _arrowThis1744, int _argc1737, V e_1743, V _a1740, V _a1741, V _a1742, V[] _rest1738) => {
IC[] _ic1745 = _ic;
return SetC(GetC(e_1743, "style", ref _ic1745[344]), "display", ((V)("none")), ref _ic1745[345]);
}, 1, "", true));
SetC(stands_780, "length", ((V)(0D)), ref _ic1735[346]);
SetC(GetC(scB_768, "style", ref _ic1735[347]), "display", ((V)("")), ref _ic1735[348]);
SetC(GetC(scF_776, "style", ref _ic1735[349]), "display", ((V)("")), ref _ic1735[350]);
Call(windOff_832, V.Undef);
if ((Round(ToNum(GetC(st_845, "lipV", ref _ic1735[351]))) >= 90D)) {
dive_842 = Call(diveScene_864, V.Undef);
SetC(st_845, "phase", ((V)("dive")), ref _ic1735[352]);
} else {
pool_841 = Call(poolScene_865, V.Undef);
SetC(st_845, "phase", ((V)("pool")), ref _ic1735[353]);
}
Call(unflash_858, V.Undef, ((V)(320D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1725[354]), V.Undef, fade_1724);
return default;
}, 0, "transition", false);
beep_863 = Fn((V _self1746, int _argc1747, V f0_1753, V f1_1754, V dur_1755, V vol_1756, V[] _rest1748) => {
MC[] _mc1767 = _mc;
IC[] _ic1765 = _ic;
V a_1760 = default;
V t_1761 = default;
V o_1762 = default;
V g_1763 = default;
V type_1757 = default;
V delay_1758 = default;
V nm_1759 = default;
if (_self1746.IsNullish) _self1746 = GlobalV;
type_1757 = (_argc1747 > 4 ? _rest1748[0] : V.Undef);
delay_1758 = (_argc1747 > 5 ? _rest1748[1] : V.Undef);
nm_1759 = (_argc1747 > 6 ? _rest1748[2] : V.Undef);
if (Truthy(NOAC_861)) {
if (Truthy((nm_1759 is var _t1764 && !Truthy(_t1764) ? _t1764 : GetK(SFX_21, nm_1759)))) {
InvokeK(SFX_21, nm_1759);
}
return default;
}
a_1760 = Call(snd_862, V.Undef);
if (!(Truthy(a_1760))) {
return default;
}
t_1761 = Add(GetC(a_1760, "currentTime", ref _ic1765[355]), (delay_1758 is var _t1766 && Truthy(_t1766) ? _t1766 : ((V)(0D))));
o_1762 = InvokeC(a_1760, "createOscillator", ref _mc1767[134]);
g_1763 = InvokeC(a_1760, "createGain", ref _mc1767[135]);
SetC(o_1762, "type", (type_1757 is var _t1768 && Truthy(_t1768) ? _t1768 : ((V)("sine"))), ref _ic1765[356]);
InvokeC(GetC(o_1762, "frequency", ref _ic1765[357]), "setValueAtTime", ref _mc1767[136], f0_1753, t_1761);
InvokeC(GetC(o_1762, "frequency", ref _ic1765[358]), "exponentialRampToValueAtTime", ref _mc1767[137], f1_1754, Add(t_1761, dur_1755));
InvokeC(GetC(g_1763, "gain", ref _ic1765[359]), "setValueAtTime", ref _mc1767[138], ((V)(0.0001)), t_1761);
InvokeC(GetC(g_1763, "gain", ref _ic1765[360]), "exponentialRampToValueAtTime", ref _mc1767[139], vol_1756, Add(t_1761, ((V)(Min(0.06, (ToNum(dur_1755) / 4D))))));
InvokeC(GetC(g_1763, "gain", ref _ic1765[361]), "setValueAtTime", ref _mc1767[140], vol_1756, Add(t_1761, ((V)((ToNum(dur_1755) * 0.8)))));
InvokeC(GetC(g_1763, "gain", ref _ic1765[362]), "exponentialRampToValueAtTime", ref _mc1767[141], ((V)(0.0001)), Add(t_1761, dur_1755));
InvokeC(o_1762, "connect", ref _mc1767[142], g_1763);
InvokeC(g_1763, "connect", ref _mc1767[143], GetC(a_1760, "destination", ref _ic1765[363]));
InvokeC(o_1762, "start", ref _mc1767[144], t_1761);
InvokeC(o_1762, "stop", ref _mc1767[145], Add(Add(t_1761, dur_1755), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_864 = Fn((V _self1769, int _argc1770, V _a1772, V _a1773, V _a1774, V _a1775, V[] _rest1771) => {
MC[] _mc1808 = _mc;
IC[] _ic1787 = _ic;
V T0_1776 = default;
double DUR_1777 = 0;
V R_1778 = default;
V gB_1779 = default;
V gF_1780 = default;
V done_1781 = default;
V cloud_1782 = default;
V layer_1783 = default;
V far_1784 = default;
V mid_1785 = default;
V near_1786 = default;
if (_self1769.IsNullish) _self1769 = GlobalV;
T0_1776 = tNow_839;
DUR_1777 = 1500D;
R_1778 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1779 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_768);
gF_1780 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
done_1781 = (false ? V.True : V.False);
SetC(GetC(scB_768, "style", ref _ic1787[364]), "display", ((V)("")), ref _ic1787[365]);
SetC(GetC(scF_776, "style", ref _ic1787[366]), "display", ((V)("")), ref _ic1787[367]);
SetC(gB_1779, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_751, ((V)(40D)))).S("\" height=\"").V(Add(H_752, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1787[368]);
cloud_1782 = ((V)("<g fill=\"#ffffff\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>"));
layer_1783 = Fn((V _arrowThis1800, int _argc1788, V n_1794, V par_1795, V s0_1796, V s1_1797, V[] _rest1789) => {
MC[] _mc1807 = _mc;
IC[] _ic1806 = _ic;
V L_1801 = default;
V o_1798 = default;
V spd_1799 = default;
o_1798 = (_argc1788 > 4 ? _rest1789[0] : V.Undef);
spd_1799 = (_argc1788 > 5 ? _rest1789[1] : V.Undef);
L_1801 = Arr();
{
double j_1802 = 0;
j_1802 = 0D;
while (true) {
if (!(Lt(((V)(j_1802)), n_1794))) break;
V e_1804 = default;
V s_1805 = default;
e_1804 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], o_1798), par_1795);
s_1805 = Call(r2_20, V.Undef, Add(s0_1796, ((V)((ToNum(Call(R_1778, V.Undef)) * (ToNum(s1_1797) - ToNum(s0_1796)))))));
SetC(e_1804, "innerHTML", cloud_1782, ref _ic1806[369]);
PushC(L_1801, ref _mc1807[146], Lit(ref _sh[49], _ln[49], e_1804, s_1805, ((V)(((ToNum(Add(((V)(j_1802)), Call(R_1778, V.Undef))) / ToNum(n_1794)) * ToNum(W_751)))), ((V)(((ToNum(Call(R_1778, V.Undef)) * ToNum(Add(H_752, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1799) * (0.8 + (ToNum(Call(R_1778, V.Undef)) * 0.4)))))));
j_1802++;
}
}
return L_1801;
return default;
}, 6, "", true);
far_1784 = Call(layer_1783, V.Undef, ((V)(9D)), gB_1779, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1785 = Call(layer_1783, V.Undef, ((V)(5D)), gB_1779, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1786 = Call(layer_1783, V.Undef, ((V)(3D)), gF_1780, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_833, "hide", ref _mc1808[147], (false ? V.True : V.False));
InvokeC(me_833, "yaw", ref _mc1808[148], ((V)(0D)));
InvokeC(me_833, "depth", ref _mc1808[149], ((V)(0D)));
InvokeC(me_833, "play", ref _mc1808[150], ((V)("idle")));
InvokeC(ctx_748, "timer", ref _mc1808[151], ((V)("")));
Call(beep_863, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1809, int _argc1810, V dt_1816, V t_1817, V _a1814, V _a1815, V[] _rest1811) => {
MC[] _mc1841 = _mc;
IC[] _ic1842 = _ic;
double u_1818 = 0;
double q_1819 = 0;
double acc_1820 = 0;
V y_1821 = default;
if (_self1809.IsNullish) _self1809 = GlobalV;
u_1818 = ((ToNum(t_1817) - ToNum(T0_1776)) / DUR_1777);
q_1819 = ((ToNum(t_1817) - ToNum(T0_1776)) / 1000D);
acc_1820 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1818 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1784, mid_1785, near_1786), "forEach", ref _mc1841[154], Fn((V _arrowThis1829, int _argc1822, V L_1828, V _a1825, V _a1826, V _a1827, V[] _rest1823) => {
MC[] _mc1840 = _mc;
return InvokeC(L_1828, "forEach", ref _mc1840[153], Fn((V _arrowThis1837, int _argc1830, V c_1836, V _a1833, V _a1834, V _a1835, V[] _rest1831) => {
MC[] _mc1839 = _mc;
IC[] _ic1838 = _ic;
OpSetC(c_1836, "y", 1, ((V)(((ToNum(GetC(c_1836, "spd", ref _ic1838[370])) * acc_1820) * ToNum(dt_1816)))), ref _ic1838[371]);
if (LtN(GetC(c_1836, "y", ref _ic1838[372]), (-220D))) {
SetC(c_1836, "y", Add(Add(H_752, ((V)(160D))), ((V)((ToNum(Call(R_1778, V.Undef)) * 120D)))), ref _ic1838[373]);
SetC(c_1836, "x", ((V)((ToNum(Call(R_1778, V.Undef)) * ToNum(W_751)))), ref _ic1838[374]);
}
InvokeC(GetC(c_1836, "e", ref _ic1838[378]), "setAttribute", ref _mc1839[152], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1836, "x", ref _ic1838[375]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1836, "y", ref _ic1838[376]))).S(") scale(").V(GetC(c_1836, "s", ref _ic1838[377])).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1821 = ((u_1818 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_752) * 0.56))), ((V)((1D - Pow((1D - (u_1818 / 0.18)), 2D))))) : ((V)(((u_1818 > 0.8) ? ((ToNum(H_752) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1818 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_752) * 0.6) + 170D))) : ((ToNum(H_752) * 0.56) + (6D * FdLibm.Sin((q_1819 * 9D))))))));
InvokeC(me_833, "set", ref _mc1841[157], ((V)((((ToNum(W_751) / 2D) + (10D * FdLibm.Sin((q_1819 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1842[379]), "random", ref _mc1841[155])) - 0.5) * 3D)))), Add(y_1821, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1842[380]), "random", ref _mc1841[156])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_833, "rot", ref _mc1841[158], ((V)((5D * FdLibm.Sin((q_1819 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_833, "pose", ref _mc1841[159], NewObj(9).Spread(Call(HUP_844, V.Undef, ((V)(q_1819)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1819 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1819 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1819 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1819 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1818 >= 1D) && !(Truthy(done_1781)))) {
V t0_1843 = default;
V fade_1844 = default;
done_1781 = (true ? V.True : V.False);
t0_1843 = InvokeC(GV("performance", ref _ic1842[381]), "now", ref _mc1841[160]);
fade_1844 = Fn((V _arrowThis1851, int _argc1845, V _a1847, V _a1848, V _a1849, V _a1850, V[] _rest1846) => {
MC[] _mc1854 = _mc;
IC[] _ic1853 = _ic;
double w_1852 = 0;
w_1852 = ((ToNum(InvokeC(GV("performance", ref _ic1853[382]), "now", ref _mc1854[161])) - ToNum(t0_1843)) / 110D);
InvokeC(flash_828, "setAttribute", ref _mc1854[162], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1852)))));
if ((w_1852 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1853[383]), V.Undef, fade_1844);
}
InvokeC(gB_1779, "remove", ref _mc1854[163]);
InvokeC(gF_1780, "remove", ref _mc1854[164]);
InvokeC(me_833, "rot", ref _mc1854[165], ((V)(0D)));
dive_842 = V.Null;
pool_841 = Call(poolScene_865, V.Undef);
SetC(st_845, "phase", ((V)("pool")), ref _ic1853[384]);
Call(unflash_858, V.Undef, ((V)(280D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1842[385]), V.Undef, fade_1844);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_865 = Fn((V _self1855, int _argc1856, V _a1858, V _a1859, V _a1860, V _a1861, V[] _rest1857) => {
MC[] _mc2860 = _mc;
IC[] _ic2833 = _ic;
V k_1862 = default;
V v_1863 = default;
Tup tr_1864 = default;
double pts_1865 = 0;
double PX_1866 = 0;
double PY_1867 = 0;
double RX_1868 = 0;
double RY_1869 = 0;
double TB_1870 = 0;
double IR_1871 = 0;
double WY_1872 = 0;
double LX_1873 = 0;
V ell_1874 = default;
JsStrBuf b_1875 = null;
V R_1876 = default;
V water_1877 = default;
V duck_1878 = default;
V ballS_1879 = default;
V duckG_1880 = default;
V ballG_1881 = default;
V waterW_1882 = default;
V flood_1883 = default;
double YW_1884 = 0;
V splG_1885 = default;
V wc_1886 = default;
V waterF_1887 = default;
V ringG_1888 = default;
V rings_1889 = default;
V front_1890 = default;
V spillG_1891 = default;
JsStrBuf f_1892 = null;
V spots_1893 = default;
double vr_1894 = 0;
double LV_1895 = 0;
V BIG_1896 = default;
double PLAY_1897 = 0;
V T0p_1898 = default;
V noticeAt_1899 = default;
V fallAt_1900 = default;
V hitAt_1901 = default;
double FX0_1902 = 0;
V meXA_1903 = default;
V UPL_1904 = default;
V fx_1905 = default;
V r4_1906 = default;
V at_1907 = default;
V pre_1908 = default;
V BIGs_1909 = default;
V hit_1910 = default;
V WO_1911 = default;
V WB_1912 = default;
V WL_1913 = default;
double km_1914 = 0;
double HSTOP_1915 = 0;
double H1_1916 = 0;
double R1_1917 = 0;
double H2_1918 = 0;
double WC_1919 = 0;
double CV_1920 = 0;
V LENS_1921 = default;
double T2_1922 = 0;
double HOLD_1923 = 0;
double T3_1924 = 0;
double POP_1925 = 0;
V Rq_1926 = default;
V ringL_1927 = default;
V jetG_1928 = default;
V dropG_1929 = default;
V foam_1930 = default;
V foamPatch_1931 = default;
V srings_1932 = default;
V minis_1933 = default;
V splats_1934 = default;
V drops_1935 = default;
V spawn_1936 = default;
V inPool_1937 = default;
V su_1938 = default;
V land_1939 = default;
V crowns_1940 = default;
V crownUpd_1941 = default;
V colE_1942 = default;
V colC_1943 = default;
V colH_1944 = default;
double headOut_1945 = 0;
V colD_1946 = default;
V colUpd_1947 = default;
V bow_1948 = default;
V splashUpd_1949 = default;
double U0_1950 = 0;
double F0_1951 = 0;
double F1_1952 = 0;
double CR0_1953 = 0;
double CR1_1954 = 0;
double CBR_1955 = 0;
double CH_1956 = 0;
double CD_1957 = 0;
double CTOP_1958 = 0;
V cvId_1959 = default;
V cvG_1960 = default;
V lensG_1961 = default;
V plG_1962 = default;
V cvBody_1963 = default;
V cvLight_1964 = default;
V cvFoam_1965 = default;
V cvEdge_1966 = default;
V SH_1967 = default;
V fallG_1968 = default;
V sheet_1969 = default;
V shB_1970 = default;
V shT_1971 = default;
V stB_1972 = default;
V stT_1973 = default;
V cvIn_1974 = default;
V caus_1975 = default;
V bubs_1976 = default;
V strk_1977 = default;
double nB_1978 = 0;
V blg_1979 = default;
V fng_1980 = default;
V hmp_1981 = default;
V fdr_1982 = default;
V cspr_1983 = default;
double nL_1984 = 0;
V eTop_1985 = default;
V lens_1986 = default;
double cvSfx_1987 = 0;
double cvHit_1988 = 0;
double cvFell_1989 = 0;
double cvIO_1990 = 0;
V cvB_1991 = default;
V cvUpd_1992 = default;
V plumeP_1993 = default;
V shakeOff_1994 = default;
V laugh_1995 = default;
V shakeG_1996 = default;
double DROP_1997 = 0;
V lvlY_1998 = default;
V preScene_1999 = default;
V bigScene_2000 = default;
V boom_2001 = default;
if (_self1855.IsNullish) _self1855 = GlobalV;
crownUpd_1941 = Fn((V _self2002, int _argc2003, V c_2009, V w_2010, V _a2007, V _a2008, V[] _rest2004) => {
MC[] _mc2021 = _mc;
IC[] _ic2020 = _ic;
double up_2011 = 0;
V fall_2012 = default;
double hk_2013 = 0;
double rr_2014 = 0;
double ry_2015 = 0;
double tr_2016 = 0;
V P_2017 = default;
V half_2018 = default;
Tup fr_2019 = default;
if (_self2002.IsNullish) _self2002 = GlobalV;
if ((!(Truthy(GetC(c_2009, "on", ref _ic2020[386]))) || LtN(w_2010, 0D))) {
InvokeC(GetC(c_2009, "b", ref _ic2020[387]), "setAttribute", ref _mc2021[166], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2009, "f", ref _ic2020[388]), "setAttribute", ref _mc2021[167], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2009, "hl", ref _ic2020[389]), "setAttribute", ref _mc2021[168], ((V)("d")), ((V)("")));
return default;
}
up_2011 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2010) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2012 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2010) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_2013 = (up_2011 * (1D - (ToNum(fall_2012) * ToNum(fall_2012))));
rr_2014 = (ToNum(GetC(c_2009, "R", ref _ic2020[390])) * ((0.45 + (0.55 * up_2011)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2010) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_2015 = (rr_2014 * 0.24);
tr_2016 = (2.5 + (3D * km_1914));
P_2017 = FnTup((V _arrowThis2030, int _argc2022, V a_2028, V h_2029, V _a2026, V _a2027, V[] _rest2023) => {
IC[] _ic2034 = _ic;
double x_2031 = 0;
double y_2032 = 0;
double f_2033 = 0;
x_2031 = (FdLibm.Cos(ToNum(a_2028)) * rr_2014);
y_2032 = (FdLibm.Sin(ToNum(a_2028)) * ry_2015);
f_2033 = (1D + ((0.2 * ToNum(h_2029)) / Max(1D, ToNum(GetC(c_2009, "H", ref _ic2034[391])))));
return new Tup(((V)((LX_1873 + (x_2031 * f_2033)))), ((V)(((WY_1872 + (y_2032 * f_2033)) - ToNum(h_2029)))));
return default;
}, 2, "", true);
if ((GeN(w_2010, 0.42) && !(Truthy(GetC(c_2009, "out", ref _ic2020[392]))))) {
SetC(c_2009, "out", ((V)(1D)), ref _ic2020[393]);
{
double i_2035 = 0;
i_2035 = 0D;
while (true) {
if (!((i_2035 < (2D * ToNum(GetC(c_2009, "n", ref _ic2020[394])))))) break;
double a_2037 = 0;
Tup p_2038 = default;
a_2037 = ((i_2035 / (2D * ToNum(GetC(c_2009, "n", ref _ic2020[395])))) * ToNum(TAU_22));
p_2038 = CallT(P_2017, V.Undef, ((V)(a_2037)), ((V)((ToNum(GetC(c_2009, "H", ref _ic2020[396])) * 0.9))));
Call(spawn_1936, V.Undef, p_2038.Get(0), p_2038.Get(1), ((V)(((FdLibm.Cos(a_2037) * (50D + (140D * km_1914))) * (0.6 + (ToNum(Call(Rq_1926, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1914))) * (0.5 + (ToNum(Call(Rq_1926, V.Undef)) * 0.6))))), ((V)((tr_2016 * 1.1))), ((V)(((WY_1872 + ((FdLibm.Sin(a_2037) * ry_2015) * 1.4)) + 6D))));
i_2035 = (i_2035 + 2D);
}
}
}
if ((hk_2013 < 0.02)) {
InvokeC(GetC(c_2009, "b", ref _ic2020[397]), "setAttribute", ref _mc2021[169], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2009, "f", ref _ic2020[398]), "setAttribute", ref _mc2021[170], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2009, "hl", ref _ic2020[399]), "setAttribute", ref _mc2021[171], ((V)("d")), ((V)("")));
return default;
}
half_2018 = FnTup((V _arrowThis2048, int _argc2039, V a0_2045, V a1_2046, V tips_2047, V _a2044, V[] _rest2040) => {
MC[] _mc2061 = _mc;
IC[] _ic2054 = _ic;
V N_2049 = default;
V @base_2050 = default;
V top_2051 = default;
JsStrBuf tipd_2052 = null;
JsStrBuf d_2053 = null;
N_2049 = GetC(c_2009, "n", ref _ic2054[400]);
@base_2050 = Arr();
top_2051 = Arr();
tipd_2052 = JsStrBuf.Local("");
{
double i_2055 = 0;
i_2055 = 0D;
while (true) {
if (!(Le(((V)(i_2055)), N_2049))) break;
V a_2057 = default;
V spike_2058 = default;
double h_2059 = 0;
V p_2060 = default;
a_2057 = Add(a0_2045, ((V)((((ToNum(a1_2046) - ToNum(a0_2045)) * i_2055) / ToNum(N_2049)))));
spike_2058 = (((i_2055 % 2D) == 0D) ? V.True : V.False);
h_2059 = ((ToNum(GetC(c_2009, "H", ref _ic2054[401])) * hk_2013) * (Truthy(spike_2058) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2055 * 2.7))), GetC(c_2009, "R", ref _ic2054[402]))))))) : 0.5));
PushC(@base_2050, ref _mc2061[172], Call(P_2017, V.Undef, a_2057, ((V)(0D))));
p_2060 = Call(P_2017, V.Undef, a_2057, ((V)(h_2059)));
PushC(top_2051, ref _mc2061[173], p_2060);
if (Truthy((spike_2058 is var _t2062 && !Truthy(_t2062) ? _t2062 : tips_2047))) {
tipd_2052.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2060, 0), ((V)(tr_2016))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2060, 1)) - (tr_2016 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_2016)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2016)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_2016))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_2016)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2016)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_2016))))).S(" 0");
}
i_2055++;
}
}
d_2053 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2050, "map", ref _mc2061[174], Fn((V _arrowThis2070, int _argc2063, V p_2069, V _a2066, V _a2067, V _a2068, V[] _rest2064) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2069, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2069, 1))).End()));
}, 1, "", true)), "join", ref _mc2061[175], ((V)("L")))).End());
{
V i_2071 = default;
i_2071 = N_2049;
while (true) {
if (!(GeN(i_2071, 0D))) break;
V p_2073 = default;
p_2073 = GetK(top_2051, i_2071);
if (SEq(i_2071, N_2049)) {
d_2053.S("L").V(Call(r2_20, V.Undef, GetI(p_2073, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2073, 1)));
} else {
V q_2074 = default;
q_2074 = GetK(top_2051, Add(i_2071, ((V)(1D))));
d_2053.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2073, 0), GetI(q_2074, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2073, 1)), ToNum(GetI(q_2074, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2073, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2073, 1)));
}
PostInc(ref i_2071, -1D);
}
}
return new Tup(((V)(string.Concat(d_2053.Str, "Z", tipd_2052.Str))), top_2051);
return default;
}, 3, "", true);
InvokeC(GetC(c_2009, "b", ref _ic2020[403]), "setAttribute", ref _mc2021[176], ((V)("d")), CallT(half_2018, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_2013 > 0.5) ? V.True : V.False)).Get(0));
fr_2019 = CallT(half_2018, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_2013 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_2009, "f", ref _ic2020[404]), "setAttribute", ref _mc2021[177], ((V)("d")), fr_2019.Get(0));
InvokeC(GetC(c_2009, "hl", ref _ic2020[406]), "setAttribute", ref _mc2021[181], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_2019.Get(1), "slice", ref _mc2021[178], ((V)(2D)), ((V)((-2D)))), "map", ref _mc2021[179], Fn((V _arrowThis2082, int _argc2075, V p_2081, V _a2078, V _a2079, V _a2080, V[] _rest2076) => {
IC[] _ic2083 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2081, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2081, 1), ((V)(((ToNum(GetC(c_2009, "H", ref _ic2083[405])) * hk_2013) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc2021[180], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1947 = Fn((V _self2084, int _argc2085, V w_2091, V _a2088, V _a2089, V _a2090, V[] _rest2086) => {
MC[] _mc2102 = _mc;
double up_2092 = 0;
V fall_2093 = default;
double wob_2094 = 0;
double h_2095 = 0;
double wb_2096 = 0;
double wn_2097 = 0;
double rh_2098 = 0;
if (_self2084.IsNullish) _self2084 = GlobalV;
if (((H2_1918 <= 0D) || LtN(w_2091, 0D))) {
return default;
}
up_2092 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2091) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2093 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2091) - HOLD_1923) + T2_1922) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2094 = ((GtN(w_2091, 0.42) && LtN(w_2091, (HOLD_1923 - T2_1922))) ? (FdLibm.Sin((ToNum(w_2091) * 34D)) * 3D) : 0D);
h_2095 = (((H2_1918 * up_2092) * (1D - (ToNum(fall_2093) * ToNum(fall_2093)))) + wob_2094);
if ((GeN(w_2091, (HOLD_1923 - T2_1922)) && !(NumTruthy(headOut_1945)))) {
double rh_2099 = 0;
headOut_1945 = 1D;
rh_2099 = (WC_1919 * 0.7);
Call(spawn_1936, V.Undef, ((V)(LX_1873)), ((V)(((WY_1872 - H2_1918) + rh_2099))), ((V)(((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1914)))), ((V)(rh_2099)), ((V)((WY_1872 + 4D))));
{
double i_2100 = 0;
i_2100 = 0D;
while (true) {
if (!((i_2100 < (6D + (8D * km_1914))))) break;
Call(spawn_1936, V.Undef, ((V)((LX_1873 + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * WC_1919)))), ((V)(((WY_1872 - H2_1918) + rh_2099))), ((V)(((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * (160D + (200D * km_1914))))), ((V)((-(60D + (ToNum(Call(Rq_1926, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1926, V.Undef)) * 3.5)))), ((V)(((WY_1872 - 10D) + (ToNum(Call(Rq_1926, V.Undef)) * 40D)))));
i_2100++;
}
}
}
if ((h_2095 < 4D)) {
InvokeC(colE_1942, "setAttribute", ref _mc2102[182], ((V)("d")), ((V)("")));
InvokeC(colC_1943, "setAttribute", ref _mc2102[183], ((V)("d")), ((V)("")));
InvokeC(colH_1944, "setAttribute", ref _mc2102[184], ((V)("d")), ((V)("")));
return default;
}
wb_2096 = (WC_1919 * (1.1 + (0.7 * ToNum(fall_2093))));
wn_2097 = ((WC_1919 * 0.56) * (1D - (0.25 * ToNum(fall_2093))));
rh_2098 = (NumTruthy(headOut_1945) ? (wn_2097 * 0.95) : (WC_1919 * 0.7));
InvokeC(colE_1942, "setAttribute", ref _mc2102[185], ((V)("d")), Call(colD_1946, V.Undef, ((V)(h_2095)), ((V)(wb_2096)), ((V)(wn_2097)), ((V)(rh_2098)), ((V)(0D))));
InvokeC(colC_1943, "setAttribute", ref _mc2102[186], ((V)("d")), Call(colD_1946, V.Undef, ((V)((h_2095 * 0.92))), ((V)((wb_2096 * 0.4))), ((V)((wn_2097 * 0.38))), ((V)((rh_2098 * 0.42))), ((V)(((-wn_2097) * 0.2)))));
InvokeC(colH_1944, "setAttribute", ref _mc2102[187], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1873 - (wn_2097 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1872 - (h_2095 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1873 - (wn_2097 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1872 - h_2095) + (rh_2098 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1949 = Fn((V _self2103, int _argc2104, V u_2110, V dt_2111, V _a2108, V _a2109, V[] _rest2105) => {
MC[] _mc2115 = _mc;
IC[] _ic2116 = _ic;
double w_2112 = 0;
V fo_2113 = default;
double fs_2114 = 0;
if (_self2103.IsNullish) _self2103 = GlobalV;
w_2112 = (ToNum(u_2110) - HSTOP_1915);
su_1938 = u_2110;
fo_2113 = (LtN(u_2110, HSTOP_1915) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2110) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2114 = (((0.35 + (0.65 * ToNum(fo_2113))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2112 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1914)));
InvokeC(foam_1930, "setAttribute", ref _mc2115[188], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1873).S(" ").N((WY_1872 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2114)))).S(")").End())));
InvokeC(foam_1930, "setAttribute", ref _mc2115[189], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2113) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2112 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
Call(at_1907, V.Undef, foamPatch_1931, ((V)(LX_1873)), ((V)((WY_1872 + 2D))), ((V)(((0.4 + (0.6 * km_1914)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2112 / 0.4))), ((V)(0.01)), ((V)(1D))))))), ((V)((((9D + (12D * km_1914)) / 21D) * ToNum(Call(cl_18, V.Undef, ((V)((w_2112 / 0.4))), ((V)(0.01)), ((V)(1D))))))));
InvokeC(foamPatch_1931, "setAttribute", ref _mc2115[190], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2112 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2112 > 0D) ? 1D : 0D))))));
if ((w_2112 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_845, "fan", ref _ic2116[407])))) {
double n_2117 = 0;
SetC(st_845, "fan", ((V)(1D)), ref _ic2116[408]);
n_2117 = Round((10D + (40D * km_1914)));
{
double i_2118 = 0;
i_2118 = 0D;
while (true) {
if (!((i_2118 < n_2117))) break;
double a_2120 = 0;
double sp_2121 = 0;
a_2120 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 2.3));
sp_2121 = ((150D + (380D * km_1914)) * (0.4 + (ToNum(Call(Rq_1926, V.Undef)) * 0.8)));
Call(spawn_1936, V.Undef, ((V)((LX_1873 + (FdLibm.Cos(a_2120) * 12D)))), ((V)((WY_1872 - 6D))), ((V)((FdLibm.Cos(a_2120) * sp_2121))), ((V)((FdLibm.Sin(a_2120) * sp_2121))), ((V)((2.5 + (ToNum(Call(Rq_1926, V.Undef)) * (3D + (4D * km_1914)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2120) * sp_2121)) > 220D) ? ((WY_1872 + 50D) + (ToNum(Call(Rq_1926, V.Undef)) * 90D)) : ((WY_1872 - 12D) + (ToNum(Call(Rq_1926, V.Undef)) * 36D))))));
i_2118++;
}
}
}
InvokeC(crowns_1940, "forEach", ref _mc2115[191], Fn((V _arrowThis2129, int _argc2122, V c_2128, V _a2125, V _a2126, V _a2127, V[] _rest2123) => {
IC[] _ic2130 = _ic;
return Call(crownUpd_1941, V.Undef, c_2128, ((V)(((w_2112 - ToNum(GetC(c_2128, "t0", ref _ic2130[409]))) * ToNum((GetC(c_2128, "sp", ref _ic2130[410]) is var _t2131 && Truthy(_t2131) ? _t2131 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1947, V.Undef, ((V)((w_2112 - T2_1922))));
InvokeC(srings_1932, "forEach", ref _mc2115[193], Fn((V _arrowThis2139, int _argc2132, V r_2138, V _a2135, V _a2136, V _a2137, V[] _rest2133) => {
MC[] _mc2143 = _mc;
IC[] _ic2142 = _ic;
double q_2140 = 0;
double rr_2141 = 0;
q_2140 = (w_2112 - ToNum(GetC(r_2138, "d0", ref _ic2142[411])));
if (((q_2140 < 0D) || (GtN(GetC(r_2138, "d0", ref _ic2142[412]), 0.5) && (H2_1918 <= 0D)))) {
return default;
}
rr_2141 = (14D + ((((RX_1868 - IR_1871) - 24D) * (1D - FdLibm.Exp(((-q_2140) * 2.2)))) * (GtN(GetC(r_2138, "d0", ref _ic2142[413]), 0.5) ? 0.7 : 1D)));
Call(at_1907, V.Undef, GetC(r_2138, "e", ref _ic2142[414]), ((V)(LX_1873)), ((V)((WY_1872 + 2D))), ((V)((rr_2141 / 140D))), ((V)((rr_2141 / 140D))));
InvokeC(GetC(r_2138, "e", ref _ic2142[415]), "setAttribute", ref _mc2143[192], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2140 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
{
foreach (V _k2144 in new JsIter(drops_1935)) {
V q_2145 = default;
q_2145 = _k2144;
double sp_2146 = 0;
double sx_2147 = 0;
if (!(Truthy(GetC(q_2145, "on", ref _ic2116[416])))) {
continue;
}
OpSetC(q_2145, "vy", 0, ((V)((900D * ToNum(dt_2111)))), ref _ic2116[417]);
OpSetC(q_2145, "x", 0, ((V)((ToNum(GetC(q_2145, "vx", ref _ic2116[418])) * ToNum(dt_2111)))), ref _ic2116[419]);
OpSetC(q_2145, "y", 0, ((V)((ToNum(GetC(q_2145, "vy", ref _ic2116[420])) * ToNum(dt_2111)))), ref _ic2116[421]);
if ((GtN(GetC(q_2145, "vy", ref _ic2116[422]), 0D) && Ge(GetC(q_2145, "y", ref _ic2116[423]), GetC(q_2145, "ly", ref _ic2116[424])))) {
SetC(q_2145, "on", ((V)(0D)), ref _ic2116[425]);
SetC(GetC(GetC(q_2145, "g", ref _ic2116[426]), "style", ref _ic2116[427]), "display", ((V)("none")), ref _ic2116[428]);
if (!(Truthy(GetC(q_2145, "ns", ref _ic2116[429])))) {
Call(land_1939, V.Undef, GetC(q_2145, "x", ref _ic2116[430]), GetC(q_2145, "ly", ref _ic2116[431]));
}
continue;
}
sp_2146 = Hypot(ToNum(GetC(q_2145, "vx", ref _ic2116[432])), ToNum(GetC(q_2145, "vy", ref _ic2116[433])));
sx_2147 = (1D + Min(0.7, (sp_2146 / 1000D)));
InvokeC(GetC(q_2145, "g", ref _ic2116[438]), "setAttribute", ref _mc2115[194], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2145, "x", ref _ic2116[434]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2145, "y", ref _ic2116[435]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2145, "vy", ref _ic2116[436])), ToNum(GetC(q_2145, "vx", ref _ic2116[437]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2147)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2147))))).S(")").End())));
}
}
InvokeC(minis_1933, "forEach", ref _mc2115[197], Fn((V _arrowThis2155, int _argc2148, V o_2154, V _a2151, V _a2152, V _a2153, V[] _rest2149) => {
MC[] _mc2158 = _mc;
IC[] _ic2157 = _ic;
double q_2156 = 0;
q_2156 = (ToNum(su_1938) - ToNum(GetC(o_2154, "t0", ref _ic2157[439])));
if ((q_2156 > 0.6)) {
if ((q_2156 < 0.7)) {
InvokeC(GetC(o_2154, "e", ref _ic2157[440]), "setAttribute", ref _mc2158[195], ((V)("opacity")), ((V)(0D)));
}
return default;
}
{
double z_2159 = 0;
z_2159 = ((3D + ((20D * Max(0D, q_2156)) / 0.6)) / 23D);
Call(at_1907, V.Undef, GetC(o_2154, "e", ref _ic2157[441]), GetC(o_2154, "x", ref _ic2157[442]), GetC(o_2154, "y", ref _ic2157[443]), ((V)(z_2159)), ((V)(z_2159)));
}
InvokeC(GetC(o_2154, "e", ref _ic2157[444]), "setAttribute", ref _mc2158[196], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2156 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1934, "forEach", ref _mc2115[200], Fn((V _arrowThis2167, int _argc2160, V o_2166, V _a2163, V _a2164, V _a2165, V[] _rest2161) => {
MC[] _mc2171 = _mc;
IC[] _ic2170 = _ic;
double q_2168 = 0;
V g_2169 = default;
q_2168 = (ToNum(su_1938) - ToNum(GetC(o_2166, "t0", ref _ic2170[445])));
if ((q_2168 > 1.2)) {
if ((q_2168 < 1.3)) {
InvokeC(GetC(o_2166, "e", ref _ic2170[446]), "setAttribute", ref _mc2171[198], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2169 = Call(cl_18, V.Undef, ((V)((q_2168 / 0.08))), ((V)(0.1)), ((V)(1D)));
Call(at_1907, V.Undef, GetC(o_2166, "e", ref _ic2170[447]), GetC(o_2166, "x", ref _ic2170[448]), GetC(o_2166, "y", ref _ic2170[449]), g_2169, g_2169);
InvokeC(GetC(o_2166, "e", ref _ic2170[450]), "setAttribute", ref _mc2171[199], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2168 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1992, V.Undef, ((V)(w_2112)), dt_2111);
if (Truthy(bow_1948)) {
InvokeC(bow_1948, "setAttribute", ref _mc2115[201], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2112 - ((CV_1920 >= 1D) ? CD_1957 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1992 = Fn((V _self2172, int _argc2173, V w_2179, V dt_2180, V _a2177, V _a2178, V[] _rest2174) => {
MC[] _mc2191 = _mc;
IC[] _ic2190 = _ic;
double tau_2181 = 0;
V put_2182 = default;
double inO_2183 = 0;
if (_self2172.IsNullish) _self2172 = GlobalV;
{
foreach (V _k2184 in new JsIter(lens_1986)) {
V q_2185 = default;
q_2185 = _k2184;
double tau_2186 = 0;
double s_2187 = 0;
double sc_2188 = 0;
V lo_2189 = default;
tau_2186 = (ToNum(w_2179) - ToNum(GetC(q_2185, "ta", ref _ic2190[451])));
if ((tau_2186 < 0D)) {
continue;
}
if (Gt(((V)(tau_2186)), GetC(q_2185, "life", ref _ic2190[452]))) {
if (!(Truthy(GetC(q_2185, "gone", ref _ic2190[453])))) {
SetC(q_2185, "gone", ((V)(1D)), ref _ic2190[454]);
InvokeC(GetC(q_2185, "g", ref _ic2190[455]), "setAttribute", ref _mc2191[202], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(q_2185, "tr", ref _ic2190[456]), "setAttribute", ref _mc2191[203], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2187 = ((ToNum(GetC(q_2185, "v0", ref _ic2190[457])) * tau_2186) + (((0.5 * ToNum(GetC(q_2185, "a", ref _ic2190[458]))) * tau_2186) * tau_2186));
sc_2188 = ((tau_2186 < 0.08) ? (1.25 - ((0.25 * tau_2186) / 0.08)) : 1D);
InvokeC(GetC(q_2185, "g", ref _ic2190[462]), "setAttribute", ref _mc2191[204], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2185, "x", ref _ic2190[459]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2186 * 5D))), GetC(q_2185, "ph", ref _ic2190[460])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2185, "y0", ref _ic2190[461]), ((V)(s_2187))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2188)))).S(")").End())));
lo_2189 = Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2185, "life", ref _ic2190[463])) - tau_2186) / 0.35))), ((V)(0D)), ((V)(1D))));
InvokeC(GetC(q_2185, "g", ref _ic2190[464]), "setAttribute", ref _mc2191[205], ((V)("opacity")), lo_2189);
Call(at_1907, V.Undef, GetC(q_2185, "tr", ref _ic2190[465]), Add(GetC(q_2185, "x", ref _ic2190[466]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2186 * 5D))), GetC(q_2185, "ph", ref _ic2190[467])))))))), Add(GetC(q_2185, "y0", ref _ic2190[468]), ((V)(s_2187))), ((V)(sc_2188)), ((V)((sc_2188 * Max(0.01, (Min(s_2187, 90D) / 90D))))));
InvokeC(GetC(q_2185, "tr", ref _ic2190[469]), "setAttribute", ref _mc2191[206], ((V)("opacity")), lo_2189);
}
}
if ((CV_1920 <= 0D)) {
return default;
}
if ((LtN(w_2179, CR0_1953) || GtN(w_2179, (CD_1957 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1960, "style", ref _ic2190[470]), "display", ref _ic2190[471]), "none")) {
SetC(GetC(cvG_1960, "style", ref _ic2190[472]), "display", ((V)("none")), ref _ic2190[473]);
}
return default;
}
SetC(GetC(cvG_1960, "style", ref _ic2190[474]), "display", ((V)("")), ref _ic2190[475]);
if (!(NumTruthy(cvSfx_1987))) {
cvSfx_1987 = 1D;
InvokeC(SFX_21, "splash", ref _mc2191[207]);
}
if (((!(NumTruthy(cvHit_1988)) && GeN(w_2179, CR1_1954)) && (CV_1920 > 0D))) {
cvHit_1988 = 1D;
InvokeC(SFX_21, "splash", ref _mc2191[208]);
}
tau_2181 = (ToNum(w_2179) - U0_1950);
put_2182 = Fn((V _arrowThis2201, int _argc2192, V e_2198, V y_2199, V on_2200, V _a2197, V[] _rest2193) => {
MC[] _mc2202 = _mc;
if (Truthy(on_2200)) {
Call(at_1907, V.Undef, e_2198, ((V)(0D)), y_2199, ((V)(1D)), ((V)(1D)));
}
InvokeC(e_2198, "setAttribute", ref _mc2202[209], ((V)("opacity")), ((V)((Truthy(on_2200) ? 1D : 0D))));
return default;
}, 3, "", true);
if (LtN(w_2179, F0_1951)) {
V xt_2203 = default;
V xb_2204 = default;
double yT_2205 = 0;
double yB_2206 = 0;
double wb0_2207 = 0;
double wb_2208 = 0;
double wt_2209 = 0;
V body_2210 = default;
V foam_2211 = default;
V light_2212 = default;
xt_2203 = Call(cl_18, V.Undef, ((V)((tau_2181 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2204 = Call(cl_18, V.Undef, ((V)(((tau_2181 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2205 = (WY_1872 - (((WY_1872 + (0.6 * ToNum(H_752))) * ToNum(xt_2203)) * (1.6 - (0.6 * ToNum(xt_2203)))));
yB_2206 = (WY_1872 - (((WY_1872 + (0.25 * ToNum(H_752))) * ToNum(xb_2204)) * (1.4 - (0.4 * ToNum(xb_2204)))));
wb0_2207 = (150D * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2181 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2208 = (wb0_2207 * (1D - (0.55 * ToNum(xb_2204))));
wt_2209 = (wb0_2207 * (1.15 + (1.9 * ToNum(xt_2203))));
body_2210 = ((V)(""));
foam_2211 = ((V)(""));
light_2212 = ((V)(""));
if ((((yB_2206 + 50D) > 0D) && ((yB_2206 - yT_2205) > 2D))) {
V P_2213 = default;
P_2213 = Call(plumeP_1993, V.Undef, ((V)(yT_2205)), ((V)(yB_2206)), ((V)(wb_2208)), ((V)(wt_2209)), w_2179, (LeN(xb_2204, 0D) ? V.True : V.False));
body_2210 = GetI(P_2213, 0);
foam_2211 = GetI(P_2213, 1);
light_2212 = GetI(Call(plumeP_1993, V.Undef, ((V)((yT_2205 + (0.14 * (yB_2206 - yT_2205))))), ((V)(yB_2206)), ((V)((wb_2208 * 0.5))), ((V)((wt_2209 * 0.58))), Add(w_2179, ((V)(1.7))), (LeN(xb_2204, 0D) ? V.True : V.False)), 0);
Object_assign(cvB_1991, Lit(ref _sh[50], _ln[50], ((V)(wt_2209)), ((V)(yT_2205))));
} else {
SetC(cvB_1991, "top", ((V)((-999D))), ref _ic2190[476]);
}
InvokeC(cvBody_1963, "setAttribute", ref _mc2191[210], ((V)("d")), body_2210);
InvokeC(cvEdge_1966, "setAttribute", ref _mc2191[211], ((V)("d")), body_2210);
InvokeC(cvFoam_1965, "setAttribute", ref _mc2191[212], ((V)("d")), foam_2211);
InvokeC(cvLight_1964, "setAttribute", ref _mc2191[213], ((V)("d")), light_2212);
} else {
V q_2214 = default;
V qd_2215 = default;
V yB_2216 = default;
V yT_2217 = default;
SetC(cvB_1991, "top", ((V)((-999D))), ref _ic2190[477]);
if (!(NumTruthy(cvFell_1989))) {
cvFell_1989 = 1D;
SetC(GetC(plG_1962, "style", ref _ic2190[478]), "display", ((V)("none")), ref _ic2190[479]);
}
q_2214 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2179) - F0_1951) / (F1_1952 - F0_1951)))), ((V)(0D)), ((V)(1D)));
qd_2215 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2179) - CH_1956) / (CD_1957 - CH_1956)))), ((V)(0D)), ((V)(1D)));
yB_2216 = (LtN(w_2179, F1_1952) ? ((V)(((-70D) + (ToNum(Add(H_752, ((V)(140D)))) * ((0.35 * ToNum(q_2214)) + ((0.65 * ToNum(q_2214)) * ToNum(q_2214))))))) : Add(Add(H_752, ((V)(70D))), ((V)((100D * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(w_2179) - F1_1952) / (CH_1956 - F1_1952)))), ((V)(0D)), ((V)(1D)))))))));
yT_2217 = Call(lerp_19, V.Undef, ((V)(CTOP_1958)), Add(H_752, ((V)(110D))), ((V)((ToNum(qd_2215) * ToNum(qd_2215)))));
Call(put_2182, V.Undef, shB_1970, yB_2216, (LtN(w_2179, CH_1956) ? V.True : V.False));
Call(put_2182, V.Undef, stB_1972, yB_2216, (LtN(w_2179, F1_1952) ? V.True : V.False));
Call(put_2182, V.Undef, shT_1971, yT_2217, (GeN(w_2179, CH_1956) ? V.True : V.False));
Call(put_2182, V.Undef, stT_1973, yT_2217, (GeN(w_2179, CH_1956) ? V.True : V.False));
}
inO_2183 = (ToNum(Call(cl_18, V.Undef, ((V)((((ToNum(w_2179) - F1_1952) + 0.05) / 0.06))), ((V)(0D)), ((V)(1D)))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (((ToNum(w_2179) - CH_1956) - 0.06) / 0.14)))), ((V)(0D)), ((V)(1D)))));
InvokeC(fdr_1982, "forEach", ref _mc2191[215], Fn((V _arrowThis2225, int _argc2218, V q_2224, V _a2221, V _a2222, V _a2223, V[] _rest2219) => {
MC[] _mc2229 = _mc;
IC[] _ic2228 = _ic;
double ta_2226 = 0;
double y_2227 = 0;
ta_2226 = (ToNum(w_2179) - ToNum(GetC(q_2224, "t0", ref _ic2228[480])));
if (((ta_2226 < 0D) || GtN(w_2179, (F1_1952 + 0.02)))) {
if (Truthy(GetC(q_2224, "on", ref _ic2228[481]))) {
SetC(q_2224, "on", ((V)(0D)), ref _ic2228[482]);
SetC(GetC(GetC(q_2224, "g", ref _ic2228[483]), "style", ref _ic2228[484]), "display", ((V)("none")), ref _ic2228[485]);
}
return default;
}
y_2227 = (((-20D) + (ToNum(GetC(q_2224, "v", ref _ic2228[486])) * ta_2226)) + ((700D * ta_2226) * ta_2226));
if (Gt(((V)(y_2227)), Add(H_752, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2224, "on", ref _ic2228[487])))) {
SetC(q_2224, "on", ((V)(1D)), ref _ic2228[488]);
SetC(GetC(GetC(q_2224, "g", ref _ic2228[489]), "style", ref _ic2228[490]), "display", ((V)("")), ref _ic2228[491]);
}
InvokeC(GetC(q_2224, "g", ref _ic2228[493]), "setAttribute", ref _mc2229[214], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2224, "x", ref _ic2228[492]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2227)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2226 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
if (((inO_2183 > 0D) || (cvIO_1990 > 0D))) {
cvIO_1990 = inO_2183;
InvokeC(caus_1975, "forEach", ref _mc2191[217], Fn((V _arrowThis2237, int _argc2230, V c_2236, V _a2233, V _a2234, V _a2235, V[] _rest2231) => {
MC[] _mc2239 = _mc;
IC[] _ic2238 = _ic;
OpSetC(c_2236, "x", 0, ((V)((ToNum(GetC(c_2236, "vx", ref _ic2238[494])) * ToNum(dt_2180)))), ref _ic2238[495]);
if (LtN(GetC(c_2236, "x", ref _ic2238[496]), (-120D))) {
OpSetC(c_2236, "x", 0, Add(W_751, ((V)(240D))), ref _ic2238[497]);
}
if (Gt(GetC(c_2236, "x", ref _ic2238[498]), Add(W_751, ((V)(120D))))) {
OpSetC(c_2236, "x", 1, Add(W_751, ((V)(240D))), ref _ic2238[499]);
}
Call(at_1907, V.Undef, GetC(c_2236, "e", ref _ic2238[500]), GetC(c_2236, "x", ref _ic2238[501]), Add(GetC(c_2236, "y", ref _ic2238[502]), ((V)((6D * FdLibm.Sin(((ToNum(w_2179) * 3D) + (ToNum(GetC(c_2236, "x", ref _ic2238[503])) * 0.01))))))), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(c_2236, "e", ref _ic2238[504]), "setAttribute", ref _mc2239[216], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.3 * inO_2183)))));
return default;
}, 1, "", true));
InvokeC(bubs_1976, "forEach", ref _mc2191[219], Fn((V _arrowThis2247, int _argc2240, V b_2246, V _a2243, V _a2244, V _a2245, V[] _rest2241) => {
MC[] _mc2249 = _mc;
IC[] _ic2248 = _ic;
OpSetC(b_2246, "y", 0, ((V)((ToNum(GetC(b_2246, "vy", ref _ic2248[505])) * ToNum(dt_2180)))), ref _ic2248[506]);
if (LtN(GetC(b_2246, "y", ref _ic2248[507]), (-20D))) {
OpSetC(b_2246, "y", 0, Add(H_752, ((V)(60D))), ref _ic2248[508]);
}
Call(at_1907, V.Undef, GetC(b_2246, "e", ref _ic2248[509]), Add(GetC(b_2246, "x", ref _ic2248[510]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2179) * 7D))), GetC(b_2246, "ph", ref _ic2248[511])))))))), GetC(b_2246, "y", ref _ic2248[512]), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(b_2246, "e", ref _ic2248[513]), "setAttribute", ref _mc2249[218], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(inO_2183))));
return default;
}, 1, "", true));
InvokeC(strk_1977, "forEach", ref _mc2191[221], Fn((V _arrowThis2257, int _argc2250, V s_2256, V _a2253, V _a2254, V _a2255, V[] _rest2251) => {
MC[] _mc2261 = _mc;
IC[] _ic2260 = _ic;
V fl_2258 = default;
V L_2259 = default;
fl_2258 = (LtN(w_2179, (F1_1952 + 0.08)) ? V.True : V.False);
L_2259 = (Truthy(fl_2258) ? ((V)((ToNum(GetC(s_2256, "l", ref _ic2260[514])) * 1.8))) : GetC(s_2256, "l", ref _ic2260[515]));
OpSetC(s_2256, "y", 0, ((V)(((Truthy(fl_2258) ? 1100D : (-90D)) * ToNum(dt_2180)))), ref _ic2260[516]);
if (LtN(GetC(s_2256, "y", ref _ic2260[517]), ((-ToNum(GetC(s_2256, "l", ref _ic2260[518]))) * 2D))) {
OpSetC(s_2256, "y", 0, Add(H_752, ((V)((ToNum(GetC(s_2256, "l", ref _ic2260[519])) * 4D)))), ref _ic2260[520]);
}
if (Gt(GetC(s_2256, "y", ref _ic2260[521]), Add(H_752, GetC(s_2256, "l", ref _ic2260[522])))) {
OpSetC(s_2256, "y", 1, Add(H_752, ((V)((ToNum(GetC(s_2256, "l", ref _ic2260[523])) * 4D)))), ref _ic2260[524]);
}
Call(at_1907, V.Undef, GetC(s_2256, "e", ref _ic2260[525]), GetC(s_2256, "x", ref _ic2260[526]), GetC(s_2256, "y", ref _ic2260[527]), ((V)(1D)), ((V)((ToNum(L_2259) / 100D))));
InvokeC(GetC(s_2256, "e", ref _ic2260[528]), "setAttribute", ref _mc2261[220], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.45 * inO_2183)))));
return default;
}, 1, "", true));
}
InvokeC(cspr_1983, "forEach", ref _mc2191[224], Fn((V _arrowThis2270, int _argc2262, V q_2268, V i_2269, V _a2266, V _a2267, V[] _rest2263) => {
MC[] _mc2275 = _mc;
IC[] _ic2272 = _ic;
double tl_2271 = 0;
tl_2271 = ((U0_1950 + 0.03) + ((0.2 * ToNum(i_2269)) / ToNum(GetLen(cspr_1983))));
if ((((!(Truthy(GetC(q_2268, "on", ref _ic2272[529]))) && LtN(w_2179, F0_1951)) && GtN(GetC(cvB_1991, "top", ref _ic2272[530]), (-10D))) && GeN(w_2179, tl_2271))) {
double x_2273 = 0;
x_2273 = (PX_1866 + ((((ToNum(Call(Rq_1926, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1991, "bw", ref _ic2272[531]))) * 0.9));
Object_assign(q_2268, Lit(ref _sh[51], _ln[51], ((V)(1D)), w_2179, ((V)(x_2273)), ((V)((ToNum(GetC(cvB_1991, "top", ref _ic2272[532])) - 6D))), ((V)((((x_2273 - PX_1866) * 1.4) + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1926, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2268, "on", ref _ic2272[533]), 1D)) {
double g_2274 = 0;
OpSetC(q_2268, "vy", 0, ((V)((900D * ToNum(dt_2180)))), ref _ic2272[534]);
OpSetC(q_2268, "x", 0, ((V)((ToNum(GetC(q_2268, "vx", ref _ic2272[535])) * ToNum(dt_2180)))), ref _ic2272[536]);
OpSetC(q_2268, "y", 0, ((V)((ToNum(GetC(q_2268, "vy", ref _ic2272[537])) * ToNum(dt_2180)))), ref _ic2272[538]);
g_2274 = (1D + ((ToNum(w_2179) - ToNum(GetC(q_2268, "t0", ref _ic2272[539]))) * 2D));
if ((((ToNum(w_2179) - ToNum(GetC(q_2268, "t0", ref _ic2272[540]))) > 0.7) || Gt(GetC(q_2268, "y", ref _ic2272[541]), Add(H_752, ((V)(30D)))))) {
SetC(q_2268, "on", ((V)(2D)), ref _ic2272[542]);
InvokeC(GetC(q_2268, "e", ref _ic2272[543]), "setAttribute", ref _mc2275[222], ((V)("opacity")), ((V)(0D)));
} else {
Call(at_1907, V.Undef, GetC(q_2268, "e", ref _ic2272[544]), GetC(q_2268, "x", ref _ic2272[545]), GetC(q_2268, "y", ref _ic2272[546]), ((V)(g_2274)), ((V)(g_2274)));
InvokeC(GetC(q_2268, "e", ref _ic2272[547]), "setAttribute", ref _mc2275[223], ((V)("opacity")), ((V)(1D)));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1993 = FnTup((V _self2276, int _argc2277, V yT_2283, V yB_2284, V wb_2285, V wt_2286, V[] _rest2278) => {
MC[] _mc2308 = _mc;
V P_2289 = default;
V C_2290 = default;
double hg_2291 = 0;
V hw_2292 = default;
V mid_2293 = default;
V N_2294 = default;
JsStrBuf d_2295 = null;
JsStrBuf f_2296 = null;
V w_2287 = default;
V att_2288 = default;
if (_self2276.IsNullish) _self2276 = GlobalV;
w_2287 = (_argc2277 > 4 ? _rest2278[0] : V.Undef);
att_2288 = (_argc2277 > 5 ? _rest2278[1] : V.Undef);
P_2289 = Arr();
C_2290 = Arr();
hg_2291 = Max(1D, (ToNum(yB_2284) - ToNum(yT_2283)));
hw_2292 = Fn((V _arrowThis2304, int _argc2297, V s_2303, V _a2300, V _a2301, V _a2302, V[] _rest2298) => {
return Add(Add(wb_2285, ((V)(((ToNum(wt_2286) - ToNum(wb_2285)) * Pow(ToNum(s_2303), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2303) * 8D) + (ToNum(w_2287) * 13D)))))));
}, 1, "", true);
{
double i_2305 = 0;
i_2305 = 0D;
while (true) {
if (!((i_2305 <= 12D))) break;
double a_2307 = 0;
a_2307 = ((i_2305 / 12D) * System.Math.PI);
PushC(P_2289, ref _mc2308[225], Arr(((V)((PX_1866 + (FdLibm.Cos(a_2307) * ToNum(wb_2285))))), Add(yB_2284, ((V)((FdLibm.Sin(a_2307) * (Truthy(att_2288) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2305 * 1.7) + (ToNum(w_2287) * 6D)))))))))))));
i_2305++;
}
}
{
double i_2309 = 0;
i_2309 = 1D;
while (true) {
if (!((i_2309 <= 8D))) break;
PushC(P_2289, ref _mc2308[226], Arr(((V)((PX_1866 - ToNum(Call(hw_2292, V.Undef, ((V)((i_2309 / 8D)))))))), ((V)((ToNum(yB_2284) - ((hg_2291 * i_2309) / 8D))))));
i_2309++;
}
}
{
double i_2311 = 0;
i_2311 = 0D;
while (true) {
if (!((i_2311 <= 30D))) break;
double u_2313 = 0;
double lump_2314 = 0;
double pt_2315 = 0;
V p_2316 = default;
u_2313 = (i_2311 / 30D);
lump_2314 = System.Math.Abs(FdLibm.Sin((((u_2313 * System.Math.PI) * 4.5) + (ToNum(w_2287) * 2.2))));
pt_2315 = Pow((1D - lump_2314), 10D);
p_2316 = Arr(((V)((PX_1866 + ((((u_2313 * 2D) - 1D) * ToNum(Call(hw_2292, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2283) - (12D * FdLibm.Sin((u_2313 * System.Math.PI)))) - (20D * lump_2314)) - (26D * pt_2315)))));
PushC(P_2289, ref _mc2308[227], p_2316);
PushC(C_2290, ref _mc2308[228], p_2316);
i_2311++;
}
}
{
double i_2317 = 0;
i_2317 = 8D;
while (true) {
if (!((i_2317 >= 1D))) break;
PushC(P_2289, ref _mc2308[229], Arr(Add(((V)(PX_1866)), Call(hw_2292, V.Undef, ((V)((i_2317 / 8D))))), ((V)((ToNum(yB_2284) - ((hg_2291 * i_2317) / 8D))))));
i_2317--;
}
}
mid_2293 = Fn((V _arrowThis2327, int _argc2319, V p_2325, V q_2326, V _a2323, V _a2324, V[] _rest2320) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2325, 0), GetI(q_2326, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2325, 1), GetI(q_2326, 1))) / 2D))))).End()));
}, 2, "", true);
N_2294 = GetLen(P_2289);
d_2295 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2293, V.Undef, GetI(P_2289, 0), GetI(P_2289, 1))).End());
{
double i_2328 = 0;
i_2328 = 1D;
while (true) {
if (!(Le(((V)(i_2328)), N_2294))) break;
V p_2330 = default;
p_2330 = GetIdx(P_2289, (i_2328 % ToNum(N_2294)));
d_2295.S("Q").V(Call(r2_20, V.Undef, GetI(p_2330, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2330, 1))).S(" ").V(Call(mid_2293, V.Undef, p_2330, GetIdx(P_2289, ((i_2328 + 1D) % ToNum(N_2294)))));
i_2328++;
}
}
f_2296 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2290, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2290, 0), 1))).End());
{
double i_2331 = 0;
i_2331 = 1D;
while (true) {
if (!((i_2331 < (ToNum(GetLen(C_2290)) - 1D)))) break;
f_2296.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2290, i_2331), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2290, i_2331), 1))).S(" ").V(Call(mid_2293, V.Undef, GetIdx(C_2290, i_2331), GetIdx(C_2290, (i_2331 + 1D))));
i_2331++;
}
}
return new Tup(((V)(string.Concat(d_2295.Str, "Z"))), ((V)(f_2296.Str)));
return default;
}, 6, "plumeP", false);
preScene_1999 = Fn((V _self2333, int _argc2334, V LV_2340, V _a2337, V _a2338, V _a2339, V[] _rest2335) => {
MC[] _mc2361 = _mc;
IC[] _ic2360 = _ic;
V G_2341 = default;
V BG_2342 = default;
V shad_2343 = default;
V fl_2344 = default;
V fr2_2345 = default;
V pins_2346 = default;
V bEl_2347 = default;
V bR_2348 = default;
V hand_2349 = default;
V ball_2350 = default;
double tossN_2351 = 0;
double s1_2352 = 0;
V committed_2353 = default;
V mk_2354 = default;
V notes_2355 = default;
double noteN_2356 = 0;
double noteT_2357 = 0;
double splT_2358 = 0;
V eo_2359 = default;
if (_self2333.IsNullish) _self2333 = GlobalV;
G_2341 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
BG_2342 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_776, "insertBefore", ref _mc2361[230], BG_2342, GetC(scF_776, "firstChild", ref _ic2360[548]));
shad_2343 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[52], _ln[52], ((V)(49D)), ((V)(10D)), ((V)("#0b3a78")), ((V)(0D))), scB_768);
fl_2344 = InvokeC(friends_840, "find", ref _mc2361[231], Fn((V _arrowThis2369, int _argc2362, V f_2368, V _a2365, V _a2366, V _a2367, V[] _rest2363) => {
IC[] _ic2370 = _ic;
return ((!(Truthy(GetC(f_2368, "in", ref _ic2370[549]))) && LtN(GetC(f_2368, "side", ref _ic2370[550]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2345 = InvokeC(friends_840, "find", ref _mc2361[232], Fn((V _arrowThis2378, int _argc2371, V f_2377, V _a2374, V _a2375, V _a2376, V[] _rest2372) => {
IC[] _ic2379 = _ic;
return ((!(Truthy(GetC(f_2377, "in", ref _ic2379[551]))) && GtN(GetC(f_2377, "side", ref _ic2379[552]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2346 = InvokeC(friends_840, "filter", ref _mc2361[233], Fn((V _arrowThis2387, int _argc2380, V f_2386, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
IC[] _ic2388 = _ic;
return GetC(f_2386, "in", ref _ic2388[553]);
}, 1, "", true));
bEl_2347 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2342);
SetC(bEl_2347, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2360[554]);
bR_2348 = InvokeC(bEl_2347, "querySelector", ref _mc2361[234], ((V)(".ygsBr")));
hand_2349 = FnTup((V _arrowThis2396, int _argc2389, V f_2395, V _a2392, V _a2393, V _a2394, V[] _rest2390) => {
IC[] _ic2397 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2395, "x", ref _ic2397[555]), (GetC(f_2395, "rdx", ref _ic2397[556]) is var _t2398 && Truthy(_t2398) ? _t2398 : ((V)(0D))))) - (4D * ToNum(GetC(f_2395, "side", ref _ic2397[557])))))), ((V)((ToNum(GetC(f_2395, "y", ref _ic2397[558])) - 116D))));
}, 1, "", true);
ball_2350 = Lit(ref _sh[53], _ln[53], ((V)("held")), fl_2344, ((V)(0D)), fl_2344, fr2_2345, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2351 = 0D;
s1_2352 = 0D;
committed_2353 = (false ? V.True : V.False);
mk_2354 = Fn((V _arrowThis2407, int _argc2399, V txt_2405, V col_2406, V _a2403, V _a2404, V[] _rest2400) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2406).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2405).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_840, "forEach", ref _mc2361[235], Fn((V _arrowThis2415, int _argc2408, V fr_2414, V _a2411, V _a2412, V _a2413, V[] _rest2409) => {
IC[] _ic2416 = _ic;
SetC(fr_2414, "rdx", ((V)(0D)), ref _ic2416[559]);
SetC(fr_2414, "yw", ((V)((Truthy(GetC(fr_2414, "in", ref _ic2416[561])) ? 0D : (LtN(GetC(fr_2414, "side", ref _ic2416[560]), 0D) ? 22D : (-22D))))), ref _ic2416[562]);
SetC(fr_2414, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)(0D))), G_2341), ref _ic2416[563]);
SetC(GetC(fr_2414, "mk", ref _ic2416[564]), "innerHTML", (SEqN(LV_2340, 2D) ? Call(mk_2354, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2340, 1D) ? Call(mk_2354, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2416[565]);
SetC(fr_2414, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[55], _ln[55], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2341), ref _ic2416[566]);
return default;
}, 1, "", true));
notes_2355 = Arr();
{
double j_2417 = 0;
j_2417 = 0D;
while (true) {
if (!((j_2417 < 4D))) break;
V e_2419 = default;
e_2419 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)(0D))), G_2341);
SetC(e_2419, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2360[567]);
PushC(notes_2355, ref _mc2361[236], Lit(ref _sh[57], _ln[57], e_2419, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2417++;
}
}
noteN_2356 = 0D;
noteT_2357 = 0D;
splT_2358 = 0D;
eo_2359 = Fn((V _arrowThis2427, int _argc2420, V x_2426, V _a2423, V _a2424, V _a2425, V[] _rest2421) => {
return ((V)((1D - ((1D - ToNum(x_2426)) * (1D - ToNum(x_2426))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2428, int _argc2429, V t_2435, V dt_2436, V hit_2437, V _a2434, V[] _rest2430) => {
MC[] _mc2443 = _mc;
IC[] _ic2441 = _ic;
double ts_2438 = 0;
double tn_2439 = 0;
double fs_2440 = 0;
if (_self2428.IsNullish) _self2428 = GlobalV;
ts_2438 = ((ToNum(t_2435) - ToNum(T0p_1898)) / 1000D);
tn_2439 = ((ToNum(t_2435) - ToNum(noticeAt_1899)) / 1000D);
if (SEqS(GetC(ball_2350, "st", ref _ic2441[568]), "held")) {
Tup h_2442 = default;
h_2442 = CallT(hand_2349, V.Undef, GetC(ball_2350, "by", ref _ic2441[569]));
SetC(ball_2350, "x", h_2442.Get(0), ref _ic2441[570]);
SetC(ball_2350, "y", Add(h_2442.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2438 * 8D)))))), ref _ic2441[571]);
if ((((ts_2438 >= (0.2 + (tossN_2351 * 0.95))) && Lt(t_2435, noticeAt_1899)) && !(Truthy(hit_2437)))) {
SetC(ball_2350, "st", ((V)("fly")), ref _ic2441[572]);
SetC(ball_2350, "t0", t_2435, ref _ic2441[573]);
SetC(ball_2350, "from", GetC(ball_2350, "by", ref _ic2441[574]), ref _ic2441[575]);
SetC(ball_2350, "to", (SEq(GetC(ball_2350, "by", ref _ic2441[576]), fl_2344) ? fr2_2345 : fl_2344), ref _ic2441[577]);
tossN_2351++;
InvokeC(SFX_21, "tap", ref _mc2443[237]);
}
if (Truthy((hit_2437 is var _t2444 && Truthy(_t2444) ? _t2444 : ((GtN(LV_2340, 0D) && (tn_2439 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2350, "st", ((V)("fall")), ref _ic2441[578]);
SetC(ball_2350, "vx", ((V)(((-ToNum(GetC(GetC(ball_2350, "by", ref _ic2441[579]), "side", ref _ic2441[580]))) * 70D))), ref _ic2441[581]);
SetC(ball_2350, "vy", ((V)((-120D))), ref _ic2441[582]);
SetC(ball_2350, "gy", Add(GetC(GetC(ball_2350, "by", ref _ic2441[583]), "y", ref _ic2441[584]), ((V)(6D))), ref _ic2441[585]);
}
} else {
if (SEqS(GetC(ball_2350, "st", ref _ic2441[586]), "fly")) {
double a_2445 = 0;
Tup A_2446 = default;
Tup B_2447 = default;
a_2445 = ((ToNum(t_2435) - ToNum(GetC(ball_2350, "t0", ref _ic2441[587]))) / 800D);
A_2446 = CallT(hand_2349, V.Undef, GetC(ball_2350, "from", ref _ic2441[588]));
B_2447 = CallT(hand_2349, V.Undef, GetC(ball_2350, "to", ref _ic2441[589]));
if ((a_2445 < 1D)) {
SetC(ball_2350, "x", Call(lerp_19, V.Undef, A_2446.Get(0), B_2447.Get(0), ((V)(a_2445))), ref _ic2441[590]);
SetC(ball_2350, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2446.Get(1), B_2447.Get(1), ((V)(a_2445)))) - ((500D * a_2445) * (1D - a_2445))))), ref _ic2441[591]);
} else {
if ((Lt(t_2435, Add(noticeAt_1899, ((V)(150D)))) || SEqN(LV_2340, 0D))) {
SetC(ball_2350, "st", ((V)("held")), ref _ic2441[592]);
SetC(ball_2350, "by", GetC(ball_2350, "to", ref _ic2441[593]), ref _ic2441[594]);
InvokeC(SFX_21, "tap", ref _mc2443[238]);
} else {
SetC(ball_2350, "st", ((V)("fall")), ref _ic2441[595]);
SetC(ball_2350, "x", B_2447.Get(0), ref _ic2441[596]);
SetC(ball_2350, "y", B_2447.Get(1), ref _ic2441[597]);
SetC(ball_2350, "vx", ((V)((((ToNum(B_2447.Get(0)) - ToNum(A_2446.Get(0))) / 0.8) * 0.45))), ref _ic2441[598]);
SetC(ball_2350, "vy", ((V)(620D)), ref _ic2441[599]);
SetC(ball_2350, "gy", Add(GetC(GetC(ball_2350, "to", ref _ic2441[600]), "y", ref _ic2441[601]), ((V)(6D))), ref _ic2441[602]);
}
}
} else {
if (SEqS(GetC(ball_2350, "st", ref _ic2441[603]), "fall")) {
OpSetC(ball_2350, "vy", 0, ((V)((900D * ToNum(dt_2436)))), ref _ic2441[604]);
OpSetC(ball_2350, "x", 0, ((V)((ToNum(GetC(ball_2350, "vx", ref _ic2441[605])) * ToNum(dt_2436)))), ref _ic2441[606]);
OpSetC(ball_2350, "y", 0, ((V)((ToNum(GetC(ball_2350, "vy", ref _ic2441[607])) * ToNum(dt_2436)))), ref _ic2441[608]);
if (Gt(GetC(ball_2350, "y", ref _ic2441[609]), GetC(ball_2350, "gy", ref _ic2441[610]))) {
SetC(ball_2350, "y", GetC(ball_2350, "gy", ref _ic2441[611]), ref _ic2441[612]);
if (GtN(GetC(ball_2350, "vy", ref _ic2441[613]), 140D)) {
OpSetC(ball_2350, "vy", 2, ((V)((-0.42))), ref _ic2441[614]);
OpSetC(ball_2350, "vx", 2, ((V)(0.7)), ref _ic2441[615]);
InvokeC(SFX_21, "tap", ref _mc2443[239]);
} else {
SetC(ball_2350, "vy", ((V)(0D)), ref _ic2441[616]);
OpSetC(ball_2350, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2436)) * 3D)))), ref _ic2441[617]);
}
}
}
}
}
InvokeC(bEl_2347, "setAttribute", ref _mc2443[240], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2350, "x", ref _ic2441[618]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2350, "y", ref _ic2441[619]))).S(")").End())));
InvokeC(bR_2348, "setAttribute", ref _mc2443[241], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2350, "st", ref _ic2441[621]), "held") ? 0D : ((ts_2438 * 400D) + (ToNum(GetC(ball_2350, "x", ref _ic2441[620])) * 0.8))))))).S(")").End())));
noteT_2357 = (noteT_2357 - ToNum(dt_2436));
if (((!(Truthy(hit_2437)) && ((tn_2439 < 0D) || SEqN(LV_2340, 0D))) && (noteT_2357 <= 0D))) {
V f_2448 = default;
V n_2449 = default;
noteT_2357 = 0.42;
f_2448 = GetIdx(friends_840, (noteN_2356 % ToNum(GetLen(friends_840))));
n_2449 = GetIdx(notes_2355, (noteN_2356 % 4D));
noteN_2356++;
Object_assign(n_2449, Lit(ref _sh[58], _ln[58], ((V)(ts_2438)), Add(Add(GetC(f_2448, "x", ref _ic2441[622]), (GetC(f_2448, "rdx", ref _ic2441[623]) is var _t2450 && Truthy(_t2450) ? _t2450 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2441[624]), "random", ref _mc2443[242])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2448, "y", ref _ic2441[625])) - (Truthy(GetC(f_2448, "in", ref _ic2441[626])) ? 100D : 140D))))));
}
InvokeC(notes_2355, "forEach", ref _mc2443[246], Fn((V _arrowThis2458, int _argc2451, V n_2457, V _a2454, V _a2455, V _a2456, V[] _rest2452) => {
MC[] _mc2462 = _mc;
IC[] _ic2460 = _ic;
double a_2459 = 0;
a_2459 = ((ts_2438 - ToNum(GetC(n_2457, "t0", ref _ic2460[627]))) / 1D);
if (Truthy(((((a_2459 < 0D) || (a_2459 > 1D)) ? V.True : V.False) is var _t2461 && Truthy(_t2461) ? _t2461 : hit_2437))) {
InvokeC(GetC(n_2457, "e", ref _ic2460[628]), "setAttribute", ref _mc2462[243], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2457, "e", ref _ic2460[629]), "setAttribute", ref _mc2462[244], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2459 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2457, "e", ref _ic2460[632]), "setAttribute", ref _mc2462[245], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2457, "x", ref _ic2460[630]), ((V)((8D * FdLibm.Sin((a_2459 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2457, "y", ref _ic2460[631])) - (40D * a_2459)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2358 = (splT_2358 - ToNum(dt_2436));
if ((!(Truthy(hit_2437)) && (splT_2358 <= 0D))) {
splT_2358 = (((tn_2439 > 0D) && SEqN(LV_2340, 2D)) ? 0.12 : 0.28);
Invoke(ctx_748, "burst", Add(GetC(GetIdx(pins_2346, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2441[633]), "random", ref _mc2443[247])) * ToNum(GetLen(pins_2346))))), "x", ref _ic2441[634]), ((V)((LtN(InvokeC(GV("Math", ref _ic2441[635]), "random", ref _mc2443[248]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1872 - 2D))), ((V)("drop")), ((V)((((tn_2439 > 0D) && SEqN(LV_2340, 2D)) ? 3D : 2D))), Lit(ref _sh[59], _ln[59], ((V)((((tn_2439 > 0D) && SEqN(LV_2340, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2352)) && Ge(t_2435, noticeAt_1899))) {
double d_2463 = 0;
s1_2352 = 1D;
d_2463 = ((ToNum(hitAt_1901) - ToNum(noticeAt_1899)) / 1000D);
if (SEqN(LV_2340, 0D)) {
Call(beep_863, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2463)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_863, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2340, 1D)) {
Call(beep_863, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2463)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_863, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_863, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_863, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2463)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2443[249], Fn((V _arrowThis2471, int _argc2464, V j_2470, V _a2467, V _a2468, V _a2469, V[] _rest2465) => {
Call(beep_863, V.Undef, ((V)((520D + (ToNum(j_2470) * 60D)))), ((V)((1150D + (ToNum(j_2470) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2470) * 0.11)))));
Call(beep_863, V.Undef, ((V)((560D + (ToNum(j_2470) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2470) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2440 = (Truthy(hit_2437) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2435) - ToNum(noticeAt_1899)) / (ToNum(hitAt_1901) - ToNum(noticeAt_1899))))), ((V)(0D)), ((V)(1D)))), 1.6));
Call(at_1907, V.Undef, shad_2343, ((V)(LX_1873)), ((V)((WY_1872 - 7D))), ((V)(((3D + (46D * fs_2440)) / 49D))), ((V)(((1D + (9D * fs_2440)) / 10D))));
InvokeC(shad_2343, "setAttribute", ref _mc2443[250], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2440)))));
InvokeC(friends_840, "forEach", ref _mc2443[257], Fn((V _arrowThis2480, int _argc2472, V fr_2478, V i_2479, V _a2476, V _a2477, V[] _rest2473) => {
MC[] _mc2495 = _mc;
IC[] _ic2484 = _ic;
V show_2481 = default;
V x_2482 = default;
double top_2483 = 0;
show_2481 = (((!(Truthy(hit_2437)) && (tn_2439 > 0.08)) && GtN(LV_2340, 0D)) ? V.True : V.False);
x_2482 = Add(Add(GetC(fr_2478, "x", ref _ic2484[636]), (GetC(fr_2478, "rdx", ref _ic2484[637]) is var _t2485 && Truthy(_t2485) ? _t2485 : ((V)(0D)))), (GetC(fr_2478, "rx", ref _ic2484[638]) is var _t2486 && Truthy(_t2486) ? _t2486 : ((V)(0D))));
top_2483 = (ToNum(GetC(fr_2478, "y", ref _ic2484[639])) - (Truthy(GetC(fr_2478, "in", ref _ic2484[640])) ? 112D : 150D));
if (Truthy(show_2481)) {
V a_2487 = default;
double sc_2488 = 0;
double jx_2489 = 0;
double P_2490 = 0;
double ph_2491 = 0;
double sx_2492 = 0;
double @out_2493 = 0;
a_2487 = Call(cl_18, V.Undef, ((V)(((tn_2439 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2488 = ((LtN(a_2487, 1D) ? (0.4 + (0.9 * H2494(ToNum(a_2487)))) : 1D) * (SEqN(LV_2340, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2438 * 30D))), i_2479))))) : 1D));
jx_2489 = (SEqN(LV_2340, 2D) ? (3D * FdLibm.Sin(((ts_2438 * 41D) + (ToNum(i_2479) * 2D)))) : 0D);
InvokeC(GetC(fr_2478, "mk", ref _ic2484[641]), "setAttribute", ref _mc2495[251], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2478, "mk", ref _ic2484[642]), "setAttribute", ref _mc2495[252], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2482, ((V)(jx_2489))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2483 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2438 * 6D))), i_2479)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2488)))).S(")").End())));
P_2490 = (SEqN(LV_2340, 2D) ? 0.42 : 0.9);
ph_2491 = (((ts_2438 + (ToNum(i_2479) * 0.31)) % P_2490) / P_2490);
sx_2492 = ((Truthy(GetC(fr_2478, "in", ref _ic2484[643])) ? 26D : 34D) * (NumTruthy((ToNum(i_2479) % 2D)) ? 1D : (-1D)));
@out_2493 = (SEqN(LV_2340, 2D) ? (26D * ph_2491) : (4D * ph_2491));
InvokeC(GetC(fr_2478, "sw", ref _ic2484[644]), "setAttribute", ref _mc2495[253], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2491 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2478, "sw", ref _ic2484[645]), "setAttribute", ref _mc2495[254], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2482, ((V)(sx_2492))), ((V)((Sign(sx_2492) * @out_2493)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2483 + 48D) + (SEqN(LV_2340, 2D) ? (((-10D) * FdLibm.Sin((ph_2491 * System.Math.PI))) + (18D * ph_2491)) : (16D * ph_2491))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2340, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2478, "mk", ref _ic2484[646]), "setAttribute", ref _mc2495[255], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2478, "sw", ref _ic2484[647]), "setAttribute", ref _mc2495[256], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2496, int _argc2497, V _a2499, V _a2500, V _a2501, V _a2502, V[] _rest2498) => {
MC[] _mc2514 = _mc;
if (_self2496.IsNullish) _self2496 = GlobalV;
committed_2353 = (true ? V.True : V.False);
InvokeC(friends_840, "forEach", ref _mc2514[259], Fn((V _arrowThis2510, int _argc2503, V fr_2509, V _a2506, V _a2507, V _a2508, V[] _rest2504) => {
MC[] _mc2513 = _mc;
IC[] _ic2511 = _ic;
if (!(Truthy(GetC(fr_2509, "in", ref _ic2511[648])))) {
OpSetC(fr_2509, "x", 0, (GetC(fr_2509, "rdx", ref _ic2511[649]) is var _t2512 && Truthy(_t2512) ? _t2512 : ((V)(0D))), ref _ic2511[650]);
}
SetC(fr_2509, "rdx", ((V)(0D)), ref _ic2511[651]);
InvokeC(GetC(fr_2509, "c", ref _ic2511[654]), "yaw", ref _mc2513[258], ((V)((Truthy(GetC(fr_2509, "in", ref _ic2511[653])) ? 0D : (LtN(GetC(fr_2509, "side", ref _ic2511[652]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2515, int _argc2516, V fr_2522, V i_2523, V t_2524, V dt_2525, V[] _rest2517) => {
MC[] _mc2556 = _mc;
IC[] _ic2546 = _ic;
V w_2526 = default;
double ts_2527 = 0;
double ph_2528 = 0;
V sd_2529 = default;
double tn_2530 = 0;
V nw_2531 = default;
V falling_2532 = default;
V meYn_2533 = default;
V lookX_2534 = default;
V lookY_2535 = default;
V up_2536 = default;
Tup bl_2537 = default;
V holds_2538 = default;
V catching_2539 = default;
V Ep_2540 = default;
V Er_2541 = default;
double dx_2542 = 0;
double dy_2543 = 0;
double rot_2544 = 0;
V E_2545 = default;
if (_self2515.IsNullish) _self2515 = GlobalV;
w_2526 = (LtN(k_1862, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2524) - (ToNum(hitAt_1901) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2524) - ToNum(hitAt_1901)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2526, 1D)) {
return V.Null;
}
ts_2527 = ((ToNum(t_2524) - ToNum(T0p_1898)) / 1000D);
ph_2528 = (ToNum(i_2523) * 1.7);
sd_2529 = GetC(fr_2522, "side", ref _ic2546[655]);
tn_2530 = ((ToNum(t_2524) - ToNum(noticeAt_1899)) / 1000D);
nw_2531 = Call(cl_18, V.Undef, ((V)((tn_2530 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2532 = (Ge(t_2524, fallAt_1900) ? V.True : V.False);
meYn_2533 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1872 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2524) - ToNum(fallAt_1900)) / (ToNum(hitAt_1901) - ToNum(fallAt_1900))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2534 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1903, V.Undef, t_2524)) - ToNum(GetC(fr_2522, "x", ref _ic2546[656]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1896 is var _t2547 && !Truthy(_t2547) ? _t2547 : (!(Truthy(falling_2532)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2535 = (Truthy(falling_2532) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2533) - (ToNum(GetC(fr_2522, "y", ref _ic2546[657])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2536 = (Truthy(BIG_1896) ? Call(UPL_1904, V.Undef, lookX_2534, lookY_2535) : V.Null);
bl_2537 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2350, "x", ref _ic2546[658])) - ToNum(GetC(fr_2522, "x", ref _ic2546[659]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2350, "y", ref _ic2546[660])) - (ToNum(GetC(fr_2522, "y", ref _ic2546[661])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2538 = ((SEqS(GetC(ball_2350, "st", ref _ic2546[662]), "held") && SEq(GetC(ball_2350, "by", ref _ic2546[663]), fr_2522)) ? V.True : V.False);
catching_2539 = (((SEqS(GetC(ball_2350, "st", ref _ic2546[664]), "fly") && SEq(GetC(ball_2350, "to", ref _ic2546[665]), fr_2522)) && ((ToNum(t_2524) - ToNum(GetC(ball_2350, "t0", ref _ic2546[666]))) > 480D)) ? V.True : V.False);
Ep_2540 = V.Undef;
Er_2541 = V.Undef;
dx_2542 = 0D;
dy_2543 = 0D;
rot_2544 = 0D;
if (Truthy(GetC(fr_2522, "in", ref _ic2546[667]))) {
Ep_2540 = Lit(ref _sh[60], _ln[60], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2527 * 9D) + ph_2528)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2527 * 9D) + ph_2528)))))), ((V)((5D * FdLibm.Sin(((ts_2527 * 5D) + ph_2528))))), ((V)((0.05 * FdLibm.Sin((ts_2527 * 9D))))), bl_2537.Get(0), bl_2537.Get(1));
} else {
V up_2548 = default;
double hp_2549 = 0;
up_2548 = (holds_2538 is var _t2550 && Truthy(_t2550) ? _t2550 : catching_2539);
hp_2549 = System.Math.Abs(FdLibm.Sin(((ts_2527 * 6D) + ph_2528)));
Ep_2540 = Lit(ref _sh[61], _ln[61], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2549))), ((V)(((-0.04) * hp_2549))), ((V)((Truthy(up_2548) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2527 * 5D) + ph_2528))))))), ((V)((Truthy(up_2548) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2527 * 5D) + ph_2528))))))), bl_2537.Get(0), bl_2537.Get(1));
}
if (SEqN(LV_2340, 0D)) {
Er_2541 = Lit(ref _sh[62], _ln[62], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2534, lookY_2535, ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[668])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[669])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2527 * 7D) + ph_2528))))))), ((V)((Truthy(holds_2538) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2527 * 13D) + ph_2528))))))), ((V)((Truthy(holds_2538) ? 172D : (Truthy(GetC(fr_2522, "in", ref _ic2546[670])) ? (165D - (22D * FdLibm.Sin(((ts_2527 * 13D) + ph_2528)))) : 118D)))));
} else {
if (SEqN(LV_2340, 1D)) {
double tr_2551 = 0;
tr_2551 = FdLibm.Sin(((ts_2527 * 46D) + ph_2528));
Er_2541 = Lit(ref _sh[63], _ln[63], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2534, lookY_2535, ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[671])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2551))), ((V)(((Truthy(GetC(fr_2522, "in", ref _ic2546[672])) ? 0D : (7D * ToNum(sd_2529))) + (1.5 * tr_2551)))));
if (Truthy(up_2536)) {
Object_assign(Er_2541, up_2536);
OpSetC(Er_2541, "htilt", 0, ((V)((3.5 * tr_2551))), ref _ic2546[673]);
}
if (!(Truthy(GetC(fr_2522, "in", ref _ic2546[674])))) {
dx_2542 = ((ToNum(sd_2529) * 20D) * H2494(ToNum(Call(cl_18, V.Undef, ((V)((tn_2530 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2543 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2530 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2552 = 0;
double jp_2553 = 0;
V go_2554 = default;
fa_2552 = FdLibm.Sin(((ts_2527 * 24D) + ph_2528));
jp_2553 = System.Math.Abs(FdLibm.Sin(((ts_2527 * 10.5) + ph_2528)));
go_2554 = Call(cl_18, V.Undef, ((V)((tn_2530 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2541 = Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2534, ((V)((0.3 * FdLibm.Sin(((ts_2527 * 7D) + ph_2528)))))), lookY_2535, ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[675])) ? 1D : 0D))), ((V)((165D + (50D * fa_2552)))), ((V)((165D - (50D * fa_2552)))), ((V)(((Truthy(GetC(fr_2522, "in", ref _ic2546[676])) ? 14D : 24D) * jp_2553))), ((V)(((jp_2553 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2553))))), ((V)((9D * FdLibm.Sin(((ts_2527 * 17D) + ph_2528))))), ((V)((16D * fa_2552))), ((V)(((-16D) * fa_2552))));
if (Truthy(up_2536)) {
Object_assign(Er_2541, up_2536, Lit(ref _sh[65], _ln[65], Add(lookX_2534, ((V)((0.12 * FdLibm.Sin(((ts_2527 * 7D) + ph_2528)))))), Add(GetC(up_2536, "htilt", ref _ic2546[677]), ((V)((4D * FdLibm.Sin(((ts_2527 * 17D) + ph_2528))))))));
}
rot_2544 = ((6D * FdLibm.Sin(((ts_2527 * 12D) + ph_2528))) * ToNum(go_2554));
if (!(Truthy(GetC(fr_2522, "in", ref _ic2546[678])))) {
double yt_2555 = 0;
dx_2542 = (ToNum(sd_2529) * ((26D * H2494(ToNum(go_2554))) + ((22D * FdLibm.Sin(((ts_2527 * 6.5) + ph_2528))) * ToNum(go_2554))));
yt_2555 = (((tn_2530 > 0.1) && !(Truthy(committed_2353))) ? (((FdLibm.Cos(((ts_2527 * 6.5) + ph_2528)) * ToNum(sd_2529)) > 0D) ? 55D : (-55D)) : (LtN(sd_2529, 0D) ? 22D : (-22D)));
OpSetC(fr_2522, "yw", 0, ((V)(((yt_2555 - ToNum(GetC(fr_2522, "yw", ref _ic2546[679]))) * (1D - FdLibm.Exp(((-ToNum(dt_2525)) * 10D)))))), ref _ic2546[680]);
InvokeC(GetC(fr_2522, "c", ref _ic2546[682]), "yaw", ref _mc2556[260], GetC(fr_2522, "yw", ref _ic2546[681]));
}
}
}
E_2545 = ((tn_2530 < 0D) ? Ep_2540 : Call(Fn((V _arrowThis2563, int _argc2557, V _a2559, V _a2560, V _a2561, V _a2562, V[] _rest2558) => {
V M_2564 = default;
M_2564 = NewObj(0).V;
{
foreach (V _k2565 in ForInKeys(Ep_2540)) {
V kk_2566 = default;
kk_2566 = _k2565;
SetK(M_2564, kk_2566, ((V)((ToNum(GetK(Ep_2540, kk_2566)) * (1D - ToNum(nw_2531))))));
}
}
{
foreach (V _k2567 in ForInKeys(Er_2541)) {
V kk_2568 = default;
kk_2568 = _k2567;
SetK(M_2564, kk_2568, Add((GetK(M_2564, kk_2568) is var _t2569 && Truthy(_t2569) ? _t2569 : ((V)(0D))), ((V)((ToNum(GetK(Er_2541, kk_2568)) * ToNum(nw_2531))))));
}
}
return M_2564;
return default;
}, 0, "", true), V.Undef));
dx_2542 = (dx_2542 * ToNum(nw_2531));
dy_2543 = (dy_2543 * ToNum(nw_2531));
rot_2544 = (rot_2544 * ToNum(nw_2531));
if (!(Truthy(committed_2353))) {
SetC(fr_2522, "rdx", ((V)(dx_2542)), ref _ic2546[683]);
} else {
dx_2542 = 0D;
}
return Lit(ref _sh[66], _ln[66], E_2545, ((V)(dx_2542)), ((V)(dy_2543)), ((V)(rot_2544)), w_2526);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_2000 = Fn((V _self2570, int _argc2571, V _a2573, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
MC[] _mc2685 = _mc;
IC[] _ic2684 = _ic;
V stg_2577 = default;
V hudEl_2578 = default;
V LS_2579 = default;
V FL_2580 = default;
V FS_2581 = default;
V LAUNCH_2582 = default;
V pinL_2583 = default;
V pinR_2584 = default;
Tup A_2585 = default;
V bubbles_2586 = default;
V bubble_2587 = default;
V fly_2588 = default;
V run_2589 = default;
if (_self2570.IsNullish) _self2570 = GlobalV;
bubble_2587 = Fn((V _self2590, int _argc2591, V x_2597, V y_2598, V txt_2599, V _a2596, V[] _rest2592) => {
MC[] _mc2604 = _mc;
IC[] _ic2603 = _ic;
V g_2600 = default;
double w_2601 = 0;
V b_2602 = default;
if (_self2590.IsNullish) _self2590 = GlobalV;
g_2600 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[67], _ln[67], ((V)(0D))), FS_2581);
w_2601 = (26D + (14D * ToNum(GetLen(txt_2599))));
SetC(g_2600, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2601) / 2D)).S("\" y=\"-46\" width=\"").N(w_2601).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2599).S("</text>").End())), ref _ic2603[684]);
b_2602 = Lit(ref _sh[68], _ln[68], g_2600, x_2597, y_2598, tNow_839);
PushC(bubbles_2586, ref _mc2604[261], b_2602);
Call(beep_863, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2586)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2586)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2602;
return default;
}, 3, "bubble", false);
fly_2588 = Fn((V _self2605, int _argc2606, V a_2612, V t_2613, V _a2610, V _a2611, V[] _rest2607) => {
MC[] _mc2624 = _mc;
IC[] _ic2623 = _ic;
double w_2614 = 0;
V c_2615 = default;
double EN_2616 = 0;
V kick_2617 = default;
V x_2618 = default;
V y_2619 = default;
V s_2620 = default;
double r_2621 = 0;
V E_2622 = default;
if (_self2605.IsNullish) _self2605 = GlobalV;
w_2614 = (((ToNum(t_2613) - ToNum(hitAt_1901)) / 1000D) - HSTOP_1915);
c_2615 = GetC(a_2612, "c", ref _ic2623[685]);
if ((w_2614 < U0_1950)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2612, "on", ref _ic2623[686])))) {
SetC(a_2612, "on", ((V)(1D)), ref _ic2623[687]);
InvokeC(FL_2580, "appendChild", ref _mc2624[262], GetC(c_2615, "host", ref _ic2623[688]));
InvokeC(c_2615, "hide", ref _mc2624[263], (false ? V.True : V.False));
InvokeC(c_2615, "yaw", ref _mc2624[264], ((V)(0D)));
InvokeC(c_2615, "depth", ref _mc2624[265], ((V)((LtN(GetC(a_2612, "sd", ref _ic2623[689]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1889, GetC(GetC(a_2612, "fr", ref _ic2623[690]), "ri", ref _ic2623[691])), "setAttribute", ref _mc2624[266], ((V)("opacity")), ((V)(0D)));
}
EN_2616 = (CD_1957 + 0.3);
kick_2617 = Lit(ref _sh[69], _ln[69], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2614 * 19D))), GetC(a_2612, "sd", ref _ic2623[692])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2614 * 19D))), GetC(a_2612, "sd", ref _ic2623[693])))))))));
x_2618 = V.Undef;
y_2619 = V.Undef;
s_2620 = V.Undef;
r_2621 = 0D;
E_2622 = V.Undef;
if ((w_2614 < F0_1951)) {
double p_2625 = 0;
double e_2626 = 0;
p_2625 = ((w_2614 - U0_1950) / (F0_1951 - U0_1950));
e_2626 = (1D - Pow((1D - p_2625), 1.6));
x_2618 = Add(GetC(a_2612, "x0", ref _ic2623[694]), ((V)(((ToNum(GetC(a_2612, "sd", ref _ic2623[695])) * 50D) * p_2625))));
y_2619 = Call(lerp_19, V.Undef, GetC(a_2612, "y0", ref _ic2623[696]), ((V)((-300D))), ((V)(e_2626)));
s_2620 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2625)));
r_2621 = ((ToNum(GetC(a_2612, "sd", ref _ic2623[697])) * 10D) * FdLibm.Sin((p_2625 * System.Math.PI)));
E_2622 = Object_assign(Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2614 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2614 * 16D))))))), kick_2617);
} else {
if ((w_2614 < F1_1952)) {
double p_2627 = 0;
p_2627 = ((w_2614 - F0_1951) / (F1_1952 - F0_1951));
x_2618 = Call(lerp_19, V.Undef, Add(GetC(a_2612, "x0", ref _ic2623[698]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[699])) * 50D)))), Add(GetC(a_2612, "xE", ref _ic2623[700]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[701])) * 10D)))), ((V)(p_2627)));
y_2619 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_752, ((V)(20D))), ((V)(Pow(p_2627, 1.25))));
s_2620 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2627, 1.4))));
r_2621 = (((-ToNum(GetC(a_2612, "sd", ref _ic2623[702]))) * 6D) * p_2627);
E_2622 = Object_assign(Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2617);
} else {
if ((w_2614 < CH_1956)) {
double d_2628 = 0;
double im_2629 = 0;
d_2628 = (w_2614 - F1_1952);
im_2629 = (FdLibm.Exp(((-d_2628) * 12D)) * FdLibm.Cos((d_2628 * 38D)));
x_2618 = Add(GetC(a_2612, "xE", ref _ic2623[703]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[704])) * 10D))));
y_2619 = Add(Add(H_752, ((V)(20D))), ((V)((10D * d_2628))));
s_2620 = ((V)((430D + (14D * im_2629))));
r_2621 = ((-ToNum(GetC(a_2612, "sd", ref _ic2623[705]))) * 6D);
E_2622 = Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)((0.26 + (0.12 * im_2629)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2614 < (CD_1957 + 0.1))) {
double p_2630 = 0;
p_2630 = ((w_2614 - CH_1956) / (CD_1957 - CH_1956));
x_2618 = Add(GetC(a_2612, "xE", ref _ic2623[706]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[707])) * 10D))));
y_2619 = Add(Add(H_752, ((V)(24D))), ((V)((ToNum(Add(H_752, ((V)(480D)))) * Pow(p_2630, 1.8)))));
s_2620 = ((V)(430D));
r_2621 = (ToNum(GetC(a_2612, "sd", ref _ic2623[708])) * ((-6D) + (14D * p_2630)));
E_2622 = Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)((0.24 - (0.1 * p_2630)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2630)))), ((V)((100D + (40D * p_2630)))));
} else {
if ((w_2614 < EN_2616)) {
InvokeC(c_2615, "hide", ref _mc2624[267], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2631 = 0;
V b_2632 = default;
V yE_2633 = default;
e_2631 = (w_2614 - EN_2616);
b_2632 = Call(cl_18, V.Undef, ((V)((e_2631 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2633 = Add(H_752, ((V)(46D)));
InvokeC(c_2615, "hide", ref _mc2624[268], (false ? V.True : V.False));
x_2618 = GetC(a_2612, "xE", ref _ic2623[709]);
s_2620 = ((V)(236D));
if (LtN(b_2632, 1D)) {
y_2619 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_752, ((V)(300D))), yE_2633, ((V)((1D - Pow((1D - ToNum(b_2632)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2632) * System.Math.PI))))));
E_2622 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2632))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2634 = 0;
double hp_2635 = 0;
h_2634 = (e_2631 - 0.42);
hp_2635 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2634 * 7D))), GetC(a_2612, "sd", ref _ic2623[710])))));
y_2619 = ((V)((ToNum(yE_2633) - (16D * hp_2635))));
E_2622 = Lit(ref _sh[75], _ln[75], ((V)(Max(0D, (1D - (h_2634 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2635 < 0.2) ? 0.1 : ((-0.06) * hp_2635)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2634 * 12D))), GetC(a_2612, "sd", ref _ic2623[711])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2634 * 12D))), GetC(a_2612, "sd", ref _ic2623[712])))))))));
}
if ((!(Truthy(GetC(a_2612, "b", ref _ic2623[713]))) && Ge(((V)(e_2631)), GetC(a_2612, "sayAt", ref _ic2623[714])))) {
SetC(a_2612, "b", Call(bubble_2587, V.Undef, x_2618, ((V)(((ToNum(yE_2633) - (236D * 0.93)) - 8D))), GetC(a_2612, "say", ref _ic2623[715])), ref _ic2623[716]);
}
}
}
}
}
}
InvokeC(c_2615, "pose", ref _mc2624[269], E_2622);
InvokeC(c_2615, "rot", ref _mc2624[270], ((V)(r_2621)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2615, "set", ref _mc2624[271], x_2618, y_2619, s_2620);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2589 = Fn((V _self2636, int _argc2637, V fr_2643, V t_2644, V _a2641, V _a2642, V[] _rest2638) => {
MC[] _mc2663 = _mc;
IC[] _ic2662 = _ic;
double n_2645 = 0;
double w_2646 = 0;
V c_2647 = default;
V sd_2648 = default;
V i_2649 = default;
V X0_2650 = default;
V OUT_2651 = default;
double R1_2652 = 0;
double R2_2653 = 0;
double B0_2654 = 0;
double B1_2655 = 0;
double Y0_2656 = 0;
V legs_2657 = default;
V x_2658 = default;
V y_2659 = default;
V E_2660 = default;
V yaw_2661 = default;
if (_self2636.IsNullish) _self2636 = GlobalV;
n_2645 = ((ToNum(t_2644) - ToNum(noticeAt_1899)) / 1000D);
w_2646 = (((ToNum(t_2644) - ToNum(hitAt_1901)) / 1000D) - HSTOP_1915);
c_2647 = GetC(fr_2643, "c", ref _ic2662[717]);
sd_2648 = GetC(fr_2643, "side", ref _ic2662[718]);
i_2649 = InvokeC(friends_840, "indexOf", ref _mc2663[272], fr_2643);
if ((n_2645 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2643, "wetOn", ((V)(0D)), ref _ic2662[719]);
if ((!(Truthy(GetC(fr_2643, "yelp", ref _ic2662[720]))) && (n_2645 > 0.05))) {
SetC(fr_2643, "yelp", ((V)(1D)), ref _ic2662[721]);
Call(beep_863, V.Undef, ((V)((880D + (140D * ToNum(i_2649))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2649)))), ((V)("pop")));
}
if (SEq(GetC(fr_2643, "hx", ref _ic2662[722]), V.Undef)) {
SetC(fr_2643, "hx", Add(GetC(fr_2643, "x", ref _ic2662[723]), (GetC(fr_2643, "rdx", ref _ic2662[724]) is var _t2664 && Truthy(_t2664) ? _t2664 : ((V)(0D)))), ref _ic2662[725]);
}
X0_2650 = GetC(fr_2643, "hx", ref _ic2662[726]);
OUT_2651 = (LtN(sd_2648, 0D) ? ((V)((-90D))) : Add(W_751, ((V)(90D))));
R1_2652 = 0.5;
R2_2653 = 1.3;
B0_2654 = (CD_1957 + 0.15);
B1_2655 = (B0_2654 + 0.9);
Y0_2656 = (LtN(sd_2648, 0D) ? 22D : (-22D));
legs_2657 = Fn((V _arrowThis2673, int _argc2665, V q_2671, V f_2672, V _a2669, V _a2670, V[] _rest2666) => {
return Lit(ref _sh[76], _ln[76], ((V)((7D * FdLibm.Sin((ToNum(q_2671) * ToNum(f_2672)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2671) * ToNum(f_2672)))))));
}, 2, "", true);
x_2658 = X0_2650;
y_2659 = GetC(fr_2643, "y", ref _ic2662[727]);
E_2660 = V.Undef;
yaw_2661 = V.Undef;
if ((Ge(t_2644, hitAt_1901) && (w_2646 >= B0_2654))) {
InvokeC(c_2647, "hide", ref _mc2663[273], (false ? V.True : V.False));
if ((w_2646 < B1_2655)) {
double a_2674 = 0;
double q_2675 = 0;
a_2674 = ((w_2646 - B0_2654) / (B1_2655 - B0_2654));
q_2675 = (w_2646 - B0_2654);
x_2658 = Call(lerp_19, V.Undef, OUT_2651, X0_2650, ((V)((1D - Pow((1D - a_2674), 2D)))));
y_2659 = ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[728])) - (8D * System.Math.Abs(FdLibm.Sin((q_2675 * 14D)))))));
yaw_2661 = ((V)(((-ToNum(sd_2648)) * 60D)));
E_2660 = Object_assign(Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2648)) * 8D)))), Call(legs_2657, V.Undef, ((V)(q_2675)), ((V)(28D))));
} else {
double q_2676 = 0;
q_2676 = (w_2646 - B1_2655);
yaw_2661 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2648)) * 60D))), ((V)(Y0_2656)), Call(cl_18, V.Undef, ((V)((q_2676 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2660 = NewObj(0).V;
Call(laugh_1995, V.Undef, fr_2643, ((V)(q_2676)), E_2660, i_2649);
if (!(Truthy(GetC(fr_2643, "said", ref _ic2662[729])))) {
SetC(fr_2643, "said", ((V)(1D)), ref _ic2662[730]);
Call(bubble_2587, V.Undef, X0_2650, ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[731])) - 150D))), ((V)((Truthy(i_2649) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2645 < R1_2652)) {
double a_2677 = 0;
V j_2678 = default;
a_2677 = (n_2645 / R1_2652);
j_2678 = Call(cl_18, V.Undef, ((V)((a_2677 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2659 = ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[732])) - (34D * FdLibm.Sin((ToNum(j_2678) * System.Math.PI))))));
yaw_2661 = Call(lerp_19, V.Undef, ((V)(Y0_2656)), ((V)((ToNum(sd_2648) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2677 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2660 = Object_assign(Lit(ref _sh[78], _ln[78], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2678, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1904, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2645 < R2_2653)) {
double a_2679 = 0;
double q_2680 = 0;
a_2679 = ((n_2645 - R1_2652) / (R2_2653 - R1_2652));
q_2680 = (n_2645 - R1_2652);
x_2658 = Call(lerp_19, V.Undef, X0_2650, OUT_2651, ((V)(((a_2679 * a_2679) * (1.4 - (0.4 * a_2679))))));
y_2659 = ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[733])) - (9D * System.Math.Abs(FdLibm.Sin((q_2680 * 16D)))))));
yaw_2661 = ((V)((ToNum(sd_2648) * 70D)));
E_2660 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2680 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2680 * 32D)))))), ((V)((ToNum(sd_2648) * 12D))), ((V)(((-ToNum(sd_2648)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2657, V.Undef, ((V)(q_2680)), ((V)(32D))));
} else {
InvokeC(c_2647, "hide", ref _mc2663[274], (true ? V.True : V.False));
if (Truthy(GetC(c_2647, "I", ref _ic2662[734]))) {
SetC(GetC(c_2647, "I", ref _ic2662[735]), "sqHold", (true ? V.True : V.False), ref _ic2662[736]);
}
SetC(fr_2643, "rx", ((V)(((ToNum(OUT_2651) - ToNum(GetC(fr_2643, "x", ref _ic2662[737]))) - ToNum((GetC(fr_2643, "rdx", ref _ic2662[738]) is var _t2681 && Truthy(_t2681) ? _t2681 : ((V)(0D))))))), ref _ic2662[739]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2647, "I", ref _ic2662[740]) is var _t2682 && !Truthy(_t2682) ? _t2682 : GetC(GetC(c_2647, "I", ref _ic2662[741]), "sqHold", ref _ic2662[742])))) {
SetC(GetC(c_2647, "I", ref _ic2662[743]), "sqHold", (false ? V.True : V.False), ref _ic2662[744]);
}
InvokeC(c_2647, "yaw", ref _mc2663[275], yaw_2661);
InvokeC(c_2647, "pose", ref _mc2663[276], E_2660);
InvokeC(c_2647, "rot", ref _mc2663[277], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2647, "set", ref _mc2663[278], x_2658, y_2659, GetC(fr_2643, "size", ref _ic2662[745]));
SetC(fr_2643, "dx", ((V)((ToNum(x_2658) - ToNum(GetC(fr_2643, "x", ref _ic2662[746]))))), ref _ic2662[747]);
SetC(fr_2643, "rx", ((V)(((ToNum(x_2658) - ToNum(GetC(fr_2643, "x", ref _ic2662[748]))) - ToNum((GetC(fr_2643, "rdx", ref _ic2662[749]) is var _t2683 && Truthy(_t2683) ? _t2683 : ((V)(0D))))))), ref _ic2662[750]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2577 = GetC(GetC(ctx_748, "crl", ref _ic2684[751]), "parentNode", ref _ic2684[752]);
hudEl_2578 = InvokeC(stg_2577, "querySelector", ref _mc2685[279], ((V)(".yg-hud")));
LS_2579 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2580 = InvokeC(GV("document", ref _ic2684[753]), "createElement", ref _mc2685[280], ((V)("div")));
SetC(FL_2580, "className", ((V)("yg-layer yg-crl")), ref _ic2684[754]);
SetC(GetC(FL_2580, "style", ref _ic2684[755]), "cssText", LS_2579, ref _ic2684[756]);
InvokeC(stg_2577, "insertBefore", ref _mc2685[281], FL_2580, hudEl_2578);
FS_2581 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_751).S(" ").V(H_752).End())), ((V)("none")), LS_2579));
InvokeC(stg_2577, "insertBefore", ref _mc2685[282], FS_2581, hudEl_2578);
LAUNCH_2582 = ((vr_1894 >= 100D) ? V.True : V.False);
pinL_2583 = InvokeC(friends_840, "find", ref _mc2685[283], Fn((V _arrowThis2693, int _argc2686, V f_2692, V _a2689, V _a2690, V _a2691, V[] _rest2687) => {
IC[] _ic2694 = _ic;
return (GetC(f_2692, "in", ref _ic2694[757]) is var _t2695 && !Truthy(_t2695) ? _t2695 : (LtN(GetC(f_2692, "side", ref _ic2694[758]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2584 = InvokeC(friends_840, "find", ref _mc2685[284], Fn((V _arrowThis2703, int _argc2696, V f_2702, V _a2699, V _a2700, V _a2701, V[] _rest2697) => {
IC[] _ic2704 = _ic;
return (GetC(f_2702, "in", ref _ic2704[759]) is var _t2705 && !Truthy(_t2705) ? _t2705 : (GtN(GetC(f_2702, "side", ref _ic2704[760]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2585 = new Tup(Lit(ref _sh[81], _ln[81], GetC(pinL_2583, "c", ref _ic2684[761]), pinL_2583, GetC(pinL_2583, "x", ref _ic2684[762]), GetC(pinL_2583, "y", ref _ic2684[763]), ((V)((ToNum(W_751) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[82], _ln[82], GetC(pinR_2584, "c", ref _ic2684[764]), pinR_2584, GetC(pinR_2584, "x", ref _ic2684[765]), GetC(pinR_2584, "y", ref _ic2684[766]), ((V)((ToNum(W_751) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2586 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2714, int _argc2706, V fr_2712, V t_2713, V _a2710, V _a2711, V[] _rest2707) => {
IC[] _ic2715 = _ic;
return (LAUNCH_2582 is var _t2716 && !Truthy(_t2716) ? _t2716 : (SEq(fr_2712, pinL_2583) ? Call(fly_2588, V.Undef, A_2585.Get(0), t_2713) : (SEq(fr_2712, pinR_2584) ? Call(fly_2588, V.Undef, A_2585.Get(1), t_2713) : (!(Truthy(GetC(fr_2712, "in", ref _ic2715[767]))) ? Call(run_2589, V.Undef, fr_2712, t_2713) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2717, int _argc2718, V _a2720, V _a2721, V _a2722, V _a2723, V[] _rest2719) => {
IC[] _ic2724 = _ic;
if (_self2717.IsNullish) _self2717 = GlobalV;
if (Truthy(LAUNCH_2582)) {
SetC(pinL_2583, "knock", ((V)(0D)), ref _ic2724[768]);
SetC(pinR_2584, "knock", ((V)(0D)), ref _ic2724[769]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2734, int _argc2725, V x_2731, V y_2732, V txt_2733, V _a2730, V[] _rest2726) => {
return Call(bubble_2587, V.Undef, x_2731, y_2732, txt_2733);
}, 3, "say", true)).Put("frame", Fn((V _self2735, int _argc2736, V t_2742, V dt_2743, V _a2740, V _a2741, V[] _rest2737) => {
MC[] _mc2759 = _mc;
IC[] _ic2744 = _ic;
if (_self2735.IsNullish) _self2735 = GlobalV;
SetC(GetC(FL_2580, "style", ref _ic2744[775]), "transform", SetC(GetC(FS_2581, "style", ref _ic2744[773]), "transform", GetC(GetC(GetC(ctx_748, "crl", ref _ic2744[770]), "style", ref _ic2744[771]), "transform", ref _ic2744[772]), ref _ic2744[774]), ref _ic2744[776]);
InvokeC(bubbles_2586, "forEach", ref _mc2759[287], Fn((V _arrowThis2753, int _argc2745, V b_2751, V j_2752, V _a2749, V _a2750, V[] _rest2746) => {
MC[] _mc2758 = _mc;
IC[] _ic2757 = _ic;
double a_2754 = 0;
V p_2755 = default;
double sc_2756 = 0;
a_2754 = ((ToNum(t_2742) - ToNum(GetC(b_2751, "t0", ref _ic2757[777]))) / 1000D);
p_2755 = Call(cl_18, V.Undef, ((V)((a_2754 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2756 = (LtN(p_2755, 1D) ? ((0.3 + (0.7 * ToNum(p_2755))) + (0.25 * FdLibm.Sin((ToNum(p_2755) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2751, "g", ref _ic2757[778]), "setAttribute", ref _mc2758[285], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2754 / 0.08))))));
InvokeC(GetC(b_2751, "g", ref _ic2757[781]), "setAttribute", ref _mc2758[286], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2751, "x", ref _ic2757[779]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2751, "y", ref _ic2757[780])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2754 * 4D))), j_2752))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2756)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_2001 = Fn((V _self2760, int _argc2761, V t_2767, V _a2764, V _a2765, V _a2766, V[] _rest2762) => {
MC[] _mc2768 = _mc;
IC[] _ic2769 = _ic;
if (_self2760.IsNullish) _self2760 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2768[288]);
if (GtN(k_1862, 0.5)) {
Call(GV("setTimeout", ref _ic2769[784]), V.Undef, GetC(SFX_21, "splash", ref _ic2769[783]), ((V)(120D)));
}
if (GtN(k_1862, 0.85)) {
Call(GV("setTimeout", ref _ic2769[787]), V.Undef, GetC(SFX_21, "splash", ref _ic2769[786]), ((V)(260D)));
}
SetC(st_845, "shake", ((V)((3D + (26D * ToNum(k_1862))))), ref _ic2769[788]);
Invoke(ctx_748, "burst", ((V)(LX_1873)), ((V)((WY_1872 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1862)))))), Lit(ref _sh[83], _ln[83], ((V)((200D + (520D * ToNum(k_1862))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1862))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1862)))))));
Invoke(ctx_748, "burst", ((V)(LX_1873)), ((V)(WY_1872)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1862)))))), Lit(ref _sh[84], _ln[84], ((V)((100D + (150D * ToNum(k_1862))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_840, "forEach", ref _mc2768[291], Fn((V _arrowThis2778, int _argc2770, V fr_2776, V i_2777, V _a2774, V _a2775, V[] _rest2771) => {
IC[] _ic2783 = _ic;
double tx_2779 = 0;
double ty_2780 = 0;
V reach_2781 = default;
double T_2782 = 0;
tx_2779 = (ToNum(GetC(fr_2776, "x", ref _ic2783[789])) - LX_1873);
ty_2780 = ((ToNum(GetC(fr_2776, "y", ref _ic2783[790])) - 60D) - WY_1872);
reach_2781 = (Truthy(GetC(fr_2776, "in", ref _ic2783[791])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1862) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2782 = (0.42 + (System.Math.Abs(tx_2779) / 1400D));
if ((GtN(reach_2781, 0D) && (CV_1920 < 1D))) {
{
double j_2784 = 0;
double n_2785 = 0;
j_2784 = 0D;
n_2785 = Round((5D + (16D * ToNum(reach_2781))));
while (true) {
if (!((j_2784 < n_2785))) break;
double Tj_2787 = 0;
double ex_2788 = 0;
double ey_2789 = 0;
double vx_2790 = 0;
double vy_2791 = 0;
Tj_2787 = (T_2782 * (0.92 + (ToNum(Call(Rq_1926, V.Undef)) * 0.16)));
ex_2788 = (tx_2779 + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 50D));
ey_2789 = (ty_2780 + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 50D));
vx_2790 = (ex_2788 / Tj_2787);
vy_2791 = ((ey_2789 - (((0.5 * 900D) * Tj_2787) * Tj_2787)) / Tj_2787);
Call(spawn_1936, V.Undef, ((V)((LX_1873 + (Sign(tx_2779) * 14D)))), ((V)((WY_1872 - 8D))), ((V)(vx_2790)), ((V)(vy_2791)), ((V)((3D + (ToNum(Call(Rq_1926, V.Undef)) * (2D + (4D * ToNum(k_1862))))))), ((V)(((WY_1872 + ey_2789) + 4D))), ((V)(1D)));
j_2784++;
}
}
}
SetC(fr_2776, "hitAt", Add(Add(t_2767, ((V)((HSTOP_1915 * 1000D)))), ((V)((Truthy(GetC(fr_2776, "in", ref _ic2783[792])) ? 120D : ((CV_1920 >= 1D) ? ((CR1_1954 - 0.06) * 1000D) : (T_2782 * 1000D)))))), ref _ic2783[793]);
SetC(fr_2776, "knock", ((Truthy(GetC(fr_2776, "in", ref _ic2783[794])) ? GeN(k_1862, 0.5) : GeN(k_1862, 0.7)) ? V.True : V.False), ref _ic2783[795]);
SetC(fr_2776, "wetOn", (GetC(fr_2776, "in", ref _ic2783[796]) is var _t2792 && Truthy(_t2792) ? _t2792 : (GeN(k_1862, 0.3) ? V.True : V.False)), ref _ic2783[797]);
Call(GV("setTimeout", ref _ic2783[806]), V.Undef, Fn((V _arrowThis2810, int _argc2804, V _a2806, V _a2807, V _a2808, V _a2809, V[] _rest2805) => {
MC[] _mc2814 = _mc;
IC[] _ic2811 = _ic;
if (Truthy(((GetC(fr_2776, "wetOn", ref _ic2811[802]) is var _t2812 && !Truthy(_t2812) ? _t2812 : GetC(fr_2776, "knock", ref _ic2811[803])) is var _t2813 && !Truthy(_t2813) ? _t2813 : (!(Truthy(GetC(fr_2776, "in", ref _ic2811[804]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2814[290]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2776, "hitAt", ref _ic2783[805])) - ToNum(t_2767))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2769[811]), V.Undef, Fn((V _arrowThis2830, int _argc2824, V _a2826, V _a2827, V _a2828, V _a2829, V[] _rest2825) => {
MC[] _mc2832 = _mc;
IC[] _ic2831 = _ic;
Invoke(ctx_748, "toast", tr_1864.Get(1), ((V)((ToNum(W_751) / 2D))), ((V)(70D)), tr_1864.Get(2), (true ? V.True : V.False));
Invoke(ctx_748, "add", ((V)(pts_1865)), ((V)((ToNum(W_751) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((pts_1865 * ToNum(GetC(GetC(ctx_748, "G", ref _ic2831[809]), "coinK", ref _ic2831[810])))))).S(" coins").End())), tr_1864.Get(2));
if (GtN(k_1862, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2832[293]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1862 = SetC(st_845, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_845, "lipV", ref _ic2833[812])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2833[813]);
v_1863 = GetC(st_845, "lipV", ref _ic2833[814]);
tr_1864 = CallT(tierOf_66, V.Undef, v_1863);
pts_1865 = (Round(ToNum(v_1863)) * 10D);
PX_1866 = 390D;
PY_1867 = 244D;
RX_1868 = 186D;
RY_1869 = 44D;
TB_1870 = 19D;
IR_1871 = 24D;
WY_1872 = (PY_1867 + 9D);
LX_1873 = 370D;
ell_1874 = Fn((V _arrowThis2845, int _argc2834, V cx_2840, V cy_2841, V rx_2842, V ry_2843, V[] _rest2835) => {
V a_2844 = default;
a_2844 = (_argc2834 > 4 ? _rest2835[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2840)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2841)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2842)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2843)).S("\" ").V(a_2844).S("/>").End()));
}, 5, "", true);
b_1875 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1875.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_751, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2860[294], Fn((V _arrowThis2859, int _argc2846, V _a2848, V _a2849, V _a2850, V _a2851, V[] _rest2847) => {
V x_2854 = default;
V y_2856 = default;
V s_2858 = default;
{ V _t2852 = ListOf(_a2848);
{ V _t2853 = GetIdx(_t2852, 0D);
x_2854 = _t2853; }
{ V _t2855 = GetIdx(_t2852, 1D);
y_2856 = _t2855; }
{ V _t2857 = GetIdx(_t2852, 2D);
s_2858 = _t2857; }
}
b_1875.S("<g transform=\"translate(").V(x_2854).S(" ").V(y_2856).S(") scale(").V(s_2858).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2860[295], Fn((V _arrowThis2872, int _argc2861, V _a2863, V _a2864, V _a2865, V _a2866, V[] _rest2862) => {
V x_2869 = default;
V s_2871 = default;
{ V _t2867 = ListOf(_a2863);
{ V _t2868 = GetIdx(_t2867, 0D);
x_2869 = _t2868; }
{ V _t2870 = GetIdx(_t2867, 1D);
s_2871 = _t2870; }
}
b_1875.S("<g transform=\"translate(").V(x_2869).S(" 196) scale(").V(s_2871).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1875.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_751, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_751, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2873 = 0;
x_2873 = (-10D);
while (true) {
if (!(Lt(((V)(x_2873)), Add(W_751, ((V)(20D)))))) break;
b_1875.S("<path d=\"M").N(x_2873).S(" 210V164L").N((x_2873 + 7D)).S(" 156L").N((x_2873 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2873 = (x_2873 + 20D);
}
}
b_1875.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_751, ((V)(40D)))).S("\" height=\"").N((ToNum(H_752) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2875 = 0;
i_2875 = 0D;
while (true) {
if (!((i_2875 < 9D))) break;
b_1875.S("<path d=\"M").N(((i_2875 * 100D) - 60D)).S(" ").V(Add(H_752, ((V)(10D)))).S("L").N(((i_2875 * 100D) + 10D)).S(" 206H").N(((i_2875 * 100D) + 50D)).S("L").N(((i_2875 * 100D) - 10D)).S(" ").V(Add(H_752, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2875++;
}
}
R_1876 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2877 = 0;
i_2877 = 0D;
while (true) {
if (!((i_2877 < 70D))) break;
double x_2879 = 0;
double y_2880 = 0;
double q_2881 = 0;
x_2879 = (ToNum(Call(R_1876, V.Undef)) * ToNum(W_751));
y_2880 = (212D + (ToNum(Call(R_1876, V.Undef)) * (ToNum(H_752) - 212D)));
q_2881 = (0.7 + ((y_2880 - 206D) / 150D));
b_1875.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2879 - (3D * q_2881)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2880)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2881))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2881))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2881))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2881))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2881))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2881))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2881))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2881))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2877++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2860[296], Fn((V _arrowThis2894, int _argc2882, V _a2884, V i_2888, V _a2886, V _a2887, V[] _rest2883) => {
V x_2891 = default;
V y_2893 = default;
{ V _t2889 = ListOf(_a2884);
{ V _t2890 = GetIdx(_t2889, 0D);
x_2891 = _t2890; }
{ V _t2892 = GetIdx(_t2889, 1D);
y_2893 = _t2892; }
}
{
double j_2895 = 0;
j_2895 = 0D;
while (true) {
if (!((j_2895 < 6D))) break;
double fx_2897 = 0;
double fy_2898 = 0;
fx_2897 = (ToNum(Add(x_2891, ((V)((j_2895 * 9D))))) - 22D);
fy_2898 = ((ToNum(y_2893) - 6D) - ((j_2895 % 2D) * 5D));
b_1875.S("<path d=\"M").N(fx_2897).S(" ").V(Add(y_2893, ((V)(2D)))).S("V").N(fy_2898).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2897).S("\" cy=\"").N(fy_2898).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2888, ((V)(j_2895)))) % 5D))).S("\"/>");
j_2895++;
}
}
return default;
}, 2, "", true));
b_1875.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1875.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1875.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1875.S("<g id=\"ygpFlood\"></g>");
b_1875.V(Call(ell_1874, V.Undef, ((V)((PX_1866 + 6D))), ((V)(((PY_1867 + (3D * TB_1870)) + 6D))), ((V)((RX_1868 + 18D))), ((V)((RY_1869 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1875.S("<path d=\"M").N((PX_1866 - RX_1868)).S(" ").N(PY_1867).S("A").N(RX_1868).S(" ").N(RY_1869).S(" 0 1 1 ").N((PX_1866 + RX_1868)).S(" ").N(PY_1867).S("A").N(RX_1868).S(" ").N(RY_1869).S(" 0 1 1 ").N((PX_1866 - RX_1868)).S(" ").N(PY_1867).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1874, V.Undef, ((V)(PX_1866)), ((V)((PY_1867 - 3D))), ((V)((RX_1868 - 9D))), ((V)((RY_1869 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1875.V(Call(ell_1874, V.Undef, ((V)(PX_1866)), ((V)((PY_1867 + 2D))), ((V)((RX_1868 - IR_1871))), ((V)((RY_1869 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1877 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1877, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1874, V.Undef, ((V)(PX_1866)), ((V)(WY_1872)), ((V)(((RX_1868 - IR_1871) - 3D))), ((V)((RY_1869 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2860[297], Fn((V _arrowThis2911, int _argc2899, V _a2901, V i_2905, V _a2903, V _a2904, V[] _rest2900) => {
V x_2908 = default;
V y_2910 = default;
{ V _t2906 = ListOf(_a2901);
{ V _t2907 = GetIdx(_t2906, 0D);
x_2908 = _t2907; }
{ V _t2909 = GetIdx(_t2906, 1D);
y_2910 = _t2909; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1866)), x_2908)) - 16D)).S(" ").V(Add(((V)(WY_1872)), y_2910)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2905) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2860[298], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1866 + 60D)).S(" ").N((WY_1872 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1866 - 90D)).S(" ").N((WY_1872 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2833[815]);
duck_1878 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1879 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1880 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1866 - 112D)).S(" ").N((WY_1872 + 2D)).S(")").End()))));
ballG_1881 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1866 + 122D)).S(" ").N((WY_1872 + 2D)).S(")").End()))));
SetC(duckG_1880, "innerHTML", duck_1878, ref _ic2833[816]);
SetC(ballG_1881, "innerHTML", ballS_1879, ref _ic2833[817]);
SetC(scB_768, "innerHTML", ((V)(b_1875.Str)), ref _ic2833[818]);
waterW_1882 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)("url(#ygpOp)"))));
{
V oc_2912 = default;
oc_2912 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[88], _ln[88], ((V)("ygpOp"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scB_768));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], ((V)(PX_1866)), ((V)((PY_1867 + 2D))), ((V)((RX_1868 - IR_1871))), ((V)((RY_1869 - 7D)))), oc_2912);
InvokeC(scB_768, "appendChild", ref _mc2860[299], waterW_1882);
InvokeC(waterW_1882, "appendChild", ref _mc2860[300], water_1877);
}
flood_1883 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(440D)), ((V)(64D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_768, "querySelector", ref _mc2860[301], ((V)("#ygpFlood"))));
YW_1884 = (WY_1872 + 2D);
splG_1885 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
wc_1886 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[91], _ln[91], ((V)("ygpWc"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scF_776));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], ((V)((-20D))), ((V)(YW_1884)), Add(W_751, ((V)(40D))), H_752), wc_1886);
waterF_1887 = InvokeC(water_1877, "cloneNode", ref _mc2860[302], (true ? V.True : V.False));
InvokeC(waterF_1887, "setAttribute", ref _mc2860[303], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_776, "appendChild", ref _mc2860[304], waterF_1887);
ringG_1888 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
rings_1889 = InvokeC(Arr(((V)(LX_1873)), ((V)(506D)), ((V)(274D))), "map", ref _mc2860[305], Fn((V _arrowThis2920, int _argc2913, V x_2919, V _a2916, V _a2917, V _a2918, V[] _rest2914) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[93], _ln[93], x_2919, ((V)((YW_1884 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1888);
}, 1, "", true));
InvokeC(scF_776, "appendChild", ref _mc2860[306], duckG_1880);
InvokeC(scF_776, "appendChild", ref _mc2860[307], ballG_1881);
front_1890 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
spillG_1891 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
f_1892 = new JsStrBuf("");
f_1892.S("<path d=\"M").N((PX_1866 - RX_1868)).S(" ").N(PY_1867).S("A").N(RX_1868).S(" ").N(RY_1869).S(" 0 0 0 ").N((PX_1866 + RX_1868)).S(" ").N(PY_1867).S("L").N(((PX_1866 + RX_1868) - IR_1871)).S(" ").N((PY_1867 + 2D)).S("A").N((RX_1868 - IR_1871)).S(" ").N((RY_1869 - 7D)).S(" 0 0 1 ").N(((PX_1866 - RX_1868) + IR_1871)).S(" ").N((PY_1867 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1892.S("<path d=\"M").N(((PX_1866 - RX_1868) + 8D)).S(" ").N((PY_1867 + 6D)).S("A").N((RX_1868 - 8D)).S(" ").N((RY_1869 - 2D)).S(" 0 0 0 ").N(((PX_1866 + RX_1868) - 8D)).S(" ").N((PY_1867 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2860[308], Fn((V _arrowThis2932, int _argc2921, V _a2923, V _a2924, V _a2925, V _a2926, V[] _rest2922) => {
double yt_2933 = 0;
double yb_2934 = 0;
V c_2929 = default;
V j_2931 = default;
{ V _t2927 = ListOf(_a2923);
{ V _t2928 = GetIdx(_t2927, 0D);
c_2929 = _t2928; }
{ V _t2930 = GetIdx(_t2927, 1D);
j_2931 = _t2930; }
}
yt_2933 = ((PY_1867 + 4D) + (ToNum(j_2931) * TB_1870));
yb_2934 = (yt_2933 + TB_1870);
f_1892.S("<path d=\"M").N((PX_1866 - RX_1868)).S(" ").N(yt_2933).S("A").N(RX_1868).S(" ").N(RY_1869).S(" 0 0 0 ").N((PX_1866 + RX_1868)).S(" ").N(yt_2933).S("L").N((PX_1866 + RX_1868)).S(" ").N(yb_2934).S("A").N(RX_1868).S(" ").N(RY_1869).S(" 0 0 1 ").N((PX_1866 - RX_1868)).S(" ").N(yb_2934).S("Z\" fill=\"").V(c_2929).S("\" stroke=\"").S((SEqN(j_2931, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1866 - RX_1868)).S("\" cy=\"").N((yt_2933 + (TB_1870 / 2D))).S("\" r=\"").N((TB_1870 / 2D)).S("\" fill=\"").V(c_2929).S("\"/><circle cx=\"").N((PX_1866 + RX_1868)).S("\" cy=\"").N((yt_2933 + (TB_1870 / 2D))).S("\" r=\"").N((TB_1870 / 2D)).S("\" fill=\"").V(c_2929).S("\"/>").S("<path d=\"M").N(((PX_1866 - RX_1868) + 12D)).S(" ").N((yt_2933 + 5D)).S("A").N((RX_1868 - 12D)).S(" ").N(RY_1869).S(" 0 0 0 ").N(((PX_1866 + RX_1868) - 12D)).S(" ").N((yt_2933 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2931, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2860[309], Fn((V _arrowThis2943, int _argc2935, V u_2941, V i_2942, V _a2939, V _a2940, V[] _rest2936) => {
double x_2944 = 0;
double y_2945 = 0;
double sc_2946 = 0;
x_2944 = (PX_1866 + ((ToNum(u_2941) * RX_1868) * 0.92));
y_2945 = (((PY_1867 + 4D) + (TB_1870 * 1.5)) + ((RY_1869 * System.Math.Sqrt((1D - ((ToNum(u_2941) * ToNum(u_2941)) * 0.85)))) * 0.98));
sc_2946 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2941) * ToNum(u_2941)) * 0.7))));
f_1892.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2944)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2945)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2946)))).S(")\">").S((NumTruthy((ToNum(i_2942) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1892.S("<circle cx=\"").N((PX_1866 + (RX_1868 * 0.7))).S("\" cy=\"").N((((PY_1867 + 4D) + (TB_1870 * 0.5)) + (RY_1869 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1890, "innerHTML", ((V)(f_1892.Str)), ref _ic2833[819]);
spots_1893 = Arr(Lit(ref _sh[94], _ln[94], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[95], _ln[95], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[96], _ln[96], ((V)(506D)), ((V)((WY_1872 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)(274D)), ((V)((WY_1872 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_840, "forEach", ref _mc2860[310], Fn((V _arrowThis2955, int _argc2947, V fr_2953, V i_2954, V _a2951, V _a2952, V[] _rest2948) => {
return Object_assign(fr_2953, GetK(spots_1893, i_2954), Lit(ref _sh[98], _ln[98], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
Call(pace_850, V.Undef, ((V)(3D)), ((V)(2D)));
InvokeC(friends_840, "forEach", ref _mc2860[316], Fn((V _arrowThis2963, int _argc2956, V fr_2962, V _a2959, V _a2960, V _a2961, V[] _rest2957) => {
MC[] _mc2965 = _mc;
IC[] _ic2964 = _ic;
InvokeC(GetC(fr_2962, "c", ref _ic2964[820]), "hide", ref _mc2965[311], (false ? V.True : V.False));
InvokeC(GetC(fr_2962, "c", ref _ic2964[823]), "yaw", ref _mc2965[312], ((V)((Truthy(GetC(fr_2962, "in", ref _ic2964[822])) ? 0D : (LtN(GetC(fr_2962, "side", ref _ic2964[821]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2962, "c", ref _ic2964[827]), "set", ref _mc2965[313], GetC(fr_2962, "x", ref _ic2964[824]), GetC(fr_2962, "y", ref _ic2964[825]), GetC(fr_2962, "size", ref _ic2964[826]));
InvokeC(GetC(fr_2962, "c", ref _ic2964[828]), "depth", ref _mc2965[314], ((V)(0D)));
InvokeC(GetC(fr_2962, "c", ref _ic2964[829]), "play", ref _mc2965[315], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_833, "yaw", ref _mc2860[317], ((V)(0D)));
InvokeC(me_833, "rot", ref _mc2860[318], ((V)(0D)));
InvokeC(me_833, "depth", ref _mc2860[319], ((V)(0D)));
InvokeC(me_833, "hide", ref _mc2860[320], (false ? V.True : V.False));
InvokeC(me_833, "play", ref _mc2860[321], ((V)("idle")));
InvokeC(GetI(rings_1889, 1), "setAttribute", ref _mc2860[322], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1889, 2), "setAttribute", ref _mc2860[323], ((V)("opacity")), ((V)(0.85)));
vr_1894 = Round(ToNum(v_1863));
LV_1895 = ((vr_1894 >= 100D) ? 2D : ((vr_1894 >= 80D) ? 1D : 0D));
BIG_1896 = ((vr_1894 >= 90D) ? V.True : V.False);
PLAY_1897 = 1300D;
T0p_1898 = tNow_839;
noticeAt_1899 = Add(T0p_1898, ((V)(PLAY_1897)));
fallAt_1900 = Add(noticeAt_1899, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1895));
hitAt_1901 = Add(fallAt_1900, ((V)(560D)));
FX0_1902 = (Truthy(BIG_1896) ? (LX_1873 - 330D) : LX_1873);
meXA_1903 = Fn((V _arrowThis2973, int _argc2966, V t_2972, V _a2969, V _a2970, V _a2971, V[] _rest2967) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1902)), ((V)(LX_1873)), Call(cl_18, V.Undef, ((V)(((ToNum(t_2972) - ToNum(fallAt_1900)) / (ToNum(hitAt_1901) - ToNum(fallAt_1900))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1904 = Fn((V _arrowThis2982, int _argc2974, V lx_2980, V ly_2981, V _a2978, V _a2979, V[] _rest2975) => {
return Lit(ref _sh[99], _ln[99], lx_2980, ly_2981, ((V)((0.45 * ToNum(lx_2980)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2981)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2981)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1905 = Lit(ref _sh[100], _ln[100], Arr(), Arr(), Arr(), Arr());
r4_1906 = Fn((V _arrowThis2990, int _argc2983, V x_2989, V _a2986, V _a2987, V _a2988, V[] _rest2984) => {
return ((V)((Round((ToNum(x_2989) * 10000D)) / 10000D)));
}, 1, "", true);
at_1907 = Fn((V _arrowThis3002, int _argc2991, V e_2997, V x_2998, V y_2999, V sx_3000, V[] _rest2992) => {
MC[] _mc3004 = _mc;
V sy_3001 = default;
sy_3001 = (_argc2991 > 4 ? _rest2992[0] : V.Undef);
return InvokeC(e_2997, "setAttribute", ref _mc3004[324], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, x_2998)).S(" ").V(Call(r2_20, V.Undef, y_2999)).S(") scale(").N(H3003(ToNum(sx_3000))).S(" ").N(H3003(ToNum(sy_3001))).S(")").End())));
}, 5, "", true);
pre_1908 = Call(preScene_1999, V.Undef, ((V)(LV_1895)));
BIGs_1909 = (Truthy(BIG_1896) ? Call(bigScene_2000, V.Undef) : V.Null);
hit_1910 = (false ? V.True : V.False);
WO_1911 = ((V)("#1a5fb0"));
WB_1912 = ((V)("#46aef0"));
WL_1913 = ((V)("#a6e3ff"));
km_1914 = Min(ToNum(k_1862), 1.1);
HSTOP_1915 = (0.06 + (0.06 * km_1914));
H1_1916 = (26D + (130D * km_1914));
R1_1917 = (30D + (92D * Min(ToNum(k_1862), 1.05)));
H2_1918 = (LtN(k_1862, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1862), 1.15))));
WC_1919 = (20D + (34D * km_1914));
CV_1920 = ((Round(ToNum(v_1863)) >= 90D) ? 1D : 0D);
LENS_1921 = (((CV_1920 <= 0D) && (Round(ToNum(v_1863)) >= 80D)) ? V.True : V.False);
T2_1922 = 0.16;
HOLD_1923 = (((T2_1922 + 0.42) + 0.16) + ((CV_1920 >= 1D) ? (0.78 + (0.08 * km_1914)) : ((CV_1920 > 0D) ? 0.25 : 0D)));
T3_1924 = (HOLD_1923 + ((CV_1920 >= 1D) ? 0.22 : 0.3));
POP_1925 = (((H2_1918 > 0D) ? (T3_1924 + 0.52) : 0.45) + HSTOP_1915);
Rq_1926 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1927 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1885);
jetG_1928 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1885);
dropG_1929 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
foam_1930 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)("#ffffff")), WL_1913, ((V)(1.5)), ((V)(0D))), ringL_1927);
foamPatch_1931 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[102], _ln[102], ((V)(100D)), ((V)(21D)), ((V)("#ffffff")), ((V)(0D))), ringL_1927);
{
JsStrBuf d_3005 = null;
d_3005 = JsStrBuf.Local("");
{
double i_3006 = 0;
i_3006 = 0D;
while (true) {
if (!((i_3006 < 16D))) break;
double a_3008 = 0;
double r_3009 = 0;
a_3008 = ((i_3006 / 16D) * ToNum(TAU_22));
r_3009 = (NumTruthy((i_3006 % 2D)) ? 0.62 : 1D);
d_3005.S((NumTruthy(i_3006) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_3008) * r_3009) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_3008) * r_3009) * 26D)))));
i_3006++;
}
}
InvokeC(foam_1930, "setAttribute", ref _mc2860[325], ((V)("d")), ((V)(string.Concat(d_3005.Str, "Z"))));
}
srings_1932 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2860[326], Fn((V _arrowThis3017, int _argc3010, V d0_3016, V _a3013, V _a3014, V _a3015, V[] _rest3011) => {
return Lit(ref _sh[104], _ln[104], d0_3016, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[103], _ln[103], ((V)(140D)), ((V)(28D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)(0D))), ringL_1927));
}, 1, "", true));
minis_1933 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[830]), V.Undef, ((V)(12D)))).V, "map", ref _mc2860[327], Fn((V _arrowThis3024, int _argc3018, V _a3020, V _a3021, V _a3022, V _a3023, V[] _rest3019) => {
return Lit(ref _sh[106], _ln[106], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[105], _ln[105], ((V)(23D)), ((V)(6.4)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D))), ringL_1927), ((V)((-9D))));
}, 0, "", true));
splats_1934 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[831]), V.Undef, ((V)(12D)))).V, "map", ref _mc2860[328], Fn((V _arrowThis3031, int _argc3025, V _a3027, V _a3028, V _a3029, V _a3030, V[] _rest3026) => {
return Lit(ref _sh[108], _ln[108], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], ((V)(9D)), ((V)(3D)), WL_1913, WB_1912, ((V)(1.2)), ((V)(0D))), ringL_1927), ((V)((-9D))));
}, 0, "", true));
drops_1935 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[833]), V.Undef, ((V)(Round((30D + (110D * km_1914))))))).V, "map", ref _mc2860[329], Fn((V _arrowThis3038, int _argc3032, V _a3034, V _a3035, V _a3036, V _a3037, V[] _rest3033) => {
IC[] _ic3040 = _ic;
V g_3039 = default;
g_3039 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[109], _ln[109], ((V)("display:none"))), dropG_1929);
SetC(g_3039, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1912).S("\" stroke=\"").V(WO_1911).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3040[832]);
return Lit(ref _sh[110], _ln[110], g_3039, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1936 = Fn((V _arrowThis3054, int _argc3041, V x_3047, V y_3048, V vx_3049, V vy_3050, V[] _rest3042) => {
MC[] _mc3066 = _mc;
IC[] _ic3067 = _ic;
V q_3055 = default;
V h_3056 = default;
V r_3051 = default;
V ly_3052 = default;
V ns_3053 = default;
r_3051 = (_argc3041 > 4 ? _rest3042[0] : V.Undef);
ly_3052 = (_argc3041 > 5 ? _rest3042[1] : V.Undef);
ns_3053 = (_argc3041 > 6 ? _rest3042[2] : V.Undef);
q_3055 = InvokeC(drops_1935, "find", ref _mc3066[330], Fn((V _arrowThis3064, int _argc3057, V d_3063, V _a3060, V _a3061, V _a3062, V[] _rest3058) => {
IC[] _ic3065 = _ic;
return (!(Truthy(GetC(d_3063, "on", ref _ic3065[834]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3055))) {
return default;
}
Object_assign(q_3055, Lit(ref _sh[111], _ln[111], ((V)(1D)), x_3047, y_3048, vx_3049, vy_3050, ly_3052, ns_3053));
SetC(GetC(GetC(q_3055, "g", ref _ic3067[835]), "style", ref _ic3067[836]), "display", ((V)("")), ref _ic3067[837]);
r_3051 = ((V)((LtN(r_3051, 5D) ? (Round((ToNum(r_3051) * 2D)) / 2D) : Round(ToNum(r_3051)))));
if (SEq(GetC(q_3055, "r", ref _ic3067[838]), r_3051)) {
return default;
}
SetC(q_3055, "r", r_3051, ref _ic3067[839]);
InvokeC(GetC(GetC(q_3055, "g", ref _ic3067[840]), "firstChild", ref _ic3067[841]), "setAttribute", ref _mc3066[331], ((V)("r")), r_3051);
h_3056 = GetC(GetC(q_3055, "g", ref _ic3067[842]), "lastChild", ref _ic3067[843]);
InvokeC(h_3056, "setAttribute", ref _mc3066[332], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3051) * 0.32)))));
InvokeC(h_3056, "setAttribute", ref _mc3066[333], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3051)) * 0.35)))));
InvokeC(h_3056, "setAttribute", ref _mc3066[334], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3051)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1937 = Fn((V _arrowThis3076, int _argc3068, V x_3074, V y_3075, V _a3072, V _a3073, V[] _rest3069) => {
return (((System.Math.Abs((ToNum(x_3074) - PX_1866)) < ((RX_1868 - IR_1871) - 8D)) && LtN(y_3075, (WY_1872 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1938 = ((V)(0D));
land_1939 = Fn((V _arrowThis3085, int _argc3077, V x_3083, V y_3084, V _a3081, V _a3082, V[] _rest3078) => {
MC[] _mc3097 = _mc;
V L2_3086 = default;
V q_3087 = default;
L2_3086 = (Truthy(Call(inPool_1937, V.Undef, x_3083, y_3084)) ? minis_1933 : splats_1934);
q_3087 = (InvokeC(L2_3086, "find", ref _mc3097[335], Fn((V _arrowThis3095, int _argc3088, V o_3094, V _a3091, V _a3092, V _a3093, V[] _rest3089) => {
IC[] _ic3096 = _ic;
return (((ToNum(su_1938) - ToNum(GetC(o_3094, "t0", ref _ic3096[844]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3098 && Truthy(_t3098) ? _t3098 : GetI(L2_3086, 0));
Object_assign(q_3087, Lit(ref _sh[112], _ln[112], su_1938, x_3083, y_3084));
return default;
}, 2, "", true);
crowns_1940 = InvokeC(Arr(Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)((H1_1916 * ((CV_1920 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1917)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[118], _ln[118], ((V)(T3_1924)), ((V)((H1_1916 * 0.45))), ((V)((R1_1917 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1918 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2860[336], Fn((V _arrowThis3106, int _argc3099, V c_3105, V _a3102, V _a3103, V _a3104, V[] _rest3100) => {
return Object_assign(c_3105, Lit(ref _sh[116], _ln[116], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], WL_1913, WO_1911, ((V)(2.2)), ((V)("round"))), jetG_1928), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], WB_1912, WO_1911, ((V)(2.2)), ((V)("round"))), jetG_1928), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), jetG_1928)));
}, 1, "", true));
colE_1942 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], WB_1912, WO_1911, ((V)(2.4)), ((V)("round"))), jetG_1928);
colC_1943 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], WL_1913), jetG_1928);
colH_1944 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), jetG_1928);
InvokeC(InvokeC(InvokeC(crowns_1940, "slice", ref _mc2860[338]), "reverse", ref _mc2860[339]), "forEach", ref _mc2860[340], Fn((V _arrowThis3114, int _argc3107, V c_3113, V _a3110, V _a3111, V _a3112, V[] _rest3108) => {
MC[] _mc3116 = _mc;
IC[] _ic3115 = _ic;
return InvokeC(jetG_1928, "insertBefore", ref _mc3116[337], GetC(c_3113, "b", ref _ic3115[845]), GetC(jetG_1928, "firstChild", ref _ic3115[846]));
}, 1, "", true));
InvokeC(crowns_1940, "forEach", ref _mc2860[343], Fn((V _arrowThis3124, int _argc3117, V c_3123, V _a3120, V _a3121, V _a3122, V[] _rest3118) => {
MC[] _mc3126 = _mc;
IC[] _ic3125 = _ic;
InvokeC(jetG_1928, "appendChild", ref _mc3126[341], GetC(c_3123, "f", ref _ic3125[847]));
InvokeC(jetG_1928, "appendChild", ref _mc3126[342], GetC(c_3123, "hl", ref _ic3125[848]));
return default;
}, 1, "", true));
headOut_1945 = 0D;
colD_1946 = Fn((V _arrowThis3138, int _argc3127, V h_3133, V wb_3134, V wn_3135, V rh_3136, V[] _rest3128) => {
V yc_3139 = default;
V yn_3140 = default;
V X_3141 = default;
V Y_3142 = default;
V dx_3137 = default;
dx_3137 = (_argc3127 > 4 ? _rest3128[0] : V.Undef);
rh_3136 = ((V)(Min(ToNum(rh_3136), (ToNum(h_3133) / 2.6))));
yc_3139 = Add(((V)((-ToNum(h_3133)))), rh_3136);
yn_3140 = Add(yc_3139, ((V)((ToNum(rh_3136) * 0.7))));
X_3141 = Fn((V _arrowThis3150, int _argc3143, V x_3149, V _a3146, V _a3147, V _a3148, V[] _rest3144) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1873)), dx_3137), x_3149));
}, 1, "", true);
Y_3142 = Fn((V _arrowThis3158, int _argc3151, V y_3157, V _a3154, V _a3155, V _a3156, V[] _rest3152) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1872)), y_3157));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3141, V.Undef, ((V)((-ToNum(wb_3134)))))).S(" ").V(Call(Y_3142, V.Undef, ((V)(0D)))).S("C").V(Call(X_3141, V.Undef, ((V)(((-ToNum(wb_3134)) * 0.55))))).S(" ").V(Call(Y_3142, V.Undef, ((V)(((-ToNum(h_3133)) * 0.15))))).S(" ").V(Call(X_3141, V.Undef, ((V)((-ToNum(wn_3135)))))).S(" ").V(Call(Y_3142, V.Undef, ((V)(((-ToNum(h_3133)) * 0.42))))).S(" ").V(Call(X_3141, V.Undef, ((V)((-ToNum(wn_3135)))))).S(" ").V(Call(Y_3142, V.Undef, yn_3140)).S("C").V(Call(X_3141, V.Undef, ((V)((-ToNum(wn_3135)))))).S(" ").V(Call(Y_3142, V.Undef, ((V)((ToNum(yn_3140) - (ToNum(rh_3136) * 0.3)))))).S(" ").V(Call(X_3141, V.Undef, ((V)((-ToNum(rh_3136)))))).S(" ").V(Call(Y_3142, V.Undef, Add(yc_3139, ((V)((ToNum(rh_3136) * 0.3)))))).S(" ").V(Call(X_3141, V.Undef, ((V)((-ToNum(rh_3136)))))).S(" ").V(Call(Y_3142, V.Undef, yc_3139)).S("A").V(Call(r2_20, V.Undef, rh_3136)).S(" ").V(Call(r2_20, V.Undef, rh_3136)).S(" 0 0 1 ").V(Call(X_3141, V.Undef, rh_3136)).S(" ").V(Call(Y_3142, V.Undef, yc_3139)).S("C").V(Call(X_3141, V.Undef, rh_3136)).S(" ").V(Call(Y_3142, V.Undef, Add(yc_3139, ((V)((ToNum(rh_3136) * 0.3)))))).S(" ").V(Call(X_3141, V.Undef, wn_3135)).S(" ").V(Call(Y_3142, V.Undef, ((V)((ToNum(yn_3140) - (ToNum(rh_3136) * 0.3)))))).S(" ").V(Call(X_3141, V.Undef, wn_3135)).S(" ").V(Call(Y_3142, V.Undef, yn_3140)).S("C").V(Call(X_3141, V.Undef, wn_3135)).S(" ").V(Call(Y_3142, V.Undef, ((V)(((-ToNum(h_3133)) * 0.42))))).S(" ").V(Call(X_3141, V.Undef, ((V)((ToNum(wb_3134) * 0.55))))).S(" ").V(Call(Y_3142, V.Undef, ((V)(((-ToNum(h_3133)) * 0.15))))).S(" ").V(Call(X_3141, V.Undef, wb_3134)).S(" ").V(Call(Y_3142, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1948 = (GeN(k_1862, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[122], _ln[122], ((V)(0D))), scB_768) : V.Null);
if (Truthy(bow_1948)) {
SetC(bow_1948, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2860[344], Fn((V _arrowThis3167, int _argc3159, V c_3165, V i_3166, V _a3163, V _a3164, V[] _rest3160) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1873 - 300D) + (ToNum(i_3166) * 9D))).S(" ").N((WY_1872 - 10D)).S("A").N((300D - (ToNum(i_3166) * 9D))).S(" ").N((210D - (ToNum(i_3166) * 7D))).S(" 0 0 1 ").N(((LX_1873 + 300D) - (ToNum(i_3166) * 9D))).S(" ").N((WY_1872 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3165).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2860[345], ((V)(""))), ref _ic2833[849]);
}
if (Truthy(bow_1948)) {
InvokeC(scB_768, "insertBefore", ref _mc2860[346], bow_1948, waterW_1882);
}
if (GeN(k_1862, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2860[348], ((V)(0D)), ((V)((GtN(k_1862, 0.7) ? 7D : 4D)))), "forEach", ref _mc2860[349], Fn((V _arrowThis3176, int _argc3168, V u_3174, V i_3175, V _a3172, V _a3173, V[] _rest3169) => {
MC[] _mc3190 = _mc;
IC[] _ic3189 = _ic;
double x_3177 = 0;
double y0_3178 = 0;
V e_3179 = default;
V pd_3180 = default;
x_3177 = (PX_1866 + (ToNum(u_3174) * RX_1868));
y0_3178 = ((PY_1867 + 4D) + ((RY_1869 * System.Math.Sqrt((1D - (ToNum(u_3174) * ToNum(u_3174))))) * 0.95));
e_3179 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], Call(Fn((V _arrowThis3188, int _argc3181, V hw_3187, V _a3184, V _a3185, V _a3186, V[] _rest3182) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-ToNum(hw_3187)))))).S(" 0Q").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3187)) - 3D))))).S(" 22 ").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3187)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3187))).S("Q0 ").V(Call(r2_20, V.Undef, Add(((V)(50D)), hw_3187))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(hw_3187) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3187))).S("Q").V(Call(r2_20, V.Undef, Add(hw_3187, ((V)(3D))))).S(" 22 ").V(Call(r2_20, V.Undef, hw_3187)).S(" 0Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3175) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D))), spillG_1891);
pd_3180 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[124], _ln[124], ((V)(40D)), ((V)(8D)), ((V)("#8fd6ff")), ((V)(0.7)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(x_3177)))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3178 + 50D))))).S(") scale(0.02)").End()))), spillG_1891);
PushC(GetC(fx_1905, "spills", ref _ic3189[850]), ref _mc3190[347], Lit(ref _sh[125], _ln[125], e_3179, pd_3180, ((V)(x_3177)), ((V)((y0_3178 + 50D))), ((V)((0.12 + (ToNum(i_3175) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_840, "forEach", ref _mc2860[351], Fn((V _arrowThis3198, int _argc3191, V fr_3197, V _a3194, V _a3195, V _a3196, V[] _rest3192) => {
MC[] _mc3200 = _mc;
IC[] _ic3199 = _ic;
SetC(fr_3197, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[126], _ln[126], ((V)(50D)), ((V)(10D)), ((V)("#8fd6ff")), ((V)(0.75)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3197, "x", ref _ic3199[851])).S(" ").V((Truthy(GetC(fr_3197, "in", ref _ic3199[853])) ? ((V)((-99D))) : Add(GetC(fr_3197, "y", ref _ic3199[852]), ((V)(2D))))).S(") scale(0.02)").End())))), ref _ic3199[854]);
InvokeC(scB_768, "insertBefore", ref _mc3200[350], GetC(fr_3197, "pud", ref _ic3199[855]), waterW_1882);
SetC(fr_3197, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3197, "x", ref _ic3199[856])).S(" ").N((ToNum(GetC(fr_3197, "y", ref _ic3199[857])) - 40D)).S(")").End()))), scF_776), ref _ic3199[858]);
return default;
}, 1, "", true));
U0_1950 = 0.04;
F0_1951 = ((CV_1920 >= 1D) ? 0.72 : 0.66);
F1_1952 = (F0_1951 + ((CV_1920 >= 1D) ? 0.26 : 0.24));
CR0_1953 = U0_1950;
CR1_1954 = F1_1952;
CBR_1955 = (F0_1951 - 0.12);
CH_1956 = (CR1_1954 + ((CV_1920 >= 1D) ? (0.12 + (0.08 * km_1914)) : 0.1));
CD_1957 = (CH_1956 + ((CV_1920 >= 1D) ? 0.55 : 0.5));
CTOP_1958 = (-30D);
cvId_1959 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1926, V.Undef)) * 1000000D))).End()));
cvG_1960 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[128], _ln[128], ((V)("display:none"))), scF_776);
lensG_1961 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_776);
SetC(cvG_1960, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1959).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient></defs>").End())), ref _ic2833[859]);
plG_1962 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1960);
cvBody_1963 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1959).S("g)").End()))), plG_1962);
cvLight_1964 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("#a6e3ff")), ((V)(0.35))), plG_1962);
cvFoam_1965 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), plG_1962);
cvEdge_1966 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("none")), WO_1911, ((V)(3D)), ((V)("round"))), plG_1962);
SH_1967 = Add(H_752, ((V)(200D)));
fallG_1968 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1960);
sheet_1969 = Fn((V _arrowThis3208, int _argc3201, V y_3207, V _a3204, V _a3205, V _a3206, V[] _rest3202) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[133], _ln[133], ((V)((-40D))), y_3207, Add(W_751, ((V)(80D))), SH_1967, ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1959).S("g)").End())), ((V)(0D))), fallG_1968);
}, 1, "", true);
shB_1970 = Call(sheet_1969, V.Undef, ((V)((-ToNum(SH_1967)))));
shT_1971 = Call(sheet_1969, V.Undef, ((V)(0D)));
stB_1972 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[134], _ln[134], ((V)(0D))), fallG_1968);
stT_1973 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)(0D))), fallG_1968);
cvIn_1974 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1960);
caus_1975 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[860]), V.Undef, ((V)(((CV_1920 > 0D) ? 7D : 0D))))).V, "map", ref _mc2860[352], Fn((V _arrowThis3215, int _argc3209, V _a3211, V _a3212, V _a3213, V _a3214, V[] _rest3210) => {
return Lit(ref _sh[137], _ln[137], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[136], _ln[136], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1926, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1926, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0D))), cvIn_1974), ((V)((ToNum(Call(Rq_1926, V.Undef)) * ToNum(W_751)))), ((V)((30D + (ToNum(Call(Rq_1926, V.Undef)) * (ToNum(H_752) - 60D))))), ((V)(((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1976 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[861]), V.Undef, ((V)(((CV_1920 > 0D) ? 16D : 0D))))).V, "map", ref _mc2860[353], Fn((V _arrowThis3222, int _argc3216, V _a3218, V _a3219, V _a3220, V _a3221, V[] _rest3217) => {
return Lit(ref _sh[139], _ln[139], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[138], _ln[138], ((V)(Round((2.5 + (ToNum(Call(Rq_1926, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6)), ((V)(0D))), cvIn_1974), ((V)((ToNum(Call(Rq_1926, V.Undef)) * ToNum(W_751)))), ((V)((ToNum(H_752) * (0.3 + (ToNum(Call(Rq_1926, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1926, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1926, V.Undef)) * 6D))));
}, 0, "", true));
strk_1977 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[862]), V.Undef, ((V)(((CV_1920 > 0D) ? 6D : 0D))))).V, "map", ref _mc2860[354], Fn((V _arrowThis3229, int _argc3223, V _a3225, V _a3226, V _a3227, V _a3228, V[] _rest3224) => {
return Lit(ref _sh[141], _ln[141], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], ((V)("M0 0q12 50 0 100")), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0D))), cvIn_1974), ((V)((ToNum(Call(Rq_1926, V.Undef)) * ToNum(W_751)))), ((V)((ToNum(H_752) * ToNum(Call(Rq_1926, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1926, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1978 = 7D;
blg_1979 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[863]), V.Undef, ((V)(nB_1978)))).V, "map", ref _mc2860[355], Fn((V _arrowThis3238, int _argc3230, V __3236, V i_3237, V _a3234, V _a3235, V[] _rest3231) => {
return Lit(ref _sh[142], _ln[142], ((V)((ToNum(Add(Add(i_3237, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 0.3))))) / nB_1978))), ((V)(((0.56 + (ToNum(Call(Rq_1926, V.Undef)) * 0.12)) / nB_1978))), ((V)((28D + (ToNum(Call(Rq_1926, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1980 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[864]), V.Undef, ((V)(3D)))).V, "map", ref _mc2860[356], Fn((V _arrowThis3248, int _argc3239, V __3245, V i_3246, V a_3247, V _a3244, V[] _rest3240) => {
return Lit(ref _sh[143], _ln[143], ((V)((ToNum(Add(Add(i_3246, ((V)(0.3))), ((V)((ToNum(Call(Rq_1926, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3247))))), ((V)((11D + (ToNum(Call(Rq_1926, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1926, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1981 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[865]), V.Undef, ((V)(9D)))).V, "map", ref _mc2860[357], Fn((V _arrowThis3257, int _argc3249, V __3255, V i_3256, V _a3253, V _a3254, V[] _rest3250) => {
return Lit(ref _sh[144], _ln[144], ((V)((ToNum(Add(Add(i_3256, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1926, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1926, V.Undef)) * 9D)))));
}, 2, "", true));
if ((CV_1920 > 0D)) {
V bt_3258 = default;
V tp_3259 = default;
V wd_3260 = default;
double N_3261 = 0;
V pl_3262 = default;
V strip_3263 = default;
bt_3258 = Arr();
tp_3259 = Arr();
wd_3260 = Add(W_751, ((V)(80D)));
N_3261 = 172D;
{
double i_3264 = 0;
i_3264 = 0D;
while (true) {
if (!((i_3264 <= N_3261))) break;
double u_3266 = 0;
double x_3267 = 0;
double b_3268 = 0;
double f_3269 = 0;
double hu_3270 = 0;
u_3266 = (i_3264 / N_3261);
x_3267 = ((-40D) + (ToNum(wd_3260) * u_3266));
b_3268 = 0D;
f_3269 = 0D;
hu_3270 = 0D;
{
foreach (V _k3271 in new JsIter(blg_1979)) {
V q_3272 = default;
q_3272 = _k3271;
double d_3273 = 0;
d_3273 = ((u_3266 - ToNum(GetC(q_3272, "u", ref _ic2833[866]))) / ToNum(GetC(q_3272, "r", ref _ic2833[867])));
if (((d_3273 * d_3273) < 1D)) {
b_3268 = Max(b_3268, (ToNum(GetC(q_3272, "A", ref _ic2833[868])) * System.Math.Sqrt((1D - (d_3273 * d_3273)))));
}
}
}
{
foreach (V _k3274 in new JsIter(fng_1980)) {
V q_3275 = default;
q_3275 = _k3274;
double d_3276 = 0;
d_3276 = (((u_3266 - ToNum(GetC(q_3275, "u", ref _ic2833[869]))) * ToNum(wd_3260)) / ToNum(GetC(q_3275, "w", ref _ic2833[870])));
if (((d_3276 * d_3276) < 1D)) {
f_3269 = Max(f_3269, ((ToNum(GetC(q_3275, "L", ref _ic2833[871])) - ToNum(GetC(q_3275, "w", ref _ic2833[872]))) + (ToNum(GetC(q_3275, "w", ref _ic2833[873])) * System.Math.Sqrt((1D - (d_3276 * d_3276))))));
}
}
}
{
foreach (V _k3277 in new JsIter(hmp_1981)) {
V q_3278 = default;
q_3278 = _k3277;
double d_3279 = 0;
d_3279 = ((u_3266 - ToNum(GetC(q_3278, "u", ref _ic2833[874]))) / ToNum(GetC(q_3278, "r", ref _ic2833[875])));
if (((d_3279 * d_3279) < 1D)) {
hu_3270 = Max(hu_3270, (ToNum(GetC(q_3278, "A", ref _ic2833[876])) * System.Math.Sqrt((1D - (d_3279 * d_3279)))));
}
}
}
PushC(bt_3258, ref _mc2860[358], Arr(((V)(x_3267)), ((V)((Max(b_3268, f_3269) + (3D * FdLibm.Sin((u_3266 * 23D))))))));
PushC(tp_3259, ref _mc2860[359], Arr(((V)(x_3267)), ((V)(((-hu_3270) + (3D * FdLibm.Sin((u_3266 * 17D))))))));
i_3264++;
}
}
pl_3262 = Fn((V _arrowThis3288, int _argc3280, V a_3286, V dy_3287, V _a3284, V _a3285, V[] _rest3281) => {
MC[] _mc3298 = _mc;
return InvokeC(InvokeC(a_3286, "map", ref _mc3298[360], Fn((V _arrowThis3297, int _argc3289, V p_3295, V i_3296, V _a3293, V _a3294, V[] _rest3290) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_3296) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_3295, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_3295, 1), dy_3287))).End()));
}, 2, "", true)), "join", ref _mc3298[361], ((V)("")));
}, 2, "", true);
strip_3263 = Fn((V _arrowThis3310, int _argc3299, V g_3305, V a_3306, V y_3307, V col_3308, V[] _rest3300) => {
IC[] _ic3311 = _ic;
V dy_3309 = default;
dy_3309 = (_argc3299 > 4 ? _rest3300[0] : V.Undef);
SetC(g_3305, "innerHTML", ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pl_3262, V.Undef, a_3306, ((V)(0D)))).S("L").V(Add(W_751, ((V)(40D)))).S(" ").V(y_3307).S("L-40 ").V(y_3307).S("Z\" fill=\"").V(col_3308).S("\"/><path d=\"").V(Call(pl_3262, V.Undef, a_3306, dy_3309)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.7\"/><path d=\"").V(Call(pl_3262, V.Undef, a_3306, ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V(WO_1911).S("\" stroke-width=\"3\" stroke-linejoin=\"round\"/>").End())), ref _ic3311[877]);
return default;
}, 5, "", true);
Call(strip_3263, V.Undef, stB_1972, bt_3258, ((V)((-8D))), ((V)("#2479d6")), ((V)((-9D))));
Call(strip_3263, V.Undef, stT_1973, tp_3259, ((V)(8D)), ((V)("#62c6f8")), ((V)(9D)));
}
fdr_1982 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[879]), V.Undef, ((V)(((CV_1920 >= 1D) ? 14D : ((CV_1920 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2860[363], Fn((V _arrowThis3318, int _argc3312, V _a3314, V _a3315, V _a3316, V _a3317, V[] _rest3313) => {
MC[] _mc3321 = _mc;
IC[] _ic3322 = _ic;
V g_3319 = default;
double r_3320 = 0;
g_3319 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[145], _ln[145], ((V)("display:none"))), cvG_1960);
r_3320 = (5D + (ToNum(Call(Rq_1926, V.Undef)) * 9D));
InvokeC(cvG_1960, "insertBefore", ref _mc3321[362], g_3319, plG_1962);
SetC(g_3319, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3320)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3320 * 1.25))))).S("\" fill=\"").V(WB_1912).S("\" stroke=\"").V(WO_1911).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3320 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3320) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3320) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3322[878]);
return Lit(ref _sh[146], _ln[146], g_3319, ((V)(((CV_1920 >= 1D) ? (20D + (ToNum(Call(Rq_1926, V.Undef)) * (ToNum(W_751) - 40D))) : (PX_1866 + (((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 0.6) * ToNum(W_751)))))), ((V)(((F0_1951 - 0.14) + (ToNum(Call(Rq_1926, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1926, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1983 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[880]), V.Undef, ((V)(((CV_1920 >= 1D) ? 26D : ((CV_1920 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2860[364], Fn((V _arrowThis3329, int _argc3323, V _a3325, V _a3326, V _a3327, V _a3328, V[] _rest3324) => {
return Lit(ref _sh[148], _ln[148], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[147], _ln[147], ((V)(Round((3D + (ToNum(Call(Rq_1926, V.Undef)) * 6D))))), WB_1912, WO_1911, ((V)(2D)), ((V)(0D))), cvG_1960), ((V)(0D)));
}, 0, "", true));
nL_1984 = ((CV_1920 >= 1D) ? Round((6D + (4D * km_1914))) : ((CV_1920 > 0D) ? 4D : (Truthy(LENS_1921) ? 11D : 0D)));
eTop_1985 = Fn((V _arrowThis3337, int _argc3330, V y0_3336, V _a3333, V _a3334, V _a3335, V[] _rest3331) => {
return ((V)((CH_1956 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3336) - CTOP_1958) / (ToNum(Add(H_752, ((V)(110D)))) - CTOP_1958)))), ((V)(0D)), ((V)(1D))))) * (CD_1957 - CH_1956)))));
}, 1, "", true);
lens_1986 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2833[882]), V.Undef, ((V)(nL_1984)))).V, "map", ref _mc2860[366], Fn((V _arrowThis3346, int _argc3338, V __3344, V i_3345, V _a3342, V _a3343, V[] _rest3339) => {
MC[] _mc3352 = _mc;
IC[] _ic3353 = _ic;
double r_3347 = 0;
V g_3348 = default;
double y0_3349 = 0;
V c_3350 = default;
V tr_3351 = default;
r_3347 = (Truthy(LENS_1921) ? (15D + (ToNum(Call(Rq_1926, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1926, V.Undef)) * 12D)));
g_3348 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[149], _ln[149], ((V)(0D))), lensG_1961);
y0_3349 = ((CV_1920 >= 1D) ? (16D + (ToNum(Call(Rq_1926, V.Undef)) * (ToNum(H_752) - 66D))) : ((CV_1920 > 0D) ? ((ToNum(H_752) * 0.22) + ((ToNum(Call(Rq_1926, V.Undef)) * ToNum(H_752)) * 0.5)) : ((ToNum(H_752) * 0.1) + (ToNum(Call(Rq_1926, V.Undef)) * ((ToNum(H_752) * 0.8) - 50D)))));
c_3350 = Call(r2_20, V.Undef, ((V)((r_3347 * 0.35))));
tr_3351 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[150], _ln[150], ((V)(JsStrBuf.Begin().S("M").N((-ToNum(c_3350))).S(" -90A").V(c_3350).S(" ").V(c_3350).S(" 0 0 1 ").V(c_3350).S(" -90V0A").V(c_3350).S(" ").V(c_3350).S(" 0 0 1 ").N((-ToNum(c_3350))).S(" 0Z").End())), ((V)("#e6f6ff")), ((V)(0.5)), ((V)(0D))));
InvokeC(lensG_1961, "insertBefore", ref _mc3352[365], tr_3351, g_3348);
SetC(g_3348, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3347)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3347 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3347) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3347)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3347 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3347) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3347) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3347) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3347) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3347 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3347) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3353[881]);
return Lit(ref _sh[151], _ln[151], g_3348, tr_3351, ((V)(r_3347)), ((V)((((CV_1920 > 0D) && (CV_1920 < 1D)) ? (PX_1866 + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1926, V.Undef)) * (ToNum(W_751) - 60D)))))), ((V)(y0_3349)), ((CV_1920 >= 1D) ? Call(eTop_1985, V.Undef, ((V)(y0_3349))) : ((V)(((CV_1920 > 0D) ? ((CH_1956 + 0.06) + (ToNum(Call(Rq_1926, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1926, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1926, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1926, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1926, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1926, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1987 = 0D;
cvHit_1988 = 0D;
cvFell_1989 = 0D;
cvIO_1990 = 0D;
cvB_1991 = Lit(ref _sh[152], _ln[152], ((V)(PX_1866)), ((V)(WY_1872)), ((V)(150D)), ((V)(WY_1872)));
shakeOff_1994 = Fn((V _arrowThis3363, int _argc3354, V fr_3360, V q_3361, V E_3362, V _a3359, V[] _rest3355) => {
IC[] _ic3366 = _ic;
double s_3364 = 0;
double dec_3365 = 0;
s_3364 = (ToNum(q_3361) / 0.55);
dec_3365 = (1D - s_3364);
SetC(E_3362, "spin", Add((GetC(E_3362, "spin", ref _ic3366[883]) is var _t3367 && Truthy(_t3367) ? _t3367 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3361) * ToNum(TAU_22)) * 6.5))) * dec_3365)))), ref _ic3366[884]);
SetC(E_3362, "sq", Add((GetC(E_3362, "sq", ref _ic3366[885]) is var _t3368 && Truthy(_t3368) ? _t3368 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3361) * ToNum(TAU_22)) * 13D))) * dec_3365)))), ref _ic3366[886]);
SetC(E_3362, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3361) * ToNum(TAU_22)) * 6.5))))), ref _ic3366[887]);
SetC(E_3362, "earR", ((V)((-ToNum(GetC(E_3362, "earL", ref _ic3366[888]))))), ref _ic3366[889]);
SetC(E_3362, "close", ((V)(1D)), ref _ic3366[890]);
SetC(E_3362, "open", ((V)(0.3)), ref _ic3366[891]);
SetC(fr_3360, "flT", ((V)((ToNum((GetC(fr_3360, "flT", ref _ic3366[892]) is var _t3369 && Truthy(_t3369) ? _t3369 : ((V)(0D)))) - (1D / 60D)))), ref _ic3366[893]);
if ((LeN(GetC(fr_3360, "flT", ref _ic3366[894]), 0D) && (s_3364 < 0.85))) {
double dir_3370 = 0;
SetC(fr_3360, "flT", ((V)(0.03)), ref _ic3366[895]);
dir_3370 = (LtN(Call(Rq_1926, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1936, V.Undef, Add(Add(GetC(fr_3360, "x", ref _ic3366[896]), (GetC(fr_3360, "dx", ref _ic3366[897]) is var _t3371 && Truthy(_t3371) ? _t3371 : ((V)(0D)))), ((V)((dir_3370 * 16D)))), ((V)(((Truthy(GetC(fr_3360, "in", ref _ic3366[899])) ? (WY_1872 - 24D) : (ToNum(GetC(fr_3360, "y", ref _ic3366[898])) - 44D)) + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3370 * (120D + (ToNum(Call(Rq_1926, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1926, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1926, V.Undef)) * 3D)))), (Truthy(GetC(fr_3360, "in", ref _ic3366[901])) ? ((V)((WY_1872 + 4D))) : Add(GetC(fr_3360, "y", ref _ic3366[900]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1995 = Fn((V _arrowThis3382, int _argc3372, V fr_3378, V q_3379, V E_3380, V i_3381, V[] _rest3373) => {
IC[] _ic3385 = _ic;
double hp_3383 = 0;
double dn_3384 = 0;
hp_3383 = (Truthy(GetC(fr_3378, "in", ref _ic3385[902])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3379) * ToNum(TAU_22)) / 0.5))), i_3381)))));
dn_3384 = (Truthy(GetC(fr_3378, "in", ref _ic3385[903])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3379) * ToNum(TAU_22)) / 0.5))), i_3381))))));
Object_assign(E_3380, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3383))), ((V)((((-0.12) * hp_3383) + (0.13 * dn_3384)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3379) * 9D))), i_3381)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3379) * 14D))), i_3381))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3379) * 14D))), i_3381))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1873 - ToNum(GetC(fr_3378, "x", ref _ic3385[904]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1996 = Arr(scB_768, scF_776);
DROP_1997 = (41D * ((Round(ToNum(v_1863)) >= 100D) ? 0.7 : ((Round(ToNum(v_1863)) >= 90D) ? 0.3 : 0D)));
lvlY_1998 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3386, int _argc3387, V dt_3393, V t_3394, V _a3391, V _a3392, V[] _rest3388) => {
MC[] _mc3402 = _mc;
IC[] _ic3408 = _ic;
double ts_3395 = 0;
V meY_3396 = default;
if (_self3386.IsNullish) _self3386 = GlobalV;
if (Truthy((((DROP_1997 > 0D) ? V.True : V.False) is var _t3397 && !Truthy(_t3397) ? _t3397 : hit_1910))) {
double w_3398 = 0;
V a_3399 = default;
V y_3400 = default;
w_3398 = (((ToNum(t_3394) - ToNum(hitAt_1901)) / 1000D) - HSTOP_1915);
a_3399 = Call(cl_18, V.Undef, ((V)(((w_3398 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3400 = Call(r2_20, V.Undef, ((V)(((DROP_1997 * (1D - Pow((1D - ToNum(a_3399)), 3D))) + (GeN(a_3399, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3398 - 0.58)) * 3D))) * FdLibm.Sin(((w_3398 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3400, lvlY_1998)) {
V tr_3401 = default;
lvlY_1998 = y_3400;
tr_3401 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3400).S(")").End()));
InvokeC(water_1877, "setAttribute", ref _mc3402[367], ((V)("transform")), tr_3401);
InvokeC(waterF_1887, "setAttribute", ref _mc3402[368], ((V)("transform")), tr_3401);
InvokeC(ringG_1888, "setAttribute", ref _mc3402[369], ((V)("transform")), tr_3401);
InvokeC(duckG_1880, "setAttribute", ref _mc3402[370], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1866 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1872 + 2D))), y_3400))).S(")").End())));
InvokeC(ballG_1881, "setAttribute", ref _mc3402[371], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1866 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1872 + 2D))), y_3400))).S(")").End())));
}
}
ts_3395 = ((ToNum(t_3394) - ToNum(T0p_1898)) / 1000D);
InvokeC(pre_1908, "update", ref _mc3402[372], t_3394, dt_3393, hit_1910);
if (Truthy(BIGs_1909)) {
InvokeC(BIGs_1909, "frame", ref _mc3402[373], t_3394, dt_3393);
}
if (!(Truthy(hit_1910))) {
V u_3403 = default;
V y_3404 = default;
u_3403 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3394) - ToNum(fallAt_1900)) / (ToNum(hitAt_1901) - ToNum(fallAt_1900))))), ((V)(0D)), ((V)(1D)));
y_3404 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1872 + 48D))), ((V)((ToNum(u_3403) * ToNum(u_3403)))));
InvokeC(me_833, "set", ref _mc3402[374], Call(lerp_19, V.Undef, ((V)(FX0_1902)), ((V)(LX_1873)), u_3403), y_3404, ((V)(128D)));
InvokeC(me_833, "rot", ref _mc3402[375], ((V)(((4D * FdLibm.Sin((ts_3395 * 9D))) + (Truthy(BIG_1896) ? (16D * (1D - ToNum(u_3403))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_833, "pose", ref _mc3402[376], NewObj(6).Spread(Call(HUP_844, V.Undef, ((V)(ts_3395)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1894 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1894 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3395 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3395 * 19D))))))).V);
InvokeC(me_833, "hide", ref _mc3402[377], (Lt(t_3394, fallAt_1900) ? V.True : V.False));
if (Ge(t_3394, hitAt_1901)) {
hit_1910 = (true ? V.True : V.False);
InvokeC(pre_1908, "commit", ref _mc3402[378]);
Call(boom_2001, V.Undef, t_3394);
if (Truthy(BIGs_1909)) {
InvokeC(BIGs_1909, "afterBoom", ref _mc3402[379]);
}
}
} else {
double u_3405 = 0;
u_3405 = ((ToNum(t_3394) - ToNum(hitAt_1901)) / 1000D);
InvokeC(me_833, "rot", ref _mc3402[380], ((V)(0D)));
InvokeC(GetI(rings_1889, 0), "setAttribute", ref _mc3402[381], ((V)("opacity")), ((V)(((u_3405 < POP_1925) ? 0D : 0.85))));
if ((u_3405 < HSTOP_1915)) {
InvokeC(me_833, "hide", ref _mc3402[382], (false ? V.True : V.False));
InvokeC(me_833, "set", ref _mc3402[383], ((V)(LX_1873)), ((V)((WY_1872 + 30D))), ((V)(128D)));
InvokeC(me_833, "pose", ref _mc3402[384], Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3405 < POP_1925)) {
InvokeC(me_833, "hide", ref _mc3402[385], (true ? V.True : V.False));
} else {
double q_3406 = 0;
V E_3407 = default;
q_3406 = (u_3405 - POP_1925);
E_3407 = Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(1D)));
InvokeC(me_833, "hide", ref _mc3402[386], (false ? V.True : V.False));
InvokeC(me_833, "set", ref _mc3402[387], ((V)(LX_1873)), ((V)((((WY_1872 + 36D) + (FdLibm.Sin((u_3405 * 3D)) * 2D)) + ((q_3406 < 0.22) ? ((0.22 - q_3406) * 60D) : 0D)))), ((V)(128D)));
if ((q_3406 < 0.22)) {
Object_assign(E_3407, Lit(ref _sh[156], _ln[156], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3406 < 0.34)) {
Object_assign(E_3407, Lit(ref _sh[157], _ln[157], ((V)(((0.2 * (0.34 - q_3406)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3406 < 0.89)) {
Call(shakeOff_1994, V.Undef, (GetC(me_833, "fr", ref _ic3408[905]) is var _t3409 && Truthy(_t3409) ? _t3409 : SetC(me_833, "fr", Lit(ref _sh[158], _ln[158], ((V)(LX_1873)), ((V)(1D))), ref _ic3408[906])), ((V)((q_3406 - 0.34))), E_3407);
} else {
Call(laugh_1995, V.Undef, Lit(ref _sh[159], _ln[159], ((V)((LX_1873 - 1D))), ((V)(1D))), ((V)((q_3406 - 0.89))), E_3407, ((V)(0D)));
}
}
}
InvokeC(me_833, "pose", ref _mc3402[388], E_3407);
}
}
}
if (Truthy(hit_1910)) {
double u_3410 = 0;
V wy_3411 = default;
V sh_3412 = default;
double sx_3413 = 0;
double sy_3414 = 0;
u_3410 = ((ToNum(t_3394) - ToNum(hitAt_1901)) / 1000D);
Call(splashUpd_1949, V.Undef, ((V)(u_3410)), dt_3393);
InvokeC(GetC(fx_1905, "sheets", ref _ic3408[910]), "forEach", ref _mc3402[391], Fn((V _arrowThis3422, int _argc3415, V q_3421, V _a3418, V _a3419, V _a3420, V[] _rest3416) => {
MC[] _mc3426 = _mc;
IC[] _ic3425 = _ic;
V w_3423 = default;
V fade_3424 = default;
w_3423 = Call(cl_18, V.Undef, ((V)(((u_3410 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3424 = Call(cl_18, V.Undef, ((V)((1D - ((u_3410 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3421, "e", ref _ic3425[908]), "setAttribute", ref _mc3426[389], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3421, "len", ref _ic3425[907])) * ToNum(w_3423)))))).S(" 999").End())));
InvokeC(GetC(q_3421, "e", ref _ic3425[909]), "setAttribute", ref _mc3426[390], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3424))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1905, "spills", ref _ic3408[919]), "forEach", ref _mc3402[393], Fn((V _arrowThis3434, int _argc3427, V q_3433, V _a3430, V _a3431, V _a3432, V[] _rest3428) => {
MC[] _mc3438 = _mc;
IC[] _ic3437 = _ic;
V w_3435 = default;
V fade_3436 = default;
w_3435 = Call(cl_18, V.Undef, ((V)(((u_3410 - ToNum(GetC(q_3433, "dl", ref _ic3437[911]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3436 = Call(cl_18, V.Undef, ((V)((1D - ((u_3410 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
Call(at_1907, V.Undef, GetC(q_3433, "e", ref _ic3437[912]), GetC(q_3433, "x", ref _ic3437[913]), ((V)((ToNum(GetC(q_3433, "y", ref _ic3437[914])) - 50D))), ((V)(1D)), ((V)(Max(0.01, ToNum(w_3435)))));
InvokeC(GetC(q_3433, "e", ref _ic3437[915]), "setAttribute", ref _mc3438[392], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3436))))));
Call(at_1907, V.Undef, GetC(q_3433, "pd", ref _ic3437[916]), GetC(q_3433, "x", ref _ic3437[917]), GetC(q_3433, "y", ref _ic3437[918]), ((V)(((4D + ((26D * ToNum(w_3435)) * ToNum(Add(((V)(0.5)), k_1862)))) / 40D))), ((V)(((1D + ((5D * ToNum(w_3435)) * ToNum(Add(((V)(0.5)), k_1862)))) / 8D))));
return default;
}, 1, "", true));
if (GtN(k_1862, 0.45)) {
V fw_3439 = default;
double fe_3440 = 0;
fw_3439 = Call(cl_18, V.Undef, ((V)(((u_3410 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3440 = (1D - Pow((1D - ToNum(fw_3439)), 3D));
Call(at_1907, V.Undef, flood_1883, ((V)(PX_1866)), ((V)(((PY_1867 + (3D * TB_1870)) + 16D))), ((V)((((RX_1868 + 10D) + ((120D + (320D * (ToNum(k_1862) - 0.45))) * fe_3440)) / 440D))), ((V)((((RY_1869 * 0.8) + ((14D + (40D * (ToNum(k_1862) - 0.45))) * fe_3440)) / 64D))));
InvokeC(flood_1883, "setAttribute", ref _mc3402[394], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3439) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3410 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1862, 0.5) && (u_3410 > 0.55)) && (u_3410 < 2.2))) {
SetC(st_845, "rainT", ((V)((ToNum((GetC(st_845, "rainT", ref _ic3408[920]) is var _t3441 && Truthy(_t3441) ? _t3441 : ((V)(0D)))) - ToNum(dt_3393)))), ref _ic3408[921]);
if (LeN(GetC(st_845, "rainT", ref _ic3408[922]), 0D)) {
SetC(st_845, "rainT", ((V)(0.03)), ref _ic3408[923]);
Invoke(ctx_748, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3408[924]), "random", ref _mc3402[395])) * ToNum(W_751)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1862)))))), Lit(ref _sh[160], _ln[160], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1862)));
}
}
wy_3411 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3410 * 12D)) * ToNum(k_1862)) * 5D) * FdLibm.Exp(((-u_3410) * 1.6))) + ((Max(0D, (ToNum(k_1862) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3410 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1877, "setAttribute", ref _mc3402[396], ((V)("transform")), wy_3411);
InvokeC(waterF_1887, "setAttribute", ref _mc3402[397], ((V)("transform")), wy_3411);
InvokeC(Arr(duckG_1880, ballG_1881), "forEach", ref _mc3402[399], Fn((V _arrowThis3450, int _argc3442, V g_3448, V i_3449, V _a3446, V _a3447, V[] _rest3443) => {
MC[] _mc3453 = _mc;
double bx_3451 = 0;
double by_3452 = 0;
bx_3451 = ((((Truthy(i_3449) ? 1D : (-1D)) * 18D) * ToNum(k_1862)) * Min(1D, (u_3410 * 3D)));
by_3452 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3410 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1862)))) * (GtN(k_1862, 0.4) ? 1D : 0.3));
InvokeC(g_3448, "setAttribute", ref _mc3453[398], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3449) ? (PX_1866 + 122D) : (PX_1866 - 112D)) + bx_3451))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1872 + 2D) + by_3452))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3452 * (Truthy(i_3449) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3412 = Add(((u_3410 < HSTOP_1915) ? GetC(st_845, "shake", ref _ic3408[925]) : ((V)((ToNum(GetC(st_845, "shake", ref _ic3408[926])) * FdLibm.Exp(((-(u_3410 - HSTOP_1915)) * 5D)))))), ((V)((((CV_1920 > 0D) && ((u_3410 - HSTOP_1915) > CR1_1954)) ? (((CV_1920 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3410 - HSTOP_1915) - CR1_1954)) * 8D))) : 0D))));
sx_3413 = ((ToNum(InvokeC(GV("Math", ref _ic3408[927]), "random", ref _mc3402[400])) - 0.5) * ToNum(sh_3412));
sy_3414 = ((ToNum(InvokeC(GV("Math", ref _ic3408[928]), "random", ref _mc3402[401])) - 0.5) * ToNum(sh_3412));
InvokeC(shakeG_1996, "forEach", ref _mc3402[403], Fn((V _arrowThis3461, int _argc3454, V g_3460, V _a3457, V _a3458, V _a3459, V[] _rest3455) => {
MC[] _mc3462 = _mc;
return InvokeC(g_3460, "setAttribute", ref _mc3462[402], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3413)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3414)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_748, "crl", ref _ic3408[929]), "style", ref _ic3408[930]), "transform", ((V)((GtN(sh_3412, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3413 / ToNum(W_751)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3414 / ToNum(H_752)) * 100D))))).S("%)").End() : ""))), ref _ic3408[931]);
}
meY_3396 = (!(Truthy(hit_1910)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1872 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3394) - ToNum(fallAt_1900)) / (ToNum(hitAt_1901) - ToNum(fallAt_1900))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1872)));
InvokeC(friends_840, "forEach", ref _mc3402[413], Fn((V _arrowThis3471, int _argc3463, V fr_3469, V i_3470, V _a3467, V _a3468, V[] _rest3464) => {
MC[] _mc3500 = _mc;
IC[] _ic3482 = _ic;
V c_3472 = default;
V sd_3473 = default;
double ph_3474 = 0;
V wetK_3475 = default;
V E_3476 = default;
V dx_3477 = default;
V dy_3478 = default;
V rot_3479 = default;
double u_3480 = 0;
double qh_3481 = 0;
c_3472 = GetC(fr_3469, "c", ref _ic3482[932]);
sd_3473 = GetC(fr_3469, "side", ref _ic3482[933]);
ph_3474 = (ToNum(i_3470) * 1.7);
wetK_3475 = (GetC(fr_3469, "in", ref _ic3482[934]) is var _t3483 && Truthy(_t3483) ? _t3483 : (GeN(k_1862, 0.3) ? V.True : V.False));
E_3476 = V.Undef;
dx_3477 = ((V)(0D));
dy_3478 = ((V)(0D));
rot_3479 = ((V)(0D));
u_3480 = (Truthy((hit_1910 is var _t3484 && !Truthy(_t3484) ? _t3484 : (IsFiniteV(GetC(fr_3469, "hitAt", ref _ic3482[936])) ? V.True : V.False))) ? ((ToNum(t_3394) - ToNum(GetC(fr_3469, "hitAt", ref _ic3482[935]))) / 1000D) : (-1D));
qh_3481 = (Truthy(hit_1910) ? ((ToNum(t_3394) - ToNum(hitAt_1901)) / 1000D) : (-1D));
if (((!(Truthy(hit_1910)) || (u_3480 < 0D)) || !(Truthy(GetC(fr_3469, "wetOn", ref _ic3482[937]))))) {
if (Truthy((hit_1910 is var _t3485 && !Truthy(_t3485) ? _t3485 : (!(Truthy(wetK_3475)) ? V.True : V.False)))) {
Call(laugh_1995, V.Undef, fr_3469, ((V)(qh_3481)), (E_3476 = NewObj(0).V), i_3470);
if ((qh_3481 < POP_1925)) {
Object_assign(E_3476, Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1873 - ToNum(GetC(fr_3469, "x", ref _ic3482[938]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3486 = default;
double hp_3487 = 0;
V lu_3488 = default;
brace_3486 = (Truthy(wetK_3475) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1910) ? (((CV_1920 >= 1D) && !(Truthy(GetC(fr_3469, "in", ref _ic3482[940])))) ? ((((ToNum(t_3394) - ToNum(hitAt_1901)) / 1000D) - HSTOP_1915) - CBR_1955) : (0.3 + ((ToNum(t_3394) - ToNum(GetC(fr_3469, "hitAt", ref _ic3482[939]))) / 1000D))) : (((CV_1920 >= 1D) && !(Truthy(GetC(fr_3469, "in", ref _ic3482[941])))) ? (-1D) : (((ToNum(t_3394) - ToNum(hitAt_1901)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3487 = Max(0D, FdLibm.Sin(((ts_3395 * 10D) + ph_3474)));
lu_3488 = (Truthy(((hit_1910 is var _t3489 && !Truthy(_t3489) ? _t3489 : ((CV_1920 > 0D) ? V.True : V.False)) is var _t3490 && !Truthy(_t3490) ? _t3490 : (!(Truthy(GetC(fr_3469, "in", ref _ic3482[942]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3394) - ToNum(hitAt_1901)) / 1000D) - HSTOP_1915) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3476 = Lit(ref _sh[162], _ln[162], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1873 - ToNum(GetC(fr_3469, "x", ref _ic3482[943]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1866 - ToNum(GetC(fr_3469, "x", ref _ic3482[944]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3488), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3396) - (ToNum(GetC(fr_3469, "y", ref _ic3482[945])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3488)) * (1D - ToNum(brace_3486))))), ((V)(((1D - ToNum(brace_3486)) * (1D - ToNum(lu_3488))))), ((V)(((1D - ToNum(brace_3486)) * (1D - ToNum(lu_3488))))), ((V)((((0.6 + (0.4 * ToNum(lu_3488))) * (1D - ToNum(brace_3486))) + (0.35 * ToNum(brace_3486))))), ((V)((0.95 * ToNum(brace_3486)))), ((V)((Truthy(GetC(fr_3469, "in", ref _ic3482[946])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3395 * 10D) + ph_3474)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3395 * 10D) + ph_3474)))))), ((V)((Truthy(GetC(fr_3469, "in", ref _ic3482[947])) ? 0D : (((9D * hp_3487) * (1D - ToNum(brace_3486))) * (1D - (0.7 * ToNum(lu_3488))))))), ((V)((((Truthy(GetC(fr_3469, "in", ref _ic3482[948])) ? (0.04 * FdLibm.Sin(((ts_3395 * 9D) + ph_3474))) : ((hp_3487 > 0.15) ? ((-0.08) * hp_3487) : ((0.12 * (0.15 - hp_3487)) / 0.15))) * (1D - ToNum(brace_3486))) + (0.2 * ToNum(brace_3486))))), ((V)((((Truthy(GetC(fr_3469, "in", ref _ic3482[949])) ? (6D * FdLibm.Sin(((ts_3395 * 7D) + ph_3474))) : 0D) * (1D - ToNum(brace_3486))) + ((9D * ToNum(sd_3473)) * ToNum(brace_3486))))));
}
} else {
if (Truthy(GetC(fr_3469, "in", ref _ic3482[950]))) {
E_3476 = Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3469, "knock", ref _ic3482[951]))) {
double F_3491 = 0;
double Hf_3492 = 0;
F_3491 = (0.55 + (0.45 * Min(1D, ToNum(k_1862))));
Hf_3492 = (80D + (220D * ToNum(k_1862)));
if ((u_3480 < F_3491)) {
double a_3493 = 0;
a_3493 = (u_3480 / F_3491);
dy_3478 = ((V)(((((-Hf_3492) * 4D) * a_3493) * (1D - a_3493))));
rot_3479 = ((V)(((16D * ToNum(sd_3473)) * FdLibm.Sin((a_3493 * System.Math.PI)))));
Object_assign(E_3476, Lit(ref _sh[164], _ln[164], ((V)(((a_3493 < 0.5) ? ((-0.24) * (1D - (2D * a_3493))) : ((-0.14) * ((2D * a_3493) - 1D))))), ((V)(((720D * a_3493) * ToNum(sd_3473)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3493 > 0.25) && (a_3493 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3480 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3480 * 30D)))))), ((V)(((a_3493 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3494 = 0;
q_3494 = (u_3480 - F_3491);
if (!(Truthy(GetC(fr_3469, "dunk", ref _ic3482[952])))) {
SetC(fr_3469, "dunk", ((V)(1D)), ref _ic3482[953]);
Call(land_1939, V.Undef, GetC(fr_3469, "x", ref _ic3482[954]), ((V)((WY_1872 + 2D))));
Call(land_1939, V.Undef, ((V)((ToNum(GetC(fr_3469, "x", ref _ic3482[955])) - 20D))), ((V)((WY_1872 + 4D))));
{
double j_3495 = 0;
j_3495 = 0D;
while (true) {
if (!((j_3495 < 10D))) break;
double a2_3497 = 0;
double sp_3498 = 0;
a2_3497 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1926, V.Undef)) - 0.5) * 2.2));
sp_3498 = (140D + (ToNum(Call(Rq_1926, V.Undef)) * 160D));
Call(spawn_1936, V.Undef, Add(GetC(fr_3469, "x", ref _ic3482[956]), ((V)((FdLibm.Cos(a2_3497) * 10D)))), ((V)((WY_1872 - 4D))), ((V)((FdLibm.Cos(a2_3497) * sp_3498))), ((V)((FdLibm.Sin(a2_3497) * sp_3498))), ((V)((2.5 + (ToNum(Call(Rq_1926, V.Undef)) * 3D)))), ((V)(((WY_1872 - 6D) + (ToNum(Call(Rq_1926, V.Undef)) * 20D)))));
j_3495++;
}
}
}
dy_3478 = ((V)(((q_3494 < 0.14) ? ((34D * q_3494) / 0.14) : (34D * Max(0D, (1D - ((q_3494 - 0.14) / 0.22)))))));
if ((q_3494 < 0.36)) {
Object_assign(E_3476, Lit(ref _sh[165], _ln[165], ((V)(((q_3494 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3494 < 0.5)) {
Object_assign(E_3476, Lit(ref _sh[166], _ln[166], ((V)(((0.15 * (0.5 - q_3494)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3494 < 1.05)) {
Call(shakeOff_1994, V.Undef, fr_3469, ((V)((q_3494 - 0.5))), E_3476);
} else {
Call(laugh_1995, V.Undef, fr_3469, ((V)((q_3494 - 1.05))), E_3476, i_3470);
}
}
}
}
} else {
if ((u_3480 < 0.12)) {
Object_assign(E_3476, Lit(ref _sh[167], _ln[167], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3473))))));
} else {
if ((u_3480 < 0.6)) {
Object_assign(E_3476, Lit(ref _sh[168], _ln[168], ((V)((0.28 * Max(0D, (1D - ((u_3480 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3473)) * (1D - ((u_3480 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3480 * 20D)))))));
} else {
if ((u_3480 < 1.15)) {
Call(shakeOff_1994, V.Undef, fr_3469, ((V)((u_3480 - 0.6))), E_3476);
} else {
Call(laugh_1995, V.Undef, fr_3469, ((V)((u_3480 - 1.15))), E_3476, i_3470);
}
}
}
}
InvokeC(GetK(rings_1889, (GetC(fr_3469, "ri", ref _ic3482[957]) is var _t3499 && Truthy(_t3499) ? _t3499 : ((V)(1D)))), "setAttribute", ref _mc3500[404], ((V)("opacity")), ((V)((LtN(dy_3478, (-12D)) ? 0D : 0.85))));
} else {
double pw_3501 = 0;
E_3476 = Lit(ref _sh[169], _ln[169], ((V)(Max(0D, (1D - (Max(0D, (u_3480 - 2D)) * 0.3))))));
if (Truthy(BIG_1896)) {
double D2_3502 = 0;
double GU_3503 = 0;
D2_3502 = (ToNum(sd_3473) * 34D);
GU_3503 = Max(1.2, (((CD_1957 - CR1_1954) + 0.06) + 0.45));
if ((u_3480 < 0.35)) {
double a_3504 = 0;
double e_3505 = 0;
a_3504 = (u_3480 / 0.35);
e_3505 = (1D - ((1D - a_3504) * (1D - a_3504)));
dx_3477 = ((V)((D2_3502 * e_3505)));
dy_3478 = ((V)(((-26D) * FdLibm.Sin((a_3504 * System.Math.PI)))));
rot_3479 = ((V)(((ToNum(sd_3473) * 86D) * e_3505)));
Object_assign(E_3476, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3480 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3480 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3480 < GU_3503)) {
double q_3506 = 0;
q_3506 = (u_3480 - 0.35);
dx_3477 = ((V)(D2_3502));
rot_3479 = ((V)((ToNum(sd_3473) * (86D + ((7D * FdLibm.Exp(((-q_3506) * 9D))) * FdLibm.Cos((q_3506 * 30D)))))));
Object_assign(E_3476, Lit(ref _sh[171], _ln[171], ((V)(((q_3506 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3506 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3506 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3506 * 3D))))), ((V)(0.05))));
} else {
if ((u_3480 < (GU_3503 + 0.35))) {
double a_3507 = 0;
double e_3508 = 0;
a_3507 = ((u_3480 - GU_3503) / 0.35);
e_3508 = ((a_3507 * a_3507) * (3D - (2D * a_3507)));
dx_3477 = ((V)(D2_3502));
rot_3479 = ((V)(((ToNum(sd_3473) * 86D) * (1D - e_3508))));
dy_3478 = ((V)(((-20D) * FdLibm.Sin((a_3507 * System.Math.PI)))));
Object_assign(E_3476, Lit(ref _sh[172], _ln[172], ((V)(0.5)), ((V)((120D + (50D * a_3507)))), ((V)((120D + (50D * a_3507)))), ((V)(((a_3507 < 0.5) ? (-0.1) : (0.12 * (1D - a_3507)))))));
} else {
if ((u_3480 < (GU_3503 + 0.9))) {
dx_3477 = ((V)(D2_3502));
Call(shakeOff_1994, V.Undef, fr_3469, ((V)(((u_3480 - GU_3503) - 0.35))), E_3476);
} else {
dx_3477 = ((V)(D2_3502));
Call(laugh_1995, V.Undef, fr_3469, ((V)(((u_3480 - GU_3503) - 0.9))), E_3476, i_3470);
if (!(Truthy(GetC(fr_3469, "said", ref _ic3482[958])))) {
SetC(fr_3469, "said", ((V)(1D)), ref _ic3482[959]);
InvokeC(BIGs_1909, "say", ref _mc3500[405], Add(GetC(fr_3469, "x", ref _ic3482[960]), ((V)(D2_3502))), ((V)((ToNum(GetC(fr_3469, "y", ref _ic3482[961])) - 150D))), ((V)((Truthy(i_3470) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3469, "knock", ref _ic3482[962]))) {
double F_3509 = 0;
double D2_3510 = 0;
F_3509 = 0.5;
D2_3510 = (ToNum(sd_3473) * (20D + (40D * ToNum(k_1862))));
if ((u_3480 < F_3509)) {
double a_3511 = 0;
a_3511 = (u_3480 / F_3509);
dx_3477 = ((V)((D2_3510 * (1D - ((1D - a_3511) * (1D - a_3511))))));
dy_3478 = ((V)(((((-(30D + (30D * ToNum(k_1862)))) * 4D) * a_3511) * (1D - a_3511))));
rot_3479 = ((V)(((ToNum(sd_3473) * 22D) * FdLibm.Sin((a_3511 * System.Math.PI)))));
Object_assign(E_3476, Lit(ref _sh[173], _ln[173], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3480 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3480 * 35D)))))), ((V)(((ToNum(sd_3473) * 260D) * a_3511))), ((V)((-0.3)))));
} else {
double q_3512 = 0;
q_3512 = (u_3480 - F_3509);
dx_3477 = ((V)(D2_3510));
if ((q_3512 < 0.45)) {
Object_assign(E_3476, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3512) * 9D))) * FdLibm.Cos((q_3512 * 30D))) + 0.04))), ((V)(((ToNum(sd_3473) * 260D) * Max(0D, (1D - (q_3512 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3512 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3512 < 1D)) {
double g_3513 = 0;
g_3513 = (q_3512 - 0.45);
Object_assign(E_3476, ((g_3513 < 0.15) ? Lit(ref _sh[175], _ln[175], ((V)((1D - (g_3513 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3513 < 0.42) ? Lit(ref _sh[176], _ln[176], ((V)((20D * FdLibm.Sin((((g_3513 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[177], _ln[177], ((V)((0.18 * (1D - ((g_3513 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3512 < 1.55)) {
Call(shakeOff_1994, V.Undef, fr_3469, ((V)((q_3512 - 1D))), E_3476);
} else {
Call(laugh_1995, V.Undef, fr_3469, ((V)((q_3512 - 1.55))), E_3476, i_3470);
}
}
}
}
} else {
double D2_3514 = 0;
D2_3514 = (ToNum(sd_3473) * (10D + (14D * ToNum(k_1862))));
if ((u_3480 < 0.1)) {
dx_3477 = ((V)((((D2_3514 * 0.4) * u_3480) / 0.1)));
Object_assign(E_3476, Lit(ref _sh[178], _ln[178], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3473))))));
} else {
if ((u_3480 < 0.6)) {
double a_3515 = 0;
a_3515 = ((u_3480 - 0.1) / 0.5);
dx_3477 = ((V)((D2_3514 * (0.4 + (0.6 * (1D - ((1D - a_3515) * (1D - a_3515))))))));
Object_assign(E_3476, Lit(ref _sh[179], _ln[179], ((V)((8D * FdLibm.Sin((Min(1D, (a_3515 * 1.6)) * System.Math.PI))))), ((V)(((a_3515 < 0.3) ? (-0.12) : (0.1 * (1D - a_3515))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3473)) * (1D - a_3515)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3480 < 1.15)) {
dx_3477 = ((V)(D2_3514));
Call(shakeOff_1994, V.Undef, fr_3469, ((V)((u_3480 - 0.6))), E_3476);
} else {
dx_3477 = ((V)(D2_3514));
Call(laugh_1995, V.Undef, fr_3469, ((V)((u_3480 - 1.15))), E_3476, i_3470);
}
}
}
}
}
pw_3501 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3480 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1862))));
Call(at_1907, V.Undef, GetC(fr_3469, "pud", ref _ic3482[963]), Add(GetC(fr_3469, "x", ref _ic3482[964]), ((V)((ToNum(dx_3477) * 0.5)))), Add(GetC(fr_3469, "y", ref _ic3482[965]), ((V)(2D))), ((V)(((8D + (34D * pw_3501)) / 50D))), ((V)(((2D + (6D * pw_3501)) / 10D))));
}
}
if (Truthy(((GetC(fr_3469, "wetOn", ref _ic3482[966]) is var _t3516 && !Truthy(_t3516) ? _t3516 : ((u_3480 >= 0D) ? V.True : V.False)) is var _t3517 && !Truthy(_t3517) ? _t3517 : ((CV_1920 < 1D) ? V.True : V.False)))) {
V w2_3518 = default;
w2_3518 = Call(cl_18, V.Undef, ((V)((u_3480 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3469, "slap", ref _ic3482[967]), "setAttribute", ref _mc3500[406], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3518))) * ((u_3480 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3469, "slap", ref _ic3482[970]), "setAttribute", ref _mc3500[407], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3469, "x", ref _ic3482[968]), dx_3477))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3469, "y", ref _ic3482[969]), dy_3478)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3518))))))).S(")").End())));
}
{
V PR_3519 = default;
PR_3519 = InvokeC(pre_1908, "friend", ref _mc3500[408], fr_3469, i_3470, t_3394, dt_3393);
if (Truthy(PR_3519)) {
V w_3520 = default;
V M_3521 = default;
w_3520 = GetC(PR_3519, "w", ref _ic3482[971]);
M_3521 = NewObj(0).V;
{
foreach (V _k3522 in ForInKeys(GetC(PR_3519, "E", ref _ic3482[972]))) {
V kk_3523 = default;
kk_3523 = _k3522;
SetK(M_3521, kk_3523, ((V)((ToNum(GetK(GetC(PR_3519, "E", ref _ic3482[973]), kk_3523)) * (1D - ToNum(w_3520))))));
}
}
{
foreach (V _k3524 in ForInKeys(E_3476)) {
V kk_3525 = default;
kk_3525 = _k3524;
SetK(M_3521, kk_3525, Add((GetK(M_3521, kk_3525) is var _t3526 && Truthy(_t3526) ? _t3526 : ((V)(0D))), ((V)((ToNum(GetK(E_3476, kk_3525)) * ToNum(w_3520))))));
}
}
E_3476 = M_3521;
dx_3477 = Call(lerp_19, V.Undef, GetC(PR_3519, "dx", ref _ic3482[974]), dx_3477, w_3520);
dy_3478 = Call(lerp_19, V.Undef, GetC(PR_3519, "dy", ref _ic3482[975]), dy_3478, w_3520);
rot_3479 = Call(lerp_19, V.Undef, GetC(PR_3519, "rot", ref _ic3482[976]), rot_3479, w_3520);
}
}
if (Truthy((BIGs_1909 is var _t3527 && !Truthy(_t3527) ? _t3527 : InvokeC(BIGs_1909, "own", ref _mc3500[409], fr_3469, t_3394)))) {
return default;
}
SetC(fr_3469, "dx", dx_3477, ref _ic3482[977]);
InvokeC(c_3472, "pose", ref _mc3500[410], E_3476);
InvokeC(c_3472, "rot", ref _mc3500[411], rot_3479, ((V)(50D)), ((V)(92D)));
InvokeC(c_3472, "set", ref _mc3500[412], Add(GetC(fr_3469, "x", ref _ic3482[978]), dx_3477), Add(GetC(fr_3469, "y", ref _ic3482[979]), dy_3478), GetC(fr_3469, "size", ref _ic3482[980]));
return default;
}, 2, "", true));
if (Truthy(((hit_1910 is var _t3528 && !Truthy(_t3528) ? _t3528 : (((ToNum(t_3394) - ToNum(hitAt_1901)) > Max(3300D, ((POP_1925 + ((CV_1920 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3529 && !Truthy(_t3529) ? _t3529 : (!(Truthy(GetC(st_845, "done", ref _ic3408[981]))) ? V.True : V.False)))) {
SetC(st_845, "done", ((V)(1D)), ref _ic3408[982]);
Call(pace_850, V.Undef, ((V)(6D)), ((V)(2D)));
InvokeC(ctx_748, "finish", ref _mc3402[414], Lit(ref _sh[180], _ln[180], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1863))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_845, "top", ref _ic3408[983])))).S(" \u00b7 ").V(GetC(st_845, "boosts", ref _ic3408[984])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__868, V.Undef, dt_3393, t_3394);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_866 = Fn((V _self3530, int _argc3531, V dt_3537, V t_3538, V _a3535, V _a3536, V[] _rest3532) => {
MC[] _mc3551 = _mc;
IC[] _ic3550 = _ic;
V fly_3539 = default;
V fk_3540 = default;
V A_3541 = default;
V B_3542 = default;
Tup ct_3543 = default;
double sx_3544 = 0;
double sy_3545 = 0;
Tup cam_3546 = default;
V zz_3547 = default;
V tr_3548 = default;
V gv_3549 = default;
if (_self3530.IsNullish) _self3530 = GlobalV;
fly_3539 = (SEqS(GetC(st_845, "phase", ref _ic3550[985]), "fly") ? V.True : V.False);
fk_3540 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_845, "v", ref _ic3550[986])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_845, "z", ((V)(Z0_838)), ref _ic3550[987]);
SetC(st_845, "lc", ((V)(0D)), ref _ic3550[988]);
if (!(Truthy(fly_3539))) {
SetC(st_845, "sc", GetC(st_845, "s", ref _ic3550[989]), ref _ic3550[990]);
} else {
SetC(st_845, "sc", Call(lerp_19, V.Undef, GetC(st_845, "sc", ref _ic3550[991]), Add(LEN_57, ((V)(30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3537)) * 3D)))))), ref _ic3550[992]);
}
A_3541 = (Truthy(fly_3539) ? C0_834 : RIDE0_836);
B_3542 = (Truthy(fly_3539) ? C1_835 : RIDE1_837);
ct_3543 = new Tup(Call(lerp_19, V.Undef, GetI(A_3541, 0), GetI(B_3542, 0), fk_3540), Call(lerp_19, V.Undef, GetI(A_3541, 1), GetI(B_3542, 1), fk_3540));
SetC(st_845, "cx", Call(lerp_19, V.Undef, GetC(st_845, "cx", ref _ic3550[993]), ct_3543.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3537)) * 2.5)))))), ref _ic3550[994]);
SetC(st_845, "cy", Call(lerp_19, V.Undef, GetC(st_845, "cy", ref _ic3550[995]), ct_3543.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3537)) * 2.5)))))), ref _ic3550[996]);
sx_3544 = 0D;
sy_3545 = 0D;
if (GtN(GetC(st_845, "shake", ref _ic3550[997]), 0.2)) {
sx_3544 = (((ToNum(InvokeC(GV("Math", ref _ic3550[998]), "random", ref _mc3551[415])) - 0.5) * 2D) * ToNum(GetC(st_845, "shake", ref _ic3550[999])));
sy_3545 = (((ToNum(InvokeC(GV("Math", ref _ic3550[1000]), "random", ref _mc3551[416])) - 0.5) * 2D) * ToNum(GetC(st_845, "shake", ref _ic3550[1001])));
OpSetC(st_845, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3537)) * 7D)))), ref _ic3550[1002]);
}
if (((SEqS(GetC(st_845, "phase", ref _ic3550[1003]), "ride") || SEqS(GetC(st_845, "phase", ref _ic3550[1004]), "ramp")) && GtN(GetC(st_845, "v", ref _ic3550[1005]), 62D))) {
double a_3552 = 0;
a_3552 = (((ToNum(GetC(st_845, "v", ref _ic3550[1006])) - 62D) / 45D) * 1.4);
sx_3544 = (sx_3544 + ((ToNum(InvokeC(GV("Math", ref _ic3550[1007]), "random", ref _mc3551[417])) - 0.5) * a_3552));
sy_3545 = (sy_3545 + ((ToNum(InvokeC(GV("Math", ref _ic3550[1008]), "random", ref _mc3551[418])) - 0.5) * a_3552));
}
SetC(st_845, "hc", Call(lerp_19, V.Undef, (GetC(st_845, "hc", ref _ic3550[1009]) is var _t3553 && Truthy(_t3553) ? _t3553 : ((V)(0D))), ((V)((SEqS(GetC(st_845, "phase", ref _ic3550[1011]), "ride") ? (0.7 * ToNum(GetC(st_845, "ha", ref _ic3550[1010]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3537)) * 12D)))))), ref _ic3550[1012]);
cam_3546 = CallT(Wp_29, V.Undef, GetC(st_845, "sc", ref _ic3550[1013]), GetC(st_845, "lc", ref _ic3550[1014]), Add(((V)((ToNum(Call(HS_64, V.Undef, GetC(st_845, "sc", ref _ic3550[1015]))) - (0.15 * SH_48)))), GetC(st_845, "hc", ref _ic3550[1016])));
SetC(st_845, "tx", ((V)((ToNum(Add(GetC(st_845, "cx", ref _ic3550[1017]), ((V)(sx_3544)))) - (ToNum(GetC(st_845, "z", ref _ic3550[1018])) * ToNum(cam_3546.Get(0)))))), ref _ic3550[1019]);
SetC(st_845, "ty", ((V)((ToNum(Add(GetC(st_845, "cy", ref _ic3550[1020]), ((V)(sy_3545)))) - (ToNum(GetC(st_845, "z", ref _ic3550[1021])) * ToNum(cam_3546.Get(1)))))), ref _ic3550[1022]);
zz_3547 = InvokeC(GetC(st_845, "z", ref _ic3550[1023]), "toFixed", ref _mc3551[419], ((V)(5D)));
tr_3548 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3547).S(" 0 0 ").V(zz_3547).S(" ").V(Call(r2_20, V.Undef, GetC(st_845, "tx", ref _ic3550[1024]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_845, "ty", ref _ic3550[1025]))).S(")").End()));
InvokeC(wB_760, "setAttribute", ref _mc3551[420], ((V)("transform")), tr_3548);
InvokeC(wF_769, "setAttribute", ref _mc3551[421], ((V)("transform")), tr_3548);
InvokeC(wL_755, "setAttribute", ref _mc3551[422], ((V)("transform")), tr_3548);
gv_3549 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_64, V.Undef, GetC(st_845, "sc", ref _ic3550[1026]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3549, GetC(st_845, "gv", ref _ic3550[1027]))) {
SetC(st_845, "gv", gv_3549, ref _ic3550[1028]);
SetC(GetC(skyR_759, "style", ref _ic3550[1029]), "display", ((V)((GeN(gv_3549, 1D) ? "none" : ""))), ref _ic3550[1030]);
InvokeC(skyR_759, "setAttribute", ref _mc3551[423], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3549))))));
SetC(GetC(wL_755, "style", ref _ic3550[1031]), "display", ((V)((LeN(gv_3549, 0D) ? "none" : ""))), ref _ic3550[1032]);
SetC(GetC(gLawnNear_774, "style", ref _ic3550[1033]), "display", ((V)((LeN(gv_3549, 0D) ? "none" : ""))), ref _ic3550[1034]);
InvokeC(gLawnNear_774, "setAttribute", ref _mc3551[424], ((V)("opacity")), gv_3549);
}
Call(ensure_802, V.Undef, GetC(st_845, "sc", ref _ic3550[1035]), GetC(st_845, "z", ref _ic3550[1036]));
Call(feed_810, V.Undef, GetC(st_845, "sc", ref _ic3550[1037]), GetC(st_845, "z", ref _ic3550[1038]));
return default;
}, 2, "camera", false);
place_867 = Fn((V _self3554, int _argc3555, V t_3561, V dt_3562, V _a3559, V _a3560, V[] _rest3556) => {
MC[] _mc3571 = _mc;
IC[] _ic3570 = _ic;
V gh_3563 = default;
V gp_3564 = default;
double air_3565 = 0;
V ride_3566 = default;
double bob_3567 = 0;
Tup p_3568 = default;
double nI_3569 = 0;
if (_self3554.IsNullish) _self3554 = GlobalV;
gh_3563 = (SEqS(GetC(st_845, "phase", ref _ic3570[1042]), "fly") ? (Lt(GetC(st_845, "s", ref _ic3570[1040]), LEN_57) ? Call(HS_64, V.Undef, GetC(st_845, "s", ref _ic3570[1039])) : ((V)(0D))) : Call(HS_64, V.Undef, GetC(st_845, "s", ref _ic3570[1041])));
gp_3564 = Call(Wp_29, V.Undef, GetC(st_845, "s", ref _ic3570[1043]), GetC(st_845, "l", ref _ic3570[1044]), gh_3563);
air_3565 = (ToNum(GetC(st_845, "h", ref _ic3570[1045])) - ToNum(gh_3563));
InvokeC(meSh_779, "setAttribute", ref _mc3571[425], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3564)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3570[1046])).S(") scale(").V(Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)((1D - (air_3565 / 300D)))), ((V)(0.5)), ((V)(1D))))).S(" 1)").End())));
InvokeC(meSh_779, "setAttribute", ref _mc3571[426], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3565 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
riderD_781 = Add(CallT(Wp_29, V.Undef, GetC(st_845, "s", ref _ic3570[1047]), GetC(st_845, "l", ref _ic3570[1048]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3572 in new JsIter(stands_780)) {
V o_3573 = default;
o_3573 = _k3572;
V fr_3574 = default;
fr_3574 = (Gt(GetC(o_3573, "d", ref _ic3570[1049]), riderD_781) ? V.True : V.False);
if (!SEq(fr_3574, GetC(o_3573, "fr", ref _ic3570[1050]))) {
Call(sortIn_782, V.Undef, o_3573, fr_3574);
}
}
}
ride_3566 = ((SEqS(GetC(st_845, "phase", ref _ic3570[1051]), "ride") || SEqS(GetC(st_845, "phase", ref _ic3570[1052]), "ramp")) ? V.True : V.False);
bob_3567 = (Truthy((ride_3566 is var _t3575 && !Truthy(_t3575) ? _t3575 : (LeN(GetC(st_845, "ha", ref _ic3570[1054]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3561) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_845, "v", ref _ic3570[1053])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3568 = CallT(scr_846, V.Undef, GetC(st_845, "s", ref _ic3570[1055]), GetC(st_845, "l", ref _ic3570[1056]), GetC(st_845, "h", ref _ic3570[1057]));
InvokeC(me_833, "set", ref _mc3571[427], p_3568.Get(0), Add(p_3568.Get(1), ((V)(((5D + bob_3567) * ToNum(GetC(st_845, "z", ref _ic3570[1058])))))), ((V)((K_52 * ToNum(GetC(st_845, "z", ref _ic3570[1059]))))));
InvokeC(me_833, "rot", ref _mc3571[428], (SEqS(GetC(st_845, "phase", ref _ic3570[1067]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_845, "vh", ref _ic3570[1060]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_845, "phase", ref _ic3570[1066]), "ramp") ? (((-(ToNum(Call(HS_64, V.Undef, GetC(st_845, "s", ref _ic3570[1061]))) - SH_48)) / RH_47) * 16D) : (((SEqS(GetC(st_845, "phase", ref _ic3570[1063]), "ride") && GtN(GetC(st_845, "s", ref _ic3570[1064]), SD0_54)) && LtN(GetC(st_845, "s", ref _ic3570[1065]), DS1_63)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_845, "s", ref _ic3570[1062])) - SD0_54)) / (DS1_63 - SD0_54)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_845, "phase", ref _ic3570[1068]), "fly") && GeN(GetC(st_845, "lipV", ref _ic3570[1069]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3566 is var _t3576 && !Truthy(_t3576) ? _t3576 : (LeN(GetC(st_845, "ha", ref _ic3570[1070]), 1D) ? V.True : V.False)) is var _t3577 && !Truthy(_t3577) ? _t3577 : (GtN(GetC(st_845, "v", ref _ic3570[1071]), 42D) ? V.True : V.False)))) {
OpSetC(st_845, "trail", 1, dt_3562, ref _ic3570[1072]);
if (LeN(GetC(st_845, "trail", ref _ic3570[1073]), 0D)) {
Tup q_3578 = default;
SetC(st_845, "trail", ((V)((GtN(GetC(st_845, "v", ref _ic3570[1075]), 85D) ? 0.045 : (GtN(GetC(st_845, "v", ref _ic3570[1074]), 65D) ? 0.056 : 0.07)))), ref _ic3570[1076]);
q_3578 = CallT(scr_846, V.Undef, ((V)((ToNum(GetC(st_845, "s", ref _ic3570[1077])) - 14D))), GetC(st_845, "l", ref _ic3570[1078]), GetC(st_845, "h", ref _ic3570[1079]));
Invoke(ctx_748, "burst", q_3578.Get(0), ((V)((ToNum(q_3578.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_845, "v", ref _ic3570[1080]), 80D) ? 1D : 0D)) + (GtN((GetC(st_845, "nitro", ref _ic3570[1081]) is var _t3579 && Truthy(_t3579) ? _t3579 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[181], _ln[181], ((V)((60D + (ToNum(GetC(st_845, "v", ref _ic3570[1082])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
nI_3569 = (Truthy(ride_3566) ? (ToNum((GetC(st_845, "nitro", ref _ic3570[1083]) is var _t3580 && Truthy(_t3580) ? _t3580 : ((V)(0D)))) * ToNum((GetC(st_845, "nk", ref _ic3570[1084]) is var _t3581 && Truthy(_t3581) ? _t3581 : ((V)(0D))))) : 0D);
if ((nI_3569 > 0.02)) {
V nO_3582 = default;
if (!(Truthy(GetC(st_845, "nS", ref _ic3570[1085])))) {
SetC(st_845, "nS", Arr(), ref _ic3570[1086]);
}
while (LtN(GetLen(GetC(st_845, "nS", ref _ic3570[1087])), 9D)) {
PushC(GetC(st_845, "nS", ref _ic3570[1092]), ref _mc3571[432], Lit(ref _sh[182], _ln[182], Add(Add(GetC(st_845, "s", ref _ic3570[1088]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3570[1089]), "random", ref _mc3571[429])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3570[1090]), "random", ref _mc3571[430])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3570[1091]), "random", ref _mc3571[431])) * 90D))))));
}
nO_3582 = Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3569 * 1.6))))));
InvokeC(GetC(st_845, "nS", ref _ic3570[1114]), "forEach", ref _mc3571[437], Fn((V _arrowThis3591, int _argc3583, V q_3589, V i_3590, V _a3587, V _a3588, V[] _rest3584) => {
MC[] _mc3597 = _mc;
IC[] _ic3596 = _ic;
Tup a_3592 = default;
Tup b_3593 = default;
double ex_3594 = 0;
double ey_3595 = 0;
OpSetC(q_3589, "s", 1, ((V)((((ToNum(GetC(st_845, "v", ref _ic3596[1093])) * KV_40) * 0.9) * ToNum(dt_3562)))), ref _ic3596[1094]);
if ((LtN(GetC(q_3589, "s", ref _ic3596[1095]), (ToNum(GetC(st_845, "s", ref _ic3596[1096])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3589, "l", ref _ic3596[1097])) - ToNum(GetC(st_845, "l", ref _ic3596[1098])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3589, "s", ref _ic3596[1099])) - ToNum(GetC(st_845, "s", ref _ic3596[1100])))) < 60D)))) {
SetC(q_3589, "s", Add(Add(GetC(st_845, "s", ref _ic3596[1101]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3596[1102]), "random", ref _mc3597[433])) * 450D)))), ref _ic3596[1103]);
SetC(q_3589, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3596[1104]), "random", ref _mc3597[434])) * 2D) - 1D) * 0.92))), ref _ic3596[1105]);
}
a_3592 = CallT(scr_846, V.Undef, GetC(q_3589, "s", ref _ic3596[1106]), GetC(q_3589, "l", ref _ic3596[1107]), Add(Call(HS_64, V.Undef, GetC(q_3589, "s", ref _ic3596[1108])), ((V)(1D))));
b_3593 = CallT(scr_846, V.Undef, Add(GetC(q_3589, "s", ref _ic3596[1109]), ((V)((ToNum(GetC(q_3589, "n", ref _ic3596[1110])) * (0.6 + nI_3569))))), GetC(q_3589, "l", ref _ic3596[1111]), Add(Call(HS_64, V.Undef, Add(GetC(q_3589, "s", ref _ic3596[1112]), GetC(q_3589, "n", ref _ic3596[1113]))), ((V)(1D))));
ex_3594 = (ToNum(b_3593.Get(0)) - ToNum(a_3592.Get(0)));
ey_3595 = (ToNum(b_3593.Get(1)) - ToNum(a_3592.Get(1)));
InvokeC(GetK(nStreak_825, i_3590), "setAttribute", ref _mc3597[435], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, a_3592.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3592.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ey_3595, ex_3594) * 57.2958))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((Hypot(ex_3594, ey_3595) / 100D))))).S(" 1)").End())));
InvokeC(GetK(nStreak_825, i_3590), "setAttribute", ref _mc3597[436], ((V)("opacity")), nO_3582);
return default;
}, 2, "", true));
SetC(st_845, "nOn", ((V)(1D)), ref _ic3570[1115]);
} else {
if (Truthy(GetC(st_845, "nOn", ref _ic3570[1116]))) {
SetC(st_845, "nOn", ((V)(0D)), ref _ic3570[1117]);
InvokeC(nStreak_825, "forEach", ref _mc3571[439], Fn((V _arrowThis3605, int _argc3598, V e_3604, V _a3601, V _a3602, V _a3603, V[] _rest3599) => {
MC[] _mc3606 = _mc;
return InvokeC(e_3604, "setAttribute", ref _mc3606[438], ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
}
if (Truthy((ride_3566 is var _t3607 && !Truthy(_t3607) ? _t3607 : (GtN(GetC(st_845, "boostT", ref _ic3570[1118]), 0D) ? V.True : V.False)))) {
OpSetC(st_845, "sparkT", 1, dt_3562, ref _ic3570[1119]);
if (LeN(GetC(st_845, "sparkT", ref _ic3570[1120]), 0D)) {
Tup q_3608 = default;
SetC(st_845, "sparkT", ((V)(0.05)), ref _ic3570[1121]);
q_3608 = CallT(scr_846, V.Undef, ((V)((ToNum(GetC(st_845, "s", ref _ic3570[1122])) - 10D))), GetC(st_845, "l", ref _ic3570[1123]), Add(GetC(st_845, "h", ref _ic3570[1124]), ((V)(20D))));
Invoke(ctx_748, "burst", q_3608.Get(0), q_3608.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[183], _ln[183], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__868 = Fn((V _self3609, int _argc3610, V dt_3616, V t_3617, V _a3614, V _a3615, V[] _rest3611) => {
MC[] _mc3625 = _mc;
IC[] _ic3624 = _ic;
V v_3618 = default;
V go_3619 = default;
V sk_3620 = default;
double spd_3621 = 0;
double n_3622 = 0;
Tup me0_3623 = default;
if (_self3609.IsNullish) _self3609 = GlobalV;
v_3618 = GetC(st_845, "v", ref _ic3624[1125]);
Call(meter_824, V.Undef, v_3618);
SetC(GetC(hud_778, "style", ref _ic3624[1127]), "opacity", ((V)((SEqS(GetC(st_845, "phase", ref _ic3624[1126]), "ready") ? 0D : 1D))), ref _ic3624[1128]);
if ((SEqS(GetC(st_845, "phase", ref _ic3624[1129]), "ride") || SEqS(GetC(st_845, "phase", ref _ic3624[1130]), "ramp"))) {
InvokeC(ctx_748, "timer", ref _mc3625[440], ((V)(JsStrBuf.Begin().N(Max(0D, (System.Math.Ceiling(((ToNum(LEN_57) - ToNum(GetC(st_845, "s", ref _ic3624[1131]))) / 144D)) * 10D))).S(" m").End())));
} else {
if ((SEqS(GetC(st_845, "phase", ref _ic3624[1132]), "ready") || SEqS(GetC(st_845, "phase", ref _ic3624[1133]), "pool"))) {
InvokeC(ctx_748, "timer", ref _mc3625[441], ((V)("")));
}
}
if (SEqS(GetC(st_845, "phase", ref _ic3624[1134]), "pool")) {
return default;
}
go_3619 = (((SEqS(GetC(st_845, "phase", ref _ic3624[1135]), "ride") || SEqS(GetC(st_845, "phase", ref _ic3624[1136]), "ramp")) || SEqS(GetC(st_845, "phase", ref _ic3624[1137]), "fly")) ? V.True : V.False);
sk_3620 = (Truthy(go_3619) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3618) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3621 = (((ToNum(v_3618) * KV_40) * ToNum(GetC(st_845, "z", ref _ic3624[1138]))) * 1.7);
n_3622 = Round((6D + (12D * ToNum(sk_3620))));
me0_3623 = CallT(scr_846, V.Undef, GetC(st_845, "s", ref _ic3624[1139]), GetC(st_845, "l", ref _ic3624[1140]), Add(GetC(st_845, "h", ref _ic3624[1141]), ((V)(30D))));
InvokeC(lines_827, "forEach", ref _mc3625[449], Fn((V _arrowThis3634, int _argc3626, V q_3632, V i_3633, V _a3630, V _a3631, V[] _rest3627) => {
MC[] _mc3638 = _mc;
IC[] _ic3637 = _ic;
V on_3635 = default;
double len_3636 = 0;
on_3635 = ((LtN(i_3633, n_3622) && GtN(sk_3620, 0D)) ? V.True : V.False);
OpSetC(q_3632, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3621) * ToNum(dt_3616)) * ToNum(GetC(q_3632, "n", ref _ic3637[1142]))))), ref _ic3637[1143]);
OpSetC(q_3632, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3621) * ToNum(dt_3616)) * ToNum(GetC(q_3632, "n", ref _ic3637[1144]))))), ref _ic3637[1145]);
if ((((LtN(GetC(q_3632, "x", ref _ic3637[1146]), (-120D)) || LtN(GetC(q_3632, "y", ref _ic3637[1147]), (-120D))) || Gt(GetC(q_3632, "x", ref _ic3637[1148]), Add(W_751, ((V)(200D))))) || Gt(GetC(q_3632, "y", ref _ic3637[1149]), Add(H_752, ((V)(200D)))))) {
if (Truthy(GetC(q_3632, "near", ref _ic3637[1150]))) {
SetC(q_3632, "x", Add(Add(me0_3623.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3637[1151]), "random", ref _mc3638[442])) * 160D)))), ref _ic3637[1152]);
SetC(q_3632, "y", ((V)(((ToNum(me0_3623.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3637[1153]), "random", ref _mc3638[443])) * 80D)))), ref _ic3637[1154]);
} else {
SetC(q_3632, "x", ((V)((ToNum(W_751) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3637[1155]), "random", ref _mc3638[444])) * 0.9))))), ref _ic3637[1156]);
SetC(q_3632, "y", ((V)((ToNum(H_752) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3637[1157]), "random", ref _mc3638[445])) * 1.05))))), ref _ic3637[1158]);
if (((Lt(GetC(q_3632, "x", ref _ic3637[1159]), W_751) && Lt(GetC(q_3632, "y", ref _ic3637[1160]), H_752)) && LtN(InvokeC(GV("Math", ref _ic3637[1161]), "random", ref _mc3638[446]), 0.6))) {
SetC(q_3632, "x", Add(W_751, ((V)(20D))), ref _ic3637[1162]);
}
}
}
len_3636 = ((24D + (120D * ToNum(sk_3620))) * ToNum(GetC(q_3632, "n", ref _ic3637[1163])));
InvokeC(GetC(q_3632, "e", ref _ic3637[1166]), "setAttribute", ref _mc3638[447], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3632, "x", ref _ic3637[1164]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3632, "y", ref _ic3637[1165]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3636))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3636))))).End())));
InvokeC(GetC(q_3632, "e", ref _ic3637[1168]), "setAttribute", ref _mc3638[448], ((V)("opacity")), (Truthy(on_3635) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3632, "near", ref _ic3637[1167])) ? 0.85 : 0.6) * ToNum(sk_3620))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3639 = default;
V NOTUBE_3640 = default;
mk0_3639 = GetC(ctx_748, "creature", ref _ic3641[1169]);
NOTUBE_3640 = Fn((V _arrowThis3649, int _argc3642, V I_3648, V _a3645, V _a3646, V _a3647, V[] _rest3643) => {
IC[] _ic3656 = _ic;
V D_3650 = default;
V SMf_3651 = default;
double RT_3652 = 0;
V kx_3653 = default;
double pawY_3654 = 0;
V last_3655 = default;
D_3650 = (I_3648 is var _t3657 && !Truthy(_t3657) ? _t3657 : GetC(I_3648, "D", ref _ic3656[1170]));
if (Truthy((((!(Truthy(D_3650)) || !(Truthy(GetC(D_3650, "arms", ref _ic3656[1171])))) ? V.True : V.False) is var _t3658 && Truthy(_t3658) ? _t3658 : GetC(D_3650, "wing", ref _ic3656[1172])))) {
return V.Null;
}
SMf_3651 = Fn((V _arrowThis3666, int _argc3659, V x_3665, V _a3662, V _a3663, V _a3664, V[] _rest3660) => {
x_3665 = ((V)(Max(0D, Min(1D, ToNum(x_3665)))));
return ((V)(((ToNum(x_3665) * ToNum(x_3665)) * (3D - (2D * ToNum(x_3665))))));
return default;
}, 1, "", true);
RT_3652 = 7.2;
kx_3653 = (Truthy(GetC(I_3648, "mapHand", ref _ic3656[1176])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3650, "arms", ref _ic3656[1173]), 0), "e", ref _ic3656[1174]), 0)))) / 18D)))) : (GetC(I_3648, "hkx", ref _ic3656[1175]) is var _t3667 && Truthy(_t3667) ? _t3667 : ((V)(1D))));
pawY_3654 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3650, "arms", ref _ic3656[1177]), 0), "e", ref _ic3656[1178]), 1), GetI(GetC(GetI(GetC(D_3650, "arms", ref _ic3656[1179]), 1), "e", ref _ic3656[1180]), 1))) / 2D);
last_3655 = NewObj(0).V;
return Fn((V _arrowThis3675, int _argc3668, V p_3674, V _a3671, V _a3672, V _a3673, V[] _rest3669) => {
MC[] _mc3688 = _mc;
IC[] _ic3677 = _ic;
V LP_3676 = default;
if (Truthy((GetC(I_3648, "E", ref _ic3677[1181]) is var _t3678 && !Truthy(_t3678) ? _t3678 : GetC(GetC(I_3648, "E", ref _ic3677[1182]), "armT", ref _ic3677[1183])))) {
InvokeC(GetC(GetC(I_3648, "E", ref _ic3677[1188]), "armT", ref _ic3677[1189]), "forEach", ref _mc3688[450], Fn((V _arrowThis3686, int _argc3679, V e_3685, V _a3682, V _a3683, V _a3684, V[] _rest3680) => {
IC[] _ic3687 = _ic;
if (!SEqS(GetC(GetC(e_3685, "style", ref _ic3687[1184]), "display", ref _ic3687[1185]), "none")) {
SetC(GetC(e_3685, "style", ref _ic3687[1186]), "display", ((V)("none")), ref _ic3687[1187]);
}
return default;
}, 1, "", true));
}
p_3674 = Object_assign(NewObj(0).V, (p_3674 is var _t3689 && Truthy(_t3689) ? _t3689 : NewObj(0).V));
LP_3676 = (GetC(I_3648, "lastP", ref _ic3677[1190]) is var _t3690 && Truthy(_t3690) ? _t3690 : NewObj(0).V);
InvokeC(GetC(D_3650, "arms", ref _ic3677[1203]), "forEach", ref _mc3688[452], Fn((V _arrowThis3698, int _argc3691, V a_3697, V _a3694, V _a3695, V _a3696, V[] _rest3692) => {
MC[] _mc3729 = _mc;
IC[] _ic3719 = _ic;
V Lf_3699 = default;
V kA_3700 = default;
V kX_3701 = default;
V kY_3702 = default;
double av_3703 = 0;
double wr_3704 = 0;
double ang_3705 = 0;
double cs_3706 = 0;
double sn_3707 = 0;
V px_3708 = default;
V py_3709 = default;
double vx_3710 = 0;
double vy_3711 = 0;
double cx_3712 = 0;
V cy_3713 = default;
double sx_3714 = 0;
V sy_3715 = default;
double dx_3716 = 0;
double dy_3717 = 0;
double L_3718 = 0;
Lf_3699 = (LtN(GetC(a_3697, "side", ref _ic3719[1191]), 0D) ? V.True : V.False);
kA_3700 = ((V)((Truthy(Lf_3699) ? "armL" : "armR")));
kX_3701 = ((V)((Truthy(Lf_3699) ? "hLx" : "hRx")));
kY_3702 = ((V)((Truthy(Lf_3699) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3674, kX_3701) is var _t3720 && Truthy(_t3720) ? _t3720 : GetK(p_3674, kY_3702)))) {
return default;
}
av_3703 = (ToNum(Add((GetK(p_3674, kA_3700) is var _t3721 && Truthy(_t3721) ? _t3721 : ((V)(0D))), (GetK(LP_3676, kA_3700) is var _t3722 && Truthy(_t3722) ? _t3722 : ((V)(0D))))) - ToNum((GetK(last_3655, kA_3700) is var _t3723 && Truthy(_t3723) ? _t3723 : ((V)(0D)))));
wr_3704 = H3724((System.Math.Abs(av_3703) / 45D));
ang_3705 = ((((Truthy(Lf_3699) ? av_3703 : (-av_3703)) + (((Truthy(Lf_3699) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3697, "e", ref _ic3719[1192]), 4))) * wr_3704)) * System.Math.PI) / 180D);
cs_3706 = FdLibm.Cos(ang_3705);
sn_3707 = FdLibm.Sin(ang_3705);
px_3708 = GetI(GetC(a_3697, "pivot", ref _ic3719[1193]), 0);
py_3709 = GetI(GetC(a_3697, "pivot", ref _ic3719[1194]), 1);
vx_3710 = (ToNum(GetI(GetC(a_3697, "e", ref _ic3719[1195]), 0)) - ToNum(px_3708));
vy_3711 = (ToNum(GetI(GetC(a_3697, "e", ref _ic3719[1196]), 1)) - ToNum(py_3709));
cx_3712 = (((ToNum(Add(px_3708, ((V)((vx_3710 * cs_3706))))) - (vy_3711 * sn_3707)) + (ToNum((GetC(I_3648, "ed", ref _ic3719[1197]) is var _t3725 && Truthy(_t3725) ? _t3725 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3648, "mapHand", ref _ic3719[1199])) ? ((ToNum(GetC(a_3697, "side", ref _ic3719[1198])) * 7D) * wr_3704) : 0D));
cy_3713 = Add(Add(py_3709, ((V)((vx_3710 * sn_3707)))), ((V)((vy_3711 * cs_3706))));
sx_3714 = (ToNum(px_3708) - (ToNum(GetC(a_3697, "side", ref _ic3719[1200])) * 1.2));
sy_3715 = Add(py_3709, ((V)(1.5)));
dx_3716 = (cx_3712 - sx_3714);
dy_3717 = (ToNum(cy_3713) - ToNum(sy_3715));
L_3718 = Hypot(dx_3716, dy_3717);
if ((L_3718 > RT_3652)) {
double f_3726 = 0;
double ox_3727 = 0;
double oy_3728 = 0;
f_3726 = (RT_3652 / L_3718);
ox_3727 = ((sx_3714 + (dx_3716 * f_3726)) - cx_3712);
oy_3728 = (ToNum(Add(sy_3715, ((V)((dy_3717 * f_3726))))) - ToNum(cy_3713));
SetK(p_3674, kX_3701, ((V)((ox_3727 / ToNum(kx_3653)))));
SetK(p_3674, kY_3702, ((V)((Truthy((GetC(I_3648, "mapHand", ref _ic3719[1201]) is var _t3730 && !Truthy(_t3730) ? _t3730 : GetC(I_3648, "toM", ref _ic3719[1202]))) ? (ToNum(GetI(InvokeC(I_3648, "toM", ref _mc3729[451], ((V)(0D)), ((V)((pawY_3654 + oy_3728)))), 1)) - 76D) : oy_3728))));
}
return default;
}, 1, "", true));
last_3655 = Lit(ref _sh[184], _ln[184], (GetC(p_3674, "armL", ref _ic3677[1204]) is var _t3731 && Truthy(_t3731) ? _t3731 : ((V)(0D))), (GetC(p_3674, "armR", ref _ic3677[1205]) is var _t3732 && Truthy(_t3732) ? _t3732 : ((V)(0D))));
return p_3674;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_748, "creature", Fn((V _arrowThis3741, int _argc3733, V k_3739, V o_3740, V _a3737, V _a3738, V[] _rest3734) => {
MC[] _mc3743 = _mc;
IC[] _ic3744 = _ic;
V c_3742 = default;
c_3742 = InvokeC(mk0_3639, "call", ref _mc3743[453], ctx_748, k_3739, o_3740);
if (Truthy(((GetC(c_3742, "I", ref _ic3744[1206]) is var _t3745 && !Truthy(_t3745) ? _t3745 : GetC(GetC(c_3742, "I", ref _ic3744[1207]), "D", ref _ic3744[1208])) is var _t3746 && !Truthy(_t3746) ? _t3746 : GetC(GetC(GetC(c_3742, "I", ref _ic3744[1209]), "D", ref _ic3744[1210]), "wing", ref _ic3744[1211])))) {
V p0_3747 = default;
double ph_3748 = 0;
p0_3747 = InvokeC(GetC(c_3742, "pose", ref _ic3744[1212]), "bind", ref _mc3743[454], c_3742);
ph_3748 = (ToNum(InvokeC(GV("Math", ref _ic3744[1213]), "random", ref _mc3743[455])) * 6D);
SetC(c_3742, "pose", Fn((V _arrowThis3756, int _argc3749, V p_3755, V _a3752, V _a3753, V _a3754, V[] _rest3750) => {
MC[] _mc3760 = _mc;
IC[] _ic3757 = _ic;
if (Truthy((p_3755 is var _t3758 && !Truthy(_t3758) ? _t3758 : ((GtN(GetC(p_3755, "armL", ref _ic3757[1214]), 115D) || GtN(GetC(p_3755, "armR", ref _ic3757[1215]), 115D)) ? V.True : V.False)))) {
double f_3759 = 0;
f_3759 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3757[1216]), "now", ref _mc3760[456])) / 1000D) * 26D) + ph_3748))));
p_3755 = Object_assign(NewObj(0).V, p_3755);
if (GtN(GetC(p_3755, "armL", ref _ic3757[1217]), 115D)) {
SetC(p_3755, "armL", ((V)(f_3759)), ref _ic3757[1218]);
}
if (GtN(GetC(p_3755, "armR", ref _ic3757[1219]), 115D)) {
SetC(p_3755, "armR", ((V)(f_3759)), ref _ic3757[1220]);
}
}
return Call(p0_3747, V.Undef, p_3755);
return default;
}, 1, "", true), ref _ic3744[1221]);
} else {
V NT_3761 = default;
NT_3761 = (Truthy(GetC(c_3742, "I", ref _ic3744[1223])) ? Call(NOTUBE_3640, V.Undef, GetC(c_3742, "I", ref _ic3744[1222])) : V.Null);
if (Truthy(NT_3761)) {
V p0_3762 = default;
p0_3762 = InvokeC(GetC(c_3742, "pose", ref _ic3744[1224]), "bind", ref _mc3743[457], c_3742);
SetC(c_3742, "pose", Fn((V _arrowThis3770, int _argc3763, V p_3769, V _a3766, V _a3767, V _a3768, V[] _rest3764) => {
return Call(p0_3762, V.Undef, Call(NT_3761, V.Undef, p_3769));
}, 1, "", true), ref _ic3744[1225]);
if (Truthy((GetC(GetC(c_3742, "I", ref _ic3744[1226]), "E", ref _ic3744[1227]) is var _t3771 && !Truthy(_t3771) ? _t3771 : GetC(GetC(GetC(c_3742, "I", ref _ic3744[1228]), "E", ref _ic3744[1229]), "armT", ref _ic3744[1230])))) {
InvokeC(GetC(GetC(GetC(c_3742, "I", ref _ic3744[1233]), "E", ref _ic3744[1234]), "armT", ref _ic3744[1235]), "forEach", ref _mc3743[458], Fn((V _arrowThis3779, int _argc3772, V e_3778, V _a3775, V _a3776, V _a3777, V[] _rest3773) => {
IC[] _ic3780 = _ic;
return SetC(GetC(e_3778, "style", ref _ic3780[1231]), "display", ((V)("none")), ref _ic3780[1232]);
}, 1, "", true));
}
}
}
return c_3742;
return default;
}, 2, "", true), ref _ic3641[1236]);
}
{ V _t3781 = ctx_748;
if (_t3781.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3781));
{ V _t3782 = Get(_t3781, "bg");
bg_749 = _t3782; }
{ V _t3783 = Get(_t3781, "fg");
fg_750 = _t3783; }
{ V _t3784 = Get(_t3781, "W");
W_751 = _t3784; }
{ V _t3785 = Get(_t3781, "H");
H_752 = _t3785; } }
Call(css_89, V.Undef);
look_753 = (GetC(GetC(ctx_748, "G", ref _ic3641[1237]), "_opt", ref _ic3641[1238]) is var _t3786 && Truthy(_t3786) ? _t3786 : ((V)("orange")));
Call(setLen_60, V.Undef, GetC(GetC(ctx_748, "G", ref _ic3641[1239]), "_len", ref _ic3641[1240]));
slideBg_754 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[185], _ln[185], ((V)((-20D))), ((V)((-20D))), Add(W_751, ((V)(40D))), Add(H_752, ((V)(40D))), ((V)("#84c35b"))), bg_749);
wL_755 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_749);
gMow_756 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_755);
gLawn_757 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_755);
gLawnFar_758 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_755);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_749), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3641[1241]);
{
JsStrBuf m_3787 = null;
m_3787 = JsStrBuf.Local("");
{
double s_3788 = 0;
s_3788 = (-3000D);
while (true) {
if (!((s_3788 < (LONG_56 + 3000D)))) break;
m_3787.V(Call(quad_33, V.Undef, ((V)(s_3788)), ((V)((s_3788 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3788 = (s_3788 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)(m_3787.Str)), ((V)("#8ec866"))), gMow_756);
}
skyR_759 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[187], _ln[187], ((V)((-20D))), ((V)((-20D))), Add(W_751, ((V)(40D))), Add(H_752, ((V)(40D))), ((V)("url(#ygsSky)"))), bg_749);
wB_760 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_749);
gCloud_761 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_760);
gStart_762 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_760);
gGround_763 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_760);
gEnd_764 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_760);
gDecal_765 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_760);
gShadow_766 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_760);
gBack_767 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_760);
scB_768 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[188], _ln[188], ((V)("display:none"))), bg_749);
wF_769 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_750);
gStartF_770 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_769);
gFront_771 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_769);
gNear_772 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_769);
gEndF_773 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_769);
gLawnNear_774 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[189], _ln[189], ((V)("each"))), wF_769);
gCloudF_775 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_769);
scF_776 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[190], _ln[190], ((V)("display:none"))), fg_750);
speedL_777 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_750);
hud_778 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_750);
meSh_779 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[191], _ln[191], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3641[1242])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3641[1243])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_766);
stands_780 = Arr();
riderD_781 = ((V)(0D));
chunks_785 = New(GV("Map", ref _ic3641[1244]));
Lp_786 = Fn((V _arrowThis3796, int _argc3790, V px_1016, V _a3793, V _a3794, V _a3795, V[] _rest3791) => {
return ((V)((ToNum(px_1016) / 52D)));
}, 1, "", true);
post_787 = Fn((V _arrowThis3809, int _argc3797, V L_3803, V s_3804, V l_3805, V h0_3806, V[] _rest3798) => {
IC[] _ic3810 = _ic;
V h1_3807 = default;
V w_3808 = default;
h1_3807 = (_argc3797 > 4 ? _rest3798[0] : V.Undef);
w_3808 = (_argc3797 > 5 ? _rest3798[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3804, l_3805, h0_3806))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3804, l_3805, h1_3807))).S("\" stroke=\"").V(GetC(L_3803, "postD", ref _ic3810[1245])).S("\" stroke-width=\"").V(Add((w_3808 is var _t3811 && Truthy(_t3811) ? _t3811 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3804, l_3805, h0_3806))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3804, l_3805, h1_3807))).S("\" stroke=\"").V(GetC(L_3803, "post", ref _ic3810[1246])).S("\" stroke-width=\"").V((w_3808 is var _t3812 && Truthy(_t3812) ? _t3812 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_788 = Fn((V _arrowThis3821, int _argc3813, V a_3819, V b_3820, V _a3817, V _a3818, V[] _rest3814) => {
MC[] _mc3825 = _mc;
V o_3822 = default;
V s_3823 = default;
o_3822 = Arr();
s_3823 = a_3819;
while (Lt(s_3823, b_3820)) {
double e_3824 = 0;
e_3824 = Min(ToNum(b_3820), ToNum(((LtN(s_3823, (DS1_63 + 20D)) || GtN(s_3823, (RS_58 - 20D))) ? Add(s_3823, ((V)(24D))) : b_3820)));
PushC(o_3822, ref _mc3825[459], Arr(s_3823, ((V)(e_3824))));
s_3823 = ((V)(e_3824));
}
return o_3822;
return default;
}, 2, "", true);
qh_789 = Fn((V _arrowThis3837, int _argc3826, V a_3832, V b_3833, V l0_3834, V l1_3835, V[] _rest3827) => {
MC[] _mc3850 = _mc;
V dh_3836 = default;
dh_3836 = (_argc3826 > 4 ? _rest3827[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_788, V.Undef, a_3832, b_3833), "map", ref _mc3850[460], Fn((V _arrowThis3849, int _argc3838, V _a3840, V _a3841, V _a3842, V _a3843, V[] _rest3839) => {
V x_3846 = default;
V y_3848 = default;
{ V _t3844 = ListOf(_a3840);
{ V _t3845 = GetIdx(_t3844, 0D);
x_3846 = _t3845; }
{ V _t3847 = GetIdx(_t3844, 1D);
y_3848 = _t3847; }
}
return Call(quad_33, V.Undef, x_3846, y_3848, l0_3834, l1_3835, Add(Call(HS_64, V.Undef, x_3846), dh_3836), Add(Call(HS_64, V.Undef, y_3848), dh_3836));
}, 1, "", true)), "join", ref _mc3850[461], ((V)("")));
}, 5, "", true);
strip_790 = Fn((V _arrowThis3862, int _argc3851, V a_3857, V b_3858, V l_3859, V h0_3860, V[] _rest3852) => {
MC[] _mc3875 = _mc;
V h1_3861 = default;
h1_3861 = (_argc3851 > 4 ? _rest3852[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_788, V.Undef, a_3857, b_3858), "map", ref _mc3875[462], Fn((V _arrowThis3874, int _argc3863, V _a3865, V _a3866, V _a3867, V _a3868, V[] _rest3864) => {
V x_3871 = default;
V y_3873 = default;
{ V _t3869 = ListOf(_a3865);
{ V _t3870 = GetIdx(_t3869, 0D);
x_3871 = _t3870; }
{ V _t3872 = GetIdx(_t3869, 1D);
y_3873 = _t3872; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3871, l_3859, Add(Call(HS_64, V.Undef, x_3871), h0_3860)), Call(Wp_29, V.Undef, y_3873, l_3859, Add(Call(HS_64, V.Undef, y_3873), h0_3860)), Call(Wp_29, V.Undef, y_3873, l_3859, Add(Call(HS_64, V.Undef, y_3873), h1_3861)), Call(Wp_29, V.Undef, x_3871, l_3859, Add(Call(HS_64, V.Undef, x_3871), h1_3861))));
}, 1, "", true)), "join", ref _mc3875[463], ((V)("")));
}, 5, "", true);
edge2_791 = Fn((V _arrowThis3886, int _argc3876, V a_3882, V b_3883, V l_3884, V dh_3885, V[] _rest3877) => {
MC[] _mc3899 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3882, l_3884, Add(Call(HS_64, V.Undef, a_3882), dh_3885)))).V(InvokeC(InvokeC(Call(spans_788, V.Undef, a_3882, b_3883), "map", ref _mc3899[464], Fn((V _arrowThis3898, int _argc3887, V _a3889, V _a3890, V _a3891, V _a3892, V[] _rest3888) => {
V x_3895 = default;
V y_3897 = default;
{ V _t3893 = ListOf(_a3889);
{ V _t3894 = GetIdx(_t3893, 0D);
x_3895 = _t3894; }
{ V _t3896 = GetIdx(_t3893, 1D);
y_3897 = _t3896; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3897, l_3884, Add(Call(HS_64, V.Undef, y_3897), dh_3885)))).End()));
}, 1, "", true)), "join", ref _mc3899[465], ((V)("")))).End()));
}, 4, "", true);
SHL_793 = new Tup(((V)((-3.05))), ((V)((-1.05))));
shadow_794 = Fn((V _arrowThis3908, int _argc3900, V a_3906, V b_3907, V _a3904, V _a3905, V[] _rest3901) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3906, b_3907, ((V)((ToNum(SHL_793.Get(0)) - 0.12))), Add(SHL_793.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3906, b_3907, SHL_793.Get(0), SHL_793.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_795 = Fn((V _arrowThis3917, int _argc3909, V a_3915, V b_3916, V _a3913, V _a3914, V[] _rest3910) => {
IC[] _ic3919 = _ic;
V L_3918 = default;
L_3918 = GetK(LOOK_68, look_753);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_790, V.Undef, a_3915, b_3916, ((V)(1D)), ((V)(0D)), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3918, "face", ref _ic3919[1247])).S("\"/><path d=\"").V(Call(qh_789, V.Undef, a_3915, b_3916, ((V)(1D)), ((V)(1.12)), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3918, "top", ref _ic3919[1248])).S("\" stroke=\"").V(GetC(L_3918, "side", ref _ic3919[1249])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3918, "ol", ref _ic3919[1252])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_791, V.Undef, a_3915, b_3916, ((V)(1.12)), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3918, "ol", ref _ic3919[1250])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_791, V.Undef, a_3915, b_3916, ((V)(1D)), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3918, "rim", ref _ic3919[1251])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_796 = Fn((V _arrowThis3928, int _argc3920, V a_3926, V b_3927, V _a3924, V _a3925, V[] _rest3921) => {
IC[] _ic3930 = _ic;
V L_3929 = default;
L_3929 = GetK(LOOK_68, look_753);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_790, V.Undef, a_3926, b_3927, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3929, "side", ref _ic3930[1253])).S("\"/><path d=\"").V(Call(strip_790, V.Undef, a_3926, b_3927, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3929, "under", ref _ic3930[1254]) is var _t3931 && Truthy(_t3931) ? _t3931 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3929, "under", ref _ic3930[1255])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_789, V.Undef, a_3926, b_3927, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3929, "top", ref _ic3930[1256])).S("\" stroke=\"").V(GetC(L_3929, "side", ref _ic3930[1257])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3929, "ol", ref _ic3930[1260])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_791, V.Undef, a_3926, b_3927, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_791, V.Undef, a_3926, b_3927, ((V)((-1.12))), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3929, "ol", ref _ic3930[1258])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_791, V.Undef, a_3926, b_3927, ((V)((-1D))), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3929, "rim", ref _ic3930[1259])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_798 = Fn((V _arrowThis3941, int _argc3932, V par_3938, V el_3939, V i_3940, V _a3937, V[] _rest3933) => {
MC[] _mc3946 = _mc;
IC[] _ic3943 = _ic;
V @ref_3942 = default;
SetC(el_3939, "_i", i_3940, ref _ic3943[1261]);
@ref_3942 = V.Null;
{
V c_3944 = default;
c_3944 = GetC(par_3938, "firstChild", ref _ic3943[1262]);
while (true) {
if (!(Truthy(c_3944))) break;
if (Gt(GetC(c_3944, "_i", ref _ic3943[1263]), i_3940)) {
@ref_3942 = c_3944;
break;
}
c_3944 = GetC(c_3944, "nextSibling", ref _ic3943[1264]);
}
}
InvokeC(par_3938, "insertBefore", ref _mc3946[466], el_3939, @ref_3942);
return el_3939;
return default;
}, 3, "", true);
cloud_799 = Fn((V _arrowThis3955, int _argc3947, V k_3953, V @base_3954, V _a3951, V _a3952, V[] _rest3948) => {
MC[] _mc3970 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3953)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3954).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3970[467], Fn((V _arrowThis3969, int _argc3956, V _a3958, V _a3959, V _a3960, V _a3961, V[] _rest3957) => {
V x_3964 = default;
V y_3966 = default;
V r_3968 = default;
{ V _t3962 = ListOf(_a3958);
{ V _t3963 = GetIdx(_t3962, 0D);
x_3964 = _t3963; }
{ V _t3965 = GetIdx(_t3962, 1D);
y_3966 = _t3965; }
{ V _t3967 = GetIdx(_t3962, 2D);
r_3968 = _t3967; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3964).S("\" cy=\"").V(y_3966).S("\" r=\"").V(r_3968).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3970[468], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_804 = Arr();
nextI_805 = 0D;
alive_806 = Arr();
sp_811 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[192], _ln[192], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_752) - 58D)).S(")").End()))), hud_778);
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[193], _ln[193], ((V)("translate(0 0)"))), sp_811), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3641[1265]);
ARC_812 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_813 = (System.Math.PI * 36D);
arc_814 = Fn((V _arrowThis3980, int _argc3971, V st_3977, V w_3978, V o_3979, V _a3976, V[] _rest3972) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[194], _ln[194], ARC_812, ((V)("none")), st_3977, w_3978, ((V)("round"))), (o_3979 is var _t3981 && Truthy(_t3981) ? _t3981 : NewObj(0).V)), sp_811);
}, 3, "", true);
Call(arc_814, V.Undef, ((V)("rgba(60,30,10,0.35)")), ((V)(15D)), Lit(ref _sh[195], _ln[195], ((V)("translate(0 2)"))));
Call(arc_814, V.Undef, ((V)("#6b4426")), ((V)(15D)));
Call(arc_814, V.Undef, ((V)("#ffffff")), ((V)(12D)));
Call(arc_814, V.Undef, ((V)("#6b4426")), ((V)(9D)));
Call(arc_814, V.Undef, ((V)("#7a4e2c")), ((V)(7.5)));
spArc_815 = Call(arc_814, V.Undef, ((V)("#3aa774")), ((V)(7.5)), Lit(ref _sh[196], _ln[196], ((V)("0 999"))));
spSt_816 = Call(arc_814, V.Undef, ((V)("#ffffff")), ((V)(1D)), Lit(ref _sh[197], _ln[197], ((V)("0 999")), ((V)(0.8))));
spSh_817 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[198], _ln[198], ((V)("M-33.5 2A33.5 33.5 0 0 1 33.5 2")), ((V)("none")), ((V)("#ffffff")), ((V)(1.8)), ((V)("round")), ((V)(0.45)), ((V)("0 999"))), sp_811);
spTx_818 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[199], _ln[199], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#5b3418"))), sp_811);
SetC(spTx_818, "textContent", ((V)("0")), ref _ic3641[1266]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[200], _ln[200], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_811), "textContent", ((V)("KM/H")), ref _ic3641[1267]);
tierG_819 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[201], _ln[201], ((V)("translate(0 36)"))), sp_811);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[202], _ln[202], ((V)((-48D))), ((V)((-8D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#6b4426")), ((V)(0.55))), tierG_819);
tierR_820 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[203], _ln[203], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_819);
tierTx_821 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[204], _ln[204], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_819);
spK_822 = (-1D);
spAt_823 = ((V)((-1000000000D)));
nStreak_825 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic3641[1268]), V.Undef, ((V)(9D)))).V, "map", ref _mc3989[469], Fn((V _arrowThis3988, int _argc3982, V _a3984, V _a3985, V _a3986, V _a3987, V[] _rest3983) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[205], _ln[205], ((V)("M0 0H100")), ((V)("#ffffff")), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_777);
}, 0, "", true));
NLINES_826 = 0D;
lines_827 = Arr();
{
double i_3990 = 0;
i_3990 = 0D;
while (true) {
if (!((i_3990 < NLINES_826))) break;
PushC(lines_827, ref _mc3989[473], Lit(ref _sh[207], _ln[207], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[206], _ln[206], ((V)("#ffffff")), ((V)((NumTruthy((i_3990 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_777), ((V)((ToNum(InvokeC(GV("Math", ref _ic3641[1269]), "random", ref _mc3989[470])) * ToNum(W_751)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3641[1270]), "random", ref _mc3989[471])) * ToNum(H_752)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3641[1271]), "random", ref _mc3989[472])) * 0.8)))), ((i_3990 < 6D) ? V.True : V.False)));
i_3990++;
}
}
flash_828 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[208], _ln[208], ((V)((-10D))), ((V)((-10D))), Add(W_751, ((V)(20D))), Add(H_752, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_750);
AU_829 = V.Null;
me_833 = InvokeC(ctx_748, "creature", ref _mc3989[474], GetC(ctx_748, "playerKey", ref _ic3641[1272]), Lit(ref _sh[209], _ln[209], ((V)(58D))));
InvokeC(me_833, "depth", ref _mc3989[475], ((V)(0D)));
C0_834 = Arr(((V)(165D)), ((V)(135D)));
C1_835 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_836 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_837 = Arr(((V)(198D)), ((V)(152D)));
Z0_838 = 0.86;
tNow_839 = ((V)(0D));
friends_840 = V.Null;
pool_841 = V.Null;
dive_842 = V.Null;
WINGED_843 = (!(!(Truthy(((GetC(me_833, "I", ref _ic3641[1273]) is var _t3992 && !Truthy(_t3992) ? _t3992 : GetC(GetC(me_833, "I", ref _ic3641[1274]), "D", ref _ic3641[1275])) is var _t3993 && !Truthy(_t3993) ? _t3993 : GetC(GetC(GetC(me_833, "I", ref _ic3641[1276]), "D", ref _ic3641[1277]), "wing", ref _ic3641[1278]))))) ? V.True : V.False);
HUP_844 = Fn((V _arrowThis4001, int _argc3994, V q_4000, V _a3997, V _a3998, V _a3999, V[] _rest3995) => {
return (Truthy(WINGED_843) ? Lit(ref _sh[210], _ln[210], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_4000) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_4000) * 26D))))))) : Lit(ref _sh[211], _ln[211], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_4000) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_4000) * 13D) + 0.6))))))));
}, 1, "", true);
st_845 = Lit(ref _sh[212], _ln[212], ((V)(0D)), ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), Call(HS_64, V.Undef, ((V)(ST0_55))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_838)), ((V)(0D)), ((V)(ST0_55)), GetI(RIDE0_836, 0), GetI(RIDE0_836, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_846 = FnTup((V _arrowThis4011, int _argc4002, V s_4008, V l_4009, V h_4010, V _a4007, V[] _rest4003) => {
IC[] _ic4013 = _ic;
Tup p_4012 = default;
p_4012 = CallT(Wp_29, V.Undef, s_4008, l_4009, h_4010);
return new Tup(Add(GetC(st_845, "tx", ref _ic4013[1279]), ((V)((ToNum(GetC(st_845, "z", ref _ic4013[1280])) * ToNum(p_4012.Get(0)))))), Add(GetC(st_845, "ty", ref _ic4013[1281]), ((V)((ToNum(GetC(st_845, "z", ref _ic4013[1282])) * ToNum(p_4012.Get(1)))))));
return default;
}, 3, "", true);
pad_847 = V.Null;
warm_849 = 0D;
drag_853 = V.Null;
api_854 = NewObj(15).Put("option", Fn((V _self4014, int _argc4015, V id_4021, V _a4018, V _a4019, V _a4020, V[] _rest4016) => {
MC[] _mc4023 = _mc;
if (_self4014.IsNullish) _self4014 = GlobalV;
look_753 = id_4021;
{
foreach (V _k4022 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_785, "keys", ref _mc4023[476])).V)) {
V i_4024 = default;
i_4024 = _k4022;
Call(dropChunk_801, V.Undef, i_4024);
}
}
Call(buildStatic_803, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self4025, int _argc4026, V _a4028, V _a4029, V _a4030, V _a4031, V[] _rest4027) => {
MC[] _mc4034 = _mc;
IC[] _ic4032 = _ic;
if (_self4025.IsNullish) _self4025 = GlobalV;
look_753 = (GetC(GetC(ctx_748, "G", ref _ic4032[1283]), "_opt", ref _ic4032[1284]) is var _t4033 && Truthy(_t4033) ? _t4033 : look_753);
Call(reset_852, V.Undef);
SetC(st_845, "phase", ((V)("ride")), ref _ic4032[1285]);
SetC(st_845, "t0", tNow_839, ref _ic4032[1286]);
InvokeC(ctx_748, "hint", ref _mc4034[477], ((V)("")));
Call(padOn_848, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc4034[478]);
Call(windOn_830, V.Undef);
Call(GV("setTimeout", ref _ic4032[1289]), V.Undef, Fn((V _arrowThis4051, int _argc4045, V _a4047, V _a4048, V _a4049, V _a4050, V[] _rest4046) => {
MC[] _mc4053 = _mc;
IC[] _ic4052 = _ic;
return ((SEqS(GetC(st_845, "phase", ref _ic4052[1288]), "ride") ? V.True : V.False) is var _t4054 && !Truthy(_t4054) ? _t4054 : InvokeC(ctx_748, "toast", ref _mc4053[480], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_751) / 2D))), ((V)((ToNum(H_752) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self4055, int _argc4056, V p_4062, V _a4059, V _a4060, V _a4061, V[] _rest4057) => {
IC[] _ic4063 = _ic;
if (_self4055.IsNullish) _self4055 = GlobalV;
drag_853 = Lit(ref _sh[213], _ln[213], GetC(p_4062, "x", ref _ic4063[1290]), GetC(p_4062, "y", ref _ic4063[1291]), GetC(st_845, "tgt", ref _ic4063[1292]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self4064, int _argc4065, V p_4071, V _a4068, V _a4069, V _a4070, V[] _rest4066) => {
IC[] _ic4073 = _ic;
double d_4072 = 0;
if (_self4064.IsNullish) _self4064 = GlobalV;
if (!(Truthy(drag_853))) {
return default;
}
d_4072 = ((ToNum(GetC(p_4071, "x", ref _ic4073[1293])) - ToNum(GetC(drag_853, "x", ref _ic4073[1294]))) - (ToNum(GetC(p_4071, "y", ref _ic4073[1295])) - ToNum(GetC(drag_853, "y", ref _ic4073[1296]))));
if ((System.Math.Abs(d_4072) > 26D)) {
Call(lane_851, V.Undef, ((V)(((d_4072 > 0D) ? 1D : (-1D)))));
SetC(drag_853, "x", GetC(p_4071, "x", ref _ic4073[1297]), ref _ic4073[1298]);
SetC(drag_853, "y", GetC(p_4071, "y", ref _ic4073[1299]), ref _ic4073[1300]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self4074, int _argc4075, V _a4077, V _a4078, V _a4079, V _a4080, V[] _rest4076) => {
if (_self4074.IsNullish) _self4074 = GlobalV;
drag_853 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self4081, int _argc4082, V k_4088, V dn_4089, V _a4086, V _a4087, V[] _rest4083) => {
double d_4090 = 0;
if (_self4081.IsNullish) _self4081 = GlobalV;
d_4090 = ((((SEqS(k_4088, "ArrowUp") || SEqS(k_4088, "ArrowRight")) || SEqS(k_4088, "w")) || SEqS(k_4088, "d")) ? 1D : ((((SEqS(k_4088, "ArrowDown") || SEqS(k_4088, "ArrowLeft")) || SEqS(k_4088, "s")) || SEqS(k_4088, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_4090))) {
return default;
}
if (Truthy(dn_4089)) {
Call(lane_851, V.Undef, ((V)(d_4090)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis4097, int _argc4091, V _a4093, V _a4094, V _a4095, V _a4096, V[] _rest4092) => {
MC[] _mc4099 = _mc;
IC[] _ic4098 = _ic;
return Lit(ref _sh[214], _ln[214], GetC(st_845, "phase", ref _ic4098[1301]), ((V)(Round(ToNum(GetC(st_845, "s", ref _ic4098[1302]))))), ((V)(ToNum(InvokeC(GetC(st_845, "l", ref _ic4098[1303]), "toFixed", ref _mc4099[481], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_845, "v", ref _ic4098[1304]), "toFixed", ref _mc4099[482], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_845, "h", ref _ic4098[1305]))))), ((V)(Round(ToNum(GetC(st_845, "top", ref _ic4098[1306]))))), GetC(st_845, "boosts", ref _ic4098[1307]), GetC(st_845, "bonks", ref _ic4098[1308]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_839) - ToNum(GetC(st_845, "t0", ref _ic4098[1309]))) / 1000D))), "toFixed", ref _mc4099[483], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_845, "k", ref _ic4098[1310]), "toFixed", ref _mc4099[484], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_845, "lipV", ref _ic4098[1311]))))), ((V)(ToNum(InvokeC(GetC(st_845, "z", ref _ic4098[1312]), "toFixed", ref _mc4099[485], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self4100, int _argc4101, V k_4107, V _a4104, V _a4105, V _a4106, V[] _rest4102) => {
IC[] _ic4108 = _ic;
if (_self4100.IsNullish) _self4100 = GlobalV;
SetC(st_845, "bot", k_4107, ref _ic4108[1313]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self4109, int _argc4110, V v_4116, V _a4113, V _a4114, V _a4115, V[] _rest4111) => {
IC[] _ic4117 = _ic;
if (_self4109.IsNullish) _self4109 = GlobalV;
SetC(st_845, "v", v_4116, ref _ic4117[1314]);
SetC(st_845, "top", ((V)(Max(ToNum(GetC(st_845, "top", ref _ic4117[1315])), ToNum(v_4116)))), ref _ic4117[1316]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis4124, int _argc4118, V _a4120, V _a4121, V _a4122, V _a4123, V[] _rest4119) => {
MC[] _mc4135 = _mc;
return InvokeC(items_804, "map", ref _mc4135[487], FnTup((V _arrowThis4132, int _argc4125, V q_4131, V _a4128, V _a4129, V _a4130, V[] _rest4126) => {
MC[] _mc4134 = _mc;
IC[] _ic4133 = _ic;
return new Tup(GetC(q_4131, "t", ref _ic4133[1317]), ((V)(Round(ToNum(GetC(q_4131, "s", ref _ic4133[1318]))))), ((V)(ToNum(InvokeC(GetC(q_4131, "l", ref _ic4133[1319]), "toFixed", ref _mc4134[486], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis4142, int _argc4136, V _a4138, V _a4139, V _a4140, V _a4141, V[] _rest4137) => {
return look_753;
}, 0, "_look", true)).Put("_ff", Fn((V _self4143, int _argc4144, V sec_4150, V _a4147, V _a4148, V _a4149, V[] _rest4145) => {
MC[] _mc4156 = _mc;
IC[] _ic4153 = _ic;
double n_4151 = 0;
double tr_4152 = 0;
if (_self4143.IsNullish) _self4143 = GlobalV;
n_4151 = Round((ToNum(sec_4150) * 60D));
tr_4152 = (ToNum(tNow_839) - ToNum(GetC(st_845, "off", ref _ic4153[1320])));
{
double i_4154 = 0;
i_4154 = 0D;
while (true) {
if (!((i_4154 < n_4151))) break;
OpSetC(st_845, "off", 0, ((V)((1000D / 60D))), ref _ic4153[1321]);
InvokeC(api_854, "update", ref _mc4156[488], ((V)((1D / 60D))), ((V)(tr_4152)));
i_4154++;
}
}
return InvokeC(api_854, "_state", ref _mc4156[489]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4157, int _argc4158, V s_4164, V _a4161, V _a4162, V _a4163, V[] _rest4159) => {
MC[] _mc4165 = _mc;
if (_self4157.IsNullish) _self4157 = GlobalV;
InvokeC(me_833, "play", ref _mc4165[490], ((V)((GeN(s_4164, 2D) ? "happy" : "idle"))));
if (Truthy(friends_840)) {
InvokeC(friends_840, "forEach", ref _mc4165[492], Fn((V _arrowThis4173, int _argc4166, V f_4172, V _a4169, V _a4170, V _a4171, V[] _rest4167) => {
MC[] _mc4175 = _mc;
IC[] _ic4174 = _ic;
return InvokeC(GetC(f_4172, "c", ref _ic4174[1322]), "play", ref _mc4175[491], ((V)((GeN(s_4164, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4176, int _argc4177, V _a4179, V _a4180, V _a4181, V _a4182, V[] _rest4178) => {
if (_self4176.IsNullish) _self4176 = GlobalV;
Call(windOff_832, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4183, int _argc4184, V dt_4190, V t_4191, V _a4188, V _a4189, V[] _rest4185) => {
MC[] _mc4206 = _mc;
IC[] _ic4195 = _ic;
V L_4192 = default;
V E_4193 = default;
V fast_4194 = default;
if (_self4183.IsNullish) _self4183 = GlobalV;
t_4191 = Add(t_4191, GetC(st_845, "off", ref _ic4195[1323]));
tNow_839 = t_4191;
L_4192 = GetK(LOOK_68, look_753);
E_4193 = Lit(ref _sh[215], _ln[215], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_845, "phase", ref _ic4195[1324]), "ride") || SEqS(GetC(st_845, "phase", ref _ic4195[1325]), "ramp"))) {
double w_4196 = 0;
double nn_4197 = 0;
double hh_4198 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_845, "s", ref _ic4195[1326])) / ToNum(LEN_57)))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_845, "bot", ref _ic4195[1327]))) {
Call(botSteer_855, V.Undef, t_4191);
}
if (Truthy(GetC(st_845, "key", ref _ic4195[1328]))) {
SetC(st_845, "tgt", Call(cl_18, V.Undef, Add(GetC(st_845, "tgt", ref _ic4195[1329]), ((V)(((ToNum(GetC(st_845, "key", ref _ic4195[1330])) * 2.4) * ToNum(dt_4190))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4195[1331]);
}
w_4196 = ((GtN(GetC(st_845, "stun", ref _ic4195[1332]), 0D) ? 9D : 17D) * ToNum(GetC(L_4192, "steer", ref _ic4195[1333])));
nn_4197 = Max(1D, System.Math.Ceiling((ToNum(dt_4190) / 0.008)));
hh_4198 = (ToNum(dt_4190) / nn_4197);
{
double i_4199 = 0;
i_4199 = 0D;
while (true) {
if (!((i_4199 < nn_4197))) break;
SetC(st_845, "lv", Add((GetC(st_845, "lv", ref _ic4195[1334]) is var _t4201 && Truthy(_t4201) ? _t4201 : ((V)(0D))), ((V)(((((w_4196 * w_4196) * (ToNum(GetC(st_845, "tgt", ref _ic4195[1335])) - ToNum(GetC(st_845, "l", ref _ic4195[1336])))) - ((2D * w_4196) * ToNum((GetC(st_845, "lv", ref _ic4195[1337]) is var _t4202 && Truthy(_t4202) ? _t4202 : ((V)(0D)))))) * hh_4198)))), ref _ic4195[1338]);
OpSetC(st_845, "l", 0, ((V)((ToNum(GetC(st_845, "lv", ref _ic4195[1339])) * hh_4198))), ref _ic4195[1340]);
i_4199++;
}
}
SetC(st_845, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_845, "lv", ref _ic4195[1341])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4195[1342]);
if (LtN(GetC(st_845, "s", ref _ic4195[1343]), SD0_54)) {
SetC(st_845, "v", ((V)(Min(14D, ToNum(Add(GetC(st_845, "v", ref _ic4195[1344]), ((V)((30D * ToNum(dt_4190))))))))), ref _ic4195[1345]);
} else {
if ((LtN(GetC(st_845, "v", ref _ic4195[1346]), (VB_38 + 8D)) && LtN(GetC(st_845, "s", ref _ic4195[1347]), 1000D))) {
SetC(st_845, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_845, "v", ref _ic4195[1348]), ((V)((34D * ToNum(dt_4190))))))))), ref _ic4195[1349]);
} else {
SetC(st_845, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_845, "v", ref _ic4195[1350]))))), ref _ic4195[1351]);
}
}
if (GtN(GetC(st_845, "mud", ref _ic4195[1352]), 0D)) {
SetC(st_845, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_845, "v", ref _ic4195[1353])) - (24D * ToNum(dt_4190)))))), ref _ic4195[1354]);
OpSetC(st_845, "mud", 1, dt_4190, ref _ic4195[1355]);
}
SetC(st_845, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_845, "v", ref _ic4195[1356]))))), ref _ic4195[1357]);
SetC(st_845, "top", ((V)(Max(ToNum(GetC(st_845, "top", ref _ic4195[1358])), ToNum(GetC(st_845, "v", ref _ic4195[1359]))))), ref _ic4195[1360]);
SetC(st_845, "ps", GetC(st_845, "s", ref _ic4195[1361]), ref _ic4195[1362]);
OpSetC(st_845, "s", 0, ((V)(((ToNum(Add(GetC(st_845, "v", ref _ic4195[1363]), ((V)((GtN((GetC(st_845, "nitro", ref _ic4195[1366]) is var _t4204 && Truthy(_t4204) ? _t4204 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_845, "nk", ref _ic4195[1364]) is var _t4203 && Truthy(_t4203) ? _t4203 : ((V)(1D))))) * Pow(ToNum(GetC(st_845, "nitro", ref _ic4195[1365])), 1.5)) : 0D))))) * KV_40) * ToNum(dt_4190)))), ref _ic4195[1367]);
SetC(st_845, "stun", ((V)(Max(0D, (ToNum(GetC(st_845, "stun", ref _ic4195[1368])) - ToNum(dt_4190))))), ref _ic4195[1369]);
SetC(st_845, "boostT", ((V)(Max(0D, (ToNum(GetC(st_845, "boostT", ref _ic4195[1370])) - ToNum(dt_4190))))), ref _ic4195[1371]);
SetC(st_845, "nitro", ((V)(Max(0D, (ToNum((GetC(st_845, "nitro", ref _ic4195[1372]) is var _t4205 && Truthy(_t4205) ? _t4205 : ((V)(0D)))) - ToNum(dt_4190))))), ref _ic4195[1373]);
SetC(st_845, "punch", ((V)(Max(0D, (ToNum(GetC(st_845, "punch", ref _ic4195[1374])) - (ToNum(dt_4190) * 2.5))))), ref _ic4195[1375]);
if ((SEqS(GetC(st_845, "phase", ref _ic4195[1376]), "ride") && (GtN(GetC(st_845, "ha", ref _ic4195[1377]), 0D) || GtN(GetC(st_845, "vh", ref _ic4195[1378]), 0D)))) {
OpSetC(st_845, "vh", 1, ((V)((GA_50 * ToNum(dt_4190)))), ref _ic4195[1379]);
OpSetC(st_845, "ha", 0, ((V)((ToNum(GetC(st_845, "vh", ref _ic4195[1380])) * ToNum(dt_4190)))), ref _ic4195[1381]);
if (LeN(GetC(st_845, "ha", ref _ic4195[1382]), 0D)) {
SetC(st_845, "ha", ((V)(0D)), ref _ic4195[1383]);
SetC(st_845, "vh", ((V)(0D)), ref _ic4195[1384]);
OpSetC(st_845, "v", 0, ((V)(2D)), ref _ic4195[1385]);
InvokeSpread(ctx_748, "burst", new ArrBuilder().Spread(Call(scr_846, V.Undef, GetC(st_845, "s", ref _ic4195[1386]), GetC(st_845, "l", ref _ic4195[1387]), Call(HS_64, V.Undef, GetC(st_845, "s", ref _ic4195[1388])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[216], _ln[216], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4206[493]);
}
}
if ((GeN(GetC(st_845, "s", ref _ic4195[1389]), RS_58) && SEqS(GetC(st_845, "phase", ref _ic4195[1390]), "ride"))) {
Call(padOn_848, V.Undef, ((V)(0D)));
SetC(st_845, "phase", ((V)("ramp")), ref _ic4195[1391]);
SetC(st_845, "ha", ((V)(0D)), ref _ic4195[1392]);
SetC(st_845, "vh", ((V)(0D)), ref _ic4195[1393]);
}
SetC(st_845, "h", Add(Call(HS_64, V.Undef, GetC(st_845, "s", ref _ic4195[1394])), GetC(st_845, "ha", ref _ic4195[1395])), ref _ic4195[1396]);
if ((!(Truthy(GetC(st_845, "toldPool", ref _ic4195[1397]))) && GtN(GetC(st_845, "s", ref _ic4195[1398]), (RS_58 - 2140D)))) {
SetC(st_845, "toldPool", ((V)(1D)), ref _ic4195[1399]);
InvokeC(ctx_748, "toast", ref _mc4206[494], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_751) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_856, V.Undef);
if (Ge(GetC(st_845, "s", ref _ic4195[1400]), LEN_57)) {
Call(launch_857, V.Undef);
}
}
if (SEqS(GetC(st_845, "phase", ref _ic4195[1401]), "fly")) {
Tup p_4207 = default;
OpSetC(st_845, "s", 0, ((V)((ToNum(GetC(st_845, "vs", ref _ic4195[1402])) * ToNum(dt_4190)))), ref _ic4195[1403]);
OpSetC(st_845, "vh", 1, ((V)((GF_51 * ToNum(dt_4190)))), ref _ic4195[1404]);
OpSetC(st_845, "h", 0, ((V)((ToNum(GetC(st_845, "vh", ref _ic4195[1405])) * ToNum(dt_4190)))), ref _ic4195[1406]);
p_4207 = CallT(scr_846, V.Undef, GetC(st_845, "s", ref _ic4195[1407]), GetC(st_845, "l", ref _ic4195[1408]), GetC(st_845, "h", ref _ic4195[1409]));
if (((LtN(p_4207.Get(1), (-90D)) || ((ToNum(t_4191) - ToNum(GetC(st_845, "tf", ref _ic4195[1410]))) > 1300D)) && !(Truthy(GetC(st_845, "tr", ref _ic4195[1411]))))) {
Call(transition_859, V.Undef);
}
}
fast_4194 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_845, "v", ref _ic4195[1412])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if ((!(NumTruthy(warm_849)) && SEqS(GetC(st_845, "phase", ref _ic4195[1413]), "ride"))) {
warm_849 = 1D;
Call(pace_850, V.Undef, ((V)(0D)));
InvokeC(friends_840, "forEach", ref _mc4206[496], Fn((V _arrowThis4215, int _argc4208, V f_4214, V _a4211, V _a4212, V _a4213, V[] _rest4209) => {
MC[] _mc4217 = _mc;
IC[] _ic4216 = _ic;
return InvokeC(GetC(f_4214, "c", ref _ic4216[1414]), "hide", ref _mc4217[495], (true ? V.True : V.False));
}, 1, "", true));
}
if (SEqS(GetC(st_845, "phase", ref _ic4195[1415]), "ready")) {
E_4193 = Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4191) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4191) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4191) / 180D))))));
} else {
if ((SEqS(GetC(st_845, "phase", ref _ic4195[1416]), "ride") || SEqS(GetC(st_845, "phase", ref _ic4195[1417]), "ramp"))) {
V sw_4218 = default;
sw_4218 = (GetC(st_845, "steer", ref _ic4195[1418]) is var _t4219 && Truthy(_t4219) ? _t4219 : ((V)(0D)));
E_4193 = Lit(ref _sh[218], _ln[218], ((V)(1D)), ((V)(((60D + (ToNum(sw_4218) * 25D)) + (ToNum(fast_4194) * 70D)))), ((V)(((60D - (ToNum(sw_4218) * 25D)) + (ToNum(fast_4194) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_845, "v", ref _ic4195[1419])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4194) * 0.5)))), ((V)((ToNum(fast_4194) * 0.35))), ((V)((((-ToNum(sw_4218)) * 13D) + ((FdLibm.Sin((ToNum(t_4191) / 37D)) * ToNum(fast_4194)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_845, "s", ref _ic4195[1420]), SD0_54)) {
Object_assign(E_4193, Lit(ref _sh[219], _ln[219], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4191) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4191) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4191) / 90D)))))));
}
if ((GtN(GetC(st_845, "boostT", ref _ic4195[1421]), 0D) || GtN(GetC(st_845, "ha", ref _ic4195[1422]), 4D))) {
Object_assign(E_4193, Lit(ref _sh[220], _ln[220], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_845, "stun", ref _ic4195[1423]), 0D)) {
double u_4220 = 0;
u_4220 = (ToNum(GetC(st_845, "stun", ref _ic4195[1424])) / 0.6);
Object_assign(E_4193, Lit(ref _sh[221], _ln[221], ((V)(((FdLibm.Sin((ToNum(t_4191) / 40D)) * 12D) * u_4220))), ((V)((0.1 * u_4220))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_845, "mud", ref _ic4195[1425]), 0D)) {
Object_assign(E_4193, Lit(ref _sh[222], _ln[222], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_845, "phase", ref _ic4195[1426]), "fly")) {
double q_4221 = 0;
q_4221 = ((ToNum(t_4191) - ToNum(GetC(st_845, "tf", ref _ic4195[1427]))) / 1000D);
E_4193 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_844, V.Undef, ((V)(q_4221)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4221 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4221 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_845, "phase", ref _ic4195[1428]), "dive")) {
if (Truthy(dive_842)) {
InvokeC(dive_842, "update", ref _mc4206[497], dt_4190, t_4191);
}
return default;
}
if (SEqS(GetC(st_845, "phase", ref _ic4195[1429]), "pool")) {
InvokeC(pool_841, "update", ref _mc4206[498], dt_4190, t_4191);
return default;
}
InvokeC(me_833, "pose", ref _mc4206[499], E_4193);
SetC(st_845, "yaw", Call(lerp_19, V.Undef, GetC(st_845, "yaw", ref _ic4195[1430]), ((V)((58D + (SEqS(GetC(st_845, "phase", ref _ic4195[1432]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_845, "steer", ref _ic4195[1431]) is var _t4222 && Truthy(_t4222) ? _t4222 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4190)) * 6D)))))), ref _ic4195[1433]);
InvokeC(me_833, "yaw", ref _mc4206[500], GetC(st_845, "yaw", ref _ic4195[1434]));
Call(camera_866, V.Undef, dt_4190, t_4191);
Call(place_867, V.Undef, t_4191, dt_4190);
Call(hud__868, V.Undef, dt_4190, t_4191);
Call(windSet_831, V.Undef, GetC(st_845, "v", ref _ic4195[1435]), ((SEqS(GetC(st_845, "phase", ref _ic4195[1436]), "ride") || SEqS(GetC(st_845, "phase", ref _ic4195[1437]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_860 = V.Null;
NOAC_861 = (!(Truthy((GetC(GV("window", ref _ic3641[1438]), "AudioContext", ref _ic3641[1439]) is var _t4223 && Truthy(_t4223) ? _t4223 : GetC(GV("window", ref _ic3641[1440]), "webkitAudioContext", ref _ic3641[1441])))) ? V.True : V.False);
snd_862 = Fn((V _arrowThis4230, int _argc4224, V _a4226, V _a4227, V _a4228, V _a4229, V[] _rest4225) => {
MC[] _mc4232 = _mc;
IC[] _ic4231 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4231[1442]), "getItem", ref _mc4232[501], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4233) {
V e_4234 = default;
e_4234 = Caught(_ex4233);

}
try {
if (!(Truthy(AC2_860))) {
AC2_860 = New((GetC(GV("window", ref _ic4231[1443]), "AudioContext", ref _ic4231[1444]) is var _t4235 && Truthy(_t4235) ? _t4235 : GetC(GV("window", ref _ic4231[1445]), "webkitAudioContext", ref _ic4231[1446])));
}
if (SEqS(GetC(AC2_860, "state", ref _ic4231[1447]), "suspended")) {
InvokeC(AC2_860, "resume", ref _mc4232[502]);
}
} catch (System.Exception _ex4236) {
V e_4237 = default;
e_4237 = Caught(_ex4236);
return V.Null;
}
return AC2_860;
return default;
}, 0, "", true);
friends_840 = InvokeC(InvokeC(ctx_748, "opponent", ref _mc3989[505], ((V)(4D))), "map", ref _mc3989[506], Fn((V _arrowThis4246, int _argc4238, V key_4244, V i_4245, V _a4242, V _a4243, V[] _rest4239) => {
MC[] _mc4248 = _mc;
V c_4247 = default;
c_4247 = InvokeC(ctx_748, "creature", ref _mc4248[503], key_4244, Lit(ref _sh[223], _ln[223], ((V)((SEqN(i_4245, 1D) ? (-20D) : (SEqN(i_4245, 2D) ? 20D : 0D))))));
InvokeC(c_4247, "set", ref _mc4248[504], ((V)((-600D))), ((V)(342D)), ((V)(128D)));
return Lit(ref _sh[224], _ln[224], c_4247, key_4244);
return default;
}, 2, "", true));
Call(pace_850, V.Undef, ((V)(6D)), ((V)(1D)));
Call(reset_852, V.Undef);
Call(camera_866, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_867, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__868, V.Undef, ((V)(0D)), ((V)(0D)));
return api_854;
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
