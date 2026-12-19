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
        static double H1000(double px_1001) { return (px_1001 / 52D); }
        // eo (yg-slide.js:717), called directly
        static double H2459(double x_2391) { return (1D - ((1D - x_2391) * (1D - x_2391))); }
        // r4 (yg-slide.js:471), called directly
        static double H2966(double x_2952) { return (Round((x_2952 * 10000D)) / 10000D); }
        // SMf (yg-slide.js:136), called directly
        static double H3686(double x_3627) { x_3627 = Max(0D, Min(1D, x_3627)); return ((x_3627 * x_3627) * (3D - (2D * x_3627))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1433);
_mc = NewMC(509);
_sh = new Shape[224];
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
new string[] { "d", "stroke", "stroke-opacity", "fill", "stroke-width", "opacity" },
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
MC[] _mc4202 = _mc;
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
InvokeC(YG_16, "add", ref _mc4202[508], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_67).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self729, int _argc730, V ctx_736, V _a733, V _a734, V _a735, V[] _rest731) => {
MC[] _mc3951 = _mc;
IC[] _ic3603 = _ic;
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
V lane_837 = default;
V reset_838 = default;
V drag_839 = default;
V api_840 = default;
V botSteer_841 = default;
V hits_842 = default;
V launch_843 = default;
V transition_844 = default;
V AC2_845 = default;
V NOAC_846 = default;
V snd_847 = default;
V beep_848 = default;
V diveScene_849 = default;
V poolScene_850 = default;
V camera_851 = default;
V place_852 = default;
V hud__853 = default;
if (_self729.IsNullish) _self729 = GlobalV;
sortIn_770 = Fn((V _self854, int _argc855, V o_861, V fr_862, V _a859, V _a860, V[] _rest856) => {
MC[] _mc868 = _mc;
IC[] _ic866 = _ic;
V par_863 = default;
V @ref_864 = default;
if (_self854.IsNullish) _self854 = GlobalV;
par_863 = (Truthy(fr_862) ? gFront_759 : gBack_755);
@ref_864 = V.Null;
{
V c_865 = default;
c_865 = GetC(par_863, "firstChild", ref _ic866[40]);
while (true) {
if (!(Truthy(c_865))) break;
if (Gt(GetC(c_865, "_d", ref _ic866[41]), GetC(o_861, "d", ref _ic866[42]))) {
@ref_864 = c_865;
break;
}
c_865 = GetC(c_865, "nextSibling", ref _ic866[43]);
}
}
SetC(GetC(o_861, "el", ref _ic866[45]), "_d", GetC(o_861, "d", ref _ic866[44]), ref _ic866[46]);
InvokeC(par_863, "insertBefore", ref _mc868[26], GetC(o_861, "el", ref _ic866[47]), @ref_864);
SetC(o_861, "fr", fr_862, ref _ic866[48]);
return default;
}, 2, "sortIn", false);
addStand_771 = Fn((V _self869, int _argc870, V html_876, V s_877, V l_878, V h_879, V[] _rest871) => {
MC[] _mc884 = _mc;
IC[] _ic883 = _ic;
V el_880 = default;
V o_881 = default;
if (_self869.IsNullish) _self869 = GlobalV;
el_880 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_877, l_878, (h_879 is var _t882 && Truthy(_t882) ? _t882 : ((V)(0D)))))).S(")").End()))));
SetC(el_880, "innerHTML", html_876, ref _ic883[49]);
o_881 = Lit(ref _sh[31], _ln[31], el_880, CallT(Wp_29, V.Undef, s_877, l_878, ((V)(0D))).Get(1), V.Null);
PushC(stands_768, ref _mc884[27], o_881);
Call(sortIn_770, V.Undef, o_881, (Gt(GetC(o_881, "d", ref _ic883[50]), riderD_769) ? V.True : V.False));
return o_881;
return default;
}, 4, "addStand", false);
dropStand_772 = Fn((V _self885, int _argc886, V o_892, V _a889, V _a890, V _a891, V[] _rest887) => {
MC[] _mc895 = _mc;
IC[] _ic894 = _ic;
V i_893 = default;
if (_self885.IsNullish) _self885 = GlobalV;
InvokeC(GetC(o_892, "el", ref _ic894[51]), "remove", ref _mc895[28]);
i_893 = InvokeC(stands_768, "indexOf", ref _mc895[29], o_892);
if (GeN(i_893, 0D)) {
InvokeC(stands_768, "splice", ref _mc895[30], i_893, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_780 = Fn((V _self896, int _argc897, V a_903, V b_904, V _a901, V _a902, V[] _rest898) => {
MC[] _mc919 = _mc;
IC[] _ic908 = _ic;
V L_905 = default;
JsStrBuf d_906 = null;
V R_907 = default;
if (_self896.IsNullish) _self896 = GlobalV;
L_905 = GetK(LOOK_66, look_741);
d_906 = new JsStrBuf("");
if (Le(b_904, a_903)) {
return ((V)(d_906.Str));
}
if (Truthy(GetC(L_905, "bands", ref _ic908[52]))) {
V n_909 = default;
n_909 = GetLen(GetC(L_905, "bands", ref _ic908[53]));
InvokeC(GetC(L_905, "bands", ref _ic908[54]), "forEach", ref _mc919[31], Fn((V _arrowThis918, int _argc910, V c_916, V i_917, V _a914, V _a915, V[] _rest911) => {
d_906.S("<path d=\"").V(Call(qh_777, V.Undef, a_903, b_904, ((V)(((-1D) + ((2D * ToNum(i_917)) / ToNum(n_909))))), ((V)(((-1D) + ((2D * ToNum(Add(i_917, ((V)(1D))))) / ToNum(n_909))))), ((V)(0D)))).S("\" fill=\"").V(c_916).S("\" stroke=\"").V(c_916).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_920 = 0;
s_920 = (System.Math.Floor((ToNum(a_903) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_920)), b_904))) break;
double x0_922 = 0;
double x1_923 = 0;
x0_922 = Max(s_920, ToNum(a_903));
x1_923 = Min((s_920 + 36D), ToNum(b_904));
d_906.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_922)), ((V)(x1_923)), ((V)((-1D))), ((V)(1D)), Call(HS_62, V.Undef, ((V)(x0_922))), Call(HS_62, V.Undef, ((V)(x1_923))))).S("\" fill=\"").V(GetIdx(GetC(L_905, "planks", ref _ic908[55]), ((double)(ToInt32(Round((s_920 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_905, "seam", ref _ic908[56])).S("\" stroke-width=\"1\"/>");
s_920 = (s_920 + 36D);
}
}
}
if (Truthy(GetC(L_905, "gut", ref _ic908[57]))) {
d_906.S("<path d=\"").V(Call(qh_777, V.Undef, a_903, b_904, ((V)((-1D))), ((V)((-0.9))), ((V)(0D)))).V(Call(qh_777, V.Undef, a_903, b_904, ((V)(0.9)), ((V)(1D)), ((V)(0D)))).S("\" fill=\"").V(GetC(L_905, "gut", ref _ic908[58])).S("\"/>");
d_906.S("<path d=\"").V(Call(edge2_779, V.Undef, a_903, b_904, ((V)((-0.9))), ((V)(0D)))).V(Call(edge2_779, V.Undef, a_903, b_904, ((V)(0.9)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V((GetC(L_905, "ol", ref _ic908[59]) is var _t924 && Truthy(_t924) ? _t924 : ((V)("#4b3b22")))).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.4\"/>");
}
{
foreach (V _k925 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_926 = default;
lb_926 = _k925;
{
double s_927 = 0;
s_927 = (System.Math.Floor((ToNum(a_903) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_927)), b_904))) break;
double x0_929 = 0;
double x1_930 = 0;
x0_929 = Max(s_927, ToNum(a_903));
x1_930 = Min((s_927 + 42D), ToNum(b_904));
if ((x1_930 > x0_929)) {
d_906.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_929)), ((V)(x1_930)), ((V)((ToNum(lb_926) - 0.04))), Add(lb_926, ((V)(0.04))), Call(HS_62, V.Undef, ((V)(x0_929))), Call(HS_62, V.Undef, ((V)(x1_930))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_905, "lane", ref _ic908[60]) is var _t931 && Truthy(_t931) ? _t931 : ((V)(1D)))).S("\"/>");
}
s_927 = (s_927 + 70D);
}
}
}
}
{
foreach (V _k932 in new JsIter(LANES_39)) {
V lc_933 = default;
lc_933 = _k932;
{
double s_934 = 0;
s_934 = ((System.Math.Ceiling((ToNum(a_903) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_934 + 30D))), b_904))) break;
d_906.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_934)), ((V)((ToNum(lc_933) - 0.22))), Call(HS_62, V.Undef, ((V)(s_934)))), Call(Wp_29, V.Undef, ((V)((s_934 + 22D))), lc_933, Call(HS_62, V.Undef, ((V)((s_934 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_934)), Add(lc_933, ((V)(0.22))), Call(HS_62, V.Undef, ((V)(s_934)))), Call(Wp_29, V.Undef, ((V)((s_934 - 12D))), Add(lc_933, ((V)(0.22))), Call(HS_62, V.Undef, ((V)((s_934 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_934 + 10D))), lc_933, Call(HS_62, V.Undef, ((V)((s_934 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_934 - 12D))), ((V)((ToNum(lc_933) - 0.22))), Call(HS_62, V.Undef, ((V)((s_934 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_905, "arrow", ref _ic908[61]) is var _t936 && Truthy(_t936) ? _t936 : ((V)(0.55)))).S("\"/>");
s_934 = (s_934 + 210D);
}
}
}
}
{
double s_937 = 0;
s_937 = (System.Math.Ceiling((ToNum(a_903) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_937)), b_904))) break;
V seam_939 = default;
seam_939 = (((s_937 % 150D) == 0D) ? V.True : V.False);
d_906.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_937)), ((V)((-1D))), Call(HS_62, V.Undef, ((V)(s_937)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_937)), ((V)(1D)), Call(HS_62, V.Undef, ((V)(s_937)))))).S("\" stroke=\"").V(GetC(L_905, "seam", ref _ic908[62])).S("\" stroke-width=\"").N((Truthy(seam_939) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_939) ? 0.75 : 0.45)).S("\"/>");
s_937 = (s_937 + 50D);
}
}
R_907 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_903)) + 7D))));
{
double k_940 = 0;
k_940 = 0D;
while (true) {
if (!((k_940 < 4D))) break;
V s_942 = default;
double l_943 = 0;
V e_944 = default;
s_942 = Add(a_903, ((V)((ToNum(Call(R_907, V.Undef)) * (ToNum(b_904) - ToNum(a_903))))));
l_943 = ((-0.8) + (ToNum(Call(R_907, V.Undef)) * 1.6));
e_944 = Add(Add(s_942, ((V)(26D))), ((V)((ToNum(Call(R_907, V.Undef)) * 20D))));
if (Lt(Add(s_942, ((V)(40D))), b_904)) {
d_906.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_942, ((V)(l_943)), Call(HS_62, V.Undef, s_942)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_944, ((V)(l_943)), Call(HS_62, V.Undef, e_944)))).S("\" stroke=\"").V(GetC(L_905, "shine", ref _ic908[63])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_940++;
}
}
return ((V)(d_906.Str));
return default;
}, 2, "surface", false);
addGround_785 = Fn((V _self945, int _argc946, V html_952, V s_953, V l_954, V _a951, V[] _rest947) => {
MC[] _mc962 = _mc;
IC[] _ic959 = _ic;
V par_955 = default;
V d_956 = default;
V el_957 = default;
V @ref_958 = default;
if (_self945.IsNullish) _self945 = GlobalV;
par_955 = (GtN(l_954, 0D) ? gLawnFar_746 : gLawnNear_762);
d_956 = CallT(Wp_29, V.Undef, s_953, l_954, ((V)(0D))).Get(1);
el_957 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_953, l_954, ((V)(0D))))).S(")").End()))));
SetC(el_957, "innerHTML", html_952, ref _ic959[64]);
SetC(el_957, "_d", d_956, ref _ic959[65]);
@ref_958 = V.Null;
{
V c_960 = default;
c_960 = GetC(par_955, "firstChild", ref _ic959[66]);
while (true) {
if (!(Truthy(c_960))) break;
if (Gt(GetC(c_960, "_d", ref _ic959[67]), d_956)) {
@ref_958 = c_960;
break;
}
c_960 = GetC(c_960, "nextSibling", ref _ic959[68]);
}
}
InvokeC(par_955, "insertBefore", ref _mc962[32], el_957, @ref_958);
return Lit(ref _sh[33], _ln[33], el_957);
return default;
}, 3, "addGround", false);
buildChunk_788 = Fn((V _self963, int _argc964, V i_970, V _a967, V _a968, V _a969, V[] _rest965) => {
MC[] _mc1039 = _mc;
IC[] _ic1020 = _ic;
double s0_971 = 0;
double s1_972 = 0;
V R_973 = default;
V sec_974 = default;
JsStrBuf d_975 = null;
JsStrBuf dn_976 = null;
JsStrBuf dc_977 = null;
V dcf_978 = default;
V clear_979 = default;
V gl_980 = default;
V g_981 = default;
V gn_982 = default;
V gc_983 = default;
V gcf_984 = default;
V st_985 = default;
double n_986 = 0;
if (_self963.IsNullish) _self963 = GlobalV;
s0_971 = (ToNum(i_970) * CS_46);
s1_972 = (s0_971 + CS_46);
R_973 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_970) * 37D)))));
sec_974 = Call(secAt_59, V.Undef, ((V)(s0_971)));
d_975 = JsStrBuf.Local("");
dn_976 = JsStrBuf.Local("");
dc_977 = JsStrBuf.Local("");
dcf_978 = ((V)(""));
clear_979 = Fn((V _arrowThis995, int _argc987, V s_993, V lp_994, V _a991, V _a992, V[] _rest988) => {
return ((((LtN(s_993, 60D) && GtN(s_993, (T0_55 - 170D))) && GtN(lp_994, (-170D))) && LtN(lp_994, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_996 = 0;
k_996 = 0D;
while (true) {
if (!((k_996 < 4D))) break;
double s_998 = 0;
double lp_999 = 0;
s_998 = (s0_971 + (ToNum(Call(R_973, V.Undef)) * CS_46));
lp_999 = ((k_996 > 1D) ? ((-90D) - (ToNum(Call(R_973, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_973, V.Undef)) * 380D)));
if (Truthy(Call(clear_979, V.Undef, ((V)(s_998)), ((V)(lp_999))))) {
goto _cont997;
}
d_975.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_973, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_973, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_996)), i_970))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_998)), ((V)(H1000(lp_999))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_996) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont997: ;
k_996++;
}
}
{
double k_1002 = 0;
k_1002 = 0D;
while (true) {
if (!((k_1002 < 26D))) break;
double s_1004 = 0;
double lp_1005 = 0;
Tup p_1006 = default;
double q_1007 = 0;
s_1004 = (s0_971 + (ToNum(Call(R_973, V.Undef)) * CS_46));
lp_1005 = ((k_1002 < 11D) ? ((-75D) - (ToNum(Call(R_973, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_973, V.Undef)) * 420D)));
p_1006 = CallT(Wp_29, V.Undef, ((V)(s_1004)), ((V)(H1000(lp_1005))), ((V)(0D)));
q_1007 = (0.8 + (ToNum(Call(R_973, V.Undef)) * 0.5));
if (Truthy(Call(clear_979, V.Undef, ((V)(s_1004)), ((V)(lp_1005))))) {
goto _cont1003;
}
d_975.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1006.Get(0)) - (4D * q_1007)))))).S(" ").V(Call(r2_20, V.Undef, p_1006.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1007))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1007))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1007))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1007))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1007))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1007))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1007))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1007))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont1003: ;
k_1002++;
}
}
{
double k_1008 = 0;
k_1008 = 0D;
while (true) {
if (!((k_1008 < 8D))) break;
double s_1010 = 0;
double lp_1011 = 0;
Tup p_1012 = default;
V c_1013 = default;
s_1010 = (s0_971 + (ToNum(Call(R_973, V.Undef)) * CS_46));
lp_1011 = (LtN(Call(R_973, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_973, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_973, V.Undef)) * 380D)));
p_1012 = CallT(Wp_29, V.Undef, ((V)(s_1010)), ((V)(H1000(lp_1011))), ((V)(0D)));
c_1013 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1008 % 4D));
if (Truthy(Call(clear_979, V.Undef, ((V)(s_1010)), ((V)(lp_1011))))) {
goto _cont1009;
}
{
double j_1014 = 0;
j_1014 = 0D;
while (true) {
if (!((j_1014 < 5D))) break;
d_975.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1012.Get(0), ((V)((FdLibm.Cos((j_1014 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1012.Get(1), ((V)((FdLibm.Sin((j_1014 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1013).S("\"/>");
j_1014++;
}
}
_cont1009: ;
k_1008++;
}
}
if (SEqS(sec_974, "farm")) {
{
double k_1016 = 0;
k_1016 = 0D;
while (true) {
if (!((k_1016 < 2D))) break;
double s_1018 = 0;
double lp_1019 = 0;
s_1018 = (s0_971 + (ToNum(Call(R_973, V.Undef)) * CS_46));
lp_1019 = (120D + (ToNum(Call(R_973, V.Undef)) * 200D));
d_975.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1016)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1018)), ((V)(H1000(lp_1019))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1016++;
}
}
}
if (((s0_971 < RS_48) && (s1_972 > SD0_56))) {
d_975.V(Call(shadow_782, V.Undef, ((V)(Max(s0_971, SD0_56))), ((V)(Min(s1_972, RS_48)))));
}
gl_980 = Call(ins_786, V.Undef, gLawn_745, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_970);
SetC(gl_980, "innerHTML", ((V)(d_975.Str)), ref _ic1020[69]);
d_975.Set("");
if (((s0_971 < RS_48) && (s1_972 > SD0_56))) {
double a_1021 = 0;
double b_1022 = 0;
a_1021 = Max(s0_971, SD0_56);
b_1022 = Min(s1_972, RS_48);
d_975.V(Add(Call(surface_780, V.Undef, ((V)(a_1021)), ((V)(b_1022))), Call(farWall_783, V.Undef, ((V)(a_1021)), ((V)(b_1022)))));
dn_976.V(Call(nearSide_784, V.Undef, ((V)(a_1021)), ((V)(b_1022))));
}
g_981 = Call(ins_786, V.Undef, gGround_751, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_970);
SetC(g_981, "innerHTML", ((V)(d_975.Str)), ref _ic1020[70]);
gn_982 = Call(ins_786, V.Undef, gNear_760, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_970);
SetC(gn_982, "innerHTML", ((V)(dn_976.Str)), ref _ic1020[71]);
{
double k_1023 = 0;
k_1023 = 0D;
while (true) {
if (!((k_1023 < 5D))) break;
double s_1025 = 0;
V hs_1026 = default;
V far_1027 = default;
double l_1028 = 0;
double h_1029 = 0;
double q_1030 = 0;
s_1025 = (s0_971 + (ToNum(Call(R_973, V.Undef)) * CS_46));
hs_1026 = Call(HS_62, V.Undef, ((V)(s_1025)));
far_1027 = (LtN(Call(R_973, V.Undef), 0.55) ? V.True : V.False);
l_1028 = (Truthy(far_1027) ? (1.7 + (ToNum(Call(R_973, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_973, V.Undef)) * 2.8)));
h_1029 = ((ToNum(hs_1026) - 70D) - (ToNum(Call(R_973, V.Undef)) * 200D));
q_1030 = (0.7 + (ToNum(Call(R_973, V.Undef)) * 0.8));
if ((GtN(hs_1026, 240D) && (h_1029 > 60D))) {
dc_977.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1025)), ((V)(l_1028)), ((V)(h_1029))))).S(")\">").V(Call(cloud_787, V.Undef, ((V)(q_1030)), ((V)("#d6eaf6")))).S("</g>");
}
k_1023++;
}
}
Call(R_973, V.Undef);
Call(R_973, V.Undef);
Call(R_973, V.Undef);
Call(R_973, V.Undef);
Call(R_973, V.Undef);
gc_983 = Call(ins_786, V.Undef, gCloud_749, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_970);
SetC(gc_983, "innerHTML", ((V)(dc_977.Str)), ref _ic1020[72]);
gcf_984 = Call(ins_786, V.Undef, gCloudF_763, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_970);
SetC(gcf_984, "innerHTML", dcf_978, ref _ic1020[73]);
st_985 = Arr();
n_986 = (8D + System.Math.Floor((ToNum(Call(R_973, V.Undef)) * 4D)));
{
double k_1031 = 0;
k_1031 = 0D;
while (true) {
if (!((k_1031 < n_986))) break;
double s_1033 = 0;
V far_1034 = default;
V r_1035 = default;
V html_1036 = default;
V lp_1037 = default;
s_1033 = (s0_971 + (ToNum(Call(R_973, V.Undef)) * CS_46));
far_1034 = (LtN(Call(R_973, V.Undef), 0.62) ? V.True : V.False);
r_1035 = Call(R_973, V.Undef);
html_1036 = V.Undef;
lp_1037 = V.Undef;
if (Truthy(far_1034)) {
lp_1037 = ((V)((95D + (ToNum(Call(R_973, V.Undef)) * 380D))));
html_1036 = (SEqS(sec_974, "farm") ? (LtN(r_1035, 0.6) ? Call(sunflower_80, V.Undef) : Call(tree_72, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_974, "sprinkle") ? (LtN(r_1035, 0.45) ? Call(sprinkler_76, V.Undef) : (LtN(r_1035, 0.7) ? Call(pinwheel_75, V.Undef, ((V)("#5cb8ff"))) : Call(tree_72, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_974, "garden") ? (LtN(r_1035, 0.3) ? Call(birdhouse_77, V.Undef) : (LtN(r_1035, 0.55) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1035, 0.65) && GtN(lp_1037, 200D)) ? Call(shed_78, V.Undef) : Call(tree_72, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1035, 0.5) ? Call(tree_72, V.Undef, ((V)((0.8 + (ToNum(Call(R_973, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1035, 0.75) ? Call(bush_73, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_75, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1037 = ((V)(((-85D) - (ToNum(Call(R_973, V.Undef)) * 30D))));
html_1036 = (LtN(r_1035, 0.45) ? Call(flowers_74, V.Undef, ((V)(((ToNum(i_970) * 7D) + k_1031)))) : (LtN(r_1035, 0.55) ? Call(flowers_74, V.Undef, ((V)((((ToNum(i_970) * 7D) + k_1031) + 3D)))) : (LtN(r_1035, 0.65) ? Call(pinwheel_75, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1031 % 3D))) : ((V)("")))));
if (GeN(r_1035, 0.65)) {
lp_1037 = ((V)(((-140D) - (ToNum(Call(R_973, V.Undef)) * 180D))));
html_1036 = (GtN(r_1035, 0.9) ? Call(tree_72, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1035, 0.8) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)((SEqS(sec_974, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1035, 0.72) ? Call(fence_85, V.Undef, ((V)((84D + (Round((ToNum(Call(R_973, V.Undef)) * 3D)) * 14D))))) : Call(bed_86, V.Undef, ((V)(((ToNum(i_970) * 5D) + k_1031)))))));
}
}
if (Truthy((html_1036 is var _t1038 && !Truthy(_t1038) ? _t1038 : (!(Truthy(Call(clear_979, V.Undef, ((V)(s_1033)), lp_1037))) ? V.True : V.False)))) {
PushC(st_985, ref _mc1039[33], Call(addGround_785, V.Undef, html_1036, ((V)(s_1033)), ((V)(H1000(ToNum(lp_1037))))));
}
k_1031++;
}
}
InvokeC(chunks_773, "set", ref _mc1039[34], i_970, Lit(ref _sh[34], _ln[34], g_981, gn_982, gl_980, gc_983, gcf_984, st_985));
return default;
}, 1, "buildChunk", false);
dropChunk_789 = Fn((V _self1040, int _argc1041, V i_1047, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
MC[] _mc1049 = _mc;
IC[] _ic1050 = _ic;
V c_1048 = default;
if (_self1040.IsNullish) _self1040 = GlobalV;
c_1048 = InvokeC(chunks_773, "get", ref _mc1049[35], i_1047);
if (!(Truthy(c_1048))) {
return default;
}
InvokeC(GetC(c_1048, "g", ref _ic1050[74]), "remove", ref _mc1049[36]);
InvokeC(GetC(c_1048, "gn", ref _ic1050[75]), "remove", ref _mc1049[37]);
InvokeC(GetC(c_1048, "gl", ref _ic1050[76]), "remove", ref _mc1049[38]);
InvokeC(GetC(c_1048, "gc", ref _ic1050[77]), "remove", ref _mc1049[39]);
InvokeC(GetC(c_1048, "gcf", ref _ic1050[78]), "remove", ref _mc1049[40]);
InvokeC(GetC(c_1048, "st", ref _ic1050[79]), "forEach", ref _mc1049[41], dropStand_772);
InvokeC(chunks_773, "delete", ref _mc1049[42], i_1047);
return default;
}, 1, "dropChunk", false);
ensure_790 = Fn((V _self1051, int _argc1052, V sc_1058, V z_1059, V _a1056, V _a1057, V[] _rest1053) => {
MC[] _mc1063 = _mc;
double a_1060 = 0;
double b_1061 = 0;
if (_self1051.IsNullish) _self1051 = GlobalV;
a_1060 = System.Math.Floor(((ToNum(sc_1058) - (700D / ToNum(z_1059))) / CS_46));
b_1061 = System.Math.Floor((ToNum(Add(sc_1058, ((V)((1300D / ToNum(z_1059)))))) / CS_46));
{
foreach (V _k1062 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1063[43])).V)) {
V i_1064 = default;
i_1064 = _k1062;
if ((LtN(i_1064, a_1060) || GtN(i_1064, b_1061))) {
Call(dropChunk_789, V.Undef, i_1064);
}
}
}
{
double i_1065 = 0;
i_1065 = a_1060;
while (true) {
if (!((i_1065 <= b_1061))) break;
if (!(Truthy(InvokeC(chunks_773, "has", ref _mc1063[44], ((V)(i_1065)))))) {
Call(buildChunk_788, V.Undef, ((V)(i_1065)));
}
i_1065++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_791 = Fn((V _self1067, int _argc1068, V _a1070, V _a1071, V _a1072, V _a1073, V[] _rest1069) => {
MC[] _mc1117 = _mc;
IC[] _ic1106 = _ic;
V L_1074 = default;
JsStrBuf b_1075 = null;
JsStrBuf f_1076 = null;
double a_1077 = 0;
double z_1078 = 0;
double lN_1079 = 0;
double lF_1080 = 0;
double RT_1081 = 0;
V bar_1082 = default;
V fp_1083 = default;
double N_1084 = 0;
V sAt_1085 = default;
JsStrBuf lip_1086 = null;
V edge_1087 = default;
V rev_1088 = default;
V endArt_1089 = default;
V lipB_1090 = default;
JsStrBuf lipF_1091 = null;
V lad_1092 = default;
if (_self1067.IsNullish) _self1067 = GlobalV;
L_1074 = GetK(LOOK_66, look_741);
b_1075 = new JsStrBuf("");
f_1076 = JsStrBuf.Local("");
a_1077 = T0_55;
z_1078 = SD0_56;
lN_1079 = (-1.15);
lF_1080 = 1.15;
RT_1081 = (HT_60 + 56D);
bar_1082 = Fn((V _arrowThis1101, int _argc1093, V pts_1099, V w_1100, V _a1097, V _a1098, V[] _rest1094) => {
MC[] _mc1102 = _mc;
IC[] _ic1103 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1099, "map", ref _mc1102[45], P2_30), "join", ref _mc1102[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1074, "postD", ref _ic1103[80])).S("\" stroke-width=\"").V(Add(w_1100, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1099, "map", ref _mc1102[47], P2_30), "join", ref _mc1102[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1074, "post", ref _ic1103[81])).S("\" stroke-width=\"").V(w_1100).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1075.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1077 - 14D))), ((V)((z_1078 + 20D))), ((V)((lN_1079 - 0.15))), ((V)((lF_1080 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_775, V.Undef, L_1074, ((V)(a_1077)), ((V)(lF_1080)), ((V)(0D)), ((V)(RT_1081)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1074, ((V)(a_1077)), ((V)(lN_1079)), ((V)(0D)), ((V)(RT_1081)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1074, ((V)(z_1078)), ((V)(lF_1080)), ((V)(0D)), ((V)(RT_1081)), ((V)(7D))));
{
double h_1104 = 0;
h_1104 = 6D;
while (true) {
if (!(((h_1104 + 80D) < HT_60))) break;
b_1075.V(Add(Add(Add(Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lF_1080)), ((V)(h_1104))), Call(Wp_29, V.Undef, ((V)(z_1078)), ((V)(lF_1080)), ((V)((h_1104 + 80D))))), ((V)(3D))), Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1078)), ((V)(lF_1080)), ((V)(h_1104))), Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lF_1080)), ((V)((h_1104 + 80D))))), ((V)(3D)))), Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lN_1079)), ((V)(h_1104))), Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lF_1080)), ((V)((h_1104 + 80D))))), ((V)(3D)))), Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lF_1080)), ((V)(h_1104))), Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lN_1079)), ((V)((h_1104 + 80D))))), ((V)(3D)))));
h_1104 = (h_1104 + 92D);
}
}
b_1075.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1077)), ((V)(z_1078)), ((V)(lN_1079)), ((V)(lF_1080)), ((V)(HT_60)))).S("\" fill=\"").V(GetC(L_1074, "deck", ref _ic1106[82])).S("\" stroke=\"").V(GetC(L_1074, "postD", ref _ic1106[83])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1107 = 0;
s_1107 = (a_1077 + 22D);
while (true) {
if (!((s_1107 < (z_1078 - 5D)))) break;
b_1075.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1107)), ((V)(lN_1079)), ((V)(HT_60))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1107)), ((V)(lF_1080)), ((V)(HT_60))))).S("\" stroke=\"").V(GetC(L_1074, "postD", ref _ic1106[84])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1107 = (s_1107 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1117[49], Fn((V _arrowThis1116, int _argc1109, V h_1115, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
b_1075.V(Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lN_1079)), Add(((V)(HT_60)), h_1115)), Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lF_1080)), Add(((V)(HT_60)), h_1115)), Call(Wp_29, V.Undef, ((V)(z_1078)), ((V)(lF_1080)), Add(((V)(HT_60)), h_1115))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1118 = 0;
l_1118 = (lN_1079 + 0.38);
while (true) {
if (!((l_1118 < (lF_1080 - 0.1)))) break;
b_1075.V(Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(l_1118)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(l_1118)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
l_1118 = (l_1118 + 0.38);
}
}
{
double s_1120 = 0;
s_1120 = (a_1077 + 30D);
while (true) {
if (!((s_1120 < (z_1078 - 8D)))) break;
b_1075.V(Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1120)), ((V)(lF_1080)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(s_1120)), ((V)(lF_1080)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
s_1120 = (s_1120 + 30D);
}
}
b_1075.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1078)), ((V)(lF_1080)), ((V)((RT_1081 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1078)), ((V)(lF_1080)), ((V)((RT_1081 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1074, "bands", ref _ic1106[86])) ? GetI(GetC(L_1074, "bands", ref _ic1106[85]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1074, "postD", ref _ic1106[87])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lF_1080)), ((V)((RT_1081 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lF_1080)), ((V)((RT_1081 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1074, "bands", ref _ic1106[89])) ? GetI(GetC(L_1074, "bands", ref _ic1106[88]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1074, "postD", ref _ic1106[90])).S("\" stroke-width=\"1.5\"/>");
fp_1083 = Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lN_1079)), ((V)(RT_1081)));
b_1075.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1083)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1083, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1074, "postD", ref _ic1106[91])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1083, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1083, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1084 = 12D;
sAt_1085 = Fn((V _arrowThis1129, int _argc1122, V j_1128, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
return ((V)((RS_48 + (((LEN_47 - RS_48) * ToNum(j_1128)) / N_1084))));
}, 1, "", true);
lip_1086 = new JsStrBuf("");
{
double j_1130 = 0;
j_1130 = 0D;
while (true) {
if (!((j_1130 < N_1084))) break;
V s0_1132 = default;
V s1_1133 = default;
V h0_1134 = default;
V h1_1135 = default;
s0_1132 = Call(sAt_1085, V.Undef, ((V)(j_1130)));
s1_1133 = Call(sAt_1085, V.Undef, ((V)((j_1130 + 1D))));
h0_1134 = Call(HS_62, V.Undef, s0_1132);
h1_1135 = Call(HS_62, V.Undef, s1_1133);
if (Truthy(GetC(L_1074, "bands", ref _ic1106[92]))) {
InvokeC(GetC(L_1074, "bands", ref _ic1106[94]), "forEach", ref _mc1117[50], Fn((V _arrowThis1144, int _argc1136, V c_1142, V i_1143, V _a1140, V _a1141, V[] _rest1137) => {
IC[] _ic1146 = _ic;
V n_1145 = default;
n_1145 = GetLen(GetC(L_1074, "bands", ref _ic1146[93]));
lip_1086.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1132, s1_1133, ((V)(((-1D) + ((2D * ToNum(i_1143)) / ToNum(n_1145))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1143, ((V)(1D))))) / ToNum(n_1145))))), h0_1134, h1_1135)).S("\" fill=\"").V(c_1142).S("\" stroke=\"").V(c_1142).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1086.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1132, s1_1133, ((V)((-1D))), ((V)(1D)), h0_1134, h1_1135)).S("\" fill=\"").V(GetIdx(GetC(L_1074, "planks", ref _ic1106[95]), ((double)(ToInt32(j_1130) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1074, "seam", ref _ic1106[96])).S("\" stroke-width=\"1\"/>");
}
lip_1086.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1132, ((V)((-1D))), h0_1134))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1132, ((V)(1D)), h0_1134))).S("\" stroke=\"").V(GetC(L_1074, "seam", ref _ic1106[97])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1130++;
}
}
edge_1087 = Fn((V _arrowThis1155, int _argc1147, V l_1153, V dh_1154, V _a1151, V _a1152, V[] _rest1148) => {
MC[] _mc1159 = _mc;
V o_1156 = default;
o_1156 = Arr();
{
double j_1157 = 0;
j_1157 = 0D;
while (true) {
if (!((j_1157 <= N_1084))) break;
PushC(o_1156, ref _mc1159[51], Call(Wp_29, V.Undef, Call(sAt_1085, V.Undef, ((V)(j_1157))), l_1153, Add(Call(HS_62, V.Undef, Call(sAt_1085, V.Undef, ((V)(j_1157)))), dh_1154)));
j_1157++;
}
}
return o_1156;
return default;
}, 2, "", true);
rev_1088 = Fn((V _arrowThis1167, int _argc1160, V q_1166, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
MC[] _mc1168 = _mc;
return InvokeC(InvokeC(q_1166, "slice", ref _mc1168[52]), "reverse", ref _mc1168[53]);
}, 1, "", true);
endArt_1089 = Fn((V _arrowThis1175, int _argc1169, V _a1171, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
V P_1176 = default;
double FZ_1177 = 0;
JsStrBuf e_1178 = null;
V pc_1179 = default;
P_1176 = FnTup((V _arrowThis1188, int _argc1180, V s_1186, V l_1187, V _a1184, V _a1185, V[] _rest1181) => {
return CallT(Wp_29, V.Undef, s_1186, l_1187, Add(Call(HS_62, V.Undef, s_1186), ((V)(0.6))));
}, 2, "", true);
FZ_1177 = (RS_48 - 1080D);
e_1178 = JsStrBuf.Local("");
{
double r_1189 = 0;
r_1189 = 0D;
while (true) {
if (!((r_1189 < 2D))) break;
{
double k_1191 = 0;
k_1191 = 0D;
while (true) {
if (!((k_1191 < 10D))) break;
e_1178.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1176, V.Undef, ((V)((FZ_1177 + (r_1189 * 26D)))), ((V)(((-1D) + (k_1191 / 5D))))), Call(P_1176, V.Undef, ((V)((FZ_1177 + ((r_1189 + 1D) * 26D)))), ((V)(((-1D) + (k_1191 / 5D))))), Call(P_1176, V.Undef, ((V)((FZ_1177 + ((r_1189 + 1D) * 26D)))), ((V)(((-1D) + ((k_1191 + 1D) / 5D))))), Call(P_1176, V.Undef, ((V)((FZ_1177 + (r_1189 * 26D)))), ((V)(((-1D) + ((k_1191 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1189 + k_1191)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1191++;
}
}
r_1189++;
}
}
pc_1179 = Fn((V _arrowThis1200, int _argc1193, V q_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1208 = _mc;
V o_1201 = default;
o_1201 = Arr();
{
double j_1202 = 0;
j_1202 = 0D;
while (true) {
if (!(Lt(((V)(j_1202)), GetLen(q_1199)))) break;
V A_1204 = default;
V B_1205 = default;
A_1204 = GetIdx(q_1199, j_1202);
B_1205 = GetIdx(q_1199, ((j_1202 + 1D) % ToNum(GetLen(q_1199))));
{
double m_1206 = 0;
m_1206 = 0D;
while (true) {
if (!((m_1206 < 4D))) break;
PushC(o_1201, ref _mc1208[54], Call(P_1176, V.Undef, Call(lerp_19, V.Undef, GetI(A_1204, 0), GetI(B_1205, 0), ((V)((m_1206 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1204, 1), GetI(B_1205, 1), ((V)((m_1206 / 4D))))));
m_1206++;
}
}
j_1202++;
}
}
return o_1201;
return default;
}, 1, "", true);
{
double s0_1209 = 0;
s0_1209 = (LEN_47 - 246D);
while (true) {
if (!((s0_1209 > (FZ_1177 + 60D)))) break;
e_1178.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1179, V.Undef, Arr(Arr(((V)(s0_1209)), ((V)((-0.92)))), Arr(((V)((s0_1209 + 170D))), ((V)(0D))), Arr(((V)(s0_1209)), ((V)(0.92))), Arr(((V)((s0_1209 + 64D))), ((V)(0.92))), Arr(((V)((s0_1209 + 234D))), ((V)(0D))), Arr(((V)((s0_1209 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1209 = (s0_1209 - 260D);
}
}
return ((V)(e_1178.Str));
return default;
}, 0, "", true);
lipB_1090 = Call(shadow_782, V.Undef, ((V)(RS_48)), ((V)((LEN_47 + 10D))));
lipB_1090 = ((V)(JsStrBuf.Begin().V(lipB_1090).S(lip_1086.Str).V(Call(endArt_1089, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1087, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1117[55], Call(rev_1088, V.Undef, Call(edge_1087, V.Undef, ((V)(1D)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1074, "face", ref _ic1106[98])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1087, V.Undef, ((V)(1D)), ((V)(WH_51))), "concat", ref _mc1117[56], Call(rev_1088, V.Undef, Call(edge_1087, V.Undef, ((V)(1.12)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1074, "top", ref _ic1106[99])).S("\" stroke=\"").V(GetC(L_1074, "side", ref _ic1106[100])).S("\" stroke-width=\"1\"/>").End()));
lipF_1091 = JsStrBuf.Local("");
lipF_1091.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1087, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1117[57], Call(rev_1088, V.Undef, Call(edge_1087, V.Undef, ((V)((-1.12))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1074, "side", ref _ic1106[101])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1087, V.Undef, ((V)((-1.12))), ((V)(WH_51))), "concat", ref _mc1117[58], Call(rev_1088, V.Undef, Call(edge_1087, V.Undef, ((V)((-1D))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1074, "top", ref _ic1106[102])).S("\" stroke=\"").V(GetC(L_1074, "side", ref _ic1106[103])).S("\" stroke-width=\"1\"/>");
{
V hE_1211 = default;
V cap_1212 = default;
hE_1211 = Call(HS_62, V.Undef, ((V)(LEN_47)));
cap_1212 = Fn((V _arrowThis1221, int _argc1213, V l0_1219, V l1_1220, V _a1217, V _a1218, V[] _rest1214) => {
IC[] _ic1222 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1219, ((V)((ToNum(hE_1211) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1220, ((V)((ToNum(hE_1211) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1220, Add(hE_1211, ((V)(WH_51)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1219, Add(hE_1211, ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1074, "side", ref _ic1222[104])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1090 = ((V)(JsStrBuf.Begin().V(lipB_1090).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), ((V)((ToNum(hE_1211) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), ((V)((ToNum(hE_1211) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), hE_1211), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), hE_1211)))).S("\" fill=\"").V(GetC(L_1074, "side", ref _ic1106[105])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1D))), Add(hE_1211, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1D)), Add(hE_1211, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1212, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1091.V(Call(cap_1212, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_750, "innerHTML", ((V)(b_1075.Str)), ref _ic1106[106]);
SetC(gEnd_752, "innerHTML", lipB_1090, ref _ic1106[107]);
SetC(gEndF_761, "innerHTML", ((V)(lipF_1091.Str)), ref _ic1106[108]);
f_1076.V(Add(Call(post_775, V.Undef, L_1074, ((V)(a_1077)), ((V)(lN_1079)), ((V)(0D)), ((V)(RT_1081)), ((V)(7D))), Call(post_775, V.Undef, L_1074, ((V)(z_1078)), ((V)(lN_1079)), ((V)(0D)), ((V)(RT_1081)), ((V)(7D)))));
lad_1092 = FnTup((V _arrowThis1230, int _argc1223, V s_1229, V _a1226, V _a1227, V _a1228, V[] _rest1224) => {
return new Tup(Call(Wp_29, V.Undef, s_1229, ((V)((lN_1079 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1229, ((V)(lN_1079)), ((V)((HT_60 + 18D)))));
}, 1, "", true);
f_1076.V(Add(Call(bar_1082, V.Undef, Call(lad_1092, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1082, V.Undef, Call(lad_1092, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1231 = 0;
h_1231 = 6D;
while (true) {
if (!(((h_1231 + 80D) < HT_60))) break;
f_1076.V(Add(Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lN_1079)), ((V)(h_1231))), Call(Wp_29, V.Undef, ((V)(z_1078)), ((V)(lN_1079)), ((V)((h_1231 + 80D))))), ((V)(3D))), Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1078)), ((V)(lN_1079)), ((V)(h_1231))), Call(Wp_29, V.Undef, ((V)(a_1077)), ((V)(lN_1079)), ((V)((h_1231 + 80D))))), ((V)(3D)))));
h_1231 = (h_1231 + 92D);
}
}
{
double k_1233 = 0;
k_1233 = 1D;
while (true) {
if (!((k_1233 <= 38D))) break;
double h_1235 = 0;
double l_1236 = 0;
h_1235 = ((k_1233 * HT_60) / 39D);
l_1236 = ((lN_1079 - 1D) + ((1D * h_1235) / (HT_60 + 18D)));
f_1076.V(Call(bar_1082, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1236)), ((V)(h_1235))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1236)), ((V)(h_1235)))), ((V)(3D))));
k_1233++;
}
}
SetC(gStartF_758, "innerHTML", ((V)(f_1076.Str)), ref _ic1106[109]);
return default;
}, 0, "buildStatic", false);
gen_795 = Fn((V _self1237, int _argc1238, V seed_1244, V _a1241, V _a1242, V _a1243, V[] _rest1239) => {
MC[] _mc1318 = _mc;
V R_1245 = default;
V @out_1246 = default;
V SW_1247 = default;
V OUT_1248 = default;
double sw_1249 = 0;
V add_1250 = default;
V LN_1251 = default;
V rampRow_1252 = default;
double s_1253 = 0;
double GAP_1254 = 0;
double GAPL_1255 = 0;
V res_1256 = default;
V rowS_1257 = default;
double sh_1258 = 0;
double aft_1259 = 0;
if (_self1237.IsNullish) _self1237 = GlobalV;
R_1245 = Call(rnd_37, V.Undef, seed_1244);
@out_1246 = Arr();
SW_1247 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1248 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1249 = 0D;
add_1250 = Fn((V _arrowThis1270, int _argc1260, V t_1266, V s_1267, V l_1268, V x_1269, V[] _rest1261) => {
MC[] _mc1271 = _mc;
if (Truthy(GetK(OUT_1248, t_1266))) {
t_1266 = GetIdx(SW_1247, (sw_1249++ % 3D));
}
PushC(@out_1246, ref _mc1271[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1266, s_1267, l_1268, ((V)(0D))), GetK(DEF_65, t_1266), x_1269));
return default;
}, 4, "", true);
LN_1251 = LANES_39;
rampRow_1252 = Fn((V _arrowThis1279, int _argc1272, V s_1278, V _a1275, V _a1276, V _a1277, V[] _rest1273) => {
V r_1280 = default;
double n_1281 = 0;
double a_1282 = 0;
r_1280 = Call(R_1245, V.Undef);
n_1281 = (LtN(r_1280, 0.4) ? 1D : (LtN(r_1280, 0.8) ? 2D : 3D));
a_1282 = System.Math.Floor((ToNum(Call(R_1245, V.Undef)) * (4D - n_1281)));
Call(add_1250, V.Undef, ((V)("ramp")), s_1278, ((V)((ToNum(Add(GetIdx(LN_1251, a_1282), GetIdx(LN_1251, ((a_1282 + n_1281) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1281) - 0.03))))), ((V)(n_1281))));
Call(add_1250, V.Undef, ((V)("log")), Add(s_1278, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1253 = 740D;
while ((s_1253 < (RS_48 - 1150D))) {
V sec_1283 = default;
V r_1284 = default;
double ai_1285 = 0;
V A_1286 = default;
V B_1287 = default;
V soft_1288 = default;
sec_1283 = Call(secAt_59, V.Undef, ((V)(s_1253)));
r_1284 = Call(R_1245, V.Undef);
ai_1285 = System.Math.Floor((ToNum(Call(R_1245, V.Undef)) * 3D));
A_1286 = GetIdx(LN_1251, ai_1285);
B_1287 = GetIdx(LN_1251, (((ai_1285 + 1D) + System.Math.Floor((ToNum(Call(R_1245, V.Undef)) * 2D))) % 3D));
soft_1288 = Fn((V _arrowThis1295, int _argc1289, V _a1291, V _a1292, V _a1293, V _a1294, V[] _rest1290) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1245, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1283, "meadow")) {
if (LtN(r_1284, 0.34)) {
Call(add_1250, V.Undef, Call(soft_1288, V.Undef), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.6)) {
Call(add_1250, V.Undef, ((V)("slick")), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.85)) {
Call(add_1250, V.Undef, Call(soft_1288, V.Undef), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("slick")), ((V)((s_1253 + 20D))), B_1287);
} else {
if ((s_1253 > 3000D)) {
Call(rampRow_1252, V.Undef, ((V)(s_1253)));
} else {
Call(add_1250, V.Undef, Call(soft_1288, V.Undef), ((V)(s_1253)), A_1286);
}
}
}
}
} else {
if (SEqS(sec_1283, "garden")) {
if (LtN(r_1284, 0.25)) {
Call(add_1250, V.Undef, ((V)("gnome")), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.45)) {
Call(add_1250, V.Undef, ((V)("gnome")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("bucket")), ((V)((s_1253 + 200D))), B_1287);
} else {
if (LtN(r_1284, 0.6)) {
Call(add_1250, V.Undef, ((V)("mud")), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.8)) {
Call(add_1250, V.Undef, ((V)("slick")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("gnome")), ((V)((s_1253 + 190D))), A_1286);
} else {
if (LtN(r_1284, 0.9)) {
Call(add_1250, V.Undef, ((V)("gold")), ((V)(s_1253)), A_1286);
} else {
Call(rampRow_1252, V.Undef, ((V)(s_1253)));
}
}
}
}
}
} else {
if (SEqS(sec_1283, "farm")) {
if (LtN(r_1284, 0.25)) {
Call(add_1250, V.Undef, ((V)("hay")), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.45)) {
Call(add_1250, V.Undef, ((V)("hay")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("hay")), ((V)((s_1253 + 210D))), B_1287);
} else {
if (LtN(r_1284, 0.62)) {
Call(rampRow_1252, V.Undef, ((V)(s_1253)));
} else {
if (LtN(r_1284, 0.78)) {
Call(add_1250, V.Undef, ((V)("mud")), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.92)) {
Call(add_1250, V.Undef, ((V)("hay")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("slick")), ((V)(s_1253)), B_1287);
} else {
Call(add_1250, V.Undef, ((V)("hay")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("gold")), ((V)((s_1253 + 160D))), B_1287);
}
}
}
}
}
} else {
if (SEqS(sec_1283, "sprinkle")) {
if (LtN(r_1284, 0.28)) {
Call(add_1250, V.Undef, ((V)("slick")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("slick")), ((V)((s_1253 + 200D))), B_1287);
} else {
if (LtN(r_1284, 0.45)) {
Call(add_1250, V.Undef, ((V)("rock")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("slick")), ((V)(s_1253)), B_1287);
} else {
if (LtN(r_1284, 0.62)) {
Call(add_1250, V.Undef, ((V)("rock")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("rock")), ((V)((s_1253 + 210D))), B_1287);
} else {
if (LtN(r_1284, 0.74)) {
Call(add_1250, V.Undef, ((V)("mud")), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.86)) {
Call(add_1250, V.Undef, ((V)("gold")), ((V)(s_1253)), A_1286);
} else {
Call(rampRow_1252, V.Undef, ((V)(s_1253)));
}
}
}
}
}
} else {
if (LtN(r_1284, 0.3)) {
Call(add_1250, V.Undef, ((V)("rock")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("gnome")), ((V)((s_1253 + 210D))), B_1287);
} else {
if (LtN(r_1284, 0.55)) {
Call(add_1250, V.Undef, ((V)("slick")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("rock")), ((V)((s_1253 + 200D))), A_1286);
} else {
if (LtN(r_1284, 0.75)) {
Call(add_1250, V.Undef, ((V)("hay")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("slick")), ((V)(s_1253)), B_1287);
} else {
if (LtN(r_1284, 0.82)) {
Call(add_1250, V.Undef, ((V)("mud")), ((V)(s_1253)), A_1286);
} else {
if (LtN(r_1284, 0.92)) {
Call(rampRow_1252, V.Undef, ((V)(s_1253)));
} else {
Call(add_1250, V.Undef, ((V)("rock")), ((V)(s_1253)), A_1286);
Call(add_1250, V.Undef, ((V)("gold")), ((V)((s_1253 + 170D))), B_1287);
}
}
}
}
}
}
}
}
}
s_1253 = (s_1253 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1253 / LEN_47))))) * (0.88 + (ToNum(Call(R_1245, V.Undef)) * 0.3))));
}
GAP_1254 = 460D;
GAPL_1255 = 1150D;
res_1256 = Arr();
rowS_1257 = ((V)((-1000000000D)));
sh_1258 = 0D;
aft_1259 = 0D;
InvokeC(InvokeC(@out_1246, "sort", ref _mc1318[62], Fn((V _arrowThis1316, int _argc1308, V a_1314, V b_1315, V _a1312, V _a1313, V[] _rest1309) => {
IC[] _ic1317 = _ic;
return ((V)((ToNum(GetC(a_1314, "s", ref _ic1317[116])) - ToNum(GetC(b_1315, "s", ref _ic1317[117])))));
}, 2, "", true)), "forEach", ref _mc1318[63], Fn((V _arrowThis1303, int _argc1296, V q_1302, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
MC[] _mc1307 = _mc;
IC[] _ic1306 = _ic;
double g_1304 = 0;
double gp_1305 = 0;
OpSetC(q_1302, "s", 0, ((V)(sh_1258)), ref _ic1306[110]);
g_1304 = (ToNum(GetC(q_1302, "s", ref _ic1306[111])) - ToNum(rowS_1257));
if (SEqS(GetC(q_1302, "t", ref _ic1306[112]), "log")) {
rowS_1257 = GetC(q_1302, "s", ref _ic1306[113]);
aft_1259 = 1D;
PushC(res_1256, ref _mc1307[60], q_1302);
return default;
}
gp_1305 = (NumTruthy(aft_1259) ? GAPL_1255 : GAP_1254);
if (((g_1304 >= 40D) && (g_1304 < gp_1305))) {
sh_1258 = (sh_1258 + (gp_1305 - g_1304));
OpSetC(q_1302, "s", 0, ((V)((gp_1305 - g_1304))), ref _ic1306[114]);
}
if ((g_1304 >= 40D)) {
rowS_1257 = GetC(q_1302, "s", ref _ic1306[115]);
aft_1259 = 0D;
}
PushC(res_1256, ref _mc1307[61], q_1302);
return default;
}, 1, "", true));
return InvokeC(res_1256, "filter", ref _mc1318[64], Fn((V _arrowThis1326, int _argc1319, V q_1325, V _a1322, V _a1323, V _a1324, V[] _rest1320) => {
IC[] _ic1327 = _ic;
return ((LtN(GetC(q_1325, "s", ref _ic1327[118]), (RS_48 - 1150D)) && (!SEqS(GetC(q_1325, "t", ref _ic1327[119]), "slick") || LtN(Call(R_1245, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_796 = Fn((V _self1328, int _argc1329, V it_1335, V _a1332, V _a1333, V _a1334, V[] _rest1330) => {
MC[] _mc1338 = _mc;
IC[] _ic1337 = _ic;
V html_1336 = default;
if (_self1328.IsNullish) _self1328 = GlobalV;
html_1336 = InvokeK(ART_71, GetC(it_1335, "t", ref _ic1337[120]), it_1335);
if (Truthy(GetC(it_1335, "flat", ref _ic1337[121]))) {
SetC(it_1335, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1335, "s", ref _ic1337[122]), GetC(it_1335, "l", ref _ic1337[123]), Call(HS_62, V.Undef, GetC(it_1335, "s", ref _ic1337[124]))))).S(")").End()))), gDecal_753), ref _ic1337[125]);
SetC(GetC(it_1335, "el", ref _ic1337[126]), "innerHTML", html_1336, ref _ic1337[127]);
} else {
SetC(it_1335, "o", Call(addStand_771, V.Undef, html_1336, GetC(it_1335, "s", ref _ic1337[128]), GetC(it_1335, "l", ref _ic1337[129]), Call(HS_62, V.Undef, GetC(it_1335, "s", ref _ic1337[130]))), ref _ic1337[131]);
SetC(it_1335, "el", GetC(GetC(it_1335, "o", ref _ic1337[132]), "el", ref _ic1337[133]), ref _ic1337[134]);
}
PushC(alive_794, ref _mc1338[65], it_1335);
return default;
}, 1, "spawn", false);
despawn_797 = Fn((V _self1339, int _argc1340, V it_1346, V _a1343, V _a1344, V _a1345, V[] _rest1341) => {
MC[] _mc1348 = _mc;
IC[] _ic1347 = _ic;
if (_self1339.IsNullish) _self1339 = GlobalV;
if (Truthy(GetC(it_1346, "o", ref _ic1347[135]))) {
Call(dropStand_772, V.Undef, GetC(it_1346, "o", ref _ic1347[136]));
} else {
if (Truthy(GetC(it_1346, "el", ref _ic1347[137]))) {
InvokeC(GetC(it_1346, "el", ref _ic1347[138]), "remove", ref _mc1348[66]);
}
}
SetC(it_1346, "el", SetC(it_1346, "o", V.Null, ref _ic1347[139]), ref _ic1347[140]);
return default;
}, 1, "despawn", false);
feed_798 = Fn((V _self1349, int _argc1350, V sc_1356, V z_1357, V _a1354, V _a1355, V[] _rest1351) => {
MC[] _mc1363 = _mc;
IC[] _ic1360 = _ic;
double lo_1358 = 0;
V hi_1359 = default;
if (_self1349.IsNullish) _self1349 = GlobalV;
lo_1358 = (ToNum(sc_1356) - (700D / ToNum(z_1357)));
hi_1359 = Add(sc_1356, ((V)((1300D / ToNum(z_1357)))));
while ((Lt(((V)(nextI_793)), GetLen(items_792)) && Lt(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1360[141]), hi_1359))) {
if (GtN(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1360[142]), lo_1358)) {
Call(spawn_796, V.Undef, GetIdx(items_792, nextI_793));
}
nextI_793++;
}
{
double i_1361 = 0;
i_1361 = (ToNum(GetLen(alive_794)) - 1D);
while (true) {
if (!((i_1361 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_794, i_1361), "s", ref _ic1360[143]), lo_1358)) {
Call(despawn_797, V.Undef, GetIdx(alive_794, i_1361));
InvokeC(alive_794, "splice", ref _mc1363[67], ((V)(i_1361)), ((V)(1D)));
}
i_1361--;
}
}
return default;
}, 2, "feed", false);
meter_812 = Fn((V _self1364, int _argc1365, V v_1371, V _a1368, V _a1369, V _a1370, V[] _rest1366) => {
MC[] _mc1379 = _mc;
IC[] _ic1383 = _ic;
double k_1372 = 0;
Tup tr_1373 = default;
V fl_1374 = default;
JsStrBuf sd_1375 = null;
if (_self1364.IsNullish) _self1364 = GlobalV;
k_1372 = Round(ToNum(v_1371));
if (Truthy((((k_1372 == spK_810) ? V.True : V.False) is var _t1378 && Truthy(_t1378) ? _t1378 : ((((V)(k_1372)) is var _t1376 && !Truthy(_t1376) ? _t1376 : (((ToNum(tNow_827) - ToNum(spAt_811)) < 125D) ? V.True : V.False)) is var _t1377 && !Truthy(_t1377) ? _t1377 : (Ge(tNow_827, spAt_811) ? V.True : V.False))))) {
return default;
}
spK_810 = k_1372;
spAt_811 = tNow_827;
tr_1373 = CallT(tierOf_64, V.Undef, ((V)(k_1372)));
fl_1374 = Call(r2_20, V.Undef, ((V)((arcL_801 * ToNum(Call(cl_18, V.Undef, ((V)((k_1372 / 110D))), ((V)(0D)), ((V)(1D))))))));
InvokeC(spArc_803, "setAttribute", ref _mc1379[68], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(fl_1374).S(" 999").End())));
InvokeC(spArc_803, "setAttribute", ref _mc1379[69], ((V)("stroke")), ((V)(((k_1372 < 42D) ? "#3aa774" : ((k_1372 < 60D) ? "#2fa9c4" : ((k_1372 < 80D) ? "#f0a020" : ((k_1372 < 100D) ? "#f06a30" : "#e8407e")))))));
sd_1375 = JsStrBuf.Local("");
{
double q_1380 = 0;
q_1380 = 3D;
while (true) {
if (!(Lt(((V)((q_1380 + 3D))), fl_1374))) break;
sd_1375.V(Call(r2_20, V.Undef, ((V)(Min(3D, ((ToNum(fl_1374) - q_1380) - 3D)))))).S(" 2.4 ");
q_1380 = (q_1380 + 5.4);
}
}
InvokeC(spSt_804, "setAttribute", ref _mc1379[70], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V((((V)(sd_1375.Str)) is var _t1382 && Truthy(_t1382) ? _t1382 : ((V)("0 ")))).S("999").End())));
InvokeC(spSh_805, "setAttribute", ref _mc1379[71], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(Max(0D, ((ToNum(fl_1374) * 0.93) - 4D)))))).S(" 999").End())));
SetC(spTx_806, "textContent", ((V)(ToStrS(((V)(k_1372))))), ref _ic1383[144]);
if (!SEq(GetC(tierTx_809, "textContent", ref _ic1383[145]), tr_1373.Get(1))) {
SetC(tierTx_809, "textContent", tr_1373.Get(1), ref _ic1383[146]);
InvokeC(tierR_808, "setAttribute", ref _mc1379[72], ((V)("fill")), ((V)(((k_1372 < 42D) ? "#5fb8ff" : ((k_1372 < 60D) ? "#3c9fdc" : ((k_1372 < 80D) ? "#2ba7a6" : ((k_1372 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_818 = Fn((V _self1384, int _argc1385, V _a1387, V _a1388, V _a1389, V _a1390, V[] _rest1386) => {
MC[] _mc1392 = _mc;
IC[] _ic1391 = _ic;
if (_self1384.IsNullish) _self1384 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1391[147]), "getItem", ref _mc1392[73], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1393) {
V e_1394 = default;
e_1394 = Caught(_ex1393);

}
if (Truthy(AU_817)) {
return default;
}
try {
V AC_1395 = default;
V c_1396 = default;
double n_1397 = 0;
V b_1398 = default;
V d_1399 = default;
V src_1400 = default;
V f_1401 = default;
V g_1402 = default;
AC_1395 = (GetC(GV("window", ref _ic1391[148]), "AudioContext", ref _ic1391[149]) is var _t1403 && Truthy(_t1403) ? _t1403 : GetC(GV("window", ref _ic1391[150]), "webkitAudioContext", ref _ic1391[151]));
c_1396 = New(AC_1395);
n_1397 = (ToNum(GetC(c_1396, "sampleRate", ref _ic1391[152])) * 2D);
b_1398 = InvokeC(c_1396, "createBuffer", ref _mc1392[74], ((V)(1D)), ((V)(n_1397)), GetC(c_1396, "sampleRate", ref _ic1391[153]));
d_1399 = InvokeC(b_1398, "getChannelData", ref _mc1392[75], ((V)(0D)));
{
double i_1404 = 0;
i_1404 = 0D;
while (true) {
if (!((i_1404 < n_1397))) break;
SetIdx(d_1399, i_1404, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1391[154]), "random", ref _mc1392[76])) * 2D) - 1D))));
i_1404++;
}
}
src_1400 = InvokeC(c_1396, "createBufferSource", ref _mc1392[77]);
SetC(src_1400, "buffer", b_1398, ref _ic1391[155]);
SetC(src_1400, "loop", (true ? V.True : V.False), ref _ic1391[156]);
f_1401 = InvokeC(c_1396, "createBiquadFilter", ref _mc1392[78]);
SetC(f_1401, "type", ((V)("bandpass")), ref _ic1391[157]);
SetC(GetC(f_1401, "Q", ref _ic1391[158]), "value", ((V)(0.9)), ref _ic1391[159]);
g_1402 = InvokeC(c_1396, "createGain", ref _mc1392[79]);
SetC(GetC(g_1402, "gain", ref _ic1391[160]), "value", ((V)(0D)), ref _ic1391[161]);
InvokeC(src_1400, "connect", ref _mc1392[80], f_1401);
InvokeC(f_1401, "connect", ref _mc1392[81], g_1402);
InvokeC(g_1402, "connect", ref _mc1392[82], GetC(c_1396, "destination", ref _ic1391[162]));
InvokeC(src_1400, "start", ref _mc1392[83]);
AU_817 = Lit(ref _sh[39], _ln[39], c_1396, f_1401, g_1402, src_1400);
} catch (System.Exception _ex1406) {
V e_1407 = default;
e_1407 = Caught(_ex1406);
AU_817 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_819 = Fn((V _self1408, int _argc1409, V v_1415, V on_1416, V _a1413, V _a1414, V[] _rest1410) => {
MC[] _mc1419 = _mc;
IC[] _ic1418 = _ic;
V t_1417 = default;
if (_self1408.IsNullish) _self1408 = GlobalV;
if (!(Truthy(AU_817))) {
return default;
}
t_1417 = GetC(GetC(AU_817, "c", ref _ic1418[163]), "currentTime", ref _ic1418[164]);
InvokeC(GetC(GetC(AU_817, "f", ref _ic1418[165]), "frequency", ref _ic1418[166]), "setTargetAtTime", ref _mc1419[84], ((V)((260D + (ToNum(v_1415) * 13D)))), t_1417, ((V)(0.12)));
InvokeC(GetC(GetC(AU_817, "g", ref _ic1418[167]), "gain", ref _ic1418[168]), "setTargetAtTime", ref _mc1419[85], (Truthy(on_1416) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1415) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1417, ((V)((Truthy(on_1416) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_820 = Fn((V _self1420, int _argc1421, V _a1423, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
MC[] _mc1429 = _mc;
IC[] _ic1428 = _ic;
V a_1427 = default;
if (_self1420.IsNullish) _self1420 = GlobalV;
if (!(Truthy(AU_817))) {
return default;
}
a_1427 = AU_817;
AU_817 = V.Null;
try {
InvokeC(GetC(GetC(a_1427, "g", ref _ic1428[171]), "gain", ref _ic1428[172]), "setTargetAtTime", ref _mc1429[86], ((V)(0D)), GetC(GetC(a_1427, "c", ref _ic1428[169]), "currentTime", ref _ic1428[170]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1428[177]), V.Undef, Fn((V _arrowThis1447, int _argc1441, V _a1443, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1449 = _mc;
IC[] _ic1448 = _ic;
try {
InvokeC(GetC(a_1427, "src", ref _ic1448[175]), "stop", ref _mc1449[89]);
InvokeC(GetC(a_1427, "c", ref _ic1448[176]), "close", ref _mc1449[90]);
} catch (System.Exception _ex1450) {
V e_1440 = default;
e_1440 = Caught(_ex1450);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1451) {
V e_1452 = default;
e_1452 = Caught(_ex1451);

}
return default;
}, 0, "windOff", false);
padOn_836 = Fn((V _self1453, int _argc1454, V on_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
MC[] _mc1463 = _mc;
IC[] _ic1462 = _ic;
if (_self1453.IsNullish) _self1453 = GlobalV;
if (Truthy((on_1460 is var _t1461 && !Truthy(_t1461) ? _t1461 : (!(Truthy(pad_835)) ? V.True : V.False)))) {
pad_835 = InvokeC(ctx_736, "D", ref _mc1463[91], ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_736, "crl", ref _ic1462[178]), "parentNode", ref _ic1462[179]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1463[99], Fn((V _arrowThis1477, int _argc1464, V _a1466, V _a1467, V _a1468, V _a1469, V[] _rest1465) => {
MC[] _mc1479 = _mc;
IC[] _ic1480 = _ic;
V b_1478 = default;
V d_1472 = default;
V side_1474 = default;
V path_1476 = default;
{ V _t1470 = ListOf(_a1466);
{ V _t1471 = GetIdx(_t1470, 0D);
d_1472 = _t1471; }
{ V _t1473 = GetIdx(_t1470, 1D);
side_1474 = _t1473; }
{ V _t1475 = GetIdx(_t1470, 2D);
path_1476 = _t1475; }
}
b_1478 = InvokeC(ctx_736, "D", ref _mc1479[92], ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1474).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_835);
SetC(b_1478, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1476).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1480[180]);
InvokeC(b_1478, "addEventListener", ref _mc1479[95], ((V)("pointerdown")), Fn((V _arrowThis1488, int _argc1481, V e_1487, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
MC[] _mc1489 = _mc;
IC[] _ic1490 = _ic;
InvokeC(e_1487, "preventDefault", ref _mc1489[93]);
InvokeC(e_1487, "stopPropagation", ref _mc1489[94]);
if (!SEqS(GetC(st_833, "phase", ref _ic1490[181]), "ride")) {
return default;
}
Call(lane_837, V.Undef, d_1472);
SetC(GetC(b_1478, "style", ref _ic1490[182]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1490[183]);
Call(GV("setTimeout", ref _ic1490[188]), V.Undef, Fn((V _arrowThis1505, int _argc1499, V _a1501, V _a1502, V _a1503, V _a1504, V[] _rest1500) => {
IC[] _ic1506 = _ic;
SetC(GetC(b_1478, "style", ref _ic1506[186]), "transform", ((V)("")), ref _ic1506[187]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1479[98], Fn((V _arrowThis1514, int _argc1507, V ev_1513, V _a1510, V _a1511, V _a1512, V[] _rest1508) => {
MC[] _mc1524 = _mc;
return InvokeC(b_1478, "addEventListener", ref _mc1524[97], ev_1513, Fn((V _arrowThis1522, int _argc1515, V e_1521, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
MC[] _mc1523 = _mc;
return InvokeC(e_1521, "stopPropagation", ref _mc1523[96]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_835)) {
SetC(GetC(pad_835, "style", ref _ic1462[189]), "display", ((V)((Truthy(on_1460) ? "" : "none"))), ref _ic1462[190]);
}
return default;
}, 1, "padOn", false);
lane_837 = Fn((V _self1525, int _argc1526, V d_1532, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
IC[] _ic1534 = _ic;
V o_1533 = default;
if (_self1525.IsNullish) _self1525 = GlobalV;
o_1533 = GetC(st_833, "lane", ref _ic1534[191]);
SetC(st_833, "lane", Call(cl_18, V.Undef, Add(GetC(st_833, "lane", ref _ic1534[192]), d_1532), ((V)(0D)), ((V)(2D))), ref _ic1534[193]);
SetC(st_833, "tgt", GetK(LANES_39, GetC(st_833, "lane", ref _ic1534[194])), ref _ic1534[195]);
if ((!SEq(GetC(st_833, "lane", ref _ic1534[196]), o_1533) && SEqS(GetC(st_833, "phase", ref _ic1534[197]), "ride"))) {
Tup p_1535 = default;
p_1535 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1534[198]), GetC(st_833, "l", ref _ic1534[199]), GetC(st_833, "h", ref _ic1534[200]));
Invoke(ctx_736, "burst", ((V)((ToNum(p_1535.Get(0)) - 14D))), Add(p_1535.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[42], _ln[42], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_838 = Fn((V _self1536, int _argc1537, V _a1539, V _a1540, V _a1541, V _a1542, V[] _rest1538) => {
MC[] _mc1543 = _mc;
IC[] _ic1544 = _ic;
if (_self1536.IsNullish) _self1536 = GlobalV;
Object_assign(st_833, Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_794, "forEach", ref _mc1543[100], despawn_797);
alive_794 = Arr();
items_792 = Call(gen_795, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1544[201]), "random", ref _mc1543[101])) * 9000D))))));
nextI_793 = 0D;
{
foreach (V _k1545 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1543[102])).V)) {
V i_1546 = default;
i_1546 = _k1545;
Call(dropChunk_789, V.Undef, i_1546);
}
}
Call(buildStatic_791, V.Undef);
InvokeC(me_821, "hide", ref _mc1543[103], (false ? V.True : V.False));
InvokeC(me_821, "play", ref _mc1543[104], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_841 = Fn((V _self1547, int _argc1548, V t_1554, V _a1551, V _a1552, V _a1553, V[] _rest1549) => {
MC[] _mc1569 = _mc;
IC[] _ic1559 = _ic;
V sk_1555 = default;
double ahead_1556 = 0;
V best_1557 = default;
double bs_1558 = 0;
if (_self1547.IsNullish) _self1547 = GlobalV;
if (((ToNum(t_1554) - ToNum(GetC(st_833, "botT", ref _ic1559[202]))) < (120D - (ToNum(GetC(st_833, "bot", ref _ic1559[203])) * 60D)))) {
return default;
}
SetC(st_833, "botT", t_1554, ref _ic1559[204]);
sk_1555 = GetC(st_833, "bot", ref _ic1559[205]);
ahead_1556 = (290D + (ToNum(sk_1555) * 370D));
best_1557 = GetC(st_833, "tgt", ref _ic1559[206]);
bs_1558 = (-1000000000D);
{
foreach (V _k1560 in new JsIter(LANES_39)) {
V c_1561 = default;
c_1561 = _k1560;
double sc_1562 = 0;
sc_1562 = ((-System.Math.Abs((ToNum(c_1561) - ToNum(GetC(st_833, "l", ref _ic1559[207]))))) * 0.6);
{
foreach (V _k1563 in new JsIter(alive_794)) {
V q_1564 = default;
q_1564 = _k1563;
double ds_1565 = 0;
V near_1566 = default;
double w_1567 = 0;
ds_1565 = (ToNum(GetC(q_1564, "s", ref _ic1559[208])) - ToNum(GetC(st_833, "s", ref _ic1559[209])));
if (Truthy(((((ds_1565 < (-10D)) || (ds_1565 > ahead_1556)) ? V.True : V.False) is var _t1568 && Truthy(_t1568) ? _t1568 : GetC(q_1564, "hit", ref _ic1559[210])))) {
continue;
}
near_1566 = (Lt(((V)(System.Math.Abs((ToNum(c_1561) - ToNum(GetC(q_1564, "l", ref _ic1559[211])))))), Add(Add(GetC(q_1564, "hw", ref _ic1559[212]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1567 = (1D - ((ds_1565 / ahead_1556) * 0.5));
if (Truthy(near_1566)) {
sc_1562 = (sc_1562 + ((SEqS(GetC(q_1564, "k", ref _ic1559[218]), "hard") ? (-10D) : (SEqS(GetC(q_1564, "k", ref _ic1559[217]), "soft") ? (-6D) : (SEqS(GetC(q_1564, "k", ref _ic1559[216]), "mud") ? (-7D) : (SEqS(GetC(q_1564, "k", ref _ic1559[215]), "gold") ? 9D : (SEqS(GetC(q_1564, "k", ref _ic1559[214]), "boost") ? 7D : (SEqS(GetC(q_1564, "k", ref _ic1559[213]), "ramp") ? 8D : 0D)))))) * w_1567));
}
}
}
if ((sc_1562 > bs_1558)) {
bs_1558 = sc_1562;
best_1557 = c_1561;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1559[219]), "random", ref _mc1569[105]), sk_1555)) {
SetC(st_833, "tgt", best_1557, ref _ic1559[220]);
SetC(st_833, "lane", InvokeC(LANES_39, "indexOf", ref _mc1569[106], best_1557), ref _ic1559[221]);
}
return default;
}, 1, "botSteer", false);
hits_842 = Fn((V _self1570, int _argc1571, V _a1573, V _a1574, V _a1575, V _a1576, V[] _rest1572) => {
MC[] _mc1591 = _mc;
IC[] _ic1579 = _ic;
V L_1577 = default;
double sP_1578 = 0;
if (_self1570.IsNullish) _self1570 = GlobalV;
L_1577 = GetK(LOOK_66, look_741);
sP_1578 = Min(ToNum((GetC(st_833, "ps", ref _ic1579[222]) is var _t1580 && Truthy(_t1580) ? _t1580 : GetC(st_833, "s", ref _ic1579[223]))), ToNum(GetC(st_833, "s", ref _ic1579[224])));
{
foreach (V _k1581 in new JsIter(alive_794)) {
V q_1582 = default;
q_1582 = _k1581;
V bo_1583 = default;
Tup p_1584 = default;
V hard_1585 = default;
double dv_1586 = 0;
V v0_1587 = default;
bo_1583 = ((SEqS(GetC(q_1582, "k", ref _ic1579[225]), "boost") || SEqS(GetC(q_1582, "k", ref _ic1579[226]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1582, "hit", ref _ic1579[227]) is var _t1588 && Truthy(_t1588) ? _t1588 : (LtN(GetC(q_1582, "s", ref _ic1579[228]), ((sP_1578 - ToNum(GetC(q_1582, "hs", ref _ic1579[229]))) - 10D)) ? V.True : V.False)) is var _t1589 && Truthy(_t1589) ? _t1589 : (Gt(GetC(q_1582, "s", ref _ic1579[230]), Add(Add(GetC(st_833, "s", ref _ic1579[231]), GetC(q_1582, "hs", ref _ic1579[232])), ((V)(10D)))) ? V.True : V.False)) is var _t1590 && Truthy(_t1590) ? _t1590 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1582, "l", ref _ic1579[233])) - ToNum(GetC(st_833, "l", ref _ic1579[234])))))), Add(Add(GetC(q_1582, "hw", ref _ic1579[235]), ((V)(RW_45))), ((V)((Truthy(bo_1583) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_833, "ha", ref _ic1579[236]), (Truthy(bo_1583) ? 12D : (ToNum(GetC(q_1582, "hh", ref _ic1579[237])) - 2D))) && !SEqS(GetC(q_1582, "k", ref _ic1579[238]), "ramp"))) {
continue;
}
p_1584 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1579[239]), GetC(st_833, "l", ref _ic1579[240]), GetC(st_833, "h", ref _ic1579[241]));
if (SEqS(GetC(q_1582, "k", ref _ic1579[242]), "ramp")) {
if (LtN(GetC(st_833, "ha", ref _ic1579[243]), 8D)) {
SetC(q_1582, "hit", ((V)(1D)), ref _ic1579[244]);
SetC(st_833, "vh", ((V)(470D)), ref _ic1579[245]);
SetC(st_833, "ha", ((V)(Max(ToNum(GetC(st_833, "ha", ref _ic1579[246])), 1D))), ref _ic1579[247]);
InvokeC(SFX_21, "boing", ref _mc1591[107]);
InvokeC(ctx_736, "toast", ref _mc1591[108], ((V)("Hop!")), p_1584.Get(0), ((V)((ToNum(p_1584.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1582, "hit", ((V)(1D)), ref _ic1579[248]);
if ((SEqS(GetC(q_1582, "k", ref _ic1579[249]), "boost") || SEqS(GetC(q_1582, "k", ref _ic1579[250]), "gold"))) {
double dv_1592 = 0;
dv_1592 = (((SEqS(GetC(q_1582, "k", ref _ic1579[251]), "gold") ? 12D : 6D) * ToNum(GetC(L_1577, "boost", ref _ic1579[252]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_833, "v", ref _ic1579[253])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_833, "v", 0, ((V)(dv_1592)), ref _ic1579[254]);
SetC(st_833, "boostT", ((V)(1D)), ref _ic1579[255]);
SetC(st_833, "punch", ((V)(1D)), ref _ic1579[256]);
SetC(st_833, "nitro", ((V)(1D)), ref _ic1579[257]);
SetC(st_833, "nk", ((V)((SEqS(GetC(q_1582, "k", ref _ic1579[258]), "gold") ? 1D : 0.65))), ref _ic1579[259]);
SetC(st_833, "shake", ((V)(Max(ToNum(GetC(st_833, "shake", ref _ic1579[260])), (SEqS(GetC(q_1582, "k", ref _ic1579[261]), "gold") ? 4D : 2.5)))), ref _ic1579[262]);
IncM(st_833, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1591[109]);
if (SEqS(GetC(q_1582, "k", ref _ic1579[263]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1591[110]);
}
InvokeC(ctx_736, "toast", ref _mc1591[111], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1582, "k", ref _ic1579[264]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1592)).End())), Add(p_1584.Get(0), ((V)(20D))), ((V)((ToNum(p_1584.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1582, "k", ref _ic1579[265]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_736, "burst", p_1584.Get(0), ((V)((ToNum(p_1584.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1582, "k", ref _ic1579[266]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1582, "el", ref _ic1579[267]))) {
SetC(GetC(GetC(q_1582, "el", ref _ic1579[268]), "style", ref _ic1579[269]), "opacity", ((V)(0.45)), ref _ic1579[270]);
}
continue;
}
if (SEqS(GetC(q_1582, "k", ref _ic1579[271]), "mud")) {
SetC(st_833, "mud", ((V)(0.55)), ref _ic1579[272]);
IncM(st_833, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1591[112]);
InvokeC(ctx_736, "toast", ref _mc1591[113], ((V)("Mud!")), Add(p_1584.Get(0), ((V)(20D))), ((V)((ToNum(p_1584.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_736, "burst", p_1584.Get(0), ((V)((ToNum(p_1584.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[45], _ln[45], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1585 = (SEqS(GetC(q_1582, "k", ref _ic1579[273]), "hard") ? V.True : V.False);
dv_1586 = ((Truthy(hard_1585) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_833, "v", ref _ic1579[274])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_833, "v", ref _ic1579[275])) - VB_38))))) * ToNum(GetC(L_1577, "hit", ref _ic1579[276])));
v0_1587 = GetC(st_833, "v", ref _ic1579[277]);
SetC(st_833, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_833, "v", ref _ic1579[278])) - dv_1586)))), ref _ic1579[279]);
SetC(st_833, "stun", ((V)((Truthy(hard_1585) ? 0.6 : 0.35))), ref _ic1579[280]);
IncM(st_833, "bonks", 1D, false);
SetC(st_833, "shake", ((V)((Truthy(hard_1585) ? 7D : 3.5))), ref _ic1579[281]);
SetC(st_833, "lv", Add((GetC(st_833, "lv", ref _ic1579[282]) is var _t1593 && Truthy(_t1593) ? _t1593 : ((V)(0D))), ((V)((Gt(GetC(st_833, "l", ref _ic1579[283]), GetC(q_1582, "l", ref _ic1579[284])) ? 2.4 : (-2.4))))), ref _ic1579[285]);
if (Truthy(hard_1585)) {
InvokeC(SFX_21, "thud", ref _mc1591[114]);
InvokeC(me_821, "play", ref _mc1591[115], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1579[288]), V.Undef, Fn((V _arrowThis1610, int _argc1604, V _a1606, V _a1607, V _a1608, V _a1609, V[] _rest1605) => {
MC[] _mc1612 = _mc;
IC[] _ic1611 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic1611[287]), "ride") ? V.True : V.False) is var _t1613 && !Truthy(_t1613) ? _t1613 : InvokeC(me_821, "play", ref _mc1612[117], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1591[118]);
}
InvokeC(ctx_736, "toast", ref _mc1591[119], ((V)(string.Concat((Truthy(hard_1585) ? "Bonk!" : "Oof!"), (((ToNum(v0_1587) - ToNum(GetC(st_833, "v", ref _ic1579[290]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1587) - ToNum(GetC(st_833, "v", ref _ic1579[289]))))).End() : "")))), Add(p_1584.Get(0), ((V)(20D))), ((V)((ToNum(p_1584.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_736, "burst", p_1584.Get(0), ((V)((ToNum(p_1584.Get(1)) - 30D))), ((V)((Truthy(hard_1585) ? "star" : "dust"))), ((V)((Truthy(hard_1585) ? 8D : 9D))), Lit(ref _sh[46], _ln[46], ((V)(110D)), (SEqS(GetC(q_1582, "t", ref _ic1579[293]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1582, "t", ref _ic1579[292]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1582, "t", ref _ic1579[291]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1582, "el", ref _ic1579[294]) is var _t1614 && !Truthy(_t1614) ? _t1614 : (!SEqS(GetC(q_1582, "t", ref _ic1579[295]), "rock") ? V.True : V.False)) is var _t1615 && !Truthy(_t1615) ? _t1615 : (!SEqS(GetC(q_1582, "t", ref _ic1579[296]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1582, "el", ref _ic1579[297]), "classList", ref _ic1579[298]), "add", ref _mc1591[120], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_843 = Fn((V _self1616, int _argc1617, V _a1619, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
MC[] _mc1627 = _mc;
IC[] _ic1626 = _ic;
double vs_1623 = 0;
Tup p_1624 = default;
Tup tr_1625 = default;
if (_self1616.IsNullish) _self1616 = GlobalV;
SetC(st_833, "phase", ((V)("fly")), ref _ic1626[299]);
SetC(st_833, "lipV", GetC(st_833, "v", ref _ic1626[300]), ref _ic1626[301]);
SetC(st_833, "tf", tNow_827, ref _ic1626[302]);
vs_1623 = (ToNum(GetC(st_833, "v", ref _ic1626[303])) * KV_40);
SetC(st_833, "vs", ((V)((vs_1623 * 0.45))), ref _ic1626[304]);
SetC(st_833, "vh", ((V)((360D + (0.35 * vs_1623)))), ref _ic1626[305]);
SetC(st_833, "h", Call(HS_62, V.Undef, ((V)(LEN_47))), ref _ic1626[306]);
InvokeC(SFX_21, "boing", ref _mc1627[121]);
InvokeC(SFX_21, "whoosh", ref _mc1627[122]);
p_1624 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic1626[307]), GetC(st_833, "l", ref _ic1626[308]), GetC(st_833, "h", ref _ic1626[309]));
Invoke(ctx_736, "burst", p_1624.Get(0), p_1624.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[47], _ln[47], ((V)(170D))));
tr_1625 = CallT(tierOf_64, V.Undef, GetC(st_833, "v", ref _ic1626[310]));
Invoke(ctx_736, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_833, "v", ref _ic1626[311])))).S(" km/h!").End())), ((V)((ToNum(W_739) / 2D))), ((V)(96D)), tr_1625.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_833, "v", ref _ic1626[312]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1626[315]), V.Undef, Fn((V _arrowThis1644, int _argc1638, V _a1640, V _a1641, V _a1642, V _a1643, V[] _rest1639) => {
MC[] _mc1646 = _mc;
IC[] _ic1645 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic1645[314]), "fly") ? V.True : V.False) is var _t1647 && !Truthy(_t1647) ? _t1647 : InvokeC(ctx_736, "toast", ref _mc1646[124], ((V)("Wheee!")), ((V)((ToNum(W_739) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
InvokeC(friends_828, "forEach", ref _mc1627[125], Fn((V _arrowThis1655, int _argc1648, V f_1654, V _a1651, V _a1652, V _a1653, V[] _rest1649) => {
IC[] _ic1656 = _ic;
if (Truthy(GetC(GetC(f_1654, "c", ref _ic1656[316]), "I", ref _ic1656[317]))) {
SetC(GetC(GetC(f_1654, "c", ref _ic1656[318]), "I", ref _ic1656[319]), "sqHold", (false ? V.True : V.False), ref _ic1656[320]);
}
return default;
}, 1, "", true));
Call(windSet_819, V.Undef, GetC(st_833, "v", ref _ic1626[321]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_844 = Fn((V _self1657, int _argc1658, V _a1660, V _a1661, V _a1662, V _a1663, V[] _rest1659) => {
MC[] _mc1667 = _mc;
IC[] _ic1666 = _ic;
V t0_1664 = default;
V fade_1665 = default;
if (_self1657.IsNullish) _self1657 = GlobalV;
SetC(st_833, "tr", ((V)(1D)), ref _ic1666[322]);
t0_1664 = InvokeC(GV("performance", ref _ic1666[323]), "now", ref _mc1667[126]);
InvokeC(SFX_21, "whoosh", ref _mc1667[127]);
fade_1665 = Fn((V _arrowThis1674, int _argc1668, V _a1670, V _a1671, V _a1672, V _a1673, V[] _rest1669) => {
MC[] _mc1679 = _mc;
IC[] _ic1678 = _ic;
double u_1675 = 0;
V t1_1676 = default;
V @out_1677 = default;
u_1675 = ((ToNum(InvokeC(GV("performance", ref _ic1678[324]), "now", ref _mc1679[128])) - ToNum(t0_1664)) / 160D);
InvokeC(flash_816, "setAttribute", ref _mc1679[129], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1675)))));
if ((u_1675 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1678[325]), V.Undef, fade_1665);
}
InvokeC(Arr(slideBg_742, wL_743, skyR_747, wB_748, wF_757, speedL_765, hud_766), "forEach", ref _mc1679[130], Fn((V _arrowThis1687, int _argc1680, V e_1686, V _a1683, V _a1684, V _a1685, V[] _rest1681) => {
IC[] _ic1688 = _ic;
return SetC(GetC(e_1686, "style", ref _ic1688[326]), "display", ((V)("none")), ref _ic1688[327]);
}, 1, "", true));
SetC(stands_768, "length", ((V)(0D)), ref _ic1678[328]);
SetC(GetC(scB_756, "style", ref _ic1678[329]), "display", ((V)("")), ref _ic1678[330]);
SetC(GetC(scF_764, "style", ref _ic1678[331]), "display", ((V)("")), ref _ic1678[332]);
Call(windOff_820, V.Undef);
if ((Round(ToNum(GetC(st_833, "lipV", ref _ic1678[333]))) >= 90D)) {
dive_830 = Call(diveScene_849, V.Undef);
SetC(st_833, "phase", ((V)("dive")), ref _ic1678[334]);
} else {
pool_829 = Call(poolScene_850, V.Undef);
SetC(st_833, "phase", ((V)("pool")), ref _ic1678[335]);
}
t1_1676 = InvokeC(GV("performance", ref _ic1678[336]), "now", ref _mc1679[131]);
@out_1677 = Fn((V _arrowThis1695, int _argc1689, V _a1691, V _a1692, V _a1693, V _a1694, V[] _rest1690) => {
MC[] _mc1698 = _mc;
IC[] _ic1697 = _ic;
double v_1696 = 0;
v_1696 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1697[337]), "now", ref _mc1698[132])) - ToNum(t1_1676)) / 320D));
InvokeC(flash_816, "setAttribute", ref _mc1698[133], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1696)))));
if ((v_1696 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1697[338]), V.Undef, @out_1677);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1678[339]), V.Undef, @out_1677);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1666[340]), V.Undef, fade_1665);
return default;
}, 0, "transition", false);
beep_848 = Fn((V _self1699, int _argc1700, V f0_1706, V f1_1707, V dur_1708, V vol_1709, V[] _rest1701) => {
MC[] _mc1720 = _mc;
IC[] _ic1718 = _ic;
V a_1713 = default;
V t_1714 = default;
V o_1715 = default;
V g_1716 = default;
V type_1710 = default;
V delay_1711 = default;
V nm_1712 = default;
if (_self1699.IsNullish) _self1699 = GlobalV;
type_1710 = (_argc1700 > 4 ? _rest1701[0] : V.Undef);
delay_1711 = (_argc1700 > 5 ? _rest1701[1] : V.Undef);
nm_1712 = (_argc1700 > 6 ? _rest1701[2] : V.Undef);
if (Truthy(NOAC_846)) {
if (Truthy((nm_1712 is var _t1717 && !Truthy(_t1717) ? _t1717 : GetK(SFX_21, nm_1712)))) {
InvokeK(SFX_21, nm_1712);
}
return default;
}
a_1713 = Call(snd_847, V.Undef);
if (!(Truthy(a_1713))) {
return default;
}
t_1714 = Add(GetC(a_1713, "currentTime", ref _ic1718[341]), (delay_1711 is var _t1719 && Truthy(_t1719) ? _t1719 : ((V)(0D))));
o_1715 = InvokeC(a_1713, "createOscillator", ref _mc1720[134]);
g_1716 = InvokeC(a_1713, "createGain", ref _mc1720[135]);
SetC(o_1715, "type", (type_1710 is var _t1721 && Truthy(_t1721) ? _t1721 : ((V)("sine"))), ref _ic1718[342]);
InvokeC(GetC(o_1715, "frequency", ref _ic1718[343]), "setValueAtTime", ref _mc1720[136], f0_1706, t_1714);
InvokeC(GetC(o_1715, "frequency", ref _ic1718[344]), "exponentialRampToValueAtTime", ref _mc1720[137], f1_1707, Add(t_1714, dur_1708));
InvokeC(GetC(g_1716, "gain", ref _ic1718[345]), "setValueAtTime", ref _mc1720[138], ((V)(0.0001)), t_1714);
InvokeC(GetC(g_1716, "gain", ref _ic1718[346]), "exponentialRampToValueAtTime", ref _mc1720[139], vol_1709, Add(t_1714, ((V)(Min(0.06, (ToNum(dur_1708) / 4D))))));
InvokeC(GetC(g_1716, "gain", ref _ic1718[347]), "setValueAtTime", ref _mc1720[140], vol_1709, Add(t_1714, ((V)((ToNum(dur_1708) * 0.8)))));
InvokeC(GetC(g_1716, "gain", ref _ic1718[348]), "exponentialRampToValueAtTime", ref _mc1720[141], ((V)(0.0001)), Add(t_1714, dur_1708));
InvokeC(o_1715, "connect", ref _mc1720[142], g_1716);
InvokeC(g_1716, "connect", ref _mc1720[143], GetC(a_1713, "destination", ref _ic1718[349]));
InvokeC(o_1715, "start", ref _mc1720[144], t_1714);
InvokeC(o_1715, "stop", ref _mc1720[145], Add(Add(t_1714, dur_1708), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_849 = Fn((V _self1722, int _argc1723, V _a1725, V _a1726, V _a1727, V _a1728, V[] _rest1724) => {
MC[] _mc1761 = _mc;
IC[] _ic1740 = _ic;
V T0_1729 = default;
double DUR_1730 = 0;
V R_1731 = default;
V gB_1732 = default;
V gF_1733 = default;
V done_1734 = default;
V cloud_1735 = default;
V layer_1736 = default;
V far_1737 = default;
V mid_1738 = default;
V near_1739 = default;
if (_self1722.IsNullish) _self1722 = GlobalV;
T0_1729 = tNow_827;
DUR_1730 = 1500D;
R_1731 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1732 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_756);
gF_1733 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
done_1734 = (false ? V.True : V.False);
SetC(GetC(scB_756, "style", ref _ic1740[350]), "display", ((V)("")), ref _ic1740[351]);
SetC(GetC(scF_764, "style", ref _ic1740[352]), "display", ((V)("")), ref _ic1740[353]);
SetC(gB_1732, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").V(Add(H_740, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1740[354]);
cloud_1735 = ((V)("<g fill=\"#ffffff\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>"));
layer_1736 = Fn((V _arrowThis1753, int _argc1741, V n_1747, V par_1748, V s0_1749, V s1_1750, V[] _rest1742) => {
MC[] _mc1760 = _mc;
IC[] _ic1759 = _ic;
V L_1754 = default;
V o_1751 = default;
V spd_1752 = default;
o_1751 = (_argc1741 > 4 ? _rest1742[0] : V.Undef);
spd_1752 = (_argc1741 > 5 ? _rest1742[1] : V.Undef);
L_1754 = Arr();
{
double j_1755 = 0;
j_1755 = 0D;
while (true) {
if (!(Lt(((V)(j_1755)), n_1747))) break;
V e_1757 = default;
V s_1758 = default;
e_1757 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], o_1751), par_1748);
s_1758 = Call(r2_20, V.Undef, Add(s0_1749, ((V)((ToNum(Call(R_1731, V.Undef)) * (ToNum(s1_1750) - ToNum(s0_1749)))))));
SetC(e_1757, "innerHTML", cloud_1735, ref _ic1759[355]);
PushC(L_1754, ref _mc1760[146], Lit(ref _sh[49], _ln[49], e_1757, s_1758, ((V)(((ToNum(Add(((V)(j_1755)), Call(R_1731, V.Undef))) / ToNum(n_1747)) * ToNum(W_739)))), ((V)(((ToNum(Call(R_1731, V.Undef)) * ToNum(Add(H_740, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1752) * (0.8 + (ToNum(Call(R_1731, V.Undef)) * 0.4)))))));
j_1755++;
}
}
return L_1754;
return default;
}, 6, "", true);
far_1737 = Call(layer_1736, V.Undef, ((V)(9D)), gB_1732, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1738 = Call(layer_1736, V.Undef, ((V)(5D)), gB_1732, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1739 = Call(layer_1736, V.Undef, ((V)(3D)), gF_1733, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_821, "hide", ref _mc1761[147], (false ? V.True : V.False));
InvokeC(me_821, "yaw", ref _mc1761[148], ((V)(0D)));
InvokeC(me_821, "depth", ref _mc1761[149], ((V)(0D)));
InvokeC(me_821, "play", ref _mc1761[150], ((V)("idle")));
InvokeC(ctx_736, "timer", ref _mc1761[151], ((V)("")));
Call(beep_848, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1762, int _argc1763, V dt_1769, V t_1770, V _a1767, V _a1768, V[] _rest1764) => {
MC[] _mc1794 = _mc;
IC[] _ic1795 = _ic;
double u_1771 = 0;
double q_1772 = 0;
double acc_1773 = 0;
V y_1774 = default;
if (_self1762.IsNullish) _self1762 = GlobalV;
u_1771 = ((ToNum(t_1770) - ToNum(T0_1729)) / DUR_1730);
q_1772 = ((ToNum(t_1770) - ToNum(T0_1729)) / 1000D);
acc_1773 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1771 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1737, mid_1738, near_1739), "forEach", ref _mc1794[154], Fn((V _arrowThis1782, int _argc1775, V L_1781, V _a1778, V _a1779, V _a1780, V[] _rest1776) => {
MC[] _mc1793 = _mc;
return InvokeC(L_1781, "forEach", ref _mc1793[153], Fn((V _arrowThis1790, int _argc1783, V c_1789, V _a1786, V _a1787, V _a1788, V[] _rest1784) => {
MC[] _mc1792 = _mc;
IC[] _ic1791 = _ic;
OpSetC(c_1789, "y", 1, ((V)(((ToNum(GetC(c_1789, "spd", ref _ic1791[356])) * acc_1773) * ToNum(dt_1769)))), ref _ic1791[357]);
if (LtN(GetC(c_1789, "y", ref _ic1791[358]), (-220D))) {
SetC(c_1789, "y", Add(Add(H_740, ((V)(160D))), ((V)((ToNum(Call(R_1731, V.Undef)) * 120D)))), ref _ic1791[359]);
SetC(c_1789, "x", ((V)((ToNum(Call(R_1731, V.Undef)) * ToNum(W_739)))), ref _ic1791[360]);
}
InvokeC(GetC(c_1789, "e", ref _ic1791[364]), "setAttribute", ref _mc1792[152], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1789, "x", ref _ic1791[361]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1789, "y", ref _ic1791[362]))).S(") scale(").V(GetC(c_1789, "s", ref _ic1791[363])).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1774 = ((u_1771 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_740) * 0.56))), ((V)((1D - Pow((1D - (u_1771 / 0.18)), 2D))))) : ((V)(((u_1771 > 0.8) ? ((ToNum(H_740) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1771 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_740) * 0.6) + 170D))) : ((ToNum(H_740) * 0.56) + (6D * FdLibm.Sin((q_1772 * 9D))))))));
InvokeC(me_821, "set", ref _mc1794[157], ((V)((((ToNum(W_739) / 2D) + (10D * FdLibm.Sin((q_1772 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1795[365]), "random", ref _mc1794[155])) - 0.5) * 3D)))), Add(y_1774, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1795[366]), "random", ref _mc1794[156])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_821, "rot", ref _mc1794[158], ((V)((5D * FdLibm.Sin((q_1772 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_821, "pose", ref _mc1794[159], NewObj(9).Spread(Call(HUP_832, V.Undef, ((V)(q_1772)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1772 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1772 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1772 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1772 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1771 >= 1D) && !(Truthy(done_1734)))) {
V t0_1796 = default;
V fade_1797 = default;
done_1734 = (true ? V.True : V.False);
t0_1796 = InvokeC(GV("performance", ref _ic1795[367]), "now", ref _mc1794[160]);
fade_1797 = Fn((V _arrowThis1804, int _argc1798, V _a1800, V _a1801, V _a1802, V _a1803, V[] _rest1799) => {
MC[] _mc1809 = _mc;
IC[] _ic1808 = _ic;
double w_1805 = 0;
V t1_1806 = default;
V @out_1807 = default;
w_1805 = ((ToNum(InvokeC(GV("performance", ref _ic1808[368]), "now", ref _mc1809[161])) - ToNum(t0_1796)) / 110D);
InvokeC(flash_816, "setAttribute", ref _mc1809[162], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1805)))));
if ((w_1805 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1808[369]), V.Undef, fade_1797);
}
InvokeC(gB_1732, "remove", ref _mc1809[163]);
InvokeC(gF_1733, "remove", ref _mc1809[164]);
InvokeC(me_821, "rot", ref _mc1809[165], ((V)(0D)));
dive_830 = V.Null;
pool_829 = Call(poolScene_850, V.Undef);
SetC(st_833, "phase", ((V)("pool")), ref _ic1808[370]);
t1_1806 = InvokeC(GV("performance", ref _ic1808[371]), "now", ref _mc1809[166]);
@out_1807 = Fn((V _arrowThis1816, int _argc1810, V _a1812, V _a1813, V _a1814, V _a1815, V[] _rest1811) => {
MC[] _mc1819 = _mc;
IC[] _ic1818 = _ic;
double v_1817 = 0;
v_1817 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1818[372]), "now", ref _mc1819[167])) - ToNum(t1_1806)) / 280D));
InvokeC(flash_816, "setAttribute", ref _mc1819[168], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1817)))));
if ((v_1817 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1818[373]), V.Undef, @out_1807);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1808[374]), V.Undef, @out_1807);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1795[375]), V.Undef, fade_1797);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_850 = Fn((V _self1820, int _argc1821, V _a1823, V _a1824, V _a1825, V _a1826, V[] _rest1822) => {
MC[] _mc2823 = _mc;
IC[] _ic2796 = _ic;
V k_1827 = default;
V v_1828 = default;
Tup tr_1829 = default;
double pts_1830 = 0;
double PX_1831 = 0;
double PY_1832 = 0;
double RX_1833 = 0;
double RY_1834 = 0;
double TB_1835 = 0;
double IR_1836 = 0;
double WY_1837 = 0;
double LX_1838 = 0;
V ell_1839 = default;
JsStrBuf b_1840 = null;
V R_1841 = default;
V water_1842 = default;
V duck_1843 = default;
V ballS_1844 = default;
V duckG_1845 = default;
V ballG_1846 = default;
V waterW_1847 = default;
V flood_1848 = default;
double YW_1849 = 0;
V splG_1850 = default;
V wc_1851 = default;
V waterF_1852 = default;
V ringG_1853 = default;
V rings_1854 = default;
V front_1855 = default;
V spillG_1856 = default;
JsStrBuf f_1857 = null;
V spots_1858 = default;
double vr_1859 = 0;
double LV_1860 = 0;
V BIG_1861 = default;
double PLAY_1862 = 0;
V T0p_1863 = default;
V noticeAt_1864 = default;
V fallAt_1865 = default;
V hitAt_1866 = default;
double FX0_1867 = 0;
V meXA_1868 = default;
V UPL_1869 = default;
V fx_1870 = default;
V r4_1871 = default;
V at_1872 = default;
V pre_1873 = default;
V BIGs_1874 = default;
V hit_1875 = default;
V WO_1876 = default;
V WB_1877 = default;
V WL_1878 = default;
double km_1879 = 0;
double HSTOP_1880 = 0;
double H1_1881 = 0;
double R1_1882 = 0;
double H2_1883 = 0;
double WC_1884 = 0;
double CV_1885 = 0;
V LENS_1886 = default;
double T2_1887 = 0;
double HOLD_1888 = 0;
double T3_1889 = 0;
double POP_1890 = 0;
V Rq_1891 = default;
V ringL_1892 = default;
V jetG_1893 = default;
V dropG_1894 = default;
V foam_1895 = default;
V foamPatch_1896 = default;
V srings_1897 = default;
V minis_1898 = default;
V splats_1899 = default;
V drops_1900 = default;
V spawn_1901 = default;
V inPool_1902 = default;
V su_1903 = default;
V land_1904 = default;
V crowns_1905 = default;
V crownUpd_1906 = default;
V colE_1907 = default;
V colC_1908 = default;
V colH_1909 = default;
double headOut_1910 = 0;
V colD_1911 = default;
V colUpd_1912 = default;
V bow_1913 = default;
V splashUpd_1914 = default;
double U0_1915 = 0;
double F0_1916 = 0;
double F1_1917 = 0;
double CR0_1918 = 0;
double CR1_1919 = 0;
double CBR_1920 = 0;
double CH_1921 = 0;
double CD_1922 = 0;
double CTOP_1923 = 0;
V cvId_1924 = default;
V cvG_1925 = default;
V lensG_1926 = default;
V plG_1927 = default;
V cvBody_1928 = default;
V cvLight_1929 = default;
V cvFoam_1930 = default;
V cvEdge_1931 = default;
V SH_1932 = default;
V fallG_1933 = default;
V sheet_1934 = default;
V shB_1935 = default;
V shT_1936 = default;
V stB_1937 = default;
V stT_1938 = default;
V cvIn_1939 = default;
V caus_1940 = default;
V bubs_1941 = default;
V strk_1942 = default;
double nB_1943 = 0;
V blg_1944 = default;
V fng_1945 = default;
V hmp_1946 = default;
V fdr_1947 = default;
V cspr_1948 = default;
double nL_1949 = 0;
V eTop_1950 = default;
V lens_1951 = default;
double cvSfx_1952 = 0;
double cvHit_1953 = 0;
double cvFell_1954 = 0;
double cvIO_1955 = 0;
V cvB_1956 = default;
V cvUpd_1957 = default;
V plumeP_1958 = default;
V shakeOff_1959 = default;
V laugh_1960 = default;
V shakeG_1961 = default;
double DROP_1962 = 0;
V lvlY_1963 = default;
V preScene_1964 = default;
V bigScene_1965 = default;
V boom_1966 = default;
if (_self1820.IsNullish) _self1820 = GlobalV;
crownUpd_1906 = Fn((V _self1967, int _argc1968, V c_1974, V w_1975, V _a1972, V _a1973, V[] _rest1969) => {
MC[] _mc1986 = _mc;
IC[] _ic1985 = _ic;
double up_1976 = 0;
V fall_1977 = default;
double hk_1978 = 0;
double rr_1979 = 0;
double ry_1980 = 0;
double tr_1981 = 0;
V P_1982 = default;
V half_1983 = default;
Tup fr_1984 = default;
if (_self1967.IsNullish) _self1967 = GlobalV;
if ((!(Truthy(GetC(c_1974, "on", ref _ic1985[376]))) || LtN(w_1975, 0D))) {
InvokeC(GetC(c_1974, "b", ref _ic1985[377]), "setAttribute", ref _mc1986[169], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1974, "f", ref _ic1985[378]), "setAttribute", ref _mc1986[170], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1974, "hl", ref _ic1985[379]), "setAttribute", ref _mc1986[171], ((V)("d")), ((V)("")));
return default;
}
up_1976 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1975) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1977 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1975) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1978 = (up_1976 * (1D - (ToNum(fall_1977) * ToNum(fall_1977))));
rr_1979 = (ToNum(GetC(c_1974, "R", ref _ic1985[380])) * ((0.45 + (0.55 * up_1976)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1975) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1980 = (rr_1979 * 0.24);
tr_1981 = (2.5 + (3D * km_1879));
P_1982 = FnTup((V _arrowThis1995, int _argc1987, V a_1993, V h_1994, V _a1991, V _a1992, V[] _rest1988) => {
IC[] _ic1999 = _ic;
double x_1996 = 0;
double y_1997 = 0;
double f_1998 = 0;
x_1996 = (FdLibm.Cos(ToNum(a_1993)) * rr_1979);
y_1997 = (FdLibm.Sin(ToNum(a_1993)) * ry_1980);
f_1998 = (1D + ((0.2 * ToNum(h_1994)) / Max(1D, ToNum(GetC(c_1974, "H", ref _ic1999[381])))));
return new Tup(((V)((LX_1838 + (x_1996 * f_1998)))), ((V)(((WY_1837 + (y_1997 * f_1998)) - ToNum(h_1994)))));
return default;
}, 2, "", true);
if ((GeN(w_1975, 0.42) && !(Truthy(GetC(c_1974, "out", ref _ic1985[382]))))) {
SetC(c_1974, "out", ((V)(1D)), ref _ic1985[383]);
{
double i_2000 = 0;
i_2000 = 0D;
while (true) {
if (!((i_2000 < (2D * ToNum(GetC(c_1974, "n", ref _ic1985[384])))))) break;
double a_2002 = 0;
Tup p_2003 = default;
a_2002 = ((i_2000 / (2D * ToNum(GetC(c_1974, "n", ref _ic1985[385])))) * ToNum(TAU_22));
p_2003 = CallT(P_1982, V.Undef, ((V)(a_2002)), ((V)((ToNum(GetC(c_1974, "H", ref _ic1985[386])) * 0.9))));
Call(spawn_1901, V.Undef, p_2003.Get(0), p_2003.Get(1), ((V)(((FdLibm.Cos(a_2002) * (50D + (140D * km_1879))) * (0.6 + (ToNum(Call(Rq_1891, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1879))) * (0.5 + (ToNum(Call(Rq_1891, V.Undef)) * 0.6))))), ((V)((tr_1981 * 1.1))), ((V)(((WY_1837 + ((FdLibm.Sin(a_2002) * ry_1980) * 1.4)) + 6D))));
i_2000 = (i_2000 + 2D);
}
}
}
if ((hk_1978 < 0.02)) {
InvokeC(GetC(c_1974, "b", ref _ic1985[387]), "setAttribute", ref _mc1986[172], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1974, "f", ref _ic1985[388]), "setAttribute", ref _mc1986[173], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1974, "hl", ref _ic1985[389]), "setAttribute", ref _mc1986[174], ((V)("d")), ((V)("")));
return default;
}
half_1983 = FnTup((V _arrowThis2013, int _argc2004, V a0_2010, V a1_2011, V tips_2012, V _a2009, V[] _rest2005) => {
MC[] _mc2026 = _mc;
IC[] _ic2019 = _ic;
V N_2014 = default;
V @base_2015 = default;
V top_2016 = default;
JsStrBuf tipd_2017 = null;
JsStrBuf d_2018 = null;
N_2014 = GetC(c_1974, "n", ref _ic2019[390]);
@base_2015 = Arr();
top_2016 = Arr();
tipd_2017 = JsStrBuf.Local("");
{
double i_2020 = 0;
i_2020 = 0D;
while (true) {
if (!(Le(((V)(i_2020)), N_2014))) break;
V a_2022 = default;
V spike_2023 = default;
double h_2024 = 0;
V p_2025 = default;
a_2022 = Add(a0_2010, ((V)((((ToNum(a1_2011) - ToNum(a0_2010)) * i_2020) / ToNum(N_2014)))));
spike_2023 = (((i_2020 % 2D) == 0D) ? V.True : V.False);
h_2024 = ((ToNum(GetC(c_1974, "H", ref _ic2019[391])) * hk_1978) * (Truthy(spike_2023) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2020 * 2.7))), GetC(c_1974, "R", ref _ic2019[392]))))))) : 0.5));
PushC(@base_2015, ref _mc2026[175], Call(P_1982, V.Undef, a_2022, ((V)(0D))));
p_2025 = Call(P_1982, V.Undef, a_2022, ((V)(h_2024)));
PushC(top_2016, ref _mc2026[176], p_2025);
if (Truthy((spike_2023 is var _t2027 && !Truthy(_t2027) ? _t2027 : tips_2012))) {
tipd_2017.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2025, 0), ((V)(tr_1981))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2025, 1)) - (tr_1981 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1981)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1981)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1981))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1981)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1981)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1981))))).S(" 0");
}
i_2020++;
}
}
d_2018 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2015, "map", ref _mc2026[177], Fn((V _arrowThis2035, int _argc2028, V p_2034, V _a2031, V _a2032, V _a2033, V[] _rest2029) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2034, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2034, 1))).End()));
}, 1, "", true)), "join", ref _mc2026[178], ((V)("L")))).End());
{
V i_2036 = default;
i_2036 = N_2014;
while (true) {
if (!(GeN(i_2036, 0D))) break;
V p_2038 = default;
p_2038 = GetK(top_2016, i_2036);
if (SEq(i_2036, N_2014)) {
d_2018.S("L").V(Call(r2_20, V.Undef, GetI(p_2038, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2038, 1)));
} else {
V q_2039 = default;
q_2039 = GetK(top_2016, Add(i_2036, ((V)(1D))));
d_2018.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2038, 0), GetI(q_2039, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2038, 1)), ToNum(GetI(q_2039, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2038, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2038, 1)));
}
PostInc(ref i_2036, -1D);
}
}
return new Tup(((V)(string.Concat(d_2018.Str, "Z", tipd_2017.Str))), top_2016);
return default;
}, 3, "", true);
InvokeC(GetC(c_1974, "b", ref _ic1985[393]), "setAttribute", ref _mc1986[179], ((V)("d")), CallT(half_1983, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1978 > 0.5) ? V.True : V.False)).Get(0));
fr_1984 = CallT(half_1983, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1978 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1974, "f", ref _ic1985[394]), "setAttribute", ref _mc1986[180], ((V)("d")), fr_1984.Get(0));
InvokeC(GetC(c_1974, "hl", ref _ic1985[396]), "setAttribute", ref _mc1986[184], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1984.Get(1), "slice", ref _mc1986[181], ((V)(2D)), ((V)((-2D)))), "map", ref _mc1986[182], Fn((V _arrowThis2047, int _argc2040, V p_2046, V _a2043, V _a2044, V _a2045, V[] _rest2041) => {
IC[] _ic2048 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2046, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2046, 1), ((V)(((ToNum(GetC(c_1974, "H", ref _ic2048[395])) * hk_1978) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc1986[183], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1912 = Fn((V _self2049, int _argc2050, V w_2056, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
MC[] _mc2067 = _mc;
double up_2057 = 0;
V fall_2058 = default;
double wob_2059 = 0;
double h_2060 = 0;
double wb_2061 = 0;
double wn_2062 = 0;
double rh_2063 = 0;
if (_self2049.IsNullish) _self2049 = GlobalV;
if (((H2_1883 <= 0D) || LtN(w_2056, 0D))) {
return default;
}
up_2057 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2056) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2058 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2056) - HOLD_1888) + T2_1887) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2059 = ((GtN(w_2056, 0.42) && LtN(w_2056, (HOLD_1888 - T2_1887))) ? (FdLibm.Sin((ToNum(w_2056) * 34D)) * 3D) : 0D);
h_2060 = (((H2_1883 * up_2057) * (1D - (ToNum(fall_2058) * ToNum(fall_2058)))) + wob_2059);
if ((GeN(w_2056, (HOLD_1888 - T2_1887)) && !(NumTruthy(headOut_1910)))) {
double rh_2064 = 0;
headOut_1910 = 1D;
rh_2064 = (WC_1884 * 0.7);
Call(spawn_1901, V.Undef, ((V)(LX_1838)), ((V)(((WY_1837 - H2_1883) + rh_2064))), ((V)(((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1879)))), ((V)(rh_2064)), ((V)((WY_1837 + 4D))));
{
double i_2065 = 0;
i_2065 = 0D;
while (true) {
if (!((i_2065 < (6D + (8D * km_1879))))) break;
Call(spawn_1901, V.Undef, ((V)((LX_1838 + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * WC_1884)))), ((V)(((WY_1837 - H2_1883) + rh_2064))), ((V)(((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * (160D + (200D * km_1879))))), ((V)((-(60D + (ToNum(Call(Rq_1891, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1891, V.Undef)) * 3.5)))), ((V)(((WY_1837 - 10D) + (ToNum(Call(Rq_1891, V.Undef)) * 40D)))));
i_2065++;
}
}
}
if ((h_2060 < 4D)) {
InvokeC(colE_1907, "setAttribute", ref _mc2067[185], ((V)("d")), ((V)("")));
InvokeC(colC_1908, "setAttribute", ref _mc2067[186], ((V)("d")), ((V)("")));
InvokeC(colH_1909, "setAttribute", ref _mc2067[187], ((V)("d")), ((V)("")));
return default;
}
wb_2061 = (WC_1884 * (1.1 + (0.7 * ToNum(fall_2058))));
wn_2062 = ((WC_1884 * 0.56) * (1D - (0.25 * ToNum(fall_2058))));
rh_2063 = (NumTruthy(headOut_1910) ? (wn_2062 * 0.95) : (WC_1884 * 0.7));
InvokeC(colE_1907, "setAttribute", ref _mc2067[188], ((V)("d")), Call(colD_1911, V.Undef, ((V)(h_2060)), ((V)(wb_2061)), ((V)(wn_2062)), ((V)(rh_2063)), ((V)(0D))));
InvokeC(colC_1908, "setAttribute", ref _mc2067[189], ((V)("d")), Call(colD_1911, V.Undef, ((V)((h_2060 * 0.92))), ((V)((wb_2061 * 0.4))), ((V)((wn_2062 * 0.38))), ((V)((rh_2063 * 0.42))), ((V)(((-wn_2062) * 0.2)))));
InvokeC(colH_1909, "setAttribute", ref _mc2067[190], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1838 - (wn_2062 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1837 - (h_2060 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1838 - (wn_2062 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1837 - h_2060) + (rh_2063 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1914 = Fn((V _self2068, int _argc2069, V u_2075, V dt_2076, V _a2073, V _a2074, V[] _rest2070) => {
MC[] _mc2080 = _mc;
IC[] _ic2081 = _ic;
double w_2077 = 0;
V fo_2078 = default;
double fs_2079 = 0;
if (_self2068.IsNullish) _self2068 = GlobalV;
w_2077 = (ToNum(u_2075) - HSTOP_1880);
su_1903 = u_2075;
fo_2078 = (LtN(u_2075, HSTOP_1880) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2075) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2079 = (((0.35 + (0.65 * ToNum(fo_2078))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2077 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1879)));
InvokeC(foam_1895, "setAttribute", ref _mc2080[191], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1838).S(" ").N((WY_1837 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2079)))).S(")").End())));
InvokeC(foam_1895, "setAttribute", ref _mc2080[192], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2078) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2077 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
Call(at_1872, V.Undef, foamPatch_1896, ((V)(LX_1838)), ((V)((WY_1837 + 2D))), ((V)(((0.4 + (0.6 * km_1879)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2077 / 0.4))), ((V)(0.01)), ((V)(1D))))))), ((V)((((9D + (12D * km_1879)) / 21D) * ToNum(Call(cl_18, V.Undef, ((V)((w_2077 / 0.4))), ((V)(0.01)), ((V)(1D))))))));
InvokeC(foamPatch_1896, "setAttribute", ref _mc2080[193], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2077 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2077 > 0D) ? 1D : 0D))))));
if ((w_2077 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_833, "fan", ref _ic2081[397])))) {
double n_2082 = 0;
SetC(st_833, "fan", ((V)(1D)), ref _ic2081[398]);
n_2082 = Round((10D + (40D * km_1879)));
{
double i_2083 = 0;
i_2083 = 0D;
while (true) {
if (!((i_2083 < n_2082))) break;
double a_2085 = 0;
double sp_2086 = 0;
a_2085 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 2.3));
sp_2086 = ((150D + (380D * km_1879)) * (0.4 + (ToNum(Call(Rq_1891, V.Undef)) * 0.8)));
Call(spawn_1901, V.Undef, ((V)((LX_1838 + (FdLibm.Cos(a_2085) * 12D)))), ((V)((WY_1837 - 6D))), ((V)((FdLibm.Cos(a_2085) * sp_2086))), ((V)((FdLibm.Sin(a_2085) * sp_2086))), ((V)((2.5 + (ToNum(Call(Rq_1891, V.Undef)) * (3D + (4D * km_1879)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2085) * sp_2086)) > 220D) ? ((WY_1837 + 50D) + (ToNum(Call(Rq_1891, V.Undef)) * 90D)) : ((WY_1837 - 12D) + (ToNum(Call(Rq_1891, V.Undef)) * 36D))))));
i_2083++;
}
}
}
InvokeC(crowns_1905, "forEach", ref _mc2080[194], Fn((V _arrowThis2094, int _argc2087, V c_2093, V _a2090, V _a2091, V _a2092, V[] _rest2088) => {
IC[] _ic2095 = _ic;
return Call(crownUpd_1906, V.Undef, c_2093, ((V)(((w_2077 - ToNum(GetC(c_2093, "t0", ref _ic2095[399]))) * ToNum((GetC(c_2093, "sp", ref _ic2095[400]) is var _t2096 && Truthy(_t2096) ? _t2096 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1912, V.Undef, ((V)((w_2077 - T2_1887))));
InvokeC(srings_1897, "forEach", ref _mc2080[196], Fn((V _arrowThis2104, int _argc2097, V r_2103, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
MC[] _mc2108 = _mc;
IC[] _ic2107 = _ic;
double q_2105 = 0;
double rr_2106 = 0;
q_2105 = (w_2077 - ToNum(GetC(r_2103, "d0", ref _ic2107[401])));
if (((q_2105 < 0D) || (GtN(GetC(r_2103, "d0", ref _ic2107[402]), 0.5) && (H2_1883 <= 0D)))) {
return default;
}
rr_2106 = (14D + ((((RX_1833 - IR_1836) - 24D) * (1D - FdLibm.Exp(((-q_2105) * 2.2)))) * (GtN(GetC(r_2103, "d0", ref _ic2107[403]), 0.5) ? 0.7 : 1D)));
Call(at_1872, V.Undef, GetC(r_2103, "e", ref _ic2107[404]), ((V)(LX_1838)), ((V)((WY_1837 + 2D))), ((V)((rr_2106 / 140D))), ((V)((rr_2106 / 140D))));
InvokeC(GetC(r_2103, "e", ref _ic2107[405]), "setAttribute", ref _mc2108[195], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2105 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
{
foreach (V _k2109 in new JsIter(drops_1900)) {
V q_2110 = default;
q_2110 = _k2109;
double sp_2111 = 0;
double sx_2112 = 0;
if (!(Truthy(GetC(q_2110, "on", ref _ic2081[406])))) {
continue;
}
OpSetC(q_2110, "vy", 0, ((V)((900D * ToNum(dt_2076)))), ref _ic2081[407]);
OpSetC(q_2110, "x", 0, ((V)((ToNum(GetC(q_2110, "vx", ref _ic2081[408])) * ToNum(dt_2076)))), ref _ic2081[409]);
OpSetC(q_2110, "y", 0, ((V)((ToNum(GetC(q_2110, "vy", ref _ic2081[410])) * ToNum(dt_2076)))), ref _ic2081[411]);
if ((GtN(GetC(q_2110, "vy", ref _ic2081[412]), 0D) && Ge(GetC(q_2110, "y", ref _ic2081[413]), GetC(q_2110, "ly", ref _ic2081[414])))) {
SetC(q_2110, "on", ((V)(0D)), ref _ic2081[415]);
SetC(GetC(GetC(q_2110, "g", ref _ic2081[416]), "style", ref _ic2081[417]), "display", ((V)("none")), ref _ic2081[418]);
if (!(Truthy(GetC(q_2110, "ns", ref _ic2081[419])))) {
Call(land_1904, V.Undef, GetC(q_2110, "x", ref _ic2081[420]), GetC(q_2110, "ly", ref _ic2081[421]));
}
continue;
}
sp_2111 = Hypot(ToNum(GetC(q_2110, "vx", ref _ic2081[422])), ToNum(GetC(q_2110, "vy", ref _ic2081[423])));
sx_2112 = (1D + Min(0.7, (sp_2111 / 1000D)));
InvokeC(GetC(q_2110, "g", ref _ic2081[428]), "setAttribute", ref _mc2080[197], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2110, "x", ref _ic2081[424]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2110, "y", ref _ic2081[425]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2110, "vy", ref _ic2081[426])), ToNum(GetC(q_2110, "vx", ref _ic2081[427]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2112)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2112))))).S(")").End())));
}
}
InvokeC(minis_1898, "forEach", ref _mc2080[200], Fn((V _arrowThis2120, int _argc2113, V o_2119, V _a2116, V _a2117, V _a2118, V[] _rest2114) => {
MC[] _mc2123 = _mc;
IC[] _ic2122 = _ic;
double q_2121 = 0;
q_2121 = (ToNum(su_1903) - ToNum(GetC(o_2119, "t0", ref _ic2122[429])));
if ((q_2121 > 0.6)) {
if ((q_2121 < 0.7)) {
InvokeC(GetC(o_2119, "e", ref _ic2122[430]), "setAttribute", ref _mc2123[198], ((V)("opacity")), ((V)(0D)));
}
return default;
}
{
double z_2124 = 0;
z_2124 = ((3D + ((20D * Max(0D, q_2121)) / 0.6)) / 23D);
Call(at_1872, V.Undef, GetC(o_2119, "e", ref _ic2122[431]), GetC(o_2119, "x", ref _ic2122[432]), GetC(o_2119, "y", ref _ic2122[433]), ((V)(z_2124)), ((V)(z_2124)));
}
InvokeC(GetC(o_2119, "e", ref _ic2122[434]), "setAttribute", ref _mc2123[199], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2121 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1899, "forEach", ref _mc2080[203], Fn((V _arrowThis2132, int _argc2125, V o_2131, V _a2128, V _a2129, V _a2130, V[] _rest2126) => {
MC[] _mc2136 = _mc;
IC[] _ic2135 = _ic;
double q_2133 = 0;
V g_2134 = default;
q_2133 = (ToNum(su_1903) - ToNum(GetC(o_2131, "t0", ref _ic2135[435])));
if ((q_2133 > 1.2)) {
if ((q_2133 < 1.3)) {
InvokeC(GetC(o_2131, "e", ref _ic2135[436]), "setAttribute", ref _mc2136[201], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2134 = Call(cl_18, V.Undef, ((V)((q_2133 / 0.08))), ((V)(0.1)), ((V)(1D)));
Call(at_1872, V.Undef, GetC(o_2131, "e", ref _ic2135[437]), GetC(o_2131, "x", ref _ic2135[438]), GetC(o_2131, "y", ref _ic2135[439]), g_2134, g_2134);
InvokeC(GetC(o_2131, "e", ref _ic2135[440]), "setAttribute", ref _mc2136[202], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2133 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1957, V.Undef, ((V)(w_2077)), dt_2076);
if (Truthy(bow_1913)) {
InvokeC(bow_1913, "setAttribute", ref _mc2080[204], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2077 - ((CV_1885 >= 1D) ? CD_1922 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1957 = Fn((V _self2137, int _argc2138, V w_2144, V dt_2145, V _a2142, V _a2143, V[] _rest2139) => {
MC[] _mc2156 = _mc;
IC[] _ic2155 = _ic;
double tau_2146 = 0;
V put_2147 = default;
double inO_2148 = 0;
if (_self2137.IsNullish) _self2137 = GlobalV;
{
foreach (V _k2149 in new JsIter(lens_1951)) {
V q_2150 = default;
q_2150 = _k2149;
double tau_2151 = 0;
double s_2152 = 0;
double sc_2153 = 0;
V lo_2154 = default;
tau_2151 = (ToNum(w_2144) - ToNum(GetC(q_2150, "ta", ref _ic2155[441])));
if ((tau_2151 < 0D)) {
continue;
}
if (Gt(((V)(tau_2151)), GetC(q_2150, "life", ref _ic2155[442]))) {
if (!(Truthy(GetC(q_2150, "gone", ref _ic2155[443])))) {
SetC(q_2150, "gone", ((V)(1D)), ref _ic2155[444]);
InvokeC(GetC(q_2150, "g", ref _ic2155[445]), "setAttribute", ref _mc2156[205], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(q_2150, "tr", ref _ic2155[446]), "setAttribute", ref _mc2156[206], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2152 = ((ToNum(GetC(q_2150, "v0", ref _ic2155[447])) * tau_2151) + (((0.5 * ToNum(GetC(q_2150, "a", ref _ic2155[448]))) * tau_2151) * tau_2151));
sc_2153 = ((tau_2151 < 0.08) ? (1.25 - ((0.25 * tau_2151) / 0.08)) : 1D);
InvokeC(GetC(q_2150, "g", ref _ic2155[452]), "setAttribute", ref _mc2156[207], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2150, "x", ref _ic2155[449]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2151 * 5D))), GetC(q_2150, "ph", ref _ic2155[450])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2150, "y0", ref _ic2155[451]), ((V)(s_2152))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2153)))).S(")").End())));
lo_2154 = Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2150, "life", ref _ic2155[453])) - tau_2151) / 0.35))), ((V)(0D)), ((V)(1D))));
InvokeC(GetC(q_2150, "g", ref _ic2155[454]), "setAttribute", ref _mc2156[208], ((V)("opacity")), lo_2154);
Call(at_1872, V.Undef, GetC(q_2150, "tr", ref _ic2155[455]), Add(GetC(q_2150, "x", ref _ic2155[456]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2151 * 5D))), GetC(q_2150, "ph", ref _ic2155[457])))))))), Add(GetC(q_2150, "y0", ref _ic2155[458]), ((V)(s_2152))), ((V)(sc_2153)), ((V)((sc_2153 * Max(0.01, (Min(s_2152, 90D) / 90D))))));
InvokeC(GetC(q_2150, "tr", ref _ic2155[459]), "setAttribute", ref _mc2156[209], ((V)("opacity")), lo_2154);
}
}
if ((CV_1885 <= 0D)) {
return default;
}
if ((LtN(w_2144, CR0_1918) || GtN(w_2144, (CD_1922 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1925, "style", ref _ic2155[460]), "display", ref _ic2155[461]), "none")) {
SetC(GetC(cvG_1925, "style", ref _ic2155[462]), "display", ((V)("none")), ref _ic2155[463]);
}
return default;
}
SetC(GetC(cvG_1925, "style", ref _ic2155[464]), "display", ((V)("")), ref _ic2155[465]);
if (!(NumTruthy(cvSfx_1952))) {
cvSfx_1952 = 1D;
InvokeC(SFX_21, "splash", ref _mc2156[210]);
}
if (((!(NumTruthy(cvHit_1953)) && GeN(w_2144, CR1_1919)) && (CV_1885 > 0D))) {
cvHit_1953 = 1D;
InvokeC(SFX_21, "splash", ref _mc2156[211]);
}
tau_2146 = (ToNum(w_2144) - U0_1915);
put_2147 = Fn((V _arrowThis2166, int _argc2157, V e_2163, V y_2164, V on_2165, V _a2162, V[] _rest2158) => {
MC[] _mc2167 = _mc;
if (Truthy(on_2165)) {
Call(at_1872, V.Undef, e_2163, ((V)(0D)), y_2164, ((V)(1D)), ((V)(1D)));
}
InvokeC(e_2163, "setAttribute", ref _mc2167[212], ((V)("opacity")), ((V)((Truthy(on_2165) ? 1D : 0D))));
return default;
}, 3, "", true);
if (LtN(w_2144, F0_1916)) {
V xt_2168 = default;
V xb_2169 = default;
double yT_2170 = 0;
double yB_2171 = 0;
double wb0_2172 = 0;
double wb_2173 = 0;
double wt_2174 = 0;
V body_2175 = default;
V foam_2176 = default;
V light_2177 = default;
xt_2168 = Call(cl_18, V.Undef, ((V)((tau_2146 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2169 = Call(cl_18, V.Undef, ((V)(((tau_2146 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2170 = (WY_1837 - (((WY_1837 + (0.6 * ToNum(H_740))) * ToNum(xt_2168)) * (1.6 - (0.6 * ToNum(xt_2168)))));
yB_2171 = (WY_1837 - (((WY_1837 + (0.25 * ToNum(H_740))) * ToNum(xb_2169)) * (1.4 - (0.4 * ToNum(xb_2169)))));
wb0_2172 = (150D * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2146 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2173 = (wb0_2172 * (1D - (0.55 * ToNum(xb_2169))));
wt_2174 = (wb0_2172 * (1.15 + (1.9 * ToNum(xt_2168))));
body_2175 = ((V)(""));
foam_2176 = ((V)(""));
light_2177 = ((V)(""));
if ((((yB_2171 + 50D) > 0D) && ((yB_2171 - yT_2170) > 2D))) {
V P_2178 = default;
P_2178 = Call(plumeP_1958, V.Undef, ((V)(yT_2170)), ((V)(yB_2171)), ((V)(wb_2173)), ((V)(wt_2174)), w_2144, (LeN(xb_2169, 0D) ? V.True : V.False));
body_2175 = GetI(P_2178, 0);
foam_2176 = GetI(P_2178, 1);
light_2177 = GetI(Call(plumeP_1958, V.Undef, ((V)((yT_2170 + (0.14 * (yB_2171 - yT_2170))))), ((V)(yB_2171)), ((V)((wb_2173 * 0.5))), ((V)((wt_2174 * 0.58))), Add(w_2144, ((V)(1.7))), (LeN(xb_2169, 0D) ? V.True : V.False)), 0);
Object_assign(cvB_1956, Lit(ref _sh[50], _ln[50], ((V)(wt_2174)), ((V)(yT_2170))));
} else {
SetC(cvB_1956, "top", ((V)((-999D))), ref _ic2155[466]);
}
InvokeC(cvBody_1928, "setAttribute", ref _mc2156[213], ((V)("d")), body_2175);
InvokeC(cvEdge_1931, "setAttribute", ref _mc2156[214], ((V)("d")), body_2175);
InvokeC(cvFoam_1930, "setAttribute", ref _mc2156[215], ((V)("d")), foam_2176);
InvokeC(cvLight_1929, "setAttribute", ref _mc2156[216], ((V)("d")), light_2177);
} else {
V q_2179 = default;
V qd_2180 = default;
V yB_2181 = default;
V yT_2182 = default;
SetC(cvB_1956, "top", ((V)((-999D))), ref _ic2155[467]);
if (!(NumTruthy(cvFell_1954))) {
cvFell_1954 = 1D;
SetC(GetC(plG_1927, "style", ref _ic2155[468]), "display", ((V)("none")), ref _ic2155[469]);
}
q_2179 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2144) - F0_1916) / (F1_1917 - F0_1916)))), ((V)(0D)), ((V)(1D)));
qd_2180 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2144) - CH_1921) / (CD_1922 - CH_1921)))), ((V)(0D)), ((V)(1D)));
yB_2181 = (LtN(w_2144, F1_1917) ? ((V)(((-70D) + (ToNum(Add(H_740, ((V)(140D)))) * ((0.35 * ToNum(q_2179)) + ((0.65 * ToNum(q_2179)) * ToNum(q_2179))))))) : Add(Add(H_740, ((V)(70D))), ((V)((100D * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(w_2144) - F1_1917) / (CH_1921 - F1_1917)))), ((V)(0D)), ((V)(1D)))))))));
yT_2182 = Call(lerp_19, V.Undef, ((V)(CTOP_1923)), Add(H_740, ((V)(110D))), ((V)((ToNum(qd_2180) * ToNum(qd_2180)))));
Call(put_2147, V.Undef, shB_1935, yB_2181, (LtN(w_2144, CH_1921) ? V.True : V.False));
Call(put_2147, V.Undef, stB_1937, yB_2181, (LtN(w_2144, F1_1917) ? V.True : V.False));
Call(put_2147, V.Undef, shT_1936, yT_2182, (GeN(w_2144, CH_1921) ? V.True : V.False));
Call(put_2147, V.Undef, stT_1938, yT_2182, (GeN(w_2144, CH_1921) ? V.True : V.False));
}
inO_2148 = (ToNum(Call(cl_18, V.Undef, ((V)((((ToNum(w_2144) - F1_1917) + 0.05) / 0.06))), ((V)(0D)), ((V)(1D)))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (((ToNum(w_2144) - CH_1921) - 0.06) / 0.14)))), ((V)(0D)), ((V)(1D)))));
InvokeC(fdr_1947, "forEach", ref _mc2156[218], Fn((V _arrowThis2190, int _argc2183, V q_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
MC[] _mc2194 = _mc;
IC[] _ic2193 = _ic;
double ta_2191 = 0;
double y_2192 = 0;
ta_2191 = (ToNum(w_2144) - ToNum(GetC(q_2189, "t0", ref _ic2193[470])));
if (((ta_2191 < 0D) || GtN(w_2144, (F1_1917 + 0.02)))) {
if (Truthy(GetC(q_2189, "on", ref _ic2193[471]))) {
SetC(q_2189, "on", ((V)(0D)), ref _ic2193[472]);
SetC(GetC(GetC(q_2189, "g", ref _ic2193[473]), "style", ref _ic2193[474]), "display", ((V)("none")), ref _ic2193[475]);
}
return default;
}
y_2192 = (((-20D) + (ToNum(GetC(q_2189, "v", ref _ic2193[476])) * ta_2191)) + ((700D * ta_2191) * ta_2191));
if (Gt(((V)(y_2192)), Add(H_740, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2189, "on", ref _ic2193[477])))) {
SetC(q_2189, "on", ((V)(1D)), ref _ic2193[478]);
SetC(GetC(GetC(q_2189, "g", ref _ic2193[479]), "style", ref _ic2193[480]), "display", ((V)("")), ref _ic2193[481]);
}
InvokeC(GetC(q_2189, "g", ref _ic2193[483]), "setAttribute", ref _mc2194[217], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2189, "x", ref _ic2193[482]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2192)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2191 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
if (((inO_2148 > 0D) || (cvIO_1955 > 0D))) {
cvIO_1955 = inO_2148;
InvokeC(caus_1940, "forEach", ref _mc2156[220], Fn((V _arrowThis2202, int _argc2195, V c_2201, V _a2198, V _a2199, V _a2200, V[] _rest2196) => {
MC[] _mc2204 = _mc;
IC[] _ic2203 = _ic;
OpSetC(c_2201, "x", 0, ((V)((ToNum(GetC(c_2201, "vx", ref _ic2203[484])) * ToNum(dt_2145)))), ref _ic2203[485]);
if (LtN(GetC(c_2201, "x", ref _ic2203[486]), (-120D))) {
OpSetC(c_2201, "x", 0, Add(W_739, ((V)(240D))), ref _ic2203[487]);
}
if (Gt(GetC(c_2201, "x", ref _ic2203[488]), Add(W_739, ((V)(120D))))) {
OpSetC(c_2201, "x", 1, Add(W_739, ((V)(240D))), ref _ic2203[489]);
}
Call(at_1872, V.Undef, GetC(c_2201, "e", ref _ic2203[490]), GetC(c_2201, "x", ref _ic2203[491]), Add(GetC(c_2201, "y", ref _ic2203[492]), ((V)((6D * FdLibm.Sin(((ToNum(w_2144) * 3D) + (ToNum(GetC(c_2201, "x", ref _ic2203[493])) * 0.01))))))), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(c_2201, "e", ref _ic2203[494]), "setAttribute", ref _mc2204[219], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.3 * inO_2148)))));
return default;
}, 1, "", true));
InvokeC(bubs_1941, "forEach", ref _mc2156[222], Fn((V _arrowThis2212, int _argc2205, V b_2211, V _a2208, V _a2209, V _a2210, V[] _rest2206) => {
MC[] _mc2214 = _mc;
IC[] _ic2213 = _ic;
OpSetC(b_2211, "y", 0, ((V)((ToNum(GetC(b_2211, "vy", ref _ic2213[495])) * ToNum(dt_2145)))), ref _ic2213[496]);
if (LtN(GetC(b_2211, "y", ref _ic2213[497]), (-20D))) {
OpSetC(b_2211, "y", 0, Add(H_740, ((V)(60D))), ref _ic2213[498]);
}
Call(at_1872, V.Undef, GetC(b_2211, "e", ref _ic2213[499]), Add(GetC(b_2211, "x", ref _ic2213[500]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2144) * 7D))), GetC(b_2211, "ph", ref _ic2213[501])))))))), GetC(b_2211, "y", ref _ic2213[502]), ((V)(1D)), ((V)(1D)));
InvokeC(GetC(b_2211, "e", ref _ic2213[503]), "setAttribute", ref _mc2214[221], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(inO_2148))));
return default;
}, 1, "", true));
InvokeC(strk_1942, "forEach", ref _mc2156[224], Fn((V _arrowThis2222, int _argc2215, V s_2221, V _a2218, V _a2219, V _a2220, V[] _rest2216) => {
MC[] _mc2226 = _mc;
IC[] _ic2225 = _ic;
V fl_2223 = default;
V L_2224 = default;
fl_2223 = (LtN(w_2144, (F1_1917 + 0.08)) ? V.True : V.False);
L_2224 = (Truthy(fl_2223) ? ((V)((ToNum(GetC(s_2221, "l", ref _ic2225[504])) * 1.8))) : GetC(s_2221, "l", ref _ic2225[505]));
OpSetC(s_2221, "y", 0, ((V)(((Truthy(fl_2223) ? 1100D : (-90D)) * ToNum(dt_2145)))), ref _ic2225[506]);
if (LtN(GetC(s_2221, "y", ref _ic2225[507]), ((-ToNum(GetC(s_2221, "l", ref _ic2225[508]))) * 2D))) {
OpSetC(s_2221, "y", 0, Add(H_740, ((V)((ToNum(GetC(s_2221, "l", ref _ic2225[509])) * 4D)))), ref _ic2225[510]);
}
if (Gt(GetC(s_2221, "y", ref _ic2225[511]), Add(H_740, GetC(s_2221, "l", ref _ic2225[512])))) {
OpSetC(s_2221, "y", 1, Add(H_740, ((V)((ToNum(GetC(s_2221, "l", ref _ic2225[513])) * 4D)))), ref _ic2225[514]);
}
Call(at_1872, V.Undef, GetC(s_2221, "e", ref _ic2225[515]), GetC(s_2221, "x", ref _ic2225[516]), GetC(s_2221, "y", ref _ic2225[517]), ((V)(1D)), ((V)((ToNum(L_2224) / 100D))));
InvokeC(GetC(s_2221, "e", ref _ic2225[518]), "setAttribute", ref _mc2226[223], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.45 * inO_2148)))));
return default;
}, 1, "", true));
}
InvokeC(cspr_1948, "forEach", ref _mc2156[227], Fn((V _arrowThis2235, int _argc2227, V q_2233, V i_2234, V _a2231, V _a2232, V[] _rest2228) => {
MC[] _mc2240 = _mc;
IC[] _ic2237 = _ic;
double tl_2236 = 0;
tl_2236 = ((U0_1915 + 0.03) + ((0.2 * ToNum(i_2234)) / ToNum(GetLen(cspr_1948))));
if ((((!(Truthy(GetC(q_2233, "on", ref _ic2237[519]))) && LtN(w_2144, F0_1916)) && GtN(GetC(cvB_1956, "top", ref _ic2237[520]), (-10D))) && GeN(w_2144, tl_2236))) {
double x_2238 = 0;
x_2238 = (PX_1831 + ((((ToNum(Call(Rq_1891, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1956, "bw", ref _ic2237[521]))) * 0.9));
Object_assign(q_2233, Lit(ref _sh[51], _ln[51], ((V)(1D)), w_2144, ((V)(x_2238)), ((V)((ToNum(GetC(cvB_1956, "top", ref _ic2237[522])) - 6D))), ((V)((((x_2238 - PX_1831) * 1.4) + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1891, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2233, "on", ref _ic2237[523]), 1D)) {
double g_2239 = 0;
OpSetC(q_2233, "vy", 0, ((V)((900D * ToNum(dt_2145)))), ref _ic2237[524]);
OpSetC(q_2233, "x", 0, ((V)((ToNum(GetC(q_2233, "vx", ref _ic2237[525])) * ToNum(dt_2145)))), ref _ic2237[526]);
OpSetC(q_2233, "y", 0, ((V)((ToNum(GetC(q_2233, "vy", ref _ic2237[527])) * ToNum(dt_2145)))), ref _ic2237[528]);
g_2239 = (1D + ((ToNum(w_2144) - ToNum(GetC(q_2233, "t0", ref _ic2237[529]))) * 2D));
if ((((ToNum(w_2144) - ToNum(GetC(q_2233, "t0", ref _ic2237[530]))) > 0.7) || Gt(GetC(q_2233, "y", ref _ic2237[531]), Add(H_740, ((V)(30D)))))) {
SetC(q_2233, "on", ((V)(2D)), ref _ic2237[532]);
InvokeC(GetC(q_2233, "e", ref _ic2237[533]), "setAttribute", ref _mc2240[225], ((V)("opacity")), ((V)(0D)));
} else {
Call(at_1872, V.Undef, GetC(q_2233, "e", ref _ic2237[534]), GetC(q_2233, "x", ref _ic2237[535]), GetC(q_2233, "y", ref _ic2237[536]), ((V)(g_2239)), ((V)(g_2239)));
InvokeC(GetC(q_2233, "e", ref _ic2237[537]), "setAttribute", ref _mc2240[226], ((V)("opacity")), ((V)(1D)));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1958 = FnTup((V _self2241, int _argc2242, V yT_2248, V yB_2249, V wb_2250, V wt_2251, V[] _rest2243) => {
MC[] _mc2273 = _mc;
V P_2254 = default;
V C_2255 = default;
double hg_2256 = 0;
V hw_2257 = default;
V mid_2258 = default;
V N_2259 = default;
JsStrBuf d_2260 = null;
JsStrBuf f_2261 = null;
V w_2252 = default;
V att_2253 = default;
if (_self2241.IsNullish) _self2241 = GlobalV;
w_2252 = (_argc2242 > 4 ? _rest2243[0] : V.Undef);
att_2253 = (_argc2242 > 5 ? _rest2243[1] : V.Undef);
P_2254 = Arr();
C_2255 = Arr();
hg_2256 = Max(1D, (ToNum(yB_2249) - ToNum(yT_2248)));
hw_2257 = Fn((V _arrowThis2269, int _argc2262, V s_2268, V _a2265, V _a2266, V _a2267, V[] _rest2263) => {
return Add(Add(wb_2250, ((V)(((ToNum(wt_2251) - ToNum(wb_2250)) * Pow(ToNum(s_2268), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2268) * 8D) + (ToNum(w_2252) * 13D)))))));
}, 1, "", true);
{
double i_2270 = 0;
i_2270 = 0D;
while (true) {
if (!((i_2270 <= 12D))) break;
double a_2272 = 0;
a_2272 = ((i_2270 / 12D) * System.Math.PI);
PushC(P_2254, ref _mc2273[228], Arr(((V)((PX_1831 + (FdLibm.Cos(a_2272) * ToNum(wb_2250))))), Add(yB_2249, ((V)((FdLibm.Sin(a_2272) * (Truthy(att_2253) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2270 * 1.7) + (ToNum(w_2252) * 6D)))))))))))));
i_2270++;
}
}
{
double i_2274 = 0;
i_2274 = 1D;
while (true) {
if (!((i_2274 <= 8D))) break;
PushC(P_2254, ref _mc2273[229], Arr(((V)((PX_1831 - ToNum(Call(hw_2257, V.Undef, ((V)((i_2274 / 8D)))))))), ((V)((ToNum(yB_2249) - ((hg_2256 * i_2274) / 8D))))));
i_2274++;
}
}
{
double i_2276 = 0;
i_2276 = 0D;
while (true) {
if (!((i_2276 <= 30D))) break;
double u_2278 = 0;
double lump_2279 = 0;
double pt_2280 = 0;
V p_2281 = default;
u_2278 = (i_2276 / 30D);
lump_2279 = System.Math.Abs(FdLibm.Sin((((u_2278 * System.Math.PI) * 4.5) + (ToNum(w_2252) * 2.2))));
pt_2280 = Pow((1D - lump_2279), 10D);
p_2281 = Arr(((V)((PX_1831 + ((((u_2278 * 2D) - 1D) * ToNum(Call(hw_2257, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2248) - (12D * FdLibm.Sin((u_2278 * System.Math.PI)))) - (20D * lump_2279)) - (26D * pt_2280)))));
PushC(P_2254, ref _mc2273[230], p_2281);
PushC(C_2255, ref _mc2273[231], p_2281);
i_2276++;
}
}
{
double i_2282 = 0;
i_2282 = 8D;
while (true) {
if (!((i_2282 >= 1D))) break;
PushC(P_2254, ref _mc2273[232], Arr(Add(((V)(PX_1831)), Call(hw_2257, V.Undef, ((V)((i_2282 / 8D))))), ((V)((ToNum(yB_2249) - ((hg_2256 * i_2282) / 8D))))));
i_2282--;
}
}
mid_2258 = Fn((V _arrowThis2292, int _argc2284, V p_2290, V q_2291, V _a2288, V _a2289, V[] _rest2285) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2290, 0), GetI(q_2291, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2290, 1), GetI(q_2291, 1))) / 2D))))).End()));
}, 2, "", true);
N_2259 = GetLen(P_2254);
d_2260 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2258, V.Undef, GetI(P_2254, 0), GetI(P_2254, 1))).End());
{
double i_2293 = 0;
i_2293 = 1D;
while (true) {
if (!(Le(((V)(i_2293)), N_2259))) break;
V p_2295 = default;
p_2295 = GetIdx(P_2254, (i_2293 % ToNum(N_2259)));
d_2260.S("Q").V(Call(r2_20, V.Undef, GetI(p_2295, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2295, 1))).S(" ").V(Call(mid_2258, V.Undef, p_2295, GetIdx(P_2254, ((i_2293 + 1D) % ToNum(N_2259)))));
i_2293++;
}
}
f_2261 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2255, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2255, 0), 1))).End());
{
double i_2296 = 0;
i_2296 = 1D;
while (true) {
if (!((i_2296 < (ToNum(GetLen(C_2255)) - 1D)))) break;
f_2261.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2255, i_2296), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2255, i_2296), 1))).S(" ").V(Call(mid_2258, V.Undef, GetIdx(C_2255, i_2296), GetIdx(C_2255, (i_2296 + 1D))));
i_2296++;
}
}
return new Tup(((V)(string.Concat(d_2260.Str, "Z"))), ((V)(f_2261.Str)));
return default;
}, 6, "plumeP", false);
preScene_1964 = Fn((V _self2298, int _argc2299, V LV_2305, V _a2302, V _a2303, V _a2304, V[] _rest2300) => {
MC[] _mc2326 = _mc;
IC[] _ic2325 = _ic;
V G_2306 = default;
V BG_2307 = default;
V shad_2308 = default;
V fl_2309 = default;
V fr2_2310 = default;
V pins_2311 = default;
V bEl_2312 = default;
V bR_2313 = default;
V hand_2314 = default;
V ball_2315 = default;
double tossN_2316 = 0;
double s1_2317 = 0;
V committed_2318 = default;
V mk_2319 = default;
V notes_2320 = default;
double noteN_2321 = 0;
double noteT_2322 = 0;
double splT_2323 = 0;
V eo_2324 = default;
if (_self2298.IsNullish) _self2298 = GlobalV;
G_2306 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
BG_2307 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_764, "insertBefore", ref _mc2326[233], BG_2307, GetC(scF_764, "firstChild", ref _ic2325[538]));
shad_2308 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[52], _ln[52], ((V)(49D)), ((V)(10D)), ((V)("#0b3a78")), ((V)(0D))), scB_756);
fl_2309 = InvokeC(friends_828, "find", ref _mc2326[234], Fn((V _arrowThis2334, int _argc2327, V f_2333, V _a2330, V _a2331, V _a2332, V[] _rest2328) => {
IC[] _ic2335 = _ic;
return ((!(Truthy(GetC(f_2333, "in", ref _ic2335[539]))) && LtN(GetC(f_2333, "side", ref _ic2335[540]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2310 = InvokeC(friends_828, "find", ref _mc2326[235], Fn((V _arrowThis2343, int _argc2336, V f_2342, V _a2339, V _a2340, V _a2341, V[] _rest2337) => {
IC[] _ic2344 = _ic;
return ((!(Truthy(GetC(f_2342, "in", ref _ic2344[541]))) && GtN(GetC(f_2342, "side", ref _ic2344[542]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2311 = InvokeC(friends_828, "filter", ref _mc2326[236], Fn((V _arrowThis2352, int _argc2345, V f_2351, V _a2348, V _a2349, V _a2350, V[] _rest2346) => {
IC[] _ic2353 = _ic;
return GetC(f_2351, "in", ref _ic2353[543]);
}, 1, "", true));
bEl_2312 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2307);
SetC(bEl_2312, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2325[544]);
bR_2313 = InvokeC(bEl_2312, "querySelector", ref _mc2326[237], ((V)(".ygsBr")));
hand_2314 = FnTup((V _arrowThis2361, int _argc2354, V f_2360, V _a2357, V _a2358, V _a2359, V[] _rest2355) => {
IC[] _ic2362 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2360, "x", ref _ic2362[545]), (GetC(f_2360, "rdx", ref _ic2362[546]) is var _t2363 && Truthy(_t2363) ? _t2363 : ((V)(0D))))) - (4D * ToNum(GetC(f_2360, "side", ref _ic2362[547])))))), ((V)((ToNum(GetC(f_2360, "y", ref _ic2362[548])) - 116D))));
}, 1, "", true);
ball_2315 = Lit(ref _sh[53], _ln[53], ((V)("held")), fl_2309, ((V)(0D)), fl_2309, fr2_2310, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2316 = 0D;
s1_2317 = 0D;
committed_2318 = (false ? V.True : V.False);
mk_2319 = Fn((V _arrowThis2372, int _argc2364, V txt_2370, V col_2371, V _a2368, V _a2369, V[] _rest2365) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2371).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2370).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_828, "forEach", ref _mc2326[238], Fn((V _arrowThis2380, int _argc2373, V fr_2379, V _a2376, V _a2377, V _a2378, V[] _rest2374) => {
IC[] _ic2381 = _ic;
SetC(fr_2379, "rdx", ((V)(0D)), ref _ic2381[549]);
SetC(fr_2379, "yw", ((V)((Truthy(GetC(fr_2379, "in", ref _ic2381[551])) ? 0D : (LtN(GetC(fr_2379, "side", ref _ic2381[550]), 0D) ? 22D : (-22D))))), ref _ic2381[552]);
SetC(fr_2379, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)(0D))), G_2306), ref _ic2381[553]);
SetC(GetC(fr_2379, "mk", ref _ic2381[554]), "innerHTML", (SEqN(LV_2305, 2D) ? Call(mk_2319, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2305, 1D) ? Call(mk_2319, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2381[555]);
SetC(fr_2379, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[55], _ln[55], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2306), ref _ic2381[556]);
return default;
}, 1, "", true));
notes_2320 = Arr();
{
double j_2382 = 0;
j_2382 = 0D;
while (true) {
if (!((j_2382 < 4D))) break;
V e_2384 = default;
e_2384 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)(0D))), G_2306);
SetC(e_2384, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2325[557]);
PushC(notes_2320, ref _mc2326[239], Lit(ref _sh[57], _ln[57], e_2384, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2382++;
}
}
noteN_2321 = 0D;
noteT_2322 = 0D;
splT_2323 = 0D;
eo_2324 = Fn((V _arrowThis2392, int _argc2385, V x_2391, V _a2388, V _a2389, V _a2390, V[] _rest2386) => {
return ((V)((1D - ((1D - ToNum(x_2391)) * (1D - ToNum(x_2391))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2393, int _argc2394, V t_2400, V dt_2401, V hit_2402, V _a2399, V[] _rest2395) => {
MC[] _mc2408 = _mc;
IC[] _ic2406 = _ic;
double ts_2403 = 0;
double tn_2404 = 0;
double fs_2405 = 0;
if (_self2393.IsNullish) _self2393 = GlobalV;
ts_2403 = ((ToNum(t_2400) - ToNum(T0p_1863)) / 1000D);
tn_2404 = ((ToNum(t_2400) - ToNum(noticeAt_1864)) / 1000D);
if (SEqS(GetC(ball_2315, "st", ref _ic2406[558]), "held")) {
Tup h_2407 = default;
h_2407 = CallT(hand_2314, V.Undef, GetC(ball_2315, "by", ref _ic2406[559]));
SetC(ball_2315, "x", h_2407.Get(0), ref _ic2406[560]);
SetC(ball_2315, "y", Add(h_2407.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2403 * 8D)))))), ref _ic2406[561]);
if ((((ts_2403 >= (0.2 + (tossN_2316 * 0.95))) && Lt(t_2400, noticeAt_1864)) && !(Truthy(hit_2402)))) {
SetC(ball_2315, "st", ((V)("fly")), ref _ic2406[562]);
SetC(ball_2315, "t0", t_2400, ref _ic2406[563]);
SetC(ball_2315, "from", GetC(ball_2315, "by", ref _ic2406[564]), ref _ic2406[565]);
SetC(ball_2315, "to", (SEq(GetC(ball_2315, "by", ref _ic2406[566]), fl_2309) ? fr2_2310 : fl_2309), ref _ic2406[567]);
tossN_2316++;
InvokeC(SFX_21, "tap", ref _mc2408[240]);
}
if (Truthy((hit_2402 is var _t2409 && Truthy(_t2409) ? _t2409 : ((GtN(LV_2305, 0D) && (tn_2404 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2315, "st", ((V)("fall")), ref _ic2406[568]);
SetC(ball_2315, "vx", ((V)(((-ToNum(GetC(GetC(ball_2315, "by", ref _ic2406[569]), "side", ref _ic2406[570]))) * 70D))), ref _ic2406[571]);
SetC(ball_2315, "vy", ((V)((-120D))), ref _ic2406[572]);
SetC(ball_2315, "gy", Add(GetC(GetC(ball_2315, "by", ref _ic2406[573]), "y", ref _ic2406[574]), ((V)(6D))), ref _ic2406[575]);
}
} else {
if (SEqS(GetC(ball_2315, "st", ref _ic2406[576]), "fly")) {
double a_2410 = 0;
Tup A_2411 = default;
Tup B_2412 = default;
a_2410 = ((ToNum(t_2400) - ToNum(GetC(ball_2315, "t0", ref _ic2406[577]))) / 800D);
A_2411 = CallT(hand_2314, V.Undef, GetC(ball_2315, "from", ref _ic2406[578]));
B_2412 = CallT(hand_2314, V.Undef, GetC(ball_2315, "to", ref _ic2406[579]));
if ((a_2410 < 1D)) {
SetC(ball_2315, "x", Call(lerp_19, V.Undef, A_2411.Get(0), B_2412.Get(0), ((V)(a_2410))), ref _ic2406[580]);
SetC(ball_2315, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2411.Get(1), B_2412.Get(1), ((V)(a_2410)))) - ((500D * a_2410) * (1D - a_2410))))), ref _ic2406[581]);
} else {
if ((Lt(t_2400, Add(noticeAt_1864, ((V)(150D)))) || SEqN(LV_2305, 0D))) {
SetC(ball_2315, "st", ((V)("held")), ref _ic2406[582]);
SetC(ball_2315, "by", GetC(ball_2315, "to", ref _ic2406[583]), ref _ic2406[584]);
InvokeC(SFX_21, "tap", ref _mc2408[241]);
} else {
SetC(ball_2315, "st", ((V)("fall")), ref _ic2406[585]);
SetC(ball_2315, "x", B_2412.Get(0), ref _ic2406[586]);
SetC(ball_2315, "y", B_2412.Get(1), ref _ic2406[587]);
SetC(ball_2315, "vx", ((V)((((ToNum(B_2412.Get(0)) - ToNum(A_2411.Get(0))) / 0.8) * 0.45))), ref _ic2406[588]);
SetC(ball_2315, "vy", ((V)(620D)), ref _ic2406[589]);
SetC(ball_2315, "gy", Add(GetC(GetC(ball_2315, "to", ref _ic2406[590]), "y", ref _ic2406[591]), ((V)(6D))), ref _ic2406[592]);
}
}
} else {
if (SEqS(GetC(ball_2315, "st", ref _ic2406[593]), "fall")) {
OpSetC(ball_2315, "vy", 0, ((V)((900D * ToNum(dt_2401)))), ref _ic2406[594]);
OpSetC(ball_2315, "x", 0, ((V)((ToNum(GetC(ball_2315, "vx", ref _ic2406[595])) * ToNum(dt_2401)))), ref _ic2406[596]);
OpSetC(ball_2315, "y", 0, ((V)((ToNum(GetC(ball_2315, "vy", ref _ic2406[597])) * ToNum(dt_2401)))), ref _ic2406[598]);
if (Gt(GetC(ball_2315, "y", ref _ic2406[599]), GetC(ball_2315, "gy", ref _ic2406[600]))) {
SetC(ball_2315, "y", GetC(ball_2315, "gy", ref _ic2406[601]), ref _ic2406[602]);
if (GtN(GetC(ball_2315, "vy", ref _ic2406[603]), 140D)) {
OpSetC(ball_2315, "vy", 2, ((V)((-0.42))), ref _ic2406[604]);
OpSetC(ball_2315, "vx", 2, ((V)(0.7)), ref _ic2406[605]);
InvokeC(SFX_21, "tap", ref _mc2408[242]);
} else {
SetC(ball_2315, "vy", ((V)(0D)), ref _ic2406[606]);
OpSetC(ball_2315, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2401)) * 3D)))), ref _ic2406[607]);
}
}
}
}
}
InvokeC(bEl_2312, "setAttribute", ref _mc2408[243], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2315, "x", ref _ic2406[608]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2315, "y", ref _ic2406[609]))).S(")").End())));
InvokeC(bR_2313, "setAttribute", ref _mc2408[244], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2315, "st", ref _ic2406[611]), "held") ? 0D : ((ts_2403 * 400D) + (ToNum(GetC(ball_2315, "x", ref _ic2406[610])) * 0.8))))))).S(")").End())));
noteT_2322 = (noteT_2322 - ToNum(dt_2401));
if (((!(Truthy(hit_2402)) && ((tn_2404 < 0D) || SEqN(LV_2305, 0D))) && (noteT_2322 <= 0D))) {
V f_2413 = default;
V n_2414 = default;
noteT_2322 = 0.42;
f_2413 = GetIdx(friends_828, (noteN_2321 % ToNum(GetLen(friends_828))));
n_2414 = GetIdx(notes_2320, (noteN_2321 % 4D));
noteN_2321++;
Object_assign(n_2414, Lit(ref _sh[58], _ln[58], ((V)(ts_2403)), Add(Add(GetC(f_2413, "x", ref _ic2406[612]), (GetC(f_2413, "rdx", ref _ic2406[613]) is var _t2415 && Truthy(_t2415) ? _t2415 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2406[614]), "random", ref _mc2408[245])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2413, "y", ref _ic2406[615])) - (Truthy(GetC(f_2413, "in", ref _ic2406[616])) ? 100D : 140D))))));
}
InvokeC(notes_2320, "forEach", ref _mc2408[249], Fn((V _arrowThis2423, int _argc2416, V n_2422, V _a2419, V _a2420, V _a2421, V[] _rest2417) => {
MC[] _mc2427 = _mc;
IC[] _ic2425 = _ic;
double a_2424 = 0;
a_2424 = ((ts_2403 - ToNum(GetC(n_2422, "t0", ref _ic2425[617]))) / 1D);
if (Truthy(((((a_2424 < 0D) || (a_2424 > 1D)) ? V.True : V.False) is var _t2426 && Truthy(_t2426) ? _t2426 : hit_2402))) {
InvokeC(GetC(n_2422, "e", ref _ic2425[618]), "setAttribute", ref _mc2427[246], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2422, "e", ref _ic2425[619]), "setAttribute", ref _mc2427[247], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2424 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2422, "e", ref _ic2425[622]), "setAttribute", ref _mc2427[248], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2422, "x", ref _ic2425[620]), ((V)((8D * FdLibm.Sin((a_2424 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2422, "y", ref _ic2425[621])) - (40D * a_2424)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2323 = (splT_2323 - ToNum(dt_2401));
if ((!(Truthy(hit_2402)) && (splT_2323 <= 0D))) {
splT_2323 = (((tn_2404 > 0D) && SEqN(LV_2305, 2D)) ? 0.12 : 0.28);
Invoke(ctx_736, "burst", Add(GetC(GetIdx(pins_2311, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2406[623]), "random", ref _mc2408[250])) * ToNum(GetLen(pins_2311))))), "x", ref _ic2406[624]), ((V)((LtN(InvokeC(GV("Math", ref _ic2406[625]), "random", ref _mc2408[251]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1837 - 2D))), ((V)("drop")), ((V)((((tn_2404 > 0D) && SEqN(LV_2305, 2D)) ? 3D : 2D))), Lit(ref _sh[59], _ln[59], ((V)((((tn_2404 > 0D) && SEqN(LV_2305, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2317)) && Ge(t_2400, noticeAt_1864))) {
double d_2428 = 0;
s1_2317 = 1D;
d_2428 = ((ToNum(hitAt_1866) - ToNum(noticeAt_1864)) / 1000D);
if (SEqN(LV_2305, 0D)) {
Call(beep_848, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2428)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_848, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2305, 1D)) {
Call(beep_848, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2428)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_848, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_848, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_848, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2428)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2408[252], Fn((V _arrowThis2436, int _argc2429, V j_2435, V _a2432, V _a2433, V _a2434, V[] _rest2430) => {
Call(beep_848, V.Undef, ((V)((520D + (ToNum(j_2435) * 60D)))), ((V)((1150D + (ToNum(j_2435) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2435) * 0.11)))));
Call(beep_848, V.Undef, ((V)((560D + (ToNum(j_2435) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2435) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2405 = (Truthy(hit_2402) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2400) - ToNum(noticeAt_1864)) / (ToNum(hitAt_1866) - ToNum(noticeAt_1864))))), ((V)(0D)), ((V)(1D)))), 1.6));
Call(at_1872, V.Undef, shad_2308, ((V)(LX_1838)), ((V)((WY_1837 - 7D))), ((V)(((3D + (46D * fs_2405)) / 49D))), ((V)(((1D + (9D * fs_2405)) / 10D))));
InvokeC(shad_2308, "setAttribute", ref _mc2408[253], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2405)))));
InvokeC(friends_828, "forEach", ref _mc2408[260], Fn((V _arrowThis2445, int _argc2437, V fr_2443, V i_2444, V _a2441, V _a2442, V[] _rest2438) => {
MC[] _mc2460 = _mc;
IC[] _ic2449 = _ic;
V show_2446 = default;
V x_2447 = default;
double top_2448 = 0;
show_2446 = (((!(Truthy(hit_2402)) && (tn_2404 > 0.08)) && GtN(LV_2305, 0D)) ? V.True : V.False);
x_2447 = Add(Add(GetC(fr_2443, "x", ref _ic2449[626]), (GetC(fr_2443, "rdx", ref _ic2449[627]) is var _t2450 && Truthy(_t2450) ? _t2450 : ((V)(0D)))), (GetC(fr_2443, "rx", ref _ic2449[628]) is var _t2451 && Truthy(_t2451) ? _t2451 : ((V)(0D))));
top_2448 = (ToNum(GetC(fr_2443, "y", ref _ic2449[629])) - (Truthy(GetC(fr_2443, "in", ref _ic2449[630])) ? 112D : 150D));
if (Truthy(show_2446)) {
V a_2452 = default;
double sc_2453 = 0;
double jx_2454 = 0;
double P_2455 = 0;
double ph_2456 = 0;
double sx_2457 = 0;
double @out_2458 = 0;
a_2452 = Call(cl_18, V.Undef, ((V)(((tn_2404 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2453 = ((LtN(a_2452, 1D) ? (0.4 + (0.9 * H2459(ToNum(a_2452)))) : 1D) * (SEqN(LV_2305, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2403 * 30D))), i_2444))))) : 1D));
jx_2454 = (SEqN(LV_2305, 2D) ? (3D * FdLibm.Sin(((ts_2403 * 41D) + (ToNum(i_2444) * 2D)))) : 0D);
InvokeC(GetC(fr_2443, "mk", ref _ic2449[631]), "setAttribute", ref _mc2460[254], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2443, "mk", ref _ic2449[632]), "setAttribute", ref _mc2460[255], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2447, ((V)(jx_2454))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2448 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2403 * 6D))), i_2444)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2453)))).S(")").End())));
P_2455 = (SEqN(LV_2305, 2D) ? 0.42 : 0.9);
ph_2456 = (((ts_2403 + (ToNum(i_2444) * 0.31)) % P_2455) / P_2455);
sx_2457 = ((Truthy(GetC(fr_2443, "in", ref _ic2449[633])) ? 26D : 34D) * (NumTruthy((ToNum(i_2444) % 2D)) ? 1D : (-1D)));
@out_2458 = (SEqN(LV_2305, 2D) ? (26D * ph_2456) : (4D * ph_2456));
InvokeC(GetC(fr_2443, "sw", ref _ic2449[634]), "setAttribute", ref _mc2460[256], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2456 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2443, "sw", ref _ic2449[635]), "setAttribute", ref _mc2460[257], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2447, ((V)(sx_2457))), ((V)((Sign(sx_2457) * @out_2458)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2448 + 48D) + (SEqN(LV_2305, 2D) ? (((-10D) * FdLibm.Sin((ph_2456 * System.Math.PI))) + (18D * ph_2456)) : (16D * ph_2456))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2305, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2443, "mk", ref _ic2449[636]), "setAttribute", ref _mc2460[258], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2443, "sw", ref _ic2449[637]), "setAttribute", ref _mc2460[259], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2461, int _argc2462, V _a2464, V _a2465, V _a2466, V _a2467, V[] _rest2463) => {
MC[] _mc2479 = _mc;
if (_self2461.IsNullish) _self2461 = GlobalV;
committed_2318 = (true ? V.True : V.False);
InvokeC(friends_828, "forEach", ref _mc2479[262], Fn((V _arrowThis2475, int _argc2468, V fr_2474, V _a2471, V _a2472, V _a2473, V[] _rest2469) => {
MC[] _mc2478 = _mc;
IC[] _ic2476 = _ic;
if (!(Truthy(GetC(fr_2474, "in", ref _ic2476[638])))) {
OpSetC(fr_2474, "x", 0, (GetC(fr_2474, "rdx", ref _ic2476[639]) is var _t2477 && Truthy(_t2477) ? _t2477 : ((V)(0D))), ref _ic2476[640]);
}
SetC(fr_2474, "rdx", ((V)(0D)), ref _ic2476[641]);
InvokeC(GetC(fr_2474, "c", ref _ic2476[644]), "yaw", ref _mc2478[261], ((V)((Truthy(GetC(fr_2474, "in", ref _ic2476[643])) ? 0D : (LtN(GetC(fr_2474, "side", ref _ic2476[642]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2480, int _argc2481, V fr_2487, V i_2488, V t_2489, V dt_2490, V[] _rest2482) => {
MC[] _mc2521 = _mc;
IC[] _ic2511 = _ic;
V w_2491 = default;
double ts_2492 = 0;
double ph_2493 = 0;
V sd_2494 = default;
double tn_2495 = 0;
V nw_2496 = default;
V falling_2497 = default;
V meYn_2498 = default;
V lookX_2499 = default;
V lookY_2500 = default;
V up_2501 = default;
Tup bl_2502 = default;
V holds_2503 = default;
V catching_2504 = default;
V Ep_2505 = default;
V Er_2506 = default;
double dx_2507 = 0;
double dy_2508 = 0;
double rot_2509 = 0;
V E_2510 = default;
if (_self2480.IsNullish) _self2480 = GlobalV;
w_2491 = (LtN(k_1827, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2489) - (ToNum(hitAt_1866) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2489) - ToNum(hitAt_1866)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2491, 1D)) {
return V.Null;
}
ts_2492 = ((ToNum(t_2489) - ToNum(T0p_1863)) / 1000D);
ph_2493 = (ToNum(i_2488) * 1.7);
sd_2494 = GetC(fr_2487, "side", ref _ic2511[645]);
tn_2495 = ((ToNum(t_2489) - ToNum(noticeAt_1864)) / 1000D);
nw_2496 = Call(cl_18, V.Undef, ((V)((tn_2495 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2497 = (Ge(t_2489, fallAt_1865) ? V.True : V.False);
meYn_2498 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1837 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2489) - ToNum(fallAt_1865)) / (ToNum(hitAt_1866) - ToNum(fallAt_1865))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2499 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1868, V.Undef, t_2489)) - ToNum(GetC(fr_2487, "x", ref _ic2511[646]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1861 is var _t2512 && !Truthy(_t2512) ? _t2512 : (!(Truthy(falling_2497)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2500 = (Truthy(falling_2497) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2498) - (ToNum(GetC(fr_2487, "y", ref _ic2511[647])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2501 = (Truthy(BIG_1861) ? Call(UPL_1869, V.Undef, lookX_2499, lookY_2500) : V.Null);
bl_2502 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2315, "x", ref _ic2511[648])) - ToNum(GetC(fr_2487, "x", ref _ic2511[649]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2315, "y", ref _ic2511[650])) - (ToNum(GetC(fr_2487, "y", ref _ic2511[651])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2503 = ((SEqS(GetC(ball_2315, "st", ref _ic2511[652]), "held") && SEq(GetC(ball_2315, "by", ref _ic2511[653]), fr_2487)) ? V.True : V.False);
catching_2504 = (((SEqS(GetC(ball_2315, "st", ref _ic2511[654]), "fly") && SEq(GetC(ball_2315, "to", ref _ic2511[655]), fr_2487)) && ((ToNum(t_2489) - ToNum(GetC(ball_2315, "t0", ref _ic2511[656]))) > 480D)) ? V.True : V.False);
Ep_2505 = V.Undef;
Er_2506 = V.Undef;
dx_2507 = 0D;
dy_2508 = 0D;
rot_2509 = 0D;
if (Truthy(GetC(fr_2487, "in", ref _ic2511[657]))) {
Ep_2505 = Lit(ref _sh[60], _ln[60], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2492 * 9D) + ph_2493)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2492 * 9D) + ph_2493)))))), ((V)((5D * FdLibm.Sin(((ts_2492 * 5D) + ph_2493))))), ((V)((0.05 * FdLibm.Sin((ts_2492 * 9D))))), bl_2502.Get(0), bl_2502.Get(1));
} else {
V up_2513 = default;
double hp_2514 = 0;
up_2513 = (holds_2503 is var _t2515 && Truthy(_t2515) ? _t2515 : catching_2504);
hp_2514 = System.Math.Abs(FdLibm.Sin(((ts_2492 * 6D) + ph_2493)));
Ep_2505 = Lit(ref _sh[61], _ln[61], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2514))), ((V)(((-0.04) * hp_2514))), ((V)((Truthy(up_2513) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2492 * 5D) + ph_2493))))))), ((V)((Truthy(up_2513) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2492 * 5D) + ph_2493))))))), bl_2502.Get(0), bl_2502.Get(1));
}
if (SEqN(LV_2305, 0D)) {
Er_2506 = Lit(ref _sh[62], _ln[62], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2499, lookY_2500, ((V)((Truthy(GetC(fr_2487, "in", ref _ic2511[658])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2487, "in", ref _ic2511[659])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2492 * 7D) + ph_2493))))))), ((V)((Truthy(holds_2503) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2492 * 13D) + ph_2493))))))), ((V)((Truthy(holds_2503) ? 172D : (Truthy(GetC(fr_2487, "in", ref _ic2511[660])) ? (165D - (22D * FdLibm.Sin(((ts_2492 * 13D) + ph_2493)))) : 118D)))));
} else {
if (SEqN(LV_2305, 1D)) {
double tr_2516 = 0;
tr_2516 = FdLibm.Sin(((ts_2492 * 46D) + ph_2493));
Er_2506 = Lit(ref _sh[63], _ln[63], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2499, lookY_2500, ((V)((Truthy(GetC(fr_2487, "in", ref _ic2511[661])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2516))), ((V)(((Truthy(GetC(fr_2487, "in", ref _ic2511[662])) ? 0D : (7D * ToNum(sd_2494))) + (1.5 * tr_2516)))));
if (Truthy(up_2501)) {
Object_assign(Er_2506, up_2501);
OpSetC(Er_2506, "htilt", 0, ((V)((3.5 * tr_2516))), ref _ic2511[663]);
}
if (!(Truthy(GetC(fr_2487, "in", ref _ic2511[664])))) {
dx_2507 = ((ToNum(sd_2494) * 20D) * H2459(ToNum(Call(cl_18, V.Undef, ((V)((tn_2495 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2508 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2495 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2517 = 0;
double jp_2518 = 0;
V go_2519 = default;
fa_2517 = FdLibm.Sin(((ts_2492 * 24D) + ph_2493));
jp_2518 = System.Math.Abs(FdLibm.Sin(((ts_2492 * 10.5) + ph_2493)));
go_2519 = Call(cl_18, V.Undef, ((V)((tn_2495 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2506 = Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2499, ((V)((0.3 * FdLibm.Sin(((ts_2492 * 7D) + ph_2493)))))), lookY_2500, ((V)((Truthy(GetC(fr_2487, "in", ref _ic2511[665])) ? 1D : 0D))), ((V)((165D + (50D * fa_2517)))), ((V)((165D - (50D * fa_2517)))), ((V)(((Truthy(GetC(fr_2487, "in", ref _ic2511[666])) ? 14D : 24D) * jp_2518))), ((V)(((jp_2518 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2518))))), ((V)((9D * FdLibm.Sin(((ts_2492 * 17D) + ph_2493))))), ((V)((16D * fa_2517))), ((V)(((-16D) * fa_2517))));
if (Truthy(up_2501)) {
Object_assign(Er_2506, up_2501, Lit(ref _sh[65], _ln[65], Add(lookX_2499, ((V)((0.12 * FdLibm.Sin(((ts_2492 * 7D) + ph_2493)))))), Add(GetC(up_2501, "htilt", ref _ic2511[667]), ((V)((4D * FdLibm.Sin(((ts_2492 * 17D) + ph_2493))))))));
}
rot_2509 = ((6D * FdLibm.Sin(((ts_2492 * 12D) + ph_2493))) * ToNum(go_2519));
if (!(Truthy(GetC(fr_2487, "in", ref _ic2511[668])))) {
double yt_2520 = 0;
dx_2507 = (ToNum(sd_2494) * ((26D * H2459(ToNum(go_2519))) + ((22D * FdLibm.Sin(((ts_2492 * 6.5) + ph_2493))) * ToNum(go_2519))));
yt_2520 = (((tn_2495 > 0.1) && !(Truthy(committed_2318))) ? (((FdLibm.Cos(((ts_2492 * 6.5) + ph_2493)) * ToNum(sd_2494)) > 0D) ? 55D : (-55D)) : (LtN(sd_2494, 0D) ? 22D : (-22D)));
OpSetC(fr_2487, "yw", 0, ((V)(((yt_2520 - ToNum(GetC(fr_2487, "yw", ref _ic2511[669]))) * (1D - FdLibm.Exp(((-ToNum(dt_2490)) * 10D)))))), ref _ic2511[670]);
InvokeC(GetC(fr_2487, "c", ref _ic2511[672]), "yaw", ref _mc2521[263], GetC(fr_2487, "yw", ref _ic2511[671]));
}
}
}
E_2510 = ((tn_2495 < 0D) ? Ep_2505 : Call(Fn((V _arrowThis2528, int _argc2522, V _a2524, V _a2525, V _a2526, V _a2527, V[] _rest2523) => {
V M_2529 = default;
M_2529 = NewObj(0).V;
{
foreach (V _k2530 in ForInKeys(Ep_2505)) {
V kk_2531 = default;
kk_2531 = _k2530;
SetK(M_2529, kk_2531, ((V)((ToNum(GetK(Ep_2505, kk_2531)) * (1D - ToNum(nw_2496))))));
}
}
{
foreach (V _k2532 in ForInKeys(Er_2506)) {
V kk_2533 = default;
kk_2533 = _k2532;
SetK(M_2529, kk_2533, Add((GetK(M_2529, kk_2533) is var _t2534 && Truthy(_t2534) ? _t2534 : ((V)(0D))), ((V)((ToNum(GetK(Er_2506, kk_2533)) * ToNum(nw_2496))))));
}
}
return M_2529;
return default;
}, 0, "", true), V.Undef));
dx_2507 = (dx_2507 * ToNum(nw_2496));
dy_2508 = (dy_2508 * ToNum(nw_2496));
rot_2509 = (rot_2509 * ToNum(nw_2496));
if (!(Truthy(committed_2318))) {
SetC(fr_2487, "rdx", ((V)(dx_2507)), ref _ic2511[673]);
} else {
dx_2507 = 0D;
}
return Lit(ref _sh[66], _ln[66], E_2510, ((V)(dx_2507)), ((V)(dy_2508)), ((V)(rot_2509)), w_2491);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1965 = Fn((V _self2535, int _argc2536, V _a2538, V _a2539, V _a2540, V _a2541, V[] _rest2537) => {
MC[] _mc2650 = _mc;
IC[] _ic2649 = _ic;
V stg_2542 = default;
V hudEl_2543 = default;
V LS_2544 = default;
V FL_2545 = default;
V FS_2546 = default;
V LAUNCH_2547 = default;
V pinL_2548 = default;
V pinR_2549 = default;
Tup A_2550 = default;
V bubbles_2551 = default;
V bubble_2552 = default;
V fly_2553 = default;
V run_2554 = default;
if (_self2535.IsNullish) _self2535 = GlobalV;
bubble_2552 = Fn((V _self2555, int _argc2556, V x_2562, V y_2563, V txt_2564, V _a2561, V[] _rest2557) => {
MC[] _mc2569 = _mc;
IC[] _ic2568 = _ic;
V g_2565 = default;
double w_2566 = 0;
V b_2567 = default;
if (_self2555.IsNullish) _self2555 = GlobalV;
g_2565 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[67], _ln[67], ((V)(0D))), FS_2546);
w_2566 = (26D + (14D * ToNum(GetLen(txt_2564))));
SetC(g_2565, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2566) / 2D)).S("\" y=\"-46\" width=\"").N(w_2566).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2564).S("</text>").End())), ref _ic2568[674]);
b_2567 = Lit(ref _sh[68], _ln[68], g_2565, x_2562, y_2563, tNow_827);
PushC(bubbles_2551, ref _mc2569[264], b_2567);
Call(beep_848, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2551)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2551)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2567;
return default;
}, 3, "bubble", false);
fly_2553 = Fn((V _self2570, int _argc2571, V a_2577, V t_2578, V _a2575, V _a2576, V[] _rest2572) => {
MC[] _mc2589 = _mc;
IC[] _ic2588 = _ic;
double w_2579 = 0;
V c_2580 = default;
double EN_2581 = 0;
V kick_2582 = default;
V x_2583 = default;
V y_2584 = default;
V s_2585 = default;
double r_2586 = 0;
V E_2587 = default;
if (_self2570.IsNullish) _self2570 = GlobalV;
w_2579 = (((ToNum(t_2578) - ToNum(hitAt_1866)) / 1000D) - HSTOP_1880);
c_2580 = GetC(a_2577, "c", ref _ic2588[675]);
if ((w_2579 < U0_1915)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2577, "on", ref _ic2588[676])))) {
SetC(a_2577, "on", ((V)(1D)), ref _ic2588[677]);
InvokeC(FL_2545, "appendChild", ref _mc2589[265], GetC(c_2580, "host", ref _ic2588[678]));
InvokeC(c_2580, "hide", ref _mc2589[266], (false ? V.True : V.False));
InvokeC(c_2580, "yaw", ref _mc2589[267], ((V)(0D)));
InvokeC(c_2580, "depth", ref _mc2589[268], ((V)((LtN(GetC(a_2577, "sd", ref _ic2588[679]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1854, GetC(GetC(a_2577, "fr", ref _ic2588[680]), "ri", ref _ic2588[681])), "setAttribute", ref _mc2589[269], ((V)("opacity")), ((V)(0D)));
}
EN_2581 = (CD_1922 + 0.3);
kick_2582 = Lit(ref _sh[69], _ln[69], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2579 * 19D))), GetC(a_2577, "sd", ref _ic2588[682])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2579 * 19D))), GetC(a_2577, "sd", ref _ic2588[683])))))))));
x_2583 = V.Undef;
y_2584 = V.Undef;
s_2585 = V.Undef;
r_2586 = 0D;
E_2587 = V.Undef;
if ((w_2579 < F0_1916)) {
double p_2590 = 0;
double e_2591 = 0;
p_2590 = ((w_2579 - U0_1915) / (F0_1916 - U0_1915));
e_2591 = (1D - Pow((1D - p_2590), 1.6));
x_2583 = Add(GetC(a_2577, "x0", ref _ic2588[684]), ((V)(((ToNum(GetC(a_2577, "sd", ref _ic2588[685])) * 50D) * p_2590))));
y_2584 = Call(lerp_19, V.Undef, GetC(a_2577, "y0", ref _ic2588[686]), ((V)((-300D))), ((V)(e_2591)));
s_2585 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2590)));
r_2586 = ((ToNum(GetC(a_2577, "sd", ref _ic2588[687])) * 10D) * FdLibm.Sin((p_2590 * System.Math.PI)));
E_2587 = Object_assign(Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2579 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2579 * 16D))))))), kick_2582);
} else {
if ((w_2579 < F1_1917)) {
double p_2592 = 0;
p_2592 = ((w_2579 - F0_1916) / (F1_1917 - F0_1916));
x_2583 = Call(lerp_19, V.Undef, Add(GetC(a_2577, "x0", ref _ic2588[688]), ((V)((ToNum(GetC(a_2577, "sd", ref _ic2588[689])) * 50D)))), Add(GetC(a_2577, "xE", ref _ic2588[690]), ((V)((ToNum(GetC(a_2577, "sd", ref _ic2588[691])) * 10D)))), ((V)(p_2592)));
y_2584 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_740, ((V)(20D))), ((V)(Pow(p_2592, 1.25))));
s_2585 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2592, 1.4))));
r_2586 = (((-ToNum(GetC(a_2577, "sd", ref _ic2588[692]))) * 6D) * p_2592);
E_2587 = Object_assign(Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2582);
} else {
if ((w_2579 < CH_1921)) {
double d_2593 = 0;
double im_2594 = 0;
d_2593 = (w_2579 - F1_1917);
im_2594 = (FdLibm.Exp(((-d_2593) * 12D)) * FdLibm.Cos((d_2593 * 38D)));
x_2583 = Add(GetC(a_2577, "xE", ref _ic2588[693]), ((V)((ToNum(GetC(a_2577, "sd", ref _ic2588[694])) * 10D))));
y_2584 = Add(Add(H_740, ((V)(20D))), ((V)((10D * d_2593))));
s_2585 = ((V)((430D + (14D * im_2594))));
r_2586 = ((-ToNum(GetC(a_2577, "sd", ref _ic2588[695]))) * 6D);
E_2587 = Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)((0.26 + (0.12 * im_2594)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2579 < (CD_1922 + 0.1))) {
double p_2595 = 0;
p_2595 = ((w_2579 - CH_1921) / (CD_1922 - CH_1921));
x_2583 = Add(GetC(a_2577, "xE", ref _ic2588[696]), ((V)((ToNum(GetC(a_2577, "sd", ref _ic2588[697])) * 10D))));
y_2584 = Add(Add(H_740, ((V)(24D))), ((V)((ToNum(Add(H_740, ((V)(480D)))) * Pow(p_2595, 1.8)))));
s_2585 = ((V)(430D));
r_2586 = (ToNum(GetC(a_2577, "sd", ref _ic2588[698])) * ((-6D) + (14D * p_2595)));
E_2587 = Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)((0.24 - (0.1 * p_2595)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2595)))), ((V)((100D + (40D * p_2595)))));
} else {
if ((w_2579 < EN_2581)) {
InvokeC(c_2580, "hide", ref _mc2589[270], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2596 = 0;
V b_2597 = default;
V yE_2598 = default;
e_2596 = (w_2579 - EN_2581);
b_2597 = Call(cl_18, V.Undef, ((V)((e_2596 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2598 = Add(H_740, ((V)(46D)));
InvokeC(c_2580, "hide", ref _mc2589[271], (false ? V.True : V.False));
x_2583 = GetC(a_2577, "xE", ref _ic2588[699]);
s_2585 = ((V)(236D));
if (LtN(b_2597, 1D)) {
y_2584 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_740, ((V)(300D))), yE_2598, ((V)((1D - Pow((1D - ToNum(b_2597)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2597) * System.Math.PI))))));
E_2587 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2597))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2599 = 0;
double hp_2600 = 0;
h_2599 = (e_2596 - 0.42);
hp_2600 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2599 * 7D))), GetC(a_2577, "sd", ref _ic2588[700])))));
y_2584 = ((V)((ToNum(yE_2598) - (16D * hp_2600))));
E_2587 = Lit(ref _sh[75], _ln[75], ((V)(Max(0D, (1D - (h_2599 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2600 < 0.2) ? 0.1 : ((-0.06) * hp_2600)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2599 * 12D))), GetC(a_2577, "sd", ref _ic2588[701])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2599 * 12D))), GetC(a_2577, "sd", ref _ic2588[702])))))))));
}
if ((!(Truthy(GetC(a_2577, "b", ref _ic2588[703]))) && Ge(((V)(e_2596)), GetC(a_2577, "sayAt", ref _ic2588[704])))) {
SetC(a_2577, "b", Call(bubble_2552, V.Undef, x_2583, ((V)(((ToNum(yE_2598) - (236D * 0.93)) - 8D))), GetC(a_2577, "say", ref _ic2588[705])), ref _ic2588[706]);
}
}
}
}
}
}
InvokeC(c_2580, "pose", ref _mc2589[272], E_2587);
InvokeC(c_2580, "rot", ref _mc2589[273], ((V)(r_2586)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2580, "set", ref _mc2589[274], x_2583, y_2584, s_2585);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2554 = Fn((V _self2601, int _argc2602, V fr_2608, V t_2609, V _a2606, V _a2607, V[] _rest2603) => {
MC[] _mc2628 = _mc;
IC[] _ic2627 = _ic;
double n_2610 = 0;
double w_2611 = 0;
V c_2612 = default;
V sd_2613 = default;
V i_2614 = default;
V X0_2615 = default;
V OUT_2616 = default;
double R1_2617 = 0;
double R2_2618 = 0;
double B0_2619 = 0;
double B1_2620 = 0;
double Y0_2621 = 0;
V legs_2622 = default;
V x_2623 = default;
V y_2624 = default;
V E_2625 = default;
V yaw_2626 = default;
if (_self2601.IsNullish) _self2601 = GlobalV;
n_2610 = ((ToNum(t_2609) - ToNum(noticeAt_1864)) / 1000D);
w_2611 = (((ToNum(t_2609) - ToNum(hitAt_1866)) / 1000D) - HSTOP_1880);
c_2612 = GetC(fr_2608, "c", ref _ic2627[707]);
sd_2613 = GetC(fr_2608, "side", ref _ic2627[708]);
i_2614 = InvokeC(friends_828, "indexOf", ref _mc2628[275], fr_2608);
if ((n_2610 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2608, "wetOn", ((V)(0D)), ref _ic2627[709]);
if ((!(Truthy(GetC(fr_2608, "yelp", ref _ic2627[710]))) && (n_2610 > 0.05))) {
SetC(fr_2608, "yelp", ((V)(1D)), ref _ic2627[711]);
Call(beep_848, V.Undef, ((V)((880D + (140D * ToNum(i_2614))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2614)))), ((V)("pop")));
}
if (SEq(GetC(fr_2608, "hx", ref _ic2627[712]), V.Undef)) {
SetC(fr_2608, "hx", Add(GetC(fr_2608, "x", ref _ic2627[713]), (GetC(fr_2608, "rdx", ref _ic2627[714]) is var _t2629 && Truthy(_t2629) ? _t2629 : ((V)(0D)))), ref _ic2627[715]);
}
X0_2615 = GetC(fr_2608, "hx", ref _ic2627[716]);
OUT_2616 = (LtN(sd_2613, 0D) ? ((V)((-90D))) : Add(W_739, ((V)(90D))));
R1_2617 = 0.5;
R2_2618 = 1.3;
B0_2619 = (CD_1922 + 0.15);
B1_2620 = (B0_2619 + 0.9);
Y0_2621 = (LtN(sd_2613, 0D) ? 22D : (-22D));
legs_2622 = Fn((V _arrowThis2638, int _argc2630, V q_2636, V f_2637, V _a2634, V _a2635, V[] _rest2631) => {
return Lit(ref _sh[76], _ln[76], ((V)((7D * FdLibm.Sin((ToNum(q_2636) * ToNum(f_2637)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2636) * ToNum(f_2637)))))));
}, 2, "", true);
x_2623 = X0_2615;
y_2624 = GetC(fr_2608, "y", ref _ic2627[717]);
E_2625 = V.Undef;
yaw_2626 = V.Undef;
if ((Ge(t_2609, hitAt_1866) && (w_2611 >= B0_2619))) {
InvokeC(c_2612, "hide", ref _mc2628[276], (false ? V.True : V.False));
if ((w_2611 < B1_2620)) {
double a_2639 = 0;
double q_2640 = 0;
a_2639 = ((w_2611 - B0_2619) / (B1_2620 - B0_2619));
q_2640 = (w_2611 - B0_2619);
x_2623 = Call(lerp_19, V.Undef, OUT_2616, X0_2615, ((V)((1D - Pow((1D - a_2639), 2D)))));
y_2624 = ((V)((ToNum(GetC(fr_2608, "y", ref _ic2627[718])) - (8D * System.Math.Abs(FdLibm.Sin((q_2640 * 14D)))))));
yaw_2626 = ((V)(((-ToNum(sd_2613)) * 60D)));
E_2625 = Object_assign(Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2613)) * 8D)))), Call(legs_2622, V.Undef, ((V)(q_2640)), ((V)(28D))));
} else {
double q_2641 = 0;
q_2641 = (w_2611 - B1_2620);
yaw_2626 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2613)) * 60D))), ((V)(Y0_2621)), Call(cl_18, V.Undef, ((V)((q_2641 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2625 = NewObj(0).V;
Call(laugh_1960, V.Undef, fr_2608, ((V)(q_2641)), E_2625, i_2614);
if (!(Truthy(GetC(fr_2608, "said", ref _ic2627[719])))) {
SetC(fr_2608, "said", ((V)(1D)), ref _ic2627[720]);
Call(bubble_2552, V.Undef, X0_2615, ((V)((ToNum(GetC(fr_2608, "y", ref _ic2627[721])) - 150D))), ((V)((Truthy(i_2614) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2610 < R1_2617)) {
double a_2642 = 0;
V j_2643 = default;
a_2642 = (n_2610 / R1_2617);
j_2643 = Call(cl_18, V.Undef, ((V)((a_2642 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2624 = ((V)((ToNum(GetC(fr_2608, "y", ref _ic2627[722])) - (34D * FdLibm.Sin((ToNum(j_2643) * System.Math.PI))))));
yaw_2626 = Call(lerp_19, V.Undef, ((V)(Y0_2621)), ((V)((ToNum(sd_2613) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2642 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2625 = Object_assign(Lit(ref _sh[78], _ln[78], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2643, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1869, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2610 < R2_2618)) {
double a_2644 = 0;
double q_2645 = 0;
a_2644 = ((n_2610 - R1_2617) / (R2_2618 - R1_2617));
q_2645 = (n_2610 - R1_2617);
x_2623 = Call(lerp_19, V.Undef, X0_2615, OUT_2616, ((V)(((a_2644 * a_2644) * (1.4 - (0.4 * a_2644))))));
y_2624 = ((V)((ToNum(GetC(fr_2608, "y", ref _ic2627[723])) - (9D * System.Math.Abs(FdLibm.Sin((q_2645 * 16D)))))));
yaw_2626 = ((V)((ToNum(sd_2613) * 70D)));
E_2625 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2645 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2645 * 32D)))))), ((V)((ToNum(sd_2613) * 12D))), ((V)(((-ToNum(sd_2613)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2622, V.Undef, ((V)(q_2645)), ((V)(32D))));
} else {
InvokeC(c_2612, "hide", ref _mc2628[277], (true ? V.True : V.False));
if (Truthy(GetC(c_2612, "I", ref _ic2627[724]))) {
SetC(GetC(c_2612, "I", ref _ic2627[725]), "sqHold", (true ? V.True : V.False), ref _ic2627[726]);
}
SetC(fr_2608, "rx", ((V)(((ToNum(OUT_2616) - ToNum(GetC(fr_2608, "x", ref _ic2627[727]))) - ToNum((GetC(fr_2608, "rdx", ref _ic2627[728]) is var _t2646 && Truthy(_t2646) ? _t2646 : ((V)(0D))))))), ref _ic2627[729]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2612, "I", ref _ic2627[730]) is var _t2647 && !Truthy(_t2647) ? _t2647 : GetC(GetC(c_2612, "I", ref _ic2627[731]), "sqHold", ref _ic2627[732])))) {
SetC(GetC(c_2612, "I", ref _ic2627[733]), "sqHold", (false ? V.True : V.False), ref _ic2627[734]);
}
InvokeC(c_2612, "yaw", ref _mc2628[278], yaw_2626);
InvokeC(c_2612, "pose", ref _mc2628[279], E_2625);
InvokeC(c_2612, "rot", ref _mc2628[280], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2612, "set", ref _mc2628[281], x_2623, y_2624, GetC(fr_2608, "size", ref _ic2627[735]));
SetC(fr_2608, "dx", ((V)((ToNum(x_2623) - ToNum(GetC(fr_2608, "x", ref _ic2627[736]))))), ref _ic2627[737]);
SetC(fr_2608, "rx", ((V)(((ToNum(x_2623) - ToNum(GetC(fr_2608, "x", ref _ic2627[738]))) - ToNum((GetC(fr_2608, "rdx", ref _ic2627[739]) is var _t2648 && Truthy(_t2648) ? _t2648 : ((V)(0D))))))), ref _ic2627[740]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2542 = GetC(GetC(ctx_736, "crl", ref _ic2649[741]), "parentNode", ref _ic2649[742]);
hudEl_2543 = InvokeC(stg_2542, "querySelector", ref _mc2650[282], ((V)(".yg-hud")));
LS_2544 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2545 = InvokeC(GV("document", ref _ic2649[743]), "createElement", ref _mc2650[283], ((V)("div")));
SetC(FL_2545, "className", ((V)("yg-layer yg-crl")), ref _ic2649[744]);
SetC(GetC(FL_2545, "style", ref _ic2649[745]), "cssText", LS_2544, ref _ic2649[746]);
InvokeC(stg_2542, "insertBefore", ref _mc2650[284], FL_2545, hudEl_2543);
FS_2546 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_739).S(" ").V(H_740).End())), ((V)("none")), LS_2544));
InvokeC(stg_2542, "insertBefore", ref _mc2650[285], FS_2546, hudEl_2543);
LAUNCH_2547 = ((vr_1859 >= 100D) ? V.True : V.False);
pinL_2548 = InvokeC(friends_828, "find", ref _mc2650[286], Fn((V _arrowThis2658, int _argc2651, V f_2657, V _a2654, V _a2655, V _a2656, V[] _rest2652) => {
IC[] _ic2659 = _ic;
return (GetC(f_2657, "in", ref _ic2659[747]) is var _t2660 && !Truthy(_t2660) ? _t2660 : (LtN(GetC(f_2657, "side", ref _ic2659[748]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2549 = InvokeC(friends_828, "find", ref _mc2650[287], Fn((V _arrowThis2668, int _argc2661, V f_2667, V _a2664, V _a2665, V _a2666, V[] _rest2662) => {
IC[] _ic2669 = _ic;
return (GetC(f_2667, "in", ref _ic2669[749]) is var _t2670 && !Truthy(_t2670) ? _t2670 : (GtN(GetC(f_2667, "side", ref _ic2669[750]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2550 = new Tup(Lit(ref _sh[81], _ln[81], GetC(pinL_2548, "c", ref _ic2649[751]), pinL_2548, GetC(pinL_2548, "x", ref _ic2649[752]), GetC(pinL_2548, "y", ref _ic2649[753]), ((V)((ToNum(W_739) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[82], _ln[82], GetC(pinR_2549, "c", ref _ic2649[754]), pinR_2549, GetC(pinR_2549, "x", ref _ic2649[755]), GetC(pinR_2549, "y", ref _ic2649[756]), ((V)((ToNum(W_739) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2551 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2679, int _argc2671, V fr_2677, V t_2678, V _a2675, V _a2676, V[] _rest2672) => {
IC[] _ic2680 = _ic;
return (LAUNCH_2547 is var _t2681 && !Truthy(_t2681) ? _t2681 : (SEq(fr_2677, pinL_2548) ? Call(fly_2553, V.Undef, A_2550.Get(0), t_2678) : (SEq(fr_2677, pinR_2549) ? Call(fly_2553, V.Undef, A_2550.Get(1), t_2678) : (!(Truthy(GetC(fr_2677, "in", ref _ic2680[757]))) ? Call(run_2554, V.Undef, fr_2677, t_2678) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2682, int _argc2683, V _a2685, V _a2686, V _a2687, V _a2688, V[] _rest2684) => {
IC[] _ic2689 = _ic;
if (_self2682.IsNullish) _self2682 = GlobalV;
if (Truthy(LAUNCH_2547)) {
SetC(pinL_2548, "knock", ((V)(0D)), ref _ic2689[758]);
SetC(pinR_2549, "knock", ((V)(0D)), ref _ic2689[759]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2699, int _argc2690, V x_2696, V y_2697, V txt_2698, V _a2695, V[] _rest2691) => {
return Call(bubble_2552, V.Undef, x_2696, y_2697, txt_2698);
}, 3, "say", true)).Put("frame", Fn((V _self2700, int _argc2701, V t_2707, V dt_2708, V _a2705, V _a2706, V[] _rest2702) => {
MC[] _mc2724 = _mc;
IC[] _ic2709 = _ic;
if (_self2700.IsNullish) _self2700 = GlobalV;
SetC(GetC(FL_2545, "style", ref _ic2709[765]), "transform", SetC(GetC(FS_2546, "style", ref _ic2709[763]), "transform", GetC(GetC(GetC(ctx_736, "crl", ref _ic2709[760]), "style", ref _ic2709[761]), "transform", ref _ic2709[762]), ref _ic2709[764]), ref _ic2709[766]);
InvokeC(bubbles_2551, "forEach", ref _mc2724[290], Fn((V _arrowThis2718, int _argc2710, V b_2716, V j_2717, V _a2714, V _a2715, V[] _rest2711) => {
MC[] _mc2723 = _mc;
IC[] _ic2722 = _ic;
double a_2719 = 0;
V p_2720 = default;
double sc_2721 = 0;
a_2719 = ((ToNum(t_2707) - ToNum(GetC(b_2716, "t0", ref _ic2722[767]))) / 1000D);
p_2720 = Call(cl_18, V.Undef, ((V)((a_2719 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2721 = (LtN(p_2720, 1D) ? ((0.3 + (0.7 * ToNum(p_2720))) + (0.25 * FdLibm.Sin((ToNum(p_2720) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2716, "g", ref _ic2722[768]), "setAttribute", ref _mc2723[288], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2719 / 0.08))))));
InvokeC(GetC(b_2716, "g", ref _ic2722[771]), "setAttribute", ref _mc2723[289], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2716, "x", ref _ic2722[769]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2716, "y", ref _ic2722[770])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2719 * 4D))), j_2717))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2721)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1966 = Fn((V _self2725, int _argc2726, V t_2732, V _a2729, V _a2730, V _a2731, V[] _rest2727) => {
MC[] _mc2733 = _mc;
IC[] _ic2734 = _ic;
if (_self2725.IsNullish) _self2725 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2733[291]);
if (GtN(k_1827, 0.5)) {
Call(GV("setTimeout", ref _ic2734[774]), V.Undef, GetC(SFX_21, "splash", ref _ic2734[773]), ((V)(120D)));
}
if (GtN(k_1827, 0.85)) {
Call(GV("setTimeout", ref _ic2734[777]), V.Undef, GetC(SFX_21, "splash", ref _ic2734[776]), ((V)(260D)));
}
SetC(st_833, "shake", ((V)((3D + (26D * ToNum(k_1827))))), ref _ic2734[778]);
Invoke(ctx_736, "burst", ((V)(LX_1838)), ((V)((WY_1837 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1827)))))), Lit(ref _sh[83], _ln[83], ((V)((200D + (520D * ToNum(k_1827))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1827))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1827)))))));
Invoke(ctx_736, "burst", ((V)(LX_1838)), ((V)(WY_1837)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1827)))))), Lit(ref _sh[84], _ln[84], ((V)((100D + (150D * ToNum(k_1827))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_828, "forEach", ref _mc2733[294], Fn((V _arrowThis2743, int _argc2735, V fr_2741, V i_2742, V _a2739, V _a2740, V[] _rest2736) => {
IC[] _ic2748 = _ic;
double tx_2744 = 0;
double ty_2745 = 0;
V reach_2746 = default;
double T_2747 = 0;
tx_2744 = (ToNum(GetC(fr_2741, "x", ref _ic2748[779])) - LX_1838);
ty_2745 = ((ToNum(GetC(fr_2741, "y", ref _ic2748[780])) - 60D) - WY_1837);
reach_2746 = (Truthy(GetC(fr_2741, "in", ref _ic2748[781])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1827) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2747 = (0.42 + (System.Math.Abs(tx_2744) / 1400D));
if ((GtN(reach_2746, 0D) && (CV_1885 < 1D))) {
{
double j_2749 = 0;
double n_2750 = 0;
j_2749 = 0D;
n_2750 = Round((5D + (16D * ToNum(reach_2746))));
while (true) {
if (!((j_2749 < n_2750))) break;
double Tj_2752 = 0;
double ex_2753 = 0;
double ey_2754 = 0;
double vx_2755 = 0;
double vy_2756 = 0;
Tj_2752 = (T_2747 * (0.92 + (ToNum(Call(Rq_1891, V.Undef)) * 0.16)));
ex_2753 = (tx_2744 + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 50D));
ey_2754 = (ty_2745 + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 50D));
vx_2755 = (ex_2753 / Tj_2752);
vy_2756 = ((ey_2754 - (((0.5 * 900D) * Tj_2752) * Tj_2752)) / Tj_2752);
Call(spawn_1901, V.Undef, ((V)((LX_1838 + (Sign(tx_2744) * 14D)))), ((V)((WY_1837 - 8D))), ((V)(vx_2755)), ((V)(vy_2756)), ((V)((3D + (ToNum(Call(Rq_1891, V.Undef)) * (2D + (4D * ToNum(k_1827))))))), ((V)(((WY_1837 + ey_2754) + 4D))), ((V)(1D)));
j_2749++;
}
}
}
SetC(fr_2741, "hitAt", Add(Add(t_2732, ((V)((HSTOP_1880 * 1000D)))), ((V)((Truthy(GetC(fr_2741, "in", ref _ic2748[782])) ? 120D : ((CV_1885 >= 1D) ? ((CR1_1919 - 0.06) * 1000D) : (T_2747 * 1000D)))))), ref _ic2748[783]);
SetC(fr_2741, "knock", ((Truthy(GetC(fr_2741, "in", ref _ic2748[784])) ? GeN(k_1827, 0.5) : GeN(k_1827, 0.7)) ? V.True : V.False), ref _ic2748[785]);
SetC(fr_2741, "wetOn", (GetC(fr_2741, "in", ref _ic2748[786]) is var _t2757 && Truthy(_t2757) ? _t2757 : (GeN(k_1827, 0.3) ? V.True : V.False)), ref _ic2748[787]);
Call(GV("setTimeout", ref _ic2748[796]), V.Undef, Fn((V _arrowThis2775, int _argc2769, V _a2771, V _a2772, V _a2773, V _a2774, V[] _rest2770) => {
MC[] _mc2779 = _mc;
IC[] _ic2776 = _ic;
if (Truthy(((GetC(fr_2741, "wetOn", ref _ic2776[792]) is var _t2777 && !Truthy(_t2777) ? _t2777 : GetC(fr_2741, "knock", ref _ic2776[793])) is var _t2778 && !Truthy(_t2778) ? _t2778 : (!(Truthy(GetC(fr_2741, "in", ref _ic2776[794]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2779[293]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2741, "hitAt", ref _ic2748[795])) - ToNum(t_2732))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2734[797]), V.Undef, Fn((V _arrowThis2794, int _argc2788, V _a2790, V _a2791, V _a2792, V _a2793, V[] _rest2789) => {
MC[] _mc2795 = _mc;
Invoke(ctx_736, "toast", tr_1829.Get(1), ((V)((ToNum(W_739) / 2D))), ((V)(70D)), tr_1829.Get(2), (true ? V.True : V.False));
Invoke(ctx_736, "add", ((V)(pts_1830)), ((V)((ToNum(W_739) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1830).End())), tr_1829.Get(2));
if (GtN(k_1827, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2795[296]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1827 = SetC(st_833, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "lipV", ref _ic2796[798])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2796[799]);
v_1828 = GetC(st_833, "lipV", ref _ic2796[800]);
tr_1829 = CallT(tierOf_64, V.Undef, v_1828);
pts_1830 = (Round(ToNum(v_1828)) * 10D);
PX_1831 = 390D;
PY_1832 = 244D;
RX_1833 = 186D;
RY_1834 = 44D;
TB_1835 = 19D;
IR_1836 = 24D;
WY_1837 = (PY_1832 + 9D);
LX_1838 = 370D;
ell_1839 = Fn((V _arrowThis2808, int _argc2797, V cx_2803, V cy_2804, V rx_2805, V ry_2806, V[] _rest2798) => {
V a_2807 = default;
a_2807 = (_argc2797 > 4 ? _rest2798[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2803)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2804)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2805)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2806)).S("\" ").V(a_2807).S("/>").End()));
}, 5, "", true);
b_1840 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1840.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2823[297], Fn((V _arrowThis2822, int _argc2809, V _a2811, V _a2812, V _a2813, V _a2814, V[] _rest2810) => {
V x_2817 = default;
V y_2819 = default;
V s_2821 = default;
{ V _t2815 = ListOf(_a2811);
{ V _t2816 = GetIdx(_t2815, 0D);
x_2817 = _t2816; }
{ V _t2818 = GetIdx(_t2815, 1D);
y_2819 = _t2818; }
{ V _t2820 = GetIdx(_t2815, 2D);
s_2821 = _t2820; }
}
b_1840.S("<g transform=\"translate(").V(x_2817).S(" ").V(y_2819).S(") scale(").V(s_2821).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2823[298], Fn((V _arrowThis2835, int _argc2824, V _a2826, V _a2827, V _a2828, V _a2829, V[] _rest2825) => {
V x_2832 = default;
V s_2834 = default;
{ V _t2830 = ListOf(_a2826);
{ V _t2831 = GetIdx(_t2830, 0D);
x_2832 = _t2831; }
{ V _t2833 = GetIdx(_t2830, 1D);
s_2834 = _t2833; }
}
b_1840.S("<g transform=\"translate(").V(x_2832).S(" 196) scale(").V(s_2834).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1840.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2836 = 0;
x_2836 = (-10D);
while (true) {
if (!(Lt(((V)(x_2836)), Add(W_739, ((V)(20D)))))) break;
b_1840.S("<path d=\"M").N(x_2836).S(" 210V164L").N((x_2836 + 7D)).S(" 156L").N((x_2836 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2836 = (x_2836 + 20D);
}
}
b_1840.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").N((ToNum(H_740) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2838 = 0;
i_2838 = 0D;
while (true) {
if (!((i_2838 < 9D))) break;
b_1840.S("<path d=\"M").N(((i_2838 * 100D) - 60D)).S(" ").V(Add(H_740, ((V)(10D)))).S("L").N(((i_2838 * 100D) + 10D)).S(" 206H").N(((i_2838 * 100D) + 50D)).S("L").N(((i_2838 * 100D) - 10D)).S(" ").V(Add(H_740, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2838++;
}
}
R_1841 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2840 = 0;
i_2840 = 0D;
while (true) {
if (!((i_2840 < 70D))) break;
double x_2842 = 0;
double y_2843 = 0;
double q_2844 = 0;
x_2842 = (ToNum(Call(R_1841, V.Undef)) * ToNum(W_739));
y_2843 = (212D + (ToNum(Call(R_1841, V.Undef)) * (ToNum(H_740) - 212D)));
q_2844 = (0.7 + ((y_2843 - 206D) / 150D));
b_1840.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2842 - (3D * q_2844)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2843)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2844))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2844))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2844))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2844))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2844))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2844))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2844))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2844))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2840++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2823[299], Fn((V _arrowThis2857, int _argc2845, V _a2847, V i_2851, V _a2849, V _a2850, V[] _rest2846) => {
V x_2854 = default;
V y_2856 = default;
{ V _t2852 = ListOf(_a2847);
{ V _t2853 = GetIdx(_t2852, 0D);
x_2854 = _t2853; }
{ V _t2855 = GetIdx(_t2852, 1D);
y_2856 = _t2855; }
}
{
double j_2858 = 0;
j_2858 = 0D;
while (true) {
if (!((j_2858 < 6D))) break;
double fx_2860 = 0;
double fy_2861 = 0;
fx_2860 = (ToNum(Add(x_2854, ((V)((j_2858 * 9D))))) - 22D);
fy_2861 = ((ToNum(y_2856) - 6D) - ((j_2858 % 2D) * 5D));
b_1840.S("<path d=\"M").N(fx_2860).S(" ").V(Add(y_2856, ((V)(2D)))).S("V").N(fy_2861).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2860).S("\" cy=\"").N(fy_2861).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2851, ((V)(j_2858)))) % 5D))).S("\"/>");
j_2858++;
}
}
return default;
}, 2, "", true));
b_1840.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1840.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1840.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1840.S("<g id=\"ygpFlood\"></g>");
b_1840.V(Call(ell_1839, V.Undef, ((V)((PX_1831 + 6D))), ((V)(((PY_1832 + (3D * TB_1835)) + 6D))), ((V)((RX_1833 + 18D))), ((V)((RY_1834 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1840.S("<path d=\"M").N((PX_1831 - RX_1833)).S(" ").N(PY_1832).S("A").N(RX_1833).S(" ").N(RY_1834).S(" 0 1 1 ").N((PX_1831 + RX_1833)).S(" ").N(PY_1832).S("A").N(RX_1833).S(" ").N(RY_1834).S(" 0 1 1 ").N((PX_1831 - RX_1833)).S(" ").N(PY_1832).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1839, V.Undef, ((V)(PX_1831)), ((V)((PY_1832 - 3D))), ((V)((RX_1833 - 9D))), ((V)((RY_1834 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1840.V(Call(ell_1839, V.Undef, ((V)(PX_1831)), ((V)((PY_1832 + 2D))), ((V)((RX_1833 - IR_1836))), ((V)((RY_1834 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1842 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1842, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1839, V.Undef, ((V)(PX_1831)), ((V)(WY_1837)), ((V)(((RX_1833 - IR_1836) - 3D))), ((V)((RY_1834 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2823[300], Fn((V _arrowThis2874, int _argc2862, V _a2864, V i_2868, V _a2866, V _a2867, V[] _rest2863) => {
V x_2871 = default;
V y_2873 = default;
{ V _t2869 = ListOf(_a2864);
{ V _t2870 = GetIdx(_t2869, 0D);
x_2871 = _t2870; }
{ V _t2872 = GetIdx(_t2869, 1D);
y_2873 = _t2872; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1831)), x_2871)) - 16D)).S(" ").V(Add(((V)(WY_1837)), y_2873)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2868) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2823[301], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1831 + 60D)).S(" ").N((WY_1837 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1831 - 90D)).S(" ").N((WY_1837 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2796[801]);
duck_1843 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1844 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1845 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1831 - 112D)).S(" ").N((WY_1837 + 2D)).S(")").End()))));
ballG_1846 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1831 + 122D)).S(" ").N((WY_1837 + 2D)).S(")").End()))));
SetC(duckG_1845, "innerHTML", duck_1843, ref _ic2796[802]);
SetC(ballG_1846, "innerHTML", ballS_1844, ref _ic2796[803]);
SetC(scB_756, "innerHTML", ((V)(b_1840.Str)), ref _ic2796[804]);
waterW_1847 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)("url(#ygpOp)"))));
{
V oc_2875 = default;
oc_2875 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[88], _ln[88], ((V)("ygpOp"))), scB_756);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], ((V)(PX_1831)), ((V)((PY_1832 + 2D))), ((V)((RX_1833 - IR_1836))), ((V)((RY_1834 - 7D)))), oc_2875);
InvokeC(scB_756, "appendChild", ref _mc2823[302], waterW_1847);
InvokeC(waterW_1847, "appendChild", ref _mc2823[303], water_1842);
}
flood_1848 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(440D)), ((V)(64D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_756, "querySelector", ref _mc2823[304], ((V)("#ygpFlood"))));
YW_1849 = (WY_1837 + 2D);
splG_1850 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
wc_1851 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[91], _ln[91], ((V)("ygpWc"))), scF_764);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], ((V)((-20D))), ((V)(YW_1849)), Add(W_739, ((V)(40D))), H_740), wc_1851);
waterF_1852 = InvokeC(water_1842, "cloneNode", ref _mc2823[305], (true ? V.True : V.False));
InvokeC(waterF_1852, "setAttribute", ref _mc2823[306], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_764, "appendChild", ref _mc2823[307], waterF_1852);
ringG_1853 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
rings_1854 = InvokeC(Arr(((V)(LX_1838)), ((V)(506D)), ((V)(274D))), "map", ref _mc2823[308], Fn((V _arrowThis2883, int _argc2876, V x_2882, V _a2879, V _a2880, V _a2881, V[] _rest2877) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[93], _ln[93], x_2882, ((V)((YW_1849 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1853);
}, 1, "", true));
InvokeC(scF_764, "appendChild", ref _mc2823[309], duckG_1845);
InvokeC(scF_764, "appendChild", ref _mc2823[310], ballG_1846);
front_1855 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
spillG_1856 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
f_1857 = new JsStrBuf("");
f_1857.S("<path d=\"M").N((PX_1831 - RX_1833)).S(" ").N(PY_1832).S("A").N(RX_1833).S(" ").N(RY_1834).S(" 0 0 0 ").N((PX_1831 + RX_1833)).S(" ").N(PY_1832).S("L").N(((PX_1831 + RX_1833) - IR_1836)).S(" ").N((PY_1832 + 2D)).S("A").N((RX_1833 - IR_1836)).S(" ").N((RY_1834 - 7D)).S(" 0 0 1 ").N(((PX_1831 - RX_1833) + IR_1836)).S(" ").N((PY_1832 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1857.S("<path d=\"M").N(((PX_1831 - RX_1833) + 8D)).S(" ").N((PY_1832 + 6D)).S("A").N((RX_1833 - 8D)).S(" ").N((RY_1834 - 2D)).S(" 0 0 0 ").N(((PX_1831 + RX_1833) - 8D)).S(" ").N((PY_1832 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2823[311], Fn((V _arrowThis2895, int _argc2884, V _a2886, V _a2887, V _a2888, V _a2889, V[] _rest2885) => {
double yt_2896 = 0;
double yb_2897 = 0;
V c_2892 = default;
V j_2894 = default;
{ V _t2890 = ListOf(_a2886);
{ V _t2891 = GetIdx(_t2890, 0D);
c_2892 = _t2891; }
{ V _t2893 = GetIdx(_t2890, 1D);
j_2894 = _t2893; }
}
yt_2896 = ((PY_1832 + 4D) + (ToNum(j_2894) * TB_1835));
yb_2897 = (yt_2896 + TB_1835);
f_1857.S("<path d=\"M").N((PX_1831 - RX_1833)).S(" ").N(yt_2896).S("A").N(RX_1833).S(" ").N(RY_1834).S(" 0 0 0 ").N((PX_1831 + RX_1833)).S(" ").N(yt_2896).S("L").N((PX_1831 + RX_1833)).S(" ").N(yb_2897).S("A").N(RX_1833).S(" ").N(RY_1834).S(" 0 0 1 ").N((PX_1831 - RX_1833)).S(" ").N(yb_2897).S("Z\" fill=\"").V(c_2892).S("\" stroke=\"").S((SEqN(j_2894, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1831 - RX_1833)).S("\" cy=\"").N((yt_2896 + (TB_1835 / 2D))).S("\" r=\"").N((TB_1835 / 2D)).S("\" fill=\"").V(c_2892).S("\"/><circle cx=\"").N((PX_1831 + RX_1833)).S("\" cy=\"").N((yt_2896 + (TB_1835 / 2D))).S("\" r=\"").N((TB_1835 / 2D)).S("\" fill=\"").V(c_2892).S("\"/>").S("<path d=\"M").N(((PX_1831 - RX_1833) + 12D)).S(" ").N((yt_2896 + 5D)).S("A").N((RX_1833 - 12D)).S(" ").N(RY_1834).S(" 0 0 0 ").N(((PX_1831 + RX_1833) - 12D)).S(" ").N((yt_2896 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2894, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2823[312], Fn((V _arrowThis2906, int _argc2898, V u_2904, V i_2905, V _a2902, V _a2903, V[] _rest2899) => {
double x_2907 = 0;
double y_2908 = 0;
double sc_2909 = 0;
x_2907 = (PX_1831 + ((ToNum(u_2904) * RX_1833) * 0.92));
y_2908 = (((PY_1832 + 4D) + (TB_1835 * 1.5)) + ((RY_1834 * System.Math.Sqrt((1D - ((ToNum(u_2904) * ToNum(u_2904)) * 0.85)))) * 0.98));
sc_2909 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2904) * ToNum(u_2904)) * 0.7))));
f_1857.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2907)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2908)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2909)))).S(")\">").S((NumTruthy((ToNum(i_2905) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1857.S("<circle cx=\"").N((PX_1831 + (RX_1833 * 0.7))).S("\" cy=\"").N((((PY_1832 + 4D) + (TB_1835 * 0.5)) + (RY_1834 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1855, "innerHTML", ((V)(f_1857.Str)), ref _ic2796[805]);
spots_1858 = Arr(Lit(ref _sh[94], _ln[94], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[95], _ln[95], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[96], _ln[96], ((V)(506D)), ((V)((WY_1837 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)(274D)), ((V)((WY_1837 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_828, "forEach", ref _mc2823[313], Fn((V _arrowThis2918, int _argc2910, V fr_2916, V i_2917, V _a2914, V _a2915, V[] _rest2911) => {
return Object_assign(fr_2916, GetK(spots_1858, i_2917), Lit(ref _sh[98], _ln[98], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_828, "forEach", ref _mc2823[319], Fn((V _arrowThis2926, int _argc2919, V fr_2925, V _a2922, V _a2923, V _a2924, V[] _rest2920) => {
MC[] _mc2928 = _mc;
IC[] _ic2927 = _ic;
InvokeC(GetC(fr_2925, "c", ref _ic2927[806]), "hide", ref _mc2928[314], (false ? V.True : V.False));
InvokeC(GetC(fr_2925, "c", ref _ic2927[809]), "yaw", ref _mc2928[315], ((V)((Truthy(GetC(fr_2925, "in", ref _ic2927[808])) ? 0D : (LtN(GetC(fr_2925, "side", ref _ic2927[807]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2925, "c", ref _ic2927[813]), "set", ref _mc2928[316], GetC(fr_2925, "x", ref _ic2927[810]), GetC(fr_2925, "y", ref _ic2927[811]), GetC(fr_2925, "size", ref _ic2927[812]));
InvokeC(GetC(fr_2925, "c", ref _ic2927[814]), "depth", ref _mc2928[317], ((V)(0D)));
InvokeC(GetC(fr_2925, "c", ref _ic2927[815]), "play", ref _mc2928[318], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_821, "yaw", ref _mc2823[320], ((V)(0D)));
InvokeC(me_821, "rot", ref _mc2823[321], ((V)(0D)));
InvokeC(me_821, "depth", ref _mc2823[322], ((V)(0D)));
InvokeC(me_821, "hide", ref _mc2823[323], (false ? V.True : V.False));
InvokeC(me_821, "play", ref _mc2823[324], ((V)("idle")));
InvokeC(GetI(rings_1854, 1), "setAttribute", ref _mc2823[325], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1854, 2), "setAttribute", ref _mc2823[326], ((V)("opacity")), ((V)(0.85)));
vr_1859 = Round(ToNum(v_1828));
LV_1860 = ((vr_1859 >= 100D) ? 2D : ((vr_1859 >= 80D) ? 1D : 0D));
BIG_1861 = ((vr_1859 >= 90D) ? V.True : V.False);
PLAY_1862 = 1300D;
T0p_1863 = tNow_827;
noticeAt_1864 = Add(T0p_1863, ((V)(PLAY_1862)));
fallAt_1865 = Add(noticeAt_1864, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1860));
hitAt_1866 = Add(fallAt_1865, ((V)(560D)));
FX0_1867 = (Truthy(BIG_1861) ? (LX_1838 - 330D) : LX_1838);
meXA_1868 = Fn((V _arrowThis2936, int _argc2929, V t_2935, V _a2932, V _a2933, V _a2934, V[] _rest2930) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1867)), ((V)(LX_1838)), Call(cl_18, V.Undef, ((V)(((ToNum(t_2935) - ToNum(fallAt_1865)) / (ToNum(hitAt_1866) - ToNum(fallAt_1865))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1869 = Fn((V _arrowThis2945, int _argc2937, V lx_2943, V ly_2944, V _a2941, V _a2942, V[] _rest2938) => {
return Lit(ref _sh[99], _ln[99], lx_2943, ly_2944, ((V)((0.45 * ToNum(lx_2943)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2944)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2944)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1870 = Lit(ref _sh[100], _ln[100], Arr(), Arr(), Arr(), Arr());
r4_1871 = Fn((V _arrowThis2953, int _argc2946, V x_2952, V _a2949, V _a2950, V _a2951, V[] _rest2947) => {
return ((V)((Round((ToNum(x_2952) * 10000D)) / 10000D)));
}, 1, "", true);
at_1872 = Fn((V _arrowThis2965, int _argc2954, V e_2960, V x_2961, V y_2962, V sx_2963, V[] _rest2955) => {
MC[] _mc2967 = _mc;
V sy_2964 = default;
sy_2964 = (_argc2954 > 4 ? _rest2955[0] : V.Undef);
return InvokeC(e_2960, "setAttribute", ref _mc2967[327], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, x_2961)).S(" ").V(Call(r2_20, V.Undef, y_2962)).S(") scale(").N(H2966(ToNum(sx_2963))).S(" ").N(H2966(ToNum(sy_2964))).S(")").End())));
}, 5, "", true);
pre_1873 = Call(preScene_1964, V.Undef, ((V)(LV_1860)));
BIGs_1874 = (Truthy(BIG_1861) ? Call(bigScene_1965, V.Undef) : V.Null);
hit_1875 = (false ? V.True : V.False);
WO_1876 = ((V)("#1a5fb0"));
WB_1877 = ((V)("#46aef0"));
WL_1878 = ((V)("#a6e3ff"));
km_1879 = Min(ToNum(k_1827), 1.1);
HSTOP_1880 = (0.06 + (0.06 * km_1879));
H1_1881 = (26D + (130D * km_1879));
R1_1882 = (30D + (92D * Min(ToNum(k_1827), 1.05)));
H2_1883 = (LtN(k_1827, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1827), 1.15))));
WC_1884 = (20D + (34D * km_1879));
CV_1885 = ((Round(ToNum(v_1828)) >= 90D) ? 1D : 0D);
LENS_1886 = (((CV_1885 <= 0D) && (Round(ToNum(v_1828)) >= 80D)) ? V.True : V.False);
T2_1887 = 0.16;
HOLD_1888 = (((T2_1887 + 0.42) + 0.16) + ((CV_1885 >= 1D) ? (0.78 + (0.08 * km_1879)) : ((CV_1885 > 0D) ? 0.25 : 0D)));
T3_1889 = (HOLD_1888 + ((CV_1885 >= 1D) ? 0.22 : 0.3));
POP_1890 = (((H2_1883 > 0D) ? (T3_1889 + 0.52) : 0.45) + HSTOP_1880);
Rq_1891 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1892 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1850);
jetG_1893 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1850);
dropG_1894 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
foam_1895 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)("#ffffff")), WL_1878, ((V)(1.5)), ((V)(0D))), ringL_1892);
foamPatch_1896 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[102], _ln[102], ((V)(100D)), ((V)(21D)), ((V)("#ffffff")), ((V)(0D))), ringL_1892);
{
JsStrBuf d_2968 = null;
d_2968 = JsStrBuf.Local("");
{
double i_2969 = 0;
i_2969 = 0D;
while (true) {
if (!((i_2969 < 16D))) break;
double a_2971 = 0;
double r_2972 = 0;
a_2971 = ((i_2969 / 16D) * ToNum(TAU_22));
r_2972 = (NumTruthy((i_2969 % 2D)) ? 0.62 : 1D);
d_2968.S((NumTruthy(i_2969) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2971) * r_2972) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2971) * r_2972) * 26D)))));
i_2969++;
}
}
InvokeC(foam_1895, "setAttribute", ref _mc2823[328], ((V)("d")), ((V)(string.Concat(d_2968.Str, "Z"))));
}
srings_1897 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2823[329], Fn((V _arrowThis2980, int _argc2973, V d0_2979, V _a2976, V _a2977, V _a2978, V[] _rest2974) => {
return Lit(ref _sh[104], _ln[104], d0_2979, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[103], _ln[103], ((V)(140D)), ((V)(28D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)(0D))), ringL_1892));
}, 1, "", true));
minis_1898 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[816]), V.Undef, ((V)(12D)))).V, "map", ref _mc2823[330], Fn((V _arrowThis2987, int _argc2981, V _a2983, V _a2984, V _a2985, V _a2986, V[] _rest2982) => {
return Lit(ref _sh[106], _ln[106], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[105], _ln[105], ((V)(23D)), ((V)(6.4)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D))), ringL_1892), ((V)((-9D))));
}, 0, "", true));
splats_1899 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[817]), V.Undef, ((V)(12D)))).V, "map", ref _mc2823[331], Fn((V _arrowThis2994, int _argc2988, V _a2990, V _a2991, V _a2992, V _a2993, V[] _rest2989) => {
return Lit(ref _sh[108], _ln[108], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], ((V)(9D)), ((V)(3D)), WL_1878, WB_1877, ((V)(1.2)), ((V)(0D))), ringL_1892), ((V)((-9D))));
}, 0, "", true));
drops_1900 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[819]), V.Undef, ((V)(Round((30D + (110D * km_1879))))))).V, "map", ref _mc2823[332], Fn((V _arrowThis3001, int _argc2995, V _a2997, V _a2998, V _a2999, V _a3000, V[] _rest2996) => {
IC[] _ic3003 = _ic;
V g_3002 = default;
g_3002 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[109], _ln[109], ((V)("display:none"))), dropG_1894);
SetC(g_3002, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1877).S("\" stroke=\"").V(WO_1876).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3003[818]);
return Lit(ref _sh[110], _ln[110], g_3002, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1901 = Fn((V _arrowThis3017, int _argc3004, V x_3010, V y_3011, V vx_3012, V vy_3013, V[] _rest3005) => {
MC[] _mc3029 = _mc;
IC[] _ic3030 = _ic;
V q_3018 = default;
V h_3019 = default;
V r_3014 = default;
V ly_3015 = default;
V ns_3016 = default;
r_3014 = (_argc3004 > 4 ? _rest3005[0] : V.Undef);
ly_3015 = (_argc3004 > 5 ? _rest3005[1] : V.Undef);
ns_3016 = (_argc3004 > 6 ? _rest3005[2] : V.Undef);
q_3018 = InvokeC(drops_1900, "find", ref _mc3029[333], Fn((V _arrowThis3027, int _argc3020, V d_3026, V _a3023, V _a3024, V _a3025, V[] _rest3021) => {
IC[] _ic3028 = _ic;
return (!(Truthy(GetC(d_3026, "on", ref _ic3028[820]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3018))) {
return default;
}
Object_assign(q_3018, Lit(ref _sh[111], _ln[111], ((V)(1D)), x_3010, y_3011, vx_3012, vy_3013, ly_3015, ns_3016));
SetC(GetC(GetC(q_3018, "g", ref _ic3030[821]), "style", ref _ic3030[822]), "display", ((V)("")), ref _ic3030[823]);
r_3014 = ((V)((LtN(r_3014, 5D) ? (Round((ToNum(r_3014) * 2D)) / 2D) : Round(ToNum(r_3014)))));
if (SEq(GetC(q_3018, "r", ref _ic3030[824]), r_3014)) {
return default;
}
SetC(q_3018, "r", r_3014, ref _ic3030[825]);
InvokeC(GetC(GetC(q_3018, "g", ref _ic3030[826]), "firstChild", ref _ic3030[827]), "setAttribute", ref _mc3029[334], ((V)("r")), r_3014);
h_3019 = GetC(GetC(q_3018, "g", ref _ic3030[828]), "lastChild", ref _ic3030[829]);
InvokeC(h_3019, "setAttribute", ref _mc3029[335], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3014) * 0.32)))));
InvokeC(h_3019, "setAttribute", ref _mc3029[336], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3014)) * 0.35)))));
InvokeC(h_3019, "setAttribute", ref _mc3029[337], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3014)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1902 = Fn((V _arrowThis3039, int _argc3031, V x_3037, V y_3038, V _a3035, V _a3036, V[] _rest3032) => {
return (((System.Math.Abs((ToNum(x_3037) - PX_1831)) < ((RX_1833 - IR_1836) - 8D)) && LtN(y_3038, (WY_1837 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1903 = ((V)(0D));
land_1904 = Fn((V _arrowThis3048, int _argc3040, V x_3046, V y_3047, V _a3044, V _a3045, V[] _rest3041) => {
MC[] _mc3060 = _mc;
V L2_3049 = default;
V q_3050 = default;
L2_3049 = (Truthy(Call(inPool_1902, V.Undef, x_3046, y_3047)) ? minis_1898 : splats_1899);
q_3050 = (InvokeC(L2_3049, "find", ref _mc3060[338], Fn((V _arrowThis3058, int _argc3051, V o_3057, V _a3054, V _a3055, V _a3056, V[] _rest3052) => {
IC[] _ic3059 = _ic;
return (((ToNum(su_1903) - ToNum(GetC(o_3057, "t0", ref _ic3059[830]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3061 && Truthy(_t3061) ? _t3061 : GetI(L2_3049, 0));
Object_assign(q_3050, Lit(ref _sh[112], _ln[112], su_1903, x_3046, y_3047));
return default;
}, 2, "", true);
crowns_1905 = InvokeC(Arr(Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)((H1_1881 * ((CV_1885 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1882)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[118], _ln[118], ((V)(T3_1889)), ((V)((H1_1881 * 0.45))), ((V)((R1_1882 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1883 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2823[339], Fn((V _arrowThis3069, int _argc3062, V c_3068, V _a3065, V _a3066, V _a3067, V[] _rest3063) => {
return Object_assign(c_3068, Lit(ref _sh[116], _ln[116], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], WL_1878, WO_1876, ((V)(2.2)), ((V)("round"))), jetG_1893), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], WB_1877, WO_1876, ((V)(2.2)), ((V)("round"))), jetG_1893), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), jetG_1893)));
}, 1, "", true));
colE_1907 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], WB_1877, WO_1876, ((V)(2.4)), ((V)("round"))), jetG_1893);
colC_1908 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], WL_1878), jetG_1893);
colH_1909 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), jetG_1893);
InvokeC(InvokeC(InvokeC(crowns_1905, "slice", ref _mc2823[341]), "reverse", ref _mc2823[342]), "forEach", ref _mc2823[343], Fn((V _arrowThis3077, int _argc3070, V c_3076, V _a3073, V _a3074, V _a3075, V[] _rest3071) => {
MC[] _mc3079 = _mc;
IC[] _ic3078 = _ic;
return InvokeC(jetG_1893, "insertBefore", ref _mc3079[340], GetC(c_3076, "b", ref _ic3078[831]), GetC(jetG_1893, "firstChild", ref _ic3078[832]));
}, 1, "", true));
InvokeC(crowns_1905, "forEach", ref _mc2823[346], Fn((V _arrowThis3087, int _argc3080, V c_3086, V _a3083, V _a3084, V _a3085, V[] _rest3081) => {
MC[] _mc3089 = _mc;
IC[] _ic3088 = _ic;
InvokeC(jetG_1893, "appendChild", ref _mc3089[344], GetC(c_3086, "f", ref _ic3088[833]));
InvokeC(jetG_1893, "appendChild", ref _mc3089[345], GetC(c_3086, "hl", ref _ic3088[834]));
return default;
}, 1, "", true));
headOut_1910 = 0D;
colD_1911 = Fn((V _arrowThis3101, int _argc3090, V h_3096, V wb_3097, V wn_3098, V rh_3099, V[] _rest3091) => {
V yc_3102 = default;
V yn_3103 = default;
V X_3104 = default;
V Y_3105 = default;
V dx_3100 = default;
dx_3100 = (_argc3090 > 4 ? _rest3091[0] : V.Undef);
rh_3099 = ((V)(Min(ToNum(rh_3099), (ToNum(h_3096) / 2.6))));
yc_3102 = Add(((V)((-ToNum(h_3096)))), rh_3099);
yn_3103 = Add(yc_3102, ((V)((ToNum(rh_3099) * 0.7))));
X_3104 = Fn((V _arrowThis3113, int _argc3106, V x_3112, V _a3109, V _a3110, V _a3111, V[] _rest3107) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1838)), dx_3100), x_3112));
}, 1, "", true);
Y_3105 = Fn((V _arrowThis3121, int _argc3114, V y_3120, V _a3117, V _a3118, V _a3119, V[] _rest3115) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1837)), y_3120));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3104, V.Undef, ((V)((-ToNum(wb_3097)))))).S(" ").V(Call(Y_3105, V.Undef, ((V)(0D)))).S("C").V(Call(X_3104, V.Undef, ((V)(((-ToNum(wb_3097)) * 0.55))))).S(" ").V(Call(Y_3105, V.Undef, ((V)(((-ToNum(h_3096)) * 0.15))))).S(" ").V(Call(X_3104, V.Undef, ((V)((-ToNum(wn_3098)))))).S(" ").V(Call(Y_3105, V.Undef, ((V)(((-ToNum(h_3096)) * 0.42))))).S(" ").V(Call(X_3104, V.Undef, ((V)((-ToNum(wn_3098)))))).S(" ").V(Call(Y_3105, V.Undef, yn_3103)).S("C").V(Call(X_3104, V.Undef, ((V)((-ToNum(wn_3098)))))).S(" ").V(Call(Y_3105, V.Undef, ((V)((ToNum(yn_3103) - (ToNum(rh_3099) * 0.3)))))).S(" ").V(Call(X_3104, V.Undef, ((V)((-ToNum(rh_3099)))))).S(" ").V(Call(Y_3105, V.Undef, Add(yc_3102, ((V)((ToNum(rh_3099) * 0.3)))))).S(" ").V(Call(X_3104, V.Undef, ((V)((-ToNum(rh_3099)))))).S(" ").V(Call(Y_3105, V.Undef, yc_3102)).S("A").V(Call(r2_20, V.Undef, rh_3099)).S(" ").V(Call(r2_20, V.Undef, rh_3099)).S(" 0 0 1 ").V(Call(X_3104, V.Undef, rh_3099)).S(" ").V(Call(Y_3105, V.Undef, yc_3102)).S("C").V(Call(X_3104, V.Undef, rh_3099)).S(" ").V(Call(Y_3105, V.Undef, Add(yc_3102, ((V)((ToNum(rh_3099) * 0.3)))))).S(" ").V(Call(X_3104, V.Undef, wn_3098)).S(" ").V(Call(Y_3105, V.Undef, ((V)((ToNum(yn_3103) - (ToNum(rh_3099) * 0.3)))))).S(" ").V(Call(X_3104, V.Undef, wn_3098)).S(" ").V(Call(Y_3105, V.Undef, yn_3103)).S("C").V(Call(X_3104, V.Undef, wn_3098)).S(" ").V(Call(Y_3105, V.Undef, ((V)(((-ToNum(h_3096)) * 0.42))))).S(" ").V(Call(X_3104, V.Undef, ((V)((ToNum(wb_3097) * 0.55))))).S(" ").V(Call(Y_3105, V.Undef, ((V)(((-ToNum(h_3096)) * 0.15))))).S(" ").V(Call(X_3104, V.Undef, wb_3097)).S(" ").V(Call(Y_3105, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1913 = (GeN(k_1827, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[122], _ln[122], ((V)(0D))), scB_756) : V.Null);
if (Truthy(bow_1913)) {
SetC(bow_1913, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2823[347], Fn((V _arrowThis3130, int _argc3122, V c_3128, V i_3129, V _a3126, V _a3127, V[] _rest3123) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1838 - 300D) + (ToNum(i_3129) * 9D))).S(" ").N((WY_1837 - 10D)).S("A").N((300D - (ToNum(i_3129) * 9D))).S(" ").N((210D - (ToNum(i_3129) * 7D))).S(" 0 0 1 ").N(((LX_1838 + 300D) - (ToNum(i_3129) * 9D))).S(" ").N((WY_1837 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3128).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2823[348], ((V)(""))), ref _ic2796[835]);
}
if (Truthy(bow_1913)) {
InvokeC(scB_756, "insertBefore", ref _mc2823[349], bow_1913, waterW_1847);
}
if (GeN(k_1827, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2823[351], ((V)(0D)), ((V)((GtN(k_1827, 0.7) ? 7D : 4D)))), "forEach", ref _mc2823[352], Fn((V _arrowThis3139, int _argc3131, V u_3137, V i_3138, V _a3135, V _a3136, V[] _rest3132) => {
MC[] _mc3153 = _mc;
IC[] _ic3152 = _ic;
double x_3140 = 0;
double y0_3141 = 0;
V e_3142 = default;
V pd_3143 = default;
x_3140 = (PX_1831 + (ToNum(u_3137) * RX_1833));
y0_3141 = ((PY_1832 + 4D) + ((RY_1834 * System.Math.Sqrt((1D - (ToNum(u_3137) * ToNum(u_3137))))) * 0.95));
e_3142 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], Call(Fn((V _arrowThis3151, int _argc3144, V hw_3150, V _a3147, V _a3148, V _a3149, V[] _rest3145) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-ToNum(hw_3150)))))).S(" 0Q").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3150)) - 3D))))).S(" 22 ").V(Call(r2_20, V.Undef, ((V)(((-ToNum(hw_3150)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3150))).S("Q0 ").V(Call(r2_20, V.Undef, Add(((V)(50D)), hw_3150))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(hw_3150) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(40D)), hw_3150))).S("Q").V(Call(r2_20, V.Undef, Add(hw_3150, ((V)(3D))))).S(" 22 ").V(Call(r2_20, V.Undef, hw_3150)).S(" 0Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3138) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D))), spillG_1856);
pd_3143 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[124], _ln[124], ((V)(40D)), ((V)(8D)), ((V)("#8fd6ff")), ((V)(0.7)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(x_3140)))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3141 + 50D))))).S(") scale(0.02)").End()))), spillG_1856);
PushC(GetC(fx_1870, "spills", ref _ic3152[836]), ref _mc3153[350], Lit(ref _sh[125], _ln[125], e_3142, pd_3143, ((V)(x_3140)), ((V)((y0_3141 + 50D))), ((V)((0.12 + (ToNum(i_3138) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_828, "forEach", ref _mc2823[354], Fn((V _arrowThis3161, int _argc3154, V fr_3160, V _a3157, V _a3158, V _a3159, V[] _rest3155) => {
MC[] _mc3163 = _mc;
IC[] _ic3162 = _ic;
SetC(fr_3160, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[126], _ln[126], ((V)(50D)), ((V)(10D)), ((V)("#8fd6ff")), ((V)(0.75)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3160, "x", ref _ic3162[837])).S(" ").V((Truthy(GetC(fr_3160, "in", ref _ic3162[839])) ? ((V)((-99D))) : Add(GetC(fr_3160, "y", ref _ic3162[838]), ((V)(2D))))).S(") scale(0.02)").End())))), ref _ic3162[840]);
InvokeC(scB_756, "insertBefore", ref _mc3163[353], GetC(fr_3160, "pud", ref _ic3162[841]), waterW_1847);
SetC(fr_3160, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3160, "x", ref _ic3162[842])).S(" ").N((ToNum(GetC(fr_3160, "y", ref _ic3162[843])) - 40D)).S(")").End()))), scF_764), ref _ic3162[844]);
return default;
}, 1, "", true));
U0_1915 = 0.04;
F0_1916 = ((CV_1885 >= 1D) ? 0.72 : 0.66);
F1_1917 = (F0_1916 + ((CV_1885 >= 1D) ? 0.26 : 0.24));
CR0_1918 = U0_1915;
CR1_1919 = F1_1917;
CBR_1920 = (F0_1916 - 0.12);
CH_1921 = (CR1_1919 + ((CV_1885 >= 1D) ? (0.12 + (0.08 * km_1879)) : 0.1));
CD_1922 = (CH_1921 + ((CV_1885 >= 1D) ? 0.55 : 0.5));
CTOP_1923 = (-30D);
cvId_1924 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1891, V.Undef)) * 1000000D))).End()));
cvG_1925 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[128], _ln[128], ((V)("display:none"))), scF_764);
lensG_1926 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
SetC(cvG_1925, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1924).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient></defs>").End())), ref _ic2796[845]);
plG_1927 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1925);
cvBody_1928 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1924).S("g)").End()))), plG_1927);
cvLight_1929 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("#a6e3ff")), ((V)(0.35))), plG_1927);
cvFoam_1930 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), plG_1927);
cvEdge_1931 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("none")), WO_1876, ((V)(3D)), ((V)("round"))), plG_1927);
SH_1932 = Add(H_740, ((V)(200D)));
fallG_1933 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1925);
sheet_1934 = Fn((V _arrowThis3171, int _argc3164, V y_3170, V _a3167, V _a3168, V _a3169, V[] _rest3165) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[133], _ln[133], ((V)((-40D))), y_3170, Add(W_739, ((V)(80D))), SH_1932, ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1924).S("g)").End())), ((V)(0D))), fallG_1933);
}, 1, "", true);
shB_1935 = Call(sheet_1934, V.Undef, ((V)((-ToNum(SH_1932)))));
shT_1936 = Call(sheet_1934, V.Undef, ((V)(0D)));
stB_1937 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[134], _ln[134], ((V)(0D))), fallG_1933);
stT_1938 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)(0D))), fallG_1933);
cvIn_1939 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, cvG_1925);
caus_1940 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[846]), V.Undef, ((V)(((CV_1885 > 0D) ? 7D : 0D))))).V, "map", ref _mc2823[355], Fn((V _arrowThis3178, int _argc3172, V _a3174, V _a3175, V _a3176, V _a3177, V[] _rest3173) => {
return Lit(ref _sh[137], _ln[137], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[136], _ln[136], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1891, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1891, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0D))), cvIn_1939), ((V)((ToNum(Call(Rq_1891, V.Undef)) * ToNum(W_739)))), ((V)((30D + (ToNum(Call(Rq_1891, V.Undef)) * (ToNum(H_740) - 60D))))), ((V)(((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1941 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[847]), V.Undef, ((V)(((CV_1885 > 0D) ? 16D : 0D))))).V, "map", ref _mc2823[356], Fn((V _arrowThis3185, int _argc3179, V _a3181, V _a3182, V _a3183, V _a3184, V[] _rest3180) => {
return Lit(ref _sh[139], _ln[139], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[138], _ln[138], ((V)(Round((2.5 + (ToNum(Call(Rq_1891, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6)), ((V)(0D))), cvIn_1939), ((V)((ToNum(Call(Rq_1891, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * (0.3 + (ToNum(Call(Rq_1891, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1891, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1891, V.Undef)) * 6D))));
}, 0, "", true));
strk_1942 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[848]), V.Undef, ((V)(((CV_1885 > 0D) ? 6D : 0D))))).V, "map", ref _mc2823[357], Fn((V _arrowThis3192, int _argc3186, V _a3188, V _a3189, V _a3190, V _a3191, V[] _rest3187) => {
return Lit(ref _sh[141], _ln[141], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], ((V)("M0 0q12 50 0 100")), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0D))), cvIn_1939), ((V)((ToNum(Call(Rq_1891, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * ToNum(Call(Rq_1891, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1891, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1943 = 7D;
blg_1944 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[849]), V.Undef, ((V)(nB_1943)))).V, "map", ref _mc2823[358], Fn((V _arrowThis3201, int _argc3193, V __3199, V i_3200, V _a3197, V _a3198, V[] _rest3194) => {
return Lit(ref _sh[142], _ln[142], ((V)((ToNum(Add(Add(i_3200, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 0.3))))) / nB_1943))), ((V)(((0.56 + (ToNum(Call(Rq_1891, V.Undef)) * 0.12)) / nB_1943))), ((V)((28D + (ToNum(Call(Rq_1891, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1945 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[850]), V.Undef, ((V)(3D)))).V, "map", ref _mc2823[359], Fn((V _arrowThis3211, int _argc3202, V __3208, V i_3209, V a_3210, V _a3207, V[] _rest3203) => {
return Lit(ref _sh[143], _ln[143], ((V)((ToNum(Add(Add(i_3209, ((V)(0.3))), ((V)((ToNum(Call(Rq_1891, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3210))))), ((V)((11D + (ToNum(Call(Rq_1891, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1891, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1946 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[851]), V.Undef, ((V)(9D)))).V, "map", ref _mc2823[360], Fn((V _arrowThis3220, int _argc3212, V __3218, V i_3219, V _a3216, V _a3217, V[] _rest3213) => {
return Lit(ref _sh[144], _ln[144], ((V)((ToNum(Add(Add(i_3219, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1891, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1891, V.Undef)) * 9D)))));
}, 2, "", true));
if ((CV_1885 > 0D)) {
V bt_3221 = default;
V tp_3222 = default;
V wd_3223 = default;
double N_3224 = 0;
V pl_3225 = default;
V strip_3226 = default;
bt_3221 = Arr();
tp_3222 = Arr();
wd_3223 = Add(W_739, ((V)(80D)));
N_3224 = 172D;
{
double i_3227 = 0;
i_3227 = 0D;
while (true) {
if (!((i_3227 <= N_3224))) break;
double u_3229 = 0;
double x_3230 = 0;
double b_3231 = 0;
double f_3232 = 0;
double hu_3233 = 0;
u_3229 = (i_3227 / N_3224);
x_3230 = ((-40D) + (ToNum(wd_3223) * u_3229));
b_3231 = 0D;
f_3232 = 0D;
hu_3233 = 0D;
{
foreach (V _k3234 in new JsIter(blg_1944)) {
V q_3235 = default;
q_3235 = _k3234;
double d_3236 = 0;
d_3236 = ((u_3229 - ToNum(GetC(q_3235, "u", ref _ic2796[852]))) / ToNum(GetC(q_3235, "r", ref _ic2796[853])));
if (((d_3236 * d_3236) < 1D)) {
b_3231 = Max(b_3231, (ToNum(GetC(q_3235, "A", ref _ic2796[854])) * System.Math.Sqrt((1D - (d_3236 * d_3236)))));
}
}
}
{
foreach (V _k3237 in new JsIter(fng_1945)) {
V q_3238 = default;
q_3238 = _k3237;
double d_3239 = 0;
d_3239 = (((u_3229 - ToNum(GetC(q_3238, "u", ref _ic2796[855]))) * ToNum(wd_3223)) / ToNum(GetC(q_3238, "w", ref _ic2796[856])));
if (((d_3239 * d_3239) < 1D)) {
f_3232 = Max(f_3232, ((ToNum(GetC(q_3238, "L", ref _ic2796[857])) - ToNum(GetC(q_3238, "w", ref _ic2796[858]))) + (ToNum(GetC(q_3238, "w", ref _ic2796[859])) * System.Math.Sqrt((1D - (d_3239 * d_3239))))));
}
}
}
{
foreach (V _k3240 in new JsIter(hmp_1946)) {
V q_3241 = default;
q_3241 = _k3240;
double d_3242 = 0;
d_3242 = ((u_3229 - ToNum(GetC(q_3241, "u", ref _ic2796[860]))) / ToNum(GetC(q_3241, "r", ref _ic2796[861])));
if (((d_3242 * d_3242) < 1D)) {
hu_3233 = Max(hu_3233, (ToNum(GetC(q_3241, "A", ref _ic2796[862])) * System.Math.Sqrt((1D - (d_3242 * d_3242)))));
}
}
}
PushC(bt_3221, ref _mc2823[361], Arr(((V)(x_3230)), ((V)((Max(b_3231, f_3232) + (3D * FdLibm.Sin((u_3229 * 23D))))))));
PushC(tp_3222, ref _mc2823[362], Arr(((V)(x_3230)), ((V)(((-hu_3233) + (3D * FdLibm.Sin((u_3229 * 17D))))))));
i_3227++;
}
}
pl_3225 = Fn((V _arrowThis3251, int _argc3243, V a_3249, V dy_3250, V _a3247, V _a3248, V[] _rest3244) => {
MC[] _mc3261 = _mc;
return InvokeC(InvokeC(a_3249, "map", ref _mc3261[363], Fn((V _arrowThis3260, int _argc3252, V p_3258, V i_3259, V _a3256, V _a3257, V[] _rest3253) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_3259) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_3258, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_3258, 1), dy_3250))).End()));
}, 2, "", true)), "join", ref _mc3261[364], ((V)("")));
}, 2, "", true);
strip_3226 = Fn((V _arrowThis3273, int _argc3262, V g_3268, V a_3269, V y_3270, V col_3271, V[] _rest3263) => {
IC[] _ic3274 = _ic;
V dy_3272 = default;
dy_3272 = (_argc3262 > 4 ? _rest3263[0] : V.Undef);
SetC(g_3268, "innerHTML", ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pl_3225, V.Undef, a_3269, ((V)(0D)))).S("L").V(Add(W_739, ((V)(40D)))).S(" ").V(y_3270).S("L-40 ").V(y_3270).S("Z\" fill=\"").V(col_3271).S("\"/><path d=\"").V(Call(pl_3225, V.Undef, a_3269, dy_3272)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.7\"/><path d=\"").V(Call(pl_3225, V.Undef, a_3269, ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V(WO_1876).S("\" stroke-width=\"3\" stroke-linejoin=\"round\"/>").End())), ref _ic3274[863]);
return default;
}, 5, "", true);
Call(strip_3226, V.Undef, stB_1937, bt_3221, ((V)((-8D))), ((V)("#2479d6")), ((V)((-9D))));
Call(strip_3226, V.Undef, stT_1938, tp_3222, ((V)(8D)), ((V)("#62c6f8")), ((V)(9D)));
}
fdr_1947 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[865]), V.Undef, ((V)(((CV_1885 >= 1D) ? 14D : ((CV_1885 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2823[366], Fn((V _arrowThis3281, int _argc3275, V _a3277, V _a3278, V _a3279, V _a3280, V[] _rest3276) => {
MC[] _mc3284 = _mc;
IC[] _ic3285 = _ic;
V g_3282 = default;
double r_3283 = 0;
g_3282 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[145], _ln[145], ((V)("display:none"))), cvG_1925);
r_3283 = (5D + (ToNum(Call(Rq_1891, V.Undef)) * 9D));
InvokeC(cvG_1925, "insertBefore", ref _mc3284[365], g_3282, plG_1927);
SetC(g_3282, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3283)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3283 * 1.25))))).S("\" fill=\"").V(WB_1877).S("\" stroke=\"").V(WO_1876).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3283 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3283) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3283) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3285[864]);
return Lit(ref _sh[146], _ln[146], g_3282, ((V)(((CV_1885 >= 1D) ? (20D + (ToNum(Call(Rq_1891, V.Undef)) * (ToNum(W_739) - 40D))) : (PX_1831 + (((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 0.6) * ToNum(W_739)))))), ((V)(((F0_1916 - 0.14) + (ToNum(Call(Rq_1891, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1891, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1948 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[866]), V.Undef, ((V)(((CV_1885 >= 1D) ? 26D : ((CV_1885 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2823[367], Fn((V _arrowThis3292, int _argc3286, V _a3288, V _a3289, V _a3290, V _a3291, V[] _rest3287) => {
return Lit(ref _sh[148], _ln[148], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[147], _ln[147], ((V)(Round((3D + (ToNum(Call(Rq_1891, V.Undef)) * 6D))))), WB_1877, WO_1876, ((V)(2D)), ((V)(0D))), cvG_1925), ((V)(0D)));
}, 0, "", true));
nL_1949 = ((CV_1885 >= 1D) ? Round((6D + (4D * km_1879))) : ((CV_1885 > 0D) ? 4D : (Truthy(LENS_1886) ? 11D : 0D)));
eTop_1950 = Fn((V _arrowThis3300, int _argc3293, V y0_3299, V _a3296, V _a3297, V _a3298, V[] _rest3294) => {
return ((V)((CH_1921 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3299) - CTOP_1923) / (ToNum(Add(H_740, ((V)(110D)))) - CTOP_1923)))), ((V)(0D)), ((V)(1D))))) * (CD_1922 - CH_1921)))));
}, 1, "", true);
lens_1951 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2796[868]), V.Undef, ((V)(nL_1949)))).V, "map", ref _mc2823[369], Fn((V _arrowThis3309, int _argc3301, V __3307, V i_3308, V _a3305, V _a3306, V[] _rest3302) => {
MC[] _mc3314 = _mc;
IC[] _ic3315 = _ic;
double r_3310 = 0;
V g_3311 = default;
double y0_3312 = 0;
V tr_3313 = default;
r_3310 = (Truthy(LENS_1886) ? (15D + (ToNum(Call(Rq_1891, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1891, V.Undef)) * 12D)));
g_3311 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[149], _ln[149], ((V)(0D))), lensG_1926);
y0_3312 = ((CV_1885 >= 1D) ? (16D + (ToNum(Call(Rq_1891, V.Undef)) * (ToNum(H_740) - 66D))) : ((CV_1885 > 0D) ? ((ToNum(H_740) * 0.22) + ((ToNum(Call(Rq_1891, V.Undef)) * ToNum(H_740)) * 0.5)) : ((ToNum(H_740) * 0.1) + (ToNum(Call(Rq_1891, V.Undef)) * ((ToNum(H_740) * 0.8) - 50D)))));
tr_3313 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[150], _ln[150], ((V)("M0 -90V0")), ((V)("#e6f6ff")), ((V)(0.5)), ((V)("none")), Call(r2_20, V.Undef, ((V)((r_3310 * 0.7)))), ((V)(0D))));
InvokeC(lensG_1926, "insertBefore", ref _mc3314[368], tr_3313, g_3311);
SetC(g_3311, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3310)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3310 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3310) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3310)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3310 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3310) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3310) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3310) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3310) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3310 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3310) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3315[867]);
return Lit(ref _sh[151], _ln[151], g_3311, tr_3313, ((V)(r_3310)), ((V)((((CV_1885 > 0D) && (CV_1885 < 1D)) ? (PX_1831 + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1891, V.Undef)) * (ToNum(W_739) - 60D)))))), ((V)(y0_3312)), ((CV_1885 >= 1D) ? Call(eTop_1950, V.Undef, ((V)(y0_3312))) : ((V)(((CV_1885 > 0D) ? ((CH_1921 + 0.06) + (ToNum(Call(Rq_1891, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1891, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1891, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1891, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1891, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1891, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1952 = 0D;
cvHit_1953 = 0D;
cvFell_1954 = 0D;
cvIO_1955 = 0D;
cvB_1956 = Lit(ref _sh[152], _ln[152], ((V)(PX_1831)), ((V)(WY_1837)), ((V)(150D)), ((V)(WY_1837)));
shakeOff_1959 = Fn((V _arrowThis3325, int _argc3316, V fr_3322, V q_3323, V E_3324, V _a3321, V[] _rest3317) => {
IC[] _ic3328 = _ic;
double s_3326 = 0;
double dec_3327 = 0;
s_3326 = (ToNum(q_3323) / 0.55);
dec_3327 = (1D - s_3326);
SetC(E_3324, "spin", Add((GetC(E_3324, "spin", ref _ic3328[869]) is var _t3329 && Truthy(_t3329) ? _t3329 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3323) * ToNum(TAU_22)) * 6.5))) * dec_3327)))), ref _ic3328[870]);
SetC(E_3324, "sq", Add((GetC(E_3324, "sq", ref _ic3328[871]) is var _t3330 && Truthy(_t3330) ? _t3330 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3323) * ToNum(TAU_22)) * 13D))) * dec_3327)))), ref _ic3328[872]);
SetC(E_3324, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3323) * ToNum(TAU_22)) * 6.5))))), ref _ic3328[873]);
SetC(E_3324, "earR", ((V)((-ToNum(GetC(E_3324, "earL", ref _ic3328[874]))))), ref _ic3328[875]);
SetC(E_3324, "close", ((V)(1D)), ref _ic3328[876]);
SetC(E_3324, "open", ((V)(0.3)), ref _ic3328[877]);
SetC(fr_3322, "flT", ((V)((ToNum((GetC(fr_3322, "flT", ref _ic3328[878]) is var _t3331 && Truthy(_t3331) ? _t3331 : ((V)(0D)))) - (1D / 60D)))), ref _ic3328[879]);
if ((LeN(GetC(fr_3322, "flT", ref _ic3328[880]), 0D) && (s_3326 < 0.85))) {
double dir_3332 = 0;
SetC(fr_3322, "flT", ((V)(0.03)), ref _ic3328[881]);
dir_3332 = (LtN(Call(Rq_1891, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1901, V.Undef, Add(Add(GetC(fr_3322, "x", ref _ic3328[882]), (GetC(fr_3322, "dx", ref _ic3328[883]) is var _t3333 && Truthy(_t3333) ? _t3333 : ((V)(0D)))), ((V)((dir_3332 * 16D)))), ((V)(((Truthy(GetC(fr_3322, "in", ref _ic3328[885])) ? (WY_1837 - 24D) : (ToNum(GetC(fr_3322, "y", ref _ic3328[884])) - 44D)) + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3332 * (120D + (ToNum(Call(Rq_1891, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1891, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1891, V.Undef)) * 3D)))), (Truthy(GetC(fr_3322, "in", ref _ic3328[887])) ? ((V)((WY_1837 + 4D))) : Add(GetC(fr_3322, "y", ref _ic3328[886]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1960 = Fn((V _arrowThis3344, int _argc3334, V fr_3340, V q_3341, V E_3342, V i_3343, V[] _rest3335) => {
IC[] _ic3347 = _ic;
double hp_3345 = 0;
double dn_3346 = 0;
hp_3345 = (Truthy(GetC(fr_3340, "in", ref _ic3347[888])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3341) * ToNum(TAU_22)) / 0.5))), i_3343)))));
dn_3346 = (Truthy(GetC(fr_3340, "in", ref _ic3347[889])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3341) * ToNum(TAU_22)) / 0.5))), i_3343))))));
Object_assign(E_3342, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3345))), ((V)((((-0.12) * hp_3345) + (0.13 * dn_3346)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3341) * 9D))), i_3343)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3341) * 14D))), i_3343))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3341) * 14D))), i_3343))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1838 - ToNum(GetC(fr_3340, "x", ref _ic3347[890]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1961 = Arr(scB_756, scF_764);
DROP_1962 = (41D * ((Round(ToNum(v_1828)) >= 100D) ? 0.7 : ((Round(ToNum(v_1828)) >= 90D) ? 0.3 : 0D)));
lvlY_1963 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3348, int _argc3349, V dt_3355, V t_3356, V _a3353, V _a3354, V[] _rest3350) => {
MC[] _mc3364 = _mc;
IC[] _ic3370 = _ic;
double ts_3357 = 0;
V meY_3358 = default;
if (_self3348.IsNullish) _self3348 = GlobalV;
if (Truthy((((DROP_1962 > 0D) ? V.True : V.False) is var _t3359 && !Truthy(_t3359) ? _t3359 : hit_1875))) {
double w_3360 = 0;
V a_3361 = default;
V y_3362 = default;
w_3360 = (((ToNum(t_3356) - ToNum(hitAt_1866)) / 1000D) - HSTOP_1880);
a_3361 = Call(cl_18, V.Undef, ((V)(((w_3360 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3362 = Call(r2_20, V.Undef, ((V)(((DROP_1962 * (1D - Pow((1D - ToNum(a_3361)), 3D))) + (GeN(a_3361, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3360 - 0.58)) * 3D))) * FdLibm.Sin(((w_3360 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3362, lvlY_1963)) {
V tr_3363 = default;
lvlY_1963 = y_3362;
tr_3363 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3362).S(")").End()));
InvokeC(water_1842, "setAttribute", ref _mc3364[370], ((V)("transform")), tr_3363);
InvokeC(waterF_1852, "setAttribute", ref _mc3364[371], ((V)("transform")), tr_3363);
InvokeC(ringG_1853, "setAttribute", ref _mc3364[372], ((V)("transform")), tr_3363);
InvokeC(duckG_1845, "setAttribute", ref _mc3364[373], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1831 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1837 + 2D))), y_3362))).S(")").End())));
InvokeC(ballG_1846, "setAttribute", ref _mc3364[374], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1831 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1837 + 2D))), y_3362))).S(")").End())));
}
}
ts_3357 = ((ToNum(t_3356) - ToNum(T0p_1863)) / 1000D);
InvokeC(pre_1873, "update", ref _mc3364[375], t_3356, dt_3355, hit_1875);
if (Truthy(BIGs_1874)) {
InvokeC(BIGs_1874, "frame", ref _mc3364[376], t_3356, dt_3355);
}
if (!(Truthy(hit_1875))) {
V u_3365 = default;
V y_3366 = default;
u_3365 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3356) - ToNum(fallAt_1865)) / (ToNum(hitAt_1866) - ToNum(fallAt_1865))))), ((V)(0D)), ((V)(1D)));
y_3366 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1837 + 48D))), ((V)((ToNum(u_3365) * ToNum(u_3365)))));
InvokeC(me_821, "set", ref _mc3364[377], Call(lerp_19, V.Undef, ((V)(FX0_1867)), ((V)(LX_1838)), u_3365), y_3366, ((V)(128D)));
InvokeC(me_821, "rot", ref _mc3364[378], ((V)(((4D * FdLibm.Sin((ts_3357 * 9D))) + (Truthy(BIG_1861) ? (16D * (1D - ToNum(u_3365))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_821, "pose", ref _mc3364[379], NewObj(6).Spread(Call(HUP_832, V.Undef, ((V)(ts_3357)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1859 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1859 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3357 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3357 * 19D))))))).V);
InvokeC(me_821, "hide", ref _mc3364[380], (Lt(t_3356, fallAt_1865) ? V.True : V.False));
if (Ge(t_3356, hitAt_1866)) {
hit_1875 = (true ? V.True : V.False);
InvokeC(pre_1873, "commit", ref _mc3364[381]);
Call(boom_1966, V.Undef, t_3356);
if (Truthy(BIGs_1874)) {
InvokeC(BIGs_1874, "afterBoom", ref _mc3364[382]);
}
}
} else {
double u_3367 = 0;
u_3367 = ((ToNum(t_3356) - ToNum(hitAt_1866)) / 1000D);
InvokeC(me_821, "rot", ref _mc3364[383], ((V)(0D)));
InvokeC(GetI(rings_1854, 0), "setAttribute", ref _mc3364[384], ((V)("opacity")), ((V)(((u_3367 < POP_1890) ? 0D : 0.85))));
if ((u_3367 < HSTOP_1880)) {
InvokeC(me_821, "hide", ref _mc3364[385], (false ? V.True : V.False));
InvokeC(me_821, "set", ref _mc3364[386], ((V)(LX_1838)), ((V)((WY_1837 + 30D))), ((V)(128D)));
InvokeC(me_821, "pose", ref _mc3364[387], Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3367 < POP_1890)) {
InvokeC(me_821, "hide", ref _mc3364[388], (true ? V.True : V.False));
} else {
double q_3368 = 0;
V E_3369 = default;
q_3368 = (u_3367 - POP_1890);
E_3369 = Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(1D)));
InvokeC(me_821, "hide", ref _mc3364[389], (false ? V.True : V.False));
InvokeC(me_821, "set", ref _mc3364[390], ((V)(LX_1838)), ((V)((((WY_1837 + 36D) + (FdLibm.Sin((u_3367 * 3D)) * 2D)) + ((q_3368 < 0.22) ? ((0.22 - q_3368) * 60D) : 0D)))), ((V)(128D)));
if ((q_3368 < 0.22)) {
Object_assign(E_3369, Lit(ref _sh[156], _ln[156], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3368 < 0.34)) {
Object_assign(E_3369, Lit(ref _sh[157], _ln[157], ((V)(((0.2 * (0.34 - q_3368)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3368 < 0.89)) {
Call(shakeOff_1959, V.Undef, (GetC(me_821, "fr", ref _ic3370[891]) is var _t3371 && Truthy(_t3371) ? _t3371 : SetC(me_821, "fr", Lit(ref _sh[158], _ln[158], ((V)(LX_1838)), ((V)(1D))), ref _ic3370[892])), ((V)((q_3368 - 0.34))), E_3369);
} else {
Call(laugh_1960, V.Undef, Lit(ref _sh[159], _ln[159], ((V)((LX_1838 - 1D))), ((V)(1D))), ((V)((q_3368 - 0.89))), E_3369, ((V)(0D)));
}
}
}
InvokeC(me_821, "pose", ref _mc3364[391], E_3369);
}
}
}
if (Truthy(hit_1875)) {
double u_3372 = 0;
V wy_3373 = default;
V sh_3374 = default;
double sx_3375 = 0;
double sy_3376 = 0;
u_3372 = ((ToNum(t_3356) - ToNum(hitAt_1866)) / 1000D);
Call(splashUpd_1914, V.Undef, ((V)(u_3372)), dt_3355);
InvokeC(GetC(fx_1870, "sheets", ref _ic3370[896]), "forEach", ref _mc3364[394], Fn((V _arrowThis3384, int _argc3377, V q_3383, V _a3380, V _a3381, V _a3382, V[] _rest3378) => {
MC[] _mc3388 = _mc;
IC[] _ic3387 = _ic;
V w_3385 = default;
V fade_3386 = default;
w_3385 = Call(cl_18, V.Undef, ((V)(((u_3372 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3386 = Call(cl_18, V.Undef, ((V)((1D - ((u_3372 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3383, "e", ref _ic3387[894]), "setAttribute", ref _mc3388[392], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3383, "len", ref _ic3387[893])) * ToNum(w_3385)))))).S(" 999").End())));
InvokeC(GetC(q_3383, "e", ref _ic3387[895]), "setAttribute", ref _mc3388[393], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3386))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1870, "spills", ref _ic3370[905]), "forEach", ref _mc3364[396], Fn((V _arrowThis3396, int _argc3389, V q_3395, V _a3392, V _a3393, V _a3394, V[] _rest3390) => {
MC[] _mc3400 = _mc;
IC[] _ic3399 = _ic;
V w_3397 = default;
V fade_3398 = default;
w_3397 = Call(cl_18, V.Undef, ((V)(((u_3372 - ToNum(GetC(q_3395, "dl", ref _ic3399[897]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3398 = Call(cl_18, V.Undef, ((V)((1D - ((u_3372 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
Call(at_1872, V.Undef, GetC(q_3395, "e", ref _ic3399[898]), GetC(q_3395, "x", ref _ic3399[899]), ((V)((ToNum(GetC(q_3395, "y", ref _ic3399[900])) - 50D))), ((V)(1D)), ((V)(Max(0.01, ToNum(w_3397)))));
InvokeC(GetC(q_3395, "e", ref _ic3399[901]), "setAttribute", ref _mc3400[395], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3398))))));
Call(at_1872, V.Undef, GetC(q_3395, "pd", ref _ic3399[902]), GetC(q_3395, "x", ref _ic3399[903]), GetC(q_3395, "y", ref _ic3399[904]), ((V)(((4D + ((26D * ToNum(w_3397)) * ToNum(Add(((V)(0.5)), k_1827)))) / 40D))), ((V)(((1D + ((5D * ToNum(w_3397)) * ToNum(Add(((V)(0.5)), k_1827)))) / 8D))));
return default;
}, 1, "", true));
if (GtN(k_1827, 0.45)) {
V fw_3401 = default;
double fe_3402 = 0;
fw_3401 = Call(cl_18, V.Undef, ((V)(((u_3372 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3402 = (1D - Pow((1D - ToNum(fw_3401)), 3D));
Call(at_1872, V.Undef, flood_1848, ((V)(PX_1831)), ((V)(((PY_1832 + (3D * TB_1835)) + 16D))), ((V)((((RX_1833 + 10D) + ((120D + (320D * (ToNum(k_1827) - 0.45))) * fe_3402)) / 440D))), ((V)((((RY_1834 * 0.8) + ((14D + (40D * (ToNum(k_1827) - 0.45))) * fe_3402)) / 64D))));
InvokeC(flood_1848, "setAttribute", ref _mc3364[397], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3401) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3372 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1827, 0.5) && (u_3372 > 0.55)) && (u_3372 < 2.2))) {
SetC(st_833, "rainT", ((V)((ToNum((GetC(st_833, "rainT", ref _ic3370[906]) is var _t3403 && Truthy(_t3403) ? _t3403 : ((V)(0D)))) - ToNum(dt_3355)))), ref _ic3370[907]);
if (LeN(GetC(st_833, "rainT", ref _ic3370[908]), 0D)) {
SetC(st_833, "rainT", ((V)(0.03)), ref _ic3370[909]);
Invoke(ctx_736, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3370[910]), "random", ref _mc3364[398])) * ToNum(W_739)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1827)))))), Lit(ref _sh[160], _ln[160], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1827)));
}
}
wy_3373 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3372 * 12D)) * ToNum(k_1827)) * 5D) * FdLibm.Exp(((-u_3372) * 1.6))) + ((Max(0D, (ToNum(k_1827) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3372 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1842, "setAttribute", ref _mc3364[399], ((V)("transform")), wy_3373);
InvokeC(waterF_1852, "setAttribute", ref _mc3364[400], ((V)("transform")), wy_3373);
InvokeC(Arr(duckG_1845, ballG_1846), "forEach", ref _mc3364[402], Fn((V _arrowThis3412, int _argc3404, V g_3410, V i_3411, V _a3408, V _a3409, V[] _rest3405) => {
MC[] _mc3415 = _mc;
double bx_3413 = 0;
double by_3414 = 0;
bx_3413 = ((((Truthy(i_3411) ? 1D : (-1D)) * 18D) * ToNum(k_1827)) * Min(1D, (u_3372 * 3D)));
by_3414 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3372 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1827)))) * (GtN(k_1827, 0.4) ? 1D : 0.3));
InvokeC(g_3410, "setAttribute", ref _mc3415[401], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3411) ? (PX_1831 + 122D) : (PX_1831 - 112D)) + bx_3413))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1837 + 2D) + by_3414))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3414 * (Truthy(i_3411) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3374 = Add(((u_3372 < HSTOP_1880) ? GetC(st_833, "shake", ref _ic3370[911]) : ((V)((ToNum(GetC(st_833, "shake", ref _ic3370[912])) * FdLibm.Exp(((-(u_3372 - HSTOP_1880)) * 5D)))))), ((V)((((CV_1885 > 0D) && ((u_3372 - HSTOP_1880) > CR1_1919)) ? (((CV_1885 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3372 - HSTOP_1880) - CR1_1919)) * 8D))) : 0D))));
sx_3375 = ((ToNum(InvokeC(GV("Math", ref _ic3370[913]), "random", ref _mc3364[403])) - 0.5) * ToNum(sh_3374));
sy_3376 = ((ToNum(InvokeC(GV("Math", ref _ic3370[914]), "random", ref _mc3364[404])) - 0.5) * ToNum(sh_3374));
InvokeC(shakeG_1961, "forEach", ref _mc3364[406], Fn((V _arrowThis3423, int _argc3416, V g_3422, V _a3419, V _a3420, V _a3421, V[] _rest3417) => {
MC[] _mc3424 = _mc;
return InvokeC(g_3422, "setAttribute", ref _mc3424[405], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3375)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3376)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_736, "crl", ref _ic3370[915]), "style", ref _ic3370[916]), "transform", ((V)((GtN(sh_3374, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3375 / ToNum(W_739)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3376 / ToNum(H_740)) * 100D))))).S("%)").End() : ""))), ref _ic3370[917]);
}
meY_3358 = (!(Truthy(hit_1875)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1837 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3356) - ToNum(fallAt_1865)) / (ToNum(hitAt_1866) - ToNum(fallAt_1865))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1837)));
InvokeC(friends_828, "forEach", ref _mc3364[416], Fn((V _arrowThis3433, int _argc3425, V fr_3431, V i_3432, V _a3429, V _a3430, V[] _rest3426) => {
MC[] _mc3462 = _mc;
IC[] _ic3444 = _ic;
V c_3434 = default;
V sd_3435 = default;
double ph_3436 = 0;
V wetK_3437 = default;
V E_3438 = default;
V dx_3439 = default;
V dy_3440 = default;
V rot_3441 = default;
double u_3442 = 0;
double qh_3443 = 0;
c_3434 = GetC(fr_3431, "c", ref _ic3444[918]);
sd_3435 = GetC(fr_3431, "side", ref _ic3444[919]);
ph_3436 = (ToNum(i_3432) * 1.7);
wetK_3437 = (GetC(fr_3431, "in", ref _ic3444[920]) is var _t3445 && Truthy(_t3445) ? _t3445 : (GeN(k_1827, 0.3) ? V.True : V.False));
E_3438 = V.Undef;
dx_3439 = ((V)(0D));
dy_3440 = ((V)(0D));
rot_3441 = ((V)(0D));
u_3442 = (Truthy((hit_1875 is var _t3446 && !Truthy(_t3446) ? _t3446 : (IsFiniteV(GetC(fr_3431, "hitAt", ref _ic3444[922])) ? V.True : V.False))) ? ((ToNum(t_3356) - ToNum(GetC(fr_3431, "hitAt", ref _ic3444[921]))) / 1000D) : (-1D));
qh_3443 = (Truthy(hit_1875) ? ((ToNum(t_3356) - ToNum(hitAt_1866)) / 1000D) : (-1D));
if (((!(Truthy(hit_1875)) || (u_3442 < 0D)) || !(Truthy(GetC(fr_3431, "wetOn", ref _ic3444[923]))))) {
if (Truthy((hit_1875 is var _t3447 && !Truthy(_t3447) ? _t3447 : (!(Truthy(wetK_3437)) ? V.True : V.False)))) {
Call(laugh_1960, V.Undef, fr_3431, ((V)(qh_3443)), (E_3438 = NewObj(0).V), i_3432);
if ((qh_3443 < POP_1890)) {
Object_assign(E_3438, Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1838 - ToNum(GetC(fr_3431, "x", ref _ic3444[924]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3448 = default;
double hp_3449 = 0;
V lu_3450 = default;
brace_3448 = (Truthy(wetK_3437) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1875) ? (((CV_1885 >= 1D) && !(Truthy(GetC(fr_3431, "in", ref _ic3444[926])))) ? ((((ToNum(t_3356) - ToNum(hitAt_1866)) / 1000D) - HSTOP_1880) - CBR_1920) : (0.3 + ((ToNum(t_3356) - ToNum(GetC(fr_3431, "hitAt", ref _ic3444[925]))) / 1000D))) : (((CV_1885 >= 1D) && !(Truthy(GetC(fr_3431, "in", ref _ic3444[927])))) ? (-1D) : (((ToNum(t_3356) - ToNum(hitAt_1866)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3449 = Max(0D, FdLibm.Sin(((ts_3357 * 10D) + ph_3436)));
lu_3450 = (Truthy(((hit_1875 is var _t3451 && !Truthy(_t3451) ? _t3451 : ((CV_1885 > 0D) ? V.True : V.False)) is var _t3452 && !Truthy(_t3452) ? _t3452 : (!(Truthy(GetC(fr_3431, "in", ref _ic3444[928]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3356) - ToNum(hitAt_1866)) / 1000D) - HSTOP_1880) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3438 = Lit(ref _sh[162], _ln[162], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1838 - ToNum(GetC(fr_3431, "x", ref _ic3444[929]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1831 - ToNum(GetC(fr_3431, "x", ref _ic3444[930]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3450), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3358) - (ToNum(GetC(fr_3431, "y", ref _ic3444[931])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3450)) * (1D - ToNum(brace_3448))))), ((V)(((1D - ToNum(brace_3448)) * (1D - ToNum(lu_3450))))), ((V)(((1D - ToNum(brace_3448)) * (1D - ToNum(lu_3450))))), ((V)((((0.6 + (0.4 * ToNum(lu_3450))) * (1D - ToNum(brace_3448))) + (0.35 * ToNum(brace_3448))))), ((V)((0.95 * ToNum(brace_3448)))), ((V)((Truthy(GetC(fr_3431, "in", ref _ic3444[932])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3357 * 10D) + ph_3436)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3357 * 10D) + ph_3436)))))), ((V)((Truthy(GetC(fr_3431, "in", ref _ic3444[933])) ? 0D : (((9D * hp_3449) * (1D - ToNum(brace_3448))) * (1D - (0.7 * ToNum(lu_3450))))))), ((V)((((Truthy(GetC(fr_3431, "in", ref _ic3444[934])) ? (0.04 * FdLibm.Sin(((ts_3357 * 9D) + ph_3436))) : ((hp_3449 > 0.15) ? ((-0.08) * hp_3449) : ((0.12 * (0.15 - hp_3449)) / 0.15))) * (1D - ToNum(brace_3448))) + (0.2 * ToNum(brace_3448))))), ((V)((((Truthy(GetC(fr_3431, "in", ref _ic3444[935])) ? (6D * FdLibm.Sin(((ts_3357 * 7D) + ph_3436))) : 0D) * (1D - ToNum(brace_3448))) + ((9D * ToNum(sd_3435)) * ToNum(brace_3448))))));
}
} else {
if (Truthy(GetC(fr_3431, "in", ref _ic3444[936]))) {
E_3438 = Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3431, "knock", ref _ic3444[937]))) {
double F_3453 = 0;
double Hf_3454 = 0;
F_3453 = (0.55 + (0.45 * Min(1D, ToNum(k_1827))));
Hf_3454 = (80D + (220D * ToNum(k_1827)));
if ((u_3442 < F_3453)) {
double a_3455 = 0;
a_3455 = (u_3442 / F_3453);
dy_3440 = ((V)(((((-Hf_3454) * 4D) * a_3455) * (1D - a_3455))));
rot_3441 = ((V)(((16D * ToNum(sd_3435)) * FdLibm.Sin((a_3455 * System.Math.PI)))));
Object_assign(E_3438, Lit(ref _sh[164], _ln[164], ((V)(((a_3455 < 0.5) ? ((-0.24) * (1D - (2D * a_3455))) : ((-0.14) * ((2D * a_3455) - 1D))))), ((V)(((720D * a_3455) * ToNum(sd_3435)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3455 > 0.25) && (a_3455 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3442 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3442 * 30D)))))), ((V)(((a_3455 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3456 = 0;
q_3456 = (u_3442 - F_3453);
if (!(Truthy(GetC(fr_3431, "dunk", ref _ic3444[938])))) {
SetC(fr_3431, "dunk", ((V)(1D)), ref _ic3444[939]);
Call(land_1904, V.Undef, GetC(fr_3431, "x", ref _ic3444[940]), ((V)((WY_1837 + 2D))));
Call(land_1904, V.Undef, ((V)((ToNum(GetC(fr_3431, "x", ref _ic3444[941])) - 20D))), ((V)((WY_1837 + 4D))));
{
double j_3457 = 0;
j_3457 = 0D;
while (true) {
if (!((j_3457 < 10D))) break;
double a2_3459 = 0;
double sp_3460 = 0;
a2_3459 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1891, V.Undef)) - 0.5) * 2.2));
sp_3460 = (140D + (ToNum(Call(Rq_1891, V.Undef)) * 160D));
Call(spawn_1901, V.Undef, Add(GetC(fr_3431, "x", ref _ic3444[942]), ((V)((FdLibm.Cos(a2_3459) * 10D)))), ((V)((WY_1837 - 4D))), ((V)((FdLibm.Cos(a2_3459) * sp_3460))), ((V)((FdLibm.Sin(a2_3459) * sp_3460))), ((V)((2.5 + (ToNum(Call(Rq_1891, V.Undef)) * 3D)))), ((V)(((WY_1837 - 6D) + (ToNum(Call(Rq_1891, V.Undef)) * 20D)))));
j_3457++;
}
}
}
dy_3440 = ((V)(((q_3456 < 0.14) ? ((34D * q_3456) / 0.14) : (34D * Max(0D, (1D - ((q_3456 - 0.14) / 0.22)))))));
if ((q_3456 < 0.36)) {
Object_assign(E_3438, Lit(ref _sh[165], _ln[165], ((V)(((q_3456 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3456 < 0.5)) {
Object_assign(E_3438, Lit(ref _sh[166], _ln[166], ((V)(((0.15 * (0.5 - q_3456)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3456 < 1.05)) {
Call(shakeOff_1959, V.Undef, fr_3431, ((V)((q_3456 - 0.5))), E_3438);
} else {
Call(laugh_1960, V.Undef, fr_3431, ((V)((q_3456 - 1.05))), E_3438, i_3432);
}
}
}
}
} else {
if ((u_3442 < 0.12)) {
Object_assign(E_3438, Lit(ref _sh[167], _ln[167], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3435))))));
} else {
if ((u_3442 < 0.6)) {
Object_assign(E_3438, Lit(ref _sh[168], _ln[168], ((V)((0.28 * Max(0D, (1D - ((u_3442 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3435)) * (1D - ((u_3442 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3442 * 20D)))))));
} else {
if ((u_3442 < 1.15)) {
Call(shakeOff_1959, V.Undef, fr_3431, ((V)((u_3442 - 0.6))), E_3438);
} else {
Call(laugh_1960, V.Undef, fr_3431, ((V)((u_3442 - 1.15))), E_3438, i_3432);
}
}
}
}
InvokeC(GetK(rings_1854, (GetC(fr_3431, "ri", ref _ic3444[943]) is var _t3461 && Truthy(_t3461) ? _t3461 : ((V)(1D)))), "setAttribute", ref _mc3462[407], ((V)("opacity")), ((V)((LtN(dy_3440, (-12D)) ? 0D : 0.85))));
} else {
double pw_3463 = 0;
E_3438 = Lit(ref _sh[169], _ln[169], ((V)(Max(0D, (1D - (Max(0D, (u_3442 - 2D)) * 0.3))))));
if (Truthy(BIG_1861)) {
double D2_3464 = 0;
double GU_3465 = 0;
D2_3464 = (ToNum(sd_3435) * 34D);
GU_3465 = Max(1.2, (((CD_1922 - CR1_1919) + 0.06) + 0.45));
if ((u_3442 < 0.35)) {
double a_3466 = 0;
double e_3467 = 0;
a_3466 = (u_3442 / 0.35);
e_3467 = (1D - ((1D - a_3466) * (1D - a_3466)));
dx_3439 = ((V)((D2_3464 * e_3467)));
dy_3440 = ((V)(((-26D) * FdLibm.Sin((a_3466 * System.Math.PI)))));
rot_3441 = ((V)(((ToNum(sd_3435) * 86D) * e_3467)));
Object_assign(E_3438, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3442 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3442 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3442 < GU_3465)) {
double q_3468 = 0;
q_3468 = (u_3442 - 0.35);
dx_3439 = ((V)(D2_3464));
rot_3441 = ((V)((ToNum(sd_3435) * (86D + ((7D * FdLibm.Exp(((-q_3468) * 9D))) * FdLibm.Cos((q_3468 * 30D)))))));
Object_assign(E_3438, Lit(ref _sh[171], _ln[171], ((V)(((q_3468 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3468 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3468 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3468 * 3D))))), ((V)(0.05))));
} else {
if ((u_3442 < (GU_3465 + 0.35))) {
double a_3469 = 0;
double e_3470 = 0;
a_3469 = ((u_3442 - GU_3465) / 0.35);
e_3470 = ((a_3469 * a_3469) * (3D - (2D * a_3469)));
dx_3439 = ((V)(D2_3464));
rot_3441 = ((V)(((ToNum(sd_3435) * 86D) * (1D - e_3470))));
dy_3440 = ((V)(((-20D) * FdLibm.Sin((a_3469 * System.Math.PI)))));
Object_assign(E_3438, Lit(ref _sh[172], _ln[172], ((V)(0.5)), ((V)((120D + (50D * a_3469)))), ((V)((120D + (50D * a_3469)))), ((V)(((a_3469 < 0.5) ? (-0.1) : (0.12 * (1D - a_3469)))))));
} else {
if ((u_3442 < (GU_3465 + 0.9))) {
dx_3439 = ((V)(D2_3464));
Call(shakeOff_1959, V.Undef, fr_3431, ((V)(((u_3442 - GU_3465) - 0.35))), E_3438);
} else {
dx_3439 = ((V)(D2_3464));
Call(laugh_1960, V.Undef, fr_3431, ((V)(((u_3442 - GU_3465) - 0.9))), E_3438, i_3432);
if (!(Truthy(GetC(fr_3431, "said", ref _ic3444[944])))) {
SetC(fr_3431, "said", ((V)(1D)), ref _ic3444[945]);
InvokeC(BIGs_1874, "say", ref _mc3462[408], Add(GetC(fr_3431, "x", ref _ic3444[946]), ((V)(D2_3464))), ((V)((ToNum(GetC(fr_3431, "y", ref _ic3444[947])) - 150D))), ((V)((Truthy(i_3432) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3431, "knock", ref _ic3444[948]))) {
double F_3471 = 0;
double D2_3472 = 0;
F_3471 = 0.5;
D2_3472 = (ToNum(sd_3435) * (20D + (40D * ToNum(k_1827))));
if ((u_3442 < F_3471)) {
double a_3473 = 0;
a_3473 = (u_3442 / F_3471);
dx_3439 = ((V)((D2_3472 * (1D - ((1D - a_3473) * (1D - a_3473))))));
dy_3440 = ((V)(((((-(30D + (30D * ToNum(k_1827)))) * 4D) * a_3473) * (1D - a_3473))));
rot_3441 = ((V)(((ToNum(sd_3435) * 22D) * FdLibm.Sin((a_3473 * System.Math.PI)))));
Object_assign(E_3438, Lit(ref _sh[173], _ln[173], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3442 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3442 * 35D)))))), ((V)(((ToNum(sd_3435) * 260D) * a_3473))), ((V)((-0.3)))));
} else {
double q_3474 = 0;
q_3474 = (u_3442 - F_3471);
dx_3439 = ((V)(D2_3472));
if ((q_3474 < 0.45)) {
Object_assign(E_3438, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3474) * 9D))) * FdLibm.Cos((q_3474 * 30D))) + 0.04))), ((V)(((ToNum(sd_3435) * 260D) * Max(0D, (1D - (q_3474 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3474 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3474 < 1D)) {
double g_3475 = 0;
g_3475 = (q_3474 - 0.45);
Object_assign(E_3438, ((g_3475 < 0.15) ? Lit(ref _sh[175], _ln[175], ((V)((1D - (g_3475 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3475 < 0.42) ? Lit(ref _sh[176], _ln[176], ((V)((20D * FdLibm.Sin((((g_3475 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[177], _ln[177], ((V)((0.18 * (1D - ((g_3475 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3474 < 1.55)) {
Call(shakeOff_1959, V.Undef, fr_3431, ((V)((q_3474 - 1D))), E_3438);
} else {
Call(laugh_1960, V.Undef, fr_3431, ((V)((q_3474 - 1.55))), E_3438, i_3432);
}
}
}
}
} else {
double D2_3476 = 0;
D2_3476 = (ToNum(sd_3435) * (10D + (14D * ToNum(k_1827))));
if ((u_3442 < 0.1)) {
dx_3439 = ((V)((((D2_3476 * 0.4) * u_3442) / 0.1)));
Object_assign(E_3438, Lit(ref _sh[178], _ln[178], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3435))))));
} else {
if ((u_3442 < 0.6)) {
double a_3477 = 0;
a_3477 = ((u_3442 - 0.1) / 0.5);
dx_3439 = ((V)((D2_3476 * (0.4 + (0.6 * (1D - ((1D - a_3477) * (1D - a_3477))))))));
Object_assign(E_3438, Lit(ref _sh[179], _ln[179], ((V)((8D * FdLibm.Sin((Min(1D, (a_3477 * 1.6)) * System.Math.PI))))), ((V)(((a_3477 < 0.3) ? (-0.12) : (0.1 * (1D - a_3477))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3435)) * (1D - a_3477)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3442 < 1.15)) {
dx_3439 = ((V)(D2_3476));
Call(shakeOff_1959, V.Undef, fr_3431, ((V)((u_3442 - 0.6))), E_3438);
} else {
dx_3439 = ((V)(D2_3476));
Call(laugh_1960, V.Undef, fr_3431, ((V)((u_3442 - 1.15))), E_3438, i_3432);
}
}
}
}
}
pw_3463 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3442 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1827))));
Call(at_1872, V.Undef, GetC(fr_3431, "pud", ref _ic3444[949]), Add(GetC(fr_3431, "x", ref _ic3444[950]), ((V)((ToNum(dx_3439) * 0.5)))), Add(GetC(fr_3431, "y", ref _ic3444[951]), ((V)(2D))), ((V)(((8D + (34D * pw_3463)) / 50D))), ((V)(((2D + (6D * pw_3463)) / 10D))));
}
}
if (Truthy(((GetC(fr_3431, "wetOn", ref _ic3444[952]) is var _t3478 && !Truthy(_t3478) ? _t3478 : ((u_3442 >= 0D) ? V.True : V.False)) is var _t3479 && !Truthy(_t3479) ? _t3479 : ((CV_1885 < 1D) ? V.True : V.False)))) {
V w2_3480 = default;
w2_3480 = Call(cl_18, V.Undef, ((V)((u_3442 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3431, "slap", ref _ic3444[953]), "setAttribute", ref _mc3462[409], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3480))) * ((u_3442 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3431, "slap", ref _ic3444[956]), "setAttribute", ref _mc3462[410], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3431, "x", ref _ic3444[954]), dx_3439))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3431, "y", ref _ic3444[955]), dy_3440)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3480))))))).S(")").End())));
}
{
V PR_3481 = default;
PR_3481 = InvokeC(pre_1873, "friend", ref _mc3462[411], fr_3431, i_3432, t_3356, dt_3355);
if (Truthy(PR_3481)) {
V w_3482 = default;
V M_3483 = default;
w_3482 = GetC(PR_3481, "w", ref _ic3444[957]);
M_3483 = NewObj(0).V;
{
foreach (V _k3484 in ForInKeys(GetC(PR_3481, "E", ref _ic3444[958]))) {
V kk_3485 = default;
kk_3485 = _k3484;
SetK(M_3483, kk_3485, ((V)((ToNum(GetK(GetC(PR_3481, "E", ref _ic3444[959]), kk_3485)) * (1D - ToNum(w_3482))))));
}
}
{
foreach (V _k3486 in ForInKeys(E_3438)) {
V kk_3487 = default;
kk_3487 = _k3486;
SetK(M_3483, kk_3487, Add((GetK(M_3483, kk_3487) is var _t3488 && Truthy(_t3488) ? _t3488 : ((V)(0D))), ((V)((ToNum(GetK(E_3438, kk_3487)) * ToNum(w_3482))))));
}
}
E_3438 = M_3483;
dx_3439 = Call(lerp_19, V.Undef, GetC(PR_3481, "dx", ref _ic3444[960]), dx_3439, w_3482);
dy_3440 = Call(lerp_19, V.Undef, GetC(PR_3481, "dy", ref _ic3444[961]), dy_3440, w_3482);
rot_3441 = Call(lerp_19, V.Undef, GetC(PR_3481, "rot", ref _ic3444[962]), rot_3441, w_3482);
}
}
if (Truthy((BIGs_1874 is var _t3489 && !Truthy(_t3489) ? _t3489 : InvokeC(BIGs_1874, "own", ref _mc3462[412], fr_3431, t_3356)))) {
return default;
}
SetC(fr_3431, "dx", dx_3439, ref _ic3444[963]);
InvokeC(c_3434, "pose", ref _mc3462[413], E_3438);
InvokeC(c_3434, "rot", ref _mc3462[414], rot_3441, ((V)(50D)), ((V)(92D)));
InvokeC(c_3434, "set", ref _mc3462[415], Add(GetC(fr_3431, "x", ref _ic3444[964]), dx_3439), Add(GetC(fr_3431, "y", ref _ic3444[965]), dy_3440), GetC(fr_3431, "size", ref _ic3444[966]));
return default;
}, 2, "", true));
if (Truthy(((hit_1875 is var _t3490 && !Truthy(_t3490) ? _t3490 : (((ToNum(t_3356) - ToNum(hitAt_1866)) > Max(3300D, ((POP_1890 + ((CV_1885 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3491 && !Truthy(_t3491) ? _t3491 : (!(Truthy(GetC(st_833, "done", ref _ic3370[967]))) ? V.True : V.False)))) {
SetC(st_833, "done", ((V)(1D)), ref _ic3370[968]);
InvokeC(ctx_736, "finish", ref _mc3364[417], Lit(ref _sh[180], _ln[180], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1828))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_833, "top", ref _ic3370[969])))).S(" \u00b7 ").V(GetC(st_833, "boosts", ref _ic3370[970])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__853, V.Undef, dt_3355, t_3356);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_851 = Fn((V _self3492, int _argc3493, V dt_3499, V t_3500, V _a3497, V _a3498, V[] _rest3494) => {
MC[] _mc3513 = _mc;
IC[] _ic3512 = _ic;
V fly_3501 = default;
V fk_3502 = default;
V A_3503 = default;
V B_3504 = default;
Tup ct_3505 = default;
double sx_3506 = 0;
double sy_3507 = 0;
Tup cam_3508 = default;
V zz_3509 = default;
V tr_3510 = default;
V gv_3511 = default;
if (_self3492.IsNullish) _self3492 = GlobalV;
fly_3501 = (SEqS(GetC(st_833, "phase", ref _ic3512[971]), "fly") ? V.True : V.False);
fk_3502 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "v", ref _ic3512[972])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_833, "z", ((V)(Z0_826)), ref _ic3512[973]);
SetC(st_833, "lc", ((V)(0D)), ref _ic3512[974]);
if (!(Truthy(fly_3501))) {
SetC(st_833, "sc", GetC(st_833, "s", ref _ic3512[975]), ref _ic3512[976]);
} else {
SetC(st_833, "sc", Call(lerp_19, V.Undef, GetC(st_833, "sc", ref _ic3512[977]), ((V)((LEN_47 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3499)) * 3D)))))), ref _ic3512[978]);
}
A_3503 = (Truthy(fly_3501) ? C0_822 : RIDE0_824);
B_3504 = (Truthy(fly_3501) ? C1_823 : RIDE1_825);
ct_3505 = new Tup(Call(lerp_19, V.Undef, GetI(A_3503, 0), GetI(B_3504, 0), fk_3502), Call(lerp_19, V.Undef, GetI(A_3503, 1), GetI(B_3504, 1), fk_3502));
SetC(st_833, "cx", Call(lerp_19, V.Undef, GetC(st_833, "cx", ref _ic3512[979]), ct_3505.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3499)) * 2.5)))))), ref _ic3512[980]);
SetC(st_833, "cy", Call(lerp_19, V.Undef, GetC(st_833, "cy", ref _ic3512[981]), ct_3505.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3499)) * 2.5)))))), ref _ic3512[982]);
sx_3506 = 0D;
sy_3507 = 0D;
if (GtN(GetC(st_833, "shake", ref _ic3512[983]), 0.2)) {
sx_3506 = (((ToNum(InvokeC(GV("Math", ref _ic3512[984]), "random", ref _mc3513[418])) - 0.5) * 2D) * ToNum(GetC(st_833, "shake", ref _ic3512[985])));
sy_3507 = (((ToNum(InvokeC(GV("Math", ref _ic3512[986]), "random", ref _mc3513[419])) - 0.5) * 2D) * ToNum(GetC(st_833, "shake", ref _ic3512[987])));
OpSetC(st_833, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3499)) * 7D)))), ref _ic3512[988]);
}
if (((SEqS(GetC(st_833, "phase", ref _ic3512[989]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3512[990]), "ramp")) && GtN(GetC(st_833, "v", ref _ic3512[991]), 62D))) {
double a_3514 = 0;
a_3514 = (((ToNum(GetC(st_833, "v", ref _ic3512[992])) - 62D) / 45D) * 1.4);
sx_3506 = (sx_3506 + ((ToNum(InvokeC(GV("Math", ref _ic3512[993]), "random", ref _mc3513[420])) - 0.5) * a_3514));
sy_3507 = (sy_3507 + ((ToNum(InvokeC(GV("Math", ref _ic3512[994]), "random", ref _mc3513[421])) - 0.5) * a_3514));
}
SetC(st_833, "hc", Call(lerp_19, V.Undef, (GetC(st_833, "hc", ref _ic3512[995]) is var _t3515 && Truthy(_t3515) ? _t3515 : ((V)(0D))), ((V)((SEqS(GetC(st_833, "phase", ref _ic3512[997]), "ride") ? (0.7 * ToNum(GetC(st_833, "ha", ref _ic3512[996]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3499)) * 12D)))))), ref _ic3512[998]);
cam_3508 = CallT(Wp_29, V.Undef, GetC(st_833, "sc", ref _ic3512[999]), GetC(st_833, "lc", ref _ic3512[1000]), Add(((V)((ToNum(Call(HS_62, V.Undef, GetC(st_833, "sc", ref _ic3512[1001]))) - (0.15 * SH_50)))), GetC(st_833, "hc", ref _ic3512[1002])));
SetC(st_833, "tx", ((V)((ToNum(Add(GetC(st_833, "cx", ref _ic3512[1003]), ((V)(sx_3506)))) - (ToNum(GetC(st_833, "z", ref _ic3512[1004])) * ToNum(cam_3508.Get(0)))))), ref _ic3512[1005]);
SetC(st_833, "ty", ((V)((ToNum(Add(GetC(st_833, "cy", ref _ic3512[1006]), ((V)(sy_3507)))) - (ToNum(GetC(st_833, "z", ref _ic3512[1007])) * ToNum(cam_3508.Get(1)))))), ref _ic3512[1008]);
zz_3509 = InvokeC(GetC(st_833, "z", ref _ic3512[1009]), "toFixed", ref _mc3513[422], ((V)(5D)));
tr_3510 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3509).S(" 0 0 ").V(zz_3509).S(" ").V(Call(r2_20, V.Undef, GetC(st_833, "tx", ref _ic3512[1010]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_833, "ty", ref _ic3512[1011]))).S(")").End()));
InvokeC(wB_748, "setAttribute", ref _mc3513[423], ((V)("transform")), tr_3510);
InvokeC(wF_757, "setAttribute", ref _mc3513[424], ((V)("transform")), tr_3510);
InvokeC(wL_743, "setAttribute", ref _mc3513[425], ((V)("transform")), tr_3510);
gv_3511 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_62, V.Undef, GetC(st_833, "sc", ref _ic3512[1012]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3511, GetC(st_833, "gv", ref _ic3512[1013]))) {
SetC(st_833, "gv", gv_3511, ref _ic3512[1014]);
SetC(GetC(skyR_747, "style", ref _ic3512[1015]), "display", ((V)((GeN(gv_3511, 1D) ? "none" : ""))), ref _ic3512[1016]);
InvokeC(skyR_747, "setAttribute", ref _mc3513[426], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3511))))));
SetC(GetC(wL_743, "style", ref _ic3512[1017]), "display", ((V)((LeN(gv_3511, 0D) ? "none" : ""))), ref _ic3512[1018]);
SetC(GetC(gLawnNear_762, "style", ref _ic3512[1019]), "display", ((V)((LeN(gv_3511, 0D) ? "none" : ""))), ref _ic3512[1020]);
InvokeC(gLawnNear_762, "setAttribute", ref _mc3513[427], ((V)("opacity")), gv_3511);
}
Call(ensure_790, V.Undef, GetC(st_833, "sc", ref _ic3512[1021]), GetC(st_833, "z", ref _ic3512[1022]));
Call(feed_798, V.Undef, GetC(st_833, "sc", ref _ic3512[1023]), GetC(st_833, "z", ref _ic3512[1024]));
return default;
}, 2, "camera", false);
place_852 = Fn((V _self3516, int _argc3517, V t_3523, V dt_3524, V _a3521, V _a3522, V[] _rest3518) => {
MC[] _mc3533 = _mc;
IC[] _ic3532 = _ic;
V gh_3525 = default;
V gp_3526 = default;
double air_3527 = 0;
V ride_3528 = default;
double bob_3529 = 0;
Tup p_3530 = default;
double nI_3531 = 0;
if (_self3516.IsNullish) _self3516 = GlobalV;
gh_3525 = (SEqS(GetC(st_833, "phase", ref _ic3532[1028]), "fly") ? (LtN(GetC(st_833, "s", ref _ic3532[1026]), LEN_47) ? Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3532[1025])) : ((V)(0D))) : Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3532[1027])));
gp_3526 = Call(Wp_29, V.Undef, GetC(st_833, "s", ref _ic3532[1029]), GetC(st_833, "l", ref _ic3532[1030]), gh_3525);
air_3527 = (ToNum(GetC(st_833, "h", ref _ic3532[1031])) - ToNum(gh_3525));
InvokeC(meSh_767, "setAttribute", ref _mc3533[428], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3526)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3532[1032])).S(") scale(").V(Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)((1D - (air_3527 / 300D)))), ((V)(0.5)), ((V)(1D))))).S(" 1)").End())));
InvokeC(meSh_767, "setAttribute", ref _mc3533[429], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3527 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
riderD_769 = Add(CallT(Wp_29, V.Undef, GetC(st_833, "s", ref _ic3532[1033]), GetC(st_833, "l", ref _ic3532[1034]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3534 in new JsIter(stands_768)) {
V o_3535 = default;
o_3535 = _k3534;
V fr_3536 = default;
fr_3536 = (Gt(GetC(o_3535, "d", ref _ic3532[1035]), riderD_769) ? V.True : V.False);
if (!SEq(fr_3536, GetC(o_3535, "fr", ref _ic3532[1036]))) {
Call(sortIn_770, V.Undef, o_3535, fr_3536);
}
}
}
ride_3528 = ((SEqS(GetC(st_833, "phase", ref _ic3532[1037]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3532[1038]), "ramp")) ? V.True : V.False);
bob_3529 = (Truthy((ride_3528 is var _t3537 && !Truthy(_t3537) ? _t3537 : (LeN(GetC(st_833, "ha", ref _ic3532[1040]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3523) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "v", ref _ic3532[1039])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3530 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic3532[1041]), GetC(st_833, "l", ref _ic3532[1042]), GetC(st_833, "h", ref _ic3532[1043]));
InvokeC(me_821, "set", ref _mc3533[430], p_3530.Get(0), Add(p_3530.Get(1), ((V)(((5D + bob_3529) * ToNum(GetC(st_833, "z", ref _ic3532[1044])))))), ((V)((K_54 * ToNum(GetC(st_833, "z", ref _ic3532[1045]))))));
InvokeC(me_821, "rot", ref _mc3533[431], (SEqS(GetC(st_833, "phase", ref _ic3532[1053]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_833, "vh", ref _ic3532[1046]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_833, "phase", ref _ic3532[1052]), "ramp") ? (((-(ToNum(Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic3532[1047]))) - SH_50)) / RH_49) * 16D) : (((SEqS(GetC(st_833, "phase", ref _ic3532[1049]), "ride") && GtN(GetC(st_833, "s", ref _ic3532[1050]), SD0_56)) && LtN(GetC(st_833, "s", ref _ic3532[1051]), DS1_61)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_833, "s", ref _ic3532[1048])) - SD0_56)) / (DS1_61 - SD0_56)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_833, "phase", ref _ic3532[1054]), "fly") && GeN(GetC(st_833, "lipV", ref _ic3532[1055]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3528 is var _t3538 && !Truthy(_t3538) ? _t3538 : (LeN(GetC(st_833, "ha", ref _ic3532[1056]), 1D) ? V.True : V.False)) is var _t3539 && !Truthy(_t3539) ? _t3539 : (GtN(GetC(st_833, "v", ref _ic3532[1057]), 42D) ? V.True : V.False)))) {
OpSetC(st_833, "trail", 1, dt_3524, ref _ic3532[1058]);
if (LeN(GetC(st_833, "trail", ref _ic3532[1059]), 0D)) {
Tup q_3540 = default;
SetC(st_833, "trail", ((V)((GtN(GetC(st_833, "v", ref _ic3532[1061]), 85D) ? 0.045 : (GtN(GetC(st_833, "v", ref _ic3532[1060]), 65D) ? 0.056 : 0.07)))), ref _ic3532[1062]);
q_3540 = CallT(scr_834, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic3532[1063])) - 14D))), GetC(st_833, "l", ref _ic3532[1064]), GetC(st_833, "h", ref _ic3532[1065]));
Invoke(ctx_736, "burst", q_3540.Get(0), ((V)((ToNum(q_3540.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_833, "v", ref _ic3532[1066]), 80D) ? 1D : 0D)) + (GtN((GetC(st_833, "nitro", ref _ic3532[1067]) is var _t3541 && Truthy(_t3541) ? _t3541 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[181], _ln[181], ((V)((60D + (ToNum(GetC(st_833, "v", ref _ic3532[1068])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
nI_3531 = (Truthy(ride_3528) ? (ToNum((GetC(st_833, "nitro", ref _ic3532[1069]) is var _t3542 && Truthy(_t3542) ? _t3542 : ((V)(0D)))) * ToNum((GetC(st_833, "nk", ref _ic3532[1070]) is var _t3543 && Truthy(_t3543) ? _t3543 : ((V)(0D))))) : 0D);
if ((nI_3531 > 0.02)) {
V nO_3544 = default;
if (!(Truthy(GetC(st_833, "nS", ref _ic3532[1071])))) {
SetC(st_833, "nS", Arr(), ref _ic3532[1072]);
}
while (LtN(GetLen(GetC(st_833, "nS", ref _ic3532[1073])), 9D)) {
PushC(GetC(st_833, "nS", ref _ic3532[1078]), ref _mc3533[435], Lit(ref _sh[182], _ln[182], Add(Add(GetC(st_833, "s", ref _ic3532[1074]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3532[1075]), "random", ref _mc3533[432])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3532[1076]), "random", ref _mc3533[433])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3532[1077]), "random", ref _mc3533[434])) * 90D))))));
}
nO_3544 = Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3531 * 1.6))))));
InvokeC(GetC(st_833, "nS", ref _ic3532[1100]), "forEach", ref _mc3533[440], Fn((V _arrowThis3553, int _argc3545, V q_3551, V i_3552, V _a3549, V _a3550, V[] _rest3546) => {
MC[] _mc3559 = _mc;
IC[] _ic3558 = _ic;
Tup a_3554 = default;
Tup b_3555 = default;
double ex_3556 = 0;
double ey_3557 = 0;
OpSetC(q_3551, "s", 1, ((V)((((ToNum(GetC(st_833, "v", ref _ic3558[1079])) * KV_40) * 0.9) * ToNum(dt_3524)))), ref _ic3558[1080]);
if ((LtN(GetC(q_3551, "s", ref _ic3558[1081]), (ToNum(GetC(st_833, "s", ref _ic3558[1082])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3551, "l", ref _ic3558[1083])) - ToNum(GetC(st_833, "l", ref _ic3558[1084])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3551, "s", ref _ic3558[1085])) - ToNum(GetC(st_833, "s", ref _ic3558[1086])))) < 60D)))) {
SetC(q_3551, "s", Add(Add(GetC(st_833, "s", ref _ic3558[1087]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3558[1088]), "random", ref _mc3559[436])) * 450D)))), ref _ic3558[1089]);
SetC(q_3551, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3558[1090]), "random", ref _mc3559[437])) * 2D) - 1D) * 0.92))), ref _ic3558[1091]);
}
a_3554 = CallT(scr_834, V.Undef, GetC(q_3551, "s", ref _ic3558[1092]), GetC(q_3551, "l", ref _ic3558[1093]), Add(Call(HS_62, V.Undef, GetC(q_3551, "s", ref _ic3558[1094])), ((V)(1D))));
b_3555 = CallT(scr_834, V.Undef, Add(GetC(q_3551, "s", ref _ic3558[1095]), ((V)((ToNum(GetC(q_3551, "n", ref _ic3558[1096])) * (0.6 + nI_3531))))), GetC(q_3551, "l", ref _ic3558[1097]), Add(Call(HS_62, V.Undef, Add(GetC(q_3551, "s", ref _ic3558[1098]), GetC(q_3551, "n", ref _ic3558[1099]))), ((V)(1D))));
ex_3556 = (ToNum(b_3555.Get(0)) - ToNum(a_3554.Get(0)));
ey_3557 = (ToNum(b_3555.Get(1)) - ToNum(a_3554.Get(1)));
InvokeC(GetK(nStreak_813, i_3552), "setAttribute", ref _mc3559[438], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, a_3554.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3554.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ey_3557, ex_3556) * 57.2958))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((Hypot(ex_3556, ey_3557) / 100D))))).S(" 1)").End())));
InvokeC(GetK(nStreak_813, i_3552), "setAttribute", ref _mc3559[439], ((V)("opacity")), nO_3544);
return default;
}, 2, "", true));
SetC(st_833, "nOn", ((V)(1D)), ref _ic3532[1101]);
} else {
if (Truthy(GetC(st_833, "nOn", ref _ic3532[1102]))) {
SetC(st_833, "nOn", ((V)(0D)), ref _ic3532[1103]);
InvokeC(nStreak_813, "forEach", ref _mc3533[442], Fn((V _arrowThis3567, int _argc3560, V e_3566, V _a3563, V _a3564, V _a3565, V[] _rest3561) => {
MC[] _mc3568 = _mc;
return InvokeC(e_3566, "setAttribute", ref _mc3568[441], ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
}
if (Truthy((ride_3528 is var _t3569 && !Truthy(_t3569) ? _t3569 : (GtN(GetC(st_833, "boostT", ref _ic3532[1104]), 0D) ? V.True : V.False)))) {
OpSetC(st_833, "sparkT", 1, dt_3524, ref _ic3532[1105]);
if (LeN(GetC(st_833, "sparkT", ref _ic3532[1106]), 0D)) {
Tup q_3570 = default;
SetC(st_833, "sparkT", ((V)(0.05)), ref _ic3532[1107]);
q_3570 = CallT(scr_834, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic3532[1108])) - 10D))), GetC(st_833, "l", ref _ic3532[1109]), Add(GetC(st_833, "h", ref _ic3532[1110]), ((V)(20D))));
Invoke(ctx_736, "burst", q_3570.Get(0), q_3570.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[183], _ln[183], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__853 = Fn((V _self3571, int _argc3572, V dt_3578, V t_3579, V _a3576, V _a3577, V[] _rest3573) => {
MC[] _mc3587 = _mc;
IC[] _ic3586 = _ic;
V v_3580 = default;
V go_3581 = default;
V sk_3582 = default;
double spd_3583 = 0;
double n_3584 = 0;
Tup me0_3585 = default;
if (_self3571.IsNullish) _self3571 = GlobalV;
v_3580 = GetC(st_833, "v", ref _ic3586[1111]);
Call(meter_812, V.Undef, v_3580);
SetC(GetC(hud_766, "style", ref _ic3586[1113]), "opacity", ((V)((SEqS(GetC(st_833, "phase", ref _ic3586[1112]), "ready") ? 0D : 1D))), ref _ic3586[1114]);
if ((SEqS(GetC(st_833, "phase", ref _ic3586[1115]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3586[1116]), "ramp"))) {
InvokeC(ctx_736, "timer", ref _mc3587[443], ((V)(JsStrBuf.Begin().N(Max(0D, (System.Math.Ceiling(((LEN_47 - ToNum(GetC(st_833, "s", ref _ic3586[1117]))) / 144D)) * 10D))).S(" m").End())));
} else {
if ((SEqS(GetC(st_833, "phase", ref _ic3586[1118]), "ready") || SEqS(GetC(st_833, "phase", ref _ic3586[1119]), "pool"))) {
InvokeC(ctx_736, "timer", ref _mc3587[444], ((V)("")));
}
}
if (SEqS(GetC(st_833, "phase", ref _ic3586[1120]), "pool")) {
return default;
}
go_3581 = (((SEqS(GetC(st_833, "phase", ref _ic3586[1121]), "ride") || SEqS(GetC(st_833, "phase", ref _ic3586[1122]), "ramp")) || SEqS(GetC(st_833, "phase", ref _ic3586[1123]), "fly")) ? V.True : V.False);
sk_3582 = (Truthy(go_3581) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3580) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3583 = (((ToNum(v_3580) * KV_40) * ToNum(GetC(st_833, "z", ref _ic3586[1124]))) * 1.7);
n_3584 = Round((6D + (12D * ToNum(sk_3582))));
me0_3585 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic3586[1125]), GetC(st_833, "l", ref _ic3586[1126]), Add(GetC(st_833, "h", ref _ic3586[1127]), ((V)(30D))));
InvokeC(lines_815, "forEach", ref _mc3587[452], Fn((V _arrowThis3596, int _argc3588, V q_3594, V i_3595, V _a3592, V _a3593, V[] _rest3589) => {
MC[] _mc3600 = _mc;
IC[] _ic3599 = _ic;
V on_3597 = default;
double len_3598 = 0;
on_3597 = ((LtN(i_3595, n_3584) && GtN(sk_3582, 0D)) ? V.True : V.False);
OpSetC(q_3594, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3583) * ToNum(dt_3578)) * ToNum(GetC(q_3594, "n", ref _ic3599[1128]))))), ref _ic3599[1129]);
OpSetC(q_3594, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3583) * ToNum(dt_3578)) * ToNum(GetC(q_3594, "n", ref _ic3599[1130]))))), ref _ic3599[1131]);
if ((((LtN(GetC(q_3594, "x", ref _ic3599[1132]), (-120D)) || LtN(GetC(q_3594, "y", ref _ic3599[1133]), (-120D))) || Gt(GetC(q_3594, "x", ref _ic3599[1134]), Add(W_739, ((V)(200D))))) || Gt(GetC(q_3594, "y", ref _ic3599[1135]), Add(H_740, ((V)(200D)))))) {
if (Truthy(GetC(q_3594, "near", ref _ic3599[1136]))) {
SetC(q_3594, "x", Add(Add(me0_3585.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3599[1137]), "random", ref _mc3600[445])) * 160D)))), ref _ic3599[1138]);
SetC(q_3594, "y", ((V)(((ToNum(me0_3585.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3599[1139]), "random", ref _mc3600[446])) * 80D)))), ref _ic3599[1140]);
} else {
SetC(q_3594, "x", ((V)((ToNum(W_739) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3599[1141]), "random", ref _mc3600[447])) * 0.9))))), ref _ic3599[1142]);
SetC(q_3594, "y", ((V)((ToNum(H_740) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3599[1143]), "random", ref _mc3600[448])) * 1.05))))), ref _ic3599[1144]);
if (((Lt(GetC(q_3594, "x", ref _ic3599[1145]), W_739) && Lt(GetC(q_3594, "y", ref _ic3599[1146]), H_740)) && LtN(InvokeC(GV("Math", ref _ic3599[1147]), "random", ref _mc3600[449]), 0.6))) {
SetC(q_3594, "x", Add(W_739, ((V)(20D))), ref _ic3599[1148]);
}
}
}
len_3598 = ((24D + (120D * ToNum(sk_3582))) * ToNum(GetC(q_3594, "n", ref _ic3599[1149])));
InvokeC(GetC(q_3594, "e", ref _ic3599[1152]), "setAttribute", ref _mc3600[450], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3594, "x", ref _ic3599[1150]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3594, "y", ref _ic3599[1151]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3598))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3598))))).End())));
InvokeC(GetC(q_3594, "e", ref _ic3599[1154]), "setAttribute", ref _mc3600[451], ((V)("opacity")), (Truthy(on_3597) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3594, "near", ref _ic3599[1153])) ? 0.85 : 0.6) * ToNum(sk_3582))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3601 = default;
V NOTUBE_3602 = default;
mk0_3601 = GetC(ctx_736, "creature", ref _ic3603[1155]);
NOTUBE_3602 = Fn((V _arrowThis3611, int _argc3604, V I_3610, V _a3607, V _a3608, V _a3609, V[] _rest3605) => {
IC[] _ic3618 = _ic;
V D_3612 = default;
V SMf_3613 = default;
double RT_3614 = 0;
V kx_3615 = default;
double pawY_3616 = 0;
V last_3617 = default;
D_3612 = (I_3610 is var _t3619 && !Truthy(_t3619) ? _t3619 : GetC(I_3610, "D", ref _ic3618[1156]));
if (Truthy((((!(Truthy(D_3612)) || !(Truthy(GetC(D_3612, "arms", ref _ic3618[1157])))) ? V.True : V.False) is var _t3620 && Truthy(_t3620) ? _t3620 : GetC(D_3612, "wing", ref _ic3618[1158])))) {
return V.Null;
}
SMf_3613 = Fn((V _arrowThis3628, int _argc3621, V x_3627, V _a3624, V _a3625, V _a3626, V[] _rest3622) => {
x_3627 = ((V)(Max(0D, Min(1D, ToNum(x_3627)))));
return ((V)(((ToNum(x_3627) * ToNum(x_3627)) * (3D - (2D * ToNum(x_3627))))));
return default;
}, 1, "", true);
RT_3614 = 7.2;
kx_3615 = (Truthy(GetC(I_3610, "mapHand", ref _ic3618[1162])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3612, "arms", ref _ic3618[1159]), 0), "e", ref _ic3618[1160]), 0)))) / 18D)))) : (GetC(I_3610, "hkx", ref _ic3618[1161]) is var _t3629 && Truthy(_t3629) ? _t3629 : ((V)(1D))));
pawY_3616 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3612, "arms", ref _ic3618[1163]), 0), "e", ref _ic3618[1164]), 1), GetI(GetC(GetI(GetC(D_3612, "arms", ref _ic3618[1165]), 1), "e", ref _ic3618[1166]), 1))) / 2D);
last_3617 = NewObj(0).V;
return Fn((V _arrowThis3637, int _argc3630, V p_3636, V _a3633, V _a3634, V _a3635, V[] _rest3631) => {
MC[] _mc3650 = _mc;
IC[] _ic3639 = _ic;
V LP_3638 = default;
if (Truthy((GetC(I_3610, "E", ref _ic3639[1167]) is var _t3640 && !Truthy(_t3640) ? _t3640 : GetC(GetC(I_3610, "E", ref _ic3639[1168]), "armT", ref _ic3639[1169])))) {
InvokeC(GetC(GetC(I_3610, "E", ref _ic3639[1174]), "armT", ref _ic3639[1175]), "forEach", ref _mc3650[453], Fn((V _arrowThis3648, int _argc3641, V e_3647, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
IC[] _ic3649 = _ic;
if (!SEqS(GetC(GetC(e_3647, "style", ref _ic3649[1170]), "display", ref _ic3649[1171]), "none")) {
SetC(GetC(e_3647, "style", ref _ic3649[1172]), "display", ((V)("none")), ref _ic3649[1173]);
}
return default;
}, 1, "", true));
}
p_3636 = Object_assign(NewObj(0).V, (p_3636 is var _t3651 && Truthy(_t3651) ? _t3651 : NewObj(0).V));
LP_3638 = (GetC(I_3610, "lastP", ref _ic3639[1176]) is var _t3652 && Truthy(_t3652) ? _t3652 : NewObj(0).V);
InvokeC(GetC(D_3612, "arms", ref _ic3639[1189]), "forEach", ref _mc3650[455], Fn((V _arrowThis3660, int _argc3653, V a_3659, V _a3656, V _a3657, V _a3658, V[] _rest3654) => {
MC[] _mc3691 = _mc;
IC[] _ic3681 = _ic;
V Lf_3661 = default;
V kA_3662 = default;
V kX_3663 = default;
V kY_3664 = default;
double av_3665 = 0;
double wr_3666 = 0;
double ang_3667 = 0;
double cs_3668 = 0;
double sn_3669 = 0;
V px_3670 = default;
V py_3671 = default;
double vx_3672 = 0;
double vy_3673 = 0;
double cx_3674 = 0;
V cy_3675 = default;
double sx_3676 = 0;
V sy_3677 = default;
double dx_3678 = 0;
double dy_3679 = 0;
double L_3680 = 0;
Lf_3661 = (LtN(GetC(a_3659, "side", ref _ic3681[1177]), 0D) ? V.True : V.False);
kA_3662 = ((V)((Truthy(Lf_3661) ? "armL" : "armR")));
kX_3663 = ((V)((Truthy(Lf_3661) ? "hLx" : "hRx")));
kY_3664 = ((V)((Truthy(Lf_3661) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3636, kX_3663) is var _t3682 && Truthy(_t3682) ? _t3682 : GetK(p_3636, kY_3664)))) {
return default;
}
av_3665 = (ToNum(Add((GetK(p_3636, kA_3662) is var _t3683 && Truthy(_t3683) ? _t3683 : ((V)(0D))), (GetK(LP_3638, kA_3662) is var _t3684 && Truthy(_t3684) ? _t3684 : ((V)(0D))))) - ToNum((GetK(last_3617, kA_3662) is var _t3685 && Truthy(_t3685) ? _t3685 : ((V)(0D)))));
wr_3666 = H3686((System.Math.Abs(av_3665) / 45D));
ang_3667 = ((((Truthy(Lf_3661) ? av_3665 : (-av_3665)) + (((Truthy(Lf_3661) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3659, "e", ref _ic3681[1178]), 4))) * wr_3666)) * System.Math.PI) / 180D);
cs_3668 = FdLibm.Cos(ang_3667);
sn_3669 = FdLibm.Sin(ang_3667);
px_3670 = GetI(GetC(a_3659, "pivot", ref _ic3681[1179]), 0);
py_3671 = GetI(GetC(a_3659, "pivot", ref _ic3681[1180]), 1);
vx_3672 = (ToNum(GetI(GetC(a_3659, "e", ref _ic3681[1181]), 0)) - ToNum(px_3670));
vy_3673 = (ToNum(GetI(GetC(a_3659, "e", ref _ic3681[1182]), 1)) - ToNum(py_3671));
cx_3674 = (((ToNum(Add(px_3670, ((V)((vx_3672 * cs_3668))))) - (vy_3673 * sn_3669)) + (ToNum((GetC(I_3610, "ed", ref _ic3681[1183]) is var _t3687 && Truthy(_t3687) ? _t3687 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3610, "mapHand", ref _ic3681[1185])) ? ((ToNum(GetC(a_3659, "side", ref _ic3681[1184])) * 7D) * wr_3666) : 0D));
cy_3675 = Add(Add(py_3671, ((V)((vx_3672 * sn_3669)))), ((V)((vy_3673 * cs_3668))));
sx_3676 = (ToNum(px_3670) - (ToNum(GetC(a_3659, "side", ref _ic3681[1186])) * 1.2));
sy_3677 = Add(py_3671, ((V)(1.5)));
dx_3678 = (cx_3674 - sx_3676);
dy_3679 = (ToNum(cy_3675) - ToNum(sy_3677));
L_3680 = Hypot(dx_3678, dy_3679);
if ((L_3680 > RT_3614)) {
double f_3688 = 0;
double ox_3689 = 0;
double oy_3690 = 0;
f_3688 = (RT_3614 / L_3680);
ox_3689 = ((sx_3676 + (dx_3678 * f_3688)) - cx_3674);
oy_3690 = (ToNum(Add(sy_3677, ((V)((dy_3679 * f_3688))))) - ToNum(cy_3675));
SetK(p_3636, kX_3663, ((V)((ox_3689 / ToNum(kx_3615)))));
SetK(p_3636, kY_3664, ((V)((Truthy((GetC(I_3610, "mapHand", ref _ic3681[1187]) is var _t3692 && !Truthy(_t3692) ? _t3692 : GetC(I_3610, "toM", ref _ic3681[1188]))) ? (ToNum(GetI(InvokeC(I_3610, "toM", ref _mc3691[454], ((V)(0D)), ((V)((pawY_3616 + oy_3690)))), 1)) - 76D) : oy_3690))));
}
return default;
}, 1, "", true));
last_3617 = Lit(ref _sh[184], _ln[184], (GetC(p_3636, "armL", ref _ic3639[1190]) is var _t3693 && Truthy(_t3693) ? _t3693 : ((V)(0D))), (GetC(p_3636, "armR", ref _ic3639[1191]) is var _t3694 && Truthy(_t3694) ? _t3694 : ((V)(0D))));
return p_3636;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_736, "creature", Fn((V _arrowThis3703, int _argc3695, V k_3701, V o_3702, V _a3699, V _a3700, V[] _rest3696) => {
MC[] _mc3705 = _mc;
IC[] _ic3706 = _ic;
V c_3704 = default;
c_3704 = InvokeC(mk0_3601, "call", ref _mc3705[456], ctx_736, k_3701, o_3702);
if (Truthy(((GetC(c_3704, "I", ref _ic3706[1192]) is var _t3707 && !Truthy(_t3707) ? _t3707 : GetC(GetC(c_3704, "I", ref _ic3706[1193]), "D", ref _ic3706[1194])) is var _t3708 && !Truthy(_t3708) ? _t3708 : GetC(GetC(GetC(c_3704, "I", ref _ic3706[1195]), "D", ref _ic3706[1196]), "wing", ref _ic3706[1197])))) {
V p0_3709 = default;
double ph_3710 = 0;
p0_3709 = InvokeC(GetC(c_3704, "pose", ref _ic3706[1198]), "bind", ref _mc3705[457], c_3704);
ph_3710 = (ToNum(InvokeC(GV("Math", ref _ic3706[1199]), "random", ref _mc3705[458])) * 6D);
SetC(c_3704, "pose", Fn((V _arrowThis3718, int _argc3711, V p_3717, V _a3714, V _a3715, V _a3716, V[] _rest3712) => {
MC[] _mc3722 = _mc;
IC[] _ic3719 = _ic;
if (Truthy((p_3717 is var _t3720 && !Truthy(_t3720) ? _t3720 : ((GtN(GetC(p_3717, "armL", ref _ic3719[1200]), 115D) || GtN(GetC(p_3717, "armR", ref _ic3719[1201]), 115D)) ? V.True : V.False)))) {
double f_3721 = 0;
f_3721 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3719[1202]), "now", ref _mc3722[459])) / 1000D) * 26D) + ph_3710))));
p_3717 = Object_assign(NewObj(0).V, p_3717);
if (GtN(GetC(p_3717, "armL", ref _ic3719[1203]), 115D)) {
SetC(p_3717, "armL", ((V)(f_3721)), ref _ic3719[1204]);
}
if (GtN(GetC(p_3717, "armR", ref _ic3719[1205]), 115D)) {
SetC(p_3717, "armR", ((V)(f_3721)), ref _ic3719[1206]);
}
}
return Call(p0_3709, V.Undef, p_3717);
return default;
}, 1, "", true), ref _ic3706[1207]);
} else {
V NT_3723 = default;
NT_3723 = (Truthy(GetC(c_3704, "I", ref _ic3706[1209])) ? Call(NOTUBE_3602, V.Undef, GetC(c_3704, "I", ref _ic3706[1208])) : V.Null);
if (Truthy(NT_3723)) {
V p0_3724 = default;
p0_3724 = InvokeC(GetC(c_3704, "pose", ref _ic3706[1210]), "bind", ref _mc3705[460], c_3704);
SetC(c_3704, "pose", Fn((V _arrowThis3732, int _argc3725, V p_3731, V _a3728, V _a3729, V _a3730, V[] _rest3726) => {
return Call(p0_3724, V.Undef, Call(NT_3723, V.Undef, p_3731));
}, 1, "", true), ref _ic3706[1211]);
if (Truthy((GetC(GetC(c_3704, "I", ref _ic3706[1212]), "E", ref _ic3706[1213]) is var _t3733 && !Truthy(_t3733) ? _t3733 : GetC(GetC(GetC(c_3704, "I", ref _ic3706[1214]), "E", ref _ic3706[1215]), "armT", ref _ic3706[1216])))) {
InvokeC(GetC(GetC(GetC(c_3704, "I", ref _ic3706[1219]), "E", ref _ic3706[1220]), "armT", ref _ic3706[1221]), "forEach", ref _mc3705[461], Fn((V _arrowThis3741, int _argc3734, V e_3740, V _a3737, V _a3738, V _a3739, V[] _rest3735) => {
IC[] _ic3742 = _ic;
return SetC(GetC(e_3740, "style", ref _ic3742[1217]), "display", ((V)("none")), ref _ic3742[1218]);
}, 1, "", true));
}
}
}
return c_3704;
return default;
}, 2, "", true), ref _ic3603[1222]);
}
{ V _t3743 = ctx_736;
if (_t3743.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3743));
{ V _t3744 = Get(_t3743, "bg");
bg_737 = _t3744; }
{ V _t3745 = Get(_t3743, "fg");
fg_738 = _t3745; }
{ V _t3746 = Get(_t3743, "W");
W_739 = _t3746; }
{ V _t3747 = Get(_t3743, "H");
H_740 = _t3747; } }
Call(css_87, V.Undef);
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3603[1223]), "_opt", ref _ic3603[1224]) is var _t3748 && Truthy(_t3748) ? _t3748 : ((V)("orange")));
slideBg_742 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[185], _ln[185], ((V)((-20D))), ((V)((-20D))), Add(W_739, ((V)(40D))), Add(H_740, ((V)(40D))), ((V)("#84c35b"))), bg_737);
wL_743 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_737);
gMow_744 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawn_745 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawnFar_746 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_737), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3603[1225]);
{
JsStrBuf m_3749 = null;
m_3749 = JsStrBuf.Local("");
{
double s_3750 = 0;
s_3750 = (-3000D);
while (true) {
if (!((s_3750 < (LEN_47 + 3000D)))) break;
m_3749.V(Call(quad_33, V.Undef, ((V)(s_3750)), ((V)((s_3750 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3750 = (s_3750 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)(m_3749.Str)), ((V)("#8ec866"))), gMow_744);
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
gLawnNear_762 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_757);
gCloudF_763 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_757);
scF_764 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[189], _ln[189], ((V)("display:none"))), fg_738);
speedL_765 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_738);
hud_766 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_738);
meSh_767 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[190], _ln[190], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3603[1226])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3603[1227])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_754);
stands_768 = Arr();
riderD_769 = ((V)(0D));
chunks_773 = New(GV("Map", ref _ic3603[1228]));
Lp_774 = Fn((V _arrowThis3758, int _argc3752, V px_1001, V _a3755, V _a3756, V _a3757, V[] _rest3753) => {
return ((V)((ToNum(px_1001) / 52D)));
}, 1, "", true);
post_775 = Fn((V _arrowThis3771, int _argc3759, V L_3765, V s_3766, V l_3767, V h0_3768, V[] _rest3760) => {
IC[] _ic3772 = _ic;
V h1_3769 = default;
V w_3770 = default;
h1_3769 = (_argc3759 > 4 ? _rest3760[0] : V.Undef);
w_3770 = (_argc3759 > 5 ? _rest3760[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3766, l_3767, h0_3768))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3766, l_3767, h1_3769))).S("\" stroke=\"").V(GetC(L_3765, "postD", ref _ic3772[1229])).S("\" stroke-width=\"").V(Add((w_3770 is var _t3773 && Truthy(_t3773) ? _t3773 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3766, l_3767, h0_3768))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3766, l_3767, h1_3769))).S("\" stroke=\"").V(GetC(L_3765, "post", ref _ic3772[1230])).S("\" stroke-width=\"").V((w_3770 is var _t3774 && Truthy(_t3774) ? _t3774 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_776 = Fn((V _arrowThis3783, int _argc3775, V a_3781, V b_3782, V _a3779, V _a3780, V[] _rest3776) => {
MC[] _mc3787 = _mc;
V o_3784 = default;
V s_3785 = default;
o_3784 = Arr();
s_3785 = a_3781;
while (Lt(s_3785, b_3782)) {
double e_3786 = 0;
e_3786 = Min(ToNum(b_3782), ToNum(((LtN(s_3785, (DS1_61 + 20D)) || GtN(s_3785, (RS_48 - 20D))) ? Add(s_3785, ((V)(24D))) : b_3782)));
PushC(o_3784, ref _mc3787[462], Arr(s_3785, ((V)(e_3786))));
s_3785 = ((V)(e_3786));
}
return o_3784;
return default;
}, 2, "", true);
qh_777 = Fn((V _arrowThis3799, int _argc3788, V a_3794, V b_3795, V l0_3796, V l1_3797, V[] _rest3789) => {
MC[] _mc3812 = _mc;
V dh_3798 = default;
dh_3798 = (_argc3788 > 4 ? _rest3789[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3794, b_3795), "map", ref _mc3812[463], Fn((V _arrowThis3811, int _argc3800, V _a3802, V _a3803, V _a3804, V _a3805, V[] _rest3801) => {
V x_3808 = default;
V y_3810 = default;
{ V _t3806 = ListOf(_a3802);
{ V _t3807 = GetIdx(_t3806, 0D);
x_3808 = _t3807; }
{ V _t3809 = GetIdx(_t3806, 1D);
y_3810 = _t3809; }
}
return Call(quad_33, V.Undef, x_3808, y_3810, l0_3796, l1_3797, Add(Call(HS_62, V.Undef, x_3808), dh_3798), Add(Call(HS_62, V.Undef, y_3810), dh_3798));
}, 1, "", true)), "join", ref _mc3812[464], ((V)("")));
}, 5, "", true);
strip_778 = Fn((V _arrowThis3824, int _argc3813, V a_3819, V b_3820, V l_3821, V h0_3822, V[] _rest3814) => {
MC[] _mc3837 = _mc;
V h1_3823 = default;
h1_3823 = (_argc3813 > 4 ? _rest3814[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3819, b_3820), "map", ref _mc3837[465], Fn((V _arrowThis3836, int _argc3825, V _a3827, V _a3828, V _a3829, V _a3830, V[] _rest3826) => {
V x_3833 = default;
V y_3835 = default;
{ V _t3831 = ListOf(_a3827);
{ V _t3832 = GetIdx(_t3831, 0D);
x_3833 = _t3832; }
{ V _t3834 = GetIdx(_t3831, 1D);
y_3835 = _t3834; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3833, l_3821, Add(Call(HS_62, V.Undef, x_3833), h0_3822)), Call(Wp_29, V.Undef, y_3835, l_3821, Add(Call(HS_62, V.Undef, y_3835), h0_3822)), Call(Wp_29, V.Undef, y_3835, l_3821, Add(Call(HS_62, V.Undef, y_3835), h1_3823)), Call(Wp_29, V.Undef, x_3833, l_3821, Add(Call(HS_62, V.Undef, x_3833), h1_3823))));
}, 1, "", true)), "join", ref _mc3837[466], ((V)("")));
}, 5, "", true);
edge2_779 = Fn((V _arrowThis3848, int _argc3838, V a_3844, V b_3845, V l_3846, V dh_3847, V[] _rest3839) => {
MC[] _mc3861 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3844, l_3846, Add(Call(HS_62, V.Undef, a_3844), dh_3847)))).V(InvokeC(InvokeC(Call(spans_776, V.Undef, a_3844, b_3845), "map", ref _mc3861[467], Fn((V _arrowThis3860, int _argc3849, V _a3851, V _a3852, V _a3853, V _a3854, V[] _rest3850) => {
V x_3857 = default;
V y_3859 = default;
{ V _t3855 = ListOf(_a3851);
{ V _t3856 = GetIdx(_t3855, 0D);
x_3857 = _t3856; }
{ V _t3858 = GetIdx(_t3855, 1D);
y_3859 = _t3858; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3859, l_3846, Add(Call(HS_62, V.Undef, y_3859), dh_3847)))).End()));
}, 1, "", true)), "join", ref _mc3861[468], ((V)("")))).End()));
}, 4, "", true);
SHL_781 = new Tup(((V)((-3.05))), ((V)((-1.05))));
shadow_782 = Fn((V _arrowThis3870, int _argc3862, V a_3868, V b_3869, V _a3866, V _a3867, V[] _rest3863) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3868, b_3869, ((V)((ToNum(SHL_781.Get(0)) - 0.12))), Add(SHL_781.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3868, b_3869, SHL_781.Get(0), SHL_781.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_783 = Fn((V _arrowThis3879, int _argc3871, V a_3877, V b_3878, V _a3875, V _a3876, V[] _rest3872) => {
IC[] _ic3881 = _ic;
V L_3880 = default;
L_3880 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3877, b_3878, ((V)(1D)), ((V)(0D)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3880, "face", ref _ic3881[1231])).S("\"/><path d=\"").V(Call(qh_777, V.Undef, a_3877, b_3878, ((V)(1D)), ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3880, "top", ref _ic3881[1232])).S("\" stroke=\"").V(GetC(L_3880, "side", ref _ic3881[1233])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3880, "ol", ref _ic3881[1236])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3877, b_3878, ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3880, "ol", ref _ic3881[1234])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3877, b_3878, ((V)(1D)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3880, "rim", ref _ic3881[1235])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_784 = Fn((V _arrowThis3890, int _argc3882, V a_3888, V b_3889, V _a3886, V _a3887, V[] _rest3883) => {
IC[] _ic3892 = _ic;
V L_3891 = default;
L_3891 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3888, b_3889, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3891, "side", ref _ic3892[1237])).S("\"/><path d=\"").V(Call(strip_778, V.Undef, a_3888, b_3889, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3891, "under", ref _ic3892[1238]) is var _t3893 && Truthy(_t3893) ? _t3893 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3891, "under", ref _ic3892[1239])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_777, V.Undef, a_3888, b_3889, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3891, "top", ref _ic3892[1240])).S("\" stroke=\"").V(GetC(L_3891, "side", ref _ic3892[1241])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3891, "ol", ref _ic3892[1244])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3888, b_3889, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_779, V.Undef, a_3888, b_3889, ((V)((-1.12))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3891, "ol", ref _ic3892[1242])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3888, b_3889, ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3891, "rim", ref _ic3892[1243])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_786 = Fn((V _arrowThis3903, int _argc3894, V par_3900, V el_3901, V i_3902, V _a3899, V[] _rest3895) => {
MC[] _mc3908 = _mc;
IC[] _ic3905 = _ic;
V @ref_3904 = default;
SetC(el_3901, "_i", i_3902, ref _ic3905[1245]);
@ref_3904 = V.Null;
{
V c_3906 = default;
c_3906 = GetC(par_3900, "firstChild", ref _ic3905[1246]);
while (true) {
if (!(Truthy(c_3906))) break;
if (Gt(GetC(c_3906, "_i", ref _ic3905[1247]), i_3902)) {
@ref_3904 = c_3906;
break;
}
c_3906 = GetC(c_3906, "nextSibling", ref _ic3905[1248]);
}
}
InvokeC(par_3900, "insertBefore", ref _mc3908[469], el_3901, @ref_3904);
return el_3901;
return default;
}, 3, "", true);
cloud_787 = Fn((V _arrowThis3917, int _argc3909, V k_3915, V @base_3916, V _a3913, V _a3914, V[] _rest3910) => {
MC[] _mc3932 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3915)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3916).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3932[470], Fn((V _arrowThis3931, int _argc3918, V _a3920, V _a3921, V _a3922, V _a3923, V[] _rest3919) => {
V x_3926 = default;
V y_3928 = default;
V r_3930 = default;
{ V _t3924 = ListOf(_a3920);
{ V _t3925 = GetIdx(_t3924, 0D);
x_3926 = _t3925; }
{ V _t3927 = GetIdx(_t3924, 1D);
y_3928 = _t3927; }
{ V _t3929 = GetIdx(_t3924, 2D);
r_3930 = _t3929; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3926).S("\" cy=\"").V(y_3928).S("\" r=\"").V(r_3930).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3932[471], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_792 = Arr();
nextI_793 = 0D;
alive_794 = Arr();
sp_799 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[191], _ln[191], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_740) - 58D)).S(")").End()))), hud_766);
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[192], _ln[192], ((V)("translate(0 0)"))), sp_799), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3603[1249]);
ARC_800 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_801 = (System.Math.PI * 36D);
arc_802 = Fn((V _arrowThis3942, int _argc3933, V st_3939, V w_3940, V o_3941, V _a3938, V[] _rest3934) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[193], _ln[193], ARC_800, ((V)("none")), st_3939, w_3940, ((V)("round"))), (o_3941 is var _t3943 && Truthy(_t3943) ? _t3943 : NewObj(0).V)), sp_799);
}, 3, "", true);
Call(arc_802, V.Undef, ((V)("rgba(60,30,10,0.35)")), ((V)(15D)), Lit(ref _sh[194], _ln[194], ((V)("translate(0 2)"))));
Call(arc_802, V.Undef, ((V)("#6b4426")), ((V)(15D)));
Call(arc_802, V.Undef, ((V)("#ffffff")), ((V)(12D)));
Call(arc_802, V.Undef, ((V)("#6b4426")), ((V)(9D)));
Call(arc_802, V.Undef, ((V)("#7a4e2c")), ((V)(7.5)));
spArc_803 = Call(arc_802, V.Undef, ((V)("#3aa774")), ((V)(7.5)), Lit(ref _sh[195], _ln[195], ((V)("0 999"))));
spSt_804 = Call(arc_802, V.Undef, ((V)("#ffffff")), ((V)(1D)), Lit(ref _sh[196], _ln[196], ((V)("0 999")), ((V)(0.8))));
spSh_805 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[197], _ln[197], ((V)("M-33.5 2A33.5 33.5 0 0 1 33.5 2")), ((V)("none")), ((V)("#ffffff")), ((V)(1.8)), ((V)("round")), ((V)(0.45)), ((V)("0 999"))), sp_799);
spTx_806 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[198], _ln[198], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#5b3418"))), sp_799);
SetC(spTx_806, "textContent", ((V)("0")), ref _ic3603[1250]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[199], _ln[199], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_799), "textContent", ((V)("KM/H")), ref _ic3603[1251]);
tierG_807 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[200], _ln[200], ((V)("translate(0 36)"))), sp_799);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[201], _ln[201], ((V)((-48D))), ((V)((-8D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#6b4426")), ((V)(0.55))), tierG_807);
tierR_808 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[202], _ln[202], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_807);
tierTx_809 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[203], _ln[203], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_807);
spK_810 = (-1D);
spAt_811 = ((V)((-1000000000D)));
nStreak_813 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic3603[1252]), V.Undef, ((V)(9D)))).V, "map", ref _mc3951[472], Fn((V _arrowThis3950, int _argc3944, V _a3946, V _a3947, V _a3948, V _a3949, V[] _rest3945) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[204], _ln[204], ((V)("M0 0H100")), ((V)("#ffffff")), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_765);
}, 0, "", true));
NLINES_814 = 0D;
lines_815 = Arr();
{
double i_3952 = 0;
i_3952 = 0D;
while (true) {
if (!((i_3952 < NLINES_814))) break;
PushC(lines_815, ref _mc3951[476], Lit(ref _sh[206], _ln[206], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[205], _ln[205], ((V)("#ffffff")), ((V)((NumTruthy((i_3952 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_765), ((V)((ToNum(InvokeC(GV("Math", ref _ic3603[1253]), "random", ref _mc3951[473])) * ToNum(W_739)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3603[1254]), "random", ref _mc3951[474])) * ToNum(H_740)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3603[1255]), "random", ref _mc3951[475])) * 0.8)))), ((i_3952 < 6D) ? V.True : V.False)));
i_3952++;
}
}
flash_816 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[207], _ln[207], ((V)((-10D))), ((V)((-10D))), Add(W_739, ((V)(20D))), Add(H_740, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_738);
AU_817 = V.Null;
me_821 = InvokeC(ctx_736, "creature", ref _mc3951[477], GetC(ctx_736, "playerKey", ref _ic3603[1256]), Lit(ref _sh[208], _ln[208], ((V)(58D))));
InvokeC(me_821, "depth", ref _mc3951[478], ((V)(0D)));
C0_822 = Arr(((V)(165D)), ((V)(135D)));
C1_823 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_824 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_825 = Arr(((V)(198D)), ((V)(152D)));
Z0_826 = 0.86;
tNow_827 = ((V)(0D));
friends_828 = V.Null;
pool_829 = V.Null;
dive_830 = V.Null;
WINGED_831 = (!(!(Truthy(((GetC(me_821, "I", ref _ic3603[1257]) is var _t3954 && !Truthy(_t3954) ? _t3954 : GetC(GetC(me_821, "I", ref _ic3603[1258]), "D", ref _ic3603[1259])) is var _t3955 && !Truthy(_t3955) ? _t3955 : GetC(GetC(GetC(me_821, "I", ref _ic3603[1260]), "D", ref _ic3603[1261]), "wing", ref _ic3603[1262]))))) ? V.True : V.False);
HUP_832 = Fn((V _arrowThis3963, int _argc3956, V q_3962, V _a3959, V _a3960, V _a3961, V[] _rest3957) => {
return (Truthy(WINGED_831) ? Lit(ref _sh[209], _ln[209], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3962) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3962) * 26D))))))) : Lit(ref _sh[210], _ln[210], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3962) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3962) * 13D) + 0.6))))))));
}, 1, "", true);
st_833 = Lit(ref _sh[211], _ln[211], ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_826)), ((V)(0D)), ((V)(ST0_57)), GetI(RIDE0_824, 0), GetI(RIDE0_824, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_834 = FnTup((V _arrowThis3973, int _argc3964, V s_3970, V l_3971, V h_3972, V _a3969, V[] _rest3965) => {
IC[] _ic3975 = _ic;
Tup p_3974 = default;
p_3974 = CallT(Wp_29, V.Undef, s_3970, l_3971, h_3972);
return new Tup(Add(GetC(st_833, "tx", ref _ic3975[1263]), ((V)((ToNum(GetC(st_833, "z", ref _ic3975[1264])) * ToNum(p_3974.Get(0)))))), Add(GetC(st_833, "ty", ref _ic3975[1265]), ((V)((ToNum(GetC(st_833, "z", ref _ic3975[1266])) * ToNum(p_3974.Get(1)))))));
return default;
}, 3, "", true);
pad_835 = V.Null;
drag_839 = V.Null;
api_840 = NewObj(15).Put("option", Fn((V _self3976, int _argc3977, V id_3983, V _a3980, V _a3981, V _a3982, V[] _rest3978) => {
MC[] _mc3985 = _mc;
if (_self3976.IsNullish) _self3976 = GlobalV;
look_741 = id_3983;
{
foreach (V _k3984 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc3985[479])).V)) {
V i_3986 = default;
i_3986 = _k3984;
Call(dropChunk_789, V.Undef, i_3986);
}
}
Call(buildStatic_791, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3987, int _argc3988, V _a3990, V _a3991, V _a3992, V _a3993, V[] _rest3989) => {
MC[] _mc3996 = _mc;
IC[] _ic3994 = _ic;
if (_self3987.IsNullish) _self3987 = GlobalV;
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3994[1267]), "_opt", ref _ic3994[1268]) is var _t3995 && Truthy(_t3995) ? _t3995 : look_741);
Call(reset_838, V.Undef);
SetC(st_833, "phase", ((V)("ride")), ref _ic3994[1269]);
SetC(st_833, "t0", tNow_827, ref _ic3994[1270]);
InvokeC(ctx_736, "hint", ref _mc3996[480], ((V)("")));
Call(padOn_836, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc3996[481]);
Call(windOn_818, V.Undef);
Call(GV("setTimeout", ref _ic3994[1273]), V.Undef, Fn((V _arrowThis4013, int _argc4007, V _a4009, V _a4010, V _a4011, V _a4012, V[] _rest4008) => {
MC[] _mc4015 = _mc;
IC[] _ic4014 = _ic;
return ((SEqS(GetC(st_833, "phase", ref _ic4014[1272]), "ride") ? V.True : V.False) is var _t4016 && !Truthy(_t4016) ? _t4016 : InvokeC(ctx_736, "toast", ref _mc4015[483], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_739) / 2D))), ((V)((ToNum(H_740) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self4017, int _argc4018, V p_4024, V _a4021, V _a4022, V _a4023, V[] _rest4019) => {
IC[] _ic4025 = _ic;
if (_self4017.IsNullish) _self4017 = GlobalV;
drag_839 = Lit(ref _sh[212], _ln[212], GetC(p_4024, "x", ref _ic4025[1274]), GetC(p_4024, "y", ref _ic4025[1275]), GetC(st_833, "tgt", ref _ic4025[1276]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self4026, int _argc4027, V p_4033, V _a4030, V _a4031, V _a4032, V[] _rest4028) => {
IC[] _ic4035 = _ic;
double d_4034 = 0;
if (_self4026.IsNullish) _self4026 = GlobalV;
if (!(Truthy(drag_839))) {
return default;
}
d_4034 = ((ToNum(GetC(p_4033, "x", ref _ic4035[1277])) - ToNum(GetC(drag_839, "x", ref _ic4035[1278]))) - (ToNum(GetC(p_4033, "y", ref _ic4035[1279])) - ToNum(GetC(drag_839, "y", ref _ic4035[1280]))));
if ((System.Math.Abs(d_4034) > 26D)) {
Call(lane_837, V.Undef, ((V)(((d_4034 > 0D) ? 1D : (-1D)))));
SetC(drag_839, "x", GetC(p_4033, "x", ref _ic4035[1281]), ref _ic4035[1282]);
SetC(drag_839, "y", GetC(p_4033, "y", ref _ic4035[1283]), ref _ic4035[1284]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self4036, int _argc4037, V _a4039, V _a4040, V _a4041, V _a4042, V[] _rest4038) => {
if (_self4036.IsNullish) _self4036 = GlobalV;
drag_839 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self4043, int _argc4044, V k_4050, V dn_4051, V _a4048, V _a4049, V[] _rest4045) => {
double d_4052 = 0;
if (_self4043.IsNullish) _self4043 = GlobalV;
d_4052 = ((((SEqS(k_4050, "ArrowUp") || SEqS(k_4050, "ArrowRight")) || SEqS(k_4050, "w")) || SEqS(k_4050, "d")) ? 1D : ((((SEqS(k_4050, "ArrowDown") || SEqS(k_4050, "ArrowLeft")) || SEqS(k_4050, "s")) || SEqS(k_4050, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_4052))) {
return default;
}
if (Truthy(dn_4051)) {
Call(lane_837, V.Undef, ((V)(d_4052)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis4059, int _argc4053, V _a4055, V _a4056, V _a4057, V _a4058, V[] _rest4054) => {
MC[] _mc4061 = _mc;
IC[] _ic4060 = _ic;
return Lit(ref _sh[213], _ln[213], GetC(st_833, "phase", ref _ic4060[1285]), ((V)(Round(ToNum(GetC(st_833, "s", ref _ic4060[1286]))))), ((V)(ToNum(InvokeC(GetC(st_833, "l", ref _ic4060[1287]), "toFixed", ref _mc4061[484], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_833, "v", ref _ic4060[1288]), "toFixed", ref _mc4061[485], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_833, "h", ref _ic4060[1289]))))), ((V)(Round(ToNum(GetC(st_833, "top", ref _ic4060[1290]))))), GetC(st_833, "boosts", ref _ic4060[1291]), GetC(st_833, "bonks", ref _ic4060[1292]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_827) - ToNum(GetC(st_833, "t0", ref _ic4060[1293]))) / 1000D))), "toFixed", ref _mc4061[486], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_833, "k", ref _ic4060[1294]), "toFixed", ref _mc4061[487], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_833, "lipV", ref _ic4060[1295]))))), ((V)(ToNum(InvokeC(GetC(st_833, "z", ref _ic4060[1296]), "toFixed", ref _mc4061[488], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self4062, int _argc4063, V k_4069, V _a4066, V _a4067, V _a4068, V[] _rest4064) => {
IC[] _ic4070 = _ic;
if (_self4062.IsNullish) _self4062 = GlobalV;
SetC(st_833, "bot", k_4069, ref _ic4070[1297]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self4071, int _argc4072, V v_4078, V _a4075, V _a4076, V _a4077, V[] _rest4073) => {
IC[] _ic4079 = _ic;
if (_self4071.IsNullish) _self4071 = GlobalV;
SetC(st_833, "v", v_4078, ref _ic4079[1298]);
SetC(st_833, "top", ((V)(Max(ToNum(GetC(st_833, "top", ref _ic4079[1299])), ToNum(v_4078)))), ref _ic4079[1300]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis4086, int _argc4080, V _a4082, V _a4083, V _a4084, V _a4085, V[] _rest4081) => {
MC[] _mc4097 = _mc;
return InvokeC(items_792, "map", ref _mc4097[490], FnTup((V _arrowThis4094, int _argc4087, V q_4093, V _a4090, V _a4091, V _a4092, V[] _rest4088) => {
MC[] _mc4096 = _mc;
IC[] _ic4095 = _ic;
return new Tup(GetC(q_4093, "t", ref _ic4095[1301]), ((V)(Round(ToNum(GetC(q_4093, "s", ref _ic4095[1302]))))), ((V)(ToNum(InvokeC(GetC(q_4093, "l", ref _ic4095[1303]), "toFixed", ref _mc4096[489], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis4104, int _argc4098, V _a4100, V _a4101, V _a4102, V _a4103, V[] _rest4099) => {
return look_741;
}, 0, "_look", true)).Put("_ff", Fn((V _self4105, int _argc4106, V sec_4112, V _a4109, V _a4110, V _a4111, V[] _rest4107) => {
MC[] _mc4118 = _mc;
IC[] _ic4115 = _ic;
double n_4113 = 0;
double tr_4114 = 0;
if (_self4105.IsNullish) _self4105 = GlobalV;
n_4113 = Round((ToNum(sec_4112) * 60D));
tr_4114 = (ToNum(tNow_827) - ToNum(GetC(st_833, "off", ref _ic4115[1304])));
{
double i_4116 = 0;
i_4116 = 0D;
while (true) {
if (!((i_4116 < n_4113))) break;
OpSetC(st_833, "off", 0, ((V)((1000D / 60D))), ref _ic4115[1305]);
InvokeC(api_840, "update", ref _mc4118[491], ((V)((1D / 60D))), ((V)(tr_4114)));
i_4116++;
}
}
return InvokeC(api_840, "_state", ref _mc4118[492]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4119, int _argc4120, V s_4126, V _a4123, V _a4124, V _a4125, V[] _rest4121) => {
MC[] _mc4127 = _mc;
if (_self4119.IsNullish) _self4119 = GlobalV;
InvokeC(me_821, "play", ref _mc4127[493], ((V)((GeN(s_4126, 2D) ? "happy" : "idle"))));
if (Truthy(friends_828)) {
InvokeC(friends_828, "forEach", ref _mc4127[495], Fn((V _arrowThis4135, int _argc4128, V f_4134, V _a4131, V _a4132, V _a4133, V[] _rest4129) => {
MC[] _mc4137 = _mc;
IC[] _ic4136 = _ic;
return InvokeC(GetC(f_4134, "c", ref _ic4136[1306]), "play", ref _mc4137[494], ((V)((GeN(s_4126, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4138, int _argc4139, V _a4141, V _a4142, V _a4143, V _a4144, V[] _rest4140) => {
if (_self4138.IsNullish) _self4138 = GlobalV;
Call(windOff_820, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4145, int _argc4146, V dt_4152, V t_4153, V _a4150, V _a4151, V[] _rest4147) => {
MC[] _mc4168 = _mc;
IC[] _ic4157 = _ic;
V L_4154 = default;
V E_4155 = default;
V fast_4156 = default;
if (_self4145.IsNullish) _self4145 = GlobalV;
t_4153 = Add(t_4153, GetC(st_833, "off", ref _ic4157[1307]));
tNow_827 = t_4153;
L_4154 = GetK(LOOK_66, look_741);
E_4155 = Lit(ref _sh[214], _ln[214], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_833, "phase", ref _ic4157[1308]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4157[1309]), "ramp"))) {
double w_4158 = 0;
double nn_4159 = 0;
double hh_4160 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "s", ref _ic4157[1310])) / LEN_47))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_833, "bot", ref _ic4157[1311]))) {
Call(botSteer_841, V.Undef, t_4153);
}
if (Truthy(GetC(st_833, "key", ref _ic4157[1312]))) {
SetC(st_833, "tgt", Call(cl_18, V.Undef, Add(GetC(st_833, "tgt", ref _ic4157[1313]), ((V)(((ToNum(GetC(st_833, "key", ref _ic4157[1314])) * 2.4) * ToNum(dt_4152))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4157[1315]);
}
w_4158 = ((GtN(GetC(st_833, "stun", ref _ic4157[1316]), 0D) ? 9D : 17D) * ToNum(GetC(L_4154, "steer", ref _ic4157[1317])));
nn_4159 = Max(1D, System.Math.Ceiling((ToNum(dt_4152) / 0.008)));
hh_4160 = (ToNum(dt_4152) / nn_4159);
{
double i_4161 = 0;
i_4161 = 0D;
while (true) {
if (!((i_4161 < nn_4159))) break;
SetC(st_833, "lv", Add((GetC(st_833, "lv", ref _ic4157[1318]) is var _t4163 && Truthy(_t4163) ? _t4163 : ((V)(0D))), ((V)(((((w_4158 * w_4158) * (ToNum(GetC(st_833, "tgt", ref _ic4157[1319])) - ToNum(GetC(st_833, "l", ref _ic4157[1320])))) - ((2D * w_4158) * ToNum((GetC(st_833, "lv", ref _ic4157[1321]) is var _t4164 && Truthy(_t4164) ? _t4164 : ((V)(0D)))))) * hh_4160)))), ref _ic4157[1322]);
OpSetC(st_833, "l", 0, ((V)((ToNum(GetC(st_833, "lv", ref _ic4157[1323])) * hh_4160))), ref _ic4157[1324]);
i_4161++;
}
}
SetC(st_833, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_833, "lv", ref _ic4157[1325])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4157[1326]);
if (LtN(GetC(st_833, "s", ref _ic4157[1327]), SD0_56)) {
SetC(st_833, "v", ((V)(Min(14D, ToNum(Add(GetC(st_833, "v", ref _ic4157[1328]), ((V)((30D * ToNum(dt_4152))))))))), ref _ic4157[1329]);
} else {
if ((LtN(GetC(st_833, "v", ref _ic4157[1330]), (VB_38 + 8D)) && LtN(GetC(st_833, "s", ref _ic4157[1331]), 1000D))) {
SetC(st_833, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_833, "v", ref _ic4157[1332]), ((V)((34D * ToNum(dt_4152))))))))), ref _ic4157[1333]);
} else {
SetC(st_833, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_833, "v", ref _ic4157[1334]))))), ref _ic4157[1335]);
}
}
if (GtN(GetC(st_833, "mud", ref _ic4157[1336]), 0D)) {
SetC(st_833, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_833, "v", ref _ic4157[1337])) - (24D * ToNum(dt_4152)))))), ref _ic4157[1338]);
OpSetC(st_833, "mud", 1, dt_4152, ref _ic4157[1339]);
}
SetC(st_833, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_833, "v", ref _ic4157[1340]))))), ref _ic4157[1341]);
SetC(st_833, "top", ((V)(Max(ToNum(GetC(st_833, "top", ref _ic4157[1342])), ToNum(GetC(st_833, "v", ref _ic4157[1343]))))), ref _ic4157[1344]);
SetC(st_833, "ps", GetC(st_833, "s", ref _ic4157[1345]), ref _ic4157[1346]);
OpSetC(st_833, "s", 0, ((V)(((ToNum(Add(GetC(st_833, "v", ref _ic4157[1347]), ((V)((GtN((GetC(st_833, "nitro", ref _ic4157[1350]) is var _t4166 && Truthy(_t4166) ? _t4166 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_833, "nk", ref _ic4157[1348]) is var _t4165 && Truthy(_t4165) ? _t4165 : ((V)(1D))))) * Pow(ToNum(GetC(st_833, "nitro", ref _ic4157[1349])), 1.5)) : 0D))))) * KV_40) * ToNum(dt_4152)))), ref _ic4157[1351]);
SetC(st_833, "stun", ((V)(Max(0D, (ToNum(GetC(st_833, "stun", ref _ic4157[1352])) - ToNum(dt_4152))))), ref _ic4157[1353]);
SetC(st_833, "boostT", ((V)(Max(0D, (ToNum(GetC(st_833, "boostT", ref _ic4157[1354])) - ToNum(dt_4152))))), ref _ic4157[1355]);
SetC(st_833, "nitro", ((V)(Max(0D, (ToNum((GetC(st_833, "nitro", ref _ic4157[1356]) is var _t4167 && Truthy(_t4167) ? _t4167 : ((V)(0D)))) - ToNum(dt_4152))))), ref _ic4157[1357]);
SetC(st_833, "punch", ((V)(Max(0D, (ToNum(GetC(st_833, "punch", ref _ic4157[1358])) - (ToNum(dt_4152) * 2.5))))), ref _ic4157[1359]);
if ((SEqS(GetC(st_833, "phase", ref _ic4157[1360]), "ride") && (GtN(GetC(st_833, "ha", ref _ic4157[1361]), 0D) || GtN(GetC(st_833, "vh", ref _ic4157[1362]), 0D)))) {
OpSetC(st_833, "vh", 1, ((V)((GA_52 * ToNum(dt_4152)))), ref _ic4157[1363]);
OpSetC(st_833, "ha", 0, ((V)((ToNum(GetC(st_833, "vh", ref _ic4157[1364])) * ToNum(dt_4152)))), ref _ic4157[1365]);
if (LeN(GetC(st_833, "ha", ref _ic4157[1366]), 0D)) {
SetC(st_833, "ha", ((V)(0D)), ref _ic4157[1367]);
SetC(st_833, "vh", ((V)(0D)), ref _ic4157[1368]);
OpSetC(st_833, "v", 0, ((V)(2D)), ref _ic4157[1369]);
InvokeSpread(ctx_736, "burst", new ArrBuilder().Spread(Call(scr_834, V.Undef, GetC(st_833, "s", ref _ic4157[1370]), GetC(st_833, "l", ref _ic4157[1371]), Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic4157[1372])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[215], _ln[215], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4168[496]);
}
}
if ((GeN(GetC(st_833, "s", ref _ic4157[1373]), RS_48) && SEqS(GetC(st_833, "phase", ref _ic4157[1374]), "ride"))) {
Call(padOn_836, V.Undef, ((V)(0D)));
SetC(st_833, "phase", ((V)("ramp")), ref _ic4157[1375]);
SetC(st_833, "ha", ((V)(0D)), ref _ic4157[1376]);
SetC(st_833, "vh", ((V)(0D)), ref _ic4157[1377]);
}
SetC(st_833, "h", Add(Call(HS_62, V.Undef, GetC(st_833, "s", ref _ic4157[1378])), GetC(st_833, "ha", ref _ic4157[1379])), ref _ic4157[1380]);
if ((!(Truthy(GetC(st_833, "toldPool", ref _ic4157[1381]))) && GtN(GetC(st_833, "s", ref _ic4157[1382]), (RS_48 - 2140D)))) {
SetC(st_833, "toldPool", ((V)(1D)), ref _ic4157[1383]);
InvokeC(ctx_736, "toast", ref _mc4168[497], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_739) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_842, V.Undef);
if (GeN(GetC(st_833, "s", ref _ic4157[1384]), LEN_47)) {
Call(launch_843, V.Undef);
}
}
if (SEqS(GetC(st_833, "phase", ref _ic4157[1385]), "fly")) {
Tup p_4169 = default;
OpSetC(st_833, "s", 0, ((V)((ToNum(GetC(st_833, "vs", ref _ic4157[1386])) * ToNum(dt_4152)))), ref _ic4157[1387]);
OpSetC(st_833, "vh", 1, ((V)((GF_53 * ToNum(dt_4152)))), ref _ic4157[1388]);
OpSetC(st_833, "h", 0, ((V)((ToNum(GetC(st_833, "vh", ref _ic4157[1389])) * ToNum(dt_4152)))), ref _ic4157[1390]);
p_4169 = CallT(scr_834, V.Undef, GetC(st_833, "s", ref _ic4157[1391]), GetC(st_833, "l", ref _ic4157[1392]), GetC(st_833, "h", ref _ic4157[1393]));
if (((LtN(p_4169.Get(1), (-90D)) || ((ToNum(t_4153) - ToNum(GetC(st_833, "tf", ref _ic4157[1394]))) > 1300D)) && !(Truthy(GetC(st_833, "tr", ref _ic4157[1395]))))) {
Call(transition_844, V.Undef);
}
}
fast_4156 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_833, "v", ref _ic4157[1396])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_833, "phase", ref _ic4157[1397]), "ready")) {
E_4155 = Lit(ref _sh[216], _ln[216], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4153) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4153) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4153) / 180D))))));
} else {
if ((SEqS(GetC(st_833, "phase", ref _ic4157[1398]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4157[1399]), "ramp"))) {
V sw_4170 = default;
sw_4170 = (GetC(st_833, "steer", ref _ic4157[1400]) is var _t4171 && Truthy(_t4171) ? _t4171 : ((V)(0D)));
E_4155 = Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)(((60D + (ToNum(sw_4170) * 25D)) + (ToNum(fast_4156) * 70D)))), ((V)(((60D - (ToNum(sw_4170) * 25D)) + (ToNum(fast_4156) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_833, "v", ref _ic4157[1401])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4156) * 0.5)))), ((V)((ToNum(fast_4156) * 0.35))), ((V)((((-ToNum(sw_4170)) * 13D) + ((FdLibm.Sin((ToNum(t_4153) / 37D)) * ToNum(fast_4156)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_833, "s", ref _ic4157[1402]), SD0_56)) {
Object_assign(E_4155, Lit(ref _sh[218], _ln[218], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4153) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4153) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4153) / 90D)))))));
}
if ((GtN(GetC(st_833, "boostT", ref _ic4157[1403]), 0D) || GtN(GetC(st_833, "ha", ref _ic4157[1404]), 4D))) {
Object_assign(E_4155, Lit(ref _sh[219], _ln[219], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_833, "stun", ref _ic4157[1405]), 0D)) {
double u_4172 = 0;
u_4172 = (ToNum(GetC(st_833, "stun", ref _ic4157[1406])) / 0.6);
Object_assign(E_4155, Lit(ref _sh[220], _ln[220], ((V)(((FdLibm.Sin((ToNum(t_4153) / 40D)) * 12D) * u_4172))), ((V)((0.1 * u_4172))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_833, "mud", ref _ic4157[1407]), 0D)) {
Object_assign(E_4155, Lit(ref _sh[221], _ln[221], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_833, "phase", ref _ic4157[1408]), "fly")) {
double q_4173 = 0;
q_4173 = ((ToNum(t_4153) - ToNum(GetC(st_833, "tf", ref _ic4157[1409]))) / 1000D);
E_4155 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_832, V.Undef, ((V)(q_4173)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4173 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4173 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_833, "phase", ref _ic4157[1410]), "dive")) {
if (Truthy(dive_830)) {
InvokeC(dive_830, "update", ref _mc4168[498], dt_4152, t_4153);
}
return default;
}
if (SEqS(GetC(st_833, "phase", ref _ic4157[1411]), "pool")) {
InvokeC(pool_829, "update", ref _mc4168[499], dt_4152, t_4153);
return default;
}
InvokeC(me_821, "pose", ref _mc4168[500], E_4155);
SetC(st_833, "yaw", Call(lerp_19, V.Undef, GetC(st_833, "yaw", ref _ic4157[1412]), ((V)((58D + (SEqS(GetC(st_833, "phase", ref _ic4157[1414]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_833, "steer", ref _ic4157[1413]) is var _t4174 && Truthy(_t4174) ? _t4174 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4152)) * 6D)))))), ref _ic4157[1415]);
InvokeC(me_821, "yaw", ref _mc4168[501], GetC(st_833, "yaw", ref _ic4157[1416]));
Call(camera_851, V.Undef, dt_4152, t_4153);
Call(place_852, V.Undef, t_4153, dt_4152);
Call(hud__853, V.Undef, dt_4152, t_4153);
Call(windSet_819, V.Undef, GetC(st_833, "v", ref _ic4157[1417]), ((SEqS(GetC(st_833, "phase", ref _ic4157[1418]), "ride") || SEqS(GetC(st_833, "phase", ref _ic4157[1419]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_845 = V.Null;
NOAC_846 = (!(Truthy((GetC(GV("window", ref _ic3603[1420]), "AudioContext", ref _ic3603[1421]) is var _t4175 && Truthy(_t4175) ? _t4175 : GetC(GV("window", ref _ic3603[1422]), "webkitAudioContext", ref _ic3603[1423])))) ? V.True : V.False);
snd_847 = Fn((V _arrowThis4182, int _argc4176, V _a4178, V _a4179, V _a4180, V _a4181, V[] _rest4177) => {
MC[] _mc4184 = _mc;
IC[] _ic4183 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4183[1424]), "getItem", ref _mc4184[502], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4185) {
V e_4186 = default;
e_4186 = Caught(_ex4185);

}
try {
if (!(Truthy(AC2_845))) {
AC2_845 = New((GetC(GV("window", ref _ic4183[1425]), "AudioContext", ref _ic4183[1426]) is var _t4187 && Truthy(_t4187) ? _t4187 : GetC(GV("window", ref _ic4183[1427]), "webkitAudioContext", ref _ic4183[1428])));
}
if (SEqS(GetC(AC2_845, "state", ref _ic4183[1429]), "suspended")) {
InvokeC(AC2_845, "resume", ref _mc4184[503]);
}
} catch (System.Exception _ex4188) {
V e_4189 = default;
e_4189 = Caught(_ex4188);
return V.Null;
}
return AC2_845;
return default;
}, 0, "", true);
friends_828 = InvokeC(InvokeC(ctx_736, "opponent", ref _mc3951[506], ((V)(4D))), "map", ref _mc3951[507], Fn((V _arrowThis4198, int _argc4190, V key_4196, V i_4197, V _a4194, V _a4195, V[] _rest4191) => {
MC[] _mc4200 = _mc;
IC[] _ic4201 = _ic;
V c_4199 = default;
c_4199 = InvokeC(ctx_736, "creature", ref _mc4200[504], key_4196, Lit(ref _sh[222], _ln[222], ((V)((SEqN(i_4197, 1D) ? (-20D) : (SEqN(i_4197, 2D) ? 20D : 0D))))));
InvokeC(c_4199, "hide", ref _mc4200[505], (true ? V.True : V.False));
if (Truthy(GetC(c_4199, "I", ref _ic4201[1430]))) {
SetC(GetC(c_4199, "I", ref _ic4201[1431]), "sqHold", (true ? V.True : V.False), ref _ic4201[1432]);
}
return Lit(ref _sh[223], _ln[223], c_4199, key_4196);
return default;
}, 2, "", true));
Call(reset_838, V.Undef);
Call(camera_851, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_852, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__853, V.Undef, ((V)(0D)), ((V)(0D)));
return api_840;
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
