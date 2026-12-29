// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H118(double d_116) { return ((d_116 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:171), called directly
        static double H1029(double px_1030) { return (px_1030 / 52D); }
        // eo (yg-slide.js:743), called directly
        static double H2545(double x_2477) { return (1D - ((1D - x_2477) * (1D - x_2477))); }
        // r4 (yg-slide.js:497), called directly
        static double H3054(double x_3040) { return (Round((x_3040 * 10000D)) / 10000D); }
        // SMf (yg-slide.js:144), called directly
        static double H3779(double x_3720) { x_3720 = Max(0D, Min(1D, x_3720)); return ((x_3720 * x_3720) * (3D - (2D * x_3720))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1521);
_mc = NewMC(518);
_sh = new Shape[228];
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
new string[] { "c", "f", "g", "src" },
new string[] { "cls", "style" },
new string[] { "cls", "style" },
new string[] { "col", "v" },
new string[] { "lane", "lv", "phase", "s", "l", "tgt", "h", "ha", "vh", "v", "top", "lc", "sc", "stun", "boostT", "punch", "nitro", "inv", "sur", "mud", "boosts", "bonks", "shake", "toldPool", "k", "fan" },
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
MC[] _mc4364 = _mc;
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
InvokeC(YG_16, "add", ref _mc4364[517], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_69).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self745, int _argc746, V ctx_752, V _a749, V _a750, V _a751, V[] _rest747) => {
MC[] _mc4046 = _mc;
IC[] _ic3696 = _ic;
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
V scB_772 = default;
V wF_773 = default;
V gStartF_774 = default;
V gFront_775 = default;
V gNear_776 = default;
V gEndF_777 = default;
V gLawnNear_778 = default;
V gCloudF_779 = default;
V scF_780 = default;
V speedL_781 = default;
V hud_782 = default;
V meSh_783 = default;
V stands_784 = default;
V riderD_785 = default;
V sortIn_786 = default;
V addStand_787 = default;
V dropStand_788 = default;
V chunks_789 = default;
V Lp_790 = default;
V post_791 = default;
V spans_792 = default;
V qh_793 = default;
V strip_794 = default;
V edge2_795 = default;
V surface_796 = default;
Tup SHL_797 = default;
V shadow_798 = default;
V farWall_799 = default;
V nearSide_800 = default;
V addGround_801 = default;
V ins_802 = default;
V cloud_803 = default;
V buildChunk_804 = default;
V dropChunk_805 = default;
V ensure_806 = default;
V buildStatic_807 = default;
V items_808 = default;
double nextI_809 = 0;
V alive_810 = default;
V gen_811 = default;
V spawn_812 = default;
V despawn_813 = default;
V goldGlow_814 = default;
V feed_815 = default;
V sp_816 = default;
V ARC_817 = default;
double arcL_818 = 0;
V arc_819 = default;
V spArc_820 = default;
V spSt_821 = default;
V spSh_822 = default;
V spTx_823 = default;
V tierG_824 = default;
V tierR_825 = default;
V tierTx_826 = default;
double spK_827 = 0;
V spAt_828 = default;
V meter_829 = default;
V nStreak_830 = default;
double NLINES_831 = 0;
V lines_832 = default;
V flash_833 = default;
V AU_834 = default;
V windOn_835 = default;
V windSet_836 = default;
V windOff_837 = default;
V me_838 = default;
V C0_839 = default;
V C1_840 = default;
V RIDE0_841 = default;
V RIDE1_842 = default;
double Z0_843 = 0;
V tNow_844 = default;
V friends_845 = default;
V pool_846 = default;
V dive_847 = default;
V WINGED_848 = default;
V HUP_849 = default;
V st_850 = default;
V scr_851 = default;
V pad_852 = default;
V padOn_853 = default;
double warm_854 = 0;
V pace_855 = default;
V lane_856 = default;
V reset_857 = default;
V drag_858 = default;
V api_859 = default;
V botSteer_860 = default;
V hits_861 = default;
V launch_862 = default;
V unflash_863 = default;
V transition_864 = default;
V AC2_865 = default;
V NOAC_866 = default;
V snd_867 = default;
V beep_868 = default;
V diveScene_869 = default;
V poolScene_870 = default;
V camera_871 = default;
V place_872 = default;
V hud__873 = default;
if (_self745.IsNullish) _self745 = GlobalV;
sortIn_786 = Fn((V _self874, int _argc875, V o_881, V fr_882, V _a879, V _a880, V[] _rest876) => {
MC[] _mc888 = _mc;
IC[] _ic886 = _ic;
V par_883 = default;
V @ref_884 = default;
if (_self874.IsNullish) _self874 = GlobalV;
par_883 = (Truthy(fr_882) ? gFront_775 : gBack_771);
@ref_884 = V.Null;
{
V c_885 = default;
c_885 = GetC(par_883, "firstChild", ref _ic886[42]);
while (true) {
if (!(Truthy(c_885))) break;
if (Gt(GetC(c_885, "_d", ref _ic886[43]), GetC(o_881, "d", ref _ic886[44]))) {
@ref_884 = c_885;
break;
}
c_885 = GetC(c_885, "nextSibling", ref _ic886[45]);
}
}
SetC(GetC(o_881, "el", ref _ic886[47]), "_d", GetC(o_881, "d", ref _ic886[46]), ref _ic886[48]);
InvokeC(par_883, "insertBefore", ref _mc888[25], GetC(o_881, "el", ref _ic886[49]), @ref_884);
SetC(o_881, "fr", fr_882, ref _ic886[50]);
return default;
}, 2, "sortIn", false);
addStand_787 = Fn((V _self889, int _argc890, V html_896, V s_897, V l_898, V h_899, V[] _rest891) => {
MC[] _mc904 = _mc;
IC[] _ic903 = _ic;
V el_900 = default;
V o_901 = default;
if (_self889.IsNullish) _self889 = GlobalV;
el_900 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_897, l_898, (h_899 is var _t902 && Truthy(_t902) ? _t902 : ((V)(0D)))))).S(")").End()))));
SetC(el_900, "innerHTML", html_896, ref _ic903[51]);
o_901 = Lit(ref _sh[31], _ln[31], el_900, CallT(Wp_29, V.Undef, s_897, l_898, ((V)(0D))).Get(1), V.Null);
PushC(stands_784, ref _mc904[26], o_901);
Call(sortIn_786, V.Undef, o_901, (Gt(GetC(o_901, "d", ref _ic903[52]), riderD_785) ? V.True : V.False));
return o_901;
return default;
}, 4, "addStand", false);
dropStand_788 = Fn((V _self905, int _argc906, V o_912, V _a909, V _a910, V _a911, V[] _rest907) => {
MC[] _mc915 = _mc;
IC[] _ic914 = _ic;
V i_913 = default;
if (_self905.IsNullish) _self905 = GlobalV;
InvokeC(GetC(o_912, "el", ref _ic914[53]), "remove", ref _mc915[27]);
i_913 = InvokeC(stands_784, "indexOf", ref _mc915[28], o_912);
if (GeN(i_913, 0D)) {
InvokeC(stands_784, "splice", ref _mc915[29], i_913, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_796 = Fn((V _self916, int _argc917, V a_923, V b_924, V _a921, V _a922, V[] _rest918) => {
MC[] _mc939 = _mc;
IC[] _ic928 = _ic;
V L_925 = default;
JsStrBuf d_926 = null;
V R_927 = default;
if (_self916.IsNullish) _self916 = GlobalV;
L_925 = GetK(LOOK_68, look_757);
d_926 = new JsStrBuf("");
if (Le(b_924, a_923)) {
return ((V)(d_926.Str));
}
if (Truthy(GetC(L_925, "bands", ref _ic928[54]))) {
V n_929 = default;
n_929 = GetLen(GetC(L_925, "bands", ref _ic928[55]));
InvokeC(GetC(L_925, "bands", ref _ic928[56]), "forEach", ref _mc939[30], Fn((V _arrowThis938, int _argc930, V c_936, V i_937, V _a934, V _a935, V[] _rest931) => {
d_926.S("<path d=\"").V(Call(qh_793, V.Undef, a_923, b_924, ((V)(((-1D) + ((2D * ToNum(i_937)) / ToNum(n_929))))), ((V)(((-1D) + ((2D * ToNum(Add(i_937, ((V)(1D))))) / ToNum(n_929))))), ((V)(0D)))).S("\" fill=\"").V(c_936).S("\" stroke=\"").V(c_936).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_940 = 0;
s_940 = (System.Math.Floor((ToNum(a_923) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_940)), b_924))) break;
double x0_942 = 0;
double x1_943 = 0;
x0_942 = Max(s_940, ToNum(a_923));
x1_943 = Min((s_940 + 36D), ToNum(b_924));
d_926.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_942)), ((V)(x1_943)), ((V)((-1D))), ((V)(1D)), Call(HS_64, V.Undef, ((V)(x0_942))), Call(HS_64, V.Undef, ((V)(x1_943))))).S("\" fill=\"").V(GetIdx(GetC(L_925, "planks", ref _ic928[57]), ((double)(ToInt32(Round((s_940 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_925, "seam", ref _ic928[58])).S("\" stroke-width=\"1\"/>");
s_940 = (s_940 + 36D);
}
}
}
if (Truthy(GetC(L_925, "gut", ref _ic928[59]))) {
d_926.S("<path d=\"").V(Call(qh_793, V.Undef, a_923, b_924, ((V)((-1D))), ((V)((-0.9))), ((V)(0D)))).V(Call(qh_793, V.Undef, a_923, b_924, ((V)(0.9)), ((V)(1D)), ((V)(0D)))).S("\" fill=\"").V(GetC(L_925, "gut", ref _ic928[60])).S("\"/>");
d_926.S("<path d=\"").V(Call(edge2_795, V.Undef, a_923, b_924, ((V)((-0.9))), ((V)(0D)))).V(Call(edge2_795, V.Undef, a_923, b_924, ((V)(0.9)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V((GetC(L_925, "ol", ref _ic928[61]) is var _t944 && Truthy(_t944) ? _t944 : ((V)("#4b3b22")))).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.4\"/>");
}
{
foreach (V _k945 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_946 = default;
lb_946 = _k945;
{
double s_947 = 0;
s_947 = (System.Math.Floor((ToNum(a_923) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_947)), b_924))) break;
double x0_949 = 0;
double x1_950 = 0;
x0_949 = Max(s_947, ToNum(a_923));
x1_950 = Min((s_947 + 42D), ToNum(b_924));
if ((x1_950 > x0_949)) {
d_926.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_949)), ((V)(x1_950)), ((V)((ToNum(lb_946) - 0.04))), Add(lb_946, ((V)(0.04))), Call(HS_64, V.Undef, ((V)(x0_949))), Call(HS_64, V.Undef, ((V)(x1_950))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_925, "lane", ref _ic928[62]) is var _t951 && Truthy(_t951) ? _t951 : ((V)(1D)))).S("\"/>");
}
s_947 = (s_947 + 70D);
}
}
}
}
{
foreach (V _k952 in new JsIter(LANES_39)) {
V lc_953 = default;
lc_953 = _k952;
{
V s_954 = default;
s_954 = ((V)(((System.Math.Ceiling((ToNum(a_923) / 210D)) * 210D) + 100D)));
while (true) {
V s_954_it = s_954;
if (!(Lt(Add(s_954_it, ((V)(30D))), b_924))) break;
if (!(Truthy(InvokeC(items_808, "some", ref _mc939[31], Fn((V _arrowThis963, int _argc956, V q_962, V _a959, V _a960, V _a961, V[] _rest957) => {
IC[] _ic964 = _ic;
return (((SEqS(GetC(q_962, "k", ref _ic964[63]), "gold") && SEq(GetC(q_962, "l", ref _ic964[64]), lc_953)) && (System.Math.Abs((ToNum(GetC(q_962, "s", ref _ic964[65])) - ToNum(s_954_it))) < 140D)) ? V.True : V.False);
}, 1, "", true))))) {
d_926.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s_954_it, ((V)((ToNum(lc_953) - 0.22))), Call(HS_64, V.Undef, s_954_it)), Call(Wp_29, V.Undef, Add(s_954_it, ((V)(22D))), lc_953, Call(HS_64, V.Undef, Add(s_954_it, ((V)(22D))))), Call(Wp_29, V.Undef, s_954_it, Add(lc_953, ((V)(0.22))), Call(HS_64, V.Undef, s_954_it)), Call(Wp_29, V.Undef, ((V)((ToNum(s_954_it) - 12D))), Add(lc_953, ((V)(0.22))), Call(HS_64, V.Undef, ((V)((ToNum(s_954_it) - 12D))))), Call(Wp_29, V.Undef, Add(s_954_it, ((V)(10D))), lc_953, Call(HS_64, V.Undef, Add(s_954_it, ((V)(10D))))), Call(Wp_29, V.Undef, ((V)((ToNum(s_954_it) - 12D))), ((V)((ToNum(lc_953) - 0.22))), Call(HS_64, V.Undef, ((V)((ToNum(s_954_it) - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_925, "arrow", ref _ic928[66]) is var _t965 && Truthy(_t965) ? _t965 : ((V)(0.55)))).S("\"/>");
}
s_954 = s_954_it;
s_954 = Add(s_954, ((V)(210D)));
}
}
}
}
{
double s_966 = 0;
s_966 = (System.Math.Ceiling((ToNum(a_923) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_966)), b_924))) break;
V seam_968 = default;
seam_968 = (((s_966 % 150D) == 0D) ? V.True : V.False);
d_926.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_966)), ((V)((-1D))), Call(HS_64, V.Undef, ((V)(s_966)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_966)), ((V)(1D)), Call(HS_64, V.Undef, ((V)(s_966)))))).S("\" stroke=\"").V(GetC(L_925, "seam", ref _ic928[67])).S("\" stroke-width=\"").N((Truthy(seam_968) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_968) ? 0.75 : 0.45)).S("\"/>");
s_966 = (s_966 + 50D);
}
}
R_927 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_923)) + 7D))));
{
double k_969 = 0;
k_969 = 0D;
while (true) {
if (!((k_969 < 4D))) break;
V s_971 = default;
double l_972 = 0;
V e_973 = default;
s_971 = Add(a_923, ((V)((ToNum(Call(R_927, V.Undef)) * (ToNum(b_924) - ToNum(a_923))))));
l_972 = ((-0.8) + (ToNum(Call(R_927, V.Undef)) * 1.6));
e_973 = Add(Add(s_971, ((V)(26D))), ((V)((ToNum(Call(R_927, V.Undef)) * 20D))));
if (Lt(Add(s_971, ((V)(40D))), b_924)) {
d_926.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_971, ((V)(l_972)), Call(HS_64, V.Undef, s_971)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_973, ((V)(l_972)), Call(HS_64, V.Undef, e_973)))).S("\" stroke=\"").V(GetC(L_925, "shine", ref _ic928[68])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_969++;
}
}
return ((V)(d_926.Str));
return default;
}, 2, "surface", false);
addGround_801 = Fn((V _self974, int _argc975, V html_981, V s_982, V l_983, V _a980, V[] _rest976) => {
MC[] _mc991 = _mc;
IC[] _ic988 = _ic;
V par_984 = default;
V d_985 = default;
V el_986 = default;
V @ref_987 = default;
if (_self974.IsNullish) _self974 = GlobalV;
par_984 = (GtN(l_983, 0D) ? gLawnFar_762 : gLawnNear_778);
d_985 = CallT(Wp_29, V.Undef, s_982, l_983, ((V)(0D))).Get(1);
el_986 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_982, l_983, ((V)(0D))))).S(")").End()))));
SetC(el_986, "innerHTML", html_981, ref _ic988[69]);
SetC(el_986, "_d", d_985, ref _ic988[70]);
@ref_987 = V.Null;
{
V c_989 = default;
c_989 = GetC(par_984, "firstChild", ref _ic988[71]);
while (true) {
if (!(Truthy(c_989))) break;
if (Gt(GetC(c_989, "_d", ref _ic988[72]), d_985)) {
@ref_987 = c_989;
break;
}
c_989 = GetC(c_989, "nextSibling", ref _ic988[73]);
}
}
InvokeC(par_984, "insertBefore", ref _mc991[32], el_986, @ref_987);
return Lit(ref _sh[33], _ln[33], el_986);
return default;
}, 3, "addGround", false);
buildChunk_804 = Fn((V _self992, int _argc993, V i_999, V _a996, V _a997, V _a998, V[] _rest994) => {
MC[] _mc1068 = _mc;
IC[] _ic1049 = _ic;
double s0_1000 = 0;
double s1_1001 = 0;
V R_1002 = default;
V sec_1003 = default;
JsStrBuf d_1004 = null;
JsStrBuf dn_1005 = null;
JsStrBuf dc_1006 = null;
V dcf_1007 = default;
V clear_1008 = default;
V gl_1009 = default;
V g_1010 = default;
V gn_1011 = default;
V gc_1012 = default;
V gcf_1013 = default;
V st_1014 = default;
double n_1015 = 0;
if (_self992.IsNullish) _self992 = GlobalV;
s0_1000 = (ToNum(i_999) * CS_46);
s1_1001 = (s0_1000 + CS_46);
R_1002 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_999) * 37D)))));
sec_1003 = Call(secAt_61, V.Undef, ((V)(s0_1000)));
d_1004 = JsStrBuf.Local("");
dn_1005 = JsStrBuf.Local("");
dc_1006 = JsStrBuf.Local("");
dcf_1007 = ((V)(""));
clear_1008 = Fn((V _arrowThis1024, int _argc1016, V s_1022, V lp_1023, V _a1020, V _a1021, V[] _rest1017) => {
return ((((LtN(s_1022, 60D) && GtN(s_1022, (T0_53 - 170D))) && GtN(lp_1023, (-170D))) && LtN(lp_1023, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_1025 = 0;
k_1025 = 0D;
while (true) {
if (!((k_1025 < 4D))) break;
double s_1027 = 0;
double lp_1028 = 0;
s_1027 = (s0_1000 + (ToNum(Call(R_1002, V.Undef)) * CS_46));
lp_1028 = ((k_1025 > 1D) ? ((-90D) - (ToNum(Call(R_1002, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_1002, V.Undef)) * 380D)));
if (Truthy(Call(clear_1008, V.Undef, ((V)(s_1027)), ((V)(lp_1028))))) {
goto _cont1026;
}
d_1004.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_1002, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_1002, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_1025)), i_999))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1027)), ((V)(H1029(lp_1028))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_1025) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont1026: ;
k_1025++;
}
}
{
double k_1031 = 0;
k_1031 = 0D;
while (true) {
if (!((k_1031 < 26D))) break;
double s_1033 = 0;
double lp_1034 = 0;
Tup p_1035 = default;
double q_1036 = 0;
s_1033 = (s0_1000 + (ToNum(Call(R_1002, V.Undef)) * CS_46));
lp_1034 = ((k_1031 < 11D) ? ((-75D) - (ToNum(Call(R_1002, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_1002, V.Undef)) * 420D)));
p_1035 = CallT(Wp_29, V.Undef, ((V)(s_1033)), ((V)(H1029(lp_1034))), ((V)(0D)));
q_1036 = (0.8 + (ToNum(Call(R_1002, V.Undef)) * 0.5));
if (Truthy(Call(clear_1008, V.Undef, ((V)(s_1033)), ((V)(lp_1034))))) {
goto _cont1032;
}
d_1004.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1035.Get(0)) - (4D * q_1036)))))).S(" ").V(Call(r2_20, V.Undef, p_1035.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1036))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1036))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1036))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1036))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1036))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1036))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1036))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1036))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont1032: ;
k_1031++;
}
}
{
double k_1037 = 0;
k_1037 = 0D;
while (true) {
if (!((k_1037 < 8D))) break;
double s_1039 = 0;
double lp_1040 = 0;
Tup p_1041 = default;
V c_1042 = default;
s_1039 = (s0_1000 + (ToNum(Call(R_1002, V.Undef)) * CS_46));
lp_1040 = (LtN(Call(R_1002, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_1002, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_1002, V.Undef)) * 380D)));
p_1041 = CallT(Wp_29, V.Undef, ((V)(s_1039)), ((V)(H1029(lp_1040))), ((V)(0D)));
c_1042 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1037 % 4D));
if (Truthy(Call(clear_1008, V.Undef, ((V)(s_1039)), ((V)(lp_1040))))) {
goto _cont1038;
}
{
double j_1043 = 0;
j_1043 = 0D;
while (true) {
if (!((j_1043 < 5D))) break;
d_1004.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1041.Get(0), ((V)((FdLibm.Cos((j_1043 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1041.Get(1), ((V)((FdLibm.Sin((j_1043 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1042).S("\"/>");
j_1043++;
}
}
_cont1038: ;
k_1037++;
}
}
if (SEqS(sec_1003, "farm")) {
{
double k_1045 = 0;
k_1045 = 0D;
while (true) {
if (!((k_1045 < 2D))) break;
double s_1047 = 0;
double lp_1048 = 0;
s_1047 = (s0_1000 + (ToNum(Call(R_1002, V.Undef)) * CS_46));
lp_1048 = (120D + (ToNum(Call(R_1002, V.Undef)) * 200D));
d_1004.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1045)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1047)), ((V)(H1029(lp_1048))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1045++;
}
}
}
if (((s0_1000 < RS_58) && (s1_1001 > SD0_54))) {
d_1004.V(Call(shadow_798, V.Undef, ((V)(Max(s0_1000, SD0_54))), ((V)(Min(s1_1001, RS_58)))));
}
gl_1009 = Call(ins_802, V.Undef, gLawn_761, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_999);
SetC(gl_1009, "innerHTML", ((V)(d_1004.Str)), ref _ic1049[74]);
d_1004.Set("");
if (((s0_1000 < RS_58) && (s1_1001 > SD0_54))) {
double a_1050 = 0;
double b_1051 = 0;
a_1050 = Max(s0_1000, SD0_54);
b_1051 = Min(s1_1001, RS_58);
d_1004.V(Add(Call(surface_796, V.Undef, ((V)(a_1050)), ((V)(b_1051))), Call(farWall_799, V.Undef, ((V)(a_1050)), ((V)(b_1051)))));
dn_1005.V(Call(nearSide_800, V.Undef, ((V)(a_1050)), ((V)(b_1051))));
}
g_1010 = Call(ins_802, V.Undef, gGround_767, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_999);
SetC(g_1010, "innerHTML", ((V)(d_1004.Str)), ref _ic1049[75]);
gn_1011 = Call(ins_802, V.Undef, gNear_776, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_999);
SetC(gn_1011, "innerHTML", ((V)(dn_1005.Str)), ref _ic1049[76]);
{
double k_1052 = 0;
k_1052 = 0D;
while (true) {
if (!((k_1052 < 5D))) break;
double s_1054 = 0;
V hs_1055 = default;
V far_1056 = default;
double l_1057 = 0;
double h_1058 = 0;
double q_1059 = 0;
s_1054 = (s0_1000 + (ToNum(Call(R_1002, V.Undef)) * CS_46));
hs_1055 = Call(HS_64, V.Undef, ((V)(s_1054)));
far_1056 = (LtN(Call(R_1002, V.Undef), 0.55) ? V.True : V.False);
l_1057 = (Truthy(far_1056) ? (1.7 + (ToNum(Call(R_1002, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_1002, V.Undef)) * 2.8)));
h_1058 = ((ToNum(hs_1055) - 70D) - (ToNum(Call(R_1002, V.Undef)) * 200D));
q_1059 = (0.7 + (ToNum(Call(R_1002, V.Undef)) * 0.8));
if ((GtN(hs_1055, 240D) && (h_1058 > 60D))) {
dc_1006.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1054)), ((V)(l_1057)), ((V)(h_1058))))).S(")\">").V(Call(cloud_803, V.Undef, ((V)(q_1059)), ((V)("#d6eaf6")))).S("</g>");
}
k_1052++;
}
}
Call(R_1002, V.Undef);
Call(R_1002, V.Undef);
Call(R_1002, V.Undef);
Call(R_1002, V.Undef);
Call(R_1002, V.Undef);
gc_1012 = Call(ins_802, V.Undef, gCloud_765, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_999);
SetC(gc_1012, "innerHTML", ((V)(dc_1006.Str)), ref _ic1049[77]);
gcf_1013 = Call(ins_802, V.Undef, gCloudF_779, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_999);
SetC(gcf_1013, "innerHTML", dcf_1007, ref _ic1049[78]);
st_1014 = Arr();
n_1015 = (8D + System.Math.Floor((ToNum(Call(R_1002, V.Undef)) * 4D)));
{
double k_1060 = 0;
k_1060 = 0D;
while (true) {
if (!((k_1060 < n_1015))) break;
double s_1062 = 0;
V far_1063 = default;
V r_1064 = default;
V html_1065 = default;
V lp_1066 = default;
s_1062 = (s0_1000 + (ToNum(Call(R_1002, V.Undef)) * CS_46));
far_1063 = (LtN(Call(R_1002, V.Undef), 0.62) ? V.True : V.False);
r_1064 = Call(R_1002, V.Undef);
html_1065 = V.Undef;
lp_1066 = V.Undef;
if (Truthy(far_1063)) {
lp_1066 = ((V)((95D + (ToNum(Call(R_1002, V.Undef)) * 380D))));
html_1065 = (SEqS(sec_1003, "farm") ? (LtN(r_1064, 0.6) ? Call(sunflower_84, V.Undef) : Call(tree_76, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_1003, "sprinkle") ? (LtN(r_1064, 0.45) ? Call(sprinkler_80, V.Undef) : (LtN(r_1064, 0.7) ? Call(pinwheel_79, V.Undef, ((V)("#5cb8ff"))) : Call(tree_76, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_1003, "garden") ? (LtN(r_1064, 0.3) ? Call(birdhouse_81, V.Undef) : (LtN(r_1064, 0.55) ? Call(bush_77, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1064, 0.65) && GtN(lp_1066, 200D)) ? Call(shed_82, V.Undef) : Call(tree_76, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1064, 0.5) ? Call(tree_76, V.Undef, ((V)((0.8 + (ToNum(Call(R_1002, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1064, 0.75) ? Call(bush_77, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_79, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1066 = ((V)(((-85D) - (ToNum(Call(R_1002, V.Undef)) * 30D))));
html_1065 = (LtN(r_1064, 0.45) ? Call(flowers_78, V.Undef, ((V)(((ToNum(i_999) * 7D) + k_1060)))) : (LtN(r_1064, 0.55) ? Call(flowers_78, V.Undef, ((V)((((ToNum(i_999) * 7D) + k_1060) + 3D)))) : (LtN(r_1064, 0.65) ? Call(pinwheel_79, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1060 % 3D))) : ((V)("")))));
if (GeN(r_1064, 0.65)) {
lp_1066 = ((V)(((-140D) - (ToNum(Call(R_1002, V.Undef)) * 180D))));
html_1065 = (GtN(r_1064, 0.9) ? Call(tree_76, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1064, 0.8) ? Call(bush_77, V.Undef, ((V)(1D)), ((V)((SEqS(sec_1003, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1064, 0.72) ? Call(fence_89, V.Undef, ((V)((84D + (Round((ToNum(Call(R_1002, V.Undef)) * 3D)) * 14D))))) : Call(bed_90, V.Undef, ((V)(((ToNum(i_999) * 5D) + k_1060)))))));
}
}
if (Truthy((html_1065 is var _t1067 && !Truthy(_t1067) ? _t1067 : (!(Truthy(Call(clear_1008, V.Undef, ((V)(s_1062)), lp_1066))) ? V.True : V.False)))) {
PushC(st_1014, ref _mc1068[33], Call(addGround_801, V.Undef, html_1065, ((V)(s_1062)), ((V)(H1029(ToNum(lp_1066))))));
}
k_1060++;
}
}
InvokeC(chunks_789, "set", ref _mc1068[34], i_999, Lit(ref _sh[34], _ln[34], g_1010, gn_1011, gl_1009, gc_1012, gcf_1013, st_1014));
return default;
}, 1, "buildChunk", false);
dropChunk_805 = Fn((V _self1069, int _argc1070, V i_1076, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
MC[] _mc1078 = _mc;
IC[] _ic1079 = _ic;
V c_1077 = default;
if (_self1069.IsNullish) _self1069 = GlobalV;
c_1077 = InvokeC(chunks_789, "get", ref _mc1078[35], i_1076);
if (!(Truthy(c_1077))) {
return default;
}
InvokeC(GetC(c_1077, "g", ref _ic1079[79]), "remove", ref _mc1078[36]);
InvokeC(GetC(c_1077, "gn", ref _ic1079[80]), "remove", ref _mc1078[37]);
InvokeC(GetC(c_1077, "gl", ref _ic1079[81]), "remove", ref _mc1078[38]);
InvokeC(GetC(c_1077, "gc", ref _ic1079[82]), "remove", ref _mc1078[39]);
InvokeC(GetC(c_1077, "gcf", ref _ic1079[83]), "remove", ref _mc1078[40]);
InvokeC(GetC(c_1077, "st", ref _ic1079[84]), "forEach", ref _mc1078[41], dropStand_788);
InvokeC(chunks_789, "delete", ref _mc1078[42], i_1076);
return default;
}, 1, "dropChunk", false);
ensure_806 = Fn((V _self1080, int _argc1081, V sc_1087, V z_1088, V _a1085, V _a1086, V[] _rest1082) => {
MC[] _mc1092 = _mc;
double a_1089 = 0;
double b_1090 = 0;
if (_self1080.IsNullish) _self1080 = GlobalV;
a_1089 = System.Math.Floor(((ToNum(sc_1087) - (700D / ToNum(z_1088))) / CS_46));
b_1090 = System.Math.Floor((ToNum(Add(sc_1087, ((V)((1300D / ToNum(z_1088)))))) / CS_46));
{
foreach (V _k1091 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_789, "keys", ref _mc1092[43])).V)) {
V i_1093 = default;
i_1093 = _k1091;
if ((LtN(i_1093, a_1089) || GtN(i_1093, b_1090))) {
Call(dropChunk_805, V.Undef, i_1093);
}
}
}
{
double i_1094 = 0;
i_1094 = a_1089;
while (true) {
if (!((i_1094 <= b_1090))) break;
if (!(Truthy(InvokeC(chunks_789, "has", ref _mc1092[44], ((V)(i_1094)))))) {
Call(buildChunk_804, V.Undef, ((V)(i_1094)));
}
i_1094++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_807 = Fn((V _self1096, int _argc1097, V _a1099, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
MC[] _mc1146 = _mc;
IC[] _ic1135 = _ic;
V L_1103 = default;
JsStrBuf b_1104 = null;
JsStrBuf f_1105 = null;
double a_1106 = 0;
double z_1107 = 0;
double lN_1108 = 0;
double lF_1109 = 0;
double RT_1110 = 0;
V bar_1111 = default;
V fp_1112 = default;
double N_1113 = 0;
V sAt_1114 = default;
JsStrBuf lip_1115 = null;
V edge_1116 = default;
V rev_1117 = default;
V endArt_1118 = default;
V lipB_1119 = default;
JsStrBuf lipF_1120 = null;
V lad_1121 = default;
if (_self1096.IsNullish) _self1096 = GlobalV;
L_1103 = GetK(LOOK_68, look_757);
b_1104 = new JsStrBuf("");
f_1105 = JsStrBuf.Local("");
a_1106 = T0_53;
z_1107 = SD0_54;
lN_1108 = (-1.15);
lF_1109 = 1.15;
RT_1110 = (HT_62 + 56D);
bar_1111 = Fn((V _arrowThis1130, int _argc1122, V pts_1128, V w_1129, V _a1126, V _a1127, V[] _rest1123) => {
MC[] _mc1131 = _mc;
IC[] _ic1132 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1128, "map", ref _mc1131[45], P2_30), "join", ref _mc1131[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1103, "postD", ref _ic1132[85])).S("\" stroke-width=\"").V(Add(w_1129, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1128, "map", ref _mc1131[47], P2_30), "join", ref _mc1131[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1103, "post", ref _ic1132[86])).S("\" stroke-width=\"").V(w_1129).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1104.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1106 - 14D))), ((V)((z_1107 + 20D))), ((V)((lN_1108 - 0.15))), ((V)((lF_1109 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_791, V.Undef, L_1103, ((V)(a_1106)), ((V)(lF_1109)), ((V)(0D)), ((V)(RT_1110)), ((V)(7D)))).V(Call(post_791, V.Undef, L_1103, ((V)(a_1106)), ((V)(lN_1108)), ((V)(0D)), ((V)(RT_1110)), ((V)(7D)))).V(Call(post_791, V.Undef, L_1103, ((V)(z_1107)), ((V)(lF_1109)), ((V)(0D)), ((V)(RT_1110)), ((V)(7D))));
{
double h_1133 = 0;
h_1133 = 6D;
while (true) {
if (!(((h_1133 + 80D) < HT_62))) break;
b_1104.V(Add(Add(Add(Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lF_1109)), ((V)(h_1133))), Call(Wp_29, V.Undef, ((V)(z_1107)), ((V)(lF_1109)), ((V)((h_1133 + 80D))))), ((V)(3D))), Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1107)), ((V)(lF_1109)), ((V)(h_1133))), Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lF_1109)), ((V)((h_1133 + 80D))))), ((V)(3D)))), Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lN_1108)), ((V)(h_1133))), Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lF_1109)), ((V)((h_1133 + 80D))))), ((V)(3D)))), Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lF_1109)), ((V)(h_1133))), Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lN_1108)), ((V)((h_1133 + 80D))))), ((V)(3D)))));
h_1133 = (h_1133 + 92D);
}
}
b_1104.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1106)), ((V)(z_1107)), ((V)(lN_1108)), ((V)(lF_1109)), ((V)(HT_62)))).S("\" fill=\"").V(GetC(L_1103, "deck", ref _ic1135[87])).S("\" stroke=\"").V(GetC(L_1103, "postD", ref _ic1135[88])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1136 = 0;
s_1136 = (a_1106 + 22D);
while (true) {
if (!((s_1136 < (z_1107 - 5D)))) break;
b_1104.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1136)), ((V)(lN_1108)), ((V)(HT_62))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1136)), ((V)(lF_1109)), ((V)(HT_62))))).S("\" stroke=\"").V(GetC(L_1103, "postD", ref _ic1135[89])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1136 = (s_1136 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1146[49], Fn((V _arrowThis1145, int _argc1138, V h_1144, V _a1141, V _a1142, V _a1143, V[] _rest1139) => {
b_1104.V(Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lN_1108)), Add(((V)(HT_62)), h_1144)), Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lF_1109)), Add(((V)(HT_62)), h_1144)), Call(Wp_29, V.Undef, ((V)(z_1107)), ((V)(lF_1109)), Add(((V)(HT_62)), h_1144))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1147 = 0;
l_1147 = (lN_1108 + 0.38);
while (true) {
if (!((l_1147 < (lF_1109 - 0.1)))) break;
b_1104.V(Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(l_1147)), ((V)(HT_62))), Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(l_1147)), ((V)((HT_62 + 54D))))), ((V)(2.8))));
l_1147 = (l_1147 + 0.38);
}
}
{
double s_1149 = 0;
s_1149 = (a_1106 + 30D);
while (true) {
if (!((s_1149 < (z_1107 - 8D)))) break;
b_1104.V(Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1149)), ((V)(lF_1109)), ((V)(HT_62))), Call(Wp_29, V.Undef, ((V)(s_1149)), ((V)(lF_1109)), ((V)((HT_62 + 54D))))), ((V)(2.8))));
s_1149 = (s_1149 + 30D);
}
}
b_1104.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1107)), ((V)(lF_1109)), ((V)((RT_1110 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1107)), ((V)(lF_1109)), ((V)((RT_1110 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1103, "bands", ref _ic1135[91])) ? GetI(GetC(L_1103, "bands", ref _ic1135[90]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1103, "postD", ref _ic1135[92])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lF_1109)), ((V)((RT_1110 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lF_1109)), ((V)((RT_1110 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1103, "bands", ref _ic1135[94])) ? GetI(GetC(L_1103, "bands", ref _ic1135[93]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1103, "postD", ref _ic1135[95])).S("\" stroke-width=\"1.5\"/>");
fp_1112 = Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lN_1108)), ((V)(RT_1110)));
b_1104.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1112)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1112, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1103, "postD", ref _ic1135[96])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1112, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1112, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1113 = 12D;
sAt_1114 = Fn((V _arrowThis1158, int _argc1151, V j_1157, V _a1154, V _a1155, V _a1156, V[] _rest1152) => {
return ((V)((RS_58 + (((ToNum(LEN_57) - RS_58) * ToNum(j_1157)) / N_1113))));
}, 1, "", true);
lip_1115 = new JsStrBuf("");
{
double j_1159 = 0;
j_1159 = 0D;
while (true) {
if (!((j_1159 < N_1113))) break;
V s0_1161 = default;
V s1_1162 = default;
V h0_1163 = default;
V h1_1164 = default;
s0_1161 = Call(sAt_1114, V.Undef, ((V)(j_1159)));
s1_1162 = Call(sAt_1114, V.Undef, ((V)((j_1159 + 1D))));
h0_1163 = Call(HS_64, V.Undef, s0_1161);
h1_1164 = Call(HS_64, V.Undef, s1_1162);
if (Truthy(GetC(L_1103, "bands", ref _ic1135[97]))) {
InvokeC(GetC(L_1103, "bands", ref _ic1135[99]), "forEach", ref _mc1146[50], Fn((V _arrowThis1173, int _argc1165, V c_1171, V i_1172, V _a1169, V _a1170, V[] _rest1166) => {
IC[] _ic1175 = _ic;
V n_1174 = default;
n_1174 = GetLen(GetC(L_1103, "bands", ref _ic1175[98]));
lip_1115.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1161, s1_1162, ((V)(((-1D) + ((2D * ToNum(i_1172)) / ToNum(n_1174))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1172, ((V)(1D))))) / ToNum(n_1174))))), h0_1163, h1_1164)).S("\" fill=\"").V(c_1171).S("\" stroke=\"").V(c_1171).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1115.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1161, s1_1162, ((V)((-1D))), ((V)(1D)), h0_1163, h1_1164)).S("\" fill=\"").V(GetIdx(GetC(L_1103, "planks", ref _ic1135[100]), ((double)(ToInt32(j_1159) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1103, "seam", ref _ic1135[101])).S("\" stroke-width=\"1\"/>");
}
lip_1115.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1161, ((V)((-1D))), h0_1163))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1161, ((V)(1D)), h0_1163))).S("\" stroke=\"").V(GetC(L_1103, "seam", ref _ic1135[102])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1159++;
}
}
edge_1116 = Fn((V _arrowThis1184, int _argc1176, V l_1182, V dh_1183, V _a1180, V _a1181, V[] _rest1177) => {
MC[] _mc1188 = _mc;
V o_1185 = default;
o_1185 = Arr();
{
double j_1186 = 0;
j_1186 = 0D;
while (true) {
if (!((j_1186 <= N_1113))) break;
PushC(o_1185, ref _mc1188[51], Call(Wp_29, V.Undef, Call(sAt_1114, V.Undef, ((V)(j_1186))), l_1182, Add(Call(HS_64, V.Undef, Call(sAt_1114, V.Undef, ((V)(j_1186)))), dh_1183)));
j_1186++;
}
}
return o_1185;
return default;
}, 2, "", true);
rev_1117 = Fn((V _arrowThis1196, int _argc1189, V q_1195, V _a1192, V _a1193, V _a1194, V[] _rest1190) => {
MC[] _mc1197 = _mc;
return InvokeC(InvokeC(q_1195, "slice", ref _mc1197[52]), "reverse", ref _mc1197[53]);
}, 1, "", true);
endArt_1118 = Fn((V _arrowThis1204, int _argc1198, V _a1200, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
V P_1205 = default;
double FZ_1206 = 0;
JsStrBuf e_1207 = null;
V pc_1208 = default;
P_1205 = FnTup((V _arrowThis1217, int _argc1209, V s_1215, V l_1216, V _a1213, V _a1214, V[] _rest1210) => {
return CallT(Wp_29, V.Undef, s_1215, l_1216, Add(Call(HS_64, V.Undef, s_1215), ((V)(0.6))));
}, 2, "", true);
FZ_1206 = (RS_58 - 1080D);
e_1207 = JsStrBuf.Local("");
{
double r_1218 = 0;
r_1218 = 0D;
while (true) {
if (!((r_1218 < 2D))) break;
{
double k_1220 = 0;
k_1220 = 0D;
while (true) {
if (!((k_1220 < 10D))) break;
e_1207.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1205, V.Undef, ((V)((FZ_1206 + (r_1218 * 26D)))), ((V)(((-1D) + (k_1220 / 5D))))), Call(P_1205, V.Undef, ((V)((FZ_1206 + ((r_1218 + 1D) * 26D)))), ((V)(((-1D) + (k_1220 / 5D))))), Call(P_1205, V.Undef, ((V)((FZ_1206 + ((r_1218 + 1D) * 26D)))), ((V)(((-1D) + ((k_1220 + 1D) / 5D))))), Call(P_1205, V.Undef, ((V)((FZ_1206 + (r_1218 * 26D)))), ((V)(((-1D) + ((k_1220 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1218 + k_1220)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1220++;
}
}
r_1218++;
}
}
pc_1208 = Fn((V _arrowThis1229, int _argc1222, V q_1228, V _a1225, V _a1226, V _a1227, V[] _rest1223) => {
MC[] _mc1237 = _mc;
V o_1230 = default;
o_1230 = Arr();
{
double j_1231 = 0;
j_1231 = 0D;
while (true) {
if (!(Lt(((V)(j_1231)), GetLen(q_1228)))) break;
V A_1233 = default;
V B_1234 = default;
A_1233 = GetIdx(q_1228, j_1231);
B_1234 = GetIdx(q_1228, ((j_1231 + 1D) % ToNum(GetLen(q_1228))));
{
double m_1235 = 0;
m_1235 = 0D;
while (true) {
if (!((m_1235 < 4D))) break;
PushC(o_1230, ref _mc1237[54], Call(P_1205, V.Undef, Call(lerp_19, V.Undef, GetI(A_1233, 0), GetI(B_1234, 0), ((V)((m_1235 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1233, 1), GetI(B_1234, 1), ((V)((m_1235 / 4D))))));
m_1235++;
}
}
j_1231++;
}
}
return o_1230;
return default;
}, 1, "", true);
{
double s0_1238 = 0;
s0_1238 = (ToNum(LEN_57) - 246D);
while (true) {
if (!((s0_1238 > (FZ_1206 + 60D)))) break;
e_1207.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1208, V.Undef, Arr(Arr(((V)(s0_1238)), ((V)((-0.92)))), Arr(((V)((s0_1238 + 170D))), ((V)(0D))), Arr(((V)(s0_1238)), ((V)(0.92))), Arr(((V)((s0_1238 + 64D))), ((V)(0.92))), Arr(((V)((s0_1238 + 234D))), ((V)(0D))), Arr(((V)((s0_1238 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1238 = (s0_1238 - 260D);
}
}
return ((V)(e_1207.Str));
return default;
}, 0, "", true);
lipB_1119 = Call(shadow_798, V.Undef, ((V)(RS_58)), Add(LEN_57, ((V)(10D))));
lipB_1119 = ((V)(JsStrBuf.Begin().V(lipB_1119).S(lip_1115.Str).V(Call(endArt_1118, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1116, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1146[55], Call(rev_1117, V.Undef, Call(edge_1116, V.Undef, ((V)(1D)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1103, "face", ref _ic1135[103])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1116, V.Undef, ((V)(1D)), ((V)(WH_49))), "concat", ref _mc1146[56], Call(rev_1117, V.Undef, Call(edge_1116, V.Undef, ((V)(1.12)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1103, "top", ref _ic1135[104])).S("\" stroke=\"").V(GetC(L_1103, "side", ref _ic1135[105])).S("\" stroke-width=\"1\"/>").End()));
lipF_1120 = JsStrBuf.Local("");
lipF_1120.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1116, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1146[57], Call(rev_1117, V.Undef, Call(edge_1116, V.Undef, ((V)((-1.12))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1103, "side", ref _ic1135[106])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1116, V.Undef, ((V)((-1.12))), ((V)(WH_49))), "concat", ref _mc1146[58], Call(rev_1117, V.Undef, Call(edge_1116, V.Undef, ((V)((-1D))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1103, "top", ref _ic1135[107])).S("\" stroke=\"").V(GetC(L_1103, "side", ref _ic1135[108])).S("\" stroke-width=\"1\"/>");
{
V hE_1240 = default;
V cap_1241 = default;
hE_1240 = Call(HS_64, V.Undef, LEN_57);
cap_1241 = Fn((V _arrowThis1250, int _argc1242, V l0_1248, V l1_1249, V _a1246, V _a1247, V[] _rest1243) => {
IC[] _ic1251 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, LEN_57, l0_1248, ((V)((ToNum(hE_1240) - 9D)))), Call(Wp_29, V.Undef, LEN_57, l1_1249, ((V)((ToNum(hE_1240) - 9D)))), Call(Wp_29, V.Undef, LEN_57, l1_1249, Add(hE_1240, ((V)(WH_49)))), Call(Wp_29, V.Undef, LEN_57, l0_1248, Add(hE_1240, ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_1103, "side", ref _ic1251[109])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1119 = ((V)(JsStrBuf.Begin().V(lipB_1119).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, LEN_57, ((V)((-1.12))), ((V)((ToNum(hE_1240) - 9D)))), Call(Wp_29, V.Undef, LEN_57, ((V)(1.12)), ((V)((ToNum(hE_1240) - 9D)))), Call(Wp_29, V.Undef, LEN_57, ((V)(1.12)), hE_1240), Call(Wp_29, V.Undef, LEN_57, ((V)((-1.12))), hE_1240)))).S("\" fill=\"").V(GetC(L_1103, "side", ref _ic1135[110])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, LEN_57, ((V)((-1D))), Add(hE_1240, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, LEN_57, ((V)(1D)), Add(hE_1240, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1241, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1120.V(Call(cap_1241, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_766, "innerHTML", ((V)(b_1104.Str)), ref _ic1135[111]);
SetC(gEnd_768, "innerHTML", lipB_1119, ref _ic1135[112]);
SetC(gEndF_777, "innerHTML", ((V)(lipF_1120.Str)), ref _ic1135[113]);
f_1105.V(Add(Call(post_791, V.Undef, L_1103, ((V)(a_1106)), ((V)(lN_1108)), ((V)(0D)), ((V)(RT_1110)), ((V)(7D))), Call(post_791, V.Undef, L_1103, ((V)(z_1107)), ((V)(lN_1108)), ((V)(0D)), ((V)(RT_1110)), ((V)(7D)))));
lad_1121 = FnTup((V _arrowThis1259, int _argc1252, V s_1258, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
return new Tup(Call(Wp_29, V.Undef, s_1258, ((V)((lN_1108 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1258, ((V)(lN_1108)), ((V)((HT_62 + 18D)))));
}, 1, "", true);
f_1105.V(Add(Call(bar_1111, V.Undef, Call(lad_1121, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1111, V.Undef, Call(lad_1121, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1260 = 0;
h_1260 = 6D;
while (true) {
if (!(((h_1260 + 80D) < HT_62))) break;
f_1105.V(Add(Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lN_1108)), ((V)(h_1260))), Call(Wp_29, V.Undef, ((V)(z_1107)), ((V)(lN_1108)), ((V)((h_1260 + 80D))))), ((V)(3D))), Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1107)), ((V)(lN_1108)), ((V)(h_1260))), Call(Wp_29, V.Undef, ((V)(a_1106)), ((V)(lN_1108)), ((V)((h_1260 + 80D))))), ((V)(3D)))));
h_1260 = (h_1260 + 92D);
}
}
{
double k_1262 = 0;
k_1262 = 1D;
while (true) {
if (!((k_1262 <= 38D))) break;
double h_1264 = 0;
double l_1265 = 0;
h_1264 = ((k_1262 * HT_62) / 39D);
l_1265 = ((lN_1108 - 1D) + ((1D * h_1264) / (HT_62 + 18D)));
f_1105.V(Call(bar_1111, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1265)), ((V)(h_1264))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1265)), ((V)(h_1264)))), ((V)(3D))));
k_1262++;
}
}
SetC(gStartF_774, "innerHTML", ((V)(f_1105.Str)), ref _ic1135[114]);
return default;
}, 0, "buildStatic", false);
gen_811 = Fn((V _self1266, int _argc1267, V seed_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
MC[] _mc1347 = _mc;
V R_1274 = default;
V @out_1275 = default;
V SW_1276 = default;
V OUT_1277 = default;
double sw_1278 = 0;
V add_1279 = default;
V LN_1280 = default;
V rampRow_1281 = default;
double s_1282 = 0;
double GAP_1283 = 0;
double GAPL_1284 = 0;
V res_1285 = default;
V rowS_1286 = default;
double sh_1287 = 0;
double aft_1288 = 0;
if (_self1266.IsNullish) _self1266 = GlobalV;
R_1274 = Call(rnd_37, V.Undef, seed_1273);
@out_1275 = Arr();
SW_1276 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1277 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1278 = 0D;
add_1279 = Fn((V _arrowThis1299, int _argc1289, V t_1295, V s_1296, V l_1297, V x_1298, V[] _rest1290) => {
MC[] _mc1300 = _mc;
if (Truthy(GetK(OUT_1277, t_1295))) {
t_1295 = GetIdx(SW_1276, (sw_1278++ % 3D));
}
PushC(@out_1275, ref _mc1300[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1295, s_1296, l_1297, ((V)(0D))), GetK(DEF_67, t_1295), x_1298));
return default;
}, 4, "", true);
LN_1280 = LANES_39;
rampRow_1281 = Fn((V _arrowThis1308, int _argc1301, V s_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
V r_1309 = default;
double n_1310 = 0;
double a_1311 = 0;
r_1309 = Call(R_1274, V.Undef);
n_1310 = (LtN(r_1309, 0.4) ? 1D : (LtN(r_1309, 0.8) ? 2D : 3D));
a_1311 = System.Math.Floor((ToNum(Call(R_1274, V.Undef)) * (4D - n_1310)));
Call(add_1279, V.Undef, ((V)("ramp")), s_1307, ((V)((ToNum(Add(GetIdx(LN_1280, a_1311), GetIdx(LN_1280, ((a_1311 + n_1310) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1310) - 0.03))))), ((V)(n_1310))));
Call(add_1279, V.Undef, ((V)("log")), Add(s_1307, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1282 = 740D;
while ((s_1282 < (RS_58 - 1150D))) {
V sec_1312 = default;
V r_1313 = default;
double ai_1314 = 0;
V A_1315 = default;
V B_1316 = default;
V soft_1317 = default;
sec_1312 = Call(secAt_61, V.Undef, ((V)(s_1282)));
r_1313 = Call(R_1274, V.Undef);
ai_1314 = System.Math.Floor((ToNum(Call(R_1274, V.Undef)) * 3D));
A_1315 = GetIdx(LN_1280, ai_1314);
B_1316 = GetIdx(LN_1280, (((ai_1314 + 1D) + System.Math.Floor((ToNum(Call(R_1274, V.Undef)) * 2D))) % 3D));
soft_1317 = Fn((V _arrowThis1324, int _argc1318, V _a1320, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1274, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1312, "meadow")) {
if (LtN(r_1313, 0.34)) {
Call(add_1279, V.Undef, Call(soft_1317, V.Undef), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.6)) {
Call(add_1279, V.Undef, ((V)("slick")), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.85)) {
Call(add_1279, V.Undef, Call(soft_1317, V.Undef), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("slick")), ((V)((s_1282 + 20D))), B_1316);
} else {
if ((s_1282 > 3000D)) {
Call(rampRow_1281, V.Undef, ((V)(s_1282)));
} else {
Call(add_1279, V.Undef, Call(soft_1317, V.Undef), ((V)(s_1282)), A_1315);
}
}
}
}
} else {
if (SEqS(sec_1312, "garden")) {
if (LtN(r_1313, 0.25)) {
Call(add_1279, V.Undef, ((V)("gnome")), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.45)) {
Call(add_1279, V.Undef, ((V)("gnome")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("bucket")), ((V)((s_1282 + 200D))), B_1316);
} else {
if (LtN(r_1313, 0.6)) {
Call(add_1279, V.Undef, ((V)("mud")), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.8)) {
Call(add_1279, V.Undef, ((V)("slick")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("gnome")), ((V)((s_1282 + 190D))), A_1315);
} else {
if (LtN(r_1313, 0.9)) {
Call(add_1279, V.Undef, ((V)("gold")), ((V)(s_1282)), A_1315);
} else {
Call(rampRow_1281, V.Undef, ((V)(s_1282)));
}
}
}
}
}
} else {
if (SEqS(sec_1312, "farm")) {
if (LtN(r_1313, 0.25)) {
Call(add_1279, V.Undef, ((V)("hay")), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.45)) {
Call(add_1279, V.Undef, ((V)("hay")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("hay")), ((V)((s_1282 + 210D))), B_1316);
} else {
if (LtN(r_1313, 0.62)) {
Call(rampRow_1281, V.Undef, ((V)(s_1282)));
} else {
if (LtN(r_1313, 0.78)) {
Call(add_1279, V.Undef, ((V)("mud")), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.92)) {
Call(add_1279, V.Undef, ((V)("hay")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("slick")), ((V)(s_1282)), B_1316);
} else {
Call(add_1279, V.Undef, ((V)("hay")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("gold")), ((V)((s_1282 + 160D))), B_1316);
}
}
}
}
}
} else {
if (SEqS(sec_1312, "sprinkle")) {
if (LtN(r_1313, 0.28)) {
Call(add_1279, V.Undef, ((V)("slick")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("slick")), ((V)((s_1282 + 200D))), B_1316);
} else {
if (LtN(r_1313, 0.45)) {
Call(add_1279, V.Undef, ((V)("rock")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("slick")), ((V)(s_1282)), B_1316);
} else {
if (LtN(r_1313, 0.62)) {
Call(add_1279, V.Undef, ((V)("rock")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("rock")), ((V)((s_1282 + 210D))), B_1316);
} else {
if (LtN(r_1313, 0.74)) {
Call(add_1279, V.Undef, ((V)("mud")), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.86)) {
Call(add_1279, V.Undef, ((V)("gold")), ((V)(s_1282)), A_1315);
} else {
Call(rampRow_1281, V.Undef, ((V)(s_1282)));
}
}
}
}
}
} else {
if (LtN(r_1313, 0.3)) {
Call(add_1279, V.Undef, ((V)("rock")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("gnome")), ((V)((s_1282 + 210D))), B_1316);
} else {
if (LtN(r_1313, 0.55)) {
Call(add_1279, V.Undef, ((V)("slick")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("rock")), ((V)((s_1282 + 200D))), A_1315);
} else {
if (LtN(r_1313, 0.75)) {
Call(add_1279, V.Undef, ((V)("hay")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("slick")), ((V)(s_1282)), B_1316);
} else {
if (LtN(r_1313, 0.82)) {
Call(add_1279, V.Undef, ((V)("mud")), ((V)(s_1282)), A_1315);
} else {
if (LtN(r_1313, 0.92)) {
Call(rampRow_1281, V.Undef, ((V)(s_1282)));
} else {
Call(add_1279, V.Undef, ((V)("rock")), ((V)(s_1282)), A_1315);
Call(add_1279, V.Undef, ((V)("gold")), ((V)((s_1282 + 170D))), B_1316);
}
}
}
}
}
}
}
}
}
s_1282 = (s_1282 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1282 / ToNum(LEN_57)))))) * (0.88 + (ToNum(Call(R_1274, V.Undef)) * 0.3))));
}
GAP_1283 = 460D;
GAPL_1284 = 1150D;
res_1285 = Arr();
rowS_1286 = ((V)((-1000000000D)));
sh_1287 = 0D;
aft_1288 = 0D;
InvokeC(InvokeC(@out_1275, "sort", ref _mc1347[62], Fn((V _arrowThis1345, int _argc1337, V a_1343, V b_1344, V _a1341, V _a1342, V[] _rest1338) => {
IC[] _ic1346 = _ic;
return ((V)((ToNum(GetC(a_1343, "s", ref _ic1346[121])) - ToNum(GetC(b_1344, "s", ref _ic1346[122])))));
}, 2, "", true)), "forEach", ref _mc1347[63], Fn((V _arrowThis1332, int _argc1325, V q_1331, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
MC[] _mc1336 = _mc;
IC[] _ic1335 = _ic;
double g_1333 = 0;
double gp_1334 = 0;
OpSetC(q_1331, "s", 0, ((V)(sh_1287)), ref _ic1335[115]);
g_1333 = (ToNum(GetC(q_1331, "s", ref _ic1335[116])) - ToNum(rowS_1286));
if (SEqS(GetC(q_1331, "t", ref _ic1335[117]), "log")) {
rowS_1286 = GetC(q_1331, "s", ref _ic1335[118]);
aft_1288 = 1D;
PushC(res_1285, ref _mc1336[60], q_1331);
return default;
}
gp_1334 = (NumTruthy(aft_1288) ? GAPL_1284 : GAP_1283);
if (((g_1333 >= 40D) && (g_1333 < gp_1334))) {
sh_1287 = (sh_1287 + (gp_1334 - g_1333));
OpSetC(q_1331, "s", 0, ((V)((gp_1334 - g_1333))), ref _ic1335[119]);
}
if ((g_1333 >= 40D)) {
rowS_1286 = GetC(q_1331, "s", ref _ic1335[120]);
aft_1288 = 0D;
}
PushC(res_1285, ref _mc1336[61], q_1331);
return default;
}, 1, "", true));
return InvokeC(res_1285, "filter", ref _mc1347[64], Fn((V _arrowThis1355, int _argc1348, V q_1354, V _a1351, V _a1352, V _a1353, V[] _rest1349) => {
IC[] _ic1356 = _ic;
return ((LtN(GetC(q_1354, "s", ref _ic1356[123]), (RS_58 - 1150D)) && (!SEqS(GetC(q_1354, "t", ref _ic1356[124]), "slick") || LtN(Call(R_1274, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_812 = Fn((V _self1357, int _argc1358, V it_1364, V _a1361, V _a1362, V _a1363, V[] _rest1359) => {
MC[] _mc1377 = _mc;
IC[] _ic1366 = _ic;
V html_1365 = default;
if (_self1357.IsNullish) _self1357 = GlobalV;
SetC(ART_75, "look", look_757, ref _ic1366[125]);
html_1365 = InvokeK(ART_75, GetC(it_1364, "t", ref _ic1366[126]), it_1364);
if (SEqS(GetC(it_1364, "k", ref _ic1366[127]), "gold")) {
SetC(it_1364, "els", InvokeC(GOLDAT_73, "map", ref _mc1377[65], Fn((V _arrowThis1374, int _argc1367, V d_1373, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {
IC[] _ic1376 = _ic;
V e_1375 = default;
e_1375 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, Add(GetC(it_1364, "s", ref _ic1376[128]), d_1373), GetC(it_1364, "l", ref _ic1376[129]), Call(HS_64, V.Undef, Add(GetC(it_1364, "s", ref _ic1376[130]), d_1373))))).S(")").End())), ((V)(0.6))), gDecal_769);
SetC(e_1375, "innerHTML", html_1365, ref _ic1376[131]);
return e_1375;
return default;
}, 1, "", true)), ref _ic1366[132]);
PushC(alive_810, ref _mc1377[66], it_1364);
return default;
}
if (Truthy(GetC(it_1364, "flat", ref _ic1366[133]))) {
SetC(it_1364, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[39], _ln[39], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1364, "s", ref _ic1366[134]), GetC(it_1364, "l", ref _ic1366[135]), Call(HS_64, V.Undef, GetC(it_1364, "s", ref _ic1366[136]))))).S(")").End()))), gDecal_769), ref _ic1366[137]);
SetC(GetC(it_1364, "el", ref _ic1366[138]), "innerHTML", html_1365, ref _ic1366[139]);
} else {
SetC(it_1364, "o", Call(addStand_787, V.Undef, html_1365, GetC(it_1364, "s", ref _ic1366[140]), GetC(it_1364, "l", ref _ic1366[141]), Call(HS_64, V.Undef, GetC(it_1364, "s", ref _ic1366[142]))), ref _ic1366[143]);
SetC(it_1364, "el", GetC(GetC(it_1364, "o", ref _ic1366[144]), "el", ref _ic1366[145]), ref _ic1366[146]);
}
PushC(alive_810, ref _mc1377[67], it_1364);
return default;
}, 1, "spawn", false);
despawn_813 = Fn((V _self1378, int _argc1379, V it_1385, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
MC[] _mc1396 = _mc;
IC[] _ic1386 = _ic;
if (_self1378.IsNullish) _self1378 = GlobalV;
if (Truthy(GetC(it_1385, "els", ref _ic1386[147]))) {
InvokeC(GetC(it_1385, "els", ref _ic1386[148]), "forEach", ref _mc1396[69], Fn((V _arrowThis1394, int _argc1387, V e_1393, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
MC[] _mc1395 = _mc;
return InvokeC(e_1393, "remove", ref _mc1395[68]);
}, 1, "", true));
}
if (Truthy(GetC(it_1385, "o", ref _ic1386[149]))) {
Call(dropStand_788, V.Undef, GetC(it_1385, "o", ref _ic1386[150]));
} else {
if (Truthy(GetC(it_1385, "el", ref _ic1386[151]))) {
InvokeC(GetC(it_1385, "el", ref _ic1386[152]), "remove", ref _mc1396[70]);
}
}
SetC(it_1385, "el", SetC(it_1385, "o", SetC(it_1385, "els", V.Null, ref _ic1386[153]), ref _ic1386[154]), ref _ic1386[155]);
return default;
}, 1, "despawn", false);
goldGlow_814 = Fn((V _self1397, int _argc1398, V t_1404, V dt_1405, V _a1402, V _a1403, V[] _rest1399) => {
MC[] _mc1414 = _mc;
IC[] _ic1408 = _ic;
if (_self1397.IsNullish) _self1397 = GlobalV;
{
foreach (V _k1406 in new JsIter(alive_810)) {
V q_1407 = default;
q_1407 = _k1406;
if (!(Truthy(GetC(q_1407, "els", ref _ic1408[156])))) {
continue;
}
if (Truthy(GetC(q_1407, "hit", ref _ic1408[157]))) {
SetC(q_1407, "gone", ((V)(Min(1D, ToNum(Add((GetC(q_1407, "gone", ref _ic1408[158]) is var _t1409 && Truthy(_t1409) ? _t1409 : ((V)(0D))), ((V)((ToNum(dt_1405) * 2.2)))))))), ref _ic1408[159]);
}
{
double i_1410 = 0;
i_1410 = 0D;
while (true) {
if (!((i_1410 < 4D))) break;
double u_1412 = 0;
double o_1413 = 0;
u_1412 = (Truthy(GetC(q_1407, "hit", ref _ic1408[160])) ? 0D : (((((ToNum(t_1404) / 720D) - (i_1410 * 0.2)) % 1D) + 1D) % 1D));
o_1413 = (Round(((Truthy(GetC(q_1407, "hit", ref _ic1408[162])) ? (1D - (0.85 * ToNum(GetC(q_1407, "gone", ref _ic1408[161])))) : (0.72 + (0.28 * Pow(Max(0D, FdLibm.Cos((u_1412 * ToNum(TAU_22)))), 1.5)))) * 20D)) / 20D);
if (!SEqN(GetK(q_1407, ((V)(JsStrBuf.Begin().S("o").N(i_1410).End()))), o_1413)) {
SetK(q_1407, ((V)(JsStrBuf.Begin().S("o").N(i_1410).End())), ((V)(o_1413)));
InvokeC(GetIdx(GetC(q_1407, "els", ref _ic1408[163]), i_1410), "setAttribute", ref _mc1414[71], ((V)("opacity")), ((V)(o_1413)));
}
i_1410++;
}
}
}
}
return default;
}, 2, "goldGlow", false);
feed_815 = Fn((V _self1415, int _argc1416, V sc_1422, V z_1423, V _a1420, V _a1421, V[] _rest1417) => {
MC[] _mc1429 = _mc;
IC[] _ic1426 = _ic;
double lo_1424 = 0;
V hi_1425 = default;
if (_self1415.IsNullish) _self1415 = GlobalV;
lo_1424 = (ToNum(sc_1422) - (700D / ToNum(z_1423)));
hi_1425 = Add(sc_1422, ((V)((1300D / ToNum(z_1423)))));
while ((Lt(((V)(nextI_809)), GetLen(items_808)) && Lt(GetC(GetIdx(items_808, nextI_809), "s", ref _ic1426[164]), hi_1425))) {
if (GtN(GetC(GetIdx(items_808, nextI_809), "s", ref _ic1426[165]), lo_1424)) {
Call(spawn_812, V.Undef, GetIdx(items_808, nextI_809));
}
nextI_809++;
}
{
double i_1427 = 0;
i_1427 = (ToNum(GetLen(alive_810)) - 1D);
while (true) {
if (!((i_1427 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_810, i_1427), "s", ref _ic1426[166]), lo_1424)) {
Call(despawn_813, V.Undef, GetIdx(alive_810, i_1427));
InvokeC(alive_810, "splice", ref _mc1429[72], ((V)(i_1427)), ((V)(1D)));
}
i_1427--;
}
}
return default;
}, 2, "feed", false);
meter_829 = Fn((V _self1430, int _argc1431, V v_1437, V _a1434, V _a1435, V _a1436, V[] _rest1432) => {
MC[] _mc1445 = _mc;
IC[] _ic1449 = _ic;
double k_1438 = 0;
Tup tr_1439 = default;
V fl_1440 = default;
JsStrBuf sd_1441 = null;
if (_self1430.IsNullish) _self1430 = GlobalV;
k_1438 = Round(ToNum(v_1437));
if (Truthy((((k_1438 == spK_827) ? V.True : V.False) is var _t1444 && Truthy(_t1444) ? _t1444 : ((((V)(k_1438)) is var _t1442 && !Truthy(_t1442) ? _t1442 : (((ToNum(tNow_844) - ToNum(spAt_828)) < 125D) ? V.True : V.False)) is var _t1443 && !Truthy(_t1443) ? _t1443 : (Ge(tNow_844, spAt_828) ? V.True : V.False))))) {
return default;
}
spK_827 = k_1438;
spAt_828 = tNow_844;
tr_1439 = CallT(tierOf_66, V.Undef, ((V)(k_1438)));
fl_1440 = Call(r2_20, V.Undef, ((V)((arcL_818 * ToNum(Call(cl_18, V.Undef, ((V)((k_1438 / 110D))), ((V)(0D)), ((V)(1D))))))));
InvokeC(spArc_820, "setAttribute", ref _mc1445[73], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(fl_1440).S(" 999").End())));
InvokeC(spArc_820, "setAttribute", ref _mc1445[74], ((V)("stroke")), ((V)(((k_1438 < 42D) ? "#3aa774" : ((k_1438 < 60D) ? "#2fa9c4" : ((k_1438 < 80D) ? "#f0a020" : ((k_1438 < 100D) ? "#f06a30" : "#e8407e")))))));
sd_1441 = JsStrBuf.Local("");
{
double q_1446 = 0;
q_1446 = 3D;
while (true) {
if (!(Lt(((V)((q_1446 + 3D))), fl_1440))) break;
sd_1441.V(Call(r2_20, V.Undef, ((V)(Min(3D, ((ToNum(fl_1440) - q_1446) - 3D)))))).S(" 2.4 ");
q_1446 = (q_1446 + 5.4);
}
}
InvokeC(spSt_821, "setAttribute", ref _mc1445[75], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V((((V)(sd_1441.Str)) is var _t1448 && Truthy(_t1448) ? _t1448 : ((V)("0 ")))).S("999").End())));
InvokeC(spSh_822, "setAttribute", ref _mc1445[76], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(Max(0D, ((ToNum(fl_1440) * 0.93) - 4D)))))).S(" 999").End())));
SetC(spTx_823, "textContent", ((V)(ToStrS(((V)(k_1438))))), ref _ic1449[167]);
if (!SEq(GetC(tierTx_826, "textContent", ref _ic1449[168]), tr_1439.Get(1))) {
SetC(tierTx_826, "textContent", tr_1439.Get(1), ref _ic1449[169]);
InvokeC(tierR_825, "setAttribute", ref _mc1445[77], ((V)("fill")), ((V)(((k_1438 < 42D) ? "#5fb8ff" : ((k_1438 < 60D) ? "#3c9fdc" : ((k_1438 < 80D) ? "#2ba7a6" : ((k_1438 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_835 = Fn((V _self1450, int _argc1451, V _a1453, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
MC[] _mc1458 = _mc;
IC[] _ic1457 = _ic;
if (_self1450.IsNullish) _self1450 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1457[170]), "getItem", ref _mc1458[78], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1459) {
V e_1460 = default;
e_1460 = Caught(_ex1459);

}
if (Truthy(AU_834)) {
return default;
}
try {
V AC_1461 = default;
V c_1462 = default;
double n_1463 = 0;
V b_1464 = default;
V d_1465 = default;
V src_1466 = default;
V f_1467 = default;
V g_1468 = default;
AC_1461 = (GetC(GV("window", ref _ic1457[171]), "AudioContext", ref _ic1457[172]) is var _t1469 && Truthy(_t1469) ? _t1469 : GetC(GV("window", ref _ic1457[173]), "webkitAudioContext", ref _ic1457[174]));
c_1462 = New(AC_1461);
n_1463 = (ToNum(GetC(c_1462, "sampleRate", ref _ic1457[175])) * 2D);
b_1464 = InvokeC(c_1462, "createBuffer", ref _mc1458[79], ((V)(1D)), ((V)(n_1463)), GetC(c_1462, "sampleRate", ref _ic1457[176]));
d_1465 = InvokeC(b_1464, "getChannelData", ref _mc1458[80], ((V)(0D)));
{
double i_1470 = 0;
i_1470 = 0D;
while (true) {
if (!((i_1470 < n_1463))) break;
SetIdx(d_1465, i_1470, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1457[177]), "random", ref _mc1458[81])) * 2D) - 1D))));
i_1470++;
}
}
src_1466 = InvokeC(c_1462, "createBufferSource", ref _mc1458[82]);
SetC(src_1466, "buffer", b_1464, ref _ic1457[178]);
SetC(src_1466, "loop", (true ? V.True : V.False), ref _ic1457[179]);
f_1467 = InvokeC(c_1462, "createBiquadFilter", ref _mc1458[83]);
SetC(f_1467, "type", ((V)("bandpass")), ref _ic1457[180]);
SetC(GetC(f_1467, "Q", ref _ic1457[181]), "value", ((V)(0.9)), ref _ic1457[182]);
g_1468 = InvokeC(c_1462, "createGain", ref _mc1458[84]);
SetC(GetC(g_1468, "gain", ref _ic1457[183]), "value", ((V)(0D)), ref _ic1457[184]);
InvokeC(src_1466, "connect", ref _mc1458[85], f_1467);
InvokeC(f_1467, "connect", ref _mc1458[86], g_1468);
InvokeC(g_1468, "connect", ref _mc1458[87], GetC(c_1462, "destination", ref _ic1457[185]));
InvokeC(src_1466, "start", ref _mc1458[88]);
AU_834 = Lit(ref _sh[40], _ln[40], c_1462, f_1467, g_1468, src_1466);
} catch (System.Exception _ex1472) {
V e_1473 = default;
e_1473 = Caught(_ex1472);
AU_834 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_836 = Fn((V _self1474, int _argc1475, V v_1481, V on_1482, V _a1479, V _a1480, V[] _rest1476) => {
MC[] _mc1485 = _mc;
IC[] _ic1484 = _ic;
V t_1483 = default;
if (_self1474.IsNullish) _self1474 = GlobalV;
if (!(Truthy(AU_834))) {
return default;
}
t_1483 = GetC(GetC(AU_834, "c", ref _ic1484[186]), "currentTime", ref _ic1484[187]);
InvokeC(GetC(GetC(AU_834, "f", ref _ic1484[188]), "frequency", ref _ic1484[189]), "setTargetAtTime", ref _mc1485[89], ((V)((260D + (ToNum(v_1481) * 13D)))), t_1483, ((V)(0.12)));
InvokeC(GetC(GetC(AU_834, "g", ref _ic1484[190]), "gain", ref _ic1484[191]), "setTargetAtTime", ref _mc1485[90], (Truthy(on_1482) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1481) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1483, ((V)((Truthy(on_1482) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_837 = Fn((V _self1486, int _argc1487, V _a1489, V _a1490, V _a1491, V _a1492, V[] _rest1488) => {
MC[] _mc1495 = _mc;
IC[] _ic1494 = _ic;
V a_1493 = default;
if (_self1486.IsNullish) _self1486 = GlobalV;
if (!(Truthy(AU_834))) {
return default;
}
a_1493 = AU_834;
AU_834 = V.Null;
try {
InvokeC(GetC(GetC(a_1493, "g", ref _ic1494[194]), "gain", ref _ic1494[195]), "setTargetAtTime", ref _mc1495[91], ((V)(0D)), GetC(GetC(a_1493, "c", ref _ic1494[192]), "currentTime", ref _ic1494[193]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1494[200]), V.Undef, Fn((V _arrowThis1513, int _argc1507, V _a1509, V _a1510, V _a1511, V _a1512, V[] _rest1508) => {
MC[] _mc1515 = _mc;
IC[] _ic1514 = _ic;
try {
InvokeC(GetC(a_1493, "src", ref _ic1514[198]), "stop", ref _mc1515[94]);
InvokeC(GetC(a_1493, "c", ref _ic1514[199]), "close", ref _mc1515[95]);
} catch (System.Exception _ex1516) {
V e_1506 = default;
e_1506 = Caught(_ex1516);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1517) {
V e_1518 = default;
e_1518 = Caught(_ex1517);

}
return default;
}, 0, "windOff", false);
padOn_853 = Fn((V _self1519, int _argc1520, V on_1526, V _a1523, V _a1524, V _a1525, V[] _rest1521) => {
MC[] _mc1529 = _mc;
IC[] _ic1528 = _ic;
if (_self1519.IsNullish) _self1519 = GlobalV;
if (Truthy((on_1526 is var _t1527 && !Truthy(_t1527) ? _t1527 : (!(Truthy(pad_852)) ? V.True : V.False)))) {
pad_852 = InvokeC(ctx_752, "D", ref _mc1529[96], ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_752, "crl", ref _ic1528[201]), "parentNode", ref _ic1528[202]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1529[104], Fn((V _arrowThis1543, int _argc1530, V _a1532, V _a1533, V _a1534, V _a1535, V[] _rest1531) => {
MC[] _mc1545 = _mc;
IC[] _ic1546 = _ic;
V b_1544 = default;
V d_1538 = default;
V side_1540 = default;
V path_1542 = default;
{ V _t1536 = ListOf(_a1532);
{ V _t1537 = GetIdx(_t1536, 0D);
d_1538 = _t1537; }
{ V _t1539 = GetIdx(_t1536, 1D);
side_1540 = _t1539; }
{ V _t1541 = GetIdx(_t1536, 2D);
path_1542 = _t1541; }
}
b_1544 = InvokeC(ctx_752, "D", ref _mc1545[97], ((V)("div")), Lit(ref _sh[42], _ln[42], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1540).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_852);
SetC(b_1544, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1542).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1546[203]);
InvokeC(b_1544, "addEventListener", ref _mc1545[100], ((V)("pointerdown")), Fn((V _arrowThis1554, int _argc1547, V e_1553, V _a1550, V _a1551, V _a1552, V[] _rest1548) => {
MC[] _mc1555 = _mc;
IC[] _ic1556 = _ic;
InvokeC(e_1553, "preventDefault", ref _mc1555[98]);
InvokeC(e_1553, "stopPropagation", ref _mc1555[99]);
if (!SEqS(GetC(st_850, "phase", ref _ic1556[204]), "ride")) {
return default;
}
Call(lane_856, V.Undef, d_1538);
SetC(GetC(b_1544, "style", ref _ic1556[205]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1556[206]);
Call(GV("setTimeout", ref _ic1556[211]), V.Undef, Fn((V _arrowThis1571, int _argc1565, V _a1567, V _a1568, V _a1569, V _a1570, V[] _rest1566) => {
IC[] _ic1572 = _ic;
SetC(GetC(b_1544, "style", ref _ic1572[209]), "transform", ((V)("")), ref _ic1572[210]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1545[103], Fn((V _arrowThis1580, int _argc1573, V ev_1579, V _a1576, V _a1577, V _a1578, V[] _rest1574) => {
MC[] _mc1590 = _mc;
return InvokeC(b_1544, "addEventListener", ref _mc1590[102], ev_1579, Fn((V _arrowThis1588, int _argc1581, V e_1587, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
MC[] _mc1589 = _mc;
return InvokeC(e_1587, "stopPropagation", ref _mc1589[101]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_852)) {
SetC(GetC(pad_852, "style", ref _ic1528[212]), "display", ((V)((Truthy(on_1526) ? "" : "none"))), ref _ic1528[213]);
}
return default;
}, 1, "padOn", false);
pace_855 = Fn((V _self1591, int _argc1592, V n_1598, V m_1599, V _a1596, V _a1597, V[] _rest1593) => {
MC[] _mc1615 = _mc;
IC[] _ic1601 = _ic;
V P_1600 = default;
if (_self1591.IsNullish) _self1591 = GlobalV;
P_1600 = GetC(GV("window", ref _ic1601[214]), "__ygPace", ref _ic1601[215]);
if (Truthy((n_1598 is var _t1602 && !Truthy(_t1602) ? _t1602 : P_1600))) {
n_1598 = ((V)(System.Math.Floor((ToNum(P_1600) / 10D))));
m_1599 = ((V)((ToNum(P_1600) % 10D)));
}
InvokeC(friends_845, "forEach", ref _mc1615[105], Fn((V _arrowThis1611, int _argc1603, V f_1609, V i_1610, V _a1607, V _a1608, V[] _rest1604) => {
IC[] _ic1613 = _ic;
V I_1612 = default;
I_1612 = GetC(GetC(f_1609, "c", ref _ic1613[216]), "I", ref _ic1613[217]);
if (Truthy(I_1612)) {
SetC(I_1612, "sqHold", (!(Truthy(n_1598)) ? V.True : V.False), ref _ic1613[218]);
SetC(I_1612, "sqEvery", (n_1598 is var _t1614 && Truthy(_t1614) ? _t1614 : ((V)(2D))), ref _ic1613[219]);
SetC(I_1612, "sqK", i_1610, ref _ic1613[220]);
}
return default;
}, 2, "", true));
if (Truthy(GetC(me_838, "I", ref _ic1601[221]))) {
SetC(GetC(me_838, "I", ref _ic1601[222]), "sqEvery", (m_1599 is var _t1616 && Truthy(_t1616) ? _t1616 : ((V)(1D))), ref _ic1601[223]);
SetC(GetC(me_838, "I", ref _ic1601[224]), "sqK", ((V)(0D)), ref _ic1601[225]);
}
return default;
}, 2, "pace", false);
lane_856 = Fn((V _self1617, int _argc1618, V d_1624, V _a1621, V _a1622, V _a1623, V[] _rest1619) => {
IC[] _ic1626 = _ic;
V o_1625 = default;
if (_self1617.IsNullish) _self1617 = GlobalV;
o_1625 = GetC(st_850, "lane", ref _ic1626[226]);
SetC(st_850, "lane", Call(cl_18, V.Undef, Add(GetC(st_850, "lane", ref _ic1626[227]), d_1624), ((V)(0D)), ((V)(2D))), ref _ic1626[228]);
SetC(st_850, "tgt", GetK(LANES_39, GetC(st_850, "lane", ref _ic1626[229])), ref _ic1626[230]);
if ((!SEq(GetC(st_850, "lane", ref _ic1626[231]), o_1625) && SEqS(GetC(st_850, "phase", ref _ic1626[232]), "ride"))) {
Tup p_1627 = default;
p_1627 = CallT(scr_851, V.Undef, GetC(st_850, "s", ref _ic1626[233]), GetC(st_850, "l", ref _ic1626[234]), GetC(st_850, "h", ref _ic1626[235]));
Invoke(ctx_752, "burst", ((V)((ToNum(p_1627.Get(0)) - 14D))), Add(p_1627.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[43], _ln[43], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_857 = Fn((V _self1628, int _argc1629, V _a1631, V _a1632, V _a1633, V _a1634, V[] _rest1630) => {
MC[] _mc1636 = _mc;
IC[] _ic1635 = _ic;
if (_self1628.IsNullish) _self1628 = GlobalV;
Call(setLen_60, V.Undef, GetC(GetC(ctx_752, "G", ref _ic1635[236]), "_len", ref _ic1635[237]));
Object_assign(st_850, Lit(ref _sh[44], _ln[44], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), Call(HS_64, V.Undef, ((V)(ST0_55))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_810, "forEach", ref _mc1636[106], despawn_813);
alive_810 = Arr();
items_808 = Call(gen_811, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1635[238]), "random", ref _mc1636[107])) * 9000D))))));
nextI_809 = 0D;
{
foreach (V _k1637 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_789, "keys", ref _mc1636[108])).V)) {
V i_1638 = default;
i_1638 = _k1637;
Call(dropChunk_805, V.Undef, i_1638);
}
}
Call(buildStatic_807, V.Undef);
InvokeC(me_838, "hide", ref _mc1636[109], (false ? V.True : V.False));
InvokeC(me_838, "play", ref _mc1636[110], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_860 = Fn((V _self1639, int _argc1640, V t_1646, V _a1643, V _a1644, V _a1645, V[] _rest1641) => {
MC[] _mc1661 = _mc;
IC[] _ic1651 = _ic;
V sk_1647 = default;
double ahead_1648 = 0;
V best_1649 = default;
double bs_1650 = 0;
if (_self1639.IsNullish) _self1639 = GlobalV;
if (((ToNum(t_1646) - ToNum(GetC(st_850, "botT", ref _ic1651[239]))) < (120D - (ToNum(GetC(st_850, "bot", ref _ic1651[240])) * 60D)))) {
return default;
}
SetC(st_850, "botT", t_1646, ref _ic1651[241]);
sk_1647 = GetC(st_850, "bot", ref _ic1651[242]);
ahead_1648 = (290D + (ToNum(sk_1647) * 370D));
best_1649 = GetC(st_850, "tgt", ref _ic1651[243]);
bs_1650 = (-1000000000D);
{
foreach (V _k1652 in new JsIter(LANES_39)) {
V c_1653 = default;
c_1653 = _k1652;
double sc_1654 = 0;
sc_1654 = ((-System.Math.Abs((ToNum(c_1653) - ToNum(GetC(st_850, "l", ref _ic1651[244]))))) * 0.6);
{
foreach (V _k1655 in new JsIter(alive_810)) {
V q_1656 = default;
q_1656 = _k1655;
double ds_1657 = 0;
V near_1658 = default;
double w_1659 = 0;
ds_1657 = (ToNum(GetC(q_1656, "s", ref _ic1651[245])) - ToNum(GetC(st_850, "s", ref _ic1651[246])));
if (Truthy(((((ds_1657 < (-10D)) || (ds_1657 > ahead_1648)) ? V.True : V.False) is var _t1660 && Truthy(_t1660) ? _t1660 : GetC(q_1656, "hit", ref _ic1651[247])))) {
continue;
}
near_1658 = (Lt(((V)(System.Math.Abs((ToNum(c_1653) - ToNum(GetC(q_1656, "l", ref _ic1651[248])))))), Add(Add(GetC(q_1656, "hw", ref _ic1651[249]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1659 = (1D - ((ds_1657 / ahead_1648) * 0.5));
if (Truthy(near_1658)) {
sc_1654 = (sc_1654 + ((((GtN(GetC(st_850, "inv", ref _ic1651[256]), 0.3) && !SEqS(GetC(q_1656, "k", ref _ic1651[257]), "gold")) && !SEqS(GetC(q_1656, "k", ref _ic1651[258]), "boost")) ? 0D : (SEqS(GetC(q_1656, "k", ref _ic1651[255]), "hard") ? (-10D) : (SEqS(GetC(q_1656, "k", ref _ic1651[254]), "soft") ? (-6D) : (SEqS(GetC(q_1656, "k", ref _ic1651[253]), "mud") ? (-7D) : (SEqS(GetC(q_1656, "k", ref _ic1651[252]), "gold") ? 9D : (SEqS(GetC(q_1656, "k", ref _ic1651[251]), "boost") ? 7D : (SEqS(GetC(q_1656, "k", ref _ic1651[250]), "ramp") ? 8D : 0D))))))) * w_1659));
}
}
}
if ((sc_1654 > bs_1650)) {
bs_1650 = sc_1654;
best_1649 = c_1653;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1651[259]), "random", ref _mc1661[111]), sk_1647)) {
SetC(st_850, "tgt", best_1649, ref _ic1651[260]);
SetC(st_850, "lane", InvokeC(LANES_39, "indexOf", ref _mc1661[112], best_1649), ref _ic1651[261]);
}
return default;
}, 1, "botSteer", false);
hits_861 = Fn((V _self1662, int _argc1663, V _a1665, V _a1666, V _a1667, V _a1668, V[] _rest1664) => {
MC[] _mc1683 = _mc;
IC[] _ic1671 = _ic;
V L_1669 = default;
double sP_1670 = 0;
if (_self1662.IsNullish) _self1662 = GlobalV;
L_1669 = GetK(LOOK_68, look_757);
sP_1670 = Min(ToNum((GetC(st_850, "ps", ref _ic1671[262]) is var _t1672 && Truthy(_t1672) ? _t1672 : GetC(st_850, "s", ref _ic1671[263]))), ToNum(GetC(st_850, "s", ref _ic1671[264])));
{
foreach (V _k1673 in new JsIter(alive_810)) {
V q_1674 = default;
q_1674 = _k1673;
V bo_1675 = default;
Tup p_1676 = default;
V hard_1677 = default;
double dv_1678 = 0;
V v0_1679 = default;
bo_1675 = ((SEqS(GetC(q_1674, "k", ref _ic1671[265]), "boost") || SEqS(GetC(q_1674, "k", ref _ic1671[266]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1674, "hit", ref _ic1671[267]) is var _t1680 && Truthy(_t1680) ? _t1680 : (LtN(GetC(q_1674, "s", ref _ic1671[268]), ((sP_1670 - ToNum(GetC(q_1674, "hs", ref _ic1671[269]))) - 10D)) ? V.True : V.False)) is var _t1681 && Truthy(_t1681) ? _t1681 : (Gt(GetC(q_1674, "s", ref _ic1671[270]), Add(Add(GetC(st_850, "s", ref _ic1671[271]), GetC(q_1674, "hs", ref _ic1671[272])), ((V)(10D)))) ? V.True : V.False)) is var _t1682 && Truthy(_t1682) ? _t1682 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1674, "l", ref _ic1671[273])) - ToNum(GetC(st_850, "l", ref _ic1671[274])))))), Add(Add(GetC(q_1674, "hw", ref _ic1671[275]), ((V)(RW_45))), ((V)((Truthy(bo_1675) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_850, "ha", ref _ic1671[276]), (Truthy(bo_1675) ? 12D : (ToNum(GetC(q_1674, "hh", ref _ic1671[277])) - 2D))) && !SEqS(GetC(q_1674, "k", ref _ic1671[278]), "ramp"))) {
continue;
}
p_1676 = CallT(scr_851, V.Undef, GetC(st_850, "s", ref _ic1671[279]), GetC(st_850, "l", ref _ic1671[280]), GetC(st_850, "h", ref _ic1671[281]));
if (SEqS(GetC(q_1674, "k", ref _ic1671[282]), "ramp")) {
if (LtN(GetC(st_850, "ha", ref _ic1671[283]), 8D)) {
SetC(q_1674, "hit", ((V)(1D)), ref _ic1671[284]);
SetC(st_850, "vh", ((V)(470D)), ref _ic1671[285]);
SetC(st_850, "ha", ((V)(Max(ToNum(GetC(st_850, "ha", ref _ic1671[286])), 1D))), ref _ic1671[287]);
InvokeC(SFX_21, "boing", ref _mc1683[113]);
InvokeC(ctx_752, "toast", ref _mc1683[114], ((V)("Hop!")), p_1676.Get(0), ((V)((ToNum(p_1676.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1674, "hit", ((V)(1D)), ref _ic1671[288]);
if ((SEqS(GetC(q_1674, "k", ref _ic1671[289]), "boost") || SEqS(GetC(q_1674, "k", ref _ic1671[290]), "gold"))) {
double dv_1684 = 0;
dv_1684 = (((SEqS(GetC(q_1674, "k", ref _ic1671[291]), "gold") ? 12D : 6D) * ToNum(GetC(L_1669, "boost", ref _ic1671[292]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_850, "v", ref _ic1671[293])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_850, "v", 0, ((V)(dv_1684)), ref _ic1671[294]);
SetC(st_850, "boostT", ((V)(1D)), ref _ic1671[295]);
SetC(st_850, "punch", ((V)(1D)), ref _ic1671[296]);
SetC(st_850, "nitro", ((V)(1D)), ref _ic1671[297]);
SetC(st_850, "nk", ((V)((SEqS(GetC(q_1674, "k", ref _ic1671[298]), "gold") ? 1D : 0.65))), ref _ic1671[299]);
SetC(st_850, "shake", ((V)(Max(ToNum(GetC(st_850, "shake", ref _ic1671[300])), (SEqS(GetC(q_1674, "k", ref _ic1671[301]), "gold") ? 4D : 2.5)))), ref _ic1671[302]);
IncM(st_850, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1683[115]);
if (SEqS(GetC(q_1674, "k", ref _ic1671[303]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1683[116]);
SetC(st_850, "inv", ((V)(TURBO_74)), ref _ic1671[304]);
SetC(st_850, "mud", ((V)(0D)), ref _ic1671[305]);
SetC(st_850, "stun", ((V)(0D)), ref _ic1671[306]);
SetC(st_850, "shake", ((V)(7D)), ref _ic1671[307]);
}
Invoke(ctx_752, "toast", ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1674, "k", ref _ic1671[308]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1684)).End())), Add(p_1676.Get(0), ((V)(20D))), ((V)((ToNum(p_1676.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1674, "k", ref _ic1671[309]), "gold") ? "#ffe36e" : "#bfe8ff"))), (SEqS(GetC(q_1674, "k", ref _ic1671[310]), "gold") ? V.True : V.False));
Invoke(ctx_752, "burst", p_1676.Get(0), ((V)((ToNum(p_1676.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1674, "k", ref _ic1671[311]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[45], _ln[45], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1674, "el", ref _ic1671[312]))) {
SetC(GetC(GetC(q_1674, "el", ref _ic1671[313]), "style", ref _ic1671[314]), "opacity", ((V)(0.45)), ref _ic1671[315]);
}
continue;
}
if (GtN(GetC(st_850, "inv", ref _ic1671[316]), 0D)) {
continue;
}
if (SEqS(GetC(q_1674, "k", ref _ic1671[317]), "mud")) {
SetC(st_850, "mud", ((V)(0.55)), ref _ic1671[318]);
IncM(st_850, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1683[117]);
InvokeC(ctx_752, "toast", ref _mc1683[118], ((V)("Mud!")), Add(p_1676.Get(0), ((V)(20D))), ((V)((ToNum(p_1676.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_752, "burst", p_1676.Get(0), ((V)((ToNum(p_1676.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[46], _ln[46], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1677 = (SEqS(GetC(q_1674, "k", ref _ic1671[319]), "hard") ? V.True : V.False);
dv_1678 = ((Truthy(hard_1677) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_850, "v", ref _ic1671[320])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_850, "v", ref _ic1671[321])) - VB_38))))) * ToNum(GetC(L_1669, "hit", ref _ic1671[322])));
v0_1679 = GetC(st_850, "v", ref _ic1671[323]);
SetC(st_850, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_850, "v", ref _ic1671[324])) - dv_1678)))), ref _ic1671[325]);
SetC(st_850, "stun", ((V)((Truthy(hard_1677) ? 0.6 : 0.35))), ref _ic1671[326]);
IncM(st_850, "bonks", 1D, false);
SetC(st_850, "shake", ((V)((Truthy(hard_1677) ? 7D : 3.5))), ref _ic1671[327]);
SetC(st_850, "lv", Add((GetC(st_850, "lv", ref _ic1671[328]) is var _t1685 && Truthy(_t1685) ? _t1685 : ((V)(0D))), ((V)((Gt(GetC(st_850, "l", ref _ic1671[329]), GetC(q_1674, "l", ref _ic1671[330])) ? 2.4 : (-2.4))))), ref _ic1671[331]);
if (Truthy(hard_1677)) {
InvokeC(SFX_21, "thud", ref _mc1683[119]);
InvokeC(me_838, "play", ref _mc1683[120], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1671[334]), V.Undef, Fn((V _arrowThis1702, int _argc1696, V _a1698, V _a1699, V _a1700, V _a1701, V[] _rest1697) => {
MC[] _mc1704 = _mc;
IC[] _ic1703 = _ic;
return ((SEqS(GetC(st_850, "phase", ref _ic1703[333]), "ride") ? V.True : V.False) is var _t1705 && !Truthy(_t1705) ? _t1705 : InvokeC(me_838, "play", ref _mc1704[122], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1683[123]);
}
InvokeC(ctx_752, "toast", ref _mc1683[124], ((V)(string.Concat((Truthy(hard_1677) ? "Bonk!" : "Oof!"), (((ToNum(v0_1679) - ToNum(GetC(st_850, "v", ref _ic1671[336]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1679) - ToNum(GetC(st_850, "v", ref _ic1671[335]))))).End() : "")))), Add(p_1676.Get(0), ((V)(20D))), ((V)((ToNum(p_1676.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_752, "burst", p_1676.Get(0), ((V)((ToNum(p_1676.Get(1)) - 30D))), ((V)((Truthy(hard_1677) ? "star" : "dust"))), ((V)((Truthy(hard_1677) ? 8D : 9D))), Lit(ref _sh[47], _ln[47], ((V)(110D)), (SEqS(GetC(q_1674, "t", ref _ic1671[339]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1674, "t", ref _ic1671[338]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1674, "t", ref _ic1671[337]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1674, "el", ref _ic1671[340]) is var _t1706 && !Truthy(_t1706) ? _t1706 : (!SEqS(GetC(q_1674, "t", ref _ic1671[341]), "rock") ? V.True : V.False)) is var _t1707 && !Truthy(_t1707) ? _t1707 : (!SEqS(GetC(q_1674, "t", ref _ic1671[342]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1674, "el", ref _ic1671[343]), "classList", ref _ic1671[344]), "add", ref _mc1683[125], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_862 = Fn((V _self1708, int _argc1709, V _a1711, V _a1712, V _a1713, V _a1714, V[] _rest1710) => {
MC[] _mc1719 = _mc;
IC[] _ic1718 = _ic;
double vs_1715 = 0;
Tup p_1716 = default;
Tup tr_1717 = default;
if (_self1708.IsNullish) _self1708 = GlobalV;
SetC(st_850, "phase", ((V)("fly")), ref _ic1718[345]);
SetC(st_850, "lipV", GetC(st_850, "v", ref _ic1718[346]), ref _ic1718[347]);
SetC(st_850, "tf", tNow_844, ref _ic1718[348]);
vs_1715 = (ToNum(GetC(st_850, "v", ref _ic1718[349])) * KV_40);
SetC(st_850, "vs", ((V)((vs_1715 * 0.45))), ref _ic1718[350]);
SetC(st_850, "vh", ((V)((360D + (0.35 * vs_1715)))), ref _ic1718[351]);
SetC(st_850, "h", Call(HS_64, V.Undef, LEN_57), ref _ic1718[352]);
InvokeC(SFX_21, "boing", ref _mc1719[126]);
InvokeC(SFX_21, "whoosh", ref _mc1719[127]);
p_1716 = CallT(scr_851, V.Undef, GetC(st_850, "s", ref _ic1718[353]), GetC(st_850, "l", ref _ic1718[354]), GetC(st_850, "h", ref _ic1718[355]));
Invoke(ctx_752, "burst", p_1716.Get(0), p_1716.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[48], _ln[48], ((V)(170D))));
tr_1717 = CallT(tierOf_66, V.Undef, GetC(st_850, "v", ref _ic1718[356]));
Invoke(ctx_752, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_850, "v", ref _ic1718[357])))).S(" km/h!").End())), ((V)((ToNum(W_755) / 2D))), ((V)(96D)), tr_1717.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_850, "v", ref _ic1718[358]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1718[361]), V.Undef, Fn((V _arrowThis1736, int _argc1730, V _a1732, V _a1733, V _a1734, V _a1735, V[] _rest1731) => {
MC[] _mc1738 = _mc;
IC[] _ic1737 = _ic;
return ((SEqS(GetC(st_850, "phase", ref _ic1737[360]), "fly") ? V.True : V.False) is var _t1739 && !Truthy(_t1739) ? _t1739 : InvokeC(ctx_752, "toast", ref _mc1738[129], ((V)("Wheee!")), ((V)((ToNum(W_755) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
Call(windSet_836, V.Undef, GetC(st_850, "v", ref _ic1718[362]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
unflash_863 = Fn((V _self1740, int _argc1741, V ms_1747, V _a1744, V _a1745, V _a1746, V[] _rest1742) => {
MC[] _mc1753 = _mc;
IC[] _ic1752 = _ic;
V t1_1748 = default;
double n_1749 = 0;
V t2_1750 = default;
V @out_1751 = default;
if (_self1740.IsNullish) _self1740 = GlobalV;
t1_1748 = InvokeC(GV("performance", ref _ic1752[363]), "now", ref _mc1753[130]);
n_1749 = 0D;
t2_1750 = ((V)(0D));
@out_1751 = Fn((V _arrowThis1760, int _argc1754, V _a1756, V _a1757, V _a1758, V _a1759, V[] _rest1755) => {
MC[] _mc1764 = _mc;
IC[] _ic1763 = _ic;
V now_1761 = default;
double v_1762 = 0;
now_1761 = InvokeC(GV("performance", ref _ic1763[364]), "now", ref _mc1764[131]);
if (!(Truthy(t2_1750))) {
if (Truthy((((!SEq(GetC(GV("window", ref _ic1763[365]), "__ygBusy", ref _ic1763[366]), V.Undef) && ((ToNum(now_1761) - ToNum(t1_1748)) < 700D)) ? V.True : V.False) is var _t1766 && !Truthy(_t1766) ? _t1766 : (((++n_1749 < 4D) ? V.True : V.False) is var _t1765 && Truthy(_t1765) ? _t1765 : GetC(GV("window", ref _ic1763[367]), "__ygBusy", ref _ic1763[368]))))) {
return Call(GV("requestAnimationFrame", ref _ic1763[369]), V.Undef, @out_1751);
}
t2_1750 = now_1761;
}
v_1762 = (1D - ((ToNum(now_1761) - ToNum(t2_1750)) / ToNum(ms_1747)));
InvokeC(flash_833, "setAttribute", ref _mc1764[132], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1762)))));
if ((v_1762 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1763[370]), V.Undef, @out_1751);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1752[371]), V.Undef, @out_1751);
return default;
}, 1, "unflash", false);
transition_864 = Fn((V _self1767, int _argc1768, V _a1770, V _a1771, V _a1772, V _a1773, V[] _rest1769) => {
MC[] _mc1777 = _mc;
IC[] _ic1776 = _ic;
V t0_1774 = default;
V fade_1775 = default;
if (_self1767.IsNullish) _self1767 = GlobalV;
SetC(st_850, "tr", ((V)(1D)), ref _ic1776[372]);
t0_1774 = InvokeC(GV("performance", ref _ic1776[373]), "now", ref _mc1777[133]);
InvokeC(SFX_21, "whoosh", ref _mc1777[134]);
fade_1775 = Fn((V _arrowThis1784, int _argc1778, V _a1780, V _a1781, V _a1782, V _a1783, V[] _rest1779) => {
MC[] _mc1787 = _mc;
IC[] _ic1786 = _ic;
double u_1785 = 0;
u_1785 = ((ToNum(InvokeC(GV("performance", ref _ic1786[374]), "now", ref _mc1787[135])) - ToNum(t0_1774)) / 160D);
InvokeC(flash_833, "setAttribute", ref _mc1787[136], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1785)))));
if ((u_1785 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1786[375]), V.Undef, fade_1775);
}
InvokeC(Arr(slideBg_758, wL_759, skyR_763, wB_764, wF_773, speedL_781, hud_782), "forEach", ref _mc1787[137], Fn((V _arrowThis1795, int _argc1788, V e_1794, V _a1791, V _a1792, V _a1793, V[] _rest1789) => {
IC[] _ic1796 = _ic;
return SetC(GetC(e_1794, "style", ref _ic1796[376]), "display", ((V)("none")), ref _ic1796[377]);
}, 1, "", true));
SetC(stands_784, "length", ((V)(0D)), ref _ic1786[378]);
SetC(GetC(scB_772, "style", ref _ic1786[379]), "display", ((V)("")), ref _ic1786[380]);
SetC(GetC(scF_780, "style", ref _ic1786[381]), "display", ((V)("")), ref _ic1786[382]);
Call(windOff_837, V.Undef);
if ((Round(ToNum(GetC(st_850, "lipV", ref _ic1786[383]))) >= 90D)) {
dive_847 = Call(diveScene_869, V.Undef);
SetC(st_850, "phase", ((V)("dive")), ref _ic1786[384]);
} else {
pool_846 = Call(poolScene_870, V.Undef);
SetC(st_850, "phase", ((V)("pool")), ref _ic1786[385]);
}
Call(unflash_863, V.Undef, ((V)(320D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1776[386]), V.Undef, fade_1775);
return default;
}, 0, "transition", false);
beep_868 = Fn((V _self1797, int _argc1798, V f0_1804, V f1_1805, V dur_1806, V vol_1807, V[] _rest1799) => {
MC[] _mc1818 = _mc;
IC[] _ic1816 = _ic;
V a_1811 = default;
V t_1812 = default;
V o_1813 = default;
V g_1814 = default;
V type_1808 = default;
V delay_1809 = default;
V nm_1810 = default;
if (_self1797.IsNullish) _self1797 = GlobalV;
type_1808 = (_argc1798 > 4 ? _rest1799[0] : V.Undef);
delay_1809 = (_argc1798 > 5 ? _rest1799[1] : V.Undef);
nm_1810 = (_argc1798 > 6 ? _rest1799[2] : V.Undef);
if (Truthy(NOAC_866)) {
if (Truthy((nm_1810 is var _t1815 && !Truthy(_t1815) ? _t1815 : GetK(SFX_21, nm_1810)))) {
InvokeK(SFX_21, nm_1810);
}
return default;
}
a_1811 = Call(snd_867, V.Undef);
if (!(Truthy(a_1811))) {
return default;
}
t_1812 = Add(GetC(a_1811, "currentTime", ref _ic1816[387]), (delay_1809 is var _t1817 && Truthy(_t1817) ? _t1817 : ((V)(0D))));
o_1813 = InvokeC(a_1811, "createOscillator", ref _mc1818[138]);
g_1814 = InvokeC(a_1811, "createGain", ref _mc1818[139]);
SetC(o_1813, "type", (type_1808 is var _t1819 && Truthy(_t1819) ? _t1819 : ((V)("sine"))), ref _ic1816[388]);
InvokeC(GetC(o_1813, "frequency", ref _ic1816[389]), "setValueAtTime", ref _mc1818[140], f0_1804, t_1812);
InvokeC(GetC(o_1813, "frequency", ref _ic1816[390]), "exponentialRampToValueAtTime", ref _mc1818[141], f1_1805, Add(t_1812, dur_1806));
InvokeC(GetC(g_1814, "gain", ref _ic1816[391]), "setValueAtTime", ref _mc1818[142], ((V)(0.0001)), t_1812);
InvokeC(GetC(g_1814, "gain", ref _ic1816[392]), "exponentialRampToValueAtTime", ref _mc1818[143], vol_1807, Add(t_1812, ((V)(Min(0.06, (ToNum(dur_1806) / 4D))))));
InvokeC(GetC(g_1814, "gain", ref _ic1816[393]), "setValueAtTime", ref _mc1818[144], vol_1807, Add(t_1812, ((V)((ToNum(dur_1806) * 0.8)))));
InvokeC(GetC(g_1814, "gain", ref _ic1816[394]), "exponentialRampToValueAtTime", ref _mc1818[145], ((V)(0.0001)), Add(t_1812, dur_1806));
InvokeC(o_1813, "connect", ref _mc1818[146], g_1814);
InvokeC(g_1814, "connect", ref _mc1818[147], GetC(a_1811, "destination", ref _ic1816[395]));
InvokeC(o_1813, "start", ref _mc1818[148], t_1812);
InvokeC(o_1813, "stop", ref _mc1818[149], Add(Add(t_1812, dur_1806), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_869 = Fn((V _self1820, int _argc1821, V _a1823, V _a1824, V _a1825, V _a1826, V[] _rest1822) => {
MC[] _mc1859 = _mc;
IC[] _ic1838 = _ic;
V T0_1827 = default;
double DUR_1828 = 0;
V R_1829 = default;
V gB_1830 = default;
V gF_1831 = default;
V done_1832 = default;
V cloud_1833 = default;
V layer_1834 = default;
V far_1835 = default;
V mid_1836 = default;
V near_1837 = default;
if (_self1820.IsNullish) _self1820 = GlobalV;
T0_1827 = tNow_844;
DUR_1828 = 1500D;
R_1829 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1830 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_772);
gF_1831 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
done_1832 = (false ? V.True : V.False);
SetC(GetC(scB_772, "style", ref _ic1838[396]), "display", ((V)("")), ref _ic1838[397]);
SetC(GetC(scF_780, "style", ref _ic1838[398]), "display", ((V)("")), ref _ic1838[399]);
SetC(gB_1830, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"").V(Add(H_756, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1838[400]);
cloud_1833 = ((V)("<g fill=\"#ffffff\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>"));
layer_1834 = Fn((V _arrowThis1851, int _argc1839, V n_1845, V par_1846, V s0_1847, V s1_1848, V[] _rest1840) => {
MC[] _mc1858 = _mc;
IC[] _ic1857 = _ic;
V L_1852 = default;
V o_1849 = default;
V spd_1850 = default;
o_1849 = (_argc1839 > 4 ? _rest1840[0] : V.Undef);
spd_1850 = (_argc1839 > 5 ? _rest1840[1] : V.Undef);
L_1852 = Arr();
{
double j_1853 = 0;
j_1853 = 0D;
while (true) {
if (!(Lt(((V)(j_1853)), n_1845))) break;
V e_1855 = default;
V s_1856 = default;
e_1855 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[49], _ln[49], o_1849), par_1846);
s_1856 = Call(r2_20, V.Undef, Add(s0_1847, ((V)((ToNum(Call(R_1829, V.Undef)) * (ToNum(s1_1848) - ToNum(s0_1847)))))));
SetC(e_1855, "innerHTML", cloud_1833, ref _ic1857[401]);
PushC(L_1852, ref _mc1858[150], Lit(ref _sh[50], _ln[50], e_1855, s_1856, ((V)(((ToNum(Add(((V)(j_1853)), Call(R_1829, V.Undef))) / ToNum(n_1845)) * ToNum(W_755)))), ((V)(((ToNum(Call(R_1829, V.Undef)) * ToNum(Add(H_756, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1850) * (0.8 + (ToNum(Call(R_1829, V.Undef)) * 0.4)))))));
j_1853++;
}
}
return L_1852;
return default;
}, 6, "", true);
far_1835 = Call(layer_1834, V.Undef, ((V)(9D)), gB_1830, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1836 = Call(layer_1834, V.Undef, ((V)(5D)), gB_1830, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1837 = Call(layer_1834, V.Undef, ((V)(3D)), gF_1831, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_838, "hide", ref _mc1859[151], (false ? V.True : V.False));
InvokeC(me_838, "yaw", ref _mc1859[152], ((V)(0D)));
InvokeC(me_838, "depth", ref _mc1859[153], ((V)(0D)));
InvokeC(me_838, "play", ref _mc1859[154], ((V)("idle")));
InvokeC(ctx_752, "timer", ref _mc1859[155], ((V)("")));
Call(beep_868, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1860, int _argc1861, V dt_1867, V t_1868, V _a1865, V _a1866, V[] _rest1862) => {
MC[] _mc1892 = _mc;
IC[] _ic1893 = _ic;
double u_1869 = 0;
double q_1870 = 0;
double acc_1871 = 0;
V y_1872 = default;
if (_self1860.IsNullish) _self1860 = GlobalV;
u_1869 = ((ToNum(t_1868) - ToNum(T0_1827)) / DUR_1828);
q_1870 = ((ToNum(t_1868) - ToNum(T0_1827)) / 1000D);
acc_1871 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1869 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1835, mid_1836, near_1837), "forEach", ref _mc1892[158], Fn((V _arrowThis1880, int _argc1873, V L_1879, V _a1876, V _a1877, V _a1878, V[] _rest1874) => {
MC[] _mc1891 = _mc;
return InvokeC(L_1879, "forEach", ref _mc1891[157], Fn((V _arrowThis1888, int _argc1881, V c_1887, V _a1884, V _a1885, V _a1886, V[] _rest1882) => {
MC[] _mc1890 = _mc;
IC[] _ic1889 = _ic;
OpSetC(c_1887, "y", 1, ((V)(((ToNum(GetC(c_1887, "spd", ref _ic1889[402])) * acc_1871) * ToNum(dt_1867)))), ref _ic1889[403]);
if (LtN(GetC(c_1887, "y", ref _ic1889[404]), (-220D))) {
SetC(c_1887, "y", Add(Add(H_756, ((V)(160D))), ((V)((ToNum(Call(R_1829, V.Undef)) * 120D)))), ref _ic1889[405]);
SetC(c_1887, "x", ((V)((ToNum(Call(R_1829, V.Undef)) * ToNum(W_755)))), ref _ic1889[406]);
}
InvokeC(GetC(c_1887, "e", ref _ic1889[410]), "setAttribute", ref _mc1890[156], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1887, "x", ref _ic1889[407]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1887, "y", ref _ic1889[408]))).S(") scale(").V(GetC(c_1887, "s", ref _ic1889[409])).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1872 = ((u_1869 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_756) * 0.56))), ((V)((1D - Pow((1D - (u_1869 / 0.18)), 2D))))) : ((V)(((u_1869 > 0.8) ? ((ToNum(H_756) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1869 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_756) * 0.6) + 170D))) : ((ToNum(H_756) * 0.56) + (6D * FdLibm.Sin((q_1870 * 9D))))))));
InvokeC(me_838, "set", ref _mc1892[161], ((V)((((ToNum(W_755) / 2D) + (10D * FdLibm.Sin((q_1870 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1893[411]), "random", ref _mc1892[159])) - 0.5) * 3D)))), Add(y_1872, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1893[412]), "random", ref _mc1892[160])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_838, "rot", ref _mc1892[162], ((V)((5D * FdLibm.Sin((q_1870 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_838, "pose", ref _mc1892[163], NewObj(9).Spread(Call(HUP_849, V.Undef, ((V)(q_1870)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1870 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1870 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1870 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1870 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1869 >= 1D) && !(Truthy(done_1832)))) {
V t0_1894 = default;
V fade_1895 = default;
done_1832 = (true ? V.True : V.False);
t0_1894 = InvokeC(GV("performance", ref _ic1893[413]), "now", ref _mc1892[164]);
fade_1895 = Fn((V _arrowThis1902, int _argc1896, V _a1898, V _a1899, V _a1900, V _a1901, V[] _rest1897) => {
MC[] _mc1905 = _mc;
IC[] _ic1904 = _ic;
double w_1903 = 0;
w_1903 = ((ToNum(InvokeC(GV("performance", ref _ic1904[414]), "now", ref _mc1905[165])) - ToNum(t0_1894)) / 110D);
InvokeC(flash_833, "setAttribute", ref _mc1905[166], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1903)))));
if ((w_1903 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1904[415]), V.Undef, fade_1895);
}
InvokeC(gB_1830, "remove", ref _mc1905[167]);
InvokeC(gF_1831, "remove", ref _mc1905[168]);
InvokeC(me_838, "rot", ref _mc1905[169], ((V)(0D)));
dive_847 = V.Null;
pool_846 = Call(poolScene_870, V.Undef);
SetC(st_850, "phase", ((V)("pool")), ref _ic1904[416]);
Call(unflash_863, V.Undef, ((V)(280D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1893[417]), V.Undef, fade_1895);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_870 = Fn((V _self1906, int _argc1907, V _a1909, V _a1910, V _a1911, V _a1912, V[] _rest1908) => {
MC[] _mc2911 = _mc;
IC[] _ic2884 = _ic;
V k_1913 = default;
V v_1914 = default;
Tup tr_1915 = default;
double pts_1916 = 0;
double PX_1917 = 0;
double PY_1918 = 0;
double RX_1919 = 0;
double RY_1920 = 0;
double TB_1921 = 0;
double IR_1922 = 0;
double WY_1923 = 0;
double LX_1924 = 0;
V ell_1925 = default;
JsStrBuf b_1926 = null;
V R_1927 = default;
V water_1928 = default;
V duck_1929 = default;
V ballS_1930 = default;
V duckG_1931 = default;
V ballG_1932 = default;
V waterW_1933 = default;
V flood_1934 = default;
double YW_1935 = 0;
V splG_1936 = default;
V wc_1937 = default;
V waterF_1938 = default;
V ringG_1939 = default;
V rings_1940 = default;
V front_1941 = default;
V spillG_1942 = default;
JsStrBuf f_1943 = null;
V spots_1944 = default;
double vr_1945 = 0;
double LV_1946 = 0;
V BIG_1947 = default;
double PLAY_1948 = 0;
V T0p_1949 = default;
V noticeAt_1950 = default;
V fallAt_1951 = default;
V hitAt_1952 = default;
double FX0_1953 = 0;
V meXA_1954 = default;
V UPL_1955 = default;
V fx_1956 = default;
V r4_1957 = default;
V at_1958 = default;
V pre_1959 = default;
V BIGs_1960 = default;
V hit_1961 = default;
V WO_1962 = default;
V WB_1963 = default;
V WL_1964 = default;
double km_1965 = 0;
double HSTOP_1966 = 0;
double H1_1967 = 0;
double R1_1968 = 0;
double H2_1969 = 0;
double WC_1970 = 0;
double CV_1971 = 0;
V LENS_1972 = default;
double T2_1973 = 0;
double HOLD_1974 = 0;
double T3_1975 = 0;
double POP_1976 = 0;
V Rq_1977 = default;
V ringL_1978 = default;
V jetG_1979 = default;
V dropG_1980 = default;
V foam_1981 = default;
V foamPatch_1982 = default;
V srings_1983 = default;
V minis_1984 = default;
V splats_1985 = default;
V drops_1986 = default;
V spawn_1987 = default;
V inPool_1988 = default;
V su_1989 = default;
V land_1990 = default;
V crowns_1991 = default;
V crownUpd_1992 = default;
V colE_1993 = default;
V colC_1994 = default;
V colH_1995 = default;
double headOut_1996 = 0;
V colD_1997 = default;
V colUpd_1998 = default;
V bow_1999 = default;
V splashUpd_2000 = default;
double U0_2001 = 0;
double F0_2002 = 0;
double F1_2003 = 0;
double CR0_2004 = 0;
double CR1_2005 = 0;
double CBR_2006 = 0;
double CH_2007 = 0;
double CD_2008 = 0;
double CTOP_2009 = 0;
V cvId_2010 = default;
V cvG_2011 = default;
V lensG_2012 = default;
V plG_2013 = default;
V cvBody_2014 = default;
V cvLight_2015 = default;
V cvFoam_2016 = default;
V cvEdge_2017 = default;
V SH_2018 = default;
V fallG_2019 = default;
V sheet_2020 = default;
V shB_2021 = default;
V shT_2022 = default;
V stB_2023 = default;
V stT_2024 = default;
V cvIn_2025 = default;
V caus_2026 = default;
V bubs_2027 = default;
V strk_2028 = default;
double nB_2029 = 0;
V blg_2030 = default;
V fng_2031 = default;
V hmp_2032 = default;
V fdr_2033 = default;
V cspr_2034 = default;
double nL_2035 = 0;
V eTop_2036 = default;
V lens_2037 = default;
double cvSfx_2038 = 0;
double cvHit_2039 = 0;
double cvFell_2040 = 0;
double cvIO_2041 = 0;
V cvB_2042 = default;
V cvUpd_2043 = default;
V plumeP_2044 = default;
V shakeOff_2045 = default;
V laugh_2046 = default;
V shakeG_2047 = default;
double DROP_2048 = 0;
V lvlY_2049 = default;
V preScene_2050 = default;
V bigScene_2051 = default;
V boom_2052 = default;
if (_self1906.IsNullish) _self1906 = GlobalV;
crownUpd_1992 = Fn((V _self2053, int _argc2054, V c_2060, V w_2061, V _a2058, V _a2059, V[] _rest2055) => {
MC[] _mc2072 = _mc;
IC[] _ic2071 = _ic;
double up_2062 = 0;
V fall_2063 = default;
double hk_2064 = 0;
double rr_2065 = 0;
double ry_2066 = 0;
double tr_2067 = 0;
V P_2068 = default;
V half_2069 = default;
Tup fr_2070 = default;
if (_self2053.IsNullish) _self2053 = GlobalV;
if ((!(Truthy(GetC(c_2060, "on", ref _ic2071[418]))) || LtN(w_2061, 0D))) {
InvokeC(GetC(c_2060, "b", ref _ic2071[419]), "setAttribute", ref _mc2072[170], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2060, "f", ref _ic2071[420]), "setAttribute", ref _mc2072[171], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2060, "hl", ref _ic2071[421]), "setAttribute", ref _mc2072[172], ((V)("d")), ((V)("")));
return default;
}
up_2062 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2061) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2063 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2061) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_2064 = (up_2062 * (1D - (ToNum(fall_2063) * ToNum(fall_2063))));
rr_2065 = (ToNum(GetC(c_2060, "R", ref _ic2071[422])) * ((0.45 + (0.55 * up_2062)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2061) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_2066 = (rr_2065 * 0.24);
tr_2067 = (2.5 + (3D * km_1965));
P_2068 = FnTup((V _arrowThis2081, int _argc2073, V a_2079, V h_2080, V _a2077, V _a2078, V[] _rest2074) => {
IC[] _ic2085 = _ic;
double x_2082 = 0;
double y_2083 = 0;
double f_2084 = 0;
x_2082 = (FdLibm.Cos(ToNum(a_2079)) * rr_2065);
y_2083 = (FdLibm.Sin(ToNum(a_2079)) * ry_2066);
f_2084 = (1D + ((0.2 * ToNum(h_2080)) / Max(1D, ToNum(GetC(c_2060, "H", ref _ic2085[423])))));
return new Tup(((V)((LX_1924 + (x_2082 * f_2084)))), ((V)(((WY_1923 + (y_2083 * f_2084)) - ToNum(h_2080)))));
return default;
}, 2, "", true);
if ((GeN(w_2061, 0.42) && !(Truthy(GetC(c_2060, "out", ref _ic2071[424]))))) {
SetC(c_2060, "out", ((V)(1D)), ref _ic2071[425]);
{
double i_2086 = 0;
i_2086 = 0D;
while (true) {
if (!((i_2086 < (2D * ToNum(GetC(c_2060, "n", ref _ic2071[426])))))) break;
double a_2088 = 0;
Tup p_2089 = default;
a_2088 = ((i_2086 / (2D * ToNum(GetC(c_2060, "n", ref _ic2071[427])))) * ToNum(TAU_22));
p_2089 = CallT(P_2068, V.Undef, ((V)(a_2088)), ((V)((ToNum(GetC(c_2060, "H", ref _ic2071[428])) * 0.9))));
Call(spawn_1987, V.Undef, p_2089.Get(0), p_2089.Get(1), ((V)(((FdLibm.Cos(a_2088) * (50D + (140D * km_1965))) * (0.6 + (ToNum(Call(Rq_1977, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1965))) * (0.5 + (ToNum(Call(Rq_1977, V.Undef)) * 0.6))))), ((V)((tr_2067 * 1.1))), ((V)(((WY_1923 + ((FdLibm.Sin(a_2088) * ry_2066) * 1.4)) + 6D))));
i_2086 = (i_2086 + 2D);
}
}
}
if ((hk_2064 < 0.02)) {
InvokeC(GetC(c_2060, "b", ref _ic2071[429]), "setAttribute", ref _mc2072[173], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2060, "f", ref _ic2071[430]), "setAttribute", ref _mc2072[174], ((V)("d")), ((V)("")));
InvokeC(GetC(c_2060, "hl", ref _ic2071[431]), "setAttribute", ref _mc2072[175], ((V)("d")), ((V)("")));
return default;
}
half_2069 = FnTup((V _arrowThis2099, int _argc2090, V a0_2096, V a1_2097, V tips_2098, V _a2095, V[] _rest2091) => {
MC[] _mc2112 = _mc;
IC[] _ic2105 = _ic;
V N_2100 = default;
V @base_2101 = default;
V top_2102 = default;
JsStrBuf tipd_2103 = null;
JsStrBuf d_2104 = null;
N_2100 = GetC(c_2060, "n", ref _ic2105[432]);
@base_2101 = Arr();
top_2102 = Arr();
tipd_2103 = JsStrBuf.Local("");
{
double i_2106 = 0;
i_2106 = 0D;
while (true) {
if (!(Le(((V)(i_2106)), N_2100))) break;
V a_2108 = default;
V spike_2109 = default;
double h_2110 = 0;
V p_2111 = default;
a_2108 = Add(a0_2096, ((V)((((ToNum(a1_2097) - ToNum(a0_2096)) * i_2106) / ToNum(N_2100)))));
spike_2109 = (((i_2106 % 2D) == 0D) ? V.True : V.False);
h_2110 = ((ToNum(GetC(c_2060, "H", ref _ic2105[433])) * hk_2064) * (Truthy(spike_2109) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2106 * 2.7))), GetC(c_2060, "R", ref _ic2105[434]))))))) : 0.5));
PushC(@base_2101, ref _mc2112[176], Call(P_2068, V.Undef, a_2108, ((V)(0D))));
p_2111 = Call(P_2068, V.Undef, a_2108, ((V)(h_2110)));
PushC(top_2102, ref _mc2112[177], p_2111);
if (Truthy((spike_2109 is var _t2113 && !Truthy(_t2113) ? _t2113 : tips_2098))) {
tipd_2103.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2111, 0), ((V)(tr_2067))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2111, 1)) - (tr_2067 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_2067)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2067)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_2067))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_2067)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2067)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_2067))))).S(" 0");
}
i_2106++;
}
}
d_2104 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2101, "map", ref _mc2112[178], Fn((V _arrowThis2121, int _argc2114, V p_2120, V _a2117, V _a2118, V _a2119, V[] _rest2115) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2120, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2120, 1))).End()));
}, 1, "", true)), "join", ref _mc2112[179], ((V)("L")))).End());
{
V i_2122 = default;
i_2122 = N_2100;
while (true) {
if (!(GeN(i_2122, 0D))) break;
V p_2124 = default;
p_2124 = GetK(top_2102, i_2122);
if (SEq(i_2122, N_2100)) {
d_2104.S("L").V(Call(r2_20, V.Undef, GetI(p_2124, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2124, 1)));
} else {
V q_2125 = default;
q_2125 = GetK(top_2102, Add(i_2122, ((V)(1D))));
d_2104.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2124, 0), GetI(q_2125, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2124, 1)), ToNum(GetI(q_2125, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2124, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2124, 1)));
}
PostInc(ref i_2122, -1D);
}
}
return new Tup(((V)(string.Concat(d_2104.Str, "Z", tipd_2103.Str))), top_2102);
return default;
}, 3, "", true);
InvokeC(GetC(c_2060, "b", ref _ic2071[435]), "setAttribute", ref _mc2072[180], ((V)("d")), CallT(half_2069, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_2064 > 0.5) ? V.True : V.False)).Get(0));
fr_2070 = CallT(half_2069, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_2064 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_2060, "f", ref _ic2071[436]), "setAttribute", ref _mc2072[181], ((V)("d")), fr_2070.Get(0));
InvokeC(GetC(c_2060, "hl", ref _ic2071[438]), "setAttribute", ref _mc2072[185], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_2070.Get(1), "slice", ref _mc2072[182], ((V)(2D)), ((V)((-2D)))), "map", ref _mc2072[183], Fn((V _arrowThis2133, int _argc2126, V p_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
IC[] _ic2134 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2132, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2132, 1), ((V)(((ToNum(GetC(c_2060, "H", ref _ic2134[437])) * hk_2064) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc2072[184], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1998 = Fn((V _self2135, int _argc2136, V w_2142, V _a2139, V _a2140, V _a2141, V[] _rest2137) => {
MC[] _mc2153 = _mc;
double up_2143 = 0;
V fall_2144 = default;
double wob_2145 = 0;
double h_2146 = 0;
double wb_2147 = 0;
double wn_2148 = 0;
double rh_2149 = 0;
if (_self2135.IsNullish) _self2135 = GlobalV;
if (((H2_1969 <= 0D) || LtN(w_2142, 0D))) {
return default;
}
up_2143 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2142) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2144 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2142) - HOLD_1974) + T2_1973) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2145 = ((GtN(w_2142, 0.42) && LtN(w_2142, (HOLD_1974 - T2_1973))) ? (FdLibm.Sin((ToNum(w_2142) * 34D)) * 3D) : 0D);
h_2146 = (((H2_1969 * up_2143) * (1D - (ToNum(fall_2144) * ToNum(fall_2144)))) + wob_2145);
if ((GeN(w_2142, (HOLD_1974 - T2_1973)) && !(NumTruthy(headOut_1996)))) {
double rh_2150 = 0;
headOut_1996 = 1D;
rh_2150 = (WC_1970 * 0.7);
Call(spawn_1987, V.Undef, ((V)(LX_1924)), ((V)(((WY_1923 - H2_1969) + rh_2150))), ((V)(((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1965)))), ((V)(rh_2150)), ((V)((WY_1923 + 4D))));
{
double i_2151 = 0;
i_2151 = 0D;
while (true) {
if (!((i_2151 < (6D + (8D * km_1965))))) break;
Call(spawn_1987, V.Undef, ((V)((LX_1924 + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * WC_1970)))), ((V)(((WY_1923 - H2_1969) + rh_2150))), ((V)(((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * (160D + (200D * km_1965))))), ((V)((-(60D + (ToNum(Call(Rq_1977, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1977, V.Undef)) * 3.5)))), ((V)(((WY_1923 - 10D) + (ToNum(Call(Rq_1977, V.Undef)) * 40D)))));
i_2151++;
}
}
}
if ((h_2146 < 4D)) {
InvokeC(colE_1993, "setAttribute", ref _mc2153[186], ((V)("d")), ((V)("")));
InvokeC(colC_1994, "setAttribute", ref _mc2153[187], ((V)("d")), ((V)("")));
InvokeC(colH_1995, "setAttribute", ref _mc2153[188], ((V)("d")), ((V)("")));
return default;
}
wb_2147 = (WC_1970 * (1.1 + (0.7 * ToNum(fall_2144))));
wn_2148 = ((WC_1970 * 0.56) * (1D - (0.25 * ToNum(fall_2144))));
rh_2149 = (NumTruthy(headOut_1996) ? (wn_2148 * 0.95) : (WC_1970 * 0.7));
InvokeC(colE_1993, "setAttribute", ref _mc2153[189], ((V)("d")), Call(colD_1997, V.Undef, ((V)(h_2146)), ((V)(wb_2147)), ((V)(wn_2148)), ((V)(rh_2149)), ((V)(0D))));
InvokeC(colC_1994, "setAttribute", ref _mc2153[190], ((V)("d")), Call(colD_1997, V.Undef, ((V)((h_2146 * 0.92))), ((V)((wb_2147 * 0.4))), ((V)((wn_2148 * 0.38))), ((V)((rh_2149 * 0.42))), ((V)(((-wn_2148) * 0.2)))));
InvokeC(colH_1995, "setAttribute", ref _mc2153[191], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1924 - (wn_2148 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1923 - (h_2146 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1924 - (wn_2148 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1923 - h_2146) + (rh_2149 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_2000 = Fn((V _self2154, int _argc2155, V u_2161, V dt_2162, V _a2159, V _a2160, V[] _rest2156) => {
MC[] _mc2166 = _mc;
IC[] _ic2167 = _ic;
double w_2163 = 0;
V fo_2164 = default;
double fs_2165 = 0;
if (_self2154.IsNullish) _self2154 = GlobalV;
w_2163 = (ToNum(u_2161) - HSTOP_1966);
su_1989 = u_2161;
fo_2164 = (LtN(u_2161, HSTOP_1966) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2161) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2165 = (((0.35 + (0.65 * ToNum(fo_2164))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2163 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1965)));
InvokeC(foam_1981, "setAttribute", ref _mc2166[192], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1924).S(" ").N((WY_1923 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2165)))).S(")").End())));
InvokeC(foam_1981, "setAttribute", ref _mc2166[193], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2164) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2163 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
Call(at_1958, V.Undef, foamPatch_1982, ((V)(LX_1924)), ((V)((WY_1923 + 2D))), ((V)(((0.4 + (0.6 * km_1965)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2163 / 0.4))), ((V)(0.01)), ((V)(1D))))))), ((V)((((9D + (12D * km_1965)) / 21D) * ToNum(Call(cl_18, V.Undef, ((V)((w_2163 / 0.4))), ((V)(0.01)), ((V)(1D))))))));
InvokeC(foamPatch_1982, "setAttribute", ref _mc2166[194], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2163 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2163 > 0D) ? 1D : 0D))))));
if ((w_2163 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_850, "fan", ref _ic2167[439])))) {
double n_2168 = 0;
SetC(st_850, "fan", ((V)(1D)), ref _ic2167[440]);
n_2168 = Round((10D + (40D * km_1965)));
{
double i_2169 = 0;
i_2169 = 0D;
while (true) {
if (!((i_2169 < n_2168))) break;
double a_2171 = 0;
double sp_2172 = 0;
a_2171 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 2.3));
sp_2172 = ((150D + (380D * km_1965)) * (0.4 + (ToNum(Call(Rq_1977, V.Undef)) * 0.8)));
Call(spawn_1987, V.Undef, ((V)((LX_1924 + (FdLibm.Cos(a_2171) * 12D)))), ((V)((WY_1923 - 6D))), ((V)((FdLibm.Cos(a_2171) * sp_2172))), ((V)((FdLibm.Sin(a_2171) * sp_2172))), ((V)((2.5 + (ToNum(Call(Rq_1977, V.Undef)) * (3D + (4D * km_1965)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2171) * sp_2172)) > 220D) ? ((WY_1923 + 50D) + (ToNum(Call(Rq_1977, V.Undef)) * 90D)) : ((WY_1923 - 12D) + (ToNum(Call(Rq_1977, V.Undef)) * 36D))))));
i_2169++;
}
}
}
InvokeC(crowns_1991, "forEach", ref _mc2166[195], Fn((V _arrowThis2180, int _argc2173, V c_2179, V _a2176, V _a2177, V _a2178, V[] _rest2174) => {
IC[] _ic2181 = _ic;
return Call(crownUpd_1992, V.Undef, c_2179, ((V)(((w_2163 - ToNum(GetC(c_2179, "t0", ref _ic2181[441]))) * ToNum((GetC(c_2179, "sp", ref _ic2181[442]) is var _t2182 && Truthy(_t2182) ? _t2182 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1998, V.Undef, ((V)((w_2163 - T2_1973))));
InvokeC(srings_1983, "forEach", ref _mc2166[197], Fn((V _arrowThis2190, int _argc2183, V r_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
MC[] _mc2194 = _mc;
IC[] _ic2193 = _ic;
double q_2191 = 0;
double rr_2192 = 0;
q_2191 = (w_2163 - ToNum(GetC(r_2189, "d0", ref _ic2193[443])));
if (((q_2191 < 0D) || (GtN(GetC(r_2189, "d0", ref _ic2193[444]), 0.5) && (H2_1969 <= 0D)))) {
return default;
}
rr_2192 = (14D + ((((RX_1919 - IR_1922) - 24D) * (1D - FdLibm.Exp(((-q_2191) * 2.2)))) * (GtN(GetC(r_2189, "d0", ref _ic2193[445]), 0.5) ? 0.7 : 1D)));
Call(at_1958, V.Undef, GetC(r_2189, "e", ref _ic2193[446]), ((V)(LX_1924)), ((V)((WY_1923 + 2D))), ((V)((rr_2192 / 140D))), ((V)((rr_2192 / 140D))));
InvokeC(GetC(r_2189, "e", ref _ic2193[447]), "setAttribute", ref _mc2194[196], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2191 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
{
foreach (V _k2195 in new JsIter(drops_1986)) {
V q_2196 = default;
q_2196 = _k2195;
double sp_2197 = 0;
double sx_2198 = 0;
if (!(Truthy(GetC(q_2196, "on", ref _ic2167[448])))) {
continue;
}
OpSetC(q_2196, "vy", 0, ((V)((900D * ToNum(dt_2162)))), ref _ic2167[449]);
OpSetC(q_2196, "x", 0, ((V)((ToNum(GetC(q_2196, "vx", ref _ic2167[450])) * ToNum(dt_2162)))), ref _ic2167[451]);
OpSetC(q_2196, "y", 0, ((V)((ToNum(GetC(q_2196, "vy", ref _ic2167[452])) * ToNum(dt_2162)))), ref _ic2167[453]);
if ((GtN(GetC(q_2196, "vy", ref _ic2167[454]), 0D) && Ge(GetC(q_2196, "y", ref _ic2167[455]), GetC(q_2196, "ly", ref _ic2167[456])))) {
SetC(q_2196, "on", ((V)(0D)), ref _ic2167[457]);
SetC(GetC(GetC(q_2196, "g", ref _ic2167[458]), "style", ref _ic2167[459]), "display", ((V)("none")), ref _ic2167[460]);
if (!(Truthy(GetC(q_2196, "ns", ref _ic2167[461])))) {
Call(land_1990, V.Undef, GetC(q_2196, "x", ref _ic2167[462]), GetC(q_2196, "ly", ref _ic2167[463]));
}
continue;
}
sp_2197 = Hypot(ToNum(GetC(q_2196, "vx", ref _ic2167[464])), ToNum(GetC(q_2196, "vy", ref _ic2167[465])));
sx_2198 = (1D + Min(0.7, (sp_2197 / 1000D)));
InvokeC(GetC(q_2196, "g", ref _ic2167[470]), "setAttribute", ref _mc2166[198], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2196, "x", ref _ic2167[466]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2196, "y", ref _ic2167[467]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2196, "vy", ref _ic2167[468])), ToNum(GetC(q_2196, "vx", ref _ic2167[469]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2198)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2198))))).S(")").End())));
}
}
InvokeC(minis_1984, "forEach", ref _mc2166[201], Fn((V _arrowThis2206, int _argc2199, V o_2205, V _a2202, V _a2203, V _a2204, V[] _rest2200) => {
MC[] _mc2209 = _mc;
IC[] _ic2208 = _ic;
double q_2207 = 0;
q_2207 = (ToNum(su_1989) - ToNum(GetC(o_2205, "t0", ref _ic2208[471])));
if ((q_2207 > 0.6)) {
if ((q_2207 < 0.7)) {
InvokeC(GetC(o_2205, "e", ref _ic2208[472]), "setAttribute", ref _mc2209[199], ((V)("opacity")), ((V)(0D)));
}
return default;
}
{
double z_2210 = 0;
z_2210 = ((3D + ((20D * Max(0D, q_2207)) / 0.6)) / 23D);
Call(at_1958, V.Undef, GetC(o_2205, "e", ref _ic2208[473]), GetC(o_2205, "x", ref _ic2208[474]), GetC(o_2205, "y", ref _ic2208[475]), ((V)(z_2210)), ((V)(z_2210)));
}
InvokeC(GetC(o_2205, "e", ref _ic2208[476]), "setAttribute", ref _mc2209[200], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2207 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1985, "forEach", ref _mc2166[204], Fn((V _arrowThis2218, int _argc2211, V o_2217, V _a2214, V _a2215, V _a2216, V[] _rest2212) => {
MC[] _mc2222 = _mc;
IC[] _ic2221 = _ic;
double q_2219 = 0;
V g_2220 = default;
q_2219 = (ToNum(su_1989) - ToNum(GetC(o_2217, "t0", ref _ic2221[477])));
if ((q_2219 > 1.2)) {
if ((q_2219 < 1.3)) {
InvokeC(GetC(o_2217, "e", ref _ic2221[478]), "setAttribute", ref _mc2222[202], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2220 = Call(cl_18, V.Undef, ((V)((q_2219 / 0.08))), ((V)(0.1)), ((V)(1D)));
Call(at_1958, V.Undef, GetC(o_2217, "e", ref _ic2221[479]), GetC(o_2217, "x", ref _ic2221[480]), GetC(o_2217, "y", ref _ic2221[481]), g_2220, g_2220);
InvokeC(GetC(o_2217, "e", ref _ic2221[482]), "setAttribute", ref _mc2222[203], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2219 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_2043, V.Undef, ((V)(w_2163)), dt_2162);
if (Truthy(bow_1999)) {
InvokeC(bow_1999, "setAttribute", ref _mc2166[205], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2163 - ((CV_1971 >= 1D) ? CD_2008 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_2043 = Fn((V _self2223, int _argc2224, V w_2230, V dt_2231, V _a2228, V _a2229, V[] _rest2225) => {
MC[] _mc2242 = _mc;
IC[] _ic2241 = _ic;
double tau_2232 = 0;
V put_2233 = default;
double inO_2234 = 0;
if (_self2223.IsNullish) _self2223 = GlobalV;
{
foreach (V _k2235 in new JsIter(lens_2037)) {
V q_2236 = default;
q_2236 = _k2235;
double tau_2237 = 0;
double s_2238 = 0;
double sc_2239 = 0;
V lo_2240 = default;
tau_2237 = (ToNum(w_2230) - ToNum(GetC(q_2236, "ta", ref _ic2241[483])));
if ((tau_2237 < 0D)) {
continue;
}
if (Gt(((V)(tau_2237)), GetC(q_2236, "life", ref _ic2241[484]))) {
if (!(Truthy(GetC(q_2236, "gone", ref _ic2241[485])))) {
SetC(q_2236, "gone", ((V)(1D)), ref _ic2241[486]);
InvokeC(GetC(q_2236, "g", ref _ic2241[487]), "setAttribute", ref _mc2242[206], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(q_2236, "tr", ref _ic2241[488]), "setAttribute", ref _mc2242[207], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2238 = ((ToNum(GetC(q_2236, "v0", ref _ic2241[489])) * tau_2237) + (((0.5 * ToNum(GetC(q_2236, "a", ref _ic2241[490]))) * tau_2237) * tau_2237));
sc_2239 = ((tau_2237 < 0.08) ? (1.25 - ((0.25 * tau_2237) / 0.08)) : 1D);
InvokeC(GetC(q_2236, "g", ref _ic2241[494]), "setAttribute", ref _mc2242[208], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2236, "x", ref _ic2241[491]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2237 * 5D))), GetC(q_2236, "ph", ref _ic2241[492])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2236, "y0", ref _ic2241[493]), ((V)(s_2238))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2239)))).S(")").End())));
lo_2240 = Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2236, "life", ref _ic2241[495])) - tau_2237) / 0.35))), ((V)(0D)), ((V)(1D))));
InvokeC(GetC(q_2236, "g", ref _ic2241[496]), "setAttribute", ref _mc2242[209], ((V)("opacity")), lo_2240);
Call(at_1958, V.Undef, GetC(q_2236, "tr", ref _ic2241[497]), Add(GetC(q_2236, "x", ref _ic2241[498]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2237 * 5D))), GetC(q_2236, "ph", ref _ic2241[499])))))))), Add(GetC(q_2236, "y0", ref _ic2241[500]), ((V)(s_2238))), ((V)(sc_2239)), ((V)((sc_2239 * Max(0.01, (Min(s_2238, 90D) / 90D))))));
InvokeC(GetC(q_2236, "tr", ref _ic2241[501]), "setAttribute", ref _mc2242[210], ((V)("opacity")), lo_2240);
}
}
if ((CV_1971 <= 0D)) {
return default;
}
if ((LtN(w_2230, CR0_2004) || GtN(w_2230, (CD_2008 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_2011, "style", ref _ic2241[502]), "display", ref _ic2241[503]), "none")) {
SetC(GetC(cvG_2011, "style", ref _ic2241[504]), "display", ((V)("none")), ref _ic2241[505]);
}
return default;
}
SetC(GetC(cvG_2011, "style", ref _ic2241[506]), "display", ((V)("")), ref _ic2241[507]);
if (!(NumTruthy(cvSfx_2038))) {
cvSfx_2038 = 1D;
InvokeC(SFX_21, "splash", ref _mc2242[211]);
}
if (((!(NumTruthy(cvHit_2039)) && GeN(w_2230, CR1_2005)) && (CV_1971 > 0D))) {
cvHit_2039 = 1D;
InvokeC(SFX_21, "splash", ref _mc2242[212]);
}
tau_2232 = (ToNum(w_2230) - U0_2001);
put_2233 = Fn((V _arrowThis2252, int _argc2243, V e_2249, V y_2250, V on_2251, V _a2248, V[] _rest2244) => {
MC[] _mc2253 = _mc;
if (Truthy(on_2251)) {
Call(at_1958, V.Undef, e_2249, ((V)(0D)), y_2250, ((V)(1D)), ((V)(1D)));
}
InvokeC(e_2249, "setAttribute", ref _mc2253[213], ((V)("opacity")), ((V)((Truthy(on_2251) ? 1D : 0D))));
return default;
}, 3, "", true);
if (LtN(w_2230, F0_2002)) {
V xt_2254 = default;
V xb_2255 = default;
double yT_2256 = 0;
double yB_2257 = 0;
double wb0_2258 = 0;
double wb_2259 = 0;
double wt_2260 = 0;
V body_2261 = default;
V foam_2262 = default;
V light_2263 = default;
xt_2254 = Call(cl_18, V.Undef, ((V)((tau_2232 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2255 = Call(cl_18, V.Undef, ((V)(((tau_2232 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2256 = (WY_1923 - (((WY_1923 + (0.6 * ToNum(H_756))) * ToNum(xt_2254)) * (1.6 - (0.6 * ToNum(xt_2254)))));
yB_2257 = (WY_1923 - (((WY_1923 + (0.25 * ToNum(H_756))) * ToNum(xb_2255)) * (1.4 - (0.4 * ToNum(xb_2255)))));
wb0_2258 = (150D * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2232 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2259 = (wb0_2258 * (1D - (0.55 * ToNum(xb_2255))));
wt_2260 = (wb0_2258 * (1.15 + (1.9 * ToNum(xt_2254))));
body_2261 = ((V)(""));
foam_2262 = ((V)(""));
light_2263 = ((V)(""));
if ((((yB_2257 + 50D) > 0D) && ((yB_2257 - yT_2256) > 2D))) {
V P_2264 = default;
P_2264 = Call(plumeP_2044, V.Undef, ((V)(yT_2256)), ((V)(yB_2257)), ((V)(wb_2259)), ((V)(wt_2260)), w_2230, (LeN(xb_2255, 0D) ? V.True : V.False));
body_2261 = GetI(P_2264, 0);
foam_2262 = GetI(P_2264, 1);
light_2263 = GetI(Call(plumeP_2044, V.Undef, ((V)((yT_2256 + (0.14 * (yB_2257 - yT_2256))))), ((V)(yB_2257)), ((V)((wb_2259 * 0.5))), ((V)((wt_2260 * 0.58))), Add(w_2230, ((V)(1.7))), (LeN(xb_2255, 0D) ? V.True : V.False)), 0);
Object_assign(cvB_2042, Lit(ref _sh[51], _ln[51], ((V)(wt_2260)), ((V)(yT_2256))));
} else {
SetC(cvB_2042, "top", ((V)((-999D))), ref _ic2241[508]);
}
InvokeC(cvBody_2014, "setAttribute", ref _mc2242[214], ((V)("d")), body_2261);
InvokeC(cvEdge_2017, "setAttribute", ref _mc2242[215], ((V)("d")), body_2261);
InvokeC(cvFoam_2016, "setAttribute", ref _mc2242[216], ((V)("d")), foam_2262);
InvokeC(cvLight_2015, "setAttribute", ref _mc2242[217], ((V)("d")), light_2263);
} else {
V q_2265 = default;
V qd_2266 = default;
V yB_2267 = default;
V yT_2268 = default;
SetC(cvB_2042, "top", ((V)((-999D))), ref _ic2241[509]);
if (!(NumTruthy(cvFell_2040))) {
cvFell_2040 = 1D;
SetC(GetC(plG_2013, "style", ref _ic2241[510]), "display", ((V)("none")), ref _ic2241[511]);
}
q_2265 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2230) - F0_2002) / (F1_2003 - F0_2002)))), ((V)(0D)), ((V)(1D)));
qd_2266 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2230) - CH_2007) / (CD_2008 - CH_2007)))), ((V)(0D)), ((V)(1D)));
yB_2267 = (LtN(w_2230, F1_2003) ? ((V)(((-70D) + (ToNum(Add(H_756, ((V)(140D)))) * ((0.35 * ToNum(q_2265)) + ((0.65 * ToNum(q_2265)) * ToNum(q_2265))))))) : Add(Add(H_756, ((V)(70D))), ((V)((100D * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(w_2230) - F1_2003) / (CH_2007 - F1_2003)))), ((V)(0D)), ((V)(1D)))))))));
yT_2268 = Call(lerp_19, V.Undef, ((V)(CTOP_2009)), Add(H_756, ((V)(110D))), ((V)((ToNum(qd_2266) * ToNum(qd_2266)))));
Call(put_2233, V.Undef, shB_2021, yB_2267, (LtN(w_2230, CH_2007) ? V.True : V.False));
Call(put_2233, V.Undef, stB_2023, yB_2267, (LtN(w_2230, F1_2003) ? V.True : V.False));
Call(put_2233, V.Undef, shT_2022, yT_2268, (GeN(w_2230, CH_2007) ? V.True : V.False));
Call(put_2233, V.Undef, stT_2024, yT_2268, (GeN(w_2230, CH_2007) ? V.True : V.False));
}
inO_2234 = (ToNum(Call(cl_18, V.Undef, ((V)((((ToNum(w_2230) - F1_2003) + 0.05) / 0.06))), ((V)(0D)), ((V)(1D)))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (((ToNum(w_2230) - CH_2007) - 0.06) / 0.14)))), ((V)(0D)), ((V)(1D)))));
InvokeC(fdr_2033, "forEach", ref _mc2242[219], Fn((V _arrowThis2276, int _argc2269, V q_2275, V _a2272, V _a2273, V _a2274, V[] _rest2270) => {
MC[] _mc2280 = _mc;
IC[] _ic2279 = _ic;
double ta_2277 = 0;
double y_2278 = 0;
ta_2277 = (ToNum(w_2230) - ToNum(GetC(q_2275, "t0", ref _ic2279[512])));
if (((ta_2277 < 0D) || GtN(w_2230, (F1_2003 + 0.02)))) {
if (Truthy(GetC(q_2275, "on", ref _ic2279[513]))) {
SetC(q_2275, "on", ((V)(0D)), ref _ic2279[514]);
SetC(GetC(GetC(q_2275, "g", ref _ic2279[515]), "style", ref _ic2279[516]), "display", ((V)("none")), ref _ic2279[517]);
}
return default;
}
y_2278 = (((-20D) + (ToNum(GetC(q_2275, "v", ref _ic2279[518])) * ta_2277)) + ((700D * ta_2277) * ta_2277));
if (Gt(((V)(y_2278)), Add(H_756, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2275, "on", ref _ic2279[519])))) {
SetC(q_2275, "on", ((V)(1D)), ref _ic2279[520]);
SetC(GetC(GetC(q_2275, "g", ref _ic2279[521]), "style", ref _ic2279[522]), "display", ((V)("")), ref _ic2279[523]);
}
InvokeC(GetC(q_2275, "g", ref _ic2279[525]), "setAttribute", ref _mc2280[218], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2275, "x", ref _ic2279[524]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2278)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2277 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
if (((inO_2234 > 0D) || (cvIO_2041 > 0D))) {
cvIO_2041 = inO_2234;
InvokeC(caus_2026, "forEach", ref _mc2242[221], Fn((V _arrowThis2288, int _argc2281, V c_2287, V _a2284, V _a2285, V _a2286, V[] _rest2282) => {
MC[] _mc2290 = _mc;
IC[] _ic2289 = _ic;
OpSetC(c_2287, "x", 0, ((V)((ToNum(GetC(c_2287, "vx", ref _ic2289[526])) * ToNum(dt_2231)))), ref _ic2289[527]);
if (LtN(GetC(c_2287, "x", ref _ic2289[528]), (-120D))) {
OpSetC(c_2287, "x", 0, Add(W_755, ((V)(240D))), ref _ic2289[529]);
}
if (Gt(GetC(c_2287, "x", ref _ic2289[530]), Add(W_755, ((V)(120D))))) {
OpSetC(c_2287, "x", 1, Add(W_755, ((V)(240D))), ref _ic2289[531]);
}
Call(at_1958, V.Undef, GetC(c_2287, "e", ref _ic2289[532]), GetC(c_2287, "x", ref _ic2289[533]), Add(GetC(c_2287, "y", ref _ic2289[534]), ((V)((6D * FdLibm.Sin(((ToNum(w_2230) * 3D) + (ToNum(GetC(c_2287, "x", ref _ic2289[535])) * 0.01))))))), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(c_2287, "e", ref _ic2289[536]), "setAttribute", ref _mc2290[220], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.3 * inO_2234)))));
return default;
}, 1, "", true));
InvokeC(bubs_2027, "forEach", ref _mc2242[223], Fn((V _arrowThis2298, int _argc2291, V b_2297, V _a2294, V _a2295, V _a2296, V[] _rest2292) => {
MC[] _mc2300 = _mc;
IC[] _ic2299 = _ic;
OpSetC(b_2297, "y", 0, ((V)((ToNum(GetC(b_2297, "vy", ref _ic2299[537])) * ToNum(dt_2231)))), ref _ic2299[538]);
if (LtN(GetC(b_2297, "y", ref _ic2299[539]), (-20D))) {
OpSetC(b_2297, "y", 0, Add(H_756, ((V)(60D))), ref _ic2299[540]);
}
Call(at_1958, V.Undef, GetC(b_2297, "e", ref _ic2299[541]), Add(GetC(b_2297, "x", ref _ic2299[542]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2230) * 7D))), GetC(b_2297, "ph", ref _ic2299[543])))))))), GetC(b_2297, "y", ref _ic2299[544]), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(b_2297, "e", ref _ic2299[545]), "setAttribute", ref _mc2300[222], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(inO_2234))));
return default;
}, 1, "", true));
InvokeC(strk_2028, "forEach", ref _mc2242[225], Fn((V _arrowThis2308, int _argc2301, V s_2307, V _a2304, V _a2305, V _a2306, V[] _rest2302) => {
MC[] _mc2312 = _mc;
IC[] _ic2311 = _ic;
V fl_2309 = default;
V L_2310 = default;
fl_2309 = (LtN(w_2230, (F1_2003 + 0.08)) ? V.True : V.False);
L_2310 = (Truthy(fl_2309) ? ((V)((ToNum(GetC(s_2307, "l", ref _ic2311[546])) * 1.8))) : GetC(s_2307, "l", ref _ic2311[547]));
OpSetC(s_2307, "y", 0, ((V)(((Truthy(fl_2309) ? 1100D : (-90D)) * ToNum(dt_2231)))), ref _ic2311[548]);
if (LtN(GetC(s_2307, "y", ref _ic2311[549]), ((-ToNum(GetC(s_2307, "l", ref _ic2311[550]))) * 2D))) {
OpSetC(s_2307, "y", 0, Add(H_756, ((V)((ToNum(GetC(s_2307, "l", ref _ic2311[551])) * 4D)))), ref _ic2311[552]);
}
if (Gt(GetC(s_2307, "y", ref _ic2311[553]), Add(H_756, GetC(s_2307, "l", ref _ic2311[554])))) {
OpSetC(s_2307, "y", 1, Add(H_756, ((V)((ToNum(GetC(s_2307, "l", ref _ic2311[555])) * 4D)))), ref _ic2311[556]);
}
Call(at_1958, V.Undef, GetC(s_2307, "e", ref _ic2311[557]), GetC(s_2307, "x", ref _ic2311[558]), GetC(s_2307, "y", ref _ic2311[559]), ((V)(1D)), ((V)((ToNum(L_2310) / 100D))));
InvokeC(GetC(s_2307, "e", ref _ic2311[560]), "setAttribute", ref _mc2312[224], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.45 * inO_2234)))));
return default;
}, 1, "", true));
}
InvokeC(cspr_2034, "forEach", ref _mc2242[228], Fn((V _arrowThis2321, int _argc2313, V q_2319, V i_2320, V _a2317, V _a2318, V[] _rest2314) => {
MC[] _mc2326 = _mc;
IC[] _ic2323 = _ic;
double tl_2322 = 0;
tl_2322 = ((U0_2001 + 0.03) + ((0.2 * ToNum(i_2320)) / ToNum(GetLen(cspr_2034))));
if ((((!(Truthy(GetC(q_2319, "on", ref _ic2323[561]))) && LtN(w_2230, F0_2002)) && GtN(GetC(cvB_2042, "top", ref _ic2323[562]), (-10D))) && GeN(w_2230, tl_2322))) {
double x_2324 = 0;
x_2324 = (PX_1917 + ((((ToNum(Call(Rq_1977, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_2042, "bw", ref _ic2323[563]))) * 0.9));
Object_assign(q_2319, Lit(ref _sh[52], _ln[52], ((V)(1D)), w_2230, ((V)(x_2324)), ((V)((ToNum(GetC(cvB_2042, "top", ref _ic2323[564])) - 6D))), ((V)((((x_2324 - PX_1917) * 1.4) + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1977, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2319, "on", ref _ic2323[565]), 1D)) {
double g_2325 = 0;
OpSetC(q_2319, "vy", 0, ((V)((900D * ToNum(dt_2231)))), ref _ic2323[566]);
OpSetC(q_2319, "x", 0, ((V)((ToNum(GetC(q_2319, "vx", ref _ic2323[567])) * ToNum(dt_2231)))), ref _ic2323[568]);
OpSetC(q_2319, "y", 0, ((V)((ToNum(GetC(q_2319, "vy", ref _ic2323[569])) * ToNum(dt_2231)))), ref _ic2323[570]);
g_2325 = (1D + ((ToNum(w_2230) - ToNum(GetC(q_2319, "t0", ref _ic2323[571]))) * 2D));
if ((((ToNum(w_2230) - ToNum(GetC(q_2319, "t0", ref _ic2323[572]))) > 0.7) || Gt(GetC(q_2319, "y", ref _ic2323[573]), Add(H_756, ((V)(30D)))))) {
SetC(q_2319, "on", ((V)(2D)), ref _ic2323[574]);
InvokeC(GetC(q_2319, "e", ref _ic2323[575]), "setAttribute", ref _mc2326[226], ((V)("opacity")), ((V)(0D)));
} else {
Call(at_1958, V.Undef, GetC(q_2319, "e", ref _ic2323[576]), GetC(q_2319, "x", ref _ic2323[577]), GetC(q_2319, "y", ref _ic2323[578]), ((V)(g_2325)), ((V)(g_2325)));
InvokeC(GetC(q_2319, "e", ref _ic2323[579]), "setAttribute", ref _mc2326[227], ((V)("opacity")), ((V)(1D)));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_2044 = FnTup((V _self2327, int _argc2328, V yT_2334, V yB_2335, V wb_2336, V wt_2337, V[] _rest2329) => {
MC[] _mc2359 = _mc;
V P_2340 = default;
V C_2341 = default;
double hg_2342 = 0;
V hw_2343 = default;
V mid_2344 = default;
V N_2345 = default;
JsStrBuf d_2346 = null;
JsStrBuf f_2347 = null;
V w_2338 = default;
V att_2339 = default;
if (_self2327.IsNullish) _self2327 = GlobalV;
w_2338 = (_argc2328 > 4 ? _rest2329[0] : V.Undef);
att_2339 = (_argc2328 > 5 ? _rest2329[1] : V.Undef);
P_2340 = Arr();
C_2341 = Arr();
hg_2342 = Max(1D, (ToNum(yB_2335) - ToNum(yT_2334)));
hw_2343 = Fn((V _arrowThis2355, int _argc2348, V s_2354, V _a2351, V _a2352, V _a2353, V[] _rest2349) => {
return Add(Add(wb_2336, ((V)(((ToNum(wt_2337) - ToNum(wb_2336)) * Pow(ToNum(s_2354), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2354) * 8D) + (ToNum(w_2338) * 13D)))))));
}, 1, "", true);
{
double i_2356 = 0;
i_2356 = 0D;
while (true) {
if (!((i_2356 <= 12D))) break;
double a_2358 = 0;
a_2358 = ((i_2356 / 12D) * System.Math.PI);
PushC(P_2340, ref _mc2359[229], Arr(((V)((PX_1917 + (FdLibm.Cos(a_2358) * ToNum(wb_2336))))), Add(yB_2335, ((V)((FdLibm.Sin(a_2358) * (Truthy(att_2339) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2356 * 1.7) + (ToNum(w_2338) * 6D)))))))))))));
i_2356++;
}
}
{
double i_2360 = 0;
i_2360 = 1D;
while (true) {
if (!((i_2360 <= 8D))) break;
PushC(P_2340, ref _mc2359[230], Arr(((V)((PX_1917 - ToNum(Call(hw_2343, V.Undef, ((V)((i_2360 / 8D)))))))), ((V)((ToNum(yB_2335) - ((hg_2342 * i_2360) / 8D))))));
i_2360++;
}
}
{
double i_2362 = 0;
i_2362 = 0D;
while (true) {
if (!((i_2362 <= 30D))) break;
double u_2364 = 0;
double lump_2365 = 0;
double pt_2366 = 0;
V p_2367 = default;
u_2364 = (i_2362 / 30D);
lump_2365 = System.Math.Abs(FdLibm.Sin((((u_2364 * System.Math.PI) * 4.5) + (ToNum(w_2338) * 2.2))));
pt_2366 = Pow((1D - lump_2365), 10D);
p_2367 = Arr(((V)((PX_1917 + ((((u_2364 * 2D) - 1D) * ToNum(Call(hw_2343, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2334) - (12D * FdLibm.Sin((u_2364 * System.Math.PI)))) - (20D * lump_2365)) - (26D * pt_2366)))));
PushC(P_2340, ref _mc2359[231], p_2367);
PushC(C_2341, ref _mc2359[232], p_2367);
i_2362++;
}
}
{
double i_2368 = 0;
i_2368 = 8D;
while (true) {
if (!((i_2368 >= 1D))) break;
PushC(P_2340, ref _mc2359[233], Arr(Add(((V)(PX_1917)), Call(hw_2343, V.Undef, ((V)((i_2368 / 8D))))), ((V)((ToNum(yB_2335) - ((hg_2342 * i_2368) / 8D))))));
i_2368--;
}
}
mid_2344 = Fn((V _arrowThis2378, int _argc2370, V p_2376, V q_2377, V _a2374, V _a2375, V[] _rest2371) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2376, 0), GetI(q_2377, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2376, 1), GetI(q_2377, 1))) / 2D))))).End()));
}, 2, "", true);
N_2345 = GetLen(P_2340);
d_2346 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2344, V.Undef, GetI(P_2340, 0), GetI(P_2340, 1))).End());
{
double i_2379 = 0;
i_2379 = 1D;
while (true) {
if (!(Le(((V)(i_2379)), N_2345))) break;
V p_2381 = default;
p_2381 = GetIdx(P_2340, (i_2379 % ToNum(N_2345)));
d_2346.S("Q").V(Call(r2_20, V.Undef, GetI(p_2381, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2381, 1))).S(" ").V(Call(mid_2344, V.Undef, p_2381, GetIdx(P_2340, ((i_2379 + 1D) % ToNum(N_2345)))));
i_2379++;
}
}
f_2347 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2341, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2341, 0), 1))).End());
{
double i_2382 = 0;
i_2382 = 1D;
while (true) {
if (!((i_2382 < (ToNum(GetLen(C_2341)) - 1D)))) break;
f_2347.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2341, i_2382), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2341, i_2382), 1))).S(" ").V(Call(mid_2344, V.Undef, GetIdx(C_2341, i_2382), GetIdx(C_2341, (i_2382 + 1D))));
i_2382++;
}
}
return new Tup(((V)(string.Concat(d_2346.Str, "Z"))), ((V)(f_2347.Str)));
return default;
}, 6, "plumeP", false);
preScene_2050 = Fn((V _self2384, int _argc2385, V LV_2391, V _a2388, V _a2389, V _a2390, V[] _rest2386) => {
MC[] _mc2412 = _mc;
IC[] _ic2411 = _ic;
V G_2392 = default;
V BG_2393 = default;
V shad_2394 = default;
V fl_2395 = default;
V fr2_2396 = default;
V pins_2397 = default;
V bEl_2398 = default;
V bR_2399 = default;
V hand_2400 = default;
V ball_2401 = default;
double tossN_2402 = 0;
double s1_2403 = 0;
V committed_2404 = default;
V mk_2405 = default;
V notes_2406 = default;
double noteN_2407 = 0;
double noteT_2408 = 0;
double splT_2409 = 0;
V eo_2410 = default;
if (_self2384.IsNullish) _self2384 = GlobalV;
G_2392 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
BG_2393 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_780, "insertBefore", ref _mc2412[234], BG_2393, GetC(scF_780, "firstChild", ref _ic2411[580]));
shad_2394 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[53], _ln[53], ((V)(49D)), ((V)(10D)), ((V)("#0b3a78")), ((V)(0D))), scB_772);
fl_2395 = InvokeC(friends_845, "find", ref _mc2412[235], Fn((V _arrowThis2420, int _argc2413, V f_2419, V _a2416, V _a2417, V _a2418, V[] _rest2414) => {
IC[] _ic2421 = _ic;
return ((!(Truthy(GetC(f_2419, "in", ref _ic2421[581]))) && LtN(GetC(f_2419, "side", ref _ic2421[582]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2396 = InvokeC(friends_845, "find", ref _mc2412[236], Fn((V _arrowThis2429, int _argc2422, V f_2428, V _a2425, V _a2426, V _a2427, V[] _rest2423) => {
IC[] _ic2430 = _ic;
return ((!(Truthy(GetC(f_2428, "in", ref _ic2430[583]))) && GtN(GetC(f_2428, "side", ref _ic2430[584]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2397 = InvokeC(friends_845, "filter", ref _mc2412[237], Fn((V _arrowThis2438, int _argc2431, V f_2437, V _a2434, V _a2435, V _a2436, V[] _rest2432) => {
IC[] _ic2439 = _ic;
return GetC(f_2437, "in", ref _ic2439[585]);
}, 1, "", true));
bEl_2398 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2393);
SetC(bEl_2398, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2411[586]);
bR_2399 = InvokeC(bEl_2398, "querySelector", ref _mc2412[238], ((V)(".ygsBr")));
hand_2400 = FnTup((V _arrowThis2447, int _argc2440, V f_2446, V _a2443, V _a2444, V _a2445, V[] _rest2441) => {
IC[] _ic2448 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2446, "x", ref _ic2448[587]), (GetC(f_2446, "rdx", ref _ic2448[588]) is var _t2449 && Truthy(_t2449) ? _t2449 : ((V)(0D))))) - (4D * ToNum(GetC(f_2446, "side", ref _ic2448[589])))))), ((V)((ToNum(GetC(f_2446, "y", ref _ic2448[590])) - 116D))));
}, 1, "", true);
ball_2401 = Lit(ref _sh[54], _ln[54], ((V)("held")), fl_2395, ((V)(0D)), fl_2395, fr2_2396, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2402 = 0D;
s1_2403 = 0D;
committed_2404 = (false ? V.True : V.False);
mk_2405 = Fn((V _arrowThis2458, int _argc2450, V txt_2456, V col_2457, V _a2454, V _a2455, V[] _rest2451) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2457).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2456).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_845, "forEach", ref _mc2412[239], Fn((V _arrowThis2466, int _argc2459, V fr_2465, V _a2462, V _a2463, V _a2464, V[] _rest2460) => {
IC[] _ic2467 = _ic;
SetC(fr_2465, "rdx", ((V)(0D)), ref _ic2467[591]);
SetC(fr_2465, "yw", ((V)((Truthy(GetC(fr_2465, "in", ref _ic2467[593])) ? 0D : (LtN(GetC(fr_2465, "side", ref _ic2467[592]), 0D) ? 22D : (-22D))))), ref _ic2467[594]);
SetC(fr_2465, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[55], _ln[55], ((V)(0D))), G_2392), ref _ic2467[595]);
SetC(GetC(fr_2465, "mk", ref _ic2467[596]), "innerHTML", (SEqN(LV_2391, 2D) ? Call(mk_2405, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2391, 1D) ? Call(mk_2405, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2467[597]);
SetC(fr_2465, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[56], _ln[56], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2392), ref _ic2467[598]);
return default;
}, 1, "", true));
notes_2406 = Arr();
{
double j_2468 = 0;
j_2468 = 0D;
while (true) {
if (!((j_2468 < 4D))) break;
V e_2470 = default;
e_2470 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[57], _ln[57], ((V)(0D))), G_2392);
SetC(e_2470, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2411[599]);
PushC(notes_2406, ref _mc2412[240], Lit(ref _sh[58], _ln[58], e_2470, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2468++;
}
}
noteN_2407 = 0D;
noteT_2408 = 0D;
splT_2409 = 0D;
eo_2410 = Fn((V _arrowThis2478, int _argc2471, V x_2477, V _a2474, V _a2475, V _a2476, V[] _rest2472) => {
return ((V)((1D - ((1D - ToNum(x_2477)) * (1D - ToNum(x_2477))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2479, int _argc2480, V t_2486, V dt_2487, V hit_2488, V _a2485, V[] _rest2481) => {
MC[] _mc2494 = _mc;
IC[] _ic2492 = _ic;
double ts_2489 = 0;
double tn_2490 = 0;
double fs_2491 = 0;
if (_self2479.IsNullish) _self2479 = GlobalV;
ts_2489 = ((ToNum(t_2486) - ToNum(T0p_1949)) / 1000D);
tn_2490 = ((ToNum(t_2486) - ToNum(noticeAt_1950)) / 1000D);
if (SEqS(GetC(ball_2401, "st", ref _ic2492[600]), "held")) {
Tup h_2493 = default;
h_2493 = CallT(hand_2400, V.Undef, GetC(ball_2401, "by", ref _ic2492[601]));
SetC(ball_2401, "x", h_2493.Get(0), ref _ic2492[602]);
SetC(ball_2401, "y", Add(h_2493.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2489 * 8D)))))), ref _ic2492[603]);
if ((((ts_2489 >= (0.2 + (tossN_2402 * 0.95))) && Lt(t_2486, noticeAt_1950)) && !(Truthy(hit_2488)))) {
SetC(ball_2401, "st", ((V)("fly")), ref _ic2492[604]);
SetC(ball_2401, "t0", t_2486, ref _ic2492[605]);
SetC(ball_2401, "from", GetC(ball_2401, "by", ref _ic2492[606]), ref _ic2492[607]);
SetC(ball_2401, "to", (SEq(GetC(ball_2401, "by", ref _ic2492[608]), fl_2395) ? fr2_2396 : fl_2395), ref _ic2492[609]);
tossN_2402++;
InvokeC(SFX_21, "tap", ref _mc2494[241]);
}
if (Truthy((hit_2488 is var _t2495 && Truthy(_t2495) ? _t2495 : ((GtN(LV_2391, 0D) && (tn_2490 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2401, "st", ((V)("fall")), ref _ic2492[610]);
SetC(ball_2401, "vx", ((V)(((-ToNum(GetC(GetC(ball_2401, "by", ref _ic2492[611]), "side", ref _ic2492[612]))) * 70D))), ref _ic2492[613]);
SetC(ball_2401, "vy", ((V)((-120D))), ref _ic2492[614]);
SetC(ball_2401, "gy", Add(GetC(GetC(ball_2401, "by", ref _ic2492[615]), "y", ref _ic2492[616]), ((V)(6D))), ref _ic2492[617]);
}
} else {
if (SEqS(GetC(ball_2401, "st", ref _ic2492[618]), "fly")) {
double a_2496 = 0;
Tup A_2497 = default;
Tup B_2498 = default;
a_2496 = ((ToNum(t_2486) - ToNum(GetC(ball_2401, "t0", ref _ic2492[619]))) / 800D);
A_2497 = CallT(hand_2400, V.Undef, GetC(ball_2401, "from", ref _ic2492[620]));
B_2498 = CallT(hand_2400, V.Undef, GetC(ball_2401, "to", ref _ic2492[621]));
if ((a_2496 < 1D)) {
SetC(ball_2401, "x", Call(lerp_19, V.Undef, A_2497.Get(0), B_2498.Get(0), ((V)(a_2496))), ref _ic2492[622]);
SetC(ball_2401, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2497.Get(1), B_2498.Get(1), ((V)(a_2496)))) - ((500D * a_2496) * (1D - a_2496))))), ref _ic2492[623]);
} else {
if ((Lt(t_2486, Add(noticeAt_1950, ((V)(150D)))) || SEqN(LV_2391, 0D))) {
SetC(ball_2401, "st", ((V)("held")), ref _ic2492[624]);
SetC(ball_2401, "by", GetC(ball_2401, "to", ref _ic2492[625]), ref _ic2492[626]);
InvokeC(SFX_21, "tap", ref _mc2494[242]);
} else {
SetC(ball_2401, "st", ((V)("fall")), ref _ic2492[627]);
SetC(ball_2401, "x", B_2498.Get(0), ref _ic2492[628]);
SetC(ball_2401, "y", B_2498.Get(1), ref _ic2492[629]);
SetC(ball_2401, "vx", ((V)((((ToNum(B_2498.Get(0)) - ToNum(A_2497.Get(0))) / 0.8) * 0.45))), ref _ic2492[630]);
SetC(ball_2401, "vy", ((V)(620D)), ref _ic2492[631]);
SetC(ball_2401, "gy", Add(GetC(GetC(ball_2401, "to", ref _ic2492[632]), "y", ref _ic2492[633]), ((V)(6D))), ref _ic2492[634]);
}
}
} else {
if (SEqS(GetC(ball_2401, "st", ref _ic2492[635]), "fall")) {
OpSetC(ball_2401, "vy", 0, ((V)((900D * ToNum(dt_2487)))), ref _ic2492[636]);
OpSetC(ball_2401, "x", 0, ((V)((ToNum(GetC(ball_2401, "vx", ref _ic2492[637])) * ToNum(dt_2487)))), ref _ic2492[638]);
OpSetC(ball_2401, "y", 0, ((V)((ToNum(GetC(ball_2401, "vy", ref _ic2492[639])) * ToNum(dt_2487)))), ref _ic2492[640]);
if (Gt(GetC(ball_2401, "y", ref _ic2492[641]), GetC(ball_2401, "gy", ref _ic2492[642]))) {
SetC(ball_2401, "y", GetC(ball_2401, "gy", ref _ic2492[643]), ref _ic2492[644]);
if (GtN(GetC(ball_2401, "vy", ref _ic2492[645]), 140D)) {
OpSetC(ball_2401, "vy", 2, ((V)((-0.42))), ref _ic2492[646]);
OpSetC(ball_2401, "vx", 2, ((V)(0.7)), ref _ic2492[647]);
InvokeC(SFX_21, "tap", ref _mc2494[243]);
} else {
SetC(ball_2401, "vy", ((V)(0D)), ref _ic2492[648]);
OpSetC(ball_2401, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2487)) * 3D)))), ref _ic2492[649]);
}
}
}
}
}
InvokeC(bEl_2398, "setAttribute", ref _mc2494[244], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2401, "x", ref _ic2492[650]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2401, "y", ref _ic2492[651]))).S(")").End())));
InvokeC(bR_2399, "setAttribute", ref _mc2494[245], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2401, "st", ref _ic2492[653]), "held") ? 0D : ((ts_2489 * 400D) + (ToNum(GetC(ball_2401, "x", ref _ic2492[652])) * 0.8))))))).S(")").End())));
noteT_2408 = (noteT_2408 - ToNum(dt_2487));
if (((!(Truthy(hit_2488)) && ((tn_2490 < 0D) || SEqN(LV_2391, 0D))) && (noteT_2408 <= 0D))) {
V f_2499 = default;
V n_2500 = default;
noteT_2408 = 0.42;
f_2499 = GetIdx(friends_845, (noteN_2407 % ToNum(GetLen(friends_845))));
n_2500 = GetIdx(notes_2406, (noteN_2407 % 4D));
noteN_2407++;
Object_assign(n_2500, Lit(ref _sh[59], _ln[59], ((V)(ts_2489)), Add(Add(GetC(f_2499, "x", ref _ic2492[654]), (GetC(f_2499, "rdx", ref _ic2492[655]) is var _t2501 && Truthy(_t2501) ? _t2501 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2492[656]), "random", ref _mc2494[246])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2499, "y", ref _ic2492[657])) - (Truthy(GetC(f_2499, "in", ref _ic2492[658])) ? 100D : 140D))))));
}
InvokeC(notes_2406, "forEach", ref _mc2494[250], Fn((V _arrowThis2509, int _argc2502, V n_2508, V _a2505, V _a2506, V _a2507, V[] _rest2503) => {
MC[] _mc2513 = _mc;
IC[] _ic2511 = _ic;
double a_2510 = 0;
a_2510 = ((ts_2489 - ToNum(GetC(n_2508, "t0", ref _ic2511[659]))) / 1D);
if (Truthy(((((a_2510 < 0D) || (a_2510 > 1D)) ? V.True : V.False) is var _t2512 && Truthy(_t2512) ? _t2512 : hit_2488))) {
InvokeC(GetC(n_2508, "e", ref _ic2511[660]), "setAttribute", ref _mc2513[247], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2508, "e", ref _ic2511[661]), "setAttribute", ref _mc2513[248], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2510 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2508, "e", ref _ic2511[664]), "setAttribute", ref _mc2513[249], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2508, "x", ref _ic2511[662]), ((V)((8D * FdLibm.Sin((a_2510 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2508, "y", ref _ic2511[663])) - (40D * a_2510)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2409 = (splT_2409 - ToNum(dt_2487));
if ((!(Truthy(hit_2488)) && (splT_2409 <= 0D))) {
splT_2409 = (((tn_2490 > 0D) && SEqN(LV_2391, 2D)) ? 0.12 : 0.28);
Invoke(ctx_752, "burst", Add(GetC(GetIdx(pins_2397, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2492[665]), "random", ref _mc2494[251])) * ToNum(GetLen(pins_2397))))), "x", ref _ic2492[666]), ((V)((LtN(InvokeC(GV("Math", ref _ic2492[667]), "random", ref _mc2494[252]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1923 - 2D))), ((V)("drop")), ((V)((((tn_2490 > 0D) && SEqN(LV_2391, 2D)) ? 3D : 2D))), Lit(ref _sh[60], _ln[60], ((V)((((tn_2490 > 0D) && SEqN(LV_2391, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2403)) && Ge(t_2486, noticeAt_1950))) {
double d_2514 = 0;
s1_2403 = 1D;
d_2514 = ((ToNum(hitAt_1952) - ToNum(noticeAt_1950)) / 1000D);
if (SEqN(LV_2391, 0D)) {
Call(beep_868, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2514)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_868, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2391, 1D)) {
Call(beep_868, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2514)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_868, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_868, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_868, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2514)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2494[253], Fn((V _arrowThis2522, int _argc2515, V j_2521, V _a2518, V _a2519, V _a2520, V[] _rest2516) => {
Call(beep_868, V.Undef, ((V)((520D + (ToNum(j_2521) * 60D)))), ((V)((1150D + (ToNum(j_2521) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2521) * 0.11)))));
Call(beep_868, V.Undef, ((V)((560D + (ToNum(j_2521) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2521) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2491 = (Truthy(hit_2488) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2486) - ToNum(noticeAt_1950)) / (ToNum(hitAt_1952) - ToNum(noticeAt_1950))))), ((V)(0D)), ((V)(1D)))), 1.6));
Call(at_1958, V.Undef, shad_2394, ((V)(LX_1924)), ((V)((WY_1923 - 7D))), ((V)(((3D + (46D * fs_2491)) / 49D))), ((V)(((1D + (9D * fs_2491)) / 10D))));
InvokeC(shad_2394, "setAttribute", ref _mc2494[254], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2491)))));
InvokeC(friends_845, "forEach", ref _mc2494[261], Fn((V _arrowThis2531, int _argc2523, V fr_2529, V i_2530, V _a2527, V _a2528, V[] _rest2524) => {
MC[] _mc2546 = _mc;
IC[] _ic2535 = _ic;
V show_2532 = default;
V x_2533 = default;
double top_2534 = 0;
show_2532 = (((!(Truthy(hit_2488)) && (tn_2490 > 0.08)) && GtN(LV_2391, 0D)) ? V.True : V.False);
x_2533 = Add(Add(GetC(fr_2529, "x", ref _ic2535[668]), (GetC(fr_2529, "rdx", ref _ic2535[669]) is var _t2536 && Truthy(_t2536) ? _t2536 : ((V)(0D)))), (GetC(fr_2529, "rx", ref _ic2535[670]) is var _t2537 && Truthy(_t2537) ? _t2537 : ((V)(0D))));
top_2534 = (ToNum(GetC(fr_2529, "y", ref _ic2535[671])) - (Truthy(GetC(fr_2529, "in", ref _ic2535[672])) ? 112D : 150D));
if (Truthy(show_2532)) {
V a_2538 = default;
double sc_2539 = 0;
double jx_2540 = 0;
double P_2541 = 0;
double ph_2542 = 0;
double sx_2543 = 0;
double @out_2544 = 0;
a_2538 = Call(cl_18, V.Undef, ((V)(((tn_2490 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2539 = ((LtN(a_2538, 1D) ? (0.4 + (0.9 * H2545(ToNum(a_2538)))) : 1D) * (SEqN(LV_2391, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2489 * 30D))), i_2530))))) : 1D));
jx_2540 = (SEqN(LV_2391, 2D) ? (3D * FdLibm.Sin(((ts_2489 * 41D) + (ToNum(i_2530) * 2D)))) : 0D);
InvokeC(GetC(fr_2529, "mk", ref _ic2535[673]), "setAttribute", ref _mc2546[255], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2529, "mk", ref _ic2535[674]), "setAttribute", ref _mc2546[256], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2533, ((V)(jx_2540))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2534 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2489 * 6D))), i_2530)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2539)))).S(")").End())));
P_2541 = (SEqN(LV_2391, 2D) ? 0.42 : 0.9);
ph_2542 = (((ts_2489 + (ToNum(i_2530) * 0.31)) % P_2541) / P_2541);
sx_2543 = ((Truthy(GetC(fr_2529, "in", ref _ic2535[675])) ? 26D : 34D) * (NumTruthy((ToNum(i_2530) % 2D)) ? 1D : (-1D)));
@out_2544 = (SEqN(LV_2391, 2D) ? (26D * ph_2542) : (4D * ph_2542));
InvokeC(GetC(fr_2529, "sw", ref _ic2535[676]), "setAttribute", ref _mc2546[257], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2542 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2529, "sw", ref _ic2535[677]), "setAttribute", ref _mc2546[258], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2533, ((V)(sx_2543))), ((V)((Sign(sx_2543) * @out_2544)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2534 + 48D) + (SEqN(LV_2391, 2D) ? (((-10D) * FdLibm.Sin((ph_2542 * System.Math.PI))) + (18D * ph_2542)) : (16D * ph_2542))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2391, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2529, "mk", ref _ic2535[678]), "setAttribute", ref _mc2546[259], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2529, "sw", ref _ic2535[679]), "setAttribute", ref _mc2546[260], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2547, int _argc2548, V _a2550, V _a2551, V _a2552, V _a2553, V[] _rest2549) => {
MC[] _mc2565 = _mc;
if (_self2547.IsNullish) _self2547 = GlobalV;
committed_2404 = (true ? V.True : V.False);
InvokeC(friends_845, "forEach", ref _mc2565[263], Fn((V _arrowThis2561, int _argc2554, V fr_2560, V _a2557, V _a2558, V _a2559, V[] _rest2555) => {
MC[] _mc2564 = _mc;
IC[] _ic2562 = _ic;
if (!(Truthy(GetC(fr_2560, "in", ref _ic2562[680])))) {
OpSetC(fr_2560, "x", 0, (GetC(fr_2560, "rdx", ref _ic2562[681]) is var _t2563 && Truthy(_t2563) ? _t2563 : ((V)(0D))), ref _ic2562[682]);
}
SetC(fr_2560, "rdx", ((V)(0D)), ref _ic2562[683]);
InvokeC(GetC(fr_2560, "c", ref _ic2562[686]), "yaw", ref _mc2564[262], ((V)((Truthy(GetC(fr_2560, "in", ref _ic2562[685])) ? 0D : (LtN(GetC(fr_2560, "side", ref _ic2562[684]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2566, int _argc2567, V fr_2573, V i_2574, V t_2575, V dt_2576, V[] _rest2568) => {
MC[] _mc2607 = _mc;
IC[] _ic2597 = _ic;
V w_2577 = default;
double ts_2578 = 0;
double ph_2579 = 0;
V sd_2580 = default;
double tn_2581 = 0;
V nw_2582 = default;
V falling_2583 = default;
V meYn_2584 = default;
V lookX_2585 = default;
V lookY_2586 = default;
V up_2587 = default;
Tup bl_2588 = default;
V holds_2589 = default;
V catching_2590 = default;
V Ep_2591 = default;
V Er_2592 = default;
double dx_2593 = 0;
double dy_2594 = 0;
double rot_2595 = 0;
V E_2596 = default;
if (_self2566.IsNullish) _self2566 = GlobalV;
w_2577 = (LtN(k_1913, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2575) - (ToNum(hitAt_1952) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2575) - ToNum(hitAt_1952)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2577, 1D)) {
return V.Null;
}
ts_2578 = ((ToNum(t_2575) - ToNum(T0p_1949)) / 1000D);
ph_2579 = (ToNum(i_2574) * 1.7);
sd_2580 = GetC(fr_2573, "side", ref _ic2597[687]);
tn_2581 = ((ToNum(t_2575) - ToNum(noticeAt_1950)) / 1000D);
nw_2582 = Call(cl_18, V.Undef, ((V)((tn_2581 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2583 = (Ge(t_2575, fallAt_1951) ? V.True : V.False);
meYn_2584 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1923 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2575) - ToNum(fallAt_1951)) / (ToNum(hitAt_1952) - ToNum(fallAt_1951))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2585 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1954, V.Undef, t_2575)) - ToNum(GetC(fr_2573, "x", ref _ic2597[688]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1947 is var _t2598 && !Truthy(_t2598) ? _t2598 : (!(Truthy(falling_2583)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2586 = (Truthy(falling_2583) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2584) - (ToNum(GetC(fr_2573, "y", ref _ic2597[689])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2587 = (Truthy(BIG_1947) ? Call(UPL_1955, V.Undef, lookX_2585, lookY_2586) : V.Null);
bl_2588 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2401, "x", ref _ic2597[690])) - ToNum(GetC(fr_2573, "x", ref _ic2597[691]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2401, "y", ref _ic2597[692])) - (ToNum(GetC(fr_2573, "y", ref _ic2597[693])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2589 = ((SEqS(GetC(ball_2401, "st", ref _ic2597[694]), "held") && SEq(GetC(ball_2401, "by", ref _ic2597[695]), fr_2573)) ? V.True : V.False);
catching_2590 = (((SEqS(GetC(ball_2401, "st", ref _ic2597[696]), "fly") && SEq(GetC(ball_2401, "to", ref _ic2597[697]), fr_2573)) && ((ToNum(t_2575) - ToNum(GetC(ball_2401, "t0", ref _ic2597[698]))) > 480D)) ? V.True : V.False);
Ep_2591 = V.Undef;
Er_2592 = V.Undef;
dx_2593 = 0D;
dy_2594 = 0D;
rot_2595 = 0D;
if (Truthy(GetC(fr_2573, "in", ref _ic2597[699]))) {
Ep_2591 = Lit(ref _sh[61], _ln[61], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2578 * 9D) + ph_2579)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2578 * 9D) + ph_2579)))))), ((V)((5D * FdLibm.Sin(((ts_2578 * 5D) + ph_2579))))), ((V)((0.05 * FdLibm.Sin((ts_2578 * 9D))))), bl_2588.Get(0), bl_2588.Get(1));
} else {
V up_2599 = default;
double hp_2600 = 0;
up_2599 = (holds_2589 is var _t2601 && Truthy(_t2601) ? _t2601 : catching_2590);
hp_2600 = System.Math.Abs(FdLibm.Sin(((ts_2578 * 6D) + ph_2579)));
Ep_2591 = Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2600))), ((V)(((-0.04) * hp_2600))), ((V)((Truthy(up_2599) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2578 * 5D) + ph_2579))))))), ((V)((Truthy(up_2599) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2578 * 5D) + ph_2579))))))), bl_2588.Get(0), bl_2588.Get(1));
}
if (SEqN(LV_2391, 0D)) {
Er_2592 = Lit(ref _sh[63], _ln[63], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2585, lookY_2586, ((V)((Truthy(GetC(fr_2573, "in", ref _ic2597[700])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2573, "in", ref _ic2597[701])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2578 * 7D) + ph_2579))))))), ((V)((Truthy(holds_2589) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2578 * 13D) + ph_2579))))))), ((V)((Truthy(holds_2589) ? 172D : (Truthy(GetC(fr_2573, "in", ref _ic2597[702])) ? (165D - (22D * FdLibm.Sin(((ts_2578 * 13D) + ph_2579)))) : 118D)))));
} else {
if (SEqN(LV_2391, 1D)) {
double tr_2602 = 0;
tr_2602 = FdLibm.Sin(((ts_2578 * 46D) + ph_2579));
Er_2592 = Lit(ref _sh[64], _ln[64], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2585, lookY_2586, ((V)((Truthy(GetC(fr_2573, "in", ref _ic2597[703])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2602))), ((V)(((Truthy(GetC(fr_2573, "in", ref _ic2597[704])) ? 0D : (7D * ToNum(sd_2580))) + (1.5 * tr_2602)))));
if (Truthy(up_2587)) {
Object_assign(Er_2592, up_2587);
OpSetC(Er_2592, "htilt", 0, ((V)((3.5 * tr_2602))), ref _ic2597[705]);
}
if (!(Truthy(GetC(fr_2573, "in", ref _ic2597[706])))) {
dx_2593 = ((ToNum(sd_2580) * 20D) * H2545(ToNum(Call(cl_18, V.Undef, ((V)((tn_2581 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2594 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2581 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2603 = 0;
double jp_2604 = 0;
V go_2605 = default;
fa_2603 = FdLibm.Sin(((ts_2578 * 24D) + ph_2579));
jp_2604 = System.Math.Abs(FdLibm.Sin(((ts_2578 * 10.5) + ph_2579)));
go_2605 = Call(cl_18, V.Undef, ((V)((tn_2581 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2592 = Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2585, ((V)((0.3 * FdLibm.Sin(((ts_2578 * 7D) + ph_2579)))))), lookY_2586, ((V)((Truthy(GetC(fr_2573, "in", ref _ic2597[707])) ? 1D : 0D))), ((V)((165D + (50D * fa_2603)))), ((V)((165D - (50D * fa_2603)))), ((V)(((Truthy(GetC(fr_2573, "in", ref _ic2597[708])) ? 14D : 24D) * jp_2604))), ((V)(((jp_2604 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2604))))), ((V)((9D * FdLibm.Sin(((ts_2578 * 17D) + ph_2579))))), ((V)((16D * fa_2603))), ((V)(((-16D) * fa_2603))));
if (Truthy(up_2587)) {
Object_assign(Er_2592, up_2587, Lit(ref _sh[66], _ln[66], Add(lookX_2585, ((V)((0.12 * FdLibm.Sin(((ts_2578 * 7D) + ph_2579)))))), Add(GetC(up_2587, "htilt", ref _ic2597[709]), ((V)((4D * FdLibm.Sin(((ts_2578 * 17D) + ph_2579))))))));
}
rot_2595 = ((6D * FdLibm.Sin(((ts_2578 * 12D) + ph_2579))) * ToNum(go_2605));
if (!(Truthy(GetC(fr_2573, "in", ref _ic2597[710])))) {
double yt_2606 = 0;
dx_2593 = (ToNum(sd_2580) * ((26D * H2545(ToNum(go_2605))) + ((22D * FdLibm.Sin(((ts_2578 * 6.5) + ph_2579))) * ToNum(go_2605))));
yt_2606 = (((tn_2581 > 0.1) && !(Truthy(committed_2404))) ? (((FdLibm.Cos(((ts_2578 * 6.5) + ph_2579)) * ToNum(sd_2580)) > 0D) ? 55D : (-55D)) : (LtN(sd_2580, 0D) ? 22D : (-22D)));
OpSetC(fr_2573, "yw", 0, ((V)(((yt_2606 - ToNum(GetC(fr_2573, "yw", ref _ic2597[711]))) * (1D - FdLibm.Exp(((-ToNum(dt_2576)) * 10D)))))), ref _ic2597[712]);
InvokeC(GetC(fr_2573, "c", ref _ic2597[714]), "yaw", ref _mc2607[264], GetC(fr_2573, "yw", ref _ic2597[713]));
}
}
}
E_2596 = ((tn_2581 < 0D) ? Ep_2591 : Call(Fn((V _arrowThis2614, int _argc2608, V _a2610, V _a2611, V _a2612, V _a2613, V[] _rest2609) => {
V M_2615 = default;
M_2615 = NewObj(0).V;
{
foreach (V _k2616 in ForInKeys(Ep_2591)) {
V kk_2617 = default;
kk_2617 = _k2616;
SetK(M_2615, kk_2617, ((V)((ToNum(GetK(Ep_2591, kk_2617)) * (1D - ToNum(nw_2582))))));
}
}
{
foreach (V _k2618 in ForInKeys(Er_2592)) {
V kk_2619 = default;
kk_2619 = _k2618;
SetK(M_2615, kk_2619, Add((GetK(M_2615, kk_2619) is var _t2620 && Truthy(_t2620) ? _t2620 : ((V)(0D))), ((V)((ToNum(GetK(Er_2592, kk_2619)) * ToNum(nw_2582))))));
}
}
return M_2615;
return default;
}, 0, "", true), V.Undef));
dx_2593 = (dx_2593 * ToNum(nw_2582));
dy_2594 = (dy_2594 * ToNum(nw_2582));
rot_2595 = (rot_2595 * ToNum(nw_2582));
if (!(Truthy(committed_2404))) {
SetC(fr_2573, "rdx", ((V)(dx_2593)), ref _ic2597[715]);
} else {
dx_2593 = 0D;
}
return Lit(ref _sh[67], _ln[67], E_2596, ((V)(dx_2593)), ((V)(dy_2594)), ((V)(rot_2595)), w_2577);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_2051 = Fn((V _self2621, int _argc2622, V _a2624, V _a2625, V _a2626, V _a2627, V[] _rest2623) => {
MC[] _mc2736 = _mc;
IC[] _ic2735 = _ic;
V stg_2628 = default;
V hudEl_2629 = default;
V LS_2630 = default;
V FL_2631 = default;
V FS_2632 = default;
V LAUNCH_2633 = default;
V pinL_2634 = default;
V pinR_2635 = default;
Tup A_2636 = default;
V bubbles_2637 = default;
V bubble_2638 = default;
V fly_2639 = default;
V run_2640 = default;
if (_self2621.IsNullish) _self2621 = GlobalV;
bubble_2638 = Fn((V _self2641, int _argc2642, V x_2648, V y_2649, V txt_2650, V _a2647, V[] _rest2643) => {
MC[] _mc2655 = _mc;
IC[] _ic2654 = _ic;
V g_2651 = default;
double w_2652 = 0;
V b_2653 = default;
if (_self2641.IsNullish) _self2641 = GlobalV;
g_2651 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[68], _ln[68], ((V)(0D))), FS_2632);
w_2652 = (26D + (14D * ToNum(GetLen(txt_2650))));
SetC(g_2651, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2652) / 2D)).S("\" y=\"-46\" width=\"").N(w_2652).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2650).S("</text>").End())), ref _ic2654[716]);
b_2653 = Lit(ref _sh[69], _ln[69], g_2651, x_2648, y_2649, tNow_844);
PushC(bubbles_2637, ref _mc2655[265], b_2653);
Call(beep_868, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2637)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2637)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2653;
return default;
}, 3, "bubble", false);
fly_2639 = Fn((V _self2656, int _argc2657, V a_2663, V t_2664, V _a2661, V _a2662, V[] _rest2658) => {
MC[] _mc2675 = _mc;
IC[] _ic2674 = _ic;
double w_2665 = 0;
V c_2666 = default;
double EN_2667 = 0;
V kick_2668 = default;
V x_2669 = default;
V y_2670 = default;
V s_2671 = default;
double r_2672 = 0;
V E_2673 = default;
if (_self2656.IsNullish) _self2656 = GlobalV;
w_2665 = (((ToNum(t_2664) - ToNum(hitAt_1952)) / 1000D) - HSTOP_1966);
c_2666 = GetC(a_2663, "c", ref _ic2674[717]);
if ((w_2665 < U0_2001)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2663, "on", ref _ic2674[718])))) {
SetC(a_2663, "on", ((V)(1D)), ref _ic2674[719]);
InvokeC(FL_2631, "appendChild", ref _mc2675[266], GetC(c_2666, "host", ref _ic2674[720]));
InvokeC(c_2666, "hide", ref _mc2675[267], (false ? V.True : V.False));
InvokeC(c_2666, "yaw", ref _mc2675[268], ((V)(0D)));
InvokeC(c_2666, "depth", ref _mc2675[269], ((V)((LtN(GetC(a_2663, "sd", ref _ic2674[721]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1940, GetC(GetC(a_2663, "fr", ref _ic2674[722]), "ri", ref _ic2674[723])), "setAttribute", ref _mc2675[270], ((V)("opacity")), ((V)(0D)));
}
EN_2667 = (CD_2008 + 0.3);
kick_2668 = Lit(ref _sh[70], _ln[70], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2665 * 19D))), GetC(a_2663, "sd", ref _ic2674[724])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2665 * 19D))), GetC(a_2663, "sd", ref _ic2674[725])))))))));
x_2669 = V.Undef;
y_2670 = V.Undef;
s_2671 = V.Undef;
r_2672 = 0D;
E_2673 = V.Undef;
if ((w_2665 < F0_2002)) {
double p_2676 = 0;
double e_2677 = 0;
p_2676 = ((w_2665 - U0_2001) / (F0_2002 - U0_2001));
e_2677 = (1D - Pow((1D - p_2676), 1.6));
x_2669 = Add(GetC(a_2663, "x0", ref _ic2674[726]), ((V)(((ToNum(GetC(a_2663, "sd", ref _ic2674[727])) * 50D) * p_2676))));
y_2670 = Call(lerp_19, V.Undef, GetC(a_2663, "y0", ref _ic2674[728]), ((V)((-300D))), ((V)(e_2677)));
s_2671 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2676)));
r_2672 = ((ToNum(GetC(a_2663, "sd", ref _ic2674[729])) * 10D) * FdLibm.Sin((p_2676 * System.Math.PI)));
E_2673 = Object_assign(Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2665 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2665 * 16D))))))), kick_2668);
} else {
if ((w_2665 < F1_2003)) {
double p_2678 = 0;
p_2678 = ((w_2665 - F0_2002) / (F1_2003 - F0_2002));
x_2669 = Call(lerp_19, V.Undef, Add(GetC(a_2663, "x0", ref _ic2674[730]), ((V)((ToNum(GetC(a_2663, "sd", ref _ic2674[731])) * 50D)))), Add(GetC(a_2663, "xE", ref _ic2674[732]), ((V)((ToNum(GetC(a_2663, "sd", ref _ic2674[733])) * 10D)))), ((V)(p_2678)));
y_2670 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_756, ((V)(20D))), ((V)(Pow(p_2678, 1.25))));
s_2671 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2678, 1.4))));
r_2672 = (((-ToNum(GetC(a_2663, "sd", ref _ic2674[734]))) * 6D) * p_2678);
E_2673 = Object_assign(Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2668);
} else {
if ((w_2665 < CH_2007)) {
double d_2679 = 0;
double im_2680 = 0;
d_2679 = (w_2665 - F1_2003);
im_2680 = (FdLibm.Exp(((-d_2679) * 12D)) * FdLibm.Cos((d_2679 * 38D)));
x_2669 = Add(GetC(a_2663, "xE", ref _ic2674[735]), ((V)((ToNum(GetC(a_2663, "sd", ref _ic2674[736])) * 10D))));
y_2670 = Add(Add(H_756, ((V)(20D))), ((V)((10D * d_2679))));
s_2671 = ((V)((430D + (14D * im_2680))));
r_2672 = ((-ToNum(GetC(a_2663, "sd", ref _ic2674[737]))) * 6D);
E_2673 = Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)((0.26 + (0.12 * im_2680)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2665 < (CD_2008 + 0.1))) {
double p_2681 = 0;
p_2681 = ((w_2665 - CH_2007) / (CD_2008 - CH_2007));
x_2669 = Add(GetC(a_2663, "xE", ref _ic2674[738]), ((V)((ToNum(GetC(a_2663, "sd", ref _ic2674[739])) * 10D))));
y_2670 = Add(Add(H_756, ((V)(24D))), ((V)((ToNum(Add(H_756, ((V)(480D)))) * Pow(p_2681, 1.8)))));
s_2671 = ((V)(430D));
r_2672 = (ToNum(GetC(a_2663, "sd", ref _ic2674[740])) * ((-6D) + (14D * p_2681)));
E_2673 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)((0.24 - (0.1 * p_2681)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2681)))), ((V)((100D + (40D * p_2681)))));
} else {
if ((w_2665 < EN_2667)) {
InvokeC(c_2666, "hide", ref _mc2675[271], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2682 = 0;
V b_2683 = default;
V yE_2684 = default;
e_2682 = (w_2665 - EN_2667);
b_2683 = Call(cl_18, V.Undef, ((V)((e_2682 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2684 = Add(H_756, ((V)(46D)));
InvokeC(c_2666, "hide", ref _mc2675[272], (false ? V.True : V.False));
x_2669 = GetC(a_2663, "xE", ref _ic2674[741]);
s_2671 = ((V)(236D));
if (LtN(b_2683, 1D)) {
y_2670 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_756, ((V)(300D))), yE_2684, ((V)((1D - Pow((1D - ToNum(b_2683)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2683) * System.Math.PI))))));
E_2673 = Lit(ref _sh[75], _ln[75], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2683))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2685 = 0;
double hp_2686 = 0;
h_2685 = (e_2682 - 0.42);
hp_2686 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2685 * 7D))), GetC(a_2663, "sd", ref _ic2674[742])))));
y_2670 = ((V)((ToNum(yE_2684) - (16D * hp_2686))));
E_2673 = Lit(ref _sh[76], _ln[76], ((V)(Max(0D, (1D - (h_2685 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2686 < 0.2) ? 0.1 : ((-0.06) * hp_2686)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2685 * 12D))), GetC(a_2663, "sd", ref _ic2674[743])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2685 * 12D))), GetC(a_2663, "sd", ref _ic2674[744])))))))));
}
if ((!(Truthy(GetC(a_2663, "b", ref _ic2674[745]))) && Ge(((V)(e_2682)), GetC(a_2663, "sayAt", ref _ic2674[746])))) {
SetC(a_2663, "b", Call(bubble_2638, V.Undef, x_2669, ((V)(((ToNum(yE_2684) - (236D * 0.93)) - 8D))), GetC(a_2663, "say", ref _ic2674[747])), ref _ic2674[748]);
}
}
}
}
}
}
InvokeC(c_2666, "pose", ref _mc2675[273], E_2673);
InvokeC(c_2666, "rot", ref _mc2675[274], ((V)(r_2672)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2666, "set", ref _mc2675[275], x_2669, y_2670, s_2671);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2640 = Fn((V _self2687, int _argc2688, V fr_2694, V t_2695, V _a2692, V _a2693, V[] _rest2689) => {
MC[] _mc2714 = _mc;
IC[] _ic2713 = _ic;
double n_2696 = 0;
double w_2697 = 0;
V c_2698 = default;
V sd_2699 = default;
V i_2700 = default;
V X0_2701 = default;
V OUT_2702 = default;
double R1_2703 = 0;
double R2_2704 = 0;
double B0_2705 = 0;
double B1_2706 = 0;
double Y0_2707 = 0;
V legs_2708 = default;
V x_2709 = default;
V y_2710 = default;
V E_2711 = default;
V yaw_2712 = default;
if (_self2687.IsNullish) _self2687 = GlobalV;
n_2696 = ((ToNum(t_2695) - ToNum(noticeAt_1950)) / 1000D);
w_2697 = (((ToNum(t_2695) - ToNum(hitAt_1952)) / 1000D) - HSTOP_1966);
c_2698 = GetC(fr_2694, "c", ref _ic2713[749]);
sd_2699 = GetC(fr_2694, "side", ref _ic2713[750]);
i_2700 = InvokeC(friends_845, "indexOf", ref _mc2714[276], fr_2694);
if ((n_2696 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2694, "wetOn", ((V)(0D)), ref _ic2713[751]);
if ((!(Truthy(GetC(fr_2694, "yelp", ref _ic2713[752]))) && (n_2696 > 0.05))) {
SetC(fr_2694, "yelp", ((V)(1D)), ref _ic2713[753]);
Call(beep_868, V.Undef, ((V)((880D + (140D * ToNum(i_2700))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2700)))), ((V)("pop")));
}
if (SEq(GetC(fr_2694, "hx", ref _ic2713[754]), V.Undef)) {
SetC(fr_2694, "hx", Add(GetC(fr_2694, "x", ref _ic2713[755]), (GetC(fr_2694, "rdx", ref _ic2713[756]) is var _t2715 && Truthy(_t2715) ? _t2715 : ((V)(0D)))), ref _ic2713[757]);
}
X0_2701 = GetC(fr_2694, "hx", ref _ic2713[758]);
OUT_2702 = (LtN(sd_2699, 0D) ? ((V)((-90D))) : Add(W_755, ((V)(90D))));
R1_2703 = 0.5;
R2_2704 = 1.3;
B0_2705 = (CD_2008 + 0.15);
B1_2706 = (B0_2705 + 0.9);
Y0_2707 = (LtN(sd_2699, 0D) ? 22D : (-22D));
legs_2708 = Fn((V _arrowThis2724, int _argc2716, V q_2722, V f_2723, V _a2720, V _a2721, V[] _rest2717) => {
return Lit(ref _sh[77], _ln[77], ((V)((7D * FdLibm.Sin((ToNum(q_2722) * ToNum(f_2723)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2722) * ToNum(f_2723)))))));
}, 2, "", true);
x_2709 = X0_2701;
y_2710 = GetC(fr_2694, "y", ref _ic2713[759]);
E_2711 = V.Undef;
yaw_2712 = V.Undef;
if ((Ge(t_2695, hitAt_1952) && (w_2697 >= B0_2705))) {
InvokeC(c_2698, "hide", ref _mc2714[277], (false ? V.True : V.False));
if ((w_2697 < B1_2706)) {
double a_2725 = 0;
double q_2726 = 0;
a_2725 = ((w_2697 - B0_2705) / (B1_2706 - B0_2705));
q_2726 = (w_2697 - B0_2705);
x_2709 = Call(lerp_19, V.Undef, OUT_2702, X0_2701, ((V)((1D - Pow((1D - a_2725), 2D)))));
y_2710 = ((V)((ToNum(GetC(fr_2694, "y", ref _ic2713[760])) - (8D * System.Math.Abs(FdLibm.Sin((q_2726 * 14D)))))));
yaw_2712 = ((V)(((-ToNum(sd_2699)) * 60D)));
E_2711 = Object_assign(Lit(ref _sh[78], _ln[78], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2699)) * 8D)))), Call(legs_2708, V.Undef, ((V)(q_2726)), ((V)(28D))));
} else {
double q_2727 = 0;
q_2727 = (w_2697 - B1_2706);
yaw_2712 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2699)) * 60D))), ((V)(Y0_2707)), Call(cl_18, V.Undef, ((V)((q_2727 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2711 = NewObj(0).V;
Call(laugh_2046, V.Undef, fr_2694, ((V)(q_2727)), E_2711, i_2700);
if (!(Truthy(GetC(fr_2694, "said", ref _ic2713[761])))) {
SetC(fr_2694, "said", ((V)(1D)), ref _ic2713[762]);
Call(bubble_2638, V.Undef, X0_2701, ((V)((ToNum(GetC(fr_2694, "y", ref _ic2713[763])) - 150D))), ((V)((Truthy(i_2700) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2696 < R1_2703)) {
double a_2728 = 0;
V j_2729 = default;
a_2728 = (n_2696 / R1_2703);
j_2729 = Call(cl_18, V.Undef, ((V)((a_2728 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2710 = ((V)((ToNum(GetC(fr_2694, "y", ref _ic2713[764])) - (34D * FdLibm.Sin((ToNum(j_2729) * System.Math.PI))))));
yaw_2712 = Call(lerp_19, V.Undef, ((V)(Y0_2707)), ((V)((ToNum(sd_2699) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2728 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2711 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2729, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1955, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2696 < R2_2704)) {
double a_2730 = 0;
double q_2731 = 0;
a_2730 = ((n_2696 - R1_2703) / (R2_2704 - R1_2703));
q_2731 = (n_2696 - R1_2703);
x_2709 = Call(lerp_19, V.Undef, X0_2701, OUT_2702, ((V)(((a_2730 * a_2730) * (1.4 - (0.4 * a_2730))))));
y_2710 = ((V)((ToNum(GetC(fr_2694, "y", ref _ic2713[765])) - (9D * System.Math.Abs(FdLibm.Sin((q_2731 * 16D)))))));
yaw_2712 = ((V)((ToNum(sd_2699) * 70D)));
E_2711 = Object_assign(Lit(ref _sh[80], _ln[80], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2731 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2731 * 32D)))))), ((V)((ToNum(sd_2699) * 12D))), ((V)(((-ToNum(sd_2699)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2708, V.Undef, ((V)(q_2731)), ((V)(32D))));
} else {
InvokeC(c_2698, "hide", ref _mc2714[278], (true ? V.True : V.False));
if (Truthy(GetC(c_2698, "I", ref _ic2713[766]))) {
SetC(GetC(c_2698, "I", ref _ic2713[767]), "sqHold", (true ? V.True : V.False), ref _ic2713[768]);
}
SetC(fr_2694, "rx", ((V)(((ToNum(OUT_2702) - ToNum(GetC(fr_2694, "x", ref _ic2713[769]))) - ToNum((GetC(fr_2694, "rdx", ref _ic2713[770]) is var _t2732 && Truthy(_t2732) ? _t2732 : ((V)(0D))))))), ref _ic2713[771]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2698, "I", ref _ic2713[772]) is var _t2733 && !Truthy(_t2733) ? _t2733 : GetC(GetC(c_2698, "I", ref _ic2713[773]), "sqHold", ref _ic2713[774])))) {
SetC(GetC(c_2698, "I", ref _ic2713[775]), "sqHold", (false ? V.True : V.False), ref _ic2713[776]);
}
InvokeC(c_2698, "yaw", ref _mc2714[279], yaw_2712);
InvokeC(c_2698, "pose", ref _mc2714[280], E_2711);
InvokeC(c_2698, "rot", ref _mc2714[281], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2698, "set", ref _mc2714[282], x_2709, y_2710, GetC(fr_2694, "size", ref _ic2713[777]));
SetC(fr_2694, "dx", ((V)((ToNum(x_2709) - ToNum(GetC(fr_2694, "x", ref _ic2713[778]))))), ref _ic2713[779]);
SetC(fr_2694, "rx", ((V)(((ToNum(x_2709) - ToNum(GetC(fr_2694, "x", ref _ic2713[780]))) - ToNum((GetC(fr_2694, "rdx", ref _ic2713[781]) is var _t2734 && Truthy(_t2734) ? _t2734 : ((V)(0D))))))), ref _ic2713[782]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2628 = GetC(GetC(ctx_752, "crl", ref _ic2735[783]), "parentNode", ref _ic2735[784]);
hudEl_2629 = InvokeC(stg_2628, "querySelector", ref _mc2736[283], ((V)(".yg-hud")));
LS_2630 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2631 = InvokeC(GV("document", ref _ic2735[785]), "createElement", ref _mc2736[284], ((V)("div")));
SetC(FL_2631, "className", ((V)("yg-layer yg-crl")), ref _ic2735[786]);
SetC(GetC(FL_2631, "style", ref _ic2735[787]), "cssText", LS_2630, ref _ic2735[788]);
InvokeC(stg_2628, "insertBefore", ref _mc2736[285], FL_2631, hudEl_2629);
FS_2632 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[81], _ln[81], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_755).S(" ").V(H_756).End())), ((V)("none")), LS_2630));
InvokeC(stg_2628, "insertBefore", ref _mc2736[286], FS_2632, hudEl_2629);
LAUNCH_2633 = ((vr_1945 >= 100D) ? V.True : V.False);
pinL_2634 = InvokeC(friends_845, "find", ref _mc2736[287], Fn((V _arrowThis2744, int _argc2737, V f_2743, V _a2740, V _a2741, V _a2742, V[] _rest2738) => {
IC[] _ic2745 = _ic;
return (GetC(f_2743, "in", ref _ic2745[789]) is var _t2746 && !Truthy(_t2746) ? _t2746 : (LtN(GetC(f_2743, "side", ref _ic2745[790]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2635 = InvokeC(friends_845, "find", ref _mc2736[288], Fn((V _arrowThis2754, int _argc2747, V f_2753, V _a2750, V _a2751, V _a2752, V[] _rest2748) => {
IC[] _ic2755 = _ic;
return (GetC(f_2753, "in", ref _ic2755[791]) is var _t2756 && !Truthy(_t2756) ? _t2756 : (GtN(GetC(f_2753, "side", ref _ic2755[792]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2636 = new Tup(Lit(ref _sh[82], _ln[82], GetC(pinL_2634, "c", ref _ic2735[793]), pinL_2634, GetC(pinL_2634, "x", ref _ic2735[794]), GetC(pinL_2634, "y", ref _ic2735[795]), ((V)((ToNum(W_755) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[83], _ln[83], GetC(pinR_2635, "c", ref _ic2735[796]), pinR_2635, GetC(pinR_2635, "x", ref _ic2735[797]), GetC(pinR_2635, "y", ref _ic2735[798]), ((V)((ToNum(W_755) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2637 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2765, int _argc2757, V fr_2763, V t_2764, V _a2761, V _a2762, V[] _rest2758) => {
IC[] _ic2766 = _ic;
return (LAUNCH_2633 is var _t2767 && !Truthy(_t2767) ? _t2767 : (SEq(fr_2763, pinL_2634) ? Call(fly_2639, V.Undef, A_2636.Get(0), t_2764) : (SEq(fr_2763, pinR_2635) ? Call(fly_2639, V.Undef, A_2636.Get(1), t_2764) : (!(Truthy(GetC(fr_2763, "in", ref _ic2766[799]))) ? Call(run_2640, V.Undef, fr_2763, t_2764) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2768, int _argc2769, V _a2771, V _a2772, V _a2773, V _a2774, V[] _rest2770) => {
IC[] _ic2775 = _ic;
if (_self2768.IsNullish) _self2768 = GlobalV;
if (Truthy(LAUNCH_2633)) {
SetC(pinL_2634, "knock", ((V)(0D)), ref _ic2775[800]);
SetC(pinR_2635, "knock", ((V)(0D)), ref _ic2775[801]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2785, int _argc2776, V x_2782, V y_2783, V txt_2784, V _a2781, V[] _rest2777) => {
return Call(bubble_2638, V.Undef, x_2782, y_2783, txt_2784);
}, 3, "say", true)).Put("frame", Fn((V _self2786, int _argc2787, V t_2793, V dt_2794, V _a2791, V _a2792, V[] _rest2788) => {
MC[] _mc2810 = _mc;
IC[] _ic2795 = _ic;
if (_self2786.IsNullish) _self2786 = GlobalV;
SetC(GetC(FL_2631, "style", ref _ic2795[807]), "transform", SetC(GetC(FS_2632, "style", ref _ic2795[805]), "transform", GetC(GetC(GetC(ctx_752, "crl", ref _ic2795[802]), "style", ref _ic2795[803]), "transform", ref _ic2795[804]), ref _ic2795[806]), ref _ic2795[808]);
InvokeC(bubbles_2637, "forEach", ref _mc2810[291], Fn((V _arrowThis2804, int _argc2796, V b_2802, V j_2803, V _a2800, V _a2801, V[] _rest2797) => {
MC[] _mc2809 = _mc;
IC[] _ic2808 = _ic;
double a_2805 = 0;
V p_2806 = default;
double sc_2807 = 0;
a_2805 = ((ToNum(t_2793) - ToNum(GetC(b_2802, "t0", ref _ic2808[809]))) / 1000D);
p_2806 = Call(cl_18, V.Undef, ((V)((a_2805 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2807 = (LtN(p_2806, 1D) ? ((0.3 + (0.7 * ToNum(p_2806))) + (0.25 * FdLibm.Sin((ToNum(p_2806) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2802, "g", ref _ic2808[810]), "setAttribute", ref _mc2809[289], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2805 / 0.08))))));
InvokeC(GetC(b_2802, "g", ref _ic2808[813]), "setAttribute", ref _mc2809[290], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2802, "x", ref _ic2808[811]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2802, "y", ref _ic2808[812])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2805 * 4D))), j_2803))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2807)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_2052 = Fn((V _self2811, int _argc2812, V t_2818, V _a2815, V _a2816, V _a2817, V[] _rest2813) => {
MC[] _mc2819 = _mc;
IC[] _ic2820 = _ic;
if (_self2811.IsNullish) _self2811 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2819[292]);
if (GtN(k_1913, 0.5)) {
Call(GV("setTimeout", ref _ic2820[816]), V.Undef, GetC(SFX_21, "splash", ref _ic2820[815]), ((V)(120D)));
}
if (GtN(k_1913, 0.85)) {
Call(GV("setTimeout", ref _ic2820[819]), V.Undef, GetC(SFX_21, "splash", ref _ic2820[818]), ((V)(260D)));
}
SetC(st_850, "shake", ((V)((3D + (26D * ToNum(k_1913))))), ref _ic2820[820]);
Invoke(ctx_752, "burst", ((V)(LX_1924)), ((V)((WY_1923 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1913)))))), Lit(ref _sh[84], _ln[84], ((V)((200D + (520D * ToNum(k_1913))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1913))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1913)))))));
Invoke(ctx_752, "burst", ((V)(LX_1924)), ((V)(WY_1923)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1913)))))), Lit(ref _sh[85], _ln[85], ((V)((100D + (150D * ToNum(k_1913))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_845, "forEach", ref _mc2819[295], Fn((V _arrowThis2829, int _argc2821, V fr_2827, V i_2828, V _a2825, V _a2826, V[] _rest2822) => {
IC[] _ic2834 = _ic;
double tx_2830 = 0;
double ty_2831 = 0;
V reach_2832 = default;
double T_2833 = 0;
tx_2830 = (ToNum(GetC(fr_2827, "x", ref _ic2834[821])) - LX_1924);
ty_2831 = ((ToNum(GetC(fr_2827, "y", ref _ic2834[822])) - 60D) - WY_1923);
reach_2832 = (Truthy(GetC(fr_2827, "in", ref _ic2834[823])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1913) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2833 = (0.42 + (System.Math.Abs(tx_2830) / 1400D));
if ((GtN(reach_2832, 0D) && (CV_1971 < 1D))) {
{
double j_2835 = 0;
double n_2836 = 0;
j_2835 = 0D;
n_2836 = Round((5D + (16D * ToNum(reach_2832))));
while (true) {
if (!((j_2835 < n_2836))) break;
double Tj_2838 = 0;
double ex_2839 = 0;
double ey_2840 = 0;
double vx_2841 = 0;
double vy_2842 = 0;
Tj_2838 = (T_2833 * (0.92 + (ToNum(Call(Rq_1977, V.Undef)) * 0.16)));
ex_2839 = (tx_2830 + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 50D));
ey_2840 = (ty_2831 + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 50D));
vx_2841 = (ex_2839 / Tj_2838);
vy_2842 = ((ey_2840 - (((0.5 * 900D) * Tj_2838) * Tj_2838)) / Tj_2838);
Call(spawn_1987, V.Undef, ((V)((LX_1924 + (Sign(tx_2830) * 14D)))), ((V)((WY_1923 - 8D))), ((V)(vx_2841)), ((V)(vy_2842)), ((V)((3D + (ToNum(Call(Rq_1977, V.Undef)) * (2D + (4D * ToNum(k_1913))))))), ((V)(((WY_1923 + ey_2840) + 4D))), ((V)(1D)));
j_2835++;
}
}
}
SetC(fr_2827, "hitAt", Add(Add(t_2818, ((V)((HSTOP_1966 * 1000D)))), ((V)((Truthy(GetC(fr_2827, "in", ref _ic2834[824])) ? 120D : ((CV_1971 >= 1D) ? ((CR1_2005 - 0.06) * 1000D) : (T_2833 * 1000D)))))), ref _ic2834[825]);
SetC(fr_2827, "knock", ((Truthy(GetC(fr_2827, "in", ref _ic2834[826])) ? GeN(k_1913, 0.5) : GeN(k_1913, 0.7)) ? V.True : V.False), ref _ic2834[827]);
SetC(fr_2827, "wetOn", (GetC(fr_2827, "in", ref _ic2834[828]) is var _t2843 && Truthy(_t2843) ? _t2843 : (GeN(k_1913, 0.3) ? V.True : V.False)), ref _ic2834[829]);
Call(GV("setTimeout", ref _ic2834[838]), V.Undef, Fn((V _arrowThis2861, int _argc2855, V _a2857, V _a2858, V _a2859, V _a2860, V[] _rest2856) => {
MC[] _mc2865 = _mc;
IC[] _ic2862 = _ic;
if (Truthy(((GetC(fr_2827, "wetOn", ref _ic2862[834]) is var _t2863 && !Truthy(_t2863) ? _t2863 : GetC(fr_2827, "knock", ref _ic2862[835])) is var _t2864 && !Truthy(_t2864) ? _t2864 : (!(Truthy(GetC(fr_2827, "in", ref _ic2862[836]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2865[294]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2827, "hitAt", ref _ic2834[837])) - ToNum(t_2818))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2820[843]), V.Undef, Fn((V _arrowThis2881, int _argc2875, V _a2877, V _a2878, V _a2879, V _a2880, V[] _rest2876) => {
MC[] _mc2883 = _mc;
IC[] _ic2882 = _ic;
Invoke(ctx_752, "toast", tr_1915.Get(1), ((V)((ToNum(W_755) / 2D))), ((V)(70D)), tr_1915.Get(2), (true ? V.True : V.False));
Invoke(ctx_752, "add", ((V)(pts_1916)), ((V)((ToNum(W_755) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((pts_1916 * ToNum(GetC(GetC(ctx_752, "G", ref _ic2882[841]), "coinK", ref _ic2882[842])))))).S(" coins").End())), tr_1915.Get(2));
if (GtN(k_1913, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2883[297]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1913 = SetC(st_850, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_850, "lipV", ref _ic2884[844])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2884[845]);
v_1914 = GetC(st_850, "lipV", ref _ic2884[846]);
tr_1915 = CallT(tierOf_66, V.Undef, v_1914);
pts_1916 = (Round(ToNum(v_1914)) * 10D);
PX_1917 = 390D;
PY_1918 = 244D;
RX_1919 = 186D;
RY_1920 = 44D;
TB_1921 = 19D;
IR_1922 = 24D;
WY_1923 = (PY_1918 + 9D);
LX_1924 = 370D;
ell_1925 = Fn((V _arrowThis2896, int _argc2885, V cx_2891, V cy_2892, V rx_2893, V ry_2894, V[] _rest2886) => {
V a_2895 = default;
a_2895 = (_argc2885 > 4 ? _rest2886[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2891)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2892)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2893)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2894)).S("\" ").V(a_2895).S("/>").End()));
}, 5, "", true);
b_1926 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1926.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2911[298], Fn((V _arrowThis2910, int _argc2897, V _a2899, V _a2900, V _a2901, V _a2902, V[] _rest2898) => {
V x_2905 = default;
V y_2907 = default;
V s_2909 = default;
{ V _t2903 = ListOf(_a2899);
{ V _t2904 = GetIdx(_t2903, 0D);
x_2905 = _t2904; }
{ V _t2906 = GetIdx(_t2903, 1D);
y_2907 = _t2906; }
{ V _t2908 = GetIdx(_t2903, 2D);
s_2909 = _t2908; }
}
b_1926.S("<g transform=\"translate(").V(x_2905).S(" ").V(y_2907).S(") scale(").V(s_2909).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2911[299], Fn((V _arrowThis2923, int _argc2912, V _a2914, V _a2915, V _a2916, V _a2917, V[] _rest2913) => {
V x_2920 = default;
V s_2922 = default;
{ V _t2918 = ListOf(_a2914);
{ V _t2919 = GetIdx(_t2918, 0D);
x_2920 = _t2919; }
{ V _t2921 = GetIdx(_t2918, 1D);
s_2922 = _t2921; }
}
b_1926.S("<g transform=\"translate(").V(x_2920).S(" 196) scale(").V(s_2922).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1926.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2924 = 0;
x_2924 = (-10D);
while (true) {
if (!(Lt(((V)(x_2924)), Add(W_755, ((V)(20D)))))) break;
b_1926.S("<path d=\"M").N(x_2924).S(" 210V164L").N((x_2924 + 7D)).S(" 156L").N((x_2924 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2924 = (x_2924 + 20D);
}
}
b_1926.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_755, ((V)(40D)))).S("\" height=\"").N((ToNum(H_756) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2926 = 0;
i_2926 = 0D;
while (true) {
if (!((i_2926 < 9D))) break;
b_1926.S("<path d=\"M").N(((i_2926 * 100D) - 60D)).S(" ").V(Add(H_756, ((V)(10D)))).S("L").N(((i_2926 * 100D) + 10D)).S(" 206H").N(((i_2926 * 100D) + 50D)).S("L").N(((i_2926 * 100D) - 10D)).S(" ").V(Add(H_756, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2926++;
}
}
R_1927 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2928 = 0;
i_2928 = 0D;
while (true) {
if (!((i_2928 < 70D))) break;
double x_2930 = 0;
double y_2931 = 0;
double q_2932 = 0;
x_2930 = (ToNum(Call(R_1927, V.Undef)) * ToNum(W_755));
y_2931 = (212D + (ToNum(Call(R_1927, V.Undef)) * (ToNum(H_756) - 212D)));
q_2932 = (0.7 + ((y_2931 - 206D) / 150D));
b_1926.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2930 - (3D * q_2932)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2931)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2932))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2932))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2932))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2932))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2932))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2932))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2932))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2932))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2928++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2911[300], Fn((V _arrowThis2945, int _argc2933, V _a2935, V i_2939, V _a2937, V _a2938, V[] _rest2934) => {
V x_2942 = default;
V y_2944 = default;
{ V _t2940 = ListOf(_a2935);
{ V _t2941 = GetIdx(_t2940, 0D);
x_2942 = _t2941; }
{ V _t2943 = GetIdx(_t2940, 1D);
y_2944 = _t2943; }
}
{
double j_2946 = 0;
j_2946 = 0D;
while (true) {
if (!((j_2946 < 6D))) break;
double fx_2948 = 0;
double fy_2949 = 0;
fx_2948 = (ToNum(Add(x_2942, ((V)((j_2946 * 9D))))) - 22D);
fy_2949 = ((ToNum(y_2944) - 6D) - ((j_2946 % 2D) * 5D));
b_1926.S("<path d=\"M").N(fx_2948).S(" ").V(Add(y_2944, ((V)(2D)))).S("V").N(fy_2949).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2948).S("\" cy=\"").N(fy_2949).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2939, ((V)(j_2946)))) % 5D))).S("\"/>");
j_2946++;
}
}
return default;
}, 2, "", true));
b_1926.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1926.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1926.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1926.S("<g id=\"ygpFlood\"></g>");
b_1926.V(Call(ell_1925, V.Undef, ((V)((PX_1917 + 6D))), ((V)(((PY_1918 + (3D * TB_1921)) + 6D))), ((V)((RX_1919 + 18D))), ((V)((RY_1920 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1926.S("<path d=\"M").N((PX_1917 - RX_1919)).S(" ").N(PY_1918).S("A").N(RX_1919).S(" ").N(RY_1920).S(" 0 1 1 ").N((PX_1917 + RX_1919)).S(" ").N(PY_1918).S("A").N(RX_1919).S(" ").N(RY_1920).S(" 0 1 1 ").N((PX_1917 - RX_1919)).S(" ").N(PY_1918).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1925, V.Undef, ((V)(PX_1917)), ((V)((PY_1918 - 3D))), ((V)((RX_1919 - 9D))), ((V)((RY_1920 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1926.V(Call(ell_1925, V.Undef, ((V)(PX_1917)), ((V)((PY_1918 + 2D))), ((V)((RX_1919 - IR_1922))), ((V)((RY_1920 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1928 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1928, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1925, V.Undef, ((V)(PX_1917)), ((V)(WY_1923)), ((V)(((RX_1919 - IR_1922) - 3D))), ((V)((RY_1920 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2911[301], Fn((V _arrowThis2962, int _argc2950, V _a2952, V i_2956, V _a2954, V _a2955, V[] _rest2951) => {
V x_2959 = default;
V y_2961 = default;
{ V _t2957 = ListOf(_a2952);
{ V _t2958 = GetIdx(_t2957, 0D);
x_2959 = _t2958; }
{ V _t2960 = GetIdx(_t2957, 1D);
y_2961 = _t2960; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1917)), x_2959)) - 16D)).S(" ").V(Add(((V)(WY_1923)), y_2961)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2956) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2911[302], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1917 + 60D)).S(" ").N((WY_1923 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1917 - 90D)).S(" ").N((WY_1923 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2884[847]);
duck_1929 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1930 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1931 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1917 - 112D)).S(" ").N((WY_1923 + 2D)).S(")").End()))));
ballG_1932 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1917 + 122D)).S(" ").N((WY_1923 + 2D)).S(")").End()))));
SetC(duckG_1931, "innerHTML", duck_1929, ref _ic2884[848]);
SetC(ballG_1932, "innerHTML", ballS_1930, ref _ic2884[849]);
SetC(scB_772, "innerHTML", ((V)(b_1926.Str)), ref _ic2884[850]);
waterW_1933 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[88], _ln[88], ((V)("url(#ygpOp)"))));
{
V oc_2963 = default;
oc_2963 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[89], _ln[89], ((V)("ygpOp"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scB_772));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(PX_1917)), ((V)((PY_1918 + 2D))), ((V)((RX_1919 - IR_1922))), ((V)((RY_1920 - 7D)))), oc_2963);
InvokeC(scB_772, "appendChild", ref _mc2911[303], waterW_1933);
InvokeC(waterW_1933, "appendChild", ref _mc2911[304], water_1928);
}
flood_1934 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[91], _ln[91], ((V)(440D)), ((V)(64D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_772, "querySelector", ref _mc2911[305], ((V)("#ygpFlood"))));
YW_1935 = (WY_1923 + 2D);
splG_1936 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
wc_1937 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[92], _ln[92], ((V)("ygpWc"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scF_780));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[93], _ln[93], ((V)((-20D))), ((V)(YW_1935)), Add(W_755, ((V)(40D))), H_756), wc_1937);
waterF_1938 = InvokeC(water_1928, "cloneNode", ref _mc2911[306], (true ? V.True : V.False));
InvokeC(waterF_1938, "setAttribute", ref _mc2911[307], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_780, "appendChild", ref _mc2911[308], waterF_1938);
ringG_1939 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
rings_1940 = InvokeC(Arr(((V)(LX_1924)), ((V)(506D)), ((V)(274D))), "map", ref _mc2911[309], Fn((V _arrowThis2971, int _argc2964, V x_2970, V _a2967, V _a2968, V _a2969, V[] _rest2965) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[94], _ln[94], x_2970, ((V)((YW_1935 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1939);
}, 1, "", true));
InvokeC(scF_780, "appendChild", ref _mc2911[310], duckG_1931);
InvokeC(scF_780, "appendChild", ref _mc2911[311], ballG_1932);
front_1941 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
spillG_1942 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
f_1943 = new JsStrBuf("");
f_1943.S("<path d=\"M").N((PX_1917 - RX_1919)).S(" ").N(PY_1918).S("A").N(RX_1919).S(" ").N(RY_1920).S(" 0 0 0 ").N((PX_1917 + RX_1919)).S(" ").N(PY_1918).S("L").N(((PX_1917 + RX_1919) - IR_1922)).S(" ").N((PY_1918 + 2D)).S("A").N((RX_1919 - IR_1922)).S(" ").N((RY_1920 - 7D)).S(" 0 0 1 ").N(((PX_1917 - RX_1919) + IR_1922)).S(" ").N((PY_1918 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1943.S("<path d=\"M").N(((PX_1917 - RX_1919) + 8D)).S(" ").N((PY_1918 + 6D)).S("A").N((RX_1919 - 8D)).S(" ").N((RY_1920 - 2D)).S(" 0 0 0 ").N(((PX_1917 + RX_1919) - 8D)).S(" ").N((PY_1918 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2911[312], Fn((V _arrowThis2983, int _argc2972, V _a2974, V _a2975, V _a2976, V _a2977, V[] _rest2973) => {
double yt_2984 = 0;
double yb_2985 = 0;
V c_2980 = default;
V j_2982 = default;
{ V _t2978 = ListOf(_a2974);
{ V _t2979 = GetIdx(_t2978, 0D);
c_2980 = _t2979; }
{ V _t2981 = GetIdx(_t2978, 1D);
j_2982 = _t2981; }
}
yt_2984 = ((PY_1918 + 4D) + (ToNum(j_2982) * TB_1921));
yb_2985 = (yt_2984 + TB_1921);
f_1943.S("<path d=\"M").N((PX_1917 - RX_1919)).S(" ").N(yt_2984).S("A").N(RX_1919).S(" ").N(RY_1920).S(" 0 0 0 ").N((PX_1917 + RX_1919)).S(" ").N(yt_2984).S("L").N((PX_1917 + RX_1919)).S(" ").N(yb_2985).S("A").N(RX_1919).S(" ").N(RY_1920).S(" 0 0 1 ").N((PX_1917 - RX_1919)).S(" ").N(yb_2985).S("Z\" fill=\"").V(c_2980).S("\" stroke=\"").S((SEqN(j_2982, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1917 - RX_1919)).S("\" cy=\"").N((yt_2984 + (TB_1921 / 2D))).S("\" r=\"").N((TB_1921 / 2D)).S("\" fill=\"").V(c_2980).S("\"/><circle cx=\"").N((PX_1917 + RX_1919)).S("\" cy=\"").N((yt_2984 + (TB_1921 / 2D))).S("\" r=\"").N((TB_1921 / 2D)).S("\" fill=\"").V(c_2980).S("\"/>").S("<path d=\"M").N(((PX_1917 - RX_1919) + 12D)).S(" ").N((yt_2984 + 5D)).S("A").N((RX_1919 - 12D)).S(" ").N(RY_1920).S(" 0 0 0 ").N(((PX_1917 + RX_1919) - 12D)).S(" ").N((yt_2984 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2982, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2911[313], Fn((V _arrowThis2994, int _argc2986, V u_2992, V i_2993, V _a2990, V _a2991, V[] _rest2987) => {
double x_2995 = 0;
double y_2996 = 0;
double sc_2997 = 0;
x_2995 = (PX_1917 + ((ToNum(u_2992) * RX_1919) * 0.92));
y_2996 = (((PY_1918 + 4D) + (TB_1921 * 1.5)) + ((RY_1920 * System.Math.Sqrt((1D - ((ToNum(u_2992) * ToNum(u_2992)) * 0.85)))) * 0.98));
sc_2997 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2992) * ToNum(u_2992)) * 0.7))));
f_1943.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2995)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2996)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2997)))).S(")\">").S((NumTruthy((ToNum(i_2993) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1943.S("<circle cx=\"").N((PX_1917 + (RX_1919 * 0.7))).S("\" cy=\"").N((((PY_1918 + 4D) + (TB_1921 * 0.5)) + (RY_1920 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1941, "innerHTML", ((V)(f_1943.Str)), ref _ic2884[851]);
spots_1944 = Arr(Lit(ref _sh[95], _ln[95], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[96], _ln[96], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[97], _ln[97], ((V)(506D)), ((V)((WY_1923 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[98], _ln[98], ((V)(274D)), ((V)((WY_1923 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_845, "forEach", ref _mc2911[314], Fn((V _arrowThis3006, int _argc2998, V fr_3004, V i_3005, V _a3002, V _a3003, V[] _rest2999) => {
return Object_assign(fr_3004, GetK(spots_1944, i_3005), Lit(ref _sh[99], _ln[99], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
Call(pace_855, V.Undef, ((V)(3D)), ((V)(2D)));
InvokeC(friends_845, "forEach", ref _mc2911[320], Fn((V _arrowThis3014, int _argc3007, V fr_3013, V _a3010, V _a3011, V _a3012, V[] _rest3008) => {
MC[] _mc3016 = _mc;
IC[] _ic3015 = _ic;
InvokeC(GetC(fr_3013, "c", ref _ic3015[852]), "hide", ref _mc3016[315], (false ? V.True : V.False));
InvokeC(GetC(fr_3013, "c", ref _ic3015[855]), "yaw", ref _mc3016[316], ((V)((Truthy(GetC(fr_3013, "in", ref _ic3015[854])) ? 0D : (LtN(GetC(fr_3013, "side", ref _ic3015[853]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_3013, "c", ref _ic3015[859]), "set", ref _mc3016[317], GetC(fr_3013, "x", ref _ic3015[856]), GetC(fr_3013, "y", ref _ic3015[857]), GetC(fr_3013, "size", ref _ic3015[858]));
InvokeC(GetC(fr_3013, "c", ref _ic3015[860]), "depth", ref _mc3016[318], ((V)(0D)));
InvokeC(GetC(fr_3013, "c", ref _ic3015[861]), "play", ref _mc3016[319], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_838, "yaw", ref _mc2911[321], ((V)(0D)));
InvokeC(me_838, "rot", ref _mc2911[322], ((V)(0D)));
InvokeC(me_838, "depth", ref _mc2911[323], ((V)(0D)));
InvokeC(me_838, "hide", ref _mc2911[324], (false ? V.True : V.False));
InvokeC(me_838, "play", ref _mc2911[325], ((V)("idle")));
InvokeC(GetI(rings_1940, 1), "setAttribute", ref _mc2911[326], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1940, 2), "setAttribute", ref _mc2911[327], ((V)("opacity")), ((V)(0.85)));
vr_1945 = Round(ToNum(v_1914));
LV_1946 = ((vr_1945 >= 100D) ? 2D : ((vr_1945 >= 80D) ? 1D : 0D));
BIG_1947 = ((vr_1945 >= 90D) ? V.True : V.False);
PLAY_1948 = 1300D;
T0p_1949 = tNow_844;
noticeAt_1950 = Add(T0p_1949, ((V)(PLAY_1948)));
fallAt_1951 = Add(noticeAt_1950, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1946));
hitAt_1952 = Add(fallAt_1951, ((V)(560D)));
FX0_1953 = (Truthy(BIG_1947) ? (LX_1924 - 330D) : LX_1924);
meXA_1954 = Fn((V _arrowThis3024, int _argc3017, V t_3023, V _a3020, V _a3021, V _a3022, V[] _rest3018) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1953)), ((V)(LX_1924)), Call(cl_18, V.Undef, ((V)(((ToNum(t_3023) - ToNum(fallAt_1951)) / (ToNum(hitAt_1952) - ToNum(fallAt_1951))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1955 = Fn((V _arrowThis3033, int _argc3025, V lx_3031, V ly_3032, V _a3029, V _a3030, V[] _rest3026) => {
return Lit(ref _sh[100], _ln[100], lx_3031, ly_3032, ((V)((0.45 * ToNum(lx_3031)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_3032)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_3032)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1956 = Lit(ref _sh[101], _ln[101], Arr(), Arr(), Arr(), Arr());
r4_1957 = Fn((V _arrowThis3041, int _argc3034, V x_3040, V _a3037, V _a3038, V _a3039, V[] _rest3035) => {
return ((V)((Round((ToNum(x_3040) * 10000D)) / 10000D)));
}, 1, "", true);
at_1958 = Fn((V _arrowThis3053, int _argc3042, V e_3048, V x_3049, V y_3050, V sx_3051, V[] _rest3043) => {
MC[] _mc3055 = _mc;
V sy_3052 = default;
sy_3052 = (_argc3042 > 4 ? _rest3043[0] : V.Undef);
return InvokeC(e_3048, "setAttribute", ref _mc3055[328], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, x_3049)).S(" ").V(Call(r2_20, V.Undef, y_3050)).S(") scale(").N(H3054(ToNum(sx_3051))).S(" ").N(H3054(ToNum(sy_3052))).S(")").End())));
}, 5, "", true);
pre_1959 = Call(preScene_2050, V.Undef, ((V)(LV_1946)));
BIGs_1960 = (Truthy(BIG_1947) ? Call(bigScene_2051, V.Undef) : V.Null);
hit_1961 = (false ? V.True : V.False);
WO_1962 = ((V)("#1a5fb0"));
WB_1963 = ((V)("#46aef0"));
WL_1964 = ((V)("#a6e3ff"));
km_1965 = Min(ToNum(k_1913), 1.1);
HSTOP_1966 = (0.06 + (0.06 * km_1965));
H1_1967 = (26D + (130D * km_1965));
R1_1968 = (30D + (92D * Min(ToNum(k_1913), 1.05)));
H2_1969 = (LtN(k_1913, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1913), 1.15))));
WC_1970 = (20D + (34D * km_1965));
CV_1971 = ((Round(ToNum(v_1914)) >= 90D) ? 1D : 0D);
LENS_1972 = (((CV_1971 <= 0D) && (Round(ToNum(v_1914)) >= 80D)) ? V.True : V.False);
T2_1973 = 0.16;
HOLD_1974 = (((T2_1973 + 0.42) + 0.16) + ((CV_1971 >= 1D) ? (0.78 + (0.08 * km_1965)) : ((CV_1971 > 0D) ? 0.25 : 0D)));
T3_1975 = (HOLD_1974 + ((CV_1971 >= 1D) ? 0.22 : 0.3));
POP_1976 = (((H2_1969 > 0D) ? (T3_1975 + 0.52) : 0.45) + HSTOP_1966);
Rq_1977 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1978 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1936);
jetG_1979 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1936);
dropG_1980 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
foam_1981 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[102], _ln[102], ((V)("#ffffff")), WL_1964, ((V)(1.5)), ((V)(0D))), ringL_1978);
foamPatch_1982 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[103], _ln[103], ((V)(100D)), ((V)(21D)), ((V)("#ffffff")), ((V)(0D))), ringL_1978);
{
JsStrBuf d_3056 = null;
d_3056 = JsStrBuf.Local("");
{
double i_3057 = 0;
i_3057 = 0D;
while (true) {
if (!((i_3057 < 16D))) break;
double a_3059 = 0;
double r_3060 = 0;
a_3059 = ((i_3057 / 16D) * ToNum(TAU_22));
r_3060 = (NumTruthy((i_3057 % 2D)) ? 0.62 : 1D);
d_3056.S((NumTruthy(i_3057) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_3059) * r_3060) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_3059) * r_3060) * 26D)))));
i_3057++;
}
}
InvokeC(foam_1981, "setAttribute", ref _mc2911[329], ((V)("d")), ((V)(string.Concat(d_3056.Str, "Z"))));
}
srings_1983 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2911[330], Fn((V _arrowThis3068, int _argc3061, V d0_3067, V _a3064, V _a3065, V _a3066, V[] _rest3062) => {
return Lit(ref _sh[105], _ln[105], d0_3067, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[104], _ln[104], ((V)(140D)), ((V)(28D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)(0D))), ringL_1978));
}, 1, "", true));
minis_1984 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[862]), V.Undef, ((V)(12D)))).V, "map", ref _mc2911[331], Fn((V _arrowThis3075, int _argc3069, V _a3071, V _a3072, V _a3073, V _a3074, V[] _rest3070) => {
return Lit(ref _sh[107], _ln[107], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[106], _ln[106], ((V)(23D)), ((V)(6.4)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D))), ringL_1978), ((V)((-9D))));
}, 0, "", true));
splats_1985 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[863]), V.Undef, ((V)(12D)))).V, "map", ref _mc2911[332], Fn((V _arrowThis3082, int _argc3076, V _a3078, V _a3079, V _a3080, V _a3081, V[] _rest3077) => {
return Lit(ref _sh[109], _ln[109], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[108], _ln[108], ((V)(9D)), ((V)(3D)), WL_1964, WB_1963, ((V)(1.2)), ((V)(0D))), ringL_1978), ((V)((-9D))));
}, 0, "", true));
drops_1986 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[865]), V.Undef, ((V)(Round((30D + (110D * km_1965))))))).V, "map", ref _mc2911[333], Fn((V _arrowThis3089, int _argc3083, V _a3085, V _a3086, V _a3087, V _a3088, V[] _rest3084) => {
IC[] _ic3091 = _ic;
V g_3090 = default;
g_3090 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[110], _ln[110], ((V)("display:none"))), dropG_1980);
SetC(g_3090, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1963).S("\" stroke=\"").V(WO_1962).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3091[864]);
return Lit(ref _sh[111], _ln[111], g_3090, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1987 = Fn((V _arrowThis3105, int _argc3092, V x_3098, V y_3099, V vx_3100, V vy_3101, V[] _rest3093) => {
MC[] _mc3117 = _mc;
IC[] _ic3118 = _ic;
V q_3106 = default;
V h_3107 = default;
V r_3102 = default;
V ly_3103 = default;
V ns_3104 = default;
r_3102 = (_argc3092 > 4 ? _rest3093[0] : V.Undef);
ly_3103 = (_argc3092 > 5 ? _rest3093[1] : V.Undef);
ns_3104 = (_argc3092 > 6 ? _rest3093[2] : V.Undef);
q_3106 = InvokeC(drops_1986, "find", ref _mc3117[334], Fn((V _arrowThis3115, int _argc3108, V d_3114, V _a3111, V _a3112, V _a3113, V[] _rest3109) => {
IC[] _ic3116 = _ic;
return (!(Truthy(GetC(d_3114, "on", ref _ic3116[866]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3106))) {
return default;
}
Object_assign(q_3106, Lit(ref _sh[112], _ln[112], ((V)(1D)), x_3098, y_3099, vx_3100, vy_3101, ly_3103, ns_3104));
SetC(GetC(GetC(q_3106, "g", ref _ic3118[867]), "style", ref _ic3118[868]), "display", ((V)("")), ref _ic3118[869]);
r_3102 = ((V)((LtN(r_3102, 5D) ? (Round((ToNum(r_3102) * 2D)) / 2D) : Round(ToNum(r_3102)))));
if (SEq(GetC(q_3106, "r", ref _ic3118[870]), r_3102)) {
return default;
}
SetC(q_3106, "r", r_3102, ref _ic3118[871]);
InvokeC(GetC(GetC(q_3106, "g", ref _ic3118[872]), "firstChild", ref _ic3118[873]), "setAttribute", ref _mc3117[335], ((V)("r")), r_3102);
h_3107 = GetC(GetC(q_3106, "g", ref _ic3118[874]), "lastChild", ref _ic3118[875]);
InvokeC(h_3107, "setAttribute", ref _mc3117[336], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3102) * 0.32)))));
InvokeC(h_3107, "setAttribute", ref _mc3117[337], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3102)) * 0.35)))));
InvokeC(h_3107, "setAttribute", ref _mc3117[338], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3102)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1988 = Fn((V _arrowThis3127, int _argc3119, V x_3125, V y_3126, V _a3123, V _a3124, V[] _rest3120) => {
return (((System.Math.Abs((ToNum(x_3125) - PX_1917)) < ((RX_1919 - IR_1922) - 8D)) && LtN(y_3126, (WY_1923 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1989 = ((V)(0D));
land_1990 = Fn((V _arrowThis3136, int _argc3128, V x_3134, V y_3135, V _a3132, V _a3133, V[] _rest3129) => {
MC[] _mc3148 = _mc;
V L2_3137 = default;
V q_3138 = default;
L2_3137 = (Truthy(Call(inPool_1988, V.Undef, x_3134, y_3135)) ? minis_1984 : splats_1985);
q_3138 = (InvokeC(L2_3137, "find", ref _mc3148[339], Fn((V _arrowThis3146, int _argc3139, V o_3145, V _a3142, V _a3143, V _a3144, V[] _rest3140) => {
IC[] _ic3147 = _ic;
return (((ToNum(su_1989) - ToNum(GetC(o_3145, "t0", ref _ic3147[876]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3149 && Truthy(_t3149) ? _t3149 : GetI(L2_3137, 0));
Object_assign(q_3138, Lit(ref _sh[113], _ln[113], su_1989, x_3134, y_3135));
return default;
}, 2, "", true);
crowns_1991 = InvokeC(Arr(Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)((H1_1967 * ((CV_1971 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1968)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[119], _ln[119], ((V)(T3_1975)), ((V)((H1_1967 * 0.45))), ((V)((R1_1968 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1969 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2911[340], Fn((V _arrowThis3157, int _argc3150, V c_3156, V _a3153, V _a3154, V _a3155, V[] _rest3151) => {
return Object_assign(c_3156, Lit(ref _sh[117], _ln[117], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], WL_1964, WO_1962, ((V)(2.2)), ((V)("round"))), jetG_1979), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], WB_1963, WO_1962, ((V)(2.2)), ((V)("round"))), jetG_1979), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), jetG_1979)));
}, 1, "", true));
colE_1993 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], WB_1963, WO_1962, ((V)(2.4)), ((V)("round"))), jetG_1979);
colC_1994 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], WL_1964), jetG_1979);
colH_1995 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), jetG_1979);
InvokeC(InvokeC(InvokeC(crowns_1991, "slice", ref _mc2911[342]), "reverse", ref _mc2911[343]), "forEach", ref _mc2911[344], Fn((V _arrowThis3165, int _argc3158, V c_3164, V _a3161, V _a3162, V _a3163, V[] _rest3159) => {
MC[] _mc3167 = _mc;
IC[] _ic3166 = _ic;
return InvokeC(jetG_1979, "insertBefore", ref _mc3167[341], GetC(c_3164, "b", ref _ic3166[877]), GetC(jetG_1979, "firstChild", ref _ic3166[878]));
}, 1, "", true));
InvokeC(crowns_1991, "forEach", ref _mc2911[347], Fn((V _arrowThis3175, int _argc3168, V c_3174, V _a3171, V _a3172, V _a3173, V[] _rest3169) => {
MC[] _mc3177 = _mc;
IC[] _ic3176 = _ic;
InvokeC(jetG_1979, "appendChild", ref _mc3177[345], GetC(c_3174, "f", ref _ic3176[879]));
InvokeC(jetG_1979, "appendChild", ref _mc3177[346], GetC(c_3174, "hl", ref _ic3176[880]));
return default;
}, 1, "", true));
headOut_1996 = 0D;
colD_1997 = Fn((V _arrowThis3189, int _argc3178, V h_3184, V wb_3185, V wn_3186, V rh_3187, V[] _rest3179) => {
V yc_3190 = default;
V yn_3191 = default;
V X_3192 = default;
V Y_3193 = default;
V dx_3188 = default;
dx_3188 = (_argc3178 > 4 ? _rest3179[0] : V.Undef);
rh_3187 = ((V)(Min(ToNum(rh_3187), (ToNum(h_3184) / 2.6))));
yc_3190 = Add(((V)((-ToNum(h_3184)))), rh_3187);
yn_3191 = Add(yc_3190, ((V)((ToNum(rh_3187) * 0.7))));
X_3192 = Fn((V _arrowThis3201, int _argc3194, V x_3200, V _a3197, V _a3198, V _a3199, V[] _rest3195) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1924)), dx_3188), x_3200));
}, 1, "", true);
Y_3193 = Fn((V _arrowThis3209, int _argc3202, V y_3208, V _a3205, V _a3206, V _a3207, V[] _rest3203) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1923)), y_3208));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3192, V.Undef, ((V)((-ToNum(wb_3185)))))).S(" ").V(Call(Y_3193, V.Undef, ((V)(0D)))).S("C").V(Call(X_3192, V.Undef, ((V)(((-ToNum(wb_3185)) * 0.55))))).S(" ").V(Call(Y_3193, V.Undef, ((V)(((-ToNum(h_3184)) * 0.15))))).S(" ").V(Call(X_3192, V.Undef, ((V)((-ToNum(wn_3186)))))).S(" ").V(Call(Y_3193, V.Undef, ((V)(((-ToNum(h_3184)) * 0.42))))).S(" ").V(Call(X_3192, V.Undef, ((V)((-ToNum(wn_3186)))))).S(" ").V(Call(Y_3193, V.Undef, yn_3191)).S("C").V(Call(X_3192, V.Undef, ((V)((-ToNum(wn_3186)))))).S(" ").V(Call(Y_3193, V.Undef, ((V)((ToNum(yn_3191) - (ToNum(rh_3187) * 0.3)))))).S(" ").V(Call(X_3192, V.Undef, ((V)((-ToNum(rh_3187)))))).S(" ").V(Call(Y_3193, V.Undef, Add(yc_3190, ((V)((ToNum(rh_3187) * 0.3)))))).S(" ").V(Call(X_3192, V.Undef, ((V)((-ToNum(rh_3187)))))).S(" ").V(Call(Y_3193, V.Undef, yc_3190)).S("A").V(Call(r2_20, V.Undef, rh_3187)).S(" ").V(Call(r2_20, V.Undef, rh_3187)).S(" 0 0 1 ").V(Call(X_3192, V.Undef, rh_3187)).S(" ").V(Call(Y_3193, V.Undef, yc_3190)).S("C").V(Call(X_3192, V.Undef, rh_3187)).S(" ").V(Call(Y_3193, V.Undef, Add(yc_3190, ((V)((ToNum(rh_3187) * 0.3)))))).S(" ").V(Call(X_3192, V.Undef, wn_3186)).S(" ").V(Call(Y_3193, V.Undef, ((V)((ToNum(yn_3191) - (ToNum(rh_3187) * 0.3)))))).S(" ").V(Call(X_3192, V.Undef, wn_3186)).S(" ").V(Call(Y_3193, V.Undef, yn_3191)).S("C").V(Call(X_3192, V.Undef, wn_3186)).S(" ").V(Call(Y_3193, V.Undef, ((V)(((-ToNum(h_3184)) * 0.42))))).S(" ").V(Call(X_3192, V.Undef, ((V)((ToNum(wb_3185) * 0.55))))).S(" ").V(Call(Y_3193, V.Undef, ((V)(((-ToNum(h_3184)) * 0.15))))).S(" ").V(Call(X_3192, V.Undef, wb_3185)).S(" ").V(Call(Y_3193, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1999 = (GeN(k_1913, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[123], _ln[123], ((V)(0D))), scB_772) : V.Null);
if (Truthy(bow_1999)) {
SetC(bow_1999, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2911[348], Fn((V _arrowThis3218, int _argc3210, V c_3216, V i_3217, V _a3214, V _a3215, V[] _rest3211) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1924 - 300D) + (ToNum(i_3217) * 9D))).S(" ").N((WY_1923 - 10D)).S("A").N((300D - (ToNum(i_3217) * 9D))).S(" ").N((210D - (ToNum(i_3217) * 7D))).S(" 0 0 1 ").N(((LX_1924 + 300D) - (ToNum(i_3217) * 9D))).S(" ").N((WY_1923 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3216).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2911[349], ((V)(""))), ref _ic2884[881]);
}
if (Truthy(bow_1999)) {
InvokeC(scB_772, "insertBefore", ref _mc2911[350], bow_1999, waterW_1933);
}
if (GeN(k_1913, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2911[352], ((V)(0D)), ((V)((GtN(k_1913, 0.7) ? 7D : 4D)))), "forEach", ref _mc2911[353], Fn((V _arrowThis3227, int _argc3219, V u_3225, V i_3226, V _a3223, V _a3224, V[] _rest3220) => {
MC[] _mc3241 = _mc;
IC[] _ic3240 = _ic;
double x_3228 = 0;
double y0_3229 = 0;
V e_3230 = default;
V pd_3231 = default;
x_3228 = (PX_1917 + (ToNum(u_3225) * RX_1919));
y0_3229 = ((PY_1918 + 4D) + ((RY_1920 * System.Math.Sqrt((1D - (ToNum(u_3225) * ToNum(u_3225))))) * 0.95));
e_3230 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], Call(Fn((V _arrowThis3239, int _argc3232, V hw_3238, V _a3235, V _a3236, V _a3237, V[] _rest3233) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-ToNum(hw_3238)))))).S(" 0Q").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3238)) - 3D))))).S(" 22 ").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3238)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3238))).S("Q0 ").V(Call(r2_20, V.Undef, Add(((V)(50D)), hw_3238))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(hw_3238) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3238))).S("Q").V(Call(r2_20, V.Undef, Add(hw_3238, ((V)(3D))))).S(" 22 ").V(Call(r2_20, V.Undef, hw_3238)).S(" 0Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3226) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D))), spillG_1942);
pd_3231 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[125], _ln[125], ((V)(40D)), ((V)(8D)), ((V)("#8fd6ff")), ((V)(0.7)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(x_3228)))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3229 + 50D))))).S(") scale(0.02)").End()))), spillG_1942);
PushC(GetC(fx_1956, "spills", ref _ic3240[882]), ref _mc3241[351], Lit(ref _sh[126], _ln[126], e_3230, pd_3231, ((V)(x_3228)), ((V)((y0_3229 + 50D))), ((V)((0.12 + (ToNum(i_3226) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_845, "forEach", ref _mc2911[355], Fn((V _arrowThis3249, int _argc3242, V fr_3248, V _a3245, V _a3246, V _a3247, V[] _rest3243) => {
MC[] _mc3251 = _mc;
IC[] _ic3250 = _ic;
SetC(fr_3248, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[127], _ln[127], ((V)(50D)), ((V)(10D)), ((V)("#8fd6ff")), ((V)(0.75)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3248, "x", ref _ic3250[883])).S(" ").V((Truthy(GetC(fr_3248, "in", ref _ic3250[885])) ? ((V)((-99D))) : Add(GetC(fr_3248, "y", ref _ic3250[884]), ((V)(2D))))).S(") scale(0.02)").End())))), ref _ic3250[886]);
InvokeC(scB_772, "insertBefore", ref _mc3251[354], GetC(fr_3248, "pud", ref _ic3250[887]), waterW_1933);
SetC(fr_3248, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3248, "x", ref _ic3250[888])).S(" ").N((ToNum(GetC(fr_3248, "y", ref _ic3250[889])) - 40D)).S(")").End()))), scF_780), ref _ic3250[890]);
return default;
}, 1, "", true));
U0_2001 = 0.04;
F0_2002 = ((CV_1971 >= 1D) ? 0.72 : 0.66);
F1_2003 = (F0_2002 + ((CV_1971 >= 1D) ? 0.26 : 0.24));
CR0_2004 = U0_2001;
CR1_2005 = F1_2003;
CBR_2006 = (F0_2002 - 0.12);
CH_2007 = (CR1_2005 + ((CV_1971 >= 1D) ? (0.12 + (0.08 * km_1965)) : 0.1));
CD_2008 = (CH_2007 + ((CV_1971 >= 1D) ? 0.55 : 0.5));
CTOP_2009 = (-30D);
cvId_2010 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1977, V.Undef)) * 1000000D))).End()));
cvG_2011 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[129], _ln[129], ((V)("display:none"))), scF_780);
lensG_2012 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_780);
SetC(cvG_2011, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_2010).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient></defs>").End())), ref _ic2884[891]);
plG_2013 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_2011);
cvBody_2014 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_2010).S("g)").End()))), plG_2013);
cvLight_2015 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("#a6e3ff")), ((V)(0.35))), plG_2013);
cvFoam_2016 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), plG_2013);
cvEdge_2017 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)("none")), WO_1962, ((V)(3D)), ((V)("round"))), plG_2013);
SH_2018 = Add(H_756, ((V)(200D)));
fallG_2019 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_2011);
sheet_2020 = Fn((V _arrowThis3259, int _argc3252, V y_3258, V _a3255, V _a3256, V _a3257, V[] _rest3253) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[134], _ln[134], ((V)((-40D))), y_3258, Add(W_755, ((V)(80D))), SH_2018, ((V)(JsStrBuf.Begin().S("url(#").V(cvId_2010).S("g)").End())), ((V)(0D))), fallG_2019);
}, 1, "", true);
shB_2021 = Call(sheet_2020, V.Undef, ((V)((-ToNum(SH_2018)))));
shT_2022 = Call(sheet_2020, V.Undef, ((V)(0D)));
stB_2023 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)(0D))), fallG_2019);
stT_2024 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[136], _ln[136], ((V)(0D))), fallG_2019);
cvIn_2025 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_2011);
caus_2026 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[892]), V.Undef, ((V)(((CV_1971 > 0D) ? 7D : 0D))))).V, "map", ref _mc2911[356], Fn((V _arrowThis3266, int _argc3260, V _a3262, V _a3263, V _a3264, V _a3265, V[] _rest3261) => {
return Lit(ref _sh[138], _ln[138], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[137], _ln[137], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1977, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1977, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0D))), cvIn_2025), ((V)((ToNum(Call(Rq_1977, V.Undef)) * ToNum(W_755)))), ((V)((30D + (ToNum(Call(Rq_1977, V.Undef)) * (ToNum(H_756) - 60D))))), ((V)(((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_2027 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[893]), V.Undef, ((V)(((CV_1971 > 0D) ? 16D : 0D))))).V, "map", ref _mc2911[357], Fn((V _arrowThis3273, int _argc3267, V _a3269, V _a3270, V _a3271, V _a3272, V[] _rest3268) => {
return Lit(ref _sh[140], _ln[140], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[139], _ln[139], ((V)(Round((2.5 + (ToNum(Call(Rq_1977, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6)), ((V)(0D))), cvIn_2025), ((V)((ToNum(Call(Rq_1977, V.Undef)) * ToNum(W_755)))), ((V)((ToNum(H_756) * (0.3 + (ToNum(Call(Rq_1977, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1977, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1977, V.Undef)) * 6D))));
}, 0, "", true));
strk_2028 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[894]), V.Undef, ((V)(((CV_1971 > 0D) ? 6D : 0D))))).V, "map", ref _mc2911[358], Fn((V _arrowThis3280, int _argc3274, V _a3276, V _a3277, V _a3278, V _a3279, V[] _rest3275) => {
return Lit(ref _sh[142], _ln[142], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[141], _ln[141], ((V)("M0 0q12 50 0 100")), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0D))), cvIn_2025), ((V)((ToNum(Call(Rq_1977, V.Undef)) * ToNum(W_755)))), ((V)((ToNum(H_756) * ToNum(Call(Rq_1977, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1977, V.Undef)) * 70D)))));
}, 0, "", true));
nB_2029 = 7D;
blg_2030 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[895]), V.Undef, ((V)(nB_2029)))).V, "map", ref _mc2911[359], Fn((V _arrowThis3289, int _argc3281, V __3287, V i_3288, V _a3285, V _a3286, V[] _rest3282) => {
return Lit(ref _sh[143], _ln[143], ((V)((ToNum(Add(Add(i_3288, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 0.3))))) / nB_2029))), ((V)(((0.56 + (ToNum(Call(Rq_1977, V.Undef)) * 0.12)) / nB_2029))), ((V)((28D + (ToNum(Call(Rq_1977, V.Undef)) * 22D)))));
}, 2, "", true));
fng_2031 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[896]), V.Undef, ((V)(3D)))).V, "map", ref _mc2911[360], Fn((V _arrowThis3299, int _argc3290, V __3296, V i_3297, V a_3298, V _a3295, V[] _rest3291) => {
return Lit(ref _sh[144], _ln[144], ((V)((ToNum(Add(Add(i_3297, ((V)(0.3))), ((V)((ToNum(Call(Rq_1977, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3298))))), ((V)((11D + (ToNum(Call(Rq_1977, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1977, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_2032 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[897]), V.Undef, ((V)(9D)))).V, "map", ref _mc2911[361], Fn((V _arrowThis3308, int _argc3300, V __3306, V i_3307, V _a3304, V _a3305, V[] _rest3301) => {
return Lit(ref _sh[145], _ln[145], ((V)((ToNum(Add(Add(i_3307, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1977, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1977, V.Undef)) * 9D)))));
}, 2, "", true));
if ((CV_1971 > 0D)) {
V bt_3309 = default;
V tp_3310 = default;
V wd_3311 = default;
double N_3312 = 0;
V pl_3313 = default;
V strip_3314 = default;
bt_3309 = Arr();
tp_3310 = Arr();
wd_3311 = Add(W_755, ((V)(80D)));
N_3312 = 172D;
{
double i_3315 = 0;
i_3315 = 0D;
while (true) {
if (!((i_3315 <= N_3312))) break;
double u_3317 = 0;
double x_3318 = 0;
double b_3319 = 0;
double f_3320 = 0;
double hu_3321 = 0;
u_3317 = (i_3315 / N_3312);
x_3318 = ((-40D) + (ToNum(wd_3311) * u_3317));
b_3319 = 0D;
f_3320 = 0D;
hu_3321 = 0D;
{
foreach (V _k3322 in new JsIter(blg_2030)) {
V q_3323 = default;
q_3323 = _k3322;
double d_3324 = 0;
d_3324 = ((u_3317 - ToNum(GetC(q_3323, "u", ref _ic2884[898]))) / ToNum(GetC(q_3323, "r", ref _ic2884[899])));
if (((d_3324 * d_3324) < 1D)) {
b_3319 = Max(b_3319, (ToNum(GetC(q_3323, "A", ref _ic2884[900])) * System.Math.Sqrt((1D - (d_3324 * d_3324)))));
}
}
}
{
foreach (V _k3325 in new JsIter(fng_2031)) {
V q_3326 = default;
q_3326 = _k3325;
double d_3327 = 0;
d_3327 = (((u_3317 - ToNum(GetC(q_3326, "u", ref _ic2884[901]))) * ToNum(wd_3311)) / ToNum(GetC(q_3326, "w", ref _ic2884[902])));
if (((d_3327 * d_3327) < 1D)) {
f_3320 = Max(f_3320, ((ToNum(GetC(q_3326, "L", ref _ic2884[903])) - ToNum(GetC(q_3326, "w", ref _ic2884[904]))) + (ToNum(GetC(q_3326, "w", ref _ic2884[905])) * System.Math.Sqrt((1D - (d_3327 * d_3327))))));
}
}
}
{
foreach (V _k3328 in new JsIter(hmp_2032)) {
V q_3329 = default;
q_3329 = _k3328;
double d_3330 = 0;
d_3330 = ((u_3317 - ToNum(GetC(q_3329, "u", ref _ic2884[906]))) / ToNum(GetC(q_3329, "r", ref _ic2884[907])));
if (((d_3330 * d_3330) < 1D)) {
hu_3321 = Max(hu_3321, (ToNum(GetC(q_3329, "A", ref _ic2884[908])) * System.Math.Sqrt((1D - (d_3330 * d_3330)))));
}
}
}
PushC(bt_3309, ref _mc2911[362], Arr(((V)(x_3318)), ((V)((Max(b_3319, f_3320) + (3D * FdLibm.Sin((u_3317 * 23D))))))));
PushC(tp_3310, ref _mc2911[363], Arr(((V)(x_3318)), ((V)(((-hu_3321) + (3D * FdLibm.Sin((u_3317 * 17D))))))));
i_3315++;
}
}
pl_3313 = Fn((V _arrowThis3339, int _argc3331, V a_3337, V dy_3338, V _a3335, V _a3336, V[] _rest3332) => {
MC[] _mc3349 = _mc;
return InvokeC(InvokeC(a_3337, "map", ref _mc3349[364], Fn((V _arrowThis3348, int _argc3340, V p_3346, V i_3347, V _a3344, V _a3345, V[] _rest3341) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_3347) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_3346, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_3346, 1), dy_3338))).End()));
}, 2, "", true)), "join", ref _mc3349[365], ((V)("")));
}, 2, "", true);
strip_3314 = Fn((V _arrowThis3361, int _argc3350, V g_3356, V a_3357, V y_3358, V col_3359, V[] _rest3351) => {
IC[] _ic3362 = _ic;
V dy_3360 = default;
dy_3360 = (_argc3350 > 4 ? _rest3351[0] : V.Undef);
SetC(g_3356, "innerHTML", ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pl_3313, V.Undef, a_3357, ((V)(0D)))).S("L").V(Add(W_755, ((V)(40D)))).S(" ").V(y_3358).S("L-40 ").V(y_3358).S("Z\" fill=\"").V(col_3359).S("\"/><path d=\"").V(Call(pl_3313, V.Undef, a_3357, dy_3360)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.7\"/><path d=\"").V(Call(pl_3313, V.Undef, a_3357, ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V(WO_1962).S("\" stroke-width=\"3\" stroke-linejoin=\"round\"/>").End())), ref _ic3362[909]);
return default;
}, 5, "", true);
Call(strip_3314, V.Undef, stB_2023, bt_3309, ((V)((-8D))), ((V)("#2479d6")), ((V)((-9D))));
Call(strip_3314, V.Undef, stT_2024, tp_3310, ((V)(8D)), ((V)("#62c6f8")), ((V)(9D)));
}
fdr_2033 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[911]), V.Undef, ((V)(((CV_1971 >= 1D) ? 14D : ((CV_1971 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2911[367], Fn((V _arrowThis3369, int _argc3363, V _a3365, V _a3366, V _a3367, V _a3368, V[] _rest3364) => {
MC[] _mc3372 = _mc;
IC[] _ic3373 = _ic;
V g_3370 = default;
double r_3371 = 0;
g_3370 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[146], _ln[146], ((V)("display:none"))), cvG_2011);
r_3371 = (5D + (ToNum(Call(Rq_1977, V.Undef)) * 9D));
InvokeC(cvG_2011, "insertBefore", ref _mc3372[366], g_3370, plG_2013);
SetC(g_3370, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3371)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3371 * 1.25))))).S("\" fill=\"").V(WB_1963).S("\" stroke=\"").V(WO_1962).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3371 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3371) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3371) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3373[910]);
return Lit(ref _sh[147], _ln[147], g_3370, ((V)(((CV_1971 >= 1D) ? (20D + (ToNum(Call(Rq_1977, V.Undef)) * (ToNum(W_755) - 40D))) : (PX_1917 + (((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 0.6) * ToNum(W_755)))))), ((V)(((F0_2002 - 0.14) + (ToNum(Call(Rq_1977, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1977, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_2034 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[912]), V.Undef, ((V)(((CV_1971 >= 1D) ? 26D : ((CV_1971 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2911[368], Fn((V _arrowThis3380, int _argc3374, V _a3376, V _a3377, V _a3378, V _a3379, V[] _rest3375) => {
return Lit(ref _sh[149], _ln[149], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[148], _ln[148], ((V)(Round((3D + (ToNum(Call(Rq_1977, V.Undef)) * 6D))))), WB_1963, WO_1962, ((V)(2D)), ((V)(0D))), cvG_2011), ((V)(0D)));
}, 0, "", true));
nL_2035 = ((CV_1971 >= 1D) ? Round((6D + (4D * km_1965))) : ((CV_1971 > 0D) ? 4D : (Truthy(LENS_1972) ? 11D : 0D)));
eTop_2036 = Fn((V _arrowThis3388, int _argc3381, V y0_3387, V _a3384, V _a3385, V _a3386, V[] _rest3382) => {
return ((V)((CH_2007 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3387) - CTOP_2009) / (ToNum(Add(H_756, ((V)(110D)))) - CTOP_2009)))), ((V)(0D)), ((V)(1D))))) * (CD_2008 - CH_2007)))));
}, 1, "", true);
lens_2037 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2884[914]), V.Undef, ((V)(nL_2035)))).V, "map", ref _mc2911[370], Fn((V _arrowThis3397, int _argc3389, V __3395, V i_3396, V _a3393, V _a3394, V[] _rest3390) => {
MC[] _mc3403 = _mc;
IC[] _ic3404 = _ic;
double r_3398 = 0;
V g_3399 = default;
double y0_3400 = 0;
V c_3401 = default;
V tr_3402 = default;
r_3398 = (Truthy(LENS_1972) ? (15D + (ToNum(Call(Rq_1977, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1977, V.Undef)) * 12D)));
g_3399 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[150], _ln[150], ((V)(0D))), lensG_2012);
y0_3400 = ((CV_1971 >= 1D) ? (16D + (ToNum(Call(Rq_1977, V.Undef)) * (ToNum(H_756) - 66D))) : ((CV_1971 > 0D) ? ((ToNum(H_756) * 0.22) + ((ToNum(Call(Rq_1977, V.Undef)) * ToNum(H_756)) * 0.5)) : ((ToNum(H_756) * 0.1) + (ToNum(Call(Rq_1977, V.Undef)) * ((ToNum(H_756) * 0.8) - 50D)))));
c_3401 = Call(r2_20, V.Undef, ((V)((r_3398 * 0.35))));
tr_3402 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[151], _ln[151], ((V)(JsStrBuf.Begin().S("M").N((-ToNum(c_3401))).S(" -90A").V(c_3401).S(" ").V(c_3401).S(" 0 0 1 ").V(c_3401).S(" -90V0A").V(c_3401).S(" ").V(c_3401).S(" 0 0 1 ").N((-ToNum(c_3401))).S(" 0Z").End())), ((V)("#e6f6ff")), ((V)(0.5)), ((V)(0D))));
InvokeC(lensG_2012, "insertBefore", ref _mc3403[369], tr_3402, g_3399);
SetC(g_3399, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3398)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3398 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3398) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3398)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3398 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3398) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3398) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3398) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3398) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3398 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3398) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3404[913]);
return Lit(ref _sh[152], _ln[152], g_3399, tr_3402, ((V)(r_3398)), ((V)((((CV_1971 > 0D) && (CV_1971 < 1D)) ? (PX_1917 + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1977, V.Undef)) * (ToNum(W_755) - 60D)))))), ((V)(y0_3400)), ((CV_1971 >= 1D) ? Call(eTop_2036, V.Undef, ((V)(y0_3400))) : ((V)(((CV_1971 > 0D) ? ((CH_2007 + 0.06) + (ToNum(Call(Rq_1977, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1977, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1977, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1977, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1977, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1977, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_2038 = 0D;
cvHit_2039 = 0D;
cvFell_2040 = 0D;
cvIO_2041 = 0D;
cvB_2042 = Lit(ref _sh[153], _ln[153], ((V)(PX_1917)), ((V)(WY_1923)), ((V)(150D)), ((V)(WY_1923)));
shakeOff_2045 = Fn((V _arrowThis3414, int _argc3405, V fr_3411, V q_3412, V E_3413, V _a3410, V[] _rest3406) => {
IC[] _ic3417 = _ic;
double s_3415 = 0;
double dec_3416 = 0;
s_3415 = (ToNum(q_3412) / 0.55);
dec_3416 = (1D - s_3415);
SetC(E_3413, "spin", Add((GetC(E_3413, "spin", ref _ic3417[915]) is var _t3418 && Truthy(_t3418) ? _t3418 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3412) * ToNum(TAU_22)) * 6.5))) * dec_3416)))), ref _ic3417[916]);
SetC(E_3413, "sq", Add((GetC(E_3413, "sq", ref _ic3417[917]) is var _t3419 && Truthy(_t3419) ? _t3419 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3412) * ToNum(TAU_22)) * 13D))) * dec_3416)))), ref _ic3417[918]);
SetC(E_3413, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3412) * ToNum(TAU_22)) * 6.5))))), ref _ic3417[919]);
SetC(E_3413, "earR", ((V)((-ToNum(GetC(E_3413, "earL", ref _ic3417[920]))))), ref _ic3417[921]);
SetC(E_3413, "close", ((V)(1D)), ref _ic3417[922]);
SetC(E_3413, "open", ((V)(0.3)), ref _ic3417[923]);
SetC(fr_3411, "flT", ((V)((ToNum((GetC(fr_3411, "flT", ref _ic3417[924]) is var _t3420 && Truthy(_t3420) ? _t3420 : ((V)(0D)))) - (1D / 60D)))), ref _ic3417[925]);
if ((LeN(GetC(fr_3411, "flT", ref _ic3417[926]), 0D) && (s_3415 < 0.85))) {
double dir_3421 = 0;
SetC(fr_3411, "flT", ((V)(0.03)), ref _ic3417[927]);
dir_3421 = (LtN(Call(Rq_1977, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1987, V.Undef, Add(Add(GetC(fr_3411, "x", ref _ic3417[928]), (GetC(fr_3411, "dx", ref _ic3417[929]) is var _t3422 && Truthy(_t3422) ? _t3422 : ((V)(0D)))), ((V)((dir_3421 * 16D)))), ((V)(((Truthy(GetC(fr_3411, "in", ref _ic3417[931])) ? (WY_1923 - 24D) : (ToNum(GetC(fr_3411, "y", ref _ic3417[930])) - 44D)) + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3421 * (120D + (ToNum(Call(Rq_1977, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1977, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1977, V.Undef)) * 3D)))), (Truthy(GetC(fr_3411, "in", ref _ic3417[933])) ? ((V)((WY_1923 + 4D))) : Add(GetC(fr_3411, "y", ref _ic3417[932]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_2046 = Fn((V _arrowThis3433, int _argc3423, V fr_3429, V q_3430, V E_3431, V i_3432, V[] _rest3424) => {
IC[] _ic3436 = _ic;
double hp_3434 = 0;
double dn_3435 = 0;
hp_3434 = (Truthy(GetC(fr_3429, "in", ref _ic3436[934])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3430) * ToNum(TAU_22)) / 0.5))), i_3432)))));
dn_3435 = (Truthy(GetC(fr_3429, "in", ref _ic3436[935])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3430) * ToNum(TAU_22)) / 0.5))), i_3432))))));
Object_assign(E_3431, Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3434))), ((V)((((-0.12) * hp_3434) + (0.13 * dn_3435)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3430) * 9D))), i_3432)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3430) * 14D))), i_3432))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3430) * 14D))), i_3432))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1924 - ToNum(GetC(fr_3429, "x", ref _ic3436[936]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_2047 = Arr(scB_772, scF_780);
DROP_2048 = (41D * ((Round(ToNum(v_1914)) >= 100D) ? 0.7 : ((Round(ToNum(v_1914)) >= 90D) ? 0.3 : 0D)));
lvlY_2049 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3437, int _argc3438, V dt_3444, V t_3445, V _a3442, V _a3443, V[] _rest3439) => {
MC[] _mc3453 = _mc;
IC[] _ic3459 = _ic;
double ts_3446 = 0;
V meY_3447 = default;
if (_self3437.IsNullish) _self3437 = GlobalV;
if (Truthy((((DROP_2048 > 0D) ? V.True : V.False) is var _t3448 && !Truthy(_t3448) ? _t3448 : hit_1961))) {
double w_3449 = 0;
V a_3450 = default;
V y_3451 = default;
w_3449 = (((ToNum(t_3445) - ToNum(hitAt_1952)) / 1000D) - HSTOP_1966);
a_3450 = Call(cl_18, V.Undef, ((V)(((w_3449 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3451 = Call(r2_20, V.Undef, ((V)(((DROP_2048 * (1D - Pow((1D - ToNum(a_3450)), 3D))) + (GeN(a_3450, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3449 - 0.58)) * 3D))) * FdLibm.Sin(((w_3449 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3451, lvlY_2049)) {
V tr_3452 = default;
lvlY_2049 = y_3451;
tr_3452 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3451).S(")").End()));
InvokeC(water_1928, "setAttribute", ref _mc3453[371], ((V)("transform")), tr_3452);
InvokeC(waterF_1938, "setAttribute", ref _mc3453[372], ((V)("transform")), tr_3452);
InvokeC(ringG_1939, "setAttribute", ref _mc3453[373], ((V)("transform")), tr_3452);
InvokeC(duckG_1931, "setAttribute", ref _mc3453[374], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1917 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1923 + 2D))), y_3451))).S(")").End())));
InvokeC(ballG_1932, "setAttribute", ref _mc3453[375], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1917 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1923 + 2D))), y_3451))).S(")").End())));
}
}
ts_3446 = ((ToNum(t_3445) - ToNum(T0p_1949)) / 1000D);
InvokeC(pre_1959, "update", ref _mc3453[376], t_3445, dt_3444, hit_1961);
if (Truthy(BIGs_1960)) {
InvokeC(BIGs_1960, "frame", ref _mc3453[377], t_3445, dt_3444);
}
if (!(Truthy(hit_1961))) {
V u_3454 = default;
V y_3455 = default;
u_3454 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3445) - ToNum(fallAt_1951)) / (ToNum(hitAt_1952) - ToNum(fallAt_1951))))), ((V)(0D)), ((V)(1D)));
y_3455 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1923 + 48D))), ((V)((ToNum(u_3454) * ToNum(u_3454)))));
InvokeC(me_838, "set", ref _mc3453[378], Call(lerp_19, V.Undef, ((V)(FX0_1953)), ((V)(LX_1924)), u_3454), y_3455, ((V)(128D)));
InvokeC(me_838, "rot", ref _mc3453[379], ((V)(((4D * FdLibm.Sin((ts_3446 * 9D))) + (Truthy(BIG_1947) ? (16D * (1D - ToNum(u_3454))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_838, "pose", ref _mc3453[380], NewObj(6).Spread(Call(HUP_849, V.Undef, ((V)(ts_3446)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1945 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1945 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3446 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3446 * 19D))))))).V);
InvokeC(me_838, "hide", ref _mc3453[381], (Lt(t_3445, fallAt_1951) ? V.True : V.False));
if (Ge(t_3445, hitAt_1952)) {
hit_1961 = (true ? V.True : V.False);
InvokeC(pre_1959, "commit", ref _mc3453[382]);
Call(boom_2052, V.Undef, t_3445);
if (Truthy(BIGs_1960)) {
InvokeC(BIGs_1960, "afterBoom", ref _mc3453[383]);
}
}
} else {
double u_3456 = 0;
u_3456 = ((ToNum(t_3445) - ToNum(hitAt_1952)) / 1000D);
InvokeC(me_838, "rot", ref _mc3453[384], ((V)(0D)));
InvokeC(GetI(rings_1940, 0), "setAttribute", ref _mc3453[385], ((V)("opacity")), ((V)(((u_3456 < POP_1976) ? 0D : 0.85))));
if ((u_3456 < HSTOP_1966)) {
InvokeC(me_838, "hide", ref _mc3453[386], (false ? V.True : V.False));
InvokeC(me_838, "set", ref _mc3453[387], ((V)(LX_1924)), ((V)((WY_1923 + 30D))), ((V)(128D)));
InvokeC(me_838, "pose", ref _mc3453[388], Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3456 < POP_1976)) {
InvokeC(me_838, "hide", ref _mc3453[389], (true ? V.True : V.False));
} else {
double q_3457 = 0;
V E_3458 = default;
q_3457 = (u_3456 - POP_1976);
E_3458 = Lit(ref _sh[156], _ln[156], ((V)(1D)), ((V)(1D)));
InvokeC(me_838, "hide", ref _mc3453[390], (false ? V.True : V.False));
InvokeC(me_838, "set", ref _mc3453[391], ((V)(LX_1924)), ((V)((((WY_1923 + 36D) + (FdLibm.Sin((u_3456 * 3D)) * 2D)) + ((q_3457 < 0.22) ? ((0.22 - q_3457) * 60D) : 0D)))), ((V)(128D)));
if ((q_3457 < 0.22)) {
Object_assign(E_3458, Lit(ref _sh[157], _ln[157], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3457 < 0.34)) {
Object_assign(E_3458, Lit(ref _sh[158], _ln[158], ((V)(((0.2 * (0.34 - q_3457)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3457 < 0.89)) {
Call(shakeOff_2045, V.Undef, (GetC(me_838, "fr", ref _ic3459[937]) is var _t3460 && Truthy(_t3460) ? _t3460 : SetC(me_838, "fr", Lit(ref _sh[159], _ln[159], ((V)(LX_1924)), ((V)(1D))), ref _ic3459[938])), ((V)((q_3457 - 0.34))), E_3458);
} else {
Call(laugh_2046, V.Undef, Lit(ref _sh[160], _ln[160], ((V)((LX_1924 - 1D))), ((V)(1D))), ((V)((q_3457 - 0.89))), E_3458, ((V)(0D)));
}
}
}
InvokeC(me_838, "pose", ref _mc3453[392], E_3458);
}
}
}
if (Truthy(hit_1961)) {
double u_3461 = 0;
V wy_3462 = default;
V sh_3463 = default;
double sx_3464 = 0;
double sy_3465 = 0;
u_3461 = ((ToNum(t_3445) - ToNum(hitAt_1952)) / 1000D);
Call(splashUpd_2000, V.Undef, ((V)(u_3461)), dt_3444);
InvokeC(GetC(fx_1956, "sheets", ref _ic3459[942]), "forEach", ref _mc3453[395], Fn((V _arrowThis3473, int _argc3466, V q_3472, V _a3469, V _a3470, V _a3471, V[] _rest3467) => {
MC[] _mc3477 = _mc;
IC[] _ic3476 = _ic;
V w_3474 = default;
V fade_3475 = default;
w_3474 = Call(cl_18, V.Undef, ((V)(((u_3461 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3475 = Call(cl_18, V.Undef, ((V)((1D - ((u_3461 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3472, "e", ref _ic3476[940]), "setAttribute", ref _mc3477[393], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3472, "len", ref _ic3476[939])) * ToNum(w_3474)))))).S(" 999").End())));
InvokeC(GetC(q_3472, "e", ref _ic3476[941]), "setAttribute", ref _mc3477[394], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3475))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1956, "spills", ref _ic3459[951]), "forEach", ref _mc3453[397], Fn((V _arrowThis3485, int _argc3478, V q_3484, V _a3481, V _a3482, V _a3483, V[] _rest3479) => {
MC[] _mc3489 = _mc;
IC[] _ic3488 = _ic;
V w_3486 = default;
V fade_3487 = default;
w_3486 = Call(cl_18, V.Undef, ((V)(((u_3461 - ToNum(GetC(q_3484, "dl", ref _ic3488[943]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3487 = Call(cl_18, V.Undef, ((V)((1D - ((u_3461 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
Call(at_1958, V.Undef, GetC(q_3484, "e", ref _ic3488[944]), GetC(q_3484, "x", ref _ic3488[945]), ((V)((ToNum(GetC(q_3484, "y", ref _ic3488[946])) - 50D))), ((V)(1D)), ((V)(Max(0.01, ToNum(w_3486)))));
InvokeC(GetC(q_3484, "e", ref _ic3488[947]), "setAttribute", ref _mc3489[396], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3487))))));
Call(at_1958, V.Undef, GetC(q_3484, "pd", ref _ic3488[948]), GetC(q_3484, "x", ref _ic3488[949]), GetC(q_3484, "y", ref _ic3488[950]), ((V)(((4D + ((26D * ToNum(w_3486)) * ToNum(Add(((V)(0.5)), k_1913)))) / 40D))), ((V)(((1D + ((5D * ToNum(w_3486)) * ToNum(Add(((V)(0.5)), k_1913)))) / 8D))));
return default;
}, 1, "", true));
if (GtN(k_1913, 0.45)) {
V fw_3490 = default;
double fe_3491 = 0;
fw_3490 = Call(cl_18, V.Undef, ((V)(((u_3461 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3491 = (1D - Pow((1D - ToNum(fw_3490)), 3D));
Call(at_1958, V.Undef, flood_1934, ((V)(PX_1917)), ((V)(((PY_1918 + (3D * TB_1921)) + 16D))), ((V)((((RX_1919 + 10D) + ((120D + (320D * (ToNum(k_1913) - 0.45))) * fe_3491)) / 440D))), ((V)((((RY_1920 * 0.8) + ((14D + (40D * (ToNum(k_1913) - 0.45))) * fe_3491)) / 64D))));
InvokeC(flood_1934, "setAttribute", ref _mc3453[398], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3490) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3461 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1913, 0.5) && (u_3461 > 0.55)) && (u_3461 < 2.2))) {
SetC(st_850, "rainT", ((V)((ToNum((GetC(st_850, "rainT", ref _ic3459[952]) is var _t3492 && Truthy(_t3492) ? _t3492 : ((V)(0D)))) - ToNum(dt_3444)))), ref _ic3459[953]);
if (LeN(GetC(st_850, "rainT", ref _ic3459[954]), 0D)) {
SetC(st_850, "rainT", ((V)(0.03)), ref _ic3459[955]);
Invoke(ctx_752, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3459[956]), "random", ref _mc3453[399])) * ToNum(W_755)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1913)))))), Lit(ref _sh[161], _ln[161], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1913)));
}
}
wy_3462 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3461 * 12D)) * ToNum(k_1913)) * 5D) * FdLibm.Exp(((-u_3461) * 1.6))) + ((Max(0D, (ToNum(k_1913) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3461 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1928, "setAttribute", ref _mc3453[400], ((V)("transform")), wy_3462);
InvokeC(waterF_1938, "setAttribute", ref _mc3453[401], ((V)("transform")), wy_3462);
InvokeC(Arr(duckG_1931, ballG_1932), "forEach", ref _mc3453[403], Fn((V _arrowThis3501, int _argc3493, V g_3499, V i_3500, V _a3497, V _a3498, V[] _rest3494) => {
MC[] _mc3504 = _mc;
double bx_3502 = 0;
double by_3503 = 0;
bx_3502 = ((((Truthy(i_3500) ? 1D : (-1D)) * 18D) * ToNum(k_1913)) * Min(1D, (u_3461 * 3D)));
by_3503 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3461 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1913)))) * (GtN(k_1913, 0.4) ? 1D : 0.3));
InvokeC(g_3499, "setAttribute", ref _mc3504[402], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3500) ? (PX_1917 + 122D) : (PX_1917 - 112D)) + bx_3502))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1923 + 2D) + by_3503))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3503 * (Truthy(i_3500) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3463 = Add(((u_3461 < HSTOP_1966) ? GetC(st_850, "shake", ref _ic3459[957]) : ((V)((ToNum(GetC(st_850, "shake", ref _ic3459[958])) * FdLibm.Exp(((-(u_3461 - HSTOP_1966)) * 5D)))))), ((V)((((CV_1971 > 0D) && ((u_3461 - HSTOP_1966) > CR1_2005)) ? (((CV_1971 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3461 - HSTOP_1966) - CR1_2005)) * 8D))) : 0D))));
sx_3464 = ((ToNum(InvokeC(GV("Math", ref _ic3459[959]), "random", ref _mc3453[404])) - 0.5) * ToNum(sh_3463));
sy_3465 = ((ToNum(InvokeC(GV("Math", ref _ic3459[960]), "random", ref _mc3453[405])) - 0.5) * ToNum(sh_3463));
InvokeC(shakeG_2047, "forEach", ref _mc3453[407], Fn((V _arrowThis3512, int _argc3505, V g_3511, V _a3508, V _a3509, V _a3510, V[] _rest3506) => {
MC[] _mc3513 = _mc;
return InvokeC(g_3511, "setAttribute", ref _mc3513[406], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3464)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3465)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_752, "crl", ref _ic3459[961]), "style", ref _ic3459[962]), "transform", ((V)((GtN(sh_3463, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3464 / ToNum(W_755)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3465 / ToNum(H_756)) * 100D))))).S("%)").End() : ""))), ref _ic3459[963]);
}
meY_3447 = (!(Truthy(hit_1961)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1923 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3445) - ToNum(fallAt_1951)) / (ToNum(hitAt_1952) - ToNum(fallAt_1951))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1923)));
InvokeC(friends_845, "forEach", ref _mc3453[417], Fn((V _arrowThis3522, int _argc3514, V fr_3520, V i_3521, V _a3518, V _a3519, V[] _rest3515) => {
MC[] _mc3551 = _mc;
IC[] _ic3533 = _ic;
V c_3523 = default;
V sd_3524 = default;
double ph_3525 = 0;
V wetK_3526 = default;
V E_3527 = default;
V dx_3528 = default;
V dy_3529 = default;
V rot_3530 = default;
double u_3531 = 0;
double qh_3532 = 0;
c_3523 = GetC(fr_3520, "c", ref _ic3533[964]);
sd_3524 = GetC(fr_3520, "side", ref _ic3533[965]);
ph_3525 = (ToNum(i_3521) * 1.7);
wetK_3526 = (GetC(fr_3520, "in", ref _ic3533[966]) is var _t3534 && Truthy(_t3534) ? _t3534 : (GeN(k_1913, 0.3) ? V.True : V.False));
E_3527 = V.Undef;
dx_3528 = ((V)(0D));
dy_3529 = ((V)(0D));
rot_3530 = ((V)(0D));
u_3531 = (Truthy((hit_1961 is var _t3535 && !Truthy(_t3535) ? _t3535 : (IsFiniteV(GetC(fr_3520, "hitAt", ref _ic3533[968])) ? V.True : V.False))) ? ((ToNum(t_3445) - ToNum(GetC(fr_3520, "hitAt", ref _ic3533[967]))) / 1000D) : (-1D));
qh_3532 = (Truthy(hit_1961) ? ((ToNum(t_3445) - ToNum(hitAt_1952)) / 1000D) : (-1D));
if (((!(Truthy(hit_1961)) || (u_3531 < 0D)) || !(Truthy(GetC(fr_3520, "wetOn", ref _ic3533[969]))))) {
if (Truthy((hit_1961 is var _t3536 && !Truthy(_t3536) ? _t3536 : (!(Truthy(wetK_3526)) ? V.True : V.False)))) {
Call(laugh_2046, V.Undef, fr_3520, ((V)(qh_3532)), (E_3527 = NewObj(0).V), i_3521);
if ((qh_3532 < POP_1976)) {
Object_assign(E_3527, Lit(ref _sh[162], _ln[162], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1924 - ToNum(GetC(fr_3520, "x", ref _ic3533[970]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3537 = default;
double hp_3538 = 0;
V lu_3539 = default;
brace_3537 = (Truthy(wetK_3526) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1961) ? (((CV_1971 >= 1D) && !(Truthy(GetC(fr_3520, "in", ref _ic3533[972])))) ? ((((ToNum(t_3445) - ToNum(hitAt_1952)) / 1000D) - HSTOP_1966) - CBR_2006) : (0.3 + ((ToNum(t_3445) - ToNum(GetC(fr_3520, "hitAt", ref _ic3533[971]))) / 1000D))) : (((CV_1971 >= 1D) && !(Truthy(GetC(fr_3520, "in", ref _ic3533[973])))) ? (-1D) : (((ToNum(t_3445) - ToNum(hitAt_1952)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3538 = Max(0D, FdLibm.Sin(((ts_3446 * 10D) + ph_3525)));
lu_3539 = (Truthy(((hit_1961 is var _t3540 && !Truthy(_t3540) ? _t3540 : ((CV_1971 > 0D) ? V.True : V.False)) is var _t3541 && !Truthy(_t3541) ? _t3541 : (!(Truthy(GetC(fr_3520, "in", ref _ic3533[974]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3445) - ToNum(hitAt_1952)) / 1000D) - HSTOP_1966) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3527 = Lit(ref _sh[163], _ln[163], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1924 - ToNum(GetC(fr_3520, "x", ref _ic3533[975]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1917 - ToNum(GetC(fr_3520, "x", ref _ic3533[976]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3539), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3447) - (ToNum(GetC(fr_3520, "y", ref _ic3533[977])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3539)) * (1D - ToNum(brace_3537))))), ((V)(((1D - ToNum(brace_3537)) * (1D - ToNum(lu_3539))))), ((V)(((1D - ToNum(brace_3537)) * (1D - ToNum(lu_3539))))), ((V)((((0.6 + (0.4 * ToNum(lu_3539))) * (1D - ToNum(brace_3537))) + (0.35 * ToNum(brace_3537))))), ((V)((0.95 * ToNum(brace_3537)))), ((V)((Truthy(GetC(fr_3520, "in", ref _ic3533[978])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3446 * 10D) + ph_3525)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3446 * 10D) + ph_3525)))))), ((V)((Truthy(GetC(fr_3520, "in", ref _ic3533[979])) ? 0D : (((9D * hp_3538) * (1D - ToNum(brace_3537))) * (1D - (0.7 * ToNum(lu_3539))))))), ((V)((((Truthy(GetC(fr_3520, "in", ref _ic3533[980])) ? (0.04 * FdLibm.Sin(((ts_3446 * 9D) + ph_3525))) : ((hp_3538 > 0.15) ? ((-0.08) * hp_3538) : ((0.12 * (0.15 - hp_3538)) / 0.15))) * (1D - ToNum(brace_3537))) + (0.2 * ToNum(brace_3537))))), ((V)((((Truthy(GetC(fr_3520, "in", ref _ic3533[981])) ? (6D * FdLibm.Sin(((ts_3446 * 7D) + ph_3525))) : 0D) * (1D - ToNum(brace_3537))) + ((9D * ToNum(sd_3524)) * ToNum(brace_3537))))));
}
} else {
if (Truthy(GetC(fr_3520, "in", ref _ic3533[982]))) {
E_3527 = Lit(ref _sh[164], _ln[164], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3520, "knock", ref _ic3533[983]))) {
double F_3542 = 0;
double Hf_3543 = 0;
F_3542 = (0.55 + (0.45 * Min(1D, ToNum(k_1913))));
Hf_3543 = (80D + (220D * ToNum(k_1913)));
if ((u_3531 < F_3542)) {
double a_3544 = 0;
a_3544 = (u_3531 / F_3542);
dy_3529 = ((V)(((((-Hf_3543) * 4D) * a_3544) * (1D - a_3544))));
rot_3530 = ((V)(((16D * ToNum(sd_3524)) * FdLibm.Sin((a_3544 * System.Math.PI)))));
Object_assign(E_3527, Lit(ref _sh[165], _ln[165], ((V)(((a_3544 < 0.5) ? ((-0.24) * (1D - (2D * a_3544))) : ((-0.14) * ((2D * a_3544) - 1D))))), ((V)(((720D * a_3544) * ToNum(sd_3524)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3544 > 0.25) && (a_3544 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3531 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3531 * 30D)))))), ((V)(((a_3544 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3545 = 0;
q_3545 = (u_3531 - F_3542);
if (!(Truthy(GetC(fr_3520, "dunk", ref _ic3533[984])))) {
SetC(fr_3520, "dunk", ((V)(1D)), ref _ic3533[985]);
Call(land_1990, V.Undef, GetC(fr_3520, "x", ref _ic3533[986]), ((V)((WY_1923 + 2D))));
Call(land_1990, V.Undef, ((V)((ToNum(GetC(fr_3520, "x", ref _ic3533[987])) - 20D))), ((V)((WY_1923 + 4D))));
{
double j_3546 = 0;
j_3546 = 0D;
while (true) {
if (!((j_3546 < 10D))) break;
double a2_3548 = 0;
double sp_3549 = 0;
a2_3548 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1977, V.Undef)) - 0.5) * 2.2));
sp_3549 = (140D + (ToNum(Call(Rq_1977, V.Undef)) * 160D));
Call(spawn_1987, V.Undef, Add(GetC(fr_3520, "x", ref _ic3533[988]), ((V)((FdLibm.Cos(a2_3548) * 10D)))), ((V)((WY_1923 - 4D))), ((V)((FdLibm.Cos(a2_3548) * sp_3549))), ((V)((FdLibm.Sin(a2_3548) * sp_3549))), ((V)((2.5 + (ToNum(Call(Rq_1977, V.Undef)) * 3D)))), ((V)(((WY_1923 - 6D) + (ToNum(Call(Rq_1977, V.Undef)) * 20D)))));
j_3546++;
}
}
}
dy_3529 = ((V)(((q_3545 < 0.14) ? ((34D * q_3545) / 0.14) : (34D * Max(0D, (1D - ((q_3545 - 0.14) / 0.22)))))));
if ((q_3545 < 0.36)) {
Object_assign(E_3527, Lit(ref _sh[166], _ln[166], ((V)(((q_3545 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3545 < 0.5)) {
Object_assign(E_3527, Lit(ref _sh[167], _ln[167], ((V)(((0.15 * (0.5 - q_3545)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3545 < 1.05)) {
Call(shakeOff_2045, V.Undef, fr_3520, ((V)((q_3545 - 0.5))), E_3527);
} else {
Call(laugh_2046, V.Undef, fr_3520, ((V)((q_3545 - 1.05))), E_3527, i_3521);
}
}
}
}
} else {
if ((u_3531 < 0.12)) {
Object_assign(E_3527, Lit(ref _sh[168], _ln[168], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3524))))));
} else {
if ((u_3531 < 0.6)) {
Object_assign(E_3527, Lit(ref _sh[169], _ln[169], ((V)((0.28 * Max(0D, (1D - ((u_3531 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3524)) * (1D - ((u_3531 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3531 * 20D)))))));
} else {
if ((u_3531 < 1.15)) {
Call(shakeOff_2045, V.Undef, fr_3520, ((V)((u_3531 - 0.6))), E_3527);
} else {
Call(laugh_2046, V.Undef, fr_3520, ((V)((u_3531 - 1.15))), E_3527, i_3521);
}
}
}
}
InvokeC(GetK(rings_1940, (GetC(fr_3520, "ri", ref _ic3533[989]) is var _t3550 && Truthy(_t3550) ? _t3550 : ((V)(1D)))), "setAttribute", ref _mc3551[408], ((V)("opacity")), ((V)((LtN(dy_3529, (-12D)) ? 0D : 0.85))));
} else {
double pw_3552 = 0;
E_3527 = Lit(ref _sh[170], _ln[170], ((V)(Max(0D, (1D - (Max(0D, (u_3531 - 2D)) * 0.3))))));
if (Truthy(BIG_1947)) {
double D2_3553 = 0;
double GU_3554 = 0;
D2_3553 = (ToNum(sd_3524) * 34D);
GU_3554 = Max(1.2, (((CD_2008 - CR1_2005) + 0.06) + 0.45));
if ((u_3531 < 0.35)) {
double a_3555 = 0;
double e_3556 = 0;
a_3555 = (u_3531 / 0.35);
e_3556 = (1D - ((1D - a_3555) * (1D - a_3555)));
dx_3528 = ((V)((D2_3553 * e_3556)));
dy_3529 = ((V)(((-26D) * FdLibm.Sin((a_3555 * System.Math.PI)))));
rot_3530 = ((V)(((ToNum(sd_3524) * 86D) * e_3556)));
Object_assign(E_3527, Lit(ref _sh[171], _ln[171], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3531 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3531 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3531 < GU_3554)) {
double q_3557 = 0;
q_3557 = (u_3531 - 0.35);
dx_3528 = ((V)(D2_3553));
rot_3530 = ((V)((ToNum(sd_3524) * (86D + ((7D * FdLibm.Exp(((-q_3557) * 9D))) * FdLibm.Cos((q_3557 * 30D)))))));
Object_assign(E_3527, Lit(ref _sh[172], _ln[172], ((V)(((q_3557 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3557 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3557 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3557 * 3D))))), ((V)(0.05))));
} else {
if ((u_3531 < (GU_3554 + 0.35))) {
double a_3558 = 0;
double e_3559 = 0;
a_3558 = ((u_3531 - GU_3554) / 0.35);
e_3559 = ((a_3558 * a_3558) * (3D - (2D * a_3558)));
dx_3528 = ((V)(D2_3553));
rot_3530 = ((V)(((ToNum(sd_3524) * 86D) * (1D - e_3559))));
dy_3529 = ((V)(((-20D) * FdLibm.Sin((a_3558 * System.Math.PI)))));
Object_assign(E_3527, Lit(ref _sh[173], _ln[173], ((V)(0.5)), ((V)((120D + (50D * a_3558)))), ((V)((120D + (50D * a_3558)))), ((V)(((a_3558 < 0.5) ? (-0.1) : (0.12 * (1D - a_3558)))))));
} else {
if ((u_3531 < (GU_3554 + 0.9))) {
dx_3528 = ((V)(D2_3553));
Call(shakeOff_2045, V.Undef, fr_3520, ((V)(((u_3531 - GU_3554) - 0.35))), E_3527);
} else {
dx_3528 = ((V)(D2_3553));
Call(laugh_2046, V.Undef, fr_3520, ((V)(((u_3531 - GU_3554) - 0.9))), E_3527, i_3521);
if (!(Truthy(GetC(fr_3520, "said", ref _ic3533[990])))) {
SetC(fr_3520, "said", ((V)(1D)), ref _ic3533[991]);
InvokeC(BIGs_1960, "say", ref _mc3551[409], Add(GetC(fr_3520, "x", ref _ic3533[992]), ((V)(D2_3553))), ((V)((ToNum(GetC(fr_3520, "y", ref _ic3533[993])) - 150D))), ((V)((Truthy(i_3521) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3520, "knock", ref _ic3533[994]))) {
double F_3560 = 0;
double D2_3561 = 0;
F_3560 = 0.5;
D2_3561 = (ToNum(sd_3524) * (20D + (40D * ToNum(k_1913))));
if ((u_3531 < F_3560)) {
double a_3562 = 0;
a_3562 = (u_3531 / F_3560);
dx_3528 = ((V)((D2_3561 * (1D - ((1D - a_3562) * (1D - a_3562))))));
dy_3529 = ((V)(((((-(30D + (30D * ToNum(k_1913)))) * 4D) * a_3562) * (1D - a_3562))));
rot_3530 = ((V)(((ToNum(sd_3524) * 22D) * FdLibm.Sin((a_3562 * System.Math.PI)))));
Object_assign(E_3527, Lit(ref _sh[174], _ln[174], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3531 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3531 * 35D)))))), ((V)(((ToNum(sd_3524) * 260D) * a_3562))), ((V)((-0.3)))));
} else {
double q_3563 = 0;
q_3563 = (u_3531 - F_3560);
dx_3528 = ((V)(D2_3561));
if ((q_3563 < 0.45)) {
Object_assign(E_3527, Lit(ref _sh[175], _ln[175], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3563) * 9D))) * FdLibm.Cos((q_3563 * 30D))) + 0.04))), ((V)(((ToNum(sd_3524) * 260D) * Max(0D, (1D - (q_3563 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3563 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3563 < 1D)) {
double g_3564 = 0;
g_3564 = (q_3563 - 0.45);
Object_assign(E_3527, ((g_3564 < 0.15) ? Lit(ref _sh[176], _ln[176], ((V)((1D - (g_3564 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3564 < 0.42) ? Lit(ref _sh[177], _ln[177], ((V)((20D * FdLibm.Sin((((g_3564 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[178], _ln[178], ((V)((0.18 * (1D - ((g_3564 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3563 < 1.55)) {
Call(shakeOff_2045, V.Undef, fr_3520, ((V)((q_3563 - 1D))), E_3527);
} else {
Call(laugh_2046, V.Undef, fr_3520, ((V)((q_3563 - 1.55))), E_3527, i_3521);
}
}
}
}
} else {
double D2_3565 = 0;
D2_3565 = (ToNum(sd_3524) * (10D + (14D * ToNum(k_1913))));
if ((u_3531 < 0.1)) {
dx_3528 = ((V)((((D2_3565 * 0.4) * u_3531) / 0.1)));
Object_assign(E_3527, Lit(ref _sh[179], _ln[179], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3524))))));
} else {
if ((u_3531 < 0.6)) {
double a_3566 = 0;
a_3566 = ((u_3531 - 0.1) / 0.5);
dx_3528 = ((V)((D2_3565 * (0.4 + (0.6 * (1D - ((1D - a_3566) * (1D - a_3566))))))));
Object_assign(E_3527, Lit(ref _sh[180], _ln[180], ((V)((8D * FdLibm.Sin((Min(1D, (a_3566 * 1.6)) * System.Math.PI))))), ((V)(((a_3566 < 0.3) ? (-0.12) : (0.1 * (1D - a_3566))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3524)) * (1D - a_3566)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3531 < 1.15)) {
dx_3528 = ((V)(D2_3565));
Call(shakeOff_2045, V.Undef, fr_3520, ((V)((u_3531 - 0.6))), E_3527);
} else {
dx_3528 = ((V)(D2_3565));
Call(laugh_2046, V.Undef, fr_3520, ((V)((u_3531 - 1.15))), E_3527, i_3521);
}
}
}
}
}
pw_3552 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3531 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1913))));
Call(at_1958, V.Undef, GetC(fr_3520, "pud", ref _ic3533[995]), Add(GetC(fr_3520, "x", ref _ic3533[996]), ((V)((ToNum(dx_3528) * 0.5)))), Add(GetC(fr_3520, "y", ref _ic3533[997]), ((V)(2D))), ((V)(((8D + (34D * pw_3552)) / 50D))), ((V)(((2D + (6D * pw_3552)) / 10D))));
}
}
if (Truthy(((GetC(fr_3520, "wetOn", ref _ic3533[998]) is var _t3567 && !Truthy(_t3567) ? _t3567 : ((u_3531 >= 0D) ? V.True : V.False)) is var _t3568 && !Truthy(_t3568) ? _t3568 : ((CV_1971 < 1D) ? V.True : V.False)))) {
V w2_3569 = default;
w2_3569 = Call(cl_18, V.Undef, ((V)((u_3531 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3520, "slap", ref _ic3533[999]), "setAttribute", ref _mc3551[410], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3569))) * ((u_3531 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3520, "slap", ref _ic3533[1002]), "setAttribute", ref _mc3551[411], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3520, "x", ref _ic3533[1000]), dx_3528))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3520, "y", ref _ic3533[1001]), dy_3529)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3569))))))).S(")").End())));
}
{
V PR_3570 = default;
PR_3570 = InvokeC(pre_1959, "friend", ref _mc3551[412], fr_3520, i_3521, t_3445, dt_3444);
if (Truthy(PR_3570)) {
V w_3571 = default;
V M_3572 = default;
w_3571 = GetC(PR_3570, "w", ref _ic3533[1003]);
M_3572 = NewObj(0).V;
{
foreach (V _k3573 in ForInKeys(GetC(PR_3570, "E", ref _ic3533[1004]))) {
V kk_3574 = default;
kk_3574 = _k3573;
SetK(M_3572, kk_3574, ((V)((ToNum(GetK(GetC(PR_3570, "E", ref _ic3533[1005]), kk_3574)) * (1D - ToNum(w_3571))))));
}
}
{
foreach (V _k3575 in ForInKeys(E_3527)) {
V kk_3576 = default;
kk_3576 = _k3575;
SetK(M_3572, kk_3576, Add((GetK(M_3572, kk_3576) is var _t3577 && Truthy(_t3577) ? _t3577 : ((V)(0D))), ((V)((ToNum(GetK(E_3527, kk_3576)) * ToNum(w_3571))))));
}
}
E_3527 = M_3572;
dx_3528 = Call(lerp_19, V.Undef, GetC(PR_3570, "dx", ref _ic3533[1006]), dx_3528, w_3571);
dy_3529 = Call(lerp_19, V.Undef, GetC(PR_3570, "dy", ref _ic3533[1007]), dy_3529, w_3571);
rot_3530 = Call(lerp_19, V.Undef, GetC(PR_3570, "rot", ref _ic3533[1008]), rot_3530, w_3571);
}
}
if (Truthy((BIGs_1960 is var _t3578 && !Truthy(_t3578) ? _t3578 : InvokeC(BIGs_1960, "own", ref _mc3551[413], fr_3520, t_3445)))) {
return default;
}
SetC(fr_3520, "dx", dx_3528, ref _ic3533[1009]);
InvokeC(c_3523, "pose", ref _mc3551[414], E_3527);
InvokeC(c_3523, "rot", ref _mc3551[415], rot_3530, ((V)(50D)), ((V)(92D)));
InvokeC(c_3523, "set", ref _mc3551[416], Add(GetC(fr_3520, "x", ref _ic3533[1010]), dx_3528), Add(GetC(fr_3520, "y", ref _ic3533[1011]), dy_3529), GetC(fr_3520, "size", ref _ic3533[1012]));
return default;
}, 2, "", true));
if (Truthy(((hit_1961 is var _t3579 && !Truthy(_t3579) ? _t3579 : (((ToNum(t_3445) - ToNum(hitAt_1952)) > Max(3300D, ((POP_1976 + ((CV_1971 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3580 && !Truthy(_t3580) ? _t3580 : (!(Truthy(GetC(st_850, "done", ref _ic3459[1013]))) ? V.True : V.False)))) {
SetC(st_850, "done", ((V)(1D)), ref _ic3459[1014]);
Call(pace_855, V.Undef, ((V)(6D)), ((V)(2D)));
InvokeC(ctx_752, "finish", ref _mc3453[418], Lit(ref _sh[181], _ln[181], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1914))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_850, "top", ref _ic3459[1015])))).S(" \u00b7 ").V(GetC(st_850, "boosts", ref _ic3459[1016])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__873, V.Undef, dt_3444, t_3445);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_871 = Fn((V _self3581, int _argc3582, V dt_3588, V t_3589, V _a3586, V _a3587, V[] _rest3583) => {
MC[] _mc3603 = _mc;
IC[] _ic3602 = _ic;
V fly_3590 = default;
V fk_3591 = default;
V A_3592 = default;
V B_3593 = default;
Tup ct_3594 = default;
double sx_3595 = 0;
double sy_3596 = 0;
Tup cam_3597 = default;
double fw_3598 = 0;
V zz_3599 = default;
V tr_3600 = default;
V gv_3601 = default;
if (_self3581.IsNullish) _self3581 = GlobalV;
fly_3590 = (SEqS(GetC(st_850, "phase", ref _ic3602[1017]), "fly") ? V.True : V.False);
fk_3591 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_850, "v", ref _ic3602[1018])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_850, "z", ((V)(Z0_843)), ref _ic3602[1019]);
SetC(st_850, "lc", ((V)(0D)), ref _ic3602[1020]);
if (!(Truthy(fly_3590))) {
SetC(st_850, "sc", GetC(st_850, "s", ref _ic3602[1021]), ref _ic3602[1022]);
} else {
SetC(st_850, "sc", Call(lerp_19, V.Undef, GetC(st_850, "sc", ref _ic3602[1023]), Add(LEN_57, ((V)(30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3588)) * 3D)))))), ref _ic3602[1024]);
}
A_3592 = (Truthy(fly_3590) ? C0_839 : RIDE0_841);
B_3593 = (Truthy(fly_3590) ? C1_840 : RIDE1_842);
ct_3594 = new Tup(Call(lerp_19, V.Undef, GetI(A_3592, 0), GetI(B_3593, 0), fk_3591), Call(lerp_19, V.Undef, GetI(A_3592, 1), GetI(B_3593, 1), fk_3591));
SetC(st_850, "cx", Call(lerp_19, V.Undef, GetC(st_850, "cx", ref _ic3602[1025]), ct_3594.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3588)) * 2.5)))))), ref _ic3602[1026]);
SetC(st_850, "cy", Call(lerp_19, V.Undef, GetC(st_850, "cy", ref _ic3602[1027]), ct_3594.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3588)) * 2.5)))))), ref _ic3602[1028]);
sx_3595 = 0D;
sy_3596 = 0D;
if (GtN(GetC(st_850, "shake", ref _ic3602[1029]), 0.2)) {
sx_3595 = (((ToNum(InvokeC(GV("Math", ref _ic3602[1030]), "random", ref _mc3603[419])) - 0.5) * 2D) * ToNum(GetC(st_850, "shake", ref _ic3602[1031])));
sy_3596 = (((ToNum(InvokeC(GV("Math", ref _ic3602[1032]), "random", ref _mc3603[420])) - 0.5) * 2D) * ToNum(GetC(st_850, "shake", ref _ic3602[1033])));
OpSetC(st_850, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3588)) * 7D)))), ref _ic3602[1034]);
}
if (((SEqS(GetC(st_850, "phase", ref _ic3602[1035]), "ride") || SEqS(GetC(st_850, "phase", ref _ic3602[1036]), "ramp")) && GtN(GetC(st_850, "v", ref _ic3602[1037]), 62D))) {
double a_3604 = 0;
a_3604 = (((ToNum(GetC(st_850, "v", ref _ic3602[1038])) - 62D) / 45D) * 1.4);
sx_3595 = (sx_3595 + ((ToNum(InvokeC(GV("Math", ref _ic3602[1039]), "random", ref _mc3603[421])) - 0.5) * a_3604));
sy_3596 = (sy_3596 + ((ToNum(InvokeC(GV("Math", ref _ic3602[1040]), "random", ref _mc3603[422])) - 0.5) * a_3604));
}
SetC(st_850, "hc", Call(lerp_19, V.Undef, (GetC(st_850, "hc", ref _ic3602[1041]) is var _t3605 && Truthy(_t3605) ? _t3605 : ((V)(0D))), ((V)((SEqS(GetC(st_850, "phase", ref _ic3602[1043]), "ride") ? (0.7 * ToNum(GetC(st_850, "ha", ref _ic3602[1042]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3588)) * 12D)))))), ref _ic3602[1044]);
cam_3597 = CallT(Wp_29, V.Undef, GetC(st_850, "sc", ref _ic3602[1045]), GetC(st_850, "lc", ref _ic3602[1046]), Add(((V)((ToNum(Call(HS_64, V.Undef, GetC(st_850, "sc", ref _ic3602[1047]))) - (0.15 * SH_48)))), GetC(st_850, "hc", ref _ic3602[1048])));
fw_3598 = (58D * ToNum((GetC(st_850, "sur", ref _ic3602[1049]) is var _t3606 && Truthy(_t3606) ? _t3606 : ((V)(0D)))));
SetC(st_850, "tx", ((V)((ToNum(Add(Add(GetC(st_850, "cx", ref _ic3602[1050]), ((V)(sx_3595))), ((V)((ToNum(F_26.Get(0)) * fw_3598))))) - (ToNum(GetC(st_850, "z", ref _ic3602[1051])) * ToNum(cam_3597.Get(0)))))), ref _ic3602[1052]);
SetC(st_850, "ty", ((V)((ToNum(Add(Add(GetC(st_850, "cy", ref _ic3602[1053]), ((V)(sy_3596))), ((V)((ToNum(F_26.Get(1)) * fw_3598))))) - (ToNum(GetC(st_850, "z", ref _ic3602[1054])) * ToNum(cam_3597.Get(1)))))), ref _ic3602[1055]);
zz_3599 = InvokeC(GetC(st_850, "z", ref _ic3602[1056]), "toFixed", ref _mc3603[423], ((V)(5D)));
tr_3600 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3599).S(" 0 0 ").V(zz_3599).S(" ").V(Call(r2_20, V.Undef, GetC(st_850, "tx", ref _ic3602[1057]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_850, "ty", ref _ic3602[1058]))).S(")").End()));
InvokeC(wB_764, "setAttribute", ref _mc3603[424], ((V)("transform")), tr_3600);
InvokeC(wF_773, "setAttribute", ref _mc3603[425], ((V)("transform")), tr_3600);
InvokeC(wL_759, "setAttribute", ref _mc3603[426], ((V)("transform")), tr_3600);
gv_3601 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_64, V.Undef, GetC(st_850, "sc", ref _ic3602[1059]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3601, GetC(st_850, "gv", ref _ic3602[1060]))) {
SetC(st_850, "gv", gv_3601, ref _ic3602[1061]);
SetC(GetC(skyR_763, "style", ref _ic3602[1062]), "display", ((V)((GeN(gv_3601, 1D) ? "none" : ""))), ref _ic3602[1063]);
InvokeC(skyR_763, "setAttribute", ref _mc3603[427], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3601))))));
SetC(GetC(wL_759, "style", ref _ic3602[1064]), "display", ((V)((LeN(gv_3601, 0D) ? "none" : ""))), ref _ic3602[1065]);
SetC(GetC(gLawnNear_778, "style", ref _ic3602[1066]), "display", ((V)((LeN(gv_3601, 0D) ? "none" : ""))), ref _ic3602[1067]);
InvokeC(gLawnNear_778, "setAttribute", ref _mc3603[428], ((V)("opacity")), gv_3601);
}
Call(ensure_806, V.Undef, GetC(st_850, "sc", ref _ic3602[1068]), GetC(st_850, "z", ref _ic3602[1069]));
Call(feed_815, V.Undef, GetC(st_850, "sc", ref _ic3602[1070]), GetC(st_850, "z", ref _ic3602[1071]));
return default;
}, 2, "camera", false);
place_872 = Fn((V _self3607, int _argc3608, V t_3614, V dt_3615, V _a3612, V _a3613, V[] _rest3609) => {
MC[] _mc3626 = _mc;
IC[] _ic3625 = _ic;
V gh_3616 = default;
V gp_3617 = default;
double air_3618 = 0;
V ride_3619 = default;
double bob_3620 = 0;
Tup p_3621 = default;
double nB_3622 = 0;
double nI_3623 = 0;
double nN_3624 = 0;
if (_self3607.IsNullish) _self3607 = GlobalV;
gh_3616 = (SEqS(GetC(st_850, "phase", ref _ic3625[1075]), "fly") ? (Lt(GetC(st_850, "s", ref _ic3625[1073]), LEN_57) ? Call(HS_64, V.Undef, GetC(st_850, "s", ref _ic3625[1072])) : ((V)(0D))) : Call(HS_64, V.Undef, GetC(st_850, "s", ref _ic3625[1074])));
gp_3617 = Call(Wp_29, V.Undef, GetC(st_850, "s", ref _ic3625[1076]), GetC(st_850, "l", ref _ic3625[1077]), gh_3616);
air_3618 = (ToNum(GetC(st_850, "h", ref _ic3625[1078])) - ToNum(gh_3616));
InvokeC(meSh_783, "setAttribute", ref _mc3626[429], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3617)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3625[1079])).S(") scale(").V(Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)((1D - (air_3618 / 300D)))), ((V)(0.5)), ((V)(1D))))).S(" 1)").End())));
InvokeC(meSh_783, "setAttribute", ref _mc3626[430], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3618 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
riderD_785 = Add(CallT(Wp_29, V.Undef, GetC(st_850, "s", ref _ic3625[1080]), GetC(st_850, "l", ref _ic3625[1081]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3627 in new JsIter(stands_784)) {
V o_3628 = default;
o_3628 = _k3627;
V fr_3629 = default;
fr_3629 = (Gt(GetC(o_3628, "d", ref _ic3625[1082]), riderD_785) ? V.True : V.False);
if (!SEq(fr_3629, GetC(o_3628, "fr", ref _ic3625[1083]))) {
Call(sortIn_786, V.Undef, o_3628, fr_3629);
}
}
}
ride_3619 = ((SEqS(GetC(st_850, "phase", ref _ic3625[1084]), "ride") || SEqS(GetC(st_850, "phase", ref _ic3625[1085]), "ramp")) ? V.True : V.False);
bob_3620 = (Truthy((ride_3619 is var _t3630 && !Truthy(_t3630) ? _t3630 : (LeN(GetC(st_850, "ha", ref _ic3625[1087]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3614) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_850, "v", ref _ic3625[1086])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3621 = CallT(scr_851, V.Undef, GetC(st_850, "s", ref _ic3625[1088]), GetC(st_850, "l", ref _ic3625[1089]), GetC(st_850, "h", ref _ic3625[1090]));
InvokeC(me_838, "set", ref _mc3626[431], p_3621.Get(0), Add(p_3621.Get(1), ((V)(((5D + bob_3620) * ToNum(GetC(st_850, "z", ref _ic3625[1091])))))), ((V)((K_52 * ToNum(GetC(st_850, "z", ref _ic3625[1092]))))));
InvokeC(me_838, "rot", ref _mc3626[432], (SEqS(GetC(st_850, "phase", ref _ic3625[1100]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_850, "vh", ref _ic3625[1093]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_850, "phase", ref _ic3625[1099]), "ramp") ? (((-(ToNum(Call(HS_64, V.Undef, GetC(st_850, "s", ref _ic3625[1094]))) - SH_48)) / RH_47) * 16D) : (((SEqS(GetC(st_850, "phase", ref _ic3625[1096]), "ride") && GtN(GetC(st_850, "s", ref _ic3625[1097]), SD0_54)) && LtN(GetC(st_850, "s", ref _ic3625[1098]), DS1_63)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_850, "s", ref _ic3625[1095])) - SD0_54)) / (DS1_63 - SD0_54)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_850, "phase", ref _ic3625[1101]), "fly") && GeN(GetC(st_850, "lipV", ref _ic3625[1102]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3619 is var _t3631 && !Truthy(_t3631) ? _t3631 : (LeN(GetC(st_850, "ha", ref _ic3625[1103]), 1D) ? V.True : V.False)) is var _t3632 && !Truthy(_t3632) ? _t3632 : (GtN(GetC(st_850, "v", ref _ic3625[1104]), 42D) ? V.True : V.False)))) {
OpSetC(st_850, "trail", 1, dt_3615, ref _ic3625[1105]);
if (LeN(GetC(st_850, "trail", ref _ic3625[1106]), 0D)) {
Tup q_3633 = default;
SetC(st_850, "trail", ((V)((GtN(GetC(st_850, "v", ref _ic3625[1108]), 85D) ? 0.045 : (GtN(GetC(st_850, "v", ref _ic3625[1107]), 65D) ? 0.056 : 0.07)))), ref _ic3625[1109]);
q_3633 = CallT(scr_851, V.Undef, ((V)((ToNum(GetC(st_850, "s", ref _ic3625[1110])) - 14D))), GetC(st_850, "l", ref _ic3625[1111]), GetC(st_850, "h", ref _ic3625[1112]));
Invoke(ctx_752, "burst", q_3633.Get(0), ((V)((ToNum(q_3633.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_850, "v", ref _ic3625[1113]), 80D) ? 1D : 0D)) + (GtN((GetC(st_850, "nitro", ref _ic3625[1114]) is var _t3634 && Truthy(_t3634) ? _t3634 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[182], _ln[182], ((V)((60D + (ToNum(GetC(st_850, "v", ref _ic3625[1115])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
Call(goldGlow_814, V.Undef, t_3614, dt_3615);
nB_3622 = (ToNum((GetC(st_850, "nitro", ref _ic3625[1116]) is var _t3635 && Truthy(_t3635) ? _t3635 : ((V)(0D)))) * ToNum((GetC(st_850, "nk", ref _ic3625[1117]) is var _t3636 && Truthy(_t3636) ? _t3636 : ((V)(0D)))));
nI_3623 = (Truthy(ride_3619) ? Max(nB_3622, (1.5 * ToNum(GetC(st_850, "sur", ref _ic3625[1118])))) : 0D);
nN_3624 = (GtN(GetC(st_850, "sur", ref _ic3625[1119]), 0.02) ? 16D : 9D);
if ((nI_3623 > 0.02)) {
V nO_3637 = default;
if (!(Truthy(GetC(st_850, "nS", ref _ic3625[1120])))) {
SetC(st_850, "nS", Arr(), ref _ic3625[1121]);
}
while (LtN(GetLen(GetC(st_850, "nS", ref _ic3625[1122])), 16D)) {
PushC(GetC(st_850, "nS", ref _ic3625[1127]), ref _mc3626[436], Lit(ref _sh[183], _ln[183], Add(Add(GetC(st_850, "s", ref _ic3625[1123]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3625[1124]), "random", ref _mc3626[433])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3625[1125]), "random", ref _mc3626[434])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3625[1126]), "random", ref _mc3626[435])) * 90D))))));
}
nO_3637 = Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, Max((nB_3622 * 1.6), (ToNum(GetC(st_850, "sur", ref _ic3625[1128])) * 1.1)))))));
InvokeC(GetC(st_850, "nS", ref _ic3625[1151]), "forEach", ref _mc3626[442], Fn((V _arrowThis3646, int _argc3638, V q_3644, V i_3645, V _a3642, V _a3643, V[] _rest3639) => {
MC[] _mc3651 = _mc;
IC[] _ic3652 = _ic;
Tup a_3647 = default;
Tup b_3648 = default;
double ex_3649 = 0;
double ey_3650 = 0;
if (GeN(i_3645, nN_3624)) {
InvokeC(GetK(nStreak_830, i_3645), "setAttribute", ref _mc3651[437], ((V)("opacity")), ((V)(0D)));
return default;
}
OpSetC(q_3644, "s", 1, ((V)((((ToNum(Add(GetC(st_850, "v", ref _ic3652[1129]), ((V)((60D * ToNum(GetC(st_850, "sur", ref _ic3652[1130]))))))) * KV_40) * 0.9) * ToNum(dt_3615)))), ref _ic3652[1131]);
if ((LtN(GetC(q_3644, "s", ref _ic3652[1132]), (ToNum(GetC(st_850, "s", ref _ic3652[1133])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3644, "l", ref _ic3652[1134])) - ToNum(GetC(st_850, "l", ref _ic3652[1135])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3644, "s", ref _ic3652[1136])) - ToNum(GetC(st_850, "s", ref _ic3652[1137])))) < 60D)))) {
SetC(q_3644, "s", Add(Add(GetC(st_850, "s", ref _ic3652[1138]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3652[1139]), "random", ref _mc3651[438])) * 450D)))), ref _ic3652[1140]);
SetC(q_3644, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3652[1141]), "random", ref _mc3651[439])) * 2D) - 1D) * 0.92))), ref _ic3652[1142]);
}
a_3647 = CallT(scr_851, V.Undef, GetC(q_3644, "s", ref _ic3652[1143]), GetC(q_3644, "l", ref _ic3652[1144]), Add(Call(HS_64, V.Undef, GetC(q_3644, "s", ref _ic3652[1145])), ((V)(1D))));
b_3648 = CallT(scr_851, V.Undef, Add(GetC(q_3644, "s", ref _ic3652[1146]), ((V)((ToNum(GetC(q_3644, "n", ref _ic3652[1147])) * (0.6 + nI_3623))))), GetC(q_3644, "l", ref _ic3652[1148]), Add(Call(HS_64, V.Undef, Add(GetC(q_3644, "s", ref _ic3652[1149]), GetC(q_3644, "n", ref _ic3652[1150]))), ((V)(1D))));
ex_3649 = (ToNum(b_3648.Get(0)) - ToNum(a_3647.Get(0)));
ey_3650 = (ToNum(b_3648.Get(1)) - ToNum(a_3647.Get(1)));
InvokeC(GetK(nStreak_830, i_3645), "setAttribute", ref _mc3651[440], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, a_3647.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3647.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ey_3650, ex_3649) * 57.2958))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((Hypot(ex_3649, ey_3650) / 100D))))).S(" 1)").End())));
InvokeC(GetK(nStreak_830, i_3645), "setAttribute", ref _mc3651[441], ((V)("opacity")), nO_3637);
return default;
}, 2, "", true));
SetC(st_850, "nOn", ((V)(1D)), ref _ic3625[1152]);
} else {
if (Truthy(GetC(st_850, "nOn", ref _ic3625[1153]))) {
SetC(st_850, "nOn", ((V)(0D)), ref _ic3625[1154]);
InvokeC(nStreak_830, "forEach", ref _mc3626[444], Fn((V _arrowThis3660, int _argc3653, V e_3659, V _a3656, V _a3657, V _a3658, V[] _rest3654) => {
MC[] _mc3661 = _mc;
return InvokeC(e_3659, "setAttribute", ref _mc3661[443], ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
}
if (Truthy((ride_3619 is var _t3662 && !Truthy(_t3662) ? _t3662 : ((GtN(GetC(st_850, "boostT", ref _ic3625[1155]), 0D) || GtN(GetC(st_850, "sur", ref _ic3625[1156]), 0.15)) ? V.True : V.False)))) {
OpSetC(st_850, "sparkT", 1, dt_3615, ref _ic3625[1157]);
if (LeN(GetC(st_850, "sparkT", ref _ic3625[1158]), 0D)) {
Tup q_3663 = default;
SetC(st_850, "sparkT", ((V)((GtN(GetC(st_850, "boostT", ref _ic3625[1160]), 0D) ? 0.05 : (0.05 / ToNum(GetC(st_850, "sur", ref _ic3625[1159])))))), ref _ic3625[1161]);
q_3663 = CallT(scr_851, V.Undef, ((V)((ToNum(GetC(st_850, "s", ref _ic3625[1162])) - 10D))), GetC(st_850, "l", ref _ic3625[1163]), Add(GetC(st_850, "h", ref _ic3625[1164]), ((V)(20D))));
Invoke(ctx_752, "burst", q_3663.Get(0), q_3663.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[184], _ln[184], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__873 = Fn((V _self3664, int _argc3665, V dt_3671, V t_3672, V _a3669, V _a3670, V[] _rest3666) => {
MC[] _mc3680 = _mc;
IC[] _ic3679 = _ic;
V v_3673 = default;
V go_3674 = default;
V sk_3675 = default;
double spd_3676 = 0;
double n_3677 = 0;
Tup me0_3678 = default;
if (_self3664.IsNullish) _self3664 = GlobalV;
v_3673 = GetC(st_850, "v", ref _ic3679[1165]);
Call(meter_829, V.Undef, v_3673);
SetC(GetC(hud_782, "style", ref _ic3679[1167]), "opacity", ((V)((SEqS(GetC(st_850, "phase", ref _ic3679[1166]), "ready") ? 0D : 1D))), ref _ic3679[1168]);
if ((SEqS(GetC(st_850, "phase", ref _ic3679[1169]), "ride") || SEqS(GetC(st_850, "phase", ref _ic3679[1170]), "ramp"))) {
InvokeC(ctx_752, "timer", ref _mc3680[445], ((V)(JsStrBuf.Begin().N(Max(0D, (System.Math.Ceiling(((ToNum(LEN_57) - ToNum(GetC(st_850, "s", ref _ic3679[1171]))) / 144D)) * 10D))).S(" m").End())));
} else {
if ((SEqS(GetC(st_850, "phase", ref _ic3679[1172]), "ready") || SEqS(GetC(st_850, "phase", ref _ic3679[1173]), "pool"))) {
InvokeC(ctx_752, "timer", ref _mc3680[446], ((V)("")));
}
}
if (SEqS(GetC(st_850, "phase", ref _ic3679[1174]), "pool")) {
return default;
}
go_3674 = (((SEqS(GetC(st_850, "phase", ref _ic3679[1175]), "ride") || SEqS(GetC(st_850, "phase", ref _ic3679[1176]), "ramp")) || SEqS(GetC(st_850, "phase", ref _ic3679[1177]), "fly")) ? V.True : V.False);
sk_3675 = (Truthy(go_3674) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3673) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3676 = (((ToNum(v_3673) * KV_40) * ToNum(GetC(st_850, "z", ref _ic3679[1178]))) * 1.7);
n_3677 = Round((6D + (12D * ToNum(sk_3675))));
me0_3678 = CallT(scr_851, V.Undef, GetC(st_850, "s", ref _ic3679[1179]), GetC(st_850, "l", ref _ic3679[1180]), Add(GetC(st_850, "h", ref _ic3679[1181]), ((V)(30D))));
InvokeC(lines_832, "forEach", ref _mc3680[454], Fn((V _arrowThis3689, int _argc3681, V q_3687, V i_3688, V _a3685, V _a3686, V[] _rest3682) => {
MC[] _mc3693 = _mc;
IC[] _ic3692 = _ic;
V on_3690 = default;
double len_3691 = 0;
on_3690 = ((LtN(i_3688, n_3677) && GtN(sk_3675, 0D)) ? V.True : V.False);
OpSetC(q_3687, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3676) * ToNum(dt_3671)) * ToNum(GetC(q_3687, "n", ref _ic3692[1182]))))), ref _ic3692[1183]);
OpSetC(q_3687, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3676) * ToNum(dt_3671)) * ToNum(GetC(q_3687, "n", ref _ic3692[1184]))))), ref _ic3692[1185]);
if ((((LtN(GetC(q_3687, "x", ref _ic3692[1186]), (-120D)) || LtN(GetC(q_3687, "y", ref _ic3692[1187]), (-120D))) || Gt(GetC(q_3687, "x", ref _ic3692[1188]), Add(W_755, ((V)(200D))))) || Gt(GetC(q_3687, "y", ref _ic3692[1189]), Add(H_756, ((V)(200D)))))) {
if (Truthy(GetC(q_3687, "near", ref _ic3692[1190]))) {
SetC(q_3687, "x", Add(Add(me0_3678.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3692[1191]), "random", ref _mc3693[447])) * 160D)))), ref _ic3692[1192]);
SetC(q_3687, "y", ((V)(((ToNum(me0_3678.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3692[1193]), "random", ref _mc3693[448])) * 80D)))), ref _ic3692[1194]);
} else {
SetC(q_3687, "x", ((V)((ToNum(W_755) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3692[1195]), "random", ref _mc3693[449])) * 0.9))))), ref _ic3692[1196]);
SetC(q_3687, "y", ((V)((ToNum(H_756) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3692[1197]), "random", ref _mc3693[450])) * 1.05))))), ref _ic3692[1198]);
if (((Lt(GetC(q_3687, "x", ref _ic3692[1199]), W_755) && Lt(GetC(q_3687, "y", ref _ic3692[1200]), H_756)) && LtN(InvokeC(GV("Math", ref _ic3692[1201]), "random", ref _mc3693[451]), 0.6))) {
SetC(q_3687, "x", Add(W_755, ((V)(20D))), ref _ic3692[1202]);
}
}
}
len_3691 = ((24D + (120D * ToNum(sk_3675))) * ToNum(GetC(q_3687, "n", ref _ic3692[1203])));
InvokeC(GetC(q_3687, "e", ref _ic3692[1206]), "setAttribute", ref _mc3693[452], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3687, "x", ref _ic3692[1204]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3687, "y", ref _ic3692[1205]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3691))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3691))))).End())));
InvokeC(GetC(q_3687, "e", ref _ic3692[1208]), "setAttribute", ref _mc3693[453], ((V)("opacity")), (Truthy(on_3690) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3687, "near", ref _ic3692[1207])) ? 0.85 : 0.6) * ToNum(sk_3675))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3694 = default;
V NOTUBE_3695 = default;
mk0_3694 = GetC(ctx_752, "creature", ref _ic3696[1209]);
NOTUBE_3695 = Fn((V _arrowThis3704, int _argc3697, V I_3703, V _a3700, V _a3701, V _a3702, V[] _rest3698) => {
IC[] _ic3711 = _ic;
V D_3705 = default;
V SMf_3706 = default;
double RT_3707 = 0;
V kx_3708 = default;
double pawY_3709 = 0;
V last_3710 = default;
D_3705 = (I_3703 is var _t3712 && !Truthy(_t3712) ? _t3712 : GetC(I_3703, "D", ref _ic3711[1210]));
if (Truthy((((!(Truthy(D_3705)) || !(Truthy(GetC(D_3705, "arms", ref _ic3711[1211])))) ? V.True : V.False) is var _t3713 && Truthy(_t3713) ? _t3713 : GetC(D_3705, "wing", ref _ic3711[1212])))) {
return V.Null;
}
SMf_3706 = Fn((V _arrowThis3721, int _argc3714, V x_3720, V _a3717, V _a3718, V _a3719, V[] _rest3715) => {
x_3720 = ((V)(Max(0D, Min(1D, ToNum(x_3720)))));
return ((V)(((ToNum(x_3720) * ToNum(x_3720)) * (3D - (2D * ToNum(x_3720))))));
return default;
}, 1, "", true);
RT_3707 = 7.2;
kx_3708 = (Truthy(GetC(I_3703, "mapHand", ref _ic3711[1216])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3705, "arms", ref _ic3711[1213]), 0), "e", ref _ic3711[1214]), 0)))) / 18D)))) : (GetC(I_3703, "hkx", ref _ic3711[1215]) is var _t3722 && Truthy(_t3722) ? _t3722 : ((V)(1D))));
pawY_3709 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3705, "arms", ref _ic3711[1217]), 0), "e", ref _ic3711[1218]), 1), GetI(GetC(GetI(GetC(D_3705, "arms", ref _ic3711[1219]), 1), "e", ref _ic3711[1220]), 1))) / 2D);
last_3710 = NewObj(0).V;
return Fn((V _arrowThis3730, int _argc3723, V p_3729, V _a3726, V _a3727, V _a3728, V[] _rest3724) => {
MC[] _mc3743 = _mc;
IC[] _ic3732 = _ic;
V LP_3731 = default;
if (Truthy((GetC(I_3703, "E", ref _ic3732[1221]) is var _t3733 && !Truthy(_t3733) ? _t3733 : GetC(GetC(I_3703, "E", ref _ic3732[1222]), "armT", ref _ic3732[1223])))) {
InvokeC(GetC(GetC(I_3703, "E", ref _ic3732[1228]), "armT", ref _ic3732[1229]), "forEach", ref _mc3743[455], Fn((V _arrowThis3741, int _argc3734, V e_3740, V _a3737, V _a3738, V _a3739, V[] _rest3735) => {
IC[] _ic3742 = _ic;
if (!SEqS(GetC(GetC(e_3740, "style", ref _ic3742[1224]), "display", ref _ic3742[1225]), "none")) {
SetC(GetC(e_3740, "style", ref _ic3742[1226]), "display", ((V)("none")), ref _ic3742[1227]);
}
return default;
}, 1, "", true));
}
p_3729 = Object_assign(NewObj(0).V, (p_3729 is var _t3744 && Truthy(_t3744) ? _t3744 : NewObj(0).V));
LP_3731 = (GetC(I_3703, "lastP", ref _ic3732[1230]) is var _t3745 && Truthy(_t3745) ? _t3745 : NewObj(0).V);
InvokeC(GetC(D_3705, "arms", ref _ic3732[1243]), "forEach", ref _mc3743[457], Fn((V _arrowThis3753, int _argc3746, V a_3752, V _a3749, V _a3750, V _a3751, V[] _rest3747) => {
MC[] _mc3784 = _mc;
IC[] _ic3774 = _ic;
V Lf_3754 = default;
V kA_3755 = default;
V kX_3756 = default;
V kY_3757 = default;
double av_3758 = 0;
double wr_3759 = 0;
double ang_3760 = 0;
double cs_3761 = 0;
double sn_3762 = 0;
V px_3763 = default;
V py_3764 = default;
double vx_3765 = 0;
double vy_3766 = 0;
double cx_3767 = 0;
V cy_3768 = default;
double sx_3769 = 0;
V sy_3770 = default;
double dx_3771 = 0;
double dy_3772 = 0;
double L_3773 = 0;
Lf_3754 = (LtN(GetC(a_3752, "side", ref _ic3774[1231]), 0D) ? V.True : V.False);
kA_3755 = ((V)((Truthy(Lf_3754) ? "armL" : "armR")));
kX_3756 = ((V)((Truthy(Lf_3754) ? "hLx" : "hRx")));
kY_3757 = ((V)((Truthy(Lf_3754) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3729, kX_3756) is var _t3775 && Truthy(_t3775) ? _t3775 : GetK(p_3729, kY_3757)))) {
return default;
}
av_3758 = (ToNum(Add((GetK(p_3729, kA_3755) is var _t3776 && Truthy(_t3776) ? _t3776 : ((V)(0D))), (GetK(LP_3731, kA_3755) is var _t3777 && Truthy(_t3777) ? _t3777 : ((V)(0D))))) - ToNum((GetK(last_3710, kA_3755) is var _t3778 && Truthy(_t3778) ? _t3778 : ((V)(0D)))));
wr_3759 = H3779((System.Math.Abs(av_3758) / 45D));
ang_3760 = ((((Truthy(Lf_3754) ? av_3758 : (-av_3758)) + (((Truthy(Lf_3754) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3752, "e", ref _ic3774[1232]), 4))) * wr_3759)) * System.Math.PI) / 180D);
cs_3761 = FdLibm.Cos(ang_3760);
sn_3762 = FdLibm.Sin(ang_3760);
px_3763 = GetI(GetC(a_3752, "pivot", ref _ic3774[1233]), 0);
py_3764 = GetI(GetC(a_3752, "pivot", ref _ic3774[1234]), 1);
vx_3765 = (ToNum(GetI(GetC(a_3752, "e", ref _ic3774[1235]), 0)) - ToNum(px_3763));
vy_3766 = (ToNum(GetI(GetC(a_3752, "e", ref _ic3774[1236]), 1)) - ToNum(py_3764));
cx_3767 = (((ToNum(Add(px_3763, ((V)((vx_3765 * cs_3761))))) - (vy_3766 * sn_3762)) + (ToNum((GetC(I_3703, "ed", ref _ic3774[1237]) is var _t3780 && Truthy(_t3780) ? _t3780 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3703, "mapHand", ref _ic3774[1239])) ? ((ToNum(GetC(a_3752, "side", ref _ic3774[1238])) * 7D) * wr_3759) : 0D));
cy_3768 = Add(Add(py_3764, ((V)((vx_3765 * sn_3762)))), ((V)((vy_3766 * cs_3761))));
sx_3769 = (ToNum(px_3763) - (ToNum(GetC(a_3752, "side", ref _ic3774[1240])) * 1.2));
sy_3770 = Add(py_3764, ((V)(1.5)));
dx_3771 = (cx_3767 - sx_3769);
dy_3772 = (ToNum(cy_3768) - ToNum(sy_3770));
L_3773 = Hypot(dx_3771, dy_3772);
if ((L_3773 > RT_3707)) {
double f_3781 = 0;
double ox_3782 = 0;
double oy_3783 = 0;
f_3781 = (RT_3707 / L_3773);
ox_3782 = ((sx_3769 + (dx_3771 * f_3781)) - cx_3767);
oy_3783 = (ToNum(Add(sy_3770, ((V)((dy_3772 * f_3781))))) - ToNum(cy_3768));
SetK(p_3729, kX_3756, ((V)((ox_3782 / ToNum(kx_3708)))));
SetK(p_3729, kY_3757, ((V)((Truthy((GetC(I_3703, "mapHand", ref _ic3774[1241]) is var _t3785 && !Truthy(_t3785) ? _t3785 : GetC(I_3703, "toM", ref _ic3774[1242]))) ? (ToNum(GetI(InvokeC(I_3703, "toM", ref _mc3784[456], ((V)(0D)), ((V)((pawY_3709 + oy_3783)))), 1)) - 76D) : oy_3783))));
}
return default;
}, 1, "", true));
last_3710 = Lit(ref _sh[185], _ln[185], (GetC(p_3729, "armL", ref _ic3732[1244]) is var _t3786 && Truthy(_t3786) ? _t3786 : ((V)(0D))), (GetC(p_3729, "armR", ref _ic3732[1245]) is var _t3787 && Truthy(_t3787) ? _t3787 : ((V)(0D))));
return p_3729;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_752, "creature", Fn((V _arrowThis3796, int _argc3788, V k_3794, V o_3795, V _a3792, V _a3793, V[] _rest3789) => {
MC[] _mc3798 = _mc;
IC[] _ic3799 = _ic;
V c_3797 = default;
c_3797 = InvokeC(mk0_3694, "call", ref _mc3798[458], ctx_752, k_3794, o_3795);
if (Truthy(((GetC(c_3797, "I", ref _ic3799[1246]) is var _t3800 && !Truthy(_t3800) ? _t3800 : GetC(GetC(c_3797, "I", ref _ic3799[1247]), "D", ref _ic3799[1248])) is var _t3801 && !Truthy(_t3801) ? _t3801 : GetC(GetC(GetC(c_3797, "I", ref _ic3799[1249]), "D", ref _ic3799[1250]), "wing", ref _ic3799[1251])))) {
V p0_3802 = default;
double ph_3803 = 0;
p0_3802 = InvokeC(GetC(c_3797, "pose", ref _ic3799[1252]), "bind", ref _mc3798[459], c_3797);
ph_3803 = (ToNum(InvokeC(GV("Math", ref _ic3799[1253]), "random", ref _mc3798[460])) * 6D);
SetC(c_3797, "pose", Fn((V _arrowThis3811, int _argc3804, V p_3810, V _a3807, V _a3808, V _a3809, V[] _rest3805) => {
MC[] _mc3815 = _mc;
IC[] _ic3812 = _ic;
if (Truthy((p_3810 is var _t3813 && !Truthy(_t3813) ? _t3813 : ((GtN(GetC(p_3810, "armL", ref _ic3812[1254]), 115D) || GtN(GetC(p_3810, "armR", ref _ic3812[1255]), 115D)) ? V.True : V.False)))) {
double f_3814 = 0;
f_3814 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3812[1256]), "now", ref _mc3815[461])) / 1000D) * 26D) + ph_3803))));
p_3810 = Object_assign(NewObj(0).V, p_3810);
if (GtN(GetC(p_3810, "armL", ref _ic3812[1257]), 115D)) {
SetC(p_3810, "armL", ((V)(f_3814)), ref _ic3812[1258]);
}
if (GtN(GetC(p_3810, "armR", ref _ic3812[1259]), 115D)) {
SetC(p_3810, "armR", ((V)(f_3814)), ref _ic3812[1260]);
}
}
return Call(p0_3802, V.Undef, p_3810);
return default;
}, 1, "", true), ref _ic3799[1261]);
} else {
V NT_3816 = default;
NT_3816 = (Truthy(GetC(c_3797, "I", ref _ic3799[1263])) ? Call(NOTUBE_3695, V.Undef, GetC(c_3797, "I", ref _ic3799[1262])) : V.Null);
if (Truthy(NT_3816)) {
V p0_3817 = default;
p0_3817 = InvokeC(GetC(c_3797, "pose", ref _ic3799[1264]), "bind", ref _mc3798[462], c_3797);
SetC(c_3797, "pose", Fn((V _arrowThis3825, int _argc3818, V p_3824, V _a3821, V _a3822, V _a3823, V[] _rest3819) => {
return Call(p0_3817, V.Undef, Call(NT_3816, V.Undef, p_3824));
}, 1, "", true), ref _ic3799[1265]);
if (Truthy((GetC(GetC(c_3797, "I", ref _ic3799[1266]), "E", ref _ic3799[1267]) is var _t3826 && !Truthy(_t3826) ? _t3826 : GetC(GetC(GetC(c_3797, "I", ref _ic3799[1268]), "E", ref _ic3799[1269]), "armT", ref _ic3799[1270])))) {
InvokeC(GetC(GetC(GetC(c_3797, "I", ref _ic3799[1273]), "E", ref _ic3799[1274]), "armT", ref _ic3799[1275]), "forEach", ref _mc3798[463], Fn((V _arrowThis3834, int _argc3827, V e_3833, V _a3830, V _a3831, V _a3832, V[] _rest3828) => {
IC[] _ic3835 = _ic;
return SetC(GetC(e_3833, "style", ref _ic3835[1271]), "display", ((V)("none")), ref _ic3835[1272]);
}, 1, "", true));
}
}
}
return c_3797;
return default;
}, 2, "", true), ref _ic3696[1276]);
}
{ V _t3836 = ctx_752;
if (_t3836.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3836));
{ V _t3837 = Get(_t3836, "bg");
bg_753 = _t3837; }
{ V _t3838 = Get(_t3836, "fg");
fg_754 = _t3838; }
{ V _t3839 = Get(_t3836, "W");
W_755 = _t3839; }
{ V _t3840 = Get(_t3836, "H");
H_756 = _t3840; } }
Call(css_91, V.Undef);
look_757 = (GetC(GetC(ctx_752, "G", ref _ic3696[1277]), "_opt", ref _ic3696[1278]) is var _t3841 && Truthy(_t3841) ? _t3841 : ((V)("orange")));
Call(setLen_60, V.Undef, GetC(GetC(ctx_752, "G", ref _ic3696[1279]), "_len", ref _ic3696[1280]));
slideBg_758 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[186], _ln[186], ((V)((-20D))), ((V)((-20D))), Add(W_755, ((V)(40D))), Add(H_756, ((V)(40D))), ((V)("#84c35b"))), bg_753);
wL_759 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_753);
gMow_760 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_759);
gLawn_761 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_759);
gLawnFar_762 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_759);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_753), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3696[1281]);
{
JsStrBuf m_3842 = null;
m_3842 = JsStrBuf.Local("");
{
double s_3843 = 0;
s_3843 = (-3000D);
while (true) {
if (!((s_3843 < (LONG_56 + 3000D)))) break;
m_3842.V(Call(quad_33, V.Undef, ((V)(s_3843)), ((V)((s_3843 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3843 = (s_3843 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[187], _ln[187], ((V)(m_3842.Str)), ((V)("#8ec866"))), gMow_760);
}
skyR_763 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[188], _ln[188], ((V)((-20D))), ((V)((-20D))), Add(W_755, ((V)(40D))), Add(H_756, ((V)(40D))), ((V)("url(#ygsSky)"))), bg_753);
wB_764 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_753);
gCloud_765 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gStart_766 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gGround_767 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gEnd_768 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gDecal_769 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gShadow_770 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
gBack_771 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_764);
scB_772 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[189], _ln[189], ((V)("display:none"))), bg_753);
wF_773 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_754);
gStartF_774 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_773);
gFront_775 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_773);
gNear_776 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_773);
gEndF_777 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_773);
gLawnNear_778 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[190], _ln[190], ((V)("each"))), wF_773);
gCloudF_779 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_773);
scF_780 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[191], _ln[191], ((V)("display:none"))), fg_754);
speedL_781 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_754);
hud_782 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_754);
meSh_783 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[192], _ln[192], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3696[1282])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3696[1283])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_770);
stands_784 = Arr();
riderD_785 = ((V)(0D));
chunks_789 = New(GV("Map", ref _ic3696[1284]));
Lp_790 = Fn((V _arrowThis3851, int _argc3845, V px_1030, V _a3848, V _a3849, V _a3850, V[] _rest3846) => {
return ((V)((ToNum(px_1030) / 52D)));
}, 1, "", true);
post_791 = Fn((V _arrowThis3864, int _argc3852, V L_3858, V s_3859, V l_3860, V h0_3861, V[] _rest3853) => {
IC[] _ic3865 = _ic;
V h1_3862 = default;
V w_3863 = default;
h1_3862 = (_argc3852 > 4 ? _rest3853[0] : V.Undef);
w_3863 = (_argc3852 > 5 ? _rest3853[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3859, l_3860, h0_3861))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3859, l_3860, h1_3862))).S("\" stroke=\"").V(GetC(L_3858, "postD", ref _ic3865[1285])).S("\" stroke-width=\"").V(Add((w_3863 is var _t3866 && Truthy(_t3866) ? _t3866 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3859, l_3860, h0_3861))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3859, l_3860, h1_3862))).S("\" stroke=\"").V(GetC(L_3858, "post", ref _ic3865[1286])).S("\" stroke-width=\"").V((w_3863 is var _t3867 && Truthy(_t3867) ? _t3867 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_792 = Fn((V _arrowThis3876, int _argc3868, V a_3874, V b_3875, V _a3872, V _a3873, V[] _rest3869) => {
MC[] _mc3880 = _mc;
V o_3877 = default;
V s_3878 = default;
o_3877 = Arr();
s_3878 = a_3874;
while (Lt(s_3878, b_3875)) {
double e_3879 = 0;
e_3879 = Min(ToNum(b_3875), ToNum(((LtN(s_3878, (DS1_63 + 20D)) || GtN(s_3878, (RS_58 - 20D))) ? Add(s_3878, ((V)(24D))) : b_3875)));
PushC(o_3877, ref _mc3880[464], Arr(s_3878, ((V)(e_3879))));
s_3878 = ((V)(e_3879));
}
return o_3877;
return default;
}, 2, "", true);
qh_793 = Fn((V _arrowThis3892, int _argc3881, V a_3887, V b_3888, V l0_3889, V l1_3890, V[] _rest3882) => {
MC[] _mc3905 = _mc;
V dh_3891 = default;
dh_3891 = (_argc3881 > 4 ? _rest3882[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_792, V.Undef, a_3887, b_3888), "map", ref _mc3905[465], Fn((V _arrowThis3904, int _argc3893, V _a3895, V _a3896, V _a3897, V _a3898, V[] _rest3894) => {
V x_3901 = default;
V y_3903 = default;
{ V _t3899 = ListOf(_a3895);
{ V _t3900 = GetIdx(_t3899, 0D);
x_3901 = _t3900; }
{ V _t3902 = GetIdx(_t3899, 1D);
y_3903 = _t3902; }
}
return Call(quad_33, V.Undef, x_3901, y_3903, l0_3889, l1_3890, Add(Call(HS_64, V.Undef, x_3901), dh_3891), Add(Call(HS_64, V.Undef, y_3903), dh_3891));
}, 1, "", true)), "join", ref _mc3905[466], ((V)("")));
}, 5, "", true);
strip_794 = Fn((V _arrowThis3917, int _argc3906, V a_3912, V b_3913, V l_3914, V h0_3915, V[] _rest3907) => {
MC[] _mc3930 = _mc;
V h1_3916 = default;
h1_3916 = (_argc3906 > 4 ? _rest3907[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_792, V.Undef, a_3912, b_3913), "map", ref _mc3930[467], Fn((V _arrowThis3929, int _argc3918, V _a3920, V _a3921, V _a3922, V _a3923, V[] _rest3919) => {
V x_3926 = default;
V y_3928 = default;
{ V _t3924 = ListOf(_a3920);
{ V _t3925 = GetIdx(_t3924, 0D);
x_3926 = _t3925; }
{ V _t3927 = GetIdx(_t3924, 1D);
y_3928 = _t3927; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3926, l_3914, Add(Call(HS_64, V.Undef, x_3926), h0_3915)), Call(Wp_29, V.Undef, y_3928, l_3914, Add(Call(HS_64, V.Undef, y_3928), h0_3915)), Call(Wp_29, V.Undef, y_3928, l_3914, Add(Call(HS_64, V.Undef, y_3928), h1_3916)), Call(Wp_29, V.Undef, x_3926, l_3914, Add(Call(HS_64, V.Undef, x_3926), h1_3916))));
}, 1, "", true)), "join", ref _mc3930[468], ((V)("")));
}, 5, "", true);
edge2_795 = Fn((V _arrowThis3941, int _argc3931, V a_3937, V b_3938, V l_3939, V dh_3940, V[] _rest3932) => {
MC[] _mc3954 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3937, l_3939, Add(Call(HS_64, V.Undef, a_3937), dh_3940)))).V(InvokeC(InvokeC(Call(spans_792, V.Undef, a_3937, b_3938), "map", ref _mc3954[469], Fn((V _arrowThis3953, int _argc3942, V _a3944, V _a3945, V _a3946, V _a3947, V[] _rest3943) => {
V x_3950 = default;
V y_3952 = default;
{ V _t3948 = ListOf(_a3944);
{ V _t3949 = GetIdx(_t3948, 0D);
x_3950 = _t3949; }
{ V _t3951 = GetIdx(_t3948, 1D);
y_3952 = _t3951; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3952, l_3939, Add(Call(HS_64, V.Undef, y_3952), dh_3940)))).End()));
}, 1, "", true)), "join", ref _mc3954[470], ((V)("")))).End()));
}, 4, "", true);
SHL_797 = new Tup(((V)((-3.05))), ((V)((-1.05))));
shadow_798 = Fn((V _arrowThis3963, int _argc3955, V a_3961, V b_3962, V _a3959, V _a3960, V[] _rest3956) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3961, b_3962, ((V)((ToNum(SHL_797.Get(0)) - 0.12))), Add(SHL_797.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3961, b_3962, SHL_797.Get(0), SHL_797.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_799 = Fn((V _arrowThis3972, int _argc3964, V a_3970, V b_3971, V _a3968, V _a3969, V[] _rest3965) => {
IC[] _ic3974 = _ic;
V L_3973 = default;
L_3973 = GetK(LOOK_68, look_757);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_794, V.Undef, a_3970, b_3971, ((V)(1D)), ((V)(0D)), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3973, "face", ref _ic3974[1287])).S("\"/><path d=\"").V(Call(qh_793, V.Undef, a_3970, b_3971, ((V)(1D)), ((V)(1.12)), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3973, "top", ref _ic3974[1288])).S("\" stroke=\"").V(GetC(L_3973, "side", ref _ic3974[1289])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3973, "ol", ref _ic3974[1292])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_795, V.Undef, a_3970, b_3971, ((V)(1.12)), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3973, "ol", ref _ic3974[1290])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_795, V.Undef, a_3970, b_3971, ((V)(1D)), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3973, "rim", ref _ic3974[1291])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_800 = Fn((V _arrowThis3983, int _argc3975, V a_3981, V b_3982, V _a3979, V _a3980, V[] _rest3976) => {
IC[] _ic3985 = _ic;
V L_3984 = default;
L_3984 = GetK(LOOK_68, look_757);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_794, V.Undef, a_3981, b_3982, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3984, "side", ref _ic3985[1293])).S("\"/><path d=\"").V(Call(strip_794, V.Undef, a_3981, b_3982, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3984, "under", ref _ic3985[1294]) is var _t3986 && Truthy(_t3986) ? _t3986 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3984, "under", ref _ic3985[1295])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_793, V.Undef, a_3981, b_3982, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_49)))).S("\" fill=\"").V(GetC(L_3984, "top", ref _ic3985[1296])).S("\" stroke=\"").V(GetC(L_3984, "side", ref _ic3985[1297])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3984, "ol", ref _ic3985[1300])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_795, V.Undef, a_3981, b_3982, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_795, V.Undef, a_3981, b_3982, ((V)((-1.12))), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3984, "ol", ref _ic3985[1298])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_795, V.Undef, a_3981, b_3982, ((V)((-1D))), ((V)(WH_49)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3984, "rim", ref _ic3985[1299])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_802 = Fn((V _arrowThis3996, int _argc3987, V par_3993, V el_3994, V i_3995, V _a3992, V[] _rest3988) => {
MC[] _mc4001 = _mc;
IC[] _ic3998 = _ic;
V @ref_3997 = default;
SetC(el_3994, "_i", i_3995, ref _ic3998[1301]);
@ref_3997 = V.Null;
{
V c_3999 = default;
c_3999 = GetC(par_3993, "firstChild", ref _ic3998[1302]);
while (true) {
if (!(Truthy(c_3999))) break;
if (Gt(GetC(c_3999, "_i", ref _ic3998[1303]), i_3995)) {
@ref_3997 = c_3999;
break;
}
c_3999 = GetC(c_3999, "nextSibling", ref _ic3998[1304]);
}
}
InvokeC(par_3993, "insertBefore", ref _mc4001[471], el_3994, @ref_3997);
return el_3994;
return default;
}, 3, "", true);
cloud_803 = Fn((V _arrowThis4010, int _argc4002, V k_4008, V @base_4009, V _a4006, V _a4007, V[] _rest4003) => {
MC[] _mc4025 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_4008)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_4009).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc4025[472], Fn((V _arrowThis4024, int _argc4011, V _a4013, V _a4014, V _a4015, V _a4016, V[] _rest4012) => {
V x_4019 = default;
V y_4021 = default;
V r_4023 = default;
{ V _t4017 = ListOf(_a4013);
{ V _t4018 = GetIdx(_t4017, 0D);
x_4019 = _t4018; }
{ V _t4020 = GetIdx(_t4017, 1D);
y_4021 = _t4020; }
{ V _t4022 = GetIdx(_t4017, 2D);
r_4023 = _t4022; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_4019).S("\" cy=\"").V(y_4021).S("\" r=\"").V(r_4023).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc4025[473], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_808 = Arr();
nextI_809 = 0D;
alive_810 = Arr();
sp_816 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[193], _ln[193], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_756) - 58D)).S(")").End()))), hud_782);
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[194], _ln[194], ((V)("translate(0 0)"))), sp_816), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3696[1305]);
ARC_817 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_818 = (System.Math.PI * 36D);
arc_819 = Fn((V _arrowThis4035, int _argc4026, V st_4032, V w_4033, V o_4034, V _a4031, V[] _rest4027) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[195], _ln[195], ARC_817, ((V)("none")), st_4032, w_4033, ((V)("round"))), (o_4034 is var _t4036 && Truthy(_t4036) ? _t4036 : NewObj(0).V)), sp_816);
}, 3, "", true);
Call(arc_819, V.Undef, ((V)("rgba(60,30,10,0.35)")), ((V)(15D)), Lit(ref _sh[196], _ln[196], ((V)("translate(0 2)"))));
Call(arc_819, V.Undef, ((V)("#6b4426")), ((V)(15D)));
Call(arc_819, V.Undef, ((V)("#ffffff")), ((V)(12D)));
Call(arc_819, V.Undef, ((V)("#6b4426")), ((V)(9D)));
Call(arc_819, V.Undef, ((V)("#7a4e2c")), ((V)(7.5)));
spArc_820 = Call(arc_819, V.Undef, ((V)("#3aa774")), ((V)(7.5)), Lit(ref _sh[197], _ln[197], ((V)("0 999"))));
spSt_821 = Call(arc_819, V.Undef, ((V)("#ffffff")), ((V)(1D)), Lit(ref _sh[198], _ln[198], ((V)("0 999")), ((V)(0.8))));
spSh_822 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[199], _ln[199], ((V)("M-33.5 2A33.5 33.5 0 0 1 33.5 2")), ((V)("none")), ((V)("#ffffff")), ((V)(1.8)), ((V)("round")), ((V)(0.45)), ((V)("0 999"))), sp_816);
spTx_823 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[200], _ln[200], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#5b3418"))), sp_816);
SetC(spTx_823, "textContent", ((V)("0")), ref _ic3696[1306]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[201], _ln[201], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_816), "textContent", ((V)("KM/H")), ref _ic3696[1307]);
tierG_824 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[202], _ln[202], ((V)("translate(0 36)"))), sp_816);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[203], _ln[203], ((V)((-48D))), ((V)((-8D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#6b4426")), ((V)(0.55))), tierG_824);
tierR_825 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[204], _ln[204], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_824);
tierTx_826 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[205], _ln[205], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_824);
spK_827 = (-1D);
spAt_828 = ((V)((-1000000000D)));
nStreak_830 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic3696[1308]), V.Undef, ((V)(16D)))).V, "map", ref _mc4046[474], Fn((V _arrowThis4045, int _argc4037, V __4043, V i_4044, V _a4041, V _a4042, V[] _rest4038) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[206], _ln[206], ((V)("M0 0H100")), ((V)((LtN(i_4044, 9D) ? "#ffffff" : "#ffe36e"))), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_781);
}, 2, "", true));
NLINES_831 = 0D;
lines_832 = Arr();
{
double i_4047 = 0;
i_4047 = 0D;
while (true) {
if (!((i_4047 < NLINES_831))) break;
PushC(lines_832, ref _mc4046[478], Lit(ref _sh[208], _ln[208], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[207], _ln[207], ((V)("#ffffff")), ((V)((NumTruthy((i_4047 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_781), ((V)((ToNum(InvokeC(GV("Math", ref _ic3696[1309]), "random", ref _mc4046[475])) * ToNum(W_755)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3696[1310]), "random", ref _mc4046[476])) * ToNum(H_756)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3696[1311]), "random", ref _mc4046[477])) * 0.8)))), ((i_4047 < 6D) ? V.True : V.False)));
i_4047++;
}
}
flash_833 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[209], _ln[209], ((V)((-10D))), ((V)((-10D))), Add(W_755, ((V)(20D))), Add(H_756, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_754);
AU_834 = V.Null;
me_838 = InvokeC(ctx_752, "creature", ref _mc4046[479], GetC(ctx_752, "playerKey", ref _ic3696[1312]), Lit(ref _sh[210], _ln[210], ((V)(58D))));
InvokeC(me_838, "depth", ref _mc4046[480], ((V)(0D)));
C0_839 = Arr(((V)(165D)), ((V)(135D)));
C1_840 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_841 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_842 = Arr(((V)(198D)), ((V)(152D)));
Z0_843 = 0.86;
tNow_844 = ((V)(0D));
friends_845 = V.Null;
pool_846 = V.Null;
dive_847 = V.Null;
WINGED_848 = (!(!(Truthy(((GetC(me_838, "I", ref _ic3696[1313]) is var _t4049 && !Truthy(_t4049) ? _t4049 : GetC(GetC(me_838, "I", ref _ic3696[1314]), "D", ref _ic3696[1315])) is var _t4050 && !Truthy(_t4050) ? _t4050 : GetC(GetC(GetC(me_838, "I", ref _ic3696[1316]), "D", ref _ic3696[1317]), "wing", ref _ic3696[1318]))))) ? V.True : V.False);
HUP_849 = Fn((V _arrowThis4058, int _argc4051, V q_4057, V _a4054, V _a4055, V _a4056, V[] _rest4052) => {
return (Truthy(WINGED_848) ? Lit(ref _sh[211], _ln[211], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_4057) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_4057) * 26D))))))) : Lit(ref _sh[212], _ln[212], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_4057) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_4057) * 13D) + 0.6))))))));
}, 1, "", true);
st_850 = Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), Call(HS_64, V.Undef, ((V)(ST0_55))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_843)), ((V)(0D)), ((V)(ST0_55)), GetI(RIDE0_841, 0), GetI(RIDE0_841, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_851 = FnTup((V _arrowThis4068, int _argc4059, V s_4065, V l_4066, V h_4067, V _a4064, V[] _rest4060) => {
IC[] _ic4070 = _ic;
Tup p_4069 = default;
p_4069 = CallT(Wp_29, V.Undef, s_4065, l_4066, h_4067);
return new Tup(Add(GetC(st_850, "tx", ref _ic4070[1319]), ((V)((ToNum(GetC(st_850, "z", ref _ic4070[1320])) * ToNum(p_4069.Get(0)))))), Add(GetC(st_850, "ty", ref _ic4070[1321]), ((V)((ToNum(GetC(st_850, "z", ref _ic4070[1322])) * ToNum(p_4069.Get(1)))))));
return default;
}, 3, "", true);
pad_852 = V.Null;
warm_854 = 0D;
drag_858 = V.Null;
api_859 = NewObj(17).Put("option", Fn((V _self4071, int _argc4072, V id_4078, V _a4075, V _a4076, V _a4077, V[] _rest4073) => {
MC[] _mc4080 = _mc;
if (_self4071.IsNullish) _self4071 = GlobalV;
look_757 = id_4078;
{
foreach (V _k4079 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_789, "keys", ref _mc4080[481])).V)) {
V i_4081 = default;
i_4081 = _k4079;
Call(dropChunk_805, V.Undef, i_4081);
}
}
Call(buildStatic_807, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self4082, int _argc4083, V _a4085, V _a4086, V _a4087, V _a4088, V[] _rest4084) => {
MC[] _mc4091 = _mc;
IC[] _ic4089 = _ic;
if (_self4082.IsNullish) _self4082 = GlobalV;
look_757 = (GetC(GetC(ctx_752, "G", ref _ic4089[1323]), "_opt", ref _ic4089[1324]) is var _t4090 && Truthy(_t4090) ? _t4090 : look_757);
Call(reset_857, V.Undef);
SetC(st_850, "phase", ((V)("ride")), ref _ic4089[1325]);
SetC(st_850, "t0", tNow_844, ref _ic4089[1326]);
InvokeC(ctx_752, "hint", ref _mc4091[482], ((V)("")));
Call(padOn_853, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc4091[483]);
Call(windOn_835, V.Undef);
Call(GV("setTimeout", ref _ic4089[1329]), V.Undef, Fn((V _arrowThis4108, int _argc4102, V _a4104, V _a4105, V _a4106, V _a4107, V[] _rest4103) => {
MC[] _mc4110 = _mc;
IC[] _ic4109 = _ic;
return ((SEqS(GetC(st_850, "phase", ref _ic4109[1328]), "ride") ? V.True : V.False) is var _t4111 && !Truthy(_t4111) ? _t4111 : InvokeC(ctx_752, "toast", ref _mc4110[485], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_755) / 2D))), ((V)((ToNum(H_756) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self4112, int _argc4113, V p_4119, V _a4116, V _a4117, V _a4118, V[] _rest4114) => {
IC[] _ic4120 = _ic;
if (_self4112.IsNullish) _self4112 = GlobalV;
drag_858 = Lit(ref _sh[214], _ln[214], GetC(p_4119, "x", ref _ic4120[1330]), GetC(p_4119, "y", ref _ic4120[1331]), GetC(st_850, "tgt", ref _ic4120[1332]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self4121, int _argc4122, V p_4128, V _a4125, V _a4126, V _a4127, V[] _rest4123) => {
IC[] _ic4130 = _ic;
double d_4129 = 0;
if (_self4121.IsNullish) _self4121 = GlobalV;
if (!(Truthy(drag_858))) {
return default;
}
d_4129 = ((ToNum(GetC(p_4128, "x", ref _ic4130[1333])) - ToNum(GetC(drag_858, "x", ref _ic4130[1334]))) - (ToNum(GetC(p_4128, "y", ref _ic4130[1335])) - ToNum(GetC(drag_858, "y", ref _ic4130[1336]))));
if ((System.Math.Abs(d_4129) > 26D)) {
Call(lane_856, V.Undef, ((V)(((d_4129 > 0D) ? 1D : (-1D)))));
SetC(drag_858, "x", GetC(p_4128, "x", ref _ic4130[1337]), ref _ic4130[1338]);
SetC(drag_858, "y", GetC(p_4128, "y", ref _ic4130[1339]), ref _ic4130[1340]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self4131, int _argc4132, V _a4134, V _a4135, V _a4136, V _a4137, V[] _rest4133) => {
if (_self4131.IsNullish) _self4131 = GlobalV;
drag_858 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self4138, int _argc4139, V k_4145, V dn_4146, V _a4143, V _a4144, V[] _rest4140) => {
double d_4147 = 0;
if (_self4138.IsNullish) _self4138 = GlobalV;
d_4147 = ((((SEqS(k_4145, "ArrowUp") || SEqS(k_4145, "ArrowRight")) || SEqS(k_4145, "w")) || SEqS(k_4145, "d")) ? 1D : ((((SEqS(k_4145, "ArrowDown") || SEqS(k_4145, "ArrowLeft")) || SEqS(k_4145, "s")) || SEqS(k_4145, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_4147))) {
return default;
}
if (Truthy(dn_4146)) {
Call(lane_856, V.Undef, ((V)(d_4147)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis4154, int _argc4148, V _a4150, V _a4151, V _a4152, V _a4153, V[] _rest4149) => {
MC[] _mc4156 = _mc;
IC[] _ic4155 = _ic;
return Lit(ref _sh[215], _ln[215], GetC(st_850, "phase", ref _ic4155[1341]), ((V)(Round(ToNum(GetC(st_850, "s", ref _ic4155[1342]))))), ((V)(ToNum(InvokeC(GetC(st_850, "l", ref _ic4155[1343]), "toFixed", ref _mc4156[486], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_850, "v", ref _ic4155[1344]), "toFixed", ref _mc4156[487], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_850, "h", ref _ic4155[1345]))))), ((V)(Round(ToNum(GetC(st_850, "top", ref _ic4155[1346]))))), GetC(st_850, "boosts", ref _ic4155[1347]), GetC(st_850, "bonks", ref _ic4155[1348]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_844) - ToNum(GetC(st_850, "t0", ref _ic4155[1349]))) / 1000D))), "toFixed", ref _mc4156[488], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_850, "k", ref _ic4155[1350]), "toFixed", ref _mc4156[489], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_850, "lipV", ref _ic4155[1351]))))), ((V)(ToNum(InvokeC(GetC(st_850, "z", ref _ic4155[1352]), "toFixed", ref _mc4156[490], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self4157, int _argc4158, V k_4164, V _a4161, V _a4162, V _a4163, V[] _rest4159) => {
IC[] _ic4165 = _ic;
if (_self4157.IsNullish) _self4157 = GlobalV;
SetC(st_850, "bot", k_4164, ref _ic4165[1353]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self4166, int _argc4167, V v_4173, V _a4170, V _a4171, V _a4172, V[] _rest4168) => {
IC[] _ic4174 = _ic;
if (_self4166.IsNullish) _self4166 = GlobalV;
SetC(st_850, "v", v_4173, ref _ic4174[1354]);
SetC(st_850, "top", ((V)(Max(ToNum(GetC(st_850, "top", ref _ic4174[1355])), ToNum(v_4173)))), ref _ic4174[1356]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis4181, int _argc4175, V _a4177, V _a4178, V _a4179, V _a4180, V[] _rest4176) => {
MC[] _mc4192 = _mc;
return InvokeC(items_808, "map", ref _mc4192[492], FnTup((V _arrowThis4189, int _argc4182, V q_4188, V _a4185, V _a4186, V _a4187, V[] _rest4183) => {
MC[] _mc4191 = _mc;
IC[] _ic4190 = _ic;
return new Tup(GetC(q_4188, "t", ref _ic4190[1357]), ((V)(Round(ToNum(GetC(q_4188, "s", ref _ic4190[1358]))))), ((V)(ToNum(InvokeC(GetC(q_4188, "l", ref _ic4190[1359]), "toFixed", ref _mc4191[491], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis4199, int _argc4193, V _a4195, V _a4196, V _a4197, V _a4198, V[] _rest4194) => {
return look_757;
}, 0, "_look", true)).Put("_put", Fn((V _self4200, int _argc4201, V t_4207, V ds_4208, V inv_4209, V _a4206, V[] _rest4202) => {
MC[] _mc4221 = _mc;
IC[] _ic4211 = _ic;
V q_4210 = default;
if (_self4200.IsNullish) _self4200 = GlobalV;
q_4210 = Object_assign(Lit(ref _sh[216], _ln[216], t_4207, Add(GetC(st_850, "s", ref _ic4211[1360]), ds_4208), GetC(st_850, "tgt", ref _ic4211[1361])), GetK(DEF_67, t_4207));
SetC(st_850, "inv", inv_4209, ref _ic4211[1362]);
SetC(st_850, "stun", ((V)(0D)), ref _ic4211[1363]);
SetC(st_850, "mud", ((V)(0D)), ref _ic4211[1364]);
SetC(st_850, "ha", ((V)(0D)), ref _ic4211[1365]);
SetC(st_850, "vh", ((V)(0D)), ref _ic4211[1366]);
items_808 = InvokeC(items_808, "filter", ref _mc4221[493], Fn((V _arrowThis4219, int _argc4212, V x_4218, V _a4215, V _a4216, V _a4217, V[] _rest4213) => {
IC[] _ic4220 = _ic;
return (LtN(GetC(x_4218, "s", ref _ic4220[1367]), (ToNum(GetC(st_850, "s", ref _ic4220[1368])) - 200D)) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(alive_810, "filter", ref _mc4221[494], Fn((V _arrowThis4229, int _argc4222, V x_4228, V _a4225, V _a4226, V _a4227, V[] _rest4223) => {
IC[] _ic4230 = _ic;
return (GeN(GetC(x_4228, "s", ref _ic4230[1369]), (ToNum(GetC(st_850, "s", ref _ic4230[1370])) - 200D)) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc4221[495], despawn_813);
alive_810 = InvokeC(alive_810, "filter", ref _mc4221[496], Fn((V _arrowThis4238, int _argc4231, V x_4237, V _a4234, V _a4235, V _a4236, V[] _rest4232) => {
IC[] _ic4239 = _ic;
return (LtN(GetC(x_4237, "s", ref _ic4239[1371]), (ToNum(GetC(st_850, "s", ref _ic4239[1372])) - 200D)) ? V.True : V.False);
}, 1, "", true));
PushC(items_808, ref _mc4221[497], q_4210);
nextI_809 = (ToNum(GetLen(items_808)) - 1D);
Call(feed_815, V.Undef, GetC(st_850, "sc", ref _ic4211[1373]), GetC(st_850, "z", ref _ic4211[1374]));
return ((V)(1D));
return default;
}, 3, "_put", false)).Put("_turbo", Fn((V _arrowThis4246, int _argc4240, V _a4242, V _a4243, V _a4244, V _a4245, V[] _rest4241) => {
IC[] _ic4247 = _ic;
return Arr(GetC(st_850, "inv", ref _ic4247[1375]), GetC(st_850, "sur", ref _ic4247[1376]), GetC(st_850, "stun", ref _ic4247[1377]), GetC(st_850, "mud", ref _ic4247[1378]));
}, 0, "_turbo", true)).Put("_ff", Fn((V _self4248, int _argc4249, V sec_4255, V _a4252, V _a4253, V _a4254, V[] _rest4250) => {
MC[] _mc4261 = _mc;
IC[] _ic4258 = _ic;
double n_4256 = 0;
double tr_4257 = 0;
if (_self4248.IsNullish) _self4248 = GlobalV;
n_4256 = Round((ToNum(sec_4255) * 60D));
tr_4257 = (ToNum(tNow_844) - ToNum(GetC(st_850, "off", ref _ic4258[1379])));
{
double i_4259 = 0;
i_4259 = 0D;
while (true) {
if (!((i_4259 < n_4256))) break;
OpSetC(st_850, "off", 0, ((V)((1000D / 60D))), ref _ic4258[1380]);
InvokeC(api_859, "update", ref _mc4261[498], ((V)((1D / 60D))), ((V)(tr_4257)));
i_4259++;
}
}
return InvokeC(api_859, "_state", ref _mc4261[499]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4262, int _argc4263, V s_4269, V _a4266, V _a4267, V _a4268, V[] _rest4264) => {
MC[] _mc4270 = _mc;
if (_self4262.IsNullish) _self4262 = GlobalV;
InvokeC(me_838, "play", ref _mc4270[500], ((V)((GeN(s_4269, 2D) ? "happy" : "idle"))));
if (Truthy(friends_845)) {
InvokeC(friends_845, "forEach", ref _mc4270[502], Fn((V _arrowThis4278, int _argc4271, V f_4277, V _a4274, V _a4275, V _a4276, V[] _rest4272) => {
MC[] _mc4280 = _mc;
IC[] _ic4279 = _ic;
return InvokeC(GetC(f_4277, "c", ref _ic4279[1381]), "play", ref _mc4280[501], ((V)((GeN(s_4269, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4281, int _argc4282, V _a4284, V _a4285, V _a4286, V _a4287, V[] _rest4283) => {
if (_self4281.IsNullish) _self4281 = GlobalV;
Call(windOff_837, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4288, int _argc4289, V dt_4295, V t_4296, V _a4293, V _a4294, V[] _rest4290) => {
MC[] _mc4313 = _mc;
IC[] _ic4300 = _ic;
V L_4297 = default;
V E_4298 = default;
V fast_4299 = default;
if (_self4288.IsNullish) _self4288 = GlobalV;
t_4296 = Add(t_4296, GetC(st_850, "off", ref _ic4300[1382]));
tNow_844 = t_4296;
L_4297 = GetK(LOOK_68, look_757);
E_4298 = Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_850, "phase", ref _ic4300[1383]), "ride") || SEqS(GetC(st_850, "phase", ref _ic4300[1384]), "ramp"))) {
double w_4301 = 0;
double nn_4302 = 0;
double hh_4303 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_850, "s", ref _ic4300[1385])) / ToNum(LEN_57)))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_850, "bot", ref _ic4300[1386]))) {
Call(botSteer_860, V.Undef, t_4296);
}
if (Truthy(GetC(st_850, "key", ref _ic4300[1387]))) {
SetC(st_850, "tgt", Call(cl_18, V.Undef, Add(GetC(st_850, "tgt", ref _ic4300[1388]), ((V)(((ToNum(GetC(st_850, "key", ref _ic4300[1389])) * 2.4) * ToNum(dt_4295))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4300[1390]);
}
w_4301 = ((GtN(GetC(st_850, "stun", ref _ic4300[1391]), 0D) ? 9D : 17D) * ToNum(GetC(L_4297, "steer", ref _ic4300[1392])));
nn_4302 = Max(1D, System.Math.Ceiling((ToNum(dt_4295) / 0.008)));
hh_4303 = (ToNum(dt_4295) / nn_4302);
{
double i_4304 = 0;
i_4304 = 0D;
while (true) {
if (!((i_4304 < nn_4302))) break;
SetC(st_850, "lv", Add((GetC(st_850, "lv", ref _ic4300[1393]) is var _t4306 && Truthy(_t4306) ? _t4306 : ((V)(0D))), ((V)(((((w_4301 * w_4301) * (ToNum(GetC(st_850, "tgt", ref _ic4300[1394])) - ToNum(GetC(st_850, "l", ref _ic4300[1395])))) - ((2D * w_4301) * ToNum((GetC(st_850, "lv", ref _ic4300[1396]) is var _t4307 && Truthy(_t4307) ? _t4307 : ((V)(0D)))))) * hh_4303)))), ref _ic4300[1397]);
OpSetC(st_850, "l", 0, ((V)((ToNum(GetC(st_850, "lv", ref _ic4300[1398])) * hh_4303))), ref _ic4300[1399]);
i_4304++;
}
}
SetC(st_850, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_850, "lv", ref _ic4300[1400])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4300[1401]);
if (LtN(GetC(st_850, "s", ref _ic4300[1402]), SD0_54)) {
SetC(st_850, "v", ((V)(Min(14D, ToNum(Add(GetC(st_850, "v", ref _ic4300[1403]), ((V)((30D * ToNum(dt_4295))))))))), ref _ic4300[1404]);
} else {
if ((LtN(GetC(st_850, "v", ref _ic4300[1405]), (VB_38 + 8D)) && LtN(GetC(st_850, "s", ref _ic4300[1406]), 1000D))) {
SetC(st_850, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_850, "v", ref _ic4300[1407]), ((V)((34D * ToNum(dt_4295))))))))), ref _ic4300[1408]);
} else {
SetC(st_850, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_850, "v", ref _ic4300[1409]))))), ref _ic4300[1410]);
}
}
if (GtN(GetC(st_850, "mud", ref _ic4300[1411]), 0D)) {
SetC(st_850, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_850, "v", ref _ic4300[1412])) - (24D * ToNum(dt_4295)))))), ref _ic4300[1413]);
OpSetC(st_850, "mud", 1, dt_4295, ref _ic4300[1414]);
}
SetC(st_850, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_850, "v", ref _ic4300[1415]))))), ref _ic4300[1416]);
SetC(st_850, "top", ((V)(Max(ToNum(GetC(st_850, "top", ref _ic4300[1417])), ToNum(GetC(st_850, "v", ref _ic4300[1418]))))), ref _ic4300[1419]);
SetC(st_850, "inv", ((V)(Max(0D, (ToNum((GetC(st_850, "inv", ref _ic4300[1420]) is var _t4308 && Truthy(_t4308) ? _t4308 : ((V)(0D)))) - ToNum(dt_4295))))), ref _ic4300[1421]);
SetC(st_850, "ps", GetC(st_850, "s", ref _ic4300[1422]), ref _ic4300[1423]);
OpSetC(st_850, "s", 0, ((V)(((ToNum(Add(GetC(st_850, "v", ref _ic4300[1424]), ((V)(Max((GtN((GetC(st_850, "nitro", ref _ic4300[1427]) is var _t4310 && Truthy(_t4310) ? _t4310 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_850, "nk", ref _ic4300[1425]) is var _t4309 && Truthy(_t4309) ? _t4309 : ((V)(1D))))) * Pow(ToNum(GetC(st_850, "nitro", ref _ic4300[1426])), 1.5)) : 0D), (Min(62D, (172D - ToNum(GetC(st_850, "v", ref _ic4300[1428])))) * ToNum((GetC(st_850, "sur", ref _ic4300[1429]) is var _t4311 && Truthy(_t4311) ? _t4311 : ((V)(0D)))))))))) * KV_40) * ToNum(dt_4295)))), ref _ic4300[1430]);
SetC(st_850, "stun", ((V)(Max(0D, (ToNum(GetC(st_850, "stun", ref _ic4300[1431])) - ToNum(dt_4295))))), ref _ic4300[1432]);
SetC(st_850, "boostT", ((V)(Max(0D, (ToNum(GetC(st_850, "boostT", ref _ic4300[1433])) - ToNum(dt_4295))))), ref _ic4300[1434]);
SetC(st_850, "nitro", ((V)(Max(0D, (ToNum((GetC(st_850, "nitro", ref _ic4300[1435]) is var _t4312 && Truthy(_t4312) ? _t4312 : ((V)(0D)))) - ToNum(dt_4295))))), ref _ic4300[1436]);
SetC(st_850, "punch", ((V)(Max(0D, (ToNum(GetC(st_850, "punch", ref _ic4300[1437])) - (ToNum(dt_4295) * 2.5))))), ref _ic4300[1438]);
if ((SEqS(GetC(st_850, "phase", ref _ic4300[1439]), "ride") && (GtN(GetC(st_850, "ha", ref _ic4300[1440]), 0D) || GtN(GetC(st_850, "vh", ref _ic4300[1441]), 0D)))) {
OpSetC(st_850, "vh", 1, ((V)((GA_50 * ToNum(dt_4295)))), ref _ic4300[1442]);
OpSetC(st_850, "ha", 0, ((V)((ToNum(GetC(st_850, "vh", ref _ic4300[1443])) * ToNum(dt_4295)))), ref _ic4300[1444]);
if (LeN(GetC(st_850, "ha", ref _ic4300[1445]), 0D)) {
SetC(st_850, "ha", ((V)(0D)), ref _ic4300[1446]);
SetC(st_850, "vh", ((V)(0D)), ref _ic4300[1447]);
OpSetC(st_850, "v", 0, ((V)(2D)), ref _ic4300[1448]);
InvokeSpread(ctx_752, "burst", new ArrBuilder().Spread(Call(scr_851, V.Undef, GetC(st_850, "s", ref _ic4300[1449]), GetC(st_850, "l", ref _ic4300[1450]), Call(HS_64, V.Undef, GetC(st_850, "s", ref _ic4300[1451])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[218], _ln[218], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4313[503]);
}
}
if ((GeN(GetC(st_850, "s", ref _ic4300[1452]), RS_58) && SEqS(GetC(st_850, "phase", ref _ic4300[1453]), "ride"))) {
Call(padOn_853, V.Undef, ((V)(0D)));
SetC(st_850, "phase", ((V)("ramp")), ref _ic4300[1454]);
SetC(st_850, "ha", ((V)(0D)), ref _ic4300[1455]);
SetC(st_850, "vh", ((V)(0D)), ref _ic4300[1456]);
}
SetC(st_850, "h", Add(Call(HS_64, V.Undef, GetC(st_850, "s", ref _ic4300[1457])), GetC(st_850, "ha", ref _ic4300[1458])), ref _ic4300[1459]);
if ((!(Truthy(GetC(st_850, "toldPool", ref _ic4300[1460]))) && GtN(GetC(st_850, "s", ref _ic4300[1461]), (RS_58 - 2140D)))) {
SetC(st_850, "toldPool", ((V)(1D)), ref _ic4300[1462]);
InvokeC(ctx_752, "toast", ref _mc4313[504], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_755) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_861, V.Undef);
if (Ge(GetC(st_850, "s", ref _ic4300[1463]), LEN_57)) {
Call(launch_862, V.Undef);
}
}
{
V to_4314 = default;
to_4314 = ((SEqS(GetC(st_850, "phase", ref _ic4300[1465]), "ride") || SEqS(GetC(st_850, "phase", ref _ic4300[1466]), "ramp")) ? Call(cl_18, V.Undef, ((V)((ToNum((GetC(st_850, "inv", ref _ic4300[1464]) is var _t4315 && Truthy(_t4315) ? _t4315 : ((V)(0D)))) / (TURBO_74 - 0.5)))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
SetC(st_850, "sur", Call(lerp_19, V.Undef, (GetC(st_850, "sur", ref _ic4300[1467]) is var _t4316 && Truthy(_t4316) ? _t4316 : ((V)(0D))), to_4314, ((V)((1D - FdLibm.Exp(((-ToNum(dt_4295)) * 8D)))))), ref _ic4300[1468]);
if (LtN(GetC(st_850, "sur", ref _ic4300[1469]), 0.004)) {
SetC(st_850, "sur", ((V)(0D)), ref _ic4300[1470]);
}
}
if (SEqS(GetC(st_850, "phase", ref _ic4300[1471]), "fly")) {
Tup p_4317 = default;
OpSetC(st_850, "s", 0, ((V)((ToNum(GetC(st_850, "vs", ref _ic4300[1472])) * ToNum(dt_4295)))), ref _ic4300[1473]);
OpSetC(st_850, "vh", 1, ((V)((GF_51 * ToNum(dt_4295)))), ref _ic4300[1474]);
OpSetC(st_850, "h", 0, ((V)((ToNum(GetC(st_850, "vh", ref _ic4300[1475])) * ToNum(dt_4295)))), ref _ic4300[1476]);
p_4317 = CallT(scr_851, V.Undef, GetC(st_850, "s", ref _ic4300[1477]), GetC(st_850, "l", ref _ic4300[1478]), GetC(st_850, "h", ref _ic4300[1479]));
if (((LtN(p_4317.Get(1), (-90D)) || ((ToNum(t_4296) - ToNum(GetC(st_850, "tf", ref _ic4300[1480]))) > 1300D)) && !(Truthy(GetC(st_850, "tr", ref _ic4300[1481]))))) {
Call(transition_864, V.Undef);
}
}
fast_4299 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_850, "v", ref _ic4300[1482])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if ((!(NumTruthy(warm_854)) && SEqS(GetC(st_850, "phase", ref _ic4300[1483]), "ride"))) {
warm_854 = 1D;
Call(pace_855, V.Undef, ((V)(0D)));
InvokeC(friends_845, "forEach", ref _mc4313[506], Fn((V _arrowThis4325, int _argc4318, V f_4324, V _a4321, V _a4322, V _a4323, V[] _rest4319) => {
MC[] _mc4327 = _mc;
IC[] _ic4326 = _ic;
return InvokeC(GetC(f_4324, "c", ref _ic4326[1484]), "hide", ref _mc4327[505], (true ? V.True : V.False));
}, 1, "", true));
}
if (SEqS(GetC(st_850, "phase", ref _ic4300[1485]), "ready")) {
E_4298 = Lit(ref _sh[219], _ln[219], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4296) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4296) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4296) / 180D))))));
} else {
if ((SEqS(GetC(st_850, "phase", ref _ic4300[1486]), "ride") || SEqS(GetC(st_850, "phase", ref _ic4300[1487]), "ramp"))) {
V sw_4328 = default;
sw_4328 = (GetC(st_850, "steer", ref _ic4300[1488]) is var _t4329 && Truthy(_t4329) ? _t4329 : ((V)(0D)));
E_4298 = Lit(ref _sh[220], _ln[220], ((V)(1D)), ((V)(((60D + (ToNum(sw_4328) * 25D)) + (ToNum(fast_4299) * 70D)))), ((V)(((60D - (ToNum(sw_4328) * 25D)) + (ToNum(fast_4299) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_850, "v", ref _ic4300[1489])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4299) * 0.5)))), ((V)((ToNum(fast_4299) * 0.35))), ((V)((((-ToNum(sw_4328)) * 13D) + ((FdLibm.Sin((ToNum(t_4296) / 37D)) * ToNum(fast_4299)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_850, "s", ref _ic4300[1490]), SD0_54)) {
Object_assign(E_4298, Lit(ref _sh[221], _ln[221], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4296) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4296) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4296) / 90D)))))));
}
if ((GtN(GetC(st_850, "boostT", ref _ic4300[1491]), 0D) || GtN(GetC(st_850, "ha", ref _ic4300[1492]), 4D))) {
Object_assign(E_4298, Lit(ref _sh[222], _ln[222], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_850, "sur", ref _ic4300[1493]), 0.02)) {
V T_4330 = default;
double k_4331 = 0;
T_4330 = Object_assign(Call(HUP_849, V.Undef, ((V)((ToNum(t_4296) / 1000D)))), Lit(ref _sh[223], _ln[223], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((-0.9))), ((V)(((-0.05) + (0.03 * FdLibm.Sin((ToNum(t_4296) / 45D)))))), ((V)((((-ToNum(sw_4328)) * 13D) + (FdLibm.Sin((ToNum(t_4296) / 52D)) * 4D))))));
k_4331 = Min(1D, (ToNum(GetC(st_850, "sur", ref _ic4300[1494])) * 1.15));
{
foreach (V _k4332 in ForInKeys(T_4330)) {
V q_4333 = default;
q_4333 = _k4332;
SetK(E_4298, q_4333, Call(lerp_19, V.Undef, (GetK(E_4298, q_4333) is var _t4334 && Truthy(_t4334) ? _t4334 : ((V)(0D))), GetK(T_4330, q_4333), ((V)(k_4331))));
}
}
}
if (GtN(GetC(st_850, "stun", ref _ic4300[1495]), 0D)) {
double u_4335 = 0;
u_4335 = (ToNum(GetC(st_850, "stun", ref _ic4300[1496])) / 0.6);
Object_assign(E_4298, Lit(ref _sh[224], _ln[224], ((V)(((FdLibm.Sin((ToNum(t_4296) / 40D)) * 12D) * u_4335))), ((V)((0.1 * u_4335))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_850, "mud", ref _ic4300[1497]), 0D)) {
Object_assign(E_4298, Lit(ref _sh[225], _ln[225], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_850, "phase", ref _ic4300[1498]), "fly")) {
double q_4336 = 0;
q_4336 = ((ToNum(t_4296) - ToNum(GetC(st_850, "tf", ref _ic4300[1499]))) / 1000D);
E_4298 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_849, V.Undef, ((V)(q_4336)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4336 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4336 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_850, "phase", ref _ic4300[1500]), "dive")) {
if (Truthy(dive_847)) {
InvokeC(dive_847, "update", ref _mc4313[507], dt_4295, t_4296);
}
return default;
}
if (SEqS(GetC(st_850, "phase", ref _ic4300[1501]), "pool")) {
InvokeC(pool_846, "update", ref _mc4313[508], dt_4295, t_4296);
return default;
}
InvokeC(me_838, "pose", ref _mc4313[509], E_4298);
SetC(st_850, "yaw", Call(lerp_19, V.Undef, GetC(st_850, "yaw", ref _ic4300[1502]), ((V)((58D + (SEqS(GetC(st_850, "phase", ref _ic4300[1504]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_850, "steer", ref _ic4300[1503]) is var _t4337 && Truthy(_t4337) ? _t4337 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4295)) * 6D)))))), ref _ic4300[1505]);
InvokeC(me_838, "yaw", ref _mc4313[510], GetC(st_850, "yaw", ref _ic4300[1506]));
Call(camera_871, V.Undef, dt_4295, t_4296);
Call(place_872, V.Undef, t_4296, dt_4295);
Call(hud__873, V.Undef, dt_4295, t_4296);
Call(windSet_836, V.Undef, Add(GetC(st_850, "v", ref _ic4300[1507]), ((V)((50D * ToNum(GetC(st_850, "sur", ref _ic4300[1508])))))), ((SEqS(GetC(st_850, "phase", ref _ic4300[1509]), "ride") || SEqS(GetC(st_850, "phase", ref _ic4300[1510]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_865 = V.Null;
NOAC_866 = (!(Truthy((GetC(GV("window", ref _ic3696[1511]), "AudioContext", ref _ic3696[1512]) is var _t4338 && Truthy(_t4338) ? _t4338 : GetC(GV("window", ref _ic3696[1513]), "webkitAudioContext", ref _ic3696[1514])))) ? V.True : V.False);
snd_867 = Fn((V _arrowThis4345, int _argc4339, V _a4341, V _a4342, V _a4343, V _a4344, V[] _rest4340) => {
MC[] _mc4347 = _mc;
IC[] _ic4346 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4346[1515]), "getItem", ref _mc4347[511], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4348) {
V e_4349 = default;
e_4349 = Caught(_ex4348);

}
try {
if (!(Truthy(AC2_865))) {
AC2_865 = New((GetC(GV("window", ref _ic4346[1516]), "AudioContext", ref _ic4346[1517]) is var _t4350 && Truthy(_t4350) ? _t4350 : GetC(GV("window", ref _ic4346[1518]), "webkitAudioContext", ref _ic4346[1519])));
}
if (SEqS(GetC(AC2_865, "state", ref _ic4346[1520]), "suspended")) {
InvokeC(AC2_865, "resume", ref _mc4347[512]);
}
} catch (System.Exception _ex4351) {
V e_4352 = default;
e_4352 = Caught(_ex4351);
return V.Null;
}
return AC2_865;
return default;
}, 0, "", true);
friends_845 = InvokeC(InvokeC(ctx_752, "opponent", ref _mc4046[515], ((V)(4D))), "map", ref _mc4046[516], Fn((V _arrowThis4361, int _argc4353, V key_4359, V i_4360, V _a4357, V _a4358, V[] _rest4354) => {
MC[] _mc4363 = _mc;
V c_4362 = default;
c_4362 = InvokeC(ctx_752, "creature", ref _mc4363[513], key_4359, Lit(ref _sh[226], _ln[226], ((V)((SEqN(i_4360, 1D) ? (-20D) : (SEqN(i_4360, 2D) ? 20D : 0D))))));
InvokeC(c_4362, "set", ref _mc4363[514], ((V)((-600D))), ((V)(342D)), ((V)(128D)));
return Lit(ref _sh[227], _ln[227], c_4362, key_4359);
return default;
}, 2, "", true));
Call(pace_855, V.Undef, ((V)(6D)), ((V)(1D)));
Call(reset_857, V.Undef);
Call(camera_871, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_872, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__873, V.Undef, ((V)(0D)), ((V)(0D)));
return api_859;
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
