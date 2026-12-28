// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H118(double d_116) { return ((d_116 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:174), called directly
        static double H1033(double px_1034) { return (px_1034 / 52D); }
        // eo (yg-slide.js:750), called directly
        static double H2575(double x_2507) { return (1D - ((1D - x_2507) * (1D - x_2507))); }
        // r4 (yg-slide.js:504), called directly
        static double H3084(double x_3070) { return (Round((x_3070 * 10000D)) / 10000D); }
        // SMf (yg-slide.js:144), called directly
        static double H3811(double x_3752) { x_3752 = Max(0D, Min(1D, x_3752)); return ((x_3752 * x_3752) * (3D - (2D * x_3752))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1562);
_mc = NewMC(532);
_sh = new Shape[232];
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
new string[] { "bands", "top", "face", "side", "ol", "rim", "gut", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer", "turbo" },
new string[] { "planks", "top", "face", "side", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "orange", "rainbow", "gold", "wood" },
new string[] { "look", "rock", "gnome", "hay", "log", "bucket", "sand", "leaves", "mud", "slick", "gold", "ramp" },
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
new string[] { "transform", "opacity" },
new string[] { "transform" },
new string[] { "q", "u", "p", "vx", "vy", "r" },
new string[] { "c", "f", "g", "src" },
new string[] { "cls", "style" },
new string[] { "cls", "style" },
new string[] { "col", "v" },
new string[] { "lane", "lv", "phase", "s", "l", "tgt", "h", "ha", "vh", "v", "top", "lc", "sc", "stun", "boostT", "punch", "nitro", "inv", "sur", "mud", "boosts", "bonks", "shake", "toldPool", "k", "fan" },
new string[] { "v", "spread" },
new string[] { "col", "v" },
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
new string[] { "opacity" },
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
new string[] { "t", "s", "l" },
new string[] { "sit", "armL", "armR", "lean", "smile" },
new string[] { "col", "v" },
new string[] { "sit", "armL", "armR", "lean", "smile", "sq" },
new string[] { "sit", "armL", "armR", "lean", "smile", "open", "close", "tilt", "ly", "lx" },
new string[] { "armL", "armR", "lean", "smile", "sq" },
new string[] { "armL", "armR", "hap", "open", "smile", "close" },
new string[] { "hap", "open", "smile", "close", "lean", "sq", "tilt" },
new string[] { "tilt", "sq", "armL", "armR", "open", "hap", "smile", "close" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "yaw" },
new string[] { "c", "key" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc4390 = _mc;
IC[] _ic102 = _ic;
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
V GOLDAT_73 = default;
double TURBO_74 = 0;
V ART_75 = default;
V tree_76 = default;
V bush_77 = default;
V flowers_78 = default;
V pinwheel_79 = default;
V sprinkler_80 = default;
V birdhouse_81 = default;
V shed_82 = default;
V haystack_83 = default;
V sunflower_84 = default;
V lounger_85 = default;
V umbrella_86 = default;
V ball_87 = default;
V donut_88 = default;
V fence_89 = default;
V bed_90 = default;
V css_91 = default;
css_91 = Fn((V _self92, int _argc93, V _a95, V _a96, V _a97, V _a98, V[] _rest94) => {
MC[] _mc101 = _mc;
IC[] _ic100 = _ic;
V st_99 = default;
if (_self92.IsNullish) _self92 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic100[0]), "getElementById", ref _mc101[0], ((V)("ygs-css"))))) {
return default;
}
st_99 = InvokeC(GV("document", ref _ic100[1]), "createElement", ref _mc101[1], ((V)("style")));
SetC(st_99, "id", ((V)("ygs-css")), ref _ic100[2]);
SetC(st_99, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())), ref _ic100[3]);
InvokeC(GetC(GV("document", ref _ic100[4]), "head", ref _ic100[5]), "appendChild", ref _mc101[2], st_99);
return default;
}, 0, "css", false);
YG_16 = GetC(GV("window", ref _ic102[6]), "YardGames", ref _ic102[7]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic102[8]))))) {
return Call(GV("setTimeout", ref _ic102[9]), V.Undef, go_8, ((V)(30D)));
}
{ V _t103 = YG_16;
if (_t103.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t103));
{ V _t104 = Get(_t103, "S");
S_17 = _t104; }
{ V _t105 = Get(_t103, "cl");
cl_18 = _t105; }
{ V _t106 = Get(_t103, "lerp");
lerp_19 = _t106; }
{ V _t107 = Get(_t103, "r2");
r2_20 = _t107; }
{ V _t108 = Get(_t103, "SFX");
SFX_21 = _t108; }
{ V _t109 = Get(_t103, "TAU");
TAU_22 = _t109; } }
rad_23 = Fn((V _arrowThis117, int _argc110, V d_116, V _a113, V _a114, V _a115, V[] _rest111) => {
return ((V)(((ToNum(d_116) * System.Math.PI) / 180D)));
}, 1, "", true);
FA_24 = H118(17D);
LA_25 = H118((-40D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 143D;
Wp_29 = FnTup((V _arrowThis128, int _argc119, V s_125, V l_126, V h_127, V _a124, V[] _rest120) => {
return new Tup(((V)(((ToNum(s_125) * ToNum(F_26.Get(0))) + ((ToNum(l_126) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_125) * ToNum(F_26.Get(1))) + ((ToNum(l_126) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_127 is var _t129 && Truthy(_t129) ? _t129 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis137, int _argc130, V p_136, V _a133, V _a134, V _a135, V[] _rest131) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_136, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_136, 1))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis147, int _argc138, V ds_144, V lp_145, V h_146, V _a143, V[] _rest139) => {
return new Tup(((V)(((ToNum(ds_144) * ToNum(F_26.Get(0))) + (ToNum(lp_145) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_144) * ToNum(F_26.Get(1))) + (ToNum(lp_145) * ToNum(LV_27.Get(1)))) - ToNum((h_146 is var _t148 && Truthy(_t148) ? _t148 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis156, int _argc149, V pts_155, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc157 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_155, "map", ref _mc157[3], P2_30), "join", ref _mc157[4], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis170, int _argc158, V s0_164, V s1_165, V l0_166, V l1_167, V[] _rest159) => {
V h0_168 = default;
V h1_169 = default;
h0_168 = (_argc158 > 4 ? _rest159[0] : V.Undef);
h1_169 = (_argc158 > 5 ? _rest159[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_164, l0_166, h0_168), Call(Wp_29, V.Undef, s1_165, l0_166, (h1_169.IsNullish ? h0_168 : h1_169)), Call(Wp_29, V.Undef, s1_165, l1_167, (h1_169.IsNullish ? h0_168 : h1_169)), Call(Wp_29, V.Undef, s0_164, l1_167, h0_168)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis177, int _argc171, V _a173, V _a174, V _a175, V _a176, V[] _rest172) => {
double a_178 = 0;
double b_179 = 0;
double c_180 = 0;
double m_181 = 0;
double d_182 = 0;
a_178 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_179 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_180 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_181 = ((a_178 + c_180) / 2D);
d_182 = System.Math.Sqrt(((((a_178 - c_180) * (a_178 - c_180)) / 4D) + (b_179 * b_179)));
return Lit(ref _sh[0], _ln[0], ((V)(System.Math.Sqrt((m_181 + d_182)))), ((V)(System.Math.Sqrt((m_181 - d_182)))), Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_179), (a_178 - c_180)) / 2D) * 180D) / System.Math.PI)))));
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis193, int _argc183, V x_189, V y_190, V r_191, V a_192, V[] _rest184) => {
IC[] _ic194 = _ic;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_189)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_190)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_191) * ToNum(GetC(EL_34, "kx", ref _ic194[10]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_191) * ToNum(GetC(EL_34, "ky", ref _ic194[11]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic194[12])).S(" ").V(Call(r2_20, V.Undef, x_189)).S(" ").V(Call(r2_20, V.Undef, y_190)).S(")\" ").V((a_192 is var _t195 && Truthy(_t195) ? _t195 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis206, int _argc196, V hs_202, V wp_203, V wob_204, V sd_205, V[] _rest197) => {
MC[] _mc213 = _mc;
V pts_207 = default;
JsStrBuf d_208 = null;
pts_207 = Arr();
{
double i_209 = 0;
i_209 = 0D;
while (true) {
if (!((i_209 < 18D))) break;
double t_211 = 0;
double k_212 = 0;
t_211 = ((i_209 / 18D) * ToNum(TAU_22));
k_212 = ((1D + ((ToNum(wob_204) * FdLibm.Sin(ToNum(Add(((V)((t_211 * 3D))), sd_205)))) * 0.6)) + ((ToNum(wob_204) * FdLibm.Sin(((t_211 * 5D) + (ToNum(sd_205) * 2D)))) * 0.4));
PushC(pts_207, ref _mc213[5], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_211) * ToNum(hs_202)) * k_212))), ((V)(((FdLibm.Sin(t_211) * ToNum(wp_203)) * k_212))), ((V)(0D))));
i_209++;
}
}
d_208 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetI(pts_207, 0))).End());
{
double i_214 = 0;
i_214 = 0D;
while (true) {
if (!(Lt(((V)(i_214)), GetLen(pts_207)))) break;
V a_216 = default;
V b_217 = default;
V m_218 = default;
a_216 = GetIdx(pts_207, i_214);
b_217 = GetIdx(pts_207, ((i_214 + 1D) % ToNum(GetLen(pts_207))));
m_218 = Arr(((V)((ToNum(Add(GetI(a_216, 0), GetI(b_217, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_216, 1), GetI(b_217, 1))) / 2D))));
d_208.S("Q").V(Call(P2_30, V.Undef, a_216)).S(" ").V(Call(P2_30, V.Undef, m_218));
i_214++;
}
}
return ((V)(string.Concat(d_208.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis226, int _argc219, V sd_225, V _a222, V _a223, V _a224, V[] _rest220) => {
return Fn((V _arrowThis233, int _argc227, V _a229, V _a230, V _a231, V _a232, V[] _rest228) => {
return ((V)((ToNum((sd_225 = ((V)((((ToNum(sd_225) * 9301D) + 49297D) % 233280D))))) / 233280D)));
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
setLen_60 = Fn((V _arrowThis241, int _argc234, V n_240, V _a237, V _a238, V _a239, V[] _rest235) => {
double f_242 = 0;
LEN_57 = (n_240 is var _t243 && Truthy(_t243) ? _t243 : ((V)(43200D)));
RS_58 = (ToNum(LEN_57) - 370D);
f_242 = (ToNum(LEN_57) / 43200D);
SECT_59 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)((7400D * f_242))), ((V)("garden"))), Arr(((V)((16500D * f_242))), ((V)("farm"))), Arr(((V)((26000D * f_242))), ((V)("sprinkle"))), Arr(((V)((35000D * f_242))), ((V)("final"))));
return default;
}, 1, "", true);
secAt_61 = Fn((V _arrowThis251, int _argc244, V s_250, V _a247, V _a248, V _a249, V[] _rest245) => {
V n_252 = default;
n_252 = ((V)("meadow"));
{
foreach (V _k253 in new JsIter(SECT_59)) {
V a_254 = default;
V b_255 = default;
{ V _t256 = ListOf(_k253);
{ V _t257 = GetIdx(_t256, 0D);
a_254 = _t257; }
{ V _t258 = GetIdx(_t256, 1D);
b_255 = _t258; }
}
if (Ge(s_250, a_254)) {
n_252 = b_255;
}
}
}
return n_252;
return default;
}, 1, "", true);
HT_62 = 700D;
DS1_63 = 8840D;
HS_64 = Fn((V _arrowThis266, int _argc259, V s_265, V _a262, V _a263, V _a264, V[] _rest260) => {
return ((V)((GtN(s_265, RS_58) ? (SH_48 + (RH_47 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_265) - RS_58) / (ToNum(LEN_57) - RS_58)))), ((V)(0D)), ((V)(1D)))), 2D))) : (LeN(s_265, SD0_54) ? HT_62 : (GeN(s_265, DS1_63) ? SH_48 : (SH_48 + ((HT_62 - SH_48) * (0.5 + (0.5 * FdLibm.Cos(((System.Math.PI * (ToNum(s_265) - SD0_54)) / (DS1_63 - SD0_54))))))))))));
}, 1, "", true);
TIERS_65 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_66 = Fn((V _arrowThis274, int _argc267, V v_273, V _a270, V _a271, V _a272, V[] _rest268) => {
V t_275 = default;
v_273 = ((V)(Round(ToNum(v_273))));
t_275 = GetI(TIERS_65, 0);
{
foreach (V _k276 in new JsIter(TIERS_65)) {
V q_277 = default;
q_277 = _k276;
if (Ge(v_273, GetI(q_277, 0))) {
t_275 = q_277;
}
}
}
return t_275;
return default;
}, 1, "", true);
DEF_67 = Lit(ref _sh[12], _ln[12], Lit(ref _sh[1], _ln[1], ((V)(18D)), ((V)(0.3)), ((V)(26D)), ((V)("hard"))), Lit(ref _sh[2], _ln[2], ((V)(12D)), ((V)(0.24)), ((V)(46D)), ((V)("hard"))), Lit(ref _sh[3], _ln[3], ((V)(20D)), ((V)(0.3)), ((V)(30D)), ((V)("hard"))), Lit(ref _sh[4], _ln[4], ((V)(16D)), ((V)(0.95)), ((V)(28D)), ((V)("hard"))), Lit(ref _sh[5], _ln[5], ((V)(12D)), ((V)(0.2)), ((V)(22D)), ((V)("soft"))), Lit(ref _sh[6], _ln[6], ((V)(18D)), ((V)(0.3)), ((V)(12D)), ((V)("soft"))), Lit(ref _sh[7], _ln[7], ((V)(20D)), ((V)(0.3)), ((V)(10D)), ((V)("soft"))), Lit(ref _sh[8], _ln[8], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("mud")), ((V)(1D))), Lit(ref _sh[9], _ln[9], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("boost")), ((V)(1D))), Lit(ref _sh[10], _ln[10], ((V)(30D)), ((V)(0.3)), ((V)(3D)), ((V)("gold")), ((V)(1D))), Lit(ref _sh[11], _ln[11], ((V)(40D)), ((V)(0.87)), ((V)(30D)), ((V)("ramp")), ((V)(1D))));
{
foreach (V _k278 in ForInKeys(DEF_67)) {
V k_279 = default;
k_279 = _k278;
if (LtN(GetC(GetK(DEF_67, k_279), "hw", ref _ic102[13]), 0.9)) {
OpSetC(GetK(DEF_67, k_279), "hw", 2, ((V)((80D / HW_28))), ref _ic102[14]);
}
}
}
Object_assign(GetC(DEF_67, "sand", ref _ic102[15]), Lit(ref _sh[13], _ln[13], ((V)(26D)), ((V)((30D / HW_28))), ((V)(11D))));
Object_assign(GetC(DEF_67, "leaves", ref _ic102[16]), Lit(ref _sh[14], _ln[14], ((V)(26D)), ((V)((30D / HW_28))), ((V)(8D))));
Object_assign(GetC(DEF_67, "bucket", ref _ic102[17]), Lit(ref _sh[15], _ln[15], ((V)(25D)), ((V)((28D / HW_28))), ((V)(9D))));
Object_assign(GetC(DEF_67, "slick", ref _ic102[18]), Lit(ref _sh[16], _ln[16], ((V)(0.24))));
Object_assign(GetC(DEF_67, "mud", ref _ic102[19]), Lit(ref _sh[17], _ln[17], ((V)(0.22))));
Object_assign(GetC(DEF_67, "gold", ref _ic102[20]), Lit(ref _sh[18], _ln[18], ((V)(102D)), ((V)(0.27))));
Object_assign(GetC(DEF_67, "ramp", ref _ic102[21]), Lit(ref _sh[19], _ln[19], ((V)(48D)), ((V)(36D))));
LOOK_68 = Lit(ref _sh[24], _ln[24], Lit(ref _sh[20], _ln[20], Arr(((V)("#fb8a52")), ((V)("#ff9660")), ((V)("#ff9d68")), ((V)("#ff9d68")), ((V)("#ff9660")), ((V)("#fb8a52"))), ((V)("#fff3c4")), ((V)("#ffbf3d")), ((V)("#e99a2a")), ((V)("#b9741c")), ((V)("#4b3b22")), ((V)("#ffffff")), ((V)("#ffd46a")), ((V)("#e66a35")), ((V)("#fff1e6")), ((V)("#ffc94a")), ((V)("#d5dade")), ((V)("#7d8690")), ((V)(0.8)), ((V)(0.45)), ((V)(1D)), ((V)(1D)), ((V)(1.05))), Lit(ref _sh[21], _ln[21], Arr(((V)("#f59aa0")), ((V)("#f8b47c")), ((V)("#f6d77c")), ((V)("#a0d58c")), ((V)("#88c4ec")), ((V)("#b5a3e6"))), ((V)("#fffaf1")), ((V)("#ece6f4")), ((V)("#dad2ea")), ((V)("#b8afd2")), ((V)("#4b3b22")), ((V)("#fffaf1")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffc94a")), ((V)("#f4efe6")), ((V)("#9a92b0")), ((V)(1D)), ((V)(1D)), ((V)(1.1))), Lit(ref _sh[22], _ln[22], Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e"))), ((V)("#fff2c0")), ((V)("#e8b43a")), ((V)("#cf9a24")), ((V)("#4b3b22")), ((V)("#ffffff")), ((V)("#fff2c0")), ((V)("#fff6d0")), ((V)("#ffffff")), ((V)("#f3d27a")), ((V)("#f4f6fb")), ((V)("#b9a060")), ((V)(1.12)), ((V)(1D)), ((V)(1D)), Arr(((V)("#ff6a1a")), ((V)("#fff8dc")), ((V)("#ffb070")))), Lit(ref _sh[23], _ln[23], Arr(((V)("#d9a066")), ((V)("#cd9358"))), ((V)("#e8b67c")), ((V)("#b47740")), ((V)("#9a6232")), ((V)("#9a6232")), ((V)("#fff2dc")), ((V)("#e2ad74")), ((V)("#a46c3a")), ((V)("#6b4426")), ((V)(1D)), ((V)(0.85)), ((V)(1D))));
ICON_69 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
pOv_70 = Fn((V _arrowThis293, int _argc280, V a_286, V b_287, V h_288, V ds_289, V[] _rest281) => {
MC[] _mc304 = _mc;
V p_294 = default;
JsStrBuf d_295 = null;
V dl_290 = default;
V wob_291 = default;
V sd_292 = default;
dl_290 = (_argc280 > 4 ? _rest281[0] : V.Undef);
wob_291 = (_argc280 > 5 ? _rest281[1] : V.Undef);
sd_292 = (_argc280 > 6 ? _rest281[2] : V.Undef);
p_294 = Arr();
{
double i_296 = 0;
i_296 = 0D;
while (true) {
if (!((i_296 < 16D))) break;
double q_298 = 0;
double k_299 = 0;
q_298 = ((i_296 / 16D) * ToNum(TAU_22));
k_299 = (1D + (ToNum((wob_291 is var _t300 && Truthy(_t300) ? _t300 : ((V)(0D)))) * FdLibm.Sin(ToNum(Add(((V)((q_298 * 3D))), (sd_292 is var _t301 && Truthy(_t301) ? _t301 : ((V)(0D))))))));
PushC(p_294, ref _mc304[6], Call(G3_31, V.Undef, Add((ds_289 is var _t302 && Truthy(_t302) ? _t302 : ((V)(0D))), ((V)(((FdLibm.Cos(q_298) * ToNum(a_286)) * k_299)))), Add((dl_290 is var _t303 && Truthy(_t303) ? _t303 : ((V)(0D))), ((V)(((FdLibm.Sin(q_298) * ToNum(b_287)) * k_299)))), h_288));
i_296++;
}
}
d_295 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(GetI(p_294, 15), 0), GetI(GetI(p_294, 0), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetI(p_294, 15), 1), GetI(GetI(p_294, 0), 1))) / 2D)))))).End());
{
double i_305 = 0;
i_305 = 0D;
while (true) {
if (!((i_305 < 16D))) break;
V q_307 = default;
V n_308 = default;
q_307 = GetIdx(p_294, i_305);
n_308 = GetIdx(p_294, ((i_305 + 1D) % 16D));
d_295.S("Q").V(Call(P2_30, V.Undef, q_307)).S(" ").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(q_307, 0), GetI(n_308, 0))) / 2D))), ((V)((ToNum(Add(GetI(q_307, 1), GetI(n_308, 1))) / 2D))))));
i_305++;
}
}
return ((V)(string.Concat(d_295.Str, "Z")));
return default;
}, 7, "", true);
pRr_71 = Fn((V _arrowThis319, int _argc309, V a_315, V b_316, V h_317, V r_318, V[] _rest310) => {
V P_320 = default;
P_320 = Fn((V _arrowThis329, int _argc321, V x_327, V y_328, V _a325, V _a326, V[] _rest322) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, x_327, y_328, h_317));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(P_320, V.Undef, Add(((V)((-ToNum(a_315)))), r_318), ((V)((-ToNum(b_316)))))).S("L").V(Call(P_320, V.Undef, ((V)((ToNum(a_315) - ToNum(r_318)))), ((V)((-ToNum(b_316)))))).S("Q").V(Call(P_320, V.Undef, a_315, ((V)((-ToNum(b_316)))))).S(" ").V(Call(P_320, V.Undef, a_315, Add(((V)((-ToNum(b_316)))), r_318))).S("L").V(Call(P_320, V.Undef, a_315, ((V)((ToNum(b_316) - ToNum(r_318)))))).S("Q").V(Call(P_320, V.Undef, a_315, b_316)).S(" ").V(Call(P_320, V.Undef, ((V)((ToNum(a_315) - ToNum(r_318)))), b_316)).S("L").V(Call(P_320, V.Undef, Add(((V)((-ToNum(a_315)))), r_318), b_316)).S("Q").V(Call(P_320, V.Undef, ((V)((-ToNum(a_315)))), b_316)).S(" ").V(Call(P_320, V.Undef, ((V)((-ToNum(a_315)))), ((V)((ToNum(b_316) - ToNum(r_318)))))).S("L").V(Call(P_320, V.Undef, ((V)((-ToNum(a_315)))), Add(((V)((-ToNum(b_316)))), r_318))).S("Q").V(Call(P_320, V.Undef, ((V)((-ToNum(a_315)))), ((V)((-ToNum(b_316)))))).S(" ").V(Call(P_320, V.Undef, Add(((V)((-ToNum(a_315)))), r_318), ((V)((-ToNum(b_316)))))).S("Z").End()));
return default;
}, 4, "", true);
pth_72 = Fn((V _arrowThis338, int _argc330, V pts_336, V a_337, V _a334, V _a335, V[] _rest331) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, pts_336)).S("\" ").V(a_337).S("/>").End()));
}, 2, "", true);
GOLDAT_73 = Arr(((V)((-87D))), ((V)((-29D))), ((V)(29D)), ((V)(87D)));
TURBO_74 = 3D;
ART_75 = Lit(ref _sh[25], _ln[25], ((V)("orange")), Fn((V _arrowThis345, int _argc339, V _a341, V _a342, V _a343, V _a344, V[] _rest340) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true), Fn((V _arrowThis352, int _argc346, V _a348, V _a349, V _a350, V _a351, V[] _rest347) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true), Fn((V _arrowThis359, int _argc353, V _a355, V _a356, V _a357, V _a358, V[] _rest354) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true), Fn((V _arrowThis366, int _argc360, V _a362, V _a363, V _a364, V _a365, V[] _rest361) => {
double x_367 = 0;
V a_368 = default;
V b_369 = default;
V Ln_370 = default;
x_367 = (HW_28 * 0.86);
a_368 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((-x_367))), ((V)(15D)));
b_369 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(x_367)), ((V)(15D)));
Ln_370 = Fn((V _arrowThis382, int _argc371, V p_377, V q_378, V c_379, V w_380, V[] _rest372) => {
V o_381 = default;
o_381 = (_argc371 > 4 ? _rest372[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, p_377)).S("L").V(Call(P2_30, V.Undef, q_378)).S("\" stroke=\"").V(c_379).S("\" stroke-width=\"").V(w_380).S("\" stroke-linecap=\"round\"").V((o_381 is var _t383 && Truthy(_t383) ? _t383 : ((V)("")))).S("/>").End()));
}, 5, "", true);
return ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-14D))), ((V)((-x_367))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)((-x_367))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)(x_367)), ((V)(0D))), Call(G3_31, V.Undef, ((V)((-14D))), ((V)(x_367)), ((V)(0D)))), ((V)("fill=\"#2d4a22\" opacity=\"0.18\""))), Call(Ln_370, V.Undef, a_368, b_369, ((V)("#6b3f1e")), ((V)(32D)))), Call(Ln_370, V.Undef, a_368, b_369, ((V)("#a46c3a")), ((V)(25D)))), Call(Ln_370, V.Undef, Arr(Add(GetI(a_368, 0), ((V)(3D))), ((V)((ToNum(GetI(a_368, 1)) - 9D)))), Arr(((V)((ToNum(GetI(b_369, 0)) - 3D))), ((V)((ToNum(GetI(b_369, 1)) - 9D)))), ((V)("#c48a52")), ((V)(5D)))), Call(Ln_370, V.Undef, Arr(Add(GetI(a_368, 0), ((V)(6D))), Add(GetI(a_368, 1), ((V)(5D)))), Arr(((V)((ToNum(GetI(b_369, 0)) - 6D))), Add(GetI(b_369, 1), ((V)(5D)))), ((V)("#7a4a26")), ((V)(2.2)), ((V)(" opacity=\"0.7\""))))).S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_368, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_368, 1))).S("\" rx=\"11\" ry=\"15.5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_368)).S(")\" fill=\"#f0c98e\" stroke=\"#6b3f1e\" stroke-width=\"2.4\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_368, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_368, 1))).S("\" rx=\"6\" ry=\"9\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_368)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.6\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_369, 0)) - 22D))), ((V)((ToNum(GetI(b_369, 1)) - 13D)))))).S("q4 -12 12 -10\" stroke=\"#6fbf55\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_369, 0)) - 9D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_369, 1)) - 26D))))).S("\" rx=\"5\" ry=\"3\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true), Fn((V _arrowThis390, int _argc384, V _a386, V _a387, V _a388, V _a389, V[] _rest385) => {
MC[] _mc415 = _mc;
double R0_391 = 0;
double R1_392 = 0;
double H_393 = 0;
double n_394 = 0;
V A_395 = default;
JsStrBuf s_396 = null;
V hl_397 = default;
R0_391 = 27D;
R1_392 = 11D;
H_393 = 9D;
n_394 = 10D;
A_395 = FnTup((V _arrowThis407, int _argc398, V r_404, V q_405, V h_406, V _a403, V[] _rest399) => {
return CallT(G3_31, V.Undef, ((V)((FdLibm.Cos(ToNum(q_405)) * ToNum(r_404)))), ((V)((FdLibm.Sin(ToNum(q_405)) * ToNum(r_404)))), h_406);
}, 3, "", true);
s_396 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)((R0_391 + 3D))), ((V)((R0_391 + 3D))), ((V)(0D)), ((V)(4D)), ((V)(0D)))).S("\" fill=\"#2d4a22\" opacity=\"0.15\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(R0_391)), ((V)(R0_391)), ((V)(0D)))).S("\" fill=\"#b8324a\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(R0_391)), ((V)(R0_391)), ((V)((H_393 * 0.55))))).S("\" fill=\"#d94a5e\"/>").End());
{
double i_408 = 0;
i_408 = 0D;
while (true) {
if (!((i_408 < n_394))) break;
double q0_410 = 0;
double q1_411 = 0;
V p_412 = default;
q0_410 = ((i_408 / n_394) * ToNum(TAU_22));
q1_411 = (((i_408 + 1D) / n_394) * ToNum(TAU_22));
p_412 = Arr();
{
double k_413 = 0;
k_413 = 0D;
while (true) {
if (!((k_413 <= 3D))) break;
PushC(p_412, ref _mc415[7], Call(A_395, V.Undef, ((V)((R0_391 - 1D))), ((V)((q0_410 + (((q1_411 - q0_410) * k_413) / 3D)))), ((V)(H_393))));
k_413++;
}
}
{
double k_416 = 0;
k_416 = 3D;
while (true) {
if (!((k_416 >= 0D))) break;
PushC(p_412, ref _mc415[8], Call(A_395, V.Undef, ((V)(R1_392)), ((V)((q0_410 + (((q1_411 - q0_410) * k_416) / 3D)))), ((V)(H_393))));
k_416--;
}
}
s_396.V(Call(pth_72, V.Undef, p_412, ((V)(string.Concat("fill=\"", (NumTruthy(((double)(ToInt32(i_408) & ToInt32(1D)))) ? "#ffffff" : "#ff5a6e"), "\"")))));
i_408++;
}
}
hl_397 = Arr();
{
double k_418 = 0;
k_418 = 0D;
while (true) {
if (!((k_418 <= 6D))) break;
PushC(hl_397, ref _mc415[9], Call(A_395, V.Undef, ((V)((R0_391 * 0.7))), ((V)((2.3 + (k_418 * 0.22)))), ((V)((H_393 + 0.6)))));
k_418++;
}
}
return ((V)(JsStrBuf.Begin().S(s_396.Str).S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(R1_392)), ((V)(R1_392)), ((V)(H_393)))).S("\" fill=\"#000000\" opacity=\"0.12\"/><path d=\"M").V(InvokeC(InvokeC(hl_397, "map", ref _mc415[10], P2_30), "join", ref _mc415[11], ((V)("L")))).S("\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.75\"/>").End()));
return default;
}, 0, "bucket", true), Fn((V _arrowThis427, int _argc420, V it_426, V _a423, V _a424, V _a425, V[] _rest421) => {
MC[] _mc444 = _mc;
IC[] _ic429 = _ic;
double sd_428 = 0;
sd_428 = (ToNum(GetC(it_426, "s", ref _ic429[22])) % 7D);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(sd_428)))).S("\" fill=\"#d6ad60\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(25D)), ((V)(26D)), ((V)(5D)), ((V)((-1D))), ((V)(0D)), ((V)(0.12)), ((V)((sd_428 + 1D))))).S("\" fill=\"#ecca80\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(16D)), ((V)(17D)), ((V)(9D)), ((V)((-3D))), ((V)((-2D))), ((V)(0.15)), ((V)((sd_428 + 2D))))).S("\" fill=\"#f6dea0\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(7D)), ((V)(7D)), ((V)(11D)), ((V)((-5D))), ((V)((-4D))))).S("\" fill=\"#fff0c8\" opacity=\"0.9\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(12D)), ((V)((-14D))), ((V)(3D))), Arr(((V)((-14D))), ((V)(10D)), ((V)(2D))), Arr(((V)(6D)), ((V)(18D)), ((V)(4D))), Arr(((V)((-6D))), ((V)((-20D))), ((V)(1D))), Arr(((V)(20D)), ((V)(6D)), ((V)(1D)))), "map", ref _mc444[12], Fn((V _arrowThis443, int _argc430, V _a432, V _a433, V _a434, V _a435, V[] _rest431) => {
V x_438 = default;
V y_440 = default;
V h_442 = default;
{ V _t436 = ListOf(_a432);
{ V _t437 = GetIdx(_t436, 0D);
x_438 = _t437; }
{ V _t439 = GetIdx(_t436, 1D);
y_440 = _t439; }
{ V _t441 = GetIdx(_t436, 2D);
h_442 = _t441; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(2.2)), ((V)(2.2)), h_442, x_438, y_440)).S("\" fill=\"#b98a46\"/>").End()));
}, 1, "", true)), "join", ref _mc444[13], ((V)("")))).End()));
return default;
}, 1, "sand", true), Fn((V _arrowThis451, int _argc445, V _a447, V _a448, V _a449, V _a450, V[] _rest446) => {
MC[] _mc482 = _mc;
JsStrBuf s_452 = null;
s_452 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_70, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.12)), ((V)(2D)))).S("\" fill=\"#a9502a\" opacity=\"0.9\"/><path d=\"").V(Call(pOv_70, V.Undef, ((V)(23D)), ((V)(24D)), ((V)(4D)), ((V)((-2D))), ((V)(0D)), ((V)(0.15)), ((V)(4D)))).S("\" fill=\"#c95f2c\"/>").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-12D))), ((V)(0.4)), ((V)("#ff9a3a")), ((V)(5D))), Arr(((V)(8D)), ((V)((-16D))), ((V)(1.9)), ((V)("#ffcf3a")), ((V)(6D))), Arr(((V)(16D)), ((V)(4D)), ((V)(2.6)), ((V)("#e8623a")), ((V)(5D))), Arr(((V)((-4D))), ((V)(14D)), ((V)(0.9)), ((V)("#ffb84a")), ((V)(6D))), Arr(((V)(2D)), ((V)((-2D))), ((V)(2.2)), ((V)("#d9482a")), ((V)(8D))), Arr(((V)((-18D))), ((V)(6D)), ((V)(1.4)), ((V)("#ffd84a")), ((V)(4D))), Arr(((V)(12D)), ((V)(18D)), ((V)(0.2)), ((V)("#ff8a3a")), ((V)(4D))), Arr(((V)((-8D))), ((V)((-24D))), ((V)(2.9)), ((V)("#e8623a")), ((V)(3D))), Arr(((V)(20D)), ((V)((-10D))), ((V)(1.1)), ((V)("#ffb84a")), ((V)(5D)))), "forEach", ref _mc482[14], Fn((V _arrowThis470, int _argc453, V _a455, V _a456, V _a457, V _a458, V[] _rest454) => {
Tup u_471 = default;
V P_472 = default;
V x_461 = default;
V y_463 = default;
V a_465 = default;
V c_467 = default;
V h_469 = default;
{ V _t459 = ListOf(_a455);
{ V _t460 = GetIdx(_t459, 0D);
x_461 = _t460; }
{ V _t462 = GetIdx(_t459, 1D);
y_463 = _t462; }
{ V _t464 = GetIdx(_t459, 2D);
a_465 = _t464; }
{ V _t466 = GetIdx(_t459, 3D);
c_467 = _t466; }
{ V _t468 = GetIdx(_t459, 4D);
h_469 = _t468; }
}
u_471 = new Tup(((V)(FdLibm.Cos(ToNum(a_465)))), ((V)(FdLibm.Sin(ToNum(a_465)))));
P_472 = Fn((V _arrowThis481, int _argc473, V p_479, V q_480, V _a477, V _a478, V[] _rest474) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((ToNum(Add(x_461, ((V)((ToNum(u_471.Get(0)) * ToNum(p_479)))))) - (ToNum(u_471.Get(1)) * ToNum(q_480))))), Add(Add(y_463, ((V)((ToNum(u_471.Get(1)) * ToNum(p_479))))), ((V)((ToNum(u_471.Get(0)) * ToNum(q_480))))), h_469));
}, 2, "", true);
s_452.S("<path d=\"M").V(Call(P_472, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Q").V(Call(P_472, V.Undef, ((V)((-2D))), ((V)(6D)))).S(" ").V(Call(P_472, V.Undef, ((V)(10D)), ((V)(0D)))).S("Q").V(Call(P_472, V.Undef, ((V)((-2D))), ((V)((-6D))))).S(" ").V(Call(P_472, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Z\" fill=\"").V(c_467).S("\" stroke=\"#8a3416\" stroke-width=\"0.9\"/><path d=\"M").V(Call(P_472, V.Undef, ((V)((-9D))), ((V)(0D)))).S("L").V(Call(P_472, V.Undef, ((V)(9D)), ((V)(0D)))).S("\" stroke=\"#8a3416\" stroke-width=\"0.8\" opacity=\"0.6\"/>");
return default;
}, 1, "", true));
return ((V)(s_452.Str));
return default;
}, 0, "leaves", true), Fn((V _arrowThis490, int _argc483, V it_489, V _a486, V _a487, V _a488, V[] _rest484) => {
IC[] _ic491 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_67, "mud", ref _ic491[23]), "hs", ref _ic491[24]), ((V)((ToNum(GetC(GetC(DEF_67, "mud", ref _ic491[25]), "hw", ref _ic491[26])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_489, "s", ref _ic491[27])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_67, "mud", ref _ic491[28]), "hs", ref _ic491[29])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_67, "mud", ref _ic491[30]), "hw", ref _ic491[31])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_489, "s", ref _ic491[32])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true), Fn((V _arrowThis499, int _argc492, V it_498, V _a495, V _a496, V _a497, V[] _rest493) => {
IC[] _ic500 = _ic;
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_67, "slick", ref _ic500[33]), "hs", ref _ic500[34]), ((V)((ToNum(GetC(GetC(DEF_67, "slick", ref _ic500[35]), "hw", ref _ic500[36])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_498, "s", ref _ic500[37])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true), Fn((V _arrowThis507, int _argc501, V _a503, V _a504, V _a505, V _a506, V[] _rest502) => {
IC[] _ic510 = _ic;
V c_508 = default;
V ch_509 = default;
c_508 = (GetC(GetK(LOOK_68, GetC(ART_75, "look", ref _ic510[38])), "turbo", ref _ic510[39]) is var _t511 && Truthy(_t511) ? _t511 : Arr(((V)("#ffd62e")), ((V)("#fffbe0")), ((V)("#fff0a0"))));
ch_509 = Fn((V _arrowThis522, int _argc512, V w_518, V k_519, V b_520, V a_521, V[] _rest513) => {
return Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(((((-ToNum(k_519)) / 2D) - 9D) - ToNum(b_520)))), ((V)((-ToNum(w_518))))), Call(G3_31, V.Undef, ((V)((((ToNum(k_519) / 2D) - 9D) - ToNum(b_520)))), ((V)((-ToNum(w_518))))), Call(G3_31, V.Undef, Add(((V)(((ToNum(k_519) / 2D) + 9D))), b_520), ((V)(0D))), Call(G3_31, V.Undef, ((V)((((ToNum(k_519) / 2D) - 9D) - ToNum(b_520)))), w_518), Call(G3_31, V.Undef, ((V)(((((-ToNum(k_519)) / 2D) - 9D) - ToNum(b_520)))), w_518), Call(G3_31, V.Undef, ((V)(((((-ToNum(k_519)) / 2D) + 9D) - ToNum(b_520)))), ((V)(0D)))), a_521);
}, 4, "", true);
return Add(Call(ch_509, V.Undef, ((V)(35D)), ((V)(25D)), ((V)(1D)), ((V)(JsStrBuf.Begin().S("fill=\"").V(GetI(c_508, 2)).S("\" opacity=\"0.45\"").End()))), Call(ch_509, V.Undef, ((V)(29D)), ((V)(16D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("fill=\"").V(GetI(c_508, 0)).S("\" stroke=\"").V(GetI(c_508, 1)).S("\" stroke-width=\"1.8\" stroke-linejoin=\"round\"").End()))));
return default;
}, 0, "gold", true), Fn((V _arrowThis530, int _argc523, V it_529, V _a526, V _a527, V _a528, V[] _rest524) => {
IC[] _ic538 = _ic;
double w_531 = 0;
double a_532 = 0;
double H_533 = 0;
V h_534 = default;
V ln_535 = default;
V s_536 = default;
double bw_537 = 0;
w_531 = (ToNum((GetC(it_529, "hw", ref _ic538[40]) is var _t539 && Truthy(_t539) ? _t539 : ((V)(0.87)))) * HW_28);
a_532 = 48D;
H_533 = 36D;
h_534 = Fn((V _arrowThis547, int _argc540, V ds_546, V _a543, V _a544, V _a545, V[] _rest541) => {
return ((V)(((ToNum(Add(ds_546, ((V)(a_532)))) / (2D * a_532)) * H_533)));
}, 1, "", true);
ln_535 = ((V)("stroke=\"#5c3a1c\" stroke-width=\"1.6\" stroke-linejoin=\"round\""));
s_536 = Add(Add(Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_532))), ((V)((-w_531))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)((-w_531))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)((-w_531))), ((V)(H_533)))), ((V)(JsStrBuf.Begin().S("fill=\"#8a5428\" ").V(ln_535).End()))), Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(a_532)), ((V)((-w_531))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)(w_531)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)(w_531)), ((V)(H_533))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)((-w_531))), ((V)(H_533)))), ((V)(JsStrBuf.Begin().S("fill=\"#a86c38\" ").V(ln_535).End())))), Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_532))), ((V)((-w_531))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)((-w_531))), ((V)(H_533))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)(w_531)), ((V)(H_533))), Call(G3_31, V.Undef, ((V)((-a_532))), ((V)(w_531)), ((V)(0D)))), ((V)(JsStrBuf.Begin().S("fill=\"#e2ad74\" ").V(ln_535).End()))));
{
double ds_548 = 0;
ds_548 = ((-a_532) + 16D);
while (true) {
if (!((ds_548 < (a_532 - 6D)))) break;
s_536 = ((V)(JsStrBuf.Begin().V(s_536).S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_548)), ((V)(((-w_531) + 1D))), Call(h_534, V.Undef, ((V)(ds_548)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_548)), ((V)((w_531 - 1D))), Call(h_534, V.Undef, ((V)(ds_548)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>").End()));
ds_548 = (ds_548 + 16D);
}
}
bw_537 = Min((w_531 - 8D), 36D);
s_536 = Add(s_536, Add(Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((a_532 - 11D))), ((V)((-w_531))), Call(h_534, V.Undef, ((V)((a_532 - 11D))))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)((-w_531))), ((V)(H_533))), Call(G3_31, V.Undef, ((V)(a_532)), ((V)(w_531)), ((V)(H_533))), Call(G3_31, V.Undef, ((V)((a_532 - 11D))), ((V)(w_531)), Call(h_534, V.Undef, ((V)((a_532 - 11D)))))), ((V)("fill=\"#ffd84a\""))), Call(pth_72, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-17D))), ((V)((-bw_537))), Add(Call(h_534, V.Undef, ((V)((-17D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(17D)), ((V)(0D)), Add(Call(h_534, V.Undef, ((V)(17D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-17D))), ((V)(bw_537)), Add(Call(h_534, V.Undef, ((V)((-17D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-31D))), ((V)(bw_537)), Add(Call(h_534, V.Undef, ((V)((-31D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(2D)), ((V)(0D)), Add(Call(h_534, V.Undef, ((V)(2D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-31D))), ((V)((-bw_537))), Add(Call(h_534, V.Undef, ((V)((-31D)))), ((V)(0.5))))), ((V)("fill=\"#ffffff\" opacity=\"0.9\"")))));
return s_536;
return default;
}, 1, "ramp", true));
tree_76 = Fn((V _arrowThis559, int _argc550, V k_556, V c1_557, V c2_558, V _a555, V[] _rest551) => {
MC[] _mc574 = _mc;
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_556)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_556)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_556)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_556)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_556)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _mc574[15], Fn((V _arrowThis573, int _argc560, V _a562, V _a563, V _a564, V _a565, V[] _rest561) => {
V x_568 = default;
V y_570 = default;
V r_572 = default;
{ V _t566 = ListOf(_a562);
{ V _t567 = GetIdx(_t566, 0D);
x_568 = _t567; }
{ V _t569 = GetIdx(_t566, 1D);
y_570 = _t569; }
{ V _t571 = GetIdx(_t566, 2D);
r_572 = _t571; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_568) * ToNum(k_556)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_570) * ToNum(k_556)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_572) * ToNum(k_556)))))).S("\" fill=\"").V(c1_557).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc574[16], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_556)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_556)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_556)))))).S("\" fill=\"").V(c2_558).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_556)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_556)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_556)))))).S("\" fill=\"").V(c2_558).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_77 = Fn((V _arrowThis583, int _argc575, V k_581, V c_582, V _a579, V _a580, V[] _rest576) => {
MC[] _mc598 = _mc;
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_581)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _mc598[17], Fn((V _arrowThis597, int _argc584, V _a586, V _a587, V _a588, V _a589, V[] _rest585) => {
V x_592 = default;
V y_594 = default;
V r_596 = default;
{ V _t590 = ListOf(_a586);
{ V _t591 = GetIdx(_t590, 0D);
x_592 = _t591; }
{ V _t593 = GetIdx(_t590, 1D);
y_594 = _t593; }
{ V _t595 = GetIdx(_t590, 2D);
r_596 = _t595; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_592) * ToNum(k_581)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_594) * ToNum(k_581)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_596) * ToNum(k_581)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _mc598[18], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_581)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_581)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_581)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_582) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _mc598[19], Fn((V _arrowThis610, int _argc599, V _a601, V _a602, V _a603, V _a604, V[] _rest600) => {
V x_607 = default;
V y_609 = default;
{ V _t605 = ListOf(_a601);
{ V _t606 = GetIdx(_t605, 0D);
x_607 = _t606; }
{ V _t608 = GetIdx(_t605, 1D);
y_609 = _t608; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_607) * ToNum(k_581)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_609) * ToNum(k_581)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_581)))))).S("\" fill=\"").V(c_582).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc598[20], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_78 = Fn((V _arrowThis618, int _argc611, V sd_617, V _a614, V _a615, V _a616, V[] _rest612) => {
V R_619 = default;
JsStrBuf s_620 = null;
R_619 = Call(rnd_37, V.Undef, sd_617);
s_620 = JsStrBuf.Local("");
{
double i_621 = 0;
i_621 = 0D;
while (true) {
if (!((i_621 < 5D))) break;
double x_623 = 0;
double y_624 = 0;
double h_625 = 0;
V c_626 = default;
x_623 = ((ToNum(Call(R_619, V.Undef)) - 0.5) * 30D);
y_624 = ((ToNum(Call(R_619, V.Undef)) - 0.5) * 10D);
h_625 = (8D + (ToNum(Call(R_619, V.Undef)) * 8D));
c_626 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_621 % 5D));
s_620.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_623)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_624)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_624 - h_625))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_627 = 0;
j_627 = 0D;
while (true) {
if (!((j_627 < 5D))) break;
s_620.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_623 + (FdLibm.Cos((j_627 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_624 - h_625) + (FdLibm.Sin((j_627 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_626).S("\"/>");
j_627++;
}
}
s_620.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_623)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_624 - h_625))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_621++;
}
}
return ((V)(s_620.Str));
return default;
}, 1, "", true);
pinwheel_79 = Fn((V _arrowThis636, int _argc629, V c_635, V _a632, V _a633, V _a634, V[] _rest630) => {
MC[] _mc646 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _mc646[21], Fn((V _arrowThis645, int _argc637, V a_643, V i_644, V _a641, V _a642, V[] _rest638) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_643).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_635, ((V)("#ffffff")), c_635, ((V)("#ffd84a"))), i_644)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _mc646[22], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_80 = Fn((V _arrowThis653, int _argc647, V _a649, V _a650, V _a651, V _a652, V[] _rest648) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_81 = Fn((V _arrowThis660, int _argc654, V _a656, V _a657, V _a658, V _a659, V[] _rest655) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_82 = Fn((V _arrowThis667, int _argc661, V _a663, V _a664, V _a665, V _a666, V[] _rest662) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_83 = Fn((V _arrowThis674, int _argc668, V _a670, V _a671, V _a672, V _a673, V[] _rest669) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_84 = Fn((V _arrowThis681, int _argc675, V _a677, V _a678, V _a679, V _a680, V[] _rest676) => {
MC[] _mc692 = _mc;
IC[] _ic691 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic691[41]), V.Undef, ((V)(10D)))).V, "map", ref _mc692[23], Fn((V _arrowThis690, int _argc682, V __688, V i_689, V _a686, V _a687, V[] _rest683) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_689) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _mc692[24], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_85 = Fn((V _arrowThis699, int _argc693, V _a695, V _a696, V _a697, V _a698, V[] _rest694) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_86 = Fn((V _arrowThis706, int _argc700, V _a702, V _a703, V _a704, V _a705, V[] _rest701) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_87 = Fn((V _arrowThis713, int _argc707, V _a709, V _a710, V _a711, V _a712, V[] _rest708) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_88 = Fn((V _arrowThis720, int _argc714, V _a716, V _a717, V _a718, V _a719, V[] _rest715) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_89 = Fn((V _arrowThis728, int _argc721, V len_727, V _a724, V _a725, V _a726, V[] _rest722) => {
V s_729 = default;
V a_730 = default;
V b_731 = default;
V a2_732 = default;
V b2_733 = default;
s_729 = Call(gEl_35, V.Undef, ((V)((ToNum(len_727) / 2D))), ((V)(3D)), ((V)((ToNum(len_727) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_730 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_731 = Call(G3_31, V.Undef, len_727, ((V)(0D)), ((V)(9D)));
a2_732 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_733 = Call(G3_31, V.Undef, len_727, ((V)(0D)), ((V)(18D)));
s_729 = ((V)(JsStrBuf.Begin().V(s_729).S("<path d=\"M").V(Call(P2_30, V.Undef, a_730)).S("L").V(Call(P2_30, V.Undef, b_731)).S("M").V(Call(P2_30, V.Undef, a2_732)).S("L").V(Call(P2_30, V.Undef, b2_733)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_734 = 0;
d_734 = 0D;
while (true) {
if (!(Le(((V)(d_734)), len_727))) break;
Tup q_736 = default;
q_736 = CallT(G3_31, V.Undef, ((V)(d_734)), ((V)(0D)), ((V)(0D)));
s_729 = ((V)(JsStrBuf.Begin().V(s_729).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_736.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_736.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_736.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_736.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_736.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_736.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_736.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_736.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_734 = (d_734 + 14D);
}
}
return s_729;
return default;
}, 1, "", true);
bed_90 = Fn((V _arrowThis744, int _argc737, V sd_743, V _a740, V _a741, V _a742, V[] _rest738) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_743)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_78, V.Undef, sd_743)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _mc4390[531], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_69).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self745, int _argc746, V ctx_752, V _a749, V _a750, V _a751, V[] _rest747) => {
MC[] _mc4078 = _mc;
IC[] _ic3728 = _ic;
V bg_753 = default;
V fg_754 = default;
V W_755 = default;
V H_756 = default;
V look_757 = default;
V slideBg_758 = default;
V wL_759 = default;
V gMow_760 = default;
V gLawn_761 = default;
V gLawnFar_762 = default;
V skyR_763 = default;
V wB_764 = default;
V gCloud_765 = default;
V gStart_766 = default;
V gGround_767 = default;
V gEnd_768 = default;
V gDecal_769 = default;
V gShadow_770 = default;
V gBack_771 = default;
V gAura_772 = default;
V scB_773 = default;
V wF_774 = default;
V gStartF_775 = default;
V gFront_776 = default;
V gNear_777 = default;
V gEndF_778 = default;
V gLawnNear_779 = default;
V gCloudF_780 = default;
V scF_781 = default;
V speedL_782 = default;
V hud_783 = default;
V meSh_784 = default;
V stands_785 = default;
V riderD_786 = default;
V sortIn_787 = default;
V addStand_788 = default;
V dropStand_789 = default;
V chunks_790 = default;
V Lp_791 = default;
V post_792 = default;
V spans_793 = default;
V qh_794 = default;
V strip_795 = default;
V edge2_796 = default;
V surface_797 = default;
Tup SHL_798 = default;
V shadow_799 = default;
V farWall_800 = default;
V nearSide_801 = default;
V addGround_802 = default;
V ins_803 = default;
V cloud_804 = default;
V buildChunk_805 = default;
V dropChunk_806 = default;
V ensure_807 = default;
V buildStatic_808 = default;
V items_809 = default;
double nextI_810 = 0;
V alive_811 = default;
V gen_812 = default;
V spawn_813 = default;
V despawn_814 = default;
V goldGlow_815 = default;
V flung_816 = default;
V fling_817 = default;
V flingAll_818 = default;
V feed_819 = default;
V sp_820 = default;
V ARC_821 = default;
double arcL_822 = 0;
V arc_823 = default;
V spArc_824 = default;
V spSt_825 = default;
V spSh_826 = default;
V spTx_827 = default;
V tierG_828 = default;
V tierR_829 = default;
V tierTx_830 = default;
double spK_831 = 0;
V spAt_832 = default;
V meter_833 = default;
V nStreak_834 = default;
double NLINES_835 = 0;
V lines_836 = default;
V flash_837 = default;
V AU_838 = default;
V windOn_839 = default;
V windSet_840 = default;
V windOff_841 = default;
V me_842 = default;
V C0_843 = default;
V C1_844 = default;
V RIDE0_845 = default;
V RIDE1_846 = default;
double Z0_847 = 0;
V tNow_848 = default;
V friends_849 = default;
V pool_850 = default;
V dive_851 = default;
V WINGED_852 = default;
V HUP_853 = default;
V st_854 = default;
V scr_855 = default;
V pad_856 = default;
V padOn_857 = default;
double warm_858 = 0;
V pace_859 = default;
V lane_860 = default;
V reset_861 = default;
V drag_862 = default;
V api_863 = default;
V botSteer_864 = default;
V hits_865 = default;
V launch_866 = default;
V unflash_867 = default;
V transition_868 = default;
V AC2_869 = default;
V NOAC_870 = default;
V snd_871 = default;
V beep_872 = default;
V diveScene_873 = default;
V poolScene_874 = default;
V camera_875 = default;
V place_876 = default;
V hud__877 = default;
if (_self745.IsNullish) _self745 = GlobalV;
sortIn_787 = Fn((V _self878, int _argc879, V o_885, V fr_886, V _a883, V _a884, V[] _rest880) => {
MC[] _mc892 = _mc;
IC[] _ic890 = _ic;
V par_887 = default;
V @ref_888 = default;
if (_self878.IsNullish) _self878 = GlobalV;
par_887 = (Truthy(fr_886) ? gFront_776 : gBack_771);
@ref_888 = V.Null;
{
V c_889 = default;
c_889 = GetC(par_887, "firstChild", ref _ic890[42]);
while (true) {
if (!(Truthy(c_889))) break;
if (Gt(GetC(c_889, "_d", ref _ic890[43]), GetC(o_885, "d", ref _ic890[44]))) {
@ref_888 = c_889;
break;
}
c_889 = GetC(c_889, "nextSibling", ref _ic890[45]);
}
}
SetC(GetC(o_885, "el", ref _ic890[47]), "_d", GetC(o_885, "d", ref _ic890[46]), ref _ic890[48]);
InvokeC(par_887, "insertBefore", ref _mc892[25], GetC(o_885, "el", ref _ic890[49]), @ref_888);
SetC(o_885, "fr", fr_886, ref _ic890[50]);
return default;
}, 2, "sortIn", false);
addStand_788 = Fn((V _self893, int _argc894, V html_900, V s_901, V l_902, V h_903, V[] _rest895) => {
MC[] _mc908 = _mc;
IC[] _ic907 = _ic;
V el_904 = default;
V o_905 = default;
if (_self893.IsNullish) _self893 = GlobalV;
el_904 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_901, l_902, (h_903 is var _t906 && Truthy(_t906) ? _t906 : ((V)(0D)))))).S(")").End()))));
SetC(el_904, "innerHTML", html_900, ref _ic907[51]);
o_905 = Lit(ref _sh[31], _ln[31], el_904, CallT(Wp_29, V.Undef, s_901, l_902, ((V)(0D))).Get(1), V.Null);
PushC(stands_785, ref _mc908[26], o_905);
Call(sortIn_787, V.Undef, o_905, (Gt(GetC(o_905, "d", ref _ic907[52]), riderD_786) ? V.True : V.False));
return o_905;
return default;
}, 4, "addStand", false);
dropStand_789 = Fn((V _self909, int _argc910, V o_916, V _a913, V _a914, V _a915, V[] _rest911) => {
MC[] _mc919 = _mc;
IC[] _ic918 = _ic;
V i_917 = default;
if (_self909.IsNullish) _self909 = GlobalV;
InvokeC(GetC(o_916, "el", ref _ic918[53]), "remove", ref _mc919[27]);
i_917 = InvokeC(stands_785, "indexOf", ref _mc919[28], o_916);
if (GeN(i_917, 0D)) {
InvokeC(stands_785, "splice", ref _mc919[29], i_917, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_797 = Fn((V _self920, int _argc921, V a_927, V b_928, V _a925, V _a926, V[] _rest922) => {
MC[] _mc943 = _mc;
IC[] _ic932 = _ic;
V L_929 = default;
JsStrBuf d_930 = null;
V R_931 = default;
if (_self920.IsNullish) _self920 = GlobalV;
L_929 = GetK(LOOK_68, look_757);
d_930 = new JsStrBuf("");
if (Le(b_928, a_927)) {
return ((V)(d_930.Str));
}
if (Truthy(GetC(L_929, "bands", ref _ic932[54]))) {
V n_933 = default;
n_933 = GetLen(GetC(L_929, "bands", ref _ic932[55]));
InvokeC(GetC(L_929, "bands", ref _ic932[56]), "forEach", ref _mc943[30], Fn((V _arrowThis942, int _argc934, V c_940, V i_941, V _a938, V _a939, V[] _rest935) => {
d_930.S("<path d=\"").V(Call(qh_794, V.Undef, a_927, b_928, ((V)(((-1D) + ((2D * ToNum(i_941)) / ToNum(n_933))))), ((V)(((-1D) + ((2D * ToNum(Add(i_941, ((V)(1D))))) / ToNum(n_933))))), ((V)(0D)))).S("\" fill=\"").V(c_940).S("\" stroke=\"").V(c_940).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_944 = 0;
s_944 = (System.Math.Floor((ToNum(a_927) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_944)), b_928))) break;
double x0_946 = 0;
double x1_947 = 0;
x0_946 = Max(s_944, ToNum(a_927));
x1_947 = Min((s_944 + 36D), ToNum(b_928));
d_930.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_946)), ((V)(x1_947)), ((V)((-1D))), ((V)(1D)), Call(HS_64, V.Undef, ((V)(x0_946))), Call(HS_64, V.Undef, ((V)(x1_947))))).S("\" fill=\"").V(GetIdx(GetC(L_929, "planks", ref _ic932[57]), ((double)(ToInt32(Round((s_944 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_929, "seam", ref _ic932[58])).S("\" stroke-width=\"1\"/>");
s_944 = (s_944 + 36D);
}
}
}
if (Truthy(GetC(L_929, "gut", ref _ic932[59]))) {
d_930.S("<path d=\"").V(Call(qh_794, V.Undef, a_927, b_928, ((V)((-1D))), ((V)((-0.9))), ((V)(0D)))).V(Call(qh_794, V.Undef, a_927, b_928, ((V)(0.9)), ((V)(1D)), ((V)(0D)))).S("\" fill=\"").V(GetC(L_929, "gut", ref _ic932[60])).S("\"/>");
d_930.S("<path d=\"").V(Call(edge2_796, V.Undef, a_927, b_928, ((V)((-0.9))), ((V)(0D)))).V(Call(edge2_796, V.Undef, a_927, b_928, ((V)(0.9)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V((GetC(L_929, "ol", ref _ic932[61]) is var _t948 && Truthy(_t948) ? _t948 : ((V)("#4b3b22")))).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.4\"/>");
}
{
foreach (V _k949 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_950 = default;
lb_950 = _k949;
{
double s_951 = 0;
s_951 = (System.Math.Floor((ToNum(a_927) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_951)), b_928))) break;
double x0_953 = 0;
double x1_954 = 0;
x0_953 = Max(s_951, ToNum(a_927));
x1_954 = Min((s_951 + 42D), ToNum(b_928));
if ((x1_954 > x0_953)) {
d_930.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_953)), ((V)(x1_954)), ((V)((ToNum(lb_950) - 0.04))), Add(lb_950, ((V)(0.04))), Call(HS_64, V.Undef, ((V)(x0_953))), Call(HS_64, V.Undef, ((V)(x1_954))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_929, "lane", ref _ic932[62]) is var _t955 && Truthy(_t955) ? _t955 : ((V)(1D)))).S("\"/>");
}
s_951 = (s_951 + 70D);
}
}
}
}
{
foreach (V _k956 in new JsIter(LANES_39)) {
V lc_957 = default;
lc_957 = _k956;
{
V s_958 = default;
s_958 = ((V)(((System.Math.Ceiling((ToNum(a_927) / 210D)) * 210D) + 100D)));
while (true) {
V s_958_it = s_958;
if (!(Lt(Add(s_958_it, ((V)(30D))), b_928))) break;
if (!(Truthy(InvokeC(items_809, "some", ref _mc943[31], Fn((V _arrowThis967, int _argc960, V q_966, V _a963, V _a964, V _a965, V[] _rest961) => {
IC[] _ic968 = _ic;
return (((SEqS(GetC(q_966, "k", ref _ic968[63]), "gold") && SEq(GetC(q_966, "l", ref _ic968[64]), lc_957)) && (System.Math.Abs((ToNum(GetC(q_966, "s", ref _ic968[65])) - ToNum(s_958_it))) < 140D)) ? V.True : V.False);
}, 1, "", true))))) {
d_930.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s_958_it, ((V)((ToNum(lc_957) - 0.22))), Call(HS_64, V.Undef, s_958_it)), Call(Wp_29, V.Undef, Add(s_958_it, ((V)(22D))), lc_957, Call(HS_64, V.Undef, Add(s_958_it, ((V)(22D))))), Call(Wp_29, V.Undef, s_958_it, Add(lc_957, ((V)(0.22))), Call(HS_64, V.Undef, s_958_it)), Call(Wp_29, V.Undef, ((V)((ToNum(s_958_it) - 12D))), Add(lc_957, ((V)(0.22))), Call(HS_64, V.Undef, ((V)((ToNum(s_958_it) - 12D))))), Call(Wp_29, V.Undef, Add(s_958_it, ((V)(10D))), lc_957, Call(HS_64, V.Undef, Add(s_958_it, ((V)(10D))))), Call(Wp_29, V.Undef, ((V)((ToNum(s_958_it) - 12D))), ((V)((ToNum(lc_957) - 0.22))), Call(HS_64, V.Undef, ((V)((ToNum(s_958_it) - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_929, "arrow", ref _ic932[66]) is var _t969 && Truthy(_t969) ? _t969 : ((V)(0.55)))).S("\"/>");
}
s_958 = s_958_it;
s_958 = Add(s_958, ((V)(210D)));
}
}
}
}
{
double s_970 = 0;
s_970 = (System.Math.Ceiling((ToNum(a_927) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_970)), b_928))) break;
V seam_972 = default;
seam_972 = (((s_970 % 150D) == 0D) ? V.True : V.False);
d_930.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_970)), ((V)((-1D))), Call(HS_64, V.Undef, ((V)(s_970)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_970)), ((V)(1D)), Call(HS_64, V.Undef, ((V)(s_970)))))).S("\" stroke=\"").V(GetC(L_929, "seam", ref _ic932[67])).S("\" stroke-width=\"").N((Truthy(seam_972) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_972) ? 0.75 : 0.45)).S("\"/>");
s_970 = (s_970 + 50D);
}
}
R_931 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_927)) + 7D))));
{
double k_973 = 0;
k_973 = 0D;
while (true) {
if (!((k_973 < 4D))) break;
V s_975 = default;
double l_976 = 0;
V e_977 = default;
s_975 = Add(a_927, ((V)((ToNum(Call(R_931, V.Undef)) * (ToNum(b_928) - ToNum(a_927))))));
l_976 = ((-0.8) + (ToNum(Call(R_931, V.Undef)) * 1.6));
e_977 = Add(Add(s_975, ((V)(26D))), ((V)((ToNum(Call(R_931, V.Undef)) * 20D))));
if (Lt(Add(s_975, ((V)(40D))), b_928)) {
d_930.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_975, ((V)(l_976)), Call(HS_64, V.Undef, s_975)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_977, ((V)(l_976)), Call(HS_64, V.Undef, e_977)))).S("\" stroke=\"").V(GetC(L_929, "shine", ref _ic932[68])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_973++;
}
}
return ((V)(d_930.Str));
return default;
}, 2, "surface", false);
addGround_802 = Fn((V _self978, int _argc979, V html_985, V s_986, V l_987, V _a984, V[] _rest980) => {
MC[] _mc995 = _mc;
IC[] _ic992 = _ic;
V par_988 = default;
V d_989 = default;
V el_990 = default;
V @ref_991 = default;
if (_self978.IsNullish) _self978 = GlobalV;
par_988 = (GtN(l_987, 0D) ? gLawnFar_762 : gLawnNear_779);
d_989 = CallT(Wp_29, V.Undef, s_986, l_987, ((V)(0D))).Get(1);
el_990 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_986, l_987, ((V)(0D))))).S(")").End()))));
SetC(el_990, "innerHTML", html_985, ref _ic992[69]);
SetC(el_990, "_d", d_989, ref _ic992[70]);
@ref_991 = V.Null;
{
V c_993 = default;
c_993 = GetC(par_988, "firstChild", ref _ic992[71]);
while (true) {
if (!(Truthy(c_993))) break;
if (Gt(GetC(c_993, "_d", ref _ic992[72]), d_989)) {
@ref_991 = c_993;
break;
}
c_993 = GetC(c_993, "nextSibling", ref _ic992[73]);
}
}
InvokeC(par_988, "insertBefore", ref _mc995[32], el_990, @ref_991);
return Lit(ref _sh[33], _ln[33], el_990);
return default;
}, 3, "addGround", false);
buildChunk_805 = Fn((V _self996, int _argc997, V i_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
MC[] _mc1072 = _mc;
IC[] _ic1053 = _ic;
double s0_1004 = 0;
double s1_1005 = 0;
V R_1006 = default;
V sec_1007 = default;
JsStrBuf d_1008 = null;
JsStrBuf dn_1009 = null;
JsStrBuf dc_1010 = null;
V dcf_1011 = default;
V clear_1012 = default;
V gl_1013 = default;
V g_1014 = default;
V gn_1015 = default;
V gc_1016 = default;
V gcf_1017 = default;
V st_1018 = default;
double n_1019 = 0;
if (_self996.IsNullish) _self996 = GlobalV;
s0_1004 = (ToNum(i_1003) * CS_46);
s1_1005 = (s0_1004 + CS_46);
R_1006 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_1003) * 37D)))));
sec_1007 = Call(secAt_61, V.Undef, ((V)(s0_1004)));
d_1008 = JsStrBuf.Local("");
dn_1009 = JsStrBuf.Local("");
dc_1010 = JsStrBuf.Local("");
dcf_1011 = ((V)(""));
clear_1012 = Fn((V _arrowThis1028, int _argc1020, V s_1026, V lp_1027, V _a1024, V _a1025, V[] _rest1021) => {
return ((((LtN(s_1026, 60D) && GtN(s_1026, (T0_53 - 170D))) && GtN(lp_1027, (-170D))) && LtN(lp_1027, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_1029 = 0;
k_1029 = 0D;
while (true) {
if (!((k_1029 < 4D))) break;
double s_1031 = 0;
double lp_1032 = 0;
s_1031 = (s0_1004 + (ToNum(Call(R_1006, V.Undef)) * CS_46));
lp_1032 = ((k_1029 > 1D) ? ((-90D) - (ToNum(Call(R_1006, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_1006, V.Undef)) * 380D)));
if (Truthy(Call(clear_1012, V.Undef, ((V)(s_1031)), ((V)(lp_1032))))) {
goto _cont1030;
}
d_1008.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_1006, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_1006, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_1029)), i_1003))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1031)), ((V)(H1033(lp_1032))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_1029) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont1030: ;
k_1029++;
}
}
{
double k_1035 = 0;
k_1035 = 0D;
while (true) {
if (!((k_1035 < 26D))) break;
double s_1037 = 0;
double lp_1038 = 0;
Tup p_1039 = default;
double q_1040 = 0;
s_1037 = (s0_1004 + (ToNum(Call(R_1006, V.Undef)) * CS_46));
lp_1038 = ((k_1035 < 11D) ? ((-75D) - (ToNum(Call(R_1006, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_1006, V.Undef)) * 420D)));
p_1039 = CallT(Wp_29, V.Undef, ((V)(s_1037)), ((V)(H1033(lp_1038))), ((V)(0D)));
q_1040 = (0.8 + (ToNum(Call(R_1006, V.Undef)) * 0.5));
if (Truthy(Call(clear_1012, V.Undef, ((V)(s_1037)), ((V)(lp_1038))))) {
goto _cont1036;
}
d_1008.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1039.Get(0)) - (4D * q_1040)))))).S(" ").V(Call(r2_20, V.Undef, p_1039.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1040))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1040))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1040))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1040))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1040))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1040))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1040))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1040))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont1036: ;
k_1035++;
}
}
{
double k_1041 = 0;
k_1041 = 0D;
while (true) {
if (!((k_1041 < 8D))) break;
double s_1043 = 0;
double lp_1044 = 0;
Tup p_1045 = default;
V c_1046 = default;
s_1043 = (s0_1004 + (ToNum(Call(R_1006, V.Undef)) * CS_46));
lp_1044 = (LtN(Call(R_1006, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_1006, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_1006, V.Undef)) * 380D)));
p_1045 = CallT(Wp_29, V.Undef, ((V)(s_1043)), ((V)(H1033(lp_1044))), ((V)(0D)));
c_1046 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1041 % 4D));
if (Truthy(Call(clear_1012, V.Undef, ((V)(s_1043)), ((V)(lp_1044))))) {
goto _cont1042;
}
{
double j_1047 = 0;
j_1047 = 0D;
while (true) {
if (!((j_1047 < 5D))) break;
d_1008.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1045.Get(0), ((V)((FdLibm.Cos((j_1047 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1045.Get(1), ((V)((FdLibm.Sin((j_1047 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1046).S("\"/>");
j_1047++;
}
}
_cont1042: ;
k_1041++;
}
}
if (SEqS(sec_1007, "farm")) {
{
double k_1049 = 0;
k_1049 = 0D;
while (true) {
if (!((k_1049 < 2D))) break;
double s_1051 = 0;
double lp_1052 = 0;
s_1051 = (s0_1004 + (ToNum(Call(R_1006, V.Undef)) * CS_46));
lp_1052 = (120D + (ToNum(Call(R_1006, V.Undef)) * 200D));
d_1008.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1049)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1051)), ((V)(H1033(lp_1052))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1049++;
}
}
}
if (((s0_1004 < RS_58) && (s1_1005 > SD0_54))) {
d_1008.V(Call(shadow_799, V.Undef, ((V)(Max(s0_1004, SD0_54))), ((V)(Min(s1_1005, RS_58)))));
}
gl_1013 = Call(ins_803, V.Undef, gLawn_761, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_1003);
SetC(gl_1013, "innerHTML", ((V)(d_1008.Str)), ref _ic1053[74]);
d_1008.Set("");
if (((s0_1004 < RS_58) && (s1_1005 > SD0_54))) {
double a_1054 = 0;
double b_1055 = 0;
a_1054 = Max(s0_1004, SD0_54);
b_1055 = Min(s1_1005, RS_58);
d_1008.V(Add(Call(surface_797, V.Undef, ((V)(a_1054)), ((V)(b_1055))), Call(farWall_800, V.Undef, ((V)(a_1054)), ((V)(b_1055)))));
dn_1009.V(Call(nearSide_801, V.Undef, ((V)(a_1054)), ((V)(b_1055))));
}
g_1014 = Call(ins_803, V.Undef, gGround_767, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_1003);
SetC(g_1014, "innerHTML", ((V)(d_1008.Str)), ref _ic1053[75]);
gn_1015 = Call(ins_803, V.Undef, gNear_777, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_1003);
SetC(gn_1015, "innerHTML", ((V)(dn_1009.Str)), ref _ic1053[76]);
{
double k_1056 = 0;
k_1056 = 0D;
while (true) {
if (!((k_1056 < 5D))) break;
double s_1058 = 0;
V hs_1059 = default;
V far_1060 = default;
double l_1061 = 0;
double h_1062 = 0;
double q_1063 = 0;
s_1058 = (s0_1004 + (ToNum(Call(R_1006, V.Undef)) * CS_46));
hs_1059 = Call(HS_64, V.Undef, ((V)(s_1058)));
far_1060 = (LtN(Call(R_1006, V.Undef), 0.55) ? V.True : V.False);
l_1061 = (Truthy(far_1060) ? (1.7 + (ToNum(Call(R_1006, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_1006, V.Undef)) * 2.8)));
h_1062 = ((ToNum(hs_1059) - 70D) - (ToNum(Call(R_1006, V.Undef)) * 200D));
q_1063 = (0.7 + (ToNum(Call(R_1006, V.Undef)) * 0.8));
if ((GtN(hs_1059, 240D) && (h_1062 > 60D))) {
dc_1010.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1058)), ((V)(l_1061)), ((V)(h_1062))))).S(")\">").V(Call(cloud_804, V.Undef, ((V)(q_1063)), ((V)("#d6eaf6")))).S("</g>");
}
k_1056++;
}
}
Call(R_1006, V.Undef);
Call(R_1006, V.Undef);
Call(R_1006, V.Undef);
Call(R_1006, V.Undef);
Call(R_1006, V.Undef);
gc_1016 = Call(ins_803, V.Undef, gCloud_765, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_1003);
SetC(gc_1016, "innerHTML", ((V)(dc_1010.Str)), ref _ic1053[77]);
gcf_1017 = Call(ins_803, V.Undef, gCloudF_780, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_1003);
SetC(gcf_1017, "innerHTML", dcf_1011, ref _ic1053[78]);
st_1018 = Arr();
n_1019 = (8D + System.Math.Floor((ToNum(Call(R_1006, V.Undef)) * 4D)));
{
double k_1064 = 0;
k_1064 = 0D;
while (true) {
if (!((k_1064 < n_1019))) break;
double s_1066 = 0;
V far_1067 = default;
V r_1068 = default;
V html_1069 = default;
V lp_1070 = default;
s_1066 = (s0_1004 + (ToNum(Call(R_1006, V.Undef)) * CS_46));
far_1067 = (LtN(Call(R_1006, V.Undef), 0.62) ? V.True : V.False);
r_1068 = Call(R_1006, V.Undef);
html_1069 = V.Undef;
lp_1070 = V.Undef;
if (Truthy(far_1067)) {
lp_1070 = ((V)((95D + (ToNum(Call(R_1006, V.Undef)) * 380D))));
html_1069 = (SEqS(sec_1007, "farm") ? (LtN(r_1068, 0.6) ? Call(sunflower_84, V.Undef) : Call(tree_76, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_1007, "sprinkle") ? (LtN(r_1068, 0.45) ? Call(sprinkler_80, V.Undef) : (LtN(r_1068, 0.7) ? Call(pinwheel_79, V.Undef, ((V)("#5cb8ff"))) : Call(tree_76, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_1007, "garden") ? (LtN(r_1068, 0.3) ? Call(birdhouse_81, V.Undef) : (LtN(r_1068, 0.55) ? Call(bush_77, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1068, 0.65) && GtN(lp_1070, 200D)) ? Call(shed_82, V.Undef) : Call(tree_76, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1068, 0.5) ? Call(tree_76, V.Undef, ((V)((0.8 + (ToNum(Call(R_1006, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1068, 0.75) ? Call(bush_77, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_79, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1070 = ((V)(((-85D) - (ToNum(Call(R_1006, V.Undef)) * 30D))));
html_1069 = (LtN(r_1068, 0.45) ? Call(flowers_78, V.Undef, ((V)(((ToNum(i_1003) * 7D) + k_1064)))) : (LtN(r_1068, 0.55) ? Call(flowers_78, V.Undef, ((V)((((ToNum(i_1003) * 7D) + k_1064) + 3D)))) : (LtN(r_1068, 0.65) ? Call(pinwheel_79, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1064 % 3D))) : ((V)("")))));
if (GeN(r_1068, 0.65)) {
lp_1070 = ((V)(((-140D) - (ToNum(Call(R_1006, V.Undef)) * 180D))));
html_1069 = (GtN(r_1068, 0.9) ? Call(tree_76, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1068, 0.8) ? Call(bush_77, V.Undef, ((V)(1D)), ((V)((SEqS(sec_1007, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1068, 0.72) ? Call(fence_89, V.Undef, ((V)((84D + (Round((ToNum(Call(R_1006, V.Undef)) * 3D)) * 14D))))) : Call(bed_90, V.Undef, ((V)(((ToNum(i_1003) * 5D) + k_1064)))))));
}
}
if (Truthy((html_1069 is var _t1071 && !Truthy(_t1071) ? _t1071 : (!(Truthy(Call(clear_1012, V.Undef, ((V)(s_1066)), lp_1070))) ? V.True : V.False)))) {
PushC(st_1018, ref _mc1072[33], Call(addGround_802, V.Undef, html_1069, ((V)(s_1066)), ((V)(H1033(ToNum(lp_1070))))));
}
k_1064++;
}
}
InvokeC(chunks_790, "set", ref _mc1072[34], i_1003, Lit(ref _sh[34], _ln[34], g_1014, gn_1015, gl_1013, gc_1016, gcf_1017, st_1018));
return default;
}, 1, "buildChunk", false);
dropChunk_806 = Fn((V _self1073, int _argc1074, V i_1080, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
MC[] _mc1082 = _mc;
IC[] _ic1083 = _ic;
V c_1081 = default;
if (_self1073.IsNullish) _self1073 = GlobalV;
c_1081 = InvokeC(chunks_790, "get", ref _mc1082[35], i_1080);
if (!(Truthy(c_1081))) {
return default;
}
InvokeC(GetC(c_1081, "g", ref _ic1083[79]), "remove", ref _mc1082[36]);
InvokeC(GetC(c_1081, "gn", ref _ic1083[80]), "remove", ref _mc1082[37]);
InvokeC(GetC(c_1081, "gl", ref _ic1083[81]), "remove", ref _mc1082[38]);
InvokeC(GetC(c_1081, "gc", ref _ic1083[82]), "remove", ref _mc1082[39]);
InvokeC(GetC(c_1081, "gcf", ref _ic1083[83]), "remove", ref _mc1082[40]);
InvokeC(GetC(c_1081, "st", ref _ic1083[84]), "forEach", ref _mc1082[41], dropStand_789);
InvokeC(chunks_790, "delete", ref _mc1082[42], i_1080);
return default;
}, 1, "dropChunk", false);
ensure_807 = Fn((V _self1084, int _argc1085, V sc_1091, V z_1092, V _a1089, V _a1090, V[] _rest1086) => {
MC[] _mc1096 = _mc;
double a_1093 = 0;
double b_1094 = 0;
if (_self1084.IsNullish) _self1084 = GlobalV;
a_1093 = System.Math.Floor(((ToNum(sc_1091) - (700D / ToNum(z_1092))) / CS_46));
b_1094 = System.Math.Floor((ToNum(Add(sc_1091, ((V)((1300D / ToNum(z_1092)))))) / CS_46));
{
foreach (V _k1095 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_790, "keys", ref _mc1096[43])).V)) {
V i_1097 = default;
i_1097 = _k1095;
if ((LtN(i_1097, a_1093) || GtN(i_1097, b_1094))) {
Call(dropChunk_806, V.Undef, i_1097);
}
}
}
{
double i_1098 = 0;
i_1098 = a_1093;
while (true) {
if (!((i_1098 <= b_1094))) break;
if (!(Truthy(InvokeC(chunks_790, "has", ref _mc1096[44], ((V)(i_1098)))))) {
Call(buildChunk_805, V.Undef, ((V)(i_1098)));
}
i_1098++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_808 = Fn((V _self1100, int _argc1101, V _a1103, V _a1104, V _a1105, V _a1106, V[] _rest1102) => {
MC[] _mc1150 = _mc;
IC[] _ic1139 = _ic;
V L_1107 = default;
JsStrBuf b_1108 = null;
JsStrBuf f_1109 = null;
double a_1110 = 0;
double z_1111 = 0;
double lN_1112 = 0;
double lF_1113 = 0;
double RT_1114 = 0;
V bar_1115 = default;
V fp_1116 = default;
double N_1117 = 0;
V sAt_1118 = default;
JsStrBuf lip_1119 = null;
V edge_1120 = default;
V rev_1121 = default;
V endArt_1122 = default;
V lipB_1123 = default;
JsStrBuf lipF_1124 = null;
V lad_1125 = default;
if (_self1100.IsNullish) _self1100 = GlobalV;
L_1107 = GetK(LOOK_68, look_757);
b_1108 = new JsStrBuf("");
f_1109 = JsStrBuf.Local("");
a_1110 = T0_53;
z_1111 = SD0_54;
lN_1112 = (-1.15);
lF_1113 = 1.15;
RT_1114 = (HT_62 + 56D);
bar_1115 = Fn((V _arrowThis1134, int _argc1126, V pts_1132, V w_1133, V _a1130, V _a1131, V[] _rest1127) => {
MC[] _mc1135 = _mc;
IC[] _ic1136 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1132, "map", ref _mc1135[45], P2_30), "join", ref _mc1135[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1107, "postD", ref _ic1136[85])).S("\" stroke-width=\"").V(Add(w_1133, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1132, "map", ref _mc1135[47], P2_30), "join", ref _mc1135[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1107, "post", ref _ic1136[86])).S("\" stroke-width=\"").V(w_1133).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1108.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1110 - 14D))), ((V)((z_1111 + 20D))), ((V)((lN_1112 - 0.15))), ((V)((lF_1113 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_792, V.Undef, L_1107, ((V)(a_1110)), ((V)(lF_1113)), ((V)(0D)), ((V)(RT_1114)), ((V)(7D)))).V(Call(post_792, V.Undef, L_1107, ((V)(a_1110)), ((V)(lN_1112)), ((V)(0D)), ((V)(RT_1114)), ((V)(7D)))).V(Call(post_792, V.Undef, L_1107, ((V)(z_1111)), ((V)(lF_1113)), ((V)(0D)), ((V)(RT_1114)), ((V)(7D))));
{
double h_1137 = 0;
h_1137 = 6D;
while (true) {
if (!(((h_1137 + 80D) < HT_62))) break;
b_1108.V(Add(Add(Add(Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lF_1113)), ((V)(h_1137))), Call(Wp_29, V.Undef, ((V)(z_1111)), ((V)(lF_1113)), ((V)((h_1137 + 80D))))), ((V)(3D))), Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1111)), ((V)(lF_1113)), ((V)(h_1137))), Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lF_1113)), ((V)((h_1137 + 80D))))), ((V)(3D)))), Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lN_1112)), ((V)(h_1137))), Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lF_1113)), ((V)((h_1137 + 80D))))), ((V)(3D)))), Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lF_1113)), ((V)(h_1137))), Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lN_1112)), ((V)((h_1137 + 80D))))), ((V)(3D)))));
h_1137 = (h_1137 + 92D);
}
}
b_1108.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1110)), ((V)(z_1111)), ((V)(lN_1112)), ((V)(lF_1113)), ((V)(HT_62)))).S("\" fill=\"").V(GetC(L_1107, "deck", ref _ic1139[87])).S("\" stroke=\"").V(GetC(L_1107, "postD", ref _ic1139[88])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1140 = 0;
s_1140 = (a_1110 + 22D);
while (true) {
if (!((s_1140 < (z_1111 - 5D)))) break;
b_1108.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1140)), ((V)(lN_1112)), ((V)(HT_62))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1140)), ((V)(lF_1113)), ((V)(HT_62))))).S("\" stroke=\"").V(GetC(L_1107, "postD", ref _ic1139[89])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1140 = (s_1140 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1150[49], Fn((V _arrowThis1149, int _argc1142, V h_1148, V _a1145, V _a1146, V _a1147, V[] _rest1143) => {
b_1108.V(Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lN_1112)), Add(((V)(HT_62)), h_1148)), Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lF_1113)), Add(((V)(HT_62)), h_1148)), Call(Wp_29, V.Undef, ((V)(z_1111)), ((V)(lF_1113)), Add(((V)(HT_62)), h_1148))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1151 = 0;
l_1151 = (lN_1112 + 0.38);
while (true) {
if (!((l_1151 < (lF_1113 - 0.1)))) break;
b_1108.V(Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(l_1151)), ((V)(HT_62))), Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(l_1151)), ((V)((HT_62 + 54D))))), ((V)(2.8))));
l_1151 = (l_1151 + 0.38);
}
}
{
double s_1153 = 0;
s_1153 = (a_1110 + 30D);
while (true) {
if (!((s_1153 < (z_1111 - 8D)))) break;
b_1108.V(Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1153)), ((V)(lF_1113)), ((V)(HT_62))), Call(Wp_29, V.Undef, ((V)(s_1153)), ((V)(lF_1113)), ((V)((HT_62 + 54D))))), ((V)(2.8))));
s_1153 = (s_1153 + 30D);
}
}
b_1108.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1111)), ((V)(lF_1113)), ((V)((RT_1114 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1111)), ((V)(lF_1113)), ((V)((RT_1114 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1107, "bands", ref _ic1139[91])) ? GetI(GetC(L_1107, "bands", ref _ic1139[90]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1107, "postD", ref _ic1139[92])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lF_1113)), ((V)((RT_1114 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lF_1113)), ((V)((RT_1114 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1107, "bands", ref _ic1139[94])) ? GetI(GetC(L_1107, "bands", ref _ic1139[93]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1107, "postD", ref _ic1139[95])).S("\" stroke-width=\"1.5\"/>");
fp_1116 = Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lN_1112)), ((V)(RT_1114)));
b_1108.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1116)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1116, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1107, "postD", ref _ic1139[96])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1116, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1116, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1117 = 12D;
sAt_1118 = Fn((V _arrowThis1162, int _argc1155, V j_1161, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
return ((V)((RS_58 + (((ToNum(LEN_57) - RS_58) * ToNum(j_1161)) / N_1117))));
}, 1, "", true);
lip_1119 = new JsStrBuf("");
{
double j_1163 = 0;
j_1163 = 0D;
while (true) {
if (!((j_1163 < N_1117))) break;
V s0_1165 = default;
V s1_1166 = default;
V h0_1167 = default;
V h1_1168 = default;
s0_1165 = Call(sAt_1118, V.Undef, ((V)(j_1163)));
s1_1166 = Call(sAt_1118, V.Undef, ((V)((j_1163 + 1D))));
h0_1167 = Call(HS_64, V.Undef, s0_1165);
h1_1168 = Call(HS_64, V.Undef, s1_1166);
if (Truthy(GetC(L_1107, "bands", ref _ic1139[97]))) {
InvokeC(GetC(L_1107, "bands", ref _ic1139[99]), "forEach", ref _mc1150[50], Fn((V _arrowThis1177, int _argc1169, V c_1175, V i_1176, V _a1173, V _a1174, V[] _rest1170) => {
IC[] _ic1179 = _ic;
V n_1178 = default;
n_1178 = GetLen(GetC(L_1107, "bands", ref _ic1179[98]));
lip_1119.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1165, s1_1166, ((V)(((-1D) + ((2D * ToNum(i_1176)) / ToNum(n_1178))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1176, ((V)(1D))))) / ToNum(n_1178))))), h0_1167, h1_1168)).S("\" fill=\"").V(c_1175).S("\" stroke=\"").V(c_1175).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1119.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1165, s1_1166, ((V)((-1D))), ((V)(1D)), h0_1167, h1_1168)).S("\" fill=\"").V(GetIdx(GetC(L_1107, "planks", ref _ic1139[100]), ((double)(ToInt32(j_1163) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1107, "seam", ref _ic1139[101])).S("\" stroke-width=\"1\"/>");
}
lip_1119.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1165, ((V)((-1D))), h0_1167))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1165, ((V)(1D)), h0_1167))).S("\" stroke=\"").V(GetC(L_1107, "seam", ref _ic1139[102])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1163++;
}
}
edge_1120 = Fn((V _arrowThis1188, int _argc1180, V l_1186, V dh_1187, V _a1184, V _a1185, V[] _rest1181) => {
MC[] _mc1192 = _mc;
V o_1189 = default;
o_1189 = Arr();
{
double j_1190 = 0;
j_1190 = 0D;
while (true) {
if (!((j_1190 <= N_1117))) break;
PushC(o_1189, ref _mc1192[51], Call(Wp_29, V.Undef, Call(sAt_1118, V.Undef, ((V)(j_1190))), l_1186, Add(Call(HS_64, V.Undef, Call(sAt_1118, V.Undef, ((V)(j_1190)))), dh_1187)));
j_1190++;
}
}
return o_1189;
return default;
}, 2, "", true);
rev_1121 = Fn((V _arrowThis1200, int _argc1193, V q_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1201 = _mc;
return InvokeC(InvokeC(q_1199, "slice", ref _mc1201[52]), "reverse", ref _mc1201[53]);
}, 1, "", true);
endArt_1122 = Fn((V _arrowThis1208, int _argc1202, V _a1204, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
V P_1209 = default;
double FZ_1210 = 0;
JsStrBuf e_1211 = null;
V pc_1212 = default;
P_1209 = FnTup((V _arrowThis1221, int _argc1213, V s_1219, V l_1220, V _a1217, V _a1218, V[] _rest1214) => {
return CallT(Wp_29, V.Undef, s_1219, l_1220, Add(Call(HS_64, V.Undef, s_1219), ((V)(0.6))));
}, 2, "", true);
FZ_1210 = (RS_58 - 1080D);
e_1211 = JsStrBuf.Local("");
{
double r_1222 = 0;
r_1222 = 0D;
while (true) {
if (!((r_1222 < 2D))) break;
{
double k_1224 = 0;
k_1224 = 0D;
while (true) {
if (!((k_1224 < 10D))) break;
e_1211.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1209, V.Undef, ((V)((FZ_1210 + (r_1222 * 26D)))), ((V)(((-1D) + (k_1224 / 5D))))), Call(P_1209, V.Undef, ((V)((FZ_1210 + ((r_1222 + 1D) * 26D)))), ((V)(((-1D) + (k_1224 / 5D))))), Call(P_1209, V.Undef, ((V)((FZ_1210 + ((r_1222 + 1D) * 26D)))), ((V)(((-1D) + ((k_1224 + 1D) / 5D))))), Call(P_1209, V.Undef, ((V)((FZ_1210 + (r_1222 * 26D)))), ((V)(((-1D) + ((k_1224 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1222 + k_1224)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1224++;
}
}
r_1222++;
}
}
pc_1212 = Fn((V _arrowThis1233, int _argc1226, V q_1232, V _a1229, V _a1230, V _a1231, V[] _rest1227) => {
MC[] _mc1241 = _mc;
V o_1234 = default;
o_1234 = Arr();
{
double j_1235 = 0;
j_1235 = 0D;
while (true) {
if (!(Lt(((V)(j_1235)), GetLen(q_1232)))) break;
V A_1237 = default;
V B_1238 = default;
A_1237 = GetIdx(q_1232, j_1235);
B_1238 = GetIdx(q_1232, ((j_1235 + 1D) % ToNum(GetLen(q_1232))));
{
double m_1239 = 0;
m_1239 = 0D;
while (true) {
if (!((m_1239 < 4D))) break;
PushC(o_1234, ref _mc1241[54], Call(P_1209, V.Undef, Call(lerp_19, V.Undef, GetI(A_1237, 0), GetI(B_1238, 0), ((V)((m_1239 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1237, 1), GetI(B_1238, 1), ((V)((m_1239 / 4D))))));
m_1239++;
}
}
j_1235++;
}
}
return o_1234;
return default;
}, 1, "", true);
{
double s0_1242 = 0;
s0_1242 = (ToNum(LEN_57) - 246D);
while (true) {
if (!((s0_1242 > (FZ_1210 + 60D)))) break;
e_1211.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1212, V.Undef, Arr(Arr(((V)(s0_1242)), ((V)((-0.92)))), Arr(((V)((s0_1242 + 170D))), ((V)(0D))), Arr(((V)(s0_1242)), ((V)(0.92))), Arr(((V)((s0_1242 + 64D))), ((V)(0.92))), Arr(((V)((s0_1242 + 234D))), ((V)(0D))), Arr(((V)((s0_1242 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1242 = (s0_1242 - 260D);
}
}
return ((V)(e_1211.Str));
return default;
}, 0, "", true);
lipB_1123 = Call(shadow_799, V.Undef, ((V)(RS_58)), Add(LEN_57, ((V)(10D))));
lipB_1123 = ((V)(JsStrBuf.Begin().V(lipB_1123).S(lip_1119.Str).V(Call(endArt_1122, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1120, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1150[55], Call(rev_1121, V.Undef, Call(edge_1120, V.Undef, ((V)(1D)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1107, "face", ref _ic1139[103])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1120, V.Undef, ((V)(1D)), ((V)(WH_49))), "concat", ref _mc1150[56], Call(rev_1121, V.Undef, Call(edge_1120, V.Undef, ((V)(1.12)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1107, "top", ref _ic1139[104])).S("\" stroke=\"").V(GetC(L_1107, "side", ref _ic1139[105])).S("\" stroke-width=\"1\"/>").End()));
lipF_1124 = JsStrBuf.Local("");
lipF_1124.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1120, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1150[57], Call(rev_1121, V.Undef, Call(edge_1120, V.Undef, ((V)((-1.12))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1107, "side", ref _ic1139[106])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1120, V.Undef, ((V)((-1.12))), ((V)(WH_49))), "concat", ref _mc1150[58], Call(rev_1121, V.Undef, Call(edge_1120, V.Undef, ((V)((-1D))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1107, "top", ref _ic1139[107])).S("\" stroke=\"").V(GetC(L_1107, "side", ref _ic1139[108])).S("\" stroke-width=\"1\"/>");
{
V hE_1244 = default;
V cap_1245 = default;
hE_1244 = Call(HS_64, V.Undef, LEN_57);
cap_1245 = Fn((V _arrowThis1254, int _argc1246, V l0_1252, V l1_1253, V _a1250, V _a1251, V[] _rest1247) => {
IC[] _ic1255 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, LEN_57, l0_1252, ((V)((ToNum(hE_1244) - 9D)))), Call(Wp_29, V.Undef, LEN_57, l1_1253, ((V)((ToNum(hE_1244) - 9D)))), Call(Wp_29, V.Undef, LEN_57, l1_1253, Add(hE_1244, ((V)(WH_49)))), Call(Wp_29, V.Undef, LEN_57, l0_1252, Add(hE_1244, ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1107, "side", ref _ic1255[109])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1123 = ((V)(JsStrBuf.Begin().V(lipB_1123).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, LEN_57, ((V)((-1.12))), ((V)((ToNum(hE_1244) - 9D)))), Call(Wp_29, V.Undef, LEN_57, ((V)(1.12)), ((V)((ToNum(hE_1244) - 9D)))), Call(Wp_29, V.Undef, LEN_57, ((V)(1.12)), hE_1244), Call(Wp_29, V.Undef, LEN_57, ((V)((-1.12))), hE_1244)))).S("\" fill=\"").V(GetC(L_1107, "side", ref _ic1139[110])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, LEN_57, ((V)((-1D))), Add(hE_1244, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, LEN_57, ((V)(1D)), Add(hE_1244, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1245, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1124.V(Call(cap_1245, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_766, "innerHTML", ((V)(b_1108.Str)), ref _ic1139[111]);
SetC(gEnd_768, "innerHTML", lipB_1123, ref _ic1139[112]);
SetC(gEndF_778, "innerHTML", ((V)(lipF_1124.Str)), ref _ic1139[113]);
f_1109.V(Add(Call(post_792, V.Undef, L_1107, ((V)(a_1110)), ((V)(lN_1112)), ((V)(0D)), ((V)(RT_1114)), ((V)(7D))), Call(post_792, V.Undef, L_1107, ((V)(z_1111)), ((V)(lN_1112)), ((V)(0D)), ((V)(RT_1114)), ((V)(7D)))));
lad_1125 = FnTup((V _arrowThis1263, int _argc1256, V s_1262, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
return new Tup(Call(Wp_29, V.Undef, s_1262, ((V)((lN_1112 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1262, ((V)(lN_1112)), ((V)((HT_62 + 18D)))));
}, 1, "", true);
f_1109.V(Add(Call(bar_1115, V.Undef, Call(lad_1125, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1115, V.Undef, Call(lad_1125, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1264 = 0;
h_1264 = 6D;
while (true) {
if (!(((h_1264 + 80D) < HT_62))) break;
f_1109.V(Add(Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lN_1112)), ((V)(h_1264))), Call(Wp_29, V.Undef, ((V)(z_1111)), ((V)(lN_1112)), ((V)((h_1264 + 80D))))), ((V)(3D))), Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1111)), ((V)(lN_1112)), ((V)(h_1264))), Call(Wp_29, V.Undef, ((V)(a_1110)), ((V)(lN_1112)), ((V)((h_1264 + 80D))))), ((V)(3D)))));
h_1264 = (h_1264 + 92D);
}
}
{
double k_1266 = 0;
k_1266 = 1D;
while (true) {
if (!((k_1266 <= 38D))) break;
double h_1268 = 0;
double l_1269 = 0;
h_1268 = ((k_1266 * HT_62) / 39D);
l_1269 = ((lN_1112 - 1D) + ((1D * h_1268) / (HT_62 + 18D)));
f_1109.V(Call(bar_1115, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1269)), ((V)(h_1268))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1269)), ((V)(h_1268)))), ((V)(3D))));
k_1266++;
}
}
SetC(gStartF_775, "innerHTML", ((V)(f_1109.Str)), ref _ic1139[114]);
return default;
}, 0, "buildStatic", false);
gen_812 = Fn((V _self1270, int _argc1271, V seed_1277, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
MC[] _mc1351 = _mc;
V R_1278 = default;
V @out_1279 = default;
V SW_1280 = default;
V OUT_1281 = default;
double sw_1282 = 0;
V add_1283 = default;
V LN_1284 = default;
V rampRow_1285 = default;
double s_1286 = 0;
double GAP_1287 = 0;
double GAPL_1288 = 0;
V res_1289 = default;
V rowS_1290 = default;
double sh_1291 = 0;
double aft_1292 = 0;
if (_self1270.IsNullish) _self1270 = GlobalV;
R_1278 = Call(rnd_37, V.Undef, seed_1277);
@out_1279 = Arr();
SW_1280 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1281 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1282 = 0D;
add_1283 = Fn((V _arrowThis1303, int _argc1293, V t_1299, V s_1300, V l_1301, V x_1302, V[] _rest1294) => {
MC[] _mc1304 = _mc;
if (Truthy(GetK(OUT_1281, t_1299))) {
t_1299 = GetIdx(SW_1280, (sw_1282++ % 3D));
}
PushC(@out_1279, ref _mc1304[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1299, s_1300, l_1301, ((V)(0D))), GetK(DEF_67, t_1299), x_1302));
return default;
}, 4, "", true);
LN_1284 = LANES_39;
rampRow_1285 = Fn((V _arrowThis1312, int _argc1305, V s_1311, V _a1308, V _a1309, V _a1310, V[] _rest1306) => {
V r_1313 = default;
double n_1314 = 0;
double a_1315 = 0;
r_1313 = Call(R_1278, V.Undef);
n_1314 = (LtN(r_1313, 0.4) ? 1D : (LtN(r_1313, 0.8) ? 2D : 3D));
a_1315 = System.Math.Floor((ToNum(Call(R_1278, V.Undef)) * (4D - n_1314)));
Call(add_1283, V.Undef, ((V)("ramp")), s_1311, ((V)((ToNum(Add(GetIdx(LN_1284, a_1315), GetIdx(LN_1284, ((a_1315 + n_1314) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1314) - 0.03))))), ((V)(n_1314))));
Call(add_1283, V.Undef, ((V)("log")), Add(s_1311, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1286 = 740D;
while ((s_1286 < (RS_58 - 1150D))) {
V sec_1316 = default;
V r_1317 = default;
double ai_1318 = 0;
V A_1319 = default;
V B_1320 = default;
V soft_1321 = default;
sec_1316 = Call(secAt_61, V.Undef, ((V)(s_1286)));
r_1317 = Call(R_1278, V.Undef);
ai_1318 = System.Math.Floor((ToNum(Call(R_1278, V.Undef)) * 3D));
A_1319 = GetIdx(LN_1284, ai_1318);
B_1320 = GetIdx(LN_1284, (((ai_1318 + 1D) + System.Math.Floor((ToNum(Call(R_1278, V.Undef)) * 2D))) % 3D));
soft_1321 = Fn((V _arrowThis1328, int _argc1322, V _a1324, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1278, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1316, "meadow")) {
if (LtN(r_1317, 0.34)) {
Call(add_1283, V.Undef, Call(soft_1321, V.Undef), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.6)) {
Call(add_1283, V.Undef, ((V)("slick")), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.85)) {
Call(add_1283, V.Undef, Call(soft_1321, V.Undef), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("slick")), ((V)((s_1286 + 20D))), B_1320);
} else {
if ((s_1286 > 3000D)) {
Call(rampRow_1285, V.Undef, ((V)(s_1286)));
} else {
Call(add_1283, V.Undef, Call(soft_1321, V.Undef), ((V)(s_1286)), A_1319);
}
}
}
}
} else {
if (SEqS(sec_1316, "garden")) {
if (LtN(r_1317, 0.25)) {
Call(add_1283, V.Undef, ((V)("gnome")), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.45)) {
Call(add_1283, V.Undef, ((V)("gnome")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("bucket")), ((V)((s_1286 + 200D))), B_1320);
} else {
if (LtN(r_1317, 0.6)) {
Call(add_1283, V.Undef, ((V)("mud")), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.8)) {
Call(add_1283, V.Undef, ((V)("slick")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("gnome")), ((V)((s_1286 + 190D))), A_1319);
} else {
if (LtN(r_1317, 0.9)) {
Call(add_1283, V.Undef, ((V)("gold")), ((V)(s_1286)), A_1319);
} else {
Call(rampRow_1285, V.Undef, ((V)(s_1286)));
}
}
}
}
}
} else {
if (SEqS(sec_1316, "farm")) {
if (LtN(r_1317, 0.25)) {
Call(add_1283, V.Undef, ((V)("hay")), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.45)) {
Call(add_1283, V.Undef, ((V)("hay")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("hay")), ((V)((s_1286 + 210D))), B_1320);
} else {
if (LtN(r_1317, 0.62)) {
Call(rampRow_1285, V.Undef, ((V)(s_1286)));
} else {
if (LtN(r_1317, 0.78)) {
Call(add_1283, V.Undef, ((V)("mud")), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.92)) {
Call(add_1283, V.Undef, ((V)("hay")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("slick")), ((V)(s_1286)), B_1320);
} else {
Call(add_1283, V.Undef, ((V)("hay")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("gold")), ((V)((s_1286 + 160D))), B_1320);
}
}
}
}
}
} else {
if (SEqS(sec_1316, "sprinkle")) {
if (LtN(r_1317, 0.28)) {
Call(add_1283, V.Undef, ((V)("slick")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("slick")), ((V)((s_1286 + 200D))), B_1320);
} else {
if (LtN(r_1317, 0.45)) {
Call(add_1283, V.Undef, ((V)("rock")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("slick")), ((V)(s_1286)), B_1320);
} else {
if (LtN(r_1317, 0.62)) {
Call(add_1283, V.Undef, ((V)("rock")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("rock")), ((V)((s_1286 + 210D))), B_1320);
} else {
if (LtN(r_1317, 0.74)) {
Call(add_1283, V.Undef, ((V)("mud")), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.86)) {
Call(add_1283, V.Undef, ((V)("gold")), ((V)(s_1286)), A_1319);
} else {
Call(rampRow_1285, V.Undef, ((V)(s_1286)));
}
}
}
}
}
} else {
if (LtN(r_1317, 0.3)) {
Call(add_1283, V.Undef, ((V)("rock")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("gnome")), ((V)((s_1286 + 210D))), B_1320);
} else {
if (LtN(r_1317, 0.55)) {
Call(add_1283, V.Undef, ((V)("slick")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("rock")), ((V)((s_1286 + 200D))), A_1319);
} else {
if (LtN(r_1317, 0.75)) {
Call(add_1283, V.Undef, ((V)("hay")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("slick")), ((V)(s_1286)), B_1320);
} else {
if (LtN(r_1317, 0.82)) {
Call(add_1283, V.Undef, ((V)("mud")), ((V)(s_1286)), A_1319);
} else {
if (LtN(r_1317, 0.92)) {
Call(rampRow_1285, V.Undef, ((V)(s_1286)));
} else {
Call(add_1283, V.Undef, ((V)("rock")), ((V)(s_1286)), A_1319);
Call(add_1283, V.Undef, ((V)("gold")), ((V)((s_1286 + 170D))), B_1320);
}
}
}
}
}
}
}
}
}
s_1286 = (s_1286 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1286 / ToNum(LEN_57)))))) * (0.88 + (ToNum(Call(R_1278, V.Undef)) * 0.3))));
}
GAP_1287 = 460D;
GAPL_1288 = 1150D;
res_1289 = Arr();
rowS_1290 = ((V)((-1000000000D)));
sh_1291 = 0D;
aft_1292 = 0D;
InvokeC(InvokeC(@out_1279, "sort", ref _mc1351[62], Fn((V _arrowThis1349, int _argc1341, V a_1347, V b_1348, V _a1345, V _a1346, V[] _rest1342) => {
IC[] _ic1350 = _ic;
return ((V)((ToNum(GetC(a_1347, "s", ref _ic1350[121])) - ToNum(GetC(b_1348, "s", ref _ic1350[122])))));
}, 2, "", true)), "forEach", ref _mc1351[63], Fn((V _arrowThis1336, int _argc1329, V q_1335, V _a1332, V _a1333, V _a1334, V[] _rest1330) => {
MC[] _mc1340 = _mc;
IC[] _ic1339 = _ic;
double g_1337 = 0;
double gp_1338 = 0;
OpSetC(q_1335, "s", 0, ((V)(sh_1291)), ref _ic1339[115]);
g_1337 = (ToNum(GetC(q_1335, "s", ref _ic1339[116])) - ToNum(rowS_1290));
if (SEqS(GetC(q_1335, "t", ref _ic1339[117]), "log")) {
rowS_1290 = GetC(q_1335, "s", ref _ic1339[118]);
aft_1292 = 1D;
PushC(res_1289, ref _mc1340[60], q_1335);
return default;
}
gp_1338 = (NumTruthy(aft_1292) ? GAPL_1288 : GAP_1287);
if (((g_1337 >= 40D) && (g_1337 < gp_1338))) {
sh_1291 = (sh_1291 + (gp_1338 - g_1337));
OpSetC(q_1335, "s", 0, ((V)((gp_1338 - g_1337))), ref _ic1339[119]);
}
if ((g_1337 >= 40D)) {
rowS_1290 = GetC(q_1335, "s", ref _ic1339[120]);
aft_1292 = 0D;
}
PushC(res_1289, ref _mc1340[61], q_1335);
return default;
}, 1, "", true));
return InvokeC(res_1289, "filter", ref _mc1351[64], Fn((V _arrowThis1359, int _argc1352, V q_1358, V _a1355, V _a1356, V _a1357, V[] _rest1353) => {
IC[] _ic1360 = _ic;
return ((LtN(GetC(q_1358, "s", ref _ic1360[123]), (RS_58 - 1150D)) && (!SEqS(GetC(q_1358, "t", ref _ic1360[124]), "slick") || LtN(Call(R_1278, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_813 = Fn((V _self1361, int _argc1362, V it_1368, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
MC[] _mc1381 = _mc;
IC[] _ic1370 = _ic;
V html_1369 = default;
if (_self1361.IsNullish) _self1361 = GlobalV;
SetC(ART_75, "look", look_757, ref _ic1370[125]);
html_1369 = InvokeK(ART_75, GetC(it_1368, "t", ref _ic1370[126]), it_1368);
if (SEqS(GetC(it_1368, "k", ref _ic1370[127]), "gold")) {
SetC(it_1368, "els", InvokeC(GOLDAT_73, "map", ref _mc1381[65], Fn((V _arrowThis1378, int _argc1371, V d_1377, V _a1374, V _a1375, V _a1376, V[] _rest1372) => {
IC[] _ic1380 = _ic;
V e_1379 = default;
e_1379 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, Add(GetC(it_1368, "s", ref _ic1380[128]), d_1377), GetC(it_1368, "l", ref _ic1380[129]), Call(HS_64, V.Undef, Add(GetC(it_1368, "s", ref _ic1380[130]), d_1377))))).S(")").End())), ((V)(0.6))), gDecal_769);
SetC(e_1379, "innerHTML", html_1369, ref _ic1380[131]);
return e_1379;
return default;
}, 1, "", true)), ref _ic1370[132]);
PushC(alive_811, ref _mc1381[66], it_1368);
return default;
}
if (Truthy(GetC(it_1368, "flat", ref _ic1370[133]))) {
SetC(it_1368, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1368, "s", ref _ic1370[134]), GetC(it_1368, "l", ref _ic1370[135]), Call(HS_64, V.Undef, GetC(it_1368, "s", ref _ic1370[136]))))).S(")").End()))), gDecal_769), ref _ic1370[137]);
SetC(GetC(it_1368, "el", ref _ic1370[138]), "innerHTML", html_1369, ref _ic1370[139]);
} else {
SetC(it_1368, "o", Call(addStand_788, V.Undef, html_1369, GetC(it_1368, "s", ref _ic1370[140]), GetC(it_1368, "l", ref _ic1370[141]), Call(HS_64, V.Undef, GetC(it_1368, "s", ref _ic1370[142]))), ref _ic1370[143]);
SetC(it_1368, "el", GetC(GetC(it_1368, "o", ref _ic1370[144]), "el", ref _ic1370[145]), ref _ic1370[146]);
}
PushC(alive_811, ref _mc1381[67], it_1368);
return default;
}, 1, "spawn", false);
despawn_814 = Fn((V _self1382, int _argc1383, V it_1389, V _a1386, V _a1387, V _a1388, V[] _rest1384) => {
MC[] _mc1400 = _mc;
IC[] _ic1390 = _ic;
if (_self1382.IsNullish) _self1382 = GlobalV;
if (Truthy(GetC(it_1389, "els", ref _ic1390[147]))) {
InvokeC(GetC(it_1389, "els", ref _ic1390[148]), "forEach", ref _mc1400[69], Fn((V _arrowThis1398, int _argc1391, V e_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
MC[] _mc1399 = _mc;
return InvokeC(e_1397, "remove", ref _mc1399[68]);
}, 1, "", true));
}
if (Truthy(GetC(it_1389, "o", ref _ic1390[149]))) {
Call(dropStand_789, V.Undef, GetC(it_1389, "o", ref _ic1390[150]));
} else {
if (Truthy(GetC(it_1389, "el", ref _ic1390[151]))) {
InvokeC(GetC(it_1389, "el", ref _ic1390[152]), "remove", ref _mc1400[70]);
}
}
SetC(it_1389, "el", SetC(it_1389, "o", SetC(it_1389, "els", V.Null, ref _ic1390[153]), ref _ic1390[154]), ref _ic1390[155]);
return default;
}, 1, "despawn", false);
goldGlow_815 = Fn((V _self1401, int _argc1402, V t_1408, V dt_1409, V _a1406, V _a1407, V[] _rest1403) => {
MC[] _mc1418 = _mc;
IC[] _ic1412 = _ic;
if (_self1401.IsNullish) _self1401 = GlobalV;
{
foreach (V _k1410 in new JsIter(alive_811)) {
V q_1411 = default;
q_1411 = _k1410;
if (!(Truthy(GetC(q_1411, "els", ref _ic1412[156])))) {
continue;
}
if (Truthy(GetC(q_1411, "hit", ref _ic1412[157]))) {
SetC(q_1411, "gone", ((V)(Min(1D, ToNum(Add((GetC(q_1411, "gone", ref _ic1412[158]) is var _t1413 && Truthy(_t1413) ? _t1413 : ((V)(0D))), ((V)((ToNum(dt_1409) * 2.2)))))))), ref _ic1412[159]);
}
{
double i_1414 = 0;
i_1414 = 0D;
while (true) {
if (!((i_1414 < 4D))) break;
double u_1416 = 0;
double o_1417 = 0;
u_1416 = (Truthy(GetC(q_1411, "hit", ref _ic1412[160])) ? 0D : (((((ToNum(t_1408) / 720D) - (i_1414 * 0.2)) % 1D) + 1D) % 1D));
o_1417 = (Round(((Truthy(GetC(q_1411, "hit", ref _ic1412[162])) ? (1D - (0.85 * ToNum(GetC(q_1411, "gone", ref _ic1412[161])))) : (0.72 + (0.28 * Pow(Max(0D, FdLibm.Cos((u_1416 * ToNum(TAU_22)))), 1.5)))) * 20D)) / 20D);
if (!SEqN(GetK(q_1411, ((V)(JsStrBuf.Begin().S("o").N(i_1414).End()))), o_1417)) {
SetK(q_1411, ((V)(JsStrBuf.Begin().S("o").N(i_1414).End())), ((V)(o_1417)));
InvokeC(GetIdx(GetC(q_1411, "els", ref _ic1412[163]), i_1414), "setAttribute", ref _mc1418[71], ((V)("opacity")), ((V)(o_1417)));
}
i_1414++;
}
}
}
}
return default;
}, 2, "goldGlow", false);
fling_817 = Fn((V _self1419, int _argc1420, V q_1426, V side_1427, V _a1424, V _a1425, V[] _rest1421) => {
MC[] _mc1430 = _mc;
IC[] _ic1429 = _ic;
double V_1428 = 0;
if (_self1419.IsNullish) _self1419 = GlobalV;
if ((!(Truthy(GetC(q_1426, "o", ref _ic1429[164]))) || !(Truthy(GetC(q_1426, "el", ref _ic1429[165]))))) {
return default;
}
SetC(GetC(q_1426, "o", ref _ic1429[166]), "d", ((V)(1000000000D)), ref _ic1429[167]);
V_1428 = ((ToNum(Add(GetC(st_854, "v", ref _ic1429[168]), ((V)((62D * ToNum(GetC(st_854, "sur", ref _ic1429[169]))))))) * KV_40) + 230D);
PushC(flung_816, ref _mc1430[75], Lit(ref _sh[40], _ln[40], q_1426, ((V)(0D)), Call(Wp_29, V.Undef, GetC(q_1426, "s", ref _ic1429[170]), GetC(q_1426, "l", ref _ic1429[171]), Call(HS_64, V.Undef, GetC(q_1426, "s", ref _ic1429[172]))), ((V)(((ToNum(F_26.Get(0)) * V_1428) + (ToNum(side_1427) * 60D)))), ((V)((((ToNum(F_26.Get(1)) * V_1428) - 520D) - (ToNum(InvokeC(GV("Math", ref _ic1429[173]), "random", ref _mc1430[72])) * 90D)))), ((V)(((LtN(InvokeC(GV("Math", ref _ic1429[174]), "random", ref _mc1430[73]), 0.5) ? (-1D) : 1D) * (420D + (ToNum(InvokeC(GV("Math", ref _ic1429[175]), "random", ref _mc1430[74])) * 240D)))))));
return default;
}, 2, "fling", false);
flingAll_818 = Fn((V _self1431, int _argc1432, V dt_1438, V _a1435, V _a1436, V _a1437, V[] _rest1433) => {
MC[] _mc1444 = _mc;
IC[] _ic1443 = _ic;
if (_self1431.IsNullish) _self1431 = GlobalV;
{
double i_1439 = 0;
i_1439 = (ToNum(GetLen(flung_816)) - 1D);
while (true) {
if (!((i_1439 >= 0D))) break;
V f_1441 = default;
V e_1442 = default;
f_1441 = GetIdx(flung_816, i_1439);
e_1442 = GetC(GetC(f_1441, "q", ref _ic1443[176]), "el", ref _ic1443[177]);
OpSetC(f_1441, "u", 0, dt_1438, ref _ic1443[178]);
if ((!(Truthy(e_1442)) || GtN(GetC(f_1441, "u", ref _ic1443[179]), 0.95))) {
if (Truthy(e_1442)) {
InvokeC(e_1442, "setAttribute", ref _mc1444[76], ((V)("opacity")), ((V)(0D)));
}
InvokeC(flung_816, "splice", ref _mc1444[77], ((V)(i_1439)), ((V)(1D)));
goto _cont1440;
}
InvokeC(e_1442, "setAttribute", ref _mc1444[78], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetI(GetC(f_1441, "p", ref _ic1443[180]), 0), ((V)((ToNum(GetC(f_1441, "vx", ref _ic1443[181])) * ToNum(GetC(f_1441, "u", ref _ic1443[182])))))))).S(" ").V(Call(r2_20, V.Undef, Add(Add(GetI(GetC(f_1441, "p", ref _ic1443[183]), 1), ((V)((ToNum(GetC(f_1441, "vy", ref _ic1443[184])) * ToNum(GetC(f_1441, "u", ref _ic1443[185])))))), ((V)(((520D * ToNum(GetC(f_1441, "u", ref _ic1443[186]))) * ToNum(GetC(f_1441, "u", ref _ic1443[187])))))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(f_1441, "r", ref _ic1443[188])) * ToNum(GetC(f_1441, "u", ref _ic1443[189]))))))).S(")").End())));
InvokeC(e_1442, "setAttribute", ref _mc1444[79], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((0.95 - ToNum(GetC(f_1441, "u", ref _ic1443[190]))) / 0.3))), ((V)(0D)), ((V)(1D)))));
_cont1440: ;
i_1439--;
}
}
return default;
}, 1, "flingAll", false);
feed_819 = Fn((V _self1445, int _argc1446, V sc_1452, V z_1453, V _a1450, V _a1451, V[] _rest1447) => {
MC[] _mc1459 = _mc;
IC[] _ic1456 = _ic;
double lo_1454 = 0;
V hi_1455 = default;
if (_self1445.IsNullish) _self1445 = GlobalV;
lo_1454 = (ToNum(sc_1452) - (700D / ToNum(z_1453)));
hi_1455 = Add(sc_1452, ((V)((1300D / ToNum(z_1453)))));
while ((Lt(((V)(nextI_810)), GetLen(items_809)) && Lt(GetC(GetIdx(items_809, nextI_810), "s", ref _ic1456[191]), hi_1455))) {
if (GtN(GetC(GetIdx(items_809, nextI_810), "s", ref _ic1456[192]), lo_1454)) {
Call(spawn_813, V.Undef, GetIdx(items_809, nextI_810));
}
nextI_810++;
}
{
double i_1457 = 0;
i_1457 = (ToNum(GetLen(alive_811)) - 1D);
while (true) {
if (!((i_1457 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_811, i_1457), "s", ref _ic1456[193]), lo_1454)) {
Call(despawn_814, V.Undef, GetIdx(alive_811, i_1457));
InvokeC(alive_811, "splice", ref _mc1459[80], ((V)(i_1457)), ((V)(1D)));
}
i_1457--;
}
}
return default;
}, 2, "feed", false);
meter_833 = Fn((V _self1460, int _argc1461, V v_1467, V _a1464, V _a1465, V _a1466, V[] _rest1462) => {
MC[] _mc1475 = _mc;
IC[] _ic1479 = _ic;
double k_1468 = 0;
Tup tr_1469 = default;
V fl_1470 = default;
JsStrBuf sd_1471 = null;
if (_self1460.IsNullish) _self1460 = GlobalV;
k_1468 = Round(ToNum(v_1467));
if (Truthy((((k_1468 == spK_831) ? V.True : V.False) is var _t1474 && Truthy(_t1474) ? _t1474 : ((((V)(k_1468)) is var _t1472 && !Truthy(_t1472) ? _t1472 : (((ToNum(tNow_848) - ToNum(spAt_832)) < 125D) ? V.True : V.False)) is var _t1473 && !Truthy(_t1473) ? _t1473 : (Ge(tNow_848, spAt_832) ? V.True : V.False))))) {
return default;
}
spK_831 = k_1468;
spAt_832 = tNow_848;
tr_1469 = CallT(tierOf_66, V.Undef, ((V)(k_1468)));
fl_1470 = Call(r2_20, V.Undef, ((V)((arcL_822 * ToNum(Call(cl_18, V.Undef, ((V)((k_1468 / 110D))), ((V)(0D)), ((V)(1D))))))));
InvokeC(spArc_824, "setAttribute", ref _mc1475[81], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(fl_1470).S(" 999").End())));
InvokeC(spArc_824, "setAttribute", ref _mc1475[82], ((V)("stroke")), ((V)(((k_1468 < 42D) ? "#3aa774" : ((k_1468 < 60D) ? "#2fa9c4" : ((k_1468 < 80D) ? "#f0a020" : ((k_1468 < 100D) ? "#f06a30" : "#e8407e")))))));
sd_1471 = JsStrBuf.Local("");
{
double q_1476 = 0;
q_1476 = 3D;
while (true) {
if (!(Lt(((V)((q_1476 + 3D))), fl_1470))) break;
sd_1471.V(Call(r2_20, V.Undef, ((V)(Min(3D, ((ToNum(fl_1470) - q_1476) - 3D)))))).S(" 2.4 ");
q_1476 = (q_1476 + 5.4);
}
}
InvokeC(spSt_825, "setAttribute", ref _mc1475[83], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V((((V)(sd_1471.Str)) is var _t1478 && Truthy(_t1478) ? _t1478 : ((V)("0 ")))).S("999").End())));
InvokeC(spSh_826, "setAttribute", ref _mc1475[84], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(Max(0D, ((ToNum(fl_1470) * 0.93) - 4D)))))).S(" 999").End())));
SetC(spTx_827, "textContent", ((V)(ToStrS(((V)(k_1468))))), ref _ic1479[194]);
if (!SEq(GetC(tierTx_830, "textContent", ref _ic1479[195]), tr_1469.Get(1))) {
SetC(tierTx_830, "textContent", tr_1469.Get(1), ref _ic1479[196]);
InvokeC(tierR_829, "setAttribute", ref _mc1475[85], ((V)("fill")), ((V)(((k_1468 < 42D) ? "#5fb8ff" : ((k_1468 < 60D) ? "#3c9fdc" : ((k_1468 < 80D) ? "#2ba7a6" : ((k_1468 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_839 = Fn((V _self1480, int _argc1481, V _a1483, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
MC[] _mc1488 = _mc;
IC[] _ic1487 = _ic;
if (_self1480.IsNullish) _self1480 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1487[197]), "getItem", ref _mc1488[86], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1489) {
V e_1490 = default;
e_1490 = Caught(_ex1489);

}
if (Truthy(AU_838)) {
return default;
}
try {
V AC_1491 = default;
V c_1492 = default;
double n_1493 = 0;
V b_1494 = default;
V d_1495 = default;
V src_1496 = default;
V f_1497 = default;
V g_1498 = default;
AC_1491 = (GetC(GV("window", ref _ic1487[198]), "AudioContext", ref _ic1487[199]) is var _t1499 && Truthy(_t1499) ? _t1499 : GetC(GV("window", ref _ic1487[200]), "webkitAudioContext", ref _ic1487[201]));
c_1492 = New(AC_1491);
n_1493 = (ToNum(GetC(c_1492, "sampleRate", ref _ic1487[202])) * 2D);
b_1494 = InvokeC(c_1492, "createBuffer", ref _mc1488[87], ((V)(1D)), ((V)(n_1493)), GetC(c_1492, "sampleRate", ref _ic1487[203]));
d_1495 = InvokeC(b_1494, "getChannelData", ref _mc1488[88], ((V)(0D)));
{
double i_1500 = 0;
i_1500 = 0D;
while (true) {
if (!((i_1500 < n_1493))) break;
SetIdx(d_1495, i_1500, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1487[204]), "random", ref _mc1488[89])) * 2D) - 1D))));
i_1500++;
}
}
src_1496 = InvokeC(c_1492, "createBufferSource", ref _mc1488[90]);
SetC(src_1496, "buffer", b_1494, ref _ic1487[205]);
SetC(src_1496, "loop", (true ? V.True : V.False), ref _ic1487[206]);
f_1497 = InvokeC(c_1492, "createBiquadFilter", ref _mc1488[91]);
SetC(f_1497, "type", ((V)("bandpass")), ref _ic1487[207]);
SetC(GetC(f_1497, "Q", ref _ic1487[208]), "value", ((V)(0.9)), ref _ic1487[209]);
g_1498 = InvokeC(c_1492, "createGain", ref _mc1488[92]);
SetC(GetC(g_1498, "gain", ref _ic1487[210]), "value", ((V)(0D)), ref _ic1487[211]);
InvokeC(src_1496, "connect", ref _mc1488[93], f_1497);
InvokeC(f_1497, "connect", ref _mc1488[94], g_1498);
InvokeC(g_1498, "connect", ref _mc1488[95], GetC(c_1492, "destination", ref _ic1487[212]));
InvokeC(src_1496, "start", ref _mc1488[96]);
AU_838 = Lit(ref _sh[41], _ln[41], c_1492, f_1497, g_1498, src_1496);
} catch (System.Exception _ex1502) {
V e_1503 = default;
e_1503 = Caught(_ex1502);
AU_838 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_840 = Fn((V _self1504, int _argc1505, V v_1511, V on_1512, V _a1509, V _a1510, V[] _rest1506) => {
MC[] _mc1515 = _mc;
IC[] _ic1514 = _ic;
V t_1513 = default;
if (_self1504.IsNullish) _self1504 = GlobalV;
if (!(Truthy(AU_838))) {
return default;
}
t_1513 = GetC(GetC(AU_838, "c", ref _ic1514[213]), "currentTime", ref _ic1514[214]);
InvokeC(GetC(GetC(AU_838, "f", ref _ic1514[215]), "frequency", ref _ic1514[216]), "setTargetAtTime", ref _mc1515[97], ((V)((260D + (ToNum(v_1511) * 13D)))), t_1513, ((V)(0.12)));
InvokeC(GetC(GetC(AU_838, "g", ref _ic1514[217]), "gain", ref _ic1514[218]), "setTargetAtTime", ref _mc1515[98], (Truthy(on_1512) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1511) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1513, ((V)((Truthy(on_1512) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_841 = Fn((V _self1516, int _argc1517, V _a1519, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
MC[] _mc1525 = _mc;
IC[] _ic1524 = _ic;
V a_1523 = default;
if (_self1516.IsNullish) _self1516 = GlobalV;
if (!(Truthy(AU_838))) {
return default;
}
a_1523 = AU_838;
AU_838 = V.Null;
try {
InvokeC(GetC(GetC(a_1523, "g", ref _ic1524[221]), "gain", ref _ic1524[222]), "setTargetAtTime", ref _mc1525[99], ((V)(0D)), GetC(GetC(a_1523, "c", ref _ic1524[219]), "currentTime", ref _ic1524[220]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1524[227]), V.Undef, Fn((V _arrowThis1543, int _argc1537, V _a1539, V _a1540, V _a1541, V _a1542, V[] _rest1538) => {
MC[] _mc1545 = _mc;
IC[] _ic1544 = _ic;
try {
InvokeC(GetC(a_1523, "src", ref _ic1544[225]), "stop", ref _mc1545[102]);
InvokeC(GetC(a_1523, "c", ref _ic1544[226]), "close", ref _mc1545[103]);
} catch (System.Exception _ex1546) {
V e_1536 = default;
e_1536 = Caught(_ex1546);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1547) {
V e_1548 = default;
e_1548 = Caught(_ex1547);

}
return default;
}, 0, "windOff", false);
padOn_857 = Fn((V _self1549, int _argc1550, V on_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
MC[] _mc1559 = _mc;
IC[] _ic1558 = _ic;
if (_self1549.IsNullish) _self1549 = GlobalV;
if (Truthy((on_1556 is var _t1557 && !Truthy(_t1557) ? _t1557 : (!(Truthy(pad_856)) ? V.True : V.False)))) {
pad_856 = InvokeC(ctx_752, "D", ref _mc1559[104], ((V)("div")), Lit(ref _sh[42], _ln[42], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_752, "crl", ref _ic1558[228]), "parentNode", ref _ic1558[229]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1559[112], Fn((V _arrowThis1573, int _argc1560, V _a1562, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
MC[] _mc1575 = _mc;
IC[] _ic1576 = _ic;
V b_1574 = default;
V d_1568 = default;
V side_1570 = default;
V path_1572 = default;
{ V _t1566 = ListOf(_a1562);
{ V _t1567 = GetIdx(_t1566, 0D);
d_1568 = _t1567; }
{ V _t1569 = GetIdx(_t1566, 1D);
side_1570 = _t1569; }
{ V _t1571 = GetIdx(_t1566, 2D);
path_1572 = _t1571; }
}
b_1574 = InvokeC(ctx_752, "D", ref _mc1575[105], ((V)("div")), Lit(ref _sh[43], _ln[43], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1570).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_856);
SetC(b_1574, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1572).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1576[230]);
InvokeC(b_1574, "addEventListener", ref _mc1575[108], ((V)("pointerdown")), Fn((V _arrowThis1584, int _argc1577, V e_1583, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
MC[] _mc1585 = _mc;
IC[] _ic1586 = _ic;
InvokeC(e_1583, "preventDefault", ref _mc1585[106]);
InvokeC(e_1583, "stopPropagation", ref _mc1585[107]);
if (!SEqS(GetC(st_854, "phase", ref _ic1586[231]), "ride")) {
return default;
}
Call(lane_860, V.Undef, d_1568);
SetC(GetC(b_1574, "style", ref _ic1586[232]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1586[233]);
Call(GV("setTimeout", ref _ic1586[238]), V.Undef, Fn((V _arrowThis1601, int _argc1595, V _a1597, V _a1598, V _a1599, V _a1600, V[] _rest1596) => {
IC[] _ic1602 = _ic;
SetC(GetC(b_1574, "style", ref _ic1602[236]), "transform", ((V)("")), ref _ic1602[237]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1575[111], Fn((V _arrowThis1610, int _argc1603, V ev_1609, V _a1606, V _a1607, V _a1608, V[] _rest1604) => {
MC[] _mc1620 = _mc;
return InvokeC(b_1574, "addEventListener", ref _mc1620[110], ev_1609, Fn((V _arrowThis1618, int _argc1611, V e_1617, V _a1614, V _a1615, V _a1616, V[] _rest1612) => {
MC[] _mc1619 = _mc;
return InvokeC(e_1617, "stopPropagation", ref _mc1619[109]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_856)) {
SetC(GetC(pad_856, "style", ref _ic1558[239]), "display", ((V)((Truthy(on_1556) ? "" : "none"))), ref _ic1558[240]);
}
return default;
}, 1, "padOn", false);
pace_859 = Fn((V _self1621, int _argc1622, V n_1628, V m_1629, V _a1626, V _a1627, V[] _rest1623) => {
MC[] _mc1645 = _mc;
IC[] _ic1631 = _ic;
V P_1630 = default;
if (_self1621.IsNullish) _self1621 = GlobalV;
P_1630 = GetC(GV("window", ref _ic1631[241]), "__ygPace", ref _ic1631[242]);
if (Truthy((n_1628 is var _t1632 && !Truthy(_t1632) ? _t1632 : P_1630))) {
n_1628 = ((V)(System.Math.Floor((ToNum(P_1630) / 10D))));
m_1629 = ((V)((ToNum(P_1630) % 10D)));
}
InvokeC(friends_849, "forEach", ref _mc1645[113], Fn((V _arrowThis1641, int _argc1633, V f_1639, V i_1640, V _a1637, V _a1638, V[] _rest1634) => {
IC[] _ic1643 = _ic;
V I_1642 = default;
I_1642 = GetC(GetC(f_1639, "c", ref _ic1643[243]), "I", ref _ic1643[244]);
if (Truthy(I_1642)) {
SetC(I_1642, "sqHold", (!(Truthy(n_1628)) ? V.True : V.False), ref _ic1643[245]);
SetC(I_1642, "sqEvery", (n_1628 is var _t1644 && Truthy(_t1644) ? _t1644 : ((V)(2D))), ref _ic1643[246]);
SetC(I_1642, "sqK", i_1640, ref _ic1643[247]);
}
return default;
}, 2, "", true));
if (Truthy(GetC(me_842, "I", ref _ic1631[248]))) {
SetC(GetC(me_842, "I", ref _ic1631[249]), "sqEvery", (m_1629 is var _t1646 && Truthy(_t1646) ? _t1646 : ((V)(1D))), ref _ic1631[250]);
SetC(GetC(me_842, "I", ref _ic1631[251]), "sqK", ((V)(0D)), ref _ic1631[252]);
}
return default;
}, 2, "pace", false);
lane_860 = Fn((V _self1647, int _argc1648, V d_1654, V _a1651, V _a1652, V _a1653, V[] _rest1649) => {
IC[] _ic1656 = _ic;
V o_1655 = default;
if (_self1647.IsNullish) _self1647 = GlobalV;
o_1655 = GetC(st_854, "lane", ref _ic1656[253]);
SetC(st_854, "lane", Call(cl_18, V.Undef, Add(GetC(st_854, "lane", ref _ic1656[254]), d_1654), ((V)(0D)), ((V)(2D))), ref _ic1656[255]);
SetC(st_854, "tgt", GetK(LANES_39, GetC(st_854, "lane", ref _ic1656[256])), ref _ic1656[257]);
if ((!SEq(GetC(st_854, "lane", ref _ic1656[258]), o_1655) && SEqS(GetC(st_854, "phase", ref _ic1656[259]), "ride"))) {
Tup p_1657 = default;
p_1657 = CallT(scr_855, V.Undef, GetC(st_854, "s", ref _ic1656[260]), GetC(st_854, "l", ref _ic1656[261]), GetC(st_854, "h", ref _ic1656[262]));
Invoke(ctx_752, "burst", ((V)((ToNum(p_1657.Get(0)) - 14D))), Add(p_1657.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[44], _ln[44], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_861 = Fn((V _self1658, int _argc1659, V _a1661, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
MC[] _mc1666 = _mc;
IC[] _ic1665 = _ic;
if (_self1658.IsNullish) _self1658 = GlobalV;
Call(setLen_60, V.Undef, GetC(GetC(ctx_752, "G", ref _ic1665[263]), "_len", ref _ic1665[264]));
Object_assign(st_854, Lit(ref _sh[45], _ln[45], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), Call(HS_64, V.Undef, ((V)(ST0_55))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
SetC(flung_816, "length", ((V)(0D)), ref _ic1665[265]);
InvokeC(alive_811, "forEach", ref _mc1666[114], despawn_814);
alive_811 = Arr();
items_809 = Call(gen_812, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1665[266]), "random", ref _mc1666[115])) * 9000D))))));
nextI_810 = 0D;
{
foreach (V _k1667 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_790, "keys", ref _mc1666[116])).V)) {
V i_1668 = default;
i_1668 = _k1667;
Call(dropChunk_806, V.Undef, i_1668);
}
}
Call(buildStatic_808, V.Undef);
InvokeC(me_842, "hide", ref _mc1666[117], (false ? V.True : V.False));
InvokeC(me_842, "play", ref _mc1666[118], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_864 = Fn((V _self1669, int _argc1670, V t_1676, V _a1673, V _a1674, V _a1675, V[] _rest1671) => {
MC[] _mc1691 = _mc;
IC[] _ic1681 = _ic;
V sk_1677 = default;
double ahead_1678 = 0;
V best_1679 = default;
double bs_1680 = 0;
if (_self1669.IsNullish) _self1669 = GlobalV;
if (((ToNum(t_1676) - ToNum(GetC(st_854, "botT", ref _ic1681[267]))) < (120D - (ToNum(GetC(st_854, "bot", ref _ic1681[268])) * 60D)))) {
return default;
}
SetC(st_854, "botT", t_1676, ref _ic1681[269]);
sk_1677 = GetC(st_854, "bot", ref _ic1681[270]);
ahead_1678 = (290D + (ToNum(sk_1677) * 370D));
best_1679 = GetC(st_854, "tgt", ref _ic1681[271]);
bs_1680 = (-1000000000D);
{
foreach (V _k1682 in new JsIter(LANES_39)) {
V c_1683 = default;
c_1683 = _k1682;
double sc_1684 = 0;
sc_1684 = ((-System.Math.Abs((ToNum(c_1683) - ToNum(GetC(st_854, "l", ref _ic1681[272]))))) * 0.6);
{
foreach (V _k1685 in new JsIter(alive_811)) {
V q_1686 = default;
q_1686 = _k1685;
double ds_1687 = 0;
V near_1688 = default;
double w_1689 = 0;
ds_1687 = (ToNum(GetC(q_1686, "s", ref _ic1681[273])) - ToNum(GetC(st_854, "s", ref _ic1681[274])));
if (Truthy(((((ds_1687 < (-10D)) || (ds_1687 > ahead_1678)) ? V.True : V.False) is var _t1690 && Truthy(_t1690) ? _t1690 : GetC(q_1686, "hit", ref _ic1681[275])))) {
continue;
}
near_1688 = (Lt(((V)(System.Math.Abs((ToNum(c_1683) - ToNum(GetC(q_1686, "l", ref _ic1681[276])))))), Add(Add(GetC(q_1686, "hw", ref _ic1681[277]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1689 = (1D - ((ds_1687 / ahead_1678) * 0.5));
if (Truthy(near_1688)) {
sc_1684 = (sc_1684 + ((((GtN(GetC(st_854, "inv", ref _ic1681[284]), 0.3) && !SEqS(GetC(q_1686, "k", ref _ic1681[285]), "gold")) && !SEqS(GetC(q_1686, "k", ref _ic1681[286]), "boost")) ? 0D : (SEqS(GetC(q_1686, "k", ref _ic1681[283]), "hard") ? (-10D) : (SEqS(GetC(q_1686, "k", ref _ic1681[282]), "soft") ? (-6D) : (SEqS(GetC(q_1686, "k", ref _ic1681[281]), "mud") ? (-7D) : (SEqS(GetC(q_1686, "k", ref _ic1681[280]), "gold") ? 9D : (SEqS(GetC(q_1686, "k", ref _ic1681[279]), "boost") ? 7D : (SEqS(GetC(q_1686, "k", ref _ic1681[278]), "ramp") ? 8D : 0D))))))) * w_1689));
}
}
}
if ((sc_1684 > bs_1680)) {
bs_1680 = sc_1684;
best_1679 = c_1683;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1681[287]), "random", ref _mc1691[119]), sk_1677)) {
SetC(st_854, "tgt", best_1679, ref _ic1681[288]);
SetC(st_854, "lane", InvokeC(LANES_39, "indexOf", ref _mc1691[120], best_1679), ref _ic1681[289]);
}
return default;
}, 1, "botSteer", false);
hits_865 = Fn((V _self1692, int _argc1693, V _a1695, V _a1696, V _a1697, V _a1698, V[] _rest1694) => {
MC[] _mc1713 = _mc;
IC[] _ic1701 = _ic;
V L_1699 = default;
double sP_1700 = 0;
if (_self1692.IsNullish) _self1692 = GlobalV;
L_1699 = GetK(LOOK_68, look_757);
sP_1700 = Min(ToNum((GetC(st_854, "ps", ref _ic1701[290]) is var _t1702 && Truthy(_t1702) ? _t1702 : GetC(st_854, "s", ref _ic1701[291]))), ToNum(GetC(st_854, "s", ref _ic1701[292])));
{
foreach (V _k1703 in new JsIter(alive_811)) {
V q_1704 = default;
q_1704 = _k1703;
V bo_1705 = default;
Tup p_1706 = default;
V hard_1707 = default;
double dv_1708 = 0;
V v0_1709 = default;
bo_1705 = ((SEqS(GetC(q_1704, "k", ref _ic1701[293]), "boost") || SEqS(GetC(q_1704, "k", ref _ic1701[294]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1704, "hit", ref _ic1701[295]) is var _t1710 && Truthy(_t1710) ? _t1710 : (LtN(GetC(q_1704, "s", ref _ic1701[296]), ((sP_1700 - ToNum(GetC(q_1704, "hs", ref _ic1701[297]))) - 10D)) ? V.True : V.False)) is var _t1711 && Truthy(_t1711) ? _t1711 : (Gt(GetC(q_1704, "s", ref _ic1701[298]), Add(Add(GetC(st_854, "s", ref _ic1701[299]), GetC(q_1704, "hs", ref _ic1701[300])), ((V)(10D)))) ? V.True : V.False)) is var _t1712 && Truthy(_t1712) ? _t1712 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1704, "l", ref _ic1701[301])) - ToNum(GetC(st_854, "l", ref _ic1701[302])))))), Add(Add(GetC(q_1704, "hw", ref _ic1701[303]), ((V)(RW_45))), ((V)((Truthy(bo_1705) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_854, "ha", ref _ic1701[304]), (Truthy(bo_1705) ? 12D : (ToNum(GetC(q_1704, "hh", ref _ic1701[305])) - 2D))) && !SEqS(GetC(q_1704, "k", ref _ic1701[306]), "ramp"))) {
continue;
}
p_1706 = CallT(scr_855, V.Undef, GetC(st_854, "s", ref _ic1701[307]), GetC(st_854, "l", ref _ic1701[308]), GetC(st_854, "h", ref _ic1701[309]));
if (SEqS(GetC(q_1704, "k", ref _ic1701[310]), "ramp")) {
if (LtN(GetC(st_854, "ha", ref _ic1701[311]), 8D)) {
SetC(q_1704, "hit", ((V)(1D)), ref _ic1701[312]);
SetC(st_854, "vh", ((V)(470D)), ref _ic1701[313]);
SetC(st_854, "ha", ((V)(Max(ToNum(GetC(st_854, "ha", ref _ic1701[314])), 1D))), ref _ic1701[315]);
InvokeC(SFX_21, "boing", ref _mc1713[121]);
InvokeC(ctx_752, "toast", ref _mc1713[122], ((V)("Hop!")), p_1706.Get(0), ((V)((ToNum(p_1706.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1704, "hit", ((V)(1D)), ref _ic1701[316]);
if ((SEqS(GetC(q_1704, "k", ref _ic1701[317]), "boost") || SEqS(GetC(q_1704, "k", ref _ic1701[318]), "gold"))) {
double dv_1714 = 0;
dv_1714 = (((SEqS(GetC(q_1704, "k", ref _ic1701[319]), "gold") ? 12D : 6D) * ToNum(GetC(L_1699, "boost", ref _ic1701[320]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_854, "v", ref _ic1701[321])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_854, "v", 0, ((V)(dv_1714)), ref _ic1701[322]);
SetC(st_854, "boostT", ((V)(1D)), ref _ic1701[323]);
SetC(st_854, "punch", ((V)(1D)), ref _ic1701[324]);
SetC(st_854, "nitro", ((V)(1D)), ref _ic1701[325]);
SetC(st_854, "nk", ((V)((SEqS(GetC(q_1704, "k", ref _ic1701[326]), "gold") ? 1D : 0.65))), ref _ic1701[327]);
SetC(st_854, "shake", ((V)(Max(ToNum(GetC(st_854, "shake", ref _ic1701[328])), (SEqS(GetC(q_1704, "k", ref _ic1701[329]), "gold") ? 4D : 2.5)))), ref _ic1701[330]);
IncM(st_854, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1713[123]);
if (SEqS(GetC(q_1704, "k", ref _ic1701[331]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1713[124]);
SetC(st_854, "inv", ((V)(TURBO_74)), ref _ic1701[332]);
SetC(st_854, "mud", ((V)(0D)), ref _ic1701[333]);
SetC(st_854, "stun", ((V)(0D)), ref _ic1701[334]);
SetC(st_854, "shake", ((V)(7D)), ref _ic1701[335]);
}
Invoke(ctx_752, "toast", ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1704, "k", ref _ic1701[336]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1714)).End())), Add(p_1706.Get(0), ((V)(20D))), ((V)((ToNum(p_1706.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1704, "k", ref _ic1701[337]), "gold") ? "#ffe36e" : "#bfe8ff"))), (SEqS(GetC(q_1704, "k", ref _ic1701[338]), "gold") ? V.True : V.False));
Invoke(ctx_752, "burst", p_1706.Get(0), ((V)((ToNum(p_1706.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1704, "k", ref _ic1701[339]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[46], _ln[46], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1704, "el", ref _ic1701[340]))) {
SetC(GetC(GetC(q_1704, "el", ref _ic1701[341]), "style", ref _ic1701[342]), "opacity", ((V)(0.45)), ref _ic1701[343]);
}
continue;
}
if (GtN(GetC(st_854, "inv", ref _ic1701[344]), 0D)) {
if (SEqS(GetC(q_1704, "k", ref _ic1701[345]), "mud")) {
InvokeC(SFX_21, "pop", ref _mc1713[125]);
Invoke(ctx_752, "burst", p_1706.Get(0), ((V)((ToNum(p_1706.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[47], _ln[47], ((V)("#8a5a34")), ((V)(150D))));
continue;
}
InvokeC(SFX_21, "pop", ref _mc1713[126]);
SetC(st_854, "shake", ((V)(Max(ToNum(GetC(st_854, "shake", ref _ic1701[346])), 4D))), ref _ic1701[347]);
InvokeC(ctx_752, "toast", ref _mc1713[127], ((V)("Smash!")), Add(p_1706.Get(0), ((V)(20D))), ((V)((ToNum(p_1706.Get(1)) - 80D))), ((V)("#ffe36e")));
Invoke(ctx_752, "burst", Add(p_1706.Get(0), ((V)(14D))), ((V)((ToNum(p_1706.Get(1)) - 24D))), ((V)("star")), ((V)(8D)), Lit(ref _sh[48], _ln[48], ((V)(210D)), ((V)(2.6))));
Call(fling_817, V.Undef, q_1704, ((V)((Gt(GetC(st_854, "l", ref _ic1701[348]), GetC(q_1704, "l", ref _ic1701[349])) ? (-1D) : 1D))));
continue;
}
if (SEqS(GetC(q_1704, "k", ref _ic1701[350]), "mud")) {
SetC(st_854, "mud", ((V)(0.55)), ref _ic1701[351]);
IncM(st_854, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1713[128]);
InvokeC(ctx_752, "toast", ref _mc1713[129], ((V)("Mud!")), Add(p_1706.Get(0), ((V)(20D))), ((V)((ToNum(p_1706.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_752, "burst", p_1706.Get(0), ((V)((ToNum(p_1706.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[49], _ln[49], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1707 = (SEqS(GetC(q_1704, "k", ref _ic1701[352]), "hard") ? V.True : V.False);
dv_1708 = ((Truthy(hard_1707) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_854, "v", ref _ic1701[353])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_854, "v", ref _ic1701[354])) - VB_38))))) * ToNum(GetC(L_1699, "hit", ref _ic1701[355])));
v0_1709 = GetC(st_854, "v", ref _ic1701[356]);
SetC(st_854, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_854, "v", ref _ic1701[357])) - dv_1708)))), ref _ic1701[358]);
SetC(st_854, "stun", ((V)((Truthy(hard_1707) ? 0.6 : 0.35))), ref _ic1701[359]);
IncM(st_854, "bonks", 1D, false);
SetC(st_854, "shake", ((V)((Truthy(hard_1707) ? 7D : 3.5))), ref _ic1701[360]);
SetC(st_854, "lv", Add((GetC(st_854, "lv", ref _ic1701[361]) is var _t1715 && Truthy(_t1715) ? _t1715 : ((V)(0D))), ((V)((Gt(GetC(st_854, "l", ref _ic1701[362]), GetC(q_1704, "l", ref _ic1701[363])) ? 2.4 : (-2.4))))), ref _ic1701[364]);
if (Truthy(hard_1707)) {
InvokeC(SFX_21, "thud", ref _mc1713[130]);
InvokeC(me_842, "play", ref _mc1713[131], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1701[367]), V.Undef, Fn((V _arrowThis1732, int _argc1726, V _a1728, V _a1729, V _a1730, V _a1731, V[] _rest1727) => {
MC[] _mc1734 = _mc;
IC[] _ic1733 = _ic;
return ((SEqS(GetC(st_854, "phase", ref _ic1733[366]), "ride") ? V.True : V.False) is var _t1735 && !Truthy(_t1735) ? _t1735 : InvokeC(me_842, "play", ref _mc1734[133], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1713[134]);
}
InvokeC(ctx_752, "toast", ref _mc1713[135], ((V)(string.Concat((Truthy(hard_1707) ? "Bonk!" : "Oof!"), (((ToNum(v0_1709) - ToNum(GetC(st_854, "v", ref _ic1701[369]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1709) - ToNum(GetC(st_854, "v", ref _ic1701[368]))))).End() : "")))), Add(p_1706.Get(0), ((V)(20D))), ((V)((ToNum(p_1706.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_752, "burst", p_1706.Get(0), ((V)((ToNum(p_1706.Get(1)) - 30D))), ((V)((Truthy(hard_1707) ? "star" : "dust"))), ((V)((Truthy(hard_1707) ? 8D : 9D))), Lit(ref _sh[50], _ln[50], ((V)(110D)), (SEqS(GetC(q_1704, "t", ref _ic1701[372]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1704, "t", ref _ic1701[371]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1704, "t", ref _ic1701[370]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1704, "el", ref _ic1701[373]) is var _t1736 && !Truthy(_t1736) ? _t1736 : (!SEqS(GetC(q_1704, "t", ref _ic1701[374]), "rock") ? V.True : V.False)) is var _t1737 && !Truthy(_t1737) ? _t1737 : (!SEqS(GetC(q_1704, "t", ref _ic1701[375]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1704, "el", ref _ic1701[376]), "classList", ref _ic1701[377]), "add", ref _mc1713[136], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_866 = Fn((V _self1738, int _argc1739, V _a1741, V _a1742, V _a1743, V _a1744, V[] _rest1740) => {
MC[] _mc1749 = _mc;
IC[] _ic1748 = _ic;
double vs_1745 = 0;
Tup p_1746 = default;
Tup tr_1747 = default;
if (_self1738.IsNullish) _self1738 = GlobalV;
SetC(st_854, "phase", ((V)("fly")), ref _ic1748[378]);
SetC(st_854, "lipV", GetC(st_854, "v", ref _ic1748[379]), ref _ic1748[380]);
SetC(st_854, "tf", tNow_848, ref _ic1748[381]);
vs_1745 = (ToNum(GetC(st_854, "v", ref _ic1748[382])) * KV_40);
SetC(st_854, "vs", ((V)((vs_1745 * 0.45))), ref _ic1748[383]);
SetC(st_854, "vh", ((V)((360D + (0.35 * vs_1745)))), ref _ic1748[384]);
SetC(st_854, "h", Call(HS_64, V.Undef, LEN_57), ref _ic1748[385]);
InvokeC(SFX_21, "boing", ref _mc1749[137]);
InvokeC(SFX_21, "whoosh", ref _mc1749[138]);
p_1746 = CallT(scr_855, V.Undef, GetC(st_854, "s", ref _ic1748[386]), GetC(st_854, "l", ref _ic1748[387]), GetC(st_854, "h", ref _ic1748[388]));
Invoke(ctx_752, "burst", p_1746.Get(0), p_1746.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[51], _ln[51], ((V)(170D))));
tr_1747 = CallT(tierOf_66, V.Undef, GetC(st_854, "v", ref _ic1748[389]));
Invoke(ctx_752, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_854, "v", ref _ic1748[390])))).S(" km/h!").End())), ((V)((ToNum(W_755) / 2D))), ((V)(96D)), tr_1747.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_854, "v", ref _ic1748[391]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1748[394]), V.Undef, Fn((V _arrowThis1766, int _argc1760, V _a1762, V _a1763, V _a1764, V _a1765, V[] _rest1761) => {
MC[] _mc1768 = _mc;
IC[] _ic1767 = _ic;
return ((SEqS(GetC(st_854, "phase", ref _ic1767[393]), "fly") ? V.True : V.False) is var _t1769 && !Truthy(_t1769) ? _t1769 : InvokeC(ctx_752, "toast", ref _mc1768[140], ((V)("Wheee!")), ((V)((ToNum(W_755) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
Call(windSet_840, V.Undef, GetC(st_854, "v", ref _ic1748[395]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
unflash_867 = Fn((V _self1770, int _argc1771, V ms_1777, V _a1774, V _a1775, V _a1776, V[] _rest1772) => {
MC[] _mc1783 = _mc;
IC[] _ic1782 = _ic;
V t1_1778 = default;
double n_1779 = 0;
V t2_1780 = default;
V @out_1781 = default;
if (_self1770.IsNullish) _self1770 = GlobalV;
t1_1778 = InvokeC(GV("performance", ref _ic1782[396]), "now", ref _mc1783[141]);
n_1779 = 0D;
t2_1780 = ((V)(0D));
@out_1781 = Fn((V _arrowThis1790, int _argc1784, V _a1786, V _a1787, V _a1788, V _a1789, V[] _rest1785) => {
MC[] _mc1794 = _mc;
IC[] _ic1793 = _ic;
V now_1791 = default;
double v_1792 = 0;
now_1791 = InvokeC(GV("performance", ref _ic1793[397]), "now", ref _mc1794[142]);
if (!(Truthy(t2_1780))) {
if (Truthy((((!SEq(GetC(GV("window", ref _ic1793[398]), "__ygBusy", ref _ic1793[399]), V.Undef) && ((ToNum(now_1791) - ToNum(t1_1778)) < 700D)) ? V.True : V.False) is var _t1796 && !Truthy(_t1796) ? _t1796 : (((++n_1779 < 4D) ? V.True : V.False) is var _t1795 && Truthy(_t1795) ? _t1795 : GetC(GV("window", ref _ic1793[400]), "__ygBusy", ref _ic1793[401]))))) {
return Call(GV("requestAnimationFrame", ref _ic1793[402]), V.Undef, @out_1781);
}
t2_1780 = now_1791;
}
v_1792 = (1D - ((ToNum(now_1791) - ToNum(t2_1780)) / ToNum(ms_1777)));
InvokeC(flash_837, "setAttribute", ref _mc1794[143], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1792)))));
if ((v_1792 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1793[403]), V.Undef, @out_1781);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1782[404]), V.Undef, @out_1781);
return default;
}, 1, "unflash", false);
transition_868 = Fn((V _self1797, int _argc1798, V _a1800, V _a1801, V _a1802, V _a1803, V[] _rest1799) => {
MC[] _mc1807 = _mc;
IC[] _ic1806 = _ic;
V t0_1804 = default;
V fade_1805 = default;
if (_self1797.IsNullish) _self1797 = GlobalV;
SetC(st_854, "tr", ((V)(1D)), ref _ic1806[405]);
t0_1804 = InvokeC(GV("performance", ref _ic1806[406]), "now", ref _mc1807[144]);
InvokeC(SFX_21, "whoosh", ref _mc1807[145]);
fade_1805 = Fn((V _arrowThis1814, int _argc1808, V _a1810, V _a1811, V _a1812, V _a1813, V[] _rest1809) => {
MC[] _mc1817 = _mc;
IC[] _ic1816 = _ic;
double u_1815 = 0;
u_1815 = ((ToNum(InvokeC(GV("performance", ref _ic1816[407]), "now", ref _mc1817[146])) - ToNum(t0_1804)) / 160D);
InvokeC(flash_837, "setAttribute", ref _mc1817[147], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1815)))));
if ((u_1815 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1816[408]), V.Undef, fade_1805);
}
InvokeC(Arr(slideBg_758, wL_759, skyR_763, wB_764, wF_774, speedL_782, hud_783), "forEach", ref _mc1817[148], Fn((V _arrowThis1825, int _argc1818, V e_1824, V _a1821, V _a1822, V _a1823, V[] _rest1819) => {
IC[] _ic1826 = _ic;
return SetC(GetC(e_1824, "style", ref _ic1826[409]), "display", ((V)("none")), ref _ic1826[410]);
}, 1, "", true));
SetC(stands_785, "length", ((V)(0D)), ref _ic1816[411]);
SetC(GetC(scB_773, "style", ref _ic1816[412]), "display", ((V)("")), ref _ic1816[413]);
SetC(GetC(scF_781, "style", ref _ic1816[414]), "display", ((V)("")), ref _ic1816[415]);
Call(windOff_841, V.Undef);
if ((Round(ToNum(GetC(st_854, "lipV", ref _ic1816[416]))) >= 90D)) {
dive_851 = Call(diveScene_873, V.Undef);
SetC(st_854, "phase", ((V)("dive")), ref _ic1816[417]);
} else {
pool_850 = Call(poolScene_874, V.Undef);
SetC(st_854, "phase", ((V)("pool")), ref _ic1816[418]);
}
Call(unflash_867, V.Undef, ((V)(320D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1806[419]), V.Undef, fade_1805);
return default;
}, 0, "transition", false);
beep_872 = Fn((V _self1827, int _argc1828, V f0_1834, V f1_1835, V dur_1836, V vol_1837, V[] _rest1829) => {
MC[] _mc1848 = _mc;
IC[] _ic1846 = _ic;
V a_1841 = default;
V t_1842 = default;
V o_1843 = default;
V g_1844 = default;
V type_1838 = default;
V delay_1839 = default;
V nm_1840 = default;
if (_self1827.IsNullish) _self1827 = GlobalV;
type_1838 = (_argc1828 > 4 ? _rest1829[0] : V.Undef);
delay_1839 = (_argc1828 > 5 ? _rest1829[1] : V.Undef);
nm_1840 = (_argc1828 > 6 ? _rest1829[2] : V.Undef);
if (Truthy(NOAC_870)) {
if (Truthy((nm_1840 is var _t1845 && !Truthy(_t1845) ? _t1845 : GetK(SFX_21, nm_1840)))) {
InvokeK(SFX_21, nm_1840);
}
return default;
}
a_1841 = Call(snd_871, V.Undef);
if (!(Truthy(a_1841))) {
return default;
}
t_1842 = Add(GetC(a_1841, "currentTime", ref _ic1846[420]), (delay_1839 is var _t1847 && Truthy(_t1847) ? _t1847 : ((V)(0D))));
o_1843 = InvokeC(a_1841, "createOscillator", ref _mc1848[149]);
g_1844 = InvokeC(a_1841, "createGain", ref _mc1848[150]);
SetC(o_1843, "type", (type_1838 is var _t1849 && Truthy(_t1849) ? _t1849 : ((V)("sine"))), ref _ic1846[421]);
InvokeC(GetC(o_1843, "frequency", ref _ic1846[422]), "setValueAtTime", ref _mc1848[151], f0_1834, t_1842);
InvokeC(GetC(o_1843, "frequency", ref _ic1846[423]), "exponentialRampToValueAtTime", ref _mc1848[152], f1_1835, Add(t_1842, dur_1836));
InvokeC(GetC(g_1844, "gain", ref _ic1846[424]), "setValueAtTime", ref _mc1848[153], ((V)(0.0001)), t_1842);
InvokeC(GetC(g_1844, "gain", ref _ic1846[425]), "exponentialRampToValueAtTime", ref _mc1848[154], vol_1837, Add(t_1842, ((V)(Min(0.06, (ToNum(dur_1836) / 4D))))));
InvokeC(GetC(g_1844, "gain", ref _ic1846[426]), "setValueAtTime", ref _mc1848[155], vol_1837, Add(t_1842, ((V)((ToNum(dur_1836) * 0.8)))));
InvokeC(GetC(g_1844, "gain", ref _ic1846[427]), "exponentialRampToValueAtTime", ref _mc1848[156], ((V)(0.0001)), Add(t_1842, dur_1836));
InvokeC(o_1843, "connect", ref _mc1848[157], g_1844);
InvokeC(g_1844, "connect", ref _mc1848[158], GetC(a_1841, "destination", ref _ic1846[428]));
InvokeC(o_1843, "start", ref _mc1848[159], t_1842);
InvokeC(o_1843, "stop", ref _mc1848[160], Add(Add(t_1842, dur_1836), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_873 = Fn((V _self1850, int _argc1851, V _a1853, V _a1854, V _a1855, V _a1856, V[] _rest1852) => {
MC[] _mc1889 = _mc;
IC[] _ic1868 = _ic;
V T0_1857 = default;
double DUR_1858 = 0;
V R_1859 = default;
V gB_1860 = default;
V gF_1861 = default;
V done_1862 = default;
V cloud_1863 = default;
V layer_1864 = default;
V far_1865 = default;
V mid_1866 = default;
V near_1867 = default;
if (_self1850.IsNullish) _self1850 = GlobalV;
T0_1857 = tNow_848;
DUR_1858 = 1500D;
R_1859 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1860 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_773);
gF_1861 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
done_1862 = (false ? V.True : V.False);
SetC(GetC(scB_773, "style", ref _ic1868[429]), "display", ((V)("")), ref _ic1868[430]);
SetC(GetC(scF_781, "style", ref _ic1868[431]), "display", ((V)("")), ref _ic1868[432]);
SetC(gB_1860, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"").V(Add(H_756, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1868[433]);
cloud_1863 = ((V)("<g fill=\"#ffffff\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>"));
layer_1864 = Fn((V _arrowThis1881, int _argc1869, V n_1875, V par_1876, V s0_1877, V s1_1878, V[] _rest1870) => {
MC[] _mc1888 = _mc;
IC[] _ic1887 = _ic;
V L_1882 = default;
V o_1879 = default;
V spd_1880 = default;
o_1879 = (_argc1869 > 4 ? _rest1870[0] : V.Undef);
spd_1880 = (_argc1869 > 5 ? _rest1870[1] : V.Undef);
L_1882 = Arr();
{
double j_1883 = 0;
j_1883 = 0D;
while (true) {
if (!(Lt(((V)(j_1883)), n_1875))) break;
V e_1885 = default;
V s_1886 = default;
e_1885 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[52], _ln[52], o_1879), par_1876);
s_1886 = Call(r2_20, V.Undef, Add(s0_1877, ((V)((ToNum(Call(R_1859, V.Undef)) * (ToNum(s1_1878) - ToNum(s0_1877)))))));
SetC(e_1885, "innerHTML", cloud_1863, ref _ic1887[434]);
PushC(L_1882, ref _mc1888[161], Lit(ref _sh[53], _ln[53], e_1885, s_1886, ((V)(((ToNum(Add(((V)(j_1883)), Call(R_1859, V.Undef))) / ToNum(n_1875)) * ToNum(W_755)))), ((V)(((ToNum(Call(R_1859, V.Undef)) * ToNum(Add(H_756, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1880) * (0.8 + (ToNum(Call(R_1859, V.Undef)) * 0.4)))))));
j_1883++;
}
}
return L_1882;
return default;
}, 6, "", true);
far_1865 = Call(layer_1864, V.Undef, ((V)(9D)), gB_1860, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1866 = Call(layer_1864, V.Undef, ((V)(5D)), gB_1860, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1867 = Call(layer_1864, V.Undef, ((V)(3D)), gF_1861, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_842, "hide", ref _mc1889[162], (false ? V.True : V.False));
InvokeC(me_842, "yaw", ref _mc1889[163], ((V)(0D)));
InvokeC(me_842, "depth", ref _mc1889[164], ((V)(0D)));
InvokeC(me_842, "play", ref _mc1889[165], ((V)("idle")));
InvokeC(ctx_752, "timer", ref _mc1889[166], ((V)("")));
Call(beep_872, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1890, int _argc1891, V dt_1897, V t_1898, V _a1895, V _a1896, V[] _rest1892) => {
MC[] _mc1922 = _mc;
IC[] _ic1923 = _ic;
double u_1899 = 0;
double q_1900 = 0;
double acc_1901 = 0;
V y_1902 = default;
if (_self1890.IsNullish) _self1890 = GlobalV;
u_1899 = ((ToNum(t_1898) - ToNum(T0_1857)) / DUR_1858);
q_1900 = ((ToNum(t_1898) - ToNum(T0_1857)) / 1000D);
acc_1901 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1899 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1865, mid_1866, near_1867), "forEach", ref _mc1922[169], Fn((V _arrowThis1910, int _argc1903, V L_1909, V _a1906, V _a1907, V _a1908, V[] _rest1904) => {
MC[] _mc1921 = _mc;
return InvokeC(L_1909, "forEach", ref _mc1921[168], Fn((V _arrowThis1918, int _argc1911, V c_1917, V _a1914, V _a1915, V _a1916, V[] _rest1912) => {
MC[] _mc1920 = _mc;
IC[] _ic1919 = _ic;
OpSetC(c_1917, "y", 1, ((V)(((ToNum(GetC(c_1917, "spd", ref _ic1919[435])) * acc_1901) * ToNum(dt_1897)))), ref _ic1919[436]);
if (LtN(GetC(c_1917, "y", ref _ic1919[437]), (-220D))) {
SetC(c_1917, "y", Add(Add(H_756, ((V)(160D))), ((V)((ToNum(Call(R_1859, V.Undef)) * 120D)))), ref _ic1919[438]);
SetC(c_1917, "x", ((V)((ToNum(Call(R_1859, V.Undef)) * ToNum(W_755)))), ref _ic1919[439]);
}
InvokeC(GetC(c_1917, "e", ref _ic1919[443]), "setAttribute", ref _mc1920[167], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1917, "x", ref _ic1919[440]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1917, "y", ref _ic1919[441]))).S(") scale(").V(GetC(c_1917, "s", ref _ic1919[442])).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1902 = ((u_1899 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_756) * 0.56))), ((V)((1D - Pow((1D - (u_1899 / 0.18)), 2D))))) : ((V)(((u_1899 > 0.8) ? ((ToNum(H_756) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1899 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_756) * 0.6) + 170D))) : ((ToNum(H_756) * 0.56) + (6D * FdLibm.Sin((q_1900 * 9D))))))));
InvokeC(me_842, "set", ref _mc1922[172], ((V)((((ToNum(W_755) / 2D) + (10D * FdLibm.Sin((q_1900 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1923[444]), "random", ref _mc1922[170])) - 0.5) * 3D)))), Add(y_1902, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1923[445]), "random", ref _mc1922[171])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_842, "rot", ref _mc1922[173], ((V)((5D * FdLibm.Sin((q_1900 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_842, "pose", ref _mc1922[174], NewObj(9).Spread(Call(HUP_853, V.Undef, ((V)(q_1900)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1900 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1900 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1900 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1900 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1899 >= 1D) && !(Truthy(done_1862)))) {
V t0_1924 = default;
V fade_1925 = default;
done_1862 = (true ? V.True : V.False);
t0_1924 = InvokeC(GV("performance", ref _ic1923[446]), "now", ref _mc1922[175]);
fade_1925 = Fn((V _arrowThis1932, int _argc1926, V _a1928, V _a1929, V _a1930, V _a1931, V[] _rest1927) => {
MC[] _mc1935 = _mc;
IC[] _ic1934 = _ic;
double w_1933 = 0;
w_1933 = ((ToNum(InvokeC(GV("performance", ref _ic1934[447]), "now", ref _mc1935[176])) - ToNum(t0_1924)) / 110D);
InvokeC(flash_837, "setAttribute", ref _mc1935[177], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1933)))));
if ((w_1933 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1934[448]), V.Undef, fade_1925);
}
InvokeC(gB_1860, "remove", ref _mc1935[178]);
InvokeC(gF_1861, "remove", ref _mc1935[179]);
InvokeC(me_842, "rot", ref _mc1935[180], ((V)(0D)));
dive_851 = V.Null;
pool_850 = Call(poolScene_874, V.Undef);
SetC(st_854, "phase", ((V)("pool")), ref _ic1934[449]);
Call(unflash_867, V.Undef, ((V)(280D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1923[450]), V.Undef, fade_1925);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_874 = Fn((V _self1936, int _argc1937, V _a1939, V _a1940, V _a1941, V _a1942, V[] _rest1938) => {
MC[] _mc2941 = _mc;
IC[] _ic2914 = _ic;
V k_1943 = default;
V v_1944 = default;
Tup tr_1945 = default;
double pts_1946 = 0;
double PX_1947 = 0;
double PY_1948 = 0;
double RX_1949 = 0;
double RY_1950 = 0;
double TB_1951 = 0;
double IR_1952 = 0;
double WY_1953 = 0;
double LX_1954 = 0;
V ell_1955 = default;
JsStrBuf b_1956 = null;
V R_1957 = default;
V water_1958 = default;
V duck_1959 = default;
V ballS_1960 = default;
V duckG_1961 = default;
V ballG_1962 = default;
V waterW_1963 = default;
V flood_1964 = default;
double YW_1965 = 0;
V splG_1966 = default;
V wc_1967 = default;
V waterF_1968 = default;
V ringG_1969 = default;
V rings_1970 = default;
V front_1971 = default;
V spillG_1972 = default;
JsStrBuf f_1973 = null;
V spots_1974 = default;
double vr_1975 = 0;
double LV_1976 = 0;
V BIG_1977 = default;
double PLAY_1978 = 0;
V T0p_1979 = default;
V noticeAt_1980 = default;
V fallAt_1981 = default;
V hitAt_1982 = default;
double FX0_1983 = 0;
V meXA_1984 = default;
V UPL_1985 = default;
V fx_1986 = default;
V r4_1987 = default;
V at_1988 = default;
V pre_1989 = default;
V BIGs_1990 = default;
V hit_1991 = default;
V WO_1992 = default;
V WB_1993 = default;
V WL_1994 = default;
double km_1995 = 0;
double HSTOP_1996 = 0;
double H1_1997 = 0;
double R1_1998 = 0;
double H2_1999 = 0;
double WC_2000 = 0;
double CV_2001 = 0;
V LENS_2002 = default;
double T2_2003 = 0;
double HOLD_2004 = 0;
double T3_2005 = 0;
double POP_2006 = 0;
V Rq_2007 = default;
V ringL_2008 = default;
V jetG_2009 = default;
V dropG_2010 = default;
V foam_2011 = default;
V foamPatch_2012 = default;
V srings_2013 = default;
V minis_2014 = default;
V splats_2015 = default;
V drops_2016 = default;
V spawn_2017 = default;
V inPool_2018 = default;
V su_2019 = default;
V land_2020 = default;
V crowns_2021 = default;
V crownUpd_2022 = default;
V colE_2023 = default;
V colC_2024 = default;
V colH_2025 = default;
double headOut_2026 = 0;
V colD_2027 = default;
V colUpd_2028 = default;
V bow_2029 = default;
V splashUpd_2030 = default;
double U0_2031 = 0;
double F0_2032 = 0;
double F1_2033 = 0;
double CR0_2034 = 0;
double CR1_2035 = 0;
double CBR_2036 = 0;
double CH_2037 = 0;
double CD_2038 = 0;
double CTOP_2039 = 0;
V cvId_2040 = default;
V cvG_2041 = default;
V lensG_2042 = default;
V plG_2043 = default;
V cvBody_2044 = default;
V cvLight_2045 = default;
V cvFoam_2046 = default;
V cvEdge_2047 = default;
V SH_2048 = default;
V fallG_2049 = default;
V sheet_2050 = default;
V shB_2051 = default;
V shT_2052 = default;
V stB_2053 = default;
V stT_2054 = default;
V cvIn_2055 = default;
V caus_2056 = default;
V bubs_2057 = default;
V strk_2058 = default;
double nB_2059 = 0;
V blg_2060 = default;
V fng_2061 = default;
V hmp_2062 = default;
V fdr_2063 = default;
V cspr_2064 = default;
double nL_2065 = 0;
V eTop_2066 = default;
V lens_2067 = default;
double cvSfx_2068 = 0;
double cvHit_2069 = 0;
double cvFell_2070 = 0;
double cvIO_2071 = 0;
V cvB_2072 = default;
V cvUpd_2073 = default;
V plumeP_2074 = default;
V shakeOff_2075 = default;
V laugh_2076 = default;
V shakeG_2077 = default;
double DROP_2078 = 0;
V lvlY_2079 = default;
V preScene_2080 = default;
V bigScene_2081 = default;
V boom_2082 = default;
if (_self1936.IsNullish) _self1936 = GlobalV;
crownUpd_2022 = Fn((V _self2083, int _argc2084, V c_2090, V w_2091, V _a2088, V _a2089, V[] _rest2085) => {
MC[] _mc2102 = _mc;
IC[] _ic2101 = _ic;
double up_2092 = 0;
V fall_2093 = default;
double hk_2094 = 0;
double rr_2095 = 0;
double ry_2096 = 0;
double tr_2097 = 0;
V P_2098 = default;
V half_2099 = default;
Tup fr_2100 = default;
if (_self2083.IsNullish) _self2083 = GlobalV;
if ((!(Truthy(GetC(c_2090, "on", ref _ic2101[451]))) || LtN(w_2091, 0D))) {
InvokeC(GetC(c_2090, "b", ref _ic2101[452]), "setAttribute", ref _mc2102[181], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2090, "f", ref _ic2101[453]), "setAttribute", ref _mc2102[182], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2090, "hl", ref _ic2101[454]), "setAttribute", ref _mc2102[183], ((V)("d")), ((V)("")));
return default;
}
up_2092 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2091) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2093 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2091) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_2094 = (up_2092 * (1D - (ToNum(fall_2093) * ToNum(fall_2093))));
rr_2095 = (ToNum(GetC(c_2090, "R", ref _ic2101[455])) * ((0.45 + (0.55 * up_2092)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2091) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_2096 = (rr_2095 * 0.24);
tr_2097 = (2.5 + (3D * km_1995));
P_2098 = FnTup((V _arrowThis2111, int _argc2103, V a_2109, V h_2110, V _a2107, V _a2108, V[] _rest2104) => {
IC[] _ic2115 = _ic;
double x_2112 = 0;
double y_2113 = 0;
double f_2114 = 0;
x_2112 = (FdLibm.Cos(ToNum(a_2109)) * rr_2095);
y_2113 = (FdLibm.Sin(ToNum(a_2109)) * ry_2096);
f_2114 = (1D + ((0.2 * ToNum(h_2110)) / Max(1D, ToNum(GetC(c_2090, "H", ref _ic2115[456])))));
return new Tup(((V)((LX_1954 + (x_2112 * f_2114)))), ((V)(((WY_1953 + (y_2113 * f_2114)) - ToNum(h_2110)))));
return default;
}, 2, "", true);
if ((GeN(w_2091, 0.42) && !(Truthy(GetC(c_2090, "out", ref _ic2101[457]))))) {
SetC(c_2090, "out", ((V)(1D)), ref _ic2101[458]);
{
double i_2116 = 0;
i_2116 = 0D;
while (true) {
if (!((i_2116 < (2D * ToNum(GetC(c_2090, "n", ref _ic2101[459])))))) break;
double a_2118 = 0;
Tup p_2119 = default;
a_2118 = ((i_2116 / (2D * ToNum(GetC(c_2090, "n", ref _ic2101[460])))) * ToNum(TAU_22));
p_2119 = CallT(P_2098, V.Undef, ((V)(a_2118)), ((V)((ToNum(GetC(c_2090, "H", ref _ic2101[461])) * 0.9))));
Call(spawn_2017, V.Undef, p_2119.Get(0), p_2119.Get(1), ((V)(((FdLibm.Cos(a_2118) * (50D + (140D * km_1995))) * (0.6 + (ToNum(Call(Rq_2007, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1995))) * (0.5 + (ToNum(Call(Rq_2007, V.Undef)) * 0.6))))), ((V)((tr_2097 * 1.1))), ((V)(((WY_1953 + ((FdLibm.Sin(a_2118) * ry_2096) * 1.4)) + 6D))));
i_2116 = (i_2116 + 2D);
}
}
}
if ((hk_2094 < 0.02)) {
InvokeC(GetC(c_2090, "b", ref _ic2101[462]), "setAttribute", ref _mc2102[184], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2090, "f", ref _ic2101[463]), "setAttribute", ref _mc2102[185], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2090, "hl", ref _ic2101[464]), "setAttribute", ref _mc2102[186], ((V)("d")), ((V)("")));
return default;
}
half_2099 = FnTup((V _arrowThis2129, int _argc2120, V a0_2126, V a1_2127, V tips_2128, V _a2125, V[] _rest2121) => {
MC[] _mc2142 = _mc;
IC[] _ic2135 = _ic;
V N_2130 = default;
V @base_2131 = default;
V top_2132 = default;
JsStrBuf tipd_2133 = null;
JsStrBuf d_2134 = null;
N_2130 = GetC(c_2090, "n", ref _ic2135[465]);
@base_2131 = Arr();
top_2132 = Arr();
tipd_2133 = JsStrBuf.Local("");
{
double i_2136 = 0;
i_2136 = 0D;
while (true) {
if (!(Le(((V)(i_2136)), N_2130))) break;
V a_2138 = default;
V spike_2139 = default;
double h_2140 = 0;
V p_2141 = default;
a_2138 = Add(a0_2126, ((V)((((ToNum(a1_2127) - ToNum(a0_2126)) * i_2136) / ToNum(N_2130)))));
spike_2139 = (((i_2136 % 2D) == 0D) ? V.True : V.False);
h_2140 = ((ToNum(GetC(c_2090, "H", ref _ic2135[466])) * hk_2094) * (Truthy(spike_2139) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2136 * 2.7))), GetC(c_2090, "R", ref _ic2135[467]))))))) : 0.5));
PushC(@base_2131, ref _mc2142[187], Call(P_2098, V.Undef, a_2138, ((V)(0D))));
p_2141 = Call(P_2098, V.Undef, a_2138, ((V)(h_2140)));
PushC(top_2132, ref _mc2142[188], p_2141);
if (Truthy((spike_2139 is var _t2143 && !Truthy(_t2143) ? _t2143 : tips_2128))) {
tipd_2133.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2141, 0), ((V)(tr_2097))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2141, 1)) - (tr_2097 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_2097)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2097)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_2097))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_2097)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2097)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_2097))))).S(" 0");
}
i_2136++;
}
}
d_2134 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2131, "map", ref _mc2142[189], Fn((V _arrowThis2151, int _argc2144, V p_2150, V _a2147, V _a2148, V _a2149, V[] _rest2145) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2150, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2150, 1))).End()));
}, 1, "", true)), "join", ref _mc2142[190], ((V)("L")))).End());
{
V i_2152 = default;
i_2152 = N_2130;
while (true) {
if (!(GeN(i_2152, 0D))) break;
V p_2154 = default;
p_2154 = GetK(top_2132, i_2152);
if (SEq(i_2152, N_2130)) {
d_2134.S("L").V(Call(r2_20, V.Undef, GetI(p_2154, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2154, 1)));
} else {
V q_2155 = default;
q_2155 = GetK(top_2132, Add(i_2152, ((V)(1D))));
d_2134.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2154, 0), GetI(q_2155, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2154, 1)), ToNum(GetI(q_2155, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2154, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2154, 1)));
}
PostInc(ref i_2152, -1D);
}
}
return new Tup(((V)(string.Concat(d_2134.Str, "Z", tipd_2133.Str))), top_2132);
return default;
}, 3, "", true);
InvokeC(GetC(c_2090, "b", ref _ic2101[468]), "setAttribute", ref _mc2102[191], ((V)("d")), CallT(half_2099, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_2094 > 0.5) ? V.True : V.False)).Get(0));
fr_2100 = CallT(half_2099, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_2094 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_2090, "f", ref _ic2101[469]), "setAttribute", ref _mc2102[192], ((V)("d")), fr_2100.Get(0));
InvokeC(GetC(c_2090, "hl", ref _ic2101[471]), "setAttribute", ref _mc2102[196], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_2100.Get(1), "slice", ref _mc2102[193], ((V)(2D)), ((V)((-2D)))), "map", ref _mc2102[194], Fn((V _arrowThis2163, int _argc2156, V p_2162, V _a2159, V _a2160, V _a2161, V[] _rest2157) => {
IC[] _ic2164 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2162, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2162, 1), ((V)(((ToNum(GetC(c_2090, "H", ref _ic2164[470])) * hk_2094) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc2102[195], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_2028 = Fn((V _self2165, int _argc2166, V w_2172, V _a2169, V _a2170, V _a2171, V[] _rest2167) => {
MC[] _mc2183 = _mc;
double up_2173 = 0;
V fall_2174 = default;
double wob_2175 = 0;
double h_2176 = 0;
double wb_2177 = 0;
double wn_2178 = 0;
double rh_2179 = 0;
if (_self2165.IsNullish) _self2165 = GlobalV;
if (((H2_1999 <= 0D) || LtN(w_2172, 0D))) {
return default;
}
up_2173 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2172) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2174 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2172) - HOLD_2004) + T2_2003) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2175 = ((GtN(w_2172, 0.42) && LtN(w_2172, (HOLD_2004 - T2_2003))) ? (FdLibm.Sin((ToNum(w_2172) * 34D)) * 3D) : 0D);
h_2176 = (((H2_1999 * up_2173) * (1D - (ToNum(fall_2174) * ToNum(fall_2174)))) + wob_2175);
if ((GeN(w_2172, (HOLD_2004 - T2_2003)) && !(NumTruthy(headOut_2026)))) {
double rh_2180 = 0;
headOut_2026 = 1D;
rh_2180 = (WC_2000 * 0.7);
Call(spawn_2017, V.Undef, ((V)(LX_1954)), ((V)(((WY_1953 - H2_1999) + rh_2180))), ((V)(((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1995)))), ((V)(rh_2180)), ((V)((WY_1953 + 4D))));
{
double i_2181 = 0;
i_2181 = 0D;
while (true) {
if (!((i_2181 < (6D + (8D * km_1995))))) break;
Call(spawn_2017, V.Undef, ((V)((LX_1954 + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * WC_2000)))), ((V)(((WY_1953 - H2_1999) + rh_2180))), ((V)(((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * (160D + (200D * km_1995))))), ((V)((-(60D + (ToNum(Call(Rq_2007, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_2007, V.Undef)) * 3.5)))), ((V)(((WY_1953 - 10D) + (ToNum(Call(Rq_2007, V.Undef)) * 40D)))));
i_2181++;
}
}
}
if ((h_2176 < 4D)) {
InvokeC(colE_2023, "setAttribute", ref _mc2183[197], ((V)("d")), ((V)("")));
InvokeC(colC_2024, "setAttribute", ref _mc2183[198], ((V)("d")), ((V)("")));
InvokeC(colH_2025, "setAttribute", ref _mc2183[199], ((V)("d")), ((V)("")));
return default;
}
wb_2177 = (WC_2000 * (1.1 + (0.7 * ToNum(fall_2174))));
wn_2178 = ((WC_2000 * 0.56) * (1D - (0.25 * ToNum(fall_2174))));
rh_2179 = (NumTruthy(headOut_2026) ? (wn_2178 * 0.95) : (WC_2000 * 0.7));
InvokeC(colE_2023, "setAttribute", ref _mc2183[200], ((V)("d")), Call(colD_2027, V.Undef, ((V)(h_2176)), ((V)(wb_2177)), ((V)(wn_2178)), ((V)(rh_2179)), ((V)(0D))));
InvokeC(colC_2024, "setAttribute", ref _mc2183[201], ((V)("d")), Call(colD_2027, V.Undef, ((V)((h_2176 * 0.92))), ((V)((wb_2177 * 0.4))), ((V)((wn_2178 * 0.38))), ((V)((rh_2179 * 0.42))), ((V)(((-wn_2178) * 0.2)))));
InvokeC(colH_2025, "setAttribute", ref _mc2183[202], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1954 - (wn_2178 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1953 - (h_2176 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1954 - (wn_2178 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1953 - h_2176) + (rh_2179 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_2030 = Fn((V _self2184, int _argc2185, V u_2191, V dt_2192, V _a2189, V _a2190, V[] _rest2186) => {
MC[] _mc2196 = _mc;
IC[] _ic2197 = _ic;
double w_2193 = 0;
V fo_2194 = default;
double fs_2195 = 0;
if (_self2184.IsNullish) _self2184 = GlobalV;
w_2193 = (ToNum(u_2191) - HSTOP_1996);
su_2019 = u_2191;
fo_2194 = (LtN(u_2191, HSTOP_1996) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2191) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2195 = (((0.35 + (0.65 * ToNum(fo_2194))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2193 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1995)));
InvokeC(foam_2011, "setAttribute", ref _mc2196[203], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1954).S(" ").N((WY_1953 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2195)))).S(")").End())));
InvokeC(foam_2011, "setAttribute", ref _mc2196[204], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2194) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2193 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
Call(at_1988, V.Undef, foamPatch_2012, ((V)(LX_1954)), ((V)((WY_1953 + 2D))), ((V)(((0.4 + (0.6 * km_1995)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2193 / 0.4))), ((V)(0.01)), ((V)(1D))))))), ((V)((((9D + (12D * km_1995)) / 21D) * ToNum(Call(cl_18, V.Undef, ((V)((w_2193 / 0.4))), ((V)(0.01)), ((V)(1D))))))));
InvokeC(foamPatch_2012, "setAttribute", ref _mc2196[205], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2193 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2193 > 0D) ? 1D : 0D))))));
if ((w_2193 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_854, "fan", ref _ic2197[472])))) {
double n_2198 = 0;
SetC(st_854, "fan", ((V)(1D)), ref _ic2197[473]);
n_2198 = Round((10D + (40D * km_1995)));
{
double i_2199 = 0;
i_2199 = 0D;
while (true) {
if (!((i_2199 < n_2198))) break;
double a_2201 = 0;
double sp_2202 = 0;
a_2201 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 2.3));
sp_2202 = ((150D + (380D * km_1995)) * (0.4 + (ToNum(Call(Rq_2007, V.Undef)) * 0.8)));
Call(spawn_2017, V.Undef, ((V)((LX_1954 + (FdLibm.Cos(a_2201) * 12D)))), ((V)((WY_1953 - 6D))), ((V)((FdLibm.Cos(a_2201) * sp_2202))), ((V)((FdLibm.Sin(a_2201) * sp_2202))), ((V)((2.5 + (ToNum(Call(Rq_2007, V.Undef)) * (3D + (4D * km_1995)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2201) * sp_2202)) > 220D) ? ((WY_1953 + 50D) + (ToNum(Call(Rq_2007, V.Undef)) * 90D)) : ((WY_1953 - 12D) + (ToNum(Call(Rq_2007, V.Undef)) * 36D))))));
i_2199++;
}
}
}
InvokeC(crowns_2021, "forEach", ref _mc2196[206], Fn((V _arrowThis2210, int _argc2203, V c_2209, V _a2206, V _a2207, V _a2208, V[] _rest2204) => {
IC[] _ic2211 = _ic;
return Call(crownUpd_2022, V.Undef, c_2209, ((V)(((w_2193 - ToNum(GetC(c_2209, "t0", ref _ic2211[474]))) * ToNum((GetC(c_2209, "sp", ref _ic2211[475]) is var _t2212 && Truthy(_t2212) ? _t2212 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_2028, V.Undef, ((V)((w_2193 - T2_2003))));
InvokeC(srings_2013, "forEach", ref _mc2196[208], Fn((V _arrowThis2220, int _argc2213, V r_2219, V _a2216, V _a2217, V _a2218, V[] _rest2214) => {
MC[] _mc2224 = _mc;
IC[] _ic2223 = _ic;
double q_2221 = 0;
double rr_2222 = 0;
q_2221 = (w_2193 - ToNum(GetC(r_2219, "d0", ref _ic2223[476])));
if (((q_2221 < 0D) || (GtN(GetC(r_2219, "d0", ref _ic2223[477]), 0.5) && (H2_1999 <= 0D)))) {
return default;
}
rr_2222 = (14D + ((((RX_1949 - IR_1952) - 24D) * (1D - FdLibm.Exp(((-q_2221) * 2.2)))) * (GtN(GetC(r_2219, "d0", ref _ic2223[478]), 0.5) ? 0.7 : 1D)));
Call(at_1988, V.Undef, GetC(r_2219, "e", ref _ic2223[479]), ((V)(LX_1954)), ((V)((WY_1953 + 2D))), ((V)((rr_2222 / 140D))), ((V)((rr_2222 / 140D))));
InvokeC(GetC(r_2219, "e", ref _ic2223[480]), "setAttribute", ref _mc2224[207], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2221 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
{
foreach (V _k2225 in new JsIter(drops_2016)) {
V q_2226 = default;
q_2226 = _k2225;
double sp_2227 = 0;
double sx_2228 = 0;
if (!(Truthy(GetC(q_2226, "on", ref _ic2197[481])))) {
continue;
}
OpSetC(q_2226, "vy", 0, ((V)((900D * ToNum(dt_2192)))), ref _ic2197[482]);
OpSetC(q_2226, "x", 0, ((V)((ToNum(GetC(q_2226, "vx", ref _ic2197[483])) * ToNum(dt_2192)))), ref _ic2197[484]);
OpSetC(q_2226, "y", 0, ((V)((ToNum(GetC(q_2226, "vy", ref _ic2197[485])) * ToNum(dt_2192)))), ref _ic2197[486]);
if ((GtN(GetC(q_2226, "vy", ref _ic2197[487]), 0D) && Ge(GetC(q_2226, "y", ref _ic2197[488]), GetC(q_2226, "ly", ref _ic2197[489])))) {
SetC(q_2226, "on", ((V)(0D)), ref _ic2197[490]);
SetC(GetC(GetC(q_2226, "g", ref _ic2197[491]), "style", ref _ic2197[492]), "display", ((V)("none")), ref _ic2197[493]);
if (!(Truthy(GetC(q_2226, "ns", ref _ic2197[494])))) {
Call(land_2020, V.Undef, GetC(q_2226, "x", ref _ic2197[495]), GetC(q_2226, "ly", ref _ic2197[496]));
}
continue;
}
sp_2227 = Hypot(ToNum(GetC(q_2226, "vx", ref _ic2197[497])), ToNum(GetC(q_2226, "vy", ref _ic2197[498])));
sx_2228 = (1D + Min(0.7, (sp_2227 / 1000D)));
InvokeC(GetC(q_2226, "g", ref _ic2197[503]), "setAttribute", ref _mc2196[209], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2226, "x", ref _ic2197[499]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2226, "y", ref _ic2197[500]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2226, "vy", ref _ic2197[501])), ToNum(GetC(q_2226, "vx", ref _ic2197[502]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2228)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2228))))).S(")").End())));
}
}
InvokeC(minis_2014, "forEach", ref _mc2196[212], Fn((V _arrowThis2236, int _argc2229, V o_2235, V _a2232, V _a2233, V _a2234, V[] _rest2230) => {
MC[] _mc2239 = _mc;
IC[] _ic2238 = _ic;
double q_2237 = 0;
q_2237 = (ToNum(su_2019) - ToNum(GetC(o_2235, "t0", ref _ic2238[504])));
if ((q_2237 > 0.6)) {
if ((q_2237 < 0.7)) {
InvokeC(GetC(o_2235, "e", ref _ic2238[505]), "setAttribute", ref _mc2239[210], ((V)("opacity")), ((V)(0D)));
}
return default;
}
{
double z_2240 = 0;
z_2240 = ((3D + ((20D * Max(0D, q_2237)) / 0.6)) / 23D);
Call(at_1988, V.Undef, GetC(o_2235, "e", ref _ic2238[506]), GetC(o_2235, "x", ref _ic2238[507]), GetC(o_2235, "y", ref _ic2238[508]), ((V)(z_2240)), ((V)(z_2240)));
}
InvokeC(GetC(o_2235, "e", ref _ic2238[509]), "setAttribute", ref _mc2239[211], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2237 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_2015, "forEach", ref _mc2196[215], Fn((V _arrowThis2248, int _argc2241, V o_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
MC[] _mc2252 = _mc;
IC[] _ic2251 = _ic;
double q_2249 = 0;
V g_2250 = default;
q_2249 = (ToNum(su_2019) - ToNum(GetC(o_2247, "t0", ref _ic2251[510])));
if ((q_2249 > 1.2)) {
if ((q_2249 < 1.3)) {
InvokeC(GetC(o_2247, "e", ref _ic2251[511]), "setAttribute", ref _mc2252[213], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2250 = Call(cl_18, V.Undef, ((V)((q_2249 / 0.08))), ((V)(0.1)), ((V)(1D)));
Call(at_1988, V.Undef, GetC(o_2247, "e", ref _ic2251[512]), GetC(o_2247, "x", ref _ic2251[513]), GetC(o_2247, "y", ref _ic2251[514]), g_2250, g_2250);
InvokeC(GetC(o_2247, "e", ref _ic2251[515]), "setAttribute", ref _mc2252[214], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2249 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_2073, V.Undef, ((V)(w_2193)), dt_2192);
if (Truthy(bow_2029)) {
InvokeC(bow_2029, "setAttribute", ref _mc2196[216], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2193 - ((CV_2001 >= 1D) ? CD_2038 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_2073 = Fn((V _self2253, int _argc2254, V w_2260, V dt_2261, V _a2258, V _a2259, V[] _rest2255) => {
MC[] _mc2272 = _mc;
IC[] _ic2271 = _ic;
double tau_2262 = 0;
V put_2263 = default;
double inO_2264 = 0;
if (_self2253.IsNullish) _self2253 = GlobalV;
{
foreach (V _k2265 in new JsIter(lens_2067)) {
V q_2266 = default;
q_2266 = _k2265;
double tau_2267 = 0;
double s_2268 = 0;
double sc_2269 = 0;
V lo_2270 = default;
tau_2267 = (ToNum(w_2260) - ToNum(GetC(q_2266, "ta", ref _ic2271[516])));
if ((tau_2267 < 0D)) {
continue;
}
if (Gt(((V)(tau_2267)), GetC(q_2266, "life", ref _ic2271[517]))) {
if (!(Truthy(GetC(q_2266, "gone", ref _ic2271[518])))) {
SetC(q_2266, "gone", ((V)(1D)), ref _ic2271[519]);
InvokeC(GetC(q_2266, "g", ref _ic2271[520]), "setAttribute", ref _mc2272[217], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(q_2266, "tr", ref _ic2271[521]), "setAttribute", ref _mc2272[218], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2268 = ((ToNum(GetC(q_2266, "v0", ref _ic2271[522])) * tau_2267) + (((0.5 * ToNum(GetC(q_2266, "a", ref _ic2271[523]))) * tau_2267) * tau_2267));
sc_2269 = ((tau_2267 < 0.08) ? (1.25 - ((0.25 * tau_2267) / 0.08)) : 1D);
InvokeC(GetC(q_2266, "g", ref _ic2271[527]), "setAttribute", ref _mc2272[219], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2266, "x", ref _ic2271[524]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2267 * 5D))), GetC(q_2266, "ph", ref _ic2271[525])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2266, "y0", ref _ic2271[526]), ((V)(s_2268))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2269)))).S(")").End())));
lo_2270 = Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2266, "life", ref _ic2271[528])) - tau_2267) / 0.35))), ((V)(0D)), ((V)(1D))));
InvokeC(GetC(q_2266, "g", ref _ic2271[529]), "setAttribute", ref _mc2272[220], ((V)("opacity")), lo_2270);
Call(at_1988, V.Undef, GetC(q_2266, "tr", ref _ic2271[530]), Add(GetC(q_2266, "x", ref _ic2271[531]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2267 * 5D))), GetC(q_2266, "ph", ref _ic2271[532])))))))), Add(GetC(q_2266, "y0", ref _ic2271[533]), ((V)(s_2268))), ((V)(sc_2269)), ((V)((sc_2269 * Max(0.01, (Min(s_2268, 90D) / 90D))))));
InvokeC(GetC(q_2266, "tr", ref _ic2271[534]), "setAttribute", ref _mc2272[221], ((V)("opacity")), lo_2270);
}
}
if ((CV_2001 <= 0D)) {
return default;
}
if ((LtN(w_2260, CR0_2034) || GtN(w_2260, (CD_2038 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_2041, "style", ref _ic2271[535]), "display", ref _ic2271[536]), "none")) {
SetC(GetC(cvG_2041, "style", ref _ic2271[537]), "display", ((V)("none")), ref _ic2271[538]);
}
return default;
}
SetC(GetC(cvG_2041, "style", ref _ic2271[539]), "display", ((V)("")), ref _ic2271[540]);
if (!(NumTruthy(cvSfx_2068))) {
cvSfx_2068 = 1D;
InvokeC(SFX_21, "splash", ref _mc2272[222]);
}
if (((!(NumTruthy(cvHit_2069)) && GeN(w_2260, CR1_2035)) && (CV_2001 > 0D))) {
cvHit_2069 = 1D;
InvokeC(SFX_21, "splash", ref _mc2272[223]);
}
tau_2262 = (ToNum(w_2260) - U0_2031);
put_2263 = Fn((V _arrowThis2282, int _argc2273, V e_2279, V y_2280, V on_2281, V _a2278, V[] _rest2274) => {
MC[] _mc2283 = _mc;
if (Truthy(on_2281)) {
Call(at_1988, V.Undef, e_2279, ((V)(0D)), y_2280, ((V)(1D)), ((V)(1D)));
}
InvokeC(e_2279, "setAttribute", ref _mc2283[224], ((V)("opacity")), ((V)((Truthy(on_2281) ? 1D : 0D))));
return default;
}, 3, "", true);
if (LtN(w_2260, F0_2032)) {
V xt_2284 = default;
V xb_2285 = default;
double yT_2286 = 0;
double yB_2287 = 0;
double wb0_2288 = 0;
double wb_2289 = 0;
double wt_2290 = 0;
V body_2291 = default;
V foam_2292 = default;
V light_2293 = default;
xt_2284 = Call(cl_18, V.Undef, ((V)((tau_2262 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2285 = Call(cl_18, V.Undef, ((V)(((tau_2262 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2286 = (WY_1953 - (((WY_1953 + (0.6 * ToNum(H_756))) * ToNum(xt_2284)) * (1.6 - (0.6 * ToNum(xt_2284)))));
yB_2287 = (WY_1953 - (((WY_1953 + (0.25 * ToNum(H_756))) * ToNum(xb_2285)) * (1.4 - (0.4 * ToNum(xb_2285)))));
wb0_2288 = (150D * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2262 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2289 = (wb0_2288 * (1D - (0.55 * ToNum(xb_2285))));
wt_2290 = (wb0_2288 * (1.15 + (1.9 * ToNum(xt_2284))));
body_2291 = ((V)(""));
foam_2292 = ((V)(""));
light_2293 = ((V)(""));
if ((((yB_2287 + 50D) > 0D) && ((yB_2287 - yT_2286) > 2D))) {
V P_2294 = default;
P_2294 = Call(plumeP_2074, V.Undef, ((V)(yT_2286)), ((V)(yB_2287)), ((V)(wb_2289)), ((V)(wt_2290)), w_2260, (LeN(xb_2285, 0D) ? V.True : V.False));
body_2291 = GetI(P_2294, 0);
foam_2292 = GetI(P_2294, 1);
light_2293 = GetI(Call(plumeP_2074, V.Undef, ((V)((yT_2286 + (0.14 * (yB_2287 - yT_2286))))), ((V)(yB_2287)), ((V)((wb_2289 * 0.5))), ((V)((wt_2290 * 0.58))), Add(w_2260, ((V)(1.7))), (LeN(xb_2285, 0D) ? V.True : V.False)), 0);
Object_assign(cvB_2072, Lit(ref _sh[54], _ln[54], ((V)(wt_2290)), ((V)(yT_2286))));
} else {
SetC(cvB_2072, "top", ((V)((-999D))), ref _ic2271[541]);
}
InvokeC(cvBody_2044, "setAttribute", ref _mc2272[225], ((V)("d")), body_2291);
InvokeC(cvEdge_2047, "setAttribute", ref _mc2272[226], ((V)("d")), body_2291);
InvokeC(cvFoam_2046, "setAttribute", ref _mc2272[227], ((V)("d")), foam_2292);
InvokeC(cvLight_2045, "setAttribute", ref _mc2272[228], ((V)("d")), light_2293);
} else {
V q_2295 = default;
V qd_2296 = default;
V yB_2297 = default;
V yT_2298 = default;
SetC(cvB_2072, "top", ((V)((-999D))), ref _ic2271[542]);
if (!(NumTruthy(cvFell_2070))) {
cvFell_2070 = 1D;
SetC(GetC(plG_2043, "style", ref _ic2271[543]), "display", ((V)("none")), ref _ic2271[544]);
}
q_2295 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2260) - F0_2032) / (F1_2033 - F0_2032)))), ((V)(0D)), ((V)(1D)));
qd_2296 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2260) - CH_2037) / (CD_2038 - CH_2037)))), ((V)(0D)), ((V)(1D)));
yB_2297 = (LtN(w_2260, F1_2033) ? ((V)(((-70D) + (ToNum(Add(H_756, ((V)(140D)))) * ((0.35 * ToNum(q_2295)) + ((0.65 * ToNum(q_2295)) * ToNum(q_2295))))))) : Add(Add(H_756, ((V)(70D))), ((V)((100D * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(w_2260) - F1_2033) / (CH_2037 - F1_2033)))), ((V)(0D)), ((V)(1D)))))))));
yT_2298 = Call(lerp_19, V.Undef, ((V)(CTOP_2039)), Add(H_756, ((V)(110D))), ((V)((ToNum(qd_2296) * ToNum(qd_2296)))));
Call(put_2263, V.Undef, shB_2051, yB_2297, (LtN(w_2260, CH_2037) ? V.True : V.False));
Call(put_2263, V.Undef, stB_2053, yB_2297, (LtN(w_2260, F1_2033) ? V.True : V.False));
Call(put_2263, V.Undef, shT_2052, yT_2298, (GeN(w_2260, CH_2037) ? V.True : V.False));
Call(put_2263, V.Undef, stT_2054, yT_2298, (GeN(w_2260, CH_2037) ? V.True : V.False));
}
inO_2264 = (ToNum(Call(cl_18, V.Undef, ((V)((((ToNum(w_2260) - F1_2033) + 0.05) / 0.06))), ((V)(0D)), ((V)(1D)))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (((ToNum(w_2260) - CH_2037) - 0.06) / 0.14)))), ((V)(0D)), ((V)(1D)))));
InvokeC(fdr_2063, "forEach", ref _mc2272[230], Fn((V _arrowThis2306, int _argc2299, V q_2305, V _a2302, V _a2303, V _a2304, V[] _rest2300) => {
MC[] _mc2310 = _mc;
IC[] _ic2309 = _ic;
double ta_2307 = 0;
double y_2308 = 0;
ta_2307 = (ToNum(w_2260) - ToNum(GetC(q_2305, "t0", ref _ic2309[545])));
if (((ta_2307 < 0D) || GtN(w_2260, (F1_2033 + 0.02)))) {
if (Truthy(GetC(q_2305, "on", ref _ic2309[546]))) {
SetC(q_2305, "on", ((V)(0D)), ref _ic2309[547]);
SetC(GetC(GetC(q_2305, "g", ref _ic2309[548]), "style", ref _ic2309[549]), "display", ((V)("none")), ref _ic2309[550]);
}
return default;
}
y_2308 = (((-20D) + (ToNum(GetC(q_2305, "v", ref _ic2309[551])) * ta_2307)) + ((700D * ta_2307) * ta_2307));
if (Gt(((V)(y_2308)), Add(H_756, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2305, "on", ref _ic2309[552])))) {
SetC(q_2305, "on", ((V)(1D)), ref _ic2309[553]);
SetC(GetC(GetC(q_2305, "g", ref _ic2309[554]), "style", ref _ic2309[555]), "display", ((V)("")), ref _ic2309[556]);
}
InvokeC(GetC(q_2305, "g", ref _ic2309[558]), "setAttribute", ref _mc2310[229], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2305, "x", ref _ic2309[557]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2308)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2307 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
if (((inO_2264 > 0D) || (cvIO_2071 > 0D))) {
cvIO_2071 = inO_2264;
InvokeC(caus_2056, "forEach", ref _mc2272[232], Fn((V _arrowThis2318, int _argc2311, V c_2317, V _a2314, V _a2315, V _a2316, V[] _rest2312) => {
MC[] _mc2320 = _mc;
IC[] _ic2319 = _ic;
OpSetC(c_2317, "x", 0, ((V)((ToNum(GetC(c_2317, "vx", ref _ic2319[559])) * ToNum(dt_2261)))), ref _ic2319[560]);
if (LtN(GetC(c_2317, "x", ref _ic2319[561]), (-120D))) {
OpSetC(c_2317, "x", 0, Add(W_755, ((V)(240D))), ref _ic2319[562]);
}
if (Gt(GetC(c_2317, "x", ref _ic2319[563]), Add(W_755, ((V)(120D))))) {
OpSetC(c_2317, "x", 1, Add(W_755, ((V)(240D))), ref _ic2319[564]);
}
Call(at_1988, V.Undef, GetC(c_2317, "e", ref _ic2319[565]), GetC(c_2317, "x", ref _ic2319[566]), Add(GetC(c_2317, "y", ref _ic2319[567]), ((V)((6D * FdLibm.Sin(((ToNum(w_2260) * 3D) + (ToNum(GetC(c_2317, "x", ref _ic2319[568])) * 0.01))))))), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(c_2317, "e", ref _ic2319[569]), "setAttribute", ref _mc2320[231], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.3 * inO_2264)))));
return default;
}, 1, "", true));
InvokeC(bubs_2057, "forEach", ref _mc2272[234], Fn((V _arrowThis2328, int _argc2321, V b_2327, V _a2324, V _a2325, V _a2326, V[] _rest2322) => {
MC[] _mc2330 = _mc;
IC[] _ic2329 = _ic;
OpSetC(b_2327, "y", 0, ((V)((ToNum(GetC(b_2327, "vy", ref _ic2329[570])) * ToNum(dt_2261)))), ref _ic2329[571]);
if (LtN(GetC(b_2327, "y", ref _ic2329[572]), (-20D))) {
OpSetC(b_2327, "y", 0, Add(H_756, ((V)(60D))), ref _ic2329[573]);
}
Call(at_1988, V.Undef, GetC(b_2327, "e", ref _ic2329[574]), Add(GetC(b_2327, "x", ref _ic2329[575]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2260) * 7D))), GetC(b_2327, "ph", ref _ic2329[576])))))))), GetC(b_2327, "y", ref _ic2329[577]), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(b_2327, "e", ref _ic2329[578]), "setAttribute", ref _mc2330[233], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(inO_2264))));
return default;
}, 1, "", true));
InvokeC(strk_2058, "forEach", ref _mc2272[236], Fn((V _arrowThis2338, int _argc2331, V s_2337, V _a2334, V _a2335, V _a2336, V[] _rest2332) => {
MC[] _mc2342 = _mc;
IC[] _ic2341 = _ic;
V fl_2339 = default;
V L_2340 = default;
fl_2339 = (LtN(w_2260, (F1_2033 + 0.08)) ? V.True : V.False);
L_2340 = (Truthy(fl_2339) ? ((V)((ToNum(GetC(s_2337, "l", ref _ic2341[579])) * 1.8))) : GetC(s_2337, "l", ref _ic2341[580]));
OpSetC(s_2337, "y", 0, ((V)(((Truthy(fl_2339) ? 1100D : (-90D)) * ToNum(dt_2261)))), ref _ic2341[581]);
if (LtN(GetC(s_2337, "y", ref _ic2341[582]), ((-ToNum(GetC(s_2337, "l", ref _ic2341[583]))) * 2D))) {
OpSetC(s_2337, "y", 0, Add(H_756, ((V)((ToNum(GetC(s_2337, "l", ref _ic2341[584])) * 4D)))), ref _ic2341[585]);
}
if (Gt(GetC(s_2337, "y", ref _ic2341[586]), Add(H_756, GetC(s_2337, "l", ref _ic2341[587])))) {
OpSetC(s_2337, "y", 1, Add(H_756, ((V)((ToNum(GetC(s_2337, "l", ref _ic2341[588])) * 4D)))), ref _ic2341[589]);
}
Call(at_1988, V.Undef, GetC(s_2337, "e", ref _ic2341[590]), GetC(s_2337, "x", ref _ic2341[591]), GetC(s_2337, "y", ref _ic2341[592]), ((V)(1D)), ((V)((ToNum(L_2340) / 100D))));
InvokeC(GetC(s_2337, "e", ref _ic2341[593]), "setAttribute", ref _mc2342[235], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.45 * inO_2264)))));
return default;
}, 1, "", true));
}
InvokeC(cspr_2064, "forEach", ref _mc2272[239], Fn((V _arrowThis2351, int _argc2343, V q_2349, V i_2350, V _a2347, V _a2348, V[] _rest2344) => {
MC[] _mc2356 = _mc;
IC[] _ic2353 = _ic;
double tl_2352 = 0;
tl_2352 = ((U0_2031 + 0.03) + ((0.2 * ToNum(i_2350)) / ToNum(GetLen(cspr_2064))));
if ((((!(Truthy(GetC(q_2349, "on", ref _ic2353[594]))) && LtN(w_2260, F0_2032)) && GtN(GetC(cvB_2072, "top", ref _ic2353[595]), (-10D))) && GeN(w_2260, tl_2352))) {
double x_2354 = 0;
x_2354 = (PX_1947 + ((((ToNum(Call(Rq_2007, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_2072, "bw", ref _ic2353[596]))) * 0.9));
Object_assign(q_2349, Lit(ref _sh[55], _ln[55], ((V)(1D)), w_2260, ((V)(x_2354)), ((V)((ToNum(GetC(cvB_2072, "top", ref _ic2353[597])) - 6D))), ((V)((((x_2354 - PX_1947) * 1.4) + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_2007, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2349, "on", ref _ic2353[598]), 1D)) {
double g_2355 = 0;
OpSetC(q_2349, "vy", 0, ((V)((900D * ToNum(dt_2261)))), ref _ic2353[599]);
OpSetC(q_2349, "x", 0, ((V)((ToNum(GetC(q_2349, "vx", ref _ic2353[600])) * ToNum(dt_2261)))), ref _ic2353[601]);
OpSetC(q_2349, "y", 0, ((V)((ToNum(GetC(q_2349, "vy", ref _ic2353[602])) * ToNum(dt_2261)))), ref _ic2353[603]);
g_2355 = (1D + ((ToNum(w_2260) - ToNum(GetC(q_2349, "t0", ref _ic2353[604]))) * 2D));
if ((((ToNum(w_2260) - ToNum(GetC(q_2349, "t0", ref _ic2353[605]))) > 0.7) || Gt(GetC(q_2349, "y", ref _ic2353[606]), Add(H_756, ((V)(30D)))))) {
SetC(q_2349, "on", ((V)(2D)), ref _ic2353[607]);
InvokeC(GetC(q_2349, "e", ref _ic2353[608]), "setAttribute", ref _mc2356[237], ((V)("opacity")), ((V)(0D)));
} else {
Call(at_1988, V.Undef, GetC(q_2349, "e", ref _ic2353[609]), GetC(q_2349, "x", ref _ic2353[610]), GetC(q_2349, "y", ref _ic2353[611]), ((V)(g_2355)), ((V)(g_2355)));
InvokeC(GetC(q_2349, "e", ref _ic2353[612]), "setAttribute", ref _mc2356[238], ((V)("opacity")), ((V)(1D)));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_2074 = FnTup((V _self2357, int _argc2358, V yT_2364, V yB_2365, V wb_2366, V wt_2367, V[] _rest2359) => {
MC[] _mc2389 = _mc;
V P_2370 = default;
V C_2371 = default;
double hg_2372 = 0;
V hw_2373 = default;
V mid_2374 = default;
V N_2375 = default;
JsStrBuf d_2376 = null;
JsStrBuf f_2377 = null;
V w_2368 = default;
V att_2369 = default;
if (_self2357.IsNullish) _self2357 = GlobalV;
w_2368 = (_argc2358 > 4 ? _rest2359[0] : V.Undef);
att_2369 = (_argc2358 > 5 ? _rest2359[1] : V.Undef);
P_2370 = Arr();
C_2371 = Arr();
hg_2372 = Max(1D, (ToNum(yB_2365) - ToNum(yT_2364)));
hw_2373 = Fn((V _arrowThis2385, int _argc2378, V s_2384, V _a2381, V _a2382, V _a2383, V[] _rest2379) => {
return Add(Add(wb_2366, ((V)(((ToNum(wt_2367) - ToNum(wb_2366)) * Pow(ToNum(s_2384), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2384) * 8D) + (ToNum(w_2368) * 13D)))))));
}, 1, "", true);
{
double i_2386 = 0;
i_2386 = 0D;
while (true) {
if (!((i_2386 <= 12D))) break;
double a_2388 = 0;
a_2388 = ((i_2386 / 12D) * System.Math.PI);
PushC(P_2370, ref _mc2389[240], Arr(((V)((PX_1947 + (FdLibm.Cos(a_2388) * ToNum(wb_2366))))), Add(yB_2365, ((V)((FdLibm.Sin(a_2388) * (Truthy(att_2369) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2386 * 1.7) + (ToNum(w_2368) * 6D)))))))))))));
i_2386++;
}
}
{
double i_2390 = 0;
i_2390 = 1D;
while (true) {
if (!((i_2390 <= 8D))) break;
PushC(P_2370, ref _mc2389[241], Arr(((V)((PX_1947 - ToNum(Call(hw_2373, V.Undef, ((V)((i_2390 / 8D)))))))), ((V)((ToNum(yB_2365) - ((hg_2372 * i_2390) / 8D))))));
i_2390++;
}
}
{
double i_2392 = 0;
i_2392 = 0D;
while (true) {
if (!((i_2392 <= 30D))) break;
double u_2394 = 0;
double lump_2395 = 0;
double pt_2396 = 0;
V p_2397 = default;
u_2394 = (i_2392 / 30D);
lump_2395 = System.Math.Abs(FdLibm.Sin((((u_2394 * System.Math.PI) * 4.5) + (ToNum(w_2368) * 2.2))));
pt_2396 = Pow((1D - lump_2395), 10D);
p_2397 = Arr(((V)((PX_1947 + ((((u_2394 * 2D) - 1D) * ToNum(Call(hw_2373, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2364) - (12D * FdLibm.Sin((u_2394 * System.Math.PI)))) - (20D * lump_2395)) - (26D * pt_2396)))));
PushC(P_2370, ref _mc2389[242], p_2397);
PushC(C_2371, ref _mc2389[243], p_2397);
i_2392++;
}
}
{
double i_2398 = 0;
i_2398 = 8D;
while (true) {
if (!((i_2398 >= 1D))) break;
PushC(P_2370, ref _mc2389[244], Arr(Add(((V)(PX_1947)), Call(hw_2373, V.Undef, ((V)((i_2398 / 8D))))), ((V)((ToNum(yB_2365) - ((hg_2372 * i_2398) / 8D))))));
i_2398--;
}
}
mid_2374 = Fn((V _arrowThis2408, int _argc2400, V p_2406, V q_2407, V _a2404, V _a2405, V[] _rest2401) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2406, 0), GetI(q_2407, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2406, 1), GetI(q_2407, 1))) / 2D))))).End()));
}, 2, "", true);
N_2375 = GetLen(P_2370);
d_2376 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2374, V.Undef, GetI(P_2370, 0), GetI(P_2370, 1))).End());
{
double i_2409 = 0;
i_2409 = 1D;
while (true) {
if (!(Le(((V)(i_2409)), N_2375))) break;
V p_2411 = default;
p_2411 = GetIdx(P_2370, (i_2409 % ToNum(N_2375)));
d_2376.S("Q").V(Call(r2_20, V.Undef, GetI(p_2411, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2411, 1))).S(" ").V(Call(mid_2374, V.Undef, p_2411, GetIdx(P_2370, ((i_2409 + 1D) % ToNum(N_2375)))));
i_2409++;
}
}
f_2377 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2371, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2371, 0), 1))).End());
{
double i_2412 = 0;
i_2412 = 1D;
while (true) {
if (!((i_2412 < (ToNum(GetLen(C_2371)) - 1D)))) break;
f_2377.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2371, i_2412), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2371, i_2412), 1))).S(" ").V(Call(mid_2374, V.Undef, GetIdx(C_2371, i_2412), GetIdx(C_2371, (i_2412 + 1D))));
i_2412++;
}
}
return new Tup(((V)(string.Concat(d_2376.Str, "Z"))), ((V)(f_2377.Str)));
return default;
}, 6, "plumeP", false);
preScene_2080 = Fn((V _self2414, int _argc2415, V LV_2421, V _a2418, V _a2419, V _a2420, V[] _rest2416) => {
MC[] _mc2442 = _mc;
IC[] _ic2441 = _ic;
V G_2422 = default;
V BG_2423 = default;
V shad_2424 = default;
V fl_2425 = default;
V fr2_2426 = default;
V pins_2427 = default;
V bEl_2428 = default;
V bR_2429 = default;
V hand_2430 = default;
V ball_2431 = default;
double tossN_2432 = 0;
double s1_2433 = 0;
V committed_2434 = default;
V mk_2435 = default;
V notes_2436 = default;
double noteN_2437 = 0;
double noteT_2438 = 0;
double splT_2439 = 0;
V eo_2440 = default;
if (_self2414.IsNullish) _self2414 = GlobalV;
G_2422 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
BG_2423 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_781, "insertBefore", ref _mc2442[245], BG_2423, GetC(scF_781, "firstChild", ref _ic2441[613]));
shad_2424 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[56], _ln[56], ((V)(49D)), ((V)(10D)), ((V)("#0b3a78")), ((V)(0D))), scB_773);
fl_2425 = InvokeC(friends_849, "find", ref _mc2442[246], Fn((V _arrowThis2450, int _argc2443, V f_2449, V _a2446, V _a2447, V _a2448, V[] _rest2444) => {
IC[] _ic2451 = _ic;
return ((!(Truthy(GetC(f_2449, "in", ref _ic2451[614]))) && LtN(GetC(f_2449, "side", ref _ic2451[615]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2426 = InvokeC(friends_849, "find", ref _mc2442[247], Fn((V _arrowThis2459, int _argc2452, V f_2458, V _a2455, V _a2456, V _a2457, V[] _rest2453) => {
IC[] _ic2460 = _ic;
return ((!(Truthy(GetC(f_2458, "in", ref _ic2460[616]))) && GtN(GetC(f_2458, "side", ref _ic2460[617]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2427 = InvokeC(friends_849, "filter", ref _mc2442[248], Fn((V _arrowThis2468, int _argc2461, V f_2467, V _a2464, V _a2465, V _a2466, V[] _rest2462) => {
IC[] _ic2469 = _ic;
return GetC(f_2467, "in", ref _ic2469[618]);
}, 1, "", true));
bEl_2428 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2423);
SetC(bEl_2428, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2441[619]);
bR_2429 = InvokeC(bEl_2428, "querySelector", ref _mc2442[249], ((V)(".ygsBr")));
hand_2430 = FnTup((V _arrowThis2477, int _argc2470, V f_2476, V _a2473, V _a2474, V _a2475, V[] _rest2471) => {
IC[] _ic2478 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2476, "x", ref _ic2478[620]), (GetC(f_2476, "rdx", ref _ic2478[621]) is var _t2479 && Truthy(_t2479) ? _t2479 : ((V)(0D))))) - (4D * ToNum(GetC(f_2476, "side", ref _ic2478[622])))))), ((V)((ToNum(GetC(f_2476, "y", ref _ic2478[623])) - 116D))));
}, 1, "", true);
ball_2431 = Lit(ref _sh[57], _ln[57], ((V)("held")), fl_2425, ((V)(0D)), fl_2425, fr2_2426, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2432 = 0D;
s1_2433 = 0D;
committed_2434 = (false ? V.True : V.False);
mk_2435 = Fn((V _arrowThis2488, int _argc2480, V txt_2486, V col_2487, V _a2484, V _a2485, V[] _rest2481) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2487).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2486).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_849, "forEach", ref _mc2442[250], Fn((V _arrowThis2496, int _argc2489, V fr_2495, V _a2492, V _a2493, V _a2494, V[] _rest2490) => {
IC[] _ic2497 = _ic;
SetC(fr_2495, "rdx", ((V)(0D)), ref _ic2497[624]);
SetC(fr_2495, "yw", ((V)((Truthy(GetC(fr_2495, "in", ref _ic2497[626])) ? 0D : (LtN(GetC(fr_2495, "side", ref _ic2497[625]), 0D) ? 22D : (-22D))))), ref _ic2497[627]);
SetC(fr_2495, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[58], _ln[58], ((V)(0D))), G_2422), ref _ic2497[628]);
SetC(GetC(fr_2495, "mk", ref _ic2497[629]), "innerHTML", (SEqN(LV_2421, 2D) ? Call(mk_2435, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2421, 1D) ? Call(mk_2435, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2497[630]);
SetC(fr_2495, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[59], _ln[59], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2422), ref _ic2497[631]);
return default;
}, 1, "", true));
notes_2436 = Arr();
{
double j_2498 = 0;
j_2498 = 0D;
while (true) {
if (!((j_2498 < 4D))) break;
V e_2500 = default;
e_2500 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[60], _ln[60], ((V)(0D))), G_2422);
SetC(e_2500, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2441[632]);
PushC(notes_2436, ref _mc2442[251], Lit(ref _sh[61], _ln[61], e_2500, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2498++;
}
}
noteN_2437 = 0D;
noteT_2438 = 0D;
splT_2439 = 0D;
eo_2440 = Fn((V _arrowThis2508, int _argc2501, V x_2507, V _a2504, V _a2505, V _a2506, V[] _rest2502) => {
return ((V)((1D - ((1D - ToNum(x_2507)) * (1D - ToNum(x_2507))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2509, int _argc2510, V t_2516, V dt_2517, V hit_2518, V _a2515, V[] _rest2511) => {
MC[] _mc2524 = _mc;
IC[] _ic2522 = _ic;
double ts_2519 = 0;
double tn_2520 = 0;
double fs_2521 = 0;
if (_self2509.IsNullish) _self2509 = GlobalV;
ts_2519 = ((ToNum(t_2516) - ToNum(T0p_1979)) / 1000D);
tn_2520 = ((ToNum(t_2516) - ToNum(noticeAt_1980)) / 1000D);
if (SEqS(GetC(ball_2431, "st", ref _ic2522[633]), "held")) {
Tup h_2523 = default;
h_2523 = CallT(hand_2430, V.Undef, GetC(ball_2431, "by", ref _ic2522[634]));
SetC(ball_2431, "x", h_2523.Get(0), ref _ic2522[635]);
SetC(ball_2431, "y", Add(h_2523.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2519 * 8D)))))), ref _ic2522[636]);
if ((((ts_2519 >= (0.2 + (tossN_2432 * 0.95))) && Lt(t_2516, noticeAt_1980)) && !(Truthy(hit_2518)))) {
SetC(ball_2431, "st", ((V)("fly")), ref _ic2522[637]);
SetC(ball_2431, "t0", t_2516, ref _ic2522[638]);
SetC(ball_2431, "from", GetC(ball_2431, "by", ref _ic2522[639]), ref _ic2522[640]);
SetC(ball_2431, "to", (SEq(GetC(ball_2431, "by", ref _ic2522[641]), fl_2425) ? fr2_2426 : fl_2425), ref _ic2522[642]);
tossN_2432++;
InvokeC(SFX_21, "tap", ref _mc2524[252]);
}
if (Truthy((hit_2518 is var _t2525 && Truthy(_t2525) ? _t2525 : ((GtN(LV_2421, 0D) && (tn_2520 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2431, "st", ((V)("fall")), ref _ic2522[643]);
SetC(ball_2431, "vx", ((V)(((-ToNum(GetC(GetC(ball_2431, "by", ref _ic2522[644]), "side", ref _ic2522[645]))) * 70D))), ref _ic2522[646]);
SetC(ball_2431, "vy", ((V)((-120D))), ref _ic2522[647]);
SetC(ball_2431, "gy", Add(GetC(GetC(ball_2431, "by", ref _ic2522[648]), "y", ref _ic2522[649]), ((V)(6D))), ref _ic2522[650]);
}
} else {
if (SEqS(GetC(ball_2431, "st", ref _ic2522[651]), "fly")) {
double a_2526 = 0;
Tup A_2527 = default;
Tup B_2528 = default;
a_2526 = ((ToNum(t_2516) - ToNum(GetC(ball_2431, "t0", ref _ic2522[652]))) / 800D);
A_2527 = CallT(hand_2430, V.Undef, GetC(ball_2431, "from", ref _ic2522[653]));
B_2528 = CallT(hand_2430, V.Undef, GetC(ball_2431, "to", ref _ic2522[654]));
if ((a_2526 < 1D)) {
SetC(ball_2431, "x", Call(lerp_19, V.Undef, A_2527.Get(0), B_2528.Get(0), ((V)(a_2526))), ref _ic2522[655]);
SetC(ball_2431, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2527.Get(1), B_2528.Get(1), ((V)(a_2526)))) - ((500D * a_2526) * (1D - a_2526))))), ref _ic2522[656]);
} else {
if ((Lt(t_2516, Add(noticeAt_1980, ((V)(150D)))) || SEqN(LV_2421, 0D))) {
SetC(ball_2431, "st", ((V)("held")), ref _ic2522[657]);
SetC(ball_2431, "by", GetC(ball_2431, "to", ref _ic2522[658]), ref _ic2522[659]);
InvokeC(SFX_21, "tap", ref _mc2524[253]);
} else {
SetC(ball_2431, "st", ((V)("fall")), ref _ic2522[660]);
SetC(ball_2431, "x", B_2528.Get(0), ref _ic2522[661]);
SetC(ball_2431, "y", B_2528.Get(1), ref _ic2522[662]);
SetC(ball_2431, "vx", ((V)((((ToNum(B_2528.Get(0)) - ToNum(A_2527.Get(0))) / 0.8) * 0.45))), ref _ic2522[663]);
SetC(ball_2431, "vy", ((V)(620D)), ref _ic2522[664]);
SetC(ball_2431, "gy", Add(GetC(GetC(ball_2431, "to", ref _ic2522[665]), "y", ref _ic2522[666]), ((V)(6D))), ref _ic2522[667]);
}
}
} else {
if (SEqS(GetC(ball_2431, "st", ref _ic2522[668]), "fall")) {
OpSetC(ball_2431, "vy", 0, ((V)((900D * ToNum(dt_2517)))), ref _ic2522[669]);
OpSetC(ball_2431, "x", 0, ((V)((ToNum(GetC(ball_2431, "vx", ref _ic2522[670])) * ToNum(dt_2517)))), ref _ic2522[671]);
OpSetC(ball_2431, "y", 0, ((V)((ToNum(GetC(ball_2431, "vy", ref _ic2522[672])) * ToNum(dt_2517)))), ref _ic2522[673]);
if (Gt(GetC(ball_2431, "y", ref _ic2522[674]), GetC(ball_2431, "gy", ref _ic2522[675]))) {
SetC(ball_2431, "y", GetC(ball_2431, "gy", ref _ic2522[676]), ref _ic2522[677]);
if (GtN(GetC(ball_2431, "vy", ref _ic2522[678]), 140D)) {
OpSetC(ball_2431, "vy", 2, ((V)((-0.42))), ref _ic2522[679]);
OpSetC(ball_2431, "vx", 2, ((V)(0.7)), ref _ic2522[680]);
InvokeC(SFX_21, "tap", ref _mc2524[254]);
} else {
SetC(ball_2431, "vy", ((V)(0D)), ref _ic2522[681]);
OpSetC(ball_2431, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2517)) * 3D)))), ref _ic2522[682]);
}
}
}
}
}
InvokeC(bEl_2428, "setAttribute", ref _mc2524[255], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2431, "x", ref _ic2522[683]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2431, "y", ref _ic2522[684]))).S(")").End())));
InvokeC(bR_2429, "setAttribute", ref _mc2524[256], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2431, "st", ref _ic2522[686]), "held") ? 0D : ((ts_2519 * 400D) + (ToNum(GetC(ball_2431, "x", ref _ic2522[685])) * 0.8))))))).S(")").End())));
noteT_2438 = (noteT_2438 - ToNum(dt_2517));
if (((!(Truthy(hit_2518)) && ((tn_2520 < 0D) || SEqN(LV_2421, 0D))) && (noteT_2438 <= 0D))) {
V f_2529 = default;
V n_2530 = default;
noteT_2438 = 0.42;
f_2529 = GetIdx(friends_849, (noteN_2437 % ToNum(GetLen(friends_849))));
n_2530 = GetIdx(notes_2436, (noteN_2437 % 4D));
noteN_2437++;
Object_assign(n_2530, Lit(ref _sh[62], _ln[62], ((V)(ts_2519)), Add(Add(GetC(f_2529, "x", ref _ic2522[687]), (GetC(f_2529, "rdx", ref _ic2522[688]) is var _t2531 && Truthy(_t2531) ? _t2531 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2522[689]), "random", ref _mc2524[257])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2529, "y", ref _ic2522[690])) - (Truthy(GetC(f_2529, "in", ref _ic2522[691])) ? 100D : 140D))))));
}
InvokeC(notes_2436, "forEach", ref _mc2524[261], Fn((V _arrowThis2539, int _argc2532, V n_2538, V _a2535, V _a2536, V _a2537, V[] _rest2533) => {
MC[] _mc2543 = _mc;
IC[] _ic2541 = _ic;
double a_2540 = 0;
a_2540 = ((ts_2519 - ToNum(GetC(n_2538, "t0", ref _ic2541[692]))) / 1D);
if (Truthy(((((a_2540 < 0D) || (a_2540 > 1D)) ? V.True : V.False) is var _t2542 && Truthy(_t2542) ? _t2542 : hit_2518))) {
InvokeC(GetC(n_2538, "e", ref _ic2541[693]), "setAttribute", ref _mc2543[258], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2538, "e", ref _ic2541[694]), "setAttribute", ref _mc2543[259], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2540 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2538, "e", ref _ic2541[697]), "setAttribute", ref _mc2543[260], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2538, "x", ref _ic2541[695]), ((V)((8D * FdLibm.Sin((a_2540 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2538, "y", ref _ic2541[696])) - (40D * a_2540)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2439 = (splT_2439 - ToNum(dt_2517));
if ((!(Truthy(hit_2518)) && (splT_2439 <= 0D))) {
splT_2439 = (((tn_2520 > 0D) && SEqN(LV_2421, 2D)) ? 0.12 : 0.28);
Invoke(ctx_752, "burst", Add(GetC(GetIdx(pins_2427, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2522[698]), "random", ref _mc2524[262])) * ToNum(GetLen(pins_2427))))), "x", ref _ic2522[699]), ((V)((LtN(InvokeC(GV("Math", ref _ic2522[700]), "random", ref _mc2524[263]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1953 - 2D))), ((V)("drop")), ((V)((((tn_2520 > 0D) && SEqN(LV_2421, 2D)) ? 3D : 2D))), Lit(ref _sh[63], _ln[63], ((V)((((tn_2520 > 0D) && SEqN(LV_2421, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2433)) && Ge(t_2516, noticeAt_1980))) {
double d_2544 = 0;
s1_2433 = 1D;
d_2544 = ((ToNum(hitAt_1982) - ToNum(noticeAt_1980)) / 1000D);
if (SEqN(LV_2421, 0D)) {
Call(beep_872, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2544)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_872, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2421, 1D)) {
Call(beep_872, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2544)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_872, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_872, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_872, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2544)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2524[264], Fn((V _arrowThis2552, int _argc2545, V j_2551, V _a2548, V _a2549, V _a2550, V[] _rest2546) => {
Call(beep_872, V.Undef, ((V)((520D + (ToNum(j_2551) * 60D)))), ((V)((1150D + (ToNum(j_2551) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2551) * 0.11)))));
Call(beep_872, V.Undef, ((V)((560D + (ToNum(j_2551) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2551) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2521 = (Truthy(hit_2518) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2516) - ToNum(noticeAt_1980)) / (ToNum(hitAt_1982) - ToNum(noticeAt_1980))))), ((V)(0D)), ((V)(1D)))), 1.6));
Call(at_1988, V.Undef, shad_2424, ((V)(LX_1954)), ((V)((WY_1953 - 7D))), ((V)(((3D + (46D * fs_2521)) / 49D))), ((V)(((1D + (9D * fs_2521)) / 10D))));
InvokeC(shad_2424, "setAttribute", ref _mc2524[265], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2521)))));
InvokeC(friends_849, "forEach", ref _mc2524[272], Fn((V _arrowThis2561, int _argc2553, V fr_2559, V i_2560, V _a2557, V _a2558, V[] _rest2554) => {
MC[] _mc2576 = _mc;
IC[] _ic2565 = _ic;
V show_2562 = default;
V x_2563 = default;
double top_2564 = 0;
show_2562 = (((!(Truthy(hit_2518)) && (tn_2520 > 0.08)) && GtN(LV_2421, 0D)) ? V.True : V.False);
x_2563 = Add(Add(GetC(fr_2559, "x", ref _ic2565[701]), (GetC(fr_2559, "rdx", ref _ic2565[702]) is var _t2566 && Truthy(_t2566) ? _t2566 : ((V)(0D)))), (GetC(fr_2559, "rx", ref _ic2565[703]) is var _t2567 && Truthy(_t2567) ? _t2567 : ((V)(0D))));
top_2564 = (ToNum(GetC(fr_2559, "y", ref _ic2565[704])) - (Truthy(GetC(fr_2559, "in", ref _ic2565[705])) ? 112D : 150D));
if (Truthy(show_2562)) {
V a_2568 = default;
double sc_2569 = 0;
double jx_2570 = 0;
double P_2571 = 0;
double ph_2572 = 0;
double sx_2573 = 0;
double @out_2574 = 0;
a_2568 = Call(cl_18, V.Undef, ((V)(((tn_2520 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2569 = ((LtN(a_2568, 1D) ? (0.4 + (0.9 * H2575(ToNum(a_2568)))) : 1D) * (SEqN(LV_2421, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2519 * 30D))), i_2560))))) : 1D));
jx_2570 = (SEqN(LV_2421, 2D) ? (3D * FdLibm.Sin(((ts_2519 * 41D) + (ToNum(i_2560) * 2D)))) : 0D);
InvokeC(GetC(fr_2559, "mk", ref _ic2565[706]), "setAttribute", ref _mc2576[266], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2559, "mk", ref _ic2565[707]), "setAttribute", ref _mc2576[267], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2563, ((V)(jx_2570))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2564 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2519 * 6D))), i_2560)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2569)))).S(")").End())));
P_2571 = (SEqN(LV_2421, 2D) ? 0.42 : 0.9);
ph_2572 = (((ts_2519 + (ToNum(i_2560) * 0.31)) % P_2571) / P_2571);
sx_2573 = ((Truthy(GetC(fr_2559, "in", ref _ic2565[708])) ? 26D : 34D) * (NumTruthy((ToNum(i_2560) % 2D)) ? 1D : (-1D)));
@out_2574 = (SEqN(LV_2421, 2D) ? (26D * ph_2572) : (4D * ph_2572));
InvokeC(GetC(fr_2559, "sw", ref _ic2565[709]), "setAttribute", ref _mc2576[268], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2572 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2559, "sw", ref _ic2565[710]), "setAttribute", ref _mc2576[269], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2563, ((V)(sx_2573))), ((V)((Sign(sx_2573) * @out_2574)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2564 + 48D) + (SEqN(LV_2421, 2D) ? (((-10D) * FdLibm.Sin((ph_2572 * System.Math.PI))) + (18D * ph_2572)) : (16D * ph_2572))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2421, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2559, "mk", ref _ic2565[711]), "setAttribute", ref _mc2576[270], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2559, "sw", ref _ic2565[712]), "setAttribute", ref _mc2576[271], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2577, int _argc2578, V _a2580, V _a2581, V _a2582, V _a2583, V[] _rest2579) => {
MC[] _mc2595 = _mc;
if (_self2577.IsNullish) _self2577 = GlobalV;
committed_2434 = (true ? V.True : V.False);
InvokeC(friends_849, "forEach", ref _mc2595[274], Fn((V _arrowThis2591, int _argc2584, V fr_2590, V _a2587, V _a2588, V _a2589, V[] _rest2585) => {
MC[] _mc2594 = _mc;
IC[] _ic2592 = _ic;
if (!(Truthy(GetC(fr_2590, "in", ref _ic2592[713])))) {
OpSetC(fr_2590, "x", 0, (GetC(fr_2590, "rdx", ref _ic2592[714]) is var _t2593 && Truthy(_t2593) ? _t2593 : ((V)(0D))), ref _ic2592[715]);
}
SetC(fr_2590, "rdx", ((V)(0D)), ref _ic2592[716]);
InvokeC(GetC(fr_2590, "c", ref _ic2592[719]), "yaw", ref _mc2594[273], ((V)((Truthy(GetC(fr_2590, "in", ref _ic2592[718])) ? 0D : (LtN(GetC(fr_2590, "side", ref _ic2592[717]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2596, int _argc2597, V fr_2603, V i_2604, V t_2605, V dt_2606, V[] _rest2598) => {
MC[] _mc2637 = _mc;
IC[] _ic2627 = _ic;
V w_2607 = default;
double ts_2608 = 0;
double ph_2609 = 0;
V sd_2610 = default;
double tn_2611 = 0;
V nw_2612 = default;
V falling_2613 = default;
V meYn_2614 = default;
V lookX_2615 = default;
V lookY_2616 = default;
V up_2617 = default;
Tup bl_2618 = default;
V holds_2619 = default;
V catching_2620 = default;
V Ep_2621 = default;
V Er_2622 = default;
double dx_2623 = 0;
double dy_2624 = 0;
double rot_2625 = 0;
V E_2626 = default;
if (_self2596.IsNullish) _self2596 = GlobalV;
w_2607 = (LtN(k_1943, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2605) - (ToNum(hitAt_1982) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2605) - ToNum(hitAt_1982)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2607, 1D)) {
return V.Null;
}
ts_2608 = ((ToNum(t_2605) - ToNum(T0p_1979)) / 1000D);
ph_2609 = (ToNum(i_2604) * 1.7);
sd_2610 = GetC(fr_2603, "side", ref _ic2627[720]);
tn_2611 = ((ToNum(t_2605) - ToNum(noticeAt_1980)) / 1000D);
nw_2612 = Call(cl_18, V.Undef, ((V)((tn_2611 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2613 = (Ge(t_2605, fallAt_1981) ? V.True : V.False);
meYn_2614 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1953 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2605) - ToNum(fallAt_1981)) / (ToNum(hitAt_1982) - ToNum(fallAt_1981))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2615 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1984, V.Undef, t_2605)) - ToNum(GetC(fr_2603, "x", ref _ic2627[721]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1977 is var _t2628 && !Truthy(_t2628) ? _t2628 : (!(Truthy(falling_2613)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2616 = (Truthy(falling_2613) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2614) - (ToNum(GetC(fr_2603, "y", ref _ic2627[722])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2617 = (Truthy(BIG_1977) ? Call(UPL_1985, V.Undef, lookX_2615, lookY_2616) : V.Null);
bl_2618 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2431, "x", ref _ic2627[723])) - ToNum(GetC(fr_2603, "x", ref _ic2627[724]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2431, "y", ref _ic2627[725])) - (ToNum(GetC(fr_2603, "y", ref _ic2627[726])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2619 = ((SEqS(GetC(ball_2431, "st", ref _ic2627[727]), "held") && SEq(GetC(ball_2431, "by", ref _ic2627[728]), fr_2603)) ? V.True : V.False);
catching_2620 = (((SEqS(GetC(ball_2431, "st", ref _ic2627[729]), "fly") && SEq(GetC(ball_2431, "to", ref _ic2627[730]), fr_2603)) && ((ToNum(t_2605) - ToNum(GetC(ball_2431, "t0", ref _ic2627[731]))) > 480D)) ? V.True : V.False);
Ep_2621 = V.Undef;
Er_2622 = V.Undef;
dx_2623 = 0D;
dy_2624 = 0D;
rot_2625 = 0D;
if (Truthy(GetC(fr_2603, "in", ref _ic2627[732]))) {
Ep_2621 = Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2608 * 9D) + ph_2609)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2608 * 9D) + ph_2609)))))), ((V)((5D * FdLibm.Sin(((ts_2608 * 5D) + ph_2609))))), ((V)((0.05 * FdLibm.Sin((ts_2608 * 9D))))), bl_2618.Get(0), bl_2618.Get(1));
} else {
V up_2629 = default;
double hp_2630 = 0;
up_2629 = (holds_2619 is var _t2631 && Truthy(_t2631) ? _t2631 : catching_2620);
hp_2630 = System.Math.Abs(FdLibm.Sin(((ts_2608 * 6D) + ph_2609)));
Ep_2621 = Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2630))), ((V)(((-0.04) * hp_2630))), ((V)((Truthy(up_2629) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2608 * 5D) + ph_2609))))))), ((V)((Truthy(up_2629) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2608 * 5D) + ph_2609))))))), bl_2618.Get(0), bl_2618.Get(1));
}
if (SEqN(LV_2421, 0D)) {
Er_2622 = Lit(ref _sh[66], _ln[66], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2615, lookY_2616, ((V)((Truthy(GetC(fr_2603, "in", ref _ic2627[733])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2603, "in", ref _ic2627[734])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2608 * 7D) + ph_2609))))))), ((V)((Truthy(holds_2619) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2608 * 13D) + ph_2609))))))), ((V)((Truthy(holds_2619) ? 172D : (Truthy(GetC(fr_2603, "in", ref _ic2627[735])) ? (165D - (22D * FdLibm.Sin(((ts_2608 * 13D) + ph_2609)))) : 118D)))));
} else {
if (SEqN(LV_2421, 1D)) {
double tr_2632 = 0;
tr_2632 = FdLibm.Sin(((ts_2608 * 46D) + ph_2609));
Er_2622 = Lit(ref _sh[67], _ln[67], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2615, lookY_2616, ((V)((Truthy(GetC(fr_2603, "in", ref _ic2627[736])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2632))), ((V)(((Truthy(GetC(fr_2603, "in", ref _ic2627[737])) ? 0D : (7D * ToNum(sd_2610))) + (1.5 * tr_2632)))));
if (Truthy(up_2617)) {
Object_assign(Er_2622, up_2617);
OpSetC(Er_2622, "htilt", 0, ((V)((3.5 * tr_2632))), ref _ic2627[738]);
}
if (!(Truthy(GetC(fr_2603, "in", ref _ic2627[739])))) {
dx_2623 = ((ToNum(sd_2610) * 20D) * H2575(ToNum(Call(cl_18, V.Undef, ((V)((tn_2611 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2624 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2611 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2633 = 0;
double jp_2634 = 0;
V go_2635 = default;
fa_2633 = FdLibm.Sin(((ts_2608 * 24D) + ph_2609));
jp_2634 = System.Math.Abs(FdLibm.Sin(((ts_2608 * 10.5) + ph_2609)));
go_2635 = Call(cl_18, V.Undef, ((V)((tn_2611 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2622 = Lit(ref _sh[68], _ln[68], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2615, ((V)((0.3 * FdLibm.Sin(((ts_2608 * 7D) + ph_2609)))))), lookY_2616, ((V)((Truthy(GetC(fr_2603, "in", ref _ic2627[740])) ? 1D : 0D))), ((V)((165D + (50D * fa_2633)))), ((V)((165D - (50D * fa_2633)))), ((V)(((Truthy(GetC(fr_2603, "in", ref _ic2627[741])) ? 14D : 24D) * jp_2634))), ((V)(((jp_2634 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2634))))), ((V)((9D * FdLibm.Sin(((ts_2608 * 17D) + ph_2609))))), ((V)((16D * fa_2633))), ((V)(((-16D) * fa_2633))));
if (Truthy(up_2617)) {
Object_assign(Er_2622, up_2617, Lit(ref _sh[69], _ln[69], Add(lookX_2615, ((V)((0.12 * FdLibm.Sin(((ts_2608 * 7D) + ph_2609)))))), Add(GetC(up_2617, "htilt", ref _ic2627[742]), ((V)((4D * FdLibm.Sin(((ts_2608 * 17D) + ph_2609))))))));
}
rot_2625 = ((6D * FdLibm.Sin(((ts_2608 * 12D) + ph_2609))) * ToNum(go_2635));
if (!(Truthy(GetC(fr_2603, "in", ref _ic2627[743])))) {
double yt_2636 = 0;
dx_2623 = (ToNum(sd_2610) * ((26D * H2575(ToNum(go_2635))) + ((22D * FdLibm.Sin(((ts_2608 * 6.5) + ph_2609))) * ToNum(go_2635))));
yt_2636 = (((tn_2611 > 0.1) && !(Truthy(committed_2434))) ? (((FdLibm.Cos(((ts_2608 * 6.5) + ph_2609)) * ToNum(sd_2610)) > 0D) ? 55D : (-55D)) : (LtN(sd_2610, 0D) ? 22D : (-22D)));
OpSetC(fr_2603, "yw", 0, ((V)(((yt_2636 - ToNum(GetC(fr_2603, "yw", ref _ic2627[744]))) * (1D - FdLibm.Exp(((-ToNum(dt_2606)) * 10D)))))), ref _ic2627[745]);
InvokeC(GetC(fr_2603, "c", ref _ic2627[747]), "yaw", ref _mc2637[275], GetC(fr_2603, "yw", ref _ic2627[746]));
}
}
}
E_2626 = ((tn_2611 < 0D) ? Ep_2621 : Call(Fn((V _arrowThis2644, int _argc2638, V _a2640, V _a2641, V _a2642, V _a2643, V[] _rest2639) => {
V M_2645 = default;
M_2645 = NewObj(0).V;
{
foreach (V _k2646 in ForInKeys(Ep_2621)) {
V kk_2647 = default;
kk_2647 = _k2646;
SetK(M_2645, kk_2647, ((V)((ToNum(GetK(Ep_2621, kk_2647)) * (1D - ToNum(nw_2612))))));
}
}
{
foreach (V _k2648 in ForInKeys(Er_2622)) {
V kk_2649 = default;
kk_2649 = _k2648;
SetK(M_2645, kk_2649, Add((GetK(M_2645, kk_2649) is var _t2650 && Truthy(_t2650) ? _t2650 : ((V)(0D))), ((V)((ToNum(GetK(Er_2622, kk_2649)) * ToNum(nw_2612))))));
}
}
return M_2645;
return default;
}, 0, "", true), V.Undef));
dx_2623 = (dx_2623 * ToNum(nw_2612));
dy_2624 = (dy_2624 * ToNum(nw_2612));
rot_2625 = (rot_2625 * ToNum(nw_2612));
if (!(Truthy(committed_2434))) {
SetC(fr_2603, "rdx", ((V)(dx_2623)), ref _ic2627[748]);
} else {
dx_2623 = 0D;
}
return Lit(ref _sh[70], _ln[70], E_2626, ((V)(dx_2623)), ((V)(dy_2624)), ((V)(rot_2625)), w_2607);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_2081 = Fn((V _self2651, int _argc2652, V _a2654, V _a2655, V _a2656, V _a2657, V[] _rest2653) => {
MC[] _mc2766 = _mc;
IC[] _ic2765 = _ic;
V stg_2658 = default;
V hudEl_2659 = default;
V LS_2660 = default;
V FL_2661 = default;
V FS_2662 = default;
V LAUNCH_2663 = default;
V pinL_2664 = default;
V pinR_2665 = default;
Tup A_2666 = default;
V bubbles_2667 = default;
V bubble_2668 = default;
V fly_2669 = default;
V run_2670 = default;
if (_self2651.IsNullish) _self2651 = GlobalV;
bubble_2668 = Fn((V _self2671, int _argc2672, V x_2678, V y_2679, V txt_2680, V _a2677, V[] _rest2673) => {
MC[] _mc2685 = _mc;
IC[] _ic2684 = _ic;
V g_2681 = default;
double w_2682 = 0;
V b_2683 = default;
if (_self2671.IsNullish) _self2671 = GlobalV;
g_2681 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[71], _ln[71], ((V)(0D))), FS_2662);
w_2682 = (26D + (14D * ToNum(GetLen(txt_2680))));
SetC(g_2681, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2682) / 2D)).S("\" y=\"-46\" width=\"").N(w_2682).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2680).S("</text>").End())), ref _ic2684[749]);
b_2683 = Lit(ref _sh[72], _ln[72], g_2681, x_2678, y_2679, tNow_848);
PushC(bubbles_2667, ref _mc2685[276], b_2683);
Call(beep_872, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2667)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2667)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2683;
return default;
}, 3, "bubble", false);
fly_2669 = Fn((V _self2686, int _argc2687, V a_2693, V t_2694, V _a2691, V _a2692, V[] _rest2688) => {
MC[] _mc2705 = _mc;
IC[] _ic2704 = _ic;
double w_2695 = 0;
V c_2696 = default;
double EN_2697 = 0;
V kick_2698 = default;
V x_2699 = default;
V y_2700 = default;
V s_2701 = default;
double r_2702 = 0;
V E_2703 = default;
if (_self2686.IsNullish) _self2686 = GlobalV;
w_2695 = (((ToNum(t_2694) - ToNum(hitAt_1982)) / 1000D) - HSTOP_1996);
c_2696 = GetC(a_2693, "c", ref _ic2704[750]);
if ((w_2695 < U0_2031)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2693, "on", ref _ic2704[751])))) {
SetC(a_2693, "on", ((V)(1D)), ref _ic2704[752]);
InvokeC(FL_2661, "appendChild", ref _mc2705[277], GetC(c_2696, "host", ref _ic2704[753]));
InvokeC(c_2696, "hide", ref _mc2705[278], (false ? V.True : V.False));
InvokeC(c_2696, "yaw", ref _mc2705[279], ((V)(0D)));
InvokeC(c_2696, "depth", ref _mc2705[280], ((V)((LtN(GetC(a_2693, "sd", ref _ic2704[754]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1970, GetC(GetC(a_2693, "fr", ref _ic2704[755]), "ri", ref _ic2704[756])), "setAttribute", ref _mc2705[281], ((V)("opacity")), ((V)(0D)));
}
EN_2697 = (CD_2038 + 0.3);
kick_2698 = Lit(ref _sh[73], _ln[73], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2695 * 19D))), GetC(a_2693, "sd", ref _ic2704[757])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2695 * 19D))), GetC(a_2693, "sd", ref _ic2704[758])))))))));
x_2699 = V.Undef;
y_2700 = V.Undef;
s_2701 = V.Undef;
r_2702 = 0D;
E_2703 = V.Undef;
if ((w_2695 < F0_2032)) {
double p_2706 = 0;
double e_2707 = 0;
p_2706 = ((w_2695 - U0_2031) / (F0_2032 - U0_2031));
e_2707 = (1D - Pow((1D - p_2706), 1.6));
x_2699 = Add(GetC(a_2693, "x0", ref _ic2704[759]), ((V)(((ToNum(GetC(a_2693, "sd", ref _ic2704[760])) * 50D) * p_2706))));
y_2700 = Call(lerp_19, V.Undef, GetC(a_2693, "y0", ref _ic2704[761]), ((V)((-300D))), ((V)(e_2707)));
s_2701 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2706)));
r_2702 = ((ToNum(GetC(a_2693, "sd", ref _ic2704[762])) * 10D) * FdLibm.Sin((p_2706 * System.Math.PI)));
E_2703 = Object_assign(Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2695 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2695 * 16D))))))), kick_2698);
} else {
if ((w_2695 < F1_2033)) {
double p_2708 = 0;
p_2708 = ((w_2695 - F0_2032) / (F1_2033 - F0_2032));
x_2699 = Call(lerp_19, V.Undef, Add(GetC(a_2693, "x0", ref _ic2704[763]), ((V)((ToNum(GetC(a_2693, "sd", ref _ic2704[764])) * 50D)))), Add(GetC(a_2693, "xE", ref _ic2704[765]), ((V)((ToNum(GetC(a_2693, "sd", ref _ic2704[766])) * 10D)))), ((V)(p_2708)));
y_2700 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_756, ((V)(20D))), ((V)(Pow(p_2708, 1.25))));
s_2701 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2708, 1.4))));
r_2702 = (((-ToNum(GetC(a_2693, "sd", ref _ic2704[767]))) * 6D) * p_2708);
E_2703 = Object_assign(Lit(ref _sh[75], _ln[75], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2698);
} else {
if ((w_2695 < CH_2037)) {
double d_2709 = 0;
double im_2710 = 0;
d_2709 = (w_2695 - F1_2033);
im_2710 = (FdLibm.Exp(((-d_2709) * 12D)) * FdLibm.Cos((d_2709 * 38D)));
x_2699 = Add(GetC(a_2693, "xE", ref _ic2704[768]), ((V)((ToNum(GetC(a_2693, "sd", ref _ic2704[769])) * 10D))));
y_2700 = Add(Add(H_756, ((V)(20D))), ((V)((10D * d_2709))));
s_2701 = ((V)((430D + (14D * im_2710))));
r_2702 = ((-ToNum(GetC(a_2693, "sd", ref _ic2704[770]))) * 6D);
E_2703 = Lit(ref _sh[76], _ln[76], ((V)(1D)), ((V)((0.26 + (0.12 * im_2710)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2695 < (CD_2038 + 0.1))) {
double p_2711 = 0;
p_2711 = ((w_2695 - CH_2037) / (CD_2038 - CH_2037));
x_2699 = Add(GetC(a_2693, "xE", ref _ic2704[771]), ((V)((ToNum(GetC(a_2693, "sd", ref _ic2704[772])) * 10D))));
y_2700 = Add(Add(H_756, ((V)(24D))), ((V)((ToNum(Add(H_756, ((V)(480D)))) * Pow(p_2711, 1.8)))));
s_2701 = ((V)(430D));
r_2702 = (ToNum(GetC(a_2693, "sd", ref _ic2704[773])) * ((-6D) + (14D * p_2711)));
E_2703 = Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)((0.24 - (0.1 * p_2711)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2711)))), ((V)((100D + (40D * p_2711)))));
} else {
if ((w_2695 < EN_2697)) {
InvokeC(c_2696, "hide", ref _mc2705[282], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2712 = 0;
V b_2713 = default;
V yE_2714 = default;
e_2712 = (w_2695 - EN_2697);
b_2713 = Call(cl_18, V.Undef, ((V)((e_2712 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2714 = Add(H_756, ((V)(46D)));
InvokeC(c_2696, "hide", ref _mc2705[283], (false ? V.True : V.False));
x_2699 = GetC(a_2693, "xE", ref _ic2704[774]);
s_2701 = ((V)(236D));
if (LtN(b_2713, 1D)) {
y_2700 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_756, ((V)(300D))), yE_2714, ((V)((1D - Pow((1D - ToNum(b_2713)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2713) * System.Math.PI))))));
E_2703 = Lit(ref _sh[78], _ln[78], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2713))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2715 = 0;
double hp_2716 = 0;
h_2715 = (e_2712 - 0.42);
hp_2716 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2715 * 7D))), GetC(a_2693, "sd", ref _ic2704[775])))));
y_2700 = ((V)((ToNum(yE_2714) - (16D * hp_2716))));
E_2703 = Lit(ref _sh[79], _ln[79], ((V)(Max(0D, (1D - (h_2715 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2716 < 0.2) ? 0.1 : ((-0.06) * hp_2716)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2715 * 12D))), GetC(a_2693, "sd", ref _ic2704[776])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2715 * 12D))), GetC(a_2693, "sd", ref _ic2704[777])))))))));
}
if ((!(Truthy(GetC(a_2693, "b", ref _ic2704[778]))) && Ge(((V)(e_2712)), GetC(a_2693, "sayAt", ref _ic2704[779])))) {
SetC(a_2693, "b", Call(bubble_2668, V.Undef, x_2699, ((V)(((ToNum(yE_2714) - (236D * 0.93)) - 8D))), GetC(a_2693, "say", ref _ic2704[780])), ref _ic2704[781]);
}
}
}
}
}
}
InvokeC(c_2696, "pose", ref _mc2705[284], E_2703);
InvokeC(c_2696, "rot", ref _mc2705[285], ((V)(r_2702)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2696, "set", ref _mc2705[286], x_2699, y_2700, s_2701);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2670 = Fn((V _self2717, int _argc2718, V fr_2724, V t_2725, V _a2722, V _a2723, V[] _rest2719) => {
MC[] _mc2744 = _mc;
IC[] _ic2743 = _ic;
double n_2726 = 0;
double w_2727 = 0;
V c_2728 = default;
V sd_2729 = default;
V i_2730 = default;
V X0_2731 = default;
V OUT_2732 = default;
double R1_2733 = 0;
double R2_2734 = 0;
double B0_2735 = 0;
double B1_2736 = 0;
double Y0_2737 = 0;
V legs_2738 = default;
V x_2739 = default;
V y_2740 = default;
V E_2741 = default;
V yaw_2742 = default;
if (_self2717.IsNullish) _self2717 = GlobalV;
n_2726 = ((ToNum(t_2725) - ToNum(noticeAt_1980)) / 1000D);
w_2727 = (((ToNum(t_2725) - ToNum(hitAt_1982)) / 1000D) - HSTOP_1996);
c_2728 = GetC(fr_2724, "c", ref _ic2743[782]);
sd_2729 = GetC(fr_2724, "side", ref _ic2743[783]);
i_2730 = InvokeC(friends_849, "indexOf", ref _mc2744[287], fr_2724);
if ((n_2726 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2724, "wetOn", ((V)(0D)), ref _ic2743[784]);
if ((!(Truthy(GetC(fr_2724, "yelp", ref _ic2743[785]))) && (n_2726 > 0.05))) {
SetC(fr_2724, "yelp", ((V)(1D)), ref _ic2743[786]);
Call(beep_872, V.Undef, ((V)((880D + (140D * ToNum(i_2730))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2730)))), ((V)("pop")));
}
if (SEq(GetC(fr_2724, "hx", ref _ic2743[787]), V.Undef)) {
SetC(fr_2724, "hx", Add(GetC(fr_2724, "x", ref _ic2743[788]), (GetC(fr_2724, "rdx", ref _ic2743[789]) is var _t2745 && Truthy(_t2745) ? _t2745 : ((V)(0D)))), ref _ic2743[790]);
}
X0_2731 = GetC(fr_2724, "hx", ref _ic2743[791]);
OUT_2732 = (LtN(sd_2729, 0D) ? ((V)((-90D))) : Add(W_755, ((V)(90D))));
R1_2733 = 0.5;
R2_2734 = 1.3;
B0_2735 = (CD_2038 + 0.15);
B1_2736 = (B0_2735 + 0.9);
Y0_2737 = (LtN(sd_2729, 0D) ? 22D : (-22D));
legs_2738 = Fn((V _arrowThis2754, int _argc2746, V q_2752, V f_2753, V _a2750, V _a2751, V[] _rest2747) => {
return Lit(ref _sh[80], _ln[80], ((V)((7D * FdLibm.Sin((ToNum(q_2752) * ToNum(f_2753)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2752) * ToNum(f_2753)))))));
}, 2, "", true);
x_2739 = X0_2731;
y_2740 = GetC(fr_2724, "y", ref _ic2743[792]);
E_2741 = V.Undef;
yaw_2742 = V.Undef;
if ((Ge(t_2725, hitAt_1982) && (w_2727 >= B0_2735))) {
InvokeC(c_2728, "hide", ref _mc2744[288], (false ? V.True : V.False));
if ((w_2727 < B1_2736)) {
double a_2755 = 0;
double q_2756 = 0;
a_2755 = ((w_2727 - B0_2735) / (B1_2736 - B0_2735));
q_2756 = (w_2727 - B0_2735);
x_2739 = Call(lerp_19, V.Undef, OUT_2732, X0_2731, ((V)((1D - Pow((1D - a_2755), 2D)))));
y_2740 = ((V)((ToNum(GetC(fr_2724, "y", ref _ic2743[793])) - (8D * System.Math.Abs(FdLibm.Sin((q_2756 * 14D)))))));
yaw_2742 = ((V)(((-ToNum(sd_2729)) * 60D)));
E_2741 = Object_assign(Lit(ref _sh[81], _ln[81], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2729)) * 8D)))), Call(legs_2738, V.Undef, ((V)(q_2756)), ((V)(28D))));
} else {
double q_2757 = 0;
q_2757 = (w_2727 - B1_2736);
yaw_2742 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2729)) * 60D))), ((V)(Y0_2737)), Call(cl_18, V.Undef, ((V)((q_2757 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2741 = NewObj(0).V;
Call(laugh_2076, V.Undef, fr_2724, ((V)(q_2757)), E_2741, i_2730);
if (!(Truthy(GetC(fr_2724, "said", ref _ic2743[794])))) {
SetC(fr_2724, "said", ((V)(1D)), ref _ic2743[795]);
Call(bubble_2668, V.Undef, X0_2731, ((V)((ToNum(GetC(fr_2724, "y", ref _ic2743[796])) - 150D))), ((V)((Truthy(i_2730) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2726 < R1_2733)) {
double a_2758 = 0;
V j_2759 = default;
a_2758 = (n_2726 / R1_2733);
j_2759 = Call(cl_18, V.Undef, ((V)((a_2758 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2740 = ((V)((ToNum(GetC(fr_2724, "y", ref _ic2743[797])) - (34D * FdLibm.Sin((ToNum(j_2759) * System.Math.PI))))));
yaw_2742 = Call(lerp_19, V.Undef, ((V)(Y0_2737)), ((V)((ToNum(sd_2729) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2758 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2741 = Object_assign(Lit(ref _sh[82], _ln[82], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2759, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1985, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2726 < R2_2734)) {
double a_2760 = 0;
double q_2761 = 0;
a_2760 = ((n_2726 - R1_2733) / (R2_2734 - R1_2733));
q_2761 = (n_2726 - R1_2733);
x_2739 = Call(lerp_19, V.Undef, X0_2731, OUT_2732, ((V)(((a_2760 * a_2760) * (1.4 - (0.4 * a_2760))))));
y_2740 = ((V)((ToNum(GetC(fr_2724, "y", ref _ic2743[798])) - (9D * System.Math.Abs(FdLibm.Sin((q_2761 * 16D)))))));
yaw_2742 = ((V)((ToNum(sd_2729) * 70D)));
E_2741 = Object_assign(Lit(ref _sh[83], _ln[83], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2761 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2761 * 32D)))))), ((V)((ToNum(sd_2729) * 12D))), ((V)(((-ToNum(sd_2729)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2738, V.Undef, ((V)(q_2761)), ((V)(32D))));
} else {
InvokeC(c_2728, "hide", ref _mc2744[289], (true ? V.True : V.False));
if (Truthy(GetC(c_2728, "I", ref _ic2743[799]))) {
SetC(GetC(c_2728, "I", ref _ic2743[800]), "sqHold", (true ? V.True : V.False), ref _ic2743[801]);
}
SetC(fr_2724, "rx", ((V)(((ToNum(OUT_2732) - ToNum(GetC(fr_2724, "x", ref _ic2743[802]))) - ToNum((GetC(fr_2724, "rdx", ref _ic2743[803]) is var _t2762 && Truthy(_t2762) ? _t2762 : ((V)(0D))))))), ref _ic2743[804]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2728, "I", ref _ic2743[805]) is var _t2763 && !Truthy(_t2763) ? _t2763 : GetC(GetC(c_2728, "I", ref _ic2743[806]), "sqHold", ref _ic2743[807])))) {
SetC(GetC(c_2728, "I", ref _ic2743[808]), "sqHold", (false ? V.True : V.False), ref _ic2743[809]);
}
InvokeC(c_2728, "yaw", ref _mc2744[290], yaw_2742);
InvokeC(c_2728, "pose", ref _mc2744[291], E_2741);
InvokeC(c_2728, "rot", ref _mc2744[292], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2728, "set", ref _mc2744[293], x_2739, y_2740, GetC(fr_2724, "size", ref _ic2743[810]));
SetC(fr_2724, "dx", ((V)((ToNum(x_2739) - ToNum(GetC(fr_2724, "x", ref _ic2743[811]))))), ref _ic2743[812]);
SetC(fr_2724, "rx", ((V)(((ToNum(x_2739) - ToNum(GetC(fr_2724, "x", ref _ic2743[813]))) - ToNum((GetC(fr_2724, "rdx", ref _ic2743[814]) is var _t2764 && Truthy(_t2764) ? _t2764 : ((V)(0D))))))), ref _ic2743[815]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2658 = GetC(GetC(ctx_752, "crl", ref _ic2765[816]), "parentNode", ref _ic2765[817]);
hudEl_2659 = InvokeC(stg_2658, "querySelector", ref _mc2766[294], ((V)(".yg-hud")));
LS_2660 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2661 = InvokeC(GV("document", ref _ic2765[818]), "createElement", ref _mc2766[295], ((V)("div")));
SetC(FL_2661, "className", ((V)("yg-layer yg-crl")), ref _ic2765[819]);
SetC(GetC(FL_2661, "style", ref _ic2765[820]), "cssText", LS_2660, ref _ic2765[821]);
InvokeC(stg_2658, "insertBefore", ref _mc2766[296], FL_2661, hudEl_2659);
FS_2662 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[84], _ln[84], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_755).S(" ").V(H_756).End())), ((V)("none")), LS_2660));
InvokeC(stg_2658, "insertBefore", ref _mc2766[297], FS_2662, hudEl_2659);
LAUNCH_2663 = ((vr_1975 >= 100D) ? V.True : V.False);
pinL_2664 = InvokeC(friends_849, "find", ref _mc2766[298], Fn((V _arrowThis2774, int _argc2767, V f_2773, V _a2770, V _a2771, V _a2772, V[] _rest2768) => {
IC[] _ic2775 = _ic;
return (GetC(f_2773, "in", ref _ic2775[822]) is var _t2776 && !Truthy(_t2776) ? _t2776 : (LtN(GetC(f_2773, "side", ref _ic2775[823]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2665 = InvokeC(friends_849, "find", ref _mc2766[299], Fn((V _arrowThis2784, int _argc2777, V f_2783, V _a2780, V _a2781, V _a2782, V[] _rest2778) => {
IC[] _ic2785 = _ic;
return (GetC(f_2783, "in", ref _ic2785[824]) is var _t2786 && !Truthy(_t2786) ? _t2786 : (GtN(GetC(f_2783, "side", ref _ic2785[825]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2666 = new Tup(Lit(ref _sh[85], _ln[85], GetC(pinL_2664, "c", ref _ic2765[826]), pinL_2664, GetC(pinL_2664, "x", ref _ic2765[827]), GetC(pinL_2664, "y", ref _ic2765[828]), ((V)((ToNum(W_755) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[86], _ln[86], GetC(pinR_2665, "c", ref _ic2765[829]), pinR_2665, GetC(pinR_2665, "x", ref _ic2765[830]), GetC(pinR_2665, "y", ref _ic2765[831]), ((V)((ToNum(W_755) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2667 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2795, int _argc2787, V fr_2793, V t_2794, V _a2791, V _a2792, V[] _rest2788) => {
IC[] _ic2796 = _ic;
return (LAUNCH_2663 is var _t2797 && !Truthy(_t2797) ? _t2797 : (SEq(fr_2793, pinL_2664) ? Call(fly_2669, V.Undef, A_2666.Get(0), t_2794) : (SEq(fr_2793, pinR_2665) ? Call(fly_2669, V.Undef, A_2666.Get(1), t_2794) : (!(Truthy(GetC(fr_2793, "in", ref _ic2796[832]))) ? Call(run_2670, V.Undef, fr_2793, t_2794) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2798, int _argc2799, V _a2801, V _a2802, V _a2803, V _a2804, V[] _rest2800) => {
IC[] _ic2805 = _ic;
if (_self2798.IsNullish) _self2798 = GlobalV;
if (Truthy(LAUNCH_2663)) {
SetC(pinL_2664, "knock", ((V)(0D)), ref _ic2805[833]);
SetC(pinR_2665, "knock", ((V)(0D)), ref _ic2805[834]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2815, int _argc2806, V x_2812, V y_2813, V txt_2814, V _a2811, V[] _rest2807) => {
return Call(bubble_2668, V.Undef, x_2812, y_2813, txt_2814);
}, 3, "say", true)).Put("frame", Fn((V _self2816, int _argc2817, V t_2823, V dt_2824, V _a2821, V _a2822, V[] _rest2818) => {
MC[] _mc2840 = _mc;
IC[] _ic2825 = _ic;
if (_self2816.IsNullish) _self2816 = GlobalV;
SetC(GetC(FL_2661, "style", ref _ic2825[840]), "transform", SetC(GetC(FS_2662, "style", ref _ic2825[838]), "transform", GetC(GetC(GetC(ctx_752, "crl", ref _ic2825[835]), "style", ref _ic2825[836]), "transform", ref _ic2825[837]), ref _ic2825[839]), ref _ic2825[841]);
InvokeC(bubbles_2667, "forEach", ref _mc2840[302], Fn((V _arrowThis2834, int _argc2826, V b_2832, V j_2833, V _a2830, V _a2831, V[] _rest2827) => {
MC[] _mc2839 = _mc;
IC[] _ic2838 = _ic;
double a_2835 = 0;
V p_2836 = default;
double sc_2837 = 0;
a_2835 = ((ToNum(t_2823) - ToNum(GetC(b_2832, "t0", ref _ic2838[842]))) / 1000D);
p_2836 = Call(cl_18, V.Undef, ((V)((a_2835 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2837 = (LtN(p_2836, 1D) ? ((0.3 + (0.7 * ToNum(p_2836))) + (0.25 * FdLibm.Sin((ToNum(p_2836) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2832, "g", ref _ic2838[843]), "setAttribute", ref _mc2839[300], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2835 / 0.08))))));
InvokeC(GetC(b_2832, "g", ref _ic2838[846]), "setAttribute", ref _mc2839[301], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2832, "x", ref _ic2838[844]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2832, "y", ref _ic2838[845])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2835 * 4D))), j_2833))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2837)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_2082 = Fn((V _self2841, int _argc2842, V t_2848, V _a2845, V _a2846, V _a2847, V[] _rest2843) => {
MC[] _mc2849 = _mc;
IC[] _ic2850 = _ic;
if (_self2841.IsNullish) _self2841 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2849[303]);
if (GtN(k_1943, 0.5)) {
Call(GV("setTimeout", ref _ic2850[849]), V.Undef, GetC(SFX_21, "splash", ref _ic2850[848]), ((V)(120D)));
}
if (GtN(k_1943, 0.85)) {
Call(GV("setTimeout", ref _ic2850[852]), V.Undef, GetC(SFX_21, "splash", ref _ic2850[851]), ((V)(260D)));
}
SetC(st_854, "shake", ((V)((3D + (26D * ToNum(k_1943))))), ref _ic2850[853]);
Invoke(ctx_752, "burst", ((V)(LX_1954)), ((V)((WY_1953 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1943)))))), Lit(ref _sh[87], _ln[87], ((V)((200D + (520D * ToNum(k_1943))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1943))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1943)))))));
Invoke(ctx_752, "burst", ((V)(LX_1954)), ((V)(WY_1953)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1943)))))), Lit(ref _sh[88], _ln[88], ((V)((100D + (150D * ToNum(k_1943))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_849, "forEach", ref _mc2849[306], Fn((V _arrowThis2859, int _argc2851, V fr_2857, V i_2858, V _a2855, V _a2856, V[] _rest2852) => {
IC[] _ic2864 = _ic;
double tx_2860 = 0;
double ty_2861 = 0;
V reach_2862 = default;
double T_2863 = 0;
tx_2860 = (ToNum(GetC(fr_2857, "x", ref _ic2864[854])) - LX_1954);
ty_2861 = ((ToNum(GetC(fr_2857, "y", ref _ic2864[855])) - 60D) - WY_1953);
reach_2862 = (Truthy(GetC(fr_2857, "in", ref _ic2864[856])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1943) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2863 = (0.42 + (System.Math.Abs(tx_2860) / 1400D));
if ((GtN(reach_2862, 0D) && (CV_2001 < 1D))) {
{
double j_2865 = 0;
double n_2866 = 0;
j_2865 = 0D;
n_2866 = Round((5D + (16D * ToNum(reach_2862))));
while (true) {
if (!((j_2865 < n_2866))) break;
double Tj_2868 = 0;
double ex_2869 = 0;
double ey_2870 = 0;
double vx_2871 = 0;
double vy_2872 = 0;
Tj_2868 = (T_2863 * (0.92 + (ToNum(Call(Rq_2007, V.Undef)) * 0.16)));
ex_2869 = (tx_2860 + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 50D));
ey_2870 = (ty_2861 + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 50D));
vx_2871 = (ex_2869 / Tj_2868);
vy_2872 = ((ey_2870 - (((0.5 * 900D) * Tj_2868) * Tj_2868)) / Tj_2868);
Call(spawn_2017, V.Undef, ((V)((LX_1954 + (Sign(tx_2860) * 14D)))), ((V)((WY_1953 - 8D))), ((V)(vx_2871)), ((V)(vy_2872)), ((V)((3D + (ToNum(Call(Rq_2007, V.Undef)) * (2D + (4D * ToNum(k_1943))))))), ((V)(((WY_1953 + ey_2870) + 4D))), ((V)(1D)));
j_2865++;
}
}
}
SetC(fr_2857, "hitAt", Add(Add(t_2848, ((V)((HSTOP_1996 * 1000D)))), ((V)((Truthy(GetC(fr_2857, "in", ref _ic2864[857])) ? 120D : ((CV_2001 >= 1D) ? ((CR1_2035 - 0.06) * 1000D) : (T_2863 * 1000D)))))), ref _ic2864[858]);
SetC(fr_2857, "knock", ((Truthy(GetC(fr_2857, "in", ref _ic2864[859])) ? GeN(k_1943, 0.5) : GeN(k_1943, 0.7)) ? V.True : V.False), ref _ic2864[860]);
SetC(fr_2857, "wetOn", (GetC(fr_2857, "in", ref _ic2864[861]) is var _t2873 && Truthy(_t2873) ? _t2873 : (GeN(k_1943, 0.3) ? V.True : V.False)), ref _ic2864[862]);
Call(GV("setTimeout", ref _ic2864[871]), V.Undef, Fn((V _arrowThis2891, int _argc2885, V _a2887, V _a2888, V _a2889, V _a2890, V[] _rest2886) => {
MC[] _mc2895 = _mc;
IC[] _ic2892 = _ic;
if (Truthy(((GetC(fr_2857, "wetOn", ref _ic2892[867]) is var _t2893 && !Truthy(_t2893) ? _t2893 : GetC(fr_2857, "knock", ref _ic2892[868])) is var _t2894 && !Truthy(_t2894) ? _t2894 : (!(Truthy(GetC(fr_2857, "in", ref _ic2892[869]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2895[305]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2857, "hitAt", ref _ic2864[870])) - ToNum(t_2848))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2850[876]), V.Undef, Fn((V _arrowThis2911, int _argc2905, V _a2907, V _a2908, V _a2909, V _a2910, V[] _rest2906) => {
MC[] _mc2913 = _mc;
IC[] _ic2912 = _ic;
Invoke(ctx_752, "toast", tr_1945.Get(1), ((V)((ToNum(W_755) / 2D))), ((V)(70D)), tr_1945.Get(2), (true ? V.True : V.False));
Invoke(ctx_752, "add", ((V)(pts_1946)), ((V)((ToNum(W_755) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((pts_1946 * ToNum(GetC(GetC(ctx_752, "G", ref _ic2912[874]), "coinK", ref _ic2912[875])))))).S(" coins").End())), tr_1945.Get(2));
if (GtN(k_1943, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2913[308]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1943 = SetC(st_854, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_854, "lipV", ref _ic2914[877])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2914[878]);
v_1944 = GetC(st_854, "lipV", ref _ic2914[879]);
tr_1945 = CallT(tierOf_66, V.Undef, v_1944);
pts_1946 = (Round(ToNum(v_1944)) * 10D);
PX_1947 = 390D;
PY_1948 = 244D;
RX_1949 = 186D;
RY_1950 = 44D;
TB_1951 = 19D;
IR_1952 = 24D;
WY_1953 = (PY_1948 + 9D);
LX_1954 = 370D;
ell_1955 = Fn((V _arrowThis2926, int _argc2915, V cx_2921, V cy_2922, V rx_2923, V ry_2924, V[] _rest2916) => {
V a_2925 = default;
a_2925 = (_argc2915 > 4 ? _rest2916[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2921)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2922)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2923)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2924)).S("\" ").V(a_2925).S("/>").End()));
}, 5, "", true);
b_1956 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1956.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2941[309], Fn((V _arrowThis2940, int _argc2927, V _a2929, V _a2930, V _a2931, V _a2932, V[] _rest2928) => {
V x_2935 = default;
V y_2937 = default;
V s_2939 = default;
{ V _t2933 = ListOf(_a2929);
{ V _t2934 = GetIdx(_t2933, 0D);
x_2935 = _t2934; }
{ V _t2936 = GetIdx(_t2933, 1D);
y_2937 = _t2936; }
{ V _t2938 = GetIdx(_t2933, 2D);
s_2939 = _t2938; }
}
b_1956.S("<g transform=\"translate(").V(x_2935).S(" ").V(y_2937).S(") scale(").V(s_2939).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2941[310], Fn((V _arrowThis2953, int _argc2942, V _a2944, V _a2945, V _a2946, V _a2947, V[] _rest2943) => {
V x_2950 = default;
V s_2952 = default;
{ V _t2948 = ListOf(_a2944);
{ V _t2949 = GetIdx(_t2948, 0D);
x_2950 = _t2949; }
{ V _t2951 = GetIdx(_t2948, 1D);
s_2952 = _t2951; }
}
b_1956.S("<g transform=\"translate(").V(x_2950).S(" 196) scale(").V(s_2952).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1956.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2954 = 0;
x_2954 = (-10D);
while (true) {
if (!(Lt(((V)(x_2954)), Add(W_755, ((V)(20D)))))) break;
b_1956.S("<path d=\"M").N(x_2954).S(" 210V164L").N((x_2954 + 7D)).S(" 156L").N((x_2954 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2954 = (x_2954 + 20D);
}
}
b_1956.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"").N((ToNum(H_756) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2956 = 0;
i_2956 = 0D;
while (true) {
if (!((i_2956 < 9D))) break;
b_1956.S("<path d=\"M").N(((i_2956 * 100D) - 60D)).S(" ").V(Add(H_756, ((V)(10D)))).S("L").N(((i_2956 * 100D) + 10D)).S(" 206H").N(((i_2956 * 100D) + 50D)).S("L").N(((i_2956 * 100D) - 10D)).S(" ").V(Add(H_756, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2956++;
}
}
R_1957 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2958 = 0;
i_2958 = 0D;
while (true) {
if (!((i_2958 < 70D))) break;
double x_2960 = 0;
double y_2961 = 0;
double q_2962 = 0;
x_2960 = (ToNum(Call(R_1957, V.Undef)) * ToNum(W_755));
y_2961 = (212D + (ToNum(Call(R_1957, V.Undef)) * (ToNum(H_756) - 212D)));
q_2962 = (0.7 + ((y_2961 - 206D) / 150D));
b_1956.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2960 - (3D * q_2962)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2961)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2962))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2962))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2962))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2962))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2962))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2962))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2962))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2962))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2958++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2941[311], Fn((V _arrowThis2975, int _argc2963, V _a2965, V i_2969, V _a2967, V _a2968, V[] _rest2964) => {
V x_2972 = default;
V y_2974 = default;
{ V _t2970 = ListOf(_a2965);
{ V _t2971 = GetIdx(_t2970, 0D);
x_2972 = _t2971; }
{ V _t2973 = GetIdx(_t2970, 1D);
y_2974 = _t2973; }
}
{
double j_2976 = 0;
j_2976 = 0D;
while (true) {
if (!((j_2976 < 6D))) break;
double fx_2978 = 0;
double fy_2979 = 0;
fx_2978 = (ToNum(Add(x_2972, ((V)((j_2976 * 9D))))) - 22D);
fy_2979 = ((ToNum(y_2974) - 6D) - ((j_2976 % 2D) * 5D));
b_1956.S("<path d=\"M").N(fx_2978).S(" ").V(Add(y_2974, ((V)(2D)))).S("V").N(fy_2979).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2978).S("\" cy=\"").N(fy_2979).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2969, ((V)(j_2976)))) % 5D))).S("\"/>");
j_2976++;
}
}
return default;
}, 2, "", true));
b_1956.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1956.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1956.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1956.S("<g id=\"ygpFlood\"></g>");
b_1956.V(Call(ell_1955, V.Undef, ((V)((PX_1947 + 6D))), ((V)(((PY_1948 + (3D * TB_1951)) + 6D))), ((V)((RX_1949 + 18D))), ((V)((RY_1950 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1956.S("<path d=\"M").N((PX_1947 - RX_1949)).S(" ").N(PY_1948).S("A").N(RX_1949).S(" ").N(RY_1950).S(" 0 1 1 ").N((PX_1947 + RX_1949)).S(" ").N(PY_1948).S("A").N(RX_1949).S(" ").N(RY_1950).S(" 0 1 1 ").N((PX_1947 - RX_1949)).S(" ").N(PY_1948).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1955, V.Undef, ((V)(PX_1947)), ((V)((PY_1948 - 3D))), ((V)((RX_1949 - 9D))), ((V)((RY_1950 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1956.V(Call(ell_1955, V.Undef, ((V)(PX_1947)), ((V)((PY_1948 + 2D))), ((V)((RX_1949 - IR_1952))), ((V)((RY_1950 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1958 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1958, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1955, V.Undef, ((V)(PX_1947)), ((V)(WY_1953)), ((V)(((RX_1949 - IR_1952) - 3D))), ((V)((RY_1950 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2941[312], Fn((V _arrowThis2992, int _argc2980, V _a2982, V i_2986, V _a2984, V _a2985, V[] _rest2981) => {
V x_2989 = default;
V y_2991 = default;
{ V _t2987 = ListOf(_a2982);
{ V _t2988 = GetIdx(_t2987, 0D);
x_2989 = _t2988; }
{ V _t2990 = GetIdx(_t2987, 1D);
y_2991 = _t2990; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1947)), x_2989)) - 16D)).S(" ").V(Add(((V)(WY_1953)), y_2991)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2986) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2941[313], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1947 + 60D)).S(" ").N((WY_1953 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1947 - 90D)).S(" ").N((WY_1953 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2914[880]);
duck_1959 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1960 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1961 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[89], _ln[89], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1947 - 112D)).S(" ").N((WY_1953 + 2D)).S(")").End()))));
ballG_1962 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1947 + 122D)).S(" ").N((WY_1953 + 2D)).S(")").End()))));
SetC(duckG_1961, "innerHTML", duck_1959, ref _ic2914[881]);
SetC(ballG_1962, "innerHTML", ballS_1960, ref _ic2914[882]);
SetC(scB_773, "innerHTML", ((V)(b_1956.Str)), ref _ic2914[883]);
waterW_1963 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[91], _ln[91], ((V)("url(#ygpOp)"))));
{
V oc_2993 = default;
oc_2993 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[92], _ln[92], ((V)("ygpOp"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scB_773));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[93], _ln[93], ((V)(PX_1947)), ((V)((PY_1948 + 2D))), ((V)((RX_1949 - IR_1952))), ((V)((RY_1950 - 7D)))), oc_2993);
InvokeC(scB_773, "appendChild", ref _mc2941[314], waterW_1963);
InvokeC(waterW_1963, "appendChild", ref _mc2941[315], water_1958);
}
flood_1964 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[94], _ln[94], ((V)(440D)), ((V)(64D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_773, "querySelector", ref _mc2941[316], ((V)("#ygpFlood"))));
YW_1965 = (WY_1953 + 2D);
splG_1966 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
wc_1967 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[95], _ln[95], ((V)("ygpWc"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scF_781));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[96], _ln[96], ((V)((-20D))), ((V)(YW_1965)), Add(W_755, ((V)(40D))), H_756), wc_1967);
waterF_1968 = InvokeC(water_1958, "cloneNode", ref _mc2941[317], (true ? V.True : V.False));
InvokeC(waterF_1968, "setAttribute", ref _mc2941[318], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_781, "appendChild", ref _mc2941[319], waterF_1968);
ringG_1969 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
rings_1970 = InvokeC(Arr(((V)(LX_1954)), ((V)(506D)), ((V)(274D))), "map", ref _mc2941[320], Fn((V _arrowThis3001, int _argc2994, V x_3000, V _a2997, V _a2998, V _a2999, V[] _rest2995) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[97], _ln[97], x_3000, ((V)((YW_1965 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1969);
}, 1, "", true));
InvokeC(scF_781, "appendChild", ref _mc2941[321], duckG_1961);
InvokeC(scF_781, "appendChild", ref _mc2941[322], ballG_1962);
front_1971 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
spillG_1972 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
f_1973 = new JsStrBuf("");
f_1973.S("<path d=\"M").N((PX_1947 - RX_1949)).S(" ").N(PY_1948).S("A").N(RX_1949).S(" ").N(RY_1950).S(" 0 0 0 ").N((PX_1947 + RX_1949)).S(" ").N(PY_1948).S("L").N(((PX_1947 + RX_1949) - IR_1952)).S(" ").N((PY_1948 + 2D)).S("A").N((RX_1949 - IR_1952)).S(" ").N((RY_1950 - 7D)).S(" 0 0 1 ").N(((PX_1947 - RX_1949) + IR_1952)).S(" ").N((PY_1948 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1973.S("<path d=\"M").N(((PX_1947 - RX_1949) + 8D)).S(" ").N((PY_1948 + 6D)).S("A").N((RX_1949 - 8D)).S(" ").N((RY_1950 - 2D)).S(" 0 0 0 ").N(((PX_1947 + RX_1949) - 8D)).S(" ").N((PY_1948 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2941[323], Fn((V _arrowThis3013, int _argc3002, V _a3004, V _a3005, V _a3006, V _a3007, V[] _rest3003) => {
double yt_3014 = 0;
double yb_3015 = 0;
V c_3010 = default;
V j_3012 = default;
{ V _t3008 = ListOf(_a3004);
{ V _t3009 = GetIdx(_t3008, 0D);
c_3010 = _t3009; }
{ V _t3011 = GetIdx(_t3008, 1D);
j_3012 = _t3011; }
}
yt_3014 = ((PY_1948 + 4D) + (ToNum(j_3012) * TB_1951));
yb_3015 = (yt_3014 + TB_1951);
f_1973.S("<path d=\"M").N((PX_1947 - RX_1949)).S(" ").N(yt_3014).S("A").N(RX_1949).S(" ").N(RY_1950).S(" 0 0 0 ").N((PX_1947 + RX_1949)).S(" ").N(yt_3014).S("L").N((PX_1947 + RX_1949)).S(" ").N(yb_3015).S("A").N(RX_1949).S(" ").N(RY_1950).S(" 0 0 1 ").N((PX_1947 - RX_1949)).S(" ").N(yb_3015).S("Z\" fill=\"").V(c_3010).S("\" stroke=\"").S((SEqN(j_3012, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1947 - RX_1949)).S("\" cy=\"").N((yt_3014 + (TB_1951 / 2D))).S("\" r=\"").N((TB_1951 / 2D)).S("\" fill=\"").V(c_3010).S("\"/><circle cx=\"").N((PX_1947 + RX_1949)).S("\" cy=\"").N((yt_3014 + (TB_1951 / 2D))).S("\" r=\"").N((TB_1951 / 2D)).S("\" fill=\"").V(c_3010).S("\"/>").S("<path d=\"M").N(((PX_1947 - RX_1949) + 12D)).S(" ").N((yt_3014 + 5D)).S("A").N((RX_1949 - 12D)).S(" ").N(RY_1950).S(" 0 0 0 ").N(((PX_1947 + RX_1949) - 12D)).S(" ").N((yt_3014 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_3012, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2941[324], Fn((V _arrowThis3024, int _argc3016, V u_3022, V i_3023, V _a3020, V _a3021, V[] _rest3017) => {
double x_3025 = 0;
double y_3026 = 0;
double sc_3027 = 0;
x_3025 = (PX_1947 + ((ToNum(u_3022) * RX_1949) * 0.92));
y_3026 = (((PY_1948 + 4D) + (TB_1951 * 1.5)) + ((RY_1950 * System.Math.Sqrt((1D - ((ToNum(u_3022) * ToNum(u_3022)) * 0.85)))) * 0.98));
sc_3027 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_3022) * ToNum(u_3022)) * 0.7))));
f_1973.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_3025)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_3026)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_3027)))).S(")\">").S((NumTruthy((ToNum(i_3023) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1973.S("<circle cx=\"").N((PX_1947 + (RX_1949 * 0.7))).S("\" cy=\"").N((((PY_1948 + 4D) + (TB_1951 * 0.5)) + (RY_1950 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1971, "innerHTML", ((V)(f_1973.Str)), ref _ic2914[884]);
spots_1974 = Arr(Lit(ref _sh[98], _ln[98], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[99], _ln[99], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[100], _ln[100], ((V)(506D)), ((V)((WY_1953 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[101], _ln[101], ((V)(274D)), ((V)((WY_1953 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_849, "forEach", ref _mc2941[325], Fn((V _arrowThis3036, int _argc3028, V fr_3034, V i_3035, V _a3032, V _a3033, V[] _rest3029) => {
return Object_assign(fr_3034, GetK(spots_1974, i_3035), Lit(ref _sh[102], _ln[102], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
Call(pace_859, V.Undef, ((V)(3D)), ((V)(2D)));
InvokeC(friends_849, "forEach", ref _mc2941[331], Fn((V _arrowThis3044, int _argc3037, V fr_3043, V _a3040, V _a3041, V _a3042, V[] _rest3038) => {
MC[] _mc3046 = _mc;
IC[] _ic3045 = _ic;
InvokeC(GetC(fr_3043, "c", ref _ic3045[885]), "hide", ref _mc3046[326], (false ? V.True : V.False));
InvokeC(GetC(fr_3043, "c", ref _ic3045[888]), "yaw", ref _mc3046[327], ((V)((Truthy(GetC(fr_3043, "in", ref _ic3045[887])) ? 0D : (LtN(GetC(fr_3043, "side", ref _ic3045[886]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_3043, "c", ref _ic3045[892]), "set", ref _mc3046[328], GetC(fr_3043, "x", ref _ic3045[889]), GetC(fr_3043, "y", ref _ic3045[890]), GetC(fr_3043, "size", ref _ic3045[891]));
InvokeC(GetC(fr_3043, "c", ref _ic3045[893]), "depth", ref _mc3046[329], ((V)(0D)));
InvokeC(GetC(fr_3043, "c", ref _ic3045[894]), "play", ref _mc3046[330], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_842, "yaw", ref _mc2941[332], ((V)(0D)));
InvokeC(me_842, "rot", ref _mc2941[333], ((V)(0D)));
InvokeC(me_842, "depth", ref _mc2941[334], ((V)(0D)));
InvokeC(me_842, "hide", ref _mc2941[335], (false ? V.True : V.False));
InvokeC(me_842, "play", ref _mc2941[336], ((V)("idle")));
InvokeC(GetI(rings_1970, 1), "setAttribute", ref _mc2941[337], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1970, 2), "setAttribute", ref _mc2941[338], ((V)("opacity")), ((V)(0.85)));
vr_1975 = Round(ToNum(v_1944));
LV_1976 = ((vr_1975 >= 100D) ? 2D : ((vr_1975 >= 80D) ? 1D : 0D));
BIG_1977 = ((vr_1975 >= 90D) ? V.True : V.False);
PLAY_1978 = 1300D;
T0p_1979 = tNow_848;
noticeAt_1980 = Add(T0p_1979, ((V)(PLAY_1978)));
fallAt_1981 = Add(noticeAt_1980, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1976));
hitAt_1982 = Add(fallAt_1981, ((V)(560D)));
FX0_1983 = (Truthy(BIG_1977) ? (LX_1954 - 330D) : LX_1954);
meXA_1984 = Fn((V _arrowThis3054, int _argc3047, V t_3053, V _a3050, V _a3051, V _a3052, V[] _rest3048) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1983)), ((V)(LX_1954)), Call(cl_18, V.Undef, ((V)(((ToNum(t_3053) - ToNum(fallAt_1981)) / (ToNum(hitAt_1982) - ToNum(fallAt_1981))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1985 = Fn((V _arrowThis3063, int _argc3055, V lx_3061, V ly_3062, V _a3059, V _a3060, V[] _rest3056) => {
return Lit(ref _sh[103], _ln[103], lx_3061, ly_3062, ((V)((0.45 * ToNum(lx_3061)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_3062)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_3062)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1986 = Lit(ref _sh[104], _ln[104], Arr(), Arr(), Arr(), Arr());
r4_1987 = Fn((V _arrowThis3071, int _argc3064, V x_3070, V _a3067, V _a3068, V _a3069, V[] _rest3065) => {
return ((V)((Round((ToNum(x_3070) * 10000D)) / 10000D)));
}, 1, "", true);
at_1988 = Fn((V _arrowThis3083, int _argc3072, V e_3078, V x_3079, V y_3080, V sx_3081, V[] _rest3073) => {
MC[] _mc3085 = _mc;
V sy_3082 = default;
sy_3082 = (_argc3072 > 4 ? _rest3073[0] : V.Undef);
return InvokeC(e_3078, "setAttribute", ref _mc3085[339], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, x_3079)).S(" ").V(Call(r2_20, V.Undef, y_3080)).S(") scale(").N(H3084(ToNum(sx_3081))).S(" ").N(H3084(ToNum(sy_3082))).S(")").End())));
}, 5, "", true);
pre_1989 = Call(preScene_2080, V.Undef, ((V)(LV_1976)));
BIGs_1990 = (Truthy(BIG_1977) ? Call(bigScene_2081, V.Undef) : V.Null);
hit_1991 = (false ? V.True : V.False);
WO_1992 = ((V)("#1a5fb0"));
WB_1993 = ((V)("#46aef0"));
WL_1994 = ((V)("#a6e3ff"));
km_1995 = Min(ToNum(k_1943), 1.1);
HSTOP_1996 = (0.06 + (0.06 * km_1995));
H1_1997 = (26D + (130D * km_1995));
R1_1998 = (30D + (92D * Min(ToNum(k_1943), 1.05)));
H2_1999 = (LtN(k_1943, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1943), 1.15))));
WC_2000 = (20D + (34D * km_1995));
CV_2001 = ((Round(ToNum(v_1944)) >= 90D) ? 1D : 0D);
LENS_2002 = (((CV_2001 <= 0D) && (Round(ToNum(v_1944)) >= 80D)) ? V.True : V.False);
T2_2003 = 0.16;
HOLD_2004 = (((T2_2003 + 0.42) + 0.16) + ((CV_2001 >= 1D) ? (0.78 + (0.08 * km_1995)) : ((CV_2001 > 0D) ? 0.25 : 0D)));
T3_2005 = (HOLD_2004 + ((CV_2001 >= 1D) ? 0.22 : 0.3));
POP_2006 = (((H2_1999 > 0D) ? (T3_2005 + 0.52) : 0.45) + HSTOP_1996);
Rq_2007 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_2008 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1966);
jetG_2009 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1966);
dropG_2010 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
foam_2011 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], ((V)("#ffffff")), WL_1994, ((V)(1.5)), ((V)(0D))), ringL_2008);
foamPatch_2012 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[106], _ln[106], ((V)(100D)), ((V)(21D)), ((V)("#ffffff")), ((V)(0D))), ringL_2008);
{
JsStrBuf d_3086 = null;
d_3086 = JsStrBuf.Local("");
{
double i_3087 = 0;
i_3087 = 0D;
while (true) {
if (!((i_3087 < 16D))) break;
double a_3089 = 0;
double r_3090 = 0;
a_3089 = ((i_3087 / 16D) * ToNum(TAU_22));
r_3090 = (NumTruthy((i_3087 % 2D)) ? 0.62 : 1D);
d_3086.S((NumTruthy(i_3087) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_3089) * r_3090) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_3089) * r_3090) * 26D)))));
i_3087++;
}
}
InvokeC(foam_2011, "setAttribute", ref _mc2941[340], ((V)("d")), ((V)(string.Concat(d_3086.Str, "Z"))));
}
srings_2013 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2941[341], Fn((V _arrowThis3098, int _argc3091, V d0_3097, V _a3094, V _a3095, V _a3096, V[] _rest3092) => {
return Lit(ref _sh[108], _ln[108], d0_3097, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], ((V)(140D)), ((V)(28D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)(0D))), ringL_2008));
}, 1, "", true));
minis_2014 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[895]), V.Undef, ((V)(12D)))).V, "map", ref _mc2941[342], Fn((V _arrowThis3105, int _argc3099, V _a3101, V _a3102, V _a3103, V _a3104, V[] _rest3100) => {
return Lit(ref _sh[110], _ln[110], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[109], _ln[109], ((V)(23D)), ((V)(6.4)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D))), ringL_2008), ((V)((-9D))));
}, 0, "", true));
splats_2015 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[896]), V.Undef, ((V)(12D)))).V, "map", ref _mc2941[343], Fn((V _arrowThis3112, int _argc3106, V _a3108, V _a3109, V _a3110, V _a3111, V[] _rest3107) => {
return Lit(ref _sh[112], _ln[112], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], ((V)(9D)), ((V)(3D)), WL_1994, WB_1993, ((V)(1.2)), ((V)(0D))), ringL_2008), ((V)((-9D))));
}, 0, "", true));
drops_2016 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[898]), V.Undef, ((V)(Round((30D + (110D * km_1995))))))).V, "map", ref _mc2941[344], Fn((V _arrowThis3119, int _argc3113, V _a3115, V _a3116, V _a3117, V _a3118, V[] _rest3114) => {
IC[] _ic3121 = _ic;
V g_3120 = default;
g_3120 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[113], _ln[113], ((V)("display:none"))), dropG_2010);
SetC(g_3120, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1993).S("\" stroke=\"").V(WO_1992).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3121[897]);
return Lit(ref _sh[114], _ln[114], g_3120, ((V)(0D)));
return default;
}, 0, "", true));
spawn_2017 = Fn((V _arrowThis3135, int _argc3122, V x_3128, V y_3129, V vx_3130, V vy_3131, V[] _rest3123) => {
MC[] _mc3147 = _mc;
IC[] _ic3148 = _ic;
V q_3136 = default;
V h_3137 = default;
V r_3132 = default;
V ly_3133 = default;
V ns_3134 = default;
r_3132 = (_argc3122 > 4 ? _rest3123[0] : V.Undef);
ly_3133 = (_argc3122 > 5 ? _rest3123[1] : V.Undef);
ns_3134 = (_argc3122 > 6 ? _rest3123[2] : V.Undef);
q_3136 = InvokeC(drops_2016, "find", ref _mc3147[345], Fn((V _arrowThis3145, int _argc3138, V d_3144, V _a3141, V _a3142, V _a3143, V[] _rest3139) => {
IC[] _ic3146 = _ic;
return (!(Truthy(GetC(d_3144, "on", ref _ic3146[899]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3136))) {
return default;
}
Object_assign(q_3136, Lit(ref _sh[115], _ln[115], ((V)(1D)), x_3128, y_3129, vx_3130, vy_3131, ly_3133, ns_3134));
SetC(GetC(GetC(q_3136, "g", ref _ic3148[900]), "style", ref _ic3148[901]), "display", ((V)("")), ref _ic3148[902]);
r_3132 = ((V)((LtN(r_3132, 5D) ? (Round((ToNum(r_3132) * 2D)) / 2D) : Round(ToNum(r_3132)))));
if (SEq(GetC(q_3136, "r", ref _ic3148[903]), r_3132)) {
return default;
}
SetC(q_3136, "r", r_3132, ref _ic3148[904]);
InvokeC(GetC(GetC(q_3136, "g", ref _ic3148[905]), "firstChild", ref _ic3148[906]), "setAttribute", ref _mc3147[346], ((V)("r")), r_3132);
h_3137 = GetC(GetC(q_3136, "g", ref _ic3148[907]), "lastChild", ref _ic3148[908]);
InvokeC(h_3137, "setAttribute", ref _mc3147[347], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3132) * 0.32)))));
InvokeC(h_3137, "setAttribute", ref _mc3147[348], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3132)) * 0.35)))));
InvokeC(h_3137, "setAttribute", ref _mc3147[349], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3132)) * 0.35)))));
return default;
}, 7, "", true);
inPool_2018 = Fn((V _arrowThis3157, int _argc3149, V x_3155, V y_3156, V _a3153, V _a3154, V[] _rest3150) => {
return (((System.Math.Abs((ToNum(x_3155) - PX_1947)) < ((RX_1949 - IR_1952) - 8D)) && LtN(y_3156, (WY_1953 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_2019 = ((V)(0D));
land_2020 = Fn((V _arrowThis3166, int _argc3158, V x_3164, V y_3165, V _a3162, V _a3163, V[] _rest3159) => {
MC[] _mc3178 = _mc;
V L2_3167 = default;
V q_3168 = default;
L2_3167 = (Truthy(Call(inPool_2018, V.Undef, x_3164, y_3165)) ? minis_2014 : splats_2015);
q_3168 = (InvokeC(L2_3167, "find", ref _mc3178[350], Fn((V _arrowThis3176, int _argc3169, V o_3175, V _a3172, V _a3173, V _a3174, V[] _rest3170) => {
IC[] _ic3177 = _ic;
return (((ToNum(su_2019) - ToNum(GetC(o_3175, "t0", ref _ic3177[909]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3179 && Truthy(_t3179) ? _t3179 : GetI(L2_3167, 0));
Object_assign(q_3168, Lit(ref _sh[116], _ln[116], su_2019, x_3164, y_3165));
return default;
}, 2, "", true);
crowns_2021 = InvokeC(Arr(Lit(ref _sh[121], _ln[121], ((V)(0D)), ((V)((H1_1997 * ((CV_2001 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1998)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[122], _ln[122], ((V)(T3_2005)), ((V)((H1_1997 * 0.45))), ((V)((R1_1998 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1999 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2941[351], Fn((V _arrowThis3187, int _argc3180, V c_3186, V _a3183, V _a3184, V _a3185, V[] _rest3181) => {
return Object_assign(c_3186, Lit(ref _sh[120], _ln[120], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], WL_1994, WO_1992, ((V)(2.2)), ((V)("round"))), jetG_2009), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], WB_1993, WO_1992, ((V)(2.2)), ((V)("round"))), jetG_2009), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), jetG_2009)));
}, 1, "", true));
colE_2023 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], WB_1993, WO_1992, ((V)(2.4)), ((V)("round"))), jetG_2009);
colC_2024 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], WL_1994), jetG_2009);
colH_2025 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), jetG_2009);
InvokeC(InvokeC(InvokeC(crowns_2021, "slice", ref _mc2941[353]), "reverse", ref _mc2941[354]), "forEach", ref _mc2941[355], Fn((V _arrowThis3195, int _argc3188, V c_3194, V _a3191, V _a3192, V _a3193, V[] _rest3189) => {
MC[] _mc3197 = _mc;
IC[] _ic3196 = _ic;
return InvokeC(jetG_2009, "insertBefore", ref _mc3197[352], GetC(c_3194, "b", ref _ic3196[910]), GetC(jetG_2009, "firstChild", ref _ic3196[911]));
}, 1, "", true));
InvokeC(crowns_2021, "forEach", ref _mc2941[358], Fn((V _arrowThis3205, int _argc3198, V c_3204, V _a3201, V _a3202, V _a3203, V[] _rest3199) => {
MC[] _mc3207 = _mc;
IC[] _ic3206 = _ic;
InvokeC(jetG_2009, "appendChild", ref _mc3207[356], GetC(c_3204, "f", ref _ic3206[912]));
InvokeC(jetG_2009, "appendChild", ref _mc3207[357], GetC(c_3204, "hl", ref _ic3206[913]));
return default;
}, 1, "", true));
headOut_2026 = 0D;
colD_2027 = Fn((V _arrowThis3219, int _argc3208, V h_3214, V wb_3215, V wn_3216, V rh_3217, V[] _rest3209) => {
V yc_3220 = default;
V yn_3221 = default;
V X_3222 = default;
V Y_3223 = default;
V dx_3218 = default;
dx_3218 = (_argc3208 > 4 ? _rest3209[0] : V.Undef);
rh_3217 = ((V)(Min(ToNum(rh_3217), (ToNum(h_3214) / 2.6))));
yc_3220 = Add(((V)((-ToNum(h_3214)))), rh_3217);
yn_3221 = Add(yc_3220, ((V)((ToNum(rh_3217) * 0.7))));
X_3222 = Fn((V _arrowThis3231, int _argc3224, V x_3230, V _a3227, V _a3228, V _a3229, V[] _rest3225) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1954)), dx_3218), x_3230));
}, 1, "", true);
Y_3223 = Fn((V _arrowThis3239, int _argc3232, V y_3238, V _a3235, V _a3236, V _a3237, V[] _rest3233) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1953)), y_3238));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3222, V.Undef, ((V)((-ToNum(wb_3215)))))).S(" ").V(Call(Y_3223, V.Undef, ((V)(0D)))).S("C").V(Call(X_3222, V.Undef, ((V)(((-ToNum(wb_3215)) * 0.55))))).S(" ").V(Call(Y_3223, V.Undef, ((V)(((-ToNum(h_3214)) * 0.15))))).S(" ").V(Call(X_3222, V.Undef, ((V)((-ToNum(wn_3216)))))).S(" ").V(Call(Y_3223, V.Undef, ((V)(((-ToNum(h_3214)) * 0.42))))).S(" ").V(Call(X_3222, V.Undef, ((V)((-ToNum(wn_3216)))))).S(" ").V(Call(Y_3223, V.Undef, yn_3221)).S("C").V(Call(X_3222, V.Undef, ((V)((-ToNum(wn_3216)))))).S(" ").V(Call(Y_3223, V.Undef, ((V)((ToNum(yn_3221) - (ToNum(rh_3217) * 0.3)))))).S(" ").V(Call(X_3222, V.Undef, ((V)((-ToNum(rh_3217)))))).S(" ").V(Call(Y_3223, V.Undef, Add(yc_3220, ((V)((ToNum(rh_3217) * 0.3)))))).S(" ").V(Call(X_3222, V.Undef, ((V)((-ToNum(rh_3217)))))).S(" ").V(Call(Y_3223, V.Undef, yc_3220)).S("A").V(Call(r2_20, V.Undef, rh_3217)).S(" ").V(Call(r2_20, V.Undef, rh_3217)).S(" 0 0 1 ").V(Call(X_3222, V.Undef, rh_3217)).S(" ").V(Call(Y_3223, V.Undef, yc_3220)).S("C").V(Call(X_3222, V.Undef, rh_3217)).S(" ").V(Call(Y_3223, V.Undef, Add(yc_3220, ((V)((ToNum(rh_3217) * 0.3)))))).S(" ").V(Call(X_3222, V.Undef, wn_3216)).S(" ").V(Call(Y_3223, V.Undef, ((V)((ToNum(yn_3221) - (ToNum(rh_3217) * 0.3)))))).S(" ").V(Call(X_3222, V.Undef, wn_3216)).S(" ").V(Call(Y_3223, V.Undef, yn_3221)).S("C").V(Call(X_3222, V.Undef, wn_3216)).S(" ").V(Call(Y_3223, V.Undef, ((V)(((-ToNum(h_3214)) * 0.42))))).S(" ").V(Call(X_3222, V.Undef, ((V)((ToNum(wb_3215) * 0.55))))).S(" ").V(Call(Y_3223, V.Undef, ((V)(((-ToNum(h_3214)) * 0.15))))).S(" ").V(Call(X_3222, V.Undef, wb_3215)).S(" ").V(Call(Y_3223, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_2029 = (GeN(k_1943, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[126], _ln[126], ((V)(0D))), scB_773) : V.Null);
if (Truthy(bow_2029)) {
SetC(bow_2029, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2941[359], Fn((V _arrowThis3248, int _argc3240, V c_3246, V i_3247, V _a3244, V _a3245, V[] _rest3241) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1954 - 300D) + (ToNum(i_3247) * 9D))).S(" ").N((WY_1953 - 10D)).S("A").N((300D - (ToNum(i_3247) * 9D))).S(" ").N((210D - (ToNum(i_3247) * 7D))).S(" 0 0 1 ").N(((LX_1954 + 300D) - (ToNum(i_3247) * 9D))).S(" ").N((WY_1953 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3246).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2941[360], ((V)(""))), ref _ic2914[914]);
}
if (Truthy(bow_2029)) {
InvokeC(scB_773, "insertBefore", ref _mc2941[361], bow_2029, waterW_1963);
}
if (GeN(k_1943, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2941[363], ((V)(0D)), ((V)((GtN(k_1943, 0.7) ? 7D : 4D)))), "forEach", ref _mc2941[364], Fn((V _arrowThis3257, int _argc3249, V u_3255, V i_3256, V _a3253, V _a3254, V[] _rest3250) => {
MC[] _mc3271 = _mc;
IC[] _ic3270 = _ic;
double x_3258 = 0;
double y0_3259 = 0;
V e_3260 = default;
V pd_3261 = default;
x_3258 = (PX_1947 + (ToNum(u_3255) * RX_1949));
y0_3259 = ((PY_1948 + 4D) + ((RY_1950 * System.Math.Sqrt((1D - (ToNum(u_3255) * ToNum(u_3255))))) * 0.95));
e_3260 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], Call(Fn((V _arrowThis3269, int _argc3262, V hw_3268, V _a3265, V _a3266, V _a3267, V[] _rest3263) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-ToNum(hw_3268)))))).S(" 0Q").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3268)) - 3D))))).S(" 22 ").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3268)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3268))).S("Q0 ").V(Call(r2_20, V.Undef, Add(((V)(50D)), hw_3268))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(hw_3268) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3268))).S("Q").V(Call(r2_20, V.Undef, Add(hw_3268, ((V)(3D))))).S(" 22 ").V(Call(r2_20, V.Undef, hw_3268)).S(" 0Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3256) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D))), spillG_1972);
pd_3261 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[128], _ln[128], ((V)(40D)), ((V)(8D)), ((V)("#8fd6ff")), ((V)(0.7)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(x_3258)))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3259 + 50D))))).S(") scale(0.02)").End()))), spillG_1972);
PushC(GetC(fx_1986, "spills", ref _ic3270[915]), ref _mc3271[362], Lit(ref _sh[129], _ln[129], e_3260, pd_3261, ((V)(x_3258)), ((V)((y0_3259 + 50D))), ((V)((0.12 + (ToNum(i_3256) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_849, "forEach", ref _mc2941[366], Fn((V _arrowThis3279, int _argc3272, V fr_3278, V _a3275, V _a3276, V _a3277, V[] _rest3273) => {
MC[] _mc3281 = _mc;
IC[] _ic3280 = _ic;
SetC(fr_3278, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[130], _ln[130], ((V)(50D)), ((V)(10D)), ((V)("#8fd6ff")), ((V)(0.75)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3278, "x", ref _ic3280[916])).S(" ").V((Truthy(GetC(fr_3278, "in", ref _ic3280[918])) ? ((V)((-99D))) : Add(GetC(fr_3278, "y", ref _ic3280[917]), ((V)(2D))))).S(") scale(0.02)").End())))), ref _ic3280[919]);
InvokeC(scB_773, "insertBefore", ref _mc3281[365], GetC(fr_3278, "pud", ref _ic3280[920]), waterW_1963);
SetC(fr_3278, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3278, "x", ref _ic3280[921])).S(" ").N((ToNum(GetC(fr_3278, "y", ref _ic3280[922])) - 40D)).S(")").End()))), scF_781), ref _ic3280[923]);
return default;
}, 1, "", true));
U0_2031 = 0.04;
F0_2032 = ((CV_2001 >= 1D) ? 0.72 : 0.66);
F1_2033 = (F0_2032 + ((CV_2001 >= 1D) ? 0.26 : 0.24));
CR0_2034 = U0_2031;
CR1_2035 = F1_2033;
CBR_2036 = (F0_2032 - 0.12);
CH_2037 = (CR1_2035 + ((CV_2001 >= 1D) ? (0.12 + (0.08 * km_1995)) : 0.1));
CD_2038 = (CH_2037 + ((CV_2001 >= 1D) ? 0.55 : 0.5));
CTOP_2039 = (-30D);
cvId_2040 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_2007, V.Undef)) * 1000000D))).End()));
cvG_2041 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[132], _ln[132], ((V)("display:none"))), scF_781);
lensG_2042 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_781);
SetC(cvG_2041, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_2040).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient></defs>").End())), ref _ic2914[924]);
plG_2043 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_2041);
cvBody_2044 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_2040).S("g)").End()))), plG_2043);
cvLight_2045 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("#a6e3ff")), ((V)(0.35))), plG_2043);
cvFoam_2046 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), plG_2043);
cvEdge_2047 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], ((V)("none")), WO_1992, ((V)(3D)), ((V)("round"))), plG_2043);
SH_2048 = Add(H_756, ((V)(200D)));
fallG_2049 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_2041);
sheet_2050 = Fn((V _arrowThis3289, int _argc3282, V y_3288, V _a3285, V _a3286, V _a3287, V[] _rest3283) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[137], _ln[137], ((V)((-40D))), y_3288, Add(W_755, ((V)(80D))), SH_2048, ((V)(JsStrBuf.Begin().S("url(#").V(cvId_2040).S("g)").End())), ((V)(0D))), fallG_2049);
}, 1, "", true);
shB_2051 = Call(sheet_2050, V.Undef, ((V)((-ToNum(SH_2048)))));
shT_2052 = Call(sheet_2050, V.Undef, ((V)(0D)));
stB_2053 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[138], _ln[138], ((V)(0D))), fallG_2049);
stT_2054 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[139], _ln[139], ((V)(0D))), fallG_2049);
cvIn_2055 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_2041);
caus_2056 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[925]), V.Undef, ((V)(((CV_2001 > 0D) ? 7D : 0D))))).V, "map", ref _mc2941[367], Fn((V _arrowThis3296, int _argc3290, V _a3292, V _a3293, V _a3294, V _a3295, V[] _rest3291) => {
return Lit(ref _sh[141], _ln[141], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[140], _ln[140], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_2007, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_2007, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0D))), cvIn_2055), ((V)((ToNum(Call(Rq_2007, V.Undef)) * ToNum(W_755)))), ((V)((30D + (ToNum(Call(Rq_2007, V.Undef)) * (ToNum(H_756) - 60D))))), ((V)(((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_2057 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[926]), V.Undef, ((V)(((CV_2001 > 0D) ? 16D : 0D))))).V, "map", ref _mc2941[368], Fn((V _arrowThis3303, int _argc3297, V _a3299, V _a3300, V _a3301, V _a3302, V[] _rest3298) => {
return Lit(ref _sh[143], _ln[143], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[142], _ln[142], ((V)(Round((2.5 + (ToNum(Call(Rq_2007, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6)), ((V)(0D))), cvIn_2055), ((V)((ToNum(Call(Rq_2007, V.Undef)) * ToNum(W_755)))), ((V)((ToNum(H_756) * (0.3 + (ToNum(Call(Rq_2007, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_2007, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_2007, V.Undef)) * 6D))));
}, 0, "", true));
strk_2058 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[927]), V.Undef, ((V)(((CV_2001 > 0D) ? 6D : 0D))))).V, "map", ref _mc2941[369], Fn((V _arrowThis3310, int _argc3304, V _a3306, V _a3307, V _a3308, V _a3309, V[] _rest3305) => {
return Lit(ref _sh[145], _ln[145], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[144], _ln[144], ((V)("M0 0q12 50 0 100")), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0D))), cvIn_2055), ((V)((ToNum(Call(Rq_2007, V.Undef)) * ToNum(W_755)))), ((V)((ToNum(H_756) * ToNum(Call(Rq_2007, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_2007, V.Undef)) * 70D)))));
}, 0, "", true));
nB_2059 = 7D;
blg_2060 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[928]), V.Undef, ((V)(nB_2059)))).V, "map", ref _mc2941[370], Fn((V _arrowThis3319, int _argc3311, V __3317, V i_3318, V _a3315, V _a3316, V[] _rest3312) => {
return Lit(ref _sh[146], _ln[146], ((V)((ToNum(Add(Add(i_3318, ((V)(0.5))), ((V)(((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 0.3))))) / nB_2059))), ((V)(((0.56 + (ToNum(Call(Rq_2007, V.Undef)) * 0.12)) / nB_2059))), ((V)((28D + (ToNum(Call(Rq_2007, V.Undef)) * 22D)))));
}, 2, "", true));
fng_2061 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[929]), V.Undef, ((V)(3D)))).V, "map", ref _mc2941[371], Fn((V _arrowThis3329, int _argc3320, V __3326, V i_3327, V a_3328, V _a3325, V[] _rest3321) => {
return Lit(ref _sh[147], _ln[147], ((V)((ToNum(Add(Add(i_3327, ((V)(0.3))), ((V)((ToNum(Call(Rq_2007, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3328))))), ((V)((11D + (ToNum(Call(Rq_2007, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_2007, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_2062 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[930]), V.Undef, ((V)(9D)))).V, "map", ref _mc2941[372], Fn((V _arrowThis3338, int _argc3330, V __3336, V i_3337, V _a3334, V _a3335, V[] _rest3331) => {
return Lit(ref _sh[148], _ln[148], ((V)((ToNum(Add(Add(i_3337, ((V)(0.5))), ((V)(((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_2007, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_2007, V.Undef)) * 9D)))));
}, 2, "", true));
if ((CV_2001 > 0D)) {
V bt_3339 = default;
V tp_3340 = default;
V wd_3341 = default;
double N_3342 = 0;
V pl_3343 = default;
V strip_3344 = default;
bt_3339 = Arr();
tp_3340 = Arr();
wd_3341 = Add(W_755, ((V)(80D)));
N_3342 = 172D;
{
double i_3345 = 0;
i_3345 = 0D;
while (true) {
if (!((i_3345 <= N_3342))) break;
double u_3347 = 0;
double x_3348 = 0;
double b_3349 = 0;
double f_3350 = 0;
double hu_3351 = 0;
u_3347 = (i_3345 / N_3342);
x_3348 = ((-40D) + (ToNum(wd_3341) * u_3347));
b_3349 = 0D;
f_3350 = 0D;
hu_3351 = 0D;
{
foreach (V _k3352 in new JsIter(blg_2060)) {
V q_3353 = default;
q_3353 = _k3352;
double d_3354 = 0;
d_3354 = ((u_3347 - ToNum(GetC(q_3353, "u", ref _ic2914[931]))) / ToNum(GetC(q_3353, "r", ref _ic2914[932])));
if (((d_3354 * d_3354) < 1D)) {
b_3349 = Max(b_3349, (ToNum(GetC(q_3353, "A", ref _ic2914[933])) * System.Math.Sqrt((1D - (d_3354 * d_3354)))));
}
}
}
{
foreach (V _k3355 in new JsIter(fng_2061)) {
V q_3356 = default;
q_3356 = _k3355;
double d_3357 = 0;
d_3357 = (((u_3347 - ToNum(GetC(q_3356, "u", ref _ic2914[934]))) * ToNum(wd_3341)) / ToNum(GetC(q_3356, "w", ref _ic2914[935])));
if (((d_3357 * d_3357) < 1D)) {
f_3350 = Max(f_3350, ((ToNum(GetC(q_3356, "L", ref _ic2914[936])) - ToNum(GetC(q_3356, "w", ref _ic2914[937]))) + (ToNum(GetC(q_3356, "w", ref _ic2914[938])) * System.Math.Sqrt((1D - (d_3357 * d_3357))))));
}
}
}
{
foreach (V _k3358 in new JsIter(hmp_2062)) {
V q_3359 = default;
q_3359 = _k3358;
double d_3360 = 0;
d_3360 = ((u_3347 - ToNum(GetC(q_3359, "u", ref _ic2914[939]))) / ToNum(GetC(q_3359, "r", ref _ic2914[940])));
if (((d_3360 * d_3360) < 1D)) {
hu_3351 = Max(hu_3351, (ToNum(GetC(q_3359, "A", ref _ic2914[941])) * System.Math.Sqrt((1D - (d_3360 * d_3360)))));
}
}
}
PushC(bt_3339, ref _mc2941[373], Arr(((V)(x_3348)), ((V)((Max(b_3349, f_3350) + (3D * FdLibm.Sin((u_3347 * 23D))))))));
PushC(tp_3340, ref _mc2941[374], Arr(((V)(x_3348)), ((V)(((-hu_3351) + (3D * FdLibm.Sin((u_3347 * 17D))))))));
i_3345++;
}
}
pl_3343 = Fn((V _arrowThis3369, int _argc3361, V a_3367, V dy_3368, V _a3365, V _a3366, V[] _rest3362) => {
MC[] _mc3379 = _mc;
return InvokeC(InvokeC(a_3367, "map", ref _mc3379[375], Fn((V _arrowThis3378, int _argc3370, V p_3376, V i_3377, V _a3374, V _a3375, V[] _rest3371) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_3377) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_3376, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_3376, 1), dy_3368))).End()));
}, 2, "", true)), "join", ref _mc3379[376], ((V)("")));
}, 2, "", true);
strip_3344 = Fn((V _arrowThis3391, int _argc3380, V g_3386, V a_3387, V y_3388, V col_3389, V[] _rest3381) => {
IC[] _ic3392 = _ic;
V dy_3390 = default;
dy_3390 = (_argc3380 > 4 ? _rest3381[0] : V.Undef);
SetC(g_3386, "innerHTML", ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pl_3343, V.Undef, a_3387, ((V)(0D)))).S("L").V(Add(W_755, ((V)(40D)))).S(" ").V(y_3388).S("L-40 ").V(y_3388).S("Z\" fill=\"").V(col_3389).S("\"/><path d=\"").V(Call(pl_3343, V.Undef, a_3387, dy_3390)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.7\"/><path d=\"").V(Call(pl_3343, V.Undef, a_3387, ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V(WO_1992).S("\" stroke-width=\"3\" stroke-linejoin=\"round\"/>").End())), ref _ic3392[942]);
return default;
}, 5, "", true);
Call(strip_3344, V.Undef, stB_2053, bt_3339, ((V)((-8D))), ((V)("#2479d6")), ((V)((-9D))));
Call(strip_3344, V.Undef, stT_2054, tp_3340, ((V)(8D)), ((V)("#62c6f8")), ((V)(9D)));
}
fdr_2063 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[944]), V.Undef, ((V)(((CV_2001 >= 1D) ? 14D : ((CV_2001 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2941[378], Fn((V _arrowThis3399, int _argc3393, V _a3395, V _a3396, V _a3397, V _a3398, V[] _rest3394) => {
MC[] _mc3402 = _mc;
IC[] _ic3403 = _ic;
V g_3400 = default;
double r_3401 = 0;
g_3400 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[149], _ln[149], ((V)("display:none"))), cvG_2041);
r_3401 = (5D + (ToNum(Call(Rq_2007, V.Undef)) * 9D));
InvokeC(cvG_2041, "insertBefore", ref _mc3402[377], g_3400, plG_2043);
SetC(g_3400, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3401)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3401 * 1.25))))).S("\" fill=\"").V(WB_1993).S("\" stroke=\"").V(WO_1992).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3401 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3401) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3401) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3403[943]);
return Lit(ref _sh[150], _ln[150], g_3400, ((V)(((CV_2001 >= 1D) ? (20D + (ToNum(Call(Rq_2007, V.Undef)) * (ToNum(W_755) - 40D))) : (PX_1947 + (((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 0.6) * ToNum(W_755)))))), ((V)(((F0_2032 - 0.14) + (ToNum(Call(Rq_2007, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_2007, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_2064 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[945]), V.Undef, ((V)(((CV_2001 >= 1D) ? 26D : ((CV_2001 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2941[379], Fn((V _arrowThis3410, int _argc3404, V _a3406, V _a3407, V _a3408, V _a3409, V[] _rest3405) => {
return Lit(ref _sh[152], _ln[152], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[151], _ln[151], ((V)(Round((3D + (ToNum(Call(Rq_2007, V.Undef)) * 6D))))), WB_1993, WO_1992, ((V)(2D)), ((V)(0D))), cvG_2041), ((V)(0D)));
}, 0, "", true));
nL_2065 = ((CV_2001 >= 1D) ? Round((6D + (4D * km_1995))) : ((CV_2001 > 0D) ? 4D : (Truthy(LENS_2002) ? 11D : 0D)));
eTop_2066 = Fn((V _arrowThis3418, int _argc3411, V y0_3417, V _a3414, V _a3415, V _a3416, V[] _rest3412) => {
return ((V)((CH_2037 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3417) - CTOP_2039) / (ToNum(Add(H_756, ((V)(110D)))) - CTOP_2039)))), ((V)(0D)), ((V)(1D))))) * (CD_2038 - CH_2037)))));
}, 1, "", true);
lens_2067 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2914[947]), V.Undef, ((V)(nL_2065)))).V, "map", ref _mc2941[381], Fn((V _arrowThis3427, int _argc3419, V __3425, V i_3426, V _a3423, V _a3424, V[] _rest3420) => {
MC[] _mc3433 = _mc;
IC[] _ic3434 = _ic;
double r_3428 = 0;
V g_3429 = default;
double y0_3430 = 0;
V c_3431 = default;
V tr_3432 = default;
r_3428 = (Truthy(LENS_2002) ? (15D + (ToNum(Call(Rq_2007, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_2007, V.Undef)) * 12D)));
g_3429 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[153], _ln[153], ((V)(0D))), lensG_2042);
y0_3430 = ((CV_2001 >= 1D) ? (16D + (ToNum(Call(Rq_2007, V.Undef)) * (ToNum(H_756) - 66D))) : ((CV_2001 > 0D) ? ((ToNum(H_756) * 0.22) + ((ToNum(Call(Rq_2007, V.Undef)) * ToNum(H_756)) * 0.5)) : ((ToNum(H_756) * 0.1) + (ToNum(Call(Rq_2007, V.Undef)) * ((ToNum(H_756) * 0.8) - 50D)))));
c_3431 = Call(r2_20, V.Undef, ((V)((r_3428 * 0.35))));
tr_3432 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[154], _ln[154], ((V)(JsStrBuf.Begin().S("M").N((-ToNum(c_3431))).S(" -90A").V(c_3431).S(" ").V(c_3431).S(" 0 0 1 ").V(c_3431).S(" -90V0A").V(c_3431).S(" ").V(c_3431).S(" 0 0 1 ").N((-ToNum(c_3431))).S(" 0Z").End())), ((V)("#e6f6ff")), ((V)(0.5)), ((V)(0D))));
InvokeC(lensG_2042, "insertBefore", ref _mc3433[380], tr_3432, g_3429);
SetC(g_3429, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3428)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3428 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3428) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3428)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3428 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3428) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3428) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3428) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3428) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3428 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3428) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3434[946]);
return Lit(ref _sh[155], _ln[155], g_3429, tr_3432, ((V)(r_3428)), ((V)((((CV_2001 > 0D) && (CV_2001 < 1D)) ? (PX_1947 + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_2007, V.Undef)) * (ToNum(W_755) - 60D)))))), ((V)(y0_3430)), ((CV_2001 >= 1D) ? Call(eTop_2066, V.Undef, ((V)(y0_3430))) : ((V)(((CV_2001 > 0D) ? ((CH_2037 + 0.06) + (ToNum(Call(Rq_2007, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_2007, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_2007, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_2007, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_2007, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_2007, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_2068 = 0D;
cvHit_2069 = 0D;
cvFell_2070 = 0D;
cvIO_2071 = 0D;
cvB_2072 = Lit(ref _sh[156], _ln[156], ((V)(PX_1947)), ((V)(WY_1953)), ((V)(150D)), ((V)(WY_1953)));
shakeOff_2075 = Fn((V _arrowThis3444, int _argc3435, V fr_3441, V q_3442, V E_3443, V _a3440, V[] _rest3436) => {
IC[] _ic3447 = _ic;
double s_3445 = 0;
double dec_3446 = 0;
s_3445 = (ToNum(q_3442) / 0.55);
dec_3446 = (1D - s_3445);
SetC(E_3443, "spin", Add((GetC(E_3443, "spin", ref _ic3447[948]) is var _t3448 && Truthy(_t3448) ? _t3448 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3442) * ToNum(TAU_22)) * 6.5))) * dec_3446)))), ref _ic3447[949]);
SetC(E_3443, "sq", Add((GetC(E_3443, "sq", ref _ic3447[950]) is var _t3449 && Truthy(_t3449) ? _t3449 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3442) * ToNum(TAU_22)) * 13D))) * dec_3446)))), ref _ic3447[951]);
SetC(E_3443, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3442) * ToNum(TAU_22)) * 6.5))))), ref _ic3447[952]);
SetC(E_3443, "earR", ((V)((-ToNum(GetC(E_3443, "earL", ref _ic3447[953]))))), ref _ic3447[954]);
SetC(E_3443, "close", ((V)(1D)), ref _ic3447[955]);
SetC(E_3443, "open", ((V)(0.3)), ref _ic3447[956]);
SetC(fr_3441, "flT", ((V)((ToNum((GetC(fr_3441, "flT", ref _ic3447[957]) is var _t3450 && Truthy(_t3450) ? _t3450 : ((V)(0D)))) - (1D / 60D)))), ref _ic3447[958]);
if ((LeN(GetC(fr_3441, "flT", ref _ic3447[959]), 0D) && (s_3445 < 0.85))) {
double dir_3451 = 0;
SetC(fr_3441, "flT", ((V)(0.03)), ref _ic3447[960]);
dir_3451 = (LtN(Call(Rq_2007, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_2017, V.Undef, Add(Add(GetC(fr_3441, "x", ref _ic3447[961]), (GetC(fr_3441, "dx", ref _ic3447[962]) is var _t3452 && Truthy(_t3452) ? _t3452 : ((V)(0D)))), ((V)((dir_3451 * 16D)))), ((V)(((Truthy(GetC(fr_3441, "in", ref _ic3447[964])) ? (WY_1953 - 24D) : (ToNum(GetC(fr_3441, "y", ref _ic3447[963])) - 44D)) + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3451 * (120D + (ToNum(Call(Rq_2007, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_2007, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_2007, V.Undef)) * 3D)))), (Truthy(GetC(fr_3441, "in", ref _ic3447[966])) ? ((V)((WY_1953 + 4D))) : Add(GetC(fr_3441, "y", ref _ic3447[965]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_2076 = Fn((V _arrowThis3463, int _argc3453, V fr_3459, V q_3460, V E_3461, V i_3462, V[] _rest3454) => {
IC[] _ic3466 = _ic;
double hp_3464 = 0;
double dn_3465 = 0;
hp_3464 = (Truthy(GetC(fr_3459, "in", ref _ic3466[967])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3460) * ToNum(TAU_22)) / 0.5))), i_3462)))));
dn_3465 = (Truthy(GetC(fr_3459, "in", ref _ic3466[968])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3460) * ToNum(TAU_22)) / 0.5))), i_3462))))));
Object_assign(E_3461, Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3464))), ((V)((((-0.12) * hp_3464) + (0.13 * dn_3465)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3460) * 9D))), i_3462)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3460) * 14D))), i_3462))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3460) * 14D))), i_3462))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1954 - ToNum(GetC(fr_3459, "x", ref _ic3466[969]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_2077 = Arr(scB_773, scF_781);
DROP_2078 = (41D * ((Round(ToNum(v_1944)) >= 100D) ? 0.7 : ((Round(ToNum(v_1944)) >= 90D) ? 0.3 : 0D)));
lvlY_2079 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3467, int _argc3468, V dt_3474, V t_3475, V _a3472, V _a3473, V[] _rest3469) => {
MC[] _mc3483 = _mc;
IC[] _ic3489 = _ic;
double ts_3476 = 0;
V meY_3477 = default;
if (_self3467.IsNullish) _self3467 = GlobalV;
if (Truthy((((DROP_2078 > 0D) ? V.True : V.False) is var _t3478 && !Truthy(_t3478) ? _t3478 : hit_1991))) {
double w_3479 = 0;
V a_3480 = default;
V y_3481 = default;
w_3479 = (((ToNum(t_3475) - ToNum(hitAt_1982)) / 1000D) - HSTOP_1996);
a_3480 = Call(cl_18, V.Undef, ((V)(((w_3479 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3481 = Call(r2_20, V.Undef, ((V)(((DROP_2078 * (1D - Pow((1D - ToNum(a_3480)), 3D))) + (GeN(a_3480, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3479 - 0.58)) * 3D))) * FdLibm.Sin(((w_3479 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3481, lvlY_2079)) {
V tr_3482 = default;
lvlY_2079 = y_3481;
tr_3482 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3481).S(")").End()));
InvokeC(water_1958, "setAttribute", ref _mc3483[382], ((V)("transform")), tr_3482);
InvokeC(waterF_1968, "setAttribute", ref _mc3483[383], ((V)("transform")), tr_3482);
InvokeC(ringG_1969, "setAttribute", ref _mc3483[384], ((V)("transform")), tr_3482);
InvokeC(duckG_1961, "setAttribute", ref _mc3483[385], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1947 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1953 + 2D))), y_3481))).S(")").End())));
InvokeC(ballG_1962, "setAttribute", ref _mc3483[386], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1947 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1953 + 2D))), y_3481))).S(")").End())));
}
}
ts_3476 = ((ToNum(t_3475) - ToNum(T0p_1979)) / 1000D);
InvokeC(pre_1989, "update", ref _mc3483[387], t_3475, dt_3474, hit_1991);
if (Truthy(BIGs_1990)) {
InvokeC(BIGs_1990, "frame", ref _mc3483[388], t_3475, dt_3474);
}
if (!(Truthy(hit_1991))) {
V u_3484 = default;
V y_3485 = default;
u_3484 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3475) - ToNum(fallAt_1981)) / (ToNum(hitAt_1982) - ToNum(fallAt_1981))))), ((V)(0D)), ((V)(1D)));
y_3485 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1953 + 48D))), ((V)((ToNum(u_3484) * ToNum(u_3484)))));
InvokeC(me_842, "set", ref _mc3483[389], Call(lerp_19, V.Undef, ((V)(FX0_1983)), ((V)(LX_1954)), u_3484), y_3485, ((V)(128D)));
InvokeC(me_842, "rot", ref _mc3483[390], ((V)(((4D * FdLibm.Sin((ts_3476 * 9D))) + (Truthy(BIG_1977) ? (16D * (1D - ToNum(u_3484))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_842, "pose", ref _mc3483[391], NewObj(6).Spread(Call(HUP_853, V.Undef, ((V)(ts_3476)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1975 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1975 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3476 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3476 * 19D))))))).V);
InvokeC(me_842, "hide", ref _mc3483[392], (Lt(t_3475, fallAt_1981) ? V.True : V.False));
if (Ge(t_3475, hitAt_1982)) {
hit_1991 = (true ? V.True : V.False);
InvokeC(pre_1989, "commit", ref _mc3483[393]);
Call(boom_2082, V.Undef, t_3475);
if (Truthy(BIGs_1990)) {
InvokeC(BIGs_1990, "afterBoom", ref _mc3483[394]);
}
}
} else {
double u_3486 = 0;
u_3486 = ((ToNum(t_3475) - ToNum(hitAt_1982)) / 1000D);
InvokeC(me_842, "rot", ref _mc3483[395], ((V)(0D)));
InvokeC(GetI(rings_1970, 0), "setAttribute", ref _mc3483[396], ((V)("opacity")), ((V)(((u_3486 < POP_2006) ? 0D : 0.85))));
if ((u_3486 < HSTOP_1996)) {
InvokeC(me_842, "hide", ref _mc3483[397], (false ? V.True : V.False));
InvokeC(me_842, "set", ref _mc3483[398], ((V)(LX_1954)), ((V)((WY_1953 + 30D))), ((V)(128D)));
InvokeC(me_842, "pose", ref _mc3483[399], Lit(ref _sh[158], _ln[158], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3486 < POP_2006)) {
InvokeC(me_842, "hide", ref _mc3483[400], (true ? V.True : V.False));
} else {
double q_3487 = 0;
V E_3488 = default;
q_3487 = (u_3486 - POP_2006);
E_3488 = Lit(ref _sh[159], _ln[159], ((V)(1D)), ((V)(1D)));
InvokeC(me_842, "hide", ref _mc3483[401], (false ? V.True : V.False));
InvokeC(me_842, "set", ref _mc3483[402], ((V)(LX_1954)), ((V)((((WY_1953 + 36D) + (FdLibm.Sin((u_3486 * 3D)) * 2D)) + ((q_3487 < 0.22) ? ((0.22 - q_3487) * 60D) : 0D)))), ((V)(128D)));
if ((q_3487 < 0.22)) {
Object_assign(E_3488, Lit(ref _sh[160], _ln[160], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3487 < 0.34)) {
Object_assign(E_3488, Lit(ref _sh[161], _ln[161], ((V)(((0.2 * (0.34 - q_3487)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3487 < 0.89)) {
Call(shakeOff_2075, V.Undef, (GetC(me_842, "fr", ref _ic3489[970]) is var _t3490 && Truthy(_t3490) ? _t3490 : SetC(me_842, "fr", Lit(ref _sh[162], _ln[162], ((V)(LX_1954)), ((V)(1D))), ref _ic3489[971])), ((V)((q_3487 - 0.34))), E_3488);
} else {
Call(laugh_2076, V.Undef, Lit(ref _sh[163], _ln[163], ((V)((LX_1954 - 1D))), ((V)(1D))), ((V)((q_3487 - 0.89))), E_3488, ((V)(0D)));
}
}
}
InvokeC(me_842, "pose", ref _mc3483[403], E_3488);
}
}
}
if (Truthy(hit_1991)) {
double u_3491 = 0;
V wy_3492 = default;
V sh_3493 = default;
double sx_3494 = 0;
double sy_3495 = 0;
u_3491 = ((ToNum(t_3475) - ToNum(hitAt_1982)) / 1000D);
Call(splashUpd_2030, V.Undef, ((V)(u_3491)), dt_3474);
InvokeC(GetC(fx_1986, "sheets", ref _ic3489[975]), "forEach", ref _mc3483[406], Fn((V _arrowThis3503, int _argc3496, V q_3502, V _a3499, V _a3500, V _a3501, V[] _rest3497) => {
MC[] _mc3507 = _mc;
IC[] _ic3506 = _ic;
V w_3504 = default;
V fade_3505 = default;
w_3504 = Call(cl_18, V.Undef, ((V)(((u_3491 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3505 = Call(cl_18, V.Undef, ((V)((1D - ((u_3491 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3502, "e", ref _ic3506[973]), "setAttribute", ref _mc3507[404], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3502, "len", ref _ic3506[972])) * ToNum(w_3504)))))).S(" 999").End())));
InvokeC(GetC(q_3502, "e", ref _ic3506[974]), "setAttribute", ref _mc3507[405], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3505))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1986, "spills", ref _ic3489[984]), "forEach", ref _mc3483[408], Fn((V _arrowThis3515, int _argc3508, V q_3514, V _a3511, V _a3512, V _a3513, V[] _rest3509) => {
MC[] _mc3519 = _mc;
IC[] _ic3518 = _ic;
V w_3516 = default;
V fade_3517 = default;
w_3516 = Call(cl_18, V.Undef, ((V)(((u_3491 - ToNum(GetC(q_3514, "dl", ref _ic3518[976]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3517 = Call(cl_18, V.Undef, ((V)((1D - ((u_3491 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
Call(at_1988, V.Undef, GetC(q_3514, "e", ref _ic3518[977]), GetC(q_3514, "x", ref _ic3518[978]), ((V)((ToNum(GetC(q_3514, "y", ref _ic3518[979])) - 50D))), ((V)(1D)), ((V)(Max(0.01, ToNum(w_3516)))));
InvokeC(GetC(q_3514, "e", ref _ic3518[980]), "setAttribute", ref _mc3519[407], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3517))))));
Call(at_1988, V.Undef, GetC(q_3514, "pd", ref _ic3518[981]), GetC(q_3514, "x", ref _ic3518[982]), GetC(q_3514, "y", ref _ic3518[983]), ((V)(((4D + ((26D * ToNum(w_3516)) * ToNum(Add(((V)(0.5)), k_1943)))) / 40D))), ((V)(((1D + ((5D * ToNum(w_3516)) * ToNum(Add(((V)(0.5)), k_1943)))) / 8D))));
return default;
}, 1, "", true));
if (GtN(k_1943, 0.45)) {
V fw_3520 = default;
double fe_3521 = 0;
fw_3520 = Call(cl_18, V.Undef, ((V)(((u_3491 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3521 = (1D - Pow((1D - ToNum(fw_3520)), 3D));
Call(at_1988, V.Undef, flood_1964, ((V)(PX_1947)), ((V)(((PY_1948 + (3D * TB_1951)) + 16D))), ((V)((((RX_1949 + 10D) + ((120D + (320D * (ToNum(k_1943) - 0.45))) * fe_3521)) / 440D))), ((V)((((RY_1950 * 0.8) + ((14D + (40D * (ToNum(k_1943) - 0.45))) * fe_3521)) / 64D))));
InvokeC(flood_1964, "setAttribute", ref _mc3483[409], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3520) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3491 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1943, 0.5) && (u_3491 > 0.55)) && (u_3491 < 2.2))) {
SetC(st_854, "rainT", ((V)((ToNum((GetC(st_854, "rainT", ref _ic3489[985]) is var _t3522 && Truthy(_t3522) ? _t3522 : ((V)(0D)))) - ToNum(dt_3474)))), ref _ic3489[986]);
if (LeN(GetC(st_854, "rainT", ref _ic3489[987]), 0D)) {
SetC(st_854, "rainT", ((V)(0.03)), ref _ic3489[988]);
Invoke(ctx_752, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3489[989]), "random", ref _mc3483[410])) * ToNum(W_755)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1943)))))), Lit(ref _sh[164], _ln[164], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1943)));
}
}
wy_3492 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3491 * 12D)) * ToNum(k_1943)) * 5D) * FdLibm.Exp(((-u_3491) * 1.6))) + ((Max(0D, (ToNum(k_1943) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3491 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1958, "setAttribute", ref _mc3483[411], ((V)("transform")), wy_3492);
InvokeC(waterF_1968, "setAttribute", ref _mc3483[412], ((V)("transform")), wy_3492);
InvokeC(Arr(duckG_1961, ballG_1962), "forEach", ref _mc3483[414], Fn((V _arrowThis3531, int _argc3523, V g_3529, V i_3530, V _a3527, V _a3528, V[] _rest3524) => {
MC[] _mc3534 = _mc;
double bx_3532 = 0;
double by_3533 = 0;
bx_3532 = ((((Truthy(i_3530) ? 1D : (-1D)) * 18D) * ToNum(k_1943)) * Min(1D, (u_3491 * 3D)));
by_3533 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3491 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1943)))) * (GtN(k_1943, 0.4) ? 1D : 0.3));
InvokeC(g_3529, "setAttribute", ref _mc3534[413], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3530) ? (PX_1947 + 122D) : (PX_1947 - 112D)) + bx_3532))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1953 + 2D) + by_3533))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3533 * (Truthy(i_3530) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3493 = Add(((u_3491 < HSTOP_1996) ? GetC(st_854, "shake", ref _ic3489[990]) : ((V)((ToNum(GetC(st_854, "shake", ref _ic3489[991])) * FdLibm.Exp(((-(u_3491 - HSTOP_1996)) * 5D)))))), ((V)((((CV_2001 > 0D) && ((u_3491 - HSTOP_1996) > CR1_2035)) ? (((CV_2001 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3491 - HSTOP_1996) - CR1_2035)) * 8D))) : 0D))));
sx_3494 = ((ToNum(InvokeC(GV("Math", ref _ic3489[992]), "random", ref _mc3483[415])) - 0.5) * ToNum(sh_3493));
sy_3495 = ((ToNum(InvokeC(GV("Math", ref _ic3489[993]), "random", ref _mc3483[416])) - 0.5) * ToNum(sh_3493));
InvokeC(shakeG_2077, "forEach", ref _mc3483[418], Fn((V _arrowThis3542, int _argc3535, V g_3541, V _a3538, V _a3539, V _a3540, V[] _rest3536) => {
MC[] _mc3543 = _mc;
return InvokeC(g_3541, "setAttribute", ref _mc3543[417], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3494)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3495)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_752, "crl", ref _ic3489[994]), "style", ref _ic3489[995]), "transform", ((V)((GtN(sh_3493, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3494 / ToNum(W_755)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3495 / ToNum(H_756)) * 100D))))).S("%)").End() : ""))), ref _ic3489[996]);
}
meY_3477 = (!(Truthy(hit_1991)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1953 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3475) - ToNum(fallAt_1981)) / (ToNum(hitAt_1982) - ToNum(fallAt_1981))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1953)));
InvokeC(friends_849, "forEach", ref _mc3483[428], Fn((V _arrowThis3552, int _argc3544, V fr_3550, V i_3551, V _a3548, V _a3549, V[] _rest3545) => {
MC[] _mc3581 = _mc;
IC[] _ic3563 = _ic;
V c_3553 = default;
V sd_3554 = default;
double ph_3555 = 0;
V wetK_3556 = default;
V E_3557 = default;
V dx_3558 = default;
V dy_3559 = default;
V rot_3560 = default;
double u_3561 = 0;
double qh_3562 = 0;
c_3553 = GetC(fr_3550, "c", ref _ic3563[997]);
sd_3554 = GetC(fr_3550, "side", ref _ic3563[998]);
ph_3555 = (ToNum(i_3551) * 1.7);
wetK_3556 = (GetC(fr_3550, "in", ref _ic3563[999]) is var _t3564 && Truthy(_t3564) ? _t3564 : (GeN(k_1943, 0.3) ? V.True : V.False));
E_3557 = V.Undef;
dx_3558 = ((V)(0D));
dy_3559 = ((V)(0D));
rot_3560 = ((V)(0D));
u_3561 = (Truthy((hit_1991 is var _t3565 && !Truthy(_t3565) ? _t3565 : (IsFiniteV(GetC(fr_3550, "hitAt", ref _ic3563[1001])) ? V.True : V.False))) ? ((ToNum(t_3475) - ToNum(GetC(fr_3550, "hitAt", ref _ic3563[1000]))) / 1000D) : (-1D));
qh_3562 = (Truthy(hit_1991) ? ((ToNum(t_3475) - ToNum(hitAt_1982)) / 1000D) : (-1D));
if (((!(Truthy(hit_1991)) || (u_3561 < 0D)) || !(Truthy(GetC(fr_3550, "wetOn", ref _ic3563[1002]))))) {
if (Truthy((hit_1991 is var _t3566 && !Truthy(_t3566) ? _t3566 : (!(Truthy(wetK_3556)) ? V.True : V.False)))) {
Call(laugh_2076, V.Undef, fr_3550, ((V)(qh_3562)), (E_3557 = NewObj(0).V), i_3551);
if ((qh_3562 < POP_2006)) {
Object_assign(E_3557, Lit(ref _sh[165], _ln[165], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1954 - ToNum(GetC(fr_3550, "x", ref _ic3563[1003]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3567 = default;
double hp_3568 = 0;
V lu_3569 = default;
brace_3567 = (Truthy(wetK_3556) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1991) ? (((CV_2001 >= 1D) && !(Truthy(GetC(fr_3550, "in", ref _ic3563[1005])))) ? ((((ToNum(t_3475) - ToNum(hitAt_1982)) / 1000D) - HSTOP_1996) - CBR_2036) : (0.3 + ((ToNum(t_3475) - ToNum(GetC(fr_3550, "hitAt", ref _ic3563[1004]))) / 1000D))) : (((CV_2001 >= 1D) && !(Truthy(GetC(fr_3550, "in", ref _ic3563[1006])))) ? (-1D) : (((ToNum(t_3475) - ToNum(hitAt_1982)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3568 = Max(0D, FdLibm.Sin(((ts_3476 * 10D) + ph_3555)));
lu_3569 = (Truthy(((hit_1991 is var _t3570 && !Truthy(_t3570) ? _t3570 : ((CV_2001 > 0D) ? V.True : V.False)) is var _t3571 && !Truthy(_t3571) ? _t3571 : (!(Truthy(GetC(fr_3550, "in", ref _ic3563[1007]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3475) - ToNum(hitAt_1982)) / 1000D) - HSTOP_1996) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3557 = Lit(ref _sh[166], _ln[166], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1954 - ToNum(GetC(fr_3550, "x", ref _ic3563[1008]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1947 - ToNum(GetC(fr_3550, "x", ref _ic3563[1009]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3569), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3477) - (ToNum(GetC(fr_3550, "y", ref _ic3563[1010])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3569)) * (1D - ToNum(brace_3567))))), ((V)(((1D - ToNum(brace_3567)) * (1D - ToNum(lu_3569))))), ((V)(((1D - ToNum(brace_3567)) * (1D - ToNum(lu_3569))))), ((V)((((0.6 + (0.4 * ToNum(lu_3569))) * (1D - ToNum(brace_3567))) + (0.35 * ToNum(brace_3567))))), ((V)((0.95 * ToNum(brace_3567)))), ((V)((Truthy(GetC(fr_3550, "in", ref _ic3563[1011])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3476 * 10D) + ph_3555)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3476 * 10D) + ph_3555)))))), ((V)((Truthy(GetC(fr_3550, "in", ref _ic3563[1012])) ? 0D : (((9D * hp_3568) * (1D - ToNum(brace_3567))) * (1D - (0.7 * ToNum(lu_3569))))))), ((V)((((Truthy(GetC(fr_3550, "in", ref _ic3563[1013])) ? (0.04 * FdLibm.Sin(((ts_3476 * 9D) + ph_3555))) : ((hp_3568 > 0.15) ? ((-0.08) * hp_3568) : ((0.12 * (0.15 - hp_3568)) / 0.15))) * (1D - ToNum(brace_3567))) + (0.2 * ToNum(brace_3567))))), ((V)((((Truthy(GetC(fr_3550, "in", ref _ic3563[1014])) ? (6D * FdLibm.Sin(((ts_3476 * 7D) + ph_3555))) : 0D) * (1D - ToNum(brace_3567))) + ((9D * ToNum(sd_3554)) * ToNum(brace_3567))))));
}
} else {
if (Truthy(GetC(fr_3550, "in", ref _ic3563[1015]))) {
E_3557 = Lit(ref _sh[167], _ln[167], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3550, "knock", ref _ic3563[1016]))) {
double F_3572 = 0;
double Hf_3573 = 0;
F_3572 = (0.55 + (0.45 * Min(1D, ToNum(k_1943))));
Hf_3573 = (80D + (220D * ToNum(k_1943)));
if ((u_3561 < F_3572)) {
double a_3574 = 0;
a_3574 = (u_3561 / F_3572);
dy_3559 = ((V)(((((-Hf_3573) * 4D) * a_3574) * (1D - a_3574))));
rot_3560 = ((V)(((16D * ToNum(sd_3554)) * FdLibm.Sin((a_3574 * System.Math.PI)))));
Object_assign(E_3557, Lit(ref _sh[168], _ln[168], ((V)(((a_3574 < 0.5) ? ((-0.24) * (1D - (2D * a_3574))) : ((-0.14) * ((2D * a_3574) - 1D))))), ((V)(((720D * a_3574) * ToNum(sd_3554)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3574 > 0.25) && (a_3574 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3561 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3561 * 30D)))))), ((V)(((a_3574 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3575 = 0;
q_3575 = (u_3561 - F_3572);
if (!(Truthy(GetC(fr_3550, "dunk", ref _ic3563[1017])))) {
SetC(fr_3550, "dunk", ((V)(1D)), ref _ic3563[1018]);
Call(land_2020, V.Undef, GetC(fr_3550, "x", ref _ic3563[1019]), ((V)((WY_1953 + 2D))));
Call(land_2020, V.Undef, ((V)((ToNum(GetC(fr_3550, "x", ref _ic3563[1020])) - 20D))), ((V)((WY_1953 + 4D))));
{
double j_3576 = 0;
j_3576 = 0D;
while (true) {
if (!((j_3576 < 10D))) break;
double a2_3578 = 0;
double sp_3579 = 0;
a2_3578 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_2007, V.Undef)) - 0.5) * 2.2));
sp_3579 = (140D + (ToNum(Call(Rq_2007, V.Undef)) * 160D));
Call(spawn_2017, V.Undef, Add(GetC(fr_3550, "x", ref _ic3563[1021]), ((V)((FdLibm.Cos(a2_3578) * 10D)))), ((V)((WY_1953 - 4D))), ((V)((FdLibm.Cos(a2_3578) * sp_3579))), ((V)((FdLibm.Sin(a2_3578) * sp_3579))), ((V)((2.5 + (ToNum(Call(Rq_2007, V.Undef)) * 3D)))), ((V)(((WY_1953 - 6D) + (ToNum(Call(Rq_2007, V.Undef)) * 20D)))));
j_3576++;
}
}
}
dy_3559 = ((V)(((q_3575 < 0.14) ? ((34D * q_3575) / 0.14) : (34D * Max(0D, (1D - ((q_3575 - 0.14) / 0.22)))))));
if ((q_3575 < 0.36)) {
Object_assign(E_3557, Lit(ref _sh[169], _ln[169], ((V)(((q_3575 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3575 < 0.5)) {
Object_assign(E_3557, Lit(ref _sh[170], _ln[170], ((V)(((0.15 * (0.5 - q_3575)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3575 < 1.05)) {
Call(shakeOff_2075, V.Undef, fr_3550, ((V)((q_3575 - 0.5))), E_3557);
} else {
Call(laugh_2076, V.Undef, fr_3550, ((V)((q_3575 - 1.05))), E_3557, i_3551);
}
}
}
}
} else {
if ((u_3561 < 0.12)) {
Object_assign(E_3557, Lit(ref _sh[171], _ln[171], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3554))))));
} else {
if ((u_3561 < 0.6)) {
Object_assign(E_3557, Lit(ref _sh[172], _ln[172], ((V)((0.28 * Max(0D, (1D - ((u_3561 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3554)) * (1D - ((u_3561 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3561 * 20D)))))));
} else {
if ((u_3561 < 1.15)) {
Call(shakeOff_2075, V.Undef, fr_3550, ((V)((u_3561 - 0.6))), E_3557);
} else {
Call(laugh_2076, V.Undef, fr_3550, ((V)((u_3561 - 1.15))), E_3557, i_3551);
}
}
}
}
InvokeC(GetK(rings_1970, (GetC(fr_3550, "ri", ref _ic3563[1022]) is var _t3580 && Truthy(_t3580) ? _t3580 : ((V)(1D)))), "setAttribute", ref _mc3581[419], ((V)("opacity")), ((V)((LtN(dy_3559, (-12D)) ? 0D : 0.85))));
} else {
double pw_3582 = 0;
E_3557 = Lit(ref _sh[173], _ln[173], ((V)(Max(0D, (1D - (Max(0D, (u_3561 - 2D)) * 0.3))))));
if (Truthy(BIG_1977)) {
double D2_3583 = 0;
double GU_3584 = 0;
D2_3583 = (ToNum(sd_3554) * 34D);
GU_3584 = Max(1.2, (((CD_2038 - CR1_2035) + 0.06) + 0.45));
if ((u_3561 < 0.35)) {
double a_3585 = 0;
double e_3586 = 0;
a_3585 = (u_3561 / 0.35);
e_3586 = (1D - ((1D - a_3585) * (1D - a_3585)));
dx_3558 = ((V)((D2_3583 * e_3586)));
dy_3559 = ((V)(((-26D) * FdLibm.Sin((a_3585 * System.Math.PI)))));
rot_3560 = ((V)(((ToNum(sd_3554) * 86D) * e_3586)));
Object_assign(E_3557, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3561 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3561 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3561 < GU_3584)) {
double q_3587 = 0;
q_3587 = (u_3561 - 0.35);
dx_3558 = ((V)(D2_3583));
rot_3560 = ((V)((ToNum(sd_3554) * (86D + ((7D * FdLibm.Exp(((-q_3587) * 9D))) * FdLibm.Cos((q_3587 * 30D)))))));
Object_assign(E_3557, Lit(ref _sh[175], _ln[175], ((V)(((q_3587 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3587 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3587 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3587 * 3D))))), ((V)(0.05))));
} else {
if ((u_3561 < (GU_3584 + 0.35))) {
double a_3588 = 0;
double e_3589 = 0;
a_3588 = ((u_3561 - GU_3584) / 0.35);
e_3589 = ((a_3588 * a_3588) * (3D - (2D * a_3588)));
dx_3558 = ((V)(D2_3583));
rot_3560 = ((V)(((ToNum(sd_3554) * 86D) * (1D - e_3589))));
dy_3559 = ((V)(((-20D) * FdLibm.Sin((a_3588 * System.Math.PI)))));
Object_assign(E_3557, Lit(ref _sh[176], _ln[176], ((V)(0.5)), ((V)((120D + (50D * a_3588)))), ((V)((120D + (50D * a_3588)))), ((V)(((a_3588 < 0.5) ? (-0.1) : (0.12 * (1D - a_3588)))))));
} else {
if ((u_3561 < (GU_3584 + 0.9))) {
dx_3558 = ((V)(D2_3583));
Call(shakeOff_2075, V.Undef, fr_3550, ((V)(((u_3561 - GU_3584) - 0.35))), E_3557);
} else {
dx_3558 = ((V)(D2_3583));
Call(laugh_2076, V.Undef, fr_3550, ((V)(((u_3561 - GU_3584) - 0.9))), E_3557, i_3551);
if (!(Truthy(GetC(fr_3550, "said", ref _ic3563[1023])))) {
SetC(fr_3550, "said", ((V)(1D)), ref _ic3563[1024]);
InvokeC(BIGs_1990, "say", ref _mc3581[420], Add(GetC(fr_3550, "x", ref _ic3563[1025]), ((V)(D2_3583))), ((V)((ToNum(GetC(fr_3550, "y", ref _ic3563[1026])) - 150D))), ((V)((Truthy(i_3551) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3550, "knock", ref _ic3563[1027]))) {
double F_3590 = 0;
double D2_3591 = 0;
F_3590 = 0.5;
D2_3591 = (ToNum(sd_3554) * (20D + (40D * ToNum(k_1943))));
if ((u_3561 < F_3590)) {
double a_3592 = 0;
a_3592 = (u_3561 / F_3590);
dx_3558 = ((V)((D2_3591 * (1D - ((1D - a_3592) * (1D - a_3592))))));
dy_3559 = ((V)(((((-(30D + (30D * ToNum(k_1943)))) * 4D) * a_3592) * (1D - a_3592))));
rot_3560 = ((V)(((ToNum(sd_3554) * 22D) * FdLibm.Sin((a_3592 * System.Math.PI)))));
Object_assign(E_3557, Lit(ref _sh[177], _ln[177], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3561 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3561 * 35D)))))), ((V)(((ToNum(sd_3554) * 260D) * a_3592))), ((V)((-0.3)))));
} else {
double q_3593 = 0;
q_3593 = (u_3561 - F_3590);
dx_3558 = ((V)(D2_3591));
if ((q_3593 < 0.45)) {
Object_assign(E_3557, Lit(ref _sh[178], _ln[178], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3593) * 9D))) * FdLibm.Cos((q_3593 * 30D))) + 0.04))), ((V)(((ToNum(sd_3554) * 260D) * Max(0D, (1D - (q_3593 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3593 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3593 < 1D)) {
double g_3594 = 0;
g_3594 = (q_3593 - 0.45);
Object_assign(E_3557, ((g_3594 < 0.15) ? Lit(ref _sh[179], _ln[179], ((V)((1D - (g_3594 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3594 < 0.42) ? Lit(ref _sh[180], _ln[180], ((V)((20D * FdLibm.Sin((((g_3594 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[181], _ln[181], ((V)((0.18 * (1D - ((g_3594 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3593 < 1.55)) {
Call(shakeOff_2075, V.Undef, fr_3550, ((V)((q_3593 - 1D))), E_3557);
} else {
Call(laugh_2076, V.Undef, fr_3550, ((V)((q_3593 - 1.55))), E_3557, i_3551);
}
}
}
}
} else {
double D2_3595 = 0;
D2_3595 = (ToNum(sd_3554) * (10D + (14D * ToNum(k_1943))));
if ((u_3561 < 0.1)) {
dx_3558 = ((V)((((D2_3595 * 0.4) * u_3561) / 0.1)));
Object_assign(E_3557, Lit(ref _sh[182], _ln[182], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3554))))));
} else {
if ((u_3561 < 0.6)) {
double a_3596 = 0;
a_3596 = ((u_3561 - 0.1) / 0.5);
dx_3558 = ((V)((D2_3595 * (0.4 + (0.6 * (1D - ((1D - a_3596) * (1D - a_3596))))))));
Object_assign(E_3557, Lit(ref _sh[183], _ln[183], ((V)((8D * FdLibm.Sin((Min(1D, (a_3596 * 1.6)) * System.Math.PI))))), ((V)(((a_3596 < 0.3) ? (-0.12) : (0.1 * (1D - a_3596))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3554)) * (1D - a_3596)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3561 < 1.15)) {
dx_3558 = ((V)(D2_3595));
Call(shakeOff_2075, V.Undef, fr_3550, ((V)((u_3561 - 0.6))), E_3557);
} else {
dx_3558 = ((V)(D2_3595));
Call(laugh_2076, V.Undef, fr_3550, ((V)((u_3561 - 1.15))), E_3557, i_3551);
}
}
}
}
}
pw_3582 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3561 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1943))));
Call(at_1988, V.Undef, GetC(fr_3550, "pud", ref _ic3563[1028]), Add(GetC(fr_3550, "x", ref _ic3563[1029]), ((V)((ToNum(dx_3558) * 0.5)))), Add(GetC(fr_3550, "y", ref _ic3563[1030]), ((V)(2D))), ((V)(((8D + (34D * pw_3582)) / 50D))), ((V)(((2D + (6D * pw_3582)) / 10D))));
}
}
if (Truthy(((GetC(fr_3550, "wetOn", ref _ic3563[1031]) is var _t3597 && !Truthy(_t3597) ? _t3597 : ((u_3561 >= 0D) ? V.True : V.False)) is var _t3598 && !Truthy(_t3598) ? _t3598 : ((CV_2001 < 1D) ? V.True : V.False)))) {
V w2_3599 = default;
w2_3599 = Call(cl_18, V.Undef, ((V)((u_3561 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3550, "slap", ref _ic3563[1032]), "setAttribute", ref _mc3581[421], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3599))) * ((u_3561 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3550, "slap", ref _ic3563[1035]), "setAttribute", ref _mc3581[422], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3550, "x", ref _ic3563[1033]), dx_3558))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3550, "y", ref _ic3563[1034]), dy_3559)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3599))))))).S(")").End())));
}
{
V PR_3600 = default;
PR_3600 = InvokeC(pre_1989, "friend", ref _mc3581[423], fr_3550, i_3551, t_3475, dt_3474);
if (Truthy(PR_3600)) {
V w_3601 = default;
V M_3602 = default;
w_3601 = GetC(PR_3600, "w", ref _ic3563[1036]);
M_3602 = NewObj(0).V;
{
foreach (V _k3603 in ForInKeys(GetC(PR_3600, "E", ref _ic3563[1037]))) {
V kk_3604 = default;
kk_3604 = _k3603;
SetK(M_3602, kk_3604, ((V)((ToNum(GetK(GetC(PR_3600, "E", ref _ic3563[1038]), kk_3604)) * (1D - ToNum(w_3601))))));
}
}
{
foreach (V _k3605 in ForInKeys(E_3557)) {
V kk_3606 = default;
kk_3606 = _k3605;
SetK(M_3602, kk_3606, Add((GetK(M_3602, kk_3606) is var _t3607 && Truthy(_t3607) ? _t3607 : ((V)(0D))), ((V)((ToNum(GetK(E_3557, kk_3606)) * ToNum(w_3601))))));
}
}
E_3557 = M_3602;
dx_3558 = Call(lerp_19, V.Undef, GetC(PR_3600, "dx", ref _ic3563[1039]), dx_3558, w_3601);
dy_3559 = Call(lerp_19, V.Undef, GetC(PR_3600, "dy", ref _ic3563[1040]), dy_3559, w_3601);
rot_3560 = Call(lerp_19, V.Undef, GetC(PR_3600, "rot", ref _ic3563[1041]), rot_3560, w_3601);
}
}
if (Truthy((BIGs_1990 is var _t3608 && !Truthy(_t3608) ? _t3608 : InvokeC(BIGs_1990, "own", ref _mc3581[424], fr_3550, t_3475)))) {
return default;
}
SetC(fr_3550, "dx", dx_3558, ref _ic3563[1042]);
InvokeC(c_3553, "pose", ref _mc3581[425], E_3557);
InvokeC(c_3553, "rot", ref _mc3581[426], rot_3560, ((V)(50D)), ((V)(92D)));
InvokeC(c_3553, "set", ref _mc3581[427], Add(GetC(fr_3550, "x", ref _ic3563[1043]), dx_3558), Add(GetC(fr_3550, "y", ref _ic3563[1044]), dy_3559), GetC(fr_3550, "size", ref _ic3563[1045]));
return default;
}, 2, "", true));
if (Truthy(((hit_1991 is var _t3609 && !Truthy(_t3609) ? _t3609 : (((ToNum(t_3475) - ToNum(hitAt_1982)) > Max(3300D, ((POP_2006 + ((CV_2001 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3610 && !Truthy(_t3610) ? _t3610 : (!(Truthy(GetC(st_854, "done", ref _ic3489[1046]))) ? V.True : V.False)))) {
SetC(st_854, "done", ((V)(1D)), ref _ic3489[1047]);
Call(pace_859, V.Undef, ((V)(6D)), ((V)(2D)));
InvokeC(ctx_752, "finish", ref _mc3483[429], Lit(ref _sh[184], _ln[184], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1944))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_854, "top", ref _ic3489[1048])))).S(" \u00b7 ").V(GetC(st_854, "boosts", ref _ic3489[1049])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__877, V.Undef, dt_3474, t_3475);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_875 = Fn((V _self3611, int _argc3612, V dt_3618, V t_3619, V _a3616, V _a3617, V[] _rest3613) => {
MC[] _mc3633 = _mc;
IC[] _ic3632 = _ic;
V fly_3620 = default;
V fk_3621 = default;
V A_3622 = default;
V B_3623 = default;
Tup ct_3624 = default;
double sx_3625 = 0;
double sy_3626 = 0;
Tup cam_3627 = default;
double fw_3628 = 0;
V zz_3629 = default;
V tr_3630 = default;
V gv_3631 = default;
if (_self3611.IsNullish) _self3611 = GlobalV;
fly_3620 = (SEqS(GetC(st_854, "phase", ref _ic3632[1050]), "fly") ? V.True : V.False);
fk_3621 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_854, "v", ref _ic3632[1051])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_854, "z", ((V)(Z0_847)), ref _ic3632[1052]);
SetC(st_854, "lc", ((V)(0D)), ref _ic3632[1053]);
if (!(Truthy(fly_3620))) {
SetC(st_854, "sc", GetC(st_854, "s", ref _ic3632[1054]), ref _ic3632[1055]);
} else {
SetC(st_854, "sc", Call(lerp_19, V.Undef, GetC(st_854, "sc", ref _ic3632[1056]), Add(LEN_57, ((V)(30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3618)) * 3D)))))), ref _ic3632[1057]);
}
A_3622 = (Truthy(fly_3620) ? C0_843 : RIDE0_845);
B_3623 = (Truthy(fly_3620) ? C1_844 : RIDE1_846);
ct_3624 = new Tup(Call(lerp_19, V.Undef, GetI(A_3622, 0), GetI(B_3623, 0), fk_3621), Call(lerp_19, V.Undef, GetI(A_3622, 1), GetI(B_3623, 1), fk_3621));
SetC(st_854, "cx", Call(lerp_19, V.Undef, GetC(st_854, "cx", ref _ic3632[1058]), ct_3624.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3618)) * 2.5)))))), ref _ic3632[1059]);
SetC(st_854, "cy", Call(lerp_19, V.Undef, GetC(st_854, "cy", ref _ic3632[1060]), ct_3624.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3618)) * 2.5)))))), ref _ic3632[1061]);
sx_3625 = 0D;
sy_3626 = 0D;
if (GtN(GetC(st_854, "shake", ref _ic3632[1062]), 0.2)) {
sx_3625 = (((ToNum(InvokeC(GV("Math", ref _ic3632[1063]), "random", ref _mc3633[430])) - 0.5) * 2D) * ToNum(GetC(st_854, "shake", ref _ic3632[1064])));
sy_3626 = (((ToNum(InvokeC(GV("Math", ref _ic3632[1065]), "random", ref _mc3633[431])) - 0.5) * 2D) * ToNum(GetC(st_854, "shake", ref _ic3632[1066])));
OpSetC(st_854, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3618)) * 7D)))), ref _ic3632[1067]);
}
if (((SEqS(GetC(st_854, "phase", ref _ic3632[1068]), "ride") || SEqS(GetC(st_854, "phase", ref _ic3632[1069]), "ramp")) && GtN(GetC(st_854, "v", ref _ic3632[1070]), 62D))) {
double a_3634 = 0;
a_3634 = (((ToNum(GetC(st_854, "v", ref _ic3632[1071])) - 62D) / 45D) * 1.4);
sx_3625 = (sx_3625 + ((ToNum(InvokeC(GV("Math", ref _ic3632[1072]), "random", ref _mc3633[432])) - 0.5) * a_3634));
sy_3626 = (sy_3626 + ((ToNum(InvokeC(GV("Math", ref _ic3632[1073]), "random", ref _mc3633[433])) - 0.5) * a_3634));
}
SetC(st_854, "hc", Call(lerp_19, V.Undef, (GetC(st_854, "hc", ref _ic3632[1074]) is var _t3635 && Truthy(_t3635) ? _t3635 : ((V)(0D))), ((V)((SEqS(GetC(st_854, "phase", ref _ic3632[1076]), "ride") ? (0.7 * ToNum(GetC(st_854, "ha", ref _ic3632[1075]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3618)) * 12D)))))), ref _ic3632[1077]);
cam_3627 = CallT(Wp_29, V.Undef, GetC(st_854, "sc", ref _ic3632[1078]), GetC(st_854, "lc", ref _ic3632[1079]), Add(((V)((ToNum(Call(HS_64, V.Undef, GetC(st_854, "sc", ref _ic3632[1080]))) - (0.15 * SH_48)))), GetC(st_854, "hc", ref _ic3632[1081])));
fw_3628 = (58D * ToNum((GetC(st_854, "sur", ref _ic3632[1082]) is var _t3636 && Truthy(_t3636) ? _t3636 : ((V)(0D)))));
SetC(st_854, "tx", ((V)((ToNum(Add(Add(GetC(st_854, "cx", ref _ic3632[1083]), ((V)(sx_3625))), ((V)((ToNum(F_26.Get(0)) * fw_3628))))) - (ToNum(GetC(st_854, "z", ref _ic3632[1084])) * ToNum(cam_3627.Get(0)))))), ref _ic3632[1085]);
SetC(st_854, "ty", ((V)((ToNum(Add(Add(GetC(st_854, "cy", ref _ic3632[1086]), ((V)(sy_3626))), ((V)((ToNum(F_26.Get(1)) * fw_3628))))) - (ToNum(GetC(st_854, "z", ref _ic3632[1087])) * ToNum(cam_3627.Get(1)))))), ref _ic3632[1088]);
zz_3629 = InvokeC(GetC(st_854, "z", ref _ic3632[1089]), "toFixed", ref _mc3633[434], ((V)(5D)));
tr_3630 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3629).S(" 0 0 ").V(zz_3629).S(" ").V(Call(r2_20, V.Undef, GetC(st_854, "tx", ref _ic3632[1090]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_854, "ty", ref _ic3632[1091]))).S(")").End()));
InvokeC(wB_764, "setAttribute", ref _mc3633[435], ((V)("transform")), tr_3630);
InvokeC(wF_774, "setAttribute", ref _mc3633[436], ((V)("transform")), tr_3630);
InvokeC(wL_759, "setAttribute", ref _mc3633[437], ((V)("transform")), tr_3630);
gv_3631 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_64, V.Undef, GetC(st_854, "sc", ref _ic3632[1092]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3631, GetC(st_854, "gv", ref _ic3632[1093]))) {
SetC(st_854, "gv", gv_3631, ref _ic3632[1094]);
SetC(GetC(skyR_763, "style", ref _ic3632[1095]), "display", ((V)((GeN(gv_3631, 1D) ? "none" : ""))), ref _ic3632[1096]);
InvokeC(skyR_763, "setAttribute", ref _mc3633[438], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3631))))));
SetC(GetC(wL_759, "style", ref _ic3632[1097]), "display", ((V)((LeN(gv_3631, 0D) ? "none" : ""))), ref _ic3632[1098]);
SetC(GetC(gLawnNear_779, "style", ref _ic3632[1099]), "display", ((V)((LeN(gv_3631, 0D) ? "none" : ""))), ref _ic3632[1100]);
InvokeC(gLawnNear_779, "setAttribute", ref _mc3633[439], ((V)("opacity")), gv_3631);
}
Call(ensure_807, V.Undef, GetC(st_854, "sc", ref _ic3632[1101]), GetC(st_854, "z", ref _ic3632[1102]));
Call(feed_819, V.Undef, GetC(st_854, "sc", ref _ic3632[1103]), GetC(st_854, "z", ref _ic3632[1104]));
return default;
}, 2, "camera", false);
place_876 = Fn((V _self3637, int _argc3638, V t_3644, V dt_3645, V _a3642, V _a3643, V[] _rest3639) => {
MC[] _mc3655 = _mc;
IC[] _ic3654 = _ic;
V gh_3646 = default;
V gp_3647 = default;
double air_3648 = 0;
V ride_3649 = default;
double bob_3650 = 0;
Tup p_3651 = default;
double nI_3652 = 0;
double nN_3653 = 0;
if (_self3637.IsNullish) _self3637 = GlobalV;
gh_3646 = (SEqS(GetC(st_854, "phase", ref _ic3654[1108]), "fly") ? (Lt(GetC(st_854, "s", ref _ic3654[1106]), LEN_57) ? Call(HS_64, V.Undef, GetC(st_854, "s", ref _ic3654[1105])) : ((V)(0D))) : Call(HS_64, V.Undef, GetC(st_854, "s", ref _ic3654[1107])));
gp_3647 = Call(Wp_29, V.Undef, GetC(st_854, "s", ref _ic3654[1109]), GetC(st_854, "l", ref _ic3654[1110]), gh_3646);
air_3648 = (ToNum(GetC(st_854, "h", ref _ic3654[1111])) - ToNum(gh_3646));
InvokeC(meSh_784, "setAttribute", ref _mc3655[440], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3647)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3654[1112])).S(") scale(").V(Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)((1D - (air_3648 / 300D)))), ((V)(0.5)), ((V)(1D))))).S(" 1)").End())));
InvokeC(meSh_784, "setAttribute", ref _mc3655[441], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3648 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
riderD_786 = Add(CallT(Wp_29, V.Undef, GetC(st_854, "s", ref _ic3654[1113]), GetC(st_854, "l", ref _ic3654[1114]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3656 in new JsIter(stands_785)) {
V o_3657 = default;
o_3657 = _k3656;
V fr_3658 = default;
fr_3658 = (Gt(GetC(o_3657, "d", ref _ic3654[1115]), riderD_786) ? V.True : V.False);
if (!SEq(fr_3658, GetC(o_3657, "fr", ref _ic3654[1116]))) {
Call(sortIn_787, V.Undef, o_3657, fr_3658);
}
}
}
ride_3649 = ((SEqS(GetC(st_854, "phase", ref _ic3654[1117]), "ride") || SEqS(GetC(st_854, "phase", ref _ic3654[1118]), "ramp")) ? V.True : V.False);
bob_3650 = (Truthy((ride_3649 is var _t3659 && !Truthy(_t3659) ? _t3659 : (LeN(GetC(st_854, "ha", ref _ic3654[1120]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3644) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_854, "v", ref _ic3654[1119])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3651 = CallT(scr_855, V.Undef, GetC(st_854, "s", ref _ic3654[1121]), GetC(st_854, "l", ref _ic3654[1122]), GetC(st_854, "h", ref _ic3654[1123]));
InvokeC(me_842, "set", ref _mc3655[442], p_3651.Get(0), Add(p_3651.Get(1), ((V)(((5D + bob_3650) * ToNum(GetC(st_854, "z", ref _ic3654[1124])))))), ((V)((K_52 * ToNum(GetC(st_854, "z", ref _ic3654[1125]))))));
InvokeC(me_842, "rot", ref _mc3655[443], (SEqS(GetC(st_854, "phase", ref _ic3654[1133]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_854, "vh", ref _ic3654[1126]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_854, "phase", ref _ic3654[1132]), "ramp") ? (((-(ToNum(Call(HS_64, V.Undef, GetC(st_854, "s", ref _ic3654[1127]))) - SH_48)) / RH_47) * 16D) : (((SEqS(GetC(st_854, "phase", ref _ic3654[1129]), "ride") && GtN(GetC(st_854, "s", ref _ic3654[1130]), SD0_54)) && LtN(GetC(st_854, "s", ref _ic3654[1131]), DS1_63)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_854, "s", ref _ic3654[1128])) - SD0_54)) / (DS1_63 - SD0_54)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_854, "phase", ref _ic3654[1134]), "fly") && GeN(GetC(st_854, "lipV", ref _ic3654[1135]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3649 is var _t3660 && !Truthy(_t3660) ? _t3660 : (LeN(GetC(st_854, "ha", ref _ic3654[1136]), 1D) ? V.True : V.False)) is var _t3661 && !Truthy(_t3661) ? _t3661 : (GtN(GetC(st_854, "v", ref _ic3654[1137]), 42D) ? V.True : V.False)))) {
OpSetC(st_854, "trail", 1, dt_3645, ref _ic3654[1138]);
if (LeN(GetC(st_854, "trail", ref _ic3654[1139]), 0D)) {
Tup q_3662 = default;
SetC(st_854, "trail", ((V)((GtN(GetC(st_854, "v", ref _ic3654[1141]), 85D) ? 0.045 : (GtN(GetC(st_854, "v", ref _ic3654[1140]), 65D) ? 0.056 : 0.07)))), ref _ic3654[1142]);
q_3662 = CallT(scr_855, V.Undef, ((V)((ToNum(GetC(st_854, "s", ref _ic3654[1143])) - 14D))), GetC(st_854, "l", ref _ic3654[1144]), GetC(st_854, "h", ref _ic3654[1145]));
Invoke(ctx_752, "burst", q_3662.Get(0), ((V)((ToNum(q_3662.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_854, "v", ref _ic3654[1146]), 80D) ? 1D : 0D)) + (GtN((GetC(st_854, "nitro", ref _ic3654[1147]) is var _t3663 && Truthy(_t3663) ? _t3663 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[185], _ln[185], ((V)((60D + (ToNum(GetC(st_854, "v", ref _ic3654[1148])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
Call(goldGlow_815, V.Undef, t_3644, dt_3645);
if (Truthy(GetLen(flung_816))) {
Call(flingAll_818, V.Undef, dt_3645);
}
nI_3652 = (Truthy(ride_3649) ? Max((ToNum((GetC(st_854, "nitro", ref _ic3654[1149]) is var _t3664 && Truthy(_t3664) ? _t3664 : ((V)(0D)))) * ToNum((GetC(st_854, "nk", ref _ic3654[1150]) is var _t3665 && Truthy(_t3665) ? _t3665 : ((V)(0D))))), (1.5 * ToNum(GetC(st_854, "sur", ref _ic3654[1151])))) : 0D);
nN_3653 = (GtN(GetC(st_854, "sur", ref _ic3654[1152]), 0.02) ? 16D : 9D);
if ((nI_3652 > 0.02)) {
V nO_3666 = default;
if (!(Truthy(GetC(st_854, "nS", ref _ic3654[1153])))) {
SetC(st_854, "nS", Arr(), ref _ic3654[1154]);
}
while (LtN(GetLen(GetC(st_854, "nS", ref _ic3654[1155])), 16D)) {
PushC(GetC(st_854, "nS", ref _ic3654[1160]), ref _mc3655[447], Lit(ref _sh[186], _ln[186], Add(Add(GetC(st_854, "s", ref _ic3654[1156]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3654[1157]), "random", ref _mc3655[444])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3654[1158]), "random", ref _mc3655[445])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3654[1159]), "random", ref _mc3655[446])) * 90D))))));
}
nO_3666 = Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3652 * 1.6))))));
InvokeC(GetC(st_854, "nS", ref _ic3654[1183]), "forEach", ref _mc3655[453], Fn((V _arrowThis3675, int _argc3667, V q_3673, V i_3674, V _a3671, V _a3672, V[] _rest3668) => {
MC[] _mc3680 = _mc;
IC[] _ic3681 = _ic;
Tup a_3676 = default;
Tup b_3677 = default;
double ex_3678 = 0;
double ey_3679 = 0;
if (GeN(i_3674, nN_3653)) {
InvokeC(GetK(nStreak_834, i_3674), "setAttribute", ref _mc3680[448], ((V)("opacity")), ((V)(0D)));
return default;
}
OpSetC(q_3673, "s", 1, ((V)((((ToNum(Add(GetC(st_854, "v", ref _ic3681[1161]), ((V)((60D * ToNum(GetC(st_854, "sur", ref _ic3681[1162]))))))) * KV_40) * 0.9) * ToNum(dt_3645)))), ref _ic3681[1163]);
if ((LtN(GetC(q_3673, "s", ref _ic3681[1164]), (ToNum(GetC(st_854, "s", ref _ic3681[1165])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3673, "l", ref _ic3681[1166])) - ToNum(GetC(st_854, "l", ref _ic3681[1167])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3673, "s", ref _ic3681[1168])) - ToNum(GetC(st_854, "s", ref _ic3681[1169])))) < 60D)))) {
SetC(q_3673, "s", Add(Add(GetC(st_854, "s", ref _ic3681[1170]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3681[1171]), "random", ref _mc3680[449])) * 450D)))), ref _ic3681[1172]);
SetC(q_3673, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3681[1173]), "random", ref _mc3680[450])) * 2D) - 1D) * 0.92))), ref _ic3681[1174]);
}
a_3676 = CallT(scr_855, V.Undef, GetC(q_3673, "s", ref _ic3681[1175]), GetC(q_3673, "l", ref _ic3681[1176]), Add(Call(HS_64, V.Undef, GetC(q_3673, "s", ref _ic3681[1177])), ((V)(1D))));
b_3677 = CallT(scr_855, V.Undef, Add(GetC(q_3673, "s", ref _ic3681[1178]), ((V)((ToNum(GetC(q_3673, "n", ref _ic3681[1179])) * (0.6 + nI_3652))))), GetC(q_3673, "l", ref _ic3681[1180]), Add(Call(HS_64, V.Undef, Add(GetC(q_3673, "s", ref _ic3681[1181]), GetC(q_3673, "n", ref _ic3681[1182]))), ((V)(1D))));
ex_3678 = (ToNum(b_3677.Get(0)) - ToNum(a_3676.Get(0)));
ey_3679 = (ToNum(b_3677.Get(1)) - ToNum(a_3676.Get(1)));
InvokeC(GetK(nStreak_834, i_3674), "setAttribute", ref _mc3680[451], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, a_3676.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3676.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ey_3679, ex_3678) * 57.2958))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((Hypot(ex_3678, ey_3679) / 100D))))).S(" 1)").End())));
InvokeC(GetK(nStreak_834, i_3674), "setAttribute", ref _mc3680[452], ((V)("opacity")), nO_3666);
return default;
}, 2, "", true));
SetC(st_854, "nOn", ((V)(1D)), ref _ic3654[1184]);
} else {
if (Truthy(GetC(st_854, "nOn", ref _ic3654[1185]))) {
SetC(st_854, "nOn", ((V)(0D)), ref _ic3654[1186]);
InvokeC(nStreak_834, "forEach", ref _mc3655[455], Fn((V _arrowThis3689, int _argc3682, V e_3688, V _a3685, V _a3686, V _a3687, V[] _rest3683) => {
MC[] _mc3690 = _mc;
return InvokeC(e_3688, "setAttribute", ref _mc3690[454], ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
}
if (Truthy((ride_3649 is var _t3691 && !Truthy(_t3691) ? _t3691 : (GtN(GetC(st_854, "sur", ref _ic3654[1187]), 0.02) ? V.True : V.False)))) {
Tup m_3692 = default;
double bl_3693 = 0;
m_3692 = CallT(scr_855, V.Undef, GetC(st_854, "s", ref _ic3654[1188]), GetC(st_854, "l", ref _ic3654[1189]), Add(GetC(st_854, "h", ref _ic3654[1190]), ((V)(26D))));
bl_3693 = ((LtN(GetC(st_854, "inv", ref _ic3654[1191]), 0.8) && ((System.Math.Floor((ToNum(GetC(st_854, "inv", ref _ic3654[1192])) * 11D)) % 2D) == 0D)) ? 0.25 : 1D);
InvokeC(gAura_772, "setAttribute", ref _mc3655[456], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, m_3692.Get(0))).S(" ").V(Call(r2_20, V.Undef, m_3692.Get(1))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (0.05 * FdLibm.Sin((ToNum(t_3644) / 60D)))))))).S(")").End())));
InvokeC(gAura_772, "setAttribute", ref _mc3655[457], ((V)("opacity")), (GtN(GetC(st_854, "inv", ref _ic3654[1194]), 0D) ? Call(r2_20, V.Undef, ((V)((bl_3693 * Min(1D, (ToNum(GetC(st_854, "sur", ref _ic3654[1193])) * 1.6)))))) : ((V)(0D))));
SetC(st_854, "gOn", ((V)(1D)), ref _ic3654[1195]);
} else {
if (Truthy(GetC(st_854, "gOn", ref _ic3654[1196]))) {
SetC(st_854, "gOn", ((V)(0D)), ref _ic3654[1197]);
InvokeC(gAura_772, "setAttribute", ref _mc3655[458], ((V)("opacity")), ((V)(0D)));
}
}
if (Truthy((ride_3649 is var _t3694 && !Truthy(_t3694) ? _t3694 : ((GtN(GetC(st_854, "boostT", ref _ic3654[1198]), 0D) || GtN(GetC(st_854, "inv", ref _ic3654[1199]), 0D)) ? V.True : V.False)))) {
OpSetC(st_854, "sparkT", 1, dt_3645, ref _ic3654[1200]);
if (LeN(GetC(st_854, "sparkT", ref _ic3654[1201]), 0D)) {
Tup q_3695 = default;
SetC(st_854, "sparkT", ((V)(0.05)), ref _ic3654[1202]);
q_3695 = CallT(scr_855, V.Undef, ((V)((ToNum(GetC(st_854, "s", ref _ic3654[1203])) - 10D))), GetC(st_854, "l", ref _ic3654[1204]), Add(GetC(st_854, "h", ref _ic3654[1205]), ((V)(20D))));
Invoke(ctx_752, "burst", q_3695.Get(0), q_3695.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[187], _ln[187], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__877 = Fn((V _self3696, int _argc3697, V dt_3703, V t_3704, V _a3701, V _a3702, V[] _rest3698) => {
MC[] _mc3712 = _mc;
IC[] _ic3711 = _ic;
V v_3705 = default;
V go_3706 = default;
V sk_3707 = default;
double spd_3708 = 0;
double n_3709 = 0;
Tup me0_3710 = default;
if (_self3696.IsNullish) _self3696 = GlobalV;
v_3705 = GetC(st_854, "v", ref _ic3711[1206]);
Call(meter_833, V.Undef, v_3705);
SetC(GetC(hud_783, "style", ref _ic3711[1208]), "opacity", ((V)((SEqS(GetC(st_854, "phase", ref _ic3711[1207]), "ready") ? 0D : 1D))), ref _ic3711[1209]);
if ((SEqS(GetC(st_854, "phase", ref _ic3711[1210]), "ride") || SEqS(GetC(st_854, "phase", ref _ic3711[1211]), "ramp"))) {
InvokeC(ctx_752, "timer", ref _mc3712[459], ((V)(JsStrBuf.Begin().N(Max(0D, (System.Math.Ceiling(((ToNum(LEN_57) - ToNum(GetC(st_854, "s", ref _ic3711[1212]))) / 144D)) * 10D))).S(" m").End())));
} else {
if ((SEqS(GetC(st_854, "phase", ref _ic3711[1213]), "ready") || SEqS(GetC(st_854, "phase", ref _ic3711[1214]), "pool"))) {
InvokeC(ctx_752, "timer", ref _mc3712[460], ((V)("")));
}
}
if (SEqS(GetC(st_854, "phase", ref _ic3711[1215]), "pool")) {
return default;
}
go_3706 = (((SEqS(GetC(st_854, "phase", ref _ic3711[1216]), "ride") || SEqS(GetC(st_854, "phase", ref _ic3711[1217]), "ramp")) || SEqS(GetC(st_854, "phase", ref _ic3711[1218]), "fly")) ? V.True : V.False);
sk_3707 = (Truthy(go_3706) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3705) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3708 = (((ToNum(v_3705) * KV_40) * ToNum(GetC(st_854, "z", ref _ic3711[1219]))) * 1.7);
n_3709 = Round((6D + (12D * ToNum(sk_3707))));
me0_3710 = CallT(scr_855, V.Undef, GetC(st_854, "s", ref _ic3711[1220]), GetC(st_854, "l", ref _ic3711[1221]), Add(GetC(st_854, "h", ref _ic3711[1222]), ((V)(30D))));
InvokeC(lines_836, "forEach", ref _mc3712[468], Fn((V _arrowThis3721, int _argc3713, V q_3719, V i_3720, V _a3717, V _a3718, V[] _rest3714) => {
MC[] _mc3725 = _mc;
IC[] _ic3724 = _ic;
V on_3722 = default;
double len_3723 = 0;
on_3722 = ((LtN(i_3720, n_3709) && GtN(sk_3707, 0D)) ? V.True : V.False);
OpSetC(q_3719, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3708) * ToNum(dt_3703)) * ToNum(GetC(q_3719, "n", ref _ic3724[1223]))))), ref _ic3724[1224]);
OpSetC(q_3719, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3708) * ToNum(dt_3703)) * ToNum(GetC(q_3719, "n", ref _ic3724[1225]))))), ref _ic3724[1226]);
if ((((LtN(GetC(q_3719, "x", ref _ic3724[1227]), (-120D)) || LtN(GetC(q_3719, "y", ref _ic3724[1228]), (-120D))) || Gt(GetC(q_3719, "x", ref _ic3724[1229]), Add(W_755, ((V)(200D))))) || Gt(GetC(q_3719, "y", ref _ic3724[1230]), Add(H_756, ((V)(200D)))))) {
if (Truthy(GetC(q_3719, "near", ref _ic3724[1231]))) {
SetC(q_3719, "x", Add(Add(me0_3710.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3724[1232]), "random", ref _mc3725[461])) * 160D)))), ref _ic3724[1233]);
SetC(q_3719, "y", ((V)(((ToNum(me0_3710.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3724[1234]), "random", ref _mc3725[462])) * 80D)))), ref _ic3724[1235]);
} else {
SetC(q_3719, "x", ((V)((ToNum(W_755) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3724[1236]), "random", ref _mc3725[463])) * 0.9))))), ref _ic3724[1237]);
SetC(q_3719, "y", ((V)((ToNum(H_756) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3724[1238]), "random", ref _mc3725[464])) * 1.05))))), ref _ic3724[1239]);
if (((Lt(GetC(q_3719, "x", ref _ic3724[1240]), W_755) && Lt(GetC(q_3719, "y", ref _ic3724[1241]), H_756)) && LtN(InvokeC(GV("Math", ref _ic3724[1242]), "random", ref _mc3725[465]), 0.6))) {
SetC(q_3719, "x", Add(W_755, ((V)(20D))), ref _ic3724[1243]);
}
}
}
len_3723 = ((24D + (120D * ToNum(sk_3707))) * ToNum(GetC(q_3719, "n", ref _ic3724[1244])));
InvokeC(GetC(q_3719, "e", ref _ic3724[1247]), "setAttribute", ref _mc3725[466], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3719, "x", ref _ic3724[1245]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3719, "y", ref _ic3724[1246]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3723))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3723))))).End())));
InvokeC(GetC(q_3719, "e", ref _ic3724[1249]), "setAttribute", ref _mc3725[467], ((V)("opacity")), (Truthy(on_3722) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3719, "near", ref _ic3724[1248])) ? 0.85 : 0.6) * ToNum(sk_3707))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3726 = default;
V NOTUBE_3727 = default;
mk0_3726 = GetC(ctx_752, "creature", ref _ic3728[1250]);
NOTUBE_3727 = Fn((V _arrowThis3736, int _argc3729, V I_3735, V _a3732, V _a3733, V _a3734, V[] _rest3730) => {
IC[] _ic3743 = _ic;
V D_3737 = default;
V SMf_3738 = default;
double RT_3739 = 0;
V kx_3740 = default;
double pawY_3741 = 0;
V last_3742 = default;
D_3737 = (I_3735 is var _t3744 && !Truthy(_t3744) ? _t3744 : GetC(I_3735, "D", ref _ic3743[1251]));
if (Truthy((((!(Truthy(D_3737)) || !(Truthy(GetC(D_3737, "arms", ref _ic3743[1252])))) ? V.True : V.False) is var _t3745 && Truthy(_t3745) ? _t3745 : GetC(D_3737, "wing", ref _ic3743[1253])))) {
return V.Null;
}
SMf_3738 = Fn((V _arrowThis3753, int _argc3746, V x_3752, V _a3749, V _a3750, V _a3751, V[] _rest3747) => {
x_3752 = ((V)(Max(0D, Min(1D, ToNum(x_3752)))));
return ((V)(((ToNum(x_3752) * ToNum(x_3752)) * (3D - (2D * ToNum(x_3752))))));
return default;
}, 1, "", true);
RT_3739 = 7.2;
kx_3740 = (Truthy(GetC(I_3735, "mapHand", ref _ic3743[1257])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3737, "arms", ref _ic3743[1254]), 0), "e", ref _ic3743[1255]), 0)))) / 18D)))) : (GetC(I_3735, "hkx", ref _ic3743[1256]) is var _t3754 && Truthy(_t3754) ? _t3754 : ((V)(1D))));
pawY_3741 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3737, "arms", ref _ic3743[1258]), 0), "e", ref _ic3743[1259]), 1), GetI(GetC(GetI(GetC(D_3737, "arms", ref _ic3743[1260]), 1), "e", ref _ic3743[1261]), 1))) / 2D);
last_3742 = NewObj(0).V;
return Fn((V _arrowThis3762, int _argc3755, V p_3761, V _a3758, V _a3759, V _a3760, V[] _rest3756) => {
MC[] _mc3775 = _mc;
IC[] _ic3764 = _ic;
V LP_3763 = default;
if (Truthy((GetC(I_3735, "E", ref _ic3764[1262]) is var _t3765 && !Truthy(_t3765) ? _t3765 : GetC(GetC(I_3735, "E", ref _ic3764[1263]), "armT", ref _ic3764[1264])))) {
InvokeC(GetC(GetC(I_3735, "E", ref _ic3764[1269]), "armT", ref _ic3764[1270]), "forEach", ref _mc3775[469], Fn((V _arrowThis3773, int _argc3766, V e_3772, V _a3769, V _a3770, V _a3771, V[] _rest3767) => {
IC[] _ic3774 = _ic;
if (!SEqS(GetC(GetC(e_3772, "style", ref _ic3774[1265]), "display", ref _ic3774[1266]), "none")) {
SetC(GetC(e_3772, "style", ref _ic3774[1267]), "display", ((V)("none")), ref _ic3774[1268]);
}
return default;
}, 1, "", true));
}
p_3761 = Object_assign(NewObj(0).V, (p_3761 is var _t3776 && Truthy(_t3776) ? _t3776 : NewObj(0).V));
LP_3763 = (GetC(I_3735, "lastP", ref _ic3764[1271]) is var _t3777 && Truthy(_t3777) ? _t3777 : NewObj(0).V);
InvokeC(GetC(D_3737, "arms", ref _ic3764[1284]), "forEach", ref _mc3775[471], Fn((V _arrowThis3785, int _argc3778, V a_3784, V _a3781, V _a3782, V _a3783, V[] _rest3779) => {
MC[] _mc3816 = _mc;
IC[] _ic3806 = _ic;
V Lf_3786 = default;
V kA_3787 = default;
V kX_3788 = default;
V kY_3789 = default;
double av_3790 = 0;
double wr_3791 = 0;
double ang_3792 = 0;
double cs_3793 = 0;
double sn_3794 = 0;
V px_3795 = default;
V py_3796 = default;
double vx_3797 = 0;
double vy_3798 = 0;
double cx_3799 = 0;
V cy_3800 = default;
double sx_3801 = 0;
V sy_3802 = default;
double dx_3803 = 0;
double dy_3804 = 0;
double L_3805 = 0;
Lf_3786 = (LtN(GetC(a_3784, "side", ref _ic3806[1272]), 0D) ? V.True : V.False);
kA_3787 = ((V)((Truthy(Lf_3786) ? "armL" : "armR")));
kX_3788 = ((V)((Truthy(Lf_3786) ? "hLx" : "hRx")));
kY_3789 = ((V)((Truthy(Lf_3786) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3761, kX_3788) is var _t3807 && Truthy(_t3807) ? _t3807 : GetK(p_3761, kY_3789)))) {
return default;
}
av_3790 = (ToNum(Add((GetK(p_3761, kA_3787) is var _t3808 && Truthy(_t3808) ? _t3808 : ((V)(0D))), (GetK(LP_3763, kA_3787) is var _t3809 && Truthy(_t3809) ? _t3809 : ((V)(0D))))) - ToNum((GetK(last_3742, kA_3787) is var _t3810 && Truthy(_t3810) ? _t3810 : ((V)(0D)))));
wr_3791 = H3811((System.Math.Abs(av_3790) / 45D));
ang_3792 = ((((Truthy(Lf_3786) ? av_3790 : (-av_3790)) + (((Truthy(Lf_3786) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3784, "e", ref _ic3806[1273]), 4))) * wr_3791)) * System.Math.PI) / 180D);
cs_3793 = FdLibm.Cos(ang_3792);
sn_3794 = FdLibm.Sin(ang_3792);
px_3795 = GetI(GetC(a_3784, "pivot", ref _ic3806[1274]), 0);
py_3796 = GetI(GetC(a_3784, "pivot", ref _ic3806[1275]), 1);
vx_3797 = (ToNum(GetI(GetC(a_3784, "e", ref _ic3806[1276]), 0)) - ToNum(px_3795));
vy_3798 = (ToNum(GetI(GetC(a_3784, "e", ref _ic3806[1277]), 1)) - ToNum(py_3796));
cx_3799 = (((ToNum(Add(px_3795, ((V)((vx_3797 * cs_3793))))) - (vy_3798 * sn_3794)) + (ToNum((GetC(I_3735, "ed", ref _ic3806[1278]) is var _t3812 && Truthy(_t3812) ? _t3812 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3735, "mapHand", ref _ic3806[1280])) ? ((ToNum(GetC(a_3784, "side", ref _ic3806[1279])) * 7D) * wr_3791) : 0D));
cy_3800 = Add(Add(py_3796, ((V)((vx_3797 * sn_3794)))), ((V)((vy_3798 * cs_3793))));
sx_3801 = (ToNum(px_3795) - (ToNum(GetC(a_3784, "side", ref _ic3806[1281])) * 1.2));
sy_3802 = Add(py_3796, ((V)(1.5)));
dx_3803 = (cx_3799 - sx_3801);
dy_3804 = (ToNum(cy_3800) - ToNum(sy_3802));
L_3805 = Hypot(dx_3803, dy_3804);
if ((L_3805 > RT_3739)) {
double f_3813 = 0;
double ox_3814 = 0;
double oy_3815 = 0;
f_3813 = (RT_3739 / L_3805);
ox_3814 = ((sx_3801 + (dx_3803 * f_3813)) - cx_3799);
oy_3815 = (ToNum(Add(sy_3802, ((V)((dy_3804 * f_3813))))) - ToNum(cy_3800));
SetK(p_3761, kX_3788, ((V)((ox_3814 / ToNum(kx_3740)))));
SetK(p_3761, kY_3789, ((V)((Truthy((GetC(I_3735, "mapHand", ref _ic3806[1282]) is var _t3817 && !Truthy(_t3817) ? _t3817 : GetC(I_3735, "toM", ref _ic3806[1283]))) ? (ToNum(GetI(InvokeC(I_3735, "toM", ref _mc3816[470], ((V)(0D)), ((V)((pawY_3741 + oy_3815)))), 1)) - 76D) : oy_3815))));
}
return default;
}, 1, "", true));
last_3742 = Lit(ref _sh[188], _ln[188], (GetC(p_3761, "armL", ref _ic3764[1285]) is var _t3818 && Truthy(_t3818) ? _t3818 : ((V)(0D))), (GetC(p_3761, "armR", ref _ic3764[1286]) is var _t3819 && Truthy(_t3819) ? _t3819 : ((V)(0D))));
return p_3761;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_752, "creature", Fn((V _arrowThis3828, int _argc3820, V k_3826, V o_3827, V _a3824, V _a3825, V[] _rest3821) => {
MC[] _mc3830 = _mc;
IC[] _ic3831 = _ic;
V c_3829 = default;
c_3829 = InvokeC(mk0_3726, "call", ref _mc3830[472], ctx_752, k_3826, o_3827);
if (Truthy(((GetC(c_3829, "I", ref _ic3831[1287]) is var _t3832 && !Truthy(_t3832) ? _t3832 : GetC(GetC(c_3829, "I", ref _ic3831[1288]), "D", ref _ic3831[1289])) is var _t3833 && !Truthy(_t3833) ? _t3833 : GetC(GetC(GetC(c_3829, "I", ref _ic3831[1290]), "D", ref _ic3831[1291]), "wing", ref _ic3831[1292])))) {
V p0_3834 = default;
double ph_3835 = 0;
p0_3834 = InvokeC(GetC(c_3829, "pose", ref _ic3831[1293]), "bind", ref _mc3830[473], c_3829);
ph_3835 = (ToNum(InvokeC(GV("Math", ref _ic3831[1294]), "random", ref _mc3830[474])) * 6D);
SetC(c_3829, "pose", Fn((V _arrowThis3843, int _argc3836, V p_3842, V _a3839, V _a3840, V _a3841, V[] _rest3837) => {
MC[] _mc3847 = _mc;
IC[] _ic3844 = _ic;
if (Truthy((p_3842 is var _t3845 && !Truthy(_t3845) ? _t3845 : ((GtN(GetC(p_3842, "armL", ref _ic3844[1295]), 115D) || GtN(GetC(p_3842, "armR", ref _ic3844[1296]), 115D)) ? V.True : V.False)))) {
double f_3846 = 0;
f_3846 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3844[1297]), "now", ref _mc3847[475])) / 1000D) * 26D) + ph_3835))));
p_3842 = Object_assign(NewObj(0).V, p_3842);
if (GtN(GetC(p_3842, "armL", ref _ic3844[1298]), 115D)) {
SetC(p_3842, "armL", ((V)(f_3846)), ref _ic3844[1299]);
}
if (GtN(GetC(p_3842, "armR", ref _ic3844[1300]), 115D)) {
SetC(p_3842, "armR", ((V)(f_3846)), ref _ic3844[1301]);
}
}
return Call(p0_3834, V.Undef, p_3842);
return default;
}, 1, "", true), ref _ic3831[1302]);
} else {
V NT_3848 = default;
NT_3848 = (Truthy(GetC(c_3829, "I", ref _ic3831[1304])) ? Call(NOTUBE_3727, V.Undef, GetC(c_3829, "I", ref _ic3831[1303])) : V.Null);
if (Truthy(NT_3848)) {
V p0_3849 = default;
p0_3849 = InvokeC(GetC(c_3829, "pose", ref _ic3831[1305]), "bind", ref _mc3830[476], c_3829);
SetC(c_3829, "pose", Fn((V _arrowThis3857, int _argc3850, V p_3856, V _a3853, V _a3854, V _a3855, V[] _rest3851) => {
return Call(p0_3849, V.Undef, Call(NT_3848, V.Undef, p_3856));
}, 1, "", true), ref _ic3831[1306]);
if (Truthy((GetC(GetC(c_3829, "I", ref _ic3831[1307]), "E", ref _ic3831[1308]) is var _t3858 && !Truthy(_t3858) ? _t3858 : GetC(GetC(GetC(c_3829, "I", ref _ic3831[1309]), "E", ref _ic3831[1310]), "armT", ref _ic3831[1311])))) {
InvokeC(GetC(GetC(GetC(c_3829, "I", ref _ic3831[1314]), "E", ref _ic3831[1315]), "armT", ref _ic3831[1316]), "forEach", ref _mc3830[477], Fn((V _arrowThis3866, int _argc3859, V e_3865, V _a3862, V _a3863, V _a3864, V[] _rest3860) => {
IC[] _ic3867 = _ic;
return SetC(GetC(e_3865, "style", ref _ic3867[1312]), "display", ((V)("none")), ref _ic3867[1313]);
}, 1, "", true));
}
}
}
return c_3829;
return default;
}, 2, "", true), ref _ic3728[1317]);
}
{ V _t3868 = ctx_752;
if (_t3868.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3868));
{ V _t3869 = Get(_t3868, "bg");
bg_753 = _t3869; }
{ V _t3870 = Get(_t3868, "fg");
fg_754 = _t3870; }
{ V _t3871 = Get(_t3868, "W");
W_755 = _t3871; }
{ V _t3872 = Get(_t3868, "H");
H_756 = _t3872; } }
Call(css_91, V.Undef);
look_757 = (GetC(GetC(ctx_752, "G", ref _ic3728[1318]), "_opt", ref _ic3728[1319]) is var _t3873 && Truthy(_t3873) ? _t3873 : ((V)("orange")));
Call(setLen_60, V.Undef, GetC(GetC(ctx_752, "G", ref _ic3728[1320]), "_len", ref _ic3728[1321]));
slideBg_758 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[189], _ln[189], ((V)((-20D))), ((V)((-20D))), Add(W_755, ((V)(40D))), Add(H_756, ((V)(40D))), ((V)("#84c35b"))), bg_753);
wL_759 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_753);
gMow_760 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_759);
gLawn_761 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_759);
gLawnFar_762 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_759);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_753), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3728[1322]);
{
JsStrBuf m_3874 = null;
m_3874 = JsStrBuf.Local("");
{
double s_3875 = 0;
s_3875 = (-3000D);
while (true) {
if (!((s_3875 < (LONG_56 + 3000D)))) break;
m_3874.V(Call(quad_33, V.Undef, ((V)(s_3875)), ((V)((s_3875 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3875 = (s_3875 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[190], _ln[190], ((V)(m_3874.Str)), ((V)("#8ec866"))), gMow_760);
}
skyR_763 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[191], _ln[191], ((V)((-20D))), ((V)((-20D))), Add(W_755, ((V)(40D))), Add(H_756, ((V)(40D))), ((V)("url(#ygsSky)"))), bg_753);
wB_764 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_753);
gCloud_765 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gStart_766 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gGround_767 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gEnd_768 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gDecal_769 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gShadow_770 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gBack_771 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gAura_772 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[192], _ln[192], ((V)(0D))), bg_753);
SetC(gAura_772, "innerHTML", ((V)("<circle r=\"58\" fill=\"#ffd62e\" opacity=\"0.22\"/><circle r=\"49\" fill=\"#ffe36e\" opacity=\"0.4\"/><circle r=\"40\" fill=\"#fff6c8\" opacity=\"0.6\"/>")), ref _ic3728[1323]);
scB_773 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[193], _ln[193], ((V)("display:none"))), bg_753);
wF_774 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_754);
gStartF_775 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_774);
gFront_776 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_774);
gNear_777 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_774);
gEndF_778 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_774);
gLawnNear_779 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[194], _ln[194], ((V)("each"))), wF_774);
gCloudF_780 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_774);
scF_781 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[195], _ln[195], ((V)("display:none"))), fg_754);
speedL_782 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_754);
hud_783 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_754);
meSh_784 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[196], _ln[196], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3728[1324])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3728[1325])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_770);
stands_785 = Arr();
riderD_786 = ((V)(0D));
chunks_790 = New(GV("Map", ref _ic3728[1326]));
Lp_791 = Fn((V _arrowThis3883, int _argc3877, V px_1034, V _a3880, V _a3881, V _a3882, V[] _rest3878) => {
return ((V)((ToNum(px_1034) / 52D)));
}, 1, "", true);
post_792 = Fn((V _arrowThis3896, int _argc3884, V L_3890, V s_3891, V l_3892, V h0_3893, V[] _rest3885) => {
IC[] _ic3897 = _ic;
V h1_3894 = default;
V w_3895 = default;
h1_3894 = (_argc3884 > 4 ? _rest3885[0] : V.Undef);
w_3895 = (_argc3884 > 5 ? _rest3885[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3891, l_3892, h0_3893))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3891, l_3892, h1_3894))).S("\" stroke=\"").V(GetC(L_3890, "postD", ref _ic3897[1327])).S("\" stroke-width=\"").V(Add((w_3895 is var _t3898 && Truthy(_t3898) ? _t3898 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3891, l_3892, h0_3893))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3891, l_3892, h1_3894))).S("\" stroke=\"").V(GetC(L_3890, "post", ref _ic3897[1328])).S("\" stroke-width=\"").V((w_3895 is var _t3899 && Truthy(_t3899) ? _t3899 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_793 = Fn((V _arrowThis3908, int _argc3900, V a_3906, V b_3907, V _a3904, V _a3905, V[] _rest3901) => {
MC[] _mc3912 = _mc;
V o_3909 = default;
V s_3910 = default;
o_3909 = Arr();
s_3910 = a_3906;
while (Lt(s_3910, b_3907)) {
double e_3911 = 0;
e_3911 = Min(ToNum(b_3907), ToNum(((LtN(s_3910, (DS1_63 + 20D)) || GtN(s_3910, (RS_58 - 20D))) ? Add(s_3910, ((V)(24D))) : b_3907)));
PushC(o_3909, ref _mc3912[478], Arr(s_3910, ((V)(e_3911))));
s_3910 = ((V)(e_3911));
}
return o_3909;
return default;
}, 2, "", true);
qh_794 = Fn((V _arrowThis3924, int _argc3913, V a_3919, V b_3920, V l0_3921, V l1_3922, V[] _rest3914) => {
MC[] _mc3937 = _mc;
V dh_3923 = default;
dh_3923 = (_argc3913 > 4 ? _rest3914[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_793, V.Undef, a_3919, b_3920), "map", ref _mc3937[479], Fn((V _arrowThis3936, int _argc3925, V _a3927, V _a3928, V _a3929, V _a3930, V[] _rest3926) => {
V x_3933 = default;
V y_3935 = default;
{ V _t3931 = ListOf(_a3927);
{ V _t3932 = GetIdx(_t3931, 0D);
x_3933 = _t3932; }
{ V _t3934 = GetIdx(_t3931, 1D);
y_3935 = _t3934; }
}
return Call(quad_33, V.Undef, x_3933, y_3935, l0_3921, l1_3922, Add(Call(HS_64, V.Undef, x_3933), dh_3923), Add(Call(HS_64, V.Undef, y_3935), dh_3923));
}, 1, "", true)), "join", ref _mc3937[480], ((V)("")));
}, 5, "", true);
strip_795 = Fn((V _arrowThis3949, int _argc3938, V a_3944, V b_3945, V l_3946, V h0_3947, V[] _rest3939) => {
MC[] _mc3962 = _mc;
V h1_3948 = default;
h1_3948 = (_argc3938 > 4 ? _rest3939[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_793, V.Undef, a_3944, b_3945), "map", ref _mc3962[481], Fn((V _arrowThis3961, int _argc3950, V _a3952, V _a3953, V _a3954, V _a3955, V[] _rest3951) => {
V x_3958 = default;
V y_3960 = default;
{ V _t3956 = ListOf(_a3952);
{ V _t3957 = GetIdx(_t3956, 0D);
x_3958 = _t3957; }
{ V _t3959 = GetIdx(_t3956, 1D);
y_3960 = _t3959; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3958, l_3946, Add(Call(HS_64, V.Undef, x_3958), h0_3947)), Call(Wp_29, V.Undef, y_3960, l_3946, Add(Call(HS_64, V.Undef, y_3960), h0_3947)), Call(Wp_29, V.Undef, y_3960, l_3946, Add(Call(HS_64, V.Undef, y_3960), h1_3948)), Call(Wp_29, V.Undef, x_3958, l_3946, Add(Call(HS_64, V.Undef, x_3958), h1_3948))));
}, 1, "", true)), "join", ref _mc3962[482], ((V)("")));
}, 5, "", true);
edge2_796 = Fn((V _arrowThis3973, int _argc3963, V a_3969, V b_3970, V l_3971, V dh_3972, V[] _rest3964) => {
MC[] _mc3986 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3969, l_3971, Add(Call(HS_64, V.Undef, a_3969), dh_3972)))).V(InvokeC(InvokeC(Call(spans_793, V.Undef, a_3969, b_3970), "map", ref _mc3986[483], Fn((V _arrowThis3985, int _argc3974, V _a3976, V _a3977, V _a3978, V _a3979, V[] _rest3975) => {
V x_3982 = default;
V y_3984 = default;
{ V _t3980 = ListOf(_a3976);
{ V _t3981 = GetIdx(_t3980, 0D);
x_3982 = _t3981; }
{ V _t3983 = GetIdx(_t3980, 1D);
y_3984 = _t3983; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3984, l_3971, Add(Call(HS_64, V.Undef, y_3984), dh_3972)))).End()));
}, 1, "", true)), "join", ref _mc3986[484], ((V)("")))).End()));
}, 4, "", true);
SHL_798 = new Tup(((V)((-3.05))), ((V)((-1.05))));
shadow_799 = Fn((V _arrowThis3995, int _argc3987, V a_3993, V b_3994, V _a3991, V _a3992, V[] _rest3988) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3993, b_3994, ((V)((ToNum(SHL_798.Get(0)) - 0.12))), Add(SHL_798.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3993, b_3994, SHL_798.Get(0), SHL_798.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_800 = Fn((V _arrowThis4004, int _argc3996, V a_4002, V b_4003, V _a4000, V _a4001, V[] _rest3997) => {
IC[] _ic4006 = _ic;
V L_4005 = default;
L_4005 = GetK(LOOK_68, look_757);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_795, V.Undef, a_4002, b_4003, ((V)(1D)), ((V)(0D)), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_4005, "face", ref _ic4006[1329])).S("\"/><path d=\"").V(Call(qh_794, V.Undef, a_4002, b_4003, ((V)(1D)), ((V)(1.12)), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_4005, "top", ref _ic4006[1330])).S("\" stroke=\"").V(GetC(L_4005, "side", ref _ic4006[1331])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_4005, "ol", ref _ic4006[1334])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_796, V.Undef, a_4002, b_4003, ((V)(1.12)), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_4005, "ol", ref _ic4006[1332])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_796, V.Undef, a_4002, b_4003, ((V)(1D)), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_4005, "rim", ref _ic4006[1333])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_801 = Fn((V _arrowThis4015, int _argc4007, V a_4013, V b_4014, V _a4011, V _a4012, V[] _rest4008) => {
IC[] _ic4017 = _ic;
V L_4016 = default;
L_4016 = GetK(LOOK_68, look_757);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_795, V.Undef, a_4013, b_4014, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_4016, "side", ref _ic4017[1335])).S("\"/><path d=\"").V(Call(strip_795, V.Undef, a_4013, b_4014, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_4016, "under", ref _ic4017[1336]) is var _t4018 && Truthy(_t4018) ? _t4018 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_4016, "under", ref _ic4017[1337])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_794, V.Undef, a_4013, b_4014, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_4016, "top", ref _ic4017[1338])).S("\" stroke=\"").V(GetC(L_4016, "side", ref _ic4017[1339])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_4016, "ol", ref _ic4017[1342])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_796, V.Undef, a_4013, b_4014, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_796, V.Undef, a_4013, b_4014, ((V)((-1.12))), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_4016, "ol", ref _ic4017[1340])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_796, V.Undef, a_4013, b_4014, ((V)((-1D))), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_4016, "rim", ref _ic4017[1341])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_803 = Fn((V _arrowThis4028, int _argc4019, V par_4025, V el_4026, V i_4027, V _a4024, V[] _rest4020) => {
MC[] _mc4033 = _mc;
IC[] _ic4030 = _ic;
V @ref_4029 = default;
SetC(el_4026, "_i", i_4027, ref _ic4030[1343]);
@ref_4029 = V.Null;
{
V c_4031 = default;
c_4031 = GetC(par_4025, "firstChild", ref _ic4030[1344]);
while (true) {
if (!(Truthy(c_4031))) break;
if (Gt(GetC(c_4031, "_i", ref _ic4030[1345]), i_4027)) {
@ref_4029 = c_4031;
break;
}
c_4031 = GetC(c_4031, "nextSibling", ref _ic4030[1346]);
}
}
InvokeC(par_4025, "insertBefore", ref _mc4033[485], el_4026, @ref_4029);
return el_4026;
return default;
}, 3, "", true);
cloud_804 = Fn((V _arrowThis4042, int _argc4034, V k_4040, V @base_4041, V _a4038, V _a4039, V[] _rest4035) => {
MC[] _mc4057 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_4040)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_4041).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc4057[486], Fn((V _arrowThis4056, int _argc4043, V _a4045, V _a4046, V _a4047, V _a4048, V[] _rest4044) => {
V x_4051 = default;
V y_4053 = default;
V r_4055 = default;
{ V _t4049 = ListOf(_a4045);
{ V _t4050 = GetIdx(_t4049, 0D);
x_4051 = _t4050; }
{ V _t4052 = GetIdx(_t4049, 1D);
y_4053 = _t4052; }
{ V _t4054 = GetIdx(_t4049, 2D);
r_4055 = _t4054; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_4051).S("\" cy=\"").V(y_4053).S("\" r=\"").V(r_4055).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc4057[487], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_809 = Arr();
nextI_810 = 0D;
alive_811 = Arr();
flung_816 = Arr();
sp_820 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[197], _ln[197], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_756) - 58D)).S(")").End()))), hud_783);
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[198], _ln[198], ((V)("translate(0 0)"))), sp_820), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3728[1347]);
ARC_821 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_822 = (System.Math.PI * 36D);
arc_823 = Fn((V _arrowThis4067, int _argc4058, V st_4064, V w_4065, V o_4066, V _a4063, V[] _rest4059) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[199], _ln[199], ARC_821, ((V)("none")), st_4064, w_4065, ((V)("round"))), (o_4066 is var _t4068 && Truthy(_t4068) ? _t4068 : NewObj(0).V)), sp_820);
}, 3, "", true);
Call(arc_823, V.Undef, ((V)("rgba(60,30,10,0.35)")), ((V)(15D)), Lit(ref _sh[200], _ln[200], ((V)("translate(0 2)"))));
Call(arc_823, V.Undef, ((V)("#6b4426")), ((V)(15D)));
Call(arc_823, V.Undef, ((V)("#ffffff")), ((V)(12D)));
Call(arc_823, V.Undef, ((V)("#6b4426")), ((V)(9D)));
Call(arc_823, V.Undef, ((V)("#7a4e2c")), ((V)(7.5)));
spArc_824 = Call(arc_823, V.Undef, ((V)("#3aa774")), ((V)(7.5)), Lit(ref _sh[201], _ln[201], ((V)("0 999"))));
spSt_825 = Call(arc_823, V.Undef, ((V)("#ffffff")), ((V)(1D)), Lit(ref _sh[202], _ln[202], ((V)("0 999")), ((V)(0.8))));
spSh_826 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[203], _ln[203], ((V)("M-33.5 2A33.5 33.5 0 0 1 33.5 2")), ((V)("none")), ((V)("#ffffff")), ((V)(1.8)), ((V)("round")), ((V)(0.45)), ((V)("0 999"))), sp_820);
spTx_827 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[204], _ln[204], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#5b3418"))), sp_820);
SetC(spTx_827, "textContent", ((V)("0")), ref _ic3728[1348]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[205], _ln[205], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_820), "textContent", ((V)("KM/H")), ref _ic3728[1349]);
tierG_828 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[206], _ln[206], ((V)("translate(0 36)"))), sp_820);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[207], _ln[207], ((V)((-48D))), ((V)((-8D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#6b4426")), ((V)(0.55))), tierG_828);
tierR_829 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[208], _ln[208], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_828);
tierTx_830 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[209], _ln[209], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_828);
spK_831 = (-1D);
spAt_832 = ((V)((-1000000000D)));
nStreak_834 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic3728[1350]), V.Undef, ((V)(16D)))).V, "map", ref _mc4078[488], Fn((V _arrowThis4077, int _argc4069, V __4075, V i_4076, V _a4073, V _a4074, V[] _rest4070) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[210], _ln[210], ((V)("M0 0H100")), ((V)((LtN(i_4076, 9D) ? "#ffffff" : "#ffe36e"))), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_782);
}, 2, "", true));
NLINES_835 = 0D;
lines_836 = Arr();
{
double i_4079 = 0;
i_4079 = 0D;
while (true) {
if (!((i_4079 < NLINES_835))) break;
PushC(lines_836, ref _mc4078[492], Lit(ref _sh[212], _ln[212], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[211], _ln[211], ((V)("#ffffff")), ((V)((NumTruthy((i_4079 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_782), ((V)((ToNum(InvokeC(GV("Math", ref _ic3728[1351]), "random", ref _mc4078[489])) * ToNum(W_755)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3728[1352]), "random", ref _mc4078[490])) * ToNum(H_756)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3728[1353]), "random", ref _mc4078[491])) * 0.8)))), ((i_4079 < 6D) ? V.True : V.False)));
i_4079++;
}
}
flash_837 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[213], _ln[213], ((V)((-10D))), ((V)((-10D))), Add(W_755, ((V)(20D))), Add(H_756, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_754);
AU_838 = V.Null;
me_842 = InvokeC(ctx_752, "creature", ref _mc4078[493], GetC(ctx_752, "playerKey", ref _ic3728[1354]), Lit(ref _sh[214], _ln[214], ((V)(58D))));
InvokeC(me_842, "depth", ref _mc4078[494], ((V)(0D)));
C0_843 = Arr(((V)(165D)), ((V)(135D)));
C1_844 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_845 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_846 = Arr(((V)(198D)), ((V)(152D)));
Z0_847 = 0.86;
tNow_848 = ((V)(0D));
friends_849 = V.Null;
pool_850 = V.Null;
dive_851 = V.Null;
WINGED_852 = (!(!(Truthy(((GetC(me_842, "I", ref _ic3728[1355]) is var _t4081 && !Truthy(_t4081) ? _t4081 : GetC(GetC(me_842, "I", ref _ic3728[1356]), "D", ref _ic3728[1357])) is var _t4082 && !Truthy(_t4082) ? _t4082 : GetC(GetC(GetC(me_842, "I", ref _ic3728[1358]), "D", ref _ic3728[1359]), "wing", ref _ic3728[1360]))))) ? V.True : V.False);
HUP_853 = Fn((V _arrowThis4090, int _argc4083, V q_4089, V _a4086, V _a4087, V _a4088, V[] _rest4084) => {
return (Truthy(WINGED_852) ? Lit(ref _sh[215], _ln[215], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_4089) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_4089) * 26D))))))) : Lit(ref _sh[216], _ln[216], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_4089) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_4089) * 13D) + 0.6))))))));
}, 1, "", true);
st_854 = Lit(ref _sh[217], _ln[217], ((V)(0D)), ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), Call(HS_64, V.Undef, ((V)(ST0_55))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_847)), ((V)(0D)), ((V)(ST0_55)), GetI(RIDE0_845, 0), GetI(RIDE0_845, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_855 = FnTup((V _arrowThis4100, int _argc4091, V s_4097, V l_4098, V h_4099, V _a4096, V[] _rest4092) => {
IC[] _ic4102 = _ic;
Tup p_4101 = default;
p_4101 = CallT(Wp_29, V.Undef, s_4097, l_4098, h_4099);
return new Tup(Add(GetC(st_854, "tx", ref _ic4102[1361]), ((V)((ToNum(GetC(st_854, "z", ref _ic4102[1362])) * ToNum(p_4101.Get(0)))))), Add(GetC(st_854, "ty", ref _ic4102[1363]), ((V)((ToNum(GetC(st_854, "z", ref _ic4102[1364])) * ToNum(p_4101.Get(1)))))));
return default;
}, 3, "", true);
pad_856 = V.Null;
warm_858 = 0D;
drag_862 = V.Null;
api_863 = NewObj(17).Put("option", Fn((V _self4103, int _argc4104, V id_4110, V _a4107, V _a4108, V _a4109, V[] _rest4105) => {
MC[] _mc4112 = _mc;
if (_self4103.IsNullish) _self4103 = GlobalV;
look_757 = id_4110;
{
foreach (V _k4111 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_790, "keys", ref _mc4112[495])).V)) {
V i_4113 = default;
i_4113 = _k4111;
Call(dropChunk_806, V.Undef, i_4113);
}
}
Call(buildStatic_808, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self4114, int _argc4115, V _a4117, V _a4118, V _a4119, V _a4120, V[] _rest4116) => {
MC[] _mc4123 = _mc;
IC[] _ic4121 = _ic;
if (_self4114.IsNullish) _self4114 = GlobalV;
look_757 = (GetC(GetC(ctx_752, "G", ref _ic4121[1365]), "_opt", ref _ic4121[1366]) is var _t4122 && Truthy(_t4122) ? _t4122 : look_757);
Call(reset_861, V.Undef);
SetC(st_854, "phase", ((V)("ride")), ref _ic4121[1367]);
SetC(st_854, "t0", tNow_848, ref _ic4121[1368]);
InvokeC(ctx_752, "hint", ref _mc4123[496], ((V)("")));
Call(padOn_857, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc4123[497]);
Call(windOn_839, V.Undef);
Call(GV("setTimeout", ref _ic4121[1371]), V.Undef, Fn((V _arrowThis4140, int _argc4134, V _a4136, V _a4137, V _a4138, V _a4139, V[] _rest4135) => {
MC[] _mc4142 = _mc;
IC[] _ic4141 = _ic;
return ((SEqS(GetC(st_854, "phase", ref _ic4141[1370]), "ride") ? V.True : V.False) is var _t4143 && !Truthy(_t4143) ? _t4143 : InvokeC(ctx_752, "toast", ref _mc4142[499], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_755) / 2D))), ((V)((ToNum(H_756) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self4144, int _argc4145, V p_4151, V _a4148, V _a4149, V _a4150, V[] _rest4146) => {
IC[] _ic4152 = _ic;
if (_self4144.IsNullish) _self4144 = GlobalV;
drag_862 = Lit(ref _sh[218], _ln[218], GetC(p_4151, "x", ref _ic4152[1372]), GetC(p_4151, "y", ref _ic4152[1373]), GetC(st_854, "tgt", ref _ic4152[1374]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self4153, int _argc4154, V p_4160, V _a4157, V _a4158, V _a4159, V[] _rest4155) => {
IC[] _ic4162 = _ic;
double d_4161 = 0;
if (_self4153.IsNullish) _self4153 = GlobalV;
if (!(Truthy(drag_862))) {
return default;
}
d_4161 = ((ToNum(GetC(p_4160, "x", ref _ic4162[1375])) - ToNum(GetC(drag_862, "x", ref _ic4162[1376]))) - (ToNum(GetC(p_4160, "y", ref _ic4162[1377])) - ToNum(GetC(drag_862, "y", ref _ic4162[1378]))));
if ((System.Math.Abs(d_4161) > 26D)) {
Call(lane_860, V.Undef, ((V)(((d_4161 > 0D) ? 1D : (-1D)))));
SetC(drag_862, "x", GetC(p_4160, "x", ref _ic4162[1379]), ref _ic4162[1380]);
SetC(drag_862, "y", GetC(p_4160, "y", ref _ic4162[1381]), ref _ic4162[1382]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self4163, int _argc4164, V _a4166, V _a4167, V _a4168, V _a4169, V[] _rest4165) => {
if (_self4163.IsNullish) _self4163 = GlobalV;
drag_862 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self4170, int _argc4171, V k_4177, V dn_4178, V _a4175, V _a4176, V[] _rest4172) => {
double d_4179 = 0;
if (_self4170.IsNullish) _self4170 = GlobalV;
d_4179 = ((((SEqS(k_4177, "ArrowUp") || SEqS(k_4177, "ArrowRight")) || SEqS(k_4177, "w")) || SEqS(k_4177, "d")) ? 1D : ((((SEqS(k_4177, "ArrowDown") || SEqS(k_4177, "ArrowLeft")) || SEqS(k_4177, "s")) || SEqS(k_4177, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_4179))) {
return default;
}
if (Truthy(dn_4178)) {
Call(lane_860, V.Undef, ((V)(d_4179)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis4186, int _argc4180, V _a4182, V _a4183, V _a4184, V _a4185, V[] _rest4181) => {
MC[] _mc4188 = _mc;
IC[] _ic4187 = _ic;
return Lit(ref _sh[219], _ln[219], GetC(st_854, "phase", ref _ic4187[1383]), ((V)(Round(ToNum(GetC(st_854, "s", ref _ic4187[1384]))))), ((V)(ToNum(InvokeC(GetC(st_854, "l", ref _ic4187[1385]), "toFixed", ref _mc4188[500], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_854, "v", ref _ic4187[1386]), "toFixed", ref _mc4188[501], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_854, "h", ref _ic4187[1387]))))), ((V)(Round(ToNum(GetC(st_854, "top", ref _ic4187[1388]))))), GetC(st_854, "boosts", ref _ic4187[1389]), GetC(st_854, "bonks", ref _ic4187[1390]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_848) - ToNum(GetC(st_854, "t0", ref _ic4187[1391]))) / 1000D))), "toFixed", ref _mc4188[502], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_854, "k", ref _ic4187[1392]), "toFixed", ref _mc4188[503], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_854, "lipV", ref _ic4187[1393]))))), ((V)(ToNum(InvokeC(GetC(st_854, "z", ref _ic4187[1394]), "toFixed", ref _mc4188[504], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self4189, int _argc4190, V k_4196, V _a4193, V _a4194, V _a4195, V[] _rest4191) => {
IC[] _ic4197 = _ic;
if (_self4189.IsNullish) _self4189 = GlobalV;
SetC(st_854, "bot", k_4196, ref _ic4197[1395]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self4198, int _argc4199, V v_4205, V _a4202, V _a4203, V _a4204, V[] _rest4200) => {
IC[] _ic4206 = _ic;
if (_self4198.IsNullish) _self4198 = GlobalV;
SetC(st_854, "v", v_4205, ref _ic4206[1396]);
SetC(st_854, "top", ((V)(Max(ToNum(GetC(st_854, "top", ref _ic4206[1397])), ToNum(v_4205)))), ref _ic4206[1398]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis4213, int _argc4207, V _a4209, V _a4210, V _a4211, V _a4212, V[] _rest4208) => {
MC[] _mc4224 = _mc;
return InvokeC(items_809, "map", ref _mc4224[506], FnTup((V _arrowThis4221, int _argc4214, V q_4220, V _a4217, V _a4218, V _a4219, V[] _rest4215) => {
MC[] _mc4223 = _mc;
IC[] _ic4222 = _ic;
return new Tup(GetC(q_4220, "t", ref _ic4222[1399]), ((V)(Round(ToNum(GetC(q_4220, "s", ref _ic4222[1400]))))), ((V)(ToNum(InvokeC(GetC(q_4220, "l", ref _ic4222[1401]), "toFixed", ref _mc4223[505], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis4231, int _argc4225, V _a4227, V _a4228, V _a4229, V _a4230, V[] _rest4226) => {
return look_757;
}, 0, "_look", true)).Put("_put", Fn((V _self4232, int _argc4233, V t_4239, V ds_4240, V inv_4241, V _a4238, V[] _rest4234) => {
MC[] _mc4253 = _mc;
IC[] _ic4243 = _ic;
V q_4242 = default;
if (_self4232.IsNullish) _self4232 = GlobalV;
q_4242 = Object_assign(Lit(ref _sh[220], _ln[220], t_4239, Add(GetC(st_854, "s", ref _ic4243[1402]), ds_4240), GetC(st_854, "tgt", ref _ic4243[1403])), GetK(DEF_67, t_4239));
SetC(st_854, "inv", inv_4241, ref _ic4243[1404]);
SetC(st_854, "stun", ((V)(0D)), ref _ic4243[1405]);
SetC(st_854, "mud", ((V)(0D)), ref _ic4243[1406]);
SetC(st_854, "ha", ((V)(0D)), ref _ic4243[1407]);
SetC(st_854, "vh", ((V)(0D)), ref _ic4243[1408]);
items_809 = InvokeC(items_809, "filter", ref _mc4253[507], Fn((V _arrowThis4251, int _argc4244, V x_4250, V _a4247, V _a4248, V _a4249, V[] _rest4245) => {
IC[] _ic4252 = _ic;
return (LtN(GetC(x_4250, "s", ref _ic4252[1409]), (ToNum(GetC(st_854, "s", ref _ic4252[1410])) - 200D)) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(alive_811, "filter", ref _mc4253[508], Fn((V _arrowThis4261, int _argc4254, V x_4260, V _a4257, V _a4258, V _a4259, V[] _rest4255) => {
IC[] _ic4262 = _ic;
return (GeN(GetC(x_4260, "s", ref _ic4262[1411]), (ToNum(GetC(st_854, "s", ref _ic4262[1412])) - 200D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc4253[509], despawn_814);
alive_811 = InvokeC(alive_811, "filter", ref _mc4253[510], Fn((V _arrowThis4270, int _argc4263, V x_4269, V _a4266, V _a4267, V _a4268, V[] _rest4264) => {
IC[] _ic4271 = _ic;
return (LtN(GetC(x_4269, "s", ref _ic4271[1413]), (ToNum(GetC(st_854, "s", ref _ic4271[1414])) - 200D)) ? V.True : V.False);
}, 1, "", true));
PushC(items_809, ref _mc4253[511], q_4242);
nextI_810 = (ToNum(GetLen(items_809)) - 1D);
Call(feed_819, V.Undef, GetC(st_854, "sc", ref _ic4243[1415]), GetC(st_854, "z", ref _ic4243[1416]));
return ((V)(1D));
return default;
}, 3, "_put", false)).Put("_turbo", Fn((V _arrowThis4278, int _argc4272, V _a4274, V _a4275, V _a4276, V _a4277, V[] _rest4273) => {
IC[] _ic4279 = _ic;
return Arr(GetC(st_854, "inv", ref _ic4279[1417]), GetC(st_854, "sur", ref _ic4279[1418]), GetC(st_854, "stun", ref _ic4279[1419]), GetC(st_854, "mud", ref _ic4279[1420]));
}, 0, "_turbo", true)).Put("_ff", Fn((V _self4280, int _argc4281, V sec_4287, V _a4284, V _a4285, V _a4286, V[] _rest4282) => {
MC[] _mc4293 = _mc;
IC[] _ic4290 = _ic;
double n_4288 = 0;
double tr_4289 = 0;
if (_self4280.IsNullish) _self4280 = GlobalV;
n_4288 = Round((ToNum(sec_4287) * 60D));
tr_4289 = (ToNum(tNow_848) - ToNum(GetC(st_854, "off", ref _ic4290[1421])));
{
double i_4291 = 0;
i_4291 = 0D;
while (true) {
if (!((i_4291 < n_4288))) break;
OpSetC(st_854, "off", 0, ((V)((1000D / 60D))), ref _ic4290[1422]);
InvokeC(api_863, "update", ref _mc4293[512], ((V)((1D / 60D))), ((V)(tr_4289)));
i_4291++;
}
}
return InvokeC(api_863, "_state", ref _mc4293[513]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4294, int _argc4295, V s_4301, V _a4298, V _a4299, V _a4300, V[] _rest4296) => {
MC[] _mc4302 = _mc;
if (_self4294.IsNullish) _self4294 = GlobalV;
InvokeC(me_842, "play", ref _mc4302[514], ((V)((GeN(s_4301, 2D) ? "happy" : "idle"))));
if (Truthy(friends_849)) {
InvokeC(friends_849, "forEach", ref _mc4302[516], Fn((V _arrowThis4310, int _argc4303, V f_4309, V _a4306, V _a4307, V _a4308, V[] _rest4304) => {
MC[] _mc4312 = _mc;
IC[] _ic4311 = _ic;
return InvokeC(GetC(f_4309, "c", ref _ic4311[1423]), "play", ref _mc4312[515], ((V)((GeN(s_4301, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4313, int _argc4314, V _a4316, V _a4317, V _a4318, V _a4319, V[] _rest4315) => {
if (_self4313.IsNullish) _self4313 = GlobalV;
Call(windOff_841, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4320, int _argc4321, V dt_4327, V t_4328, V _a4325, V _a4326, V[] _rest4322) => {
MC[] _mc4345 = _mc;
IC[] _ic4332 = _ic;
V L_4329 = default;
V E_4330 = default;
V fast_4331 = default;
if (_self4320.IsNullish) _self4320 = GlobalV;
t_4328 = Add(t_4328, GetC(st_854, "off", ref _ic4332[1424]));
tNow_848 = t_4328;
L_4329 = GetK(LOOK_68, look_757);
E_4330 = Lit(ref _sh[221], _ln[221], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_854, "phase", ref _ic4332[1425]), "ride") || SEqS(GetC(st_854, "phase", ref _ic4332[1426]), "ramp"))) {
double w_4333 = 0;
double nn_4334 = 0;
double hh_4335 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_854, "s", ref _ic4332[1427])) / ToNum(LEN_57)))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_854, "bot", ref _ic4332[1428]))) {
Call(botSteer_864, V.Undef, t_4328);
}
if (Truthy(GetC(st_854, "key", ref _ic4332[1429]))) {
SetC(st_854, "tgt", Call(cl_18, V.Undef, Add(GetC(st_854, "tgt", ref _ic4332[1430]), ((V)(((ToNum(GetC(st_854, "key", ref _ic4332[1431])) * 2.4) * ToNum(dt_4327))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4332[1432]);
}
w_4333 = ((GtN(GetC(st_854, "stun", ref _ic4332[1433]), 0D) ? 9D : 17D) * ToNum(GetC(L_4329, "steer", ref _ic4332[1434])));
nn_4334 = Max(1D, System.Math.Ceiling((ToNum(dt_4327) / 0.008)));
hh_4335 = (ToNum(dt_4327) / nn_4334);
{
double i_4336 = 0;
i_4336 = 0D;
while (true) {
if (!((i_4336 < nn_4334))) break;
SetC(st_854, "lv", Add((GetC(st_854, "lv", ref _ic4332[1435]) is var _t4338 && Truthy(_t4338) ? _t4338 : ((V)(0D))), ((V)(((((w_4333 * w_4333) * (ToNum(GetC(st_854, "tgt", ref _ic4332[1436])) - ToNum(GetC(st_854, "l", ref _ic4332[1437])))) - ((2D * w_4333) * ToNum((GetC(st_854, "lv", ref _ic4332[1438]) is var _t4339 && Truthy(_t4339) ? _t4339 : ((V)(0D)))))) * hh_4335)))), ref _ic4332[1439]);
OpSetC(st_854, "l", 0, ((V)((ToNum(GetC(st_854, "lv", ref _ic4332[1440])) * hh_4335))), ref _ic4332[1441]);
i_4336++;
}
}
SetC(st_854, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_854, "lv", ref _ic4332[1442])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4332[1443]);
if (LtN(GetC(st_854, "s", ref _ic4332[1444]), SD0_54)) {
SetC(st_854, "v", ((V)(Min(14D, ToNum(Add(GetC(st_854, "v", ref _ic4332[1445]), ((V)((30D * ToNum(dt_4327))))))))), ref _ic4332[1446]);
} else {
if ((LtN(GetC(st_854, "v", ref _ic4332[1447]), (VB_38 + 8D)) && LtN(GetC(st_854, "s", ref _ic4332[1448]), 1000D))) {
SetC(st_854, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_854, "v", ref _ic4332[1449]), ((V)((34D * ToNum(dt_4327))))))))), ref _ic4332[1450]);
} else {
SetC(st_854, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_854, "v", ref _ic4332[1451]))))), ref _ic4332[1452]);
}
}
if (GtN(GetC(st_854, "mud", ref _ic4332[1453]), 0D)) {
SetC(st_854, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_854, "v", ref _ic4332[1454])) - (24D * ToNum(dt_4327)))))), ref _ic4332[1455]);
OpSetC(st_854, "mud", 1, dt_4327, ref _ic4332[1456]);
}
SetC(st_854, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_854, "v", ref _ic4332[1457]))))), ref _ic4332[1458]);
SetC(st_854, "top", ((V)(Max(ToNum(GetC(st_854, "top", ref _ic4332[1459])), ToNum(GetC(st_854, "v", ref _ic4332[1460]))))), ref _ic4332[1461]);
SetC(st_854, "inv", ((V)(Max(0D, (ToNum((GetC(st_854, "inv", ref _ic4332[1462]) is var _t4340 && Truthy(_t4340) ? _t4340 : ((V)(0D)))) - ToNum(dt_4327))))), ref _ic4332[1463]);
SetC(st_854, "ps", GetC(st_854, "s", ref _ic4332[1464]), ref _ic4332[1465]);
OpSetC(st_854, "s", 0, ((V)(((ToNum(Add(GetC(st_854, "v", ref _ic4332[1466]), ((V)(Max((GtN((GetC(st_854, "nitro", ref _ic4332[1469]) is var _t4342 && Truthy(_t4342) ? _t4342 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_854, "nk", ref _ic4332[1467]) is var _t4341 && Truthy(_t4341) ? _t4341 : ((V)(1D))))) * Pow(ToNum(GetC(st_854, "nitro", ref _ic4332[1468])), 1.5)) : 0D), (Min(62D, (172D - ToNum(GetC(st_854, "v", ref _ic4332[1470])))) * ToNum((GetC(st_854, "sur", ref _ic4332[1471]) is var _t4343 && Truthy(_t4343) ? _t4343 : ((V)(0D)))))))))) * KV_40) * ToNum(dt_4327)))), ref _ic4332[1472]);
SetC(st_854, "stun", ((V)(Max(0D, (ToNum(GetC(st_854, "stun", ref _ic4332[1473])) - ToNum(dt_4327))))), ref _ic4332[1474]);
SetC(st_854, "boostT", ((V)(Max(0D, (ToNum(GetC(st_854, "boostT", ref _ic4332[1475])) - ToNum(dt_4327))))), ref _ic4332[1476]);
SetC(st_854, "nitro", ((V)(Max(0D, (ToNum((GetC(st_854, "nitro", ref _ic4332[1477]) is var _t4344 && Truthy(_t4344) ? _t4344 : ((V)(0D)))) - ToNum(dt_4327))))), ref _ic4332[1478]);
SetC(st_854, "punch", ((V)(Max(0D, (ToNum(GetC(st_854, "punch", ref _ic4332[1479])) - (ToNum(dt_4327) * 2.5))))), ref _ic4332[1480]);
if ((SEqS(GetC(st_854, "phase", ref _ic4332[1481]), "ride") && (GtN(GetC(st_854, "ha", ref _ic4332[1482]), 0D) || GtN(GetC(st_854, "vh", ref _ic4332[1483]), 0D)))) {
OpSetC(st_854, "vh", 1, ((V)((GA_50 * ToNum(dt_4327)))), ref _ic4332[1484]);
OpSetC(st_854, "ha", 0, ((V)((ToNum(GetC(st_854, "vh", ref _ic4332[1485])) * ToNum(dt_4327)))), ref _ic4332[1486]);
if (LeN(GetC(st_854, "ha", ref _ic4332[1487]), 0D)) {
SetC(st_854, "ha", ((V)(0D)), ref _ic4332[1488]);
SetC(st_854, "vh", ((V)(0D)), ref _ic4332[1489]);
OpSetC(st_854, "v", 0, ((V)(2D)), ref _ic4332[1490]);
InvokeSpread(ctx_752, "burst", new ArrBuilder().Spread(Call(scr_855, V.Undef, GetC(st_854, "s", ref _ic4332[1491]), GetC(st_854, "l", ref _ic4332[1492]), Call(HS_64, V.Undef, GetC(st_854, "s", ref _ic4332[1493])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[222], _ln[222], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4345[517]);
}
}
if ((GeN(GetC(st_854, "s", ref _ic4332[1494]), RS_58) && SEqS(GetC(st_854, "phase", ref _ic4332[1495]), "ride"))) {
Call(padOn_857, V.Undef, ((V)(0D)));
SetC(st_854, "phase", ((V)("ramp")), ref _ic4332[1496]);
SetC(st_854, "ha", ((V)(0D)), ref _ic4332[1497]);
SetC(st_854, "vh", ((V)(0D)), ref _ic4332[1498]);
}
SetC(st_854, "h", Add(Call(HS_64, V.Undef, GetC(st_854, "s", ref _ic4332[1499])), GetC(st_854, "ha", ref _ic4332[1500])), ref _ic4332[1501]);
if ((!(Truthy(GetC(st_854, "toldPool", ref _ic4332[1502]))) && GtN(GetC(st_854, "s", ref _ic4332[1503]), (RS_58 - 2140D)))) {
SetC(st_854, "toldPool", ((V)(1D)), ref _ic4332[1504]);
InvokeC(ctx_752, "toast", ref _mc4345[518], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_755) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_865, V.Undef);
if (Ge(GetC(st_854, "s", ref _ic4332[1505]), LEN_57)) {
Call(launch_866, V.Undef);
}
}
{
V on_4346 = default;
on_4346 = ((GtN(GetC(st_854, "inv", ref _ic4332[1506]), 0.45) && (SEqS(GetC(st_854, "phase", ref _ic4332[1507]), "ride") || SEqS(GetC(st_854, "phase", ref _ic4332[1508]), "ramp"))) ? V.True : V.False);
SetC(st_854, "sur", Call(lerp_19, V.Undef, (GetC(st_854, "sur", ref _ic4332[1509]) is var _t4347 && Truthy(_t4347) ? _t4347 : ((V)(0D))), ((V)((Truthy(on_4346) ? 1D : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4327)) * (Truthy(on_4346) ? 8D : 3.4))))))), ref _ic4332[1510]);
if (LtN(GetC(st_854, "sur", ref _ic4332[1511]), 0.004)) {
SetC(st_854, "sur", ((V)(0D)), ref _ic4332[1512]);
}
}
if (SEqS(GetC(st_854, "phase", ref _ic4332[1513]), "fly")) {
Tup p_4348 = default;
OpSetC(st_854, "s", 0, ((V)((ToNum(GetC(st_854, "vs", ref _ic4332[1514])) * ToNum(dt_4327)))), ref _ic4332[1515]);
OpSetC(st_854, "vh", 1, ((V)((GF_51 * ToNum(dt_4327)))), ref _ic4332[1516]);
OpSetC(st_854, "h", 0, ((V)((ToNum(GetC(st_854, "vh", ref _ic4332[1517])) * ToNum(dt_4327)))), ref _ic4332[1518]);
p_4348 = CallT(scr_855, V.Undef, GetC(st_854, "s", ref _ic4332[1519]), GetC(st_854, "l", ref _ic4332[1520]), GetC(st_854, "h", ref _ic4332[1521]));
if (((LtN(p_4348.Get(1), (-90D)) || ((ToNum(t_4328) - ToNum(GetC(st_854, "tf", ref _ic4332[1522]))) > 1300D)) && !(Truthy(GetC(st_854, "tr", ref _ic4332[1523]))))) {
Call(transition_868, V.Undef);
}
}
fast_4331 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_854, "v", ref _ic4332[1524])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if ((!(NumTruthy(warm_858)) && SEqS(GetC(st_854, "phase", ref _ic4332[1525]), "ride"))) {
warm_858 = 1D;
Call(pace_859, V.Undef, ((V)(0D)));
InvokeC(friends_849, "forEach", ref _mc4345[520], Fn((V _arrowThis4356, int _argc4349, V f_4355, V _a4352, V _a4353, V _a4354, V[] _rest4350) => {
MC[] _mc4358 = _mc;
IC[] _ic4357 = _ic;
return InvokeC(GetC(f_4355, "c", ref _ic4357[1526]), "hide", ref _mc4358[519], (true ? V.True : V.False));
}, 1, "", true));
}
if (SEqS(GetC(st_854, "phase", ref _ic4332[1527]), "ready")) {
E_4330 = Lit(ref _sh[223], _ln[223], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4328) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4328) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4328) / 180D))))));
} else {
if ((SEqS(GetC(st_854, "phase", ref _ic4332[1528]), "ride") || SEqS(GetC(st_854, "phase", ref _ic4332[1529]), "ramp"))) {
V sw_4359 = default;
sw_4359 = (GetC(st_854, "steer", ref _ic4332[1530]) is var _t4360 && Truthy(_t4360) ? _t4360 : ((V)(0D)));
E_4330 = Lit(ref _sh[224], _ln[224], ((V)(1D)), ((V)(((60D + (ToNum(sw_4359) * 25D)) + (ToNum(fast_4331) * 70D)))), ((V)(((60D - (ToNum(sw_4359) * 25D)) + (ToNum(fast_4331) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_854, "v", ref _ic4332[1531])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4331) * 0.5)))), ((V)((ToNum(fast_4331) * 0.35))), ((V)((((-ToNum(sw_4359)) * 13D) + ((FdLibm.Sin((ToNum(t_4328) / 37D)) * ToNum(fast_4331)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_854, "s", ref _ic4332[1532]), SD0_54)) {
Object_assign(E_4330, Lit(ref _sh[225], _ln[225], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4328) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4328) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4328) / 90D)))))));
}
if ((GtN(GetC(st_854, "boostT", ref _ic4332[1533]), 0D) || GtN(GetC(st_854, "ha", ref _ic4332[1534]), 4D))) {
Object_assign(E_4330, Lit(ref _sh[226], _ln[226], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_854, "inv", ref _ic4332[1535]), 0D)) {
Object_assign(E_4330, Call(HUP_853, V.Undef, ((V)((ToNum(t_4328) / 1000D)))), Lit(ref _sh[227], _ln[227], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((-0.9))), ((V)(((-0.05) + (0.03 * FdLibm.Sin((ToNum(t_4328) / 45D)))))), ((V)((((-ToNum(sw_4359)) * 13D) + (FdLibm.Sin((ToNum(t_4328) / 52D)) * 4D))))));
}
if (GtN(GetC(st_854, "stun", ref _ic4332[1536]), 0D)) {
double u_4361 = 0;
u_4361 = (ToNum(GetC(st_854, "stun", ref _ic4332[1537])) / 0.6);
Object_assign(E_4330, Lit(ref _sh[228], _ln[228], ((V)(((FdLibm.Sin((ToNum(t_4328) / 40D)) * 12D) * u_4361))), ((V)((0.1 * u_4361))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_854, "mud", ref _ic4332[1538]), 0D)) {
Object_assign(E_4330, Lit(ref _sh[229], _ln[229], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_854, "phase", ref _ic4332[1539]), "fly")) {
double q_4362 = 0;
q_4362 = ((ToNum(t_4328) - ToNum(GetC(st_854, "tf", ref _ic4332[1540]))) / 1000D);
E_4330 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_853, V.Undef, ((V)(q_4362)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4362 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4362 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_854, "phase", ref _ic4332[1541]), "dive")) {
if (Truthy(dive_851)) {
InvokeC(dive_851, "update", ref _mc4345[521], dt_4327, t_4328);
}
return default;
}
if (SEqS(GetC(st_854, "phase", ref _ic4332[1542]), "pool")) {
InvokeC(pool_850, "update", ref _mc4345[522], dt_4327, t_4328);
return default;
}
InvokeC(me_842, "pose", ref _mc4345[523], E_4330);
SetC(st_854, "yaw", Call(lerp_19, V.Undef, GetC(st_854, "yaw", ref _ic4332[1543]), ((V)((58D + (SEqS(GetC(st_854, "phase", ref _ic4332[1545]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_854, "steer", ref _ic4332[1544]) is var _t4363 && Truthy(_t4363) ? _t4363 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4327)) * 6D)))))), ref _ic4332[1546]);
InvokeC(me_842, "yaw", ref _mc4345[524], GetC(st_854, "yaw", ref _ic4332[1547]));
Call(camera_875, V.Undef, dt_4327, t_4328);
Call(place_876, V.Undef, t_4328, dt_4327);
Call(hud__877, V.Undef, dt_4327, t_4328);
Call(windSet_840, V.Undef, Add(GetC(st_854, "v", ref _ic4332[1548]), ((V)((50D * ToNum(GetC(st_854, "sur", ref _ic4332[1549])))))), ((SEqS(GetC(st_854, "phase", ref _ic4332[1550]), "ride") || SEqS(GetC(st_854, "phase", ref _ic4332[1551]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_869 = V.Null;
NOAC_870 = (!(Truthy((GetC(GV("window", ref _ic3728[1552]), "AudioContext", ref _ic3728[1553]) is var _t4364 && Truthy(_t4364) ? _t4364 : GetC(GV("window", ref _ic3728[1554]), "webkitAudioContext", ref _ic3728[1555])))) ? V.True : V.False);
snd_871 = Fn((V _arrowThis4371, int _argc4365, V _a4367, V _a4368, V _a4369, V _a4370, V[] _rest4366) => {
MC[] _mc4373 = _mc;
IC[] _ic4372 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4372[1556]), "getItem", ref _mc4373[525], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4374) {
V e_4375 = default;
e_4375 = Caught(_ex4374);

}
try {
if (!(Truthy(AC2_869))) {
AC2_869 = New((GetC(GV("window", ref _ic4372[1557]), "AudioContext", ref _ic4372[1558]) is var _t4376 && Truthy(_t4376) ? _t4376 : GetC(GV("window", ref _ic4372[1559]), "webkitAudioContext", ref _ic4372[1560])));
}
if (SEqS(GetC(AC2_869, "state", ref _ic4372[1561]), "suspended")) {
InvokeC(AC2_869, "resume", ref _mc4373[526]);
}
} catch (System.Exception _ex4377) {
V e_4378 = default;
e_4378 = Caught(_ex4377);
return V.Null;
}
return AC2_869;
return default;
}, 0, "", true);
friends_849 = InvokeC(InvokeC(ctx_752, "opponent", ref _mc4078[529], ((V)(4D))), "map", ref _mc4078[530], Fn((V _arrowThis4387, int _argc4379, V key_4385, V i_4386, V _a4383, V _a4384, V[] _rest4380) => {
MC[] _mc4389 = _mc;
V c_4388 = default;
c_4388 = InvokeC(ctx_752, "creature", ref _mc4389[527], key_4385, Lit(ref _sh[230], _ln[230], ((V)((SEqN(i_4386, 1D) ? (-20D) : (SEqN(i_4386, 2D) ? 20D : 0D))))));
InvokeC(c_4388, "set", ref _mc4389[528], ((V)((-600D))), ((V)(342D)), ((V)(128D)));
return Lit(ref _sh[231], _ln[231], c_4388, key_4385);
return default;
}, 2, "", true));
Call(pace_859, V.Undef, ((V)(6D)), ((V)(1D)));
Call(reset_861, V.Undef);
Call(camera_875, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_876, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__877, V.Undef, ((V)(0D)), ((V)(0D)));
return api_863;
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
