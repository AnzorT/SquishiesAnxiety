// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H114(double d_112) { return ((d_112 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:163), called directly
        static double H1002(double px_1003) { return (px_1003 / 52D); }
        // eo (yg-slide.js:719), called directly
        static double H2478(double x_2410) { return (1D - ((1D - x_2410) * (1D - x_2410))); }
        // r4 (yg-slide.js:473), called directly
        static double H2985(double x_2971) { return (Round((x_2971 * 10000D)) / 10000D); }
        // SMf (yg-slide.js:136), called directly
        static double H3706(double x_3647) { x_3647 = Max(0D, Min(1D, x_3647)); return ((x_3647 * x_3647) * (3D - (2D * x_3647))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1439);
_mc = NewMC(511);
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
MC[] _mc4231 = _mc;
IC[] _ic98 = _ic;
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
double LEN_47 = 0;
double RS_48 = 0;
double RH_49 = 0;
double SH_50 = 0;
double WH_51 = 0;
double GA_52 = 0;
double GF_53 = 0;
double K_54 = 0;
double T0_55 = 0;
double SD0_56 = 0;
double ST0_57 = 0;
V SECT_58 = default;
V secAt_59 = default;
double HT_60 = 0;
double DS1_61 = 0;
V HS_62 = default;
V TIERS_63 = default;
V tierOf_64 = default;
V DEF_65 = default;
V LOOK_66 = default;
V ICON_67 = default;
V pOv_68 = default;
V pRr_69 = default;
V pth_70 = default;
V ART_71 = default;
V tree_72 = default;
V bush_73 = default;
V flowers_74 = default;
V pinwheel_75 = default;
V sprinkler_76 = default;
V birdhouse_77 = default;
V shed_78 = default;
V haystack_79 = default;
V sunflower_80 = default;
V lounger_81 = default;
V umbrella_82 = default;
V ball_83 = default;
V donut_84 = default;
V fence_85 = default;
V bed_86 = default;
V css_87 = default;
css_87 = Fn((V _self88, int _argc89, V _a91, V _a92, V _a93, V _a94, V[] _rest90) => {
MC[] _mc97 = _mc;
IC[] _ic96 = _ic;
V st_95 = default;
if (_self88.IsNullish) _self88 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic96[0]), "getElementById", ref _mc97[0], ((V)("ygs-css"))))) {
return default;
}
st_95 = InvokeC(GV("document", ref _ic96[1]), "createElement", ref _mc97[1], ((V)("style")));
SetC(st_95, "id", ((V)("ygs-css")), ref _ic96[2]);
SetC(st_95, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())), ref _ic96[3]);
InvokeC(GetC(GV("document", ref _ic96[4]), "head", ref _ic96[5]), "appendChild", ref _mc97[2], st_95);
return default;
}, 0, "css", false);
YG_16 = GetC(GV("window", ref _ic98[6]), "YardGames", ref _ic98[7]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic98[8]))))) {
return Call(GV("setTimeout", ref _ic98[9]), V.Undef, go_8, ((V)(30D)));
}
{ V _t99 = YG_16;
if (_t99.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t99));
{ V _t100 = Get(_t99, "S");
S_17 = _t100; }
{ V _t101 = Get(_t99, "cl");
cl_18 = _t101; }
{ V _t102 = Get(_t99, "lerp");
lerp_19 = _t102; }
{ V _t103 = Get(_t99, "r2");
r2_20 = _t103; }
{ V _t104 = Get(_t99, "SFX");
SFX_21 = _t104; }
{ V _t105 = Get(_t99, "TAU");
TAU_22 = _t105; } }
rad_23 = Fn((V _arrowThis113, int _argc106, V d_112, V _a109, V _a110, V _a111, V[] _rest107) => {
return ((V)(((ToNum(d_112) * System.Math.PI) / 180D)));
}, 1, "", true);
FA_24 = H114(17D);
LA_25 = H114((-40D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 143D;
Wp_29 = FnTup((V _arrowThis124, int _argc115, V s_121, V l_122, V h_123, V _a120, V[] _rest116) => {
return new Tup(((V)(((ToNum(s_121) * ToNum(F_26.Get(0))) + ((ToNum(l_122) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_121) * ToNum(F_26.Get(1))) + ((ToNum(l_122) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_123 is var _t125 && Truthy(_t125) ? _t125 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis133, int _argc126, V p_132, V _a129, V _a130, V _a131, V[] _rest127) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_132, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_132, 1))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis143, int _argc134, V ds_140, V lp_141, V h_142, V _a139, V[] _rest135) => {
return new Tup(((V)(((ToNum(ds_140) * ToNum(F_26.Get(0))) + (ToNum(lp_141) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_140) * ToNum(F_26.Get(1))) + (ToNum(lp_141) * ToNum(LV_27.Get(1)))) - ToNum((h_142 is var _t144 && Truthy(_t144) ? _t144 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis152, int _argc145, V pts_151, V _a148, V _a149, V _a150, V[] _rest146) => {
MC[] _mc153 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_151, "map", ref _mc153[3], P2_30), "join", ref _mc153[4], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis166, int _argc154, V s0_160, V s1_161, V l0_162, V l1_163, V[] _rest155) => {
V h0_164 = default;
V h1_165 = default;
h0_164 = (_argc154 > 4 ? _rest155[0] : V.Undef);
h1_165 = (_argc154 > 5 ? _rest155[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_160, l0_162, h0_164), Call(Wp_29, V.Undef, s1_161, l0_162, (h1_165.IsNullish ? h0_164 : h1_165)), Call(Wp_29, V.Undef, s1_161, l1_163, (h1_165.IsNullish ? h0_164 : h1_165)), Call(Wp_29, V.Undef, s0_160, l1_163, h0_164)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis173, int _argc167, V _a169, V _a170, V _a171, V _a172, V[] _rest168) => {
double a_174 = 0;
double b_175 = 0;
double c_176 = 0;
double m_177 = 0;
double d_178 = 0;
a_174 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_175 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_176 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_177 = ((a_174 + c_176) / 2D);
d_178 = System.Math.Sqrt(((((a_174 - c_176) * (a_174 - c_176)) / 4D) + (b_175 * b_175)));
return Lit(ref _sh[0], _ln[0], ((V)(System.Math.Sqrt((m_177 + d_178)))), ((V)(System.Math.Sqrt((m_177 - d_178)))), Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_175), (a_174 - c_176)) / 2D) * 180D) / System.Math.PI)))));
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis189, int _argc179, V x_185, V y_186, V r_187, V a_188, V[] _rest180) => {
IC[] _ic190 = _ic;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_185)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_186)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_187) * ToNum(GetC(EL_34, "kx", ref _ic190[10]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_187) * ToNum(GetC(EL_34, "ky", ref _ic190[11]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic190[12])).S(" ").V(Call(r2_20, V.Undef, x_185)).S(" ").V(Call(r2_20, V.Undef, y_186)).S(")\" ").V((a_188 is var _t191 && Truthy(_t191) ? _t191 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis202, int _argc192, V hs_198, V wp_199, V wob_200, V sd_201, V[] _rest193) => {
MC[] _mc209 = _mc;
V pts_203 = default;
JsStrBuf d_204 = null;
pts_203 = Arr();
{
double i_205 = 0;
i_205 = 0D;
while (true) {
if (!((i_205 < 18D))) break;
double t_207 = 0;
double k_208 = 0;
t_207 = ((i_205 / 18D) * ToNum(TAU_22));
k_208 = ((1D + ((ToNum(wob_200) * FdLibm.Sin(ToNum(Add(((V)((t_207 * 3D))), sd_201)))) * 0.6)) + ((ToNum(wob_200) * FdLibm.Sin(((t_207 * 5D) + (ToNum(sd_201) * 2D)))) * 0.4));
PushC(pts_203, ref _mc209[5], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_207) * ToNum(hs_198)) * k_208))), ((V)(((FdLibm.Sin(t_207) * ToNum(wp_199)) * k_208))), ((V)(0D))));
i_205++;
}
}
d_204 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetI(pts_203, 0))).End());
{
double i_210 = 0;
i_210 = 0D;
while (true) {
if (!(Lt(((V)(i_210)), GetLen(pts_203)))) break;
V a_212 = default;
V b_213 = default;
V m_214 = default;
a_212 = GetIdx(pts_203, i_210);
b_213 = GetIdx(pts_203, ((i_210 + 1D) % ToNum(GetLen(pts_203))));
m_214 = Arr(((V)((ToNum(Add(GetI(a_212, 0), GetI(b_213, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_212, 1), GetI(b_213, 1))) / 2D))));
d_204.S("Q").V(Call(P2_30, V.Undef, a_212)).S(" ").V(Call(P2_30, V.Undef, m_214));
i_210++;
}
}
return ((V)(string.Concat(d_204.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis222, int _argc215, V sd_221, V _a218, V _a219, V _a220, V[] _rest216) => {
return Fn((V _arrowThis229, int _argc223, V _a225, V _a226, V _a227, V _a228, V[] _rest224) => {
return ((V)((ToNum((sd_221 = ((V)((((ToNum(sd_221) * 9301D) + 49297D) % 233280D))))) / 233280D)));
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
LEN_47 = 43200D;
RS_48 = (LEN_47 - 370D);
RH_49 = 40D;
SH_50 = 56D;
WH_51 = 40D;
GA_52 = 900D;
GF_53 = 560D;
K_54 = 80D;
T0_55 = (-150D);
SD0_56 = (-40D);
ST0_57 = (-96D);
SECT_58 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)(7400D)), ((V)("garden"))), Arr(((V)(16500D)), ((V)("farm"))), Arr(((V)(26000D)), ((V)("sprinkle"))), Arr(((V)(35000D)), ((V)("final"))));
secAt_59 = Fn((V _arrowThis237, int _argc230, V s_236, V _a233, V _a234, V _a235, V[] _rest231) => {
V n_238 = default;
n_238 = ((V)("meadow"));
{
foreach (V _k239 in new JsIter(SECT_58)) {
V a_240 = default;
V b_241 = default;
{ V _t242 = ListOf(_k239);
{ V _t243 = GetIdx(_t242, 0D);
a_240 = _t243; }
{ V _t244 = GetIdx(_t242, 1D);
b_241 = _t244; }
}
if (Ge(s_236, a_240)) {
n_238 = b_241;
}
}
}
return n_238;
return default;
}, 1, "", true);
HT_60 = 700D;
DS1_61 = 8840D;
HS_62 = Fn((V _arrowThis252, int _argc245, V s_251, V _a248, V _a249, V _a250, V[] _rest246) => {
return ((V)((GtN(s_251, RS_48) ? (SH_50 + (RH_49 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_251) - RS_48) / (LEN_47 - RS_48)))), ((V)(0D)), ((V)(1D)))), 2D))) : (LeN(s_251, SD0_56) ? HT_60 : (GeN(s_251, DS1_61) ? SH_50 : (SH_50 + ((HT_60 - SH_50) * (0.5 + (0.5 * FdLibm.Cos(((System.Math.PI * (ToNum(s_251) - SD0_56)) / (DS1_61 - SD0_56))))))))))));
}, 1, "", true);
TIERS_63 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_64 = Fn((V _arrowThis260, int _argc253, V v_259, V _a256, V _a257, V _a258, V[] _rest254) => {
V t_261 = default;
v_259 = ((V)(Round(ToNum(v_259))));
t_261 = GetI(TIERS_63, 0);
{
foreach (V _k262 in new JsIter(TIERS_63)) {
V q_263 = default;
q_263 = _k262;
if (Ge(v_259, GetI(q_263, 0))) {
t_261 = q_263;
}
}
}
return t_261;
return default;
}, 1, "", true);
DEF_65 = Lit(ref _sh[12], _ln[12], Lit(ref _sh[1], _ln[1], ((V)(18D)), ((V)(0.3)), ((V)(26D)), ((V)("hard"))), Lit(ref _sh[2], _ln[2], ((V)(12D)), ((V)(0.24)), ((V)(46D)), ((V)("hard"))), Lit(ref _sh[3], _ln[3], ((V)(20D)), ((V)(0.3)), ((V)(30D)), ((V)("hard"))), Lit(ref _sh[4], _ln[4], ((V)(16D)), ((V)(0.95)), ((V)(28D)), ((V)("hard"))), Lit(ref _sh[5], _ln[5], ((V)(12D)), ((V)(0.2)), ((V)(22D)), ((V)("soft"))), Lit(ref _sh[6], _ln[6], ((V)(18D)), ((V)(0.3)), ((V)(12D)), ((V)("soft"))), Lit(ref _sh[7], _ln[7], ((V)(20D)), ((V)(0.3)), ((V)(10D)), ((V)("soft"))), Lit(ref _sh[8], _ln[8], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("mud")), ((V)(1D))), Lit(ref _sh[9], _ln[9], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("boost")), ((V)(1D))), Lit(ref _sh[10], _ln[10], ((V)(30D)), ((V)(0.3)), ((V)(3D)), ((V)("gold")), ((V)(1D))), Lit(ref _sh[11], _ln[11], ((V)(40D)), ((V)(0.87)), ((V)(30D)), ((V)("ramp")), ((V)(1D))));
{
foreach (V _k264 in ForInKeys(DEF_65)) {
V k_265 = default;
k_265 = _k264;
if (LtN(GetC(GetK(DEF_65, k_265), "hw", ref _ic98[13]), 0.9)) {
OpSetC(GetK(DEF_65, k_265), "hw", 2, ((V)((80D / HW_28))), ref _ic98[14]);
}
}
}
Object_assign(GetC(DEF_65, "sand", ref _ic98[15]), Lit(ref _sh[13], _ln[13], ((V)(26D)), ((V)((30D / HW_28))), ((V)(11D))));
Object_assign(GetC(DEF_65, "leaves", ref _ic98[16]), Lit(ref _sh[14], _ln[14], ((V)(26D)), ((V)((30D / HW_28))), ((V)(8D))));
Object_assign(GetC(DEF_65, "bucket", ref _ic98[17]), Lit(ref _sh[15], _ln[15], ((V)(25D)), ((V)((28D / HW_28))), ((V)(9D))));
Object_assign(GetC(DEF_65, "slick", ref _ic98[18]), Lit(ref _sh[16], _ln[16], ((V)(0.24))));
Object_assign(GetC(DEF_65, "mud", ref _ic98[19]), Lit(ref _sh[17], _ln[17], ((V)(0.22))));
Object_assign(GetC(DEF_65, "gold", ref _ic98[20]), Lit(ref _sh[18], _ln[18], ((V)(80D)), ((V)(0.27))));
Object_assign(GetC(DEF_65, "ramp", ref _ic98[21]), Lit(ref _sh[19], _ln[19], ((V)(48D)), ((V)(36D))));
LOOK_66 = Lit(ref _sh[24], _ln[24], Lit(ref _sh[20], _ln[20], Arr(((V)("#fb8a52")), ((V)("#ff9660")), ((V)("#ff9d68")), ((V)("#ff9d68")), ((V)("#ff9660")), ((V)("#fb8a52"))), ((V)("#fff3c4")), ((V)("#ffbf3d")), ((V)("#e99a2a")), ((V)("#b9741c")), ((V)("#4b3b22")), ((V)("#ffffff")), ((V)("#ffd46a")), ((V)("#e66a35")), ((V)("#fff1e6")), ((V)("#ffc94a")), ((V)("#d5dade")), ((V)("#7d8690")), ((V)(0.8)), ((V)(0.45)), ((V)(1D)), ((V)(1D)), ((V)(1.05))), Lit(ref _sh[21], _ln[21], Arr(((V)("#f59aa0")), ((V)("#f8b47c")), ((V)("#f6d77c")), ((V)("#a0d58c")), ((V)("#88c4ec")), ((V)("#b5a3e6"))), ((V)("#fffaf1")), ((V)("#ece6f4")), ((V)("#dad2ea")), ((V)("#b8afd2")), ((V)("#4b3b22")), ((V)("#fffaf1")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffc94a")), ((V)("#f4efe6")), ((V)("#9a92b0")), ((V)(1D)), ((V)(1D)), ((V)(1.1))), Lit(ref _sh[22], _ln[22], Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e"))), ((V)("#fff2c0")), ((V)("#e8b43a")), ((V)("#cf9a24")), ((V)("#4b3b22")), ((V)("#ffffff")), ((V)("#fff2c0")), ((V)("#fff6d0")), ((V)("#ffffff")), ((V)("#f3d27a")), ((V)("#f4f6fb")), ((V)("#b9a060")), ((V)(1.12)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[23], _ln[23], Arr(((V)("#d9a066")), ((V)("#cd9358"))), ((V)("#e8b67c")), ((V)("#b47740")), ((V)("#9a6232")), ((V)("#9a6232")), ((V)("#fff2dc")), ((V)("#e2ad74")), ((V)("#a46c3a")), ((V)("#6b4426")), ((V)(1D)), ((V)(0.85)), ((V)(1D))));
ICON_67 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
pOv_68 = Fn((V _arrowThis279, int _argc266, V a_272, V b_273, V h_274, V ds_275, V[] _rest267) => {
MC[] _mc290 = _mc;
V p_280 = default;
JsStrBuf d_281 = null;
V dl_276 = default;
V wob_277 = default;
V sd_278 = default;
dl_276 = (_argc266 > 4 ? _rest267[0] : V.Undef);
wob_277 = (_argc266 > 5 ? _rest267[1] : V.Undef);
sd_278 = (_argc266 > 6 ? _rest267[2] : V.Undef);
p_280 = Arr();
{
double i_282 = 0;
i_282 = 0D;
while (true) {
if (!((i_282 < 16D))) break;
double q_284 = 0;
double k_285 = 0;
q_284 = ((i_282 / 16D) * ToNum(TAU_22));
k_285 = (1D + (ToNum((wob_277 is var _t286 && Truthy(_t286) ? _t286 : ((V)(0D)))) * FdLibm.Sin(ToNum(Add(((V)((q_284 * 3D))), (sd_278 is var _t287 && Truthy(_t287) ? _t287 : ((V)(0D))))))));
PushC(p_280, ref _mc290[6], Call(G3_31, V.Undef, Add((ds_275 is var _t288 && Truthy(_t288) ? _t288 : ((V)(0D))), ((V)(((FdLibm.Cos(q_284) * ToNum(a_272)) * k_285)))), Add((dl_276 is var _t289 && Truthy(_t289) ? _t289 : ((V)(0D))), ((V)(((FdLibm.Sin(q_284) * ToNum(b_273)) * k_285)))), h_274));
i_282++;
}
}
d_281 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(GetI(p_280, 15), 0), GetI(GetI(p_280, 0), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetI(p_280, 15), 1), GetI(GetI(p_280, 0), 1))) / 2D)))))).End());
{
double i_291 = 0;
i_291 = 0D;
while (true) {
if (!((i_291 < 16D))) break;
V q_293 = default;
V n_294 = default;
q_293 = GetIdx(p_280, i_291);
n_294 = GetIdx(p_280, ((i_291 + 1D) % 16D));
d_281.S("Q").V(Call(P2_30, V.Undef, q_293)).S(" ").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(q_293, 0), GetI(n_294, 0))) / 2D))), ((V)((ToNum(Add(GetI(q_293, 1), GetI(n_294, 1))) / 2D))))));
i_291++;
}
}
return ((V)(string.Concat(d_281.Str, "Z")));
return default;
}, 7, "", true);
pRr_69 = Fn((V _arrowThis305, int _argc295, V a_301, V b_302, V h_303, V r_304, V[] _rest296) => {
V P_306 = default;
P_306 = Fn((V _arrowThis315, int _argc307, V x_313, V y_314, V _a311, V _a312, V[] _rest308) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, x_313, y_314, h_303));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(P_306, V.Undef, Add(((V)((-ToNum(a_301)))), r_304), ((V)((-ToNum(b_302)))))).S("L").V(Call(P_306, V.Undef, ((V)((ToNum(a_301) - ToNum(r_304)))), ((V)((-ToNum(b_302)))))).S("Q").V(Call(P_306, V.Undef, a_301, ((V)((-ToNum(b_302)))))).S(" ").V(Call(P_306, V.Undef, a_301, Add(((V)((-ToNum(b_302)))), r_304))).S("L").V(Call(P_306, V.Undef, a_301, ((V)((ToNum(b_302) - ToNum(r_304)))))).S("Q").V(Call(P_306, V.Undef, a_301, b_302)).S(" ").V(Call(P_306, V.Undef, ((V)((ToNum(a_301) - ToNum(r_304)))), b_302)).S("L").V(Call(P_306, V.Undef, Add(((V)((-ToNum(a_301)))), r_304), b_302)).S("Q").V(Call(P_306, V.Undef, ((V)((-ToNum(a_301)))), b_302)).S(" ").V(Call(P_306, V.Undef, ((V)((-ToNum(a_301)))), ((V)((ToNum(b_302) - ToNum(r_304)))))).S("L").V(Call(P_306, V.Undef, ((V)((-ToNum(a_301)))), Add(((V)((-ToNum(b_302)))), r_304))).S("Q").V(Call(P_306, V.Undef, ((V)((-ToNum(a_301)))), ((V)((-ToNum(b_302)))))).S(" ").V(Call(P_306, V.Undef, Add(((V)((-ToNum(a_301)))), r_304), ((V)((-ToNum(b_302)))))).S("Z").End()));
return default;
}, 4, "", true);
pth_70 = Fn((V _arrowThis324, int _argc316, V pts_322, V a_323, V _a320, V _a321, V[] _rest317) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, pts_322)).S("\" ").V(a_323).S("/>").End()));
}, 2, "", true);
ART_71 = Lit(ref _sh[25], _ln[25], Fn((V _arrowThis331, int _argc325, V _a327, V _a328, V _a329, V _a330, V[] _rest326) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true), Fn((V _arrowThis338, int _argc332, V _a334, V _a335, V _a336, V _a337, V[] _rest333) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true), Fn((V _arrowThis345, int _argc339, V _a341, V _a342, V _a343, V _a344, V[] _rest340) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true), Fn((V _arrowThis352, int _argc346, V _a348, V _a349, V _a350, V _a351, V[] _rest347) => {
double x_353 = 0;
V a_354 = default;
V b_355 = default;
V Ln_356 = default;
x_353 = (HW_28 * 0.86);
a_354 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((-x_353))), ((V)(15D)));
b_355 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(x_353)), ((V)(15D)));
Ln_356 = Fn((V _arrowThis368, int _argc357, V p_363, V q_364, V c_365, V w_366, V[] _rest358) => {
V o_367 = default;
o_367 = (_argc357 > 4 ? _rest358[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, p_363)).S("L").V(Call(P2_30, V.Undef, q_364)).S("\" stroke=\"").V(c_365).S("\" stroke-width=\"").V(w_366).S("\" stroke-linecap=\"round\"").V((o_367 is var _t369 && Truthy(_t369) ? _t369 : ((V)("")))).S("/>").End()));
}, 5, "", true);
return ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Call(pth_70, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-14D))), ((V)((-x_353))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)((-x_353))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)(x_353)), ((V)(0D))), Call(G3_31, V.Undef, ((V)((-14D))), ((V)(x_353)), ((V)(0D)))), ((V)("fill=\"#2d4a22\" opacity=\"0.18\""))), Call(Ln_356, V.Undef, a_354, b_355, ((V)("#6b3f1e")), ((V)(32D)))), Call(Ln_356, V.Undef, a_354, b_355, ((V)("#a46c3a")), ((V)(25D)))), Call(Ln_356, V.Undef, Arr(Add(GetI(a_354, 0), ((V)(3D))), ((V)((ToNum(GetI(a_354, 1)) - 9D)))), Arr(((V)((ToNum(GetI(b_355, 0)) - 3D))), ((V)((ToNum(GetI(b_355, 1)) - 9D)))), ((V)("#c48a52")), ((V)(5D)))), Call(Ln_356, V.Undef, Arr(Add(GetI(a_354, 0), ((V)(6D))), Add(GetI(a_354, 1), ((V)(5D)))), Arr(((V)((ToNum(GetI(b_355, 0)) - 6D))), Add(GetI(b_355, 1), ((V)(5D)))), ((V)("#7a4a26")), ((V)(2.2)), ((V)(" opacity=\"0.7\""))))).S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_354, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_354, 1))).S("\" rx=\"11\" ry=\"15.5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_354)).S(")\" fill=\"#f0c98e\" stroke=\"#6b3f1e\" stroke-width=\"2.4\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_354, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_354, 1))).S("\" rx=\"6\" ry=\"9\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_354)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.6\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_355, 0)) - 22D))), ((V)((ToNum(GetI(b_355, 1)) - 13D)))))).S("q4 -12 12 -10\" stroke=\"#6fbf55\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_355, 0)) - 9D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_355, 1)) - 26D))))).S("\" rx=\"5\" ry=\"3\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true), Fn((V _arrowThis376, int _argc370, V _a372, V _a373, V _a374, V _a375, V[] _rest371) => {
MC[] _mc401 = _mc;
double R0_377 = 0;
double R1_378 = 0;
double H_379 = 0;
double n_380 = 0;
V A_381 = default;
JsStrBuf s_382 = null;
V hl_383 = default;
R0_377 = 27D;
R1_378 = 11D;
H_379 = 9D;
n_380 = 10D;
A_381 = FnTup((V _arrowThis393, int _argc384, V r_390, V q_391, V h_392, V _a389, V[] _rest385) => {
return CallT(G3_31, V.Undef, ((V)((FdLibm.Cos(ToNum(q_391)) * ToNum(r_390)))), ((V)((FdLibm.Sin(ToNum(q_391)) * ToNum(r_390)))), h_392);
}, 3, "", true);
s_382 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_68, V.Undef, ((V)((R0_377 + 3D))), ((V)((R0_377 + 3D))), ((V)(0D)), ((V)(4D)), ((V)(0D)))).S("\" fill=\"#2d4a22\" opacity=\"0.15\"/><path d=\"").V(Call(pOv_68, V.Undef, ((V)(R0_377)), ((V)(R0_377)), ((V)(0D)))).S("\" fill=\"#b8324a\"/><path d=\"").V(Call(pOv_68, V.Undef, ((V)(R0_377)), ((V)(R0_377)), ((V)((H_379 * 0.55))))).S("\" fill=\"#d94a5e\"/>").End());
{
double i_394 = 0;
i_394 = 0D;
while (true) {
if (!((i_394 < n_380))) break;
double q0_396 = 0;
double q1_397 = 0;
V p_398 = default;
q0_396 = ((i_394 / n_380) * ToNum(TAU_22));
q1_397 = (((i_394 + 1D) / n_380) * ToNum(TAU_22));
p_398 = Arr();
{
double k_399 = 0;
k_399 = 0D;
while (true) {
if (!((k_399 <= 3D))) break;
PushC(p_398, ref _mc401[7], Call(A_381, V.Undef, ((V)((R0_377 - 1D))), ((V)((q0_396 + (((q1_397 - q0_396) * k_399) / 3D)))), ((V)(H_379))));
k_399++;
}
}
{
double k_402 = 0;
k_402 = 3D;
while (true) {
if (!((k_402 >= 0D))) break;
PushC(p_398, ref _mc401[8], Call(A_381, V.Undef, ((V)(R1_378)), ((V)((q0_396 + (((q1_397 - q0_396) * k_402) / 3D)))), ((V)(H_379))));
k_402--;
}
}
s_382.V(Call(pth_70, V.Undef, p_398, ((V)(string.Concat("fill=\"", (NumTruthy(((double)(ToInt32(i_394) & ToInt32(1D)))) ? "#ffffff" : "#ff5a6e"), "\"")))));
i_394++;
}
}
hl_383 = Arr();
{
double k_404 = 0;
k_404 = 0D;
while (true) {
if (!((k_404 <= 6D))) break;
PushC(hl_383, ref _mc401[9], Call(A_381, V.Undef, ((V)((R0_377 * 0.7))), ((V)((2.3 + (k_404 * 0.22)))), ((V)((H_379 + 0.6)))));
k_404++;
}
}
return ((V)(JsStrBuf.Begin().S(s_382.Str).S("<path d=\"").V(Call(pOv_68, V.Undef, ((V)(R1_378)), ((V)(R1_378)), ((V)(H_379)))).S("\" fill=\"#000000\" opacity=\"0.12\"/><path d=\"M").V(InvokeC(InvokeC(hl_383, "map", ref _mc401[10], P2_30), "join", ref _mc401[11], ((V)("L")))).S("\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.75\"/>").End()));
return default;
}, 0, "bucket", true), Fn((V _arrowThis413, int _argc406, V it_412, V _a409, V _a410, V _a411, V[] _rest407) => {
MC[] _mc430 = _mc;
IC[] _ic415 = _ic;
double sd_414 = 0;
sd_414 = (ToNum(GetC(it_412, "s", ref _ic415[22])) % 7D);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_68, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(sd_414)))).S("\" fill=\"#d6ad60\"/><path d=\"").V(Call(pOv_68, V.Undef, ((V)(25D)), ((V)(26D)), ((V)(5D)), ((V)((-1D))), ((V)(0D)), ((V)(0.12)), ((V)((sd_414 + 1D))))).S("\" fill=\"#ecca80\"/><path d=\"").V(Call(pOv_68, V.Undef, ((V)(16D)), ((V)(17D)), ((V)(9D)), ((V)((-3D))), ((V)((-2D))), ((V)(0.15)), ((V)((sd_414 + 2D))))).S("\" fill=\"#f6dea0\"/><path d=\"").V(Call(pOv_68, V.Undef, ((V)(7D)), ((V)(7D)), ((V)(11D)), ((V)((-5D))), ((V)((-4D))))).S("\" fill=\"#fff0c8\" opacity=\"0.9\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(12D)), ((V)((-14D))), ((V)(3D))), Arr(((V)((-14D))), ((V)(10D)), ((V)(2D))), Arr(((V)(6D)), ((V)(18D)), ((V)(4D))), Arr(((V)((-6D))), ((V)((-20D))), ((V)(1D))), Arr(((V)(20D)), ((V)(6D)), ((V)(1D)))), "map", ref _mc430[12], Fn((V _arrowThis429, int _argc416, V _a418, V _a419, V _a420, V _a421, V[] _rest417) => {
V x_424 = default;
V y_426 = default;
V h_428 = default;
{ V _t422 = ListOf(_a418);
{ V _t423 = GetIdx(_t422, 0D);
x_424 = _t423; }
{ V _t425 = GetIdx(_t422, 1D);
y_426 = _t425; }
{ V _t427 = GetIdx(_t422, 2D);
h_428 = _t427; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_68, V.Undef, ((V)(2.2)), ((V)(2.2)), h_428, x_424, y_426)).S("\" fill=\"#b98a46\"/>").End()));
}, 1, "", true)), "join", ref _mc430[13], ((V)("")))).End()));
return default;
}, 1, "sand", true), Fn((V _arrowThis437, int _argc431, V _a433, V _a434, V _a435, V _a436, V[] _rest432) => {
MC[] _mc468 = _mc;
JsStrBuf s_438 = null;
s_438 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_68, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.12)), ((V)(2D)))).S("\" fill=\"#a9502a\" opacity=\"0.9\"/><path d=\"").V(Call(pOv_68, V.Undef, ((V)(23D)), ((V)(24D)), ((V)(4D)), ((V)((-2D))), ((V)(0D)), ((V)(0.15)), ((V)(4D)))).S("\" fill=\"#c95f2c\"/>").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-12D))), ((V)(0.4)), ((V)("#ff9a3a")), ((V)(5D))), Arr(((V)(8D)), ((V)((-16D))), ((V)(1.9)), ((V)("#ffcf3a")), ((V)(6D))), Arr(((V)(16D)), ((V)(4D)), ((V)(2.6)), ((V)("#e8623a")), ((V)(5D))), Arr(((V)((-4D))), ((V)(14D)), ((V)(0.9)), ((V)("#ffb84a")), ((V)(6D))), Arr(((V)(2D)), ((V)((-2D))), ((V)(2.2)), ((V)("#d9482a")), ((V)(8D))), Arr(((V)((-18D))), ((V)(6D)), ((V)(1.4)), ((V)("#ffd84a")), ((V)(4D))), Arr(((V)(12D)), ((V)(18D)), ((V)(0.2)), ((V)("#ff8a3a")), ((V)(4D))), Arr(((V)((-8D))), ((V)((-24D))), ((V)(2.9)), ((V)("#e8623a")), ((V)(3D))), Arr(((V)(20D)), ((V)((-10D))), ((V)(1.1)), ((V)("#ffb84a")), ((V)(5D)))), "forEach", ref _mc468[14], Fn((V _arrowThis456, int _argc439, V _a441, V _a442, V _a443, V _a444, V[] _rest440) => {
Tup u_457 = default;
V P_458 = default;
V x_447 = default;
V y_449 = default;
V a_451 = default;
V c_453 = default;
V h_455 = default;
{ V _t445 = ListOf(_a441);
{ V _t446 = GetIdx(_t445, 0D);
x_447 = _t446; }
{ V _t448 = GetIdx(_t445, 1D);
y_449 = _t448; }
{ V _t450 = GetIdx(_t445, 2D);
a_451 = _t450; }
{ V _t452 = GetIdx(_t445, 3D);
c_453 = _t452; }
{ V _t454 = GetIdx(_t445, 4D);
h_455 = _t454; }
}
u_457 = new Tup(((V)(FdLibm.Cos(ToNum(a_451)))), ((V)(FdLibm.Sin(ToNum(a_451)))));
P_458 = Fn((V _arrowThis467, int _argc459, V p_465, V q_466, V _a463, V _a464, V[] _rest460) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((ToNum(Add(x_447, ((V)((ToNum(u_457.Get(0)) * ToNum(p_465)))))) - (ToNum(u_457.Get(1)) * ToNum(q_466))))), Add(Add(y_449, ((V)((ToNum(u_457.Get(1)) * ToNum(p_465))))), ((V)((ToNum(u_457.Get(0)) * ToNum(q_466))))), h_455));
}, 2, "", true);
s_438.S("<path d=\"M").V(Call(P_458, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Q").V(Call(P_458, V.Undef, ((V)((-2D))), ((V)(6D)))).S(" ").V(Call(P_458, V.Undef, ((V)(10D)), ((V)(0D)))).S("Q").V(Call(P_458, V.Undef, ((V)((-2D))), ((V)((-6D))))).S(" ").V(Call(P_458, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Z\" fill=\"").V(c_453).S("\" stroke=\"#8a3416\" stroke-width=\"0.9\"/><path d=\"M").V(Call(P_458, V.Undef, ((V)((-9D))), ((V)(0D)))).S("L").V(Call(P_458, V.Undef, ((V)(9D)), ((V)(0D)))).S("\" stroke=\"#8a3416\" stroke-width=\"0.8\" opacity=\"0.6\"/>");
return default;
}, 1, "", true));
return ((V)(s_438.Str));
return default;
}, 0, "leaves", true), Fn((V _arrowThis476, int _argc469, V it_475, V _a472, V _a473, V _a474, V[] _rest470) => {
IC[] _ic477 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_65, "mud", ref _ic477[23]), "hs", ref _ic477[24]), ((V)((ToNum(GetC(GetC(DEF_65, "mud", ref _ic477[25]), "hw", ref _ic477[26])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_475, "s", ref _ic477[27])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_65, "mud", ref _ic477[28]), "hs", ref _ic477[29])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_65, "mud", ref _ic477[30]), "hw", ref _ic477[31])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_475, "s", ref _ic477[32])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true), Fn((V _arrowThis485, int _argc478, V it_484, V _a481, V _a482, V _a483, V[] _rest479) => {
IC[] _ic486 = _ic;
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_65, "slick", ref _ic486[33]), "hs", ref _ic486[34]), ((V)((ToNum(GetC(GetC(DEF_65, "slick", ref _ic486[35]), "hw", ref _ic486[36])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_484, "s", ref _ic486[37])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true), Fn((V _arrowThis493, int _argc487, V _a489, V _a490, V _a491, V _a492, V[] _rest488) => {
MC[] _mc506 = _mc;
double w_494 = 0;
double a_495 = 0;
double bw_496 = 0;
JsStrBuf s_497 = null;
w_494 = (0.27 * HW_28);
a_495 = 80D;
bw_496 = (w_494 - 11D);
s_497 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(pRr_69, V.Undef, ((V)(a_495)), ((V)(w_494)), ((V)(0D)), ((V)(12D)))).S("\" fill=\"#b8641c\"/><path d=\"").V(Call(pRr_69, V.Undef, ((V)((a_495 - 3D))), ((V)((w_494 - 3D))), ((V)(0.6)), ((V)(10D)))).S("\" fill=\"#ffc531\"/><path class=\"ygs-glow\" d=\"").V(Call(pRr_69, V.Undef, ((V)((a_495 - 9D))), ((V)((w_494 - 8D))), ((V)(1D)), ((V)(7D)))).S("\" fill=\"#ffe27a\"/>").End());
InvokeC(Arr(((V)((-44D))), ((V)((-4D))), ((V)(36D))), "forEach", ref _mc506[15], Fn((V _arrowThis505, int _argc498, V d_504, V _a501, V _a502, V _a503, V[] _rest499) => {
s_497.V(Call(pth_70, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((ToNum(d_504) - 8D))), ((V)((-bw_496))), ((V)(1.4))), Call(G3_31, V.Undef, Add(d_504, ((V)(16D))), ((V)(0D)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_504) - 8D))), ((V)(bw_496)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_504) - 22D))), ((V)(bw_496)), ((V)(1.4))), Call(G3_31, V.Undef, Add(d_504, ((V)(2D))), ((V)(0D)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_504) - 22D))), ((V)((-bw_496))), ((V)(1.4)))), ((V)("fill=\"#ff6a1a\" stroke=\"#fff4c2\" stroke-width=\"1.6\" stroke-linejoin=\"round\""))));
return default;
}, 1, "", true));
return ((V)(s_497.Str));
return default;
}, 0, "gold", true), Fn((V _arrowThis514, int _argc507, V it_513, V _a510, V _a511, V _a512, V[] _rest508) => {
IC[] _ic522 = _ic;
double w_515 = 0;
double a_516 = 0;
double H_517 = 0;
V h_518 = default;
V ln_519 = default;
V s_520 = default;
double bw_521 = 0;
w_515 = (ToNum((GetC(it_513, "hw", ref _ic522[38]) is var _t523 && Truthy(_t523) ? _t523 : ((V)(0.87)))) * HW_28);
a_516 = 48D;
H_517 = 36D;
h_518 = Fn((V _arrowThis531, int _argc524, V ds_530, V _a527, V _a528, V _a529, V[] _rest525) => {
return ((V)(((ToNum(Add(ds_530, ((V)(a_516)))) / (2D * a_516)) * H_517)));
}, 1, "", true);
ln_519 = ((V)("stroke=\"#5c3a1c\" stroke-width=\"1.6\" stroke-linejoin=\"round\""));
s_520 = Add(Add(Call(pth_70, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_516))), ((V)((-w_515))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)((-w_515))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)((-w_515))), ((V)(H_517)))), ((V)(JsStrBuf.Begin().S("fill=\"#8a5428\" ").V(ln_519).End()))), Call(pth_70, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(a_516)), ((V)((-w_515))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)(w_515)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)(w_515)), ((V)(H_517))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)((-w_515))), ((V)(H_517)))), ((V)(JsStrBuf.Begin().S("fill=\"#a86c38\" ").V(ln_519).End())))), Call(pth_70, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_516))), ((V)((-w_515))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)((-w_515))), ((V)(H_517))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)(w_515)), ((V)(H_517))), Call(G3_31, V.Undef, ((V)((-a_516))), ((V)(w_515)), ((V)(0D)))), ((V)(JsStrBuf.Begin().S("fill=\"#e2ad74\" ").V(ln_519).End()))));
{
double ds_532 = 0;
ds_532 = ((-a_516) + 16D);
while (true) {
if (!((ds_532 < (a_516 - 6D)))) break;
s_520 = ((V)(JsStrBuf.Begin().V(s_520).S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_532)), ((V)(((-w_515) + 1D))), Call(h_518, V.Undef, ((V)(ds_532)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_532)), ((V)((w_515 - 1D))), Call(h_518, V.Undef, ((V)(ds_532)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>").End()));
ds_532 = (ds_532 + 16D);
}
}
bw_521 = Min((w_515 - 8D), 36D);
s_520 = Add(s_520, Add(Call(pth_70, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((a_516 - 11D))), ((V)((-w_515))), Call(h_518, V.Undef, ((V)((a_516 - 11D))))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)((-w_515))), ((V)(H_517))), Call(G3_31, V.Undef, ((V)(a_516)), ((V)(w_515)), ((V)(H_517))), Call(G3_31, V.Undef, ((V)((a_516 - 11D))), ((V)(w_515)), Call(h_518, V.Undef, ((V)((a_516 - 11D)))))), ((V)("fill=\"#ffd84a\""))), Call(pth_70, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-17D))), ((V)((-bw_521))), Add(Call(h_518, V.Undef, ((V)((-17D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(17D)), ((V)(0D)), Add(Call(h_518, V.Undef, ((V)(17D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-17D))), ((V)(bw_521)), Add(Call(h_518, V.Undef, ((V)((-17D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-31D))), ((V)(bw_521)), Add(Call(h_518, V.Undef, ((V)((-31D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(2D)), ((V)(0D)), Add(Call(h_518, V.Undef, ((V)(2D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-31D))), ((V)((-bw_521))), Add(Call(h_518, V.Undef, ((V)((-31D)))), ((V)(0.5))))), ((V)("fill=\"#ffffff\" opacity=\"0.9\"")))));
return s_520;
return default;
}, 1, "ramp", true));
tree_72 = Fn((V _arrowThis543, int _argc534, V k_540, V c1_541, V c2_542, V _a539, V[] _rest535) => {
MC[] _mc558 = _mc;
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_540)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_540)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_540)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_540)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_540)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _mc558[16], Fn((V _arrowThis557, int _argc544, V _a546, V _a547, V _a548, V _a549, V[] _rest545) => {
V x_552 = default;
V y_554 = default;
V r_556 = default;
{ V _t550 = ListOf(_a546);
{ V _t551 = GetIdx(_t550, 0D);
x_552 = _t551; }
{ V _t553 = GetIdx(_t550, 1D);
y_554 = _t553; }
{ V _t555 = GetIdx(_t550, 2D);
r_556 = _t555; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_552) * ToNum(k_540)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_554) * ToNum(k_540)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_556) * ToNum(k_540)))))).S("\" fill=\"").V(c1_541).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc558[17], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_540)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_540)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_540)))))).S("\" fill=\"").V(c2_542).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_540)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_540)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_540)))))).S("\" fill=\"").V(c2_542).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_73 = Fn((V _arrowThis567, int _argc559, V k_565, V c_566, V _a563, V _a564, V[] _rest560) => {
MC[] _mc582 = _mc;
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_565)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _mc582[18], Fn((V _arrowThis581, int _argc568, V _a570, V _a571, V _a572, V _a573, V[] _rest569) => {
V x_576 = default;
V y_578 = default;
V r_580 = default;
{ V _t574 = ListOf(_a570);
{ V _t575 = GetIdx(_t574, 0D);
x_576 = _t575; }
{ V _t577 = GetIdx(_t574, 1D);
y_578 = _t577; }
{ V _t579 = GetIdx(_t574, 2D);
r_580 = _t579; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_576) * ToNum(k_565)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_578) * ToNum(k_565)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_580) * ToNum(k_565)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _mc582[19], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_565)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_565)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_565)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_566) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _mc582[20], Fn((V _arrowThis594, int _argc583, V _a585, V _a586, V _a587, V _a588, V[] _rest584) => {
V x_591 = default;
V y_593 = default;
{ V _t589 = ListOf(_a585);
{ V _t590 = GetIdx(_t589, 0D);
x_591 = _t590; }
{ V _t592 = GetIdx(_t589, 1D);
y_593 = _t592; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_591) * ToNum(k_565)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_593) * ToNum(k_565)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_565)))))).S("\" fill=\"").V(c_566).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc582[21], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_74 = Fn((V _arrowThis602, int _argc595, V sd_601, V _a598, V _a599, V _a600, V[] _rest596) => {
V R_603 = default;
JsStrBuf s_604 = null;
R_603 = Call(rnd_37, V.Undef, sd_601);
s_604 = JsStrBuf.Local("");
{
double i_605 = 0;
i_605 = 0D;
while (true) {
if (!((i_605 < 5D))) break;
double x_607 = 0;
double y_608 = 0;
double h_609 = 0;
V c_610 = default;
x_607 = ((ToNum(Call(R_603, V.Undef)) - 0.5) * 30D);
y_608 = ((ToNum(Call(R_603, V.Undef)) - 0.5) * 10D);
h_609 = (8D + (ToNum(Call(R_603, V.Undef)) * 8D));
c_610 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_605 % 5D));
s_604.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_607)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_608)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_608 - h_609))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_611 = 0;
j_611 = 0D;
while (true) {
if (!((j_611 < 5D))) break;
s_604.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_607 + (FdLibm.Cos((j_611 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_608 - h_609) + (FdLibm.Sin((j_611 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_610).S("\"/>");
j_611++;
}
}
s_604.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_607)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_608 - h_609))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_605++;
}
}
return ((V)(s_604.Str));
return default;
}, 1, "", true);
pinwheel_75 = Fn((V _arrowThis620, int _argc613, V c_619, V _a616, V _a617, V _a618, V[] _rest614) => {
MC[] _mc630 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _mc630[22], Fn((V _arrowThis629, int _argc621, V a_627, V i_628, V _a625, V _a626, V[] _rest622) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_627).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_619, ((V)("#ffffff")), c_619, ((V)("#ffd84a"))), i_628)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _mc630[23], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_76 = Fn((V _arrowThis637, int _argc631, V _a633, V _a634, V _a635, V _a636, V[] _rest632) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_77 = Fn((V _arrowThis644, int _argc638, V _a640, V _a641, V _a642, V _a643, V[] _rest639) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_78 = Fn((V _arrowThis651, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_79 = Fn((V _arrowThis658, int _argc652, V _a654, V _a655, V _a656, V _a657, V[] _rest653) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_80 = Fn((V _arrowThis665, int _argc659, V _a661, V _a662, V _a663, V _a664, V[] _rest660) => {
MC[] _mc676 = _mc;
IC[] _ic675 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic675[39]), V.Undef, ((V)(10D)))).V, "map", ref _mc676[24], Fn((V _arrowThis674, int _argc666, V __672, V i_673, V _a670, V _a671, V[] _rest667) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_673) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _mc676[25], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_81 = Fn((V _arrowThis683, int _argc677, V _a679, V _a680, V _a681, V _a682, V[] _rest678) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_82 = Fn((V _arrowThis690, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_83 = Fn((V _arrowThis697, int _argc691, V _a693, V _a694, V _a695, V _a696, V[] _rest692) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_84 = Fn((V _arrowThis704, int _argc698, V _a700, V _a701, V _a702, V _a703, V[] _rest699) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_85 = Fn((V _arrowThis712, int _argc705, V len_711, V _a708, V _a709, V _a710, V[] _rest706) => {
V s_713 = default;
V a_714 = default;
V b_715 = default;
V a2_716 = default;
V b2_717 = default;
s_713 = Call(gEl_35, V.Undef, ((V)((ToNum(len_711) / 2D))), ((V)(3D)), ((V)((ToNum(len_711) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_714 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_715 = Call(G3_31, V.Undef, len_711, ((V)(0D)), ((V)(9D)));
a2_716 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_717 = Call(G3_31, V.Undef, len_711, ((V)(0D)), ((V)(18D)));
s_713 = ((V)(JsStrBuf.Begin().V(s_713).S("<path d=\"M").V(Call(P2_30, V.Undef, a_714)).S("L").V(Call(P2_30, V.Undef, b_715)).S("M").V(Call(P2_30, V.Undef, a2_716)).S("L").V(Call(P2_30, V.Undef, b2_717)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_718 = 0;
d_718 = 0D;
while (true) {
if (!(Le(((V)(d_718)), len_711))) break;
Tup q_720 = default;
q_720 = CallT(G3_31, V.Undef, ((V)(d_718)), ((V)(0D)), ((V)(0D)));
s_713 = ((V)(JsStrBuf.Begin().V(s_713).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_720.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_720.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_720.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_720.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_720.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_720.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_720.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_720.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_718 = (d_718 + 14D);
}
}
return s_713;
return default;
}, 1, "", true);
bed_86 = Fn((V _arrowThis728, int _argc721, V sd_727, V _a724, V _a725, V _a726, V[] _rest722) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_727)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_74, V.Undef, sd_727)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _mc4231[510], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_67).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self729, int _argc730, V ctx_736, V _a733, V _a734, V _a735, V[] _rest731) => {
MC[] _mc3971 = _mc;
IC[] _ic3623 = _ic;
V bg_737 = default;
V fg_738 = default;
V W_739 = default;
V H_740 = default;
V look_741 = default;
V slideBg_742 = default;
V wL_743 = default;
V gMow_744 = default;
V gLawn_745 = default;
V gLawnFar_746 = default;
V skyR_747 = default;
V wB_748 = default;
V gCloud_749 = default;
V gStart_750 = default;
V gGround_751 = default;
V gEnd_752 = default;
V gDecal_753 = default;
V gShadow_754 = default;
V gBack_755 = default;
V scB_756 = default;
V wF_757 = default;
V gStartF_758 = default;
V gFront_759 = default;
V gNear_760 = default;
V gEndF_761 = default;
V gLawnNear_762 = default;
V gCloudF_763 = default;
V scF_764 = default;
V speedL_765 = default;
V hud_766 = default;
V meSh_767 = default;
V stands_768 = default;
V riderD_769 = default;
V sortIn_770 = default;
V addStand_771 = default;
V dropStand_772 = default;
V chunks_773 = default;
V Lp_774 = default;
V post_775 = default;
V spans_776 = default;
V qh_777 = default;
V strip_778 = default;
V edge2_779 = default;
V surface_780 = default;
Tup SHL_781 = default;
V shadow_782 = default;
V farWall_783 = default;
V nearSide_784 = default;
V addGround_785 = default;
V ins_786 = default;
V cloud_787 = default;
V buildChunk_788 = default;
V dropChunk_789 = default;
V ensure_790 = default;
V buildStatic_791 = default;
V items_792 = default;
double nextI_793 = 0;
V alive_794 = default;
V gen_795 = default;
V spawn_796 = default;
V despawn_797 = default;
V feed_798 = default;
V sp_799 = default;
V ARC_800 = default;
double arcL_801 = 0;
V arc_802 = default;
V spArc_803 = default;
V spSt_804 = default;
V spSh_805 = default;
V spTx_806 = default;
V tierG_807 = default;
V tierR_808 = default;
V tierTx_809 = default;
double spK_810 = 0;
V spAt_811 = default;
V meter_812 = default;
V nStreak_813 = default;
double NLINES_814 = 0;
V lines_815 = default;
V flash_816 = default;
V AU_817 = default;
V windOn_818 = default;
V windSet_819 = default;
V windOff_820 = default;
V me_821 = default;
V C0_822 = default;
V C1_823 = default;
V RIDE0_824 = default;
V RIDE1_825 = default;
double Z0_826 = 0;
V tNow_827 = default;
V friends_828 = default;
V pool_829 = default;
V dive_830 = default;
V WINGED_831 = default;
V HUP_832 = default;
V st_833 = default;
V scr_834 = default;
V pad_835 = default;
V padOn_836 = default;
double warm_837 = 0;
V pace_838 = default;
V lane_839 = default;
V reset_840 = default;
V drag_841 = default;
V api_842 = default;
V botSteer_843 = default;
V hits_844 = default;
V launch_845 = default;
V transition_846 = default;
V AC2_847 = default;
V NOAC_848 = default;
V snd_849 = default;
V beep_850 = default;
V diveScene_851 = default;
V poolScene_852 = default;
V camera_853 = default;
V place_854 = default;
V hud__855 = default;
if (_self729.IsNullish) _self729 = GlobalV;
sortIn_770 = Fn((V _self856, int _argc857, V o_863, V fr_864, V _a861, V _a862, V[] _rest858) => {
MC[] _mc870 = _mc;
IC[] _ic868 = _ic;
V par_865 = default;
V @ref_866 = default;
if (_self856.IsNullish) _self856 = GlobalV;
par_865 = (Truthy(fr_864) ? gFront_759 : gBack_755);
@ref_866 = V.Null;
{
V c_867 = default;
c_867 = GetC(par_865, "firstChild", ref _ic868[40]);
while (true) {
if (!(Truthy(c_867))) break;
if (Gt(GetC(c_867, "_d", ref _ic868[41]), GetC(o_863, "d", ref _ic868[42]))) {
@ref_866 = c_867;
break;
}
c_867 = GetC(c_867, "nextSibling", ref _ic868[43]);
}
}
SetC(GetC(o_863, "el", ref _ic868[45]), "_d", GetC(o_863, "d", ref _ic868[44]), ref _ic868[46]);
InvokeC(par_865, "insertBefore", ref _mc870[26], GetC(o_863, "el", ref _ic868[47]), @ref_866);
SetC(o_863, "fr", fr_864, ref _ic868[48]);
return default;
}, 2, "sortIn", false);
addStand_771 = Fn((V _self871, int _argc872, V html_878, V s_879, V l_880, V h_881, V[] _rest873) => {
MC[] _mc886 = _mc;
IC[] _ic885 = _ic;
V el_882 = default;
V o_883 = default;
if (_self871.IsNullish) _self871 = GlobalV;
el_882 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_879, l_880, (h_881 is var _t884 && Truthy(_t884) ? _t884 : ((V)(0D)))))).S(")").End()))));
SetC(el_882, "innerHTML", html_878, ref _ic885[49]);
o_883 = Lit(ref _sh[31], _ln[31], el_882, CallT(Wp_29, V.Undef, s_879, l_880, ((V)(0D))).Get(1), V.Null);
PushC(stands_768, ref _mc886[27], o_883);
Call(sortIn_770, V.Undef, o_883, (Gt(GetC(o_883, "d", ref _ic885[50]), riderD_769) ? V.True : V.False));
return o_883;
return default;
}, 4, "addStand", false);
dropStand_772 = Fn((V _self887, int _argc888, V o_894, V _a891, V _a892, V _a893, V[] _rest889) => {
MC[] _mc897 = _mc;
IC[] _ic896 = _ic;
V i_895 = default;
if (_self887.IsNullish) _self887 = GlobalV;
InvokeC(GetC(o_894, "el", ref _ic896[51]), "remove", ref _mc897[28]);
i_895 = InvokeC(stands_768, "indexOf", ref _mc897[29], o_894);
if (GeN(i_895, 0D)) {
InvokeC(stands_768, "splice", ref _mc897[30], i_895, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_780 = Fn((V _self898, int _argc899, V a_905, V b_906, V _a903, V _a904, V[] _rest900) => {
MC[] _mc921 = _mc;
IC[] _ic910 = _ic;
V L_907 = default;
JsStrBuf d_908 = null;
V R_909 = default;
if (_self898.IsNullish) _self898 = GlobalV;
L_907 = GetK(LOOK_66, look_741);
d_908 = new JsStrBuf("");
if (Le(b_906, a_905)) {
return ((V)(d_908.Str));
}
if (Truthy(GetC(L_907, "bands", ref _ic910[52]))) {
V n_911 = default;
n_911 = GetLen(GetC(L_907, "bands", ref _ic910[53]));
InvokeC(GetC(L_907, "bands", ref _ic910[54]), "forEach", ref _mc921[31], Fn((V _arrowThis920, int _argc912, V c_918, V i_919, V _a916, V _a917, V[] _rest913) => {
d_908.S("<path d=\"").V(Call(qh_777, V.Undef, a_905, b_906, ((V)(((-1D) + ((2D * ToNum(i_919)) / ToNum(n_911))))), ((V)(((-1D) + ((2D * ToNum(Add(i_919, ((V)(1D))))) / ToNum(n_911))))), ((V)(0D)))).S("\" fill=\"").V(c_918).S("\" stroke=\"").V(c_918).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_922 = 0;
s_922 = (System.Math.Floor((ToNum(a_905) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_922)), b_906))) break;
double x0_924 = 0;
double x1_925 = 0;
x0_924 = Max(s_922, ToNum(a_905));
x1_925 = Min((s_922 + 36D), ToNum(b_906));
d_908.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_924)), ((V)(x1_925)), ((V)((-1D))), ((V)(1D)), Call(HS_62, V.Undef, ((V)(x0_924))), Call(HS_62, V.Undef, ((V)(x1_925))))).S("\" fill=\"").V(GetIdx(GetC(L_907, "planks", ref _ic910[55]), ((double)(ToInt32(Round((s_922 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_907, "seam", ref _ic910[56])).S("\" stroke-width=\"1\"/>");
s_922 = (s_922 + 36D);
}
}
}
if (Truthy(GetC(L_907, "gut", ref _ic910[57]))) {
d_908.S("<path d=\"").V(Call(qh_777, V.Undef, a_905, b_906, ((V)((-1D))), ((V)((-0.9))), ((V)(0D)))).V(Call(qh_777, V.Undef, a_905, b_906, ((V)(0.9)), ((V)(1D)), ((V)(0D)))).S("\" fill=\"").V(GetC(L_907, "gut", ref _ic910[58])).S("\"/>");
d_908.S("<path d=\"").V(Call(edge2_779, V.Undef, a_905, b_906, ((V)((-0.9))), ((V)(0D)))).V(Call(edge2_779, V.Undef, a_905, b_906, ((V)(0.9)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V((GetC(L_907, "ol", ref _ic910[59]) is var _t926 && Truthy(_t926) ? _t926 : ((V)("#4b3b22")))).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.4\"/>");
}
{
foreach (V _k927 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_928 = default;
lb_928 = _k927;
{
double s_929 = 0;
s_929 = (System.Math.Floor((ToNum(a_905) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_929)), b_906))) break;
double x0_931 = 0;
double x1_932 = 0;
x0_931 = Max(s_929, ToNum(a_905));
x1_932 = Min((s_929 + 42D), ToNum(b_906));
if ((x1_932 > x0_931)) {
d_908.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_931)), ((V)(x1_932)), ((V)((ToNum(lb_928) - 0.04))), Add(lb_928, ((V)(0.04))), Call(HS_62, V.Undef, ((V)(x0_931))), Call(HS_62, V.Undef, ((V)(x1_932))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_907, "lane", ref _ic910[60]) is var _t933 && Truthy(_t933) ? _t933 : ((V)(1D)))).S("\"/>");
}
s_929 = (s_929 + 70D);
}
}
}
}
{
foreach (V _k934 in new JsIter(LANES_39)) {
V lc_935 = default;
lc_935 = _k934;
{
double s_936 = 0;
s_936 = ((System.Math.Ceiling((ToNum(a_905) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_936 + 30D))), b_906))) break;
d_908.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_936)), ((V)((ToNum(lc_935) - 0.22))), Call(HS_62, V.Undef, ((V)(s_936)))), Call(Wp_29, V.Undef, ((V)((s_936 + 22D))), lc_935, Call(HS_62, V.Undef, ((V)((s_936 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_936)), Add(lc_935, ((V)(0.22))), Call(HS_62, V.Undef, ((V)(s_936)))), Call(Wp_29, V.Undef, ((V)((s_936 - 12D))), Add(lc_935, ((V)(0.22))), Call(HS_62, V.Undef, ((V)((s_936 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_936 + 10D))), lc_935, Call(HS_62, V.Undef, ((V)((s_936 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_936 - 12D))), ((V)((ToNum(lc_935) - 0.22))), Call(HS_62, V.Undef, ((V)((s_936 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_907, "arrow", ref _ic910[61]) is var _t938 && Truthy(_t938) ? _t938 : ((V)(0.55)))).S("\"/>");
s_936 = (s_936 + 210D);
}
}
}
}
{
double s_939 = 0;
s_939 = (System.Math.Ceiling((ToNum(a_905) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_939)), b_906))) break;
V seam_941 = default;
seam_941 = (((s_939 % 150D) == 0D) ? V.True : V.False);
d_908.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_939)), ((V)((-1D))), Call(HS_62, V.Undef, ((V)(s_939)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_939)), ((V)(1D)), Call(HS_62, V.Undef, ((V)(s_939)))))).S("\" stroke=\"").V(GetC(L_907, "seam", ref _ic910[62])).S("\" stroke-width=\"").N((Truthy(seam_941) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_941) ? 0.75 : 0.45)).S("\"/>");
s_939 = (s_939 + 50D);
}
}
R_909 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_905)) + 7D))));
{
double k_942 = 0;
k_942 = 0D;
while (true) {
if (!((k_942 < 4D))) break;
V s_944 = default;
double l_945 = 0;
V e_946 = default;
s_944 = Add(a_905, ((V)((ToNum(Call(R_909, V.Undef)) * (ToNum(b_906) - ToNum(a_905))))));
l_945 = ((-0.8) + (ToNum(Call(R_909, V.Undef)) * 1.6));
e_946 = Add(Add(s_944, ((V)(26D))), ((V)((ToNum(Call(R_909, V.Undef)) * 20D))));
if (Lt(Add(s_944, ((V)(40D))), b_906)) {
d_908.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_944, ((V)(l_945)), Call(HS_62, V.Undef, s_944)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_946, ((V)(l_945)), Call(HS_62, V.Undef, e_946)))).S("\" stroke=\"").V(GetC(L_907, "shine", ref _ic910[63])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_942++;
}
}
return ((V)(d_908.Str));
return default;
}, 2, "surface", false);
addGround_785 = Fn((V _self947, int _argc948, V html_954, V s_955, V l_956, V _a953, V[] _rest949) => {
MC[] _mc964 = _mc;
IC[] _ic961 = _ic;
V par_957 = default;
V d_958 = default;
V el_959 = default;
V @ref_960 = default;
if (_self947.IsNullish) _self947 = GlobalV;
par_957 = (GtN(l_956, 0D) ? gLawnFar_746 : gLawnNear_762);
d_958 = CallT(Wp_29, V.Undef, s_955, l_956, ((V)(0D))).Get(1);
el_959 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_955, l_956, ((V)(0D))))).S(")").End()))));
SetC(el_959, "innerHTML", html_954, ref _ic961[64]);
SetC(el_959, "_d", d_958, ref _ic961[65]);
@ref_960 = V.Null;
{
V c_962 = default;
c_962 = GetC(par_957, "firstChild", ref _ic961[66]);
while (true) {
if (!(Truthy(c_962))) break;
if (Gt(GetC(c_962, "_d", ref _ic961[67]), d_958)) {
@ref_960 = c_962;
break;
}
c_962 = GetC(c_962, "nextSibling", ref _ic961[68]);
}
}
InvokeC(par_957, "insertBefore", ref _mc964[32], el_959, @ref_960);
return Lit(ref _sh[33], _ln[33], el_959);
return default;
}, 3, "addGround", false);
buildChunk_788 = Fn((V _self965, int _argc966, V i_972, V _a969, V _a970, V _a971, V[] _rest967) => {
MC[] _mc1041 = _mc;
IC[] _ic1022 = _ic;
double s0_973 = 0;
double s1_974 = 0;
V R_975 = default;
V sec_976 = default;
JsStrBuf d_977 = null;
JsStrBuf dn_978 = null;
JsStrBuf dc_979 = null;
V dcf_980 = default;
V clear_981 = default;
V gl_982 = default;
V g_983 = default;
V gn_984 = default;
V gc_985 = default;
V gcf_986 = default;
V st_987 = default;
double n_988 = 0;
if (_self965.IsNullish) _self965 = GlobalV;
s0_973 = (ToNum(i_972) * CS_46);
s1_974 = (s0_973 + CS_46);
R_975 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_972) * 37D)))));
sec_976 = Call(secAt_59, V.Undef, ((V)(s0_973)));
d_977 = JsStrBuf.Local("");
dn_978 = JsStrBuf.Local("");
dc_979 = JsStrBuf.Local("");
dcf_980 = ((V)(""));
clear_981 = Fn((V _arrowThis997, int _argc989, V s_995, V lp_996, V _a993, V _a994, V[] _rest990) => {
return ((((LtN(s_995, 60D) && GtN(s_995, (T0_55 - 170D))) && GtN(lp_996, (-170D))) && LtN(lp_996, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_998 = 0;
k_998 = 0D;
while (true) {
if (!((k_998 < 4D))) break;
double s_1000 = 0;
double lp_1001 = 0;
s_1000 = (s0_973 + (ToNum(Call(R_975, V.Undef)) * CS_46));
lp_1001 = ((k_998 > 1D) ? ((-90D) - (ToNum(Call(R_975, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_975, V.Undef)) * 380D)));
if (Truthy(Call(clear_981, V.Undef, ((V)(s_1000)), ((V)(lp_1001))))) {
goto _cont999;
}
d_977.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_975, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_975, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_998)), i_972))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1000)), ((V)(H1002(lp_1001))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_998) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont999: ;
k_998++;
}
}
{
double k_1004 = 0;
k_1004 = 0D;
while (true) {
if (!((k_1004 < 26D))) break;
double s_1006 = 0;
double lp_1007 = 0;
Tup p_1008 = default;
double q_1009 = 0;
s_1006 = (s0_973 + (ToNum(Call(R_975, V.Undef)) * CS_46));
lp_1007 = ((k_1004 < 11D) ? ((-75D) - (ToNum(Call(R_975, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_975, V.Undef)) * 420D)));
p_1008 = CallT(Wp_29, V.Undef, ((V)(s_1006)), ((V)(H1002(lp_1007))), ((V)(0D)));
q_1009 = (0.8 + (ToNum(Call(R_975, V.Undef)) * 0.5));
if (Truthy(Call(clear_981, V.Undef, ((V)(s_1006)), ((V)(lp_1007))))) {
goto _cont1005;
}
d_977.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1008.Get(0)) - (4D * q_1009)))))).S(" ").V(Call(r2_20, V.Undef, p_1008.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1009))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1009))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1009))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1009))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1009))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1009))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1009))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1009))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont1005: ;
k_1004++;
}
}
{
double k_1010 = 0;
k_1010 = 0D;
while (true) {
if (!((k_1010 < 8D))) break;
double s_1012 = 0;
double lp_1013 = 0;
Tup p_1014 = default;
V c_1015 = default;
s_1012 = (s0_973 + (ToNum(Call(R_975, V.Undef)) * CS_46));
lp_1013 = (LtN(Call(R_975, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_975, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_975, V.Undef)) * 380D)));
p_1014 = CallT(Wp_29, V.Undef, ((V)(s_1012)), ((V)(H1002(lp_1013))), ((V)(0D)));
c_1015 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1010 % 4D));
if (Truthy(Call(clear_981, V.Undef, ((V)(s_1012)), ((V)(lp_1013))))) {
goto _cont1011;
}
{
double j_1016 = 0;
j_1016 = 0D;
while (true) {
if (!((j_1016 < 5D))) break;
d_977.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1014.Get(0), ((V)((FdLibm.Cos((j_1016 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1014.Get(1), ((V)((FdLibm.Sin((j_1016 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1015).S("\"/>");
j_1016++;
}
}
_cont1011: ;
k_1010++;
}
}
if (SEqS(sec_976, "farm")) {
{
double k_1018 = 0;
k_1018 = 0D;
while (true) {
if (!((k_1018 < 2D))) break;
double s_1020 = 0;
double lp_1021 = 0;
s_1020 = (s0_973 + (ToNum(Call(R_975, V.Undef)) * CS_46));
lp_1021 = (120D + (ToNum(Call(R_975, V.Undef)) * 200D));
d_977.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1018)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1020)), ((V)(H1002(lp_1021))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1018++;
}
}
}
if (((s0_973 < RS_48) && (s1_974 > SD0_56))) {
d_977.V(Call(shadow_782, V.Undef, ((V)(Max(s0_973, SD0_56))), ((V)(Min(s1_974, RS_48)))));
}
gl_982 = Call(ins_786, V.Undef, gLawn_745, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_972);
SetC(gl_982, "innerHTML", ((V)(d_977.Str)), ref _ic1022[69]);
d_977.Set("");
if (((s0_973 < RS_48) && (s1_974 > SD0_56))) {
double a_1023 = 0;
double b_1024 = 0;
a_1023 = Max(s0_973, SD0_56);
b_1024 = Min(s1_974, RS_48);
d_977.V(Add(Call(surface_780, V.Undef, ((V)(a_1023)), ((V)(b_1024))), Call(farWall_783, V.Undef, ((V)(a_1023)), ((V)(b_1024)))));
dn_978.V(Call(nearSide_784, V.Undef, ((V)(a_1023)), ((V)(b_1024))));
}
g_983 = Call(ins_786, V.Undef, gGround_751, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_972);
SetC(g_983, "innerHTML", ((V)(d_977.Str)), ref _ic1022[70]);
gn_984 = Call(ins_786, V.Undef, gNear_760, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_972);
SetC(gn_984, "innerHTML", ((V)(dn_978.Str)), ref _ic1022[71]);
{
double k_1025 = 0;
k_1025 = 0D;
while (true) {
if (!((k_1025 < 5D))) break;
double s_1027 = 0;
V hs_1028 = default;
V far_1029 = default;
double l_1030 = 0;
double h_1031 = 0;
double q_1032 = 0;
s_1027 = (s0_973 + (ToNum(Call(R_975, V.Undef)) * CS_46));
hs_1028 = Call(HS_62, V.Undef, ((V)(s_1027)));
far_1029 = (LtN(Call(R_975, V.Undef), 0.55) ? V.True : V.False);
l_1030 = (Truthy(far_1029) ? (1.7 + (ToNum(Call(R_975, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_975, V.Undef)) * 2.8)));
h_1031 = ((ToNum(hs_1028) - 70D) - (ToNum(Call(R_975, V.Undef)) * 200D));
q_1032 = (0.7 + (ToNum(Call(R_975, V.Undef)) * 0.8));
if ((GtN(hs_1028, 240D) && (h_1031 > 60D))) {
dc_979.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1027)), ((V)(l_1030)), ((V)(h_1031))))).S(")\">").V(Call(cloud_787, V.Undef, ((V)(q_1032)), ((V)("#d6eaf6")))).S("</g>");
}
k_1025++;
}
}
Call(R_975, V.Undef);
Call(R_975, V.Undef);
Call(R_975, V.Undef);
Call(R_975, V.Undef);
Call(R_975, V.Undef);
gc_985 = Call(ins_786, V.Undef, gCloud_749, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_972);
SetC(gc_985, "innerHTML", ((V)(dc_979.Str)), ref _ic1022[72]);
gcf_986 = Call(ins_786, V.Undef, gCloudF_763, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_972);
SetC(gcf_986, "innerHTML", dcf_980, ref _ic1022[73]);
st_987 = Arr();
n_988 = (8D + System.Math.Floor((ToNum(Call(R_975, V.Undef)) * 4D)));
{
double k_1033 = 0;
k_1033 = 0D;
while (true) {
if (!((k_1033 < n_988))) break;
double s_1035 = 0;
V far_1036 = default;
V r_1037 = default;
V html_1038 = default;
V lp_1039 = default;
s_1035 = (s0_973 + (ToNum(Call(R_975, V.Undef)) * CS_46));
far_1036 = (LtN(Call(R_975, V.Undef), 0.62) ? V.True : V.False);
r_1037 = Call(R_975, V.Undef);
html_1038 = V.Undef;
lp_1039 = V.Undef;
if (Truthy(far_1036)) {
lp_1039 = ((V)((95D + (ToNum(Call(R_975, V.Undef)) * 380D))));
html_1038 = (SEqS(sec_976, "farm") ? (LtN(r_1037, 0.6) ? Call(sunflower_80, V.Undef) : Call(tree_72, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_976, "sprinkle") ? (LtN(r_1037, 0.45) ? Call(sprinkler_76, V.Undef) : (LtN(r_1037, 0.7) ? Call(pinwheel_75, V.Undef, ((V)("#5cb8ff"))) : Call(tree_72, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_976, "garden") ? (LtN(r_1037, 0.3) ? Call(birdhouse_77, V.Undef) : (LtN(r_1037, 0.55) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1037, 0.65) && GtN(lp_1039, 200D)) ? Call(shed_78, V.Undef) : Call(tree_72, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1037, 0.5) ? Call(tree_72, V.Undef, ((V)((0.8 + (ToNum(Call(R_975, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1037, 0.75) ? Call(bush_73, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_75, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1039 = ((V)(((-85D) - (ToNum(Call(R_975, V.Undef)) * 30D))));
html_1038 = (LtN(r_1037, 0.45) ? Call(flowers_74, V.Undef, ((V)(((ToNum(i_972) * 7D) + k_1033)))) : (LtN(r_1037, 0.55) ? Call(flowers_74, V.Undef, ((V)((((ToNum(i_972) * 7D) + k_1033) + 3D)))) : (LtN(r_1037, 0.65) ? Call(pinwheel_75, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1033 % 3D))) : ((V)("")))));
if (GeN(r_1037, 0.65)) {
lp_1039 = ((V)(((-140D) - (ToNum(Call(R_975, V.Undef)) * 180D))));
html_1038 = (GtN(r_1037, 0.9) ? Call(tree_72, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1037, 0.8) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)((SEqS(sec_976, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1037, 0.72) ? Call(fence_85, V.Undef, ((V)((84D + (Round((ToNum(Call(R_975, V.Undef)) * 3D)) * 14D))))) : Call(bed_86, V.Undef, ((V)(((ToNum(i_972) * 5D) + k_1033)))))));
}
}
if (Truthy((html_1038 is var _t1040 && !Truthy(_t1040) ? _t1040 : (!(Truthy(Call(clear_981, V.Undef, ((V)(s_1035)), lp_1039))) ? V.True : V.False)))) {
PushC(st_987, ref _mc1041[33], Call(addGround_785, V.Undef, html_1038, ((V)(s_1035)), ((V)(H1002(ToNum(lp_1039))))));
}
k_1033++;
}
}
InvokeC(chunks_773, "set", ref _mc1041[34], i_972, Lit(ref _sh[34], _ln[34], g_983, gn_984, gl_982, gc_985, gcf_986, st_987));
return default;
}, 1, "buildChunk", false);
dropChunk_789 = Fn((V _self1042, int _argc1043, V i_1049, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
MC[] _mc1051 = _mc;
IC[] _ic1052 = _ic;
V c_1050 = default;
if (_self1042.IsNullish) _self1042 = GlobalV;
c_1050 = InvokeC(chunks_773, "get", ref _mc1051[35], i_1049);
if (!(Truthy(c_1050))) {
return default;
}
InvokeC(GetC(c_1050, "g", ref _ic1052[74]), "remove", ref _mc1051[36]);
InvokeC(GetC(c_1050, "gn", ref _ic1052[75]), "remove", ref _mc1051[37]);
InvokeC(GetC(c_1050, "gl", ref _ic1052[76]), "remove", ref _mc1051[38]);
InvokeC(GetC(c_1050, "gc", ref _ic1052[77]), "remove", ref _mc1051[39]);
InvokeC(GetC(c_1050, "gcf", ref _ic1052[78]), "remove", ref _mc1051[40]);
InvokeC(GetC(c_1050, "st", ref _ic1052[79]), "forEach", ref _mc1051[41], dropStand_772);
InvokeC(chunks_773, "delete", ref _mc1051[42], i_1049);
return default;
}, 1, "dropChunk", false);
ensure_790 = Fn((V _self1053, int _argc1054, V sc_1060, V z_1061, V _a1058, V _a1059, V[] _rest1055) => {
MC[] _mc1065 = _mc;
double a_1062 = 0;
double b_1063 = 0;
if (_self1053.IsNullish) _self1053 = GlobalV;
a_1062 = System.Math.Floor(((ToNum(sc_1060) - (700D / ToNum(z_1061))) / CS_46));
b_1063 = System.Math.Floor((ToNum(Add(sc_1060, ((V)((1300D / ToNum(z_1061)))))) / CS_46));
{
foreach (V _k1064 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1065[43])).V)) {
V i_1066 = default;
i_1066 = _k1064;
if ((LtN(i_1066, a_1062) || GtN(i_1066, b_1063))) {
Call(dropChunk_789, V.Undef, i_1066);
}
}
}
{
double i_1067 = 0;
i_1067 = a_1062;
while (true) {
if (!((i_1067 <= b_1063))) break;
if (!(Truthy(InvokeC(chunks_773, "has", ref _mc1065[44], ((V)(i_1067)))))) {
Call(buildChunk_788, V.Undef, ((V)(i_1067)));
}
i_1067++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_791 = Fn((V _self1069, int _argc1070, V _a1072, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
MC[] _mc1119 = _mc;
IC[] _ic1108 = _ic;
V L_1076 = default;
JsStrBuf b_1077 = null;
JsStrBuf f_1078 = null;
double a_1079 = 0;
double z_1080 = 0;
double lN_1081 = 0;
double lF_1082 = 0;
double RT_1083 = 0;
V bar_1084 = default;
V fp_1085 = default;
double N_1086 = 0;
V sAt_1087 = default;
JsStrBuf lip_1088 = null;
V edge_1089 = default;
V rev_1090 = default;
V endArt_1091 = default;
V lipB_1092 = default;
JsStrBuf lipF_1093 = null;
V lad_1094 = default;
if (_self1069.IsNullish) _self1069 = GlobalV;
L_1076 = GetK(LOOK_66, look_741);
b_1077 = new JsStrBuf("");
f_1078 = JsStrBuf.Local("");
a_1079 = T0_55;
z_1080 = SD0_56;
lN_1081 = (-1.15);
lF_1082 = 1.15;
RT_1083 = (HT_60 + 56D);
bar_1084 = Fn((V _arrowThis1103, int _argc1095, V pts_1101, V w_1102, V _a1099, V _a1100, V[] _rest1096) => {
MC[] _mc1104 = _mc;
IC[] _ic1105 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1101, "map", ref _mc1104[45], P2_30), "join", ref _mc1104[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1076, "postD", ref _ic1105[80])).S("\" stroke-width=\"").V(Add(w_1102, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1101, "map", ref _mc1104[47], P2_30), "join", ref _mc1104[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1076, "post", ref _ic1105[81])).S("\" stroke-width=\"").V(w_1102).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1077.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1079 - 14D))), ((V)((z_1080 + 20D))), ((V)((lN_1081 - 0.15))), ((V)((lF_1082 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_775, V.Undef, L_1076, ((V)(a_1079)), ((V)(lF_1082)), ((V)(0D)), ((V)(RT_1083)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1076, ((V)(a_1079)), ((V)(lN_1081)), ((V)(0D)), ((V)(RT_1083)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1076, ((V)(z_1080)), ((V)(lF_1082)), ((V)(0D)), ((V)(RT_1083)), ((V)(7D))));
{
double h_1106 = 0;
h_1106 = 6D;
while (true) {
if (!(((h_1106 + 80D) < HT_60))) break;
b_1077.V(Add(Add(Add(Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lF_1082)), ((V)(h_1106))), Call(Wp_29, V.Undef, ((V)(z_1080)), ((V)(lF_1082)), ((V)((h_1106 + 80D))))), ((V)(3D))), Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1080)), ((V)(lF_1082)), ((V)(h_1106))), Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lF_1082)), ((V)((h_1106 + 80D))))), ((V)(3D)))), Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lN_1081)), ((V)(h_1106))), Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lF_1082)), ((V)((h_1106 + 80D))))), ((V)(3D)))), Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lF_1082)), ((V)(h_1106))), Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lN_1081)), ((V)((h_1106 + 80D))))), ((V)(3D)))));
h_1106 = (h_1106 + 92D);
}
}
b_1077.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1079)), ((V)(z_1080)), ((V)(lN_1081)), ((V)(lF_1082)), ((V)(HT_60)))).S("\" fill=\"").V(GetC(L_1076, "deck", ref _ic1108[82])).S("\" stroke=\"").V(GetC(L_1076, "postD", ref _ic1108[83])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1109 = 0;
s_1109 = (a_1079 + 22D);
while (true) {
if (!((s_1109 < (z_1080 - 5D)))) break;
b_1077.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1109)), ((V)(lN_1081)), ((V)(HT_60))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1109)), ((V)(lF_1082)), ((V)(HT_60))))).S("\" stroke=\"").V(GetC(L_1076, "postD", ref _ic1108[84])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1109 = (s_1109 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1119[49], Fn((V _arrowThis1118, int _argc1111, V h_1117, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
b_1077.V(Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lN_1081)), Add(((V)(HT_60)), h_1117)), Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lF_1082)), Add(((V)(HT_60)), h_1117)), Call(Wp_29, V.Undef, ((V)(z_1080)), ((V)(lF_1082)), Add(((V)(HT_60)), h_1117))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1120 = 0;
l_1120 = (lN_1081 + 0.38);
while (true) {
if (!((l_1120 < (lF_1082 - 0.1)))) break;
b_1077.V(Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(l_1120)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(l_1120)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
l_1120 = (l_1120 + 0.38);
}
}
{
double s_1122 = 0;
s_1122 = (a_1079 + 30D);
while (true) {
if (!((s_1122 < (z_1080 - 8D)))) break;
b_1077.V(Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1122)), ((V)(lF_1082)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(s_1122)), ((V)(lF_1082)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
s_1122 = (s_1122 + 30D);
}
}
b_1077.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1080)), ((V)(lF_1082)), ((V)((RT_1083 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1080)), ((V)(lF_1082)), ((V)((RT_1083 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1076, "bands", ref _ic1108[86])) ? GetI(GetC(L_1076, "bands", ref _ic1108[85]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1076, "postD", ref _ic1108[87])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lF_1082)), ((V)((RT_1083 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lF_1082)), ((V)((RT_1083 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1076, "bands", ref _ic1108[89])) ? GetI(GetC(L_1076, "bands", ref _ic1108[88]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1076, "postD", ref _ic1108[90])).S("\" stroke-width=\"1.5\"/>");
fp_1085 = Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lN_1081)), ((V)(RT_1083)));
b_1077.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1085)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1085, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1076, "postD", ref _ic1108[91])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1085, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1085, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1086 = 12D;
sAt_1087 = Fn((V _arrowThis1131, int _argc1124, V j_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
return ((V)((RS_48 + (((LEN_47 - RS_48) * ToNum(j_1130)) / N_1086))));
}, 1, "", true);
lip_1088 = new JsStrBuf("");
{
double j_1132 = 0;
j_1132 = 0D;
while (true) {
if (!((j_1132 < N_1086))) break;
V s0_1134 = default;
V s1_1135 = default;
V h0_1136 = default;
V h1_1137 = default;
s0_1134 = Call(sAt_1087, V.Undef, ((V)(j_1132)));
s1_1135 = Call(sAt_1087, V.Undef, ((V)((j_1132 + 1D))));
h0_1136 = Call(HS_62, V.Undef, s0_1134);
h1_1137 = Call(HS_62, V.Undef, s1_1135);
if (Truthy(GetC(L_1076, "bands", ref _ic1108[92]))) {
InvokeC(GetC(L_1076, "bands", ref _ic1108[94]), "forEach", ref _mc1119[50], Fn((V _arrowThis1146, int _argc1138, V c_1144, V i_1145, V _a1142, V _a1143, V[] _rest1139) => {
IC[] _ic1148 = _ic;
V n_1147 = default;
n_1147 = GetLen(GetC(L_1076, "bands", ref _ic1148[93]));
lip_1088.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1134, s1_1135, ((V)(((-1D) + ((2D * ToNum(i_1145)) / ToNum(n_1147))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1145, ((V)(1D))))) / ToNum(n_1147))))), h0_1136, h1_1137)).S("\" fill=\"").V(c_1144).S("\" stroke=\"").V(c_1144).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1088.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1134, s1_1135, ((V)((-1D))), ((V)(1D)), h0_1136, h1_1137)).S("\" fill=\"").V(GetIdx(GetC(L_1076, "planks", ref _ic1108[95]), ((double)(ToInt32(j_1132) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1076, "seam", ref _ic1108[96])).S("\" stroke-width=\"1\"/>");
}
lip_1088.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1134, ((V)((-1D))), h0_1136))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1134, ((V)(1D)), h0_1136))).S("\" stroke=\"").V(GetC(L_1076, "seam", ref _ic1108[97])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1132++;
}
}
edge_1089 = Fn((V _arrowThis1157, int _argc1149, V l_1155, V dh_1156, V _a1153, V _a1154, V[] _rest1150) => {
MC[] _mc1161 = _mc;
V o_1158 = default;
o_1158 = Arr();
{
double j_1159 = 0;
j_1159 = 0D;
while (true) {
if (!((j_1159 <= N_1086))) break;
PushC(o_1158, ref _mc1161[51], Call(Wp_29, V.Undef, Call(sAt_1087, V.Undef, ((V)(j_1159))), l_1155, Add(Call(HS_62, V.Undef, Call(sAt_1087, V.Undef, ((V)(j_1159)))), dh_1156)));
j_1159++;
}
}
return o_1158;
return default;
}, 2, "", true);
rev_1090 = Fn((V _arrowThis1169, int _argc1162, V q_1168, V _a1165, V _a1166, V _a1167, V[] _rest1163) => {
MC[] _mc1170 = _mc;
return InvokeC(InvokeC(q_1168, "slice", ref _mc1170[52]), "reverse", ref _mc1170[53]);
}, 1, "", true);
endArt_1091 = Fn((V _arrowThis1177, int _argc1171, V _a1173, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
V P_1178 = default;
double FZ_1179 = 0;
JsStrBuf e_1180 = null;
V pc_1181 = default;
P_1178 = FnTup((V _arrowThis1190, int _argc1182, V s_1188, V l_1189, V _a1186, V _a1187, V[] _rest1183) => {
return CallT(Wp_29, V.Undef, s_1188, l_1189, Add(Call(HS_62, V.Undef, s_1188), ((V)(0.6))));
}, 2, "", true);
FZ_1179 = (RS_48 - 1080D);
e_1180 = JsStrBuf.Local("");
{
double r_1191 = 0;
r_1191 = 0D;
while (true) {
if (!((r_1191 < 2D))) break;
{
double k_1193 = 0;
k_1193 = 0D;
while (true) {
if (!((k_1193 < 10D))) break;
e_1180.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1178, V.Undef, ((V)((FZ_1179 + (r_1191 * 26D)))), ((V)(((-1D) + (k_1193 / 5D))))), Call(P_1178, V.Undef, ((V)((FZ_1179 + ((r_1191 + 1D) * 26D)))), ((V)(((-1D) + (k_1193 / 5D))))), Call(P_1178, V.Undef, ((V)((FZ_1179 + ((r_1191 + 1D) * 26D)))), ((V)(((-1D) + ((k_1193 + 1D) / 5D))))), Call(P_1178, V.Undef, ((V)((FZ_1179 + (r_1191 * 26D)))), ((V)(((-1D) + ((k_1193 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1191 + k_1193)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1193++;
}
}
r_1191++;
}
}
pc_1181 = Fn((V _arrowThis1202, int _argc1195, V q_1201, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
MC[] _mc1210 = _mc;
V o_1203 = default;
o_1203 = Arr();
{
double j_1204 = 0;
j_1204 = 0D;
while (true) {
if (!(Lt(((V)(j_1204)), GetLen(q_1201)))) break;
V A_1206 = default;
V B_1207 = default;
A_1206 = GetIdx(q_1201, j_1204);
B_1207 = GetIdx(q_1201, ((j_1204 + 1D) % ToNum(GetLen(q_1201))));
{
double m_1208 = 0;
m_1208 = 0D;
while (true) {
if (!((m_1208 < 4D))) break;
PushC(o_1203, ref _mc1210[54], Call(P_1178, V.Undef, Call(lerp_19, V.Undef, GetI(A_1206, 0), GetI(B_1207, 0), ((V)((m_1208 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1206, 1), GetI(B_1207, 1), ((V)((m_1208 / 4D))))));
m_1208++;
}
}
j_1204++;
}
}
return o_1203;
return default;
}, 1, "", true);
{
double s0_1211 = 0;
s0_1211 = (LEN_47 - 246D);
while (true) {
if (!((s0_1211 > (FZ_1179 + 60D)))) break;
e_1180.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1181, V.Undef, Arr(Arr(((V)(s0_1211)), ((V)((-0.92)))), Arr(((V)((s0_1211 + 170D))), ((V)(0D))), Arr(((V)(s0_1211)), ((V)(0.92))), Arr(((V)((s0_1211 + 64D))), ((V)(0.92))), Arr(((V)((s0_1211 + 234D))), ((V)(0D))), Arr(((V)((s0_1211 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1211 = (s0_1211 - 260D);
}
}
return ((V)(e_1180.Str));
return default;
}, 0, "", true);
lipB_1092 = Call(shadow_782, V.Undef, ((V)(RS_48)), ((V)((LEN_47 + 10D))));
lipB_1092 = ((V)(JsStrBuf.Begin().V(lipB_1092).S(lip_1088.Str).V(Call(endArt_1091, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1089, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1119[55], Call(rev_1090, V.Undef, Call(edge_1089, V.Undef, ((V)(1D)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1076, "face", ref _ic1108[98])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1089, V.Undef, ((V)(1D)), ((V)(WH_51))), "concat", ref _mc1119[56], Call(rev_1090, V.Undef, Call(edge_1089, V.Undef, ((V)(1.12)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1076, "top", ref _ic1108[99])).S("\" stroke=\"").V(GetC(L_1076, "side", ref _ic1108[100])).S("\" stroke-width=\"1\"/>").End()));
lipF_1093 = JsStrBuf.Local("");
lipF_1093.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1089, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1119[57], Call(rev_1090, V.Undef, Call(edge_1089, V.Undef, ((V)((-1.12))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1076, "side", ref _ic1108[101])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1089, V.Undef, ((V)((-1.12))), ((V)(WH_51))), "concat", ref _mc1119[58], Call(rev_1090, V.Undef, Call(edge_1089, V.Undef, ((V)((-1D))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1076, "top", ref _ic1108[102])).S("\" stroke=\"").V(GetC(L_1076, "side", ref _ic1108[103])).S("\" stroke-width=\"1\"/>");
{
V hE_1213 = default;
V cap_1214 = default;
hE_1213 = Call(HS_62, V.Undef, ((V)(LEN_47)));
cap_1214 = Fn((V _arrowThis1223, int _argc1215, V l0_1221, V l1_1222, V _a1219, V _a1220, V[] _rest1216) => {
IC[] _ic1224 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1221, ((V)((ToNum(hE_1213) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1222, ((V)((ToNum(hE_1213) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1222, Add(hE_1213, ((V)(WH_51)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1221, Add(hE_1213, ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1076, "side", ref _ic1224[104])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1092 = ((V)(JsStrBuf.Begin().V(lipB_1092).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), ((V)((ToNum(hE_1213) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), ((V)((ToNum(hE_1213) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), hE_1213), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), hE_1213)))).S("\" fill=\"").V(GetC(L_1076, "side", ref _ic1108[105])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1D))), Add(hE_1213, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1D)), Add(hE_1213, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1214, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1093.V(Call(cap_1214, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_750, "innerHTML", ((V)(b_1077.Str)), ref _ic1108[106]);
SetC(gEnd_752, "innerHTML", lipB_1092, ref _ic1108[107]);
SetC(gEndF_761, "innerHTML", ((V)(lipF_1093.Str)), ref _ic1108[108]);
f_1078.V(Add(Call(post_775, V.Undef, L_1076, ((V)(a_1079)), ((V)(lN_1081)), ((V)(0D)), ((V)(RT_1083)), ((V)(7D))), Call(post_775, V.Undef, L_1076, ((V)(z_1080)), ((V)(lN_1081)), ((V)(0D)), ((V)(RT_1083)), ((V)(7D)))));
lad_1094 = FnTup((V _arrowThis1232, int _argc1225, V s_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
return new Tup(Call(Wp_29, V.Undef, s_1231, ((V)((lN_1081 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1231, ((V)(lN_1081)), ((V)((HT_60 + 18D)))));
}, 1, "", true);
f_1078.V(Add(Call(bar_1084, V.Undef, Call(lad_1094, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1084, V.Undef, Call(lad_1094, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1233 = 0;
h_1233 = 6D;
while (true) {
if (!(((h_1233 + 80D) < HT_60))) break;
f_1078.V(Add(Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lN_1081)), ((V)(h_1233))), Call(Wp_29, V.Undef, ((V)(z_1080)), ((V)(lN_1081)), ((V)((h_1233 + 80D))))), ((V)(3D))), Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1080)), ((V)(lN_1081)), ((V)(h_1233))), Call(Wp_29, V.Undef, ((V)(a_1079)), ((V)(lN_1081)), ((V)((h_1233 + 80D))))), ((V)(3D)))));
h_1233 = (h_1233 + 92D);
}
}
{
double k_1235 = 0;
k_1235 = 1D;
while (true) {
if (!((k_1235 <= 38D))) break;
double h_1237 = 0;
double l_1238 = 0;
h_1237 = ((k_1235 * HT_60) / 39D);
l_1238 = ((lN_1081 - 1D) + ((1D * h_1237) / (HT_60 + 18D)));
f_1078.V(Call(bar_1084, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1238)), ((V)(h_1237))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1238)), ((V)(h_1237)))), ((V)(3D))));
k_1235++;
}
}
SetC(gStartF_758, "innerHTML", ((V)(f_1078.Str)), ref _ic1108[109]);
return default;
}, 0, "buildStatic", false);
gen_795 = Fn((V _self1239, int _argc1240, V seed_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
MC[] _mc1320 = _mc;
V R_1247 = default;
V @out_1248 = default;
V SW_1249 = default;
V OUT_1250 = default;
double sw_1251 = 0;
V add_1252 = default;
V LN_1253 = default;
V rampRow_1254 = default;
double s_1255 = 0;
double GAP_1256 = 0;
double GAPL_1257 = 0;
V res_1258 = default;
V rowS_1259 = default;
double sh_1260 = 0;
double aft_1261 = 0;
if (_self1239.IsNullish) _self1239 = GlobalV;
R_1247 = Call(rnd_37, V.Undef, seed_1246);
@out_1248 = Arr();
SW_1249 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1250 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1251 = 0D;
add_1252 = Fn((V _arrowThis1272, int _argc1262, V t_1268, V s_1269, V l_1270, V x_1271, V[] _rest1263) => {
MC[] _mc1273 = _mc;
if (Truthy(GetK(OUT_1250, t_1268))) {
t_1268 = GetIdx(SW_1249, (sw_1251++ % 3D));
}
PushC(@out_1248, ref _mc1273[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1268, s_1269, l_1270, ((V)(0D))), GetK(DEF_65, t_1268), x_1271));
return default;
}, 4, "", true);
LN_1253 = LANES_39;
rampRow_1254 = Fn((V _arrowThis1281, int _argc1274, V s_1280, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
V r_1282 = default;
double n_1283 = 0;
double a_1284 = 0;
r_1282 = Call(R_1247, V.Undef);
n_1283 = (LtN(r_1282, 0.4) ? 1D : (LtN(r_1282, 0.8) ? 2D : 3D));
a_1284 = System.Math.Floor((ToNum(Call(R_1247, V.Undef)) * (4D - n_1283)));
Call(add_1252, V.Undef, ((V)("ramp")), s_1280, ((V)((ToNum(Add(GetIdx(LN_1253, a_1284), GetIdx(LN_1253, ((a_1284 + n_1283) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1283) - 0.03))))), ((V)(n_1283))));
Call(add_1252, V.Undef, ((V)("log")), Add(s_1280, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1255 = 740D;
while ((s_1255 < (RS_48 - 1150D))) {
V sec_1285 = default;
V r_1286 = default;
double ai_1287 = 0;
V A_1288 = default;
V B_1289 = default;
V soft_1290 = default;
sec_1285 = Call(secAt_59, V.Undef, ((V)(s_1255)));
r_1286 = Call(R_1247, V.Undef);
ai_1287 = System.Math.Floor((ToNum(Call(R_1247, V.Undef)) * 3D));
A_1288 = GetIdx(LN_1253, ai_1287);
B_1289 = GetIdx(LN_1253, (((ai_1287 + 1D) + System.Math.Floor((ToNum(Call(R_1247, V.Undef)) * 2D))) % 3D));
soft_1290 = Fn((V _arrowThis1297, int _argc1291, V _a1293, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1247, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1285, "meadow")) {
if (LtN(r_1286, 0.34)) {
Call(add_1252, V.Undef, Call(soft_1290, V.Undef), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.6)) {
Call(add_1252, V.Undef, ((V)("slick")), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.85)) {
Call(add_1252, V.Undef, Call(soft_1290, V.Undef), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("slick")), ((V)((s_1255 + 20D))), B_1289);
} else {
if ((s_1255 > 3000D)) {
Call(rampRow_1254, V.Undef, ((V)(s_1255)));
} else {
Call(add_1252, V.Undef, Call(soft_1290, V.Undef), ((V)(s_1255)), A_1288);
}
}
}
}
} else {
if (SEqS(sec_1285, "garden")) {
if (LtN(r_1286, 0.25)) {
Call(add_1252, V.Undef, ((V)("gnome")), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.45)) {
Call(add_1252, V.Undef, ((V)("gnome")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("bucket")), ((V)((s_1255 + 200D))), B_1289);
} else {
if (LtN(r_1286, 0.6)) {
Call(add_1252, V.Undef, ((V)("mud")), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.8)) {
Call(add_1252, V.Undef, ((V)("slick")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("gnome")), ((V)((s_1255 + 190D))), A_1288);
} else {
if (LtN(r_1286, 0.9)) {
Call(add_1252, V.Undef, ((V)("gold")), ((V)(s_1255)), A_1288);
} else {
Call(rampRow_1254, V.Undef, ((V)(s_1255)));
}
}
}
}
}
} else {
if (SEqS(sec_1285, "farm")) {
if (LtN(r_1286, 0.25)) {
Call(add_1252, V.Undef, ((V)("hay")), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.45)) {
Call(add_1252, V.Undef, ((V)("hay")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("hay")), ((V)((s_1255 + 210D))), B_1289);
} else {
if (LtN(r_1286, 0.62)) {
Call(rampRow_1254, V.Undef, ((V)(s_1255)));
} else {
if (LtN(r_1286, 0.78)) {
Call(add_1252, V.Undef, ((V)("mud")), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.92)) {
Call(add_1252, V.Undef, ((V)("hay")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("slick")), ((V)(s_1255)), B_1289);
} else {
Call(add_1252, V.Undef, ((V)("hay")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("gold")), ((V)((s_1255 + 160D))), B_1289);
}
}
}
}
}
} else {
if (SEqS(sec_1285, "sprinkle")) {
if (LtN(r_1286, 0.28)) {
Call(add_1252, V.Undef, ((V)("slick")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("slick")), ((V)((s_1255 + 200D))), B_1289);
} else {
if (LtN(r_1286, 0.45)) {
Call(add_1252, V.Undef, ((V)("rock")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("slick")), ((V)(s_1255)), B_1289);
} else {
if (LtN(r_1286, 0.62)) {
Call(add_1252, V.Undef, ((V)("rock")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("rock")), ((V)((s_1255 + 210D))), B_1289);
} else {
if (LtN(r_1286, 0.74)) {
Call(add_1252, V.Undef, ((V)("mud")), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.86)) {
Call(add_1252, V.Undef, ((V)("gold")), ((V)(s_1255)), A_1288);
} else {
Call(rampRow_1254, V.Undef, ((V)(s_1255)));
}
}
}
}
}
} else {
if (LtN(r_1286, 0.3)) {
Call(add_1252, V.Undef, ((V)("rock")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("gnome")), ((V)((s_1255 + 210D))), B_1289);
} else {
if (LtN(r_1286, 0.55)) {
Call(add_1252, V.Undef, ((V)("slick")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("rock")), ((V)((s_1255 + 200D))), A_1288);
} else {
if (LtN(r_1286, 0.75)) {
Call(add_1252, V.Undef, ((V)("hay")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("slick")), ((V)(s_1255)), B_1289);
} else {
if (LtN(r_1286, 0.82)) {
Call(add_1252, V.Undef, ((V)("mud")), ((V)(s_1255)), A_1288);
} else {
if (LtN(r_1286, 0.92)) {
Call(rampRow_1254, V.Undef, ((V)(s_1255)));
} else {
Call(add_1252, V.Undef, ((V)("rock")), ((V)(s_1255)), A_1288);
Call(add_1252, V.Undef, ((V)("gold")), ((V)((s_1255 + 170D))), B_1289);
}
}
}
}
}
}
}
}
}
s_1255 = (s_1255 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1255 / LEN_47))))) * (0.88 + (ToNum(Call(R_1247, V.Undef)) * 0.3))));
}
GAP_1256 = 460D;
GAPL_1257 = 1150D;
res_1258 = Arr();
rowS_1259 = ((V)((-1000000000D)));
sh_1260 = 0D;
aft_1261 = 0D;
InvokeC(InvokeC(@out_1248, "sort", ref _mc1320[62], Fn((V _arrowThis1318, int _argc1310, V a_1316, V b_1317, V _a1314, V _a1315, V[] _rest1311) => {
IC[] _ic1319 = _ic;
return ((V)((ToNum(GetC(a_1316, "s", ref _ic1319[116])) - ToNum(GetC(b_1317, "s", ref _ic1319[117])))));
}, 2, "", true)), "forEach", ref _mc1320[63], Fn((V _arrowThis1305, int _argc1298, V q_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
MC[] _mc1309 = _mc;
IC[] _ic1308 = _ic;
double g_1306 = 0;
double gp_1307 = 0;
OpSetC(q_1304, "s", 0, ((V)(sh_1260)), ref _ic1308[110]);
g_1306 = (ToNum(GetC(q_1304, "s", ref _ic1308[111])) - ToNum(rowS_1259));
if (SEqS(GetC(q_1304, "t", ref _ic1308[112]), "log")) {
rowS_1259 = GetC(q_1304, "s", ref _ic1308[113]);
aft_1261 = 1D;
PushC(res_1258, ref _mc1309[60], q_1304);
return default;
}
gp_1307 = (NumTruthy(aft_1261) ? GAPL_1257 : GAP_1256);
if (((g_1306 >= 40D) && (g_1306 < gp_1307))) {
sh_1260 = (sh_1260 + (gp_1307 - g_1306));
OpSetC(q_1304, "s", 0, ((V)((gp_1307 - g_1306))), ref _ic1308[114]);
}
if ((g_1306 >= 40D)) {
rowS_1259 = GetC(q_1304, "s", ref _ic1308[115]);
aft_1261 = 0D;
}
PushC(res_1258, ref _mc1309[61], q_1304);
return default;
}, 1, "", true));
return InvokeC(res_1258, "filter", ref _mc1320[64], Fn((V _arrowThis1328, int _argc1321, V q_1327, V _a1324, V _a1325, V _a1326, V[] _rest1322) => {
IC[] _ic1329 = _ic;
return ((LtN(GetC(q_1327, "s", ref _ic1329[118]), (RS_48 - 1150D)) && (!SEqS(GetC(q_1327, "t", ref _ic1329[119]), "slick") || LtN(Call(R_1247, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_796 = Fn((V _self1330, int _argc1331, V it_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
MC[] _mc1340 = _mc;
IC[] _ic1339 = _ic;
V html_1338 = default;
if (_self1330.IsNullish) _self1330 = GlobalV;
html_1338 = InvokeK(ART_71, GetC(it_1337, "t", ref _ic1339[120]), it_1337);
if (Truthy(GetC(it_1337, "flat", ref _ic1339[121]))) {
SetC(it_1337, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1337, "s", ref _ic1339[122]), GetC(it_1337, "l", ref _ic1339[123]), Call(HS_62, V.Undef, GetC(it_1337, "s", ref _ic1339[124]))))).S(")").End()))), gDecal_753), ref _ic1339[125]);
SetC(GetC(it_1337, "el", ref _ic1339[126]), "innerHTML", html_1338, ref _ic1339[127]);
} else {
SetC(it_1337, "o", Call(addStand_771, V.Undef, html_1338, GetC(it_1337, "s", ref _ic1339[128]), GetC(it_1337, "l", ref _ic1339[129]), Call(HS_62, V.Undef, GetC(it_1337, "s", ref _ic1339[130]))), ref _ic1339[131]);
SetC(it_1337, "el", GetC(GetC(it_1337, "o", ref _ic1339[132]), "el", ref _ic1339[133]), ref _ic1339[134]);
}
PushC(alive_794, ref _mc1340[65], it_1337);
return default;
}, 1, "spawn", false);
despawn_797 = Fn((V _self1341, int _argc1342, V it_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
MC[] _mc1350 = _mc;
IC[] _ic1349 = _ic;
if (_self1341.IsNullish) _self1341 = GlobalV;
if (Truthy(GetC(it_1348, "o", ref _ic1349[135]))) {
Call(dropStand_772, V.Undef, GetC(it_1348, "o", ref _ic1349[136]));
} else {
if (Truthy(GetC(it_1348, "el", ref _ic1349[137]))) {
InvokeC(GetC(it_1348, "el", ref _ic1349[138]), "remove", ref _mc1350[66]);
}
}
SetC(it_1348, "el", SetC(it_1348, "o", V.Null, ref _ic1349[139]), ref _ic1349[140]);
return default;
}, 1, "despawn", false);
feed_798 = Fn((V _self1351, int _argc1352, V sc_1358, V z_1359, V _a1356, V _a1357, V[] _rest1353) => {
MC[] _mc1365 = _mc;
IC[] _ic1362 = _ic;
double lo_1360 = 0;
V hi_1361 = default;
if (_self1351.IsNullish) _self1351 = GlobalV;
lo_1360 = (ToNum(sc_1358) - (700D / ToNum(z_1359)));
hi_1361 = Add(sc_1358, ((V)((1300D / ToNum(z_1359)))));
while ((Lt(((V)(nextI_793)), GetLen(items_792)) && Lt(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1362[141]), hi_1361))) {
if (GtN(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1362[142]), lo_1360)) {
Call(spawn_796, V.Undef, GetIdx(items_792, nextI_793));
}
nextI_793++;
}
{
double i_1363 = 0;
i_1363 = (ToNum(GetLen(alive_794)) - 1D);
while (true) {
if (!((i_1363 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_794, i_1363), "s", ref _ic1362[143]), lo_1360)) {
Call(despawn_797, V.Undef, GetIdx(alive_794, i_1363));
InvokeC(alive_794, "splice", ref _mc1365[67], ((V)(i_1363)), ((V)(1D)));
}
i_1363--;
}
}
return default;
}, 2, "feed", false);
meter_812 = Fn((V _self1366, int _argc1367, V v_1373, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {
MC[] _mc1381 = _mc;
IC[] _ic1385 = _ic;
double k_1374 = 0;
Tup tr_1375 = default;
V fl_1376 = default;
JsStrBuf sd_1377 = null;
if (_self1366.IsNullish) _self1366 = GlobalV;
k_1374 = Round(ToNum(v_1373));
if (Truthy((((k_1374 == spK_810) ? V.True : V.False) is var _t1380 && Truthy(_t1380) ? _t1380 : ((((V)(k_1374)) is var _t1378 && !Truthy(_t1378) ? _t1378 : (((ToNum(tNow_827) - ToNum(spAt_811)) < 125D) ? V.True : V.False)) is var _t1379 && !Truthy(_t1379) ? _t1379 : (Ge(tNow_827, spAt_811) ? V.True : V.False))))) {
return default;
}
spK_810 = k_1374;
spAt_811 = tNow_827;
tr_1375 = CallT(tierOf_64, V.Undef, ((V)(k_1374)));
fl_1376 = Call(r2_20, V.Undef, ((V)((arcL_801 * ToNum(Call(cl_18, V.Undef, ((V)((k_1374 / 110D))), ((V)(0D)), ((V)(1D))))))));
InvokeC(spArc_803, "setAttribute", ref _mc1381[68], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(fl_1376).S(" 999").End())));
InvokeC(spArc_803, "setAttribute", ref _mc1381[69], ((V)("stroke")), ((V)(((k_1374 < 42D) ? "#3aa774" : ((k_1374 < 60D) ? "#2fa9c4" : ((k_1374 < 80D) ? "#f0a020" : ((k_1374 < 100D) ? "#f06a30" : "#e8407e")))))));
sd_1377 = JsStrBuf.Local("");
{
double q_1382 = 0;
q_1382 = 3D;
while (true) {
if (!(Lt(((V)((q_1382 + 3D))), fl_1376))) break;
sd_1377.V(Call(r2_20, V.Undef, ((V)(Min(3D, ((ToNum(fl_1376) - q_1382) - 3D)))))).S(" 2.4 ");
q_1382 = (q_1382 + 5.4);
}
}
InvokeC(spSt_804, "setAttribute", ref _mc1381[70], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V((((V)(sd_1377.Str)) is var _t1384 && Truthy(_t1384) ? _t1384 : ((V)("0 ")))).S("999").End())));
InvokeC(spSh_805, "setAttribute", ref _mc1381[71], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(Max(0D, ((ToNum(fl_1376) * 0.93) - 4D)))))).S(" 999").End())));
SetC(spTx_806, "textContent", ((V)(ToStrS(((V)(k_1374))))), ref _ic1385[144]);
if (!SEq(GetC(tierTx_809, "textContent", ref _ic1385[145]), tr_1375.Get(1))) {
SetC(tierTx_809, "textContent", tr_1375.Get(1), ref _ic1385[146]);
InvokeC(tierR_808, "setAttribute", ref _mc1381[72], ((V)("fill")), ((V)(((k_1374 < 42D) ? "#5fb8ff" : ((k_1374 < 60D) ? "#3c9fdc" : ((k_1374 < 80D) ? "#2ba7a6" : ((k_1374 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_818 = Fn((V _self1386, int _argc1387, V _a1389, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
MC[] _mc1394 = _mc;
IC[] _ic1393 = _ic;
if (_self1386.IsNullish) _self1386 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1393[147]), "getItem", ref _mc1394[73], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1395) {
V e_1396 = default;
e_1396 = Caught(_ex1395);

}
if (Truthy(AU_817)) {
return default;
}
try {
V AC_1397 = default;
V c_1398 = default;
double n_1399 = 0;
V b_1400 = default;
V d_1401 = default;
V src_1402 = default;
V f_1403 = default;
V g_1404 = default;
AC_1397 = (GetC(GV("window", ref _ic1393[148]), "AudioContext", ref _ic1393[149]) is var _t1405 && Truthy(_t1405) ? _t1405 : GetC(GV("window", ref _ic1393[150]), "webkitAudioContext", ref _ic1393[151]));
c_1398 = New(AC_1397);
n_1399 = (ToNum(GetC(c_1398, "sampleRate", ref _ic1393[152])) * 2D);
b_1400 = InvokeC(c_1398, "createBuffer", ref _mc1394[74], ((V)(1D)), ((V)(n_1399)), GetC(c_1398, "sampleRate", ref _ic1393[153]));
d_1401 = InvokeC(b_1400, "getChannelData", ref _mc1394[75], ((V)(0D)));
{
double i_1406 = 0;
i_1406 = 0D;
while (true) {
if (!((i_1406 < n_1399))) break;
SetIdx(d_1401, i_1406, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1393[154]), "random", ref _mc1394[76])) * 2D) - 1D))));
i_1406++;
}
}
src_1402 = InvokeC(c_1398, "createBufferSource", ref _mc1394[77]);
SetC(src_1402, "buffer", b_1400, ref _ic1393[155]);
SetC(src_1402, "loop", (true ? V.True : V.False), ref _ic1393[156]);
f_1403 = InvokeC(c_1398, "createBiquadFilter", ref _mc1394[78]);
SetC(f_1403, "type", ((V)("bandpass")), ref _ic1393[157]);
SetC(GetC(f_1403, "Q", ref _ic1393[158]), "value", ((V)(0.9)), ref _ic1393[159]);
g_1404 = InvokeC(c_1398, "createGain", ref _mc1394[79]);
SetC(GetC(g_1404, "gain", ref _ic1393[160]), "value", ((V)(0D)), ref _ic1393[161]);
InvokeC(src_1402, "connect", ref _mc1394[80], f_1403);
InvokeC(f_1403, "connect", ref _mc1394[81], g_1404);
InvokeC(g_1404, "connect", ref _mc1394[82], GetC(c_1398, "destination", ref _ic1393[162]));
InvokeC(src_1402, "start", ref _mc1394[83]);
AU_817 = Lit(ref _sh[39], _ln[39], c_1398, f_1403, g_1404, src_1402);
} catch (System.Exception _ex1408) {
V e_1409 = default;
e_1409 = Caught(_ex1408);
AU_817 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_819 = Fn((V _self1410, int _argc1411, V v_1417, V on_1418, V _a1415, V _a1416, V[] _rest1412) => {
MC[] _mc1421 = _mc;
IC[] _ic1420 = _ic;
V t_1419 = default;
if (_self1410.IsNullish) _self1410 = GlobalV;
if (!(Truthy(AU_817))) {
return default;
}
t_1419 = GetC(GetC(AU_817, "c", ref _ic1420[163]), "currentTime", ref _ic1420[164]);
InvokeC(GetC(GetC(AU_817, "f", ref _ic1420[165]), "frequency", ref _ic1420[166]), "setTargetAtTime", ref _mc1421[84], ((V)((260D + (ToNum(v_1417) * 13D)))), t_1419, ((V)(0.12)));
InvokeC(GetC(GetC(AU_817, "g", ref _ic1420[167]), "gain", ref _ic1420[168]), "setTargetAtTime", ref _mc1421[85], (Truthy(on_1418) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1417) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1419, ((V)((Truthy(on_1418) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_820 = Fn((V _self1422, int _argc1423, V _a1425, V _a1426, V _a1427, V _a1428, V[] _rest1424) => {
MC[] _mc1431 = _mc;
IC[] _ic1430 = _ic;
V a_1429 = default;
if (_self1422.IsNullish) _self1422 = GlobalV;
if (!(Truthy(AU_817))) {
return default;
}
a_1429 = AU_817;
AU_817 = V.Null;
try {
InvokeC(GetC(GetC(a_1429, "g", ref _ic1430[171]), "gain", ref _ic1430[172]), "setTargetAtTime", ref _mc1431[86], ((V)(0D)), GetC(GetC(a_1429, "c", ref _ic1430[169]), "currentTime", ref _ic1430[170]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1430[177]), V.Undef, Fn((V _arrowThis1449, int _argc1443, V _a1445, V _a1446, V _a1447, V _a1448, V[] _rest1444) => {
MC[] _mc1451 = _mc;
IC[] _ic1450 = _ic;
try {
InvokeC(GetC(a_1429, "src", ref _ic1450[175]), "stop", ref _mc1451[89]);
InvokeC(GetC(a_1429, "c", ref _ic1450[176]), "close", ref _mc1451[90]);
} catch (System.Exception _ex1452) {
V e_1442 = default;
e_1442 = Caught(_ex1452);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1453) {
V e_1454 = default;
e_1454 = Caught(_ex1453);

}
return default;
}, 0, "windOff", false);
padOn_836 = Fn((V _self1455, int _argc1456, V on_1462, V _a1459, V _a1460, V _a1461, V[] _rest1457) => {
MC[] _mc1465 = _mc;
IC[] _ic1464 = _ic;
if (_self1455.IsNullish) _self1455 = GlobalV;
if (Truthy((on_1462 is var _t1463 && !Truthy(_t1463) ? _t1463 : (!(Truthy(pad_835)) ? V.True : V.False)))) {
pad_835 = InvokeC(ctx_736, "D", ref _mc1465[91], ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_736, "crl", ref _ic1464[178]), "parentNode", ref _ic1464[179]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1465[99], Fn((V _arrowThis1479, int _argc1466, V _a1468, V _a1469, V _a1470, V _a1471, V[] _rest1467) => {
MC[] _mc1481 = _mc;
IC[] _ic1482 = _ic;
V b_1480 = default;
V d_1474 = default;
V side_1476 = default;
V path_1478 = default;
{ V _t1472 = ListOf(_a1468);
{ V _t1473 = GetIdx(_t1472, 0D);
d_1474 = _t1473; }
{ V _t1475 = GetIdx(_t1472, 1D);
side_1476 = _t1475; }
{ V _t1477 = GetIdx(_t1472, 2D);
path_1478 = _t1477; }
}
b_1480 = InvokeC(ctx_736, "D", ref _mc1481[92], ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1476).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_835);
SetC(b_1480, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1478).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1482[180]);
InvokeC(b_1480, "addEventListener", ref _mc1481[95], ((V)("pointerdown")), Fn((V _arrowThis1490, int _argc1483, V e_1489, V _a1486, V _a1487, V _a1488, V[] _rest1484) => {
MC[] _mc1491 = _mc;
IC[] _ic1492 = _ic;
InvokeC(e_1489, "preventDefault", ref _mc1491[93]);
InvokeC(e_1489, "stopPropagation", ref _mc1491[94]);
if (!SEqS(GetC(st_833, "phase", ref _ic1492[181]), "ride")) {
return default;
}
Call(lane_839, V.Undef, d_1474);
SetC(GetC(b_1480, "style", ref _ic1492[182]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1492[183]);
Call(GV("setTimeout", ref _ic1492[188]), V.Undef, Fn((V _arrowThis1507, int _argc1501, V _a1503, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
IC[] _ic1508 = _ic;
SetC(GetC(b_1480, "style", ref _ic1508[186]), "transform", ((V)("")), ref _ic1508[187]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1481[98], Fn((V _arrowThis1516, int _argc1509, V ev_1515, V _a1512, V _a1513, V _a1514, V[] _rest1510) => {
MC[] _mc1526 = _mc;
return InvokeC(b_1480, "addEventListener", ref _mc1526[97], ev_1515, Fn((V _arrowThis1524, int _argc1517, V e_1523, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
MC[] _mc1525 = _mc;
return InvokeC(e_1523, "stopPropagation", ref _mc1525[96]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_835)) {
SetC(GetC(pad_835, "style", ref _ic1464[189]), "display", ((V)((Truthy(on_1462) ? "" : "none"))), ref _ic1464[190]);
}
return default;
}, 1, "padOn", false);
pace_838 = Fn((V _self1527, int _argc1528, V n_1534, V m_1535, V _a1532, V _a1533, V[] _rest1529) => {
MC[] _mc1551 = _mc;
IC[] _ic1537 = _ic;
V P_1536 = default;
if (_self1527.IsNullish) _self1527 = GlobalV;
P_1536 = GetC(GV("window", ref _ic1537[191]), "__ygPace", ref _ic1537[192]);
if (Truthy((n_1534 is var _t1538 && !Truthy(_t1538) ? _t1538 : P_1536))) {
n_1534 = ((V)(System.Math.Floor((ToNum(P_1536) / 10D))));
m_1535 = ((V)((ToNum(P_1536) % 10D)));
}
InvokeC(friends_828, "forEach", ref _mc1551[100], Fn((V _arrowThis1547, int _argc1539, V f_1545, V i_1546, V _a1543, V _a1544, V[] _rest1540) => {
IC[] _ic1549 = _ic;
V I_1548 = default;
I_1548 = GetC(GetC(f_1545, "c", ref _ic1549[193]), "I", ref _ic1549[194]);
if (Truthy(I_1548)) {
SetC(I_1548, "sqHold", (!(Truthy(n_1534)) ? V.True : V.False), ref _ic1549[195]);
SetC(I_1548, "sqEvery", (n_1534 is var _t1550 && Truthy(_t1550) ? _t1550 : ((V)(2D))), ref _ic1549[196]);
SetC(I_1548, "sqK", i_1546, ref _ic1549[197]);
}
return default;
}, 2, "", true));
if (Truthy(GetC(me_821, "I", ref _ic1537[198]))) {
SetC(GetC(me_821, "I", ref _ic1537[199]), "sqEvery", (m_1535 is var _t1552 && Truthy(_t1552) ? _t1552 : ((V)(1D))), ref _ic1537[200]);
SetC(GetC(me_821, "I", ref _ic1537[201]), "sqK", ((V)(0D)), ref _ic1537[202]);
}
return default;
}, 2, "pace", false);
lane_839 = Fn((V _self1553, int _argc1554, V d_1560, V _a1557, V _a1558, V _a1559, V[] _rest1555) => {
IC[] _ic1562 = _ic;
V o_1561 = default;
if (_self1553.IsNullish) _self1553 = GlobalV;
o_1561 = GetC(st_833, "lane", ref _ic1562[203]);
SetC(st_833, "lane", Call(cl_18, V.Undef, Add(GetC(st_833, "lane", ref _ic1562[204]), d_1560), ((V)(0D)), ((V)(2D))), ref _ic1562[205]);
SetC(st_833, "tgt", GetK(LANES_39, GetC(st_833, "lane", ref _ic1562[206])), ref _ic1562[207]);
if ((!SEq(GetC(st_833, "lane", ref _ic1562[208]), o_1561) && SEqS(GetC(st_833, "phase", ref _ic1562[209]), "ride"))) {
Tup p_1563 = default;
p_1563 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1562[210]), GetC(st_833, "l", ref _ic1562[211]), GetC(st_833, "h", ref _ic1562[212]));
Invoke(ctx_736, "burst", ((V)((ToNum(p_1563.Get(0)) - 14D))), Add(p_1563.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[42], _ln[42], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_840 = Fn((V _self1564, int _argc1565, V _a1567, V _a1568, V _a1569, V _a1570, V[] _rest1566) => {
MC[] _mc1571 = _mc;
IC[] _ic1572 = _ic;
if (_self1564.IsNullish) _self1564 = GlobalV;
Object_assign(st_833, Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_794, "forEach", ref _mc1571[101], despawn_797);
alive_794 = Arr();
items_792 = Call(gen_795, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1572[213]), "random", ref _mc1571[102])) * 9000D))))));
nextI_793 = 0D;
{
foreach (V _k1573 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1571[103])).V)) {
V i_1574 = default;
i_1574 = _k1573;
Call(dropChunk_789, V.Undef, i_1574);
}
}
Call(buildStatic_791, V.Undef);
InvokeC(me_821, "hide", ref _mc1571[104], (false ? V.True : V.False));
InvokeC(me_821, "play", ref _mc1571[105], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_843 = Fn((V _self1575, int _argc1576, V t_1582, V _a1579, V _a1580, V _a1581, V[] _rest1577) => {
MC[] _mc1597 = _mc;
IC[] _ic1587 = _ic;
V sk_1583 = default;
double ahead_1584 = 0;
V best_1585 = default;
double bs_1586 = 0;
if (_self1575.IsNullish) _self1575 = GlobalV;
if (((ToNum(t_1582) - ToNum(GetC(st_833, "botT", ref _ic1587[214]))) < (120D - (ToNum(GetC(st_833, "bot", ref _ic1587[215])) * 60D)))) {
return default;
}
SetC(st_833, "botT", t_1582, ref _ic1587[216]);
sk_1583 = GetC(st_833, "bot", ref _ic1587[217]);
ahead_1584 = (290D + (ToNum(sk_1583) * 370D));
best_1585 = GetC(st_833, "tgt", ref _ic1587[218]);
bs_1586 = (-1000000000D);
{
foreach (V _k1588 in new JsIter(LANES_39)) {
V c_1589 = default;
c_1589 = _k1588;
double sc_1590 = 0;
sc_1590 = ((-System.Math.Abs((ToNum(c_1589) - ToNum(GetC(st_833, "l", ref _ic1587[219]))))) * 0.6);
{
foreach (V _k1591 in new JsIter(alive_794)) {
V q_1592 = default;
q_1592 = _k1591;
double ds_1593 = 0;
V near_1594 = default;
double w_1595 = 0;
ds_1593 = (ToNum(GetC(q_1592, "s", ref _ic1587[220])) - ToNum(GetC(st_833, "s", ref _ic1587[221])));
if (Truthy(((((ds_1593 < (-10D)) || (ds_1593 > ahead_1584)) ? V.True : V.False) is var _t1596 && Truthy(_t1596) ? _t1596 : GetC(q_1592, "hit", ref _ic1587[222])))) {
continue;
}
near_1594 = (Lt(((V)(System.Math.Abs((ToNum(c_1589) - ToNum(GetC(q_1592, "l", ref _ic1587[223])))))), Add(Add(GetC(q_1592, "hw", ref _ic1587[224]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1595 = (1D - ((ds_1593 / ahead_1584) * 0.5));
if (Truthy(near_1594)) {
sc_1590 = (sc_1590 + ((SEqS(GetC(q_1592, "k", ref _ic1587[230]), "hard") ? (-10D) : (SEqS(GetC(q_1592, "k", ref _ic1587[229]), "soft") ? (-6D) : (SEqS(GetC(q_1592, "k", ref _ic1587[228]), "mud") ? (-7D) : (SEqS(GetC(q_1592, "k", ref _ic1587[227]), "gold") ? 9D : (SEqS(GetC(q_1592, "k", ref _ic1587[226]), "boost") ? 7D : (SEqS(GetC(q_1592, "k", ref _ic1587[225]), "ramp") ? 8D : 0D)))))) * w_1595));
}
}
}
if ((sc_1590 > bs_1586)) {
bs_1586 = sc_1590;
best_1585 = c_1589;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1587[231]), "random", ref _mc1597[106]), sk_1583)) {
SetC(st_833, "tgt", best_1585, ref _ic1587[232]);
SetC(st_833, "lane", InvokeC(LANES_39, "indexOf", ref _mc1597[107], best_1585), ref _ic1587[233]);
}
return default;
}, 1, "botSteer", false);
hits_844 = Fn((V _self1598, int _argc1599, V _a1601, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
MC[] _mc1619 = _mc;
IC[] _ic1607 = _ic;
V L_1605 = default;
double sP_1606 = 0;
if (_self1598.IsNullish) _self1598 = GlobalV;
L_1605 = GetK(LOOK_66, look_741);
sP_1606 = Min(ToNum((GetC(st_833, "ps", ref _ic1607[234]) is var _t1608 && Truthy(_t1608) ? _t1608 : GetC(st_833, "s", ref _ic1607[235]))), ToNum(GetC(st_833, "s", ref _ic1607[236])));
{
foreach (V _k1609 in new JsIter(alive_794)) {
V q_1610 = default;
q_1610 = _k1609;
V bo_1611 = default;
Tup p_1612 = default;
V hard_1613 = default;
double dv_1614 = 0;
V v0_1615 = default;
bo_1611 = ((SEqS(GetC(q_1610, "k", ref _ic1607[237]), "boost") || SEqS(GetC(q_1610, "k", ref _ic1607[238]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1610, "hit", ref _ic1607[239]) is var _t1616 && Truthy(_t1616) ? _t1616 : (LtN(GetC(q_1610, "s", ref _ic1607[240]), ((sP_1606 - ToNum(GetC(q_1610, "hs", ref _ic1607[241]))) - 10D)) ? V.True : V.False)) is var _t1617 && Truthy(_t1617) ? _t1617 : (Gt(GetC(q_1610, "s", ref _ic1607[242]), Add(Add(GetC(st_833, "s", ref _ic1607[243]), GetC(q_1610, "hs", ref _ic1607[244])), ((V)(10D)))) ? V.True : V.False)) is var _t1618 && Truthy(_t1618) ? _t1618 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1610, "l", ref _ic1607[245])) - ToNum(GetC(st_833, "l", ref _ic1607[246])))))), Add(Add(GetC(q_1610, "hw", ref _ic1607[247]), ((V)(RW_45))), ((V)((Truthy(bo_1611) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_833, "ha", ref _ic1607[248]), (Truthy(bo_1611) ? 12D : (ToNum(GetC(q_1610, "hh", ref _ic1607[249])) - 2D))) && !SEqS(GetC(q_1610, "k", ref _ic1607[250]), "ramp"))) {
continue;
}
p_1612 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1607[251]), GetC(st_833, "l", ref _ic1607[252]), GetC(st_833, "h", ref _ic1607[253]));
if (SEqS(GetC(q_1610, "k", ref _ic1607[254]), "ramp")) {
if (LtN(GetC(st_833, "ha", ref _ic1607[255]), 8D)) {
SetC(q_1610, "hit", ((V)(1D)), ref _ic1607[256]);
SetC(st_833, "vh", ((V)(470D)), ref _ic1607[257]);
SetC(st_833, "ha", ((V)(Max(ToNum(GetC(st_833, "ha", ref _ic1607[258])), 1D))), ref _ic1607[259]);
InvokeC(SFX_21, "boing", ref _mc1619[108]);
InvokeC(ctx_736, "toast", ref _mc1619[109], ((V)("Hop!")), p_1612.Get(0), ((V)((ToNum(p_1612.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1610, "hit", ((V)(1D)), ref _ic1607[260]);
if ((SEqS(GetC(q_1610, "k", ref _ic1607[261]), "boost") || SEqS(GetC(q_1610, "k", ref _ic1607[262]), "gold"))) {
double dv_1620 = 0;
dv_1620 = (((SEqS(GetC(q_1610, "k", ref _ic1607[263]), "gold") ? 12D : 6D) * ToNum(GetC(L_1605, "boost", ref _ic1607[264]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_833, "v", ref _ic1607[265])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_833, "v", 0, ((V)(dv_1620)), ref _ic1607[266]);
SetC(st_833, "boostT", ((V)(1D)), ref _ic1607[267]);
SetC(st_833, "punch", ((V)(1D)), ref _ic1607[268]);
SetC(st_833, "nitro", ((V)(1D)), ref _ic1607[269]);
SetC(st_833, "nk", ((V)((SEqS(GetC(q_1610, "k", ref _ic1607[270]), "gold") ? 1D : 0.65))), ref _ic1607[271]);
SetC(st_833, "shake", ((V)(Max(ToNum(GetC(st_833, "shake", ref _ic1607[272])), (SEqS(GetC(q_1610, "k", ref _ic1607[273]), "gold") ? 4D : 2.5)))), ref _ic1607[274]);
IncM(st_833, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1619[110]);
if (SEqS(GetC(q_1610, "k", ref _ic1607[275]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1619[111]);
}
InvokeC(ctx_736, "toast", ref _mc1619[112], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1610, "k", ref _ic1607[276]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1620)).End())), Add(p_1612.Get(0), ((V)(20D))), ((V)((ToNum(p_1612.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1610, "k", ref _ic1607[277]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_736, "burst", p_1612.Get(0), ((V)((ToNum(p_1612.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1610, "k", ref _ic1607[278]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1610, "el", ref _ic1607[279]))) {
SetC(GetC(GetC(q_1610, "el", ref _ic1607[280]), "style", ref _ic1607[281]), "opacity", ((V)(0.45)), ref _ic1607[282]);
}
continue;
}
if (SEqS(GetC(q_1610, "k", ref _ic1607[283]), "mud")) {
SetC(st_833, "mud", ((V)(0.55)), ref _ic1607[284]);
IncM(st_833, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1619[113]);
InvokeC(ctx_736, "toast", ref _mc1619[114], ((V)("Mud!")), Add(p_1612.Get(0), ((V)(20D))), ((V)((ToNum(p_1612.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_736, "burst", p_1612.Get(0), ((V)((ToNum(p_1612.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[45], _ln[45], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1613 = (SEqS(GetC(q_1610, "k", ref _ic1607[285]), "hard") ? V.True : V.False);
dv_1614 = ((Truthy(hard_1613) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_833, "v", ref _ic1607[286])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_833, "v", ref _ic1607[287])) - VB_38))))) * ToNum(GetC(L_1605, "hit", ref _ic1607[288])));
v0_1615 = GetC(st_833, "v", ref _ic1607[289]);
SetC(st_833, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_833, "v", ref _ic1607[290])) - dv_1614)))), ref _ic1607[291]);
SetC(st_833, "stun", ((V)((Truthy(hard_1613) ? 0.6 : 0.35))), ref _ic1607[292]);
IncM(st_833, "bonks", 1D, false);
SetC(st_833, "shake", ((V)((Truthy(hard_1613) ? 7D : 3.5))), ref _ic1607[293]);
SetC(st_833, "lv", Add((GetC(st_833, "lv", ref _ic1607[294]) is var _t1621 && Truthy(_t1621) ? _t1621 : ((V)(0D))), ((V)((Gt(GetC(st_833, "l", ref _ic1607[295]), GetC(q_1610, "l", ref _ic1607[296])) ? 2.4 : (-2.4))))), ref _ic1607[297]);
if (Truthy(hard_1613)) {
InvokeC(SFX_21, "thud", ref _mc1619[115]);
InvokeC(me_821, "play", ref _mc1619[116], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1607[300]), V.Undef, Fn((V _arrowThis1638, int _argc1632, V _a1634, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
MC[] _mc1640 = _mc;
IC[] _ic1639 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic1639[299]), "ride") ? V.True : V.False) is var _t1641 && !Truthy(_t1641) ? _t1641 : InvokeC(me_821, "play", ref _mc1640[118], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1619[119]);
}
InvokeC(ctx_736, "toast", ref _mc1619[120], ((V)(string.Concat((Truthy(hard_1613) ? "Bonk!" : "Oof!"), (((ToNum(v0_1615) - ToNum(GetC(st_833, "v", ref _ic1607[302]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1615) - ToNum(GetC(st_833, "v", ref _ic1607[301]))))).End() : "")))), Add(p_1612.Get(0), ((V)(20D))), ((V)((ToNum(p_1612.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_736, "burst", p_1612.Get(0), ((V)((ToNum(p_1612.Get(1)) - 30D))), ((V)((Truthy(hard_1613) ? "star" : "dust"))), ((V)((Truthy(hard_1613) ? 8D : 9D))), Lit(ref _sh[46], _ln[46], ((V)(110D)), (SEqS(GetC(q_1610, "t", ref _ic1607[305]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1610, "t", ref _ic1607[304]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1610, "t", ref _ic1607[303]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1610, "el", ref _ic1607[306]) is var _t1642 && !Truthy(_t1642) ? _t1642 : (!SEqS(GetC(q_1610, "t", ref _ic1607[307]), "rock") ? V.True : V.False)) is var _t1643 && !Truthy(_t1643) ? _t1643 : (!SEqS(GetC(q_1610, "t", ref _ic1607[308]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1610, "el", ref _ic1607[309]), "classList", ref _ic1607[310]), "add", ref _mc1619[121], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_845 = Fn((V _self1644, int _argc1645, V _a1647, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
MC[] _mc1655 = _mc;
IC[] _ic1654 = _ic;
double vs_1651 = 0;
Tup p_1652 = default;
Tup tr_1653 = default;
if (_self1644.IsNullish) _self1644 = GlobalV;
SetC(st_833, "phase", ((V)("fly")), ref _ic1654[311]);
SetC(st_833, "lipV", GetC(st_833, "v", ref _ic1654[312]), ref _ic1654[313]);
SetC(st_833, "tf", tNow_827, ref _ic1654[314]);
vs_1651 = (ToNum(GetC(st_833, "v", ref _ic1654[315])) * KV_40);
SetC(st_833, "vs", ((V)((vs_1651 * 0.45))), ref _ic1654[316]);
SetC(st_833, "vh", ((V)((360D + (0.35 * vs_1651)))), ref _ic1654[317]);
SetC(st_833, "h", Call(HS_62, V.Undef, ((V)(LEN_47))), ref _ic1654[318]);
InvokeC(SFX_21, "boing", ref _mc1655[122]);
InvokeC(SFX_21, "whoosh", ref _mc1655[123]);
p_1652 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1654[319]), GetC(st_833, "l", ref _ic1654[320]), GetC(st_833, "h", ref _ic1654[321]));
Invoke(ctx_736, "burst", p_1652.Get(0), p_1652.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[47], _ln[47], ((V)(170D))));
tr_1653 = CallT(tierOf_64, V.Undef, GetC(st_833, "v", ref _ic1654[322]));
Invoke(ctx_736, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_833, "v", ref _ic1654[323])))).S(" km/h!").End())), ((V)((ToNum(W_739) / 2D))), ((V)(96D)), tr_1653.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_833, "v", ref _ic1654[324]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1654[327]), V.Undef, Fn((V _arrowThis1672, int _argc1666, V _a1668, V _a1669, V _a1670, V _a1671, V[] _rest1667) => {
MC[] _mc1674 = _mc;
IC[] _ic1673 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic1673[326]), "fly") ? V.True : V.False) is var _t1675 && !Truthy(_t1675) ? _t1675 : InvokeC(ctx_736, "toast", ref _mc1674[125], ((V)("Wheee!")), ((V)((ToNum(W_739) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
Call(windSet_819, V.Undef, GetC(st_833, "v", ref _ic1654[328]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_846 = Fn((V _self1676, int _argc1677, V _a1679, V _a1680, V _a1681, V _a1682, V[] _rest1678) => {
MC[] _mc1686 = _mc;
IC[] _ic1685 = _ic;
V t0_1683 = default;
V fade_1684 = default;
if (_self1676.IsNullish) _self1676 = GlobalV;
SetC(st_833, "tr", ((V)(1D)), ref _ic1685[329]);
t0_1683 = InvokeC(GV("performance", ref _ic1685[330]), "now", ref _mc1686[126]);
InvokeC(SFX_21, "whoosh", ref _mc1686[127]);
fade_1684 = Fn((V _arrowThis1693, int _argc1687, V _a1689, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
MC[] _mc1698 = _mc;
IC[] _ic1697 = _ic;
double u_1694 = 0;
V t1_1695 = default;
V @out_1696 = default;
u_1694 = ((ToNum(InvokeC(GV("performance", ref _ic1697[331]), "now", ref _mc1698[128])) - ToNum(t0_1683)) / 160D);
InvokeC(flash_816, "setAttribute", ref _mc1698[129], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1694)))));
if ((u_1694 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1697[332]), V.Undef, fade_1684);
}
InvokeC(Arr(slideBg_742, wL_743, skyR_747, wB_748, wF_757, speedL_765, hud_766), "forEach", ref _mc1698[130], Fn((V _arrowThis1706, int _argc1699, V e_1705, V _a1702, V _a1703, V _a1704, V[] _rest1700) => {
IC[] _ic1707 = _ic;
return SetC(GetC(e_1705, "style", ref _ic1707[333]), "display", ((V)("none")), ref _ic1707[334]);
}, 1, "", true));
SetC(stands_768, "length", ((V)(0D)), ref _ic1697[335]);
SetC(GetC(scB_756, "style", ref _ic1697[336]), "display", ((V)("")), ref _ic1697[337]);
SetC(GetC(scF_764, "style", ref _ic1697[338]), "display", ((V)("")), ref _ic1697[339]);
Call(windOff_820, V.Undef);
if ((Round(ToNum(GetC(st_833, "lipV", ref _ic1697[340]))) >= 90D)) {
dive_830 = Call(diveScene_851, V.Undef);
SetC(st_833, "phase", ((V)("dive")), ref _ic1697[341]);
} else {
pool_829 = Call(poolScene_852, V.Undef);
SetC(st_833, "phase", ((V)("pool")), ref _ic1697[342]);
}
t1_1695 = InvokeC(GV("performance", ref _ic1697[343]), "now", ref _mc1698[131]);
@out_1696 = Fn((V _arrowThis1714, int _argc1708, V _a1710, V _a1711, V _a1712, V _a1713, V[] _rest1709) => {
MC[] _mc1717 = _mc;
IC[] _ic1716 = _ic;
double v_1715 = 0;
v_1715 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1716[344]), "now", ref _mc1717[132])) - ToNum(t1_1695)) / 320D));
InvokeC(flash_816, "setAttribute", ref _mc1717[133], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1715)))));
if ((v_1715 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1716[345]), V.Undef, @out_1696);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1697[346]), V.Undef, @out_1696);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1685[347]), V.Undef, fade_1684);
return default;
}, 0, "transition", false);
beep_850 = Fn((V _self1718, int _argc1719, V f0_1725, V f1_1726, V dur_1727, V vol_1728, V[] _rest1720) => {
MC[] _mc1739 = _mc;
IC[] _ic1737 = _ic;
V a_1732 = default;
V t_1733 = default;
V o_1734 = default;
V g_1735 = default;
V type_1729 = default;
V delay_1730 = default;
V nm_1731 = default;
if (_self1718.IsNullish) _self1718 = GlobalV;
type_1729 = (_argc1719 > 4 ? _rest1720[0] : V.Undef);
delay_1730 = (_argc1719 > 5 ? _rest1720[1] : V.Undef);
nm_1731 = (_argc1719 > 6 ? _rest1720[2] : V.Undef);
if (Truthy(NOAC_848)) {
if (Truthy((nm_1731 is var _t1736 && !Truthy(_t1736) ? _t1736 : GetK(SFX_21, nm_1731)))) {
InvokeK(SFX_21, nm_1731);
}
return default;
}
a_1732 = Call(snd_849, V.Undef);
if (!(Truthy(a_1732))) {
return default;
}
t_1733 = Add(GetC(a_1732, "currentTime", ref _ic1737[348]), (delay_1730 is var _t1738 && Truthy(_t1738) ? _t1738 : ((V)(0D))));
o_1734 = InvokeC(a_1732, "createOscillator", ref _mc1739[134]);
g_1735 = InvokeC(a_1732, "createGain", ref _mc1739[135]);
SetC(o_1734, "type", (type_1729 is var _t1740 && Truthy(_t1740) ? _t1740 : ((V)("sine"))), ref _ic1737[349]);
InvokeC(GetC(o_1734, "frequency", ref _ic1737[350]), "setValueAtTime", ref _mc1739[136], f0_1725, t_1733);
InvokeC(GetC(o_1734, "frequency", ref _ic1737[351]), "exponentialRampToValueAtTime", ref _mc1739[137], f1_1726, Add(t_1733, dur_1727));
InvokeC(GetC(g_1735, "gain", ref _ic1737[352]), "setValueAtTime", ref _mc1739[138], ((V)(0.0001)), t_1733);
InvokeC(GetC(g_1735, "gain", ref _ic1737[353]), "exponentialRampToValueAtTime", ref _mc1739[139], vol_1728, Add(t_1733, ((V)(Min(0.06, (ToNum(dur_1727) / 4D))))));
InvokeC(GetC(g_1735, "gain", ref _ic1737[354]), "setValueAtTime", ref _mc1739[140], vol_1728, Add(t_1733, ((V)((ToNum(dur_1727) * 0.8)))));
InvokeC(GetC(g_1735, "gain", ref _ic1737[355]), "exponentialRampToValueAtTime", ref _mc1739[141], ((V)(0.0001)), Add(t_1733, dur_1727));
InvokeC(o_1734, "connect", ref _mc1739[142], g_1735);
InvokeC(g_1735, "connect", ref _mc1739[143], GetC(a_1732, "destination", ref _ic1737[356]));
InvokeC(o_1734, "start", ref _mc1739[144], t_1733);
InvokeC(o_1734, "stop", ref _mc1739[145], Add(Add(t_1733, dur_1727), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_851 = Fn((V _self1741, int _argc1742, V _a1744, V _a1745, V _a1746, V _a1747, V[] _rest1743) => {
MC[] _mc1780 = _mc;
IC[] _ic1759 = _ic;
V T0_1748 = default;
double DUR_1749 = 0;
V R_1750 = default;
V gB_1751 = default;
V gF_1752 = default;
V done_1753 = default;
V cloud_1754 = default;
V layer_1755 = default;
V far_1756 = default;
V mid_1757 = default;
V near_1758 = default;
if (_self1741.IsNullish) _self1741 = GlobalV;
T0_1748 = tNow_827;
DUR_1749 = 1500D;
R_1750 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1751 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_756);
gF_1752 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
done_1753 = (false ? V.True : V.False);
SetC(GetC(scB_756, "style", ref _ic1759[357]), "display", ((V)("")), ref _ic1759[358]);
SetC(GetC(scF_764, "style", ref _ic1759[359]), "display", ((V)("")), ref _ic1759[360]);
SetC(gB_1751, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").V(Add(H_740, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1759[361]);
cloud_1754 = ((V)("<g fill=\"#ffffff\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>"));
layer_1755 = Fn((V _arrowThis1772, int _argc1760, V n_1766, V par_1767, V s0_1768, V s1_1769, V[] _rest1761) => {
MC[] _mc1779 = _mc;
IC[] _ic1778 = _ic;
V L_1773 = default;
V o_1770 = default;
V spd_1771 = default;
o_1770 = (_argc1760 > 4 ? _rest1761[0] : V.Undef);
spd_1771 = (_argc1760 > 5 ? _rest1761[1] : V.Undef);
L_1773 = Arr();
{
double j_1774 = 0;
j_1774 = 0D;
while (true) {
if (!(Lt(((V)(j_1774)), n_1766))) break;
V e_1776 = default;
V s_1777 = default;
e_1776 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], o_1770), par_1767);
s_1777 = Call(r2_20, V.Undef, Add(s0_1768, ((V)((ToNum(Call(R_1750, V.Undef)) * (ToNum(s1_1769) - ToNum(s0_1768)))))));
SetC(e_1776, "innerHTML", cloud_1754, ref _ic1778[362]);
PushC(L_1773, ref _mc1779[146], Lit(ref _sh[49], _ln[49], e_1776, s_1777, ((V)(((ToNum(Add(((V)(j_1774)), Call(R_1750, V.Undef))) / ToNum(n_1766)) * ToNum(W_739)))), ((V)(((ToNum(Call(R_1750, V.Undef)) * ToNum(Add(H_740, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1771) * (0.8 + (ToNum(Call(R_1750, V.Undef)) * 0.4)))))));
j_1774++;
}
}
return L_1773;
return default;
}, 6, "", true);
far_1756 = Call(layer_1755, V.Undef, ((V)(9D)), gB_1751, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1757 = Call(layer_1755, V.Undef, ((V)(5D)), gB_1751, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1758 = Call(layer_1755, V.Undef, ((V)(3D)), gF_1752, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_821, "hide", ref _mc1780[147], (false ? V.True : V.False));
InvokeC(me_821, "yaw", ref _mc1780[148], ((V)(0D)));
InvokeC(me_821, "depth", ref _mc1780[149], ((V)(0D)));
InvokeC(me_821, "play", ref _mc1780[150], ((V)("idle")));
InvokeC(ctx_736, "timer", ref _mc1780[151], ((V)("")));
Call(beep_850, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1781, int _argc1782, V dt_1788, V t_1789, V _a1786, V _a1787, V[] _rest1783) => {
MC[] _mc1813 = _mc;
IC[] _ic1814 = _ic;
double u_1790 = 0;
double q_1791 = 0;
double acc_1792 = 0;
V y_1793 = default;
if (_self1781.IsNullish) _self1781 = GlobalV;
u_1790 = ((ToNum(t_1789) - ToNum(T0_1748)) / DUR_1749);
q_1791 = ((ToNum(t_1789) - ToNum(T0_1748)) / 1000D);
acc_1792 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1790 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1756, mid_1757, near_1758), "forEach", ref _mc1813[154], Fn((V _arrowThis1801, int _argc1794, V L_1800, V _a1797, V _a1798, V _a1799, V[] _rest1795) => {
MC[] _mc1812 = _mc;
return InvokeC(L_1800, "forEach", ref _mc1812[153], Fn((V _arrowThis1809, int _argc1802, V c_1808, V _a1805, V _a1806, V _a1807, V[] _rest1803) => {
MC[] _mc1811 = _mc;
IC[] _ic1810 = _ic;
OpSetC(c_1808, "y", 1, ((V)(((ToNum(GetC(c_1808, "spd", ref _ic1810[363])) * acc_1792) * ToNum(dt_1788)))), ref _ic1810[364]);
if (LtN(GetC(c_1808, "y", ref _ic1810[365]), (-220D))) {
SetC(c_1808, "y", Add(Add(H_740, ((V)(160D))), ((V)((ToNum(Call(R_1750, V.Undef)) * 120D)))), ref _ic1810[366]);
SetC(c_1808, "x", ((V)((ToNum(Call(R_1750, V.Undef)) * ToNum(W_739)))), ref _ic1810[367]);
}
InvokeC(GetC(c_1808, "e", ref _ic1810[371]), "setAttribute", ref _mc1811[152], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1808, "x", ref _ic1810[368]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1808, "y", ref _ic1810[369]))).S(") scale(").V(GetC(c_1808, "s", ref _ic1810[370])).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1793 = ((u_1790 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_740) * 0.56))), ((V)((1D - Pow((1D - (u_1790 / 0.18)), 2D))))) : ((V)(((u_1790 > 0.8) ? ((ToNum(H_740) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1790 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_740) * 0.6) + 170D))) : ((ToNum(H_740) * 0.56) + (6D * FdLibm.Sin((q_1791 * 9D))))))));
InvokeC(me_821, "set", ref _mc1813[157], ((V)((((ToNum(W_739) / 2D) + (10D * FdLibm.Sin((q_1791 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1814[372]), "random", ref _mc1813[155])) - 0.5) * 3D)))), Add(y_1793, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1814[373]), "random", ref _mc1813[156])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_821, "rot", ref _mc1813[158], ((V)((5D * FdLibm.Sin((q_1791 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_821, "pose", ref _mc1813[159], NewObj(9).Spread(Call(HUP_832, V.Undef, ((V)(q_1791)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1791 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1791 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1791 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1791 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1790 >= 1D) && !(Truthy(done_1753)))) {
V t0_1815 = default;
V fade_1816 = default;
done_1753 = (true ? V.True : V.False);
t0_1815 = InvokeC(GV("performance", ref _ic1814[374]), "now", ref _mc1813[160]);
fade_1816 = Fn((V _arrowThis1823, int _argc1817, V _a1819, V _a1820, V _a1821, V _a1822, V[] _rest1818) => {
MC[] _mc1828 = _mc;
IC[] _ic1827 = _ic;
double w_1824 = 0;
V t1_1825 = default;
V @out_1826 = default;
w_1824 = ((ToNum(InvokeC(GV("performance", ref _ic1827[375]), "now", ref _mc1828[161])) - ToNum(t0_1815)) / 110D);
InvokeC(flash_816, "setAttribute", ref _mc1828[162], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1824)))));
if ((w_1824 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1827[376]), V.Undef, fade_1816);
}
InvokeC(gB_1751, "remove", ref _mc1828[163]);
InvokeC(gF_1752, "remove", ref _mc1828[164]);
InvokeC(me_821, "rot", ref _mc1828[165], ((V)(0D)));
dive_830 = V.Null;
pool_829 = Call(poolScene_852, V.Undef);
SetC(st_833, "phase", ((V)("pool")), ref _ic1827[377]);
t1_1825 = InvokeC(GV("performance", ref _ic1827[378]), "now", ref _mc1828[166]);
@out_1826 = Fn((V _arrowThis1835, int _argc1829, V _a1831, V _a1832, V _a1833, V _a1834, V[] _rest1830) => {
MC[] _mc1838 = _mc;
IC[] _ic1837 = _ic;
double v_1836 = 0;
v_1836 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1837[379]), "now", ref _mc1838[167])) - ToNum(t1_1825)) / 280D));
InvokeC(flash_816, "setAttribute", ref _mc1838[168], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1836)))));
if ((v_1836 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1837[380]), V.Undef, @out_1826);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1827[381]), V.Undef, @out_1826);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1814[382]), V.Undef, fade_1816);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_852 = Fn((V _self1839, int _argc1840, V _a1842, V _a1843, V _a1844, V _a1845, V[] _rest1841) => {
MC[] _mc2842 = _mc;
IC[] _ic2815 = _ic;
V k_1846 = default;
V v_1847 = default;
Tup tr_1848 = default;
double pts_1849 = 0;
double PX_1850 = 0;
double PY_1851 = 0;
double RX_1852 = 0;
double RY_1853 = 0;
double TB_1854 = 0;
double IR_1855 = 0;
double WY_1856 = 0;
double LX_1857 = 0;
V ell_1858 = default;
JsStrBuf b_1859 = null;
V R_1860 = default;
V water_1861 = default;
V duck_1862 = default;
V ballS_1863 = default;
V duckG_1864 = default;
V ballG_1865 = default;
V waterW_1866 = default;
V flood_1867 = default;
double YW_1868 = 0;
V splG_1869 = default;
V wc_1870 = default;
V waterF_1871 = default;
V ringG_1872 = default;
V rings_1873 = default;
V front_1874 = default;
V spillG_1875 = default;
JsStrBuf f_1876 = null;
V spots_1877 = default;
double vr_1878 = 0;
double LV_1879 = 0;
V BIG_1880 = default;
double PLAY_1881 = 0;
V T0p_1882 = default;
V noticeAt_1883 = default;
V fallAt_1884 = default;
V hitAt_1885 = default;
double FX0_1886 = 0;
V meXA_1887 = default;
V UPL_1888 = default;
V fx_1889 = default;
V r4_1890 = default;
V at_1891 = default;
V pre_1892 = default;
V BIGs_1893 = default;
V hit_1894 = default;
V WO_1895 = default;
V WB_1896 = default;
V WL_1897 = default;
double km_1898 = 0;
double HSTOP_1899 = 0;
double H1_1900 = 0;
double R1_1901 = 0;
double H2_1902 = 0;
double WC_1903 = 0;
double CV_1904 = 0;
V LENS_1905 = default;
double T2_1906 = 0;
double HOLD_1907 = 0;
double T3_1908 = 0;
double POP_1909 = 0;
V Rq_1910 = default;
V ringL_1911 = default;
V jetG_1912 = default;
V dropG_1913 = default;
V foam_1914 = default;
V foamPatch_1915 = default;
V srings_1916 = default;
V minis_1917 = default;
V splats_1918 = default;
V drops_1919 = default;
V spawn_1920 = default;
V inPool_1921 = default;
V su_1922 = default;
V land_1923 = default;
V crowns_1924 = default;
V crownUpd_1925 = default;
V colE_1926 = default;
V colC_1927 = default;
V colH_1928 = default;
double headOut_1929 = 0;
V colD_1930 = default;
V colUpd_1931 = default;
V bow_1932 = default;
V splashUpd_1933 = default;
double U0_1934 = 0;
double F0_1935 = 0;
double F1_1936 = 0;
double CR0_1937 = 0;
double CR1_1938 = 0;
double CBR_1939 = 0;
double CH_1940 = 0;
double CD_1941 = 0;
double CTOP_1942 = 0;
V cvId_1943 = default;
V cvG_1944 = default;
V lensG_1945 = default;
V plG_1946 = default;
V cvBody_1947 = default;
V cvLight_1948 = default;
V cvFoam_1949 = default;
V cvEdge_1950 = default;
V SH_1951 = default;
V fallG_1952 = default;
V sheet_1953 = default;
V shB_1954 = default;
V shT_1955 = default;
V stB_1956 = default;
V stT_1957 = default;
V cvIn_1958 = default;
V caus_1959 = default;
V bubs_1960 = default;
V strk_1961 = default;
double nB_1962 = 0;
V blg_1963 = default;
V fng_1964 = default;
V hmp_1965 = default;
V fdr_1966 = default;
V cspr_1967 = default;
double nL_1968 = 0;
V eTop_1969 = default;
V lens_1970 = default;
double cvSfx_1971 = 0;
double cvHit_1972 = 0;
double cvFell_1973 = 0;
double cvIO_1974 = 0;
V cvB_1975 = default;
V cvUpd_1976 = default;
V plumeP_1977 = default;
V shakeOff_1978 = default;
V laugh_1979 = default;
V shakeG_1980 = default;
double DROP_1981 = 0;
V lvlY_1982 = default;
V preScene_1983 = default;
V bigScene_1984 = default;
V boom_1985 = default;
if (_self1839.IsNullish) _self1839 = GlobalV;
crownUpd_1925 = Fn((V _self1986, int _argc1987, V c_1993, V w_1994, V _a1991, V _a1992, V[] _rest1988) => {
MC[] _mc2005 = _mc;
IC[] _ic2004 = _ic;
double up_1995 = 0;
V fall_1996 = default;
double hk_1997 = 0;
double rr_1998 = 0;
double ry_1999 = 0;
double tr_2000 = 0;
V P_2001 = default;
V half_2002 = default;
Tup fr_2003 = default;
if (_self1986.IsNullish) _self1986 = GlobalV;
if ((!(Truthy(GetC(c_1993, "on", ref _ic2004[383]))) || LtN(w_1994, 0D))) {
InvokeC(GetC(c_1993, "b", ref _ic2004[384]), "setAttribute", ref _mc2005[169], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1993, "f", ref _ic2004[385]), "setAttribute", ref _mc2005[170], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1993, "hl", ref _ic2004[386]), "setAttribute", ref _mc2005[171], ((V)("d")), ((V)("")));
return default;
}
up_1995 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1994) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1996 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1994) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1997 = (up_1995 * (1D - (ToNum(fall_1996) * ToNum(fall_1996))));
rr_1998 = (ToNum(GetC(c_1993, "R", ref _ic2004[387])) * ((0.45 + (0.55 * up_1995)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1994) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1999 = (rr_1998 * 0.24);
tr_2000 = (2.5 + (3D * km_1898));
P_2001 = FnTup((V _arrowThis2014, int _argc2006, V a_2012, V h_2013, V _a2010, V _a2011, V[] _rest2007) => {
IC[] _ic2018 = _ic;
double x_2015 = 0;
double y_2016 = 0;
double f_2017 = 0;
x_2015 = (FdLibm.Cos(ToNum(a_2012)) * rr_1998);
y_2016 = (FdLibm.Sin(ToNum(a_2012)) * ry_1999);
f_2017 = (1D + ((0.2 * ToNum(h_2013)) / Max(1D, ToNum(GetC(c_1993, "H", ref _ic2018[388])))));
return new Tup(((V)((LX_1857 + (x_2015 * f_2017)))), ((V)(((WY_1856 + (y_2016 * f_2017)) - ToNum(h_2013)))));
return default;
}, 2, "", true);
if ((GeN(w_1994, 0.42) && !(Truthy(GetC(c_1993, "out", ref _ic2004[389]))))) {
SetC(c_1993, "out", ((V)(1D)), ref _ic2004[390]);
{
double i_2019 = 0;
i_2019 = 0D;
while (true) {
if (!((i_2019 < (2D * ToNum(GetC(c_1993, "n", ref _ic2004[391])))))) break;
double a_2021 = 0;
Tup p_2022 = default;
a_2021 = ((i_2019 / (2D * ToNum(GetC(c_1993, "n", ref _ic2004[392])))) * ToNum(TAU_22));
p_2022 = CallT(P_2001, V.Undef, ((V)(a_2021)), ((V)((ToNum(GetC(c_1993, "H", ref _ic2004[393])) * 0.9))));
Call(spawn_1920, V.Undef, p_2022.Get(0), p_2022.Get(1), ((V)(((FdLibm.Cos(a_2021) * (50D + (140D * km_1898))) * (0.6 + (ToNum(Call(Rq_1910, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1898))) * (0.5 + (ToNum(Call(Rq_1910, V.Undef)) * 0.6))))), ((V)((tr_2000 * 1.1))), ((V)(((WY_1856 + ((FdLibm.Sin(a_2021) * ry_1999) * 1.4)) + 6D))));
i_2019 = (i_2019 + 2D);
}
}
}
if ((hk_1997 < 0.02)) {
InvokeC(GetC(c_1993, "b", ref _ic2004[394]), "setAttribute", ref _mc2005[172], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1993, "f", ref _ic2004[395]), "setAttribute", ref _mc2005[173], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1993, "hl", ref _ic2004[396]), "setAttribute", ref _mc2005[174], ((V)("d")), ((V)("")));
return default;
}
half_2002 = FnTup((V _arrowThis2032, int _argc2023, V a0_2029, V a1_2030, V tips_2031, V _a2028, V[] _rest2024) => {
MC[] _mc2045 = _mc;
IC[] _ic2038 = _ic;
V N_2033 = default;
V @base_2034 = default;
V top_2035 = default;
JsStrBuf tipd_2036 = null;
JsStrBuf d_2037 = null;
N_2033 = GetC(c_1993, "n", ref _ic2038[397]);
@base_2034 = Arr();
top_2035 = Arr();
tipd_2036 = JsStrBuf.Local("");
{
double i_2039 = 0;
i_2039 = 0D;
while (true) {
if (!(Le(((V)(i_2039)), N_2033))) break;
V a_2041 = default;
V spike_2042 = default;
double h_2043 = 0;
V p_2044 = default;
a_2041 = Add(a0_2029, ((V)((((ToNum(a1_2030) - ToNum(a0_2029)) * i_2039) / ToNum(N_2033)))));
spike_2042 = (((i_2039 % 2D) == 0D) ? V.True : V.False);
h_2043 = ((ToNum(GetC(c_1993, "H", ref _ic2038[398])) * hk_1997) * (Truthy(spike_2042) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2039 * 2.7))), GetC(c_1993, "R", ref _ic2038[399]))))))) : 0.5));
PushC(@base_2034, ref _mc2045[175], Call(P_2001, V.Undef, a_2041, ((V)(0D))));
p_2044 = Call(P_2001, V.Undef, a_2041, ((V)(h_2043)));
PushC(top_2035, ref _mc2045[176], p_2044);
if (Truthy((spike_2042 is var _t2046 && !Truthy(_t2046) ? _t2046 : tips_2031))) {
tipd_2036.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2044, 0), ((V)(tr_2000))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2044, 1)) - (tr_2000 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_2000)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2000)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_2000))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_2000)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2000)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_2000))))).S(" 0");
}
i_2039++;
}
}
d_2037 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2034, "map", ref _mc2045[177], Fn((V _arrowThis2054, int _argc2047, V p_2053, V _a2050, V _a2051, V _a2052, V[] _rest2048) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2053, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2053, 1))).End()));
}, 1, "", true)), "join", ref _mc2045[178], ((V)("L")))).End());
{
V i_2055 = default;
i_2055 = N_2033;
while (true) {
if (!(GeN(i_2055, 0D))) break;
V p_2057 = default;
p_2057 = GetK(top_2035, i_2055);
if (SEq(i_2055, N_2033)) {
d_2037.S("L").V(Call(r2_20, V.Undef, GetI(p_2057, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2057, 1)));
} else {
V q_2058 = default;
q_2058 = GetK(top_2035, Add(i_2055, ((V)(1D))));
d_2037.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2057, 0), GetI(q_2058, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2057, 1)), ToNum(GetI(q_2058, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2057, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2057, 1)));
}
PostInc(ref i_2055, -1D);
}
}
return new Tup(((V)(string.Concat(d_2037.Str, "Z", tipd_2036.Str))), top_2035);
return default;
}, 3, "", true);
InvokeC(GetC(c_1993, "b", ref _ic2004[400]), "setAttribute", ref _mc2005[179], ((V)("d")), CallT(half_2002, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1997 > 0.5) ? V.True : V.False)).Get(0));
fr_2003 = CallT(half_2002, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1997 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1993, "f", ref _ic2004[401]), "setAttribute", ref _mc2005[180], ((V)("d")), fr_2003.Get(0));
InvokeC(GetC(c_1993, "hl", ref _ic2004[403]), "setAttribute", ref _mc2005[184], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_2003.Get(1), "slice", ref _mc2005[181], ((V)(2D)), ((V)((-2D)))), "map", ref _mc2005[182], Fn((V _arrowThis2066, int _argc2059, V p_2065, V _a2062, V _a2063, V _a2064, V[] _rest2060) => {
IC[] _ic2067 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2065, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2065, 1), ((V)(((ToNum(GetC(c_1993, "H", ref _ic2067[402])) * hk_1997) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc2005[183], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1931 = Fn((V _self2068, int _argc2069, V w_2075, V _a2072, V _a2073, V _a2074, V[] _rest2070) => {
MC[] _mc2086 = _mc;
double up_2076 = 0;
V fall_2077 = default;
double wob_2078 = 0;
double h_2079 = 0;
double wb_2080 = 0;
double wn_2081 = 0;
double rh_2082 = 0;
if (_self2068.IsNullish) _self2068 = GlobalV;
if (((H2_1902 <= 0D) || LtN(w_2075, 0D))) {
return default;
}
up_2076 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2075) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2077 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2075) - HOLD_1907) + T2_1906) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2078 = ((GtN(w_2075, 0.42) && LtN(w_2075, (HOLD_1907 - T2_1906))) ? (FdLibm.Sin((ToNum(w_2075) * 34D)) * 3D) : 0D);
h_2079 = (((H2_1902 * up_2076) * (1D - (ToNum(fall_2077) * ToNum(fall_2077)))) + wob_2078);
if ((GeN(w_2075, (HOLD_1907 - T2_1906)) && !(NumTruthy(headOut_1929)))) {
double rh_2083 = 0;
headOut_1929 = 1D;
rh_2083 = (WC_1903 * 0.7);
Call(spawn_1920, V.Undef, ((V)(LX_1857)), ((V)(((WY_1856 - H2_1902) + rh_2083))), ((V)(((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1898)))), ((V)(rh_2083)), ((V)((WY_1856 + 4D))));
{
double i_2084 = 0;
i_2084 = 0D;
while (true) {
if (!((i_2084 < (6D + (8D * km_1898))))) break;
Call(spawn_1920, V.Undef, ((V)((LX_1857 + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * WC_1903)))), ((V)(((WY_1856 - H2_1902) + rh_2083))), ((V)(((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * (160D + (200D * km_1898))))), ((V)((-(60D + (ToNum(Call(Rq_1910, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1910, V.Undef)) * 3.5)))), ((V)(((WY_1856 - 10D) + (ToNum(Call(Rq_1910, V.Undef)) * 40D)))));
i_2084++;
}
}
}
if ((h_2079 < 4D)) {
InvokeC(colE_1926, "setAttribute", ref _mc2086[185], ((V)("d")), ((V)("")));
InvokeC(colC_1927, "setAttribute", ref _mc2086[186], ((V)("d")), ((V)("")));
InvokeC(colH_1928, "setAttribute", ref _mc2086[187], ((V)("d")), ((V)("")));
return default;
}
wb_2080 = (WC_1903 * (1.1 + (0.7 * ToNum(fall_2077))));
wn_2081 = ((WC_1903 * 0.56) * (1D - (0.25 * ToNum(fall_2077))));
rh_2082 = (NumTruthy(headOut_1929) ? (wn_2081 * 0.95) : (WC_1903 * 0.7));
InvokeC(colE_1926, "setAttribute", ref _mc2086[188], ((V)("d")), Call(colD_1930, V.Undef, ((V)(h_2079)), ((V)(wb_2080)), ((V)(wn_2081)), ((V)(rh_2082)), ((V)(0D))));
InvokeC(colC_1927, "setAttribute", ref _mc2086[189], ((V)("d")), Call(colD_1930, V.Undef, ((V)((h_2079 * 0.92))), ((V)((wb_2080 * 0.4))), ((V)((wn_2081 * 0.38))), ((V)((rh_2082 * 0.42))), ((V)(((-wn_2081) * 0.2)))));
InvokeC(colH_1928, "setAttribute", ref _mc2086[190], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1857 - (wn_2081 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1856 - (h_2079 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1857 - (wn_2081 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1856 - h_2079) + (rh_2082 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1933 = Fn((V _self2087, int _argc2088, V u_2094, V dt_2095, V _a2092, V _a2093, V[] _rest2089) => {
MC[] _mc2099 = _mc;
IC[] _ic2100 = _ic;
double w_2096 = 0;
V fo_2097 = default;
double fs_2098 = 0;
if (_self2087.IsNullish) _self2087 = GlobalV;
w_2096 = (ToNum(u_2094) - HSTOP_1899);
su_1922 = u_2094;
fo_2097 = (LtN(u_2094, HSTOP_1899) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2094) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2098 = (((0.35 + (0.65 * ToNum(fo_2097))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2096 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1898)));
InvokeC(foam_1914, "setAttribute", ref _mc2099[191], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1857).S(" ").N((WY_1856 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2098)))).S(")").End())));
InvokeC(foam_1914, "setAttribute", ref _mc2099[192], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2097) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2096 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
Call(at_1891, V.Undef, foamPatch_1915, ((V)(LX_1857)), ((V)((WY_1856 + 2D))), ((V)(((0.4 + (0.6 * km_1898)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2096 / 0.4))), ((V)(0.01)), ((V)(1D))))))), ((V)((((9D + (12D * km_1898)) / 21D) * ToNum(Call(cl_18, V.Undef, ((V)((w_2096 / 0.4))), ((V)(0.01)), ((V)(1D))))))));
InvokeC(foamPatch_1915, "setAttribute", ref _mc2099[193], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2096 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2096 > 0D) ? 1D : 0D))))));
if ((w_2096 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_833, "fan", ref _ic2100[404])))) {
double n_2101 = 0;
SetC(st_833, "fan", ((V)(1D)), ref _ic2100[405]);
n_2101 = Round((10D + (40D * km_1898)));
{
double i_2102 = 0;
i_2102 = 0D;
while (true) {
if (!((i_2102 < n_2101))) break;
double a_2104 = 0;
double sp_2105 = 0;
a_2104 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 2.3));
sp_2105 = ((150D + (380D * km_1898)) * (0.4 + (ToNum(Call(Rq_1910, V.Undef)) * 0.8)));
Call(spawn_1920, V.Undef, ((V)((LX_1857 + (FdLibm.Cos(a_2104) * 12D)))), ((V)((WY_1856 - 6D))), ((V)((FdLibm.Cos(a_2104) * sp_2105))), ((V)((FdLibm.Sin(a_2104) * sp_2105))), ((V)((2.5 + (ToNum(Call(Rq_1910, V.Undef)) * (3D + (4D * km_1898)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2104) * sp_2105)) > 220D) ? ((WY_1856 + 50D) + (ToNum(Call(Rq_1910, V.Undef)) * 90D)) : ((WY_1856 - 12D) + (ToNum(Call(Rq_1910, V.Undef)) * 36D))))));
i_2102++;
}
}
}
InvokeC(crowns_1924, "forEach", ref _mc2099[194], Fn((V _arrowThis2113, int _argc2106, V c_2112, V _a2109, V _a2110, V _a2111, V[] _rest2107) => {
IC[] _ic2114 = _ic;
return Call(crownUpd_1925, V.Undef, c_2112, ((V)(((w_2096 - ToNum(GetC(c_2112, "t0", ref _ic2114[406]))) * ToNum((GetC(c_2112, "sp", ref _ic2114[407]) is var _t2115 && Truthy(_t2115) ? _t2115 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1931, V.Undef, ((V)((w_2096 - T2_1906))));
InvokeC(srings_1916, "forEach", ref _mc2099[196], Fn((V _arrowThis2123, int _argc2116, V r_2122, V _a2119, V _a2120, V _a2121, V[] _rest2117) => {
MC[] _mc2127 = _mc;
IC[] _ic2126 = _ic;
double q_2124 = 0;
double rr_2125 = 0;
q_2124 = (w_2096 - ToNum(GetC(r_2122, "d0", ref _ic2126[408])));
if (((q_2124 < 0D) || (GtN(GetC(r_2122, "d0", ref _ic2126[409]), 0.5) && (H2_1902 <= 0D)))) {
return default;
}
rr_2125 = (14D + ((((RX_1852 - IR_1855) - 24D) * (1D - FdLibm.Exp(((-q_2124) * 2.2)))) * (GtN(GetC(r_2122, "d0", ref _ic2126[410]), 0.5) ? 0.7 : 1D)));
Call(at_1891, V.Undef, GetC(r_2122, "e", ref _ic2126[411]), ((V)(LX_1857)), ((V)((WY_1856 + 2D))), ((V)((rr_2125 / 140D))), ((V)((rr_2125 / 140D))));
InvokeC(GetC(r_2122, "e", ref _ic2126[412]), "setAttribute", ref _mc2127[195], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2124 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
{
foreach (V _k2128 in new JsIter(drops_1919)) {
V q_2129 = default;
q_2129 = _k2128;
double sp_2130 = 0;
double sx_2131 = 0;
if (!(Truthy(GetC(q_2129, "on", ref _ic2100[413])))) {
continue;
}
OpSetC(q_2129, "vy", 0, ((V)((900D * ToNum(dt_2095)))), ref _ic2100[414]);
OpSetC(q_2129, "x", 0, ((V)((ToNum(GetC(q_2129, "vx", ref _ic2100[415])) * ToNum(dt_2095)))), ref _ic2100[416]);
OpSetC(q_2129, "y", 0, ((V)((ToNum(GetC(q_2129, "vy", ref _ic2100[417])) * ToNum(dt_2095)))), ref _ic2100[418]);
if ((GtN(GetC(q_2129, "vy", ref _ic2100[419]), 0D) && Ge(GetC(q_2129, "y", ref _ic2100[420]), GetC(q_2129, "ly", ref _ic2100[421])))) {
SetC(q_2129, "on", ((V)(0D)), ref _ic2100[422]);
SetC(GetC(GetC(q_2129, "g", ref _ic2100[423]), "style", ref _ic2100[424]), "display", ((V)("none")), ref _ic2100[425]);
if (!(Truthy(GetC(q_2129, "ns", ref _ic2100[426])))) {
Call(land_1923, V.Undef, GetC(q_2129, "x", ref _ic2100[427]), GetC(q_2129, "ly", ref _ic2100[428]));
}
continue;
}
sp_2130 = Hypot(ToNum(GetC(q_2129, "vx", ref _ic2100[429])), ToNum(GetC(q_2129, "vy", ref _ic2100[430])));
sx_2131 = (1D + Min(0.7, (sp_2130 / 1000D)));
InvokeC(GetC(q_2129, "g", ref _ic2100[435]), "setAttribute", ref _mc2099[197], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2129, "x", ref _ic2100[431]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2129, "y", ref _ic2100[432]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2129, "vy", ref _ic2100[433])), ToNum(GetC(q_2129, "vx", ref _ic2100[434]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2131)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2131))))).S(")").End())));
}
}
InvokeC(minis_1917, "forEach", ref _mc2099[200], Fn((V _arrowThis2139, int _argc2132, V o_2138, V _a2135, V _a2136, V _a2137, V[] _rest2133) => {
MC[] _mc2142 = _mc;
IC[] _ic2141 = _ic;
double q_2140 = 0;
q_2140 = (ToNum(su_1922) - ToNum(GetC(o_2138, "t0", ref _ic2141[436])));
if ((q_2140 > 0.6)) {
if ((q_2140 < 0.7)) {
InvokeC(GetC(o_2138, "e", ref _ic2141[437]), "setAttribute", ref _mc2142[198], ((V)("opacity")), ((V)(0D)));
}
return default;
}
{
double z_2143 = 0;
z_2143 = ((3D + ((20D * Max(0D, q_2140)) / 0.6)) / 23D);
Call(at_1891, V.Undef, GetC(o_2138, "e", ref _ic2141[438]), GetC(o_2138, "x", ref _ic2141[439]), GetC(o_2138, "y", ref _ic2141[440]), ((V)(z_2143)), ((V)(z_2143)));
}
InvokeC(GetC(o_2138, "e", ref _ic2141[441]), "setAttribute", ref _mc2142[199], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2140 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1918, "forEach", ref _mc2099[203], Fn((V _arrowThis2151, int _argc2144, V o_2150, V _a2147, V _a2148, V _a2149, V[] _rest2145) => {
MC[] _mc2155 = _mc;
IC[] _ic2154 = _ic;
double q_2152 = 0;
V g_2153 = default;
q_2152 = (ToNum(su_1922) - ToNum(GetC(o_2150, "t0", ref _ic2154[442])));
if ((q_2152 > 1.2)) {
if ((q_2152 < 1.3)) {
InvokeC(GetC(o_2150, "e", ref _ic2154[443]), "setAttribute", ref _mc2155[201], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2153 = Call(cl_18, V.Undef, ((V)((q_2152 / 0.08))), ((V)(0.1)), ((V)(1D)));
Call(at_1891, V.Undef, GetC(o_2150, "e", ref _ic2154[444]), GetC(o_2150, "x", ref _ic2154[445]), GetC(o_2150, "y", ref _ic2154[446]), g_2153, g_2153);
InvokeC(GetC(o_2150, "e", ref _ic2154[447]), "setAttribute", ref _mc2155[202], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2152 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1976, V.Undef, ((V)(w_2096)), dt_2095);
if (Truthy(bow_1932)) {
InvokeC(bow_1932, "setAttribute", ref _mc2099[204], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2096 - ((CV_1904 >= 1D) ? CD_1941 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1976 = Fn((V _self2156, int _argc2157, V w_2163, V dt_2164, V _a2161, V _a2162, V[] _rest2158) => {
MC[] _mc2175 = _mc;
IC[] _ic2174 = _ic;
double tau_2165 = 0;
V put_2166 = default;
double inO_2167 = 0;
if (_self2156.IsNullish) _self2156 = GlobalV;
{
foreach (V _k2168 in new JsIter(lens_1970)) {
V q_2169 = default;
q_2169 = _k2168;
double tau_2170 = 0;
double s_2171 = 0;
double sc_2172 = 0;
V lo_2173 = default;
tau_2170 = (ToNum(w_2163) - ToNum(GetC(q_2169, "ta", ref _ic2174[448])));
if ((tau_2170 < 0D)) {
continue;
}
if (Gt(((V)(tau_2170)), GetC(q_2169, "life", ref _ic2174[449]))) {
if (!(Truthy(GetC(q_2169, "gone", ref _ic2174[450])))) {
SetC(q_2169, "gone", ((V)(1D)), ref _ic2174[451]);
InvokeC(GetC(q_2169, "g", ref _ic2174[452]), "setAttribute", ref _mc2175[205], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(q_2169, "tr", ref _ic2174[453]), "setAttribute", ref _mc2175[206], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2171 = ((ToNum(GetC(q_2169, "v0", ref _ic2174[454])) * tau_2170) + (((0.5 * ToNum(GetC(q_2169, "a", ref _ic2174[455]))) * tau_2170) * tau_2170));
sc_2172 = ((tau_2170 < 0.08) ? (1.25 - ((0.25 * tau_2170) / 0.08)) : 1D);
InvokeC(GetC(q_2169, "g", ref _ic2174[459]), "setAttribute", ref _mc2175[207], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2169, "x", ref _ic2174[456]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2170 * 5D))), GetC(q_2169, "ph", ref _ic2174[457])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2169, "y0", ref _ic2174[458]), ((V)(s_2171))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2172)))).S(")").End())));
lo_2173 = Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2169, "life", ref _ic2174[460])) - tau_2170) / 0.35))), ((V)(0D)), ((V)(1D))));
InvokeC(GetC(q_2169, "g", ref _ic2174[461]), "setAttribute", ref _mc2175[208], ((V)("opacity")), lo_2173);
Call(at_1891, V.Undef, GetC(q_2169, "tr", ref _ic2174[462]), Add(GetC(q_2169, "x", ref _ic2174[463]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2170 * 5D))), GetC(q_2169, "ph", ref _ic2174[464])))))))), Add(GetC(q_2169, "y0", ref _ic2174[465]), ((V)(s_2171))), ((V)(sc_2172)), ((V)((sc_2172 * Max(0.01, (Min(s_2171, 90D) / 90D))))));
InvokeC(GetC(q_2169, "tr", ref _ic2174[466]), "setAttribute", ref _mc2175[209], ((V)("opacity")), lo_2173);
}
}
if ((CV_1904 <= 0D)) {
return default;
}
if ((LtN(w_2163, CR0_1937) || GtN(w_2163, (CD_1941 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1944, "style", ref _ic2174[467]), "display", ref _ic2174[468]), "none")) {
SetC(GetC(cvG_1944, "style", ref _ic2174[469]), "display", ((V)("none")), ref _ic2174[470]);
}
return default;
}
SetC(GetC(cvG_1944, "style", ref _ic2174[471]), "display", ((V)("")), ref _ic2174[472]);
if (!(NumTruthy(cvSfx_1971))) {
cvSfx_1971 = 1D;
InvokeC(SFX_21, "splash", ref _mc2175[210]);
}
if (((!(NumTruthy(cvHit_1972)) && GeN(w_2163, CR1_1938)) && (CV_1904 > 0D))) {
cvHit_1972 = 1D;
InvokeC(SFX_21, "splash", ref _mc2175[211]);
}
tau_2165 = (ToNum(w_2163) - U0_1934);
put_2166 = Fn((V _arrowThis2185, int _argc2176, V e_2182, V y_2183, V on_2184, V _a2181, V[] _rest2177) => {
MC[] _mc2186 = _mc;
if (Truthy(on_2184)) {
Call(at_1891, V.Undef, e_2182, ((V)(0D)), y_2183, ((V)(1D)), ((V)(1D)));
}
InvokeC(e_2182, "setAttribute", ref _mc2186[212], ((V)("opacity")), ((V)((Truthy(on_2184) ? 1D : 0D))));
return default;
}, 3, "", true);
if (LtN(w_2163, F0_1935)) {
V xt_2187 = default;
V xb_2188 = default;
double yT_2189 = 0;
double yB_2190 = 0;
double wb0_2191 = 0;
double wb_2192 = 0;
double wt_2193 = 0;
V body_2194 = default;
V foam_2195 = default;
V light_2196 = default;
xt_2187 = Call(cl_18, V.Undef, ((V)((tau_2165 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2188 = Call(cl_18, V.Undef, ((V)(((tau_2165 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2189 = (WY_1856 - (((WY_1856 + (0.6 * ToNum(H_740))) * ToNum(xt_2187)) * (1.6 - (0.6 * ToNum(xt_2187)))));
yB_2190 = (WY_1856 - (((WY_1856 + (0.25 * ToNum(H_740))) * ToNum(xb_2188)) * (1.4 - (0.4 * ToNum(xb_2188)))));
wb0_2191 = (150D * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2165 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2192 = (wb0_2191 * (1D - (0.55 * ToNum(xb_2188))));
wt_2193 = (wb0_2191 * (1.15 + (1.9 * ToNum(xt_2187))));
body_2194 = ((V)(""));
foam_2195 = ((V)(""));
light_2196 = ((V)(""));
if ((((yB_2190 + 50D) > 0D) && ((yB_2190 - yT_2189) > 2D))) {
V P_2197 = default;
P_2197 = Call(plumeP_1977, V.Undef, ((V)(yT_2189)), ((V)(yB_2190)), ((V)(wb_2192)), ((V)(wt_2193)), w_2163, (LeN(xb_2188, 0D) ? V.True : V.False));
body_2194 = GetI(P_2197, 0);
foam_2195 = GetI(P_2197, 1);
light_2196 = GetI(Call(plumeP_1977, V.Undef, ((V)((yT_2189 + (0.14 * (yB_2190 - yT_2189))))), ((V)(yB_2190)), ((V)((wb_2192 * 0.5))), ((V)((wt_2193 * 0.58))), Add(w_2163, ((V)(1.7))), (LeN(xb_2188, 0D) ? V.True : V.False)), 0);
Object_assign(cvB_1975, Lit(ref _sh[50], _ln[50], ((V)(wt_2193)), ((V)(yT_2189))));
} else {
SetC(cvB_1975, "top", ((V)((-999D))), ref _ic2174[473]);
}
InvokeC(cvBody_1947, "setAttribute", ref _mc2175[213], ((V)("d")), body_2194);
InvokeC(cvEdge_1950, "setAttribute", ref _mc2175[214], ((V)("d")), body_2194);
InvokeC(cvFoam_1949, "setAttribute", ref _mc2175[215], ((V)("d")), foam_2195);
InvokeC(cvLight_1948, "setAttribute", ref _mc2175[216], ((V)("d")), light_2196);
} else {
V q_2198 = default;
V qd_2199 = default;
V yB_2200 = default;
V yT_2201 = default;
SetC(cvB_1975, "top", ((V)((-999D))), ref _ic2174[474]);
if (!(NumTruthy(cvFell_1973))) {
cvFell_1973 = 1D;
SetC(GetC(plG_1946, "style", ref _ic2174[475]), "display", ((V)("none")), ref _ic2174[476]);
}
q_2198 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2163) - F0_1935) / (F1_1936 - F0_1935)))), ((V)(0D)), ((V)(1D)));
qd_2199 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2163) - CH_1940) / (CD_1941 - CH_1940)))), ((V)(0D)), ((V)(1D)));
yB_2200 = (LtN(w_2163, F1_1936) ? ((V)(((-70D) + (ToNum(Add(H_740, ((V)(140D)))) * ((0.35 * ToNum(q_2198)) + ((0.65 * ToNum(q_2198)) * ToNum(q_2198))))))) : Add(Add(H_740, ((V)(70D))), ((V)((100D * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(w_2163) - F1_1936) / (CH_1940 - F1_1936)))), ((V)(0D)), ((V)(1D)))))))));
yT_2201 = Call(lerp_19, V.Undef, ((V)(CTOP_1942)), Add(H_740, ((V)(110D))), ((V)((ToNum(qd_2199) * ToNum(qd_2199)))));
Call(put_2166, V.Undef, shB_1954, yB_2200, (LtN(w_2163, CH_1940) ? V.True : V.False));
Call(put_2166, V.Undef, stB_1956, yB_2200, (LtN(w_2163, F1_1936) ? V.True : V.False));
Call(put_2166, V.Undef, shT_1955, yT_2201, (GeN(w_2163, CH_1940) ? V.True : V.False));
Call(put_2166, V.Undef, stT_1957, yT_2201, (GeN(w_2163, CH_1940) ? V.True : V.False));
}
inO_2167 = (ToNum(Call(cl_18, V.Undef, ((V)((((ToNum(w_2163) - F1_1936) + 0.05) / 0.06))), ((V)(0D)), ((V)(1D)))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (((ToNum(w_2163) - CH_1940) - 0.06) / 0.14)))), ((V)(0D)), ((V)(1D)))));
InvokeC(fdr_1966, "forEach", ref _mc2175[218], Fn((V _arrowThis2209, int _argc2202, V q_2208, V _a2205, V _a2206, V _a2207, V[] _rest2203) => {
MC[] _mc2213 = _mc;
IC[] _ic2212 = _ic;
double ta_2210 = 0;
double y_2211 = 0;
ta_2210 = (ToNum(w_2163) - ToNum(GetC(q_2208, "t0", ref _ic2212[477])));
if (((ta_2210 < 0D) || GtN(w_2163, (F1_1936 + 0.02)))) {
if (Truthy(GetC(q_2208, "on", ref _ic2212[478]))) {
SetC(q_2208, "on", ((V)(0D)), ref _ic2212[479]);
SetC(GetC(GetC(q_2208, "g", ref _ic2212[480]), "style", ref _ic2212[481]), "display", ((V)("none")), ref _ic2212[482]);
}
return default;
}
y_2211 = (((-20D) + (ToNum(GetC(q_2208, "v", ref _ic2212[483])) * ta_2210)) + ((700D * ta_2210) * ta_2210));
if (Gt(((V)(y_2211)), Add(H_740, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2208, "on", ref _ic2212[484])))) {
SetC(q_2208, "on", ((V)(1D)), ref _ic2212[485]);
SetC(GetC(GetC(q_2208, "g", ref _ic2212[486]), "style", ref _ic2212[487]), "display", ((V)("")), ref _ic2212[488]);
}
InvokeC(GetC(q_2208, "g", ref _ic2212[490]), "setAttribute", ref _mc2213[217], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2208, "x", ref _ic2212[489]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2211)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2210 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
if (((inO_2167 > 0D) || (cvIO_1974 > 0D))) {
cvIO_1974 = inO_2167;
InvokeC(caus_1959, "forEach", ref _mc2175[220], Fn((V _arrowThis2221, int _argc2214, V c_2220, V _a2217, V _a2218, V _a2219, V[] _rest2215) => {
MC[] _mc2223 = _mc;
IC[] _ic2222 = _ic;
OpSetC(c_2220, "x", 0, ((V)((ToNum(GetC(c_2220, "vx", ref _ic2222[491])) * ToNum(dt_2164)))), ref _ic2222[492]);
if (LtN(GetC(c_2220, "x", ref _ic2222[493]), (-120D))) {
OpSetC(c_2220, "x", 0, Add(W_739, ((V)(240D))), ref _ic2222[494]);
}
if (Gt(GetC(c_2220, "x", ref _ic2222[495]), Add(W_739, ((V)(120D))))) {
OpSetC(c_2220, "x", 1, Add(W_739, ((V)(240D))), ref _ic2222[496]);
}
Call(at_1891, V.Undef, GetC(c_2220, "e", ref _ic2222[497]), GetC(c_2220, "x", ref _ic2222[498]), Add(GetC(c_2220, "y", ref _ic2222[499]), ((V)((6D * FdLibm.Sin(((ToNum(w_2163) * 3D) + (ToNum(GetC(c_2220, "x", ref _ic2222[500])) * 0.01))))))), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(c_2220, "e", ref _ic2222[501]), "setAttribute", ref _mc2223[219], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.3 * inO_2167)))));
return default;
}, 1, "", true));
InvokeC(bubs_1960, "forEach", ref _mc2175[222], Fn((V _arrowThis2231, int _argc2224, V b_2230, V _a2227, V _a2228, V _a2229, V[] _rest2225) => {
MC[] _mc2233 = _mc;
IC[] _ic2232 = _ic;
OpSetC(b_2230, "y", 0, ((V)((ToNum(GetC(b_2230, "vy", ref _ic2232[502])) * ToNum(dt_2164)))), ref _ic2232[503]);
if (LtN(GetC(b_2230, "y", ref _ic2232[504]), (-20D))) {
OpSetC(b_2230, "y", 0, Add(H_740, ((V)(60D))), ref _ic2232[505]);
}
Call(at_1891, V.Undef, GetC(b_2230, "e", ref _ic2232[506]), Add(GetC(b_2230, "x", ref _ic2232[507]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2163) * 7D))), GetC(b_2230, "ph", ref _ic2232[508])))))))), GetC(b_2230, "y", ref _ic2232[509]), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(b_2230, "e", ref _ic2232[510]), "setAttribute", ref _mc2233[221], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(inO_2167))));
return default;
}, 1, "", true));
InvokeC(strk_1961, "forEach", ref _mc2175[224], Fn((V _arrowThis2241, int _argc2234, V s_2240, V _a2237, V _a2238, V _a2239, V[] _rest2235) => {
MC[] _mc2245 = _mc;
IC[] _ic2244 = _ic;
V fl_2242 = default;
V L_2243 = default;
fl_2242 = (LtN(w_2163, (F1_1936 + 0.08)) ? V.True : V.False);
L_2243 = (Truthy(fl_2242) ? ((V)((ToNum(GetC(s_2240, "l", ref _ic2244[511])) * 1.8))) : GetC(s_2240, "l", ref _ic2244[512]));
OpSetC(s_2240, "y", 0, ((V)(((Truthy(fl_2242) ? 1100D : (-90D)) * ToNum(dt_2164)))), ref _ic2244[513]);
if (LtN(GetC(s_2240, "y", ref _ic2244[514]), ((-ToNum(GetC(s_2240, "l", ref _ic2244[515]))) * 2D))) {
OpSetC(s_2240, "y", 0, Add(H_740, ((V)((ToNum(GetC(s_2240, "l", ref _ic2244[516])) * 4D)))), ref _ic2244[517]);
}
if (Gt(GetC(s_2240, "y", ref _ic2244[518]), Add(H_740, GetC(s_2240, "l", ref _ic2244[519])))) {
OpSetC(s_2240, "y", 1, Add(H_740, ((V)((ToNum(GetC(s_2240, "l", ref _ic2244[520])) * 4D)))), ref _ic2244[521]);
}
Call(at_1891, V.Undef, GetC(s_2240, "e", ref _ic2244[522]), GetC(s_2240, "x", ref _ic2244[523]), GetC(s_2240, "y", ref _ic2244[524]), ((V)(1D)), ((V)((ToNum(L_2243) / 100D))));
InvokeC(GetC(s_2240, "e", ref _ic2244[525]), "setAttribute", ref _mc2245[223], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.45 * inO_2167)))));
return default;
}, 1, "", true));
}
InvokeC(cspr_1967, "forEach", ref _mc2175[227], Fn((V _arrowThis2254, int _argc2246, V q_2252, V i_2253, V _a2250, V _a2251, V[] _rest2247) => {
MC[] _mc2259 = _mc;
IC[] _ic2256 = _ic;
double tl_2255 = 0;
tl_2255 = ((U0_1934 + 0.03) + ((0.2 * ToNum(i_2253)) / ToNum(GetLen(cspr_1967))));
if ((((!(Truthy(GetC(q_2252, "on", ref _ic2256[526]))) && LtN(w_2163, F0_1935)) && GtN(GetC(cvB_1975, "top", ref _ic2256[527]), (-10D))) && GeN(w_2163, tl_2255))) {
double x_2257 = 0;
x_2257 = (PX_1850 + ((((ToNum(Call(Rq_1910, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1975, "bw", ref _ic2256[528]))) * 0.9));
Object_assign(q_2252, Lit(ref _sh[51], _ln[51], ((V)(1D)), w_2163, ((V)(x_2257)), ((V)((ToNum(GetC(cvB_1975, "top", ref _ic2256[529])) - 6D))), ((V)((((x_2257 - PX_1850) * 1.4) + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1910, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2252, "on", ref _ic2256[530]), 1D)) {
double g_2258 = 0;
OpSetC(q_2252, "vy", 0, ((V)((900D * ToNum(dt_2164)))), ref _ic2256[531]);
OpSetC(q_2252, "x", 0, ((V)((ToNum(GetC(q_2252, "vx", ref _ic2256[532])) * ToNum(dt_2164)))), ref _ic2256[533]);
OpSetC(q_2252, "y", 0, ((V)((ToNum(GetC(q_2252, "vy", ref _ic2256[534])) * ToNum(dt_2164)))), ref _ic2256[535]);
g_2258 = (1D + ((ToNum(w_2163) - ToNum(GetC(q_2252, "t0", ref _ic2256[536]))) * 2D));
if ((((ToNum(w_2163) - ToNum(GetC(q_2252, "t0", ref _ic2256[537]))) > 0.7) || Gt(GetC(q_2252, "y", ref _ic2256[538]), Add(H_740, ((V)(30D)))))) {
SetC(q_2252, "on", ((V)(2D)), ref _ic2256[539]);
InvokeC(GetC(q_2252, "e", ref _ic2256[540]), "setAttribute", ref _mc2259[225], ((V)("opacity")), ((V)(0D)));
} else {
Call(at_1891, V.Undef, GetC(q_2252, "e", ref _ic2256[541]), GetC(q_2252, "x", ref _ic2256[542]), GetC(q_2252, "y", ref _ic2256[543]), ((V)(g_2258)), ((V)(g_2258)));
InvokeC(GetC(q_2252, "e", ref _ic2256[544]), "setAttribute", ref _mc2259[226], ((V)("opacity")), ((V)(1D)));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1977 = FnTup((V _self2260, int _argc2261, V yT_2267, V yB_2268, V wb_2269, V wt_2270, V[] _rest2262) => {
MC[] _mc2292 = _mc;
V P_2273 = default;
V C_2274 = default;
double hg_2275 = 0;
V hw_2276 = default;
V mid_2277 = default;
V N_2278 = default;
JsStrBuf d_2279 = null;
JsStrBuf f_2280 = null;
V w_2271 = default;
V att_2272 = default;
if (_self2260.IsNullish) _self2260 = GlobalV;
w_2271 = (_argc2261 > 4 ? _rest2262[0] : V.Undef);
att_2272 = (_argc2261 > 5 ? _rest2262[1] : V.Undef);
P_2273 = Arr();
C_2274 = Arr();
hg_2275 = Max(1D, (ToNum(yB_2268) - ToNum(yT_2267)));
hw_2276 = Fn((V _arrowThis2288, int _argc2281, V s_2287, V _a2284, V _a2285, V _a2286, V[] _rest2282) => {
return Add(Add(wb_2269, ((V)(((ToNum(wt_2270) - ToNum(wb_2269)) * Pow(ToNum(s_2287), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2287) * 8D) + (ToNum(w_2271) * 13D)))))));
}, 1, "", true);
{
double i_2289 = 0;
i_2289 = 0D;
while (true) {
if (!((i_2289 <= 12D))) break;
double a_2291 = 0;
a_2291 = ((i_2289 / 12D) * System.Math.PI);
PushC(P_2273, ref _mc2292[228], Arr(((V)((PX_1850 + (FdLibm.Cos(a_2291) * ToNum(wb_2269))))), Add(yB_2268, ((V)((FdLibm.Sin(a_2291) * (Truthy(att_2272) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2289 * 1.7) + (ToNum(w_2271) * 6D)))))))))))));
i_2289++;
}
}
{
double i_2293 = 0;
i_2293 = 1D;
while (true) {
if (!((i_2293 <= 8D))) break;
PushC(P_2273, ref _mc2292[229], Arr(((V)((PX_1850 - ToNum(Call(hw_2276, V.Undef, ((V)((i_2293 / 8D)))))))), ((V)((ToNum(yB_2268) - ((hg_2275 * i_2293) / 8D))))));
i_2293++;
}
}
{
double i_2295 = 0;
i_2295 = 0D;
while (true) {
if (!((i_2295 <= 30D))) break;
double u_2297 = 0;
double lump_2298 = 0;
double pt_2299 = 0;
V p_2300 = default;
u_2297 = (i_2295 / 30D);
lump_2298 = System.Math.Abs(FdLibm.Sin((((u_2297 * System.Math.PI) * 4.5) + (ToNum(w_2271) * 2.2))));
pt_2299 = Pow((1D - lump_2298), 10D);
p_2300 = Arr(((V)((PX_1850 + ((((u_2297 * 2D) - 1D) * ToNum(Call(hw_2276, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2267) - (12D * FdLibm.Sin((u_2297 * System.Math.PI)))) - (20D * lump_2298)) - (26D * pt_2299)))));
PushC(P_2273, ref _mc2292[230], p_2300);
PushC(C_2274, ref _mc2292[231], p_2300);
i_2295++;
}
}
{
double i_2301 = 0;
i_2301 = 8D;
while (true) {
if (!((i_2301 >= 1D))) break;
PushC(P_2273, ref _mc2292[232], Arr(Add(((V)(PX_1850)), Call(hw_2276, V.Undef, ((V)((i_2301 / 8D))))), ((V)((ToNum(yB_2268) - ((hg_2275 * i_2301) / 8D))))));
i_2301--;
}
}
mid_2277 = Fn((V _arrowThis2311, int _argc2303, V p_2309, V q_2310, V _a2307, V _a2308, V[] _rest2304) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2309, 0), GetI(q_2310, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2309, 1), GetI(q_2310, 1))) / 2D))))).End()));
}, 2, "", true);
N_2278 = GetLen(P_2273);
d_2279 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2277, V.Undef, GetI(P_2273, 0), GetI(P_2273, 1))).End());
{
double i_2312 = 0;
i_2312 = 1D;
while (true) {
if (!(Le(((V)(i_2312)), N_2278))) break;
V p_2314 = default;
p_2314 = GetIdx(P_2273, (i_2312 % ToNum(N_2278)));
d_2279.S("Q").V(Call(r2_20, V.Undef, GetI(p_2314, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2314, 1))).S(" ").V(Call(mid_2277, V.Undef, p_2314, GetIdx(P_2273, ((i_2312 + 1D) % ToNum(N_2278)))));
i_2312++;
}
}
f_2280 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2274, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2274, 0), 1))).End());
{
double i_2315 = 0;
i_2315 = 1D;
while (true) {
if (!((i_2315 < (ToNum(GetLen(C_2274)) - 1D)))) break;
f_2280.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2274, i_2315), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2274, i_2315), 1))).S(" ").V(Call(mid_2277, V.Undef, GetIdx(C_2274, i_2315), GetIdx(C_2274, (i_2315 + 1D))));
i_2315++;
}
}
return new Tup(((V)(string.Concat(d_2279.Str, "Z"))), ((V)(f_2280.Str)));
return default;
}, 6, "plumeP", false);
preScene_1983 = Fn((V _self2317, int _argc2318, V LV_2324, V _a2321, V _a2322, V _a2323, V[] _rest2319) => {
MC[] _mc2345 = _mc;
IC[] _ic2344 = _ic;
V G_2325 = default;
V BG_2326 = default;
V shad_2327 = default;
V fl_2328 = default;
V fr2_2329 = default;
V pins_2330 = default;
V bEl_2331 = default;
V bR_2332 = default;
V hand_2333 = default;
V ball_2334 = default;
double tossN_2335 = 0;
double s1_2336 = 0;
V committed_2337 = default;
V mk_2338 = default;
V notes_2339 = default;
double noteN_2340 = 0;
double noteT_2341 = 0;
double splT_2342 = 0;
V eo_2343 = default;
if (_self2317.IsNullish) _self2317 = GlobalV;
G_2325 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
BG_2326 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_764, "insertBefore", ref _mc2345[233], BG_2326, GetC(scF_764, "firstChild", ref _ic2344[545]));
shad_2327 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[52], _ln[52], ((V)(49D)), ((V)(10D)), ((V)("#0b3a78")), ((V)(0D))), scB_756);
fl_2328 = InvokeC(friends_828, "find", ref _mc2345[234], Fn((V _arrowThis2353, int _argc2346, V f_2352, V _a2349, V _a2350, V _a2351, V[] _rest2347) => {
IC[] _ic2354 = _ic;
return ((!(Truthy(GetC(f_2352, "in", ref _ic2354[546]))) && LtN(GetC(f_2352, "side", ref _ic2354[547]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2329 = InvokeC(friends_828, "find", ref _mc2345[235], Fn((V _arrowThis2362, int _argc2355, V f_2361, V _a2358, V _a2359, V _a2360, V[] _rest2356) => {
IC[] _ic2363 = _ic;
return ((!(Truthy(GetC(f_2361, "in", ref _ic2363[548]))) && GtN(GetC(f_2361, "side", ref _ic2363[549]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2330 = InvokeC(friends_828, "filter", ref _mc2345[236], Fn((V _arrowThis2371, int _argc2364, V f_2370, V _a2367, V _a2368, V _a2369, V[] _rest2365) => {
IC[] _ic2372 = _ic;
return GetC(f_2370, "in", ref _ic2372[550]);
}, 1, "", true));
bEl_2331 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2326);
SetC(bEl_2331, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2344[551]);
bR_2332 = InvokeC(bEl_2331, "querySelector", ref _mc2345[237], ((V)(".ygsBr")));
hand_2333 = FnTup((V _arrowThis2380, int _argc2373, V f_2379, V _a2376, V _a2377, V _a2378, V[] _rest2374) => {
IC[] _ic2381 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2379, "x", ref _ic2381[552]), (GetC(f_2379, "rdx", ref _ic2381[553]) is var _t2382 && Truthy(_t2382) ? _t2382 : ((V)(0D))))) - (4D * ToNum(GetC(f_2379, "side", ref _ic2381[554])))))), ((V)((ToNum(GetC(f_2379, "y", ref _ic2381[555])) - 116D))));
}, 1, "", true);
ball_2334 = Lit(ref _sh[53], _ln[53], ((V)("held")), fl_2328, ((V)(0D)), fl_2328, fr2_2329, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2335 = 0D;
s1_2336 = 0D;
committed_2337 = (false ? V.True : V.False);
mk_2338 = Fn((V _arrowThis2391, int _argc2383, V txt_2389, V col_2390, V _a2387, V _a2388, V[] _rest2384) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2390).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2389).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_828, "forEach", ref _mc2345[238], Fn((V _arrowThis2399, int _argc2392, V fr_2398, V _a2395, V _a2396, V _a2397, V[] _rest2393) => {
IC[] _ic2400 = _ic;
SetC(fr_2398, "rdx", ((V)(0D)), ref _ic2400[556]);
SetC(fr_2398, "yw", ((V)((Truthy(GetC(fr_2398, "in", ref _ic2400[558])) ? 0D : (LtN(GetC(fr_2398, "side", ref _ic2400[557]), 0D) ? 22D : (-22D))))), ref _ic2400[559]);
SetC(fr_2398, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)(0D))), G_2325), ref _ic2400[560]);
SetC(GetC(fr_2398, "mk", ref _ic2400[561]), "innerHTML", (SEqN(LV_2324, 2D) ? Call(mk_2338, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2324, 1D) ? Call(mk_2338, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2400[562]);
SetC(fr_2398, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[55], _ln[55], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2325), ref _ic2400[563]);
return default;
}, 1, "", true));
notes_2339 = Arr();
{
double j_2401 = 0;
j_2401 = 0D;
while (true) {
if (!((j_2401 < 4D))) break;
V e_2403 = default;
e_2403 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)(0D))), G_2325);
SetC(e_2403, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2344[564]);
PushC(notes_2339, ref _mc2345[239], Lit(ref _sh[57], _ln[57], e_2403, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2401++;
}
}
noteN_2340 = 0D;
noteT_2341 = 0D;
splT_2342 = 0D;
eo_2343 = Fn((V _arrowThis2411, int _argc2404, V x_2410, V _a2407, V _a2408, V _a2409, V[] _rest2405) => {
return ((V)((1D - ((1D - ToNum(x_2410)) * (1D - ToNum(x_2410))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2412, int _argc2413, V t_2419, V dt_2420, V hit_2421, V _a2418, V[] _rest2414) => {
MC[] _mc2427 = _mc;
IC[] _ic2425 = _ic;
double ts_2422 = 0;
double tn_2423 = 0;
double fs_2424 = 0;
if (_self2412.IsNullish) _self2412 = GlobalV;
ts_2422 = ((ToNum(t_2419) - ToNum(T0p_1882)) / 1000D);
tn_2423 = ((ToNum(t_2419) - ToNum(noticeAt_1883)) / 1000D);
if (SEqS(GetC(ball_2334, "st", ref _ic2425[565]), "held")) {
Tup h_2426 = default;
h_2426 = CallT(hand_2333, V.Undef, GetC(ball_2334, "by", ref _ic2425[566]));
SetC(ball_2334, "x", h_2426.Get(0), ref _ic2425[567]);
SetC(ball_2334, "y", Add(h_2426.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2422 * 8D)))))), ref _ic2425[568]);
if ((((ts_2422 >= (0.2 + (tossN_2335 * 0.95))) && Lt(t_2419, noticeAt_1883)) && !(Truthy(hit_2421)))) {
SetC(ball_2334, "st", ((V)("fly")), ref _ic2425[569]);
SetC(ball_2334, "t0", t_2419, ref _ic2425[570]);
SetC(ball_2334, "from", GetC(ball_2334, "by", ref _ic2425[571]), ref _ic2425[572]);
SetC(ball_2334, "to", (SEq(GetC(ball_2334, "by", ref _ic2425[573]), fl_2328) ? fr2_2329 : fl_2328), ref _ic2425[574]);
tossN_2335++;
InvokeC(SFX_21, "tap", ref _mc2427[240]);
}
if (Truthy((hit_2421 is var _t2428 && Truthy(_t2428) ? _t2428 : ((GtN(LV_2324, 0D) && (tn_2423 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2334, "st", ((V)("fall")), ref _ic2425[575]);
SetC(ball_2334, "vx", ((V)(((-ToNum(GetC(GetC(ball_2334, "by", ref _ic2425[576]), "side", ref _ic2425[577]))) * 70D))), ref _ic2425[578]);
SetC(ball_2334, "vy", ((V)((-120D))), ref _ic2425[579]);
SetC(ball_2334, "gy", Add(GetC(GetC(ball_2334, "by", ref _ic2425[580]), "y", ref _ic2425[581]), ((V)(6D))), ref _ic2425[582]);
}
} else {
if (SEqS(GetC(ball_2334, "st", ref _ic2425[583]), "fly")) {
double a_2429 = 0;
Tup A_2430 = default;
Tup B_2431 = default;
a_2429 = ((ToNum(t_2419) - ToNum(GetC(ball_2334, "t0", ref _ic2425[584]))) / 800D);
A_2430 = CallT(hand_2333, V.Undef, GetC(ball_2334, "from", ref _ic2425[585]));
B_2431 = CallT(hand_2333, V.Undef, GetC(ball_2334, "to", ref _ic2425[586]));
if ((a_2429 < 1D)) {
SetC(ball_2334, "x", Call(lerp_19, V.Undef, A_2430.Get(0), B_2431.Get(0), ((V)(a_2429))), ref _ic2425[587]);
SetC(ball_2334, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2430.Get(1), B_2431.Get(1), ((V)(a_2429)))) - ((500D * a_2429) * (1D - a_2429))))), ref _ic2425[588]);
} else {
if ((Lt(t_2419, Add(noticeAt_1883, ((V)(150D)))) || SEqN(LV_2324, 0D))) {
SetC(ball_2334, "st", ((V)("held")), ref _ic2425[589]);
SetC(ball_2334, "by", GetC(ball_2334, "to", ref _ic2425[590]), ref _ic2425[591]);
InvokeC(SFX_21, "tap", ref _mc2427[241]);
} else {
SetC(ball_2334, "st", ((V)("fall")), ref _ic2425[592]);
SetC(ball_2334, "x", B_2431.Get(0), ref _ic2425[593]);
SetC(ball_2334, "y", B_2431.Get(1), ref _ic2425[594]);
SetC(ball_2334, "vx", ((V)((((ToNum(B_2431.Get(0)) - ToNum(A_2430.Get(0))) / 0.8) * 0.45))), ref _ic2425[595]);
SetC(ball_2334, "vy", ((V)(620D)), ref _ic2425[596]);
SetC(ball_2334, "gy", Add(GetC(GetC(ball_2334, "to", ref _ic2425[597]), "y", ref _ic2425[598]), ((V)(6D))), ref _ic2425[599]);
}
}
} else {
if (SEqS(GetC(ball_2334, "st", ref _ic2425[600]), "fall")) {
OpSetC(ball_2334, "vy", 0, ((V)((900D * ToNum(dt_2420)))), ref _ic2425[601]);
OpSetC(ball_2334, "x", 0, ((V)((ToNum(GetC(ball_2334, "vx", ref _ic2425[602])) * ToNum(dt_2420)))), ref _ic2425[603]);
OpSetC(ball_2334, "y", 0, ((V)((ToNum(GetC(ball_2334, "vy", ref _ic2425[604])) * ToNum(dt_2420)))), ref _ic2425[605]);
if (Gt(GetC(ball_2334, "y", ref _ic2425[606]), GetC(ball_2334, "gy", ref _ic2425[607]))) {
SetC(ball_2334, "y", GetC(ball_2334, "gy", ref _ic2425[608]), ref _ic2425[609]);
if (GtN(GetC(ball_2334, "vy", ref _ic2425[610]), 140D)) {
OpSetC(ball_2334, "vy", 2, ((V)((-0.42))), ref _ic2425[611]);
OpSetC(ball_2334, "vx", 2, ((V)(0.7)), ref _ic2425[612]);
InvokeC(SFX_21, "tap", ref _mc2427[242]);
} else {
SetC(ball_2334, "vy", ((V)(0D)), ref _ic2425[613]);
OpSetC(ball_2334, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2420)) * 3D)))), ref _ic2425[614]);
}
}
}
}
}
InvokeC(bEl_2331, "setAttribute", ref _mc2427[243], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2334, "x", ref _ic2425[615]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2334, "y", ref _ic2425[616]))).S(")").End())));
InvokeC(bR_2332, "setAttribute", ref _mc2427[244], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2334, "st", ref _ic2425[618]), "held") ? 0D : ((ts_2422 * 400D) + (ToNum(GetC(ball_2334, "x", ref _ic2425[617])) * 0.8))))))).S(")").End())));
noteT_2341 = (noteT_2341 - ToNum(dt_2420));
if (((!(Truthy(hit_2421)) && ((tn_2423 < 0D) || SEqN(LV_2324, 0D))) && (noteT_2341 <= 0D))) {
V f_2432 = default;
V n_2433 = default;
noteT_2341 = 0.42;
f_2432 = GetIdx(friends_828, (noteN_2340 % ToNum(GetLen(friends_828))));
n_2433 = GetIdx(notes_2339, (noteN_2340 % 4D));
noteN_2340++;
Object_assign(n_2433, Lit(ref _sh[58], _ln[58], ((V)(ts_2422)), Add(Add(GetC(f_2432, "x", ref _ic2425[619]), (GetC(f_2432, "rdx", ref _ic2425[620]) is var _t2434 && Truthy(_t2434) ? _t2434 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2425[621]), "random", ref _mc2427[245])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2432, "y", ref _ic2425[622])) - (Truthy(GetC(f_2432, "in", ref _ic2425[623])) ? 100D : 140D))))));
}
InvokeC(notes_2339, "forEach", ref _mc2427[249], Fn((V _arrowThis2442, int _argc2435, V n_2441, V _a2438, V _a2439, V _a2440, V[] _rest2436) => {
MC[] _mc2446 = _mc;
IC[] _ic2444 = _ic;
double a_2443 = 0;
a_2443 = ((ts_2422 - ToNum(GetC(n_2441, "t0", ref _ic2444[624]))) / 1D);
if (Truthy(((((a_2443 < 0D) || (a_2443 > 1D)) ? V.True : V.False) is var _t2445 && Truthy(_t2445) ? _t2445 : hit_2421))) {
InvokeC(GetC(n_2441, "e", ref _ic2444[625]), "setAttribute", ref _mc2446[246], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2441, "e", ref _ic2444[626]), "setAttribute", ref _mc2446[247], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2443 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2441, "e", ref _ic2444[629]), "setAttribute", ref _mc2446[248], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2441, "x", ref _ic2444[627]), ((V)((8D * FdLibm.Sin((a_2443 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2441, "y", ref _ic2444[628])) - (40D * a_2443)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2342 = (splT_2342 - ToNum(dt_2420));
if ((!(Truthy(hit_2421)) && (splT_2342 <= 0D))) {
splT_2342 = (((tn_2423 > 0D) && SEqN(LV_2324, 2D)) ? 0.12 : 0.28);
Invoke(ctx_736, "burst", Add(GetC(GetIdx(pins_2330, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2425[630]), "random", ref _mc2427[250])) * ToNum(GetLen(pins_2330))))), "x", ref _ic2425[631]), ((V)((LtN(InvokeC(GV("Math", ref _ic2425[632]), "random", ref _mc2427[251]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1856 - 2D))), ((V)("drop")), ((V)((((tn_2423 > 0D) && SEqN(LV_2324, 2D)) ? 3D : 2D))), Lit(ref _sh[59], _ln[59], ((V)((((tn_2423 > 0D) && SEqN(LV_2324, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2336)) && Ge(t_2419, noticeAt_1883))) {
double d_2447 = 0;
s1_2336 = 1D;
d_2447 = ((ToNum(hitAt_1885) - ToNum(noticeAt_1883)) / 1000D);
if (SEqN(LV_2324, 0D)) {
Call(beep_850, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2447)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_850, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2324, 1D)) {
Call(beep_850, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2447)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_850, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_850, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_850, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2447)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2427[252], Fn((V _arrowThis2455, int _argc2448, V j_2454, V _a2451, V _a2452, V _a2453, V[] _rest2449) => {
Call(beep_850, V.Undef, ((V)((520D + (ToNum(j_2454) * 60D)))), ((V)((1150D + (ToNum(j_2454) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2454) * 0.11)))));
Call(beep_850, V.Undef, ((V)((560D + (ToNum(j_2454) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2454) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2424 = (Truthy(hit_2421) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2419) - ToNum(noticeAt_1883)) / (ToNum(hitAt_1885) - ToNum(noticeAt_1883))))), ((V)(0D)), ((V)(1D)))), 1.6));
Call(at_1891, V.Undef, shad_2327, ((V)(LX_1857)), ((V)((WY_1856 - 7D))), ((V)(((3D + (46D * fs_2424)) / 49D))), ((V)(((1D + (9D * fs_2424)) / 10D))));
InvokeC(shad_2327, "setAttribute", ref _mc2427[253], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2424)))));
InvokeC(friends_828, "forEach", ref _mc2427[260], Fn((V _arrowThis2464, int _argc2456, V fr_2462, V i_2463, V _a2460, V _a2461, V[] _rest2457) => {
MC[] _mc2479 = _mc;
IC[] _ic2468 = _ic;
V show_2465 = default;
V x_2466 = default;
double top_2467 = 0;
show_2465 = (((!(Truthy(hit_2421)) && (tn_2423 > 0.08)) && GtN(LV_2324, 0D)) ? V.True : V.False);
x_2466 = Add(Add(GetC(fr_2462, "x", ref _ic2468[633]), (GetC(fr_2462, "rdx", ref _ic2468[634]) is var _t2469 && Truthy(_t2469) ? _t2469 : ((V)(0D)))), (GetC(fr_2462, "rx", ref _ic2468[635]) is var _t2470 && Truthy(_t2470) ? _t2470 : ((V)(0D))));
top_2467 = (ToNum(GetC(fr_2462, "y", ref _ic2468[636])) - (Truthy(GetC(fr_2462, "in", ref _ic2468[637])) ? 112D : 150D));
if (Truthy(show_2465)) {
V a_2471 = default;
double sc_2472 = 0;
double jx_2473 = 0;
double P_2474 = 0;
double ph_2475 = 0;
double sx_2476 = 0;
double @out_2477 = 0;
a_2471 = Call(cl_18, V.Undef, ((V)(((tn_2423 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2472 = ((LtN(a_2471, 1D) ? (0.4 + (0.9 * H2478(ToNum(a_2471)))) : 1D) * (SEqN(LV_2324, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2422 * 30D))), i_2463))))) : 1D));
jx_2473 = (SEqN(LV_2324, 2D) ? (3D * FdLibm.Sin(((ts_2422 * 41D) + (ToNum(i_2463) * 2D)))) : 0D);
InvokeC(GetC(fr_2462, "mk", ref _ic2468[638]), "setAttribute", ref _mc2479[254], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2462, "mk", ref _ic2468[639]), "setAttribute", ref _mc2479[255], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2466, ((V)(jx_2473))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2467 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2422 * 6D))), i_2463)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2472)))).S(")").End())));
P_2474 = (SEqN(LV_2324, 2D) ? 0.42 : 0.9);
ph_2475 = (((ts_2422 + (ToNum(i_2463) * 0.31)) % P_2474) / P_2474);
sx_2476 = ((Truthy(GetC(fr_2462, "in", ref _ic2468[640])) ? 26D : 34D) * (NumTruthy((ToNum(i_2463) % 2D)) ? 1D : (-1D)));
@out_2477 = (SEqN(LV_2324, 2D) ? (26D * ph_2475) : (4D * ph_2475));
InvokeC(GetC(fr_2462, "sw", ref _ic2468[641]), "setAttribute", ref _mc2479[256], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2475 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2462, "sw", ref _ic2468[642]), "setAttribute", ref _mc2479[257], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2466, ((V)(sx_2476))), ((V)((Sign(sx_2476) * @out_2477)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2467 + 48D) + (SEqN(LV_2324, 2D) ? (((-10D) * FdLibm.Sin((ph_2475 * System.Math.PI))) + (18D * ph_2475)) : (16D * ph_2475))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2324, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2462, "mk", ref _ic2468[643]), "setAttribute", ref _mc2479[258], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2462, "sw", ref _ic2468[644]), "setAttribute", ref _mc2479[259], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2480, int _argc2481, V _a2483, V _a2484, V _a2485, V _a2486, V[] _rest2482) => {
MC[] _mc2498 = _mc;
if (_self2480.IsNullish) _self2480 = GlobalV;
committed_2337 = (true ? V.True : V.False);
InvokeC(friends_828, "forEach", ref _mc2498[262], Fn((V _arrowThis2494, int _argc2487, V fr_2493, V _a2490, V _a2491, V _a2492, V[] _rest2488) => {
MC[] _mc2497 = _mc;
IC[] _ic2495 = _ic;
if (!(Truthy(GetC(fr_2493, "in", ref _ic2495[645])))) {
OpSetC(fr_2493, "x", 0, (GetC(fr_2493, "rdx", ref _ic2495[646]) is var _t2496 && Truthy(_t2496) ? _t2496 : ((V)(0D))), ref _ic2495[647]);
}
SetC(fr_2493, "rdx", ((V)(0D)), ref _ic2495[648]);
InvokeC(GetC(fr_2493, "c", ref _ic2495[651]), "yaw", ref _mc2497[261], ((V)((Truthy(GetC(fr_2493, "in", ref _ic2495[650])) ? 0D : (LtN(GetC(fr_2493, "side", ref _ic2495[649]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2499, int _argc2500, V fr_2506, V i_2507, V t_2508, V dt_2509, V[] _rest2501) => {
MC[] _mc2540 = _mc;
IC[] _ic2530 = _ic;
V w_2510 = default;
double ts_2511 = 0;
double ph_2512 = 0;
V sd_2513 = default;
double tn_2514 = 0;
V nw_2515 = default;
V falling_2516 = default;
V meYn_2517 = default;
V lookX_2518 = default;
V lookY_2519 = default;
V up_2520 = default;
Tup bl_2521 = default;
V holds_2522 = default;
V catching_2523 = default;
V Ep_2524 = default;
V Er_2525 = default;
double dx_2526 = 0;
double dy_2527 = 0;
double rot_2528 = 0;
V E_2529 = default;
if (_self2499.IsNullish) _self2499 = GlobalV;
w_2510 = (LtN(k_1846, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2508) - (ToNum(hitAt_1885) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2508) - ToNum(hitAt_1885)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2510, 1D)) {
return V.Null;
}
ts_2511 = ((ToNum(t_2508) - ToNum(T0p_1882)) / 1000D);
ph_2512 = (ToNum(i_2507) * 1.7);
sd_2513 = GetC(fr_2506, "side", ref _ic2530[652]);
tn_2514 = ((ToNum(t_2508) - ToNum(noticeAt_1883)) / 1000D);
nw_2515 = Call(cl_18, V.Undef, ((V)((tn_2514 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2516 = (Ge(t_2508, fallAt_1884) ? V.True : V.False);
meYn_2517 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1856 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2508) - ToNum(fallAt_1884)) / (ToNum(hitAt_1885) - ToNum(fallAt_1884))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2518 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1887, V.Undef, t_2508)) - ToNum(GetC(fr_2506, "x", ref _ic2530[653]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1880 is var _t2531 && !Truthy(_t2531) ? _t2531 : (!(Truthy(falling_2516)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2519 = (Truthy(falling_2516) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2517) - (ToNum(GetC(fr_2506, "y", ref _ic2530[654])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2520 = (Truthy(BIG_1880) ? Call(UPL_1888, V.Undef, lookX_2518, lookY_2519) : V.Null);
bl_2521 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2334, "x", ref _ic2530[655])) - ToNum(GetC(fr_2506, "x", ref _ic2530[656]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2334, "y", ref _ic2530[657])) - (ToNum(GetC(fr_2506, "y", ref _ic2530[658])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2522 = ((SEqS(GetC(ball_2334, "st", ref _ic2530[659]), "held") && SEq(GetC(ball_2334, "by", ref _ic2530[660]), fr_2506)) ? V.True : V.False);
catching_2523 = (((SEqS(GetC(ball_2334, "st", ref _ic2530[661]), "fly") && SEq(GetC(ball_2334, "to", ref _ic2530[662]), fr_2506)) && ((ToNum(t_2508) - ToNum(GetC(ball_2334, "t0", ref _ic2530[663]))) > 480D)) ? V.True : V.False);
Ep_2524 = V.Undef;
Er_2525 = V.Undef;
dx_2526 = 0D;
dy_2527 = 0D;
rot_2528 = 0D;
if (Truthy(GetC(fr_2506, "in", ref _ic2530[664]))) {
Ep_2524 = Lit(ref _sh[60], _ln[60], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2511 * 9D) + ph_2512)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2511 * 9D) + ph_2512)))))), ((V)((5D * FdLibm.Sin(((ts_2511 * 5D) + ph_2512))))), ((V)((0.05 * FdLibm.Sin((ts_2511 * 9D))))), bl_2521.Get(0), bl_2521.Get(1));
} else {
V up_2532 = default;
double hp_2533 = 0;
up_2532 = (holds_2522 is var _t2534 && Truthy(_t2534) ? _t2534 : catching_2523);
hp_2533 = System.Math.Abs(FdLibm.Sin(((ts_2511 * 6D) + ph_2512)));
Ep_2524 = Lit(ref _sh[61], _ln[61], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2533))), ((V)(((-0.04) * hp_2533))), ((V)((Truthy(up_2532) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2511 * 5D) + ph_2512))))))), ((V)((Truthy(up_2532) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2511 * 5D) + ph_2512))))))), bl_2521.Get(0), bl_2521.Get(1));
}
if (SEqN(LV_2324, 0D)) {
Er_2525 = Lit(ref _sh[62], _ln[62], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2518, lookY_2519, ((V)((Truthy(GetC(fr_2506, "in", ref _ic2530[665])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2506, "in", ref _ic2530[666])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2511 * 7D) + ph_2512))))))), ((V)((Truthy(holds_2522) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2511 * 13D) + ph_2512))))))), ((V)((Truthy(holds_2522) ? 172D : (Truthy(GetC(fr_2506, "in", ref _ic2530[667])) ? (165D - (22D * FdLibm.Sin(((ts_2511 * 13D) + ph_2512)))) : 118D)))));
} else {
if (SEqN(LV_2324, 1D)) {
double tr_2535 = 0;
tr_2535 = FdLibm.Sin(((ts_2511 * 46D) + ph_2512));
Er_2525 = Lit(ref _sh[63], _ln[63], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2518, lookY_2519, ((V)((Truthy(GetC(fr_2506, "in", ref _ic2530[668])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2535))), ((V)(((Truthy(GetC(fr_2506, "in", ref _ic2530[669])) ? 0D : (7D * ToNum(sd_2513))) + (1.5 * tr_2535)))));
if (Truthy(up_2520)) {
Object_assign(Er_2525, up_2520);
OpSetC(Er_2525, "htilt", 0, ((V)((3.5 * tr_2535))), ref _ic2530[670]);
}
if (!(Truthy(GetC(fr_2506, "in", ref _ic2530[671])))) {
dx_2526 = ((ToNum(sd_2513) * 20D) * H2478(ToNum(Call(cl_18, V.Undef, ((V)((tn_2514 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2527 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2514 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2536 = 0;
double jp_2537 = 0;
V go_2538 = default;
fa_2536 = FdLibm.Sin(((ts_2511 * 24D) + ph_2512));
jp_2537 = System.Math.Abs(FdLibm.Sin(((ts_2511 * 10.5) + ph_2512)));
go_2538 = Call(cl_18, V.Undef, ((V)((tn_2514 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2525 = Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2518, ((V)((0.3 * FdLibm.Sin(((ts_2511 * 7D) + ph_2512)))))), lookY_2519, ((V)((Truthy(GetC(fr_2506, "in", ref _ic2530[672])) ? 1D : 0D))), ((V)((165D + (50D * fa_2536)))), ((V)((165D - (50D * fa_2536)))), ((V)(((Truthy(GetC(fr_2506, "in", ref _ic2530[673])) ? 14D : 24D) * jp_2537))), ((V)(((jp_2537 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2537))))), ((V)((9D * FdLibm.Sin(((ts_2511 * 17D) + ph_2512))))), ((V)((16D * fa_2536))), ((V)(((-16D) * fa_2536))));
if (Truthy(up_2520)) {
Object_assign(Er_2525, up_2520, Lit(ref _sh[65], _ln[65], Add(lookX_2518, ((V)((0.12 * FdLibm.Sin(((ts_2511 * 7D) + ph_2512)))))), Add(GetC(up_2520, "htilt", ref _ic2530[674]), ((V)((4D * FdLibm.Sin(((ts_2511 * 17D) + ph_2512))))))));
}
rot_2528 = ((6D * FdLibm.Sin(((ts_2511 * 12D) + ph_2512))) * ToNum(go_2538));
if (!(Truthy(GetC(fr_2506, "in", ref _ic2530[675])))) {
double yt_2539 = 0;
dx_2526 = (ToNum(sd_2513) * ((26D * H2478(ToNum(go_2538))) + ((22D * FdLibm.Sin(((ts_2511 * 6.5) + ph_2512))) * ToNum(go_2538))));
yt_2539 = (((tn_2514 > 0.1) && !(Truthy(committed_2337))) ? (((FdLibm.Cos(((ts_2511 * 6.5) + ph_2512)) * ToNum(sd_2513)) > 0D) ? 55D : (-55D)) : (LtN(sd_2513, 0D) ? 22D : (-22D)));
OpSetC(fr_2506, "yw", 0, ((V)(((yt_2539 - ToNum(GetC(fr_2506, "yw", ref _ic2530[676]))) * (1D - FdLibm.Exp(((-ToNum(dt_2509)) * 10D)))))), ref _ic2530[677]);
InvokeC(GetC(fr_2506, "c", ref _ic2530[679]), "yaw", ref _mc2540[263], GetC(fr_2506, "yw", ref _ic2530[678]));
}
}
}
E_2529 = ((tn_2514 < 0D) ? Ep_2524 : Call(Fn((V _arrowThis2547, int _argc2541, V _a2543, V _a2544, V _a2545, V _a2546, V[] _rest2542) => {
V M_2548 = default;
M_2548 = NewObj(0).V;
{
foreach (V _k2549 in ForInKeys(Ep_2524)) {
V kk_2550 = default;
kk_2550 = _k2549;
SetK(M_2548, kk_2550, ((V)((ToNum(GetK(Ep_2524, kk_2550)) * (1D - ToNum(nw_2515))))));
}
}
{
foreach (V _k2551 in ForInKeys(Er_2525)) {
V kk_2552 = default;
kk_2552 = _k2551;
SetK(M_2548, kk_2552, Add((GetK(M_2548, kk_2552) is var _t2553 && Truthy(_t2553) ? _t2553 : ((V)(0D))), ((V)((ToNum(GetK(Er_2525, kk_2552)) * ToNum(nw_2515))))));
}
}
return M_2548;
return default;
}, 0, "", true), V.Undef));
dx_2526 = (dx_2526 * ToNum(nw_2515));
dy_2527 = (dy_2527 * ToNum(nw_2515));
rot_2528 = (rot_2528 * ToNum(nw_2515));
if (!(Truthy(committed_2337))) {
SetC(fr_2506, "rdx", ((V)(dx_2526)), ref _ic2530[680]);
} else {
dx_2526 = 0D;
}
return Lit(ref _sh[66], _ln[66], E_2529, ((V)(dx_2526)), ((V)(dy_2527)), ((V)(rot_2528)), w_2510);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1984 = Fn((V _self2554, int _argc2555, V _a2557, V _a2558, V _a2559, V _a2560, V[] _rest2556) => {
MC[] _mc2669 = _mc;
IC[] _ic2668 = _ic;
V stg_2561 = default;
V hudEl_2562 = default;
V LS_2563 = default;
V FL_2564 = default;
V FS_2565 = default;
V LAUNCH_2566 = default;
V pinL_2567 = default;
V pinR_2568 = default;
Tup A_2569 = default;
V bubbles_2570 = default;
V bubble_2571 = default;
V fly_2572 = default;
V run_2573 = default;
if (_self2554.IsNullish) _self2554 = GlobalV;
bubble_2571 = Fn((V _self2574, int _argc2575, V x_2581, V y_2582, V txt_2583, V _a2580, V[] _rest2576) => {
MC[] _mc2588 = _mc;
IC[] _ic2587 = _ic;
V g_2584 = default;
double w_2585 = 0;
V b_2586 = default;
if (_self2574.IsNullish) _self2574 = GlobalV;
g_2584 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[67], _ln[67], ((V)(0D))), FS_2565);
w_2585 = (26D + (14D * ToNum(GetLen(txt_2583))));
SetC(g_2584, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2585) / 2D)).S("\" y=\"-46\" width=\"").N(w_2585).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2583).S("</text>").End())), ref _ic2587[681]);
b_2586 = Lit(ref _sh[68], _ln[68], g_2584, x_2581, y_2582, tNow_827);
PushC(bubbles_2570, ref _mc2588[264], b_2586);
Call(beep_850, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2570)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2570)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2586;
return default;
}, 3, "bubble", false);
fly_2572 = Fn((V _self2589, int _argc2590, V a_2596, V t_2597, V _a2594, V _a2595, V[] _rest2591) => {
MC[] _mc2608 = _mc;
IC[] _ic2607 = _ic;
double w_2598 = 0;
V c_2599 = default;
double EN_2600 = 0;
V kick_2601 = default;
V x_2602 = default;
V y_2603 = default;
V s_2604 = default;
double r_2605 = 0;
V E_2606 = default;
if (_self2589.IsNullish) _self2589 = GlobalV;
w_2598 = (((ToNum(t_2597) - ToNum(hitAt_1885)) / 1000D) - HSTOP_1899);
c_2599 = GetC(a_2596, "c", ref _ic2607[682]);
if ((w_2598 < U0_1934)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2596, "on", ref _ic2607[683])))) {
SetC(a_2596, "on", ((V)(1D)), ref _ic2607[684]);
InvokeC(FL_2564, "appendChild", ref _mc2608[265], GetC(c_2599, "host", ref _ic2607[685]));
InvokeC(c_2599, "hide", ref _mc2608[266], (false ? V.True : V.False));
InvokeC(c_2599, "yaw", ref _mc2608[267], ((V)(0D)));
InvokeC(c_2599, "depth", ref _mc2608[268], ((V)((LtN(GetC(a_2596, "sd", ref _ic2607[686]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1873, GetC(GetC(a_2596, "fr", ref _ic2607[687]), "ri", ref _ic2607[688])), "setAttribute", ref _mc2608[269], ((V)("opacity")), ((V)(0D)));
}
EN_2600 = (CD_1941 + 0.3);
kick_2601 = Lit(ref _sh[69], _ln[69], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2598 * 19D))), GetC(a_2596, "sd", ref _ic2607[689])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2598 * 19D))), GetC(a_2596, "sd", ref _ic2607[690])))))))));
x_2602 = V.Undef;
y_2603 = V.Undef;
s_2604 = V.Undef;
r_2605 = 0D;
E_2606 = V.Undef;
if ((w_2598 < F0_1935)) {
double p_2609 = 0;
double e_2610 = 0;
p_2609 = ((w_2598 - U0_1934) / (F0_1935 - U0_1934));
e_2610 = (1D - Pow((1D - p_2609), 1.6));
x_2602 = Add(GetC(a_2596, "x0", ref _ic2607[691]), ((V)(((ToNum(GetC(a_2596, "sd", ref _ic2607[692])) * 50D) * p_2609))));
y_2603 = Call(lerp_19, V.Undef, GetC(a_2596, "y0", ref _ic2607[693]), ((V)((-300D))), ((V)(e_2610)));
s_2604 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2609)));
r_2605 = ((ToNum(GetC(a_2596, "sd", ref _ic2607[694])) * 10D) * FdLibm.Sin((p_2609 * System.Math.PI)));
E_2606 = Object_assign(Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2598 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2598 * 16D))))))), kick_2601);
} else {
if ((w_2598 < F1_1936)) {
double p_2611 = 0;
p_2611 = ((w_2598 - F0_1935) / (F1_1936 - F0_1935));
x_2602 = Call(lerp_19, V.Undef, Add(GetC(a_2596, "x0", ref _ic2607[695]), ((V)((ToNum(GetC(a_2596, "sd", ref _ic2607[696])) * 50D)))), Add(GetC(a_2596, "xE", ref _ic2607[697]), ((V)((ToNum(GetC(a_2596, "sd", ref _ic2607[698])) * 10D)))), ((V)(p_2611)));
y_2603 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_740, ((V)(20D))), ((V)(Pow(p_2611, 1.25))));
s_2604 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2611, 1.4))));
r_2605 = (((-ToNum(GetC(a_2596, "sd", ref _ic2607[699]))) * 6D) * p_2611);
E_2606 = Object_assign(Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2601);
} else {
if ((w_2598 < CH_1940)) {
double d_2612 = 0;
double im_2613 = 0;
d_2612 = (w_2598 - F1_1936);
im_2613 = (FdLibm.Exp(((-d_2612) * 12D)) * FdLibm.Cos((d_2612 * 38D)));
x_2602 = Add(GetC(a_2596, "xE", ref _ic2607[700]), ((V)((ToNum(GetC(a_2596, "sd", ref _ic2607[701])) * 10D))));
y_2603 = Add(Add(H_740, ((V)(20D))), ((V)((10D * d_2612))));
s_2604 = ((V)((430D + (14D * im_2613))));
r_2605 = ((-ToNum(GetC(a_2596, "sd", ref _ic2607[702]))) * 6D);
E_2606 = Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)((0.26 + (0.12 * im_2613)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2598 < (CD_1941 + 0.1))) {
double p_2614 = 0;
p_2614 = ((w_2598 - CH_1940) / (CD_1941 - CH_1940));
x_2602 = Add(GetC(a_2596, "xE", ref _ic2607[703]), ((V)((ToNum(GetC(a_2596, "sd", ref _ic2607[704])) * 10D))));
y_2603 = Add(Add(H_740, ((V)(24D))), ((V)((ToNum(Add(H_740, ((V)(480D)))) * Pow(p_2614, 1.8)))));
s_2604 = ((V)(430D));
r_2605 = (ToNum(GetC(a_2596, "sd", ref _ic2607[705])) * ((-6D) + (14D * p_2614)));
E_2606 = Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)((0.24 - (0.1 * p_2614)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2614)))), ((V)((100D + (40D * p_2614)))));
} else {
if ((w_2598 < EN_2600)) {
InvokeC(c_2599, "hide", ref _mc2608[270], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2615 = 0;
V b_2616 = default;
V yE_2617 = default;
e_2615 = (w_2598 - EN_2600);
b_2616 = Call(cl_18, V.Undef, ((V)((e_2615 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2617 = Add(H_740, ((V)(46D)));
InvokeC(c_2599, "hide", ref _mc2608[271], (false ? V.True : V.False));
x_2602 = GetC(a_2596, "xE", ref _ic2607[706]);
s_2604 = ((V)(236D));
if (LtN(b_2616, 1D)) {
y_2603 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_740, ((V)(300D))), yE_2617, ((V)((1D - Pow((1D - ToNum(b_2616)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2616) * System.Math.PI))))));
E_2606 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2616))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2618 = 0;
double hp_2619 = 0;
h_2618 = (e_2615 - 0.42);
hp_2619 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2618 * 7D))), GetC(a_2596, "sd", ref _ic2607[707])))));
y_2603 = ((V)((ToNum(yE_2617) - (16D * hp_2619))));
E_2606 = Lit(ref _sh[75], _ln[75], ((V)(Max(0D, (1D - (h_2618 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2619 < 0.2) ? 0.1 : ((-0.06) * hp_2619)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2618 * 12D))), GetC(a_2596, "sd", ref _ic2607[708])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2618 * 12D))), GetC(a_2596, "sd", ref _ic2607[709])))))))));
}
if ((!(Truthy(GetC(a_2596, "b", ref _ic2607[710]))) && Ge(((V)(e_2615)), GetC(a_2596, "sayAt", ref _ic2607[711])))) {
SetC(a_2596, "b", Call(bubble_2571, V.Undef, x_2602, ((V)(((ToNum(yE_2617) - (236D * 0.93)) - 8D))), GetC(a_2596, "say", ref _ic2607[712])), ref _ic2607[713]);
}
}
}
}
}
}
InvokeC(c_2599, "pose", ref _mc2608[272], E_2606);
InvokeC(c_2599, "rot", ref _mc2608[273], ((V)(r_2605)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2599, "set", ref _mc2608[274], x_2602, y_2603, s_2604);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2573 = Fn((V _self2620, int _argc2621, V fr_2627, V t_2628, V _a2625, V _a2626, V[] _rest2622) => {
MC[] _mc2647 = _mc;
IC[] _ic2646 = _ic;
double n_2629 = 0;
double w_2630 = 0;
V c_2631 = default;
V sd_2632 = default;
V i_2633 = default;
V X0_2634 = default;
V OUT_2635 = default;
double R1_2636 = 0;
double R2_2637 = 0;
double B0_2638 = 0;
double B1_2639 = 0;
double Y0_2640 = 0;
V legs_2641 = default;
V x_2642 = default;
V y_2643 = default;
V E_2644 = default;
V yaw_2645 = default;
if (_self2620.IsNullish) _self2620 = GlobalV;
n_2629 = ((ToNum(t_2628) - ToNum(noticeAt_1883)) / 1000D);
w_2630 = (((ToNum(t_2628) - ToNum(hitAt_1885)) / 1000D) - HSTOP_1899);
c_2631 = GetC(fr_2627, "c", ref _ic2646[714]);
sd_2632 = GetC(fr_2627, "side", ref _ic2646[715]);
i_2633 = InvokeC(friends_828, "indexOf", ref _mc2647[275], fr_2627);
if ((n_2629 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2627, "wetOn", ((V)(0D)), ref _ic2646[716]);
if ((!(Truthy(GetC(fr_2627, "yelp", ref _ic2646[717]))) && (n_2629 > 0.05))) {
SetC(fr_2627, "yelp", ((V)(1D)), ref _ic2646[718]);
Call(beep_850, V.Undef, ((V)((880D + (140D * ToNum(i_2633))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2633)))), ((V)("pop")));
}
if (SEq(GetC(fr_2627, "hx", ref _ic2646[719]), V.Undef)) {
SetC(fr_2627, "hx", Add(GetC(fr_2627, "x", ref _ic2646[720]), (GetC(fr_2627, "rdx", ref _ic2646[721]) is var _t2648 && Truthy(_t2648) ? _t2648 : ((V)(0D)))), ref _ic2646[722]);
}
X0_2634 = GetC(fr_2627, "hx", ref _ic2646[723]);
OUT_2635 = (LtN(sd_2632, 0D) ? ((V)((-90D))) : Add(W_739, ((V)(90D))));
R1_2636 = 0.5;
R2_2637 = 1.3;
B0_2638 = (CD_1941 + 0.15);
B1_2639 = (B0_2638 + 0.9);
Y0_2640 = (LtN(sd_2632, 0D) ? 22D : (-22D));
legs_2641 = Fn((V _arrowThis2657, int _argc2649, V q_2655, V f_2656, V _a2653, V _a2654, V[] _rest2650) => {
return Lit(ref _sh[76], _ln[76], ((V)((7D * FdLibm.Sin((ToNum(q_2655) * ToNum(f_2656)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2655) * ToNum(f_2656)))))));
}, 2, "", true);
x_2642 = X0_2634;
y_2643 = GetC(fr_2627, "y", ref _ic2646[724]);
E_2644 = V.Undef;
yaw_2645 = V.Undef;
if ((Ge(t_2628, hitAt_1885) && (w_2630 >= B0_2638))) {
InvokeC(c_2631, "hide", ref _mc2647[276], (false ? V.True : V.False));
if ((w_2630 < B1_2639)) {
double a_2658 = 0;
double q_2659 = 0;
a_2658 = ((w_2630 - B0_2638) / (B1_2639 - B0_2638));
q_2659 = (w_2630 - B0_2638);
x_2642 = Call(lerp_19, V.Undef, OUT_2635, X0_2634, ((V)((1D - Pow((1D - a_2658), 2D)))));
y_2643 = ((V)((ToNum(GetC(fr_2627, "y", ref _ic2646[725])) - (8D * System.Math.Abs(FdLibm.Sin((q_2659 * 14D)))))));
yaw_2645 = ((V)(((-ToNum(sd_2632)) * 60D)));
E_2644 = Object_assign(Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2632)) * 8D)))), Call(legs_2641, V.Undef, ((V)(q_2659)), ((V)(28D))));
} else {
double q_2660 = 0;
q_2660 = (w_2630 - B1_2639);
yaw_2645 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2632)) * 60D))), ((V)(Y0_2640)), Call(cl_18, V.Undef, ((V)((q_2660 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2644 = NewObj(0).V;
Call(laugh_1979, V.Undef, fr_2627, ((V)(q_2660)), E_2644, i_2633);
if (!(Truthy(GetC(fr_2627, "said", ref _ic2646[726])))) {
SetC(fr_2627, "said", ((V)(1D)), ref _ic2646[727]);
Call(bubble_2571, V.Undef, X0_2634, ((V)((ToNum(GetC(fr_2627, "y", ref _ic2646[728])) - 150D))), ((V)((Truthy(i_2633) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2629 < R1_2636)) {
double a_2661 = 0;
V j_2662 = default;
a_2661 = (n_2629 / R1_2636);
j_2662 = Call(cl_18, V.Undef, ((V)((a_2661 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2643 = ((V)((ToNum(GetC(fr_2627, "y", ref _ic2646[729])) - (34D * FdLibm.Sin((ToNum(j_2662) * System.Math.PI))))));
yaw_2645 = Call(lerp_19, V.Undef, ((V)(Y0_2640)), ((V)((ToNum(sd_2632) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2661 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2644 = Object_assign(Lit(ref _sh[78], _ln[78], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2662, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1888, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2629 < R2_2637)) {
double a_2663 = 0;
double q_2664 = 0;
a_2663 = ((n_2629 - R1_2636) / (R2_2637 - R1_2636));
q_2664 = (n_2629 - R1_2636);
x_2642 = Call(lerp_19, V.Undef, X0_2634, OUT_2635, ((V)(((a_2663 * a_2663) * (1.4 - (0.4 * a_2663))))));
y_2643 = ((V)((ToNum(GetC(fr_2627, "y", ref _ic2646[730])) - (9D * System.Math.Abs(FdLibm.Sin((q_2664 * 16D)))))));
yaw_2645 = ((V)((ToNum(sd_2632) * 70D)));
E_2644 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2664 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2664 * 32D)))))), ((V)((ToNum(sd_2632) * 12D))), ((V)(((-ToNum(sd_2632)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2641, V.Undef, ((V)(q_2664)), ((V)(32D))));
} else {
InvokeC(c_2631, "hide", ref _mc2647[277], (true ? V.True : V.False));
if (Truthy(GetC(c_2631, "I", ref _ic2646[731]))) {
SetC(GetC(c_2631, "I", ref _ic2646[732]), "sqHold", (true ? V.True : V.False), ref _ic2646[733]);
}
SetC(fr_2627, "rx", ((V)(((ToNum(OUT_2635) - ToNum(GetC(fr_2627, "x", ref _ic2646[734]))) - ToNum((GetC(fr_2627, "rdx", ref _ic2646[735]) is var _t2665 && Truthy(_t2665) ? _t2665 : ((V)(0D))))))), ref _ic2646[736]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2631, "I", ref _ic2646[737]) is var _t2666 && !Truthy(_t2666) ? _t2666 : GetC(GetC(c_2631, "I", ref _ic2646[738]), "sqHold", ref _ic2646[739])))) {
SetC(GetC(c_2631, "I", ref _ic2646[740]), "sqHold", (false ? V.True : V.False), ref _ic2646[741]);
}
InvokeC(c_2631, "yaw", ref _mc2647[278], yaw_2645);
InvokeC(c_2631, "pose", ref _mc2647[279], E_2644);
InvokeC(c_2631, "rot", ref _mc2647[280], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2631, "set", ref _mc2647[281], x_2642, y_2643, GetC(fr_2627, "size", ref _ic2646[742]));
SetC(fr_2627, "dx", ((V)((ToNum(x_2642) - ToNum(GetC(fr_2627, "x", ref _ic2646[743]))))), ref _ic2646[744]);
SetC(fr_2627, "rx", ((V)(((ToNum(x_2642) - ToNum(GetC(fr_2627, "x", ref _ic2646[745]))) - ToNum((GetC(fr_2627, "rdx", ref _ic2646[746]) is var _t2667 && Truthy(_t2667) ? _t2667 : ((V)(0D))))))), ref _ic2646[747]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2561 = GetC(GetC(ctx_736, "crl", ref _ic2668[748]), "parentNode", ref _ic2668[749]);
hudEl_2562 = InvokeC(stg_2561, "querySelector", ref _mc2669[282], ((V)(".yg-hud")));
LS_2563 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2564 = InvokeC(GV("document", ref _ic2668[750]), "createElement", ref _mc2669[283], ((V)("div")));
SetC(FL_2564, "className", ((V)("yg-layer yg-crl")), ref _ic2668[751]);
SetC(GetC(FL_2564, "style", ref _ic2668[752]), "cssText", LS_2563, ref _ic2668[753]);
InvokeC(stg_2561, "insertBefore", ref _mc2669[284], FL_2564, hudEl_2562);
FS_2565 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_739).S(" ").V(H_740).End())), ((V)("none")), LS_2563));
InvokeC(stg_2561, "insertBefore", ref _mc2669[285], FS_2565, hudEl_2562);
LAUNCH_2566 = ((vr_1878 >= 100D) ? V.True : V.False);
pinL_2567 = InvokeC(friends_828, "find", ref _mc2669[286], Fn((V _arrowThis2677, int _argc2670, V f_2676, V _a2673, V _a2674, V _a2675, V[] _rest2671) => {
IC[] _ic2678 = _ic;
return (GetC(f_2676, "in", ref _ic2678[754]) is var _t2679 && !Truthy(_t2679) ? _t2679 : (LtN(GetC(f_2676, "side", ref _ic2678[755]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2568 = InvokeC(friends_828, "find", ref _mc2669[287], Fn((V _arrowThis2687, int _argc2680, V f_2686, V _a2683, V _a2684, V _a2685, V[] _rest2681) => {
IC[] _ic2688 = _ic;
return (GetC(f_2686, "in", ref _ic2688[756]) is var _t2689 && !Truthy(_t2689) ? _t2689 : (GtN(GetC(f_2686, "side", ref _ic2688[757]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2569 = new Tup(Lit(ref _sh[81], _ln[81], GetC(pinL_2567, "c", ref _ic2668[758]), pinL_2567, GetC(pinL_2567, "x", ref _ic2668[759]), GetC(pinL_2567, "y", ref _ic2668[760]), ((V)((ToNum(W_739) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[82], _ln[82], GetC(pinR_2568, "c", ref _ic2668[761]), pinR_2568, GetC(pinR_2568, "x", ref _ic2668[762]), GetC(pinR_2568, "y", ref _ic2668[763]), ((V)((ToNum(W_739) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2570 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2698, int _argc2690, V fr_2696, V t_2697, V _a2694, V _a2695, V[] _rest2691) => {
IC[] _ic2699 = _ic;
return (LAUNCH_2566 is var _t2700 && !Truthy(_t2700) ? _t2700 : (SEq(fr_2696, pinL_2567) ? Call(fly_2572, V.Undef, A_2569.Get(0), t_2697) : (SEq(fr_2696, pinR_2568) ? Call(fly_2572, V.Undef, A_2569.Get(1), t_2697) : (!(Truthy(GetC(fr_2696, "in", ref _ic2699[764]))) ? Call(run_2573, V.Undef, fr_2696, t_2697) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2701, int _argc2702, V _a2704, V _a2705, V _a2706, V _a2707, V[] _rest2703) => {
IC[] _ic2708 = _ic;
if (_self2701.IsNullish) _self2701 = GlobalV;
if (Truthy(LAUNCH_2566)) {
SetC(pinL_2567, "knock", ((V)(0D)), ref _ic2708[765]);
SetC(pinR_2568, "knock", ((V)(0D)), ref _ic2708[766]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2718, int _argc2709, V x_2715, V y_2716, V txt_2717, V _a2714, V[] _rest2710) => {
return Call(bubble_2571, V.Undef, x_2715, y_2716, txt_2717);
}, 3, "say", true)).Put("frame", Fn((V _self2719, int _argc2720, V t_2726, V dt_2727, V _a2724, V _a2725, V[] _rest2721) => {
MC[] _mc2743 = _mc;
IC[] _ic2728 = _ic;
if (_self2719.IsNullish) _self2719 = GlobalV;
SetC(GetC(FL_2564, "style", ref _ic2728[772]), "transform", SetC(GetC(FS_2565, "style", ref _ic2728[770]), "transform", GetC(GetC(GetC(ctx_736, "crl", ref _ic2728[767]), "style", ref _ic2728[768]), "transform", ref _ic2728[769]), ref _ic2728[771]), ref _ic2728[773]);
InvokeC(bubbles_2570, "forEach", ref _mc2743[290], Fn((V _arrowThis2737, int _argc2729, V b_2735, V j_2736, V _a2733, V _a2734, V[] _rest2730) => {
MC[] _mc2742 = _mc;
IC[] _ic2741 = _ic;
double a_2738 = 0;
V p_2739 = default;
double sc_2740 = 0;
a_2738 = ((ToNum(t_2726) - ToNum(GetC(b_2735, "t0", ref _ic2741[774]))) / 1000D);
p_2739 = Call(cl_18, V.Undef, ((V)((a_2738 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2740 = (LtN(p_2739, 1D) ? ((0.3 + (0.7 * ToNum(p_2739))) + (0.25 * FdLibm.Sin((ToNum(p_2739) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2735, "g", ref _ic2741[775]), "setAttribute", ref _mc2742[288], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2738 / 0.08))))));
InvokeC(GetC(b_2735, "g", ref _ic2741[778]), "setAttribute", ref _mc2742[289], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2735, "x", ref _ic2741[776]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2735, "y", ref _ic2741[777])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2738 * 4D))), j_2736))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2740)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1985 = Fn((V _self2744, int _argc2745, V t_2751, V _a2748, V _a2749, V _a2750, V[] _rest2746) => {
MC[] _mc2752 = _mc;
IC[] _ic2753 = _ic;
if (_self2744.IsNullish) _self2744 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2752[291]);
if (GtN(k_1846, 0.5)) {
Call(GV("setTimeout", ref _ic2753[781]), V.Undef, GetC(SFX_21, "splash", ref _ic2753[780]), ((V)(120D)));
}
if (GtN(k_1846, 0.85)) {
Call(GV("setTimeout", ref _ic2753[784]), V.Undef, GetC(SFX_21, "splash", ref _ic2753[783]), ((V)(260D)));
}
SetC(st_833, "shake", ((V)((3D + (26D * ToNum(k_1846))))), ref _ic2753[785]);
Invoke(ctx_736, "burst", ((V)(LX_1857)), ((V)((WY_1856 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1846)))))), Lit(ref _sh[83], _ln[83], ((V)((200D + (520D * ToNum(k_1846))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1846))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1846)))))));
Invoke(ctx_736, "burst", ((V)(LX_1857)), ((V)(WY_1856)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1846)))))), Lit(ref _sh[84], _ln[84], ((V)((100D + (150D * ToNum(k_1846))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_828, "forEach", ref _mc2752[294], Fn((V _arrowThis2762, int _argc2754, V fr_2760, V i_2761, V _a2758, V _a2759, V[] _rest2755) => {
IC[] _ic2767 = _ic;
double tx_2763 = 0;
double ty_2764 = 0;
V reach_2765 = default;
double T_2766 = 0;
tx_2763 = (ToNum(GetC(fr_2760, "x", ref _ic2767[786])) - LX_1857);
ty_2764 = ((ToNum(GetC(fr_2760, "y", ref _ic2767[787])) - 60D) - WY_1856);
reach_2765 = (Truthy(GetC(fr_2760, "in", ref _ic2767[788])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1846) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2766 = (0.42 + (System.Math.Abs(tx_2763) / 1400D));
if ((GtN(reach_2765, 0D) && (CV_1904 < 1D))) {
{
double j_2768 = 0;
double n_2769 = 0;
j_2768 = 0D;
n_2769 = Round((5D + (16D * ToNum(reach_2765))));
while (true) {
if (!((j_2768 < n_2769))) break;
double Tj_2771 = 0;
double ex_2772 = 0;
double ey_2773 = 0;
double vx_2774 = 0;
double vy_2775 = 0;
Tj_2771 = (T_2766 * (0.92 + (ToNum(Call(Rq_1910, V.Undef)) * 0.16)));
ex_2772 = (tx_2763 + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 50D));
ey_2773 = (ty_2764 + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 50D));
vx_2774 = (ex_2772 / Tj_2771);
vy_2775 = ((ey_2773 - (((0.5 * 900D) * Tj_2771) * Tj_2771)) / Tj_2771);
Call(spawn_1920, V.Undef, ((V)((LX_1857 + (Sign(tx_2763) * 14D)))), ((V)((WY_1856 - 8D))), ((V)(vx_2774)), ((V)(vy_2775)), ((V)((3D + (ToNum(Call(Rq_1910, V.Undef)) * (2D + (4D * ToNum(k_1846))))))), ((V)(((WY_1856 + ey_2773) + 4D))), ((V)(1D)));
j_2768++;
}
}
}
SetC(fr_2760, "hitAt", Add(Add(t_2751, ((V)((HSTOP_1899 * 1000D)))), ((V)((Truthy(GetC(fr_2760, "in", ref _ic2767[789])) ? 120D : ((CV_1904 >= 1D) ? ((CR1_1938 - 0.06) * 1000D) : (T_2766 * 1000D)))))), ref _ic2767[790]);
SetC(fr_2760, "knock", ((Truthy(GetC(fr_2760, "in", ref _ic2767[791])) ? GeN(k_1846, 0.5) : GeN(k_1846, 0.7)) ? V.True : V.False), ref _ic2767[792]);
SetC(fr_2760, "wetOn", (GetC(fr_2760, "in", ref _ic2767[793]) is var _t2776 && Truthy(_t2776) ? _t2776 : (GeN(k_1846, 0.3) ? V.True : V.False)), ref _ic2767[794]);
Call(GV("setTimeout", ref _ic2767[803]), V.Undef, Fn((V _arrowThis2794, int _argc2788, V _a2790, V _a2791, V _a2792, V _a2793, V[] _rest2789) => {
MC[] _mc2798 = _mc;
IC[] _ic2795 = _ic;
if (Truthy(((GetC(fr_2760, "wetOn", ref _ic2795[799]) is var _t2796 && !Truthy(_t2796) ? _t2796 : GetC(fr_2760, "knock", ref _ic2795[800])) is var _t2797 && !Truthy(_t2797) ? _t2797 : (!(Truthy(GetC(fr_2760, "in", ref _ic2795[801]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2798[293]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2760, "hitAt", ref _ic2767[802])) - ToNum(t_2751))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2753[804]), V.Undef, Fn((V _arrowThis2813, int _argc2807, V _a2809, V _a2810, V _a2811, V _a2812, V[] _rest2808) => {
MC[] _mc2814 = _mc;
Invoke(ctx_736, "toast", tr_1848.Get(1), ((V)((ToNum(W_739) / 2D))), ((V)(70D)), tr_1848.Get(2), (true ? V.True : V.False));
Invoke(ctx_736, "add", ((V)(pts_1849)), ((V)((ToNum(W_739) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1849).End())), tr_1848.Get(2));
if (GtN(k_1846, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2814[296]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1846 = SetC(st_833, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "lipV", ref _ic2815[805])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2815[806]);
v_1847 = GetC(st_833, "lipV", ref _ic2815[807]);
tr_1848 = CallT(tierOf_64, V.Undef, v_1847);
pts_1849 = (Round(ToNum(v_1847)) * 10D);
PX_1850 = 390D;
PY_1851 = 244D;
RX_1852 = 186D;
RY_1853 = 44D;
TB_1854 = 19D;
IR_1855 = 24D;
WY_1856 = (PY_1851 + 9D);
LX_1857 = 370D;
ell_1858 = Fn((V _arrowThis2827, int _argc2816, V cx_2822, V cy_2823, V rx_2824, V ry_2825, V[] _rest2817) => {
V a_2826 = default;
a_2826 = (_argc2816 > 4 ? _rest2817[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2822)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2823)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2824)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2825)).S("\" ").V(a_2826).S("/>").End()));
}, 5, "", true);
b_1859 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1859.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2842[297], Fn((V _arrowThis2841, int _argc2828, V _a2830, V _a2831, V _a2832, V _a2833, V[] _rest2829) => {
V x_2836 = default;
V y_2838 = default;
V s_2840 = default;
{ V _t2834 = ListOf(_a2830);
{ V _t2835 = GetIdx(_t2834, 0D);
x_2836 = _t2835; }
{ V _t2837 = GetIdx(_t2834, 1D);
y_2838 = _t2837; }
{ V _t2839 = GetIdx(_t2834, 2D);
s_2840 = _t2839; }
}
b_1859.S("<g transform=\"translate(").V(x_2836).S(" ").V(y_2838).S(") scale(").V(s_2840).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2842[298], Fn((V _arrowThis2854, int _argc2843, V _a2845, V _a2846, V _a2847, V _a2848, V[] _rest2844) => {
V x_2851 = default;
V s_2853 = default;
{ V _t2849 = ListOf(_a2845);
{ V _t2850 = GetIdx(_t2849, 0D);
x_2851 = _t2850; }
{ V _t2852 = GetIdx(_t2849, 1D);
s_2853 = _t2852; }
}
b_1859.S("<g transform=\"translate(").V(x_2851).S(" 196) scale(").V(s_2853).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1859.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2855 = 0;
x_2855 = (-10D);
while (true) {
if (!(Lt(((V)(x_2855)), Add(W_739, ((V)(20D)))))) break;
b_1859.S("<path d=\"M").N(x_2855).S(" 210V164L").N((x_2855 + 7D)).S(" 156L").N((x_2855 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2855 = (x_2855 + 20D);
}
}
b_1859.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").N((ToNum(H_740) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2857 = 0;
i_2857 = 0D;
while (true) {
if (!((i_2857 < 9D))) break;
b_1859.S("<path d=\"M").N(((i_2857 * 100D) - 60D)).S(" ").V(Add(H_740, ((V)(10D)))).S("L").N(((i_2857 * 100D) + 10D)).S(" 206H").N(((i_2857 * 100D) + 50D)).S("L").N(((i_2857 * 100D) - 10D)).S(" ").V(Add(H_740, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2857++;
}
}
R_1860 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2859 = 0;
i_2859 = 0D;
while (true) {
if (!((i_2859 < 70D))) break;
double x_2861 = 0;
double y_2862 = 0;
double q_2863 = 0;
x_2861 = (ToNum(Call(R_1860, V.Undef)) * ToNum(W_739));
y_2862 = (212D + (ToNum(Call(R_1860, V.Undef)) * (ToNum(H_740) - 212D)));
q_2863 = (0.7 + ((y_2862 - 206D) / 150D));
b_1859.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2861 - (3D * q_2863)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2862)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2863))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2863))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2863))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2863))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2863))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2863))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2863))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2863))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2859++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2842[299], Fn((V _arrowThis2876, int _argc2864, V _a2866, V i_2870, V _a2868, V _a2869, V[] _rest2865) => {
V x_2873 = default;
V y_2875 = default;
{ V _t2871 = ListOf(_a2866);
{ V _t2872 = GetIdx(_t2871, 0D);
x_2873 = _t2872; }
{ V _t2874 = GetIdx(_t2871, 1D);
y_2875 = _t2874; }
}
{
double j_2877 = 0;
j_2877 = 0D;
while (true) {
if (!((j_2877 < 6D))) break;
double fx_2879 = 0;
double fy_2880 = 0;
fx_2879 = (ToNum(Add(x_2873, ((V)((j_2877 * 9D))))) - 22D);
fy_2880 = ((ToNum(y_2875) - 6D) - ((j_2877 % 2D) * 5D));
b_1859.S("<path d=\"M").N(fx_2879).S(" ").V(Add(y_2875, ((V)(2D)))).S("V").N(fy_2880).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2879).S("\" cy=\"").N(fy_2880).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2870, ((V)(j_2877)))) % 5D))).S("\"/>");
j_2877++;
}
}
return default;
}, 2, "", true));
b_1859.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1859.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1859.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1859.S("<g id=\"ygpFlood\"></g>");
b_1859.V(Call(ell_1858, V.Undef, ((V)((PX_1850 + 6D))), ((V)(((PY_1851 + (3D * TB_1854)) + 6D))), ((V)((RX_1852 + 18D))), ((V)((RY_1853 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1859.S("<path d=\"M").N((PX_1850 - RX_1852)).S(" ").N(PY_1851).S("A").N(RX_1852).S(" ").N(RY_1853).S(" 0 1 1 ").N((PX_1850 + RX_1852)).S(" ").N(PY_1851).S("A").N(RX_1852).S(" ").N(RY_1853).S(" 0 1 1 ").N((PX_1850 - RX_1852)).S(" ").N(PY_1851).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1858, V.Undef, ((V)(PX_1850)), ((V)((PY_1851 - 3D))), ((V)((RX_1852 - 9D))), ((V)((RY_1853 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1859.V(Call(ell_1858, V.Undef, ((V)(PX_1850)), ((V)((PY_1851 + 2D))), ((V)((RX_1852 - IR_1855))), ((V)((RY_1853 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1861 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1861, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1858, V.Undef, ((V)(PX_1850)), ((V)(WY_1856)), ((V)(((RX_1852 - IR_1855) - 3D))), ((V)((RY_1853 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2842[300], Fn((V _arrowThis2893, int _argc2881, V _a2883, V i_2887, V _a2885, V _a2886, V[] _rest2882) => {
V x_2890 = default;
V y_2892 = default;
{ V _t2888 = ListOf(_a2883);
{ V _t2889 = GetIdx(_t2888, 0D);
x_2890 = _t2889; }
{ V _t2891 = GetIdx(_t2888, 1D);
y_2892 = _t2891; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1850)), x_2890)) - 16D)).S(" ").V(Add(((V)(WY_1856)), y_2892)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2887) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2842[301], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1850 + 60D)).S(" ").N((WY_1856 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1850 - 90D)).S(" ").N((WY_1856 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2815[808]);
duck_1862 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1863 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1864 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1850 - 112D)).S(" ").N((WY_1856 + 2D)).S(")").End()))));
ballG_1865 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1850 + 122D)).S(" ").N((WY_1856 + 2D)).S(")").End()))));
SetC(duckG_1864, "innerHTML", duck_1862, ref _ic2815[809]);
SetC(ballG_1865, "innerHTML", ballS_1863, ref _ic2815[810]);
SetC(scB_756, "innerHTML", ((V)(b_1859.Str)), ref _ic2815[811]);
waterW_1866 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)("url(#ygpOp)"))));
{
V oc_2894 = default;
oc_2894 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[88], _ln[88], ((V)("ygpOp"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scB_756));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], ((V)(PX_1850)), ((V)((PY_1851 + 2D))), ((V)((RX_1852 - IR_1855))), ((V)((RY_1853 - 7D)))), oc_2894);
InvokeC(scB_756, "appendChild", ref _mc2842[302], waterW_1866);
InvokeC(waterW_1866, "appendChild", ref _mc2842[303], water_1861);
}
flood_1867 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(440D)), ((V)(64D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_756, "querySelector", ref _mc2842[304], ((V)("#ygpFlood"))));
YW_1868 = (WY_1856 + 2D);
splG_1869 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
wc_1870 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[91], _ln[91], ((V)("ygpWc"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scF_764));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], ((V)((-20D))), ((V)(YW_1868)), Add(W_739, ((V)(40D))), H_740), wc_1870);
waterF_1871 = InvokeC(water_1861, "cloneNode", ref _mc2842[305], (true ? V.True : V.False));
InvokeC(waterF_1871, "setAttribute", ref _mc2842[306], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_764, "appendChild", ref _mc2842[307], waterF_1871);
ringG_1872 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
rings_1873 = InvokeC(Arr(((V)(LX_1857)), ((V)(506D)), ((V)(274D))), "map", ref _mc2842[308], Fn((V _arrowThis2902, int _argc2895, V x_2901, V _a2898, V _a2899, V _a2900, V[] _rest2896) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[93], _ln[93], x_2901, ((V)((YW_1868 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1872);
}, 1, "", true));
InvokeC(scF_764, "appendChild", ref _mc2842[309], duckG_1864);
InvokeC(scF_764, "appendChild", ref _mc2842[310], ballG_1865);
front_1874 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
spillG_1875 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
f_1876 = new JsStrBuf("");
f_1876.S("<path d=\"M").N((PX_1850 - RX_1852)).S(" ").N(PY_1851).S("A").N(RX_1852).S(" ").N(RY_1853).S(" 0 0 0 ").N((PX_1850 + RX_1852)).S(" ").N(PY_1851).S("L").N(((PX_1850 + RX_1852) - IR_1855)).S(" ").N((PY_1851 + 2D)).S("A").N((RX_1852 - IR_1855)).S(" ").N((RY_1853 - 7D)).S(" 0 0 1 ").N(((PX_1850 - RX_1852) + IR_1855)).S(" ").N((PY_1851 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1876.S("<path d=\"M").N(((PX_1850 - RX_1852) + 8D)).S(" ").N((PY_1851 + 6D)).S("A").N((RX_1852 - 8D)).S(" ").N((RY_1853 - 2D)).S(" 0 0 0 ").N(((PX_1850 + RX_1852) - 8D)).S(" ").N((PY_1851 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2842[311], Fn((V _arrowThis2914, int _argc2903, V _a2905, V _a2906, V _a2907, V _a2908, V[] _rest2904) => {
double yt_2915 = 0;
double yb_2916 = 0;
V c_2911 = default;
V j_2913 = default;
{ V _t2909 = ListOf(_a2905);
{ V _t2910 = GetIdx(_t2909, 0D);
c_2911 = _t2910; }
{ V _t2912 = GetIdx(_t2909, 1D);
j_2913 = _t2912; }
}
yt_2915 = ((PY_1851 + 4D) + (ToNum(j_2913) * TB_1854));
yb_2916 = (yt_2915 + TB_1854);
f_1876.S("<path d=\"M").N((PX_1850 - RX_1852)).S(" ").N(yt_2915).S("A").N(RX_1852).S(" ").N(RY_1853).S(" 0 0 0 ").N((PX_1850 + RX_1852)).S(" ").N(yt_2915).S("L").N((PX_1850 + RX_1852)).S(" ").N(yb_2916).S("A").N(RX_1852).S(" ").N(RY_1853).S(" 0 0 1 ").N((PX_1850 - RX_1852)).S(" ").N(yb_2916).S("Z\" fill=\"").V(c_2911).S("\" stroke=\"").S((SEqN(j_2913, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1850 - RX_1852)).S("\" cy=\"").N((yt_2915 + (TB_1854 / 2D))).S("\" r=\"").N((TB_1854 / 2D)).S("\" fill=\"").V(c_2911).S("\"/><circle cx=\"").N((PX_1850 + RX_1852)).S("\" cy=\"").N((yt_2915 + (TB_1854 / 2D))).S("\" r=\"").N((TB_1854 / 2D)).S("\" fill=\"").V(c_2911).S("\"/>").S("<path d=\"M").N(((PX_1850 - RX_1852) + 12D)).S(" ").N((yt_2915 + 5D)).S("A").N((RX_1852 - 12D)).S(" ").N(RY_1853).S(" 0 0 0 ").N(((PX_1850 + RX_1852) - 12D)).S(" ").N((yt_2915 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2913, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2842[312], Fn((V _arrowThis2925, int _argc2917, V u_2923, V i_2924, V _a2921, V _a2922, V[] _rest2918) => {
double x_2926 = 0;
double y_2927 = 0;
double sc_2928 = 0;
x_2926 = (PX_1850 + ((ToNum(u_2923) * RX_1852) * 0.92));
y_2927 = (((PY_1851 + 4D) + (TB_1854 * 1.5)) + ((RY_1853 * System.Math.Sqrt((1D - ((ToNum(u_2923) * ToNum(u_2923)) * 0.85)))) * 0.98));
sc_2928 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2923) * ToNum(u_2923)) * 0.7))));
f_1876.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2926)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2927)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2928)))).S(")\">").S((NumTruthy((ToNum(i_2924) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1876.S("<circle cx=\"").N((PX_1850 + (RX_1852 * 0.7))).S("\" cy=\"").N((((PY_1851 + 4D) + (TB_1854 * 0.5)) + (RY_1853 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1874, "innerHTML", ((V)(f_1876.Str)), ref _ic2815[812]);
spots_1877 = Arr(Lit(ref _sh[94], _ln[94], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[95], _ln[95], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[96], _ln[96], ((V)(506D)), ((V)((WY_1856 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)(274D)), ((V)((WY_1856 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_828, "forEach", ref _mc2842[313], Fn((V _arrowThis2937, int _argc2929, V fr_2935, V i_2936, V _a2933, V _a2934, V[] _rest2930) => {
return Object_assign(fr_2935, GetK(spots_1877, i_2936), Lit(ref _sh[98], _ln[98], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
Call(pace_838, V.Undef, ((V)(3D)), ((V)(2D)));
InvokeC(friends_828, "forEach", ref _mc2842[319], Fn((V _arrowThis2945, int _argc2938, V fr_2944, V _a2941, V _a2942, V _a2943, V[] _rest2939) => {
MC[] _mc2947 = _mc;
IC[] _ic2946 = _ic;
InvokeC(GetC(fr_2944, "c", ref _ic2946[813]), "hide", ref _mc2947[314], (false ? V.True : V.False));
InvokeC(GetC(fr_2944, "c", ref _ic2946[816]), "yaw", ref _mc2947[315], ((V)((Truthy(GetC(fr_2944, "in", ref _ic2946[815])) ? 0D : (LtN(GetC(fr_2944, "side", ref _ic2946[814]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2944, "c", ref _ic2946[820]), "set", ref _mc2947[316], GetC(fr_2944, "x", ref _ic2946[817]), GetC(fr_2944, "y", ref _ic2946[818]), GetC(fr_2944, "size", ref _ic2946[819]));
InvokeC(GetC(fr_2944, "c", ref _ic2946[821]), "depth", ref _mc2947[317], ((V)(0D)));
InvokeC(GetC(fr_2944, "c", ref _ic2946[822]), "play", ref _mc2947[318], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_821, "yaw", ref _mc2842[320], ((V)(0D)));
InvokeC(me_821, "rot", ref _mc2842[321], ((V)(0D)));
InvokeC(me_821, "depth", ref _mc2842[322], ((V)(0D)));
InvokeC(me_821, "hide", ref _mc2842[323], (false ? V.True : V.False));
InvokeC(me_821, "play", ref _mc2842[324], ((V)("idle")));
InvokeC(GetI(rings_1873, 1), "setAttribute", ref _mc2842[325], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1873, 2), "setAttribute", ref _mc2842[326], ((V)("opacity")), ((V)(0.85)));
vr_1878 = Round(ToNum(v_1847));
LV_1879 = ((vr_1878 >= 100D) ? 2D : ((vr_1878 >= 80D) ? 1D : 0D));
BIG_1880 = ((vr_1878 >= 90D) ? V.True : V.False);
PLAY_1881 = 1300D;
T0p_1882 = tNow_827;
noticeAt_1883 = Add(T0p_1882, ((V)(PLAY_1881)));
fallAt_1884 = Add(noticeAt_1883, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1879));
hitAt_1885 = Add(fallAt_1884, ((V)(560D)));
FX0_1886 = (Truthy(BIG_1880) ? (LX_1857 - 330D) : LX_1857);
meXA_1887 = Fn((V _arrowThis2955, int _argc2948, V t_2954, V _a2951, V _a2952, V _a2953, V[] _rest2949) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1886)), ((V)(LX_1857)), Call(cl_18, V.Undef, ((V)(((ToNum(t_2954) - ToNum(fallAt_1884)) / (ToNum(hitAt_1885) - ToNum(fallAt_1884))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1888 = Fn((V _arrowThis2964, int _argc2956, V lx_2962, V ly_2963, V _a2960, V _a2961, V[] _rest2957) => {
return Lit(ref _sh[99], _ln[99], lx_2962, ly_2963, ((V)((0.45 * ToNum(lx_2962)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2963)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2963)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1889 = Lit(ref _sh[100], _ln[100], Arr(), Arr(), Arr(), Arr());
r4_1890 = Fn((V _arrowThis2972, int _argc2965, V x_2971, V _a2968, V _a2969, V _a2970, V[] _rest2966) => {
return ((V)((Round((ToNum(x_2971) * 10000D)) / 10000D)));
}, 1, "", true);
at_1891 = Fn((V _arrowThis2984, int _argc2973, V e_2979, V x_2980, V y_2981, V sx_2982, V[] _rest2974) => {
MC[] _mc2986 = _mc;
V sy_2983 = default;
sy_2983 = (_argc2973 > 4 ? _rest2974[0] : V.Undef);
return InvokeC(e_2979, "setAttribute", ref _mc2986[327], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, x_2980)).S(" ").V(Call(r2_20, V.Undef, y_2981)).S(") scale(").N(H2985(ToNum(sx_2982))).S(" ").N(H2985(ToNum(sy_2983))).S(")").End())));
}, 5, "", true);
pre_1892 = Call(preScene_1983, V.Undef, ((V)(LV_1879)));
BIGs_1893 = (Truthy(BIG_1880) ? Call(bigScene_1984, V.Undef) : V.Null);
hit_1894 = (false ? V.True : V.False);
WO_1895 = ((V)("#1a5fb0"));
WB_1896 = ((V)("#46aef0"));
WL_1897 = ((V)("#a6e3ff"));
km_1898 = Min(ToNum(k_1846), 1.1);
HSTOP_1899 = (0.06 + (0.06 * km_1898));
H1_1900 = (26D + (130D * km_1898));
R1_1901 = (30D + (92D * Min(ToNum(k_1846), 1.05)));
H2_1902 = (LtN(k_1846, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1846), 1.15))));
WC_1903 = (20D + (34D * km_1898));
CV_1904 = ((Round(ToNum(v_1847)) >= 90D) ? 1D : 0D);
LENS_1905 = (((CV_1904 <= 0D) && (Round(ToNum(v_1847)) >= 80D)) ? V.True : V.False);
T2_1906 = 0.16;
HOLD_1907 = (((T2_1906 + 0.42) + 0.16) + ((CV_1904 >= 1D) ? (0.78 + (0.08 * km_1898)) : ((CV_1904 > 0D) ? 0.25 : 0D)));
T3_1908 = (HOLD_1907 + ((CV_1904 >= 1D) ? 0.22 : 0.3));
POP_1909 = (((H2_1902 > 0D) ? (T3_1908 + 0.52) : 0.45) + HSTOP_1899);
Rq_1910 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1911 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1869);
jetG_1912 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1869);
dropG_1913 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
foam_1914 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)("#ffffff")), WL_1897, ((V)(1.5)), ((V)(0D))), ringL_1911);
foamPatch_1915 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[102], _ln[102], ((V)(100D)), ((V)(21D)), ((V)("#ffffff")), ((V)(0D))), ringL_1911);
{
JsStrBuf d_2987 = null;
d_2987 = JsStrBuf.Local("");
{
double i_2988 = 0;
i_2988 = 0D;
while (true) {
if (!((i_2988 < 16D))) break;
double a_2990 = 0;
double r_2991 = 0;
a_2990 = ((i_2988 / 16D) * ToNum(TAU_22));
r_2991 = (NumTruthy((i_2988 % 2D)) ? 0.62 : 1D);
d_2987.S((NumTruthy(i_2988) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2990) * r_2991) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2990) * r_2991) * 26D)))));
i_2988++;
}
}
InvokeC(foam_1914, "setAttribute", ref _mc2842[328], ((V)("d")), ((V)(string.Concat(d_2987.Str, "Z"))));
}
srings_1916 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2842[329], Fn((V _arrowThis2999, int _argc2992, V d0_2998, V _a2995, V _a2996, V _a2997, V[] _rest2993) => {
return Lit(ref _sh[104], _ln[104], d0_2998, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[103], _ln[103], ((V)(140D)), ((V)(28D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)(0D))), ringL_1911));
}, 1, "", true));
minis_1917 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[823]), V.Undef, ((V)(12D)))).V, "map", ref _mc2842[330], Fn((V _arrowThis3006, int _argc3000, V _a3002, V _a3003, V _a3004, V _a3005, V[] _rest3001) => {
return Lit(ref _sh[106], _ln[106], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[105], _ln[105], ((V)(23D)), ((V)(6.4)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D))), ringL_1911), ((V)((-9D))));
}, 0, "", true));
splats_1918 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[824]), V.Undef, ((V)(12D)))).V, "map", ref _mc2842[331], Fn((V _arrowThis3013, int _argc3007, V _a3009, V _a3010, V _a3011, V _a3012, V[] _rest3008) => {
return Lit(ref _sh[108], _ln[108], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], ((V)(9D)), ((V)(3D)), WL_1897, WB_1896, ((V)(1.2)), ((V)(0D))), ringL_1911), ((V)((-9D))));
}, 0, "", true));
drops_1919 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[826]), V.Undef, ((V)(Round((30D + (110D * km_1898))))))).V, "map", ref _mc2842[332], Fn((V _arrowThis3020, int _argc3014, V _a3016, V _a3017, V _a3018, V _a3019, V[] _rest3015) => {
IC[] _ic3022 = _ic;
V g_3021 = default;
g_3021 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[109], _ln[109], ((V)("display:none"))), dropG_1913);
SetC(g_3021, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1896).S("\" stroke=\"").V(WO_1895).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3022[825]);
return Lit(ref _sh[110], _ln[110], g_3021, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1920 = Fn((V _arrowThis3036, int _argc3023, V x_3029, V y_3030, V vx_3031, V vy_3032, V[] _rest3024) => {
MC[] _mc3048 = _mc;
IC[] _ic3049 = _ic;
V q_3037 = default;
V h_3038 = default;
V r_3033 = default;
V ly_3034 = default;
V ns_3035 = default;
r_3033 = (_argc3023 > 4 ? _rest3024[0] : V.Undef);
ly_3034 = (_argc3023 > 5 ? _rest3024[1] : V.Undef);
ns_3035 = (_argc3023 > 6 ? _rest3024[2] : V.Undef);
q_3037 = InvokeC(drops_1919, "find", ref _mc3048[333], Fn((V _arrowThis3046, int _argc3039, V d_3045, V _a3042, V _a3043, V _a3044, V[] _rest3040) => {
IC[] _ic3047 = _ic;
return (!(Truthy(GetC(d_3045, "on", ref _ic3047[827]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3037))) {
return default;
}
Object_assign(q_3037, Lit(ref _sh[111], _ln[111], ((V)(1D)), x_3029, y_3030, vx_3031, vy_3032, ly_3034, ns_3035));
SetC(GetC(GetC(q_3037, "g", ref _ic3049[828]), "style", ref _ic3049[829]), "display", ((V)("")), ref _ic3049[830]);
r_3033 = ((V)((LtN(r_3033, 5D) ? (Round((ToNum(r_3033) * 2D)) / 2D) : Round(ToNum(r_3033)))));
if (SEq(GetC(q_3037, "r", ref _ic3049[831]), r_3033)) {
return default;
}
SetC(q_3037, "r", r_3033, ref _ic3049[832]);
InvokeC(GetC(GetC(q_3037, "g", ref _ic3049[833]), "firstChild", ref _ic3049[834]), "setAttribute", ref _mc3048[334], ((V)("r")), r_3033);
h_3038 = GetC(GetC(q_3037, "g", ref _ic3049[835]), "lastChild", ref _ic3049[836]);
InvokeC(h_3038, "setAttribute", ref _mc3048[335], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3033) * 0.32)))));
InvokeC(h_3038, "setAttribute", ref _mc3048[336], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3033)) * 0.35)))));
InvokeC(h_3038, "setAttribute", ref _mc3048[337], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3033)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1921 = Fn((V _arrowThis3058, int _argc3050, V x_3056, V y_3057, V _a3054, V _a3055, V[] _rest3051) => {
return (((System.Math.Abs((ToNum(x_3056) - PX_1850)) < ((RX_1852 - IR_1855) - 8D)) && LtN(y_3057, (WY_1856 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1922 = ((V)(0D));
land_1923 = Fn((V _arrowThis3067, int _argc3059, V x_3065, V y_3066, V _a3063, V _a3064, V[] _rest3060) => {
MC[] _mc3079 = _mc;
V L2_3068 = default;
V q_3069 = default;
L2_3068 = (Truthy(Call(inPool_1921, V.Undef, x_3065, y_3066)) ? minis_1917 : splats_1918);
q_3069 = (InvokeC(L2_3068, "find", ref _mc3079[338], Fn((V _arrowThis3077, int _argc3070, V o_3076, V _a3073, V _a3074, V _a3075, V[] _rest3071) => {
IC[] _ic3078 = _ic;
return (((ToNum(su_1922) - ToNum(GetC(o_3076, "t0", ref _ic3078[837]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3080 && Truthy(_t3080) ? _t3080 : GetI(L2_3068, 0));
Object_assign(q_3069, Lit(ref _sh[112], _ln[112], su_1922, x_3065, y_3066));
return default;
}, 2, "", true);
crowns_1924 = InvokeC(Arr(Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)((H1_1900 * ((CV_1904 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1901)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[118], _ln[118], ((V)(T3_1908)), ((V)((H1_1900 * 0.45))), ((V)((R1_1901 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1902 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2842[339], Fn((V _arrowThis3088, int _argc3081, V c_3087, V _a3084, V _a3085, V _a3086, V[] _rest3082) => {
return Object_assign(c_3087, Lit(ref _sh[116], _ln[116], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], WL_1897, WO_1895, ((V)(2.2)), ((V)("round"))), jetG_1912), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], WB_1896, WO_1895, ((V)(2.2)), ((V)("round"))), jetG_1912), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), jetG_1912)));
}, 1, "", true));
colE_1926 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], WB_1896, WO_1895, ((V)(2.4)), ((V)("round"))), jetG_1912);
colC_1927 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], WL_1897), jetG_1912);
colH_1928 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), jetG_1912);
InvokeC(InvokeC(InvokeC(crowns_1924, "slice", ref _mc2842[341]), "reverse", ref _mc2842[342]), "forEach", ref _mc2842[343], Fn((V _arrowThis3096, int _argc3089, V c_3095, V _a3092, V _a3093, V _a3094, V[] _rest3090) => {
MC[] _mc3098 = _mc;
IC[] _ic3097 = _ic;
return InvokeC(jetG_1912, "insertBefore", ref _mc3098[340], GetC(c_3095, "b", ref _ic3097[838]), GetC(jetG_1912, "firstChild", ref _ic3097[839]));
}, 1, "", true));
InvokeC(crowns_1924, "forEach", ref _mc2842[346], Fn((V _arrowThis3106, int _argc3099, V c_3105, V _a3102, V _a3103, V _a3104, V[] _rest3100) => {
MC[] _mc3108 = _mc;
IC[] _ic3107 = _ic;
InvokeC(jetG_1912, "appendChild", ref _mc3108[344], GetC(c_3105, "f", ref _ic3107[840]));
InvokeC(jetG_1912, "appendChild", ref _mc3108[345], GetC(c_3105, "hl", ref _ic3107[841]));
return default;
}, 1, "", true));
headOut_1929 = 0D;
colD_1930 = Fn((V _arrowThis3120, int _argc3109, V h_3115, V wb_3116, V wn_3117, V rh_3118, V[] _rest3110) => {
V yc_3121 = default;
V yn_3122 = default;
V X_3123 = default;
V Y_3124 = default;
V dx_3119 = default;
dx_3119 = (_argc3109 > 4 ? _rest3110[0] : V.Undef);
rh_3118 = ((V)(Min(ToNum(rh_3118), (ToNum(h_3115) / 2.6))));
yc_3121 = Add(((V)((-ToNum(h_3115)))), rh_3118);
yn_3122 = Add(yc_3121, ((V)((ToNum(rh_3118) * 0.7))));
X_3123 = Fn((V _arrowThis3132, int _argc3125, V x_3131, V _a3128, V _a3129, V _a3130, V[] _rest3126) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1857)), dx_3119), x_3131));
}, 1, "", true);
Y_3124 = Fn((V _arrowThis3140, int _argc3133, V y_3139, V _a3136, V _a3137, V _a3138, V[] _rest3134) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1856)), y_3139));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3123, V.Undef, ((V)((-ToNum(wb_3116)))))).S(" ").V(Call(Y_3124, V.Undef, ((V)(0D)))).S("C").V(Call(X_3123, V.Undef, ((V)(((-ToNum(wb_3116)) * 0.55))))).S(" ").V(Call(Y_3124, V.Undef, ((V)(((-ToNum(h_3115)) * 0.15))))).S(" ").V(Call(X_3123, V.Undef, ((V)((-ToNum(wn_3117)))))).S(" ").V(Call(Y_3124, V.Undef, ((V)(((-ToNum(h_3115)) * 0.42))))).S(" ").V(Call(X_3123, V.Undef, ((V)((-ToNum(wn_3117)))))).S(" ").V(Call(Y_3124, V.Undef, yn_3122)).S("C").V(Call(X_3123, V.Undef, ((V)((-ToNum(wn_3117)))))).S(" ").V(Call(Y_3124, V.Undef, ((V)((ToNum(yn_3122) - (ToNum(rh_3118) * 0.3)))))).S(" ").V(Call(X_3123, V.Undef, ((V)((-ToNum(rh_3118)))))).S(" ").V(Call(Y_3124, V.Undef, Add(yc_3121, ((V)((ToNum(rh_3118) * 0.3)))))).S(" ").V(Call(X_3123, V.Undef, ((V)((-ToNum(rh_3118)))))).S(" ").V(Call(Y_3124, V.Undef, yc_3121)).S("A").V(Call(r2_20, V.Undef, rh_3118)).S(" ").V(Call(r2_20, V.Undef, rh_3118)).S(" 0 0 1 ").V(Call(X_3123, V.Undef, rh_3118)).S(" ").V(Call(Y_3124, V.Undef, yc_3121)).S("C").V(Call(X_3123, V.Undef, rh_3118)).S(" ").V(Call(Y_3124, V.Undef, Add(yc_3121, ((V)((ToNum(rh_3118) * 0.3)))))).S(" ").V(Call(X_3123, V.Undef, wn_3117)).S(" ").V(Call(Y_3124, V.Undef, ((V)((ToNum(yn_3122) - (ToNum(rh_3118) * 0.3)))))).S(" ").V(Call(X_3123, V.Undef, wn_3117)).S(" ").V(Call(Y_3124, V.Undef, yn_3122)).S("C").V(Call(X_3123, V.Undef, wn_3117)).S(" ").V(Call(Y_3124, V.Undef, ((V)(((-ToNum(h_3115)) * 0.42))))).S(" ").V(Call(X_3123, V.Undef, ((V)((ToNum(wb_3116) * 0.55))))).S(" ").V(Call(Y_3124, V.Undef, ((V)(((-ToNum(h_3115)) * 0.15))))).S(" ").V(Call(X_3123, V.Undef, wb_3116)).S(" ").V(Call(Y_3124, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1932 = (GeN(k_1846, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[122], _ln[122], ((V)(0D))), scB_756) : V.Null);
if (Truthy(bow_1932)) {
SetC(bow_1932, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2842[347], Fn((V _arrowThis3149, int _argc3141, V c_3147, V i_3148, V _a3145, V _a3146, V[] _rest3142) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1857 - 300D) + (ToNum(i_3148) * 9D))).S(" ").N((WY_1856 - 10D)).S("A").N((300D - (ToNum(i_3148) * 9D))).S(" ").N((210D - (ToNum(i_3148) * 7D))).S(" 0 0 1 ").N(((LX_1857 + 300D) - (ToNum(i_3148) * 9D))).S(" ").N((WY_1856 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3147).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2842[348], ((V)(""))), ref _ic2815[842]);
}
if (Truthy(bow_1932)) {
InvokeC(scB_756, "insertBefore", ref _mc2842[349], bow_1932, waterW_1866);
}
if (GeN(k_1846, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2842[351], ((V)(0D)), ((V)((GtN(k_1846, 0.7) ? 7D : 4D)))), "forEach", ref _mc2842[352], Fn((V _arrowThis3158, int _argc3150, V u_3156, V i_3157, V _a3154, V _a3155, V[] _rest3151) => {
MC[] _mc3172 = _mc;
IC[] _ic3171 = _ic;
double x_3159 = 0;
double y0_3160 = 0;
V e_3161 = default;
V pd_3162 = default;
x_3159 = (PX_1850 + (ToNum(u_3156) * RX_1852));
y0_3160 = ((PY_1851 + 4D) + ((RY_1853 * System.Math.Sqrt((1D - (ToNum(u_3156) * ToNum(u_3156))))) * 0.95));
e_3161 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], Call(Fn((V _arrowThis3170, int _argc3163, V hw_3169, V _a3166, V _a3167, V _a3168, V[] _rest3164) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-ToNum(hw_3169)))))).S(" 0Q").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3169)) - 3D))))).S(" 22 ").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3169)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3169))).S("Q0 ").V(Call(r2_20, V.Undef, Add(((V)(50D)), hw_3169))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(hw_3169) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3169))).S("Q").V(Call(r2_20, V.Undef, Add(hw_3169, ((V)(3D))))).S(" 22 ").V(Call(r2_20, V.Undef, hw_3169)).S(" 0Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3157) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D))), spillG_1875);
pd_3162 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[124], _ln[124], ((V)(40D)), ((V)(8D)), ((V)("#8fd6ff")), ((V)(0.7)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(x_3159)))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3160 + 50D))))).S(") scale(0.02)").End()))), spillG_1875);
PushC(GetC(fx_1889, "spills", ref _ic3171[843]), ref _mc3172[350], Lit(ref _sh[125], _ln[125], e_3161, pd_3162, ((V)(x_3159)), ((V)((y0_3160 + 50D))), ((V)((0.12 + (ToNum(i_3157) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_828, "forEach", ref _mc2842[354], Fn((V _arrowThis3180, int _argc3173, V fr_3179, V _a3176, V _a3177, V _a3178, V[] _rest3174) => {
MC[] _mc3182 = _mc;
IC[] _ic3181 = _ic;
SetC(fr_3179, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[126], _ln[126], ((V)(50D)), ((V)(10D)), ((V)("#8fd6ff")), ((V)(0.75)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3179, "x", ref _ic3181[844])).S(" ").V((Truthy(GetC(fr_3179, "in", ref _ic3181[846])) ? ((V)((-99D))) : Add(GetC(fr_3179, "y", ref _ic3181[845]), ((V)(2D))))).S(") scale(0.02)").End())))), ref _ic3181[847]);
InvokeC(scB_756, "insertBefore", ref _mc3182[353], GetC(fr_3179, "pud", ref _ic3181[848]), waterW_1866);
SetC(fr_3179, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3179, "x", ref _ic3181[849])).S(" ").N((ToNum(GetC(fr_3179, "y", ref _ic3181[850])) - 40D)).S(")").End()))), scF_764), ref _ic3181[851]);
return default;
}, 1, "", true));
U0_1934 = 0.04;
F0_1935 = ((CV_1904 >= 1D) ? 0.72 : 0.66);
F1_1936 = (F0_1935 + ((CV_1904 >= 1D) ? 0.26 : 0.24));
CR0_1937 = U0_1934;
CR1_1938 = F1_1936;
CBR_1939 = (F0_1935 - 0.12);
CH_1940 = (CR1_1938 + ((CV_1904 >= 1D) ? (0.12 + (0.08 * km_1898)) : 0.1));
CD_1941 = (CH_1940 + ((CV_1904 >= 1D) ? 0.55 : 0.5));
CTOP_1942 = (-30D);
cvId_1943 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1910, V.Undef)) * 1000000D))).End()));
cvG_1944 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[128], _ln[128], ((V)("display:none"))), scF_764);
lensG_1945 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
SetC(cvG_1944, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1943).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient></defs>").End())), ref _ic2815[852]);
plG_1946 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1944);
cvBody_1947 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1943).S("g)").End()))), plG_1946);
cvLight_1948 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("#a6e3ff")), ((V)(0.35))), plG_1946);
cvFoam_1949 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), plG_1946);
cvEdge_1950 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("none")), WO_1895, ((V)(3D)), ((V)("round"))), plG_1946);
SH_1951 = Add(H_740, ((V)(200D)));
fallG_1952 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1944);
sheet_1953 = Fn((V _arrowThis3190, int _argc3183, V y_3189, V _a3186, V _a3187, V _a3188, V[] _rest3184) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[133], _ln[133], ((V)((-40D))), y_3189, Add(W_739, ((V)(80D))), SH_1951, ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1943).S("g)").End())), ((V)(0D))), fallG_1952);
}, 1, "", true);
shB_1954 = Call(sheet_1953, V.Undef, ((V)((-ToNum(SH_1951)))));
shT_1955 = Call(sheet_1953, V.Undef, ((V)(0D)));
stB_1956 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[134], _ln[134], ((V)(0D))), fallG_1952);
stT_1957 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)(0D))), fallG_1952);
cvIn_1958 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1944);
caus_1959 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[853]), V.Undef, ((V)(((CV_1904 > 0D) ? 7D : 0D))))).V, "map", ref _mc2842[355], Fn((V _arrowThis3197, int _argc3191, V _a3193, V _a3194, V _a3195, V _a3196, V[] _rest3192) => {
return Lit(ref _sh[137], _ln[137], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[136], _ln[136], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1910, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1910, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0D))), cvIn_1958), ((V)((ToNum(Call(Rq_1910, V.Undef)) * ToNum(W_739)))), ((V)((30D + (ToNum(Call(Rq_1910, V.Undef)) * (ToNum(H_740) - 60D))))), ((V)(((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1960 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[854]), V.Undef, ((V)(((CV_1904 > 0D) ? 16D : 0D))))).V, "map", ref _mc2842[356], Fn((V _arrowThis3204, int _argc3198, V _a3200, V _a3201, V _a3202, V _a3203, V[] _rest3199) => {
return Lit(ref _sh[139], _ln[139], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[138], _ln[138], ((V)(Round((2.5 + (ToNum(Call(Rq_1910, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6)), ((V)(0D))), cvIn_1958), ((V)((ToNum(Call(Rq_1910, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * (0.3 + (ToNum(Call(Rq_1910, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1910, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1910, V.Undef)) * 6D))));
}, 0, "", true));
strk_1961 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[855]), V.Undef, ((V)(((CV_1904 > 0D) ? 6D : 0D))))).V, "map", ref _mc2842[357], Fn((V _arrowThis3211, int _argc3205, V _a3207, V _a3208, V _a3209, V _a3210, V[] _rest3206) => {
return Lit(ref _sh[141], _ln[141], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], ((V)("M0 0q12 50 0 100")), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0D))), cvIn_1958), ((V)((ToNum(Call(Rq_1910, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * ToNum(Call(Rq_1910, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1910, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1962 = 7D;
blg_1963 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[856]), V.Undef, ((V)(nB_1962)))).V, "map", ref _mc2842[358], Fn((V _arrowThis3220, int _argc3212, V __3218, V i_3219, V _a3216, V _a3217, V[] _rest3213) => {
return Lit(ref _sh[142], _ln[142], ((V)((ToNum(Add(Add(i_3219, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 0.3))))) / nB_1962))), ((V)(((0.56 + (ToNum(Call(Rq_1910, V.Undef)) * 0.12)) / nB_1962))), ((V)((28D + (ToNum(Call(Rq_1910, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1964 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[857]), V.Undef, ((V)(3D)))).V, "map", ref _mc2842[359], Fn((V _arrowThis3230, int _argc3221, V __3227, V i_3228, V a_3229, V _a3226, V[] _rest3222) => {
return Lit(ref _sh[143], _ln[143], ((V)((ToNum(Add(Add(i_3228, ((V)(0.3))), ((V)((ToNum(Call(Rq_1910, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3229))))), ((V)((11D + (ToNum(Call(Rq_1910, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1910, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1965 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[858]), V.Undef, ((V)(9D)))).V, "map", ref _mc2842[360], Fn((V _arrowThis3239, int _argc3231, V __3237, V i_3238, V _a3235, V _a3236, V[] _rest3232) => {
return Lit(ref _sh[144], _ln[144], ((V)((ToNum(Add(Add(i_3238, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1910, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1910, V.Undef)) * 9D)))));
}, 2, "", true));
if ((CV_1904 > 0D)) {
V bt_3240 = default;
V tp_3241 = default;
V wd_3242 = default;
double N_3243 = 0;
V pl_3244 = default;
V strip_3245 = default;
bt_3240 = Arr();
tp_3241 = Arr();
wd_3242 = Add(W_739, ((V)(80D)));
N_3243 = 172D;
{
double i_3246 = 0;
i_3246 = 0D;
while (true) {
if (!((i_3246 <= N_3243))) break;
double u_3248 = 0;
double x_3249 = 0;
double b_3250 = 0;
double f_3251 = 0;
double hu_3252 = 0;
u_3248 = (i_3246 / N_3243);
x_3249 = ((-40D) + (ToNum(wd_3242) * u_3248));
b_3250 = 0D;
f_3251 = 0D;
hu_3252 = 0D;
{
foreach (V _k3253 in new JsIter(blg_1963)) {
V q_3254 = default;
q_3254 = _k3253;
double d_3255 = 0;
d_3255 = ((u_3248 - ToNum(GetC(q_3254, "u", ref _ic2815[859]))) / ToNum(GetC(q_3254, "r", ref _ic2815[860])));
if (((d_3255 * d_3255) < 1D)) {
b_3250 = Max(b_3250, (ToNum(GetC(q_3254, "A", ref _ic2815[861])) * System.Math.Sqrt((1D - (d_3255 * d_3255)))));
}
}
}
{
foreach (V _k3256 in new JsIter(fng_1964)) {
V q_3257 = default;
q_3257 = _k3256;
double d_3258 = 0;
d_3258 = (((u_3248 - ToNum(GetC(q_3257, "u", ref _ic2815[862]))) * ToNum(wd_3242)) / ToNum(GetC(q_3257, "w", ref _ic2815[863])));
if (((d_3258 * d_3258) < 1D)) {
f_3251 = Max(f_3251, ((ToNum(GetC(q_3257, "L", ref _ic2815[864])) - ToNum(GetC(q_3257, "w", ref _ic2815[865]))) + (ToNum(GetC(q_3257, "w", ref _ic2815[866])) * System.Math.Sqrt((1D - (d_3258 * d_3258))))));
}
}
}
{
foreach (V _k3259 in new JsIter(hmp_1965)) {
V q_3260 = default;
q_3260 = _k3259;
double d_3261 = 0;
d_3261 = ((u_3248 - ToNum(GetC(q_3260, "u", ref _ic2815[867]))) / ToNum(GetC(q_3260, "r", ref _ic2815[868])));
if (((d_3261 * d_3261) < 1D)) {
hu_3252 = Max(hu_3252, (ToNum(GetC(q_3260, "A", ref _ic2815[869])) * System.Math.Sqrt((1D - (d_3261 * d_3261)))));
}
}
}
PushC(bt_3240, ref _mc2842[361], Arr(((V)(x_3249)), ((V)((Max(b_3250, f_3251) + (3D * FdLibm.Sin((u_3248 * 23D))))))));
PushC(tp_3241, ref _mc2842[362], Arr(((V)(x_3249)), ((V)(((-hu_3252) + (3D * FdLibm.Sin((u_3248 * 17D))))))));
i_3246++;
}
}
pl_3244 = Fn((V _arrowThis3270, int _argc3262, V a_3268, V dy_3269, V _a3266, V _a3267, V[] _rest3263) => {
MC[] _mc3280 = _mc;
return InvokeC(InvokeC(a_3268, "map", ref _mc3280[363], Fn((V _arrowThis3279, int _argc3271, V p_3277, V i_3278, V _a3275, V _a3276, V[] _rest3272) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_3278) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_3277, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_3277, 1), dy_3269))).End()));
}, 2, "", true)), "join", ref _mc3280[364], ((V)("")));
}, 2, "", true);
strip_3245 = Fn((V _arrowThis3292, int _argc3281, V g_3287, V a_3288, V y_3289, V col_3290, V[] _rest3282) => {
IC[] _ic3293 = _ic;
V dy_3291 = default;
dy_3291 = (_argc3281 > 4 ? _rest3282[0] : V.Undef);
SetC(g_3287, "innerHTML", ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pl_3244, V.Undef, a_3288, ((V)(0D)))).S("L").V(Add(W_739, ((V)(40D)))).S(" ").V(y_3289).S("L-40 ").V(y_3289).S("Z\" fill=\"").V(col_3290).S("\"/><path d=\"").V(Call(pl_3244, V.Undef, a_3288, dy_3291)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.7\"/><path d=\"").V(Call(pl_3244, V.Undef, a_3288, ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V(WO_1895).S("\" stroke-width=\"3\" stroke-linejoin=\"round\"/>").End())), ref _ic3293[870]);
return default;
}, 5, "", true);
Call(strip_3245, V.Undef, stB_1956, bt_3240, ((V)((-8D))), ((V)("#2479d6")), ((V)((-9D))));
Call(strip_3245, V.Undef, stT_1957, tp_3241, ((V)(8D)), ((V)("#62c6f8")), ((V)(9D)));
}
fdr_1966 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[872]), V.Undef, ((V)(((CV_1904 >= 1D) ? 14D : ((CV_1904 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2842[366], Fn((V _arrowThis3300, int _argc3294, V _a3296, V _a3297, V _a3298, V _a3299, V[] _rest3295) => {
MC[] _mc3303 = _mc;
IC[] _ic3304 = _ic;
V g_3301 = default;
double r_3302 = 0;
g_3301 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[145], _ln[145], ((V)("display:none"))), cvG_1944);
r_3302 = (5D + (ToNum(Call(Rq_1910, V.Undef)) * 9D));
InvokeC(cvG_1944, "insertBefore", ref _mc3303[365], g_3301, plG_1946);
SetC(g_3301, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3302)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3302 * 1.25))))).S("\" fill=\"").V(WB_1896).S("\" stroke=\"").V(WO_1895).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3302 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3302) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3302) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3304[871]);
return Lit(ref _sh[146], _ln[146], g_3301, ((V)(((CV_1904 >= 1D) ? (20D + (ToNum(Call(Rq_1910, V.Undef)) * (ToNum(W_739) - 40D))) : (PX_1850 + (((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 0.6) * ToNum(W_739)))))), ((V)(((F0_1935 - 0.14) + (ToNum(Call(Rq_1910, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1910, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1967 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[873]), V.Undef, ((V)(((CV_1904 >= 1D) ? 26D : ((CV_1904 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2842[367], Fn((V _arrowThis3311, int _argc3305, V _a3307, V _a3308, V _a3309, V _a3310, V[] _rest3306) => {
return Lit(ref _sh[148], _ln[148], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[147], _ln[147], ((V)(Round((3D + (ToNum(Call(Rq_1910, V.Undef)) * 6D))))), WB_1896, WO_1895, ((V)(2D)), ((V)(0D))), cvG_1944), ((V)(0D)));
}, 0, "", true));
nL_1968 = ((CV_1904 >= 1D) ? Round((6D + (4D * km_1898))) : ((CV_1904 > 0D) ? 4D : (Truthy(LENS_1905) ? 11D : 0D)));
eTop_1969 = Fn((V _arrowThis3319, int _argc3312, V y0_3318, V _a3315, V _a3316, V _a3317, V[] _rest3313) => {
return ((V)((CH_1940 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3318) - CTOP_1942) / (ToNum(Add(H_740, ((V)(110D)))) - CTOP_1942)))), ((V)(0D)), ((V)(1D))))) * (CD_1941 - CH_1940)))));
}, 1, "", true);
lens_1970 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2815[875]), V.Undef, ((V)(nL_1968)))).V, "map", ref _mc2842[369], Fn((V _arrowThis3328, int _argc3320, V __3326, V i_3327, V _a3324, V _a3325, V[] _rest3321) => {
MC[] _mc3334 = _mc;
IC[] _ic3335 = _ic;
double r_3329 = 0;
V g_3330 = default;
double y0_3331 = 0;
V c_3332 = default;
V tr_3333 = default;
r_3329 = (Truthy(LENS_1905) ? (15D + (ToNum(Call(Rq_1910, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1910, V.Undef)) * 12D)));
g_3330 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[149], _ln[149], ((V)(0D))), lensG_1945);
y0_3331 = ((CV_1904 >= 1D) ? (16D + (ToNum(Call(Rq_1910, V.Undef)) * (ToNum(H_740) - 66D))) : ((CV_1904 > 0D) ? ((ToNum(H_740) * 0.22) + ((ToNum(Call(Rq_1910, V.Undef)) * ToNum(H_740)) * 0.5)) : ((ToNum(H_740) * 0.1) + (ToNum(Call(Rq_1910, V.Undef)) * ((ToNum(H_740) * 0.8) - 50D)))));
c_3332 = Call(r2_20, V.Undef, ((V)((r_3329 * 0.35))));
tr_3333 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[150], _ln[150], ((V)(JsStrBuf.Begin().S("M").N((-ToNum(c_3332))).S(" -90A").V(c_3332).S(" ").V(c_3332).S(" 0 0 1 ").V(c_3332).S(" -90V0A").V(c_3332).S(" ").V(c_3332).S(" 0 0 1 ").N((-ToNum(c_3332))).S(" 0Z").End())), ((V)("#e6f6ff")), ((V)(0.5)), ((V)(0D))));
InvokeC(lensG_1945, "insertBefore", ref _mc3334[368], tr_3333, g_3330);
SetC(g_3330, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3329)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3329 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3329) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3329)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3329 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3329) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3329) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3329) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3329) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3329 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3329) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3335[874]);
return Lit(ref _sh[151], _ln[151], g_3330, tr_3333, ((V)(r_3329)), ((V)((((CV_1904 > 0D) && (CV_1904 < 1D)) ? (PX_1850 + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1910, V.Undef)) * (ToNum(W_739) - 60D)))))), ((V)(y0_3331)), ((CV_1904 >= 1D) ? Call(eTop_1969, V.Undef, ((V)(y0_3331))) : ((V)(((CV_1904 > 0D) ? ((CH_1940 + 0.06) + (ToNum(Call(Rq_1910, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1910, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1910, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1910, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1910, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1910, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1971 = 0D;
cvHit_1972 = 0D;
cvFell_1973 = 0D;
cvIO_1974 = 0D;
cvB_1975 = Lit(ref _sh[152], _ln[152], ((V)(PX_1850)), ((V)(WY_1856)), ((V)(150D)), ((V)(WY_1856)));
shakeOff_1978 = Fn((V _arrowThis3345, int _argc3336, V fr_3342, V q_3343, V E_3344, V _a3341, V[] _rest3337) => {
IC[] _ic3348 = _ic;
double s_3346 = 0;
double dec_3347 = 0;
s_3346 = (ToNum(q_3343) / 0.55);
dec_3347 = (1D - s_3346);
SetC(E_3344, "spin", Add((GetC(E_3344, "spin", ref _ic3348[876]) is var _t3349 && Truthy(_t3349) ? _t3349 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3343) * ToNum(TAU_22)) * 6.5))) * dec_3347)))), ref _ic3348[877]);
SetC(E_3344, "sq", Add((GetC(E_3344, "sq", ref _ic3348[878]) is var _t3350 && Truthy(_t3350) ? _t3350 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3343) * ToNum(TAU_22)) * 13D))) * dec_3347)))), ref _ic3348[879]);
SetC(E_3344, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3343) * ToNum(TAU_22)) * 6.5))))), ref _ic3348[880]);
SetC(E_3344, "earR", ((V)((-ToNum(GetC(E_3344, "earL", ref _ic3348[881]))))), ref _ic3348[882]);
SetC(E_3344, "close", ((V)(1D)), ref _ic3348[883]);
SetC(E_3344, "open", ((V)(0.3)), ref _ic3348[884]);
SetC(fr_3342, "flT", ((V)((ToNum((GetC(fr_3342, "flT", ref _ic3348[885]) is var _t3351 && Truthy(_t3351) ? _t3351 : ((V)(0D)))) - (1D / 60D)))), ref _ic3348[886]);
if ((LeN(GetC(fr_3342, "flT", ref _ic3348[887]), 0D) && (s_3346 < 0.85))) {
double dir_3352 = 0;
SetC(fr_3342, "flT", ((V)(0.03)), ref _ic3348[888]);
dir_3352 = (LtN(Call(Rq_1910, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1920, V.Undef, Add(Add(GetC(fr_3342, "x", ref _ic3348[889]), (GetC(fr_3342, "dx", ref _ic3348[890]) is var _t3353 && Truthy(_t3353) ? _t3353 : ((V)(0D)))), ((V)((dir_3352 * 16D)))), ((V)(((Truthy(GetC(fr_3342, "in", ref _ic3348[892])) ? (WY_1856 - 24D) : (ToNum(GetC(fr_3342, "y", ref _ic3348[891])) - 44D)) + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3352 * (120D + (ToNum(Call(Rq_1910, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1910, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1910, V.Undef)) * 3D)))), (Truthy(GetC(fr_3342, "in", ref _ic3348[894])) ? ((V)((WY_1856 + 4D))) : Add(GetC(fr_3342, "y", ref _ic3348[893]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1979 = Fn((V _arrowThis3364, int _argc3354, V fr_3360, V q_3361, V E_3362, V i_3363, V[] _rest3355) => {
IC[] _ic3367 = _ic;
double hp_3365 = 0;
double dn_3366 = 0;
hp_3365 = (Truthy(GetC(fr_3360, "in", ref _ic3367[895])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3361) * ToNum(TAU_22)) / 0.5))), i_3363)))));
dn_3366 = (Truthy(GetC(fr_3360, "in", ref _ic3367[896])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3361) * ToNum(TAU_22)) / 0.5))), i_3363))))));
Object_assign(E_3362, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3365))), ((V)((((-0.12) * hp_3365) + (0.13 * dn_3366)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3361) * 9D))), i_3363)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3361) * 14D))), i_3363))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3361) * 14D))), i_3363))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1857 - ToNum(GetC(fr_3360, "x", ref _ic3367[897]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1980 = Arr(scB_756, scF_764);
DROP_1981 = (41D * ((Round(ToNum(v_1847)) >= 100D) ? 0.7 : ((Round(ToNum(v_1847)) >= 90D) ? 0.3 : 0D)));
lvlY_1982 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3368, int _argc3369, V dt_3375, V t_3376, V _a3373, V _a3374, V[] _rest3370) => {
MC[] _mc3384 = _mc;
IC[] _ic3390 = _ic;
double ts_3377 = 0;
V meY_3378 = default;
if (_self3368.IsNullish) _self3368 = GlobalV;
if (Truthy((((DROP_1981 > 0D) ? V.True : V.False) is var _t3379 && !Truthy(_t3379) ? _t3379 : hit_1894))) {
double w_3380 = 0;
V a_3381 = default;
V y_3382 = default;
w_3380 = (((ToNum(t_3376) - ToNum(hitAt_1885)) / 1000D) - HSTOP_1899);
a_3381 = Call(cl_18, V.Undef, ((V)(((w_3380 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3382 = Call(r2_20, V.Undef, ((V)(((DROP_1981 * (1D - Pow((1D - ToNum(a_3381)), 3D))) + (GeN(a_3381, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3380 - 0.58)) * 3D))) * FdLibm.Sin(((w_3380 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3382, lvlY_1982)) {
V tr_3383 = default;
lvlY_1982 = y_3382;
tr_3383 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3382).S(")").End()));
InvokeC(water_1861, "setAttribute", ref _mc3384[370], ((V)("transform")), tr_3383);
InvokeC(waterF_1871, "setAttribute", ref _mc3384[371], ((V)("transform")), tr_3383);
InvokeC(ringG_1872, "setAttribute", ref _mc3384[372], ((V)("transform")), tr_3383);
InvokeC(duckG_1864, "setAttribute", ref _mc3384[373], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1850 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1856 + 2D))), y_3382))).S(")").End())));
InvokeC(ballG_1865, "setAttribute", ref _mc3384[374], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1850 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1856 + 2D))), y_3382))).S(")").End())));
}
}
ts_3377 = ((ToNum(t_3376) - ToNum(T0p_1882)) / 1000D);
InvokeC(pre_1892, "update", ref _mc3384[375], t_3376, dt_3375, hit_1894);
if (Truthy(BIGs_1893)) {
InvokeC(BIGs_1893, "frame", ref _mc3384[376], t_3376, dt_3375);
}
if (!(Truthy(hit_1894))) {
V u_3385 = default;
V y_3386 = default;
u_3385 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3376) - ToNum(fallAt_1884)) / (ToNum(hitAt_1885) - ToNum(fallAt_1884))))), ((V)(0D)), ((V)(1D)));
y_3386 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1856 + 48D))), ((V)((ToNum(u_3385) * ToNum(u_3385)))));
InvokeC(me_821, "set", ref _mc3384[377], Call(lerp_19, V.Undef, ((V)(FX0_1886)), ((V)(LX_1857)), u_3385), y_3386, ((V)(128D)));
InvokeC(me_821, "rot", ref _mc3384[378], ((V)(((4D * FdLibm.Sin((ts_3377 * 9D))) + (Truthy(BIG_1880) ? (16D * (1D - ToNum(u_3385))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_821, "pose", ref _mc3384[379], NewObj(6).Spread(Call(HUP_832, V.Undef, ((V)(ts_3377)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1878 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1878 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3377 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3377 * 19D))))))).V);
InvokeC(me_821, "hide", ref _mc3384[380], (Lt(t_3376, fallAt_1884) ? V.True : V.False));
if (Ge(t_3376, hitAt_1885)) {
hit_1894 = (true ? V.True : V.False);
InvokeC(pre_1892, "commit", ref _mc3384[381]);
Call(boom_1985, V.Undef, t_3376);
if (Truthy(BIGs_1893)) {
InvokeC(BIGs_1893, "afterBoom", ref _mc3384[382]);
}
}
} else {
double u_3387 = 0;
u_3387 = ((ToNum(t_3376) - ToNum(hitAt_1885)) / 1000D);
InvokeC(me_821, "rot", ref _mc3384[383], ((V)(0D)));
InvokeC(GetI(rings_1873, 0), "setAttribute", ref _mc3384[384], ((V)("opacity")), ((V)(((u_3387 < POP_1909) ? 0D : 0.85))));
if ((u_3387 < HSTOP_1899)) {
InvokeC(me_821, "hide", ref _mc3384[385], (false ? V.True : V.False));
InvokeC(me_821, "set", ref _mc3384[386], ((V)(LX_1857)), ((V)((WY_1856 + 30D))), ((V)(128D)));
InvokeC(me_821, "pose", ref _mc3384[387], Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3387 < POP_1909)) {
InvokeC(me_821, "hide", ref _mc3384[388], (true ? V.True : V.False));
} else {
double q_3388 = 0;
V E_3389 = default;
q_3388 = (u_3387 - POP_1909);
E_3389 = Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(1D)));
InvokeC(me_821, "hide", ref _mc3384[389], (false ? V.True : V.False));
InvokeC(me_821, "set", ref _mc3384[390], ((V)(LX_1857)), ((V)((((WY_1856 + 36D) + (FdLibm.Sin((u_3387 * 3D)) * 2D)) + ((q_3388 < 0.22) ? ((0.22 - q_3388) * 60D) : 0D)))), ((V)(128D)));
if ((q_3388 < 0.22)) {
Object_assign(E_3389, Lit(ref _sh[156], _ln[156], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3388 < 0.34)) {
Object_assign(E_3389, Lit(ref _sh[157], _ln[157], ((V)(((0.2 * (0.34 - q_3388)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3388 < 0.89)) {
Call(shakeOff_1978, V.Undef, (GetC(me_821, "fr", ref _ic3390[898]) is var _t3391 && Truthy(_t3391) ? _t3391 : SetC(me_821, "fr", Lit(ref _sh[158], _ln[158], ((V)(LX_1857)), ((V)(1D))), ref _ic3390[899])), ((V)((q_3388 - 0.34))), E_3389);
} else {
Call(laugh_1979, V.Undef, Lit(ref _sh[159], _ln[159], ((V)((LX_1857 - 1D))), ((V)(1D))), ((V)((q_3388 - 0.89))), E_3389, ((V)(0D)));
}
}
}
InvokeC(me_821, "pose", ref _mc3384[391], E_3389);
}
}
}
if (Truthy(hit_1894)) {
double u_3392 = 0;
V wy_3393 = default;
V sh_3394 = default;
double sx_3395 = 0;
double sy_3396 = 0;
u_3392 = ((ToNum(t_3376) - ToNum(hitAt_1885)) / 1000D);
Call(splashUpd_1933, V.Undef, ((V)(u_3392)), dt_3375);
InvokeC(GetC(fx_1889, "sheets", ref _ic3390[903]), "forEach", ref _mc3384[394], Fn((V _arrowThis3404, int _argc3397, V q_3403, V _a3400, V _a3401, V _a3402, V[] _rest3398) => {
MC[] _mc3408 = _mc;
IC[] _ic3407 = _ic;
V w_3405 = default;
V fade_3406 = default;
w_3405 = Call(cl_18, V.Undef, ((V)(((u_3392 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3406 = Call(cl_18, V.Undef, ((V)((1D - ((u_3392 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3403, "e", ref _ic3407[901]), "setAttribute", ref _mc3408[392], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3403, "len", ref _ic3407[900])) * ToNum(w_3405)))))).S(" 999").End())));
InvokeC(GetC(q_3403, "e", ref _ic3407[902]), "setAttribute", ref _mc3408[393], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3406))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1889, "spills", ref _ic3390[912]), "forEach", ref _mc3384[396], Fn((V _arrowThis3416, int _argc3409, V q_3415, V _a3412, V _a3413, V _a3414, V[] _rest3410) => {
MC[] _mc3420 = _mc;
IC[] _ic3419 = _ic;
V w_3417 = default;
V fade_3418 = default;
w_3417 = Call(cl_18, V.Undef, ((V)(((u_3392 - ToNum(GetC(q_3415, "dl", ref _ic3419[904]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3418 = Call(cl_18, V.Undef, ((V)((1D - ((u_3392 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
Call(at_1891, V.Undef, GetC(q_3415, "e", ref _ic3419[905]), GetC(q_3415, "x", ref _ic3419[906]), ((V)((ToNum(GetC(q_3415, "y", ref _ic3419[907])) - 50D))), ((V)(1D)), ((V)(Max(0.01, ToNum(w_3417)))));
InvokeC(GetC(q_3415, "e", ref _ic3419[908]), "setAttribute", ref _mc3420[395], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3418))))));
Call(at_1891, V.Undef, GetC(q_3415, "pd", ref _ic3419[909]), GetC(q_3415, "x", ref _ic3419[910]), GetC(q_3415, "y", ref _ic3419[911]), ((V)(((4D + ((26D * ToNum(w_3417)) * ToNum(Add(((V)(0.5)), k_1846)))) / 40D))), ((V)(((1D + ((5D * ToNum(w_3417)) * ToNum(Add(((V)(0.5)), k_1846)))) / 8D))));
return default;
}, 1, "", true));
if (GtN(k_1846, 0.45)) {
V fw_3421 = default;
double fe_3422 = 0;
fw_3421 = Call(cl_18, V.Undef, ((V)(((u_3392 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3422 = (1D - Pow((1D - ToNum(fw_3421)), 3D));
Call(at_1891, V.Undef, flood_1867, ((V)(PX_1850)), ((V)(((PY_1851 + (3D * TB_1854)) + 16D))), ((V)((((RX_1852 + 10D) + ((120D + (320D * (ToNum(k_1846) - 0.45))) * fe_3422)) / 440D))), ((V)((((RY_1853 * 0.8) + ((14D + (40D * (ToNum(k_1846) - 0.45))) * fe_3422)) / 64D))));
InvokeC(flood_1867, "setAttribute", ref _mc3384[397], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3421) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3392 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1846, 0.5) && (u_3392 > 0.55)) && (u_3392 < 2.2))) {
SetC(st_833, "rainT", ((V)((ToNum((GetC(st_833, "rainT", ref _ic3390[913]) is var _t3423 && Truthy(_t3423) ? _t3423 : ((V)(0D)))) - ToNum(dt_3375)))), ref _ic3390[914]);
if (LeN(GetC(st_833, "rainT", ref _ic3390[915]), 0D)) {
SetC(st_833, "rainT", ((V)(0.03)), ref _ic3390[916]);
Invoke(ctx_736, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3390[917]), "random", ref _mc3384[398])) * ToNum(W_739)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1846)))))), Lit(ref _sh[160], _ln[160], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1846)));
}
}
wy_3393 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3392 * 12D)) * ToNum(k_1846)) * 5D) * FdLibm.Exp(((-u_3392) * 1.6))) + ((Max(0D, (ToNum(k_1846) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3392 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1861, "setAttribute", ref _mc3384[399], ((V)("transform")), wy_3393);
InvokeC(waterF_1871, "setAttribute", ref _mc3384[400], ((V)("transform")), wy_3393);
InvokeC(Arr(duckG_1864, ballG_1865), "forEach", ref _mc3384[402], Fn((V _arrowThis3432, int _argc3424, V g_3430, V i_3431, V _a3428, V _a3429, V[] _rest3425) => {
MC[] _mc3435 = _mc;
double bx_3433 = 0;
double by_3434 = 0;
bx_3433 = ((((Truthy(i_3431) ? 1D : (-1D)) * 18D) * ToNum(k_1846)) * Min(1D, (u_3392 * 3D)));
by_3434 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3392 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1846)))) * (GtN(k_1846, 0.4) ? 1D : 0.3));
InvokeC(g_3430, "setAttribute", ref _mc3435[401], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3431) ? (PX_1850 + 122D) : (PX_1850 - 112D)) + bx_3433))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1856 + 2D) + by_3434))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3434 * (Truthy(i_3431) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3394 = Add(((u_3392 < HSTOP_1899) ? GetC(st_833, "shake", ref _ic3390[918]) : ((V)((ToNum(GetC(st_833, "shake", ref _ic3390[919])) * FdLibm.Exp(((-(u_3392 - HSTOP_1899)) * 5D)))))), ((V)((((CV_1904 > 0D) && ((u_3392 - HSTOP_1899) > CR1_1938)) ? (((CV_1904 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3392 - HSTOP_1899) - CR1_1938)) * 8D))) : 0D))));
sx_3395 = ((ToNum(InvokeC(GV("Math", ref _ic3390[920]), "random", ref _mc3384[403])) - 0.5) * ToNum(sh_3394));
sy_3396 = ((ToNum(InvokeC(GV("Math", ref _ic3390[921]), "random", ref _mc3384[404])) - 0.5) * ToNum(sh_3394));
InvokeC(shakeG_1980, "forEach", ref _mc3384[406], Fn((V _arrowThis3443, int _argc3436, V g_3442, V _a3439, V _a3440, V _a3441, V[] _rest3437) => {
MC[] _mc3444 = _mc;
return InvokeC(g_3442, "setAttribute", ref _mc3444[405], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3395)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3396)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_736, "crl", ref _ic3390[922]), "style", ref _ic3390[923]), "transform", ((V)((GtN(sh_3394, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3395 / ToNum(W_739)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3396 / ToNum(H_740)) * 100D))))).S("%)").End() : ""))), ref _ic3390[924]);
}
meY_3378 = (!(Truthy(hit_1894)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1856 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3376) - ToNum(fallAt_1884)) / (ToNum(hitAt_1885) - ToNum(fallAt_1884))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1856)));
InvokeC(friends_828, "forEach", ref _mc3384[416], Fn((V _arrowThis3453, int _argc3445, V fr_3451, V i_3452, V _a3449, V _a3450, V[] _rest3446) => {
MC[] _mc3482 = _mc;
IC[] _ic3464 = _ic;
V c_3454 = default;
V sd_3455 = default;
double ph_3456 = 0;
V wetK_3457 = default;
V E_3458 = default;
V dx_3459 = default;
V dy_3460 = default;
V rot_3461 = default;
double u_3462 = 0;
double qh_3463 = 0;
c_3454 = GetC(fr_3451, "c", ref _ic3464[925]);
sd_3455 = GetC(fr_3451, "side", ref _ic3464[926]);
ph_3456 = (ToNum(i_3452) * 1.7);
wetK_3457 = (GetC(fr_3451, "in", ref _ic3464[927]) is var _t3465 && Truthy(_t3465) ? _t3465 : (GeN(k_1846, 0.3) ? V.True : V.False));
E_3458 = V.Undef;
dx_3459 = ((V)(0D));
dy_3460 = ((V)(0D));
rot_3461 = ((V)(0D));
u_3462 = (Truthy((hit_1894 is var _t3466 && !Truthy(_t3466) ? _t3466 : (IsFiniteV(GetC(fr_3451, "hitAt", ref _ic3464[929])) ? V.True : V.False))) ? ((ToNum(t_3376) - ToNum(GetC(fr_3451, "hitAt", ref _ic3464[928]))) / 1000D) : (-1D));
qh_3463 = (Truthy(hit_1894) ? ((ToNum(t_3376) - ToNum(hitAt_1885)) / 1000D) : (-1D));
if (((!(Truthy(hit_1894)) || (u_3462 < 0D)) || !(Truthy(GetC(fr_3451, "wetOn", ref _ic3464[930]))))) {
if (Truthy((hit_1894 is var _t3467 && !Truthy(_t3467) ? _t3467 : (!(Truthy(wetK_3457)) ? V.True : V.False)))) {
Call(laugh_1979, V.Undef, fr_3451, ((V)(qh_3463)), (E_3458 = NewObj(0).V), i_3452);
if ((qh_3463 < POP_1909)) {
Object_assign(E_3458, Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1857 - ToNum(GetC(fr_3451, "x", ref _ic3464[931]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3468 = default;
double hp_3469 = 0;
V lu_3470 = default;
brace_3468 = (Truthy(wetK_3457) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1894) ? (((CV_1904 >= 1D) && !(Truthy(GetC(fr_3451, "in", ref _ic3464[933])))) ? ((((ToNum(t_3376) - ToNum(hitAt_1885)) / 1000D) - HSTOP_1899) - CBR_1939) : (0.3 + ((ToNum(t_3376) - ToNum(GetC(fr_3451, "hitAt", ref _ic3464[932]))) / 1000D))) : (((CV_1904 >= 1D) && !(Truthy(GetC(fr_3451, "in", ref _ic3464[934])))) ? (-1D) : (((ToNum(t_3376) - ToNum(hitAt_1885)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3469 = Max(0D, FdLibm.Sin(((ts_3377 * 10D) + ph_3456)));
lu_3470 = (Truthy(((hit_1894 is var _t3471 && !Truthy(_t3471) ? _t3471 : ((CV_1904 > 0D) ? V.True : V.False)) is var _t3472 && !Truthy(_t3472) ? _t3472 : (!(Truthy(GetC(fr_3451, "in", ref _ic3464[935]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3376) - ToNum(hitAt_1885)) / 1000D) - HSTOP_1899) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3458 = Lit(ref _sh[162], _ln[162], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1857 - ToNum(GetC(fr_3451, "x", ref _ic3464[936]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1850 - ToNum(GetC(fr_3451, "x", ref _ic3464[937]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3470), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3378) - (ToNum(GetC(fr_3451, "y", ref _ic3464[938])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3470)) * (1D - ToNum(brace_3468))))), ((V)(((1D - ToNum(brace_3468)) * (1D - ToNum(lu_3470))))), ((V)(((1D - ToNum(brace_3468)) * (1D - ToNum(lu_3470))))), ((V)((((0.6 + (0.4 * ToNum(lu_3470))) * (1D - ToNum(brace_3468))) + (0.35 * ToNum(brace_3468))))), ((V)((0.95 * ToNum(brace_3468)))), ((V)((Truthy(GetC(fr_3451, "in", ref _ic3464[939])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3377 * 10D) + ph_3456)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3377 * 10D) + ph_3456)))))), ((V)((Truthy(GetC(fr_3451, "in", ref _ic3464[940])) ? 0D : (((9D * hp_3469) * (1D - ToNum(brace_3468))) * (1D - (0.7 * ToNum(lu_3470))))))), ((V)((((Truthy(GetC(fr_3451, "in", ref _ic3464[941])) ? (0.04 * FdLibm.Sin(((ts_3377 * 9D) + ph_3456))) : ((hp_3469 > 0.15) ? ((-0.08) * hp_3469) : ((0.12 * (0.15 - hp_3469)) / 0.15))) * (1D - ToNum(brace_3468))) + (0.2 * ToNum(brace_3468))))), ((V)((((Truthy(GetC(fr_3451, "in", ref _ic3464[942])) ? (6D * FdLibm.Sin(((ts_3377 * 7D) + ph_3456))) : 0D) * (1D - ToNum(brace_3468))) + ((9D * ToNum(sd_3455)) * ToNum(brace_3468))))));
}
} else {
if (Truthy(GetC(fr_3451, "in", ref _ic3464[943]))) {
E_3458 = Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3451, "knock", ref _ic3464[944]))) {
double F_3473 = 0;
double Hf_3474 = 0;
F_3473 = (0.55 + (0.45 * Min(1D, ToNum(k_1846))));
Hf_3474 = (80D + (220D * ToNum(k_1846)));
if ((u_3462 < F_3473)) {
double a_3475 = 0;
a_3475 = (u_3462 / F_3473);
dy_3460 = ((V)(((((-Hf_3474) * 4D) * a_3475) * (1D - a_3475))));
rot_3461 = ((V)(((16D * ToNum(sd_3455)) * FdLibm.Sin((a_3475 * System.Math.PI)))));
Object_assign(E_3458, Lit(ref _sh[164], _ln[164], ((V)(((a_3475 < 0.5) ? ((-0.24) * (1D - (2D * a_3475))) : ((-0.14) * ((2D * a_3475) - 1D))))), ((V)(((720D * a_3475) * ToNum(sd_3455)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3475 > 0.25) && (a_3475 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3462 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3462 * 30D)))))), ((V)(((a_3475 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3476 = 0;
q_3476 = (u_3462 - F_3473);
if (!(Truthy(GetC(fr_3451, "dunk", ref _ic3464[945])))) {
SetC(fr_3451, "dunk", ((V)(1D)), ref _ic3464[946]);
Call(land_1923, V.Undef, GetC(fr_3451, "x", ref _ic3464[947]), ((V)((WY_1856 + 2D))));
Call(land_1923, V.Undef, ((V)((ToNum(GetC(fr_3451, "x", ref _ic3464[948])) - 20D))), ((V)((WY_1856 + 4D))));
{
double j_3477 = 0;
j_3477 = 0D;
while (true) {
if (!((j_3477 < 10D))) break;
double a2_3479 = 0;
double sp_3480 = 0;
a2_3479 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1910, V.Undef)) - 0.5) * 2.2));
sp_3480 = (140D + (ToNum(Call(Rq_1910, V.Undef)) * 160D));
Call(spawn_1920, V.Undef, Add(GetC(fr_3451, "x", ref _ic3464[949]), ((V)((FdLibm.Cos(a2_3479) * 10D)))), ((V)((WY_1856 - 4D))), ((V)((FdLibm.Cos(a2_3479) * sp_3480))), ((V)((FdLibm.Sin(a2_3479) * sp_3480))), ((V)((2.5 + (ToNum(Call(Rq_1910, V.Undef)) * 3D)))), ((V)(((WY_1856 - 6D) + (ToNum(Call(Rq_1910, V.Undef)) * 20D)))));
j_3477++;
}
}
}
dy_3460 = ((V)(((q_3476 < 0.14) ? ((34D * q_3476) / 0.14) : (34D * Max(0D, (1D - ((q_3476 - 0.14) / 0.22)))))));
if ((q_3476 < 0.36)) {
Object_assign(E_3458, Lit(ref _sh[165], _ln[165], ((V)(((q_3476 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3476 < 0.5)) {
Object_assign(E_3458, Lit(ref _sh[166], _ln[166], ((V)(((0.15 * (0.5 - q_3476)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3476 < 1.05)) {
Call(shakeOff_1978, V.Undef, fr_3451, ((V)((q_3476 - 0.5))), E_3458);
} else {
Call(laugh_1979, V.Undef, fr_3451, ((V)((q_3476 - 1.05))), E_3458, i_3452);
}
}
}
}
} else {
if ((u_3462 < 0.12)) {
Object_assign(E_3458, Lit(ref _sh[167], _ln[167], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3455))))));
} else {
if ((u_3462 < 0.6)) {
Object_assign(E_3458, Lit(ref _sh[168], _ln[168], ((V)((0.28 * Max(0D, (1D - ((u_3462 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3455)) * (1D - ((u_3462 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3462 * 20D)))))));
} else {
if ((u_3462 < 1.15)) {
Call(shakeOff_1978, V.Undef, fr_3451, ((V)((u_3462 - 0.6))), E_3458);
} else {
Call(laugh_1979, V.Undef, fr_3451, ((V)((u_3462 - 1.15))), E_3458, i_3452);
}
}
}
}
InvokeC(GetK(rings_1873, (GetC(fr_3451, "ri", ref _ic3464[950]) is var _t3481 && Truthy(_t3481) ? _t3481 : ((V)(1D)))), "setAttribute", ref _mc3482[407], ((V)("opacity")), ((V)((LtN(dy_3460, (-12D)) ? 0D : 0.85))));
} else {
double pw_3483 = 0;
E_3458 = Lit(ref _sh[169], _ln[169], ((V)(Max(0D, (1D - (Max(0D, (u_3462 - 2D)) * 0.3))))));
if (Truthy(BIG_1880)) {
double D2_3484 = 0;
double GU_3485 = 0;
D2_3484 = (ToNum(sd_3455) * 34D);
GU_3485 = Max(1.2, (((CD_1941 - CR1_1938) + 0.06) + 0.45));
if ((u_3462 < 0.35)) {
double a_3486 = 0;
double e_3487 = 0;
a_3486 = (u_3462 / 0.35);
e_3487 = (1D - ((1D - a_3486) * (1D - a_3486)));
dx_3459 = ((V)((D2_3484 * e_3487)));
dy_3460 = ((V)(((-26D) * FdLibm.Sin((a_3486 * System.Math.PI)))));
rot_3461 = ((V)(((ToNum(sd_3455) * 86D) * e_3487)));
Object_assign(E_3458, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3462 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3462 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3462 < GU_3485)) {
double q_3488 = 0;
q_3488 = (u_3462 - 0.35);
dx_3459 = ((V)(D2_3484));
rot_3461 = ((V)((ToNum(sd_3455) * (86D + ((7D * FdLibm.Exp(((-q_3488) * 9D))) * FdLibm.Cos((q_3488 * 30D)))))));
Object_assign(E_3458, Lit(ref _sh[171], _ln[171], ((V)(((q_3488 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3488 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3488 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3488 * 3D))))), ((V)(0.05))));
} else {
if ((u_3462 < (GU_3485 + 0.35))) {
double a_3489 = 0;
double e_3490 = 0;
a_3489 = ((u_3462 - GU_3485) / 0.35);
e_3490 = ((a_3489 * a_3489) * (3D - (2D * a_3489)));
dx_3459 = ((V)(D2_3484));
rot_3461 = ((V)(((ToNum(sd_3455) * 86D) * (1D - e_3490))));
dy_3460 = ((V)(((-20D) * FdLibm.Sin((a_3489 * System.Math.PI)))));
Object_assign(E_3458, Lit(ref _sh[172], _ln[172], ((V)(0.5)), ((V)((120D + (50D * a_3489)))), ((V)((120D + (50D * a_3489)))), ((V)(((a_3489 < 0.5) ? (-0.1) : (0.12 * (1D - a_3489)))))));
} else {
if ((u_3462 < (GU_3485 + 0.9))) {
dx_3459 = ((V)(D2_3484));
Call(shakeOff_1978, V.Undef, fr_3451, ((V)(((u_3462 - GU_3485) - 0.35))), E_3458);
} else {
dx_3459 = ((V)(D2_3484));
Call(laugh_1979, V.Undef, fr_3451, ((V)(((u_3462 - GU_3485) - 0.9))), E_3458, i_3452);
if (!(Truthy(GetC(fr_3451, "said", ref _ic3464[951])))) {
SetC(fr_3451, "said", ((V)(1D)), ref _ic3464[952]);
InvokeC(BIGs_1893, "say", ref _mc3482[408], Add(GetC(fr_3451, "x", ref _ic3464[953]), ((V)(D2_3484))), ((V)((ToNum(GetC(fr_3451, "y", ref _ic3464[954])) - 150D))), ((V)((Truthy(i_3452) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3451, "knock", ref _ic3464[955]))) {
double F_3491 = 0;
double D2_3492 = 0;
F_3491 = 0.5;
D2_3492 = (ToNum(sd_3455) * (20D + (40D * ToNum(k_1846))));
if ((u_3462 < F_3491)) {
double a_3493 = 0;
a_3493 = (u_3462 / F_3491);
dx_3459 = ((V)((D2_3492 * (1D - ((1D - a_3493) * (1D - a_3493))))));
dy_3460 = ((V)(((((-(30D + (30D * ToNum(k_1846)))) * 4D) * a_3493) * (1D - a_3493))));
rot_3461 = ((V)(((ToNum(sd_3455) * 22D) * FdLibm.Sin((a_3493 * System.Math.PI)))));
Object_assign(E_3458, Lit(ref _sh[173], _ln[173], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3462 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3462 * 35D)))))), ((V)(((ToNum(sd_3455) * 260D) * a_3493))), ((V)((-0.3)))));
} else {
double q_3494 = 0;
q_3494 = (u_3462 - F_3491);
dx_3459 = ((V)(D2_3492));
if ((q_3494 < 0.45)) {
Object_assign(E_3458, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3494) * 9D))) * FdLibm.Cos((q_3494 * 30D))) + 0.04))), ((V)(((ToNum(sd_3455) * 260D) * Max(0D, (1D - (q_3494 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3494 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3494 < 1D)) {
double g_3495 = 0;
g_3495 = (q_3494 - 0.45);
Object_assign(E_3458, ((g_3495 < 0.15) ? Lit(ref _sh[175], _ln[175], ((V)((1D - (g_3495 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3495 < 0.42) ? Lit(ref _sh[176], _ln[176], ((V)((20D * FdLibm.Sin((((g_3495 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[177], _ln[177], ((V)((0.18 * (1D - ((g_3495 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3494 < 1.55)) {
Call(shakeOff_1978, V.Undef, fr_3451, ((V)((q_3494 - 1D))), E_3458);
} else {
Call(laugh_1979, V.Undef, fr_3451, ((V)((q_3494 - 1.55))), E_3458, i_3452);
}
}
}
}
} else {
double D2_3496 = 0;
D2_3496 = (ToNum(sd_3455) * (10D + (14D * ToNum(k_1846))));
if ((u_3462 < 0.1)) {
dx_3459 = ((V)((((D2_3496 * 0.4) * u_3462) / 0.1)));
Object_assign(E_3458, Lit(ref _sh[178], _ln[178], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3455))))));
} else {
if ((u_3462 < 0.6)) {
double a_3497 = 0;
a_3497 = ((u_3462 - 0.1) / 0.5);
dx_3459 = ((V)((D2_3496 * (0.4 + (0.6 * (1D - ((1D - a_3497) * (1D - a_3497))))))));
Object_assign(E_3458, Lit(ref _sh[179], _ln[179], ((V)((8D * FdLibm.Sin((Min(1D, (a_3497 * 1.6)) * System.Math.PI))))), ((V)(((a_3497 < 0.3) ? (-0.12) : (0.1 * (1D - a_3497))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3455)) * (1D - a_3497)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3462 < 1.15)) {
dx_3459 = ((V)(D2_3496));
Call(shakeOff_1978, V.Undef, fr_3451, ((V)((u_3462 - 0.6))), E_3458);
} else {
dx_3459 = ((V)(D2_3496));
Call(laugh_1979, V.Undef, fr_3451, ((V)((u_3462 - 1.15))), E_3458, i_3452);
}
}
}
}
}
pw_3483 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3462 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1846))));
Call(at_1891, V.Undef, GetC(fr_3451, "pud", ref _ic3464[956]), Add(GetC(fr_3451, "x", ref _ic3464[957]), ((V)((ToNum(dx_3459) * 0.5)))), Add(GetC(fr_3451, "y", ref _ic3464[958]), ((V)(2D))), ((V)(((8D + (34D * pw_3483)) / 50D))), ((V)(((2D + (6D * pw_3483)) / 10D))));
}
}
if (Truthy(((GetC(fr_3451, "wetOn", ref _ic3464[959]) is var _t3498 && !Truthy(_t3498) ? _t3498 : ((u_3462 >= 0D) ? V.True : V.False)) is var _t3499 && !Truthy(_t3499) ? _t3499 : ((CV_1904 < 1D) ? V.True : V.False)))) {
V w2_3500 = default;
w2_3500 = Call(cl_18, V.Undef, ((V)((u_3462 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3451, "slap", ref _ic3464[960]), "setAttribute", ref _mc3482[409], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3500))) * ((u_3462 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3451, "slap", ref _ic3464[963]), "setAttribute", ref _mc3482[410], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3451, "x", ref _ic3464[961]), dx_3459))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3451, "y", ref _ic3464[962]), dy_3460)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3500))))))).S(")").End())));
}
{
V PR_3501 = default;
PR_3501 = InvokeC(pre_1892, "friend", ref _mc3482[411], fr_3451, i_3452, t_3376, dt_3375);
if (Truthy(PR_3501)) {
V w_3502 = default;
V M_3503 = default;
w_3502 = GetC(PR_3501, "w", ref _ic3464[964]);
M_3503 = NewObj(0).V;
{
foreach (V _k3504 in ForInKeys(GetC(PR_3501, "E", ref _ic3464[965]))) {
V kk_3505 = default;
kk_3505 = _k3504;
SetK(M_3503, kk_3505, ((V)((ToNum(GetK(GetC(PR_3501, "E", ref _ic3464[966]), kk_3505)) * (1D - ToNum(w_3502))))));
}
}
{
foreach (V _k3506 in ForInKeys(E_3458)) {
V kk_3507 = default;
kk_3507 = _k3506;
SetK(M_3503, kk_3507, Add((GetK(M_3503, kk_3507) is var _t3508 && Truthy(_t3508) ? _t3508 : ((V)(0D))), ((V)((ToNum(GetK(E_3458, kk_3507)) * ToNum(w_3502))))));
}
}
E_3458 = M_3503;
dx_3459 = Call(lerp_19, V.Undef, GetC(PR_3501, "dx", ref _ic3464[967]), dx_3459, w_3502);
dy_3460 = Call(lerp_19, V.Undef, GetC(PR_3501, "dy", ref _ic3464[968]), dy_3460, w_3502);
rot_3461 = Call(lerp_19, V.Undef, GetC(PR_3501, "rot", ref _ic3464[969]), rot_3461, w_3502);
}
}
if (Truthy((BIGs_1893 is var _t3509 && !Truthy(_t3509) ? _t3509 : InvokeC(BIGs_1893, "own", ref _mc3482[412], fr_3451, t_3376)))) {
return default;
}
SetC(fr_3451, "dx", dx_3459, ref _ic3464[970]);
InvokeC(c_3454, "pose", ref _mc3482[413], E_3458);
InvokeC(c_3454, "rot", ref _mc3482[414], rot_3461, ((V)(50D)), ((V)(92D)));
InvokeC(c_3454, "set", ref _mc3482[415], Add(GetC(fr_3451, "x", ref _ic3464[971]), dx_3459), Add(GetC(fr_3451, "y", ref _ic3464[972]), dy_3460), GetC(fr_3451, "size", ref _ic3464[973]));
return default;
}, 2, "", true));
if (Truthy(((hit_1894 is var _t3510 && !Truthy(_t3510) ? _t3510 : (((ToNum(t_3376) - ToNum(hitAt_1885)) > Max(3300D, ((POP_1909 + ((CV_1904 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3511 && !Truthy(_t3511) ? _t3511 : (!(Truthy(GetC(st_833, "done", ref _ic3390[974]))) ? V.True : V.False)))) {
SetC(st_833, "done", ((V)(1D)), ref _ic3390[975]);
Call(pace_838, V.Undef, ((V)(6D)), ((V)(2D)));
InvokeC(ctx_736, "finish", ref _mc3384[417], Lit(ref _sh[180], _ln[180], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1847))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_833, "top", ref _ic3390[976])))).S(" \u00b7 ").V(GetC(st_833, "boosts", ref _ic3390[977])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__855, V.Undef, dt_3375, t_3376);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_853 = Fn((V _self3512, int _argc3513, V dt_3519, V t_3520, V _a3517, V _a3518, V[] _rest3514) => {
MC[] _mc3533 = _mc;
IC[] _ic3532 = _ic;
V fly_3521 = default;
V fk_3522 = default;
V A_3523 = default;
V B_3524 = default;
Tup ct_3525 = default;
double sx_3526 = 0;
double sy_3527 = 0;
Tup cam_3528 = default;
V zz_3529 = default;
V tr_3530 = default;
V gv_3531 = default;
if (_self3512.IsNullish) _self3512 = GlobalV;
fly_3521 = (SEqS(GetC(st_833, "phase", ref _ic3532[978]), "fly") ? V.True : V.False);
fk_3522 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "v", ref _ic3532[979])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_833, "z", ((V)(Z0_826)), ref _ic3532[980]);
SetC(st_833, "lc", ((V)(0D)), ref _ic3532[981]);
if (!(Truthy(fly_3521))) {
SetC(st_833, "sc", GetC(st_833, "s", ref _ic3532[982]), ref _ic3532[983]);
} else {
SetC(st_833, "sc", Call(lerp_19, V.Undef, GetC(st_833, "sc", ref _ic3532[984]), ((V)((LEN_47 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3519)) * 3D)))))), ref _ic3532[985]);
}
A_3523 = (Truthy(fly_3521) ? C0_822 : RIDE0_824);
B_3524 = (Truthy(fly_3521) ? C1_823 : RIDE1_825);
ct_3525 = new Tup(Call(lerp_19, V.Undef, GetI(A_3523, 0), GetI(B_3524, 0), fk_3522), Call(lerp_19, V.Undef, GetI(A_3523, 1), GetI(B_3524, 1), fk_3522));
SetC(st_833, "cx", Call(lerp_19, V.Undef, GetC(st_833, "cx", ref _ic3532[986]), ct_3525.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3519)) * 2.5)))))), ref _ic3532[987]);
SetC(st_833, "cy", Call(lerp_19, V.Undef, GetC(st_833, "cy", ref _ic3532[988]), ct_3525.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3519)) * 2.5)))))), ref _ic3532[989]);
sx_3526 = 0D;
sy_3527 = 0D;
if (GtN(GetC(st_833, "shake", ref _ic3532[990]), 0.2)) {
sx_3526 = (((ToNum(InvokeC(GV("Math", ref _ic3532[991]), "random", ref _mc3533[418])) - 0.5) * 2D) * ToNum(GetC(st_833, "shake", ref _ic3532[992])));
sy_3527 = (((ToNum(InvokeC(GV("Math", ref _ic3532[993]), "random", ref _mc3533[419])) - 0.5) * 2D) * ToNum(GetC(st_833, "shake", ref _ic3532[994])));
OpSetC(st_833, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3519)) * 7D)))), ref _ic3532[995]);
}
if (((SEqS(GetC(st_833, "phase", ref _ic3532[996]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3532[997]), "ramp")) && GtN(GetC(st_833, "v", ref _ic3532[998]), 62D))) {
double a_3534 = 0;
a_3534 = (((ToNum(GetC(st_833, "v", ref _ic3532[999])) - 62D) / 45D) * 1.4);
sx_3526 = (sx_3526 + ((ToNum(InvokeC(GV("Math", ref _ic3532[1000]), "random", ref _mc3533[420])) - 0.5) * a_3534));
sy_3527 = (sy_3527 + ((ToNum(InvokeC(GV("Math", ref _ic3532[1001]), "random", ref _mc3533[421])) - 0.5) * a_3534));
}
SetC(st_833, "hc", Call(lerp_19, V.Undef, (GetC(st_833, "hc", ref _ic3532[1002]) is var _t3535 && Truthy(_t3535) ? _t3535 : ((V)(0D))), ((V)((SEqS(GetC(st_833, "phase", ref _ic3532[1004]), "ride") ? (0.7 * ToNum(GetC(st_833, "ha", ref _ic3532[1003]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3519)) * 12D)))))), ref _ic3532[1005]);
cam_3528 = CallT(Wp_29, V.Undef, GetC(st_833, "sc", ref _ic3532[1006]), GetC(st_833, "lc", ref _ic3532[1007]), Add(((V)((ToNum(Call(HS_62, V.Undef, GetC(st_833, "sc", ref _ic3532[1008]))) - (0.15 * SH_50)))), GetC(st_833, "hc", ref _ic3532[1009])));
SetC(st_833, "tx", ((V)((ToNum(Add(GetC(st_833, "cx", ref _ic3532[1010]), ((V)(sx_3526)))) - (ToNum(GetC(st_833, "z", ref _ic3532[1011])) * ToNum(cam_3528.Get(0)))))), ref _ic3532[1012]);
SetC(st_833, "ty", ((V)((ToNum(Add(GetC(st_833, "cy", ref _ic3532[1013]), ((V)(sy_3527)))) - (ToNum(GetC(st_833, "z", ref _ic3532[1014])) * ToNum(cam_3528.Get(1)))))), ref _ic3532[1015]);
zz_3529 = InvokeC(GetC(st_833, "z", ref _ic3532[1016]), "toFixed", ref _mc3533[422], ((V)(5D)));
tr_3530 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3529).S(" 0 0 ").V(zz_3529).S(" ").V(Call(r2_20, V.Undef, GetC(st_833, "tx", ref _ic3532[1017]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_833, "ty", ref _ic3532[1018]))).S(")").End()));
InvokeC(wB_748, "setAttribute", ref _mc3533[423], ((V)("transform")), tr_3530);
InvokeC(wF_757, "setAttribute", ref _mc3533[424], ((V)("transform")), tr_3530);
InvokeC(wL_743, "setAttribute", ref _mc3533[425], ((V)("transform")), tr_3530);
gv_3531 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_62, V.Undef, GetC(st_833, "sc", ref _ic3532[1019]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3531, GetC(st_833, "gv", ref _ic3532[1020]))) {
SetC(st_833, "gv", gv_3531, ref _ic3532[1021]);
SetC(GetC(skyR_747, "style", ref _ic3532[1022]), "display", ((V)((GeN(gv_3531, 1D) ? "none" : ""))), ref _ic3532[1023]);
InvokeC(skyR_747, "setAttribute", ref _mc3533[426], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3531))))));
SetC(GetC(wL_743, "style", ref _ic3532[1024]), "display", ((V)((LeN(gv_3531, 0D) ? "none" : ""))), ref _ic3532[1025]);
SetC(GetC(gLawnNear_762, "style", ref _ic3532[1026]), "display", ((V)((LeN(gv_3531, 0D) ? "none" : ""))), ref _ic3532[1027]);
InvokeC(gLawnNear_762, "setAttribute", ref _mc3533[427], ((V)("opacity")), gv_3531);
}
Call(ensure_790, V.Undef, GetC(st_833, "sc", ref _ic3532[1028]), GetC(st_833, "z", ref _ic3532[1029]));
Call(feed_798, V.Undef, GetC(st_833, "sc", ref _ic3532[1030]), GetC(st_833, "z", ref _ic3532[1031]));
return default;
}, 2, "camera", false);
place_854 = Fn((V _self3536, int _argc3537, V t_3543, V dt_3544, V _a3541, V _a3542, V[] _rest3538) => {
MC[] _mc3553 = _mc;
IC[] _ic3552 = _ic;
V gh_3545 = default;
V gp_3546 = default;
double air_3547 = 0;
V ride_3548 = default;
double bob_3549 = 0;
Tup p_3550 = default;
double nI_3551 = 0;
if (_self3536.IsNullish) _self3536 = GlobalV;
gh_3545 = (SEqS(GetC(st_833, "phase", ref _ic3552[1035]), "fly") ? (LtN(GetC(st_833, "s", ref _ic3552[1033]), LEN_47) ? Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3552[1032])) : ((V)(0D))) : Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3552[1034])));
gp_3546 = Call(Wp_29, V.Undef, GetC(st_833, "s", ref _ic3552[1036]), GetC(st_833, "l", ref _ic3552[1037]), gh_3545);
air_3547 = (ToNum(GetC(st_833, "h", ref _ic3552[1038])) - ToNum(gh_3545));
InvokeC(meSh_767, "setAttribute", ref _mc3553[428], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3546)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3552[1039])).S(") scale(").V(Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)((1D - (air_3547 / 300D)))), ((V)(0.5)), ((V)(1D))))).S(" 1)").End())));
InvokeC(meSh_767, "setAttribute", ref _mc3553[429], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3547 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
riderD_769 = Add(CallT(Wp_29, V.Undef, GetC(st_833, "s", ref _ic3552[1040]), GetC(st_833, "l", ref _ic3552[1041]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3554 in new JsIter(stands_768)) {
V o_3555 = default;
o_3555 = _k3554;
V fr_3556 = default;
fr_3556 = (Gt(GetC(o_3555, "d", ref _ic3552[1042]), riderD_769) ? V.True : V.False);
if (!SEq(fr_3556, GetC(o_3555, "fr", ref _ic3552[1043]))) {
Call(sortIn_770, V.Undef, o_3555, fr_3556);
}
}
}
ride_3548 = ((SEqS(GetC(st_833, "phase", ref _ic3552[1044]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3552[1045]), "ramp")) ? V.True : V.False);
bob_3549 = (Truthy((ride_3548 is var _t3557 && !Truthy(_t3557) ? _t3557 : (LeN(GetC(st_833, "ha", ref _ic3552[1047]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3543) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "v", ref _ic3552[1046])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3550 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic3552[1048]), GetC(st_833, "l", ref _ic3552[1049]), GetC(st_833, "h", ref _ic3552[1050]));
InvokeC(me_821, "set", ref _mc3553[430], p_3550.Get(0), Add(p_3550.Get(1), ((V)(((5D + bob_3549) * ToNum(GetC(st_833, "z", ref _ic3552[1051])))))), ((V)((K_54 * ToNum(GetC(st_833, "z", ref _ic3552[1052]))))));
InvokeC(me_821, "rot", ref _mc3553[431], (SEqS(GetC(st_833, "phase", ref _ic3552[1060]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_833, "vh", ref _ic3552[1053]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_833, "phase", ref _ic3552[1059]), "ramp") ? (((-(ToNum(Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3552[1054]))) - SH_50)) / RH_49) * 16D) : (((SEqS(GetC(st_833, "phase", ref _ic3552[1056]), "ride") && GtN(GetC(st_833, "s", ref _ic3552[1057]), SD0_56)) && LtN(GetC(st_833, "s", ref _ic3552[1058]), DS1_61)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_833, "s", ref _ic3552[1055])) - SD0_56)) / (DS1_61 - SD0_56)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_833, "phase", ref _ic3552[1061]), "fly") && GeN(GetC(st_833, "lipV", ref _ic3552[1062]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3548 is var _t3558 && !Truthy(_t3558) ? _t3558 : (LeN(GetC(st_833, "ha", ref _ic3552[1063]), 1D) ? V.True : V.False)) is var _t3559 && !Truthy(_t3559) ? _t3559 : (GtN(GetC(st_833, "v", ref _ic3552[1064]), 42D) ? V.True : V.False)))) {
OpSetC(st_833, "trail", 1, dt_3544, ref _ic3552[1065]);
if (LeN(GetC(st_833, "trail", ref _ic3552[1066]), 0D)) {
Tup q_3560 = default;
SetC(st_833, "trail", ((V)((GtN(GetC(st_833, "v", ref _ic3552[1068]), 85D) ? 0.045 : (GtN(GetC(st_833, "v", ref _ic3552[1067]), 65D) ? 0.056 : 0.07)))), ref _ic3552[1069]);
q_3560 = CallT(scr_834, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic3552[1070])) - 14D))), GetC(st_833, "l", ref _ic3552[1071]), GetC(st_833, "h", ref _ic3552[1072]));
Invoke(ctx_736, "burst", q_3560.Get(0), ((V)((ToNum(q_3560.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_833, "v", ref _ic3552[1073]), 80D) ? 1D : 0D)) + (GtN((GetC(st_833, "nitro", ref _ic3552[1074]) is var _t3561 && Truthy(_t3561) ? _t3561 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[181], _ln[181], ((V)((60D + (ToNum(GetC(st_833, "v", ref _ic3552[1075])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
nI_3551 = (Truthy(ride_3548) ? (ToNum((GetC(st_833, "nitro", ref _ic3552[1076]) is var _t3562 && Truthy(_t3562) ? _t3562 : ((V)(0D)))) * ToNum((GetC(st_833, "nk", ref _ic3552[1077]) is var _t3563 && Truthy(_t3563) ? _t3563 : ((V)(0D))))) : 0D);
if ((nI_3551 > 0.02)) {
V nO_3564 = default;
if (!(Truthy(GetC(st_833, "nS", ref _ic3552[1078])))) {
SetC(st_833, "nS", Arr(), ref _ic3552[1079]);
}
while (LtN(GetLen(GetC(st_833, "nS", ref _ic3552[1080])), 9D)) {
PushC(GetC(st_833, "nS", ref _ic3552[1085]), ref _mc3553[435], Lit(ref _sh[182], _ln[182], Add(Add(GetC(st_833, "s", ref _ic3552[1081]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3552[1082]), "random", ref _mc3553[432])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3552[1083]), "random", ref _mc3553[433])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3552[1084]), "random", ref _mc3553[434])) * 90D))))));
}
nO_3564 = Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3551 * 1.6))))));
InvokeC(GetC(st_833, "nS", ref _ic3552[1107]), "forEach", ref _mc3553[440], Fn((V _arrowThis3573, int _argc3565, V q_3571, V i_3572, V _a3569, V _a3570, V[] _rest3566) => {
MC[] _mc3579 = _mc;
IC[] _ic3578 = _ic;
Tup a_3574 = default;
Tup b_3575 = default;
double ex_3576 = 0;
double ey_3577 = 0;
OpSetC(q_3571, "s", 1, ((V)((((ToNum(GetC(st_833, "v", ref _ic3578[1086])) * KV_40) * 0.9) * ToNum(dt_3544)))), ref _ic3578[1087]);
if ((LtN(GetC(q_3571, "s", ref _ic3578[1088]), (ToNum(GetC(st_833, "s", ref _ic3578[1089])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3571, "l", ref _ic3578[1090])) - ToNum(GetC(st_833, "l", ref _ic3578[1091])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3571, "s", ref _ic3578[1092])) - ToNum(GetC(st_833, "s", ref _ic3578[1093])))) < 60D)))) {
SetC(q_3571, "s", Add(Add(GetC(st_833, "s", ref _ic3578[1094]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3578[1095]), "random", ref _mc3579[436])) * 450D)))), ref _ic3578[1096]);
SetC(q_3571, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3578[1097]), "random", ref _mc3579[437])) * 2D) - 1D) * 0.92))), ref _ic3578[1098]);
}
a_3574 = CallT(scr_834, V.Undef, GetC(q_3571, "s", ref _ic3578[1099]), GetC(q_3571, "l", ref _ic3578[1100]), Add(Call(HS_62, V.Undef, GetC(q_3571, "s", ref _ic3578[1101])), ((V)(1D))));
b_3575 = CallT(scr_834, V.Undef, Add(GetC(q_3571, "s", ref _ic3578[1102]), ((V)((ToNum(GetC(q_3571, "n", ref _ic3578[1103])) * (0.6 + nI_3551))))), GetC(q_3571, "l", ref _ic3578[1104]), Add(Call(HS_62, V.Undef, Add(GetC(q_3571, "s", ref _ic3578[1105]), GetC(q_3571, "n", ref _ic3578[1106]))), ((V)(1D))));
ex_3576 = (ToNum(b_3575.Get(0)) - ToNum(a_3574.Get(0)));
ey_3577 = (ToNum(b_3575.Get(1)) - ToNum(a_3574.Get(1)));
InvokeC(GetK(nStreak_813, i_3572), "setAttribute", ref _mc3579[438], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, a_3574.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3574.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ey_3577, ex_3576) * 57.2958))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((Hypot(ex_3576, ey_3577) / 100D))))).S(" 1)").End())));
InvokeC(GetK(nStreak_813, i_3572), "setAttribute", ref _mc3579[439], ((V)("opacity")), nO_3564);
return default;
}, 2, "", true));
SetC(st_833, "nOn", ((V)(1D)), ref _ic3552[1108]);
} else {
if (Truthy(GetC(st_833, "nOn", ref _ic3552[1109]))) {
SetC(st_833, "nOn", ((V)(0D)), ref _ic3552[1110]);
InvokeC(nStreak_813, "forEach", ref _mc3553[442], Fn((V _arrowThis3587, int _argc3580, V e_3586, V _a3583, V _a3584, V _a3585, V[] _rest3581) => {
MC[] _mc3588 = _mc;
return InvokeC(e_3586, "setAttribute", ref _mc3588[441], ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
}
if (Truthy((ride_3548 is var _t3589 && !Truthy(_t3589) ? _t3589 : (GtN(GetC(st_833, "boostT", ref _ic3552[1111]), 0D) ? V.True : V.False)))) {
OpSetC(st_833, "sparkT", 1, dt_3544, ref _ic3552[1112]);
if (LeN(GetC(st_833, "sparkT", ref _ic3552[1113]), 0D)) {
Tup q_3590 = default;
SetC(st_833, "sparkT", ((V)(0.05)), ref _ic3552[1114]);
q_3590 = CallT(scr_834, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic3552[1115])) - 10D))), GetC(st_833, "l", ref _ic3552[1116]), Add(GetC(st_833, "h", ref _ic3552[1117]), ((V)(20D))));
Invoke(ctx_736, "burst", q_3590.Get(0), q_3590.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[183], _ln[183], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__855 = Fn((V _self3591, int _argc3592, V dt_3598, V t_3599, V _a3596, V _a3597, V[] _rest3593) => {
MC[] _mc3607 = _mc;
IC[] _ic3606 = _ic;
V v_3600 = default;
V go_3601 = default;
V sk_3602 = default;
double spd_3603 = 0;
double n_3604 = 0;
Tup me0_3605 = default;
if (_self3591.IsNullish) _self3591 = GlobalV;
v_3600 = GetC(st_833, "v", ref _ic3606[1118]);
Call(meter_812, V.Undef, v_3600);
SetC(GetC(hud_766, "style", ref _ic3606[1120]), "opacity", ((V)((SEqS(GetC(st_833, "phase", ref _ic3606[1119]), "ready") ? 0D : 1D))), ref _ic3606[1121]);
if ((SEqS(GetC(st_833, "phase", ref _ic3606[1122]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3606[1123]), "ramp"))) {
InvokeC(ctx_736, "timer", ref _mc3607[443], ((V)(JsStrBuf.Begin().N(Max(0D, (System.Math.Ceiling(((LEN_47 - ToNum(GetC(st_833, "s", ref _ic3606[1124]))) / 144D)) * 10D))).S(" m").End())));
} else {
if ((SEqS(GetC(st_833, "phase", ref _ic3606[1125]), "ready") || SEqS(GetC(st_833, "phase", ref _ic3606[1126]), "pool"))) {
InvokeC(ctx_736, "timer", ref _mc3607[444], ((V)("")));
}
}
if (SEqS(GetC(st_833, "phase", ref _ic3606[1127]), "pool")) {
return default;
}
go_3601 = (((SEqS(GetC(st_833, "phase", ref _ic3606[1128]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3606[1129]), "ramp")) || SEqS(GetC(st_833, "phase", ref _ic3606[1130]), "fly")) ? V.True : V.False);
sk_3602 = (Truthy(go_3601) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3600) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3603 = (((ToNum(v_3600) * KV_40) * ToNum(GetC(st_833, "z", ref _ic3606[1131]))) * 1.7);
n_3604 = Round((6D + (12D * ToNum(sk_3602))));
me0_3605 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic3606[1132]), GetC(st_833, "l", ref _ic3606[1133]), Add(GetC(st_833, "h", ref _ic3606[1134]), ((V)(30D))));
InvokeC(lines_815, "forEach", ref _mc3607[452], Fn((V _arrowThis3616, int _argc3608, V q_3614, V i_3615, V _a3612, V _a3613, V[] _rest3609) => {
MC[] _mc3620 = _mc;
IC[] _ic3619 = _ic;
V on_3617 = default;
double len_3618 = 0;
on_3617 = ((LtN(i_3615, n_3604) && GtN(sk_3602, 0D)) ? V.True : V.False);
OpSetC(q_3614, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3603) * ToNum(dt_3598)) * ToNum(GetC(q_3614, "n", ref _ic3619[1135]))))), ref _ic3619[1136]);
OpSetC(q_3614, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3603) * ToNum(dt_3598)) * ToNum(GetC(q_3614, "n", ref _ic3619[1137]))))), ref _ic3619[1138]);
if ((((LtN(GetC(q_3614, "x", ref _ic3619[1139]), (-120D)) || LtN(GetC(q_3614, "y", ref _ic3619[1140]), (-120D))) || Gt(GetC(q_3614, "x", ref _ic3619[1141]), Add(W_739, ((V)(200D))))) || Gt(GetC(q_3614, "y", ref _ic3619[1142]), Add(H_740, ((V)(200D)))))) {
if (Truthy(GetC(q_3614, "near", ref _ic3619[1143]))) {
SetC(q_3614, "x", Add(Add(me0_3605.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3619[1144]), "random", ref _mc3620[445])) * 160D)))), ref _ic3619[1145]);
SetC(q_3614, "y", ((V)(((ToNum(me0_3605.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3619[1146]), "random", ref _mc3620[446])) * 80D)))), ref _ic3619[1147]);
} else {
SetC(q_3614, "x", ((V)((ToNum(W_739) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3619[1148]), "random", ref _mc3620[447])) * 0.9))))), ref _ic3619[1149]);
SetC(q_3614, "y", ((V)((ToNum(H_740) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3619[1150]), "random", ref _mc3620[448])) * 1.05))))), ref _ic3619[1151]);
if (((Lt(GetC(q_3614, "x", ref _ic3619[1152]), W_739) && Lt(GetC(q_3614, "y", ref _ic3619[1153]), H_740)) && LtN(InvokeC(GV("Math", ref _ic3619[1154]), "random", ref _mc3620[449]), 0.6))) {
SetC(q_3614, "x", Add(W_739, ((V)(20D))), ref _ic3619[1155]);
}
}
}
len_3618 = ((24D + (120D * ToNum(sk_3602))) * ToNum(GetC(q_3614, "n", ref _ic3619[1156])));
InvokeC(GetC(q_3614, "e", ref _ic3619[1159]), "setAttribute", ref _mc3620[450], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3614, "x", ref _ic3619[1157]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3614, "y", ref _ic3619[1158]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3618))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3618))))).End())));
InvokeC(GetC(q_3614, "e", ref _ic3619[1161]), "setAttribute", ref _mc3620[451], ((V)("opacity")), (Truthy(on_3617) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3614, "near", ref _ic3619[1160])) ? 0.85 : 0.6) * ToNum(sk_3602))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3621 = default;
V NOTUBE_3622 = default;
mk0_3621 = GetC(ctx_736, "creature", ref _ic3623[1162]);
NOTUBE_3622 = Fn((V _arrowThis3631, int _argc3624, V I_3630, V _a3627, V _a3628, V _a3629, V[] _rest3625) => {
IC[] _ic3638 = _ic;
V D_3632 = default;
V SMf_3633 = default;
double RT_3634 = 0;
V kx_3635 = default;
double pawY_3636 = 0;
V last_3637 = default;
D_3632 = (I_3630 is var _t3639 && !Truthy(_t3639) ? _t3639 : GetC(I_3630, "D", ref _ic3638[1163]));
if (Truthy((((!(Truthy(D_3632)) || !(Truthy(GetC(D_3632, "arms", ref _ic3638[1164])))) ? V.True : V.False) is var _t3640 && Truthy(_t3640) ? _t3640 : GetC(D_3632, "wing", ref _ic3638[1165])))) {
return V.Null;
}
SMf_3633 = Fn((V _arrowThis3648, int _argc3641, V x_3647, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
x_3647 = ((V)(Max(0D, Min(1D, ToNum(x_3647)))));
return ((V)(((ToNum(x_3647) * ToNum(x_3647)) * (3D - (2D * ToNum(x_3647))))));
return default;
}, 1, "", true);
RT_3634 = 7.2;
kx_3635 = (Truthy(GetC(I_3630, "mapHand", ref _ic3638[1169])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3632, "arms", ref _ic3638[1166]), 0), "e", ref _ic3638[1167]), 0)))) / 18D)))) : (GetC(I_3630, "hkx", ref _ic3638[1168]) is var _t3649 && Truthy(_t3649) ? _t3649 : ((V)(1D))));
pawY_3636 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3632, "arms", ref _ic3638[1170]), 0), "e", ref _ic3638[1171]), 1), GetI(GetC(GetI(GetC(D_3632, "arms", ref _ic3638[1172]), 1), "e", ref _ic3638[1173]), 1))) / 2D);
last_3637 = NewObj(0).V;
return Fn((V _arrowThis3657, int _argc3650, V p_3656, V _a3653, V _a3654, V _a3655, V[] _rest3651) => {
MC[] _mc3670 = _mc;
IC[] _ic3659 = _ic;
V LP_3658 = default;
if (Truthy((GetC(I_3630, "E", ref _ic3659[1174]) is var _t3660 && !Truthy(_t3660) ? _t3660 : GetC(GetC(I_3630, "E", ref _ic3659[1175]), "armT", ref _ic3659[1176])))) {
InvokeC(GetC(GetC(I_3630, "E", ref _ic3659[1181]), "armT", ref _ic3659[1182]), "forEach", ref _mc3670[453], Fn((V _arrowThis3668, int _argc3661, V e_3667, V _a3664, V _a3665, V _a3666, V[] _rest3662) => {
IC[] _ic3669 = _ic;
if (!SEqS(GetC(GetC(e_3667, "style", ref _ic3669[1177]), "display", ref _ic3669[1178]), "none")) {
SetC(GetC(e_3667, "style", ref _ic3669[1179]), "display", ((V)("none")), ref _ic3669[1180]);
}
return default;
}, 1, "", true));
}
p_3656 = Object_assign(NewObj(0).V, (p_3656 is var _t3671 && Truthy(_t3671) ? _t3671 : NewObj(0).V));
LP_3658 = (GetC(I_3630, "lastP", ref _ic3659[1183]) is var _t3672 && Truthy(_t3672) ? _t3672 : NewObj(0).V);
InvokeC(GetC(D_3632, "arms", ref _ic3659[1196]), "forEach", ref _mc3670[455], Fn((V _arrowThis3680, int _argc3673, V a_3679, V _a3676, V _a3677, V _a3678, V[] _rest3674) => {
MC[] _mc3711 = _mc;
IC[] _ic3701 = _ic;
V Lf_3681 = default;
V kA_3682 = default;
V kX_3683 = default;
V kY_3684 = default;
double av_3685 = 0;
double wr_3686 = 0;
double ang_3687 = 0;
double cs_3688 = 0;
double sn_3689 = 0;
V px_3690 = default;
V py_3691 = default;
double vx_3692 = 0;
double vy_3693 = 0;
double cx_3694 = 0;
V cy_3695 = default;
double sx_3696 = 0;
V sy_3697 = default;
double dx_3698 = 0;
double dy_3699 = 0;
double L_3700 = 0;
Lf_3681 = (LtN(GetC(a_3679, "side", ref _ic3701[1184]), 0D) ? V.True : V.False);
kA_3682 = ((V)((Truthy(Lf_3681) ? "armL" : "armR")));
kX_3683 = ((V)((Truthy(Lf_3681) ? "hLx" : "hRx")));
kY_3684 = ((V)((Truthy(Lf_3681) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3656, kX_3683) is var _t3702 && Truthy(_t3702) ? _t3702 : GetK(p_3656, kY_3684)))) {
return default;
}
av_3685 = (ToNum(Add((GetK(p_3656, kA_3682) is var _t3703 && Truthy(_t3703) ? _t3703 : ((V)(0D))), (GetK(LP_3658, kA_3682) is var _t3704 && Truthy(_t3704) ? _t3704 : ((V)(0D))))) - ToNum((GetK(last_3637, kA_3682) is var _t3705 && Truthy(_t3705) ? _t3705 : ((V)(0D)))));
wr_3686 = H3706((System.Math.Abs(av_3685) / 45D));
ang_3687 = ((((Truthy(Lf_3681) ? av_3685 : (-av_3685)) + (((Truthy(Lf_3681) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3679, "e", ref _ic3701[1185]), 4))) * wr_3686)) * System.Math.PI) / 180D);
cs_3688 = FdLibm.Cos(ang_3687);
sn_3689 = FdLibm.Sin(ang_3687);
px_3690 = GetI(GetC(a_3679, "pivot", ref _ic3701[1186]), 0);
py_3691 = GetI(GetC(a_3679, "pivot", ref _ic3701[1187]), 1);
vx_3692 = (ToNum(GetI(GetC(a_3679, "e", ref _ic3701[1188]), 0)) - ToNum(px_3690));
vy_3693 = (ToNum(GetI(GetC(a_3679, "e", ref _ic3701[1189]), 1)) - ToNum(py_3691));
cx_3694 = (((ToNum(Add(px_3690, ((V)((vx_3692 * cs_3688))))) - (vy_3693 * sn_3689)) + (ToNum((GetC(I_3630, "ed", ref _ic3701[1190]) is var _t3707 && Truthy(_t3707) ? _t3707 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3630, "mapHand", ref _ic3701[1192])) ? ((ToNum(GetC(a_3679, "side", ref _ic3701[1191])) * 7D) * wr_3686) : 0D));
cy_3695 = Add(Add(py_3691, ((V)((vx_3692 * sn_3689)))), ((V)((vy_3693 * cs_3688))));
sx_3696 = (ToNum(px_3690) - (ToNum(GetC(a_3679, "side", ref _ic3701[1193])) * 1.2));
sy_3697 = Add(py_3691, ((V)(1.5)));
dx_3698 = (cx_3694 - sx_3696);
dy_3699 = (ToNum(cy_3695) - ToNum(sy_3697));
L_3700 = Hypot(dx_3698, dy_3699);
if ((L_3700 > RT_3634)) {
double f_3708 = 0;
double ox_3709 = 0;
double oy_3710 = 0;
f_3708 = (RT_3634 / L_3700);
ox_3709 = ((sx_3696 + (dx_3698 * f_3708)) - cx_3694);
oy_3710 = (ToNum(Add(sy_3697, ((V)((dy_3699 * f_3708))))) - ToNum(cy_3695));
SetK(p_3656, kX_3683, ((V)((ox_3709 / ToNum(kx_3635)))));
SetK(p_3656, kY_3684, ((V)((Truthy((GetC(I_3630, "mapHand", ref _ic3701[1194]) is var _t3712 && !Truthy(_t3712) ? _t3712 : GetC(I_3630, "toM", ref _ic3701[1195]))) ? (ToNum(GetI(InvokeC(I_3630, "toM", ref _mc3711[454], ((V)(0D)), ((V)((pawY_3636 + oy_3710)))), 1)) - 76D) : oy_3710))));
}
return default;
}, 1, "", true));
last_3637 = Lit(ref _sh[184], _ln[184], (GetC(p_3656, "armL", ref _ic3659[1197]) is var _t3713 && Truthy(_t3713) ? _t3713 : ((V)(0D))), (GetC(p_3656, "armR", ref _ic3659[1198]) is var _t3714 && Truthy(_t3714) ? _t3714 : ((V)(0D))));
return p_3656;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_736, "creature", Fn((V _arrowThis3723, int _argc3715, V k_3721, V o_3722, V _a3719, V _a3720, V[] _rest3716) => {
MC[] _mc3725 = _mc;
IC[] _ic3726 = _ic;
V c_3724 = default;
c_3724 = InvokeC(mk0_3621, "call", ref _mc3725[456], ctx_736, k_3721, o_3722);
if (Truthy(((GetC(c_3724, "I", ref _ic3726[1199]) is var _t3727 && !Truthy(_t3727) ? _t3727 : GetC(GetC(c_3724, "I", ref _ic3726[1200]), "D", ref _ic3726[1201])) is var _t3728 && !Truthy(_t3728) ? _t3728 : GetC(GetC(GetC(c_3724, "I", ref _ic3726[1202]), "D", ref _ic3726[1203]), "wing", ref _ic3726[1204])))) {
V p0_3729 = default;
double ph_3730 = 0;
p0_3729 = InvokeC(GetC(c_3724, "pose", ref _ic3726[1205]), "bind", ref _mc3725[457], c_3724);
ph_3730 = (ToNum(InvokeC(GV("Math", ref _ic3726[1206]), "random", ref _mc3725[458])) * 6D);
SetC(c_3724, "pose", Fn((V _arrowThis3738, int _argc3731, V p_3737, V _a3734, V _a3735, V _a3736, V[] _rest3732) => {
MC[] _mc3742 = _mc;
IC[] _ic3739 = _ic;
if (Truthy((p_3737 is var _t3740 && !Truthy(_t3740) ? _t3740 : ((GtN(GetC(p_3737, "armL", ref _ic3739[1207]), 115D) || GtN(GetC(p_3737, "armR", ref _ic3739[1208]), 115D)) ? V.True : V.False)))) {
double f_3741 = 0;
f_3741 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3739[1209]), "now", ref _mc3742[459])) / 1000D) * 26D) + ph_3730))));
p_3737 = Object_assign(NewObj(0).V, p_3737);
if (GtN(GetC(p_3737, "armL", ref _ic3739[1210]), 115D)) {
SetC(p_3737, "armL", ((V)(f_3741)), ref _ic3739[1211]);
}
if (GtN(GetC(p_3737, "armR", ref _ic3739[1212]), 115D)) {
SetC(p_3737, "armR", ((V)(f_3741)), ref _ic3739[1213]);
}
}
return Call(p0_3729, V.Undef, p_3737);
return default;
}, 1, "", true), ref _ic3726[1214]);
} else {
V NT_3743 = default;
NT_3743 = (Truthy(GetC(c_3724, "I", ref _ic3726[1216])) ? Call(NOTUBE_3622, V.Undef, GetC(c_3724, "I", ref _ic3726[1215])) : V.Null);
if (Truthy(NT_3743)) {
V p0_3744 = default;
p0_3744 = InvokeC(GetC(c_3724, "pose", ref _ic3726[1217]), "bind", ref _mc3725[460], c_3724);
SetC(c_3724, "pose", Fn((V _arrowThis3752, int _argc3745, V p_3751, V _a3748, V _a3749, V _a3750, V[] _rest3746) => {
return Call(p0_3744, V.Undef, Call(NT_3743, V.Undef, p_3751));
}, 1, "", true), ref _ic3726[1218]);
if (Truthy((GetC(GetC(c_3724, "I", ref _ic3726[1219]), "E", ref _ic3726[1220]) is var _t3753 && !Truthy(_t3753) ? _t3753 : GetC(GetC(GetC(c_3724, "I", ref _ic3726[1221]), "E", ref _ic3726[1222]), "armT", ref _ic3726[1223])))) {
InvokeC(GetC(GetC(GetC(c_3724, "I", ref _ic3726[1226]), "E", ref _ic3726[1227]), "armT", ref _ic3726[1228]), "forEach", ref _mc3725[461], Fn((V _arrowThis3761, int _argc3754, V e_3760, V _a3757, V _a3758, V _a3759, V[] _rest3755) => {
IC[] _ic3762 = _ic;
return SetC(GetC(e_3760, "style", ref _ic3762[1224]), "display", ((V)("none")), ref _ic3762[1225]);
}, 1, "", true));
}
}
}
return c_3724;
return default;
}, 2, "", true), ref _ic3623[1229]);
}
{ V _t3763 = ctx_736;
if (_t3763.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3763));
{ V _t3764 = Get(_t3763, "bg");
bg_737 = _t3764; }
{ V _t3765 = Get(_t3763, "fg");
fg_738 = _t3765; }
{ V _t3766 = Get(_t3763, "W");
W_739 = _t3766; }
{ V _t3767 = Get(_t3763, "H");
H_740 = _t3767; } }
Call(css_87, V.Undef);
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3623[1230]), "_opt", ref _ic3623[1231]) is var _t3768 && Truthy(_t3768) ? _t3768 : ((V)("orange")));
slideBg_742 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[185], _ln[185], ((V)((-20D))), ((V)((-20D))), Add(W_739, ((V)(40D))), Add(H_740, ((V)(40D))), ((V)("#84c35b"))), bg_737);
wL_743 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_737);
gMow_744 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawn_745 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawnFar_746 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_737), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3623[1232]);
{
JsStrBuf m_3769 = null;
m_3769 = JsStrBuf.Local("");
{
double s_3770 = 0;
s_3770 = (-3000D);
while (true) {
if (!((s_3770 < (LEN_47 + 3000D)))) break;
m_3769.V(Call(quad_33, V.Undef, ((V)(s_3770)), ((V)((s_3770 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3770 = (s_3770 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)(m_3769.Str)), ((V)("#8ec866"))), gMow_744);
}
skyR_747 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[187], _ln[187], ((V)((-20D))), ((V)((-20D))), Add(W_739, ((V)(40D))), Add(H_740, ((V)(40D))), ((V)("url(#ygsSky)"))), bg_737);
wB_748 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_737);
gCloud_749 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_748);
gStart_750 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_748);
gGround_751 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_748);
gEnd_752 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_748);
gDecal_753 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_748);
gShadow_754 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_748);
gBack_755 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_748);
scB_756 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[188], _ln[188], ((V)("display:none"))), bg_737);
wF_757 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_738);
gStartF_758 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_757);
gFront_759 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_757);
gNear_760 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_757);
gEndF_761 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_757);
gLawnNear_762 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[189], _ln[189], ((V)("each"))), wF_757);
gCloudF_763 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_757);
scF_764 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[190], _ln[190], ((V)("display:none"))), fg_738);
speedL_765 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_738);
hud_766 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_738);
meSh_767 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[191], _ln[191], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3623[1233])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3623[1234])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_754);
stands_768 = Arr();
riderD_769 = ((V)(0D));
chunks_773 = New(GV("Map", ref _ic3623[1235]));
Lp_774 = Fn((V _arrowThis3778, int _argc3772, V px_1003, V _a3775, V _a3776, V _a3777, V[] _rest3773) => {
return ((V)((ToNum(px_1003) / 52D)));
}, 1, "", true);
post_775 = Fn((V _arrowThis3791, int _argc3779, V L_3785, V s_3786, V l_3787, V h0_3788, V[] _rest3780) => {
IC[] _ic3792 = _ic;
V h1_3789 = default;
V w_3790 = default;
h1_3789 = (_argc3779 > 4 ? _rest3780[0] : V.Undef);
w_3790 = (_argc3779 > 5 ? _rest3780[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3786, l_3787, h0_3788))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3786, l_3787, h1_3789))).S("\" stroke=\"").V(GetC(L_3785, "postD", ref _ic3792[1236])).S("\" stroke-width=\"").V(Add((w_3790 is var _t3793 && Truthy(_t3793) ? _t3793 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3786, l_3787, h0_3788))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3786, l_3787, h1_3789))).S("\" stroke=\"").V(GetC(L_3785, "post", ref _ic3792[1237])).S("\" stroke-width=\"").V((w_3790 is var _t3794 && Truthy(_t3794) ? _t3794 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_776 = Fn((V _arrowThis3803, int _argc3795, V a_3801, V b_3802, V _a3799, V _a3800, V[] _rest3796) => {
MC[] _mc3807 = _mc;
V o_3804 = default;
V s_3805 = default;
o_3804 = Arr();
s_3805 = a_3801;
while (Lt(s_3805, b_3802)) {
double e_3806 = 0;
e_3806 = Min(ToNum(b_3802), ToNum(((LtN(s_3805, (DS1_61 + 20D)) || GtN(s_3805, (RS_48 - 20D))) ? Add(s_3805, ((V)(24D))) : b_3802)));
PushC(o_3804, ref _mc3807[462], Arr(s_3805, ((V)(e_3806))));
s_3805 = ((V)(e_3806));
}
return o_3804;
return default;
}, 2, "", true);
qh_777 = Fn((V _arrowThis3819, int _argc3808, V a_3814, V b_3815, V l0_3816, V l1_3817, V[] _rest3809) => {
MC[] _mc3832 = _mc;
V dh_3818 = default;
dh_3818 = (_argc3808 > 4 ? _rest3809[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3814, b_3815), "map", ref _mc3832[463], Fn((V _arrowThis3831, int _argc3820, V _a3822, V _a3823, V _a3824, V _a3825, V[] _rest3821) => {
V x_3828 = default;
V y_3830 = default;
{ V _t3826 = ListOf(_a3822);
{ V _t3827 = GetIdx(_t3826, 0D);
x_3828 = _t3827; }
{ V _t3829 = GetIdx(_t3826, 1D);
y_3830 = _t3829; }
}
return Call(quad_33, V.Undef, x_3828, y_3830, l0_3816, l1_3817, Add(Call(HS_62, V.Undef, x_3828), dh_3818), Add(Call(HS_62, V.Undef, y_3830), dh_3818));
}, 1, "", true)), "join", ref _mc3832[464], ((V)("")));
}, 5, "", true);
strip_778 = Fn((V _arrowThis3844, int _argc3833, V a_3839, V b_3840, V l_3841, V h0_3842, V[] _rest3834) => {
MC[] _mc3857 = _mc;
V h1_3843 = default;
h1_3843 = (_argc3833 > 4 ? _rest3834[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3839, b_3840), "map", ref _mc3857[465], Fn((V _arrowThis3856, int _argc3845, V _a3847, V _a3848, V _a3849, V _a3850, V[] _rest3846) => {
V x_3853 = default;
V y_3855 = default;
{ V _t3851 = ListOf(_a3847);
{ V _t3852 = GetIdx(_t3851, 0D);
x_3853 = _t3852; }
{ V _t3854 = GetIdx(_t3851, 1D);
y_3855 = _t3854; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3853, l_3841, Add(Call(HS_62, V.Undef, x_3853), h0_3842)), Call(Wp_29, V.Undef, y_3855, l_3841, Add(Call(HS_62, V.Undef, y_3855), h0_3842)), Call(Wp_29, V.Undef, y_3855, l_3841, Add(Call(HS_62, V.Undef, y_3855), h1_3843)), Call(Wp_29, V.Undef, x_3853, l_3841, Add(Call(HS_62, V.Undef, x_3853), h1_3843))));
}, 1, "", true)), "join", ref _mc3857[466], ((V)("")));
}, 5, "", true);
edge2_779 = Fn((V _arrowThis3868, int _argc3858, V a_3864, V b_3865, V l_3866, V dh_3867, V[] _rest3859) => {
MC[] _mc3881 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3864, l_3866, Add(Call(HS_62, V.Undef, a_3864), dh_3867)))).V(InvokeC(InvokeC(Call(spans_776, V.Undef, a_3864, b_3865), "map", ref _mc3881[467], Fn((V _arrowThis3880, int _argc3869, V _a3871, V _a3872, V _a3873, V _a3874, V[] _rest3870) => {
V x_3877 = default;
V y_3879 = default;
{ V _t3875 = ListOf(_a3871);
{ V _t3876 = GetIdx(_t3875, 0D);
x_3877 = _t3876; }
{ V _t3878 = GetIdx(_t3875, 1D);
y_3879 = _t3878; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3879, l_3866, Add(Call(HS_62, V.Undef, y_3879), dh_3867)))).End()));
}, 1, "", true)), "join", ref _mc3881[468], ((V)("")))).End()));
}, 4, "", true);
SHL_781 = new Tup(((V)((-3.05))), ((V)((-1.05))));
shadow_782 = Fn((V _arrowThis3890, int _argc3882, V a_3888, V b_3889, V _a3886, V _a3887, V[] _rest3883) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3888, b_3889, ((V)((ToNum(SHL_781.Get(0)) - 0.12))), Add(SHL_781.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3888, b_3889, SHL_781.Get(0), SHL_781.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_783 = Fn((V _arrowThis3899, int _argc3891, V a_3897, V b_3898, V _a3895, V _a3896, V[] _rest3892) => {
IC[] _ic3901 = _ic;
V L_3900 = default;
L_3900 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3897, b_3898, ((V)(1D)), ((V)(0D)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3900, "face", ref _ic3901[1238])).S("\"/><path d=\"").V(Call(qh_777, V.Undef, a_3897, b_3898, ((V)(1D)), ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3900, "top", ref _ic3901[1239])).S("\" stroke=\"").V(GetC(L_3900, "side", ref _ic3901[1240])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3900, "ol", ref _ic3901[1243])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3897, b_3898, ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3900, "ol", ref _ic3901[1241])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3897, b_3898, ((V)(1D)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3900, "rim", ref _ic3901[1242])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_784 = Fn((V _arrowThis3910, int _argc3902, V a_3908, V b_3909, V _a3906, V _a3907, V[] _rest3903) => {
IC[] _ic3912 = _ic;
V L_3911 = default;
L_3911 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3908, b_3909, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3911, "side", ref _ic3912[1244])).S("\"/><path d=\"").V(Call(strip_778, V.Undef, a_3908, b_3909, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3911, "under", ref _ic3912[1245]) is var _t3913 && Truthy(_t3913) ? _t3913 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3911, "under", ref _ic3912[1246])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_777, V.Undef, a_3908, b_3909, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3911, "top", ref _ic3912[1247])).S("\" stroke=\"").V(GetC(L_3911, "side", ref _ic3912[1248])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3911, "ol", ref _ic3912[1251])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3908, b_3909, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_779, V.Undef, a_3908, b_3909, ((V)((-1.12))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3911, "ol", ref _ic3912[1249])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3908, b_3909, ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3911, "rim", ref _ic3912[1250])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_786 = Fn((V _arrowThis3923, int _argc3914, V par_3920, V el_3921, V i_3922, V _a3919, V[] _rest3915) => {
MC[] _mc3928 = _mc;
IC[] _ic3925 = _ic;
V @ref_3924 = default;
SetC(el_3921, "_i", i_3922, ref _ic3925[1252]);
@ref_3924 = V.Null;
{
V c_3926 = default;
c_3926 = GetC(par_3920, "firstChild", ref _ic3925[1253]);
while (true) {
if (!(Truthy(c_3926))) break;
if (Gt(GetC(c_3926, "_i", ref _ic3925[1254]), i_3922)) {
@ref_3924 = c_3926;
break;
}
c_3926 = GetC(c_3926, "nextSibling", ref _ic3925[1255]);
}
}
InvokeC(par_3920, "insertBefore", ref _mc3928[469], el_3921, @ref_3924);
return el_3921;
return default;
}, 3, "", true);
cloud_787 = Fn((V _arrowThis3937, int _argc3929, V k_3935, V @base_3936, V _a3933, V _a3934, V[] _rest3930) => {
MC[] _mc3952 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3935)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3936).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3952[470], Fn((V _arrowThis3951, int _argc3938, V _a3940, V _a3941, V _a3942, V _a3943, V[] _rest3939) => {
V x_3946 = default;
V y_3948 = default;
V r_3950 = default;
{ V _t3944 = ListOf(_a3940);
{ V _t3945 = GetIdx(_t3944, 0D);
x_3946 = _t3945; }
{ V _t3947 = GetIdx(_t3944, 1D);
y_3948 = _t3947; }
{ V _t3949 = GetIdx(_t3944, 2D);
r_3950 = _t3949; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3946).S("\" cy=\"").V(y_3948).S("\" r=\"").V(r_3950).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3952[471], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_792 = Arr();
nextI_793 = 0D;
alive_794 = Arr();
sp_799 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[192], _ln[192], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_740) - 58D)).S(")").End()))), hud_766);
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[193], _ln[193], ((V)("translate(0 0)"))), sp_799), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3623[1256]);
ARC_800 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_801 = (System.Math.PI * 36D);
arc_802 = Fn((V _arrowThis3962, int _argc3953, V st_3959, V w_3960, V o_3961, V _a3958, V[] _rest3954) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[194], _ln[194], ARC_800, ((V)("none")), st_3959, w_3960, ((V)("round"))), (o_3961 is var _t3963 && Truthy(_t3963) ? _t3963 : NewObj(0).V)), sp_799);
}, 3, "", true);
Call(arc_802, V.Undef, ((V)("rgba(60,30,10,0.35)")), ((V)(15D)), Lit(ref _sh[195], _ln[195], ((V)("translate(0 2)"))));
Call(arc_802, V.Undef, ((V)("#6b4426")), ((V)(15D)));
Call(arc_802, V.Undef, ((V)("#ffffff")), ((V)(12D)));
Call(arc_802, V.Undef, ((V)("#6b4426")), ((V)(9D)));
Call(arc_802, V.Undef, ((V)("#7a4e2c")), ((V)(7.5)));
spArc_803 = Call(arc_802, V.Undef, ((V)("#3aa774")), ((V)(7.5)), Lit(ref _sh[196], _ln[196], ((V)("0 999"))));
spSt_804 = Call(arc_802, V.Undef, ((V)("#ffffff")), ((V)(1D)), Lit(ref _sh[197], _ln[197], ((V)("0 999")), ((V)(0.8))));
spSh_805 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[198], _ln[198], ((V)("M-33.5 2A33.5 33.5 0 0 1 33.5 2")), ((V)("none")), ((V)("#ffffff")), ((V)(1.8)), ((V)("round")), ((V)(0.45)), ((V)("0 999"))), sp_799);
spTx_806 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[199], _ln[199], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#5b3418"))), sp_799);
SetC(spTx_806, "textContent", ((V)("0")), ref _ic3623[1257]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[200], _ln[200], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_799), "textContent", ((V)("KM/H")), ref _ic3623[1258]);
tierG_807 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[201], _ln[201], ((V)("translate(0 36)"))), sp_799);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[202], _ln[202], ((V)((-48D))), ((V)((-8D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#6b4426")), ((V)(0.55))), tierG_807);
tierR_808 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[203], _ln[203], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_807);
tierTx_809 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[204], _ln[204], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_807);
spK_810 = (-1D);
spAt_811 = ((V)((-1000000000D)));
nStreak_813 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic3623[1259]), V.Undef, ((V)(9D)))).V, "map", ref _mc3971[472], Fn((V _arrowThis3970, int _argc3964, V _a3966, V _a3967, V _a3968, V _a3969, V[] _rest3965) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[205], _ln[205], ((V)("M0 0H100")), ((V)("#ffffff")), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_765);
}, 0, "", true));
NLINES_814 = 0D;
lines_815 = Arr();
{
double i_3972 = 0;
i_3972 = 0D;
while (true) {
if (!((i_3972 < NLINES_814))) break;
PushC(lines_815, ref _mc3971[476], Lit(ref _sh[207], _ln[207], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[206], _ln[206], ((V)("#ffffff")), ((V)((NumTruthy((i_3972 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_765), ((V)((ToNum(InvokeC(GV("Math", ref _ic3623[1260]), "random", ref _mc3971[473])) * ToNum(W_739)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3623[1261]), "random", ref _mc3971[474])) * ToNum(H_740)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3623[1262]), "random", ref _mc3971[475])) * 0.8)))), ((i_3972 < 6D) ? V.True : V.False)));
i_3972++;
}
}
flash_816 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[208], _ln[208], ((V)((-10D))), ((V)((-10D))), Add(W_739, ((V)(20D))), Add(H_740, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_738);
AU_817 = V.Null;
me_821 = InvokeC(ctx_736, "creature", ref _mc3971[477], GetC(ctx_736, "playerKey", ref _ic3623[1263]), Lit(ref _sh[209], _ln[209], ((V)(58D))));
InvokeC(me_821, "depth", ref _mc3971[478], ((V)(0D)));
C0_822 = Arr(((V)(165D)), ((V)(135D)));
C1_823 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_824 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_825 = Arr(((V)(198D)), ((V)(152D)));
Z0_826 = 0.86;
tNow_827 = ((V)(0D));
friends_828 = V.Null;
pool_829 = V.Null;
dive_830 = V.Null;
WINGED_831 = (!(!(Truthy(((GetC(me_821, "I", ref _ic3623[1264]) is var _t3974 && !Truthy(_t3974) ? _t3974 : GetC(GetC(me_821, "I", ref _ic3623[1265]), "D", ref _ic3623[1266])) is var _t3975 && !Truthy(_t3975) ? _t3975 : GetC(GetC(GetC(me_821, "I", ref _ic3623[1267]), "D", ref _ic3623[1268]), "wing", ref _ic3623[1269]))))) ? V.True : V.False);
HUP_832 = Fn((V _arrowThis3983, int _argc3976, V q_3982, V _a3979, V _a3980, V _a3981, V[] _rest3977) => {
return (Truthy(WINGED_831) ? Lit(ref _sh[210], _ln[210], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3982) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3982) * 26D))))))) : Lit(ref _sh[211], _ln[211], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3982) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3982) * 13D) + 0.6))))))));
}, 1, "", true);
st_833 = Lit(ref _sh[212], _ln[212], ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_826)), ((V)(0D)), ((V)(ST0_57)), GetI(RIDE0_824, 0), GetI(RIDE0_824, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_834 = FnTup((V _arrowThis3993, int _argc3984, V s_3990, V l_3991, V h_3992, V _a3989, V[] _rest3985) => {
IC[] _ic3995 = _ic;
Tup p_3994 = default;
p_3994 = CallT(Wp_29, V.Undef, s_3990, l_3991, h_3992);
return new Tup(Add(GetC(st_833, "tx", ref _ic3995[1270]), ((V)((ToNum(GetC(st_833, "z", ref _ic3995[1271])) * ToNum(p_3994.Get(0)))))), Add(GetC(st_833, "ty", ref _ic3995[1272]), ((V)((ToNum(GetC(st_833, "z", ref _ic3995[1273])) * ToNum(p_3994.Get(1)))))));
return default;
}, 3, "", true);
pad_835 = V.Null;
warm_837 = 0D;
drag_841 = V.Null;
api_842 = NewObj(15).Put("option", Fn((V _self3996, int _argc3997, V id_4003, V _a4000, V _a4001, V _a4002, V[] _rest3998) => {
MC[] _mc4005 = _mc;
if (_self3996.IsNullish) _self3996 = GlobalV;
look_741 = id_4003;
{
foreach (V _k4004 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc4005[479])).V)) {
V i_4006 = default;
i_4006 = _k4004;
Call(dropChunk_789, V.Undef, i_4006);
}
}
Call(buildStatic_791, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self4007, int _argc4008, V _a4010, V _a4011, V _a4012, V _a4013, V[] _rest4009) => {
MC[] _mc4016 = _mc;
IC[] _ic4014 = _ic;
if (_self4007.IsNullish) _self4007 = GlobalV;
look_741 = (GetC(GetC(ctx_736, "G", ref _ic4014[1274]), "_opt", ref _ic4014[1275]) is var _t4015 && Truthy(_t4015) ? _t4015 : look_741);
Call(reset_840, V.Undef);
SetC(st_833, "phase", ((V)("ride")), ref _ic4014[1276]);
SetC(st_833, "t0", tNow_827, ref _ic4014[1277]);
InvokeC(ctx_736, "hint", ref _mc4016[480], ((V)("")));
Call(padOn_836, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc4016[481]);
Call(windOn_818, V.Undef);
Call(GV("setTimeout", ref _ic4014[1280]), V.Undef, Fn((V _arrowThis4033, int _argc4027, V _a4029, V _a4030, V _a4031, V _a4032, V[] _rest4028) => {
MC[] _mc4035 = _mc;
IC[] _ic4034 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic4034[1279]), "ride") ? V.True : V.False) is var _t4036 && !Truthy(_t4036) ? _t4036 : InvokeC(ctx_736, "toast", ref _mc4035[483], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_739) / 2D))), ((V)((ToNum(H_740) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self4037, int _argc4038, V p_4044, V _a4041, V _a4042, V _a4043, V[] _rest4039) => {
IC[] _ic4045 = _ic;
if (_self4037.IsNullish) _self4037 = GlobalV;
drag_841 = Lit(ref _sh[213], _ln[213], GetC(p_4044, "x", ref _ic4045[1281]), GetC(p_4044, "y", ref _ic4045[1282]), GetC(st_833, "tgt", ref _ic4045[1283]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self4046, int _argc4047, V p_4053, V _a4050, V _a4051, V _a4052, V[] _rest4048) => {
IC[] _ic4055 = _ic;
double d_4054 = 0;
if (_self4046.IsNullish) _self4046 = GlobalV;
if (!(Truthy(drag_841))) {
return default;
}
d_4054 = ((ToNum(GetC(p_4053, "x", ref _ic4055[1284])) - ToNum(GetC(drag_841, "x", ref _ic4055[1285]))) - (ToNum(GetC(p_4053, "y", ref _ic4055[1286])) - ToNum(GetC(drag_841, "y", ref _ic4055[1287]))));
if ((System.Math.Abs(d_4054) > 26D)) {
Call(lane_839, V.Undef, ((V)(((d_4054 > 0D) ? 1D : (-1D)))));
SetC(drag_841, "x", GetC(p_4053, "x", ref _ic4055[1288]), ref _ic4055[1289]);
SetC(drag_841, "y", GetC(p_4053, "y", ref _ic4055[1290]), ref _ic4055[1291]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self4056, int _argc4057, V _a4059, V _a4060, V _a4061, V _a4062, V[] _rest4058) => {
if (_self4056.IsNullish) _self4056 = GlobalV;
drag_841 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self4063, int _argc4064, V k_4070, V dn_4071, V _a4068, V _a4069, V[] _rest4065) => {
double d_4072 = 0;
if (_self4063.IsNullish) _self4063 = GlobalV;
d_4072 = ((((SEqS(k_4070, "ArrowUp") || SEqS(k_4070, "ArrowRight")) || SEqS(k_4070, "w")) || SEqS(k_4070, "d")) ? 1D : ((((SEqS(k_4070, "ArrowDown") || SEqS(k_4070, "ArrowLeft")) || SEqS(k_4070, "s")) || SEqS(k_4070, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_4072))) {
return default;
}
if (Truthy(dn_4071)) {
Call(lane_839, V.Undef, ((V)(d_4072)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis4079, int _argc4073, V _a4075, V _a4076, V _a4077, V _a4078, V[] _rest4074) => {
MC[] _mc4081 = _mc;
IC[] _ic4080 = _ic;
return Lit(ref _sh[214], _ln[214], GetC(st_833, "phase", ref _ic4080[1292]), ((V)(Round(ToNum(GetC(st_833, "s", ref _ic4080[1293]))))), ((V)(ToNum(InvokeC(GetC(st_833, "l", ref _ic4080[1294]), "toFixed", ref _mc4081[484], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_833, "v", ref _ic4080[1295]), "toFixed", ref _mc4081[485], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_833, "h", ref _ic4080[1296]))))), ((V)(Round(ToNum(GetC(st_833, "top", ref _ic4080[1297]))))), GetC(st_833, "boosts", ref _ic4080[1298]), GetC(st_833, "bonks", ref _ic4080[1299]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_827) - ToNum(GetC(st_833, "t0", ref _ic4080[1300]))) / 1000D))), "toFixed", ref _mc4081[486], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_833, "k", ref _ic4080[1301]), "toFixed", ref _mc4081[487], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_833, "lipV", ref _ic4080[1302]))))), ((V)(ToNum(InvokeC(GetC(st_833, "z", ref _ic4080[1303]), "toFixed", ref _mc4081[488], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self4082, int _argc4083, V k_4089, V _a4086, V _a4087, V _a4088, V[] _rest4084) => {
IC[] _ic4090 = _ic;
if (_self4082.IsNullish) _self4082 = GlobalV;
SetC(st_833, "bot", k_4089, ref _ic4090[1304]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self4091, int _argc4092, V v_4098, V _a4095, V _a4096, V _a4097, V[] _rest4093) => {
IC[] _ic4099 = _ic;
if (_self4091.IsNullish) _self4091 = GlobalV;
SetC(st_833, "v", v_4098, ref _ic4099[1305]);
SetC(st_833, "top", ((V)(Max(ToNum(GetC(st_833, "top", ref _ic4099[1306])), ToNum(v_4098)))), ref _ic4099[1307]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis4106, int _argc4100, V _a4102, V _a4103, V _a4104, V _a4105, V[] _rest4101) => {
MC[] _mc4117 = _mc;
return InvokeC(items_792, "map", ref _mc4117[490], FnTup((V _arrowThis4114, int _argc4107, V q_4113, V _a4110, V _a4111, V _a4112, V[] _rest4108) => {
MC[] _mc4116 = _mc;
IC[] _ic4115 = _ic;
return new Tup(GetC(q_4113, "t", ref _ic4115[1308]), ((V)(Round(ToNum(GetC(q_4113, "s", ref _ic4115[1309]))))), ((V)(ToNum(InvokeC(GetC(q_4113, "l", ref _ic4115[1310]), "toFixed", ref _mc4116[489], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis4124, int _argc4118, V _a4120, V _a4121, V _a4122, V _a4123, V[] _rest4119) => {
return look_741;
}, 0, "_look", true)).Put("_ff", Fn((V _self4125, int _argc4126, V sec_4132, V _a4129, V _a4130, V _a4131, V[] _rest4127) => {
MC[] _mc4138 = _mc;
IC[] _ic4135 = _ic;
double n_4133 = 0;
double tr_4134 = 0;
if (_self4125.IsNullish) _self4125 = GlobalV;
n_4133 = Round((ToNum(sec_4132) * 60D));
tr_4134 = (ToNum(tNow_827) - ToNum(GetC(st_833, "off", ref _ic4135[1311])));
{
double i_4136 = 0;
i_4136 = 0D;
while (true) {
if (!((i_4136 < n_4133))) break;
OpSetC(st_833, "off", 0, ((V)((1000D / 60D))), ref _ic4135[1312]);
InvokeC(api_842, "update", ref _mc4138[491], ((V)((1D / 60D))), ((V)(tr_4134)));
i_4136++;
}
}
return InvokeC(api_842, "_state", ref _mc4138[492]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4139, int _argc4140, V s_4146, V _a4143, V _a4144, V _a4145, V[] _rest4141) => {
MC[] _mc4147 = _mc;
if (_self4139.IsNullish) _self4139 = GlobalV;
InvokeC(me_821, "play", ref _mc4147[493], ((V)((GeN(s_4146, 2D) ? "happy" : "idle"))));
if (Truthy(friends_828)) {
InvokeC(friends_828, "forEach", ref _mc4147[495], Fn((V _arrowThis4155, int _argc4148, V f_4154, V _a4151, V _a4152, V _a4153, V[] _rest4149) => {
MC[] _mc4157 = _mc;
IC[] _ic4156 = _ic;
return InvokeC(GetC(f_4154, "c", ref _ic4156[1313]), "play", ref _mc4157[494], ((V)((GeN(s_4146, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4158, int _argc4159, V _a4161, V _a4162, V _a4163, V _a4164, V[] _rest4160) => {
if (_self4158.IsNullish) _self4158 = GlobalV;
Call(windOff_820, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4165, int _argc4166, V dt_4172, V t_4173, V _a4170, V _a4171, V[] _rest4167) => {
MC[] _mc4188 = _mc;
IC[] _ic4177 = _ic;
V L_4174 = default;
V E_4175 = default;
V fast_4176 = default;
if (_self4165.IsNullish) _self4165 = GlobalV;
t_4173 = Add(t_4173, GetC(st_833, "off", ref _ic4177[1314]));
tNow_827 = t_4173;
L_4174 = GetK(LOOK_66, look_741);
E_4175 = Lit(ref _sh[215], _ln[215], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_833, "phase", ref _ic4177[1315]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4177[1316]), "ramp"))) {
double w_4178 = 0;
double nn_4179 = 0;
double hh_4180 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic4177[1317])) / LEN_47))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_833, "bot", ref _ic4177[1318]))) {
Call(botSteer_843, V.Undef, t_4173);
}
if (Truthy(GetC(st_833, "key", ref _ic4177[1319]))) {
SetC(st_833, "tgt", Call(cl_18, V.Undef, Add(GetC(st_833, "tgt", ref _ic4177[1320]), ((V)(((ToNum(GetC(st_833, "key", ref _ic4177[1321])) * 2.4) * ToNum(dt_4172))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4177[1322]);
}
w_4178 = ((GtN(GetC(st_833, "stun", ref _ic4177[1323]), 0D) ? 9D : 17D) * ToNum(GetC(L_4174, "steer", ref _ic4177[1324])));
nn_4179 = Max(1D, System.Math.Ceiling((ToNum(dt_4172) / 0.008)));
hh_4180 = (ToNum(dt_4172) / nn_4179);
{
double i_4181 = 0;
i_4181 = 0D;
while (true) {
if (!((i_4181 < nn_4179))) break;
SetC(st_833, "lv", Add((GetC(st_833, "lv", ref _ic4177[1325]) is var _t4183 && Truthy(_t4183) ? _t4183 : ((V)(0D))), ((V)(((((w_4178 * w_4178) * (ToNum(GetC(st_833, "tgt", ref _ic4177[1326])) - ToNum(GetC(st_833, "l", ref _ic4177[1327])))) - ((2D * w_4178) * ToNum((GetC(st_833, "lv", ref _ic4177[1328]) is var _t4184 && Truthy(_t4184) ? _t4184 : ((V)(0D)))))) * hh_4180)))), ref _ic4177[1329]);
OpSetC(st_833, "l", 0, ((V)((ToNum(GetC(st_833, "lv", ref _ic4177[1330])) * hh_4180))), ref _ic4177[1331]);
i_4181++;
}
}
SetC(st_833, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "lv", ref _ic4177[1332])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4177[1333]);
if (LtN(GetC(st_833, "s", ref _ic4177[1334]), SD0_56)) {
SetC(st_833, "v", ((V)(Min(14D, ToNum(Add(GetC(st_833, "v", ref _ic4177[1335]), ((V)((30D * ToNum(dt_4172))))))))), ref _ic4177[1336]);
} else {
if ((LtN(GetC(st_833, "v", ref _ic4177[1337]), (VB_38 + 8D)) && LtN(GetC(st_833, "s", ref _ic4177[1338]), 1000D))) {
SetC(st_833, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_833, "v", ref _ic4177[1339]), ((V)((34D * ToNum(dt_4172))))))))), ref _ic4177[1340]);
} else {
SetC(st_833, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_833, "v", ref _ic4177[1341]))))), ref _ic4177[1342]);
}
}
if (GtN(GetC(st_833, "mud", ref _ic4177[1343]), 0D)) {
SetC(st_833, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_833, "v", ref _ic4177[1344])) - (24D * ToNum(dt_4172)))))), ref _ic4177[1345]);
OpSetC(st_833, "mud", 1, dt_4172, ref _ic4177[1346]);
}
SetC(st_833, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_833, "v", ref _ic4177[1347]))))), ref _ic4177[1348]);
SetC(st_833, "top", ((V)(Max(ToNum(GetC(st_833, "top", ref _ic4177[1349])), ToNum(GetC(st_833, "v", ref _ic4177[1350]))))), ref _ic4177[1351]);
SetC(st_833, "ps", GetC(st_833, "s", ref _ic4177[1352]), ref _ic4177[1353]);
OpSetC(st_833, "s", 0, ((V)(((ToNum(Add(GetC(st_833, "v", ref _ic4177[1354]), ((V)((GtN((GetC(st_833, "nitro", ref _ic4177[1357]) is var _t4186 && Truthy(_t4186) ? _t4186 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_833, "nk", ref _ic4177[1355]) is var _t4185 && Truthy(_t4185) ? _t4185 : ((V)(1D))))) * Pow(ToNum(GetC(st_833, "nitro", ref _ic4177[1356])), 1.5)) : 0D))))) * KV_40) * ToNum(dt_4172)))), ref _ic4177[1358]);
SetC(st_833, "stun", ((V)(Max(0D, (ToNum(GetC(st_833, "stun", ref _ic4177[1359])) - ToNum(dt_4172))))), ref _ic4177[1360]);
SetC(st_833, "boostT", ((V)(Max(0D, (ToNum(GetC(st_833, "boostT", ref _ic4177[1361])) - ToNum(dt_4172))))), ref _ic4177[1362]);
SetC(st_833, "nitro", ((V)(Max(0D, (ToNum((GetC(st_833, "nitro", ref _ic4177[1363]) is var _t4187 && Truthy(_t4187) ? _t4187 : ((V)(0D)))) - ToNum(dt_4172))))), ref _ic4177[1364]);
SetC(st_833, "punch", ((V)(Max(0D, (ToNum(GetC(st_833, "punch", ref _ic4177[1365])) - (ToNum(dt_4172) * 2.5))))), ref _ic4177[1366]);
if ((SEqS(GetC(st_833, "phase", ref _ic4177[1367]), "ride") && (GtN(GetC(st_833, "ha", ref _ic4177[1368]), 0D) || GtN(GetC(st_833, "vh", ref _ic4177[1369]), 0D)))) {
OpSetC(st_833, "vh", 1, ((V)((GA_52 * ToNum(dt_4172)))), ref _ic4177[1370]);
OpSetC(st_833, "ha", 0, ((V)((ToNum(GetC(st_833, "vh", ref _ic4177[1371])) * ToNum(dt_4172)))), ref _ic4177[1372]);
if (LeN(GetC(st_833, "ha", ref _ic4177[1373]), 0D)) {
SetC(st_833, "ha", ((V)(0D)), ref _ic4177[1374]);
SetC(st_833, "vh", ((V)(0D)), ref _ic4177[1375]);
OpSetC(st_833, "v", 0, ((V)(2D)), ref _ic4177[1376]);
InvokeSpread(ctx_736, "burst", new ArrBuilder().Spread(Call(scr_834, V.Undef, GetC(st_833, "s", ref _ic4177[1377]), GetC(st_833, "l", ref _ic4177[1378]), Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic4177[1379])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[216], _ln[216], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4188[496]);
}
}
if ((GeN(GetC(st_833, "s", ref _ic4177[1380]), RS_48) && SEqS(GetC(st_833, "phase", ref _ic4177[1381]), "ride"))) {
Call(padOn_836, V.Undef, ((V)(0D)));
SetC(st_833, "phase", ((V)("ramp")), ref _ic4177[1382]);
SetC(st_833, "ha", ((V)(0D)), ref _ic4177[1383]);
SetC(st_833, "vh", ((V)(0D)), ref _ic4177[1384]);
}
SetC(st_833, "h", Add(Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic4177[1385])), GetC(st_833, "ha", ref _ic4177[1386])), ref _ic4177[1387]);
if ((!(Truthy(GetC(st_833, "toldPool", ref _ic4177[1388]))) && GtN(GetC(st_833, "s", ref _ic4177[1389]), (RS_48 - 2140D)))) {
SetC(st_833, "toldPool", ((V)(1D)), ref _ic4177[1390]);
InvokeC(ctx_736, "toast", ref _mc4188[497], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_739) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_844, V.Undef);
if (GeN(GetC(st_833, "s", ref _ic4177[1391]), LEN_47)) {
Call(launch_845, V.Undef);
}
}
if (SEqS(GetC(st_833, "phase", ref _ic4177[1392]), "fly")) {
Tup p_4189 = default;
OpSetC(st_833, "s", 0, ((V)((ToNum(GetC(st_833, "vs", ref _ic4177[1393])) * ToNum(dt_4172)))), ref _ic4177[1394]);
OpSetC(st_833, "vh", 1, ((V)((GF_53 * ToNum(dt_4172)))), ref _ic4177[1395]);
OpSetC(st_833, "h", 0, ((V)((ToNum(GetC(st_833, "vh", ref _ic4177[1396])) * ToNum(dt_4172)))), ref _ic4177[1397]);
p_4189 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic4177[1398]), GetC(st_833, "l", ref _ic4177[1399]), GetC(st_833, "h", ref _ic4177[1400]));
if (((LtN(p_4189.Get(1), (-90D)) || ((ToNum(t_4173) - ToNum(GetC(st_833, "tf", ref _ic4177[1401]))) > 1300D)) && !(Truthy(GetC(st_833, "tr", ref _ic4177[1402]))))) {
Call(transition_846, V.Undef);
}
}
fast_4176 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "v", ref _ic4177[1403])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if ((!(NumTruthy(warm_837)) && SEqS(GetC(st_833, "phase", ref _ic4177[1404]), "ride"))) {
warm_837 = 1D;
Call(pace_838, V.Undef, ((V)(0D)));
InvokeC(friends_828, "forEach", ref _mc4188[499], Fn((V _arrowThis4197, int _argc4190, V f_4196, V _a4193, V _a4194, V _a4195, V[] _rest4191) => {
MC[] _mc4199 = _mc;
IC[] _ic4198 = _ic;
return InvokeC(GetC(f_4196, "c", ref _ic4198[1405]), "hide", ref _mc4199[498], (true ? V.True : V.False));
}, 1, "", true));
}
if (SEqS(GetC(st_833, "phase", ref _ic4177[1406]), "ready")) {
E_4175 = Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4173) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4173) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4173) / 180D))))));
} else {
if ((SEqS(GetC(st_833, "phase", ref _ic4177[1407]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4177[1408]), "ramp"))) {
V sw_4200 = default;
sw_4200 = (GetC(st_833, "steer", ref _ic4177[1409]) is var _t4201 && Truthy(_t4201) ? _t4201 : ((V)(0D)));
E_4175 = Lit(ref _sh[218], _ln[218], ((V)(1D)), ((V)(((60D + (ToNum(sw_4200) * 25D)) + (ToNum(fast_4176) * 70D)))), ((V)(((60D - (ToNum(sw_4200) * 25D)) + (ToNum(fast_4176) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_833, "v", ref _ic4177[1410])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4176) * 0.5)))), ((V)((ToNum(fast_4176) * 0.35))), ((V)((((-ToNum(sw_4200)) * 13D) + ((FdLibm.Sin((ToNum(t_4173) / 37D)) * ToNum(fast_4176)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_833, "s", ref _ic4177[1411]), SD0_56)) {
Object_assign(E_4175, Lit(ref _sh[219], _ln[219], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4173) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4173) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4173) / 90D)))))));
}
if ((GtN(GetC(st_833, "boostT", ref _ic4177[1412]), 0D) || GtN(GetC(st_833, "ha", ref _ic4177[1413]), 4D))) {
Object_assign(E_4175, Lit(ref _sh[220], _ln[220], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_833, "stun", ref _ic4177[1414]), 0D)) {
double u_4202 = 0;
u_4202 = (ToNum(GetC(st_833, "stun", ref _ic4177[1415])) / 0.6);
Object_assign(E_4175, Lit(ref _sh[221], _ln[221], ((V)(((FdLibm.Sin((ToNum(t_4173) / 40D)) * 12D) * u_4202))), ((V)((0.1 * u_4202))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_833, "mud", ref _ic4177[1416]), 0D)) {
Object_assign(E_4175, Lit(ref _sh[222], _ln[222], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_833, "phase", ref _ic4177[1417]), "fly")) {
double q_4203 = 0;
q_4203 = ((ToNum(t_4173) - ToNum(GetC(st_833, "tf", ref _ic4177[1418]))) / 1000D);
E_4175 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_832, V.Undef, ((V)(q_4203)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4203 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4203 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_833, "phase", ref _ic4177[1419]), "dive")) {
if (Truthy(dive_830)) {
InvokeC(dive_830, "update", ref _mc4188[500], dt_4172, t_4173);
}
return default;
}
if (SEqS(GetC(st_833, "phase", ref _ic4177[1420]), "pool")) {
InvokeC(pool_829, "update", ref _mc4188[501], dt_4172, t_4173);
return default;
}
InvokeC(me_821, "pose", ref _mc4188[502], E_4175);
SetC(st_833, "yaw", Call(lerp_19, V.Undef, GetC(st_833, "yaw", ref _ic4177[1421]), ((V)((58D + (SEqS(GetC(st_833, "phase", ref _ic4177[1423]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_833, "steer", ref _ic4177[1422]) is var _t4204 && Truthy(_t4204) ? _t4204 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4172)) * 6D)))))), ref _ic4177[1424]);
InvokeC(me_821, "yaw", ref _mc4188[503], GetC(st_833, "yaw", ref _ic4177[1425]));
Call(camera_853, V.Undef, dt_4172, t_4173);
Call(place_854, V.Undef, t_4173, dt_4172);
Call(hud__855, V.Undef, dt_4172, t_4173);
Call(windSet_819, V.Undef, GetC(st_833, "v", ref _ic4177[1426]), ((SEqS(GetC(st_833, "phase", ref _ic4177[1427]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4177[1428]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_847 = V.Null;
NOAC_848 = (!(Truthy((GetC(GV("window", ref _ic3623[1429]), "AudioContext", ref _ic3623[1430]) is var _t4205 && Truthy(_t4205) ? _t4205 : GetC(GV("window", ref _ic3623[1431]), "webkitAudioContext", ref _ic3623[1432])))) ? V.True : V.False);
snd_849 = Fn((V _arrowThis4212, int _argc4206, V _a4208, V _a4209, V _a4210, V _a4211, V[] _rest4207) => {
MC[] _mc4214 = _mc;
IC[] _ic4213 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4213[1433]), "getItem", ref _mc4214[504], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4215) {
V e_4216 = default;
e_4216 = Caught(_ex4215);

}
try {
if (!(Truthy(AC2_847))) {
AC2_847 = New((GetC(GV("window", ref _ic4213[1434]), "AudioContext", ref _ic4213[1435]) is var _t4217 && Truthy(_t4217) ? _t4217 : GetC(GV("window", ref _ic4213[1436]), "webkitAudioContext", ref _ic4213[1437])));
}
if (SEqS(GetC(AC2_847, "state", ref _ic4213[1438]), "suspended")) {
InvokeC(AC2_847, "resume", ref _mc4214[505]);
}
} catch (System.Exception _ex4218) {
V e_4219 = default;
e_4219 = Caught(_ex4218);
return V.Null;
}
return AC2_847;
return default;
}, 0, "", true);
friends_828 = InvokeC(InvokeC(ctx_736, "opponent", ref _mc3971[508], ((V)(4D))), "map", ref _mc3971[509], Fn((V _arrowThis4228, int _argc4220, V key_4226, V i_4227, V _a4224, V _a4225, V[] _rest4221) => {
MC[] _mc4230 = _mc;
V c_4229 = default;
c_4229 = InvokeC(ctx_736, "creature", ref _mc4230[506], key_4226, Lit(ref _sh[223], _ln[223], ((V)((SEqN(i_4227, 1D) ? (-20D) : (SEqN(i_4227, 2D) ? 20D : 0D))))));
InvokeC(c_4229, "set", ref _mc4230[507], ((V)((-600D))), ((V)(342D)), ((V)(128D)));
return Lit(ref _sh[224], _ln[224], c_4229, key_4226);
return default;
}, 2, "", true));
Call(pace_838, V.Undef, ((V)(6D)), ((V)(1D)));
Call(reset_840, V.Undef);
Call(camera_853, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_854, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__855, V.Undef, ((V)(0D)), ((V)(0D)));
return api_842;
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
