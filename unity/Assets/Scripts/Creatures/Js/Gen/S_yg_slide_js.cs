// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H114(double d_112) { return ((d_112 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:161), called directly
        static double H995(double px_996) { return (px_996 / 52D); }
        // eo (yg-slide.js:704), called directly
        static double H2494(double x_2426) { return (1D - ((1D - x_2426) * (1D - x_2426))); }
        // SMf (yg-slide.js:134), called directly
        static double H3597(double x_3538) { x_3538 = Max(0D, Min(1D, x_3538)); return ((x_3538 * x_3538) * (3D - (2D * x_3538))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1427);
_mc = NewMC(531);
_sh = new Shape[218];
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
new string[] { "x", "y", "width", "height", "rx", "fill", "opacity", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-dasharray" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill", "letter-spacing" },
new string[] { "transform" },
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
MC[] _mc4083 = _mc;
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
LOOK_66 = Lit(ref _sh[24], _ln[24], Lit(ref _sh[20], _ln[20], Arr(((V)("#f2783f")), ((V)("#fb8650")), ((V)("#ff935f")), ((V)("#ff9a68")), ((V)("#ff935f")), ((V)("#f9844d"))), ((V)("#ffcf55")), ((V)("#e0612f")), ((V)("#df6232")), ((V)("#b04e27")), ((V)("#8a4424")), ((V)("#fff2c4")), ((V)("#e66a35")), ((V)("#fff1e6")), ((V)("#ffc94a")), ((V)("#d5dade")), ((V)("#7d8690")), ((V)(0.8)), ((V)(0.45)), ((V)(1D)), ((V)(1D)), ((V)(1.05))), Lit(ref _sh[21], _ln[21], Arr(((V)("#f59aa0")), ((V)("#f8b47c")), ((V)("#f6d77c")), ((V)("#a0d58c")), ((V)("#88c4ec")), ((V)("#b5a3e6"))), ((V)("#fffaf1")), ((V)("#ece6f4")), ((V)("#dad2ea")), ((V)("#b8afd2")), ((V)("#7a6a9a")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffc94a")), ((V)("#f4efe6")), ((V)("#9a92b0")), ((V)(1D)), ((V)(1D)), ((V)(1.1))), Lit(ref _sh[22], _ln[22], Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e"))), ((V)("#fff2c0")), ((V)("#e8b43a")), ((V)("#cf9a24")), ((V)("#fff6d0")), ((V)("#ffffff")), ((V)("#f3d27a")), ((V)("#f4f6fb")), ((V)("#b9a060")), ((V)(1.12)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[23], _ln[23], Arr(((V)("#d9a066")), ((V)("#cd9358"))), ((V)("#e8b67c")), ((V)("#b47740")), ((V)("#9a6232")), ((V)("#9a6232")), ((V)("#fff2dc")), ((V)("#e2ad74")), ((V)("#a46c3a")), ((V)("#6b4426")), ((V)(1D)), ((V)(0.85)), ((V)(1D))));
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
InvokeC(YG_16, "add", ref _mc4083[530], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_67).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[26], _ln[26], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[27], _ln[27], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[28], _ln[28], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[29], _ln[29], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self729, int _argc730, V ctx_736, V _a733, V _a734, V _a735, V[] _rest731) => {
MC[] _mc3846 = _mc;
IC[] _ic3514 = _ic;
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
V surface_779 = default;
Tup SHL_780 = default;
V edge2_781 = default;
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
V spArc_802 = default;
V spTx_803 = default;
V tierG_804 = default;
V tierR_805 = default;
V tierTx_806 = default;
double spK_807 = 0;
V meter_808 = default;
V nStreak_809 = default;
double NLINES_810 = 0;
V lines_811 = default;
V flash_812 = default;
V AU_813 = default;
V windOn_814 = default;
V windSet_815 = default;
V windOff_816 = default;
V me_817 = default;
V C0_818 = default;
V C1_819 = default;
V RIDE0_820 = default;
V RIDE1_821 = default;
double Z0_822 = 0;
V tNow_823 = default;
V friends_824 = default;
V pool_825 = default;
V dive_826 = default;
V WINGED_827 = default;
V HUP_828 = default;
V st_829 = default;
V scr_830 = default;
V pad_831 = default;
V padOn_832 = default;
V lane_833 = default;
V reset_834 = default;
V drag_835 = default;
V api_836 = default;
V botSteer_837 = default;
V hits_838 = default;
V launch_839 = default;
V transition_840 = default;
V AC2_841 = default;
V NOAC_842 = default;
V snd_843 = default;
V beep_844 = default;
V diveScene_845 = default;
V poolScene_846 = default;
V camera_847 = default;
V place_848 = default;
V hud__849 = default;
if (_self729.IsNullish) _self729 = GlobalV;
sortIn_770 = Fn((V _self850, int _argc851, V o_857, V fr_858, V _a855, V _a856, V[] _rest852) => {
MC[] _mc864 = _mc;
IC[] _ic862 = _ic;
V par_859 = default;
V @ref_860 = default;
if (_self850.IsNullish) _self850 = GlobalV;
par_859 = (Truthy(fr_858) ? gFront_759 : gBack_755);
@ref_860 = V.Null;
{
V c_861 = default;
c_861 = GetC(par_859, "firstChild", ref _ic862[40]);
while (true) {
if (!(Truthy(c_861))) break;
if (Gt(GetC(c_861, "_d", ref _ic862[41]), GetC(o_857, "d", ref _ic862[42]))) {
@ref_860 = c_861;
break;
}
c_861 = GetC(c_861, "nextSibling", ref _ic862[43]);
}
}
SetC(GetC(o_857, "el", ref _ic862[45]), "_d", GetC(o_857, "d", ref _ic862[44]), ref _ic862[46]);
InvokeC(par_859, "insertBefore", ref _mc864[26], GetC(o_857, "el", ref _ic862[47]), @ref_860);
SetC(o_857, "fr", fr_858, ref _ic862[48]);
return default;
}, 2, "sortIn", false);
addStand_771 = Fn((V _self865, int _argc866, V html_872, V s_873, V l_874, V h_875, V[] _rest867) => {
MC[] _mc880 = _mc;
IC[] _ic879 = _ic;
V el_876 = default;
V o_877 = default;
if (_self865.IsNullish) _self865 = GlobalV;
el_876 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_873, l_874, (h_875 is var _t878 && Truthy(_t878) ? _t878 : ((V)(0D)))))).S(")").End()))));
SetC(el_876, "innerHTML", html_872, ref _ic879[49]);
o_877 = Lit(ref _sh[31], _ln[31], el_876, CallT(Wp_29, V.Undef, s_873, l_874, ((V)(0D))).Get(1), V.Null);
PushC(stands_768, ref _mc880[27], o_877);
Call(sortIn_770, V.Undef, o_877, (Gt(GetC(o_877, "d", ref _ic879[50]), riderD_769) ? V.True : V.False));
return o_877;
return default;
}, 4, "addStand", false);
dropStand_772 = Fn((V _self881, int _argc882, V o_888, V _a885, V _a886, V _a887, V[] _rest883) => {
MC[] _mc891 = _mc;
IC[] _ic890 = _ic;
V i_889 = default;
if (_self881.IsNullish) _self881 = GlobalV;
InvokeC(GetC(o_888, "el", ref _ic890[51]), "remove", ref _mc891[28]);
i_889 = InvokeC(stands_768, "indexOf", ref _mc891[29], o_888);
if (GeN(i_889, 0D)) {
InvokeC(stands_768, "splice", ref _mc891[30], i_889, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_779 = Fn((V _self892, int _argc893, V a_899, V b_900, V _a897, V _a898, V[] _rest894) => {
MC[] _mc915 = _mc;
IC[] _ic904 = _ic;
V L_901 = default;
JsStrBuf d_902 = null;
V R_903 = default;
if (_self892.IsNullish) _self892 = GlobalV;
L_901 = GetK(LOOK_66, look_741);
d_902 = new JsStrBuf("");
if (Le(b_900, a_899)) {
return ((V)(d_902.Str));
}
if (Truthy(GetC(L_901, "bands", ref _ic904[52]))) {
V n_905 = default;
n_905 = GetLen(GetC(L_901, "bands", ref _ic904[53]));
InvokeC(GetC(L_901, "bands", ref _ic904[54]), "forEach", ref _mc915[31], Fn((V _arrowThis914, int _argc906, V c_912, V i_913, V _a910, V _a911, V[] _rest907) => {
d_902.S("<path d=\"").V(Call(qh_777, V.Undef, a_899, b_900, ((V)(((-1D) + ((2D * ToNum(i_913)) / ToNum(n_905))))), ((V)(((-1D) + ((2D * ToNum(Add(i_913, ((V)(1D))))) / ToNum(n_905))))), ((V)(0D)))).S("\" fill=\"").V(c_912).S("\" stroke=\"").V(c_912).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_916 = 0;
s_916 = (System.Math.Floor((ToNum(a_899) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_916)), b_900))) break;
double x0_918 = 0;
double x1_919 = 0;
x0_918 = Max(s_916, ToNum(a_899));
x1_919 = Min((s_916 + 36D), ToNum(b_900));
d_902.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_918)), ((V)(x1_919)), ((V)((-1D))), ((V)(1D)), Call(HS_62, V.Undef, ((V)(x0_918))), Call(HS_62, V.Undef, ((V)(x1_919))))).S("\" fill=\"").V(GetIdx(GetC(L_901, "planks", ref _ic904[55]), ((double)(ToInt32(Round((s_916 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_901, "seam", ref _ic904[56])).S("\" stroke-width=\"1\"/>");
s_916 = (s_916 + 36D);
}
}
}
{
foreach (V _k920 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_921 = default;
lb_921 = _k920;
{
double s_922 = 0;
s_922 = (System.Math.Floor((ToNum(a_899) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_922)), b_900))) break;
double x0_924 = 0;
double x1_925 = 0;
x0_924 = Max(s_922, ToNum(a_899));
x1_925 = Min((s_922 + 42D), ToNum(b_900));
if ((x1_925 > x0_924)) {
d_902.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_924)), ((V)(x1_925)), ((V)((ToNum(lb_921) - 0.04))), Add(lb_921, ((V)(0.04))), Call(HS_62, V.Undef, ((V)(x0_924))), Call(HS_62, V.Undef, ((V)(x1_925))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_901, "lane", ref _ic904[57]) is var _t926 && Truthy(_t926) ? _t926 : ((V)(1D)))).S("\"/>");
}
s_922 = (s_922 + 70D);
}
}
}
}
{
foreach (V _k927 in new JsIter(LANES_39)) {
V lc_928 = default;
lc_928 = _k927;
{
double s_929 = 0;
s_929 = ((System.Math.Ceiling((ToNum(a_899) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_929 + 30D))), b_900))) break;
d_902.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_929)), ((V)((ToNum(lc_928) - 0.22))), Call(HS_62, V.Undef, ((V)(s_929)))), Call(Wp_29, V.Undef, ((V)((s_929 + 22D))), lc_928, Call(HS_62, V.Undef, ((V)((s_929 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_929)), Add(lc_928, ((V)(0.22))), Call(HS_62, V.Undef, ((V)(s_929)))), Call(Wp_29, V.Undef, ((V)((s_929 - 12D))), Add(lc_928, ((V)(0.22))), Call(HS_62, V.Undef, ((V)((s_929 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_929 + 10D))), lc_928, Call(HS_62, V.Undef, ((V)((s_929 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_929 - 12D))), ((V)((ToNum(lc_928) - 0.22))), Call(HS_62, V.Undef, ((V)((s_929 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_901, "arrow", ref _ic904[58]) is var _t931 && Truthy(_t931) ? _t931 : ((V)(0.55)))).S("\"/>");
s_929 = (s_929 + 210D);
}
}
}
}
{
double s_932 = 0;
s_932 = (System.Math.Ceiling((ToNum(a_899) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_932)), b_900))) break;
V seam_934 = default;
seam_934 = (((s_932 % 150D) == 0D) ? V.True : V.False);
d_902.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_932)), ((V)((-1D))), Call(HS_62, V.Undef, ((V)(s_932)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_932)), ((V)(1D)), Call(HS_62, V.Undef, ((V)(s_932)))))).S("\" stroke=\"").V(GetC(L_901, "seam", ref _ic904[59])).S("\" stroke-width=\"").N((Truthy(seam_934) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_934) ? 0.75 : 0.45)).S("\"/>");
s_932 = (s_932 + 50D);
}
}
R_903 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_899)) + 7D))));
{
double k_935 = 0;
k_935 = 0D;
while (true) {
if (!((k_935 < 4D))) break;
V s_937 = default;
double l_938 = 0;
V e_939 = default;
s_937 = Add(a_899, ((V)((ToNum(Call(R_903, V.Undef)) * (ToNum(b_900) - ToNum(a_899))))));
l_938 = ((-0.8) + (ToNum(Call(R_903, V.Undef)) * 1.6));
e_939 = Add(Add(s_937, ((V)(26D))), ((V)((ToNum(Call(R_903, V.Undef)) * 20D))));
if (Lt(Add(s_937, ((V)(40D))), b_900)) {
d_902.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_937, ((V)(l_938)), Call(HS_62, V.Undef, s_937)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_939, ((V)(l_938)), Call(HS_62, V.Undef, e_939)))).S("\" stroke=\"").V(GetC(L_901, "shine", ref _ic904[60])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_935++;
}
}
return ((V)(d_902.Str));
return default;
}, 2, "surface", false);
addGround_785 = Fn((V _self940, int _argc941, V html_947, V s_948, V l_949, V _a946, V[] _rest942) => {
MC[] _mc957 = _mc;
IC[] _ic954 = _ic;
V par_950 = default;
V d_951 = default;
V el_952 = default;
V @ref_953 = default;
if (_self940.IsNullish) _self940 = GlobalV;
par_950 = (GtN(l_949, 0D) ? gLawnFar_746 : gLawnNear_762);
d_951 = CallT(Wp_29, V.Undef, s_948, l_949, ((V)(0D))).Get(1);
el_952 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_948, l_949, ((V)(0D))))).S(")").End()))));
SetC(el_952, "innerHTML", html_947, ref _ic954[61]);
SetC(el_952, "_d", d_951, ref _ic954[62]);
@ref_953 = V.Null;
{
V c_955 = default;
c_955 = GetC(par_950, "firstChild", ref _ic954[63]);
while (true) {
if (!(Truthy(c_955))) break;
if (Gt(GetC(c_955, "_d", ref _ic954[64]), d_951)) {
@ref_953 = c_955;
break;
}
c_955 = GetC(c_955, "nextSibling", ref _ic954[65]);
}
}
InvokeC(par_950, "insertBefore", ref _mc957[32], el_952, @ref_953);
return Lit(ref _sh[33], _ln[33], el_952);
return default;
}, 3, "addGround", false);
buildChunk_788 = Fn((V _self958, int _argc959, V i_965, V _a962, V _a963, V _a964, V[] _rest960) => {
MC[] _mc1034 = _mc;
IC[] _ic1015 = _ic;
double s0_966 = 0;
double s1_967 = 0;
V R_968 = default;
V sec_969 = default;
JsStrBuf d_970 = null;
JsStrBuf dn_971 = null;
JsStrBuf dc_972 = null;
V dcf_973 = default;
V clear_974 = default;
V gl_975 = default;
V g_976 = default;
V gn_977 = default;
V gc_978 = default;
V gcf_979 = default;
V st_980 = default;
double n_981 = 0;
if (_self958.IsNullish) _self958 = GlobalV;
s0_966 = (ToNum(i_965) * CS_46);
s1_967 = (s0_966 + CS_46);
R_968 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_965) * 37D)))));
sec_969 = Call(secAt_59, V.Undef, ((V)(s0_966)));
d_970 = JsStrBuf.Local("");
dn_971 = JsStrBuf.Local("");
dc_972 = JsStrBuf.Local("");
dcf_973 = ((V)(""));
clear_974 = Fn((V _arrowThis990, int _argc982, V s_988, V lp_989, V _a986, V _a987, V[] _rest983) => {
return ((((LtN(s_988, 60D) && GtN(s_988, (T0_55 - 170D))) && GtN(lp_989, (-170D))) && LtN(lp_989, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_991 = 0;
k_991 = 0D;
while (true) {
if (!((k_991 < 4D))) break;
double s_993 = 0;
double lp_994 = 0;
s_993 = (s0_966 + (ToNum(Call(R_968, V.Undef)) * CS_46));
lp_994 = ((k_991 > 1D) ? ((-90D) - (ToNum(Call(R_968, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_968, V.Undef)) * 380D)));
if (Truthy(Call(clear_974, V.Undef, ((V)(s_993)), ((V)(lp_994))))) {
goto _cont992;
}
d_970.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_968, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_968, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_991)), i_965))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_993)), ((V)(H995(lp_994))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_991) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont992: ;
k_991++;
}
}
{
double k_997 = 0;
k_997 = 0D;
while (true) {
if (!((k_997 < 26D))) break;
double s_999 = 0;
double lp_1000 = 0;
Tup p_1001 = default;
double q_1002 = 0;
s_999 = (s0_966 + (ToNum(Call(R_968, V.Undef)) * CS_46));
lp_1000 = ((k_997 < 11D) ? ((-75D) - (ToNum(Call(R_968, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_968, V.Undef)) * 420D)));
p_1001 = CallT(Wp_29, V.Undef, ((V)(s_999)), ((V)(H995(lp_1000))), ((V)(0D)));
q_1002 = (0.8 + (ToNum(Call(R_968, V.Undef)) * 0.5));
if (Truthy(Call(clear_974, V.Undef, ((V)(s_999)), ((V)(lp_1000))))) {
goto _cont998;
}
d_970.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1001.Get(0)) - (4D * q_1002)))))).S(" ").V(Call(r2_20, V.Undef, p_1001.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1002))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1002))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1002))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1002))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1002))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1002))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1002))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1002))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont998: ;
k_997++;
}
}
{
double k_1003 = 0;
k_1003 = 0D;
while (true) {
if (!((k_1003 < 8D))) break;
double s_1005 = 0;
double lp_1006 = 0;
Tup p_1007 = default;
V c_1008 = default;
s_1005 = (s0_966 + (ToNum(Call(R_968, V.Undef)) * CS_46));
lp_1006 = (LtN(Call(R_968, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_968, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_968, V.Undef)) * 380D)));
p_1007 = CallT(Wp_29, V.Undef, ((V)(s_1005)), ((V)(H995(lp_1006))), ((V)(0D)));
c_1008 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1003 % 4D));
if (Truthy(Call(clear_974, V.Undef, ((V)(s_1005)), ((V)(lp_1006))))) {
goto _cont1004;
}
{
double j_1009 = 0;
j_1009 = 0D;
while (true) {
if (!((j_1009 < 5D))) break;
d_970.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1007.Get(0), ((V)((FdLibm.Cos((j_1009 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1007.Get(1), ((V)((FdLibm.Sin((j_1009 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1008).S("\"/>");
j_1009++;
}
}
_cont1004: ;
k_1003++;
}
}
if (SEqS(sec_969, "farm")) {
{
double k_1011 = 0;
k_1011 = 0D;
while (true) {
if (!((k_1011 < 2D))) break;
double s_1013 = 0;
double lp_1014 = 0;
s_1013 = (s0_966 + (ToNum(Call(R_968, V.Undef)) * CS_46));
lp_1014 = (120D + (ToNum(Call(R_968, V.Undef)) * 200D));
d_970.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1011)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1013)), ((V)(H995(lp_1014))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1011++;
}
}
}
if (((s0_966 < RS_48) && (s1_967 > SD0_56))) {
d_970.V(Call(shadow_782, V.Undef, ((V)(Max(s0_966, SD0_56))), ((V)(Min(s1_967, RS_48)))));
}
gl_975 = Call(ins_786, V.Undef, gLawn_745, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_965);
SetC(gl_975, "innerHTML", ((V)(d_970.Str)), ref _ic1015[66]);
d_970.Set("");
if (((s0_966 < RS_48) && (s1_967 > SD0_56))) {
double a_1016 = 0;
double b_1017 = 0;
a_1016 = Max(s0_966, SD0_56);
b_1017 = Min(s1_967, RS_48);
d_970.V(Add(Call(surface_779, V.Undef, ((V)(a_1016)), ((V)(b_1017))), Call(farWall_783, V.Undef, ((V)(a_1016)), ((V)(b_1017)))));
dn_971.V(Call(nearSide_784, V.Undef, ((V)(a_1016)), ((V)(b_1017))));
}
g_976 = Call(ins_786, V.Undef, gGround_751, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_965);
SetC(g_976, "innerHTML", ((V)(d_970.Str)), ref _ic1015[67]);
gn_977 = Call(ins_786, V.Undef, gNear_760, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_965);
SetC(gn_977, "innerHTML", ((V)(dn_971.Str)), ref _ic1015[68]);
{
double k_1018 = 0;
k_1018 = 0D;
while (true) {
if (!((k_1018 < 5D))) break;
double s_1020 = 0;
V hs_1021 = default;
V far_1022 = default;
double l_1023 = 0;
double h_1024 = 0;
double q_1025 = 0;
s_1020 = (s0_966 + (ToNum(Call(R_968, V.Undef)) * CS_46));
hs_1021 = Call(HS_62, V.Undef, ((V)(s_1020)));
far_1022 = (LtN(Call(R_968, V.Undef), 0.55) ? V.True : V.False);
l_1023 = (Truthy(far_1022) ? (1.7 + (ToNum(Call(R_968, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_968, V.Undef)) * 2.8)));
h_1024 = ((ToNum(hs_1021) - 70D) - (ToNum(Call(R_968, V.Undef)) * 200D));
q_1025 = (0.7 + (ToNum(Call(R_968, V.Undef)) * 0.8));
if ((GtN(hs_1021, 240D) && (h_1024 > 60D))) {
dc_972.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1020)), ((V)(l_1023)), ((V)(h_1024))))).S(")\">").V(Call(cloud_787, V.Undef, ((V)(q_1025)), ((V)("#d6eaf6")))).S("</g>");
}
k_1018++;
}
}
Call(R_968, V.Undef);
Call(R_968, V.Undef);
Call(R_968, V.Undef);
Call(R_968, V.Undef);
Call(R_968, V.Undef);
gc_978 = Call(ins_786, V.Undef, gCloud_749, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_965);
SetC(gc_978, "innerHTML", ((V)(dc_972.Str)), ref _ic1015[69]);
gcf_979 = Call(ins_786, V.Undef, gCloudF_763, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_965);
SetC(gcf_979, "innerHTML", dcf_973, ref _ic1015[70]);
st_980 = Arr();
n_981 = (8D + System.Math.Floor((ToNum(Call(R_968, V.Undef)) * 4D)));
{
double k_1026 = 0;
k_1026 = 0D;
while (true) {
if (!((k_1026 < n_981))) break;
double s_1028 = 0;
V far_1029 = default;
V r_1030 = default;
V html_1031 = default;
V lp_1032 = default;
s_1028 = (s0_966 + (ToNum(Call(R_968, V.Undef)) * CS_46));
far_1029 = (LtN(Call(R_968, V.Undef), 0.62) ? V.True : V.False);
r_1030 = Call(R_968, V.Undef);
html_1031 = V.Undef;
lp_1032 = V.Undef;
if (Truthy(far_1029)) {
lp_1032 = ((V)((95D + (ToNum(Call(R_968, V.Undef)) * 380D))));
html_1031 = (SEqS(sec_969, "farm") ? (LtN(r_1030, 0.6) ? Call(sunflower_80, V.Undef) : Call(tree_72, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_969, "sprinkle") ? (LtN(r_1030, 0.45) ? Call(sprinkler_76, V.Undef) : (LtN(r_1030, 0.7) ? Call(pinwheel_75, V.Undef, ((V)("#5cb8ff"))) : Call(tree_72, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_969, "garden") ? (LtN(r_1030, 0.3) ? Call(birdhouse_77, V.Undef) : (LtN(r_1030, 0.55) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1030, 0.65) && GtN(lp_1032, 200D)) ? Call(shed_78, V.Undef) : Call(tree_72, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1030, 0.5) ? Call(tree_72, V.Undef, ((V)((0.8 + (ToNum(Call(R_968, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1030, 0.75) ? Call(bush_73, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_75, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1032 = ((V)(((-85D) - (ToNum(Call(R_968, V.Undef)) * 30D))));
html_1031 = (LtN(r_1030, 0.45) ? Call(flowers_74, V.Undef, ((V)(((ToNum(i_965) * 7D) + k_1026)))) : (LtN(r_1030, 0.55) ? Call(flowers_74, V.Undef, ((V)((((ToNum(i_965) * 7D) + k_1026) + 3D)))) : (LtN(r_1030, 0.65) ? Call(pinwheel_75, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1026 % 3D))) : ((V)("")))));
if (GeN(r_1030, 0.65)) {
lp_1032 = ((V)(((-140D) - (ToNum(Call(R_968, V.Undef)) * 180D))));
html_1031 = (GtN(r_1030, 0.9) ? Call(tree_72, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1030, 0.8) ? Call(bush_73, V.Undef, ((V)(1D)), ((V)((SEqS(sec_969, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1030, 0.72) ? Call(fence_85, V.Undef, ((V)((84D + (Round((ToNum(Call(R_968, V.Undef)) * 3D)) * 14D))))) : Call(bed_86, V.Undef, ((V)(((ToNum(i_965) * 5D) + k_1026)))))));
}
}
if (Truthy((html_1031 is var _t1033 && !Truthy(_t1033) ? _t1033 : (!(Truthy(Call(clear_974, V.Undef, ((V)(s_1028)), lp_1032))) ? V.True : V.False)))) {
PushC(st_980, ref _mc1034[33], Call(addGround_785, V.Undef, html_1031, ((V)(s_1028)), ((V)(H995(ToNum(lp_1032))))));
}
k_1026++;
}
}
InvokeC(chunks_773, "set", ref _mc1034[34], i_965, Lit(ref _sh[34], _ln[34], g_976, gn_977, gl_975, gc_978, gcf_979, st_980));
return default;
}, 1, "buildChunk", false);
dropChunk_789 = Fn((V _self1035, int _argc1036, V i_1042, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
MC[] _mc1044 = _mc;
IC[] _ic1045 = _ic;
V c_1043 = default;
if (_self1035.IsNullish) _self1035 = GlobalV;
c_1043 = InvokeC(chunks_773, "get", ref _mc1044[35], i_1042);
if (!(Truthy(c_1043))) {
return default;
}
InvokeC(GetC(c_1043, "g", ref _ic1045[71]), "remove", ref _mc1044[36]);
InvokeC(GetC(c_1043, "gn", ref _ic1045[72]), "remove", ref _mc1044[37]);
InvokeC(GetC(c_1043, "gl", ref _ic1045[73]), "remove", ref _mc1044[38]);
InvokeC(GetC(c_1043, "gc", ref _ic1045[74]), "remove", ref _mc1044[39]);
InvokeC(GetC(c_1043, "gcf", ref _ic1045[75]), "remove", ref _mc1044[40]);
InvokeC(GetC(c_1043, "st", ref _ic1045[76]), "forEach", ref _mc1044[41], dropStand_772);
InvokeC(chunks_773, "delete", ref _mc1044[42], i_1042);
return default;
}, 1, "dropChunk", false);
ensure_790 = Fn((V _self1046, int _argc1047, V sc_1053, V z_1054, V _a1051, V _a1052, V[] _rest1048) => {
MC[] _mc1058 = _mc;
double a_1055 = 0;
double b_1056 = 0;
if (_self1046.IsNullish) _self1046 = GlobalV;
a_1055 = System.Math.Floor(((ToNum(sc_1053) - (700D / ToNum(z_1054))) / CS_46));
b_1056 = System.Math.Floor((ToNum(Add(sc_1053, ((V)((1300D / ToNum(z_1054)))))) / CS_46));
{
foreach (V _k1057 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1058[43])).V)) {
V i_1059 = default;
i_1059 = _k1057;
if ((LtN(i_1059, a_1055) || GtN(i_1059, b_1056))) {
Call(dropChunk_789, V.Undef, i_1059);
}
}
}
{
double i_1060 = 0;
i_1060 = a_1055;
while (true) {
if (!((i_1060 <= b_1056))) break;
if (!(Truthy(InvokeC(chunks_773, "has", ref _mc1058[44], ((V)(i_1060)))))) {
Call(buildChunk_788, V.Undef, ((V)(i_1060)));
}
i_1060++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_791 = Fn((V _self1062, int _argc1063, V _a1065, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
MC[] _mc1112 = _mc;
IC[] _ic1101 = _ic;
V L_1069 = default;
JsStrBuf b_1070 = null;
JsStrBuf f_1071 = null;
double a_1072 = 0;
double z_1073 = 0;
double lN_1074 = 0;
double lF_1075 = 0;
double RT_1076 = 0;
V bar_1077 = default;
V fp_1078 = default;
double N_1079 = 0;
V sAt_1080 = default;
JsStrBuf lip_1081 = null;
V edge_1082 = default;
V rev_1083 = default;
V endArt_1084 = default;
V lipB_1085 = default;
JsStrBuf lipF_1086 = null;
V lad_1087 = default;
if (_self1062.IsNullish) _self1062 = GlobalV;
L_1069 = GetK(LOOK_66, look_741);
b_1070 = new JsStrBuf("");
f_1071 = JsStrBuf.Local("");
a_1072 = T0_55;
z_1073 = SD0_56;
lN_1074 = (-1.15);
lF_1075 = 1.15;
RT_1076 = (HT_60 + 56D);
bar_1077 = Fn((V _arrowThis1096, int _argc1088, V pts_1094, V w_1095, V _a1092, V _a1093, V[] _rest1089) => {
MC[] _mc1097 = _mc;
IC[] _ic1098 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1094, "map", ref _mc1097[45], P2_30), "join", ref _mc1097[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1069, "postD", ref _ic1098[77])).S("\" stroke-width=\"").V(Add(w_1095, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1094, "map", ref _mc1097[47], P2_30), "join", ref _mc1097[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1069, "post", ref _ic1098[78])).S("\" stroke-width=\"").V(w_1095).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1070.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1072 - 14D))), ((V)((z_1073 + 20D))), ((V)((lN_1074 - 0.15))), ((V)((lF_1075 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_775, V.Undef, L_1069, ((V)(a_1072)), ((V)(lF_1075)), ((V)(0D)), ((V)(RT_1076)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1069, ((V)(a_1072)), ((V)(lN_1074)), ((V)(0D)), ((V)(RT_1076)), ((V)(7D)))).V(Call(post_775, V.Undef, L_1069, ((V)(z_1073)), ((V)(lF_1075)), ((V)(0D)), ((V)(RT_1076)), ((V)(7D))));
{
double h_1099 = 0;
h_1099 = 6D;
while (true) {
if (!(((h_1099 + 80D) < HT_60))) break;
b_1070.V(Add(Add(Add(Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lF_1075)), ((V)(h_1099))), Call(Wp_29, V.Undef, ((V)(z_1073)), ((V)(lF_1075)), ((V)((h_1099 + 80D))))), ((V)(3D))), Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1073)), ((V)(lF_1075)), ((V)(h_1099))), Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lF_1075)), ((V)((h_1099 + 80D))))), ((V)(3D)))), Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lN_1074)), ((V)(h_1099))), Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lF_1075)), ((V)((h_1099 + 80D))))), ((V)(3D)))), Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lF_1075)), ((V)(h_1099))), Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lN_1074)), ((V)((h_1099 + 80D))))), ((V)(3D)))));
h_1099 = (h_1099 + 92D);
}
}
b_1070.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1072)), ((V)(z_1073)), ((V)(lN_1074)), ((V)(lF_1075)), ((V)(HT_60)))).S("\" fill=\"").V(GetC(L_1069, "deck", ref _ic1101[79])).S("\" stroke=\"").V(GetC(L_1069, "postD", ref _ic1101[80])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1102 = 0;
s_1102 = (a_1072 + 22D);
while (true) {
if (!((s_1102 < (z_1073 - 5D)))) break;
b_1070.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1102)), ((V)(lN_1074)), ((V)(HT_60))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1102)), ((V)(lF_1075)), ((V)(HT_60))))).S("\" stroke=\"").V(GetC(L_1069, "postD", ref _ic1101[81])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1102 = (s_1102 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1112[49], Fn((V _arrowThis1111, int _argc1104, V h_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
b_1070.V(Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lN_1074)), Add(((V)(HT_60)), h_1110)), Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lF_1075)), Add(((V)(HT_60)), h_1110)), Call(Wp_29, V.Undef, ((V)(z_1073)), ((V)(lF_1075)), Add(((V)(HT_60)), h_1110))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1113 = 0;
l_1113 = (lN_1074 + 0.38);
while (true) {
if (!((l_1113 < (lF_1075 - 0.1)))) break;
b_1070.V(Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(l_1113)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(l_1113)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
l_1113 = (l_1113 + 0.38);
}
}
{
double s_1115 = 0;
s_1115 = (a_1072 + 30D);
while (true) {
if (!((s_1115 < (z_1073 - 8D)))) break;
b_1070.V(Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1115)), ((V)(lF_1075)), ((V)(HT_60))), Call(Wp_29, V.Undef, ((V)(s_1115)), ((V)(lF_1075)), ((V)((HT_60 + 54D))))), ((V)(2.8))));
s_1115 = (s_1115 + 30D);
}
}
b_1070.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1073)), ((V)(lF_1075)), ((V)((RT_1076 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1073)), ((V)(lF_1075)), ((V)((RT_1076 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1069, "bands", ref _ic1101[83])) ? GetI(GetC(L_1069, "bands", ref _ic1101[82]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1069, "postD", ref _ic1101[84])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lF_1075)), ((V)((RT_1076 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lF_1075)), ((V)((RT_1076 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1069, "bands", ref _ic1101[86])) ? GetI(GetC(L_1069, "bands", ref _ic1101[85]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1069, "postD", ref _ic1101[87])).S("\" stroke-width=\"1.5\"/>");
fp_1078 = Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lN_1074)), ((V)(RT_1076)));
b_1070.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1078)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1078, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1069, "postD", ref _ic1101[88])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1078, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1078, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1079 = 12D;
sAt_1080 = Fn((V _arrowThis1124, int _argc1117, V j_1123, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
return ((V)((RS_48 + (((LEN_47 - RS_48) * ToNum(j_1123)) / N_1079))));
}, 1, "", true);
lip_1081 = new JsStrBuf("");
{
double j_1125 = 0;
j_1125 = 0D;
while (true) {
if (!((j_1125 < N_1079))) break;
V s0_1127 = default;
V s1_1128 = default;
V h0_1129 = default;
V h1_1130 = default;
s0_1127 = Call(sAt_1080, V.Undef, ((V)(j_1125)));
s1_1128 = Call(sAt_1080, V.Undef, ((V)((j_1125 + 1D))));
h0_1129 = Call(HS_62, V.Undef, s0_1127);
h1_1130 = Call(HS_62, V.Undef, s1_1128);
if (Truthy(GetC(L_1069, "bands", ref _ic1101[89]))) {
InvokeC(GetC(L_1069, "bands", ref _ic1101[91]), "forEach", ref _mc1112[50], Fn((V _arrowThis1139, int _argc1131, V c_1137, V i_1138, V _a1135, V _a1136, V[] _rest1132) => {
IC[] _ic1141 = _ic;
V n_1140 = default;
n_1140 = GetLen(GetC(L_1069, "bands", ref _ic1141[90]));
lip_1081.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1127, s1_1128, ((V)(((-1D) + ((2D * ToNum(i_1138)) / ToNum(n_1140))))), ((V)(((-1D) + ((2D * ToNum(Add(i_1138, ((V)(1D))))) / ToNum(n_1140))))), h0_1129, h1_1130)).S("\" fill=\"").V(c_1137).S("\" stroke=\"").V(c_1137).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_1081.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1127, s1_1128, ((V)((-1D))), ((V)(1D)), h0_1129, h1_1130)).S("\" fill=\"").V(GetIdx(GetC(L_1069, "planks", ref _ic1101[92]), ((double)(ToInt32(j_1125) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_1069, "seam", ref _ic1101[93])).S("\" stroke-width=\"1\"/>");
}
lip_1081.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1127, ((V)((-1D))), h0_1129))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1127, ((V)(1D)), h0_1129))).S("\" stroke=\"").V(GetC(L_1069, "seam", ref _ic1101[94])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1125++;
}
}
edge_1082 = Fn((V _arrowThis1150, int _argc1142, V l_1148, V dh_1149, V _a1146, V _a1147, V[] _rest1143) => {
MC[] _mc1154 = _mc;
V o_1151 = default;
o_1151 = Arr();
{
double j_1152 = 0;
j_1152 = 0D;
while (true) {
if (!((j_1152 <= N_1079))) break;
PushC(o_1151, ref _mc1154[51], Call(Wp_29, V.Undef, Call(sAt_1080, V.Undef, ((V)(j_1152))), l_1148, Add(Call(HS_62, V.Undef, Call(sAt_1080, V.Undef, ((V)(j_1152)))), dh_1149)));
j_1152++;
}
}
return o_1151;
return default;
}, 2, "", true);
rev_1083 = Fn((V _arrowThis1162, int _argc1155, V q_1161, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
MC[] _mc1163 = _mc;
return InvokeC(InvokeC(q_1161, "slice", ref _mc1163[52]), "reverse", ref _mc1163[53]);
}, 1, "", true);
endArt_1084 = Fn((V _arrowThis1170, int _argc1164, V _a1166, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
V P_1171 = default;
double FZ_1172 = 0;
JsStrBuf e_1173 = null;
V pc_1174 = default;
P_1171 = FnTup((V _arrowThis1183, int _argc1175, V s_1181, V l_1182, V _a1179, V _a1180, V[] _rest1176) => {
return CallT(Wp_29, V.Undef, s_1181, l_1182, Add(Call(HS_62, V.Undef, s_1181), ((V)(0.6))));
}, 2, "", true);
FZ_1172 = (RS_48 - 1080D);
e_1173 = JsStrBuf.Local("");
{
double r_1184 = 0;
r_1184 = 0D;
while (true) {
if (!((r_1184 < 2D))) break;
{
double k_1186 = 0;
k_1186 = 0D;
while (true) {
if (!((k_1186 < 10D))) break;
e_1173.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1171, V.Undef, ((V)((FZ_1172 + (r_1184 * 26D)))), ((V)(((-1D) + (k_1186 / 5D))))), Call(P_1171, V.Undef, ((V)((FZ_1172 + ((r_1184 + 1D) * 26D)))), ((V)(((-1D) + (k_1186 / 5D))))), Call(P_1171, V.Undef, ((V)((FZ_1172 + ((r_1184 + 1D) * 26D)))), ((V)(((-1D) + ((k_1186 + 1D) / 5D))))), Call(P_1171, V.Undef, ((V)((FZ_1172 + (r_1184 * 26D)))), ((V)(((-1D) + ((k_1186 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1184 + k_1186)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1186++;
}
}
r_1184++;
}
}
pc_1174 = Fn((V _arrowThis1195, int _argc1188, V q_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
MC[] _mc1203 = _mc;
V o_1196 = default;
o_1196 = Arr();
{
double j_1197 = 0;
j_1197 = 0D;
while (true) {
if (!(Lt(((V)(j_1197)), GetLen(q_1194)))) break;
V A_1199 = default;
V B_1200 = default;
A_1199 = GetIdx(q_1194, j_1197);
B_1200 = GetIdx(q_1194, ((j_1197 + 1D) % ToNum(GetLen(q_1194))));
{
double m_1201 = 0;
m_1201 = 0D;
while (true) {
if (!((m_1201 < 4D))) break;
PushC(o_1196, ref _mc1203[54], Call(P_1171, V.Undef, Call(lerp_19, V.Undef, GetI(A_1199, 0), GetI(B_1200, 0), ((V)((m_1201 / 4D)))), Call(lerp_19, V.Undef, GetI(A_1199, 1), GetI(B_1200, 1), ((V)((m_1201 / 4D))))));
m_1201++;
}
}
j_1197++;
}
}
return o_1196;
return default;
}, 1, "", true);
{
double s0_1204 = 0;
s0_1204 = (LEN_47 - 246D);
while (true) {
if (!((s0_1204 > (FZ_1172 + 60D)))) break;
e_1173.S("<path d=\"").V(Call(poly_32, V.Undef, Call(pc_1174, V.Undef, Arr(Arr(((V)(s0_1204)), ((V)((-0.92)))), Arr(((V)((s0_1204 + 170D))), ((V)(0D))), Arr(((V)(s0_1204)), ((V)(0.92))), Arr(((V)((s0_1204 + 64D))), ((V)(0.92))), Arr(((V)((s0_1204 + 234D))), ((V)(0D))), Arr(((V)((s0_1204 + 64D))), ((V)((-0.92)))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
s0_1204 = (s0_1204 - 260D);
}
}
return ((V)(e_1173.Str));
return default;
}, 0, "", true);
lipB_1085 = Call(shadow_782, V.Undef, ((V)(RS_48)), ((V)((LEN_47 + 10D))));
lipB_1085 = ((V)(JsStrBuf.Begin().V(lipB_1085).S(lip_1081.Str).V(Call(endArt_1084, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1082, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1112[55], Call(rev_1083, V.Undef, Call(edge_1082, V.Undef, ((V)(1D)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1069, "face", ref _ic1101[95])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1082, V.Undef, ((V)(1D)), ((V)(WH_51))), "concat", ref _mc1112[56], Call(rev_1083, V.Undef, Call(edge_1082, V.Undef, ((V)(1.12)), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1069, "top", ref _ic1101[96])).S("\" stroke=\"").V(GetC(L_1069, "side", ref _ic1101[97])).S("\" stroke-width=\"1\"/>").End()));
lipF_1086 = JsStrBuf.Local("");
lipF_1086.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1082, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1112[57], Call(rev_1083, V.Undef, Call(edge_1082, V.Undef, ((V)((-1.12))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1069, "side", ref _ic1101[98])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1082, V.Undef, ((V)((-1.12))), ((V)(WH_51))), "concat", ref _mc1112[58], Call(rev_1083, V.Undef, Call(edge_1082, V.Undef, ((V)((-1D))), ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1069, "top", ref _ic1101[99])).S("\" stroke=\"").V(GetC(L_1069, "side", ref _ic1101[100])).S("\" stroke-width=\"1\"/>");
{
V hE_1206 = default;
V cap_1207 = default;
hE_1206 = Call(HS_62, V.Undef, ((V)(LEN_47)));
cap_1207 = Fn((V _arrowThis1216, int _argc1208, V l0_1214, V l1_1215, V _a1212, V _a1213, V[] _rest1209) => {
IC[] _ic1217 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1214, ((V)((ToNum(hE_1206) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1215, ((V)((ToNum(hE_1206) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l1_1215, Add(hE_1206, ((V)(WH_51)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), l0_1214, Add(hE_1206, ((V)(WH_51))))))).S("\" fill=\"").V(GetC(L_1069, "side", ref _ic1217[101])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/>").End()));
}, 2, "", true);
lipB_1085 = ((V)(JsStrBuf.Begin().V(lipB_1085).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), ((V)((ToNum(hE_1206) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), ((V)((ToNum(hE_1206) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1.12)), hE_1206), Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1.12))), hE_1206)))).S("\" fill=\"").V(GetC(L_1069, "side", ref _ic1101[102])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)((-1D))), Add(hE_1206, ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_47)), ((V)(1D)), Add(hE_1206, ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").V(Call(cap_1207, V.Undef, ((V)(1D)), ((V)(1.12)))).End()));
lipF_1086.V(Call(cap_1207, V.Undef, ((V)((-1.12))), ((V)((-1D)))));
}
SetC(gStart_750, "innerHTML", ((V)(b_1070.Str)), ref _ic1101[103]);
SetC(gEnd_752, "innerHTML", lipB_1085, ref _ic1101[104]);
SetC(gEndF_761, "innerHTML", ((V)(lipF_1086.Str)), ref _ic1101[105]);
f_1071.V(Add(Call(post_775, V.Undef, L_1069, ((V)(a_1072)), ((V)(lN_1074)), ((V)(0D)), ((V)(RT_1076)), ((V)(7D))), Call(post_775, V.Undef, L_1069, ((V)(z_1073)), ((V)(lN_1074)), ((V)(0D)), ((V)(RT_1076)), ((V)(7D)))));
lad_1087 = FnTup((V _arrowThis1225, int _argc1218, V s_1224, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
return new Tup(Call(Wp_29, V.Undef, s_1224, ((V)((lN_1074 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1224, ((V)(lN_1074)), ((V)((HT_60 + 18D)))));
}, 1, "", true);
f_1071.V(Add(Call(bar_1077, V.Undef, Call(lad_1087, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1077, V.Undef, Call(lad_1087, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1226 = 0;
h_1226 = 6D;
while (true) {
if (!(((h_1226 + 80D) < HT_60))) break;
f_1071.V(Add(Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lN_1074)), ((V)(h_1226))), Call(Wp_29, V.Undef, ((V)(z_1073)), ((V)(lN_1074)), ((V)((h_1226 + 80D))))), ((V)(3D))), Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1073)), ((V)(lN_1074)), ((V)(h_1226))), Call(Wp_29, V.Undef, ((V)(a_1072)), ((V)(lN_1074)), ((V)((h_1226 + 80D))))), ((V)(3D)))));
h_1226 = (h_1226 + 92D);
}
}
{
double k_1228 = 0;
k_1228 = 1D;
while (true) {
if (!((k_1228 <= 38D))) break;
double h_1230 = 0;
double l_1231 = 0;
h_1230 = ((k_1228 * HT_60) / 39D);
l_1231 = ((lN_1074 - 1D) + ((1D * h_1230) / (HT_60 + 18D)));
f_1071.V(Call(bar_1077, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1231)), ((V)(h_1230))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1231)), ((V)(h_1230)))), ((V)(3D))));
k_1228++;
}
}
SetC(gStartF_758, "innerHTML", ((V)(f_1071.Str)), ref _ic1101[106]);
return default;
}, 0, "buildStatic", false);
gen_795 = Fn((V _self1232, int _argc1233, V seed_1239, V _a1236, V _a1237, V _a1238, V[] _rest1234) => {
MC[] _mc1313 = _mc;
V R_1240 = default;
V @out_1241 = default;
V SW_1242 = default;
V OUT_1243 = default;
double sw_1244 = 0;
V add_1245 = default;
V LN_1246 = default;
V rampRow_1247 = default;
double s_1248 = 0;
double GAP_1249 = 0;
double GAPL_1250 = 0;
V res_1251 = default;
V rowS_1252 = default;
double sh_1253 = 0;
double aft_1254 = 0;
if (_self1232.IsNullish) _self1232 = GlobalV;
R_1240 = Call(rnd_37, V.Undef, seed_1239);
@out_1241 = Arr();
SW_1242 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1243 = Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1244 = 0D;
add_1245 = Fn((V _arrowThis1265, int _argc1255, V t_1261, V s_1262, V l_1263, V x_1264, V[] _rest1256) => {
MC[] _mc1266 = _mc;
if (Truthy(GetK(OUT_1243, t_1261))) {
t_1261 = GetIdx(SW_1242, (sw_1244++ % 3D));
}
PushC(@out_1241, ref _mc1266[59], Object_assign(Lit(ref _sh[36], _ln[36], t_1261, s_1262, l_1263, ((V)(0D))), GetK(DEF_65, t_1261), x_1264));
return default;
}, 4, "", true);
LN_1246 = LANES_39;
rampRow_1247 = Fn((V _arrowThis1274, int _argc1267, V s_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
V r_1275 = default;
double n_1276 = 0;
double a_1277 = 0;
r_1275 = Call(R_1240, V.Undef);
n_1276 = (LtN(r_1275, 0.4) ? 1D : (LtN(r_1275, 0.8) ? 2D : 3D));
a_1277 = System.Math.Floor((ToNum(Call(R_1240, V.Undef)) * (4D - n_1276)));
Call(add_1245, V.Undef, ((V)("ramp")), s_1273, ((V)((ToNum(Add(GetIdx(LN_1246, a_1277), GetIdx(LN_1246, ((a_1277 + n_1276) - 1D)))) / 2D))), Lit(ref _sh[37], _ln[37], ((V)(Min(0.95, (1.2 * ((0.3 * n_1276) - 0.03))))), ((V)(n_1276))));
Call(add_1245, V.Undef, ((V)("log")), Add(s_1273, ((V)(175D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1248 = 740D;
while ((s_1248 < (RS_48 - 1150D))) {
V sec_1278 = default;
V r_1279 = default;
double ai_1280 = 0;
V A_1281 = default;
V B_1282 = default;
V soft_1283 = default;
sec_1278 = Call(secAt_59, V.Undef, ((V)(s_1248)));
r_1279 = Call(R_1240, V.Undef);
ai_1280 = System.Math.Floor((ToNum(Call(R_1240, V.Undef)) * 3D));
A_1281 = GetIdx(LN_1246, ai_1280);
B_1282 = GetIdx(LN_1246, (((ai_1280 + 1D) + System.Math.Floor((ToNum(Call(R_1240, V.Undef)) * 2D))) % 3D));
soft_1283 = Fn((V _arrowThis1290, int _argc1284, V _a1286, V _a1287, V _a1288, V _a1289, V[] _rest1285) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1240, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1278, "meadow")) {
if (LtN(r_1279, 0.34)) {
Call(add_1245, V.Undef, Call(soft_1283, V.Undef), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.6)) {
Call(add_1245, V.Undef, ((V)("slick")), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.85)) {
Call(add_1245, V.Undef, Call(soft_1283, V.Undef), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("slick")), ((V)((s_1248 + 20D))), B_1282);
} else {
if ((s_1248 > 3000D)) {
Call(rampRow_1247, V.Undef, ((V)(s_1248)));
} else {
Call(add_1245, V.Undef, Call(soft_1283, V.Undef), ((V)(s_1248)), A_1281);
}
}
}
}
} else {
if (SEqS(sec_1278, "garden")) {
if (LtN(r_1279, 0.25)) {
Call(add_1245, V.Undef, ((V)("gnome")), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.45)) {
Call(add_1245, V.Undef, ((V)("gnome")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("bucket")), ((V)((s_1248 + 200D))), B_1282);
} else {
if (LtN(r_1279, 0.6)) {
Call(add_1245, V.Undef, ((V)("mud")), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.8)) {
Call(add_1245, V.Undef, ((V)("slick")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("gnome")), ((V)((s_1248 + 190D))), A_1281);
} else {
if (LtN(r_1279, 0.9)) {
Call(add_1245, V.Undef, ((V)("gold")), ((V)(s_1248)), A_1281);
} else {
Call(rampRow_1247, V.Undef, ((V)(s_1248)));
}
}
}
}
}
} else {
if (SEqS(sec_1278, "farm")) {
if (LtN(r_1279, 0.25)) {
Call(add_1245, V.Undef, ((V)("hay")), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.45)) {
Call(add_1245, V.Undef, ((V)("hay")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("hay")), ((V)((s_1248 + 210D))), B_1282);
} else {
if (LtN(r_1279, 0.62)) {
Call(rampRow_1247, V.Undef, ((V)(s_1248)));
} else {
if (LtN(r_1279, 0.78)) {
Call(add_1245, V.Undef, ((V)("mud")), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.92)) {
Call(add_1245, V.Undef, ((V)("hay")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("slick")), ((V)(s_1248)), B_1282);
} else {
Call(add_1245, V.Undef, ((V)("hay")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("gold")), ((V)((s_1248 + 160D))), B_1282);
}
}
}
}
}
} else {
if (SEqS(sec_1278, "sprinkle")) {
if (LtN(r_1279, 0.28)) {
Call(add_1245, V.Undef, ((V)("slick")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("slick")), ((V)((s_1248 + 200D))), B_1282);
} else {
if (LtN(r_1279, 0.45)) {
Call(add_1245, V.Undef, ((V)("rock")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("slick")), ((V)(s_1248)), B_1282);
} else {
if (LtN(r_1279, 0.62)) {
Call(add_1245, V.Undef, ((V)("rock")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("rock")), ((V)((s_1248 + 210D))), B_1282);
} else {
if (LtN(r_1279, 0.74)) {
Call(add_1245, V.Undef, ((V)("mud")), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.86)) {
Call(add_1245, V.Undef, ((V)("gold")), ((V)(s_1248)), A_1281);
} else {
Call(rampRow_1247, V.Undef, ((V)(s_1248)));
}
}
}
}
}
} else {
if (LtN(r_1279, 0.3)) {
Call(add_1245, V.Undef, ((V)("rock")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("gnome")), ((V)((s_1248 + 210D))), B_1282);
} else {
if (LtN(r_1279, 0.55)) {
Call(add_1245, V.Undef, ((V)("slick")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("rock")), ((V)((s_1248 + 200D))), A_1281);
} else {
if (LtN(r_1279, 0.75)) {
Call(add_1245, V.Undef, ((V)("hay")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("slick")), ((V)(s_1248)), B_1282);
} else {
if (LtN(r_1279, 0.82)) {
Call(add_1245, V.Undef, ((V)("mud")), ((V)(s_1248)), A_1281);
} else {
if (LtN(r_1279, 0.92)) {
Call(rampRow_1247, V.Undef, ((V)(s_1248)));
} else {
Call(add_1245, V.Undef, ((V)("rock")), ((V)(s_1248)), A_1281);
Call(add_1245, V.Undef, ((V)("gold")), ((V)((s_1248 + 170D))), B_1282);
}
}
}
}
}
}
}
}
}
s_1248 = (s_1248 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1248 / LEN_47))))) * (0.88 + (ToNum(Call(R_1240, V.Undef)) * 0.3))));
}
GAP_1249 = 460D;
GAPL_1250 = 1150D;
res_1251 = Arr();
rowS_1252 = ((V)((-1000000000D)));
sh_1253 = 0D;
aft_1254 = 0D;
InvokeC(InvokeC(@out_1241, "sort", ref _mc1313[62], Fn((V _arrowThis1311, int _argc1303, V a_1309, V b_1310, V _a1307, V _a1308, V[] _rest1304) => {
IC[] _ic1312 = _ic;
return ((V)((ToNum(GetC(a_1309, "s", ref _ic1312[113])) - ToNum(GetC(b_1310, "s", ref _ic1312[114])))));
}, 2, "", true)), "forEach", ref _mc1313[63], Fn((V _arrowThis1298, int _argc1291, V q_1297, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
MC[] _mc1302 = _mc;
IC[] _ic1301 = _ic;
double g_1299 = 0;
double gp_1300 = 0;
OpSetC(q_1297, "s", 0, ((V)(sh_1253)), ref _ic1301[107]);
g_1299 = (ToNum(GetC(q_1297, "s", ref _ic1301[108])) - ToNum(rowS_1252));
if (SEqS(GetC(q_1297, "t", ref _ic1301[109]), "log")) {
rowS_1252 = GetC(q_1297, "s", ref _ic1301[110]);
aft_1254 = 1D;
PushC(res_1251, ref _mc1302[60], q_1297);
return default;
}
gp_1300 = (NumTruthy(aft_1254) ? GAPL_1250 : GAP_1249);
if (((g_1299 >= 40D) && (g_1299 < gp_1300))) {
sh_1253 = (sh_1253 + (gp_1300 - g_1299));
OpSetC(q_1297, "s", 0, ((V)((gp_1300 - g_1299))), ref _ic1301[111]);
}
if ((g_1299 >= 40D)) {
rowS_1252 = GetC(q_1297, "s", ref _ic1301[112]);
aft_1254 = 0D;
}
PushC(res_1251, ref _mc1302[61], q_1297);
return default;
}, 1, "", true));
return InvokeC(res_1251, "filter", ref _mc1313[64], Fn((V _arrowThis1321, int _argc1314, V q_1320, V _a1317, V _a1318, V _a1319, V[] _rest1315) => {
IC[] _ic1322 = _ic;
return ((LtN(GetC(q_1320, "s", ref _ic1322[115]), (RS_48 - 1150D)) && (!SEqS(GetC(q_1320, "t", ref _ic1322[116]), "slick") || LtN(Call(R_1240, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_796 = Fn((V _self1323, int _argc1324, V it_1330, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
MC[] _mc1333 = _mc;
IC[] _ic1332 = _ic;
V html_1331 = default;
if (_self1323.IsNullish) _self1323 = GlobalV;
html_1331 = InvokeK(ART_71, GetC(it_1330, "t", ref _ic1332[117]), it_1330);
if (Truthy(GetC(it_1330, "flat", ref _ic1332[118]))) {
SetC(it_1330, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1330, "s", ref _ic1332[119]), GetC(it_1330, "l", ref _ic1332[120]), Call(HS_62, V.Undef, GetC(it_1330, "s", ref _ic1332[121]))))).S(")").End()))), gDecal_753), ref _ic1332[122]);
SetC(GetC(it_1330, "el", ref _ic1332[123]), "innerHTML", html_1331, ref _ic1332[124]);
} else {
SetC(it_1330, "o", Call(addStand_771, V.Undef, html_1331, GetC(it_1330, "s", ref _ic1332[125]), GetC(it_1330, "l", ref _ic1332[126]), Call(HS_62, V.Undef, GetC(it_1330, "s", ref _ic1332[127]))), ref _ic1332[128]);
SetC(it_1330, "el", GetC(GetC(it_1330, "o", ref _ic1332[129]), "el", ref _ic1332[130]), ref _ic1332[131]);
}
PushC(alive_794, ref _mc1333[65], it_1330);
return default;
}, 1, "spawn", false);
despawn_797 = Fn((V _self1334, int _argc1335, V it_1341, V _a1338, V _a1339, V _a1340, V[] _rest1336) => {
MC[] _mc1343 = _mc;
IC[] _ic1342 = _ic;
if (_self1334.IsNullish) _self1334 = GlobalV;
if (Truthy(GetC(it_1341, "o", ref _ic1342[132]))) {
Call(dropStand_772, V.Undef, GetC(it_1341, "o", ref _ic1342[133]));
} else {
if (Truthy(GetC(it_1341, "el", ref _ic1342[134]))) {
InvokeC(GetC(it_1341, "el", ref _ic1342[135]), "remove", ref _mc1343[66]);
}
}
SetC(it_1341, "el", SetC(it_1341, "o", V.Null, ref _ic1342[136]), ref _ic1342[137]);
return default;
}, 1, "despawn", false);
feed_798 = Fn((V _self1344, int _argc1345, V sc_1351, V z_1352, V _a1349, V _a1350, V[] _rest1346) => {
MC[] _mc1358 = _mc;
IC[] _ic1355 = _ic;
double lo_1353 = 0;
V hi_1354 = default;
if (_self1344.IsNullish) _self1344 = GlobalV;
lo_1353 = (ToNum(sc_1351) - (700D / ToNum(z_1352)));
hi_1354 = Add(sc_1351, ((V)((1300D / ToNum(z_1352)))));
while ((Lt(((V)(nextI_793)), GetLen(items_792)) && Lt(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1355[138]), hi_1354))) {
if (GtN(GetC(GetIdx(items_792, nextI_793), "s", ref _ic1355[139]), lo_1353)) {
Call(spawn_796, V.Undef, GetIdx(items_792, nextI_793));
}
nextI_793++;
}
{
double i_1356 = 0;
i_1356 = (ToNum(GetLen(alive_794)) - 1D);
while (true) {
if (!((i_1356 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_794, i_1356), "s", ref _ic1355[140]), lo_1353)) {
Call(despawn_797, V.Undef, GetIdx(alive_794, i_1356));
InvokeC(alive_794, "splice", ref _mc1358[67], ((V)(i_1356)), ((V)(1D)));
}
i_1356--;
}
}
return default;
}, 2, "feed", false);
meter_808 = Fn((V _self1359, int _argc1360, V v_1366, V _a1363, V _a1364, V _a1365, V[] _rest1361) => {
MC[] _mc1369 = _mc;
IC[] _ic1370 = _ic;
double k_1367 = 0;
Tup tr_1368 = default;
if (_self1359.IsNullish) _self1359 = GlobalV;
k_1367 = Round(ToNum(v_1366));
if ((k_1367 == spK_807)) {
return default;
}
spK_807 = k_1367;
tr_1368 = CallT(tierOf_64, V.Undef, ((V)(k_1367)));
InvokeC(spArc_802, "setAttribute", ref _mc1369[68], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((arcL_801 * ToNum(Call(cl_18, V.Undef, ((V)((k_1367 / 110D))), ((V)(0D)), ((V)(1D))))))))).S(" 999").End())));
InvokeC(spArc_802, "setAttribute", ref _mc1369[69], ((V)("stroke")), ((V)(((k_1367 < 42D) ? "#5cc87a" : ((k_1367 < 60D) ? "#3fc0d8" : ((k_1367 < 80D) ? "#ffb020" : ((k_1367 < 100D) ? "#ff7a3a" : "#ff4d8a")))))));
SetC(spTx_803, "textContent", ((V)(ToStrS(((V)(k_1367))))), ref _ic1370[141]);
if (!SEq(GetC(tierTx_806, "textContent", ref _ic1370[142]), tr_1368.Get(1))) {
SetC(tierTx_806, "textContent", tr_1368.Get(1), ref _ic1370[143]);
// (2026-12-14: the chip in the crib games' tier colours, white words in a white ring)
InvokeC(tierR_805, "setAttribute", ref _mc1369[70], ((V)("fill")), ((V)(((k_1367 < 42D) ? "#5fb8ff" : ((k_1367 < 60D) ? "#3c9fdc" : ((k_1367 < 80D) ? "#2ba7a6" : ((k_1367 < 100D) ? "#ff8a4a" : "#e0408a")))))));
}
return default;
}, 1, "meter", false);
windOn_814 = Fn((V _self1371, int _argc1372, V _a1374, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
MC[] _mc1379 = _mc;
IC[] _ic1378 = _ic;
if (_self1371.IsNullish) _self1371 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1378[144]), "getItem", ref _mc1379[71], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1380) {
V e_1381 = default;
e_1381 = Caught(_ex1380);

}
if (Truthy(AU_813)) {
return default;
}
try {
V AC_1382 = default;
V c_1383 = default;
double n_1384 = 0;
V b_1385 = default;
V d_1386 = default;
V src_1387 = default;
V f_1388 = default;
V g_1389 = default;
AC_1382 = (GetC(GV("window", ref _ic1378[145]), "AudioContext", ref _ic1378[146]) is var _t1390 && Truthy(_t1390) ? _t1390 : GetC(GV("window", ref _ic1378[147]), "webkitAudioContext", ref _ic1378[148]));
c_1383 = New(AC_1382);
n_1384 = (ToNum(GetC(c_1383, "sampleRate", ref _ic1378[149])) * 2D);
b_1385 = InvokeC(c_1383, "createBuffer", ref _mc1379[72], ((V)(1D)), ((V)(n_1384)), GetC(c_1383, "sampleRate", ref _ic1378[150]));
d_1386 = InvokeC(b_1385, "getChannelData", ref _mc1379[73], ((V)(0D)));
{
double i_1391 = 0;
i_1391 = 0D;
while (true) {
if (!((i_1391 < n_1384))) break;
SetIdx(d_1386, i_1391, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1378[151]), "random", ref _mc1379[74])) * 2D) - 1D))));
i_1391++;
}
}
src_1387 = InvokeC(c_1383, "createBufferSource", ref _mc1379[75]);
SetC(src_1387, "buffer", b_1385, ref _ic1378[152]);
SetC(src_1387, "loop", (true ? V.True : V.False), ref _ic1378[153]);
f_1388 = InvokeC(c_1383, "createBiquadFilter", ref _mc1379[76]);
SetC(f_1388, "type", ((V)("bandpass")), ref _ic1378[154]);
SetC(GetC(f_1388, "Q", ref _ic1378[155]), "value", ((V)(0.9)), ref _ic1378[156]);
g_1389 = InvokeC(c_1383, "createGain", ref _mc1379[77]);
SetC(GetC(g_1389, "gain", ref _ic1378[157]), "value", ((V)(0D)), ref _ic1378[158]);
InvokeC(src_1387, "connect", ref _mc1379[78], f_1388);
InvokeC(f_1388, "connect", ref _mc1379[79], g_1389);
InvokeC(g_1389, "connect", ref _mc1379[80], GetC(c_1383, "destination", ref _ic1378[159]));
InvokeC(src_1387, "start", ref _mc1379[81]);
AU_813 = Lit(ref _sh[39], _ln[39], c_1383, f_1388, g_1389, src_1387);
} catch (System.Exception _ex1393) {
V e_1394 = default;
e_1394 = Caught(_ex1393);
AU_813 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_815 = Fn((V _self1395, int _argc1396, V v_1402, V on_1403, V _a1400, V _a1401, V[] _rest1397) => {
MC[] _mc1406 = _mc;
IC[] _ic1405 = _ic;
V t_1404 = default;
if (_self1395.IsNullish) _self1395 = GlobalV;
if (!(Truthy(AU_813))) {
return default;
}
t_1404 = GetC(GetC(AU_813, "c", ref _ic1405[160]), "currentTime", ref _ic1405[161]);
InvokeC(GetC(GetC(AU_813, "f", ref _ic1405[162]), "frequency", ref _ic1405[163]), "setTargetAtTime", ref _mc1406[82], ((V)((260D + (ToNum(v_1402) * 13D)))), t_1404, ((V)(0.12)));
InvokeC(GetC(GetC(AU_813, "g", ref _ic1405[164]), "gain", ref _ic1405[165]), "setTargetAtTime", ref _mc1406[83], (Truthy(on_1403) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1402) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1404, ((V)((Truthy(on_1403) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_816 = Fn((V _self1407, int _argc1408, V _a1410, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
MC[] _mc1416 = _mc;
IC[] _ic1415 = _ic;
V a_1414 = default;
if (_self1407.IsNullish) _self1407 = GlobalV;
if (!(Truthy(AU_813))) {
return default;
}
a_1414 = AU_813;
AU_813 = V.Null;
try {
InvokeC(GetC(GetC(a_1414, "g", ref _ic1415[168]), "gain", ref _ic1415[169]), "setTargetAtTime", ref _mc1416[84], ((V)(0D)), GetC(GetC(a_1414, "c", ref _ic1415[166]), "currentTime", ref _ic1415[167]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1415[174]), V.Undef, Fn((V _arrowThis1434, int _argc1428, V _a1430, V _a1431, V _a1432, V _a1433, V[] _rest1429) => {
MC[] _mc1436 = _mc;
IC[] _ic1435 = _ic;
try {
InvokeC(GetC(a_1414, "src", ref _ic1435[172]), "stop", ref _mc1436[87]);
InvokeC(GetC(a_1414, "c", ref _ic1435[173]), "close", ref _mc1436[88]);
} catch (System.Exception _ex1437) {
V e_1427 = default;
e_1427 = Caught(_ex1437);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1438) {
V e_1439 = default;
e_1439 = Caught(_ex1438);

}
return default;
}, 0, "windOff", false);
padOn_832 = Fn((V _self1440, int _argc1441, V on_1447, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1450 = _mc;
IC[] _ic1449 = _ic;
if (_self1440.IsNullish) _self1440 = GlobalV;
if (Truthy((on_1447 is var _t1448 && !Truthy(_t1448) ? _t1448 : (!(Truthy(pad_831)) ? V.True : V.False)))) {
pad_831 = InvokeC(ctx_736, "D", ref _mc1450[89], ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_736, "crl", ref _ic1449[175]), "parentNode", ref _ic1449[176]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1450[97], Fn((V _arrowThis1464, int _argc1451, V _a1453, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
MC[] _mc1466 = _mc;
IC[] _ic1467 = _ic;
V b_1465 = default;
V d_1459 = default;
V side_1461 = default;
V path_1463 = default;
{ V _t1457 = ListOf(_a1453);
{ V _t1458 = GetIdx(_t1457, 0D);
d_1459 = _t1458; }
{ V _t1460 = GetIdx(_t1457, 1D);
side_1461 = _t1460; }
{ V _t1462 = GetIdx(_t1457, 2D);
path_1463 = _t1462; }
}
b_1465 = InvokeC(ctx_736, "D", ref _mc1466[90], ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1461).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_831);
SetC(b_1465, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1463).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1467[177]);
InvokeC(b_1465, "addEventListener", ref _mc1466[93], ((V)("pointerdown")), Fn((V _arrowThis1475, int _argc1468, V e_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
MC[] _mc1476 = _mc;
IC[] _ic1477 = _ic;
InvokeC(e_1474, "preventDefault", ref _mc1476[91]);
InvokeC(e_1474, "stopPropagation", ref _mc1476[92]);
if (!SEqS(GetC(st_829, "phase", ref _ic1477[178]), "ride")) {
return default;
}
Call(lane_833, V.Undef, d_1459);
SetC(GetC(b_1465, "style", ref _ic1477[179]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1477[180]);
Call(GV("setTimeout", ref _ic1477[185]), V.Undef, Fn((V _arrowThis1492, int _argc1486, V _a1488, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
IC[] _ic1493 = _ic;
SetC(GetC(b_1465, "style", ref _ic1493[183]), "transform", ((V)("")), ref _ic1493[184]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1466[96], Fn((V _arrowThis1501, int _argc1494, V ev_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
MC[] _mc1511 = _mc;
return InvokeC(b_1465, "addEventListener", ref _mc1511[95], ev_1500, Fn((V _arrowThis1509, int _argc1502, V e_1508, V _a1505, V _a1506, V _a1507, V[] _rest1503) => {
MC[] _mc1510 = _mc;
return InvokeC(e_1508, "stopPropagation", ref _mc1510[94]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_831)) {
SetC(GetC(pad_831, "style", ref _ic1449[186]), "display", ((V)((Truthy(on_1447) ? "" : "none"))), ref _ic1449[187]);
}
return default;
}, 1, "padOn", false);
lane_833 = Fn((V _self1512, int _argc1513, V d_1519, V _a1516, V _a1517, V _a1518, V[] _rest1514) => {
IC[] _ic1521 = _ic;
V o_1520 = default;
if (_self1512.IsNullish) _self1512 = GlobalV;
o_1520 = GetC(st_829, "lane", ref _ic1521[188]);
SetC(st_829, "lane", Call(cl_18, V.Undef, Add(GetC(st_829, "lane", ref _ic1521[189]), d_1519), ((V)(0D)), ((V)(2D))), ref _ic1521[190]);
SetC(st_829, "tgt", GetK(LANES_39, GetC(st_829, "lane", ref _ic1521[191])), ref _ic1521[192]);
if ((!SEq(GetC(st_829, "lane", ref _ic1521[193]), o_1520) && SEqS(GetC(st_829, "phase", ref _ic1521[194]), "ride"))) {
Tup p_1522 = default;
p_1522 = CallT(scr_830, V.Undef, GetC(st_829, "s", ref _ic1521[195]), GetC(st_829, "l", ref _ic1521[196]), GetC(st_829, "h", ref _ic1521[197]));
Invoke(ctx_736, "burst", ((V)((ToNum(p_1522.Get(0)) - 14D))), Add(p_1522.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[42], _ln[42], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_834 = Fn((V _self1523, int _argc1524, V _a1526, V _a1527, V _a1528, V _a1529, V[] _rest1525) => {
MC[] _mc1530 = _mc;
IC[] _ic1531 = _ic;
if (_self1523.IsNullish) _self1523 = GlobalV;
// (Unity, 2026-12-13) the run's length, picked on the sheet (see make)
{ V ln_ = Get(Get(ctx_736, "G"), "_len"); LEN_47 = Truthy(ln_) ? ToNum(ln_) : 43200D; double f_ = LEN_47 / 43200D;
RS_48 = (LEN_47 - 370D); SECT_58 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)(7400D * f_)), ((V)("garden"))), Arr(((V)(16500D * f_)), ((V)("farm"))), Arr(((V)(26000D * f_)), ((V)("sprinkle"))), Arr(((V)(35000D * f_)), ((V)("final")))); }
Object_assign(st_829, Lit(ref _sh[43], _ln[43], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_794, "forEach", ref _mc1530[98], despawn_797);
alive_794 = Arr();
items_792 = Call(gen_795, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1531[198]), "random", ref _mc1530[99])) * 9000D))))));
nextI_793 = 0D;
{
foreach (V _k1532 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc1530[100])).V)) {
V i_1533 = default;
i_1533 = _k1532;
Call(dropChunk_789, V.Undef, i_1533);
}
}
Call(buildStatic_791, V.Undef);
InvokeC(me_817, "hide", ref _mc1530[101], (false ? V.True : V.False));
InvokeC(me_817, "play", ref _mc1530[102], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_837 = Fn((V _self1534, int _argc1535, V t_1541, V _a1538, V _a1539, V _a1540, V[] _rest1536) => {
MC[] _mc1556 = _mc;
IC[] _ic1546 = _ic;
V sk_1542 = default;
double ahead_1543 = 0;
V best_1544 = default;
double bs_1545 = 0;
if (_self1534.IsNullish) _self1534 = GlobalV;
if (((ToNum(t_1541) - ToNum(GetC(st_829, "botT", ref _ic1546[199]))) < (120D - (ToNum(GetC(st_829, "bot", ref _ic1546[200])) * 60D)))) {
return default;
}
SetC(st_829, "botT", t_1541, ref _ic1546[201]);
sk_1542 = GetC(st_829, "bot", ref _ic1546[202]);
ahead_1543 = (290D + (ToNum(sk_1542) * 370D));
best_1544 = GetC(st_829, "tgt", ref _ic1546[203]);
bs_1545 = (-1000000000D);
{
foreach (V _k1547 in new JsIter(LANES_39)) {
V c_1548 = default;
c_1548 = _k1547;
double sc_1549 = 0;
sc_1549 = ((-System.Math.Abs((ToNum(c_1548) - ToNum(GetC(st_829, "l", ref _ic1546[204]))))) * 0.6);
{
foreach (V _k1550 in new JsIter(alive_794)) {
V q_1551 = default;
q_1551 = _k1550;
double ds_1552 = 0;
V near_1553 = default;
double w_1554 = 0;
ds_1552 = (ToNum(GetC(q_1551, "s", ref _ic1546[205])) - ToNum(GetC(st_829, "s", ref _ic1546[206])));
if (Truthy(((((ds_1552 < (-10D)) || (ds_1552 > ahead_1543)) ? V.True : V.False) is var _t1555 && Truthy(_t1555) ? _t1555 : GetC(q_1551, "hit", ref _ic1546[207])))) {
continue;
}
near_1553 = (Lt(((V)(System.Math.Abs((ToNum(c_1548) - ToNum(GetC(q_1551, "l", ref _ic1546[208])))))), Add(Add(GetC(q_1551, "hw", ref _ic1546[209]), ((V)(RW_45))), ((V)(0.03)))) ? V.True : V.False);
w_1554 = (1D - ((ds_1552 / ahead_1543) * 0.5));
if (Truthy(near_1553)) {
sc_1549 = (sc_1549 + ((SEqS(GetC(q_1551, "k", ref _ic1546[215]), "hard") ? (-10D) : (SEqS(GetC(q_1551, "k", ref _ic1546[214]), "soft") ? (-6D) : (SEqS(GetC(q_1551, "k", ref _ic1546[213]), "mud") ? (-7D) : (SEqS(GetC(q_1551, "k", ref _ic1546[212]), "gold") ? 9D : (SEqS(GetC(q_1551, "k", ref _ic1546[211]), "boost") ? 7D : (SEqS(GetC(q_1551, "k", ref _ic1546[210]), "ramp") ? 8D : 0D)))))) * w_1554));
}
}
}
if ((sc_1549 > bs_1545)) {
bs_1545 = sc_1549;
best_1544 = c_1548;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1546[216]), "random", ref _mc1556[103]), sk_1542)) {
SetC(st_829, "tgt", best_1544, ref _ic1546[217]);
SetC(st_829, "lane", InvokeC(LANES_39, "indexOf", ref _mc1556[104], best_1544), ref _ic1546[218]);
}
return default;
}, 1, "botSteer", false);
hits_838 = Fn((V _self1557, int _argc1558, V _a1560, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
MC[] _mc1578 = _mc;
IC[] _ic1566 = _ic;
V L_1564 = default;
double sP_1565 = 0;
if (_self1557.IsNullish) _self1557 = GlobalV;
L_1564 = GetK(LOOK_66, look_741);
sP_1565 = Min(ToNum((GetC(st_829, "ps", ref _ic1566[219]) is var _t1567 && Truthy(_t1567) ? _t1567 : GetC(st_829, "s", ref _ic1566[220]))), ToNum(GetC(st_829, "s", ref _ic1566[221])));
{
foreach (V _k1568 in new JsIter(alive_794)) {
V q_1569 = default;
q_1569 = _k1568;
V bo_1570 = default;
Tup p_1571 = default;
V hard_1572 = default;
double dv_1573 = 0;
V v0_1574 = default;
bo_1570 = ((SEqS(GetC(q_1569, "k", ref _ic1566[222]), "boost") || SEqS(GetC(q_1569, "k", ref _ic1566[223]), "gold")) ? V.True : V.False);
if (Truthy((((GetC(q_1569, "hit", ref _ic1566[224]) is var _t1575 && Truthy(_t1575) ? _t1575 : (LtN(GetC(q_1569, "s", ref _ic1566[225]), ((sP_1565 - ToNum(GetC(q_1569, "hs", ref _ic1566[226]))) - 10D)) ? V.True : V.False)) is var _t1576 && Truthy(_t1576) ? _t1576 : (Gt(GetC(q_1569, "s", ref _ic1566[227]), Add(Add(GetC(st_829, "s", ref _ic1566[228]), GetC(q_1569, "hs", ref _ic1566[229])), ((V)(10D)))) ? V.True : V.False)) is var _t1577 && Truthy(_t1577) ? _t1577 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1569, "l", ref _ic1566[230])) - ToNum(GetC(st_829, "l", ref _ic1566[231])))))), Add(Add(GetC(q_1569, "hw", ref _ic1566[232]), ((V)(RW_45))), ((V)((Truthy(bo_1570) ? 0.06 : 0D))))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_829, "ha", ref _ic1566[233]), (Truthy(bo_1570) ? 12D : (ToNum(GetC(q_1569, "hh", ref _ic1566[234])) - 2D))) && !SEqS(GetC(q_1569, "k", ref _ic1566[235]), "ramp"))) {
continue;
}
p_1571 = CallT(scr_830, V.Undef, GetC(st_829, "s", ref _ic1566[236]), GetC(st_829, "l", ref _ic1566[237]), GetC(st_829, "h", ref _ic1566[238]));
if (SEqS(GetC(q_1569, "k", ref _ic1566[239]), "ramp")) {
if (LtN(GetC(st_829, "ha", ref _ic1566[240]), 8D)) {
SetC(q_1569, "hit", ((V)(1D)), ref _ic1566[241]);
SetC(st_829, "vh", ((V)(470D)), ref _ic1566[242]);
SetC(st_829, "ha", ((V)(Max(ToNum(GetC(st_829, "ha", ref _ic1566[243])), 1D))), ref _ic1566[244]);
InvokeC(SFX_21, "boing", ref _mc1578[105]);
InvokeC(ctx_736, "toast", ref _mc1578[106], ((V)("Hop!")), p_1571.Get(0), ((V)((ToNum(p_1571.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1569, "hit", ((V)(1D)), ref _ic1566[245]);
if ((SEqS(GetC(q_1569, "k", ref _ic1566[246]), "boost") || SEqS(GetC(q_1569, "k", ref _ic1566[247]), "gold"))) {
double dv_1579 = 0;
dv_1579 = (((SEqS(GetC(q_1569, "k", ref _ic1566[248]), "gold") ? 12D : 6D) * ToNum(GetC(L_1564, "boost", ref _ic1566[249]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_829, "v", ref _ic1566[250])) / 125D)))), ((V)(0.6)), ((V)(1D)))));
OpSetC(st_829, "v", 0, ((V)(dv_1579)), ref _ic1566[251]);
SetC(st_829, "boostT", ((V)(1D)), ref _ic1566[252]);
SetC(st_829, "punch", ((V)(1D)), ref _ic1566[253]);
SetC(st_829, "nitro", ((V)(1D)), ref _ic1566[254]);
SetC(st_829, "nk", ((V)((SEqS(GetC(q_1569, "k", ref _ic1566[255]), "gold") ? 1D : 0.65))), ref _ic1566[256]);
SetC(st_829, "shake", ((V)(Max(ToNum(GetC(st_829, "shake", ref _ic1566[257])), (SEqS(GetC(q_1569, "k", ref _ic1566[258]), "gold") ? 4D : 2.5)))), ref _ic1566[259]);
IncM(st_829, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1578[107]);
if (SEqS(GetC(q_1569, "k", ref _ic1566[260]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1578[108]);
}
InvokeC(ctx_736, "toast", ref _mc1578[109], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1569, "k", ref _ic1566[261]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1579)).End())), Add(p_1571.Get(0), ((V)(20D))), ((V)((ToNum(p_1571.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1569, "k", ref _ic1566[262]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_736, "burst", p_1571.Get(0), ((V)((ToNum(p_1571.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1569, "k", ref _ic1566[263]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1569, "el", ref _ic1566[264]))) {
SetC(GetC(GetC(q_1569, "el", ref _ic1566[265]), "style", ref _ic1566[266]), "opacity", ((V)(0.45)), ref _ic1566[267]);
}
continue;
}
if (SEqS(GetC(q_1569, "k", ref _ic1566[268]), "mud")) {
SetC(st_829, "mud", ((V)(0.55)), ref _ic1566[269]);
IncM(st_829, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1578[110]);
InvokeC(ctx_736, "toast", ref _mc1578[111], ((V)("Mud!")), Add(p_1571.Get(0), ((V)(20D))), ((V)((ToNum(p_1571.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_736, "burst", p_1571.Get(0), ((V)((ToNum(p_1571.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[45], _ln[45], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1572 = (SEqS(GetC(q_1569, "k", ref _ic1566[270]), "hard") ? V.True : V.False);
dv_1573 = ((Truthy(hard_1572) ? (9D + (0.25 * Max(0D, (ToNum(GetC(st_829, "v", ref _ic1566[271])) - VB_38)))) : (5D + (0.16 * Max(0D, (ToNum(GetC(st_829, "v", ref _ic1566[272])) - VB_38))))) * ToNum(GetC(L_1564, "hit", ref _ic1566[273])));
v0_1574 = GetC(st_829, "v", ref _ic1566[274]);
SetC(st_829, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_829, "v", ref _ic1566[275])) - dv_1573)))), ref _ic1566[276]);
SetC(st_829, "stun", ((V)((Truthy(hard_1572) ? 0.6 : 0.35))), ref _ic1566[277]);
IncM(st_829, "bonks", 1D, false);
SetC(st_829, "shake", ((V)((Truthy(hard_1572) ? 7D : 3.5))), ref _ic1566[278]);
SetC(st_829, "lv", Add((GetC(st_829, "lv", ref _ic1566[279]) is var _t1580 && Truthy(_t1580) ? _t1580 : ((V)(0D))), ((V)((Gt(GetC(st_829, "l", ref _ic1566[280]), GetC(q_1569, "l", ref _ic1566[281])) ? 2.4 : (-2.4))))), ref _ic1566[282]);
if (Truthy(hard_1572)) {
InvokeC(SFX_21, "thud", ref _mc1578[112]);
InvokeC(me_817, "play", ref _mc1578[113], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1566[285]), V.Undef, Fn((V _arrowThis1597, int _argc1591, V _a1593, V _a1594, V _a1595, V _a1596, V[] _rest1592) => {
MC[] _mc1599 = _mc;
IC[] _ic1598 = _ic;
return ((SEqS(GetC(st_829, "phase", ref _ic1598[284]), "ride") ? V.True : V.False) is var _t1600 && !Truthy(_t1600) ? _t1600 : InvokeC(me_817, "play", ref _mc1599[115], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1578[116]);
}
InvokeC(ctx_736, "toast", ref _mc1578[117], ((V)(string.Concat((Truthy(hard_1572) ? "Bonk!" : "Oof!"), (((ToNum(v0_1574) - ToNum(GetC(st_829, "v", ref _ic1566[287]))) >= 0.5) ? JsStrBuf.Begin().S(" -").N(Round((ToNum(v0_1574) - ToNum(GetC(st_829, "v", ref _ic1566[286]))))).End() : "")))), Add(p_1571.Get(0), ((V)(20D))), ((V)((ToNum(p_1571.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_736, "burst", p_1571.Get(0), ((V)((ToNum(p_1571.Get(1)) - 30D))), ((V)((Truthy(hard_1572) ? "star" : "dust"))), ((V)((Truthy(hard_1572) ? 8D : 9D))), Lit(ref _sh[46], _ln[46], ((V)(110D)), (SEqS(GetC(q_1569, "t", ref _ic1566[290]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1569, "t", ref _ic1566[289]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1569, "t", ref _ic1566[288]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1569, "el", ref _ic1566[291]) is var _t1601 && !Truthy(_t1601) ? _t1601 : (!SEqS(GetC(q_1569, "t", ref _ic1566[292]), "rock") ? V.True : V.False)) is var _t1602 && !Truthy(_t1602) ? _t1602 : (!SEqS(GetC(q_1569, "t", ref _ic1566[293]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1569, "el", ref _ic1566[294]), "classList", ref _ic1566[295]), "add", ref _mc1578[118], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_839 = Fn((V _self1603, int _argc1604, V _a1606, V _a1607, V _a1608, V _a1609, V[] _rest1605) => {
MC[] _mc1614 = _mc;
IC[] _ic1613 = _ic;
double vs_1610 = 0;
Tup p_1611 = default;
Tup tr_1612 = default;
if (_self1603.IsNullish) _self1603 = GlobalV;
SetC(st_829, "phase", ((V)("fly")), ref _ic1613[296]);
SetC(st_829, "lipV", GetC(st_829, "v", ref _ic1613[297]), ref _ic1613[298]);
SetC(st_829, "tf", tNow_823, ref _ic1613[299]);
vs_1610 = (ToNum(GetC(st_829, "v", ref _ic1613[300])) * KV_40);
SetC(st_829, "vs", ((V)((vs_1610 * 0.45))), ref _ic1613[301]);
SetC(st_829, "vh", ((V)((360D + (0.35 * vs_1610)))), ref _ic1613[302]);
SetC(st_829, "h", Call(HS_62, V.Undef, ((V)(LEN_47))), ref _ic1613[303]);
InvokeC(SFX_21, "boing", ref _mc1614[119]);
InvokeC(SFX_21, "whoosh", ref _mc1614[120]);
p_1611 = CallT(scr_830, V.Undef, GetC(st_829, "s", ref _ic1613[304]), GetC(st_829, "l", ref _ic1613[305]), GetC(st_829, "h", ref _ic1613[306]));
Invoke(ctx_736, "burst", p_1611.Get(0), p_1611.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[47], _ln[47], ((V)(170D))));
tr_1612 = CallT(tierOf_64, V.Undef, GetC(st_829, "v", ref _ic1613[307]));
Invoke(ctx_736, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_829, "v", ref _ic1613[308])))).S(" km/h!").End())), ((V)((ToNum(W_739) / 2D))), ((V)(96D)), tr_1612.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_829, "v", ref _ic1613[309]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1613[312]), V.Undef, Fn((V _arrowThis1631, int _argc1625, V _a1627, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
MC[] _mc1633 = _mc;
IC[] _ic1632 = _ic;
return ((SEqS(GetC(st_829, "phase", ref _ic1632[311]), "fly") ? V.True : V.False) is var _t1634 && !Truthy(_t1634) ? _t1634 : InvokeC(ctx_736, "toast", ref _mc1633[122], ((V)("Wheee!")), ((V)((ToNum(W_739) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_824 = InvokeC(InvokeC(ctx_736, "opponent", ref _mc1614[125], ((V)(4D))), "map", ref _mc1614[126], Fn((V _arrowThis1643, int _argc1635, V key_1641, V i_1642, V _a1639, V _a1640, V[] _rest1636) => {
MC[] _mc1645 = _mc;
V c_1644 = default;
c_1644 = InvokeC(ctx_736, "creature", ref _mc1645[123], key_1641, Lit(ref _sh[48], _ln[48], ((V)((SEqN(i_1642, 1D) ? (-20D) : (SEqN(i_1642, 2D) ? 20D : 0D))))));
InvokeC(c_1644, "hide", ref _mc1645[124], (true ? V.True : V.False));
return Lit(ref _sh[49], _ln[49], c_1644, key_1641);
return default;
}, 2, "", true));
Call(windSet_815, V.Undef, GetC(st_829, "v", ref _ic1613[313]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_840 = Fn((V _self1646, int _argc1647, V _a1649, V _a1650, V _a1651, V _a1652, V[] _rest1648) => {
MC[] _mc1656 = _mc;
IC[] _ic1655 = _ic;
V t0_1653 = default;
V fade_1654 = default;
if (_self1646.IsNullish) _self1646 = GlobalV;
SetC(st_829, "tr", ((V)(1D)), ref _ic1655[314]);
t0_1653 = InvokeC(GV("performance", ref _ic1655[315]), "now", ref _mc1656[127]);
InvokeC(SFX_21, "whoosh", ref _mc1656[128]);
fade_1654 = Fn((V _arrowThis1663, int _argc1657, V _a1659, V _a1660, V _a1661, V _a1662, V[] _rest1658) => {
MC[] _mc1668 = _mc;
IC[] _ic1667 = _ic;
double u_1664 = 0;
V t1_1665 = default;
V @out_1666 = default;
u_1664 = ((ToNum(InvokeC(GV("performance", ref _ic1667[316]), "now", ref _mc1668[129])) - ToNum(t0_1653)) / 160D);
InvokeC(flash_812, "setAttribute", ref _mc1668[130], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1664)))));
if ((u_1664 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1667[317]), V.Undef, fade_1654);
}
InvokeC(Arr(slideBg_742, wL_743, skyR_747, wB_748, wF_757, speedL_765, hud_766), "forEach", ref _mc1668[131], Fn((V _arrowThis1676, int _argc1669, V e_1675, V _a1672, V _a1673, V _a1674, V[] _rest1670) => {
IC[] _ic1677 = _ic;
return SetC(GetC(e_1675, "style", ref _ic1677[318]), "display", ((V)("none")), ref _ic1677[319]);
}, 1, "", true));
SetC(stands_768, "length", ((V)(0D)), ref _ic1667[320]);
SetC(GetC(scB_756, "style", ref _ic1667[321]), "display", ((V)("")), ref _ic1667[322]);
SetC(GetC(scF_764, "style", ref _ic1667[323]), "display", ((V)("")), ref _ic1667[324]);
Call(windOff_816, V.Undef);
if ((Round(ToNum(GetC(st_829, "lipV", ref _ic1667[325]))) >= 90D)) {
dive_826 = Call(diveScene_845, V.Undef);
SetC(st_829, "phase", ((V)("dive")), ref _ic1667[326]);
} else {
pool_825 = Call(poolScene_846, V.Undef);
SetC(st_829, "phase", ((V)("pool")), ref _ic1667[327]);
}
t1_1665 = InvokeC(GV("performance", ref _ic1667[328]), "now", ref _mc1668[132]);
@out_1666 = Fn((V _arrowThis1684, int _argc1678, V _a1680, V _a1681, V _a1682, V _a1683, V[] _rest1679) => {
MC[] _mc1687 = _mc;
IC[] _ic1686 = _ic;
double v_1685 = 0;
v_1685 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1686[329]), "now", ref _mc1687[133])) - ToNum(t1_1665)) / 320D));
InvokeC(flash_812, "setAttribute", ref _mc1687[134], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1685)))));
if ((v_1685 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1686[330]), V.Undef, @out_1666);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1667[331]), V.Undef, @out_1666);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1655[332]), V.Undef, fade_1654);
return default;
}, 0, "transition", false);
beep_844 = Fn((V _self1688, int _argc1689, V f0_1695, V f1_1696, V dur_1697, V vol_1698, V[] _rest1690) => {
MC[] _mc1709 = _mc;
IC[] _ic1707 = _ic;
V a_1702 = default;
V t_1703 = default;
V o_1704 = default;
V g_1705 = default;
V type_1699 = default;
V delay_1700 = default;
V nm_1701 = default;
if (_self1688.IsNullish) _self1688 = GlobalV;
type_1699 = (_argc1689 > 4 ? _rest1690[0] : V.Undef);
delay_1700 = (_argc1689 > 5 ? _rest1690[1] : V.Undef);
nm_1701 = (_argc1689 > 6 ? _rest1690[2] : V.Undef);
if (Truthy(NOAC_842)) {
if (Truthy((nm_1701 is var _t1706 && !Truthy(_t1706) ? _t1706 : GetK(SFX_21, nm_1701)))) {
InvokeK(SFX_21, nm_1701);
}
return default;
}
a_1702 = Call(snd_843, V.Undef);
if (!(Truthy(a_1702))) {
return default;
}
t_1703 = Add(GetC(a_1702, "currentTime", ref _ic1707[333]), (delay_1700 is var _t1708 && Truthy(_t1708) ? _t1708 : ((V)(0D))));
o_1704 = InvokeC(a_1702, "createOscillator", ref _mc1709[135]);
g_1705 = InvokeC(a_1702, "createGain", ref _mc1709[136]);
SetC(o_1704, "type", (type_1699 is var _t1710 && Truthy(_t1710) ? _t1710 : ((V)("sine"))), ref _ic1707[334]);
InvokeC(GetC(o_1704, "frequency", ref _ic1707[335]), "setValueAtTime", ref _mc1709[137], f0_1695, t_1703);
InvokeC(GetC(o_1704, "frequency", ref _ic1707[336]), "exponentialRampToValueAtTime", ref _mc1709[138], f1_1696, Add(t_1703, dur_1697));
InvokeC(GetC(g_1705, "gain", ref _ic1707[337]), "setValueAtTime", ref _mc1709[139], ((V)(0.0001)), t_1703);
InvokeC(GetC(g_1705, "gain", ref _ic1707[338]), "exponentialRampToValueAtTime", ref _mc1709[140], vol_1698, Add(t_1703, ((V)(Min(0.06, (ToNum(dur_1697) / 4D))))));
InvokeC(GetC(g_1705, "gain", ref _ic1707[339]), "setValueAtTime", ref _mc1709[141], vol_1698, Add(t_1703, ((V)((ToNum(dur_1697) * 0.8)))));
InvokeC(GetC(g_1705, "gain", ref _ic1707[340]), "exponentialRampToValueAtTime", ref _mc1709[142], ((V)(0.0001)), Add(t_1703, dur_1697));
InvokeC(o_1704, "connect", ref _mc1709[143], g_1705);
InvokeC(g_1705, "connect", ref _mc1709[144], GetC(a_1702, "destination", ref _ic1707[341]));
InvokeC(o_1704, "start", ref _mc1709[145], t_1703);
InvokeC(o_1704, "stop", ref _mc1709[146], Add(Add(t_1703, dur_1697), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_845 = Fn((V _self1711, int _argc1712, V _a1714, V _a1715, V _a1716, V _a1717, V[] _rest1713) => {
MC[] _mc1758 = _mc;
IC[] _ic1729 = _ic;
V T0_1718 = default;
double DUR_1719 = 0;
V R_1720 = default;
V gB_1721 = default;
V gF_1722 = default;
V done_1723 = default;
V cloud_1724 = default;
V layer_1725 = default;
V far_1726 = default;
V mid_1727 = default;
V near_1728 = default;
if (_self1711.IsNullish) _self1711 = GlobalV;
T0_1718 = tNow_823;
DUR_1719 = 1500D;
R_1720 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1721 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_756);
gF_1722 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
done_1723 = (false ? V.True : V.False);
SetC(GetC(scB_756, "style", ref _ic1729[342]), "display", ((V)("")), ref _ic1729[343]);
SetC(GetC(scF_764, "style", ref _ic1729[344]), "display", ((V)("")), ref _ic1729[345]);
SetC(gB_1721, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").V(Add(H_740, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1729[346]);
cloud_1724 = Fn((V _arrowThis1738, int _argc1730, V s_1736, V o_1737, V _a1734, V _a1735, V[] _rest1731) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, s_1736)).S(")\" fill=\"#ffffff\" opacity=\"").V(o_1737).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 2, "", true);
layer_1725 = Fn((V _arrowThis1751, int _argc1739, V n_1745, V par_1746, V s0_1747, V s1_1748, V[] _rest1740) => {
MC[] _mc1757 = _mc;
IC[] _ic1756 = _ic;
V L_1752 = default;
V o_1749 = default;
V spd_1750 = default;
o_1749 = (_argc1739 > 4 ? _rest1740[0] : V.Undef);
spd_1750 = (_argc1739 > 5 ? _rest1740[1] : V.Undef);
L_1752 = Arr();
{
double j_1753 = 0;
j_1753 = 0D;
while (true) {
if (!(Lt(((V)(j_1753)), n_1745))) break;
V e_1755 = default;
e_1755 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, par_1746);
SetC(e_1755, "innerHTML", Call(cloud_1724, V.Undef, Add(s0_1747, ((V)((ToNum(Call(R_1720, V.Undef)) * (ToNum(s1_1748) - ToNum(s0_1747)))))), o_1749), ref _ic1756[347]);
PushC(L_1752, ref _mc1757[147], Lit(ref _sh[50], _ln[50], e_1755, ((V)(((ToNum(Add(((V)(j_1753)), Call(R_1720, V.Undef))) / ToNum(n_1745)) * ToNum(W_739)))), ((V)(((ToNum(Call(R_1720, V.Undef)) * ToNum(Add(H_740, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1750) * (0.8 + (ToNum(Call(R_1720, V.Undef)) * 0.4)))))));
j_1753++;
}
}
return L_1752;
return default;
}, 6, "", true);
far_1726 = Call(layer_1725, V.Undef, ((V)(9D)), gB_1721, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1727 = Call(layer_1725, V.Undef, ((V)(5D)), gB_1721, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1728 = Call(layer_1725, V.Undef, ((V)(3D)), gF_1722, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_817, "hide", ref _mc1758[148], (false ? V.True : V.False));
InvokeC(me_817, "yaw", ref _mc1758[149], ((V)(0D)));
InvokeC(me_817, "depth", ref _mc1758[150], ((V)(0D)));
InvokeC(me_817, "play", ref _mc1758[151], ((V)("idle")));
InvokeC(ctx_736, "timer", ref _mc1758[152], ((V)("")));
Call(beep_844, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1759, int _argc1760, V dt_1766, V t_1767, V _a1764, V _a1765, V[] _rest1761) => {
MC[] _mc1791 = _mc;
IC[] _ic1792 = _ic;
double u_1768 = 0;
double q_1769 = 0;
double acc_1770 = 0;
V y_1771 = default;
if (_self1759.IsNullish) _self1759 = GlobalV;
u_1768 = ((ToNum(t_1767) - ToNum(T0_1718)) / DUR_1719);
q_1769 = ((ToNum(t_1767) - ToNum(T0_1718)) / 1000D);
acc_1770 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1768 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1726, mid_1727, near_1728), "forEach", ref _mc1791[155], Fn((V _arrowThis1779, int _argc1772, V L_1778, V _a1775, V _a1776, V _a1777, V[] _rest1773) => {
MC[] _mc1790 = _mc;
return InvokeC(L_1778, "forEach", ref _mc1790[154], Fn((V _arrowThis1787, int _argc1780, V c_1786, V _a1783, V _a1784, V _a1785, V[] _rest1781) => {
MC[] _mc1789 = _mc;
IC[] _ic1788 = _ic;
OpSetC(c_1786, "y", 1, ((V)(((ToNum(GetC(c_1786, "spd", ref _ic1788[348])) * acc_1770) * ToNum(dt_1766)))), ref _ic1788[349]);
if (LtN(GetC(c_1786, "y", ref _ic1788[350]), (-220D))) {
SetC(c_1786, "y", Add(Add(H_740, ((V)(160D))), ((V)((ToNum(Call(R_1720, V.Undef)) * 120D)))), ref _ic1788[351]);
SetC(c_1786, "x", ((V)((ToNum(Call(R_1720, V.Undef)) * ToNum(W_739)))), ref _ic1788[352]);
}
InvokeC(GetC(c_1786, "e", ref _ic1788[355]), "setAttribute", ref _mc1789[153], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1786, "x", ref _ic1788[353]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1786, "y", ref _ic1788[354]))).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1771 = ((u_1768 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_740) * 0.56))), ((V)((1D - Pow((1D - (u_1768 / 0.18)), 2D))))) : ((V)(((u_1768 > 0.8) ? ((ToNum(H_740) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1768 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_740) * 0.6) + 170D))) : ((ToNum(H_740) * 0.56) + (6D * FdLibm.Sin((q_1769 * 9D))))))));
InvokeC(me_817, "set", ref _mc1791[158], ((V)((((ToNum(W_739) / 2D) + (10D * FdLibm.Sin((q_1769 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1792[356]), "random", ref _mc1791[156])) - 0.5) * 3D)))), Add(y_1771, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1792[357]), "random", ref _mc1791[157])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_817, "rot", ref _mc1791[159], ((V)((5D * FdLibm.Sin((q_1769 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_817, "pose", ref _mc1791[160], NewObj(9).Spread(Call(HUP_828, V.Undef, ((V)(q_1769)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1769 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1769 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1769 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1769 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1768 >= 1D) && !(Truthy(done_1723)))) {
V t0_1793 = default;
V fade_1794 = default;
done_1723 = (true ? V.True : V.False);
t0_1793 = InvokeC(GV("performance", ref _ic1792[358]), "now", ref _mc1791[161]);
fade_1794 = Fn((V _arrowThis1801, int _argc1795, V _a1797, V _a1798, V _a1799, V _a1800, V[] _rest1796) => {
MC[] _mc1806 = _mc;
IC[] _ic1805 = _ic;
double w_1802 = 0;
V t1_1803 = default;
V @out_1804 = default;
w_1802 = ((ToNum(InvokeC(GV("performance", ref _ic1805[359]), "now", ref _mc1806[162])) - ToNum(t0_1793)) / 110D);
InvokeC(flash_812, "setAttribute", ref _mc1806[163], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1802)))));
if ((w_1802 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1805[360]), V.Undef, fade_1794);
}
InvokeC(gB_1721, "remove", ref _mc1806[164]);
InvokeC(gF_1722, "remove", ref _mc1806[165]);
InvokeC(me_817, "rot", ref _mc1806[166], ((V)(0D)));
dive_826 = V.Null;
pool_825 = Call(poolScene_846, V.Undef);
SetC(st_829, "phase", ((V)("pool")), ref _ic1805[361]);
t1_1803 = InvokeC(GV("performance", ref _ic1805[362]), "now", ref _mc1806[167]);
@out_1804 = Fn((V _arrowThis1813, int _argc1807, V _a1809, V _a1810, V _a1811, V _a1812, V[] _rest1808) => {
MC[] _mc1816 = _mc;
IC[] _ic1815 = _ic;
double v_1814 = 0;
v_1814 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1815[363]), "now", ref _mc1816[168])) - ToNum(t1_1803)) / 280D));
InvokeC(flash_812, "setAttribute", ref _mc1816[169], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1814)))));
if ((v_1814 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1815[364]), V.Undef, @out_1804);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1805[365]), V.Undef, @out_1804);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1792[366]), V.Undef, fade_1794);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_846 = Fn((V _self1817, int _argc1818, V _a1820, V _a1821, V _a1822, V _a1823, V[] _rest1819) => {
MC[] _mc2858 = _mc;
IC[] _ic2831 = _ic;
V k_1824 = default;
V v_1825 = default;
Tup tr_1826 = default;
double pts_1827 = 0;
double PX_1828 = 0;
double PY_1829 = 0;
double RX_1830 = 0;
double RY_1831 = 0;
double TB_1832 = 0;
double IR_1833 = 0;
double WY_1834 = 0;
double LX_1835 = 0;
V ell_1836 = default;
JsStrBuf b_1837 = null;
V R_1838 = default;
V water_1839 = default;
V duck_1840 = default;
V ballS_1841 = default;
V duckG_1842 = default;
V ballG_1843 = default;
V waterW_1844 = default;
V flood_1845 = default;
double YW_1846 = 0;
V splG_1847 = default;
V wc_1848 = default;
V waterF_1849 = default;
V ringG_1850 = default;
V rings_1851 = default;
V front_1852 = default;
V spillG_1853 = default;
JsStrBuf f_1854 = null;
V spots_1855 = default;
double vr_1856 = 0;
double LV_1857 = 0;
V BIG_1858 = default;
double PLAY_1859 = 0;
V T0p_1860 = default;
V noticeAt_1861 = default;
V fallAt_1862 = default;
V hitAt_1863 = default;
double FX0_1864 = 0;
V meXA_1865 = default;
V UPL_1866 = default;
V fx_1867 = default;
V pre_1868 = default;
V BIGs_1869 = default;
V hit_1870 = default;
V WO_1871 = default;
V WB_1872 = default;
V WL_1873 = default;
double km_1874 = 0;
double HSTOP_1875 = 0;
double H1_1876 = 0;
double R1_1877 = 0;
double H2_1878 = 0;
double WC_1879 = 0;
double CV_1880 = 0;
V LENS_1881 = default;
double T2_1882 = 0;
double HOLD_1883 = 0;
double T3_1884 = 0;
double POP_1885 = 0;
V Rq_1886 = default;
V ringL_1887 = default;
V backG_1888 = default;
V colG_1889 = default;
V frontG_1890 = default;
V dropG_1891 = default;
V foam_1892 = default;
V foamPatch_1893 = default;
V srings_1894 = default;
V minis_1895 = default;
V splats_1896 = default;
V drops_1897 = default;
V spawn_1898 = default;
V inPool_1899 = default;
V su_1900 = default;
V land_1901 = default;
V crowns_1902 = default;
V crownUpd_1903 = default;
V colE_1904 = default;
V colC_1905 = default;
V colH_1906 = default;
double headOut_1907 = 0;
V colD_1908 = default;
V colUpd_1909 = default;
V bow_1910 = default;
V splashUpd_1911 = default;
double U0_1912 = 0;
double F0_1913 = 0;
double F1_1914 = 0;
double CR0_1915 = 0;
double CR1_1916 = 0;
double CBR_1917 = 0;
double CH_1918 = 0;
double CD_1919 = 0;
double CTOP_1920 = 0;
V cvId_1921 = default;
V cvG_1922 = default;
V lensG_1923 = default;
V cvClip_1924 = default;
V cvBody_1925 = default;
V cvIn_1926 = default;
V cvLight_1927 = default;
V cvFoam_1928 = default;
V cvEdge_1929 = default;
V cvRim_1930 = default;
V caus_1931 = default;
V bubs_1932 = default;
V strk_1933 = default;
double nB_1934 = 0;
V blg_1935 = default;
V fng_1936 = default;
V hmp_1937 = default;
V fdr_1938 = default;
V cspr_1939 = default;
double nL_1940 = 0;
V eTop_1941 = default;
V lens_1942 = default;
double cvSfx_1943 = 0;
double cvHit_1944 = 0;
V cvB_1945 = default;
V cvUpd_1946 = default;
V plumeP_1947 = default;
V fallP_1948 = default;
V shakeOff_1949 = default;
V laugh_1950 = default;
V shakeG_1951 = default;
double DROP_1952 = 0;
V lvlY_1953 = default;
V preScene_1954 = default;
V bigScene_1955 = default;
V boom_1956 = default;
if (_self1817.IsNullish) _self1817 = GlobalV;
crownUpd_1903 = Fn((V _self1957, int _argc1958, V c_1964, V w_1965, V _a1962, V _a1963, V[] _rest1959) => {
MC[] _mc1976 = _mc;
IC[] _ic1975 = _ic;
double up_1966 = 0;
V fall_1967 = default;
double hk_1968 = 0;
double rr_1969 = 0;
double ry_1970 = 0;
double tr_1971 = 0;
V P_1972 = default;
V half_1973 = default;
Tup fr_1974 = default;
if (_self1957.IsNullish) _self1957 = GlobalV;
if ((!(Truthy(GetC(c_1964, "on", ref _ic1975[367]))) || LtN(w_1965, 0D))) {
InvokeC(GetC(c_1964, "b", ref _ic1975[368]), "setAttribute", ref _mc1976[170], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1964, "f", ref _ic1975[369]), "setAttribute", ref _mc1976[171], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1964, "hl", ref _ic1975[370]), "setAttribute", ref _mc1976[172], ((V)("d")), ((V)("")));
return default;
}
up_1966 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1965) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1967 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1965) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1968 = (up_1966 * (1D - (ToNum(fall_1967) * ToNum(fall_1967))));
rr_1969 = (ToNum(GetC(c_1964, "R", ref _ic1975[371])) * ((0.45 + (0.55 * up_1966)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1965) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1970 = (rr_1969 * 0.24);
tr_1971 = (2.5 + (3D * km_1874));
P_1972 = FnTup((V _arrowThis1985, int _argc1977, V a_1983, V h_1984, V _a1981, V _a1982, V[] _rest1978) => {
IC[] _ic1989 = _ic;
double x_1986 = 0;
double y_1987 = 0;
double f_1988 = 0;
x_1986 = (FdLibm.Cos(ToNum(a_1983)) * rr_1969);
y_1987 = (FdLibm.Sin(ToNum(a_1983)) * ry_1970);
f_1988 = (1D + ((0.2 * ToNum(h_1984)) / Max(1D, ToNum(GetC(c_1964, "H", ref _ic1989[372])))));
return new Tup(((V)((LX_1835 + (x_1986 * f_1988)))), ((V)(((WY_1834 + (y_1987 * f_1988)) - ToNum(h_1984)))));
return default;
}, 2, "", true);
if ((GeN(w_1965, 0.42) && !(Truthy(GetC(c_1964, "out", ref _ic1975[373]))))) {
SetC(c_1964, "out", ((V)(1D)), ref _ic1975[374]);
{
double i_1990 = 0;
i_1990 = 0D;
while (true) {
if (!((i_1990 < (2D * ToNum(GetC(c_1964, "n", ref _ic1975[375])))))) break;
double a_1992 = 0;
Tup p_1993 = default;
a_1992 = ((i_1990 / (2D * ToNum(GetC(c_1964, "n", ref _ic1975[376])))) * ToNum(TAU_22));
p_1993 = CallT(P_1972, V.Undef, ((V)(a_1992)), ((V)((ToNum(GetC(c_1964, "H", ref _ic1975[377])) * 0.9))));
Call(spawn_1898, V.Undef, p_1993.Get(0), p_1993.Get(1), ((V)(((FdLibm.Cos(a_1992) * (50D + (140D * km_1874))) * (0.6 + (ToNum(Call(Rq_1886, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1874))) * (0.5 + (ToNum(Call(Rq_1886, V.Undef)) * 0.6))))), ((V)((tr_1971 * 1.1))), ((V)(((WY_1834 + ((FdLibm.Sin(a_1992) * ry_1970) * 1.4)) + 6D))));
i_1990 = (i_1990 + 2D);
}
}
}
if ((hk_1968 < 0.02)) {
InvokeC(GetC(c_1964, "b", ref _ic1975[378]), "setAttribute", ref _mc1976[173], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1964, "f", ref _ic1975[379]), "setAttribute", ref _mc1976[174], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1964, "hl", ref _ic1975[380]), "setAttribute", ref _mc1976[175], ((V)("d")), ((V)("")));
return default;
}
half_1973 = FnTup((V _arrowThis2003, int _argc1994, V a0_2000, V a1_2001, V tips_2002, V _a1999, V[] _rest1995) => {
MC[] _mc2016 = _mc;
IC[] _ic2009 = _ic;
V N_2004 = default;
V @base_2005 = default;
V top_2006 = default;
JsStrBuf tipd_2007 = null;
JsStrBuf d_2008 = null;
N_2004 = GetC(c_1964, "n", ref _ic2009[381]);
@base_2005 = Arr();
top_2006 = Arr();
tipd_2007 = JsStrBuf.Local("");
{
double i_2010 = 0;
i_2010 = 0D;
while (true) {
if (!(Le(((V)(i_2010)), N_2004))) break;
V a_2012 = default;
V spike_2013 = default;
double h_2014 = 0;
V p_2015 = default;
a_2012 = Add(a0_2000, ((V)((((ToNum(a1_2001) - ToNum(a0_2000)) * i_2010) / ToNum(N_2004)))));
spike_2013 = (((i_2010 % 2D) == 0D) ? V.True : V.False);
h_2014 = ((ToNum(GetC(c_1964, "H", ref _ic2009[382])) * hk_1968) * (Truthy(spike_2013) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_2010 * 2.7))), GetC(c_1964, "R", ref _ic2009[383]))))))) : 0.5));
PushC(@base_2005, ref _mc2016[176], Call(P_1972, V.Undef, a_2012, ((V)(0D))));
p_2015 = Call(P_1972, V.Undef, a_2012, ((V)(h_2014)));
PushC(top_2006, ref _mc2016[177], p_2015);
if (Truthy((spike_2013 is var _t2017 && !Truthy(_t2017) ? _t2017 : tips_2002))) {
tipd_2007.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_2015, 0), ((V)(tr_1971))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_2015, 1)) - (tr_1971 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1971)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1971)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1971))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1971)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1971)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1971))))).S(" 0");
}
i_2010++;
}
}
d_2008 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_2005, "map", ref _mc2016[178], Fn((V _arrowThis2025, int _argc2018, V p_2024, V _a2021, V _a2022, V _a2023, V[] _rest2019) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2024, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2024, 1))).End()));
}, 1, "", true)), "join", ref _mc2016[179], ((V)("L")))).End());
{
V i_2026 = default;
i_2026 = N_2004;
while (true) {
if (!(GeN(i_2026, 0D))) break;
V p_2028 = default;
p_2028 = GetK(top_2006, i_2026);
if (SEq(i_2026, N_2004)) {
d_2008.S("L").V(Call(r2_20, V.Undef, GetI(p_2028, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2028, 1)));
} else {
V q_2029 = default;
q_2029 = GetK(top_2006, Add(i_2026, ((V)(1D))));
d_2008.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2028, 0), GetI(q_2029, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_2028, 1)), ToNum(GetI(q_2029, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2028, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2028, 1)));
}
PostInc(ref i_2026, -1D);
}
}
return new Tup(((V)(string.Concat(d_2008.Str, "Z", tipd_2007.Str))), top_2006);
return default;
}, 3, "", true);
InvokeC(GetC(c_1964, "b", ref _ic1975[384]), "setAttribute", ref _mc1976[180], ((V)("d")), CallT(half_1973, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1968 > 0.5) ? V.True : V.False)).Get(0));
fr_1974 = CallT(half_1973, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1968 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1964, "f", ref _ic1975[385]), "setAttribute", ref _mc1976[181], ((V)("d")), fr_1974.Get(0));
InvokeC(GetC(c_1964, "hl", ref _ic1975[387]), "setAttribute", ref _mc1976[185], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1974.Get(1), "slice", ref _mc1976[182], ((V)(2D)), ((V)((-2D)))), "map", ref _mc1976[183], Fn((V _arrowThis2037, int _argc2030, V p_2036, V _a2033, V _a2034, V _a2035, V[] _rest2031) => {
IC[] _ic2038 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_2036, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2036, 1), ((V)(((ToNum(GetC(c_1964, "H", ref _ic2038[386])) * hk_1968) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc1976[184], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1909 = Fn((V _self2039, int _argc2040, V w_2046, V _a2043, V _a2044, V _a2045, V[] _rest2041) => {
MC[] _mc2057 = _mc;
double up_2047 = 0;
V fall_2048 = default;
double wob_2049 = 0;
double h_2050 = 0;
double wb_2051 = 0;
double wn_2052 = 0;
double rh_2053 = 0;
if (_self2039.IsNullish) _self2039 = GlobalV;
if (((H2_1878 <= 0D) || LtN(w_2046, 0D))) {
return default;
}
up_2047 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_2046) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_2048 = Call(cl_18, V.Undef, ((V)((((ToNum(w_2046) - HOLD_1883) + T2_1882) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_2049 = ((GtN(w_2046, 0.42) && LtN(w_2046, (HOLD_1883 - T2_1882))) ? (FdLibm.Sin((ToNum(w_2046) * 34D)) * 3D) : 0D);
h_2050 = (((H2_1878 * up_2047) * (1D - (ToNum(fall_2048) * ToNum(fall_2048)))) + wob_2049);
if ((GeN(w_2046, (HOLD_1883 - T2_1882)) && !(NumTruthy(headOut_1907)))) {
double rh_2054 = 0;
headOut_1907 = 1D;
rh_2054 = (WC_1879 * 0.7);
Call(spawn_1898, V.Undef, ((V)(LX_1835)), ((V)(((WY_1834 - H2_1878) + rh_2054))), ((V)(((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1874)))), ((V)(rh_2054)), ((V)((WY_1834 + 4D))));
{
double i_2055 = 0;
i_2055 = 0D;
while (true) {
if (!((i_2055 < (6D + (8D * km_1874))))) break;
Call(spawn_1898, V.Undef, ((V)((LX_1835 + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * WC_1879)))), ((V)(((WY_1834 - H2_1878) + rh_2054))), ((V)(((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * (160D + (200D * km_1874))))), ((V)((-(60D + (ToNum(Call(Rq_1886, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1886, V.Undef)) * 3.5)))), ((V)(((WY_1834 - 10D) + (ToNum(Call(Rq_1886, V.Undef)) * 40D)))));
i_2055++;
}
}
}
if ((h_2050 < 4D)) {
InvokeC(colE_1904, "setAttribute", ref _mc2057[186], ((V)("d")), ((V)("")));
InvokeC(colC_1905, "setAttribute", ref _mc2057[187], ((V)("d")), ((V)("")));
InvokeC(colH_1906, "setAttribute", ref _mc2057[188], ((V)("d")), ((V)("")));
return default;
}
wb_2051 = (WC_1879 * (1.1 + (0.7 * ToNum(fall_2048))));
wn_2052 = ((WC_1879 * 0.56) * (1D - (0.25 * ToNum(fall_2048))));
rh_2053 = (NumTruthy(headOut_1907) ? (wn_2052 * 0.95) : (WC_1879 * 0.7));
InvokeC(colE_1904, "setAttribute", ref _mc2057[189], ((V)("d")), Call(colD_1908, V.Undef, ((V)(h_2050)), ((V)(wb_2051)), ((V)(wn_2052)), ((V)(rh_2053)), ((V)(0D))));
InvokeC(colC_1905, "setAttribute", ref _mc2057[190], ((V)("d")), Call(colD_1908, V.Undef, ((V)((h_2050 * 0.92))), ((V)((wb_2051 * 0.4))), ((V)((wn_2052 * 0.38))), ((V)((rh_2053 * 0.42))), ((V)(((-wn_2052) * 0.2)))));
InvokeC(colH_1906, "setAttribute", ref _mc2057[191], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1835 - (wn_2052 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1834 - (h_2050 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1835 - (wn_2052 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1834 - h_2050) + (rh_2053 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1911 = Fn((V _self2058, int _argc2059, V u_2065, V dt_2066, V _a2063, V _a2064, V[] _rest2060) => {
MC[] _mc2070 = _mc;
IC[] _ic2071 = _ic;
double w_2067 = 0;
V fo_2068 = default;
double fs_2069 = 0;
if (_self2058.IsNullish) _self2058 = GlobalV;
w_2067 = (ToNum(u_2065) - HSTOP_1875);
su_1900 = u_2065;
fo_2068 = (LtN(u_2065, HSTOP_1875) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2065) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2069 = (((0.35 + (0.65 * ToNum(fo_2068))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2067 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1874)));
InvokeC(foam_1892, "setAttribute", ref _mc2070[192], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1835).S(" ").N((WY_1834 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2069)))).S(")").End())));
InvokeC(foam_1892, "setAttribute", ref _mc2070[193], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2068) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2067 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1893, "setAttribute", ref _mc2070[194], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((40D + (60D * km_1874)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2067 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1893, "setAttribute", ref _mc2070[195], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((9D + (12D * km_1874)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2067 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1893, "setAttribute", ref _mc2070[196], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2067 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2067 > 0D) ? 1D : 0D))))));
if ((w_2067 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_829, "fan", ref _ic2071[388])))) {
double n_2072 = 0;
SetC(st_829, "fan", ((V)(1D)), ref _ic2071[389]);
n_2072 = Round((10D + (40D * km_1874)));
{
double i_2073 = 0;
i_2073 = 0D;
while (true) {
if (!((i_2073 < n_2072))) break;
double a_2075 = 0;
double sp_2076 = 0;
a_2075 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 2.3));
sp_2076 = ((150D + (380D * km_1874)) * (0.4 + (ToNum(Call(Rq_1886, V.Undef)) * 0.8)));
Call(spawn_1898, V.Undef, ((V)((LX_1835 + (FdLibm.Cos(a_2075) * 12D)))), ((V)((WY_1834 - 6D))), ((V)((FdLibm.Cos(a_2075) * sp_2076))), ((V)((FdLibm.Sin(a_2075) * sp_2076))), ((V)((2.5 + (ToNum(Call(Rq_1886, V.Undef)) * (3D + (4D * km_1874)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2075) * sp_2076)) > 220D) ? ((WY_1834 + 50D) + (ToNum(Call(Rq_1886, V.Undef)) * 90D)) : ((WY_1834 - 12D) + (ToNum(Call(Rq_1886, V.Undef)) * 36D))))));
i_2073++;
}
}
}
InvokeC(crowns_1902, "forEach", ref _mc2070[197], Fn((V _arrowThis2084, int _argc2077, V c_2083, V _a2080, V _a2081, V _a2082, V[] _rest2078) => {
IC[] _ic2085 = _ic;
return Call(crownUpd_1903, V.Undef, c_2083, ((V)(((w_2067 - ToNum(GetC(c_2083, "t0", ref _ic2085[390]))) * ToNum((GetC(c_2083, "sp", ref _ic2085[391]) is var _t2086 && Truthy(_t2086) ? _t2086 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1909, V.Undef, ((V)((w_2067 - T2_1882))));
InvokeC(srings_1894, "forEach", ref _mc2070[202], Fn((V _arrowThis2094, int _argc2087, V r_2093, V _a2090, V _a2091, V _a2092, V[] _rest2088) => {
MC[] _mc2098 = _mc;
IC[] _ic2097 = _ic;
double q_2095 = 0;
double rr_2096 = 0;
q_2095 = (w_2067 - ToNum(GetC(r_2093, "d0", ref _ic2097[392])));
if (((q_2095 < 0D) || (GtN(GetC(r_2093, "d0", ref _ic2097[393]), 0.5) && (H2_1878 <= 0D)))) {
return default;
}
rr_2096 = (14D + ((((RX_1830 - IR_1833) - 24D) * (1D - FdLibm.Exp(((-q_2095) * 2.2)))) * (GtN(GetC(r_2093, "d0", ref _ic2097[394]), 0.5) ? 0.7 : 1D)));
InvokeC(GetC(r_2093, "e", ref _ic2097[395]), "setAttribute", ref _mc2098[198], ((V)("rx")), Call(r2_20, V.Undef, ((V)(rr_2096))));
InvokeC(GetC(r_2093, "e", ref _ic2097[396]), "setAttribute", ref _mc2098[199], ((V)("ry")), Call(r2_20, V.Undef, ((V)((rr_2096 * 0.2)))));
InvokeC(GetC(r_2093, "e", ref _ic2097[397]), "setAttribute", ref _mc2098[200], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2095 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(GetC(r_2093, "e", ref _ic2097[398]), "setAttribute", ref _mc2098[201], ((V)("stroke-width")), Call(r2_20, V.Undef, ((V)((3.5 - (2D * ToNum(Call(cl_18, V.Undef, ((V)((q_2095 / 1.5))), ((V)(0D)), ((V)(1D))))))))));
return default;
}, 1, "", true));
{
foreach (V _k2099 in new JsIter(drops_1897)) {
V q_2100 = default;
q_2100 = _k2099;
double sp_2101 = 0;
double sx_2102 = 0;
if (!(Truthy(GetC(q_2100, "on", ref _ic2071[399])))) {
continue;
}
OpSetC(q_2100, "vy", 0, ((V)((900D * ToNum(dt_2066)))), ref _ic2071[400]);
OpSetC(q_2100, "x", 0, ((V)((ToNum(GetC(q_2100, "vx", ref _ic2071[401])) * ToNum(dt_2066)))), ref _ic2071[402]);
OpSetC(q_2100, "y", 0, ((V)((ToNum(GetC(q_2100, "vy", ref _ic2071[403])) * ToNum(dt_2066)))), ref _ic2071[404]);
if ((GtN(GetC(q_2100, "vy", ref _ic2071[405]), 0D) && Ge(GetC(q_2100, "y", ref _ic2071[406]), GetC(q_2100, "ly", ref _ic2071[407])))) {
SetC(q_2100, "on", ((V)(0D)), ref _ic2071[408]);
SetC(GetC(GetC(q_2100, "g", ref _ic2071[409]), "style", ref _ic2071[410]), "display", ((V)("none")), ref _ic2071[411]);
if (!(Truthy(GetC(q_2100, "ns", ref _ic2071[412])))) {
Call(land_1901, V.Undef, GetC(q_2100, "x", ref _ic2071[413]), GetC(q_2100, "ly", ref _ic2071[414]));
}
continue;
}
sp_2101 = Hypot(ToNum(GetC(q_2100, "vx", ref _ic2071[415])), ToNum(GetC(q_2100, "vy", ref _ic2071[416])));
sx_2102 = (1D + Min(0.7, (sp_2101 / 1000D)));
InvokeC(GetC(q_2100, "g", ref _ic2071[421]), "setAttribute", ref _mc2070[203], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2100, "x", ref _ic2071[417]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2100, "y", ref _ic2071[418]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2100, "vy", ref _ic2071[419])), ToNum(GetC(q_2100, "vx", ref _ic2071[420]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2102)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2102))))).S(")").End())));
}
}
InvokeC(minis_1895, "forEach", ref _mc2070[210], Fn((V _arrowThis2110, int _argc2103, V o_2109, V _a2106, V _a2107, V _a2108, V[] _rest2104) => {
MC[] _mc2113 = _mc;
IC[] _ic2112 = _ic;
double q_2111 = 0;
q_2111 = (ToNum(su_1900) - ToNum(GetC(o_2109, "t0", ref _ic2112[422])));
if ((q_2111 > 0.6)) {
if ((q_2111 < 0.7)) {
InvokeC(GetC(o_2109, "e", ref _ic2112[423]), "setAttribute", ref _mc2113[204], ((V)("opacity")), ((V)(0D)));
}
return default;
}
InvokeC(GetC(o_2109, "e", ref _ic2112[425]), "setAttribute", ref _mc2113[205], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_2109, "x", ref _ic2112[424])));
InvokeC(GetC(o_2109, "e", ref _ic2112[427]), "setAttribute", ref _mc2113[206], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_2109, "y", ref _ic2112[426])));
InvokeC(GetC(o_2109, "e", ref _ic2112[428]), "setAttribute", ref _mc2113[207], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + ((20D * q_2111) / 0.6))))));
InvokeC(GetC(o_2109, "e", ref _ic2112[429]), "setAttribute", ref _mc2113[208], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((3D + ((20D * q_2111) / 0.6)) * 0.28)))));
InvokeC(GetC(o_2109, "e", ref _ic2112[430]), "setAttribute", ref _mc2113[209], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2111 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1896, "forEach", ref _mc2070[217], Fn((V _arrowThis2121, int _argc2114, V o_2120, V _a2117, V _a2118, V _a2119, V[] _rest2115) => {
MC[] _mc2125 = _mc;
IC[] _ic2124 = _ic;
double q_2122 = 0;
V g_2123 = default;
q_2122 = (ToNum(su_1900) - ToNum(GetC(o_2120, "t0", ref _ic2124[431])));
if ((q_2122 > 1.2)) {
if ((q_2122 < 1.3)) {
InvokeC(GetC(o_2120, "e", ref _ic2124[432]), "setAttribute", ref _mc2125[211], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2123 = Call(cl_18, V.Undef, ((V)((q_2122 / 0.08))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(o_2120, "e", ref _ic2124[434]), "setAttribute", ref _mc2125[212], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_2120, "x", ref _ic2124[433])));
InvokeC(GetC(o_2120, "e", ref _ic2124[436]), "setAttribute", ref _mc2125[213], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_2120, "y", ref _ic2124[435])));
InvokeC(GetC(o_2120, "e", ref _ic2124[437]), "setAttribute", ref _mc2125[214], ((V)("rx")), Call(r2_20, V.Undef, ((V)((9D * ToNum(g_2123))))));
InvokeC(GetC(o_2120, "e", ref _ic2124[438]), "setAttribute", ref _mc2125[215], ((V)("ry")), Call(r2_20, V.Undef, ((V)((3D * ToNum(g_2123))))));
InvokeC(GetC(o_2120, "e", ref _ic2124[439]), "setAttribute", ref _mc2125[216], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2122 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1946, V.Undef, ((V)(w_2067)), dt_2066);
if (Truthy(bow_1910)) {
InvokeC(bow_1910, "setAttribute", ref _mc2070[218], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2067 - ((CV_1880 >= 1D) ? CD_1919 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1946 = Fn((V _self2126, int _argc2127, V w_2133, V dt_2134, V _a2131, V _a2132, V[] _rest2128) => {
MC[] _mc2145 = _mc;
IC[] _ic2144 = _ic;
double tau_2135 = 0;
V body_2136 = default;
V edge_2137 = default;
V rim_2138 = default;
if (_self2126.IsNullish) _self2126 = GlobalV;
{
foreach (V _k2139 in new JsIter(lens_1942)) {
V q_2140 = default;
q_2140 = _k2139;
double tau_2141 = 0;
double s_2142 = 0;
double sc_2143 = 0;
tau_2141 = (ToNum(w_2133) - ToNum(GetC(q_2140, "ta", ref _ic2144[440])));
if ((tau_2141 < 0D)) {
continue;
}
if (Gt(((V)(tau_2141)), GetC(q_2140, "life", ref _ic2144[441]))) {
if (!(Truthy(GetC(q_2140, "gone", ref _ic2144[442])))) {
SetC(q_2140, "gone", ((V)(1D)), ref _ic2144[443]);
InvokeC(GetC(q_2140, "g", ref _ic2144[444]), "setAttribute", ref _mc2145[219], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2142 = ((ToNum(GetC(q_2140, "v0", ref _ic2144[445])) * tau_2141) + (((0.5 * ToNum(GetC(q_2140, "a", ref _ic2144[446]))) * tau_2141) * tau_2141));
sc_2143 = ((tau_2141 < 0.08) ? (1.25 - ((0.25 * tau_2141) / 0.08)) : 1D);
InvokeC(GetC(q_2140, "g", ref _ic2144[450]), "setAttribute", ref _mc2145[220], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2140, "x", ref _ic2144[447]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2141 * 5D))), GetC(q_2140, "ph", ref _ic2144[448])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2140, "y0", ref _ic2144[449]), ((V)(s_2142))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2143)))).S(")").End())));
InvokeC(GetC(q_2140, "g", ref _ic2144[452]), "setAttribute", ref _mc2145[221], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2140, "life", ref _ic2144[451])) - tau_2141) / 0.35))), ((V)(0D)), ((V)(1D)))));
InvokeC(GetC(q_2140, "tr", ref _ic2144[453]), "setAttribute", ref _mc2145[222], ((V)("d")), ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, ((V)((-Min(s_2142, 90D)))))).S("L0 0").End())));
}
}
if ((CV_1880 <= 0D)) {
return default;
}
if ((LtN(w_2133, CR0_1915) || GtN(w_2133, (CD_1919 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1922, "style", ref _ic2144[454]), "display", ref _ic2144[455]), "none")) {
SetC(GetC(cvG_1922, "style", ref _ic2144[456]), "display", ((V)("none")), ref _ic2144[457]);
}
return default;
}
SetC(GetC(cvG_1922, "style", ref _ic2144[458]), "display", ((V)("")), ref _ic2144[459]);
if (!(NumTruthy(cvSfx_1943))) {
cvSfx_1943 = 1D;
InvokeC(SFX_21, "splash", ref _mc2145[223]);
}
if (((!(NumTruthy(cvHit_1944)) && GeN(w_2133, CR1_1916)) && (CV_1880 > 0D))) {
cvHit_1944 = 1D;
InvokeC(SFX_21, "splash", ref _mc2145[224]);
}
tau_2135 = (ToNum(w_2133) - U0_1912);
body_2136 = ((V)(""));
edge_2137 = ((V)(""));
rim_2138 = ((V)(""));
if (LtN(w_2133, F0_1913)) {
V xt_2146 = default;
V xb_2147 = default;
double yT_2148 = 0;
double yB_2149 = 0;
double wb0_2150 = 0;
double wb_2151 = 0;
double wt_2152 = 0;
xt_2146 = Call(cl_18, V.Undef, ((V)((tau_2135 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2147 = Call(cl_18, V.Undef, ((V)(((tau_2135 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2148 = (WY_1834 - (((WY_1834 + (0.6 * ToNum(H_740))) * ToNum(xt_2146)) * (1.6 - (0.6 * ToNum(xt_2146)))));
yB_2149 = (WY_1834 - (((WY_1834 + (0.25 * ToNum(H_740))) * ToNum(xb_2147)) * (1.4 - (0.4 * ToNum(xb_2147)))));
wb0_2150 = (((CV_1880 >= 1D) ? 150D : 105D) * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2135 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2151 = (wb0_2150 * (1D - (0.55 * ToNum(xb_2147))));
wt_2152 = (wb0_2150 * (1.15 + (((CV_1880 >= 1D) ? 1.9 : 0.8) * ToNum(xt_2146))));
if ((((yB_2149 + 50D) > 0D) && ((yB_2149 - yT_2148) > 2D))) {
V P_2153 = default;
P_2153 = Call(plumeP_1947, V.Undef, ((V)(yT_2148)), ((V)(yB_2149)), ((V)(wb_2151)), ((V)(wt_2152)), w_2133, (LeN(xb_2147, 0D) ? V.True : V.False));
body_2136 = (edge_2137 = GetI(P_2153, 0));
InvokeC(cvFoam_1928, "setAttribute", ref _mc2145[225], ((V)("d")), GetI(P_2153, 1));
InvokeC(cvLight_1927, "setAttribute", ref _mc2145[226], ((V)("d")), GetI(Call(plumeP_1947, V.Undef, ((V)((yT_2148 + (0.14 * (yB_2149 - yT_2148))))), ((V)(yB_2149)), ((V)((wb_2151 * 0.5))), ((V)((wt_2152 * 0.58))), Add(w_2133, ((V)(1.7))), (LeN(xb_2147, 0D) ? V.True : V.False)), 0));
Object_assign(cvB_1945, Lit(ref _sh[51], _ln[51], ((V)(wt_2152)), ((V)(yT_2148))));
} else {
InvokeC(cvFoam_1928, "setAttribute", ref _mc2145[227], ((V)("d")), ((V)("")));
InvokeC(cvLight_1927, "setAttribute", ref _mc2145[228], ((V)("d")), ((V)("")));
SetC(cvB_1945, "top", ((V)((-999D))), ref _ic2144[460]);
}
} else {
V full_2154 = default;
V q_2155 = default;
V qd_2156 = default;
V yT_2157 = default;
V yB_2158 = default;
V F_2159 = default;
InvokeC(cvFoam_1928, "setAttribute", ref _mc2145[229], ((V)("d")), ((V)("")));
InvokeC(cvLight_1927, "setAttribute", ref _mc2145[230], ((V)("d")), ((V)("")));
SetC(cvB_1945, "top", ((V)((-999D))), ref _ic2144[461]);
full_2154 = ((CV_1880 >= 1D) ? V.True : V.False);
q_2155 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2133) - F0_1913) / (F1_1914 - F0_1913)))), ((V)(0D)), ((V)(1D)));
qd_2156 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2133) - CH_1918) / (CD_1919 - CH_1918)))), ((V)(0D)), ((V)(1D)));
yT_2157 = V.Undef;
yB_2158 = V.Undef;
if (Truthy(full_2154)) {
yB_2158 = (LtN(w_2133, F1_1914) ? ((V)(((-70D) + (ToNum(Add(H_740, ((V)(140D)))) * ((0.35 * ToNum(q_2155)) + ((0.65 * ToNum(q_2155)) * ToNum(q_2155))))))) : Add(H_740, ((V)(200D))));
yT_2157 = (LtN(w_2133, CH_1918) ? ((V)((-400D))) : Call(lerp_19, V.Undef, ((V)(CTOP_1920)), Add(H_740, ((V)(110D))), ((V)((ToNum(qd_2156) * ToNum(qd_2156))))));
} else {
double hb_2160 = 0;
double ys_2161 = 0;
hb_2160 = (0.75 * ToNum(H_740));
ys_2161 = (0.52 * ToNum(H_740));
yB_2158 = ((V)((LtN(w_2133, CH_1918) ? (((-70D) + ((ys_2161 + 70D) * ((0.35 * ToNum(q_2155)) + ((0.65 * ToNum(q_2155)) * ToNum(q_2155))))) + (GtN(w_2133, F1_1914) ? ((8D * FdLibm.Sin(((ToNum(w_2133) - F1_1914) * 30D))) * FdLibm.Exp(((-(ToNum(w_2133) - F1_1914)) * 12D))) : 0D)) : (ys_2161 + (((((ToNum(H_740) - ys_2161) + hb_2160) + 110D) * ToNum(qd_2156)) * ToNum(qd_2156))))));
yT_2157 = ((V)((ToNum(yB_2158) - hb_2160)));
}
F_2159 = Call(fallP_1948, V.Undef, ((V)((-40D))), Add(W_739, ((V)(40D))), yT_2157, yB_2158, w_2133);
body_2136 = GetC(F_2159, "body", ref _ic2144[462]);
edge_2137 = Add(GetC(F_2159, "bot", ref _ic2144[463]), GetC(F_2159, "top", ref _ic2144[464]));
rim_2138 = Add(GetC(F_2159, "botIn", ref _ic2144[465]), GetC(F_2159, "topIn", ref _ic2144[466]));
}
InvokeC(fdr_1938, "forEach", ref _mc2145[232], Fn((V _arrowThis2169, int _argc2162, V q_2168, V _a2165, V _a2166, V _a2167, V[] _rest2163) => {
MC[] _mc2173 = _mc;
IC[] _ic2172 = _ic;
double ta_2170 = 0;
double y_2171 = 0;
ta_2170 = (ToNum(w_2133) - ToNum(GetC(q_2168, "t0", ref _ic2172[467])));
if (((ta_2170 < 0D) || GtN(w_2133, (F1_1914 + 0.02)))) {
if (Truthy(GetC(q_2168, "on", ref _ic2172[468]))) {
SetC(q_2168, "on", ((V)(0D)), ref _ic2172[469]);
SetC(GetC(GetC(q_2168, "g", ref _ic2172[470]), "style", ref _ic2172[471]), "display", ((V)("none")), ref _ic2172[472]);
}
return default;
}
y_2171 = (((-20D) + (ToNum(GetC(q_2168, "v", ref _ic2172[473])) * ta_2170)) + ((700D * ta_2170) * ta_2170));
if (Gt(((V)(y_2171)), Add(H_740, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2168, "on", ref _ic2172[474])))) {
SetC(q_2168, "on", ((V)(1D)), ref _ic2172[475]);
SetC(GetC(GetC(q_2168, "g", ref _ic2172[476]), "style", ref _ic2172[477]), "display", ((V)("")), ref _ic2172[478]);
}
InvokeC(GetC(q_2168, "g", ref _ic2172[480]), "setAttribute", ref _mc2173[231], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2168, "x", ref _ic2172[479]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2171)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2170 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
InvokeC(cvBody_1925, "setAttribute", ref _mc2145[233], ((V)("d")), body_2136);
InvokeC(cvClip_1924, "setAttribute", ref _mc2145[234], ((V)("d")), body_2136);
InvokeC(cvEdge_1929, "setAttribute", ref _mc2145[235], ((V)("d")), edge_2137);
InvokeC(cvRim_1930, "setAttribute", ref _mc2145[236], ((V)("d")), rim_2138);
InvokeC(caus_1931, "forEach", ref _mc2145[239], Fn((V _arrowThis2181, int _argc2174, V c_2180, V _a2177, V _a2178, V _a2179, V[] _rest2175) => {
MC[] _mc2183 = _mc;
IC[] _ic2182 = _ic;
OpSetC(c_2180, "x", 0, ((V)((ToNum(GetC(c_2180, "vx", ref _ic2182[481])) * ToNum(dt_2134)))), ref _ic2182[482]);
if (LtN(GetC(c_2180, "x", ref _ic2182[483]), (-120D))) {
OpSetC(c_2180, "x", 0, Add(W_739, ((V)(240D))), ref _ic2182[484]);
}
if (Gt(GetC(c_2180, "x", ref _ic2182[485]), Add(W_739, ((V)(120D))))) {
OpSetC(c_2180, "x", 1, Add(W_739, ((V)(240D))), ref _ic2182[486]);
}
InvokeC(GetC(c_2180, "e", ref _ic2182[488]), "setAttribute", ref _mc2183[237], ((V)("cx")), Call(r2_20, V.Undef, GetC(c_2180, "x", ref _ic2182[487])));
InvokeC(GetC(c_2180, "e", ref _ic2182[491]), "setAttribute", ref _mc2183[238], ((V)("cy")), Call(r2_20, V.Undef, Add(GetC(c_2180, "y", ref _ic2182[489]), ((V)((6D * FdLibm.Sin(((ToNum(w_2133) * 3D) + (ToNum(GetC(c_2180, "x", ref _ic2182[490])) * 0.01)))))))));
return default;
}, 1, "", true));
InvokeC(bubs_1932, "forEach", ref _mc2145[242], Fn((V _arrowThis2191, int _argc2184, V b_2190, V _a2187, V _a2188, V _a2189, V[] _rest2185) => {
MC[] _mc2193 = _mc;
IC[] _ic2192 = _ic;
OpSetC(b_2190, "y", 0, ((V)((ToNum((LtN(w_2133, F1_1914) ? ((V)(700D)) : GetC(b_2190, "vy", ref _ic2192[492]))) * ToNum(dt_2134)))), ref _ic2192[493]);
if (LtN(GetC(b_2190, "y", ref _ic2192[494]), (-20D))) {
OpSetC(b_2190, "y", 0, Add(H_740, ((V)(60D))), ref _ic2192[495]);
}
if (Gt(GetC(b_2190, "y", ref _ic2192[496]), Add(H_740, ((V)(40D))))) {
OpSetC(b_2190, "y", 1, Add(H_740, ((V)(60D))), ref _ic2192[497]);
}
InvokeC(GetC(b_2190, "e", ref _ic2192[500]), "setAttribute", ref _mc2193[240], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(b_2190, "x", ref _ic2192[498]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2133) * 7D))), GetC(b_2190, "ph", ref _ic2192[499]))))))))));
InvokeC(GetC(b_2190, "e", ref _ic2192[502]), "setAttribute", ref _mc2193[241], ((V)("cy")), Call(r2_20, V.Undef, GetC(b_2190, "y", ref _ic2192[501])));
return default;
}, 1, "", true));
InvokeC(strk_1933, "forEach", ref _mc2145[244], Fn((V _arrowThis2201, int _argc2194, V s_2200, V _a2197, V _a2198, V _a2199, V[] _rest2195) => {
MC[] _mc2205 = _mc;
IC[] _ic2204 = _ic;
V fl_2202 = default;
V L_2203 = default;
fl_2202 = (LtN(w_2133, (F1_1914 + 0.08)) ? V.True : V.False);
L_2203 = (Truthy(fl_2202) ? ((V)((ToNum(GetC(s_2200, "l", ref _ic2204[503])) * 1.8))) : GetC(s_2200, "l", ref _ic2204[504]));
OpSetC(s_2200, "y", 0, ((V)(((Truthy(fl_2202) ? 1100D : (-90D)) * ToNum(dt_2134)))), ref _ic2204[505]);
if (LtN(GetC(s_2200, "y", ref _ic2204[506]), ((-ToNum(GetC(s_2200, "l", ref _ic2204[507]))) * 2D))) {
OpSetC(s_2200, "y", 0, Add(H_740, ((V)((ToNum(GetC(s_2200, "l", ref _ic2204[508])) * 4D)))), ref _ic2204[509]);
}
if (Gt(GetC(s_2200, "y", ref _ic2204[510]), Add(H_740, GetC(s_2200, "l", ref _ic2204[511])))) {
OpSetC(s_2200, "y", 1, Add(H_740, ((V)((ToNum(GetC(s_2200, "l", ref _ic2204[512])) * 4D)))), ref _ic2204[513]);
}
InvokeC(GetC(s_2200, "e", ref _ic2204[516]), "setAttribute", ref _mc2205[243], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(s_2200, "x", ref _ic2204[514]))).S(" ").V(Call(r2_20, V.Undef, GetC(s_2200, "y", ref _ic2204[515]))).S("q").N((Truthy(fl_2202) ? 3D : 12D)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(L_2203) * 0.5))))).S(" 0 ").V(Call(r2_20, V.Undef, L_2203)).End())));
return default;
}, 1, "", true));
InvokeC(cspr_1939, "forEach", ref _mc2145[249], Fn((V _arrowThis2214, int _argc2206, V q_2212, V i_2213, V _a2210, V _a2211, V[] _rest2207) => {
MC[] _mc2219 = _mc;
IC[] _ic2216 = _ic;
double tl_2215 = 0;
tl_2215 = ((U0_1912 + 0.03) + ((0.2 * ToNum(i_2213)) / ToNum(GetLen(cspr_1939))));
if ((((!(Truthy(GetC(q_2212, "on", ref _ic2216[517]))) && LtN(w_2133, F0_1913)) && GtN(GetC(cvB_1945, "top", ref _ic2216[518]), (-10D))) && GeN(w_2133, tl_2215))) {
double x_2217 = 0;
x_2217 = (PX_1828 + ((((ToNum(Call(Rq_1886, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1945, "bw", ref _ic2216[519]))) * 0.9));
Object_assign(q_2212, Lit(ref _sh[52], _ln[52], ((V)(1D)), w_2133, ((V)(x_2217)), ((V)((ToNum(GetC(cvB_1945, "top", ref _ic2216[520])) - 6D))), ((V)((((x_2217 - PX_1828) * 1.4) + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1886, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2212, "on", ref _ic2216[521]), 1D)) {
double g_2218 = 0;
OpSetC(q_2212, "vy", 0, ((V)((900D * ToNum(dt_2134)))), ref _ic2216[522]);
OpSetC(q_2212, "x", 0, ((V)((ToNum(GetC(q_2212, "vx", ref _ic2216[523])) * ToNum(dt_2134)))), ref _ic2216[524]);
OpSetC(q_2212, "y", 0, ((V)((ToNum(GetC(q_2212, "vy", ref _ic2216[525])) * ToNum(dt_2134)))), ref _ic2216[526]);
g_2218 = (1D + ((ToNum(w_2133) - ToNum(GetC(q_2212, "t0", ref _ic2216[527]))) * 2D));
if ((((ToNum(w_2133) - ToNum(GetC(q_2212, "t0", ref _ic2216[528]))) > 0.7) || Gt(GetC(q_2212, "y", ref _ic2216[529]), Add(H_740, ((V)(30D)))))) {
SetC(q_2212, "on", ((V)(2D)), ref _ic2216[530]);
InvokeC(GetC(q_2212, "e", ref _ic2216[531]), "setAttribute", ref _mc2219[245], ((V)("cy")), ((V)((-99D))));
} else {
InvokeC(GetC(q_2212, "e", ref _ic2216[533]), "setAttribute", ref _mc2219[246], ((V)("cx")), Call(r2_20, V.Undef, GetC(q_2212, "x", ref _ic2216[532])));
InvokeC(GetC(q_2212, "e", ref _ic2216[535]), "setAttribute", ref _mc2219[247], ((V)("cy")), Call(r2_20, V.Undef, GetC(q_2212, "y", ref _ic2216[534])));
InvokeC(GetC(q_2212, "e", ref _ic2216[538]), "setAttribute", ref _mc2219[248], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2212, "x", ref _ic2216[536])) * (1D - g_2218)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2212, "y", ref _ic2216[537])) * (1D - g_2218)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(g_2218)))).S(")").End())));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1947 = FnTup((V _self2220, int _argc2221, V yT_2227, V yB_2228, V wb_2229, V wt_2230, V[] _rest2222) => {
MC[] _mc2252 = _mc;
V P_2233 = default;
V C_2234 = default;
double hg_2235 = 0;
V hw_2236 = default;
V mid_2237 = default;
V N_2238 = default;
JsStrBuf d_2239 = null;
JsStrBuf f_2240 = null;
V w_2231 = default;
V att_2232 = default;
if (_self2220.IsNullish) _self2220 = GlobalV;
w_2231 = (_argc2221 > 4 ? _rest2222[0] : V.Undef);
att_2232 = (_argc2221 > 5 ? _rest2222[1] : V.Undef);
P_2233 = Arr();
C_2234 = Arr();
hg_2235 = Max(1D, (ToNum(yB_2228) - ToNum(yT_2227)));
hw_2236 = Fn((V _arrowThis2248, int _argc2241, V s_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
return Add(Add(wb_2229, ((V)(((ToNum(wt_2230) - ToNum(wb_2229)) * Pow(ToNum(s_2247), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2247) * 8D) + (ToNum(w_2231) * 13D)))))));
}, 1, "", true);
{
double i_2249 = 0;
i_2249 = 0D;
while (true) {
if (!((i_2249 <= 12D))) break;
double a_2251 = 0;
a_2251 = ((i_2249 / 12D) * System.Math.PI);
PushC(P_2233, ref _mc2252[250], Arr(((V)((PX_1828 + (FdLibm.Cos(a_2251) * ToNum(wb_2229))))), Add(yB_2228, ((V)((FdLibm.Sin(a_2251) * (Truthy(att_2232) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2249 * 1.7) + (ToNum(w_2231) * 6D)))))))))))));
i_2249++;
}
}
{
double i_2253 = 0;
i_2253 = 1D;
while (true) {
if (!((i_2253 <= 8D))) break;
PushC(P_2233, ref _mc2252[251], Arr(((V)((PX_1828 - ToNum(Call(hw_2236, V.Undef, ((V)((i_2253 / 8D)))))))), ((V)((ToNum(yB_2228) - ((hg_2235 * i_2253) / 8D))))));
i_2253++;
}
}
{
double i_2255 = 0;
i_2255 = 0D;
while (true) {
if (!((i_2255 <= 30D))) break;
double u_2257 = 0;
double lump_2258 = 0;
double pt_2259 = 0;
V p_2260 = default;
u_2257 = (i_2255 / 30D);
lump_2258 = System.Math.Abs(FdLibm.Sin((((u_2257 * System.Math.PI) * 4.5) + (ToNum(w_2231) * 2.2))));
pt_2259 = Pow((1D - lump_2258), 10D);
p_2260 = Arr(((V)((PX_1828 + ((((u_2257 * 2D) - 1D) * ToNum(Call(hw_2236, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2227) - (12D * FdLibm.Sin((u_2257 * System.Math.PI)))) - (20D * lump_2258)) - (26D * pt_2259)))));
PushC(P_2233, ref _mc2252[252], p_2260);
PushC(C_2234, ref _mc2252[253], p_2260);
i_2255++;
}
}
{
double i_2261 = 0;
i_2261 = 8D;
while (true) {
if (!((i_2261 >= 1D))) break;
PushC(P_2233, ref _mc2252[254], Arr(Add(((V)(PX_1828)), Call(hw_2236, V.Undef, ((V)((i_2261 / 8D))))), ((V)((ToNum(yB_2228) - ((hg_2235 * i_2261) / 8D))))));
i_2261--;
}
}
mid_2237 = Fn((V _arrowThis2271, int _argc2263, V p_2269, V q_2270, V _a2267, V _a2268, V[] _rest2264) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2269, 0), GetI(q_2270, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2269, 1), GetI(q_2270, 1))) / 2D))))).End()));
}, 2, "", true);
N_2238 = GetLen(P_2233);
d_2239 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2237, V.Undef, GetI(P_2233, 0), GetI(P_2233, 1))).End());
{
double i_2272 = 0;
i_2272 = 1D;
while (true) {
if (!(Le(((V)(i_2272)), N_2238))) break;
V p_2274 = default;
p_2274 = GetIdx(P_2233, (i_2272 % ToNum(N_2238)));
d_2239.S("Q").V(Call(r2_20, V.Undef, GetI(p_2274, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2274, 1))).S(" ").V(Call(mid_2237, V.Undef, p_2274, GetIdx(P_2233, ((i_2272 + 1D) % ToNum(N_2238)))));
i_2272++;
}
}
f_2240 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2234, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2234, 0), 1))).End());
{
double i_2275 = 0;
i_2275 = 1D;
while (true) {
if (!((i_2275 < (ToNum(GetLen(C_2234)) - 1D)))) break;
f_2240.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2234, i_2275), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2234, i_2275), 1))).S(" ").V(Call(mid_2237, V.Undef, GetIdx(C_2234, i_2275), GetIdx(C_2234, (i_2275 + 1D))));
i_2275++;
}
}
return new Tup(((V)(string.Concat(d_2239.Str, "Z"))), ((V)(f_2240.Str)));
return default;
}, 6, "plumeP", false);
fallP_1948 = Fn((V _self2277, int _argc2278, V xL_2284, V xR_2285, V yT_2286, V yB_2287, V[] _rest2279) => {
MC[] _mc2313 = _mc;
IC[] _ic2306 = _ic;
double wd_2289 = 0;
double N_2290 = 0;
V bt_2291 = default;
V tp_2292 = default;
V pl_2293 = default;
V on_2294 = default;
V bo_2295 = default;
V w_2288 = default;
if (_self2277.IsNullish) _self2277 = GlobalV;
w_2288 = (_argc2278 > 4 ? _rest2279[0] : V.Undef);
wd_2289 = (ToNum(xR_2285) - ToNum(xL_2284));
N_2290 = Round((wd_2289 / 3.5));
bt_2291 = Arr();
tp_2292 = Arr();
{
double i_2296 = 0;
i_2296 = 0D;
while (true) {
if (!((i_2296 <= N_2290))) break;
double u_2298 = 0;
V x_2299 = default;
double b_2300 = 0;
double f_2301 = 0;
double hu_2302 = 0;
u_2298 = (i_2296 / N_2290);
x_2299 = Add(xL_2284, ((V)((wd_2289 * u_2298))));
b_2300 = 0D;
f_2301 = 0D;
hu_2302 = 0D;
{
foreach (V _k2303 in new JsIter(blg_1935)) {
V q_2304 = default;
q_2304 = _k2303;
double d_2305 = 0;
d_2305 = ((u_2298 - ToNum(GetC(q_2304, "u", ref _ic2306[539]))) / ToNum(GetC(q_2304, "r", ref _ic2306[540])));
if (((d_2305 * d_2305) < 1D)) {
b_2300 = Max(b_2300, (ToNum(GetC(q_2304, "A", ref _ic2306[541])) * System.Math.Sqrt((1D - (d_2305 * d_2305)))));
}
}
}
{
foreach (V _k2307 in new JsIter(fng_1936)) {
V q_2308 = default;
q_2308 = _k2307;
double d_2309 = 0;
d_2309 = (((u_2298 - ToNum(GetC(q_2308, "u", ref _ic2306[542]))) * wd_2289) / ToNum(GetC(q_2308, "w", ref _ic2306[543])));
if (((d_2309 * d_2309) < 1D)) {
f_2301 = Max(f_2301, ((ToNum(GetC(q_2308, "L", ref _ic2306[544])) - ToNum(GetC(q_2308, "w", ref _ic2306[545]))) + (ToNum(GetC(q_2308, "w", ref _ic2306[546])) * System.Math.Sqrt((1D - (d_2309 * d_2309))))));
}
}
}
{
foreach (V _k2310 in new JsIter(hmp_1937)) {
V q_2311 = default;
q_2311 = _k2310;
double d_2312 = 0;
d_2312 = ((u_2298 - ToNum(GetC(q_2311, "u", ref _ic2306[547]))) / ToNum(GetC(q_2311, "r", ref _ic2306[548])));
if (((d_2312 * d_2312) < 1D)) {
hu_2302 = Max(hu_2302, (ToNum(GetC(q_2311, "A", ref _ic2306[549])) * System.Math.Sqrt((1D - (d_2312 * d_2312)))));
}
}
}
PushC(bt_2291, ref _mc2313[255], Arr(x_2299, Add(Add(yB_2287, ((V)(Max(b_2300, f_2301)))), ((V)((3D * FdLibm.Sin(((u_2298 * 23D) + (ToNum(w_2288) * 9D)))))))));
PushC(tp_2292, ref _mc2313[256], Arr(x_2299, ((V)(((ToNum(yT_2286) - hu_2302) + (3D * FdLibm.Sin(((u_2298 * 17D) - (ToNum(w_2288) * 6D)))))))));
i_2296++;
}
}
pl_2293 = Fn((V _arrowThis2322, int _argc2314, V a_2320, V dy_2321, V _a2318, V _a2319, V[] _rest2315) => {
MC[] _mc2332 = _mc;
return InvokeC(InvokeC(a_2320, "map", ref _mc2332[257], Fn((V _arrowThis2331, int _argc2323, V p_2329, V i_2330, V _a2327, V _a2328, V[] _rest2324) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_2330) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_2329, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2329, 1), dy_2321))).End()));
}, 2, "", true)), "join", ref _mc2332[258], ((V)("")));
}, 2, "", true);
on_2294 = (GtN(yT_2286, (-60D)) ? V.True : V.False);
bo_2295 = (Lt(yB_2287, Add(H_740, ((V)(120D)))) ? V.True : V.False);
return Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().V(Add(Call(pl_2293, V.Undef, bt_2291, ((V)(0D))), InvokeC(Call(pl_2293, V.Undef, InvokeC(InvokeC(tp_2292, "slice", ref _mc2313[259]), "reverse", ref _mc2313[260]), ((V)(0D))), "replace", ref _mc2313[261], ((V)("M")), ((V)("L"))))).S("Z").End())), (Truthy(bo_2295) ? Call(pl_2293, V.Undef, bt_2291, ((V)(0D))) : ((V)(""))), (Truthy(on_2294) ? Call(pl_2293, V.Undef, tp_2292, ((V)(0D))) : ((V)(""))), (Truthy(bo_2295) ? Call(pl_2293, V.Undef, bt_2291, ((V)((-9D)))) : ((V)(""))), (Truthy(on_2294) ? Call(pl_2293, V.Undef, tp_2292, ((V)(9D))) : ((V)(""))));
return default;
}, 5, "fallP", false);
preScene_1954 = Fn((V _self2333, int _argc2334, V LV_2340, V _a2337, V _a2338, V _a2339, V[] _rest2335) => {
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
G_2341 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
BG_2342 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_764, "insertBefore", ref _mc2361[262], BG_2342, GetC(scF_764, "firstChild", ref _ic2360[550]));
shad_2343 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[54], _ln[54], ((V)(LX_1835)), ((V)((WY_1834 - 7D))), ((V)(2D)), ((V)(1D)), ((V)("#0b3a78")), ((V)(0D))), scB_756);
fl_2344 = InvokeC(friends_824, "find", ref _mc2361[263], Fn((V _arrowThis2369, int _argc2362, V f_2368, V _a2365, V _a2366, V _a2367, V[] _rest2363) => {
IC[] _ic2370 = _ic;
return ((!(Truthy(GetC(f_2368, "in", ref _ic2370[551]))) && LtN(GetC(f_2368, "side", ref _ic2370[552]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2345 = InvokeC(friends_824, "find", ref _mc2361[264], Fn((V _arrowThis2378, int _argc2371, V f_2377, V _a2374, V _a2375, V _a2376, V[] _rest2372) => {
IC[] _ic2379 = _ic;
return ((!(Truthy(GetC(f_2377, "in", ref _ic2379[553]))) && GtN(GetC(f_2377, "side", ref _ic2379[554]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2346 = InvokeC(friends_824, "filter", ref _mc2361[265], Fn((V _arrowThis2387, int _argc2380, V f_2386, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
IC[] _ic2388 = _ic;
return GetC(f_2386, "in", ref _ic2388[555]);
}, 1, "", true));
bEl_2347 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2342);
SetC(bEl_2347, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2360[556]);
bR_2348 = InvokeC(bEl_2347, "querySelector", ref _mc2361[266], ((V)(".ygsBr")));
hand_2349 = FnTup((V _arrowThis2396, int _argc2389, V f_2395, V _a2392, V _a2393, V _a2394, V[] _rest2390) => {
IC[] _ic2397 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2395, "x", ref _ic2397[557]), (GetC(f_2395, "rdx", ref _ic2397[558]) is var _t2398 && Truthy(_t2398) ? _t2398 : ((V)(0D))))) - (4D * ToNum(GetC(f_2395, "side", ref _ic2397[559])))))), ((V)((ToNum(GetC(f_2395, "y", ref _ic2397[560])) - 116D))));
}, 1, "", true);
ball_2350 = Lit(ref _sh[55], _ln[55], ((V)("held")), fl_2344, ((V)(0D)), fl_2344, fr2_2345, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2351 = 0D;
s1_2352 = 0D;
committed_2353 = (false ? V.True : V.False);
mk_2354 = Fn((V _arrowThis2407, int _argc2399, V txt_2405, V col_2406, V _a2403, V _a2404, V[] _rest2400) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2406).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2405).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_824, "forEach", ref _mc2361[267], Fn((V _arrowThis2415, int _argc2408, V fr_2414, V _a2411, V _a2412, V _a2413, V[] _rest2409) => {
IC[] _ic2416 = _ic;
SetC(fr_2414, "rdx", ((V)(0D)), ref _ic2416[561]);
SetC(fr_2414, "yw", ((V)((Truthy(GetC(fr_2414, "in", ref _ic2416[563])) ? 0D : (LtN(GetC(fr_2414, "side", ref _ic2416[562]), 0D) ? 22D : (-22D))))), ref _ic2416[564]);
SetC(fr_2414, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)(0D))), G_2341), ref _ic2416[565]);
SetC(GetC(fr_2414, "mk", ref _ic2416[566]), "innerHTML", (SEqN(LV_2340, 2D) ? Call(mk_2354, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2340, 1D) ? Call(mk_2354, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2416[567]);
SetC(fr_2414, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[57], _ln[57], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2341), ref _ic2416[568]);
return default;
}, 1, "", true));
notes_2355 = Arr();
{
double j_2417 = 0;
j_2417 = 0D;
while (true) {
if (!((j_2417 < 4D))) break;
V e_2419 = default;
e_2419 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[58], _ln[58], ((V)(0D))), G_2341);
SetC(e_2419, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2360[569]);
PushC(notes_2355, ref _mc2361[268], Lit(ref _sh[59], _ln[59], e_2419, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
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
ts_2438 = ((ToNum(t_2435) - ToNum(T0p_1860)) / 1000D);
tn_2439 = ((ToNum(t_2435) - ToNum(noticeAt_1861)) / 1000D);
if (SEqS(GetC(ball_2350, "st", ref _ic2441[570]), "held")) {
Tup h_2442 = default;
h_2442 = CallT(hand_2349, V.Undef, GetC(ball_2350, "by", ref _ic2441[571]));
SetC(ball_2350, "x", h_2442.Get(0), ref _ic2441[572]);
SetC(ball_2350, "y", Add(h_2442.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2438 * 8D)))))), ref _ic2441[573]);
if ((((ts_2438 >= (0.2 + (tossN_2351 * 0.95))) && Lt(t_2435, noticeAt_1861)) && !(Truthy(hit_2437)))) {
SetC(ball_2350, "st", ((V)("fly")), ref _ic2441[574]);
SetC(ball_2350, "t0", t_2435, ref _ic2441[575]);
SetC(ball_2350, "from", GetC(ball_2350, "by", ref _ic2441[576]), ref _ic2441[577]);
SetC(ball_2350, "to", (SEq(GetC(ball_2350, "by", ref _ic2441[578]), fl_2344) ? fr2_2345 : fl_2344), ref _ic2441[579]);
tossN_2351++;
InvokeC(SFX_21, "tap", ref _mc2443[269]);
}
if (Truthy((hit_2437 is var _t2444 && Truthy(_t2444) ? _t2444 : ((GtN(LV_2340, 0D) && (tn_2439 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2350, "st", ((V)("fall")), ref _ic2441[580]);
SetC(ball_2350, "vx", ((V)(((-ToNum(GetC(GetC(ball_2350, "by", ref _ic2441[581]), "side", ref _ic2441[582]))) * 70D))), ref _ic2441[583]);
SetC(ball_2350, "vy", ((V)((-120D))), ref _ic2441[584]);
SetC(ball_2350, "gy", Add(GetC(GetC(ball_2350, "by", ref _ic2441[585]), "y", ref _ic2441[586]), ((V)(6D))), ref _ic2441[587]);
}
} else {
if (SEqS(GetC(ball_2350, "st", ref _ic2441[588]), "fly")) {
double a_2445 = 0;
Tup A_2446 = default;
Tup B_2447 = default;
a_2445 = ((ToNum(t_2435) - ToNum(GetC(ball_2350, "t0", ref _ic2441[589]))) / 800D);
A_2446 = CallT(hand_2349, V.Undef, GetC(ball_2350, "from", ref _ic2441[590]));
B_2447 = CallT(hand_2349, V.Undef, GetC(ball_2350, "to", ref _ic2441[591]));
if ((a_2445 < 1D)) {
SetC(ball_2350, "x", Call(lerp_19, V.Undef, A_2446.Get(0), B_2447.Get(0), ((V)(a_2445))), ref _ic2441[592]);
SetC(ball_2350, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2446.Get(1), B_2447.Get(1), ((V)(a_2445)))) - ((500D * a_2445) * (1D - a_2445))))), ref _ic2441[593]);
} else {
if ((Lt(t_2435, Add(noticeAt_1861, ((V)(150D)))) || SEqN(LV_2340, 0D))) {
SetC(ball_2350, "st", ((V)("held")), ref _ic2441[594]);
SetC(ball_2350, "by", GetC(ball_2350, "to", ref _ic2441[595]), ref _ic2441[596]);
InvokeC(SFX_21, "tap", ref _mc2443[270]);
} else {
SetC(ball_2350, "st", ((V)("fall")), ref _ic2441[597]);
SetC(ball_2350, "x", B_2447.Get(0), ref _ic2441[598]);
SetC(ball_2350, "y", B_2447.Get(1), ref _ic2441[599]);
SetC(ball_2350, "vx", ((V)((((ToNum(B_2447.Get(0)) - ToNum(A_2446.Get(0))) / 0.8) * 0.45))), ref _ic2441[600]);
SetC(ball_2350, "vy", ((V)(620D)), ref _ic2441[601]);
SetC(ball_2350, "gy", Add(GetC(GetC(ball_2350, "to", ref _ic2441[602]), "y", ref _ic2441[603]), ((V)(6D))), ref _ic2441[604]);
}
}
} else {
if (SEqS(GetC(ball_2350, "st", ref _ic2441[605]), "fall")) {
OpSetC(ball_2350, "vy", 0, ((V)((900D * ToNum(dt_2436)))), ref _ic2441[606]);
OpSetC(ball_2350, "x", 0, ((V)((ToNum(GetC(ball_2350, "vx", ref _ic2441[607])) * ToNum(dt_2436)))), ref _ic2441[608]);
OpSetC(ball_2350, "y", 0, ((V)((ToNum(GetC(ball_2350, "vy", ref _ic2441[609])) * ToNum(dt_2436)))), ref _ic2441[610]);
if (Gt(GetC(ball_2350, "y", ref _ic2441[611]), GetC(ball_2350, "gy", ref _ic2441[612]))) {
SetC(ball_2350, "y", GetC(ball_2350, "gy", ref _ic2441[613]), ref _ic2441[614]);
if (GtN(GetC(ball_2350, "vy", ref _ic2441[615]), 140D)) {
OpSetC(ball_2350, "vy", 2, ((V)((-0.42))), ref _ic2441[616]);
OpSetC(ball_2350, "vx", 2, ((V)(0.7)), ref _ic2441[617]);
InvokeC(SFX_21, "tap", ref _mc2443[271]);
} else {
SetC(ball_2350, "vy", ((V)(0D)), ref _ic2441[618]);
OpSetC(ball_2350, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2436)) * 3D)))), ref _ic2441[619]);
}
}
}
}
}
InvokeC(bEl_2347, "setAttribute", ref _mc2443[272], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2350, "x", ref _ic2441[620]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2350, "y", ref _ic2441[621]))).S(")").End())));
InvokeC(bR_2348, "setAttribute", ref _mc2443[273], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2350, "st", ref _ic2441[623]), "held") ? 0D : ((ts_2438 * 400D) + (ToNum(GetC(ball_2350, "x", ref _ic2441[622])) * 0.8))))))).S(")").End())));
noteT_2357 = (noteT_2357 - ToNum(dt_2436));
if (((!(Truthy(hit_2437)) && ((tn_2439 < 0D) || SEqN(LV_2340, 0D))) && (noteT_2357 <= 0D))) {
V f_2448 = default;
V n_2449 = default;
noteT_2357 = 0.42;
f_2448 = GetIdx(friends_824, (noteN_2356 % ToNum(GetLen(friends_824))));
n_2449 = GetIdx(notes_2355, (noteN_2356 % 4D));
noteN_2356++;
Object_assign(n_2449, Lit(ref _sh[60], _ln[60], ((V)(ts_2438)), Add(Add(GetC(f_2448, "x", ref _ic2441[624]), (GetC(f_2448, "rdx", ref _ic2441[625]) is var _t2450 && Truthy(_t2450) ? _t2450 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2441[626]), "random", ref _mc2443[274])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2448, "y", ref _ic2441[627])) - (Truthy(GetC(f_2448, "in", ref _ic2441[628])) ? 100D : 140D))))));
}
InvokeC(notes_2355, "forEach", ref _mc2443[278], Fn((V _arrowThis2458, int _argc2451, V n_2457, V _a2454, V _a2455, V _a2456, V[] _rest2452) => {
MC[] _mc2462 = _mc;
IC[] _ic2460 = _ic;
double a_2459 = 0;
a_2459 = ((ts_2438 - ToNum(GetC(n_2457, "t0", ref _ic2460[629]))) / 1D);
if (Truthy(((((a_2459 < 0D) || (a_2459 > 1D)) ? V.True : V.False) is var _t2461 && Truthy(_t2461) ? _t2461 : hit_2437))) {
InvokeC(GetC(n_2457, "e", ref _ic2460[630]), "setAttribute", ref _mc2462[275], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2457, "e", ref _ic2460[631]), "setAttribute", ref _mc2462[276], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2459 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2457, "e", ref _ic2460[634]), "setAttribute", ref _mc2462[277], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2457, "x", ref _ic2460[632]), ((V)((8D * FdLibm.Sin((a_2459 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2457, "y", ref _ic2460[633])) - (40D * a_2459)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2358 = (splT_2358 - ToNum(dt_2436));
if ((!(Truthy(hit_2437)) && (splT_2358 <= 0D))) {
splT_2358 = (((tn_2439 > 0D) && SEqN(LV_2340, 2D)) ? 0.12 : 0.28);
Invoke(ctx_736, "burst", Add(GetC(GetIdx(pins_2346, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2441[635]), "random", ref _mc2443[279])) * ToNum(GetLen(pins_2346))))), "x", ref _ic2441[636]), ((V)((LtN(InvokeC(GV("Math", ref _ic2441[637]), "random", ref _mc2443[280]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1834 - 2D))), ((V)("drop")), ((V)((((tn_2439 > 0D) && SEqN(LV_2340, 2D)) ? 3D : 2D))), Lit(ref _sh[61], _ln[61], ((V)((((tn_2439 > 0D) && SEqN(LV_2340, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2352)) && Ge(t_2435, noticeAt_1861))) {
double d_2463 = 0;
s1_2352 = 1D;
d_2463 = ((ToNum(hitAt_1863) - ToNum(noticeAt_1861)) / 1000D);
if (SEqN(LV_2340, 0D)) {
Call(beep_844, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2463)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_844, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2340, 1D)) {
Call(beep_844, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2463)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_844, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_844, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_844, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2463)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2443[281], Fn((V _arrowThis2471, int _argc2464, V j_2470, V _a2467, V _a2468, V _a2469, V[] _rest2465) => {
Call(beep_844, V.Undef, ((V)((520D + (ToNum(j_2470) * 60D)))), ((V)((1150D + (ToNum(j_2470) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2470) * 0.11)))));
Call(beep_844, V.Undef, ((V)((560D + (ToNum(j_2470) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2470) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2440 = (Truthy(hit_2437) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2435) - ToNum(noticeAt_1861)) / (ToNum(hitAt_1863) - ToNum(noticeAt_1861))))), ((V)(0D)), ((V)(1D)))), 1.6));
InvokeC(shad_2343, "setAttribute", ref _mc2443[282], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + (46D * fs_2440))))));
InvokeC(shad_2343, "setAttribute", ref _mc2443[283], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + (9D * fs_2440))))));
InvokeC(shad_2343, "setAttribute", ref _mc2443[284], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2440)))));
InvokeC(friends_824, "forEach", ref _mc2443[291], Fn((V _arrowThis2480, int _argc2472, V fr_2478, V i_2479, V _a2476, V _a2477, V[] _rest2473) => {
MC[] _mc2495 = _mc;
IC[] _ic2484 = _ic;
V show_2481 = default;
V x_2482 = default;
double top_2483 = 0;
show_2481 = (((!(Truthy(hit_2437)) && (tn_2439 > 0.08)) && GtN(LV_2340, 0D)) ? V.True : V.False);
x_2482 = Add(Add(GetC(fr_2478, "x", ref _ic2484[638]), (GetC(fr_2478, "rdx", ref _ic2484[639]) is var _t2485 && Truthy(_t2485) ? _t2485 : ((V)(0D)))), (GetC(fr_2478, "rx", ref _ic2484[640]) is var _t2486 && Truthy(_t2486) ? _t2486 : ((V)(0D))));
top_2483 = (ToNum(GetC(fr_2478, "y", ref _ic2484[641])) - (Truthy(GetC(fr_2478, "in", ref _ic2484[642])) ? 112D : 150D));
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
InvokeC(GetC(fr_2478, "mk", ref _ic2484[643]), "setAttribute", ref _mc2495[285], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2478, "mk", ref _ic2484[644]), "setAttribute", ref _mc2495[286], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2482, ((V)(jx_2489))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2483 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2438 * 6D))), i_2479)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2488)))).S(")").End())));
P_2490 = (SEqN(LV_2340, 2D) ? 0.42 : 0.9);
ph_2491 = (((ts_2438 + (ToNum(i_2479) * 0.31)) % P_2490) / P_2490);
sx_2492 = ((Truthy(GetC(fr_2478, "in", ref _ic2484[645])) ? 26D : 34D) * (NumTruthy((ToNum(i_2479) % 2D)) ? 1D : (-1D)));
@out_2493 = (SEqN(LV_2340, 2D) ? (26D * ph_2491) : (4D * ph_2491));
InvokeC(GetC(fr_2478, "sw", ref _ic2484[646]), "setAttribute", ref _mc2495[287], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2491 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2478, "sw", ref _ic2484[647]), "setAttribute", ref _mc2495[288], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2482, ((V)(sx_2492))), ((V)((Sign(sx_2492) * @out_2493)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2483 + 48D) + (SEqN(LV_2340, 2D) ? (((-10D) * FdLibm.Sin((ph_2491 * System.Math.PI))) + (18D * ph_2491)) : (16D * ph_2491))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2340, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2478, "mk", ref _ic2484[648]), "setAttribute", ref _mc2495[289], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2478, "sw", ref _ic2484[649]), "setAttribute", ref _mc2495[290], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2496, int _argc2497, V _a2499, V _a2500, V _a2501, V _a2502, V[] _rest2498) => {
MC[] _mc2514 = _mc;
if (_self2496.IsNullish) _self2496 = GlobalV;
committed_2353 = (true ? V.True : V.False);
InvokeC(friends_824, "forEach", ref _mc2514[293], Fn((V _arrowThis2510, int _argc2503, V fr_2509, V _a2506, V _a2507, V _a2508, V[] _rest2504) => {
MC[] _mc2513 = _mc;
IC[] _ic2511 = _ic;
if (!(Truthy(GetC(fr_2509, "in", ref _ic2511[650])))) {
OpSetC(fr_2509, "x", 0, (GetC(fr_2509, "rdx", ref _ic2511[651]) is var _t2512 && Truthy(_t2512) ? _t2512 : ((V)(0D))), ref _ic2511[652]);
}
SetC(fr_2509, "rdx", ((V)(0D)), ref _ic2511[653]);
InvokeC(GetC(fr_2509, "c", ref _ic2511[656]), "yaw", ref _mc2513[292], ((V)((Truthy(GetC(fr_2509, "in", ref _ic2511[655])) ? 0D : (LtN(GetC(fr_2509, "side", ref _ic2511[654]), 0D) ? 22D : (-22D))))));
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
w_2526 = (LtN(k_1824, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2524) - (ToNum(hitAt_1863) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2524) - ToNum(hitAt_1863)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2526, 1D)) {
return V.Null;
}
ts_2527 = ((ToNum(t_2524) - ToNum(T0p_1860)) / 1000D);
ph_2528 = (ToNum(i_2523) * 1.7);
sd_2529 = GetC(fr_2522, "side", ref _ic2546[657]);
tn_2530 = ((ToNum(t_2524) - ToNum(noticeAt_1861)) / 1000D);
nw_2531 = Call(cl_18, V.Undef, ((V)((tn_2530 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2532 = (Ge(t_2524, fallAt_1862) ? V.True : V.False);
meYn_2533 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1834 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2524) - ToNum(fallAt_1862)) / (ToNum(hitAt_1863) - ToNum(fallAt_1862))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2534 = Call(cl_18, V.Undef, ((V)(((ToNum(Call(meXA_1865, V.Undef, t_2524)) - ToNum(GetC(fr_2522, "x", ref _ic2546[658]))) / 260D))), ((V)((-1D))), ((V)((Truthy((BIG_1858 is var _t2547 && !Truthy(_t2547) ? _t2547 : (!(Truthy(falling_2532)) ? V.True : V.False))) ? (-0.5) : 1D))));
lookY_2535 = (Truthy(falling_2532) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2533) - (ToNum(GetC(fr_2522, "y", ref _ic2546[659])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
up_2536 = (Truthy(BIG_1858) ? Call(UPL_1866, V.Undef, lookX_2534, lookY_2535) : V.Null);
bl_2537 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2350, "x", ref _ic2546[660])) - ToNum(GetC(fr_2522, "x", ref _ic2546[661]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2350, "y", ref _ic2546[662])) - (ToNum(GetC(fr_2522, "y", ref _ic2546[663])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2538 = ((SEqS(GetC(ball_2350, "st", ref _ic2546[664]), "held") && SEq(GetC(ball_2350, "by", ref _ic2546[665]), fr_2522)) ? V.True : V.False);
catching_2539 = (((SEqS(GetC(ball_2350, "st", ref _ic2546[666]), "fly") && SEq(GetC(ball_2350, "to", ref _ic2546[667]), fr_2522)) && ((ToNum(t_2524) - ToNum(GetC(ball_2350, "t0", ref _ic2546[668]))) > 480D)) ? V.True : V.False);
Ep_2540 = V.Undef;
Er_2541 = V.Undef;
dx_2542 = 0D;
dy_2543 = 0D;
rot_2544 = 0D;
if (Truthy(GetC(fr_2522, "in", ref _ic2546[669]))) {
Ep_2540 = Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2527 * 9D) + ph_2528)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2527 * 9D) + ph_2528)))))), ((V)((5D * FdLibm.Sin(((ts_2527 * 5D) + ph_2528))))), ((V)((0.05 * FdLibm.Sin((ts_2527 * 9D))))), bl_2537.Get(0), bl_2537.Get(1));
} else {
V up_2548 = default;
double hp_2549 = 0;
up_2548 = (holds_2538 is var _t2550 && Truthy(_t2550) ? _t2550 : catching_2539);
hp_2549 = System.Math.Abs(FdLibm.Sin(((ts_2527 * 6D) + ph_2528)));
Ep_2540 = Lit(ref _sh[63], _ln[63], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2549))), ((V)(((-0.04) * hp_2549))), ((V)((Truthy(up_2548) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2527 * 5D) + ph_2528))))))), ((V)((Truthy(up_2548) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2527 * 5D) + ph_2528))))))), bl_2537.Get(0), bl_2537.Get(1));
}
if (SEqN(LV_2340, 0D)) {
Er_2541 = Lit(ref _sh[64], _ln[64], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2534, lookY_2535, ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[670])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[671])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2527 * 7D) + ph_2528))))))), ((V)((Truthy(holds_2538) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2527 * 13D) + ph_2528))))))), ((V)((Truthy(holds_2538) ? 172D : (Truthy(GetC(fr_2522, "in", ref _ic2546[672])) ? (165D - (22D * FdLibm.Sin(((ts_2527 * 13D) + ph_2528)))) : 118D)))));
} else {
if (SEqN(LV_2340, 1D)) {
double tr_2551 = 0;
tr_2551 = FdLibm.Sin(((ts_2527 * 46D) + ph_2528));
Er_2541 = Lit(ref _sh[65], _ln[65], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2534, lookY_2535, ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[673])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2551))), ((V)(((Truthy(GetC(fr_2522, "in", ref _ic2546[674])) ? 0D : (7D * ToNum(sd_2529))) + (1.5 * tr_2551)))));
if (Truthy(up_2536)) {
Object_assign(Er_2541, up_2536);
OpSetC(Er_2541, "htilt", 0, ((V)((3.5 * tr_2551))), ref _ic2546[675]);
}
if (!(Truthy(GetC(fr_2522, "in", ref _ic2546[676])))) {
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
Er_2541 = Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2534, ((V)((0.3 * FdLibm.Sin(((ts_2527 * 7D) + ph_2528)))))), lookY_2535, ((V)((Truthy(GetC(fr_2522, "in", ref _ic2546[677])) ? 1D : 0D))), ((V)((165D + (50D * fa_2552)))), ((V)((165D - (50D * fa_2552)))), ((V)(((Truthy(GetC(fr_2522, "in", ref _ic2546[678])) ? 14D : 24D) * jp_2553))), ((V)(((jp_2553 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2553))))), ((V)((9D * FdLibm.Sin(((ts_2527 * 17D) + ph_2528))))), ((V)((16D * fa_2552))), ((V)(((-16D) * fa_2552))));
if (Truthy(up_2536)) {
Object_assign(Er_2541, up_2536, Lit(ref _sh[67], _ln[67], Add(lookX_2534, ((V)((0.12 * FdLibm.Sin(((ts_2527 * 7D) + ph_2528)))))), Add(GetC(up_2536, "htilt", ref _ic2546[679]), ((V)((4D * FdLibm.Sin(((ts_2527 * 17D) + ph_2528))))))));
}
rot_2544 = ((6D * FdLibm.Sin(((ts_2527 * 12D) + ph_2528))) * ToNum(go_2554));
if (!(Truthy(GetC(fr_2522, "in", ref _ic2546[680])))) {
double yt_2555 = 0;
dx_2542 = (ToNum(sd_2529) * ((26D * H2494(ToNum(go_2554))) + ((22D * FdLibm.Sin(((ts_2527 * 6.5) + ph_2528))) * ToNum(go_2554))));
yt_2555 = (((tn_2530 > 0.1) && !(Truthy(committed_2353))) ? (((FdLibm.Cos(((ts_2527 * 6.5) + ph_2528)) * ToNum(sd_2529)) > 0D) ? 55D : (-55D)) : (LtN(sd_2529, 0D) ? 22D : (-22D)));
OpSetC(fr_2522, "yw", 0, ((V)(((yt_2555 - ToNum(GetC(fr_2522, "yw", ref _ic2546[681]))) * (1D - FdLibm.Exp(((-ToNum(dt_2525)) * 10D)))))), ref _ic2546[682]);
InvokeC(GetC(fr_2522, "c", ref _ic2546[684]), "yaw", ref _mc2556[294], GetC(fr_2522, "yw", ref _ic2546[683]));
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
SetC(fr_2522, "rdx", ((V)(dx_2542)), ref _ic2546[685]);
} else {
dx_2542 = 0D;
}
return Lit(ref _sh[68], _ln[68], E_2545, ((V)(dx_2542)), ((V)(dy_2543)), ((V)(rot_2544)), w_2526);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1955 = Fn((V _self2570, int _argc2571, V _a2573, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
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
g_2600 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[69], _ln[69], ((V)(0D))), FS_2581);
w_2601 = (26D + (14D * ToNum(GetLen(txt_2599))));
SetC(g_2600, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2601) / 2D)).S("\" y=\"-46\" width=\"").N(w_2601).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2599).S("</text>").End())), ref _ic2603[686]);
b_2602 = Lit(ref _sh[70], _ln[70], g_2600, x_2597, y_2598, tNow_823);
PushC(bubbles_2586, ref _mc2604[295], b_2602);
Call(beep_844, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2586)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2586)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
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
w_2614 = (((ToNum(t_2613) - ToNum(hitAt_1863)) / 1000D) - HSTOP_1875);
c_2615 = GetC(a_2612, "c", ref _ic2623[687]);
if ((w_2614 < U0_1912)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2612, "on", ref _ic2623[688])))) {
SetC(a_2612, "on", ((V)(1D)), ref _ic2623[689]);
InvokeC(FL_2580, "appendChild", ref _mc2624[296], GetC(c_2615, "host", ref _ic2623[690]));
InvokeC(c_2615, "hide", ref _mc2624[297], (false ? V.True : V.False));
InvokeC(c_2615, "yaw", ref _mc2624[298], ((V)(0D)));
InvokeC(c_2615, "depth", ref _mc2624[299], ((V)((LtN(GetC(a_2612, "sd", ref _ic2623[691]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1851, GetC(GetC(a_2612, "fr", ref _ic2623[692]), "ri", ref _ic2623[693])), "setAttribute", ref _mc2624[300], ((V)("opacity")), ((V)(0D)));
}
EN_2616 = (CD_1919 + 0.3);
kick_2617 = Lit(ref _sh[71], _ln[71], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2614 * 19D))), GetC(a_2612, "sd", ref _ic2623[694])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2614 * 19D))), GetC(a_2612, "sd", ref _ic2623[695])))))))));
x_2618 = V.Undef;
y_2619 = V.Undef;
s_2620 = V.Undef;
r_2621 = 0D;
E_2622 = V.Undef;
if ((w_2614 < F0_1913)) {
double p_2625 = 0;
double e_2626 = 0;
p_2625 = ((w_2614 - U0_1912) / (F0_1913 - U0_1912));
e_2626 = (1D - Pow((1D - p_2625), 1.6));
x_2618 = Add(GetC(a_2612, "x0", ref _ic2623[696]), ((V)(((ToNum(GetC(a_2612, "sd", ref _ic2623[697])) * 50D) * p_2625))));
y_2619 = Call(lerp_19, V.Undef, GetC(a_2612, "y0", ref _ic2623[698]), ((V)((-300D))), ((V)(e_2626)));
s_2620 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2625)));
r_2621 = ((ToNum(GetC(a_2612, "sd", ref _ic2623[699])) * 10D) * FdLibm.Sin((p_2625 * System.Math.PI)));
E_2622 = Object_assign(Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2614 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2614 * 16D))))))), kick_2617);
} else {
if ((w_2614 < F1_1914)) {
double p_2627 = 0;
p_2627 = ((w_2614 - F0_1913) / (F1_1914 - F0_1913));
x_2618 = Call(lerp_19, V.Undef, Add(GetC(a_2612, "x0", ref _ic2623[700]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[701])) * 50D)))), Add(GetC(a_2612, "xE", ref _ic2623[702]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[703])) * 10D)))), ((V)(p_2627)));
y_2619 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_740, ((V)(20D))), ((V)(Pow(p_2627, 1.25))));
s_2620 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2627, 1.4))));
r_2621 = (((-ToNum(GetC(a_2612, "sd", ref _ic2623[704]))) * 6D) * p_2627);
E_2622 = Object_assign(Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2617);
} else {
if ((w_2614 < CH_1918)) {
double d_2628 = 0;
double im_2629 = 0;
d_2628 = (w_2614 - F1_1914);
im_2629 = (FdLibm.Exp(((-d_2628) * 12D)) * FdLibm.Cos((d_2628 * 38D)));
x_2618 = Add(GetC(a_2612, "xE", ref _ic2623[705]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[706])) * 10D))));
y_2619 = Add(Add(H_740, ((V)(20D))), ((V)((10D * d_2628))));
s_2620 = ((V)((430D + (14D * im_2629))));
r_2621 = ((-ToNum(GetC(a_2612, "sd", ref _ic2623[707]))) * 6D);
E_2622 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)((0.26 + (0.12 * im_2629)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2614 < (CD_1919 + 0.1))) {
double p_2630 = 0;
p_2630 = ((w_2614 - CH_1918) / (CD_1919 - CH_1918));
x_2618 = Add(GetC(a_2612, "xE", ref _ic2623[708]), ((V)((ToNum(GetC(a_2612, "sd", ref _ic2623[709])) * 10D))));
y_2619 = Add(Add(H_740, ((V)(24D))), ((V)((ToNum(Add(H_740, ((V)(480D)))) * Pow(p_2630, 1.8)))));
s_2620 = ((V)(430D));
r_2621 = (ToNum(GetC(a_2612, "sd", ref _ic2623[710])) * ((-6D) + (14D * p_2630)));
E_2622 = Lit(ref _sh[75], _ln[75], ((V)(1D)), ((V)((0.24 - (0.1 * p_2630)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2630)))), ((V)((100D + (40D * p_2630)))));
} else {
if ((w_2614 < EN_2616)) {
InvokeC(c_2615, "hide", ref _mc2624[301], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2631 = 0;
V b_2632 = default;
V yE_2633 = default;
e_2631 = (w_2614 - EN_2616);
b_2632 = Call(cl_18, V.Undef, ((V)((e_2631 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2633 = Add(H_740, ((V)(46D)));
InvokeC(c_2615, "hide", ref _mc2624[302], (false ? V.True : V.False));
x_2618 = GetC(a_2612, "xE", ref _ic2623[711]);
s_2620 = ((V)(236D));
if (LtN(b_2632, 1D)) {
y_2619 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_740, ((V)(300D))), yE_2633, ((V)((1D - Pow((1D - ToNum(b_2632)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2632) * System.Math.PI))))));
E_2622 = Lit(ref _sh[76], _ln[76], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2632))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2634 = 0;
double hp_2635 = 0;
h_2634 = (e_2631 - 0.42);
hp_2635 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2634 * 7D))), GetC(a_2612, "sd", ref _ic2623[712])))));
y_2619 = ((V)((ToNum(yE_2633) - (16D * hp_2635))));
E_2622 = Lit(ref _sh[77], _ln[77], ((V)(Max(0D, (1D - (h_2634 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2635 < 0.2) ? 0.1 : ((-0.06) * hp_2635)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2634 * 12D))), GetC(a_2612, "sd", ref _ic2623[713])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2634 * 12D))), GetC(a_2612, "sd", ref _ic2623[714])))))))));
}
if ((!(Truthy(GetC(a_2612, "b", ref _ic2623[715]))) && Ge(((V)(e_2631)), GetC(a_2612, "sayAt", ref _ic2623[716])))) {
SetC(a_2612, "b", Call(bubble_2587, V.Undef, x_2618, ((V)(((ToNum(yE_2633) - (236D * 0.93)) - 8D))), GetC(a_2612, "say", ref _ic2623[717])), ref _ic2623[718]);
}
}
}
}
}
}
InvokeC(c_2615, "pose", ref _mc2624[303], E_2622);
InvokeC(c_2615, "rot", ref _mc2624[304], ((V)(r_2621)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2615, "set", ref _mc2624[305], x_2618, y_2619, s_2620);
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
n_2645 = ((ToNum(t_2644) - ToNum(noticeAt_1861)) / 1000D);
w_2646 = (((ToNum(t_2644) - ToNum(hitAt_1863)) / 1000D) - HSTOP_1875);
c_2647 = GetC(fr_2643, "c", ref _ic2662[719]);
sd_2648 = GetC(fr_2643, "side", ref _ic2662[720]);
i_2649 = InvokeC(friends_824, "indexOf", ref _mc2663[306], fr_2643);
if ((n_2645 < 0D)) {
return (false ? V.True : V.False);
}
SetC(fr_2643, "wetOn", ((V)(0D)), ref _ic2662[721]);
if ((!(Truthy(GetC(fr_2643, "yelp", ref _ic2662[722]))) && (n_2645 > 0.05))) {
SetC(fr_2643, "yelp", ((V)(1D)), ref _ic2662[723]);
Call(beep_844, V.Undef, ((V)((880D + (140D * ToNum(i_2649))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2649)))), ((V)("pop")));
}
if (SEq(GetC(fr_2643, "hx", ref _ic2662[724]), V.Undef)) {
SetC(fr_2643, "hx", Add(GetC(fr_2643, "x", ref _ic2662[725]), (GetC(fr_2643, "rdx", ref _ic2662[726]) is var _t2664 && Truthy(_t2664) ? _t2664 : ((V)(0D)))), ref _ic2662[727]);
}
X0_2650 = GetC(fr_2643, "hx", ref _ic2662[728]);
OUT_2651 = (LtN(sd_2648, 0D) ? ((V)((-90D))) : Add(W_739, ((V)(90D))));
R1_2652 = 0.5;
R2_2653 = 1.3;
B0_2654 = (CD_1919 + 0.15);
B1_2655 = (B0_2654 + 0.9);
Y0_2656 = (LtN(sd_2648, 0D) ? 22D : (-22D));
legs_2657 = Fn((V _arrowThis2673, int _argc2665, V q_2671, V f_2672, V _a2669, V _a2670, V[] _rest2666) => {
return Lit(ref _sh[78], _ln[78], ((V)((7D * FdLibm.Sin((ToNum(q_2671) * ToNum(f_2672)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2671) * ToNum(f_2672)))))));
}, 2, "", true);
x_2658 = X0_2650;
y_2659 = GetC(fr_2643, "y", ref _ic2662[729]);
E_2660 = V.Undef;
yaw_2661 = V.Undef;
if ((Ge(t_2644, hitAt_1863) && (w_2646 >= B0_2654))) {
InvokeC(c_2647, "hide", ref _mc2663[307], (false ? V.True : V.False));
if ((w_2646 < B1_2655)) {
double a_2674 = 0;
double q_2675 = 0;
a_2674 = ((w_2646 - B0_2654) / (B1_2655 - B0_2654));
q_2675 = (w_2646 - B0_2654);
x_2658 = Call(lerp_19, V.Undef, OUT_2651, X0_2650, ((V)((1D - Pow((1D - a_2674), 2D)))));
y_2659 = ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[730])) - (8D * System.Math.Abs(FdLibm.Sin((q_2675 * 14D)))))));
yaw_2661 = ((V)(((-ToNum(sd_2648)) * 60D)));
E_2660 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2648)) * 8D)))), Call(legs_2657, V.Undef, ((V)(q_2675)), ((V)(28D))));
} else {
double q_2676 = 0;
q_2676 = (w_2646 - B1_2655);
yaw_2661 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2648)) * 60D))), ((V)(Y0_2656)), Call(cl_18, V.Undef, ((V)((q_2676 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2660 = NewObj(0).V;
Call(laugh_1950, V.Undef, fr_2643, ((V)(q_2676)), E_2660, i_2649);
if (!(Truthy(GetC(fr_2643, "said", ref _ic2662[731])))) {
SetC(fr_2643, "said", ((V)(1D)), ref _ic2662[732]);
Call(bubble_2587, V.Undef, X0_2650, ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[733])) - 150D))), ((V)((Truthy(i_2649) ? "Yay!" : "Again!"))));
}
}
} else {
if ((n_2645 < R1_2652)) {
double a_2677 = 0;
V j_2678 = default;
a_2677 = (n_2645 / R1_2652);
j_2678 = Call(cl_18, V.Undef, ((V)((a_2677 / 0.6))), ((V)(0D)), ((V)(1D)));
y_2659 = ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[734])) - (34D * FdLibm.Sin((ToNum(j_2678) * System.Math.PI))))));
yaw_2661 = Call(lerp_19, V.Undef, ((V)(Y0_2656)), ((V)((ToNum(sd_2648) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2677 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))));
E_2660 = Object_assign(Lit(ref _sh[80], _ln[80], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(1D)), ((V)(175D)), ((V)(175D)), ((V)((LtN(j_2678, 0.12) ? 0.2 : (-0.15)))), ((V)(14D)), ((V)((-14D)))), Call(UPL_1866, V.Undef, ((V)((-0.9))), ((V)((-1D)))));
} else {
if ((n_2645 < R2_2653)) {
double a_2679 = 0;
double q_2680 = 0;
a_2679 = ((n_2645 - R1_2652) / (R2_2653 - R1_2652));
q_2680 = (n_2645 - R1_2652);
x_2658 = Call(lerp_19, V.Undef, X0_2650, OUT_2651, ((V)(((a_2679 * a_2679) * (1.4 - (0.4 * a_2679))))));
y_2659 = ((V)((ToNum(GetC(fr_2643, "y", ref _ic2662[735])) - (9D * System.Math.Abs(FdLibm.Sin((q_2680 * 16D)))))));
yaw_2661 = ((V)((ToNum(sd_2648) * 70D)));
E_2660 = Object_assign(Lit(ref _sh[81], _ln[81], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.6)), ((V)((165D + (25D * FdLibm.Sin((q_2680 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2680 * 32D)))))), ((V)((ToNum(sd_2648) * 12D))), ((V)(((-ToNum(sd_2648)) * 0.8))), ((V)((-0.5))), ((V)((-0.06)))), Call(legs_2657, V.Undef, ((V)(q_2680)), ((V)(32D))));
} else {
InvokeC(c_2647, "hide", ref _mc2663[308], (true ? V.True : V.False));
if (Truthy(GetC(c_2647, "I", ref _ic2662[736]))) {
SetC(GetC(c_2647, "I", ref _ic2662[737]), "sqHold", (true ? V.True : V.False), ref _ic2662[738]);
}
SetC(fr_2643, "rx", ((V)(((ToNum(OUT_2651) - ToNum(GetC(fr_2643, "x", ref _ic2662[739]))) - ToNum((GetC(fr_2643, "rdx", ref _ic2662[740]) is var _t2681 && Truthy(_t2681) ? _t2681 : ((V)(0D))))))), ref _ic2662[741]);
return (true ? V.True : V.False);
}
}
}
if (Truthy((GetC(c_2647, "I", ref _ic2662[742]) is var _t2682 && !Truthy(_t2682) ? _t2682 : GetC(GetC(c_2647, "I", ref _ic2662[743]), "sqHold", ref _ic2662[744])))) {
SetC(GetC(c_2647, "I", ref _ic2662[745]), "sqHold", (false ? V.True : V.False), ref _ic2662[746]);
}
InvokeC(c_2647, "yaw", ref _mc2663[309], yaw_2661);
InvokeC(c_2647, "pose", ref _mc2663[310], E_2660);
InvokeC(c_2647, "rot", ref _mc2663[311], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2647, "set", ref _mc2663[312], x_2658, y_2659, GetC(fr_2643, "size", ref _ic2662[747]));
SetC(fr_2643, "dx", ((V)((ToNum(x_2658) - ToNum(GetC(fr_2643, "x", ref _ic2662[748]))))), ref _ic2662[749]);
SetC(fr_2643, "rx", ((V)(((ToNum(x_2658) - ToNum(GetC(fr_2643, "x", ref _ic2662[750]))) - ToNum((GetC(fr_2643, "rdx", ref _ic2662[751]) is var _t2683 && Truthy(_t2683) ? _t2683 : ((V)(0D))))))), ref _ic2662[752]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2577 = GetC(GetC(ctx_736, "crl", ref _ic2684[753]), "parentNode", ref _ic2684[754]);
hudEl_2578 = InvokeC(stg_2577, "querySelector", ref _mc2685[313], ((V)(".yg-hud")));
LS_2579 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2580 = InvokeC(GV("document", ref _ic2684[755]), "createElement", ref _mc2685[314], ((V)("div")));
SetC(FL_2580, "className", ((V)("yg-layer yg-crl")), ref _ic2684[756]);
SetC(GetC(FL_2580, "style", ref _ic2684[757]), "cssText", LS_2579, ref _ic2684[758]);
InvokeC(stg_2577, "insertBefore", ref _mc2685[315], FL_2580, hudEl_2578);
FS_2581 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[82], _ln[82], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_739).S(" ").V(H_740).End())), ((V)("none")), LS_2579));
InvokeC(stg_2577, "insertBefore", ref _mc2685[316], FS_2581, hudEl_2578);
LAUNCH_2582 = ((vr_1856 >= 100D) ? V.True : V.False);
pinL_2583 = InvokeC(friends_824, "find", ref _mc2685[317], Fn((V _arrowThis2693, int _argc2686, V f_2692, V _a2689, V _a2690, V _a2691, V[] _rest2687) => {
IC[] _ic2694 = _ic;
return (GetC(f_2692, "in", ref _ic2694[759]) is var _t2695 && !Truthy(_t2695) ? _t2695 : (LtN(GetC(f_2692, "side", ref _ic2694[760]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2584 = InvokeC(friends_824, "find", ref _mc2685[318], Fn((V _arrowThis2703, int _argc2696, V f_2702, V _a2699, V _a2700, V _a2701, V[] _rest2697) => {
IC[] _ic2704 = _ic;
return (GetC(f_2702, "in", ref _ic2704[761]) is var _t2705 && !Truthy(_t2705) ? _t2705 : (GtN(GetC(f_2702, "side", ref _ic2704[762]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2585 = new Tup(Lit(ref _sh[83], _ln[83], GetC(pinL_2583, "c", ref _ic2684[763]), pinL_2583, GetC(pinL_2583, "x", ref _ic2684[764]), GetC(pinL_2583, "y", ref _ic2684[765]), ((V)((ToNum(W_739) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[84], _ln[84], GetC(pinR_2584, "c", ref _ic2684[766]), pinR_2584, GetC(pinR_2584, "x", ref _ic2684[767]), GetC(pinR_2584, "y", ref _ic2684[768]), ((V)((ToNum(W_739) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2586 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2714, int _argc2706, V fr_2712, V t_2713, V _a2710, V _a2711, V[] _rest2707) => {
IC[] _ic2715 = _ic;
return (LAUNCH_2582 is var _t2716 && !Truthy(_t2716) ? _t2716 : (SEq(fr_2712, pinL_2583) ? Call(fly_2588, V.Undef, A_2585.Get(0), t_2713) : (SEq(fr_2712, pinR_2584) ? Call(fly_2588, V.Undef, A_2585.Get(1), t_2713) : (!(Truthy(GetC(fr_2712, "in", ref _ic2715[769]))) ? Call(run_2589, V.Undef, fr_2712, t_2713) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2717, int _argc2718, V _a2720, V _a2721, V _a2722, V _a2723, V[] _rest2719) => {
IC[] _ic2724 = _ic;
if (_self2717.IsNullish) _self2717 = GlobalV;
if (Truthy(LAUNCH_2582)) {
SetC(pinL_2583, "knock", ((V)(0D)), ref _ic2724[770]);
SetC(pinR_2584, "knock", ((V)(0D)), ref _ic2724[771]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2734, int _argc2725, V x_2731, V y_2732, V txt_2733, V _a2730, V[] _rest2726) => {
return Call(bubble_2587, V.Undef, x_2731, y_2732, txt_2733);
}, 3, "say", true)).Put("frame", Fn((V _self2735, int _argc2736, V t_2742, V dt_2743, V _a2740, V _a2741, V[] _rest2737) => {
MC[] _mc2759 = _mc;
IC[] _ic2744 = _ic;
if (_self2735.IsNullish) _self2735 = GlobalV;
SetC(GetC(FL_2580, "style", ref _ic2744[777]), "transform", SetC(GetC(FS_2581, "style", ref _ic2744[775]), "transform", GetC(GetC(GetC(ctx_736, "crl", ref _ic2744[772]), "style", ref _ic2744[773]), "transform", ref _ic2744[774]), ref _ic2744[776]), ref _ic2744[778]);
InvokeC(bubbles_2586, "forEach", ref _mc2759[321], Fn((V _arrowThis2753, int _argc2745, V b_2751, V j_2752, V _a2749, V _a2750, V[] _rest2746) => {
MC[] _mc2758 = _mc;
IC[] _ic2757 = _ic;
double a_2754 = 0;
V p_2755 = default;
double sc_2756 = 0;
a_2754 = ((ToNum(t_2742) - ToNum(GetC(b_2751, "t0", ref _ic2757[779]))) / 1000D);
p_2755 = Call(cl_18, V.Undef, ((V)((a_2754 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2756 = (LtN(p_2755, 1D) ? ((0.3 + (0.7 * ToNum(p_2755))) + (0.25 * FdLibm.Sin((ToNum(p_2755) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2751, "g", ref _ic2757[780]), "setAttribute", ref _mc2758[319], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2754 / 0.08))))));
InvokeC(GetC(b_2751, "g", ref _ic2757[783]), "setAttribute", ref _mc2758[320], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2751, "x", ref _ic2757[781]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2751, "y", ref _ic2757[782])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2754 * 4D))), j_2752))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2756)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1956 = Fn((V _self2760, int _argc2761, V t_2767, V _a2764, V _a2765, V _a2766, V[] _rest2762) => {
MC[] _mc2768 = _mc;
IC[] _ic2769 = _ic;
if (_self2760.IsNullish) _self2760 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2768[322]);
if (GtN(k_1824, 0.5)) {
Call(GV("setTimeout", ref _ic2769[786]), V.Undef, GetC(SFX_21, "splash", ref _ic2769[785]), ((V)(120D)));
}
if (GtN(k_1824, 0.85)) {
Call(GV("setTimeout", ref _ic2769[789]), V.Undef, GetC(SFX_21, "splash", ref _ic2769[788]), ((V)(260D)));
}
SetC(st_829, "shake", ((V)((3D + (26D * ToNum(k_1824))))), ref _ic2769[790]);
Invoke(ctx_736, "burst", ((V)(LX_1835)), ((V)((WY_1834 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1824)))))), Lit(ref _sh[85], _ln[85], ((V)((200D + (520D * ToNum(k_1824))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1824))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1824)))))));
Invoke(ctx_736, "burst", ((V)(LX_1835)), ((V)(WY_1834)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1824)))))), Lit(ref _sh[86], _ln[86], ((V)((100D + (150D * ToNum(k_1824))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_824, "forEach", ref _mc2768[325], Fn((V _arrowThis2778, int _argc2770, V fr_2776, V i_2777, V _a2774, V _a2775, V[] _rest2771) => {
IC[] _ic2783 = _ic;
double tx_2779 = 0;
double ty_2780 = 0;
V reach_2781 = default;
double T_2782 = 0;
tx_2779 = (ToNum(GetC(fr_2776, "x", ref _ic2783[791])) - LX_1835);
ty_2780 = ((ToNum(GetC(fr_2776, "y", ref _ic2783[792])) - 60D) - WY_1834);
reach_2781 = (Truthy(GetC(fr_2776, "in", ref _ic2783[793])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1824) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2782 = (0.42 + (System.Math.Abs(tx_2779) / 1400D));
if ((GtN(reach_2781, 0D) && (CV_1880 < 1D))) {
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
Tj_2787 = (T_2782 * (0.92 + (ToNum(Call(Rq_1886, V.Undef)) * 0.16)));
ex_2788 = (tx_2779 + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 50D));
ey_2789 = (ty_2780 + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 50D));
vx_2790 = (ex_2788 / Tj_2787);
vy_2791 = ((ey_2789 - (((0.5 * 900D) * Tj_2787) * Tj_2787)) / Tj_2787);
Call(spawn_1898, V.Undef, ((V)((LX_1835 + (Sign(tx_2779) * 14D)))), ((V)((WY_1834 - 8D))), ((V)(vx_2790)), ((V)(vy_2791)), ((V)((3D + (ToNum(Call(Rq_1886, V.Undef)) * (2D + (4D * ToNum(k_1824))))))), ((V)(((WY_1834 + ey_2789) + 4D))), ((V)(1D)));
j_2784++;
}
}
}
SetC(fr_2776, "hitAt", Add(Add(t_2767, ((V)((HSTOP_1875 * 1000D)))), ((V)((Truthy(GetC(fr_2776, "in", ref _ic2783[794])) ? 120D : ((CV_1880 >= 1D) ? ((CR1_1916 - 0.06) * 1000D) : (T_2782 * 1000D)))))), ref _ic2783[795]);
SetC(fr_2776, "knock", ((Truthy(GetC(fr_2776, "in", ref _ic2783[796])) ? GeN(k_1824, 0.5) : GeN(k_1824, 0.7)) ? V.True : V.False), ref _ic2783[797]);
SetC(fr_2776, "wetOn", (GetC(fr_2776, "in", ref _ic2783[798]) is var _t2792 && Truthy(_t2792) ? _t2792 : (GeN(k_1824, 0.3) ? V.True : V.False)), ref _ic2783[799]);
Call(GV("setTimeout", ref _ic2783[808]), V.Undef, Fn((V _arrowThis2810, int _argc2804, V _a2806, V _a2807, V _a2808, V _a2809, V[] _rest2805) => {
MC[] _mc2814 = _mc;
IC[] _ic2811 = _ic;
if (Truthy(((GetC(fr_2776, "wetOn", ref _ic2811[804]) is var _t2812 && !Truthy(_t2812) ? _t2812 : GetC(fr_2776, "knock", ref _ic2811[805])) is var _t2813 && !Truthy(_t2813) ? _t2813 : (!(Truthy(GetC(fr_2776, "in", ref _ic2811[806]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2814[324]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2776, "hitAt", ref _ic2783[807])) - ToNum(t_2767))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2769[809]), V.Undef, Fn((V _arrowThis2829, int _argc2823, V _a2825, V _a2826, V _a2827, V _a2828, V[] _rest2824) => {
MC[] _mc2830 = _mc;
Invoke(ctx_736, "toast", tr_1826.Get(1), ((V)((ToNum(W_739) / 2D))), ((V)(70D)), tr_1826.Get(2), (true ? V.True : V.False));
Invoke(ctx_736, "add", ((V)(pts_1827)), ((V)((ToNum(W_739) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1827).End())), tr_1826.Get(2));
if (GtN(k_1824, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2830[327]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1824 = SetC(st_829, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_829, "lipV", ref _ic2831[810])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2831[811]);
v_1825 = GetC(st_829, "lipV", ref _ic2831[812]);
tr_1826 = CallT(tierOf_64, V.Undef, v_1825);
pts_1827 = (Round(ToNum(v_1825)) * 10D);
PX_1828 = 390D;
PY_1829 = 244D;
RX_1830 = 186D;
RY_1831 = 44D;
TB_1832 = 19D;
IR_1833 = 24D;
WY_1834 = (PY_1829 + 9D);
LX_1835 = 370D;
ell_1836 = Fn((V _arrowThis2843, int _argc2832, V cx_2838, V cy_2839, V rx_2840, V ry_2841, V[] _rest2833) => {
V a_2842 = default;
a_2842 = (_argc2832 > 4 ? _rest2833[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2838)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2839)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2840)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2841)).S("\" ").V(a_2842).S("/>").End()));
}, 5, "", true);
b_1837 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1837.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2858[328], Fn((V _arrowThis2857, int _argc2844, V _a2846, V _a2847, V _a2848, V _a2849, V[] _rest2845) => {
V x_2852 = default;
V y_2854 = default;
V s_2856 = default;
{ V _t2850 = ListOf(_a2846);
{ V _t2851 = GetIdx(_t2850, 0D);
x_2852 = _t2851; }
{ V _t2853 = GetIdx(_t2850, 1D);
y_2854 = _t2853; }
{ V _t2855 = GetIdx(_t2850, 2D);
s_2856 = _t2855; }
}
b_1837.S("<g transform=\"translate(").V(x_2852).S(" ").V(y_2854).S(") scale(").V(s_2856).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2858[329], Fn((V _arrowThis2870, int _argc2859, V _a2861, V _a2862, V _a2863, V _a2864, V[] _rest2860) => {
V x_2867 = default;
V s_2869 = default;
{ V _t2865 = ListOf(_a2861);
{ V _t2866 = GetIdx(_t2865, 0D);
x_2867 = _t2866; }
{ V _t2868 = GetIdx(_t2865, 1D);
s_2869 = _t2868; }
}
b_1837.S("<g transform=\"translate(").V(x_2867).S(" 196) scale(").V(s_2869).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1837.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2871 = 0;
x_2871 = (-10D);
while (true) {
if (!(Lt(((V)(x_2871)), Add(W_739, ((V)(20D)))))) break;
b_1837.S("<path d=\"M").N(x_2871).S(" 210V164L").N((x_2871 + 7D)).S(" 156L").N((x_2871 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2871 = (x_2871 + 20D);
}
}
b_1837.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_739, ((V)(40D)))).S("\" height=\"").N((ToNum(H_740) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2873 = 0;
i_2873 = 0D;
while (true) {
if (!((i_2873 < 9D))) break;
b_1837.S("<path d=\"M").N(((i_2873 * 100D) - 60D)).S(" ").V(Add(H_740, ((V)(10D)))).S("L").N(((i_2873 * 100D) + 10D)).S(" 206H").N(((i_2873 * 100D) + 50D)).S("L").N(((i_2873 * 100D) - 10D)).S(" ").V(Add(H_740, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2873++;
}
}
R_1838 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2875 = 0;
i_2875 = 0D;
while (true) {
if (!((i_2875 < 70D))) break;
double x_2877 = 0;
double y_2878 = 0;
double q_2879 = 0;
x_2877 = (ToNum(Call(R_1838, V.Undef)) * ToNum(W_739));
y_2878 = (212D + (ToNum(Call(R_1838, V.Undef)) * (ToNum(H_740) - 212D)));
q_2879 = (0.7 + ((y_2878 - 206D) / 150D));
b_1837.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2877 - (3D * q_2879)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2878)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2879))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2879))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2879))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2879))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2879))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2879))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2879))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2879))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2875++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2858[330], Fn((V _arrowThis2892, int _argc2880, V _a2882, V i_2886, V _a2884, V _a2885, V[] _rest2881) => {
V x_2889 = default;
V y_2891 = default;
{ V _t2887 = ListOf(_a2882);
{ V _t2888 = GetIdx(_t2887, 0D);
x_2889 = _t2888; }
{ V _t2890 = GetIdx(_t2887, 1D);
y_2891 = _t2890; }
}
{
double j_2893 = 0;
j_2893 = 0D;
while (true) {
if (!((j_2893 < 6D))) break;
double fx_2895 = 0;
double fy_2896 = 0;
fx_2895 = (ToNum(Add(x_2889, ((V)((j_2893 * 9D))))) - 22D);
fy_2896 = ((ToNum(y_2891) - 6D) - ((j_2893 % 2D) * 5D));
b_1837.S("<path d=\"M").N(fx_2895).S(" ").V(Add(y_2891, ((V)(2D)))).S("V").N(fy_2896).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2895).S("\" cy=\"").N(fy_2896).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2886, ((V)(j_2893)))) % 5D))).S("\"/>");
j_2893++;
}
}
return default;
}, 2, "", true));
b_1837.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1837.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1837.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1837.S("<g id=\"ygpFlood\"></g>");
b_1837.V(Call(ell_1836, V.Undef, ((V)((PX_1828 + 6D))), ((V)(((PY_1829 + (3D * TB_1832)) + 6D))), ((V)((RX_1830 + 18D))), ((V)((RY_1831 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1837.S("<path d=\"M").N((PX_1828 - RX_1830)).S(" ").N(PY_1829).S("A").N(RX_1830).S(" ").N(RY_1831).S(" 0 1 1 ").N((PX_1828 + RX_1830)).S(" ").N(PY_1829).S("A").N(RX_1830).S(" ").N(RY_1831).S(" 0 1 1 ").N((PX_1828 - RX_1830)).S(" ").N(PY_1829).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1836, V.Undef, ((V)(PX_1828)), ((V)((PY_1829 - 3D))), ((V)((RX_1830 - 9D))), ((V)((RY_1831 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1837.V(Call(ell_1836, V.Undef, ((V)(PX_1828)), ((V)((PY_1829 + 2D))), ((V)((RX_1830 - IR_1833))), ((V)((RY_1831 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1839 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1839, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1836, V.Undef, ((V)(PX_1828)), ((V)(WY_1834)), ((V)(((RX_1830 - IR_1833) - 3D))), ((V)((RY_1831 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2858[331], Fn((V _arrowThis2909, int _argc2897, V _a2899, V i_2903, V _a2901, V _a2902, V[] _rest2898) => {
V x_2906 = default;
V y_2908 = default;
{ V _t2904 = ListOf(_a2899);
{ V _t2905 = GetIdx(_t2904, 0D);
x_2906 = _t2905; }
{ V _t2907 = GetIdx(_t2904, 1D);
y_2908 = _t2907; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1828)), x_2906)) - 16D)).S(" ").V(Add(((V)(WY_1834)), y_2908)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2903) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2858[332], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1828 + 60D)).S(" ").N((WY_1834 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1828 - 90D)).S(" ").N((WY_1834 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2831[813]);
duck_1840 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1841 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1842 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1828 - 112D)).S(" ").N((WY_1834 + 2D)).S(")").End()))));
ballG_1843 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1828 + 122D)).S(" ").N((WY_1834 + 2D)).S(")").End()))));
SetC(duckG_1842, "innerHTML", duck_1840, ref _ic2831[814]);
SetC(ballG_1843, "innerHTML", ballS_1841, ref _ic2831[815]);
SetC(scB_756, "innerHTML", ((V)(b_1837.Str)), ref _ic2831[816]);
waterW_1844 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[89], _ln[89], ((V)("url(#ygpOp)"))));
{
V oc_2910 = default;
oc_2910 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[90], _ln[90], ((V)("ygpOp"))), scB_756);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[91], _ln[91], ((V)(PX_1828)), ((V)((PY_1829 + 2D))), ((V)((RX_1830 - IR_1833))), ((V)((RY_1831 - 7D)))), oc_2910);
InvokeC(scB_756, "appendChild", ref _mc2858[333], waterW_1844);
InvokeC(waterW_1844, "appendChild", ref _mc2858[334], water_1839);
}
flood_1845 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[92], _ln[92], ((V)(PX_1828)), ((V)(((PY_1829 + (3D * TB_1832)) + 16D))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_756, "querySelector", ref _mc2858[335], ((V)("#ygpFlood"))));
YW_1846 = (WY_1834 + 2D);
splG_1847 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
wc_1848 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[93], _ln[93], ((V)("ygpWc"))), scF_764);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[94], _ln[94], ((V)((-20D))), ((V)(YW_1846)), Add(W_739, ((V)(40D))), H_740), wc_1848);
waterF_1849 = InvokeC(water_1839, "cloneNode", ref _mc2858[336], (true ? V.True : V.False));
InvokeC(waterF_1849, "setAttribute", ref _mc2858[337], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_764, "appendChild", ref _mc2858[338], waterF_1849);
ringG_1850 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
rings_1851 = InvokeC(Arr(((V)(LX_1835)), ((V)(506D)), ((V)(274D))), "map", ref _mc2858[339], Fn((V _arrowThis2918, int _argc2911, V x_2917, V _a2914, V _a2915, V _a2916, V[] _rest2912) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[95], _ln[95], x_2917, ((V)((YW_1846 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1850);
}, 1, "", true));
InvokeC(scF_764, "appendChild", ref _mc2858[340], duckG_1842);
InvokeC(scF_764, "appendChild", ref _mc2858[341], ballG_1843);
front_1852 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
spillG_1853 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
f_1854 = new JsStrBuf("");
f_1854.S("<path d=\"M").N((PX_1828 - RX_1830)).S(" ").N(PY_1829).S("A").N(RX_1830).S(" ").N(RY_1831).S(" 0 0 0 ").N((PX_1828 + RX_1830)).S(" ").N(PY_1829).S("L").N(((PX_1828 + RX_1830) - IR_1833)).S(" ").N((PY_1829 + 2D)).S("A").N((RX_1830 - IR_1833)).S(" ").N((RY_1831 - 7D)).S(" 0 0 1 ").N(((PX_1828 - RX_1830) + IR_1833)).S(" ").N((PY_1829 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1854.S("<path d=\"M").N(((PX_1828 - RX_1830) + 8D)).S(" ").N((PY_1829 + 6D)).S("A").N((RX_1830 - 8D)).S(" ").N((RY_1831 - 2D)).S(" 0 0 0 ").N(((PX_1828 + RX_1830) - 8D)).S(" ").N((PY_1829 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2858[342], Fn((V _arrowThis2930, int _argc2919, V _a2921, V _a2922, V _a2923, V _a2924, V[] _rest2920) => {
double yt_2931 = 0;
double yb_2932 = 0;
V c_2927 = default;
V j_2929 = default;
{ V _t2925 = ListOf(_a2921);
{ V _t2926 = GetIdx(_t2925, 0D);
c_2927 = _t2926; }
{ V _t2928 = GetIdx(_t2925, 1D);
j_2929 = _t2928; }
}
yt_2931 = ((PY_1829 + 4D) + (ToNum(j_2929) * TB_1832));
yb_2932 = (yt_2931 + TB_1832);
f_1854.S("<path d=\"M").N((PX_1828 - RX_1830)).S(" ").N(yt_2931).S("A").N(RX_1830).S(" ").N(RY_1831).S(" 0 0 0 ").N((PX_1828 + RX_1830)).S(" ").N(yt_2931).S("L").N((PX_1828 + RX_1830)).S(" ").N(yb_2932).S("A").N(RX_1830).S(" ").N(RY_1831).S(" 0 0 1 ").N((PX_1828 - RX_1830)).S(" ").N(yb_2932).S("Z\" fill=\"").V(c_2927).S("\" stroke=\"").S((SEqN(j_2929, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1828 - RX_1830)).S("\" cy=\"").N((yt_2931 + (TB_1832 / 2D))).S("\" r=\"").N((TB_1832 / 2D)).S("\" fill=\"").V(c_2927).S("\"/><circle cx=\"").N((PX_1828 + RX_1830)).S("\" cy=\"").N((yt_2931 + (TB_1832 / 2D))).S("\" r=\"").N((TB_1832 / 2D)).S("\" fill=\"").V(c_2927).S("\"/>").S("<path d=\"M").N(((PX_1828 - RX_1830) + 12D)).S(" ").N((yt_2931 + 5D)).S("A").N((RX_1830 - 12D)).S(" ").N(RY_1831).S(" 0 0 0 ").N(((PX_1828 + RX_1830) - 12D)).S(" ").N((yt_2931 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2929, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2858[343], Fn((V _arrowThis2941, int _argc2933, V u_2939, V i_2940, V _a2937, V _a2938, V[] _rest2934) => {
double x_2942 = 0;
double y_2943 = 0;
double sc_2944 = 0;
x_2942 = (PX_1828 + ((ToNum(u_2939) * RX_1830) * 0.92));
y_2943 = (((PY_1829 + 4D) + (TB_1832 * 1.5)) + ((RY_1831 * System.Math.Sqrt((1D - ((ToNum(u_2939) * ToNum(u_2939)) * 0.85)))) * 0.98));
sc_2944 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2939) * ToNum(u_2939)) * 0.7))));
f_1854.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2942)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2943)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2944)))).S(")\">").S((NumTruthy((ToNum(i_2940) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1854.S("<circle cx=\"").N((PX_1828 + (RX_1830 * 0.7))).S("\" cy=\"").N((((PY_1829 + 4D) + (TB_1832 * 0.5)) + (RY_1831 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1852, "innerHTML", ((V)(f_1854.Str)), ref _ic2831[817]);
spots_1855 = Arr(Lit(ref _sh[96], _ln[96], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[97], _ln[97], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[98], _ln[98], ((V)(506D)), ((V)((WY_1834 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[99], _ln[99], ((V)(274D)), ((V)((WY_1834 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_824, "forEach", ref _mc2858[344], Fn((V _arrowThis2953, int _argc2945, V fr_2951, V i_2952, V _a2949, V _a2950, V[] _rest2946) => {
return Object_assign(fr_2951, GetK(spots_1855, i_2952), Lit(ref _sh[100], _ln[100], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_824, "forEach", ref _mc2858[350], Fn((V _arrowThis2961, int _argc2954, V fr_2960, V _a2957, V _a2958, V _a2959, V[] _rest2955) => {
MC[] _mc2963 = _mc;
IC[] _ic2962 = _ic;
InvokeC(GetC(fr_2960, "c", ref _ic2962[818]), "hide", ref _mc2963[345], (false ? V.True : V.False));
InvokeC(GetC(fr_2960, "c", ref _ic2962[821]), "yaw", ref _mc2963[346], ((V)((Truthy(GetC(fr_2960, "in", ref _ic2962[820])) ? 0D : (LtN(GetC(fr_2960, "side", ref _ic2962[819]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2960, "c", ref _ic2962[825]), "set", ref _mc2963[347], GetC(fr_2960, "x", ref _ic2962[822]), GetC(fr_2960, "y", ref _ic2962[823]), GetC(fr_2960, "size", ref _ic2962[824]));
InvokeC(GetC(fr_2960, "c", ref _ic2962[826]), "depth", ref _mc2963[348], ((V)(0D)));
InvokeC(GetC(fr_2960, "c", ref _ic2962[827]), "play", ref _mc2963[349], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_817, "yaw", ref _mc2858[351], ((V)(0D)));
InvokeC(me_817, "rot", ref _mc2858[352], ((V)(0D)));
InvokeC(me_817, "depth", ref _mc2858[353], ((V)(0D)));
InvokeC(me_817, "hide", ref _mc2858[354], (false ? V.True : V.False));
InvokeC(me_817, "play", ref _mc2858[355], ((V)("idle")));
InvokeC(GetI(rings_1851, 1), "setAttribute", ref _mc2858[356], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1851, 2), "setAttribute", ref _mc2858[357], ((V)("opacity")), ((V)(0.85)));
vr_1856 = Round(ToNum(v_1825));
LV_1857 = ((vr_1856 >= 100D) ? 2D : ((vr_1856 >= 80D) ? 1D : 0D));
BIG_1858 = ((vr_1856 >= 90D) ? V.True : V.False);
PLAY_1859 = 1300D;
T0p_1860 = tNow_823;
noticeAt_1861 = Add(T0p_1860, ((V)(PLAY_1859)));
fallAt_1862 = Add(noticeAt_1861, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1857));
hitAt_1863 = Add(fallAt_1862, ((V)(560D)));
FX0_1864 = (Truthy(BIG_1858) ? (LX_1835 - 330D) : LX_1835);
meXA_1865 = Fn((V _arrowThis2971, int _argc2964, V t_2970, V _a2967, V _a2968, V _a2969, V[] _rest2965) => {
return Call(lerp_19, V.Undef, ((V)(FX0_1864)), ((V)(LX_1835)), Call(cl_18, V.Undef, ((V)(((ToNum(t_2970) - ToNum(fallAt_1862)) / (ToNum(hitAt_1863) - ToNum(fallAt_1862))))), ((V)(0D)), ((V)(1D))));
}, 1, "", true);
UPL_1866 = Fn((V _arrowThis2980, int _argc2972, V lx_2978, V ly_2979, V _a2976, V _a2977, V[] _rest2973) => {
return Lit(ref _sh[101], _ln[101], lx_2978, ly_2979, ((V)((0.45 * ToNum(lx_2978)))), ((V)((0.55 * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2979)))), ((V)(0D)), ((V)(1D))))))), ((V)(((-14D) * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(ly_2979)))), ((V)(0D)), ((V)(1D))))))));
}, 2, "", true);
fx_1867 = Lit(ref _sh[102], _ln[102], Arr(), Arr(), Arr(), Arr());
pre_1868 = Call(preScene_1954, V.Undef, ((V)(LV_1857)));
BIGs_1869 = (Truthy(BIG_1858) ? Call(bigScene_1955, V.Undef) : V.Null);
hit_1870 = (false ? V.True : V.False);
WO_1871 = ((V)("#1a5fb0"));
WB_1872 = ((V)("#46aef0"));
WL_1873 = ((V)("#a6e3ff"));
km_1874 = Min(ToNum(k_1824), 1.1);
HSTOP_1875 = (0.06 + (0.06 * km_1874));
H1_1876 = (26D + (130D * km_1874));
R1_1877 = (30D + (92D * Min(ToNum(k_1824), 1.05)));
H2_1878 = (LtN(k_1824, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1824), 1.15))));
WC_1879 = (20D + (34D * km_1874));
CV_1880 = ((Round(ToNum(v_1825)) >= 90D) ? 1D : 0D);
LENS_1881 = (((CV_1880 <= 0D) && (Round(ToNum(v_1825)) >= 80D)) ? V.True : V.False);
T2_1882 = 0.16;
HOLD_1883 = (((T2_1882 + 0.42) + 0.16) + ((CV_1880 >= 1D) ? (0.78 + (0.08 * km_1874)) : ((CV_1880 > 0D) ? 0.25 : 0D)));
T3_1884 = (HOLD_1883 + ((CV_1880 >= 1D) ? 0.22 : 0.3));
POP_1885 = (((H2_1878 > 0D) ? (T3_1884 + 0.52) : 0.45) + HSTOP_1875);
Rq_1886 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1887 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1847);
backG_1888 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1847);
colG_1889 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1847);
frontG_1890 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1847);
dropG_1891 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
foam_1892 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[103], _ln[103], ((V)("#ffffff")), WL_1873, ((V)(1.5)), ((V)(0D))), ringL_1887);
foamPatch_1893 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[104], _ln[104], ((V)(LX_1835)), ((V)((WY_1834 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("#ffffff")), ((V)(0D))), ringL_1887);
{
JsStrBuf d_2981 = null;
d_2981 = JsStrBuf.Local("");
{
double i_2982 = 0;
i_2982 = 0D;
while (true) {
if (!((i_2982 < 16D))) break;
double a_2984 = 0;
double r_2985 = 0;
a_2984 = ((i_2982 / 16D) * ToNum(TAU_22));
r_2985 = (NumTruthy((i_2982 % 2D)) ? 0.62 : 1D);
d_2981.S((NumTruthy(i_2982) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2984) * r_2985) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2984) * r_2985) * 26D)))));
i_2982++;
}
}
InvokeC(foam_1892, "setAttribute", ref _mc2858[358], ((V)("d")), ((V)(string.Concat(d_2981.Str, "Z"))));
}
srings_1894 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2858[359], Fn((V _arrowThis2993, int _argc2986, V d0_2992, V _a2989, V _a2990, V _a2991, V[] _rest2987) => {
return Lit(ref _sh[106], _ln[106], d0_2992, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[105], _ln[105], ((V)(LX_1835)), ((V)((WY_1834 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), ringL_1887));
}, 1, "", true));
minis_1895 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[828]), V.Undef, ((V)(12D)))).V, "map", ref _mc2858[360], Fn((V _arrowThis3000, int _argc2994, V _a2996, V _a2997, V _a2998, V _a2999, V[] _rest2995) => {
return Lit(ref _sh[108], _ln[108], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[107], _ln[107], ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(0D))), ringL_1887), ((V)((-9D))));
}, 0, "", true));
splats_1896 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[829]), V.Undef, ((V)(12D)))).V, "map", ref _mc2858[361], Fn((V _arrowThis3007, int _argc3001, V _a3003, V _a3004, V _a3005, V _a3006, V[] _rest3002) => {
return Lit(ref _sh[110], _ln[110], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[109], _ln[109], ((V)(1D)), ((V)(1D)), WL_1873, WB_1872, ((V)(1.2)), ((V)(0D))), ringL_1887), ((V)((-9D))));
}, 0, "", true));
drops_1897 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[831]), V.Undef, ((V)(Round((30D + (110D * km_1874))))))).V, "map", ref _mc2858[362], Fn((V _arrowThis3014, int _argc3008, V _a3010, V _a3011, V _a3012, V _a3013, V[] _rest3009) => {
IC[] _ic3016 = _ic;
V g_3015 = default;
g_3015 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[111], _ln[111], ((V)("display:none"))), dropG_1891);
SetC(g_3015, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1872).S("\" stroke=\"").V(WO_1871).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic3016[830]);
return Lit(ref _sh[112], _ln[112], g_3015, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1898 = Fn((V _arrowThis3030, int _argc3017, V x_3023, V y_3024, V vx_3025, V vy_3026, V[] _rest3018) => {
MC[] _mc3042 = _mc;
IC[] _ic3043 = _ic;
V q_3031 = default;
V h_3032 = default;
V r_3027 = default;
V ly_3028 = default;
V ns_3029 = default;
r_3027 = (_argc3017 > 4 ? _rest3018[0] : V.Undef);
ly_3028 = (_argc3017 > 5 ? _rest3018[1] : V.Undef);
ns_3029 = (_argc3017 > 6 ? _rest3018[2] : V.Undef);
q_3031 = InvokeC(drops_1897, "find", ref _mc3042[363], Fn((V _arrowThis3040, int _argc3033, V d_3039, V _a3036, V _a3037, V _a3038, V[] _rest3034) => {
IC[] _ic3041 = _ic;
return (!(Truthy(GetC(d_3039, "on", ref _ic3041[832]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_3031))) {
return default;
}
Object_assign(q_3031, Lit(ref _sh[113], _ln[113], ((V)(1D)), x_3023, y_3024, vx_3025, vy_3026, ly_3028, ns_3029));
SetC(GetC(GetC(q_3031, "g", ref _ic3043[833]), "style", ref _ic3043[834]), "display", ((V)("")), ref _ic3043[835]);
InvokeC(GetC(GetC(q_3031, "g", ref _ic3043[836]), "firstChild", ref _ic3043[837]), "setAttribute", ref _mc3042[364], ((V)("r")), Call(r2_20, V.Undef, r_3027));
h_3032 = GetC(GetC(q_3031, "g", ref _ic3043[838]), "lastChild", ref _ic3043[839]);
InvokeC(h_3032, "setAttribute", ref _mc3042[365], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_3027) * 0.32)))));
InvokeC(h_3032, "setAttribute", ref _mc3042[366], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3027)) * 0.35)))));
InvokeC(h_3032, "setAttribute", ref _mc3042[367], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_3027)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1899 = Fn((V _arrowThis3052, int _argc3044, V x_3050, V y_3051, V _a3048, V _a3049, V[] _rest3045) => {
return (((System.Math.Abs((ToNum(x_3050) - PX_1828)) < ((RX_1830 - IR_1833) - 8D)) && LtN(y_3051, (WY_1834 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1900 = ((V)(0D));
land_1901 = Fn((V _arrowThis3061, int _argc3053, V x_3059, V y_3060, V _a3057, V _a3058, V[] _rest3054) => {
MC[] _mc3073 = _mc;
V L2_3062 = default;
V q_3063 = default;
L2_3062 = (Truthy(Call(inPool_1899, V.Undef, x_3059, y_3060)) ? minis_1895 : splats_1896);
q_3063 = (InvokeC(L2_3062, "find", ref _mc3073[368], Fn((V _arrowThis3071, int _argc3064, V o_3070, V _a3067, V _a3068, V _a3069, V[] _rest3065) => {
IC[] _ic3072 = _ic;
return (((ToNum(su_1900) - ToNum(GetC(o_3070, "t0", ref _ic3072[840]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t3074 && Truthy(_t3074) ? _t3074 : GetI(L2_3062, 0));
Object_assign(q_3063, Lit(ref _sh[114], _ln[114], su_1900, x_3059, y_3060));
return default;
}, 2, "", true);
crowns_1902 = InvokeC(Arr(Lit(ref _sh[119], _ln[119], ((V)(0D)), ((V)((H1_1876 * ((CV_1880 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1877)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[120], _ln[120], ((V)(T3_1884)), ((V)((H1_1876 * 0.45))), ((V)((R1_1877 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1878 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2858[369], Fn((V _arrowThis3082, int _argc3075, V c_3081, V _a3078, V _a3079, V _a3080, V[] _rest3076) => {
return Object_assign(c_3081, Lit(ref _sh[118], _ln[118], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], WL_1873, WO_1871, ((V)(2.2)), ((V)("round"))), backG_1888), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], WB_1872, WO_1871, ((V)(2.2)), ((V)("round"))), frontG_1890), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), frontG_1890)));
}, 1, "", true));
colE_1904 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], WB_1872, WO_1871, ((V)(2.4)), ((V)("round"))), colG_1889);
colC_1905 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], WL_1873), colG_1889);
colH_1906 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), colG_1889);
headOut_1907 = 0D;
colD_1908 = Fn((V _arrowThis3094, int _argc3083, V h_3089, V wb_3090, V wn_3091, V rh_3092, V[] _rest3084) => {
V yc_3095 = default;
V yn_3096 = default;
V X_3097 = default;
V Y_3098 = default;
V dx_3093 = default;
dx_3093 = (_argc3083 > 4 ? _rest3084[0] : V.Undef);
rh_3092 = ((V)(Min(ToNum(rh_3092), (ToNum(h_3089) / 2.6))));
yc_3095 = Add(((V)((-ToNum(h_3089)))), rh_3092);
yn_3096 = Add(yc_3095, ((V)((ToNum(rh_3092) * 0.7))));
X_3097 = Fn((V _arrowThis3106, int _argc3099, V x_3105, V _a3102, V _a3103, V _a3104, V[] _rest3100) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1835)), dx_3093), x_3105));
}, 1, "", true);
Y_3098 = Fn((V _arrowThis3114, int _argc3107, V y_3113, V _a3110, V _a3111, V _a3112, V[] _rest3108) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1834)), y_3113));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3097, V.Undef, ((V)((-ToNum(wb_3090)))))).S(" ").V(Call(Y_3098, V.Undef, ((V)(0D)))).S("C").V(Call(X_3097, V.Undef, ((V)(((-ToNum(wb_3090)) * 0.55))))).S(" ").V(Call(Y_3098, V.Undef, ((V)(((-ToNum(h_3089)) * 0.15))))).S(" ").V(Call(X_3097, V.Undef, ((V)((-ToNum(wn_3091)))))).S(" ").V(Call(Y_3098, V.Undef, ((V)(((-ToNum(h_3089)) * 0.42))))).S(" ").V(Call(X_3097, V.Undef, ((V)((-ToNum(wn_3091)))))).S(" ").V(Call(Y_3098, V.Undef, yn_3096)).S("C").V(Call(X_3097, V.Undef, ((V)((-ToNum(wn_3091)))))).S(" ").V(Call(Y_3098, V.Undef, ((V)((ToNum(yn_3096) - (ToNum(rh_3092) * 0.3)))))).S(" ").V(Call(X_3097, V.Undef, ((V)((-ToNum(rh_3092)))))).S(" ").V(Call(Y_3098, V.Undef, Add(yc_3095, ((V)((ToNum(rh_3092) * 0.3)))))).S(" ").V(Call(X_3097, V.Undef, ((V)((-ToNum(rh_3092)))))).S(" ").V(Call(Y_3098, V.Undef, yc_3095)).S("A").V(Call(r2_20, V.Undef, rh_3092)).S(" ").V(Call(r2_20, V.Undef, rh_3092)).S(" 0 0 1 ").V(Call(X_3097, V.Undef, rh_3092)).S(" ").V(Call(Y_3098, V.Undef, yc_3095)).S("C").V(Call(X_3097, V.Undef, rh_3092)).S(" ").V(Call(Y_3098, V.Undef, Add(yc_3095, ((V)((ToNum(rh_3092) * 0.3)))))).S(" ").V(Call(X_3097, V.Undef, wn_3091)).S(" ").V(Call(Y_3098, V.Undef, ((V)((ToNum(yn_3096) - (ToNum(rh_3092) * 0.3)))))).S(" ").V(Call(X_3097, V.Undef, wn_3091)).S(" ").V(Call(Y_3098, V.Undef, yn_3096)).S("C").V(Call(X_3097, V.Undef, wn_3091)).S(" ").V(Call(Y_3098, V.Undef, ((V)(((-ToNum(h_3089)) * 0.42))))).S(" ").V(Call(X_3097, V.Undef, ((V)((ToNum(wb_3090) * 0.55))))).S(" ").V(Call(Y_3098, V.Undef, ((V)(((-ToNum(h_3089)) * 0.15))))).S(" ").V(Call(X_3097, V.Undef, wb_3090)).S(" ").V(Call(Y_3098, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1910 = (GeN(k_1824, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[124], _ln[124], ((V)(0D))), scB_756) : V.Null);
if (Truthy(bow_1910)) {
SetC(bow_1910, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2858[370], Fn((V _arrowThis3123, int _argc3115, V c_3121, V i_3122, V _a3119, V _a3120, V[] _rest3116) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1835 - 300D) + (ToNum(i_3122) * 9D))).S(" ").N((WY_1834 - 10D)).S("A").N((300D - (ToNum(i_3122) * 9D))).S(" ").N((210D - (ToNum(i_3122) * 7D))).S(" 0 0 1 ").N(((LX_1835 + 300D) - (ToNum(i_3122) * 9D))).S(" ").N((WY_1834 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3121).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2858[371], ((V)(""))), ref _ic2831[841]);
}
if (Truthy(bow_1910)) {
InvokeC(scB_756, "insertBefore", ref _mc2858[372], bow_1910, waterW_1844);
}
if (GeN(k_1824, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2858[374], ((V)(0D)), ((V)((GtN(k_1824, 0.7) ? 7D : 4D)))), "forEach", ref _mc2858[375], Fn((V _arrowThis3132, int _argc3124, V u_3130, V i_3131, V _a3128, V _a3129, V[] _rest3125) => {
MC[] _mc3146 = _mc;
IC[] _ic3145 = _ic;
double x_3133 = 0;
double y0_3134 = 0;
V e_3135 = default;
V pd_3136 = default;
x_3133 = (PX_1828 + (ToNum(u_3130) * RX_1830));
y0_3134 = ((PY_1829 + 4D) + ((RY_1831 * System.Math.Sqrt((1D - (ToNum(u_3130) * ToNum(u_3130))))) * 0.95));
e_3135 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], Call(Fn((V _arrowThis3144, int _argc3137, V hw_3143, V _a3140, V _a3141, V _a3142, V[] _rest3138) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_3133 - ToNum(hw_3143)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_3134)))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_3133 - ToNum(hw_3143)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3134 + 22D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((x_3133 - ToNum(hw_3143)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3134 + 40D))), hw_3143))).S("Q").V(Call(r2_20, V.Undef, ((V)(x_3133)))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3134 + 50D))), hw_3143))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(((V)(x_3133)), hw_3143)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3134 + 40D))), hw_3143))).S("Q").V(Call(r2_20, V.Undef, Add(Add(((V)(x_3133)), hw_3143), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3134 + 22D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(x_3133)), hw_3143))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_3134)))).S("Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3131) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D)), ((V)("scale(1 0.01)")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_3133)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_3134)))).S("px").End()))), spillG_1853);
pd_3136 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[126], _ln[126], Call(r2_20, V.Undef, ((V)(x_3133))), Call(r2_20, V.Undef, ((V)((y0_3134 + 50D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.7))), spillG_1853);
PushC(GetC(fx_1867, "spills", ref _ic3145[842]), ref _mc3146[373], Lit(ref _sh[127], _ln[127], e_3135, pd_3136, ((V)((0.12 + (ToNum(i_3131) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_824, "forEach", ref _mc2858[377], Fn((V _arrowThis3154, int _argc3147, V fr_3153, V _a3150, V _a3151, V _a3152, V[] _rest3148) => {
MC[] _mc3156 = _mc;
IC[] _ic3155 = _ic;
SetC(fr_3153, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[128], _ln[128], GetC(fr_3153, "x", ref _ic3155[843]), (Truthy(GetC(fr_3153, "in", ref _ic3155[845])) ? ((V)((-99D))) : Add(GetC(fr_3153, "y", ref _ic3155[844]), ((V)(2D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.75)))), ref _ic3155[846]);
InvokeC(scB_756, "insertBefore", ref _mc3156[376], GetC(fr_3153, "pud", ref _ic3155[847]), waterW_1844);
SetC(fr_3153, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3153, "x", ref _ic3155[848])).S(" ").N((ToNum(GetC(fr_3153, "y", ref _ic3155[849])) - 40D)).S(")").End()))), scF_764), ref _ic3155[850]);
return default;
}, 1, "", true));
U0_1912 = 0.04;
F0_1913 = ((CV_1880 >= 1D) ? 0.72 : 0.66);
F1_1914 = (F0_1913 + ((CV_1880 >= 1D) ? 0.26 : 0.24));
CR0_1915 = U0_1912;
CR1_1916 = F1_1914;
CBR_1917 = (F0_1913 - 0.12);
CH_1918 = (CR1_1916 + ((CV_1880 >= 1D) ? (0.12 + (0.08 * km_1874)) : 0.1));
CD_1919 = (CH_1918 + ((CV_1880 >= 1D) ? 0.55 : 0.5));
CTOP_1920 = (-30D);
cvId_1921 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1886, V.Undef)) * 1000000D))).End()));
cvG_1922 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[130], _ln[130], ((V)("display:none"))), scF_764);
lensG_1923 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_764);
SetC(cvG_1922, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1921).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient><clipPath id=\"").V(cvId_1921).S("c\"><path/></clipPath></defs>").End())), ref _ic2831[851]);
cvClip_1924 = InvokeC(cvG_1922, "querySelector", ref _mc2858[378], ((V)("clipPath path")));
cvBody_1925 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1921).S("g)").End()))), cvG_1922);
cvIn_1926 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[132], _ln[132], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1921).S("c)").End()))), cvG_1922);
cvLight_1927 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)("#a6e3ff")), ((V)(0.35))), cvIn_1926);
cvFoam_1928 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), cvG_1922);
cvEdge_1929 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)("none")), WO_1871, ((V)(3D)), ((V)("round"))), cvG_1922);
cvRim_1930 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], ((V)("none")), ((V)("#ffffff")), ((V)(5D)), ((V)("round")), ((V)("round")), ((V)(0.7))), cvIn_1926);
caus_1931 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[852]), V.Undef, ((V)(((CV_1880 > 0D) ? 7D : 0D))))).V, "map", ref _mc2858[379], Fn((V _arrowThis3163, int _argc3157, V _a3159, V _a3160, V _a3161, V _a3162, V[] _rest3158) => {
return Lit(ref _sh[138], _ln[138], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[137], _ln[137], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1886, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1886, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0.3))), cvIn_1926), ((V)((ToNum(Call(Rq_1886, V.Undef)) * ToNum(W_739)))), ((V)((30D + (ToNum(Call(Rq_1886, V.Undef)) * (ToNum(H_740) - 60D))))), ((V)(((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1932 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[853]), V.Undef, ((V)(((CV_1880 > 0D) ? 16D : 0D))))).V, "map", ref _mc2858[380], Fn((V _arrowThis3170, int _argc3164, V _a3166, V _a3167, V _a3168, V _a3169, V[] _rest3165) => {
return Lit(ref _sh[140], _ln[140], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[139], _ln[139], Call(r2_20, V.Undef, ((V)((2.5 + (ToNum(Call(Rq_1886, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6))), cvIn_1926), ((V)((ToNum(Call(Rq_1886, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * (0.3 + (ToNum(Call(Rq_1886, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1886, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1886, V.Undef)) * 6D))));
}, 0, "", true));
strk_1933 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[854]), V.Undef, ((V)(((CV_1880 > 0D) ? 6D : 0D))))).V, "map", ref _mc2858[381], Fn((V _arrowThis3177, int _argc3171, V _a3173, V _a3174, V _a3175, V _a3176, V[] _rest3172) => {
return Lit(ref _sh[142], _ln[142], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[141], _ln[141], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.45))), cvIn_1926), ((V)((ToNum(Call(Rq_1886, V.Undef)) * ToNum(W_739)))), ((V)((ToNum(H_740) * ToNum(Call(Rq_1886, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1886, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1934 = 7D;
blg_1935 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[855]), V.Undef, ((V)(nB_1934)))).V, "map", ref _mc2858[382], Fn((V _arrowThis3186, int _argc3178, V __3184, V i_3185, V _a3182, V _a3183, V[] _rest3179) => {
return Lit(ref _sh[143], _ln[143], ((V)((ToNum(Add(Add(i_3185, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 0.3))))) / nB_1934))), ((V)(((0.56 + (ToNum(Call(Rq_1886, V.Undef)) * 0.12)) / nB_1934))), ((V)((28D + (ToNum(Call(Rq_1886, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1936 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[856]), V.Undef, ((V)(3D)))).V, "map", ref _mc2858[383], Fn((V _arrowThis3196, int _argc3187, V __3193, V i_3194, V a_3195, V _a3192, V[] _rest3188) => {
return Lit(ref _sh[144], _ln[144], ((V)((ToNum(Add(Add(i_3194, ((V)(0.3))), ((V)((ToNum(Call(Rq_1886, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3195))))), ((V)((11D + (ToNum(Call(Rq_1886, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1886, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1937 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[857]), V.Undef, ((V)(9D)))).V, "map", ref _mc2858[384], Fn((V _arrowThis3205, int _argc3197, V __3203, V i_3204, V _a3201, V _a3202, V[] _rest3198) => {
return Lit(ref _sh[145], _ln[145], ((V)((ToNum(Add(Add(i_3204, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1886, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1886, V.Undef)) * 9D)))));
}, 2, "", true));
fdr_1938 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[859]), V.Undef, ((V)(((CV_1880 >= 1D) ? 14D : ((CV_1880 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2858[386], Fn((V _arrowThis3212, int _argc3206, V _a3208, V _a3209, V _a3210, V _a3211, V[] _rest3207) => {
MC[] _mc3215 = _mc;
IC[] _ic3216 = _ic;
V g_3213 = default;
double r_3214 = 0;
g_3213 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[146], _ln[146], ((V)("display:none"))), cvG_1922);
r_3214 = (5D + (ToNum(Call(Rq_1886, V.Undef)) * 9D));
InvokeC(cvG_1922, "insertBefore", ref _mc3215[385], g_3213, cvBody_1925);
SetC(g_3213, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3214)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3214 * 1.25))))).S("\" fill=\"").V(WB_1872).S("\" stroke=\"").V(WO_1871).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3214 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3214) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3214) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3216[858]);
return Lit(ref _sh[147], _ln[147], g_3213, ((V)(((CV_1880 >= 1D) ? (20D + (ToNum(Call(Rq_1886, V.Undef)) * (ToNum(W_739) - 40D))) : (PX_1828 + (((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 0.6) * ToNum(W_739)))))), ((V)(((F0_1913 - 0.14) + (ToNum(Call(Rq_1886, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1886, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1939 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[860]), V.Undef, ((V)(((CV_1880 >= 1D) ? 26D : ((CV_1880 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2858[387], Fn((V _arrowThis3223, int _argc3217, V _a3219, V _a3220, V _a3221, V _a3222, V[] _rest3218) => {
return Lit(ref _sh[149], _ln[149], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[148], _ln[148], Call(r2_20, V.Undef, ((V)((3D + (ToNum(Call(Rq_1886, V.Undef)) * 6D))))), ((V)((-99D))), WB_1872, WO_1871, ((V)(2D))), cvG_1922), ((V)(0D)));
}, 0, "", true));
nL_1940 = ((CV_1880 >= 1D) ? Round((6D + (4D * km_1874))) : ((CV_1880 > 0D) ? 4D : (Truthy(LENS_1881) ? 11D : 0D)));
eTop_1941 = Fn((V _arrowThis3231, int _argc3224, V y0_3230, V _a3227, V _a3228, V _a3229, V[] _rest3225) => {
return ((V)((CH_1918 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3230) - CTOP_1920) / (ToNum(Add(H_740, ((V)(110D)))) - CTOP_1920)))), ((V)(0D)), ((V)(1D))))) * (CD_1919 - CH_1918)))));
}, 1, "", true);
lens_1942 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2831[863]), V.Undef, ((V)(nL_1940)))).V, "map", ref _mc2858[388], Fn((V _arrowThis3240, int _argc3232, V __3238, V i_3239, V _a3236, V _a3237, V[] _rest3233) => {
IC[] _ic3244 = _ic;
double r_3241 = 0;
V g_3242 = default;
double y0_3243 = 0;
r_3241 = (Truthy(LENS_1881) ? (15D + (ToNum(Call(Rq_1886, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1886, V.Undef)) * 12D)));
g_3242 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[150], _ln[150], ((V)(0D))), lensG_1923);
y0_3243 = ((CV_1880 >= 1D) ? (16D + (ToNum(Call(Rq_1886, V.Undef)) * (ToNum(H_740) - 66D))) : ((CV_1880 > 0D) ? ((ToNum(H_740) * 0.22) + ((ToNum(Call(Rq_1886, V.Undef)) * ToNum(H_740)) * 0.5)) : ((ToNum(H_740) * 0.1) + (ToNum(Call(Rq_1886, V.Undef)) * ((ToNum(H_740) * 0.8) - 50D)))));
SetC(g_3242, "innerHTML", ((V)(JsStrBuf.Begin().S("<path stroke=\"#e6f6ff\" stroke-opacity=\"0.5\" stroke-linecap=\"round\" fill=\"none\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.7))))).S("\"/><ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3241)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3241 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3241) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3241)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3241 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3241) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3241) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3241) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3241) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3241 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3241) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3244[861]);
return Lit(ref _sh[151], _ln[151], g_3242, GetC(g_3242, "firstChild", ref _ic3244[862]), ((V)(r_3241)), ((V)((((CV_1880 > 0D) && (CV_1880 < 1D)) ? (PX_1828 + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1886, V.Undef)) * (ToNum(W_739) - 60D)))))), ((V)(y0_3243)), ((CV_1880 >= 1D) ? Call(eTop_1941, V.Undef, ((V)(y0_3243))) : ((V)(((CV_1880 > 0D) ? ((CH_1918 + 0.06) + (ToNum(Call(Rq_1886, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1886, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1886, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1886, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1886, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1886, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1943 = 0D;
cvHit_1944 = 0D;
cvB_1945 = Lit(ref _sh[152], _ln[152], ((V)(PX_1828)), ((V)(WY_1834)), ((V)(150D)), ((V)(WY_1834)));
shakeOff_1949 = Fn((V _arrowThis3254, int _argc3245, V fr_3251, V q_3252, V E_3253, V _a3250, V[] _rest3246) => {
IC[] _ic3257 = _ic;
double s_3255 = 0;
double dec_3256 = 0;
s_3255 = (ToNum(q_3252) / 0.55);
dec_3256 = (1D - s_3255);
SetC(E_3253, "spin", Add((GetC(E_3253, "spin", ref _ic3257[864]) is var _t3258 && Truthy(_t3258) ? _t3258 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3252) * ToNum(TAU_22)) * 6.5))) * dec_3256)))), ref _ic3257[865]);
SetC(E_3253, "sq", Add((GetC(E_3253, "sq", ref _ic3257[866]) is var _t3259 && Truthy(_t3259) ? _t3259 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3252) * ToNum(TAU_22)) * 13D))) * dec_3256)))), ref _ic3257[867]);
SetC(E_3253, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3252) * ToNum(TAU_22)) * 6.5))))), ref _ic3257[868]);
SetC(E_3253, "earR", ((V)((-ToNum(GetC(E_3253, "earL", ref _ic3257[869]))))), ref _ic3257[870]);
SetC(E_3253, "close", ((V)(1D)), ref _ic3257[871]);
SetC(E_3253, "open", ((V)(0.3)), ref _ic3257[872]);
SetC(fr_3251, "flT", ((V)((ToNum((GetC(fr_3251, "flT", ref _ic3257[873]) is var _t3260 && Truthy(_t3260) ? _t3260 : ((V)(0D)))) - (1D / 60D)))), ref _ic3257[874]);
if ((LeN(GetC(fr_3251, "flT", ref _ic3257[875]), 0D) && (s_3255 < 0.85))) {
double dir_3261 = 0;
SetC(fr_3251, "flT", ((V)(0.03)), ref _ic3257[876]);
dir_3261 = (LtN(Call(Rq_1886, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1898, V.Undef, Add(Add(GetC(fr_3251, "x", ref _ic3257[877]), (GetC(fr_3251, "dx", ref _ic3257[878]) is var _t3262 && Truthy(_t3262) ? _t3262 : ((V)(0D)))), ((V)((dir_3261 * 16D)))), ((V)(((Truthy(GetC(fr_3251, "in", ref _ic3257[880])) ? (WY_1834 - 24D) : (ToNum(GetC(fr_3251, "y", ref _ic3257[879])) - 44D)) + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3261 * (120D + (ToNum(Call(Rq_1886, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1886, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1886, V.Undef)) * 3D)))), (Truthy(GetC(fr_3251, "in", ref _ic3257[882])) ? ((V)((WY_1834 + 4D))) : Add(GetC(fr_3251, "y", ref _ic3257[881]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1950 = Fn((V _arrowThis3273, int _argc3263, V fr_3269, V q_3270, V E_3271, V i_3272, V[] _rest3264) => {
IC[] _ic3276 = _ic;
double hp_3274 = 0;
double dn_3275 = 0;
hp_3274 = (Truthy(GetC(fr_3269, "in", ref _ic3276[883])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3270) * ToNum(TAU_22)) / 0.5))), i_3272)))));
dn_3275 = (Truthy(GetC(fr_3269, "in", ref _ic3276[884])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3270) * ToNum(TAU_22)) / 0.5))), i_3272))))));
Object_assign(E_3271, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3274))), ((V)((((-0.12) * hp_3274) + (0.13 * dn_3275)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3270) * 9D))), i_3272)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3270) * 14D))), i_3272))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3270) * 14D))), i_3272))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1835 - ToNum(GetC(fr_3269, "x", ref _ic3276[885]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1951 = Arr(scB_756, scF_764);
DROP_1952 = (41D * ((Round(ToNum(v_1825)) >= 100D) ? 0.7 : ((Round(ToNum(v_1825)) >= 90D) ? 0.3 : 0D)));
lvlY_1953 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3277, int _argc3278, V dt_3284, V t_3285, V _a3282, V _a3283, V[] _rest3279) => {
MC[] _mc3293 = _mc;
IC[] _ic3299 = _ic;
double ts_3286 = 0;
V meY_3287 = default;
if (_self3277.IsNullish) _self3277 = GlobalV;
if (Truthy((((DROP_1952 > 0D) ? V.True : V.False) is var _t3288 && !Truthy(_t3288) ? _t3288 : hit_1870))) {
double w_3289 = 0;
V a_3290 = default;
V y_3291 = default;
w_3289 = (((ToNum(t_3285) - ToNum(hitAt_1863)) / 1000D) - HSTOP_1875);
a_3290 = Call(cl_18, V.Undef, ((V)(((w_3289 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3291 = Call(r2_20, V.Undef, ((V)(((DROP_1952 * (1D - Pow((1D - ToNum(a_3290)), 3D))) + (GeN(a_3290, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3289 - 0.58)) * 3D))) * FdLibm.Sin(((w_3289 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3291, lvlY_1953)) {
V tr_3292 = default;
lvlY_1953 = y_3291;
tr_3292 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3291).S(")").End()));
InvokeC(water_1839, "setAttribute", ref _mc3293[389], ((V)("transform")), tr_3292);
InvokeC(waterF_1849, "setAttribute", ref _mc3293[390], ((V)("transform")), tr_3292);
InvokeC(ringG_1850, "setAttribute", ref _mc3293[391], ((V)("transform")), tr_3292);
InvokeC(duckG_1842, "setAttribute", ref _mc3293[392], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1828 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1834 + 2D))), y_3291))).S(")").End())));
InvokeC(ballG_1843, "setAttribute", ref _mc3293[393], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1828 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1834 + 2D))), y_3291))).S(")").End())));
}
}
ts_3286 = ((ToNum(t_3285) - ToNum(T0p_1860)) / 1000D);
InvokeC(pre_1868, "update", ref _mc3293[394], t_3285, dt_3284, hit_1870);
if (Truthy(BIGs_1869)) {
InvokeC(BIGs_1869, "frame", ref _mc3293[395], t_3285, dt_3284);
}
if (!(Truthy(hit_1870))) {
V u_3294 = default;
V y_3295 = default;
u_3294 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3285) - ToNum(fallAt_1862)) / (ToNum(hitAt_1863) - ToNum(fallAt_1862))))), ((V)(0D)), ((V)(1D)));
y_3295 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1834 + 48D))), ((V)((ToNum(u_3294) * ToNum(u_3294)))));
InvokeC(me_817, "set", ref _mc3293[396], Call(lerp_19, V.Undef, ((V)(FX0_1864)), ((V)(LX_1835)), u_3294), y_3295, ((V)(128D)));
InvokeC(me_817, "rot", ref _mc3293[397], ((V)(((4D * FdLibm.Sin((ts_3286 * 9D))) + (Truthy(BIG_1858) ? (16D * (1D - ToNum(u_3294))) : 0D)))), ((V)(50D)), ((V)(62D)));
InvokeC(me_817, "pose", ref _mc3293[398], NewObj(6).Spread(Call(HUP_828, V.Undef, ((V)(ts_3286)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1856 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1856 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3286 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3286 * 19D))))))).V);
InvokeC(me_817, "hide", ref _mc3293[399], (Lt(t_3285, fallAt_1862) ? V.True : V.False));
if (Ge(t_3285, hitAt_1863)) {
hit_1870 = (true ? V.True : V.False);
InvokeC(pre_1868, "commit", ref _mc3293[400]);
Call(boom_1956, V.Undef, t_3285);
if (Truthy(BIGs_1869)) {
InvokeC(BIGs_1869, "afterBoom", ref _mc3293[401]);
}
}
} else {
double u_3296 = 0;
u_3296 = ((ToNum(t_3285) - ToNum(hitAt_1863)) / 1000D);
InvokeC(me_817, "rot", ref _mc3293[402], ((V)(0D)));
InvokeC(GetI(rings_1851, 0), "setAttribute", ref _mc3293[403], ((V)("opacity")), ((V)(((u_3296 < POP_1885) ? 0D : 0.85))));
if ((u_3296 < HSTOP_1875)) {
InvokeC(me_817, "hide", ref _mc3293[404], (false ? V.True : V.False));
InvokeC(me_817, "set", ref _mc3293[405], ((V)(LX_1835)), ((V)((WY_1834 + 30D))), ((V)(128D)));
InvokeC(me_817, "pose", ref _mc3293[406], Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3296 < POP_1885)) {
InvokeC(me_817, "hide", ref _mc3293[407], (true ? V.True : V.False));
} else {
double q_3297 = 0;
V E_3298 = default;
q_3297 = (u_3296 - POP_1885);
E_3298 = Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(1D)));
InvokeC(me_817, "hide", ref _mc3293[408], (false ? V.True : V.False));
InvokeC(me_817, "set", ref _mc3293[409], ((V)(LX_1835)), ((V)((((WY_1834 + 36D) + (FdLibm.Sin((u_3296 * 3D)) * 2D)) + ((q_3297 < 0.22) ? ((0.22 - q_3297) * 60D) : 0D)))), ((V)(128D)));
if ((q_3297 < 0.22)) {
Object_assign(E_3298, Lit(ref _sh[156], _ln[156], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3297 < 0.34)) {
Object_assign(E_3298, Lit(ref _sh[157], _ln[157], ((V)(((0.2 * (0.34 - q_3297)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3297 < 0.89)) {
Call(shakeOff_1949, V.Undef, (GetC(me_817, "fr", ref _ic3299[886]) is var _t3300 && Truthy(_t3300) ? _t3300 : SetC(me_817, "fr", Lit(ref _sh[158], _ln[158], ((V)(LX_1835)), ((V)(1D))), ref _ic3299[887])), ((V)((q_3297 - 0.34))), E_3298);
} else {
Call(laugh_1950, V.Undef, Lit(ref _sh[159], _ln[159], ((V)((LX_1835 - 1D))), ((V)(1D))), ((V)((q_3297 - 0.89))), E_3298, ((V)(0D)));
}
}
}
InvokeC(me_817, "pose", ref _mc3293[410], E_3298);
}
}
}
if (Truthy(hit_1870)) {
double u_3301 = 0;
V wy_3302 = default;
V sh_3303 = default;
double sx_3304 = 0;
double sy_3305 = 0;
u_3301 = ((ToNum(t_3285) - ToNum(hitAt_1863)) / 1000D);
Call(splashUpd_1911, V.Undef, ((V)(u_3301)), dt_3284);
InvokeC(GetC(fx_1867, "sheets", ref _ic3299[891]), "forEach", ref _mc3293[413], Fn((V _arrowThis3313, int _argc3306, V q_3312, V _a3309, V _a3310, V _a3311, V[] _rest3307) => {
MC[] _mc3317 = _mc;
IC[] _ic3316 = _ic;
V w_3314 = default;
V fade_3315 = default;
w_3314 = Call(cl_18, V.Undef, ((V)(((u_3301 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3315 = Call(cl_18, V.Undef, ((V)((1D - ((u_3301 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3312, "e", ref _ic3316[889]), "setAttribute", ref _mc3317[411], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3312, "len", ref _ic3316[888])) * ToNum(w_3314)))))).S(" 999").End())));
InvokeC(GetC(q_3312, "e", ref _ic3316[890]), "setAttribute", ref _mc3317[412], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3315))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1867, "spills", ref _ic3299[897]), "forEach", ref _mc3293[418], Fn((V _arrowThis3325, int _argc3318, V q_3324, V _a3321, V _a3322, V _a3323, V[] _rest3319) => {
MC[] _mc3329 = _mc;
IC[] _ic3328 = _ic;
V w_3326 = default;
V fade_3327 = default;
w_3326 = Call(cl_18, V.Undef, ((V)(((u_3301 - ToNum(GetC(q_3324, "dl", ref _ic3328[892]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3327 = Call(cl_18, V.Undef, ((V)((1D - ((u_3301 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3324, "e", ref _ic3328[893]), "setAttribute", ref _mc3329[414], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_3326)))))).S(")").End())));
InvokeC(GetC(q_3324, "e", ref _ic3328[894]), "setAttribute", ref _mc3329[415], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3327))))));
InvokeC(GetC(q_3324, "pd", ref _ic3328[895]), "setAttribute", ref _mc3329[416], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_3326)) * ToNum(Add(((V)(0.5)), k_1824))))))));
InvokeC(GetC(q_3324, "pd", ref _ic3328[896]), "setAttribute", ref _mc3329[417], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_3326)) * ToNum(Add(((V)(0.5)), k_1824))))))));
return default;
}, 1, "", true));
if (GtN(k_1824, 0.45)) {
V fw_3330 = default;
double fe_3331 = 0;
fw_3330 = Call(cl_18, V.Undef, ((V)(((u_3301 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3331 = (1D - Pow((1D - ToNum(fw_3330)), 3D));
InvokeC(flood_1845, "setAttribute", ref _mc3293[419], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((RX_1830 + 10D) + ((120D + (320D * (ToNum(k_1824) - 0.45))) * fe_3331))))));
InvokeC(flood_1845, "setAttribute", ref _mc3293[420], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((RY_1831 * 0.8) + ((14D + (40D * (ToNum(k_1824) - 0.45))) * fe_3331))))));
InvokeC(flood_1845, "setAttribute", ref _mc3293[421], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3330) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3301 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1824, 0.5) && (u_3301 > 0.55)) && (u_3301 < 2.2))) {
SetC(st_829, "rainT", ((V)((ToNum((GetC(st_829, "rainT", ref _ic3299[898]) is var _t3332 && Truthy(_t3332) ? _t3332 : ((V)(0D)))) - ToNum(dt_3284)))), ref _ic3299[899]);
if (LeN(GetC(st_829, "rainT", ref _ic3299[900]), 0D)) {
SetC(st_829, "rainT", ((V)(0.03)), ref _ic3299[901]);
Invoke(ctx_736, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3299[902]), "random", ref _mc3293[422])) * ToNum(W_739)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1824)))))), Lit(ref _sh[160], _ln[160], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1824)));
}
}
wy_3302 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3301 * 12D)) * ToNum(k_1824)) * 5D) * FdLibm.Exp(((-u_3301) * 1.6))) + ((Max(0D, (ToNum(k_1824) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3301 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1839, "setAttribute", ref _mc3293[423], ((V)("transform")), wy_3302);
InvokeC(waterF_1849, "setAttribute", ref _mc3293[424], ((V)("transform")), wy_3302);
InvokeC(Arr(duckG_1842, ballG_1843), "forEach", ref _mc3293[426], Fn((V _arrowThis3341, int _argc3333, V g_3339, V i_3340, V _a3337, V _a3338, V[] _rest3334) => {
MC[] _mc3344 = _mc;
double bx_3342 = 0;
double by_3343 = 0;
bx_3342 = ((((Truthy(i_3340) ? 1D : (-1D)) * 18D) * ToNum(k_1824)) * Min(1D, (u_3301 * 3D)));
by_3343 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3301 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1824)))) * (GtN(k_1824, 0.4) ? 1D : 0.3));
InvokeC(g_3339, "setAttribute", ref _mc3344[425], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3340) ? (PX_1828 + 122D) : (PX_1828 - 112D)) + bx_3342))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1834 + 2D) + by_3343))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3343 * (Truthy(i_3340) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3303 = Add(((u_3301 < HSTOP_1875) ? GetC(st_829, "shake", ref _ic3299[903]) : ((V)((ToNum(GetC(st_829, "shake", ref _ic3299[904])) * FdLibm.Exp(((-(u_3301 - HSTOP_1875)) * 5D)))))), ((V)((((CV_1880 > 0D) && ((u_3301 - HSTOP_1875) > CR1_1916)) ? (((CV_1880 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3301 - HSTOP_1875) - CR1_1916)) * 8D))) : 0D))));
sx_3304 = ((ToNum(InvokeC(GV("Math", ref _ic3299[905]), "random", ref _mc3293[427])) - 0.5) * ToNum(sh_3303));
sy_3305 = ((ToNum(InvokeC(GV("Math", ref _ic3299[906]), "random", ref _mc3293[428])) - 0.5) * ToNum(sh_3303));
InvokeC(shakeG_1951, "forEach", ref _mc3293[430], Fn((V _arrowThis3352, int _argc3345, V g_3351, V _a3348, V _a3349, V _a3350, V[] _rest3346) => {
MC[] _mc3353 = _mc;
return InvokeC(g_3351, "setAttribute", ref _mc3353[429], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3304)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3305)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_736, "crl", ref _ic3299[907]), "style", ref _ic3299[908]), "transform", ((V)((GtN(sh_3303, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3304 / ToNum(W_739)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3305 / ToNum(H_740)) * 100D))))).S("%)").End() : ""))), ref _ic3299[909]);
}
meY_3287 = (!(Truthy(hit_1870)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1834 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3285) - ToNum(fallAt_1862)) / (ToNum(hitAt_1863) - ToNum(fallAt_1862))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1834)));
InvokeC(friends_824, "forEach", ref _mc3293[443], Fn((V _arrowThis3362, int _argc3354, V fr_3360, V i_3361, V _a3358, V _a3359, V[] _rest3355) => {
MC[] _mc3391 = _mc;
IC[] _ic3373 = _ic;
V c_3363 = default;
V sd_3364 = default;
double ph_3365 = 0;
V wetK_3366 = default;
V E_3367 = default;
V dx_3368 = default;
V dy_3369 = default;
V rot_3370 = default;
double u_3371 = 0;
double qh_3372 = 0;
c_3363 = GetC(fr_3360, "c", ref _ic3373[910]);
sd_3364 = GetC(fr_3360, "side", ref _ic3373[911]);
ph_3365 = (ToNum(i_3361) * 1.7);
wetK_3366 = (GetC(fr_3360, "in", ref _ic3373[912]) is var _t3374 && Truthy(_t3374) ? _t3374 : (GeN(k_1824, 0.3) ? V.True : V.False));
E_3367 = V.Undef;
dx_3368 = ((V)(0D));
dy_3369 = ((V)(0D));
rot_3370 = ((V)(0D));
u_3371 = (Truthy((hit_1870 is var _t3375 && !Truthy(_t3375) ? _t3375 : (IsFiniteV(GetC(fr_3360, "hitAt", ref _ic3373[914])) ? V.True : V.False))) ? ((ToNum(t_3285) - ToNum(GetC(fr_3360, "hitAt", ref _ic3373[913]))) / 1000D) : (-1D));
qh_3372 = (Truthy(hit_1870) ? ((ToNum(t_3285) - ToNum(hitAt_1863)) / 1000D) : (-1D));
if (((!(Truthy(hit_1870)) || (u_3371 < 0D)) || !(Truthy(GetC(fr_3360, "wetOn", ref _ic3373[915]))))) {
if (Truthy((hit_1870 is var _t3376 && !Truthy(_t3376) ? _t3376 : (!(Truthy(wetK_3366)) ? V.True : V.False)))) {
Call(laugh_1950, V.Undef, fr_3360, ((V)(qh_3372)), (E_3367 = NewObj(0).V), i_3361);
if ((qh_3372 < POP_1885)) {
Object_assign(E_3367, Lit(ref _sh[161], _ln[161], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1835 - ToNum(GetC(fr_3360, "x", ref _ic3373[916]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3377 = default;
double hp_3378 = 0;
V lu_3379 = default;
brace_3377 = (Truthy(wetK_3366) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1870) ? (((CV_1880 >= 1D) && !(Truthy(GetC(fr_3360, "in", ref _ic3373[918])))) ? ((((ToNum(t_3285) - ToNum(hitAt_1863)) / 1000D) - HSTOP_1875) - CBR_1917) : (0.3 + ((ToNum(t_3285) - ToNum(GetC(fr_3360, "hitAt", ref _ic3373[917]))) / 1000D))) : (((CV_1880 >= 1D) && !(Truthy(GetC(fr_3360, "in", ref _ic3373[919])))) ? (-1D) : (((ToNum(t_3285) - ToNum(hitAt_1863)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3378 = Max(0D, FdLibm.Sin(((ts_3286 * 10D) + ph_3365)));
lu_3379 = (Truthy(((hit_1870 is var _t3380 && !Truthy(_t3380) ? _t3380 : ((CV_1880 > 0D) ? V.True : V.False)) is var _t3381 && !Truthy(_t3381) ? _t3381 : (!(Truthy(GetC(fr_3360, "in", ref _ic3373[920]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3285) - ToNum(hitAt_1863)) / 1000D) - HSTOP_1875) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3367 = Lit(ref _sh[162], _ln[162], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1835 - ToNum(GetC(fr_3360, "x", ref _ic3373[921]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1828 - ToNum(GetC(fr_3360, "x", ref _ic3373[922]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3379), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3287) - (ToNum(GetC(fr_3360, "y", ref _ic3373[923])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3379)) * (1D - ToNum(brace_3377))))), ((V)(((1D - ToNum(brace_3377)) * (1D - ToNum(lu_3379))))), ((V)(((1D - ToNum(brace_3377)) * (1D - ToNum(lu_3379))))), ((V)((((0.6 + (0.4 * ToNum(lu_3379))) * (1D - ToNum(brace_3377))) + (0.35 * ToNum(brace_3377))))), ((V)((0.95 * ToNum(brace_3377)))), ((V)((Truthy(GetC(fr_3360, "in", ref _ic3373[924])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3286 * 10D) + ph_3365)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3286 * 10D) + ph_3365)))))), ((V)((Truthy(GetC(fr_3360, "in", ref _ic3373[925])) ? 0D : (((9D * hp_3378) * (1D - ToNum(brace_3377))) * (1D - (0.7 * ToNum(lu_3379))))))), ((V)((((Truthy(GetC(fr_3360, "in", ref _ic3373[926])) ? (0.04 * FdLibm.Sin(((ts_3286 * 9D) + ph_3365))) : ((hp_3378 > 0.15) ? ((-0.08) * hp_3378) : ((0.12 * (0.15 - hp_3378)) / 0.15))) * (1D - ToNum(brace_3377))) + (0.2 * ToNum(brace_3377))))), ((V)((((Truthy(GetC(fr_3360, "in", ref _ic3373[927])) ? (6D * FdLibm.Sin(((ts_3286 * 7D) + ph_3365))) : 0D) * (1D - ToNum(brace_3377))) + ((9D * ToNum(sd_3364)) * ToNum(brace_3377))))));
}
} else {
if (Truthy(GetC(fr_3360, "in", ref _ic3373[928]))) {
E_3367 = Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3360, "knock", ref _ic3373[929]))) {
double F_3382 = 0;
double Hf_3383 = 0;
F_3382 = (0.55 + (0.45 * Min(1D, ToNum(k_1824))));
Hf_3383 = (80D + (220D * ToNum(k_1824)));
if ((u_3371 < F_3382)) {
double a_3384 = 0;
a_3384 = (u_3371 / F_3382);
dy_3369 = ((V)(((((-Hf_3383) * 4D) * a_3384) * (1D - a_3384))));
rot_3370 = ((V)(((16D * ToNum(sd_3364)) * FdLibm.Sin((a_3384 * System.Math.PI)))));
Object_assign(E_3367, Lit(ref _sh[164], _ln[164], ((V)(((a_3384 < 0.5) ? ((-0.24) * (1D - (2D * a_3384))) : ((-0.14) * ((2D * a_3384) - 1D))))), ((V)(((720D * a_3384) * ToNum(sd_3364)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3384 > 0.25) && (a_3384 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3371 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3371 * 30D)))))), ((V)(((a_3384 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3385 = 0;
q_3385 = (u_3371 - F_3382);
if (!(Truthy(GetC(fr_3360, "dunk", ref _ic3373[930])))) {
SetC(fr_3360, "dunk", ((V)(1D)), ref _ic3373[931]);
Call(land_1901, V.Undef, GetC(fr_3360, "x", ref _ic3373[932]), ((V)((WY_1834 + 2D))));
Call(land_1901, V.Undef, ((V)((ToNum(GetC(fr_3360, "x", ref _ic3373[933])) - 20D))), ((V)((WY_1834 + 4D))));
{
double j_3386 = 0;
j_3386 = 0D;
while (true) {
if (!((j_3386 < 10D))) break;
double a2_3388 = 0;
double sp_3389 = 0;
a2_3388 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1886, V.Undef)) - 0.5) * 2.2));
sp_3389 = (140D + (ToNum(Call(Rq_1886, V.Undef)) * 160D));
Call(spawn_1898, V.Undef, Add(GetC(fr_3360, "x", ref _ic3373[934]), ((V)((FdLibm.Cos(a2_3388) * 10D)))), ((V)((WY_1834 - 4D))), ((V)((FdLibm.Cos(a2_3388) * sp_3389))), ((V)((FdLibm.Sin(a2_3388) * sp_3389))), ((V)((2.5 + (ToNum(Call(Rq_1886, V.Undef)) * 3D)))), ((V)(((WY_1834 - 6D) + (ToNum(Call(Rq_1886, V.Undef)) * 20D)))));
j_3386++;
}
}
}
dy_3369 = ((V)(((q_3385 < 0.14) ? ((34D * q_3385) / 0.14) : (34D * Max(0D, (1D - ((q_3385 - 0.14) / 0.22)))))));
if ((q_3385 < 0.36)) {
Object_assign(E_3367, Lit(ref _sh[165], _ln[165], ((V)(((q_3385 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3385 < 0.5)) {
Object_assign(E_3367, Lit(ref _sh[166], _ln[166], ((V)(((0.15 * (0.5 - q_3385)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3385 < 1.05)) {
Call(shakeOff_1949, V.Undef, fr_3360, ((V)((q_3385 - 0.5))), E_3367);
} else {
Call(laugh_1950, V.Undef, fr_3360, ((V)((q_3385 - 1.05))), E_3367, i_3361);
}
}
}
}
} else {
if ((u_3371 < 0.12)) {
Object_assign(E_3367, Lit(ref _sh[167], _ln[167], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3364))))));
} else {
if ((u_3371 < 0.6)) {
Object_assign(E_3367, Lit(ref _sh[168], _ln[168], ((V)((0.28 * Max(0D, (1D - ((u_3371 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3364)) * (1D - ((u_3371 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3371 * 20D)))))));
} else {
if ((u_3371 < 1.15)) {
Call(shakeOff_1949, V.Undef, fr_3360, ((V)((u_3371 - 0.6))), E_3367);
} else {
Call(laugh_1950, V.Undef, fr_3360, ((V)((u_3371 - 1.15))), E_3367, i_3361);
}
}
}
}
InvokeC(GetK(rings_1851, (GetC(fr_3360, "ri", ref _ic3373[935]) is var _t3390 && Truthy(_t3390) ? _t3390 : ((V)(1D)))), "setAttribute", ref _mc3391[431], ((V)("opacity")), ((V)((LtN(dy_3369, (-12D)) ? 0D : 0.85))));
} else {
double pw_3392 = 0;
E_3367 = Lit(ref _sh[169], _ln[169], ((V)(Max(0D, (1D - (Max(0D, (u_3371 - 2D)) * 0.3))))));
if (Truthy(BIG_1858)) {
double D2_3393 = 0;
double GU_3394 = 0;
D2_3393 = (ToNum(sd_3364) * 34D);
GU_3394 = Max(1.2, (((CD_1919 - CR1_1916) + 0.06) + 0.45));
if ((u_3371 < 0.35)) {
double a_3395 = 0;
double e_3396 = 0;
a_3395 = (u_3371 / 0.35);
e_3396 = (1D - ((1D - a_3395) * (1D - a_3395)));
dx_3368 = ((V)((D2_3393 * e_3396)));
dy_3369 = ((V)(((-26D) * FdLibm.Sin((a_3395 * System.Math.PI)))));
rot_3370 = ((V)(((ToNum(sd_3364) * 86D) * e_3396)));
Object_assign(E_3367, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3371 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3371 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3371 < GU_3394)) {
double q_3397 = 0;
q_3397 = (u_3371 - 0.35);
dx_3368 = ((V)(D2_3393));
rot_3370 = ((V)((ToNum(sd_3364) * (86D + ((7D * FdLibm.Exp(((-q_3397) * 9D))) * FdLibm.Cos((q_3397 * 30D)))))));
Object_assign(E_3367, Lit(ref _sh[171], _ln[171], ((V)(((q_3397 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3397 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3397 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3397 * 3D))))), ((V)(0.05))));
} else {
if ((u_3371 < (GU_3394 + 0.35))) {
double a_3398 = 0;
double e_3399 = 0;
a_3398 = ((u_3371 - GU_3394) / 0.35);
e_3399 = ((a_3398 * a_3398) * (3D - (2D * a_3398)));
dx_3368 = ((V)(D2_3393));
rot_3370 = ((V)(((ToNum(sd_3364) * 86D) * (1D - e_3399))));
dy_3369 = ((V)(((-20D) * FdLibm.Sin((a_3398 * System.Math.PI)))));
Object_assign(E_3367, Lit(ref _sh[172], _ln[172], ((V)(0.5)), ((V)((120D + (50D * a_3398)))), ((V)((120D + (50D * a_3398)))), ((V)(((a_3398 < 0.5) ? (-0.1) : (0.12 * (1D - a_3398)))))));
} else {
if ((u_3371 < (GU_3394 + 0.9))) {
dx_3368 = ((V)(D2_3393));
Call(shakeOff_1949, V.Undef, fr_3360, ((V)(((u_3371 - GU_3394) - 0.35))), E_3367);
} else {
dx_3368 = ((V)(D2_3393));
Call(laugh_1950, V.Undef, fr_3360, ((V)(((u_3371 - GU_3394) - 0.9))), E_3367, i_3361);
if (!(Truthy(GetC(fr_3360, "said", ref _ic3373[936])))) {
SetC(fr_3360, "said", ((V)(1D)), ref _ic3373[937]);
InvokeC(BIGs_1869, "say", ref _mc3391[432], Add(GetC(fr_3360, "x", ref _ic3373[938]), ((V)(D2_3393))), ((V)((ToNum(GetC(fr_3360, "y", ref _ic3373[939])) - 150D))), ((V)((Truthy(i_3361) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3360, "knock", ref _ic3373[940]))) {
double F_3400 = 0;
double D2_3401 = 0;
F_3400 = 0.5;
D2_3401 = (ToNum(sd_3364) * (20D + (40D * ToNum(k_1824))));
if ((u_3371 < F_3400)) {
double a_3402 = 0;
a_3402 = (u_3371 / F_3400);
dx_3368 = ((V)((D2_3401 * (1D - ((1D - a_3402) * (1D - a_3402))))));
dy_3369 = ((V)(((((-(30D + (30D * ToNum(k_1824)))) * 4D) * a_3402) * (1D - a_3402))));
rot_3370 = ((V)(((ToNum(sd_3364) * 22D) * FdLibm.Sin((a_3402 * System.Math.PI)))));
Object_assign(E_3367, Lit(ref _sh[173], _ln[173], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3371 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3371 * 35D)))))), ((V)(((ToNum(sd_3364) * 260D) * a_3402))), ((V)((-0.3)))));
} else {
double q_3403 = 0;
q_3403 = (u_3371 - F_3400);
dx_3368 = ((V)(D2_3401));
if ((q_3403 < 0.45)) {
Object_assign(E_3367, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3403) * 9D))) * FdLibm.Cos((q_3403 * 30D))) + 0.04))), ((V)(((ToNum(sd_3364) * 260D) * Max(0D, (1D - (q_3403 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3403 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3403 < 1D)) {
double g_3404 = 0;
g_3404 = (q_3403 - 0.45);
Object_assign(E_3367, ((g_3404 < 0.15) ? Lit(ref _sh[175], _ln[175], ((V)((1D - (g_3404 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3404 < 0.42) ? Lit(ref _sh[176], _ln[176], ((V)((20D * FdLibm.Sin((((g_3404 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[177], _ln[177], ((V)((0.18 * (1D - ((g_3404 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3403 < 1.55)) {
Call(shakeOff_1949, V.Undef, fr_3360, ((V)((q_3403 - 1D))), E_3367);
} else {
Call(laugh_1950, V.Undef, fr_3360, ((V)((q_3403 - 1.55))), E_3367, i_3361);
}
}
}
}
} else {
double D2_3405 = 0;
D2_3405 = (ToNum(sd_3364) * (10D + (14D * ToNum(k_1824))));
if ((u_3371 < 0.1)) {
dx_3368 = ((V)((((D2_3405 * 0.4) * u_3371) / 0.1)));
Object_assign(E_3367, Lit(ref _sh[178], _ln[178], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3364))))));
} else {
if ((u_3371 < 0.6)) {
double a_3406 = 0;
a_3406 = ((u_3371 - 0.1) / 0.5);
dx_3368 = ((V)((D2_3405 * (0.4 + (0.6 * (1D - ((1D - a_3406) * (1D - a_3406))))))));
Object_assign(E_3367, Lit(ref _sh[179], _ln[179], ((V)((8D * FdLibm.Sin((Min(1D, (a_3406 * 1.6)) * System.Math.PI))))), ((V)(((a_3406 < 0.3) ? (-0.12) : (0.1 * (1D - a_3406))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3364)) * (1D - a_3406)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3371 < 1.15)) {
dx_3368 = ((V)(D2_3405));
Call(shakeOff_1949, V.Undef, fr_3360, ((V)((u_3371 - 0.6))), E_3367);
} else {
dx_3368 = ((V)(D2_3405));
Call(laugh_1950, V.Undef, fr_3360, ((V)((u_3371 - 1.15))), E_3367, i_3361);
}
}
}
}
}
pw_3392 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3371 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1824))));
InvokeC(GetC(fr_3360, "pud", ref _ic3373[941]), "setAttribute", ref _mc3391[433], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_3392))))));
InvokeC(GetC(fr_3360, "pud", ref _ic3373[942]), "setAttribute", ref _mc3391[434], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_3392))))));
InvokeC(GetC(fr_3360, "pud", ref _ic3373[944]), "setAttribute", ref _mc3391[435], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_3360, "x", ref _ic3373[943]), ((V)((ToNum(dx_3368) * 0.5))))));
}
}
if (Truthy(((GetC(fr_3360, "wetOn", ref _ic3373[945]) is var _t3407 && !Truthy(_t3407) ? _t3407 : ((u_3371 >= 0D) ? V.True : V.False)) is var _t3408 && !Truthy(_t3408) ? _t3408 : ((CV_1880 < 1D) ? V.True : V.False)))) {
V w2_3409 = default;
w2_3409 = Call(cl_18, V.Undef, ((V)((u_3371 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3360, "slap", ref _ic3373[946]), "setAttribute", ref _mc3391[436], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3409))) * ((u_3371 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3360, "slap", ref _ic3373[949]), "setAttribute", ref _mc3391[437], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3360, "x", ref _ic3373[947]), dx_3368))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3360, "y", ref _ic3373[948]), dy_3369)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3409))))))).S(")").End())));
}
{
V PR_3410 = default;
PR_3410 = InvokeC(pre_1868, "friend", ref _mc3391[438], fr_3360, i_3361, t_3285, dt_3284);
if (Truthy(PR_3410)) {
V w_3411 = default;
V M_3412 = default;
w_3411 = GetC(PR_3410, "w", ref _ic3373[950]);
M_3412 = NewObj(0).V;
{
foreach (V _k3413 in ForInKeys(GetC(PR_3410, "E", ref _ic3373[951]))) {
V kk_3414 = default;
kk_3414 = _k3413;
SetK(M_3412, kk_3414, ((V)((ToNum(GetK(GetC(PR_3410, "E", ref _ic3373[952]), kk_3414)) * (1D - ToNum(w_3411))))));
}
}
{
foreach (V _k3415 in ForInKeys(E_3367)) {
V kk_3416 = default;
kk_3416 = _k3415;
SetK(M_3412, kk_3416, Add((GetK(M_3412, kk_3416) is var _t3417 && Truthy(_t3417) ? _t3417 : ((V)(0D))), ((V)((ToNum(GetK(E_3367, kk_3416)) * ToNum(w_3411))))));
}
}
E_3367 = M_3412;
dx_3368 = Call(lerp_19, V.Undef, GetC(PR_3410, "dx", ref _ic3373[953]), dx_3368, w_3411);
dy_3369 = Call(lerp_19, V.Undef, GetC(PR_3410, "dy", ref _ic3373[954]), dy_3369, w_3411);
rot_3370 = Call(lerp_19, V.Undef, GetC(PR_3410, "rot", ref _ic3373[955]), rot_3370, w_3411);
}
}
if (Truthy((BIGs_1869 is var _t3418 && !Truthy(_t3418) ? _t3418 : InvokeC(BIGs_1869, "own", ref _mc3391[439], fr_3360, t_3285)))) {
return default;
}
SetC(fr_3360, "dx", dx_3368, ref _ic3373[956]);
InvokeC(c_3363, "pose", ref _mc3391[440], E_3367);
InvokeC(c_3363, "rot", ref _mc3391[441], rot_3370, ((V)(50D)), ((V)(92D)));
InvokeC(c_3363, "set", ref _mc3391[442], Add(GetC(fr_3360, "x", ref _ic3373[957]), dx_3368), Add(GetC(fr_3360, "y", ref _ic3373[958]), dy_3369), GetC(fr_3360, "size", ref _ic3373[959]));
return default;
}, 2, "", true));
if (Truthy(((hit_1870 is var _t3419 && !Truthy(_t3419) ? _t3419 : (((ToNum(t_3285) - ToNum(hitAt_1863)) > Max(3300D, ((POP_1885 + ((CV_1880 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3420 && !Truthy(_t3420) ? _t3420 : (!(Truthy(GetC(st_829, "done", ref _ic3299[960]))) ? V.True : V.False)))) {
SetC(st_829, "done", ((V)(1D)), ref _ic3299[961]);
InvokeC(ctx_736, "finish", ref _mc3293[444], Lit(ref _sh[180], _ln[180], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1825))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_829, "top", ref _ic3299[962])))).S(" \u00b7 ").V(GetC(st_829, "boosts", ref _ic3299[963])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__849, V.Undef, dt_3284, t_3285);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_847 = Fn((V _self3421, int _argc3422, V dt_3428, V t_3429, V _a3426, V _a3427, V[] _rest3423) => {
MC[] _mc3444 = _mc;
IC[] _ic3441 = _ic;
V fly_3430 = default;
V fk_3431 = default;
V A_3432 = default;
V B_3433 = default;
Tup ct_3434 = default;
double sx_3435 = 0;
double sy_3436 = 0;
Tup cam_3437 = default;
V zz_3438 = default;
V tr_3439 = default;
V gv_3440 = default;
if (_self3421.IsNullish) _self3421 = GlobalV;
fly_3430 = (SEqS(GetC(st_829, "phase", ref _ic3441[964]), "fly") ? V.True : V.False);
fk_3431 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_829, "v", ref _ic3441[965])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_829, "z", Call(lerp_19, V.Undef, GetC(st_829, "z", ref _ic3441[966]), ((V)(((Z0_822 * (1D - (0.1 * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_829, "v", ref _ic3441[967])) - 40D) / 70D))), ((V)(0D)), ((V)(1D))))))) * (1D - ((0.09 * ToNum((GetC(st_829, "nk", ref _ic3441[968]) is var _t3442 && Truthy(_t3442) ? _t3442 : ((V)(0D))))) * Pow(ToNum((GetC(st_829, "nitro", ref _ic3441[969]) is var _t3443 && Truthy(_t3443) ? _t3443 : ((V)(0D)))), 0.7)))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3428)) * 6D)))))), ref _ic3441[970]);
SetC(st_829, "lc", ((V)(0D)), ref _ic3441[971]);
if (!(Truthy(fly_3430))) {
SetC(st_829, "sc", GetC(st_829, "s", ref _ic3441[972]), ref _ic3441[973]);
} else {
SetC(st_829, "sc", Call(lerp_19, V.Undef, GetC(st_829, "sc", ref _ic3441[974]), ((V)((LEN_47 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3428)) * 3D)))))), ref _ic3441[975]);
}
A_3432 = (Truthy(fly_3430) ? C0_818 : RIDE0_820);
B_3433 = (Truthy(fly_3430) ? C1_819 : RIDE1_821);
ct_3434 = new Tup(Call(lerp_19, V.Undef, GetI(A_3432, 0), GetI(B_3433, 0), fk_3431), Call(lerp_19, V.Undef, GetI(A_3432, 1), GetI(B_3433, 1), fk_3431));
SetC(st_829, "cx", Call(lerp_19, V.Undef, GetC(st_829, "cx", ref _ic3441[976]), ct_3434.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3428)) * 2.5)))))), ref _ic3441[977]);
SetC(st_829, "cy", Call(lerp_19, V.Undef, GetC(st_829, "cy", ref _ic3441[978]), ct_3434.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3428)) * 2.5)))))), ref _ic3441[979]);
sx_3435 = 0D;
sy_3436 = 0D;
if (GtN(GetC(st_829, "shake", ref _ic3441[980]), 0.2)) {
sx_3435 = (((ToNum(InvokeC(GV("Math", ref _ic3441[981]), "random", ref _mc3444[445])) - 0.5) * 2D) * ToNum(GetC(st_829, "shake", ref _ic3441[982])));
sy_3436 = (((ToNum(InvokeC(GV("Math", ref _ic3441[983]), "random", ref _mc3444[446])) - 0.5) * 2D) * ToNum(GetC(st_829, "shake", ref _ic3441[984])));
OpSetC(st_829, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3428)) * 7D)))), ref _ic3441[985]);
}
if (((SEqS(GetC(st_829, "phase", ref _ic3441[986]), "ride") || SEqS(GetC(st_829, "phase", ref _ic3441[987]), "ramp")) && GtN(GetC(st_829, "v", ref _ic3441[988]), 62D))) {
double a_3445 = 0;
a_3445 = (((ToNum(GetC(st_829, "v", ref _ic3441[989])) - 62D) / 45D) * 1.4);
sx_3435 = (sx_3435 + ((ToNum(InvokeC(GV("Math", ref _ic3441[990]), "random", ref _mc3444[447])) - 0.5) * a_3445));
sy_3436 = (sy_3436 + ((ToNum(InvokeC(GV("Math", ref _ic3441[991]), "random", ref _mc3444[448])) - 0.5) * a_3445));
}
SetC(st_829, "hc", Call(lerp_19, V.Undef, (GetC(st_829, "hc", ref _ic3441[992]) is var _t3446 && Truthy(_t3446) ? _t3446 : ((V)(0D))), ((V)((SEqS(GetC(st_829, "phase", ref _ic3441[994]), "ride") ? (0.7 * ToNum(GetC(st_829, "ha", ref _ic3441[993]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3428)) * 12D)))))), ref _ic3441[995]);
cam_3437 = CallT(Wp_29, V.Undef, GetC(st_829, "sc", ref _ic3441[996]), GetC(st_829, "lc", ref _ic3441[997]), Add(((V)((ToNum(Call(HS_62, V.Undef, GetC(st_829, "sc", ref _ic3441[998]))) - (0.15 * SH_50)))), GetC(st_829, "hc", ref _ic3441[999])));
SetC(st_829, "tx", ((V)((ToNum(Add(GetC(st_829, "cx", ref _ic3441[1000]), ((V)(sx_3435)))) - (ToNum(GetC(st_829, "z", ref _ic3441[1001])) * ToNum(cam_3437.Get(0)))))), ref _ic3441[1002]);
SetC(st_829, "ty", ((V)((ToNum(Add(GetC(st_829, "cy", ref _ic3441[1003]), ((V)(sy_3436)))) - (ToNum(GetC(st_829, "z", ref _ic3441[1004])) * ToNum(cam_3437.Get(1)))))), ref _ic3441[1005]);
zz_3438 = InvokeC(GetC(st_829, "z", ref _ic3441[1006]), "toFixed", ref _mc3444[449], ((V)(5D)));
tr_3439 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3438).S(" 0 0 ").V(zz_3438).S(" ").V(Call(r2_20, V.Undef, GetC(st_829, "tx", ref _ic3441[1007]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_829, "ty", ref _ic3441[1008]))).S(")").End()));
InvokeC(wB_748, "setAttribute", ref _mc3444[450], ((V)("transform")), tr_3439);
InvokeC(wF_757, "setAttribute", ref _mc3444[451], ((V)("transform")), tr_3439);
InvokeC(wL_743, "setAttribute", ref _mc3444[452], ((V)("transform")), tr_3439);
gv_3440 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_62, V.Undef, GetC(st_829, "sc", ref _ic3441[1009]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3440, GetC(st_829, "gv", ref _ic3441[1010]))) {
SetC(st_829, "gv", gv_3440, ref _ic3441[1011]);
SetC(GetC(skyR_747, "style", ref _ic3441[1012]), "display", ((V)((GeN(gv_3440, 1D) ? "none" : ""))), ref _ic3441[1013]);
InvokeC(skyR_747, "setAttribute", ref _mc3444[453], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3440))))));
SetC(GetC(wL_743, "style", ref _ic3441[1014]), "display", ((V)((LeN(gv_3440, 0D) ? "none" : ""))), ref _ic3441[1015]);
SetC(GetC(gLawnNear_762, "style", ref _ic3441[1016]), "display", ((V)((LeN(gv_3440, 0D) ? "none" : ""))), ref _ic3441[1017]);
InvokeC(gLawnNear_762, "setAttribute", ref _mc3444[454], ((V)("opacity")), gv_3440);
}
Call(ensure_790, V.Undef, GetC(st_829, "sc", ref _ic3441[1018]), GetC(st_829, "z", ref _ic3441[1019]));
Call(feed_798, V.Undef, GetC(st_829, "sc", ref _ic3441[1020]), GetC(st_829, "z", ref _ic3441[1021]));
return default;
}, 2, "camera", false);
place_848 = Fn((V _self3447, int _argc3448, V t_3454, V dt_3455, V _a3452, V _a3453, V[] _rest3449) => {
MC[] _mc3464 = _mc;
IC[] _ic3463 = _ic;
V gh_3456 = default;
V gp_3457 = default;
double air_3458 = 0;
V ride_3459 = default;
double bob_3460 = 0;
Tup p_3461 = default;
double nI_3462 = 0;
if (_self3447.IsNullish) _self3447 = GlobalV;
gh_3456 = (SEqS(GetC(st_829, "phase", ref _ic3463[1025]), "fly") ? (LtN(GetC(st_829, "s", ref _ic3463[1023]), LEN_47) ? Call(HS_62, V.Undef, GetC(st_829, "s", ref _ic3463[1022])) : ((V)(0D))) : Call(HS_62, V.Undef, GetC(st_829, "s", ref _ic3463[1024])));
gp_3457 = Call(Wp_29, V.Undef, GetC(st_829, "s", ref _ic3463[1026]), GetC(st_829, "l", ref _ic3463[1027]), gh_3456);
air_3458 = (ToNum(GetC(st_829, "h", ref _ic3463[1028])) - ToNum(gh_3456));
InvokeC(meSh_767, "setAttribute", ref _mc3464[455], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3457)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3463[1029])).S(")").End())));
InvokeC(meSh_767, "setAttribute", ref _mc3464[456], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3458 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_767, "setAttribute", ref _mc3464[457], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic3463[1030]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3458 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_769 = Add(CallT(Wp_29, V.Undef, GetC(st_829, "s", ref _ic3463[1031]), GetC(st_829, "l", ref _ic3463[1032]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3465 in new JsIter(stands_768)) {
V o_3466 = default;
o_3466 = _k3465;
V fr_3467 = default;
fr_3467 = (Gt(GetC(o_3466, "d", ref _ic3463[1033]), riderD_769) ? V.True : V.False);
if (!SEq(fr_3467, GetC(o_3466, "fr", ref _ic3463[1034]))) {
Call(sortIn_770, V.Undef, o_3466, fr_3467);
}
}
}
ride_3459 = ((SEqS(GetC(st_829, "phase", ref _ic3463[1035]), "ride") || SEqS(GetC(st_829, "phase", ref _ic3463[1036]), "ramp")) ? V.True : V.False);
bob_3460 = (Truthy((ride_3459 is var _t3468 && !Truthy(_t3468) ? _t3468 : (LeN(GetC(st_829, "ha", ref _ic3463[1038]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3454) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_829, "v", ref _ic3463[1037])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3461 = CallT(scr_830, V.Undef, GetC(st_829, "s", ref _ic3463[1039]), GetC(st_829, "l", ref _ic3463[1040]), GetC(st_829, "h", ref _ic3463[1041]));
InvokeC(me_817, "set", ref _mc3464[458], p_3461.Get(0), Add(p_3461.Get(1), ((V)(((5D + bob_3460) * ToNum(GetC(st_829, "z", ref _ic3463[1042])))))), ((V)((K_54 * ToNum(GetC(st_829, "z", ref _ic3463[1043]))))));
InvokeC(me_817, "rot", ref _mc3464[459], (SEqS(GetC(st_829, "phase", ref _ic3463[1051]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_829, "vh", ref _ic3463[1044]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_829, "phase", ref _ic3463[1050]), "ramp") ? (((-(ToNum(Call(HS_62, V.Undef, GetC(st_829, "s", ref _ic3463[1045]))) - SH_50)) / RH_49) * 16D) : (((SEqS(GetC(st_829, "phase", ref _ic3463[1047]), "ride") && GtN(GetC(st_829, "s", ref _ic3463[1048]), SD0_56)) && LtN(GetC(st_829, "s", ref _ic3463[1049]), DS1_61)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_829, "s", ref _ic3463[1046])) - SD0_56)) / (DS1_61 - SD0_56)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_829, "phase", ref _ic3463[1052]), "fly") && GeN(GetC(st_829, "lipV", ref _ic3463[1053]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3459 is var _t3469 && !Truthy(_t3469) ? _t3469 : (LeN(GetC(st_829, "ha", ref _ic3463[1054]), 1D) ? V.True : V.False)) is var _t3470 && !Truthy(_t3470) ? _t3470 : (GtN(GetC(st_829, "v", ref _ic3463[1055]), 42D) ? V.True : V.False)))) {
OpSetC(st_829, "trail", 1, dt_3455, ref _ic3463[1056]);
if (LeN(GetC(st_829, "trail", ref _ic3463[1057]), 0D)) {
Tup q_3471 = default;
SetC(st_829, "trail", ((V)((GtN(GetC(st_829, "v", ref _ic3463[1059]), 85D) ? 0.045 : (GtN(GetC(st_829, "v", ref _ic3463[1058]), 65D) ? 0.056 : 0.07)))), ref _ic3463[1060]);
q_3471 = CallT(scr_830, V.Undef, ((V)((ToNum(GetC(st_829, "s", ref _ic3463[1061])) - 14D))), GetC(st_829, "l", ref _ic3463[1062]), GetC(st_829, "h", ref _ic3463[1063]));
Invoke(ctx_736, "burst", q_3471.Get(0), ((V)((ToNum(q_3471.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_829, "v", ref _ic3463[1064]), 80D) ? 1D : 0D)) + (GtN((GetC(st_829, "nitro", ref _ic3463[1065]) is var _t3472 && Truthy(_t3472) ? _t3472 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[181], _ln[181], ((V)((60D + (ToNum(GetC(st_829, "v", ref _ic3463[1066])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
nI_3462 = (Truthy(ride_3459) ? (ToNum((GetC(st_829, "nitro", ref _ic3463[1067]) is var _t3473 && Truthy(_t3473) ? _t3473 : ((V)(0D)))) * ToNum((GetC(st_829, "nk", ref _ic3463[1068]) is var _t3474 && Truthy(_t3474) ? _t3474 : ((V)(0D))))) : 0D);
if ((nI_3462 > 0.02)) {
JsStrBuf d_3475 = null;
if (!(Truthy(GetC(st_829, "nS", ref _ic3463[1069])))) {
SetC(st_829, "nS", Arr(), ref _ic3463[1070]);
}
while (LtN(GetLen(GetC(st_829, "nS", ref _ic3463[1071])), 9D)) {
PushC(GetC(st_829, "nS", ref _ic3463[1076]), ref _mc3464[463], Lit(ref _sh[182], _ln[182], Add(Add(GetC(st_829, "s", ref _ic3463[1072]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3463[1073]), "random", ref _mc3464[460])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3463[1074]), "random", ref _mc3464[461])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3463[1075]), "random", ref _mc3464[462])) * 90D))))));
}
d_3475 = JsStrBuf.Local("");
{
foreach (V _k3476 in new JsIter(GetC(st_829, "nS", ref _ic3463[1077]))) {
V q_3477 = default;
q_3477 = _k3476;
Tup a_3478 = default;
Tup b_3479 = default;
OpSetC(q_3477, "s", 1, ((V)((((ToNum(GetC(st_829, "v", ref _ic3463[1078])) * KV_40) * 0.9) * ToNum(dt_3455)))), ref _ic3463[1079]);
if ((LtN(GetC(q_3477, "s", ref _ic3463[1080]), (ToNum(GetC(st_829, "s", ref _ic3463[1081])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3477, "l", ref _ic3463[1082])) - ToNum(GetC(st_829, "l", ref _ic3463[1083])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3477, "s", ref _ic3463[1084])) - ToNum(GetC(st_829, "s", ref _ic3463[1085])))) < 60D)))) {
SetC(q_3477, "s", Add(Add(GetC(st_829, "s", ref _ic3463[1086]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3463[1087]), "random", ref _mc3464[464])) * 450D)))), ref _ic3463[1088]);
SetC(q_3477, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3463[1089]), "random", ref _mc3464[465])) * 2D) - 1D) * 0.92))), ref _ic3463[1090]);
}
a_3478 = CallT(scr_830, V.Undef, GetC(q_3477, "s", ref _ic3463[1091]), GetC(q_3477, "l", ref _ic3463[1092]), Add(Call(HS_62, V.Undef, GetC(q_3477, "s", ref _ic3463[1093])), ((V)(1D))));
b_3479 = CallT(scr_830, V.Undef, Add(GetC(q_3477, "s", ref _ic3463[1094]), ((V)((ToNum(GetC(q_3477, "n", ref _ic3463[1095])) * (0.6 + nI_3462))))), GetC(q_3477, "l", ref _ic3463[1096]), Add(Call(HS_62, V.Undef, Add(GetC(q_3477, "s", ref _ic3463[1097]), GetC(q_3477, "n", ref _ic3463[1098]))), ((V)(1D))));
d_3475.S("M").V(Call(r2_20, V.Undef, a_3478.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3478.Get(1))).S("L").V(Call(r2_20, V.Undef, b_3479.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_3479.Get(1)));
}
}
InvokeC(nStreak_809, "setAttribute", ref _mc3464[466], ((V)("d")), ((V)(d_3475.Str)));
InvokeC(nStreak_809, "setAttribute", ref _mc3464[467], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3462 * 1.6)))))));
SetC(st_829, "nOn", ((V)(1D)), ref _ic3463[1099]);
} else {
if (Truthy(GetC(st_829, "nOn", ref _ic3463[1100]))) {
SetC(st_829, "nOn", ((V)(0D)), ref _ic3463[1101]);
InvokeC(nStreak_809, "setAttribute", ref _mc3464[468], ((V)("d")), ((V)("M0 0")));
InvokeC(nStreak_809, "setAttribute", ref _mc3464[469], ((V)("opacity")), ((V)(0D)));
}
}
if (Truthy((ride_3459 is var _t3480 && !Truthy(_t3480) ? _t3480 : (GtN(GetC(st_829, "boostT", ref _ic3463[1102]), 0D) ? V.True : V.False)))) {
OpSetC(st_829, "sparkT", 1, dt_3455, ref _ic3463[1103]);
if (LeN(GetC(st_829, "sparkT", ref _ic3463[1104]), 0D)) {
Tup q_3481 = default;
SetC(st_829, "sparkT", ((V)(0.05)), ref _ic3463[1105]);
q_3481 = CallT(scr_830, V.Undef, ((V)((ToNum(GetC(st_829, "s", ref _ic3463[1106])) - 10D))), GetC(st_829, "l", ref _ic3463[1107]), Add(GetC(st_829, "h", ref _ic3463[1108]), ((V)(20D))));
Invoke(ctx_736, "burst", q_3481.Get(0), q_3481.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[183], _ln[183], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__849 = Fn((V _self3482, int _argc3483, V dt_3489, V t_3490, V _a3487, V _a3488, V[] _rest3484) => {
MC[] _mc3498 = _mc;
IC[] _ic3497 = _ic;
V v_3491 = default;
V go_3492 = default;
V sk_3493 = default;
double spd_3494 = 0;
double n_3495 = 0;
Tup me0_3496 = default;
if (_self3482.IsNullish) _self3482 = GlobalV;
v_3491 = GetC(st_829, "v", ref _ic3497[1109]);
Call(meter_808, V.Undef, v_3491);
SetC(GetC(hud_766, "style", ref _ic3497[1111]), "opacity", ((V)((SEqS(GetC(st_829, "phase", ref _ic3497[1110]), "ready") ? 0D : 1D))), ref _ic3497[1112]);
if ((SEqS(GetC(st_829, "phase", ref _ic3497[1113]), "ride") || SEqS(GetC(st_829, "phase", ref _ic3497[1114]), "ramp"))) {
InvokeC(ctx_736, "timer", ref _mc3498[470], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_47 - ToNum(GetC(st_829, "s", ref _ic3497[1115]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_829, "phase", ref _ic3497[1116]), "ready") || SEqS(GetC(st_829, "phase", ref _ic3497[1117]), "pool"))) {
InvokeC(ctx_736, "timer", ref _mc3498[471], ((V)("")));
}
}
if (SEqS(GetC(st_829, "phase", ref _ic3497[1118]), "pool")) {
return default;
}
go_3492 = (((SEqS(GetC(st_829, "phase", ref _ic3497[1119]), "ride") || SEqS(GetC(st_829, "phase", ref _ic3497[1120]), "ramp")) || SEqS(GetC(st_829, "phase", ref _ic3497[1121]), "fly")) ? V.True : V.False);
sk_3493 = (Truthy(go_3492) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3491) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3494 = (((ToNum(v_3491) * KV_40) * ToNum(GetC(st_829, "z", ref _ic3497[1122]))) * 1.7);
n_3495 = Round((6D + (12D * ToNum(sk_3493))));
me0_3496 = CallT(scr_830, V.Undef, GetC(st_829, "s", ref _ic3497[1123]), GetC(st_829, "l", ref _ic3497[1124]), Add(GetC(st_829, "h", ref _ic3497[1125]), ((V)(30D))));
InvokeC(lines_811, "forEach", ref _mc3498[479], Fn((V _arrowThis3507, int _argc3499, V q_3505, V i_3506, V _a3503, V _a3504, V[] _rest3500) => {
MC[] _mc3511 = _mc;
IC[] _ic3510 = _ic;
V on_3508 = default;
double len_3509 = 0;
on_3508 = ((LtN(i_3506, n_3495) && GtN(sk_3493, 0D)) ? V.True : V.False);
OpSetC(q_3505, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3494) * ToNum(dt_3489)) * ToNum(GetC(q_3505, "n", ref _ic3510[1126]))))), ref _ic3510[1127]);
OpSetC(q_3505, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3494) * ToNum(dt_3489)) * ToNum(GetC(q_3505, "n", ref _ic3510[1128]))))), ref _ic3510[1129]);
if ((((LtN(GetC(q_3505, "x", ref _ic3510[1130]), (-120D)) || LtN(GetC(q_3505, "y", ref _ic3510[1131]), (-120D))) || Gt(GetC(q_3505, "x", ref _ic3510[1132]), Add(W_739, ((V)(200D))))) || Gt(GetC(q_3505, "y", ref _ic3510[1133]), Add(H_740, ((V)(200D)))))) {
if (Truthy(GetC(q_3505, "near", ref _ic3510[1134]))) {
SetC(q_3505, "x", Add(Add(me0_3496.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3510[1135]), "random", ref _mc3511[472])) * 160D)))), ref _ic3510[1136]);
SetC(q_3505, "y", ((V)(((ToNum(me0_3496.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3510[1137]), "random", ref _mc3511[473])) * 80D)))), ref _ic3510[1138]);
} else {
SetC(q_3505, "x", ((V)((ToNum(W_739) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3510[1139]), "random", ref _mc3511[474])) * 0.9))))), ref _ic3510[1140]);
SetC(q_3505, "y", ((V)((ToNum(H_740) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3510[1141]), "random", ref _mc3511[475])) * 1.05))))), ref _ic3510[1142]);
if (((Lt(GetC(q_3505, "x", ref _ic3510[1143]), W_739) && Lt(GetC(q_3505, "y", ref _ic3510[1144]), H_740)) && LtN(InvokeC(GV("Math", ref _ic3510[1145]), "random", ref _mc3511[476]), 0.6))) {
SetC(q_3505, "x", Add(W_739, ((V)(20D))), ref _ic3510[1146]);
}
}
}
len_3509 = ((24D + (120D * ToNum(sk_3493))) * ToNum(GetC(q_3505, "n", ref _ic3510[1147])));
InvokeC(GetC(q_3505, "e", ref _ic3510[1150]), "setAttribute", ref _mc3511[477], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3505, "x", ref _ic3510[1148]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3505, "y", ref _ic3510[1149]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3509))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3509))))).End())));
InvokeC(GetC(q_3505, "e", ref _ic3510[1152]), "setAttribute", ref _mc3511[478], ((V)("opacity")), (Truthy(on_3508) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3505, "near", ref _ic3510[1151])) ? 0.85 : 0.6) * ToNum(sk_3493))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3512 = default;
V NOTUBE_3513 = default;
mk0_3512 = GetC(ctx_736, "creature", ref _ic3514[1153]);
NOTUBE_3513 = Fn((V _arrowThis3522, int _argc3515, V I_3521, V _a3518, V _a3519, V _a3520, V[] _rest3516) => {
IC[] _ic3529 = _ic;
V D_3523 = default;
V SMf_3524 = default;
double RT_3525 = 0;
V kx_3526 = default;
double pawY_3527 = 0;
V last_3528 = default;
D_3523 = (I_3521 is var _t3530 && !Truthy(_t3530) ? _t3530 : GetC(I_3521, "D", ref _ic3529[1154]));
if (Truthy((((!(Truthy(D_3523)) || !(Truthy(GetC(D_3523, "arms", ref _ic3529[1155])))) ? V.True : V.False) is var _t3531 && Truthy(_t3531) ? _t3531 : GetC(D_3523, "wing", ref _ic3529[1156])))) {
return V.Null;
}
SMf_3524 = Fn((V _arrowThis3539, int _argc3532, V x_3538, V _a3535, V _a3536, V _a3537, V[] _rest3533) => {
x_3538 = ((V)(Max(0D, Min(1D, ToNum(x_3538)))));
return ((V)(((ToNum(x_3538) * ToNum(x_3538)) * (3D - (2D * ToNum(x_3538))))));
return default;
}, 1, "", true);
RT_3525 = 7.2;
kx_3526 = (Truthy(GetC(I_3521, "mapHand", ref _ic3529[1160])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3523, "arms", ref _ic3529[1157]), 0), "e", ref _ic3529[1158]), 0)))) / 18D)))) : (GetC(I_3521, "hkx", ref _ic3529[1159]) is var _t3540 && Truthy(_t3540) ? _t3540 : ((V)(1D))));
pawY_3527 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3523, "arms", ref _ic3529[1161]), 0), "e", ref _ic3529[1162]), 1), GetI(GetC(GetI(GetC(D_3523, "arms", ref _ic3529[1163]), 1), "e", ref _ic3529[1164]), 1))) / 2D);
last_3528 = NewObj(0).V;
return Fn((V _arrowThis3548, int _argc3541, V p_3547, V _a3544, V _a3545, V _a3546, V[] _rest3542) => {
MC[] _mc3561 = _mc;
IC[] _ic3550 = _ic;
V LP_3549 = default;
if (Truthy((GetC(I_3521, "E", ref _ic3550[1165]) is var _t3551 && !Truthy(_t3551) ? _t3551 : GetC(GetC(I_3521, "E", ref _ic3550[1166]), "armT", ref _ic3550[1167])))) {
InvokeC(GetC(GetC(I_3521, "E", ref _ic3550[1172]), "armT", ref _ic3550[1173]), "forEach", ref _mc3561[480], Fn((V _arrowThis3559, int _argc3552, V e_3558, V _a3555, V _a3556, V _a3557, V[] _rest3553) => {
IC[] _ic3560 = _ic;
if (!SEqS(GetC(GetC(e_3558, "style", ref _ic3560[1168]), "display", ref _ic3560[1169]), "none")) {
SetC(GetC(e_3558, "style", ref _ic3560[1170]), "display", ((V)("none")), ref _ic3560[1171]);
}
return default;
}, 1, "", true));
}
p_3547 = Object_assign(NewObj(0).V, (p_3547 is var _t3562 && Truthy(_t3562) ? _t3562 : NewObj(0).V));
LP_3549 = (GetC(I_3521, "lastP", ref _ic3550[1174]) is var _t3563 && Truthy(_t3563) ? _t3563 : NewObj(0).V);
InvokeC(GetC(D_3523, "arms", ref _ic3550[1187]), "forEach", ref _mc3561[482], Fn((V _arrowThis3571, int _argc3564, V a_3570, V _a3567, V _a3568, V _a3569, V[] _rest3565) => {
MC[] _mc3602 = _mc;
IC[] _ic3592 = _ic;
V Lf_3572 = default;
V kA_3573 = default;
V kX_3574 = default;
V kY_3575 = default;
double av_3576 = 0;
double wr_3577 = 0;
double ang_3578 = 0;
double cs_3579 = 0;
double sn_3580 = 0;
V px_3581 = default;
V py_3582 = default;
double vx_3583 = 0;
double vy_3584 = 0;
double cx_3585 = 0;
V cy_3586 = default;
double sx_3587 = 0;
V sy_3588 = default;
double dx_3589 = 0;
double dy_3590 = 0;
double L_3591 = 0;
Lf_3572 = (LtN(GetC(a_3570, "side", ref _ic3592[1175]), 0D) ? V.True : V.False);
kA_3573 = ((V)((Truthy(Lf_3572) ? "armL" : "armR")));
kX_3574 = ((V)((Truthy(Lf_3572) ? "hLx" : "hRx")));
kY_3575 = ((V)((Truthy(Lf_3572) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3547, kX_3574) is var _t3593 && Truthy(_t3593) ? _t3593 : GetK(p_3547, kY_3575)))) {
return default;
}
av_3576 = (ToNum(Add((GetK(p_3547, kA_3573) is var _t3594 && Truthy(_t3594) ? _t3594 : ((V)(0D))), (GetK(LP_3549, kA_3573) is var _t3595 && Truthy(_t3595) ? _t3595 : ((V)(0D))))) - ToNum((GetK(last_3528, kA_3573) is var _t3596 && Truthy(_t3596) ? _t3596 : ((V)(0D)))));
wr_3577 = H3597((System.Math.Abs(av_3576) / 45D));
ang_3578 = ((((Truthy(Lf_3572) ? av_3576 : (-av_3576)) + (((Truthy(Lf_3572) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3570, "e", ref _ic3592[1176]), 4))) * wr_3577)) * System.Math.PI) / 180D);
cs_3579 = FdLibm.Cos(ang_3578);
sn_3580 = FdLibm.Sin(ang_3578);
px_3581 = GetI(GetC(a_3570, "pivot", ref _ic3592[1177]), 0);
py_3582 = GetI(GetC(a_3570, "pivot", ref _ic3592[1178]), 1);
vx_3583 = (ToNum(GetI(GetC(a_3570, "e", ref _ic3592[1179]), 0)) - ToNum(px_3581));
vy_3584 = (ToNum(GetI(GetC(a_3570, "e", ref _ic3592[1180]), 1)) - ToNum(py_3582));
cx_3585 = (((ToNum(Add(px_3581, ((V)((vx_3583 * cs_3579))))) - (vy_3584 * sn_3580)) + (ToNum((GetC(I_3521, "ed", ref _ic3592[1181]) is var _t3598 && Truthy(_t3598) ? _t3598 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3521, "mapHand", ref _ic3592[1183])) ? ((ToNum(GetC(a_3570, "side", ref _ic3592[1182])) * 7D) * wr_3577) : 0D));
cy_3586 = Add(Add(py_3582, ((V)((vx_3583 * sn_3580)))), ((V)((vy_3584 * cs_3579))));
sx_3587 = (ToNum(px_3581) - (ToNum(GetC(a_3570, "side", ref _ic3592[1184])) * 1.2));
sy_3588 = Add(py_3582, ((V)(1.5)));
dx_3589 = (cx_3585 - sx_3587);
dy_3590 = (ToNum(cy_3586) - ToNum(sy_3588));
L_3591 = Hypot(dx_3589, dy_3590);
if ((L_3591 > RT_3525)) {
double f_3599 = 0;
double ox_3600 = 0;
double oy_3601 = 0;
f_3599 = (RT_3525 / L_3591);
ox_3600 = ((sx_3587 + (dx_3589 * f_3599)) - cx_3585);
oy_3601 = (ToNum(Add(sy_3588, ((V)((dy_3590 * f_3599))))) - ToNum(cy_3586));
SetK(p_3547, kX_3574, ((V)((ox_3600 / ToNum(kx_3526)))));
SetK(p_3547, kY_3575, ((V)((Truthy((GetC(I_3521, "mapHand", ref _ic3592[1185]) is var _t3603 && !Truthy(_t3603) ? _t3603 : GetC(I_3521, "toM", ref _ic3592[1186]))) ? (ToNum(GetI(InvokeC(I_3521, "toM", ref _mc3602[481], ((V)(0D)), ((V)((pawY_3527 + oy_3601)))), 1)) - 76D) : oy_3601))));
}
return default;
}, 1, "", true));
last_3528 = Lit(ref _sh[184], _ln[184], (GetC(p_3547, "armL", ref _ic3550[1188]) is var _t3604 && Truthy(_t3604) ? _t3604 : ((V)(0D))), (GetC(p_3547, "armR", ref _ic3550[1189]) is var _t3605 && Truthy(_t3605) ? _t3605 : ((V)(0D))));
return p_3547;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_736, "creature", Fn((V _arrowThis3614, int _argc3606, V k_3612, V o_3613, V _a3610, V _a3611, V[] _rest3607) => {
MC[] _mc3616 = _mc;
IC[] _ic3617 = _ic;
V c_3615 = default;
c_3615 = InvokeC(mk0_3512, "call", ref _mc3616[483], ctx_736, k_3612, o_3613);
if (Truthy(((GetC(c_3615, "I", ref _ic3617[1190]) is var _t3618 && !Truthy(_t3618) ? _t3618 : GetC(GetC(c_3615, "I", ref _ic3617[1191]), "D", ref _ic3617[1192])) is var _t3619 && !Truthy(_t3619) ? _t3619 : GetC(GetC(GetC(c_3615, "I", ref _ic3617[1193]), "D", ref _ic3617[1194]), "wing", ref _ic3617[1195])))) {
V p0_3620 = default;
double ph_3621 = 0;
p0_3620 = InvokeC(GetC(c_3615, "pose", ref _ic3617[1196]), "bind", ref _mc3616[484], c_3615);
ph_3621 = (ToNum(InvokeC(GV("Math", ref _ic3617[1197]), "random", ref _mc3616[485])) * 6D);
SetC(c_3615, "pose", Fn((V _arrowThis3629, int _argc3622, V p_3628, V _a3625, V _a3626, V _a3627, V[] _rest3623) => {
MC[] _mc3633 = _mc;
IC[] _ic3630 = _ic;
if (Truthy((p_3628 is var _t3631 && !Truthy(_t3631) ? _t3631 : ((GtN(GetC(p_3628, "armL", ref _ic3630[1198]), 115D) || GtN(GetC(p_3628, "armR", ref _ic3630[1199]), 115D)) ? V.True : V.False)))) {
double f_3632 = 0;
f_3632 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3630[1200]), "now", ref _mc3633[486])) / 1000D) * 26D) + ph_3621))));
p_3628 = Object_assign(NewObj(0).V, p_3628);
if (GtN(GetC(p_3628, "armL", ref _ic3630[1201]), 115D)) {
SetC(p_3628, "armL", ((V)(f_3632)), ref _ic3630[1202]);
}
if (GtN(GetC(p_3628, "armR", ref _ic3630[1203]), 115D)) {
SetC(p_3628, "armR", ((V)(f_3632)), ref _ic3630[1204]);
}
}
return Call(p0_3620, V.Undef, p_3628);
return default;
}, 1, "", true), ref _ic3617[1205]);
} else {
V NT_3634 = default;
NT_3634 = (Truthy(GetC(c_3615, "I", ref _ic3617[1207])) ? Call(NOTUBE_3513, V.Undef, GetC(c_3615, "I", ref _ic3617[1206])) : V.Null);
if (Truthy(NT_3634)) {
V p0_3635 = default;
p0_3635 = InvokeC(GetC(c_3615, "pose", ref _ic3617[1208]), "bind", ref _mc3616[487], c_3615);
SetC(c_3615, "pose", Fn((V _arrowThis3643, int _argc3636, V p_3642, V _a3639, V _a3640, V _a3641, V[] _rest3637) => {
return Call(p0_3635, V.Undef, Call(NT_3634, V.Undef, p_3642));
}, 1, "", true), ref _ic3617[1209]);
if (Truthy((GetC(GetC(c_3615, "I", ref _ic3617[1210]), "E", ref _ic3617[1211]) is var _t3644 && !Truthy(_t3644) ? _t3644 : GetC(GetC(GetC(c_3615, "I", ref _ic3617[1212]), "E", ref _ic3617[1213]), "armT", ref _ic3617[1214])))) {
InvokeC(GetC(GetC(GetC(c_3615, "I", ref _ic3617[1217]), "E", ref _ic3617[1218]), "armT", ref _ic3617[1219]), "forEach", ref _mc3616[488], Fn((V _arrowThis3652, int _argc3645, V e_3651, V _a3648, V _a3649, V _a3650, V[] _rest3646) => {
IC[] _ic3653 = _ic;
return SetC(GetC(e_3651, "style", ref _ic3653[1215]), "display", ((V)("none")), ref _ic3653[1216]);
}, 1, "", true));
}
}
}
return c_3615;
return default;
}, 2, "", true), ref _ic3514[1220]);
}
{ V _t3654 = ctx_736;
if (_t3654.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3654));
{ V _t3655 = Get(_t3654, "bg");
bg_737 = _t3655; }
{ V _t3656 = Get(_t3654, "fg");
fg_738 = _t3656; }
{ V _t3657 = Get(_t3654, "W");
W_739 = _t3657; }
{ V _t3658 = Get(_t3654, "H");
H_740 = _t3658; } }
Call(css_87, V.Undef);
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3514[1221]), "_opt", ref _ic3514[1222]) is var _t3659 && Truthy(_t3659) ? _t3659 : ((V)("orange")));
// (Unity, 2026-12-13, the user: "in the game we will have an option to choose how long we want the sled run to be";
// hand-edited here, as the zip's yg-slide.js isn't in the repo: see UNITY_LEFT.md "The slide's run lengths" for the same
// change in the JS) the run's length: G._len, the length picked on the sheet (yard-host.js lens(): 1,500 / 2,300 /
// 3,100 m, 14.4 px a metre), else 43,200 as before; the end ramp and the sections with it. Set as the game is made and in
// reset() (start runs it again: a length picked on the sheet)
{ V ln_ = Get(Get(ctx_736, "G"), "_len"); LEN_47 = Truthy(ln_) ? ToNum(ln_) : 43200D; double f_ = LEN_47 / 43200D;
RS_48 = (LEN_47 - 370D); SECT_58 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)(7400D * f_)), ((V)("garden"))), Arr(((V)(16500D * f_)), ((V)("farm"))), Arr(((V)(26000D * f_)), ((V)("sprinkle"))), Arr(((V)(35000D * f_)), ((V)("final")))); }
slideBg_742 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[185], _ln[185], ((V)((-20D))), ((V)((-20D))), Add(W_739, ((V)(40D))), Add(H_740, ((V)(40D))), ((V)("#84c35b"))), bg_737);
wL_743 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_737);
gMow_744 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawn_745 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
gLawnFar_746 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_743);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_737), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3514[1223]);
{
JsStrBuf m_3660 = null;
m_3660 = JsStrBuf.Local("");
{
double s_3661 = 0;
s_3661 = (-3000D);
while (true) {
if (!((s_3661 < (44640D + 3000D)))) break;   // (Unity, 2026-12-13: the longest run's (3,100 m), drawn once at make: the length can change before the run)
m_3660.V(Call(quad_33, V.Undef, ((V)(s_3661)), ((V)((s_3661 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3661 = (s_3661 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)(m_3660.Str)), ((V)("#8ec866"))), gMow_744);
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
meSh_767 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[190], _ln[190], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3514[1224])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3514[1225])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_754);
stands_768 = Arr();
riderD_769 = ((V)(0D));
chunks_773 = New(GV("Map", ref _ic3514[1226]));
Lp_774 = Fn((V _arrowThis3669, int _argc3663, V px_996, V _a3666, V _a3667, V _a3668, V[] _rest3664) => {
return ((V)((ToNum(px_996) / 52D)));
}, 1, "", true);
post_775 = Fn((V _arrowThis3682, int _argc3670, V L_3676, V s_3677, V l_3678, V h0_3679, V[] _rest3671) => {
IC[] _ic3683 = _ic;
V h1_3680 = default;
V w_3681 = default;
h1_3680 = (_argc3670 > 4 ? _rest3671[0] : V.Undef);
w_3681 = (_argc3670 > 5 ? _rest3671[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3677, l_3678, h0_3679))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3677, l_3678, h1_3680))).S("\" stroke=\"").V(GetC(L_3676, "postD", ref _ic3683[1227])).S("\" stroke-width=\"").V(Add((w_3681 is var _t3684 && Truthy(_t3684) ? _t3684 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3677, l_3678, h0_3679))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3677, l_3678, h1_3680))).S("\" stroke=\"").V(GetC(L_3676, "post", ref _ic3683[1228])).S("\" stroke-width=\"").V((w_3681 is var _t3685 && Truthy(_t3685) ? _t3685 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_776 = Fn((V _arrowThis3694, int _argc3686, V a_3692, V b_3693, V _a3690, V _a3691, V[] _rest3687) => {
MC[] _mc3698 = _mc;
V o_3695 = default;
V s_3696 = default;
o_3695 = Arr();
s_3696 = a_3692;
while (Lt(s_3696, b_3693)) {
double e_3697 = 0;
e_3697 = Min(ToNum(b_3693), ToNum(((LtN(s_3696, (DS1_61 + 20D)) || GtN(s_3696, (RS_48 - 20D))) ? Add(s_3696, ((V)(24D))) : b_3693)));
PushC(o_3695, ref _mc3698[489], Arr(s_3696, ((V)(e_3697))));
s_3696 = ((V)(e_3697));
}
return o_3695;
return default;
}, 2, "", true);
qh_777 = Fn((V _arrowThis3710, int _argc3699, V a_3705, V b_3706, V l0_3707, V l1_3708, V[] _rest3700) => {
MC[] _mc3723 = _mc;
V dh_3709 = default;
dh_3709 = (_argc3699 > 4 ? _rest3700[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3705, b_3706), "map", ref _mc3723[490], Fn((V _arrowThis3722, int _argc3711, V _a3713, V _a3714, V _a3715, V _a3716, V[] _rest3712) => {
V x_3719 = default;
V y_3721 = default;
{ V _t3717 = ListOf(_a3713);
{ V _t3718 = GetIdx(_t3717, 0D);
x_3719 = _t3718; }
{ V _t3720 = GetIdx(_t3717, 1D);
y_3721 = _t3720; }
}
return Call(quad_33, V.Undef, x_3719, y_3721, l0_3707, l1_3708, Add(Call(HS_62, V.Undef, x_3719), dh_3709), Add(Call(HS_62, V.Undef, y_3721), dh_3709));
}, 1, "", true)), "join", ref _mc3723[491], ((V)("")));
}, 5, "", true);
strip_778 = Fn((V _arrowThis3735, int _argc3724, V a_3730, V b_3731, V l_3732, V h0_3733, V[] _rest3725) => {
MC[] _mc3748 = _mc;
V h1_3734 = default;
h1_3734 = (_argc3724 > 4 ? _rest3725[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_776, V.Undef, a_3730, b_3731), "map", ref _mc3748[492], Fn((V _arrowThis3747, int _argc3736, V _a3738, V _a3739, V _a3740, V _a3741, V[] _rest3737) => {
V x_3744 = default;
V y_3746 = default;
{ V _t3742 = ListOf(_a3738);
{ V _t3743 = GetIdx(_t3742, 0D);
x_3744 = _t3743; }
{ V _t3745 = GetIdx(_t3742, 1D);
y_3746 = _t3745; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3744, l_3732, Add(Call(HS_62, V.Undef, x_3744), h0_3733)), Call(Wp_29, V.Undef, y_3746, l_3732, Add(Call(HS_62, V.Undef, y_3746), h0_3733)), Call(Wp_29, V.Undef, y_3746, l_3732, Add(Call(HS_62, V.Undef, y_3746), h1_3734)), Call(Wp_29, V.Undef, x_3744, l_3732, Add(Call(HS_62, V.Undef, x_3744), h1_3734))));
}, 1, "", true)), "join", ref _mc3748[493], ((V)("")));
}, 5, "", true);
SHL_780 = new Tup(((V)((-3.05))), ((V)((-1.05))));
edge2_781 = Fn((V _arrowThis3759, int _argc3749, V a_3755, V b_3756, V l_3757, V dh_3758, V[] _rest3750) => {
MC[] _mc3772 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3755, l_3757, Add(Call(HS_62, V.Undef, a_3755), dh_3758)))).V(InvokeC(InvokeC(Call(spans_776, V.Undef, a_3755, b_3756), "map", ref _mc3772[494], Fn((V _arrowThis3771, int _argc3760, V _a3762, V _a3763, V _a3764, V _a3765, V[] _rest3761) => {
V x_3768 = default;
V y_3770 = default;
{ V _t3766 = ListOf(_a3762);
{ V _t3767 = GetIdx(_t3766, 0D);
x_3768 = _t3767; }
{ V _t3769 = GetIdx(_t3766, 1D);
y_3770 = _t3769; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3770, l_3757, Add(Call(HS_62, V.Undef, y_3770), dh_3758)))).End()));
}, 1, "", true)), "join", ref _mc3772[495], ((V)("")))).End()));
}, 4, "", true);
shadow_782 = Fn((V _arrowThis3781, int _argc3773, V a_3779, V b_3780, V _a3777, V _a3778, V[] _rest3774) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3779, b_3780, ((V)((ToNum(SHL_780.Get(0)) - 0.12))), Add(SHL_780.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3779, b_3780, SHL_780.Get(0), SHL_780.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_783 = Fn((V _arrowThis3790, int _argc3782, V a_3788, V b_3789, V _a3786, V _a3787, V[] _rest3783) => {
IC[] _ic3792 = _ic;
V L_3791 = default;
L_3791 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3788, b_3789, ((V)(1D)), ((V)(0D)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3791, "face", ref _ic3792[1229])).S("\"/><path d=\"").V(Call(qh_777, V.Undef, a_3788, b_3789, ((V)(1D)), ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3791, "top", ref _ic3792[1230])).S("\" stroke=\"").V(GetC(L_3791, "side", ref _ic3792[1231])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3791, "ol", ref _ic3792[1234])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_781, V.Undef, a_3788, b_3789, ((V)(1.12)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3791, "ol", ref _ic3792[1232])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_781, V.Undef, a_3788, b_3789, ((V)(1D)), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3791, "rim", ref _ic3792[1233])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_784 = Fn((V _arrowThis3801, int _argc3793, V a_3799, V b_3800, V _a3797, V _a3798, V[] _rest3794) => {
IC[] _ic3803 = _ic;
V L_3802 = default;
L_3802 = GetK(LOOK_66, look_741);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_778, V.Undef, a_3799, b_3800, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3802, "side", ref _ic3803[1235])).S("\"/><path d=\"").V(Call(strip_778, V.Undef, a_3799, b_3800, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3802, "under", ref _ic3803[1236]) is var _t3804 && Truthy(_t3804) ? _t3804 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3802, "under", ref _ic3803[1237])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_777, V.Undef, a_3799, b_3800, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"").V(GetC(L_3802, "top", ref _ic3803[1238])).S("\" stroke=\"").V(GetC(L_3802, "side", ref _ic3803[1239])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3802, "ol", ref _ic3803[1242])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_781, V.Undef, a_3799, b_3800, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_781, V.Undef, a_3799, b_3800, ((V)((-1.12))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3802, "ol", ref _ic3803[1240])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_781, V.Undef, a_3799, b_3800, ((V)((-1D))), ((V)(WH_51)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3802, "rim", ref _ic3803[1241])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_786 = Fn((V _arrowThis3814, int _argc3805, V par_3811, V el_3812, V i_3813, V _a3810, V[] _rest3806) => {
MC[] _mc3819 = _mc;
IC[] _ic3816 = _ic;
V @ref_3815 = default;
SetC(el_3812, "_i", i_3813, ref _ic3816[1243]);
@ref_3815 = V.Null;
{
V c_3817 = default;
c_3817 = GetC(par_3811, "firstChild", ref _ic3816[1244]);
while (true) {
if (!(Truthy(c_3817))) break;
if (Gt(GetC(c_3817, "_i", ref _ic3816[1245]), i_3813)) {
@ref_3815 = c_3817;
break;
}
c_3817 = GetC(c_3817, "nextSibling", ref _ic3816[1246]);
}
}
InvokeC(par_3811, "insertBefore", ref _mc3819[496], el_3812, @ref_3815);
return el_3812;
return default;
}, 3, "", true);
cloud_787 = Fn((V _arrowThis3828, int _argc3820, V k_3826, V @base_3827, V _a3824, V _a3825, V[] _rest3821) => {
MC[] _mc3843 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3826)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3827).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3843[497], Fn((V _arrowThis3842, int _argc3829, V _a3831, V _a3832, V _a3833, V _a3834, V[] _rest3830) => {
V x_3837 = default;
V y_3839 = default;
V r_3841 = default;
{ V _t3835 = ListOf(_a3831);
{ V _t3836 = GetIdx(_t3835, 0D);
x_3837 = _t3836; }
{ V _t3838 = GetIdx(_t3835, 1D);
y_3839 = _t3838; }
{ V _t3840 = GetIdx(_t3835, 2D);
r_3841 = _t3840; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3837).S("\" cy=\"").V(y_3839).S("\" r=\"").V(r_3841).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3843[498], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_792 = Arr();
nextI_793 = 0D;
alive_794 = Arr();
sp_799 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[191], _ln[191], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_740) - 58D)).S(")").End()))), hud_766);
// (Unity, 2026-12-14, the user: the sled's speed meter "match the style and texture" of the crib games' HUDs: the hub's
// wooden plaque (SdArt.Plaque: its 3 lip, rim, face and shine) in place of the white card; brown ink, the chip ringed white)
SetC(Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[197], _ln[197], ((V)("translate(0 0)"))), sp_799), "innerHTML", ((V)("<defs><linearGradient id=\"ygsW1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(248,220,174)\"/><stop offset=\"0.5\" stop-color=\"rgb(217,160,102)\"/><stop offset=\"1\" stop-color=\"rgb(168,110,58)\"/></linearGradient><linearGradient id=\"ygsW2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"rgb(242,204,152)\"/><stop offset=\"0.5\" stop-color=\"rgb(222,170,112)\"/><stop offset=\"1\" stop-color=\"rgb(196,140,82)\"/></linearGradient></defs><rect x=\"-52\" y=\"-47\" width=\"104\" height=\"72\" rx=\"24\" fill=\"#6b4426\"/><rect x=\"-52\" y=\"-50\" width=\"104\" height=\"72\" rx=\"24\" fill=\"url(#ygsW1)\" stroke=\"#6b4426\" stroke-width=\"1.5\"/><rect x=\"-48.5\" y=\"-46.5\" width=\"97\" height=\"65\" rx=\"20.5\" fill=\"url(#ygsW2)\"/><rect x=\"-34\" y=\"-46.5\" width=\"68\" height=\"1.5\" fill=\"#ffffff\" opacity=\"0.55\"/>")), ref _ic3514[1426]);
ARC_800 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_801 = (System.Math.PI * 36D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[193], _ln[193], ARC_800, ((V)("none")), ((V)("rgba(91,52,24,0.28)")), ((V)(9D)), ((V)("round"))), sp_799);
spArc_802 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[194], _ln[194], ARC_800, ((V)("none")), ((V)("#5cc87a")), ((V)(9D)), ((V)("round")), ((V)("0 999"))), sp_799);
spTx_803 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[195], _ln[195], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#5b3418"))), sp_799);
SetC(spTx_803, "textContent", ((V)("0")), ref _ic3514[1247]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[196], _ln[196], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#7a4a22")), ((V)(1D))), sp_799), "textContent", ((V)("KM/H")), ref _ic3514[1248]);
tierG_804 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[197], _ln[197], ((V)("translate(0 36)"))), sp_799);
tierR_805 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[198], _ln[198], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#5fb8ff")), ((V)("#ffffff")), ((V)(2D))), tierG_804);
tierTx_806 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[199], _ln[199], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), tierG_804);
spK_807 = (-1D);
nStreak_809 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[200], _ln[200], ((V)("M0 0")), ((V)("#ffffff")), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_765);
NLINES_810 = 0D;
lines_811 = Arr();
{
double i_3844 = 0;
i_3844 = 0D;
while (true) {
if (!((i_3844 < NLINES_810))) break;
PushC(lines_811, ref _mc3846[502], Lit(ref _sh[202], _ln[202], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[201], _ln[201], ((V)("#ffffff")), ((V)((NumTruthy((i_3844 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_765), ((V)((ToNum(InvokeC(GV("Math", ref _ic3514[1249]), "random", ref _mc3846[499])) * ToNum(W_739)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3514[1250]), "random", ref _mc3846[500])) * ToNum(H_740)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3514[1251]), "random", ref _mc3846[501])) * 0.8)))), ((i_3844 < 6D) ? V.True : V.False)));
i_3844++;
}
}
flash_812 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[203], _ln[203], ((V)((-10D))), ((V)((-10D))), Add(W_739, ((V)(20D))), Add(H_740, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_738);
AU_813 = V.Null;
me_817 = InvokeC(ctx_736, "creature", ref _mc3846[503], GetC(ctx_736, "playerKey", ref _ic3514[1252]), Lit(ref _sh[204], _ln[204], ((V)(58D))));
InvokeC(me_817, "depth", ref _mc3846[504], ((V)(0D)));
C0_818 = Arr(((V)(165D)), ((V)(135D)));
C1_819 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_820 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_821 = Arr(((V)(198D)), ((V)(152D)));
Z0_822 = 0.9;
tNow_823 = ((V)(0D));
friends_824 = V.Null;
pool_825 = V.Null;
dive_826 = V.Null;
WINGED_827 = (!(!(Truthy(((GetC(me_817, "I", ref _ic3514[1253]) is var _t3847 && !Truthy(_t3847) ? _t3847 : GetC(GetC(me_817, "I", ref _ic3514[1254]), "D", ref _ic3514[1255])) is var _t3848 && !Truthy(_t3848) ? _t3848 : GetC(GetC(GetC(me_817, "I", ref _ic3514[1256]), "D", ref _ic3514[1257]), "wing", ref _ic3514[1258]))))) ? V.True : V.False);
HUP_828 = Fn((V _arrowThis3856, int _argc3849, V q_3855, V _a3852, V _a3853, V _a3854, V[] _rest3850) => {
return (Truthy(WINGED_827) ? Lit(ref _sh[205], _ln[205], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3855) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3855) * 26D))))))) : Lit(ref _sh[206], _ln[206], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3855) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3855) * 13D) + 0.6))))))));
}, 1, "", true);
st_829 = Lit(ref _sh[207], _ln[207], ((V)(0D)), ((V)("ready")), ((V)(ST0_57)), ((V)(0D)), ((V)(0D)), Call(HS_62, V.Undef, ((V)(ST0_57))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_822)), ((V)(0D)), ((V)(ST0_57)), GetI(RIDE0_820, 0), GetI(RIDE0_820, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_830 = FnTup((V _arrowThis3866, int _argc3857, V s_3863, V l_3864, V h_3865, V _a3862, V[] _rest3858) => {
IC[] _ic3868 = _ic;
Tup p_3867 = default;
p_3867 = CallT(Wp_29, V.Undef, s_3863, l_3864, h_3865);
return new Tup(Add(GetC(st_829, "tx", ref _ic3868[1259]), ((V)((ToNum(GetC(st_829, "z", ref _ic3868[1260])) * ToNum(p_3867.Get(0)))))), Add(GetC(st_829, "ty", ref _ic3868[1261]), ((V)((ToNum(GetC(st_829, "z", ref _ic3868[1262])) * ToNum(p_3867.Get(1)))))));
return default;
}, 3, "", true);
pad_831 = V.Null;
drag_835 = V.Null;
api_836 = NewObj(15).Put("option", Fn((V _self3869, int _argc3870, V id_3876, V _a3873, V _a3874, V _a3875, V[] _rest3871) => {
MC[] _mc3878 = _mc;
if (_self3869.IsNullish) _self3869 = GlobalV;
look_741 = id_3876;
{
foreach (V _k3877 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_773, "keys", ref _mc3878[505])).V)) {
V i_3879 = default;
i_3879 = _k3877;
Call(dropChunk_789, V.Undef, i_3879);
}
}
Call(buildStatic_791, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3880, int _argc3881, V _a3883, V _a3884, V _a3885, V _a3886, V[] _rest3882) => {
MC[] _mc3889 = _mc;
IC[] _ic3887 = _ic;
if (_self3880.IsNullish) _self3880 = GlobalV;
look_741 = (GetC(GetC(ctx_736, "G", ref _ic3887[1263]), "_opt", ref _ic3887[1264]) is var _t3888 && Truthy(_t3888) ? _t3888 : look_741);
Call(reset_834, V.Undef);
SetC(st_829, "phase", ((V)("ride")), ref _ic3887[1265]);
SetC(st_829, "t0", tNow_823, ref _ic3887[1266]);
InvokeC(ctx_736, "hint", ref _mc3889[506], ((V)("")));
Call(padOn_832, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc3889[507]);
Call(windOn_814, V.Undef);
Call(GV("setTimeout", ref _ic3887[1269]), V.Undef, Fn((V _arrowThis3906, int _argc3900, V _a3902, V _a3903, V _a3904, V _a3905, V[] _rest3901) => {
MC[] _mc3908 = _mc;
IC[] _ic3907 = _ic;
return ((SEqS(GetC(st_829, "phase", ref _ic3907[1268]), "ride") ? V.True : V.False) is var _t3909 && !Truthy(_t3909) ? _t3909 : InvokeC(ctx_736, "toast", ref _mc3908[509], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_739) / 2D))), ((V)((ToNum(H_740) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self3910, int _argc3911, V p_3917, V _a3914, V _a3915, V _a3916, V[] _rest3912) => {
IC[] _ic3918 = _ic;
if (_self3910.IsNullish) _self3910 = GlobalV;
drag_835 = Lit(ref _sh[208], _ln[208], GetC(p_3917, "x", ref _ic3918[1270]), GetC(p_3917, "y", ref _ic3918[1271]), GetC(st_829, "tgt", ref _ic3918[1272]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self3919, int _argc3920, V p_3926, V _a3923, V _a3924, V _a3925, V[] _rest3921) => {
IC[] _ic3928 = _ic;
double d_3927 = 0;
if (_self3919.IsNullish) _self3919 = GlobalV;
if (!(Truthy(drag_835))) {
return default;
}
d_3927 = ((ToNum(GetC(p_3926, "x", ref _ic3928[1273])) - ToNum(GetC(drag_835, "x", ref _ic3928[1274]))) - (ToNum(GetC(p_3926, "y", ref _ic3928[1275])) - ToNum(GetC(drag_835, "y", ref _ic3928[1276]))));
if ((System.Math.Abs(d_3927) > 26D)) {
Call(lane_833, V.Undef, ((V)(((d_3927 > 0D) ? 1D : (-1D)))));
SetC(drag_835, "x", GetC(p_3926, "x", ref _ic3928[1277]), ref _ic3928[1278]);
SetC(drag_835, "y", GetC(p_3926, "y", ref _ic3928[1279]), ref _ic3928[1280]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self3929, int _argc3930, V _a3932, V _a3933, V _a3934, V _a3935, V[] _rest3931) => {
if (_self3929.IsNullish) _self3929 = GlobalV;
drag_835 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self3936, int _argc3937, V k_3943, V dn_3944, V _a3941, V _a3942, V[] _rest3938) => {
double d_3945 = 0;
if (_self3936.IsNullish) _self3936 = GlobalV;
d_3945 = ((((SEqS(k_3943, "ArrowUp") || SEqS(k_3943, "ArrowRight")) || SEqS(k_3943, "w")) || SEqS(k_3943, "d")) ? 1D : ((((SEqS(k_3943, "ArrowDown") || SEqS(k_3943, "ArrowLeft")) || SEqS(k_3943, "s")) || SEqS(k_3943, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_3945))) {
return default;
}
if (Truthy(dn_3944)) {
Call(lane_833, V.Undef, ((V)(d_3945)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis3952, int _argc3946, V _a3948, V _a3949, V _a3950, V _a3951, V[] _rest3947) => {
MC[] _mc3954 = _mc;
IC[] _ic3953 = _ic;
return Lit(ref _sh[209], _ln[209], GetC(st_829, "phase", ref _ic3953[1281]), ((V)(Round(ToNum(GetC(st_829, "s", ref _ic3953[1282]))))), ((V)(ToNum(InvokeC(GetC(st_829, "l", ref _ic3953[1283]), "toFixed", ref _mc3954[510], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_829, "v", ref _ic3953[1284]), "toFixed", ref _mc3954[511], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_829, "h", ref _ic3953[1285]))))), ((V)(Round(ToNum(GetC(st_829, "top", ref _ic3953[1286]))))), GetC(st_829, "boosts", ref _ic3953[1287]), GetC(st_829, "bonks", ref _ic3953[1288]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_823) - ToNum(GetC(st_829, "t0", ref _ic3953[1289]))) / 1000D))), "toFixed", ref _mc3954[512], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_829, "k", ref _ic3953[1290]), "toFixed", ref _mc3954[513], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_829, "lipV", ref _ic3953[1291]))))), ((V)(ToNum(InvokeC(GetC(st_829, "z", ref _ic3953[1292]), "toFixed", ref _mc3954[514], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self3955, int _argc3956, V k_3962, V _a3959, V _a3960, V _a3961, V[] _rest3957) => {
IC[] _ic3963 = _ic;
if (_self3955.IsNullish) _self3955 = GlobalV;
SetC(st_829, "bot", k_3962, ref _ic3963[1293]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self3964, int _argc3965, V v_3971, V _a3968, V _a3969, V _a3970, V[] _rest3966) => {
IC[] _ic3972 = _ic;
if (_self3964.IsNullish) _self3964 = GlobalV;
SetC(st_829, "v", v_3971, ref _ic3972[1294]);
SetC(st_829, "top", ((V)(Max(ToNum(GetC(st_829, "top", ref _ic3972[1295])), ToNum(v_3971)))), ref _ic3972[1296]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis3979, int _argc3973, V _a3975, V _a3976, V _a3977, V _a3978, V[] _rest3974) => {
MC[] _mc3990 = _mc;
return InvokeC(items_792, "map", ref _mc3990[516], FnTup((V _arrowThis3987, int _argc3980, V q_3986, V _a3983, V _a3984, V _a3985, V[] _rest3981) => {
MC[] _mc3989 = _mc;
IC[] _ic3988 = _ic;
return new Tup(GetC(q_3986, "t", ref _ic3988[1297]), ((V)(Round(ToNum(GetC(q_3986, "s", ref _ic3988[1298]))))), ((V)(ToNum(InvokeC(GetC(q_3986, "l", ref _ic3988[1299]), "toFixed", ref _mc3989[515], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis3997, int _argc3991, V _a3993, V _a3994, V _a3995, V _a3996, V[] _rest3992) => {
return look_741;
}, 0, "_look", true)).Put("_ff", Fn((V _self3998, int _argc3999, V sec_4005, V _a4002, V _a4003, V _a4004, V[] _rest4000) => {
MC[] _mc4011 = _mc;
IC[] _ic4008 = _ic;
double n_4006 = 0;
double tr_4007 = 0;
if (_self3998.IsNullish) _self3998 = GlobalV;
n_4006 = Round((ToNum(sec_4005) * 60D));
tr_4007 = (ToNum(tNow_823) - ToNum(GetC(st_829, "off", ref _ic4008[1300])));
{
double i_4009 = 0;
i_4009 = 0D;
while (true) {
if (!((i_4009 < n_4006))) break;
OpSetC(st_829, "off", 0, ((V)((1000D / 60D))), ref _ic4008[1301]);
InvokeC(api_836, "update", ref _mc4011[517], ((V)((1D / 60D))), ((V)(tr_4007)));
i_4009++;
}
}
return InvokeC(api_836, "_state", ref _mc4011[518]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self4012, int _argc4013, V s_4019, V _a4016, V _a4017, V _a4018, V[] _rest4014) => {
MC[] _mc4020 = _mc;
if (_self4012.IsNullish) _self4012 = GlobalV;
InvokeC(me_817, "play", ref _mc4020[519], ((V)((GeN(s_4019, 2D) ? "happy" : "idle"))));
if (Truthy(friends_824)) {
InvokeC(friends_824, "forEach", ref _mc4020[521], Fn((V _arrowThis4028, int _argc4021, V f_4027, V _a4024, V _a4025, V _a4026, V[] _rest4022) => {
MC[] _mc4030 = _mc;
IC[] _ic4029 = _ic;
return InvokeC(GetC(f_4027, "c", ref _ic4029[1302]), "play", ref _mc4030[520], ((V)((GeN(s_4019, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self4031, int _argc4032, V _a4034, V _a4035, V _a4036, V _a4037, V[] _rest4033) => {
if (_self4031.IsNullish) _self4031 = GlobalV;
Call(windOff_816, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self4038, int _argc4039, V dt_4045, V t_4046, V _a4043, V _a4044, V[] _rest4040) => {
MC[] _mc4061 = _mc;
IC[] _ic4050 = _ic;
V L_4047 = default;
V E_4048 = default;
V fast_4049 = default;
if (_self4038.IsNullish) _self4038 = GlobalV;
t_4046 = Add(t_4046, GetC(st_829, "off", ref _ic4050[1303]));
tNow_823 = t_4046;
L_4047 = GetK(LOOK_66, look_741);
E_4048 = Lit(ref _sh[210], _ln[210], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_829, "phase", ref _ic4050[1304]), "ride") || SEqS(GetC(st_829, "phase", ref _ic4050[1305]), "ramp"))) {
double w_4051 = 0;
double nn_4052 = 0;
double hh_4053 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_829, "s", ref _ic4050[1306])) / LEN_47))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_829, "bot", ref _ic4050[1307]))) {
Call(botSteer_837, V.Undef, t_4046);
}
if (Truthy(GetC(st_829, "key", ref _ic4050[1308]))) {
SetC(st_829, "tgt", Call(cl_18, V.Undef, Add(GetC(st_829, "tgt", ref _ic4050[1309]), ((V)(((ToNum(GetC(st_829, "key", ref _ic4050[1310])) * 2.4) * ToNum(dt_4045))))), ((V)((-LMAX_44))), ((V)(LMAX_44))), ref _ic4050[1311]);
}
w_4051 = ((GtN(GetC(st_829, "stun", ref _ic4050[1312]), 0D) ? 9D : 17D) * ToNum(GetC(L_4047, "steer", ref _ic4050[1313])));
nn_4052 = Max(1D, System.Math.Ceiling((ToNum(dt_4045) / 0.008)));
hh_4053 = (ToNum(dt_4045) / nn_4052);
{
double i_4054 = 0;
i_4054 = 0D;
while (true) {
if (!((i_4054 < nn_4052))) break;
SetC(st_829, "lv", Add((GetC(st_829, "lv", ref _ic4050[1314]) is var _t4056 && Truthy(_t4056) ? _t4056 : ((V)(0D))), ((V)(((((w_4051 * w_4051) * (ToNum(GetC(st_829, "tgt", ref _ic4050[1315])) - ToNum(GetC(st_829, "l", ref _ic4050[1316])))) - ((2D * w_4051) * ToNum((GetC(st_829, "lv", ref _ic4050[1317]) is var _t4057 && Truthy(_t4057) ? _t4057 : ((V)(0D)))))) * hh_4053)))), ref _ic4050[1318]);
OpSetC(st_829, "l", 0, ((V)((ToNum(GetC(st_829, "lv", ref _ic4050[1319])) * hh_4053))), ref _ic4050[1320]);
i_4054++;
}
}
SetC(st_829, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_829, "lv", ref _ic4050[1321])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic4050[1322]);
if (LtN(GetC(st_829, "s", ref _ic4050[1323]), SD0_56)) {
SetC(st_829, "v", ((V)(Min(14D, ToNum(Add(GetC(st_829, "v", ref _ic4050[1324]), ((V)((30D * ToNum(dt_4045))))))))), ref _ic4050[1325]);
} else {
if ((LtN(GetC(st_829, "v", ref _ic4050[1326]), (VB_38 + 8D)) && LtN(GetC(st_829, "s", ref _ic4050[1327]), 1000D))) {
SetC(st_829, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_829, "v", ref _ic4050[1328]), ((V)((34D * ToNum(dt_4045))))))))), ref _ic4050[1329]);
} else {
SetC(st_829, "v", ((V)(Max(VMIN_41, ToNum(GetC(st_829, "v", ref _ic4050[1330]))))), ref _ic4050[1331]);
}
}
if (GtN(GetC(st_829, "mud", ref _ic4050[1332]), 0D)) {
SetC(st_829, "v", ((V)(Max(VMIN_41, (ToNum(GetC(st_829, "v", ref _ic4050[1333])) - (24D * ToNum(dt_4045)))))), ref _ic4050[1334]);
OpSetC(st_829, "mud", 1, dt_4045, ref _ic4050[1335]);
}
SetC(st_829, "v", ((V)(Min(VMAX_42, ToNum(GetC(st_829, "v", ref _ic4050[1336]))))), ref _ic4050[1337]);
SetC(st_829, "top", ((V)(Max(ToNum(GetC(st_829, "top", ref _ic4050[1338])), ToNum(GetC(st_829, "v", ref _ic4050[1339]))))), ref _ic4050[1340]);
SetC(st_829, "ps", GetC(st_829, "s", ref _ic4050[1341]), ref _ic4050[1342]);
OpSetC(st_829, "s", 0, ((V)(((ToNum(Add(GetC(st_829, "v", ref _ic4050[1343]), ((V)((GtN((GetC(st_829, "nitro", ref _ic4050[1346]) is var _t4059 && Truthy(_t4059) ? _t4059 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_829, "nk", ref _ic4050[1344]) is var _t4058 && Truthy(_t4058) ? _t4058 : ((V)(1D))))) * Pow(ToNum(GetC(st_829, "nitro", ref _ic4050[1345])), 1.5)) : 0D))))) * KV_40) * ToNum(dt_4045)))), ref _ic4050[1347]);
SetC(st_829, "stun", ((V)(Max(0D, (ToNum(GetC(st_829, "stun", ref _ic4050[1348])) - ToNum(dt_4045))))), ref _ic4050[1349]);
SetC(st_829, "boostT", ((V)(Max(0D, (ToNum(GetC(st_829, "boostT", ref _ic4050[1350])) - ToNum(dt_4045))))), ref _ic4050[1351]);
SetC(st_829, "nitro", ((V)(Max(0D, (ToNum((GetC(st_829, "nitro", ref _ic4050[1352]) is var _t4060 && Truthy(_t4060) ? _t4060 : ((V)(0D)))) - ToNum(dt_4045))))), ref _ic4050[1353]);
SetC(st_829, "punch", ((V)(Max(0D, (ToNum(GetC(st_829, "punch", ref _ic4050[1354])) - (ToNum(dt_4045) * 2.5))))), ref _ic4050[1355]);
if ((SEqS(GetC(st_829, "phase", ref _ic4050[1356]), "ride") && (GtN(GetC(st_829, "ha", ref _ic4050[1357]), 0D) || GtN(GetC(st_829, "vh", ref _ic4050[1358]), 0D)))) {
OpSetC(st_829, "vh", 1, ((V)((GA_52 * ToNum(dt_4045)))), ref _ic4050[1359]);
OpSetC(st_829, "ha", 0, ((V)((ToNum(GetC(st_829, "vh", ref _ic4050[1360])) * ToNum(dt_4045)))), ref _ic4050[1361]);
if (LeN(GetC(st_829, "ha", ref _ic4050[1362]), 0D)) {
SetC(st_829, "ha", ((V)(0D)), ref _ic4050[1363]);
SetC(st_829, "vh", ((V)(0D)), ref _ic4050[1364]);
OpSetC(st_829, "v", 0, ((V)(2D)), ref _ic4050[1365]);
InvokeSpread(ctx_736, "burst", new ArrBuilder().Spread(Call(scr_830, V.Undef, GetC(st_829, "s", ref _ic4050[1366]), GetC(st_829, "l", ref _ic4050[1367]), Call(HS_62, V.Undef, GetC(st_829, "s", ref _ic4050[1368])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[211], _ln[211], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc4061[522]);
}
}
if ((GeN(GetC(st_829, "s", ref _ic4050[1369]), RS_48) && SEqS(GetC(st_829, "phase", ref _ic4050[1370]), "ride"))) {
Call(padOn_832, V.Undef, ((V)(0D)));
SetC(st_829, "phase", ((V)("ramp")), ref _ic4050[1371]);
SetC(st_829, "ha", ((V)(0D)), ref _ic4050[1372]);
SetC(st_829, "vh", ((V)(0D)), ref _ic4050[1373]);
}
SetC(st_829, "h", Add(Call(HS_62, V.Undef, GetC(st_829, "s", ref _ic4050[1374])), GetC(st_829, "ha", ref _ic4050[1375])), ref _ic4050[1376]);
if ((!(Truthy(GetC(st_829, "toldPool", ref _ic4050[1377]))) && GtN(GetC(st_829, "s", ref _ic4050[1378]), (RS_48 - 2140D)))) {
SetC(st_829, "toldPool", ((V)(1D)), ref _ic4050[1379]);
InvokeC(ctx_736, "toast", ref _mc4061[523], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_739) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_838, V.Undef);
if (GeN(GetC(st_829, "s", ref _ic4050[1380]), LEN_47)) {
Call(launch_839, V.Undef);
}
}
if (SEqS(GetC(st_829, "phase", ref _ic4050[1381]), "fly")) {
Tup p_4062 = default;
OpSetC(st_829, "s", 0, ((V)((ToNum(GetC(st_829, "vs", ref _ic4050[1382])) * ToNum(dt_4045)))), ref _ic4050[1383]);
OpSetC(st_829, "vh", 1, ((V)((GF_53 * ToNum(dt_4045)))), ref _ic4050[1384]);
OpSetC(st_829, "h", 0, ((V)((ToNum(GetC(st_829, "vh", ref _ic4050[1385])) * ToNum(dt_4045)))), ref _ic4050[1386]);
p_4062 = CallT(scr_830, V.Undef, GetC(st_829, "s", ref _ic4050[1387]), GetC(st_829, "l", ref _ic4050[1388]), GetC(st_829, "h", ref _ic4050[1389]));
if (((LtN(p_4062.Get(1), (-90D)) || ((ToNum(t_4046) - ToNum(GetC(st_829, "tf", ref _ic4050[1390]))) > 1300D)) && !(Truthy(GetC(st_829, "tr", ref _ic4050[1391]))))) {
Call(transition_840, V.Undef);
}
}
fast_4049 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_829, "v", ref _ic4050[1392])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_829, "phase", ref _ic4050[1393]), "ready")) {
E_4048 = Lit(ref _sh[212], _ln[212], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_4046) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_4046) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_4046) / 180D))))));
} else {
if ((SEqS(GetC(st_829, "phase", ref _ic4050[1394]), "ride") || SEqS(GetC(st_829, "phase", ref _ic4050[1395]), "ramp"))) {
V sw_4063 = default;
sw_4063 = (GetC(st_829, "steer", ref _ic4050[1396]) is var _t4064 && Truthy(_t4064) ? _t4064 : ((V)(0D)));
E_4048 = Lit(ref _sh[213], _ln[213], ((V)(1D)), ((V)(((60D + (ToNum(sw_4063) * 25D)) + (ToNum(fast_4049) * 70D)))), ((V)(((60D - (ToNum(sw_4063) * 25D)) + (ToNum(fast_4049) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_829, "v", ref _ic4050[1397])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_4049) * 0.5)))), ((V)((ToNum(fast_4049) * 0.35))), ((V)((((-ToNum(sw_4063)) * 13D) + ((FdLibm.Sin((ToNum(t_4046) / 37D)) * ToNum(fast_4049)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_829, "s", ref _ic4050[1398]), SD0_56)) {
Object_assign(E_4048, Lit(ref _sh[214], _ln[214], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_4046) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_4046) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_4046) / 90D)))))));
}
if ((GtN(GetC(st_829, "boostT", ref _ic4050[1399]), 0D) || GtN(GetC(st_829, "ha", ref _ic4050[1400]), 4D))) {
Object_assign(E_4048, Lit(ref _sh[215], _ln[215], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_829, "stun", ref _ic4050[1401]), 0D)) {
double u_4065 = 0;
u_4065 = (ToNum(GetC(st_829, "stun", ref _ic4050[1402])) / 0.6);
Object_assign(E_4048, Lit(ref _sh[216], _ln[216], ((V)(((FdLibm.Sin((ToNum(t_4046) / 40D)) * 12D) * u_4065))), ((V)((0.1 * u_4065))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_829, "mud", ref _ic4050[1403]), 0D)) {
Object_assign(E_4048, Lit(ref _sh[217], _ln[217], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_829, "phase", ref _ic4050[1404]), "fly")) {
double q_4066 = 0;
q_4066 = ((ToNum(t_4046) - ToNum(GetC(st_829, "tf", ref _ic4050[1405]))) / 1000D);
E_4048 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_828, V.Undef, ((V)(q_4066)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_4066 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_4066 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_829, "phase", ref _ic4050[1406]), "dive")) {
if (Truthy(dive_826)) {
InvokeC(dive_826, "update", ref _mc4061[524], dt_4045, t_4046);
}
return default;
}
if (SEqS(GetC(st_829, "phase", ref _ic4050[1407]), "pool")) {
InvokeC(pool_825, "update", ref _mc4061[525], dt_4045, t_4046);
return default;
}
InvokeC(me_817, "pose", ref _mc4061[526], E_4048);
SetC(st_829, "yaw", Call(lerp_19, V.Undef, GetC(st_829, "yaw", ref _ic4050[1408]), ((V)((58D + (SEqS(GetC(st_829, "phase", ref _ic4050[1410]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_829, "steer", ref _ic4050[1409]) is var _t4067 && Truthy(_t4067) ? _t4067 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_4045)) * 6D)))))), ref _ic4050[1411]);
InvokeC(me_817, "yaw", ref _mc4061[527], GetC(st_829, "yaw", ref _ic4050[1412]));
Call(camera_847, V.Undef, dt_4045, t_4046);
Call(place_848, V.Undef, t_4046, dt_4045);
Call(hud__849, V.Undef, dt_4045, t_4046);
Call(windSet_815, V.Undef, GetC(st_829, "v", ref _ic4050[1413]), ((SEqS(GetC(st_829, "phase", ref _ic4050[1414]), "ride") || SEqS(GetC(st_829, "phase", ref _ic4050[1415]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_841 = V.Null;
NOAC_842 = (!(Truthy((GetC(GV("window", ref _ic3514[1416]), "AudioContext", ref _ic3514[1417]) is var _t4068 && Truthy(_t4068) ? _t4068 : GetC(GV("window", ref _ic3514[1418]), "webkitAudioContext", ref _ic3514[1419])))) ? V.True : V.False);
snd_843 = Fn((V _arrowThis4075, int _argc4069, V _a4071, V _a4072, V _a4073, V _a4074, V[] _rest4070) => {
MC[] _mc4077 = _mc;
IC[] _ic4076 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic4076[1420]), "getItem", ref _mc4077[528], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4078) {
V e_4079 = default;
e_4079 = Caught(_ex4078);

}
try {
if (!(Truthy(AC2_841))) {
AC2_841 = New((GetC(GV("window", ref _ic4076[1421]), "AudioContext", ref _ic4076[1422]) is var _t4080 && Truthy(_t4080) ? _t4080 : GetC(GV("window", ref _ic4076[1423]), "webkitAudioContext", ref _ic4076[1424])));
}
if (SEqS(GetC(AC2_841, "state", ref _ic4076[1425]), "suspended")) {
InvokeC(AC2_841, "resume", ref _mc4077[529]);
}
} catch (System.Exception _ex4081) {
V e_4082 = default;
e_4082 = Caught(_ex4081);
return V.Null;
}
return AC2_841;
return default;
}, 0, "", true);
Call(reset_834, V.Undef);
Call(camera_847, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_848, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__849, V.Undef, ((V)(0D)), ((V)(0D)));
return api_836;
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
