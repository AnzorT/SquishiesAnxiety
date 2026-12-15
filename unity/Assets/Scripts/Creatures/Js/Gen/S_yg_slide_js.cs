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
        static double H999(double px_1000) { return (px_1000 / 52D); }
        // eo (yg-slide.js:713), called directly
        static double H2503(double x_2435) { return (1D - ((1D - x_2435) * (1D - x_2435))); }
        // SMf (yg-slide.js:136), called directly
        static double H3606(double x_3547) { x_3547 = Max(0D, Min(1D, x_3547)); return ((x_3547 * x_3547) * (3D - (2D * x_3547))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1430);
_mc = NewMC(533);
_sh = new Shape[222];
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
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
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
new string[] { "armL", "armR", "smile", "open" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc4103 = _mc;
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
InvokeC(YG_16, "add", ref _mc4103[532], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_67).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self729, int _argc730, V ctx_736, V _a733, V _a734, V _a735, V[] _rest731) => {
MC[] _mc3866 = _mc;
IC[] _ic3523 = _ic;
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
V meter_811 = default;
V nStreak_812 = default;
double NLINES_813 = 0;
V lines_814 = default;
V flash_815 = default;
V AU_816 = default;
V windOn_817 = default;
V windSet_818 = default;
V windOff_819 = default;
V me_820 = default;
V C0_821 = default;
V C1_822 = default;
V RIDE0_823 = default;
V RIDE1_824 = default;
double Z0_825 = 0;
V tNow_826 = default;
V friends_827 = default;
V pool_828 = default;
V dive_829 = default;
V WINGED_830 = default;
V HUP_831 = default;
V st_832 = default;
V scr_833 = default;
V pad_834 = default;
V padOn_835 = default;
V lane_836 = default;
V reset_837 = default;
V drag_838 = default;
V api_839 = default;
V botSteer_840 = default;
V hits_841 = default;
V launch_842 = default;
V transition_843 = default;
V AC2_844 = default;
V NOAC_845 = default;
V snd_846 = default;
V beep_847 = default;
V diveScene_848 = default;
V poolScene_849 = default;
V camera_850 = default;
V place_851 = default;
V hud__852 = default;
if (_self729.IsNullish) _self729 = GlobalV;
sortIn_770 = Fn((V _self853, int _argc854, V o_860, V fr_861, V _a858, V _a859, V[] _rest855) => {
MC[] _mc867 = _mc;
IC[] _ic865 = _ic;
V par_862 = default;
V @ref_863 = default;
if (_self853.IsNullish) _self853 = GlobalV;
par_862 = (Truthy(fr_861) ? gFront_759 : gBack_755);
@ref_863 = V.Null;
{
V c_864 = default;
c_864 = GetC(par_862, "firstChild", ref _ic865[40]);
while (true) {
if (!(Truthy(c_864))) break;
if (Gt(GetC(c_864, "_d", ref _ic865[41]), GetC(o_860, "d", ref _ic865[42]))) {
@ref_863 = c_864;
break;
}
c_864 = GetC(c_864, "nextSibling", ref _ic865[43]);
}
}
SetC(GetC(o_860, "el", ref _ic865[45]), "_d", GetC(o_860, "d", ref _ic865[44]), ref _ic865[46]);
InvokeC(par_862, "insertBefore", ref _mc867[26], GetC(o_860, "el", ref _ic865[47]), @ref_863);
SetC(o_860, "fr", fr_861, ref _ic865[48]);
return default;
}, 2, "sortIn", false);
addStand_771 = Fn((V _self868, int _argc869, V html_875, V s_876, V l_877, V h_878, V[] _rest870) => {
MC[] _mc883 = _mc;
IC[] _ic882 = _ic;
V el_879 = default;
V o_880 = default;
if (_self868.IsNullish) _self868 = GlobalV;
el_879 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_876, l_877, (h_878 is var _t881 && Truthy(_t881) ? _t881 : ((V)(0D)))))).S(")").End()))));
SetC(el_879, "innerHTML", html_875, ref _ic882[49]);
o_880 = Lit(ref _sh[31], _ln[31], el_879, CallT(Wp_29, V.Undef, s_876, l_877, ((V)(0D))).Get(1), V.Null);
PushC(stands_768, ref _mc883[27], o_880);
Call(sortIn_770, V.Undef, o_880, (Gt(GetC(o_880, "d", ref _ic882[50]), riderD_769) ? V.True : V.False));
return o_880;
return default;
}, 4, "addStand", false);
dropStand_772 = Fn((V _self884, int _argc885, V o_891, V _a888, V _a889, V _a890, V[] _rest886) => {
MC[] _mc894 = _mc;
IC[] _ic893 = _ic;
V i_892 = default;
if (_self884.IsNullish) _self884 = GlobalV;
InvokeC(GetC(o_891, "el", ref _ic893[51]), "remove", ref _mc894[28]);
i_892 = InvokeC(stands_768, "indexOf", ref _mc894[29], o_891);
if (GeN(i_892, 0D)) {
InvokeC(stands_768, "splice", ref _mc894[30], i_892, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_780 = Fn((V _self895, int _argc896, V a_902, V b_903, V _a900, V _a901, V[] _rest897) => {
MC[] _mc918 = _mc;
IC[] _ic907 = _ic;
V L_904 = default;
JsStrBuf d_905 = null;
V R_906 = default;
if (_self895.IsNullish) _self895 = GlobalV;
L_904 = GetK(LOOK_66, look_741);
d_905 = new JsStrBuf("");
if (Le(b_903, a_902)) {
return ((V)(d_905.Str));
}
if (Truthy(GetC(L_904, "bands", ref _ic907[52]))) {
V n_908 = default;
n_908 = GetLen(GetC(L_904, "bands", ref _ic907[53]));
InvokeC(GetC(L_904, "bands", ref _ic907[54]), "forEach", ref _mc918[31], Fn((V _arrowThis917, int _argc909, V c_915, V i_916, V _a913, V _a914, V[] _rest910) => {
d_905.S("<path d=\"").V(Call(qh_777, V.Undef, a_902, b_903, ((V)(((-1D) + ((2D * ToNum(i_916)) / ToNum(n_908))))), ((V)(((-1D) + ((2D * ToNum(Add(i_916, ((V)(1D))))) / ToNum(n_908))))), ((V)(0D)))).S("\" fill=\"").V(c_915).S("\" stroke=\"").V(c_915).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_919 = 0;
s_919 = (System.Math.Floor((ToNum(a_902) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_919)), b_903))) break;
double x0_921 = 0;
double x1_922 = 0;
x0_921 = Max(s_919, ToNum(a_902));
x1_922 = Min((s_919 + 36D), ToNum(b_903));
d_905.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_921)), ((V)(x1_922)), ((V)((-1D))), ((V)(1D)), Call(HS_62, V.Undef, ((V)(x0_921))), Call(HS_62, V.Undef, ((V)(x1_922))))).S("\" fill=\"").V(GetIdx(GetC(L_904, "planks", ref _ic907[55]), ((double)(ToInt32(Round((s_919 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_904, "seam", ref _ic907[56])).S("\" stroke-width=\"1\"/>");
s_919 = (s_919 + 36D);
}
}
}
if (Truthy(GetC(L_904, "gut", ref _ic907[57]))) {
d_905.S("<path d=\"").V(Call(qh_777, V.Undef, a_902, b_903, ((V)((-1D))), ((V)((-0.9))), ((V)(0D)))).V(Call(qh_777, V.Undef, a_902, b_903, ((V)(0.9)), ((V)(1D)), ((V)(0D)))).S("\" fill=\"").V(GetC(L_904, "gut", ref _ic907[58])).S("\"/>");
d_905.S("<path d=\"").V(Call(edge2_779, V.Undef, a_902, b_903, ((V)((-0.9))), ((V)(0D)))).V(Call(edge2_779, V.Undef, a_902, b_903, ((V)(0.9)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"").V((GetC(L_904, "ol", ref _ic907[59]) is var _t923 && Truthy(_t923) ? _t923 : ((V)("#4b3b22")))).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.4\"/>");
}
{
foreach (V _k924 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_925 = default;
lb_925 = _k924;
{
double s_926 = 0;
s_926 = (System.Math.Floor((ToNum(a_902) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_926)), b_903))) break;
double x0_928 = 0;
double x1_929 = 0;
x0_928 = Max(s_926, ToNum(a_902));
x1_929 = Min((s_926 + 42D), ToNum(b_903));
if ((x1_929 > x0_928)) {
d_905.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_928)), ((V)(x1_929)), ((V)((ToNum(lb_925) - 0.04))), Add(lb_925, ((V)(0.04))), Call(HS_62, V.Undef, ((V)(x0_928))), Call(HS_62, V.Undef, ((V)(x1_929))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_904, "lane", ref _ic907[60]) is var _t930 && Truthy(_t930) ? _t930 : ((V)(1D)))).S("\"/>");
}
s_926 = (s_926 + 70D);
}
}
}
}
{
foreach (V _k931 in new JsIter(LANES_39)) {
V lc_932 = default;
lc_932 = _k931;
{
double s_933 = 0;
s_933 = ((System.Math.Ceiling((ToNum(a_902) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_933 + 30D))), b_903))) break;
d_905.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_933)), ((V)((ToNum(lc_932) - 0.22))), Call(HS_62, V.Undef, ((V)(s_933)))), Call(Wp_29, V.Undef, ((V)((s_933 + 22D))), lc_932, Call(HS_62, V.Undef, ((V)((s_933 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_933)), Add(lc_932, ((V)(0.22))), Call(HS_62, V.Undef, ((V)(s_933)))), Call(Wp_29, V.Undef, ((V)((s_933 - 12D))), Add(lc_932, ((V)(0.22))), Call(HS_62, V.Undef, ((V)((s_933 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_933 + 10D))), lc_932, Call(HS_62, V.Undef, ((V)((s_933 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_933 - 12D))), ((V)((ToNum(lc_932) - 0.22))), Call(HS_62, V.Undef, ((V)((s_933 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_904, "arrow", ref _ic907[61]) is var _t935 && Truthy(_t935) ? _t935 : ((V)(0.55)))).S("\"/>");
s_933 = (s_933 + 210D);
}
}
}
}
{
double s_936 = 0;
s_936 = (System.Math.Ceiling((ToNum(a_902) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_936)), b_903))) break;
V seam_938 = default;
seam_938 = (((s_936 % 150D) == 0D) ? V.True : V.False);
d_905.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_936)), ((V)((-1D))), Call(HS_62, V.Undef, ((V)(s_936)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_936)), ((V)(1D)), Call(HS_62, V.Undef, ((V)(s_936)))))).S("\" stroke=\"").V(GetC(L_904, "seam", ref _ic907[62])).S("\" stroke-width=\"").N((Truthy(seam_938) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_938) ? 0.75 : 0.45)).S("\"/>");
s_936 = (s_936 + 50D);
}
}
R_906 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_902)) + 7D))));
{
double k_939 = 0;
k_939 = 0D;
while (true) {
if (!((k_939 < 4D))) break;
V s_941 = default;
double l_942 = 0;
V e_943 = default;
s_941 = Add(a_902, ((V)((ToNum(Call(R_906, V.Undef)) * (ToNum(b_903) - ToNum(a_902))))));
l_942 = ((-0.8) + (ToNum(Call(R_906, V.Undef)) * 1.6));
e_943 = Add(Add(s_941, ((V)(26D))), ((V)((ToNum(Call(R_906, V.Undef)) * 20D))));
if (Lt(Add(s_941, ((V)(40D))), b_903)) {
d_905.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_941, ((V)(l_942)), Call(HS_62, V.Undef, s_941)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_943, ((V)(l_942)), Call(HS_62, V.Undef, e_943)))).S("\" stroke=\"").V(GetC(L_904, "shine", ref _ic907[63])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_939++;
}
}
return ((V)(d_905.Str));
return default;
}, 2, "surface", false);
addGround_785 = Fn((V _self944, int _argc945, V html_951, V s_952, V l_953, V _a950, V[] _rest946) => {
MC[] _mc961 = _mc;
IC[] _ic958 = _ic;
V par_954 = default;
V d_955 = default;
V el_956 = default;
V @ref_957 = default;
if (_self944.IsNullish) _self944 = GlobalV;
par_954 = (GtN(l_953, 0D) ? gLawnFar_746 : gLawnNear_762);
d_955 = CallT(Wp_29, V.Undef, s_952, l_953, ((V)(0D))).Get(1);
el_956 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_952, l_953, ((V)(0D))))).S(")").End()))));
SetC(el_956, "innerHTML", html_951, ref _ic958[64]);
SetC(el_956, "_d", d_955, ref _ic958[65]);
@ref_957 = V.Null;
{
V c_959 = default;
c_959 = GetC(par_954, "firstChild", ref _ic958[66]);
while (true) {
if (!(Truthy(c_959))) break;
if (Gt(GetC(c_959, "_d", ref _ic958[67]), d_955)) {
@ref_957 = c_959;
break;
}
c_959 = GetC(c_959, "nextSibling", ref _ic958[68]);
}
}
InvokeC(par_954, "insertBefore", ref _mc961[32], el_956, @ref_957);
return Lit(ref _sh[33], _ln[33], el_956);
return default;
}, 3, "addGround", false);
buildChunk_788 = Fn((V _self962, int _argc963, V i_969, V _a966, V _a967, V _a968, V[] _rest964) => {
MC[] _mc1038 = _mc;
IC[] _ic1019 = _ic;
double s0_970 = 0;
double s1_971 = 0;
V R_972 = default;
V sec_973 = default;
JsStrBuf d_974 = null;
JsStrBuf dn_975 = null;
JsStrBuf dc_976 = null;
V dcf_977 = default;
V clear_978 = default;
V gl_979 = default;
V g_980 = default;
V gn_981 = default;
V gc_982 = default;
V gcf_983 = default;
V st_984 = default;
double n_985 = 0;
if (_self962.IsNullish) _self962 = GlobalV;
s0_970 = (ToNum(i_969) * CS_46);
s1_971 = (s0_970 + CS_46);
R_972 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_969) * 37D)))));
sec_973 = Call(secAt_59, V.Undef, ((V)(s0_970)));
d_974 = JsStrBuf.Local("");
dn_975 = JsStrBuf.Local("");
dc_976 = JsStrBuf.Local("");
dcf_977 = ((V)(""));
clear_978 = Fn((V _arrowThis994, int _argc986, V s_992, V lp_993, V _a990, V _a991, V[] _rest987) => {
return ((((LtN(s_992, 60D) && GtN(s_992, (T0_55 - 170D))) && GtN(lp_993, (-170D))) && LtN(lp_993, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_995 = 0;
k_995 = 0D;
while (true) {
if (!((k_995 < 4D))) break;
double s_997 = 0;
double lp_998 = 0;
s_997 = (s0_970 + (ToNum(Call(R_972, V.Undef)) * CS_46));
lp_998 = ((k_995 > 1D) ? ((-90D) - (ToNum(Call(R_972, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_972, V.Undef)) * 380D)));
if (Truthy(Call(clear_978, V.Undef, ((V)(s_997)), ((V)(lp_998))))) {
goto _cont996;
}
d_974.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_972, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_972, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_995)), i_969))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_997)), ((V)(H999(lp_998))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_995) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont996: ;
k_995++;
}
}
{
double k_1001 = 0;
k_1001 = 0D;
while (true) {
if (!((k_1001 < 26D))) break;
double s_1003 = 0;
double lp_1004 = 0;
Tup p_1005 = default;
double q_1006 = 0;
s_1003 = (s0_970 + (ToNum(Call(R_972, V.Undef)) * CS_46));
lp_1004 = ((k_1001 < 11D) ? ((-75D) - (ToNum(Call(R_972, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_972, V.Undef)) * 420D)));
p_1005 = CallT(Wp_29, V.Undef, ((V)(s_1003)), ((V)(H999(lp_1004))), ((V)(0D)));
q_1006 = (0.8 + (ToNum(Call(R_972, V.Undef)) * 0.5));
if (Truthy(Call(clear_978, V.Undef, ((V)(s_1003)), ((V)(lp_1004))))) {
goto _cont1002;
}
d_974.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1005.Get(0)) - (4D * q_1006)))))).S(" ").V(Call(r2_20, V.Undef, p_1005.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1006))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1006))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1006))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1006))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1006))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1006))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1006))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1006))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont1002: ;
k_1001++;
}
}
{
double k_1007 = 0;
k_1007 = 0D;
while (true) {
if (!((k_1007 < 8D))) break;
double s_1009 = 0;
double lp_1010 = 0;
Tup p_1011 = default;
V c_1012 = default;
s_1009 = (s0_970 + (ToNum(Call(R_972, V.Undef)) * CS_46));
lp_1010 = (LtN(Call(R_972, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_972, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_972, V.Undef)) * 380D)));
p_1011 = CallT(Wp_29, V.Undef, ((V)(s_1009)), ((V)(H999(lp_1010))), ((V)(0D)));
c_1012 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1007 % 4D));
if (Truthy(Call(clear_978, V.Undef, ((V)(s_1009)), ((V)(lp_1010))))) {
goto _cont1008;
}
{
double j_1013 = 0;
j_1013 = 0D;
while (true) {
if (!((j_1013 < 5D))) break;
d_974.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1011.Get(0), ((V)((FdLibm.Cos((j_1013 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1011.Get(1), ((V)((FdLibm.Sin((j_1013 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1012).S("\"/>");
j_1013++;
}
}
_cont1008: ;
k_1007++;
}
}
if (SEqS(sec_973, "farm")) {
{
double k_1015 = 0;
k_1015 = 0D;
while (true) {
if (!((k_1015 < 2D))) break;
double s_1017 = 0;
double lp_1018 = 0;
s_1017 = (s0_970 + (ToNum(Call(R_972, V.Undef)) * CS_46));
lp_1018 = (120D + (ToNum(Call(R_972, V.Undef)) * 200D));
d_974.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1015)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1017)), ((V)(H999(lp_1018))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1015++;
}
}
}
if (((s0_970 < RS_48) && (s1_971 > SD0_56))) {
d_974.V(Call(shadow_782, V.Undef, ((V)(Max(s0_970, SD0_56))), ((V)(Min(s1_971, RS_48)))));
}
gl_979 = Call(ins_786, V.Undef, gLawn_745, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_969);
SetC(gl_979, "innerHTML", ((V)(d_974.Str)), ref _ic1019[69]);
d_974.Set("");
if (((s0_970 < RS_48) && (s1_971 > SD0_56))) {
double a_1020 = 0;
double b_1021 = 0;
a_1020 = Max(s0_970, SD0_56);
b_1021 = Min(s1_971, RS_48);
d_974.V(Add(Call(surface_780, V.Undef, ((V)(a_1020)), ((V)(b_1021))), Call(farWall_783, V.Undef, ((V)(a_1020)), ((V)(b_1021)))));
dn_975.V(Call(nearSide_784, V.Undef, ((V)(a_1020)), ((V)(b_1021))));
}
g_980 = Call(ins_786, V.Undef, gGround_751, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_969);
SetC(g_980, "innerHTML", ((V)(d_974.Str)), ref _ic1019[70]);
gn_981 = Call(ins_786, V.Undef, gNear_760, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_969);
SetC(gn_981, "innerHTML", ((V)(dn_975.Str)), ref _ic1019[71]);
{
double k_1022 = 0;
k_1022 = 0D;
while (true) {
if (!((k_1022 < 5D))) break;
double s_1024 = 0;
V hs_1025 = default;
V far_1026 = default;
double l_1027 = 0;
double h_1028 = 0;
double q_1029 = 0;
s_1024 = (s0_970 + (ToNum(Call(R_972, V.Undef)) * CS_46));
hs_1025 = Call(HS_62, V.Undef, ((V)(s_1024)));
far_1026 = (LtN(Call(R_972, V.Undef), 0.55) ? V.True : V.False);
l_1027 = (Truthy(far_1026) ? (1.7 + (ToNum(Call(R_972, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_972, V.Undef)) * 2.8)));
h_1028 = ((ToNum(hs_1025) - 70D) - (ToNum(Call(R_972, V.Undef)) * 200D));
q_1029 = (0.7 + (ToNum(Call(R_972, V.Undef)) * 0.8));
if ((GtN(hs_1025, 240D) && (h_1028 > 60D))) {
dc_976.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1024)), ((V)(l_1027)), ((V)(h_1028))))).S(")\">").V(Call(cloud_787, V.Undef, ((V)(q_1029)), ((V)("#d6eaf6")))).S("</g>");
}
k_1022++;
}
}
Call(R_972, V.Undef);
Call(R_972, V.Undef);
Call(R_972, V.Undef);
Call(R_972, V.Undef);
Call(R_972, V.Undef);
gc_982 = Call(ins_786, V.Undef, gCloud_749, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_969);
SetC(gc_982, "innerHTML", ((V)(dc_976.Str)), ref _ic1019[72]);
gcf_983 = Call(ins_786, V.Undef, gCloudF_763, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_969);
SetC(gcf_983, "innerHTML", dcf_977, ref _ic1019[73]);
st_984 = Arr();
n_985 = (8D + System.Math.Floor((ToNum(Call(R_972, V.Undef)) * 4D)));
{
double k_1030 = 0;
k_1030 = 0D;
while (true) {
if (!((k_1030 < n_985))) break;
double s_1032 = 0;
V far_1033 = default;
V r_1034 = default;
V html_1035 = default;
V lp_1036 = default;
s_1032 = (s0_970 + (ToNum(Call(R_972, V.Undef)) * CS_46));
far_1033 = (LtN(Call(R_972, V.Undef), 0.62) ? V.True : V.False);
r_1034 = Call(R_972, V.Undef);
html_1035 = V.Undef;
lp_1036 = V.Undef;
if (Truthy(far_1033)) {
lp_1036 = ((V)((95D + (ToNum(Call(R_972, V.Undef)) * 380D))));
html_1035 = (SEqS(sec_973, "farm") ? (LtN(r_1034, 0.6) ? Call(sunflower_80, V.Undef) : Call(tree_72, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_973, "sprinkle") ? (LtN(r_1034, 0.45) ? Call(sprinkler_76, V.Undef) : (LtN(r_1034, 0.7) ? Call(pinwheel_75, V.Undef, ((V)("#5cb8ff"))) : Call(tree_72, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_973, "garden") ? (LtN(r_1034, 0.3) ? Call(birdhouse_77, V.Undef) : (LtN(r_1034, 0.55) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1034, 0.65) && GtN(lp_1036, 200D)) ? Call(shed_78, V.Undef) : Call(tree_72, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1034, 0.5) ? Call(tree_72, V.Undef, ((V)((0.8 + (ToNum(Call(R_972, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1034, 0.75) ? Call(bush_73, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_75, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1036 = ((V)(((-85D) - (ToNum(Call(R_972, V.Undef)) * 30D))));
html_1035 = (LtN(r_1034, 0.45) ? Call(flowers_74, V.Undef, ((V)(((ToNum(i_969) * 7D) + k_1030)))) : (LtN(r_1034, 0.55) ? Call(flowers_74, V.Undef, ((V)((((ToNum(i_969) * 7D) + k_1030) + 3D)))) : (LtN(r_1034, 0.65) ? Call(pinwheel_75, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1030 % 3D))) : ((V)("")))));
if (GeN(r_1034, 0.65)) {
lp_1036 = ((V)(((-140D) - (ToNum(Call(R_972, V.Undef)) * 180D))));
html_1035 = (GtN(r_1034, 0.9) ? Call(tree_72, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1034, 0.8) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)((SEqS(sec_973, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1034, 0.72) ? Call(fence_85, V.Undef, ((V)((84D + (Round((ToNum(Call(R_972, V.Undef)) * 3D)) * 14D))))) : Call(bed_86, V.Undef, ((V)(((ToNum(i_969) * 5D) + k_1030)))))));
}
}
if (Truthy((html_1035 is var _t1037 && !Truthy(_t1037) ? _t1037 : (!(Truthy(Call(clear_978, V.Undef, ((V)(s_1032)), lp_1036))) ? V.True : V.False)))) {
PushC(st_984, ref _mc1038[33], Call(addGround_785, V.Undef, html_1035, ((V)(s_1032)), ((V)(H999(ToNum(lp_1036))))));
}
k_1030++;
}
}
InvokeC(chunks_773, "set", ref _mc1038[34], i_969, Lit(ref _sh[34], _ln[34], g_980, gn_981, gl_979, gc_982, gcf_983, st_984));
return default;
}, 1, "buildChunk", false);
dropChunk_789 = Fn((V _self1039, int _argc1040, V i_1046, V _a1043, V _a1044, V _a1045, V[] _rest1041) => {
MC[] _mc1048 = _mc;
IC[] _ic1049 = _ic;
V c_1047 = default;
if (_self1039.IsNullish) _self1039 = GlobalV;
c_1047 = InvokeC(chunks_773, "get", ref _mc1048[35], i_1046);
if (!(Truthy(c_1047))) {
return default;
}
InvokeC(GetC(c_1047, "g", ref _ic1049[74]), "remove", ref _mc1048[36]);
InvokeC(GetC(c_1047, "gn", ref _ic1049[75]), "remove", ref _mc1048[37]);
InvokeC(GetC(c_1047, "gl", ref _ic1049[76]), "remove", ref _mc1048[38]);
InvokeC(GetC(c_1047, "gc", ref _ic1049[77]), "remove", ref _mc1048[39]);
InvokeC(GetC(c_1047, "gcf", ref _ic1049[78]), "remove", ref _mc1048[40]);
InvokeC(GetC(c_1047, "st", ref _ic1049[79]), "forEach", ref _mc1048[41], dropStand_772);
InvokeC(chunks_773, "delete", ref _mc1048[42], i_1046);
return default;
}, 1, "dropChunk", false);
ensure_790 = Fn((V _self1050, int _argc1051, V sc_1057, V z_1058, V _a1055, V _a1056, V[] _rest1052) => {
MC[] _mc1062 = _mc;
double a_1059 = 0;
double b_1060 = 0;
if (_self1050.IsNullish) _self1050 = GlobalV;
a_1059 = System.Math.Floor(((ToNum(sc_1057) - (700D / ToNum(z_1058))) / CS_46));
b_1060 = System.Math.Floor((ToNum(Add(sc_1057, ((V)((1300D / ToNum(z_1058)))))) / CS_46));
{
foreach (V _k1061 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1062[43])).V)) {
V i_1063 = default;
i_1063 = _k1061;
if ((LtN(i_1063, a_1059) || GtN(i_1063, b_1060))) {
Call(dropChunk_789, V.Undef, i_1063);
}
}
}
{
double i_1064 = 0;
i_1064 = a_1059;
while (true) {
if (!((i_1064 <= b_1060))) break;
if (!(Truthy(InvokeC(chunks_773, "has", ref _mc1062[44], ((V)(i_1064)))))) {
Call(buildChunk_788, V.Undef, ((V)(i_1064)));
}
i_1064++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_791 = Fn((V _self1066, int _argc1067, V _a1069, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
MC[] _mc1116 = _mc;
IC[] _ic1105 = _ic;
V L_1073 = default;
JsStrBuf b_1074 = null;
JsStrBuf f_1075 = null;
double a_1076 = 0;
double z_1077 = 0;
double lN_1078 = 0;
double lF_1079 = 0;
double RT_1080 = 0;
V bar_1081 = default;
V fp_1082 = default;
double N_1083 = 0;
V sAt_1084 = default;
JsStrBuf lip_1085 = null;
V edge_1086 = default;
V rev_1087 = default;
V endArt_1088 = default;
V lipB_1089 = default;
JsStrBuf lipF_1090 = null;
V lad_1091 = default;
if (_self1066.IsNullish) _self1066 = GlobalV;
L_1073 = GetK(LOOK_66, look_741);
b_1074 = new JsStrBuf("");
f_1075 = JsStrBuf.Local("");
a_1076 = T0_55;
z_1077 = SD0_56;
lN_1078 = (-1.15);
lF_1079 = 1.15;
RT_1080 = (HT_60 + 56D);
bar_1081 = Fn((V _arrowThis1100, int _argc1092, V pts_1098, V w_1099, V _a1096, V _a1097, V[] _rest1093) => {
MC[] _mc1101 = _mc;
IC[] _ic1102 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1098, "map", ref _mc1101[45], P2_30), "join", ref _mc1101[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1073, "postD", ref _ic1102[80])).S("\" stroke-width=\"").V(Add(w_1099, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1098, "map", ref _mc1101[47], P2_30), "join", ref _mc1101[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1073, "post", ref _ic1102[81])).S("\" stroke-width=\"").V(w_1099).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1074.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1076 - 14D))), ((V)((z_1077 + 20D))), ((V)((lN_1078 - 0.15))), ((V)((lF_1079 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_775, V.Undef, L_1073, ((V)(a_1076)), ((V)(lF_1079)), ((V)(0D)), ((V)(RT_1080)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1073, ((V)(a_1076)), ((V)(lN_1078)), ((V)(0D)), ((V)(RT_1080)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1073, ((V)(z_1077)), ((V)(lF_1079)), ((V)(0D)), ((V)(RT_1080)), ((V)(7D))));
{
double h_1103 = 0;
h_1103 = 6D;
while (true) {
if (!(((h_1103 + 80D) < HT_60))) break;
b_1074.V(Add(Add(Add(Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lF_1079)), ((V)(h_1103))), Call(Wp_29, V.Undef, ((V)(z_1077)), ((V)(lF_1079)), ((V)((h_1103 + 80D))))), ((V)(3D))), Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1077)), ((V)(lF_1079)), ((V)(h_1103))), Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lF_1079)), ((V)((h_1103 + 80D))))), ((V)(3D)))), Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lN_1078)), ((V)(h_1103))), Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lF_1079)), ((V)((h_1103 + 80D))))), ((V)(3D)))), Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lF_1079)), ((V)(h_1103))), Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lN_1078)), ((V)((h_1103 + 80D))))), ((V)(3D)))));
h_1103 = (h_1103 + 92D);
}
}
b_1074.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1076)), ((V)(z_1077)), ((V)(lN_1078)), ((V)(lF_1079)), ((V)(HT_60)))).S("\" fill=\"").V(GetC(L_1073, "deck", ref _ic1105[82])).S("\" stroke=\"").V(GetC(L_1073, "postD", ref _ic1105[83])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1106 = 0;
s_1106 = (a_1076 + 22D);
while (true) {
if (!((s_1106 < (z_1077 - 5D)))) break;
b_1074.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1106)), ((V)(lN_1078)), ((V)(HT_60))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1106)), ((V)(lF_1079)), ((V)(HT_60))))).S("\" stroke=\"").V(GetC(L_1073, "postD", ref _ic1105[84])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1106 = (s_1106 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1116[49], Fn((V _arrowThis1115, int _argc1108, V h_1114, V _a1111, V _a1112, V _a1113, V[] _rest1109) => {
b_1074.V(Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lN_1078)), Add(((V)(HT_60)), h_1114)), Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lF_1079)), Add(((V)(HT_60)), h_1114)), Call(Wp_29, V.Undef, ((V)(z_1077)), ((V)(lF_1079)), Add(((V)(HT_60)), h_1114))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1117 = 0;
l_1117 = (lN_1078 + 0.38);
while (true) {
if (!((l_1117 < (lF_1079 - 0.1)))) break;
b_1074.V(Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(l_1117)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(l_1117)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
l_1117 = (l_1117 + 0.38);
}
}
{
double s_1119 = 0;
s_1119 = (a_1076 + 30D);
while (true) {
if (!((s_1119 < (z_1077 - 8D)))) break;
b_1074.V(Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1119)), ((V)(lF_1079)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(s_1119)), ((V)(lF_1079)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
s_1119 = (s_1119 + 30D);
}
}
b_1074.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1077)), ((V)(lF_1079)), ((V)((RT_1080 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1077)), ((V)(lF_1079)), ((V)((RT_1080 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1073, "bands", ref _ic1105[86])) ? GetI(GetC(L_1073, "bands", ref _ic1105[85]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1073, "postD", ref _ic1105[87])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lF_1079)), ((V)((RT_1080 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lF_1079)), ((V)((RT_1080 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1073, "bands", ref _ic1105[89])) ? GetI(GetC(L_1073, "bands", ref _ic1105[88]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1073, "postD", ref _ic1105[90])).S("\" stroke-width=\"1.5\"/>");
fp_1082 = Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lN_1078)), ((V)(RT_1080)));
b_1074.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1082)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1082, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1073, "postD", ref _ic1105[91])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1082, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1082, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1083 = 12D;
sAt_1084 = Fn((V _arrowThis1128, int _argc1121, V j_1127, V _a1124, V _a1125, V _a1126, V[] _rest1122) => {
return ((V)((RS_48 + (((LEN_47 - RS_48) * ToNum(j_1127)) / N_1083))));
}, 1, "", true);
lip_1085 = new JsStrBuf("");
{
double j_1129 = 0;
j_1129 = 0D;
while (true) {
if (!((j_1129 < N_1083))) break;
V s0_1131 = default;
V s1_1132 = default;
V h0_1133 = default;
V h1_1134 = default;
s0_1131 = Call(sAt_1084, V.Undef, ((V)(j_1129)));
s1_1132 = Call(sAt_1084, V.Undef, ((V)((j_1129 + 1D))));
h0_1133 = Call(HS_62, V.Undef, s0_1131);
h1_1134 = Call(HS_62, V.Undef, s1_1132);
if (Truthy(GetC(L_1073, "bands", ref _ic1105[92]))) {
InvokeC(GetC(L_1073, "bands", ref _ic1105[94]), "forEach", ref _mc1116[50], Fn((V _arrowThis1143, int _argc1135, V c_1141, V i_1142, V _a1139, V _a1140, V[] _rest1136) => {
IC[] _ic1145 = _ic;
V n_1144 = default;
n_1144 = GetLen(GetC(L_1073, "bands", ref _ic1145[93]));
lip_1085.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1131, s1_1132, ((V)(((-1D) + ((2D * ToNum(i_1142)) / ToNum(n_1144))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1142, ((V)(1D))))) / ToNum(n_1144))))), h0_1133, h1_1134)).S("\" fill=\"").V(c_1141).S("\" stroke=\"").V(c_1141).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1085.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1131, s1_1132, ((V)((-1D))), ((V)(1D)), h0_1133, h1_1134)).S("\" fill=\"").V(GetIdx(GetC(L_1073, "planks", ref _ic1105[95]), ((double)(ToInt32(j_1129) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1073, "seam", ref _ic1105[96])).S("\" stroke-width=\"1\"/>");
}
lip_1085.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1131, ((V)((-1D))), h0_1133))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1131, ((V)(1D)), h0_1133))).S("\" stroke=\"").V(GetC(L_1073, "seam", ref _ic1105[97])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1129++;
}
}
edge_1086 = Fn((V _arrowThis1154, int _argc1146, V l_1152, V dh_1153, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1158 = _mc;
V o_1155 = default;
o_1155 = Arr();
{
double j_1156 = 0;
j_1156 = 0D;
while (true) {
if (!((j_1156 <= N_1083))) break;
PushC(o_1155, ref _mc1158[51], Call(Wp_29, V.Undef, Call(sAt_1084, V.Undef, ((V)(j_1156))), l_1152, Add(Call(HS_62, V.Undef, Call(sAt_1084, V.Undef, ((V)(j_1156)))), dh_1153)));
j_1156++;
}
}
return o_1155;
return default;
}, 2, "", true);
rev_1087 = Fn((V _arrowThis1166, int _argc1159, V q_1165, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
MC[] _mc1167 = _mc;
return InvokeC(InvokeC(q_1165, "slice", ref _mc1167[52]), "reverse", ref _mc1167[53]);
}, 1, "", true);
endArt_1088 = Fn((V _arrowThis1174, int _argc1168, V _a1170, V _a1171, V _a1172, V _a1173, V[] _rest1169) => {
V P_1175 = default;
double FZ_1176 = 0;
JsStrBuf e_1177 = null;
V pc_1178 = default;
P_1175 = FnTup((V _arrowThis1187, int _argc1179, V s_1185, V l_1186, V _a1183, V _a1184, V[] _rest1180) => {
return CallT(Wp_29, V.Undef, s_1185, l_1186, Add(Call(HS_62, V.Undef, s_1185), ((V)(0.6))));
}, 2, "", true);
FZ_1176 = (RS_48 - 1080D);
e_1177 = JsStrBuf.Local("");
{
double r_1188 = 0;
r_1188 = 0D;
while (true) {
if (!((r_1188 < 2D))) break;
{
double k_1190 = 0;
k_1190 = 0D;
while (true) {
if (!((k_1190 < 10D))) break;
e_1177.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1175, V.Undef, ((V)((FZ_1176 + (r_1188 * 26D)))), ((V)(((-1D) + (k_1190 / 5D))))), Call(P_1175, V.Undef, ((V)((FZ_1176 + ((r_1188 + 1D) * 26D)))), ((V)(((-1D) + (k_1190 / 5D))))), Call(P_1175, V.Undef, ((V)((FZ_1176 + ((r_1188 + 1D) * 26D)))), ((V)(((-1D) + ((k_1190 + 1D) / 5D))))), Call(P_1175, V.Undef, ((V)((FZ_1176 + (r_1188 * 26D)))), ((V)(((-1D) + ((k_1190 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1188 + k_1190)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1190++;
}
}
r_1188++;
}
}
pc_1178 = Fn((V _arrowThis1199, int _argc1192, V q_1198, V _a1195, V _a1196, V _a1197, V[] _rest1193) => {
MC[] _mc1207 = _mc;
V o_1200 = default;
o_1200 = Arr();
{
double j_1201 = 0;
j_1201 = 0D;
while (true) {
if (!(Lt(((V)(j_1201)), GetLen(q_1198)))) break;
V A_1203 = default;
V B_1204 = default;
A_1203 = GetIdx(q_1198, j_1201);
B_1204 = GetIdx(q_1198, ((j_1201 + 1D) % ToNum(GetLen(q_1198))));
{
double m_1205 = 0;
m_1205 = 0D;
while (true) {
if (!((m_1205 < 4D))) break;
PushC(o_1200, ref _mc1207[54], Call(P_1175, V.Undef, Call(lerp_19, V.Undef, GetI(A_1203, 0), GetI(B_1204, 0), ((V)((m_1205 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1203, 1), GetI(B_1204, 1), ((V)((m_1205 / 4D))))));
m_1205++;
}
}
j_1201++;
}
}
return o_1200;
return default;
}, 1, "", true);
{
double s0_1208 = 0;
s0_1208 = (LEN_47 - 246D);
while (true) {
if (!((s0_1208 > (FZ_1176 + 60D)))) break;
e_1177.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1178, V.Undef, Arr(Arr(((V)(s0_1208)), ((V)((-0.92)))), Arr(((V)((s0_1208 + 170D))), ((V)(0D))), Arr(((V)(s0_1208)), ((V)(0.92))), Arr(((V)((s0_1208 + 64D))), ((V)(0.92))), Arr(((V)((s0_1208 + 234D))), ((V)(0D))), Arr(((V)((s0_1208 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1208 = (s0_1208 - 260D);
}
}
return ((V)(e_1177.Str));
return default;
}, 0, "", true);
lipB_1089 = Call(shadow_782, V.Undef, ((V)(RS_48)), ((V)((LEN_47 + 10D))));
lipB_1089 = ((V)(JsStrBuf.Begin().V(lipB_1089).S(lip_1085.Str).V(Call(endArt_1088, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1086, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1116[55], Call(rev_1087, V.Undef, Call(edge_1086, V.Undef, ((V)(1D)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1073, "face", ref _ic1105[98])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1086, V.Undef, ((V)(1D)), ((V)(WH_51))), "concat", ref _mc1116[56], Call(rev_1087, V.Undef, Call(edge_1086, V.Undef, ((V)(1.12)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1073, "top", ref _ic1105[99])).S("\" stroke=\"").V(GetC(L_1073, "side", ref _ic1105[100])).S("\" stroke-width=\"1\"/>").End()));
lipF_1090 = JsStrBuf.Local("");
lipF_1090.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1086, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1116[57], Call(rev_1087, V.Undef, Call(edge_1086, V.Undef, ((V)((-1.12))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1073, "side", ref _ic1105[101])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1086, V.Undef, ((V)((-1.12))), ((V)(WH_51))), "concat", ref _mc1116[58], Call(rev_1087, V.Undef, Call(edge_1086, V.Undef, ((V)((-1D))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1073, "top", ref _ic1105[102])).S("\" stroke=\"").V(GetC(L_1073, "side", ref _ic1105[103])).S("\" stroke-width=\"1\"/>");
{
V hE_1210 = default;
V cap_1211 = default;
hE_1210 = Call(HS_62, V.Undef, ((V)(LEN_47)));
cap_1211 = Fn((V _arrowThis1220, int _argc1212, V l0_1218, V l1_1219, V _a1216, V _a1217, V[] _rest1213) => {
IC[] _ic1221 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1218, ((V)((ToNum(hE_1210) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1219, ((V)((ToNum(hE_1210) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1219, Add(hE_1210, ((V)(WH_51)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1218, Add(hE_1210, ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1073, "side", ref _ic1221[104])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1089 = ((V)(JsStrBuf.Begin().V(lipB_1089).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), ((V)((ToNum(hE_1210) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), ((V)((ToNum(hE_1210) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), hE_1210), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), hE_1210)))).S("\" fill=\"").V(GetC(L_1073, "side", ref _ic1105[105])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1D))), Add(hE_1210, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1D)), Add(hE_1210, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1211, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1090.V(Call(cap_1211, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_750, "innerHTML", ((V)(b_1074.Str)), ref _ic1105[106]);
SetC(gEnd_752, "innerHTML", lipB_1089, ref _ic1105[107]);
SetC(gEndF_761, "innerHTML", ((V)(lipF_1090.Str)), ref _ic1105[108]);
f_1075.V(Add(Call(post_775, V.Undef, L_1073, ((V)(a_1076)), ((V)(lN_1078)), ((V)(0D)), ((V)(RT_1080)), ((V)(7D))), Call(post_775, V.Undef, L_1073, ((V)(z_1077)), ((V)(lN_1078)), ((V)(0D)), ((V)(RT_1080)), ((V)(7D)))));
lad_1091 = FnTup((V _arrowThis1229, int _argc1222, V s_1228, V _a1225, V _a1226, V _a1227, V[] _rest1223) => {
return new Tup(Call(Wp_29, V.Undef, s_1228, ((V)((lN_1078 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1228, ((V)(lN_1078)), ((V)((HT_60 + 18D)))));
}, 1, "", true);
f_1075.V(Add(Call(bar_1081, V.Undef, Call(lad_1091, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1081, V.Undef, Call(lad_1091, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1230 = 0;
h_1230 = 6D;
while (true) {
if (!(((h_1230 + 80D) < HT_60))) break;
f_1075.V(Add(Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lN_1078)), ((V)(h_1230))), Call(Wp_29, V.Undef, ((V)(z_1077)), ((V)(lN_1078)), ((V)((h_1230 + 80D))))), ((V)(3D))), Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1077)), ((V)(lN_1078)), ((V)(h_1230))), Call(Wp_29, V.Undef, ((V)(a_1076)), ((V)(lN_1078)), ((V)((h_1230 + 80D))))), ((V)(3D)))));
h_1230 = (h_1230 + 92D);
}
}
{
double k_1232 = 0;
k_1232 = 1D;
while (true) {
if (!((k_1232 <= 38D))) break;
double h_1234 = 0;
double l_1235 = 0;
h_1234 = ((k_1232 * HT_60) / 39D);
l_1235 = ((lN_1078 - 1D) + ((1D * h_1234) / (HT_60 + 18D)));
f_1075.V(Call(bar_1081, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1235)), ((V)(h_1234))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1235)), ((V)(h_1234)))), ((V)(3D))));
k_1232++;
}
}
SetC(gStartF_758, "innerHTML", ((V)(f_1075.Str)), ref _ic1105[109]);
return default;
}, 0, "buildStatic", false);
gen_795 = Fn((V _self1236, int _argc1237, V seed_1243, V _a1240, V _a1241, V _a1242, V[] _rest1238) => {
MC[] _mc1317 = _mc;
V R_1244 = default;
V @out_1245 = default;
V SW_1246 = default;
V OUT_1247 = default;
double sw_1248 = 0;
V add_1249 = default;
V LN_1250 = default;
V rampRow_1251 = default;
double s_1252 = 0;
double GAP_1253 = 0;
double GAPL_1254 = 0;
V res_1255 = default;
V rowS_1256 = default;
double sh_1257 = 0;
double aft_1258 = 0;
if (_self1236.IsNullish) _self1236 = GlobalV;
R_1244 = Call(rnd_37, V.Undef, seed_1243);
@out_1245 = Arr();
SW_1246 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1247 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1248 = 0D;
add_1249 = Fn((V _arrowThis1269, int _argc1259, V t_1265, V s_1266, V l_1267, V x_1268, V[] _rest1260) => {
MC[] _mc1270 = _mc;
if (Truthy(GetK(OUT_1247, t_1265))) {
t_1265 = GetIdx(SW_1246, (sw_1248++ % 3D));
}
PushC(@out_1245, ref _mc1270[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1265, s_1266, l_1267, ((V)(0D))), GetK(DEF_65, t_1265), x_1268));
return default;
}, 4, "", true);
LN_1250 = LANES_39;
rampRow_1251 = Fn((V _arrowThis1278, int _argc1271, V s_1277, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
V r_1279 = default;
double n_1280 = 0;
double a_1281 = 0;
r_1279 = Call(R_1244, V.Undef);
n_1280 = (LtN(r_1279, 0.4) ? 1D : (LtN(r_1279, 0.8) ? 2D : 3D));
a_1281 = System.Math.Floor((ToNum(Call(R_1244, V.Undef)) * (4D - n_1280)));
Call(add_1249, V.Undef, ((V)("ramp")), s_1277, ((V)((ToNum(Add(GetIdx(LN_1250, a_1281), GetIdx(LN_1250, ((a_1281 + n_1280) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1280) - 0.03))))), ((V)(n_1280))));
Call(add_1249, V.Undef, ((V)("log")), Add(s_1277, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1252 = 740D;
while ((s_1252 < (RS_48 - 1150D))) {
V sec_1282 = default;
V r_1283 = default;
double ai_1284 = 0;
V A_1285 = default;
V B_1286 = default;
V soft_1287 = default;
sec_1282 = Call(secAt_59, V.Undef, ((V)(s_1252)));
r_1283 = Call(R_1244, V.Undef);
ai_1284 = System.Math.Floor((ToNum(Call(R_1244, V.Undef)) * 3D));
A_1285 = GetIdx(LN_1250, ai_1284);
B_1286 = GetIdx(LN_1250, (((ai_1284 + 1D) + System.Math.Floor((ToNum(Call(R_1244, V.Undef)) * 2D))) % 3D));
soft_1287 = Fn((V _arrowThis1294, int _argc1288, V _a1290, V _a1291, V _a1292, V _a1293, V[] _rest1289) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1244, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1282, "meadow")) {
if (LtN(r_1283, 0.34)) {
Call(add_1249, V.Undef, Call(soft_1287, V.Undef), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.6)) {
Call(add_1249, V.Undef, ((V)("slick")), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.85)) {
Call(add_1249, V.Undef, Call(soft_1287, V.Undef), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("slick")), ((V)((s_1252 + 20D))), B_1286);
} else {
if ((s_1252 > 3000D)) {
Call(rampRow_1251, V.Undef, ((V)(s_1252)));
} else {
Call(add_1249, V.Undef, Call(soft_1287, V.Undef), ((V)(s_1252)), A_1285);
}
}
}
}
} else {
if (SEqS(sec_1282, "garden")) {
if (LtN(r_1283, 0.25)) {
Call(add_1249, V.Undef, ((V)("gnome")), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.45)) {
Call(add_1249, V.Undef, ((V)("gnome")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("bucket")), ((V)((s_1252 + 200D))), B_1286);
} else {
if (LtN(r_1283, 0.6)) {
Call(add_1249, V.Undef, ((V)("mud")), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.8)) {
Call(add_1249, V.Undef, ((V)("slick")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("gnome")), ((V)((s_1252 + 190D))), A_1285);
} else {
if (LtN(r_1283, 0.9)) {
Call(add_1249, V.Undef, ((V)("gold")), ((V)(s_1252)), A_1285);
} else {
Call(rampRow_1251, V.Undef, ((V)(s_1252)));
}
}
}
}
}
} else {
if (SEqS(sec_1282, "farm")) {
if (LtN(r_1283, 0.25)) {
Call(add_1249, V.Undef, ((V)("hay")), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.45)) {
Call(add_1249, V.Undef, ((V)("hay")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("hay")), ((V)((s_1252 + 210D))), B_1286);
} else {
if (LtN(r_1283, 0.62)) {
Call(rampRow_1251, V.Undef, ((V)(s_1252)));
} else {
if (LtN(r_1283, 0.78)) {
Call(add_1249, V.Undef, ((V)("mud")), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.92)) {
Call(add_1249, V.Undef, ((V)("hay")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("slick")), ((V)(s_1252)), B_1286);
} else {
Call(add_1249, V.Undef, ((V)("hay")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("gold")), ((V)((s_1252 + 160D))), B_1286);
}
}
}
}
}
} else {
if (SEqS(sec_1282, "sprinkle")) {
if (LtN(r_1283, 0.28)) {
Call(add_1249, V.Undef, ((V)("slick")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("slick")), ((V)((s_1252 + 200D))), B_1286);
} else {
if (LtN(r_1283, 0.45)) {
Call(add_1249, V.Undef, ((V)("rock")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("slick")), ((V)(s_1252)), B_1286);
} else {
if (LtN(r_1283, 0.62)) {
Call(add_1249, V.Undef, ((V)("rock")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("rock")), ((V)((s_1252 + 210D))), B_1286);
} else {
if (LtN(r_1283, 0.74)) {
Call(add_1249, V.Undef, ((V)("mud")), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.86)) {
Call(add_1249, V.Undef, ((V)("gold")), ((V)(s_1252)), A_1285);
} else {
Call(rampRow_1251, V.Undef, ((V)(s_1252)));
}
}
}
}
}
} else {
if (LtN(r_1283, 0.3)) {
Call(add_1249, V.Undef, ((V)("rock")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("gnome")), ((V)((s_1252 + 210D))), B_1286);
} else {
if (LtN(r_1283, 0.55)) {
Call(add_1249, V.Undef, ((V)("slick")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("rock")), ((V)((s_1252 + 200D))), A_1285);
} else {
if (LtN(r_1283, 0.75)) {
Call(add_1249, V.Undef, ((V)("hay")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("slick")), ((V)(s_1252)), B_1286);
} else {
if (LtN(r_1283, 0.82)) {
Call(add_1249, V.Undef, ((V)("mud")), ((V)(s_1252)), A_1285);
} else {
if (LtN(r_1283, 0.92)) {
Call(rampRow_1251, V.Undef, ((V)(s_1252)));
} else {
Call(add_1249, V.Undef, ((V)("rock")), ((V)(s_1252)), A_1285);
Call(add_1249, V.Undef, ((V)("gold")), ((V)((s_1252 + 170D))), B_1286);
}
}
}
}
}
}
}
}
}
s_1252 = (s_1252 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1252 / LEN_47))))) * (0.88 + (ToNum(Call(R_1244, V.Undef)) * 0.3))));
}
GAP_1253 = 460D;
GAPL_1254 = 1150D;
res_1255 = Arr();
rowS_1256 = ((V)((-1000000000D)));
sh_1257 = 0D;
aft_1258 = 0D;
InvokeC(InvokeC(@out_1245, "sort", ref _mc1317[62], Fn((V _arrowThis1315, int _argc1307, V a_1313, V b_1314, V _a1311, V _a1312, V[] _rest1308) => {
IC[] _ic1316 = _ic;
return ((V)((ToNum(GetC(a_1313, "s", ref _ic1316[116])) - ToNum(GetC(b_1314, "s", ref _ic1316[117])))));
}, 2, "", true)), "forEach", ref _mc1317[63], Fn((V _arrowThis1302, int _argc1295, V q_1301, V _a1298, V _a1299, V _a1300, V[] _rest1296) => {
MC[] _mc1306 = _mc;
IC[] _ic1305 = _ic;
double g_1303 = 0;
double gp_1304 = 0;
OpSetC(q_1301, "s", 0, ((V)(sh_1257)), ref _ic1305[110]);
g_1303 = (ToNum(GetC(q_1301, "s", ref _ic1305[111])) - ToNum(rowS_1256));
if (SEqS(GetC(q_1301, "t", ref _ic1305[112]), "log")) {
rowS_1256 = GetC(q_1301, "s", ref _ic1305[113]);
aft_1258 = 1D;
PushC(res_1255, ref _mc1306[60], q_1301);
return default;
}
gp_1304 = (NumTruthy(aft_1258) ? GAPL_1254 : GAP_1253);
if (((g_1303 >= 40D) && (g_1303 < gp_1304))) {
sh_1257 = (sh_1257 + (gp_1304 - g_1303));
OpSetC(q_1301, "s", 0, ((V)((gp_1304 - g_1303))), ref _ic1305[114]);
}
if ((g_1303 >= 40D)) {
rowS_1256 = GetC(q_1301, "s", ref _ic1305[115]);
aft_1258 = 0D;
}
PushC(res_1255, ref _mc1306[61], q_1301);
return default;
}, 1, "", true));
return InvokeC(res_1255, "filter", ref _mc1317[64], Fn((V _arrowThis1325, int _argc1318, V q_1324, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
IC[] _ic1326 = _ic;
return ((LtN(GetC(q_1324, "s", ref _ic1326[118]), (RS_48 - 1150D)) && (!SEqS(GetC(q_1324, "t", ref _ic1326[119]), "slick") || LtN(Call(R_1244, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_796 = Fn((V _self1327, int _argc1328, V it_1334, V _a1331, V _a1332, V _a1333, V[] _rest1329) => {
MC[] _mc1337 = _mc;
IC[] _ic1336 = _ic;
V html_1335 = default;
if (_self1327.IsNullish) _self1327 = GlobalV;
html_1335 = InvokeK(ART_71, GetC(it_1334, "t", ref _ic1336[120]), it_1334);
if (Truthy(GetC(it_1334, "flat", ref _ic1336[121]))) {
SetC(it_1334, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1334, "s", ref _ic1336[122]), GetC(it_1334, "l", ref _ic1336[123]), Call(HS_62, V.Undef, GetC(it_1334, "s", ref _ic1336[124]))))).S(")").End()))), gDecal_753), ref _ic1336[125]);
SetC(GetC(it_1334, "el", ref _ic1336[126]), "innerHTML", html_1335, ref _ic1336[127]);
} else {
SetC(it_1334, "o", Call(addStand_771, V.Undef, html_1335, GetC(it_1334, "s", ref _ic1336[128]), GetC(it_1334, "l", ref _ic1336[129]), Call(HS_62, V.Undef, GetC(it_1334, "s", ref _ic1336[130]))), ref _ic1336[131]);
SetC(it_1334, "el", GetC(GetC(it_1334, "o", ref _ic1336[132]), "el", ref _ic1336[133]), ref _ic1336[134]);
}
PushC(alive_794, ref _mc1337[65], it_1334);
return default;
}, 1, "spawn", false);
despawn_797 = Fn((V _self1338, int _argc1339, V it_1345, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
MC[] _mc1347 = _mc;
IC[] _ic1346 = _ic;
if (_self1338.IsNullish) _self1338 = GlobalV;
if (Truthy(GetC(it_1345, "o", ref _ic1346[135]))) {
Call(dropStand_772, V.Undef, GetC(it_1345, "o", ref _ic1346[136]));
} else {
if (Truthy(GetC(it_1345, "el", ref _ic1346[137]))) {
InvokeC(GetC(it_1345, "el", ref _ic1346[138]), "remove", ref _mc1347[66]);
}
}
SetC(it_1345, "el", SetC(it_1345, "o", V.Null, ref _ic1346[139]), ref _ic1346[140]);
return default;
}, 1, "despawn", false);
feed_798 = Fn((V _self1348, int _argc1349, V sc_1355, V z_1356, V _a1353, V _a1354, V[] _rest1350) => {
MC[] _mc1362 = _mc;
IC[] _ic1359 = _ic;
double lo_1357 = 0;
V hi_1358 = default;
if (_self1348.IsNullish) _self1348 = GlobalV;
lo_1357 = (ToNum(sc_1355) - (700D / ToNum(z_1356)));
hi_1358 = Add(sc_1355, ((V)((1300D / ToNum(z_1356)))));
while ((Lt(((V)(nextI_793)), GetLen(items_792)) && Lt(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1359[141]), hi_1358))) {
if (GtN(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1359[142]), lo_1357)) {
Call(spawn_796, V.Undef, GetIdx(items_792, nextI_793));
}
nextI_793++;
}
{
double i_1360 = 0;
i_1360 = (ToNum(GetLen(alive_794)) - 1D);
while (true) {
if (!((i_1360 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_794, i_1360), "s", ref _ic1359[143]), lo_1357)) {
Call(despawn_797, V.Undef, GetIdx(alive_794, i_1360));
InvokeC(alive_794, "splice", ref _mc1362[67], ((V)(i_1360)), ((V)(1D)));
}
i_1360--;
}
}
return default;
}, 2, "feed", false);
meter_811 = Fn((V _self1363, int _argc1364, V v_1370, V _a1367, V _a1368, V _a1369, V[] _rest1365) => {
MC[] _mc1375 = _mc;
IC[] _ic1379 = _ic;
double k_1371 = 0;
Tup tr_1372 = default;
V fl_1373 = default;
JsStrBuf sd_1374 = null;
if (_self1363.IsNullish) _self1363 = GlobalV;
k_1371 = Round(ToNum(v_1370));
if ((k_1371 == spK_810)) {
return default;
}
spK_810 = k_1371;
tr_1372 = CallT(tierOf_64, V.Undef, ((V)(k_1371)));
fl_1373 = Call(r2_20, V.Undef, ((V)((arcL_801 * ToNum(Call(cl_18, V.Undef, ((V)((k_1371 / 110D))), ((V)(0D)), ((V)(1D))))))));
InvokeC(spArc_803, "setAttribute", ref _mc1375[68], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(fl_1373).S(" 999").End())));
InvokeC(spArc_803, "setAttribute", ref _mc1375[69], ((V)("stroke")), ((V)(((k_1371 < 42D) ? "#3aa774" : ((k_1371 < 60D) ? "#2fa9c4" : ((k_1371 < 80D) ? "#f0a020" : ((k_1371 < 100D) ? "#f06a30" : "#e8407e")))))));
sd_1374 = JsStrBuf.Local("");
{
double q_1376 = 0;
q_1376 = 3D;
while (true) {
if (!(Lt(((V)((q_1376 + 3D))), fl_1373))) break;
sd_1374.V(Call(r2_20, V.Undef, ((V)(Min(3D, ((ToNum(fl_1373) - q_1376) - 3D)))))).S(" 2.4 ");
q_1376 = (q_1376 + 5.4);
}
}
InvokeC(spSt_804, "setAttribute", ref _mc1375[70], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V((((V)(sd_1374.Str)) is var _t1378 && Truthy(_t1378) ? _t1378 : ((V)("0 ")))).S("999").End())));
InvokeC(spSh_805, "setAttribute", ref _mc1375[71], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(Max(0D, ((ToNum(fl_1373) * 0.93) - 4D)))))).S(" 999").End())));
SetC(spTx_806, "textContent", ((V)(ToStrS(((V)(k_1371))))), ref _ic1379[144]);
if (!SEq(GetC(tierTx_809, "textContent", ref _ic1379[145]), tr_1372.Get(1))) {
SetC(tierTx_809, "textContent", tr_1372.Get(1), ref _ic1379[146]);
InvokeC(tierR_808, "setAttribute", ref _mc1375[72], ((V)("fill")), ((V)(((k_1371 < 42D) ? "#5fb8ff" : ((k_1371 < 60D) ? "#3c9fdc" : ((k_1371 < 80D) ? "#2ba7a6" : ((k_1371 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_817 = Fn((V _self1380, int _argc1381, V _a1383, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {
MC[] _mc1388 = _mc;
IC[] _ic1387 = _ic;
if (_self1380.IsNullish) _self1380 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1387[147]), "getItem", ref _mc1388[73], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1389) {
V e_1390 = default;
e_1390 = Caught(_ex1389);

}
if (Truthy(AU_816)) {
return default;
}
try {
V AC_1391 = default;
V c_1392 = default;
double n_1393 = 0;
V b_1394 = default;
V d_1395 = default;
V src_1396 = default;
V f_1397 = default;
V g_1398 = default;
AC_1391 = (GetC(GV("window", ref _ic1387[148]), "AudioContext", ref _ic1387[149]) is var _t1399 && Truthy(_t1399) ? _t1399 : GetC(GV("window", ref _ic1387[150]), "webkitAudioContext", ref _ic1387[151]));
c_1392 = New(AC_1391);
n_1393 = (ToNum(GetC(c_1392, "sampleRate", ref _ic1387[152])) * 2D);
b_1394 = InvokeC(c_1392, "createBuffer", ref _mc1388[74], ((V)(1D)), ((V)(n_1393)), GetC(c_1392, "sampleRate", ref _ic1387[153]));
d_1395 = InvokeC(b_1394, "getChannelData", ref _mc1388[75], ((V)(0D)));
{
double i_1400 = 0;
i_1400 = 0D;
while (true) {
if (!((i_1400 < n_1393))) break;
SetIdx(d_1395, i_1400, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1387[154]), "random", ref _mc1388[76])) * 2D) - 1D))));
i_1400++;
}
}
src_1396 = InvokeC(c_1392, "createBufferSource", ref _mc1388[77]);
SetC(src_1396, "buffer", b_1394, ref _ic1387[155]);
SetC(src_1396, "loop", (true ? V.True : V.False), ref _ic1387[156]);
f_1397 = InvokeC(c_1392, "createBiquadFilter", ref _mc1388[78]);
SetC(f_1397, "type", ((V)("bandpass")), ref _ic1387[157]);
SetC(GetC(f_1397, "Q", ref _ic1387[158]), "value", ((V)(0.9)), ref _ic1387[159]);
g_1398 = InvokeC(c_1392, "createGain", ref _mc1388[79]);
SetC(GetC(g_1398, "gain", ref _ic1387[160]), "value", ((V)(0D)), ref _ic1387[161]);
InvokeC(src_1396, "connect", ref _mc1388[80], f_1397);
InvokeC(f_1397, "connect", ref _mc1388[81], g_1398);
InvokeC(g_1398, "connect", ref _mc1388[82], GetC(c_1392, "destination", ref _ic1387[162]));
InvokeC(src_1396, "start", ref _mc1388[83]);
AU_816 = Lit(ref _sh[39], _ln[39], c_1392, f_1397, g_1398, src_1396);
} catch (System.Exception _ex1402) {
V e_1403 = default;
e_1403 = Caught(_ex1402);
AU_816 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_818 = Fn((V _self1404, int _argc1405, V v_1411, V on_1412, V _a1409, V _a1410, V[] _rest1406) => {
MC[] _mc1415 = _mc;
IC[] _ic1414 = _ic;
V t_1413 = default;
if (_self1404.IsNullish) _self1404 = GlobalV;
if (!(Truthy(AU_816))) {
return default;
}
t_1413 = GetC(GetC(AU_816, "c", ref _ic1414[163]), "currentTime", ref _ic1414[164]);
InvokeC(GetC(GetC(AU_816, "f", ref _ic1414[165]), "frequency", ref _ic1414[166]), "setTargetAtTime", ref _mc1415[84], ((V)((260D + (ToNum(v_1411) * 13D)))), t_1413, ((V)(0.12)));
InvokeC(GetC(GetC(AU_816, "g", ref _ic1414[167]), "gain", ref _ic1414[168]), "setTargetAtTime", ref _mc1415[85], (Truthy(on_1412) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1411) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1413, ((V)((Truthy(on_1412) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_819 = Fn((V _self1416, int _argc1417, V _a1419, V _a1420, V _a1421, V _a1422, V[] _rest1418) => {
MC[] _mc1425 = _mc;
IC[] _ic1424 = _ic;
V a_1423 = default;
if (_self1416.IsNullish) _self1416 = GlobalV;
if (!(Truthy(AU_816))) {
return default;
}
a_1423 = AU_816;
AU_816 = V.Null;
try {
InvokeC(GetC(GetC(a_1423, "g", ref _ic1424[171]), "gain", ref _ic1424[172]), "setTargetAtTime", ref _mc1425[86], ((V)(0D)), GetC(GetC(a_1423, "c", ref _ic1424[169]), "currentTime", ref _ic1424[170]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1424[177]), V.Undef, Fn((V _arrowThis1443, int _argc1437, V _a1439, V _a1440, V _a1441, V _a1442, V[] _rest1438) => {
MC[] _mc1445 = _mc;
IC[] _ic1444 = _ic;
try {
InvokeC(GetC(a_1423, "src", ref _ic1444[175]), "stop", ref _mc1445[89]);
InvokeC(GetC(a_1423, "c", ref _ic1444[176]), "close", ref _mc1445[90]);
} catch (System.Exception _ex1446) {
V e_1436 = default;
e_1436 = Caught(_ex1446);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1447) {
V e_1448 = default;
e_1448 = Caught(_ex1447);

}
return default;
}, 0, "windOff", false);
padOn_835 = Fn((V _self1449, int _argc1450, V on_1456, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
MC[] _mc1459 = _mc;
IC[] _ic1458 = _ic;
if (_self1449.IsNullish) _self1449 = GlobalV;
if (Truthy((on_1456 is var _t1457 && !Truthy(_t1457) ? _t1457 : (!(Truthy(pad_834)) ? V.True : V.False)))) {
pad_834 = InvokeC(ctx_736, "D", ref _mc1459[91], ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_736, "crl", ref _ic1458[178]), "parentNode", ref _ic1458[179]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1459[99], Fn((V _arrowThis1473, int _argc1460, V _a1462, V _a1463, V _a1464, V _a1465, V[] _rest1461) => {
MC[] _mc1475 = _mc;
IC[] _ic1476 = _ic;
V b_1474 = default;
V d_1468 = default;
V side_1470 = default;
V path_1472 = default;
{ V _t1466 = ListOf(_a1462);
{ V _t1467 = GetIdx(_t1466, 0D);
d_1468 = _t1467; }
{ V _t1469 = GetIdx(_t1466, 1D);
side_1470 = _t1469; }
{ V _t1471 = GetIdx(_t1466, 2D);
path_1472 = _t1471; }
}
b_1474 = InvokeC(ctx_736, "D", ref _mc1475[92], ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1470).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_834);
SetC(b_1474, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1472).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1476[180]);
InvokeC(b_1474, "addEventListener", ref _mc1475[95], ((V)("pointerdown")), Fn((V _arrowThis1484, int _argc1477, V e_1483, V _a1480, V _a1481, V _a1482, V[] _rest1478) => {
MC[] _mc1485 = _mc;
IC[] _ic1486 = _ic;
InvokeC(e_1483, "preventDefault", ref _mc1485[93]);
InvokeC(e_1483, "stopPropagation", ref _mc1485[94]);
if (!SEqS(GetC(st_832, "phase", ref _ic1486[181]), "ride")) {
return default;
}
Call(lane_836, V.Undef, d_1468);
SetC(GetC(b_1474, "style", ref _ic1486[182]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1486[183]);
Call(GV("setTimeout", ref _ic1486[188]), V.Undef, Fn((V _arrowThis1501, int _argc1495, V _a1497, V _a1498, V _a1499, V _a1500, V[] _rest1496) => {
IC[] _ic1502 = _ic;
SetC(GetC(b_1474, "style", ref _ic1502[186]), "transform", ((V)("")), ref _ic1502[187]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1475[98], Fn((V _arrowThis1510, int _argc1503, V ev_1509, V _a1506, V _a1507, V _a1508, V[] _rest1504) => {
MC[] _mc1520 = _mc;
return InvokeC(b_1474, "addEventListener", ref _mc1520[97], ev_1509, Fn((V _arrowThis1518, int _argc1511, V e_1517, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
MC[] _mc1519 = _mc;
return InvokeC(e_1517, "stopPropagation", ref _mc1519[96]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_834)) {
SetC(GetC(pad_834, "style", ref _ic1458[189]), "display", ((V)((Truthy(on_1456) ? "" : "none"))), ref _ic1458[190]);
}
return default;
}, 1, "padOn", false);
lane_836 = Fn((V _self1521, int _argc1522, V d_1528, V _a1525, V _a1526, V _a1527, V[] _rest1523) => {
IC[] _ic1530 = _ic;
V o_1529 = default;
if (_self1521.IsNullish) _self1521 = GlobalV;
o_1529 = GetC(st_832, "lane", ref _ic1530[191]);
SetC(st_832, "lane", Call(cl_18, V.Undef, Add(GetC(st_832, "lane", ref _ic1530[192]), d_1528), ((V)(0D)), ((V)(2D))), ref _ic1530[193]);
SetC(st_832, "tgt", GetK(LANES_39, GetC(st_832, "lane", ref _ic1530[194])), ref _ic1530[195]);
if ((!SEq(GetC(st_832, "lane", ref _ic1530[196]), o_1529) && SEqS(GetC(st_832, "phase", ref _ic1530[197]), "ride"))) {
Tup p_1531 = default;
p_1531 = CallT(scr_833, V.Undef, GetC(st_832, "s", ref _ic1530[198]), GetC(st_832, "l", ref _ic1530[199]), GetC(st_832, "h", ref _ic1530[200]));
Invoke(ctx_736, "burst", ((V)((ToNum(p_1531.Get(0)) - 14D))), Add(p_1531.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[42], _ln[42], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_837 = Fn((V _self1532, int _argc1533, V _a1535, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
MC[] _mc1539 = _mc;
IC[] _ic1540 = _ic;
if (_self1532.IsNullish) _self1532 = GlobalV;
Object_assign(st_832, Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_794, "forEach", ref _mc1539[100], despawn_797);
alive_794 = Arr();
items_792 = Call(gen_795, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1540[201]), "random", ref _mc1539[101])) * 9000D))))));
nextI_793 = 0D;
{
foreach (V _k1541 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1539[102])).V)) {
V i_1542 = default;
i_1542 = _k1541;
Call(dropChunk_789, V.Undef, i_1542);
}
}
Call(buildStatic_791, V.Undef);
InvokeC(me_820, "hide", ref _mc1539[103], (false ? V.True : V.False));
InvokeC(me_820, "play", ref _mc1539[104], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_840 = Fn((V _self1543, int _argc1544, V t_1550, V _a1547, V _a1548, V _a1549, V[] _rest1545) => {
MC[] _mc1565 = _mc;
IC[] _ic1555 = _ic;
V sk_1551 = default;
double ahead_1552 = 0;
V best_1553 = default;
double bs_1554 = 0;
if (_self1543.IsNullish) _self1543 = GlobalV;
if (((ToNum(t_1550) - ToNum(GetC(st_832, "botT", ref _ic1555[202]))) < (120D - (ToNum(GetC(st_832, "bot", ref _ic1555[203])) * 60D)))) {
return default;
}
SetC(st_832, "botT", t_1550, ref _ic1555[204]);
sk_1551 = GetC(st_832, "bot", ref _ic1555[205]);
ahead_1552 = (290D + (ToNum(sk_1551) * 370D));
best_1553 = GetC(st_832, "tgt", ref _ic1555[206]);
bs_1554 = (-1000000000D);
{
foreach (V _k1556 in new JsIter(LANES_39)) {
V c_1557 = default;
c_1557 = _k1556;
double sc_1558 = 0;
sc_1558 = ((-System.Math.Abs((ToNum(c_1557) - ToNum(GetC(st_832, "l", ref _ic1555[207]))))) * 0.6);
{
foreach (V _k1559 in new JsIter(alive_794)) {
V q_1560 = default;
q_1560 = _k1559;
double ds_1561 = 0;
V near_1562 = default;
double w_1563 = 0;
ds_1561 = (ToNum(GetC(q_1560, "s", ref _ic1555[208])) - ToNum(GetC(st_832, "s", ref _ic1555[209])));
if (Truthy(((((ds_1561 < (-10D)) || (ds_1561 > ahead_1552)) ? V.True : V.False) is var _t1564 && Truthy(_t1564) ? _t1564 : GetC(q_1560, "hit", ref _ic1555[210])))) {
continue;
}
near_1562 = (Lt(((V)(System.Math.Abs((ToNum(c_1557) - ToNum(GetC(q_1560, "l", ref _ic1555[211])))))), Add(Add(GetC(q_1560, "hw", ref _ic1555[212]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1563 = (1D - ((ds_1561 / ahead_1552) * 0.5));
if (Truthy(near_1562)) {
sc_1558 = (sc_1558 + ((SEqS(GetC(q_1560, "k", ref _ic1555[218]), "hard") ? (-10D) : (SEqS(GetC(q_1560, "k", ref _ic1555[217]), "soft") ? (-6D) : (SEqS(GetC(q_1560, "k", ref _ic1555[216]), "mud") ? (-7D) : (SEqS(GetC(q_1560, "k", ref _ic1555[215]), "gold") ? 9D : (SEqS(GetC(q_1560, "k", ref _ic1555[214]), "boost") ? 7D : (SEqS(GetC(q_1560, "k", ref _ic1555[213]), "ramp") ? 8D : 0D)))))) * w_1563));
}
}
}
if ((sc_1558 > bs_1554)) {
bs_1554 = sc_1558;
best_1553 = c_1557;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1555[219]), "random", ref _mc1565[105]), sk_1551)) {
SetC(st_832, "tgt", best_1553, ref _ic1555[220]);
SetC(st_832, "lane", InvokeC(LANES_39, "indexOf", ref _mc1565[106], best_1553), ref _ic1555[221]);
}
return default;
}, 1, "botSteer", false);
hits_841 = Fn((V _self1566, int _argc1567, V _a1569, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
MC[] _mc1587 = _mc;
IC[] _ic1575 = _ic;
V L_1573 = default;
double sP_1574 = 0;
if (_self1566.IsNullish) _self1566 = GlobalV;
L_1573 = GetK(LOOK_66, look_741);
sP_1574 = Min(ToNum((GetC(st_832, "ps", ref _ic1575[222]) is var _t1576 && Truthy(_t1576) ? _t1576 : GetC(st_832, "s", ref _ic1575[223]))), ToNum(GetC(st_832, "s", ref _ic1575[224])));
{
foreach (V _k1577 in new JsIter(alive_794)) {
V q_1578 = default;
q_1578 = _k1577;
V bo_1579 = default;
Tup p_1580 = default;
V hard_1581 = default;
double dv_1582 = 0;
V v0_1583 = default;
bo_1579 = ((SEqS(GetC(q_1578, "k", ref _ic1575[225]), "boost") || SEqS(GetC(q_1578, "k", ref _ic1575[226]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1578, "hit", ref _ic1575[227]) is var _t1584 && Truthy(_t1584) ? _t1584 : (LtN(GetC(q_1578, "s", ref _ic1575[228]), ((sP_1574 - ToNum(GetC(q_1578, "hs", ref _ic1575[229]))) - 10D)) ? V.True : V.False)) is var _t1585 && Truthy(_t1585) ? _t1585 : (Gt(GetC(q_1578, "s", ref _ic1575[230]), Add(Add(GetC(st_832, "s", ref _ic1575[231]), GetC(q_1578, "hs", ref _ic1575[232])), ((V)(10D)))) ? V.True : V.False)) is var _t1586 && Truthy(_t1586) ? _t1586 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1578, "l", ref _ic1575[233])) - ToNum(GetC(st_832, "l", ref _ic1575[234])))))), Add(Add(GetC(q_1578, "hw", ref _ic1575[235]), ((V)(RW_45))), ((V)((Truthy(bo_1579) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_832, "ha", ref _ic1575[236]), (Truthy(bo_1579) ? 12D : (ToNum(GetC(q_1578, "hh", ref _ic1575[237])) - 2D))) && !SEqS(GetC(q_1578, "k", ref _ic1575[238]), "ramp"))) {
continue;
}
p_1580 = CallT(scr_833, V.Undef, GetC(st_832, "s", ref _ic1575[239]), GetC(st_832, "l", ref _ic1575[240]), GetC(st_832, "h", ref _ic1575[241]));
if (SEqS(GetC(q_1578, "k", ref _ic1575[242]), "ramp")) {
if (LtN(GetC(st_832, "ha", ref _ic1575[243]), 8D)) {
SetC(q_1578, "hit", ((V)(1D)), ref _ic1575[244]);
SetC(st_832, "vh", ((V)(470D)), ref _ic1575[245]);
SetC(st_832, "ha", ((V)(Max(ToNum(GetC(st_832, "ha", ref _ic1575[246])), 1D))), ref _ic1575[247]);
InvokeC(SFX_21, "boing", ref _mc1587[107]);
InvokeC(ctx_736, "toast", ref _mc1587[108], ((V)("Hop!")), p_1580.Get(0), ((V)((ToNum(p_1580.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1578, "hit", ((V)(1D)), ref _ic1575[248]);
if ((SEqS(GetC(q_1578, "k", ref _ic1575[249]), "boost") || SEqS(GetC(q_1578, "k", ref _ic1575[250]), "gold"))) {
double dv_1588 = 0;
dv_1588 = (((SEqS(GetC(q_1578, "k", ref _ic1575[251]), "gold") ? 12D : 6D) * ToNum(GetC(L_1573, "boost", ref _ic1575[252]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_832, "v", ref _ic1575[253])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_832, "v", 0, ((V)(dv_1588)), ref _ic1575[254]);
SetC(st_832, "boostT", ((V)(1D)), ref _ic1575[255]);
SetC(st_832, "punch", ((V)(1D)), ref _ic1575[256]);
SetC(st_832, "nitro", ((V)(1D)), ref _ic1575[257]);
SetC(st_832, "nk", ((V)((SEqS(GetC(q_1578, "k", ref _ic1575[258]), "gold") ? 1D : 0.65))), ref _ic1575[259]);
SetC(st_832, "shake", ((V)(Max(ToNum(GetC(st_832, "shake", ref _ic1575[260])), (SEqS(GetC(q_1578, "k", ref _ic1575[261]), "gold") ? 4D : 2.5)))), ref _ic1575[262]);
IncM(st_832, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1587[109]);
if (SEqS(GetC(q_1578, "k", ref _ic1575[263]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1587[110]);
}
InvokeC(ctx_736, "toast", ref _mc1587[111], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1578, "k", ref _ic1575[264]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1588)).End())), Add(p_1580.Get(0), ((V)(20D))), ((V)((ToNum(p_1580.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1578, "k", ref _ic1575[265]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_736, "burst", p_1580.Get(0), ((V)((ToNum(p_1580.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1578, "k", ref _ic1575[266]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1578, "el", ref _ic1575[267]))) {
SetC(GetC(GetC(q_1578, "el", ref _ic1575[268]), "style", ref _ic1575[269]), "opacity", ((V)(0.45)), ref _ic1575[270]);
}
continue;
}
if (SEqS(GetC(q_1578, "k", ref _ic1575[271]), "mud")) {
SetC(st_832, "mud", ((V)(0.55)), ref _ic1575[272]);
IncM(st_832, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1587[112]);
InvokeC(ctx_736, "toast", ref _mc1587[113], ((V)("Mud!")), Add(p_1580.Get(0), ((V)(20D))), ((V)((ToNum(p_1580.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_736, "burst", p_1580.Get(0), ((V)((ToNum(p_1580.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[45], _ln[45], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1581 = (SEqS(GetC(q_1578, "k", ref _ic1575[273]), "hard") ? V.True : V.False);
dv_1582 = ((Truthy(hard_1581) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_832, "v", ref _ic1575[274])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_832, "v", ref _ic1575[275])) - VB_38))))) * ToNum(GetC(L_1573, "hit", ref _ic1575[276])));
v0_1583 = GetC(st_832, "v", ref _ic1575[277]);
SetC(st_832, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_832, "v", ref _ic1575[278])) - dv_1582)))), ref _ic1575[279]);
SetC(st_832, "stun", ((V)((Truthy(hard_1581) ? 0.6 : 0.35))), ref _ic1575[280]);
IncM(st_832, "bonks", 1D, false);
SetC(st_832, "shake", ((V)((Truthy(hard_1581) ? 7D : 3.5))), ref _ic1575[281]);
SetC(st_832, "lv", Add((GetC(st_832, "lv", ref _ic1575[282]) is var _t1589 && Truthy(_t1589) ? _t1589 : ((V)(0D))), ((V)((Gt(GetC(st_832, "l", ref _ic1575[283]), GetC(q_1578, "l", ref _ic1575[284])) ? 2.4 : (-2.4))))), ref _ic1575[285]);
if (Truthy(hard_1581)) {
InvokeC(SFX_21, "thud", ref _mc1587[114]);
InvokeC(me_820, "play", ref _mc1587[115], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1575[288]), V.Undef, Fn((V _arrowThis1606, int _argc1600, V _a1602, V _a1603, V _a1604, V _a1605, V[] _rest1601) => {
MC[] _mc1608 = _mc;
IC[] _ic1607 = _ic;
return ((SEqS(GetC(st_832, "phase", ref _ic1607[287]), "ride") ? V.True : V.False) is var _t1609 && !Truthy(_t1609) ? _t1609 : InvokeC(me_820, "play", ref _mc1608[117], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1587[118]);
}
InvokeC(ctx_736, "toast", ref _mc1587[119], ((V)(string.Concat((Truthy(hard_1581) ? "Bonk!" : "Oof!"), (((ToNum(v0_1583) - ToNum(GetC(st_832, "v", ref _ic1575[290]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1583) - ToNum(GetC(st_832, "v", ref _ic1575[289]))))).End() : "")))), Add(p_1580.Get(0), ((V)(20D))), ((V)((ToNum(p_1580.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_736, "burst", p_1580.Get(0), ((V)((ToNum(p_1580.Get(1)) - 30D))), ((V)((Truthy(hard_1581) ? "star" : "dust"))), ((V)((Truthy(hard_1581) ? 8D : 9D))), Lit(ref _sh[46], _ln[46], ((V)(110D)), (SEqS(GetC(q_1578, "t", ref _ic1575[293]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1578, "t", ref _ic1575[292]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1578, "t", ref _ic1575[291]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1578, "el", ref _ic1575[294]) is var _t1610 && !Truthy(_t1610) ? _t1610 : (!SEqS(GetC(q_1578, "t", ref _ic1575[295]), "rock") ? V.True : V.False)) is var _t1611 && !Truthy(_t1611) ? _t1611 : (!SEqS(GetC(q_1578, "t", ref _ic1575[296]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1578, "el", ref _ic1575[297]), "classList", ref _ic1575[298]), "add", ref _mc1587[120], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_842 = Fn((V _self1612, int _argc1613, V _a1615, V _a1616, V _a1617, V _a1618, V[] _rest1614) => {
MC[] _mc1623 = _mc;
IC[] _ic1622 = _ic;
double vs_1619 = 0;
Tup p_1620 = default;
Tup tr_1621 = default;
if (_self1612.IsNullish) _self1612 = GlobalV;
SetC(st_832, "phase", ((V)("fly")), ref _ic1622[299]);
SetC(st_832, "lipV", GetC(st_832, "v", ref _ic1622[300]), ref _ic1622[301]);
SetC(st_832, "tf", tNow_826, ref _ic1622[302]);
vs_1619 = (ToNum(GetC(st_832, "v", ref _ic1622[303])) * KV_40);
SetC(st_832, "vs", ((V)((vs_1619 * 0.45))), ref _ic1622[304]);
SetC(st_832, "vh", ((V)((360D + (0.35 * vs_1619)))), ref _ic1622[305]);
SetC(st_832, "h", Call(HS_62, V.Undef, ((V)(LEN_47))), ref _ic1622[306]);
InvokeC(SFX_21, "boing", ref _mc1623[121]);
InvokeC(SFX_21, "whoosh", ref _mc1623[122]);
p_1620 = CallT(scr_833, V.Undef, GetC(st_832, "s", ref _ic1622[307]), GetC(st_832, "l", ref _ic1622[308]), GetC(st_832, "h", ref _ic1622[309]));
Invoke(ctx_736, "burst", p_1620.Get(0), p_1620.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[47], _ln[47], ((V)(170D))));
tr_1621 = CallT(tierOf_64, V.Undef, GetC(st_832, "v", ref _ic1622[310]));
Invoke(ctx_736, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_832, "v", ref _ic1622[311])))).S(" km/h!").End())), ((V)((ToNum(W_739) / 2D))), ((V)(96D)), tr_1621.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_832, "v", ref _ic1622[312]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1622[315]), V.Undef, Fn((V _arrowThis1640, int _argc1634, V _a1636, V _a1637, V _a1638, V _a1639, V[] _rest1635) => {
MC[] _mc1642 = _mc;
IC[] _ic1641 = _ic;
return ((SEqS(GetC(st_832, "phase", ref _ic1641[314]), "fly") ? V.True : V.False) is var _t1643 && !Truthy(_t1643) ? _t1643 : InvokeC(ctx_736, "toast", ref _mc1642[124], ((V)("Wheee!")), ((V)((ToNum(W_739) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_827 = InvokeC(InvokeC(ctx_736, "opponent", ref _mc1623[127], ((V)(4D))), "map", ref _mc1623[128], Fn((V _arrowThis1652, int _argc1644, V key_1650, V i_1651, V _a1648, V _a1649, V[] _rest1645) => {
MC[] _mc1654 = _mc;
V c_1653 = default;
c_1653 = InvokeC(ctx_736, "creature", ref _mc1654[125], key_1650, Lit(ref _sh[48], _ln[48], ((V)((SEqN(i_1651, 1D) ? (-20D) : (SEqN(i_1651, 2D) ? 20D : 0D))))));
InvokeC(c_1653, "hide", ref _mc1654[126], (true ? V.True : V.False));
return Lit(ref _sh[49], _ln[49], c_1653, key_1650);
return default;
}, 2, "", true));
Call(windSet_818, V.Undef, GetC(st_832, "v", ref _ic1622[316]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_843 = Fn((V _self1655, int _argc1656, V _a1658, V _a1659, V _a1660, V _a1661, V[] _rest1657) => {
MC[] _mc1665 = _mc;
IC[] _ic1664 = _ic;
V t0_1662 = default;
V fade_1663 = default;
if (_self1655.IsNullish) _self1655 = GlobalV;
SetC(st_832, "tr", ((V)(1D)), ref _ic1664[317]);
t0_1662 = InvokeC(GV("performance", ref _ic1664[318]), "now", ref _mc1665[129]);
InvokeC(SFX_21, "whoosh", ref _mc1665[130]);
fade_1663 = Fn((V _arrowThis1672, int _argc1666, V _a1668, V _a1669, V _a1670, V _a1671, V[] _rest1667) => {
MC[] _mc1677 = _mc;
IC[] _ic1676 = _ic;
double u_1673 = 0;
V t1_1674 = default;
V @out_1675 = default;
u_1673 = ((ToNum(InvokeC(GV("performance", ref _ic1676[319]), "now", ref _mc1677[131])) - ToNum(t0_1662)) / 160D);
InvokeC(flash_815, "setAttribute", ref _mc1677[132], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1673)))));
if ((u_1673 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1676[320]), V.Undef, fade_1663);
}
InvokeC(Arr(slideBg_742, wL_743, skyR_747, wB_748, wF_757, speedL_765, hud_766), "forEach", ref _mc1677[133], Fn((V _arrowThis1685, int _argc1678, V e_1684, V _a1681, V _a1682, V _a1683, V[] _rest1679) => {
IC[] _ic1686 = _ic;
return SetC(GetC(e_1684, "style", ref _ic1686[321]), "display", ((V)("none")), ref _ic1686[322]);
}, 1, "", true));
SetC(stands_768, "length", ((V)(0D)), ref _ic1676[323]);
SetC(GetC(scB_756, "style", ref _ic1676[324]), "display", ((V)("")), ref _ic1676[325]);
SetC(GetC(scF_764, "style", ref _ic1676[326]), "display", ((V)("")), ref _ic1676[327]);
Call(windOff_819, V.Undef);
if ((Round(ToNum(GetC(st_832, "lipV", ref _ic1676[328]))) >= 90D)) {
dive_829 = Call(diveScene_848, V.Undef);
SetC(st_832, "phase", ((V)("dive")), ref _ic1676[329]);
} else {
pool_828 = Call(poolScene_849, V.Undef);
SetC(st_832, "phase", ((V)("pool")), ref _ic1676[330]);
}
t1_1674 = InvokeC(GV("performance", ref _ic1676[331]), "now", ref _mc1677[134]);
@out_1675 = Fn((V _arrowThis1693, int _argc1687, V _a1689, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
MC[] _mc1696 = _mc;
IC[] _ic1695 = _ic;
double v_1694 = 0;
v_1694 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1695[332]), "now", ref _mc1696[135])) - ToNum(t1_1674)) / 320D));
InvokeC(flash_815, "setAttribute", ref _mc1696[136], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1694)))));
if ((v_1694 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1695[333]), V.Undef, @out_1675);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1676[334]), V.Undef, @out_1675);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1664[335]), V.Undef, fade_1663);
return default;
}, 0, "transition", false);
beep_847 = Fn((V _self1697, int _argc1698, V f0_1704, V f1_1705, V dur_1706, V vol_1707, V[] _rest1699) => {
MC[] _mc1718 = _mc;
IC[] _ic1716 = _ic;
V a_1711 = default;
V t_1712 = default;
V o_1713 = default;
V g_1714 = default;
V type_1708 = default;
V delay_1709 = default;
V nm_1710 = default;
if (_self1697.IsNullish) _self1697 = GlobalV;
type_1708 = (_argc1698 > 4 ? _rest1699[0] : V.Undef);
delay_1709 = (_argc1698 > 5 ? _rest1699[1] : V.Undef);
nm_1710 = (_argc1698 > 6 ? _rest1699[2] : V.Undef);
if (Truthy(NOAC_845)) {
if (Truthy((nm_1710 is var _t1715 && !Truthy(_t1715) ? _t1715 : GetK(SFX_21, nm_1710)))) {
InvokeK(SFX_21, nm_1710);
}
return default;
}
a_1711 = Call(snd_846, V.Undef);
if (!(Truthy(a_1711))) {
return default;
}
t_1712 = Add(GetC(a_1711, "currentTime", ref _ic1716[336]), (delay_1709 is var _t1717 && Truthy(_t1717) ? _t1717 : ((V)(0D))));
o_1713 = InvokeC(a_1711, "createOscillator", ref _mc1718[137]);
g_1714 = InvokeC(a_1711, "createGain", ref _mc1718[138]);
SetC(o_1713, "type", (type_1708 is var _t1719 && Truthy(_t1719) ? _t1719 : ((V)("sine"))), ref _ic1716[337]);
InvokeC(GetC(o_1713, "frequency", ref _ic1716[338]), "setValueAtTime", ref _mc1718[139], f0_1704, t_1712);
InvokeC(GetC(o_1713, "frequency", ref _ic1716[339]), "exponentialRampToValueAtTime", ref _mc1718[140], f1_1705, Add(t_1712, dur_1706));
InvokeC(GetC(g_1714, "gain", ref _ic1716[340]), "setValueAtTime", ref _mc1718[141], ((V)(0.0001)), t_1712);
InvokeC(GetC(g_1714, "gain", ref _ic1716[341]), "exponentialRampToValueAtTime", ref _mc1718[142], vol_1707, Add(t_1712, ((V)(Min(0.06, (ToNum(dur_1706) / 4D))))));
InvokeC(GetC(g_1714, "gain", ref _ic1716[342]), "setValueAtTime", ref _mc1718[143], vol_1707, Add(t_1712, ((V)((ToNum(dur_1706) * 0.8)))));
InvokeC(GetC(g_1714, "gain", ref _ic1716[343]), "exponentialRampToValueAtTime", ref _mc1718[144], ((V)(0.0001)), Add(t_1712, dur_1706));
InvokeC(o_1713, "connect", ref _mc1718[145], g_1714);
InvokeC(g_1714, "connect", ref _mc1718[146], GetC(a_1711, "destination", ref _ic1716[344]));
InvokeC(o_1713, "start", ref _mc1718[147], t_1712);
InvokeC(o_1713, "stop", ref _mc1718[148], Add(Add(t_1712, dur_1706), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_848 = Fn((V _self1720, int _argc1721, V _a1723, V _a1724, V _a1725, V _a1726, V[] _rest1722) => {
MC[] _mc1767 = _mc;
IC[] _ic1738 = _ic;
V T0_1727 = default;
double DUR_1728 = 0;
V R_1729 = default;
V gB_1730 = default;
V gF_1731 = default;
V done_1732 = default;
V cloud_1733 = default;
V layer_1734 = default;
V far_1735 = default;
V mid_1736 = default;
V near_1737 = default;
if (_self1720.IsNullish) _self1720 = GlobalV;
T0_1727 = tNow_826;
DUR_1728 = 1500D;
R_1729 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1730 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_756);
gF_1731 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
done_1732 = (false ? V.True : V.False);
SetC(GetC(scB_756, "style", ref _ic1738[345]), "display", ((V)("")), ref _ic1738[346]);
SetC(GetC(scF_764, "style", ref _ic1738[347]), "display", ((V)("")), ref _ic1738[348]);
SetC(gB_1730, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").V(Add(H_740, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1738[349]);
cloud_1733 = Fn((V _arrowThis1747, int _argc1739, V s_1745, V o_1746, V _a1743, V _a1744, V[] _rest1740) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, s_1745)).S(")\" fill=\"#ffffff\" opacity=\"").V(o_1746).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 2, "", true);
layer_1734 = Fn((V _arrowThis1760, int _argc1748, V n_1754, V par_1755, V s0_1756, V s1_1757, V[] _rest1749) => {
MC[] _mc1766 = _mc;
IC[] _ic1765 = _ic;
V L_1761 = default;
V o_1758 = default;
V spd_1759 = default;
o_1758 = (_argc1748 > 4 ? _rest1749[0] : V.Undef);
spd_1759 = (_argc1748 > 5 ? _rest1749[1] : V.Undef);
L_1761 = Arr();
{
double j_1762 = 0;
j_1762 = 0D;
while (true) {
if (!(Lt(((V)(j_1762)), n_1754))) break;
V e_1764 = default;
e_1764 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, par_1755);
SetC(e_1764, "innerHTML", Call(cloud_1733, V.Undef, Add(s0_1756, ((V)((ToNum(Call(R_1729, V.Undef)) * (ToNum(s1_1757) - ToNum(s0_1756)))))), o_1758), ref _ic1765[350]);
PushC(L_1761, ref _mc1766[149], Lit(ref _sh[50], _ln[50], e_1764, ((V)(((ToNum(Add(((V)(j_1762)), Call(R_1729, V.Undef))) / ToNum(n_1754)) * ToNum(W_739)))), ((V)(((ToNum(Call(R_1729, V.Undef)) * ToNum(Add(H_740, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1759) * (0.8 + (ToNum(Call(R_1729, V.Undef)) * 0.4)))))));
j_1762++;
}
}
return L_1761;
return default;
}, 6, "", true);
far_1735 = Call(layer_1734, V.Undef, ((V)(9D)), gB_1730, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1736 = Call(layer_1734, V.Undef, ((V)(5D)), gB_1730, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1737 = Call(layer_1734, V.Undef, ((V)(3D)), gF_1731, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_820, "hide", ref _mc1767[150], (false ? V.True : V.False));
InvokeC(me_820, "yaw", ref _mc1767[151], ((V)(0D)));
InvokeC(me_820, "depth", ref _mc1767[152], ((V)(0D)));
InvokeC(me_820, "play", ref _mc1767[153], ((V)("idle")));
InvokeC(ctx_736, "timer", ref _mc1767[154], ((V)("")));
Call(beep_847, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1768, int _argc1769, V dt_1775, V t_1776, V _a1773, V _a1774, V[] _rest1770) => {
MC[] _mc1800 = _mc;
IC[] _ic1801 = _ic;
double u_1777 = 0;
double q_1778 = 0;
double acc_1779 = 0;
V y_1780 = default;
if (_self1768.IsNullish) _self1768 = GlobalV;
u_1777 = ((ToNum(t_1776) - ToNum(T0_1727)) / DUR_1728);
q_1778 = ((ToNum(t_1776) - ToNum(T0_1727)) / 1000D);
acc_1779 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1777 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1735, mid_1736, near_1737), "forEach", ref _mc1800[157], Fn((V _arrowThis1788, int _argc1781, V L_1787, V _a1784, V _a1785, V _a1786, V[] _rest1782) => {
MC[] _mc1799 = _mc;
return InvokeC(L_1787, "forEach", ref _mc1799[156], Fn((V _arrowThis1796, int _argc1789, V c_1795, V _a1792, V _a1793, V _a1794, V[] _rest1790) => {
MC[] _mc1798 = _mc;
IC[] _ic1797 = _ic;
OpSetC(c_1795, "y", 1, ((V)(((ToNum(GetC(c_1795, "spd", ref _ic1797[351])) * acc_1779) * ToNum(dt_1775)))), ref _ic1797[352]);
if (LtN(GetC(c_1795, "y", ref _ic1797[353]), (-220D))) {
SetC(c_1795, "y", Add(Add(H_740, ((V)(160D))), ((V)((ToNum(Call(R_1729, V.Undef)) * 120D)))), ref _ic1797[354]);
SetC(c_1795, "x", ((V)((ToNum(Call(R_1729, V.Undef)) * ToNum(W_739)))), ref _ic1797[355]);
}
InvokeC(GetC(c_1795, "e", ref _ic1797[358]), "setAttribute", ref _mc1798[155], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1795, "x", ref _ic1797[356]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1795, "y", ref _ic1797[357]))).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1780 = ((u_1777 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_740) * 0.56))), ((V)((1D - Pow((1D - (u_1777 / 0.18)), 2D))))) : ((V)(((u_1777 > 0.8) ? ((ToNum(H_740) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1777 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_740) * 0.6) + 170D))) : ((ToNum(H_740) * 0.56) + (6D * FdLibm.Sin((q_1778 * 9D))))))));
InvokeC(me_820, "set", ref _mc1800[160], ((V)((((ToNum(W_739) / 2D) + (10D * FdLibm.Sin((q_1778 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1801[359]), "random", ref _mc1800[158])) - 0.5) * 3D)))), Add(y_1780, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1801[360]), "random", ref _mc1800[159])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_820, "rot", ref _mc1800[161], ((V)((5D * FdLibm.Sin((q_1778 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_820, "pose", ref _mc1800[162], NewObj(9).Spread(Call(HUP_831, V.Undef, ((V)(q_1778)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1778 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1778 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1778 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1778 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1777 >= 1D) && !(Truthy(done_1732)))) {
V t0_1802 = default;
V fade_1803 = default;
done_1732 = (true ? V.True : V.False);
t0_1802 = InvokeC(GV("performance", ref _ic1801[361]), "now", ref _mc1800[163]);
fade_1803 = Fn((V _arrowThis1810, int _argc1804, V _a1806, V _a1807, V _a1808, V _a1809, V[] _rest1805) => {
MC[] _mc1815 = _mc;
IC[] _ic1814 = _ic;
double w_1811 = 0;
V t1_1812 = default;
V @out_1813 = default;
w_1811 = ((ToNum(InvokeC(GV("performance", ref _ic1814[362]), "now", ref _mc1815[164])) - ToNum(t0_1802)) / 110D);
InvokeC(flash_815, "setAttribute", ref _mc1815[165], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1811)))));
if ((w_1811 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1814[363]), V.Undef, fade_1803);
}
InvokeC(gB_1730, "remove", ref _mc1815[166]);
InvokeC(gF_1731, "remove", ref _mc1815[167]);
InvokeC(me_820, "rot", ref _mc1815[168], ((V)(0D)));
dive_829 = V.Null;
pool_828 = Call(poolScene_849, V.Undef);
SetC(st_832, "phase", ((V)("pool")), ref _ic1814[364]);
t1_1812 = InvokeC(GV("performance", ref _ic1814[365]), "now", ref _mc1815[169]);
@out_1813 = Fn((V _arrowThis1822, int _argc1816, V _a1818, V _a1819, V _a1820, V _a1821, V[] _rest1817) => {
MC[] _mc1825 = _mc;
IC[] _ic1824 = _ic;
double v_1823 = 0;
v_1823 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1824[366]), "now", ref _mc1825[170])) - ToNum(t1_1812)) / 280D));
InvokeC(flash_815, "setAttribute", ref _mc1825[171], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1823)))));
if ((v_1823 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1824[367]), V.Undef, @out_1813);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1814[368]), V.Undef, @out_1813);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1801[369]), V.Undef, fade_1803);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_849 = Fn((V _self1826, int _argc1827, V _a1829, V _a1830, V _a1831, V _a1832, V[] _rest1828) => {
MC[] _mc2867 = _mc;
IC[] _ic2840 = _ic;
V k_1833 = default;
V v_1834 = default;
Tup tr_1835 = default;
double pts_1836 = 0;
double PX_1837 = 0;
double PY_1838 = 0;
double RX_1839 = 0;
double RY_1840 = 0;
double TB_1841 = 0;
double IR_1842 = 0;
double WY_1843 = 0;
double LX_1844 = 0;
V ell_1845 = default;
JsStrBuf b_1846 = null;
V R_1847 = default;
V water_1848 = default;
V duck_1849 = default;
V ballS_1850 = default;
V duckG_1851 = default;
V ballG_1852 = default;
V waterW_1853 = default;
V flood_1854 = default;
double YW_1855 = 0;
V splG_1856 = default;
V wc_1857 = default;
V waterF_1858 = default;
V ringG_1859 = default;
V rings_1860 = default;
V front_1861 = default;
V spillG_1862 = default;
JsStrBuf f_1863 = null;
V spots_1864 = default;
double vr_1865 = 0;
double LV_1866 = 0;
V BIG_1867 = default;
double PLAY_1868 = 0;
V T0p_1869 = default;
V noticeAt_1870 = default;
V fallAt_1871 = default;
V hitAt_1872 = default;
double FX0_1873 = 0;
V meXA_1874 = default;
V UPL_1875 = default;
V fx_1876 = default;
V pre_1877 = default;
V BIGs_1878 = default;
V hit_1879 = default;
V WO_1880 = default;
V WB_1881 = default;
V WL_1882 = default;
double km_1883 = 0;
double HSTOP_1884 = 0;
double H1_1885 = 0;
double R1_1886 = 0;
double H2_1887 = 0;
double WC_1888 = 0;
double CV_1889 = 0;
V LENS_1890 = default;
double T2_1891 = 0;
double HOLD_1892 = 0;
double T3_1893 = 0;
double POP_1894 = 0;
V Rq_1895 = default;
V ringL_1896 = default;
V backG_1897 = default;
V colG_1898 = default;
V frontG_1899 = default;
V dropG_1900 = default;
V foam_1901 = default;
V foamPatch_1902 = default;
V srings_1903 = default;
V minis_1904 = default;
V splats_1905 = default;
V drops_1906 = default;
V spawn_1907 = default;
V inPool_1908 = default;
V su_1909 = default;
V land_1910 = default;
V crowns_1911 = default;
V crownUpd_1912 = default;
V colE_1913 = default;
V colC_1914 = default;
V colH_1915 = default;
double headOut_1916 = 0;
V colD_1917 = default;
V colUpd_1918 = default;
V bow_1919 = default;
V splashUpd_1920 = default;
double U0_1921 = 0;
double F0_1922 = 0;
double F1_1923 = 0;
double CR0_1924 = 0;
double CR1_1925 = 0;
double CBR_1926 = 0;
double CH_1927 = 0;
double CD_1928 = 0;
double CTOP_1929 = 0;
V cvId_1930 = default;
V cvG_1931 = default;
V lensG_1932 = default;
V cvClip_1933 = default;
V cvBody_1934 = default;
V cvIn_1935 = default;
V cvLight_1936 = default;
V cvFoam_1937 = default;
V cvEdge_1938 = default;
V cvRim_1939 = default;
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
V cvB_1954 = default;
V cvUpd_1955 = default;
V plumeP_1956 = default;
V fallP_1957 = default;
V shakeOff_1958 = default;
V laugh_1959 = default;
V shakeG_1960 = default;
double DROP_1961 = 0;
V lvlY_1962 = default;
V preScene_1963 = default;
V bigScene_1964 = default;
V boom_1965 = default;
if (_self1826.IsNullish) _self1826 = GlobalV;
crownUpd_1912 = Fn((V _self1966, int _argc1967, V c_1973, V w_1974, V _a1971, V _a1972, V[] _rest1968) => {
MC[] _mc1985 = _mc;
IC[] _ic1984 = _ic;
double up_1975 = 0;
V fall_1976 = default;
double hk_1977 = 0;
double rr_1978 = 0;
double ry_1979 = 0;
double tr_1980 = 0;
V P_1981 = default;
V half_1982 = default;
Tup fr_1983 = default;
if (_self1966.IsNullish) _self1966 = GlobalV;
if ((!(Truthy(GetC(c_1973, "on", ref _ic1984[370]))) || LtN(w_1974, 0D))) {
InvokeC(GetC(c_1973, "b", ref _ic1984[371]), "setAttribute", ref _mc1985[172], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1973, "f", ref _ic1984[372]), "setAttribute", ref _mc1985[173], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1973, "hl", ref _ic1984[373]), "setAttribute", ref _mc1985[174], ((V)("d")), ((V)("")));
return default;
}
up_1975 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1974) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1976 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1974) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1977 = (up_1975 * (1D - (ToNum(fall_1976) * ToNum(fall_1976))));
rr_1978 = (ToNum(GetC(c_1973, "R", ref _ic1984[374])) * ((0.45 + (0.55 * up_1975)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1974) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1979 = (rr_1978 * 0.24);
tr_1980 = (2.5 + (3D * km_1883));
P_1981 = FnTup((V _arrowThis1994, int _argc1986, V a_1992, V h_1993, V _a1990, V _a1991, V[] _rest1987) => {
IC[] _ic1998 = _ic;
double x_1995 = 0;
double y_1996 = 0;
double f_1997 = 0;
x_1995 = (FdLibm.Cos(ToNum(a_1992)) * rr_1978);
y_1996 = (FdLibm.Sin(ToNum(a_1992)) * ry_1979);
f_1997 = (1D + ((0.2 * ToNum(h_1993)) / Max(1D, ToNum(GetC(c_1973, "H", ref _ic1998[375])))));
return new Tup(((V)((LX_1844 + (x_1995 * f_1997)))), ((V)(((WY_1843 + (y_1996 * f_1997)) - ToNum(h_1993)))));
return default;
}, 2, "", true);
if ((GeN(w_1974, 0.42) && !(Truthy(GetC(c_1973, "out", ref _ic1984[376]))))) {
SetC(c_1973, "out", ((V)(1D)), ref _ic1984[377]);
{
double i_1999 = 0;
i_1999 = 0D;
while (true) {
if (!((i_1999 < (2D * ToNum(GetC(c_1973, "n", ref _ic1984[378])))))) break;
double a_2001 = 0;
Tup p_2002 = default;
a_2001 = ((i_1999 / (2D * ToNum(GetC(c_1973, "n", ref _ic1984[379])))) * ToNum(TAU_22));
p_2002 = CallT(P_1981, V.Undef, ((V)(a_2001)), ((V)((ToNum(GetC(c_1973, "H", ref _ic1984[380])) * 0.9))));
Call(spawn_1907, V.Undef, p_2002.Get(0), p_2002.Get(1), ((V)(((FdLibm.Cos(a_2001) * (50D + (140D * km_1883))) * (0.6 + (ToNum(Call(Rq_1895, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1883))) * (0.5 + (ToNum(Call(Rq_1895, V.Undef)) * 0.6))))), ((V)((tr_1980 * 1.1))), ((V)(((WY_1843 + ((FdLibm.Sin(a_2001) * ry_1979) * 1.4)) + 6D))));
i_1999 = (i_1999 + 2D);
}
}
}
if ((hk_1977 < 0.02)) {
InvokeC(GetC(c_1973, "b", ref _ic1984[381]), "setAttribute", ref _mc1985[175], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1973, "f", ref _ic1984[382]), "setAttribute", ref _mc1985[176], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1973, "hl", ref _ic1984[383]), "setAttribute", ref _mc1985[177], ((V)("d")), ((V)("")));
return default;
}
half_1982 = FnTup((V _arrowThis2012, int _argc2003, V a0_2009, V a1_2010, V tips_2011, V _a2008, V[] _rest2004) => {
MC[] _mc2025 = _mc;
IC[] _ic2018 = _ic;
V N_2013 = default;
V @base_2014 = default;
V top_2015 = default;
JsStrBuf tipd_2016 = null;
JsStrBuf d_2017 = null;
N_2013 = GetC(c_1973, "n", ref _ic2018[384]);
@base_2014 = Arr();
top_2015 = Arr();
tipd_2016 = JsStrBuf.Local("");
{
double i_2019 = 0;
i_2019 = 0D;
while (true) {
if (!(Le(((V)(i_2019)), N_2013))) break;
V a_2021 = default;
V spike_2022 = default;
double h_2023 = 0;
V p_2024 = default;
a_2021 = Add(a0_2009, ((V)((((ToNum(a1_2010) - ToNum(a0_2009)) * i_2019) / ToNum(N_2013)))));
spike_2022 = (((i_2019 % 2D) == 0D) ? V.True : V.False);
h_2023 = ((ToNum(GetC(c_1973, "H", ref _ic2018[385])) * hk_1977) * (Truthy(spike_2022) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2019 * 2.7))), GetC(c_1973, "R", ref _ic2018[386]))))))) : 0.5));
PushC(@base_2014, ref _mc2025[178], Call(P_1981, V.Undef, a_2021, ((V)(0D))));
p_2024 = Call(P_1981, V.Undef, a_2021, ((V)(h_2023)));
PushC(top_2015, ref _mc2025[179], p_2024);
if (Truthy((spike_2022 is var _t2026 && !Truthy(_t2026) ? _t2026 : tips_2011))) {
tipd_2016.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2024, 0), ((V)(tr_1980))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2024, 1)) - (tr_1980 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1980)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1980)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1980))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1980)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1980)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1980))))).S(" 0");
}
i_2019++;
}
}
d_2017 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2014, "map", ref _mc2025[180], Fn((V _arrowThis2034, int _argc2027, V p_2033, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2033, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2033, 1))).End()));
}, 1, "", true)), "join", ref _mc2025[181], ((V)("L")))).End());
{
V i_2035 = default;
i_2035 = N_2013;
while (true) {
if (!(GeN(i_2035, 0D))) break;
V p_2037 = default;
p_2037 = GetK(top_2015, i_2035);
if (SEq(i_2035, N_2013)) {
d_2017.S("L").V(Call(r2_20, V.Undef, GetI(p_2037, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2037, 1)));
} else {
V q_2038 = default;
q_2038 = GetK(top_2015, Add(i_2035, ((V)(1D))));
d_2017.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2037, 0), GetI(q_2038, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2037, 1)), ToNum(GetI(q_2038, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2037, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2037, 1)));
}
PostInc(ref i_2035, -1D);
}
}
return new Tup(((V)(string.Concat(d_2017.Str, "Z", tipd_2016.Str))), top_2015);
return default;
}, 3, "", true);
InvokeC(GetC(c_1973, "b", ref _ic1984[387]), "setAttribute", ref _mc1985[182], ((V)("d")), CallT(half_1982, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1977 > 0.5) ? V.True : V.False)).Get(0));
fr_1983 = CallT(half_1982, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1977 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1973, "f", ref _ic1984[388]), "setAttribute", ref _mc1985[183], ((V)("d")), fr_1983.Get(0));
InvokeC(GetC(c_1973, "hl", ref _ic1984[390]), "setAttribute", ref _mc1985[187], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1983.Get(1), "slice", ref _mc1985[184], ((V)(2D)), ((V)((-2D)))), "map", ref _mc1985[185], Fn((V _arrowThis2046, int _argc2039, V p_2045, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
IC[] _ic2047 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2045, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2045, 1), ((V)(((ToNum(GetC(c_1973, "H", ref _ic2047[389])) * hk_1977) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc1985[186], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1918 = Fn((V _self2048, int _argc2049, V w_2055, V _a2052, V _a2053, V _a2054, V[] _rest2050) => {
MC[] _mc2066 = _mc;
double up_2056 = 0;
V fall_2057 = default;
double wob_2058 = 0;
double h_2059 = 0;
double wb_2060 = 0;
double wn_2061 = 0;
double rh_2062 = 0;
if (_self2048.IsNullish) _self2048 = GlobalV;
if (((H2_1887 <= 0D) || LtN(w_2055, 0D))) {
return default;
}
up_2056 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2055) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2057 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2055) - HOLD_1892) + T2_1891) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2058 = ((GtN(w_2055, 0.42) && LtN(w_2055, (HOLD_1892 - T2_1891))) ? (FdLibm.Sin((ToNum(w_2055) * 34D)) * 3D) : 0D);
h_2059 = (((H2_1887 * up_2056) * (1D - (ToNum(fall_2057) * ToNum(fall_2057)))) + wob_2058);
if ((GeN(w_2055, (HOLD_1892 - T2_1891)) && !(NumTruthy(headOut_1916)))) {
double rh_2063 = 0;
headOut_1916 = 1D;
rh_2063 = (WC_1888 * 0.7);
Call(spawn_1907, V.Undef, ((V)(LX_1844)), ((V)(((WY_1843 - H2_1887) + rh_2063))), ((V)(((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1883)))), ((V)(rh_2063)), ((V)((WY_1843 + 4D))));
{
double i_2064 = 0;
i_2064 = 0D;
while (true) {
if (!((i_2064 < (6D + (8D * km_1883))))) break;
Call(spawn_1907, V.Undef, ((V)((LX_1844 + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * WC_1888)))), ((V)(((WY_1843 - H2_1887) + rh_2063))), ((V)(((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * (160D + (200D * km_1883))))), ((V)((-(60D + (ToNum(Call(Rq_1895, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1895, V.Undef)) * 3.5)))), ((V)(((WY_1843 - 10D) + (ToNum(Call(Rq_1895, V.Undef)) * 40D)))));
i_2064++;
}
}
}
if ((h_2059 < 4D)) {
InvokeC(colE_1913, "setAttribute", ref _mc2066[188], ((V)("d")), ((V)("")));
InvokeC(colC_1914, "setAttribute", ref _mc2066[189], ((V)("d")), ((V)("")));
InvokeC(colH_1915, "setAttribute", ref _mc2066[190], ((V)("d")), ((V)("")));
return default;
}
wb_2060 = (WC_1888 * (1.1 + (0.7 * ToNum(fall_2057))));
wn_2061 = ((WC_1888 * 0.56) * (1D - (0.25 * ToNum(fall_2057))));
rh_2062 = (NumTruthy(headOut_1916) ? (wn_2061 * 0.95) : (WC_1888 * 0.7));
InvokeC(colE_1913, "setAttribute", ref _mc2066[191], ((V)("d")), Call(colD_1917, V.Undef, ((V)(h_2059)), ((V)(wb_2060)), ((V)(wn_2061)), ((V)(rh_2062)), ((V)(0D))));
InvokeC(colC_1914, "setAttribute", ref _mc2066[192], ((V)("d")), Call(colD_1917, V.Undef, ((V)((h_2059 * 0.92))), ((V)((wb_2060 * 0.4))), ((V)((wn_2061 * 0.38))), ((V)((rh_2062 * 0.42))), ((V)(((-wn_2061) * 0.2)))));
InvokeC(colH_1915, "setAttribute", ref _mc2066[193], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1844 - (wn_2061 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1843 - (h_2059 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1844 - (wn_2061 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1843 - h_2059) + (rh_2062 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1920 = Fn((V _self2067, int _argc2068, V u_2074, V dt_2075, V _a2072, V _a2073, V[] _rest2069) => {
MC[] _mc2079 = _mc;
IC[] _ic2080 = _ic;
double w_2076 = 0;
V fo_2077 = default;
double fs_2078 = 0;
if (_self2067.IsNullish) _self2067 = GlobalV;
w_2076 = (ToNum(u_2074) - HSTOP_1884);
su_1909 = u_2074;
fo_2077 = (LtN(u_2074, HSTOP_1884) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2074) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2078 = (((0.35 + (0.65 * ToNum(fo_2077))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2076 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1883)));
InvokeC(foam_1901, "setAttribute", ref _mc2079[194], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1844).S(" ").N((WY_1843 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2078)))).S(")").End())));
InvokeC(foam_1901, "setAttribute", ref _mc2079[195], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2077) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2076 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1902, "setAttribute", ref _mc2079[196], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((40D + (60D * km_1883)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2076 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1902, "setAttribute", ref _mc2079[197], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((9D + (12D * km_1883)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2076 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1902, "setAttribute", ref _mc2079[198], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2076 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2076 > 0D) ? 1D : 0D))))));
if ((w_2076 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_832, "fan", ref _ic2080[391])))) {
double n_2081 = 0;
SetC(st_832, "fan", ((V)(1D)), ref _ic2080[392]);
n_2081 = Round((10D + (40D * km_1883)));
{
double i_2082 = 0;
i_2082 = 0D;
while (true) {
if (!((i_2082 < n_2081))) break;
double a_2084 = 0;
double sp_2085 = 0;
a_2084 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 2.3));
sp_2085 = ((150D + (380D * km_1883)) * (0.4 + (ToNum(Call(Rq_1895, V.Undef)) * 0.8)));
Call(spawn_1907, V.Undef, ((V)((LX_1844 + (FdLibm.Cos(a_2084) * 12D)))), ((V)((WY_1843 - 6D))), ((V)((FdLibm.Cos(a_2084) * sp_2085))), ((V)((FdLibm.Sin(a_2084) * sp_2085))), ((V)((2.5 + (ToNum(Call(Rq_1895, V.Undef)) * (3D + (4D * km_1883)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2084) * sp_2085)) > 220D) ? ((WY_1843 + 50D) + (ToNum(Call(Rq_1895, V.Undef)) * 90D)) : ((WY_1843 - 12D) + (ToNum(Call(Rq_1895, V.Undef)) * 36D))))));
i_2082++;
}
}
}
InvokeC(crowns_1911, "forEach", ref _mc2079[199], Fn((V _arrowThis2093, int _argc2086, V c_2092, V _a2089, V _a2090, V _a2091, V[] _rest2087) => {
IC[] _ic2094 = _ic;
return Call(crownUpd_1912, V.Undef, c_2092, ((V)(((w_2076 - ToNum(GetC(c_2092, "t0", ref _ic2094[393]))) * ToNum((GetC(c_2092, "sp", ref _ic2094[394]) is var _t2095 && Truthy(_t2095) ? _t2095 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1918, V.Undef, ((V)((w_2076 - T2_1891))));
InvokeC(srings_1903, "forEach", ref _mc2079[204], Fn((V _arrowThis2103, int _argc2096, V r_2102, V _a2099, V _a2100, V _a2101, V[] _rest2097) => {
MC[] _mc2107 = _mc;
IC[] _ic2106 = _ic;
double q_2104 = 0;
double rr_2105 = 0;
q_2104 = (w_2076 - ToNum(GetC(r_2102, "d0", ref _ic2106[395])));
if (((q_2104 < 0D) || (GtN(GetC(r_2102, "d0", ref _ic2106[396]), 0.5) && (H2_1887 <= 0D)))) {
return default;
}
rr_2105 = (14D + ((((RX_1839 - IR_1842) - 24D) * (1D - FdLibm.Exp(((-q_2104) * 2.2)))) * (GtN(GetC(r_2102, "d0", ref _ic2106[397]), 0.5) ? 0.7 : 1D)));
InvokeC(GetC(r_2102, "e", ref _ic2106[398]), "setAttribute", ref _mc2107[200], ((V)("rx")), Call(r2_20, V.Undef, ((V)(rr_2105))));
InvokeC(GetC(r_2102, "e", ref _ic2106[399]), "setAttribute", ref _mc2107[201], ((V)("ry")), Call(r2_20, V.Undef, ((V)((rr_2105 * 0.2)))));
InvokeC(GetC(r_2102, "e", ref _ic2106[400]), "setAttribute", ref _mc2107[202], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2104 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(GetC(r_2102, "e", ref _ic2106[401]), "setAttribute", ref _mc2107[203], ((V)("stroke-width")), Call(r2_20, V.Undef, ((V)((3.5 - (2D * ToNum(Call(cl_18, V.Undef, ((V)((q_2104 / 1.5))), ((V)(0D)), ((V)(1D))))))))));
return default;
}, 1, "", true));
{
foreach (V _k2108 in new JsIter(drops_1906)) {
V q_2109 = default;
q_2109 = _k2108;
double sp_2110 = 0;
double sx_2111 = 0;
if (!(Truthy(GetC(q_2109, "on", ref _ic2080[402])))) {
continue;
}
OpSetC(q_2109, "vy", 0, ((V)((900D * ToNum(dt_2075)))), ref _ic2080[403]);
OpSetC(q_2109, "x", 0, ((V)((ToNum(GetC(q_2109, "vx", ref _ic2080[404])) * ToNum(dt_2075)))), ref _ic2080[405]);
OpSetC(q_2109, "y", 0, ((V)((ToNum(GetC(q_2109, "vy", ref _ic2080[406])) * ToNum(dt_2075)))), ref _ic2080[407]);
if ((GtN(GetC(q_2109, "vy", ref _ic2080[408]), 0D) && Ge(GetC(q_2109, "y", ref _ic2080[409]), GetC(q_2109, "ly", ref _ic2080[410])))) {
SetC(q_2109, "on", ((V)(0D)), ref _ic2080[411]);
SetC(GetC(GetC(q_2109, "g", ref _ic2080[412]), "style", ref _ic2080[413]), "display", ((V)("none")), ref _ic2080[414]);
if (!(Truthy(GetC(q_2109, "ns", ref _ic2080[415])))) {
Call(land_1910, V.Undef, GetC(q_2109, "x", ref _ic2080[416]), GetC(q_2109, "ly", ref _ic2080[417]));
}
continue;
}
sp_2110 = Hypot(ToNum(GetC(q_2109, "vx", ref _ic2080[418])), ToNum(GetC(q_2109, "vy", ref _ic2080[419])));
sx_2111 = (1D + Min(0.7, (sp_2110 / 1000D)));
InvokeC(GetC(q_2109, "g", ref _ic2080[424]), "setAttribute", ref _mc2079[205], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2109, "x", ref _ic2080[420]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2109, "y", ref _ic2080[421]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2109, "vy", ref _ic2080[422])), ToNum(GetC(q_2109, "vx", ref _ic2080[423]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2111)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2111))))).S(")").End())));
}
}
InvokeC(minis_1904, "forEach", ref _mc2079[212], Fn((V _arrowThis2119, int _argc2112, V o_2118, V _a2115, V _a2116, V _a2117, V[] _rest2113) => {
MC[] _mc2122 = _mc;
IC[] _ic2121 = _ic;
double q_2120 = 0;
q_2120 = (ToNum(su_1909) - ToNum(GetC(o_2118, "t0", ref _ic2121[425])));
if ((q_2120 > 0.6)) {
if ((q_2120 < 0.7)) {
InvokeC(GetC(o_2118, "e", ref _ic2121[426]), "setAttribute", ref _mc2122[206], ((V)("opacity")), ((V)(0D)));
}
return default;
}
InvokeC(GetC(o_2118, "e", ref _ic2121[428]), "setAttribute", ref _mc2122[207], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_2118, "x", ref _ic2121[427])));
InvokeC(GetC(o_2118, "e", ref _ic2121[430]), "setAttribute", ref _mc2122[208], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_2118, "y", ref _ic2121[429])));
InvokeC(GetC(o_2118, "e", ref _ic2121[431]), "setAttribute", ref _mc2122[209], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + ((20D * q_2120) / 0.6))))));
InvokeC(GetC(o_2118, "e", ref _ic2121[432]), "setAttribute", ref _mc2122[210], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((3D + ((20D * q_2120) / 0.6)) * 0.28)))));
InvokeC(GetC(o_2118, "e", ref _ic2121[433]), "setAttribute", ref _mc2122[211], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2120 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1905, "forEach", ref _mc2079[219], Fn((V _arrowThis2130, int _argc2123, V o_2129, V _a2126, V _a2127, V _a2128, V[] _rest2124) => {
MC[] _mc2134 = _mc;
IC[] _ic2133 = _ic;
double q_2131 = 0;
V g_2132 = default;
q_2131 = (ToNum(su_1909) - ToNum(GetC(o_2129, "t0", ref _ic2133[434])));
if ((q_2131 > 1.2)) {
if ((q_2131 < 1.3)) {
InvokeC(GetC(o_2129, "e", ref _ic2133[435]), "setAttribute", ref _mc2134[213], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2132 = Call(cl_18, V.Undef, ((V)((q_2131 / 0.08))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(o_2129, "e", ref _ic2133[437]), "setAttribute", ref _mc2134[214], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_2129, "x", ref _ic2133[436])));
InvokeC(GetC(o_2129, "e", ref _ic2133[439]), "setAttribute", ref _mc2134[215], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_2129, "y", ref _ic2133[438])));
InvokeC(GetC(o_2129, "e", ref _ic2133[440]), "setAttribute", ref _mc2134[216], ((V)("rx")), Call(r2_20, V.Undef, ((V)((9D * ToNum(g_2132))))));
InvokeC(GetC(o_2129, "e", ref _ic2133[441]), "setAttribute", ref _mc2134[217], ((V)("ry")), Call(r2_20, V.Undef, ((V)((3D * ToNum(g_2132))))));
InvokeC(GetC(o_2129, "e", ref _ic2133[442]), "setAttribute", ref _mc2134[218], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2131 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1955, V.Undef, ((V)(w_2076)), dt_2075);
if (Truthy(bow_1919)) {
InvokeC(bow_1919, "setAttribute", ref _mc2079[220], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2076 - ((CV_1889 >= 1D) ? CD_1928 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1955 = Fn((V _self2135, int _argc2136, V w_2142, V dt_2143, V _a2140, V _a2141, V[] _rest2137) => {
MC[] _mc2154 = _mc;
IC[] _ic2153 = _ic;
double tau_2144 = 0;
V body_2145 = default;
V edge_2146 = default;
V rim_2147 = default;
if (_self2135.IsNullish) _self2135 = GlobalV;
{
foreach (V _k2148 in new JsIter(lens_1951)) {
V q_2149 = default;
q_2149 = _k2148;
double tau_2150 = 0;
double s_2151 = 0;
double sc_2152 = 0;
tau_2150 = (ToNum(w_2142) - ToNum(GetC(q_2149, "ta", ref _ic2153[443])));
if ((tau_2150 < 0D)) {
continue;
}
if (Gt(((V)(tau_2150)), GetC(q_2149, "life", ref _ic2153[444]))) {
if (!(Truthy(GetC(q_2149, "gone", ref _ic2153[445])))) {
SetC(q_2149, "gone", ((V)(1D)), ref _ic2153[446]);
InvokeC(GetC(q_2149, "g", ref _ic2153[447]), "setAttribute", ref _mc2154[221], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2151 = ((ToNum(GetC(q_2149, "v0", ref _ic2153[448])) * tau_2150) + (((0.5 * ToNum(GetC(q_2149, "a", ref _ic2153[449]))) * tau_2150) * tau_2150));
sc_2152 = ((tau_2150 < 0.08) ? (1.25 - ((0.25 * tau_2150) / 0.08)) : 1D);
InvokeC(GetC(q_2149, "g", ref _ic2153[453]), "setAttribute", ref _mc2154[222], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2149, "x", ref _ic2153[450]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2150 * 5D))), GetC(q_2149, "ph", ref _ic2153[451])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2149, "y0", ref _ic2153[452]), ((V)(s_2151))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2152)))).S(")").End())));
InvokeC(GetC(q_2149, "g", ref _ic2153[455]), "setAttribute", ref _mc2154[223], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2149, "life", ref _ic2153[454])) - tau_2150) / 0.35))), ((V)(0D)), ((V)(1D)))));
InvokeC(GetC(q_2149, "tr", ref _ic2153[456]), "setAttribute", ref _mc2154[224], ((V)("d")), ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, ((V)((-Min(s_2151, 90D)))))).S("L0 0").End())));
}
}
if ((CV_1889 <= 0D)) {
return default;
}
if ((LtN(w_2142, CR0_1924) || GtN(w_2142, (CD_1928 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1931, "style", ref _ic2153[457]), "display", ref _ic2153[458]), "none")) {
SetC(GetC(cvG_1931, "style", ref _ic2153[459]), "display", ((V)("none")), ref _ic2153[460]);
}
return default;
}
SetC(GetC(cvG_1931, "style", ref _ic2153[461]), "display", ((V)("")), ref _ic2153[462]);
if (!(NumTruthy(cvSfx_1952))) {
cvSfx_1952 = 1D;
InvokeC(SFX_21, "splash", ref _mc2154[225]);
}
if (((!(NumTruthy(cvHit_1953)) && GeN(w_2142, CR1_1925)) && (CV_1889 > 0D))) {
cvHit_1953 = 1D;
InvokeC(SFX_21, "splash", ref _mc2154[226]);
}
tau_2144 = (ToNum(w_2142) - U0_1921);
body_2145 = ((V)(""));
edge_2146 = ((V)(""));
rim_2147 = ((V)(""));
if (LtN(w_2142, F0_1922)) {
V xt_2155 = default;
V xb_2156 = default;
double yT_2157 = 0;
double yB_2158 = 0;
double wb0_2159 = 0;
double wb_2160 = 0;
double wt_2161 = 0;
xt_2155 = Call(cl_18, V.Undef, ((V)((tau_2144 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2156 = Call(cl_18, V.Undef, ((V)(((tau_2144 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2157 = (WY_1843 - (((WY_1843 + (0.6 * ToNum(H_740))) * ToNum(xt_2155)) * (1.6 - (0.6 * ToNum(xt_2155)))));
yB_2158 = (WY_1843 - (((WY_1843 + (0.25 * ToNum(H_740))) * ToNum(xb_2156)) * (1.4 - (0.4 * ToNum(xb_2156)))));
wb0_2159 = (((CV_1889 >= 1D) ? 150D : 105D) * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2144 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2160 = (wb0_2159 * (1D - (0.55 * ToNum(xb_2156))));
wt_2161 = (wb0_2159 * (1.15 + (((CV_1889 >= 1D) ? 1.9 : 0.8) * ToNum(xt_2155))));
if ((((yB_2158 + 50D) > 0D) && ((yB_2158 - yT_2157) > 2D))) {
V P_2162 = default;
P_2162 = Call(plumeP_1956, V.Undef, ((V)(yT_2157)), ((V)(yB_2158)), ((V)(wb_2160)), ((V)(wt_2161)), w_2142, (LeN(xb_2156, 0D) ? V.True : V.False));
body_2145 = (edge_2146 = GetI(P_2162, 0));
InvokeC(cvFoam_1937, "setAttribute", ref _mc2154[227], ((V)("d")), GetI(P_2162, 1));
InvokeC(cvLight_1936, "setAttribute", ref _mc2154[228], ((V)("d")), GetI(Call(plumeP_1956, V.Undef, ((V)((yT_2157 + (0.14 * (yB_2158 - yT_2157))))), ((V)(yB_2158)), ((V)((wb_2160 * 0.5))), ((V)((wt_2161 * 0.58))), Add(w_2142, ((V)(1.7))), (LeN(xb_2156, 0D) ? V.True : V.False)), 0));
Object_assign(cvB_1954, Lit(ref _sh[51], _ln[51], ((V)(wt_2161)), ((V)(yT_2157))));
} else {
InvokeC(cvFoam_1937, "setAttribute", ref _mc2154[229], ((V)("d")), ((V)("")));
InvokeC(cvLight_1936, "setAttribute", ref _mc2154[230], ((V)("d")), ((V)("")));
SetC(cvB_1954, "top", ((V)((-999D))), ref _ic2153[463]);
}
} else {
V full_2163 = default;
V q_2164 = default;
V qd_2165 = default;
V yT_2166 = default;
V yB_2167 = default;
V F_2168 = default;
InvokeC(cvFoam_1937, "setAttribute", ref _mc2154[231], ((V)("d")), ((V)("")));
InvokeC(cvLight_1936, "setAttribute", ref _mc2154[232], ((V)("d")), ((V)("")));
SetC(cvB_1954, "top", ((V)((-999D))), ref _ic2153[464]);
full_2163 = ((CV_1889 >= 1D) ? V.True : V.False);
q_2164 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2142) - F0_1922) / (F1_1923 - F0_1922)))), ((V)(0D)), ((V)(1D)));
qd_2165 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2142) - CH_1927) / (CD_1928 - CH_1927)))), ((V)(0D)), ((V)(1D)));
yT_2166 = V.Undef;
yB_2167 = V.Undef;
if (Truthy(full_2163)) {
yB_2167 = (LtN(w_2142, F1_1923) ? ((V)(((-70D) + (ToNum(Add(H_740, ((V)(140D)))) * ((0.35 * ToNum(q_2164)) + ((0.65 * ToNum(q_2164)) * ToNum(q_2164))))))) : Add(H_740, ((V)(200D))));
yT_2166 = (LtN(w_2142, CH_1927) ? ((V)((-400D))) : Call(lerp_19, V.Undef, ((V)(CTOP_1929)), Add(H_740, ((V)(110D))), ((V)((ToNum(qd_2165) * ToNum(qd_2165))))));
} else {
double hb_2169 = 0;
double ys_2170 = 0;
hb_2169 = (0.75 * ToNum(H_740));
ys_2170 = (0.52 * ToNum(H_740));
yB_2167 = ((V)((LtN(w_2142, CH_1927) ? (((-70D) + ((ys_2170 + 70D) * ((0.35 * ToNum(q_2164)) + ((0.65 * ToNum(q_2164)) * ToNum(q_2164))))) + (GtN(w_2142, F1_1923) ? ((8D * FdLibm.Sin(((ToNum(w_2142) - F1_1923) * 30D))) * FdLibm.Exp(((-(ToNum(w_2142) - F1_1923)) * 12D))) : 0D)) : (ys_2170 + (((((ToNum(H_740) - ys_2170) + hb_2169) + 110D) * ToNum(qd_2165)) * ToNum(qd_2165))))));
yT_2166 = ((V)((ToNum(yB_2167) - hb_2169)));
}
F_2168 = Call(fallP_1957, V.Undef, ((V)((-40D))), Add(W_739, ((V)(40D))), yT_2166, yB_2167, w_2142);
body_2145 = GetC(F_2168, "body", ref _ic2153[465]);
edge_2146 = Add(GetC(F_2168, "bot", ref _ic2153[466]), GetC(F_2168, "top", ref _ic2153[467]));
rim_2147 = Add(GetC(F_2168, "botIn", ref _ic2153[468]), GetC(F_2168, "topIn", ref _ic2153[469]));
}
InvokeC(fdr_1947, "forEach", ref _mc2154[234], Fn((V _arrowThis2178, int _argc2171, V q_2177, V _a2174, V _a2175, V _a2176, V[] _rest2172) => {
MC[] _mc2182 = _mc;
IC[] _ic2181 = _ic;
double ta_2179 = 0;
double y_2180 = 0;
ta_2179 = (ToNum(w_2142) - ToNum(GetC(q_2177, "t0", ref _ic2181[470])));
if (((ta_2179 < 0D) || GtN(w_2142, (F1_1923 + 0.02)))) {
if (Truthy(GetC(q_2177, "on", ref _ic2181[471]))) {
SetC(q_2177, "on", ((V)(0D)), ref _ic2181[472]);
SetC(GetC(GetC(q_2177, "g", ref _ic2181[473]), "style", ref _ic2181[474]), "display", ((V)("none")), ref _ic2181[475]);
}
return default;
}
y_2180 = (((-20D) + (ToNum(GetC(q_2177, "v", ref _ic2181[476])) * ta_2179)) + ((700D * ta_2179) * ta_2179));
if (Gt(((V)(y_2180)), Add(H_740, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2177, "on", ref _ic2181[477])))) {
SetC(q_2177, "on", ((V)(1D)), ref _ic2181[478]);
SetC(GetC(GetC(q_2177, "g", ref _ic2181[479]), "style", ref _ic2181[480]), "display", ((V)("")), ref _ic2181[481]);
}
InvokeC(GetC(q_2177, "g", ref _ic2181[483]), "setAttribute", ref _mc2182[233], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2177, "x", ref _ic2181[482]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2180)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2179 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
InvokeC(cvBody_1934, "setAttribute", ref _mc2154[235], ((V)("d")), body_2145);
InvokeC(cvClip_1933, "setAttribute", ref _mc2154[236], ((V)("d")), body_2145);
InvokeC(cvEdge_1938, "setAttribute", ref _mc2154[237], ((V)("d")), edge_2146);
InvokeC(cvRim_1939, "setAttribute", ref _mc2154[238], ((V)("d")), rim_2147);
InvokeC(caus_1940, "forEach", ref _mc2154[241], Fn((V _arrowThis2190, int _argc2183, V c_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
MC[] _mc2192 = _mc;
IC[] _ic2191 = _ic;
OpSetC(c_2189, "x", 0, ((V)((ToNum(GetC(c_2189, "vx", ref _ic2191[484])) * ToNum(dt_2143)))), ref _ic2191[485]);
if (LtN(GetC(c_2189, "x", ref _ic2191[486]), (-120D))) {
OpSetC(c_2189, "x", 0, Add(W_739, ((V)(240D))), ref _ic2191[487]);
}
if (Gt(GetC(c_2189, "x", ref _ic2191[488]), Add(W_739, ((V)(120D))))) {
OpSetC(c_2189, "x", 1, Add(W_739, ((V)(240D))), ref _ic2191[489]);
}
InvokeC(GetC(c_2189, "e", ref _ic2191[491]), "setAttribute", ref _mc2192[239], ((V)("cx")), Call(r2_20, V.Undef, GetC(c_2189, "x", ref _ic2191[490])));
InvokeC(GetC(c_2189, "e", ref _ic2191[494]), "setAttribute", ref _mc2192[240], ((V)("cy")), Call(r2_20, V.Undef, Add(GetC(c_2189, "y", ref _ic2191[492]), ((V)((6D * FdLibm.Sin(((ToNum(w_2142) * 3D) + (ToNum(GetC(c_2189, "x", ref _ic2191[493])) * 0.01)))))))));
return default;
}, 1, "", true));
InvokeC(bubs_1941, "forEach", ref _mc2154[244], Fn((V _arrowThis2200, int _argc2193, V b_2199, V _a2196, V _a2197, V _a2198, V[] _rest2194) => {
MC[] _mc2202 = _mc;
IC[] _ic2201 = _ic;
OpSetC(b_2199, "y", 0, ((V)((ToNum((LtN(w_2142, F1_1923) ? ((V)(700D)) : GetC(b_2199, "vy", ref _ic2201[495]))) * ToNum(dt_2143)))), ref _ic2201[496]);
if (LtN(GetC(b_2199, "y", ref _ic2201[497]), (-20D))) {
OpSetC(b_2199, "y", 0, Add(H_740, ((V)(60D))), ref _ic2201[498]);
}
if (Gt(GetC(b_2199, "y", ref _ic2201[499]), Add(H_740, ((V)(40D))))) {
OpSetC(b_2199, "y", 1, Add(H_740, ((V)(60D))), ref _ic2201[500]);
}
InvokeC(GetC(b_2199, "e", ref _ic2201[503]), "setAttribute", ref _mc2202[242], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(b_2199, "x", ref _ic2201[501]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2142) * 7D))), GetC(b_2199, "ph", ref _ic2201[502]))))))))));
InvokeC(GetC(b_2199, "e", ref _ic2201[505]), "setAttribute", ref _mc2202[243], ((V)("cy")), Call(r2_20, V.Undef, GetC(b_2199, "y", ref _ic2201[504])));
return default;
}, 1, "", true));
InvokeC(strk_1942, "forEach", ref _mc2154[246], Fn((V _arrowThis2210, int _argc2203, V s_2209, V _a2206, V _a2207, V _a2208, V[] _rest2204) => {
MC[] _mc2214 = _mc;
IC[] _ic2213 = _ic;
V fl_2211 = default;
V L_2212 = default;
fl_2211 = (LtN(w_2142, (F1_1923 + 0.08)) ? V.True : V.False);
L_2212 = (Truthy(fl_2211) ? ((V)((ToNum(GetC(s_2209, "l", ref _ic2213[506])) * 1.8))) : GetC(s_2209, "l", ref _ic2213[507]));
OpSetC(s_2209, "y", 0, ((V)(((Truthy(fl_2211) ? 1100D : (-90D)) * ToNum(dt_2143)))), ref _ic2213[508]);
if (LtN(GetC(s_2209, "y", ref _ic2213[509]), ((-ToNum(GetC(s_2209, "l", ref _ic2213[510]))) * 2D))) {
OpSetC(s_2209, "y", 0, Add(H_740, ((V)((ToNum(GetC(s_2209, "l", ref _ic2213[511])) * 4D)))), ref _ic2213[512]);
}
if (Gt(GetC(s_2209, "y", ref _ic2213[513]), Add(H_740, GetC(s_2209, "l", ref _ic2213[514])))) {
OpSetC(s_2209, "y", 1, Add(H_740, ((V)((ToNum(GetC(s_2209, "l", ref _ic2213[515])) * 4D)))), ref _ic2213[516]);
}
InvokeC(GetC(s_2209, "e", ref _ic2213[519]), "setAttribute", ref _mc2214[245], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(s_2209, "x", ref _ic2213[517]))).S(" ").V(Call(r2_20, V.Undef, GetC(s_2209, "y", ref _ic2213[518]))).S("q").N((Truthy(fl_2211) ? 3D : 12D)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(L_2212) * 0.5))))).S(" 0 ").V(Call(r2_20, V.Undef, L_2212)).End())));
return default;
}, 1, "", true));
InvokeC(cspr_1948, "forEach", ref _mc2154[251], Fn((V _arrowThis2223, int _argc2215, V q_2221, V i_2222, V _a2219, V _a2220, V[] _rest2216) => {
MC[] _mc2228 = _mc;
IC[] _ic2225 = _ic;
double tl_2224 = 0;
tl_2224 = ((U0_1921 + 0.03) + ((0.2 * ToNum(i_2222)) / ToNum(GetLen(cspr_1948))));
if ((((!(Truthy(GetC(q_2221, "on", ref _ic2225[520]))) && LtN(w_2142, F0_1922)) && GtN(GetC(cvB_1954, "top", ref _ic2225[521]), (-10D))) && GeN(w_2142, tl_2224))) {
double x_2226 = 0;
x_2226 = (PX_1837 + ((((ToNum(Call(Rq_1895, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1954, "bw", ref _ic2225[522]))) * 0.9));
Object_assign(q_2221, Lit(ref _sh[52], _ln[52], ((V)(1D)), w_2142, ((V)(x_2226)), ((V)((ToNum(GetC(cvB_1954, "top", ref _ic2225[523])) - 6D))), ((V)((((x_2226 - PX_1837) * 1.4) + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1895, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2221, "on", ref _ic2225[524]), 1D)) {
double g_2227 = 0;
OpSetC(q_2221, "vy", 0, ((V)((900D * ToNum(dt_2143)))), ref _ic2225[525]);
OpSetC(q_2221, "x", 0, ((V)((ToNum(GetC(q_2221, "vx", ref _ic2225[526])) * ToNum(dt_2143)))), ref _ic2225[527]);
OpSetC(q_2221, "y", 0, ((V)((ToNum(GetC(q_2221, "vy", ref _ic2225[528])) * ToNum(dt_2143)))), ref _ic2225[529]);
g_2227 = (1D + ((ToNum(w_2142) - ToNum(GetC(q_2221, "t0", ref _ic2225[530]))) * 2D));
if ((((ToNum(w_2142) - ToNum(GetC(q_2221, "t0", ref _ic2225[531]))) > 0.7) || Gt(GetC(q_2221, "y", ref _ic2225[532]), Add(H_740, ((V)(30D)))))) {
SetC(q_2221, "on", ((V)(2D)), ref _ic2225[533]);
InvokeC(GetC(q_2221, "e", ref _ic2225[534]), "setAttribute", ref _mc2228[247], ((V)("cy")), ((V)((-99D))));
} else {
InvokeC(GetC(q_2221, "e", ref _ic2225[536]), "setAttribute", ref _mc2228[248], ((V)("cx")), Call(r2_20, V.Undef, GetC(q_2221, "x", ref _ic2225[535])));
InvokeC(GetC(q_2221, "e", ref _ic2225[538]), "setAttribute", ref _mc2228[249], ((V)("cy")), Call(r2_20, V.Undef, GetC(q_2221, "y", ref _ic2225[537])));
InvokeC(GetC(q_2221, "e", ref _ic2225[541]), "setAttribute", ref _mc2228[250], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2221, "x", ref _ic2225[539])) * (1D - g_2227)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2221, "y", ref _ic2225[540])) * (1D - g_2227)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(g_2227)))).S(")").End())));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1956 = FnTup((V _self2229, int _argc2230, V yT_2236, V yB_2237, V wb_2238, V wt_2239, V[] _rest2231) => {
MC[] _mc2261 = _mc;
V P_2242 = default;
V C_2243 = default;
double hg_2244 = 0;
V hw_2245 = default;
V mid_2246 = default;
V N_2247 = default;
JsStrBuf d_2248 = null;
JsStrBuf f_2249 = null;
V w_2240 = default;
V att_2241 = default;
if (_self2229.IsNullish) _self2229 = GlobalV;
w_2240 = (_argc2230 > 4 ? _rest2231[0] : V.Undef);
att_2241 = (_argc2230 > 5 ? _rest2231[1] : V.Undef);
P_2242 = Arr();
C_2243 = Arr();
hg_2244 = Max(1D, (ToNum(yB_2237) - ToNum(yT_2236)));
hw_2245 = Fn((V _arrowThis2257, int _argc2250, V s_2256, V _a2253, V _a2254, V _a2255, V[] _rest2251) => {
return Add(Add(wb_2238, ((V)(((ToNum(wt_2239) - ToNum(wb_2238)) * Pow(ToNum(s_2256), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2256) * 8D) + (ToNum(w_2240) * 13D)))))));
}, 1, "", true);
{
double i_2258 = 0;
i_2258 = 0D;
while (true) {
if (!((i_2258 <= 12D))) break;
double a_2260 = 0;
a_2260 = ((i_2258 / 12D) * System.Math.PI);
PushC(P_2242, ref _mc2261[252], Arr(((V)((PX_1837 + (FdLibm.Cos(a_2260) * ToNum(wb_2238))))), Add(yB_2237, ((V)((FdLibm.Sin(a_2260) * (Truthy(att_2241) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2258 * 1.7) + (ToNum(w_2240) * 6D)))))))))))));
i_2258++;
}
}
{
double i_2262 = 0;
i_2262 = 1D;
while (true) {
if (!((i_2262 <= 8D))) break;
PushC(P_2242, ref _mc2261[253], Arr(((V)((PX_1837 - ToNum(Call(hw_2245, V.Undef, ((V)((i_2262 / 8D)))))))), ((V)((ToNum(yB_2237) - ((hg_2244 * i_2262) / 8D))))));
i_2262++;
}
}
{
double i_2264 = 0;
i_2264 = 0D;
while (true) {
if (!((i_2264 <= 30D))) break;
double u_2266 = 0;
double lump_2267 = 0;
double pt_2268 = 0;
V p_2269 = default;
u_2266 = (i_2264 / 30D);
lump_2267 = System.Math.Abs(FdLibm.Sin((((u_2266 * System.Math.PI) * 4.5) + (ToNum(w_2240) * 2.2))));
pt_2268 = Pow((1D - lump_2267), 10D);
p_2269 = Arr(((V)((PX_1837 + ((((u_2266 * 2D) - 1D) * ToNum(Call(hw_2245, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2236) - (12D * FdLibm.Sin((u_2266 * System.Math.PI)))) - (20D * lump_2267)) - (26D * pt_2268)))));
PushC(P_2242, ref _mc2261[254], p_2269);
PushC(C_2243, ref _mc2261[255], p_2269);
i_2264++;
}
}
{
double i_2270 = 0;
i_2270 = 8D;
while (true) {
if (!((i_2270 >= 1D))) break;
PushC(P_2242, ref _mc2261[256], Arr(Add(((V)(PX_1837)), Call(hw_2245, V.Undef, ((V)((i_2270 / 8D))))), ((V)((ToNum(yB_2237) - ((hg_2244 * i_2270) / 8D))))));
i_2270--;
}
}
mid_2246 = Fn((V _arrowThis2280, int _argc2272, V p_2278, V q_2279, V _a2276, V _a2277, V[] _rest2273) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2278, 0), GetI(q_2279, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2278, 1), GetI(q_2279, 1))) / 2D))))).End()));
}, 2, "", true);
N_2247 = GetLen(P_2242);
d_2248 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2246, V.Undef, GetI(P_2242, 0), GetI(P_2242, 1))).End());
{
double i_2281 = 0;
i_2281 = 1D;
while (true) {
if (!(Le(((V)(i_2281)), N_2247))) break;
V p_2283 = default;
p_2283 = GetIdx(P_2242, (i_2281 % ToNum(N_2247)));
d_2248.S("Q").V(Call(r2_20, V.Undef, GetI(p_2283, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2283, 1))).S(" ").V(Call(mid_2246, V.Undef, p_2283, GetIdx(P_2242, ((i_2281 + 1D) % ToNum(N_2247)))));
i_2281++;
}
}
f_2249 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2243, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2243, 0), 1))).End());
{
double i_2284 = 0;
i_2284 = 1D;
while (true) {
if (!((i_2284 < (ToNum(GetLen(C_2243)) - 1D)))) break;
f_2249.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2243, i_2284), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2243, i_2284), 1))).S(" ").V(Call(mid_2246, V.Undef, GetIdx(C_2243, i_2284), GetIdx(C_2243, (i_2284 + 1D))));
i_2284++;
}
}
return new Tup(((V)(string.Concat(d_2248.Str, "Z"))), ((V)(f_2249.Str)));
return default;
}, 6, "plumeP", false);
fallP_1957 = Fn((V _self2286, int _argc2287, V xL_2293, V xR_2294, V yT_2295, V yB_2296, V[] _rest2288) => {
MC[] _mc2322 = _mc;
IC[] _ic2315 = _ic;
double wd_2298 = 0;
double N_2299 = 0;
V bt_2300 = default;
V tp_2301 = default;
V pl_2302 = default;
V on_2303 = default;
V bo_2304 = default;
V w_2297 = default;
if (_self2286.IsNullish) _self2286 = GlobalV;
w_2297 = (_argc2287 > 4 ? _rest2288[0] : V.Undef);
wd_2298 = (ToNum(xR_2294) - ToNum(xL_2293));
N_2299 = Round((wd_2298 / 3.5));
bt_2300 = Arr();
tp_2301 = Arr();
{
double i_2305 = 0;
i_2305 = 0D;
while (true) {
if (!((i_2305 <= N_2299))) break;
double u_2307 = 0;
V x_2308 = default;
double b_2309 = 0;
double f_2310 = 0;
double hu_2311 = 0;
u_2307 = (i_2305 / N_2299);
x_2308 = Add(xL_2293, ((V)((wd_2298 * u_2307))));
b_2309 = 0D;
f_2310 = 0D;
hu_2311 = 0D;
{
foreach (V _k2312 in new JsIter(blg_1944)) {
V q_2313 = default;
q_2313 = _k2312;
double d_2314 = 0;
d_2314 = ((u_2307 - ToNum(GetC(q_2313, "u", ref _ic2315[542]))) / ToNum(GetC(q_2313, "r", ref _ic2315[543])));
if (((d_2314 * d_2314) < 1D)) {
b_2309 = Max(b_2309, (ToNum(GetC(q_2313, "A", ref _ic2315[544])) * System.Math.Sqrt((1D - (d_2314 * d_2314)))));
}
}
}
{
foreach (V _k2316 in new JsIter(fng_1945)) {
V q_2317 = default;
q_2317 = _k2316;
double d_2318 = 0;
d_2318 = (((u_2307 - ToNum(GetC(q_2317, "u", ref _ic2315[545]))) * wd_2298) / ToNum(GetC(q_2317, "w", ref _ic2315[546])));
if (((d_2318 * d_2318) < 1D)) {
f_2310 = Max(f_2310, ((ToNum(GetC(q_2317, "L", ref _ic2315[547])) - ToNum(GetC(q_2317, "w", ref _ic2315[548]))) + (ToNum(GetC(q_2317, "w", ref _ic2315[549])) * System.Math.Sqrt((1D - (d_2318 * d_2318))))));
}
}
}
{
foreach (V _k2319 in new JsIter(hmp_1946)) {
V q_2320 = default;
q_2320 = _k2319;
double d_2321 = 0;
d_2321 = ((u_2307 - ToNum(GetC(q_2320, "u", ref _ic2315[550]))) / ToNum(GetC(q_2320, "r", ref _ic2315[551])));
if (((d_2321 * d_2321) < 1D)) {
hu_2311 = Max(hu_2311, (ToNum(GetC(q_2320, "A", ref _ic2315[552])) * System.Math.Sqrt((1D - (d_2321 * d_2321)))));
}
}
}
PushC(bt_2300, ref _mc2322[257], Arr(x_2308, Add(Add(yB_2296, ((V)(Max(b_2309, f_2310)))), ((V)((3D * FdLibm.Sin(((u_2307 * 23D) + (ToNum(w_2297) * 9D)))))))));
PushC(tp_2301, ref _mc2322[258], Arr(x_2308, ((V)(((ToNum(yT_2295) - hu_2311) + (3D * FdLibm.Sin(((u_2307 * 17D) - (ToNum(w_2297) * 6D)))))))));
i_2305++;
}
}
pl_2302 = Fn((V _arrowThis2331, int _argc2323, V a_2329, V dy_2330, V _a2327, V _a2328, V[] _rest2324) => {
MC[] _mc2341 = _mc;
return InvokeC(InvokeC(a_2329, "map", ref _mc2341[259], Fn((V _arrowThis2340, int _argc2332, V p_2338, V i_2339, V _a2336, V _a2337, V[] _rest2333) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_2339) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_2338, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2338, 1), dy_2330))).End()));
}, 2, "", true)), "join", ref _mc2341[260], ((V)("")));
}, 2, "", true);
on_2303 = (GtN(yT_2295, (-60D)) ? V.True : V.False);
bo_2304 = (Lt(yB_2296, Add(H_740, ((V)(120D)))) ? V.True : V.False);
return Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().V(Add(Call(pl_2302, V.Undef, bt_2300, ((V)(0D))), InvokeC(Call(pl_2302, V.Undef, InvokeC(InvokeC(tp_2301, "slice", ref _mc2322[261]), "reverse", ref _mc2322[262]), ((V)(0D))), "replace", ref _mc2322[263], ((V)("M")), ((V)("L"))))).S("Z").End())), (Truthy(bo_2304) ? Call(pl_2302, V.Undef, bt_2300, ((V)(0D))) : ((V)(""))), (Truthy(on_2303) ? Call(pl_2302, V.Undef, tp_2301, ((V)(0D))) : ((V)(""))), (Truthy(bo_2304) ? Call(pl_2302, V.Undef, bt_2300, ((V)((-9D)))) : ((V)(""))), (Truthy(on_2303) ? Call(pl_2302, V.Undef, tp_2301, ((V)(9D))) : ((V)(""))));
return default;
}, 5, "fallP", false);
preScene_1963 = Fn((V _self2342, int _argc2343, V LV_2349, V _a2346, V _a2347, V _a2348, V[] _rest2344) => {
MC[] _mc2370 = _mc;
IC[] _ic2369 = _ic;
V G_2350 = default;
V BG_2351 = default;
V shad_2352 = default;
V fl_2353 = default;
V fr2_2354 = default;
V pins_2355 = default;
V bEl_2356 = default;
V bR_2357 = default;
V hand_2358 = default;
V ball_2359 = default;
double tossN_2360 = 0;
double s1_2361 = 0;
V committed_2362 = default;
V mk_2363 = default;
V notes_2364 = default;
double noteN_2365 = 0;
double noteT_2366 = 0;
double splT_2367 = 0;
V eo_2368 = default;
if (_self2342.IsNullish) _self2342 = GlobalV;
G_2350 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
BG_2351 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_764, "insertBefore", ref _mc2370[264], BG_2351, GetC(scF_764, "firstChild", ref _ic2369[553]));
shad_2352 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[54], _ln[54], ((V)(LX_1844)), ((V)((WY_1843 - 7D))), ((V)(2D)), ((V)(1D)), ((V)("#0b3a78")), ((V)(0D))), scB_756);
fl_2353 = InvokeC(friends_827, "find", ref _mc2370[265], Fn((V _arrowThis2378, int _argc2371, V f_2377, V _a2374, V _a2375, V _a2376, V[] _rest2372) => {
IC[] _ic2379 = _ic;
return ((!(Truthy(GetC(f_2377, "in", ref _ic2379[554]))) && LtN(GetC(f_2377, "side", ref _ic2379[555]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2354 = InvokeC(friends_827, "find", ref _mc2370[266], Fn((V _arrowThis2387, int _argc2380, V f_2386, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
IC[] _ic2388 = _ic;
return ((!(Truthy(GetC(f_2386, "in", ref _ic2388[556]))) && GtN(GetC(f_2386, "side", ref _ic2388[557]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2355 = InvokeC(friends_827, "filter", ref _mc2370[267], Fn((V _arrowThis2396, int _argc2389, V f_2395, V _a2392, V _a2393, V _a2394, V[] _rest2390) => {
IC[] _ic2397 = _ic;
return GetC(f_2395, "in", ref _ic2397[558]);
}, 1, "", true));
bEl_2356 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2351);
SetC(bEl_2356, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2369[559]);
bR_2357 = InvokeC(bEl_2356, "querySelector", ref _mc2370[268], ((V)(".ygsBr")));
hand_2358 = FnTup((V _arrowThis2405, int _argc2398, V f_2404, V _a2401, V _a2402, V _a2403, V[] _rest2399) => {
IC[] _ic2406 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2404, "x", ref _ic2406[560]), (GetC(f_2404, "rdx", ref _ic2406[561]) is var _t2407 && Truthy(_t2407) ? _t2407 : ((V)(0D))))) - (4D * ToNum(GetC(f_2404, "side", ref _ic2406[562])))))), ((V)((ToNum(GetC(f_2404, "y", ref _ic2406[563])) - 116D))));
}, 1, "", true);
ball_2359 = Lit(ref _sh[55], _ln[55], ((V)("held")), fl_2353, ((V)(0D)), fl_2353, fr2_2354, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2360 = 0D;
s1_2361 = 0D;
committed_2362 = (false ? V.True : V.False);
mk_2363 = Fn((V _arrowThis2416, int _argc2408, V txt_2414, V col_2415, V _a2412, V _a2413, V[] _rest2409) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2415).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2414).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_827, "forEach", ref _mc2370[269], Fn((V _arrowThis2424, int _argc2417, V fr_2423, V _a2420, V _a2421, V _a2422, V[] _rest2418) => {
IC[] _ic2425 = _ic;
SetC(fr_2423, "rdx", ((V)(0D)), ref _ic2425[564]);
SetC(fr_2423, "yw", ((V)((Truthy(GetC(fr_2423, "in", ref _ic2425[566])) ? 0D : (LtN(GetC(fr_2423, "side", ref _ic2425[565]), 0D) ? 22D : (-22D))))), ref _ic2425[567]);
SetC(fr_2423, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)(0D))), G_2350), ref _ic2425[568]);
SetC(GetC(fr_2423, "mk", ref _ic2425[569]), "innerHTML", (SEqN(LV_2349, 2D) ? Call(mk_2363, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2349, 1D) ? Call(mk_2363, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2425[570]);
SetC(fr_2423, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[57], _ln[57], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2350), ref _ic2425[571]);
return default;
}, 1, "", true));
notes_2364 = Arr();
{
double j_2426 = 0;
j_2426 = 0D;
while (true) {
if (!((j_2426 < 4D))) break;
V e_2428 = default;
e_2428 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[58], _ln[58], ((V)(0D))), G_2350);
SetC(e_2428, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2369[572]);
PushC(notes_2364, ref _mc2370[270], Lit(ref _sh[59], _ln[59], e_2428, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2426++;
}
}
noteN_2365 = 0D;
noteT_2366 = 0D;
splT_2367 = 0D;
eo_2368 = Fn((V _arrowThis2436, int _argc2429, V x_2435, V _a2432, V _a2433, V _a2434, V[] _rest2430) => {
return ((V)((1D - ((1D - ToNum(x_2435)) * (1D - ToNum(x_2435))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2437, int _argc2438, V t_2444, V dt_2445, V hit_2446, V _a2443, V[] _rest2439) => {
MC[] _mc2452 = _mc;
IC[] _ic2450 = _ic;
double ts_2447 = 0;
double tn_2448 = 0;
double fs_2449 = 0;
if (_self2437.IsNullish) _self2437 = GlobalV;
ts_2447 = ((ToNum(t_2444) - ToNum(T0p_1869)) / 1000D);
tn_2448 = ((ToNum(t_2444) - ToNum(noticeAt_1870)) / 1000D);
if (SEqS(GetC(ball_2359, "st", ref _ic2450[573]), "held")) {
Tup h_2451 = default;
h_2451 = CallT(hand_2358, V.Undef, GetC(ball_2359, "by", ref _ic2450[574]));
SetC(ball_2359, "x", h_2451.Get(0), ref _ic2450[575]);
SetC(ball_2359, "y", Add(h_2451.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2447 * 8D)))))), ref _ic2450[576]);
if ((((ts_2447 >= (0.2 + (tossN_2360 * 0.95))) && Lt(t_2444, noticeAt_1870)) && !(Truthy(hit_2446)))) {
SetC(ball_2359, "st", ((V)("fly")), ref _ic2450[577]);
SetC(ball_2359, "t0", t_2444, ref _ic2450[578]);
SetC(ball_2359, "from", GetC(ball_2359, "by", ref _ic2450[579]), ref _ic2450[580]);
SetC(ball_2359, "to", (SEq(GetC(ball_2359, "by", ref _ic2450[581]), fl_2353) ? fr2_2354 : fl_2353), ref _ic2450[582]);
tossN_2360++;
InvokeC(SFX_21, "tap", ref _mc2452[271]);
}
if (Truthy((hit_2446 is var _t2453 && Truthy(_t2453) ? _t2453 : ((GtN(LV_2349, 0D) && (tn_2448 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2359, "st", ((V)("fall")), ref _ic2450[583]);
SetC(ball_2359, "vx", ((V)(((-ToNum(GetC(GetC(ball_2359, "by", ref _ic2450[584]), "side", ref _ic2450[585]))) * 70D))), ref _ic2450[586]);
SetC(ball_2359, "vy", ((V)((-120D))), ref _ic2450[587]);
SetC(ball_2359, "gy", Add(GetC(GetC(ball_2359, "by", ref _ic2450[588]), "y", ref _ic2450[589]), ((V)(6D))), ref _ic2450[590]);
}
} else {
if (SEqS(GetC(ball_2359, "st", ref _ic2450[591]), "fly")) {
double a_2454 = 0;
Tup A_2455 = default;
Tup B_2456 = default;
a_2454 = ((ToNum(t_2444) - ToNum(GetC(ball_2359, "t0", ref _ic2450[592]))) / 800D);
A_2455 = CallT(hand_2358, V.Undef, GetC(ball_2359, "from", ref _ic2450[593]));
B_2456 = CallT(hand_2358, V.Undef, GetC(ball_2359, "to", ref _ic2450[594]));
if ((a_2454 < 1D)) {
SetC(ball_2359, "x", Call(lerp_19, V.Undef, A_2455.Get(0), B_2456.Get(0), ((V)(a_2454))), ref _ic2450[595]);
SetC(ball_2359, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2455.Get(1), B_2456.Get(1), ((V)(a_2454)))) - ((500D * a_2454) * (1D - a_2454))))), ref _ic2450[596]);
} else {
if ((Lt(t_2444, Add(noticeAt_1870, ((V)(150D)))) || SEqN(LV_2349, 0D))) {
SetC(ball_2359, "st", ((V)("held")), ref _ic2450[597]);
SetC(ball_2359, "by", GetC(ball_2359, "to", ref _ic2450[598]), ref _ic2450[599]);
InvokeC(SFX_21, "tap", ref _mc2452[272]);
} else {
SetC(ball_2359, "st", ((V)("fall")), ref _ic2450[600]);
SetC(ball_2359, "x", B_2456.Get(0), ref _ic2450[601]);
SetC(ball_2359, "y", B_2456.Get(1), ref _ic2450[602]);
SetC(ball_2359, "vx", ((V)((((ToNum(B_2456.Get(0)) - ToNum(A_2455.Get(0))) / 0.8) * 0.45))), ref _ic2450[603]);
SetC(ball_2359, "vy", ((V)(620D)), ref _ic2450[604]);
SetC(ball_2359, "gy", Add(GetC(GetC(ball_2359, "to", ref _ic2450[605]), "y", ref _ic2450[606]), ((V)(6D))), ref _ic2450[607]);
}
}
} else {
if (SEqS(GetC(ball_2359, "st", ref _ic2450[608]), "fall")) {
OpSetC(ball_2359, "vy", 0, ((V)((900D * ToNum(dt_2445)))), ref _ic2450[609]);
OpSetC(ball_2359, "x", 0, ((V)((ToNum(GetC(ball_2359, "vx", ref _ic2450[610])) * ToNum(dt_2445)))), ref _ic2450[611]);
OpSetC(ball_2359, "y", 0, ((V)((ToNum(GetC(ball_2359, "vy", ref _ic2450[612])) * ToNum(dt_2445)))), ref _ic2450[613]);
if (Gt(GetC(ball_2359, "y", ref _ic2450[614]), GetC(ball_2359, "gy", ref _ic2450[615]))) {
SetC(ball_2359, "y", GetC(ball_2359, "gy", ref _ic2450[616]), ref _ic2450[617]);
if (GtN(GetC(ball_2359, "vy", ref _ic2450[618]), 140D)) {
OpSetC(ball_2359, "vy", 2, ((V)((-0.42))), ref _ic2450[619]);
OpSetC(ball_2359, "vx", 2, ((V)(0.7)), ref _ic2450[620]);
InvokeC(SFX_21, "tap", ref _mc2452[273]);
} else {
SetC(ball_2359, "vy", ((V)(0D)), ref _ic2450[621]);
OpSetC(ball_2359, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2445)) * 3D)))), ref _ic2450[622]);
}
}
}
}
}
InvokeC(bEl_2356, "setAttribute", ref _mc2452[274], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2359, "x", ref _ic2450[623]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2359, "y", ref _ic2450[624]))).S(")").End())));
InvokeC(bR_2357, "setAttribute", ref _mc2452[275], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2359, "st", ref _ic2450[626]), "held") ? 0D : ((ts_2447 * 400D) + (ToNum(GetC(ball_2359, "x", ref _ic2450[625])) * 0.8))))))).S(")").End())));
noteT_2366 = (noteT_2366 - ToNum(dt_2445));
if (((!(Truthy(hit_2446)) && ((tn_2448 < 0D) || SEqN(LV_2349, 0D))) && (noteT_2366 <= 0D))) {
V f_2457 = default;
V n_2458 = default;
noteT_2366 = 0.42;
f_2457 = GetIdx(friends_827, (noteN_2365 % ToNum(GetLen(friends_827))));
n_2458 = GetIdx(notes_2364, (noteN_2365 % 4D));
noteN_2365++;
Object_assign(n_2458, Lit(ref _sh[60], _ln[60], ((V)(ts_2447)), Add(Add(GetC(f_2457, "x", ref _ic2450[627]), (GetC(f_2457, "rdx", ref _ic2450[628]) is var _t2459 && Truthy(_t2459) ? _t2459 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2450[629]), "random", ref _mc2452[276])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2457, "y", ref _ic2450[630])) - (Truthy(GetC(f_2457, "in", ref _ic2450[631])) ? 100D : 140D))))));
}
InvokeC(notes_2364, "forEach", ref _mc2452[280], Fn((V _arrowThis2467, int _argc2460, V n_2466, V _a2463, V _a2464, V _a2465, V[] _rest2461) => {
MC[] _mc2471 = _mc;
IC[] _ic2469 = _ic;
double a_2468 = 0;
a_2468 = ((ts_2447 - ToNum(GetC(n_2466, "t0", ref _ic2469[632]))) / 1D);
if (Truthy(((((a_2468 < 0D) || (a_2468 > 1D)) ? V.True : V.False) is var _t2470 && Truthy(_t2470) ? _t2470 : hit_2446))) {
InvokeC(GetC(n_2466, "e", ref _ic2469[633]), "setAttribute", ref _mc2471[277], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2466, "e", ref _ic2469[634]), "setAttribute", ref _mc2471[278], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2468 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2466, "e", ref _ic2469[637]), "setAttribute", ref _mc2471[279], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2466, "x", ref _ic2469[635]), ((V)((8D * FdLibm.Sin((a_2468 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2466, "y", ref _ic2469[636])) - (40D * a_2468)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2367 = (splT_2367 - ToNum(dt_2445));
if ((!(Truthy(hit_2446)) && (splT_2367 <= 0D))) {
splT_2367 = (((tn_2448 > 0D) && SEqN(LV_2349, 2D)) ? 0.12 : 0.28);
Invoke(ctx_736, "burst", Add(GetC(GetIdx(pins_2355, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2450[638]), "random", ref _mc2452[281])) * ToNum(GetLen(pins_2355))))), "x", ref _ic2450[639]), ((V)((LtN(InvokeC(GV("Math", ref _ic2450[640]), "random", ref _mc2452[282]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1843 - 2D))), ((V)("drop")), ((V)((((tn_2448 > 0D) && SEqN(LV_2349, 2D)) ? 3D : 2D))), Lit(ref _sh[61], _ln[61], ((V)((((tn_2448 > 0D) && SEqN(LV_2349, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2361)) && Ge(t_2444, noticeAt_1870))) {
double d_2472 = 0;
s1_2361 = 1D;
d_2472 = ((ToNum(hitAt_1872) - ToNum(noticeAt_1870)) / 1000D);
if (SEqN(LV_2349, 0D)) {
Call(beep_847, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2472)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_847, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2349, 1D)) {
Call(beep_847, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2472)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_847, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_847, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_847, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2472)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2452[283], Fn((V _arrowThis2480, int _argc2473, V j_2479, V _a2476, V _a2477, V _a2478, V[] _rest2474) => {
Call(beep_847, V.Undef, ((V)((520D + (ToNum(j_2479) * 60D)))), ((V)((1150D + (ToNum(j_2479) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2479) * 0.11)))));
Call(beep_847, V.Undef, ((V)((560D + (ToNum(j_2479) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2479) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2449 = (Truthy(hit_2446) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2444) - ToNum(noticeAt_1870)) / (ToNum(hitAt_1872) - ToNum(noticeAt_1870))))), ((V)(0D)), ((V)(1D)))), 1.6));
InvokeC(shad_2352, "setAttribute", ref _mc2452[284], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + (46D * fs_2449))))));
InvokeC(shad_2352, "setAttribute", ref _mc2452[285], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + (9D * fs_2449))))));
InvokeC(shad_2352, "setAttribute", ref _mc2452[286], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2449)))));
InvokeC(friends_827, "forEach", ref _mc2452[293], Fn((V _arrowThis2489, int _argc2481, V fr_2487, V i_2488, V _a2485, V _a2486, V[] _rest2482) => {
MC[] _mc2504 = _mc;
IC[] _ic2493 = _ic;
V show_2490 = default;
V x_2491 = default;
double top_2492 = 0;
show_2490 = (((!(Truthy(hit_2446)) && (tn_2448 > 0.08)) && GtN(LV_2349, 0D)) ? V.True : V.False);
x_2491 = Add(Add(GetC(fr_2487, "x", ref _ic2493[641]), (GetC(fr_2487, "rdx", ref _ic2493[642]) is var _t2494 && Truthy(_t2494) ? _t2494 : ((V)(0D)))), (GetC(fr_2487, "rx", ref _ic2493[643]) is var _t2495 && Truthy(_t2495) ? _t2495 : ((V)(0D))));
top_2492 = (ToNum(GetC(fr_2487, "y", ref _ic2493[644])) - (Truthy(GetC(fr_2487, "in", ref _ic2493[645])) ? 112D : 150D));
if (Truthy(show_2490)) {
V a_2496 = default;
double sc_2497 = 0;
double jx_2498 = 0;
double P_2499 = 0;
double ph_2500 = 0;
double sx_2501 = 0;
double @out_2502 = 0;
a_2496 = Call(cl_18, V.Undef, ((V)(((tn_2448 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2497 = ((LtN(a_2496, 1D) ? (0.4 + (0.9 * H2503(ToNum(a_2496)))) : 1D) * (SEqN(LV_2349, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2447 * 30D))), i_2488))))) : 1D));
jx_2498 = (SEqN(LV_2349, 2D) ? (3D * FdLibm.Sin(((ts_2447 * 41D) + (ToNum(i_2488) * 2D)))) : 0D);
InvokeC(GetC(fr_2487, "mk", ref _ic2493[646]), "setAttribute", ref _mc2504[287], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2487, "mk", ref _ic2493[647]), "setAttribute", ref _mc2504[288], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2491, ((V)(jx_2498))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2492 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2447 * 6D))), i_2488)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2497)))).S(")").End())));
P_2499 = (SEqN(LV_2349, 2D) ? 0.42 : 0.9);
ph_2500 = (((ts_2447 + (ToNum(i_2488) * 0.31)) % P_2499) / P_2499);
sx_2501 = ((Truthy(GetC(fr_2487, "in", ref _ic2493[648])) ? 26D : 34D) * (NumTruthy((ToNum(i_2488) % 2D)) ? 1D : (-1D)));
@out_2502 = (SEqN(LV_2349, 2D) ? (26D * ph_2500) : (4D * ph_2500));
InvokeC(GetC(fr_2487, "sw", ref _ic2493[649]), "setAttribute", ref _mc2504[289], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2500 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2487, "sw", ref _ic2493[650]), "setAttribute", ref _mc2504[290], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2491, ((V)(sx_2501))), ((V)((Sign(sx_2501) * @out_2502)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2492 + 48D) + (SEqN(LV_2349, 2D) ? (((-10D) * FdLibm.Sin((ph_2500 * System.Math.PI))) + (18D * ph_2500)) : (16D * ph_2500))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2349, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2487, "mk", ref _ic2493[651]), "setAttribute", ref _mc2504[291], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2487, "sw", ref _ic2493[652]), "setAttribute", ref _mc2504[292], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2505, int _argc2506, V _a2508, V _a2509, V _a2510, V _a2511, V[] _rest2507) => {
MC[] _mc2523 = _mc;
if (_self2505.IsNullish) _self2505 = GlobalV;
committed_2362 = (true ? V.True : V.False);
InvokeC(friends_827, "forEach", ref _mc2523[295], Fn((V _arrowThis2519, int _argc2512, V fr_2518, V _a2515, V _a2516, V _a2517, V[] _rest2513) => {
MC[] _mc2522 = _mc;
IC[] _ic2520 = _ic;
if (!(Truthy(GetC(fr_2518, "in", ref _ic2520[653])))) {
OpSetC(fr_2518, "x", 0, (GetC(fr_2518, "rdx", ref _ic2520[654]) is var _t2521 && Truthy(_t2521) ? _t2521 : ((V)(0D))), ref _ic2520[655]);
}
SetC(fr_2518, "rdx", ((V)(0D)), ref _ic2520[656]);
InvokeC(GetC(fr_2518, "c", ref _ic2520[659]), "yaw", ref _mc2522[294], ((V)((Truthy(GetC(fr_2518, "in", ref _ic2520[658])) ? 0D : (LtN(GetC(fr_2518, "side", ref _ic2520[657]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2524, int _argc2525, V fr_2531, V i_2532, V t_2533, V dt_2534, V[] _rest2526) => {
MC[] _mc2565 = _mc;
IC[] _ic2555 = _ic;
V w_2535 = default;
double ts_2536 = 0;
double ph_2537 = 0;
V sd_2538 = default;
double tn_2539 = 0;
V nw_2540 = default;
V falling_2541 = default;
V meYn_2542 = default;
V lookX_2543 = default;
V lookY_2544 = default;
V up_2545 = default;
Tup bl_2546 = default;
V holds_2547 = default;
V catching_2548 = default;
V Ep_2549 = default;
V Er_2550 = default;
double dx_2551 = 0;
double dy_2552 = 0;
double rot_2553 = 0;
V E_2554 = default;
if (_self2524.IsNullish) _self2524 = GlobalV;
w_2535 = (LtN(k_1833, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2533) - (ToNum(hitAt_1872) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2533) - ToNum(hitAt_1872)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2535, 1D)) {
return V.Null;
}
ts_2536 = ((ToNum(t_2533) - ToNum(T0p_1869)) / 1000D);
ph_2537 = (ToNum(i_2532) * 1.7);
sd_2538 = GetC(fr_2531, "side", ref _ic2555[660]);
tn_2539 = ((ToNum(t_2533) - ToNum(noticeAt_1870)) / 1000D);
nw_2540 = Call(cl_18, V.Undef, ((V)((tn_2539 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2541 = (Ge(t_2533, fallAt_1871) ? V.True : V.False);
meYn_2542 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1843 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2533) - ToNum(fallAt_1871)) / (ToNum(hitAt_1872) - ToNum(fallAt_1871))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2543 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1874, V.Undef, t_2533)) - ToNum(GetC(fr_2531, "x", ref _ic2555[661]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1867 is var _t2556 && !Truthy(_t2556) ? _t2556 : (!(Truthy(falling_2541)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2544 = (Truthy(falling_2541) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2542) - (ToNum(GetC(fr_2531, "y", ref _ic2555[662])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2545 = (Truthy(BIG_1867) ? Call(UPL_1875, V.Undef, lookX_2543, lookY_2544) : V.Null);
bl_2546 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2359, "x", ref _ic2555[663])) - ToNum(GetC(fr_2531, "x", ref _ic2555[664]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2359, "y", ref _ic2555[665])) - (ToNum(GetC(fr_2531, "y", ref _ic2555[666])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2547 = ((SEqS(GetC(ball_2359, "st", ref _ic2555[667]), "held") && SEq(GetC(ball_2359, "by", ref _ic2555[668]), fr_2531)) ? V.True : V.False);
catching_2548 = (((SEqS(GetC(ball_2359, "st", ref _ic2555[669]), "fly") && SEq(GetC(ball_2359, "to", ref _ic2555[670]), fr_2531)) && ((ToNum(t_2533) - ToNum(GetC(ball_2359, "t0", ref _ic2555[671]))) > 480D)) ? V.True : V.False);
Ep_2549 = V.Undef;
Er_2550 = V.Undef;
dx_2551 = 0D;
dy_2552 = 0D;
rot_2553 = 0D;
if (Truthy(GetC(fr_2531, "in", ref _ic2555[672]))) {
Ep_2549 = Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2536 * 9D) + ph_2537)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2536 * 9D) + ph_2537)))))), ((V)((5D * FdLibm.Sin(((ts_2536 * 5D) + ph_2537))))), ((V)((0.05 * FdLibm.Sin((ts_2536 * 9D))))), bl_2546.Get(0), bl_2546.Get(1));
} else {
V up_2557 = default;
double hp_2558 = 0;
up_2557 = (holds_2547 is var _t2559 && Truthy(_t2559) ? _t2559 : catching_2548);
hp_2558 = System.Math.Abs(FdLibm.Sin(((ts_2536 * 6D) + ph_2537)));
Ep_2549 = Lit(ref _sh[63], _ln[63], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2558))), ((V)(((-0.04) * hp_2558))), ((V)((Truthy(up_2557) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2536 * 5D) + ph_2537))))))), ((V)((Truthy(up_2557) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2536 * 5D) + ph_2537))))))), bl_2546.Get(0), bl_2546.Get(1));
}
if (SEqN(LV_2349, 0D)) {
Er_2550 = Lit(ref _sh[64], _ln[64], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2543, lookY_2544, ((V)((Truthy(GetC(fr_2531, "in", ref _ic2555[673])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2531, "in", ref _ic2555[674])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2536 * 7D) + ph_2537))))))), ((V)((Truthy(holds_2547) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2536 * 13D) + ph_2537))))))), ((V)((Truthy(holds_2547) ? 172D : (Truthy(GetC(fr_2531, "in", ref _ic2555[675])) ? (165D - (22D * FdLibm.Sin(((ts_2536 * 13D) + ph_2537)))) : 118D)))));
} else {
if (SEqN(LV_2349, 1D)) {
double tr_2560 = 0;
tr_2560 = FdLibm.Sin(((ts_2536 * 46D) + ph_2537));
Er_2550 = Lit(ref _sh[65], _ln[65], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2543, lookY_2544, ((V)((Truthy(GetC(fr_2531, "in", ref _ic2555[676])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2560))), ((V)(((Truthy(GetC(fr_2531, "in", ref _ic2555[677])) ? 0D : (7D * ToNum(sd_2538))) + (1.5 * tr_2560)))));
if (Truthy(up_2545)) {
Object_assign(Er_2550, up_2545);
OpSetC(Er_2550, "htilt", 0, ((V)((3.5 * tr_2560))), ref _ic2555[678]);
}
if (!(Truthy(GetC(fr_2531, "in", ref _ic2555[679])))) {
dx_2551 = ((ToNum(sd_2538) * 20D) * H2503(ToNum(Call(cl_18, V.Undef, ((V)((tn_2539 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2552 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2539 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2561 = 0;
double jp_2562 = 0;
V go_2563 = default;
fa_2561 = FdLibm.Sin(((ts_2536 * 24D) + ph_2537));
jp_2562 = System.Math.Abs(FdLibm.Sin(((ts_2536 * 10.5) + ph_2537)));
go_2563 = Call(cl_18, V.Undef, ((V)((tn_2539 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2550 = Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2543, ((V)((0.3 * FdLibm.Sin(((ts_2536 * 7D) + ph_2537)))))), lookY_2544, ((V)((Truthy(GetC(fr_2531, "in", ref _ic2555[680])) ? 1D : 0D))), ((V)((165D + (50D * fa_2561)))), ((V)((165D - (50D * fa_2561)))), ((V)(((Truthy(GetC(fr_2531, "in", ref _ic2555[681])) ? 14D : 24D) * jp_2562))), ((V)(((jp_2562 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2562))))), ((V)((9D * FdLibm.Sin(((ts_2536 * 17D) + ph_2537))))), ((V)((16D * fa_2561))), ((V)(((-16D) * fa_2561))));
if (Truthy(up_2545)) {
Object_assign(Er_2550, up_2545, Lit(ref _sh[67], _ln[67], Add(lookX_2543, ((V)((0.12 * FdLibm.Sin(((ts_2536 * 7D) + ph_2537)))))), Add(GetC(up_2545, "htilt", ref _ic2555[682]), ((V)((4D * FdLibm.Sin(((ts_2536 * 17D) + ph_2537))))))));
}
rot_2553 = ((6D * FdLibm.Sin(((ts_2536 * 12D) + ph_2537))) * ToNum(go_2563));
if (!(Truthy(GetC(fr_2531, "in", ref _ic2555[683])))) {
double yt_2564 = 0;
dx_2551 = (ToNum(sd_2538) * ((26D * H2503(ToNum(go_2563))) + ((22D * FdLibm.Sin(((ts_2536 * 6.5) + ph_2537))) * ToNum(go_2563))));
yt_2564 = (((tn_2539 > 0.1) && !(Truthy(committed_2362))) ? (((FdLibm.Cos(((ts_2536 * 6.5) + ph_2537)) * ToNum(sd_2538)) > 0D) ? 55D : (-55D)) : (LtN(sd_2538, 0D) ? 22D : (-22D)));
OpSetC(fr_2531, "yw", 0, ((V)(((yt_2564 - ToNum(GetC(fr_2531, "yw", ref _ic2555[684]))) * (1D - FdLibm.Exp(((-ToNum(dt_2534)) * 10D)))))), ref _ic2555[685]);
InvokeC(GetC(fr_2531, "c", ref _ic2555[687]), "yaw", ref _mc2565[296], GetC(fr_2531, "yw", ref _ic2555[686]));
}
}
}
E_2554 = ((tn_2539 < 0D) ? Ep_2549 : Call(Fn((V _arrowThis2572, int _argc2566, V _a2568, V _a2569, V _a2570, V _a2571, V[] _rest2567) => {
V M_2573 = default;
M_2573 = NewObj(0).V;
{
foreach (V _k2574 in ForInKeys(Ep_2549)) {
V kk_2575 = default;
kk_2575 = _k2574;
SetK(M_2573, kk_2575, ((V)((ToNum(GetK(Ep_2549, kk_2575)) * (1D - ToNum(nw_2540))))));
}
}
{
foreach (V _k2576 in ForInKeys(Er_2550)) {
V kk_2577 = default;
kk_2577 = _k2576;
SetK(M_2573, kk_2577, Add((GetK(M_2573, kk_2577) is var _t2578 && Truthy(_t2578) ? _t2578 : ((V)(0D))), ((V)((ToNum(GetK(Er_2550, kk_2577)) * ToNum(nw_2540))))));
}
}
return M_2573;
return default;
}, 0, "", true), V.Undef));
dx_2551 = (dx_2551 * ToNum(nw_2540));
dy_2552 = (dy_2552 * ToNum(nw_2540));
rot_2553 = (rot_2553 * ToNum(nw_2540));
if (!(Truthy(committed_2362))) {
SetC(fr_2531, "rdx", ((V)(dx_2551)), ref _ic2555[688]);
} else {
dx_2551 = 0D;
}
return Lit(ref _sh[68], _ln[68], E_2554, ((V)(dx_2551)), ((V)(dy_2552)), ((V)(rot_2553)), w_2535);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1964 = Fn((V _self2579, int _argc2580, V _a2582, V _a2583, V _a2584, V _a2585, V[] _rest2581) => {
MC[] _mc2694 = _mc;
IC[] _ic2693 = _ic;
V stg_2586 = default;
V hudEl_2587 = default;
V LS_2588 = default;
V FL_2589 = default;
V FS_2590 = default;
V LAUNCH_2591 = default;
V pinL_2592 = default;
V pinR_2593 = default;
Tup A_2594 = default;
V bubbles_2595 = default;
V bubble_2596 = default;
V fly_2597 = default;
V run_2598 = default;
if (_self2579.IsNullish) _self2579 = GlobalV;
bubble_2596 = Fn((V _self2599, int _argc2600, V x_2606, V y_2607, V txt_2608, V _a2605, V[] _rest2601) => {
MC[] _mc2613 = _mc;
IC[] _ic2612 = _ic;
V g_2609 = default;
double w_2610 = 0;
V b_2611 = default;
if (_self2599.IsNullish) _self2599 = GlobalV;
g_2609 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[69], _ln[69], ((V)(0D))), FS_2590);
w_2610 = (26D + (14D * ToNum(GetLen(txt_2608))));
SetC(g_2609, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2610) / 2D)).S("\" y=\"-46\" width=\"").N(w_2610).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2608).S("</text>").End())), ref _ic2612[689]);
b_2611 = Lit(ref _sh[70], _ln[70], g_2609, x_2606, y_2607, tNow_826);
PushC(bubbles_2595, ref _mc2613[297], b_2611);
Call(beep_847, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2595)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2595)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2611;
return default;
}, 3, "bubble", false);
fly_2597 = Fn((V _self2614, int _argc2615, V a_2621, V t_2622, V _a2619, V _a2620, V[] _rest2616) => {
MC[] _mc2633 = _mc;
IC[] _ic2632 = _ic;
double w_2623 = 0;
V c_2624 = default;
double EN_2625 = 0;
V kick_2626 = default;
V x_2627 = default;
V y_2628 = default;
V s_2629 = default;
double r_2630 = 0;
V E_2631 = default;
if (_self2614.IsNullish) _self2614 = GlobalV;
w_2623 = (((ToNum(t_2622) - ToNum(hitAt_1872)) / 1000D) - HSTOP_1884);
c_2624 = GetC(a_2621, "c", ref _ic2632[690]);
if ((w_2623 < U0_1921)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2621, "on", ref _ic2632[691])))) {
SetC(a_2621, "on", ((V)(1D)), ref _ic2632[692]);
InvokeC(FL_2589, "appendChild", ref _mc2633[298], GetC(c_2624, "host", ref _ic2632[693]));
InvokeC(c_2624, "hide", ref _mc2633[299], (false ? V.True : V.False));
InvokeC(c_2624, "yaw", ref _mc2633[300], ((V)(0D)));
InvokeC(c_2624, "depth", ref _mc2633[301], ((V)((LtN(GetC(a_2621, "sd", ref _ic2632[694]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1860, GetC(GetC(a_2621, "fr", ref _ic2632[695]), "ri", ref _ic2632[696])), "setAttribute", ref _mc2633[302], ((V)("opacity")), ((V)(0D)));
}
EN_2625 = (CD_1928 + 0.3);
kick_2626 = Lit(ref _sh[71], _ln[71], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2623 * 19D))), GetC(a_2621, "sd", ref _ic2632[697])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2623 * 19D))), GetC(a_2621, "sd", ref _ic2632[698])))))))));
x_2627 = V.Undef;
y_2628 = V.Undef;
s_2629 = V.Undef;
r_2630 = 0D;
E_2631 = V.Undef;
if ((w_2623 < F0_1922)) {
double p_2634 = 0;
double e_2635 = 0;
p_2634 = ((w_2623 - U0_1921) / (F0_1922 - U0_1921));
e_2635 = (1D - Pow((1D - p_2634), 1.6));
x_2627 = Add(GetC(a_2621, "x0", ref _ic2632[699]), ((V)(((ToNum(GetC(a_2621, "sd", ref _ic2632[700])) * 50D) * p_2634))));
y_2628 = Call(lerp_19, V.Undef, GetC(a_2621, "y0", ref _ic2632[701]), ((V)((-300D))), ((V)(e_2635)));
s_2629 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2634)));
r_2630 = ((ToNum(GetC(a_2621, "sd", ref _ic2632[702])) * 10D) * FdLibm.Sin((p_2634 * System.Math.PI)));
E_2631 = Object_assign(Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2623 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2623 * 16D))))))), kick_2626);
} else {
if ((w_2623 < F1_1923)) {
double p_2636 = 0;
p_2636 = ((w_2623 - F0_1922) / (F1_1923 - F0_1922));
x_2627 = Call(lerp_19, V.Undef, Add(GetC(a_2621, "x0", ref _ic2632[703]), ((V)((ToNum(GetC(a_2621, "sd", ref _ic2632[704])) * 50D)))), Add(GetC(a_2621, "xE", ref _ic2632[705]), ((V)((ToNum(GetC(a_2621, "sd", ref _ic2632[706])) * 10D)))), ((V)(p_2636)));
y_2628 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_740, ((V)(20D))), ((V)(Pow(p_2636, 1.25))));
s_2629 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2636, 1.4))));
r_2630 = (((-ToNum(GetC(a_2621, "sd", ref _ic2632[707]))) * 6D) * p_2636);
E_2631 = Object_assign(Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2626);
} else {
if ((w_2623 < CH_1927)) {
double d_2637 = 0;
double im_2638 = 0;
d_2637 = (w_2623 - F1_1923);
im_2638 = (FdLibm.Exp(((-d_2637) * 12D)) * FdLibm.Cos((d_2637 * 38D)));
x_2627 = Add(GetC(a_2621, "xE", ref _ic2632[708]), ((V)((ToNum(GetC(a_2621, "sd", ref _ic2632[709])) * 10D))));
y_2628 = Add(Add(H_740, ((V)(20D))), ((V)((10D * d_2637))));
s_2629 = ((V)((430D + (14D * im_2638))));
r_2630 = ((-ToNum(GetC(a_2621, "sd", ref _ic2632[710]))) * 6D);
E_2631 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)((0.26 + (0.12 * im_2638)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2623 < (CD_1928 + 0.1))) {
double p_2639 = 0;
p_2639 = ((w_2623 - CH_1927) / (CD_1928 - CH_1927));
x_2627 = Add(GetC(a_2621, "xE", ref _ic2632[711]), ((V)((ToNum(GetC(a_2621, "sd", ref _ic2632[712])) * 10D))));
y_2628 = Add(Add(H_740, ((V)(24D))), ((V)((ToNum(Add(H_740, ((V)(480D)))) * Pow(p_2639, 1.8)))));
s_2629 = ((V)(430D));
r_2630 = (ToNum(GetC(a_2621, "sd", ref _ic2632[713])) * ((-6D) + (14D * p_2639)));
E_2631 = Lit(ref _sh[75], _ln[75], ((V)(1D)), ((V)((0.24 - (0.1 * p_2639)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2639)))), ((V)((100D + (40D * p_2639)))));
} else {
if ((w_2623 < EN_2625)) {
InvokeC(c_2624, "hide", ref _mc2633[303], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2640 = 0;
V b_2641 = default;
V yE_2642 = default;
e_2640 = (w_2623 - EN_2625);
b_2641 = Call(cl_18, V.Undef, ((V)((e_2640 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2642 = Add(H_740, ((V)(46D)));
InvokeC(c_2624, "hide", ref _mc2633[304], (false ? V.True : V.False));
x_2627 = GetC(a_2621, "xE", ref _ic2632[714]);
s_2629 = ((V)(236D));
if (LtN(b_2641, 1D)) {
y_2628 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_740, ((V)(300D))), yE_2642, ((V)((1D - Pow((1D - ToNum(b_2641)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2641) * System.Math.PI))))));
E_2631 = Lit(ref _sh[76], _ln[76], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2641))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2643 = 0;
double hp_2644 = 0;
h_2643 = (e_2640 - 0.42);
hp_2644 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2643 * 7D))), GetC(a_2621, "sd", ref _ic2632[715])))));
y_2628 = ((V)((ToNum(yE_2642) - (16D * hp_2644))));
E_2631 = Lit(ref _sh[77], _ln[77], ((V)(Max(0D, (1D - (h_2643 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2644 < 0.2) ? 0.1 : ((-0.06) * hp_2644)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2643 * 12D))), GetC(a_2621, "sd", ref _ic2632[716])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2643 * 12D))), GetC(a_2621, "sd", ref _ic2632[717])))))))));
}
if ((!(Truthy(GetC(a_2621, "b", ref _ic2632[718]))) && Ge(((V)(e_2640)), GetC(a_2621, "sayAt", ref _ic2632[719])))) {
SetC(a_2621, "b", Call(bubble_2596, V.Undef, x_2627, ((V)(((ToNum(yE_2642) - (236D * 0.93)) - 8D))), GetC(a_2621, "say", ref _ic2632[720])), ref _ic2632[721]);
}
}
}
}
}
}
InvokeC(c_2624, "pose", ref _mc2633[305], E_2631);
InvokeC(c_2624, "rot", ref _mc2633[306], ((V)(r_2630)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2624, "set", ref _mc2633[307], x_2627, y_2628, s_2629);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2598 = Fn((V _self2645, int _argc2646, V fr_2652, V t_2653, V _a2650, V _a2651, V[] _rest2647) => {
MC[] _mc2672 = _mc;
IC[] _ic2671 = _ic;
double n_2654 = 0;
double w_2655 = 0;
V c_2656 = default;
V sd_2657 = default;
V i_2658 = default;
V X0_2659 = default;
V OUT_2660 = default;
double R1_2661 = 0;
double R2_2662 = 0;
double B0_2663 = 0;
double B1_2664 = 0;
double Y0_2665 = 0;
V legs_2666 = default;
V x_2667 = default;
V y_2668 = default;
V E_2669 = default;
V yaw_2670 = default;
if (_self2645.IsNullish) _self2645 = GlobalV;
n_2654 = ((ToNum(t_2653) - ToNum(noticeAt_1870)) / 1000D);
w_2655 = (((ToNum(t_2653) - ToNum(hitAt_1872)) / 1000D) - HSTOP_1884);
c_2656 = GetC(fr_2652, "c", ref _ic2671[722]);
sd_2657 = GetC(fr_2652, "side", ref _ic2671[723]);
i_2658 = InvokeC(friends_827, "indexOf", ref _mc2672[308], fr_2652);
if ((n_2654 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2652, "wetOn", ((V)(0D)), ref _ic2671[724]);
if ((!(Truthy(GetC(fr_2652, "yelp", ref _ic2671[725]))) && (n_2654 > 0.05))) {
SetC(fr_2652, "yelp", ((V)(1D)), ref _ic2671[726]);
Call(beep_847, V.Undef, ((V)((880D + (140D * ToNum(i_2658))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2658)))), ((V)("pop")));
}
if (SEq(GetC(fr_2652, "hx", ref _ic2671[727]), V.Undef)) {
SetC(fr_2652, "hx", Add(GetC(fr_2652, "x", ref _ic2671[728]), (GetC(fr_2652, "rdx", ref _ic2671[729]) is var _t2673 && Truthy(_t2673) ? _t2673 : ((V)(0D)))), ref _ic2671[730]);
}
X0_2659 = GetC(fr_2652, "hx", ref _ic2671[731]);
OUT_2660 = (LtN(sd_2657, 0D) ? ((V)((-90D))) : Add(W_739, ((V)(90D))));
R1_2661 = 0.5;
R2_2662 = 1.3;
B0_2663 = (CD_1928 + 0.15);
B1_2664 = (B0_2663 + 0.9);
Y0_2665 = (LtN(sd_2657, 0D) ? 22D : (-22D));
legs_2666 = Fn((V _arrowThis2682, int _argc2674, V q_2680, V f_2681, V _a2678, V _a2679, V[] _rest2675) => {
return Lit(ref _sh[78], _ln[78], ((V)((7D * FdLibm.Sin((ToNum(q_2680) * ToNum(f_2681)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2680) * ToNum(f_2681)))))));
}, 2, "", true);
x_2667 = X0_2659;
y_2668 = GetC(fr_2652, "y", ref _ic2671[732]);
E_2669 = V.Undef;
yaw_2670 = V.Undef;
if ((Ge(t_2653, hitAt_1872) && (w_2655 >= B0_2663))) {
InvokeC(c_2656, "hide", ref _mc2672[309], (false ? V.True : V.False));
if ((w_2655 < B1_2664)) {
double a_2683 = 0;
double q_2684 = 0;
a_2683 = ((w_2655 - B0_2663) / (B1_2664 - B0_2663));
q_2684 = (w_2655 - B0_2663);
x_2667 = Call(lerp_19, V.Undef, OUT_2660, X0_2659, ((V)((1D - Pow((1D - a_2683), 2D)))));
y_2668 = ((V)((ToNum(GetC(fr_2652, "y", ref _ic2671[733])) - (8D * System.Math.Abs(FdLibm.Sin((q_2684 * 14D)))))));
yaw_2670 = ((V)(((-ToNum(sd_2657)) * 60D)));
E_2669 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2657)) * 8D)))), Call(legs_2666, V.Undef, ((V)(q_2684)), ((V)(28D))));
} else {
double q_2685 = 0;
q_2685 = (w_2655 - B1_2664);
yaw_2670 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2657)) * 60D))), ((V)(Y0_2665)), Call(cl_18, V.Undef, ((V)((q_2685 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2669 = NewObj(0).V;
Call(laugh_1959, V.Undef, fr_2652, ((V)(q_2685)), E_2669, i_2658);
if (!(Truthy(GetC(fr_2652, "said", ref _ic2671[734])))) {
SetC(fr_2652, "said", ((V)(1D)), ref _ic2671[735]);
Call(bubble_2596, V.Undef, X0_2659, ((V)((ToNum(GetC(fr_2652, "y", ref _ic2671[736])) - 150D))), ((V)((Truthy(i_2658) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2654 < R1_2661)) {
double a_2686 = 0;
V j_2687 = default;
a_2686 = (n_2654 / R1_2661);
j_2687 = Call(cl_18, V.Undef, ((V)((a_2686 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2668 = ((V)((ToNum(GetC(fr_2652, "y", ref _ic2671[737])) - (34D * FdLibm.Sin((ToNum(j_2687) * System.Math.PI))))));
yaw_2670 = Call(lerp_19, V.Undef, ((V)(Y0_2665)), ((V)((ToNum(sd_2657) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2686 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2669 = Object_assign(Lit(ref _sh[80], _ln[80], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2687, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1875, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2654 < R2_2662)) {
double a_2688 = 0;
double q_2689 = 0;
a_2688 = ((n_2654 - R1_2661) / (R2_2662 - R1_2661));
q_2689 = (n_2654 - R1_2661);
x_2667 = Call(lerp_19, V.Undef, X0_2659, OUT_2660, ((V)(((a_2688 * a_2688) * (1.4 - (0.4 * a_2688))))));
y_2668 = ((V)((ToNum(GetC(fr_2652, "y", ref _ic2671[738])) - (9D * System.Math.Abs(FdLibm.Sin((q_2689 * 16D)))))));
yaw_2670 = ((V)((ToNum(sd_2657) * 70D)));
E_2669 = Object_assign(Lit(ref _sh[81], _ln[81], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2689 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2689 * 32D)))))), ((V)((ToNum(sd_2657) * 12D))), ((V)(((-ToNum(sd_2657)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2666, V.Undef, ((V)(q_2689)), ((V)(32D))));
} else {
InvokeC(c_2656, "hide", ref _mc2672[310], (true ? V.True : V.False));
if (Truthy(GetC(c_2656, "I", ref _ic2671[739]))) {
SetC(GetC(c_2656, "I", ref _ic2671[740]), "sqHold", (true ? V.True : V.False), ref _ic2671[741]);
}
SetC(fr_2652, "rx", ((V)(((ToNum(OUT_2660) - ToNum(GetC(fr_2652, "x", ref _ic2671[742]))) - ToNum((GetC(fr_2652, "rdx", ref _ic2671[743]) is var _t2690 && Truthy(_t2690) ? _t2690 : ((V)(0D))))))), ref _ic2671[744]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2656, "I", ref _ic2671[745]) is var _t2691 && !Truthy(_t2691) ? _t2691 : GetC(GetC(c_2656, "I", ref _ic2671[746]), "sqHold", ref _ic2671[747])))) {
SetC(GetC(c_2656, "I", ref _ic2671[748]), "sqHold", (false ? V.True : V.False), ref _ic2671[749]);
}
InvokeC(c_2656, "yaw", ref _mc2672[311], yaw_2670);
InvokeC(c_2656, "pose", ref _mc2672[312], E_2669);
InvokeC(c_2656, "rot", ref _mc2672[313], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2656, "set", ref _mc2672[314], x_2667, y_2668, GetC(fr_2652, "size", ref _ic2671[750]));
SetC(fr_2652, "dx", ((V)((ToNum(x_2667) - ToNum(GetC(fr_2652, "x", ref _ic2671[751]))))), ref _ic2671[752]);
SetC(fr_2652, "rx", ((V)(((ToNum(x_2667) - ToNum(GetC(fr_2652, "x", ref _ic2671[753]))) - ToNum((GetC(fr_2652, "rdx", ref _ic2671[754]) is var _t2692 && Truthy(_t2692) ? _t2692 : ((V)(0D))))))), ref _ic2671[755]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2586 = GetC(GetC(ctx_736, "crl", ref _ic2693[756]), "parentNode", ref _ic2693[757]);
hudEl_2587 = InvokeC(stg_2586, "querySelector", ref _mc2694[315], ((V)(".yg-hud")));
LS_2588 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2589 = InvokeC(GV("document", ref _ic2693[758]), "createElement", ref _mc2694[316], ((V)("div")));
SetC(FL_2589, "className", ((V)("yg-layer yg-crl")), ref _ic2693[759]);
SetC(GetC(FL_2589, "style", ref _ic2693[760]), "cssText", LS_2588, ref _ic2693[761]);
InvokeC(stg_2586, "insertBefore", ref _mc2694[317], FL_2589, hudEl_2587);
FS_2590 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[82], _ln[82], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_739).S(" ").V(H_740).End())), ((V)("none")), LS_2588));
InvokeC(stg_2586, "insertBefore", ref _mc2694[318], FS_2590, hudEl_2587);
LAUNCH_2591 = ((vr_1865 >= 100D) ? V.True : V.False);
pinL_2592 = InvokeC(friends_827, "find", ref _mc2694[319], Fn((V _arrowThis2702, int _argc2695, V f_2701, V _a2698, V _a2699, V _a2700, V[] _rest2696) => {
IC[] _ic2703 = _ic;
return (GetC(f_2701, "in", ref _ic2703[762]) is var _t2704 && !Truthy(_t2704) ? _t2704 : (LtN(GetC(f_2701, "side", ref _ic2703[763]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2593 = InvokeC(friends_827, "find", ref _mc2694[320], Fn((V _arrowThis2712, int _argc2705, V f_2711, V _a2708, V _a2709, V _a2710, V[] _rest2706) => {
IC[] _ic2713 = _ic;
return (GetC(f_2711, "in", ref _ic2713[764]) is var _t2714 && !Truthy(_t2714) ? _t2714 : (GtN(GetC(f_2711, "side", ref _ic2713[765]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2594 = new Tup(Lit(ref _sh[83], _ln[83], GetC(pinL_2592, "c", ref _ic2693[766]), pinL_2592, GetC(pinL_2592, "x", ref _ic2693[767]), GetC(pinL_2592, "y", ref _ic2693[768]), ((V)((ToNum(W_739) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[84], _ln[84], GetC(pinR_2593, "c", ref _ic2693[769]), pinR_2593, GetC(pinR_2593, "x", ref _ic2693[770]), GetC(pinR_2593, "y", ref _ic2693[771]), ((V)((ToNum(W_739) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2595 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2723, int _argc2715, V fr_2721, V t_2722, V _a2719, V _a2720, V[] _rest2716) => {
IC[] _ic2724 = _ic;
return (LAUNCH_2591 is var _t2725 && !Truthy(_t2725) ? _t2725 : (SEq(fr_2721, pinL_2592) ? Call(fly_2597, V.Undef, A_2594.Get(0), t_2722) : (SEq(fr_2721, pinR_2593) ? Call(fly_2597, V.Undef, A_2594.Get(1), t_2722) : (!(Truthy(GetC(fr_2721, "in", ref _ic2724[772]))) ? Call(run_2598, V.Undef, fr_2721, t_2722) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2726, int _argc2727, V _a2729, V _a2730, V _a2731, V _a2732, V[] _rest2728) => {
IC[] _ic2733 = _ic;
if (_self2726.IsNullish) _self2726 = GlobalV;
if (Truthy(LAUNCH_2591)) {
SetC(pinL_2592, "knock", ((V)(0D)), ref _ic2733[773]);
SetC(pinR_2593, "knock", ((V)(0D)), ref _ic2733[774]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2743, int _argc2734, V x_2740, V y_2741, V txt_2742, V _a2739, V[] _rest2735) => {
return Call(bubble_2596, V.Undef, x_2740, y_2741, txt_2742);
}, 3, "say", true)).Put("frame", Fn((V _self2744, int _argc2745, V t_2751, V dt_2752, V _a2749, V _a2750, V[] _rest2746) => {
MC[] _mc2768 = _mc;
IC[] _ic2753 = _ic;
if (_self2744.IsNullish) _self2744 = GlobalV;
SetC(GetC(FL_2589, "style", ref _ic2753[780]), "transform", SetC(GetC(FS_2590, "style", ref _ic2753[778]), "transform", GetC(GetC(GetC(ctx_736, "crl", ref _ic2753[775]), "style", ref _ic2753[776]), "transform", ref _ic2753[777]), ref _ic2753[779]), ref _ic2753[781]);
InvokeC(bubbles_2595, "forEach", ref _mc2768[323], Fn((V _arrowThis2762, int _argc2754, V b_2760, V j_2761, V _a2758, V _a2759, V[] _rest2755) => {
MC[] _mc2767 = _mc;
IC[] _ic2766 = _ic;
double a_2763 = 0;
V p_2764 = default;
double sc_2765 = 0;
a_2763 = ((ToNum(t_2751) - ToNum(GetC(b_2760, "t0", ref _ic2766[782]))) / 1000D);
p_2764 = Call(cl_18, V.Undef, ((V)((a_2763 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2765 = (LtN(p_2764, 1D) ? ((0.3 + (0.7 * ToNum(p_2764))) + (0.25 * FdLibm.Sin((ToNum(p_2764) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2760, "g", ref _ic2766[783]), "setAttribute", ref _mc2767[321], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2763 / 0.08))))));
InvokeC(GetC(b_2760, "g", ref _ic2766[786]), "setAttribute", ref _mc2767[322], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2760, "x", ref _ic2766[784]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2760, "y", ref _ic2766[785])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2763 * 4D))), j_2761))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2765)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1965 = Fn((V _self2769, int _argc2770, V t_2776, V _a2773, V _a2774, V _a2775, V[] _rest2771) => {
MC[] _mc2777 = _mc;
IC[] _ic2778 = _ic;
if (_self2769.IsNullish) _self2769 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2777[324]);
if (GtN(k_1833, 0.5)) {
Call(GV("setTimeout", ref _ic2778[789]), V.Undef, GetC(SFX_21, "splash", ref _ic2778[788]), ((V)(120D)));
}
if (GtN(k_1833, 0.85)) {
Call(GV("setTimeout", ref _ic2778[792]), V.Undef, GetC(SFX_21, "splash", ref _ic2778[791]), ((V)(260D)));
}
SetC(st_832, "shake", ((V)((3D + (26D * ToNum(k_1833))))), ref _ic2778[793]);
Invoke(ctx_736, "burst", ((V)(LX_1844)), ((V)((WY_1843 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1833)))))), Lit(ref _sh[85], _ln[85], ((V)((200D + (520D * ToNum(k_1833))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1833))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1833)))))));
Invoke(ctx_736, "burst", ((V)(LX_1844)), ((V)(WY_1843)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1833)))))), Lit(ref _sh[86], _ln[86], ((V)((100D + (150D * ToNum(k_1833))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_827, "forEach", ref _mc2777[327], Fn((V _arrowThis2787, int _argc2779, V fr_2785, V i_2786, V _a2783, V _a2784, V[] _rest2780) => {
IC[] _ic2792 = _ic;
double tx_2788 = 0;
double ty_2789 = 0;
V reach_2790 = default;
double T_2791 = 0;
tx_2788 = (ToNum(GetC(fr_2785, "x", ref _ic2792[794])) - LX_1844);
ty_2789 = ((ToNum(GetC(fr_2785, "y", ref _ic2792[795])) - 60D) - WY_1843);
reach_2790 = (Truthy(GetC(fr_2785, "in", ref _ic2792[796])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1833) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2791 = (0.42 + (System.Math.Abs(tx_2788) / 1400D));
if ((GtN(reach_2790, 0D) && (CV_1889 < 1D))) {
{
double j_2793 = 0;
double n_2794 = 0;
j_2793 = 0D;
n_2794 = Round((5D + (16D * ToNum(reach_2790))));
while (true) {
if (!((j_2793 < n_2794))) break;
double Tj_2796 = 0;
double ex_2797 = 0;
double ey_2798 = 0;
double vx_2799 = 0;
double vy_2800 = 0;
Tj_2796 = (T_2791 * (0.92 + (ToNum(Call(Rq_1895, V.Undef)) * 0.16)));
ex_2797 = (tx_2788 + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 50D));
ey_2798 = (ty_2789 + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 50D));
vx_2799 = (ex_2797 / Tj_2796);
vy_2800 = ((ey_2798 - (((0.5 * 900D) * Tj_2796) * Tj_2796)) / Tj_2796);
Call(spawn_1907, V.Undef, ((V)((LX_1844 + (Sign(tx_2788) * 14D)))), ((V)((WY_1843 - 8D))), ((V)(vx_2799)), ((V)(vy_2800)), ((V)((3D + (ToNum(Call(Rq_1895, V.Undef)) * (2D + (4D * ToNum(k_1833))))))), ((V)(((WY_1843 + ey_2798) + 4D))), ((V)(1D)));
j_2793++;
}
}
}
SetC(fr_2785, "hitAt", Add(Add(t_2776, ((V)((HSTOP_1884 * 1000D)))), ((V)((Truthy(GetC(fr_2785, "in", ref _ic2792[797])) ? 120D : ((CV_1889 >= 1D) ? ((CR1_1925 - 0.06) * 1000D) : (T_2791 * 1000D)))))), ref _ic2792[798]);
SetC(fr_2785, "knock", ((Truthy(GetC(fr_2785, "in", ref _ic2792[799])) ? GeN(k_1833, 0.5) : GeN(k_1833, 0.7)) ? V.True : V.False), ref _ic2792[800]);
SetC(fr_2785, "wetOn", (GetC(fr_2785, "in", ref _ic2792[801]) is var _t2801 && Truthy(_t2801) ? _t2801 : (GeN(k_1833, 0.3) ? V.True : V.False)), ref _ic2792[802]);
Call(GV("setTimeout", ref _ic2792[811]), V.Undef, Fn((V _arrowThis2819, int _argc2813, V _a2815, V _a2816, V _a2817, V _a2818, V[] _rest2814) => {
MC[] _mc2823 = _mc;
IC[] _ic2820 = _ic;
if (Truthy(((GetC(fr_2785, "wetOn", ref _ic2820[807]) is var _t2821 && !Truthy(_t2821) ? _t2821 : GetC(fr_2785, "knock", ref _ic2820[808])) is var _t2822 && !Truthy(_t2822) ? _t2822 : (!(Truthy(GetC(fr_2785, "in", ref _ic2820[809]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2823[326]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2785, "hitAt", ref _ic2792[810])) - ToNum(t_2776))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2778[812]), V.Undef, Fn((V _arrowThis2838, int _argc2832, V _a2834, V _a2835, V _a2836, V _a2837, V[] _rest2833) => {
MC[] _mc2839 = _mc;
Invoke(ctx_736, "toast", tr_1835.Get(1), ((V)((ToNum(W_739) / 2D))), ((V)(70D)), tr_1835.Get(2), (true ? V.True : V.False));
Invoke(ctx_736, "add", ((V)(pts_1836)), ((V)((ToNum(W_739) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1836).End())), tr_1835.Get(2));
if (GtN(k_1833, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2839[329]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1833 = SetC(st_832, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_832, "lipV", ref _ic2840[813])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2840[814]);
v_1834 = GetC(st_832, "lipV", ref _ic2840[815]);
tr_1835 = CallT(tierOf_64, V.Undef, v_1834);
pts_1836 = (Round(ToNum(v_1834)) * 10D);
PX_1837 = 390D;
PY_1838 = 244D;
RX_1839 = 186D;
RY_1840 = 44D;
TB_1841 = 19D;
IR_1842 = 24D;
WY_1843 = (PY_1838 + 9D);
LX_1844 = 370D;
ell_1845 = Fn((V _arrowThis2852, int _argc2841, V cx_2847, V cy_2848, V rx_2849, V ry_2850, V[] _rest2842) => {
V a_2851 = default;
a_2851 = (_argc2841 > 4 ? _rest2842[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2847)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2848)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2849)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2850)).S("\" ").V(a_2851).S("/>").End()));
}, 5, "", true);
b_1846 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1846.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2867[330], Fn((V _arrowThis2866, int _argc2853, V _a2855, V _a2856, V _a2857, V _a2858, V[] _rest2854) => {
V x_2861 = default;
V y_2863 = default;
V s_2865 = default;
{ V _t2859 = ListOf(_a2855);
{ V _t2860 = GetIdx(_t2859, 0D);
x_2861 = _t2860; }
{ V _t2862 = GetIdx(_t2859, 1D);
y_2863 = _t2862; }
{ V _t2864 = GetIdx(_t2859, 2D);
s_2865 = _t2864; }
}
b_1846.S("<g transform=\"translate(").V(x_2861).S(" ").V(y_2863).S(") scale(").V(s_2865).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2867[331], Fn((V _arrowThis2879, int _argc2868, V _a2870, V _a2871, V _a2872, V _a2873, V[] _rest2869) => {
V x_2876 = default;
V s_2878 = default;
{ V _t2874 = ListOf(_a2870);
{ V _t2875 = GetIdx(_t2874, 0D);
x_2876 = _t2875; }
{ V _t2877 = GetIdx(_t2874, 1D);
s_2878 = _t2877; }
}
b_1846.S("<g transform=\"translate(").V(x_2876).S(" 196) scale(").V(s_2878).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1846.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2880 = 0;
x_2880 = (-10D);
while (true) {
if (!(Lt(((V)(x_2880)), Add(W_739, ((V)(20D)))))) break;
b_1846.S("<path d=\"M").N(x_2880).S(" 210V164L").N((x_2880 + 7D)).S(" 156L").N((x_2880 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2880 = (x_2880 + 20D);
}
}
b_1846.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").N((ToNum(H_740) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2882 = 0;
i_2882 = 0D;
while (true) {
if (!((i_2882 < 9D))) break;
b_1846.S("<path d=\"M").N(((i_2882 * 100D) - 60D)).S(" ").V(Add(H_740, ((V)(10D)))).S("L").N(((i_2882 * 100D) + 10D)).S(" 206H").N(((i_2882 * 100D) + 50D)).S("L").N(((i_2882 * 100D) - 10D)).S(" ").V(Add(H_740, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2882++;
}
}
R_1847 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2884 = 0;
i_2884 = 0D;
while (true) {
if (!((i_2884 < 70D))) break;
double x_2886 = 0;
double y_2887 = 0;
double q_2888 = 0;
x_2886 = (ToNum(Call(R_1847, V.Undef)) * ToNum(W_739));
y_2887 = (212D + (ToNum(Call(R_1847, V.Undef)) * (ToNum(H_740) - 212D)));
q_2888 = (0.7 + ((y_2887 - 206D) / 150D));
b_1846.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2886 - (3D * q_2888)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2887)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2888))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2888))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2888))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2888))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2888))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2888))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2888))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2888))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2884++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2867[332], Fn((V _arrowThis2901, int _argc2889, V _a2891, V i_2895, V _a2893, V _a2894, V[] _rest2890) => {
V x_2898 = default;
V y_2900 = default;
{ V _t2896 = ListOf(_a2891);
{ V _t2897 = GetIdx(_t2896, 0D);
x_2898 = _t2897; }
{ V _t2899 = GetIdx(_t2896, 1D);
y_2900 = _t2899; }
}
{
double j_2902 = 0;
j_2902 = 0D;
while (true) {
if (!((j_2902 < 6D))) break;
double fx_2904 = 0;
double fy_2905 = 0;
fx_2904 = (ToNum(Add(x_2898, ((V)((j_2902 * 9D))))) - 22D);
fy_2905 = ((ToNum(y_2900) - 6D) - ((j_2902 % 2D) * 5D));
b_1846.S("<path d=\"M").N(fx_2904).S(" ").V(Add(y_2900, ((V)(2D)))).S("V").N(fy_2905).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2904).S("\" cy=\"").N(fy_2905).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2895, ((V)(j_2902)))) % 5D))).S("\"/>");
j_2902++;
}
}
return default;
}, 2, "", true));
b_1846.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1846.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1846.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1846.S("<g id=\"ygpFlood\"></g>");
b_1846.V(Call(ell_1845, V.Undef, ((V)((PX_1837 + 6D))), ((V)(((PY_1838 + (3D * TB_1841)) + 6D))), ((V)((RX_1839 + 18D))), ((V)((RY_1840 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1846.S("<path d=\"M").N((PX_1837 - RX_1839)).S(" ").N(PY_1838).S("A").N(RX_1839).S(" ").N(RY_1840).S(" 0 1 1 ").N((PX_1837 + RX_1839)).S(" ").N(PY_1838).S("A").N(RX_1839).S(" ").N(RY_1840).S(" 0 1 1 ").N((PX_1837 - RX_1839)).S(" ").N(PY_1838).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1845, V.Undef, ((V)(PX_1837)), ((V)((PY_1838 - 3D))), ((V)((RX_1839 - 9D))), ((V)((RY_1840 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1846.V(Call(ell_1845, V.Undef, ((V)(PX_1837)), ((V)((PY_1838 + 2D))), ((V)((RX_1839 - IR_1842))), ((V)((RY_1840 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1848 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1848, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1845, V.Undef, ((V)(PX_1837)), ((V)(WY_1843)), ((V)(((RX_1839 - IR_1842) - 3D))), ((V)((RY_1840 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2867[333], Fn((V _arrowThis2918, int _argc2906, V _a2908, V i_2912, V _a2910, V _a2911, V[] _rest2907) => {
V x_2915 = default;
V y_2917 = default;
{ V _t2913 = ListOf(_a2908);
{ V _t2914 = GetIdx(_t2913, 0D);
x_2915 = _t2914; }
{ V _t2916 = GetIdx(_t2913, 1D);
y_2917 = _t2916; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1837)), x_2915)) - 16D)).S(" ").V(Add(((V)(WY_1843)), y_2917)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2912) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2867[334], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1837 + 60D)).S(" ").N((WY_1843 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1837 - 90D)).S(" ").N((WY_1843 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2840[816]);
duck_1849 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1850 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1851 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1837 - 112D)).S(" ").N((WY_1843 + 2D)).S(")").End()))));
ballG_1852 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1837 + 122D)).S(" ").N((WY_1843 + 2D)).S(")").End()))));
SetC(duckG_1851, "innerHTML", duck_1849, ref _ic2840[817]);
SetC(ballG_1852, "innerHTML", ballS_1850, ref _ic2840[818]);
SetC(scB_756, "innerHTML", ((V)(b_1846.Str)), ref _ic2840[819]);
waterW_1853 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[89], _ln[89], ((V)("url(#ygpOp)"))));
{
V oc_2919 = default;
oc_2919 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[90], _ln[90], ((V)("ygpOp"))), scB_756);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[91], _ln[91], ((V)(PX_1837)), ((V)((PY_1838 + 2D))), ((V)((RX_1839 - IR_1842))), ((V)((RY_1840 - 7D)))), oc_2919);
InvokeC(scB_756, "appendChild", ref _mc2867[335], waterW_1853);
InvokeC(waterW_1853, "appendChild", ref _mc2867[336], water_1848);
}
flood_1854 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[92], _ln[92], ((V)(PX_1837)), ((V)(((PY_1838 + (3D * TB_1841)) + 16D))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_756, "querySelector", ref _mc2867[337], ((V)("#ygpFlood"))));
YW_1855 = (WY_1843 + 2D);
splG_1856 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
wc_1857 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[93], _ln[93], ((V)("ygpWc"))), scF_764);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[94], _ln[94], ((V)((-20D))), ((V)(YW_1855)), Add(W_739, ((V)(40D))), H_740), wc_1857);
waterF_1858 = InvokeC(water_1848, "cloneNode", ref _mc2867[338], (true ? V.True : V.False));
InvokeC(waterF_1858, "setAttribute", ref _mc2867[339], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_764, "appendChild", ref _mc2867[340], waterF_1858);
ringG_1859 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
rings_1860 = InvokeC(Arr(((V)(LX_1844)), ((V)(506D)), ((V)(274D))), "map", ref _mc2867[341], Fn((V _arrowThis2927, int _argc2920, V x_2926, V _a2923, V _a2924, V _a2925, V[] _rest2921) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[95], _ln[95], x_2926, ((V)((YW_1855 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1859);
}, 1, "", true));
InvokeC(scF_764, "appendChild", ref _mc2867[342], duckG_1851);
InvokeC(scF_764, "appendChild", ref _mc2867[343], ballG_1852);
front_1861 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
spillG_1862 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
f_1863 = new JsStrBuf("");
f_1863.S("<path d=\"M").N((PX_1837 - RX_1839)).S(" ").N(PY_1838).S("A").N(RX_1839).S(" ").N(RY_1840).S(" 0 0 0 ").N((PX_1837 + RX_1839)).S(" ").N(PY_1838).S("L").N(((PX_1837 + RX_1839) - IR_1842)).S(" ").N((PY_1838 + 2D)).S("A").N((RX_1839 - IR_1842)).S(" ").N((RY_1840 - 7D)).S(" 0 0 1 ").N(((PX_1837 - RX_1839) + IR_1842)).S(" ").N((PY_1838 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1863.S("<path d=\"M").N(((PX_1837 - RX_1839) + 8D)).S(" ").N((PY_1838 + 6D)).S("A").N((RX_1839 - 8D)).S(" ").N((RY_1840 - 2D)).S(" 0 0 0 ").N(((PX_1837 + RX_1839) - 8D)).S(" ").N((PY_1838 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2867[344], Fn((V _arrowThis2939, int _argc2928, V _a2930, V _a2931, V _a2932, V _a2933, V[] _rest2929) => {
double yt_2940 = 0;
double yb_2941 = 0;
V c_2936 = default;
V j_2938 = default;
{ V _t2934 = ListOf(_a2930);
{ V _t2935 = GetIdx(_t2934, 0D);
c_2936 = _t2935; }
{ V _t2937 = GetIdx(_t2934, 1D);
j_2938 = _t2937; }
}
yt_2940 = ((PY_1838 + 4D) + (ToNum(j_2938) * TB_1841));
yb_2941 = (yt_2940 + TB_1841);
f_1863.S("<path d=\"M").N((PX_1837 - RX_1839)).S(" ").N(yt_2940).S("A").N(RX_1839).S(" ").N(RY_1840).S(" 0 0 0 ").N((PX_1837 + RX_1839)).S(" ").N(yt_2940).S("L").N((PX_1837 + RX_1839)).S(" ").N(yb_2941).S("A").N(RX_1839).S(" ").N(RY_1840).S(" 0 0 1 ").N((PX_1837 - RX_1839)).S(" ").N(yb_2941).S("Z\" fill=\"").V(c_2936).S("\" stroke=\"").S((SEqN(j_2938, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1837 - RX_1839)).S("\" cy=\"").N((yt_2940 + (TB_1841 / 2D))).S("\" r=\"").N((TB_1841 / 2D)).S("\" fill=\"").V(c_2936).S("\"/><circle cx=\"").N((PX_1837 + RX_1839)).S("\" cy=\"").N((yt_2940 + (TB_1841 / 2D))).S("\" r=\"").N((TB_1841 / 2D)).S("\" fill=\"").V(c_2936).S("\"/>").S("<path d=\"M").N(((PX_1837 - RX_1839) + 12D)).S(" ").N((yt_2940 + 5D)).S("A").N((RX_1839 - 12D)).S(" ").N(RY_1840).S(" 0 0 0 ").N(((PX_1837 + RX_1839) - 12D)).S(" ").N((yt_2940 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2938, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2867[345], Fn((V _arrowThis2950, int _argc2942, V u_2948, V i_2949, V _a2946, V _a2947, V[] _rest2943) => {
double x_2951 = 0;
double y_2952 = 0;
double sc_2953 = 0;
x_2951 = (PX_1837 + ((ToNum(u_2948) * RX_1839) * 0.92));
y_2952 = (((PY_1838 + 4D) + (TB_1841 * 1.5)) + ((RY_1840 * System.Math.Sqrt((1D - ((ToNum(u_2948) * ToNum(u_2948)) * 0.85)))) * 0.98));
sc_2953 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2948) * ToNum(u_2948)) * 0.7))));
f_1863.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2951)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2952)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2953)))).S(")\">").S((NumTruthy((ToNum(i_2949) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1863.S("<circle cx=\"").N((PX_1837 + (RX_1839 * 0.7))).S("\" cy=\"").N((((PY_1838 + 4D) + (TB_1841 * 0.5)) + (RY_1840 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1861, "innerHTML", ((V)(f_1863.Str)), ref _ic2840[820]);
spots_1864 = Arr(Lit(ref _sh[96], _ln[96], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[97], _ln[97], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[98], _ln[98], ((V)(506D)), ((V)((WY_1843 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[99], _ln[99], ((V)(274D)), ((V)((WY_1843 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_827, "forEach", ref _mc2867[346], Fn((V _arrowThis2962, int _argc2954, V fr_2960, V i_2961, V _a2958, V _a2959, V[] _rest2955) => {
return Object_assign(fr_2960, GetK(spots_1864, i_2961), Lit(ref _sh[100], _ln[100], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_827, "forEach", ref _mc2867[352], Fn((V _arrowThis2970, int _argc2963, V fr_2969, V _a2966, V _a2967, V _a2968, V[] _rest2964) => {
MC[] _mc2972 = _mc;
IC[] _ic2971 = _ic;
InvokeC(GetC(fr_2969, "c", ref _ic2971[821]), "hide", ref _mc2972[347], (false ? V.True : V.False));
InvokeC(GetC(fr_2969, "c", ref _ic2971[824]), "yaw", ref _mc2972[348], ((V)((Truthy(GetC(fr_2969, "in", ref _ic2971[823])) ? 0D : (LtN(GetC(fr_2969, "side", ref _ic2971[822]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2969, "c", ref _ic2971[828]), "set", ref _mc2972[349], GetC(fr_2969, "x", ref _ic2971[825]), GetC(fr_2969, "y", ref _ic2971[826]), GetC(fr_2969, "size", ref _ic2971[827]));
InvokeC(GetC(fr_2969, "c", ref _ic2971[829]), "depth", ref _mc2972[350], ((V)(0D)));
InvokeC(GetC(fr_2969, "c", ref _ic2971[830]), "play", ref _mc2972[351], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_820, "yaw", ref _mc2867[353], ((V)(0D)));
InvokeC(me_820, "rot", ref _mc2867[354], ((V)(0D)));
InvokeC(me_820, "depth", ref _mc2867[355], ((V)(0D)));
InvokeC(me_820, "hide", ref _mc2867[356], (false ? V.True : V.False));
InvokeC(me_820, "play", ref _mc2867[357], ((V)("idle")));
InvokeC(GetI(rings_1860, 1), "setAttribute", ref _mc2867[358], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1860, 2), "setAttribute", ref _mc2867[359], ((V)("opacity")), ((V)(0.85)));
vr_1865 = Round(ToNum(v_1834));
LV_1866 = ((vr_1865 >= 100D) ? 2D : ((vr_1865 >= 80D) ? 1D : 0D));
BIG_1867 = ((vr_1865 >= 90D) ? V.True : V.False);
PLAY_1868 = 1300D;
T0p_1869 = tNow_826;
noticeAt_1870 = Add(T0p_1869, ((V)(PLAY_1868)));
fallAt_1871 = Add(noticeAt_1870, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1866));
hitAt_1872 = Add(fallAt_1871, ((V)(560D)));
FX0_1873 = (Truthy(BIG_1867) ? (LX_1844 - 330D) : LX_1844);
meXA_1874 = Fn((V _arrowThis2980, int _argc2973, V t_2979, V _a2976, V _a2977, V _a2978, V[] _rest2974) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1873)), ((V)(LX_1844)), Call(cl_18, V.Undef, ((V)(((ToNum(t_2979) - ToNum(fallAt_1871)) / (ToNum(hitAt_1872) - ToNum(fallAt_1871))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1875 = Fn((V _arrowThis2989, int _argc2981, V lx_2987, V ly_2988, V _a2985, V _a2986, V[] _rest2982) => {
return Lit(ref _sh[101], _ln[101], lx_2987, ly_2988, ((V)((0.45 * ToNum(lx_2987)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2988)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2988)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1876 = Lit(ref _sh[102], _ln[102], Arr(), Arr(), Arr(), Arr());
pre_1877 = Call(preScene_1963, V.Undef, ((V)(LV_1866)));
BIGs_1878 = (Truthy(BIG_1867) ? Call(bigScene_1964, V.Undef) : V.Null);
hit_1879 = (false ? V.True : V.False);
WO_1880 = ((V)("#1a5fb0"));
WB_1881 = ((V)("#46aef0"));
WL_1882 = ((V)("#a6e3ff"));
km_1883 = Min(ToNum(k_1833), 1.1);
HSTOP_1884 = (0.06 + (0.06 * km_1883));
H1_1885 = (26D + (130D * km_1883));
R1_1886 = (30D + (92D * Min(ToNum(k_1833), 1.05)));
H2_1887 = (LtN(k_1833, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1833), 1.15))));
WC_1888 = (20D + (34D * km_1883));
CV_1889 = ((Round(ToNum(v_1834)) >= 90D) ? 1D : 0D);
LENS_1890 = (((CV_1889 <= 0D) && (Round(ToNum(v_1834)) >= 80D)) ? V.True : V.False);
T2_1891 = 0.16;
HOLD_1892 = (((T2_1891 + 0.42) + 0.16) + ((CV_1889 >= 1D) ? (0.78 + (0.08 * km_1883)) : ((CV_1889 > 0D) ? 0.25 : 0D)));
T3_1893 = (HOLD_1892 + ((CV_1889 >= 1D) ? 0.22 : 0.3));
POP_1894 = (((H2_1887 > 0D) ? (T3_1893 + 0.52) : 0.45) + HSTOP_1884);
Rq_1895 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1896 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1856);
backG_1897 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1856);
colG_1898 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1856);
frontG_1899 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1856);
dropG_1900 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
foam_1901 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[103], _ln[103], ((V)("#ffffff")), WL_1882, ((V)(1.5)), ((V)(0D))), ringL_1896);
foamPatch_1902 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[104], _ln[104], ((V)(LX_1844)), ((V)((WY_1843 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("#ffffff")), ((V)(0D))), ringL_1896);
{
JsStrBuf d_2990 = null;
d_2990 = JsStrBuf.Local("");
{
double i_2991 = 0;
i_2991 = 0D;
while (true) {
if (!((i_2991 < 16D))) break;
double a_2993 = 0;
double r_2994 = 0;
a_2993 = ((i_2991 / 16D) * ToNum(TAU_22));
r_2994 = (NumTruthy((i_2991 % 2D)) ? 0.62 : 1D);
d_2990.S((NumTruthy(i_2991) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2993) * r_2994) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2993) * r_2994) * 26D)))));
i_2991++;
}
}
InvokeC(foam_1901, "setAttribute", ref _mc2867[360], ((V)("d")), ((V)(string.Concat(d_2990.Str, "Z"))));
}
srings_1903 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2867[361], Fn((V _arrowThis3002, int _argc2995, V d0_3001, V _a2998, V _a2999, V _a3000, V[] _rest2996) => {
return Lit(ref _sh[106], _ln[106], d0_3001, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[105], _ln[105], ((V)(LX_1844)), ((V)((WY_1843 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), ringL_1896));
}, 1, "", true));
minis_1904 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[831]), V.Undef, ((V)(12D)))).V, "map", ref _mc2867[362], Fn((V _arrowThis3009, int _argc3003, V _a3005, V _a3006, V _a3007, V _a3008, V[] _rest3004) => {
return Lit(ref _sh[108], _ln[108], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(0D))), ringL_1896), ((V)((-9D))));
}, 0, "", true));
splats_1905 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[832]), V.Undef, ((V)(12D)))).V, "map", ref _mc2867[363], Fn((V _arrowThis3016, int _argc3010, V _a3012, V _a3013, V _a3014, V _a3015, V[] _rest3011) => {
return Lit(ref _sh[110], _ln[110], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[109], _ln[109], ((V)(1D)), ((V)(1D)), WL_1882, WB_1881, ((V)(1.2)), ((V)(0D))), ringL_1896), ((V)((-9D))));
}, 0, "", true));
drops_1906 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[834]), V.Undef, ((V)(Round((30D + (110D * km_1883))))))).V, "map", ref _mc2867[364], Fn((V _arrowThis3023, int _argc3017, V _a3019, V _a3020, V _a3021, V _a3022, V[] _rest3018) => {
IC[] _ic3025 = _ic;
V g_3024 = default;
g_3024 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[111], _ln[111], ((V)("display:none"))), dropG_1900);
SetC(g_3024, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1881).S("\" stroke=\"").V(WO_1880).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3025[833]);
return Lit(ref _sh[112], _ln[112], g_3024, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1907 = Fn((V _arrowThis3039, int _argc3026, V x_3032, V y_3033, V vx_3034, V vy_3035, V[] _rest3027) => {
MC[] _mc3051 = _mc;
IC[] _ic3052 = _ic;
V q_3040 = default;
V h_3041 = default;
V r_3036 = default;
V ly_3037 = default;
V ns_3038 = default;
r_3036 = (_argc3026 > 4 ? _rest3027[0] : V.Undef);
ly_3037 = (_argc3026 > 5 ? _rest3027[1] : V.Undef);
ns_3038 = (_argc3026 > 6 ? _rest3027[2] : V.Undef);
q_3040 = InvokeC(drops_1906, "find", ref _mc3051[365], Fn((V _arrowThis3049, int _argc3042, V d_3048, V _a3045, V _a3046, V _a3047, V[] _rest3043) => {
IC[] _ic3050 = _ic;
return (!(Truthy(GetC(d_3048, "on", ref _ic3050[835]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3040))) {
return default;
}
Object_assign(q_3040, Lit(ref _sh[113], _ln[113], ((V)(1D)), x_3032, y_3033, vx_3034, vy_3035, ly_3037, ns_3038));
SetC(GetC(GetC(q_3040, "g", ref _ic3052[836]), "style", ref _ic3052[837]), "display", ((V)("")), ref _ic3052[838]);
InvokeC(GetC(GetC(q_3040, "g", ref _ic3052[839]), "firstChild", ref _ic3052[840]), "setAttribute", ref _mc3051[366], ((V)("r")), Call(r2_20, V.Undef, r_3036));
h_3041 = GetC(GetC(q_3040, "g", ref _ic3052[841]), "lastChild", ref _ic3052[842]);
InvokeC(h_3041, "setAttribute", ref _mc3051[367], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3036) * 0.32)))));
InvokeC(h_3041, "setAttribute", ref _mc3051[368], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3036)) * 0.35)))));
InvokeC(h_3041, "setAttribute", ref _mc3051[369], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3036)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1908 = Fn((V _arrowThis3061, int _argc3053, V x_3059, V y_3060, V _a3057, V _a3058, V[] _rest3054) => {
return (((System.Math.Abs((ToNum(x_3059) - PX_1837)) < ((RX_1839 - IR_1842) - 8D)) && LtN(y_3060, (WY_1843 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1909 = ((V)(0D));
land_1910 = Fn((V _arrowThis3070, int _argc3062, V x_3068, V y_3069, V _a3066, V _a3067, V[] _rest3063) => {
MC[] _mc3082 = _mc;
V L2_3071 = default;
V q_3072 = default;
L2_3071 = (Truthy(Call(inPool_1908, V.Undef, x_3068, y_3069)) ? minis_1904 : splats_1905);
q_3072 = (InvokeC(L2_3071, "find", ref _mc3082[370], Fn((V _arrowThis3080, int _argc3073, V o_3079, V _a3076, V _a3077, V _a3078, V[] _rest3074) => {
IC[] _ic3081 = _ic;
return (((ToNum(su_1909) - ToNum(GetC(o_3079, "t0", ref _ic3081[843]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3083 && Truthy(_t3083) ? _t3083 : GetI(L2_3071, 0));
Object_assign(q_3072, Lit(ref _sh[114], _ln[114], su_1909, x_3068, y_3069));
return default;
}, 2, "", true);
crowns_1911 = InvokeC(Arr(Lit(ref _sh[119], _ln[119], ((V)(0D)), ((V)((H1_1885 * ((CV_1889 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1886)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[120], _ln[120], ((V)(T3_1893)), ((V)((H1_1885 * 0.45))), ((V)((R1_1886 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1887 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2867[371], Fn((V _arrowThis3091, int _argc3084, V c_3090, V _a3087, V _a3088, V _a3089, V[] _rest3085) => {
return Object_assign(c_3090, Lit(ref _sh[118], _ln[118], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], WL_1882, WO_1880, ((V)(2.2)), ((V)("round"))), backG_1897), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], WB_1881, WO_1880, ((V)(2.2)), ((V)("round"))), frontG_1899), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), frontG_1899)));
}, 1, "", true));
colE_1913 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], WB_1881, WO_1880, ((V)(2.4)), ((V)("round"))), colG_1898);
colC_1914 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], WL_1882), colG_1898);
colH_1915 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), colG_1898);
headOut_1916 = 0D;
colD_1917 = Fn((V _arrowThis3103, int _argc3092, V h_3098, V wb_3099, V wn_3100, V rh_3101, V[] _rest3093) => {
V yc_3104 = default;
V yn_3105 = default;
V X_3106 = default;
V Y_3107 = default;
V dx_3102 = default;
dx_3102 = (_argc3092 > 4 ? _rest3093[0] : V.Undef);
rh_3101 = ((V)(Min(ToNum(rh_3101), (ToNum(h_3098) / 2.6))));
yc_3104 = Add(((V)((-ToNum(h_3098)))), rh_3101);
yn_3105 = Add(yc_3104, ((V)((ToNum(rh_3101) * 0.7))));
X_3106 = Fn((V _arrowThis3115, int _argc3108, V x_3114, V _a3111, V _a3112, V _a3113, V[] _rest3109) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1844)), dx_3102), x_3114));
}, 1, "", true);
Y_3107 = Fn((V _arrowThis3123, int _argc3116, V y_3122, V _a3119, V _a3120, V _a3121, V[] _rest3117) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1843)), y_3122));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3106, V.Undef, ((V)((-ToNum(wb_3099)))))).S(" ").V(Call(Y_3107, V.Undef, ((V)(0D)))).S("C").V(Call(X_3106, V.Undef, ((V)(((-ToNum(wb_3099)) * 0.55))))).S(" ").V(Call(Y_3107, V.Undef, ((V)(((-ToNum(h_3098)) * 0.15))))).S(" ").V(Call(X_3106, V.Undef, ((V)((-ToNum(wn_3100)))))).S(" ").V(Call(Y_3107, V.Undef, ((V)(((-ToNum(h_3098)) * 0.42))))).S(" ").V(Call(X_3106, V.Undef, ((V)((-ToNum(wn_3100)))))).S(" ").V(Call(Y_3107, V.Undef, yn_3105)).S("C").V(Call(X_3106, V.Undef, ((V)((-ToNum(wn_3100)))))).S(" ").V(Call(Y_3107, V.Undef, ((V)((ToNum(yn_3105) - (ToNum(rh_3101) * 0.3)))))).S(" ").V(Call(X_3106, V.Undef, ((V)((-ToNum(rh_3101)))))).S(" ").V(Call(Y_3107, V.Undef, Add(yc_3104, ((V)((ToNum(rh_3101) * 0.3)))))).S(" ").V(Call(X_3106, V.Undef, ((V)((-ToNum(rh_3101)))))).S(" ").V(Call(Y_3107, V.Undef, yc_3104)).S("A").V(Call(r2_20, V.Undef, rh_3101)).S(" ").V(Call(r2_20, V.Undef, rh_3101)).S(" 0 0 1 ").V(Call(X_3106, V.Undef, rh_3101)).S(" ").V(Call(Y_3107, V.Undef, yc_3104)).S("C").V(Call(X_3106, V.Undef, rh_3101)).S(" ").V(Call(Y_3107, V.Undef, Add(yc_3104, ((V)((ToNum(rh_3101) * 0.3)))))).S(" ").V(Call(X_3106, V.Undef, wn_3100)).S(" ").V(Call(Y_3107, V.Undef, ((V)((ToNum(yn_3105) - (ToNum(rh_3101) * 0.3)))))).S(" ").V(Call(X_3106, V.Undef, wn_3100)).S(" ").V(Call(Y_3107, V.Undef, yn_3105)).S("C").V(Call(X_3106, V.Undef, wn_3100)).S(" ").V(Call(Y_3107, V.Undef, ((V)(((-ToNum(h_3098)) * 0.42))))).S(" ").V(Call(X_3106, V.Undef, ((V)((ToNum(wb_3099) * 0.55))))).S(" ").V(Call(Y_3107, V.Undef, ((V)(((-ToNum(h_3098)) * 0.15))))).S(" ").V(Call(X_3106, V.Undef, wb_3099)).S(" ").V(Call(Y_3107, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1919 = (GeN(k_1833, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[124], _ln[124], ((V)(0D))), scB_756) : V.Null);
if (Truthy(bow_1919)) {
SetC(bow_1919, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2867[372], Fn((V _arrowThis3132, int _argc3124, V c_3130, V i_3131, V _a3128, V _a3129, V[] _rest3125) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1844 - 300D) + (ToNum(i_3131) * 9D))).S(" ").N((WY_1843 - 10D)).S("A").N((300D - (ToNum(i_3131) * 9D))).S(" ").N((210D - (ToNum(i_3131) * 7D))).S(" 0 0 1 ").N(((LX_1844 + 300D) - (ToNum(i_3131) * 9D))).S(" ").N((WY_1843 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3130).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2867[373], ((V)(""))), ref _ic2840[844]);
}
if (Truthy(bow_1919)) {
InvokeC(scB_756, "insertBefore", ref _mc2867[374], bow_1919, waterW_1853);
}
if (GeN(k_1833, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2867[376], ((V)(0D)), ((V)((GtN(k_1833, 0.7) ? 7D : 4D)))), "forEach", ref _mc2867[377], Fn((V _arrowThis3141, int _argc3133, V u_3139, V i_3140, V _a3137, V _a3138, V[] _rest3134) => {
MC[] _mc3155 = _mc;
IC[] _ic3154 = _ic;
double x_3142 = 0;
double y0_3143 = 0;
V e_3144 = default;
V pd_3145 = default;
x_3142 = (PX_1837 + (ToNum(u_3139) * RX_1839));
y0_3143 = ((PY_1838 + 4D) + ((RY_1840 * System.Math.Sqrt((1D - (ToNum(u_3139) * ToNum(u_3139))))) * 0.95));
e_3144 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], Call(Fn((V _arrowThis3153, int _argc3146, V hw_3152, V _a3149, V _a3150, V _a3151, V[] _rest3147) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_3142 - ToNum(hw_3152)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_3143)))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_3142 - ToNum(hw_3152)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3143 + 22D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((x_3142 - ToNum(hw_3152)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3143 + 40D))), hw_3152))).S("Q").V(Call(r2_20, V.Undef, ((V)(x_3142)))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3143 + 50D))), hw_3152))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(((V)(x_3142)), hw_3152)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3143 + 40D))), hw_3152))).S("Q").V(Call(r2_20, V.Undef, Add(Add(((V)(x_3142)), hw_3152), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3143 + 22D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(x_3142)), hw_3152))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_3143)))).S("Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3140) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D)), ((V)("scale(1 0.01)")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_3142)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_3143)))).S("px").End()))), spillG_1862);
pd_3145 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[126], _ln[126], Call(r2_20, V.Undef, ((V)(x_3142))), Call(r2_20, V.Undef, ((V)((y0_3143 + 50D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.7))), spillG_1862);
PushC(GetC(fx_1876, "spills", ref _ic3154[845]), ref _mc3155[375], Lit(ref _sh[127], _ln[127], e_3144, pd_3145, ((V)((0.12 + (ToNum(i_3140) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_827, "forEach", ref _mc2867[379], Fn((V _arrowThis3163, int _argc3156, V fr_3162, V _a3159, V _a3160, V _a3161, V[] _rest3157) => {
MC[] _mc3165 = _mc;
IC[] _ic3164 = _ic;
SetC(fr_3162, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[128], _ln[128], GetC(fr_3162, "x", ref _ic3164[846]), (Truthy(GetC(fr_3162, "in", ref _ic3164[848])) ? ((V)((-99D))) : Add(GetC(fr_3162, "y", ref _ic3164[847]), ((V)(2D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.75)))), ref _ic3164[849]);
InvokeC(scB_756, "insertBefore", ref _mc3165[378], GetC(fr_3162, "pud", ref _ic3164[850]), waterW_1853);
SetC(fr_3162, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3162, "x", ref _ic3164[851])).S(" ").N((ToNum(GetC(fr_3162, "y", ref _ic3164[852])) - 40D)).S(")").End()))), scF_764), ref _ic3164[853]);
return default;
}, 1, "", true));
U0_1921 = 0.04;
F0_1922 = ((CV_1889 >= 1D) ? 0.72 : 0.66);
F1_1923 = (F0_1922 + ((CV_1889 >= 1D) ? 0.26 : 0.24));
CR0_1924 = U0_1921;
CR1_1925 = F1_1923;
CBR_1926 = (F0_1922 - 0.12);
CH_1927 = (CR1_1925 + ((CV_1889 >= 1D) ? (0.12 + (0.08 * km_1883)) : 0.1));
CD_1928 = (CH_1927 + ((CV_1889 >= 1D) ? 0.55 : 0.5));
CTOP_1929 = (-30D);
cvId_1930 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1895, V.Undef)) * 1000000D))).End()));
cvG_1931 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[130], _ln[130], ((V)("display:none"))), scF_764);
lensG_1932 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
SetC(cvG_1931, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1930).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient><clipPath id=\"").V(cvId_1930).S("c\"><path/></clipPath></defs>").End())), ref _ic2840[854]);
cvClip_1933 = InvokeC(cvG_1931, "querySelector", ref _mc2867[380], ((V)("clipPath path")));
cvBody_1934 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1930).S("g)").End()))), cvG_1931);
cvIn_1935 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[132], _ln[132], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1930).S("c)").End()))), cvG_1931);
cvLight_1936 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)("#a6e3ff")), ((V)(0.35))), cvIn_1935);
cvFoam_1937 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), cvG_1931);
cvEdge_1938 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)("none")), WO_1880, ((V)(3D)), ((V)("round"))), cvG_1931);
cvRim_1939 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], ((V)("none")), ((V)("#ffffff")), ((V)(5D)), ((V)("round")), ((V)("round")), ((V)(0.7))), cvIn_1935);
caus_1940 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[855]), V.Undef, ((V)(((CV_1889 > 0D) ? 7D : 0D))))).V, "map", ref _mc2867[381], Fn((V _arrowThis3172, int _argc3166, V _a3168, V _a3169, V _a3170, V _a3171, V[] _rest3167) => {
return Lit(ref _sh[138], _ln[138], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[137], _ln[137], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1895, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1895, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0.3))), cvIn_1935), ((V)((ToNum(Call(Rq_1895, V.Undef)) * ToNum(W_739)))), ((V)((30D + (ToNum(Call(Rq_1895, V.Undef)) * (ToNum(H_740) - 60D))))), ((V)(((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1941 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[856]), V.Undef, ((V)(((CV_1889 > 0D) ? 16D : 0D))))).V, "map", ref _mc2867[382], Fn((V _arrowThis3179, int _argc3173, V _a3175, V _a3176, V _a3177, V _a3178, V[] _rest3174) => {
return Lit(ref _sh[140], _ln[140], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[139], _ln[139], Call(r2_20, V.Undef, ((V)((2.5 + (ToNum(Call(Rq_1895, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6))), cvIn_1935), ((V)((ToNum(Call(Rq_1895, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * (0.3 + (ToNum(Call(Rq_1895, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1895, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1895, V.Undef)) * 6D))));
}, 0, "", true));
strk_1942 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[857]), V.Undef, ((V)(((CV_1889 > 0D) ? 6D : 0D))))).V, "map", ref _mc2867[383], Fn((V _arrowThis3186, int _argc3180, V _a3182, V _a3183, V _a3184, V _a3185, V[] _rest3181) => {
return Lit(ref _sh[142], _ln[142], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[141], _ln[141], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.45))), cvIn_1935), ((V)((ToNum(Call(Rq_1895, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * ToNum(Call(Rq_1895, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1895, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1943 = 7D;
blg_1944 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[858]), V.Undef, ((V)(nB_1943)))).V, "map", ref _mc2867[384], Fn((V _arrowThis3195, int _argc3187, V __3193, V i_3194, V _a3191, V _a3192, V[] _rest3188) => {
return Lit(ref _sh[143], _ln[143], ((V)((ToNum(Add(Add(i_3194, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 0.3))))) / nB_1943))), ((V)(((0.56 + (ToNum(Call(Rq_1895, V.Undef)) * 0.12)) / nB_1943))), ((V)((28D + (ToNum(Call(Rq_1895, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1945 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[859]), V.Undef, ((V)(3D)))).V, "map", ref _mc2867[385], Fn((V _arrowThis3205, int _argc3196, V __3202, V i_3203, V a_3204, V _a3201, V[] _rest3197) => {
return Lit(ref _sh[144], _ln[144], ((V)((ToNum(Add(Add(i_3203, ((V)(0.3))), ((V)((ToNum(Call(Rq_1895, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3204))))), ((V)((11D + (ToNum(Call(Rq_1895, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1895, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1946 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[860]), V.Undef, ((V)(9D)))).V, "map", ref _mc2867[386], Fn((V _arrowThis3214, int _argc3206, V __3212, V i_3213, V _a3210, V _a3211, V[] _rest3207) => {
return Lit(ref _sh[145], _ln[145], ((V)((ToNum(Add(Add(i_3213, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1895, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1895, V.Undef)) * 9D)))));
}, 2, "", true));
fdr_1947 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[862]), V.Undef, ((V)(((CV_1889 >= 1D) ? 14D : ((CV_1889 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2867[388], Fn((V _arrowThis3221, int _argc3215, V _a3217, V _a3218, V _a3219, V _a3220, V[] _rest3216) => {
MC[] _mc3224 = _mc;
IC[] _ic3225 = _ic;
V g_3222 = default;
double r_3223 = 0;
g_3222 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[146], _ln[146], ((V)("display:none"))), cvG_1931);
r_3223 = (5D + (ToNum(Call(Rq_1895, V.Undef)) * 9D));
InvokeC(cvG_1931, "insertBefore", ref _mc3224[387], g_3222, cvBody_1934);
SetC(g_3222, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3223)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3223 * 1.25))))).S("\" fill=\"").V(WB_1881).S("\" stroke=\"").V(WO_1880).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3223 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3223) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3223) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3225[861]);
return Lit(ref _sh[147], _ln[147], g_3222, ((V)(((CV_1889 >= 1D) ? (20D + (ToNum(Call(Rq_1895, V.Undef)) * (ToNum(W_739) - 40D))) : (PX_1837 + (((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 0.6) * ToNum(W_739)))))), ((V)(((F0_1922 - 0.14) + (ToNum(Call(Rq_1895, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1895, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1948 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[863]), V.Undef, ((V)(((CV_1889 >= 1D) ? 26D : ((CV_1889 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2867[389], Fn((V _arrowThis3232, int _argc3226, V _a3228, V _a3229, V _a3230, V _a3231, V[] _rest3227) => {
return Lit(ref _sh[149], _ln[149], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[148], _ln[148], Call(r2_20, V.Undef, ((V)((3D + (ToNum(Call(Rq_1895, V.Undef)) * 6D))))), ((V)((-99D))), WB_1881, WO_1880, ((V)(2D))), cvG_1931), ((V)(0D)));
}, 0, "", true));
nL_1949 = ((CV_1889 >= 1D) ? Round((6D + (4D * km_1883))) : ((CV_1889 > 0D) ? 4D : (Truthy(LENS_1890) ? 11D : 0D)));
eTop_1950 = Fn((V _arrowThis3240, int _argc3233, V y0_3239, V _a3236, V _a3237, V _a3238, V[] _rest3234) => {
return ((V)((CH_1927 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3239) - CTOP_1929) / (ToNum(Add(H_740, ((V)(110D)))) - CTOP_1929)))), ((V)(0D)), ((V)(1D))))) * (CD_1928 - CH_1927)))));
}, 1, "", true);
lens_1951 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2840[866]), V.Undef, ((V)(nL_1949)))).V, "map", ref _mc2867[390], Fn((V _arrowThis3249, int _argc3241, V __3247, V i_3248, V _a3245, V _a3246, V[] _rest3242) => {
IC[] _ic3253 = _ic;
double r_3250 = 0;
V g_3251 = default;
double y0_3252 = 0;
r_3250 = (Truthy(LENS_1890) ? (15D + (ToNum(Call(Rq_1895, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1895, V.Undef)) * 12D)));
g_3251 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[150], _ln[150], ((V)(0D))), lensG_1932);
y0_3252 = ((CV_1889 >= 1D) ? (16D + (ToNum(Call(Rq_1895, V.Undef)) * (ToNum(H_740) - 66D))) : ((CV_1889 > 0D) ? ((ToNum(H_740) * 0.22) + ((ToNum(Call(Rq_1895, V.Undef)) * ToNum(H_740)) * 0.5)) : ((ToNum(H_740) * 0.1) + (ToNum(Call(Rq_1895, V.Undef)) * ((ToNum(H_740) * 0.8) - 50D)))));
SetC(g_3251, "innerHTML", ((V)(JsStrBuf.Begin().S("<path stroke=\"#e6f6ff\" stroke-opacity=\"0.5\" stroke-linecap=\"round\" fill=\"none\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.7))))).S("\"/><ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3250)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3250 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3250) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3250)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3250 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3250) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3250) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3250) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3250) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3250 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3250) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3253[864]);
return Lit(ref _sh[151], _ln[151], g_3251, GetC(g_3251, "firstChild", ref _ic3253[865]), ((V)(r_3250)), ((V)((((CV_1889 > 0D) && (CV_1889 < 1D)) ? (PX_1837 + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1895, V.Undef)) * (ToNum(W_739) - 60D)))))), ((V)(y0_3252)), ((CV_1889 >= 1D) ? Call(eTop_1950, V.Undef, ((V)(y0_3252))) : ((V)(((CV_1889 > 0D) ? ((CH_1927 + 0.06) + (ToNum(Call(Rq_1895, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1895, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1895, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1895, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1895, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1895, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1952 = 0D;
cvHit_1953 = 0D;
cvB_1954 = Lit(ref _sh[152], _ln[152], ((V)(PX_1837)), ((V)(WY_1843)), ((V)(150D)), ((V)(WY_1843)));
shakeOff_1958 = Fn((V _arrowThis3263, int _argc3254, V fr_3260, V q_3261, V E_3262, V _a3259, V[] _rest3255) => {
IC[] _ic3266 = _ic;
double s_3264 = 0;
double dec_3265 = 0;
s_3264 = (ToNum(q_3261) / 0.55);
dec_3265 = (1D - s_3264);
SetC(E_3262, "spin", Add((GetC(E_3262, "spin", ref _ic3266[867]) is var _t3267 && Truthy(_t3267) ? _t3267 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3261) * ToNum(TAU_22)) * 6.5))) * dec_3265)))), ref _ic3266[868]);
SetC(E_3262, "sq", Add((GetC(E_3262, "sq", ref _ic3266[869]) is var _t3268 && Truthy(_t3268) ? _t3268 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3261) * ToNum(TAU_22)) * 13D))) * dec_3265)))), ref _ic3266[870]);
SetC(E_3262, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3261) * ToNum(TAU_22)) * 6.5))))), ref _ic3266[871]);
SetC(E_3262, "earR", ((V)((-ToNum(GetC(E_3262, "earL", ref _ic3266[872]))))), ref _ic3266[873]);
SetC(E_3262, "close", ((V)(1D)), ref _ic3266[874]);
SetC(E_3262, "open", ((V)(0.3)), ref _ic3266[875]);
SetC(fr_3260, "flT", ((V)((ToNum((GetC(fr_3260, "flT", ref _ic3266[876]) is var _t3269 && Truthy(_t3269) ? _t3269 : ((V)(0D)))) - (1D / 60D)))), ref _ic3266[877]);
if ((LeN(GetC(fr_3260, "flT", ref _ic3266[878]), 0D) && (s_3264 < 0.85))) {
double dir_3270 = 0;
SetC(fr_3260, "flT", ((V)(0.03)), ref _ic3266[879]);
dir_3270 = (LtN(Call(Rq_1895, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1907, V.Undef, Add(Add(GetC(fr_3260, "x", ref _ic3266[880]), (GetC(fr_3260, "dx", ref _ic3266[881]) is var _t3271 && Truthy(_t3271) ? _t3271 : ((V)(0D)))), ((V)((dir_3270 * 16D)))), ((V)(((Truthy(GetC(fr_3260, "in", ref _ic3266[883])) ? (WY_1843 - 24D) : (ToNum(GetC(fr_3260, "y", ref _ic3266[882])) - 44D)) + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3270 * (120D + (ToNum(Call(Rq_1895, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1895, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1895, V.Undef)) * 3D)))), (Truthy(GetC(fr_3260, "in", ref _ic3266[885])) ? ((V)((WY_1843 + 4D))) : Add(GetC(fr_3260, "y", ref _ic3266[884]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1959 = Fn((V _arrowThis3282, int _argc3272, V fr_3278, V q_3279, V E_3280, V i_3281, V[] _rest3273) => {
IC[] _ic3285 = _ic;
double hp_3283 = 0;
double dn_3284 = 0;
hp_3283 = (Truthy(GetC(fr_3278, "in", ref _ic3285[886])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3279) * ToNum(TAU_22)) / 0.5))), i_3281)))));
dn_3284 = (Truthy(GetC(fr_3278, "in", ref _ic3285[887])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3279) * ToNum(TAU_22)) / 0.5))), i_3281))))));
Object_assign(E_3280, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3283))), ((V)((((-0.12) * hp_3283) + (0.13 * dn_3284)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3279) * 9D))), i_3281)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3279) * 14D))), i_3281))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3279) * 14D))), i_3281))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1844 - ToNum(GetC(fr_3278, "x", ref _ic3285[888]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1960 = Arr(scB_756, scF_764);
DROP_1961 = (41D * ((Round(ToNum(v_1834)) >= 100D) ? 0.7 : ((Round(ToNum(v_1834)) >= 90D) ? 0.3 : 0D)));
lvlY_1962 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3286, int _argc3287, V dt_3293, V t_3294, V _a3291, V _a3292, V[] _rest3288) => {
MC[] _mc3302 = _mc;
IC[] _ic3308 = _ic;
double ts_3295 = 0;
V meY_3296 = default;
if (_self3286.IsNullish) _self3286 = GlobalV;
if (Truthy((((DROP_1961 > 0D) ? V.True : V.False) is var _t3297 && !Truthy(_t3297) ? _t3297 : hit_1879))) {
double w_3298 = 0;
V a_3299 = default;
V y_3300 = default;
w_3298 = (((ToNum(t_3294) - ToNum(hitAt_1872)) / 1000D) - HSTOP_1884);
a_3299 = Call(cl_18, V.Undef, ((V)(((w_3298 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3300 = Call(r2_20, V.Undef, ((V)(((DROP_1961 * (1D - Pow((1D - ToNum(a_3299)), 3D))) + (GeN(a_3299, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3298 - 0.58)) * 3D))) * FdLibm.Sin(((w_3298 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3300, lvlY_1962)) {
V tr_3301 = default;
lvlY_1962 = y_3300;
tr_3301 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3300).S(")").End()));
InvokeC(water_1848, "setAttribute", ref _mc3302[391], ((V)("transform")), tr_3301);
InvokeC(waterF_1858, "setAttribute", ref _mc3302[392], ((V)("transform")), tr_3301);
InvokeC(ringG_1859, "setAttribute", ref _mc3302[393], ((V)("transform")), tr_3301);
InvokeC(duckG_1851, "setAttribute", ref _mc3302[394], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1837 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1843 + 2D))), y_3300))).S(")").End())));
InvokeC(ballG_1852, "setAttribute", ref _mc3302[395], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1837 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1843 + 2D))), y_3300))).S(")").End())));
}
}
ts_3295 = ((ToNum(t_3294) - ToNum(T0p_1869)) / 1000D);
InvokeC(pre_1877, "update", ref _mc3302[396], t_3294, dt_3293, hit_1879);
if (Truthy(BIGs_1878)) {
InvokeC(BIGs_1878, "frame", ref _mc3302[397], t_3294, dt_3293);
}
if (!(Truthy(hit_1879))) {
V u_3303 = default;
V y_3304 = default;
u_3303 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3294) - ToNum(fallAt_1871)) / (ToNum(hitAt_1872) - ToNum(fallAt_1871))))), ((V)(0D)), ((V)(1D)));
y_3304 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1843 + 48D))), ((V)((ToNum(u_3303) * ToNum(u_3303)))));
InvokeC(me_820, "set", ref _mc3302[398], Call(lerp_19, V.Undef, ((V)(FX0_1873)), ((V)(LX_1844)), u_3303), y_3304, ((V)(128D)));
InvokeC(me_820, "rot", ref _mc3302[399], ((V)(((4D * FdLibm.Sin((ts_3295 * 9D))) + (Truthy(BIG_1867) ? (16D * (1D - ToNum(u_3303))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_820, "pose", ref _mc3302[400], NewObj(6).Spread(Call(HUP_831, V.Undef, ((V)(ts_3295)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1865 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1865 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3295 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3295 * 19D))))))).V);
InvokeC(me_820, "hide", ref _mc3302[401], (Lt(t_3294, fallAt_1871) ? V.True : V.False));
if (Ge(t_3294, hitAt_1872)) {
hit_1879 = (true ? V.True : V.False);
InvokeC(pre_1877, "commit", ref _mc3302[402]);
Call(boom_1965, V.Undef, t_3294);
if (Truthy(BIGs_1878)) {
InvokeC(BIGs_1878, "afterBoom", ref _mc3302[403]);
}
}
} else {
double u_3305 = 0;
u_3305 = ((ToNum(t_3294) - ToNum(hitAt_1872)) / 1000D);
InvokeC(me_820, "rot", ref _mc3302[404], ((V)(0D)));
InvokeC(GetI(rings_1860, 0), "setAttribute", ref _mc3302[405], ((V)("opacity")), ((V)(((u_3305 < POP_1894) ? 0D : 0.85))));
if ((u_3305 < HSTOP_1884)) {
InvokeC(me_820, "hide", ref _mc3302[406], (false ? V.True : V.False));
InvokeC(me_820, "set", ref _mc3302[407], ((V)(LX_1844)), ((V)((WY_1843 + 30D))), ((V)(128D)));
InvokeC(me_820, "pose", ref _mc3302[408], Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3305 < POP_1894)) {
InvokeC(me_820, "hide", ref _mc3302[409], (true ? V.True : V.False));
} else {
double q_3306 = 0;
V E_3307 = default;
q_3306 = (u_3305 - POP_1894);
E_3307 = Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(1D)));
InvokeC(me_820, "hide", ref _mc3302[410], (false ? V.True : V.False));
InvokeC(me_820, "set", ref _mc3302[411], ((V)(LX_1844)), ((V)((((WY_1843 + 36D) + (FdLibm.Sin((u_3305 * 3D)) * 2D)) + ((q_3306 < 0.22) ? ((0.22 - q_3306) * 60D) : 0D)))), ((V)(128D)));
if ((q_3306 < 0.22)) {
Object_assign(E_3307, Lit(ref _sh[156], _ln[156], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3306 < 0.34)) {
Object_assign(E_3307, Lit(ref _sh[157], _ln[157], ((V)(((0.2 * (0.34 - q_3306)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3306 < 0.89)) {
Call(shakeOff_1958, V.Undef, (GetC(me_820, "fr", ref _ic3308[889]) is var _t3309 && Truthy(_t3309) ? _t3309 : SetC(me_820, "fr", Lit(ref _sh[158], _ln[158], ((V)(LX_1844)), ((V)(1D))), ref _ic3308[890])), ((V)((q_3306 - 0.34))), E_3307);
} else {
Call(laugh_1959, V.Undef, Lit(ref _sh[159], _ln[159], ((V)((LX_1844 - 1D))), ((V)(1D))), ((V)((q_3306 - 0.89))), E_3307, ((V)(0D)));
}
}
}
InvokeC(me_820, "pose", ref _mc3302[412], E_3307);
}
}
}
if (Truthy(hit_1879)) {
double u_3310 = 0;
V wy_3311 = default;
V sh_3312 = default;
double sx_3313 = 0;
double sy_3314 = 0;
u_3310 = ((ToNum(t_3294) - ToNum(hitAt_1872)) / 1000D);
Call(splashUpd_1920, V.Undef, ((V)(u_3310)), dt_3293);
InvokeC(GetC(fx_1876, "sheets", ref _ic3308[894]), "forEach", ref _mc3302[415], Fn((V _arrowThis3322, int _argc3315, V q_3321, V _a3318, V _a3319, V _a3320, V[] _rest3316) => {
MC[] _mc3326 = _mc;
IC[] _ic3325 = _ic;
V w_3323 = default;
V fade_3324 = default;
w_3323 = Call(cl_18, V.Undef, ((V)(((u_3310 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3324 = Call(cl_18, V.Undef, ((V)((1D - ((u_3310 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3321, "e", ref _ic3325[892]), "setAttribute", ref _mc3326[413], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3321, "len", ref _ic3325[891])) * ToNum(w_3323)))))).S(" 999").End())));
InvokeC(GetC(q_3321, "e", ref _ic3325[893]), "setAttribute", ref _mc3326[414], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3324))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1876, "spills", ref _ic3308[900]), "forEach", ref _mc3302[420], Fn((V _arrowThis3334, int _argc3327, V q_3333, V _a3330, V _a3331, V _a3332, V[] _rest3328) => {
MC[] _mc3338 = _mc;
IC[] _ic3337 = _ic;
V w_3335 = default;
V fade_3336 = default;
w_3335 = Call(cl_18, V.Undef, ((V)(((u_3310 - ToNum(GetC(q_3333, "dl", ref _ic3337[895]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3336 = Call(cl_18, V.Undef, ((V)((1D - ((u_3310 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3333, "e", ref _ic3337[896]), "setAttribute", ref _mc3338[416], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_3335)))))).S(")").End())));
InvokeC(GetC(q_3333, "e", ref _ic3337[897]), "setAttribute", ref _mc3338[417], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3336))))));
InvokeC(GetC(q_3333, "pd", ref _ic3337[898]), "setAttribute", ref _mc3338[418], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_3335)) * ToNum(Add(((V)(0.5)), k_1833))))))));
InvokeC(GetC(q_3333, "pd", ref _ic3337[899]), "setAttribute", ref _mc3338[419], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_3335)) * ToNum(Add(((V)(0.5)), k_1833))))))));
return default;
}, 1, "", true));
if (GtN(k_1833, 0.45)) {
V fw_3339 = default;
double fe_3340 = 0;
fw_3339 = Call(cl_18, V.Undef, ((V)(((u_3310 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3340 = (1D - Pow((1D - ToNum(fw_3339)), 3D));
InvokeC(flood_1854, "setAttribute", ref _mc3302[421], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((RX_1839 + 10D) + ((120D + (320D * (ToNum(k_1833) - 0.45))) * fe_3340))))));
InvokeC(flood_1854, "setAttribute", ref _mc3302[422], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((RY_1840 * 0.8) + ((14D + (40D * (ToNum(k_1833) - 0.45))) * fe_3340))))));
InvokeC(flood_1854, "setAttribute", ref _mc3302[423], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3339) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3310 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1833, 0.5) && (u_3310 > 0.55)) && (u_3310 < 2.2))) {
SetC(st_832, "rainT", ((V)((ToNum((GetC(st_832, "rainT", ref _ic3308[901]) is var _t3341 && Truthy(_t3341) ? _t3341 : ((V)(0D)))) - ToNum(dt_3293)))), ref _ic3308[902]);
if (LeN(GetC(st_832, "rainT", ref _ic3308[903]), 0D)) {
SetC(st_832, "rainT", ((V)(0.03)), ref _ic3308[904]);
Invoke(ctx_736, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3308[905]), "random", ref _mc3302[424])) * ToNum(W_739)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1833)))))), Lit(ref _sh[160], _ln[160], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1833)));
}
}
wy_3311 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3310 * 12D)) * ToNum(k_1833)) * 5D) * FdLibm.Exp(((-u_3310) * 1.6))) + ((Max(0D, (ToNum(k_1833) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3310 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1848, "setAttribute", ref _mc3302[425], ((V)("transform")), wy_3311);
InvokeC(waterF_1858, "setAttribute", ref _mc3302[426], ((V)("transform")), wy_3311);
InvokeC(Arr(duckG_1851, ballG_1852), "forEach", ref _mc3302[428], Fn((V _arrowThis3350, int _argc3342, V g_3348, V i_3349, V _a3346, V _a3347, V[] _rest3343) => {
MC[] _mc3353 = _mc;
double bx_3351 = 0;
double by_3352 = 0;
bx_3351 = ((((Truthy(i_3349) ? 1D : (-1D)) * 18D) * ToNum(k_1833)) * Min(1D, (u_3310 * 3D)));
by_3352 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3310 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1833)))) * (GtN(k_1833, 0.4) ? 1D : 0.3));
InvokeC(g_3348, "setAttribute", ref _mc3353[427], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3349) ? (PX_1837 + 122D) : (PX_1837 - 112D)) + bx_3351))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1843 + 2D) + by_3352))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3352 * (Truthy(i_3349) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3312 = Add(((u_3310 < HSTOP_1884) ? GetC(st_832, "shake", ref _ic3308[906]) : ((V)((ToNum(GetC(st_832, "shake", ref _ic3308[907])) * FdLibm.Exp(((-(u_3310 - HSTOP_1884)) * 5D)))))), ((V)((((CV_1889 > 0D) && ((u_3310 - HSTOP_1884) > CR1_1925)) ? (((CV_1889 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3310 - HSTOP_1884) - CR1_1925)) * 8D))) : 0D))));
sx_3313 = ((ToNum(InvokeC(GV("Math", ref _ic3308[908]), "random", ref _mc3302[429])) - 0.5) * ToNum(sh_3312));
sy_3314 = ((ToNum(InvokeC(GV("Math", ref _ic3308[909]), "random", ref _mc3302[430])) - 0.5) * ToNum(sh_3312));
InvokeC(shakeG_1960, "forEach", ref _mc3302[432], Fn((V _arrowThis3361, int _argc3354, V g_3360, V _a3357, V _a3358, V _a3359, V[] _rest3355) => {
MC[] _mc3362 = _mc;
return InvokeC(g_3360, "setAttribute", ref _mc3362[431], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3313)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3314)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_736, "crl", ref _ic3308[910]), "style", ref _ic3308[911]), "transform", ((V)((GtN(sh_3312, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3313 / ToNum(W_739)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3314 / ToNum(H_740)) * 100D))))).S("%)").End() : ""))), ref _ic3308[912]);
}
meY_3296 = (!(Truthy(hit_1879)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1843 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3294) - ToNum(fallAt_1871)) / (ToNum(hitAt_1872) - ToNum(fallAt_1871))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1843)));
InvokeC(friends_827, "forEach", ref _mc3302[445], Fn((V _arrowThis3371, int _argc3363, V fr_3369, V i_3370, V _a3367, V _a3368, V[] _rest3364) => {
MC[] _mc3400 = _mc;
IC[] _ic3382 = _ic;
V c_3372 = default;
V sd_3373 = default;
double ph_3374 = 0;
V wetK_3375 = default;
V E_3376 = default;
V dx_3377 = default;
V dy_3378 = default;
V rot_3379 = default;
double u_3380 = 0;
double qh_3381 = 0;
c_3372 = GetC(fr_3369, "c", ref _ic3382[913]);
sd_3373 = GetC(fr_3369, "side", ref _ic3382[914]);
ph_3374 = (ToNum(i_3370) * 1.7);
wetK_3375 = (GetC(fr_3369, "in", ref _ic3382[915]) is var _t3383 && Truthy(_t3383) ? _t3383 : (GeN(k_1833, 0.3) ? V.True : V.False));
E_3376 = V.Undef;
dx_3377 = ((V)(0D));
dy_3378 = ((V)(0D));
rot_3379 = ((V)(0D));
u_3380 = (Truthy((hit_1879 is var _t3384 && !Truthy(_t3384) ? _t3384 : (IsFiniteV(GetC(fr_3369, "hitAt", ref _ic3382[917])) ? V.True : V.False))) ? ((ToNum(t_3294) - ToNum(GetC(fr_3369, "hitAt", ref _ic3382[916]))) / 1000D) : (-1D));
qh_3381 = (Truthy(hit_1879) ? ((ToNum(t_3294) - ToNum(hitAt_1872)) / 1000D) : (-1D));
if (((!(Truthy(hit_1879)) || (u_3380 < 0D)) || !(Truthy(GetC(fr_3369, "wetOn", ref _ic3382[918]))))) {
if (Truthy((hit_1879 is var _t3385 && !Truthy(_t3385) ? _t3385 : (!(Truthy(wetK_3375)) ? V.True : V.False)))) {
Call(laugh_1959, V.Undef, fr_3369, ((V)(qh_3381)), (E_3376 = NewObj(0).V), i_3370);
if ((qh_3381 < POP_1894)) {
Object_assign(E_3376, Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1844 - ToNum(GetC(fr_3369, "x", ref _ic3382[919]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3386 = default;
double hp_3387 = 0;
V lu_3388 = default;
brace_3386 = (Truthy(wetK_3375) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1879) ? (((CV_1889 >= 1D) && !(Truthy(GetC(fr_3369, "in", ref _ic3382[921])))) ? ((((ToNum(t_3294) - ToNum(hitAt_1872)) / 1000D) - HSTOP_1884) - CBR_1926) : (0.3 + ((ToNum(t_3294) - ToNum(GetC(fr_3369, "hitAt", ref _ic3382[920]))) / 1000D))) : (((CV_1889 >= 1D) && !(Truthy(GetC(fr_3369, "in", ref _ic3382[922])))) ? (-1D) : (((ToNum(t_3294) - ToNum(hitAt_1872)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3387 = Max(0D, FdLibm.Sin(((ts_3295 * 10D) + ph_3374)));
lu_3388 = (Truthy(((hit_1879 is var _t3389 && !Truthy(_t3389) ? _t3389 : ((CV_1889 > 0D) ? V.True : V.False)) is var _t3390 && !Truthy(_t3390) ? _t3390 : (!(Truthy(GetC(fr_3369, "in", ref _ic3382[923]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3294) - ToNum(hitAt_1872)) / 1000D) - HSTOP_1884) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3376 = Lit(ref _sh[162], _ln[162], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1844 - ToNum(GetC(fr_3369, "x", ref _ic3382[924]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1837 - ToNum(GetC(fr_3369, "x", ref _ic3382[925]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3388), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3296) - (ToNum(GetC(fr_3369, "y", ref _ic3382[926])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3388)) * (1D - ToNum(brace_3386))))), ((V)(((1D - ToNum(brace_3386)) * (1D - ToNum(lu_3388))))), ((V)(((1D - ToNum(brace_3386)) * (1D - ToNum(lu_3388))))), ((V)((((0.6 + (0.4 * ToNum(lu_3388))) * (1D - ToNum(brace_3386))) + (0.35 * ToNum(brace_3386))))), ((V)((0.95 * ToNum(brace_3386)))), ((V)((Truthy(GetC(fr_3369, "in", ref _ic3382[927])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3295 * 10D) + ph_3374)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3295 * 10D) + ph_3374)))))), ((V)((Truthy(GetC(fr_3369, "in", ref _ic3382[928])) ? 0D : (((9D * hp_3387) * (1D - ToNum(brace_3386))) * (1D - (0.7 * ToNum(lu_3388))))))), ((V)((((Truthy(GetC(fr_3369, "in", ref _ic3382[929])) ? (0.04 * FdLibm.Sin(((ts_3295 * 9D) + ph_3374))) : ((hp_3387 > 0.15) ? ((-0.08) * hp_3387) : ((0.12 * (0.15 - hp_3387)) / 0.15))) * (1D - ToNum(brace_3386))) + (0.2 * ToNum(brace_3386))))), ((V)((((Truthy(GetC(fr_3369, "in", ref _ic3382[930])) ? (6D * FdLibm.Sin(((ts_3295 * 7D) + ph_3374))) : 0D) * (1D - ToNum(brace_3386))) + ((9D * ToNum(sd_3373)) * ToNum(brace_3386))))));
}
} else {
if (Truthy(GetC(fr_3369, "in", ref _ic3382[931]))) {
E_3376 = Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3369, "knock", ref _ic3382[932]))) {
double F_3391 = 0;
double Hf_3392 = 0;
F_3391 = (0.55 + (0.45 * Min(1D, ToNum(k_1833))));
Hf_3392 = (80D + (220D * ToNum(k_1833)));
if ((u_3380 < F_3391)) {
double a_3393 = 0;
a_3393 = (u_3380 / F_3391);
dy_3378 = ((V)(((((-Hf_3392) * 4D) * a_3393) * (1D - a_3393))));
rot_3379 = ((V)(((16D * ToNum(sd_3373)) * FdLibm.Sin((a_3393 * System.Math.PI)))));
Object_assign(E_3376, Lit(ref _sh[164], _ln[164], ((V)(((a_3393 < 0.5) ? ((-0.24) * (1D - (2D * a_3393))) : ((-0.14) * ((2D * a_3393) - 1D))))), ((V)(((720D * a_3393) * ToNum(sd_3373)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3393 > 0.25) && (a_3393 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3380 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3380 * 30D)))))), ((V)(((a_3393 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3394 = 0;
q_3394 = (u_3380 - F_3391);
if (!(Truthy(GetC(fr_3369, "dunk", ref _ic3382[933])))) {
SetC(fr_3369, "dunk", ((V)(1D)), ref _ic3382[934]);
Call(land_1910, V.Undef, GetC(fr_3369, "x", ref _ic3382[935]), ((V)((WY_1843 + 2D))));
Call(land_1910, V.Undef, ((V)((ToNum(GetC(fr_3369, "x", ref _ic3382[936])) - 20D))), ((V)((WY_1843 + 4D))));
{
double j_3395 = 0;
j_3395 = 0D;
while (true) {
if (!((j_3395 < 10D))) break;
double a2_3397 = 0;
double sp_3398 = 0;
a2_3397 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1895, V.Undef)) - 0.5) * 2.2));
sp_3398 = (140D + (ToNum(Call(Rq_1895, V.Undef)) * 160D));
Call(spawn_1907, V.Undef, Add(GetC(fr_3369, "x", ref _ic3382[937]), ((V)((FdLibm.Cos(a2_3397) * 10D)))), ((V)((WY_1843 - 4D))), ((V)((FdLibm.Cos(a2_3397) * sp_3398))), ((V)((FdLibm.Sin(a2_3397) * sp_3398))), ((V)((2.5 + (ToNum(Call(Rq_1895, V.Undef)) * 3D)))), ((V)(((WY_1843 - 6D) + (ToNum(Call(Rq_1895, V.Undef)) * 20D)))));
j_3395++;
}
}
}
dy_3378 = ((V)(((q_3394 < 0.14) ? ((34D * q_3394) / 0.14) : (34D * Max(0D, (1D - ((q_3394 - 0.14) / 0.22)))))));
if ((q_3394 < 0.36)) {
Object_assign(E_3376, Lit(ref _sh[165], _ln[165], ((V)(((q_3394 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3394 < 0.5)) {
Object_assign(E_3376, Lit(ref _sh[166], _ln[166], ((V)(((0.15 * (0.5 - q_3394)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3394 < 1.05)) {
Call(shakeOff_1958, V.Undef, fr_3369, ((V)((q_3394 - 0.5))), E_3376);
} else {
Call(laugh_1959, V.Undef, fr_3369, ((V)((q_3394 - 1.05))), E_3376, i_3370);
}
}
}
}
} else {
if ((u_3380 < 0.12)) {
Object_assign(E_3376, Lit(ref _sh[167], _ln[167], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3373))))));
} else {
if ((u_3380 < 0.6)) {
Object_assign(E_3376, Lit(ref _sh[168], _ln[168], ((V)((0.28 * Max(0D, (1D - ((u_3380 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3373)) * (1D - ((u_3380 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3380 * 20D)))))));
} else {
if ((u_3380 < 1.15)) {
Call(shakeOff_1958, V.Undef, fr_3369, ((V)((u_3380 - 0.6))), E_3376);
} else {
Call(laugh_1959, V.Undef, fr_3369, ((V)((u_3380 - 1.15))), E_3376, i_3370);
}
}
}
}
InvokeC(GetK(rings_1860, (GetC(fr_3369, "ri", ref _ic3382[938]) is var _t3399 && Truthy(_t3399) ? _t3399 : ((V)(1D)))), "setAttribute", ref _mc3400[433], ((V)("opacity")), ((V)((LtN(dy_3378, (-12D)) ? 0D : 0.85))));
} else {
double pw_3401 = 0;
E_3376 = Lit(ref _sh[169], _ln[169], ((V)(Max(0D, (1D - (Max(0D, (u_3380 - 2D)) * 0.3))))));
if (Truthy(BIG_1867)) {
double D2_3402 = 0;
double GU_3403 = 0;
D2_3402 = (ToNum(sd_3373) * 34D);
GU_3403 = Max(1.2, (((CD_1928 - CR1_1925) + 0.06) + 0.45));
if ((u_3380 < 0.35)) {
double a_3404 = 0;
double e_3405 = 0;
a_3404 = (u_3380 / 0.35);
e_3405 = (1D - ((1D - a_3404) * (1D - a_3404)));
dx_3377 = ((V)((D2_3402 * e_3405)));
dy_3378 = ((V)(((-26D) * FdLibm.Sin((a_3404 * System.Math.PI)))));
rot_3379 = ((V)(((ToNum(sd_3373) * 86D) * e_3405)));
Object_assign(E_3376, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3380 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3380 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3380 < GU_3403)) {
double q_3406 = 0;
q_3406 = (u_3380 - 0.35);
dx_3377 = ((V)(D2_3402));
rot_3379 = ((V)((ToNum(sd_3373) * (86D + ((7D * FdLibm.Exp(((-q_3406) * 9D))) * FdLibm.Cos((q_3406 * 30D)))))));
Object_assign(E_3376, Lit(ref _sh[171], _ln[171], ((V)(((q_3406 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3406 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3406 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3406 * 3D))))), ((V)(0.05))));
} else {
if ((u_3380 < (GU_3403 + 0.35))) {
double a_3407 = 0;
double e_3408 = 0;
a_3407 = ((u_3380 - GU_3403) / 0.35);
e_3408 = ((a_3407 * a_3407) * (3D - (2D * a_3407)));
dx_3377 = ((V)(D2_3402));
rot_3379 = ((V)(((ToNum(sd_3373) * 86D) * (1D - e_3408))));
dy_3378 = ((V)(((-20D) * FdLibm.Sin((a_3407 * System.Math.PI)))));
Object_assign(E_3376, Lit(ref _sh[172], _ln[172], ((V)(0.5)), ((V)((120D + (50D * a_3407)))), ((V)((120D + (50D * a_3407)))), ((V)(((a_3407 < 0.5) ? (-0.1) : (0.12 * (1D - a_3407)))))));
} else {
if ((u_3380 < (GU_3403 + 0.9))) {
dx_3377 = ((V)(D2_3402));
Call(shakeOff_1958, V.Undef, fr_3369, ((V)(((u_3380 - GU_3403) - 0.35))), E_3376);
} else {
dx_3377 = ((V)(D2_3402));
Call(laugh_1959, V.Undef, fr_3369, ((V)(((u_3380 - GU_3403) - 0.9))), E_3376, i_3370);
if (!(Truthy(GetC(fr_3369, "said", ref _ic3382[939])))) {
SetC(fr_3369, "said", ((V)(1D)), ref _ic3382[940]);
InvokeC(BIGs_1878, "say", ref _mc3400[434], Add(GetC(fr_3369, "x", ref _ic3382[941]), ((V)(D2_3402))), ((V)((ToNum(GetC(fr_3369, "y", ref _ic3382[942])) - 150D))), ((V)((Truthy(i_3370) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3369, "knock", ref _ic3382[943]))) {
double F_3409 = 0;
double D2_3410 = 0;
F_3409 = 0.5;
D2_3410 = (ToNum(sd_3373) * (20D + (40D * ToNum(k_1833))));
if ((u_3380 < F_3409)) {
double a_3411 = 0;
a_3411 = (u_3380 / F_3409);
dx_3377 = ((V)((D2_3410 * (1D - ((1D - a_3411) * (1D - a_3411))))));
dy_3378 = ((V)(((((-(30D + (30D * ToNum(k_1833)))) * 4D) * a_3411) * (1D - a_3411))));
rot_3379 = ((V)(((ToNum(sd_3373) * 22D) * FdLibm.Sin((a_3411 * System.Math.PI)))));
Object_assign(E_3376, Lit(ref _sh[173], _ln[173], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3380 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3380 * 35D)))))), ((V)(((ToNum(sd_3373) * 260D) * a_3411))), ((V)((-0.3)))));
} else {
double q_3412 = 0;
q_3412 = (u_3380 - F_3409);
dx_3377 = ((V)(D2_3410));
if ((q_3412 < 0.45)) {
Object_assign(E_3376, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3412) * 9D))) * FdLibm.Cos((q_3412 * 30D))) + 0.04))), ((V)(((ToNum(sd_3373) * 260D) * Max(0D, (1D - (q_3412 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3412 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3412 < 1D)) {
double g_3413 = 0;
g_3413 = (q_3412 - 0.45);
Object_assign(E_3376, ((g_3413 < 0.15) ? Lit(ref _sh[175], _ln[175], ((V)((1D - (g_3413 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3413 < 0.42) ? Lit(ref _sh[176], _ln[176], ((V)((20D * FdLibm.Sin((((g_3413 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[177], _ln[177], ((V)((0.18 * (1D - ((g_3413 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3412 < 1.55)) {
Call(shakeOff_1958, V.Undef, fr_3369, ((V)((q_3412 - 1D))), E_3376);
} else {
Call(laugh_1959, V.Undef, fr_3369, ((V)((q_3412 - 1.55))), E_3376, i_3370);
}
}
}
}
} else {
double D2_3414 = 0;
D2_3414 = (ToNum(sd_3373) * (10D + (14D * ToNum(k_1833))));
if ((u_3380 < 0.1)) {
dx_3377 = ((V)((((D2_3414 * 0.4) * u_3380) / 0.1)));
Object_assign(E_3376, Lit(ref _sh[178], _ln[178], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3373))))));
} else {
if ((u_3380 < 0.6)) {
double a_3415 = 0;
a_3415 = ((u_3380 - 0.1) / 0.5);
dx_3377 = ((V)((D2_3414 * (0.4 + (0.6 * (1D - ((1D - a_3415) * (1D - a_3415))))))));
Object_assign(E_3376, Lit(ref _sh[179], _ln[179], ((V)((8D * FdLibm.Sin((Min(1D, (a_3415 * 1.6)) * System.Math.PI))))), ((V)(((a_3415 < 0.3) ? (-0.12) : (0.1 * (1D - a_3415))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3373)) * (1D - a_3415)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3380 < 1.15)) {
dx_3377 = ((V)(D2_3414));
Call(shakeOff_1958, V.Undef, fr_3369, ((V)((u_3380 - 0.6))), E_3376);
} else {
dx_3377 = ((V)(D2_3414));
Call(laugh_1959, V.Undef, fr_3369, ((V)((u_3380 - 1.15))), E_3376, i_3370);
}
}
}
}
}
pw_3401 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3380 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1833))));
InvokeC(GetC(fr_3369, "pud", ref _ic3382[944]), "setAttribute", ref _mc3400[435], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_3401))))));
InvokeC(GetC(fr_3369, "pud", ref _ic3382[945]), "setAttribute", ref _mc3400[436], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_3401))))));
InvokeC(GetC(fr_3369, "pud", ref _ic3382[947]), "setAttribute", ref _mc3400[437], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_3369, "x", ref _ic3382[946]), ((V)((ToNum(dx_3377) * 0.5))))));
}
}
if (Truthy(((GetC(fr_3369, "wetOn", ref _ic3382[948]) is var _t3416 && !Truthy(_t3416) ? _t3416 : ((u_3380 >= 0D) ? V.True : V.False)) is var _t3417 && !Truthy(_t3417) ? _t3417 : ((CV_1889 < 1D) ? V.True : V.False)))) {
V w2_3418 = default;
w2_3418 = Call(cl_18, V.Undef, ((V)((u_3380 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3369, "slap", ref _ic3382[949]), "setAttribute", ref _mc3400[438], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3418))) * ((u_3380 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3369, "slap", ref _ic3382[952]), "setAttribute", ref _mc3400[439], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3369, "x", ref _ic3382[950]), dx_3377))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3369, "y", ref _ic3382[951]), dy_3378)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3418))))))).S(")").End())));
}
{
V PR_3419 = default;
PR_3419 = InvokeC(pre_1877, "friend", ref _mc3400[440], fr_3369, i_3370, t_3294, dt_3293);
if (Truthy(PR_3419)) {
V w_3420 = default;
V M_3421 = default;
w_3420 = GetC(PR_3419, "w", ref _ic3382[953]);
M_3421 = NewObj(0).V;
{
foreach (V _k3422 in ForInKeys(GetC(PR_3419, "E", ref _ic3382[954]))) {
V kk_3423 = default;
kk_3423 = _k3422;
SetK(M_3421, kk_3423, ((V)((ToNum(GetK(GetC(PR_3419, "E", ref _ic3382[955]), kk_3423)) * (1D - ToNum(w_3420))))));
}
}
{
foreach (V _k3424 in ForInKeys(E_3376)) {
V kk_3425 = default;
kk_3425 = _k3424;
SetK(M_3421, kk_3425, Add((GetK(M_3421, kk_3425) is var _t3426 && Truthy(_t3426) ? _t3426 : ((V)(0D))), ((V)((ToNum(GetK(E_3376, kk_3425)) * ToNum(w_3420))))));
}
}
E_3376 = M_3421;
dx_3377 = Call(lerp_19, V.Undef, GetC(PR_3419, "dx", ref _ic3382[956]), dx_3377, w_3420);
dy_3378 = Call(lerp_19, V.Undef, GetC(PR_3419, "dy", ref _ic3382[957]), dy_3378, w_3420);
rot_3379 = Call(lerp_19, V.Undef, GetC(PR_3419, "rot", ref _ic3382[958]), rot_3379, w_3420);
}
}
if (Truthy((BIGs_1878 is var _t3427 && !Truthy(_t3427) ? _t3427 : InvokeC(BIGs_1878, "own", ref _mc3400[441], fr_3369, t_3294)))) {
return default;
}
SetC(fr_3369, "dx", dx_3377, ref _ic3382[959]);
InvokeC(c_3372, "pose", ref _mc3400[442], E_3376);
InvokeC(c_3372, "rot", ref _mc3400[443], rot_3379, ((V)(50D)), ((V)(92D)));
InvokeC(c_3372, "set", ref _mc3400[444], Add(GetC(fr_3369, "x", ref _ic3382[960]), dx_3377), Add(GetC(fr_3369, "y", ref _ic3382[961]), dy_3378), GetC(fr_3369, "size", ref _ic3382[962]));
return default;
}, 2, "", true));
if (Truthy(((hit_1879 is var _t3428 && !Truthy(_t3428) ? _t3428 : (((ToNum(t_3294) - ToNum(hitAt_1872)) > Max(3300D, ((POP_1894 + ((CV_1889 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3429 && !Truthy(_t3429) ? _t3429 : (!(Truthy(GetC(st_832, "done", ref _ic3308[963]))) ? V.True : V.False)))) {
SetC(st_832, "done", ((V)(1D)), ref _ic3308[964]);
InvokeC(ctx_736, "finish", ref _mc3302[446], Lit(ref _sh[180], _ln[180], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1834))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_832, "top", ref _ic3308[965])))).S(" \u00b7 ").V(GetC(st_832, "boosts", ref _ic3308[966])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__852, V.Undef, dt_3293, t_3294);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_850 = Fn((V _self3430, int _argc3431, V dt_3437, V t_3438, V _a3435, V _a3436, V[] _rest3432) => {
MC[] _mc3453 = _mc;
IC[] _ic3450 = _ic;
V fly_3439 = default;
V fk_3440 = default;
V A_3441 = default;
V B_3442 = default;
Tup ct_3443 = default;
double sx_3444 = 0;
double sy_3445 = 0;
Tup cam_3446 = default;
V zz_3447 = default;
V tr_3448 = default;
V gv_3449 = default;
if (_self3430.IsNullish) _self3430 = GlobalV;
fly_3439 = (SEqS(GetC(st_832, "phase", ref _ic3450[967]), "fly") ? V.True : V.False);
fk_3440 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_832, "v", ref _ic3450[968])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_832, "z", Call(lerp_19, V.Undef, GetC(st_832, "z", ref _ic3450[969]), ((V)(((Z0_825 * (1D - (0.1 * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_832, "v", ref _ic3450[970])) - 40D) / 70D))), ((V)(0D)), ((V)(1D))))))) * (1D - ((0.09 * ToNum((GetC(st_832, "nk", ref _ic3450[971]) is var _t3451 && Truthy(_t3451) ? _t3451 : ((V)(0D))))) * Pow(ToNum((GetC(st_832, "nitro", ref _ic3450[972]) is var _t3452 && Truthy(_t3452) ? _t3452 : ((V)(0D)))), 0.7)))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3437)) * 6D)))))), ref _ic3450[973]);
SetC(st_832, "lc", ((V)(0D)), ref _ic3450[974]);
if (!(Truthy(fly_3439))) {
SetC(st_832, "sc", GetC(st_832, "s", ref _ic3450[975]), ref _ic3450[976]);
} else {
SetC(st_832, "sc", Call(lerp_19, V.Undef, GetC(st_832, "sc", ref _ic3450[977]), ((V)((LEN_47 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3437)) * 3D)))))), ref _ic3450[978]);
}
A_3441 = (Truthy(fly_3439) ? C0_821 : RIDE0_823);
B_3442 = (Truthy(fly_3439) ? C1_822 : RIDE1_824);
ct_3443 = new Tup(Call(lerp_19, V.Undef, GetI(A_3441, 0), GetI(B_3442, 0), fk_3440), Call(lerp_19, V.Undef, GetI(A_3441, 1), GetI(B_3442, 1), fk_3440));
SetC(st_832, "cx", Call(lerp_19, V.Undef, GetC(st_832, "cx", ref _ic3450[979]), ct_3443.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3437)) * 2.5)))))), ref _ic3450[980]);
SetC(st_832, "cy", Call(lerp_19, V.Undef, GetC(st_832, "cy", ref _ic3450[981]), ct_3443.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3437)) * 2.5)))))), ref _ic3450[982]);
sx_3444 = 0D;
sy_3445 = 0D;
if (GtN(GetC(st_832, "shake", ref _ic3450[983]), 0.2)) {
sx_3444 = (((ToNum(InvokeC(GV("Math", ref _ic3450[984]), "random", ref _mc3453[447])) - 0.5) * 2D) * ToNum(GetC(st_832, "shake", ref _ic3450[985])));
sy_3445 = (((ToNum(InvokeC(GV("Math", ref _ic3450[986]), "random", ref _mc3453[448])) - 0.5) * 2D) * ToNum(GetC(st_832, "shake", ref _ic3450[987])));
OpSetC(st_832, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3437)) * 7D)))), ref _ic3450[988]);
}
if (((SEqS(GetC(st_832, "phase", ref _ic3450[989]), "ride") || SEqS(GetC(st_832, "phase", ref _ic3450[990]), "ramp")) && GtN(GetC(st_832, "v", ref _ic3450[991]), 62D))) {
double a_3454 = 0;
a_3454 = (((ToNum(GetC(st_832, "v", ref _ic3450[992])) - 62D) / 45D) * 1.4);
sx_3444 = (sx_3444 + ((ToNum(InvokeC(GV("Math", ref _ic3450[993]), "random", ref _mc3453[449])) - 0.5) * a_3454));
sy_3445 = (sy_3445 + ((ToNum(InvokeC(GV("Math", ref _ic3450[994]), "random", ref _mc3453[450])) - 0.5) * a_3454));
}
SetC(st_832, "hc", Call(lerp_19, V.Undef, (GetC(st_832, "hc", ref _ic3450[995]) is var _t3455 && Truthy(_t3455) ? _t3455 : ((V)(0D))), ((V)((SEqS(GetC(st_832, "phase", ref _ic3450[997]), "ride") ? (0.7 * ToNum(GetC(st_832, "ha", ref _ic3450[996]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3437)) * 12D)))))), ref _ic3450[998]);
cam_3446 = CallT(Wp_29, V.Undef, GetC(st_832, "sc", ref _ic3450[999]), GetC(st_832, "lc", ref _ic3450[1000]), Add(((V)((ToNum(Call(HS_62, V.Undef, GetC(st_832, "sc", ref _ic3450[1001]))) - (0.15 * SH_50)))), GetC(st_832, "hc", ref _ic3450[1002])));
SetC(st_832, "tx", ((V)((ToNum(Add(GetC(st_832, "cx", ref _ic3450[1003]), ((V)(sx_3444)))) - (ToNum(GetC(st_832, "z", ref _ic3450[1004])) * ToNum(cam_3446.Get(0)))))), ref _ic3450[1005]);
SetC(st_832, "ty", ((V)((ToNum(Add(GetC(st_832, "cy", ref _ic3450[1006]), ((V)(sy_3445)))) - (ToNum(GetC(st_832, "z", ref _ic3450[1007])) * ToNum(cam_3446.Get(1)))))), ref _ic3450[1008]);
zz_3447 = InvokeC(GetC(st_832, "z", ref _ic3450[1009]), "toFixed", ref _mc3453[451], ((V)(5D)));
tr_3448 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3447).S(" 0 0 ").V(zz_3447).S(" ").V(Call(r2_20, V.Undef, GetC(st_832, "tx", ref _ic3450[1010]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_832, "ty", ref _ic3450[1011]))).S(")").End()));
InvokeC(wB_748, "setAttribute", ref _mc3453[452], ((V)("transform")), tr_3448);
InvokeC(wF_757, "setAttribute", ref _mc3453[453], ((V)("transform")), tr_3448);
InvokeC(wL_743, "setAttribute", ref _mc3453[454], ((V)("transform")), tr_3448);
gv_3449 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_62, V.Undef, GetC(st_832, "sc", ref _ic3450[1012]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3449, GetC(st_832, "gv", ref _ic3450[1013]))) {
SetC(st_832, "gv", gv_3449, ref _ic3450[1014]);
SetC(GetC(skyR_747, "style", ref _ic3450[1015]), "display", ((V)((GeN(gv_3449, 1D) ? "none" : ""))), ref _ic3450[1016]);
InvokeC(skyR_747, "setAttribute", ref _mc3453[455], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3449))))));
SetC(GetC(wL_743, "style", ref _ic3450[1017]), "display", ((V)((LeN(gv_3449, 0D) ? "none" : ""))), ref _ic3450[1018]);
SetC(GetC(gLawnNear_762, "style", ref _ic3450[1019]), "display", ((V)((LeN(gv_3449, 0D) ? "none" : ""))), ref _ic3450[1020]);
InvokeC(gLawnNear_762, "setAttribute", ref _mc3453[456], ((V)("opacity")), gv_3449);
}
Call(ensure_790, V.Undef, GetC(st_832, "sc", ref _ic3450[1021]), GetC(st_832, "z", ref _ic3450[1022]));
Call(feed_798, V.Undef, GetC(st_832, "sc", ref _ic3450[1023]), GetC(st_832, "z", ref _ic3450[1024]));
return default;
}, 2, "camera", false);
place_851 = Fn((V _self3456, int _argc3457, V t_3463, V dt_3464, V _a3461, V _a3462, V[] _rest3458) => {
MC[] _mc3473 = _mc;
IC[] _ic3472 = _ic;
V gh_3465 = default;
V gp_3466 = default;
double air_3467 = 0;
V ride_3468 = default;
double bob_3469 = 0;
Tup p_3470 = default;
double nI_3471 = 0;
if (_self3456.IsNullish) _self3456 = GlobalV;
gh_3465 = (SEqS(GetC(st_832, "phase", ref _ic3472[1028]), "fly") ? (LtN(GetC(st_832, "s", ref _ic3472[1026]), LEN_47) ? Call(HS_62, V.Undef, GetC(st_832, "s", ref _ic3472[1025])) : ((V)(0D))) : Call(HS_62, V.Undef, GetC(st_832, "s", ref _ic3472[1027])));
gp_3466 = Call(Wp_29, V.Undef, GetC(st_832, "s", ref _ic3472[1029]), GetC(st_832, "l", ref _ic3472[1030]), gh_3465);
air_3467 = (ToNum(GetC(st_832, "h", ref _ic3472[1031])) - ToNum(gh_3465));
InvokeC(meSh_767, "setAttribute", ref _mc3473[457], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3466)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3472[1032])).S(")").End())));
InvokeC(meSh_767, "setAttribute", ref _mc3473[458], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3467 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_767, "setAttribute", ref _mc3473[459], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic3472[1033]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3467 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_769 = Add(CallT(Wp_29, V.Undef, GetC(st_832, "s", ref _ic3472[1034]), GetC(st_832, "l", ref _ic3472[1035]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3474 in new JsIter(stands_768)) {
V o_3475 = default;
o_3475 = _k3474;
V fr_3476 = default;
fr_3476 = (Gt(GetC(o_3475, "d", ref _ic3472[1036]), riderD_769) ? V.True : V.False);
if (!SEq(fr_3476, GetC(o_3475, "fr", ref _ic3472[1037]))) {
Call(sortIn_770, V.Undef, o_3475, fr_3476);
}
}
}
ride_3468 = ((SEqS(GetC(st_832, "phase", ref _ic3472[1038]), "ride") || SEqS(GetC(st_832, "phase", ref _ic3472[1039]), "ramp")) ? V.True : V.False);
bob_3469 = (Truthy((ride_3468 is var _t3477 && !Truthy(_t3477) ? _t3477 : (LeN(GetC(st_832, "ha", ref _ic3472[1041]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3463) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_832, "v", ref _ic3472[1040])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3470 = CallT(scr_833, V.Undef, GetC(st_832, "s", ref _ic3472[1042]), GetC(st_832, "l", ref _ic3472[1043]), GetC(st_832, "h", ref _ic3472[1044]));
InvokeC(me_820, "set", ref _mc3473[460], p_3470.Get(0), Add(p_3470.Get(1), ((V)(((5D + bob_3469) * ToNum(GetC(st_832, "z", ref _ic3472[1045])))))), ((V)((K_54 * ToNum(GetC(st_832, "z", ref _ic3472[1046]))))));
InvokeC(me_820, "rot", ref _mc3473[461], (SEqS(GetC(st_832, "phase", ref _ic3472[1054]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_832, "vh", ref _ic3472[1047]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_832, "phase", ref _ic3472[1053]), "ramp") ? (((-(ToNum(Call(HS_62, V.Undef, GetC(st_832, "s", ref _ic3472[1048]))) - SH_50)) / RH_49) * 16D) : (((SEqS(GetC(st_832, "phase", ref _ic3472[1050]), "ride") && GtN(GetC(st_832, "s", ref _ic3472[1051]), SD0_56)) && LtN(GetC(st_832, "s", ref _ic3472[1052]), DS1_61)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_832, "s", ref _ic3472[1049])) - SD0_56)) / (DS1_61 - SD0_56)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_832, "phase", ref _ic3472[1055]), "fly") && GeN(GetC(st_832, "lipV", ref _ic3472[1056]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3468 is var _t3478 && !Truthy(_t3478) ? _t3478 : (LeN(GetC(st_832, "ha", ref _ic3472[1057]), 1D) ? V.True : V.False)) is var _t3479 && !Truthy(_t3479) ? _t3479 : (GtN(GetC(st_832, "v", ref _ic3472[1058]), 42D) ? V.True : V.False)))) {
OpSetC(st_832, "trail", 1, dt_3464, ref _ic3472[1059]);
if (LeN(GetC(st_832, "trail", ref _ic3472[1060]), 0D)) {
Tup q_3480 = default;
SetC(st_832, "trail", ((V)((GtN(GetC(st_832, "v", ref _ic3472[1062]), 85D) ? 0.045 : (GtN(GetC(st_832, "v", ref _ic3472[1061]), 65D) ? 0.056 : 0.07)))), ref _ic3472[1063]);
q_3480 = CallT(scr_833, V.Undef, ((V)((ToNum(GetC(st_832, "s", ref _ic3472[1064])) - 14D))), GetC(st_832, "l", ref _ic3472[1065]), GetC(st_832, "h", ref _ic3472[1066]));
Invoke(ctx_736, "burst", q_3480.Get(0), ((V)((ToNum(q_3480.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_832, "v", ref _ic3472[1067]), 80D) ? 1D : 0D)) + (GtN((GetC(st_832, "nitro", ref _ic3472[1068]) is var _t3481 && Truthy(_t3481) ? _t3481 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[181], _ln[181], ((V)((60D + (ToNum(GetC(st_832, "v", ref _ic3472[1069])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
nI_3471 = (Truthy(ride_3468) ? (ToNum((GetC(st_832, "nitro", ref _ic3472[1070]) is var _t3482 && Truthy(_t3482) ? _t3482 : ((V)(0D)))) * ToNum((GetC(st_832, "nk", ref _ic3472[1071]) is var _t3483 && Truthy(_t3483) ? _t3483 : ((V)(0D))))) : 0D);
if ((nI_3471 > 0.02)) {
JsStrBuf d_3484 = null;
if (!(Truthy(GetC(st_832, "nS", ref _ic3472[1072])))) {
SetC(st_832, "nS", Arr(), ref _ic3472[1073]);
}
while (LtN(GetLen(GetC(st_832, "nS", ref _ic3472[1074])), 9D)) {
PushC(GetC(st_832, "nS", ref _ic3472[1079]), ref _mc3473[465], Lit(ref _sh[182], _ln[182], Add(Add(GetC(st_832, "s", ref _ic3472[1075]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3472[1076]), "random", ref _mc3473[462])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3472[1077]), "random", ref _mc3473[463])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3472[1078]), "random", ref _mc3473[464])) * 90D))))));
}
d_3484 = JsStrBuf.Local("");
{
foreach (V _k3485 in new JsIter(GetC(st_832, "nS", ref _ic3472[1080]))) {
V q_3486 = default;
q_3486 = _k3485;
Tup a_3487 = default;
Tup b_3488 = default;
OpSetC(q_3486, "s", 1, ((V)((((ToNum(GetC(st_832, "v", ref _ic3472[1081])) * KV_40) * 0.9) * ToNum(dt_3464)))), ref _ic3472[1082]);
if ((LtN(GetC(q_3486, "s", ref _ic3472[1083]), (ToNum(GetC(st_832, "s", ref _ic3472[1084])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3486, "l", ref _ic3472[1085])) - ToNum(GetC(st_832, "l", ref _ic3472[1086])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3486, "s", ref _ic3472[1087])) - ToNum(GetC(st_832, "s", ref _ic3472[1088])))) < 60D)))) {
SetC(q_3486, "s", Add(Add(GetC(st_832, "s", ref _ic3472[1089]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3472[1090]), "random", ref _mc3473[466])) * 450D)))), ref _ic3472[1091]);
SetC(q_3486, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3472[1092]), "random", ref _mc3473[467])) * 2D) - 1D) * 0.92))), ref _ic3472[1093]);
}
a_3487 = CallT(scr_833, V.Undef, GetC(q_3486, "s", ref _ic3472[1094]), GetC(q_3486, "l", ref _ic3472[1095]), Add(Call(HS_62, V.Undef, GetC(q_3486, "s", ref _ic3472[1096])), ((V)(1D))));
b_3488 = CallT(scr_833, V.Undef, Add(GetC(q_3486, "s", ref _ic3472[1097]), ((V)((ToNum(GetC(q_3486, "n", ref _ic3472[1098])) * (0.6 + nI_3471))))), GetC(q_3486, "l", ref _ic3472[1099]), Add(Call(HS_62, V.Undef, Add(GetC(q_3486, "s", ref _ic3472[1100]), GetC(q_3486, "n", ref _ic3472[1101]))), ((V)(1D))));
d_3484.S("M").V(Call(r2_20, V.Undef, a_3487.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3487.Get(1))).S("L").V(Call(r2_20, V.Undef, b_3488.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_3488.Get(1)));
}
}
InvokeC(nStreak_812, "setAttribute", ref _mc3473[468], ((V)("d")), ((V)(d_3484.Str)));
InvokeC(nStreak_812, "setAttribute", ref _mc3473[469], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3471 * 1.6)))))));
SetC(st_832, "nOn", ((V)(1D)), ref _ic3472[1102]);
} else {
if (Truthy(GetC(st_832, "nOn", ref _ic3472[1103]))) {
SetC(st_832, "nOn", ((V)(0D)), ref _ic3472[1104]);
InvokeC(nStreak_812, "setAttribute", ref _mc3473[470], ((V)("d")), ((V)("M0 0")));
InvokeC(nStreak_812, "setAttribute", ref _mc3473[471], ((V)("opacity")), ((V)(0D)));
}
}
if (Truthy((ride_3468 is var _t3489 && !Truthy(_t3489) ? _t3489 : (GtN(GetC(st_832, "boostT", ref _ic3472[1105]), 0D) ? V.True : V.False)))) {
OpSetC(st_832, "sparkT", 1, dt_3464, ref _ic3472[1106]);
if (LeN(GetC(st_832, "sparkT", ref _ic3472[1107]), 0D)) {
Tup q_3490 = default;
SetC(st_832, "sparkT", ((V)(0.05)), ref _ic3472[1108]);
q_3490 = CallT(scr_833, V.Undef, ((V)((ToNum(GetC(st_832, "s", ref _ic3472[1109])) - 10D))), GetC(st_832, "l", ref _ic3472[1110]), Add(GetC(st_832, "h", ref _ic3472[1111]), ((V)(20D))));
Invoke(ctx_736, "burst", q_3490.Get(0), q_3490.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[183], _ln[183], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__852 = Fn((V _self3491, int _argc3492, V dt_3498, V t_3499, V _a3496, V _a3497, V[] _rest3493) => {
MC[] _mc3507 = _mc;
IC[] _ic3506 = _ic;
V v_3500 = default;
V go_3501 = default;
V sk_3502 = default;
double spd_3503 = 0;
double n_3504 = 0;
Tup me0_3505 = default;
if (_self3491.IsNullish) _self3491 = GlobalV;
v_3500 = GetC(st_832, "v", ref _ic3506[1112]);
Call(meter_811, V.Undef, v_3500);
SetC(GetC(hud_766, "style", ref _ic3506[1114]), "opacity", ((V)((SEqS(GetC(st_832, "phase", ref _ic3506[1113]), "ready") ? 0D : 1D))), ref _ic3506[1115]);
if ((SEqS(GetC(st_832, "phase", ref _ic3506[1116]), "ride") || SEqS(GetC(st_832, "phase", ref _ic3506[1117]), "ramp"))) {
InvokeC(ctx_736, "timer", ref _mc3507[472], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_47 - ToNum(GetC(st_832, "s", ref _ic3506[1118]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_832, "phase", ref _ic3506[1119]), "ready") || SEqS(GetC(st_832, "phase", ref _ic3506[1120]), "pool"))) {
InvokeC(ctx_736, "timer", ref _mc3507[473], ((V)("")));
}
}
if (SEqS(GetC(st_832, "phase", ref _ic3506[1121]), "pool")) {
return default;
}
go_3501 = (((SEqS(GetC(st_832, "phase", ref _ic3506[1122]), "ride") || SEqS(GetC(st_832, "phase", ref _ic3506[1123]), "ramp")) || SEqS(GetC(st_832, "phase", ref _ic3506[1124]), "fly")) ? V.True : V.False);
sk_3502 = (Truthy(go_3501) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3500) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3503 = (((ToNum(v_3500) * KV_40) * ToNum(GetC(st_832, "z", ref _ic3506[1125]))) * 1.7);
n_3504 = Round((6D + (12D * ToNum(sk_3502))));
me0_3505 = CallT(scr_833, V.Undef, GetC(st_832, "s", ref _ic3506[1126]), GetC(st_832, "l", ref _ic3506[1127]), Add(GetC(st_832, "h", ref _ic3506[1128]), ((V)(30D))));
InvokeC(lines_814, "forEach", ref _mc3507[481], Fn((V _arrowThis3516, int _argc3508, V q_3514, V i_3515, V _a3512, V _a3513, V[] _rest3509) => {
MC[] _mc3520 = _mc;
IC[] _ic3519 = _ic;
V on_3517 = default;
double len_3518 = 0;
on_3517 = ((LtN(i_3515, n_3504) && GtN(sk_3502, 0D)) ? V.True : V.False);
OpSetC(q_3514, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3503) * ToNum(dt_3498)) * ToNum(GetC(q_3514, "n", ref _ic3519[1129]))))), ref _ic3519[1130]);
OpSetC(q_3514, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3503) * ToNum(dt_3498)) * ToNum(GetC(q_3514, "n", ref _ic3519[1131]))))), ref _ic3519[1132]);
if ((((LtN(GetC(q_3514, "x", ref _ic3519[1133]), (-120D)) || LtN(GetC(q_3514, "y", ref _ic3519[1134]), (-120D))) || Gt(GetC(q_3514, "x", ref _ic3519[1135]), Add(W_739, ((V)(200D))))) || Gt(GetC(q_3514, "y", ref _ic3519[1136]), Add(H_740, ((V)(200D)))))) {
if (Truthy(GetC(q_3514, "near", ref _ic3519[1137]))) {
SetC(q_3514, "x", Add(Add(me0_3505.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3519[1138]), "random", ref _mc3520[474])) * 160D)))), ref _ic3519[1139]);
SetC(q_3514, "y", ((V)(((ToNum(me0_3505.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3519[1140]), "random", ref _mc3520[475])) * 80D)))), ref _ic3519[1141]);
} else {
SetC(q_3514, "x", ((V)((ToNum(W_739) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3519[1142]), "random", ref _mc3520[476])) * 0.9))))), ref _ic3519[1143]);
SetC(q_3514, "y", ((V)((ToNum(H_740) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3519[1144]), "random", ref _mc3520[477])) * 1.05))))), ref _ic3519[1145]);
if (((Lt(GetC(q_3514, "x", ref _ic3519[1146]), W_739) && Lt(GetC(q_3514, "y", ref _ic3519[1147]), H_740)) && LtN(InvokeC(GV("Math", ref _ic3519[1148]), "random", ref _mc3520[478]), 0.6))) {
SetC(q_3514, "x", Add(W_739, ((V)(20D))), ref _ic3519[1149]);
}
}
}
len_3518 = ((24D + (120D * ToNum(sk_3502))) * ToNum(GetC(q_3514, "n", ref _ic3519[1150])));
InvokeC(GetC(q_3514, "e", ref _ic3519[1153]), "setAttribute", ref _mc3520[479], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3514, "x", ref _ic3519[1151]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3514, "y", ref _ic3519[1152]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3518))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3518))))).End())));
InvokeC(GetC(q_3514, "e", ref _ic3519[1155]), "setAttribute", ref _mc3520[480], ((V)("opacity")), (Truthy(on_3517) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3514, "near", ref _ic3519[1154])) ? 0.85 : 0.6) * ToNum(sk_3502))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3521 = default;
V NOTUBE_3522 = default;
mk0_3521 = GetC(ctx_736, "creature", ref _ic3523[1156]);
NOTUBE_3522 = Fn((V _arrowThis3531, int _argc3524, V I_3530, V _a3527, V _a3528, V _a3529, V[] _rest3525) => {
IC[] _ic3538 = _ic;
V D_3532 = default;
V SMf_3533 = default;
double RT_3534 = 0;
V kx_3535 = default;
double pawY_3536 = 0;
V last_3537 = default;
D_3532 = (I_3530 is var _t3539 && !Truthy(_t3539) ? _t3539 : GetC(I_3530, "D", ref _ic3538[1157]));
if (Truthy((((!(Truthy(D_3532)) || !(Truthy(GetC(D_3532, "arms", ref _ic3538[1158])))) ? V.True : V.False) is var _t3540 && Truthy(_t3540) ? _t3540 : GetC(D_3532, "wing", ref _ic3538[1159])))) {
return V.Null;
}
SMf_3533 = Fn((V _arrowThis3548, int _argc3541, V x_3547, V _a3544, V _a3545, V _a3546, V[] _rest3542) => {
x_3547 = ((V)(Max(0D, Min(1D, ToNum(x_3547)))));
return ((V)(((ToNum(x_3547) * ToNum(x_3547)) * (3D - (2D * ToNum(x_3547))))));
return default;
}, 1, "", true);
RT_3534 = 7.2;
kx_3535 = (Truthy(GetC(I_3530, "mapHand", ref _ic3538[1163])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3532, "arms", ref _ic3538[1160]), 0), "e", ref _ic3538[1161]), 0)))) / 18D)))) : (GetC(I_3530, "hkx", ref _ic3538[1162]) is var _t3549 && Truthy(_t3549) ? _t3549 : ((V)(1D))));
pawY_3536 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3532, "arms", ref _ic3538[1164]), 0), "e", ref _ic3538[1165]), 1), GetI(GetC(GetI(GetC(D_3532, "arms", ref _ic3538[1166]), 1), "e", ref _ic3538[1167]), 1))) / 2D);
last_3537 = NewObj(0).V;
return Fn((V _arrowThis3557, int _argc3550, V p_3556, V _a3553, V _a3554, V _a3555, V[] _rest3551) => {
MC[] _mc3570 = _mc;
IC[] _ic3559 = _ic;
V LP_3558 = default;
if (Truthy((GetC(I_3530, "E", ref _ic3559[1168]) is var _t3560 && !Truthy(_t3560) ? _t3560 : GetC(GetC(I_3530, "E", ref _ic3559[1169]), "armT", ref _ic3559[1170])))) {
InvokeC(GetC(GetC(I_3530, "E", ref _ic3559[1175]), "armT", ref _ic3559[1176]), "forEach", ref _mc3570[482], Fn((V _arrowThis3568, int _argc3561, V e_3567, V _a3564, V _a3565, V _a3566, V[] _rest3562) => {
IC[] _ic3569 = _ic;
if (!SEqS(GetC(GetC(e_3567, "style", ref _ic3569[1171]), "display", ref _ic3569[1172]), "none")) {
SetC(GetC(e_3567, "style", ref _ic3569[1173]), "display", ((V)("none")), ref _ic3569[1174]);
}
return default;
}, 1, "", true));
}
p_3556 = Object_assign(NewObj(0).V, (p_3556 is var _t3571 && Truthy(_t3571) ? _t3571 : NewObj(0).V));
LP_3558 = (GetC(I_3530, "lastP", ref _ic3559[1177]) is var _t3572 && Truthy(_t3572) ? _t3572 : NewObj(0).V);
InvokeC(GetC(D_3532, "arms", ref _ic3559[1190]), "forEach", ref _mc3570[484], Fn((V _arrowThis3580, int _argc3573, V a_3579, V _a3576, V _a3577, V _a3578, V[] _rest3574) => {
MC[] _mc3611 = _mc;
IC[] _ic3601 = _ic;
V Lf_3581 = default;
V kA_3582 = default;
V kX_3583 = default;
V kY_3584 = default;
double av_3585 = 0;
double wr_3586 = 0;
double ang_3587 = 0;
double cs_3588 = 0;
double sn_3589 = 0;
V px_3590 = default;
V py_3591 = default;
double vx_3592 = 0;
double vy_3593 = 0;
double cx_3594 = 0;
V cy_3595 = default;
double sx_3596 = 0;
V sy_3597 = default;
double dx_3598 = 0;
double dy_3599 = 0;
double L_3600 = 0;
Lf_3581 = (LtN(GetC(a_3579, "side", ref _ic3601[1178]), 0D) ? V.True : V.False);
kA_3582 = ((V)((Truthy(Lf_3581) ? "armL" : "armR")));
kX_3583 = ((V)((Truthy(Lf_3581) ? "hLx" : "hRx")));
kY_3584 = ((V)((Truthy(Lf_3581) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3556, kX_3583) is var _t3602 && Truthy(_t3602) ? _t3602 : GetK(p_3556, kY_3584)))) {
return default;
}
av_3585 = (ToNum(Add((GetK(p_3556, kA_3582) is var _t3603 && Truthy(_t3603) ? _t3603 : ((V)(0D))), (GetK(LP_3558, kA_3582) is var _t3604 && Truthy(_t3604) ? _t3604 : ((V)(0D))))) - ToNum((GetK(last_3537, kA_3582) is var _t3605 && Truthy(_t3605) ? _t3605 : ((V)(0D)))));
wr_3586 = H3606((System.Math.Abs(av_3585) / 45D));
ang_3587 = ((((Truthy(Lf_3581) ? av_3585 : (-av_3585)) + (((Truthy(Lf_3581) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3579, "e", ref _ic3601[1179]), 4))) * wr_3586)) * System.Math.PI) / 180D);
cs_3588 = FdLibm.Cos(ang_3587);
sn_3589 = FdLibm.Sin(ang_3587);
px_3590 = GetI(GetC(a_3579, "pivot", ref _ic3601[1180]), 0);
py_3591 = GetI(GetC(a_3579, "pivot", ref _ic3601[1181]), 1);
vx_3592 = (ToNum(GetI(GetC(a_3579, "e", ref _ic3601[1182]), 0)) - ToNum(px_3590));
vy_3593 = (ToNum(GetI(GetC(a_3579, "e", ref _ic3601[1183]), 1)) - ToNum(py_3591));
cx_3594 = (((ToNum(Add(px_3590, ((V)((vx_3592 * cs_3588))))) - (vy_3593 * sn_3589)) + (ToNum((GetC(I_3530, "ed", ref _ic3601[1184]) is var _t3607 && Truthy(_t3607) ? _t3607 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3530, "mapHand", ref _ic3601[1186])) ? ((ToNum(GetC(a_3579, "side", ref _ic3601[1185])) * 7D) * wr_3586) : 0D));
cy_3595 = Add(Add(py_3591, ((V)((vx_3592 * sn_3589)))), ((V)((vy_3593 * cs_3588))));
sx_3596 = (ToNum(px_3590) - (ToNum(GetC(a_3579, "side", ref _ic3601[1187])) * 1.2));
sy_3597 = Add(py_3591, ((V)(1.5)));
dx_3598 = (cx_3594 - sx_3596);
dy_3599 = (ToNum(cy_3595) - ToNum(sy_3597));
L_3600 = Hypot(dx_3598, dy_3599);
if ((L_3600 > RT_3534)) {
double f_3608 = 0;
double ox_3609 = 0;
double oy_3610 = 0;
f_3608 = (RT_3534 / L_3600);
ox_3609 = ((sx_3596 + (dx_3598 * f_3608)) - cx_3594);
oy_3610 = (ToNum(Add(sy_3597, ((V)((dy_3599 * f_3608))))) - ToNum(cy_3595));
SetK(p_3556, kX_3583, ((V)((ox_3609 / ToNum(kx_3535)))));
SetK(p_3556, kY_3584, ((V)((Truthy((GetC(I_3530, "mapHand", ref _ic3601[1188]) is var _t3612 && !Truthy(_t3612) ? _t3612 : GetC(I_3530, "toM", ref _ic3601[1189]))) ? (ToNum(GetI(InvokeC(I_3530, "toM", ref _mc3611[483], ((V)(0D)), ((V)((pawY_3536 + oy_3610)))), 1)) - 76D) : oy_3610))));
}
return default;
}, 1, "", true));
last_3537 = Lit(ref _sh[184], _ln[184], (GetC(p_3556, "armL", ref _ic3559[1191]) is var _t3613 && Truthy(_t3613) ? _t3613 : ((V)(0D))), (GetC(p_3556, "armR", ref _ic3559[1192]) is var _t3614 && Truthy(_t3614) ? _t3614 : ((V)(0D))));
return p_3556;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_736, "creature", Fn((V _arrowThis3623, int _argc3615, V k_3621, V o_3622, V _a3619, V _a3620, V[] _rest3616) => {
MC[] _mc3625 = _mc;
IC[] _ic3626 = _ic;
V c_3624 = default;
c_3624 = InvokeC(mk0_3521, "call", ref _mc3625[485], ctx_736, k_3621, o_3622);
if (Truthy(((GetC(c_3624, "I", ref _ic3626[1193]) is var _t3627 && !Truthy(_t3627) ? _t3627 : GetC(GetC(c_3624, "I", ref _ic3626[1194]), "D", ref _ic3626[1195])) is var _t3628 && !Truthy(_t3628) ? _t3628 : GetC(GetC(GetC(c_3624, "I", ref _ic3626[1196]), "D", ref _ic3626[1197]), "wing", ref _ic3626[1198])))) {
V p0_3629 = default;
double ph_3630 = 0;
p0_3629 = InvokeC(GetC(c_3624, "pose", ref _ic3626[1199]), "bind", ref _mc3625[486], c_3624);
ph_3630 = (ToNum(InvokeC(GV("Math", ref _ic3626[1200]), "random", ref _mc3625[487])) * 6D);
SetC(c_3624, "pose", Fn((V _arrowThis3638, int _argc3631, V p_3637, V _a3634, V _a3635, V _a3636, V[] _rest3632) => {
MC[] _mc3642 = _mc;
IC[] _ic3639 = _ic;
if (Truthy((p_3637 is var _t3640 && !Truthy(_t3640) ? _t3640 : ((GtN(GetC(p_3637, "armL", ref _ic3639[1201]), 115D) || GtN(GetC(p_3637, "armR", ref _ic3639[1202]), 115D)) ? V.True : V.False)))) {
double f_3641 = 0;
f_3641 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3639[1203]), "now", ref _mc3642[488])) / 1000D) * 26D) + ph_3630))));
p_3637 = Object_assign(NewObj(0).V, p_3637);
if (GtN(GetC(p_3637, "armL", ref _ic3639[1204]), 115D)) {
SetC(p_3637, "armL", ((V)(f_3641)), ref _ic3639[1205]);
}
if (GtN(GetC(p_3637, "armR", ref _ic3639[1206]), 115D)) {
SetC(p_3637, "armR", ((V)(f_3641)), ref _ic3639[1207]);
}
}
return Call(p0_3629, V.Undef, p_3637);
return default;
}, 1, "", true), ref _ic3626[1208]);
} else {
V NT_3643 = default;
NT_3643 = (Truthy(GetC(c_3624, "I", ref _ic3626[1210])) ? Call(NOTUBE_3522, V.Undef, GetC(c_3624, "I", ref _ic3626[1209])) : V.Null);
if (Truthy(NT_3643)) {
V p0_3644 = default;
p0_3644 = InvokeC(GetC(c_3624, "pose", ref _ic3626[1211]), "bind", ref _mc3625[489], c_3624);
SetC(c_3624, "pose", Fn((V _arrowThis3652, int _argc3645, V p_3651, V _a3648, V _a3649, V _a3650, V[] _rest3646) => {
return Call(p0_3644, V.Undef, Call(NT_3643, V.Undef, p_3651));
}, 1, "", true), ref _ic3626[1212]);
if (Truthy((GetC(GetC(c_3624, "I", ref _ic3626[1213]), "E", ref _ic3626[1214]) is var _t3653 && !Truthy(_t3653) ? _t3653 : GetC(GetC(GetC(c_3624, "I", ref _ic3626[1215]), "E", ref _ic3626[1216]), "armT", ref _ic3626[1217])))) {
InvokeC(GetC(GetC(GetC(c_3624, "I", ref _ic3626[1220]), "E", ref _ic3626[1221]), "armT", ref _ic3626[1222]), "forEach", ref _mc3625[490], Fn((V _arrowThis3661, int _argc3654, V e_3660, V _a3657, V _a3658, V _a3659, V[] _rest3655) => {
IC[] _ic3662 = _ic;
return SetC(GetC(e_3660, "style", ref _ic3662[1218]), "display", ((V)("none")), ref _ic3662[1219]);
}, 1, "", true));
}
}
}
return c_3624;
return default;
}, 2, "", true), ref _ic3523[1223]);
}
{ V _t3663 = ctx_736;
if (_t3663.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3663));
{ V _t3664 = Get(_t3663, "bg");
bg_737 = _t3664; }
{ V _t3665 = Get(_t3663, "fg");
fg_738 = _t3665; }
{ V _t3666 = Get(_t3663, "W");
W_739 = _t3666; }
{ V _t3667 = Get(_t3663, "H");
H_740 = _t3667; } }
Call(css_87, V.Undef);
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3523[1224]), "_opt", ref _ic3523[1225]) is var _t3668 && Truthy(_t3668) ? _t3668 : ((V)("orange")));
slideBg_742 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[185], _ln[185], ((V)((-20D))), ((V)((-20D))), Add(W_739, ((V)(40D))), Add(H_740, ((V)(40D))), ((V)("#84c35b"))), bg_737);
wL_743 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_737);
gMow_744 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawn_745 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawnFar_746 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_737), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3523[1226]);
{
JsStrBuf m_3669 = null;
m_3669 = JsStrBuf.Local("");
{
double s_3670 = 0;
s_3670 = (-3000D);
while (true) {
if (!((s_3670 < (LEN_47 + 3000D)))) break;
m_3669.V(Call(quad_33, V.Undef, ((V)(s_3670)), ((V)((s_3670 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3670 = (s_3670 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)(m_3669.Str)), ((V)("#8ec866"))), gMow_744);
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
meSh_767 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[190], _ln[190], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3523[1227])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3523[1228])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_754);
stands_768 = Arr();
riderD_769 = ((V)(0D));
chunks_773 = New(GV("Map", ref _ic3523[1229]));
Lp_774 = Fn((V _arrowThis3678, int _argc3672, V px_1000, V _a3675, V _a3676, V _a3677, V[] _rest3673) => {
return ((V)((ToNum(px_1000) / 52D)));
}, 1, "", true);
post_775 = Fn((V _arrowThis3691, int _argc3679, V L_3685, V s_3686, V l_3687, V h0_3688, V[] _rest3680) => {
IC[] _ic3692 = _ic;
V h1_3689 = default;
V w_3690 = default;
h1_3689 = (_argc3679 > 4 ? _rest3680[0] : V.Undef);
w_3690 = (_argc3679 > 5 ? _rest3680[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3686, l_3687, h0_3688))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3686, l_3687, h1_3689))).S("\" stroke=\"").V(GetC(L_3685, "postD", ref _ic3692[1230])).S("\" stroke-width=\"").V(Add((w_3690 is var _t3693 && Truthy(_t3693) ? _t3693 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3686, l_3687, h0_3688))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3686, l_3687, h1_3689))).S("\" stroke=\"").V(GetC(L_3685, "post", ref _ic3692[1231])).S("\" stroke-width=\"").V((w_3690 is var _t3694 && Truthy(_t3694) ? _t3694 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_776 = Fn((V _arrowThis3703, int _argc3695, V a_3701, V b_3702, V _a3699, V _a3700, V[] _rest3696) => {
MC[] _mc3707 = _mc;
V o_3704 = default;
V s_3705 = default;
o_3704 = Arr();
s_3705 = a_3701;
while (Lt(s_3705, b_3702)) {
double e_3706 = 0;
e_3706 = Min(ToNum(b_3702), ToNum(((LtN(s_3705, (DS1_61 + 20D)) || GtN(s_3705, (RS_48 - 20D))) ? Add(s_3705, ((V)(24D))) : b_3702)));
PushC(o_3704, ref _mc3707[491], Arr(s_3705, ((V)(e_3706))));
s_3705 = ((V)(e_3706));
}
return o_3704;
return default;
}, 2, "", true);
qh_777 = Fn((V _arrowThis3719, int _argc3708, V a_3714, V b_3715, V l0_3716, V l1_3717, V[] _rest3709) => {
MC[] _mc3732 = _mc;
V dh_3718 = default;
dh_3718 = (_argc3708 > 4 ? _rest3709[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3714, b_3715), "map", ref _mc3732[492], Fn((V _arrowThis3731, int _argc3720, V _a3722, V _a3723, V _a3724, V _a3725, V[] _rest3721) => {
V x_3728 = default;
V y_3730 = default;
{ V _t3726 = ListOf(_a3722);
{ V _t3727 = GetIdx(_t3726, 0D);
x_3728 = _t3727; }
{ V _t3729 = GetIdx(_t3726, 1D);
y_3730 = _t3729; }
}
return Call(quad_33, V.Undef, x_3728, y_3730, l0_3716, l1_3717, Add(Call(HS_62, V.Undef, x_3728), dh_3718), Add(Call(HS_62, V.Undef, y_3730), dh_3718));
}, 1, "", true)), "join", ref _mc3732[493], ((V)("")));
}, 5, "", true);
strip_778 = Fn((V _arrowThis3744, int _argc3733, V a_3739, V b_3740, V l_3741, V h0_3742, V[] _rest3734) => {
MC[] _mc3757 = _mc;
V h1_3743 = default;
h1_3743 = (_argc3733 > 4 ? _rest3734[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3739, b_3740), "map", ref _mc3757[494], Fn((V _arrowThis3756, int _argc3745, V _a3747, V _a3748, V _a3749, V _a3750, V[] _rest3746) => {
V x_3753 = default;
V y_3755 = default;
{ V _t3751 = ListOf(_a3747);
{ V _t3752 = GetIdx(_t3751, 0D);
x_3753 = _t3752; }
{ V _t3754 = GetIdx(_t3751, 1D);
y_3755 = _t3754; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3753, l_3741, Add(Call(HS_62, V.Undef, x_3753), h0_3742)), Call(Wp_29, V.Undef, y_3755, l_3741, Add(Call(HS_62, V.Undef, y_3755), h0_3742)), Call(Wp_29, V.Undef, y_3755, l_3741, Add(Call(HS_62, V.Undef, y_3755), h1_3743)), Call(Wp_29, V.Undef, x_3753, l_3741, Add(Call(HS_62, V.Undef, x_3753), h1_3743))));
}, 1, "", true)), "join", ref _mc3757[495], ((V)("")));
}, 5, "", true);
edge2_779 = Fn((V _arrowThis3768, int _argc3758, V a_3764, V b_3765, V l_3766, V dh_3767, V[] _rest3759) => {
MC[] _mc3781 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3764, l_3766, Add(Call(HS_62, V.Undef, a_3764), dh_3767)))).V(InvokeC(InvokeC(Call(spans_776, V.Undef, a_3764, b_3765), "map", ref _mc3781[496], Fn((V _arrowThis3780, int _argc3769, V _a3771, V _a3772, V _a3773, V _a3774, V[] _rest3770) => {
V x_3777 = default;
V y_3779 = default;
{ V _t3775 = ListOf(_a3771);
{ V _t3776 = GetIdx(_t3775, 0D);
x_3777 = _t3776; }
{ V _t3778 = GetIdx(_t3775, 1D);
y_3779 = _t3778; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3779, l_3766, Add(Call(HS_62, V.Undef, y_3779), dh_3767)))).End()));
}, 1, "", true)), "join", ref _mc3781[497], ((V)("")))).End()));
}, 4, "", true);
SHL_781 = new Tup(((V)((-3.05))), ((V)((-1.05))));
shadow_782 = Fn((V _arrowThis3790, int _argc3782, V a_3788, V b_3789, V _a3786, V _a3787, V[] _rest3783) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3788, b_3789, ((V)((ToNum(SHL_781.Get(0)) - 0.12))), Add(SHL_781.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3788, b_3789, SHL_781.Get(0), SHL_781.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_783 = Fn((V _arrowThis3799, int _argc3791, V a_3797, V b_3798, V _a3795, V _a3796, V[] _rest3792) => {
IC[] _ic3801 = _ic;
V L_3800 = default;
L_3800 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3797, b_3798, ((V)(1D)), ((V)(0D)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3800, "face", ref _ic3801[1232])).S("\"/><path d=\"").V(Call(qh_777, V.Undef, a_3797, b_3798, ((V)(1D)), ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3800, "top", ref _ic3801[1233])).S("\" stroke=\"").V(GetC(L_3800, "side", ref _ic3801[1234])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3800, "ol", ref _ic3801[1237])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3797, b_3798, ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3800, "ol", ref _ic3801[1235])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3797, b_3798, ((V)(1D)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3800, "rim", ref _ic3801[1236])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_784 = Fn((V _arrowThis3810, int _argc3802, V a_3808, V b_3809, V _a3806, V _a3807, V[] _rest3803) => {
IC[] _ic3812 = _ic;
V L_3811 = default;
L_3811 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3808, b_3809, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3811, "side", ref _ic3812[1238])).S("\"/><path d=\"").V(Call(strip_778, V.Undef, a_3808, b_3809, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3811, "under", ref _ic3812[1239]) is var _t3813 && Truthy(_t3813) ? _t3813 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3811, "under", ref _ic3812[1240])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_777, V.Undef, a_3808, b_3809, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3811, "top", ref _ic3812[1241])).S("\" stroke=\"").V(GetC(L_3811, "side", ref _ic3812[1242])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3811, "ol", ref _ic3812[1245])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_779, V.Undef, a_3808, b_3809, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_779, V.Undef, a_3808, b_3809, ((V)((-1.12))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3811, "ol", ref _ic3812[1243])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_779, V.Undef, a_3808, b_3809, ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3811, "rim", ref _ic3812[1244])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_786 = Fn((V _arrowThis3823, int _argc3814, V par_3820, V el_3821, V i_3822, V _a3819, V[] _rest3815) => {
MC[] _mc3828 = _mc;
IC[] _ic3825 = _ic;
V @ref_3824 = default;
SetC(el_3821, "_i", i_3822, ref _ic3825[1246]);
@ref_3824 = V.Null;
{
V c_3826 = default;
c_3826 = GetC(par_3820, "firstChild", ref _ic3825[1247]);
while (true) {
if (!(Truthy(c_3826))) break;
if (Gt(GetC(c_3826, "_i", ref _ic3825[1248]), i_3822)) {
@ref_3824 = c_3826;
break;
}
c_3826 = GetC(c_3826, "nextSibling", ref _ic3825[1249]);
}
}
InvokeC(par_3820, "insertBefore", ref _mc3828[498], el_3821, @ref_3824);
return el_3821;
return default;
}, 3, "", true);
cloud_787 = Fn((V _arrowThis3837, int _argc3829, V k_3835, V @base_3836, V _a3833, V _a3834, V[] _rest3830) => {
MC[] _mc3852 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3835)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3836).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3852[499], Fn((V _arrowThis3851, int _argc3838, V _a3840, V _a3841, V _a3842, V _a3843, V[] _rest3839) => {
V x_3846 = default;
V y_3848 = default;
V r_3850 = default;
{ V _t3844 = ListOf(_a3840);
{ V _t3845 = GetIdx(_t3844, 0D);
x_3846 = _t3845; }
{ V _t3847 = GetIdx(_t3844, 1D);
y_3848 = _t3847; }
{ V _t3849 = GetIdx(_t3844, 2D);
r_3850 = _t3849; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3846).S("\" cy=\"").V(y_3848).S("\" r=\"").V(r_3850).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3852[500], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_792 = Arr();
nextI_793 = 0D;
alive_794 = Arr();
sp_799 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[191], _ln[191], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_740) - 58D)).S(")").End()))), hud_766);
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[192], _ln[192], ((V)("translate(0 0)"))), sp_799), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3523[1250]);
ARC_800 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_801 = (System.Math.PI * 36D);
arc_802 = Fn((V _arrowThis3862, int _argc3853, V st_3859, V w_3860, V o_3861, V _a3858, V[] _rest3854) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[193], _ln[193], ARC_800, ((V)("none")), st_3859, w_3860, ((V)("round"))), (o_3861 is var _t3863 && Truthy(_t3863) ? _t3863 : NewObj(0).V)), sp_799);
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
SetC(spTx_806, "textContent", ((V)("0")), ref _ic3523[1251]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[199], _ln[199], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_799), "textContent", ((V)("KM/H")), ref _ic3523[1252]);
tierG_807 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[200], _ln[200], ((V)("translate(0 36)"))), sp_799);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[201], _ln[201], ((V)((-48D))), ((V)((-8D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#6b4426")), ((V)(0.55))), tierG_807);
tierR_808 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[202], _ln[202], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_807);
tierTx_809 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[203], _ln[203], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_807);
spK_810 = (-1D);
nStreak_812 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[204], _ln[204], ((V)("M0 0")), ((V)("#ffffff")), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_765);
NLINES_813 = 0D;
lines_814 = Arr();
{
double i_3864 = 0;
i_3864 = 0D;
while (true) {
if (!((i_3864 < NLINES_813))) break;
PushC(lines_814, ref _mc3866[504], Lit(ref _sh[206], _ln[206], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[205], _ln[205], ((V)("#ffffff")), ((V)((NumTruthy((i_3864 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_765), ((V)((ToNum(InvokeC(GV("Math", ref _ic3523[1253]), "random", ref _mc3866[501])) * ToNum(W_739)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3523[1254]), "random", ref _mc3866[502])) * ToNum(H_740)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3523[1255]), "random", ref _mc3866[503])) * 0.8)))), ((i_3864 < 6D) ? V.True : V.False)));
i_3864++;
}
}
flash_815 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[207], _ln[207], ((V)((-10D))), ((V)((-10D))), Add(W_739, ((V)(20D))), Add(H_740, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_738);
AU_816 = V.Null;
me_820 = InvokeC(ctx_736, "creature", ref _mc3866[505], GetC(ctx_736, "playerKey", ref _ic3523[1256]), Lit(ref _sh[208], _ln[208], ((V)(58D))));
InvokeC(me_820, "depth", ref _mc3866[506], ((V)(0D)));
C0_821 = Arr(((V)(165D)), ((V)(135D)));
C1_822 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_823 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_824 = Arr(((V)(198D)), ((V)(152D)));
Z0_825 = 0.9;
tNow_826 = ((V)(0D));
friends_827 = V.Null;
pool_828 = V.Null;
dive_829 = V.Null;
WINGED_830 = (!(!(Truthy(((GetC(me_820, "I", ref _ic3523[1257]) is var _t3867 && !Truthy(_t3867) ? _t3867 : GetC(GetC(me_820, "I", ref _ic3523[1258]), "D", ref _ic3523[1259])) is var _t3868 && !Truthy(_t3868) ? _t3868 : GetC(GetC(GetC(me_820, "I", ref _ic3523[1260]), "D", ref _ic3523[1261]), "wing", ref _ic3523[1262]))))) ? V.True : V.False);
HUP_831 = Fn((V _arrowThis3876, int _argc3869, V q_3875, V _a3872, V _a3873, V _a3874, V[] _rest3870) => {
return (Truthy(WINGED_830) ? Lit(ref _sh[209], _ln[209], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3875) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3875) * 26D))))))) : Lit(ref _sh[210], _ln[210], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3875) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3875) * 13D) + 0.6))))))));
}, 1, "", true);
st_832 = Lit(ref _sh[211], _ln[211], ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_825)), ((V)(0D)), ((V)(ST0_57)), GetI(RIDE0_823, 0), GetI(RIDE0_823, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_833 = FnTup((V _arrowThis3886, int _argc3877, V s_3883, V l_3884, V h_3885, V _a3882, V[] _rest3878) => {
IC[] _ic3888 = _ic;
Tup p_3887 = default;
p_3887 = CallT(Wp_29, V.Undef, s_3883, l_3884, h_3885);
return new Tup(Add(GetC(st_832, "tx", ref _ic3888[1263]), ((V)((ToNum(GetC(st_832, "z", ref _ic3888[1264])) * ToNum(p_3887.Get(0)))))), Add(GetC(st_832, "ty", ref _ic3888[1265]), ((V)((ToNum(GetC(st_832, "z", ref _ic3888[1266])) * ToNum(p_3887.Get(1)))))));
return default;
}, 3, "", true);
pad_834 = V.Null;
drag_838 = V.Null;
api_839 = NewObj(15).Put("option", Fn((V _self3889, int _argc3890, V id_3896, V _a3893, V _a3894, V _a3895, V[] _rest3891) => {
MC[] _mc3898 = _mc;
if (_self3889.IsNullish) _self3889 = GlobalV;
look_741 = id_3896;
{
foreach (V _k3897 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc3898[507])).V)) {
V i_3899 = default;
i_3899 = _k3897;
Call(dropChunk_789, V.Undef, i_3899);
}
}
Call(buildStatic_791, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3900, int _argc3901, V _a3903, V _a3904, V _a3905, V _a3906, V[] _rest3902) => {
MC[] _mc3909 = _mc;
IC[] _ic3907 = _ic;
if (_self3900.IsNullish) _self3900 = GlobalV;
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3907[1267]), "_opt", ref _ic3907[1268]) is var _t3908 && Truthy(_t3908) ? _t3908 : look_741);
Call(reset_837, V.Undef);
SetC(st_832, "phase", ((V)("ride")), ref _ic3907[1269]);
SetC(st_832, "t0", tNow_826, ref _ic3907[1270]);
InvokeC(ctx_736, "hint", ref _mc3909[508], ((V)("")));
Call(padOn_835, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc3909[509]);
Call(windOn_817, V.Undef);
Call(GV("setTimeout", ref _ic3907[1273]), V.Undef, Fn((V _arrowThis3926, int _argc3920, V _a3922, V _a3923, V _a3924, V _a3925, V[] _rest3921) => {
MC[] _mc3928 = _mc;
IC[] _ic3927 = _ic;
return ((SEqS(GetC(st_832, "phase", ref _ic3927[1272]), "ride") ? V.True : V.False) is var _t3929 && !Truthy(_t3929) ? _t3929 : InvokeC(ctx_736, "toast", ref _mc3928[511], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_739) / 2D))), ((V)((ToNum(H_740) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self3930, int _argc3931, V p_3937, V _a3934, V _a3935, V _a3936, V[] _rest3932) => {
IC[] _ic3938 = _ic;
if (_self3930.IsNullish) _self3930 = GlobalV;
drag_838 = Lit(ref _sh[212], _ln[212], GetC(p_3937, "x", ref _ic3938[1274]), GetC(p_3937, "y", ref _ic3938[1275]), GetC(st_832, "tgt", ref _ic3938[1276]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self3939, int _argc3940, V p_3946, V _a3943, V _a3944, V _a3945, V[] _rest3941) => {
IC[] _ic3948 = _ic;
double d_3947 = 0;
if (_self3939.IsNullish) _self3939 = GlobalV;
if (!(Truthy(drag_838))) {
return default;
}
d_3947 = ((ToNum(GetC(p_3946, "x", ref _ic3948[1277])) - ToNum(GetC(drag_838, "x", ref _ic3948[1278]))) - (ToNum(GetC(p_3946, "y", ref _ic3948[1279])) - ToNum(GetC(drag_838, "y", ref _ic3948[1280]))));
if ((System.Math.Abs(d_3947) > 26D)) {
Call(lane_836, V.Undef, ((V)(((d_3947 > 0D) ? 1D : (-1D)))));
SetC(drag_838, "x", GetC(p_3946, "x", ref _ic3948[1281]), ref _ic3948[1282]);
SetC(drag_838, "y", GetC(p_3946, "y", ref _ic3948[1283]), ref _ic3948[1284]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self3949, int _argc3950, V _a3952, V _a3953, V _a3954, V _a3955, V[] _rest3951) => {
if (_self3949.IsNullish) _self3949 = GlobalV;
drag_838 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self3956, int _argc3957, V k_3963, V dn_3964, V _a3961, V _a3962, V[] _rest3958) => {
double d_3965 = 0;
if (_self3956.IsNullish) _self3956 = GlobalV;
d_3965 = ((((SEqS(k_3963, "ArrowUp") || SEqS(k_3963, "ArrowRight")) || SEqS(k_3963, "w")) || SEqS(k_3963, "d")) ? 1D : ((((SEqS(k_3963, "ArrowDown") || SEqS(k_3963, "ArrowLeft")) || SEqS(k_3963, "s")) || SEqS(k_3963, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_3965))) {
return default;
}
if (Truthy(dn_3964)) {
Call(lane_836, V.Undef, ((V)(d_3965)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis3972, int _argc3966, V _a3968, V _a3969, V _a3970, V _a3971, V[] _rest3967) => {
MC[] _mc3974 = _mc;
IC[] _ic3973 = _ic;
return Lit(ref _sh[213], _ln[213], GetC(st_832, "phase", ref _ic3973[1285]), ((V)(Round(ToNum(GetC(st_832, "s", ref _ic3973[1286]))))), ((V)(ToNum(InvokeC(GetC(st_832, "l", ref _ic3973[1287]), "toFixed", ref _mc3974[512], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_832, "v", ref _ic3973[1288]), "toFixed", ref _mc3974[513], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_832, "h", ref _ic3973[1289]))))), ((V)(Round(ToNum(GetC(st_832, "top", ref _ic3973[1290]))))), GetC(st_832, "boosts", ref _ic3973[1291]), GetC(st_832, "bonks", ref _ic3973[1292]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_826) - ToNum(GetC(st_832, "t0", ref _ic3973[1293]))) / 1000D))), "toFixed", ref _mc3974[514], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_832, "k", ref _ic3973[1294]), "toFixed", ref _mc3974[515], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_832, "lipV", ref _ic3973[1295]))))), ((V)(ToNum(InvokeC(GetC(st_832, "z", ref _ic3973[1296]), "toFixed", ref _mc3974[516], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self3975, int _argc3976, V k_3982, V _a3979, V _a3980, V _a3981, V[] _rest3977) => {
IC[] _ic3983 = _ic;
if (_self3975.IsNullish) _self3975 = GlobalV;
SetC(st_832, "bot", k_3982, ref _ic3983[1297]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self3984, int _argc3985, V v_3991, V _a3988, V _a3989, V _a3990, V[] _rest3986) => {
IC[] _ic3992 = _ic;
if (_self3984.IsNullish) _self3984 = GlobalV;
SetC(st_832, "v", v_3991, ref _ic3992[1298]);
SetC(st_832, "top", ((V)(Max(ToNum(GetC(st_832, "top", ref _ic3992[1299])), ToNum(v_3991)))), ref _ic3992[1300]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis3999, int _argc3993, V _a3995, V _a3996, V _a3997, V _a3998, V[] _rest3994) => {
MC[] _mc4010 = _mc;
return InvokeC(items_792, "map", ref _mc4010[518], FnTup((V _arrowThis4007, int _argc4000, V q_4006, V _a4003, V _a4004, V _a4005, V[] _rest4001) => {
MC[] _mc4009 = _mc;
IC[] _ic4008 = _ic;
return new Tup(GetC(q_4006, "t", ref _ic4008[1301]), ((V)(Round(ToNum(GetC(q_4006, "s", ref _ic4008[1302]))))), ((V)(ToNum(InvokeC(GetC(q_4006, "l", ref _ic4008[1303]), "toFixed", ref _mc4009[517], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis4017, int _argc4011, V _a4013, V _a4014, V _a4015, V _a4016, V[] _rest4012) => {
return look_741;
}, 0, "_look", true)).Put("_ff", Fn((V _self4018, int _argc4019, V sec_4025, V _a4022, V _a4023, V _a4024, V[] _rest4020) => {
MC[] _mc4031 = _mc;
IC[] _ic4028 = _ic;
double n_4026 = 0;
double tr_4027 = 0;
if (_self4018.IsNullish) _self4018 = GlobalV;
n_4026 = Round((ToNum(sec_4025) * 60D));
tr_4027 = (ToNum(tNow_826) - ToNum(GetC(st_832, "off", ref _ic4028[1304])));
{
double i_4029 = 0;
i_4029 = 0D;
while (true) {
if (!((i_4029 < n_4026))) break;
OpSetC(st_832, "off", 0, ((V)((1000D / 60D))), ref _ic4028[1305]);
InvokeC(api_839, "update", ref _mc4031[519], ((V)((1D / 60D))), ((V)(tr_4027)));
i_4029++;
}
}
return InvokeC(api_839, "_state", ref _mc4031[520]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4032, int _argc4033, V s_4039, V _a4036, V _a4037, V _a4038, V[] _rest4034) => {
MC[] _mc4040 = _mc;
if (_self4032.IsNullish) _self4032 = GlobalV;
InvokeC(me_820, "play", ref _mc4040[521], ((V)((GeN(s_4039, 2D) ? "happy" : "idle"))));
if (Truthy(friends_827)) {
InvokeC(friends_827, "forEach", ref _mc4040[523], Fn((V _arrowThis4048, int _argc4041, V f_4047, V _a4044, V _a4045, V _a4046, V[] _rest4042) => {
MC[] _mc4050 = _mc;
IC[] _ic4049 = _ic;
return InvokeC(GetC(f_4047, "c", ref _ic4049[1306]), "play", ref _mc4050[522], ((V)((GeN(s_4039, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4051, int _argc4052, V _a4054, V _a4055, V _a4056, V _a4057, V[] _rest4053) => {
if (_self4051.IsNullish) _self4051 = GlobalV;
Call(windOff_819, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4058, int _argc4059, V dt_4065, V t_4066, V _a4063, V _a4064, V[] _rest4060) => {
MC[] _mc4081 = _mc;
IC[] _ic4070 = _ic;
V L_4067 = default;
V E_4068 = default;
V fast_4069 = default;
if (_self4058.IsNullish) _self4058 = GlobalV;
t_4066 = Add(t_4066, GetC(st_832, "off", ref _ic4070[1307]));
tNow_826 = t_4066;
L_4067 = GetK(LOOK_66, look_741);
E_4068 = Lit(ref _sh[214], _ln[214], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_832, "phase", ref _ic4070[1308]), "ride") || SEqS(GetC(st_832, "phase", ref _ic4070[1309]), "ramp"))) {
double w_4071 = 0;
double nn_4072 = 0;
double hh_4073 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_832, "s", ref _ic4070[1310])) / LEN_47))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_832, "bot", ref _ic4070[1311]))) {
Call(botSteer_840, V.Undef, t_4066);
}
if (Truthy(GetC(st_832, "key", ref _ic4070[1312]))) {
SetC(st_832, "tgt", Call(cl_18, V.Undef, Add(GetC(st_832, "tgt", ref _ic4070[1313]), ((V)(((ToNum(GetC(st_832, "key", ref _ic4070[1314])) * 2.4) * ToNum(dt_4065))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4070[1315]);
}
w_4071 = ((GtN(GetC(st_832, "stun", ref _ic4070[1316]), 0D) ? 9D : 17D) * ToNum(GetC(L_4067, "steer", ref _ic4070[1317])));
nn_4072 = Max(1D, System.Math.Ceiling((ToNum(dt_4065) / 0.008)));
hh_4073 = (ToNum(dt_4065) / nn_4072);
{
double i_4074 = 0;
i_4074 = 0D;
while (true) {
if (!((i_4074 < nn_4072))) break;
SetC(st_832, "lv", Add((GetC(st_832, "lv", ref _ic4070[1318]) is var _t4076 && Truthy(_t4076) ? _t4076 : ((V)(0D))), ((V)(((((w_4071 * w_4071) * (ToNum(GetC(st_832, "tgt", ref _ic4070[1319])) - ToNum(GetC(st_832, "l", ref _ic4070[1320])))) - ((2D * w_4071) * ToNum((GetC(st_832, "lv", ref _ic4070[1321]) is var _t4077 && Truthy(_t4077) ? _t4077 : ((V)(0D)))))) * hh_4073)))), ref _ic4070[1322]);
OpSetC(st_832, "l", 0, ((V)((ToNum(GetC(st_832, "lv", ref _ic4070[1323])) * hh_4073))), ref _ic4070[1324]);
i_4074++;
}
}
SetC(st_832, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_832, "lv", ref _ic4070[1325])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4070[1326]);
if (LtN(GetC(st_832, "s", ref _ic4070[1327]), SD0_56)) {
SetC(st_832, "v", ((V)(Min(14D, ToNum(Add(GetC(st_832, "v", ref _ic4070[1328]), ((V)((30D * ToNum(dt_4065))))))))), ref _ic4070[1329]);
} else {
if ((LtN(GetC(st_832, "v", ref _ic4070[1330]), (VB_38 + 8D)) && LtN(GetC(st_832, "s", ref _ic4070[1331]), 1000D))) {
SetC(st_832, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_832, "v", ref _ic4070[1332]), ((V)((34D * ToNum(dt_4065))))))))), ref _ic4070[1333]);
} else {
SetC(st_832, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_832, "v", ref _ic4070[1334]))))), ref _ic4070[1335]);
}
}
if (GtN(GetC(st_832, "mud", ref _ic4070[1336]), 0D)) {
SetC(st_832, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_832, "v", ref _ic4070[1337])) - (24D * ToNum(dt_4065)))))), ref _ic4070[1338]);
OpSetC(st_832, "mud", 1, dt_4065, ref _ic4070[1339]);
}
SetC(st_832, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_832, "v", ref _ic4070[1340]))))), ref _ic4070[1341]);
SetC(st_832, "top", ((V)(Max(ToNum(GetC(st_832, "top", ref _ic4070[1342])), ToNum(GetC(st_832, "v", ref _ic4070[1343]))))), ref _ic4070[1344]);
SetC(st_832, "ps", GetC(st_832, "s", ref _ic4070[1345]), ref _ic4070[1346]);
OpSetC(st_832, "s", 0, ((V)(((ToNum(Add(GetC(st_832, "v", ref _ic4070[1347]), ((V)((GtN((GetC(st_832, "nitro", ref _ic4070[1350]) is var _t4079 && Truthy(_t4079) ? _t4079 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_832, "nk", ref _ic4070[1348]) is var _t4078 && Truthy(_t4078) ? _t4078 : ((V)(1D))))) * Pow(ToNum(GetC(st_832, "nitro", ref _ic4070[1349])), 1.5)) : 0D))))) * KV_40) * ToNum(dt_4065)))), ref _ic4070[1351]);
SetC(st_832, "stun", ((V)(Max(0D, (ToNum(GetC(st_832, "stun", ref _ic4070[1352])) - ToNum(dt_4065))))), ref _ic4070[1353]);
SetC(st_832, "boostT", ((V)(Max(0D, (ToNum(GetC(st_832, "boostT", ref _ic4070[1354])) - ToNum(dt_4065))))), ref _ic4070[1355]);
SetC(st_832, "nitro", ((V)(Max(0D, (ToNum((GetC(st_832, "nitro", ref _ic4070[1356]) is var _t4080 && Truthy(_t4080) ? _t4080 : ((V)(0D)))) - ToNum(dt_4065))))), ref _ic4070[1357]);
SetC(st_832, "punch", ((V)(Max(0D, (ToNum(GetC(st_832, "punch", ref _ic4070[1358])) - (ToNum(dt_4065) * 2.5))))), ref _ic4070[1359]);
if ((SEqS(GetC(st_832, "phase", ref _ic4070[1360]), "ride") && (GtN(GetC(st_832, "ha", ref _ic4070[1361]), 0D) || GtN(GetC(st_832, "vh", ref _ic4070[1362]), 0D)))) {
OpSetC(st_832, "vh", 1, ((V)((GA_52 * ToNum(dt_4065)))), ref _ic4070[1363]);
OpSetC(st_832, "ha", 0, ((V)((ToNum(GetC(st_832, "vh", ref _ic4070[1364])) * ToNum(dt_4065)))), ref _ic4070[1365]);
if (LeN(GetC(st_832, "ha", ref _ic4070[1366]), 0D)) {
SetC(st_832, "ha", ((V)(0D)), ref _ic4070[1367]);
SetC(st_832, "vh", ((V)(0D)), ref _ic4070[1368]);
OpSetC(st_832, "v", 0, ((V)(2D)), ref _ic4070[1369]);
InvokeSpread(ctx_736, "burst", new ArrBuilder().Spread(Call(scr_833, V.Undef, GetC(st_832, "s", ref _ic4070[1370]), GetC(st_832, "l", ref _ic4070[1371]), Call(HS_62, V.Undef, GetC(st_832, "s", ref _ic4070[1372])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[215], _ln[215], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4081[524]);
}
}
if ((GeN(GetC(st_832, "s", ref _ic4070[1373]), RS_48) && SEqS(GetC(st_832, "phase", ref _ic4070[1374]), "ride"))) {
Call(padOn_835, V.Undef, ((V)(0D)));
SetC(st_832, "phase", ((V)("ramp")), ref _ic4070[1375]);
SetC(st_832, "ha", ((V)(0D)), ref _ic4070[1376]);
SetC(st_832, "vh", ((V)(0D)), ref _ic4070[1377]);
}
SetC(st_832, "h", Add(Call(HS_62, V.Undef, GetC(st_832, "s", ref _ic4070[1378])), GetC(st_832, "ha", ref _ic4070[1379])), ref _ic4070[1380]);
if ((!(Truthy(GetC(st_832, "toldPool", ref _ic4070[1381]))) && GtN(GetC(st_832, "s", ref _ic4070[1382]), (RS_48 - 2140D)))) {
SetC(st_832, "toldPool", ((V)(1D)), ref _ic4070[1383]);
InvokeC(ctx_736, "toast", ref _mc4081[525], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_739) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_841, V.Undef);
if (GeN(GetC(st_832, "s", ref _ic4070[1384]), LEN_47)) {
Call(launch_842, V.Undef);
}
}
if (SEqS(GetC(st_832, "phase", ref _ic4070[1385]), "fly")) {
Tup p_4082 = default;
OpSetC(st_832, "s", 0, ((V)((ToNum(GetC(st_832, "vs", ref _ic4070[1386])) * ToNum(dt_4065)))), ref _ic4070[1387]);
OpSetC(st_832, "vh", 1, ((V)((GF_53 * ToNum(dt_4065)))), ref _ic4070[1388]);
OpSetC(st_832, "h", 0, ((V)((ToNum(GetC(st_832, "vh", ref _ic4070[1389])) * ToNum(dt_4065)))), ref _ic4070[1390]);
p_4082 = CallT(scr_833, V.Undef, GetC(st_832, "s", ref _ic4070[1391]), GetC(st_832, "l", ref _ic4070[1392]), GetC(st_832, "h", ref _ic4070[1393]));
if (((LtN(p_4082.Get(1), (-90D)) || ((ToNum(t_4066) - ToNum(GetC(st_832, "tf", ref _ic4070[1394]))) > 1300D)) && !(Truthy(GetC(st_832, "tr", ref _ic4070[1395]))))) {
Call(transition_843, V.Undef);
}
}
fast_4069 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_832, "v", ref _ic4070[1396])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_832, "phase", ref _ic4070[1397]), "ready")) {
E_4068 = Lit(ref _sh[216], _ln[216], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4066) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4066) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4066) / 180D))))));
} else {
if ((SEqS(GetC(st_832, "phase", ref _ic4070[1398]), "ride") || SEqS(GetC(st_832, "phase", ref _ic4070[1399]), "ramp"))) {
V sw_4083 = default;
sw_4083 = (GetC(st_832, "steer", ref _ic4070[1400]) is var _t4084 && Truthy(_t4084) ? _t4084 : ((V)(0D)));
E_4068 = Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)(((60D + (ToNum(sw_4083) * 25D)) + (ToNum(fast_4069) * 70D)))), ((V)(((60D - (ToNum(sw_4083) * 25D)) + (ToNum(fast_4069) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_832, "v", ref _ic4070[1401])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4069) * 0.5)))), ((V)((ToNum(fast_4069) * 0.35))), ((V)((((-ToNum(sw_4083)) * 13D) + ((FdLibm.Sin((ToNum(t_4066) / 37D)) * ToNum(fast_4069)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_832, "s", ref _ic4070[1402]), SD0_56)) {
Object_assign(E_4068, Lit(ref _sh[218], _ln[218], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4066) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4066) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4066) / 90D)))))));
}
if ((GtN(GetC(st_832, "boostT", ref _ic4070[1403]), 0D) || GtN(GetC(st_832, "ha", ref _ic4070[1404]), 4D))) {
Object_assign(E_4068, Lit(ref _sh[219], _ln[219], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_832, "stun", ref _ic4070[1405]), 0D)) {
double u_4085 = 0;
u_4085 = (ToNum(GetC(st_832, "stun", ref _ic4070[1406])) / 0.6);
Object_assign(E_4068, Lit(ref _sh[220], _ln[220], ((V)(((FdLibm.Sin((ToNum(t_4066) / 40D)) * 12D) * u_4085))), ((V)((0.1 * u_4085))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_832, "mud", ref _ic4070[1407]), 0D)) {
Object_assign(E_4068, Lit(ref _sh[221], _ln[221], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_832, "phase", ref _ic4070[1408]), "fly")) {
double q_4086 = 0;
q_4086 = ((ToNum(t_4066) - ToNum(GetC(st_832, "tf", ref _ic4070[1409]))) / 1000D);
E_4068 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_831, V.Undef, ((V)(q_4086)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4086 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4086 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_832, "phase", ref _ic4070[1410]), "dive")) {
if (Truthy(dive_829)) {
InvokeC(dive_829, "update", ref _mc4081[526], dt_4065, t_4066);
}
return default;
}
if (SEqS(GetC(st_832, "phase", ref _ic4070[1411]), "pool")) {
InvokeC(pool_828, "update", ref _mc4081[527], dt_4065, t_4066);
return default;
}
InvokeC(me_820, "pose", ref _mc4081[528], E_4068);
SetC(st_832, "yaw", Call(lerp_19, V.Undef, GetC(st_832, "yaw", ref _ic4070[1412]), ((V)((58D + (SEqS(GetC(st_832, "phase", ref _ic4070[1414]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_832, "steer", ref _ic4070[1413]) is var _t4087 && Truthy(_t4087) ? _t4087 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4065)) * 6D)))))), ref _ic4070[1415]);
InvokeC(me_820, "yaw", ref _mc4081[529], GetC(st_832, "yaw", ref _ic4070[1416]));
Call(camera_850, V.Undef, dt_4065, t_4066);
Call(place_851, V.Undef, t_4066, dt_4065);
Call(hud__852, V.Undef, dt_4065, t_4066);
Call(windSet_818, V.Undef, GetC(st_832, "v", ref _ic4070[1417]), ((SEqS(GetC(st_832, "phase", ref _ic4070[1418]), "ride") || SEqS(GetC(st_832, "phase", ref _ic4070[1419]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_844 = V.Null;
NOAC_845 = (!(Truthy((GetC(GV("window", ref _ic3523[1420]), "AudioContext", ref _ic3523[1421]) is var _t4088 && Truthy(_t4088) ? _t4088 : GetC(GV("window", ref _ic3523[1422]), "webkitAudioContext", ref _ic3523[1423])))) ? V.True : V.False);
snd_846 = Fn((V _arrowThis4095, int _argc4089, V _a4091, V _a4092, V _a4093, V _a4094, V[] _rest4090) => {
MC[] _mc4097 = _mc;
IC[] _ic4096 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4096[1424]), "getItem", ref _mc4097[530], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4098) {
V e_4099 = default;
e_4099 = Caught(_ex4098);

}
try {
if (!(Truthy(AC2_844))) {
AC2_844 = New((GetC(GV("window", ref _ic4096[1425]), "AudioContext", ref _ic4096[1426]) is var _t4100 && Truthy(_t4100) ? _t4100 : GetC(GV("window", ref _ic4096[1427]), "webkitAudioContext", ref _ic4096[1428])));
}
if (SEqS(GetC(AC2_844, "state", ref _ic4096[1429]), "suspended")) {
InvokeC(AC2_844, "resume", ref _mc4097[531]);
}
} catch (System.Exception _ex4101) {
V e_4102 = default;
e_4102 = Caught(_ex4101);
return V.Null;
}
return AC2_844;
return default;
}, 0, "", true);
Call(reset_837, V.Undef);
Call(camera_850, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_851, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__852, V.Undef, ((V)(0D)), ((V)(0D)));
return api_839;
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
