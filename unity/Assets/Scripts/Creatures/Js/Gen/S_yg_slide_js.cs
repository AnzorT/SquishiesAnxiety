// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H113(double d_111) { return ((d_111 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:161), called directly
        static double H994(double px_995) { return (px_995 / 52D); }
        // eo (yg-slide.js:699), called directly
        static double H2442(double x_2375) { return (1D - ((1D - x_2375) * (1D - x_2375))); }
        // SMf (yg-slide.js:134), called directly
        static double H3519(double x_3460) { x_3460 = Max(0D, Min(1D, x_3460)); return ((x_3460 * x_3460) * (3D - (2D * x_3460))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1394);
_mc = NewMC(529);
_sh = new Shape[215];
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
new string[] { "open", "wide", "close", "armL", "armR", "sq", "ly", "lx" },
new string[] { "open", "wide", "close", "armL", "armR", "lean", "lx", "ly", "sq" },
new string[] { "hap", "smile", "open", "armL", "armR", "lean" },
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
MC[] _mc4005 = _mc;
IC[] _ic97 = _ic;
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
V pOv_67 = default;
V pRr_68 = default;
V pth_69 = default;
V ART_70 = default;
V tree_71 = default;
V bush_72 = default;
V flowers_73 = default;
V pinwheel_74 = default;
V sprinkler_75 = default;
V birdhouse_76 = default;
V shed_77 = default;
V haystack_78 = default;
V sunflower_79 = default;
V lounger_80 = default;
V umbrella_81 = default;
V ball_82 = default;
V donut_83 = default;
V fence_84 = default;
V bed_85 = default;
V css_86 = default;
css_86 = Fn((V _self87, int _argc88, V _a90, V _a91, V _a92, V _a93, V[] _rest89) => {
MC[] _mc96 = _mc;
IC[] _ic95 = _ic;
V st_94 = default;
if (_self87.IsNullish) _self87 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic95[0]), "getElementById", ref _mc96[0], ((V)("ygs-css"))))) {
return default;
}
st_94 = InvokeC(GV("document", ref _ic95[1]), "createElement", ref _mc96[1], ((V)("style")));
SetC(st_94, "id", ((V)("ygs-css")), ref _ic95[2]);
SetC(st_94, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())), ref _ic95[3]);
InvokeC(GetC(GV("document", ref _ic95[4]), "head", ref _ic95[5]), "appendChild", ref _mc96[2], st_94);
return default;
}, 0, "css", false);
YG_16 = GetC(GV("window", ref _ic97[6]), "YardGames", ref _ic97[7]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic97[8]))))) {
return Call(GV("setTimeout", ref _ic97[9]), V.Undef, go_8, ((V)(30D)));
}
{ V _t98 = YG_16;
if (_t98.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t98));
{ V _t99 = Get(_t98, "S");
S_17 = _t99; }
{ V _t100 = Get(_t98, "cl");
cl_18 = _t100; }
{ V _t101 = Get(_t98, "lerp");
lerp_19 = _t101; }
{ V _t102 = Get(_t98, "r2");
r2_20 = _t102; }
{ V _t103 = Get(_t98, "SFX");
SFX_21 = _t103; }
{ V _t104 = Get(_t98, "TAU");
TAU_22 = _t104; } }
rad_23 = Fn((V _arrowThis112, int _argc105, V d_111, V _a108, V _a109, V _a110, V[] _rest106) => {
return ((V)(((ToNum(d_111) * System.Math.PI) / 180D)));
}, 1, "", true);
FA_24 = H113(17D);
LA_25 = H113((-40D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 143D;
Wp_29 = FnTup((V _arrowThis123, int _argc114, V s_120, V l_121, V h_122, V _a119, V[] _rest115) => {
return new Tup(((V)(((ToNum(s_120) * ToNum(F_26.Get(0))) + ((ToNum(l_121) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_120) * ToNum(F_26.Get(1))) + ((ToNum(l_121) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_122 is var _t124 && Truthy(_t124) ? _t124 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis132, int _argc125, V p_131, V _a128, V _a129, V _a130, V[] _rest126) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_131, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_131, 1))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis142, int _argc133, V ds_139, V lp_140, V h_141, V _a138, V[] _rest134) => {
return new Tup(((V)(((ToNum(ds_139) * ToNum(F_26.Get(0))) + (ToNum(lp_140) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_139) * ToNum(F_26.Get(1))) + (ToNum(lp_140) * ToNum(LV_27.Get(1)))) - ToNum((h_141 is var _t143 && Truthy(_t143) ? _t143 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis151, int _argc144, V pts_150, V _a147, V _a148, V _a149, V[] _rest145) => {
MC[] _mc152 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_150, "map", ref _mc152[3], P2_30), "join", ref _mc152[4], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis165, int _argc153, V s0_159, V s1_160, V l0_161, V l1_162, V[] _rest154) => {
V h0_163 = default;
V h1_164 = default;
h0_163 = (_argc153 > 4 ? _rest154[0] : V.Undef);
h1_164 = (_argc153 > 5 ? _rest154[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_159, l0_161, h0_163), Call(Wp_29, V.Undef, s1_160, l0_161, (h1_164.IsNullish ? h0_163 : h1_164)), Call(Wp_29, V.Undef, s1_160, l1_162, (h1_164.IsNullish ? h0_163 : h1_164)), Call(Wp_29, V.Undef, s0_159, l1_162, h0_163)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis172, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
double a_173 = 0;
double b_174 = 0;
double c_175 = 0;
double m_176 = 0;
double d_177 = 0;
a_173 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_174 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_175 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_176 = ((a_173 + c_175) / 2D);
d_177 = System.Math.Sqrt(((((a_173 - c_175) * (a_173 - c_175)) / 4D) + (b_174 * b_174)));
return Lit(ref _sh[0], _ln[0], ((V)(System.Math.Sqrt((m_176 + d_177)))), ((V)(System.Math.Sqrt((m_176 - d_177)))), Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_174), (a_173 - c_175)) / 2D) * 180D) / System.Math.PI)))));
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis188, int _argc178, V x_184, V y_185, V r_186, V a_187, V[] _rest179) => {
IC[] _ic189 = _ic;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_184)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_185)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_186) * ToNum(GetC(EL_34, "kx", ref _ic189[10]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_186) * ToNum(GetC(EL_34, "ky", ref _ic189[11]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic189[12])).S(" ").V(Call(r2_20, V.Undef, x_184)).S(" ").V(Call(r2_20, V.Undef, y_185)).S(")\" ").V((a_187 is var _t190 && Truthy(_t190) ? _t190 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis201, int _argc191, V hs_197, V wp_198, V wob_199, V sd_200, V[] _rest192) => {
MC[] _mc208 = _mc;
V pts_202 = default;
JsStrBuf d_203 = null;
pts_202 = Arr();
{
double i_204 = 0;
i_204 = 0D;
while (true) {
if (!((i_204 < 18D))) break;
double t_206 = 0;
double k_207 = 0;
t_206 = ((i_204 / 18D) * ToNum(TAU_22));
k_207 = ((1D + ((ToNum(wob_199) * FdLibm.Sin(ToNum(Add(((V)((t_206 * 3D))), sd_200)))) * 0.6)) + ((ToNum(wob_199) * FdLibm.Sin(((t_206 * 5D) + (ToNum(sd_200) * 2D)))) * 0.4));
PushC(pts_202, ref _mc208[5], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_206) * ToNum(hs_197)) * k_207))), ((V)(((FdLibm.Sin(t_206) * ToNum(wp_198)) * k_207))), ((V)(0D))));
i_204++;
}
}
d_203 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetI(pts_202, 0))).End());
{
double i_209 = 0;
i_209 = 0D;
while (true) {
if (!(Lt(((V)(i_209)), GetLen(pts_202)))) break;
V a_211 = default;
V b_212 = default;
V m_213 = default;
a_211 = GetIdx(pts_202, i_209);
b_212 = GetIdx(pts_202, ((i_209 + 1D) % ToNum(GetLen(pts_202))));
m_213 = Arr(((V)((ToNum(Add(GetI(a_211, 0), GetI(b_212, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_211, 1), GetI(b_212, 1))) / 2D))));
d_203.S("Q").V(Call(P2_30, V.Undef, a_211)).S(" ").V(Call(P2_30, V.Undef, m_213));
i_209++;
}
}
return ((V)(string.Concat(d_203.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis221, int _argc214, V sd_220, V _a217, V _a218, V _a219, V[] _rest215) => {
return Fn((V _arrowThis228, int _argc222, V _a224, V _a225, V _a226, V _a227, V[] _rest223) => {
return ((V)((ToNum((sd_220 = ((V)((((ToNum(sd_220) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
}, 1, "", true);
VB_38 = 40D;
LANES_39 = Arr(((V)((-0.6))), ((V)(0D)), ((V)(0.6)));
KV_40 = 10D;
VMAX_41 = 135D;
DEC_42 = 0D;
LMAX_43 = 0.6;
RW_44 = ((0.2 * 80D) / HW_28);
CS_45 = 480D;
LEN_46 = 43200D;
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
SECT_57 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)(7400D)), ((V)("garden"))), Arr(((V)(16500D)), ((V)("farm"))), Arr(((V)(26000D)), ((V)("sprinkle"))), Arr(((V)(35000D)), ((V)("final"))));
secAt_58 = Fn((V _arrowThis236, int _argc229, V s_235, V _a232, V _a233, V _a234, V[] _rest230) => {
V n_237 = default;
n_237 = ((V)("meadow"));
{
foreach (V _k238 in new JsIter(SECT_57)) {
V a_239 = default;
V b_240 = default;
{ V _t241 = ListOf(_k238);
{ V _t242 = GetIdx(_t241, 0D);
a_239 = _t242; }
{ V _t243 = GetIdx(_t241, 1D);
b_240 = _t243; }
}
if (Ge(s_235, a_239)) {
n_237 = b_240;
}
}
}
return n_237;
return default;
}, 1, "", true);
HT_59 = 700D;
DS1_60 = 8840D;
HS_61 = Fn((V _arrowThis251, int _argc244, V s_250, V _a247, V _a248, V _a249, V[] _rest245) => {
return ((V)((GtN(s_250, RS_47) ? (SH_49 + (RH_48 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_250) - RS_47) / (LEN_46 - RS_47)))), ((V)(0D)), ((V)(1D)))), 2D))) : (LeN(s_250, SD0_55) ? HT_59 : (GeN(s_250, DS1_60) ? SH_49 : (SH_49 + ((HT_59 - SH_49) * (0.5 + (0.5 * FdLibm.Cos(((System.Math.PI * (ToNum(s_250) - SD0_55)) / (DS1_60 - SD0_55))))))))))));
}, 1, "", true);
TIERS_62 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_63 = Fn((V _arrowThis259, int _argc252, V v_258, V _a255, V _a256, V _a257, V[] _rest253) => {
V t_260 = default;
v_258 = ((V)(Round(ToNum(v_258))));
t_260 = GetI(TIERS_62, 0);
{
foreach (V _k261 in new JsIter(TIERS_62)) {
V q_262 = default;
q_262 = _k261;
if (Ge(v_258, GetI(q_262, 0))) {
t_260 = q_262;
}
}
}
return t_260;
return default;
}, 1, "", true);
DEF_64 = Lit(ref _sh[12], _ln[12], Lit(ref _sh[1], _ln[1], ((V)(18D)), ((V)(0.3)), ((V)(26D)), ((V)("hard"))), Lit(ref _sh[2], _ln[2], ((V)(12D)), ((V)(0.24)), ((V)(46D)), ((V)("hard"))), Lit(ref _sh[3], _ln[3], ((V)(20D)), ((V)(0.3)), ((V)(30D)), ((V)("hard"))), Lit(ref _sh[4], _ln[4], ((V)(16D)), ((V)(0.95)), ((V)(28D)), ((V)("hard"))), Lit(ref _sh[5], _ln[5], ((V)(12D)), ((V)(0.2)), ((V)(22D)), ((V)("soft"))), Lit(ref _sh[6], _ln[6], ((V)(18D)), ((V)(0.3)), ((V)(12D)), ((V)("soft"))), Lit(ref _sh[7], _ln[7], ((V)(20D)), ((V)(0.3)), ((V)(10D)), ((V)("soft"))), Lit(ref _sh[8], _ln[8], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("mud")), ((V)(1D))), Lit(ref _sh[9], _ln[9], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("boost")), ((V)(1D))), Lit(ref _sh[10], _ln[10], ((V)(30D)), ((V)(0.3)), ((V)(3D)), ((V)("gold")), ((V)(1D))), Lit(ref _sh[11], _ln[11], ((V)(40D)), ((V)(0.87)), ((V)(30D)), ((V)("ramp")), ((V)(1D))));
{
foreach (V _k263 in ForInKeys(DEF_64)) {
V k_264 = default;
k_264 = _k263;
if (LtN(GetC(GetK(DEF_64, k_264), "hw", ref _ic97[13]), 0.9)) {
OpSetC(GetK(DEF_64, k_264), "hw", 2, ((V)((80D / HW_28))), ref _ic97[14]);
}
}
}
Object_assign(GetC(DEF_64, "sand", ref _ic97[15]), Lit(ref _sh[13], _ln[13], ((V)(26D)), ((V)((30D / HW_28))), ((V)(11D))));
Object_assign(GetC(DEF_64, "leaves", ref _ic97[16]), Lit(ref _sh[14], _ln[14], ((V)(26D)), ((V)((30D / HW_28))), ((V)(8D))));
Object_assign(GetC(DEF_64, "bucket", ref _ic97[17]), Lit(ref _sh[15], _ln[15], ((V)(25D)), ((V)((28D / HW_28))), ((V)(9D))));
Object_assign(GetC(DEF_64, "slick", ref _ic97[18]), Lit(ref _sh[16], _ln[16], ((V)(0.24))));
Object_assign(GetC(DEF_64, "mud", ref _ic97[19]), Lit(ref _sh[17], _ln[17], ((V)(0.22))));
Object_assign(GetC(DEF_64, "gold", ref _ic97[20]), Lit(ref _sh[18], _ln[18], ((V)(80D)), ((V)(0.27))));
LOOK_65 = Lit(ref _sh[23], _ln[23], Lit(ref _sh[19], _ln[19], Arr(((V)("#f2783f")), ((V)("#fb8650")), ((V)("#ff935f")), ((V)("#ff9a68")), ((V)("#ff935f")), ((V)("#f9844d"))), ((V)("#ffcf55")), ((V)("#e0612f")), ((V)("#df6232")), ((V)("#b04e27")), ((V)("#8a4424")), ((V)("#fff2c4")), ((V)("#e66a35")), ((V)("#fff1e6")), ((V)("#ffc94a")), ((V)("#d5dade")), ((V)("#7d8690")), ((V)(0.8)), ((V)(0.45)), ((V)(1D)), ((V)(1D)), ((V)(1.05))), Lit(ref _sh[20], _ln[20], Arr(((V)("#f59aa0")), ((V)("#f8b47c")), ((V)("#f6d77c")), ((V)("#a0d58c")), ((V)("#88c4ec")), ((V)("#b5a3e6"))), ((V)("#fffaf1")), ((V)("#ece6f4")), ((V)("#dad2ea")), ((V)("#b8afd2")), ((V)("#7a6a9a")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffc94a")), ((V)("#f4efe6")), ((V)("#9a92b0")), ((V)(1D)), ((V)(1D)), ((V)(1.1))), Lit(ref _sh[21], _ln[21], Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e"))), ((V)("#fff2c0")), ((V)("#e8b43a")), ((V)("#cf9a24")), ((V)("#fff6d0")), ((V)("#ffffff")), ((V)("#f3d27a")), ((V)("#f4f6fb")), ((V)("#b9a060")), ((V)(1.12)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[22], _ln[22], Arr(((V)("#d9a066")), ((V)("#cd9358"))), ((V)("#e8b67c")), ((V)("#b47740")), ((V)("#9a6232")), ((V)("#9a6232")), ((V)("#fff2dc")), ((V)("#e2ad74")), ((V)("#a46c3a")), ((V)("#6b4426")), ((V)(1D)), ((V)(0.85)), ((V)(1D))));
ICON_66 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
pOv_67 = Fn((V _arrowThis278, int _argc265, V a_271, V b_272, V h_273, V ds_274, V[] _rest266) => {
MC[] _mc289 = _mc;
V p_279 = default;
JsStrBuf d_280 = null;
V dl_275 = default;
V wob_276 = default;
V sd_277 = default;
dl_275 = (_argc265 > 4 ? _rest266[0] : V.Undef);
wob_276 = (_argc265 > 5 ? _rest266[1] : V.Undef);
sd_277 = (_argc265 > 6 ? _rest266[2] : V.Undef);
p_279 = Arr();
{
double i_281 = 0;
i_281 = 0D;
while (true) {
if (!((i_281 < 16D))) break;
double q_283 = 0;
double k_284 = 0;
q_283 = ((i_281 / 16D) * ToNum(TAU_22));
k_284 = (1D + (ToNum((wob_276 is var _t285 && Truthy(_t285) ? _t285 : ((V)(0D)))) * FdLibm.Sin(ToNum(Add(((V)((q_283 * 3D))), (sd_277 is var _t286 && Truthy(_t286) ? _t286 : ((V)(0D))))))));
PushC(p_279, ref _mc289[6], Call(G3_31, V.Undef, Add((ds_274 is var _t287 && Truthy(_t287) ? _t287 : ((V)(0D))), ((V)(((FdLibm.Cos(q_283) * ToNum(a_271)) * k_284)))), Add((dl_275 is var _t288 && Truthy(_t288) ? _t288 : ((V)(0D))), ((V)(((FdLibm.Sin(q_283) * ToNum(b_272)) * k_284)))), h_273));
i_281++;
}
}
d_280 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(GetI(p_279, 15), 0), GetI(GetI(p_279, 0), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetI(p_279, 15), 1), GetI(GetI(p_279, 0), 1))) / 2D)))))).End());
{
double i_290 = 0;
i_290 = 0D;
while (true) {
if (!((i_290 < 16D))) break;
V q_292 = default;
V n_293 = default;
q_292 = GetIdx(p_279, i_290);
n_293 = GetIdx(p_279, ((i_290 + 1D) % 16D));
d_280.S("Q").V(Call(P2_30, V.Undef, q_292)).S(" ").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(Add(GetI(q_292, 0), GetI(n_293, 0))) / 2D))), ((V)((ToNum(Add(GetI(q_292, 1), GetI(n_293, 1))) / 2D))))));
i_290++;
}
}
return ((V)(string.Concat(d_280.Str, "Z")));
return default;
}, 7, "", true);
pRr_68 = Fn((V _arrowThis304, int _argc294, V a_300, V b_301, V h_302, V r_303, V[] _rest295) => {
V P_305 = default;
P_305 = Fn((V _arrowThis314, int _argc306, V x_312, V y_313, V _a310, V _a311, V[] _rest307) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, x_312, y_313, h_302));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(P_305, V.Undef, Add(((V)((-ToNum(a_300)))), r_303), ((V)((-ToNum(b_301)))))).S("L").V(Call(P_305, V.Undef, ((V)((ToNum(a_300) - ToNum(r_303)))), ((V)((-ToNum(b_301)))))).S("Q").V(Call(P_305, V.Undef, a_300, ((V)((-ToNum(b_301)))))).S(" ").V(Call(P_305, V.Undef, a_300, Add(((V)((-ToNum(b_301)))), r_303))).S("L").V(Call(P_305, V.Undef, a_300, ((V)((ToNum(b_301) - ToNum(r_303)))))).S("Q").V(Call(P_305, V.Undef, a_300, b_301)).S(" ").V(Call(P_305, V.Undef, ((V)((ToNum(a_300) - ToNum(r_303)))), b_301)).S("L").V(Call(P_305, V.Undef, Add(((V)((-ToNum(a_300)))), r_303), b_301)).S("Q").V(Call(P_305, V.Undef, ((V)((-ToNum(a_300)))), b_301)).S(" ").V(Call(P_305, V.Undef, ((V)((-ToNum(a_300)))), ((V)((ToNum(b_301) - ToNum(r_303)))))).S("L").V(Call(P_305, V.Undef, ((V)((-ToNum(a_300)))), Add(((V)((-ToNum(b_301)))), r_303))).S("Q").V(Call(P_305, V.Undef, ((V)((-ToNum(a_300)))), ((V)((-ToNum(b_301)))))).S(" ").V(Call(P_305, V.Undef, Add(((V)((-ToNum(a_300)))), r_303), ((V)((-ToNum(b_301)))))).S("Z").End()));
return default;
}, 4, "", true);
pth_69 = Fn((V _arrowThis323, int _argc315, V pts_321, V a_322, V _a319, V _a320, V[] _rest316) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, pts_321)).S("\" ").V(a_322).S("/>").End()));
}, 2, "", true);
ART_70 = Lit(ref _sh[24], _ln[24], Fn((V _arrowThis330, int _argc324, V _a326, V _a327, V _a328, V _a329, V[] _rest325) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true), Fn((V _arrowThis337, int _argc331, V _a333, V _a334, V _a335, V _a336, V[] _rest332) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true), Fn((V _arrowThis344, int _argc338, V _a340, V _a341, V _a342, V _a343, V[] _rest339) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true), Fn((V _arrowThis351, int _argc345, V _a347, V _a348, V _a349, V _a350, V[] _rest346) => {
double x_352 = 0;
V a_353 = default;
V b_354 = default;
V Ln_355 = default;
x_352 = (HW_28 * 0.86);
a_353 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((-x_352))), ((V)(15D)));
b_354 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(x_352)), ((V)(15D)));
Ln_355 = Fn((V _arrowThis367, int _argc356, V p_362, V q_363, V c_364, V w_365, V[] _rest357) => {
V o_366 = default;
o_366 = (_argc356 > 4 ? _rest357[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, p_362)).S("L").V(Call(P2_30, V.Undef, q_363)).S("\" stroke=\"").V(c_364).S("\" stroke-width=\"").V(w_365).S("\" stroke-linecap=\"round\"").V((o_366 is var _t368 && Truthy(_t368) ? _t368 : ((V)("")))).S("/>").End()));
}, 5, "", true);
return ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Call(pth_69, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-14D))), ((V)((-x_352))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)((-x_352))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(18D)), ((V)(x_352)), ((V)(0D))), Call(G3_31, V.Undef, ((V)((-14D))), ((V)(x_352)), ((V)(0D)))), ((V)("fill=\"#2d4a22\" opacity=\"0.18\""))), Call(Ln_355, V.Undef, a_353, b_354, ((V)("#6b3f1e")), ((V)(32D)))), Call(Ln_355, V.Undef, a_353, b_354, ((V)("#a46c3a")), ((V)(25D)))), Call(Ln_355, V.Undef, Arr(Add(GetI(a_353, 0), ((V)(3D))), ((V)((ToNum(GetI(a_353, 1)) - 9D)))), Arr(((V)((ToNum(GetI(b_354, 0)) - 3D))), ((V)((ToNum(GetI(b_354, 1)) - 9D)))), ((V)("#c48a52")), ((V)(5D)))), Call(Ln_355, V.Undef, Arr(Add(GetI(a_353, 0), ((V)(6D))), Add(GetI(a_353, 1), ((V)(5D)))), Arr(((V)((ToNum(GetI(b_354, 0)) - 6D))), Add(GetI(b_354, 1), ((V)(5D)))), ((V)("#7a4a26")), ((V)(2.2)), ((V)(" opacity=\"0.7\""))))).S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_353, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_353, 1))).S("\" rx=\"11\" ry=\"15.5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_353)).S(")\" fill=\"#f0c98e\" stroke=\"#6b3f1e\" stroke-width=\"2.4\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_353, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_353, 1))).S("\" rx=\"6\" ry=\"9\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_353)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.6\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_354, 0)) - 22D))), ((V)((ToNum(GetI(b_354, 1)) - 13D)))))).S("q4 -12 12 -10\" stroke=\"#6fbf55\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_354, 0)) - 9D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_354, 1)) - 26D))))).S("\" rx=\"5\" ry=\"3\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true), Fn((V _arrowThis375, int _argc369, V _a371, V _a372, V _a373, V _a374, V[] _rest370) => {
MC[] _mc400 = _mc;
double R0_376 = 0;
double R1_377 = 0;
double H_378 = 0;
double n_379 = 0;
V A_380 = default;
JsStrBuf s_381 = null;
V hl_382 = default;
R0_376 = 27D;
R1_377 = 11D;
H_378 = 9D;
n_379 = 10D;
A_380 = FnTup((V _arrowThis392, int _argc383, V r_389, V q_390, V h_391, V _a388, V[] _rest384) => {
return CallT(G3_31, V.Undef, ((V)((FdLibm.Cos(ToNum(q_390)) * ToNum(r_389)))), ((V)((FdLibm.Sin(ToNum(q_390)) * ToNum(r_389)))), h_391);
}, 3, "", true);
s_381 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_67, V.Undef, ((V)((R0_376 + 3D))), ((V)((R0_376 + 3D))), ((V)(0D)), ((V)(4D)), ((V)(0D)))).S("\" fill=\"#2d4a22\" opacity=\"0.15\"/><path d=\"").V(Call(pOv_67, V.Undef, ((V)(R0_376)), ((V)(R0_376)), ((V)(0D)))).S("\" fill=\"#b8324a\"/><path d=\"").V(Call(pOv_67, V.Undef, ((V)(R0_376)), ((V)(R0_376)), ((V)((H_378 * 0.55))))).S("\" fill=\"#d94a5e\"/>").End());
{
double i_393 = 0;
i_393 = 0D;
while (true) {
if (!((i_393 < n_379))) break;
double q0_395 = 0;
double q1_396 = 0;
V p_397 = default;
q0_395 = ((i_393 / n_379) * ToNum(TAU_22));
q1_396 = (((i_393 + 1D) / n_379) * ToNum(TAU_22));
p_397 = Arr();
{
double k_398 = 0;
k_398 = 0D;
while (true) {
if (!((k_398 <= 3D))) break;
PushC(p_397, ref _mc400[7], Call(A_380, V.Undef, ((V)((R0_376 - 1D))), ((V)((q0_395 + (((q1_396 - q0_395) * k_398) / 3D)))), ((V)(H_378))));
k_398++;
}
}
{
double k_401 = 0;
k_401 = 3D;
while (true) {
if (!((k_401 >= 0D))) break;
PushC(p_397, ref _mc400[8], Call(A_380, V.Undef, ((V)(R1_377)), ((V)((q0_395 + (((q1_396 - q0_395) * k_401) / 3D)))), ((V)(H_378))));
k_401--;
}
}
s_381.V(Call(pth_69, V.Undef, p_397, ((V)(string.Concat("fill=\"", (NumTruthy(((double)(ToInt32(i_393) & ToInt32(1D)))) ? "#ffffff" : "#ff5a6e"), "\"")))));
i_393++;
}
}
hl_382 = Arr();
{
double k_403 = 0;
k_403 = 0D;
while (true) {
if (!((k_403 <= 6D))) break;
PushC(hl_382, ref _mc400[9], Call(A_380, V.Undef, ((V)((R0_376 * 0.7))), ((V)((2.3 + (k_403 * 0.22)))), ((V)((H_378 + 0.6)))));
k_403++;
}
}
return ((V)(JsStrBuf.Begin().S(s_381.Str).S("<path d=\"").V(Call(pOv_67, V.Undef, ((V)(R1_377)), ((V)(R1_377)), ((V)(H_378)))).S("\" fill=\"#000000\" opacity=\"0.12\"/><path d=\"M").V(InvokeC(InvokeC(hl_382, "map", ref _mc400[10], P2_30), "join", ref _mc400[11], ((V)("L")))).S("\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.75\"/>").End()));
return default;
}, 0, "bucket", true), Fn((V _arrowThis412, int _argc405, V it_411, V _a408, V _a409, V _a410, V[] _rest406) => {
MC[] _mc429 = _mc;
IC[] _ic414 = _ic;
double sd_413 = 0;
sd_413 = (ToNum(GetC(it_411, "s", ref _ic414[21])) % 7D);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_67, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.1)), ((V)(sd_413)))).S("\" fill=\"#d6ad60\"/><path d=\"").V(Call(pOv_67, V.Undef, ((V)(25D)), ((V)(26D)), ((V)(5D)), ((V)((-1D))), ((V)(0D)), ((V)(0.12)), ((V)((sd_413 + 1D))))).S("\" fill=\"#ecca80\"/><path d=\"").V(Call(pOv_67, V.Undef, ((V)(16D)), ((V)(17D)), ((V)(9D)), ((V)((-3D))), ((V)((-2D))), ((V)(0.15)), ((V)((sd_413 + 2D))))).S("\" fill=\"#f6dea0\"/><path d=\"").V(Call(pOv_67, V.Undef, ((V)(7D)), ((V)(7D)), ((V)(11D)), ((V)((-5D))), ((V)((-4D))))).S("\" fill=\"#fff0c8\" opacity=\"0.9\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(12D)), ((V)((-14D))), ((V)(3D))), Arr(((V)((-14D))), ((V)(10D)), ((V)(2D))), Arr(((V)(6D)), ((V)(18D)), ((V)(4D))), Arr(((V)((-6D))), ((V)((-20D))), ((V)(1D))), Arr(((V)(20D)), ((V)(6D)), ((V)(1D)))), "map", ref _mc429[12], Fn((V _arrowThis428, int _argc415, V _a417, V _a418, V _a419, V _a420, V[] _rest416) => {
V x_423 = default;
V y_425 = default;
V h_427 = default;
{ V _t421 = ListOf(_a417);
{ V _t422 = GetIdx(_t421, 0D);
x_423 = _t422; }
{ V _t424 = GetIdx(_t421, 1D);
y_425 = _t424; }
{ V _t426 = GetIdx(_t421, 2D);
h_427 = _t426; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_67, V.Undef, ((V)(2.2)), ((V)(2.2)), h_427, x_423, y_425)).S("\" fill=\"#b98a46\"/>").End()));
}, 1, "", true)), "join", ref _mc429[13], ((V)("")))).End()));
return default;
}, 1, "sand", true), Fn((V _arrowThis436, int _argc430, V _a432, V _a433, V _a434, V _a435, V[] _rest431) => {
MC[] _mc467 = _mc;
JsStrBuf s_437 = null;
s_437 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(pOv_67, V.Undef, ((V)(31D)), ((V)(32D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.12)), ((V)(2D)))).S("\" fill=\"#a9502a\" opacity=\"0.9\"/><path d=\"").V(Call(pOv_67, V.Undef, ((V)(23D)), ((V)(24D)), ((V)(4D)), ((V)((-2D))), ((V)(0D)), ((V)(0.15)), ((V)(4D)))).S("\" fill=\"#c95f2c\"/>").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-12D))), ((V)(0.4)), ((V)("#ff9a3a")), ((V)(5D))), Arr(((V)(8D)), ((V)((-16D))), ((V)(1.9)), ((V)("#ffcf3a")), ((V)(6D))), Arr(((V)(16D)), ((V)(4D)), ((V)(2.6)), ((V)("#e8623a")), ((V)(5D))), Arr(((V)((-4D))), ((V)(14D)), ((V)(0.9)), ((V)("#ffb84a")), ((V)(6D))), Arr(((V)(2D)), ((V)((-2D))), ((V)(2.2)), ((V)("#d9482a")), ((V)(8D))), Arr(((V)((-18D))), ((V)(6D)), ((V)(1.4)), ((V)("#ffd84a")), ((V)(4D))), Arr(((V)(12D)), ((V)(18D)), ((V)(0.2)), ((V)("#ff8a3a")), ((V)(4D))), Arr(((V)((-8D))), ((V)((-24D))), ((V)(2.9)), ((V)("#e8623a")), ((V)(3D))), Arr(((V)(20D)), ((V)((-10D))), ((V)(1.1)), ((V)("#ffb84a")), ((V)(5D)))), "forEach", ref _mc467[14], Fn((V _arrowThis455, int _argc438, V _a440, V _a441, V _a442, V _a443, V[] _rest439) => {
Tup u_456 = default;
V P_457 = default;
V x_446 = default;
V y_448 = default;
V a_450 = default;
V c_452 = default;
V h_454 = default;
{ V _t444 = ListOf(_a440);
{ V _t445 = GetIdx(_t444, 0D);
x_446 = _t445; }
{ V _t447 = GetIdx(_t444, 1D);
y_448 = _t447; }
{ V _t449 = GetIdx(_t444, 2D);
a_450 = _t449; }
{ V _t451 = GetIdx(_t444, 3D);
c_452 = _t451; }
{ V _t453 = GetIdx(_t444, 4D);
h_454 = _t453; }
}
u_456 = new Tup(((V)(FdLibm.Cos(ToNum(a_450)))), ((V)(FdLibm.Sin(ToNum(a_450)))));
P_457 = Fn((V _arrowThis466, int _argc458, V p_464, V q_465, V _a462, V _a463, V[] _rest459) => {
return Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((ToNum(Add(x_446, ((V)((ToNum(u_456.Get(0)) * ToNum(p_464)))))) - (ToNum(u_456.Get(1)) * ToNum(q_465))))), Add(Add(y_448, ((V)((ToNum(u_456.Get(1)) * ToNum(p_464))))), ((V)((ToNum(u_456.Get(0)) * ToNum(q_465))))), h_454));
}, 2, "", true);
s_437.S("<path d=\"M").V(Call(P_457, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Q").V(Call(P_457, V.Undef, ((V)((-2D))), ((V)(6D)))).S(" ").V(Call(P_457, V.Undef, ((V)(10D)), ((V)(0D)))).S("Q").V(Call(P_457, V.Undef, ((V)((-2D))), ((V)((-6D))))).S(" ").V(Call(P_457, V.Undef, ((V)((-10D))), ((V)(0D)))).S("Z\" fill=\"").V(c_452).S("\" stroke=\"#8a3416\" stroke-width=\"0.9\"/><path d=\"M").V(Call(P_457, V.Undef, ((V)((-9D))), ((V)(0D)))).S("L").V(Call(P_457, V.Undef, ((V)(9D)), ((V)(0D)))).S("\" stroke=\"#8a3416\" stroke-width=\"0.8\" opacity=\"0.6\"/>");
return default;
}, 1, "", true));
return ((V)(s_437.Str));
return default;
}, 0, "leaves", true), Fn((V _arrowThis475, int _argc468, V it_474, V _a471, V _a472, V _a473, V[] _rest469) => {
IC[] _ic476 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_64, "mud", ref _ic476[22]), "hs", ref _ic476[23]), ((V)((ToNum(GetC(GetC(DEF_64, "mud", ref _ic476[24]), "hw", ref _ic476[25])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_474, "s", ref _ic476[26])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_64, "mud", ref _ic476[27]), "hs", ref _ic476[28])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_64, "mud", ref _ic476[29]), "hw", ref _ic476[30])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_474, "s", ref _ic476[31])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true), Fn((V _arrowThis484, int _argc477, V it_483, V _a480, V _a481, V _a482, V[] _rest478) => {
IC[] _ic485 = _ic;
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_64, "slick", ref _ic485[32]), "hs", ref _ic485[33]), ((V)((ToNum(GetC(GetC(DEF_64, "slick", ref _ic485[34]), "hw", ref _ic485[35])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_483, "s", ref _ic485[36])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true), Fn((V _arrowThis492, int _argc486, V _a488, V _a489, V _a490, V _a491, V[] _rest487) => {
MC[] _mc505 = _mc;
double w_493 = 0;
double a_494 = 0;
double bw_495 = 0;
JsStrBuf s_496 = null;
w_493 = (0.27 * HW_28);
a_494 = 80D;
bw_495 = (w_493 - 11D);
s_496 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(pRr_68, V.Undef, ((V)(a_494)), ((V)(w_493)), ((V)(0D)), ((V)(12D)))).S("\" fill=\"#b8641c\"/><path d=\"").V(Call(pRr_68, V.Undef, ((V)((a_494 - 3D))), ((V)((w_493 - 3D))), ((V)(0.6)), ((V)(10D)))).S("\" fill=\"#ffc531\"/><path class=\"ygs-glow\" d=\"").V(Call(pRr_68, V.Undef, ((V)((a_494 - 9D))), ((V)((w_493 - 8D))), ((V)(1D)), ((V)(7D)))).S("\" fill=\"#ffe27a\"/>").End());
InvokeC(Arr(((V)((-44D))), ((V)((-4D))), ((V)(36D))), "forEach", ref _mc505[15], Fn((V _arrowThis504, int _argc497, V d_503, V _a500, V _a501, V _a502, V[] _rest498) => {
s_496.V(Call(pth_69, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((ToNum(d_503) - 8D))), ((V)((-bw_495))), ((V)(1.4))), Call(G3_31, V.Undef, Add(d_503, ((V)(16D))), ((V)(0D)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_503) - 8D))), ((V)(bw_495)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_503) - 22D))), ((V)(bw_495)), ((V)(1.4))), Call(G3_31, V.Undef, Add(d_503, ((V)(2D))), ((V)(0D)), ((V)(1.4))), Call(G3_31, V.Undef, ((V)((ToNum(d_503) - 22D))), ((V)((-bw_495))), ((V)(1.4)))), ((V)("fill=\"#ff6a1a\" stroke=\"#fff4c2\" stroke-width=\"1.6\" stroke-linejoin=\"round\""))));
return default;
}, 1, "", true));
return ((V)(s_496.Str));
return default;
}, 0, "gold", true), Fn((V _arrowThis513, int _argc506, V it_512, V _a509, V _a510, V _a511, V[] _rest507) => {
IC[] _ic521 = _ic;
double w_514 = 0;
double a_515 = 0;
double H_516 = 0;
V h_517 = default;
V ln_518 = default;
V s_519 = default;
double bw_520 = 0;
w_514 = (ToNum((GetC(it_512, "hw", ref _ic521[37]) is var _t522 && Truthy(_t522) ? _t522 : ((V)(0.87)))) * HW_28);
a_515 = 40D;
H_516 = 30D;
h_517 = Fn((V _arrowThis530, int _argc523, V ds_529, V _a526, V _a527, V _a528, V[] _rest524) => {
return ((V)(((ToNum(Add(ds_529, ((V)(a_515)))) / (2D * a_515)) * H_516)));
}, 1, "", true);
ln_518 = ((V)("stroke=\"#5c3a1c\" stroke-width=\"1.6\" stroke-linejoin=\"round\""));
s_519 = Add(Add(Call(pth_69, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_515))), ((V)((-w_514))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)((-w_514))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)((-w_514))), ((V)(H_516)))), ((V)(JsStrBuf.Begin().S("fill=\"#8a5428\" ").V(ln_518).End()))), Call(pth_69, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(a_515)), ((V)((-w_514))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)(w_514)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)(w_514)), ((V)(H_516))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)((-w_514))), ((V)(H_516)))), ((V)(JsStrBuf.Begin().S("fill=\"#a86c38\" ").V(ln_518).End())))), Call(pth_69, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-a_515))), ((V)((-w_514))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)((-w_514))), ((V)(H_516))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)(w_514)), ((V)(H_516))), Call(G3_31, V.Undef, ((V)((-a_515))), ((V)(w_514)), ((V)(0D)))), ((V)(JsStrBuf.Begin().S("fill=\"#e2ad74\" ").V(ln_518).End()))));
{
double ds_531 = 0;
ds_531 = ((-a_515) + 16D);
while (true) {
if (!((ds_531 < (a_515 - 6D)))) break;
s_519 = ((V)(JsStrBuf.Begin().V(s_519).S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_531)), ((V)(((-w_514) + 1D))), Call(h_517, V.Undef, ((V)(ds_531)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_531)), ((V)((w_514 - 1D))), Call(h_517, V.Undef, ((V)(ds_531)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>").End()));
ds_531 = (ds_531 + 16D);
}
}
bw_520 = Min((w_514 - 8D), 30D);
s_519 = Add(s_519, Add(Call(pth_69, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((a_515 - 9D))), ((V)((-w_514))), Call(h_517, V.Undef, ((V)((a_515 - 9D))))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)((-w_514))), ((V)(H_516))), Call(G3_31, V.Undef, ((V)(a_515)), ((V)(w_514)), ((V)(H_516))), Call(G3_31, V.Undef, ((V)((a_515 - 9D))), ((V)(w_514)), Call(h_517, V.Undef, ((V)((a_515 - 9D)))))), ((V)("fill=\"#ffd84a\""))), Call(pth_69, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-14D))), ((V)((-bw_520))), Add(Call(h_517, V.Undef, ((V)((-14D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(14D)), ((V)(0D)), Add(Call(h_517, V.Undef, ((V)(14D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-14D))), ((V)(bw_520)), Add(Call(h_517, V.Undef, ((V)((-14D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-26D))), ((V)(bw_520)), Add(Call(h_517, V.Undef, ((V)((-26D)))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)(2D)), ((V)(0D)), Add(Call(h_517, V.Undef, ((V)(2D))), ((V)(0.5)))), Call(G3_31, V.Undef, ((V)((-26D))), ((V)((-bw_520))), Add(Call(h_517, V.Undef, ((V)((-26D)))), ((V)(0.5))))), ((V)("fill=\"#ffffff\" opacity=\"0.9\"")))));
return s_519;
return default;
}, 1, "ramp", true));
tree_71 = Fn((V _arrowThis542, int _argc533, V k_539, V c1_540, V c2_541, V _a538, V[] _rest534) => {
MC[] _mc557 = _mc;
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_539)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_539)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_539)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_539)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_539)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _mc557[16], Fn((V _arrowThis556, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
V x_551 = default;
V y_553 = default;
V r_555 = default;
{ V _t549 = ListOf(_a545);
{ V _t550 = GetIdx(_t549, 0D);
x_551 = _t550; }
{ V _t552 = GetIdx(_t549, 1D);
y_553 = _t552; }
{ V _t554 = GetIdx(_t549, 2D);
r_555 = _t554; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_551) * ToNum(k_539)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_553) * ToNum(k_539)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_555) * ToNum(k_539)))))).S("\" fill=\"").V(c1_540).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc557[17], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_539)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_539)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_539)))))).S("\" fill=\"").V(c2_541).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_539)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_539)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_539)))))).S("\" fill=\"").V(c2_541).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_72 = Fn((V _arrowThis566, int _argc558, V k_564, V c_565, V _a562, V _a563, V[] _rest559) => {
MC[] _mc581 = _mc;
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_564)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _mc581[18], Fn((V _arrowThis580, int _argc567, V _a569, V _a570, V _a571, V _a572, V[] _rest568) => {
V x_575 = default;
V y_577 = default;
V r_579 = default;
{ V _t573 = ListOf(_a569);
{ V _t574 = GetIdx(_t573, 0D);
x_575 = _t574; }
{ V _t576 = GetIdx(_t573, 1D);
y_577 = _t576; }
{ V _t578 = GetIdx(_t573, 2D);
r_579 = _t578; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_575) * ToNum(k_564)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_577) * ToNum(k_564)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_579) * ToNum(k_564)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _mc581[19], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_564)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_564)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_564)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_565) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _mc581[20], Fn((V _arrowThis593, int _argc582, V _a584, V _a585, V _a586, V _a587, V[] _rest583) => {
V x_590 = default;
V y_592 = default;
{ V _t588 = ListOf(_a584);
{ V _t589 = GetIdx(_t588, 0D);
x_590 = _t589; }
{ V _t591 = GetIdx(_t588, 1D);
y_592 = _t591; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_590) * ToNum(k_564)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_592) * ToNum(k_564)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_564)))))).S("\" fill=\"").V(c_565).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc581[21], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_73 = Fn((V _arrowThis601, int _argc594, V sd_600, V _a597, V _a598, V _a599, V[] _rest595) => {
V R_602 = default;
JsStrBuf s_603 = null;
R_602 = Call(rnd_37, V.Undef, sd_600);
s_603 = JsStrBuf.Local("");
{
double i_604 = 0;
i_604 = 0D;
while (true) {
if (!((i_604 < 5D))) break;
double x_606 = 0;
double y_607 = 0;
double h_608 = 0;
V c_609 = default;
x_606 = ((ToNum(Call(R_602, V.Undef)) - 0.5) * 30D);
y_607 = ((ToNum(Call(R_602, V.Undef)) - 0.5) * 10D);
h_608 = (8D + (ToNum(Call(R_602, V.Undef)) * 8D));
c_609 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_604 % 5D));
s_603.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_606)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_607)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_607 - h_608))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_610 = 0;
j_610 = 0D;
while (true) {
if (!((j_610 < 5D))) break;
s_603.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_606 + (FdLibm.Cos((j_610 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_607 - h_608) + (FdLibm.Sin((j_610 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_609).S("\"/>");
j_610++;
}
}
s_603.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_606)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_607 - h_608))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_604++;
}
}
return ((V)(s_603.Str));
return default;
}, 1, "", true);
pinwheel_74 = Fn((V _arrowThis619, int _argc612, V c_618, V _a615, V _a616, V _a617, V[] _rest613) => {
MC[] _mc629 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _mc629[22], Fn((V _arrowThis628, int _argc620, V a_626, V i_627, V _a624, V _a625, V[] _rest621) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_626).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_618, ((V)("#ffffff")), c_618, ((V)("#ffd84a"))), i_627)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _mc629[23], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_75 = Fn((V _arrowThis636, int _argc630, V _a632, V _a633, V _a634, V _a635, V[] _rest631) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_76 = Fn((V _arrowThis643, int _argc637, V _a639, V _a640, V _a641, V _a642, V[] _rest638) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_77 = Fn((V _arrowThis650, int _argc644, V _a646, V _a647, V _a648, V _a649, V[] _rest645) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_78 = Fn((V _arrowThis657, int _argc651, V _a653, V _a654, V _a655, V _a656, V[] _rest652) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_79 = Fn((V _arrowThis664, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
MC[] _mc675 = _mc;
IC[] _ic674 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic674[38]), V.Undef, ((V)(10D)))).V, "map", ref _mc675[24], Fn((V _arrowThis673, int _argc665, V __671, V i_672, V _a669, V _a670, V[] _rest666) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_672) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _mc675[25], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_80 = Fn((V _arrowThis682, int _argc676, V _a678, V _a679, V _a680, V _a681, V[] _rest677) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_81 = Fn((V _arrowThis689, int _argc683, V _a685, V _a686, V _a687, V _a688, V[] _rest684) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_82 = Fn((V _arrowThis696, int _argc690, V _a692, V _a693, V _a694, V _a695, V[] _rest691) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_83 = Fn((V _arrowThis703, int _argc697, V _a699, V _a700, V _a701, V _a702, V[] _rest698) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_84 = Fn((V _arrowThis711, int _argc704, V len_710, V _a707, V _a708, V _a709, V[] _rest705) => {
V s_712 = default;
V a_713 = default;
V b_714 = default;
V a2_715 = default;
V b2_716 = default;
s_712 = Call(gEl_35, V.Undef, ((V)((ToNum(len_710) / 2D))), ((V)(3D)), ((V)((ToNum(len_710) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_713 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_714 = Call(G3_31, V.Undef, len_710, ((V)(0D)), ((V)(9D)));
a2_715 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_716 = Call(G3_31, V.Undef, len_710, ((V)(0D)), ((V)(18D)));
s_712 = ((V)(JsStrBuf.Begin().V(s_712).S("<path d=\"M").V(Call(P2_30, V.Undef, a_713)).S("L").V(Call(P2_30, V.Undef, b_714)).S("M").V(Call(P2_30, V.Undef, a2_715)).S("L").V(Call(P2_30, V.Undef, b2_716)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_717 = 0;
d_717 = 0D;
while (true) {
if (!(Le(((V)(d_717)), len_710))) break;
Tup q_719 = default;
q_719 = CallT(G3_31, V.Undef, ((V)(d_717)), ((V)(0D)), ((V)(0D)));
s_712 = ((V)(JsStrBuf.Begin().V(s_712).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_719.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_719.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_719.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_719.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_719.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_719.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_719.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_719.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_717 = (d_717 + 14D);
}
}
return s_712;
return default;
}, 1, "", true);
bed_85 = Fn((V _arrowThis727, int _argc720, V sd_726, V _a723, V _a724, V _a725, V[] _rest721) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_726)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_73, V.Undef, sd_726)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _mc4005[528], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_66).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[25], _ln[25], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[26], _ln[26], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[27], _ln[27], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[28], _ln[28], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self728, int _argc729, V ctx_735, V _a732, V _a733, V _a734, V[] _rest730) => {
MC[] _mc3768 = _mc;
IC[] _ic3436 = _ic;
V bg_736 = default;
V fg_737 = default;
V W_738 = default;
V H_739 = default;
V look_740 = default;
V slideBg_741 = default;
V wL_742 = default;
V gMow_743 = default;
V gLawn_744 = default;
V gLawnFar_745 = default;
V skyR_746 = default;
V wB_747 = default;
V gCloud_748 = default;
V gStart_749 = default;
V gGround_750 = default;
V gEnd_751 = default;
V gDecal_752 = default;
V gShadow_753 = default;
V gBack_754 = default;
V scB_755 = default;
V wF_756 = default;
V gStartF_757 = default;
V gFront_758 = default;
V gNear_759 = default;
V gEndF_760 = default;
V gLawnNear_761 = default;
V gCloudF_762 = default;
V scF_763 = default;
V speedL_764 = default;
V hud_765 = default;
V meSh_766 = default;
V stands_767 = default;
V riderD_768 = default;
V sortIn_769 = default;
V addStand_770 = default;
V dropStand_771 = default;
V chunks_772 = default;
V Lp_773 = default;
V post_774 = default;
V spans_775 = default;
V qh_776 = default;
V strip_777 = default;
V surface_778 = default;
Tup SHL_779 = default;
V edge2_780 = default;
V shadow_781 = default;
V farWall_782 = default;
V nearSide_783 = default;
V addGround_784 = default;
V ins_785 = default;
V cloud_786 = default;
V buildChunk_787 = default;
V dropChunk_788 = default;
V ensure_789 = default;
V buildStatic_790 = default;
V items_791 = default;
double nextI_792 = 0;
V alive_793 = default;
V gen_794 = default;
V spawn_795 = default;
V despawn_796 = default;
V feed_797 = default;
V sp_798 = default;
V ARC_799 = default;
double arcL_800 = 0;
V spArc_801 = default;
V spTx_802 = default;
V tierG_803 = default;
V tierR_804 = default;
V tierTx_805 = default;
double spK_806 = 0;
V meter_807 = default;
V nStreak_808 = default;
double NLINES_809 = 0;
V lines_810 = default;
V flash_811 = default;
V AU_812 = default;
V windOn_813 = default;
V windSet_814 = default;
V windOff_815 = default;
V me_816 = default;
V C0_817 = default;
V C1_818 = default;
V RIDE0_819 = default;
V RIDE1_820 = default;
double Z0_821 = 0;
V tNow_822 = default;
V friends_823 = default;
V pool_824 = default;
V dive_825 = default;
V WINGED_826 = default;
V HUP_827 = default;
V st_828 = default;
V scr_829 = default;
V pad_830 = default;
V padOn_831 = default;
V lane_832 = default;
V reset_833 = default;
V drag_834 = default;
V api_835 = default;
V botSteer_836 = default;
V hits_837 = default;
V launch_838 = default;
V transition_839 = default;
V AC2_840 = default;
V NOAC_841 = default;
V snd_842 = default;
V beep_843 = default;
V diveScene_844 = default;
V poolScene_845 = default;
V camera_846 = default;
V place_847 = default;
V hud__848 = default;
if (_self728.IsNullish) _self728 = GlobalV;
sortIn_769 = Fn((V _self849, int _argc850, V o_856, V fr_857, V _a854, V _a855, V[] _rest851) => {
MC[] _mc863 = _mc;
IC[] _ic861 = _ic;
V par_858 = default;
V @ref_859 = default;
if (_self849.IsNullish) _self849 = GlobalV;
par_858 = (Truthy(fr_857) ? gFront_758 : gBack_754);
@ref_859 = V.Null;
{
V c_860 = default;
c_860 = GetC(par_858, "firstChild", ref _ic861[39]);
while (true) {
if (!(Truthy(c_860))) break;
if (Gt(GetC(c_860, "_d", ref _ic861[40]), GetC(o_856, "d", ref _ic861[41]))) {
@ref_859 = c_860;
break;
}
c_860 = GetC(c_860, "nextSibling", ref _ic861[42]);
}
}
SetC(GetC(o_856, "el", ref _ic861[44]), "_d", GetC(o_856, "d", ref _ic861[43]), ref _ic861[45]);
InvokeC(par_858, "insertBefore", ref _mc863[26], GetC(o_856, "el", ref _ic861[46]), @ref_859);
SetC(o_856, "fr", fr_857, ref _ic861[47]);
return default;
}, 2, "sortIn", false);
addStand_770 = Fn((V _self864, int _argc865, V html_871, V s_872, V l_873, V h_874, V[] _rest866) => {
MC[] _mc879 = _mc;
IC[] _ic878 = _ic;
V el_875 = default;
V o_876 = default;
if (_self864.IsNullish) _self864 = GlobalV;
el_875 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[29], _ln[29], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_872, l_873, (h_874 is var _t877 && Truthy(_t877) ? _t877 : ((V)(0D)))))).S(")").End()))));
SetC(el_875, "innerHTML", html_871, ref _ic878[48]);
o_876 = Lit(ref _sh[30], _ln[30], el_875, CallT(Wp_29, V.Undef, s_872, l_873, ((V)(0D))).Get(1), V.Null);
PushC(stands_767, ref _mc879[27], o_876);
Call(sortIn_769, V.Undef, o_876, (Gt(GetC(o_876, "d", ref _ic878[49]), riderD_768) ? V.True : V.False));
return o_876;
return default;
}, 4, "addStand", false);
dropStand_771 = Fn((V _self880, int _argc881, V o_887, V _a884, V _a885, V _a886, V[] _rest882) => {
MC[] _mc890 = _mc;
IC[] _ic889 = _ic;
V i_888 = default;
if (_self880.IsNullish) _self880 = GlobalV;
InvokeC(GetC(o_887, "el", ref _ic889[50]), "remove", ref _mc890[28]);
i_888 = InvokeC(stands_767, "indexOf", ref _mc890[29], o_887);
if (GeN(i_888, 0D)) {
InvokeC(stands_767, "splice", ref _mc890[30], i_888, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_778 = Fn((V _self891, int _argc892, V a_898, V b_899, V _a896, V _a897, V[] _rest893) => {
MC[] _mc914 = _mc;
IC[] _ic903 = _ic;
V L_900 = default;
JsStrBuf d_901 = null;
V R_902 = default;
if (_self891.IsNullish) _self891 = GlobalV;
L_900 = GetK(LOOK_65, look_740);
d_901 = new JsStrBuf("");
if (Le(b_899, a_898)) {
return ((V)(d_901.Str));
}
if (Truthy(GetC(L_900, "bands", ref _ic903[51]))) {
V n_904 = default;
n_904 = GetLen(GetC(L_900, "bands", ref _ic903[52]));
InvokeC(GetC(L_900, "bands", ref _ic903[53]), "forEach", ref _mc914[31], Fn((V _arrowThis913, int _argc905, V c_911, V i_912, V _a909, V _a910, V[] _rest906) => {
d_901.S("<path d=\"").V(Call(qh_776, V.Undef, a_898, b_899, ((V)(((-1D) + ((2D * ToNum(i_912)) / ToNum(n_904))))), ((V)(((-1D) + ((2D * ToNum(Add(i_912, ((V)(1D))))) / ToNum(n_904))))), ((V)(0D)))).S("\" fill=\"").V(c_911).S("\" stroke=\"").V(c_911).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_915 = 0;
s_915 = (System.Math.Floor((ToNum(a_898) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_915)), b_899))) break;
double x0_917 = 0;
double x1_918 = 0;
x0_917 = Max(s_915, ToNum(a_898));
x1_918 = Min((s_915 + 36D), ToNum(b_899));
d_901.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_917)), ((V)(x1_918)), ((V)((-1D))), ((V)(1D)), Call(HS_61, V.Undef, ((V)(x0_917))), Call(HS_61, V.Undef, ((V)(x1_918))))).S("\" fill=\"").V(GetIdx(GetC(L_900, "planks", ref _ic903[54]), ((double)(ToInt32(Round((s_915 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_900, "seam", ref _ic903[55])).S("\" stroke-width=\"1\"/>");
s_915 = (s_915 + 36D);
}
}
}
{
foreach (V _k919 in new JsIter(Arr(((V)((-0.3))), ((V)(0.3))))) {
V lb_920 = default;
lb_920 = _k919;
{
double s_921 = 0;
s_921 = (System.Math.Floor((ToNum(a_898) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_921)), b_899))) break;
double x0_923 = 0;
double x1_924 = 0;
x0_923 = Max(s_921, ToNum(a_898));
x1_924 = Min((s_921 + 42D), ToNum(b_899));
if ((x1_924 > x0_923)) {
d_901.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_923)), ((V)(x1_924)), ((V)((ToNum(lb_920) - 0.04))), Add(lb_920, ((V)(0.04))), Call(HS_61, V.Undef, ((V)(x0_923))), Call(HS_61, V.Undef, ((V)(x1_924))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_900, "lane", ref _ic903[56]) is var _t925 && Truthy(_t925) ? _t925 : ((V)(1D)))).S("\"/>");
}
s_921 = (s_921 + 70D);
}
}
}
}
{
foreach (V _k926 in new JsIter(LANES_39)) {
V lc_927 = default;
lc_927 = _k926;
{
double s_928 = 0;
s_928 = ((System.Math.Ceiling((ToNum(a_898) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_928 + 30D))), b_899))) break;
d_901.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_928)), ((V)((ToNum(lc_927) - 0.22))), Call(HS_61, V.Undef, ((V)(s_928)))), Call(Wp_29, V.Undef, ((V)((s_928 + 22D))), lc_927, Call(HS_61, V.Undef, ((V)((s_928 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_928)), Add(lc_927, ((V)(0.22))), Call(HS_61, V.Undef, ((V)(s_928)))), Call(Wp_29, V.Undef, ((V)((s_928 - 12D))), Add(lc_927, ((V)(0.22))), Call(HS_61, V.Undef, ((V)((s_928 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_928 + 10D))), lc_927, Call(HS_61, V.Undef, ((V)((s_928 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_928 - 12D))), ((V)((ToNum(lc_927) - 0.22))), Call(HS_61, V.Undef, ((V)((s_928 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_900, "arrow", ref _ic903[57]) is var _t930 && Truthy(_t930) ? _t930 : ((V)(0.55)))).S("\"/>");
s_928 = (s_928 + 210D);
}
}
}
}
{
double s_931 = 0;
s_931 = (System.Math.Ceiling((ToNum(a_898) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_931)), b_899))) break;
V seam_933 = default;
seam_933 = (((s_931 % 150D) == 0D) ? V.True : V.False);
d_901.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_931)), ((V)((-1D))), Call(HS_61, V.Undef, ((V)(s_931)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_931)), ((V)(1D)), Call(HS_61, V.Undef, ((V)(s_931)))))).S("\" stroke=\"").V(GetC(L_900, "seam", ref _ic903[58])).S("\" stroke-width=\"").N((Truthy(seam_933) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_933) ? 0.75 : 0.45)).S("\"/>");
s_931 = (s_931 + 50D);
}
}
R_902 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_898)) + 7D))));
{
double k_934 = 0;
k_934 = 0D;
while (true) {
if (!((k_934 < 4D))) break;
V s_936 = default;
double l_937 = 0;
V e_938 = default;
s_936 = Add(a_898, ((V)((ToNum(Call(R_902, V.Undef)) * (ToNum(b_899) - ToNum(a_898))))));
l_937 = ((-0.8) + (ToNum(Call(R_902, V.Undef)) * 1.6));
e_938 = Add(Add(s_936, ((V)(26D))), ((V)((ToNum(Call(R_902, V.Undef)) * 20D))));
if (Lt(Add(s_936, ((V)(40D))), b_899)) {
d_901.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_936, ((V)(l_937)), Call(HS_61, V.Undef, s_936)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_938, ((V)(l_937)), Call(HS_61, V.Undef, e_938)))).S("\" stroke=\"").V(GetC(L_900, "shine", ref _ic903[59])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_934++;
}
}
return ((V)(d_901.Str));
return default;
}, 2, "surface", false);
addGround_784 = Fn((V _self939, int _argc940, V html_946, V s_947, V l_948, V _a945, V[] _rest941) => {
MC[] _mc956 = _mc;
IC[] _ic953 = _ic;
V par_949 = default;
V d_950 = default;
V el_951 = default;
V @ref_952 = default;
if (_self939.IsNullish) _self939 = GlobalV;
par_949 = (GtN(l_948, 0D) ? gLawnFar_745 : gLawnNear_761);
d_950 = CallT(Wp_29, V.Undef, s_947, l_948, ((V)(0D))).Get(1);
el_951 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[31], _ln[31], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_947, l_948, ((V)(0D))))).S(")").End()))));
SetC(el_951, "innerHTML", html_946, ref _ic953[60]);
SetC(el_951, "_d", d_950, ref _ic953[61]);
@ref_952 = V.Null;
{
V c_954 = default;
c_954 = GetC(par_949, "firstChild", ref _ic953[62]);
while (true) {
if (!(Truthy(c_954))) break;
if (Gt(GetC(c_954, "_d", ref _ic953[63]), d_950)) {
@ref_952 = c_954;
break;
}
c_954 = GetC(c_954, "nextSibling", ref _ic953[64]);
}
}
InvokeC(par_949, "insertBefore", ref _mc956[32], el_951, @ref_952);
return Lit(ref _sh[32], _ln[32], el_951);
return default;
}, 3, "addGround", false);
buildChunk_787 = Fn((V _self957, int _argc958, V i_964, V _a961, V _a962, V _a963, V[] _rest959) => {
MC[] _mc1033 = _mc;
IC[] _ic1014 = _ic;
double s0_965 = 0;
double s1_966 = 0;
V R_967 = default;
V sec_968 = default;
JsStrBuf d_969 = null;
JsStrBuf dn_970 = null;
JsStrBuf dc_971 = null;
V dcf_972 = default;
V clear_973 = default;
V gl_974 = default;
V g_975 = default;
V gn_976 = default;
V gc_977 = default;
V gcf_978 = default;
V st_979 = default;
double n_980 = 0;
if (_self957.IsNullish) _self957 = GlobalV;
s0_965 = (ToNum(i_964) * CS_45);
s1_966 = (s0_965 + CS_45);
R_967 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_964) * 37D)))));
sec_968 = Call(secAt_58, V.Undef, ((V)(s0_965)));
d_969 = JsStrBuf.Local("");
dn_970 = JsStrBuf.Local("");
dc_971 = JsStrBuf.Local("");
dcf_972 = ((V)(""));
clear_973 = Fn((V _arrowThis989, int _argc981, V s_987, V lp_988, V _a985, V _a986, V[] _rest982) => {
return ((((LtN(s_987, 60D) && GtN(s_987, (T0_54 - 170D))) && GtN(lp_988, (-170D))) && LtN(lp_988, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_990 = 0;
k_990 = 0D;
while (true) {
if (!((k_990 < 4D))) break;
double s_992 = 0;
double lp_993 = 0;
s_992 = (s0_965 + (ToNum(Call(R_967, V.Undef)) * CS_45));
lp_993 = ((k_990 > 1D) ? ((-90D) - (ToNum(Call(R_967, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_967, V.Undef)) * 380D)));
if (Truthy(Call(clear_973, V.Undef, ((V)(s_992)), ((V)(lp_993))))) {
goto _cont991;
}
d_969.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_967, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_967, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_990)), i_964))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_992)), ((V)(H994(lp_993))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_990) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont991: ;
k_990++;
}
}
{
double k_996 = 0;
k_996 = 0D;
while (true) {
if (!((k_996 < 26D))) break;
double s_998 = 0;
double lp_999 = 0;
Tup p_1000 = default;
double q_1001 = 0;
s_998 = (s0_965 + (ToNum(Call(R_967, V.Undef)) * CS_45));
lp_999 = ((k_996 < 11D) ? ((-75D) - (ToNum(Call(R_967, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_967, V.Undef)) * 420D)));
p_1000 = CallT(Wp_29, V.Undef, ((V)(s_998)), ((V)(H994(lp_999))), ((V)(0D)));
q_1001 = (0.8 + (ToNum(Call(R_967, V.Undef)) * 0.5));
if (Truthy(Call(clear_973, V.Undef, ((V)(s_998)), ((V)(lp_999))))) {
goto _cont997;
}
d_969.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_1000.Get(0)) - (4D * q_1001)))))).S(" ").V(Call(r2_20, V.Undef, p_1000.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1001))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1001))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1001))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1001))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1001))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1001))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1001))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1001))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont997: ;
k_996++;
}
}
{
double k_1002 = 0;
k_1002 = 0D;
while (true) {
if (!((k_1002 < 8D))) break;
double s_1004 = 0;
double lp_1005 = 0;
Tup p_1006 = default;
V c_1007 = default;
s_1004 = (s0_965 + (ToNum(Call(R_967, V.Undef)) * CS_45));
lp_1005 = (LtN(Call(R_967, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_967, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_967, V.Undef)) * 380D)));
p_1006 = CallT(Wp_29, V.Undef, ((V)(s_1004)), ((V)(H994(lp_1005))), ((V)(0D)));
c_1007 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_1002 % 4D));
if (Truthy(Call(clear_973, V.Undef, ((V)(s_1004)), ((V)(lp_1005))))) {
goto _cont1003;
}
{
double j_1008 = 0;
j_1008 = 0D;
while (true) {
if (!((j_1008 < 5D))) break;
d_969.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_1006.Get(0), ((V)((FdLibm.Cos((j_1008 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_1006.Get(1), ((V)((FdLibm.Sin((j_1008 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_1007).S("\"/>");
j_1008++;
}
}
_cont1003: ;
k_1002++;
}
}
if (SEqS(sec_968, "farm")) {
{
double k_1010 = 0;
k_1010 = 0D;
while (true) {
if (!((k_1010 < 2D))) break;
double s_1012 = 0;
double lp_1013 = 0;
s_1012 = (s0_965 + (ToNum(Call(R_967, V.Undef)) * CS_45));
lp_1013 = (120D + (ToNum(Call(R_967, V.Undef)) * 200D));
d_969.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_1010)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1012)), ((V)(H994(lp_1013))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_1010++;
}
}
}
if (((s0_965 < RS_47) && (s1_966 > SD0_55))) {
d_969.V(Call(shadow_781, V.Undef, ((V)(Max(s0_965, SD0_55))), ((V)(Min(s1_966, RS_47)))));
}
gl_974 = Call(ins_785, V.Undef, gLawn_744, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_964);
SetC(gl_974, "innerHTML", ((V)(d_969.Str)), ref _ic1014[65]);
d_969.Set("");
if (((s0_965 < RS_47) && (s1_966 > SD0_55))) {
double a_1015 = 0;
double b_1016 = 0;
a_1015 = Max(s0_965, SD0_55);
b_1016 = Min(s1_966, RS_47);
d_969.V(Add(Call(surface_778, V.Undef, ((V)(a_1015)), ((V)(b_1016))), Call(farWall_782, V.Undef, ((V)(a_1015)), ((V)(b_1016)))));
dn_970.V(Call(nearSide_783, V.Undef, ((V)(a_1015)), ((V)(b_1016))));
}
g_975 = Call(ins_785, V.Undef, gGround_750, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_964);
SetC(g_975, "innerHTML", ((V)(d_969.Str)), ref _ic1014[66]);
gn_976 = Call(ins_785, V.Undef, gNear_759, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_964);
SetC(gn_976, "innerHTML", ((V)(dn_970.Str)), ref _ic1014[67]);
{
double k_1017 = 0;
k_1017 = 0D;
while (true) {
if (!((k_1017 < 5D))) break;
double s_1019 = 0;
V hs_1020 = default;
V far_1021 = default;
double l_1022 = 0;
double h_1023 = 0;
double q_1024 = 0;
s_1019 = (s0_965 + (ToNum(Call(R_967, V.Undef)) * CS_45));
hs_1020 = Call(HS_61, V.Undef, ((V)(s_1019)));
far_1021 = (LtN(Call(R_967, V.Undef), 0.55) ? V.True : V.False);
l_1022 = (Truthy(far_1021) ? (1.7 + (ToNum(Call(R_967, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_967, V.Undef)) * 2.8)));
h_1023 = ((ToNum(hs_1020) - 70D) - (ToNum(Call(R_967, V.Undef)) * 200D));
q_1024 = (0.7 + (ToNum(Call(R_967, V.Undef)) * 0.8));
if ((GtN(hs_1020, 240D) && (h_1023 > 60D))) {
dc_971.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1019)), ((V)(l_1022)), ((V)(h_1023))))).S(")\">").V(Call(cloud_786, V.Undef, ((V)(q_1024)), ((V)("#d6eaf6")))).S("</g>");
}
k_1017++;
}
}
Call(R_967, V.Undef);
Call(R_967, V.Undef);
Call(R_967, V.Undef);
Call(R_967, V.Undef);
Call(R_967, V.Undef);
gc_977 = Call(ins_785, V.Undef, gCloud_748, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_964);
SetC(gc_977, "innerHTML", ((V)(dc_971.Str)), ref _ic1014[68]);
gcf_978 = Call(ins_785, V.Undef, gCloudF_762, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_964);
SetC(gcf_978, "innerHTML", dcf_972, ref _ic1014[69]);
st_979 = Arr();
n_980 = (8D + System.Math.Floor((ToNum(Call(R_967, V.Undef)) * 4D)));
{
double k_1025 = 0;
k_1025 = 0D;
while (true) {
if (!((k_1025 < n_980))) break;
double s_1027 = 0;
V far_1028 = default;
V r_1029 = default;
V html_1030 = default;
V lp_1031 = default;
s_1027 = (s0_965 + (ToNum(Call(R_967, V.Undef)) * CS_45));
far_1028 = (LtN(Call(R_967, V.Undef), 0.62) ? V.True : V.False);
r_1029 = Call(R_967, V.Undef);
html_1030 = V.Undef;
lp_1031 = V.Undef;
if (Truthy(far_1028)) {
lp_1031 = ((V)((95D + (ToNum(Call(R_967, V.Undef)) * 380D))));
html_1030 = (SEqS(sec_968, "farm") ? (LtN(r_1029, 0.6) ? Call(sunflower_79, V.Undef) : Call(tree_71, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_968, "sprinkle") ? (LtN(r_1029, 0.45) ? Call(sprinkler_75, V.Undef) : (LtN(r_1029, 0.7) ? Call(pinwheel_74, V.Undef, ((V)("#5cb8ff"))) : Call(tree_71, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_968, "garden") ? (LtN(r_1029, 0.3) ? Call(birdhouse_76, V.Undef) : (LtN(r_1029, 0.55) ? Call(bush_72, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_1029, 0.65) && GtN(lp_1031, 200D)) ? Call(shed_77, V.Undef) : Call(tree_71, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_1029, 0.5) ? Call(tree_71, V.Undef, ((V)((0.8 + (ToNum(Call(R_967, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_1029, 0.75) ? Call(bush_72, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_74, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_1031 = ((V)(((-85D) - (ToNum(Call(R_967, V.Undef)) * 30D))));
html_1030 = (LtN(r_1029, 0.45) ? Call(flowers_73, V.Undef, ((V)(((ToNum(i_964) * 7D) + k_1025)))) : (LtN(r_1029, 0.55) ? Call(flowers_73, V.Undef, ((V)((((ToNum(i_964) * 7D) + k_1025) + 3D)))) : (LtN(r_1029, 0.65) ? Call(pinwheel_74, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_1025 % 3D))) : ((V)("")))));
if (GeN(r_1029, 0.65)) {
lp_1031 = ((V)(((-140D) - (ToNum(Call(R_967, V.Undef)) * 180D))));
html_1030 = (GtN(r_1029, 0.9) ? Call(tree_71, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_1029, 0.8) ? Call(bush_72, V.Undef, ((V)(1D)), ((V)((SEqS(sec_968, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_1029, 0.72) ? Call(fence_84, V.Undef, ((V)((84D + (Round((ToNum(Call(R_967, V.Undef)) * 3D)) * 14D))))) : Call(bed_85, V.Undef, ((V)(((ToNum(i_964) * 5D) + k_1025)))))));
}
}
if (Truthy((html_1030 is var _t1032 && !Truthy(_t1032) ? _t1032 : (!(Truthy(Call(clear_973, V.Undef, ((V)(s_1027)), lp_1031))) ? V.True : V.False)))) {
PushC(st_979, ref _mc1033[33], Call(addGround_784, V.Undef, html_1030, ((V)(s_1027)), ((V)(H994(ToNum(lp_1031))))));
}
k_1025++;
}
}
InvokeC(chunks_772, "set", ref _mc1033[34], i_964, Lit(ref _sh[33], _ln[33], g_975, gn_976, gl_974, gc_977, gcf_978, st_979));
return default;
}, 1, "buildChunk", false);
dropChunk_788 = Fn((V _self1034, int _argc1035, V i_1041, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
MC[] _mc1043 = _mc;
IC[] _ic1044 = _ic;
V c_1042 = default;
if (_self1034.IsNullish) _self1034 = GlobalV;
c_1042 = InvokeC(chunks_772, "get", ref _mc1043[35], i_1041);
if (!(Truthy(c_1042))) {
return default;
}
InvokeC(GetC(c_1042, "g", ref _ic1044[70]), "remove", ref _mc1043[36]);
InvokeC(GetC(c_1042, "gn", ref _ic1044[71]), "remove", ref _mc1043[37]);
InvokeC(GetC(c_1042, "gl", ref _ic1044[72]), "remove", ref _mc1043[38]);
InvokeC(GetC(c_1042, "gc", ref _ic1044[73]), "remove", ref _mc1043[39]);
InvokeC(GetC(c_1042, "gcf", ref _ic1044[74]), "remove", ref _mc1043[40]);
InvokeC(GetC(c_1042, "st", ref _ic1044[75]), "forEach", ref _mc1043[41], dropStand_771);
InvokeC(chunks_772, "delete", ref _mc1043[42], i_1041);
return default;
}, 1, "dropChunk", false);
ensure_789 = Fn((V _self1045, int _argc1046, V sc_1052, V z_1053, V _a1050, V _a1051, V[] _rest1047) => {
MC[] _mc1057 = _mc;
double a_1054 = 0;
double b_1055 = 0;
if (_self1045.IsNullish) _self1045 = GlobalV;
a_1054 = System.Math.Floor(((ToNum(sc_1052) - (700D / ToNum(z_1053))) / CS_45));
b_1055 = System.Math.Floor((ToNum(Add(sc_1052, ((V)((1300D / ToNum(z_1053)))))) / CS_45));
{
foreach (V _k1056 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_772, "keys", ref _mc1057[43])).V)) {
V i_1058 = default;
i_1058 = _k1056;
if ((LtN(i_1058, a_1054) || GtN(i_1058, b_1055))) {
Call(dropChunk_788, V.Undef, i_1058);
}
}
}
{
double i_1059 = 0;
i_1059 = a_1054;
while (true) {
if (!((i_1059 <= b_1055))) break;
if (!(Truthy(InvokeC(chunks_772, "has", ref _mc1057[44], ((V)(i_1059)))))) {
Call(buildChunk_787, V.Undef, ((V)(i_1059)));
}
i_1059++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_790 = Fn((V _self1061, int _argc1062, V _a1064, V _a1065, V _a1066, V _a1067, V[] _rest1063) => {
MC[] _mc1111 = _mc;
IC[] _ic1100 = _ic;
V L_1068 = default;
JsStrBuf b_1069 = null;
JsStrBuf f_1070 = null;
double a_1071 = 0;
double z_1072 = 0;
double lN_1073 = 0;
double lF_1074 = 0;
double RT_1075 = 0;
V bar_1076 = default;
V fp_1077 = default;
double N_1078 = 0;
V sAt_1079 = default;
JsStrBuf lip_1080 = null;
V edge_1081 = default;
V rev_1082 = default;
V endArt_1083 = default;
V lipB_1084 = default;
JsStrBuf lipF_1085 = null;
V lad_1086 = default;
if (_self1061.IsNullish) _self1061 = GlobalV;
L_1068 = GetK(LOOK_65, look_740);
b_1069 = new JsStrBuf("");
f_1070 = JsStrBuf.Local("");
a_1071 = T0_54;
z_1072 = SD0_55;
lN_1073 = (-1.15);
lF_1074 = 1.15;
RT_1075 = (HT_59 + 56D);
bar_1076 = Fn((V _arrowThis1095, int _argc1087, V pts_1093, V w_1094, V _a1091, V _a1092, V[] _rest1088) => {
MC[] _mc1096 = _mc;
IC[] _ic1097 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_1093, "map", ref _mc1096[45], P2_30), "join", ref _mc1096[46], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1068, "postD", ref _ic1097[76])).S("\" stroke-width=\"").V(Add(w_1094, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_1093, "map", ref _mc1096[47], P2_30), "join", ref _mc1096[48], ((V)("L")))).S("\" stroke=\"").V(GetC(L_1068, "post", ref _ic1097[77])).S("\" stroke-width=\"").V(w_1094).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_1069.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_1071 - 14D))), ((V)((z_1072 + 20D))), ((V)((lN_1073 - 0.15))), ((V)((lF_1074 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_774, V.Undef, L_1068, ((V)(a_1071)), ((V)(lF_1074)), ((V)(0D)), ((V)(RT_1075)), ((V)(7D)))).V(Call(post_774, V.Undef, L_1068, ((V)(a_1071)), ((V)(lN_1073)), ((V)(0D)), ((V)(RT_1075)), ((V)(7D)))).V(Call(post_774, V.Undef, L_1068, ((V)(z_1072)), ((V)(lF_1074)), ((V)(0D)), ((V)(RT_1075)), ((V)(7D))));
{
double h_1098 = 0;
h_1098 = 6D;
while (true) {
if (!(((h_1098 + 80D) < HT_59))) break;
b_1069.V(Add(Add(Add(Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lF_1074)), ((V)(h_1098))), Call(Wp_29, V.Undef, ((V)(z_1072)), ((V)(lF_1074)), ((V)((h_1098 + 80D))))), ((V)(3D))), Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1072)), ((V)(lF_1074)), ((V)(h_1098))), Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lF_1074)), ((V)((h_1098 + 80D))))), ((V)(3D)))), Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lN_1073)), ((V)(h_1098))), Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lF_1074)), ((V)((h_1098 + 80D))))), ((V)(3D)))), Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lF_1074)), ((V)(h_1098))), Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lN_1073)), ((V)((h_1098 + 80D))))), ((V)(3D)))));
h_1098 = (h_1098 + 92D);
}
}
b_1069.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_1071)), ((V)(z_1072)), ((V)(lN_1073)), ((V)(lF_1074)), ((V)(HT_59)))).S("\" fill=\"").V(GetC(L_1068, "deck", ref _ic1100[78])).S("\" stroke=\"").V(GetC(L_1068, "postD", ref _ic1100[79])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_1101 = 0;
s_1101 = (a_1071 + 22D);
while (true) {
if (!((s_1101 < (z_1072 - 5D)))) break;
b_1069.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1101)), ((V)(lN_1073)), ((V)(HT_59))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_1101)), ((V)(lF_1074)), ((V)(HT_59))))).S("\" stroke=\"").V(GetC(L_1068, "postD", ref _ic1100[80])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_1101 = (s_1101 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc1111[49], Fn((V _arrowThis1110, int _argc1103, V h_1109, V _a1106, V _a1107, V _a1108, V[] _rest1104) => {
b_1069.V(Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lN_1073)), Add(((V)(HT_59)), h_1109)), Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lF_1074)), Add(((V)(HT_59)), h_1109)), Call(Wp_29, V.Undef, ((V)(z_1072)), ((V)(lF_1074)), Add(((V)(HT_59)), h_1109))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_1112 = 0;
l_1112 = (lN_1073 + 0.38);
while (true) {
if (!((l_1112 < (lF_1074 - 0.1)))) break;
b_1069.V(Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(l_1112)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(l_1112)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
l_1112 = (l_1112 + 0.38);
}
}
{
double s_1114 = 0;
s_1114 = (a_1071 + 30D);
while (true) {
if (!((s_1114 < (z_1072 - 8D)))) break;
b_1069.V(Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_1114)), ((V)(lF_1074)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(s_1114)), ((V)(lF_1074)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
s_1114 = (s_1114 + 30D);
}
}
b_1069.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1072)), ((V)(lF_1074)), ((V)((RT_1075 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_1072)), ((V)(lF_1074)), ((V)((RT_1075 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1068, "bands", ref _ic1100[82])) ? GetI(GetC(L_1068, "bands", ref _ic1100[81]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_1068, "postD", ref _ic1100[83])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lF_1074)), ((V)((RT_1075 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lF_1074)), ((V)((RT_1075 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_1068, "bands", ref _ic1100[85])) ? GetI(GetC(L_1068, "bands", ref _ic1100[84]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_1068, "postD", ref _ic1100[86])).S("\" stroke-width=\"1.5\"/>");
fp_1077 = Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lN_1073)), ((V)(RT_1075)));
b_1069.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_1077)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1077, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_1068, "postD", ref _ic1100[87])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_1077, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_1077, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_1078 = 12D;
sAt_1079 = Fn((V _arrowThis1123, int _argc1116, V j_1122, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
return ((V)((RS_47 + (((LEN_46 - RS_47) * ToNum(j_1122)) / N_1078))));
}, 1, "", true);
lip_1080 = JsStrBuf.Local("");
{
double j_1124 = 0;
j_1124 = 0D;
while (true) {
if (!((j_1124 < N_1078))) break;
V s0_1126 = default;
V s1_1127 = default;
V h0_1128 = default;
V h1_1129 = default;
s0_1126 = Call(sAt_1079, V.Undef, ((V)(j_1124)));
s1_1127 = Call(sAt_1079, V.Undef, ((V)((j_1124 + 1D))));
h0_1128 = Call(HS_61, V.Undef, s0_1126);
h1_1129 = Call(HS_61, V.Undef, s1_1127);
{
V c_1130 = default;
c_1130 = ((V)((NumTruthy(((double)(ToInt32(j_1124) & ToInt32(1D)))) ? "#ffd23f" : "#ff8f3a")));
lip_1080.S("<path d=\"").V(Call(quad_33, V.Undef, s0_1126, s1_1127, ((V)((-1D))), ((V)(1D)), h0_1128, h1_1129)).S("\" fill=\"").V(c_1130).S("\" stroke=\"").V(c_1130).S("\" stroke-width=\"0.8\"/>");
}
lip_1080.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1126, ((V)((-1D))), h0_1128))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_1126, ((V)(1D)), h0_1128))).S("\" stroke=\"").V(GetC(L_1068, "seam", ref _ic1100[88])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_1124++;
}
}
edge_1081 = Fn((V _arrowThis1139, int _argc1131, V l_1137, V dh_1138, V _a1135, V _a1136, V[] _rest1132) => {
MC[] _mc1143 = _mc;
V o_1140 = default;
o_1140 = Arr();
{
double j_1141 = 0;
j_1141 = 0D;
while (true) {
if (!((j_1141 <= N_1078))) break;
PushC(o_1140, ref _mc1143[50], Call(Wp_29, V.Undef, Call(sAt_1079, V.Undef, ((V)(j_1141))), l_1137, Add(Call(HS_61, V.Undef, Call(sAt_1079, V.Undef, ((V)(j_1141)))), dh_1138)));
j_1141++;
}
}
return o_1140;
return default;
}, 2, "", true);
rev_1082 = Fn((V _arrowThis1151, int _argc1144, V q_1150, V _a1147, V _a1148, V _a1149, V[] _rest1145) => {
MC[] _mc1152 = _mc;
return InvokeC(InvokeC(q_1150, "slice", ref _mc1152[51]), "reverse", ref _mc1152[52]);
}, 1, "", true);
endArt_1083 = Fn((V _arrowThis1159, int _argc1153, V _a1155, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
V P_1160 = default;
double FZ_1161 = 0;
JsStrBuf e_1162 = null;
P_1160 = FnTup((V _arrowThis1171, int _argc1163, V s_1169, V l_1170, V _a1167, V _a1168, V[] _rest1164) => {
return CallT(Wp_29, V.Undef, s_1169, l_1170, Add(Call(HS_61, V.Undef, s_1169), ((V)(0.6))));
}, 2, "", true);
FZ_1161 = (RS_47 - 1080D);
e_1162 = JsStrBuf.Local("");
{
double r_1172 = 0;
r_1172 = 0D;
while (true) {
if (!((r_1172 < 2D))) break;
{
double k_1174 = 0;
k_1174 = 0D;
while (true) {
if (!((k_1174 < 10D))) break;
e_1162.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1160, V.Undef, ((V)((FZ_1161 + (r_1172 * 26D)))), ((V)(((-1D) + (k_1174 / 5D))))), Call(P_1160, V.Undef, ((V)((FZ_1161 + ((r_1172 + 1D) * 26D)))), ((V)(((-1D) + (k_1174 / 5D))))), Call(P_1160, V.Undef, ((V)((FZ_1161 + ((r_1172 + 1D) * 26D)))), ((V)(((-1D) + ((k_1174 + 1D) / 5D))))), Call(P_1160, V.Undef, ((V)((FZ_1161 + (r_1172 * 26D)))), ((V)(((-1D) + ((k_1174 + 1D) / 5D)))))))).S("\" fill=\"").S((NumTruthy(((double)(ToInt32((r_1172 + k_1174)) & ToInt32(1D)))) ? "#4a1a73" : "#ffffff")).S("\"/>");
k_1174++;
}
}
r_1172++;
}
}
{
foreach (V _k1176 in new JsIter(Arr(((V)((RS_47 - 860D))), ((V)((RS_47 - 600D))), ((V)((RS_47 - 340D))), ((V)((RS_47 - 80D)))))) {
V s0_1177 = default;
s0_1177 = _k1176;
e_1162.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(P_1160, V.Undef, s0_1177, ((V)((-0.92)))), Call(P_1160, V.Undef, Add(s0_1177, ((V)(170D))), ((V)(0D))), Call(P_1160, V.Undef, s0_1177, ((V)(0.92))), Call(P_1160, V.Undef, Add(s0_1177, ((V)(64D))), ((V)(0.92))), Call(P_1160, V.Undef, Add(s0_1177, ((V)(234D))), ((V)(0D))), Call(P_1160, V.Undef, Add(s0_1177, ((V)(64D))), ((V)((-0.92))))))).S("\" fill=\"#ffe14a\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linejoin=\"round\"/>");
}
}
return ((V)(e_1162.Str));
return default;
}, 0, "", true);
lipB_1084 = Call(shadow_781, V.Undef, ((V)(RS_47)), ((V)((LEN_46 + 10D))));
lipB_1084 = ((V)(JsStrBuf.Begin().V(lipB_1084).S(lip_1080.Str).V(Call(endArt_1083, V.Undef)).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1081, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc1111[53], Call(rev_1082, V.Undef, Call(edge_1081, V.Undef, ((V)(1D)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_1068, "face", ref _ic1100[89])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1081, V.Undef, ((V)(1D)), ((V)(WH_50))), "concat", ref _mc1111[54], Call(rev_1082, V.Undef, Call(edge_1081, V.Undef, ((V)(1.12)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_1068, "top", ref _ic1100[90])).S("\" stroke=\"").V(GetC(L_1068, "side", ref _ic1100[91])).S("\" stroke-width=\"1\"/>").End()));
lipF_1085 = JsStrBuf.Local("");
lipF_1085.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1081, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc1111[55], Call(rev_1082, V.Undef, Call(edge_1081, V.Undef, ((V)((-1.12))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_1068, "side", ref _ic1100[92])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_1081, V.Undef, ((V)((-1.12))), ((V)(WH_50))), "concat", ref _mc1111[56], Call(rev_1082, V.Undef, Call(edge_1081, V.Undef, ((V)((-1D))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_1068, "top", ref _ic1100[93])).S("\" stroke=\"").V(GetC(L_1068, "side", ref _ic1100[94])).S("\" stroke-width=\"1\"/>");
lipF_1085.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_1068, "side", ref _ic1100[95])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1D))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1D)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
SetC(gStart_749, "innerHTML", ((V)(b_1069.Str)), ref _ic1100[96]);
SetC(gEnd_751, "innerHTML", lipB_1084, ref _ic1100[97]);
SetC(gEndF_760, "innerHTML", ((V)(lipF_1085.Str)), ref _ic1100[98]);
f_1070.V(Add(Call(post_774, V.Undef, L_1068, ((V)(a_1071)), ((V)(lN_1073)), ((V)(0D)), ((V)(RT_1075)), ((V)(7D))), Call(post_774, V.Undef, L_1068, ((V)(z_1072)), ((V)(lN_1073)), ((V)(0D)), ((V)(RT_1075)), ((V)(7D)))));
lad_1086 = FnTup((V _arrowThis1185, int _argc1178, V s_1184, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
return new Tup(Call(Wp_29, V.Undef, s_1184, ((V)((lN_1073 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1184, ((V)(lN_1073)), ((V)((HT_59 + 18D)))));
}, 1, "", true);
f_1070.V(Add(Call(bar_1076, V.Undef, Call(lad_1086, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_1076, V.Undef, Call(lad_1086, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1186 = 0;
h_1186 = 6D;
while (true) {
if (!(((h_1186 + 80D) < HT_59))) break;
f_1070.V(Add(Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lN_1073)), ((V)(h_1186))), Call(Wp_29, V.Undef, ((V)(z_1072)), ((V)(lN_1073)), ((V)((h_1186 + 80D))))), ((V)(3D))), Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_1072)), ((V)(lN_1073)), ((V)(h_1186))), Call(Wp_29, V.Undef, ((V)(a_1071)), ((V)(lN_1073)), ((V)((h_1186 + 80D))))), ((V)(3D)))));
h_1186 = (h_1186 + 92D);
}
}
{
double k_1188 = 0;
k_1188 = 1D;
while (true) {
if (!((k_1188 <= 38D))) break;
double h_1190 = 0;
double l_1191 = 0;
h_1190 = ((k_1188 * HT_59) / 39D);
l_1191 = ((lN_1073 - 1D) + ((1D * h_1190) / (HT_59 + 18D)));
f_1070.V(Call(bar_1076, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1191)), ((V)(h_1190))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1191)), ((V)(h_1190)))), ((V)(3D))));
k_1188++;
}
}
SetC(gStartF_757, "innerHTML", ((V)(f_1070.Str)), ref _ic1100[99]);
return default;
}, 0, "buildStatic", false);
gen_794 = Fn((V _self1192, int _argc1193, V seed_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1270 = _mc;
V R_1200 = default;
V @out_1201 = default;
V SW_1202 = default;
V OUT_1203 = default;
double sw_1204 = 0;
V add_1205 = default;
V LN_1206 = default;
V rampRow_1207 = default;
double s_1208 = 0;
double GAP_1209 = 0;
V res_1210 = default;
V rowS_1211 = default;
double sh_1212 = 0;
if (_self1192.IsNullish) _self1192 = GlobalV;
R_1200 = Call(rnd_37, V.Undef, seed_1199);
@out_1201 = Arr();
SW_1202 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1203 = Lit(ref _sh[34], _ln[34], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1204 = 0D;
add_1205 = Fn((V _arrowThis1223, int _argc1213, V t_1219, V s_1220, V l_1221, V x_1222, V[] _rest1214) => {
MC[] _mc1224 = _mc;
if (Truthy(GetK(OUT_1203, t_1219))) {
t_1219 = GetIdx(SW_1202, (sw_1204++ % 3D));
}
PushC(@out_1201, ref _mc1224[57], Object_assign(Lit(ref _sh[35], _ln[35], t_1219, s_1220, l_1221, ((V)(0D))), GetK(DEF_64, t_1219), x_1222));
return default;
}, 4, "", true);
LN_1206 = LANES_39;
rampRow_1207 = Fn((V _arrowThis1232, int _argc1225, V s_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
V r_1233 = default;
double n_1234 = 0;
double a_1235 = 0;
r_1233 = Call(R_1200, V.Undef);
n_1234 = (LtN(r_1233, 0.4) ? 1D : (LtN(r_1233, 0.8) ? 2D : 3D));
a_1235 = System.Math.Floor((ToNum(Call(R_1200, V.Undef)) * (4D - n_1234)));
Call(add_1205, V.Undef, ((V)("ramp")), s_1231, ((V)((ToNum(Add(GetIdx(LN_1206, a_1235), GetIdx(LN_1206, ((a_1235 + n_1234) - 1D)))) / 2D))), Lit(ref _sh[36], _ln[36], ((V)(((0.3 * n_1234) - 0.03))), ((V)(n_1234))));
Call(add_1205, V.Undef, ((V)("log")), Add(s_1231, ((V)(160D))), ((V)(0D)));
return default;
}, 1, "", true);
s_1208 = 740D;
while ((s_1208 < (RS_47 - 1150D))) {
V sec_1236 = default;
V r_1237 = default;
double ai_1238 = 0;
V A_1239 = default;
V B_1240 = default;
V soft_1241 = default;
sec_1236 = Call(secAt_58, V.Undef, ((V)(s_1208)));
r_1237 = Call(R_1200, V.Undef);
ai_1238 = System.Math.Floor((ToNum(Call(R_1200, V.Undef)) * 3D));
A_1239 = GetIdx(LN_1206, ai_1238);
B_1240 = GetIdx(LN_1206, (((ai_1238 + 1D) + System.Math.Floor((ToNum(Call(R_1200, V.Undef)) * 2D))) % 3D));
soft_1241 = Fn((V _arrowThis1248, int _argc1242, V _a1244, V _a1245, V _a1246, V _a1247, V[] _rest1243) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1200, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1236, "meadow")) {
if (LtN(r_1237, 0.34)) {
Call(add_1205, V.Undef, Call(soft_1241, V.Undef), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.6)) {
Call(add_1205, V.Undef, ((V)("slick")), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.85)) {
Call(add_1205, V.Undef, Call(soft_1241, V.Undef), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("slick")), ((V)((s_1208 + 20D))), B_1240);
} else {
if ((s_1208 > 3000D)) {
Call(rampRow_1207, V.Undef, ((V)(s_1208)));
} else {
Call(add_1205, V.Undef, Call(soft_1241, V.Undef), ((V)(s_1208)), A_1239);
}
}
}
}
} else {
if (SEqS(sec_1236, "garden")) {
if (LtN(r_1237, 0.25)) {
Call(add_1205, V.Undef, ((V)("gnome")), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.45)) {
Call(add_1205, V.Undef, ((V)("gnome")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("bucket")), ((V)((s_1208 + 200D))), B_1240);
} else {
if (LtN(r_1237, 0.6)) {
Call(add_1205, V.Undef, ((V)("mud")), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.8)) {
Call(add_1205, V.Undef, ((V)("slick")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("gnome")), ((V)((s_1208 + 190D))), A_1239);
} else {
if (LtN(r_1237, 0.9)) {
Call(add_1205, V.Undef, ((V)("gold")), ((V)(s_1208)), A_1239);
} else {
Call(rampRow_1207, V.Undef, ((V)(s_1208)));
}
}
}
}
}
} else {
if (SEqS(sec_1236, "farm")) {
if (LtN(r_1237, 0.25)) {
Call(add_1205, V.Undef, ((V)("hay")), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.45)) {
Call(add_1205, V.Undef, ((V)("hay")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("hay")), ((V)((s_1208 + 210D))), B_1240);
} else {
if (LtN(r_1237, 0.62)) {
Call(rampRow_1207, V.Undef, ((V)(s_1208)));
} else {
if (LtN(r_1237, 0.78)) {
Call(add_1205, V.Undef, ((V)("mud")), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.92)) {
Call(add_1205, V.Undef, ((V)("hay")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("slick")), ((V)(s_1208)), B_1240);
} else {
Call(add_1205, V.Undef, ((V)("hay")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("gold")), ((V)((s_1208 + 160D))), B_1240);
}
}
}
}
}
} else {
if (SEqS(sec_1236, "sprinkle")) {
if (LtN(r_1237, 0.28)) {
Call(add_1205, V.Undef, ((V)("slick")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("slick")), ((V)((s_1208 + 200D))), B_1240);
} else {
if (LtN(r_1237, 0.45)) {
Call(add_1205, V.Undef, ((V)("rock")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("slick")), ((V)(s_1208)), B_1240);
} else {
if (LtN(r_1237, 0.62)) {
Call(add_1205, V.Undef, ((V)("rock")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("rock")), ((V)((s_1208 + 210D))), B_1240);
} else {
if (LtN(r_1237, 0.74)) {
Call(add_1205, V.Undef, ((V)("mud")), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.86)) {
Call(add_1205, V.Undef, ((V)("gold")), ((V)(s_1208)), A_1239);
} else {
Call(rampRow_1207, V.Undef, ((V)(s_1208)));
}
}
}
}
}
} else {
if (LtN(r_1237, 0.3)) {
Call(add_1205, V.Undef, ((V)("rock")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("gnome")), ((V)((s_1208 + 210D))), B_1240);
} else {
if (LtN(r_1237, 0.55)) {
Call(add_1205, V.Undef, ((V)("slick")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("rock")), ((V)((s_1208 + 200D))), A_1239);
} else {
if (LtN(r_1237, 0.75)) {
Call(add_1205, V.Undef, ((V)("hay")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("slick")), ((V)(s_1208)), B_1240);
} else {
if (LtN(r_1237, 0.82)) {
Call(add_1205, V.Undef, ((V)("mud")), ((V)(s_1208)), A_1239);
} else {
if (LtN(r_1237, 0.92)) {
Call(rampRow_1207, V.Undef, ((V)(s_1208)));
} else {
Call(add_1205, V.Undef, ((V)("rock")), ((V)(s_1208)), A_1239);
Call(add_1205, V.Undef, ((V)("gold")), ((V)((s_1208 + 170D))), B_1240);
}
}
}
}
}
}
}
}
}
s_1208 = (s_1208 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1208 / LEN_46))))) * (0.88 + (ToNum(Call(R_1200, V.Undef)) * 0.3))));
}
GAP_1209 = 460D;
res_1210 = Arr();
rowS_1211 = ((V)((-1000000000D)));
sh_1212 = 0D;
InvokeC(InvokeC(@out_1201, "sort", ref _mc1270[60], Fn((V _arrowThis1268, int _argc1260, V a_1266, V b_1267, V _a1264, V _a1265, V[] _rest1261) => {
IC[] _ic1269 = _ic;
return ((V)((ToNum(GetC(a_1266, "s", ref _ic1269[106])) - ToNum(GetC(b_1267, "s", ref _ic1269[107])))));
}, 2, "", true)), "forEach", ref _mc1270[61], Fn((V _arrowThis1256, int _argc1249, V q_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
MC[] _mc1259 = _mc;
IC[] _ic1258 = _ic;
double g_1257 = 0;
OpSetC(q_1255, "s", 0, ((V)(sh_1212)), ref _ic1258[100]);
g_1257 = (ToNum(GetC(q_1255, "s", ref _ic1258[101])) - ToNum(rowS_1211));
if (SEqS(GetC(q_1255, "t", ref _ic1258[102]), "log")) {
rowS_1211 = GetC(q_1255, "s", ref _ic1258[103]);
PushC(res_1210, ref _mc1259[58], q_1255);
return default;
}
if (((g_1257 >= 40D) && (g_1257 < GAP_1209))) {
sh_1212 = (sh_1212 + (GAP_1209 - g_1257));
OpSetC(q_1255, "s", 0, ((V)((GAP_1209 - g_1257))), ref _ic1258[104]);
}
if ((g_1257 >= 40D)) {
rowS_1211 = GetC(q_1255, "s", ref _ic1258[105]);
}
PushC(res_1210, ref _mc1259[59], q_1255);
return default;
}, 1, "", true));
return InvokeC(res_1210, "filter", ref _mc1270[62], Fn((V _arrowThis1278, int _argc1271, V q_1277, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
IC[] _ic1279 = _ic;
return ((LtN(GetC(q_1277, "s", ref _ic1279[108]), (RS_47 - 1150D)) && (!SEqS(GetC(q_1277, "t", ref _ic1279[109]), "slick") || LtN(Call(R_1200, V.Undef), 0.65))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_795 = Fn((V _self1280, int _argc1281, V it_1287, V _a1284, V _a1285, V _a1286, V[] _rest1282) => {
MC[] _mc1290 = _mc;
IC[] _ic1289 = _ic;
V html_1288 = default;
if (_self1280.IsNullish) _self1280 = GlobalV;
html_1288 = InvokeK(ART_70, GetC(it_1287, "t", ref _ic1289[110]), it_1287);
if (Truthy(GetC(it_1287, "flat", ref _ic1289[111]))) {
SetC(it_1287, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[37], _ln[37], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1287, "s", ref _ic1289[112]), GetC(it_1287, "l", ref _ic1289[113]), Call(HS_61, V.Undef, GetC(it_1287, "s", ref _ic1289[114]))))).S(")").End()))), gDecal_752), ref _ic1289[115]);
SetC(GetC(it_1287, "el", ref _ic1289[116]), "innerHTML", html_1288, ref _ic1289[117]);
} else {
SetC(it_1287, "o", Call(addStand_770, V.Undef, html_1288, GetC(it_1287, "s", ref _ic1289[118]), GetC(it_1287, "l", ref _ic1289[119]), Call(HS_61, V.Undef, GetC(it_1287, "s", ref _ic1289[120]))), ref _ic1289[121]);
SetC(it_1287, "el", GetC(GetC(it_1287, "o", ref _ic1289[122]), "el", ref _ic1289[123]), ref _ic1289[124]);
}
PushC(alive_793, ref _mc1290[63], it_1287);
return default;
}, 1, "spawn", false);
despawn_796 = Fn((V _self1291, int _argc1292, V it_1298, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
MC[] _mc1300 = _mc;
IC[] _ic1299 = _ic;
if (_self1291.IsNullish) _self1291 = GlobalV;
if (Truthy(GetC(it_1298, "o", ref _ic1299[125]))) {
Call(dropStand_771, V.Undef, GetC(it_1298, "o", ref _ic1299[126]));
} else {
if (Truthy(GetC(it_1298, "el", ref _ic1299[127]))) {
InvokeC(GetC(it_1298, "el", ref _ic1299[128]), "remove", ref _mc1300[64]);
}
}
SetC(it_1298, "el", SetC(it_1298, "o", V.Null, ref _ic1299[129]), ref _ic1299[130]);
return default;
}, 1, "despawn", false);
feed_797 = Fn((V _self1301, int _argc1302, V sc_1308, V z_1309, V _a1306, V _a1307, V[] _rest1303) => {
MC[] _mc1315 = _mc;
IC[] _ic1312 = _ic;
double lo_1310 = 0;
V hi_1311 = default;
if (_self1301.IsNullish) _self1301 = GlobalV;
lo_1310 = (ToNum(sc_1308) - (700D / ToNum(z_1309)));
hi_1311 = Add(sc_1308, ((V)((1300D / ToNum(z_1309)))));
while ((Lt(((V)(nextI_792)), GetLen(items_791)) && Lt(GetC(GetIdx(items_791, nextI_792), "s", ref _ic1312[131]), hi_1311))) {
if (GtN(GetC(GetIdx(items_791, nextI_792), "s", ref _ic1312[132]), lo_1310)) {
Call(spawn_795, V.Undef, GetIdx(items_791, nextI_792));
}
nextI_792++;
}
{
double i_1313 = 0;
i_1313 = (ToNum(GetLen(alive_793)) - 1D);
while (true) {
if (!((i_1313 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_793, i_1313), "s", ref _ic1312[133]), lo_1310)) {
Call(despawn_796, V.Undef, GetIdx(alive_793, i_1313));
InvokeC(alive_793, "splice", ref _mc1315[65], ((V)(i_1313)), ((V)(1D)));
}
i_1313--;
}
}
return default;
}, 2, "feed", false);
meter_807 = Fn((V _self1316, int _argc1317, V v_1323, V _a1320, V _a1321, V _a1322, V[] _rest1318) => {
MC[] _mc1326 = _mc;
IC[] _ic1327 = _ic;
double k_1324 = 0;
Tup tr_1325 = default;
if (_self1316.IsNullish) _self1316 = GlobalV;
k_1324 = Round(ToNum(v_1323));
if ((k_1324 == spK_806)) {
return default;
}
spK_806 = k_1324;
tr_1325 = CallT(tierOf_63, V.Undef, ((V)(k_1324)));
InvokeC(spArc_801, "setAttribute", ref _mc1326[66], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((arcL_800 * ToNum(Call(cl_18, V.Undef, ((V)((k_1324 / 110D))), ((V)(0D)), ((V)(1D))))))))).S(" 999").End())));
InvokeC(spArc_801, "setAttribute", ref _mc1326[67], ((V)("stroke")), ((V)(((k_1324 < 42D) ? "#5cc87a" : ((k_1324 < 60D) ? "#3fc0d8" : ((k_1324 < 80D) ? "#ffb020" : ((k_1324 < 100D) ? "#ff7a3a" : "#ff4d8a")))))));
SetC(spTx_802, "textContent", ((V)(ToStrS(((V)(k_1324))))), ref _ic1327[134]);
if (!SEq(GetC(tierTx_805, "textContent", ref _ic1327[135]), tr_1325.Get(1))) {
SetC(tierTx_805, "textContent", tr_1325.Get(1), ref _ic1327[136]);
InvokeC(tierR_804, "setAttribute", ref _mc1326[68], ((V)("fill")), tr_1325.Get(2));
}
return default;
}, 1, "meter", false);
windOn_813 = Fn((V _self1328, int _argc1329, V _a1331, V _a1332, V _a1333, V _a1334, V[] _rest1330) => {
MC[] _mc1336 = _mc;
IC[] _ic1335 = _ic;
if (_self1328.IsNullish) _self1328 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1335[137]), "getItem", ref _mc1336[69], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1337) {
V e_1338 = default;
e_1338 = Caught(_ex1337);

}
if (Truthy(AU_812)) {
return default;
}
try {
V AC_1339 = default;
V c_1340 = default;
double n_1341 = 0;
V b_1342 = default;
V d_1343 = default;
V src_1344 = default;
V f_1345 = default;
V g_1346 = default;
AC_1339 = (GetC(GV("window", ref _ic1335[138]), "AudioContext", ref _ic1335[139]) is var _t1347 && Truthy(_t1347) ? _t1347 : GetC(GV("window", ref _ic1335[140]), "webkitAudioContext", ref _ic1335[141]));
c_1340 = New(AC_1339);
n_1341 = (ToNum(GetC(c_1340, "sampleRate", ref _ic1335[142])) * 2D);
b_1342 = InvokeC(c_1340, "createBuffer", ref _mc1336[70], ((V)(1D)), ((V)(n_1341)), GetC(c_1340, "sampleRate", ref _ic1335[143]));
d_1343 = InvokeC(b_1342, "getChannelData", ref _mc1336[71], ((V)(0D)));
{
double i_1348 = 0;
i_1348 = 0D;
while (true) {
if (!((i_1348 < n_1341))) break;
SetIdx(d_1343, i_1348, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1335[144]), "random", ref _mc1336[72])) * 2D) - 1D))));
i_1348++;
}
}
src_1344 = InvokeC(c_1340, "createBufferSource", ref _mc1336[73]);
SetC(src_1344, "buffer", b_1342, ref _ic1335[145]);
SetC(src_1344, "loop", (true ? V.True : V.False), ref _ic1335[146]);
f_1345 = InvokeC(c_1340, "createBiquadFilter", ref _mc1336[74]);
SetC(f_1345, "type", ((V)("bandpass")), ref _ic1335[147]);
SetC(GetC(f_1345, "Q", ref _ic1335[148]), "value", ((V)(0.9)), ref _ic1335[149]);
g_1346 = InvokeC(c_1340, "createGain", ref _mc1336[75]);
SetC(GetC(g_1346, "gain", ref _ic1335[150]), "value", ((V)(0D)), ref _ic1335[151]);
InvokeC(src_1344, "connect", ref _mc1336[76], f_1345);
InvokeC(f_1345, "connect", ref _mc1336[77], g_1346);
InvokeC(g_1346, "connect", ref _mc1336[78], GetC(c_1340, "destination", ref _ic1335[152]));
InvokeC(src_1344, "start", ref _mc1336[79]);
AU_812 = Lit(ref _sh[38], _ln[38], c_1340, f_1345, g_1346, src_1344);
} catch (System.Exception _ex1350) {
V e_1351 = default;
e_1351 = Caught(_ex1350);
AU_812 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_814 = Fn((V _self1352, int _argc1353, V v_1359, V on_1360, V _a1357, V _a1358, V[] _rest1354) => {
MC[] _mc1363 = _mc;
IC[] _ic1362 = _ic;
V t_1361 = default;
if (_self1352.IsNullish) _self1352 = GlobalV;
if (!(Truthy(AU_812))) {
return default;
}
t_1361 = GetC(GetC(AU_812, "c", ref _ic1362[153]), "currentTime", ref _ic1362[154]);
InvokeC(GetC(GetC(AU_812, "f", ref _ic1362[155]), "frequency", ref _ic1362[156]), "setTargetAtTime", ref _mc1363[80], ((V)((260D + (ToNum(v_1359) * 13D)))), t_1361, ((V)(0.12)));
InvokeC(GetC(GetC(AU_812, "g", ref _ic1362[157]), "gain", ref _ic1362[158]), "setTargetAtTime", ref _mc1363[81], (Truthy(on_1360) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1359) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1361, ((V)((Truthy(on_1360) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_815 = Fn((V _self1364, int _argc1365, V _a1367, V _a1368, V _a1369, V _a1370, V[] _rest1366) => {
MC[] _mc1373 = _mc;
IC[] _ic1372 = _ic;
V a_1371 = default;
if (_self1364.IsNullish) _self1364 = GlobalV;
if (!(Truthy(AU_812))) {
return default;
}
a_1371 = AU_812;
AU_812 = V.Null;
try {
InvokeC(GetC(GetC(a_1371, "g", ref _ic1372[161]), "gain", ref _ic1372[162]), "setTargetAtTime", ref _mc1373[82], ((V)(0D)), GetC(GetC(a_1371, "c", ref _ic1372[159]), "currentTime", ref _ic1372[160]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1372[167]), V.Undef, Fn((V _arrowThis1391, int _argc1385, V _a1387, V _a1388, V _a1389, V _a1390, V[] _rest1386) => {
MC[] _mc1393 = _mc;
IC[] _ic1392 = _ic;
try {
InvokeC(GetC(a_1371, "src", ref _ic1392[165]), "stop", ref _mc1393[85]);
InvokeC(GetC(a_1371, "c", ref _ic1392[166]), "close", ref _mc1393[86]);
} catch (System.Exception _ex1394) {
V e_1384 = default;
e_1384 = Caught(_ex1394);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1395) {
V e_1396 = default;
e_1396 = Caught(_ex1395);

}
return default;
}, 0, "windOff", false);
padOn_831 = Fn((V _self1397, int _argc1398, V on_1404, V _a1401, V _a1402, V _a1403, V[] _rest1399) => {
MC[] _mc1407 = _mc;
IC[] _ic1406 = _ic;
if (_self1397.IsNullish) _self1397 = GlobalV;
if (Truthy((on_1404 is var _t1405 && !Truthy(_t1405) ? _t1405 : (!(Truthy(pad_830)) ? V.True : V.False)))) {
pad_830 = InvokeC(ctx_735, "D", ref _mc1407[87], ((V)("div")), Lit(ref _sh[39], _ln[39], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_735, "crl", ref _ic1406[168]), "parentNode", ref _ic1406[169]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1407[95], Fn((V _arrowThis1421, int _argc1408, V _a1410, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
MC[] _mc1423 = _mc;
IC[] _ic1424 = _ic;
V b_1422 = default;
V d_1416 = default;
V side_1418 = default;
V path_1420 = default;
{ V _t1414 = ListOf(_a1410);
{ V _t1415 = GetIdx(_t1414, 0D);
d_1416 = _t1415; }
{ V _t1417 = GetIdx(_t1414, 1D);
side_1418 = _t1417; }
{ V _t1419 = GetIdx(_t1414, 2D);
path_1420 = _t1419; }
}
b_1422 = InvokeC(ctx_735, "D", ref _mc1423[88], ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1418).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_830);
SetC(b_1422, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1420).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1424[170]);
InvokeC(b_1422, "addEventListener", ref _mc1423[91], ((V)("pointerdown")), Fn((V _arrowThis1432, int _argc1425, V e_1431, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
MC[] _mc1433 = _mc;
IC[] _ic1434 = _ic;
InvokeC(e_1431, "preventDefault", ref _mc1433[89]);
InvokeC(e_1431, "stopPropagation", ref _mc1433[90]);
if (!SEqS(GetC(st_828, "phase", ref _ic1434[171]), "ride")) {
return default;
}
Call(lane_832, V.Undef, d_1416);
SetC(GetC(b_1422, "style", ref _ic1434[172]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1434[173]);
Call(GV("setTimeout", ref _ic1434[178]), V.Undef, Fn((V _arrowThis1449, int _argc1443, V _a1445, V _a1446, V _a1447, V _a1448, V[] _rest1444) => {
IC[] _ic1450 = _ic;
SetC(GetC(b_1422, "style", ref _ic1450[176]), "transform", ((V)("")), ref _ic1450[177]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1423[94], Fn((V _arrowThis1458, int _argc1451, V ev_1457, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
MC[] _mc1468 = _mc;
return InvokeC(b_1422, "addEventListener", ref _mc1468[93], ev_1457, Fn((V _arrowThis1466, int _argc1459, V e_1465, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
MC[] _mc1467 = _mc;
return InvokeC(e_1465, "stopPropagation", ref _mc1467[92]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_830)) {
SetC(GetC(pad_830, "style", ref _ic1406[179]), "display", ((V)((Truthy(on_1404) ? "" : "none"))), ref _ic1406[180]);
}
return default;
}, 1, "padOn", false);
lane_832 = Fn((V _self1469, int _argc1470, V d_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
IC[] _ic1478 = _ic;
V o_1477 = default;
if (_self1469.IsNullish) _self1469 = GlobalV;
o_1477 = GetC(st_828, "lane", ref _ic1478[181]);
SetC(st_828, "lane", Call(cl_18, V.Undef, Add(GetC(st_828, "lane", ref _ic1478[182]), d_1476), ((V)(0D)), ((V)(2D))), ref _ic1478[183]);
SetC(st_828, "tgt", GetK(LANES_39, GetC(st_828, "lane", ref _ic1478[184])), ref _ic1478[185]);
if ((!SEq(GetC(st_828, "lane", ref _ic1478[186]), o_1477) && SEqS(GetC(st_828, "phase", ref _ic1478[187]), "ride"))) {
Tup p_1479 = default;
p_1479 = CallT(scr_829, V.Undef, GetC(st_828, "s", ref _ic1478[188]), GetC(st_828, "l", ref _ic1478[189]), GetC(st_828, "h", ref _ic1478[190]));
Invoke(ctx_735, "burst", ((V)((ToNum(p_1479.Get(0)) - 14D))), Add(p_1479.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[41], _ln[41], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_833 = Fn((V _self1480, int _argc1481, V _a1483, V _a1484, V _a1485, V _a1486, V[] _rest1482) => {
MC[] _mc1487 = _mc;
IC[] _ic1488 = _ic;
if (_self1480.IsNullish) _self1480 = GlobalV;
Object_assign(st_828, Lit(ref _sh[42], _ln[42], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_793, "forEach", ref _mc1487[96], despawn_796);
alive_793 = Arr();
items_791 = Call(gen_794, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1488[191]), "random", ref _mc1487[97])) * 9000D))))));
nextI_792 = 0D;
{
foreach (V _k1489 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_772, "keys", ref _mc1487[98])).V)) {
V i_1490 = default;
i_1490 = _k1489;
Call(dropChunk_788, V.Undef, i_1490);
}
}
Call(buildStatic_790, V.Undef);
InvokeC(me_816, "hide", ref _mc1487[99], (false ? V.True : V.False));
InvokeC(me_816, "play", ref _mc1487[100], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_836 = Fn((V _self1491, int _argc1492, V t_1498, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
MC[] _mc1513 = _mc;
IC[] _ic1503 = _ic;
V sk_1499 = default;
double ahead_1500 = 0;
V best_1501 = default;
double bs_1502 = 0;
if (_self1491.IsNullish) _self1491 = GlobalV;
if (((ToNum(t_1498) - ToNum(GetC(st_828, "botT", ref _ic1503[192]))) < (120D - (ToNum(GetC(st_828, "bot", ref _ic1503[193])) * 60D)))) {
return default;
}
SetC(st_828, "botT", t_1498, ref _ic1503[194]);
sk_1499 = GetC(st_828, "bot", ref _ic1503[195]);
ahead_1500 = (290D + (ToNum(sk_1499) * 370D));
best_1501 = GetC(st_828, "tgt", ref _ic1503[196]);
bs_1502 = (-1000000000D);
{
foreach (V _k1504 in new JsIter(LANES_39)) {
V c_1505 = default;
c_1505 = _k1504;
double sc_1506 = 0;
sc_1506 = ((-System.Math.Abs((ToNum(c_1505) - ToNum(GetC(st_828, "l", ref _ic1503[197]))))) * 0.6);
{
foreach (V _k1507 in new JsIter(alive_793)) {
V q_1508 = default;
q_1508 = _k1507;
double ds_1509 = 0;
V near_1510 = default;
double w_1511 = 0;
ds_1509 = (ToNum(GetC(q_1508, "s", ref _ic1503[198])) - ToNum(GetC(st_828, "s", ref _ic1503[199])));
if (Truthy(((((ds_1509 < (-10D)) || (ds_1509 > ahead_1500)) ? V.True : V.False) is var _t1512 && Truthy(_t1512) ? _t1512 : GetC(q_1508, "hit", ref _ic1503[200])))) {
continue;
}
near_1510 = (Lt(((V)(System.Math.Abs((ToNum(c_1505) - ToNum(GetC(q_1508, "l", ref _ic1503[201])))))), Add(Add(GetC(q_1508, "hw", ref _ic1503[202]), ((V)(RW_44))), ((V)(0.03)))) ? V.True : V.False);
w_1511 = (1D - ((ds_1509 / ahead_1500) * 0.5));
if (Truthy(near_1510)) {
sc_1506 = (sc_1506 + ((SEqS(GetC(q_1508, "k", ref _ic1503[208]), "hard") ? (-10D) : (SEqS(GetC(q_1508, "k", ref _ic1503[207]), "soft") ? (-6D) : (SEqS(GetC(q_1508, "k", ref _ic1503[206]), "mud") ? (-7D) : (SEqS(GetC(q_1508, "k", ref _ic1503[205]), "gold") ? 9D : (SEqS(GetC(q_1508, "k", ref _ic1503[204]), "boost") ? 7D : (SEqS(GetC(q_1508, "k", ref _ic1503[203]), "ramp") ? 8D : 0D)))))) * w_1511));
}
}
}
if ((sc_1506 > bs_1502)) {
bs_1502 = sc_1506;
best_1501 = c_1505;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1503[209]), "random", ref _mc1513[101]), sk_1499)) {
SetC(st_828, "tgt", best_1501, ref _ic1503[210]);
SetC(st_828, "lane", InvokeC(LANES_39, "indexOf", ref _mc1513[102], best_1501), ref _ic1503[211]);
}
return default;
}, 1, "botSteer", false);
hits_837 = Fn((V _self1514, int _argc1515, V _a1517, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
MC[] _mc1530 = _mc;
IC[] _ic1527 = _ic;
V L_1521 = default;
if (_self1514.IsNullish) _self1514 = GlobalV;
L_1521 = GetK(LOOK_65, look_740);
{
foreach (V _k1522 in new JsIter(alive_793)) {
V q_1523 = default;
q_1523 = _k1522;
Tup p_1524 = default;
V hard_1525 = default;
double dv_1526 = 0;
if (Truthy(((GetC(q_1523, "hit", ref _ic1527[212]) is var _t1528 && Truthy(_t1528) ? _t1528 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1523, "s", ref _ic1527[213])) - ToNum(GetC(st_828, "s", ref _ic1527[214])))))), Add(GetC(q_1523, "hs", ref _ic1527[215]), ((V)(10D)))) ? V.True : V.False)) is var _t1529 && Truthy(_t1529) ? _t1529 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1523, "l", ref _ic1527[216])) - ToNum(GetC(st_828, "l", ref _ic1527[217])))))), Add(GetC(q_1523, "hw", ref _ic1527[218]), ((V)(RW_44)))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_828, "ha", ref _ic1527[219]), (ToNum(GetC(q_1523, "hh", ref _ic1527[220])) - 2D)) && !SEqS(GetC(q_1523, "k", ref _ic1527[221]), "ramp"))) {
continue;
}
p_1524 = CallT(scr_829, V.Undef, GetC(st_828, "s", ref _ic1527[222]), GetC(st_828, "l", ref _ic1527[223]), GetC(st_828, "h", ref _ic1527[224]));
if (SEqS(GetC(q_1523, "k", ref _ic1527[225]), "ramp")) {
if (LtN(GetC(st_828, "ha", ref _ic1527[226]), 8D)) {
SetC(q_1523, "hit", ((V)(1D)), ref _ic1527[227]);
SetC(st_828, "vh", ((V)(440D)), ref _ic1527[228]);
SetC(st_828, "ha", ((V)(Max(ToNum(GetC(st_828, "ha", ref _ic1527[229])), 1D))), ref _ic1527[230]);
InvokeC(SFX_21, "boing", ref _mc1530[103]);
InvokeC(ctx_735, "toast", ref _mc1530[104], ((V)("Hop!")), p_1524.Get(0), ((V)((ToNum(p_1524.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1523, "hit", ((V)(1D)), ref _ic1527[231]);
if ((SEqS(GetC(q_1523, "k", ref _ic1527[232]), "boost") || SEqS(GetC(q_1523, "k", ref _ic1527[233]), "gold"))) {
double dv_1531 = 0;
dv_1531 = (((SEqS(GetC(q_1523, "k", ref _ic1527[234]), "gold") ? 12D : 6D) * ToNum(GetC(L_1521, "boost", ref _ic1527[235]))) * ToNum(Call(cl_18, V.Undef, ((V)((1.2 - (ToNum(GetC(st_828, "v", ref _ic1527[236])) / 125D)))), ((V)(0.3)), ((V)(1D)))));
SetC(st_828, "v", ((V)((Max(ToNum(GetC(st_828, "v", ref _ic1527[237])), VB_38) + dv_1531))), ref _ic1527[238]);
SetC(st_828, "boostT", ((V)(1D)), ref _ic1527[239]);
SetC(st_828, "punch", ((V)(1D)), ref _ic1527[240]);
SetC(st_828, "nitro", ((V)(1D)), ref _ic1527[241]);
SetC(st_828, "nk", ((V)((SEqS(GetC(q_1523, "k", ref _ic1527[242]), "gold") ? 1D : 0.65))), ref _ic1527[243]);
SetC(st_828, "shake", ((V)(Max(ToNum(GetC(st_828, "shake", ref _ic1527[244])), (SEqS(GetC(q_1523, "k", ref _ic1527[245]), "gold") ? 4D : 2.5)))), ref _ic1527[246]);
IncM(st_828, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1530[105]);
if (SEqS(GetC(q_1523, "k", ref _ic1527[247]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1530[106]);
}
InvokeC(ctx_735, "toast", ref _mc1530[107], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1523, "k", ref _ic1527[248]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1531)).End())), Add(p_1524.Get(0), ((V)(20D))), ((V)((ToNum(p_1524.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1523, "k", ref _ic1527[249]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_735, "burst", p_1524.Get(0), ((V)((ToNum(p_1524.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1523, "k", ref _ic1527[250]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[43], _ln[43], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1523, "el", ref _ic1527[251]))) {
SetC(GetC(GetC(q_1523, "el", ref _ic1527[252]), "style", ref _ic1527[253]), "opacity", ((V)(0.45)), ref _ic1527[254]);
}
continue;
}
if (SEqS(GetC(q_1523, "k", ref _ic1527[255]), "mud")) {
SetC(st_828, "mud", ((V)(0.55)), ref _ic1527[256]);
IncM(st_828, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1530[108]);
InvokeC(ctx_735, "toast", ref _mc1530[109], ((V)("Mud!")), Add(p_1524.Get(0), ((V)(20D))), ((V)((ToNum(p_1524.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_735, "burst", p_1524.Get(0), ((V)((ToNum(p_1524.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[44], _ln[44], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1525 = (SEqS(GetC(q_1523, "k", ref _ic1527[257]), "hard") ? V.True : V.False);
dv_1526 = ((Truthy(hard_1525) ? (9D + (0.25 * (ToNum(GetC(st_828, "v", ref _ic1527[258])) - VB_38))) : (5D + (0.16 * (ToNum(GetC(st_828, "v", ref _ic1527[259])) - VB_38)))) * ToNum(GetC(L_1521, "hit", ref _ic1527[260])));
SetC(st_828, "v", ((V)(Max((VB_38 * (Truthy(hard_1525) ? 0.7 : 0.85)), (ToNum(GetC(st_828, "v", ref _ic1527[261])) - dv_1526)))), ref _ic1527[262]);
SetC(st_828, "stun", ((V)((Truthy(hard_1525) ? 0.6 : 0.35))), ref _ic1527[263]);
IncM(st_828, "bonks", 1D, false);
SetC(st_828, "shake", ((V)((Truthy(hard_1525) ? 7D : 3.5))), ref _ic1527[264]);
SetC(st_828, "lv", Add((GetC(st_828, "lv", ref _ic1527[265]) is var _t1532 && Truthy(_t1532) ? _t1532 : ((V)(0D))), ((V)((Gt(GetC(st_828, "l", ref _ic1527[266]), GetC(q_1523, "l", ref _ic1527[267])) ? 2.4 : (-2.4))))), ref _ic1527[268]);
if (Truthy(hard_1525)) {
InvokeC(SFX_21, "thud", ref _mc1530[110]);
InvokeC(me_816, "play", ref _mc1530[111], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1527[271]), V.Undef, Fn((V _arrowThis1549, int _argc1543, V _a1545, V _a1546, V _a1547, V _a1548, V[] _rest1544) => {
MC[] _mc1551 = _mc;
IC[] _ic1550 = _ic;
return ((SEqS(GetC(st_828, "phase", ref _ic1550[270]), "ride") ? V.True : V.False) is var _t1552 && !Truthy(_t1552) ? _t1552 : InvokeC(me_816, "play", ref _mc1551[113], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1530[114]);
}
InvokeC(ctx_735, "toast", ref _mc1530[115], ((V)(JsStrBuf.Begin().S((Truthy(hard_1525) ? "Bonk! -" : "Oof! -")).N(Round(dv_1526)).End())), Add(p_1524.Get(0), ((V)(20D))), ((V)((ToNum(p_1524.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_735, "burst", p_1524.Get(0), ((V)((ToNum(p_1524.Get(1)) - 30D))), ((V)((Truthy(hard_1525) ? "star" : "dust"))), ((V)((Truthy(hard_1525) ? 8D : 9D))), Lit(ref _sh[45], _ln[45], ((V)(110D)), (SEqS(GetC(q_1523, "t", ref _ic1527[274]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1523, "t", ref _ic1527[273]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1523, "t", ref _ic1527[272]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1523, "el", ref _ic1527[275]) is var _t1553 && !Truthy(_t1553) ? _t1553 : (!SEqS(GetC(q_1523, "t", ref _ic1527[276]), "rock") ? V.True : V.False)) is var _t1554 && !Truthy(_t1554) ? _t1554 : (!SEqS(GetC(q_1523, "t", ref _ic1527[277]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1523, "el", ref _ic1527[278]), "classList", ref _ic1527[279]), "add", ref _mc1530[116], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_838 = Fn((V _self1555, int _argc1556, V _a1558, V _a1559, V _a1560, V _a1561, V[] _rest1557) => {
MC[] _mc1566 = _mc;
IC[] _ic1565 = _ic;
double vs_1562 = 0;
Tup p_1563 = default;
Tup tr_1564 = default;
if (_self1555.IsNullish) _self1555 = GlobalV;
SetC(st_828, "phase", ((V)("fly")), ref _ic1565[280]);
SetC(st_828, "lipV", GetC(st_828, "v", ref _ic1565[281]), ref _ic1565[282]);
SetC(st_828, "tf", tNow_822, ref _ic1565[283]);
vs_1562 = (ToNum(GetC(st_828, "v", ref _ic1565[284])) * KV_40);
SetC(st_828, "vs", ((V)((vs_1562 * 0.45))), ref _ic1565[285]);
SetC(st_828, "vh", ((V)((360D + (0.35 * vs_1562)))), ref _ic1565[286]);
SetC(st_828, "h", Call(HS_61, V.Undef, ((V)(LEN_46))), ref _ic1565[287]);
InvokeC(SFX_21, "boing", ref _mc1566[117]);
InvokeC(SFX_21, "whoosh", ref _mc1566[118]);
p_1563 = CallT(scr_829, V.Undef, GetC(st_828, "s", ref _ic1565[288]), GetC(st_828, "l", ref _ic1565[289]), GetC(st_828, "h", ref _ic1565[290]));
Invoke(ctx_735, "burst", p_1563.Get(0), p_1563.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[46], _ln[46], ((V)(170D))));
tr_1564 = CallT(tierOf_63, V.Undef, GetC(st_828, "v", ref _ic1565[291]));
Invoke(ctx_735, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_828, "v", ref _ic1565[292])))).S(" km/h!").End())), ((V)((ToNum(W_738) / 2D))), ((V)(96D)), tr_1564.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_828, "v", ref _ic1565[293]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1565[296]), V.Undef, Fn((V _arrowThis1583, int _argc1577, V _a1579, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
MC[] _mc1585 = _mc;
IC[] _ic1584 = _ic;
return ((SEqS(GetC(st_828, "phase", ref _ic1584[295]), "fly") ? V.True : V.False) is var _t1586 && !Truthy(_t1586) ? _t1586 : InvokeC(ctx_735, "toast", ref _mc1585[120], ((V)("Wheee!")), ((V)((ToNum(W_738) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_823 = InvokeC(InvokeC(ctx_735, "opponent", ref _mc1566[123], ((V)(4D))), "map", ref _mc1566[124], Fn((V _arrowThis1595, int _argc1587, V key_1593, V i_1594, V _a1591, V _a1592, V[] _rest1588) => {
MC[] _mc1597 = _mc;
V c_1596 = default;
c_1596 = InvokeC(ctx_735, "creature", ref _mc1597[121], key_1593, Lit(ref _sh[47], _ln[47], ((V)((SEqN(i_1594, 1D) ? (-20D) : (SEqN(i_1594, 2D) ? 20D : 0D))))));
InvokeC(c_1596, "hide", ref _mc1597[122], (true ? V.True : V.False));
return Lit(ref _sh[48], _ln[48], c_1596, key_1593);
return default;
}, 2, "", true));
Call(windSet_814, V.Undef, GetC(st_828, "v", ref _ic1565[297]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_839 = Fn((V _self1598, int _argc1599, V _a1601, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
MC[] _mc1608 = _mc;
IC[] _ic1607 = _ic;
V t0_1605 = default;
V fade_1606 = default;
if (_self1598.IsNullish) _self1598 = GlobalV;
SetC(st_828, "tr", ((V)(1D)), ref _ic1607[298]);
t0_1605 = InvokeC(GV("performance", ref _ic1607[299]), "now", ref _mc1608[125]);
InvokeC(SFX_21, "whoosh", ref _mc1608[126]);
fade_1606 = Fn((V _arrowThis1615, int _argc1609, V _a1611, V _a1612, V _a1613, V _a1614, V[] _rest1610) => {
MC[] _mc1620 = _mc;
IC[] _ic1619 = _ic;
double u_1616 = 0;
V t1_1617 = default;
V @out_1618 = default;
u_1616 = ((ToNum(InvokeC(GV("performance", ref _ic1619[300]), "now", ref _mc1620[127])) - ToNum(t0_1605)) / 160D);
InvokeC(flash_811, "setAttribute", ref _mc1620[128], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1616)))));
if ((u_1616 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1619[301]), V.Undef, fade_1606);
}
InvokeC(Arr(slideBg_741, wL_742, skyR_746, wB_747, wF_756, speedL_764, hud_765), "forEach", ref _mc1620[129], Fn((V _arrowThis1628, int _argc1621, V e_1627, V _a1624, V _a1625, V _a1626, V[] _rest1622) => {
IC[] _ic1629 = _ic;
return SetC(GetC(e_1627, "style", ref _ic1629[302]), "display", ((V)("none")), ref _ic1629[303]);
}, 1, "", true));
SetC(stands_767, "length", ((V)(0D)), ref _ic1619[304]);
SetC(GetC(scB_755, "style", ref _ic1619[305]), "display", ((V)("")), ref _ic1619[306]);
SetC(GetC(scF_763, "style", ref _ic1619[307]), "display", ((V)("")), ref _ic1619[308]);
Call(windOff_815, V.Undef);
if ((Round(ToNum(GetC(st_828, "lipV", ref _ic1619[309]))) >= 90D)) {
dive_825 = Call(diveScene_844, V.Undef);
SetC(st_828, "phase", ((V)("dive")), ref _ic1619[310]);
} else {
pool_824 = Call(poolScene_845, V.Undef);
SetC(st_828, "phase", ((V)("pool")), ref _ic1619[311]);
}
t1_1617 = InvokeC(GV("performance", ref _ic1619[312]), "now", ref _mc1620[130]);
@out_1618 = Fn((V _arrowThis1636, int _argc1630, V _a1632, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
MC[] _mc1639 = _mc;
IC[] _ic1638 = _ic;
double v_1637 = 0;
v_1637 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1638[313]), "now", ref _mc1639[131])) - ToNum(t1_1617)) / 320D));
InvokeC(flash_811, "setAttribute", ref _mc1639[132], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1637)))));
if ((v_1637 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1638[314]), V.Undef, @out_1618);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1619[315]), V.Undef, @out_1618);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1607[316]), V.Undef, fade_1606);
return default;
}, 0, "transition", false);
beep_843 = Fn((V _self1640, int _argc1641, V f0_1647, V f1_1648, V dur_1649, V vol_1650, V[] _rest1642) => {
MC[] _mc1661 = _mc;
IC[] _ic1659 = _ic;
V a_1654 = default;
V t_1655 = default;
V o_1656 = default;
V g_1657 = default;
V type_1651 = default;
V delay_1652 = default;
V nm_1653 = default;
if (_self1640.IsNullish) _self1640 = GlobalV;
type_1651 = (_argc1641 > 4 ? _rest1642[0] : V.Undef);
delay_1652 = (_argc1641 > 5 ? _rest1642[1] : V.Undef);
nm_1653 = (_argc1641 > 6 ? _rest1642[2] : V.Undef);
if (Truthy(NOAC_841)) {
if (Truthy((nm_1653 is var _t1658 && !Truthy(_t1658) ? _t1658 : GetK(SFX_21, nm_1653)))) {
InvokeK(SFX_21, nm_1653);
}
return default;
}
a_1654 = Call(snd_842, V.Undef);
if (!(Truthy(a_1654))) {
return default;
}
t_1655 = Add(GetC(a_1654, "currentTime", ref _ic1659[317]), (delay_1652 is var _t1660 && Truthy(_t1660) ? _t1660 : ((V)(0D))));
o_1656 = InvokeC(a_1654, "createOscillator", ref _mc1661[133]);
g_1657 = InvokeC(a_1654, "createGain", ref _mc1661[134]);
SetC(o_1656, "type", (type_1651 is var _t1662 && Truthy(_t1662) ? _t1662 : ((V)("sine"))), ref _ic1659[318]);
InvokeC(GetC(o_1656, "frequency", ref _ic1659[319]), "setValueAtTime", ref _mc1661[135], f0_1647, t_1655);
InvokeC(GetC(o_1656, "frequency", ref _ic1659[320]), "exponentialRampToValueAtTime", ref _mc1661[136], f1_1648, Add(t_1655, dur_1649));
InvokeC(GetC(g_1657, "gain", ref _ic1659[321]), "setValueAtTime", ref _mc1661[137], ((V)(0.0001)), t_1655);
InvokeC(GetC(g_1657, "gain", ref _ic1659[322]), "exponentialRampToValueAtTime", ref _mc1661[138], vol_1650, Add(t_1655, ((V)(Min(0.06, (ToNum(dur_1649) / 4D))))));
InvokeC(GetC(g_1657, "gain", ref _ic1659[323]), "setValueAtTime", ref _mc1661[139], vol_1650, Add(t_1655, ((V)((ToNum(dur_1649) * 0.8)))));
InvokeC(GetC(g_1657, "gain", ref _ic1659[324]), "exponentialRampToValueAtTime", ref _mc1661[140], ((V)(0.0001)), Add(t_1655, dur_1649));
InvokeC(o_1656, "connect", ref _mc1661[141], g_1657);
InvokeC(g_1657, "connect", ref _mc1661[142], GetC(a_1654, "destination", ref _ic1659[325]));
InvokeC(o_1656, "start", ref _mc1661[143], t_1655);
InvokeC(o_1656, "stop", ref _mc1661[144], Add(Add(t_1655, dur_1649), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_844 = Fn((V _self1663, int _argc1664, V _a1666, V _a1667, V _a1668, V _a1669, V[] _rest1665) => {
MC[] _mc1710 = _mc;
IC[] _ic1681 = _ic;
V T0_1670 = default;
double DUR_1671 = 0;
V R_1672 = default;
V gB_1673 = default;
V gF_1674 = default;
V done_1675 = default;
V cloud_1676 = default;
V layer_1677 = default;
V far_1678 = default;
V mid_1679 = default;
V near_1680 = default;
if (_self1663.IsNullish) _self1663 = GlobalV;
T0_1670 = tNow_822;
DUR_1671 = 1500D;
R_1672 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1673 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_755);
gF_1674 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
done_1675 = (false ? V.True : V.False);
SetC(GetC(scB_755, "style", ref _ic1681[326]), "display", ((V)("")), ref _ic1681[327]);
SetC(GetC(scF_763, "style", ref _ic1681[328]), "display", ((V)("")), ref _ic1681[329]);
SetC(gB_1673, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_738, ((V)(40D)))).S("\" height=\"").V(Add(H_739, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1681[330]);
cloud_1676 = Fn((V _arrowThis1690, int _argc1682, V s_1688, V o_1689, V _a1686, V _a1687, V[] _rest1683) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, s_1688)).S(")\" fill=\"#ffffff\" opacity=\"").V(o_1689).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 2, "", true);
layer_1677 = Fn((V _arrowThis1703, int _argc1691, V n_1697, V par_1698, V s0_1699, V s1_1700, V[] _rest1692) => {
MC[] _mc1709 = _mc;
IC[] _ic1708 = _ic;
V L_1704 = default;
V o_1701 = default;
V spd_1702 = default;
o_1701 = (_argc1691 > 4 ? _rest1692[0] : V.Undef);
spd_1702 = (_argc1691 > 5 ? _rest1692[1] : V.Undef);
L_1704 = Arr();
{
double j_1705 = 0;
j_1705 = 0D;
while (true) {
if (!(Lt(((V)(j_1705)), n_1697))) break;
V e_1707 = default;
e_1707 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, par_1698);
SetC(e_1707, "innerHTML", Call(cloud_1676, V.Undef, Add(s0_1699, ((V)((ToNum(Call(R_1672, V.Undef)) * (ToNum(s1_1700) - ToNum(s0_1699)))))), o_1701), ref _ic1708[331]);
PushC(L_1704, ref _mc1709[145], Lit(ref _sh[49], _ln[49], e_1707, ((V)(((ToNum(Add(((V)(j_1705)), Call(R_1672, V.Undef))) / ToNum(n_1697)) * ToNum(W_738)))), ((V)(((ToNum(Call(R_1672, V.Undef)) * ToNum(Add(H_739, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1702) * (0.8 + (ToNum(Call(R_1672, V.Undef)) * 0.4)))))));
j_1705++;
}
}
return L_1704;
return default;
}, 6, "", true);
far_1678 = Call(layer_1677, V.Undef, ((V)(9D)), gB_1673, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1679 = Call(layer_1677, V.Undef, ((V)(5D)), gB_1673, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1680 = Call(layer_1677, V.Undef, ((V)(3D)), gF_1674, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_816, "hide", ref _mc1710[146], (false ? V.True : V.False));
InvokeC(me_816, "yaw", ref _mc1710[147], ((V)(0D)));
InvokeC(me_816, "depth", ref _mc1710[148], ((V)(0D)));
InvokeC(me_816, "play", ref _mc1710[149], ((V)("idle")));
InvokeC(ctx_735, "timer", ref _mc1710[150], ((V)("")));
Call(beep_843, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1711, int _argc1712, V dt_1718, V t_1719, V _a1716, V _a1717, V[] _rest1713) => {
MC[] _mc1743 = _mc;
IC[] _ic1744 = _ic;
double u_1720 = 0;
double q_1721 = 0;
double acc_1722 = 0;
V y_1723 = default;
if (_self1711.IsNullish) _self1711 = GlobalV;
u_1720 = ((ToNum(t_1719) - ToNum(T0_1670)) / DUR_1671);
q_1721 = ((ToNum(t_1719) - ToNum(T0_1670)) / 1000D);
acc_1722 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1720 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1678, mid_1679, near_1680), "forEach", ref _mc1743[153], Fn((V _arrowThis1731, int _argc1724, V L_1730, V _a1727, V _a1728, V _a1729, V[] _rest1725) => {
MC[] _mc1742 = _mc;
return InvokeC(L_1730, "forEach", ref _mc1742[152], Fn((V _arrowThis1739, int _argc1732, V c_1738, V _a1735, V _a1736, V _a1737, V[] _rest1733) => {
MC[] _mc1741 = _mc;
IC[] _ic1740 = _ic;
OpSetC(c_1738, "y", 1, ((V)(((ToNum(GetC(c_1738, "spd", ref _ic1740[332])) * acc_1722) * ToNum(dt_1718)))), ref _ic1740[333]);
if (LtN(GetC(c_1738, "y", ref _ic1740[334]), (-220D))) {
SetC(c_1738, "y", Add(Add(H_739, ((V)(160D))), ((V)((ToNum(Call(R_1672, V.Undef)) * 120D)))), ref _ic1740[335]);
SetC(c_1738, "x", ((V)((ToNum(Call(R_1672, V.Undef)) * ToNum(W_738)))), ref _ic1740[336]);
}
InvokeC(GetC(c_1738, "e", ref _ic1740[339]), "setAttribute", ref _mc1741[151], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1738, "x", ref _ic1740[337]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1738, "y", ref _ic1740[338]))).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1723 = ((u_1720 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_739) * 0.56))), ((V)((1D - Pow((1D - (u_1720 / 0.18)), 2D))))) : ((V)(((u_1720 > 0.8) ? ((ToNum(H_739) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1720 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_739) * 0.6) + 170D))) : ((ToNum(H_739) * 0.56) + (6D * FdLibm.Sin((q_1721 * 9D))))))));
InvokeC(me_816, "set", ref _mc1743[156], ((V)((((ToNum(W_738) / 2D) + (10D * FdLibm.Sin((q_1721 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1744[340]), "random", ref _mc1743[154])) - 0.5) * 3D)))), Add(y_1723, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1744[341]), "random", ref _mc1743[155])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_816, "rot", ref _mc1743[157], ((V)((5D * FdLibm.Sin((q_1721 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_816, "pose", ref _mc1743[158], NewObj(9).Spread(Call(HUP_827, V.Undef, ((V)(q_1721)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1721 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1721 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1721 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1721 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1720 >= 1D) && !(Truthy(done_1675)))) {
V t0_1745 = default;
V fade_1746 = default;
done_1675 = (true ? V.True : V.False);
t0_1745 = InvokeC(GV("performance", ref _ic1744[342]), "now", ref _mc1743[159]);
fade_1746 = Fn((V _arrowThis1753, int _argc1747, V _a1749, V _a1750, V _a1751, V _a1752, V[] _rest1748) => {
MC[] _mc1758 = _mc;
IC[] _ic1757 = _ic;
double w_1754 = 0;
V t1_1755 = default;
V @out_1756 = default;
w_1754 = ((ToNum(InvokeC(GV("performance", ref _ic1757[343]), "now", ref _mc1758[160])) - ToNum(t0_1745)) / 110D);
InvokeC(flash_811, "setAttribute", ref _mc1758[161], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1754)))));
if ((w_1754 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1757[344]), V.Undef, fade_1746);
}
InvokeC(gB_1673, "remove", ref _mc1758[162]);
InvokeC(gF_1674, "remove", ref _mc1758[163]);
InvokeC(me_816, "rot", ref _mc1758[164], ((V)(0D)));
dive_825 = V.Null;
pool_824 = Call(poolScene_845, V.Undef);
SetC(st_828, "phase", ((V)("pool")), ref _ic1757[345]);
t1_1755 = InvokeC(GV("performance", ref _ic1757[346]), "now", ref _mc1758[165]);
@out_1756 = Fn((V _arrowThis1765, int _argc1759, V _a1761, V _a1762, V _a1763, V _a1764, V[] _rest1760) => {
MC[] _mc1768 = _mc;
IC[] _ic1767 = _ic;
double v_1766 = 0;
v_1766 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1767[347]), "now", ref _mc1768[166])) - ToNum(t1_1755)) / 280D));
InvokeC(flash_811, "setAttribute", ref _mc1768[167], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1766)))));
if ((v_1766 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1767[348]), V.Undef, @out_1756);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1757[349]), V.Undef, @out_1756);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1744[350]), V.Undef, fade_1746);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_845 = Fn((V _self1769, int _argc1770, V _a1772, V _a1773, V _a1774, V _a1775, V[] _rest1771) => {
MC[] _mc2797 = _mc;
IC[] _ic2770 = _ic;
V k_1776 = default;
V v_1777 = default;
Tup tr_1778 = default;
double pts_1779 = 0;
double PX_1780 = 0;
double PY_1781 = 0;
double RX_1782 = 0;
double RY_1783 = 0;
double TB_1784 = 0;
double IR_1785 = 0;
double WY_1786 = 0;
double LX_1787 = 0;
V ell_1788 = default;
JsStrBuf b_1789 = null;
V R_1790 = default;
V water_1791 = default;
V duck_1792 = default;
V ballS_1793 = default;
V duckG_1794 = default;
V ballG_1795 = default;
V waterW_1796 = default;
V flood_1797 = default;
double YW_1798 = 0;
V splG_1799 = default;
V wc_1800 = default;
V waterF_1801 = default;
V ringG_1802 = default;
V rings_1803 = default;
V front_1804 = default;
V spillG_1805 = default;
JsStrBuf f_1806 = null;
V spots_1807 = default;
double vr_1808 = 0;
double LV_1809 = 0;
V BIG_1810 = default;
double PLAY_1811 = 0;
V T0p_1812 = default;
V noticeAt_1813 = default;
V fallAt_1814 = default;
V hitAt_1815 = default;
V fx_1816 = default;
V pre_1817 = default;
V BIGs_1818 = default;
V hit_1819 = default;
V WO_1820 = default;
V WB_1821 = default;
V WL_1822 = default;
double km_1823 = 0;
double HSTOP_1824 = 0;
double H1_1825 = 0;
double R1_1826 = 0;
double H2_1827 = 0;
double WC_1828 = 0;
double CV_1829 = 0;
V LENS_1830 = default;
double T2_1831 = 0;
double HOLD_1832 = 0;
double T3_1833 = 0;
double POP_1834 = 0;
V Rq_1835 = default;
V ringL_1836 = default;
V backG_1837 = default;
V colG_1838 = default;
V frontG_1839 = default;
V dropG_1840 = default;
V foam_1841 = default;
V foamPatch_1842 = default;
V srings_1843 = default;
V minis_1844 = default;
V splats_1845 = default;
V drops_1846 = default;
V spawn_1847 = default;
V inPool_1848 = default;
V su_1849 = default;
V land_1850 = default;
V crowns_1851 = default;
V crownUpd_1852 = default;
V colE_1853 = default;
V colC_1854 = default;
V colH_1855 = default;
double headOut_1856 = 0;
V colD_1857 = default;
V colUpd_1858 = default;
V bow_1859 = default;
V splashUpd_1860 = default;
double U0_1861 = 0;
double F0_1862 = 0;
double F1_1863 = 0;
double CR0_1864 = 0;
double CR1_1865 = 0;
double CBR_1866 = 0;
double CH_1867 = 0;
double CD_1868 = 0;
double CTOP_1869 = 0;
V cvId_1870 = default;
V cvG_1871 = default;
V lensG_1872 = default;
V cvClip_1873 = default;
V cvBody_1874 = default;
V cvIn_1875 = default;
V cvLight_1876 = default;
V cvFoam_1877 = default;
V cvEdge_1878 = default;
V cvRim_1879 = default;
V caus_1880 = default;
V bubs_1881 = default;
V strk_1882 = default;
double nB_1883 = 0;
V blg_1884 = default;
V fng_1885 = default;
V hmp_1886 = default;
V fdr_1887 = default;
V cspr_1888 = default;
double nL_1889 = 0;
V eTop_1890 = default;
V lens_1891 = default;
double cvSfx_1892 = 0;
double cvHit_1893 = 0;
V cvB_1894 = default;
V cvUpd_1895 = default;
V plumeP_1896 = default;
V fallP_1897 = default;
V shakeOff_1898 = default;
V laugh_1899 = default;
V shakeG_1900 = default;
double DROP_1901 = 0;
V lvlY_1902 = default;
V preScene_1903 = default;
V bigScene_1904 = default;
V boom_1905 = default;
if (_self1769.IsNullish) _self1769 = GlobalV;
crownUpd_1852 = Fn((V _self1906, int _argc1907, V c_1913, V w_1914, V _a1911, V _a1912, V[] _rest1908) => {
MC[] _mc1925 = _mc;
IC[] _ic1924 = _ic;
double up_1915 = 0;
V fall_1916 = default;
double hk_1917 = 0;
double rr_1918 = 0;
double ry_1919 = 0;
double tr_1920 = 0;
V P_1921 = default;
V half_1922 = default;
Tup fr_1923 = default;
if (_self1906.IsNullish) _self1906 = GlobalV;
if ((!(Truthy(GetC(c_1913, "on", ref _ic1924[351]))) || LtN(w_1914, 0D))) {
InvokeC(GetC(c_1913, "b", ref _ic1924[352]), "setAttribute", ref _mc1925[168], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1913, "f", ref _ic1924[353]), "setAttribute", ref _mc1925[169], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1913, "hl", ref _ic1924[354]), "setAttribute", ref _mc1925[170], ((V)("d")), ((V)("")));
return default;
}
up_1915 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1914) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1916 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1914) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1917 = (up_1915 * (1D - (ToNum(fall_1916) * ToNum(fall_1916))));
rr_1918 = (ToNum(GetC(c_1913, "R", ref _ic1924[355])) * ((0.45 + (0.55 * up_1915)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1914) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1919 = (rr_1918 * 0.24);
tr_1920 = (2.5 + (3D * km_1823));
P_1921 = FnTup((V _arrowThis1934, int _argc1926, V a_1932, V h_1933, V _a1930, V _a1931, V[] _rest1927) => {
IC[] _ic1938 = _ic;
double x_1935 = 0;
double y_1936 = 0;
double f_1937 = 0;
x_1935 = (FdLibm.Cos(ToNum(a_1932)) * rr_1918);
y_1936 = (FdLibm.Sin(ToNum(a_1932)) * ry_1919);
f_1937 = (1D + ((0.2 * ToNum(h_1933)) / Max(1D, ToNum(GetC(c_1913, "H", ref _ic1938[356])))));
return new Tup(((V)((LX_1787 + (x_1935 * f_1937)))), ((V)(((WY_1786 + (y_1936 * f_1937)) - ToNum(h_1933)))));
return default;
}, 2, "", true);
if ((GeN(w_1914, 0.42) && !(Truthy(GetC(c_1913, "out", ref _ic1924[357]))))) {
SetC(c_1913, "out", ((V)(1D)), ref _ic1924[358]);
{
double i_1939 = 0;
i_1939 = 0D;
while (true) {
if (!((i_1939 < (2D * ToNum(GetC(c_1913, "n", ref _ic1924[359])))))) break;
double a_1941 = 0;
Tup p_1942 = default;
a_1941 = ((i_1939 / (2D * ToNum(GetC(c_1913, "n", ref _ic1924[360])))) * ToNum(TAU_22));
p_1942 = CallT(P_1921, V.Undef, ((V)(a_1941)), ((V)((ToNum(GetC(c_1913, "H", ref _ic1924[361])) * 0.9))));
Call(spawn_1847, V.Undef, p_1942.Get(0), p_1942.Get(1), ((V)(((FdLibm.Cos(a_1941) * (50D + (140D * km_1823))) * (0.6 + (ToNum(Call(Rq_1835, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1823))) * (0.5 + (ToNum(Call(Rq_1835, V.Undef)) * 0.6))))), ((V)((tr_1920 * 1.1))), ((V)(((WY_1786 + ((FdLibm.Sin(a_1941) * ry_1919) * 1.4)) + 6D))));
i_1939 = (i_1939 + 2D);
}
}
}
if ((hk_1917 < 0.02)) {
InvokeC(GetC(c_1913, "b", ref _ic1924[362]), "setAttribute", ref _mc1925[171], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1913, "f", ref _ic1924[363]), "setAttribute", ref _mc1925[172], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1913, "hl", ref _ic1924[364]), "setAttribute", ref _mc1925[173], ((V)("d")), ((V)("")));
return default;
}
half_1922 = FnTup((V _arrowThis1952, int _argc1943, V a0_1949, V a1_1950, V tips_1951, V _a1948, V[] _rest1944) => {
MC[] _mc1965 = _mc;
IC[] _ic1958 = _ic;
V N_1953 = default;
V @base_1954 = default;
V top_1955 = default;
JsStrBuf tipd_1956 = null;
JsStrBuf d_1957 = null;
N_1953 = GetC(c_1913, "n", ref _ic1958[365]);
@base_1954 = Arr();
top_1955 = Arr();
tipd_1956 = JsStrBuf.Local("");
{
double i_1959 = 0;
i_1959 = 0D;
while (true) {
if (!(Le(((V)(i_1959)), N_1953))) break;
V a_1961 = default;
V spike_1962 = default;
double h_1963 = 0;
V p_1964 = default;
a_1961 = Add(a0_1949, ((V)((((ToNum(a1_1950) - ToNum(a0_1949)) * i_1959) / ToNum(N_1953)))));
spike_1962 = (((i_1959 % 2D) == 0D) ? V.True : V.False);
h_1963 = ((ToNum(GetC(c_1913, "H", ref _ic1958[366])) * hk_1917) * (Truthy(spike_1962) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_1959 * 2.7))), GetC(c_1913, "R", ref _ic1958[367]))))))) : 0.5));
PushC(@base_1954, ref _mc1965[174], Call(P_1921, V.Undef, a_1961, ((V)(0D))));
p_1964 = Call(P_1921, V.Undef, a_1961, ((V)(h_1963)));
PushC(top_1955, ref _mc1965[175], p_1964);
if (Truthy((spike_1962 is var _t1966 && !Truthy(_t1966) ? _t1966 : tips_1951))) {
tipd_1956.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_1964, 0), ((V)(tr_1920))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_1964, 1)) - (tr_1920 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1920)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1920)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1920))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1920)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1920)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1920))))).S(" 0");
}
i_1959++;
}
}
d_1957 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_1954, "map", ref _mc1965[176], Fn((V _arrowThis1974, int _argc1967, V p_1973, V _a1970, V _a1971, V _a1972, V[] _rest1968) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1973, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1973, 1))).End()));
}, 1, "", true)), "join", ref _mc1965[177], ((V)("L")))).End());
{
V i_1975 = default;
i_1975 = N_1953;
while (true) {
if (!(GeN(i_1975, 0D))) break;
V p_1977 = default;
p_1977 = GetK(top_1955, i_1975);
if (SEq(i_1975, N_1953)) {
d_1957.S("L").V(Call(r2_20, V.Undef, GetI(p_1977, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1977, 1)));
} else {
V q_1978 = default;
q_1978 = GetK(top_1955, Add(i_1975, ((V)(1D))));
d_1957.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_1977, 0), GetI(q_1978, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_1977, 1)), ToNum(GetI(q_1978, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1977, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1977, 1)));
}
PostInc(ref i_1975, -1D);
}
}
return new Tup(((V)(string.Concat(d_1957.Str, "Z", tipd_1956.Str))), top_1955);
return default;
}, 3, "", true);
InvokeC(GetC(c_1913, "b", ref _ic1924[368]), "setAttribute", ref _mc1925[178], ((V)("d")), CallT(half_1922, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1917 > 0.5) ? V.True : V.False)).Get(0));
fr_1923 = CallT(half_1922, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1917 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1913, "f", ref _ic1924[369]), "setAttribute", ref _mc1925[179], ((V)("d")), fr_1923.Get(0));
InvokeC(GetC(c_1913, "hl", ref _ic1924[371]), "setAttribute", ref _mc1925[183], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1923.Get(1), "slice", ref _mc1925[180], ((V)(2D)), ((V)((-2D)))), "map", ref _mc1925[181], Fn((V _arrowThis1986, int _argc1979, V p_1985, V _a1982, V _a1983, V _a1984, V[] _rest1980) => {
IC[] _ic1987 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1985, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_1985, 1), ((V)(((ToNum(GetC(c_1913, "H", ref _ic1987[370])) * hk_1917) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc1925[182], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1858 = Fn((V _self1988, int _argc1989, V w_1995, V _a1992, V _a1993, V _a1994, V[] _rest1990) => {
MC[] _mc2006 = _mc;
double up_1996 = 0;
V fall_1997 = default;
double wob_1998 = 0;
double h_1999 = 0;
double wb_2000 = 0;
double wn_2001 = 0;
double rh_2002 = 0;
if (_self1988.IsNullish) _self1988 = GlobalV;
if (((H2_1827 <= 0D) || LtN(w_1995, 0D))) {
return default;
}
up_1996 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1995) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1997 = Call(cl_18, V.Undef, ((V)((((ToNum(w_1995) - HOLD_1832) + T2_1831) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_1998 = ((GtN(w_1995, 0.42) && LtN(w_1995, (HOLD_1832 - T2_1831))) ? (FdLibm.Sin((ToNum(w_1995) * 34D)) * 3D) : 0D);
h_1999 = (((H2_1827 * up_1996) * (1D - (ToNum(fall_1997) * ToNum(fall_1997)))) + wob_1998);
if ((GeN(w_1995, (HOLD_1832 - T2_1831)) && !(NumTruthy(headOut_1856)))) {
double rh_2003 = 0;
headOut_1856 = 1D;
rh_2003 = (WC_1828 * 0.7);
Call(spawn_1847, V.Undef, ((V)(LX_1787)), ((V)(((WY_1786 - H2_1827) + rh_2003))), ((V)(((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1823)))), ((V)(rh_2003)), ((V)((WY_1786 + 4D))));
{
double i_2004 = 0;
i_2004 = 0D;
while (true) {
if (!((i_2004 < (6D + (8D * km_1823))))) break;
Call(spawn_1847, V.Undef, ((V)((LX_1787 + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * WC_1828)))), ((V)(((WY_1786 - H2_1827) + rh_2003))), ((V)(((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * (160D + (200D * km_1823))))), ((V)((-(60D + (ToNum(Call(Rq_1835, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1835, V.Undef)) * 3.5)))), ((V)(((WY_1786 - 10D) + (ToNum(Call(Rq_1835, V.Undef)) * 40D)))));
i_2004++;
}
}
}
if ((h_1999 < 4D)) {
InvokeC(colE_1853, "setAttribute", ref _mc2006[184], ((V)("d")), ((V)("")));
InvokeC(colC_1854, "setAttribute", ref _mc2006[185], ((V)("d")), ((V)("")));
InvokeC(colH_1855, "setAttribute", ref _mc2006[186], ((V)("d")), ((V)("")));
return default;
}
wb_2000 = (WC_1828 * (1.1 + (0.7 * ToNum(fall_1997))));
wn_2001 = ((WC_1828 * 0.56) * (1D - (0.25 * ToNum(fall_1997))));
rh_2002 = (NumTruthy(headOut_1856) ? (wn_2001 * 0.95) : (WC_1828 * 0.7));
InvokeC(colE_1853, "setAttribute", ref _mc2006[187], ((V)("d")), Call(colD_1857, V.Undef, ((V)(h_1999)), ((V)(wb_2000)), ((V)(wn_2001)), ((V)(rh_2002)), ((V)(0D))));
InvokeC(colC_1854, "setAttribute", ref _mc2006[188], ((V)("d")), Call(colD_1857, V.Undef, ((V)((h_1999 * 0.92))), ((V)((wb_2000 * 0.4))), ((V)((wn_2001 * 0.38))), ((V)((rh_2002 * 0.42))), ((V)(((-wn_2001) * 0.2)))));
InvokeC(colH_1855, "setAttribute", ref _mc2006[189], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1787 - (wn_2001 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1786 - (h_1999 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1787 - (wn_2001 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1786 - h_1999) + (rh_2002 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1860 = Fn((V _self2007, int _argc2008, V u_2014, V dt_2015, V _a2012, V _a2013, V[] _rest2009) => {
MC[] _mc2019 = _mc;
IC[] _ic2020 = _ic;
double w_2016 = 0;
V fo_2017 = default;
double fs_2018 = 0;
if (_self2007.IsNullish) _self2007 = GlobalV;
w_2016 = (ToNum(u_2014) - HSTOP_1824);
su_1849 = u_2014;
fo_2017 = (LtN(u_2014, HSTOP_1824) ? Call(cl_18, V.Undef, ((V)((ToNum(u_2014) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_2018 = (((0.35 + (0.65 * ToNum(fo_2017))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_2016 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1823)));
InvokeC(foam_1841, "setAttribute", ref _mc2019[190], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1787).S(" ").N((WY_1786 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_2018)))).S(")").End())));
InvokeC(foam_1841, "setAttribute", ref _mc2019[191], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_2017) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2016 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1842, "setAttribute", ref _mc2019[192], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((40D + (60D * km_1823)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2016 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1842, "setAttribute", ref _mc2019[193], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((9D + (12D * km_1823)) * ToNum(Call(cl_18, V.Undef, ((V)((w_2016 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1842, "setAttribute", ref _mc2019[194], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_2016 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_2016 > 0D) ? 1D : 0D))))));
if ((w_2016 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_828, "fan", ref _ic2020[372])))) {
double n_2021 = 0;
SetC(st_828, "fan", ((V)(1D)), ref _ic2020[373]);
n_2021 = Round((10D + (40D * km_1823)));
{
double i_2022 = 0;
i_2022 = 0D;
while (true) {
if (!((i_2022 < n_2021))) break;
double a_2024 = 0;
double sp_2025 = 0;
a_2024 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 2.3));
sp_2025 = ((150D + (380D * km_1823)) * (0.4 + (ToNum(Call(Rq_1835, V.Undef)) * 0.8)));
Call(spawn_1847, V.Undef, ((V)((LX_1787 + (FdLibm.Cos(a_2024) * 12D)))), ((V)((WY_1786 - 6D))), ((V)((FdLibm.Cos(a_2024) * sp_2025))), ((V)((FdLibm.Sin(a_2024) * sp_2025))), ((V)((2.5 + (ToNum(Call(Rq_1835, V.Undef)) * (3D + (4D * km_1823)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_2024) * sp_2025)) > 220D) ? ((WY_1786 + 50D) + (ToNum(Call(Rq_1835, V.Undef)) * 90D)) : ((WY_1786 - 12D) + (ToNum(Call(Rq_1835, V.Undef)) * 36D))))));
i_2022++;
}
}
}
InvokeC(crowns_1851, "forEach", ref _mc2019[195], Fn((V _arrowThis2033, int _argc2026, V c_2032, V _a2029, V _a2030, V _a2031, V[] _rest2027) => {
IC[] _ic2034 = _ic;
return Call(crownUpd_1852, V.Undef, c_2032, ((V)(((w_2016 - ToNum(GetC(c_2032, "t0", ref _ic2034[374]))) * ToNum((GetC(c_2032, "sp", ref _ic2034[375]) is var _t2035 && Truthy(_t2035) ? _t2035 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1858, V.Undef, ((V)((w_2016 - T2_1831))));
InvokeC(srings_1843, "forEach", ref _mc2019[200], Fn((V _arrowThis2043, int _argc2036, V r_2042, V _a2039, V _a2040, V _a2041, V[] _rest2037) => {
MC[] _mc2047 = _mc;
IC[] _ic2046 = _ic;
double q_2044 = 0;
double rr_2045 = 0;
q_2044 = (w_2016 - ToNum(GetC(r_2042, "d0", ref _ic2046[376])));
if (((q_2044 < 0D) || (GtN(GetC(r_2042, "d0", ref _ic2046[377]), 0.5) && (H2_1827 <= 0D)))) {
return default;
}
rr_2045 = (14D + ((((RX_1782 - IR_1785) - 24D) * (1D - FdLibm.Exp(((-q_2044) * 2.2)))) * (GtN(GetC(r_2042, "d0", ref _ic2046[378]), 0.5) ? 0.7 : 1D)));
InvokeC(GetC(r_2042, "e", ref _ic2046[379]), "setAttribute", ref _mc2047[196], ((V)("rx")), Call(r2_20, V.Undef, ((V)(rr_2045))));
InvokeC(GetC(r_2042, "e", ref _ic2046[380]), "setAttribute", ref _mc2047[197], ((V)("ry")), Call(r2_20, V.Undef, ((V)((rr_2045 * 0.2)))));
InvokeC(GetC(r_2042, "e", ref _ic2046[381]), "setAttribute", ref _mc2047[198], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_2044 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(GetC(r_2042, "e", ref _ic2046[382]), "setAttribute", ref _mc2047[199], ((V)("stroke-width")), Call(r2_20, V.Undef, ((V)((3.5 - (2D * ToNum(Call(cl_18, V.Undef, ((V)((q_2044 / 1.5))), ((V)(0D)), ((V)(1D))))))))));
return default;
}, 1, "", true));
{
foreach (V _k2048 in new JsIter(drops_1846)) {
V q_2049 = default;
q_2049 = _k2048;
double sp_2050 = 0;
double sx_2051 = 0;
if (!(Truthy(GetC(q_2049, "on", ref _ic2020[383])))) {
continue;
}
OpSetC(q_2049, "vy", 0, ((V)((900D * ToNum(dt_2015)))), ref _ic2020[384]);
OpSetC(q_2049, "x", 0, ((V)((ToNum(GetC(q_2049, "vx", ref _ic2020[385])) * ToNum(dt_2015)))), ref _ic2020[386]);
OpSetC(q_2049, "y", 0, ((V)((ToNum(GetC(q_2049, "vy", ref _ic2020[387])) * ToNum(dt_2015)))), ref _ic2020[388]);
if ((GtN(GetC(q_2049, "vy", ref _ic2020[389]), 0D) && Ge(GetC(q_2049, "y", ref _ic2020[390]), GetC(q_2049, "ly", ref _ic2020[391])))) {
SetC(q_2049, "on", ((V)(0D)), ref _ic2020[392]);
SetC(GetC(GetC(q_2049, "g", ref _ic2020[393]), "style", ref _ic2020[394]), "display", ((V)("none")), ref _ic2020[395]);
if (!(Truthy(GetC(q_2049, "ns", ref _ic2020[396])))) {
Call(land_1850, V.Undef, GetC(q_2049, "x", ref _ic2020[397]), GetC(q_2049, "ly", ref _ic2020[398]));
}
continue;
}
sp_2050 = Hypot(ToNum(GetC(q_2049, "vx", ref _ic2020[399])), ToNum(GetC(q_2049, "vy", ref _ic2020[400])));
sx_2051 = (1D + Min(0.7, (sp_2050 / 1000D)));
InvokeC(GetC(q_2049, "g", ref _ic2020[405]), "setAttribute", ref _mc2019[201], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2049, "x", ref _ic2020[401]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2049, "y", ref _ic2020[402]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_2049, "vy", ref _ic2020[403])), ToNum(GetC(q_2049, "vx", ref _ic2020[404]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_2051)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_2051))))).S(")").End())));
}
}
InvokeC(minis_1844, "forEach", ref _mc2019[208], Fn((V _arrowThis2059, int _argc2052, V o_2058, V _a2055, V _a2056, V _a2057, V[] _rest2053) => {
MC[] _mc2062 = _mc;
IC[] _ic2061 = _ic;
double q_2060 = 0;
q_2060 = (ToNum(su_1849) - ToNum(GetC(o_2058, "t0", ref _ic2061[406])));
if ((q_2060 > 0.6)) {
if ((q_2060 < 0.7)) {
InvokeC(GetC(o_2058, "e", ref _ic2061[407]), "setAttribute", ref _mc2062[202], ((V)("opacity")), ((V)(0D)));
}
return default;
}
InvokeC(GetC(o_2058, "e", ref _ic2061[409]), "setAttribute", ref _mc2062[203], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_2058, "x", ref _ic2061[408])));
InvokeC(GetC(o_2058, "e", ref _ic2061[411]), "setAttribute", ref _mc2062[204], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_2058, "y", ref _ic2061[410])));
InvokeC(GetC(o_2058, "e", ref _ic2061[412]), "setAttribute", ref _mc2062[205], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + ((20D * q_2060) / 0.6))))));
InvokeC(GetC(o_2058, "e", ref _ic2061[413]), "setAttribute", ref _mc2062[206], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((3D + ((20D * q_2060) / 0.6)) * 0.28)))));
InvokeC(GetC(o_2058, "e", ref _ic2061[414]), "setAttribute", ref _mc2062[207], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_2060 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1845, "forEach", ref _mc2019[215], Fn((V _arrowThis2070, int _argc2063, V o_2069, V _a2066, V _a2067, V _a2068, V[] _rest2064) => {
MC[] _mc2074 = _mc;
IC[] _ic2073 = _ic;
double q_2071 = 0;
V g_2072 = default;
q_2071 = (ToNum(su_1849) - ToNum(GetC(o_2069, "t0", ref _ic2073[415])));
if ((q_2071 > 1.2)) {
if ((q_2071 < 1.3)) {
InvokeC(GetC(o_2069, "e", ref _ic2073[416]), "setAttribute", ref _mc2074[209], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_2072 = Call(cl_18, V.Undef, ((V)((q_2071 / 0.08))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(o_2069, "e", ref _ic2073[418]), "setAttribute", ref _mc2074[210], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_2069, "x", ref _ic2073[417])));
InvokeC(GetC(o_2069, "e", ref _ic2073[420]), "setAttribute", ref _mc2074[211], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_2069, "y", ref _ic2073[419])));
InvokeC(GetC(o_2069, "e", ref _ic2073[421]), "setAttribute", ref _mc2074[212], ((V)("rx")), Call(r2_20, V.Undef, ((V)((9D * ToNum(g_2072))))));
InvokeC(GetC(o_2069, "e", ref _ic2073[422]), "setAttribute", ref _mc2074[213], ((V)("ry")), Call(r2_20, V.Undef, ((V)((3D * ToNum(g_2072))))));
InvokeC(GetC(o_2069, "e", ref _ic2073[423]), "setAttribute", ref _mc2074[214], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_2071 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1895, V.Undef, ((V)(w_2016)), dt_2015);
if (Truthy(bow_1859)) {
InvokeC(bow_1859, "setAttribute", ref _mc2019[216], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_2016 - ((CV_1829 >= 1D) ? CD_1868 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1895 = Fn((V _self2075, int _argc2076, V w_2082, V dt_2083, V _a2080, V _a2081, V[] _rest2077) => {
MC[] _mc2094 = _mc;
IC[] _ic2093 = _ic;
double tau_2084 = 0;
V body_2085 = default;
V edge_2086 = default;
V rim_2087 = default;
if (_self2075.IsNullish) _self2075 = GlobalV;
{
foreach (V _k2088 in new JsIter(lens_1891)) {
V q_2089 = default;
q_2089 = _k2088;
double tau_2090 = 0;
double s_2091 = 0;
double sc_2092 = 0;
tau_2090 = (ToNum(w_2082) - ToNum(GetC(q_2089, "ta", ref _ic2093[424])));
if ((tau_2090 < 0D)) {
continue;
}
if (Gt(((V)(tau_2090)), GetC(q_2089, "life", ref _ic2093[425]))) {
if (!(Truthy(GetC(q_2089, "gone", ref _ic2093[426])))) {
SetC(q_2089, "gone", ((V)(1D)), ref _ic2093[427]);
InvokeC(GetC(q_2089, "g", ref _ic2093[428]), "setAttribute", ref _mc2094[217], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_2091 = ((ToNum(GetC(q_2089, "v0", ref _ic2093[429])) * tau_2090) + (((0.5 * ToNum(GetC(q_2089, "a", ref _ic2093[430]))) * tau_2090) * tau_2090));
sc_2092 = ((tau_2090 < 0.08) ? (1.25 - ((0.25 * tau_2090) / 0.08)) : 1D);
InvokeC(GetC(q_2089, "g", ref _ic2093[434]), "setAttribute", ref _mc2094[218], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_2089, "x", ref _ic2093[431]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_2090 * 5D))), GetC(q_2089, "ph", ref _ic2093[432])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_2089, "y0", ref _ic2093[433]), ((V)(s_2091))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2092)))).S(")").End())));
InvokeC(GetC(q_2089, "g", ref _ic2093[436]), "setAttribute", ref _mc2094[219], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_2089, "life", ref _ic2093[435])) - tau_2090) / 0.35))), ((V)(0D)), ((V)(1D)))));
InvokeC(GetC(q_2089, "tr", ref _ic2093[437]), "setAttribute", ref _mc2094[220], ((V)("d")), ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, ((V)((-Min(s_2091, 90D)))))).S("L0 0").End())));
}
}
if ((CV_1829 <= 0D)) {
return default;
}
if ((LtN(w_2082, CR0_1864) || GtN(w_2082, (CD_1868 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1871, "style", ref _ic2093[438]), "display", ref _ic2093[439]), "none")) {
SetC(GetC(cvG_1871, "style", ref _ic2093[440]), "display", ((V)("none")), ref _ic2093[441]);
}
return default;
}
SetC(GetC(cvG_1871, "style", ref _ic2093[442]), "display", ((V)("")), ref _ic2093[443]);
if (!(NumTruthy(cvSfx_1892))) {
cvSfx_1892 = 1D;
InvokeC(SFX_21, "splash", ref _mc2094[221]);
}
if (((!(NumTruthy(cvHit_1893)) && GeN(w_2082, CR1_1865)) && (CV_1829 > 0D))) {
cvHit_1893 = 1D;
InvokeC(SFX_21, "splash", ref _mc2094[222]);
}
tau_2084 = (ToNum(w_2082) - U0_1861);
body_2085 = ((V)(""));
edge_2086 = ((V)(""));
rim_2087 = ((V)(""));
if (LtN(w_2082, F0_1862)) {
V xt_2095 = default;
V xb_2096 = default;
double yT_2097 = 0;
double yB_2098 = 0;
double wb0_2099 = 0;
double wb_2100 = 0;
double wt_2101 = 0;
xt_2095 = Call(cl_18, V.Undef, ((V)((tau_2084 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_2096 = Call(cl_18, V.Undef, ((V)(((tau_2084 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_2097 = (WY_1786 - (((WY_1786 + (0.6 * ToNum(H_739))) * ToNum(xt_2095)) * (1.6 - (0.6 * ToNum(xt_2095)))));
yB_2098 = (WY_1786 - (((WY_1786 + (0.25 * ToNum(H_739))) * ToNum(xb_2096)) * (1.4 - (0.4 * ToNum(xb_2096)))));
wb0_2099 = (((CV_1829 >= 1D) ? 150D : 105D) * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_2084 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_2100 = (wb0_2099 * (1D - (0.55 * ToNum(xb_2096))));
wt_2101 = (wb0_2099 * (1.15 + (((CV_1829 >= 1D) ? 1.9 : 0.8) * ToNum(xt_2095))));
if ((((yB_2098 + 50D) > 0D) && ((yB_2098 - yT_2097) > 2D))) {
V P_2102 = default;
P_2102 = Call(plumeP_1896, V.Undef, ((V)(yT_2097)), ((V)(yB_2098)), ((V)(wb_2100)), ((V)(wt_2101)), w_2082, (LeN(xb_2096, 0D) ? V.True : V.False));
body_2085 = (edge_2086 = GetI(P_2102, 0));
InvokeC(cvFoam_1877, "setAttribute", ref _mc2094[223], ((V)("d")), GetI(P_2102, 1));
InvokeC(cvLight_1876, "setAttribute", ref _mc2094[224], ((V)("d")), GetI(Call(plumeP_1896, V.Undef, ((V)((yT_2097 + (0.14 * (yB_2098 - yT_2097))))), ((V)(yB_2098)), ((V)((wb_2100 * 0.5))), ((V)((wt_2101 * 0.58))), Add(w_2082, ((V)(1.7))), (LeN(xb_2096, 0D) ? V.True : V.False)), 0));
Object_assign(cvB_1894, Lit(ref _sh[50], _ln[50], ((V)(wt_2101)), ((V)(yT_2097))));
} else {
InvokeC(cvFoam_1877, "setAttribute", ref _mc2094[225], ((V)("d")), ((V)("")));
InvokeC(cvLight_1876, "setAttribute", ref _mc2094[226], ((V)("d")), ((V)("")));
SetC(cvB_1894, "top", ((V)((-999D))), ref _ic2093[444]);
}
} else {
V full_2103 = default;
V q_2104 = default;
V qd_2105 = default;
V yT_2106 = default;
V yB_2107 = default;
V F_2108 = default;
InvokeC(cvFoam_1877, "setAttribute", ref _mc2094[227], ((V)("d")), ((V)("")));
InvokeC(cvLight_1876, "setAttribute", ref _mc2094[228], ((V)("d")), ((V)("")));
SetC(cvB_1894, "top", ((V)((-999D))), ref _ic2093[445]);
full_2103 = ((CV_1829 >= 1D) ? V.True : V.False);
q_2104 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2082) - F0_1862) / (F1_1863 - F0_1862)))), ((V)(0D)), ((V)(1D)));
qd_2105 = Call(cl_18, V.Undef, ((V)(((ToNum(w_2082) - CH_1867) / (CD_1868 - CH_1867)))), ((V)(0D)), ((V)(1D)));
yT_2106 = V.Undef;
yB_2107 = V.Undef;
if (Truthy(full_2103)) {
yB_2107 = (LtN(w_2082, F1_1863) ? ((V)(((-70D) + (ToNum(Add(H_739, ((V)(140D)))) * ((0.35 * ToNum(q_2104)) + ((0.65 * ToNum(q_2104)) * ToNum(q_2104))))))) : Add(H_739, ((V)(200D))));
yT_2106 = (LtN(w_2082, CH_1867) ? ((V)((-400D))) : Call(lerp_19, V.Undef, ((V)(CTOP_1869)), Add(H_739, ((V)(110D))), ((V)((ToNum(qd_2105) * ToNum(qd_2105))))));
} else {
double hb_2109 = 0;
double ys_2110 = 0;
hb_2109 = (0.75 * ToNum(H_739));
ys_2110 = (0.52 * ToNum(H_739));
yB_2107 = ((V)((LtN(w_2082, CH_1867) ? (((-70D) + ((ys_2110 + 70D) * ((0.35 * ToNum(q_2104)) + ((0.65 * ToNum(q_2104)) * ToNum(q_2104))))) + (GtN(w_2082, F1_1863) ? ((8D * FdLibm.Sin(((ToNum(w_2082) - F1_1863) * 30D))) * FdLibm.Exp(((-(ToNum(w_2082) - F1_1863)) * 12D))) : 0D)) : (ys_2110 + (((((ToNum(H_739) - ys_2110) + hb_2109) + 110D) * ToNum(qd_2105)) * ToNum(qd_2105))))));
yT_2106 = ((V)((ToNum(yB_2107) - hb_2109)));
}
F_2108 = Call(fallP_1897, V.Undef, ((V)((-40D))), Add(W_738, ((V)(40D))), yT_2106, yB_2107, w_2082);
body_2085 = GetC(F_2108, "body", ref _ic2093[446]);
edge_2086 = Add(GetC(F_2108, "bot", ref _ic2093[447]), GetC(F_2108, "top", ref _ic2093[448]));
rim_2087 = Add(GetC(F_2108, "botIn", ref _ic2093[449]), GetC(F_2108, "topIn", ref _ic2093[450]));
}
InvokeC(fdr_1887, "forEach", ref _mc2094[230], Fn((V _arrowThis2118, int _argc2111, V q_2117, V _a2114, V _a2115, V _a2116, V[] _rest2112) => {
MC[] _mc2122 = _mc;
IC[] _ic2121 = _ic;
double ta_2119 = 0;
double y_2120 = 0;
ta_2119 = (ToNum(w_2082) - ToNum(GetC(q_2117, "t0", ref _ic2121[451])));
if (((ta_2119 < 0D) || GtN(w_2082, (F1_1863 + 0.02)))) {
if (Truthy(GetC(q_2117, "on", ref _ic2121[452]))) {
SetC(q_2117, "on", ((V)(0D)), ref _ic2121[453]);
SetC(GetC(GetC(q_2117, "g", ref _ic2121[454]), "style", ref _ic2121[455]), "display", ((V)("none")), ref _ic2121[456]);
}
return default;
}
y_2120 = (((-20D) + (ToNum(GetC(q_2117, "v", ref _ic2121[457])) * ta_2119)) + ((700D * ta_2119) * ta_2119));
if (Gt(((V)(y_2120)), Add(H_739, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_2117, "on", ref _ic2121[458])))) {
SetC(q_2117, "on", ((V)(1D)), ref _ic2121[459]);
SetC(GetC(GetC(q_2117, "g", ref _ic2121[460]), "style", ref _ic2121[461]), "display", ((V)("")), ref _ic2121[462]);
}
InvokeC(GetC(q_2117, "g", ref _ic2121[464]), "setAttribute", ref _mc2122[229], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_2117, "x", ref _ic2121[463]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2120)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_2119 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
InvokeC(cvBody_1874, "setAttribute", ref _mc2094[231], ((V)("d")), body_2085);
InvokeC(cvClip_1873, "setAttribute", ref _mc2094[232], ((V)("d")), body_2085);
InvokeC(cvEdge_1878, "setAttribute", ref _mc2094[233], ((V)("d")), edge_2086);
InvokeC(cvRim_1879, "setAttribute", ref _mc2094[234], ((V)("d")), rim_2087);
InvokeC(caus_1880, "forEach", ref _mc2094[237], Fn((V _arrowThis2130, int _argc2123, V c_2129, V _a2126, V _a2127, V _a2128, V[] _rest2124) => {
MC[] _mc2132 = _mc;
IC[] _ic2131 = _ic;
OpSetC(c_2129, "x", 0, ((V)((ToNum(GetC(c_2129, "vx", ref _ic2131[465])) * ToNum(dt_2083)))), ref _ic2131[466]);
if (LtN(GetC(c_2129, "x", ref _ic2131[467]), (-120D))) {
OpSetC(c_2129, "x", 0, Add(W_738, ((V)(240D))), ref _ic2131[468]);
}
if (Gt(GetC(c_2129, "x", ref _ic2131[469]), Add(W_738, ((V)(120D))))) {
OpSetC(c_2129, "x", 1, Add(W_738, ((V)(240D))), ref _ic2131[470]);
}
InvokeC(GetC(c_2129, "e", ref _ic2131[472]), "setAttribute", ref _mc2132[235], ((V)("cx")), Call(r2_20, V.Undef, GetC(c_2129, "x", ref _ic2131[471])));
InvokeC(GetC(c_2129, "e", ref _ic2131[475]), "setAttribute", ref _mc2132[236], ((V)("cy")), Call(r2_20, V.Undef, Add(GetC(c_2129, "y", ref _ic2131[473]), ((V)((6D * FdLibm.Sin(((ToNum(w_2082) * 3D) + (ToNum(GetC(c_2129, "x", ref _ic2131[474])) * 0.01)))))))));
return default;
}, 1, "", true));
InvokeC(bubs_1881, "forEach", ref _mc2094[240], Fn((V _arrowThis2140, int _argc2133, V b_2139, V _a2136, V _a2137, V _a2138, V[] _rest2134) => {
MC[] _mc2142 = _mc;
IC[] _ic2141 = _ic;
OpSetC(b_2139, "y", 0, ((V)((ToNum((LtN(w_2082, F1_1863) ? ((V)(700D)) : GetC(b_2139, "vy", ref _ic2141[476]))) * ToNum(dt_2083)))), ref _ic2141[477]);
if (LtN(GetC(b_2139, "y", ref _ic2141[478]), (-20D))) {
OpSetC(b_2139, "y", 0, Add(H_739, ((V)(60D))), ref _ic2141[479]);
}
if (Gt(GetC(b_2139, "y", ref _ic2141[480]), Add(H_739, ((V)(40D))))) {
OpSetC(b_2139, "y", 1, Add(H_739, ((V)(60D))), ref _ic2141[481]);
}
InvokeC(GetC(b_2139, "e", ref _ic2141[484]), "setAttribute", ref _mc2142[238], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(b_2139, "x", ref _ic2141[482]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_2082) * 7D))), GetC(b_2139, "ph", ref _ic2141[483]))))))))));
InvokeC(GetC(b_2139, "e", ref _ic2141[486]), "setAttribute", ref _mc2142[239], ((V)("cy")), Call(r2_20, V.Undef, GetC(b_2139, "y", ref _ic2141[485])));
return default;
}, 1, "", true));
InvokeC(strk_1882, "forEach", ref _mc2094[242], Fn((V _arrowThis2150, int _argc2143, V s_2149, V _a2146, V _a2147, V _a2148, V[] _rest2144) => {
MC[] _mc2154 = _mc;
IC[] _ic2153 = _ic;
V fl_2151 = default;
V L_2152 = default;
fl_2151 = (LtN(w_2082, (F1_1863 + 0.08)) ? V.True : V.False);
L_2152 = (Truthy(fl_2151) ? ((V)((ToNum(GetC(s_2149, "l", ref _ic2153[487])) * 1.8))) : GetC(s_2149, "l", ref _ic2153[488]));
OpSetC(s_2149, "y", 0, ((V)(((Truthy(fl_2151) ? 1100D : (-90D)) * ToNum(dt_2083)))), ref _ic2153[489]);
if (LtN(GetC(s_2149, "y", ref _ic2153[490]), ((-ToNum(GetC(s_2149, "l", ref _ic2153[491]))) * 2D))) {
OpSetC(s_2149, "y", 0, Add(H_739, ((V)((ToNum(GetC(s_2149, "l", ref _ic2153[492])) * 4D)))), ref _ic2153[493]);
}
if (Gt(GetC(s_2149, "y", ref _ic2153[494]), Add(H_739, GetC(s_2149, "l", ref _ic2153[495])))) {
OpSetC(s_2149, "y", 1, Add(H_739, ((V)((ToNum(GetC(s_2149, "l", ref _ic2153[496])) * 4D)))), ref _ic2153[497]);
}
InvokeC(GetC(s_2149, "e", ref _ic2153[500]), "setAttribute", ref _mc2154[241], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(s_2149, "x", ref _ic2153[498]))).S(" ").V(Call(r2_20, V.Undef, GetC(s_2149, "y", ref _ic2153[499]))).S("q").N((Truthy(fl_2151) ? 3D : 12D)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(L_2152) * 0.5))))).S(" 0 ").V(Call(r2_20, V.Undef, L_2152)).End())));
return default;
}, 1, "", true));
InvokeC(cspr_1888, "forEach", ref _mc2094[247], Fn((V _arrowThis2163, int _argc2155, V q_2161, V i_2162, V _a2159, V _a2160, V[] _rest2156) => {
MC[] _mc2168 = _mc;
IC[] _ic2165 = _ic;
double tl_2164 = 0;
tl_2164 = ((U0_1861 + 0.03) + ((0.2 * ToNum(i_2162)) / ToNum(GetLen(cspr_1888))));
if ((((!(Truthy(GetC(q_2161, "on", ref _ic2165[501]))) && LtN(w_2082, F0_1862)) && GtN(GetC(cvB_1894, "top", ref _ic2165[502]), (-10D))) && GeN(w_2082, tl_2164))) {
double x_2166 = 0;
x_2166 = (PX_1780 + ((((ToNum(Call(Rq_1835, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1894, "bw", ref _ic2165[503]))) * 0.9));
Object_assign(q_2161, Lit(ref _sh[51], _ln[51], ((V)(1D)), w_2082, ((V)(x_2166)), ((V)((ToNum(GetC(cvB_1894, "top", ref _ic2165[504])) - 6D))), ((V)((((x_2166 - PX_1780) * 1.4) + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1835, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_2161, "on", ref _ic2165[505]), 1D)) {
double g_2167 = 0;
OpSetC(q_2161, "vy", 0, ((V)((900D * ToNum(dt_2083)))), ref _ic2165[506]);
OpSetC(q_2161, "x", 0, ((V)((ToNum(GetC(q_2161, "vx", ref _ic2165[507])) * ToNum(dt_2083)))), ref _ic2165[508]);
OpSetC(q_2161, "y", 0, ((V)((ToNum(GetC(q_2161, "vy", ref _ic2165[509])) * ToNum(dt_2083)))), ref _ic2165[510]);
g_2167 = (1D + ((ToNum(w_2082) - ToNum(GetC(q_2161, "t0", ref _ic2165[511]))) * 2D));
if ((((ToNum(w_2082) - ToNum(GetC(q_2161, "t0", ref _ic2165[512]))) > 0.7) || Gt(GetC(q_2161, "y", ref _ic2165[513]), Add(H_739, ((V)(30D)))))) {
SetC(q_2161, "on", ((V)(2D)), ref _ic2165[514]);
InvokeC(GetC(q_2161, "e", ref _ic2165[515]), "setAttribute", ref _mc2168[243], ((V)("cy")), ((V)((-99D))));
} else {
InvokeC(GetC(q_2161, "e", ref _ic2165[517]), "setAttribute", ref _mc2168[244], ((V)("cx")), Call(r2_20, V.Undef, GetC(q_2161, "x", ref _ic2165[516])));
InvokeC(GetC(q_2161, "e", ref _ic2165[519]), "setAttribute", ref _mc2168[245], ((V)("cy")), Call(r2_20, V.Undef, GetC(q_2161, "y", ref _ic2165[518])));
InvokeC(GetC(q_2161, "e", ref _ic2165[522]), "setAttribute", ref _mc2168[246], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2161, "x", ref _ic2165[520])) * (1D - g_2167)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2161, "y", ref _ic2165[521])) * (1D - g_2167)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(g_2167)))).S(")").End())));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1896 = FnTup((V _self2169, int _argc2170, V yT_2176, V yB_2177, V wb_2178, V wt_2179, V[] _rest2171) => {
MC[] _mc2201 = _mc;
V P_2182 = default;
V C_2183 = default;
double hg_2184 = 0;
V hw_2185 = default;
V mid_2186 = default;
V N_2187 = default;
JsStrBuf d_2188 = null;
JsStrBuf f_2189 = null;
V w_2180 = default;
V att_2181 = default;
if (_self2169.IsNullish) _self2169 = GlobalV;
w_2180 = (_argc2170 > 4 ? _rest2171[0] : V.Undef);
att_2181 = (_argc2170 > 5 ? _rest2171[1] : V.Undef);
P_2182 = Arr();
C_2183 = Arr();
hg_2184 = Max(1D, (ToNum(yB_2177) - ToNum(yT_2176)));
hw_2185 = Fn((V _arrowThis2197, int _argc2190, V s_2196, V _a2193, V _a2194, V _a2195, V[] _rest2191) => {
return Add(Add(wb_2178, ((V)(((ToNum(wt_2179) - ToNum(wb_2178)) * Pow(ToNum(s_2196), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_2196) * 8D) + (ToNum(w_2180) * 13D)))))));
}, 1, "", true);
{
double i_2198 = 0;
i_2198 = 0D;
while (true) {
if (!((i_2198 <= 12D))) break;
double a_2200 = 0;
a_2200 = ((i_2198 / 12D) * System.Math.PI);
PushC(P_2182, ref _mc2201[248], Arr(((V)((PX_1780 + (FdLibm.Cos(a_2200) * ToNum(wb_2178))))), Add(yB_2177, ((V)((FdLibm.Sin(a_2200) * (Truthy(att_2181) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_2198 * 1.7) + (ToNum(w_2180) * 6D)))))))))))));
i_2198++;
}
}
{
double i_2202 = 0;
i_2202 = 1D;
while (true) {
if (!((i_2202 <= 8D))) break;
PushC(P_2182, ref _mc2201[249], Arr(((V)((PX_1780 - ToNum(Call(hw_2185, V.Undef, ((V)((i_2202 / 8D)))))))), ((V)((ToNum(yB_2177) - ((hg_2184 * i_2202) / 8D))))));
i_2202++;
}
}
{
double i_2204 = 0;
i_2204 = 0D;
while (true) {
if (!((i_2204 <= 30D))) break;
double u_2206 = 0;
double lump_2207 = 0;
double pt_2208 = 0;
V p_2209 = default;
u_2206 = (i_2204 / 30D);
lump_2207 = System.Math.Abs(FdLibm.Sin((((u_2206 * System.Math.PI) * 4.5) + (ToNum(w_2180) * 2.2))));
pt_2208 = Pow((1D - lump_2207), 10D);
p_2209 = Arr(((V)((PX_1780 + ((((u_2206 * 2D) - 1D) * ToNum(Call(hw_2185, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_2176) - (12D * FdLibm.Sin((u_2206 * System.Math.PI)))) - (20D * lump_2207)) - (26D * pt_2208)))));
PushC(P_2182, ref _mc2201[250], p_2209);
PushC(C_2183, ref _mc2201[251], p_2209);
i_2204++;
}
}
{
double i_2210 = 0;
i_2210 = 8D;
while (true) {
if (!((i_2210 >= 1D))) break;
PushC(P_2182, ref _mc2201[252], Arr(Add(((V)(PX_1780)), Call(hw_2185, V.Undef, ((V)((i_2210 / 8D))))), ((V)((ToNum(yB_2177) - ((hg_2184 * i_2210) / 8D))))));
i_2210--;
}
}
mid_2186 = Fn((V _arrowThis2220, int _argc2212, V p_2218, V q_2219, V _a2216, V _a2217, V[] _rest2213) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2218, 0), GetI(q_2219, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2218, 1), GetI(q_2219, 1))) / 2D))))).End()));
}, 2, "", true);
N_2187 = GetLen(P_2182);
d_2188 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_2186, V.Undef, GetI(P_2182, 0), GetI(P_2182, 1))).End());
{
double i_2221 = 0;
i_2221 = 1D;
while (true) {
if (!(Le(((V)(i_2221)), N_2187))) break;
V p_2223 = default;
p_2223 = GetIdx(P_2182, (i_2221 % ToNum(N_2187)));
d_2188.S("Q").V(Call(r2_20, V.Undef, GetI(p_2223, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2223, 1))).S(" ").V(Call(mid_2186, V.Undef, p_2223, GetIdx(P_2182, ((i_2221 + 1D) % ToNum(N_2187)))));
i_2221++;
}
}
f_2189 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_2183, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_2183, 0), 1))).End());
{
double i_2224 = 0;
i_2224 = 1D;
while (true) {
if (!((i_2224 < (ToNum(GetLen(C_2183)) - 1D)))) break;
f_2189.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2183, i_2224), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_2183, i_2224), 1))).S(" ").V(Call(mid_2186, V.Undef, GetIdx(C_2183, i_2224), GetIdx(C_2183, (i_2224 + 1D))));
i_2224++;
}
}
return new Tup(((V)(string.Concat(d_2188.Str, "Z"))), ((V)(f_2189.Str)));
return default;
}, 6, "plumeP", false);
fallP_1897 = Fn((V _self2226, int _argc2227, V xL_2233, V xR_2234, V yT_2235, V yB_2236, V[] _rest2228) => {
MC[] _mc2262 = _mc;
IC[] _ic2255 = _ic;
double wd_2238 = 0;
double N_2239 = 0;
V bt_2240 = default;
V tp_2241 = default;
V pl_2242 = default;
V on_2243 = default;
V bo_2244 = default;
V w_2237 = default;
if (_self2226.IsNullish) _self2226 = GlobalV;
w_2237 = (_argc2227 > 4 ? _rest2228[0] : V.Undef);
wd_2238 = (ToNum(xR_2234) - ToNum(xL_2233));
N_2239 = Round((wd_2238 / 3.5));
bt_2240 = Arr();
tp_2241 = Arr();
{
double i_2245 = 0;
i_2245 = 0D;
while (true) {
if (!((i_2245 <= N_2239))) break;
double u_2247 = 0;
V x_2248 = default;
double b_2249 = 0;
double f_2250 = 0;
double hu_2251 = 0;
u_2247 = (i_2245 / N_2239);
x_2248 = Add(xL_2233, ((V)((wd_2238 * u_2247))));
b_2249 = 0D;
f_2250 = 0D;
hu_2251 = 0D;
{
foreach (V _k2252 in new JsIter(blg_1884)) {
V q_2253 = default;
q_2253 = _k2252;
double d_2254 = 0;
d_2254 = ((u_2247 - ToNum(GetC(q_2253, "u", ref _ic2255[523]))) / ToNum(GetC(q_2253, "r", ref _ic2255[524])));
if (((d_2254 * d_2254) < 1D)) {
b_2249 = Max(b_2249, (ToNum(GetC(q_2253, "A", ref _ic2255[525])) * System.Math.Sqrt((1D - (d_2254 * d_2254)))));
}
}
}
{
foreach (V _k2256 in new JsIter(fng_1885)) {
V q_2257 = default;
q_2257 = _k2256;
double d_2258 = 0;
d_2258 = (((u_2247 - ToNum(GetC(q_2257, "u", ref _ic2255[526]))) * wd_2238) / ToNum(GetC(q_2257, "w", ref _ic2255[527])));
if (((d_2258 * d_2258) < 1D)) {
f_2250 = Max(f_2250, ((ToNum(GetC(q_2257, "L", ref _ic2255[528])) - ToNum(GetC(q_2257, "w", ref _ic2255[529]))) + (ToNum(GetC(q_2257, "w", ref _ic2255[530])) * System.Math.Sqrt((1D - (d_2258 * d_2258))))));
}
}
}
{
foreach (V _k2259 in new JsIter(hmp_1886)) {
V q_2260 = default;
q_2260 = _k2259;
double d_2261 = 0;
d_2261 = ((u_2247 - ToNum(GetC(q_2260, "u", ref _ic2255[531]))) / ToNum(GetC(q_2260, "r", ref _ic2255[532])));
if (((d_2261 * d_2261) < 1D)) {
hu_2251 = Max(hu_2251, (ToNum(GetC(q_2260, "A", ref _ic2255[533])) * System.Math.Sqrt((1D - (d_2261 * d_2261)))));
}
}
}
PushC(bt_2240, ref _mc2262[253], Arr(x_2248, Add(Add(yB_2236, ((V)(Max(b_2249, f_2250)))), ((V)((3D * FdLibm.Sin(((u_2247 * 23D) + (ToNum(w_2237) * 9D)))))))));
PushC(tp_2241, ref _mc2262[254], Arr(x_2248, ((V)(((ToNum(yT_2235) - hu_2251) + (3D * FdLibm.Sin(((u_2247 * 17D) - (ToNum(w_2237) * 6D)))))))));
i_2245++;
}
}
pl_2242 = Fn((V _arrowThis2271, int _argc2263, V a_2269, V dy_2270, V _a2267, V _a2268, V[] _rest2264) => {
MC[] _mc2281 = _mc;
return InvokeC(InvokeC(a_2269, "map", ref _mc2281[255], Fn((V _arrowThis2280, int _argc2272, V p_2278, V i_2279, V _a2276, V _a2277, V[] _rest2273) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_2279) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_2278, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2278, 1), dy_2270))).End()));
}, 2, "", true)), "join", ref _mc2281[256], ((V)("")));
}, 2, "", true);
on_2243 = (GtN(yT_2235, (-60D)) ? V.True : V.False);
bo_2244 = (Lt(yB_2236, Add(H_739, ((V)(120D)))) ? V.True : V.False);
return Lit(ref _sh[52], _ln[52], ((V)(JsStrBuf.Begin().V(Add(Call(pl_2242, V.Undef, bt_2240, ((V)(0D))), InvokeC(Call(pl_2242, V.Undef, InvokeC(InvokeC(tp_2241, "slice", ref _mc2262[257]), "reverse", ref _mc2262[258]), ((V)(0D))), "replace", ref _mc2262[259], ((V)("M")), ((V)("L"))))).S("Z").End())), (Truthy(bo_2244) ? Call(pl_2242, V.Undef, bt_2240, ((V)(0D))) : ((V)(""))), (Truthy(on_2243) ? Call(pl_2242, V.Undef, tp_2241, ((V)(0D))) : ((V)(""))), (Truthy(bo_2244) ? Call(pl_2242, V.Undef, bt_2240, ((V)((-9D)))) : ((V)(""))), (Truthy(on_2243) ? Call(pl_2242, V.Undef, tp_2241, ((V)(9D))) : ((V)(""))));
return default;
}, 5, "fallP", false);
preScene_1903 = Fn((V _self2282, int _argc2283, V LV_2289, V _a2286, V _a2287, V _a2288, V[] _rest2284) => {
MC[] _mc2310 = _mc;
IC[] _ic2309 = _ic;
V G_2290 = default;
V BG_2291 = default;
V shad_2292 = default;
V fl_2293 = default;
V fr2_2294 = default;
V pins_2295 = default;
V bEl_2296 = default;
V bR_2297 = default;
V hand_2298 = default;
V ball_2299 = default;
double tossN_2300 = 0;
double s1_2301 = 0;
V committed_2302 = default;
V mk_2303 = default;
V notes_2304 = default;
double noteN_2305 = 0;
double noteT_2306 = 0;
double splT_2307 = 0;
V eo_2308 = default;
if (_self2282.IsNullish) _self2282 = GlobalV;
G_2290 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
BG_2291 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_763, "insertBefore", ref _mc2310[260], BG_2291, GetC(scF_763, "firstChild", ref _ic2309[534]));
shad_2292 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[53], _ln[53], ((V)(LX_1787)), ((V)((WY_1786 - 7D))), ((V)(2D)), ((V)(1D)), ((V)("#0b3a78")), ((V)(0D))), scB_755);
fl_2293 = InvokeC(friends_823, "find", ref _mc2310[261], Fn((V _arrowThis2318, int _argc2311, V f_2317, V _a2314, V _a2315, V _a2316, V[] _rest2312) => {
IC[] _ic2319 = _ic;
return ((!(Truthy(GetC(f_2317, "in", ref _ic2319[535]))) && LtN(GetC(f_2317, "side", ref _ic2319[536]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2294 = InvokeC(friends_823, "find", ref _mc2310[262], Fn((V _arrowThis2327, int _argc2320, V f_2326, V _a2323, V _a2324, V _a2325, V[] _rest2321) => {
IC[] _ic2328 = _ic;
return ((!(Truthy(GetC(f_2326, "in", ref _ic2328[537]))) && GtN(GetC(f_2326, "side", ref _ic2328[538]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2295 = InvokeC(friends_823, "filter", ref _mc2310[263], Fn((V _arrowThis2336, int _argc2329, V f_2335, V _a2332, V _a2333, V _a2334, V[] _rest2330) => {
IC[] _ic2337 = _ic;
return GetC(f_2335, "in", ref _ic2337[539]);
}, 1, "", true));
bEl_2296 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2291);
SetC(bEl_2296, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2309[540]);
bR_2297 = InvokeC(bEl_2296, "querySelector", ref _mc2310[264], ((V)(".ygsBr")));
hand_2298 = FnTup((V _arrowThis2345, int _argc2338, V f_2344, V _a2341, V _a2342, V _a2343, V[] _rest2339) => {
IC[] _ic2346 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2344, "x", ref _ic2346[541]), (GetC(f_2344, "rdx", ref _ic2346[542]) is var _t2347 && Truthy(_t2347) ? _t2347 : ((V)(0D))))) - (4D * ToNum(GetC(f_2344, "side", ref _ic2346[543])))))), ((V)((ToNum(GetC(f_2344, "y", ref _ic2346[544])) - 116D))));
}, 1, "", true);
ball_2299 = Lit(ref _sh[54], _ln[54], ((V)("held")), fl_2293, ((V)(0D)), fl_2293, fr2_2294, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2300 = 0D;
s1_2301 = 0D;
committed_2302 = (false ? V.True : V.False);
mk_2303 = Fn((V _arrowThis2356, int _argc2348, V txt_2354, V col_2355, V _a2352, V _a2353, V[] _rest2349) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2355).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2354).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_823, "forEach", ref _mc2310[265], Fn((V _arrowThis2364, int _argc2357, V fr_2363, V _a2360, V _a2361, V _a2362, V[] _rest2358) => {
IC[] _ic2365 = _ic;
SetC(fr_2363, "rdx", ((V)(0D)), ref _ic2365[545]);
SetC(fr_2363, "yw", ((V)((Truthy(GetC(fr_2363, "in", ref _ic2365[547])) ? 0D : (LtN(GetC(fr_2363, "side", ref _ic2365[546]), 0D) ? 22D : (-22D))))), ref _ic2365[548]);
SetC(fr_2363, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[55], _ln[55], ((V)(0D))), G_2290), ref _ic2365[549]);
SetC(GetC(fr_2363, "mk", ref _ic2365[550]), "innerHTML", (SEqN(LV_2289, 2D) ? Call(mk_2303, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2289, 1D) ? Call(mk_2303, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2365[551]);
SetC(fr_2363, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[56], _ln[56], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2290), ref _ic2365[552]);
return default;
}, 1, "", true));
notes_2304 = Arr();
{
double j_2366 = 0;
j_2366 = 0D;
while (true) {
if (!((j_2366 < 4D))) break;
V e_2368 = default;
e_2368 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[57], _ln[57], ((V)(0D))), G_2290);
SetC(e_2368, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2309[553]);
PushC(notes_2304, ref _mc2310[266], Lit(ref _sh[58], _ln[58], e_2368, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2366++;
}
}
noteN_2305 = 0D;
noteT_2306 = 0D;
splT_2307 = 0D;
eo_2308 = Fn((V _arrowThis2376, int _argc2369, V x_2375, V _a2372, V _a2373, V _a2374, V[] _rest2370) => {
return ((V)((1D - ((1D - ToNum(x_2375)) * (1D - ToNum(x_2375))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2377, int _argc2378, V t_2384, V dt_2385, V hit_2386, V _a2383, V[] _rest2379) => {
MC[] _mc2392 = _mc;
IC[] _ic2390 = _ic;
double ts_2387 = 0;
double tn_2388 = 0;
double fs_2389 = 0;
if (_self2377.IsNullish) _self2377 = GlobalV;
ts_2387 = ((ToNum(t_2384) - ToNum(T0p_1812)) / 1000D);
tn_2388 = ((ToNum(t_2384) - ToNum(noticeAt_1813)) / 1000D);
if (SEqS(GetC(ball_2299, "st", ref _ic2390[554]), "held")) {
Tup h_2391 = default;
h_2391 = CallT(hand_2298, V.Undef, GetC(ball_2299, "by", ref _ic2390[555]));
SetC(ball_2299, "x", h_2391.Get(0), ref _ic2390[556]);
SetC(ball_2299, "y", Add(h_2391.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2387 * 8D)))))), ref _ic2390[557]);
if ((((ts_2387 >= (0.2 + (tossN_2300 * 0.95))) && Lt(t_2384, noticeAt_1813)) && !(Truthy(hit_2386)))) {
SetC(ball_2299, "st", ((V)("fly")), ref _ic2390[558]);
SetC(ball_2299, "t0", t_2384, ref _ic2390[559]);
SetC(ball_2299, "from", GetC(ball_2299, "by", ref _ic2390[560]), ref _ic2390[561]);
SetC(ball_2299, "to", (SEq(GetC(ball_2299, "by", ref _ic2390[562]), fl_2293) ? fr2_2294 : fl_2293), ref _ic2390[563]);
tossN_2300++;
InvokeC(SFX_21, "tap", ref _mc2392[267]);
}
if (Truthy((hit_2386 is var _t2393 && Truthy(_t2393) ? _t2393 : ((GtN(LV_2289, 0D) && (tn_2388 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2299, "st", ((V)("fall")), ref _ic2390[564]);
SetC(ball_2299, "vx", ((V)(((-ToNum(GetC(GetC(ball_2299, "by", ref _ic2390[565]), "side", ref _ic2390[566]))) * 70D))), ref _ic2390[567]);
SetC(ball_2299, "vy", ((V)((-120D))), ref _ic2390[568]);
SetC(ball_2299, "gy", Add(GetC(GetC(ball_2299, "by", ref _ic2390[569]), "y", ref _ic2390[570]), ((V)(6D))), ref _ic2390[571]);
}
} else {
if (SEqS(GetC(ball_2299, "st", ref _ic2390[572]), "fly")) {
double a_2394 = 0;
Tup A_2395 = default;
Tup B_2396 = default;
a_2394 = ((ToNum(t_2384) - ToNum(GetC(ball_2299, "t0", ref _ic2390[573]))) / 800D);
A_2395 = CallT(hand_2298, V.Undef, GetC(ball_2299, "from", ref _ic2390[574]));
B_2396 = CallT(hand_2298, V.Undef, GetC(ball_2299, "to", ref _ic2390[575]));
if ((a_2394 < 1D)) {
SetC(ball_2299, "x", Call(lerp_19, V.Undef, A_2395.Get(0), B_2396.Get(0), ((V)(a_2394))), ref _ic2390[576]);
SetC(ball_2299, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2395.Get(1), B_2396.Get(1), ((V)(a_2394)))) - ((500D * a_2394) * (1D - a_2394))))), ref _ic2390[577]);
} else {
if ((Lt(t_2384, Add(noticeAt_1813, ((V)(150D)))) || SEqN(LV_2289, 0D))) {
SetC(ball_2299, "st", ((V)("held")), ref _ic2390[578]);
SetC(ball_2299, "by", GetC(ball_2299, "to", ref _ic2390[579]), ref _ic2390[580]);
InvokeC(SFX_21, "tap", ref _mc2392[268]);
} else {
SetC(ball_2299, "st", ((V)("fall")), ref _ic2390[581]);
SetC(ball_2299, "x", B_2396.Get(0), ref _ic2390[582]);
SetC(ball_2299, "y", B_2396.Get(1), ref _ic2390[583]);
SetC(ball_2299, "vx", ((V)((((ToNum(B_2396.Get(0)) - ToNum(A_2395.Get(0))) / 0.8) * 0.45))), ref _ic2390[584]);
SetC(ball_2299, "vy", ((V)(620D)), ref _ic2390[585]);
SetC(ball_2299, "gy", Add(GetC(GetC(ball_2299, "to", ref _ic2390[586]), "y", ref _ic2390[587]), ((V)(6D))), ref _ic2390[588]);
}
}
} else {
if (SEqS(GetC(ball_2299, "st", ref _ic2390[589]), "fall")) {
OpSetC(ball_2299, "vy", 0, ((V)((900D * ToNum(dt_2385)))), ref _ic2390[590]);
OpSetC(ball_2299, "x", 0, ((V)((ToNum(GetC(ball_2299, "vx", ref _ic2390[591])) * ToNum(dt_2385)))), ref _ic2390[592]);
OpSetC(ball_2299, "y", 0, ((V)((ToNum(GetC(ball_2299, "vy", ref _ic2390[593])) * ToNum(dt_2385)))), ref _ic2390[594]);
if (Gt(GetC(ball_2299, "y", ref _ic2390[595]), GetC(ball_2299, "gy", ref _ic2390[596]))) {
SetC(ball_2299, "y", GetC(ball_2299, "gy", ref _ic2390[597]), ref _ic2390[598]);
if (GtN(GetC(ball_2299, "vy", ref _ic2390[599]), 140D)) {
OpSetC(ball_2299, "vy", 2, ((V)((-0.42))), ref _ic2390[600]);
OpSetC(ball_2299, "vx", 2, ((V)(0.7)), ref _ic2390[601]);
InvokeC(SFX_21, "tap", ref _mc2392[269]);
} else {
SetC(ball_2299, "vy", ((V)(0D)), ref _ic2390[602]);
OpSetC(ball_2299, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2385)) * 3D)))), ref _ic2390[603]);
}
}
}
}
}
InvokeC(bEl_2296, "setAttribute", ref _mc2392[270], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2299, "x", ref _ic2390[604]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2299, "y", ref _ic2390[605]))).S(")").End())));
InvokeC(bR_2297, "setAttribute", ref _mc2392[271], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2299, "st", ref _ic2390[607]), "held") ? 0D : ((ts_2387 * 400D) + (ToNum(GetC(ball_2299, "x", ref _ic2390[606])) * 0.8))))))).S(")").End())));
noteT_2306 = (noteT_2306 - ToNum(dt_2385));
if (((!(Truthy(hit_2386)) && ((tn_2388 < 0D) || SEqN(LV_2289, 0D))) && (noteT_2306 <= 0D))) {
V f_2397 = default;
V n_2398 = default;
noteT_2306 = 0.42;
f_2397 = GetIdx(friends_823, (noteN_2305 % ToNum(GetLen(friends_823))));
n_2398 = GetIdx(notes_2304, (noteN_2305 % 4D));
noteN_2305++;
Object_assign(n_2398, Lit(ref _sh[59], _ln[59], ((V)(ts_2387)), Add(Add(GetC(f_2397, "x", ref _ic2390[608]), (GetC(f_2397, "rdx", ref _ic2390[609]) is var _t2399 && Truthy(_t2399) ? _t2399 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2390[610]), "random", ref _mc2392[272])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2397, "y", ref _ic2390[611])) - (Truthy(GetC(f_2397, "in", ref _ic2390[612])) ? 100D : 140D))))));
}
InvokeC(notes_2304, "forEach", ref _mc2392[276], Fn((V _arrowThis2407, int _argc2400, V n_2406, V _a2403, V _a2404, V _a2405, V[] _rest2401) => {
MC[] _mc2411 = _mc;
IC[] _ic2409 = _ic;
double a_2408 = 0;
a_2408 = ((ts_2387 - ToNum(GetC(n_2406, "t0", ref _ic2409[613]))) / 1D);
if (Truthy(((((a_2408 < 0D) || (a_2408 > 1D)) ? V.True : V.False) is var _t2410 && Truthy(_t2410) ? _t2410 : hit_2386))) {
InvokeC(GetC(n_2406, "e", ref _ic2409[614]), "setAttribute", ref _mc2411[273], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2406, "e", ref _ic2409[615]), "setAttribute", ref _mc2411[274], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2408 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2406, "e", ref _ic2409[618]), "setAttribute", ref _mc2411[275], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2406, "x", ref _ic2409[616]), ((V)((8D * FdLibm.Sin((a_2408 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2406, "y", ref _ic2409[617])) - (40D * a_2408)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2307 = (splT_2307 - ToNum(dt_2385));
if ((!(Truthy(hit_2386)) && (splT_2307 <= 0D))) {
splT_2307 = (((tn_2388 > 0D) && SEqN(LV_2289, 2D)) ? 0.12 : 0.28);
Invoke(ctx_735, "burst", Add(GetC(GetIdx(pins_2295, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2390[619]), "random", ref _mc2392[277])) * ToNum(GetLen(pins_2295))))), "x", ref _ic2390[620]), ((V)((LtN(InvokeC(GV("Math", ref _ic2390[621]), "random", ref _mc2392[278]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1786 - 2D))), ((V)("drop")), ((V)((((tn_2388 > 0D) && SEqN(LV_2289, 2D)) ? 3D : 2D))), Lit(ref _sh[60], _ln[60], ((V)((((tn_2388 > 0D) && SEqN(LV_2289, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2301)) && Ge(t_2384, noticeAt_1813))) {
double d_2412 = 0;
s1_2301 = 1D;
d_2412 = ((ToNum(hitAt_1815) - ToNum(noticeAt_1813)) / 1000D);
if (SEqN(LV_2289, 0D)) {
Call(beep_843, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2412)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_843, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2289, 1D)) {
Call(beep_843, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2412)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_843, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_843, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_843, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2412)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2392[279], Fn((V _arrowThis2420, int _argc2413, V j_2419, V _a2416, V _a2417, V _a2418, V[] _rest2414) => {
Call(beep_843, V.Undef, ((V)((520D + (ToNum(j_2419) * 60D)))), ((V)((1150D + (ToNum(j_2419) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2419) * 0.11)))));
Call(beep_843, V.Undef, ((V)((560D + (ToNum(j_2419) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2419) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2389 = (Truthy(hit_2386) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2384) - ToNum(noticeAt_1813)) / (ToNum(hitAt_1815) - ToNum(noticeAt_1813))))), ((V)(0D)), ((V)(1D)))), 1.6));
InvokeC(shad_2292, "setAttribute", ref _mc2392[280], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + (46D * fs_2389))))));
InvokeC(shad_2292, "setAttribute", ref _mc2392[281], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + (9D * fs_2389))))));
InvokeC(shad_2292, "setAttribute", ref _mc2392[282], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2389)))));
InvokeC(friends_823, "forEach", ref _mc2392[289], Fn((V _arrowThis2429, int _argc2421, V fr_2427, V i_2428, V _a2425, V _a2426, V[] _rest2422) => {
MC[] _mc2443 = _mc;
IC[] _ic2433 = _ic;
V show_2430 = default;
V x_2431 = default;
double top_2432 = 0;
show_2430 = (((!(Truthy(hit_2386)) && (tn_2388 > 0.08)) && GtN(LV_2289, 0D)) ? V.True : V.False);
x_2431 = Add(GetC(fr_2427, "x", ref _ic2433[622]), (GetC(fr_2427, "rdx", ref _ic2433[623]) is var _t2434 && Truthy(_t2434) ? _t2434 : ((V)(0D))));
top_2432 = (ToNum(GetC(fr_2427, "y", ref _ic2433[624])) - (Truthy(GetC(fr_2427, "in", ref _ic2433[625])) ? 112D : 150D));
if (Truthy(show_2430)) {
V a_2435 = default;
double sc_2436 = 0;
double jx_2437 = 0;
double P_2438 = 0;
double ph_2439 = 0;
double sx_2440 = 0;
double @out_2441 = 0;
a_2435 = Call(cl_18, V.Undef, ((V)(((tn_2388 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2436 = ((LtN(a_2435, 1D) ? (0.4 + (0.9 * H2442(ToNum(a_2435)))) : 1D) * (SEqN(LV_2289, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2387 * 30D))), i_2428))))) : 1D));
jx_2437 = (SEqN(LV_2289, 2D) ? (3D * FdLibm.Sin(((ts_2387 * 41D) + (ToNum(i_2428) * 2D)))) : 0D);
InvokeC(GetC(fr_2427, "mk", ref _ic2433[626]), "setAttribute", ref _mc2443[283], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2427, "mk", ref _ic2433[627]), "setAttribute", ref _mc2443[284], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2431, ((V)(jx_2437))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2432 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2387 * 6D))), i_2428)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2436)))).S(")").End())));
P_2438 = (SEqN(LV_2289, 2D) ? 0.42 : 0.9);
ph_2439 = (((ts_2387 + (ToNum(i_2428) * 0.31)) % P_2438) / P_2438);
sx_2440 = ((Truthy(GetC(fr_2427, "in", ref _ic2433[628])) ? 26D : 34D) * (NumTruthy((ToNum(i_2428) % 2D)) ? 1D : (-1D)));
@out_2441 = (SEqN(LV_2289, 2D) ? (26D * ph_2439) : (4D * ph_2439));
InvokeC(GetC(fr_2427, "sw", ref _ic2433[629]), "setAttribute", ref _mc2443[285], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2439 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2427, "sw", ref _ic2433[630]), "setAttribute", ref _mc2443[286], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2431, ((V)(sx_2440))), ((V)((Sign(sx_2440) * @out_2441)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2432 + 48D) + (SEqN(LV_2289, 2D) ? (((-10D) * FdLibm.Sin((ph_2439 * System.Math.PI))) + (18D * ph_2439)) : (16D * ph_2439))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2289, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2427, "mk", ref _ic2433[631]), "setAttribute", ref _mc2443[287], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2427, "sw", ref _ic2433[632]), "setAttribute", ref _mc2443[288], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2444, int _argc2445, V _a2447, V _a2448, V _a2449, V _a2450, V[] _rest2446) => {
MC[] _mc2462 = _mc;
if (_self2444.IsNullish) _self2444 = GlobalV;
committed_2302 = (true ? V.True : V.False);
InvokeC(friends_823, "forEach", ref _mc2462[291], Fn((V _arrowThis2458, int _argc2451, V fr_2457, V _a2454, V _a2455, V _a2456, V[] _rest2452) => {
MC[] _mc2461 = _mc;
IC[] _ic2459 = _ic;
if (!(Truthy(GetC(fr_2457, "in", ref _ic2459[633])))) {
OpSetC(fr_2457, "x", 0, (GetC(fr_2457, "rdx", ref _ic2459[634]) is var _t2460 && Truthy(_t2460) ? _t2460 : ((V)(0D))), ref _ic2459[635]);
}
SetC(fr_2457, "rdx", ((V)(0D)), ref _ic2459[636]);
InvokeC(GetC(fr_2457, "c", ref _ic2459[639]), "yaw", ref _mc2461[290], ((V)((Truthy(GetC(fr_2457, "in", ref _ic2459[638])) ? 0D : (LtN(GetC(fr_2457, "side", ref _ic2459[637]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2463, int _argc2464, V fr_2470, V i_2471, V t_2472, V dt_2473, V[] _rest2465) => {
MC[] _mc2502 = _mc;
IC[] _ic2493 = _ic;
V w_2474 = default;
double ts_2475 = 0;
double ph_2476 = 0;
V sd_2477 = default;
double tn_2478 = 0;
V nw_2479 = default;
V falling_2480 = default;
V meYn_2481 = default;
V lookX_2482 = default;
V lookY_2483 = default;
Tup bl_2484 = default;
V holds_2485 = default;
V catching_2486 = default;
V Ep_2487 = default;
V Er_2488 = default;
double dx_2489 = 0;
double dy_2490 = 0;
double rot_2491 = 0;
V E_2492 = default;
if (_self2463.IsNullish) _self2463 = GlobalV;
w_2474 = (LtN(k_1776, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2472) - (ToNum(hitAt_1815) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2472) - ToNum(hitAt_1815)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2474, 1D)) {
return V.Null;
}
ts_2475 = ((ToNum(t_2472) - ToNum(T0p_1812)) / 1000D);
ph_2476 = (ToNum(i_2471) * 1.7);
sd_2477 = GetC(fr_2470, "side", ref _ic2493[640]);
tn_2478 = ((ToNum(t_2472) - ToNum(noticeAt_1813)) / 1000D);
nw_2479 = Call(cl_18, V.Undef, ((V)((tn_2478 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2480 = (Ge(t_2472, fallAt_1814) ? V.True : V.False);
meYn_2481 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1786 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2472) - ToNum(fallAt_1814)) / (ToNum(hitAt_1815) - ToNum(fallAt_1814))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2482 = Call(cl_18, V.Undef, ((V)(((LX_1787 - ToNum(GetC(fr_2470, "x", ref _ic2493[641]))) / 260D))), ((V)((-1D))), ((V)(1D)));
lookY_2483 = (Truthy(falling_2480) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2481) - (ToNum(GetC(fr_2470, "y", ref _ic2493[642])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
bl_2484 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2299, "x", ref _ic2493[643])) - ToNum(GetC(fr_2470, "x", ref _ic2493[644]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2299, "y", ref _ic2493[645])) - (ToNum(GetC(fr_2470, "y", ref _ic2493[646])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2485 = ((SEqS(GetC(ball_2299, "st", ref _ic2493[647]), "held") && SEq(GetC(ball_2299, "by", ref _ic2493[648]), fr_2470)) ? V.True : V.False);
catching_2486 = (((SEqS(GetC(ball_2299, "st", ref _ic2493[649]), "fly") && SEq(GetC(ball_2299, "to", ref _ic2493[650]), fr_2470)) && ((ToNum(t_2472) - ToNum(GetC(ball_2299, "t0", ref _ic2493[651]))) > 480D)) ? V.True : V.False);
Ep_2487 = V.Undef;
Er_2488 = V.Undef;
dx_2489 = 0D;
dy_2490 = 0D;
rot_2491 = 0D;
if (Truthy(GetC(fr_2470, "in", ref _ic2493[652]))) {
Ep_2487 = Lit(ref _sh[61], _ln[61], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2475 * 9D) + ph_2476)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2475 * 9D) + ph_2476)))))), ((V)((5D * FdLibm.Sin(((ts_2475 * 5D) + ph_2476))))), ((V)((0.05 * FdLibm.Sin((ts_2475 * 9D))))), bl_2484.Get(0), bl_2484.Get(1));
} else {
V up_2494 = default;
double hp_2495 = 0;
up_2494 = (holds_2485 is var _t2496 && Truthy(_t2496) ? _t2496 : catching_2486);
hp_2495 = System.Math.Abs(FdLibm.Sin(((ts_2475 * 6D) + ph_2476)));
Ep_2487 = Lit(ref _sh[62], _ln[62], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2495))), ((V)(((-0.04) * hp_2495))), ((V)((Truthy(up_2494) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2475 * 5D) + ph_2476))))))), ((V)((Truthy(up_2494) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2475 * 5D) + ph_2476))))))), bl_2484.Get(0), bl_2484.Get(1));
}
if (SEqN(LV_2289, 0D)) {
Er_2488 = Lit(ref _sh[63], _ln[63], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2482, lookY_2483, ((V)((Truthy(GetC(fr_2470, "in", ref _ic2493[653])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2470, "in", ref _ic2493[654])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2475 * 7D) + ph_2476))))))), ((V)((Truthy(holds_2485) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2475 * 13D) + ph_2476))))))), ((V)((Truthy(holds_2485) ? 172D : (Truthy(GetC(fr_2470, "in", ref _ic2493[655])) ? (165D - (22D * FdLibm.Sin(((ts_2475 * 13D) + ph_2476)))) : 118D)))));
} else {
if (SEqN(LV_2289, 1D)) {
double tr_2497 = 0;
tr_2497 = FdLibm.Sin(((ts_2475 * 46D) + ph_2476));
Er_2488 = Lit(ref _sh[64], _ln[64], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2482, lookY_2483, ((V)((Truthy(GetC(fr_2470, "in", ref _ic2493[656])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2497))), ((V)(((Truthy(GetC(fr_2470, "in", ref _ic2493[657])) ? 0D : (7D * ToNum(sd_2477))) + (1.5 * tr_2497)))));
if (!(Truthy(GetC(fr_2470, "in", ref _ic2493[658])))) {
dx_2489 = ((ToNum(sd_2477) * 20D) * H2442(ToNum(Call(cl_18, V.Undef, ((V)((tn_2478 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2490 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2478 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2498 = 0;
double jp_2499 = 0;
V go_2500 = default;
fa_2498 = FdLibm.Sin(((ts_2475 * 24D) + ph_2476));
jp_2499 = System.Math.Abs(FdLibm.Sin(((ts_2475 * 10.5) + ph_2476)));
go_2500 = Call(cl_18, V.Undef, ((V)((tn_2478 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2488 = Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2482, ((V)((0.3 * FdLibm.Sin(((ts_2475 * 7D) + ph_2476)))))), lookY_2483, ((V)((Truthy(GetC(fr_2470, "in", ref _ic2493[659])) ? 1D : 0D))), ((V)((165D + (50D * fa_2498)))), ((V)((165D - (50D * fa_2498)))), ((V)(((Truthy(GetC(fr_2470, "in", ref _ic2493[660])) ? 14D : 24D) * jp_2499))), ((V)(((jp_2499 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2499))))), ((V)((9D * FdLibm.Sin(((ts_2475 * 17D) + ph_2476))))), ((V)((16D * fa_2498))), ((V)(((-16D) * fa_2498))));
rot_2491 = ((6D * FdLibm.Sin(((ts_2475 * 12D) + ph_2476))) * ToNum(go_2500));
if (!(Truthy(GetC(fr_2470, "in", ref _ic2493[661])))) {
double yt_2501 = 0;
dx_2489 = (ToNum(sd_2477) * ((26D * H2442(ToNum(go_2500))) + ((22D * FdLibm.Sin(((ts_2475 * 6.5) + ph_2476))) * ToNum(go_2500))));
yt_2501 = (((tn_2478 > 0.1) && !(Truthy(committed_2302))) ? (((FdLibm.Cos(((ts_2475 * 6.5) + ph_2476)) * ToNum(sd_2477)) > 0D) ? 55D : (-55D)) : (LtN(sd_2477, 0D) ? 22D : (-22D)));
OpSetC(fr_2470, "yw", 0, ((V)(((yt_2501 - ToNum(GetC(fr_2470, "yw", ref _ic2493[662]))) * (1D - FdLibm.Exp(((-ToNum(dt_2473)) * 10D)))))), ref _ic2493[663]);
InvokeC(GetC(fr_2470, "c", ref _ic2493[665]), "yaw", ref _mc2502[292], GetC(fr_2470, "yw", ref _ic2493[664]));
}
}
}
E_2492 = ((tn_2478 < 0D) ? Ep_2487 : Call(Fn((V _arrowThis2509, int _argc2503, V _a2505, V _a2506, V _a2507, V _a2508, V[] _rest2504) => {
V M_2510 = default;
M_2510 = NewObj(0).V;
{
foreach (V _k2511 in ForInKeys(Ep_2487)) {
V kk_2512 = default;
kk_2512 = _k2511;
SetK(M_2510, kk_2512, ((V)((ToNum(GetK(Ep_2487, kk_2512)) * (1D - ToNum(nw_2479))))));
}
}
{
foreach (V _k2513 in ForInKeys(Er_2488)) {
V kk_2514 = default;
kk_2514 = _k2513;
SetK(M_2510, kk_2514, Add((GetK(M_2510, kk_2514) is var _t2515 && Truthy(_t2515) ? _t2515 : ((V)(0D))), ((V)((ToNum(GetK(Er_2488, kk_2514)) * ToNum(nw_2479))))));
}
}
return M_2510;
return default;
}, 0, "", true), V.Undef));
dx_2489 = (dx_2489 * ToNum(nw_2479));
dy_2490 = (dy_2490 * ToNum(nw_2479));
rot_2491 = (rot_2491 * ToNum(nw_2479));
if (!(Truthy(committed_2302))) {
SetC(fr_2470, "rdx", ((V)(dx_2489)), ref _ic2493[666]);
} else {
dx_2489 = 0D;
}
return Lit(ref _sh[66], _ln[66], E_2492, ((V)(dx_2489)), ((V)(dy_2490)), ((V)(rot_2491)), w_2474);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1904 = Fn((V _self2516, int _argc2517, V _a2519, V _a2520, V _a2521, V _a2522, V[] _rest2518) => {
MC[] _mc2624 = _mc;
IC[] _ic2623 = _ic;
V stg_2523 = default;
V hudEl_2524 = default;
V LS_2525 = default;
V FL_2526 = default;
V FS_2527 = default;
V LAUNCH_2528 = default;
V pinL_2529 = default;
V pinR_2530 = default;
Tup A_2531 = default;
V bubbles_2532 = default;
V bubble_2533 = default;
V fly_2534 = default;
V run_2535 = default;
if (_self2516.IsNullish) _self2516 = GlobalV;
bubble_2533 = Fn((V _self2536, int _argc2537, V x_2543, V y_2544, V txt_2545, V _a2542, V[] _rest2538) => {
MC[] _mc2550 = _mc;
IC[] _ic2549 = _ic;
V g_2546 = default;
double w_2547 = 0;
V b_2548 = default;
if (_self2536.IsNullish) _self2536 = GlobalV;
g_2546 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[67], _ln[67], ((V)(0D))), FS_2527);
w_2547 = (26D + (14D * ToNum(GetLen(txt_2545))));
SetC(g_2546, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2547) / 2D)).S("\" y=\"-46\" width=\"").N(w_2547).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2545).S("</text>").End())), ref _ic2549[667]);
b_2548 = Lit(ref _sh[68], _ln[68], g_2546, x_2543, y_2544, tNow_822);
PushC(bubbles_2532, ref _mc2550[293], b_2548);
Call(beep_843, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2532)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2532)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2548;
return default;
}, 3, "bubble", false);
fly_2534 = Fn((V _self2551, int _argc2552, V a_2558, V t_2559, V _a2556, V _a2557, V[] _rest2553) => {
MC[] _mc2570 = _mc;
IC[] _ic2569 = _ic;
double w_2560 = 0;
V c_2561 = default;
double EN_2562 = 0;
V kick_2563 = default;
V x_2564 = default;
V y_2565 = default;
V s_2566 = default;
double r_2567 = 0;
V E_2568 = default;
if (_self2551.IsNullish) _self2551 = GlobalV;
w_2560 = (((ToNum(t_2559) - ToNum(hitAt_1815)) / 1000D) - HSTOP_1824);
c_2561 = GetC(a_2558, "c", ref _ic2569[668]);
if ((w_2560 < U0_1861)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2558, "on", ref _ic2569[669])))) {
SetC(a_2558, "on", ((V)(1D)), ref _ic2569[670]);
InvokeC(FL_2526, "appendChild", ref _mc2570[294], GetC(c_2561, "host", ref _ic2569[671]));
InvokeC(c_2561, "hide", ref _mc2570[295], (false ? V.True : V.False));
InvokeC(c_2561, "yaw", ref _mc2570[296], ((V)(0D)));
InvokeC(c_2561, "depth", ref _mc2570[297], ((V)((LtN(GetC(a_2558, "sd", ref _ic2569[672]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1803, GetC(GetC(a_2558, "fr", ref _ic2569[673]), "ri", ref _ic2569[674])), "setAttribute", ref _mc2570[298], ((V)("opacity")), ((V)(0D)));
}
EN_2562 = (CD_1868 + 0.3);
kick_2563 = Lit(ref _sh[69], _ln[69], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2560 * 19D))), GetC(a_2558, "sd", ref _ic2569[675])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2560 * 19D))), GetC(a_2558, "sd", ref _ic2569[676])))))))));
x_2564 = V.Undef;
y_2565 = V.Undef;
s_2566 = V.Undef;
r_2567 = 0D;
E_2568 = V.Undef;
if ((w_2560 < F0_1862)) {
double p_2571 = 0;
double e_2572 = 0;
p_2571 = ((w_2560 - U0_1861) / (F0_1862 - U0_1861));
e_2572 = (1D - Pow((1D - p_2571), 1.6));
x_2564 = Add(GetC(a_2558, "x0", ref _ic2569[677]), ((V)(((ToNum(GetC(a_2558, "sd", ref _ic2569[678])) * 50D) * p_2571))));
y_2565 = Call(lerp_19, V.Undef, GetC(a_2558, "y0", ref _ic2569[679]), ((V)((-300D))), ((V)(e_2572)));
s_2566 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2571)));
r_2567 = ((ToNum(GetC(a_2558, "sd", ref _ic2569[680])) * 10D) * FdLibm.Sin((p_2571 * System.Math.PI)));
E_2568 = Object_assign(Lit(ref _sh[70], _ln[70], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2560 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2560 * 16D))))))), kick_2563);
} else {
if ((w_2560 < F1_1863)) {
double p_2573 = 0;
p_2573 = ((w_2560 - F0_1862) / (F1_1863 - F0_1862));
x_2564 = Call(lerp_19, V.Undef, Add(GetC(a_2558, "x0", ref _ic2569[681]), ((V)((ToNum(GetC(a_2558, "sd", ref _ic2569[682])) * 50D)))), Add(GetC(a_2558, "xE", ref _ic2569[683]), ((V)((ToNum(GetC(a_2558, "sd", ref _ic2569[684])) * 10D)))), ((V)(p_2573)));
y_2565 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_739, ((V)(20D))), ((V)(Pow(p_2573, 1.25))));
s_2566 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2573, 1.4))));
r_2567 = (((-ToNum(GetC(a_2558, "sd", ref _ic2569[685]))) * 6D) * p_2573);
E_2568 = Object_assign(Lit(ref _sh[71], _ln[71], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2563);
} else {
if ((w_2560 < CH_1867)) {
double d_2574 = 0;
double im_2575 = 0;
d_2574 = (w_2560 - F1_1863);
im_2575 = (FdLibm.Exp(((-d_2574) * 12D)) * FdLibm.Cos((d_2574 * 38D)));
x_2564 = Add(GetC(a_2558, "xE", ref _ic2569[686]), ((V)((ToNum(GetC(a_2558, "sd", ref _ic2569[687])) * 10D))));
y_2565 = Add(Add(H_739, ((V)(20D))), ((V)((10D * d_2574))));
s_2566 = ((V)((430D + (14D * im_2575))));
r_2567 = ((-ToNum(GetC(a_2558, "sd", ref _ic2569[688]))) * 6D);
E_2568 = Lit(ref _sh[72], _ln[72], ((V)(1D)), ((V)((0.26 + (0.12 * im_2575)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2560 < (CD_1868 + 0.1))) {
double p_2576 = 0;
p_2576 = ((w_2560 - CH_1867) / (CD_1868 - CH_1867));
x_2564 = Add(GetC(a_2558, "xE", ref _ic2569[689]), ((V)((ToNum(GetC(a_2558, "sd", ref _ic2569[690])) * 10D))));
y_2565 = Add(Add(H_739, ((V)(24D))), ((V)((ToNum(Add(H_739, ((V)(480D)))) * Pow(p_2576, 1.8)))));
s_2566 = ((V)(430D));
r_2567 = (ToNum(GetC(a_2558, "sd", ref _ic2569[691])) * ((-6D) + (14D * p_2576)));
E_2568 = Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)((0.24 - (0.1 * p_2576)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2576)))), ((V)((100D + (40D * p_2576)))));
} else {
if ((w_2560 < EN_2562)) {
InvokeC(c_2561, "hide", ref _mc2570[299], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2577 = 0;
V b_2578 = default;
V yE_2579 = default;
e_2577 = (w_2560 - EN_2562);
b_2578 = Call(cl_18, V.Undef, ((V)((e_2577 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2579 = Add(H_739, ((V)(46D)));
InvokeC(c_2561, "hide", ref _mc2570[300], (false ? V.True : V.False));
x_2564 = GetC(a_2558, "xE", ref _ic2569[692]);
s_2566 = ((V)(236D));
if (LtN(b_2578, 1D)) {
y_2565 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_739, ((V)(300D))), yE_2579, ((V)((1D - Pow((1D - ToNum(b_2578)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2578) * System.Math.PI))))));
E_2568 = Lit(ref _sh[74], _ln[74], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2578))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2580 = 0;
double hp_2581 = 0;
h_2580 = (e_2577 - 0.42);
hp_2581 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2580 * 7D))), GetC(a_2558, "sd", ref _ic2569[693])))));
y_2565 = ((V)((ToNum(yE_2579) - (16D * hp_2581))));
E_2568 = Lit(ref _sh[75], _ln[75], ((V)(Max(0D, (1D - (h_2580 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2581 < 0.2) ? 0.1 : ((-0.06) * hp_2581)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2580 * 12D))), GetC(a_2558, "sd", ref _ic2569[694])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2580 * 12D))), GetC(a_2558, "sd", ref _ic2569[695])))))))));
}
if ((!(Truthy(GetC(a_2558, "b", ref _ic2569[696]))) && Ge(((V)(e_2577)), GetC(a_2558, "sayAt", ref _ic2569[697])))) {
SetC(a_2558, "b", Call(bubble_2533, V.Undef, x_2564, ((V)(((ToNum(yE_2579) - (236D * 0.93)) - 8D))), GetC(a_2558, "say", ref _ic2569[698])), ref _ic2569[699]);
}
}
}
}
}
}
InvokeC(c_2561, "pose", ref _mc2570[301], E_2568);
InvokeC(c_2561, "rot", ref _mc2570[302], ((V)(r_2567)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2561, "set", ref _mc2570[303], x_2564, y_2565, s_2566);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
run_2535 = Fn((V _self2582, int _argc2583, V fr_2589, V t_2590, V _a2587, V _a2588, V[] _rest2584) => {
MC[] _mc2607 = _mc;
IC[] _ic2606 = _ic;
double w_2591 = 0;
V c_2592 = default;
V sd_2593 = default;
V i_2594 = default;
V OUT_2595 = default;
double R1_2596 = 0;
double R2_2597 = 0;
double B0_2598 = 0;
double B1_2599 = 0;
double Y0_2600 = 0;
V legs_2601 = default;
V x_2602 = default;
V y_2603 = default;
V E_2604 = default;
V yaw_2605 = default;
if (_self2582.IsNullish) _self2582 = GlobalV;
w_2591 = (((ToNum(t_2590) - ToNum(hitAt_1815)) / 1000D) - HSTOP_1824);
c_2592 = GetC(fr_2589, "c", ref _ic2606[700]);
sd_2593 = GetC(fr_2589, "side", ref _ic2606[701]);
i_2594 = InvokeC(friends_823, "indexOf", ref _mc2607[304], fr_2589);
if ((w_2591 < 0.06)) {
return (false ? V.True : V.False);
}
SetC(fr_2589, "wetOn", ((V)(0D)), ref _ic2606[702]);
if (!(Truthy(GetC(fr_2589, "yelp", ref _ic2606[703])))) {
SetC(fr_2589, "yelp", ((V)(1D)), ref _ic2606[704]);
Call(beep_843, V.Undef, ((V)((880D + (140D * ToNum(i_2594))))), ((V)(1320D)), ((V)(0.16)), ((V)(0.04)), ((V)("triangle")), ((V)((0.05 * ToNum(i_2594)))), ((V)("pop")));
}
OUT_2595 = (LtN(sd_2593, 0D) ? ((V)((-90D))) : Add(W_738, ((V)(90D))));
R1_2596 = 0.36;
R2_2597 = 1D;
B0_2598 = (CD_1868 + 0.15);
B1_2599 = (B0_2598 + 0.9);
Y0_2600 = (LtN(sd_2593, 0D) ? 22D : (-22D));
legs_2601 = Fn((V _arrowThis2616, int _argc2608, V q_2614, V f_2615, V _a2612, V _a2613, V[] _rest2609) => {
return Lit(ref _sh[76], _ln[76], ((V)((7D * FdLibm.Sin((ToNum(q_2614) * ToNum(f_2615)))))), ((V)(((-7D) * FdLibm.Sin((ToNum(q_2614) * ToNum(f_2615)))))));
}, 2, "", true);
x_2602 = GetC(fr_2589, "x", ref _ic2606[705]);
y_2603 = GetC(fr_2589, "y", ref _ic2606[706]);
E_2604 = V.Undef;
yaw_2605 = V.Undef;
if ((w_2591 < R1_2596)) {
double a_2617 = 0;
a_2617 = ((w_2591 - 0.06) / (R1_2596 - 0.06));
y_2603 = ((V)((ToNum(GetC(fr_2589, "y", ref _ic2606[707])) - (30D * FdLibm.Sin((a_2617 * System.Math.PI))))));
yaw_2605 = Call(lerp_19, V.Undef, ((V)(Y0_2600)), ((V)((ToNum(sd_2593) * 70D))), Call(cl_18, V.Undef, ((V)(((a_2617 * 2D) - 0.6))), ((V)(0D)), ((V)(1D))));
E_2604 = Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(175D)), ((V)(175D)), ((V)(((a_2617 < 0.2) ? 0.2 : (-0.15)))), ((V)((-0.6))), Call(cl_18, V.Undef, ((V)(((PX_1780 - ToNum(GetC(fr_2589, "x", ref _ic2606[708]))) / 260D))), ((V)((-1D))), ((V)(1D))));
} else {
if ((w_2591 < R2_2597)) {
double a_2618 = 0;
double q_2619 = 0;
a_2618 = ((w_2591 - R1_2596) / (R2_2597 - R1_2596));
q_2619 = (w_2591 - R1_2596);
x_2602 = Call(lerp_19, V.Undef, GetC(fr_2589, "x", ref _ic2606[709]), OUT_2595, ((V)(((a_2618 * a_2618) * (1.4 - (0.4 * a_2618))))));
y_2603 = ((V)((ToNum(GetC(fr_2589, "y", ref _ic2606[710])) - (9D * System.Math.Abs(FdLibm.Sin((q_2619 * 16D)))))));
yaw_2605 = ((V)((ToNum(sd_2593) * 70D)));
E_2604 = Object_assign(Lit(ref _sh[78], _ln[78], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((165D + (25D * FdLibm.Sin((q_2619 * 32D)))))), ((V)((165D - (25D * FdLibm.Sin((q_2619 * 32D)))))), ((V)((ToNum(sd_2593) * 12D))), ((V)(((-ToNum(sd_2593)) * 0.8))), ((V)((-0.2))), ((V)((-0.06)))), Call(legs_2601, V.Undef, ((V)(q_2619)), ((V)(32D))));
} else {
if ((w_2591 < B0_2598)) {
InvokeC(c_2592, "hide", ref _mc2607[305], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
if ((w_2591 < B1_2599)) {
double a_2620 = 0;
double q_2621 = 0;
InvokeC(c_2592, "hide", ref _mc2607[306], (false ? V.True : V.False));
a_2620 = ((w_2591 - B0_2598) / (B1_2599 - B0_2598));
q_2621 = (w_2591 - B0_2598);
x_2602 = Call(lerp_19, V.Undef, OUT_2595, GetC(fr_2589, "x", ref _ic2606[711]), ((V)((1D - Pow((1D - a_2620), 2D)))));
y_2603 = ((V)((ToNum(GetC(fr_2589, "y", ref _ic2606[712])) - (8D * System.Math.Abs(FdLibm.Sin((q_2621 * 14D)))))));
yaw_2605 = ((V)(((-ToNum(sd_2593)) * 60D)));
E_2604 = Object_assign(Lit(ref _sh[79], _ln[79], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(150D)), ((V)(150D)), ((V)(((-ToNum(sd_2593)) * 8D)))), Call(legs_2601, V.Undef, ((V)(q_2621)), ((V)(28D))));
} else {
double q_2622 = 0;
q_2622 = (w_2591 - B1_2599);
yaw_2605 = Call(lerp_19, V.Undef, ((V)(((-ToNum(sd_2593)) * 60D))), ((V)(Y0_2600)), Call(cl_18, V.Undef, ((V)((q_2622 / 0.25))), ((V)(0D)), ((V)(1D))));
E_2604 = NewObj(0).V;
Call(laugh_1899, V.Undef, fr_2589, ((V)(q_2622)), E_2604, i_2594);
if (!(Truthy(GetC(fr_2589, "said", ref _ic2606[713])))) {
SetC(fr_2589, "said", ((V)(1D)), ref _ic2606[714]);
Call(bubble_2533, V.Undef, GetC(fr_2589, "x", ref _ic2606[715]), ((V)((ToNum(GetC(fr_2589, "y", ref _ic2606[716])) - 150D))), ((V)((Truthy(i_2594) ? "Yay!" : "Again!"))));
}
}
}
}
}
InvokeC(c_2592, "yaw", ref _mc2607[307], yaw_2605);
InvokeC(c_2592, "pose", ref _mc2607[308], E_2604);
InvokeC(c_2592, "rot", ref _mc2607[309], ((V)(0D)), ((V)(50D)), ((V)(92D)));
InvokeC(c_2592, "set", ref _mc2607[310], x_2602, y_2603, GetC(fr_2589, "size", ref _ic2606[717]));
SetC(fr_2589, "dx", ((V)((ToNum(x_2602) - ToNum(GetC(fr_2589, "x", ref _ic2606[718]))))), ref _ic2606[719]);
return (true ? V.True : V.False);
return default;
}, 2, "run", false);
stg_2523 = GetC(GetC(ctx_735, "crl", ref _ic2623[720]), "parentNode", ref _ic2623[721]);
hudEl_2524 = InvokeC(stg_2523, "querySelector", ref _mc2624[311], ((V)(".yg-hud")));
LS_2525 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2526 = InvokeC(GV("document", ref _ic2623[722]), "createElement", ref _mc2624[312], ((V)("div")));
SetC(FL_2526, "className", ((V)("yg-layer yg-crl")), ref _ic2623[723]);
SetC(GetC(FL_2526, "style", ref _ic2623[724]), "cssText", LS_2525, ref _ic2623[725]);
InvokeC(stg_2523, "insertBefore", ref _mc2624[313], FL_2526, hudEl_2524);
FS_2527 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_738).S(" ").V(H_739).End())), ((V)("none")), LS_2525));
InvokeC(stg_2523, "insertBefore", ref _mc2624[314], FS_2527, hudEl_2524);
LAUNCH_2528 = ((vr_1808 >= 100D) ? V.True : V.False);
pinL_2529 = InvokeC(friends_823, "find", ref _mc2624[315], Fn((V _arrowThis2632, int _argc2625, V f_2631, V _a2628, V _a2629, V _a2630, V[] _rest2626) => {
IC[] _ic2633 = _ic;
return (GetC(f_2631, "in", ref _ic2633[726]) is var _t2634 && !Truthy(_t2634) ? _t2634 : (LtN(GetC(f_2631, "side", ref _ic2633[727]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2530 = InvokeC(friends_823, "find", ref _mc2624[316], Fn((V _arrowThis2642, int _argc2635, V f_2641, V _a2638, V _a2639, V _a2640, V[] _rest2636) => {
IC[] _ic2643 = _ic;
return (GetC(f_2641, "in", ref _ic2643[728]) is var _t2644 && !Truthy(_t2644) ? _t2644 : (GtN(GetC(f_2641, "side", ref _ic2643[729]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2531 = new Tup(Lit(ref _sh[81], _ln[81], GetC(pinL_2529, "c", ref _ic2623[730]), pinL_2529, GetC(pinL_2529, "x", ref _ic2623[731]), GetC(pinL_2529, "y", ref _ic2623[732]), ((V)((ToNum(W_738) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[82], _ln[82], GetC(pinR_2530, "c", ref _ic2623[733]), pinR_2530, GetC(pinR_2530, "x", ref _ic2623[734]), GetC(pinR_2530, "y", ref _ic2623[735]), ((V)((ToNum(W_738) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2532 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2653, int _argc2645, V fr_2651, V t_2652, V _a2649, V _a2650, V[] _rest2646) => {
IC[] _ic2654 = _ic;
return (LAUNCH_2528 is var _t2655 && !Truthy(_t2655) ? _t2655 : (SEq(fr_2651, pinL_2529) ? Call(fly_2534, V.Undef, A_2531.Get(0), t_2652) : (SEq(fr_2651, pinR_2530) ? Call(fly_2534, V.Undef, A_2531.Get(1), t_2652) : (!(Truthy(GetC(fr_2651, "in", ref _ic2654[736]))) ? Call(run_2535, V.Undef, fr_2651, t_2652) : (false ? V.True : V.False)))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2656, int _argc2657, V _a2659, V _a2660, V _a2661, V _a2662, V[] _rest2658) => {
IC[] _ic2663 = _ic;
if (_self2656.IsNullish) _self2656 = GlobalV;
if (Truthy(LAUNCH_2528)) {
SetC(pinL_2529, "knock", ((V)(0D)), ref _ic2663[737]);
SetC(pinR_2530, "knock", ((V)(0D)), ref _ic2663[738]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2673, int _argc2664, V x_2670, V y_2671, V txt_2672, V _a2669, V[] _rest2665) => {
return Call(bubble_2533, V.Undef, x_2670, y_2671, txt_2672);
}, 3, "say", true)).Put("frame", Fn((V _self2674, int _argc2675, V t_2681, V dt_2682, V _a2679, V _a2680, V[] _rest2676) => {
MC[] _mc2698 = _mc;
IC[] _ic2683 = _ic;
if (_self2674.IsNullish) _self2674 = GlobalV;
SetC(GetC(FL_2526, "style", ref _ic2683[744]), "transform", SetC(GetC(FS_2527, "style", ref _ic2683[742]), "transform", GetC(GetC(GetC(ctx_735, "crl", ref _ic2683[739]), "style", ref _ic2683[740]), "transform", ref _ic2683[741]), ref _ic2683[743]), ref _ic2683[745]);
InvokeC(bubbles_2532, "forEach", ref _mc2698[319], Fn((V _arrowThis2692, int _argc2684, V b_2690, V j_2691, V _a2688, V _a2689, V[] _rest2685) => {
MC[] _mc2697 = _mc;
IC[] _ic2696 = _ic;
double a_2693 = 0;
V p_2694 = default;
double sc_2695 = 0;
a_2693 = ((ToNum(t_2681) - ToNum(GetC(b_2690, "t0", ref _ic2696[746]))) / 1000D);
p_2694 = Call(cl_18, V.Undef, ((V)((a_2693 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2695 = (LtN(p_2694, 1D) ? ((0.3 + (0.7 * ToNum(p_2694))) + (0.25 * FdLibm.Sin((ToNum(p_2694) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2690, "g", ref _ic2696[747]), "setAttribute", ref _mc2697[317], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2693 / 0.08))))));
InvokeC(GetC(b_2690, "g", ref _ic2696[750]), "setAttribute", ref _mc2697[318], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2690, "x", ref _ic2696[748]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2690, "y", ref _ic2696[749])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2693 * 4D))), j_2691))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2695)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1905 = Fn((V _self2699, int _argc2700, V t_2706, V _a2703, V _a2704, V _a2705, V[] _rest2701) => {
MC[] _mc2707 = _mc;
IC[] _ic2708 = _ic;
if (_self2699.IsNullish) _self2699 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2707[320]);
if (GtN(k_1776, 0.5)) {
Call(GV("setTimeout", ref _ic2708[753]), V.Undef, GetC(SFX_21, "splash", ref _ic2708[752]), ((V)(120D)));
}
if (GtN(k_1776, 0.85)) {
Call(GV("setTimeout", ref _ic2708[756]), V.Undef, GetC(SFX_21, "splash", ref _ic2708[755]), ((V)(260D)));
}
SetC(st_828, "shake", ((V)((3D + (26D * ToNum(k_1776))))), ref _ic2708[757]);
Invoke(ctx_735, "burst", ((V)(LX_1787)), ((V)((WY_1786 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1776)))))), Lit(ref _sh[83], _ln[83], ((V)((200D + (520D * ToNum(k_1776))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1776))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1776)))))));
Invoke(ctx_735, "burst", ((V)(LX_1787)), ((V)(WY_1786)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1776)))))), Lit(ref _sh[84], _ln[84], ((V)((100D + (150D * ToNum(k_1776))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_823, "forEach", ref _mc2707[323], Fn((V _arrowThis2717, int _argc2709, V fr_2715, V i_2716, V _a2713, V _a2714, V[] _rest2710) => {
IC[] _ic2722 = _ic;
double tx_2718 = 0;
double ty_2719 = 0;
V reach_2720 = default;
double T_2721 = 0;
tx_2718 = (ToNum(GetC(fr_2715, "x", ref _ic2722[758])) - LX_1787);
ty_2719 = ((ToNum(GetC(fr_2715, "y", ref _ic2722[759])) - 60D) - WY_1786);
reach_2720 = (Truthy(GetC(fr_2715, "in", ref _ic2722[760])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1776) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2721 = (0.42 + (System.Math.Abs(tx_2718) / 1400D));
if ((GtN(reach_2720, 0D) && (CV_1829 < 1D))) {
{
double j_2723 = 0;
double n_2724 = 0;
j_2723 = 0D;
n_2724 = Round((5D + (16D * ToNum(reach_2720))));
while (true) {
if (!((j_2723 < n_2724))) break;
double Tj_2726 = 0;
double ex_2727 = 0;
double ey_2728 = 0;
double vx_2729 = 0;
double vy_2730 = 0;
Tj_2726 = (T_2721 * (0.92 + (ToNum(Call(Rq_1835, V.Undef)) * 0.16)));
ex_2727 = (tx_2718 + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 50D));
ey_2728 = (ty_2719 + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 50D));
vx_2729 = (ex_2727 / Tj_2726);
vy_2730 = ((ey_2728 - (((0.5 * 900D) * Tj_2726) * Tj_2726)) / Tj_2726);
Call(spawn_1847, V.Undef, ((V)((LX_1787 + (Sign(tx_2718) * 14D)))), ((V)((WY_1786 - 8D))), ((V)(vx_2729)), ((V)(vy_2730)), ((V)((3D + (ToNum(Call(Rq_1835, V.Undef)) * (2D + (4D * ToNum(k_1776))))))), ((V)(((WY_1786 + ey_2728) + 4D))), ((V)(1D)));
j_2723++;
}
}
}
SetC(fr_2715, "hitAt", Add(Add(t_2706, ((V)((HSTOP_1824 * 1000D)))), ((V)((Truthy(GetC(fr_2715, "in", ref _ic2722[761])) ? 120D : ((CV_1829 >= 1D) ? ((CR1_1865 - 0.06) * 1000D) : (T_2721 * 1000D)))))), ref _ic2722[762]);
SetC(fr_2715, "knock", ((Truthy(GetC(fr_2715, "in", ref _ic2722[763])) ? GeN(k_1776, 0.5) : GeN(k_1776, 0.7)) ? V.True : V.False), ref _ic2722[764]);
SetC(fr_2715, "wetOn", (GetC(fr_2715, "in", ref _ic2722[765]) is var _t2731 && Truthy(_t2731) ? _t2731 : (GeN(k_1776, 0.3) ? V.True : V.False)), ref _ic2722[766]);
Call(GV("setTimeout", ref _ic2722[775]), V.Undef, Fn((V _arrowThis2749, int _argc2743, V _a2745, V _a2746, V _a2747, V _a2748, V[] _rest2744) => {
MC[] _mc2753 = _mc;
IC[] _ic2750 = _ic;
if (Truthy(((GetC(fr_2715, "wetOn", ref _ic2750[771]) is var _t2751 && !Truthy(_t2751) ? _t2751 : GetC(fr_2715, "knock", ref _ic2750[772])) is var _t2752 && !Truthy(_t2752) ? _t2752 : (!(Truthy(GetC(fr_2715, "in", ref _ic2750[773]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2753[322]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2715, "hitAt", ref _ic2722[774])) - ToNum(t_2706))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2708[776]), V.Undef, Fn((V _arrowThis2768, int _argc2762, V _a2764, V _a2765, V _a2766, V _a2767, V[] _rest2763) => {
MC[] _mc2769 = _mc;
Invoke(ctx_735, "toast", tr_1778.Get(1), ((V)((ToNum(W_738) / 2D))), ((V)(70D)), tr_1778.Get(2), (true ? V.True : V.False));
Invoke(ctx_735, "add", ((V)(pts_1779)), ((V)((ToNum(W_738) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1779).End())), tr_1778.Get(2));
if (GtN(k_1776, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2769[325]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1776 = SetC(st_828, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_828, "lipV", ref _ic2770[777])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2770[778]);
v_1777 = GetC(st_828, "lipV", ref _ic2770[779]);
tr_1778 = CallT(tierOf_63, V.Undef, v_1777);
pts_1779 = (Round(ToNum(v_1777)) * 10D);
PX_1780 = 390D;
PY_1781 = 244D;
RX_1782 = 186D;
RY_1783 = 44D;
TB_1784 = 19D;
IR_1785 = 24D;
WY_1786 = (PY_1781 + 9D);
LX_1787 = 370D;
ell_1788 = Fn((V _arrowThis2782, int _argc2771, V cx_2777, V cy_2778, V rx_2779, V ry_2780, V[] _rest2772) => {
V a_2781 = default;
a_2781 = (_argc2771 > 4 ? _rest2772[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2777)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2778)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2779)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2780)).S("\" ").V(a_2781).S("/>").End()));
}, 5, "", true);
b_1789 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1789.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_738, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2797[326], Fn((V _arrowThis2796, int _argc2783, V _a2785, V _a2786, V _a2787, V _a2788, V[] _rest2784) => {
V x_2791 = default;
V y_2793 = default;
V s_2795 = default;
{ V _t2789 = ListOf(_a2785);
{ V _t2790 = GetIdx(_t2789, 0D);
x_2791 = _t2790; }
{ V _t2792 = GetIdx(_t2789, 1D);
y_2793 = _t2792; }
{ V _t2794 = GetIdx(_t2789, 2D);
s_2795 = _t2794; }
}
b_1789.S("<g transform=\"translate(").V(x_2791).S(" ").V(y_2793).S(") scale(").V(s_2795).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2797[327], Fn((V _arrowThis2809, int _argc2798, V _a2800, V _a2801, V _a2802, V _a2803, V[] _rest2799) => {
V x_2806 = default;
V s_2808 = default;
{ V _t2804 = ListOf(_a2800);
{ V _t2805 = GetIdx(_t2804, 0D);
x_2806 = _t2805; }
{ V _t2807 = GetIdx(_t2804, 1D);
s_2808 = _t2807; }
}
b_1789.S("<g transform=\"translate(").V(x_2806).S(" 196) scale(").V(s_2808).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1789.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_738, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_738, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2810 = 0;
x_2810 = (-10D);
while (true) {
if (!(Lt(((V)(x_2810)), Add(W_738, ((V)(20D)))))) break;
b_1789.S("<path d=\"M").N(x_2810).S(" 210V164L").N((x_2810 + 7D)).S(" 156L").N((x_2810 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2810 = (x_2810 + 20D);
}
}
b_1789.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_738, ((V)(40D)))).S("\" height=\"").N((ToNum(H_739) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2812 = 0;
i_2812 = 0D;
while (true) {
if (!((i_2812 < 9D))) break;
b_1789.S("<path d=\"M").N(((i_2812 * 100D) - 60D)).S(" ").V(Add(H_739, ((V)(10D)))).S("L").N(((i_2812 * 100D) + 10D)).S(" 206H").N(((i_2812 * 100D) + 50D)).S("L").N(((i_2812 * 100D) - 10D)).S(" ").V(Add(H_739, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2812++;
}
}
R_1790 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2814 = 0;
i_2814 = 0D;
while (true) {
if (!((i_2814 < 70D))) break;
double x_2816 = 0;
double y_2817 = 0;
double q_2818 = 0;
x_2816 = (ToNum(Call(R_1790, V.Undef)) * ToNum(W_738));
y_2817 = (212D + (ToNum(Call(R_1790, V.Undef)) * (ToNum(H_739) - 212D)));
q_2818 = (0.7 + ((y_2817 - 206D) / 150D));
b_1789.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2816 - (3D * q_2818)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2817)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2818))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2818))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2818))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2818))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2818))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2818))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2818))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2818))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2814++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2797[328], Fn((V _arrowThis2831, int _argc2819, V _a2821, V i_2825, V _a2823, V _a2824, V[] _rest2820) => {
V x_2828 = default;
V y_2830 = default;
{ V _t2826 = ListOf(_a2821);
{ V _t2827 = GetIdx(_t2826, 0D);
x_2828 = _t2827; }
{ V _t2829 = GetIdx(_t2826, 1D);
y_2830 = _t2829; }
}
{
double j_2832 = 0;
j_2832 = 0D;
while (true) {
if (!((j_2832 < 6D))) break;
double fx_2834 = 0;
double fy_2835 = 0;
fx_2834 = (ToNum(Add(x_2828, ((V)((j_2832 * 9D))))) - 22D);
fy_2835 = ((ToNum(y_2830) - 6D) - ((j_2832 % 2D) * 5D));
b_1789.S("<path d=\"M").N(fx_2834).S(" ").V(Add(y_2830, ((V)(2D)))).S("V").N(fy_2835).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2834).S("\" cy=\"").N(fy_2835).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2825, ((V)(j_2832)))) % 5D))).S("\"/>");
j_2832++;
}
}
return default;
}, 2, "", true));
b_1789.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1789.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1789.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1789.S("<g id=\"ygpFlood\"></g>");
b_1789.V(Call(ell_1788, V.Undef, ((V)((PX_1780 + 6D))), ((V)(((PY_1781 + (3D * TB_1784)) + 6D))), ((V)((RX_1782 + 18D))), ((V)((RY_1783 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1789.S("<path d=\"M").N((PX_1780 - RX_1782)).S(" ").N(PY_1781).S("A").N(RX_1782).S(" ").N(RY_1783).S(" 0 1 1 ").N((PX_1780 + RX_1782)).S(" ").N(PY_1781).S("A").N(RX_1782).S(" ").N(RY_1783).S(" 0 1 1 ").N((PX_1780 - RX_1782)).S(" ").N(PY_1781).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1788, V.Undef, ((V)(PX_1780)), ((V)((PY_1781 - 3D))), ((V)((RX_1782 - 9D))), ((V)((RY_1783 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1789.V(Call(ell_1788, V.Undef, ((V)(PX_1780)), ((V)((PY_1781 + 2D))), ((V)((RX_1782 - IR_1785))), ((V)((RY_1783 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1791 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1791, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1788, V.Undef, ((V)(PX_1780)), ((V)(WY_1786)), ((V)(((RX_1782 - IR_1785) - 3D))), ((V)((RY_1783 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2797[329], Fn((V _arrowThis2848, int _argc2836, V _a2838, V i_2842, V _a2840, V _a2841, V[] _rest2837) => {
V x_2845 = default;
V y_2847 = default;
{ V _t2843 = ListOf(_a2838);
{ V _t2844 = GetIdx(_t2843, 0D);
x_2845 = _t2844; }
{ V _t2846 = GetIdx(_t2843, 1D);
y_2847 = _t2846; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1780)), x_2845)) - 16D)).S(" ").V(Add(((V)(WY_1786)), y_2847)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2842) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2797[330], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1780 + 60D)).S(" ").N((WY_1786 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1780 - 90D)).S(" ").N((WY_1786 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2770[780]);
duck_1792 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1793 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1794 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[85], _ln[85], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1780 - 112D)).S(" ").N((WY_1786 + 2D)).S(")").End()))));
ballG_1795 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1780 + 122D)).S(" ").N((WY_1786 + 2D)).S(")").End()))));
SetC(duckG_1794, "innerHTML", duck_1792, ref _ic2770[781]);
SetC(ballG_1795, "innerHTML", ballS_1793, ref _ic2770[782]);
SetC(scB_755, "innerHTML", ((V)(b_1789.Str)), ref _ic2770[783]);
waterW_1796 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)("url(#ygpOp)"))));
{
V oc_2849 = default;
oc_2849 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[88], _ln[88], ((V)("ygpOp"))), scB_755);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], ((V)(PX_1780)), ((V)((PY_1781 + 2D))), ((V)((RX_1782 - IR_1785))), ((V)((RY_1783 - 7D)))), oc_2849);
InvokeC(scB_755, "appendChild", ref _mc2797[331], waterW_1796);
InvokeC(waterW_1796, "appendChild", ref _mc2797[332], water_1791);
}
flood_1797 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(PX_1780)), ((V)(((PY_1781 + (3D * TB_1784)) + 16D))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_755, "querySelector", ref _mc2797[333], ((V)("#ygpFlood"))));
YW_1798 = (WY_1786 + 2D);
splG_1799 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
wc_1800 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[91], _ln[91], ((V)("ygpWc"))), scF_763);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], ((V)((-20D))), ((V)(YW_1798)), Add(W_738, ((V)(40D))), H_739), wc_1800);
waterF_1801 = InvokeC(water_1791, "cloneNode", ref _mc2797[334], (true ? V.True : V.False));
InvokeC(waterF_1801, "setAttribute", ref _mc2797[335], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_763, "appendChild", ref _mc2797[336], waterF_1801);
ringG_1802 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
rings_1803 = InvokeC(Arr(((V)(LX_1787)), ((V)(506D)), ((V)(274D))), "map", ref _mc2797[337], Fn((V _arrowThis2857, int _argc2850, V x_2856, V _a2853, V _a2854, V _a2855, V[] _rest2851) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[93], _ln[93], x_2856, ((V)((YW_1798 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1802);
}, 1, "", true));
InvokeC(scF_763, "appendChild", ref _mc2797[338], duckG_1794);
InvokeC(scF_763, "appendChild", ref _mc2797[339], ballG_1795);
front_1804 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
spillG_1805 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
f_1806 = new JsStrBuf("");
f_1806.S("<path d=\"M").N((PX_1780 - RX_1782)).S(" ").N(PY_1781).S("A").N(RX_1782).S(" ").N(RY_1783).S(" 0 0 0 ").N((PX_1780 + RX_1782)).S(" ").N(PY_1781).S("L").N(((PX_1780 + RX_1782) - IR_1785)).S(" ").N((PY_1781 + 2D)).S("A").N((RX_1782 - IR_1785)).S(" ").N((RY_1783 - 7D)).S(" 0 0 1 ").N(((PX_1780 - RX_1782) + IR_1785)).S(" ").N((PY_1781 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1806.S("<path d=\"M").N(((PX_1780 - RX_1782) + 8D)).S(" ").N((PY_1781 + 6D)).S("A").N((RX_1782 - 8D)).S(" ").N((RY_1783 - 2D)).S(" 0 0 0 ").N(((PX_1780 + RX_1782) - 8D)).S(" ").N((PY_1781 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2797[340], Fn((V _arrowThis2869, int _argc2858, V _a2860, V _a2861, V _a2862, V _a2863, V[] _rest2859) => {
double yt_2870 = 0;
double yb_2871 = 0;
V c_2866 = default;
V j_2868 = default;
{ V _t2864 = ListOf(_a2860);
{ V _t2865 = GetIdx(_t2864, 0D);
c_2866 = _t2865; }
{ V _t2867 = GetIdx(_t2864, 1D);
j_2868 = _t2867; }
}
yt_2870 = ((PY_1781 + 4D) + (ToNum(j_2868) * TB_1784));
yb_2871 = (yt_2870 + TB_1784);
f_1806.S("<path d=\"M").N((PX_1780 - RX_1782)).S(" ").N(yt_2870).S("A").N(RX_1782).S(" ").N(RY_1783).S(" 0 0 0 ").N((PX_1780 + RX_1782)).S(" ").N(yt_2870).S("L").N((PX_1780 + RX_1782)).S(" ").N(yb_2871).S("A").N(RX_1782).S(" ").N(RY_1783).S(" 0 0 1 ").N((PX_1780 - RX_1782)).S(" ").N(yb_2871).S("Z\" fill=\"").V(c_2866).S("\" stroke=\"").S((SEqN(j_2868, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1780 - RX_1782)).S("\" cy=\"").N((yt_2870 + (TB_1784 / 2D))).S("\" r=\"").N((TB_1784 / 2D)).S("\" fill=\"").V(c_2866).S("\"/><circle cx=\"").N((PX_1780 + RX_1782)).S("\" cy=\"").N((yt_2870 + (TB_1784 / 2D))).S("\" r=\"").N((TB_1784 / 2D)).S("\" fill=\"").V(c_2866).S("\"/>").S("<path d=\"M").N(((PX_1780 - RX_1782) + 12D)).S(" ").N((yt_2870 + 5D)).S("A").N((RX_1782 - 12D)).S(" ").N(RY_1783).S(" 0 0 0 ").N(((PX_1780 + RX_1782) - 12D)).S(" ").N((yt_2870 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2868, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2797[341], Fn((V _arrowThis2880, int _argc2872, V u_2878, V i_2879, V _a2876, V _a2877, V[] _rest2873) => {
double x_2881 = 0;
double y_2882 = 0;
double sc_2883 = 0;
x_2881 = (PX_1780 + ((ToNum(u_2878) * RX_1782) * 0.92));
y_2882 = (((PY_1781 + 4D) + (TB_1784 * 1.5)) + ((RY_1783 * System.Math.Sqrt((1D - ((ToNum(u_2878) * ToNum(u_2878)) * 0.85)))) * 0.98));
sc_2883 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2878) * ToNum(u_2878)) * 0.7))));
f_1806.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2881)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2882)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2883)))).S(")\">").S((NumTruthy((ToNum(i_2879) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1806.S("<circle cx=\"").N((PX_1780 + (RX_1782 * 0.7))).S("\" cy=\"").N((((PY_1781 + 4D) + (TB_1784 * 0.5)) + (RY_1783 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1804, "innerHTML", ((V)(f_1806.Str)), ref _ic2770[784]);
spots_1807 = Arr(Lit(ref _sh[94], _ln[94], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[95], _ln[95], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[96], _ln[96], ((V)(506D)), ((V)((WY_1786 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[97], _ln[97], ((V)(274D)), ((V)((WY_1786 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_823, "forEach", ref _mc2797[342], Fn((V _arrowThis2892, int _argc2884, V fr_2890, V i_2891, V _a2888, V _a2889, V[] _rest2885) => {
return Object_assign(fr_2890, GetK(spots_1807, i_2891), Lit(ref _sh[98], _ln[98], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_823, "forEach", ref _mc2797[348], Fn((V _arrowThis2900, int _argc2893, V fr_2899, V _a2896, V _a2897, V _a2898, V[] _rest2894) => {
MC[] _mc2902 = _mc;
IC[] _ic2901 = _ic;
InvokeC(GetC(fr_2899, "c", ref _ic2901[785]), "hide", ref _mc2902[343], (false ? V.True : V.False));
InvokeC(GetC(fr_2899, "c", ref _ic2901[788]), "yaw", ref _mc2902[344], ((V)((Truthy(GetC(fr_2899, "in", ref _ic2901[787])) ? 0D : (LtN(GetC(fr_2899, "side", ref _ic2901[786]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2899, "c", ref _ic2901[792]), "set", ref _mc2902[345], GetC(fr_2899, "x", ref _ic2901[789]), GetC(fr_2899, "y", ref _ic2901[790]), GetC(fr_2899, "size", ref _ic2901[791]));
InvokeC(GetC(fr_2899, "c", ref _ic2901[793]), "depth", ref _mc2902[346], ((V)(0D)));
InvokeC(GetC(fr_2899, "c", ref _ic2901[794]), "play", ref _mc2902[347], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_816, "yaw", ref _mc2797[349], ((V)(0D)));
InvokeC(me_816, "rot", ref _mc2797[350], ((V)(0D)));
InvokeC(me_816, "depth", ref _mc2797[351], ((V)(0D)));
InvokeC(me_816, "hide", ref _mc2797[352], (false ? V.True : V.False));
InvokeC(me_816, "play", ref _mc2797[353], ((V)("idle")));
InvokeC(GetI(rings_1803, 1), "setAttribute", ref _mc2797[354], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1803, 2), "setAttribute", ref _mc2797[355], ((V)("opacity")), ((V)(0.85)));
vr_1808 = Round(ToNum(v_1777));
LV_1809 = ((vr_1808 >= 100D) ? 2D : ((vr_1808 >= 80D) ? 1D : 0D));
BIG_1810 = ((vr_1808 >= 90D) ? V.True : V.False);
PLAY_1811 = 1300D;
T0p_1812 = tNow_822;
noticeAt_1813 = Add(T0p_1812, ((V)(PLAY_1811)));
fallAt_1814 = Add(noticeAt_1813, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1809));
hitAt_1815 = Add(fallAt_1814, ((V)(560D)));
fx_1816 = Lit(ref _sh[99], _ln[99], Arr(), Arr(), Arr(), Arr());
pre_1817 = Call(preScene_1903, V.Undef, ((V)(LV_1809)));
BIGs_1818 = (Truthy(BIG_1810) ? Call(bigScene_1904, V.Undef) : V.Null);
hit_1819 = (false ? V.True : V.False);
WO_1820 = ((V)("#1a5fb0"));
WB_1821 = ((V)("#46aef0"));
WL_1822 = ((V)("#a6e3ff"));
km_1823 = Min(ToNum(k_1776), 1.1);
HSTOP_1824 = (0.06 + (0.06 * km_1823));
H1_1825 = (26D + (130D * km_1823));
R1_1826 = (30D + (92D * Min(ToNum(k_1776), 1.05)));
H2_1827 = (LtN(k_1776, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1776), 1.15))));
WC_1828 = (20D + (34D * km_1823));
CV_1829 = ((Round(ToNum(v_1777)) >= 90D) ? 1D : 0D);
LENS_1830 = (((CV_1829 <= 0D) && (Round(ToNum(v_1777)) >= 80D)) ? V.True : V.False);
T2_1831 = 0.16;
HOLD_1832 = (((T2_1831 + 0.42) + 0.16) + ((CV_1829 >= 1D) ? (0.78 + (0.08 * km_1823)) : ((CV_1829 > 0D) ? 0.25 : 0D)));
T3_1833 = (HOLD_1832 + ((CV_1829 >= 1D) ? 0.22 : 0.3));
POP_1834 = (((H2_1827 > 0D) ? (T3_1833 + 0.52) : 0.45) + HSTOP_1824);
Rq_1835 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1836 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1799);
backG_1837 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1799);
colG_1838 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1799);
frontG_1839 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1799);
dropG_1840 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
foam_1841 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)("#ffffff")), WL_1822, ((V)(1.5)), ((V)(0D))), ringL_1836);
foamPatch_1842 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[101], _ln[101], ((V)(LX_1787)), ((V)((WY_1786 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("#ffffff")), ((V)(0D))), ringL_1836);
{
JsStrBuf d_2903 = null;
d_2903 = JsStrBuf.Local("");
{
double i_2904 = 0;
i_2904 = 0D;
while (true) {
if (!((i_2904 < 16D))) break;
double a_2906 = 0;
double r_2907 = 0;
a_2906 = ((i_2904 / 16D) * ToNum(TAU_22));
r_2907 = (NumTruthy((i_2904 % 2D)) ? 0.62 : 1D);
d_2903.S((NumTruthy(i_2904) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2906) * r_2907) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2906) * r_2907) * 26D)))));
i_2904++;
}
}
InvokeC(foam_1841, "setAttribute", ref _mc2797[356], ((V)("d")), ((V)(string.Concat(d_2903.Str, "Z"))));
}
srings_1843 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2797[357], Fn((V _arrowThis2915, int _argc2908, V d0_2914, V _a2911, V _a2912, V _a2913, V[] _rest2909) => {
return Lit(ref _sh[103], _ln[103], d0_2914, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[102], _ln[102], ((V)(LX_1787)), ((V)((WY_1786 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), ringL_1836));
}, 1, "", true));
minis_1844 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[795]), V.Undef, ((V)(12D)))).V, "map", ref _mc2797[358], Fn((V _arrowThis2922, int _argc2916, V _a2918, V _a2919, V _a2920, V _a2921, V[] _rest2917) => {
return Lit(ref _sh[105], _ln[105], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[104], _ln[104], ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(0D))), ringL_1836), ((V)((-9D))));
}, 0, "", true));
splats_1845 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[796]), V.Undef, ((V)(12D)))).V, "map", ref _mc2797[359], Fn((V _arrowThis2929, int _argc2923, V _a2925, V _a2926, V _a2927, V _a2928, V[] _rest2924) => {
return Lit(ref _sh[107], _ln[107], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[106], _ln[106], ((V)(1D)), ((V)(1D)), WL_1822, WB_1821, ((V)(1.2)), ((V)(0D))), ringL_1836), ((V)((-9D))));
}, 0, "", true));
drops_1846 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[798]), V.Undef, ((V)(Round((30D + (110D * km_1823))))))).V, "map", ref _mc2797[360], Fn((V _arrowThis2936, int _argc2930, V _a2932, V _a2933, V _a2934, V _a2935, V[] _rest2931) => {
IC[] _ic2938 = _ic;
V g_2937 = default;
g_2937 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[108], _ln[108], ((V)("display:none"))), dropG_1840);
SetC(g_2937, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1821).S("\" stroke=\"").V(WO_1820).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic2938[797]);
return Lit(ref _sh[109], _ln[109], g_2937, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1847 = Fn((V _arrowThis2952, int _argc2939, V x_2945, V y_2946, V vx_2947, V vy_2948, V[] _rest2940) => {
MC[] _mc2964 = _mc;
IC[] _ic2965 = _ic;
V q_2953 = default;
V h_2954 = default;
V r_2949 = default;
V ly_2950 = default;
V ns_2951 = default;
r_2949 = (_argc2939 > 4 ? _rest2940[0] : V.Undef);
ly_2950 = (_argc2939 > 5 ? _rest2940[1] : V.Undef);
ns_2951 = (_argc2939 > 6 ? _rest2940[2] : V.Undef);
q_2953 = InvokeC(drops_1846, "find", ref _mc2964[361], Fn((V _arrowThis2962, int _argc2955, V d_2961, V _a2958, V _a2959, V _a2960, V[] _rest2956) => {
IC[] _ic2963 = _ic;
return (!(Truthy(GetC(d_2961, "on", ref _ic2963[799]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_2953))) {
return default;
}
Object_assign(q_2953, Lit(ref _sh[110], _ln[110], ((V)(1D)), x_2945, y_2946, vx_2947, vy_2948, ly_2950, ns_2951));
SetC(GetC(GetC(q_2953, "g", ref _ic2965[800]), "style", ref _ic2965[801]), "display", ((V)("")), ref _ic2965[802]);
InvokeC(GetC(GetC(q_2953, "g", ref _ic2965[803]), "firstChild", ref _ic2965[804]), "setAttribute", ref _mc2964[362], ((V)("r")), Call(r2_20, V.Undef, r_2949));
h_2954 = GetC(GetC(q_2953, "g", ref _ic2965[805]), "lastChild", ref _ic2965[806]);
InvokeC(h_2954, "setAttribute", ref _mc2964[363], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_2949) * 0.32)))));
InvokeC(h_2954, "setAttribute", ref _mc2964[364], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2949)) * 0.35)))));
InvokeC(h_2954, "setAttribute", ref _mc2964[365], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2949)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1848 = Fn((V _arrowThis2974, int _argc2966, V x_2972, V y_2973, V _a2970, V _a2971, V[] _rest2967) => {
return (((System.Math.Abs((ToNum(x_2972) - PX_1780)) < ((RX_1782 - IR_1785) - 8D)) && LtN(y_2973, (WY_1786 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1849 = ((V)(0D));
land_1850 = Fn((V _arrowThis2983, int _argc2975, V x_2981, V y_2982, V _a2979, V _a2980, V[] _rest2976) => {
MC[] _mc2995 = _mc;
V L2_2984 = default;
V q_2985 = default;
L2_2984 = (Truthy(Call(inPool_1848, V.Undef, x_2981, y_2982)) ? minis_1844 : splats_1845);
q_2985 = (InvokeC(L2_2984, "find", ref _mc2995[366], Fn((V _arrowThis2993, int _argc2986, V o_2992, V _a2989, V _a2990, V _a2991, V[] _rest2987) => {
IC[] _ic2994 = _ic;
return (((ToNum(su_1849) - ToNum(GetC(o_2992, "t0", ref _ic2994[807]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t2996 && Truthy(_t2996) ? _t2996 : GetI(L2_2984, 0));
Object_assign(q_2985, Lit(ref _sh[111], _ln[111], su_1849, x_2981, y_2982));
return default;
}, 2, "", true);
crowns_1851 = InvokeC(Arr(Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)((H1_1825 * ((CV_1829 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1826)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[117], _ln[117], ((V)(T3_1833)), ((V)((H1_1825 * 0.45))), ((V)((R1_1826 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1827 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2797[367], Fn((V _arrowThis3004, int _argc2997, V c_3003, V _a3000, V _a3001, V _a3002, V[] _rest2998) => {
return Object_assign(c_3003, Lit(ref _sh[115], _ln[115], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], WL_1822, WO_1820, ((V)(2.2)), ((V)("round"))), backG_1837), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], WB_1821, WO_1820, ((V)(2.2)), ((V)("round"))), frontG_1839), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), frontG_1839)));
}, 1, "", true));
colE_1853 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], WB_1821, WO_1820, ((V)(2.4)), ((V)("round"))), colG_1838);
colC_1854 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], WL_1822), colG_1838);
colH_1855 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), colG_1838);
headOut_1856 = 0D;
colD_1857 = Fn((V _arrowThis3016, int _argc3005, V h_3011, V wb_3012, V wn_3013, V rh_3014, V[] _rest3006) => {
V yc_3017 = default;
V yn_3018 = default;
V X_3019 = default;
V Y_3020 = default;
V dx_3015 = default;
dx_3015 = (_argc3005 > 4 ? _rest3006[0] : V.Undef);
rh_3014 = ((V)(Min(ToNum(rh_3014), (ToNum(h_3011) / 2.6))));
yc_3017 = Add(((V)((-ToNum(h_3011)))), rh_3014);
yn_3018 = Add(yc_3017, ((V)((ToNum(rh_3014) * 0.7))));
X_3019 = Fn((V _arrowThis3028, int _argc3021, V x_3027, V _a3024, V _a3025, V _a3026, V[] _rest3022) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1787)), dx_3015), x_3027));
}, 1, "", true);
Y_3020 = Fn((V _arrowThis3036, int _argc3029, V y_3035, V _a3032, V _a3033, V _a3034, V[] _rest3030) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1786)), y_3035));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_3019, V.Undef, ((V)((-ToNum(wb_3012)))))).S(" ").V(Call(Y_3020, V.Undef, ((V)(0D)))).S("C").V(Call(X_3019, V.Undef, ((V)(((-ToNum(wb_3012)) * 0.55))))).S(" ").V(Call(Y_3020, V.Undef, ((V)(((-ToNum(h_3011)) * 0.15))))).S(" ").V(Call(X_3019, V.Undef, ((V)((-ToNum(wn_3013)))))).S(" ").V(Call(Y_3020, V.Undef, ((V)(((-ToNum(h_3011)) * 0.42))))).S(" ").V(Call(X_3019, V.Undef, ((V)((-ToNum(wn_3013)))))).S(" ").V(Call(Y_3020, V.Undef, yn_3018)).S("C").V(Call(X_3019, V.Undef, ((V)((-ToNum(wn_3013)))))).S(" ").V(Call(Y_3020, V.Undef, ((V)((ToNum(yn_3018) - (ToNum(rh_3014) * 0.3)))))).S(" ").V(Call(X_3019, V.Undef, ((V)((-ToNum(rh_3014)))))).S(" ").V(Call(Y_3020, V.Undef, Add(yc_3017, ((V)((ToNum(rh_3014) * 0.3)))))).S(" ").V(Call(X_3019, V.Undef, ((V)((-ToNum(rh_3014)))))).S(" ").V(Call(Y_3020, V.Undef, yc_3017)).S("A").V(Call(r2_20, V.Undef, rh_3014)).S(" ").V(Call(r2_20, V.Undef, rh_3014)).S(" 0 0 1 ").V(Call(X_3019, V.Undef, rh_3014)).S(" ").V(Call(Y_3020, V.Undef, yc_3017)).S("C").V(Call(X_3019, V.Undef, rh_3014)).S(" ").V(Call(Y_3020, V.Undef, Add(yc_3017, ((V)((ToNum(rh_3014) * 0.3)))))).S(" ").V(Call(X_3019, V.Undef, wn_3013)).S(" ").V(Call(Y_3020, V.Undef, ((V)((ToNum(yn_3018) - (ToNum(rh_3014) * 0.3)))))).S(" ").V(Call(X_3019, V.Undef, wn_3013)).S(" ").V(Call(Y_3020, V.Undef, yn_3018)).S("C").V(Call(X_3019, V.Undef, wn_3013)).S(" ").V(Call(Y_3020, V.Undef, ((V)(((-ToNum(h_3011)) * 0.42))))).S(" ").V(Call(X_3019, V.Undef, ((V)((ToNum(wb_3012) * 0.55))))).S(" ").V(Call(Y_3020, V.Undef, ((V)(((-ToNum(h_3011)) * 0.15))))).S(" ").V(Call(X_3019, V.Undef, wb_3012)).S(" ").V(Call(Y_3020, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1859 = (GeN(k_1776, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[121], _ln[121], ((V)(0D))), scB_755) : V.Null);
if (Truthy(bow_1859)) {
SetC(bow_1859, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2797[368], Fn((V _arrowThis3045, int _argc3037, V c_3043, V i_3044, V _a3041, V _a3042, V[] _rest3038) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1787 - 300D) + (ToNum(i_3044) * 9D))).S(" ").N((WY_1786 - 10D)).S("A").N((300D - (ToNum(i_3044) * 9D))).S(" ").N((210D - (ToNum(i_3044) * 7D))).S(" 0 0 1 ").N(((LX_1787 + 300D) - (ToNum(i_3044) * 9D))).S(" ").N((WY_1786 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_3043).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2797[369], ((V)(""))), ref _ic2770[808]);
}
if (Truthy(bow_1859)) {
InvokeC(scB_755, "insertBefore", ref _mc2797[370], bow_1859, waterW_1796);
}
if (GeN(k_1776, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2797[372], ((V)(0D)), ((V)((GtN(k_1776, 0.7) ? 7D : 4D)))), "forEach", ref _mc2797[373], Fn((V _arrowThis3054, int _argc3046, V u_3052, V i_3053, V _a3050, V _a3051, V[] _rest3047) => {
MC[] _mc3068 = _mc;
IC[] _ic3067 = _ic;
double x_3055 = 0;
double y0_3056 = 0;
V e_3057 = default;
V pd_3058 = default;
x_3055 = (PX_1780 + (ToNum(u_3052) * RX_1782));
y0_3056 = ((PY_1781 + 4D) + ((RY_1783 * System.Math.Sqrt((1D - (ToNum(u_3052) * ToNum(u_3052))))) * 0.95));
e_3057 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], Call(Fn((V _arrowThis3066, int _argc3059, V hw_3065, V _a3062, V _a3063, V _a3064, V[] _rest3060) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_3055 - ToNum(hw_3065)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_3056)))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_3055 - ToNum(hw_3065)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3056 + 22D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((x_3055 - ToNum(hw_3065)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3056 + 40D))), hw_3065))).S("Q").V(Call(r2_20, V.Undef, ((V)(x_3055)))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3056 + 50D))), hw_3065))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(((V)(x_3055)), hw_3065)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_3056 + 40D))), hw_3065))).S("Q").V(Call(r2_20, V.Undef, Add(Add(((V)(x_3055)), hw_3065), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_3056 + 22D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(x_3055)), hw_3065))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_3056)))).S("Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_3053) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D)), ((V)("scale(1 0.01)")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_3055)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_3056)))).S("px").End()))), spillG_1805);
pd_3058 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[123], _ln[123], Call(r2_20, V.Undef, ((V)(x_3055))), Call(r2_20, V.Undef, ((V)((y0_3056 + 50D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.7))), spillG_1805);
PushC(GetC(fx_1816, "spills", ref _ic3067[809]), ref _mc3068[371], Lit(ref _sh[124], _ln[124], e_3057, pd_3058, ((V)((0.12 + (ToNum(i_3053) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_823, "forEach", ref _mc2797[375], Fn((V _arrowThis3076, int _argc3069, V fr_3075, V _a3072, V _a3073, V _a3074, V[] _rest3070) => {
MC[] _mc3078 = _mc;
IC[] _ic3077 = _ic;
SetC(fr_3075, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[125], _ln[125], GetC(fr_3075, "x", ref _ic3077[810]), (Truthy(GetC(fr_3075, "in", ref _ic3077[812])) ? ((V)((-99D))) : Add(GetC(fr_3075, "y", ref _ic3077[811]), ((V)(2D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.75)))), ref _ic3077[813]);
InvokeC(scB_755, "insertBefore", ref _mc3078[374], GetC(fr_3075, "pud", ref _ic3077[814]), waterW_1796);
SetC(fr_3075, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_3075, "x", ref _ic3077[815])).S(" ").N((ToNum(GetC(fr_3075, "y", ref _ic3077[816])) - 40D)).S(")").End()))), scF_763), ref _ic3077[817]);
return default;
}, 1, "", true));
U0_1861 = 0.04;
F0_1862 = ((CV_1829 >= 1D) ? 0.72 : 0.66);
F1_1863 = (F0_1862 + ((CV_1829 >= 1D) ? 0.26 : 0.24));
CR0_1864 = U0_1861;
CR1_1865 = F1_1863;
CBR_1866 = (F0_1862 - 0.12);
CH_1867 = (CR1_1865 + ((CV_1829 >= 1D) ? (0.12 + (0.08 * km_1823)) : 0.1));
CD_1868 = (CH_1867 + ((CV_1829 >= 1D) ? 0.55 : 0.5));
CTOP_1869 = (-30D);
cvId_1870 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1835, V.Undef)) * 1000000D))).End()));
cvG_1871 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[127], _ln[127], ((V)("display:none"))), scF_763);
lensG_1872 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_763);
SetC(cvG_1871, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1870).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient><clipPath id=\"").V(cvId_1870).S("c\"><path/></clipPath></defs>").End())), ref _ic2770[818]);
cvClip_1873 = InvokeC(cvG_1871, "querySelector", ref _mc2797[376], ((V)("clipPath path")));
cvBody_1874 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1870).S("g)").End()))), cvG_1871);
cvIn_1875 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[129], _ln[129], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1870).S("c)").End()))), cvG_1871);
cvLight_1876 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("#a6e3ff")), ((V)(0.35))), cvIn_1875);
cvFoam_1877 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), cvG_1871);
cvEdge_1878 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("none")), WO_1820, ((V)(3D)), ((V)("round"))), cvG_1871);
cvRim_1879 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)("none")), ((V)("#ffffff")), ((V)(5D)), ((V)("round")), ((V)("round")), ((V)(0.7))), cvIn_1875);
caus_1880 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[819]), V.Undef, ((V)(((CV_1829 > 0D) ? 7D : 0D))))).V, "map", ref _mc2797[377], Fn((V _arrowThis3085, int _argc3079, V _a3081, V _a3082, V _a3083, V _a3084, V[] _rest3080) => {
return Lit(ref _sh[135], _ln[135], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[134], _ln[134], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1835, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1835, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0.3))), cvIn_1875), ((V)((ToNum(Call(Rq_1835, V.Undef)) * ToNum(W_738)))), ((V)((30D + (ToNum(Call(Rq_1835, V.Undef)) * (ToNum(H_739) - 60D))))), ((V)(((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1881 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[820]), V.Undef, ((V)(((CV_1829 > 0D) ? 16D : 0D))))).V, "map", ref _mc2797[378], Fn((V _arrowThis3092, int _argc3086, V _a3088, V _a3089, V _a3090, V _a3091, V[] _rest3087) => {
return Lit(ref _sh[137], _ln[137], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[136], _ln[136], Call(r2_20, V.Undef, ((V)((2.5 + (ToNum(Call(Rq_1835, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6))), cvIn_1875), ((V)((ToNum(Call(Rq_1835, V.Undef)) * ToNum(W_738)))), ((V)((ToNum(H_739) * (0.3 + (ToNum(Call(Rq_1835, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1835, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1835, V.Undef)) * 6D))));
}, 0, "", true));
strk_1882 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[821]), V.Undef, ((V)(((CV_1829 > 0D) ? 6D : 0D))))).V, "map", ref _mc2797[379], Fn((V _arrowThis3099, int _argc3093, V _a3095, V _a3096, V _a3097, V _a3098, V[] _rest3094) => {
return Lit(ref _sh[139], _ln[139], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.45))), cvIn_1875), ((V)((ToNum(Call(Rq_1835, V.Undef)) * ToNum(W_738)))), ((V)((ToNum(H_739) * ToNum(Call(Rq_1835, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1835, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1883 = 7D;
blg_1884 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[822]), V.Undef, ((V)(nB_1883)))).V, "map", ref _mc2797[380], Fn((V _arrowThis3108, int _argc3100, V __3106, V i_3107, V _a3104, V _a3105, V[] _rest3101) => {
return Lit(ref _sh[140], _ln[140], ((V)((ToNum(Add(Add(i_3107, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 0.3))))) / nB_1883))), ((V)(((0.56 + (ToNum(Call(Rq_1835, V.Undef)) * 0.12)) / nB_1883))), ((V)((28D + (ToNum(Call(Rq_1835, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1885 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[823]), V.Undef, ((V)(3D)))).V, "map", ref _mc2797[381], Fn((V _arrowThis3118, int _argc3109, V __3115, V i_3116, V a_3117, V _a3114, V[] _rest3110) => {
return Lit(ref _sh[141], _ln[141], ((V)((ToNum(Add(Add(i_3116, ((V)(0.3))), ((V)((ToNum(Call(Rq_1835, V.Undef)) * 0.4))))) / ToNum(GetLen(a_3117))))), ((V)((11D + (ToNum(Call(Rq_1835, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1835, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1886 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[824]), V.Undef, ((V)(9D)))).V, "map", ref _mc2797[382], Fn((V _arrowThis3127, int _argc3119, V __3125, V i_3126, V _a3123, V _a3124, V[] _rest3120) => {
return Lit(ref _sh[142], _ln[142], ((V)((ToNum(Add(Add(i_3126, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1835, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1835, V.Undef)) * 9D)))));
}, 2, "", true));
fdr_1887 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[826]), V.Undef, ((V)(((CV_1829 >= 1D) ? 14D : ((CV_1829 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2797[384], Fn((V _arrowThis3134, int _argc3128, V _a3130, V _a3131, V _a3132, V _a3133, V[] _rest3129) => {
MC[] _mc3137 = _mc;
IC[] _ic3138 = _ic;
V g_3135 = default;
double r_3136 = 0;
g_3135 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[143], _ln[143], ((V)("display:none"))), cvG_1871);
r_3136 = (5D + (ToNum(Call(Rq_1835, V.Undef)) * 9D));
InvokeC(cvG_1871, "insertBefore", ref _mc3137[383], g_3135, cvBody_1874);
SetC(g_3135, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3136)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3136 * 1.25))))).S("\" fill=\"").V(WB_1821).S("\" stroke=\"").V(WO_1820).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3136 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3136) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3136) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3138[825]);
return Lit(ref _sh[144], _ln[144], g_3135, ((V)(((CV_1829 >= 1D) ? (20D + (ToNum(Call(Rq_1835, V.Undef)) * (ToNum(W_738) - 40D))) : (PX_1780 + (((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 0.6) * ToNum(W_738)))))), ((V)(((F0_1862 - 0.14) + (ToNum(Call(Rq_1835, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1835, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1888 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[827]), V.Undef, ((V)(((CV_1829 >= 1D) ? 26D : ((CV_1829 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2797[385], Fn((V _arrowThis3145, int _argc3139, V _a3141, V _a3142, V _a3143, V _a3144, V[] _rest3140) => {
return Lit(ref _sh[146], _ln[146], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[145], _ln[145], Call(r2_20, V.Undef, ((V)((3D + (ToNum(Call(Rq_1835, V.Undef)) * 6D))))), ((V)((-99D))), WB_1821, WO_1820, ((V)(2D))), cvG_1871), ((V)(0D)));
}, 0, "", true));
nL_1889 = ((CV_1829 >= 1D) ? Round((6D + (4D * km_1823))) : ((CV_1829 > 0D) ? 4D : (Truthy(LENS_1830) ? 11D : 0D)));
eTop_1890 = Fn((V _arrowThis3153, int _argc3146, V y0_3152, V _a3149, V _a3150, V _a3151, V[] _rest3147) => {
return ((V)((CH_1867 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_3152) - CTOP_1869) / (ToNum(Add(H_739, ((V)(110D)))) - CTOP_1869)))), ((V)(0D)), ((V)(1D))))) * (CD_1868 - CH_1867)))));
}, 1, "", true);
lens_1891 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2770[830]), V.Undef, ((V)(nL_1889)))).V, "map", ref _mc2797[386], Fn((V _arrowThis3162, int _argc3154, V __3160, V i_3161, V _a3158, V _a3159, V[] _rest3155) => {
IC[] _ic3166 = _ic;
double r_3163 = 0;
V g_3164 = default;
double y0_3165 = 0;
r_3163 = (Truthy(LENS_1830) ? (15D + (ToNum(Call(Rq_1835, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1835, V.Undef)) * 12D)));
g_3164 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[147], _ln[147], ((V)(0D))), lensG_1872);
y0_3165 = ((CV_1829 >= 1D) ? (16D + (ToNum(Call(Rq_1835, V.Undef)) * (ToNum(H_739) - 66D))) : ((CV_1829 > 0D) ? ((ToNum(H_739) * 0.22) + ((ToNum(Call(Rq_1835, V.Undef)) * ToNum(H_739)) * 0.5)) : ((ToNum(H_739) * 0.1) + (ToNum(Call(Rq_1835, V.Undef)) * ((ToNum(H_739) * 0.8) - 50D)))));
SetC(g_3164, "innerHTML", ((V)(JsStrBuf.Begin().S("<path stroke=\"#e6f6ff\" stroke-opacity=\"0.5\" stroke-linecap=\"round\" fill=\"none\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.7))))).S("\"/><ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_3163)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_3163 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3163) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_3163)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3163 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_3163) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3163) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_3163) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_3163) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_3163 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_3163) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic3166[828]);
return Lit(ref _sh[148], _ln[148], g_3164, GetC(g_3164, "firstChild", ref _ic3166[829]), ((V)(r_3163)), ((V)((((CV_1829 > 0D) && (CV_1829 < 1D)) ? (PX_1780 + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1835, V.Undef)) * (ToNum(W_738) - 60D)))))), ((V)(y0_3165)), ((CV_1829 >= 1D) ? Call(eTop_1890, V.Undef, ((V)(y0_3165))) : ((V)(((CV_1829 > 0D) ? ((CH_1867 + 0.06) + (ToNum(Call(Rq_1835, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1835, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1835, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1835, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1835, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1835, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1892 = 0D;
cvHit_1893 = 0D;
cvB_1894 = Lit(ref _sh[149], _ln[149], ((V)(PX_1780)), ((V)(WY_1786)), ((V)(150D)), ((V)(WY_1786)));
shakeOff_1898 = Fn((V _arrowThis3176, int _argc3167, V fr_3173, V q_3174, V E_3175, V _a3172, V[] _rest3168) => {
IC[] _ic3179 = _ic;
double s_3177 = 0;
double dec_3178 = 0;
s_3177 = (ToNum(q_3174) / 0.55);
dec_3178 = (1D - s_3177);
SetC(E_3175, "spin", Add((GetC(E_3175, "spin", ref _ic3179[831]) is var _t3180 && Truthy(_t3180) ? _t3180 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_3174) * ToNum(TAU_22)) * 6.5))) * dec_3178)))), ref _ic3179[832]);
SetC(E_3175, "sq", Add((GetC(E_3175, "sq", ref _ic3179[833]) is var _t3181 && Truthy(_t3181) ? _t3181 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_3174) * ToNum(TAU_22)) * 13D))) * dec_3178)))), ref _ic3179[834]);
SetC(E_3175, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_3174) * ToNum(TAU_22)) * 6.5))))), ref _ic3179[835]);
SetC(E_3175, "earR", ((V)((-ToNum(GetC(E_3175, "earL", ref _ic3179[836]))))), ref _ic3179[837]);
SetC(E_3175, "close", ((V)(1D)), ref _ic3179[838]);
SetC(E_3175, "open", ((V)(0.3)), ref _ic3179[839]);
SetC(fr_3173, "flT", ((V)((ToNum((GetC(fr_3173, "flT", ref _ic3179[840]) is var _t3182 && Truthy(_t3182) ? _t3182 : ((V)(0D)))) - (1D / 60D)))), ref _ic3179[841]);
if ((LeN(GetC(fr_3173, "flT", ref _ic3179[842]), 0D) && (s_3177 < 0.85))) {
double dir_3183 = 0;
SetC(fr_3173, "flT", ((V)(0.03)), ref _ic3179[843]);
dir_3183 = (LtN(Call(Rq_1835, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1847, V.Undef, Add(Add(GetC(fr_3173, "x", ref _ic3179[844]), (GetC(fr_3173, "dx", ref _ic3179[845]) is var _t3184 && Truthy(_t3184) ? _t3184 : ((V)(0D)))), ((V)((dir_3183 * 16D)))), ((V)(((Truthy(GetC(fr_3173, "in", ref _ic3179[847])) ? (WY_1786 - 24D) : (ToNum(GetC(fr_3173, "y", ref _ic3179[846])) - 44D)) + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 30D)))), ((V)((dir_3183 * (120D + (ToNum(Call(Rq_1835, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1835, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1835, V.Undef)) * 3D)))), (Truthy(GetC(fr_3173, "in", ref _ic3179[849])) ? ((V)((WY_1786 + 4D))) : Add(GetC(fr_3173, "y", ref _ic3179[848]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1899 = Fn((V _arrowThis3195, int _argc3185, V fr_3191, V q_3192, V E_3193, V i_3194, V[] _rest3186) => {
IC[] _ic3198 = _ic;
double hp_3196 = 0;
double dn_3197 = 0;
hp_3196 = (Truthy(GetC(fr_3191, "in", ref _ic3198[850])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3192) * ToNum(TAU_22)) / 0.5))), i_3194)))));
dn_3197 = (Truthy(GetC(fr_3191, "in", ref _ic3198[851])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_3192) * ToNum(TAU_22)) / 0.5))), i_3194))))));
Object_assign(E_3193, Lit(ref _sh[150], _ln[150], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_3196))), ((V)((((-0.12) * hp_3196) + (0.13 * dn_3197)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3192) * 9D))), i_3194)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3192) * 14D))), i_3194))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_3192) * 14D))), i_3194))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1787 - ToNum(GetC(fr_3191, "x", ref _ic3198[852]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1900 = Arr(scB_755, scF_763);
DROP_1901 = (41D * ((Round(ToNum(v_1777)) >= 100D) ? 0.7 : ((Round(ToNum(v_1777)) >= 90D) ? 0.3 : 0D)));
lvlY_1902 = ((V)(0D));
return NewObj(1).Put("update", Fn((V _self3199, int _argc3200, V dt_3206, V t_3207, V _a3204, V _a3205, V[] _rest3201) => {
MC[] _mc3215 = _mc;
IC[] _ic3221 = _ic;
double ts_3208 = 0;
V meY_3209 = default;
if (_self3199.IsNullish) _self3199 = GlobalV;
if (Truthy((((DROP_1901 > 0D) ? V.True : V.False) is var _t3210 && !Truthy(_t3210) ? _t3210 : hit_1819))) {
double w_3211 = 0;
V a_3212 = default;
V y_3213 = default;
w_3211 = (((ToNum(t_3207) - ToNum(hitAt_1815)) / 1000D) - HSTOP_1824);
a_3212 = Call(cl_18, V.Undef, ((V)(((w_3211 - 0.08) / 0.5))), ((V)(0D)), ((V)(1D)));
y_3213 = Call(r2_20, V.Undef, ((V)(((DROP_1901 * (1D - Pow((1D - ToNum(a_3212)), 3D))) + (GeN(a_3212, 1D) ? ((2.5 * FdLibm.Exp(((-(w_3211 - 0.58)) * 3D))) * FdLibm.Sin(((w_3211 - 0.58) * 9D))) : 0D)))));
if (!SEq(y_3213, lvlY_1902)) {
V tr_3214 = default;
lvlY_1902 = y_3213;
tr_3214 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(y_3213).S(")").End()));
InvokeC(water_1791, "setAttribute", ref _mc3215[387], ((V)("transform")), tr_3214);
InvokeC(waterF_1801, "setAttribute", ref _mc3215[388], ((V)("transform")), tr_3214);
InvokeC(ringG_1802, "setAttribute", ref _mc3215[389], ((V)("transform")), tr_3214);
InvokeC(duckG_1794, "setAttribute", ref _mc3215[390], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1780 - 112D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1786 + 2D))), y_3213))).S(")").End())));
InvokeC(ballG_1795, "setAttribute", ref _mc3215[391], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N((PX_1780 + 122D)).S(" ").V(Call(r2_20, V.Undef, Add(((V)((WY_1786 + 2D))), y_3213))).S(")").End())));
}
}
ts_3208 = ((ToNum(t_3207) - ToNum(T0p_1812)) / 1000D);
InvokeC(pre_1817, "update", ref _mc3215[392], t_3207, dt_3206, hit_1819);
if (Truthy(BIGs_1818)) {
InvokeC(BIGs_1818, "frame", ref _mc3215[393], t_3207, dt_3206);
}
if (!(Truthy(hit_1819))) {
V u_3216 = default;
V y_3217 = default;
u_3216 = Call(cl_18, V.Undef, ((V)(((ToNum(t_3207) - ToNum(fallAt_1814)) / (ToNum(hitAt_1815) - ToNum(fallAt_1814))))), ((V)(0D)), ((V)(1D)));
y_3217 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1786 + 48D))), ((V)((ToNum(u_3216) * ToNum(u_3216)))));
InvokeC(me_816, "set", ref _mc3215[394], ((V)(LX_1787)), y_3217, ((V)(128D)));
InvokeC(me_816, "rot", ref _mc3215[395], ((V)((4D * FdLibm.Sin((ts_3208 * 9D))))), ((V)(50D)), ((V)(62D)));
InvokeC(me_816, "pose", ref _mc3215[396], NewObj(6).Spread(Call(HUP_827, V.Undef, ((V)(ts_3208)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1808 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1808 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_3208 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_3208 * 19D))))))).V);
InvokeC(me_816, "hide", ref _mc3215[397], (Lt(t_3207, fallAt_1814) ? V.True : V.False));
if (Ge(t_3207, hitAt_1815)) {
hit_1819 = (true ? V.True : V.False);
InvokeC(pre_1817, "commit", ref _mc3215[398]);
Call(boom_1905, V.Undef, t_3207);
if (Truthy(BIGs_1818)) {
InvokeC(BIGs_1818, "afterBoom", ref _mc3215[399]);
}
}
} else {
double u_3218 = 0;
u_3218 = ((ToNum(t_3207) - ToNum(hitAt_1815)) / 1000D);
InvokeC(me_816, "rot", ref _mc3215[400], ((V)(0D)));
InvokeC(GetI(rings_1803, 0), "setAttribute", ref _mc3215[401], ((V)("opacity")), ((V)(((u_3218 < POP_1834) ? 0D : 0.85))));
if ((u_3218 < HSTOP_1824)) {
InvokeC(me_816, "hide", ref _mc3215[402], (false ? V.True : V.False));
InvokeC(me_816, "set", ref _mc3215[403], ((V)(LX_1787)), ((V)((WY_1786 + 30D))), ((V)(128D)));
InvokeC(me_816, "pose", ref _mc3215[404], Lit(ref _sh[151], _ln[151], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_3218 < POP_1834)) {
InvokeC(me_816, "hide", ref _mc3215[405], (true ? V.True : V.False));
} else {
double q_3219 = 0;
V E_3220 = default;
q_3219 = (u_3218 - POP_1834);
E_3220 = Lit(ref _sh[152], _ln[152], ((V)(1D)), ((V)(1D)));
InvokeC(me_816, "hide", ref _mc3215[406], (false ? V.True : V.False));
InvokeC(me_816, "set", ref _mc3215[407], ((V)(LX_1787)), ((V)((((WY_1786 + 36D) + (FdLibm.Sin((u_3218 * 3D)) * 2D)) + ((q_3219 < 0.22) ? ((0.22 - q_3219) * 60D) : 0D)))), ((V)(128D)));
if ((q_3219 < 0.22)) {
Object_assign(E_3220, Lit(ref _sh[153], _ln[153], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_3219 < 0.34)) {
Object_assign(E_3220, Lit(ref _sh[154], _ln[154], ((V)(((0.2 * (0.34 - q_3219)) / 0.12))), ((V)(0.8))));
} else {
if ((q_3219 < 0.89)) {
Call(shakeOff_1898, V.Undef, (GetC(me_816, "fr", ref _ic3221[853]) is var _t3222 && Truthy(_t3222) ? _t3222 : SetC(me_816, "fr", Lit(ref _sh[155], _ln[155], ((V)(LX_1787)), ((V)(1D))), ref _ic3221[854])), ((V)((q_3219 - 0.34))), E_3220);
} else {
Call(laugh_1899, V.Undef, Lit(ref _sh[156], _ln[156], ((V)((LX_1787 - 1D))), ((V)(1D))), ((V)((q_3219 - 0.89))), E_3220, ((V)(0D)));
}
}
}
InvokeC(me_816, "pose", ref _mc3215[408], E_3220);
}
}
}
if (Truthy(hit_1819)) {
double u_3223 = 0;
V wy_3224 = default;
V sh_3225 = default;
double sx_3226 = 0;
double sy_3227 = 0;
u_3223 = ((ToNum(t_3207) - ToNum(hitAt_1815)) / 1000D);
Call(splashUpd_1860, V.Undef, ((V)(u_3223)), dt_3206);
InvokeC(GetC(fx_1816, "sheets", ref _ic3221[858]), "forEach", ref _mc3215[411], Fn((V _arrowThis3235, int _argc3228, V q_3234, V _a3231, V _a3232, V _a3233, V[] _rest3229) => {
MC[] _mc3239 = _mc;
IC[] _ic3238 = _ic;
V w_3236 = default;
V fade_3237 = default;
w_3236 = Call(cl_18, V.Undef, ((V)(((u_3223 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_3237 = Call(cl_18, V.Undef, ((V)((1D - ((u_3223 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3234, "e", ref _ic3238[856]), "setAttribute", ref _mc3239[409], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_3234, "len", ref _ic3238[855])) * ToNum(w_3236)))))).S(" 999").End())));
InvokeC(GetC(q_3234, "e", ref _ic3238[857]), "setAttribute", ref _mc3239[410], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3237))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1816, "spills", ref _ic3221[864]), "forEach", ref _mc3215[416], Fn((V _arrowThis3247, int _argc3240, V q_3246, V _a3243, V _a3244, V _a3245, V[] _rest3241) => {
MC[] _mc3251 = _mc;
IC[] _ic3250 = _ic;
V w_3248 = default;
V fade_3249 = default;
w_3248 = Call(cl_18, V.Undef, ((V)(((u_3223 - ToNum(GetC(q_3246, "dl", ref _ic3250[859]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_3249 = Call(cl_18, V.Undef, ((V)((1D - ((u_3223 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_3246, "e", ref _ic3250[860]), "setAttribute", ref _mc3251[412], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_3248)))))).S(")").End())));
InvokeC(GetC(q_3246, "e", ref _ic3250[861]), "setAttribute", ref _mc3251[413], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_3249))))));
InvokeC(GetC(q_3246, "pd", ref _ic3250[862]), "setAttribute", ref _mc3251[414], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_3248)) * ToNum(Add(((V)(0.5)), k_1776))))))));
InvokeC(GetC(q_3246, "pd", ref _ic3250[863]), "setAttribute", ref _mc3251[415], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_3248)) * ToNum(Add(((V)(0.5)), k_1776))))))));
return default;
}, 1, "", true));
if (GtN(k_1776, 0.45)) {
V fw_3252 = default;
double fe_3253 = 0;
fw_3252 = Call(cl_18, V.Undef, ((V)(((u_3223 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_3253 = (1D - Pow((1D - ToNum(fw_3252)), 3D));
InvokeC(flood_1797, "setAttribute", ref _mc3215[417], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((RX_1782 + 10D) + ((120D + (320D * (ToNum(k_1776) - 0.45))) * fe_3253))))));
InvokeC(flood_1797, "setAttribute", ref _mc3215[418], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((RY_1783 * 0.8) + ((14D + (40D * (ToNum(k_1776) - 0.45))) * fe_3253))))));
InvokeC(flood_1797, "setAttribute", ref _mc3215[419], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_3252) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_3223 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1776, 0.5) && (u_3223 > 0.55)) && (u_3223 < 2.2))) {
SetC(st_828, "rainT", ((V)((ToNum((GetC(st_828, "rainT", ref _ic3221[865]) is var _t3254 && Truthy(_t3254) ? _t3254 : ((V)(0D)))) - ToNum(dt_3206)))), ref _ic3221[866]);
if (LeN(GetC(st_828, "rainT", ref _ic3221[867]), 0D)) {
SetC(st_828, "rainT", ((V)(0.03)), ref _ic3221[868]);
Invoke(ctx_735, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic3221[869]), "random", ref _mc3215[420])) * ToNum(W_738)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1776)))))), Lit(ref _sh[157], _ln[157], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1776)));
}
}
wy_3224 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_3223 * 12D)) * ToNum(k_1776)) * 5D) * FdLibm.Exp(((-u_3223) * 1.6))) + ((Max(0D, (ToNum(k_1776) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_3223 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1791, "setAttribute", ref _mc3215[421], ((V)("transform")), wy_3224);
InvokeC(waterF_1801, "setAttribute", ref _mc3215[422], ((V)("transform")), wy_3224);
InvokeC(Arr(duckG_1794, ballG_1795), "forEach", ref _mc3215[424], Fn((V _arrowThis3263, int _argc3255, V g_3261, V i_3262, V _a3259, V _a3260, V[] _rest3256) => {
MC[] _mc3266 = _mc;
double bx_3264 = 0;
double by_3265 = 0;
bx_3264 = ((((Truthy(i_3262) ? 1D : (-1D)) * 18D) * ToNum(k_1776)) * Min(1D, (u_3223 * 3D)));
by_3265 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_3223 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1776)))) * (GtN(k_1776, 0.4) ? 1D : 0.3));
InvokeC(g_3261, "setAttribute", ref _mc3266[423], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3262) ? (PX_1780 + 122D) : (PX_1780 - 112D)) + bx_3264))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1786 + 2D) + by_3265))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3265 * (Truthy(i_3262) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_3225 = Add(((u_3223 < HSTOP_1824) ? GetC(st_828, "shake", ref _ic3221[870]) : ((V)((ToNum(GetC(st_828, "shake", ref _ic3221[871])) * FdLibm.Exp(((-(u_3223 - HSTOP_1824)) * 5D)))))), ((V)((((CV_1829 > 0D) && ((u_3223 - HSTOP_1824) > CR1_1865)) ? (((CV_1829 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_3223 - HSTOP_1824) - CR1_1865)) * 8D))) : 0D))));
sx_3226 = ((ToNum(InvokeC(GV("Math", ref _ic3221[872]), "random", ref _mc3215[425])) - 0.5) * ToNum(sh_3225));
sy_3227 = ((ToNum(InvokeC(GV("Math", ref _ic3221[873]), "random", ref _mc3215[426])) - 0.5) * ToNum(sh_3225));
InvokeC(shakeG_1900, "forEach", ref _mc3215[428], Fn((V _arrowThis3274, int _argc3267, V g_3273, V _a3270, V _a3271, V _a3272, V[] _rest3268) => {
MC[] _mc3275 = _mc;
return InvokeC(g_3273, "setAttribute", ref _mc3275[427], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_3226)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_3227)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_735, "crl", ref _ic3221[874]), "style", ref _ic3221[875]), "transform", ((V)((GtN(sh_3225, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_3226 / ToNum(W_738)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_3227 / ToNum(H_739)) * 100D))))).S("%)").End() : ""))), ref _ic3221[876]);
}
meY_3209 = (!(Truthy(hit_1819)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1786 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_3207) - ToNum(fallAt_1814)) / (ToNum(hitAt_1815) - ToNum(fallAt_1814))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1786)));
InvokeC(friends_823, "forEach", ref _mc3215[441], Fn((V _arrowThis3284, int _argc3276, V fr_3282, V i_3283, V _a3280, V _a3281, V[] _rest3277) => {
MC[] _mc3313 = _mc;
IC[] _ic3295 = _ic;
V c_3285 = default;
V sd_3286 = default;
double ph_3287 = 0;
V wetK_3288 = default;
V E_3289 = default;
V dx_3290 = default;
V dy_3291 = default;
V rot_3292 = default;
double u_3293 = 0;
double qh_3294 = 0;
c_3285 = GetC(fr_3282, "c", ref _ic3295[877]);
sd_3286 = GetC(fr_3282, "side", ref _ic3295[878]);
ph_3287 = (ToNum(i_3283) * 1.7);
wetK_3288 = (GetC(fr_3282, "in", ref _ic3295[879]) is var _t3296 && Truthy(_t3296) ? _t3296 : (GeN(k_1776, 0.3) ? V.True : V.False));
E_3289 = V.Undef;
dx_3290 = ((V)(0D));
dy_3291 = ((V)(0D));
rot_3292 = ((V)(0D));
u_3293 = (Truthy((hit_1819 is var _t3297 && !Truthy(_t3297) ? _t3297 : (IsFiniteV(GetC(fr_3282, "hitAt", ref _ic3295[881])) ? V.True : V.False))) ? ((ToNum(t_3207) - ToNum(GetC(fr_3282, "hitAt", ref _ic3295[880]))) / 1000D) : (-1D));
qh_3294 = (Truthy(hit_1819) ? ((ToNum(t_3207) - ToNum(hitAt_1815)) / 1000D) : (-1D));
if (((!(Truthy(hit_1819)) || (u_3293 < 0D)) || !(Truthy(GetC(fr_3282, "wetOn", ref _ic3295[882]))))) {
if (Truthy((hit_1819 is var _t3298 && !Truthy(_t3298) ? _t3298 : (!(Truthy(wetK_3288)) ? V.True : V.False)))) {
Call(laugh_1899, V.Undef, fr_3282, ((V)(qh_3294)), (E_3289 = NewObj(0).V), i_3283);
if ((qh_3294 < POP_1834)) {
Object_assign(E_3289, Lit(ref _sh[158], _ln[158], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1787 - ToNum(GetC(fr_3282, "x", ref _ic3295[883]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3299 = default;
double hp_3300 = 0;
V lu_3301 = default;
brace_3299 = (Truthy(wetK_3288) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1819) ? (((CV_1829 >= 1D) && !(Truthy(GetC(fr_3282, "in", ref _ic3295[885])))) ? ((((ToNum(t_3207) - ToNum(hitAt_1815)) / 1000D) - HSTOP_1824) - CBR_1866) : (0.3 + ((ToNum(t_3207) - ToNum(GetC(fr_3282, "hitAt", ref _ic3295[884]))) / 1000D))) : (((CV_1829 >= 1D) && !(Truthy(GetC(fr_3282, "in", ref _ic3295[886])))) ? (-1D) : (((ToNum(t_3207) - ToNum(hitAt_1815)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3300 = Max(0D, FdLibm.Sin(((ts_3208 * 10D) + ph_3287)));
lu_3301 = (Truthy(((hit_1819 is var _t3302 && !Truthy(_t3302) ? _t3302 : ((CV_1829 > 0D) ? V.True : V.False)) is var _t3303 && !Truthy(_t3303) ? _t3303 : (!(Truthy(GetC(fr_3282, "in", ref _ic3295[887]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_3207) - ToNum(hitAt_1815)) / 1000D) - HSTOP_1824) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3289 = Lit(ref _sh[159], _ln[159], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1787 - ToNum(GetC(fr_3282, "x", ref _ic3295[888]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1780 - ToNum(GetC(fr_3282, "x", ref _ic3295[889]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3301), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_3209) - (ToNum(GetC(fr_3282, "y", ref _ic3295[890])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3301)) * (1D - ToNum(brace_3299))))), ((V)(((1D - ToNum(brace_3299)) * (1D - ToNum(lu_3301))))), ((V)(((1D - ToNum(brace_3299)) * (1D - ToNum(lu_3301))))), ((V)((((0.6 + (0.4 * ToNum(lu_3301))) * (1D - ToNum(brace_3299))) + (0.35 * ToNum(brace_3299))))), ((V)((0.95 * ToNum(brace_3299)))), ((V)((Truthy(GetC(fr_3282, "in", ref _ic3295[891])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_3208 * 10D) + ph_3287)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_3208 * 10D) + ph_3287)))))), ((V)((Truthy(GetC(fr_3282, "in", ref _ic3295[892])) ? 0D : (((9D * hp_3300) * (1D - ToNum(brace_3299))) * (1D - (0.7 * ToNum(lu_3301))))))), ((V)((((Truthy(GetC(fr_3282, "in", ref _ic3295[893])) ? (0.04 * FdLibm.Sin(((ts_3208 * 9D) + ph_3287))) : ((hp_3300 > 0.15) ? ((-0.08) * hp_3300) : ((0.12 * (0.15 - hp_3300)) / 0.15))) * (1D - ToNum(brace_3299))) + (0.2 * ToNum(brace_3299))))), ((V)((((Truthy(GetC(fr_3282, "in", ref _ic3295[894])) ? (6D * FdLibm.Sin(((ts_3208 * 7D) + ph_3287))) : 0D) * (1D - ToNum(brace_3299))) + ((9D * ToNum(sd_3286)) * ToNum(brace_3299))))));
}
} else {
if (Truthy(GetC(fr_3282, "in", ref _ic3295[895]))) {
E_3289 = Lit(ref _sh[160], _ln[160], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3282, "knock", ref _ic3295[896]))) {
double F_3304 = 0;
double Hf_3305 = 0;
F_3304 = (0.55 + (0.45 * Min(1D, ToNum(k_1776))));
Hf_3305 = (80D + (220D * ToNum(k_1776)));
if ((u_3293 < F_3304)) {
double a_3306 = 0;
a_3306 = (u_3293 / F_3304);
dy_3291 = ((V)(((((-Hf_3305) * 4D) * a_3306) * (1D - a_3306))));
rot_3292 = ((V)(((16D * ToNum(sd_3286)) * FdLibm.Sin((a_3306 * System.Math.PI)))));
Object_assign(E_3289, Lit(ref _sh[161], _ln[161], ((V)(((a_3306 < 0.5) ? ((-0.24) * (1D - (2D * a_3306))) : ((-0.14) * ((2D * a_3306) - 1D))))), ((V)(((720D * a_3306) * ToNum(sd_3286)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3306 > 0.25) && (a_3306 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3293 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3293 * 30D)))))), ((V)(((a_3306 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3307 = 0;
q_3307 = (u_3293 - F_3304);
if (!(Truthy(GetC(fr_3282, "dunk", ref _ic3295[897])))) {
SetC(fr_3282, "dunk", ((V)(1D)), ref _ic3295[898]);
Call(land_1850, V.Undef, GetC(fr_3282, "x", ref _ic3295[899]), ((V)((WY_1786 + 2D))));
Call(land_1850, V.Undef, ((V)((ToNum(GetC(fr_3282, "x", ref _ic3295[900])) - 20D))), ((V)((WY_1786 + 4D))));
{
double j_3308 = 0;
j_3308 = 0D;
while (true) {
if (!((j_3308 < 10D))) break;
double a2_3310 = 0;
double sp_3311 = 0;
a2_3310 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1835, V.Undef)) - 0.5) * 2.2));
sp_3311 = (140D + (ToNum(Call(Rq_1835, V.Undef)) * 160D));
Call(spawn_1847, V.Undef, Add(GetC(fr_3282, "x", ref _ic3295[901]), ((V)((FdLibm.Cos(a2_3310) * 10D)))), ((V)((WY_1786 - 4D))), ((V)((FdLibm.Cos(a2_3310) * sp_3311))), ((V)((FdLibm.Sin(a2_3310) * sp_3311))), ((V)((2.5 + (ToNum(Call(Rq_1835, V.Undef)) * 3D)))), ((V)(((WY_1786 - 6D) + (ToNum(Call(Rq_1835, V.Undef)) * 20D)))));
j_3308++;
}
}
}
dy_3291 = ((V)(((q_3307 < 0.14) ? ((34D * q_3307) / 0.14) : (34D * Max(0D, (1D - ((q_3307 - 0.14) / 0.22)))))));
if ((q_3307 < 0.36)) {
Object_assign(E_3289, Lit(ref _sh[162], _ln[162], ((V)(((q_3307 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3307 < 0.5)) {
Object_assign(E_3289, Lit(ref _sh[163], _ln[163], ((V)(((0.15 * (0.5 - q_3307)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3307 < 1.05)) {
Call(shakeOff_1898, V.Undef, fr_3282, ((V)((q_3307 - 0.5))), E_3289);
} else {
Call(laugh_1899, V.Undef, fr_3282, ((V)((q_3307 - 1.05))), E_3289, i_3283);
}
}
}
}
} else {
if ((u_3293 < 0.12)) {
Object_assign(E_3289, Lit(ref _sh[164], _ln[164], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3286))))));
} else {
if ((u_3293 < 0.6)) {
Object_assign(E_3289, Lit(ref _sh[165], _ln[165], ((V)((0.28 * Max(0D, (1D - ((u_3293 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3286)) * (1D - ((u_3293 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3293 * 20D)))))));
} else {
if ((u_3293 < 1.15)) {
Call(shakeOff_1898, V.Undef, fr_3282, ((V)((u_3293 - 0.6))), E_3289);
} else {
Call(laugh_1899, V.Undef, fr_3282, ((V)((u_3293 - 1.15))), E_3289, i_3283);
}
}
}
}
InvokeC(GetK(rings_1803, (GetC(fr_3282, "ri", ref _ic3295[902]) is var _t3312 && Truthy(_t3312) ? _t3312 : ((V)(1D)))), "setAttribute", ref _mc3313[429], ((V)("opacity")), ((V)((LtN(dy_3291, (-12D)) ? 0D : 0.85))));
} else {
double pw_3314 = 0;
E_3289 = Lit(ref _sh[166], _ln[166], ((V)(Max(0D, (1D - (Max(0D, (u_3293 - 2D)) * 0.3))))));
if (Truthy(BIG_1810)) {
double D2_3315 = 0;
double GU_3316 = 0;
D2_3315 = (ToNum(sd_3286) * 34D);
GU_3316 = Max(1.2, (((CD_1868 - CR1_1865) + 0.06) + 0.45));
if ((u_3293 < 0.35)) {
double a_3317 = 0;
double e_3318 = 0;
a_3317 = (u_3293 / 0.35);
e_3318 = (1D - ((1D - a_3317) * (1D - a_3317)));
dx_3290 = ((V)((D2_3315 * e_3318)));
dy_3291 = ((V)(((-26D) * FdLibm.Sin((a_3317 * System.Math.PI)))));
rot_3292 = ((V)(((ToNum(sd_3286) * 86D) * e_3318)));
Object_assign(E_3289, Lit(ref _sh[167], _ln[167], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3293 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3293 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3293 < GU_3316)) {
double q_3319 = 0;
q_3319 = (u_3293 - 0.35);
dx_3290 = ((V)(D2_3315));
rot_3292 = ((V)((ToNum(sd_3286) * (86D + ((7D * FdLibm.Exp(((-q_3319) * 9D))) * FdLibm.Cos((q_3319 * 30D)))))));
Object_assign(E_3289, Lit(ref _sh[168], _ln[168], ((V)(((q_3319 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3319 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3319 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3319 * 3D))))), ((V)(0.05))));
} else {
if ((u_3293 < (GU_3316 + 0.35))) {
double a_3320 = 0;
double e_3321 = 0;
a_3320 = ((u_3293 - GU_3316) / 0.35);
e_3321 = ((a_3320 * a_3320) * (3D - (2D * a_3320)));
dx_3290 = ((V)(D2_3315));
rot_3292 = ((V)(((ToNum(sd_3286) * 86D) * (1D - e_3321))));
dy_3291 = ((V)(((-20D) * FdLibm.Sin((a_3320 * System.Math.PI)))));
Object_assign(E_3289, Lit(ref _sh[169], _ln[169], ((V)(0.5)), ((V)((120D + (50D * a_3320)))), ((V)((120D + (50D * a_3320)))), ((V)(((a_3320 < 0.5) ? (-0.1) : (0.12 * (1D - a_3320)))))));
} else {
if ((u_3293 < (GU_3316 + 0.9))) {
dx_3290 = ((V)(D2_3315));
Call(shakeOff_1898, V.Undef, fr_3282, ((V)(((u_3293 - GU_3316) - 0.35))), E_3289);
} else {
dx_3290 = ((V)(D2_3315));
Call(laugh_1899, V.Undef, fr_3282, ((V)(((u_3293 - GU_3316) - 0.9))), E_3289, i_3283);
if (!(Truthy(GetC(fr_3282, "said", ref _ic3295[903])))) {
SetC(fr_3282, "said", ((V)(1D)), ref _ic3295[904]);
InvokeC(BIGs_1818, "say", ref _mc3313[430], Add(GetC(fr_3282, "x", ref _ic3295[905]), ((V)(D2_3315))), ((V)((ToNum(GetC(fr_3282, "y", ref _ic3295[906])) - 150D))), ((V)((Truthy(i_3283) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3282, "knock", ref _ic3295[907]))) {
double F_3322 = 0;
double D2_3323 = 0;
F_3322 = 0.5;
D2_3323 = (ToNum(sd_3286) * (20D + (40D * ToNum(k_1776))));
if ((u_3293 < F_3322)) {
double a_3324 = 0;
a_3324 = (u_3293 / F_3322);
dx_3290 = ((V)((D2_3323 * (1D - ((1D - a_3324) * (1D - a_3324))))));
dy_3291 = ((V)(((((-(30D + (30D * ToNum(k_1776)))) * 4D) * a_3324) * (1D - a_3324))));
rot_3292 = ((V)(((ToNum(sd_3286) * 22D) * FdLibm.Sin((a_3324 * System.Math.PI)))));
Object_assign(E_3289, Lit(ref _sh[170], _ln[170], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3293 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3293 * 35D)))))), ((V)(((ToNum(sd_3286) * 260D) * a_3324))), ((V)((-0.3)))));
} else {
double q_3325 = 0;
q_3325 = (u_3293 - F_3322);
dx_3290 = ((V)(D2_3323));
if ((q_3325 < 0.45)) {
Object_assign(E_3289, Lit(ref _sh[171], _ln[171], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3325) * 9D))) * FdLibm.Cos((q_3325 * 30D))) + 0.04))), ((V)(((ToNum(sd_3286) * 260D) * Max(0D, (1D - (q_3325 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3325 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3325 < 1D)) {
double g_3326 = 0;
g_3326 = (q_3325 - 0.45);
Object_assign(E_3289, ((g_3326 < 0.15) ? Lit(ref _sh[172], _ln[172], ((V)((1D - (g_3326 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3326 < 0.42) ? Lit(ref _sh[173], _ln[173], ((V)((20D * FdLibm.Sin((((g_3326 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[174], _ln[174], ((V)((0.18 * (1D - ((g_3326 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3325 < 1.55)) {
Call(shakeOff_1898, V.Undef, fr_3282, ((V)((q_3325 - 1D))), E_3289);
} else {
Call(laugh_1899, V.Undef, fr_3282, ((V)((q_3325 - 1.55))), E_3289, i_3283);
}
}
}
}
} else {
double D2_3327 = 0;
D2_3327 = (ToNum(sd_3286) * (10D + (14D * ToNum(k_1776))));
if ((u_3293 < 0.1)) {
dx_3290 = ((V)((((D2_3327 * 0.4) * u_3293) / 0.1)));
Object_assign(E_3289, Lit(ref _sh[175], _ln[175], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3286))))));
} else {
if ((u_3293 < 0.6)) {
double a_3328 = 0;
a_3328 = ((u_3293 - 0.1) / 0.5);
dx_3290 = ((V)((D2_3327 * (0.4 + (0.6 * (1D - ((1D - a_3328) * (1D - a_3328))))))));
Object_assign(E_3289, Lit(ref _sh[176], _ln[176], ((V)((8D * FdLibm.Sin((Min(1D, (a_3328 * 1.6)) * System.Math.PI))))), ((V)(((a_3328 < 0.3) ? (-0.12) : (0.1 * (1D - a_3328))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3286)) * (1D - a_3328)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3293 < 1.15)) {
dx_3290 = ((V)(D2_3327));
Call(shakeOff_1898, V.Undef, fr_3282, ((V)((u_3293 - 0.6))), E_3289);
} else {
dx_3290 = ((V)(D2_3327));
Call(laugh_1899, V.Undef, fr_3282, ((V)((u_3293 - 1.15))), E_3289, i_3283);
}
}
}
}
}
pw_3314 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3293 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1776))));
InvokeC(GetC(fr_3282, "pud", ref _ic3295[908]), "setAttribute", ref _mc3313[431], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_3314))))));
InvokeC(GetC(fr_3282, "pud", ref _ic3295[909]), "setAttribute", ref _mc3313[432], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_3314))))));
InvokeC(GetC(fr_3282, "pud", ref _ic3295[911]), "setAttribute", ref _mc3313[433], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_3282, "x", ref _ic3295[910]), ((V)((ToNum(dx_3290) * 0.5))))));
}
}
if (Truthy(((GetC(fr_3282, "wetOn", ref _ic3295[912]) is var _t3329 && !Truthy(_t3329) ? _t3329 : ((u_3293 >= 0D) ? V.True : V.False)) is var _t3330 && !Truthy(_t3330) ? _t3330 : ((CV_1829 < 1D) ? V.True : V.False)))) {
V w2_3331 = default;
w2_3331 = Call(cl_18, V.Undef, ((V)((u_3293 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3282, "slap", ref _ic3295[913]), "setAttribute", ref _mc3313[434], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3331))) * ((u_3293 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3282, "slap", ref _ic3295[916]), "setAttribute", ref _mc3313[435], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3282, "x", ref _ic3295[914]), dx_3290))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3282, "y", ref _ic3295[915]), dy_3291)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3331))))))).S(")").End())));
}
{
V PR_3332 = default;
PR_3332 = InvokeC(pre_1817, "friend", ref _mc3313[436], fr_3282, i_3283, t_3207, dt_3206);
if (Truthy(PR_3332)) {
V w_3333 = default;
V M_3334 = default;
w_3333 = GetC(PR_3332, "w", ref _ic3295[917]);
M_3334 = NewObj(0).V;
{
foreach (V _k3335 in ForInKeys(GetC(PR_3332, "E", ref _ic3295[918]))) {
V kk_3336 = default;
kk_3336 = _k3335;
SetK(M_3334, kk_3336, ((V)((ToNum(GetK(GetC(PR_3332, "E", ref _ic3295[919]), kk_3336)) * (1D - ToNum(w_3333))))));
}
}
{
foreach (V _k3337 in ForInKeys(E_3289)) {
V kk_3338 = default;
kk_3338 = _k3337;
SetK(M_3334, kk_3338, Add((GetK(M_3334, kk_3338) is var _t3339 && Truthy(_t3339) ? _t3339 : ((V)(0D))), ((V)((ToNum(GetK(E_3289, kk_3338)) * ToNum(w_3333))))));
}
}
E_3289 = M_3334;
dx_3290 = Call(lerp_19, V.Undef, GetC(PR_3332, "dx", ref _ic3295[920]), dx_3290, w_3333);
dy_3291 = Call(lerp_19, V.Undef, GetC(PR_3332, "dy", ref _ic3295[921]), dy_3291, w_3333);
rot_3292 = Call(lerp_19, V.Undef, GetC(PR_3332, "rot", ref _ic3295[922]), rot_3292, w_3333);
}
}
if (Truthy((BIGs_1818 is var _t3340 && !Truthy(_t3340) ? _t3340 : InvokeC(BIGs_1818, "own", ref _mc3313[437], fr_3282, t_3207)))) {
return default;
}
SetC(fr_3282, "dx", dx_3290, ref _ic3295[923]);
InvokeC(c_3285, "pose", ref _mc3313[438], E_3289);
InvokeC(c_3285, "rot", ref _mc3313[439], rot_3292, ((V)(50D)), ((V)(92D)));
InvokeC(c_3285, "set", ref _mc3313[440], Add(GetC(fr_3282, "x", ref _ic3295[924]), dx_3290), Add(GetC(fr_3282, "y", ref _ic3295[925]), dy_3291), GetC(fr_3282, "size", ref _ic3295[926]));
return default;
}, 2, "", true));
if (Truthy(((hit_1819 is var _t3341 && !Truthy(_t3341) ? _t3341 : (((ToNum(t_3207) - ToNum(hitAt_1815)) > Max(3300D, ((POP_1834 + ((CV_1829 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3342 && !Truthy(_t3342) ? _t3342 : (!(Truthy(GetC(st_828, "done", ref _ic3221[927]))) ? V.True : V.False)))) {
SetC(st_828, "done", ((V)(1D)), ref _ic3221[928]);
InvokeC(ctx_735, "finish", ref _mc3215[442], Lit(ref _sh[177], _ln[177], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1777))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_828, "top", ref _ic3221[929])))).S(" \u00b7 ").V(GetC(st_828, "boosts", ref _ic3221[930])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__848, V.Undef, dt_3206, t_3207);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_846 = Fn((V _self3343, int _argc3344, V dt_3350, V t_3351, V _a3348, V _a3349, V[] _rest3345) => {
MC[] _mc3366 = _mc;
IC[] _ic3363 = _ic;
V fly_3352 = default;
V fk_3353 = default;
V A_3354 = default;
V B_3355 = default;
Tup ct_3356 = default;
double sx_3357 = 0;
double sy_3358 = 0;
Tup cam_3359 = default;
V zz_3360 = default;
V tr_3361 = default;
V gv_3362 = default;
if (_self3343.IsNullish) _self3343 = GlobalV;
fly_3352 = (SEqS(GetC(st_828, "phase", ref _ic3363[931]), "fly") ? V.True : V.False);
fk_3353 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_828, "v", ref _ic3363[932])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_828, "z", Call(lerp_19, V.Undef, GetC(st_828, "z", ref _ic3363[933]), ((V)(((Z0_821 * (1D - (0.1 * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_828, "v", ref _ic3363[934])) - 40D) / 70D))), ((V)(0D)), ((V)(1D))))))) * (1D - ((0.09 * ToNum((GetC(st_828, "nk", ref _ic3363[935]) is var _t3364 && Truthy(_t3364) ? _t3364 : ((V)(0D))))) * Pow(ToNum((GetC(st_828, "nitro", ref _ic3363[936]) is var _t3365 && Truthy(_t3365) ? _t3365 : ((V)(0D)))), 0.7)))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3350)) * 6D)))))), ref _ic3363[937]);
SetC(st_828, "lc", ((V)(0D)), ref _ic3363[938]);
if (!(Truthy(fly_3352))) {
SetC(st_828, "sc", GetC(st_828, "s", ref _ic3363[939]), ref _ic3363[940]);
} else {
SetC(st_828, "sc", Call(lerp_19, V.Undef, GetC(st_828, "sc", ref _ic3363[941]), ((V)((LEN_46 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3350)) * 3D)))))), ref _ic3363[942]);
}
A_3354 = (Truthy(fly_3352) ? C0_817 : RIDE0_819);
B_3355 = (Truthy(fly_3352) ? C1_818 : RIDE1_820);
ct_3356 = new Tup(Call(lerp_19, V.Undef, GetI(A_3354, 0), GetI(B_3355, 0), fk_3353), Call(lerp_19, V.Undef, GetI(A_3354, 1), GetI(B_3355, 1), fk_3353));
SetC(st_828, "cx", Call(lerp_19, V.Undef, GetC(st_828, "cx", ref _ic3363[943]), ct_3356.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3350)) * 2.5)))))), ref _ic3363[944]);
SetC(st_828, "cy", Call(lerp_19, V.Undef, GetC(st_828, "cy", ref _ic3363[945]), ct_3356.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3350)) * 2.5)))))), ref _ic3363[946]);
sx_3357 = 0D;
sy_3358 = 0D;
if (GtN(GetC(st_828, "shake", ref _ic3363[947]), 0.2)) {
sx_3357 = (((ToNum(InvokeC(GV("Math", ref _ic3363[948]), "random", ref _mc3366[443])) - 0.5) * 2D) * ToNum(GetC(st_828, "shake", ref _ic3363[949])));
sy_3358 = (((ToNum(InvokeC(GV("Math", ref _ic3363[950]), "random", ref _mc3366[444])) - 0.5) * 2D) * ToNum(GetC(st_828, "shake", ref _ic3363[951])));
OpSetC(st_828, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3350)) * 7D)))), ref _ic3363[952]);
}
if (((SEqS(GetC(st_828, "phase", ref _ic3363[953]), "ride") || SEqS(GetC(st_828, "phase", ref _ic3363[954]), "ramp")) && GtN(GetC(st_828, "v", ref _ic3363[955]), 62D))) {
double a_3367 = 0;
a_3367 = (((ToNum(GetC(st_828, "v", ref _ic3363[956])) - 62D) / 45D) * 1.4);
sx_3357 = (sx_3357 + ((ToNum(InvokeC(GV("Math", ref _ic3363[957]), "random", ref _mc3366[445])) - 0.5) * a_3367));
sy_3358 = (sy_3358 + ((ToNum(InvokeC(GV("Math", ref _ic3363[958]), "random", ref _mc3366[446])) - 0.5) * a_3367));
}
SetC(st_828, "hc", Call(lerp_19, V.Undef, (GetC(st_828, "hc", ref _ic3363[959]) is var _t3368 && Truthy(_t3368) ? _t3368 : ((V)(0D))), ((V)((SEqS(GetC(st_828, "phase", ref _ic3363[961]), "ride") ? (0.7 * ToNum(GetC(st_828, "ha", ref _ic3363[960]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3350)) * 12D)))))), ref _ic3363[962]);
cam_3359 = CallT(Wp_29, V.Undef, GetC(st_828, "sc", ref _ic3363[963]), GetC(st_828, "lc", ref _ic3363[964]), Add(((V)((ToNum(Call(HS_61, V.Undef, GetC(st_828, "sc", ref _ic3363[965]))) - (0.15 * SH_49)))), GetC(st_828, "hc", ref _ic3363[966])));
SetC(st_828, "tx", ((V)((ToNum(Add(GetC(st_828, "cx", ref _ic3363[967]), ((V)(sx_3357)))) - (ToNum(GetC(st_828, "z", ref _ic3363[968])) * ToNum(cam_3359.Get(0)))))), ref _ic3363[969]);
SetC(st_828, "ty", ((V)((ToNum(Add(GetC(st_828, "cy", ref _ic3363[970]), ((V)(sy_3358)))) - (ToNum(GetC(st_828, "z", ref _ic3363[971])) * ToNum(cam_3359.Get(1)))))), ref _ic3363[972]);
zz_3360 = InvokeC(GetC(st_828, "z", ref _ic3363[973]), "toFixed", ref _mc3366[447], ((V)(5D)));
tr_3361 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3360).S(" 0 0 ").V(zz_3360).S(" ").V(Call(r2_20, V.Undef, GetC(st_828, "tx", ref _ic3363[974]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_828, "ty", ref _ic3363[975]))).S(")").End()));
InvokeC(wB_747, "setAttribute", ref _mc3366[448], ((V)("transform")), tr_3361);
InvokeC(wF_756, "setAttribute", ref _mc3366[449], ((V)("transform")), tr_3361);
InvokeC(wL_742, "setAttribute", ref _mc3366[450], ((V)("transform")), tr_3361);
gv_3362 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_61, V.Undef, GetC(st_828, "sc", ref _ic3363[976]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3362, GetC(st_828, "gv", ref _ic3363[977]))) {
SetC(st_828, "gv", gv_3362, ref _ic3363[978]);
SetC(GetC(skyR_746, "style", ref _ic3363[979]), "display", ((V)((GeN(gv_3362, 1D) ? "none" : ""))), ref _ic3363[980]);
InvokeC(skyR_746, "setAttribute", ref _mc3366[451], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3362))))));
SetC(GetC(wL_742, "style", ref _ic3363[981]), "display", ((V)((LeN(gv_3362, 0D) ? "none" : ""))), ref _ic3363[982]);
SetC(GetC(gLawnNear_761, "style", ref _ic3363[983]), "display", ((V)((LeN(gv_3362, 0D) ? "none" : ""))), ref _ic3363[984]);
InvokeC(gLawnNear_761, "setAttribute", ref _mc3366[452], ((V)("opacity")), gv_3362);
}
Call(ensure_789, V.Undef, GetC(st_828, "sc", ref _ic3363[985]), GetC(st_828, "z", ref _ic3363[986]));
Call(feed_797, V.Undef, GetC(st_828, "sc", ref _ic3363[987]), GetC(st_828, "z", ref _ic3363[988]));
return default;
}, 2, "camera", false);
place_847 = Fn((V _self3369, int _argc3370, V t_3376, V dt_3377, V _a3374, V _a3375, V[] _rest3371) => {
MC[] _mc3386 = _mc;
IC[] _ic3385 = _ic;
V gh_3378 = default;
V gp_3379 = default;
double air_3380 = 0;
V ride_3381 = default;
double bob_3382 = 0;
Tup p_3383 = default;
double nI_3384 = 0;
if (_self3369.IsNullish) _self3369 = GlobalV;
gh_3378 = (SEqS(GetC(st_828, "phase", ref _ic3385[992]), "fly") ? (LtN(GetC(st_828, "s", ref _ic3385[990]), LEN_46) ? Call(HS_61, V.Undef, GetC(st_828, "s", ref _ic3385[989])) : ((V)(0D))) : Call(HS_61, V.Undef, GetC(st_828, "s", ref _ic3385[991])));
gp_3379 = Call(Wp_29, V.Undef, GetC(st_828, "s", ref _ic3385[993]), GetC(st_828, "l", ref _ic3385[994]), gh_3378);
air_3380 = (ToNum(GetC(st_828, "h", ref _ic3385[995])) - ToNum(gh_3378));
InvokeC(meSh_766, "setAttribute", ref _mc3386[453], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3379)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3385[996])).S(")").End())));
InvokeC(meSh_766, "setAttribute", ref _mc3386[454], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3380 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_766, "setAttribute", ref _mc3386[455], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic3385[997]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3380 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_768 = Add(CallT(Wp_29, V.Undef, GetC(st_828, "s", ref _ic3385[998]), GetC(st_828, "l", ref _ic3385[999]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3387 in new JsIter(stands_767)) {
V o_3388 = default;
o_3388 = _k3387;
V fr_3389 = default;
fr_3389 = (Gt(GetC(o_3388, "d", ref _ic3385[1000]), riderD_768) ? V.True : V.False);
if (!SEq(fr_3389, GetC(o_3388, "fr", ref _ic3385[1001]))) {
Call(sortIn_769, V.Undef, o_3388, fr_3389);
}
}
}
ride_3381 = ((SEqS(GetC(st_828, "phase", ref _ic3385[1002]), "ride") || SEqS(GetC(st_828, "phase", ref _ic3385[1003]), "ramp")) ? V.True : V.False);
bob_3382 = (Truthy((ride_3381 is var _t3390 && !Truthy(_t3390) ? _t3390 : (LeN(GetC(st_828, "ha", ref _ic3385[1005]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3376) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_828, "v", ref _ic3385[1004])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3383 = CallT(scr_829, V.Undef, GetC(st_828, "s", ref _ic3385[1006]), GetC(st_828, "l", ref _ic3385[1007]), GetC(st_828, "h", ref _ic3385[1008]));
InvokeC(me_816, "set", ref _mc3386[456], p_3383.Get(0), Add(p_3383.Get(1), ((V)(((5D + bob_3382) * ToNum(GetC(st_828, "z", ref _ic3385[1009])))))), ((V)((K_53 * ToNum(GetC(st_828, "z", ref _ic3385[1010]))))));
InvokeC(me_816, "rot", ref _mc3386[457], (SEqS(GetC(st_828, "phase", ref _ic3385[1018]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_828, "vh", ref _ic3385[1011]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_828, "phase", ref _ic3385[1017]), "ramp") ? (((-(ToNum(Call(HS_61, V.Undef, GetC(st_828, "s", ref _ic3385[1012]))) - SH_49)) / RH_48) * 16D) : (((SEqS(GetC(st_828, "phase", ref _ic3385[1014]), "ride") && GtN(GetC(st_828, "s", ref _ic3385[1015]), SD0_55)) && LtN(GetC(st_828, "s", ref _ic3385[1016]), DS1_60)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_828, "s", ref _ic3385[1013])) - SD0_55)) / (DS1_60 - SD0_55)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_828, "phase", ref _ic3385[1019]), "fly") && GeN(GetC(st_828, "lipV", ref _ic3385[1020]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3381 is var _t3391 && !Truthy(_t3391) ? _t3391 : (LeN(GetC(st_828, "ha", ref _ic3385[1021]), 1D) ? V.True : V.False)) is var _t3392 && !Truthy(_t3392) ? _t3392 : (GtN(GetC(st_828, "v", ref _ic3385[1022]), 42D) ? V.True : V.False)))) {
OpSetC(st_828, "trail", 1, dt_3377, ref _ic3385[1023]);
if (LeN(GetC(st_828, "trail", ref _ic3385[1024]), 0D)) {
Tup q_3393 = default;
SetC(st_828, "trail", ((V)((GtN(GetC(st_828, "v", ref _ic3385[1026]), 85D) ? 0.045 : (GtN(GetC(st_828, "v", ref _ic3385[1025]), 65D) ? 0.056 : 0.07)))), ref _ic3385[1027]);
q_3393 = CallT(scr_829, V.Undef, ((V)((ToNum(GetC(st_828, "s", ref _ic3385[1028])) - 14D))), GetC(st_828, "l", ref _ic3385[1029]), GetC(st_828, "h", ref _ic3385[1030]));
Invoke(ctx_735, "burst", q_3393.Get(0), ((V)((ToNum(q_3393.Get(1)) - 4D))), ((V)("drop")), ((V)(((2D + (GtN(GetC(st_828, "v", ref _ic3385[1031]), 80D) ? 1D : 0D)) + (GtN((GetC(st_828, "nitro", ref _ic3385[1032]) is var _t3394 && Truthy(_t3394) ? _t3394 : ((V)(0D))), 0.3) ? 2D : 0D)))), Lit(ref _sh[178], _ln[178], ((V)((60D + (ToNum(GetC(st_828, "v", ref _ic3385[1033])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
nI_3384 = (Truthy(ride_3381) ? (ToNum((GetC(st_828, "nitro", ref _ic3385[1034]) is var _t3395 && Truthy(_t3395) ? _t3395 : ((V)(0D)))) * ToNum((GetC(st_828, "nk", ref _ic3385[1035]) is var _t3396 && Truthy(_t3396) ? _t3396 : ((V)(0D))))) : 0D);
if ((nI_3384 > 0.02)) {
JsStrBuf d_3397 = null;
if (!(Truthy(GetC(st_828, "nS", ref _ic3385[1036])))) {
SetC(st_828, "nS", Arr(), ref _ic3385[1037]);
}
while (LtN(GetLen(GetC(st_828, "nS", ref _ic3385[1038])), 9D)) {
PushC(GetC(st_828, "nS", ref _ic3385[1043]), ref _mc3386[461], Lit(ref _sh[179], _ln[179], Add(Add(GetC(st_828, "s", ref _ic3385[1039]), ((V)(150D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3385[1040]), "random", ref _mc3386[458])) * 650D)))), ((V)((((ToNum(InvokeC(GV("Math", ref _ic3385[1041]), "random", ref _mc3386[459])) * 2D) - 1D) * 0.92))), ((V)((60D + (ToNum(InvokeC(GV("Math", ref _ic3385[1042]), "random", ref _mc3386[460])) * 90D))))));
}
d_3397 = JsStrBuf.Local("");
{
foreach (V _k3398 in new JsIter(GetC(st_828, "nS", ref _ic3385[1044]))) {
V q_3399 = default;
q_3399 = _k3398;
Tup a_3400 = default;
Tup b_3401 = default;
OpSetC(q_3399, "s", 1, ((V)((((ToNum(GetC(st_828, "v", ref _ic3385[1045])) * KV_40) * 0.9) * ToNum(dt_3377)))), ref _ic3385[1046]);
if ((LtN(GetC(q_3399, "s", ref _ic3385[1047]), (ToNum(GetC(st_828, "s", ref _ic3385[1048])) - 260D)) || ((System.Math.Abs((ToNum(GetC(q_3399, "l", ref _ic3385[1049])) - ToNum(GetC(st_828, "l", ref _ic3385[1050])))) < 0.2) && (System.Math.Abs((ToNum(GetC(q_3399, "s", ref _ic3385[1051])) - ToNum(GetC(st_828, "s", ref _ic3385[1052])))) < 60D)))) {
SetC(q_3399, "s", Add(Add(GetC(st_828, "s", ref _ic3385[1053]), ((V)(450D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3385[1054]), "random", ref _mc3386[462])) * 450D)))), ref _ic3385[1055]);
SetC(q_3399, "l", ((V)((((ToNum(InvokeC(GV("Math", ref _ic3385[1056]), "random", ref _mc3386[463])) * 2D) - 1D) * 0.92))), ref _ic3385[1057]);
}
a_3400 = CallT(scr_829, V.Undef, GetC(q_3399, "s", ref _ic3385[1058]), GetC(q_3399, "l", ref _ic3385[1059]), Add(Call(HS_61, V.Undef, GetC(q_3399, "s", ref _ic3385[1060])), ((V)(1D))));
b_3401 = CallT(scr_829, V.Undef, Add(GetC(q_3399, "s", ref _ic3385[1061]), ((V)((ToNum(GetC(q_3399, "n", ref _ic3385[1062])) * (0.6 + nI_3384))))), GetC(q_3399, "l", ref _ic3385[1063]), Add(Call(HS_61, V.Undef, Add(GetC(q_3399, "s", ref _ic3385[1064]), GetC(q_3399, "n", ref _ic3385[1065]))), ((V)(1D))));
d_3397.S("M").V(Call(r2_20, V.Undef, a_3400.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_3400.Get(1))).S("L").V(Call(r2_20, V.Undef, b_3401.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_3401.Get(1)));
}
}
InvokeC(nStreak_808, "setAttribute", ref _mc3386[464], ((V)("d")), ((V)(d_3397.Str)));
InvokeC(nStreak_808, "setAttribute", ref _mc3386[465], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * Min(1D, (nI_3384 * 1.6)))))));
SetC(st_828, "nOn", ((V)(1D)), ref _ic3385[1066]);
} else {
if (Truthy(GetC(st_828, "nOn", ref _ic3385[1067]))) {
SetC(st_828, "nOn", ((V)(0D)), ref _ic3385[1068]);
InvokeC(nStreak_808, "setAttribute", ref _mc3386[466], ((V)("d")), ((V)("M0 0")));
InvokeC(nStreak_808, "setAttribute", ref _mc3386[467], ((V)("opacity")), ((V)(0D)));
}
}
if (Truthy((ride_3381 is var _t3402 && !Truthy(_t3402) ? _t3402 : (GtN(GetC(st_828, "boostT", ref _ic3385[1069]), 0D) ? V.True : V.False)))) {
OpSetC(st_828, "sparkT", 1, dt_3377, ref _ic3385[1070]);
if (LeN(GetC(st_828, "sparkT", ref _ic3385[1071]), 0D)) {
Tup q_3403 = default;
SetC(st_828, "sparkT", ((V)(0.05)), ref _ic3385[1072]);
q_3403 = CallT(scr_829, V.Undef, ((V)((ToNum(GetC(st_828, "s", ref _ic3385[1073])) - 10D))), GetC(st_828, "l", ref _ic3385[1074]), Add(GetC(st_828, "h", ref _ic3385[1075]), ((V)(20D))));
Invoke(ctx_735, "burst", q_3403.Get(0), q_3403.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[180], _ln[180], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__848 = Fn((V _self3404, int _argc3405, V dt_3411, V t_3412, V _a3409, V _a3410, V[] _rest3406) => {
MC[] _mc3420 = _mc;
IC[] _ic3419 = _ic;
V v_3413 = default;
V go_3414 = default;
V sk_3415 = default;
double spd_3416 = 0;
double n_3417 = 0;
Tup me0_3418 = default;
if (_self3404.IsNullish) _self3404 = GlobalV;
v_3413 = GetC(st_828, "v", ref _ic3419[1076]);
Call(meter_807, V.Undef, v_3413);
SetC(GetC(hud_765, "style", ref _ic3419[1078]), "opacity", ((V)((SEqS(GetC(st_828, "phase", ref _ic3419[1077]), "ready") ? 0D : 1D))), ref _ic3419[1079]);
if ((SEqS(GetC(st_828, "phase", ref _ic3419[1080]), "ride") || SEqS(GetC(st_828, "phase", ref _ic3419[1081]), "ramp"))) {
InvokeC(ctx_735, "timer", ref _mc3420[468], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_46 - ToNum(GetC(st_828, "s", ref _ic3419[1082]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_828, "phase", ref _ic3419[1083]), "ready") || SEqS(GetC(st_828, "phase", ref _ic3419[1084]), "pool"))) {
InvokeC(ctx_735, "timer", ref _mc3420[469], ((V)("")));
}
}
if (SEqS(GetC(st_828, "phase", ref _ic3419[1085]), "pool")) {
return default;
}
go_3414 = (((SEqS(GetC(st_828, "phase", ref _ic3419[1086]), "ride") || SEqS(GetC(st_828, "phase", ref _ic3419[1087]), "ramp")) || SEqS(GetC(st_828, "phase", ref _ic3419[1088]), "fly")) ? V.True : V.False);
sk_3415 = (Truthy(go_3414) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3413) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3416 = (((ToNum(v_3413) * KV_40) * ToNum(GetC(st_828, "z", ref _ic3419[1089]))) * 1.7);
n_3417 = Round((6D + (12D * ToNum(sk_3415))));
me0_3418 = CallT(scr_829, V.Undef, GetC(st_828, "s", ref _ic3419[1090]), GetC(st_828, "l", ref _ic3419[1091]), Add(GetC(st_828, "h", ref _ic3419[1092]), ((V)(30D))));
InvokeC(lines_810, "forEach", ref _mc3420[477], Fn((V _arrowThis3429, int _argc3421, V q_3427, V i_3428, V _a3425, V _a3426, V[] _rest3422) => {
MC[] _mc3433 = _mc;
IC[] _ic3432 = _ic;
V on_3430 = default;
double len_3431 = 0;
on_3430 = ((LtN(i_3428, n_3417) && GtN(sk_3415, 0D)) ? V.True : V.False);
OpSetC(q_3427, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3416) * ToNum(dt_3411)) * ToNum(GetC(q_3427, "n", ref _ic3432[1093]))))), ref _ic3432[1094]);
OpSetC(q_3427, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3416) * ToNum(dt_3411)) * ToNum(GetC(q_3427, "n", ref _ic3432[1095]))))), ref _ic3432[1096]);
if ((((LtN(GetC(q_3427, "x", ref _ic3432[1097]), (-120D)) || LtN(GetC(q_3427, "y", ref _ic3432[1098]), (-120D))) || Gt(GetC(q_3427, "x", ref _ic3432[1099]), Add(W_738, ((V)(200D))))) || Gt(GetC(q_3427, "y", ref _ic3432[1100]), Add(H_739, ((V)(200D)))))) {
if (Truthy(GetC(q_3427, "near", ref _ic3432[1101]))) {
SetC(q_3427, "x", Add(Add(me0_3418.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3432[1102]), "random", ref _mc3433[470])) * 160D)))), ref _ic3432[1103]);
SetC(q_3427, "y", ((V)(((ToNum(me0_3418.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3432[1104]), "random", ref _mc3433[471])) * 80D)))), ref _ic3432[1105]);
} else {
SetC(q_3427, "x", ((V)((ToNum(W_738) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3432[1106]), "random", ref _mc3433[472])) * 0.9))))), ref _ic3432[1107]);
SetC(q_3427, "y", ((V)((ToNum(H_739) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3432[1108]), "random", ref _mc3433[473])) * 1.05))))), ref _ic3432[1109]);
if (((Lt(GetC(q_3427, "x", ref _ic3432[1110]), W_738) && Lt(GetC(q_3427, "y", ref _ic3432[1111]), H_739)) && LtN(InvokeC(GV("Math", ref _ic3432[1112]), "random", ref _mc3433[474]), 0.6))) {
SetC(q_3427, "x", Add(W_738, ((V)(20D))), ref _ic3432[1113]);
}
}
}
len_3431 = ((24D + (120D * ToNum(sk_3415))) * ToNum(GetC(q_3427, "n", ref _ic3432[1114])));
InvokeC(GetC(q_3427, "e", ref _ic3432[1117]), "setAttribute", ref _mc3433[475], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3427, "x", ref _ic3432[1115]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3427, "y", ref _ic3432[1116]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3431))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3431))))).End())));
InvokeC(GetC(q_3427, "e", ref _ic3432[1119]), "setAttribute", ref _mc3433[476], ((V)("opacity")), (Truthy(on_3430) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3427, "near", ref _ic3432[1118])) ? 0.85 : 0.6) * ToNum(sk_3415))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3434 = default;
V NOTUBE_3435 = default;
mk0_3434 = GetC(ctx_735, "creature", ref _ic3436[1120]);
NOTUBE_3435 = Fn((V _arrowThis3444, int _argc3437, V I_3443, V _a3440, V _a3441, V _a3442, V[] _rest3438) => {
IC[] _ic3451 = _ic;
V D_3445 = default;
V SMf_3446 = default;
double RT_3447 = 0;
V kx_3448 = default;
double pawY_3449 = 0;
V last_3450 = default;
D_3445 = (I_3443 is var _t3452 && !Truthy(_t3452) ? _t3452 : GetC(I_3443, "D", ref _ic3451[1121]));
if (Truthy((((!(Truthy(D_3445)) || !(Truthy(GetC(D_3445, "arms", ref _ic3451[1122])))) ? V.True : V.False) is var _t3453 && Truthy(_t3453) ? _t3453 : GetC(D_3445, "wing", ref _ic3451[1123])))) {
return V.Null;
}
SMf_3446 = Fn((V _arrowThis3461, int _argc3454, V x_3460, V _a3457, V _a3458, V _a3459, V[] _rest3455) => {
x_3460 = ((V)(Max(0D, Min(1D, ToNum(x_3460)))));
return ((V)(((ToNum(x_3460) * ToNum(x_3460)) * (3D - (2D * ToNum(x_3460))))));
return default;
}, 1, "", true);
RT_3447 = 7.2;
kx_3448 = (Truthy(GetC(I_3443, "mapHand", ref _ic3451[1127])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3445, "arms", ref _ic3451[1124]), 0), "e", ref _ic3451[1125]), 0)))) / 18D)))) : (GetC(I_3443, "hkx", ref _ic3451[1126]) is var _t3462 && Truthy(_t3462) ? _t3462 : ((V)(1D))));
pawY_3449 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3445, "arms", ref _ic3451[1128]), 0), "e", ref _ic3451[1129]), 1), GetI(GetC(GetI(GetC(D_3445, "arms", ref _ic3451[1130]), 1), "e", ref _ic3451[1131]), 1))) / 2D);
last_3450 = NewObj(0).V;
return Fn((V _arrowThis3470, int _argc3463, V p_3469, V _a3466, V _a3467, V _a3468, V[] _rest3464) => {
MC[] _mc3483 = _mc;
IC[] _ic3472 = _ic;
V LP_3471 = default;
if (Truthy((GetC(I_3443, "E", ref _ic3472[1132]) is var _t3473 && !Truthy(_t3473) ? _t3473 : GetC(GetC(I_3443, "E", ref _ic3472[1133]), "armT", ref _ic3472[1134])))) {
InvokeC(GetC(GetC(I_3443, "E", ref _ic3472[1139]), "armT", ref _ic3472[1140]), "forEach", ref _mc3483[478], Fn((V _arrowThis3481, int _argc3474, V e_3480, V _a3477, V _a3478, V _a3479, V[] _rest3475) => {
IC[] _ic3482 = _ic;
if (!SEqS(GetC(GetC(e_3480, "style", ref _ic3482[1135]), "display", ref _ic3482[1136]), "none")) {
SetC(GetC(e_3480, "style", ref _ic3482[1137]), "display", ((V)("none")), ref _ic3482[1138]);
}
return default;
}, 1, "", true));
}
p_3469 = Object_assign(NewObj(0).V, (p_3469 is var _t3484 && Truthy(_t3484) ? _t3484 : NewObj(0).V));
LP_3471 = (GetC(I_3443, "lastP", ref _ic3472[1141]) is var _t3485 && Truthy(_t3485) ? _t3485 : NewObj(0).V);
InvokeC(GetC(D_3445, "arms", ref _ic3472[1154]), "forEach", ref _mc3483[480], Fn((V _arrowThis3493, int _argc3486, V a_3492, V _a3489, V _a3490, V _a3491, V[] _rest3487) => {
MC[] _mc3524 = _mc;
IC[] _ic3514 = _ic;
V Lf_3494 = default;
V kA_3495 = default;
V kX_3496 = default;
V kY_3497 = default;
double av_3498 = 0;
double wr_3499 = 0;
double ang_3500 = 0;
double cs_3501 = 0;
double sn_3502 = 0;
V px_3503 = default;
V py_3504 = default;
double vx_3505 = 0;
double vy_3506 = 0;
double cx_3507 = 0;
V cy_3508 = default;
double sx_3509 = 0;
V sy_3510 = default;
double dx_3511 = 0;
double dy_3512 = 0;
double L_3513 = 0;
Lf_3494 = (LtN(GetC(a_3492, "side", ref _ic3514[1142]), 0D) ? V.True : V.False);
kA_3495 = ((V)((Truthy(Lf_3494) ? "armL" : "armR")));
kX_3496 = ((V)((Truthy(Lf_3494) ? "hLx" : "hRx")));
kY_3497 = ((V)((Truthy(Lf_3494) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3469, kX_3496) is var _t3515 && Truthy(_t3515) ? _t3515 : GetK(p_3469, kY_3497)))) {
return default;
}
av_3498 = (ToNum(Add((GetK(p_3469, kA_3495) is var _t3516 && Truthy(_t3516) ? _t3516 : ((V)(0D))), (GetK(LP_3471, kA_3495) is var _t3517 && Truthy(_t3517) ? _t3517 : ((V)(0D))))) - ToNum((GetK(last_3450, kA_3495) is var _t3518 && Truthy(_t3518) ? _t3518 : ((V)(0D)))));
wr_3499 = H3519((System.Math.Abs(av_3498) / 45D));
ang_3500 = ((((Truthy(Lf_3494) ? av_3498 : (-av_3498)) + (((Truthy(Lf_3494) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3492, "e", ref _ic3514[1143]), 4))) * wr_3499)) * System.Math.PI) / 180D);
cs_3501 = FdLibm.Cos(ang_3500);
sn_3502 = FdLibm.Sin(ang_3500);
px_3503 = GetI(GetC(a_3492, "pivot", ref _ic3514[1144]), 0);
py_3504 = GetI(GetC(a_3492, "pivot", ref _ic3514[1145]), 1);
vx_3505 = (ToNum(GetI(GetC(a_3492, "e", ref _ic3514[1146]), 0)) - ToNum(px_3503));
vy_3506 = (ToNum(GetI(GetC(a_3492, "e", ref _ic3514[1147]), 1)) - ToNum(py_3504));
cx_3507 = (((ToNum(Add(px_3503, ((V)((vx_3505 * cs_3501))))) - (vy_3506 * sn_3502)) + (ToNum((GetC(I_3443, "ed", ref _ic3514[1148]) is var _t3520 && Truthy(_t3520) ? _t3520 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3443, "mapHand", ref _ic3514[1150])) ? ((ToNum(GetC(a_3492, "side", ref _ic3514[1149])) * 7D) * wr_3499) : 0D));
cy_3508 = Add(Add(py_3504, ((V)((vx_3505 * sn_3502)))), ((V)((vy_3506 * cs_3501))));
sx_3509 = (ToNum(px_3503) - (ToNum(GetC(a_3492, "side", ref _ic3514[1151])) * 1.2));
sy_3510 = Add(py_3504, ((V)(1.5)));
dx_3511 = (cx_3507 - sx_3509);
dy_3512 = (ToNum(cy_3508) - ToNum(sy_3510));
L_3513 = Hypot(dx_3511, dy_3512);
if ((L_3513 > RT_3447)) {
double f_3521 = 0;
double ox_3522 = 0;
double oy_3523 = 0;
f_3521 = (RT_3447 / L_3513);
ox_3522 = ((sx_3509 + (dx_3511 * f_3521)) - cx_3507);
oy_3523 = (ToNum(Add(sy_3510, ((V)((dy_3512 * f_3521))))) - ToNum(cy_3508));
SetK(p_3469, kX_3496, ((V)((ox_3522 / ToNum(kx_3448)))));
SetK(p_3469, kY_3497, ((V)((Truthy((GetC(I_3443, "mapHand", ref _ic3514[1152]) is var _t3525 && !Truthy(_t3525) ? _t3525 : GetC(I_3443, "toM", ref _ic3514[1153]))) ? (ToNum(GetI(InvokeC(I_3443, "toM", ref _mc3524[479], ((V)(0D)), ((V)((pawY_3449 + oy_3523)))), 1)) - 76D) : oy_3523))));
}
return default;
}, 1, "", true));
last_3450 = Lit(ref _sh[181], _ln[181], (GetC(p_3469, "armL", ref _ic3472[1155]) is var _t3526 && Truthy(_t3526) ? _t3526 : ((V)(0D))), (GetC(p_3469, "armR", ref _ic3472[1156]) is var _t3527 && Truthy(_t3527) ? _t3527 : ((V)(0D))));
return p_3469;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_735, "creature", Fn((V _arrowThis3536, int _argc3528, V k_3534, V o_3535, V _a3532, V _a3533, V[] _rest3529) => {
MC[] _mc3538 = _mc;
IC[] _ic3539 = _ic;
V c_3537 = default;
c_3537 = InvokeC(mk0_3434, "call", ref _mc3538[481], ctx_735, k_3534, o_3535);
if (Truthy(((GetC(c_3537, "I", ref _ic3539[1157]) is var _t3540 && !Truthy(_t3540) ? _t3540 : GetC(GetC(c_3537, "I", ref _ic3539[1158]), "D", ref _ic3539[1159])) is var _t3541 && !Truthy(_t3541) ? _t3541 : GetC(GetC(GetC(c_3537, "I", ref _ic3539[1160]), "D", ref _ic3539[1161]), "wing", ref _ic3539[1162])))) {
V p0_3542 = default;
double ph_3543 = 0;
p0_3542 = InvokeC(GetC(c_3537, "pose", ref _ic3539[1163]), "bind", ref _mc3538[482], c_3537);
ph_3543 = (ToNum(InvokeC(GV("Math", ref _ic3539[1164]), "random", ref _mc3538[483])) * 6D);
SetC(c_3537, "pose", Fn((V _arrowThis3551, int _argc3544, V p_3550, V _a3547, V _a3548, V _a3549, V[] _rest3545) => {
MC[] _mc3555 = _mc;
IC[] _ic3552 = _ic;
if (Truthy((p_3550 is var _t3553 && !Truthy(_t3553) ? _t3553 : ((GtN(GetC(p_3550, "armL", ref _ic3552[1165]), 115D) || GtN(GetC(p_3550, "armR", ref _ic3552[1166]), 115D)) ? V.True : V.False)))) {
double f_3554 = 0;
f_3554 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3552[1167]), "now", ref _mc3555[484])) / 1000D) * 26D) + ph_3543))));
p_3550 = Object_assign(NewObj(0).V, p_3550);
if (GtN(GetC(p_3550, "armL", ref _ic3552[1168]), 115D)) {
SetC(p_3550, "armL", ((V)(f_3554)), ref _ic3552[1169]);
}
if (GtN(GetC(p_3550, "armR", ref _ic3552[1170]), 115D)) {
SetC(p_3550, "armR", ((V)(f_3554)), ref _ic3552[1171]);
}
}
return Call(p0_3542, V.Undef, p_3550);
return default;
}, 1, "", true), ref _ic3539[1172]);
} else {
V NT_3556 = default;
NT_3556 = (Truthy(GetC(c_3537, "I", ref _ic3539[1174])) ? Call(NOTUBE_3435, V.Undef, GetC(c_3537, "I", ref _ic3539[1173])) : V.Null);
if (Truthy(NT_3556)) {
V p0_3557 = default;
p0_3557 = InvokeC(GetC(c_3537, "pose", ref _ic3539[1175]), "bind", ref _mc3538[485], c_3537);
SetC(c_3537, "pose", Fn((V _arrowThis3565, int _argc3558, V p_3564, V _a3561, V _a3562, V _a3563, V[] _rest3559) => {
return Call(p0_3557, V.Undef, Call(NT_3556, V.Undef, p_3564));
}, 1, "", true), ref _ic3539[1176]);
if (Truthy((GetC(GetC(c_3537, "I", ref _ic3539[1177]), "E", ref _ic3539[1178]) is var _t3566 && !Truthy(_t3566) ? _t3566 : GetC(GetC(GetC(c_3537, "I", ref _ic3539[1179]), "E", ref _ic3539[1180]), "armT", ref _ic3539[1181])))) {
InvokeC(GetC(GetC(GetC(c_3537, "I", ref _ic3539[1184]), "E", ref _ic3539[1185]), "armT", ref _ic3539[1186]), "forEach", ref _mc3538[486], Fn((V _arrowThis3574, int _argc3567, V e_3573, V _a3570, V _a3571, V _a3572, V[] _rest3568) => {
IC[] _ic3575 = _ic;
return SetC(GetC(e_3573, "style", ref _ic3575[1182]), "display", ((V)("none")), ref _ic3575[1183]);
}, 1, "", true));
}
}
}
return c_3537;
return default;
}, 2, "", true), ref _ic3436[1187]);
}
{ V _t3576 = ctx_735;
if (_t3576.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3576));
{ V _t3577 = Get(_t3576, "bg");
bg_736 = _t3577; }
{ V _t3578 = Get(_t3576, "fg");
fg_737 = _t3578; }
{ V _t3579 = Get(_t3576, "W");
W_738 = _t3579; }
{ V _t3580 = Get(_t3576, "H");
H_739 = _t3580; } }
Call(css_86, V.Undef);
look_740 = (GetC(GetC(ctx_735, "G", ref _ic3436[1188]), "_opt", ref _ic3436[1189]) is var _t3581 && Truthy(_t3581) ? _t3581 : ((V)("orange")));
slideBg_741 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[182], _ln[182], ((V)((-20D))), ((V)((-20D))), Add(W_738, ((V)(40D))), Add(H_739, ((V)(40D))), ((V)("#84c35b"))), bg_736);
wL_742 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_736);
gMow_743 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_742);
gLawn_744 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_742);
gLawnFar_745 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_742);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_736), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3436[1190]);
{
JsStrBuf m_3582 = null;
m_3582 = JsStrBuf.Local("");
{
double s_3583 = 0;
s_3583 = (-3000D);
while (true) {
if (!((s_3583 < (LEN_46 + 3000D)))) break;
m_3582.V(Call(quad_33, V.Undef, ((V)(s_3583)), ((V)((s_3583 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3583 = (s_3583 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[183], _ln[183], ((V)(m_3582.Str)), ((V)("#8ec866"))), gMow_743);
}
skyR_746 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[184], _ln[184], ((V)((-20D))), ((V)((-20D))), Add(W_738, ((V)(40D))), Add(H_739, ((V)(40D))), ((V)("url(#ygsSky)"))), bg_736);
wB_747 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_736);
gCloud_748 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_747);
gStart_749 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_747);
gGround_750 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_747);
gEnd_751 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_747);
gDecal_752 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_747);
gShadow_753 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_747);
gBack_754 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_747);
scB_755 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[185], _ln[185], ((V)("display:none"))), bg_736);
wF_756 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_737);
gStartF_757 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_756);
gFront_758 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_756);
gNear_759 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_756);
gEndF_760 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_756);
gLawnNear_761 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_756);
gCloudF_762 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_756);
scF_763 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[186], _ln[186], ((V)("display:none"))), fg_737);
speedL_764 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_737);
hud_765 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_737);
meSh_766 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[187], _ln[187], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3436[1191])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3436[1192])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_753);
stands_767 = Arr();
riderD_768 = ((V)(0D));
chunks_772 = New(GV("Map", ref _ic3436[1193]));
Lp_773 = Fn((V _arrowThis3591, int _argc3585, V px_995, V _a3588, V _a3589, V _a3590, V[] _rest3586) => {
return ((V)((ToNum(px_995) / 52D)));
}, 1, "", true);
post_774 = Fn((V _arrowThis3604, int _argc3592, V L_3598, V s_3599, V l_3600, V h0_3601, V[] _rest3593) => {
IC[] _ic3605 = _ic;
V h1_3602 = default;
V w_3603 = default;
h1_3602 = (_argc3592 > 4 ? _rest3593[0] : V.Undef);
w_3603 = (_argc3592 > 5 ? _rest3593[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3599, l_3600, h0_3601))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3599, l_3600, h1_3602))).S("\" stroke=\"").V(GetC(L_3598, "postD", ref _ic3605[1194])).S("\" stroke-width=\"").V(Add((w_3603 is var _t3606 && Truthy(_t3606) ? _t3606 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3599, l_3600, h0_3601))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3599, l_3600, h1_3602))).S("\" stroke=\"").V(GetC(L_3598, "post", ref _ic3605[1195])).S("\" stroke-width=\"").V((w_3603 is var _t3607 && Truthy(_t3607) ? _t3607 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_775 = Fn((V _arrowThis3616, int _argc3608, V a_3614, V b_3615, V _a3612, V _a3613, V[] _rest3609) => {
MC[] _mc3620 = _mc;
V o_3617 = default;
V s_3618 = default;
o_3617 = Arr();
s_3618 = a_3614;
while (Lt(s_3618, b_3615)) {
double e_3619 = 0;
e_3619 = Min(ToNum(b_3615), ToNum(((LtN(s_3618, (DS1_60 + 20D)) || GtN(s_3618, (RS_47 - 20D))) ? Add(s_3618, ((V)(24D))) : b_3615)));
PushC(o_3617, ref _mc3620[487], Arr(s_3618, ((V)(e_3619))));
s_3618 = ((V)(e_3619));
}
return o_3617;
return default;
}, 2, "", true);
qh_776 = Fn((V _arrowThis3632, int _argc3621, V a_3627, V b_3628, V l0_3629, V l1_3630, V[] _rest3622) => {
MC[] _mc3645 = _mc;
V dh_3631 = default;
dh_3631 = (_argc3621 > 4 ? _rest3622[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_775, V.Undef, a_3627, b_3628), "map", ref _mc3645[488], Fn((V _arrowThis3644, int _argc3633, V _a3635, V _a3636, V _a3637, V _a3638, V[] _rest3634) => {
V x_3641 = default;
V y_3643 = default;
{ V _t3639 = ListOf(_a3635);
{ V _t3640 = GetIdx(_t3639, 0D);
x_3641 = _t3640; }
{ V _t3642 = GetIdx(_t3639, 1D);
y_3643 = _t3642; }
}
return Call(quad_33, V.Undef, x_3641, y_3643, l0_3629, l1_3630, Add(Call(HS_61, V.Undef, x_3641), dh_3631), Add(Call(HS_61, V.Undef, y_3643), dh_3631));
}, 1, "", true)), "join", ref _mc3645[489], ((V)("")));
}, 5, "", true);
strip_777 = Fn((V _arrowThis3657, int _argc3646, V a_3652, V b_3653, V l_3654, V h0_3655, V[] _rest3647) => {
MC[] _mc3670 = _mc;
V h1_3656 = default;
h1_3656 = (_argc3646 > 4 ? _rest3647[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_775, V.Undef, a_3652, b_3653), "map", ref _mc3670[490], Fn((V _arrowThis3669, int _argc3658, V _a3660, V _a3661, V _a3662, V _a3663, V[] _rest3659) => {
V x_3666 = default;
V y_3668 = default;
{ V _t3664 = ListOf(_a3660);
{ V _t3665 = GetIdx(_t3664, 0D);
x_3666 = _t3665; }
{ V _t3667 = GetIdx(_t3664, 1D);
y_3668 = _t3667; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3666, l_3654, Add(Call(HS_61, V.Undef, x_3666), h0_3655)), Call(Wp_29, V.Undef, y_3668, l_3654, Add(Call(HS_61, V.Undef, y_3668), h0_3655)), Call(Wp_29, V.Undef, y_3668, l_3654, Add(Call(HS_61, V.Undef, y_3668), h1_3656)), Call(Wp_29, V.Undef, x_3666, l_3654, Add(Call(HS_61, V.Undef, x_3666), h1_3656))));
}, 1, "", true)), "join", ref _mc3670[491], ((V)("")));
}, 5, "", true);
SHL_779 = new Tup(((V)((-3.05))), ((V)((-1.05))));
edge2_780 = Fn((V _arrowThis3681, int _argc3671, V a_3677, V b_3678, V l_3679, V dh_3680, V[] _rest3672) => {
MC[] _mc3694 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3677, l_3679, Add(Call(HS_61, V.Undef, a_3677), dh_3680)))).V(InvokeC(InvokeC(Call(spans_775, V.Undef, a_3677, b_3678), "map", ref _mc3694[492], Fn((V _arrowThis3693, int _argc3682, V _a3684, V _a3685, V _a3686, V _a3687, V[] _rest3683) => {
V x_3690 = default;
V y_3692 = default;
{ V _t3688 = ListOf(_a3684);
{ V _t3689 = GetIdx(_t3688, 0D);
x_3690 = _t3689; }
{ V _t3691 = GetIdx(_t3688, 1D);
y_3692 = _t3691; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3692, l_3679, Add(Call(HS_61, V.Undef, y_3692), dh_3680)))).End()));
}, 1, "", true)), "join", ref _mc3694[493], ((V)("")))).End()));
}, 4, "", true);
shadow_781 = Fn((V _arrowThis3703, int _argc3695, V a_3701, V b_3702, V _a3699, V _a3700, V[] _rest3696) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3701, b_3702, ((V)((ToNum(SHL_779.Get(0)) - 0.12))), Add(SHL_779.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3701, b_3702, SHL_779.Get(0), SHL_779.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_782 = Fn((V _arrowThis3712, int _argc3704, V a_3710, V b_3711, V _a3708, V _a3709, V[] _rest3705) => {
IC[] _ic3714 = _ic;
V L_3713 = default;
L_3713 = GetK(LOOK_65, look_740);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_777, V.Undef, a_3710, b_3711, ((V)(1D)), ((V)(0D)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3713, "face", ref _ic3714[1196])).S("\"/><path d=\"").V(Call(qh_776, V.Undef, a_3710, b_3711, ((V)(1D)), ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3713, "top", ref _ic3714[1197])).S("\" stroke=\"").V(GetC(L_3713, "side", ref _ic3714[1198])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3713, "ol", ref _ic3714[1201])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_780, V.Undef, a_3710, b_3711, ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3713, "ol", ref _ic3714[1199])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_780, V.Undef, a_3710, b_3711, ((V)(1D)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3713, "rim", ref _ic3714[1200])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_783 = Fn((V _arrowThis3723, int _argc3715, V a_3721, V b_3722, V _a3719, V _a3720, V[] _rest3716) => {
IC[] _ic3725 = _ic;
V L_3724 = default;
L_3724 = GetK(LOOK_65, look_740);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_777, V.Undef, a_3721, b_3722, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3724, "side", ref _ic3725[1202])).S("\"/><path d=\"").V(Call(strip_777, V.Undef, a_3721, b_3722, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3724, "under", ref _ic3725[1203]) is var _t3726 && Truthy(_t3726) ? _t3726 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3724, "under", ref _ic3725[1204])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_776, V.Undef, a_3721, b_3722, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3724, "top", ref _ic3725[1205])).S("\" stroke=\"").V(GetC(L_3724, "side", ref _ic3725[1206])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3724, "ol", ref _ic3725[1209])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_780, V.Undef, a_3721, b_3722, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_780, V.Undef, a_3721, b_3722, ((V)((-1.12))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3724, "ol", ref _ic3725[1207])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_780, V.Undef, a_3721, b_3722, ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3724, "rim", ref _ic3725[1208])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_785 = Fn((V _arrowThis3736, int _argc3727, V par_3733, V el_3734, V i_3735, V _a3732, V[] _rest3728) => {
MC[] _mc3741 = _mc;
IC[] _ic3738 = _ic;
V @ref_3737 = default;
SetC(el_3734, "_i", i_3735, ref _ic3738[1210]);
@ref_3737 = V.Null;
{
V c_3739 = default;
c_3739 = GetC(par_3733, "firstChild", ref _ic3738[1211]);
while (true) {
if (!(Truthy(c_3739))) break;
if (Gt(GetC(c_3739, "_i", ref _ic3738[1212]), i_3735)) {
@ref_3737 = c_3739;
break;
}
c_3739 = GetC(c_3739, "nextSibling", ref _ic3738[1213]);
}
}
InvokeC(par_3733, "insertBefore", ref _mc3741[494], el_3734, @ref_3737);
return el_3734;
return default;
}, 3, "", true);
cloud_786 = Fn((V _arrowThis3750, int _argc3742, V k_3748, V @base_3749, V _a3746, V _a3747, V[] _rest3743) => {
MC[] _mc3765 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3748)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3749).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3765[495], Fn((V _arrowThis3764, int _argc3751, V _a3753, V _a3754, V _a3755, V _a3756, V[] _rest3752) => {
V x_3759 = default;
V y_3761 = default;
V r_3763 = default;
{ V _t3757 = ListOf(_a3753);
{ V _t3758 = GetIdx(_t3757, 0D);
x_3759 = _t3758; }
{ V _t3760 = GetIdx(_t3757, 1D);
y_3761 = _t3760; }
{ V _t3762 = GetIdx(_t3757, 2D);
r_3763 = _t3762; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3759).S("\" cy=\"").V(y_3761).S("\" r=\"").V(r_3763).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3765[496], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_791 = Arr();
nextI_792 = 0D;
alive_793 = Arr();
sp_798 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[188], _ln[188], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_739) - 58D)).S(")").End()))), hud_765);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[189], _ln[189], ((V)((-52D))), ((V)((-50D))), ((V)(104D)), ((V)(72D)), ((V)(24D)), ((V)("#ffffff")), ((V)(0.94)), ((V)("#4a1a73")), ((V)(2.5))), sp_798);
ARC_799 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_800 = (System.Math.PI * 36D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[190], _ln[190], ARC_799, ((V)("none")), ((V)("#ece6fa")), ((V)(9D)), ((V)("round"))), sp_798);
spArc_801 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[191], _ln[191], ARC_799, ((V)("none")), ((V)("#5cc87a")), ((V)(9D)), ((V)("round")), ((V)("0 999"))), sp_798);
spTx_802 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[192], _ln[192], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#4a1a73"))), sp_798);
SetC(spTx_802, "textContent", ((V)("0")), ref _ic3436[1214]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[193], _ln[193], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#8a6ab0")), ((V)(1D))), sp_798), "textContent", ((V)("KM/H")), ref _ic3436[1215]);
tierG_803 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[194], _ln[194], ((V)("translate(0 36)"))), sp_798);
tierR_804 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[195], _ln[195], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#bfe8ff")), ((V)("#4a1a73")), ((V)(2D))), tierG_803);
tierTx_805 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[196], _ln[196], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#4a1a73"))), tierG_803);
spK_806 = (-1D);
nStreak_808 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[197], _ln[197], ((V)("M0 0")), ((V)("#ffffff")), ((V)(3.2)), ((V)("round")), ((V)("none")), ((V)(0D))), speedL_764);
NLINES_809 = 0D;
lines_810 = Arr();
{
double i_3766 = 0;
i_3766 = 0D;
while (true) {
if (!((i_3766 < NLINES_809))) break;
PushC(lines_810, ref _mc3768[500], Lit(ref _sh[199], _ln[199], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[198], _ln[198], ((V)("#ffffff")), ((V)((NumTruthy((i_3766 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_764), ((V)((ToNum(InvokeC(GV("Math", ref _ic3436[1216]), "random", ref _mc3768[497])) * ToNum(W_738)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3436[1217]), "random", ref _mc3768[498])) * ToNum(H_739)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3436[1218]), "random", ref _mc3768[499])) * 0.8)))), ((i_3766 < 6D) ? V.True : V.False)));
i_3766++;
}
}
flash_811 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[200], _ln[200], ((V)((-10D))), ((V)((-10D))), Add(W_738, ((V)(20D))), Add(H_739, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_737);
AU_812 = V.Null;
me_816 = InvokeC(ctx_735, "creature", ref _mc3768[501], GetC(ctx_735, "playerKey", ref _ic3436[1219]), Lit(ref _sh[201], _ln[201], ((V)(58D))));
InvokeC(me_816, "depth", ref _mc3768[502], ((V)(0D)));
C0_817 = Arr(((V)(165D)), ((V)(135D)));
C1_818 = Arr(((V)(140D)), ((V)(132D)));
RIDE0_819 = Arr(((V)(213D)), ((V)(155D)));
RIDE1_820 = Arr(((V)(198D)), ((V)(152D)));
Z0_821 = 0.9;
tNow_822 = ((V)(0D));
friends_823 = V.Null;
pool_824 = V.Null;
dive_825 = V.Null;
WINGED_826 = (!(!(Truthy(((GetC(me_816, "I", ref _ic3436[1220]) is var _t3769 && !Truthy(_t3769) ? _t3769 : GetC(GetC(me_816, "I", ref _ic3436[1221]), "D", ref _ic3436[1222])) is var _t3770 && !Truthy(_t3770) ? _t3770 : GetC(GetC(GetC(me_816, "I", ref _ic3436[1223]), "D", ref _ic3436[1224]), "wing", ref _ic3436[1225]))))) ? V.True : V.False);
HUP_827 = Fn((V _arrowThis3778, int _argc3771, V q_3777, V _a3774, V _a3775, V _a3776, V[] _rest3772) => {
return (Truthy(WINGED_826) ? Lit(ref _sh[202], _ln[202], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3777) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3777) * 26D))))))) : Lit(ref _sh[203], _ln[203], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3777) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3777) * 13D) + 0.6))))))));
}, 1, "", true);
st_828 = Lit(ref _sh[204], _ln[204], ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_821)), ((V)(0D)), ((V)(ST0_56)), GetI(RIDE0_819, 0), GetI(RIDE0_819, 1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_829 = FnTup((V _arrowThis3788, int _argc3779, V s_3785, V l_3786, V h_3787, V _a3784, V[] _rest3780) => {
IC[] _ic3790 = _ic;
Tup p_3789 = default;
p_3789 = CallT(Wp_29, V.Undef, s_3785, l_3786, h_3787);
return new Tup(Add(GetC(st_828, "tx", ref _ic3790[1226]), ((V)((ToNum(GetC(st_828, "z", ref _ic3790[1227])) * ToNum(p_3789.Get(0)))))), Add(GetC(st_828, "ty", ref _ic3790[1228]), ((V)((ToNum(GetC(st_828, "z", ref _ic3790[1229])) * ToNum(p_3789.Get(1)))))));
return default;
}, 3, "", true);
pad_830 = V.Null;
drag_834 = V.Null;
api_835 = NewObj(15).Put("option", Fn((V _self3791, int _argc3792, V id_3798, V _a3795, V _a3796, V _a3797, V[] _rest3793) => {
MC[] _mc3800 = _mc;
if (_self3791.IsNullish) _self3791 = GlobalV;
look_740 = id_3798;
{
foreach (V _k3799 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_772, "keys", ref _mc3800[503])).V)) {
V i_3801 = default;
i_3801 = _k3799;
Call(dropChunk_788, V.Undef, i_3801);
}
}
Call(buildStatic_790, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3802, int _argc3803, V _a3805, V _a3806, V _a3807, V _a3808, V[] _rest3804) => {
MC[] _mc3811 = _mc;
IC[] _ic3809 = _ic;
if (_self3802.IsNullish) _self3802 = GlobalV;
look_740 = (GetC(GetC(ctx_735, "G", ref _ic3809[1230]), "_opt", ref _ic3809[1231]) is var _t3810 && Truthy(_t3810) ? _t3810 : look_740);
Call(reset_833, V.Undef);
SetC(st_828, "phase", ((V)("ride")), ref _ic3809[1232]);
SetC(st_828, "t0", tNow_822, ref _ic3809[1233]);
InvokeC(ctx_735, "hint", ref _mc3811[504], ((V)("")));
Call(padOn_831, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc3811[505]);
Call(windOn_813, V.Undef);
Call(GV("setTimeout", ref _ic3809[1236]), V.Undef, Fn((V _arrowThis3828, int _argc3822, V _a3824, V _a3825, V _a3826, V _a3827, V[] _rest3823) => {
MC[] _mc3830 = _mc;
IC[] _ic3829 = _ic;
return ((SEqS(GetC(st_828, "phase", ref _ic3829[1235]), "ride") ? V.True : V.False) is var _t3831 && !Truthy(_t3831) ? _t3831 : InvokeC(ctx_735, "toast", ref _mc3830[507], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_738) / 2D))), ((V)((ToNum(H_739) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self3832, int _argc3833, V p_3839, V _a3836, V _a3837, V _a3838, V[] _rest3834) => {
IC[] _ic3840 = _ic;
if (_self3832.IsNullish) _self3832 = GlobalV;
drag_834 = Lit(ref _sh[205], _ln[205], GetC(p_3839, "x", ref _ic3840[1237]), GetC(p_3839, "y", ref _ic3840[1238]), GetC(st_828, "tgt", ref _ic3840[1239]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self3841, int _argc3842, V p_3848, V _a3845, V _a3846, V _a3847, V[] _rest3843) => {
IC[] _ic3850 = _ic;
double d_3849 = 0;
if (_self3841.IsNullish) _self3841 = GlobalV;
if (!(Truthy(drag_834))) {
return default;
}
d_3849 = ((ToNum(GetC(p_3848, "x", ref _ic3850[1240])) - ToNum(GetC(drag_834, "x", ref _ic3850[1241]))) - (ToNum(GetC(p_3848, "y", ref _ic3850[1242])) - ToNum(GetC(drag_834, "y", ref _ic3850[1243]))));
if ((System.Math.Abs(d_3849) > 26D)) {
Call(lane_832, V.Undef, ((V)(((d_3849 > 0D) ? 1D : (-1D)))));
SetC(drag_834, "x", GetC(p_3848, "x", ref _ic3850[1244]), ref _ic3850[1245]);
SetC(drag_834, "y", GetC(p_3848, "y", ref _ic3850[1246]), ref _ic3850[1247]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self3851, int _argc3852, V _a3854, V _a3855, V _a3856, V _a3857, V[] _rest3853) => {
if (_self3851.IsNullish) _self3851 = GlobalV;
drag_834 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self3858, int _argc3859, V k_3865, V dn_3866, V _a3863, V _a3864, V[] _rest3860) => {
double d_3867 = 0;
if (_self3858.IsNullish) _self3858 = GlobalV;
d_3867 = ((((SEqS(k_3865, "ArrowUp") || SEqS(k_3865, "ArrowRight")) || SEqS(k_3865, "w")) || SEqS(k_3865, "d")) ? 1D : ((((SEqS(k_3865, "ArrowDown") || SEqS(k_3865, "ArrowLeft")) || SEqS(k_3865, "s")) || SEqS(k_3865, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_3867))) {
return default;
}
if (Truthy(dn_3866)) {
Call(lane_832, V.Undef, ((V)(d_3867)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis3874, int _argc3868, V _a3870, V _a3871, V _a3872, V _a3873, V[] _rest3869) => {
MC[] _mc3876 = _mc;
IC[] _ic3875 = _ic;
return Lit(ref _sh[206], _ln[206], GetC(st_828, "phase", ref _ic3875[1248]), ((V)(Round(ToNum(GetC(st_828, "s", ref _ic3875[1249]))))), ((V)(ToNum(InvokeC(GetC(st_828, "l", ref _ic3875[1250]), "toFixed", ref _mc3876[508], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_828, "v", ref _ic3875[1251]), "toFixed", ref _mc3876[509], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_828, "h", ref _ic3875[1252]))))), ((V)(Round(ToNum(GetC(st_828, "top", ref _ic3875[1253]))))), GetC(st_828, "boosts", ref _ic3875[1254]), GetC(st_828, "bonks", ref _ic3875[1255]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_822) - ToNum(GetC(st_828, "t0", ref _ic3875[1256]))) / 1000D))), "toFixed", ref _mc3876[510], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_828, "k", ref _ic3875[1257]), "toFixed", ref _mc3876[511], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_828, "lipV", ref _ic3875[1258]))))), ((V)(ToNum(InvokeC(GetC(st_828, "z", ref _ic3875[1259]), "toFixed", ref _mc3876[512], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self3877, int _argc3878, V k_3884, V _a3881, V _a3882, V _a3883, V[] _rest3879) => {
IC[] _ic3885 = _ic;
if (_self3877.IsNullish) _self3877 = GlobalV;
SetC(st_828, "bot", k_3884, ref _ic3885[1260]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self3886, int _argc3887, V v_3893, V _a3890, V _a3891, V _a3892, V[] _rest3888) => {
IC[] _ic3894 = _ic;
if (_self3886.IsNullish) _self3886 = GlobalV;
SetC(st_828, "v", v_3893, ref _ic3894[1261]);
SetC(st_828, "top", ((V)(Max(ToNum(GetC(st_828, "top", ref _ic3894[1262])), ToNum(v_3893)))), ref _ic3894[1263]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis3901, int _argc3895, V _a3897, V _a3898, V _a3899, V _a3900, V[] _rest3896) => {
MC[] _mc3912 = _mc;
return InvokeC(items_791, "map", ref _mc3912[514], FnTup((V _arrowThis3909, int _argc3902, V q_3908, V _a3905, V _a3906, V _a3907, V[] _rest3903) => {
MC[] _mc3911 = _mc;
IC[] _ic3910 = _ic;
return new Tup(GetC(q_3908, "t", ref _ic3910[1264]), ((V)(Round(ToNum(GetC(q_3908, "s", ref _ic3910[1265]))))), ((V)(ToNum(InvokeC(GetC(q_3908, "l", ref _ic3910[1266]), "toFixed", ref _mc3911[513], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis3919, int _argc3913, V _a3915, V _a3916, V _a3917, V _a3918, V[] _rest3914) => {
return look_740;
}, 0, "_look", true)).Put("_ff", Fn((V _self3920, int _argc3921, V sec_3927, V _a3924, V _a3925, V _a3926, V[] _rest3922) => {
MC[] _mc3933 = _mc;
IC[] _ic3930 = _ic;
double n_3928 = 0;
double tr_3929 = 0;
if (_self3920.IsNullish) _self3920 = GlobalV;
n_3928 = Round((ToNum(sec_3927) * 60D));
tr_3929 = (ToNum(tNow_822) - ToNum(GetC(st_828, "off", ref _ic3930[1267])));
{
double i_3931 = 0;
i_3931 = 0D;
while (true) {
if (!((i_3931 < n_3928))) break;
OpSetC(st_828, "off", 0, ((V)((1000D / 60D))), ref _ic3930[1268]);
InvokeC(api_835, "update", ref _mc3933[515], ((V)((1D / 60D))), ((V)(tr_3929)));
i_3931++;
}
}
return InvokeC(api_835, "_state", ref _mc3933[516]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self3934, int _argc3935, V s_3941, V _a3938, V _a3939, V _a3940, V[] _rest3936) => {
MC[] _mc3942 = _mc;
if (_self3934.IsNullish) _self3934 = GlobalV;
InvokeC(me_816, "play", ref _mc3942[517], ((V)((GeN(s_3941, 2D) ? "happy" : "idle"))));
if (Truthy(friends_823)) {
InvokeC(friends_823, "forEach", ref _mc3942[519], Fn((V _arrowThis3950, int _argc3943, V f_3949, V _a3946, V _a3947, V _a3948, V[] _rest3944) => {
MC[] _mc3952 = _mc;
IC[] _ic3951 = _ic;
return InvokeC(GetC(f_3949, "c", ref _ic3951[1269]), "play", ref _mc3952[518], ((V)((GeN(s_3941, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self3953, int _argc3954, V _a3956, V _a3957, V _a3958, V _a3959, V[] _rest3955) => {
if (_self3953.IsNullish) _self3953 = GlobalV;
Call(windOff_815, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self3960, int _argc3961, V dt_3967, V t_3968, V _a3965, V _a3966, V[] _rest3962) => {
MC[] _mc3983 = _mc;
IC[] _ic3972 = _ic;
V L_3969 = default;
V E_3970 = default;
V fast_3971 = default;
if (_self3960.IsNullish) _self3960 = GlobalV;
t_3968 = Add(t_3968, GetC(st_828, "off", ref _ic3972[1270]));
tNow_822 = t_3968;
L_3969 = GetK(LOOK_65, look_740);
E_3970 = Lit(ref _sh[207], _ln[207], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_828, "phase", ref _ic3972[1271]), "ride") || SEqS(GetC(st_828, "phase", ref _ic3972[1272]), "ramp"))) {
double w_3973 = 0;
double nn_3974 = 0;
double hh_3975 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_828, "s", ref _ic3972[1273])) / LEN_46))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_828, "bot", ref _ic3972[1274]))) {
Call(botSteer_836, V.Undef, t_3968);
}
if (Truthy(GetC(st_828, "key", ref _ic3972[1275]))) {
SetC(st_828, "tgt", Call(cl_18, V.Undef, Add(GetC(st_828, "tgt", ref _ic3972[1276]), ((V)(((ToNum(GetC(st_828, "key", ref _ic3972[1277])) * 2.4) * ToNum(dt_3967))))), ((V)((-LMAX_43))), ((V)(LMAX_43))), ref _ic3972[1278]);
}
w_3973 = ((GtN(GetC(st_828, "stun", ref _ic3972[1279]), 0D) ? 9D : 17D) * ToNum(GetC(L_3969, "steer", ref _ic3972[1280])));
nn_3974 = Max(1D, System.Math.Ceiling((ToNum(dt_3967) / 0.008)));
hh_3975 = (ToNum(dt_3967) / nn_3974);
{
double i_3976 = 0;
i_3976 = 0D;
while (true) {
if (!((i_3976 < nn_3974))) break;
SetC(st_828, "lv", Add((GetC(st_828, "lv", ref _ic3972[1281]) is var _t3978 && Truthy(_t3978) ? _t3978 : ((V)(0D))), ((V)(((((w_3973 * w_3973) * (ToNum(GetC(st_828, "tgt", ref _ic3972[1282])) - ToNum(GetC(st_828, "l", ref _ic3972[1283])))) - ((2D * w_3973) * ToNum((GetC(st_828, "lv", ref _ic3972[1284]) is var _t3979 && Truthy(_t3979) ? _t3979 : ((V)(0D)))))) * hh_3975)))), ref _ic3972[1285]);
OpSetC(st_828, "l", 0, ((V)((ToNum(GetC(st_828, "lv", ref _ic3972[1286])) * hh_3975))), ref _ic3972[1287]);
i_3976++;
}
}
SetC(st_828, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_828, "lv", ref _ic3972[1288])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic3972[1289]);
if (LtN(GetC(st_828, "s", ref _ic3972[1290]), SD0_55)) {
SetC(st_828, "v", ((V)(Min(14D, ToNum(Add(GetC(st_828, "v", ref _ic3972[1291]), ((V)((30D * ToNum(dt_3967))))))))), ref _ic3972[1292]);
} else {
if ((LtN(GetC(st_828, "v", ref _ic3972[1293]), (VB_38 + 8D)) && LtN(GetC(st_828, "s", ref _ic3972[1294]), 1000D))) {
SetC(st_828, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_828, "v", ref _ic3972[1295]), ((V)((34D * ToNum(dt_3967))))))))), ref _ic3972[1296]);
} else {
if (LtN(GetC(st_828, "v", ref _ic3972[1297]), VB_38)) {
SetC(st_828, "v", ((V)(Min(VB_38, ToNum(Add(GetC(st_828, "v", ref _ic3972[1298]), ((V)((14D * ToNum(dt_3967))))))))), ref _ic3972[1299]);
} else {
SetC(st_828, "v", ((V)(Max(VB_38, (ToNum(GetC(st_828, "v", ref _ic3972[1300])) - (DEC_42 * ToNum(dt_3967)))))), ref _ic3972[1301]);
}
}
}
if (GtN(GetC(st_828, "mud", ref _ic3972[1302]), 0D)) {
SetC(st_828, "v", ((V)(Max((VB_38 * 0.8), (ToNum(GetC(st_828, "v", ref _ic3972[1303])) - (24D * ToNum(dt_3967)))))), ref _ic3972[1304]);
OpSetC(st_828, "mud", 1, dt_3967, ref _ic3972[1305]);
}
SetC(st_828, "v", ((V)(Min(VMAX_41, ToNum(GetC(st_828, "v", ref _ic3972[1306]))))), ref _ic3972[1307]);
SetC(st_828, "top", ((V)(Max(ToNum(GetC(st_828, "top", ref _ic3972[1308])), ToNum(GetC(st_828, "v", ref _ic3972[1309]))))), ref _ic3972[1310]);
OpSetC(st_828, "s", 0, ((V)(((ToNum(Add(GetC(st_828, "v", ref _ic3972[1311]), ((V)((GtN((GetC(st_828, "nitro", ref _ic3972[1314]) is var _t3981 && Truthy(_t3981) ? _t3981 : ((V)(0D))), 0D) ? ((26D * ToNum((GetC(st_828, "nk", ref _ic3972[1312]) is var _t3980 && Truthy(_t3980) ? _t3980 : ((V)(1D))))) * Pow(ToNum(GetC(st_828, "nitro", ref _ic3972[1313])), 1.5)) : 0D))))) * KV_40) * ToNum(dt_3967)))), ref _ic3972[1315]);
SetC(st_828, "stun", ((V)(Max(0D, (ToNum(GetC(st_828, "stun", ref _ic3972[1316])) - ToNum(dt_3967))))), ref _ic3972[1317]);
SetC(st_828, "boostT", ((V)(Max(0D, (ToNum(GetC(st_828, "boostT", ref _ic3972[1318])) - ToNum(dt_3967))))), ref _ic3972[1319]);
SetC(st_828, "nitro", ((V)(Max(0D, (ToNum((GetC(st_828, "nitro", ref _ic3972[1320]) is var _t3982 && Truthy(_t3982) ? _t3982 : ((V)(0D)))) - ToNum(dt_3967))))), ref _ic3972[1321]);
SetC(st_828, "punch", ((V)(Max(0D, (ToNum(GetC(st_828, "punch", ref _ic3972[1322])) - (ToNum(dt_3967) * 2.5))))), ref _ic3972[1323]);
if ((SEqS(GetC(st_828, "phase", ref _ic3972[1324]), "ride") && (GtN(GetC(st_828, "ha", ref _ic3972[1325]), 0D) || GtN(GetC(st_828, "vh", ref _ic3972[1326]), 0D)))) {
OpSetC(st_828, "vh", 1, ((V)((GA_51 * ToNum(dt_3967)))), ref _ic3972[1327]);
OpSetC(st_828, "ha", 0, ((V)((ToNum(GetC(st_828, "vh", ref _ic3972[1328])) * ToNum(dt_3967)))), ref _ic3972[1329]);
if (LeN(GetC(st_828, "ha", ref _ic3972[1330]), 0D)) {
SetC(st_828, "ha", ((V)(0D)), ref _ic3972[1331]);
SetC(st_828, "vh", ((V)(0D)), ref _ic3972[1332]);
OpSetC(st_828, "v", 0, ((V)(2D)), ref _ic3972[1333]);
InvokeSpread(ctx_735, "burst", new ArrBuilder().Spread(Call(scr_829, V.Undef, GetC(st_828, "s", ref _ic3972[1334]), GetC(st_828, "l", ref _ic3972[1335]), Call(HS_61, V.Undef, GetC(st_828, "s", ref _ic3972[1336])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[208], _ln[208], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc3983[520]);
}
}
if ((GeN(GetC(st_828, "s", ref _ic3972[1337]), RS_47) && SEqS(GetC(st_828, "phase", ref _ic3972[1338]), "ride"))) {
Call(padOn_831, V.Undef, ((V)(0D)));
SetC(st_828, "phase", ((V)("ramp")), ref _ic3972[1339]);
SetC(st_828, "ha", ((V)(0D)), ref _ic3972[1340]);
SetC(st_828, "vh", ((V)(0D)), ref _ic3972[1341]);
}
SetC(st_828, "h", Add(Call(HS_61, V.Undef, GetC(st_828, "s", ref _ic3972[1342])), GetC(st_828, "ha", ref _ic3972[1343])), ref _ic3972[1344]);
if ((!(Truthy(GetC(st_828, "toldPool", ref _ic3972[1345]))) && GtN(GetC(st_828, "s", ref _ic3972[1346]), (RS_47 - 2140D)))) {
SetC(st_828, "toldPool", ((V)(1D)), ref _ic3972[1347]);
InvokeC(ctx_735, "toast", ref _mc3983[521], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_738) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_837, V.Undef);
if (GeN(GetC(st_828, "s", ref _ic3972[1348]), LEN_46)) {
Call(launch_838, V.Undef);
}
}
if (SEqS(GetC(st_828, "phase", ref _ic3972[1349]), "fly")) {
Tup p_3984 = default;
OpSetC(st_828, "s", 0, ((V)((ToNum(GetC(st_828, "vs", ref _ic3972[1350])) * ToNum(dt_3967)))), ref _ic3972[1351]);
OpSetC(st_828, "vh", 1, ((V)((GF_52 * ToNum(dt_3967)))), ref _ic3972[1352]);
OpSetC(st_828, "h", 0, ((V)((ToNum(GetC(st_828, "vh", ref _ic3972[1353])) * ToNum(dt_3967)))), ref _ic3972[1354]);
p_3984 = CallT(scr_829, V.Undef, GetC(st_828, "s", ref _ic3972[1355]), GetC(st_828, "l", ref _ic3972[1356]), GetC(st_828, "h", ref _ic3972[1357]));
if (((LtN(p_3984.Get(1), (-90D)) || ((ToNum(t_3968) - ToNum(GetC(st_828, "tf", ref _ic3972[1358]))) > 1300D)) && !(Truthy(GetC(st_828, "tr", ref _ic3972[1359]))))) {
Call(transition_839, V.Undef);
}
}
fast_3971 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_828, "v", ref _ic3972[1360])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_828, "phase", ref _ic3972[1361]), "ready")) {
E_3970 = Lit(ref _sh[209], _ln[209], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_3968) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_3968) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_3968) / 180D))))));
} else {
if ((SEqS(GetC(st_828, "phase", ref _ic3972[1362]), "ride") || SEqS(GetC(st_828, "phase", ref _ic3972[1363]), "ramp"))) {
V sw_3985 = default;
sw_3985 = (GetC(st_828, "steer", ref _ic3972[1364]) is var _t3986 && Truthy(_t3986) ? _t3986 : ((V)(0D)));
E_3970 = Lit(ref _sh[210], _ln[210], ((V)(1D)), ((V)(((60D + (ToNum(sw_3985) * 25D)) + (ToNum(fast_3971) * 70D)))), ((V)(((60D - (ToNum(sw_3985) * 25D)) + (ToNum(fast_3971) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_828, "v", ref _ic3972[1365])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_3971) * 0.5)))), ((V)((ToNum(fast_3971) * 0.35))), ((V)((((-ToNum(sw_3985)) * 13D) + ((FdLibm.Sin((ToNum(t_3968) / 37D)) * ToNum(fast_3971)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_828, "s", ref _ic3972[1366]), SD0_55)) {
Object_assign(E_3970, Lit(ref _sh[211], _ln[211], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_3968) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_3968) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_3968) / 90D)))))));
}
if ((GtN(GetC(st_828, "boostT", ref _ic3972[1367]), 0D) || GtN(GetC(st_828, "ha", ref _ic3972[1368]), 4D))) {
Object_assign(E_3970, Lit(ref _sh[212], _ln[212], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_828, "stun", ref _ic3972[1369]), 0D)) {
double u_3987 = 0;
u_3987 = (ToNum(GetC(st_828, "stun", ref _ic3972[1370])) / 0.6);
Object_assign(E_3970, Lit(ref _sh[213], _ln[213], ((V)(((FdLibm.Sin((ToNum(t_3968) / 40D)) * 12D) * u_3987))), ((V)((0.1 * u_3987))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_828, "mud", ref _ic3972[1371]), 0D)) {
Object_assign(E_3970, Lit(ref _sh[214], _ln[214], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_828, "phase", ref _ic3972[1372]), "fly")) {
double q_3988 = 0;
q_3988 = ((ToNum(t_3968) - ToNum(GetC(st_828, "tf", ref _ic3972[1373]))) / 1000D);
E_3970 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_827, V.Undef, ((V)(q_3988)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_3988 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_3988 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_828, "phase", ref _ic3972[1374]), "dive")) {
if (Truthy(dive_825)) {
InvokeC(dive_825, "update", ref _mc3983[522], dt_3967, t_3968);
}
return default;
}
if (SEqS(GetC(st_828, "phase", ref _ic3972[1375]), "pool")) {
InvokeC(pool_824, "update", ref _mc3983[523], dt_3967, t_3968);
return default;
}
InvokeC(me_816, "pose", ref _mc3983[524], E_3970);
SetC(st_828, "yaw", Call(lerp_19, V.Undef, GetC(st_828, "yaw", ref _ic3972[1376]), ((V)((58D + (SEqS(GetC(st_828, "phase", ref _ic3972[1378]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_828, "steer", ref _ic3972[1377]) is var _t3989 && Truthy(_t3989) ? _t3989 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3967)) * 6D)))))), ref _ic3972[1379]);
InvokeC(me_816, "yaw", ref _mc3983[525], GetC(st_828, "yaw", ref _ic3972[1380]));
Call(camera_846, V.Undef, dt_3967, t_3968);
Call(place_847, V.Undef, t_3968, dt_3967);
Call(hud__848, V.Undef, dt_3967, t_3968);
Call(windSet_814, V.Undef, GetC(st_828, "v", ref _ic3972[1381]), ((SEqS(GetC(st_828, "phase", ref _ic3972[1382]), "ride") || SEqS(GetC(st_828, "phase", ref _ic3972[1383]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_840 = V.Null;
NOAC_841 = (!(Truthy((GetC(GV("window", ref _ic3436[1384]), "AudioContext", ref _ic3436[1385]) is var _t3990 && Truthy(_t3990) ? _t3990 : GetC(GV("window", ref _ic3436[1386]), "webkitAudioContext", ref _ic3436[1387])))) ? V.True : V.False);
snd_842 = Fn((V _arrowThis3997, int _argc3991, V _a3993, V _a3994, V _a3995, V _a3996, V[] _rest3992) => {
MC[] _mc3999 = _mc;
IC[] _ic3998 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic3998[1388]), "getItem", ref _mc3999[526], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex4000) {
V e_4001 = default;
e_4001 = Caught(_ex4000);

}
try {
if (!(Truthy(AC2_840))) {
AC2_840 = New((GetC(GV("window", ref _ic3998[1389]), "AudioContext", ref _ic3998[1390]) is var _t4002 && Truthy(_t4002) ? _t4002 : GetC(GV("window", ref _ic3998[1391]), "webkitAudioContext", ref _ic3998[1392])));
}
if (SEqS(GetC(AC2_840, "state", ref _ic3998[1393]), "suspended")) {
InvokeC(AC2_840, "resume", ref _mc3999[527]);
}
} catch (System.Exception _ex4003) {
V e_4004 = default;
e_4004 = Caught(_ex4003);
return V.Null;
}
return AC2_840;
return default;
}, 0, "", true);
Call(reset_833, V.Undef);
Call(camera_846, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_847, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__848, V.Undef, ((V)(0D)), ((V)(0D)));
return api_835;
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
