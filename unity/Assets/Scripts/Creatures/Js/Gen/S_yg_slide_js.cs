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
        static double H1003(double px_1004) { return (px_1004 / 52D); }
        // eo (yg-slide.js:722), called directly
        static double H2482(double x_2414) { return (1D - ((1D - x_2414) * (1D - x_2414))); }
        // r4 (yg-slide.js:476), called directly
        static double H2989(double x_2975) { return (Round((x_2975 * 10000D)) / 10000D); }
        // SMf (yg-slide.js:136), called directly
        static double H3710(double x_3651) { x_3651 = Max(0D, Min(1D, x_3651)); return ((x_3651 * x_3651) * (3D - (2D * x_3651))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1440);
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
MC[] _mc4235 = _mc;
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
InvokeC(YG_16, "add", ref _mc4235[507], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_67).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self729, int _argc730, V ctx_736, V _a733, V _a734, V _a735, V[] _rest731) => {
MC[] _mc3975 = _mc;
IC[] _ic3627 = _ic;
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
V unflash_846 = default;
V transition_847 = default;
V AC2_848 = default;
V NOAC_849 = default;
V snd_850 = default;
V beep_851 = default;
V diveScene_852 = default;
V poolScene_853 = default;
V camera_854 = default;
V place_855 = default;
V hud__856 = default;
if (_self729.IsNullish) _self729 = GlobalV;
sortIn_770 = Fn((V _self857, int _argc858, V o_864, V fr_865, V _a862, V _a863, V[] _rest859) => {
MC[] _mc871 = _mc;
IC[] _ic869 = _ic;
V par_866 = default;
V @ref_867 = default;
if (_self857.IsNullish) _self857 = GlobalV;
par_866 = (Truthy(fr_865) ? gFront_759 : gBack_755);
@ref_867 = V.Null;
{
V c_868 = default;
c_868 = GetC(par_866, "firstChild", ref _ic869[40]);
while (true) {
if (!(Truthy(c_868))) break;
if (Gt(GetC(c_868, "_d", ref _ic869[41]), GetC(o_864, "d", ref _ic869[42]))) {
@ref_867 = c_868;
break;
}
c_868 = GetC(c_868, "nextSibling", ref _ic869[43]);
}
}
SetC(GetC(o_864, "el", ref _ic869[45]), "_d", GetC(o_864, "d", ref _ic869[44]), ref _ic869[46]);
InvokeC(par_866, "insertBefore", ref _mc871[26], GetC(o_864, "el", ref _ic869[47]), @ref_867);
SetC(o_864, "fr", fr_865, ref _ic869[48]);
return default;
}, 2, "sortIn", false);
addStand_771 = Fn((V _self872, int _argc873, V html_879, V s_880, V l_881, V h_882, V[] _rest874) => {
MC[] _mc887 = _mc;
IC[] _ic886 = _ic;
V el_883 = default;
V o_884 = default;
if (_self872.IsNullish) _self872 = GlobalV;
el_883 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_880, l_881, (h_882 is var _t885 && Truthy(_t885) ? _t885 : ((V)(0D)))))).S(")").End()))));
SetC(el_883, "innerHTML", html_879, ref _ic886[49]);
o_884 = Lit(ref _sh[31], _ln[31], el_883, CallT(Wp_29, V.Undef, s_880, l_881, ((V)(0D))).Get(1), V.Null);
PushC(stands_768, ref _mc887[27], o_884);
Call(sortIn_770, V.Undef, o_884, (Gt(GetC(o_884, "d", ref _ic886[50]), riderD_769) ? V.True : V.False));
return o_884;
return default;
}, 4, "addStand", false);
dropStand_772 = Fn((V _self888, int _argc889, V o_895, V _a892, V _a893, V _a894, V[] _rest890) => {
MC[] _mc898 = _mc;
IC[] _ic897 = _ic;
V i_896 = default;
if (_self888.IsNullish) _self888 = GlobalV;
InvokeC(GetC(o_895, "el", ref _ic897[51]), "remove", ref _mc898[28]);
i_896 = InvokeC(stands_768, "indexOf", ref _mc898[29], o_895);
if (GeN(i_896, 0D)) {
InvokeC(stands_768, "splice", ref _mc898[30], i_896, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_780 = Fn((V _self899, int _argc900, V a_906, V b_907, V _a904, V _a905, V[] _rest901) => {
MC[] _mc922 = _mc;
IC[] _ic911 = _ic;
V L_908 = default;
JsStrBuf d_909 = null;
V R_910 = default;
if (_self899.IsNullish) _self899 = GlobalV;
L_908 = GetK(LOOK_66, look_741);
d_909 = new JsStrBuf("");
if (Le(b_907, a_906)) {
return ((V)(d_909.Str));
}
if (Truthy(GetC(L_908, "bands", ref _ic911[52]))) {
V n_912 = default;
n_912 = GetLen(GetC(L_908, "bands", ref _ic911[53]));
InvokeC(GetC(L_908, "bands", ref _ic911[54]), "forEach", ref _mc922[31], Fn((V _arrowThis921, int _argc913, V c_919, V i_920, V _a917, V _a918, V[] _rest914) => {
d_909.S("<path d=\"").V(Call(qh_777, V.Undef, a_906, b_907, ((V)(((-1D) + ((2D * ToNum(i_920)) / ToNum(n_912))))), ((V)(((-1D) + ((2D * ToNum(Add(i_920, ((V)(1D))))) / ToNum(n_912))))), ((V)(0D)))).S("\" fill=\"").V(c_919).S("\" stroke=\"").V(c_919).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_923 = 0;
s_923 = (System.Math.Floor((ToNum(a_906) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_923)), b_907))) break;
double x0_925 = 0;
double x1_926 = 0;
x0_925 = Max(s_923, ToNum(a_906));
x1_926 = Min((s_923 + 36D), ToNum(b_907));
d_909.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_925)), ((V)(x1_926)), ((V)((-1D))), ((V)(1D)), Call(HS_62, V.Undef, ((V)(x0_925))), Call(HS_62, V.Undef, ((V)(x1_926))))).S("\" fill=\"").V(GetIdx(GetC(L_908, "planks", ref _ic911[55]), ((double)(ToInt32(Round((s_923 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_908, "seam", ref _ic911[56])).S("\" stroke-width=\"1\"/>");
s_923 = (s_923 + 36D);
}
}
}
if (Truthy(GetC(L_908, "gut", ref _ic911[57]))) {
d_909.S("<path d=\"").V(Call(qh_777, V.Undef, a_906, b_907, ((V)((-1D))), ((V)((-0.9))), ((V)(0D)))).V(Call(qh_777, V.Undef, a_906, b_907, ((V)(0.9)), ((V)(1D)), ((V)(0D)))).S("\" fill=\"").V(GetC(L_908, "gut", ref _ic911[58])).S("\"/>");
d_909.S("<path d=\"").V(Call(edge2_779, V.Undef, a_906, b_907, ((V)((-0.9))), ((V)(0D)))).V(Call(edge2_779, V.Undef, a_906, b_907, ((V)(0.9)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V((GetC(L_908, "ol", ref _ic911[59]) is var _t927 && Truthy(_t927) ? _t927 : ((V)("#4b3b22")))).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.4\"/>");
}
{
foreach (V _k928 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_929 = default;
lb_929 = _k928;
{
double s_930 = 0;
s_930 = (System.Math.Floor((ToNum(a_906) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_930)), b_907))) break;
double x0_932 = 0;
double x1_933 = 0;
x0_932 = Max(s_930, ToNum(a_906));
x1_933 = Min((s_930 + 42D), ToNum(b_907));
if ((x1_933 > x0_932)) {
d_909.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_932)), ((V)(x1_933)), ((V)((ToNum(lb_929) - 0.04))), Add(lb_929, ((V)(0.04))), Call(HS_62, V.Undef, ((V)(x0_932))), Call(HS_62, V.Undef, ((V)(x1_933))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_908, "lane", ref _ic911[60]) is var _t934 && Truthy(_t934) ? _t934 : ((V)(1D)))).S("\"/>");
}
s_930 = (s_930 + 70D);
}
}
}
}
{
foreach (V _k935 in new JsIter(LANES_39)) {
V lc_936 = default;
lc_936 = _k935;
{
double s_937 = 0;
s_937 = ((System.Math.Ceiling((ToNum(a_906) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_937 + 30D))), b_907))) break;
d_909.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_937)), ((V)((ToNum(lc_936) - 0.22))), Call(HS_62, V.Undef, ((V)(s_937)))), Call(Wp_29, V.Undef, ((V)((s_937 + 22D))), lc_936, Call(HS_62, V.Undef, ((V)((s_937 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_937)), Add(lc_936, ((V)(0.22))), Call(HS_62, V.Undef, ((V)(s_937)))), Call(Wp_29, V.Undef, ((V)((s_937 - 12D))), Add(lc_936, ((V)(0.22))), Call(HS_62, V.Undef, ((V)((s_937 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_937 + 10D))), lc_936, Call(HS_62, V.Undef, ((V)((s_937 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_937 - 12D))), ((V)((ToNum(lc_936) - 0.22))), Call(HS_62, V.Undef, ((V)((s_937 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_908, "arrow", ref _ic911[61]) is var _t939 && Truthy(_t939) ? _t939 : ((V)(0.55)))).S("\"/>");
s_937 = (s_937 + 210D);
}
}
}
}
{
double s_940 = 0;
s_940 = (System.Math.Ceiling((ToNum(a_906) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_940)), b_907))) break;
V seam_942 = default;
seam_942 = (((s_940 % 150D) == 0D) ? V.True : V.False);
d_909.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_940)), ((V)((-1D))), Call(HS_62, V.Undef, ((V)(s_940)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_940)), ((V)(1D)), Call(HS_62, V.Undef, ((V)(s_940)))))).S("\" stroke=\"").V(GetC(L_908, "seam", ref _ic911[62])).S("\" stroke-width=\"").N((Truthy(seam_942) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_942) ? 0.75 : 0.45)).S("\"/>");
s_940 = (s_940 + 50D);
}
}
R_910 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_906)) + 7D))));
{
double k_943 = 0;
k_943 = 0D;
while (true) {
if (!((k_943 < 4D))) break;
V s_945 = default;
double l_946 = 0;
V e_947 = default;
s_945 = Add(a_906, ((V)((ToNum(Call(R_910, V.Undef)) * (ToNum(b_907) - ToNum(a_906))))));
l_946 = ((-0.8) + (ToNum(Call(R_910, V.Undef)) * 1.6));
e_947 = Add(Add(s_945, ((V)(26D))), ((V)((ToNum(Call(R_910, V.Undef)) * 20D))));
if (Lt(Add(s_945, ((V)(40D))), b_907)) {
d_909.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_945, ((V)(l_946)), Call(HS_62, V.Undef, s_945)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_947, ((V)(l_946)), Call(HS_62, V.Undef, e_947)))).S("\" stroke=\"").V(GetC(L_908, "shine", ref _ic911[63])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_943++;
}
}
return ((V)(d_909.Str));
return default;
}, 2, "surface", false);
addGround_785 = Fn((V _self948, int _argc949, V html_955, V s_956, V l_957, V _a954, V[] _rest950) => {
MC[] _mc965 = _mc;
IC[] _ic962 = _ic;
V par_958 = default;
V d_959 = default;
V el_960 = default;
V @ref_961 = default;
if (_self948.IsNullish) _self948 = GlobalV;
par_958 = (GtN(l_957, 0D) ? gLawnFar_746 : gLawnNear_762);
d_959 = CallT(Wp_29, V.Undef, s_956, l_957, ((V)(0D))).Get(1);
el_960 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_956, l_957, ((V)(0D))))).S(")").End()))));
SetC(el_960, "innerHTML", html_955, ref _ic962[64]);
SetC(el_960, "_d", d_959, ref _ic962[65]);
@ref_961 = V.Null;
{
V c_963 = default;
c_963 = GetC(par_958, "firstChild", ref _ic962[66]);
while (true) {
if (!(Truthy(c_963))) break;
if (Gt(GetC(c_963, "_d", ref _ic962[67]), d_959)) {
@ref_961 = c_963;
break;
}
c_963 = GetC(c_963, "nextSibling", ref _ic962[68]);
}
}
InvokeC(par_958, "insertBefore", ref _mc965[32], el_960, @ref_961);
return Lit(ref _sh[33], _ln[33], el_960);
return default;
}, 3, "addGround", false);
buildChunk_788 = Fn((V _self966, int _argc967, V i_973, V _a970, V _a971, V _a972, V[] _rest968) => {
MC[] _mc1042 = _mc;
IC[] _ic1023 = _ic;
double s0_974 = 0;
double s1_975 = 0;
V R_976 = default;
V sec_977 = default;
JsStrBuf d_978 = null;
JsStrBuf dn_979 = null;
JsStrBuf dc_980 = null;
V dcf_981 = default;
V clear_982 = default;
V gl_983 = default;
V g_984 = default;
V gn_985 = default;
V gc_986 = default;
V gcf_987 = default;
V st_988 = default;
double n_989 = 0;
if (_self966.IsNullish) _self966 = GlobalV;
s0_974 = (ToNum(i_973) * CS_46);
s1_975 = (s0_974 + CS_46);
R_976 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_973) * 37D)))));
sec_977 = Call(secAt_59, V.Undef, ((V)(s0_974)));
d_978 = JsStrBuf.Local("");
dn_979 = JsStrBuf.Local("");
dc_980 = JsStrBuf.Local("");
dcf_981 = ((V)(""));
clear_982 = Fn((V _arrowThis998, int _argc990, V s_996, V lp_997, V _a994, V _a995, V[] _rest991) => {
return ((((LtN(s_996, 60D) && GtN(s_996, (T0_55 - 170D))) && GtN(lp_997, (-170D))) && LtN(lp_997, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_999 = 0;
k_999 = 0D;
while (true) {
if (!((k_999 < 4D))) break;
double s_1001 = 0;
double lp_1002 = 0;
s_1001 = (s0_974 + (ToNum(Call(R_976, V.Undef)) * CS_46));
lp_1002 = ((k_999 > 1D) ? ((-90D) - (ToNum(Call(R_976, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_976, V.Undef)) * 380D)));
if (Truthy(Call(clear_982, V.Undef, ((V)(s_1001)), ((V)(lp_1002))))) {
goto _cont1000;
}
d_978.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_976, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_976, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_999)), i_973))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1001)), ((V)(H1003(lp_1002))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_999) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont1000: ;
k_999++;
}
}
{
double k_1005 = 0;
k_1005 = 0D;
while (true) {
if (!((k_1005 < 26D))) break;
double s_1007 = 0;
double lp_1008 = 0;
Tup p_1009 = default;
double q_1010 = 0;
s_1007 = (s0_974 + (ToNum(Call(R_976, V.Undef)) * CS_46));
lp_1008 = ((k_1005 < 11D) ? ((-75D) - (ToNum(Call(R_976, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_976, V.Undef)) * 420D)));
p_1009 = CallT(Wp_29, V.Undef, ((V)(s_1007)), ((V)(H1003(lp_1008))), ((V)(0D)));
q_1010 = (0.8 + (ToNum(Call(R_976, V.Undef)) * 0.5));
if (Truthy(Call(clear_982, V.Undef, ((V)(s_1007)), ((V)(lp_1008))))) {
goto _cont1006;
}
d_978.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1009.Get(0)) - (4D * q_1010)))))).S(" ").V(Call(r2_20, V.Undef, p_1009.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1010))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1010))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1010))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1010))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1010))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1010))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1010))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1010))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont1006: ;
k_1005++;
}
}
{
double k_1011 = 0;
k_1011 = 0D;
while (true) {
if (!((k_1011 < 8D))) break;
double s_1013 = 0;
double lp_1014 = 0;
Tup p_1015 = default;
V c_1016 = default;
s_1013 = (s0_974 + (ToNum(Call(R_976, V.Undef)) * CS_46));
lp_1014 = (LtN(Call(R_976, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_976, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_976, V.Undef)) * 380D)));
p_1015 = CallT(Wp_29, V.Undef, ((V)(s_1013)), ((V)(H1003(lp_1014))), ((V)(0D)));
c_1016 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1011 % 4D));
if (Truthy(Call(clear_982, V.Undef, ((V)(s_1013)), ((V)(lp_1014))))) {
goto _cont1012;
}
{
double j_1017 = 0;
j_1017 = 0D;
while (true) {
if (!((j_1017 < 5D))) break;
d_978.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1015.Get(0), ((V)((FdLibm.Cos((j_1017 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1015.Get(1), ((V)((FdLibm.Sin((j_1017 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1016).S("\"/>");
j_1017++;
}
}
_cont1012: ;
k_1011++;
}
}
if (SEqS(sec_977, "farm")) {
{
double k_1019 = 0;
k_1019 = 0D;
while (true) {
if (!((k_1019 < 2D))) break;
double s_1021 = 0;
double lp_1022 = 0;
s_1021 = (s0_974 + (ToNum(Call(R_976, V.Undef)) * CS_46));
lp_1022 = (120D + (ToNum(Call(R_976, V.Undef)) * 200D));
d_978.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1019)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1021)), ((V)(H1003(lp_1022))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1019++;
}
}
}
if (((s0_974 < RS_48) && (s1_975 > SD0_56))) {
d_978.V(Call(shadow_782, V.Undef, ((V)(Max(s0_974, SD0_56))), ((V)(Min(s1_975, RS_48)))));
}
gl_983 = Call(ins_786, V.Undef, gLawn_745, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_973);
SetC(gl_983, "innerHTML", ((V)(d_978.Str)), ref _ic1023[69]);
d_978.Set("");
if (((s0_974 < RS_48) && (s1_975 > SD0_56))) {
double a_1024 = 0;
double b_1025 = 0;
a_1024 = Max(s0_974, SD0_56);
b_1025 = Min(s1_975, RS_48);
d_978.V(Add(Call(surface_780, V.Undef, ((V)(a_1024)), ((V)(b_1025))), Call(farWall_783, V.Undef, ((V)(a_1024)), ((V)(b_1025)))));
dn_979.V(Call(nearSide_784, V.Undef, ((V)(a_1024)), ((V)(b_1025))));
}
g_984 = Call(ins_786, V.Undef, gGround_751, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_973);
SetC(g_984, "innerHTML", ((V)(d_978.Str)), ref _ic1023[70]);
gn_985 = Call(ins_786, V.Undef, gNear_760, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_973);
SetC(gn_985, "innerHTML", ((V)(dn_979.Str)), ref _ic1023[71]);
{
double k_1026 = 0;
k_1026 = 0D;
while (true) {
if (!((k_1026 < 5D))) break;
double s_1028 = 0;
V hs_1029 = default;
V far_1030 = default;
double l_1031 = 0;
double h_1032 = 0;
double q_1033 = 0;
s_1028 = (s0_974 + (ToNum(Call(R_976, V.Undef)) * CS_46));
hs_1029 = Call(HS_62, V.Undef, ((V)(s_1028)));
far_1030 = (LtN(Call(R_976, V.Undef), 0.55) ? V.True : V.False);
l_1031 = (Truthy(far_1030) ? (1.7 + (ToNum(Call(R_976, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_976, V.Undef)) * 2.8)));
h_1032 = ((ToNum(hs_1029) - 70D) - (ToNum(Call(R_976, V.Undef)) * 200D));
q_1033 = (0.7 + (ToNum(Call(R_976, V.Undef)) * 0.8));
if ((GtN(hs_1029, 240D) && (h_1032 > 60D))) {
dc_980.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1028)), ((V)(l_1031)), ((V)(h_1032))))).S(")\">").V(Call(cloud_787, V.Undef, ((V)(q_1033)), ((V)("#d6eaf6")))).S("</g>");
}
k_1026++;
}
}
Call(R_976, V.Undef);
Call(R_976, V.Undef);
Call(R_976, V.Undef);
Call(R_976, V.Undef);
Call(R_976, V.Undef);
gc_986 = Call(ins_786, V.Undef, gCloud_749, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_973);
SetC(gc_986, "innerHTML", ((V)(dc_980.Str)), ref _ic1023[72]);
gcf_987 = Call(ins_786, V.Undef, gCloudF_763, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_973);
SetC(gcf_987, "innerHTML", dcf_981, ref _ic1023[73]);
st_988 = Arr();
n_989 = (8D + System.Math.Floor((ToNum(Call(R_976, V.Undef)) * 4D)));
{
double k_1034 = 0;
k_1034 = 0D;
while (true) {
if (!((k_1034 < n_989))) break;
double s_1036 = 0;
V far_1037 = default;
V r_1038 = default;
V html_1039 = default;
V lp_1040 = default;
s_1036 = (s0_974 + (ToNum(Call(R_976, V.Undef)) * CS_46));
far_1037 = (LtN(Call(R_976, V.Undef), 0.62) ? V.True : V.False);
r_1038 = Call(R_976, V.Undef);
html_1039 = V.Undef;
lp_1040 = V.Undef;
if (Truthy(far_1037)) {
lp_1040 = ((V)((95D + (ToNum(Call(R_976, V.Undef)) * 380D))));
html_1039 = (SEqS(sec_977, "farm") ? (LtN(r_1038, 0.6) ? Call(sunflower_80, V.Undef) : Call(tree_72, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_977, "sprinkle") ? (LtN(r_1038, 0.45) ? Call(sprinkler_76, V.Undef) : (LtN(r_1038, 0.7) ? Call(pinwheel_75, V.Undef, ((V)("#5cb8ff"))) : Call(tree_72, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_977, "garden") ? (LtN(r_1038, 0.3) ? Call(birdhouse_77, V.Undef) : (LtN(r_1038, 0.55) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1038, 0.65) && GtN(lp_1040, 200D)) ? Call(shed_78, V.Undef) : Call(tree_72, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1038, 0.5) ? Call(tree_72, V.Undef, ((V)((0.8 + (ToNum(Call(R_976, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1038, 0.75) ? Call(bush_73, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_75, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1040 = ((V)(((-85D) - (ToNum(Call(R_976, V.Undef)) * 30D))));
html_1039 = (LtN(r_1038, 0.45) ? Call(flowers_74, V.Undef, ((V)(((ToNum(i_973) * 7D) + k_1034)))) : (LtN(r_1038, 0.55) ? Call(flowers_74, V.Undef, ((V)((((ToNum(i_973) * 7D) + k_1034) + 3D)))) : (LtN(r_1038, 0.65) ? Call(pinwheel_75, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1034 % 3D))) : ((V)("")))));
if (GeN(r_1038, 0.65)) {
lp_1040 = ((V)(((-140D) - (ToNum(Call(R_976, V.Undef)) * 180D))));
html_1039 = (GtN(r_1038, 0.9) ? Call(tree_72, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1038, 0.8) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)((SEqS(sec_977, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1038, 0.72) ? Call(fence_85, V.Undef, ((V)((84D + (Round((ToNum(Call(R_976, V.Undef)) * 3D)) * 14D))))) : Call(bed_86, V.Undef, ((V)(((ToNum(i_973) * 5D) + k_1034)))))));
}
}
if (Truthy((html_1039 is var _t1041 && !Truthy(_t1041) ? _t1041 : (!(Truthy(Call(clear_982, V.Undef, ((V)(s_1036)), lp_1040))) ? V.True : V.False)))) {
PushC(st_988, ref _mc1042[33], Call(addGround_785, V.Undef, html_1039, ((V)(s_1036)), ((V)(H1003(ToNum(lp_1040))))));
}
k_1034++;
}
}
InvokeC(chunks_773, "set", ref _mc1042[34], i_973, Lit(ref _sh[34], _ln[34], g_984, gn_985, gl_983, gc_986, gcf_987, st_988));
return default;
}, 1, "buildChunk", false);
dropChunk_789 = Fn((V _self1043, int _argc1044, V i_1050, V _a1047, V _a1048, V _a1049, V[] _rest1045) => {
MC[] _mc1052 = _mc;
IC[] _ic1053 = _ic;
V c_1051 = default;
if (_self1043.IsNullish) _self1043 = GlobalV;
c_1051 = InvokeC(chunks_773, "get", ref _mc1052[35], i_1050);
if (!(Truthy(c_1051))) {
return default;
}
InvokeC(GetC(c_1051, "g", ref _ic1053[74]), "remove", ref _mc1052[36]);
InvokeC(GetC(c_1051, "gn", ref _ic1053[75]), "remove", ref _mc1052[37]);
InvokeC(GetC(c_1051, "gl", ref _ic1053[76]), "remove", ref _mc1052[38]);
InvokeC(GetC(c_1051, "gc", ref _ic1053[77]), "remove", ref _mc1052[39]);
InvokeC(GetC(c_1051, "gcf", ref _ic1053[78]), "remove", ref _mc1052[40]);
InvokeC(GetC(c_1051, "st", ref _ic1053[79]), "forEach", ref _mc1052[41], dropStand_772);
InvokeC(chunks_773, "delete", ref _mc1052[42], i_1050);
return default;
}, 1, "dropChunk", false);
ensure_790 = Fn((V _self1054, int _argc1055, V sc_1061, V z_1062, V _a1059, V _a1060, V[] _rest1056) => {
MC[] _mc1066 = _mc;
double a_1063 = 0;
double b_1064 = 0;
if (_self1054.IsNullish) _self1054 = GlobalV;
a_1063 = System.Math.Floor(((ToNum(sc_1061) - (700D / ToNum(z_1062))) / CS_46));
b_1064 = System.Math.Floor((ToNum(Add(sc_1061, ((V)((1300D / ToNum(z_1062)))))) / CS_46));
{
foreach (V _k1065 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1066[43])).V)) {
V i_1067 = default;
i_1067 = _k1065;
if ((LtN(i_1067, a_1063) || GtN(i_1067, b_1064))) {
Call(dropChunk_789, V.Undef, i_1067);
}
}
}
{
double i_1068 = 0;
i_1068 = a_1063;
while (true) {
if (!((i_1068 <= b_1064))) break;
if (!(Truthy(InvokeC(chunks_773, "has", ref _mc1066[44], ((V)(i_1068)))))) {
Call(buildChunk_788, V.Undef, ((V)(i_1068)));
}
i_1068++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_791 = Fn((V _self1070, int _argc1071, V _a1073, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
MC[] _mc1120 = _mc;
IC[] _ic1109 = _ic;
V L_1077 = default;
JsStrBuf b_1078 = null;
JsStrBuf f_1079 = null;
double a_1080 = 0;
double z_1081 = 0;
double lN_1082 = 0;
double lF_1083 = 0;
double RT_1084 = 0;
V bar_1085 = default;
V fp_1086 = default;
double N_1087 = 0;
V sAt_1088 = default;
JsStrBuf lip_1089 = null;
V edge_1090 = default;
V rev_1091 = default;
V endArt_1092 = default;
V lipB_1093 = default;
JsStrBuf lipF_1094 = null;
V lad_1095 = default;
if (_self1070.IsNullish) _self1070 = GlobalV;
L_1077 = GetK(LOOK_66, look_741);
b_1078 = new JsStrBuf("");
f_1079 = JsStrBuf.Local("");
a_1080 = T0_55;
z_1081 = SD0_56;
lN_1082 = (-1.15);
lF_1083 = 1.15;
RT_1084 = (HT_60 + 56D);
bar_1085 = Fn((V _arrowThis1104, int _argc1096, V pts_1102, V w_1103, V _a1100, V _a1101, V[] _rest1097) => {
MC[] _mc1105 = _mc;
IC[] _ic1106 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1102, "map", ref _mc1105[45], P2_30), "join", ref _mc1105[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1077, "postD", ref _ic1106[80])).S("\" stroke-width=\"").V(Add(w_1103, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1102, "map", ref _mc1105[47], P2_30), "join", ref _mc1105[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1077, "post", ref _ic1106[81])).S("\" stroke-width=\"").V(w_1103).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1078.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1080 - 14D))), ((V)((z_1081 + 20D))), ((V)((lN_1082 - 0.15))), ((V)((lF_1083 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_775, V.Undef, L_1077, ((V)(a_1080)), ((V)(lF_1083)), ((V)(0D)), ((V)(RT_1084)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1077, ((V)(a_1080)), ((V)(lN_1082)), ((V)(0D)), ((V)(RT_1084)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1077, ((V)(z_1081)), ((V)(lF_1083)), ((V)(0D)), ((V)(RT_1084)), ((V)(7D))));
{
double h_1107 = 0;
h_1107 = 6D;
while (true) {
if (!(((h_1107 + 80D) < HT_60))) break;
b_1078.V(Add(Add(Add(Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lF_1083)), ((V)(h_1107))), Call(Wp_29, V.Undef, ((V)(z_1081)), ((V)(lF_1083)), ((V)((h_1107 + 80D))))), ((V)(3D))), Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1081)), ((V)(lF_1083)), ((V)(h_1107))), Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lF_1083)), ((V)((h_1107 + 80D))))), ((V)(3D)))), Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lN_1082)), ((V)(h_1107))), Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lF_1083)), ((V)((h_1107 + 80D))))), ((V)(3D)))), Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lF_1083)), ((V)(h_1107))), Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lN_1082)), ((V)((h_1107 + 80D))))), ((V)(3D)))));
h_1107 = (h_1107 + 92D);
}
}
b_1078.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1080)), ((V)(z_1081)), ((V)(lN_1082)), ((V)(lF_1083)), ((V)(HT_60)))).S("\" fill=\"").V(GetC(L_1077, "deck", ref _ic1109[82])).S("\" stroke=\"").V(GetC(L_1077, "postD", ref _ic1109[83])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1110 = 0;
s_1110 = (a_1080 + 22D);
while (true) {
if (!((s_1110 < (z_1081 - 5D)))) break;
b_1078.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1110)), ((V)(lN_1082)), ((V)(HT_60))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1110)), ((V)(lF_1083)), ((V)(HT_60))))).S("\" stroke=\"").V(GetC(L_1077, "postD", ref _ic1109[84])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1110 = (s_1110 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1120[49], Fn((V _arrowThis1119, int _argc1112, V h_1118, V _a1115, V _a1116, V _a1117, V[] _rest1113) => {
b_1078.V(Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lN_1082)), Add(((V)(HT_60)), h_1118)), Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lF_1083)), Add(((V)(HT_60)), h_1118)), Call(Wp_29, V.Undef, ((V)(z_1081)), ((V)(lF_1083)), Add(((V)(HT_60)), h_1118))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1121 = 0;
l_1121 = (lN_1082 + 0.38);
while (true) {
if (!((l_1121 < (lF_1083 - 0.1)))) break;
b_1078.V(Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(l_1121)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(l_1121)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
l_1121 = (l_1121 + 0.38);
}
}
{
double s_1123 = 0;
s_1123 = (a_1080 + 30D);
while (true) {
if (!((s_1123 < (z_1081 - 8D)))) break;
b_1078.V(Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1123)), ((V)(lF_1083)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(s_1123)), ((V)(lF_1083)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
s_1123 = (s_1123 + 30D);
}
}
b_1078.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1081)), ((V)(lF_1083)), ((V)((RT_1084 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1081)), ((V)(lF_1083)), ((V)((RT_1084 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1077, "bands", ref _ic1109[86])) ? GetI(GetC(L_1077, "bands", ref _ic1109[85]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1077, "postD", ref _ic1109[87])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lF_1083)), ((V)((RT_1084 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lF_1083)), ((V)((RT_1084 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1077, "bands", ref _ic1109[89])) ? GetI(GetC(L_1077, "bands", ref _ic1109[88]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1077, "postD", ref _ic1109[90])).S("\" stroke-width=\"1.5\"/>");
fp_1086 = Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lN_1082)), ((V)(RT_1084)));
b_1078.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1086)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1086, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1077, "postD", ref _ic1109[91])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1086, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1086, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1087 = 12D;
sAt_1088 = Fn((V _arrowThis1132, int _argc1125, V j_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
return ((V)((RS_48 + (((LEN_47 - RS_48) * ToNum(j_1131)) / N_1087))));
}, 1, "", true);
lip_1089 = new JsStrBuf("");
{
double j_1133 = 0;
j_1133 = 0D;
while (true) {
if (!((j_1133 < N_1087))) break;
V s0_1135 = default;
V s1_1136 = default;
V h0_1137 = default;
V h1_1138 = default;
s0_1135 = Call(sAt_1088, V.Undef, ((V)(j_1133)));
s1_1136 = Call(sAt_1088, V.Undef, ((V)((j_1133 + 1D))));
h0_1137 = Call(HS_62, V.Undef, s0_1135);
h1_1138 = Call(HS_62, V.Undef, s1_1136);
if (Truthy(GetC(L_1077, "bands", ref _ic1109[92]))) {
InvokeC(GetC(L_1077, "bands", ref _ic1109[94]), "forEach", ref _mc1120[50], Fn((V _arrowThis1147, int _argc1139, V c_1145, V i_1146, V _a1143, V _a1144, V[] _rest1140) => {
IC[] _ic1149 = _ic;
V n_1148 = default;
n_1148 = GetLen(GetC(L_1077, "bands", ref _ic1149[93]));
lip_1089.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1135, s1_1136, ((V)(((-1D) + ((2D * ToNum(i_1146)) / ToNum(n_1148))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1146, ((V)(1D))))) / ToNum(n_1148))))), h0_1137, h1_1138)).S("\" fill=\"").V(c_1145).S("\" stroke=\"").V(c_1145).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1089.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1135, s1_1136, ((V)((-1D))), ((V)(1D)), h0_1137, h1_1138)).S("\" fill=\"").V(GetIdx(GetC(L_1077, "planks", ref _ic1109[95]), ((double)(ToInt32(j_1133) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1077, "seam", ref _ic1109[96])).S("\" stroke-width=\"1\"/>");
}
lip_1089.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1135, ((V)((-1D))), h0_1137))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1135, ((V)(1D)), h0_1137))).S("\" stroke=\"").V(GetC(L_1077, "seam", ref _ic1109[97])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1133++;
}
}
edge_1090 = Fn((V _arrowThis1158, int _argc1150, V l_1156, V dh_1157, V _a1154, V _a1155, V[] _rest1151) => {
MC[] _mc1162 = _mc;
V o_1159 = default;
o_1159 = Arr();
{
double j_1160 = 0;
j_1160 = 0D;
while (true) {
if (!((j_1160 <= N_1087))) break;
PushC(o_1159, ref _mc1162[51], Call(Wp_29, V.Undef, Call(sAt_1088, V.Undef, ((V)(j_1160))), l_1156, Add(Call(HS_62, V.Undef, Call(sAt_1088, V.Undef, ((V)(j_1160)))), dh_1157)));
j_1160++;
}
}
return o_1159;
return default;
}, 2, "", true);
rev_1091 = Fn((V _arrowThis1170, int _argc1163, V q_1169, V _a1166, V _a1167, V _a1168, V[] _rest1164) => {
MC[] _mc1171 = _mc;
return InvokeC(InvokeC(q_1169, "slice", ref _mc1171[52]), "reverse", ref _mc1171[53]);
}, 1, "", true);
endArt_1092 = Fn((V _arrowThis1178, int _argc1172, V _a1174, V _a1175, V _a1176, V _a1177, V[] _rest1173) => {
V P_1179 = default;
double FZ_1180 = 0;
JsStrBuf e_1181 = null;
V pc_1182 = default;
P_1179 = FnTup((V _arrowThis1191, int _argc1183, V s_1189, V l_1190, V _a1187, V _a1188, V[] _rest1184) => {
return CallT(Wp_29, V.Undef, s_1189, l_1190, Add(Call(HS_62, V.Undef, s_1189), ((V)(0.6))));
}, 2, "", true);
FZ_1180 = (RS_48 - 1080D);
e_1181 = JsStrBuf.Local("");
{
double r_1192 = 0;
r_1192 = 0D;
while (true) {
if (!((r_1192 < 2D))) break;
{
double k_1194 = 0;
k_1194 = 0D;
while (true) {
if (!((k_1194 < 10D))) break;
e_1181.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1179, V.Undef, ((V)((FZ_1180 + (r_1192 * 26D)))), ((V)(((-1D) + (k_1194 / 5D))))), Call(P_1179, V.Undef, ((V)((FZ_1180 + ((r_1192 + 1D) * 26D)))), ((V)(((-1D) + (k_1194 / 5D))))), Call(P_1179, V.Undef, ((V)((FZ_1180 + ((r_1192 + 1D) * 26D)))), ((V)(((-1D) + ((k_1194 + 1D) / 5D))))), Call(P_1179, V.Undef, ((V)((FZ_1180 + (r_1192 * 26D)))), ((V)(((-1D) + ((k_1194 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1192 + k_1194)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1194++;
}
}
r_1192++;
}
}
pc_1182 = Fn((V _arrowThis1203, int _argc1196, V q_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
MC[] _mc1211 = _mc;
V o_1204 = default;
o_1204 = Arr();
{
double j_1205 = 0;
j_1205 = 0D;
while (true) {
if (!(Lt(((V)(j_1205)), GetLen(q_1202)))) break;
V A_1207 = default;
V B_1208 = default;
A_1207 = GetIdx(q_1202, j_1205);
B_1208 = GetIdx(q_1202, ((j_1205 + 1D) % ToNum(GetLen(q_1202))));
{
double m_1209 = 0;
m_1209 = 0D;
while (true) {
if (!((m_1209 < 4D))) break;
PushC(o_1204, ref _mc1211[54], Call(P_1179, V.Undef, Call(lerp_19, V.Undef, GetI(A_1207, 0), GetI(B_1208, 0), ((V)((m_1209 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1207, 1), GetI(B_1208, 1), ((V)((m_1209 / 4D))))));
m_1209++;
}
}
j_1205++;
}
}
return o_1204;
return default;
}, 1, "", true);
{
double s0_1212 = 0;
s0_1212 = (LEN_47 - 246D);
while (true) {
if (!((s0_1212 > (FZ_1180 + 60D)))) break;
e_1181.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1182, V.Undef, Arr(Arr(((V)(s0_1212)), ((V)((-0.92)))), Arr(((V)((s0_1212 + 170D))), ((V)(0D))), Arr(((V)(s0_1212)), ((V)(0.92))), Arr(((V)((s0_1212 + 64D))), ((V)(0.92))), Arr(((V)((s0_1212 + 234D))), ((V)(0D))), Arr(((V)((s0_1212 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1212 = (s0_1212 - 260D);
}
}
return ((V)(e_1181.Str));
return default;
}, 0, "", true);
lipB_1093 = Call(shadow_782, V.Undef, ((V)(RS_48)), ((V)((LEN_47 + 10D))));
lipB_1093 = ((V)(JsStrBuf.Begin().V(lipB_1093).S(lip_1089.Str).V(Call(endArt_1092, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1090, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1120[55], Call(rev_1091, V.Undef, Call(edge_1090, V.Undef, ((V)(1D)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1077, "face", ref _ic1109[98])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1090, V.Undef, ((V)(1D)), ((V)(WH_51))), "concat", ref _mc1120[56], Call(rev_1091, V.Undef, Call(edge_1090, V.Undef, ((V)(1.12)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1077, "top", ref _ic1109[99])).S("\" stroke=\"").V(GetC(L_1077, "side", ref _ic1109[100])).S("\" stroke-width=\"1\"/>").End()));
lipF_1094 = JsStrBuf.Local("");
lipF_1094.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1090, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1120[57], Call(rev_1091, V.Undef, Call(edge_1090, V.Undef, ((V)((-1.12))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1077, "side", ref _ic1109[101])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1090, V.Undef, ((V)((-1.12))), ((V)(WH_51))), "concat", ref _mc1120[58], Call(rev_1091, V.Undef, Call(edge_1090, V.Undef, ((V)((-1D))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1077, "top", ref _ic1109[102])).S("\" stroke=\"").V(GetC(L_1077, "side", ref _ic1109[103])).S("\" stroke-width=\"1\"/>");
{
V hE_1214 = default;
V cap_1215 = default;
hE_1214 = Call(HS_62, V.Undef, ((V)(LEN_47)));
cap_1215 = Fn((V _arrowThis1224, int _argc1216, V l0_1222, V l1_1223, V _a1220, V _a1221, V[] _rest1217) => {
IC[] _ic1225 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1222, ((V)((ToNum(hE_1214) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1223, ((V)((ToNum(hE_1214) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1223, Add(hE_1214, ((V)(WH_51)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1222, Add(hE_1214, ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1077, "side", ref _ic1225[104])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1093 = ((V)(JsStrBuf.Begin().V(lipB_1093).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), ((V)((ToNum(hE_1214) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), ((V)((ToNum(hE_1214) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), hE_1214), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), hE_1214)))).S("\" fill=\"").V(GetC(L_1077, "side", ref _ic1109[105])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1D))), Add(hE_1214, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1D)), Add(hE_1214, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1215, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1094.V(Call(cap_1215, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_750, "innerHTML", ((V)(b_1078.Str)), ref _ic1109[106]);
SetC(gEnd_752, "innerHTML", lipB_1093, ref _ic1109[107]);
SetC(gEndF_761, "innerHTML", ((V)(lipF_1094.Str)), ref _ic1109[108]);
f_1079.V(Add(Call(post_775, V.Undef, L_1077, ((V)(a_1080)), ((V)(lN_1082)), ((V)(0D)), ((V)(RT_1084)), ((V)(7D))), Call(post_775, V.Undef, L_1077, ((V)(z_1081)), ((V)(lN_1082)), ((V)(0D)), ((V)(RT_1084)), ((V)(7D)))));
lad_1095 = FnTup((V _arrowThis1233, int _argc1226, V s_1232, V _a1229, V _a1230, V _a1231, V[] _rest1227) => {
return new Tup(Call(Wp_29, V.Undef, s_1232, ((V)((lN_1082 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1232, ((V)(lN_1082)), ((V)((HT_60 + 18D)))));
}, 1, "", true);
f_1079.V(Add(Call(bar_1085, V.Undef, Call(lad_1095, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1085, V.Undef, Call(lad_1095, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1234 = 0;
h_1234 = 6D;
while (true) {
if (!(((h_1234 + 80D) < HT_60))) break;
f_1079.V(Add(Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lN_1082)), ((V)(h_1234))), Call(Wp_29, V.Undef, ((V)(z_1081)), ((V)(lN_1082)), ((V)((h_1234 + 80D))))), ((V)(3D))), Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1081)), ((V)(lN_1082)), ((V)(h_1234))), Call(Wp_29, V.Undef, ((V)(a_1080)), ((V)(lN_1082)), ((V)((h_1234 + 80D))))), ((V)(3D)))));
h_1234 = (h_1234 + 92D);
}
}
{
double k_1236 = 0;
k_1236 = 1D;
while (true) {
if (!((k_1236 <= 38D))) break;
double h_1238 = 0;
double l_1239 = 0;
h_1238 = ((k_1236 * HT_60) / 39D);
l_1239 = ((lN_1082 - 1D) + ((1D * h_1238) / (HT_60 + 18D)));
f_1079.V(Call(bar_1085, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1239)), ((V)(h_1238))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1239)), ((V)(h_1238)))), ((V)(3D))));
k_1236++;
}
}
SetC(gStartF_758, "innerHTML", ((V)(f_1079.Str)), ref _ic1109[109]);
return default;
}, 0, "buildStatic", false);
gen_795 = Fn((V _self1240, int _argc1241, V seed_1247, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
MC[] _mc1321 = _mc;
V R_1248 = default;
V @out_1249 = default;
V SW_1250 = default;
V OUT_1251 = default;
double sw_1252 = 0;
V add_1253 = default;
V LN_1254 = default;
V rampRow_1255 = default;
double s_1256 = 0;
double GAP_1257 = 0;
double GAPL_1258 = 0;
V res_1259 = default;
V rowS_1260 = default;
double sh_1261 = 0;
double aft_1262 = 0;
if (_self1240.IsNullish) _self1240 = GlobalV;
R_1248 = Call(rnd_37, V.Undef, seed_1247);
@out_1249 = Arr();
SW_1250 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1251 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1252 = 0D;
add_1253 = Fn((V _arrowThis1273, int _argc1263, V t_1269, V s_1270, V l_1271, V x_1272, V[] _rest1264) => {
MC[] _mc1274 = _mc;
if (Truthy(GetK(OUT_1251, t_1269))) {
t_1269 = GetIdx(SW_1250, (sw_1252++ % 3D));
}
PushC(@out_1249, ref _mc1274[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1269, s_1270, l_1271, ((V)(0D))), GetK(DEF_65, t_1269), x_1272));
return default;
}, 4, "", true);
LN_1254 = LANES_39;
rampRow_1255 = Fn((V _arrowThis1282, int _argc1275, V s_1281, V _a1278, V _a1279, V _a1280, V[] _rest1276) => {
V r_1283 = default;
double n_1284 = 0;
double a_1285 = 0;
r_1283 = Call(R_1248, V.Undef);
n_1284 = (LtN(r_1283, 0.4) ? 1D : (LtN(r_1283, 0.8) ? 2D : 3D));
a_1285 = System.Math.Floor((ToNum(Call(R_1248, V.Undef)) * (4D - n_1284)));
Call(add_1253, V.Undef, ((V)("ramp")), s_1281, ((V)((ToNum(Add(GetIdx(LN_1254, a_1285), GetIdx(LN_1254, ((a_1285 + n_1284) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1284) - 0.03))))), ((V)(n_1284))));
Call(add_1253, V.Undef, ((V)("log")), Add(s_1281, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1256 = 740D;
while ((s_1256 < (RS_48 - 1150D))) {
V sec_1286 = default;
V r_1287 = default;
double ai_1288 = 0;
V A_1289 = default;
V B_1290 = default;
V soft_1291 = default;
sec_1286 = Call(secAt_59, V.Undef, ((V)(s_1256)));
r_1287 = Call(R_1248, V.Undef);
ai_1288 = System.Math.Floor((ToNum(Call(R_1248, V.Undef)) * 3D));
A_1289 = GetIdx(LN_1254, ai_1288);
B_1290 = GetIdx(LN_1254, (((ai_1288 + 1D) + System.Math.Floor((ToNum(Call(R_1248, V.Undef)) * 2D))) % 3D));
soft_1291 = Fn((V _arrowThis1298, int _argc1292, V _a1294, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1248, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1286, "meadow")) {
if (LtN(r_1287, 0.34)) {
Call(add_1253, V.Undef, Call(soft_1291, V.Undef), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.6)) {
Call(add_1253, V.Undef, ((V)("slick")), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.85)) {
Call(add_1253, V.Undef, Call(soft_1291, V.Undef), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("slick")), ((V)((s_1256 + 20D))), B_1290);
} else {
if ((s_1256 > 3000D)) {
Call(rampRow_1255, V.Undef, ((V)(s_1256)));
} else {
Call(add_1253, V.Undef, Call(soft_1291, V.Undef), ((V)(s_1256)), A_1289);
}
}
}
}
} else {
if (SEqS(sec_1286, "garden")) {
if (LtN(r_1287, 0.25)) {
Call(add_1253, V.Undef, ((V)("gnome")), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.45)) {
Call(add_1253, V.Undef, ((V)("gnome")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("bucket")), ((V)((s_1256 + 200D))), B_1290);
} else {
if (LtN(r_1287, 0.6)) {
Call(add_1253, V.Undef, ((V)("mud")), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.8)) {
Call(add_1253, V.Undef, ((V)("slick")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("gnome")), ((V)((s_1256 + 190D))), A_1289);
} else {
if (LtN(r_1287, 0.9)) {
Call(add_1253, V.Undef, ((V)("gold")), ((V)(s_1256)), A_1289);
} else {
Call(rampRow_1255, V.Undef, ((V)(s_1256)));
}
}
}
}
}
} else {
if (SEqS(sec_1286, "farm")) {
if (LtN(r_1287, 0.25)) {
Call(add_1253, V.Undef, ((V)("hay")), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.45)) {
Call(add_1253, V.Undef, ((V)("hay")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("hay")), ((V)((s_1256 + 210D))), B_1290);
} else {
if (LtN(r_1287, 0.62)) {
Call(rampRow_1255, V.Undef, ((V)(s_1256)));
} else {
if (LtN(r_1287, 0.78)) {
Call(add_1253, V.Undef, ((V)("mud")), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.92)) {
Call(add_1253, V.Undef, ((V)("hay")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("slick")), ((V)(s_1256)), B_1290);
} else {
Call(add_1253, V.Undef, ((V)("hay")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("gold")), ((V)((s_1256 + 160D))), B_1290);
}
}
}
}
}
} else {
if (SEqS(sec_1286, "sprinkle")) {
if (LtN(r_1287, 0.28)) {
Call(add_1253, V.Undef, ((V)("slick")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("slick")), ((V)((s_1256 + 200D))), B_1290);
} else {
if (LtN(r_1287, 0.45)) {
Call(add_1253, V.Undef, ((V)("rock")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("slick")), ((V)(s_1256)), B_1290);
} else {
if (LtN(r_1287, 0.62)) {
Call(add_1253, V.Undef, ((V)("rock")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("rock")), ((V)((s_1256 + 210D))), B_1290);
} else {
if (LtN(r_1287, 0.74)) {
Call(add_1253, V.Undef, ((V)("mud")), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.86)) {
Call(add_1253, V.Undef, ((V)("gold")), ((V)(s_1256)), A_1289);
} else {
Call(rampRow_1255, V.Undef, ((V)(s_1256)));
}
}
}
}
}
} else {
if (LtN(r_1287, 0.3)) {
Call(add_1253, V.Undef, ((V)("rock")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("gnome")), ((V)((s_1256 + 210D))), B_1290);
} else {
if (LtN(r_1287, 0.55)) {
Call(add_1253, V.Undef, ((V)("slick")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("rock")), ((V)((s_1256 + 200D))), A_1289);
} else {
if (LtN(r_1287, 0.75)) {
Call(add_1253, V.Undef, ((V)("hay")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("slick")), ((V)(s_1256)), B_1290);
} else {
if (LtN(r_1287, 0.82)) {
Call(add_1253, V.Undef, ((V)("mud")), ((V)(s_1256)), A_1289);
} else {
if (LtN(r_1287, 0.92)) {
Call(rampRow_1255, V.Undef, ((V)(s_1256)));
} else {
Call(add_1253, V.Undef, ((V)("rock")), ((V)(s_1256)), A_1289);
Call(add_1253, V.Undef, ((V)("gold")), ((V)((s_1256 + 170D))), B_1290);
}
}
}
}
}
}
}
}
}
s_1256 = (s_1256 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1256 / LEN_47))))) * (0.88 + (ToNum(Call(R_1248, V.Undef)) * 0.3))));
}
GAP_1257 = 460D;
GAPL_1258 = 1150D;
res_1259 = Arr();
rowS_1260 = ((V)((-1000000000D)));
sh_1261 = 0D;
aft_1262 = 0D;
InvokeC(InvokeC(@out_1249, "sort", ref _mc1321[62], Fn((V _arrowThis1319, int _argc1311, V a_1317, V b_1318, V _a1315, V _a1316, V[] _rest1312) => {
IC[] _ic1320 = _ic;
return ((V)((ToNum(GetC(a_1317, "s", ref _ic1320[116])) - ToNum(GetC(b_1318, "s", ref _ic1320[117])))));
}, 2, "", true)), "forEach", ref _mc1321[63], Fn((V _arrowThis1306, int _argc1299, V q_1305, V _a1302, V _a1303, V _a1304, V[] _rest1300) => {
MC[] _mc1310 = _mc;
IC[] _ic1309 = _ic;
double g_1307 = 0;
double gp_1308 = 0;
OpSetC(q_1305, "s", 0, ((V)(sh_1261)), ref _ic1309[110]);
g_1307 = (ToNum(GetC(q_1305, "s", ref _ic1309[111])) - ToNum(rowS_1260));
if (SEqS(GetC(q_1305, "t", ref _ic1309[112]), "log")) {
rowS_1260 = GetC(q_1305, "s", ref _ic1309[113]);
aft_1262 = 1D;
PushC(res_1259, ref _mc1310[60], q_1305);
return default;
}
gp_1308 = (NumTruthy(aft_1262) ? GAPL_1258 : GAP_1257);
if (((g_1307 >= 40D) && (g_1307 < gp_1308))) {
sh_1261 = (sh_1261 + (gp_1308 - g_1307));
OpSetC(q_1305, "s", 0, ((V)((gp_1308 - g_1307))), ref _ic1309[114]);
}
if ((g_1307 >= 40D)) {
rowS_1260 = GetC(q_1305, "s", ref _ic1309[115]);
aft_1262 = 0D;
}
PushC(res_1259, ref _mc1310[61], q_1305);
return default;
}, 1, "", true));
return InvokeC(res_1259, "filter", ref _mc1321[64], Fn((V _arrowThis1329, int _argc1322, V q_1328, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
IC[] _ic1330 = _ic;
return ((LtN(GetC(q_1328, "s", ref _ic1330[118]), (RS_48 - 1150D)) && (!SEqS(GetC(q_1328, "t", ref _ic1330[119]), "slick") || LtN(Call(R_1248, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_796 = Fn((V _self1331, int _argc1332, V it_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
MC[] _mc1341 = _mc;
IC[] _ic1340 = _ic;
V html_1339 = default;
if (_self1331.IsNullish) _self1331 = GlobalV;
html_1339 = InvokeK(ART_71, GetC(it_1338, "t", ref _ic1340[120]), it_1338);
if (Truthy(GetC(it_1338, "flat", ref _ic1340[121]))) {
SetC(it_1338, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1338, "s", ref _ic1340[122]), GetC(it_1338, "l", ref _ic1340[123]), Call(HS_62, V.Undef, GetC(it_1338, "s", ref _ic1340[124]))))).S(")").End()))), gDecal_753), ref _ic1340[125]);
SetC(GetC(it_1338, "el", ref _ic1340[126]), "innerHTML", html_1339, ref _ic1340[127]);
} else {
SetC(it_1338, "o", Call(addStand_771, V.Undef, html_1339, GetC(it_1338, "s", ref _ic1340[128]), GetC(it_1338, "l", ref _ic1340[129]), Call(HS_62, V.Undef, GetC(it_1338, "s", ref _ic1340[130]))), ref _ic1340[131]);
SetC(it_1338, "el", GetC(GetC(it_1338, "o", ref _ic1340[132]), "el", ref _ic1340[133]), ref _ic1340[134]);
}
PushC(alive_794, ref _mc1341[65], it_1338);
return default;
}, 1, "spawn", false);
despawn_797 = Fn((V _self1342, int _argc1343, V it_1349, V _a1346, V _a1347, V _a1348, V[] _rest1344) => {
MC[] _mc1351 = _mc;
IC[] _ic1350 = _ic;
if (_self1342.IsNullish) _self1342 = GlobalV;
if (Truthy(GetC(it_1349, "o", ref _ic1350[135]))) {
Call(dropStand_772, V.Undef, GetC(it_1349, "o", ref _ic1350[136]));
} else {
if (Truthy(GetC(it_1349, "el", ref _ic1350[137]))) {
InvokeC(GetC(it_1349, "el", ref _ic1350[138]), "remove", ref _mc1351[66]);
}
}
SetC(it_1349, "el", SetC(it_1349, "o", V.Null, ref _ic1350[139]), ref _ic1350[140]);
return default;
}, 1, "despawn", false);
feed_798 = Fn((V _self1352, int _argc1353, V sc_1359, V z_1360, V _a1357, V _a1358, V[] _rest1354) => {
MC[] _mc1366 = _mc;
IC[] _ic1363 = _ic;
double lo_1361 = 0;
V hi_1362 = default;
if (_self1352.IsNullish) _self1352 = GlobalV;
lo_1361 = (ToNum(sc_1359) - (700D / ToNum(z_1360)));
hi_1362 = Add(sc_1359, ((V)((1300D / ToNum(z_1360)))));
while ((Lt(((V)(nextI_793)), GetLen(items_792)) && Lt(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1363[141]), hi_1362))) {
if (GtN(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1363[142]), lo_1361)) {
Call(spawn_796, V.Undef, GetIdx(items_792, nextI_793));
}
nextI_793++;
}
{
double i_1364 = 0;
i_1364 = (ToNum(GetLen(alive_794)) - 1D);
while (true) {
if (!((i_1364 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_794, i_1364), "s", ref _ic1363[143]), lo_1361)) {
Call(despawn_797, V.Undef, GetIdx(alive_794, i_1364));
InvokeC(alive_794, "splice", ref _mc1366[67], ((V)(i_1364)), ((V)(1D)));
}
i_1364--;
}
}
return default;
}, 2, "feed", false);
meter_812 = Fn((V _self1367, int _argc1368, V v_1374, V _a1371, V _a1372, V _a1373, V[] _rest1369) => {
MC[] _mc1382 = _mc;
IC[] _ic1386 = _ic;
double k_1375 = 0;
Tup tr_1376 = default;
V fl_1377 = default;
JsStrBuf sd_1378 = null;
if (_self1367.IsNullish) _self1367 = GlobalV;
k_1375 = Round(ToNum(v_1374));
if (Truthy((((k_1375 == spK_810) ? V.True : V.False) is var _t1381 && Truthy(_t1381) ? _t1381 : ((((V)(k_1375)) is var _t1379 && !Truthy(_t1379) ? _t1379 : (((ToNum(tNow_827) - ToNum(spAt_811)) < 125D) ? V.True : V.False)) is var _t1380 && !Truthy(_t1380) ? _t1380 : (Ge(tNow_827, spAt_811) ? V.True : V.False))))) {
return default;
}
spK_810 = k_1375;
spAt_811 = tNow_827;
tr_1376 = CallT(tierOf_64, V.Undef, ((V)(k_1375)));
fl_1377 = Call(r2_20, V.Undef, ((V)((arcL_801 * ToNum(Call(cl_18, V.Undef, ((V)((k_1375 / 110D))), ((V)(0D)), ((V)(1D))))))));
InvokeC(spArc_803, "setAttribute", ref _mc1382[68], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(fl_1377).S(" 999").End())));
InvokeC(spArc_803, "setAttribute", ref _mc1382[69], ((V)("stroke")), ((V)(((k_1375 < 42D) ? "#3aa774" : ((k_1375 < 60D) ? "#2fa9c4" : ((k_1375 < 80D) ? "#f0a020" : ((k_1375 < 100D) ? "#f06a30" : "#e8407e")))))));
sd_1378 = JsStrBuf.Local("");
{
double q_1383 = 0;
q_1383 = 3D;
while (true) {
if (!(Lt(((V)((q_1383 + 3D))), fl_1377))) break;
sd_1378.V(Call(r2_20, V.Undef, ((V)(Min(3D, ((ToNum(fl_1377) - q_1383) - 3D)))))).S(" 2.4 ");
q_1383 = (q_1383 + 5.4);
}
}
InvokeC(spSt_804, "setAttribute", ref _mc1382[70], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V((((V)(sd_1378.Str)) is var _t1385 && Truthy(_t1385) ? _t1385 : ((V)("0 ")))).S("999").End())));
InvokeC(spSh_805, "setAttribute", ref _mc1382[71], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(Max(0D, ((ToNum(fl_1377) * 0.93) - 4D)))))).S(" 999").End())));
SetC(spTx_806, "textContent", ((V)(ToStrS(((V)(k_1375))))), ref _ic1386[144]);
if (!SEq(GetC(tierTx_809, "textContent", ref _ic1386[145]), tr_1376.Get(1))) {
SetC(tierTx_809, "textContent", tr_1376.Get(1), ref _ic1386[146]);
InvokeC(tierR_808, "setAttribute", ref _mc1382[72], ((V)("fill")), ((V)(((k_1375 < 42D) ? "#5fb8ff" : ((k_1375 < 60D) ? "#3c9fdc" : ((k_1375 < 80D) ? "#2ba7a6" : ((k_1375 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_818 = Fn((V _self1387, int _argc1388, V _a1390, V _a1391, V _a1392, V _a1393, V[] _rest1389) => {
MC[] _mc1395 = _mc;
IC[] _ic1394 = _ic;
if (_self1387.IsNullish) _self1387 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1394[147]), "getItem", ref _mc1395[73], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1396) {
V e_1397 = default;
e_1397 = Caught(_ex1396);

}
if (Truthy(AU_817)) {
return default;
}
try {
V AC_1398 = default;
V c_1399 = default;
double n_1400 = 0;
V b_1401 = default;
V d_1402 = default;
V src_1403 = default;
V f_1404 = default;
V g_1405 = default;
AC_1398 = (GetC(GV("window", ref _ic1394[148]), "AudioContext", ref _ic1394[149]) is var _t1406 && Truthy(_t1406) ? _t1406 : GetC(GV("window", ref _ic1394[150]), "webkitAudioContext", ref _ic1394[151]));
c_1399 = New(AC_1398);
n_1400 = (ToNum(GetC(c_1399, "sampleRate", ref _ic1394[152])) * 2D);
b_1401 = InvokeC(c_1399, "createBuffer", ref _mc1395[74], ((V)(1D)), ((V)(n_1400)), GetC(c_1399, "sampleRate", ref _ic1394[153]));
d_1402 = InvokeC(b_1401, "getChannelData", ref _mc1395[75], ((V)(0D)));
{
double i_1407 = 0;
i_1407 = 0D;
while (true) {
if (!((i_1407 < n_1400))) break;
SetIdx(d_1402, i_1407, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1394[154]), "random", ref _mc1395[76])) * 2D) - 1D))));
i_1407++;
}
}
src_1403 = InvokeC(c_1399, "createBufferSource", ref _mc1395[77]);
SetC(src_1403, "buffer", b_1401, ref _ic1394[155]);
SetC(src_1403, "loop", (true ? V.True : V.False), ref _ic1394[156]);
f_1404 = InvokeC(c_1399, "createBiquadFilter", ref _mc1395[78]);
SetC(f_1404, "type", ((V)("bandpass")), ref _ic1394[157]);
SetC(GetC(f_1404, "Q", ref _ic1394[158]), "value", ((V)(0.9)), ref _ic1394[159]);
g_1405 = InvokeC(c_1399, "createGain", ref _mc1395[79]);
SetC(GetC(g_1405, "gain", ref _ic1394[160]), "value", ((V)(0D)), ref _ic1394[161]);
InvokeC(src_1403, "connect", ref _mc1395[80], f_1404);
InvokeC(f_1404, "connect", ref _mc1395[81], g_1405);
InvokeC(g_1405, "connect", ref _mc1395[82], GetC(c_1399, "destination", ref _ic1394[162]));
InvokeC(src_1403, "start", ref _mc1395[83]);
AU_817 = Lit(ref _sh[39], _ln[39], c_1399, f_1404, g_1405, src_1403);
} catch (System.Exception _ex1409) {
V e_1410 = default;
e_1410 = Caught(_ex1409);
AU_817 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_819 = Fn((V _self1411, int _argc1412, V v_1418, V on_1419, V _a1416, V _a1417, V[] _rest1413) => {
MC[] _mc1422 = _mc;
IC[] _ic1421 = _ic;
V t_1420 = default;
if (_self1411.IsNullish) _self1411 = GlobalV;
if (!(Truthy(AU_817))) {
return default;
}
t_1420 = GetC(GetC(AU_817, "c", ref _ic1421[163]), "currentTime", ref _ic1421[164]);
InvokeC(GetC(GetC(AU_817, "f", ref _ic1421[165]), "frequency", ref _ic1421[166]), "setTargetAtTime", ref _mc1422[84], ((V)((260D + (ToNum(v_1418) * 13D)))), t_1420, ((V)(0.12)));
InvokeC(GetC(GetC(AU_817, "g", ref _ic1421[167]), "gain", ref _ic1421[168]), "setTargetAtTime", ref _mc1422[85], (Truthy(on_1419) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1418) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1420, ((V)((Truthy(on_1419) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_820 = Fn((V _self1423, int _argc1424, V _a1426, V _a1427, V _a1428, V _a1429, V[] _rest1425) => {
MC[] _mc1432 = _mc;
IC[] _ic1431 = _ic;
V a_1430 = default;
if (_self1423.IsNullish) _self1423 = GlobalV;
if (!(Truthy(AU_817))) {
return default;
}
a_1430 = AU_817;
AU_817 = V.Null;
try {
InvokeC(GetC(GetC(a_1430, "g", ref _ic1431[171]), "gain", ref _ic1431[172]), "setTargetAtTime", ref _mc1432[86], ((V)(0D)), GetC(GetC(a_1430, "c", ref _ic1431[169]), "currentTime", ref _ic1431[170]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1431[177]), V.Undef, Fn((V _arrowThis1450, int _argc1444, V _a1446, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
MC[] _mc1452 = _mc;
IC[] _ic1451 = _ic;
try {
InvokeC(GetC(a_1430, "src", ref _ic1451[175]), "stop", ref _mc1452[89]);
InvokeC(GetC(a_1430, "c", ref _ic1451[176]), "close", ref _mc1452[90]);
} catch (System.Exception _ex1453) {
V e_1443 = default;
e_1443 = Caught(_ex1453);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1454) {
V e_1455 = default;
e_1455 = Caught(_ex1454);

}
return default;
}, 0, "windOff", false);
padOn_836 = Fn((V _self1456, int _argc1457, V on_1463, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
MC[] _mc1466 = _mc;
IC[] _ic1465 = _ic;
if (_self1456.IsNullish) _self1456 = GlobalV;
if (Truthy((on_1463 is var _t1464 && !Truthy(_t1464) ? _t1464 : (!(Truthy(pad_835)) ? V.True : V.False)))) {
pad_835 = InvokeC(ctx_736, "D", ref _mc1466[91], ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_736, "crl", ref _ic1465[178]), "parentNode", ref _ic1465[179]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1466[99], Fn((V _arrowThis1480, int _argc1467, V _a1469, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
MC[] _mc1482 = _mc;
IC[] _ic1483 = _ic;
V b_1481 = default;
V d_1475 = default;
V side_1477 = default;
V path_1479 = default;
{ V _t1473 = ListOf(_a1469);
{ V _t1474 = GetIdx(_t1473, 0D);
d_1475 = _t1474; }
{ V _t1476 = GetIdx(_t1473, 1D);
side_1477 = _t1476; }
{ V _t1478 = GetIdx(_t1473, 2D);
path_1479 = _t1478; }
}
b_1481 = InvokeC(ctx_736, "D", ref _mc1482[92], ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1477).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_835);
SetC(b_1481, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1479).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1483[180]);
InvokeC(b_1481, "addEventListener", ref _mc1482[95], ((V)("pointerdown")), Fn((V _arrowThis1491, int _argc1484, V e_1490, V _a1487, V _a1488, V _a1489, V[] _rest1485) => {
MC[] _mc1492 = _mc;
IC[] _ic1493 = _ic;
InvokeC(e_1490, "preventDefault", ref _mc1492[93]);
InvokeC(e_1490, "stopPropagation", ref _mc1492[94]);
if (!SEqS(GetC(st_833, "phase", ref _ic1493[181]), "ride")) {
return default;
}
Call(lane_839, V.Undef, d_1475);
SetC(GetC(b_1481, "style", ref _ic1493[182]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1493[183]);
Call(GV("setTimeout", ref _ic1493[188]), V.Undef, Fn((V _arrowThis1508, int _argc1502, V _a1504, V _a1505, V _a1506, V _a1507, V[] _rest1503) => {
IC[] _ic1509 = _ic;
SetC(GetC(b_1481, "style", ref _ic1509[186]), "transform", ((V)("")), ref _ic1509[187]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1482[98], Fn((V _arrowThis1517, int _argc1510, V ev_1516, V _a1513, V _a1514, V _a1515, V[] _rest1511) => {
MC[] _mc1527 = _mc;
return InvokeC(b_1481, "addEventListener", ref _mc1527[97], ev_1516, Fn((V _arrowThis1525, int _argc1518, V e_1524, V _a1521, V _a1522, V _a1523, V[] _rest1519) => {
MC[] _mc1526 = _mc;
return InvokeC(e_1524, "stopPropagation", ref _mc1526[96]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_835)) {
SetC(GetC(pad_835, "style", ref _ic1465[189]), "display", ((V)((Truthy(on_1463) ? "" : "none"))), ref _ic1465[190]);
}
return default;
}, 1, "padOn", false);
pace_838 = Fn((V _self1528, int _argc1529, V n_1535, V m_1536, V _a1533, V _a1534, V[] _rest1530) => {
MC[] _mc1552 = _mc;
IC[] _ic1538 = _ic;
V P_1537 = default;
if (_self1528.IsNullish) _self1528 = GlobalV;
P_1537 = GetC(GV("window", ref _ic1538[191]), "__ygPace", ref _ic1538[192]);
if (Truthy((n_1535 is var _t1539 && !Truthy(_t1539) ? _t1539 : P_1537))) {
n_1535 = ((V)(System.Math.Floor((ToNum(P_1537) / 10D))));
m_1536 = ((V)((ToNum(P_1537) % 10D)));
}
InvokeC(friends_828, "forEach", ref _mc1552[100], Fn((V _arrowThis1548, int _argc1540, V f_1546, V i_1547, V _a1544, V _a1545, V[] _rest1541) => {
IC[] _ic1550 = _ic;
V I_1549 = default;
I_1549 = GetC(GetC(f_1546, "c", ref _ic1550[193]), "I", ref _ic1550[194]);
if (Truthy(I_1549)) {
SetC(I_1549, "sqHold", (!(Truthy(n_1535)) ? V.True : V.False), ref _ic1550[195]);
SetC(I_1549, "sqEvery", (n_1535 is var _t1551 && Truthy(_t1551) ? _t1551 : ((V)(2D))), ref _ic1550[196]);
SetC(I_1549, "sqK", i_1547, ref _ic1550[197]);
}
return default;
}, 2, "", true));
if (Truthy(GetC(me_821, "I", ref _ic1538[198]))) {
SetC(GetC(me_821, "I", ref _ic1538[199]), "sqEvery", (m_1536 is var _t1553 && Truthy(_t1553) ? _t1553 : ((V)(1D))), ref _ic1538[200]);
SetC(GetC(me_821, "I", ref _ic1538[201]), "sqK", ((V)(0D)), ref _ic1538[202]);
}
return default;
}, 2, "pace", false);
lane_839 = Fn((V _self1554, int _argc1555, V d_1561, V _a1558, V _a1559, V _a1560, V[] _rest1556) => {
IC[] _ic1563 = _ic;
V o_1562 = default;
if (_self1554.IsNullish) _self1554 = GlobalV;
o_1562 = GetC(st_833, "lane", ref _ic1563[203]);
SetC(st_833, "lane", Call(cl_18, V.Undef, Add(GetC(st_833, "lane", ref _ic1563[204]), d_1561), ((V)(0D)), ((V)(2D))), ref _ic1563[205]);
SetC(st_833, "tgt", GetK(LANES_39, GetC(st_833, "lane", ref _ic1563[206])), ref _ic1563[207]);
if ((!SEq(GetC(st_833, "lane", ref _ic1563[208]), o_1562) && SEqS(GetC(st_833, "phase", ref _ic1563[209]), "ride"))) {
Tup p_1564 = default;
p_1564 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1563[210]), GetC(st_833, "l", ref _ic1563[211]), GetC(st_833, "h", ref _ic1563[212]));
Invoke(ctx_736, "burst", ((V)((ToNum(p_1564.Get(0)) - 14D))), Add(p_1564.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[42], _ln[42], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_840 = Fn((V _self1565, int _argc1566, V _a1568, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
MC[] _mc1572 = _mc;
IC[] _ic1573 = _ic;
if (_self1565.IsNullish) _self1565 = GlobalV;
Object_assign(st_833, Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_794, "forEach", ref _mc1572[101], despawn_797);
alive_794 = Arr();
items_792 = Call(gen_795, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1573[213]), "random", ref _mc1572[102])) * 9000D))))));
nextI_793 = 0D;
{
foreach (V _k1574 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1572[103])).V)) {
V i_1575 = default;
i_1575 = _k1574;
Call(dropChunk_789, V.Undef, i_1575);
}
}
Call(buildStatic_791, V.Undef);
InvokeC(me_821, "hide", ref _mc1572[104], (false ? V.True : V.False));
InvokeC(me_821, "play", ref _mc1572[105], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_843 = Fn((V _self1576, int _argc1577, V t_1583, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
MC[] _mc1598 = _mc;
IC[] _ic1588 = _ic;
V sk_1584 = default;
double ahead_1585 = 0;
V best_1586 = default;
double bs_1587 = 0;
if (_self1576.IsNullish) _self1576 = GlobalV;
if (((ToNum(t_1583) - ToNum(GetC(st_833, "botT", ref _ic1588[214]))) < (120D - (ToNum(GetC(st_833, "bot", ref _ic1588[215])) * 60D)))) {
return default;
}
SetC(st_833, "botT", t_1583, ref _ic1588[216]);
sk_1584 = GetC(st_833, "bot", ref _ic1588[217]);
ahead_1585 = (290D + (ToNum(sk_1584) * 370D));
best_1586 = GetC(st_833, "tgt", ref _ic1588[218]);
bs_1587 = (-1000000000D);
{
foreach (V _k1589 in new JsIter(LANES_39)) {
V c_1590 = default;
c_1590 = _k1589;
double sc_1591 = 0;
sc_1591 = ((-System.Math.Abs((ToNum(c_1590) - ToNum(GetC(st_833, "l", ref _ic1588[219]))))) * 0.6);
{
foreach (V _k1592 in new JsIter(alive_794)) {
V q_1593 = default;
q_1593 = _k1592;
double ds_1594 = 0;
V near_1595 = default;
double w_1596 = 0;
ds_1594 = (ToNum(GetC(q_1593, "s", ref _ic1588[220])) - ToNum(GetC(st_833, "s", ref _ic1588[221])));
if (Truthy(((((ds_1594 < (-10D)) || (ds_1594 > ahead_1585)) ? V.True : V.False) is var _t1597 && Truthy(_t1597) ? _t1597 : GetC(q_1593, "hit", ref _ic1588[222])))) {
continue;
}
near_1595 = (Lt(((V)(System.Math.Abs((ToNum(c_1590) - ToNum(GetC(q_1593, "l", ref _ic1588[223])))))), Add(Add(GetC(q_1593, "hw", ref _ic1588[224]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1596 = (1D - ((ds_1594 / ahead_1585) * 0.5));
if (Truthy(near_1595)) {
sc_1591 = (sc_1591 + ((SEqS(GetC(q_1593, "k", ref _ic1588[230]), "hard") ? (-10D) : (SEqS(GetC(q_1593, "k", ref _ic1588[229]), "soft") ? (-6D) : (SEqS(GetC(q_1593, "k", ref _ic1588[228]), "mud") ? (-7D) : (SEqS(GetC(q_1593, "k", ref _ic1588[227]), "gold") ? 9D : (SEqS(GetC(q_1593, "k", ref _ic1588[226]), "boost") ? 7D : (SEqS(GetC(q_1593, "k", ref _ic1588[225]), "ramp") ? 8D : 0D)))))) * w_1596));
}
}
}
if ((sc_1591 > bs_1587)) {
bs_1587 = sc_1591;
best_1586 = c_1590;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1588[231]), "random", ref _mc1598[106]), sk_1584)) {
SetC(st_833, "tgt", best_1586, ref _ic1588[232]);
SetC(st_833, "lane", InvokeC(LANES_39, "indexOf", ref _mc1598[107], best_1586), ref _ic1588[233]);
}
return default;
}, 1, "botSteer", false);
hits_844 = Fn((V _self1599, int _argc1600, V _a1602, V _a1603, V _a1604, V _a1605, V[] _rest1601) => {
MC[] _mc1620 = _mc;
IC[] _ic1608 = _ic;
V L_1606 = default;
double sP_1607 = 0;
if (_self1599.IsNullish) _self1599 = GlobalV;
L_1606 = GetK(LOOK_66, look_741);
sP_1607 = Min(ToNum((GetC(st_833, "ps", ref _ic1608[234]) is var _t1609 && Truthy(_t1609) ? _t1609 : GetC(st_833, "s", ref _ic1608[235]))), ToNum(GetC(st_833, "s", ref _ic1608[236])));
{
foreach (V _k1610 in new JsIter(alive_794)) {
V q_1611 = default;
q_1611 = _k1610;
V bo_1612 = default;
Tup p_1613 = default;
V hard_1614 = default;
double dv_1615 = 0;
V v0_1616 = default;
bo_1612 = ((SEqS(GetC(q_1611, "k", ref _ic1608[237]), "boost") || SEqS(GetC(q_1611, "k", ref _ic1608[238]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1611, "hit", ref _ic1608[239]) is var _t1617 && Truthy(_t1617) ? _t1617 : (LtN(GetC(q_1611, "s", ref _ic1608[240]), ((sP_1607 - ToNum(GetC(q_1611, "hs", ref _ic1608[241]))) - 10D)) ? V.True : V.False)) is var _t1618 && Truthy(_t1618) ? _t1618 : (Gt(GetC(q_1611, "s", ref _ic1608[242]), Add(Add(GetC(st_833, "s", ref _ic1608[243]), GetC(q_1611, "hs", ref _ic1608[244])), ((V)(10D)))) ? V.True : V.False)) is var _t1619 && Truthy(_t1619) ? _t1619 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1611, "l", ref _ic1608[245])) - ToNum(GetC(st_833, "l", ref _ic1608[246])))))), Add(Add(GetC(q_1611, "hw", ref _ic1608[247]), ((V)(RW_45))), ((V)((Truthy(bo_1612) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_833, "ha", ref _ic1608[248]), (Truthy(bo_1612) ? 12D : (ToNum(GetC(q_1611, "hh", ref _ic1608[249])) - 2D))) && !SEqS(GetC(q_1611, "k", ref _ic1608[250]), "ramp"))) {
continue;
}
p_1613 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1608[251]), GetC(st_833, "l", ref _ic1608[252]), GetC(st_833, "h", ref _ic1608[253]));
if (SEqS(GetC(q_1611, "k", ref _ic1608[254]), "ramp")) {
if (LtN(GetC(st_833, "ha", ref _ic1608[255]), 8D)) {
SetC(q_1611, "hit", ((V)(1D)), ref _ic1608[256]);
SetC(st_833, "vh", ((V)(470D)), ref _ic1608[257]);
SetC(st_833, "ha", ((V)(Max(ToNum(GetC(st_833, "ha", ref _ic1608[258])), 1D))), ref _ic1608[259]);
InvokeC(SFX_21, "boing", ref _mc1620[108]);
InvokeC(ctx_736, "toast", ref _mc1620[109], ((V)("Hop!")), p_1613.Get(0), ((V)((ToNum(p_1613.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1611, "hit", ((V)(1D)), ref _ic1608[260]);
if ((SEqS(GetC(q_1611, "k", ref _ic1608[261]), "boost") || SEqS(GetC(q_1611, "k", ref _ic1608[262]), "gold"))) {
double dv_1621 = 0;
dv_1621 = (((SEqS(GetC(q_1611, "k", ref _ic1608[263]), "gold") ? 12D : 6D) * ToNum(GetC(L_1606, "boost", ref _ic1608[264]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_833, "v", ref _ic1608[265])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_833, "v", 0, ((V)(dv_1621)), ref _ic1608[266]);
SetC(st_833, "boostT", ((V)(1D)), ref _ic1608[267]);
SetC(st_833, "punch", ((V)(1D)), ref _ic1608[268]);
SetC(st_833, "nitro", ((V)(1D)), ref _ic1608[269]);
SetC(st_833, "nk", ((V)((SEqS(GetC(q_1611, "k", ref _ic1608[270]), "gold") ? 1D : 0.65))), ref _ic1608[271]);
SetC(st_833, "shake", ((V)(Max(ToNum(GetC(st_833, "shake", ref _ic1608[272])), (SEqS(GetC(q_1611, "k", ref _ic1608[273]), "gold") ? 4D : 2.5)))), ref _ic1608[274]);
IncM(st_833, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1620[110]);
if (SEqS(GetC(q_1611, "k", ref _ic1608[275]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1620[111]);
}
InvokeC(ctx_736, "toast", ref _mc1620[112], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1611, "k", ref _ic1608[276]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1621)).End())), Add(p_1613.Get(0), ((V)(20D))), ((V)((ToNum(p_1613.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1611, "k", ref _ic1608[277]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_736, "burst", p_1613.Get(0), ((V)((ToNum(p_1613.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1611, "k", ref _ic1608[278]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1611, "el", ref _ic1608[279]))) {
SetC(GetC(GetC(q_1611, "el", ref _ic1608[280]), "style", ref _ic1608[281]), "opacity", ((V)(0.45)), ref _ic1608[282]);
}
continue;
}
if (SEqS(GetC(q_1611, "k", ref _ic1608[283]), "mud")) {
SetC(st_833, "mud", ((V)(0.55)), ref _ic1608[284]);
IncM(st_833, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1620[113]);
InvokeC(ctx_736, "toast", ref _mc1620[114], ((V)("Mud!")), Add(p_1613.Get(0), ((V)(20D))), ((V)((ToNum(p_1613.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_736, "burst", p_1613.Get(0), ((V)((ToNum(p_1613.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[45], _ln[45], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1614 = (SEqS(GetC(q_1611, "k", ref _ic1608[285]), "hard") ? V.True : V.False);
dv_1615 = ((Truthy(hard_1614) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_833, "v", ref _ic1608[286])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_833, "v", ref _ic1608[287])) - VB_38))))) * ToNum(GetC(L_1606, "hit", ref _ic1608[288])));
v0_1616 = GetC(st_833, "v", ref _ic1608[289]);
SetC(st_833, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_833, "v", ref _ic1608[290])) - dv_1615)))), ref _ic1608[291]);
SetC(st_833, "stun", ((V)((Truthy(hard_1614) ? 0.6 : 0.35))), ref _ic1608[292]);
IncM(st_833, "bonks", 1D, false);
SetC(st_833, "shake", ((V)((Truthy(hard_1614) ? 7D : 3.5))), ref _ic1608[293]);
SetC(st_833, "lv", Add((GetC(st_833, "lv", ref _ic1608[294]) is var _t1622 && Truthy(_t1622) ? _t1622 : ((V)(0D))), ((V)((Gt(GetC(st_833, "l", ref _ic1608[295]), GetC(q_1611, "l", ref _ic1608[296])) ? 2.4 : (-2.4))))), ref _ic1608[297]);
if (Truthy(hard_1614)) {
InvokeC(SFX_21, "thud", ref _mc1620[115]);
InvokeC(me_821, "play", ref _mc1620[116], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1608[300]), V.Undef, Fn((V _arrowThis1639, int _argc1633, V _a1635, V _a1636, V _a1637, V _a1638, V[] _rest1634) => {
MC[] _mc1641 = _mc;
IC[] _ic1640 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic1640[299]), "ride") ? V.True : V.False) is var _t1642 && !Truthy(_t1642) ? _t1642 : InvokeC(me_821, "play", ref _mc1641[118], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1620[119]);
}
InvokeC(ctx_736, "toast", ref _mc1620[120], ((V)(string.Concat((Truthy(hard_1614) ? "Bonk!" : "Oof!"), (((ToNum(v0_1616) - ToNum(GetC(st_833, "v", ref _ic1608[302]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1616) - ToNum(GetC(st_833, "v", ref _ic1608[301]))))).End() : "")))), Add(p_1613.Get(0), ((V)(20D))), ((V)((ToNum(p_1613.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_736, "burst", p_1613.Get(0), ((V)((ToNum(p_1613.Get(1)) - 30D))), ((V)((Truthy(hard_1614) ? "star" : "dust"))), ((V)((Truthy(hard_1614) ? 8D : 9D))), Lit(ref _sh[46], _ln[46], ((V)(110D)), (SEqS(GetC(q_1611, "t", ref _ic1608[305]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1611, "t", ref _ic1608[304]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1611, "t", ref _ic1608[303]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1611, "el", ref _ic1608[306]) is var _t1643 && !Truthy(_t1643) ? _t1643 : (!SEqS(GetC(q_1611, "t", ref _ic1608[307]), "rock") ? V.True : V.False)) is var _t1644 && !Truthy(_t1644) ? _t1644 : (!SEqS(GetC(q_1611, "t", ref _ic1608[308]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1611, "el", ref _ic1608[309]), "classList", ref _ic1608[310]), "add", ref _mc1620[121], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_845 = Fn((V _self1645, int _argc1646, V _a1648, V _a1649, V _a1650, V _a1651, V[] _rest1647) => {
MC[] _mc1656 = _mc;
IC[] _ic1655 = _ic;
double vs_1652 = 0;
Tup p_1653 = default;
Tup tr_1654 = default;
if (_self1645.IsNullish) _self1645 = GlobalV;
SetC(st_833, "phase", ((V)("fly")), ref _ic1655[311]);
SetC(st_833, "lipV", GetC(st_833, "v", ref _ic1655[312]), ref _ic1655[313]);
SetC(st_833, "tf", tNow_827, ref _ic1655[314]);
vs_1652 = (ToNum(GetC(st_833, "v", ref _ic1655[315])) * KV_40);
SetC(st_833, "vs", ((V)((vs_1652 * 0.45))), ref _ic1655[316]);
SetC(st_833, "vh", ((V)((360D + (0.35 * vs_1652)))), ref _ic1655[317]);
SetC(st_833, "h", Call(HS_62, V.Undef, ((V)(LEN_47))), ref _ic1655[318]);
InvokeC(SFX_21, "boing", ref _mc1656[122]);
InvokeC(SFX_21, "whoosh", ref _mc1656[123]);
p_1653 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1655[319]), GetC(st_833, "l", ref _ic1655[320]), GetC(st_833, "h", ref _ic1655[321]));
Invoke(ctx_736, "burst", p_1653.Get(0), p_1653.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[47], _ln[47], ((V)(170D))));
tr_1654 = CallT(tierOf_64, V.Undef, GetC(st_833, "v", ref _ic1655[322]));
Invoke(ctx_736, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_833, "v", ref _ic1655[323])))).S(" km/h!").End())), ((V)((ToNum(W_739) / 2D))), ((V)(96D)), tr_1654.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_833, "v", ref _ic1655[324]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1655[327]), V.Undef, Fn((V _arrowThis1673, int _argc1667, V _a1669, V _a1670, V _a1671, V _a1672, V[] _rest1668) => {
MC[] _mc1675 = _mc;
IC[] _ic1674 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic1674[326]), "fly") ? V.True : V.False) is var _t1676 && !Truthy(_t1676) ? _t1676 : InvokeC(ctx_736, "toast", ref _mc1675[125], ((V)("Wheee!")), ((V)((ToNum(W_739) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
Call(windSet_819, V.Undef, GetC(st_833, "v", ref _ic1655[328]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
unflash_846 = Fn((V _self1677, int _argc1678, V ms_1684, V _a1681, V _a1682, V _a1683, V[] _rest1679) => {
MC[] _mc1690 = _mc;
IC[] _ic1689 = _ic;
V t1_1685 = default;
double n_1686 = 0;
V t2_1687 = default;
V @out_1688 = default;
if (_self1677.IsNullish) _self1677 = GlobalV;
t1_1685 = InvokeC(GV("performance", ref _ic1689[329]), "now", ref _mc1690[126]);
n_1686 = 0D;
t2_1687 = ((V)(0D));
@out_1688 = Fn((V _arrowThis1697, int _argc1691, V _a1693, V _a1694, V _a1695, V _a1696, V[] _rest1692) => {
MC[] _mc1701 = _mc;
IC[] _ic1700 = _ic;
V now_1698 = default;
double v_1699 = 0;
now_1698 = InvokeC(GV("performance", ref _ic1700[330]), "now", ref _mc1701[127]);
if (!(Truthy(t2_1687))) {
if (Truthy((((!SEq(GetC(GV("window", ref _ic1700[331]), "__ygBusy", ref _ic1700[332]), V.Undef) && ((ToNum(now_1698) - ToNum(t1_1685)) < 700D)) ? V.True : V.False) is var _t1703 && !Truthy(_t1703) ? _t1703 : (((++n_1686 < 4D) ? V.True : V.False) is var _t1702 && Truthy(_t1702) ? _t1702 : GetC(GV("window", ref _ic1700[333]), "__ygBusy", ref _ic1700[334]))))) {
return Call(GV("requestAnimationFrame", ref _ic1700[335]), V.Undef, @out_1688);
}
t2_1687 = now_1698;
}
v_1699 = (1D - ((ToNum(now_1698) - ToNum(t2_1687)) / ToNum(ms_1684)));
InvokeC(flash_816, "setAttribute", ref _mc1701[128], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1699)))));
if ((v_1699 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1700[336]), V.Undef, @out_1688);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1689[337]), V.Undef, @out_1688);
return default;
}, 1, "unflash", false);
transition_847 = Fn((V _self1704, int _argc1705, V _a1707, V _a1708, V _a1709, V _a1710, V[] _rest1706) => {
MC[] _mc1714 = _mc;
IC[] _ic1713 = _ic;
V t0_1711 = default;
V fade_1712 = default;
if (_self1704.IsNullish) _self1704 = GlobalV;
SetC(st_833, "tr", ((V)(1D)), ref _ic1713[338]);
t0_1711 = InvokeC(GV("performance", ref _ic1713[339]), "now", ref _mc1714[129]);
InvokeC(SFX_21, "whoosh", ref _mc1714[130]);
fade_1712 = Fn((V _arrowThis1721, int _argc1715, V _a1717, V _a1718, V _a1719, V _a1720, V[] _rest1716) => {
MC[] _mc1724 = _mc;
IC[] _ic1723 = _ic;
double u_1722 = 0;
u_1722 = ((ToNum(InvokeC(GV("performance", ref _ic1723[340]), "now", ref _mc1724[131])) - ToNum(t0_1711)) / 160D);
InvokeC(flash_816, "setAttribute", ref _mc1724[132], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1722)))));
if ((u_1722 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1723[341]), V.Undef, fade_1712);
}
InvokeC(Arr(slideBg_742, wL_743, skyR_747, wB_748, wF_757, speedL_765, hud_766), "forEach", ref _mc1724[133], Fn((V _arrowThis1732, int _argc1725, V e_1731, V _a1728, V _a1729, V _a1730, V[] _rest1726) => {
IC[] _ic1733 = _ic;
return SetC(GetC(e_1731, "style", ref _ic1733[342]), "display", ((V)("none")), ref _ic1733[343]);
}, 1, "", true));
SetC(stands_768, "length", ((V)(0D)), ref _ic1723[344]);
SetC(GetC(scB_756, "style", ref _ic1723[345]), "display", ((V)("")), ref _ic1723[346]);
SetC(GetC(scF_764, "style", ref _ic1723[347]), "display", ((V)("")), ref _ic1723[348]);
Call(windOff_820, V.Undef);
if ((Round(ToNum(GetC(st_833, "lipV", ref _ic1723[349]))) >= 90D)) {
dive_830 = Call(diveScene_852, V.Undef);
SetC(st_833, "phase", ((V)("dive")), ref _ic1723[350]);
} else {
pool_829 = Call(poolScene_853, V.Undef);
SetC(st_833, "phase", ((V)("pool")), ref _ic1723[351]);
}
Call(unflash_846, V.Undef, ((V)(320D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1713[352]), V.Undef, fade_1712);
return default;
}, 0, "transition", false);
beep_851 = Fn((V _self1734, int _argc1735, V f0_1741, V f1_1742, V dur_1743, V vol_1744, V[] _rest1736) => {
MC[] _mc1755 = _mc;
IC[] _ic1753 = _ic;
V a_1748 = default;
V t_1749 = default;
V o_1750 = default;
V g_1751 = default;
V type_1745 = default;
V delay_1746 = default;
V nm_1747 = default;
if (_self1734.IsNullish) _self1734 = GlobalV;
type_1745 = (_argc1735 > 4 ? _rest1736[0] : V.Undef);
delay_1746 = (_argc1735 > 5 ? _rest1736[1] : V.Undef);
nm_1747 = (_argc1735 > 6 ? _rest1736[2] : V.Undef);
if (Truthy(NOAC_849)) {
if (Truthy((nm_1747 is var _t1752 && !Truthy(_t1752) ? _t1752 : GetK(SFX_21, nm_1747)))) {
InvokeK(SFX_21, nm_1747);
}
return default;
}
a_1748 = Call(snd_850, V.Undef);
if (!(Truthy(a_1748))) {
return default;
}
t_1749 = Add(GetC(a_1748, "currentTime", ref _ic1753[353]), (delay_1746 is var _t1754 && Truthy(_t1754) ? _t1754 : ((V)(0D))));
o_1750 = InvokeC(a_1748, "createOscillator", ref _mc1755[134]);
g_1751 = InvokeC(a_1748, "createGain", ref _mc1755[135]);
SetC(o_1750, "type", (type_1745 is var _t1756 && Truthy(_t1756) ? _t1756 : ((V)("sine"))), ref _ic1753[354]);
InvokeC(GetC(o_1750, "frequency", ref _ic1753[355]), "setValueAtTime", ref _mc1755[136], f0_1741, t_1749);
InvokeC(GetC(o_1750, "frequency", ref _ic1753[356]), "exponentialRampToValueAtTime", ref _mc1755[137], f1_1742, Add(t_1749, dur_1743));
InvokeC(GetC(g_1751, "gain", ref _ic1753[357]), "setValueAtTime", ref _mc1755[138], ((V)(0.0001)), t_1749);
InvokeC(GetC(g_1751, "gain", ref _ic1753[358]), "exponentialRampToValueAtTime", ref _mc1755[139], vol_1744, Add(t_1749, ((V)(Min(0.06, (ToNum(dur_1743) / 4D))))));
InvokeC(GetC(g_1751, "gain", ref _ic1753[359]), "setValueAtTime", ref _mc1755[140], vol_1744, Add(t_1749, ((V)((ToNum(dur_1743) * 0.8)))));
InvokeC(GetC(g_1751, "gain", ref _ic1753[360]), "exponentialRampToValueAtTime", ref _mc1755[141], ((V)(0.0001)), Add(t_1749, dur_1743));
InvokeC(o_1750, "connect", ref _mc1755[142], g_1751);
InvokeC(g_1751, "connect", ref _mc1755[143], GetC(a_1748, "destination", ref _ic1753[361]));
InvokeC(o_1750, "start", ref _mc1755[144], t_1749);
InvokeC(o_1750, "stop", ref _mc1755[145], Add(Add(t_1749, dur_1743), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_852 = Fn((V _self1757, int _argc1758, V _a1760, V _a1761, V _a1762, V _a1763, V[] _rest1759) => {
MC[] _mc1796 = _mc;
IC[] _ic1775 = _ic;
V T0_1764 = default;
double DUR_1765 = 0;
V R_1766 = default;
V gB_1767 = default;
V gF_1768 = default;
V done_1769 = default;
V cloud_1770 = default;
V layer_1771 = default;
V far_1772 = default;
V mid_1773 = default;
V near_1774 = default;
if (_self1757.IsNullish) _self1757 = GlobalV;
T0_1764 = tNow_827;
DUR_1765 = 1500D;
R_1766 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1767 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_756);
gF_1768 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
done_1769 = (false ? V.True : V.False);
SetC(GetC(scB_756, "style", ref _ic1775[362]), "display", ((V)("")), ref _ic1775[363]);
SetC(GetC(scF_764, "style", ref _ic1775[364]), "display", ((V)("")), ref _ic1775[365]);
SetC(gB_1767, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").V(Add(H_740, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1775[366]);
cloud_1770 = ((V)("<g fill=\"#ffffff\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>"));
layer_1771 = Fn((V _arrowThis1788, int _argc1776, V n_1782, V par_1783, V s0_1784, V s1_1785, V[] _rest1777) => {
MC[] _mc1795 = _mc;
IC[] _ic1794 = _ic;
V L_1789 = default;
V o_1786 = default;
V spd_1787 = default;
o_1786 = (_argc1776 > 4 ? _rest1777[0] : V.Undef);
spd_1787 = (_argc1776 > 5 ? _rest1777[1] : V.Undef);
L_1789 = Arr();
{
double j_1790 = 0;
j_1790 = 0D;
while (true) {
if (!(Lt(((V)(j_1790)), n_1782))) break;
V e_1792 = default;
V s_1793 = default;
e_1792 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], o_1786), par_1783);
s_1793 = Call(r2_20, V.Undef, Add(s0_1784, ((V)((ToNum(Call(R_1766, V.Undef)) * (ToNum(s1_1785) - ToNum(s0_1784)))))));
SetC(e_1792, "innerHTML", cloud_1770, ref _ic1794[367]);
PushC(L_1789, ref _mc1795[146], Lit(ref _sh[49], _ln[49], e_1792, s_1793, ((V)(((ToNum(Add(((V)(j_1790)), Call(R_1766, V.Undef))) / ToNum(n_1782)) * ToNum(W_739)))), ((V)(((ToNum(Call(R_1766, V.Undef)) * ToNum(Add(H_740, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1787) * (0.8 + (ToNum(Call(R_1766, V.Undef)) * 0.4)))))));
j_1790++;
}
}
return L_1789;
return default;
}, 6, "", true);
far_1772 = Call(layer_1771, V.Undef, ((V)(9D)), gB_1767, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1773 = Call(layer_1771, V.Undef, ((V)(5D)), gB_1767, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1774 = Call(layer_1771, V.Undef, ((V)(3D)), gF_1768, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_821, "hide", ref _mc1796[147], (false ? V.True : V.False));
InvokeC(me_821, "yaw", ref _mc1796[148], ((V)(0D)));
InvokeC(me_821, "depth", ref _mc1796[149], ((V)(0D)));
InvokeC(me_821, "play", ref _mc1796[150], ((V)("idle")));
InvokeC(ctx_736, "timer", ref _mc1796[151], ((V)("")));
Call(beep_851, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1797, int _argc1798, V dt_1804, V t_1805, V _a1802, V _a1803, V[] _rest1799) => {
MC[] _mc1829 = _mc;
IC[] _ic1830 = _ic;
double u_1806 = 0;
double q_1807 = 0;
double acc_1808 = 0;
V y_1809 = default;
if (_self1797.IsNullish) _self1797 = GlobalV;
u_1806 = ((ToNum(t_1805) - ToNum(T0_1764)) / DUR_1765);
q_1807 = ((ToNum(t_1805) - ToNum(T0_1764)) / 1000D);
acc_1808 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1806 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1772, mid_1773, near_1774), "forEach", ref _mc1829[154], Fn((V _arrowThis1817, int _argc1810, V L_1816, V _a1813, V _a1814, V _a1815, V[] _rest1811) => {
MC[] _mc1828 = _mc;
return InvokeC(L_1816, "forEach", ref _mc1828[153], Fn((V _arrowThis1825, int _argc1818, V c_1824, V _a1821, V _a1822, V _a1823, V[] _rest1819) => {
MC[] _mc1827 = _mc;
IC[] _ic1826 = _ic;
OpSetC(c_1824, "y", 1, ((V)(((ToNum(GetC(c_1824, "spd", ref _ic1826[368])) * acc_1808) * ToNum(dt_1804)))), ref _ic1826[369]);
if (LtN(GetC(c_1824, "y", ref _ic1826[370]), (-220D))) {
SetC(c_1824, "y", Add(Add(H_740, ((V)(160D))), ((V)((ToNum(Call(R_1766, V.Undef)) * 120D)))), ref _ic1826[371]);
SetC(c_1824, "x", ((V)((ToNum(Call(R_1766, V.Undef)) * ToNum(W_739)))), ref _ic1826[372]);
}
InvokeC(GetC(c_1824, "e", ref _ic1826[376]), "setAttribute", ref _mc1827[152], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1824, "x", ref _ic1826[373]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1824, "y", ref _ic1826[374]))).S(") scale(").V(GetC(c_1824, "s", ref _ic1826[375])).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1809 = ((u_1806 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_740) * 0.56))), ((V)((1D - Pow((1D - (u_1806 / 0.18)), 2D))))) : ((V)(((u_1806 > 0.8) ? ((ToNum(H_740) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1806 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_740) * 0.6) + 170D))) : ((ToNum(H_740) * 0.56) + (6D * FdLibm.Sin((q_1807 * 9D))))))));
InvokeC(me_821, "set", ref _mc1829[157], ((V)((((ToNum(W_739) / 2D) + (10D * FdLibm.Sin((q_1807 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1830[377]), "random", ref _mc1829[155])) - 0.5) * 3D)))), Add(y_1809, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1830[378]), "random", ref _mc1829[156])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_821, "rot", ref _mc1829[158], ((V)((5D * FdLibm.Sin((q_1807 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_821, "pose", ref _mc1829[159], NewObj(9).Spread(Call(HUP_832, V.Undef, ((V)(q_1807)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1807 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1807 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1807 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1807 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1806 >= 1D) && !(Truthy(done_1769)))) {
V t0_1831 = default;
V fade_1832 = default;
done_1769 = (true ? V.True : V.False);
t0_1831 = InvokeC(GV("performance", ref _ic1830[379]), "now", ref _mc1829[160]);
fade_1832 = Fn((V _arrowThis1839, int _argc1833, V _a1835, V _a1836, V _a1837, V _a1838, V[] _rest1834) => {
MC[] _mc1842 = _mc;
IC[] _ic1841 = _ic;
double w_1840 = 0;
w_1840 = ((ToNum(InvokeC(GV("performance", ref _ic1841[380]), "now", ref _mc1842[161])) - ToNum(t0_1831)) / 110D);
InvokeC(flash_816, "setAttribute", ref _mc1842[162], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1840)))));
if ((w_1840 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1841[381]), V.Undef, fade_1832);
}
InvokeC(gB_1767, "remove", ref _mc1842[163]);
InvokeC(gF_1768, "remove", ref _mc1842[164]);
InvokeC(me_821, "rot", ref _mc1842[165], ((V)(0D)));
dive_830 = V.Null;
pool_829 = Call(poolScene_853, V.Undef);
SetC(st_833, "phase", ((V)("pool")), ref _ic1841[382]);
Call(unflash_846, V.Undef, ((V)(280D)));
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1830[383]), V.Undef, fade_1832);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_853 = Fn((V _self1843, int _argc1844, V _a1846, V _a1847, V _a1848, V _a1849, V[] _rest1845) => {
MC[] _mc2846 = _mc;
IC[] _ic2819 = _ic;
V k_1850 = default;
V v_1851 = default;
Tup tr_1852 = default;
double pts_1853 = 0;
double PX_1854 = 0;
double PY_1855 = 0;
double RX_1856 = 0;
double RY_1857 = 0;
double TB_1858 = 0;
double IR_1859 = 0;
double WY_1860 = 0;
double LX_1861 = 0;
V ell_1862 = default;
JsStrBuf b_1863 = null;
V R_1864 = default;
V water_1865 = default;
V duck_1866 = default;
V ballS_1867 = default;
V duckG_1868 = default;
V ballG_1869 = default;
V waterW_1870 = default;
V flood_1871 = default;
double YW_1872 = 0;
V splG_1873 = default;
V wc_1874 = default;
V waterF_1875 = default;
V ringG_1876 = default;
V rings_1877 = default;
V front_1878 = default;
V spillG_1879 = default;
JsStrBuf f_1880 = null;
V spots_1881 = default;
double vr_1882 = 0;
double LV_1883 = 0;
V BIG_1884 = default;
double PLAY_1885 = 0;
V T0p_1886 = default;
V noticeAt_1887 = default;
V fallAt_1888 = default;
V hitAt_1889 = default;
double FX0_1890 = 0;
V meXA_1891 = default;
V UPL_1892 = default;
V fx_1893 = default;
V r4_1894 = default;
V at_1895 = default;
V pre_1896 = default;
V BIGs_1897 = default;
V hit_1898 = default;
V WO_1899 = default;
V WB_1900 = default;
V WL_1901 = default;
double km_1902 = 0;
double HSTOP_1903 = 0;
double H1_1904 = 0;
double R1_1905 = 0;
double H2_1906 = 0;
double WC_1907 = 0;
double CV_1908 = 0;
V LENS_1909 = default;
double T2_1910 = 0;
double HOLD_1911 = 0;
double T3_1912 = 0;
double POP_1913 = 0;
V Rq_1914 = default;
V ringL_1915 = default;
V jetG_1916 = default;
V dropG_1917 = default;
V foam_1918 = default;
V foamPatch_1919 = default;
V srings_1920 = default;
V minis_1921 = default;
V splats_1922 = default;
V drops_1923 = default;
V spawn_1924 = default;
V inPool_1925 = default;
V su_1926 = default;
V land_1927 = default;
V crowns_1928 = default;
V crownUpd_1929 = default;
V colE_1930 = default;
V colC_1931 = default;
V colH_1932 = default;
double headOut_1933 = 0;
V colD_1934 = default;
V colUpd_1935 = default;
V bow_1936 = default;
V splashUpd_1937 = default;
double U0_1938 = 0;
double F0_1939 = 0;
double F1_1940 = 0;
double CR0_1941 = 0;
double CR1_1942 = 0;
double CBR_1943 = 0;
double CH_1944 = 0;
double CD_1945 = 0;
double CTOP_1946 = 0;
V cvId_1947 = default;
V cvG_1948 = default;
V lensG_1949 = default;
V plG_1950 = default;
V cvBody_1951 = default;
V cvLight_1952 = default;
V cvFoam_1953 = default;
V cvEdge_1954 = default;
V SH_1955 = default;
V fallG_1956 = default;
V sheet_1957 = default;
V shB_1958 = default;
V shT_1959 = default;
V stB_1960 = default;
V stT_1961 = default;
V cvIn_1962 = default;
V caus_1963 = default;
V bubs_1964 = default;
V strk_1965 = default;
double nB_1966 = 0;
V blg_1967 = default;
V fng_1968 = default;
V hmp_1969 = default;
V fdr_1970 = default;
V cspr_1971 = default;
double nL_1972 = 0;
V eTop_1973 = default;
V lens_1974 = default;
double cvSfx_1975 = 0;
double cvHit_1976 = 0;
double cvFell_1977 = 0;
double cvIO_1978 = 0;
V cvB_1979 = default;
V cvUpd_1980 = default;
V plumeP_1981 = default;
V shakeOff_1982 = default;
V laugh_1983 = default;
V shakeG_1984 = default;
double DROP_1985 = 0;
V lvlY_1986 = default;
V preScene_1987 = default;
V bigScene_1988 = default;
V boom_1989 = default;
if (_self1843.IsNullish) _self1843 = GlobalV;
crownUpd_1929 = Fn((V _self1990, int _argc1991, V c_1997, V w_1998, V _a1995, V _a1996, V[] _rest1992) => {
MC[] _mc2009 = _mc;
IC[] _ic2008 = _ic;
double up_1999 = 0;
V fall_2000 = default;
double hk_2001 = 0;
double rr_2002 = 0;
double ry_2003 = 0;
double tr_2004 = 0;
V P_2005 = default;
V half_2006 = default;
Tup fr_2007 = default;
if (_self1990.IsNullish) _self1990 = GlobalV;
if ((!(Truthy(GetC(c_1997, "on", ref _ic2008[384]))) || LtN(w_1998, 0D))) {
InvokeC(GetC(c_1997, "b", ref _ic2008[385]), "setAttribute", ref _mc2009[166], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1997, "f", ref _ic2008[386]), "setAttribute", ref _mc2009[167], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1997, "hl", ref _ic2008[387]), "setAttribute", ref _mc2009[168], ((V)("d")), ((V)("")));
return default;
}
up_1999 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1998) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2000 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1998) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_2001 = (up_1999 * (1D - (ToNum(fall_2000) * ToNum(fall_2000))));
rr_2002 = (ToNum(GetC(c_1997, "R", ref _ic2008[388])) * ((0.45 + (0.55 * up_1999)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1998) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_2003 = (rr_2002 * 0.24);
tr_2004 = (2.5 + (3D * km_1902));
P_2005 = FnTup((V _arrowThis2018, int _argc2010, V a_2016, V h_2017, V _a2014, V _a2015, V[] _rest2011) => {
IC[] _ic2022 = _ic;
double x_2019 = 0;
double y_2020 = 0;
double f_2021 = 0;
x_2019 = (FdLibm.Cos(ToNum(a_2016)) * rr_2002);
y_2020 = (FdLibm.Sin(ToNum(a_2016)) * ry_2003);
f_2021 = (1D + ((0.2 * ToNum(h_2017)) / Max(1D, ToNum(GetC(c_1997, "H", ref _ic2022[389])))));
return new Tup(((V)((LX_1861 + (x_2019 * f_2021)))), ((V)(((WY_1860 + (y_2020 * f_2021)) - ToNum(h_2017)))));
return default;
}, 2, "", true);
if ((GeN(w_1998, 0.42) && !(Truthy(GetC(c_1997, "out", ref _ic2008[390]))))) {
SetC(c_1997, "out", ((V)(1D)), ref _ic2008[391]);
{
double i_2023 = 0;
i_2023 = 0D;
while (true) {
if (!((i_2023 < (2D * ToNum(GetC(c_1997, "n", ref _ic2008[392])))))) break;
double a_2025 = 0;
Tup p_2026 = default;
a_2025 = ((i_2023 / (2D * ToNum(GetC(c_1997, "n", ref _ic2008[393])))) * ToNum(TAU_22));
p_2026 = CallT(P_2005, V.Undef, ((V)(a_2025)), ((V)((ToNum(GetC(c_1997, "H", ref _ic2008[394])) * 0.9))));
Call(spawn_1924, V.Undef, p_2026.Get(0), p_2026.Get(1), ((V)(((FdLibm.Cos(a_2025) * (50D + (140D * km_1902))) * (0.6 + (ToNum(Call(Rq_1914, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1902))) * (0.5 + (ToNum(Call(Rq_1914, V.Undef)) * 0.6))))), ((V)((tr_2004 * 1.1))), ((V)(((WY_1860 + ((FdLibm.Sin(a_2025) * ry_2003) * 1.4)) + 6D))));
i_2023 = (i_2023 + 2D);
}
}
}
if ((hk_2001 < 0.02)) {
InvokeC(GetC(c_1997, "b", ref _ic2008[395]), "setAttribute", ref _mc2009[169], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1997, "f", ref _ic2008[396]), "setAttribute", ref _mc2009[170], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1997, "hl", ref _ic2008[397]), "setAttribute", ref _mc2009[171], ((V)("d")), ((V)("")));
return default;
}
half_2006 = FnTup((V _arrowThis2036, int _argc2027, V a0_2033, V a1_2034, V tips_2035, V _a2032, V[] _rest2028) => {
MC[] _mc2049 = _mc;
IC[] _ic2042 = _ic;
V N_2037 = default;
V @base_2038 = default;
V top_2039 = default;
JsStrBuf tipd_2040 = null;
JsStrBuf d_2041 = null;
N_2037 = GetC(c_1997, "n", ref _ic2042[398]);
@base_2038 = Arr();
top_2039 = Arr();
tipd_2040 = JsStrBuf.Local("");
{
double i_2043 = 0;
i_2043 = 0D;
while (true) {
if (!(Le(((V)(i_2043)), N_2037))) break;
V a_2045 = default;
V spike_2046 = default;
double h_2047 = 0;
V p_2048 = default;
a_2045 = Add(a0_2033, ((V)((((ToNum(a1_2034) - ToNum(a0_2033)) * i_2043) / ToNum(N_2037)))));
spike_2046 = (((i_2043 % 2D) == 0D) ? V.True : V.False);
h_2047 = ((ToNum(GetC(c_1997, "H", ref _ic2042[399])) * hk_2001) * (Truthy(spike_2046) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2043 * 2.7))), GetC(c_1997, "R", ref _ic2042[400]))))))) : 0.5));
PushC(@base_2038, ref _mc2049[172], Call(P_2005, V.Undef, a_2045, ((V)(0D))));
p_2048 = Call(P_2005, V.Undef, a_2045, ((V)(h_2047)));
PushC(top_2039, ref _mc2049[173], p_2048);
if (Truthy((spike_2046 is var _t2050 && !Truthy(_t2050) ? _t2050 : tips_2035))) {
tipd_2040.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2048, 0), ((V)(tr_2004))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2048, 1)) - (tr_2004 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_2004)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2004)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_2004))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_2004)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_2004)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_2004))))).S(" 0");
}
i_2043++;
}
}
d_2041 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2038, "map", ref _mc2049[174], Fn((V _arrowThis2058, int _argc2051, V p_2057, V _a2054, V _a2055, V _a2056, V[] _rest2052) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2057, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2057, 1))).End()));
}, 1, "", true)), "join", ref _mc2049[175], ((V)("L")))).End());
{
V i_2059 = default;
i_2059 = N_2037;
while (true) {
if (!(GeN(i_2059, 0D))) break;
V p_2061 = default;
p_2061 = GetK(top_2039, i_2059);
if (SEq(i_2059, N_2037)) {
d_2041.S("L").V(Call(r2_20, V.Undef, GetI(p_2061, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2061, 1)));
} else {
V q_2062 = default;
q_2062 = GetK(top_2039, Add(i_2059, ((V)(1D))));
d_2041.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2061, 0), GetI(q_2062, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2061, 1)), ToNum(GetI(q_2062, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2061, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2061, 1)));
}
PostInc(ref i_2059, -1D);
}
}
return new Tup(((V)(string.Concat(d_2041.Str, "Z", tipd_2040.Str))), top_2039);
return default;
}, 3, "", true);
InvokeC(GetC(c_1997, "b", ref _ic2008[401]), "setAttribute", ref _mc2009[176], ((V)("d")), CallT(half_2006, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_2001 > 0.5) ? V.True : V.False)).Get(0));
fr_2007 = CallT(half_2006, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_2001 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1997, "f", ref _ic2008[402]), "setAttribute", ref _mc2009[177], ((V)("d")), fr_2007.Get(0));
InvokeC(GetC(c_1997, "hl", ref _ic2008[404]), "setAttribute", ref _mc2009[181], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_2007.Get(1), "slice", ref _mc2009[178], ((V)(2D)), ((V)((-2D)))), "map", ref _mc2009[179], Fn((V _arrowThis2070, int _argc2063, V p_2069, V _a2066, V _a2067, V _a2068, V[] _rest2064) => {
IC[] _ic2071 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2069, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2069, 1), ((V)(((ToNum(GetC(c_1997, "H", ref _ic2071[403])) * hk_2001) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc2009[180], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1935 = Fn((V _self2072, int _argc2073, V w_2079, V _a2076, V _a2077, V _a2078, V[] _rest2074) => {
MC[] _mc2090 = _mc;
double up_2080 = 0;
V fall_2081 = default;
double wob_2082 = 0;
double h_2083 = 0;
double wb_2084 = 0;
double wn_2085 = 0;
double rh_2086 = 0;
if (_self2072.IsNullish) _self2072 = GlobalV;
if (((H2_1906 <= 0D) || LtN(w_2079, 0D))) {
return default;
}
up_2080 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2079) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2081 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2079) - HOLD_1911) + T2_1910) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2082 = ((GtN(w_2079, 0.42) && LtN(w_2079, (HOLD_1911 - T2_1910))) ? (FdLibm.Sin((ToNum(w_2079) * 34D)) * 3D) : 0D);
h_2083 = (((H2_1906 * up_2080) * (1D - (ToNum(fall_2081) * ToNum(fall_2081)))) + wob_2082);
if ((GeN(w_2079, (HOLD_1911 - T2_1910)) && !(NumTruthy(headOut_1933)))) {
double rh_2087 = 0;
headOut_1933 = 1D;
rh_2087 = (WC_1907 * 0.7);
Call(spawn_1924, V.Undef, ((V)(LX_1861)), ((V)(((WY_1860 - H2_1906) + rh_2087))), ((V)(((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1902)))), ((V)(rh_2087)), ((V)((WY_1860 + 4D))));
{
double i_2088 = 0;
i_2088 = 0D;
while (true) {
if (!((i_2088 < (6D + (8D * km_1902))))) break;
Call(spawn_1924, V.Undef, ((V)((LX_1861 + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * WC_1907)))), ((V)(((WY_1860 - H2_1906) + rh_2087))), ((V)(((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * (160D + (200D * km_1902))))), ((V)((-(60D + (ToNum(Call(Rq_1914, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1914, V.Undef)) * 3.5)))), ((V)(((WY_1860 - 10D) + (ToNum(Call(Rq_1914, V.Undef)) * 40D)))));
i_2088++;
}
}
}
if ((h_2083 < 4D)) {
InvokeC(colE_1930, "setAttribute", ref _mc2090[182], ((V)("d")), ((V)("")));
InvokeC(colC_1931, "setAttribute", ref _mc2090[183], ((V)("d")), ((V)("")));
InvokeC(colH_1932, "setAttribute", ref _mc2090[184], ((V)("d")), ((V)("")));
return default;
}
wb_2084 = (WC_1907 * (1.1 + (0.7 * ToNum(fall_2081))));
wn_2085 = ((WC_1907 * 0.56) * (1D - (0.25 * ToNum(fall_2081))));
rh_2086 = (NumTruthy(headOut_1933) ? (wn_2085 * 0.95) : (WC_1907 * 0.7));
InvokeC(colE_1930, "setAttribute", ref _mc2090[185], ((V)("d")), Call(colD_1934, V.Undef, ((V)(h_2083)), ((V)(wb_2084)), ((V)(wn_2085)), ((V)(rh_2086)), ((V)(0D))));
InvokeC(colC_1931, "setAttribute", ref _mc2090[186], ((V)("d")), Call(colD_1934, V.Undef, ((V)((h_2083 * 0.92))), ((V)((wb_2084 * 0.4))), ((V)((wn_2085 * 0.38))), ((V)((rh_2086 * 0.42))), ((V)(((-wn_2085) * 0.2)))));
InvokeC(colH_1932, "setAttribute", ref _mc2090[187], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1861 - (wn_2085 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1860 - (h_2083 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1861 - (wn_2085 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1860 - h_2083) + (rh_2086 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1937 = Fn((V _self2091, int _argc2092, V u_2098, V dt_2099, V _a2096, V _a2097, V[] _rest2093) => {
MC[] _mc2103 = _mc;
IC[] _ic2104 = _ic;
double w_2100 = 0;
V fo_2101 = default;
double fs_2102 = 0;
if (_self2091.IsNullish) _self2091 = GlobalV;
w_2100 = (ToNum(u_2098) - HSTOP_1903);
su_1926 = u_2098;
fo_2101 = (LtN(u_2098, HSTOP_1903) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2098) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2102 = (((0.35 + (0.65 * ToNum(fo_2101))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2100 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1902)));
InvokeC(foam_1918, "setAttribute", ref _mc2103[188], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1861).S(" ").N((WY_1860 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2102)))).S(")").End())));
InvokeC(foam_1918, "setAttribute", ref _mc2103[189], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2101) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2100 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
Call(at_1895, V.Undef, foamPatch_1919, ((V)(LX_1861)), ((V)((WY_1860 + 2D))), ((V)(((0.4 + (0.6 * km_1902)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2100 / 0.4))), ((V)(0.01)), ((V)(1D))))))), ((V)((((9D + (12D * km_1902)) / 21D) * ToNum(Call(cl_18, V.Undef, ((V)((w_2100 / 0.4))), ((V)(0.01)), ((V)(1D))))))));
InvokeC(foamPatch_1919, "setAttribute", ref _mc2103[190], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2100 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2100 > 0D) ? 1D : 0D))))));
if ((w_2100 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_833, "fan", ref _ic2104[405])))) {
double n_2105 = 0;
SetC(st_833, "fan", ((V)(1D)), ref _ic2104[406]);
n_2105 = Round((10D + (40D * km_1902)));
{
double i_2106 = 0;
i_2106 = 0D;
while (true) {
if (!((i_2106 < n_2105))) break;
double a_2108 = 0;
double sp_2109 = 0;
a_2108 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 2.3));
sp_2109 = ((150D + (380D * km_1902)) * (0.4 + (ToNum(Call(Rq_1914, V.Undef)) * 0.8)));
Call(spawn_1924, V.Undef, ((V)((LX_1861 + (FdLibm.Cos(a_2108) * 12D)))), ((V)((WY_1860 - 6D))), ((V)((FdLibm.Cos(a_2108) * sp_2109))), ((V)((FdLibm.Sin(a_2108) * sp_2109))), ((V)((2.5 + (ToNum(Call(Rq_1914, V.Undef)) * (3D + (4D * km_1902)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2108) * sp_2109)) > 220D) ? ((WY_1860 + 50D) + (ToNum(Call(Rq_1914, V.Undef)) * 90D)) : ((WY_1860 - 12D) + (ToNum(Call(Rq_1914, V.Undef)) * 36D))))));
i_2106++;
}
}
}
InvokeC(crowns_1928, "forEach", ref _mc2103[191], Fn((V _arrowThis2117, int _argc2110, V c_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
IC[] _ic2118 = _ic;
return Call(crownUpd_1929, V.Undef, c_2116, ((V)(((w_2100 - ToNum(GetC(c_2116, "t0", ref _ic2118[407]))) * ToNum((GetC(c_2116, "sp", ref _ic2118[408]) is var _t2119 && Truthy(_t2119) ? _t2119 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1935, V.Undef, ((V)((w_2100 - T2_1910))));
InvokeC(srings_1920, "forEach", ref _mc2103[193], Fn((V _arrowThis2127, int _argc2120, V r_2126, V _a2123, V _a2124, V _a2125, V[] _rest2121) => {
MC[] _mc2131 = _mc;
IC[] _ic2130 = _ic;
double q_2128 = 0;
double rr_2129 = 0;
q_2128 = (w_2100 - ToNum(GetC(r_2126, "d0", ref _ic2130[409])));
if (((q_2128 < 0D) || (GtN(GetC(r_2126, "d0", ref _ic2130[410]), 0.5) && (H2_1906 <= 0D)))) {
return default;
}
rr_2129 = (14D + ((((RX_1856 - IR_1859) - 24D) * (1D - FdLibm.Exp(((-q_2128) * 2.2)))) * (GtN(GetC(r_2126, "d0", ref _ic2130[411]), 0.5) ? 0.7 : 1D)));
Call(at_1895, V.Undef, GetC(r_2126, "e", ref _ic2130[412]), ((V)(LX_1861)), ((V)((WY_1860 + 2D))), ((V)((rr_2129 / 140D))), ((V)((rr_2129 / 140D))));
InvokeC(GetC(r_2126, "e", ref _ic2130[413]), "setAttribute", ref _mc2131[192], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2128 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
{
foreach (V _k2132 in new JsIter(drops_1923)) {
V q_2133 = default;
q_2133 = _k2132;
double sp_2134 = 0;
double sx_2135 = 0;
if (!(Truthy(GetC(q_2133, "on", ref _ic2104[414])))) {
continue;
}
OpSetC(q_2133, "vy", 0, ((V)((900D * ToNum(dt_2099)))), ref _ic2104[415]);
OpSetC(q_2133, "x", 0, ((V)((ToNum(GetC(q_2133, "vx", ref _ic2104[416])) * ToNum(dt_2099)))), ref _ic2104[417]);
OpSetC(q_2133, "y", 0, ((V)((ToNum(GetC(q_2133, "vy", ref _ic2104[418])) * ToNum(dt_2099)))), ref _ic2104[419]);
if ((GtN(GetC(q_2133, "vy", ref _ic2104[420]), 0D) && Ge(GetC(q_2133, "y", ref _ic2104[421]), GetC(q_2133, "ly", ref _ic2104[422])))) {
SetC(q_2133, "on", ((V)(0D)), ref _ic2104[423]);
SetC(GetC(GetC(q_2133, "g", ref _ic2104[424]), "style", ref _ic2104[425]), "display", ((V)("none")), ref _ic2104[426]);
if (!(Truthy(GetC(q_2133, "ns", ref _ic2104[427])))) {
Call(land_1927, V.Undef, GetC(q_2133, "x", ref _ic2104[428]), GetC(q_2133, "ly", ref _ic2104[429]));
}
continue;
}
sp_2134 = Hypot(ToNum(GetC(q_2133, "vx", ref _ic2104[430])), ToNum(GetC(q_2133, "vy", ref _ic2104[431])));
sx_2135 = (1D + Min(0.7, (sp_2134 / 1000D)));
InvokeC(GetC(q_2133, "g", ref _ic2104[436]), "setAttribute", ref _mc2103[194], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2133, "x", ref _ic2104[432]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2133, "y", ref _ic2104[433]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2133, "vy", ref _ic2104[434])), ToNum(GetC(q_2133, "vx", ref _ic2104[435]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2135)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2135))))).S(")").End())));
}
}
InvokeC(minis_1921, "forEach", ref _mc2103[197], Fn((V _arrowThis2143, int _argc2136, V o_2142, V _a2139, V _a2140, V _a2141, V[] _rest2137) => {
MC[] _mc2146 = _mc;
IC[] _ic2145 = _ic;
double q_2144 = 0;
q_2144 = (ToNum(su_1926) - ToNum(GetC(o_2142, "t0", ref _ic2145[437])));
if ((q_2144 > 0.6)) {
if ((q_2144 < 0.7)) {
InvokeC(GetC(o_2142, "e", ref _ic2145[438]), "setAttribute", ref _mc2146[195], ((V)("opacity")), ((V)(0D)));
}
return default;
}
{
double z_2147 = 0;
z_2147 = ((3D + ((20D * Max(0D, q_2144)) / 0.6)) / 23D);
Call(at_1895, V.Undef, GetC(o_2142, "e", ref _ic2145[439]), GetC(o_2142, "x", ref _ic2145[440]), GetC(o_2142, "y", ref _ic2145[441]), ((V)(z_2147)), ((V)(z_2147)));
}
InvokeC(GetC(o_2142, "e", ref _ic2145[442]), "setAttribute", ref _mc2146[196], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2144 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1922, "forEach", ref _mc2103[200], Fn((V _arrowThis2155, int _argc2148, V o_2154, V _a2151, V _a2152, V _a2153, V[] _rest2149) => {
MC[] _mc2159 = _mc;
IC[] _ic2158 = _ic;
double q_2156 = 0;
V g_2157 = default;
q_2156 = (ToNum(su_1926) - ToNum(GetC(o_2154, "t0", ref _ic2158[443])));
if ((q_2156 > 1.2)) {
if ((q_2156 < 1.3)) {
InvokeC(GetC(o_2154, "e", ref _ic2158[444]), "setAttribute", ref _mc2159[198], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2157 = Call(cl_18, V.Undef, ((V)((q_2156 / 0.08))), ((V)(0.1)), ((V)(1D)));
Call(at_1895, V.Undef, GetC(o_2154, "e", ref _ic2158[445]), GetC(o_2154, "x", ref _ic2158[446]), GetC(o_2154, "y", ref _ic2158[447]), g_2157, g_2157);
InvokeC(GetC(o_2154, "e", ref _ic2158[448]), "setAttribute", ref _mc2159[199], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2156 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1980, V.Undef, ((V)(w_2100)), dt_2099);
if (Truthy(bow_1936)) {
InvokeC(bow_1936, "setAttribute", ref _mc2103[201], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2100 - ((CV_1908 >= 1D) ? CD_1945 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1980 = Fn((V _self2160, int _argc2161, V w_2167, V dt_2168, V _a2165, V _a2166, V[] _rest2162) => {
MC[] _mc2179 = _mc;
IC[] _ic2178 = _ic;
double tau_2169 = 0;
V put_2170 = default;
double inO_2171 = 0;
if (_self2160.IsNullish) _self2160 = GlobalV;
{
foreach (V _k2172 in new JsIter(lens_1974)) {
V q_2173 = default;
q_2173 = _k2172;
double tau_2174 = 0;
double s_2175 = 0;
double sc_2176 = 0;
V lo_2177 = default;
tau_2174 = (ToNum(w_2167) - ToNum(GetC(q_2173, "ta", ref _ic2178[449])));
if ((tau_2174 < 0D)) {
continue;
}
if (Gt(((V)(tau_2174)), GetC(q_2173, "life", ref _ic2178[450]))) {
if (!(Truthy(GetC(q_2173, "gone", ref _ic2178[451])))) {
SetC(q_2173, "gone", ((V)(1D)), ref _ic2178[452]);
InvokeC(GetC(q_2173, "g", ref _ic2178[453]), "setAttribute", ref _mc2179[202], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(q_2173, "tr", ref _ic2178[454]), "setAttribute", ref _mc2179[203], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2175 = ((ToNum(GetC(q_2173, "v0", ref _ic2178[455])) * tau_2174) + (((0.5 * ToNum(GetC(q_2173, "a", ref _ic2178[456]))) * tau_2174) * tau_2174));
sc_2176 = ((tau_2174 < 0.08) ? (1.25 - ((0.25 * tau_2174) / 0.08)) : 1D);
InvokeC(GetC(q_2173, "g", ref _ic2178[460]), "setAttribute", ref _mc2179[204], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2173, "x", ref _ic2178[457]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2174 * 5D))), GetC(q_2173, "ph", ref _ic2178[458])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2173, "y0", ref _ic2178[459]), ((V)(s_2175))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2176)))).S(")").End())));
lo_2177 = Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2173, "life", ref _ic2178[461])) - tau_2174) / 0.35))), ((V)(0D)), ((V)(1D))));
InvokeC(GetC(q_2173, "g", ref _ic2178[462]), "setAttribute", ref _mc2179[205], ((V)("opacity")), lo_2177);
Call(at_1895, V.Undef, GetC(q_2173, "tr", ref _ic2178[463]), Add(GetC(q_2173, "x", ref _ic2178[464]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2174 * 5D))), GetC(q_2173, "ph", ref _ic2178[465])))))))), Add(GetC(q_2173, "y0", ref _ic2178[466]), ((V)(s_2175))), ((V)(sc_2176)), ((V)((sc_2176 * Max(0.01, (Min(s_2175, 90D) / 90D))))));
InvokeC(GetC(q_2173, "tr", ref _ic2178[467]), "setAttribute", ref _mc2179[206], ((V)("opacity")), lo_2177);
}
}
if ((CV_1908 <= 0D)) {
return default;
}
if ((LtN(w_2167, CR0_1941) || GtN(w_2167, (CD_1945 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1948, "style", ref _ic2178[468]), "display", ref _ic2178[469]), "none")) {
SetC(GetC(cvG_1948, "style", ref _ic2178[470]), "display", ((V)("none")), ref _ic2178[471]);
}
return default;
}
SetC(GetC(cvG_1948, "style", ref _ic2178[472]), "display", ((V)("")), ref _ic2178[473]);
if (!(NumTruthy(cvSfx_1975))) {
cvSfx_1975 = 1D;
InvokeC(SFX_21, "splash", ref _mc2179[207]);
}
if (((!(NumTruthy(cvHit_1976)) && GeN(w_2167, CR1_1942)) && (CV_1908 > 0D))) {
cvHit_1976 = 1D;
InvokeC(SFX_21, "splash", ref _mc2179[208]);
}
tau_2169 = (ToNum(w_2167) - U0_1938);
put_2170 = Fn((V _arrowThis2189, int _argc2180, V e_2186, V y_2187, V on_2188, V _a2185, V[] _rest2181) => {
MC[] _mc2190 = _mc;
if (Truthy(on_2188)) {
Call(at_1895, V.Undef, e_2186, ((V)(0D)), y_2187, ((V)(1D)), ((V)(1D)));
}
InvokeC(e_2186, "setAttribute", ref _mc2190[209], ((V)("opacity")), ((V)((Truthy(on_2188) ? 1D : 0D))));
return default;
}, 3, "", true);
if (LtN(w_2167, F0_1939)) {
V xt_2191 = default;
V xb_2192 = default;
double yT_2193 = 0;
double yB_2194 = 0;
double wb0_2195 = 0;
double wb_2196 = 0;
double wt_2197 = 0;
V body_2198 = default;
V foam_2199 = default;
V light_2200 = default;
xt_2191 = Call(cl_18, V.Undef, ((V)((tau_2169 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2192 = Call(cl_18, V.Undef, ((V)(((tau_2169 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2193 = (WY_1860 - (((WY_1860 + (0.6 * ToNum(H_740))) * ToNum(xt_2191)) * (1.6 - (0.6 * ToNum(xt_2191)))));
yB_2194 = (WY_1860 - (((WY_1860 + (0.25 * ToNum(H_740))) * ToNum(xb_2192)) * (1.4 - (0.4 * ToNum(xb_2192)))));
wb0_2195 = (150D * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2169 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2196 = (wb0_2195 * (1D - (0.55 * ToNum(xb_2192))));
wt_2197 = (wb0_2195 * (1.15 + (1.9 * ToNum(xt_2191))));
body_2198 = ((V)(""));
foam_2199 = ((V)(""));
light_2200 = ((V)(""));
if ((((yB_2194 + 50D) > 0D) && ((yB_2194 - yT_2193) > 2D))) {
V P_2201 = default;
P_2201 = Call(plumeP_1981, V.Undef, ((V)(yT_2193)), ((V)(yB_2194)), ((V)(wb_2196)), ((V)(wt_2197)), w_2167, (LeN(xb_2192, 0D) ? V.True : V.False));
body_2198 = GetI(P_2201, 0);
foam_2199 = GetI(P_2201, 1);
light_2200 = GetI(Call(plumeP_1981, V.Undef, ((V)((yT_2193 + (0.14 * (yB_2194 - yT_2193))))), ((V)(yB_2194)), ((V)((wb_2196 * 0.5))), ((V)((wt_2197 * 0.58))), Add(w_2167, ((V)(1.7))), (LeN(xb_2192, 0D) ? V.True : V.False)), 0);
Object_assign(cvB_1979, Lit(ref _sh[50], _ln[50], ((V)(wt_2197)), ((V)(yT_2193))));
} else {
SetC(cvB_1979, "top", ((V)((-999D))), ref _ic2178[474]);
}
InvokeC(cvBody_1951, "setAttribute", ref _mc2179[210], ((V)("d")), body_2198);
InvokeC(cvEdge_1954, "setAttribute", ref _mc2179[211], ((V)("d")), body_2198);
InvokeC(cvFoam_1953, "setAttribute", ref _mc2179[212], ((V)("d")), foam_2199);
InvokeC(cvLight_1952, "setAttribute", ref _mc2179[213], ((V)("d")), light_2200);
} else {
V q_2202 = default;
V qd_2203 = default;
V yB_2204 = default;
V yT_2205 = default;
SetC(cvB_1979, "top", ((V)((-999D))), ref _ic2178[475]);
if (!(NumTruthy(cvFell_1977))) {
cvFell_1977 = 1D;
SetC(GetC(plG_1950, "style", ref _ic2178[476]), "display", ((V)("none")), ref _ic2178[477]);
}
q_2202 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2167) - F0_1939) / (F1_1940 - F0_1939)))), ((V)(0D)), ((V)(1D)));
qd_2203 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2167) - CH_1944) / (CD_1945 - CH_1944)))), ((V)(0D)), ((V)(1D)));
yB_2204 = (LtN(w_2167, F1_1940) ? ((V)(((-70D) + (ToNum(Add(H_740, ((V)(140D)))) * ((0.35 * ToNum(q_2202)) + ((0.65 * ToNum(q_2202)) * ToNum(q_2202))))))) : Add(Add(H_740, ((V)(70D))), ((V)((100D * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(w_2167) - F1_1940) / (CH_1944 - F1_1940)))), ((V)(0D)), ((V)(1D)))))))));
yT_2205 = Call(lerp_19, V.Undef, ((V)(CTOP_1946)), Add(H_740, ((V)(110D))), ((V)((ToNum(qd_2203) * ToNum(qd_2203)))));
Call(put_2170, V.Undef, shB_1958, yB_2204, (LtN(w_2167, CH_1944) ? V.True : V.False));
Call(put_2170, V.Undef, stB_1960, yB_2204, (LtN(w_2167, F1_1940) ? V.True : V.False));
Call(put_2170, V.Undef, shT_1959, yT_2205, (GeN(w_2167, CH_1944) ? V.True : V.False));
Call(put_2170, V.Undef, stT_1961, yT_2205, (GeN(w_2167, CH_1944) ? V.True : V.False));
}
inO_2171 = (ToNum(Call(cl_18, V.Undef, ((V)((((ToNum(w_2167) - F1_1940) + 0.05) / 0.06))), ((V)(0D)), ((V)(1D)))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (((ToNum(w_2167) - CH_1944) - 0.06) / 0.14)))), ((V)(0D)), ((V)(1D)))));
InvokeC(fdr_1970, "forEach", ref _mc2179[215], Fn((V _arrowThis2213, int _argc2206, V q_2212, V _a2209, V _a2210, V _a2211, V[] _rest2207) => {
MC[] _mc2217 = _mc;
IC[] _ic2216 = _ic;
double ta_2214 = 0;
double y_2215 = 0;
ta_2214 = (ToNum(w_2167) - ToNum(GetC(q_2212, "t0", ref _ic2216[478])));
if (((ta_2214 < 0D) || GtN(w_2167, (F1_1940 + 0.02)))) {
if (Truthy(GetC(q_2212, "on", ref _ic2216[479]))) {
SetC(q_2212, "on", ((V)(0D)), ref _ic2216[480]);
SetC(GetC(GetC(q_2212, "g", ref _ic2216[481]), "style", ref _ic2216[482]), "display", ((V)("none")), ref _ic2216[483]);
}
return default;
}
y_2215 = (((-20D) + (ToNum(GetC(q_2212, "v", ref _ic2216[484])) * ta_2214)) + ((700D * ta_2214) * ta_2214));
if (Gt(((V)(y_2215)), Add(H_740, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2212, "on", ref _ic2216[485])))) {
SetC(q_2212, "on", ((V)(1D)), ref _ic2216[486]);
SetC(GetC(GetC(q_2212, "g", ref _ic2216[487]), "style", ref _ic2216[488]), "display", ((V)("")), ref _ic2216[489]);
}
InvokeC(GetC(q_2212, "g", ref _ic2216[491]), "setAttribute", ref _mc2217[214], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2212, "x", ref _ic2216[490]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2215)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2214 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
if (((inO_2171 > 0D) || (cvIO_1978 > 0D))) {
cvIO_1978 = inO_2171;
InvokeC(caus_1963, "forEach", ref _mc2179[217], Fn((V _arrowThis2225, int _argc2218, V c_2224, V _a2221, V _a2222, V _a2223, V[] _rest2219) => {
MC[] _mc2227 = _mc;
IC[] _ic2226 = _ic;
OpSetC(c_2224, "x", 0, ((V)((ToNum(GetC(c_2224, "vx", ref _ic2226[492])) * ToNum(dt_2168)))), ref _ic2226[493]);
if (LtN(GetC(c_2224, "x", ref _ic2226[494]), (-120D))) {
OpSetC(c_2224, "x", 0, Add(W_739, ((V)(240D))), ref _ic2226[495]);
}
if (Gt(GetC(c_2224, "x", ref _ic2226[496]), Add(W_739, ((V)(120D))))) {
OpSetC(c_2224, "x", 1, Add(W_739, ((V)(240D))), ref _ic2226[497]);
}
Call(at_1895, V.Undef, GetC(c_2224, "e", ref _ic2226[498]), GetC(c_2224, "x", ref _ic2226[499]), Add(GetC(c_2224, "y", ref _ic2226[500]), ((V)((6D * FdLibm.Sin(((ToNum(w_2167) * 3D) + (ToNum(GetC(c_2224, "x", ref _ic2226[501])) * 0.01))))))), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(c_2224, "e", ref _ic2226[502]), "setAttribute", ref _mc2227[216], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.3 * inO_2171)))));
return default;
}, 1, "", true));
InvokeC(bubs_1964, "forEach", ref _mc2179[219], Fn((V _arrowThis2235, int _argc2228, V b_2234, V _a2231, V _a2232, V _a2233, V[] _rest2229) => {
MC[] _mc2237 = _mc;
IC[] _ic2236 = _ic;
OpSetC(b_2234, "y", 0, ((V)((ToNum(GetC(b_2234, "vy", ref _ic2236[503])) * ToNum(dt_2168)))), ref _ic2236[504]);
if (LtN(GetC(b_2234, "y", ref _ic2236[505]), (-20D))) {
OpSetC(b_2234, "y", 0, Add(H_740, ((V)(60D))), ref _ic2236[506]);
}
Call(at_1895, V.Undef, GetC(b_2234, "e", ref _ic2236[507]), Add(GetC(b_2234, "x", ref _ic2236[508]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2167) * 7D))), GetC(b_2234, "ph", ref _ic2236[509])))))))), GetC(b_2234, "y", ref _ic2236[510]), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(b_2234, "e", ref _ic2236[511]), "setAttribute", ref _mc2237[218], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(inO_2171))));
return default;
}, 1, "", true));
InvokeC(strk_1965, "forEach", ref _mc2179[221], Fn((V _arrowThis2245, int _argc2238, V s_2244, V _a2241, V _a2242, V _a2243, V[] _rest2239) => {
MC[] _mc2249 = _mc;
IC[] _ic2248 = _ic;
V fl_2246 = default;
V L_2247 = default;
fl_2246 = (LtN(w_2167, (F1_1940 + 0.08)) ? V.True : V.False);
L_2247 = (Truthy(fl_2246) ? ((V)((ToNum(GetC(s_2244, "l", ref _ic2248[512])) * 1.8))) : GetC(s_2244, "l", ref _ic2248[513]));
OpSetC(s_2244, "y", 0, ((V)(((Truthy(fl_2246) ? 1100D : (-90D)) * ToNum(dt_2168)))), ref _ic2248[514]);
if (LtN(GetC(s_2244, "y", ref _ic2248[515]), ((-ToNum(GetC(s_2244, "l", ref _ic2248[516]))) * 2D))) {
OpSetC(s_2244, "y", 0, Add(H_740, ((V)((ToNum(GetC(s_2244, "l", ref _ic2248[517])) * 4D)))), ref _ic2248[518]);
}
if (Gt(GetC(s_2244, "y", ref _ic2248[519]), Add(H_740, GetC(s_2244, "l", ref _ic2248[520])))) {
OpSetC(s_2244, "y", 1, Add(H_740, ((V)((ToNum(GetC(s_2244, "l", ref _ic2248[521])) * 4D)))), ref _ic2248[522]);
}
Call(at_1895, V.Undef, GetC(s_2244, "e", ref _ic2248[523]), GetC(s_2244, "x", ref _ic2248[524]), GetC(s_2244, "y", ref _ic2248[525]), ((V)(1D)), ((V)((ToNum(L_2247) / 100D))));
InvokeC(GetC(s_2244, "e", ref _ic2248[526]), "setAttribute", ref _mc2249[220], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.45 * inO_2171)))));
return default;
}, 1, "", true));
}
InvokeC(cspr_1971, "forEach", ref _mc2179[224], Fn((V _arrowThis2258, int _argc2250, V q_2256, V i_2257, V _a2254, V _a2255, V[] _rest2251) => {
MC[] _mc2263 = _mc;
IC[] _ic2260 = _ic;
double tl_2259 = 0;
tl_2259 = ((U0_1938 + 0.03) + ((0.2 * ToNum(i_2257)) / ToNum(GetLen(cspr_1971))));
if ((((!(Truthy(GetC(q_2256, "on", ref _ic2260[527]))) && LtN(w_2167, F0_1939)) && GtN(GetC(cvB_1979, "top", ref _ic2260[528]), (-10D))) && GeN(w_2167, tl_2259))) {
double x_2261 = 0;
x_2261 = (PX_1854 + ((((ToNum(Call(Rq_1914, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1979, "bw", ref _ic2260[529]))) * 0.9));
Object_assign(q_2256, Lit(ref _sh[51], _ln[51], ((V)(1D)), w_2167, ((V)(x_2261)), ((V)((ToNum(GetC(cvB_1979, "top", ref _ic2260[530])) - 6D))), ((V)((((x_2261 - PX_1854) * 1.4) + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1914, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2256, "on", ref _ic2260[531]), 1D)) {
double g_2262 = 0;
OpSetC(q_2256, "vy", 0, ((V)((900D * ToNum(dt_2168)))), ref _ic2260[532]);
OpSetC(q_2256, "x", 0, ((V)((ToNum(GetC(q_2256, "vx", ref _ic2260[533])) * ToNum(dt_2168)))), ref _ic2260[534]);
OpSetC(q_2256, "y", 0, ((V)((ToNum(GetC(q_2256, "vy", ref _ic2260[535])) * ToNum(dt_2168)))), ref _ic2260[536]);
g_2262 = (1D + ((ToNum(w_2167) - ToNum(GetC(q_2256, "t0", ref _ic2260[537]))) * 2D));
if ((((ToNum(w_2167) - ToNum(GetC(q_2256, "t0", ref _ic2260[538]))) > 0.7) || Gt(GetC(q_2256, "y", ref _ic2260[539]), Add(H_740, ((V)(30D)))))) {
SetC(q_2256, "on", ((V)(2D)), ref _ic2260[540]);
InvokeC(GetC(q_2256, "e", ref _ic2260[541]), "setAttribute", ref _mc2263[222], ((V)("opacity")), ((V)(0D)));
} else {
Call(at_1895, V.Undef, GetC(q_2256, "e", ref _ic2260[542]), GetC(q_2256, "x", ref _ic2260[543]), GetC(q_2256, "y", ref _ic2260[544]), ((V)(g_2262)), ((V)(g_2262)));
InvokeC(GetC(q_2256, "e", ref _ic2260[545]), "setAttribute", ref _mc2263[223], ((V)("opacity")), ((V)(1D)));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1981 = FnTup((V _self2264, int _argc2265, V yT_2271, V yB_2272, V wb_2273, V wt_2274, V[] _rest2266) => {
MC[] _mc2296 = _mc;
V P_2277 = default;
V C_2278 = default;
double hg_2279 = 0;
V hw_2280 = default;
V mid_2281 = default;
V N_2282 = default;
JsStrBuf d_2283 = null;
JsStrBuf f_2284 = null;
V w_2275 = default;
V att_2276 = default;
if (_self2264.IsNullish) _self2264 = GlobalV;
w_2275 = (_argc2265 > 4 ? _rest2266[0] : V.Undef);
att_2276 = (_argc2265 > 5 ? _rest2266[1] : V.Undef);
P_2277 = Arr();
C_2278 = Arr();
hg_2279 = Max(1D, (ToNum(yB_2272) - ToNum(yT_2271)));
hw_2280 = Fn((V _arrowThis2292, int _argc2285, V s_2291, V _a2288, V _a2289, V _a2290, V[] _rest2286) => {
return Add(Add(wb_2273, ((V)(((ToNum(wt_2274) - ToNum(wb_2273)) * Pow(ToNum(s_2291), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2291) * 8D) + (ToNum(w_2275) * 13D)))))));
}, 1, "", true);
{
double i_2293 = 0;
i_2293 = 0D;
while (true) {
if (!((i_2293 <= 12D))) break;
double a_2295 = 0;
a_2295 = ((i_2293 / 12D) * System.Math.PI);
PushC(P_2277, ref _mc2296[225], Arr(((V)((PX_1854 + (FdLibm.Cos(a_2295) * ToNum(wb_2273))))), Add(yB_2272, ((V)((FdLibm.Sin(a_2295) * (Truthy(att_2276) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2293 * 1.7) + (ToNum(w_2275) * 6D)))))))))))));
i_2293++;
}
}
{
double i_2297 = 0;
i_2297 = 1D;
while (true) {
if (!((i_2297 <= 8D))) break;
PushC(P_2277, ref _mc2296[226], Arr(((V)((PX_1854 - ToNum(Call(hw_2280, V.Undef, ((V)((i_2297 / 8D)))))))), ((V)((ToNum(yB_2272) - ((hg_2279 * i_2297) / 8D))))));
i_2297++;
}
}
{
double i_2299 = 0;
i_2299 = 0D;
while (true) {
if (!((i_2299 <= 30D))) break;
double u_2301 = 0;
double lump_2302 = 0;
double pt_2303 = 0;
V p_2304 = default;
u_2301 = (i_2299 / 30D);
lump_2302 = System.Math.Abs(FdLibm.Sin((((u_2301 * System.Math.PI) * 4.5) + (ToNum(w_2275) * 2.2))));
pt_2303 = Pow((1D - lump_2302), 10D);
p_2304 = Arr(((V)((PX_1854 + ((((u_2301 * 2D) - 1D) * ToNum(Call(hw_2280, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2271) - (12D * FdLibm.Sin((u_2301 * System.Math.PI)))) - (20D * lump_2302)) - (26D * pt_2303)))));
PushC(P_2277, ref _mc2296[227], p_2304);
PushC(C_2278, ref _mc2296[228], p_2304);
i_2299++;
}
}
{
double i_2305 = 0;
i_2305 = 8D;
while (true) {
if (!((i_2305 >= 1D))) break;
PushC(P_2277, ref _mc2296[229], Arr(Add(((V)(PX_1854)), Call(hw_2280, V.Undef, ((V)((i_2305 / 8D))))), ((V)((ToNum(yB_2272) - ((hg_2279 * i_2305) / 8D))))));
i_2305--;
}
}
mid_2281 = Fn((V _arrowThis2315, int _argc2307, V p_2313, V q_2314, V _a2311, V _a2312, V[] _rest2308) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2313, 0), GetI(q_2314, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2313, 1), GetI(q_2314, 1))) / 2D))))).End()));
}, 2, "", true);
N_2282 = GetLen(P_2277);
d_2283 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2281, V.Undef, GetI(P_2277, 0), GetI(P_2277, 1))).End());
{
double i_2316 = 0;
i_2316 = 1D;
while (true) {
if (!(Le(((V)(i_2316)), N_2282))) break;
V p_2318 = default;
p_2318 = GetIdx(P_2277, (i_2316 % ToNum(N_2282)));
d_2283.S("Q").V(Call(r2_20, V.Undef, GetI(p_2318, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2318, 1))).S(" ").V(Call(mid_2281, V.Undef, p_2318, GetIdx(P_2277, ((i_2316 + 1D) % ToNum(N_2282)))));
i_2316++;
}
}
f_2284 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2278, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2278, 0), 1))).End());
{
double i_2319 = 0;
i_2319 = 1D;
while (true) {
if (!((i_2319 < (ToNum(GetLen(C_2278)) - 1D)))) break;
f_2284.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2278, i_2319), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2278, i_2319), 1))).S(" ").V(Call(mid_2281, V.Undef, GetIdx(C_2278, i_2319), GetIdx(C_2278, (i_2319 + 1D))));
i_2319++;
}
}
return new Tup(((V)(string.Concat(d_2283.Str, "Z"))), ((V)(f_2284.Str)));
return default;
}, 6, "plumeP", false);
preScene_1987 = Fn((V _self2321, int _argc2322, V LV_2328, V _a2325, V _a2326, V _a2327, V[] _rest2323) => {
MC[] _mc2349 = _mc;
IC[] _ic2348 = _ic;
V G_2329 = default;
V BG_2330 = default;
V shad_2331 = default;
V fl_2332 = default;
V fr2_2333 = default;
V pins_2334 = default;
V bEl_2335 = default;
V bR_2336 = default;
V hand_2337 = default;
V ball_2338 = default;
double tossN_2339 = 0;
double s1_2340 = 0;
V committed_2341 = default;
V mk_2342 = default;
V notes_2343 = default;
double noteN_2344 = 0;
double noteT_2345 = 0;
double splT_2346 = 0;
V eo_2347 = default;
if (_self2321.IsNullish) _self2321 = GlobalV;
G_2329 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
BG_2330 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_764, "insertBefore", ref _mc2349[230], BG_2330, GetC(scF_764, "firstChild", ref _ic2348[546]));
shad_2331 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[52], _ln[52], ((V)(49D)), ((V)(10D)), ((V)("#0b3a78")), ((V)(0D))), scB_756);
fl_2332 = InvokeC(friends_828, "find", ref _mc2349[231], Fn((V _arrowThis2357, int _argc2350, V f_2356, V _a2353, V _a2354, V _a2355, V[] _rest2351) => {
IC[] _ic2358 = _ic;
return ((!(Truthy(GetC(f_2356, "in", ref _ic2358[547]))) && LtN(GetC(f_2356, "side", ref _ic2358[548]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2333 = InvokeC(friends_828, "find", ref _mc2349[232], Fn((V _arrowThis2366, int _argc2359, V f_2365, V _a2362, V _a2363, V _a2364, V[] _rest2360) => {
IC[] _ic2367 = _ic;
return ((!(Truthy(GetC(f_2365, "in", ref _ic2367[549]))) && GtN(GetC(f_2365, "side", ref _ic2367[550]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2334 = InvokeC(friends_828, "filter", ref _mc2349[233], Fn((V _arrowThis2375, int _argc2368, V f_2374, V _a2371, V _a2372, V _a2373, V[] _rest2369) => {
IC[] _ic2376 = _ic;
return GetC(f_2374, "in", ref _ic2376[551]);
}, 1, "", true));
bEl_2335 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2330);
SetC(bEl_2335, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2348[552]);
bR_2336 = InvokeC(bEl_2335, "querySelector", ref _mc2349[234], ((V)(".ygsBr")));
hand_2337 = FnTup((V _arrowThis2384, int _argc2377, V f_2383, V _a2380, V _a2381, V _a2382, V[] _rest2378) => {
IC[] _ic2385 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2383, "x", ref _ic2385[553]), (GetC(f_2383, "rdx", ref _ic2385[554]) is var _t2386 && Truthy(_t2386) ? _t2386 : ((V)(0D))))) - (4D * ToNum(GetC(f_2383, "side", ref _ic2385[555])))))), ((V)((ToNum(GetC(f_2383, "y", ref _ic2385[556])) - 116D))));
}, 1, "", true);
ball_2338 = Lit(ref _sh[53], _ln[53], ((V)("held")), fl_2332, ((V)(0D)), fl_2332, fr2_2333, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2339 = 0D;
s1_2340 = 0D;
committed_2341 = (false ? V.True : V.False);
mk_2342 = Fn((V _arrowThis2395, int _argc2387, V txt_2393, V col_2394, V _a2391, V _a2392, V[] _rest2388) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2394).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2393).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_828, "forEach", ref _mc2349[235], Fn((V _arrowThis2403, int _argc2396, V fr_2402, V _a2399, V _a2400, V _a2401, V[] _rest2397) => {
IC[] _ic2404 = _ic;
SetC(fr_2402, "rdx", ((V)(0D)), ref _ic2404[557]);
SetC(fr_2402, "yw", ((V)((Truthy(GetC(fr_2402, "in", ref _ic2404[559])) ? 0D : (LtN(GetC(fr_2402, "side", ref _ic2404[558]), 0D) ? 22D : (-22D))))), ref _ic2404[560]);
SetC(fr_2402, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)(0D))), G_2329), ref _ic2404[561]);
SetC(GetC(fr_2402, "mk", ref _ic2404[562]), "innerHTML", (SEqN(LV_2328, 2D) ? Call(mk_2342, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2328, 1D) ? Call(mk_2342, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2404[563]);
SetC(fr_2402, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[55], _ln[55], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2329), ref _ic2404[564]);
return default;
}, 1, "", true));
notes_2343 = Arr();
{
double j_2405 = 0;
j_2405 = 0D;
while (true) {
if (!((j_2405 < 4D))) break;
V e_2407 = default;
e_2407 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)(0D))), G_2329);
SetC(e_2407, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2348[565]);
PushC(notes_2343, ref _mc2349[236], Lit(ref _sh[57], _ln[57], e_2407, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2405++;
}
}
noteN_2344 = 0D;
noteT_2345 = 0D;
splT_2346 = 0D;
eo_2347 = Fn((V _arrowThis2415, int _argc2408, V x_2414, V _a2411, V _a2412, V _a2413, V[] _rest2409) => {
return ((V)((1D - ((1D - ToNum(x_2414)) * (1D - ToNum(x_2414))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2416, int _argc2417, V t_2423, V dt_2424, V hit_2425, V _a2422, V[] _rest2418) => {
MC[] _mc2431 = _mc;
IC[] _ic2429 = _ic;
double ts_2426 = 0;
double tn_2427 = 0;
double fs_2428 = 0;
if (_self2416.IsNullish) _self2416 = GlobalV;
ts_2426 = ((ToNum(t_2423) - ToNum(T0p_1886)) / 1000D);
tn_2427 = ((ToNum(t_2423) - ToNum(noticeAt_1887)) / 1000D);
if (SEqS(GetC(ball_2338, "st", ref _ic2429[566]), "held")) {
Tup h_2430 = default;
h_2430 = CallT(hand_2337, V.Undef, GetC(ball_2338, "by", ref _ic2429[567]));
SetC(ball_2338, "x", h_2430.Get(0), ref _ic2429[568]);
SetC(ball_2338, "y", Add(h_2430.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2426 * 8D)))))), ref _ic2429[569]);
if ((((ts_2426 >= (0.2 + (tossN_2339 * 0.95))) && Lt(t_2423, noticeAt_1887)) && !(Truthy(hit_2425)))) {
SetC(ball_2338, "st", ((V)("fly")), ref _ic2429[570]);
SetC(ball_2338, "t0", t_2423, ref _ic2429[571]);
SetC(ball_2338, "from", GetC(ball_2338, "by", ref _ic2429[572]), ref _ic2429[573]);
SetC(ball_2338, "to", (SEq(GetC(ball_2338, "by", ref _ic2429[574]), fl_2332) ? fr2_2333 : fl_2332), ref _ic2429[575]);
tossN_2339++;
InvokeC(SFX_21, "tap", ref _mc2431[237]);
}
if (Truthy((hit_2425 is var _t2432 && Truthy(_t2432) ? _t2432 : ((GtN(LV_2328, 0D) && (tn_2427 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2338, "st", ((V)("fall")), ref _ic2429[576]);
SetC(ball_2338, "vx", ((V)(((-ToNum(GetC(GetC(ball_2338, "by", ref _ic2429[577]), "side", ref _ic2429[578]))) * 70D))), ref _ic2429[579]);
SetC(ball_2338, "vy", ((V)((-120D))), ref _ic2429[580]);
SetC(ball_2338, "gy", Add(GetC(GetC(ball_2338, "by", ref _ic2429[581]), "y", ref _ic2429[582]), ((V)(6D))), ref _ic2429[583]);
}
} else {
if (SEqS(GetC(ball_2338, "st", ref _ic2429[584]), "fly")) {
double a_2433 = 0;
Tup A_2434 = default;
Tup B_2435 = default;
a_2433 = ((ToNum(t_2423) - ToNum(GetC(ball_2338, "t0", ref _ic2429[585]))) / 800D);
A_2434 = CallT(hand_2337, V.Undef, GetC(ball_2338, "from", ref _ic2429[586]));
B_2435 = CallT(hand_2337, V.Undef, GetC(ball_2338, "to", ref _ic2429[587]));
if ((a_2433 < 1D)) {
SetC(ball_2338, "x", Call(lerp_19, V.Undef, A_2434.Get(0), B_2435.Get(0), ((V)(a_2433))), ref _ic2429[588]);
SetC(ball_2338, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2434.Get(1), B_2435.Get(1), ((V)(a_2433)))) - ((500D * a_2433) * (1D - a_2433))))), ref _ic2429[589]);
} else {
if ((Lt(t_2423, Add(noticeAt_1887, ((V)(150D)))) || SEqN(LV_2328, 0D))) {
SetC(ball_2338, "st", ((V)("held")), ref _ic2429[590]);
SetC(ball_2338, "by", GetC(ball_2338, "to", ref _ic2429[591]), ref _ic2429[592]);
InvokeC(SFX_21, "tap", ref _mc2431[238]);
} else {
SetC(ball_2338, "st", ((V)("fall")), ref _ic2429[593]);
SetC(ball_2338, "x", B_2435.Get(0), ref _ic2429[594]);
SetC(ball_2338, "y", B_2435.Get(1), ref _ic2429[595]);
SetC(ball_2338, "vx", ((V)((((ToNum(B_2435.Get(0)) - ToNum(A_2434.Get(0))) / 0.8) * 0.45))), ref _ic2429[596]);
SetC(ball_2338, "vy", ((V)(620D)), ref _ic2429[597]);
SetC(ball_2338, "gy", Add(GetC(GetC(ball_2338, "to", ref _ic2429[598]), "y", ref _ic2429[599]), ((V)(6D))), ref _ic2429[600]);
}
}
} else {
if (SEqS(GetC(ball_2338, "st", ref _ic2429[601]), "fall")) {
OpSetC(ball_2338, "vy", 0, ((V)((900D * ToNum(dt_2424)))), ref _ic2429[602]);
OpSetC(ball_2338, "x", 0, ((V)((ToNum(GetC(ball_2338, "vx", ref _ic2429[603])) * ToNum(dt_2424)))), ref _ic2429[604]);
OpSetC(ball_2338, "y", 0, ((V)((ToNum(GetC(ball_2338, "vy", ref _ic2429[605])) * ToNum(dt_2424)))), ref _ic2429[606]);
if (Gt(GetC(ball_2338, "y", ref _ic2429[607]), GetC(ball_2338, "gy", ref _ic2429[608]))) {
SetC(ball_2338, "y", GetC(ball_2338, "gy", ref _ic2429[609]), ref _ic2429[610]);
if (GtN(GetC(ball_2338, "vy", ref _ic2429[611]), 140D)) {
OpSetC(ball_2338, "vy", 2, ((V)((-0.42))), ref _ic2429[612]);
OpSetC(ball_2338, "vx", 2, ((V)(0.7)), ref _ic2429[613]);
InvokeC(SFX_21, "tap", ref _mc2431[239]);
} else {
SetC(ball_2338, "vy", ((V)(0D)), ref _ic2429[614]);
OpSetC(ball_2338, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2424)) * 3D)))), ref _ic2429[615]);
}
}
}
}
}
InvokeC(bEl_2335, "setAttribute", ref _mc2431[240], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2338, "x", ref _ic2429[616]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2338, "y", ref _ic2429[617]))).S(")").End())));
InvokeC(bR_2336, "setAttribute", ref _mc2431[241], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2338, "st", ref _ic2429[619]), "held") ? 0D : ((ts_2426 * 400D) + (ToNum(GetC(ball_2338, "x", ref _ic2429[618])) * 0.8))))))).S(")").End())));
noteT_2345 = (noteT_2345 - ToNum(dt_2424));
if (((!(Truthy(hit_2425)) && ((tn_2427 < 0D) || SEqN(LV_2328, 0D))) && (noteT_2345 <= 0D))) {
V f_2436 = default;
V n_2437 = default;
noteT_2345 = 0.42;
f_2436 = GetIdx(friends_828, (noteN_2344 % ToNum(GetLen(friends_828))));
n_2437 = GetIdx(notes_2343, (noteN_2344 % 4D));
noteN_2344++;
Object_assign(n_2437, Lit(ref _sh[58], _ln[58], ((V)(ts_2426)), Add(Add(GetC(f_2436, "x", ref _ic2429[620]), (GetC(f_2436, "rdx", ref _ic2429[621]) is var _t2438 && Truthy(_t2438) ? _t2438 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2429[622]), "random", ref _mc2431[242])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2436, "y", ref _ic2429[623])) - (Truthy(GetC(f_2436, "in", ref _ic2429[624])) ? 100D : 140D))))));
}
InvokeC(notes_2343, "forEach", ref _mc2431[246], Fn((V _arrowThis2446, int _argc2439, V n_2445, V _a2442, V _a2443, V _a2444, V[] _rest2440) => {
MC[] _mc2450 = _mc;
IC[] _ic2448 = _ic;
double a_2447 = 0;
a_2447 = ((ts_2426 - ToNum(GetC(n_2445, "t0", ref _ic2448[625]))) / 1D);
if (Truthy(((((a_2447 < 0D) || (a_2447 > 1D)) ? V.True : V.False) is var _t2449 && Truthy(_t2449) ? _t2449 : hit_2425))) {
InvokeC(GetC(n_2445, "e", ref _ic2448[626]), "setAttribute", ref _mc2450[243], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2445, "e", ref _ic2448[627]), "setAttribute", ref _mc2450[244], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2447 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2445, "e", ref _ic2448[630]), "setAttribute", ref _mc2450[245], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2445, "x", ref _ic2448[628]), ((V)((8D * FdLibm.Sin((a_2447 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2445, "y", ref _ic2448[629])) - (40D * a_2447)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2346 = (splT_2346 - ToNum(dt_2424));
if ((!(Truthy(hit_2425)) && (splT_2346 <= 0D))) {
splT_2346 = (((tn_2427 > 0D) && SEqN(LV_2328, 2D)) ? 0.12 : 0.28);
Invoke(ctx_736, "burst", Add(GetC(GetIdx(pins_2334, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2429[631]), "random", ref _mc2431[247])) * ToNum(GetLen(pins_2334))))), "x", ref _ic2429[632]), ((V)((LtN(InvokeC(GV("Math", ref _ic2429[633]), "random", ref _mc2431[248]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1860 - 2D))), ((V)("drop")), ((V)((((tn_2427 > 0D) && SEqN(LV_2328, 2D)) ? 3D : 2D))), Lit(ref _sh[59], _ln[59], ((V)((((tn_2427 > 0D) && SEqN(LV_2328, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2340)) && Ge(t_2423, noticeAt_1887))) {
double d_2451 = 0;
s1_2340 = 1D;
d_2451 = ((ToNum(hitAt_1889) - ToNum(noticeAt_1887)) / 1000D);
if (SEqN(LV_2328, 0D)) {
Call(beep_851, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2451)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_851, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2328, 1D)) {
Call(beep_851, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2451)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_851, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_851, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_851, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2451)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2431[249], Fn((V _arrowThis2459, int _argc2452, V j_2458, V _a2455, V _a2456, V _a2457, V[] _rest2453) => {
Call(beep_851, V.Undef, ((V)((520D + (ToNum(j_2458) * 60D)))), ((V)((1150D + (ToNum(j_2458) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2458) * 0.11)))));
Call(beep_851, V.Undef, ((V)((560D + (ToNum(j_2458) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2458) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2428 = (Truthy(hit_2425) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2423) - ToNum(noticeAt_1887)) / (ToNum(hitAt_1889) - ToNum(noticeAt_1887))))), ((V)(0D)), ((V)(1D)))), 1.6));
Call(at_1895, V.Undef, shad_2331, ((V)(LX_1861)), ((V)((WY_1860 - 7D))), ((V)(((3D + (46D * fs_2428)) / 49D))), ((V)(((1D + (9D * fs_2428)) / 10D))));
InvokeC(shad_2331, "setAttribute", ref _mc2431[250], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2428)))));
InvokeC(friends_828, "forEach", ref _mc2431[257], Fn((V _arrowThis2468, int _argc2460, V fr_2466, V i_2467, V _a2464, V _a2465, V[] _rest2461) => {
MC[] _mc2483 = _mc;
IC[] _ic2472 = _ic;
V show_2469 = default;
V x_2470 = default;
double top_2471 = 0;
show_2469 = (((!(Truthy(hit_2425)) && (tn_2427 > 0.08)) && GtN(LV_2328, 0D)) ? V.True : V.False);
x_2470 = Add(Add(GetC(fr_2466, "x", ref _ic2472[634]), (GetC(fr_2466, "rdx", ref _ic2472[635]) is var _t2473 && Truthy(_t2473) ? _t2473 : ((V)(0D)))), (GetC(fr_2466, "rx", ref _ic2472[636]) is var _t2474 && Truthy(_t2474) ? _t2474 : ((V)(0D))));
top_2471 = (ToNum(GetC(fr_2466, "y", ref _ic2472[637])) - (Truthy(GetC(fr_2466, "in", ref _ic2472[638])) ? 112D : 150D));
if (Truthy(show_2469)) {
V a_2475 = default;
double sc_2476 = 0;
double jx_2477 = 0;
double P_2478 = 0;
double ph_2479 = 0;
double sx_2480 = 0;
double @out_2481 = 0;
a_2475 = Call(cl_18, V.Undef, ((V)(((tn_2427 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2476 = ((LtN(a_2475, 1D) ? (0.4 + (0.9 * H2482(ToNum(a_2475)))) : 1D) * (SEqN(LV_2328, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2426 * 30D))), i_2467))))) : 1D));
jx_2477 = (SEqN(LV_2328, 2D) ? (3D * FdLibm.Sin(((ts_2426 * 41D) + (ToNum(i_2467) * 2D)))) : 0D);
InvokeC(GetC(fr_2466, "mk", ref _ic2472[639]), "setAttribute", ref _mc2483[251], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2466, "mk", ref _ic2472[640]), "setAttribute", ref _mc2483[252], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2470, ((V)(jx_2477))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2471 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2426 * 6D))), i_2467)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2476)))).S(")").End())));
P_2478 = (SEqN(LV_2328, 2D) ? 0.42 : 0.9);
ph_2479 = (((ts_2426 + (ToNum(i_2467) * 0.31)) % P_2478) / P_2478);
sx_2480 = ((Truthy(GetC(fr_2466, "in", ref _ic2472[641])) ? 26D : 34D) * (NumTruthy((ToNum(i_2467) % 2D)) ? 1D : (-1D)));
@out_2481 = (SEqN(LV_2328, 2D) ? (26D * ph_2479) : (4D * ph_2479));
InvokeC(GetC(fr_2466, "sw", ref _ic2472[642]), "setAttribute", ref _mc2483[253], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2479 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2466, "sw", ref _ic2472[643]), "setAttribute", ref _mc2483[254], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2470, ((V)(sx_2480))), ((V)((Sign(sx_2480) * @out_2481)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2471 + 48D) + (SEqN(LV_2328, 2D) ? (((-10D) * FdLibm.Sin((ph_2479 * System.Math.PI))) + (18D * ph_2479)) : (16D * ph_2479))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2328, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2466, "mk", ref _ic2472[644]), "setAttribute", ref _mc2483[255], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2466, "sw", ref _ic2472[645]), "setAttribute", ref _mc2483[256], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2484, int _argc2485, V _a2487, V _a2488, V _a2489, V _a2490, V[] _rest2486) => {
MC[] _mc2502 = _mc;
if (_self2484.IsNullish) _self2484 = GlobalV;
committed_2341 = (true ? V.True : V.False);
InvokeC(friends_828, "forEach", ref _mc2502[259], Fn((V _arrowThis2498, int _argc2491, V fr_2497, V _a2494, V _a2495, V _a2496, V[] _rest2492) => {
MC[] _mc2501 = _mc;
IC[] _ic2499 = _ic;
if (!(Truthy(GetC(fr_2497, "in", ref _ic2499[646])))) {
OpSetC(fr_2497, "x", 0, (GetC(fr_2497, "rdx", ref _ic2499[647]) is var _t2500 && Truthy(_t2500) ? _t2500 : ((V)(0D))), ref _ic2499[648]);
}
SetC(fr_2497, "rdx", ((V)(0D)), ref _ic2499[649]);
InvokeC(GetC(fr_2497, "c", ref _ic2499[652]), "yaw", ref _mc2501[258], ((V)((Truthy(GetC(fr_2497, "in", ref _ic2499[651])) ? 0D : (LtN(GetC(fr_2497, "side", ref _ic2499[650]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2503, int _argc2504, V fr_2510, V i_2511, V t_2512, V dt_2513, V[] _rest2505) => {
MC[] _mc2544 = _mc;
IC[] _ic2534 = _ic;
V w_2514 = default;
double ts_2515 = 0;
double ph_2516 = 0;
V sd_2517 = default;
double tn_2518 = 0;
V nw_2519 = default;
V falling_2520 = default;
V meYn_2521 = default;
V lookX_2522 = default;
V lookY_2523 = default;
V up_2524 = default;
Tup bl_2525 = default;
V holds_2526 = default;
V catching_2527 = default;
V Ep_2528 = default;
V Er_2529 = default;
double dx_2530 = 0;
double dy_2531 = 0;
double rot_2532 = 0;
V E_2533 = default;
if (_self2503.IsNullish) _self2503 = GlobalV;
w_2514 = (LtN(k_1850, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2512) - (ToNum(hitAt_1889) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2512) - ToNum(hitAt_1889)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2514, 1D)) {
return V.Null;
}
ts_2515 = ((ToNum(t_2512) - ToNum(T0p_1886)) / 1000D);
ph_2516 = (ToNum(i_2511) * 1.7);
sd_2517 = GetC(fr_2510, "side", ref _ic2534[653]);
tn_2518 = ((ToNum(t_2512) - ToNum(noticeAt_1887)) / 1000D);
nw_2519 = Call(cl_18, V.Undef, ((V)((tn_2518 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2520 = (Ge(t_2512, fallAt_1888) ? V.True : V.False);
meYn_2521 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1860 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2512) - ToNum(fallAt_1888)) / (ToNum(hitAt_1889) - ToNum(fallAt_1888))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2522 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1891, V.Undef, t_2512)) - ToNum(GetC(fr_2510, "x", ref _ic2534[654]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1884 is var _t2535 && !Truthy(_t2535) ? _t2535 : (!(Truthy(falling_2520)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2523 = (Truthy(falling_2520) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2521) - (ToNum(GetC(fr_2510, "y", ref _ic2534[655])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2524 = (Truthy(BIG_1884) ? Call(UPL_1892, V.Undef, lookX_2522, lookY_2523) : V.Null);
bl_2525 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2338, "x", ref _ic2534[656])) - ToNum(GetC(fr_2510, "x", ref _ic2534[657]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2338, "y", ref _ic2534[658])) - (ToNum(GetC(fr_2510, "y", ref _ic2534[659])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2526 = ((SEqS(GetC(ball_2338, "st", ref _ic2534[660]), "held") && SEq(GetC(ball_2338, "by", ref _ic2534[661]), fr_2510)) ? V.True : V.False);
catching_2527 = (((SEqS(GetC(ball_2338, "st", ref _ic2534[662]), "fly") && SEq(GetC(ball_2338, "to", ref _ic2534[663]), fr_2510)) && ((ToNum(t_2512) - ToNum(GetC(ball_2338, "t0", ref _ic2534[664]))) > 480D)) ? V.True : V.False);
Ep_2528 = V.Undef;
Er_2529 = V.Undef;
dx_2530 = 0D;
dy_2531 = 0D;
rot_2532 = 0D;
if (Truthy(GetC(fr_2510, "in", ref _ic2534[665]))) {
Ep_2528 = Lit(ref _sh[60], _ln[60], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2515 * 9D) + ph_2516)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2515 * 9D) + ph_2516)))))), ((V)((5D * FdLibm.Sin(((ts_2515 * 5D) + ph_2516))))), ((V)((0.05 * FdLibm.Sin((ts_2515 * 9D))))), bl_2525.Get(0), bl_2525.Get(1));
} else {
V up_2536 = default;
double hp_2537 = 0;
up_2536 = (holds_2526 is var _t2538 && Truthy(_t2538) ? _t2538 : catching_2527);
hp_2537 = System.Math.Abs(FdLibm.Sin(((ts_2515 * 6D) + ph_2516)));
Ep_2528 = Lit(ref _sh[61], _ln[61], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2537))), ((V)(((-0.04) * hp_2537))), ((V)((Truthy(up_2536) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2515 * 5D) + ph_2516))))))), ((V)((Truthy(up_2536) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2515 * 5D) + ph_2516))))))), bl_2525.Get(0), bl_2525.Get(1));
}
if (SEqN(LV_2328, 0D)) {
Er_2529 = Lit(ref _sh[62], _ln[62], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2522, lookY_2523, ((V)((Truthy(GetC(fr_2510, "in", ref _ic2534[666])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2510, "in", ref _ic2534[667])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2515 * 7D) + ph_2516))))))), ((V)((Truthy(holds_2526) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2515 * 13D) + ph_2516))))))), ((V)((Truthy(holds_2526) ? 172D : (Truthy(GetC(fr_2510, "in", ref _ic2534[668])) ? (165D - (22D * FdLibm.Sin(((ts_2515 * 13D) + ph_2516)))) : 118D)))));
} else {
if (SEqN(LV_2328, 1D)) {
double tr_2539 = 0;
tr_2539 = FdLibm.Sin(((ts_2515 * 46D) + ph_2516));
Er_2529 = Lit(ref _sh[63], _ln[63], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2522, lookY_2523, ((V)((Truthy(GetC(fr_2510, "in", ref _ic2534[669])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2539))), ((V)(((Truthy(GetC(fr_2510, "in", ref _ic2534[670])) ? 0D : (7D * ToNum(sd_2517))) + (1.5 * tr_2539)))));
if (Truthy(up_2524)) {
Object_assign(Er_2529, up_2524);
OpSetC(Er_2529, "htilt", 0, ((V)((3.5 * tr_2539))), ref _ic2534[671]);
}
if (!(Truthy(GetC(fr_2510, "in", ref _ic2534[672])))) {
dx_2530 = ((ToNum(sd_2517) * 20D) * H2482(ToNum(Call(cl_18, V.Undef, ((V)((tn_2518 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2531 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2518 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2540 = 0;
double jp_2541 = 0;
V go_2542 = default;
fa_2540 = FdLibm.Sin(((ts_2515 * 24D) + ph_2516));
jp_2541 = System.Math.Abs(FdLibm.Sin(((ts_2515 * 10.5) + ph_2516)));
go_2542 = Call(cl_18, V.Undef, ((V)((tn_2518 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2529 = Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2522, ((V)((0.3 * FdLibm.Sin(((ts_2515 * 7D) + ph_2516)))))), lookY_2523, ((V)((Truthy(GetC(fr_2510, "in", ref _ic2534[673])) ? 1D : 0D))), ((V)((165D + (50D * fa_2540)))), ((V)((165D - (50D * fa_2540)))), ((V)(((Truthy(GetC(fr_2510, "in", ref _ic2534[674])) ? 14D : 24D) * jp_2541))), ((V)(((jp_2541 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2541))))), ((V)((9D * FdLibm.Sin(((ts_2515 * 17D) + ph_2516))))), ((V)((16D * fa_2540))), ((V)(((-16D) * fa_2540))));
if (Truthy(up_2524)) {
Object_assign(Er_2529, up_2524, Lit(ref _sh[65], _ln[65], Add(lookX_2522, ((V)((0.12 * FdLibm.Sin(((ts_2515 * 7D) + ph_2516)))))), Add(GetC(up_2524, "htilt", ref _ic2534[675]), ((V)((4D * FdLibm.Sin(((ts_2515 * 17D) + ph_2516))))))));
}
rot_2532 = ((6D * FdLibm.Sin(((ts_2515 * 12D) + ph_2516))) * ToNum(go_2542));
if (!(Truthy(GetC(fr_2510, "in", ref _ic2534[676])))) {
double yt_2543 = 0;
dx_2530 = (ToNum(sd_2517) * ((26D * H2482(ToNum(go_2542))) + ((22D * FdLibm.Sin(((ts_2515 * 6.5) + ph_2516))) * ToNum(go_2542))));
yt_2543 = (((tn_2518 > 0.1) && !(Truthy(committed_2341))) ? (((FdLibm.Cos(((ts_2515 * 6.5) + ph_2516)) * ToNum(sd_2517)) > 0D) ? 55D : (-55D)) : (LtN(sd_2517, 0D) ? 22D : (-22D)));
OpSetC(fr_2510, "yw", 0, ((V)(((yt_2543 - ToNum(GetC(fr_2510, "yw", ref _ic2534[677]))) * (1D - FdLibm.Exp(((-ToNum(dt_2513)) * 10D)))))), ref _ic2534[678]);
InvokeC(GetC(fr_2510, "c", ref _ic2534[680]), "yaw", ref _mc2544[260], GetC(fr_2510, "yw", ref _ic2534[679]));
}
}
}
E_2533 = ((tn_2518 < 0D) ? Ep_2528 : Call(Fn((V _arrowThis2551, int _argc2545, V _a2547, V _a2548, V _a2549, V _a2550, V[] _rest2546) => {
V M_2552 = default;
M_2552 = NewObj(0).V;
{
foreach (V _k2553 in ForInKeys(Ep_2528)) {
V kk_2554 = default;
kk_2554 = _k2553;
SetK(M_2552, kk_2554, ((V)((ToNum(GetK(Ep_2528, kk_2554)) * (1D - ToNum(nw_2519))))));
}
}
{
foreach (V _k2555 in ForInKeys(Er_2529)) {
V kk_2556 = default;
kk_2556 = _k2555;
SetK(M_2552, kk_2556, Add((GetK(M_2552, kk_2556) is var _t2557 && Truthy(_t2557) ? _t2557 : ((V)(0D))), ((V)((ToNum(GetK(Er_2529, kk_2556)) * ToNum(nw_2519))))));
}
}
return M_2552;
return default;
}, 0, "", true), V.Undef));
dx_2530 = (dx_2530 * ToNum(nw_2519));
dy_2531 = (dy_2531 * ToNum(nw_2519));
rot_2532 = (rot_2532 * ToNum(nw_2519));
if (!(Truthy(committed_2341))) {
SetC(fr_2510, "rdx", ((V)(dx_2530)), ref _ic2534[681]);
} else {
dx_2530 = 0D;
}
return Lit(ref _sh[66], _ln[66], E_2533, ((V)(dx_2530)), ((V)(dy_2531)), ((V)(rot_2532)), w_2514);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1988 = Fn((V _self2558, int _argc2559, V _a2561, V _a2562, V _a2563, V _a2564, V[] _rest2560) => {
MC[] _mc2673 = _mc;
IC[] _ic2672 = _ic;
V stg_2565 = default;
V hudEl_2566 = default;
V LS_2567 = default;
V FL_2568 = default;
V FS_2569 = default;
V LAUNCH_2570 = default;
V pinL_2571 = default;
V pinR_2572 = default;
Tup A_2573 = default;
V bubbles_2574 = default;
V bubble_2575 = default;
V fly_2576 = default;
V run_2577 = default;
if (_self2558.IsNullish) _self2558 = GlobalV;
bubble_2575 = Fn((V _self2578, int _argc2579, V x_2585, V y_2586, V txt_2587, V _a2584, V[] _rest2580) => {
MC[] _mc2592 = _mc;
IC[] _ic2591 = _ic;
V g_2588 = default;
double w_2589 = 0;
V b_2590 = default;
if (_self2578.IsNullish) _self2578 = GlobalV;
g_2588 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[67], _ln[67], ((V)(0D))), FS_2569);
w_2589 = (26D + (14D * ToNum(GetLen(txt_2587))));
SetC(g_2588, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2589) / 2D)).S("\" y=\"-46\" width=\"").N(w_2589).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2587).S("</text>").End())), ref _ic2591[682]);
b_2590 = Lit(ref _sh[68], _ln[68], g_2588, x_2585, y_2586, tNow_827);
PushC(bubbles_2574, ref _mc2592[261], b_2590);
Call(beep_851, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2574)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2574)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2590;
return default;
}, 3, "bubble", false);
fly_2576 = Fn((V _self2593, int _argc2594, V a_2600, V t_2601, V _a2598, V _a2599, V[] _rest2595) => {
MC[] _mc2612 = _mc;
IC[] _ic2611 = _ic;
double w_2602 = 0;
V c_2603 = default;
double EN_2604 = 0;
V kick_2605 = default;
V x_2606 = default;
V y_2607 = default;
V s_2608 = default;
double r_2609 = 0;
V E_2610 = default;
if (_self2593.IsNullish) _self2593 = GlobalV;
w_2602 = (((ToNum(t_2601) - ToNum(hitAt_1889)) / 1000D) - HSTOP_1903);
c_2603 = GetC(a_2600, "c", ref _ic2611[683]);
if ((w_2602 < U0_1938)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2600, "on", ref _ic2611[684])))) {
SetC(a_2600, "on", ((V)(1D)), ref _ic2611[685]);
InvokeC(FL_2568, "appendChild", ref _mc2612[262], GetC(c_2603, "host", ref _ic2611[686]));
InvokeC(c_2603, "hide", ref _mc2612[263], (false ? V.True : V.False));
InvokeC(c_2603, "yaw", ref _mc2612[264], ((V)(0D)));
InvokeC(c_2603, "depth", ref _mc2612[265], ((V)((LtN(GetC(a_2600, "sd", ref _ic2611[687]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1877, GetC(GetC(a_2600, "fr", ref _ic2611[688]), "ri", ref _ic2611[689])), "setAttribute", ref _mc2612[266], ((V)("opacity")), ((V)(0D)));
}
EN_2604 = (CD_1945 + 0.3);
kick_2605 = Lit(ref _sh[69], _ln[69], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2602 * 19D))), GetC(a_2600, "sd", ref _ic2611[690])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2602 * 19D))), GetC(a_2600, "sd", ref _ic2611[691])))))))));
x_2606 = V.Undef;
y_2607 = V.Undef;
s_2608 = V.Undef;
r_2609 = 0D;
E_2610 = V.Undef;
if ((w_2602 < F0_1939)) {
double p_2613 = 0;
double e_2614 = 0;
p_2613 = ((w_2602 - U0_1938) / (F0_1939 - U0_1938));
e_2614 = (1D - Pow((1D - p_2613), 1.6));
x_2606 = Add(GetC(a_2600, "x0", ref _ic2611[692]), ((V)(((ToNum(GetC(a_2600, "sd", ref _ic2611[693])) * 50D) * p_2613))));
y_2607 = Call(lerp_19, V.Undef, GetC(a_2600, "y0", ref _ic2611[694]), ((V)((-300D))), ((V)(e_2614)));
s_2608 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2613)));
r_2609 = ((ToNum(GetC(a_2600, "sd", ref _ic2611[695])) * 10D) * FdLibm.Sin((p_2613 * System.Math.PI)));
E_2610 = Object_assign(Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2602 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2602 * 16D))))))), kick_2605);
} else {
if ((w_2602 < F1_1940)) {
double p_2615 = 0;
p_2615 = ((w_2602 - F0_1939) / (F1_1940 - F0_1939));
x_2606 = Call(lerp_19, V.Undef, Add(GetC(a_2600, "x0", ref _ic2611[696]), ((V)((ToNum(GetC(a_2600, "sd", ref _ic2611[697])) * 50D)))), Add(GetC(a_2600, "xE", ref _ic2611[698]), ((V)((ToNum(GetC(a_2600, "sd", ref _ic2611[699])) * 10D)))), ((V)(p_2615)));
y_2607 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_740, ((V)(20D))), ((V)(Pow(p_2615, 1.25))));
s_2608 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2615, 1.4))));
r_2609 = (((-ToNum(GetC(a_2600, "sd", ref _ic2611[700]))) * 6D) * p_2615);
E_2610 = Object_assign(Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2605);
} else {
if ((w_2602 < CH_1944)) {
double d_2616 = 0;
double im_2617 = 0;
d_2616 = (w_2602 - F1_1940);
im_2617 = (FdLibm.Exp(((-d_2616) * 12D)) * FdLibm.Cos((d_2616 * 38D)));
x_2606 = Add(GetC(a_2600, "xE", ref _ic2611[701]), ((V)((ToNum(GetC(a_2600, "sd", ref _ic2611[702])) * 10D))));
y_2607 = Add(Add(H_740, ((V)(20D))), ((V)((10D * d_2616))));
s_2608 = ((V)((430D + (14D * im_2617))));
r_2609 = ((-ToNum(GetC(a_2600, "sd", ref _ic2611[703]))) * 6D);
E_2610 = Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)((0.26 + (0.12 * im_2617)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2602 < (CD_1945 + 0.1))) {
double p_2618 = 0;
p_2618 = ((w_2602 - CH_1944) / (CD_1945 - CH_1944));
x_2606 = Add(GetC(a_2600, "xE", ref _ic2611[704]), ((V)((ToNum(GetC(a_2600, "sd", ref _ic2611[705])) * 10D))));
y_2607 = Add(Add(H_740, ((V)(24D))), ((V)((ToNum(Add(H_740, ((V)(480D)))) * Pow(p_2618, 1.8)))));
s_2608 = ((V)(430D));
r_2609 = (ToNum(GetC(a_2600, "sd", ref _ic2611[706])) * ((-6D) + (14D * p_2618)));
E_2610 = Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)((0.24 - (0.1 * p_2618)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2618)))), ((V)((100D + (40D * p_2618)))));
} else {
if ((w_2602 < EN_2604)) {
InvokeC(c_2603, "hide", ref _mc2612[267], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2619 = 0;
V b_2620 = default;
V yE_2621 = default;
e_2619 = (w_2602 - EN_2604);
b_2620 = Call(cl_18, V.Undef, ((V)((e_2619 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2621 = Add(H_740, ((V)(46D)));
InvokeC(c_2603, "hide", ref _mc2612[268], (false ? V.True : V.False));
x_2606 = GetC(a_2600, "xE", ref _ic2611[707]);
s_2608 = ((V)(236D));
if (LtN(b_2620, 1D)) {
y_2607 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_740, ((V)(300D))), yE_2621, ((V)((1D - Pow((1D - ToNum(b_2620)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2620) * System.Math.PI))))));
E_2610 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2620))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2622 = 0;
double hp_2623 = 0;
h_2622 = (e_2619 - 0.42);
hp_2623 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2622 * 7D))), GetC(a_2600, "sd", ref _ic2611[708])))));
y_2607 = ((V)((ToNum(yE_2621) - (16D * hp_2623))));
E_2610 = Lit(ref _sh[75], _ln[75], ((V)(Max(0D, (1D - (h_2622 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2623 < 0.2) ? 0.1 : ((-0.06) * hp_2623)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2622 * 12D))), GetC(a_2600, "sd", ref _ic2611[709])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2622 * 12D))), GetC(a_2600, "sd", ref _ic2611[710])))))))));
}
if ((!(Truthy(GetC(a_2600, "b", ref _ic2611[711]))) && Ge(((V)(e_2619)), GetC(a_2600, "sayAt", ref _ic2611[712])))) {
SetC(a_2600, "b", Call(bubble_2575, V.Undef, x_2606, ((V)(((ToNum(yE_2621) - (236D * 0.93)) - 8D))), GetC(a_2600, "say", ref _ic2611[713])), ref _ic2611[714]);
}
}
}
}
}
}
InvokeC(c_2603, "pose", ref _mc2612[269], E_2610);
InvokeC(c_2603, "rot", ref _mc2612[270], ((V)(r_2609)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2603, "set", ref _mc2612[271], x_2606, y_2607, s_2608);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2577 = Fn((V _self2624, int _argc2625, V fr_2631, V t_2632, V _a2629, V _a2630, V[] _rest2626) => {
MC[] _mc2651 = _mc;
IC[] _ic2650 = _ic;
double n_2633 = 0;
double w_2634 = 0;
V c_2635 = default;
V sd_2636 = default;
V i_2637 = default;
V X0_2638 = default;
V OUT_2639 = default;
double R1_2640 = 0;
double R2_2641 = 0;
double B0_2642 = 0;
double B1_2643 = 0;
double Y0_2644 = 0;
V legs_2645 = default;
V x_2646 = default;
V y_2647 = default;
V E_2648 = default;
V yaw_2649 = default;
if (_self2624.IsNullish) _self2624 = GlobalV;
n_2633 = ((ToNum(t_2632) - ToNum(noticeAt_1887)) / 1000D);
w_2634 = (((ToNum(t_2632) - ToNum(hitAt_1889)) / 1000D) - HSTOP_1903);
c_2635 = GetC(fr_2631, "c", ref _ic2650[715]);
sd_2636 = GetC(fr_2631, "side", ref _ic2650[716]);
i_2637 = InvokeC(friends_828, "indexOf", ref _mc2651[272], fr_2631);
if ((n_2633 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2631, "wetOn", ((V)(0D)), ref _ic2650[717]);
if ((!(Truthy(GetC(fr_2631, "yelp", ref _ic2650[718]))) && (n_2633 > 0.05))) {
SetC(fr_2631, "yelp", ((V)(1D)), ref _ic2650[719]);
Call(beep_851, V.Undef, ((V)((880D + (140D * ToNum(i_2637))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2637)))), ((V)("pop")));
}
if (SEq(GetC(fr_2631, "hx", ref _ic2650[720]), V.Undef)) {
SetC(fr_2631, "hx", Add(GetC(fr_2631, "x", ref _ic2650[721]), (GetC(fr_2631, "rdx", ref _ic2650[722]) is var _t2652 && Truthy(_t2652) ? _t2652 : ((V)(0D)))), ref _ic2650[723]);
}
X0_2638 = GetC(fr_2631, "hx", ref _ic2650[724]);
OUT_2639 = (LtN(sd_2636, 0D) ? ((V)((-90D))) : Add(W_739, ((V)(90D))));
R1_2640 = 0.5;
R2_2641 = 1.3;
B0_2642 = (CD_1945 + 0.15);
B1_2643 = (B0_2642 + 0.9);
Y0_2644 = (LtN(sd_2636, 0D) ? 22D : (-22D));
legs_2645 = Fn((V _arrowThis2661, int _argc2653, V q_2659, V f_2660, V _a2657, V _a2658, V[] _rest2654) => {
return Lit(ref _sh[76], _ln[76], ((V)((7D * FdLibm.Sin((ToNum(q_2659) * ToNum(f_2660)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2659) * ToNum(f_2660)))))));
}, 2, "", true);
x_2646 = X0_2638;
y_2647 = GetC(fr_2631, "y", ref _ic2650[725]);
E_2648 = V.Undef;
yaw_2649 = V.Undef;
if ((Ge(t_2632, hitAt_1889) && (w_2634 >= B0_2642))) {
InvokeC(c_2635, "hide", ref _mc2651[273], (false ? V.True : V.False));
if ((w_2634 < B1_2643)) {
double a_2662 = 0;
double q_2663 = 0;
a_2662 = ((w_2634 - B0_2642) / (B1_2643 - B0_2642));
q_2663 = (w_2634 - B0_2642);
x_2646 = Call(lerp_19, V.Undef, OUT_2639, X0_2638, ((V)((1D - Pow((1D - a_2662), 2D)))));
y_2647 = ((V)((ToNum(GetC(fr_2631, "y", ref _ic2650[726])) - (8D * System.Math.Abs(FdLibm.Sin((q_2663 * 14D)))))));
yaw_2649 = ((V)(((-ToNum(sd_2636)) * 60D)));
E_2648 = Object_assign(Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2636)) * 8D)))), Call(legs_2645, V.Undef, ((V)(q_2663)), ((V)(28D))));
} else {
double q_2664 = 0;
q_2664 = (w_2634 - B1_2643);
yaw_2649 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2636)) * 60D))), ((V)(Y0_2644)), Call(cl_18, V.Undef, ((V)((q_2664 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2648 = NewObj(0).V;
Call(laugh_1983, V.Undef, fr_2631, ((V)(q_2664)), E_2648, i_2637);
if (!(Truthy(GetC(fr_2631, "said", ref _ic2650[727])))) {
SetC(fr_2631, "said", ((V)(1D)), ref _ic2650[728]);
Call(bubble_2575, V.Undef, X0_2638, ((V)((ToNum(GetC(fr_2631, "y", ref _ic2650[729])) - 150D))), ((V)((Truthy(i_2637) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2633 < R1_2640)) {
double a_2665 = 0;
V j_2666 = default;
a_2665 = (n_2633 / R1_2640);
j_2666 = Call(cl_18, V.Undef, ((V)((a_2665 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2647 = ((V)((ToNum(GetC(fr_2631, "y", ref _ic2650[730])) - (34D * FdLibm.Sin((ToNum(j_2666) * System.Math.PI))))));
yaw_2649 = Call(lerp_19, V.Undef, ((V)(Y0_2644)), ((V)((ToNum(sd_2636) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2665 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2648 = Object_assign(Lit(ref _sh[78], _ln[78], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2666, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1892, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2633 < R2_2641)) {
double a_2667 = 0;
double q_2668 = 0;
a_2667 = ((n_2633 - R1_2640) / (R2_2641 - R1_2640));
q_2668 = (n_2633 - R1_2640);
x_2646 = Call(lerp_19, V.Undef, X0_2638, OUT_2639, ((V)(((a_2667 * a_2667) * (1.4 - (0.4 * a_2667))))));
y_2647 = ((V)((ToNum(GetC(fr_2631, "y", ref _ic2650[731])) - (9D * System.Math.Abs(FdLibm.Sin((q_2668 * 16D)))))));
yaw_2649 = ((V)((ToNum(sd_2636) * 70D)));
E_2648 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2668 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2668 * 32D)))))), ((V)((ToNum(sd_2636) * 12D))), ((V)(((-ToNum(sd_2636)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2645, V.Undef, ((V)(q_2668)), ((V)(32D))));
} else {
InvokeC(c_2635, "hide", ref _mc2651[274], (true ? V.True : V.False));
if (Truthy(GetC(c_2635, "I", ref _ic2650[732]))) {
SetC(GetC(c_2635, "I", ref _ic2650[733]), "sqHold", (true ? V.True : V.False), ref _ic2650[734]);
}
SetC(fr_2631, "rx", ((V)(((ToNum(OUT_2639) - ToNum(GetC(fr_2631, "x", ref _ic2650[735]))) - ToNum((GetC(fr_2631, "rdx", ref _ic2650[736]) is var _t2669 && Truthy(_t2669) ? _t2669 : ((V)(0D))))))), ref _ic2650[737]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2635, "I", ref _ic2650[738]) is var _t2670 && !Truthy(_t2670) ? _t2670 : GetC(GetC(c_2635, "I", ref _ic2650[739]), "sqHold", ref _ic2650[740])))) {
SetC(GetC(c_2635, "I", ref _ic2650[741]), "sqHold", (false ? V.True : V.False), ref _ic2650[742]);
}
InvokeC(c_2635, "yaw", ref _mc2651[275], yaw_2649);
InvokeC(c_2635, "pose", ref _mc2651[276], E_2648);
InvokeC(c_2635, "rot", ref _mc2651[277], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2635, "set", ref _mc2651[278], x_2646, y_2647, GetC(fr_2631, "size", ref _ic2650[743]));
SetC(fr_2631, "dx", ((V)((ToNum(x_2646) - ToNum(GetC(fr_2631, "x", ref _ic2650[744]))))), ref _ic2650[745]);
SetC(fr_2631, "rx", ((V)(((ToNum(x_2646) - ToNum(GetC(fr_2631, "x", ref _ic2650[746]))) - ToNum((GetC(fr_2631, "rdx", ref _ic2650[747]) is var _t2671 && Truthy(_t2671) ? _t2671 : ((V)(0D))))))), ref _ic2650[748]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2565 = GetC(GetC(ctx_736, "crl", ref _ic2672[749]), "parentNode", ref _ic2672[750]);
hudEl_2566 = InvokeC(stg_2565, "querySelector", ref _mc2673[279], ((V)(".yg-hud")));
LS_2567 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2568 = InvokeC(GV("document", ref _ic2672[751]), "createElement", ref _mc2673[280], ((V)("div")));
SetC(FL_2568, "className", ((V)("yg-layer yg-crl")), ref _ic2672[752]);
SetC(GetC(FL_2568, "style", ref _ic2672[753]), "cssText", LS_2567, ref _ic2672[754]);
InvokeC(stg_2565, "insertBefore", ref _mc2673[281], FL_2568, hudEl_2566);
FS_2569 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_739).S(" ").V(H_740).End())), ((V)("none")), LS_2567));
InvokeC(stg_2565, "insertBefore", ref _mc2673[282], FS_2569, hudEl_2566);
LAUNCH_2570 = ((vr_1882 >= 100D) ? V.True : V.False);
pinL_2571 = InvokeC(friends_828, "find", ref _mc2673[283], Fn((V _arrowThis2681, int _argc2674, V f_2680, V _a2677, V _a2678, V _a2679, V[] _rest2675) => {
IC[] _ic2682 = _ic;
return (GetC(f_2680, "in", ref _ic2682[755]) is var _t2683 && !Truthy(_t2683) ? _t2683 : (LtN(GetC(f_2680, "side", ref _ic2682[756]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2572 = InvokeC(friends_828, "find", ref _mc2673[284], Fn((V _arrowThis2691, int _argc2684, V f_2690, V _a2687, V _a2688, V _a2689, V[] _rest2685) => {
IC[] _ic2692 = _ic;
return (GetC(f_2690, "in", ref _ic2692[757]) is var _t2693 && !Truthy(_t2693) ? _t2693 : (GtN(GetC(f_2690, "side", ref _ic2692[758]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2573 = new Tup(Lit(ref _sh[81], _ln[81], GetC(pinL_2571, "c", ref _ic2672[759]), pinL_2571, GetC(pinL_2571, "x", ref _ic2672[760]), GetC(pinL_2571, "y", ref _ic2672[761]), ((V)((ToNum(W_739) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[82], _ln[82], GetC(pinR_2572, "c", ref _ic2672[762]), pinR_2572, GetC(pinR_2572, "x", ref _ic2672[763]), GetC(pinR_2572, "y", ref _ic2672[764]), ((V)((ToNum(W_739) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2574 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2702, int _argc2694, V fr_2700, V t_2701, V _a2698, V _a2699, V[] _rest2695) => {
IC[] _ic2703 = _ic;
return (LAUNCH_2570 is var _t2704 && !Truthy(_t2704) ? _t2704 : (SEq(fr_2700, pinL_2571) ? Call(fly_2576, V.Undef, A_2573.Get(0), t_2701) : (SEq(fr_2700, pinR_2572) ? Call(fly_2576, V.Undef, A_2573.Get(1), t_2701) : (!(Truthy(GetC(fr_2700, "in", ref _ic2703[765]))) ? Call(run_2577, V.Undef, fr_2700, t_2701) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2705, int _argc2706, V _a2708, V _a2709, V _a2710, V _a2711, V[] _rest2707) => {
IC[] _ic2712 = _ic;
if (_self2705.IsNullish) _self2705 = GlobalV;
if (Truthy(LAUNCH_2570)) {
SetC(pinL_2571, "knock", ((V)(0D)), ref _ic2712[766]);
SetC(pinR_2572, "knock", ((V)(0D)), ref _ic2712[767]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2722, int _argc2713, V x_2719, V y_2720, V txt_2721, V _a2718, V[] _rest2714) => {
return Call(bubble_2575, V.Undef, x_2719, y_2720, txt_2721);
}, 3, "say", true)).Put("frame", Fn((V _self2723, int _argc2724, V t_2730, V dt_2731, V _a2728, V _a2729, V[] _rest2725) => {
MC[] _mc2747 = _mc;
IC[] _ic2732 = _ic;
if (_self2723.IsNullish) _self2723 = GlobalV;
SetC(GetC(FL_2568, "style", ref _ic2732[773]), "transform", SetC(GetC(FS_2569, "style", ref _ic2732[771]), "transform", GetC(GetC(GetC(ctx_736, "crl", ref _ic2732[768]), "style", ref _ic2732[769]), "transform", ref _ic2732[770]), ref _ic2732[772]), ref _ic2732[774]);
InvokeC(bubbles_2574, "forEach", ref _mc2747[287], Fn((V _arrowThis2741, int _argc2733, V b_2739, V j_2740, V _a2737, V _a2738, V[] _rest2734) => {
MC[] _mc2746 = _mc;
IC[] _ic2745 = _ic;
double a_2742 = 0;
V p_2743 = default;
double sc_2744 = 0;
a_2742 = ((ToNum(t_2730) - ToNum(GetC(b_2739, "t0", ref _ic2745[775]))) / 1000D);
p_2743 = Call(cl_18, V.Undef, ((V)((a_2742 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2744 = (LtN(p_2743, 1D) ? ((0.3 + (0.7 * ToNum(p_2743))) + (0.25 * FdLibm.Sin((ToNum(p_2743) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2739, "g", ref _ic2745[776]), "setAttribute", ref _mc2746[285], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2742 / 0.08))))));
InvokeC(GetC(b_2739, "g", ref _ic2745[779]), "setAttribute", ref _mc2746[286], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2739, "x", ref _ic2745[777]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2739, "y", ref _ic2745[778])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2742 * 4D))), j_2740))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2744)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1989 = Fn((V _self2748, int _argc2749, V t_2755, V _a2752, V _a2753, V _a2754, V[] _rest2750) => {
MC[] _mc2756 = _mc;
IC[] _ic2757 = _ic;
if (_self2748.IsNullish) _self2748 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2756[288]);
if (GtN(k_1850, 0.5)) {
Call(GV("setTimeout", ref _ic2757[782]), V.Undef, GetC(SFX_21, "splash", ref _ic2757[781]), ((V)(120D)));
}
if (GtN(k_1850, 0.85)) {
Call(GV("setTimeout", ref _ic2757[785]), V.Undef, GetC(SFX_21, "splash", ref _ic2757[784]), ((V)(260D)));
}
SetC(st_833, "shake", ((V)((3D + (26D * ToNum(k_1850))))), ref _ic2757[786]);
Invoke(ctx_736, "burst", ((V)(LX_1861)), ((V)((WY_1860 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1850)))))), Lit(ref _sh[83], _ln[83], ((V)((200D + (520D * ToNum(k_1850))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1850))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1850)))))));
Invoke(ctx_736, "burst", ((V)(LX_1861)), ((V)(WY_1860)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1850)))))), Lit(ref _sh[84], _ln[84], ((V)((100D + (150D * ToNum(k_1850))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_828, "forEach", ref _mc2756[291], Fn((V _arrowThis2766, int _argc2758, V fr_2764, V i_2765, V _a2762, V _a2763, V[] _rest2759) => {
IC[] _ic2771 = _ic;
double tx_2767 = 0;
double ty_2768 = 0;
V reach_2769 = default;
double T_2770 = 0;
tx_2767 = (ToNum(GetC(fr_2764, "x", ref _ic2771[787])) - LX_1861);
ty_2768 = ((ToNum(GetC(fr_2764, "y", ref _ic2771[788])) - 60D) - WY_1860);
reach_2769 = (Truthy(GetC(fr_2764, "in", ref _ic2771[789])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1850) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2770 = (0.42 + (System.Math.Abs(tx_2767) / 1400D));
if ((GtN(reach_2769, 0D) && (CV_1908 < 1D))) {
{
double j_2772 = 0;
double n_2773 = 0;
j_2772 = 0D;
n_2773 = Round((5D + (16D * ToNum(reach_2769))));
while (true) {
if (!((j_2772 < n_2773))) break;
double Tj_2775 = 0;
double ex_2776 = 0;
double ey_2777 = 0;
double vx_2778 = 0;
double vy_2779 = 0;
Tj_2775 = (T_2770 * (0.92 + (ToNum(Call(Rq_1914, V.Undef)) * 0.16)));
ex_2776 = (tx_2767 + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 50D));
ey_2777 = (ty_2768 + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 50D));
vx_2778 = (ex_2776 / Tj_2775);
vy_2779 = ((ey_2777 - (((0.5 * 900D) * Tj_2775) * Tj_2775)) / Tj_2775);
Call(spawn_1924, V.Undef, ((V)((LX_1861 + (Sign(tx_2767) * 14D)))), ((V)((WY_1860 - 8D))), ((V)(vx_2778)), ((V)(vy_2779)), ((V)((3D + (ToNum(Call(Rq_1914, V.Undef)) * (2D + (4D * ToNum(k_1850))))))), ((V)(((WY_1860 + ey_2777) + 4D))), ((V)(1D)));
j_2772++;
}
}
}
SetC(fr_2764, "hitAt", Add(Add(t_2755, ((V)((HSTOP_1903 * 1000D)))), ((V)((Truthy(GetC(fr_2764, "in", ref _ic2771[790])) ? 120D : ((CV_1908 >= 1D) ? ((CR1_1942 - 0.06) * 1000D) : (T_2770 * 1000D)))))), ref _ic2771[791]);
SetC(fr_2764, "knock", ((Truthy(GetC(fr_2764, "in", ref _ic2771[792])) ? GeN(k_1850, 0.5) : GeN(k_1850, 0.7)) ? V.True : V.False), ref _ic2771[793]);
SetC(fr_2764, "wetOn", (GetC(fr_2764, "in", ref _ic2771[794]) is var _t2780 && Truthy(_t2780) ? _t2780 : (GeN(k_1850, 0.3) ? V.True : V.False)), ref _ic2771[795]);
Call(GV("setTimeout", ref _ic2771[804]), V.Undef, Fn((V _arrowThis2798, int _argc2792, V _a2794, V _a2795, V _a2796, V _a2797, V[] _rest2793) => {
MC[] _mc2802 = _mc;
IC[] _ic2799 = _ic;
if (Truthy(((GetC(fr_2764, "wetOn", ref _ic2799[800]) is var _t2800 && !Truthy(_t2800) ? _t2800 : GetC(fr_2764, "knock", ref _ic2799[801])) is var _t2801 && !Truthy(_t2801) ? _t2801 : (!(Truthy(GetC(fr_2764, "in", ref _ic2799[802]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2802[290]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2764, "hitAt", ref _ic2771[803])) - ToNum(t_2755))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2757[805]), V.Undef, Fn((V _arrowThis2817, int _argc2811, V _a2813, V _a2814, V _a2815, V _a2816, V[] _rest2812) => {
MC[] _mc2818 = _mc;
Invoke(ctx_736, "toast", tr_1852.Get(1), ((V)((ToNum(W_739) / 2D))), ((V)(70D)), tr_1852.Get(2), (true ? V.True : V.False));
Invoke(ctx_736, "add", ((V)(pts_1853)), ((V)((ToNum(W_739) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1853).End())), tr_1852.Get(2));
if (GtN(k_1850, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2818[293]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1850 = SetC(st_833, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "lipV", ref _ic2819[806])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2819[807]);
v_1851 = GetC(st_833, "lipV", ref _ic2819[808]);
tr_1852 = CallT(tierOf_64, V.Undef, v_1851);
pts_1853 = (Round(ToNum(v_1851)) * 10D);
PX_1854 = 390D;
PY_1855 = 244D;
RX_1856 = 186D;
RY_1857 = 44D;
TB_1858 = 19D;
IR_1859 = 24D;
WY_1860 = (PY_1855 + 9D);
LX_1861 = 370D;
ell_1862 = Fn((V _arrowThis2831, int _argc2820, V cx_2826, V cy_2827, V rx_2828, V ry_2829, V[] _rest2821) => {
V a_2830 = default;
a_2830 = (_argc2820 > 4 ? _rest2821[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2826)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2827)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2828)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2829)).S("\" ").V(a_2830).S("/>").End()));
}, 5, "", true);
b_1863 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1863.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2846[294], Fn((V _arrowThis2845, int _argc2832, V _a2834, V _a2835, V _a2836, V _a2837, V[] _rest2833) => {
V x_2840 = default;
V y_2842 = default;
V s_2844 = default;
{ V _t2838 = ListOf(_a2834);
{ V _t2839 = GetIdx(_t2838, 0D);
x_2840 = _t2839; }
{ V _t2841 = GetIdx(_t2838, 1D);
y_2842 = _t2841; }
{ V _t2843 = GetIdx(_t2838, 2D);
s_2844 = _t2843; }
}
b_1863.S("<g transform=\"translate(").V(x_2840).S(" ").V(y_2842).S(") scale(").V(s_2844).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2846[295], Fn((V _arrowThis2858, int _argc2847, V _a2849, V _a2850, V _a2851, V _a2852, V[] _rest2848) => {
V x_2855 = default;
V s_2857 = default;
{ V _t2853 = ListOf(_a2849);
{ V _t2854 = GetIdx(_t2853, 0D);
x_2855 = _t2854; }
{ V _t2856 = GetIdx(_t2853, 1D);
s_2857 = _t2856; }
}
b_1863.S("<g transform=\"translate(").V(x_2855).S(" 196) scale(").V(s_2857).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1863.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2859 = 0;
x_2859 = (-10D);
while (true) {
if (!(Lt(((V)(x_2859)), Add(W_739, ((V)(20D)))))) break;
b_1863.S("<path d=\"M").N(x_2859).S(" 210V164L").N((x_2859 + 7D)).S(" 156L").N((x_2859 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2859 = (x_2859 + 20D);
}
}
b_1863.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").N((ToNum(H_740) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2861 = 0;
i_2861 = 0D;
while (true) {
if (!((i_2861 < 9D))) break;
b_1863.S("<path d=\"M").N(((i_2861 * 100D) - 60D)).S(" ").V(Add(H_740, ((V)(10D)))).S("L").N(((i_2861 * 100D) + 10D)).S(" 206H").N(((i_2861 * 100D) + 50D)).S("L").N(((i_2861 * 100D) - 10D)).S(" ").V(Add(H_740, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2861++;
}
}
R_1864 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2863 = 0;
i_2863 = 0D;
while (true) {
if (!((i_2863 < 70D))) break;
double x_2865 = 0;
double y_2866 = 0;
double q_2867 = 0;
x_2865 = (ToNum(Call(R_1864, V.Undef)) * ToNum(W_739));
y_2866 = (212D + (ToNum(Call(R_1864, V.Undef)) * (ToNum(H_740) - 212D)));
q_2867 = (0.7 + ((y_2866 - 206D) / 150D));
b_1863.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2865 - (3D * q_2867)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2866)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2867))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2867))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2867))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2867))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2867))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2867))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2867))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2867))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2863++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2846[296], Fn((V _arrowThis2880, int _argc2868, V _a2870, V i_2874, V _a2872, V _a2873, V[] _rest2869) => {
V x_2877 = default;
V y_2879 = default;
{ V _t2875 = ListOf(_a2870);
{ V _t2876 = GetIdx(_t2875, 0D);
x_2877 = _t2876; }
{ V _t2878 = GetIdx(_t2875, 1D);
y_2879 = _t2878; }
}
{
double j_2881 = 0;
j_2881 = 0D;
while (true) {
if (!((j_2881 < 6D))) break;
double fx_2883 = 0;
double fy_2884 = 0;
fx_2883 = (ToNum(Add(x_2877, ((V)((j_2881 * 9D))))) - 22D);
fy_2884 = ((ToNum(y_2879) - 6D) - ((j_2881 % 2D) * 5D));
b_1863.S("<path d=\"M").N(fx_2883).S(" ").V(Add(y_2879, ((V)(2D)))).S("V").N(fy_2884).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2883).S("\" cy=\"").N(fy_2884).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2874, ((V)(j_2881)))) % 5D))).S("\"/>");
j_2881++;
}
}
return default;
}, 2, "", true));
b_1863.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1863.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1863.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1863.S("<g id=\"ygpFlood\"></g>");
b_1863.V(Call(ell_1862, V.Undef, ((V)((PX_1854 + 6D))), ((V)(((PY_1855 + (3D * TB_1858)) + 6D))), ((V)((RX_1856 + 18D))), ((V)((RY_1857 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1863.S("<path d=\"M").N((PX_1854 - RX_1856)).S(" ").N(PY_1855).S("A").N(RX_1856).S(" ").N(RY_1857).S(" 0 1 1 ").N((PX_1854 + RX_1856)).S(" ").N(PY_1855).S("A").N(RX_1856).S(" ").N(RY_1857).S(" 0 1 1 ").N((PX_1854 - RX_1856)).S(" ").N(PY_1855).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1862, V.Undef, ((V)(PX_1854)), ((V)((PY_1855 - 3D))), ((V)((RX_1856 - 9D))), ((V)((RY_1857 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1863.V(Call(ell_1862, V.Undef, ((V)(PX_1854)), ((V)((PY_1855 + 2D))), ((V)((RX_1856 - IR_1859))), ((V)((RY_1857 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1865 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1865, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1862, V.Undef, ((V)(PX_1854)), ((V)(WY_1860)), ((V)(((RX_1856 - IR_1859) - 3D))), ((V)((RY_1857 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2846[297], Fn((V _arrowThis2897, int _argc2885, V _a2887, V i_2891, V _a2889, V _a2890, V[] _rest2886) => {
V x_2894 = default;
V y_2896 = default;
{ V _t2892 = ListOf(_a2887);
{ V _t2893 = GetIdx(_t2892, 0D);
x_2894 = _t2893; }
{ V _t2895 = GetIdx(_t2892, 1D);
y_2896 = _t2895; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1854)), x_2894)) - 16D)).S(" ").V(Add(((V)(WY_1860)), y_2896)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2891) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2846[298], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1854 + 60D)).S(" ").N((WY_1860 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1854 - 90D)).S(" ").N((WY_1860 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2819[809]);
duck_1866 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1867 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1868 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1854 - 112D)).S(" ").N((WY_1860 + 2D)).S(")").End()))));
ballG_1869 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1854 + 122D)).S(" ").N((WY_1860 + 2D)).S(")").End()))));
SetC(duckG_1868, "innerHTML", duck_1866, ref _ic2819[810]);
SetC(ballG_1869, "innerHTML", ballS_1867, ref _ic2819[811]);
SetC(scB_756, "innerHTML", ((V)(b_1863.Str)), ref _ic2819[812]);
waterW_1870 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)("url(#ygpOp)"))));
{
V oc_2898 = default;
oc_2898 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[88], _ln[88], ((V)("ygpOp"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scB_756));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], ((V)(PX_1854)), ((V)((PY_1855 + 2D))), ((V)((RX_1856 - IR_1859))), ((V)((RY_1857 - 7D)))), oc_2898);
InvokeC(scB_756, "appendChild", ref _mc2846[299], waterW_1870);
InvokeC(waterW_1870, "appendChild", ref _mc2846[300], water_1865);
}
flood_1871 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(440D)), ((V)(64D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_756, "querySelector", ref _mc2846[301], ((V)("#ygpFlood"))));
YW_1872 = (WY_1860 + 2D);
splG_1873 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
wc_1874 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[91], _ln[91], ((V)("ygpWc"))), Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, scF_764));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], ((V)((-20D))), ((V)(YW_1872)), Add(W_739, ((V)(40D))), H_740), wc_1874);
waterF_1875 = InvokeC(water_1865, "cloneNode", ref _mc2846[302], (true ? V.True : V.False));
InvokeC(waterF_1875, "setAttribute", ref _mc2846[303], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_764, "appendChild", ref _mc2846[304], waterF_1875);
ringG_1876 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
rings_1877 = InvokeC(Arr(((V)(LX_1861)), ((V)(506D)), ((V)(274D))), "map", ref _mc2846[305], Fn((V _arrowThis2906, int _argc2899, V x_2905, V _a2902, V _a2903, V _a2904, V[] _rest2900) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[93], _ln[93], x_2905, ((V)((YW_1872 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1876);
}, 1, "", true));
InvokeC(scF_764, "appendChild", ref _mc2846[306], duckG_1868);
InvokeC(scF_764, "appendChild", ref _mc2846[307], ballG_1869);
front_1878 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
spillG_1879 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
f_1880 = new JsStrBuf("");
f_1880.S("<path d=\"M").N((PX_1854 - RX_1856)).S(" ").N(PY_1855).S("A").N(RX_1856).S(" ").N(RY_1857).S(" 0 0 0 ").N((PX_1854 + RX_1856)).S(" ").N(PY_1855).S("L").N(((PX_1854 + RX_1856) - IR_1859)).S(" ").N((PY_1855 + 2D)).S("A").N((RX_1856 - IR_1859)).S(" ").N((RY_1857 - 7D)).S(" 0 0 1 ").N(((PX_1854 - RX_1856) + IR_1859)).S(" ").N((PY_1855 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1880.S("<path d=\"M").N(((PX_1854 - RX_1856) + 8D)).S(" ").N((PY_1855 + 6D)).S("A").N((RX_1856 - 8D)).S(" ").N((RY_1857 - 2D)).S(" 0 0 0 ").N(((PX_1854 + RX_1856) - 8D)).S(" ").N((PY_1855 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2846[308], Fn((V _arrowThis2918, int _argc2907, V _a2909, V _a2910, V _a2911, V _a2912, V[] _rest2908) => {
double yt_2919 = 0;
double yb_2920 = 0;
V c_2915 = default;
V j_2917 = default;
{ V _t2913 = ListOf(_a2909);
{ V _t2914 = GetIdx(_t2913, 0D);
c_2915 = _t2914; }
{ V _t2916 = GetIdx(_t2913, 1D);
j_2917 = _t2916; }
}
yt_2919 = ((PY_1855 + 4D) + (ToNum(j_2917) * TB_1858));
yb_2920 = (yt_2919 + TB_1858);
f_1880.S("<path d=\"M").N((PX_1854 - RX_1856)).S(" ").N(yt_2919).S("A").N(RX_1856).S(" ").N(RY_1857).S(" 0 0 0 ").N((PX_1854 + RX_1856)).S(" ").N(yt_2919).S("L").N((PX_1854 + RX_1856)).S(" ").N(yb_2920).S("A").N(RX_1856).S(" ").N(RY_1857).S(" 0 0 1 ").N((PX_1854 - RX_1856)).S(" ").N(yb_2920).S("Z\" fill=\"").V(c_2915).S("\" stroke=\"").S((SEqN(j_2917, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1854 - RX_1856)).S("\" cy=\"").N((yt_2919 + (TB_1858 / 2D))).S("\" r=\"").N((TB_1858 / 2D)).S("\" fill=\"").V(c_2915).S("\"/><circle cx=\"").N((PX_1854 + RX_1856)).S("\" cy=\"").N((yt_2919 + (TB_1858 / 2D))).S("\" r=\"").N((TB_1858 / 2D)).S("\" fill=\"").V(c_2915).S("\"/>").S("<path d=\"M").N(((PX_1854 - RX_1856) + 12D)).S(" ").N((yt_2919 + 5D)).S("A").N((RX_1856 - 12D)).S(" ").N(RY_1857).S(" 0 0 0 ").N(((PX_1854 + RX_1856) - 12D)).S(" ").N((yt_2919 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2917, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2846[309], Fn((V _arrowThis2929, int _argc2921, V u_2927, V i_2928, V _a2925, V _a2926, V[] _rest2922) => {
double x_2930 = 0;
double y_2931 = 0;
double sc_2932 = 0;
x_2930 = (PX_1854 + ((ToNum(u_2927) * RX_1856) * 0.92));
y_2931 = (((PY_1855 + 4D) + (TB_1858 * 1.5)) + ((RY_1857 * System.Math.Sqrt((1D - ((ToNum(u_2927) * ToNum(u_2927)) * 0.85)))) * 0.98));
sc_2932 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2927) * ToNum(u_2927)) * 0.7))));
f_1880.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2930)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2931)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2932)))).S(")\">").S((NumTruthy((ToNum(i_2928) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1880.S("<circle cx=\"").N((PX_1854 + (RX_1856 * 0.7))).S("\" cy=\"").N((((PY_1855 + 4D) + (TB_1858 * 0.5)) + (RY_1857 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1878, "innerHTML", ((V)(f_1880.Str)), ref _ic2819[813]);
spots_1881 = Arr(Lit(ref _sh[94], _ln[94], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[95], _ln[95], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[96], _ln[96], ((V)(506D)), ((V)((WY_1860 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)(274D)), ((V)((WY_1860 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_828, "forEach", ref _mc2846[310], Fn((V _arrowThis2941, int _argc2933, V fr_2939, V i_2940, V _a2937, V _a2938, V[] _rest2934) => {
return Object_assign(fr_2939, GetK(spots_1881, i_2940), Lit(ref _sh[98], _ln[98], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
Call(pace_838, V.Undef, ((V)(3D)), ((V)(2D)));
InvokeC(friends_828, "forEach", ref _mc2846[316], Fn((V _arrowThis2949, int _argc2942, V fr_2948, V _a2945, V _a2946, V _a2947, V[] _rest2943) => {
MC[] _mc2951 = _mc;
IC[] _ic2950 = _ic;
InvokeC(GetC(fr_2948, "c", ref _ic2950[814]), "hide", ref _mc2951[311], (false ? V.True : V.False));
InvokeC(GetC(fr_2948, "c", ref _ic2950[817]), "yaw", ref _mc2951[312], ((V)((Truthy(GetC(fr_2948, "in", ref _ic2950[816])) ? 0D : (LtN(GetC(fr_2948, "side", ref _ic2950[815]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2948, "c", ref _ic2950[821]), "set", ref _mc2951[313], GetC(fr_2948, "x", ref _ic2950[818]), GetC(fr_2948, "y", ref _ic2950[819]), GetC(fr_2948, "size", ref _ic2950[820]));
InvokeC(GetC(fr_2948, "c", ref _ic2950[822]), "depth", ref _mc2951[314], ((V)(0D)));
InvokeC(GetC(fr_2948, "c", ref _ic2950[823]), "play", ref _mc2951[315], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_821, "yaw", ref _mc2846[317], ((V)(0D)));
InvokeC(me_821, "rot", ref _mc2846[318], ((V)(0D)));
InvokeC(me_821, "depth", ref _mc2846[319], ((V)(0D)));
InvokeC(me_821, "hide", ref _mc2846[320], (false ? V.True : V.False));
InvokeC(me_821, "play", ref _mc2846[321], ((V)("idle")));
InvokeC(GetI(rings_1877, 1), "setAttribute", ref _mc2846[322], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1877, 2), "setAttribute", ref _mc2846[323], ((V)("opacity")), ((V)(0.85)));
vr_1882 = Round(ToNum(v_1851));
LV_1883 = ((vr_1882 >= 100D) ? 2D : ((vr_1882 >= 80D) ? 1D : 0D));
BIG_1884 = ((vr_1882 >= 90D) ? V.True : V.False);
PLAY_1885 = 1300D;
T0p_1886 = tNow_827;
noticeAt_1887 = Add(T0p_1886, ((V)(PLAY_1885)));
fallAt_1888 = Add(noticeAt_1887, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1883));
hitAt_1889 = Add(fallAt_1888, ((V)(560D)));
FX0_1890 = (Truthy(BIG_1884) ? (LX_1861 - 330D) : LX_1861);
meXA_1891 = Fn((V _arrowThis2959, int _argc2952, V t_2958, V _a2955, V _a2956, V _a2957, V[] _rest2953) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1890)), ((V)(LX_1861)), Call(cl_18, V.Undef, ((V)(((ToNum(t_2958) - ToNum(fallAt_1888)) / (ToNum(hitAt_1889) - ToNum(fallAt_1888))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1892 = Fn((V _arrowThis2968, int _argc2960, V lx_2966, V ly_2967, V _a2964, V _a2965, V[] _rest2961) => {
return Lit(ref _sh[99], _ln[99], lx_2966, ly_2967, ((V)((0.45 * ToNum(lx_2966)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2967)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2967)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1893 = Lit(ref _sh[100], _ln[100], Arr(), Arr(), Arr(), Arr());
r4_1894 = Fn((V _arrowThis2976, int _argc2969, V x_2975, V _a2972, V _a2973, V _a2974, V[] _rest2970) => {
return ((V)((Round((ToNum(x_2975) * 10000D)) / 10000D)));
}, 1, "", true);
at_1895 = Fn((V _arrowThis2988, int _argc2977, V e_2983, V x_2984, V y_2985, V sx_2986, V[] _rest2978) => {
MC[] _mc2990 = _mc;
V sy_2987 = default;
sy_2987 = (_argc2977 > 4 ? _rest2978[0] : V.Undef);
return InvokeC(e_2983, "setAttribute", ref _mc2990[324], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, x_2984)).S(" ").V(Call(r2_20, V.Undef, y_2985)).S(") scale(").N(H2989(ToNum(sx_2986))).S(" ").N(H2989(ToNum(sy_2987))).S(")").End())));
}, 5, "", true);
pre_1896 = Call(preScene_1987, V.Undef, ((V)(LV_1883)));
BIGs_1897 = (Truthy(BIG_1884) ? Call(bigScene_1988, V.Undef) : V.Null);
hit_1898 = (false ? V.True : V.False);
WO_1899 = ((V)("#1a5fb0"));
WB_1900 = ((V)("#46aef0"));
WL_1901 = ((V)("#a6e3ff"));
km_1902 = Min(ToNum(k_1850), 1.1);
HSTOP_1903 = (0.06 + (0.06 * km_1902));
H1_1904 = (26D + (130D * km_1902));
R1_1905 = (30D + (92D * Min(ToNum(k_1850), 1.05)));
H2_1906 = (LtN(k_1850, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1850), 1.15))));
WC_1907 = (20D + (34D * km_1902));
CV_1908 = ((Round(ToNum(v_1851)) >= 90D) ? 1D : 0D);
LENS_1909 = (((CV_1908 <= 0D) && (Round(ToNum(v_1851)) >= 80D)) ? V.True : V.False);
T2_1910 = 0.16;
HOLD_1911 = (((T2_1910 + 0.42) + 0.16) + ((CV_1908 >= 1D) ? (0.78 + (0.08 * km_1902)) : ((CV_1908 > 0D) ? 0.25 : 0D)));
T3_1912 = (HOLD_1911 + ((CV_1908 >= 1D) ? 0.22 : 0.3));
POP_1913 = (((H2_1906 > 0D) ? (T3_1912 + 0.52) : 0.45) + HSTOP_1903);
Rq_1914 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1915 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1873);
jetG_1916 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1873);
dropG_1917 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
foam_1918 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)("#ffffff")), WL_1901, ((V)(1.5)), ((V)(0D))), ringL_1915);
foamPatch_1919 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[102], _ln[102], ((V)(100D)), ((V)(21D)), ((V)("#ffffff")), ((V)(0D))), ringL_1915);
{
JsStrBuf d_2991 = null;
d_2991 = JsStrBuf.Local("");
{
double i_2992 = 0;
i_2992 = 0D;
while (true) {
if (!((i_2992 < 16D))) break;
double a_2994 = 0;
double r_2995 = 0;
a_2994 = ((i_2992 / 16D) * ToNum(TAU_22));
r_2995 = (NumTruthy((i_2992 % 2D)) ? 0.62 : 1D);
d_2991.S((NumTruthy(i_2992) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2994) * r_2995) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2994) * r_2995) * 26D)))));
i_2992++;
}
}
InvokeC(foam_1918, "setAttribute", ref _mc2846[325], ((V)("d")), ((V)(string.Concat(d_2991.Str, "Z"))));
}
srings_1920 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2846[326], Fn((V _arrowThis3003, int _argc2996, V d0_3002, V _a2999, V _a3000, V _a3001, V[] _rest2997) => {
return Lit(ref _sh[104], _ln[104], d0_3002, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[103], _ln[103], ((V)(140D)), ((V)(28D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)(0D))), ringL_1915));
}, 1, "", true));
minis_1921 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[824]), V.Undef, ((V)(12D)))).V, "map", ref _mc2846[327], Fn((V _arrowThis3010, int _argc3004, V _a3006, V _a3007, V _a3008, V _a3009, V[] _rest3005) => {
return Lit(ref _sh[106], _ln[106], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[105], _ln[105], ((V)(23D)), ((V)(6.4)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D))), ringL_1915), ((V)((-9D))));
}, 0, "", true));
splats_1922 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[825]), V.Undef, ((V)(12D)))).V, "map", ref _mc2846[328], Fn((V _arrowThis3017, int _argc3011, V _a3013, V _a3014, V _a3015, V _a3016, V[] _rest3012) => {
return Lit(ref _sh[108], _ln[108], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], ((V)(9D)), ((V)(3D)), WL_1901, WB_1900, ((V)(1.2)), ((V)(0D))), ringL_1915), ((V)((-9D))));
}, 0, "", true));
drops_1923 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[827]), V.Undef, ((V)(Round((30D + (110D * km_1902))))))).V, "map", ref _mc2846[329], Fn((V _arrowThis3024, int _argc3018, V _a3020, V _a3021, V _a3022, V _a3023, V[] _rest3019) => {
IC[] _ic3026 = _ic;
V g_3025 = default;
g_3025 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[109], _ln[109], ((V)("display:none"))), dropG_1917);
SetC(g_3025, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1900).S("\" stroke=\"").V(WO_1899).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3026[826]);
return Lit(ref _sh[110], _ln[110], g_3025, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1924 = Fn((V _arrowThis3040, int _argc3027, V x_3033, V y_3034, V vx_3035, V vy_3036, V[] _rest3028) => {
MC[] _mc3052 = _mc;
IC[] _ic3053 = _ic;
V q_3041 = default;
V h_3042 = default;
V r_3037 = default;
V ly_3038 = default;
V ns_3039 = default;
r_3037 = (_argc3027 > 4 ? _rest3028[0] : V.Undef);
ly_3038 = (_argc3027 > 5 ? _rest3028[1] : V.Undef);
ns_3039 = (_argc3027 > 6 ? _rest3028[2] : V.Undef);
q_3041 = InvokeC(drops_1923, "find", ref _mc3052[330], Fn((V _arrowThis3050, int _argc3043, V d_3049, V _a3046, V _a3047, V _a3048, V[] _rest3044) => {
IC[] _ic3051 = _ic;
return (!(Truthy(GetC(d_3049, "on", ref _ic3051[828]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3041))) {
return default;
}
Object_assign(q_3041, Lit(ref _sh[111], _ln[111], ((V)(1D)), x_3033, y_3034, vx_3035, vy_3036, ly_3038, ns_3039));
SetC(GetC(GetC(q_3041, "g", ref _ic3053[829]), "style", ref _ic3053[830]), "display", ((V)("")), ref _ic3053[831]);
r_3037 = ((V)((LtN(r_3037, 5D) ? (Round((ToNum(r_3037) * 2D)) / 2D) : Round(ToNum(r_3037)))));
if (SEq(GetC(q_3041, "r", ref _ic3053[832]), r_3037)) {
return default;
}
SetC(q_3041, "r", r_3037, ref _ic3053[833]);
InvokeC(GetC(GetC(q_3041, "g", ref _ic3053[834]), "firstChild", ref _ic3053[835]), "setAttribute", ref _mc3052[331], ((V)("r")), r_3037);
h_3042 = GetC(GetC(q_3041, "g", ref _ic3053[836]), "lastChild", ref _ic3053[837]);
InvokeC(h_3042, "setAttribute", ref _mc3052[332], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3037) * 0.32)))));
InvokeC(h_3042, "setAttribute", ref _mc3052[333], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3037)) * 0.35)))));
InvokeC(h_3042, "setAttribute", ref _mc3052[334], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3037)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1925 = Fn((V _arrowThis3062, int _argc3054, V x_3060, V y_3061, V _a3058, V _a3059, V[] _rest3055) => {
return (((System.Math.Abs((ToNum(x_3060) - PX_1854)) < ((RX_1856 - IR_1859) - 8D)) && LtN(y_3061, (WY_1860 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1926 = ((V)(0D));
land_1927 = Fn((V _arrowThis3071, int _argc3063, V x_3069, V y_3070, V _a3067, V _a3068, V[] _rest3064) => {
MC[] _mc3083 = _mc;
V L2_3072 = default;
V q_3073 = default;
L2_3072 = (Truthy(Call(inPool_1925, V.Undef, x_3069, y_3070)) ? minis_1921 : splats_1922);
q_3073 = (InvokeC(L2_3072, "find", ref _mc3083[335], Fn((V _arrowThis3081, int _argc3074, V o_3080, V _a3077, V _a3078, V _a3079, V[] _rest3075) => {
IC[] _ic3082 = _ic;
return (((ToNum(su_1926) - ToNum(GetC(o_3080, "t0", ref _ic3082[838]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3084 && Truthy(_t3084) ? _t3084 : GetI(L2_3072, 0));
Object_assign(q_3073, Lit(ref _sh[112], _ln[112], su_1926, x_3069, y_3070));
return default;
}, 2, "", true);
crowns_1928 = InvokeC(Arr(Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)((H1_1904 * ((CV_1908 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1905)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[118], _ln[118], ((V)(T3_1912)), ((V)((H1_1904 * 0.45))), ((V)((R1_1905 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1906 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2846[336], Fn((V _arrowThis3092, int _argc3085, V c_3091, V _a3088, V _a3089, V _a3090, V[] _rest3086) => {
return Object_assign(c_3091, Lit(ref _sh[116], _ln[116], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], WL_1901, WO_1899, ((V)(2.2)), ((V)("round"))), jetG_1916), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], WB_1900, WO_1899, ((V)(2.2)), ((V)("round"))), jetG_1916), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), jetG_1916)));
}, 1, "", true));
colE_1930 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], WB_1900, WO_1899, ((V)(2.4)), ((V)("round"))), jetG_1916);
colC_1931 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], WL_1901), jetG_1916);
colH_1932 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), jetG_1916);
InvokeC(InvokeC(InvokeC(crowns_1928, "slice", ref _mc2846[338]), "reverse", ref _mc2846[339]), "forEach", ref _mc2846[340], Fn((V _arrowThis3100, int _argc3093, V c_3099, V _a3096, V _a3097, V _a3098, V[] _rest3094) => {
MC[] _mc3102 = _mc;
IC[] _ic3101 = _ic;
return InvokeC(jetG_1916, "insertBefore", ref _mc3102[337], GetC(c_3099, "b", ref _ic3101[839]), GetC(jetG_1916, "firstChild", ref _ic3101[840]));
}, 1, "", true));
InvokeC(crowns_1928, "forEach", ref _mc2846[343], Fn((V _arrowThis3110, int _argc3103, V c_3109, V _a3106, V _a3107, V _a3108, V[] _rest3104) => {
MC[] _mc3112 = _mc;
IC[] _ic3111 = _ic;
InvokeC(jetG_1916, "appendChild", ref _mc3112[341], GetC(c_3109, "f", ref _ic3111[841]));
InvokeC(jetG_1916, "appendChild", ref _mc3112[342], GetC(c_3109, "hl", ref _ic3111[842]));
return default;
}, 1, "", true));
headOut_1933 = 0D;
colD_1934 = Fn((V _arrowThis3124, int _argc3113, V h_3119, V wb_3120, V wn_3121, V rh_3122, V[] _rest3114) => {
V yc_3125 = default;
V yn_3126 = default;
V X_3127 = default;
V Y_3128 = default;
V dx_3123 = default;
dx_3123 = (_argc3113 > 4 ? _rest3114[0] : V.Undef);
rh_3122 = ((V)(Min(ToNum(rh_3122), (ToNum(h_3119) / 2.6))));
yc_3125 = Add(((V)((-ToNum(h_3119)))), rh_3122);
yn_3126 = Add(yc_3125, ((V)((ToNum(rh_3122) * 0.7))));
X_3127 = Fn((V _arrowThis3136, int _argc3129, V x_3135, V _a3132, V _a3133, V _a3134, V[] _rest3130) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1861)), dx_3123), x_3135));
}, 1, "", true);
Y_3128 = Fn((V _arrowThis3144, int _argc3137, V y_3143, V _a3140, V _a3141, V _a3142, V[] _rest3138) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1860)), y_3143));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3127, V.Undef, ((V)((-ToNum(wb_3120)))))).S(" ").V(Call(Y_3128, V.Undef, ((V)(0D)))).S("C").V(Call(X_3127, V.Undef, ((V)(((-ToNum(wb_3120)) * 0.55))))).S(" ").V(Call(Y_3128, V.Undef, ((V)(((-ToNum(h_3119)) * 0.15))))).S(" ").V(Call(X_3127, V.Undef, ((V)((-ToNum(wn_3121)))))).S(" ").V(Call(Y_3128, V.Undef, ((V)(((-ToNum(h_3119)) * 0.42))))).S(" ").V(Call(X_3127, V.Undef, ((V)((-ToNum(wn_3121)))))).S(" ").V(Call(Y_3128, V.Undef, yn_3126)).S("C").V(Call(X_3127, V.Undef, ((V)((-ToNum(wn_3121)))))).S(" ").V(Call(Y_3128, V.Undef, ((V)((ToNum(yn_3126) - (ToNum(rh_3122) * 0.3)))))).S(" ").V(Call(X_3127, V.Undef, ((V)((-ToNum(rh_3122)))))).S(" ").V(Call(Y_3128, V.Undef, Add(yc_3125, ((V)((ToNum(rh_3122) * 0.3)))))).S(" ").V(Call(X_3127, V.Undef, ((V)((-ToNum(rh_3122)))))).S(" ").V(Call(Y_3128, V.Undef, yc_3125)).S("A").V(Call(r2_20, V.Undef, rh_3122)).S(" ").V(Call(r2_20, V.Undef, rh_3122)).S(" 0 0 1 ").V(Call(X_3127, V.Undef, rh_3122)).S(" ").V(Call(Y_3128, V.Undef, yc_3125)).S("C").V(Call(X_3127, V.Undef, rh_3122)).S(" ").V(Call(Y_3128, V.Undef, Add(yc_3125, ((V)((ToNum(rh_3122) * 0.3)))))).S(" ").V(Call(X_3127, V.Undef, wn_3121)).S(" ").V(Call(Y_3128, V.Undef, ((V)((ToNum(yn_3126) - (ToNum(rh_3122) * 0.3)))))).S(" ").V(Call(X_3127, V.Undef, wn_3121)).S(" ").V(Call(Y_3128, V.Undef, yn_3126)).S("C").V(Call(X_3127, V.Undef, wn_3121)).S(" ").V(Call(Y_3128, V.Undef, ((V)(((-ToNum(h_3119)) * 0.42))))).S(" ").V(Call(X_3127, V.Undef, ((V)((ToNum(wb_3120) * 0.55))))).S(" ").V(Call(Y_3128, V.Undef, ((V)(((-ToNum(h_3119)) * 0.15))))).S(" ").V(Call(X_3127, V.Undef, wb_3120)).S(" ").V(Call(Y_3128, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1936 = (GeN(k_1850, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[122], _ln[122], ((V)(0D))), scB_756) : V.Null);
if (Truthy(bow_1936)) {
SetC(bow_1936, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2846[344], Fn((V _arrowThis3153, int _argc3145, V c_3151, V i_3152, V _a3149, V _a3150, V[] _rest3146) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1861 - 300D) + (ToNum(i_3152) * 9D))).S(" ").N((WY_1860 - 10D)).S("A").N((300D - (ToNum(i_3152) * 9D))).S(" ").N((210D - (ToNum(i_3152) * 7D))).S(" 0 0 1 ").N(((LX_1861 + 300D) - (ToNum(i_3152) * 9D))).S(" ").N((WY_1860 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3151).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2846[345], ((V)(""))), ref _ic2819[843]);
}
if (Truthy(bow_1936)) {
InvokeC(scB_756, "insertBefore", ref _mc2846[346], bow_1936, waterW_1870);
}
if (GeN(k_1850, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2846[348], ((V)(0D)), ((V)((GtN(k_1850, 0.7) ? 7D : 4D)))), "forEach", ref _mc2846[349], Fn((V _arrowThis3162, int _argc3154, V u_3160, V i_3161, V _a3158, V _a3159, V[] _rest3155) => {
MC[] _mc3176 = _mc;
IC[] _ic3175 = _ic;
double x_3163 = 0;
double y0_3164 = 0;
V e_3165 = default;
V pd_3166 = default;
x_3163 = (PX_1854 + (ToNum(u_3160) * RX_1856));
y0_3164 = ((PY_1855 + 4D) + ((RY_1857 * System.Math.Sqrt((1D - (ToNum(u_3160) * ToNum(u_3160))))) * 0.95));
e_3165 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], Call(Fn((V _arrowThis3174, int _argc3167, V hw_3173, V _a3170, V _a3171, V _a3172, V[] _rest3168) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-ToNum(hw_3173)))))).S(" 0Q").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3173)) - 3D))))).S(" 22 ").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3173)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3173))).S("Q0 ").V(Call(r2_20, V.Undef, Add(((V)(50D)), hw_3173))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(hw_3173) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3173))).S("Q").V(Call(r2_20, V.Undef, Add(hw_3173, ((V)(3D))))).S(" 22 ").V(Call(r2_20, V.Undef, hw_3173)).S(" 0Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3161) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D))), spillG_1879);
pd_3166 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[124], _ln[124], ((V)(40D)), ((V)(8D)), ((V)("#8fd6ff")), ((V)(0.7)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(x_3163)))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3164 + 50D))))).S(") scale(0.02)").End()))), spillG_1879);
PushC(GetC(fx_1893, "spills", ref _ic3175[844]), ref _mc3176[347], Lit(ref _sh[125], _ln[125], e_3165, pd_3166, ((V)(x_3163)), ((V)((y0_3164 + 50D))), ((V)((0.12 + (ToNum(i_3161) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_828, "forEach", ref _mc2846[351], Fn((V _arrowThis3184, int _argc3177, V fr_3183, V _a3180, V _a3181, V _a3182, V[] _rest3178) => {
MC[] _mc3186 = _mc;
IC[] _ic3185 = _ic;
SetC(fr_3183, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[126], _ln[126], ((V)(50D)), ((V)(10D)), ((V)("#8fd6ff")), ((V)(0.75)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3183, "x", ref _ic3185[845])).S(" ").V((Truthy(GetC(fr_3183, "in", ref _ic3185[847])) ? ((V)((-99D))) : Add(GetC(fr_3183, "y", ref _ic3185[846]), ((V)(2D))))).S(") scale(0.02)").End())))), ref _ic3185[848]);
InvokeC(scB_756, "insertBefore", ref _mc3186[350], GetC(fr_3183, "pud", ref _ic3185[849]), waterW_1870);
SetC(fr_3183, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3183, "x", ref _ic3185[850])).S(" ").N((ToNum(GetC(fr_3183, "y", ref _ic3185[851])) - 40D)).S(")").End()))), scF_764), ref _ic3185[852]);
return default;
}, 1, "", true));
U0_1938 = 0.04;
F0_1939 = ((CV_1908 >= 1D) ? 0.72 : 0.66);
F1_1940 = (F0_1939 + ((CV_1908 >= 1D) ? 0.26 : 0.24));
CR0_1941 = U0_1938;
CR1_1942 = F1_1940;
CBR_1943 = (F0_1939 - 0.12);
CH_1944 = (CR1_1942 + ((CV_1908 >= 1D) ? (0.12 + (0.08 * km_1902)) : 0.1));
CD_1945 = (CH_1944 + ((CV_1908 >= 1D) ? 0.55 : 0.5));
CTOP_1946 = (-30D);
cvId_1947 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1914, V.Undef)) * 1000000D))).End()));
cvG_1948 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[128], _ln[128], ((V)("display:none"))), scF_764);
lensG_1949 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
SetC(cvG_1948, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1947).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient></defs>").End())), ref _ic2819[853]);
plG_1950 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1948);
cvBody_1951 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1947).S("g)").End()))), plG_1950);
cvLight_1952 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("#a6e3ff")), ((V)(0.35))), plG_1950);
cvFoam_1953 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), plG_1950);
cvEdge_1954 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("none")), WO_1899, ((V)(3D)), ((V)("round"))), plG_1950);
SH_1955 = Add(H_740, ((V)(200D)));
fallG_1956 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1948);
sheet_1957 = Fn((V _arrowThis3194, int _argc3187, V y_3193, V _a3190, V _a3191, V _a3192, V[] _rest3188) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[133], _ln[133], ((V)((-40D))), y_3193, Add(W_739, ((V)(80D))), SH_1955, ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1947).S("g)").End())), ((V)(0D))), fallG_1956);
}, 1, "", true);
shB_1958 = Call(sheet_1957, V.Undef, ((V)((-ToNum(SH_1955)))));
shT_1959 = Call(sheet_1957, V.Undef, ((V)(0D)));
stB_1960 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[134], _ln[134], ((V)(0D))), fallG_1956);
stT_1961 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)(0D))), fallG_1956);
cvIn_1962 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1948);
caus_1963 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[854]), V.Undef, ((V)(((CV_1908 > 0D) ? 7D : 0D))))).V, "map", ref _mc2846[352], Fn((V _arrowThis3201, int _argc3195, V _a3197, V _a3198, V _a3199, V _a3200, V[] _rest3196) => {
return Lit(ref _sh[137], _ln[137], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[136], _ln[136], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1914, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1914, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0D))), cvIn_1962), ((V)((ToNum(Call(Rq_1914, V.Undef)) * ToNum(W_739)))), ((V)((30D + (ToNum(Call(Rq_1914, V.Undef)) * (ToNum(H_740) - 60D))))), ((V)(((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1964 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[855]), V.Undef, ((V)(((CV_1908 > 0D) ? 16D : 0D))))).V, "map", ref _mc2846[353], Fn((V _arrowThis3208, int _argc3202, V _a3204, V _a3205, V _a3206, V _a3207, V[] _rest3203) => {
return Lit(ref _sh[139], _ln[139], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[138], _ln[138], ((V)(Round((2.5 + (ToNum(Call(Rq_1914, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6)), ((V)(0D))), cvIn_1962), ((V)((ToNum(Call(Rq_1914, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * (0.3 + (ToNum(Call(Rq_1914, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1914, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1914, V.Undef)) * 6D))));
}, 0, "", true));
strk_1965 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[856]), V.Undef, ((V)(((CV_1908 > 0D) ? 6D : 0D))))).V, "map", ref _mc2846[354], Fn((V _arrowThis3215, int _argc3209, V _a3211, V _a3212, V _a3213, V _a3214, V[] _rest3210) => {
return Lit(ref _sh[141], _ln[141], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], ((V)("M0 0q12 50 0 100")), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0D))), cvIn_1962), ((V)((ToNum(Call(Rq_1914, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * ToNum(Call(Rq_1914, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1914, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1966 = 7D;
blg_1967 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[857]), V.Undef, ((V)(nB_1966)))).V, "map", ref _mc2846[355], Fn((V _arrowThis3224, int _argc3216, V __3222, V i_3223, V _a3220, V _a3221, V[] _rest3217) => {
return Lit(ref _sh[142], _ln[142], ((V)((ToNum(Add(Add(i_3223, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 0.3))))) / nB_1966))), ((V)(((0.56 + (ToNum(Call(Rq_1914, V.Undef)) * 0.12)) / nB_1966))), ((V)((28D + (ToNum(Call(Rq_1914, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1968 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[858]), V.Undef, ((V)(3D)))).V, "map", ref _mc2846[356], Fn((V _arrowThis3234, int _argc3225, V __3231, V i_3232, V a_3233, V _a3230, V[] _rest3226) => {
return Lit(ref _sh[143], _ln[143], ((V)((ToNum(Add(Add(i_3232, ((V)(0.3))), ((V)((ToNum(Call(Rq_1914, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3233))))), ((V)((11D + (ToNum(Call(Rq_1914, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1914, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1969 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[859]), V.Undef, ((V)(9D)))).V, "map", ref _mc2846[357], Fn((V _arrowThis3243, int _argc3235, V __3241, V i_3242, V _a3239, V _a3240, V[] _rest3236) => {
return Lit(ref _sh[144], _ln[144], ((V)((ToNum(Add(Add(i_3242, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1914, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1914, V.Undef)) * 9D)))));
}, 2, "", true));
if ((CV_1908 > 0D)) {
V bt_3244 = default;
V tp_3245 = default;
V wd_3246 = default;
double N_3247 = 0;
V pl_3248 = default;
V strip_3249 = default;
bt_3244 = Arr();
tp_3245 = Arr();
wd_3246 = Add(W_739, ((V)(80D)));
N_3247 = 172D;
{
double i_3250 = 0;
i_3250 = 0D;
while (true) {
if (!((i_3250 <= N_3247))) break;
double u_3252 = 0;
double x_3253 = 0;
double b_3254 = 0;
double f_3255 = 0;
double hu_3256 = 0;
u_3252 = (i_3250 / N_3247);
x_3253 = ((-40D) + (ToNum(wd_3246) * u_3252));
b_3254 = 0D;
f_3255 = 0D;
hu_3256 = 0D;
{
foreach (V _k3257 in new JsIter(blg_1967)) {
V q_3258 = default;
q_3258 = _k3257;
double d_3259 = 0;
d_3259 = ((u_3252 - ToNum(GetC(q_3258, "u", ref _ic2819[860]))) / ToNum(GetC(q_3258, "r", ref _ic2819[861])));
if (((d_3259 * d_3259) < 1D)) {
b_3254 = Max(b_3254, (ToNum(GetC(q_3258, "A", ref _ic2819[862])) * System.Math.Sqrt((1D - (d_3259 * d_3259)))));
}
}
}
{
foreach (V _k3260 in new JsIter(fng_1968)) {
V q_3261 = default;
q_3261 = _k3260;
double d_3262 = 0;
d_3262 = (((u_3252 - ToNum(GetC(q_3261, "u", ref _ic2819[863]))) * ToNum(wd_3246)) / ToNum(GetC(q_3261, "w", ref _ic2819[864])));
if (((d_3262 * d_3262) < 1D)) {
f_3255 = Max(f_3255, ((ToNum(GetC(q_3261, "L", ref _ic2819[865])) - ToNum(GetC(q_3261, "w", ref _ic2819[866]))) + (ToNum(GetC(q_3261, "w", ref _ic2819[867])) * System.Math.Sqrt((1D - (d_3262 * d_3262))))));
}
}
}
{
foreach (V _k3263 in new JsIter(hmp_1969)) {
V q_3264 = default;
q_3264 = _k3263;
double d_3265 = 0;
d_3265 = ((u_3252 - ToNum(GetC(q_3264, "u", ref _ic2819[868]))) / ToNum(GetC(q_3264, "r", ref _ic2819[869])));
if (((d_3265 * d_3265) < 1D)) {
hu_3256 = Max(hu_3256, (ToNum(GetC(q_3264, "A", ref _ic2819[870])) * System.Math.Sqrt((1D - (d_3265 * d_3265)))));
}
}
}
PushC(bt_3244, ref _mc2846[358], Arr(((V)(x_3253)), ((V)((Max(b_3254, f_3255) + (3D * FdLibm.Sin((u_3252 * 23D))))))));
PushC(tp_3245, ref _mc2846[359], Arr(((V)(x_3253)), ((V)(((-hu_3256) + (3D * FdLibm.Sin((u_3252 * 17D))))))));
i_3250++;
}
}
pl_3248 = Fn((V _arrowThis3274, int _argc3266, V a_3272, V dy_3273, V _a3270, V _a3271, V[] _rest3267) => {
MC[] _mc3284 = _mc;
return InvokeC(InvokeC(a_3272, "map", ref _mc3284[360], Fn((V _arrowThis3283, int _argc3275, V p_3281, V i_3282, V _a3279, V _a3280, V[] _rest3276) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_3282) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_3281, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_3281, 1), dy_3273))).End()));
}, 2, "", true)), "join", ref _mc3284[361], ((V)("")));
}, 2, "", true);
strip_3249 = Fn((V _arrowThis3296, int _argc3285, V g_3291, V a_3292, V y_3293, V col_3294, V[] _rest3286) => {
IC[] _ic3297 = _ic;
V dy_3295 = default;
dy_3295 = (_argc3285 > 4 ? _rest3286[0] : V.Undef);
SetC(g_3291, "innerHTML", ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pl_3248, V.Undef, a_3292, ((V)(0D)))).S("L").V(Add(W_739, ((V)(40D)))).S(" ").V(y_3293).S("L-40 ").V(y_3293).S("Z\" fill=\"").V(col_3294).S("\"/><path d=\"").V(Call(pl_3248, V.Undef, a_3292, dy_3295)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.7\"/><path d=\"").V(Call(pl_3248, V.Undef, a_3292, ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V(WO_1899).S("\" stroke-width=\"3\" stroke-linejoin=\"round\"/>").End())), ref _ic3297[871]);
return default;
}, 5, "", true);
Call(strip_3249, V.Undef, stB_1960, bt_3244, ((V)((-8D))), ((V)("#2479d6")), ((V)((-9D))));
Call(strip_3249, V.Undef, stT_1961, tp_3245, ((V)(8D)), ((V)("#62c6f8")), ((V)(9D)));
}
fdr_1970 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[873]), V.Undef, ((V)(((CV_1908 >= 1D) ? 14D : ((CV_1908 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2846[363], Fn((V _arrowThis3304, int _argc3298, V _a3300, V _a3301, V _a3302, V _a3303, V[] _rest3299) => {
MC[] _mc3307 = _mc;
IC[] _ic3308 = _ic;
V g_3305 = default;
double r_3306 = 0;
g_3305 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[145], _ln[145], ((V)("display:none"))), cvG_1948);
r_3306 = (5D + (ToNum(Call(Rq_1914, V.Undef)) * 9D));
InvokeC(cvG_1948, "insertBefore", ref _mc3307[362], g_3305, plG_1950);
SetC(g_3305, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3306)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3306 * 1.25))))).S("\" fill=\"").V(WB_1900).S("\" stroke=\"").V(WO_1899).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3306 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3306) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3306) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3308[872]);
return Lit(ref _sh[146], _ln[146], g_3305, ((V)(((CV_1908 >= 1D) ? (20D + (ToNum(Call(Rq_1914, V.Undef)) * (ToNum(W_739) - 40D))) : (PX_1854 + (((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 0.6) * ToNum(W_739)))))), ((V)(((F0_1939 - 0.14) + (ToNum(Call(Rq_1914, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1914, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1971 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[874]), V.Undef, ((V)(((CV_1908 >= 1D) ? 26D : ((CV_1908 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2846[364], Fn((V _arrowThis3315, int _argc3309, V _a3311, V _a3312, V _a3313, V _a3314, V[] _rest3310) => {
return Lit(ref _sh[148], _ln[148], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[147], _ln[147], ((V)(Round((3D + (ToNum(Call(Rq_1914, V.Undef)) * 6D))))), WB_1900, WO_1899, ((V)(2D)), ((V)(0D))), cvG_1948), ((V)(0D)));
}, 0, "", true));
nL_1972 = ((CV_1908 >= 1D) ? Round((6D + (4D * km_1902))) : ((CV_1908 > 0D) ? 4D : (Truthy(LENS_1909) ? 11D : 0D)));
eTop_1973 = Fn((V _arrowThis3323, int _argc3316, V y0_3322, V _a3319, V _a3320, V _a3321, V[] _rest3317) => {
return ((V)((CH_1944 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3322) - CTOP_1946) / (ToNum(Add(H_740, ((V)(110D)))) - CTOP_1946)))), ((V)(0D)), ((V)(1D))))) * (CD_1945 - CH_1944)))));
}, 1, "", true);
lens_1974 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2819[876]), V.Undef, ((V)(nL_1972)))).V, "map", ref _mc2846[366], Fn((V _arrowThis3332, int _argc3324, V __3330, V i_3331, V _a3328, V _a3329, V[] _rest3325) => {
MC[] _mc3338 = _mc;
IC[] _ic3339 = _ic;
double r_3333 = 0;
V g_3334 = default;
double y0_3335 = 0;
V c_3336 = default;
V tr_3337 = default;
r_3333 = (Truthy(LENS_1909) ? (15D + (ToNum(Call(Rq_1914, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1914, V.Undef)) * 12D)));
g_3334 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[149], _ln[149], ((V)(0D))), lensG_1949);
y0_3335 = ((CV_1908 >= 1D) ? (16D + (ToNum(Call(Rq_1914, V.Undef)) * (ToNum(H_740) - 66D))) : ((CV_1908 > 0D) ? ((ToNum(H_740) * 0.22) + ((ToNum(Call(Rq_1914, V.Undef)) * ToNum(H_740)) * 0.5)) : ((ToNum(H_740) * 0.1) + (ToNum(Call(Rq_1914, V.Undef)) * ((ToNum(H_740) * 0.8) - 50D)))));
c_3336 = Call(r2_20, V.Undef, ((V)((r_3333 * 0.35))));
tr_3337 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[150], _ln[150], ((V)(JsStrBuf.Begin().S("M").N((-ToNum(c_3336))).S(" -90A").V(c_3336).S(" ").V(c_3336).S(" 0 0 1 ").V(c_3336).S(" -90V0A").V(c_3336).S(" ").V(c_3336).S(" 0 0 1 ").N((-ToNum(c_3336))).S(" 0Z").End())), ((V)("#e6f6ff")), ((V)(0.5)), ((V)(0D))));
InvokeC(lensG_1949, "insertBefore", ref _mc3338[365], tr_3337, g_3334);
SetC(g_3334, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3333)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3333 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3333) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3333)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3333 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3333) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3333) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3333) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3333) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3333 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3333) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3339[875]);
return Lit(ref _sh[151], _ln[151], g_3334, tr_3337, ((V)(r_3333)), ((V)((((CV_1908 > 0D) && (CV_1908 < 1D)) ? (PX_1854 + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1914, V.Undef)) * (ToNum(W_739) - 60D)))))), ((V)(y0_3335)), ((CV_1908 >= 1D) ? Call(eTop_1973, V.Undef, ((V)(y0_3335))) : ((V)(((CV_1908 > 0D) ? ((CH_1944 + 0.06) + (ToNum(Call(Rq_1914, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1914, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1914, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1914, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1914, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1914, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1975 = 0D;
cvHit_1976 = 0D;
cvFell_1977 = 0D;
cvIO_1978 = 0D;
cvB_1979 = Lit(ref _sh[152], _ln[152], ((V)(PX_1854)), ((V)(WY_1860)), ((V)(150D)), ((V)(WY_1860)));
shakeOff_1982 = Fn((V _arrowThis3349, int _argc3340, V fr_3346, V q_3347, V E_3348, V _a3345, V[] _rest3341) => {
IC[] _ic3352 = _ic;
double s_3350 = 0;
double dec_3351 = 0;
s_3350 = (ToNum(q_3347) / 0.55);
dec_3351 = (1D - s_3350);
SetC(E_3348, "spin", Add((GetC(E_3348, "spin", ref _ic3352[877]) is var _t3353 && Truthy(_t3353) ? _t3353 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3347) * ToNum(TAU_22)) * 6.5))) * dec_3351)))), ref _ic3352[878]);
SetC(E_3348, "sq", Add((GetC(E_3348, "sq", ref _ic3352[879]) is var _t3354 && Truthy(_t3354) ? _t3354 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3347) * ToNum(TAU_22)) * 13D))) * dec_3351)))), ref _ic3352[880]);
SetC(E_3348, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3347) * ToNum(TAU_22)) * 6.5))))), ref _ic3352[881]);
SetC(E_3348, "earR", ((V)((-ToNum(GetC(E_3348, "earL", ref _ic3352[882]))))), ref _ic3352[883]);
SetC(E_3348, "close", ((V)(1D)), ref _ic3352[884]);
SetC(E_3348, "open", ((V)(0.3)), ref _ic3352[885]);
SetC(fr_3346, "flT", ((V)((ToNum((GetC(fr_3346, "flT", ref _ic3352[886]) is var _t3355 && Truthy(_t3355) ? _t3355 : ((V)(0D)))) - (1D / 60D)))), ref _ic3352[887]);
if ((LeN(GetC(fr_3346, "flT", ref _ic3352[888]), 0D) && (s_3350 < 0.85))) {
double dir_3356 = 0;
SetC(fr_3346, "flT", ((V)(0.03)), ref _ic3352[889]);
dir_3356 = (LtN(Call(Rq_1914, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1924, V.Undef, Add(Add(GetC(fr_3346, "x", ref _ic3352[890]), (GetC(fr_3346, "dx", ref _ic3352[891]) is var _t3357 && Truthy(_t3357) ? _t3357 : ((V)(0D)))), ((V)((dir_3356 * 16D)))), ((V)(((Truthy(GetC(fr_3346, "in", ref _ic3352[893])) ? (WY_1860 - 24D) : (ToNum(GetC(fr_3346, "y", ref _ic3352[892])) - 44D)) + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3356 * (120D + (ToNum(Call(Rq_1914, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1914, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1914, V.Undef)) * 3D)))), (Truthy(GetC(fr_3346, "in", ref _ic3352[895])) ? ((V)((WY_1860 + 4D))) : Add(GetC(fr_3346, "y", ref _ic3352[894]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1983 = Fn((V _arrowThis3368, int _argc3358, V fr_3364, V q_3365, V E_3366, V i_3367, V[] _rest3359) => {
IC[] _ic3371 = _ic;
double hp_3369 = 0;
double dn_3370 = 0;
hp_3369 = (Truthy(GetC(fr_3364, "in", ref _ic3371[896])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3365) * ToNum(TAU_22)) / 0.5))), i_3367)))));
dn_3370 = (Truthy(GetC(fr_3364, "in", ref _ic3371[897])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3365) * ToNum(TAU_22)) / 0.5))), i_3367))))));
Object_assign(E_3366, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3369))), ((V)((((-0.12) * hp_3369) + (0.13 * dn_3370)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3365) * 9D))), i_3367)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3365) * 14D))), i_3367))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3365) * 14D))), i_3367))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1861 - ToNum(GetC(fr_3364, "x", ref _ic3371[898]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1984 = Arr(scB_756, scF_764);
DROP_1985 = (41D * ((Round(ToNum(v_1851)) >= 100D) ? 0.7 : ((Round(ToNum(v_1851)) >= 90D) ? 0.3 : 0D)));
lvlY_1986 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3372, int _argc3373, V dt_3379, V t_3380, V _a3377, V _a3378, V[] _rest3374) => {
MC[] _mc3388 = _mc;
IC[] _ic3394 = _ic;
double ts_3381 = 0;
V meY_3382 = default;
if (_self3372.IsNullish) _self3372 = GlobalV;
if (Truthy((((DROP_1985 > 0D) ? V.True : V.False) is var _t3383 && !Truthy(_t3383) ? _t3383 : hit_1898))) {
double w_3384 = 0;
V a_3385 = default;
V y_3386 = default;
w_3384 = (((ToNum(t_3380) - ToNum(hitAt_1889)) / 1000D) - HSTOP_1903);
a_3385 = Call(cl_18, V.Undef, ((V)(((w_3384 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3386 = Call(r2_20, V.Undef, ((V)(((DROP_1985 * (1D - Pow((1D - ToNum(a_3385)), 3D))) + (GeN(a_3385, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3384 - 0.58)) * 3D))) * FdLibm.Sin(((w_3384 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3386, lvlY_1986)) {
V tr_3387 = default;
lvlY_1986 = y_3386;
tr_3387 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3386).S(")").End()));
InvokeC(water_1865, "setAttribute", ref _mc3388[367], ((V)("transform")), tr_3387);
InvokeC(waterF_1875, "setAttribute", ref _mc3388[368], ((V)("transform")), tr_3387);
InvokeC(ringG_1876, "setAttribute", ref _mc3388[369], ((V)("transform")), tr_3387);
InvokeC(duckG_1868, "setAttribute", ref _mc3388[370], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1854 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1860 + 2D))), y_3386))).S(")").End())));
InvokeC(ballG_1869, "setAttribute", ref _mc3388[371], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1854 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1860 + 2D))), y_3386))).S(")").End())));
}
}
ts_3381 = ((ToNum(t_3380) - ToNum(T0p_1886)) / 1000D);
InvokeC(pre_1896, "update", ref _mc3388[372], t_3380, dt_3379, hit_1898);
if (Truthy(BIGs_1897)) {
InvokeC(BIGs_1897, "frame", ref _mc3388[373], t_3380, dt_3379);
}
if (!(Truthy(hit_1898))) {
V u_3389 = default;
V y_3390 = default;
u_3389 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3380) - ToNum(fallAt_1888)) / (ToNum(hitAt_1889) - ToNum(fallAt_1888))))), ((V)(0D)), ((V)(1D)));
y_3390 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1860 + 48D))), ((V)((ToNum(u_3389) * ToNum(u_3389)))));
InvokeC(me_821, "set", ref _mc3388[374], Call(lerp_19, V.Undef, ((V)(FX0_1890)), ((V)(LX_1861)), u_3389), y_3390, ((V)(128D)));
InvokeC(me_821, "rot", ref _mc3388[375], ((V)(((4D * FdLibm.Sin((ts_3381 * 9D))) + (Truthy(BIG_1884) ? (16D * (1D - ToNum(u_3389))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_821, "pose", ref _mc3388[376], NewObj(6).Spread(Call(HUP_832, V.Undef, ((V)(ts_3381)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1882 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1882 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3381 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3381 * 19D))))))).V);
InvokeC(me_821, "hide", ref _mc3388[377], (Lt(t_3380, fallAt_1888) ? V.True : V.False));
if (Ge(t_3380, hitAt_1889)) {
hit_1898 = (true ? V.True : V.False);
InvokeC(pre_1896, "commit", ref _mc3388[378]);
Call(boom_1989, V.Undef, t_3380);
if (Truthy(BIGs_1897)) {
InvokeC(BIGs_1897, "afterBoom", ref _mc3388[379]);
}
}
} else {
double u_3391 = 0;
u_3391 = ((ToNum(t_3380) - ToNum(hitAt_1889)) / 1000D);
InvokeC(me_821, "rot", ref _mc3388[380], ((V)(0D)));
InvokeC(GetI(rings_1877, 0), "setAttribute", ref _mc3388[381], ((V)("opacity")), ((V)(((u_3391 < POP_1913) ? 0D : 0.85))));
if ((u_3391 < HSTOP_1903)) {
InvokeC(me_821, "hide", ref _mc3388[382], (false ? V.True : V.False));
InvokeC(me_821, "set", ref _mc3388[383], ((V)(LX_1861)), ((V)((WY_1860 + 30D))), ((V)(128D)));
InvokeC(me_821, "pose", ref _mc3388[384], Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3391 < POP_1913)) {
InvokeC(me_821, "hide", ref _mc3388[385], (true ? V.True : V.False));
} else {
double q_3392 = 0;
V E_3393 = default;
q_3392 = (u_3391 - POP_1913);
E_3393 = Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(1D)));
InvokeC(me_821, "hide", ref _mc3388[386], (false ? V.True : V.False));
InvokeC(me_821, "set", ref _mc3388[387], ((V)(LX_1861)), ((V)((((WY_1860 + 36D) + (FdLibm.Sin((u_3391 * 3D)) * 2D)) + ((q_3392 < 0.22) ? ((0.22 - q_3392) * 60D) : 0D)))), ((V)(128D)));
if ((q_3392 < 0.22)) {
Object_assign(E_3393, Lit(ref _sh[156], _ln[156], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3392 < 0.34)) {
Object_assign(E_3393, Lit(ref _sh[157], _ln[157], ((V)(((0.2 * (0.34 - q_3392)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3392 < 0.89)) {
Call(shakeOff_1982, V.Undef, (GetC(me_821, "fr", ref _ic3394[899]) is var _t3395 && Truthy(_t3395) ? _t3395 : SetC(me_821, "fr", Lit(ref _sh[158], _ln[158], ((V)(LX_1861)), ((V)(1D))), ref _ic3394[900])), ((V)((q_3392 - 0.34))), E_3393);
} else {
Call(laugh_1983, V.Undef, Lit(ref _sh[159], _ln[159], ((V)((LX_1861 - 1D))), ((V)(1D))), ((V)((q_3392 - 0.89))), E_3393, ((V)(0D)));
}
}
}
InvokeC(me_821, "pose", ref _mc3388[388], E_3393);
}
}
}
if (Truthy(hit_1898)) {
double u_3396 = 0;
V wy_3397 = default;
V sh_3398 = default;
double sx_3399 = 0;
double sy_3400 = 0;
u_3396 = ((ToNum(t_3380) - ToNum(hitAt_1889)) / 1000D);
Call(splashUpd_1937, V.Undef, ((V)(u_3396)), dt_3379);
InvokeC(GetC(fx_1893, "sheets", ref _ic3394[904]), "forEach", ref _mc3388[391], Fn((V _arrowThis3408, int _argc3401, V q_3407, V _a3404, V _a3405, V _a3406, V[] _rest3402) => {
MC[] _mc3412 = _mc;
IC[] _ic3411 = _ic;
V w_3409 = default;
V fade_3410 = default;
w_3409 = Call(cl_18, V.Undef, ((V)(((u_3396 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3410 = Call(cl_18, V.Undef, ((V)((1D - ((u_3396 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3407, "e", ref _ic3411[902]), "setAttribute", ref _mc3412[389], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3407, "len", ref _ic3411[901])) * ToNum(w_3409)))))).S(" 999").End())));
InvokeC(GetC(q_3407, "e", ref _ic3411[903]), "setAttribute", ref _mc3412[390], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3410))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1893, "spills", ref _ic3394[913]), "forEach", ref _mc3388[393], Fn((V _arrowThis3420, int _argc3413, V q_3419, V _a3416, V _a3417, V _a3418, V[] _rest3414) => {
MC[] _mc3424 = _mc;
IC[] _ic3423 = _ic;
V w_3421 = default;
V fade_3422 = default;
w_3421 = Call(cl_18, V.Undef, ((V)(((u_3396 - ToNum(GetC(q_3419, "dl", ref _ic3423[905]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3422 = Call(cl_18, V.Undef, ((V)((1D - ((u_3396 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
Call(at_1895, V.Undef, GetC(q_3419, "e", ref _ic3423[906]), GetC(q_3419, "x", ref _ic3423[907]), ((V)((ToNum(GetC(q_3419, "y", ref _ic3423[908])) - 50D))), ((V)(1D)), ((V)(Max(0.01, ToNum(w_3421)))));
InvokeC(GetC(q_3419, "e", ref _ic3423[909]), "setAttribute", ref _mc3424[392], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3422))))));
Call(at_1895, V.Undef, GetC(q_3419, "pd", ref _ic3423[910]), GetC(q_3419, "x", ref _ic3423[911]), GetC(q_3419, "y", ref _ic3423[912]), ((V)(((4D + ((26D * ToNum(w_3421)) * ToNum(Add(((V)(0.5)), k_1850)))) / 40D))), ((V)(((1D + ((5D * ToNum(w_3421)) * ToNum(Add(((V)(0.5)), k_1850)))) / 8D))));
return default;
}, 1, "", true));
if (GtN(k_1850, 0.45)) {
V fw_3425 = default;
double fe_3426 = 0;
fw_3425 = Call(cl_18, V.Undef, ((V)(((u_3396 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3426 = (1D - Pow((1D - ToNum(fw_3425)), 3D));
Call(at_1895, V.Undef, flood_1871, ((V)(PX_1854)), ((V)(((PY_1855 + (3D * TB_1858)) + 16D))), ((V)((((RX_1856 + 10D) + ((120D + (320D * (ToNum(k_1850) - 0.45))) * fe_3426)) / 440D))), ((V)((((RY_1857 * 0.8) + ((14D + (40D * (ToNum(k_1850) - 0.45))) * fe_3426)) / 64D))));
InvokeC(flood_1871, "setAttribute", ref _mc3388[394], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3425) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3396 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1850, 0.5) && (u_3396 > 0.55)) && (u_3396 < 2.2))) {
SetC(st_833, "rainT", ((V)((ToNum((GetC(st_833, "rainT", ref _ic3394[914]) is var _t3427 && Truthy(_t3427) ? _t3427 : ((V)(0D)))) - ToNum(dt_3379)))), ref _ic3394[915]);
if (LeN(GetC(st_833, "rainT", ref _ic3394[916]), 0D)) {
SetC(st_833, "rainT", ((V)(0.03)), ref _ic3394[917]);
Invoke(ctx_736, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3394[918]), "random", ref _mc3388[395])) * ToNum(W_739)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1850)))))), Lit(ref _sh[160], _ln[160], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1850)));
}
}
wy_3397 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3396 * 12D)) * ToNum(k_1850)) * 5D) * FdLibm.Exp(((-u_3396) * 1.6))) + ((Max(0D, (ToNum(k_1850) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3396 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1865, "setAttribute", ref _mc3388[396], ((V)("transform")), wy_3397);
InvokeC(waterF_1875, "setAttribute", ref _mc3388[397], ((V)("transform")), wy_3397);
InvokeC(Arr(duckG_1868, ballG_1869), "forEach", ref _mc3388[399], Fn((V _arrowThis3436, int _argc3428, V g_3434, V i_3435, V _a3432, V _a3433, V[] _rest3429) => {
MC[] _mc3439 = _mc;
double bx_3437 = 0;
double by_3438 = 0;
bx_3437 = ((((Truthy(i_3435) ? 1D : (-1D)) * 18D) * ToNum(k_1850)) * Min(1D, (u_3396 * 3D)));
by_3438 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3396 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1850)))) * (GtN(k_1850, 0.4) ? 1D : 0.3));
InvokeC(g_3434, "setAttribute", ref _mc3439[398], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3435) ? (PX_1854 + 122D) : (PX_1854 - 112D)) + bx_3437))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1860 + 2D) + by_3438))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3438 * (Truthy(i_3435) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3398 = Add(((u_3396 < HSTOP_1903) ? GetC(st_833, "shake", ref _ic3394[919]) : ((V)((ToNum(GetC(st_833, "shake", ref _ic3394[920])) * FdLibm.Exp(((-(u_3396 - HSTOP_1903)) * 5D)))))), ((V)((((CV_1908 > 0D) && ((u_3396 - HSTOP_1903) > CR1_1942)) ? (((CV_1908 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3396 - HSTOP_1903) - CR1_1942)) * 8D))) : 0D))));
sx_3399 = ((ToNum(InvokeC(GV("Math", ref _ic3394[921]), "random", ref _mc3388[400])) - 0.5) * ToNum(sh_3398));
sy_3400 = ((ToNum(InvokeC(GV("Math", ref _ic3394[922]), "random", ref _mc3388[401])) - 0.5) * ToNum(sh_3398));
InvokeC(shakeG_1984, "forEach", ref _mc3388[403], Fn((V _arrowThis3447, int _argc3440, V g_3446, V _a3443, V _a3444, V _a3445, V[] _rest3441) => {
MC[] _mc3448 = _mc;
return InvokeC(g_3446, "setAttribute", ref _mc3448[402], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3399)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3400)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_736, "crl", ref _ic3394[923]), "style", ref _ic3394[924]), "transform", ((V)((GtN(sh_3398, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3399 / ToNum(W_739)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3400 / ToNum(H_740)) * 100D))))).S("%)").End() : ""))), ref _ic3394[925]);
}
meY_3382 = (!(Truthy(hit_1898)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1860 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3380) - ToNum(fallAt_1888)) / (ToNum(hitAt_1889) - ToNum(fallAt_1888))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1860)));
InvokeC(friends_828, "forEach", ref _mc3388[413], Fn((V _arrowThis3457, int _argc3449, V fr_3455, V i_3456, V _a3453, V _a3454, V[] _rest3450) => {
MC[] _mc3486 = _mc;
IC[] _ic3468 = _ic;
V c_3458 = default;
V sd_3459 = default;
double ph_3460 = 0;
V wetK_3461 = default;
V E_3462 = default;
V dx_3463 = default;
V dy_3464 = default;
V rot_3465 = default;
double u_3466 = 0;
double qh_3467 = 0;
c_3458 = GetC(fr_3455, "c", ref _ic3468[926]);
sd_3459 = GetC(fr_3455, "side", ref _ic3468[927]);
ph_3460 = (ToNum(i_3456) * 1.7);
wetK_3461 = (GetC(fr_3455, "in", ref _ic3468[928]) is var _t3469 && Truthy(_t3469) ? _t3469 : (GeN(k_1850, 0.3) ? V.True : V.False));
E_3462 = V.Undef;
dx_3463 = ((V)(0D));
dy_3464 = ((V)(0D));
rot_3465 = ((V)(0D));
u_3466 = (Truthy((hit_1898 is var _t3470 && !Truthy(_t3470) ? _t3470 : (IsFiniteV(GetC(fr_3455, "hitAt", ref _ic3468[930])) ? V.True : V.False))) ? ((ToNum(t_3380) - ToNum(GetC(fr_3455, "hitAt", ref _ic3468[929]))) / 1000D) : (-1D));
qh_3467 = (Truthy(hit_1898) ? ((ToNum(t_3380) - ToNum(hitAt_1889)) / 1000D) : (-1D));
if (((!(Truthy(hit_1898)) || (u_3466 < 0D)) || !(Truthy(GetC(fr_3455, "wetOn", ref _ic3468[931]))))) {
if (Truthy((hit_1898 is var _t3471 && !Truthy(_t3471) ? _t3471 : (!(Truthy(wetK_3461)) ? V.True : V.False)))) {
Call(laugh_1983, V.Undef, fr_3455, ((V)(qh_3467)), (E_3462 = NewObj(0).V), i_3456);
if ((qh_3467 < POP_1913)) {
Object_assign(E_3462, Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1861 - ToNum(GetC(fr_3455, "x", ref _ic3468[932]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3472 = default;
double hp_3473 = 0;
V lu_3474 = default;
brace_3472 = (Truthy(wetK_3461) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1898) ? (((CV_1908 >= 1D) && !(Truthy(GetC(fr_3455, "in", ref _ic3468[934])))) ? ((((ToNum(t_3380) - ToNum(hitAt_1889)) / 1000D) - HSTOP_1903) - CBR_1943) : (0.3 + ((ToNum(t_3380) - ToNum(GetC(fr_3455, "hitAt", ref _ic3468[933]))) / 1000D))) : (((CV_1908 >= 1D) && !(Truthy(GetC(fr_3455, "in", ref _ic3468[935])))) ? (-1D) : (((ToNum(t_3380) - ToNum(hitAt_1889)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3473 = Max(0D, FdLibm.Sin(((ts_3381 * 10D) + ph_3460)));
lu_3474 = (Truthy(((hit_1898 is var _t3475 && !Truthy(_t3475) ? _t3475 : ((CV_1908 > 0D) ? V.True : V.False)) is var _t3476 && !Truthy(_t3476) ? _t3476 : (!(Truthy(GetC(fr_3455, "in", ref _ic3468[936]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3380) - ToNum(hitAt_1889)) / 1000D) - HSTOP_1903) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3462 = Lit(ref _sh[162], _ln[162], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1861 - ToNum(GetC(fr_3455, "x", ref _ic3468[937]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1854 - ToNum(GetC(fr_3455, "x", ref _ic3468[938]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3474), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3382) - (ToNum(GetC(fr_3455, "y", ref _ic3468[939])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3474)) * (1D - ToNum(brace_3472))))), ((V)(((1D - ToNum(brace_3472)) * (1D - ToNum(lu_3474))))), ((V)(((1D - ToNum(brace_3472)) * (1D - ToNum(lu_3474))))), ((V)((((0.6 + (0.4 * ToNum(lu_3474))) * (1D - ToNum(brace_3472))) + (0.35 * ToNum(brace_3472))))), ((V)((0.95 * ToNum(brace_3472)))), ((V)((Truthy(GetC(fr_3455, "in", ref _ic3468[940])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3381 * 10D) + ph_3460)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3381 * 10D) + ph_3460)))))), ((V)((Truthy(GetC(fr_3455, "in", ref _ic3468[941])) ? 0D : (((9D * hp_3473) * (1D - ToNum(brace_3472))) * (1D - (0.7 * ToNum(lu_3474))))))), ((V)((((Truthy(GetC(fr_3455, "in", ref _ic3468[942])) ? (0.04 * FdLibm.Sin(((ts_3381 * 9D) + ph_3460))) : ((hp_3473 > 0.15) ? ((-0.08) * hp_3473) : ((0.12 * (0.15 - hp_3473)) / 0.15))) * (1D - ToNum(brace_3472))) + (0.2 * ToNum(brace_3472))))), ((V)((((Truthy(GetC(fr_3455, "in", ref _ic3468[943])) ? (6D * FdLibm.Sin(((ts_3381 * 7D) + ph_3460))) : 0D) * (1D - ToNum(brace_3472))) + ((9D * ToNum(sd_3459)) * ToNum(brace_3472))))));
}
} else {
if (Truthy(GetC(fr_3455, "in", ref _ic3468[944]))) {
E_3462 = Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3455, "knock", ref _ic3468[945]))) {
double F_3477 = 0;
double Hf_3478 = 0;
F_3477 = (0.55 + (0.45 * Min(1D, ToNum(k_1850))));
Hf_3478 = (80D + (220D * ToNum(k_1850)));
if ((u_3466 < F_3477)) {
double a_3479 = 0;
a_3479 = (u_3466 / F_3477);
dy_3464 = ((V)(((((-Hf_3478) * 4D) * a_3479) * (1D - a_3479))));
rot_3465 = ((V)(((16D * ToNum(sd_3459)) * FdLibm.Sin((a_3479 * System.Math.PI)))));
Object_assign(E_3462, Lit(ref _sh[164], _ln[164], ((V)(((a_3479 < 0.5) ? ((-0.24) * (1D - (2D * a_3479))) : ((-0.14) * ((2D * a_3479) - 1D))))), ((V)(((720D * a_3479) * ToNum(sd_3459)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3479 > 0.25) && (a_3479 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3466 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3466 * 30D)))))), ((V)(((a_3479 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3480 = 0;
q_3480 = (u_3466 - F_3477);
if (!(Truthy(GetC(fr_3455, "dunk", ref _ic3468[946])))) {
SetC(fr_3455, "dunk", ((V)(1D)), ref _ic3468[947]);
Call(land_1927, V.Undef, GetC(fr_3455, "x", ref _ic3468[948]), ((V)((WY_1860 + 2D))));
Call(land_1927, V.Undef, ((V)((ToNum(GetC(fr_3455, "x", ref _ic3468[949])) - 20D))), ((V)((WY_1860 + 4D))));
{
double j_3481 = 0;
j_3481 = 0D;
while (true) {
if (!((j_3481 < 10D))) break;
double a2_3483 = 0;
double sp_3484 = 0;
a2_3483 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1914, V.Undef)) - 0.5) * 2.2));
sp_3484 = (140D + (ToNum(Call(Rq_1914, V.Undef)) * 160D));
Call(spawn_1924, V.Undef, Add(GetC(fr_3455, "x", ref _ic3468[950]), ((V)((FdLibm.Cos(a2_3483) * 10D)))), ((V)((WY_1860 - 4D))), ((V)((FdLibm.Cos(a2_3483) * sp_3484))), ((V)((FdLibm.Sin(a2_3483) * sp_3484))), ((V)((2.5 + (ToNum(Call(Rq_1914, V.Undef)) * 3D)))), ((V)(((WY_1860 - 6D) + (ToNum(Call(Rq_1914, V.Undef)) * 20D)))));
j_3481++;
}
}
}
dy_3464 = ((V)(((q_3480 < 0.14) ? ((34D * q_3480) / 0.14) : (34D * Max(0D, (1D - ((q_3480 - 0.14) / 0.22)))))));
if ((q_3480 < 0.36)) {
Object_assign(E_3462, Lit(ref _sh[165], _ln[165], ((V)(((q_3480 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3480 < 0.5)) {
Object_assign(E_3462, Lit(ref _sh[166], _ln[166], ((V)(((0.15 * (0.5 - q_3480)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3480 < 1.05)) {
Call(shakeOff_1982, V.Undef, fr_3455, ((V)((q_3480 - 0.5))), E_3462);
} else {
Call(laugh_1983, V.Undef, fr_3455, ((V)((q_3480 - 1.05))), E_3462, i_3456);
}
}
}
}
} else {
if ((u_3466 < 0.12)) {
Object_assign(E_3462, Lit(ref _sh[167], _ln[167], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3459))))));
} else {
if ((u_3466 < 0.6)) {
Object_assign(E_3462, Lit(ref _sh[168], _ln[168], ((V)((0.28 * Max(0D, (1D - ((u_3466 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3459)) * (1D - ((u_3466 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3466 * 20D)))))));
} else {
if ((u_3466 < 1.15)) {
Call(shakeOff_1982, V.Undef, fr_3455, ((V)((u_3466 - 0.6))), E_3462);
} else {
Call(laugh_1983, V.Undef, fr_3455, ((V)((u_3466 - 1.15))), E_3462, i_3456);
}
}
}
}
InvokeC(GetK(rings_1877, (GetC(fr_3455, "ri", ref _ic3468[951]) is var _t3485 && Truthy(_t3485) ? _t3485 : ((V)(1D)))), "setAttribute", ref _mc3486[404], ((V)("opacity")), ((V)((LtN(dy_3464, (-12D)) ? 0D : 0.85))));
} else {
double pw_3487 = 0;
E_3462 = Lit(ref _sh[169], _ln[169], ((V)(Max(0D, (1D - (Max(0D, (u_3466 - 2D)) * 0.3))))));
if (Truthy(BIG_1884)) {
double D2_3488 = 0;
double GU_3489 = 0;
D2_3488 = (ToNum(sd_3459) * 34D);
GU_3489 = Max(1.2, (((CD_1945 - CR1_1942) + 0.06) + 0.45));
if ((u_3466 < 0.35)) {
double a_3490 = 0;
double e_3491 = 0;
a_3490 = (u_3466 / 0.35);
e_3491 = (1D - ((1D - a_3490) * (1D - a_3490)));
dx_3463 = ((V)((D2_3488 * e_3491)));
dy_3464 = ((V)(((-26D) * FdLibm.Sin((a_3490 * System.Math.PI)))));
rot_3465 = ((V)(((ToNum(sd_3459) * 86D) * e_3491)));
Object_assign(E_3462, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3466 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3466 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3466 < GU_3489)) {
double q_3492 = 0;
q_3492 = (u_3466 - 0.35);
dx_3463 = ((V)(D2_3488));
rot_3465 = ((V)((ToNum(sd_3459) * (86D + ((7D * FdLibm.Exp(((-q_3492) * 9D))) * FdLibm.Cos((q_3492 * 30D)))))));
Object_assign(E_3462, Lit(ref _sh[171], _ln[171], ((V)(((q_3492 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3492 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3492 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3492 * 3D))))), ((V)(0.05))));
} else {
if ((u_3466 < (GU_3489 + 0.35))) {
double a_3493 = 0;
double e_3494 = 0;
a_3493 = ((u_3466 - GU_3489) / 0.35);
e_3494 = ((a_3493 * a_3493) * (3D - (2D * a_3493)));
dx_3463 = ((V)(D2_3488));
rot_3465 = ((V)(((ToNum(sd_3459) * 86D) * (1D - e_3494))));
dy_3464 = ((V)(((-20D) * FdLibm.Sin((a_3493 * System.Math.PI)))));
Object_assign(E_3462, Lit(ref _sh[172], _ln[172], ((V)(0.5)), ((V)((120D + (50D * a_3493)))), ((V)((120D + (50D * a_3493)))), ((V)(((a_3493 < 0.5) ? (-0.1) : (0.12 * (1D - a_3493)))))));
} else {
if ((u_3466 < (GU_3489 + 0.9))) {
dx_3463 = ((V)(D2_3488));
Call(shakeOff_1982, V.Undef, fr_3455, ((V)(((u_3466 - GU_3489) - 0.35))), E_3462);
} else {
dx_3463 = ((V)(D2_3488));
Call(laugh_1983, V.Undef, fr_3455, ((V)(((u_3466 - GU_3489) - 0.9))), E_3462, i_3456);
if (!(Truthy(GetC(fr_3455, "said", ref _ic3468[952])))) {
SetC(fr_3455, "said", ((V)(1D)), ref _ic3468[953]);
InvokeC(BIGs_1897, "say", ref _mc3486[405], Add(GetC(fr_3455, "x", ref _ic3468[954]), ((V)(D2_3488))), ((V)((ToNum(GetC(fr_3455, "y", ref _ic3468[955])) - 150D))), ((V)((Truthy(i_3456) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3455, "knock", ref _ic3468[956]))) {
double F_3495 = 0;
double D2_3496 = 0;
F_3495 = 0.5;
D2_3496 = (ToNum(sd_3459) * (20D + (40D * ToNum(k_1850))));
if ((u_3466 < F_3495)) {
double a_3497 = 0;
a_3497 = (u_3466 / F_3495);
dx_3463 = ((V)((D2_3496 * (1D - ((1D - a_3497) * (1D - a_3497))))));
dy_3464 = ((V)(((((-(30D + (30D * ToNum(k_1850)))) * 4D) * a_3497) * (1D - a_3497))));
rot_3465 = ((V)(((ToNum(sd_3459) * 22D) * FdLibm.Sin((a_3497 * System.Math.PI)))));
Object_assign(E_3462, Lit(ref _sh[173], _ln[173], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3466 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3466 * 35D)))))), ((V)(((ToNum(sd_3459) * 260D) * a_3497))), ((V)((-0.3)))));
} else {
double q_3498 = 0;
q_3498 = (u_3466 - F_3495);
dx_3463 = ((V)(D2_3496));
if ((q_3498 < 0.45)) {
Object_assign(E_3462, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3498) * 9D))) * FdLibm.Cos((q_3498 * 30D))) + 0.04))), ((V)(((ToNum(sd_3459) * 260D) * Max(0D, (1D - (q_3498 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3498 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3498 < 1D)) {
double g_3499 = 0;
g_3499 = (q_3498 - 0.45);
Object_assign(E_3462, ((g_3499 < 0.15) ? Lit(ref _sh[175], _ln[175], ((V)((1D - (g_3499 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3499 < 0.42) ? Lit(ref _sh[176], _ln[176], ((V)((20D * FdLibm.Sin((((g_3499 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[177], _ln[177], ((V)((0.18 * (1D - ((g_3499 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3498 < 1.55)) {
Call(shakeOff_1982, V.Undef, fr_3455, ((V)((q_3498 - 1D))), E_3462);
} else {
Call(laugh_1983, V.Undef, fr_3455, ((V)((q_3498 - 1.55))), E_3462, i_3456);
}
}
}
}
} else {
double D2_3500 = 0;
D2_3500 = (ToNum(sd_3459) * (10D + (14D * ToNum(k_1850))));
if ((u_3466 < 0.1)) {
dx_3463 = ((V)((((D2_3500 * 0.4) * u_3466) / 0.1)));
Object_assign(E_3462, Lit(ref _sh[178], _ln[178], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3459))))));
} else {
if ((u_3466 < 0.6)) {
double a_3501 = 0;
a_3501 = ((u_3466 - 0.1) / 0.5);
dx_3463 = ((V)((D2_3500 * (0.4 + (0.6 * (1D - ((1D - a_3501) * (1D - a_3501))))))));
Object_assign(E_3462, Lit(ref _sh[179], _ln[179], ((V)((8D * FdLibm.Sin((Min(1D, (a_3501 * 1.6)) * System.Math.PI))))), ((V)(((a_3501 < 0.3) ? (-0.12) : (0.1 * (1D - a_3501))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3459)) * (1D - a_3501)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3466 < 1.15)) {
dx_3463 = ((V)(D2_3500));
Call(shakeOff_1982, V.Undef, fr_3455, ((V)((u_3466 - 0.6))), E_3462);
} else {
dx_3463 = ((V)(D2_3500));
Call(laugh_1983, V.Undef, fr_3455, ((V)((u_3466 - 1.15))), E_3462, i_3456);
}
}
}
}
}
pw_3487 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3466 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1850))));
Call(at_1895, V.Undef, GetC(fr_3455, "pud", ref _ic3468[957]), Add(GetC(fr_3455, "x", ref _ic3468[958]), ((V)((ToNum(dx_3463) * 0.5)))), Add(GetC(fr_3455, "y", ref _ic3468[959]), ((V)(2D))), ((V)(((8D + (34D * pw_3487)) / 50D))), ((V)(((2D + (6D * pw_3487)) / 10D))));
}
}
if (Truthy(((GetC(fr_3455, "wetOn", ref _ic3468[960]) is var _t3502 && !Truthy(_t3502) ? _t3502 : ((u_3466 >= 0D) ? V.True : V.False)) is var _t3503 && !Truthy(_t3503) ? _t3503 : ((CV_1908 < 1D) ? V.True : V.False)))) {
V w2_3504 = default;
w2_3504 = Call(cl_18, V.Undef, ((V)((u_3466 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3455, "slap", ref _ic3468[961]), "setAttribute", ref _mc3486[406], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3504))) * ((u_3466 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3455, "slap", ref _ic3468[964]), "setAttribute", ref _mc3486[407], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3455, "x", ref _ic3468[962]), dx_3463))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3455, "y", ref _ic3468[963]), dy_3464)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3504))))))).S(")").End())));
}
{
V PR_3505 = default;
PR_3505 = InvokeC(pre_1896, "friend", ref _mc3486[408], fr_3455, i_3456, t_3380, dt_3379);
if (Truthy(PR_3505)) {
V w_3506 = default;
V M_3507 = default;
w_3506 = GetC(PR_3505, "w", ref _ic3468[965]);
M_3507 = NewObj(0).V;
{
foreach (V _k3508 in ForInKeys(GetC(PR_3505, "E", ref _ic3468[966]))) {
V kk_3509 = default;
kk_3509 = _k3508;
SetK(M_3507, kk_3509, ((V)((ToNum(GetK(GetC(PR_3505, "E", ref _ic3468[967]), kk_3509)) * (1D - ToNum(w_3506))))));
}
}
{
foreach (V _k3510 in ForInKeys(E_3462)) {
V kk_3511 = default;
kk_3511 = _k3510;
SetK(M_3507, kk_3511, Add((GetK(M_3507, kk_3511) is var _t3512 && Truthy(_t3512) ? _t3512 : ((V)(0D))), ((V)((ToNum(GetK(E_3462, kk_3511)) * ToNum(w_3506))))));
}
}
E_3462 = M_3507;
dx_3463 = Call(lerp_19, V.Undef, GetC(PR_3505, "dx", ref _ic3468[968]), dx_3463, w_3506);
dy_3464 = Call(lerp_19, V.Undef, GetC(PR_3505, "dy", ref _ic3468[969]), dy_3464, w_3506);
rot_3465 = Call(lerp_19, V.Undef, GetC(PR_3505, "rot", ref _ic3468[970]), rot_3465, w_3506);
}
}
if (Truthy((BIGs_1897 is var _t3513 && !Truthy(_t3513) ? _t3513 : InvokeC(BIGs_1897, "own", ref _mc3486[409], fr_3455, t_3380)))) {
return default;
}
SetC(fr_3455, "dx", dx_3463, ref _ic3468[971]);
InvokeC(c_3458, "pose", ref _mc3486[410], E_3462);
InvokeC(c_3458, "rot", ref _mc3486[411], rot_3465, ((V)(50D)), ((V)(92D)));
InvokeC(c_3458, "set", ref _mc3486[412], Add(GetC(fr_3455, "x", ref _ic3468[972]), dx_3463), Add(GetC(fr_3455, "y", ref _ic3468[973]), dy_3464), GetC(fr_3455, "size", ref _ic3468[974]));
return default;
}, 2, "", true));
if (Truthy(((hit_1898 is var _t3514 && !Truthy(_t3514) ? _t3514 : (((ToNum(t_3380) - ToNum(hitAt_1889)) > Max(3300D, ((POP_1913 + ((CV_1908 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3515 && !Truthy(_t3515) ? _t3515 : (!(Truthy(GetC(st_833, "done", ref _ic3394[975]))) ? V.True : V.False)))) {
SetC(st_833, "done", ((V)(1D)), ref _ic3394[976]);
Call(pace_838, V.Undef, ((V)(6D)), ((V)(2D)));
InvokeC(ctx_736, "finish", ref _mc3388[414], Lit(ref _sh[180], _ln[180], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1851))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_833, "top", ref _ic3394[977])))).S(" \u00b7 ").V(GetC(st_833, "boosts", ref _ic3394[978])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__856, V.Undef, dt_3379, t_3380);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_854 = Fn((V _self3516, int _argc3517, V dt_3523, V t_3524, V _a3521, V _a3522, V[] _rest3518) => {
MC[] _mc3537 = _mc;
IC[] _ic3536 = _ic;
V fly_3525 = default;
V fk_3526 = default;
V A_3527 = default;
V B_3528 = default;
Tup ct_3529 = default;
double sx_3530 = 0;
double sy_3531 = 0;
Tup cam_3532 = default;
V zz_3533 = default;
V tr_3534 = default;
V gv_3535 = default;
if (_self3516.IsNullish) _self3516 = GlobalV;
fly_3525 = (SEqS(GetC(st_833, "phase", ref _ic3536[979]), "fly") ? V.True : V.False);
fk_3526 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "v", ref _ic3536[980])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_833, "z", ((V)(Z0_826)), ref _ic3536[981]);
SetC(st_833, "lc", ((V)(0D)), ref _ic3536[982]);
if (!(Truthy(fly_3525))) {
SetC(st_833, "sc", GetC(st_833, "s", ref _ic3536[983]), ref _ic3536[984]);
} else {
SetC(st_833, "sc", Call(lerp_19, V.Undef, GetC(st_833, "sc", ref _ic3536[985]), ((V)((LEN_47 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3523)) * 3D)))))), ref _ic3536[986]);
}
A_3527 = (Truthy(fly_3525) ? C0_822 : RIDE0_824);
B_3528 = (Truthy(fly_3525) ? C1_823 : RIDE1_825);
ct_3529 = new Tup(Call(lerp_19, V.Undef, GetI(A_3527, 0), GetI(B_3528, 0), fk_3526), Call(lerp_19, V.Undef, GetI(A_3527, 1), GetI(B_3528, 1), fk_3526));
SetC(st_833, "cx", Call(lerp_19, V.Undef, GetC(st_833, "cx", ref _ic3536[987]), ct_3529.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3523)) * 2.5)))))), ref _ic3536[988]);
SetC(st_833, "cy", Call(lerp_19, V.Undef, GetC(st_833, "cy", ref _ic3536[989]), ct_3529.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3523)) * 2.5)))))), ref _ic3536[990]);
sx_3530 = 0D;
sy_3531 = 0D;
if (GtN(GetC(st_833, "shake", ref _ic3536[991]), 0.2)) {
sx_3530 = (((ToNum(InvokeC(GV("Math", ref _ic3536[992]), "random", ref _mc3537[415])) - 0.5) * 2D) * ToNum(GetC(st_833, "shake", ref _ic3536[993])));
sy_3531 = (((ToNum(InvokeC(GV("Math", ref _ic3536[994]), "random", ref _mc3537[416])) - 0.5) * 2D) * ToNum(GetC(st_833, "shake", ref _ic3536[995])));
OpSetC(st_833, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3523)) * 7D)))), ref _ic3536[996]);
}
if (((SEqS(GetC(st_833, "phase", ref _ic3536[997]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3536[998]), "ramp")) && GtN(GetC(st_833, "v", ref _ic3536[999]), 62D))) {
double a_3538 = 0;
a_3538 = (((ToNum(GetC(st_833, "v", ref _ic3536[1000])) - 62D) / 45D) * 1.4);
sx_3530 = (sx_3530 + ((ToNum(InvokeC(GV("Math", ref _ic3536[1001]), "random", ref _mc3537[417])) - 0.5) * a_3538));
sy_3531 = (sy_3531 + ((ToNum(InvokeC(GV("Math", ref _ic3536[1002]), "random", ref _mc3537[418])) - 0.5) * a_3538));
}
SetC(st_833, "hc", Call(lerp_19, V.Undef, (GetC(st_833, "hc", ref _ic3536[1003]) is var _t3539 && Truthy(_t3539) ? _t3539 : ((V)(0D))), ((V)((SEqS(GetC(st_833, "phase", ref _ic3536[1005]), "ride") ? (0.7 * ToNum(GetC(st_833, "ha", ref _ic3536[1004]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3523)) * 12D)))))), ref _ic3536[1006]);
cam_3532 = CallT(Wp_29, V.Undef, GetC(st_833, "sc", ref _ic3536[1007]), GetC(st_833, "lc", ref _ic3536[1008]), Add(((V)((ToNum(Call(HS_62, V.Undef, GetC(st_833, "sc", ref _ic3536[1009]))) - (0.15 * SH_50)))), GetC(st_833, "hc", ref _ic3536[1010])));
SetC(st_833, "tx", ((V)((ToNum(Add(GetC(st_833, "cx", ref _ic3536[1011]), ((V)(sx_3530)))) - (ToNum(GetC(st_833, "z", ref _ic3536[1012])) * ToNum(cam_3532.Get(0)))))), ref _ic3536[1013]);
SetC(st_833, "ty", ((V)((ToNum(Add(GetC(st_833, "cy", ref _ic3536[1014]), ((V)(sy_3531)))) - (ToNum(GetC(st_833, "z", ref _ic3536[1015])) * ToNum(cam_3532.Get(1)))))), ref _ic3536[1016]);
zz_3533 = InvokeC(GetC(st_833, "z", ref _ic3536[1017]), "toFixed", ref _mc3537[419], ((V)(5D)));
tr_3534 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3533).S(" 0 0 ").V(zz_3533).S(" ").V(Call(r2_20, V.Undef, GetC(st_833, "tx", ref _ic3536[1018]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_833, "ty", ref _ic3536[1019]))).S(")").End()));
InvokeC(wB_748, "setAttribute", ref _mc3537[420], ((V)("transform")), tr_3534);
InvokeC(wF_757, "setAttribute", ref _mc3537[421], ((V)("transform")), tr_3534);
InvokeC(wL_743, "setAttribute", ref _mc3537[422], ((V)("transform")), tr_3534);
gv_3535 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_62, V.Undef, GetC(st_833, "sc", ref _ic3536[1020]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3535, GetC(st_833, "gv", ref _ic3536[1021]))) {
SetC(st_833, "gv", gv_3535, ref _ic3536[1022]);
SetC(GetC(skyR_747, "style", ref _ic3536[1023]), "display", ((V)((GeN(gv_3535, 1D) ? "none" : ""))), ref _ic3536[1024]);
InvokeC(skyR_747, "setAttribute", ref _mc3537[423], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3535))))));
SetC(GetC(wL_743, "style", ref _ic3536[1025]), "display", ((V)((LeN(gv_3535, 0D) ? "none" : ""))), ref _ic3536[1026]);
SetC(GetC(gLawnNear_762, "style", ref _ic3536[1027]), "display", ((V)((LeN(gv_3535, 0D) ? "none" : ""))), ref _ic3536[1028]);
InvokeC(gLawnNear_762, "setAttribute", ref _mc3537[424], ((V)("opacity")), gv_3535);
}
Call(ensure_790, V.Undef, GetC(st_833, "sc", ref _ic3536[1029]), GetC(st_833, "z", ref _ic3536[1030]));
Call(feed_798, V.Undef, GetC(st_833, "sc", ref _ic3536[1031]), GetC(st_833, "z", ref _ic3536[1032]));
return default;
}, 2, "camera", false);
place_855 = Fn((V _self3540, int _argc3541, V t_3547, V dt_3548, V _a3545, V _a3546, V[] _rest3542) => {
MC[] _mc3557 = _mc;
IC[] _ic3556 = _ic;
V gh_3549 = default;
V gp_3550 = default;
double air_3551 = 0;
V ride_3552 = default;
double bob_3553 = 0;
Tup p_3554 = default;
double nI_3555 = 0;
if (_self3540.IsNullish) _self3540 = GlobalV;
gh_3549 = (SEqS(GetC(st_833, "phase", ref _ic3556[1036]), "fly") ? (LtN(GetC(st_833, "s", ref _ic3556[1034]), LEN_47) ? Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3556[1033])) : ((V)(0D))) : Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3556[1035])));
gp_3550 = Call(Wp_29, V.Undef, GetC(st_833, "s", ref _ic3556[1037]), GetC(st_833, "l", ref _ic3556[1038]), gh_3549);
air_3551 = (ToNum(GetC(st_833, "h", ref _ic3556[1039])) - ToNum(gh_3549));
InvokeC(meSh_767, "setAttribute", ref _mc3557[425], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3550)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3556[1040])).S(") scale(").V(Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)((1D - (air_3551 / 300D)))), ((V)(0.5)), ((V)(1D))))).S(" 1)").End())));
InvokeC(meSh_767, "setAttribute", ref _mc3557[426], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3551 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
riderD_769 = Add(CallT(Wp_29, V.Undef, GetC(st_833, "s", ref _ic3556[1041]), GetC(st_833, "l", ref _ic3556[1042]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3558 in new JsIter(stands_768)) {
V o_3559 = default;
o_3559 = _k3558;
V fr_3560 = default;
fr_3560 = (Gt(GetC(o_3559, "d", ref _ic3556[1043]), riderD_769) ? V.True : V.False);
if (!SEq(fr_3560, GetC(o_3559, "fr", ref _ic3556[1044]))) {
Call(sortIn_770, V.Undef, o_3559, fr_3560);
}
}
}
ride_3552 = ((SEqS(GetC(st_833, "phase", ref _ic3556[1045]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3556[1046]), "ramp")) ? V.True : V.False);
bob_3553 = (Truthy((ride_3552 is var _t3561 && !Truthy(_t3561) ? _t3561 : (LeN(GetC(st_833, "ha", ref _ic3556[1048]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3547) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "v", ref _ic3556[1047])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3554 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic3556[1049]), GetC(st_833, "l", ref _ic3556[1050]), GetC(st_833, "h", ref _ic3556[1051]));
InvokeC(me_821, "set", ref _mc3557[427], p_3554.Get(0), Add(p_3554.Get(1), ((V)(((5D + bob_3553) * ToNum(GetC(st_833, "z", ref _ic3556[1052])))))), ((V)((K_54 * ToNum(GetC(st_833, "z", ref _ic3556[1053]))))));
InvokeC(me_821, "rot", ref _mc3557[428], (SEqS(GetC(st_833, "phase", ref _ic3556[1061]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_833, "vh", ref _ic3556[1054]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_833, "phase", ref _ic3556[1060]), "ramp") ? (((-(ToNum(Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3556[1055]))) - SH_50)) / RH_49) * 16D) : (((SEqS(GetC(st_833, "phase", ref _ic3556[1057]), "ride") && GtN(GetC(st_833, "s", ref _ic3556[1058]), SD0_56)) && LtN(GetC(st_833, "s", ref _ic3556[1059]), DS1_61)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_833, "s", ref _ic3556[1056])) - SD0_56)) / (DS1_61 - SD0_56)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_833, "phase", ref _ic3556[1062]), "fly") && GeN(GetC(st_833, "lipV", ref _ic3556[1063]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3552 is var _t3562 && !Truthy(_t3562) ? _t3562 : (LeN(GetC(st_833, "ha", ref _ic3556[1064]), 1D) ? V.True : V.False)) is var _t3563 && !Truthy(_t3563) ? _t3563 : (GtN(GetC(st_833, "v", ref _ic3556[1065]), 42D) ? V.True : V.False)))) {
OpSetC(st_833, "trail", 1, dt_3548, ref _ic3556[1066]);
if (LeN(GetC(st_833, "trail", ref _ic3556[1067]), 0D)) {
Tup q_3564 = default;
SetC(st_833, "trail", ((V)((GtN(GetC(st_833, "v", ref _ic3556[1069]), 85D) ? 0.045 : (GtN(GetC(st_833, "v", ref _ic3556[1068]), 65D) ? 0.056 : 0.07)))), ref _ic3556[1070]);
q_3564 = CallT(scr_834, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic3556[1071])) - 14D))), GetC(st_833, "l", ref _ic3556[1072]), GetC(st_833, "h", ref _ic3556[1073]));
Invoke(ctx_736, "burst", q_3564.Get(0), ((V)((ToNum(q_3564.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_833, "v", ref _ic3556[1074]), 80D) ? 1D : 0D)) + (GtN((GetC(st_833, "nitro", ref _ic3556[1075]) is var _t3565 && Truthy(_t3565) ? _t3565 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[181], _ln[181], ((V)((60D + (ToNum(GetC(st_833, "v", ref _ic3556[1076])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
nI_3555 = (Truthy(ride_3552) ? (ToNum((GetC(st_833, "nitro", ref _ic3556[1077]) is var _t3566 && Truthy(_t3566) ? _t3566 : ((V)(0D)))) * ToNum((GetC(st_833, "nk", ref _ic3556[1078]) is var _t3567 && Truthy(_t3567) ? _t3567 : ((V)(0D))))) : 0D);
if ((nI_3555 > 0.02)) {
V nO_3568 = default;
if (!(Truthy(GetC(st_833, "nS", ref _ic3556[1079])))) {
SetC(st_833, "nS", Arr(), ref _ic3556[1080]);
}
while (LtN(GetLen(GetC(st_833, "nS", ref _ic3556[1081])), 9D)) {
PushC(GetC(st_833, "nS", ref _ic3556[1086]), ref _mc3557[432], Lit(ref _sh[182], _ln[182], Add(Add(GetC(st_833, "s", ref _ic3556[1082]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3556[1083]), "random", ref _mc3557[429])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3556[1084]), "random", ref _mc3557[430])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3556[1085]), "random", ref _mc3557[431])) * 90D))))));
}
nO_3568 = Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3555 * 1.6))))));
InvokeC(GetC(st_833, "nS", ref _ic3556[1108]), "forEach", ref _mc3557[437], Fn((V _arrowThis3577, int _argc3569, V q_3575, V i_3576, V _a3573, V _a3574, V[] _rest3570) => {
MC[] _mc3583 = _mc;
IC[] _ic3582 = _ic;
Tup a_3578 = default;
Tup b_3579 = default;
double ex_3580 = 0;
double ey_3581 = 0;
OpSetC(q_3575, "s", 1, ((V)((((ToNum(GetC(st_833, "v", ref _ic3582[1087])) * KV_40) * 0.9) * ToNum(dt_3548)))), ref _ic3582[1088]);
if ((LtN(GetC(q_3575, "s", ref _ic3582[1089]), (ToNum(GetC(st_833, "s", ref _ic3582[1090])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3575, "l", ref _ic3582[1091])) - ToNum(GetC(st_833, "l", ref _ic3582[1092])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3575, "s", ref _ic3582[1093])) - ToNum(GetC(st_833, "s", ref _ic3582[1094])))) < 60D)))) {
SetC(q_3575, "s", Add(Add(GetC(st_833, "s", ref _ic3582[1095]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3582[1096]), "random", ref _mc3583[433])) * 450D)))), ref _ic3582[1097]);
SetC(q_3575, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3582[1098]), "random", ref _mc3583[434])) * 2D) - 1D) * 0.92))), ref _ic3582[1099]);
}
a_3578 = CallT(scr_834, V.Undef, GetC(q_3575, "s", ref _ic3582[1100]), GetC(q_3575, "l", ref _ic3582[1101]), Add(Call(HS_62, V.Undef, GetC(q_3575, "s", ref _ic3582[1102])), ((V)(1D))));
b_3579 = CallT(scr_834, V.Undef, Add(GetC(q_3575, "s", ref _ic3582[1103]), ((V)((ToNum(GetC(q_3575, "n", ref _ic3582[1104])) * (0.6 + nI_3555))))), GetC(q_3575, "l", ref _ic3582[1105]), Add(Call(HS_62, V.Undef, Add(GetC(q_3575, "s", ref _ic3582[1106]), GetC(q_3575, "n", ref _ic3582[1107]))), ((V)(1D))));
ex_3580 = (ToNum(b_3579.Get(0)) - ToNum(a_3578.Get(0)));
ey_3581 = (ToNum(b_3579.Get(1)) - ToNum(a_3578.Get(1)));
InvokeC(GetK(nStreak_813, i_3576), "setAttribute", ref _mc3583[435], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, a_3578.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3578.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ey_3581, ex_3580) * 57.2958))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((Hypot(ex_3580, ey_3581) / 100D))))).S(" 1)").End())));
InvokeC(GetK(nStreak_813, i_3576), "setAttribute", ref _mc3583[436], ((V)("opacity")), nO_3568);
return default;
}, 2, "", true));
SetC(st_833, "nOn", ((V)(1D)), ref _ic3556[1109]);
} else {
if (Truthy(GetC(st_833, "nOn", ref _ic3556[1110]))) {
SetC(st_833, "nOn", ((V)(0D)), ref _ic3556[1111]);
InvokeC(nStreak_813, "forEach", ref _mc3557[439], Fn((V _arrowThis3591, int _argc3584, V e_3590, V _a3587, V _a3588, V _a3589, V[] _rest3585) => {
MC[] _mc3592 = _mc;
return InvokeC(e_3590, "setAttribute", ref _mc3592[438], ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
}
if (Truthy((ride_3552 is var _t3593 && !Truthy(_t3593) ? _t3593 : (GtN(GetC(st_833, "boostT", ref _ic3556[1112]), 0D) ? V.True : V.False)))) {
OpSetC(st_833, "sparkT", 1, dt_3548, ref _ic3556[1113]);
if (LeN(GetC(st_833, "sparkT", ref _ic3556[1114]), 0D)) {
Tup q_3594 = default;
SetC(st_833, "sparkT", ((V)(0.05)), ref _ic3556[1115]);
q_3594 = CallT(scr_834, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic3556[1116])) - 10D))), GetC(st_833, "l", ref _ic3556[1117]), Add(GetC(st_833, "h", ref _ic3556[1118]), ((V)(20D))));
Invoke(ctx_736, "burst", q_3594.Get(0), q_3594.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[183], _ln[183], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__856 = Fn((V _self3595, int _argc3596, V dt_3602, V t_3603, V _a3600, V _a3601, V[] _rest3597) => {
MC[] _mc3611 = _mc;
IC[] _ic3610 = _ic;
V v_3604 = default;
V go_3605 = default;
V sk_3606 = default;
double spd_3607 = 0;
double n_3608 = 0;
Tup me0_3609 = default;
if (_self3595.IsNullish) _self3595 = GlobalV;
v_3604 = GetC(st_833, "v", ref _ic3610[1119]);
Call(meter_812, V.Undef, v_3604);
SetC(GetC(hud_766, "style", ref _ic3610[1121]), "opacity", ((V)((SEqS(GetC(st_833, "phase", ref _ic3610[1120]), "ready") ? 0D : 1D))), ref _ic3610[1122]);
if ((SEqS(GetC(st_833, "phase", ref _ic3610[1123]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3610[1124]), "ramp"))) {
InvokeC(ctx_736, "timer", ref _mc3611[440], ((V)(JsStrBuf.Begin().N(Max(0D, (System.Math.Ceiling(((LEN_47 - ToNum(GetC(st_833, "s", ref _ic3610[1125]))) / 144D)) * 10D))).S(" m").End())));
} else {
if ((SEqS(GetC(st_833, "phase", ref _ic3610[1126]), "ready") || SEqS(GetC(st_833, "phase", ref _ic3610[1127]), "pool"))) {
InvokeC(ctx_736, "timer", ref _mc3611[441], ((V)("")));
}
}
if (SEqS(GetC(st_833, "phase", ref _ic3610[1128]), "pool")) {
return default;
}
go_3605 = (((SEqS(GetC(st_833, "phase", ref _ic3610[1129]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3610[1130]), "ramp")) || SEqS(GetC(st_833, "phase", ref _ic3610[1131]), "fly")) ? V.True : V.False);
sk_3606 = (Truthy(go_3605) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3604) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3607 = (((ToNum(v_3604) * KV_40) * ToNum(GetC(st_833, "z", ref _ic3610[1132]))) * 1.7);
n_3608 = Round((6D + (12D * ToNum(sk_3606))));
me0_3609 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic3610[1133]), GetC(st_833, "l", ref _ic3610[1134]), Add(GetC(st_833, "h", ref _ic3610[1135]), ((V)(30D))));
InvokeC(lines_815, "forEach", ref _mc3611[449], Fn((V _arrowThis3620, int _argc3612, V q_3618, V i_3619, V _a3616, V _a3617, V[] _rest3613) => {
MC[] _mc3624 = _mc;
IC[] _ic3623 = _ic;
V on_3621 = default;
double len_3622 = 0;
on_3621 = ((LtN(i_3619, n_3608) && GtN(sk_3606, 0D)) ? V.True : V.False);
OpSetC(q_3618, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3607) * ToNum(dt_3602)) * ToNum(GetC(q_3618, "n", ref _ic3623[1136]))))), ref _ic3623[1137]);
OpSetC(q_3618, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3607) * ToNum(dt_3602)) * ToNum(GetC(q_3618, "n", ref _ic3623[1138]))))), ref _ic3623[1139]);
if ((((LtN(GetC(q_3618, "x", ref _ic3623[1140]), (-120D)) || LtN(GetC(q_3618, "y", ref _ic3623[1141]), (-120D))) || Gt(GetC(q_3618, "x", ref _ic3623[1142]), Add(W_739, ((V)(200D))))) || Gt(GetC(q_3618, "y", ref _ic3623[1143]), Add(H_740, ((V)(200D)))))) {
if (Truthy(GetC(q_3618, "near", ref _ic3623[1144]))) {
SetC(q_3618, "x", Add(Add(me0_3609.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3623[1145]), "random", ref _mc3624[442])) * 160D)))), ref _ic3623[1146]);
SetC(q_3618, "y", ((V)(((ToNum(me0_3609.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3623[1147]), "random", ref _mc3624[443])) * 80D)))), ref _ic3623[1148]);
} else {
SetC(q_3618, "x", ((V)((ToNum(W_739) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3623[1149]), "random", ref _mc3624[444])) * 0.9))))), ref _ic3623[1150]);
SetC(q_3618, "y", ((V)((ToNum(H_740) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3623[1151]), "random", ref _mc3624[445])) * 1.05))))), ref _ic3623[1152]);
if (((Lt(GetC(q_3618, "x", ref _ic3623[1153]), W_739) && Lt(GetC(q_3618, "y", ref _ic3623[1154]), H_740)) && LtN(InvokeC(GV("Math", ref _ic3623[1155]), "random", ref _mc3624[446]), 0.6))) {
SetC(q_3618, "x", Add(W_739, ((V)(20D))), ref _ic3623[1156]);
}
}
}
len_3622 = ((24D + (120D * ToNum(sk_3606))) * ToNum(GetC(q_3618, "n", ref _ic3623[1157])));
InvokeC(GetC(q_3618, "e", ref _ic3623[1160]), "setAttribute", ref _mc3624[447], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3618, "x", ref _ic3623[1158]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3618, "y", ref _ic3623[1159]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3622))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3622))))).End())));
InvokeC(GetC(q_3618, "e", ref _ic3623[1162]), "setAttribute", ref _mc3624[448], ((V)("opacity")), (Truthy(on_3621) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3618, "near", ref _ic3623[1161])) ? 0.85 : 0.6) * ToNum(sk_3606))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3625 = default;
V NOTUBE_3626 = default;
mk0_3625 = GetC(ctx_736, "creature", ref _ic3627[1163]);
NOTUBE_3626 = Fn((V _arrowThis3635, int _argc3628, V I_3634, V _a3631, V _a3632, V _a3633, V[] _rest3629) => {
IC[] _ic3642 = _ic;
V D_3636 = default;
V SMf_3637 = default;
double RT_3638 = 0;
V kx_3639 = default;
double pawY_3640 = 0;
V last_3641 = default;
D_3636 = (I_3634 is var _t3643 && !Truthy(_t3643) ? _t3643 : GetC(I_3634, "D", ref _ic3642[1164]));
if (Truthy((((!(Truthy(D_3636)) || !(Truthy(GetC(D_3636, "arms", ref _ic3642[1165])))) ? V.True : V.False) is var _t3644 && Truthy(_t3644) ? _t3644 : GetC(D_3636, "wing", ref _ic3642[1166])))) {
return V.Null;
}
SMf_3637 = Fn((V _arrowThis3652, int _argc3645, V x_3651, V _a3648, V _a3649, V _a3650, V[] _rest3646) => {
x_3651 = ((V)(Max(0D, Min(1D, ToNum(x_3651)))));
return ((V)(((ToNum(x_3651) * ToNum(x_3651)) * (3D - (2D * ToNum(x_3651))))));
return default;
}, 1, "", true);
RT_3638 = 7.2;
kx_3639 = (Truthy(GetC(I_3634, "mapHand", ref _ic3642[1170])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3636, "arms", ref _ic3642[1167]), 0), "e", ref _ic3642[1168]), 0)))) / 18D)))) : (GetC(I_3634, "hkx", ref _ic3642[1169]) is var _t3653 && Truthy(_t3653) ? _t3653 : ((V)(1D))));
pawY_3640 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3636, "arms", ref _ic3642[1171]), 0), "e", ref _ic3642[1172]), 1), GetI(GetC(GetI(GetC(D_3636, "arms", ref _ic3642[1173]), 1), "e", ref _ic3642[1174]), 1))) / 2D);
last_3641 = NewObj(0).V;
return Fn((V _arrowThis3661, int _argc3654, V p_3660, V _a3657, V _a3658, V _a3659, V[] _rest3655) => {
MC[] _mc3674 = _mc;
IC[] _ic3663 = _ic;
V LP_3662 = default;
if (Truthy((GetC(I_3634, "E", ref _ic3663[1175]) is var _t3664 && !Truthy(_t3664) ? _t3664 : GetC(GetC(I_3634, "E", ref _ic3663[1176]), "armT", ref _ic3663[1177])))) {
InvokeC(GetC(GetC(I_3634, "E", ref _ic3663[1182]), "armT", ref _ic3663[1183]), "forEach", ref _mc3674[450], Fn((V _arrowThis3672, int _argc3665, V e_3671, V _a3668, V _a3669, V _a3670, V[] _rest3666) => {
IC[] _ic3673 = _ic;
if (!SEqS(GetC(GetC(e_3671, "style", ref _ic3673[1178]), "display", ref _ic3673[1179]), "none")) {
SetC(GetC(e_3671, "style", ref _ic3673[1180]), "display", ((V)("none")), ref _ic3673[1181]);
}
return default;
}, 1, "", true));
}
p_3660 = Object_assign(NewObj(0).V, (p_3660 is var _t3675 && Truthy(_t3675) ? _t3675 : NewObj(0).V));
LP_3662 = (GetC(I_3634, "lastP", ref _ic3663[1184]) is var _t3676 && Truthy(_t3676) ? _t3676 : NewObj(0).V);
InvokeC(GetC(D_3636, "arms", ref _ic3663[1197]), "forEach", ref _mc3674[452], Fn((V _arrowThis3684, int _argc3677, V a_3683, V _a3680, V _a3681, V _a3682, V[] _rest3678) => {
MC[] _mc3715 = _mc;
IC[] _ic3705 = _ic;
V Lf_3685 = default;
V kA_3686 = default;
V kX_3687 = default;
V kY_3688 = default;
double av_3689 = 0;
double wr_3690 = 0;
double ang_3691 = 0;
double cs_3692 = 0;
double sn_3693 = 0;
V px_3694 = default;
V py_3695 = default;
double vx_3696 = 0;
double vy_3697 = 0;
double cx_3698 = 0;
V cy_3699 = default;
double sx_3700 = 0;
V sy_3701 = default;
double dx_3702 = 0;
double dy_3703 = 0;
double L_3704 = 0;
Lf_3685 = (LtN(GetC(a_3683, "side", ref _ic3705[1185]), 0D) ? V.True : V.False);
kA_3686 = ((V)((Truthy(Lf_3685) ? "armL" : "armR")));
kX_3687 = ((V)((Truthy(Lf_3685) ? "hLx" : "hRx")));
kY_3688 = ((V)((Truthy(Lf_3685) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3660, kX_3687) is var _t3706 && Truthy(_t3706) ? _t3706 : GetK(p_3660, kY_3688)))) {
return default;
}
av_3689 = (ToNum(Add((GetK(p_3660, kA_3686) is var _t3707 && Truthy(_t3707) ? _t3707 : ((V)(0D))), (GetK(LP_3662, kA_3686) is var _t3708 && Truthy(_t3708) ? _t3708 : ((V)(0D))))) - ToNum((GetK(last_3641, kA_3686) is var _t3709 && Truthy(_t3709) ? _t3709 : ((V)(0D)))));
wr_3690 = H3710((System.Math.Abs(av_3689) / 45D));
ang_3691 = ((((Truthy(Lf_3685) ? av_3689 : (-av_3689)) + (((Truthy(Lf_3685) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3683, "e", ref _ic3705[1186]), 4))) * wr_3690)) * System.Math.PI) / 180D);
cs_3692 = FdLibm.Cos(ang_3691);
sn_3693 = FdLibm.Sin(ang_3691);
px_3694 = GetI(GetC(a_3683, "pivot", ref _ic3705[1187]), 0);
py_3695 = GetI(GetC(a_3683, "pivot", ref _ic3705[1188]), 1);
vx_3696 = (ToNum(GetI(GetC(a_3683, "e", ref _ic3705[1189]), 0)) - ToNum(px_3694));
vy_3697 = (ToNum(GetI(GetC(a_3683, "e", ref _ic3705[1190]), 1)) - ToNum(py_3695));
cx_3698 = (((ToNum(Add(px_3694, ((V)((vx_3696 * cs_3692))))) - (vy_3697 * sn_3693)) + (ToNum((GetC(I_3634, "ed", ref _ic3705[1191]) is var _t3711 && Truthy(_t3711) ? _t3711 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3634, "mapHand", ref _ic3705[1193])) ? ((ToNum(GetC(a_3683, "side", ref _ic3705[1192])) * 7D) * wr_3690) : 0D));
cy_3699 = Add(Add(py_3695, ((V)((vx_3696 * sn_3693)))), ((V)((vy_3697 * cs_3692))));
sx_3700 = (ToNum(px_3694) - (ToNum(GetC(a_3683, "side", ref _ic3705[1194])) * 1.2));
sy_3701 = Add(py_3695, ((V)(1.5)));
dx_3702 = (cx_3698 - sx_3700);
dy_3703 = (ToNum(cy_3699) - ToNum(sy_3701));
L_3704 = Hypot(dx_3702, dy_3703);
if ((L_3704 > RT_3638)) {
double f_3712 = 0;
double ox_3713 = 0;
double oy_3714 = 0;
f_3712 = (RT_3638 / L_3704);
ox_3713 = ((sx_3700 + (dx_3702 * f_3712)) - cx_3698);
oy_3714 = (ToNum(Add(sy_3701, ((V)((dy_3703 * f_3712))))) - ToNum(cy_3699));
SetK(p_3660, kX_3687, ((V)((ox_3713 / ToNum(kx_3639)))));
SetK(p_3660, kY_3688, ((V)((Truthy((GetC(I_3634, "mapHand", ref _ic3705[1195]) is var _t3716 && !Truthy(_t3716) ? _t3716 : GetC(I_3634, "toM", ref _ic3705[1196]))) ? (ToNum(GetI(InvokeC(I_3634, "toM", ref _mc3715[451], ((V)(0D)), ((V)((pawY_3640 + oy_3714)))), 1)) - 76D) : oy_3714))));
}
return default;
}, 1, "", true));
last_3641 = Lit(ref _sh[184], _ln[184], (GetC(p_3660, "armL", ref _ic3663[1198]) is var _t3717 && Truthy(_t3717) ? _t3717 : ((V)(0D))), (GetC(p_3660, "armR", ref _ic3663[1199]) is var _t3718 && Truthy(_t3718) ? _t3718 : ((V)(0D))));
return p_3660;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_736, "creature", Fn((V _arrowThis3727, int _argc3719, V k_3725, V o_3726, V _a3723, V _a3724, V[] _rest3720) => {
MC[] _mc3729 = _mc;
IC[] _ic3730 = _ic;
V c_3728 = default;
c_3728 = InvokeC(mk0_3625, "call", ref _mc3729[453], ctx_736, k_3725, o_3726);
if (Truthy(((GetC(c_3728, "I", ref _ic3730[1200]) is var _t3731 && !Truthy(_t3731) ? _t3731 : GetC(GetC(c_3728, "I", ref _ic3730[1201]), "D", ref _ic3730[1202])) is var _t3732 && !Truthy(_t3732) ? _t3732 : GetC(GetC(GetC(c_3728, "I", ref _ic3730[1203]), "D", ref _ic3730[1204]), "wing", ref _ic3730[1205])))) {
V p0_3733 = default;
double ph_3734 = 0;
p0_3733 = InvokeC(GetC(c_3728, "pose", ref _ic3730[1206]), "bind", ref _mc3729[454], c_3728);
ph_3734 = (ToNum(InvokeC(GV("Math", ref _ic3730[1207]), "random", ref _mc3729[455])) * 6D);
SetC(c_3728, "pose", Fn((V _arrowThis3742, int _argc3735, V p_3741, V _a3738, V _a3739, V _a3740, V[] _rest3736) => {
MC[] _mc3746 = _mc;
IC[] _ic3743 = _ic;
if (Truthy((p_3741 is var _t3744 && !Truthy(_t3744) ? _t3744 : ((GtN(GetC(p_3741, "armL", ref _ic3743[1208]), 115D) || GtN(GetC(p_3741, "armR", ref _ic3743[1209]), 115D)) ? V.True : V.False)))) {
double f_3745 = 0;
f_3745 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3743[1210]), "now", ref _mc3746[456])) / 1000D) * 26D) + ph_3734))));
p_3741 = Object_assign(NewObj(0).V, p_3741);
if (GtN(GetC(p_3741, "armL", ref _ic3743[1211]), 115D)) {
SetC(p_3741, "armL", ((V)(f_3745)), ref _ic3743[1212]);
}
if (GtN(GetC(p_3741, "armR", ref _ic3743[1213]), 115D)) {
SetC(p_3741, "armR", ((V)(f_3745)), ref _ic3743[1214]);
}
}
return Call(p0_3733, V.Undef, p_3741);
return default;
}, 1, "", true), ref _ic3730[1215]);
} else {
V NT_3747 = default;
NT_3747 = (Truthy(GetC(c_3728, "I", ref _ic3730[1217])) ? Call(NOTUBE_3626, V.Undef, GetC(c_3728, "I", ref _ic3730[1216])) : V.Null);
if (Truthy(NT_3747)) {
V p0_3748 = default;
p0_3748 = InvokeC(GetC(c_3728, "pose", ref _ic3730[1218]), "bind", ref _mc3729[457], c_3728);
SetC(c_3728, "pose", Fn((V _arrowThis3756, int _argc3749, V p_3755, V _a3752, V _a3753, V _a3754, V[] _rest3750) => {
return Call(p0_3748, V.Undef, Call(NT_3747, V.Undef, p_3755));
}, 1, "", true), ref _ic3730[1219]);
if (Truthy((GetC(GetC(c_3728, "I", ref _ic3730[1220]), "E", ref _ic3730[1221]) is var _t3757 && !Truthy(_t3757) ? _t3757 : GetC(GetC(GetC(c_3728, "I", ref _ic3730[1222]), "E", ref _ic3730[1223]), "armT", ref _ic3730[1224])))) {
InvokeC(GetC(GetC(GetC(c_3728, "I", ref _ic3730[1227]), "E", ref _ic3730[1228]), "armT", ref _ic3730[1229]), "forEach", ref _mc3729[458], Fn((V _arrowThis3765, int _argc3758, V e_3764, V _a3761, V _a3762, V _a3763, V[] _rest3759) => {
IC[] _ic3766 = _ic;
return SetC(GetC(e_3764, "style", ref _ic3766[1225]), "display", ((V)("none")), ref _ic3766[1226]);
}, 1, "", true));
}
}
}
return c_3728;
return default;
}, 2, "", true), ref _ic3627[1230]);
}
{ V _t3767 = ctx_736;
if (_t3767.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3767));
{ V _t3768 = Get(_t3767, "bg");
bg_737 = _t3768; }
{ V _t3769 = Get(_t3767, "fg");
fg_738 = _t3769; }
{ V _t3770 = Get(_t3767, "W");
W_739 = _t3770; }
{ V _t3771 = Get(_t3767, "H");
H_740 = _t3771; } }
Call(css_87, V.Undef);
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3627[1231]), "_opt", ref _ic3627[1232]) is var _t3772 && Truthy(_t3772) ? _t3772 : ((V)("orange")));
slideBg_742 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[185], _ln[185], ((V)((-20D))), ((V)((-20D))), Add(W_739, ((V)(40D))), Add(H_740, ((V)(40D))), ((V)("#84c35b"))), bg_737);
wL_743 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_737);
gMow_744 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawn_745 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawnFar_746 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_737), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3627[1233]);
{
JsStrBuf m_3773 = null;
m_3773 = JsStrBuf.Local("");
{
double s_3774 = 0;
s_3774 = (-3000D);
while (true) {
if (!((s_3774 < (LEN_47 + 3000D)))) break;
m_3773.V(Call(quad_33, V.Undef, ((V)(s_3774)), ((V)((s_3774 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3774 = (s_3774 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)(m_3773.Str)), ((V)("#8ec866"))), gMow_744);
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
meSh_767 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[191], _ln[191], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3627[1234])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3627[1235])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_754);
stands_768 = Arr();
riderD_769 = ((V)(0D));
chunks_773 = New(GV("Map", ref _ic3627[1236]));
Lp_774 = Fn((V _arrowThis3782, int _argc3776, V px_1004, V _a3779, V _a3780, V _a3781, V[] _rest3777) => {
return ((V)((ToNum(px_1004) / 52D)));
}, 1, "", true);
post_775 = Fn((V _arrowThis3795, int _argc3783, V L_3789, V s_3790, V l_3791, V h0_3792, V[] _rest3784) => {
IC[] _ic3796 = _ic;
V h1_3793 = default;
V w_3794 = default;
h1_3793 = (_argc3783 > 4 ? _rest3784[0] : V.Undef);
w_3794 = (_argc3783 > 5 ? _rest3784[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3790, l_3791, h0_3792))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3790, l_3791, h1_3793))).S("\" stroke=\"").V(GetC(L_3789, "postD", ref _ic3796[1237])).S("\" stroke-width=\"").V(Add((w_3794 is var _t3797 && Truthy(_t3797) ? _t3797 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3790, l_3791, h0_3792))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3790, l_3791, h1_3793))).S("\" stroke=\"").V(GetC(L_3789, "post", ref _ic3796[1238])).S("\" stroke-width=\"").V((w_3794 is var _t3798 && Truthy(_t3798) ? _t3798 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_776 = Fn((V _arrowThis3807, int _argc3799, V a_3805, V b_3806, V _a3803, V _a3804, V[] _rest3800) => {
MC[] _mc3811 = _mc;
V o_3808 = default;
V s_3809 = default;
o_3808 = Arr();
s_3809 = a_3805;
while (Lt(s_3809, b_3806)) {
double e_3810 = 0;
e_3810 = Min(ToNum(b_3806), ToNum(((LtN(s_3809, (DS1_61 + 20D)) || GtN(s_3809, (RS_48 - 20D))) ? Add(s_3809, ((V)(24D))) : b_3806)));
PushC(o_3808, ref _mc3811[459], Arr(s_3809, ((V)(e_3810))));
s_3809 = ((V)(e_3810));
}
return o_3808;
return default;
}, 2, "", true);
qh_777 = Fn((V _arrowThis3823, int _argc3812, V a_3818, V b_3819, V l0_3820, V l1_3821, V[] _rest3813) => {
MC[] _mc3836 = _mc;
V dh_3822 = default;
dh_3822 = (_argc3812 > 4 ? _rest3813[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3818, b_3819), "map", ref _mc3836[460], Fn((V _arrowThis3835, int _argc3824, V _a3826, V _a3827, V _a3828, V _a3829, V[] _rest3825) => {
V x_3832 = default;
V y_3834 = default;
{ V _t3830 = ListOf(_a3826);
{ V _t3831 = GetIdx(_t3830, 0D);
x_3832 = _t3831; }
{ V _t3833 = GetIdx(_t3830, 1D);
y_3834 = _t3833; }
}
return Call(quad_33, V.Undef, x_3832, y_3834, l0_3820, l1_3821, Add(Call(HS_62, V.Undef, x_3832), dh_3822), Add(Call(HS_62, V.Undef, y_3834), dh_3822));
}, 1, "", true)), "join", ref _mc3836[461], ((V)("")));
}, 5, "", true);
strip_778 = Fn((V _arrowThis3848, int _argc3837, V a_3843, V b_3844, V l_3845, V h0_3846, V[] _rest3838) => {
MC[] _mc3861 = _mc;
V h1_3847 = default;
h1_3847 = (_argc3837 > 4 ? _rest3838[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3843, b_3844), "map", ref _mc3861[462], Fn((V _arrowThis3860, int _argc3849, V _a3851, V _a3852, V _a3853, V _a3854, V[] _rest3850) => {
V x_3857 = default;
V y_3859 = default;
{ V _t3855 = ListOf(_a3851);
{ V _t3856 = GetIdx(_t3855, 0D);
x_3857 = _t3856; }
{ V _t3858 = GetIdx(_t3855, 1D);
y_3859 = _t3858; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3857, l_3845, Add(Call(HS_62, V.Undef, x_3857), h0_3846)), Call(Wp_29, V.Undef, y_3859, l_3845, Add(Call(HS_62, V.Undef, y_3859), h0_3846)), Call(Wp_29, V.Undef, y_3859, l_3845, Add(Call(HS_62, V.Undef, y_3859), h1_3847)), Call(Wp_29, V.Undef, x_3857, l_3845, Add(Call(HS_62, V.Undef, x_3857), h1_3847))));
}, 1, "", true)), "join", ref _mc3861[463], ((V)("")));
}, 5, "", true);
edge2_779 = Fn((V _arrowThis3872, int _argc3862, V a_3868, V b_3869, V l_3870, V dh_3871, V[] _rest3863) => {
MC[] _mc3885 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3868, l_3870, Add(Call(HS_62, V.Undef, a_3868), dh_3871)))).V(InvokeC(InvokeC(Call(spans_776, V.Undef, a_3868, b_3869), "map", ref _mc3885[464], Fn((V _arrowThis3884, int _argc3873, V _a3875, V _a3876, V _a3877, V _a3878, V[] _rest3874) => {
V x_3881 = default;
V y_3883 = default;
{ V _t3879 = ListOf(_a3875);
{ V _t3880 = GetIdx(_t3879, 0D);
x_3881 = _t3880; }
{ V _t3882 = GetIdx(_t3879, 1D);
y_3883 = _t3882; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3883, l_3870, Add(Call(HS_62, V.Undef, y_3883), dh_3871)))).End()));
}, 1, "", true)), "join", ref _mc3885[465], ((V)("")))).End()));
}, 4, "", true);
SHL_781 = new Tup(((V)((-3.05))), ((V)((-1.05))));
shadow_782 = Fn((V _arrowThis3894, int _argc3886, V a_3892, V b_3893, V _a3890, V _a3891, V[] _rest3887) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3892, b_3893, ((V)((ToNum(SHL_781.Get(0)) - 0.12))), Add(SHL_781.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3892, b_3893, SHL_781.Get(0), SHL_781.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_783 = Fn((V _arrowThis3903, int _argc3895, V a_3901, V b_3902, V _a3899, V _a3900, V[] _rest3896) => {
IC[] _ic3905 = _ic;
V L_3904 = default;
L_3904 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3901, b_3902, ((V)(1D)), ((V)(0D)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3904, "face", ref _ic3905[1239])).S("\"/><path d=\"").V(Call(qh_777, V.Undef, a_3901, b_3902, ((V)(1D)), ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3904, "top", ref _ic3905[1240])).S("\" stroke=\"").V(GetC(L_3904, "side", ref _ic3905[1241])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3904, "ol", ref _ic3905[1244])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3901, b_3902, ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3904, "ol", ref _ic3905[1242])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3901, b_3902, ((V)(1D)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3904, "rim", ref _ic3905[1243])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_784 = Fn((V _arrowThis3914, int _argc3906, V a_3912, V b_3913, V _a3910, V _a3911, V[] _rest3907) => {
IC[] _ic3916 = _ic;
V L_3915 = default;
L_3915 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3912, b_3913, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3915, "side", ref _ic3916[1245])).S("\"/><path d=\"").V(Call(strip_778, V.Undef, a_3912, b_3913, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3915, "under", ref _ic3916[1246]) is var _t3917 && Truthy(_t3917) ? _t3917 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3915, "under", ref _ic3916[1247])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_777, V.Undef, a_3912, b_3913, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3915, "top", ref _ic3916[1248])).S("\" stroke=\"").V(GetC(L_3915, "side", ref _ic3916[1249])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3915, "ol", ref _ic3916[1252])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3912, b_3913, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_779, V.Undef, a_3912, b_3913, ((V)((-1.12))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3915, "ol", ref _ic3916[1250])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3912, b_3913, ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3915, "rim", ref _ic3916[1251])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_786 = Fn((V _arrowThis3927, int _argc3918, V par_3924, V el_3925, V i_3926, V _a3923, V[] _rest3919) => {
MC[] _mc3932 = _mc;
IC[] _ic3929 = _ic;
V @ref_3928 = default;
SetC(el_3925, "_i", i_3926, ref _ic3929[1253]);
@ref_3928 = V.Null;
{
V c_3930 = default;
c_3930 = GetC(par_3924, "firstChild", ref _ic3929[1254]);
while (true) {
if (!(Truthy(c_3930))) break;
if (Gt(GetC(c_3930, "_i", ref _ic3929[1255]), i_3926)) {
@ref_3928 = c_3930;
break;
}
c_3930 = GetC(c_3930, "nextSibling", ref _ic3929[1256]);
}
}
InvokeC(par_3924, "insertBefore", ref _mc3932[466], el_3925, @ref_3928);
return el_3925;
return default;
}, 3, "", true);
cloud_787 = Fn((V _arrowThis3941, int _argc3933, V k_3939, V @base_3940, V _a3937, V _a3938, V[] _rest3934) => {
MC[] _mc3956 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3939)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3940).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3956[467], Fn((V _arrowThis3955, int _argc3942, V _a3944, V _a3945, V _a3946, V _a3947, V[] _rest3943) => {
V x_3950 = default;
V y_3952 = default;
V r_3954 = default;
{ V _t3948 = ListOf(_a3944);
{ V _t3949 = GetIdx(_t3948, 0D);
x_3950 = _t3949; }
{ V _t3951 = GetIdx(_t3948, 1D);
y_3952 = _t3951; }
{ V _t3953 = GetIdx(_t3948, 2D);
r_3954 = _t3953; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3950).S("\" cy=\"").V(y_3952).S("\" r=\"").V(r_3954).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3956[468], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_792 = Arr();
nextI_793 = 0D;
alive_794 = Arr();
sp_799 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[192], _ln[192], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_740) - 58D)).S(")").End()))), hud_766);
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[193], _ln[193], ((V)("translate(0 0)"))), sp_799), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3627[1257]);
ARC_800 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_801 = (System.Math.PI * 36D);
arc_802 = Fn((V _arrowThis3966, int _argc3957, V st_3963, V w_3964, V o_3965, V _a3962, V[] _rest3958) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[194], _ln[194], ARC_800, ((V)("none")), st_3963, w_3964, ((V)("round"))), (o_3965 is var _t3967 && Truthy(_t3967) ? _t3967 : NewObj(0).V)), sp_799);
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
SetC(spTx_806, "textContent", ((V)("0")), ref _ic3627[1258]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[200], _ln[200], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_799), "textContent", ((V)("KM/H")), ref _ic3627[1259]);
tierG_807 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[201], _ln[201], ((V)("translate(0 36)"))), sp_799);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[202], _ln[202], ((V)((-48D))), ((V)((-8D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#6b4426")), ((V)(0.55))), tierG_807);
tierR_808 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[203], _ln[203], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_807);
tierTx_809 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[204], _ln[204], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_807);
spK_810 = (-1D);
spAt_811 = ((V)((-1000000000D)));
nStreak_813 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic3627[1260]), V.Undef, ((V)(9D)))).V, "map", ref _mc3975[469], Fn((V _arrowThis3974, int _argc3968, V _a3970, V _a3971, V _a3972, V _a3973, V[] _rest3969) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[205], _ln[205], ((V)("M0 0H100")), ((V)("#ffffff")), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_765);
}, 0, "", true));
NLINES_814 = 0D;
lines_815 = Arr();
{
double i_3976 = 0;
i_3976 = 0D;
while (true) {
if (!((i_3976 < NLINES_814))) break;
PushC(lines_815, ref _mc3975[473], Lit(ref _sh[207], _ln[207], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[206], _ln[206], ((V)("#ffffff")), ((V)((NumTruthy((i_3976 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_765), ((V)((ToNum(InvokeC(GV("Math", ref _ic3627[1261]), "random", ref _mc3975[470])) * ToNum(W_739)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3627[1262]), "random", ref _mc3975[471])) * ToNum(H_740)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3627[1263]), "random", ref _mc3975[472])) * 0.8)))), ((i_3976 < 6D) ? V.True : V.False)));
i_3976++;
}
}
flash_816 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[208], _ln[208], ((V)((-10D))), ((V)((-10D))), Add(W_739, ((V)(20D))), Add(H_740, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_738);
AU_817 = V.Null;
me_821 = InvokeC(ctx_736, "creature", ref _mc3975[474], GetC(ctx_736, "playerKey", ref _ic3627[1264]), Lit(ref _sh[209], _ln[209], ((V)(58D))));
InvokeC(me_821, "depth", ref _mc3975[475], ((V)(0D)));
C0_822 = Arr(((V)(165D)), ((V)(135D)));
C1_823 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_824 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_825 = Arr(((V)(198D)), ((V)(152D)));
Z0_826 = 0.86;
tNow_827 = ((V)(0D));
friends_828 = V.Null;
pool_829 = V.Null;
dive_830 = V.Null;
WINGED_831 = (!(!(Truthy(((GetC(me_821, "I", ref _ic3627[1265]) is var _t3978 && !Truthy(_t3978) ? _t3978 : GetC(GetC(me_821, "I", ref _ic3627[1266]), "D", ref _ic3627[1267])) is var _t3979 && !Truthy(_t3979) ? _t3979 : GetC(GetC(GetC(me_821, "I", ref _ic3627[1268]), "D", ref _ic3627[1269]), "wing", ref _ic3627[1270]))))) ? V.True : V.False);
HUP_832 = Fn((V _arrowThis3987, int _argc3980, V q_3986, V _a3983, V _a3984, V _a3985, V[] _rest3981) => {
return (Truthy(WINGED_831) ? Lit(ref _sh[210], _ln[210], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3986) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3986) * 26D))))))) : Lit(ref _sh[211], _ln[211], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3986) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3986) * 13D) + 0.6))))))));
}, 1, "", true);
st_833 = Lit(ref _sh[212], _ln[212], ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_826)), ((V)(0D)), ((V)(ST0_57)), GetI(RIDE0_824, 0), GetI(RIDE0_824, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_834 = FnTup((V _arrowThis3997, int _argc3988, V s_3994, V l_3995, V h_3996, V _a3993, V[] _rest3989) => {
IC[] _ic3999 = _ic;
Tup p_3998 = default;
p_3998 = CallT(Wp_29, V.Undef, s_3994, l_3995, h_3996);
return new Tup(Add(GetC(st_833, "tx", ref _ic3999[1271]), ((V)((ToNum(GetC(st_833, "z", ref _ic3999[1272])) * ToNum(p_3998.Get(0)))))), Add(GetC(st_833, "ty", ref _ic3999[1273]), ((V)((ToNum(GetC(st_833, "z", ref _ic3999[1274])) * ToNum(p_3998.Get(1)))))));
return default;
}, 3, "", true);
pad_835 = V.Null;
warm_837 = 0D;
drag_841 = V.Null;
api_842 = NewObj(15).Put("option", Fn((V _self4000, int _argc4001, V id_4007, V _a4004, V _a4005, V _a4006, V[] _rest4002) => {
MC[] _mc4009 = _mc;
if (_self4000.IsNullish) _self4000 = GlobalV;
look_741 = id_4007;
{
foreach (V _k4008 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc4009[476])).V)) {
V i_4010 = default;
i_4010 = _k4008;
Call(dropChunk_789, V.Undef, i_4010);
}
}
Call(buildStatic_791, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self4011, int _argc4012, V _a4014, V _a4015, V _a4016, V _a4017, V[] _rest4013) => {
MC[] _mc4020 = _mc;
IC[] _ic4018 = _ic;
if (_self4011.IsNullish) _self4011 = GlobalV;
look_741 = (GetC(GetC(ctx_736, "G", ref _ic4018[1275]), "_opt", ref _ic4018[1276]) is var _t4019 && Truthy(_t4019) ? _t4019 : look_741);
Call(reset_840, V.Undef);
SetC(st_833, "phase", ((V)("ride")), ref _ic4018[1277]);
SetC(st_833, "t0", tNow_827, ref _ic4018[1278]);
InvokeC(ctx_736, "hint", ref _mc4020[477], ((V)("")));
Call(padOn_836, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc4020[478]);
Call(windOn_818, V.Undef);
Call(GV("setTimeout", ref _ic4018[1281]), V.Undef, Fn((V _arrowThis4037, int _argc4031, V _a4033, V _a4034, V _a4035, V _a4036, V[] _rest4032) => {
MC[] _mc4039 = _mc;
IC[] _ic4038 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic4038[1280]), "ride") ? V.True : V.False) is var _t4040 && !Truthy(_t4040) ? _t4040 : InvokeC(ctx_736, "toast", ref _mc4039[480], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_739) / 2D))), ((V)((ToNum(H_740) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self4041, int _argc4042, V p_4048, V _a4045, V _a4046, V _a4047, V[] _rest4043) => {
IC[] _ic4049 = _ic;
if (_self4041.IsNullish) _self4041 = GlobalV;
drag_841 = Lit(ref _sh[213], _ln[213], GetC(p_4048, "x", ref _ic4049[1282]), GetC(p_4048, "y", ref _ic4049[1283]), GetC(st_833, "tgt", ref _ic4049[1284]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self4050, int _argc4051, V p_4057, V _a4054, V _a4055, V _a4056, V[] _rest4052) => {
IC[] _ic4059 = _ic;
double d_4058 = 0;
if (_self4050.IsNullish) _self4050 = GlobalV;
if (!(Truthy(drag_841))) {
return default;
}
d_4058 = ((ToNum(GetC(p_4057, "x", ref _ic4059[1285])) - ToNum(GetC(drag_841, "x", ref _ic4059[1286]))) - (ToNum(GetC(p_4057, "y", ref _ic4059[1287])) - ToNum(GetC(drag_841, "y", ref _ic4059[1288]))));
if ((System.Math.Abs(d_4058) > 26D)) {
Call(lane_839, V.Undef, ((V)(((d_4058 > 0D) ? 1D : (-1D)))));
SetC(drag_841, "x", GetC(p_4057, "x", ref _ic4059[1289]), ref _ic4059[1290]);
SetC(drag_841, "y", GetC(p_4057, "y", ref _ic4059[1291]), ref _ic4059[1292]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self4060, int _argc4061, V _a4063, V _a4064, V _a4065, V _a4066, V[] _rest4062) => {
if (_self4060.IsNullish) _self4060 = GlobalV;
drag_841 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self4067, int _argc4068, V k_4074, V dn_4075, V _a4072, V _a4073, V[] _rest4069) => {
double d_4076 = 0;
if (_self4067.IsNullish) _self4067 = GlobalV;
d_4076 = ((((SEqS(k_4074, "ArrowUp") || SEqS(k_4074, "ArrowRight")) || SEqS(k_4074, "w")) || SEqS(k_4074, "d")) ? 1D : ((((SEqS(k_4074, "ArrowDown") || SEqS(k_4074, "ArrowLeft")) || SEqS(k_4074, "s")) || SEqS(k_4074, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_4076))) {
return default;
}
if (Truthy(dn_4075)) {
Call(lane_839, V.Undef, ((V)(d_4076)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis4083, int _argc4077, V _a4079, V _a4080, V _a4081, V _a4082, V[] _rest4078) => {
MC[] _mc4085 = _mc;
IC[] _ic4084 = _ic;
return Lit(ref _sh[214], _ln[214], GetC(st_833, "phase", ref _ic4084[1293]), ((V)(Round(ToNum(GetC(st_833, "s", ref _ic4084[1294]))))), ((V)(ToNum(InvokeC(GetC(st_833, "l", ref _ic4084[1295]), "toFixed", ref _mc4085[481], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_833, "v", ref _ic4084[1296]), "toFixed", ref _mc4085[482], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_833, "h", ref _ic4084[1297]))))), ((V)(Round(ToNum(GetC(st_833, "top", ref _ic4084[1298]))))), GetC(st_833, "boosts", ref _ic4084[1299]), GetC(st_833, "bonks", ref _ic4084[1300]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_827) - ToNum(GetC(st_833, "t0", ref _ic4084[1301]))) / 1000D))), "toFixed", ref _mc4085[483], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_833, "k", ref _ic4084[1302]), "toFixed", ref _mc4085[484], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_833, "lipV", ref _ic4084[1303]))))), ((V)(ToNum(InvokeC(GetC(st_833, "z", ref _ic4084[1304]), "toFixed", ref _mc4085[485], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self4086, int _argc4087, V k_4093, V _a4090, V _a4091, V _a4092, V[] _rest4088) => {
IC[] _ic4094 = _ic;
if (_self4086.IsNullish) _self4086 = GlobalV;
SetC(st_833, "bot", k_4093, ref _ic4094[1305]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self4095, int _argc4096, V v_4102, V _a4099, V _a4100, V _a4101, V[] _rest4097) => {
IC[] _ic4103 = _ic;
if (_self4095.IsNullish) _self4095 = GlobalV;
SetC(st_833, "v", v_4102, ref _ic4103[1306]);
SetC(st_833, "top", ((V)(Max(ToNum(GetC(st_833, "top", ref _ic4103[1307])), ToNum(v_4102)))), ref _ic4103[1308]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis4110, int _argc4104, V _a4106, V _a4107, V _a4108, V _a4109, V[] _rest4105) => {
MC[] _mc4121 = _mc;
return InvokeC(items_792, "map", ref _mc4121[487], FnTup((V _arrowThis4118, int _argc4111, V q_4117, V _a4114, V _a4115, V _a4116, V[] _rest4112) => {
MC[] _mc4120 = _mc;
IC[] _ic4119 = _ic;
return new Tup(GetC(q_4117, "t", ref _ic4119[1309]), ((V)(Round(ToNum(GetC(q_4117, "s", ref _ic4119[1310]))))), ((V)(ToNum(InvokeC(GetC(q_4117, "l", ref _ic4119[1311]), "toFixed", ref _mc4120[486], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis4128, int _argc4122, V _a4124, V _a4125, V _a4126, V _a4127, V[] _rest4123) => {
return look_741;
}, 0, "_look", true)).Put("_ff", Fn((V _self4129, int _argc4130, V sec_4136, V _a4133, V _a4134, V _a4135, V[] _rest4131) => {
MC[] _mc4142 = _mc;
IC[] _ic4139 = _ic;
double n_4137 = 0;
double tr_4138 = 0;
if (_self4129.IsNullish) _self4129 = GlobalV;
n_4137 = Round((ToNum(sec_4136) * 60D));
tr_4138 = (ToNum(tNow_827) - ToNum(GetC(st_833, "off", ref _ic4139[1312])));
{
double i_4140 = 0;
i_4140 = 0D;
while (true) {
if (!((i_4140 < n_4137))) break;
OpSetC(st_833, "off", 0, ((V)((1000D / 60D))), ref _ic4139[1313]);
InvokeC(api_842, "update", ref _mc4142[488], ((V)((1D / 60D))), ((V)(tr_4138)));
i_4140++;
}
}
return InvokeC(api_842, "_state", ref _mc4142[489]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4143, int _argc4144, V s_4150, V _a4147, V _a4148, V _a4149, V[] _rest4145) => {
MC[] _mc4151 = _mc;
if (_self4143.IsNullish) _self4143 = GlobalV;
InvokeC(me_821, "play", ref _mc4151[490], ((V)((GeN(s_4150, 2D) ? "happy" : "idle"))));
if (Truthy(friends_828)) {
InvokeC(friends_828, "forEach", ref _mc4151[492], Fn((V _arrowThis4159, int _argc4152, V f_4158, V _a4155, V _a4156, V _a4157, V[] _rest4153) => {
MC[] _mc4161 = _mc;
IC[] _ic4160 = _ic;
return InvokeC(GetC(f_4158, "c", ref _ic4160[1314]), "play", ref _mc4161[491], ((V)((GeN(s_4150, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4162, int _argc4163, V _a4165, V _a4166, V _a4167, V _a4168, V[] _rest4164) => {
if (_self4162.IsNullish) _self4162 = GlobalV;
Call(windOff_820, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4169, int _argc4170, V dt_4176, V t_4177, V _a4174, V _a4175, V[] _rest4171) => {
MC[] _mc4192 = _mc;
IC[] _ic4181 = _ic;
V L_4178 = default;
V E_4179 = default;
V fast_4180 = default;
if (_self4169.IsNullish) _self4169 = GlobalV;
t_4177 = Add(t_4177, GetC(st_833, "off", ref _ic4181[1315]));
tNow_827 = t_4177;
L_4178 = GetK(LOOK_66, look_741);
E_4179 = Lit(ref _sh[215], _ln[215], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_833, "phase", ref _ic4181[1316]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4181[1317]), "ramp"))) {
double w_4182 = 0;
double nn_4183 = 0;
double hh_4184 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic4181[1318])) / LEN_47))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_833, "bot", ref _ic4181[1319]))) {
Call(botSteer_843, V.Undef, t_4177);
}
if (Truthy(GetC(st_833, "key", ref _ic4181[1320]))) {
SetC(st_833, "tgt", Call(cl_18, V.Undef, Add(GetC(st_833, "tgt", ref _ic4181[1321]), ((V)(((ToNum(GetC(st_833, "key", ref _ic4181[1322])) * 2.4) * ToNum(dt_4176))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4181[1323]);
}
w_4182 = ((GtN(GetC(st_833, "stun", ref _ic4181[1324]), 0D) ? 9D : 17D) * ToNum(GetC(L_4178, "steer", ref _ic4181[1325])));
nn_4183 = Max(1D, System.Math.Ceiling((ToNum(dt_4176) / 0.008)));
hh_4184 = (ToNum(dt_4176) / nn_4183);
{
double i_4185 = 0;
i_4185 = 0D;
while (true) {
if (!((i_4185 < nn_4183))) break;
SetC(st_833, "lv", Add((GetC(st_833, "lv", ref _ic4181[1326]) is var _t4187 && Truthy(_t4187) ? _t4187 : ((V)(0D))), ((V)(((((w_4182 * w_4182) * (ToNum(GetC(st_833, "tgt", ref _ic4181[1327])) - ToNum(GetC(st_833, "l", ref _ic4181[1328])))) - ((2D * w_4182) * ToNum((GetC(st_833, "lv", ref _ic4181[1329]) is var _t4188 && Truthy(_t4188) ? _t4188 : ((V)(0D)))))) * hh_4184)))), ref _ic4181[1330]);
OpSetC(st_833, "l", 0, ((V)((ToNum(GetC(st_833, "lv", ref _ic4181[1331])) * hh_4184))), ref _ic4181[1332]);
i_4185++;
}
}
SetC(st_833, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "lv", ref _ic4181[1333])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4181[1334]);
if (LtN(GetC(st_833, "s", ref _ic4181[1335]), SD0_56)) {
SetC(st_833, "v", ((V)(Min(14D, ToNum(Add(GetC(st_833, "v", ref _ic4181[1336]), ((V)((30D * ToNum(dt_4176))))))))), ref _ic4181[1337]);
} else {
if ((LtN(GetC(st_833, "v", ref _ic4181[1338]), (VB_38 + 8D)) && LtN(GetC(st_833, "s", ref _ic4181[1339]), 1000D))) {
SetC(st_833, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_833, "v", ref _ic4181[1340]), ((V)((34D * ToNum(dt_4176))))))))), ref _ic4181[1341]);
} else {
SetC(st_833, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_833, "v", ref _ic4181[1342]))))), ref _ic4181[1343]);
}
}
if (GtN(GetC(st_833, "mud", ref _ic4181[1344]), 0D)) {
SetC(st_833, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_833, "v", ref _ic4181[1345])) - (24D * ToNum(dt_4176)))))), ref _ic4181[1346]);
OpSetC(st_833, "mud", 1, dt_4176, ref _ic4181[1347]);
}
SetC(st_833, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_833, "v", ref _ic4181[1348]))))), ref _ic4181[1349]);
SetC(st_833, "top", ((V)(Max(ToNum(GetC(st_833, "top", ref _ic4181[1350])), ToNum(GetC(st_833, "v", ref _ic4181[1351]))))), ref _ic4181[1352]);
SetC(st_833, "ps", GetC(st_833, "s", ref _ic4181[1353]), ref _ic4181[1354]);
OpSetC(st_833, "s", 0, ((V)(((ToNum(Add(GetC(st_833, "v", ref _ic4181[1355]), ((V)((GtN((GetC(st_833, "nitro", ref _ic4181[1358]) is var _t4190 && Truthy(_t4190) ? _t4190 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_833, "nk", ref _ic4181[1356]) is var _t4189 && Truthy(_t4189) ? _t4189 : ((V)(1D))))) * Pow(ToNum(GetC(st_833, "nitro", ref _ic4181[1357])), 1.5)) : 0D))))) * KV_40) * ToNum(dt_4176)))), ref _ic4181[1359]);
SetC(st_833, "stun", ((V)(Max(0D, (ToNum(GetC(st_833, "stun", ref _ic4181[1360])) - ToNum(dt_4176))))), ref _ic4181[1361]);
SetC(st_833, "boostT", ((V)(Max(0D, (ToNum(GetC(st_833, "boostT", ref _ic4181[1362])) - ToNum(dt_4176))))), ref _ic4181[1363]);
SetC(st_833, "nitro", ((V)(Max(0D, (ToNum((GetC(st_833, "nitro", ref _ic4181[1364]) is var _t4191 && Truthy(_t4191) ? _t4191 : ((V)(0D)))) - ToNum(dt_4176))))), ref _ic4181[1365]);
SetC(st_833, "punch", ((V)(Max(0D, (ToNum(GetC(st_833, "punch", ref _ic4181[1366])) - (ToNum(dt_4176) * 2.5))))), ref _ic4181[1367]);
if ((SEqS(GetC(st_833, "phase", ref _ic4181[1368]), "ride") && (GtN(GetC(st_833, "ha", ref _ic4181[1369]), 0D) || GtN(GetC(st_833, "vh", ref _ic4181[1370]), 0D)))) {
OpSetC(st_833, "vh", 1, ((V)((GA_52 * ToNum(dt_4176)))), ref _ic4181[1371]);
OpSetC(st_833, "ha", 0, ((V)((ToNum(GetC(st_833, "vh", ref _ic4181[1372])) * ToNum(dt_4176)))), ref _ic4181[1373]);
if (LeN(GetC(st_833, "ha", ref _ic4181[1374]), 0D)) {
SetC(st_833, "ha", ((V)(0D)), ref _ic4181[1375]);
SetC(st_833, "vh", ((V)(0D)), ref _ic4181[1376]);
OpSetC(st_833, "v", 0, ((V)(2D)), ref _ic4181[1377]);
InvokeSpread(ctx_736, "burst", new ArrBuilder().Spread(Call(scr_834, V.Undef, GetC(st_833, "s", ref _ic4181[1378]), GetC(st_833, "l", ref _ic4181[1379]), Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic4181[1380])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[216], _ln[216], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4192[493]);
}
}
if ((GeN(GetC(st_833, "s", ref _ic4181[1381]), RS_48) && SEqS(GetC(st_833, "phase", ref _ic4181[1382]), "ride"))) {
Call(padOn_836, V.Undef, ((V)(0D)));
SetC(st_833, "phase", ((V)("ramp")), ref _ic4181[1383]);
SetC(st_833, "ha", ((V)(0D)), ref _ic4181[1384]);
SetC(st_833, "vh", ((V)(0D)), ref _ic4181[1385]);
}
SetC(st_833, "h", Add(Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic4181[1386])), GetC(st_833, "ha", ref _ic4181[1387])), ref _ic4181[1388]);
if ((!(Truthy(GetC(st_833, "toldPool", ref _ic4181[1389]))) && GtN(GetC(st_833, "s", ref _ic4181[1390]), (RS_48 - 2140D)))) {
SetC(st_833, "toldPool", ((V)(1D)), ref _ic4181[1391]);
InvokeC(ctx_736, "toast", ref _mc4192[494], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_739) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_844, V.Undef);
if (GeN(GetC(st_833, "s", ref _ic4181[1392]), LEN_47)) {
Call(launch_845, V.Undef);
}
}
if (SEqS(GetC(st_833, "phase", ref _ic4181[1393]), "fly")) {
Tup p_4193 = default;
OpSetC(st_833, "s", 0, ((V)((ToNum(GetC(st_833, "vs", ref _ic4181[1394])) * ToNum(dt_4176)))), ref _ic4181[1395]);
OpSetC(st_833, "vh", 1, ((V)((GF_53 * ToNum(dt_4176)))), ref _ic4181[1396]);
OpSetC(st_833, "h", 0, ((V)((ToNum(GetC(st_833, "vh", ref _ic4181[1397])) * ToNum(dt_4176)))), ref _ic4181[1398]);
p_4193 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic4181[1399]), GetC(st_833, "l", ref _ic4181[1400]), GetC(st_833, "h", ref _ic4181[1401]));
if (((LtN(p_4193.Get(1), (-90D)) || ((ToNum(t_4177) - ToNum(GetC(st_833, "tf", ref _ic4181[1402]))) > 1300D)) && !(Truthy(GetC(st_833, "tr", ref _ic4181[1403]))))) {
Call(transition_847, V.Undef);
}
}
fast_4180 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "v", ref _ic4181[1404])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if ((!(NumTruthy(warm_837)) && SEqS(GetC(st_833, "phase", ref _ic4181[1405]), "ride"))) {
warm_837 = 1D;
Call(pace_838, V.Undef, ((V)(0D)));
InvokeC(friends_828, "forEach", ref _mc4192[496], Fn((V _arrowThis4201, int _argc4194, V f_4200, V _a4197, V _a4198, V _a4199, V[] _rest4195) => {
MC[] _mc4203 = _mc;
IC[] _ic4202 = _ic;
return InvokeC(GetC(f_4200, "c", ref _ic4202[1406]), "hide", ref _mc4203[495], (true ? V.True : V.False));
}, 1, "", true));
}
if (SEqS(GetC(st_833, "phase", ref _ic4181[1407]), "ready")) {
E_4179 = Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4177) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4177) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4177) / 180D))))));
} else {
if ((SEqS(GetC(st_833, "phase", ref _ic4181[1408]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4181[1409]), "ramp"))) {
V sw_4204 = default;
sw_4204 = (GetC(st_833, "steer", ref _ic4181[1410]) is var _t4205 && Truthy(_t4205) ? _t4205 : ((V)(0D)));
E_4179 = Lit(ref _sh[218], _ln[218], ((V)(1D)), ((V)(((60D + (ToNum(sw_4204) * 25D)) + (ToNum(fast_4180) * 70D)))), ((V)(((60D - (ToNum(sw_4204) * 25D)) + (ToNum(fast_4180) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_833, "v", ref _ic4181[1411])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4180) * 0.5)))), ((V)((ToNum(fast_4180) * 0.35))), ((V)((((-ToNum(sw_4204)) * 13D) + ((FdLibm.Sin((ToNum(t_4177) / 37D)) * ToNum(fast_4180)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_833, "s", ref _ic4181[1412]), SD0_56)) {
Object_assign(E_4179, Lit(ref _sh[219], _ln[219], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4177) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4177) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4177) / 90D)))))));
}
if ((GtN(GetC(st_833, "boostT", ref _ic4181[1413]), 0D) || GtN(GetC(st_833, "ha", ref _ic4181[1414]), 4D))) {
Object_assign(E_4179, Lit(ref _sh[220], _ln[220], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_833, "stun", ref _ic4181[1415]), 0D)) {
double u_4206 = 0;
u_4206 = (ToNum(GetC(st_833, "stun", ref _ic4181[1416])) / 0.6);
Object_assign(E_4179, Lit(ref _sh[221], _ln[221], ((V)(((FdLibm.Sin((ToNum(t_4177) / 40D)) * 12D) * u_4206))), ((V)((0.1 * u_4206))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_833, "mud", ref _ic4181[1417]), 0D)) {
Object_assign(E_4179, Lit(ref _sh[222], _ln[222], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_833, "phase", ref _ic4181[1418]), "fly")) {
double q_4207 = 0;
q_4207 = ((ToNum(t_4177) - ToNum(GetC(st_833, "tf", ref _ic4181[1419]))) / 1000D);
E_4179 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_832, V.Undef, ((V)(q_4207)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4207 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4207 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_833, "phase", ref _ic4181[1420]), "dive")) {
if (Truthy(dive_830)) {
InvokeC(dive_830, "update", ref _mc4192[497], dt_4176, t_4177);
}
return default;
}
if (SEqS(GetC(st_833, "phase", ref _ic4181[1421]), "pool")) {
InvokeC(pool_829, "update", ref _mc4192[498], dt_4176, t_4177);
return default;
}
InvokeC(me_821, "pose", ref _mc4192[499], E_4179);
SetC(st_833, "yaw", Call(lerp_19, V.Undef, GetC(st_833, "yaw", ref _ic4181[1422]), ((V)((58D + (SEqS(GetC(st_833, "phase", ref _ic4181[1424]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_833, "steer", ref _ic4181[1423]) is var _t4208 && Truthy(_t4208) ? _t4208 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4176)) * 6D)))))), ref _ic4181[1425]);
InvokeC(me_821, "yaw", ref _mc4192[500], GetC(st_833, "yaw", ref _ic4181[1426]));
Call(camera_854, V.Undef, dt_4176, t_4177);
Call(place_855, V.Undef, t_4177, dt_4176);
Call(hud__856, V.Undef, dt_4176, t_4177);
Call(windSet_819, V.Undef, GetC(st_833, "v", ref _ic4181[1427]), ((SEqS(GetC(st_833, "phase", ref _ic4181[1428]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4181[1429]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_848 = V.Null;
NOAC_849 = (!(Truthy((GetC(GV("window", ref _ic3627[1430]), "AudioContext", ref _ic3627[1431]) is var _t4209 && Truthy(_t4209) ? _t4209 : GetC(GV("window", ref _ic3627[1432]), "webkitAudioContext", ref _ic3627[1433])))) ? V.True : V.False);
snd_850 = Fn((V _arrowThis4216, int _argc4210, V _a4212, V _a4213, V _a4214, V _a4215, V[] _rest4211) => {
MC[] _mc4218 = _mc;
IC[] _ic4217 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4217[1434]), "getItem", ref _mc4218[501], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4219) {
V e_4220 = default;
e_4220 = Caught(_ex4219);

}
try {
if (!(Truthy(AC2_848))) {
AC2_848 = New((GetC(GV("window", ref _ic4217[1435]), "AudioContext", ref _ic4217[1436]) is var _t4221 && Truthy(_t4221) ? _t4221 : GetC(GV("window", ref _ic4217[1437]), "webkitAudioContext", ref _ic4217[1438])));
}
if (SEqS(GetC(AC2_848, "state", ref _ic4217[1439]), "suspended")) {
InvokeC(AC2_848, "resume", ref _mc4218[502]);
}
} catch (System.Exception _ex4222) {
V e_4223 = default;
e_4223 = Caught(_ex4222);
return V.Null;
}
return AC2_848;
return default;
}, 0, "", true);
friends_828 = InvokeC(InvokeC(ctx_736, "opponent", ref _mc3975[505], ((V)(4D))), "map", ref _mc3975[506], Fn((V _arrowThis4232, int _argc4224, V key_4230, V i_4231, V _a4228, V _a4229, V[] _rest4225) => {
MC[] _mc4234 = _mc;
V c_4233 = default;
c_4233 = InvokeC(ctx_736, "creature", ref _mc4234[503], key_4230, Lit(ref _sh[223], _ln[223], ((V)((SEqN(i_4231, 1D) ? (-20D) : (SEqN(i_4231, 2D) ? 20D : 0D))))));
InvokeC(c_4233, "set", ref _mc4234[504], ((V)((-600D))), ((V)(342D)), ((V)(128D)));
return Lit(ref _sh[224], _ln[224], c_4233, key_4230);
return default;
}, 2, "", true));
Call(pace_838, V.Undef, ((V)(6D)), ((V)(1D)));
Call(reset_840, V.Undef);
Call(camera_854, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_855, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__856, V.Undef, ((V)(0D)), ((V)(0D)));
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
