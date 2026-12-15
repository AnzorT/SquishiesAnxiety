// house-draw.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_draw_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        static System.Text.RegularExpressions.Regex RX4;
        static System.Text.RegularExpressions.Regex RX5;
        static System.Text.RegularExpressions.Regex RX6;
        static System.Text.RegularExpressions.Regex RX7;
        static System.Text.RegularExpressions.Regex RX8;
        static System.Text.RegularExpressions.Regex RX9;
        static System.Text.RegularExpressions.Regex RX10;
        static System.Text.RegularExpressions.Regex RX11;
        static System.Text.RegularExpressions.Regex RX12;
        static System.Text.RegularExpressions.Regex RX13;
        static System.Text.RegularExpressions.Regex RX14;
        static System.Text.RegularExpressions.Regex RX15;
        static System.Text.RegularExpressions.Regex RX16;
        // r1 (house-draw.js:113), called directly
        static double H787(double v_716) { return (Round((v_716 * 10D)) / 10D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile(";base64,$", "");
RX1 = JsRegExp.Compile("^(Speakers|Club Audio)$", "");
RX2 = JsRegExp.Compile("Ceiling Light|Island Lighting|Bedroom Chandelier|Overhead Light", "");
RX3 = JsRegExp.Compile("washer|dryer|dry-cleaning", "i");
RX4 = JsRegExp.Compile("dartboard", "i");
RX5 = JsRegExp.Compile("^#", "");
RX6 = JsRegExp.Compile("arcade|pinball|pong|billiards|hockey|dance-mat|rhythm|game", "i");
RX7 = JsRegExp.Compile("\\bDJ\\b|decks|turntable|booth", "i");
RX8 = JsRegExp.Compile("shower", "i");
RX9 = JsRegExp.Compile("Greenery|Planter|Plant Beds|Houseplant", "i");
RX10 = JsRegExp.Compile("Clutter|Decor|Amenities|Bedroom Electronics|Reading Light|Prep Appliance|Beverage Maker", "");
RX11 = JsRegExp.Compile("Table|Counter|Cabinetry|Island|Nightstand|Bedside|Drawer Chest|Vanity|Desk|Media Rack|Shelving|Club Bar|Cart|Stump", "");
RX12 = JsRegExp.Compile("Storage", "");
RX13 = JsRegExp.Compile("<path [^>]*\\/>(?=<\\/svg>$)", "");
RX14 = JsRegExp.Compile("<\\/defs>((?:<path [^>]*\\/>){3})", "");
RX15 = JsRegExp.Compile("<\\/defs><path d=\"[^\"]*\" fill=\"([^\"]*)\"", "");
RX16 = JsRegExp.Compile("Doorway|Club Entrance|Entry & Divider", "");
_ic = NewIC(450);
_mc = NewMC(204);
_sh = new Shape[79];
_ln = new string[][] {
new string[] { "B", "F" },
new string[] { "MOV", "LIV", "KIT", "BTH", "BED", "YRD", "CLB", "BCH" },
new string[] { "living", "kitchen", "bathroom", "bedroom", "backyard", "dance", "movie", "beach" },
new string[] { "a" },
new string[] { "length" },
new string[] { "id", "reno", "rL", "n", "room", "lv", "price", "arch", "cols", "_z0" },
new string[] { "x", "z" },
new string[] { "x", "z" },
new string[] { "x", "z" },
new string[] { "x", "z", "h" },
new string[] { "x", "z" },
new string[] { "x", "z", "h" },
new string[] { "ci", "st", "txt", "ex", "rot" },
new string[] { "sauna", "shower", "watch", "snuggle", "feed", "nap", "sit", "dance", "snack", "cook", "bath", "wash", "lights", "ride", "play", "perform", "party", "swing", "splash", "dig", "bounce", "slide", "swim", "fish", "shell", "sun", "roast", "build", "surf", "treat" },
new string[] { "ic", "col", "low" },
new string[] { "ic", "col", "low" },
new string[] { "ic", "col", "low" },
new string[] { "ic", "col", "low" },
new string[] { "h", "c", "e", "f" },
new string[] { "kitchen", "bathroom", "bedroom", "dance", "backyard", "movie", "beach" },
new string[] { "living", "kitchen", "bathroom", "bedroom", "backyard", "dance", "movie", "beach", "style" },
new string[] { "living", "kitchen", "bathroom", "bedroom", "backyard", "dance", "movie", "beach", "style" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "sil", "lk", "lab", "c" },
new string[] { "bedroom", "kitchen", "living", "dance", "bathroom", "backyard", "movie", "beach" },
new string[] { "grass", "sand", "sea0", "sea1", "tr0", "tr1" },
new string[] { "grass", "sand", "sea0", "sea1", "tr0", "tr1" },
new string[] { "grass", "sand", "sea0", "sea1", "tr0", "tr1" },
new string[] { "sunny", "rainy", "snowy" },
new string[] { "grass", "sand", "sea0", "sea1", "tr0", "tr1" },
new string[] { "sunny", "rainy", "snowy" },
new string[] { "length" },
new string[] { "id", "v", "d", "b" },
new string[] { "length" },
new string[] { "id", "r", "v", "d", "b" },
new string[] { "shabby", "smoke", "fancy", "chimT", "sky0", "sky1", "sunOp", "cloud", "hill", "grass", "roof0", "roof1", "wall0", "wall1", "shingle", "eave", "label" },
new string[] { "id", "t", "d", "b" },
new string[] { "grass", "sand", "sea0", "sea1", "tr0", "tr1", "sunny", "rainy", "snowy", "sunOp", "waveOp", "glint", "cloud", "rain", "snow", "wTxt", "wCol", "wIc", "spk" },
new string[] { "grassHi", "grassD", "yard", "chim", "flowerOp", "vit" },
new string[] { "k" },
new string[] { "fac", "win", "lit", "on" },
new string[] { "mapHov" },
new string[] { "mapHov" },
new string[] { "id", "bg", "low", "lc", "name" },
new string[] { "id", "sil", "lx", "ly", "glow", "lkOp", "sc", "sbg", "planks", "locked", "lockTxt", "name", "here", "cur", "go", "hov", "unhov", "n", "badge", "nc", "ni", "faces", "more", "moreN" },
new string[] { "mx", "ml", "mapTiles", "mapO", "mapT", "mapOp", "mapFade" },
new string[] { "id", "x", "y", "ro", "r", "yh", "rh" },
new string[] { "id", "x", "y", "ro", "r", "x2", "r2", "ro2", "v", "d" },
new string[] { "chip", "chipTxt", "chipBg", "chipCol" },
new string[] { "chip", "chipTxt", "chipBg", "chipCol" },
new string[] { "chip", "chipTxt", "chipBg", "chipCol" },
new string[] { "chip", "chipTxt", "chipBg", "chipCol" },
new string[] { "chip", "chipTxt", "chipBg", "chipCol" },
new string[] { "planks", "clouds", "blueprint", "construction", "faded", "ruined" },
new string[] { "id", "t", "s" },
new string[] { "id", "x", "v", "d", "b" },
new string[] { "ls", "lockIc", "nameCol", "lvTxt", "puffs", "wisps", "crk", "web", "brdT", "brdL", "brdP", "brd2T", "brd2W", "rub", "dust", "lkT", "signT", "coneT", "clipId", "clipUrl", "tx", "tw", "ty1", "ty2", "tr1", "tr2", "bpSk", "bpDim" },
new string[] { "s", "e", "b" },
new string[] { "home", "bb" },
new string[] { "src", "srcF", "whole", "bb", "tb", "top", "players", "fog", "vac", "screen" },
new string[] { "src", "bb", "home" },
new string[] { "bb", "vb", "gids", "back", "part", "front", "glow", "face", "shadow", "contact", "foot", "grads" },
new string[] { "url" },
new string[] { "bg", "layers" },
new string[] { "wall", "wallS", "board", "floor", "ceil", "fence", "fenceR", "fW", "fWR", "ceilRoom", "ceilBase", "ceilTrim", "wallOne", "wallOneR", "wallOneFull", "wallRnd", "floorRoom", "ylRoom", "win19", "src", "wallL", "wallR", "wallRoom", "fH" },
new string[] { "id", "x", "y", "w", "h", "ax", "ay", "src" },
new string[] { "season" },
new string[] { "defs", "body", "props", "shells", "fish", "board", "rod" },
new string[] { "cur", "mapHov", "mapGo", "mapIn" },
new string[] { "b0" },
new string[] { "P" },
new string[] { "X", "props", "state", "cs", "_nat", "lvl", "isOpen", "seasonNow", "shellOf", "lowest", "lockVals" },
new string[] { "init", "geo", "variant", "vac", "render", "shell", "tex", "beach", "map", "piece" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic496 = _ic;
V RCSV_9 = default;
V RMAP_10 = default;
V SLOTCAT_11 = default;
V roleOf_12 = default;
V CEILS_13 = default;
V catOf_14 = default;
V BIGR_15 = default;
V edgeR_16 = default;
V X_17 = default;
V RD_18 = default;
V sh_19 = default;
V uri_20 = default;
V b64_21 = default;
V geo0_22 = default;
V reg_23 = default;
V r1_24 = default;
V IC_25 = default;
V NEED_26 = default;
V FIX_27 = default;
V RLAB_28 = default;
V RDOT_29 = default;
V FISHB_30 = default;
V BOARDH_31 = default;
V RODH_32 = default;
V MAPB_33 = default;
V SEASON_34 = default;
V MAPGRASS_35 = default;
V MAPROAD_36 = default;
V MAPDEAD_37 = default;
V MTB_38 = default;
V MTF_39 = default;
V MBU_40 = default;
V natSS_41 = default;
V n1_42 = default;
V natSkel_43 = default;
V natE_44 = default;
V natTree_45 = default;
V natBush_46 = default;
V natMap_47 = default;
V WIC_48 = default;
V rnd_49 = default;
V RAIN_50 = default;
V SNOW_51 = default;
V SPK_52 = default;
V mp_53 = default;
V plain_54 = default;
uri_20 = Fn((V _self55, int _argc56, V u_62, V _a59, V _a60, V _a61, V[] _rest57) => {
MC[] _mc66 = _mc;
IC[] _ic67 = _ic;
V i_63 = default;
V head_64 = default;
V body_65 = default;
if ((!(Truthy(u_62)) || !string.Equals(Typeof(u_62), "string"))) {
return ((V)(""));
}
if (SEqS(u_62, "data:image/gif;base64,R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==")) {
return ((V)(""));
}
if (!SEqN(InvokeC(u_62, "indexOf", ref _mc66[0], ((V)("data:image/svg+xml"))), 0D)) {
return u_62;
}
i_63 = InvokeC(u_62, "indexOf", ref _mc66[1], ((V)(",")));
head_64 = InvokeC(u_62, "slice", ref _mc66[2], ((V)(0D)), Add(i_63, ((V)(1D))));
body_65 = InvokeC(u_62, "slice", ref _mc66[3], Add(i_63, ((V)(1D))));
return (Truthy(InvokeC(NewRegExp(RX0, ";base64,$", ""), "test", ref _mc66[4], head_64)) ? Call(b64_21, V.Undef, body_65) : Call(GV("decodeURIComponent", ref _ic67[0]), V.Undef, body_65));
return default;
}, 1, "uri", false);
b64_21 = Fn((V _self68, int _argc69, V s_75, V _a72, V _a73, V _a74, V[] _rest70) => {
MC[] _mc87 = _mc;
IC[] _ic88 = _ic;
V A_76 = default;
V bytes_77 = default;
V buf_78 = default;
V bits_79 = default;
V i_80 = default;
V v_81 = default;
V @out_82 = default;
V j_83 = default;
V b_84 = default;
V cp_85 = default;
A_76 = ((V)("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"));
bytes_77 = Arr();
buf_78 = ((V)(0D));
bits_79 = ((V)(0D));
{
i_80 = ((V)(0D));
while (true) {
if (!(Lt(i_80, GetLen(s_75)))) break;
v_81 = InvokeC(A_76, "indexOf", ref _mc87[5], GetK(s_75, i_80));
if (LtN(v_81, 0D)) {
goto _cont86;
}
buf_78 = ((V)(((double)(ToInt32(((double)(ToInt32(ToNum(buf_78)) << (int)(ToUint32(6D) & 31)))) | ToInt32(ToNum(v_81))))));
bits_79 = Add(bits_79, ((V)(6D)));
if (GeN(bits_79, 8D)) {
bits_79 = ((V)((ToNum(bits_79) - 8D)));
PushC(bytes_77, ref _mc87[6], ((V)(((double)(ToInt32(((double)(ToInt32(ToNum(buf_78)) >> (int)(ToUint32(ToNum(bits_79)) & 31)))) & ToInt32(255D))))));
}
_cont86: ;
PostInc(ref i_80, 1D);
}
}
@out_82 = ((V)(""));
j_83 = ((V)(0D));
while (Lt(j_83, GetLen(bytes_77))) {
b_84 = GetIdx(bytes_77, PostInc(ref j_83, 1D));
if (LtN(b_84, 128D)) {
cp_85 = b_84;
} else {
if (LtN(b_84, 224D)) {
cp_85 = ((V)(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(b_84)) & ToInt32(31D)))) << (int)(ToUint32(6D) & 31)))) | ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_77, PostInc(ref j_83, 1D)))) & ToInt32(63D))))))));
} else {
if (LtN(b_84, 240D)) {
cp_85 = ((V)(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(b_84)) & ToInt32(15D)))) << (int)(ToUint32(12D) & 31)))) | ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_77, PostInc(ref j_83, 1D)))) & ToInt32(63D)))) << (int)(ToUint32(6D) & 31))))))) | ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_77, PostInc(ref j_83, 1D)))) & ToInt32(63D))))))));
} else {
cp_85 = ((V)(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(b_84)) & ToInt32(7D)))) << (int)(ToUint32(18D) & 31)))) | ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_77, PostInc(ref j_83, 1D)))) & ToInt32(63D)))) << (int)(ToUint32(12D) & 31))))))) | ToInt32(((double)(ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_77, PostInc(ref j_83, 1D)))) & ToInt32(63D)))) << (int)(ToUint32(6D) & 31))))))) | ToInt32(((double)(ToInt32(ToNum(GetIdx(bytes_77, PostInc(ref j_83, 1D)))) & ToInt32(63D))))))));
}
}
}
@out_82 = Add(@out_82, InvokeC(GV("String", ref _ic88[1]), "fromCodePoint", ref _mc87[7], cp_85));
}
return @out_82;
return default;
}, 1, "b64", false);
reg_23 = Fn((V _self89, int _argc90, V id_96, V _a93, V _a94, V _a95, V[] _rest91) => {
MC[] _mc101 = _mc;
IC[] _ic100 = _ic;
V s_97 = default;
V e_98 = default;
V b_99 = default;
if (Truthy(GetK(GetC(X_17, "CAT", ref _ic100[2]), ((V)(JsStrBuf.Begin().S("R:").V(id_96).End()))))) {
return GetK(GetC(X_17, "CAT", ref _ic100[3]), ((V)(JsStrBuf.Begin().S("R:").V(id_96).End())));
}
s_97 = GetC(GetC(X_17, "RM", ref _ic100[4]), "s", ref _ic100[5]);
e_98 = GetC(GetC(X_17, "RM", ref _ic100[6]), "e", ref _ic100[7]);
b_99 = GetC(X_17, "BIG", ref _ic100[8]);
if (Truthy(geo0_22)) {
SetC(GetC(X_17, "RM", ref _ic100[10]), "s", GetC(geo0_22, "s", ref _ic100[9]), ref _ic100[11]);
SetC(GetC(X_17, "RM", ref _ic100[13]), "e", GetC(geo0_22, "e", ref _ic100[12]), ref _ic100[14]);
SetC(X_17, "BIG", GetC(geo0_22, "b", ref _ic100[15]), ref _ic100[16]);
}
try {
return InvokeC(sh_19, "rnReg", ref _mc101[8], id_96);
} finally {
SetC(GetC(X_17, "RM", ref _ic100[17]), "s", s_97, ref _ic100[18]);
SetC(GetC(X_17, "RM", ref _ic100[19]), "e", e_98, ref _ic100[20]);
SetC(X_17, "BIG", b_99, ref _ic100[21]);
}
return default;
}, 1, "reg", false);
natSkel_43 = Fn((V _self102, int _argc103, V i_109, V _a106, V _a107, V _a108, V[] _rest104) => {
V L_110 = default;
V grow_111 = default;
L_110 = Arr();
grow_111 = Fn((V _arrowThis125, int _argc112, V x_118, V y_119, V a_120, V len_121, V[] _rest113) => {
MC[] _mc129 = _mc;
V ex_126 = default;
double ey_127 = 0;
double n_128 = 0;
V w_122 = default;
V d_123 = default;
V k_124 = default;
w_122 = (_argc112 > 4 ? _rest113[0] : V.Undef);
d_123 = (_argc112 > 5 ? _rest113[1] : V.Undef);
k_124 = (_argc112 > 6 ? _rest113[2] : V.Undef);
ex_126 = Add(x_118, ((V)((FdLibm.Sin(ToNum(a_120)) * ToNum(len_121)))));
ey_127 = (ToNum(y_119) - (FdLibm.Cos(ToNum(a_120)) * ToNum(len_121)));
PushC(L_110, ref _mc129[9], Arr(x_118, y_119, ex_126, ((V)(ey_127)), w_122, d_123));
if (GeN(d_123, 3D)) {
return default;
}
n_128 = (SEqN(d_123, 0D) ? 3D : (2D + (LtN(Call(rnd_49, V.Undef, Add(((V)((ToNum(i_109) * 50D))), k_124), ((V)(81D))), 0.5) ? 1D : 0D)));
{
double j_130 = 0;
j_130 = 0D;
while (true) {
if (!((j_130 < n_128))) break;
double sp_132 = 0;
sp_132 = (((j_130 - ((n_128 - 1D) / 2D)) * (SEqN(d_123, 0D) ? 0.62 : 0.55)) + ((ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_109) * 50D) + (ToNum(k_124) * 7D)) + j_130))), ((V)(82D)))) - 0.5) * 0.35));
Call(grow_111, V.Undef, ex_126, ((V)(ey_127)), Add(a_120, ((V)(sp_132))), ((V)((ToNum(len_121) * (0.72 + (ToNum(Call(rnd_49, V.Undef, Add(Add(((V)((ToNum(i_109) * 50D))), k_124), ((V)(j_130))), ((V)(83D)))) * 0.12))))), ((V)((ToNum(w_122) * 0.62))), Add(d_123, ((V)(1D))), ((V)((((ToNum(k_124) * 4D) + j_130) + 1D))));
j_130++;
}
}
return default;
}, 7, "", true);
Call(grow_111, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(((ToNum(Call(rnd_49, V.Undef, i_109, ((V)(84D)))) - 0.5) * 0.12))), ((V)(16D)), ((V)(4.6)), ((V)(0D)), ((V)(1D)));
return L_110;
return default;
}, 1, "natSkel", false);
natTree_45 = Fn((V _self133, int _argc134, V i_140, V x_141, V y_142, V s_143, V[] _rest135) => {
MC[] _mc159 = _mc;
IC[] _ic245 = _ic;
V L_147 = default;
V leaf_148 = default;
V bark_149 = default;
V barkHi_150 = default;
JsStrBuf o_151 = null;
JsStrBuf lb_152 = null;
JsStrBuf lh_153 = null;
V ends_154 = default;
double cx_155 = 0;
double cy_156 = 0;
V CL_157 = default;
V show_158 = default;
V v_144 = default;
V mx_145 = default;
V mix_146 = default;
v_144 = (_argc134 > 4 ? _rest135[0] : V.Undef);
mx_145 = (_argc134 > 5 ? _rest135[1] : V.Undef);
mix_146 = (_argc134 > 6 ? _rest135[2] : V.Undef);
L_147 = Call(natSkel_43, V.Undef, i_140);
leaf_148 = Call(natSS_41, V.Undef, ((V)(0.06)), ((V)(0.85)), v_144);
bark_149 = Call(mix_146, V.Undef, ((V)("#5d5650")), ((V)("#6b4a2e")), v_144);
barkHi_150 = Call(mix_146, V.Undef, ((V)("#8a8278")), ((V)("#a07a52")), v_144);
o_151 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_141).S(" ").V(y_142).S(") scale(").V(s_143).S(")\"><ellipse cx=\"7\" cy=\"23\" rx=\"").V(Call(n1_42, V.Undef, ((V)((10D + (12D * ToNum(leaf_148))))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((3D + (2.4 * ToNum(leaf_148))))))).S("\" fill=\"#16200c\" opacity=\"").V(InvokeC(((V)((0.22 + (0.2 * ToNum(leaf_148))))), "toFixed", ref _mc159[10], ((V)(2D)))).S("\" filter=\"url(#mpNatBlur)\"/>").End());
lb_152 = new JsStrBuf("");
lh_153 = new JsStrBuf("");
InvokeC(L_147, "forEach", ref _mc159[11], Fn((V _arrowThis177, int _argc160, V _a162, V _a163, V _a164, V _a165, V[] _rest161) => {
V x0_168 = default;
V y0_170 = default;
V x1_172 = default;
V y1_174 = default;
V w_176 = default;
{ V _t166 = ListOf(_a162);
{ V _t167 = GetIdx(_t166, 0D);
x0_168 = _t167; }
{ V _t169 = GetIdx(_t166, 1D);
y0_170 = _t169; }
{ V _t171 = GetIdx(_t166, 2D);
x1_172 = _t171; }
{ V _t173 = GetIdx(_t166, 3D);
y1_174 = _t173; }
{ V _t175 = GetIdx(_t166, 4D);
w_176 = _t175; }
}
lb_152.S("<path d=\"M").V(Call(n1_42, V.Undef, x0_168)).S(" ").V(Call(n1_42, V.Undef, y0_170)).S("L").V(Call(n1_42, V.Undef, x1_172)).S(" ").V(Call(n1_42, V.Undef, y1_174)).S("\" stroke-width=\"").V(Call(n1_42, V.Undef, w_176)).S("\"/>");
lh_153.S("M").V(Call(n1_42, V.Undef, ((V)((ToNum(x0_168) - (ToNum(w_176) * 0.25)))))).S(" ").V(Call(n1_42, V.Undef, y0_170)).S("L").V(Call(n1_42, V.Undef, ((V)((ToNum(x1_172) - (ToNum(w_176) * 0.2)))))).S(" ").V(Call(n1_42, V.Undef, y1_174));
return default;
}, 1, "", true));
o_151.S("<g stroke=\"").V(Call(mix_146, V.Undef, bark_149, ((V)("#000000")), ((V)(0.35)))).S("\" stroke-linecap=\"round\" fill=\"none\" transform=\"translate(0.5 0.3)\">").S(lb_152.Str).S("</g><g stroke=\"").V(bark_149).S("\" stroke-linecap=\"round\" fill=\"none\">").S(lb_152.Str).S("</g><path d=\"").S(lh_153.Str).S("\" stroke=\"").V(barkHi_150).S("\" stroke-width=\"0.6\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.8\"/>").S("<path d=\"M-2.6 22q-3 0.2 -5.4 -0.8M2.6 22q3 0.3 5.6 -0.6M0 22q0.6 0.8 1.6 1.4\" stroke=\"").V(bark_149).S("\" stroke-width=\"1.5\" stroke-linecap=\"round\" fill=\"none\"/>");
ends_154 = InvokeC(L_147, "filter", ref _mc159[12], Fn((V _arrowThis185, int _argc178, V q_184, V _a181, V _a182, V _a183, V[] _rest179) => {
return (GeN(GetI(q_184, 5), 2D) ? V.True : V.False);
}, 1, "", true));
cx_155 = (ToNum(InvokeC(ends_154, "reduce", ref _mc159[13], Fn((V _arrowThis194, int _argc186, V a_192, V q_193, V _a190, V _a191, V[] _rest187) => {
return Add(a_192, GetI(q_193, 2));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(ends_154)));
cy_156 = (ToNum(InvokeC(ends_154, "reduce", ref _mc159[14], Fn((V _arrowThis203, int _argc195, V a_201, V q_202, V _a199, V _a200, V[] _rest196) => {
return Add(a_201, GetI(q_202, 3));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(ends_154)));
CL_157 = Arr();
InvokeC(ends_154, "forEach", ref _mc159[16], Fn((V _arrowThis212, int _argc204, V q_210, V j_211, V _a208, V _a209, V[] _rest205) => {
MC[] _mc222 = _mc;
double nn_213 = 0;
nn_213 = (SEqN(GetI(q_210, 5), 3D) ? 19D : 9D);
{
double k_214 = 0;
k_214 = 0D;
while (true) {
if (!((k_214 < nn_213))) break;
V r_216 = default;
double a_217 = 0;
double d_218 = 0;
V px_219 = default;
V py_220 = default;
double lit_221 = 0;
r_216 = Call(rnd_49, V.Undef, ((V)((((ToNum(i_140) * 900D) + (ToNum(j_211) * 40D)) + k_214))), ((V)(91D)));
a_217 = (ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_140) * 900D) + (ToNum(j_211) * 40D)) + k_214))), ((V)(92D)))) * 6.283);
d_218 = ((SEqN(GetI(q_210, 5), 3D) ? 5.8 : 4.4) * System.Math.Sqrt(ToNum(r_216)));
px_219 = Add(GetI(q_210, 2), ((V)(((FdLibm.Cos(a_217) * d_218) * 1.2))));
py_220 = Add(GetI(q_210, 3), ((V)(((FdLibm.Sin(a_217) * d_218) * 0.9))));
lit_221 = Max(0D, Min(1D, (((0.52 - ((ToNum(px_219) - cx_155) * 0.014)) - ((ToNum(py_220) - cy_156) * 0.024)) + ((ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_140) * 900D) + (ToNum(j_211) * 40D)) + k_214))), ((V)(93D)))) - 0.5) * 0.4))));
PushC(CL_157, ref _mc222[15], Arr(px_219, py_220, ((V)((1.9 + (ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_140) * 900D) + (ToNum(j_211) * 40D)) + k_214))), ((V)(94D)))) * 1.5)))), ((V)((ToNum(Call(rnd_49, V.Undef, ((V)((((ToNum(i_140) * 900D) + (ToNum(j_211) * 40D)) + k_214))), ((V)(95D)))) * 3.14))), ((V)(lit_221)), Call(rnd_49, V.Undef, ((V)((((ToNum(i_140) * 900D) + (ToNum(j_211) * 40D)) + k_214))), ((V)(96D)))));
k_214++;
}
}
return default;
}, 2, "", true));
show_158 = InvokeC(InvokeC(CL_157, "filter", ref _mc159[17], Fn((V _arrowThis239, int _argc232, V c_238, V _a235, V _a236, V _a237, V[] _rest233) => {
return (LtN(GetI(c_238, 5), ((ToNum(leaf_148) * 1.02) + 0.02)) ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc159[18], Fn((V _arrowThis231, int _argc223, V p2_229, V q2_230, V _a227, V _a228, V[] _rest224) => {
return ((V)((ToNum(GetI(p2_229, 4)) - ToNum(GetI(q2_230, 4)))));
}, 2, "", true));
if (Truthy(GetLen(show_158))) {
V T_240 = default;
V P_241 = default;
JsStrBuf ms_242 = null;
JsStrBuf hi_243 = null;
V fa_244 = default;
T_240 = Arr(Call(mix_146, V.Undef, GetC(mx_145, "tr1", ref _ic245[22]), ((V)("#0e1a08")), ((V)(0.38))), Call(mix_146, V.Undef, GetC(mx_145, "tr1", ref _ic245[23]), ((V)("#0e1a08")), ((V)(0.12))), Call(mix_146, V.Undef, GetC(mx_145, "tr1", ref _ic245[24]), GetC(mx_145, "tr0", ref _ic245[25]), ((V)(0.38))), Call(mix_146, V.Undef, GetC(mx_145, "tr0", ref _ic245[26]), GetC(mx_145, "tr1", ref _ic245[27]), ((V)(0.3))), Call(mix_146, V.Undef, GetC(mx_145, "tr0", ref _ic245[28]), ((V)("#fff4c0")), ((V)(0.12))));
P_241 = Arr(((V)("")), ((V)("")), ((V)("")), ((V)("")), ((V)("")));
ms_242 = new JsStrBuf("");
InvokeC(ends_154, "forEach", ref _mc159[19], Fn((V _arrowThis253, int _argc246, V q_252, V _a249, V _a250, V _a251, V[] _rest247) => {
ms_242.V(Call(natE_44, V.Undef, Add(GetI(q_252, 2), ((V)(0.6))), Add(GetI(q_252, 3), ((V)(0.8))), ((V)(((SEqN(GetI(q_252, 5), 3D) ? 5.6 : 4.4) * ToNum(leaf_148)))), ((V)(((SEqN(GetI(q_252, 5), 3D) ? 4.6 : 3.6) * ToNum(leaf_148)))), ((V)(0D))));
return default;
}, 1, "", true));
InvokeC(show_158, "forEach", ref _mc159[20], Fn((V _arrowThis261, int _argc254, V c_260, V _a257, V _a258, V _a259, V[] _rest255) => {
double k_262 = 0;
k_262 = Min(4D, System.Math.Floor((ToNum(GetI(c_260, 4)) * 5D)));
OpSetK(P_241, ((V)(k_262)), 0, Call(natE_44, V.Undef, GetI(c_260, 0), GetI(c_260, 1), GetI(c_260, 2), ((V)((ToNum(GetI(c_260, 2)) * 0.72))), GetI(c_260, 3)));
return default;
}, 1, "", true));
hi_243 = new JsStrBuf("");
InvokeC(InvokeC(show_158, "filter", ref _mc159[21], Fn((V _arrowThis278, int _argc271, V c_277, V _a274, V _a275, V _a276, V[] _rest272) => {
return (GtN(GetI(c_277, 4), 0.72) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc159[22], Fn((V _arrowThis270, int _argc263, V c_269, V _a266, V _a267, V _a268, V[] _rest264) => {
hi_243.V(Call(natE_44, V.Undef, ((V)((ToNum(GetI(c_269, 0)) - 0.4))), ((V)((ToNum(GetI(c_269, 1)) - 0.4))), ((V)((ToNum(GetI(c_269, 2)) * 0.4))), ((V)((ToNum(GetI(c_269, 2)) * 0.26))), GetI(c_269, 3)));
return default;
}, 1, "", true));
o_151.S("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"-1.2 0 20;1.2 0 20;-1.2 0 20\" dur=\"").V(InvokeC(((V)((4.8 + (ToNum(i_140) * 0.7)))), "toFixed", ref _mc159[23], ((V)(1D)))).S("s\" repeatCount=\"indefinite\" calcMode=\"spline\" keySplines=\"0.45 0 0.55 1;0.45 0 0.55 1\"/>").S("<ellipse cx=\"").V(Call(n1_42, V.Undef, ((V)((cx_155 + 2D))))).S("\" cy=\"").V(Call(n1_42, V.Undef, ((V)((cy_156 + 6D))))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((12D * ToNum(leaf_148)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((6D * ToNum(leaf_148)))))).S("\" fill=\"#0e1a08\" opacity=\"").V(InvokeC(((V)((0.3 * ToNum(leaf_148)))), "toFixed", ref _mc159[24], ((V)(2D)))).S("\" filter=\"url(#mpNatBlur)\"/>").S("<path d=\"").S(ms_242.Str).S("\" fill=\"").V(Call(mix_146, V.Undef, GetC(mx_145, "tr1", ref _ic245[29]), ((V)("#0e1a08")), ((V)(0.45)))).S("\" opacity=\"").V(InvokeC(((V)((0.9 * ToNum(leaf_148)))), "toFixed", ref _mc159[25], ((V)(2D)))).S("\"/>").V(InvokeC(InvokeC(P_241, "map", ref _mc159[26], Fn((V _arrowThis287, int _argc279, V d_285, V k_286, V _a283, V _a284, V[] _rest280) => {
return ((V)((Truthy(d_285) ? JsStrBuf.Begin().S("<path d=\"").V(d_285).S("\" fill=\"").V(GetK(T_240, k_286)).S("\"/>").End() : "")));
}, 2, "", true)), "join", ref _mc159[27], ((V)("")))).S((((hi_243.Str).Length != 0) ? string.Concat("<path d=\"", hi_243.Str, "\" fill=\"#fffbe0\" opacity=\"0.28\"/>") : ""));
fa_244 = Call(natSS_41, V.Undef, ((V)(0.75)), ((V)(1D)), v_144);
if (GtN(fa_244, 0.01)) {
JsStrBuf fr_288 = null;
fr_288 = JsStrBuf.Local("");
{
double k_289 = 0;
k_289 = 0D;
while (true) {
if (!((k_289 < 7D))) break;
V c_291 = default;
c_291 = GetIdx(show_158, System.Math.Floor((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_140) * 31D) + k_289))), ((V)(97D)))) * ToNum(GetLen(show_158)))));
if (Truthy((c_291 is var _t292 && !Truthy(_t292) ? _t292 : (GtN(GetI(c_291, 4), 0.35) ? V.True : V.False)))) {
fr_288.V(Call(natE_44, V.Undef, GetI(c_291, 0), ((V)((ToNum(GetI(c_291, 1)) - 0.4))), ((V)(0.9)), ((V)(0.9)), ((V)(0D))));
}
k_289++;
}
}
o_151.S("<path d=\"").S(fr_288.Str).S("\" fill=\"").S((NumTruthy((ToNum(i_140) % 2D)) ? "#f4b4c8" : "#c8282e")).S("\" opacity=\"").V(InvokeC(((V)((0.9 * ToNum(fa_244)))), "toFixed", ref _mc159[28], ((V)(2D)))).S("\"/>");
}
o_151.S("</g>");
}
if (LtN(leaf_148, 0.5)) {
o_151.S("<g opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.9;0.9;0\" dur=\"").V(Add(((V)(6D)), i_140)).S("s\" repeatCount=\"indefinite\"/><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;6 30\" dur=\"").V(Add(((V)(6D)), i_140)).S("s\" repeatCount=\"indefinite\"/><path d=\"").V(Call(natE_44, V.Undef, ((V)((-8D))), ((V)((-4D))), ((V)(1.4)), ((V)(0.8)), ((V)(0.6)))).S("\" fill=\"#8a6a3a\"/></g>");
}
return ((V)(string.Concat(o_151.Str, "</g>")));
return default;
}, 7, "natTree", false);
natBush_46 = Fn((V _self293, int _argc294, V i_300, V x_301, V y_302, V rx_303, V[] _rest295) => {
MC[] _mc319 = _mc;
IC[] _ic318 = _ic;
V leaf_308 = default;
V tw_309 = default;
JsStrBuf o_310 = null;
JsStrBuf tws_311 = null;
V T_312 = default;
V P_313 = default;
V ry_304 = default;
V v_305 = default;
V mx_306 = default;
V mix_307 = default;
ry_304 = (_argc294 > 4 ? _rest295[0] : V.Undef);
v_305 = (_argc294 > 5 ? _rest295[1] : V.Undef);
mx_306 = (_argc294 > 6 ? _rest295[2] : V.Undef);
mix_307 = (_argc294 > 7 ? _rest295[3] : V.Undef);
leaf_308 = Call(natSS_41, V.Undef, ((V)(0.08)), ((V)(0.8)), v_305);
tw_309 = Call(mix_307, V.Undef, ((V)("#5d5650")), ((V)("#5a4128")), v_305);
o_310 = JsStrBuf.Local(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(n1_42, V.Undef, Add(x_301, ((V)(3D))))).S("\" cy=\"").V(Call(n1_42, V.Undef, Add(y_302, ((V)((ToNum(ry_304) * 0.8)))))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((ToNum(rx_303) * 1.1))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((ToNum(ry_304) * 0.45))))).S("\" fill=\"#16200c\" opacity=\"0.3\" filter=\"url(#mpNatBlur)\"/>").End());
tws_311 = JsStrBuf.Local("");
{
double k_314 = 0;
k_314 = 0D;
while (true) {
if (!((k_314 < 9D))) break;
double a_316 = 0;
double l_317 = 0;
a_316 = (((-1.2) + (k_314 * 0.3)) + ((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 20D) + k_314))), ((V)(101D)))) - 0.5) * 0.2));
l_317 = (ToNum(ry_304) * (1D + (ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 20D) + k_314))), ((V)(102D)))) * 0.5)));
tws_311.S("M").V(Call(n1_42, V.Undef, Add(x_301, ((V)((((k_314 - 4D) * ToNum(rx_303)) * 0.08)))))).S(" ").V(Call(n1_42, V.Undef, Add(y_302, ((V)((ToNum(ry_304) * 0.6)))))).S("l").V(Call(n1_42, V.Undef, ((V)(((FdLibm.Sin(a_316) * l_317) * 1.3))))).S(" ").V(Call(n1_42, V.Undef, ((V)(((-FdLibm.Cos(a_316)) * l_317)))));
k_314++;
}
}
o_310.S("<path d=\"").S(tws_311.Str).S("\" stroke=\"").V(tw_309).S("\" stroke-width=\"0.9\" stroke-linecap=\"round\" fill=\"none\"/>");
T_312 = Arr(Call(mix_307, V.Undef, GetC(mx_306, "tr1", ref _ic318[30]), ((V)("#0e1a08")), ((V)(0.38))), Call(mix_307, V.Undef, GetC(mx_306, "tr1", ref _ic318[31]), ((V)("#0e1a08")), ((V)(0.12))), Call(mix_307, V.Undef, GetC(mx_306, "tr1", ref _ic318[32]), GetC(mx_306, "tr0", ref _ic318[33]), ((V)(0.38))), Call(mix_307, V.Undef, GetC(mx_306, "tr0", ref _ic318[34]), GetC(mx_306, "tr1", ref _ic318[35]), ((V)(0.3))), Call(mix_307, V.Undef, GetC(mx_306, "tr0", ref _ic318[36]), ((V)("#fff4c0")), ((V)(0.12))));
P_313 = Arr(((V)("")), ((V)("")), ((V)("")), ((V)("")), ((V)("")));
if (GtN(leaf_308, 0.05)) {
o_310.S("<ellipse cx=\"").V(Call(n1_42, V.Undef, Add(x_301, ((V)(0.5))))).S("\" cy=\"").V(Call(n1_42, V.Undef, y_302)).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)(((ToNum(rx_303) * 0.9) * ToNum(leaf_308)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)(((ToNum(ry_304) * 0.9) * ToNum(leaf_308)))))).S("\" fill=\"").V(Call(mix_307, V.Undef, GetC(mx_306, "tr1", ref _ic318[37]), ((V)("#0e1a08")), ((V)(0.45)))).S("\" opacity=\"").V(InvokeC(((V)((0.9 * ToNum(leaf_308)))), "toFixed", ref _mc319[29], ((V)(2D)))).S("\"/>");
}
{
double k_320 = 0;
k_320 = 0D;
while (true) {
if (!((k_320 < 110D))) break;
double a_322 = 0;
double r_323 = 0;
V px_324 = default;
double py_325 = 0;
double lit_326 = 0;
if (GtN(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 300D) + k_320))), ((V)(103D))), ((ToNum(leaf_308) * 1.02) + 0.02))) {
goto _cont321;
}
a_322 = (ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 300D) + k_320))), ((V)(104D)))) * 3.14);
r_323 = System.Math.Sqrt(ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 300D) + k_320))), ((V)(105D)))));
px_324 = Add(x_301, ((V)(((((FdLibm.Cos(a_322) * r_323) * ToNum(rx_303)) * 1.05) * (LtN(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 300D) + k_320))), ((V)(106D))), 0.5) ? (-1D) : 1D)))));
py_325 = (ToNum(Add(y_302, ((V)((ToNum(ry_304) * 0.4))))) - (((FdLibm.Sin(a_322) * r_323) * ToNum(ry_304)) * 1.5));
lit_326 = Max(0D, Min(1D, (((0.55 - (((ToNum(px_324) - ToNum(x_301)) / ToNum(rx_303)) * 0.25)) - (((py_325 - ToNum(y_302)) / ToNum(ry_304)) * 0.3)) + ((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 300D) + k_320))), ((V)(107D)))) - 0.5) * 0.35))));
OpSetK(P_313, ((V)(Min(4D, System.Math.Floor((lit_326 * 5D))))), 0, Call(natE_44, V.Undef, px_324, ((V)(py_325)), Add(((V)(1.3)), Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 300D) + k_320))), ((V)(108D)))), ((V)(1D)), ((V)((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 300D) + k_320))), ((V)(109D)))) * 3D)))));
_cont321: ;
k_320++;
}
}
o_310.V(InvokeC(InvokeC(P_313, "map", ref _mc319[30], Fn((V _arrowThis335, int _argc327, V d_333, V k_334, V _a331, V _a332, V[] _rest328) => {
return ((V)((Truthy(d_333) ? JsStrBuf.Begin().S("<path d=\"").V(d_333).S("\" fill=\"").V(GetK(T_312, k_334)).S("\"/>").End() : "")));
}, 2, "", true)), "join", ref _mc319[31], ((V)(""))));
if (GtN(v_305, 0.72)) {
JsStrBuf fl_336 = null;
fl_336 = JsStrBuf.Local("");
{
double k_337 = 0;
k_337 = 0D;
while (true) {
if (!((k_337 < 5D))) break;
fl_336.V(Call(natE_44, V.Undef, Add(x_301, ((V)((((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 9D) + k_337))), ((V)(110D)))) - 0.5) * ToNum(rx_303)) * 1.4)))), ((V)((ToNum(y_302) - ((ToNum(Call(rnd_49, V.Undef, ((V)(((ToNum(i_300) * 9D) + k_337))), ((V)(111D)))) * ToNum(ry_304)) * 0.9)))), ((V)(0.6)), ((V)(0.6)), ((V)(0D))));
k_337++;
}
}
o_310.S("<path d=\"").S(fl_336.Str).S("\" fill=\"").S((NumTruthy((ToNum(i_300) % 2D)) ? "#fff2a0" : "#f6b8d0")).S("\" opacity=\"").V(InvokeC(Call(natSS_41, V.Undef, ((V)(0.72)), ((V)(1D)), v_305), "toFixed", ref _mc319[32], ((V)(2D)))).S("\"/>");
}
return ((V)(o_310.Str));
return default;
}, 8, "natBush", false);
natMap_47 = Fn((V _self339, int _argc340, V v_346, V mx_347, V mix_348, V _a345, V[] _rest341) => {
MC[] _mc370 = _mc;
IC[] _ic359 = _ic;
double dead_349 = 0;
JsStrBuf B_350 = null;
V F_351 = default;
dead_349 = (1D - ToNum(v_346));
B_350 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><clipPath id=\"mpNatClip\"><path clip-rule=\"evenodd\" d=\"").V(MAPGRASS_35).S(" ").V(MAPROAD_36).S("\"/></clipPath><filter id=\"mpNatBlur\" x=\"-40%\" y=\"-80%\" width=\"180%\" height=\"260%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter><filter id=\"mpNatBlur2\" x=\"-30%\" y=\"-60%\" width=\"160%\" height=\"220%\"><feGaussianBlur stdDeviation=\"7\"/></filter></defs><g clip-path=\"url(#mpNatClip)\">").End());
{
JsStrBuf lt_352 = null;
JsStrBuf dk_353 = null;
lt_352 = JsStrBuf.Local("");
dk_353 = JsStrBuf.Local("");
{
double k_354 = 0;
k_354 = 0D;
while (true) {
if (!((k_354 < 40D))) break;
double x_356 = 0;
double y_357 = 0;
V e_358 = default;
x_356 = (100D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_354)), ((V)(121D)))) * 690D));
y_357 = (72D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_354)), ((V)(122D)))) * 292D));
e_358 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(n1_42, V.Undef, ((V)(x_356)))).S("\" cy=\"").V(Call(n1_42, V.Undef, ((V)(y_357)))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((26D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_354)), ((V)(123D)))) * 40D)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((10D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_354)), ((V)(124D)))) * 14D)))))).S("\"/>").End()));
if (NumTruthy((k_354 % 2D))) {
lt_352.V(e_358);
} else {
dk_353.V(e_358);
}
k_354++;
}
}
B_350.S("<g filter=\"url(#mpNatBlur2)\"><g fill=\"").V(Call(mix_348, V.Undef, Call(mix_348, V.Undef, ((V)("#c8b07a")), ((V)("#d8f0a0")), v_346), GetC(mx_347, "grass", ref _ic359[38]), ((V)(0.4)))).S("\" opacity=\"0.32\">").S(lt_352.Str).S("</g><g fill=\"").V(Call(mix_348, V.Undef, Call(mix_348, V.Undef, ((V)("#4a3e26")), ((V)("#1e3a10")), v_346), GetC(mx_347, "grass", ref _ic359[39]), ((V)(0.35)))).S("\" opacity=\"0.3\">").S(dk_353.Str).S("</g></g>");
}
if ((dead_349 > 0.02)) {
JsStrBuf pt_360 = null;
JsStrBuf ck_361 = null;
pt_360 = JsStrBuf.Local("");
ck_361 = JsStrBuf.Local("");
{
double k_362 = 0;
k_362 = 0D;
while (true) {
if (!((k_362 < 14D))) break;
pt_360.S("<ellipse cx=\"").V(Call(n1_42, V.Undef, ((V)((110D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_362)), ((V)(41D)))) * 660D)))))).S("\" cy=\"").V(Call(n1_42, V.Undef, ((V)((80D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_362)), ((V)(42D)))) * 270D)))))).S("\" rx=\"").V(Call(n1_42, V.Undef, ((V)((14D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_362)), ((V)(43D)))) * 22D)))))).S("\" ry=\"").V(Call(n1_42, V.Undef, ((V)((5D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_362)), ((V)(44D)))) * 6D)))))).S("\"/>");
k_362++;
}
}
{
double k_364 = 0;
k_364 = 0D;
while (true) {
if (!((k_364 < 26D))) break;
double x_366 = 0;
double y_367 = 0;
x_366 = (110D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_364)), ((V)(51D)))) * 660D));
y_367 = (80D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_364)), ((V)(52D)))) * 270D));
ck_361.S("M").V(Call(n1_42, V.Undef, ((V)(x_366)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_367))));
{
double j_368 = 0;
j_368 = 0D;
while (true) {
if (!((j_368 < 5D))) break;
x_366 = (x_366 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_364 * 6D) + j_368))), ((V)(53D)))) - 0.5) * 12D));
y_367 = (y_367 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_364 * 6D) + j_368))), ((V)(54D)))) - 0.5) * 6D));
ck_361.S("L").V(Call(n1_42, V.Undef, ((V)(x_366)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_367))));
if ((j_368 == 2D)) {
ck_361.S("m0 0l").V(Call(n1_42, V.Undef, ((V)(((ToNum(Call(rnd_49, V.Undef, ((V)(k_364)), ((V)(55D)))) - 0.5) * 8D))))).S(" ").V(Call(n1_42, V.Undef, ((V)(((ToNum(Call(rnd_49, V.Undef, ((V)(k_364)), ((V)(56D)))) - 0.5) * 5D))))).S("M").V(Call(n1_42, V.Undef, ((V)(x_366)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_367))));
}
j_368++;
}
}
k_364++;
}
}
B_350.S("<g fill=\"#8a7a50\" opacity=\"").V(InvokeC(((V)((0.45 * dead_349))), "toFixed", ref _mc370[33], ((V)(2D)))).S("\" filter=\"url(#mpNatBlur)\">").S(pt_360.Str).S("</g><path d=\"").S(ck_361.Str).S("\" fill=\"none\" stroke=\"#3a2e1e\" stroke-width=\"0.7\" stroke-linecap=\"round\" opacity=\"").V(InvokeC(((V)((0.55 * Pow(dead_349, 1.1)))), "toFixed", ref _mc370[34], ((V)(2D)))).S("\"/>");
}
{
V BL_371 = default;
V g0_372 = default;
V g1_373 = default;
V g2_374 = default;
BL_371 = Arr(((V)("")), ((V)("")), ((V)("")));
{
double k_375 = 0;
k_375 = 0D;
while (true) {
if (!((k_375 < 640D))) break;
double x_377 = 0;
double y_378 = 0;
double h_379 = 0;
double lean_380 = 0;
x_377 = (96D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_375)), ((V)(131D)))) * 694D));
y_378 = (70D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_375)), ((V)(132D)))) * 296D));
h_379 = (1.6 + (ToNum(Call(rnd_49, V.Undef, ((V)(k_375)), ((V)(133D)))) * 2.2));
lean_380 = (((ToNum(Call(rnd_49, V.Undef, ((V)(k_375)), ((V)(134D)))) - 0.5) * 1.6) + (dead_349 * 0.9));
OpSetK(BL_371, ((V)((k_375 % 3D))), 0, ((V)(JsStrBuf.Begin().S("M").V(Call(n1_42, V.Undef, ((V)(x_377)))).S(" ").V(Call(n1_42, V.Undef, ((V)(y_378)))).S("l").V(Call(n1_42, V.Undef, ((V)(lean_380)))).S(" ").V(Call(n1_42, V.Undef, ((V)((-h_379))))).End())));
k_375++;
}
}
g0_372 = Call(mix_348, V.Undef, ((V)("#9a8450")), Call(mix_348, V.Undef, GetC(mx_347, "grassD", ref _ic359[40]), ((V)("#14300c")), ((V)(0.25))), v_346);
g1_373 = Call(mix_348, V.Undef, ((V)("#b9a066")), GetC(mx_347, "grassD", ref _ic359[41]), v_346);
g2_374 = Call(mix_348, V.Undef, ((V)("#d4c088")), Call(mix_348, V.Undef, GetC(mx_347, "grass", ref _ic359[42]), ((V)("#e8f8b0")), ((V)(0.35))), v_346);
B_350.S("<path d=\"").V(GetI(BL_371, 0)).S("\" stroke=\"").V(g0_372).S("\" stroke-width=\"0.55\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.7\"/><path d=\"").V(GetI(BL_371, 1)).S("\" stroke=\"").V(g1_373).S("\" stroke-width=\"0.5\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.6\"/><path d=\"").V(GetI(BL_371, 2)).S("\" stroke=\"").V(g2_374).S("\" stroke-width=\"0.45\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.55\"/>");
}
if (GtN(v_346, 0.5)) {
V C_381 = default;
V P_382 = default;
C_381 = Arr(((V)("#ffffff")), ((V)("#ffe25a")), ((V)("#f4a8c8")), ((V)("#b9a0f0")));
P_382 = Arr(((V)("")), ((V)("")), ((V)("")), ((V)("")));
{
double k_383 = 0;
k_383 = 0D;
while (true) {
if (!((k_383 < 90D))) break;
double cx_385 = 0;
double cy_386 = 0;
cx_385 = (110D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_383)), ((V)(141D)))) * 660D));
cy_386 = (80D + (ToNum(Call(rnd_49, V.Undef, ((V)(k_383)), ((V)(142D)))) * 270D));
{
double j_387 = 0;
j_387 = 0D;
while (true) {
if (!((j_387 < 3D))) break;
OpSetK(P_382, ((V)((k_383 % 4D))), 0, Call(natE_44, V.Undef, ((V)((cx_385 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_383 * 3D) + j_387))), ((V)(143D)))) - 0.5) * 5D)))), ((V)((cy_386 + ((ToNum(Call(rnd_49, V.Undef, ((V)(((k_383 * 3D) + j_387))), ((V)(144D)))) - 0.5) * 3D)))), ((V)(0.55)), ((V)(0.45)), ((V)(0D))));
j_387++;
}
}
k_383++;
}
}
B_350.S("<g opacity=\"").V(InvokeC(Call(natSS_41, V.Undef, ((V)(0.5)), ((V)(1D)), v_346), "toFixed", ref _mc370[35], ((V)(2D)))).S("\">").V(InvokeC(InvokeC(P_382, "map", ref _mc370[36], Fn((V _arrowThis397, int _argc389, V d_395, V k_396, V _a393, V _a394, V[] _rest390) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_395).S("\" fill=\"").V(GetK(C_381, k_396)).S("\"/>").End()));
}, 2, "", true)), "join", ref _mc370[37], ((V)("")))).S("</g>");
}
if ((dead_349 > 0.02)) {
B_350.S("<path d=\"").V(MAPGRASS_35).S("\" fill=\"#1e1a12\" opacity=\"").V(InvokeC(((V)((0.3 * dead_349))), "toFixed", ref _mc370[38], ((V)(2D)))).S("\"/>");
}
B_350.S("</g>").V(InvokeC(InvokeC(MTB_38, "map", ref _mc370[39], Fn((V _arrowThis412, int _argc398, V _a400, V i_404, V _a402, V _a403, V[] _rest399) => {
V x_407 = default;
V y_409 = default;
V s_411 = default;
{ V _t405 = ListOf(_a400);
{ V _t406 = GetIdx(_t405, 0D);
x_407 = _t406; }
{ V _t408 = GetIdx(_t405, 1D);
y_409 = _t408; }
{ V _t410 = GetIdx(_t405, 2D);
s_411 = _t410; }
}
return Call(natTree_45, V.Undef, i_404, x_407, y_409, s_411, v_346, mx_347, mix_348);
}, 2, "", true)), "join", ref _mc370[40], ((V)(""))));
F_351 = Add(InvokeC(InvokeC(MBU_40, "map", ref _mc370[41], Fn((V _arrowThis429, int _argc413, V _a415, V i_419, V _a417, V _a418, V[] _rest414) => {
V x_422 = default;
V y_424 = default;
V rx_426 = default;
V ry_428 = default;
{ V _t420 = ListOf(_a415);
{ V _t421 = GetIdx(_t420, 0D);
x_422 = _t421; }
{ V _t423 = GetIdx(_t420, 1D);
y_424 = _t423; }
{ V _t425 = GetIdx(_t420, 2D);
rx_426 = _t425; }
{ V _t427 = GetIdx(_t420, 3D);
ry_428 = _t427; }
}
return Call(natBush_46, V.Undef, i_419, x_422, y_424, rx_426, ry_428, v_346, mx_347, mix_348);
}, 2, "", true)), "join", ref _mc370[42], ((V)(""))), InvokeC(InvokeC(MTF_39, "map", ref _mc370[43], Fn((V _arrowThis444, int _argc430, V _a432, V i_436, V _a434, V _a435, V[] _rest431) => {
V x_439 = default;
V y_441 = default;
V s_443 = default;
{ V _t437 = ListOf(_a432);
{ V _t438 = GetIdx(_t437, 0D);
x_439 = _t438; }
{ V _t440 = GetIdx(_t437, 1D);
y_441 = _t440; }
{ V _t442 = GetIdx(_t437, 2D);
s_443 = _t442; }
}
return Call(natTree_45, V.Undef, Add(i_436, ((V)(2D))), x_439, y_441, s_443, v_346, mx_347, mix_348);
}, 2, "", true)), "join", ref _mc370[44], ((V)(""))));
return Lit(ref _sh[0], _ln[0], ((V)(B_350.Str)), F_351);
return default;
}, 3, "natMap", false);
plain_54 = Fn((V _self445, int _argc446, V o_452, V _a449, V _a450, V _a451, V[] _rest447) => {
MC[] _mc463 = _mc;
IC[] _ic462 = _ic;
return InvokeC(GV("JSON", ref _ic462[44]), "parse", ref _mc463[46], InvokeC(GV("JSON", ref _ic462[43]), "stringify", ref _mc463[45], o_452, Fn((V _self453, int _argc454, V k_460, V v_461, V _a458, V _a459, V[] _rest455) => {
return (string.Equals(Typeof(v_461), "function") ? V.Undef : v_461);
return default;
}, 2, "", false)));
return default;
}, 1, "plain", false);
RCSV_9 = Arr(((V)("uploads/tamagotchi_house_renovation_catalog-17d94edd.csv")), ((V)("uploads/tamagotchi_house_renovation_catalog.csv")));
RMAP_10 = Lit(ref _sh[1], _ln[1], ((V)("movie")), ((V)("living")), ((V)("kitchen")), ((V)("bathroom")), ((V)("bedroom")), ((V)("backyard")), ((V)("dance")), ((V)("beach")));
SLOTCAT_11 = NewObj(56).Put("Wall Surface", ((V)("Walls"))).Put("Wall & Backsplash", ((V)("Walls"))).Put("Walls / Fence", ((V)("Walls"))).Put("Doorway", ((V)("Walls"))).Put("Window Treatment", ((V)("Walls"))).Put("Entry & Divider", ((V)("Walls"))).Put("Kitchen Window", ((V)("Walls"))).Put("Window / Balcony", ((V)("Walls"))).Put("Club Entrance", ((V)("Walls"))).Put("Wall Sconces", ((V)("Walls"))).Put("Wall Hangings", ((V)("Walls"))).Put("Wall Art", ((V)("Walls"))).Put("Mirror", ((V)("Walls"))).Put("Lighting", ((V)("Walls"))).Put("Wall Accent", ((V)("Walls"))).Put("Wall Storage", ((V)("Walls"))).Put("Wall Accents", ((V)("Walls"))).Put("Club Wall Art", ((V)("Walls"))).Put("Wall Quote", ((V)("Walls"))).Put("Wall Sign", ((V)("Walls"))).Put("Floor Surface", ((V)("Floor"))).Put("Ground Cover", ((V)("Floor"))).Put("Area Rug", ((V)("Floor"))).Put("Center Rug", ((V)("Floor"))).Put("Floor Mat", ((V)("Floor"))).Put("Patio Textile", ((V)("Floor"))).Put("Bedroom Rug", ((V)("Floor"))).Put("Floor Runners", ((V)("Floor"))).Put("Ceiling & Trim", ((V)("Ceiling"))).Put("Ceiling & Exhaust", ((V)("Ceiling"))).Put("Ceiling & Ventilation", ((V)("Ceiling"))).Put("Ceiling & Truss", ((V)("Ceiling"))).Put("Overhead Light", ((V)("Ceiling"))).Put("Ceiling Light", ((V)("Ceiling"))).Put("Island Lighting", ((V)("Ceiling"))).Put("Bedroom Chandelier", ((V)("Ceiling"))).Put("Main Club Light", ((V)("Ceiling"))).Put("Pergola / Canopy", ((V)("Ceiling"))).Put("LED Light Design", ((V)("Ceiling"))).Put("Main Screen", ((V)("Electronics"))).Put("Projector / Player", ((V)("Electronics"))).Put("Speakers", ((V)("Electronics"))).Put("Snack Station", ((V)("Electronics"))).Put("Beverage Cooler", ((V)("Electronics"))).Put("Media Center", ((V)("Electronics"))).Put("Fridge Progression", ((V)("Electronics"))).Put("Cooking Range", ((V)("Electronics"))).Put("Dishwashing", ((V)("Electronics"))).Put("Beverage Maker", ((V)("Electronics"))).Put("Prep Appliance", ((V)("Electronics"))).Put("Bedroom Electronics", ((V)("Electronics"))).Put("DJ Console", ((V)("Electronics"))).Put("Turntables / Mixers", ((V)("Electronics"))).Put("Club Audio", ((V)("Electronics"))).Put("Atmospheric FX", ((V)("Electronics"))).Put("Club Entertainment", ((V)("Electronics"))).V;
roleOf_12 = Fn((V _arrowThis471, int _argc464, V r_470, V _a467, V _a468, V _a469, V[] _rest465) => {
MC[] _mc473 = _mc;
IC[] _ic472 = _ic;
return (GetC(r_470, "role", ref _ic472[45]) is var _t474 && Truthy(_t474) ? _t474 : ((V)((SEqS(GetC(r_470, "slotName", ref _ic472[48]), "Main Screen") ? "screen" : (SEqS(GetC(r_470, "slotName", ref _ic472[47]), "Projector / Player") ? "player" : (Truthy(InvokeC(NewRegExp(RX1, "^(Speakers|Club Audio)$", ""), "test", ref _mc473[47], GetC(r_470, "slotName", ref _ic472[46]))) ? "spk" : ""))))));
}, 1, "", true);
CEILS_13 = NewRegExp(RX2, "Ceiling Light|Island Lighting|Bedroom Chandelier|Overhead Light", "");
catOf_14 = Fn((V _arrowThis482, int _argc475, V r_481, V _a478, V _a479, V _a480, V[] _rest476) => {
MC[] _mc485 = _mc;
IC[] _ic483 = _ic;
return (GetC(r_481, "catO", ref _ic483[49]) is var _t486 && Truthy(_t486) ? _t486 : (Truthy(InvokeC(NewRegExp(RX4, "dartboard", "i"), "test", ref _mc485[49], GetC(r_481, "name", ref _ic483[52]))) ? ((V)("Walls")) : (Truthy(InvokeC(NewRegExp(RX3, "washer|dryer|dry-cleaning", "i"), "test", ref _mc485[48], GetC(r_481, "name", ref _ic483[51]))) ? ((V)("Electronics")) : (GetK(SLOTCAT_11, GetC(r_481, "slotName", ref _ic483[50])) is var _t484 && Truthy(_t484) ? _t484 : ((V)("Furniture"))))));
}, 1, "", true);
BIGR_15 = Lit(ref _sh[2], _ln[2], ((V)(0.8)), ((V)(0.8)), ((V)(0.8)), ((V)(0.8)), ((V)(0.72)), ((V)(0.8)), ((V)(0.8)), ((V)(0.72)));
edgeR_16 = Fn((V _arrowThis494, int _argc487, V y_493, V _a490, V _a491, V _a492, V[] _rest488) => {
double v_495 = 0;
if (LtN(y_493, 112D)) {
return ((V)(120D));
}
v_495 = ((400D - ToNum(y_493)) / 300D);
return ((V)(Max(0D, (426D - (600D * System.Math.Sqrt(Max(0D, (1D - (v_495 * v_495)))))))));
return default;
}, 1, "", true);
X_17 = GetC(G_8, "House3D", ref _ic496[53]);
RD_18 = GetC(G_8, "RenoDraw", ref _ic496[54]);
sh_19 = NewObj(11).Put("X", X_17).Put("SZ", Lit(ref _sh[3], _ln[3], NewObj(0).V)).Put("rows", Arr()).Put("byId", New(GV("Map", ref _ic496[55]))).Put("texC", NewObj(0).V).Put("rnReg", Fn((V _self497, int _argc498, V id_504, V _a501, V _a502, V _a503, V[] _rest499) => {
MC[] _mc515 = _mc;
IC[] _ic514 = _ic;
V X_505 = default;
V key_506 = default;
V r_507 = default;
V Dr_508 = default;
V src_509 = default;
V A_510 = default;
V L_511 = default;
V fit_512 = default;
V k_513 = default;
X_505 = GetC(_self497, "X", ref _ic514[56]);
key_506 = ((V)(JsStrBuf.Begin().S("R:").V(id_504).End()));
if (Truthy(GetK(GetC(X_505, "CAT", ref _ic514[57]), key_506))) {
return GetK(GetC(X_505, "CAT", ref _ic514[58]), key_506);
}
r_507 = (GetC(_self497, "byId", ref _ic514[59]) is var _t516 && !Truthy(_t516) ? _t516 : InvokeC(GetC(_self497, "byId", ref _ic514[60]), "get", ref _mc515[50], id_504));
if (!(Truthy(r_507))) {
return V.Null;
}
Dr_508 = InvokeC(_self497, "rnDraw", ref _mc515[51], r_507, ((V)(0D)));
if (Truthy((((!(Truthy(Dr_508)) || !(Truthy(GetC(Dr_508, "src", ref _ic514[61])))) ? V.True : V.False) is var _t517 && Truthy(_t517) ? _t517 : GetC(Dr_508, "surf", ref _ic514[62])))) {
return V.Null;
}
src_509 = GetK(GetC(X_505, "CAT", ref _ic514[63]), ((V)(JsStrBuf.Begin().S("rv_").V(GetC(r_507, "id", ref _ic514[64])).S("_").V(GetC(r_507, "tier", ref _ic514[65])).S("_0_").V(GetC(InvokeC(_self497, "rnOpt", ref _mc515[52], r_507), "st", ref _ic514[66])).End())));
if (!(Truthy(src_509))) {
return V.Null;
}
A_510 = Object_assign(NewObj(0).V, src_509);
L_511 = InvokeC(_self497, "rnLayer", ref _mc515[53], r_507, Dr_508);
InvokeC(Arr(((V)("fx")), ((V)("layers")), ((V)("wrap")), ((V)("glow")), ((V)("small")), ((V)("face")), ((V)("sign")), ((V)("txt"))), "forEach", ref _mc515[54], Fn((V _arrowThis525, int _argc518, V k_524, V _a521, V _a522, V _a523, V[] _rest519) => {
return (DeleteK(A_510, k_524) ? V.True : V.False);
}, 1, "", true));
if (!SEqS(GetC(A_510, "anim", ref _ic514[67]), "tv")) {
Delete(A_510, "anim");
}
Object_assign(A_510, Lit(ref _sh[5], _ln[5], key_506, id_504, L_511, GetC(r_507, "name", ref _ic514[68]), GetK(RMAP_10, GetC(r_507, "room", ref _ic514[69])), GetC(r_507, "lv", ref _ic514[70]), GetC(r_507, "cost", ref _ic514[71]), (GetC(src_509, "arch", ref _ic514[72]) is var _t527 && Truthy(_t527) ? _t527 : InvokeC(GetI(InvokeC(((V)(ToStrS((GetC(Dr_508, "arch", ref _ic514[73]) is var _t526 && Truthy(_t526) ? _t526 : ((V)("")))))), "split", ref _mc515[55], ((V)("."))), 0), "replace", ref _mc515[56], NewRegExp(RX5, "^#", ""), ((V)("")))), Array_from(Lit(ref _sh[4], _ln[4], ((V)(Max(1D, ToNum(GetLen((GetC(r_507, "colors", ref _ic514[74]) is var _t528 && Truthy(_t528) ? _t528 : Arr()))))))), Fn((V _arrowThis535, int _argc529, V _a531, V _a532, V _a533, V _a534, V[] _rest530) => {
IC[] _ic536 = _ic;
return GetI((GetC(src_509, "cols", ref _ic536[75]) is var _t537 && Truthy(_t537) ? _t537 : Arr(NewObj(0).V)), 0);
}, 0, "", true)), (GetC(src_509, "zs", ref _ic514[76]) is var _t538 && Truthy(_t538) ? _t538 : ((V)(1D)))));
if (!(Truthy(GetC(A_510, "act", ref _ic514[77])))) {
V nm_539 = default;
nm_539 = ((V)(ToStrS((GetC(A_510, "n", ref _ic514[78]) is var _t540 && Truthy(_t540) ? _t540 : ((V)(""))))));
if (Truthy(InvokeC(NewRegExp(RX6, "arcade|pinball|pong|billiards|hockey|dance-mat|rhythm|game", "i"), "test", ref _mc515[57], nm_539))) {
SetC(A_510, "act", ((V)("play")), ref _ic514[79]);
SetC(A_510, "use", Lit(ref _sh[6], _ln[6], ((V)((-28D))), ((V)(50D))), ref _ic514[80]);
SetC(A_510, "anim", ((V)("pulse")), ref _ic514[81]);
} else {
if (Truthy(InvokeC(NewRegExp(RX7, "\\bDJ\\b|decks|turntable|booth", "i"), "test", ref _mc515[58], nm_539))) {
SetC(A_510, "act", ((V)("party")), ref _ic514[82]);
}
}
}
if (Truthy(((SEqS(GetC(A_510, "arch", ref _ic514[83]), "shower") ? V.True : V.False) is var _t543 && Truthy(_t543) ? _t543 : ((SEqS(GetC(A_510, "act", ref _ic514[84]), "wash") ? V.True : V.False) is var _t542 && !Truthy(_t542) ? _t542 : InvokeC(NewRegExp(RX8, "shower", "i"), "test", ref _mc515[59], ((V)(ToStrS((GetC(A_510, "n", ref _ic514[85]) is var _t541 && Truthy(_t541) ? _t541 : ((V)(""))))))))))) {
SetC(A_510, "act", ((V)("shower")), ref _ic514[86]);
}
if (Truthy(((!(Truthy(GetC(A_510, "act", ref _ic514[87]))) ? V.True : V.False) is var _t545 && !Truthy(_t545) ? _t545 : InvokeC(NewRegExp(RX9, "Greenery|Planter|Plant Beds|Houseplant", "i"), "test", ref _mc515[60], ((V)(ToStrS((GetC(r_507, "slotName", ref _ic514[88]) is var _t544 && Truthy(_t544) ? _t544 : ((V)("")))))))))) {
SetC(A_510, "act", ((V)("water")), ref _ic514[89]);
if (!(Truthy(GetC(A_510, "use", ref _ic514[90])))) {
SetC(A_510, "use", Lit(ref _sh[7], _ln[7], ((V)((-((ToNum((GetC(A_510, "w", ref _ic514[91]) is var _t546 && Truthy(_t546) ? _t546 : ((V)(40D)))) / 2D) + 14D)))), ((V)(12D))), ref _ic514[92]);
}
}
if (SEqS(L_511, "floor")) {
Delete(A_510, "mount");
} else {
SetC(A_510, "mount", ((V)("wall")), ref _ic514[93]);
if (GetC(A_510, "elev", ref _ic514[94]).IsNullish) {
SetC(A_510, "elev", ((V)(60D)), ref _ic514[95]);
}
}
if (SEqS(L_511, "floor")) {
V sn_547 = default;
sn_547 = ((V)(ToStrS((GetC(r_507, "slotName", ref _ic514[96]) is var _t548 && Truthy(_t548) ? _t548 : ((V)(""))))));
if (Truthy((GetC(src_509, "small", ref _ic514[97]) is var _t549 && Truthy(_t549) ? _t549 : InvokeC(NewRegExp(RX10, "Clutter|Decor|Amenities|Bedroom Electronics|Reading Light|Prep Appliance|Beverage Maker", ""), "test", ref _mc515[61], sn_547)))) {
SetC(A_510, "small", ((V)(1D)), ref _ic514[98]);
SetC(A_510, "noBlock", ((V)(1D)), ref _ic514[99]);
} else {
if (Truthy((GetC(Dr_508, "top", ref _ic514[100]) is var _t550 && Truthy(_t550) ? _t550 : InvokeC(NewRegExp(RX11, "Table|Counter|Cabinetry|Island|Nightstand|Bedside|Drawer Chest|Vanity|Desk|Media Rack|Shelving|Club Bar|Cart|Stump", ""), "test", ref _mc515[62], sn_547)))) {
V th_551 = default;
th_551 = (GetC(src_509, "topH", ref _ic514[101]) is var _t552 && Truthy(_t552) ? _t552 : ((V)(0D)));
if (!(Truthy(th_551))) {
try {
InvokeC(InvokeC(src_509, "build", ref _mc515[65], InvokeC(X_505, "pal", ref _mc515[64], src_509, ((V)(0D))), ((V)(""))), "forEach", ref _mc515[66], Fn((V _arrowThis560, int _argc553, V s0_559, V _a556, V _a557, V _a558, V[] _rest554) => {
MC[] _mc571 = _mc;
IC[] _ic570 = _ic;
return InvokeC(GetC(s0_559, "pts", ref _ic570[103]), "forEach", ref _mc571[63], Fn((V _arrowThis568, int _argc561, V q_567, V _a564, V _a565, V _a566, V[] _rest562) => {
IC[] _ic569 = _ic;
if ((Gt(GetI(q_567, 1), th_551) && (System.Math.Abs(ToNum(GetI(q_567, 0))) < (ToNum(GetC(src_509, "w", ref _ic569[102])) * 0.45)))) {
th_551 = GetI(q_567, 1);
}
return default;
}, 1, "", true));
}, 1, "", true));
} catch (System.Exception _ex572) {
V e_573 = default;
e_573 = Caught(_ex572);

}
}
if (GtN(th_551, 8D)) {
SetC(A_510, "rTop", th_551, ref _ic514[104]);
}
}
}
}
if (!(Truthy(GetC(X_505, "_rTopW", ref _ic514[105])))) {
V tb_574 = default;
tb_574 = GetC(X_505, "topOf", ref _ic514[106]);
SetC(X_505, "topOf", Fn((V _arrowThis582, int _argc575, V t_581, V _a578, V _a579, V _a580, V[] _rest576) => {
IC[] _ic584 = _ic;
V D0_583 = default;
D0_583 = GetK(GetC(X_505, "CAT", ref _ic584[107]), t_581);
return (Truthy((D0_583 is var _t587 && !Truthy(_t587) ? _t587 : GetC(D0_583, "reno", ref _ic584[110]))) ? ((V)((ToNum((GetC(D0_583, "rTop", ref _ic584[108]) is var _t585 && Truthy(_t585) ? _t585 : ((V)(0D)))) * ToNum((GetC(D0_583, "zs", ref _ic584[109]) is var _t586 && Truthy(_t586) ? _t586 : ((V)(1D))))))) : Call(tb_574, V.Undef, t_581));
return default;
}, 1, "", true), ref _ic514[111]);
SetC(X_505, "_rTopW", ((V)(1D)), ref _ic514[112]);
}
fit_512 = GetK((GetC(GV("window", ref _ic514[113]), "RenoFit", ref _ic514[114]) is var _t588 && Truthy(_t588) ? _t588 : NewObj(0).V), id_504);
if (Truthy((fit_512 is var _t589 && !Truthy(_t589) ? _t589 : ((System.Math.Abs((ToNum(fit_512) - 1D)) > 0.001) ? V.True : V.False)))) {
SetC(A_510, "zs", ((V)((ToNum((GetC(A_510, "zs", ref _ic514[115]) is var _t590 && Truthy(_t590) ? _t590 : ((V)(1D)))) * ToNum(fit_512)))), ref _ic514[116]);
OpSetC(A_510, "w", 2, fit_512, ref _ic514[117]);
OpSetC(A_510, "d", 2, fit_512, ref _ic514[118]);
if (Truthy(GetC(A_510, "use", ref _ic514[119]))) {
SetC(A_510, "use", Object_assign(NewObj(0).V, GetC(A_510, "use", ref _ic514[120]), Lit(ref _sh[8], _ln[8], ((V)((ToNum(GetC(GetC(A_510, "use", ref _ic514[121]), "x", ref _ic514[122])) * ToNum(fit_512)))), ((V)((ToNum(GetC(GetC(A_510, "use", ref _ic514[123]), "z", ref _ic514[124])) * ToNum(fit_512)))))), ref _ic514[125]);
}
if (Truthy(GetC(A_510, "seats", ref _ic514[126]))) {
SetC(A_510, "seats", InvokeC(GetC(A_510, "seats", ref _ic514[130]), "map", ref _mc515[67], Fn((V _arrowThis598, int _argc591, V q_597, V _a594, V _a595, V _a596, V[] _rest592) => {
IC[] _ic599 = _ic;
return Object_assign(NewObj(0).V, q_597, Lit(ref _sh[9], _ln[9], ((V)((ToNum(GetC(q_597, "x", ref _ic599[127])) * ToNum(fit_512)))), ((V)((ToNum(GetC(q_597, "z", ref _ic599[128])) * ToNum(fit_512)))), ((V)((ToNum(GetC(q_597, "h", ref _ic599[129])) * ToNum(fit_512))))));
}, 1, "", true)), ref _ic514[131]);
}
}
k_513 = GetK(((GetC(_self497, "SZ", ref _ic514[132]) is var _t600 && !Truthy(_t600) ? _t600 : GetC(GetC(_self497, "SZ", ref _ic514[133]), "a", ref _ic514[134])) is var _t601 && Truthy(_t601) ? _t601 : NewObj(0).V), GetC(A_510, "arch", ref _ic514[135]));
if (Truthy((k_513 is var _t602 && !Truthy(_t602) ? _t602 : ((System.Math.Abs((ToNum(k_513) - 1D)) > 0.001) ? V.True : V.False)))) {
SetC(A_510, "zs", ((V)((ToNum((GetC(A_510, "zs", ref _ic514[136]) is var _t603 && Truthy(_t603) ? _t603 : ((V)(1D)))) * ToNum(k_513)))), ref _ic514[137]);
OpSetC(A_510, "w", 2, k_513, ref _ic514[138]);
OpSetC(A_510, "d", 2, k_513, ref _ic514[139]);
if (Truthy(GetC(A_510, "use", ref _ic514[140]))) {
SetC(A_510, "use", Object_assign(NewObj(0).V, GetC(A_510, "use", ref _ic514[141]), Lit(ref _sh[10], _ln[10], ((V)((ToNum(GetC(GetC(A_510, "use", ref _ic514[142]), "x", ref _ic514[143])) * ToNum(k_513)))), ((V)((ToNum(GetC(GetC(A_510, "use", ref _ic514[144]), "z", ref _ic514[145])) * ToNum(k_513)))))), ref _ic514[146]);
}
if (Truthy(GetC(A_510, "seats", ref _ic514[147]))) {
SetC(A_510, "seats", InvokeC(GetC(A_510, "seats", ref _ic514[151]), "map", ref _mc515[68], Fn((V _arrowThis611, int _argc604, V q_610, V _a607, V _a608, V _a609, V[] _rest605) => {
IC[] _ic612 = _ic;
return Object_assign(NewObj(0).V, q_610, Lit(ref _sh[11], _ln[11], ((V)((ToNum(GetC(q_610, "x", ref _ic612[148])) * ToNum(k_513)))), ((V)((ToNum(GetC(q_610, "z", ref _ic612[149])) * ToNum(k_513)))), ((V)((ToNum(GetC(q_610, "h", ref _ic612[150])) * ToNum(k_513))))));
}, 1, "", true)), ref _ic514[152]);
}
SetC(A_510, "_uk", k_513, ref _ic514[153]);
}
SetK(GetC(X_505, "CAT", ref _ic514[154]), key_506, A_510);
return A_510;
return default;
}, 1, "rnReg", false)).Put("rnDraw", Fn((V _self613, int _argc614, V r_620, V ci_621, V rot_622, V st_623, V[] _rest615) => {
MC[] _mc628 = _mc;
IC[] _ic626 = _ic;
V D_625 = default;
V txt_624 = default;
txt_624 = (_argc614 > 4 ? _rest615[0] : V.Undef);
if (!(Truthy(r_620))) {
return V.Null;
}
SetC(_self613, "rnDone", (GetC(_self613, "rnDone", ref _ic626[155]) is var _t627 && Truthy(_t627) ? _t627 : NewObj(0).V), ref _ic626[156]);
D_625 = V.Null;
try {
D_625 = InvokeC(GetC(GV("window", ref _ic626[157]), "RenoDraw", ref _ic626[158]), "draw", ref _mc628[69], r_620, Invoke(_self613, "rnOpt", r_620, ci_621, rot_622, st_623, txt_624));
} catch (System.Exception _ex629) {
V e_630 = default;
e_630 = Caught(_ex629);
InvokeC(GV("console", ref _ic626[160]), "warn", ref _mc628[70], ((V)("reno")), GetC(r_620, "id", ref _ic626[159]), e_630);
}
SetK(GetC(_self613, "rnDone", ref _ic626[161]), GetC(r_620, "id", ref _ic626[162]), ((V)(1D)));
return D_625;
return default;
}, 5, "rnDraw", false)).Put("rnOpt", Fn((V _self631, int _argc632, V r_638, V ci_639, V rot_640, V st_641, V[] _rest633) => {
IC[] _ic643 = _ic;
V txt_642 = default;
txt_642 = (_argc632 > 4 ? _rest633[0] : V.Undef);
return Lit(ref _sh[12], _ln[12], ((V)(0D)), (!st_641.IsNullish ? st_641 : (Truthy(GetC(r_638, "modes", ref _ic643[164])) ? GetI(GetC(r_638, "modes", ref _ic643[163]), 0) : ((V)("")))), (txt_642 is var _t644 && Truthy(_t644) ? _t644 : ((V)(""))), ((V)("")), (rot_640.IsNullish ? V.Null : rot_640));
return default;
}, 5, "rnOpt", false)).Put("rnLayer", Fn((V _self645, int _argc646, V r_652, V D_653, V _a650, V _a651, V[] _rest647) => {
MC[] _mc655 = _mc;
IC[] _ic654 = _ic;
if (Truthy((InvokeC(CEILS_13, "test", ref _mc655[71], GetC(r_652, "slotName", ref _ic654[165])) is var _t656 && Truthy(_t656) ? _t656 : (SEqS(GetC(D_653, "mount", ref _ic654[166]), "ceil") ? V.True : V.False)))) {
return ((V)("ceil"));
}
if ((SEqS(GetC(D_653, "mount", ref _ic654[167]), "wall") || (SEqS(Call(catOf_14, V.Undef, r_652), "Walls") && !(Truthy(InvokeC(NewRegExp(RX12, "Storage", ""), "test", ref _mc655[72], GetC(r_652, "slotName", ref _ic654[168]))))))) {
return ((V)("wall"));
}
return ((V)("floor"));
return default;
}, 2, "rnLayer", false)).Put("tightBB", Fn((V _self657, int _argc658, V Dr_664, V f_665, V _a662, V _a663, V[] _rest659) => {
MC[] _mc670 = _mc;
IC[] _ic668 = _ic;
V C_666 = default;
V g_667 = default;
if ((!(Truthy(Dr_664)) || !(Truthy(GetC(Dr_664, "svg", ref _ic668[169]))))) {
return V.Null;
}
C_666 = (GetC(_self657, "_tbb", ref _ic668[170]) is var _t669 && Truthy(_t669) ? _t669 : SetC(_self657, "_tbb", New(GV("Map", ref _ic668[171])), ref _ic668[172]));
g_667 = InvokeC(C_666, "get", ref _mc670[73], GetC(Dr_664, "svg", ref _ic668[173]));
if (SEq(g_667, V.Undef)) {
g_667 = V.Null;
try {
V d_671 = default;
V s_672 = default;
V b_673 = default;
d_671 = InvokeC(GV("document", ref _ic668[174]), "createElement", ref _mc670[74], ((V)("div")));
SetC(GetC(d_671, "style", ref _ic668[175]), "cssText", ((V)("position:fixed;left:-9999px;top:0;visibility:hidden")), ref _ic668[176]);
SetC(d_671, "innerHTML", GetC(Dr_664, "svg", ref _ic668[177]), ref _ic668[178]);
InvokeC(GetC(GV("document", ref _ic668[179]), "body", ref _ic668[180]), "appendChild", ref _mc670[75], d_671);
s_672 = InvokeC(d_671, "querySelector", ref _mc670[76], ((V)("svg")));
b_673 = (s_672 is var _t674 && !Truthy(_t674) ? _t674 : InvokeC(s_672, "getBBox", ref _mc670[77]));
InvokeC(d_671, "remove", ref _mc670[78]);
if (Truthy(((b_673 is var _t675 && !Truthy(_t675) ? _t675 : (GtN(GetC(b_673, "width", ref _ic668[181]), 1D) ? V.True : V.False)) is var _t676 && !Truthy(_t676) ? _t676 : (GtN(GetC(b_673, "height", ref _ic668[182]), 1D) ? V.True : V.False)))) {
g_667 = Arr(GetC(b_673, "x", ref _ic668[183]), GetC(b_673, "y", ref _ic668[184]), GetC(b_673, "width", ref _ic668[185]), GetC(b_673, "height", ref _ic668[186]));
}
} catch (System.Exception _ex677) {
V e_678 = default;
e_678 = Caught(_ex677);

}
if (GtN(GetC(C_666, "size", ref _ic668[187]), 300D)) {
InvokeC(C_666, "clear", ref _mc670[79]);
}
InvokeC(C_666, "set", ref _mc670[80], GetC(Dr_664, "svg", ref _ic668[188]), g_667);
}
return (g_667 is var _t679 && !Truthy(_t679) ? _t679 : Arr(((V)((ToNum(GetI(g_667, 0)) * ToNum(f_665)))), ((V)((ToNum(GetI(g_667, 1)) * ToNum(f_665)))), ((V)((ToNum(GetI(g_667, 2)) * ToNum(f_665)))), ((V)((ToNum(GetI(g_667, 3)) * ToNum(f_665))))));
return default;
}, 2, "tightBB", false)).Put("rnTex", Fn((V _self680, int _argc681, V id_687, V slot_688, V _a685, V _a686, V[] _rest682) => {
MC[] _mc695 = _mc;
IC[] _ic694 = _ic;
V r_689 = default;
V key_690 = default;
V D_691 = default;
V s_692 = default;
V lastP_693 = default;
r_689 = InvokeC(GetC(_self680, "byId", ref _ic694[189]), "get", ref _mc695[81], id_687);
if (!(Truthy(r_689))) {
return ((V)(""));
}
key_690 = ((V)(JsStrBuf.Begin().V(id_687).S("|").V(slot_688).End()));
SetC(_self680, "texC", (GetC(_self680, "texC", ref _ic694[190]) is var _t696 && Truthy(_t696) ? _t696 : NewObj(0).V), ref _ic694[191]);
if ((SEqS(slot_688, "wallS") || SEqS(slot_688, "board"))) {
V D0_697 = default;
if (HasProperty(GetC(_self680, "texC", ref _ic694[192]), key_690)) {
return GetK(GetC(_self680, "texC", ref _ic694[193]), key_690);
}
D0_697 = InvokeC(_self680, "rnDraw", ref _mc695[82], r_689, ((V)(0D)));
return SetK(GetC(_self680, "texC", ref _ic694[199]), key_690, (!(Truthy(D0_697)) ? ((V)("")) : (SEqS(slot_688, "board") ? (GetC(D0_697, "board", ref _ic694[194]) is var _t698 && Truthy(_t698) ? _t698 : ((V)(""))) : ((V)((Truthy(GetC(D0_697, "side", ref _ic694[198])) ? JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic694[197]), V.Undef, InvokeC(GetC(D0_697, "side", ref _ic694[196]), "replace", ref _mc695[84], ((V)("<svg ")), ((V)("<svg preserveAspectRatio=\"none\" "))))).End() : ""))))));
}
if (Truthy(GetK(GetC(_self680, "texC", ref _ic694[200]), key_690))) {
return GetK(GetC(_self680, "texC", ref _ic694[201]), key_690);
}
D_691 = InvokeC(_self680, "rnDraw", ref _mc695[85], r_689, ((V)(0D)));
if ((!(Truthy(D_691)) || !(Truthy(GetC(D_691, "svg", ref _ic694[202]))))) {
return ((V)(""));
}
if ((SEqS(slot_688, "fenceR") && !(Truthy(GetC(D_691, "svgR", ref _ic694[203]))))) {
return ((V)(""));
}
s_692 = InvokeC((SEqS(slot_688, "fenceR") ? GetC(D_691, "svgR", ref _ic694[204]) : GetC(D_691, "svg", ref _ic694[205])), "replace", ref _mc695[86], ((V)("<svg ")), ((V)("<svg preserveAspectRatio=\"none\" ")));
lastP_693 = Fn((V _arrowThis706, int _argc699, V q_705, V _a702, V _a703, V _a704, V[] _rest700) => {
MC[] _mc707 = _mc;
return InvokeC(q_705, "replace", ref _mc707[87], NewRegExp(RX13, "<path [^>]*\\/>(?=<\\/svg>$)", ""), ((V)("")));
}, 1, "", true);
if (Truthy(((SEqS(slot_688, "ceil") ? V.True : V.False) is var _t708 && !Truthy(_t708) ? _t708 : GetC(D_691, "ceilRoom", ref _ic694[206])))) {
return SetK(GetC(_self680, "texC", ref _ic694[210]), key_690, ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic694[209]), V.Undef, InvokeC(GetC(D_691, "ceilRoom", ref _ic694[208]), "replace", ref _mc695[89], ((V)("<svg ")), ((V)("<svg preserveAspectRatio=\"none\" "))))).End())));
}
if (SEqS(slot_688, "ceil")) {
s_692 = InvokeC(InvokeC(s_692, "replace", ref _mc695[90], ((V)("viewBox=\"0 0 80 56\"")), ((V)("viewBox=\"0 0 80 26\""))), "replace", ref _mc695[91], NewRegExp(RX14, "<\\/defs>((?:<path [^>]*\\/>){3})", ""), ((V)("</defs>")));
s_692 = Call(lastP_693, V.Undef, Call(lastP_693, V.Undef, s_692));
} else {
s_692 = Call(lastP_693, V.Undef, s_692);
if (SEqS(slot_688, "wall")) {
V m_709 = default;
m_709 = InvokeC(s_692, "match", ref _mc695[92], NewRegExp(RX15, "<\\/defs><path d=\"[^\"]*\" fill=\"([^\"]*)\"", ""));
if (Truthy(m_709)) {
s_692 = InvokeC(s_692, "replace", ref _mc695[93], ((V)("</defs>")), ((V)(JsStrBuf.Begin().S("</defs><rect x=\"-1\" y=\"-1\" width=\"82\" height=\"58\" fill=\"").V(GetI(m_709, 1)).S("\"/>").End())));
}
}
}
return SetK(GetC(_self680, "texC", ref _ic694[212]), key_690, ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic694[211]), V.Undef, s_692)).End())));
return default;
}, 2, "rnTex", false)).V;
geo0_22 = V.Null;
r1_24 = Fn((V _arrowThis717, int _argc710, V v_716, V _a713, V _a714, V _a715, V[] _rest711) => {
return ((V)((Round((ToNum(v_716) * 10D)) / 10D)));
}, 1, "", true);
IC_25 = Lit(ref _sh[13], _ln[13], ((V)("M4 20h16 M6 20v-6h12v6 M8 11c0-1.5 1-1.5 1-3s-1-1.5-1-3 M12 11c0-1.5 1-1.5 1-3s-1-1.5-1-3 M16 11c0-1.5 1-1.5 1-3s-1-1.5-1-3")), ((V)("M4 21V7a4 4 0 0 1 4-4h2a4 4 0 0 1 4 4 M10 7h8l-1 3h-6z M12 13v2 M15 13.5v2 M18 13v2 M13.5 17.5v2 M16.5 17.5v2")), ((V)("M3 6h18v11H3z M8 21h8 M12 17v4")), ((V)("M12 20s-7.5-4.6-7.5-10.2A4.2 4.2 0 0 1 12 7.2a4.2 4.2 0 0 1 7.5 2.6C19.5 15.4 12 20 12 20z")), ((V)("M4 12h16a8 8 0 0 1-16 0z M9 8c0-1.5 1-1.5 1-3 M14 8c0-1.5 1-1.5 1-3")), ((V)("M20 14.5A8 8 0 1 1 9.5 4a6.5 6.5 0 0 0 10.5 10.5z")), ((V)("M5 11V9a3 3 0 0 1 3-3h8a3 3 0 0 1 3 3v2 M3 11h18v6H3z M5 17v2 M19 17v2")), ((V)("M9 18V6l10-2v12 M9 18a2.5 2.5 0 1 1-5 0a2.5 2.5 0 0 1 5 0z M19 16a2.5 2.5 0 1 1-5 0a2.5 2.5 0 0 1 5 0z")), ((V)("M12 3a9 9 0 1 0 9 9 3 3 0 0 1-3-3 3 3 0 0 1-3-3 3 3 0 0 1-3-3z M8.5 11h.01 M12 15.5h.01 M15.5 13h.01")), ((V)("M4 10h16v4a6 6 0 0 1-6 6h-4a6 6 0 0 1-6-6z M2 10h20 M9 6.5c0-1 1-1 1-2.5 M14 6.5c0-1 1-1 1-2.5")), ((V)("M3 12h18v2a6 6 0 0 1-6 6H9a6 6 0 0 1-6-6z M6 12V6.5a2.5 2.5 0 0 1 5 0 M7 20l-1 2 M17 20l1 2")), ((V)("M12 3s6 7 6 11a6 6 0 0 1-12 0c0-4 6-11 6-11z")), ((V)("M9 18h6 M10 21h4 M12 3a6 6 0 0 0-4 10.5c.7.7 1 1.5 1 2.5h6c0-1 .3-1.8 1-2.5A6 6 0 0 0 12 3z")), ((V)("M3 19c5 3 13 3 18 0 M8 16v-5l3-5 2 2h3l2 3-2 1.5V16")), ((V)("M4 13h7v7H4z M13 13h7v7h-7z M8.5 4h7v7h-7z")), ((V)("M12 3a3 3 0 0 1 3 3v5a3 3 0 0 1-6 0V6a3 3 0 0 1 3-3z M6 11a6 6 0 0 0 12 0 M12 17v4")), ((V)("M12 3l2.2 5.6L20 9.5l-4.6 3.8L17 19.5 12 16.2 7 19.5l1.6-6.2L4 9.5l5.8-.9z")), ((V)("M4 3h16 M6 3v15 M18 3v15 M9.5 3v11 M14.5 3v11 M8.5 14h7")), ((V)("M3 15c2-2 4-2 6 0s4 2 6 0 4-2 6 0 M3 20c2-2 4-2 6 0s4 2 6 0 4-2 6 0 M12 3v7 M9 7.5l3 3 3-3")), ((V)("M15 3l6 6 M18 6l-7 7 M11 13l-2-2-5 5a2.8 2.8 0 0 0 4 4l5-5z")), ((V)("M4 18h16 M6 18l2-4 M18 18l-2-4 M12 12a3 3 0 1 0 0-6 3 3 0 0 0 0 6z M12 3v1")), ((V)("M4 20V6 M4 8h4 M8 8l12 12 M4 13h3")), ((V)("M2 18c2-1.5 4-1.5 6 0s4 1.5 6 0 4-1.5 6 0 M2 13.5c2-1.5 4-1.5 6 0s4 1.5 6 0 4-1.5 6 0 M14 6a2.5 2.5 0 1 0 .01 0z")), ((V)("M3 12c3-4.5 9-5.5 13-1-4 4.5-10 3.5-13 1z M16 11l5-3.5v9L16 13 M7.5 11h.01")), ((V)("M12 20c-5 0-8-3-8-7 0-5 4-9 8-9s8 4 8 9c0 4-3 7-8 7z M12 20V7 M8 19l1-11 M16 19l-1-11")), ((V)("M12 8a4 4 0 1 0 .01 0z M12 2v2 M12 20v2 M2 12h2 M20 12h2 M5 5l1.4 1.4 M17.6 17.6L19 19 M5 19l1.4-1.4 M17.6 6.4L19 5")), ((V)("M4 20l9-9 M13.5 5.5a3 3 0 1 1 4.2 4.2 3 3 0 0 1-4.2-4.2z M6 22c-2-2-1-5 1-6 0 2 2 2 2 4")), ((V)("M3 20h18 M5 20v-8h5v8 M14 20v-6h5v6 M5 12l2.5-3 2.5 3 M7.5 9V4l3 1.2-3 1.2")), ((V)("M4 20C9 6 15 3 20 4c1 5-1 11-16 16z M8 16l8-8")), ((V)("M8 11a4 4 0 1 1 8 0 M7 11h10l-5 10z M12 7V4")));
NEED_26 = Lit(ref _sh[18], _ln[18], Lit(ref _sh[14], _ln[14], GetC(IC_25, "feed", ref _ic496[213]), ((V)("#f28a1e")), ((V)("Hungry..."))), Lit(ref _sh[15], _ln[15], GetC(IC_25, "wash", ref _ic496[214]), ((V)("#2ea3dc")), ((V)("Itchy..."))), Lit(ref _sh[16], _ln[16], GetC(IC_25, "nap", ref _ic496[215]), ((V)("#5470e6")), ((V)("Sleepy..."))), Lit(ref _sh[17], _ln[17], GetC(IC_25, "party", ref _ic496[216]), ((V)("#a24ef0")), ((V)("Bored..."))));
FIX_27 = Lit(ref _sh[19], _ln[19], ((V)("h")), ((V)("c")), ((V)("e")), ((V)("f")), ((V)("f")), ((V)("f")), ((V)("f")));
RLAB_28 = Lit(ref _sh[20], _ln[20], ((V)("Living Room")), ((V)("Kitchen")), ((V)("Bathroom")), ((V)("Bedroom")), ((V)("Backyard")), ((V)("Dance Room")), ((V)("Movie Room")), ((V)("Beach")), ((V)("Walls & Floors")));
RDOT_29 = Lit(ref _sh[21], _ln[21], ((V)("#e3946a")), ((V)("#f2c255")), ((V)("#5cc8f0")), ((V)("#8fa7c9")), ((V)("#7fbd5e")), ((V)("#8f7bff")), ((V)("#c46a3e")), ((V)("#e8b860")), ((V)("#c9a85a")));
FISHB_30 = ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic496[217]), V.Undef, ((V)("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-14 -14 28 28\"><g><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -2;0 0\" dur=\"1.6s\" repeatCount=\"indefinite\"/><circle r=\"11.5\" fill=\"#ffffff\" stroke=\"#45189a\" stroke-width=\"2\"/><path d=\"M-7 0c2.4-3.6 7-4.4 10-0.8-3 3.6-7.6 2.8-10 0.8z M3 -0.8l4-2.8v6.4l-4-2.6\" fill=\"#3fb0e0\" stroke=\"#1d4a9a\" stroke-width=\"1\" stroke-linejoin=\"round\"/><circle cx=\"-3.6\" cy=\"-1\" r=\"0.9\" fill=\"#1d4a9a\"/></g></svg>")))).End()));
BOARDH_31 = ((V)("<svg width=\"120\" height=\"120\" viewBox=\"0 0 120 120\" style=\"overflow:visible\"><ellipse cx=\"60\" cy=\"112\" rx=\"50\" ry=\"8\" fill=\"#0e4a6a\" opacity=\"0.25\"/><path d=\"M10 106Q58 90 112 103Q64 118 10 106Z\" fill=\"#ffe066\" stroke=\"#8a5d00\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/><path d=\"M22 105Q60 97 100 103\" stroke=\"#e2554a\" stroke-width=\"2.6\" fill=\"none\"/><path d=\"M4 108q-6-4-2-9M8 112q-8 0-10-5\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>"));
RODH_32 = ((V)("<svg width=\"120\" height=\"120\" viewBox=\"0 0 120 120\" style=\"overflow:visible\"><path d=\"M66 78L118 18\" stroke=\"#6a4a2a\" stroke-width=\"3\" stroke-linecap=\"round\"/><path d=\"M118 18Q128 60 126 98\" stroke=\"#ffffff\" stroke-width=\"1\" fill=\"none\"/><g><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 2.5;0 0\" dur=\"1.4s\" repeatCount=\"indefinite\"/><circle cx=\"126\" cy=\"99\" r=\"3.4\" fill=\"#e2554a\" stroke=\"#ffffff\" stroke-width=\"1.2\"/></g><ellipse cx=\"126\" cy=\"103\" rx=\"7\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.2\" opacity=\"0.8\"/></svg>"));
MAPB_33 = Lit(ref _sh[30], _ln[30], Lit(ref _sh[22], _ln[22], ((V)("M182 152 L204 102 H304 L326 152 H318 V206 H190 V152 Z")), Arr(((V)(190D)), ((V)(150D)), ((V)(128D)), ((V)(56D))), Arr(((V)(254D)), ((V)(128D))), Arr(((V)(254D)), ((V)(170D)))), Lit(ref _sh[23], _ln[23], ((V)("M188 206 H320 V275 H188 Z")), Arr(((V)(190D)), ((V)(208D)), ((V)(128D)), ((V)(66D))), Arr(((V)(240D)), ((V)(292D))), Arr(((V)(254D)), ((V)(240D)))), Lit(ref _sh[24], _ln[24], ((V)("M310 190 L334 150 H454 L478 190 H470 V275 H318 V190 Z")), Arr(((V)(318D)), ((V)(190D)), ((V)(152D)), ((V)(84D))), Arr(((V)(394D)), ((V)(302D))), Arr(((V)(394D)), ((V)(230D)))), Lit(ref _sh[25], _ln[25], ((V)("M340 152 V126 A54 44 0 0 1 448 126 V152 Z")), Arr(((V)(342D)), ((V)(92D)), ((V)(104D)), ((V)(58D))), Arr(((V)(394D)), ((V)(64D))), Arr(((V)(394D)), ((V)(118D)))), Lit(ref _sh[26], _ln[26], ((V)("M462 159 L482 129 H566 L586 159 H578 V216 H470 V159 Z")), Arr(((V)(470D)), ((V)(159D)), ((V)(108D)), ((V)(56D))), Arr(((V)(524D)), ((V)(144D))), Arr(((V)(524D)), ((V)(177D)))), Lit(ref _sh[27], _ln[27], ((V)("M600 198 H732 V301 H600 Z")), Arr(((V)(606D)), ((V)(206D)), ((V)(120D)), ((V)(90D))), Arr(((V)(666D)), ((V)(328D))), Arr(((V)(666D)), ((V)(250D)))), Lit(ref _sh[28], _ln[28], ((V)("M470 275 V215 H578 V275 Z")), Arr(((V)(472D)), ((V)(223D)), ((V)(104D)), ((V)(48D))), Arr(((V)(524D)), ((V)(282D))), Arr(((V)(524D)), ((V)(250D)))), Lit(ref _sh[29], _ln[29], ((V)("M590 66 C618 72 616 140 650 170 C684 200 784 190 782 228 L796 226 C806 150 756 82 640 64 C622 62 604 62 590 66 Z")), Arr(((V)(654D)), ((V)(108D)), ((V)(100D)), ((V)(70D))), Arr(((V)(716D)), ((V)(52D))), Arr(((V)(714D)), ((V)(140D)))));
SEASON_34 = Lit(ref _sh[34], _ln[34], Lit(ref _sh[31], _ln[31], Arr(((V)("#a2a68c")), ((V)("#7fd35a"))), Arr(((V)("#d6cfb6")), ((V)("#ffe39e"))), Arr(((V)("#b7c9cf")), ((V)("#a2f0ff"))), Arr(((V)("#7e9aa8")), ((V)("#2fb4e8"))), Arr(((V)("#b2bb98")), ((V)("#b4f27c"))), Arr(((V)("#6f8262")), ((V)("#3f9c32")))), Lit(ref _sh[32], _ln[32], Arr(((V)("#8d977e")), ((V)("#62b04f"))), Arr(((V)("#bdb6a0")), ((V)("#ddcb94"))), Arr(((V)("#8fa3ab")), ((V)("#86c8da"))), Arr(((V)("#5d7684")), ((V)("#2f82a8"))), Arr(((V)("#97a283")), ((V)("#8cc96e"))), Arr(((V)("#56684c")), ((V)("#2f7a32")))), Lit(ref _sh[33], _ln[33], Arr(((V)("#d6dade")), ((V)("#f4f9fd"))), Arr(((V)("#d2d0c8")), ((V)("#eef0ee"))), Arr(((V)("#b4c4cc")), ((V)("#c4ecf8"))), Arr(((V)("#7d94a2")), ((V)("#4fa6d0"))), Arr(((V)("#dfe4e6")), ((V)("#ffffff"))), Arr(((V)("#7f9488")), ((V)("#4f8a6a")))));
MAPGRASS_35 = ((V)("M88 248 C82 176 146 84 266 68 C384 54 518 58 590 68 C618 72 616 140 650 170 C684 200 784 190 782 228 C772 298 708 356 558 364 C420 372 266 370 170 346 C114 332 92 294 88 248 Z"));
MAPROAD_36 = ((V)("M378 280 C374 310 358 336 345 366 L343 384 L407 384 L405 366 C401 340 415 312 413 280 Z M574 262 C590 260 596 264 604 266 L602 292 C590 288 584 286 574 284 Z"));
MAPDEAD_37 = Lit(ref _sh[35], _ln[35], ((V)("#6c6746")), ((V)("#c4b896")), ((V)("#9fb0b2")), ((V)("#5f7682")), ((V)("#8f7f58")), ((V)("#4f4230")));
MTB_38 = Arr(Arr(((V)(124D)), ((V)(182D)), ((V)(1.1))), Arr(((V)(566D)), ((V)(128D)), ((V)(1D))));
MTF_39 = Arr(Arr(((V)(118D)), ((V)(252D)), ((V)(0.65))), Arr(((V)(160D)), ((V)(300D)), ((V)(0.9))), Arr(((V)(232D)), ((V)(336D)), ((V)(0.75))), Arr(((V)(500D)), ((V)(338D)), ((V)(0.75))));
MBU_40 = Arr(Arr(((V)(196D)), ((V)(276D)), ((V)(12D)), ((V)(7D))), Arr(((V)(314D)), ((V)(278D)), ((V)(10D)), ((V)(6D))), Arr(((V)(474D)), ((V)(278D)), ((V)(10D)), ((V)(6D))), Arr(((V)(574D)), ((V)(276D)), ((V)(11D)), ((V)(7D))));
natSS_41 = Fn((V _arrowThis727, int _argc718, V a_724, V b_725, V x_726, V _a723, V[] _rest719) => {
double t_728 = 0;
t_728 = Max(0D, Min(1D, ((ToNum(x_726) - ToNum(a_724)) / (ToNum(b_725) - ToNum(a_724)))));
return ((V)(((t_728 * t_728) * (3D - (2D * t_728)))));
return default;
}, 3, "", true);
n1_42 = Fn((V _arrowThis736, int _argc729, V x_735, V _a732, V _a733, V _a734, V[] _rest730) => {
MC[] _mc737 = _mc;
return InvokeC(((V)((Round((ToNum(x_735) * 10D)) / 10D))), "toString", ref _mc737[94]);
}, 1, "", true);
natE_44 = Fn((V _arrowThis749, int _argc738, V x_744, V y_745, V rx_746, V ry_747, V[] _rest739) => {
double c_750 = 0;
double s2_751 = 0;
V a_748 = default;
a_748 = (_argc738 > 4 ? _rest739[0] : V.Undef);
c_750 = FdLibm.Cos(ToNum(a_748));
s2_751 = FdLibm.Sin(ToNum(a_748));
return ((V)(JsStrBuf.Begin().S("M").V(Call(n1_42, V.Undef, ((V)((ToNum(x_744) - (ToNum(rx_746) * c_750)))))).S(" ").V(Call(n1_42, V.Undef, ((V)((ToNum(y_745) - (ToNum(rx_746) * s2_751)))))).S("a").V(Call(n1_42, V.Undef, rx_746)).S(" ").V(Call(n1_42, V.Undef, ry_747)).S(" ").N(Round((ToNum(a_748) * 57.3))).S(" 1 0 ").V(Call(n1_42, V.Undef, ((V)(((2D * ToNum(rx_746)) * c_750))))).S(" ").V(Call(n1_42, V.Undef, ((V)(((2D * ToNum(rx_746)) * s2_751))))).S("a").V(Call(n1_42, V.Undef, rx_746)).S(" ").V(Call(n1_42, V.Undef, ry_747)).S(" ").N(Round((ToNum(a_748) * 57.3))).S(" 1 0 ").V(Call(n1_42, V.Undef, ((V)((((-2D) * ToNum(rx_746)) * c_750))))).S(" ").V(Call(n1_42, V.Undef, ((V)((((-2D) * ToNum(rx_746)) * s2_751))))).S("Z").End()));
return default;
}, 5, "", true);
WIC_48 = Lit(ref _sh[36], _ln[36], Arr(((V)("Sunny")), ((V)("#e8a21c")), ((V)("M12 8a4 4 0 1 0 0.01 0Z M12 2.5v2 M12 19.5v2 M2.5 12h2 M19.5 12h2 M5.3 5.3l1.4 1.4 M17.3 17.3l1.4 1.4 M5.3 18.7l1.4-1.4 M17.3 6.7l1.4-1.4"))), Arr(((V)("Rainy")), ((V)("#3f7fc8")), ((V)("M7 15a4 4 0 0 1 .6-8A5 5 0 0 1 17 8a3.5 3.5 0 0 1 0 7Z M8.5 18l-1 3 M12.5 18l-1 3 M16.5 18l-1 3"))), Arr(((V)("Snowy")), ((V)("#4fa6d0")), ((V)("M12 3v18 M4.2 7.5l15.6 9 M4.2 16.5l15.6-9 M9.5 4.5 12 7l2.5-2.5 M9.5 19.5 12 17l2.5 2.5"))));
rnd_49 = Fn((V _arrowThis760, int _argc752, V i_758, V k_759, V _a756, V _a757, V[] _rest753) => {
double x_761 = 0;
x_761 = (FdLibm.Sin(((ToNum(i_758) * 127.1) + (ToNum(k_759) * 311.7))) * 43758.5453);
return ((V)((x_761 - System.Math.Floor(x_761))));
return default;
}, 2, "", true);
RAIN_50 = Array_from(Lit(ref _sh[37], _ln[37], ((V)(70D))), Fn((V _arrowThis770, int _argc762, V __768, V i_769, V _a766, V _a767, V[] _rest763) => {
MC[] _mc773 = _mc;
double x_771 = 0;
double d_772 = 0;
x_771 = Round((ToNum(Call(rnd_49, V.Undef, i_769, ((V)(1D)))) * 900D));
d_772 = (0.55 + (ToNum(Call(rnd_49, V.Undef, i_769, ((V)(2D)))) * 0.35));
return Lit(ref _sh[38], _ln[38], ((V)(JsStrBuf.Begin().S("r").V(i_769).End())), ((V)(JsStrBuf.Begin().N(x_771).S(" -20;").N((x_771 - 28D)).S(" 405").End())), ((V)(JsStrBuf.Begin().V(InvokeC(((V)(d_772)), "toFixed", ref _mc773[95], ((V)(2D)))).S("s").End())), ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((-ToNum(Call(rnd_49, V.Undef, i_769, ((V)(3D))))) * d_772))), "toFixed", ref _mc773[96], ((V)(2D)))).S("s").End())));
return default;
}, 2, "", true));
SNOW_51 = Array_from(Lit(ref _sh[39], _ln[39], ((V)(60D))), Fn((V _arrowThis782, int _argc774, V __780, V i_781, V _a778, V _a779, V[] _rest775) => {
MC[] _mc786 = _mc;
double x_783 = 0;
double w_784 = 0;
double d_785 = 0;
x_783 = Round(((ToNum(Call(rnd_49, V.Undef, i_781, ((V)(4D)))) * 870D) - 10D));
w_784 = (8D + (ToNum(Call(rnd_49, V.Undef, i_781, ((V)(5D)))) * 14D));
d_785 = (6D + (ToNum(Call(rnd_49, V.Undef, i_781, ((V)(6D)))) * 6D));
return Lit(ref _sh[40], _ln[40], ((V)(JsStrBuf.Begin().S("s").V(i_781).End())), InvokeC(((V)((1.2 + (ToNum(Call(rnd_49, V.Undef, i_781, ((V)(7D)))) * 1.9)))), "toFixed", ref _mc786[97], ((V)(1D))), ((V)(JsStrBuf.Begin().N(x_783).S(" -10;").N(H787((x_783 + w_784))).S(" 130;").N(H787((x_783 - w_784))).S(" 270;").N(H787((x_783 + (w_784 * 0.5)))).S(" 405").End())), ((V)(JsStrBuf.Begin().V(InvokeC(((V)(d_785)), "toFixed", ref _mc786[98], ((V)(1D)))).S("s").End())), ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((-ToNum(Call(rnd_49, V.Undef, i_781, ((V)(8D))))) * d_785))), "toFixed", ref _mc786[99], ((V)(1D)))).S("s").End())));
return default;
}, 2, "", true));
SPK_52 = Arr(Arr(((V)(44D)), ((V)(110D))), Arr(((V)(150D)), ((V)(150D))), Arr(((V)(560D)), ((V)(92D))), Arr(((V)(812D)), ((V)(238D))), Arr(((V)(290D)), ((V)(330D))), Arr(((V)(120D)), ((V)(340D))), Arr(((V)(740D)), ((V)(92D))), Arr(((V)(480D)), ((V)(30D))), Arr(((V)(620D)), ((V)(330D))), Arr(((V)(30D)), ((V)(330D))), Arr(((V)(130D)), ((V)(230D))), Arr(((V)(790D)), ((V)(330D))), Arr(((V)(250D)), ((V)(34D))), Arr(((V)(574D)), ((V)(300D))), Arr(((V)(660D)), ((V)(372D))), Arr(((V)(96D)), ((V)(60D))));
mp_53 = NewObj(3).Put("mapVals", Fn((V _self788, int _argc789, V GS_795, V _a792, V _a793, V _a794, V[] _rest790) => {
MC[] _mc817 = _mc;
IC[] _ic816 = _ic;
V X_796 = default;
V L_797 = default;
V cur_798 = default;
double tier_799 = 0;
V mx_800 = default;
V nAll_801 = default;
V nOpen_802 = default;
double f0_803 = 0;
double vit_804 = 0;
double f_805 = 0;
V sea_806 = default;
V SP_807 = default;
V dk_808 = default;
V mm_809 = default;
V W_810 = default;
V S_811 = default;
V going_812 = default;
V ml_813 = default;
V tiles_814 = default;
V gB_815 = default;
X_796 = GetC(_self788, "X", ref _ic816[218]);
L_797 = InvokeC(_self788, "lvl", ref _mc817[100]);
cur_798 = GetC(GetC(_self788, "state", ref _ic816[219]), "cur", ref _ic816[220]);
tier_799 = (LtN(L_797, 5D) ? 0D : (LtN(L_797, 15D) ? 1D : (LtN(L_797, 25D) ? 2D : 3D)));
mx_800 = Lit(ref _sh[41], _ln[41], ((tier_799 == 0D) ? V.True : V.False), ((tier_799 >= 1D) ? V.True : V.False), ((tier_799 >= 3D) ? V.True : V.False), ((V)(((tier_799 == 0D) ? "rotate(-7 493 66)" : "rotate(0)"))), ((V)(((tier_799 == 0D) ? "#b9cfdc" : "#9fd6f4"))), ((V)(((tier_799 == 0D) ? "#e4ecef" : "#e8f6fc"))), ((V)(((tier_799 == 0D) ? 0.4 : 1D))), ((V)(((tier_799 == 0D) ? "#e6eaec" : "#ffffff"))), ((V)(((tier_799 == 0D) ? "#bcc79a" : "#b6d99a"))), ((V)(((tier_799 == 0D) ? "#a9b67e" : "#9fcf7a"))), ((V)(((tier_799 == 0D) ? "#b88a6e" : ((tier_799 >= 3D) ? "#9a2a3a" : "#e3946a")))), ((V)(((tier_799 == 0D) ? "#8a6248" : ((tier_799 >= 3D) ? "#6a1a28" : "#c4651f")))), ((V)(((tier_799 == 0D) ? "#e0d4bc" : "#fbf1e2"))), ((V)(((tier_799 == 0D) ? "#c4b496" : "#e8d4b4"))), ((V)(((tier_799 == 0D) ? "#6a4a36" : ((tier_799 >= 3D) ? "#3f5bb8" : "#b25a38")))), ((V)(((tier_799 == 0D) ? "#d9cdb5" : ((tier_799 >= 3D) ? "#ffd66b" : "#fffaf1")))), GetIdx(Arr(((V)("Run-down house")), ((V)("Cozy home")), ((V)("Lovely home")), ((V)("Royal palace"))), tier_799));
nAll_801 = GetLen(GetC(X_796, "RKEYS", ref _ic816[221]));
nOpen_802 = GetLen(InvokeC(GetC(X_796, "RKEYS", ref _ic816[222]), "filter", ref _mc817[102], Fn((V _arrowThis825, int _argc818, V rk_824, V _a821, V _a822, V _a823, V[] _rest819) => {
MC[] _mc826 = _mc;
return InvokeC(_self788, "isOpen", ref _mc826[101], rk_824);
}, 1, "", true)));
f0_803 = Max(0D, Min(1D, ((ToNum(nOpen_802) - 1D) / Max(1D, (ToNum(nAll_801) - 1D)))));
vit_804 = Max(0D, Min(1D, ((ToNum(L_797) - 1D) / 29D)));
f_805 = Min(f0_803, vit_804);
sea_806 = InvokeC(_self788, "seasonNow", ref _mc817[103]);
SP_807 = GetK(SEASON_34, sea_806);
dk_808 = Fn((V _arrowThis834, int _argc827, V k_833, V _a830, V _a831, V _a832, V[] _rest828) => {
MC[] _mc836 = _mc;
IC[] _ic835 = _ic;
return (SEqS(sea_806, "snowy") ? GetI(GetK(SP_807, k_833), 0) : (SEqS(sea_806, "rainy") ? InvokeC(GetC(X_796, "K", ref _ic835[223]), "mix", ref _mc836[104], GetK(MAPDEAD_37, k_833), ((V)("#3a3c40")), ((V)(0.12))) : GetK(MAPDEAD_37, k_833)));
}, 1, "", true);
mm_809 = Fn((V _arrowThis844, int _argc837, V k_843, V _a840, V _a841, V _a842, V[] _rest838) => {
MC[] _mc846 = _mc;
IC[] _ic845 = _ic;
return InvokeC(GetC(X_796, "K", ref _ic845[224]), "mix", ref _mc846[105], (Truthy(GetK(MAPDEAD_37, k_843)) ? Call(dk_808, V.Undef, k_843) : GetI(GetK(SP_807, k_843), 0)), GetI(GetK(SP_807, k_843), 1), ((V)(vit_804)));
}, 1, "", true);
W_810 = GetK(WIC_48, sea_806);
Object_assign(mx_800, Lit(ref _sh[43], _ln[43], Call(mm_809, V.Undef, ((V)("grass"))), Call(mm_809, V.Undef, ((V)("sand"))), Call(mm_809, V.Undef, ((V)("sea0"))), Call(mm_809, V.Undef, ((V)("sea1"))), Call(mm_809, V.Undef, ((V)("tr0"))), Call(mm_809, V.Undef, ((V)("tr1"))), (SEqS(sea_806, "sunny") ? V.True : V.False), (SEqS(sea_806, "rainy") ? V.True : V.False), (SEqS(sea_806, "snowy") ? V.True : V.False), ((V)(H787((0.55 + (0.45 * f_805))))), ((V)(H787((0.25 + (0.5 * f_805))))), ((V)(H787(((SEqS(sea_806, "sunny") ? 0.5 : (SEqS(sea_806, "snowy") ? 0.3 : 0.08)) * f_805)))), (SEqS(sea_806, "rainy") ? ((V)("#c3cad1")) : GetC(mx_800, "cloud", ref _ic816[225])), RAIN_50, SNOW_51, GetI(W_810, 0), GetI(W_810, 1), GetI(W_810, 2), InvokeC(InvokeC(SPK_52, "slice", ref _mc817[109], ((V)(0D)), ((V)((SEqS(sea_806, "rainy") ? 0D : Round(((ToNum(GetLen(SPK_52)) * f_805) * (SEqS(sea_806, "sunny") ? 1D : 0.7))))))), "map", ref _mc817[110], Fn((V _arrowThis859, int _argc847, V _a849, V i_853, V _a851, V _a852, V[] _rest848) => {
MC[] _mc860 = _mc;
V x_856 = default;
V y_858 = default;
{ V _t854 = ListOf(_a849);
{ V _t855 = GetIdx(_t854, 0D);
x_856 = _t855; }
{ V _t857 = GetIdx(_t854, 1D);
y_858 = _t857; }
}
return Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("k").V(i_853).End())), ((V)(JsStrBuf.Begin().S("translate(").V(x_856).S(" ").V(y_858).S(") scale(").V(InvokeC(((V)((0.7 + (ToNum(Call(rnd_49, V.Undef, i_853, ((V)(9D)))) * 0.6)))), "toFixed", ref _mc860[106], ((V)(2D)))).S(")").End())), ((V)(JsStrBuf.Begin().V(InvokeC(((V)((2.2 + (ToNum(Call(rnd_49, V.Undef, i_853, ((V)(10D)))) * 1.6)))), "toFixed", ref _mc860[107], ((V)(1D)))).S("s").End())), ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((-ToNum(Call(rnd_49, V.Undef, i_853, ((V)(11D))))) * 3D))), "toFixed", ref _mc860[108], ((V)(1D)))).S("s").End())));
}, 2, "", true))));
SetC(mx_800, "seaBg", InvokeC(GetC(X_796, "K", ref _ic816[228]), "mix", ref _mc817[111], GetC(mx_800, "sea0", ref _ic816[226]), GetC(mx_800, "sea1", ref _ic816[227]), ((V)(0.6))), ref _ic816[229]);
SetC(mx_800, "sandD", InvokeC(GetC(X_796, "K", ref _ic816[231]), "mix", ref _mc817[112], GetC(mx_800, "sand", ref _ic816[230]), ((V)("#8a6a3a")), ((V)(0.16))), ref _ic816[232]);
Object_assign(mx_800, Lit(ref _sh[44], _ln[44], InvokeC(GetC(X_796, "K", ref _ic816[234]), "mix", ref _mc817[113], GetC(mx_800, "grass", ref _ic816[233]), ((V)("#ffffff")), ((V)((0.12 + (0.25 * f_805))))), InvokeC(GetC(X_796, "K", ref _ic816[236]), "mix", ref _mc817[114], GetC(mx_800, "grass", ref _ic816[235]), ((V)((SEqS(sea_806, "snowy") ? "#4a6070" : "#2f4a1a"))), ((V)(0.45))), InvokeC(GetC(X_796, "K", ref _ic816[238]), "mix", ref _mc817[115], GetC(mx_800, "grass", ref _ic816[237]), ((V)("#ffffff")), ((V)(0.18))), ((V)(((tier_799 == 0D) ? "rotate(-7 290 114)" : "rotate(0)"))), ((V)(0D)), ((V)(vit_804))));
{
V nk_861 = default;
nk_861 = ((V)(JsStrBuf.Begin().S("r4|").V(sea_806).S("|").V(InvokeC(((V)(vit_804)), "toFixed", ref _mc817[116], ((V)(3D)))).S("|").V(GetC(mx_800, "grass", ref _ic816[239])).V(GetC(mx_800, "tr0", ref _ic816[240])).V(GetC(mx_800, "tr1", ref _ic816[241])).End()));
if ((!(Truthy(GetC(_self788, "_nat", ref _ic816[242]))) || !SEq(GetC(GetC(_self788, "_nat", ref _ic816[243]), "k", ref _ic816[244]), nk_861))) {
SetC(_self788, "_nat", Object_assign(Lit(ref _sh[45], _ln[45], nk_861), Call(natMap_47, V.Undef, ((V)(vit_804)), mx_800, GetC(GetC(X_796, "K", ref _ic816[245]), "mix", ref _ic816[246]))), ref _ic816[247]);
}
}
S_811 = GetC(_self788, "state", ref _ic816[248]);
going_812 = GetC(S_811, "mapGo", ref _ic816[249]);
ml_813 = NewObj(0).V;
InvokeC(GetC(X_796, "RKEYS", ref _ic816[255]), "forEach", ref _mc817[122], Fn((V _arrowThis869, int _argc862, V rk_868, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc874 = _mc;
IC[] _ic875 = _ic;
V open_870 = default;
V sh_871 = default;
V P_872 = default;
V fac_873 = default;
open_870 = InvokeC(_self788, "isOpen", ref _mc874[117], rk_868);
sh_871 = (Truthy(open_870) ? InvokeC(_self788, "shellOf", ref _mc874[118], rk_868) : V.Null);
P_872 = (sh_871 is var _t876 && !Truthy(_t876) ? _t876 : GetC(sh_871, "P", ref _ic875[250]));
fac_873 = InvokeC(GetC(X_796, "K", ref _ic875[251]), "mix", ref _mc874[119], (GetK(RDOT_29, rk_868) is var _t877 && Truthy(_t877) ? _t877 : ((V)("#e3946a"))), ((V)("#fbf1e2")), ((V)(0.58)));
if ((tier_799 == 0D)) {
fac_873 = InvokeC(GetC(X_796, "K", ref _ic875[252]), "mix", ref _mc874[120], fac_873, ((V)("#c9bca4")), ((V)(0.45)));
}
SetK(ml_813, rk_868, Lit(ref _sh[46], _ln[46], (Truthy(open_870) ? fac_873 : ((V)("#b9ad98"))), (Truthy(open_870) ? InvokeC(GetC(X_796, "K", ref _ic875[254]), "mix", ref _mc874[121], (((P_872 is var _t878 && !Truthy(_t878) ? _t878 : GetC(P_872, "b0", ref _ic875[253])) is var _t879 && Truthy(_t879) ? _t879 : GetK(RDOT_29, rk_868)) is var _t880 && Truthy(_t880) ? _t880 : ((V)("#e3946a"))), ((V)("#fff1c0")), ((V)(0.4))) : ((V)("#4a3f36"))), ((V)((Truthy(open_870) ? 1D : 0.25))), open_870));
return default;
}, 1, "", true));
tiles_814 = InvokeC(InvokeC(GetC(X_796, "RKEYS", ref _ic816[284]), "filter", ref _mc817[134], Fn((V _arrowThis978, int _argc971, V rk_977, V _a974, V _a975, V _a976, V[] _rest972) => {
return GetK(MAPB_33, rk_977);
}, 1, "", true)), "map", ref _mc817[135], Fn((V _arrowThis888, int _argc881, V rk_887, V _a884, V _a885, V _a886, V[] _rest882) => {
MC[] _mc901 = _mc;
IC[] _ic902 = _ic;
V B_889 = default;
V open_890 = default;
V lk_891 = default;
V here_892 = default;
V nk_893 = default;
V n_894 = default;
V hv_895 = default;
V x_896 = default;
V y_897 = default;
V w_898 = default;
V h_899 = default;
V LS_900 = default;
B_889 = GetK(MAPB_33, rk_887);
open_890 = InvokeC(_self788, "isOpen", ref _mc901[123], rk_887);
lk_891 = GetC(GetK(GetC(X_796, "ROOMS", ref _ic902[256]), rk_887), "unlock", ref _ic902[257]);
here_892 = InvokeC(GetC(_self788, "cs", ref _ic902[259]), "filter", ref _mc901[124], Fn((V _arrowThis910, int _argc903, V o_909, V _a906, V _a907, V _a908, V[] _rest904) => {
IC[] _ic911 = _ic;
return (SEq(GetC(o_909, "room", ref _ic911[258]), rk_887) ? V.True : V.False);
}, 1, "", true));
nk_893 = GetK(FIX_27, rk_887);
n_894 = (Truthy(nk_893) ? GetLen(InvokeC(GetC(_self788, "cs", ref _ic902[261]), "filter", ref _mc901[125], Fn((V _arrowThis919, int _argc912, V o_918, V _a915, V _a916, V _a917, V[] _rest913) => {
IC[] _ic920 = _ic;
return (LtN(GetK(GetC(o_918, "N", ref _ic920[260]), nk_893), 40D) ? V.True : V.False);
}, 1, "", true))) : ((V)(0D)));
hv_895 = ((SEq(GetC(S_811, "mapHov", ref _ic902[262]), rk_887) || SEq(going_812, rk_887)) ? V.True : V.False);
{ V _t921 = GetC(B_889, "lk", ref _ic902[263]);
{ V _t922 = ListOf(_t921);
{ V _t923 = GetIdx(_t922, 0D);
x_896 = _t923; }
{ V _t924 = GetIdx(_t922, 1D);
y_897 = _t924; }
{ V _t925 = GetIdx(_t922, 2D);
w_898 = _t925; }
{ V _t926 = GetIdx(_t922, 3D);
h_899 = _t926; }
} }
LS_900 = (Truthy(InvokeC(Arr(((V)("clouds")), ((V)("blueprint")), ((V)("construction")), ((V)("faded")), ((V)("ruined"))), "includes", ref _mc901[126], GetC(GetC(_self788, "props", ref _ic902[266]), "lockStyle", ref _ic902[267]))) ? GetC(GetC(_self788, "props", ref _ic902[264]), "lockStyle", ref _ic902[265]) : ((V)("planks")));
return Object_assign(Invoke(_self788, "lockVals", rk_887, LS_900, B_889, lk_891, open_890), Lit(ref _sh[50], _ln[50], rk_887, GetC(B_889, "sil", ref _ic902[268]), GetI(GetC(B_889, "lab", ref _ic902[269]), 0), GetI(GetC(B_889, "lab", ref _ic902[270]), 1), ((V)((Truthy((hv_895 is var _t927 && !Truthy(_t927) ? _t927 : open_890)) ? 1D : 0D))), ((V)((Truthy(open_890) ? 0D : 1D))), ((V)((Truthy(hv_895) ? 1.12 : 1D))), ((V)((Truthy(hv_895) ? (Truthy(open_890) ? "#ffe9a0" : (SEqS(LS_900, "planks") ? "#f3d9cf" : "#fff1c9")) : "#fff6e2"))), ((V)(JsStrBuf.Begin().S("M").V(Add(x_896, ((V)(6D)))).S(" ").N(H787(ToNum(Add(y_897, ((V)((ToNum(h_899) * 0.3))))))).S(" L").N((ToNum(Add(x_896, w_898)) - 6D)).S(" ").N(H787(ToNum(Add(y_897, ((V)((ToNum(h_899) * 0.58))))))).S(" M").V(Add(x_896, ((V)(8D)))).S(" ").N(H787(ToNum(Add(y_897, ((V)((ToNum(h_899) * 0.78))))))).S(" L").N((ToNum(Add(x_896, w_898)) - 8D)).S(" ").N(H787(ToNum(Add(y_897, ((V)((ToNum(h_899) * 0.42))))))).End())), (!(Truthy(open_890)) ? V.True : V.False), ((V)(JsStrBuf.Begin().S("Lv ").V(lk_891).End())), GetK(RLAB_28, rk_887), (SEq(rk_887, cur_798) ? V.True : V.False), ((V)((Truthy((open_890 is var _t928 && Truthy(_t928) ? _t928 : (!SEqS(LS_900, "planks") ? V.True : V.False))) ? "pointer" : "not-allowed"))), Fn((V _arrowThis935, int _argc929, V _a931, V _a932, V _a933, V _a934, V[] _rest930) => {
MC[] _mc936 = _mc;
return InvokeC(_self788, "mapPick", ref _mc936[127], rk_887);
}, 0, "go", true), Fn((V _arrowThis943, int _argc937, V _a939, V _a940, V _a941, V _a942, V[] _rest938) => {
MC[] _mc945 = _mc;
IC[] _ic944 = _ic;
if (!SEq(GetC(GetC(_self788, "state", ref _ic944[271]), "mapHov", ref _ic944[272]), rk_887)) {
InvokeC(_self788, "setState", ref _mc945[128], Lit(ref _sh[47], _ln[47], rk_887));
}
return default;
}, 0, "hov", true), Fn((V _arrowThis952, int _argc946, V _a948, V _a949, V _a950, V _a951, V[] _rest947) => {
MC[] _mc954 = _mc;
IC[] _ic953 = _ic;
if (SEq(GetC(GetC(_self788, "state", ref _ic953[273]), "mapHov", ref _ic953[274]), rk_887)) {
InvokeC(_self788, "setState", ref _mc954[129], Lit(ref _sh[48], _ln[48], V.Null));
}
return default;
}, 0, "unhov", true), ((V)(ToStrS(n_894))), (open_890 is var _t955 && !Truthy(_t955) ? _t955 : (GtN(n_894, 0D) ? V.True : V.False)), (Truthy(nk_893) ? GetC(GetK(NEED_26, nk_893), "col", ref _ic902[275]) : ((V)("#000"))), (Truthy(nk_893) ? GetC(GetK(NEED_26, nk_893), "ic", ref _ic902[276]) : ((V)(""))), InvokeC(InvokeC(here_892, "slice", ref _mc901[132], ((V)(0D)), ((V)(3D))), "map", ref _mc901[133], Fn((V _arrowThis963, int _argc956, V o_962, V _a959, V _a960, V _a961, V[] _rest957) => {
MC[] _mc966 = _mc;
IC[] _ic967 = _ic;
V lw_964 = default;
V src_965 = default;
lw_964 = InvokeC(_self788, "lowest", ref _mc966[130], o_962);
src_965 = ((V)(""));
try {
src_965 = (InvokeC(GetC(GV("window", ref _ic967[278]), "SquishSquad", ref _ic967[279]), "src", ref _mc966[131], GetC(o_962, "id", ref _ic967[277])) is var _t968 && Truthy(_t968) ? _t968 : ((V)("")));
} catch (System.Exception _ex969) {
V e_970 = default;
e_970 = Caught(_ex969);

}
return Lit(ref _sh[49], _ln[49], GetC(o_962, "key", ref _ic967[280]), ((V)((Truthy(src_965) ? JsStrBuf.Begin().S("url(\"").V(src_965).S("\")").End() : "none"))), (LtN(GetK(GetC(o_962, "N", ref _ic967[281]), lw_964), 35D) ? V.True : V.False), GetC(GetK(NEED_26, lw_964), "col", ref _ic967[282]), GetC(o_962, "name", ref _ic967[283]));
return default;
}, 1, "", true)), (GtN(GetLen(here_892), 3D) ? V.True : V.False), ((V)(JsStrBuf.Begin().S("+").N((ToNum(GetLen(here_892)) - 3D)).End()))));
return default;
}, 1, "", true));
gB_815 = (going_812 is var _t979 && !Truthy(_t979) ? _t979 : GetK(MAPB_33, going_812));
return Lit(ref _sh[51], _ln[51], mx_800, ml_813, tiles_814, ((V)((Truthy(gB_815) ? JsStrBuf.Begin().V(GetI(GetC(gB_815, "c", ref _ic816[285]), 0)).S("px ").V(GetI(GetC(gB_815, "c", ref _ic816[286]), 1)).S("px").End() : "50% 50%"))), ((V)((Truthy(gB_815) ? "scale(2.6)" : (Truthy(GetC(S_811, "mapIn", ref _ic816[287])) ? "scale(1)" : "scale(0.92)")))), ((V)((Truthy((GetC(S_811, "mapIn", ref _ic816[288]) is var _t980 && Truthy(_t980) ? _t980 : gB_815)) ? 1D : 0D))), ((V)((Truthy(gB_815) ? 1D : 0D))));
return default;
}, 1, "mapVals", false)).Put("lockVals", Fn((V _self981, int _argc982, V rk_988, V LS_989, V B_990, V lk_991, V[] _rest983) => {
MC[] _mc1014 = _mc;
IC[] _ic1008 = _ic;
V x_993 = default;
V y_994 = default;
V w_995 = default;
V h_996 = default;
V cx_997 = default;
V cy_998 = default;
double s_999 = 0;
V sc_1000 = default;
V puffs_1001 = default;
V wisps_1002 = default;
V P_1003 = default;
V X0_1004 = default;
V Y0_1005 = default;
V chip_1006 = default;
V open_992 = default;
open_992 = (_argc982 > 4 ? _rest983[0] : V.Undef);
{ V _t1007 = GetC(B_990, "lk", ref _ic1008[289]);
{ V _t1009 = ListOf(_t1007);
{ V _t1010 = GetIdx(_t1009, 0D);
x_993 = _t1010; }
{ V _t1011 = GetIdx(_t1009, 1D);
y_994 = _t1011; }
{ V _t1012 = GetIdx(_t1009, 2D);
w_995 = _t1012; }
{ V _t1013 = GetIdx(_t1009, 3D);
h_996 = _t1013; }
} }
cx_997 = Add(x_993, ((V)((ToNum(w_995) / 2D))));
cy_998 = Add(y_994, ((V)((ToNum(h_996) / 2D))));
s_999 = Max(0.72, Min(1.1, (ToNum(h_996) / 64D)));
sc_1000 = InvokeC(((V)(s_999)), "toFixed", ref _mc1014[136], ((V)(2D)));
puffs_1001 = Arr();
wisps_1002 = Arr();
if (SEqS(LS_989, "clouds")) {
V sd_1015 = default;
V hs_1016 = default;
V bb_1017 = default;
double bx_1018 = 0;
double by_1019 = 0;
double bw_1020 = 0;
double bh_1021 = 0;
double rr_1022 = 0;
double nx_1023 = 0;
double ny_1024 = 0;
V add_1025 = default;
double k_1026 = 0;
double nt_1027 = 0;
double ns_1028 = 0;
sd_1015 = InvokeC(new ArrBuilder().Spread(rk_988).V, "reduce", ref _mc1014[138], Fn((V _arrowThis1037, int _argc1029, V a_1035, V ch_1036, V _a1033, V _a1034, V[] _rest1030) => {
MC[] _mc1038 = _mc;
return Add(a_1035, ((V)((ToNum(InvokeC(ch_1036, "charCodeAt", ref _mc1038[137], ((V)(0D)))) * 7.3))));
}, 2, "", true), ((V)(0D)));
hs_1016 = Fn((V _arrowThis1047, int _argc1039, V a_1045, V b_1046, V _a1043, V _a1044, V[] _rest1040) => {
double v_1048 = 0;
v_1048 = (FdLibm.Sin(ToNum(Add(((V)(((ToNum(a_1045) * 127.1) + (ToNum(b_1046) * 311.7)))), sd_1015))) * 43758.5453);
return ((V)((v_1048 - System.Math.Floor(v_1048))));
return default;
}, 2, "", true);
bb_1017 = InvokeC(_self981, "silBox", ref _mc1014[139], GetC(B_990, "sil", ref _ic1008[290]));
bx_1018 = (ToNum(GetI(bb_1017, 0)) - 4D);
by_1019 = (ToNum(GetI(bb_1017, 1)) - 4D);
bw_1020 = ((ToNum(GetI(bb_1017, 2)) - ToNum(GetI(bb_1017, 0))) + 8D);
bh_1021 = ((ToNum(GetI(bb_1017, 3)) - ToNum(GetI(bb_1017, 1))) + 8D);
rr_1022 = Max(10D, Min(22D, (Min(bw_1020, bh_1021) * 0.32)));
nx_1023 = Max(2D, System.Math.Ceiling((bw_1020 / (rr_1022 * 1.05))));
ny_1024 = Max(1D, System.Math.Ceiling((bh_1021 / (rr_1022 * 1.05))));
add_1025 = Fn((V _arrowThis1059, int _argc1049, V px_1055, V py_1056, V r_1057, V k_1058, V[] _rest1050) => {
MC[] _mc1060 = _mc;
return PushC(puffs_1001, ref _mc1060[140], Lit(ref _sh[52], _ln[52], ((V)(JsStrBuf.Begin().V(rk_988).S("p").V(k_1058).End())), ((V)(H787(ToNum(px_1055)))), ((V)(H787(ToNum(py_1056)))), ((V)(H787(ToNum(Add(r_1057, ((V)(2.2))))))), ((V)(H787(ToNum(r_1057)))), ((V)(H787((ToNum(py_1056) - (ToNum(r_1057) * 0.18))))), ((V)(H787((ToNum(r_1057) * 0.78))))));
}, 4, "", true);
k_1026 = 0D;
{
double j_1061 = 0;
j_1061 = 0D;
while (true) {
if (!((j_1061 < ny_1024))) break;
{
double i_1063 = 0;
i_1063 = 0D;
while (true) {
if (!((i_1063 < nx_1023))) break;
Call(add_1025, V.Undef, ((V)(((bx_1018 + (((i_1063 + 0.5) * bw_1020) / nx_1023)) + (((ToNum(Call(hs_1016, V.Undef, ((V)(i_1063)), ((V)(j_1061)))) - 0.5) * rr_1022) * 0.7)))), ((V)(((by_1019 + (((j_1061 + 0.5) * bh_1021) / ny_1024)) + (((ToNum(Call(hs_1016, V.Undef, ((V)(j_1061)), ((V)((i_1063 + 9D))))) - 0.5) * rr_1022) * 0.6)))), ((V)((rr_1022 * (0.8 + (ToNum(Call(hs_1016, V.Undef, ((V)((i_1063 + 3D))), ((V)((j_1061 + 5D))))) * 0.55))))), ((V)(k_1026++)));
i_1063++;
}
}
j_1061++;
}
}
nt_1027 = Max(3D, Round((bw_1020 / (rr_1022 * 0.95))));
{
double i_1065 = 0;
i_1065 = 0D;
while (true) {
if (!((i_1065 <= nt_1027))) break;
Call(add_1025, V.Undef, ((V)(((bx_1018 + ((i_1065 * bw_1020) / nt_1027)) + (((ToNum(Call(hs_1016, V.Undef, ((V)(i_1065)), ((V)(41D)))) - 0.5) * rr_1022) * 0.5)))), ((V)(((by_1019 + (rr_1022 * 0.15)) - ((ToNum(Call(hs_1016, V.Undef, ((V)(i_1065)), ((V)(77D)))) * rr_1022) * 0.55)))), ((V)((rr_1022 * (0.55 + (ToNum(Call(hs_1016, V.Undef, ((V)(i_1065)), ((V)(31D)))) * 0.75))))), ((V)(k_1026++)));
i_1065++;
}
}
{
double i_1067 = 0;
i_1067 = 0D;
while (true) {
if (!((i_1067 <= nt_1027))) break;
Call(add_1025, V.Undef, ((V)((bx_1018 + ((i_1067 * bw_1020) / nt_1027)))), ((V)(((by_1019 + bh_1021) - (rr_1022 * 0.3)))), ((V)((rr_1022 * (0.55 + (ToNum(Call(hs_1016, V.Undef, ((V)(i_1067)), ((V)(53D)))) * 0.3))))), ((V)(k_1026++)));
i_1067++;
}
}
ns_1028 = Max(1D, Round((bh_1021 / (rr_1022 * 1.2))));
{
double j_1069 = 0;
j_1069 = 0D;
while (true) {
if (!((j_1069 <= ns_1028))) break;
Call(add_1025, V.Undef, ((V)(((bx_1018 + (rr_1022 * 0.1)) - ((ToNum(Call(hs_1016, V.Undef, ((V)(j_1069)), ((V)(61D)))) * rr_1022) * 0.3)))), ((V)((by_1019 + ((j_1069 * bh_1021) / ns_1028)))), ((V)((rr_1022 * (0.55 + (ToNum(Call(hs_1016, V.Undef, ((V)(j_1069)), ((V)(67D)))) * 0.45))))), ((V)(k_1026++)));
Call(add_1025, V.Undef, ((V)((((bx_1018 + bw_1020) - (rr_1022 * 0.1)) + ((ToNum(Call(hs_1016, V.Undef, ((V)(j_1069)), ((V)(71D)))) * rr_1022) * 0.3)))), ((V)((by_1019 + ((j_1069 * bh_1021) / ns_1028)))), ((V)((rr_1022 * (0.55 + (ToNum(Call(hs_1016, V.Undef, ((V)(j_1069)), ((V)(73D)))) * 0.45))))), ((V)(k_1026++)));
j_1069++;
}
}
InvokeC(Arr(Arr(((V)(0.85)), ((V)((-0.25))), ((V)(0.42))), Arr(((V)(0.08)), ((V)(0.15)), ((V)(0.32)))), "forEach", ref _mc1014[143], Fn((V _arrowThis1085, int _argc1071, V _a1073, V i_1077, V _a1075, V _a1076, V[] _rest1072) => {
MC[] _mc1089 = _mc;
double r_1086 = 0;
double px_1087 = 0;
double py_1088 = 0;
V a_1080 = default;
V b_1082 = default;
V f_1084 = default;
{ V _t1078 = ListOf(_a1073);
{ V _t1079 = GetIdx(_t1078, 0D);
a_1080 = _t1079; }
{ V _t1081 = GetIdx(_t1078, 1D);
b_1082 = _t1081; }
{ V _t1083 = GetIdx(_t1078, 2D);
f_1084 = _t1083; }
}
r_1086 = (rr_1022 * ToNum(f_1084));
px_1087 = ((bx_1018 + (bw_1020 * ToNum(a_1080))) + (Truthy(i_1077) ? (-rr_1022) : rr_1022));
py_1088 = (by_1019 + (bh_1021 * ToNum(b_1082)));
PushC(wisps_1002, ref _mc1089[142], Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().V(rk_988).S("w").V(i_1077).End())), ((V)(H787(px_1087))), ((V)(H787(py_1088))), ((V)(H787((r_1086 + 2D)))), ((V)(H787(r_1086))), ((V)(H787((px_1087 + (r_1086 * 1.1))))), ((V)(H787((r_1086 * 0.75)))), ((V)(H787(((r_1086 * 0.75) + 2D)))), ((V)((Truthy(i_1077) ? "0 0;-7 0;0 0" : "0 0;8 0;0 0"))), ((V)(JsStrBuf.Begin().V(InvokeC(((V)((6D + (ToNum(Call(hs_1016, V.Undef, i_1077, ((V)(91D)))) * 3D)))), "toFixed", ref _mc1089[141], ((V)(1D)))).S("s").End()))));
return default;
}, 2, "", true));
}
P_1003 = Fn((V _arrowThis1098, int _argc1090, V a_1096, V b_1097, V _a1094, V _a1095, V[] _rest1091) => {
return ((V)(JsStrBuf.Begin().N(H787(ToNum(Add(x_993, ((V)((ToNum(w_995) * ToNum(a_1096)))))))).S(" ").N(H787(ToNum(Add(y_994, ((V)((ToNum(h_996) * ToNum(b_1097)))))))).End()));
}, 2, "", true);
X0_1004 = Fn((V _arrowThis1106, int _argc1099, V a_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
return ((V)(H787(ToNum(Add(x_993, ((V)((ToNum(w_995) * ToNum(a_1105)))))))));
}, 1, "", true);
Y0_1005 = Fn((V _arrowThis1114, int _argc1107, V b_1113, V _a1110, V _a1111, V _a1112, V[] _rest1108) => {
return ((V)(H787(ToNum(Add(y_994, ((V)((ToNum(h_996) * ToNum(b_1113)))))))));
}, 1, "", true);
chip_1006 = (Truthy(open_992) ? Lit(ref _sh[54], _ln[54], (false ? V.True : V.False), ((V)("")), ((V)("transparent")), ((V)("#000"))) : (SEqS(LS_989, "blueprint") ? Lit(ref _sh[55], _ln[55], (true ? V.True : V.False), ((V)(JsStrBuf.Begin().S("Coming \u00b7 Lv ").V(lk_991).End())), ((V)("#3d7fc4")), ((V)("#ffffff"))) : (SEqS(LS_989, "faded") ? Lit(ref _sh[56], _ln[56], (true ? V.True : V.False), ((V)(JsStrBuf.Begin().S("Lv ").V(lk_991).End())), ((V)("#e9e2d6")), ((V)("#8a7f70"))) : (SEqS(LS_989, "ruined") ? Lit(ref _sh[57], _ln[57], (true ? V.True : V.False), ((V)(JsStrBuf.Begin().S("Lv ").V(lk_991).End())), ((V)("#2a1d14")), ((V)("#e0b07a"))) : Lit(ref _sh[58], _ln[58], (false ? V.True : V.False), ((V)("")), ((V)("transparent")), ((V)("#000")))))));
return Object_assign(Lit(ref _sh[62], _ln[62], Lit(ref _sh[59], _ln[59], (SEqS(LS_989, "planks") ? V.True : V.False), (SEqS(LS_989, "clouds") ? V.True : V.False), (SEqS(LS_989, "blueprint") ? V.True : V.False), (SEqS(LS_989, "construction") ? V.True : V.False), (SEqS(LS_989, "faded") ? V.True : V.False), (SEqS(LS_989, "ruined") ? V.True : V.False)), ((!(Truthy(open_992)) && SEqS(LS_989, "planks")) ? V.True : V.False), ((V)(((!(Truthy(open_992)) && SEqS(LS_989, "faded")) ? "#9a8f80" : ((!(Truthy(open_992)) && SEqS(LS_989, "ruined")) ? "#6b5a48" : "#5b3418")))), ((V)(JsStrBuf.Begin().S("LV ").V(lk_991).End())), puffs_1001, wisps_1002, ((V)(JsStrBuf.Begin().S("M").V(Call(P_1003, V.Undef, ((V)(0.62)), ((V)(0.06)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.57)), ((V)(0.24)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.66)), ((V)(0.38)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.6)), ((V)(0.56)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.69)), ((V)(0.72)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.64)), ((V)(0.9)))).S(" M").V(Call(P_1003, V.Undef, ((V)(0.66)), ((V)(0.38)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.78)), ((V)(0.48)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.86)), ((V)(0.44)))).S(" M").V(Call(P_1003, V.Undef, ((V)(0.6)), ((V)(0.56)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.5)), ((V)(0.64)))).S(" M").V(Call(P_1003, V.Undef, ((V)(0.1)), ((V)(0.94)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.19)), ((V)(0.76)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.15)), ((V)(0.62)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.26)), ((V)(0.52)))).End())), Call(Fn((V _arrowThis1121, int _argc1115, V _a1117, V _a1118, V _a1119, V _a1120, V[] _rest1116) => {
MC[] _mc1136 = _mc;
double L_1122 = 0;
V ox_1123 = default;
V oy_1124 = default;
V A_1125 = default;
V pt_1126 = default;
V d_1127 = default;
L_1122 = (Min(ToNum(w_995), ToNum(h_996)) * 0.34);
ox_1123 = Add(x_993, ((V)(2D)));
oy_1124 = Add(y_994, ((V)(2D)));
A_1125 = InvokeC(Arr(((V)(0D)), ((V)(22D)), ((V)(45D)), ((V)(68D)), ((V)(90D))), "map", ref _mc1136[144], Fn((V _arrowThis1135, int _argc1128, V d_1134, V _a1131, V _a1132, V _a1133, V[] _rest1129) => {
return ((V)(((ToNum(d_1134) * System.Math.PI) / 180D)));
}, 1, "", true));
pt_1126 = FnTup((V _arrowThis1145, int _argc1137, V r_1143, V a_1144, V _a1141, V _a1142, V[] _rest1138) => {
return new Tup(((V)(H787(ToNum(Add(ox_1123, ((V)((FdLibm.Cos(ToNum(a_1144)) * ToNum(r_1143))))))))), ((V)(H787(ToNum(Add(oy_1124, ((V)((FdLibm.Sin(ToNum(a_1144)) * ToNum(r_1143))))))))));
}, 2, "", true);
d_1127 = InvokeC(InvokeC(A_1125, "map", ref _mc1136[146], Fn((V _arrowThis1153, int _argc1146, V a_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1154 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(ox_1123).S(" ").V(oy_1124).S(" L").V(InvokeC(Call(pt_1126, V.Undef, ((V)(L_1122)), a_1152), "join", ref _mc1154[145], ((V)(" ")))).End()));
}, 1, "", true)), "join", ref _mc1136[147], ((V)(" ")));
InvokeC(Arr(((V)(0.35)), ((V)(0.65)), ((V)(0.95))), "forEach", ref _mc1136[151], Fn((V _arrowThis1162, int _argc1155, V f_1161, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
MC[] _mc1169 = _mc;
double r_1163 = 0;
r_1163 = (L_1122 * ToNum(f_1161));
{
double k_1164 = 0;
k_1164 = 0D;
while (true) {
if (!((k_1164 < (ToNum(GetLen(A_1125)) - 1D)))) break;
V p_1166 = default;
V q_1167 = default;
V m_1168 = default;
p_1166 = Call(pt_1126, V.Undef, ((V)(r_1163)), GetIdx(A_1125, k_1164));
q_1167 = Call(pt_1126, V.Undef, ((V)(r_1163)), GetIdx(A_1125, (k_1164 + 1D)));
m_1168 = Call(pt_1126, V.Undef, ((V)((r_1163 * 0.82))), ((V)((ToNum(Add(GetIdx(A_1125, k_1164), GetIdx(A_1125, (k_1164 + 1D)))) / 2D))));
d_1127 = ((V)(JsStrBuf.Begin().V(d_1127).S(" M").V(InvokeC(p_1166, "join", ref _mc1169[148], ((V)(" ")))).S(" Q").V(InvokeC(m_1168, "join", ref _mc1169[149], ((V)(" ")))).S(" ").V(InvokeC(q_1167, "join", ref _mc1169[150], ((V)(" ")))).End()));
k_1164++;
}
}
return default;
}, 1, "", true));
return d_1127;
return default;
}, 0, "", true), V.Undef), ((V)(JsStrBuf.Begin().S("translate(").V(Call(X0_1004, V.Undef, ((V)(0.3)))).S(" ").V(Call(Y0_1005, V.Undef, ((V)(0.14)))).S(") rotate(-28)").End())), ((V)(H787((ToNum(h_996) * 0.72)))), Call(Fn((V _arrowThis1176, int _argc1170, V _a1172, V _a1173, V _a1174, V _a1175, V[] _rest1171) => {
double l_1177 = 0;
l_1177 = H787((ToNum(h_996) * 0.72));
return ((V)(JsStrBuf.Begin().S("M-4 0 H4 V").N(H787((l_1177 - 5D))).S(" L2 ").N(l_1177).S(" L0 ").N(H787((l_1177 - 6D))).S(" L-2 ").N(H787((l_1177 - 1D))).S(" L-4 ").N(H787((l_1177 - 4D))).S(" Z").End()));
return default;
}, 0, "", true), V.Undef), ((V)(JsStrBuf.Begin().S("translate(").V(Call(X0_1004, V.Undef, ((V)(0.18)))).S(" ").N(H787((ToNum(Add(y_994, h_996)) - 6D))).S(") rotate(-8)").End())), ((V)(H787((ToNum(w_995) * 0.34)))), InvokeC(Arr(Arr(((V)(0.74)), ((V)(0D))), Arr(((V)(0.8)), ((V)(1D))), Arr(((V)(0.85)), ((V)(0D))), Arr(((V)(0.9)), ((V)(1D)))), "map", ref _mc1014[153], Fn((V _arrowThis1190, int _argc1178, V _a1180, V i_1184, V _a1182, V _a1183, V[] _rest1179) => {
MC[] _mc1191 = _mc;
V a_1187 = default;
V k_1189 = default;
{ V _t1185 = ListOf(_a1180);
{ V _t1186 = GetIdx(_t1185, 0D);
a_1187 = _t1186; }
{ V _t1188 = GetIdx(_t1185, 1D);
k_1189 = _t1188; }
}
return Lit(ref _sh[60], _ln[60], ((V)(JsStrBuf.Begin().V(rk_988).S("r").V(i_1184).End())), ((V)(JsStrBuf.Begin().S("translate(").V(Call(X0_1004, V.Undef, a_1187)).S(" ").N(H787(((ToNum(Add(y_994, h_996)) - 2D) - (ToNum(k_1189) * 2D)))).S(") rotate(").N(((ToNum(i_1184) * 37D) % 60D)).S(")").End())), InvokeC(((V)((2.4 + ((ToNum(i_1184) % 2D) * 1.4)))), "toFixed", ref _mc1191[152], ((V)(1D))));
}, 2, "", true)), InvokeC(Arr(((V)(0.22)), ((V)(0.44)), ((V)(0.7)), ((V)(0.86))), "map", ref _mc1014[156], Fn((V _arrowThis1200, int _argc1192, V a_1198, V i_1199, V _a1196, V _a1197, V[] _rest1193) => {
MC[] _mc1201 = _mc;
return Lit(ref _sh[61], _ln[61], ((V)(JsStrBuf.Begin().V(rk_988).S("d").V(i_1199).End())), Call(X0_1004, V.Undef, a_1198), ((V)(JsStrBuf.Begin().N(H787(ToNum(Add(y_994, ((V)(4D)))))).S(";").N(H787((ToNum(Add(y_994, h_996)) - 4D))).End())), ((V)(JsStrBuf.Begin().V(InvokeC(((V)((3.2 + (ToNum(i_1199) * 0.7)))), "toFixed", ref _mc1201[154], ((V)(1D)))).S("s").End())), ((V)(JsStrBuf.Begin().S("-").V(InvokeC(((V)((ToNum(i_1199) * 1.1))), "toFixed", ref _mc1201[155], ((V)(1D)))).S("s").End())));
}, 2, "", true)), ((V)(JsStrBuf.Begin().S("translate(").N(H787(ToNum(cx_997))).S(" ").N(H787(ToNum(cy_998))).S(") scale(").V(sc_1000).S(")").End())), ((V)(JsStrBuf.Begin().S("translate(").N(H787(ToNum(cx_997))).S(" ").N(H787(ToNum(Add(cy_998, ((V)(4D)))))).S(") scale(").V(sc_1000).S(")").End())), ((V)(JsStrBuf.Begin().S("translate(").N(H787((ToNum(Add(x_993, w_995)) - 14D))).S(" ").N(H787((ToNum(Add(y_994, h_996)) - 3D))).S(") scale(").V(sc_1000).S(")").End())), ((V)(JsStrBuf.Begin().S("mp-cl-").V(rk_988).End())), ((V)(JsStrBuf.Begin().S("url(#mp-cl-").V(rk_988).S(")").End())), ((V)(H787((ToNum(x_993) - 30D)))), ((V)(H787(ToNum(Add(w_995, ((V)(60D))))))), Call(Y0_1005, V.Undef, ((V)(0.22))), Call(Y0_1005, V.Undef, ((V)(0.66))), ((V)(JsStrBuf.Begin().S("rotate(-9 ").N(H787(ToNum(cx_997))).S(" ").N(H787(ToNum(cy_998))).S(")").End())), ((V)(JsStrBuf.Begin().S("rotate(7 ").N(H787(ToNum(cx_997))).S(" ").N(H787(ToNum(cy_998))).S(")").End())), ((V)(JsStrBuf.Begin().S("M").V(Call(P_1003, V.Undef, ((V)(0.32)), ((V)(0.82)))).S(" V").V(Call(Y0_1005, V.Undef, ((V)(0.56)))).S(" H").V(Call(X0_1004, V.Undef, ((V)(0.68)))).S(" V").V(Call(Y0_1005, V.Undef, ((V)(0.82)))).S(" M").V(Call(P_1003, V.Undef, ((V)(0.28)), ((V)(0.82)))).S(" H").V(Call(X0_1004, V.Undef, ((V)(0.72)))).S(" M").V(Call(P_1003, V.Undef, ((V)(0.32)), ((V)(0.66)))).S(" H").V(Call(X0_1004, V.Undef, ((V)(0.68)))).S(" M").V(Call(P_1003, V.Undef, ((V)(0.14)), ((V)(0.82)))).S(" V").V(Call(Y0_1005, V.Undef, ((V)(0.48)))).S(" M").V(Call(P_1003, V.Undef, ((V)(0.09)), ((V)(0.48)))).S(" H").V(Call(X0_1004, V.Undef, ((V)(0.19)))).S(" L").V(Call(P_1003, V.Undef, ((V)(0.165)), ((V)(0.34)))).S(" H").V(Call(X0_1004, V.Undef, ((V)(0.115)))).S(" Z M").V(Call(P_1003, V.Undef, ((V)(0.8)), ((V)(0.28)))).S(" H").V(Call(X0_1004, V.Undef, ((V)(0.9)))).S(" V").V(Call(Y0_1005, V.Undef, ((V)(0.46)))).S(" H").V(Call(X0_1004, V.Undef, ((V)(0.8)))).S(" Z").End())), ((V)(JsStrBuf.Begin().S("M").N(H787(ToNum(Add(x_993, ((V)(6D)))))).S(" ").N(H787((ToNum(Add(y_994, h_996)) - 5D))).S(" H").N(H787((ToNum(Add(x_993, w_995)) - 6D))).S(" M").N(H787(ToNum(Add(x_993, ((V)(6D)))))).S(" ").N(H787((ToNum(Add(y_994, h_996)) - 8D))).S(" V").N(H787((ToNum(Add(y_994, h_996)) - 2D))).S(" M").N(H787((ToNum(Add(x_993, w_995)) - 6D))).S(" ").N(H787((ToNum(Add(y_994, h_996)) - 8D))).S(" V").N(H787((ToNum(Add(y_994, h_996)) - 2D))).End()))), chip_1006);
return default;
}, 5, "lockVals", false)).Put("lowest", Fn((V _self1202, int _argc1203, V c_1209, V _a1206, V _a1207, V _a1208, V[] _rest1204) => {
MC[] _mc1221 = _mc;
IC[] _ic1220 = _ic;
return InvokeC(Object_keys(GetC(c_1209, "N", ref _ic1220[293])), "reduce", ref _mc1221[157], Fn((V _arrowThis1218, int _argc1210, V a_1216, V k_1217, V _a1214, V _a1215, V[] _rest1211) => {
IC[] _ic1219 = _ic;
return (Lt(GetK(GetC(c_1209, "N", ref _ic1219[291]), k_1217), GetK(GetC(c_1209, "N", ref _ic1219[292]), a_1216)) ? k_1217 : a_1216);
}, 2, "", true), ((V)("h")));
return default;
}, 1, "lowest", false)).V;
SetC(G_8, "__house", Lit(ref _sh[78], _ln[78], Fn((V _self1222, int _argc1223, V _a1225, V _a1226, V _a1227, V _a1228, V[] _rest1224) => {
MC[] _mc1244 = _mc;
IC[] _ic1232 = _ic;
V i_1229 = default;
V t_1230 = default;
V rows_1231 = default;
X_17 = GetC(G_8, "House3D", ref _ic1232[294]);
RD_18 = GetC(G_8, "RenoDraw", ref _ic1232[295]);
SetC(sh_19, "X", X_17, ref _ic1232[296]);
geo0_22 = (Truthy(GetC(X_17, "RM", ref _ic1232[302])) ? Lit(ref _sh[63], _ln[63], GetC(GetC(X_17, "RM", ref _ic1232[297]), "s", ref _ic1232[298]), GetC(GetC(X_17, "RM", ref _ic1232[299]), "e", ref _ic1232[300]), GetC(X_17, "BIG", ref _ic1232[301])) : V.Null);
InvokeC(Object_keys((GetC(X_17, "SZDEF", ref _ic1232[304]) is var _t1243 && Truthy(_t1243) ? _t1243 : NewObj(0).V)), "forEach", ref _mc1244[159], Fn((V _self1233, int _argc1234, V a_1240, V _a1237, V _a1238, V _a1239, V[] _rest1235) => {
MC[] _mc1242 = _mc;
IC[] _ic1241 = _ic;
InvokeC(X_17, "setSize", ref _mc1242[158], a_1240, GetK(GetC(X_17, "SZDEF", ref _ic1241[303]), a_1240));
return default;
}, 1, "", false));
SetC(GetC(sh_19, "SZ", ref _ic1232[306]), "a", Object_assign(NewObj(0).V, (GetC(X_17, "SZDEF", ref _ic1232[305]) is var _t1245 && Truthy(_t1245) ? _t1245 : NewObj(0).V)), ref _ic1232[307]);
InvokeC((GetC(X_17, "RKEYS", ref _ic1232[320]) is var _t1268 && Truthy(_t1268) ? _t1268 : Arr()), "forEach", ref _mc1244[161], Fn((V _self1246, int _argc1247, V rk_1253, V _a1250, V _a1251, V _a1252, V[] _rest1248) => {
MC[] _mc1267 = _mc;
IC[] _ic1255 = _ic;
V R_1254 = default;
R_1254 = GetK(GetC(X_17, "ROOMS", ref _ic1255[308]), rk_1253);
if (Truthy((((!(Truthy(R_1254)) ? V.True : V.False) is var _t1256 && Truthy(_t1256) ? _t1256 : GetC(R_1254, "out", ref _ic1255[309])) is var _t1257 && Truthy(_t1257) ? _t1257 : GetC(R_1254, "_w31", ref _ic1255[310])))) {
return default;
}
SetC(R_1254, "_w31", ((V)(1D)), ref _ic1255[311]);
SetC(R_1254, "winX0", GetC(R_1254, "winX", ref _ic1255[312]), ref _ic1255[313]);
SetC(R_1254, "winX", V.Null, ref _ic1255[314]);
SetC(R_1254, "artX0", GetC(R_1254, "artX", ref _ic1255[315]), ref _ic1255[316]);
SetC(R_1254, "artX", V.Null, ref _ic1255[317]);
SetC(R_1254, "fixed", InvokeC((GetC(R_1254, "fixed", ref _ic1255[318]) is var _t1266 && Truthy(_t1266) ? _t1266 : Arr()), "filter", ref _mc1267[160], Fn((V _self1258, int _argc1259, V a_1265, V _a1262, V _a1263, V _a1264, V[] _rest1260) => {
return (SEqS(GetI(a_1265, 0), "hwin") ? V.True : V.False);
return default;
}, 1, "", false)), ref _ic1255[319]);
return default;
}, 1, "", false));
{
i_1229 = ((V)(0D));
while (true) {
if (!(Lt(i_1229, GetLen(RCSV_9)))) break;
t_1230 = (Truthy(GetC(G_8, "__readFile", ref _ic1232[321])) ? InvokeC(G_8, "__readFile", ref _mc1244[162], GetK(RCSV_9, i_1229)) : V.Null);
if (!(Truthy(t_1230))) {
goto _cont1269;
}
rows_1231 = InvokeC(InvokeC(RD_18, "edit", ref _mc1244[165], InvokeC(RD_18, "parseCSV", ref _mc1244[164], t_1230)), "filter", ref _mc1244[166], Fn((V _self1270, int _argc1271, V x_1277, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
MC[] _mc1279 = _mc;
IC[] _ic1278 = _ic;
return (GetK(RMAP_10, GetC(x_1277, "room", ref _ic1278[322])) is var _t1280 && !Truthy(_t1280) ? _t1280 : (!(Truthy(InvokeC(NewRegExp(RX16, "Doorway|Club Entrance|Entry & Divider", ""), "test", ref _mc1279[163], GetC(x_1277, "slotName", ref _ic1278[323])))) ? V.True : V.False));
return default;
}, 1, "", false));
if (Truthy(GetLen(rows_1231))) {
SetC(sh_19, "rows", rows_1231, ref _ic1232[324]);
SetC(sh_19, "byId", New(GV("Map", ref _ic1232[326]), InvokeC(rows_1231, "map", ref _mc1244[167], FnTup((V _self1281, int _argc1282, V x_1288, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
IC[] _ic1289 = _ic;
return new Tup(GetC(x_1288, "id", ref _ic1289[325]), x_1288);
return default;
}, 1, "", false))), ref _ic1232[327]);
break;
}
_cont1269: ;
PostInc(ref i_1229, 1D);
}
}
return GetLen(GetC(sh_19, "rows", ref _ic1232[328]));
return default;
}, 0, "init", false), Fn((V _self1290, int _argc1291, V rk_1297, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
IC[] _ic1298 = _ic;
if ((!(Truthy(X_17)) || !(Truthy(GetC(X_17, "RM", ref _ic1298[329]))))) {
return default;
}
SetC(X_17, "BIG", BIGR_15, ref _ic1298[330]);
SetC(GetC(X_17, "RM", ref _ic1298[331]), "s", (GetK(BIGR_15, rk_1297) is var _t1299 && Truthy(_t1299) ? _t1299 : ((V)(1D))), ref _ic1298[332]);
SetC(GetC(X_17, "RM", ref _ic1298[333]), "e", (SEqS(rk_1297, "dance") ? edgeR_16 : V.Null), ref _ic1298[334]);
return default;
}, 1, "geo", false), Fn((V _self1300, int _argc1301, V id_1307, V st_1308, V txt_1309, V rot_1310, V[] _rest1302) => {
MC[] _mc1316 = _mc;
IC[] _ic1315 = _ic;
V r_1311 = default;
V Dr_1312 = default;
V sF_1313 = default;
V A_1314 = default;
r_1311 = InvokeC(GetC(sh_19, "byId", ref _ic1315[335]), "get", ref _mc1316[168], id_1307);
if (!(Truthy(r_1311))) {
return ((V)("null"));
}
Dr_1312 = Invoke(sh_19, "rnDraw", r_1311, ((V)(0D)), (rot_1310.IsNullish ? V.Null : rot_1310), st_1308, txt_1309);
if (!(Truthy(Dr_1312))) {
return ((V)("null"));
}
sF_1313 = ((V)((Truthy((GetC(Dr_1312, "srcF", ref _ic1315[336]) is var _t1317 && !Truthy(_t1317) ? _t1317 : GetC(Dr_1312, "srcB", ref _ic1315[337]))) ? 1D : 0D)));
A_1314 = Call(reg_23, V.Undef, id_1307);
return InvokeC(GV("JSON", ref _ic1315[356]), "stringify", ref _mc1316[170], Lit(ref _sh[65], _ln[65], Call(uri_20, V.Undef, (Truthy(sF_1313) ? GetC(Dr_1312, "srcB", ref _ic1315[338]) : (GetC(Dr_1312, "src", ref _ic1315[339]) is var _t1318 && Truthy(_t1318) ? _t1318 : ((V)(""))))), (Truthy(sF_1313) ? Call(uri_20, V.Undef, GetC(Dr_1312, "srcF", ref _ic1315[340])) : ((V)(""))), Call(uri_20, V.Undef, (GetC(Dr_1312, "src", ref _ic1315[341]) is var _t1319 && Truthy(_t1319) ? _t1319 : ((V)("")))), (GetC(Dr_1312, "bb", ref _ic1315[342]) is var _t1320 && Truthy(_t1320) ? _t1320 : V.Null), (Truthy((A_1314 is var _t1321 && !Truthy(_t1321) ? _t1321 : GetC(A_1314, "mount", ref _ic1315[343]))) ? InvokeC(sh_19, "tightBB", ref _mc1316[169], Dr_1312, ((V)(1D))) : V.Null), (GetC(Dr_1312, "top", ref _ic1315[344]) is var _t1322 && Truthy(_t1322) ? _t1322 : V.Null), (Truthy(GetC(Dr_1312, "players", ref _ic1315[346])) ? Call(plain_54, V.Undef, GetC(Dr_1312, "players", ref _ic1315[345])) : V.Null), (Truthy(GetC(Dr_1312, "fog", ref _ic1315[348])) ? Call(plain_54, V.Undef, GetC(Dr_1312, "fog", ref _ic1315[347])) : V.Null), (Truthy(GetC(Dr_1312, "vac", ref _ic1315[353])) ? Lit(ref _sh[64], _ln[64], Call(plain_54, V.Undef, GetC(GetC(Dr_1312, "vac", ref _ic1315[349]), "home", ref _ic1315[350])), GetC(GetC(Dr_1312, "vac", ref _ic1315[351]), "bb", ref _ic1315[352])) : V.Null), (Truthy(GetC(Dr_1312, "screen", ref _ic1315[355])) ? Call(plain_54, V.Undef, GetC(Dr_1312, "screen", ref _ic1315[354])) : V.Null)));
return default;
}, 4, "variant", false), Fn((V _self1323, int _argc1324, V id_1330, V rot_1331, V _a1328, V _a1329, V[] _rest1325) => {
MC[] _mc1335 = _mc;
IC[] _ic1334 = _ic;
V r_1332 = default;
V Dr_1333 = default;
r_1332 = InvokeC(GetC(sh_19, "byId", ref _ic1334[357]), "get", ref _mc1335[171], id_1330);
if (!(Truthy(r_1332))) {
return ((V)("null"));
}
Dr_1333 = Invoke(sh_19, "rnDraw", r_1332, ((V)(0D)), (rot_1331.IsNullish ? V.Null : rot_1331), ((V)("")), ((V)("")));
if ((!(Truthy(Dr_1333)) || !(Truthy(GetC(Dr_1333, "vac", ref _ic1334[358]))))) {
return ((V)("null"));
}
return InvokeC(GV("JSON", ref _ic1334[365]), "stringify", ref _mc1335[172], Lit(ref _sh[66], _ln[66], Call(uri_20, V.Undef, GetC(GetC(Dr_1333, "vac", ref _ic1334[359]), "src", ref _ic1334[360])), GetC(GetC(Dr_1333, "vac", ref _ic1334[361]), "bb", ref _ic1334[362]), Call(plain_54, V.Undef, GetC(GetC(Dr_1333, "vac", ref _ic1334[363]), "home", ref _ic1334[364]))));
return default;
}, 2, "vac", false), Fn((V _self1336, int _argc1337, V t_1343, V r_1344, V c_1345, V v_1346, V[] _rest1338) => {
MC[] _mc1350 = _mc;
IC[] _ic1364 = _ic;
V R_1347 = default;
V grads_1348 = default;
V D_1349 = default;
if (SEqN(InvokeC(((V)(ToStrS(t_1343))), "indexOf", ref _mc1350[173], ((V)("R:"))), 0D)) {
Call(reg_23, V.Undef, InvokeC(t_1343, "slice", ref _mc1350[174], ((V)(2D))));
}
R_1347 = InvokeC(X_17, "render", ref _mc1350[175], t_1343, r_1344, c_1345, (v_1346 is var _t1351 && Truthy(_t1351) ? _t1351 : ((V)(""))));
if (!(Truthy(R_1347))) {
return ((V)("null"));
}
grads_1348 = NewObj(0).V;
InvokeC((GetC(R_1347, "gids", ref _ic1364[368]) is var _t1365 && Truthy(_t1365) ? _t1365 : Arr()), "forEach", ref _mc1350[177], Fn((V _self1352, int _argc1353, V g_1359, V _a1356, V _a1357, V _a1358, V[] _rest1354) => {
MC[] _mc1362 = _mc;
IC[] _ic1361 = _ic;
V q_1360 = default;
q_1360 = (GetC(X_17, "_GR", ref _ic1361[366]) is var _t1363 && !Truthy(_t1363) ? _t1363 : InvokeC(GetC(X_17, "_GR", ref _ic1361[367]), "get", ref _mc1362[176], g_1359));
if (Truthy(q_1360)) {
SetK(grads_1348, g_1359, Call(plain_54, V.Undef, q_1360));
}
return default;
}, 1, "", false));
D_1349 = (GetK(GetC(X_17, "CAT", ref _ic1364[369]), t_1343) is var _t1366 && Truthy(_t1366) ? _t1366 : NewObj(0).V);
return InvokeC(GV("JSON", ref _ic1364[384]), "stringify", ref _mc1350[178], Lit(ref _sh[67], _ln[67], GetC(R_1347, "bb", ref _ic1364[370]), GetC(R_1347, "vb", ref _ic1364[371]), GetC(R_1347, "gids", ref _ic1364[372]), (Truthy(GetC(D_1349, "reno", ref _ic1364[374])) ? Arr() : Call(plain_54, V.Undef, GetC(R_1347, "back", ref _ic1364[373]))), (Truthy(GetC(D_1349, "reno", ref _ic1364[376])) ? Arr() : Call(plain_54, V.Undef, GetC(R_1347, "part", ref _ic1364[375]))), (Truthy(GetC(D_1349, "reno", ref _ic1364[378])) ? Arr() : Call(plain_54, V.Undef, GetC(R_1347, "front", ref _ic1364[377]))), (GetC(R_1347, "glow", ref _ic1364[379]) is var _t1367 && Truthy(_t1367) ? _t1367 : V.Null), GetC(R_1347, "face", ref _ic1364[380]), GetC(R_1347, "shadow", ref _ic1364[381]), GetC(R_1347, "contact", ref _ic1364[382]), GetC(R_1347, "foot", ref _ic1364[383]), grads_1348));
return default;
}, 4, "render", false), Fn((V _self1368, int _argc1369, V rk_1375, V sf_1376, V locks_1377, V _a1374, V[] _rest1370) => {
MC[] _mc1382 = _mc;
IC[] _ic1381 = _ic;
V L_1378 = default;
V Sh_1379 = default;
L_1378 = InvokeC(GV("JSON", ref _ic1381[385]), "parse", ref _mc1382[179], (locks_1377 is var _t1380 && Truthy(_t1380) ? _t1380 : ((V)("{}"))));
Sh_1379 = InvokeC(X_17, "shell", ref _mc1382[181], rk_1375, InvokeC(GV("JSON", ref _ic1381[386]), "parse", ref _mc1382[180], (sf_1376 is var _t1383 && Truthy(_t1383) ? _t1383 : ((V)("{}")))), Fn((V _self1384, int _argc1385, V to_1391, V _a1388, V _a1389, V _a1390, V[] _rest1386) => {
return (GetK(L_1378, to_1391) is var _t1392 && Truthy(_t1392) ? _t1392 : ((V)(0D)));
return default;
}, 1, "", false));
return (Truthy(Sh_1379) ? InvokeC(GV("JSON", ref _ic1381[387]), "stringify", ref _mc1382[182], Call(plain_54, V.Undef, Sh_1379)) : ((V)("null")));
return default;
}, 3, "shell", false), Fn((V _self1393, int _argc1394, V id_1400, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
MC[] _mc1405 = _mc;
IC[] _ic1404 = _ic;
V r_1401 = default;
V D0_1402 = default;
V T_1403 = default;
r_1401 = InvokeC(GetC(sh_19, "byId", ref _ic1404[388]), "get", ref _mc1405[183], id_1400);
if (!(Truthy(r_1401))) {
return ((V)("null"));
}
D0_1402 = (InvokeC(sh_19, "rnDraw", ref _mc1405[184], r_1401, ((V)(0D))) is var _t1406 && Truthy(_t1406) ? _t1406 : NewObj(0).V);
T_1403 = Fn((V _self1407, int _argc1408, V k_1414, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
MC[] _mc1415 = _mc;
return Call(uri_20, V.Undef, InvokeC(sh_19, "rnTex", ref _mc1415[185], id_1400, k_1414));
return default;
}, 1, "", false);
return InvokeC(GV("JSON", ref _ic1404[411]), "stringify", ref _mc1405[187], Lit(ref _sh[70], _ln[70], Call(T_1403, V.Undef, ((V)("wall"))), Call(T_1403, V.Undef, ((V)("wallS"))), Call(T_1403, V.Undef, ((V)("board"))), Call(T_1403, V.Undef, ((V)("floor"))), Call(T_1403, V.Undef, ((V)("ceil"))), Call(T_1403, V.Undef, ((V)("fence"))), Call(T_1403, V.Undef, ((V)("fenceR"))), (GetC(D0_1402, "fW", ref _ic1404[389]) is var _t1416 && Truthy(_t1416) ? _t1416 : ((V)(0D))), (GetC(D0_1402, "fWR", ref _ic1404[390]) is var _t1417 && Truthy(_t1417) ? _t1417 : ((V)(0D))), (!(!(Truthy(GetC(D0_1402, "ceilRoom", ref _ic1404[391])))) ? V.True : V.False), (GetC(D0_1402, "ceilBase", ref _ic1404[392]) is var _t1418 && Truthy(_t1418) ? _t1418 : ((V)(""))), (GetC(D0_1402, "ceilTrim", ref _ic1404[393]) is var _t1419 && Truthy(_t1419) ? _t1419 : ((V)(""))), Call(uri_20, V.Undef, (GetC(D0_1402, "wallOne", ref _ic1404[394]) is var _t1420 && Truthy(_t1420) ? _t1420 : ((V)("")))), Call(uri_20, V.Undef, (GetC(D0_1402, "wallOneR", ref _ic1404[395]) is var _t1421 && Truthy(_t1421) ? _t1421 : ((V)("")))), (!(!(Truthy(GetC(D0_1402, "wallOneFull", ref _ic1404[396])))) ? V.True : V.False), Call(uri_20, V.Undef, (GetC(D0_1402, "wallRnd", ref _ic1404[397]) is var _t1422 && Truthy(_t1422) ? _t1422 : ((V)("")))), (Truthy(GetC(D0_1402, "floorRoom", ref _ic1404[403])) ? Lit(ref _sh[69], _ln[69], GetC(GetC(D0_1402, "floorRoom", ref _ic1404[398]), "bg", ref _ic1404[399]), InvokeC(GetC(GetC(D0_1402, "floorRoom", ref _ic1404[401]), "layers", ref _ic1404[402]), "map", ref _mc1405[186], Fn((V _self1423, int _argc1424, V l_1430, V _a1427, V _a1428, V _a1429, V[] _rest1425) => {
IC[] _ic1431 = _ic;
return Object_assign(NewObj(0).V, l_1430, Lit(ref _sh[68], _ln[68], Call(uri_20, V.Undef, GetC(l_1430, "url", ref _ic1431[400]))));
return default;
}, 1, "", false))) : V.Null), Call(uri_20, V.Undef, (GetC(D0_1402, "ylRoom", ref _ic1404[404]) is var _t1432 && Truthy(_t1432) ? _t1432 : ((V)("")))), (!(!(Truthy(GetC(D0_1402, "win19", ref _ic1404[405])))) ? V.True : V.False), Call(uri_20, V.Undef, (GetC(D0_1402, "src", ref _ic1404[406]) is var _t1433 && Truthy(_t1433) ? _t1433 : ((V)("")))), (GetC(D0_1402, "wallL", ref _ic1404[407]) is var _t1434 && Truthy(_t1434) ? _t1434 : ((V)(""))), (GetC(D0_1402, "wallR", ref _ic1404[408]) is var _t1435 && Truthy(_t1435) ? _t1435 : ((V)(""))), (GetC(D0_1402, "wallRoom", ref _ic1404[409]) is var _t1436 && Truthy(_t1436) ? _t1436 : ((V)(""))), (GetC(D0_1402, "fH", ref _ic1404[410]) is var _t1437 && Truthy(_t1437) ? _t1437 : ((V)(0D)))));
return default;
}, 1, "tex", false), Fn((V _self1438, int _argc1439, V oJson_1445, V _a1442, V _a1443, V _a1444, V[] _rest1440) => {
MC[] _mc1453 = _mc;
IC[] _ic1451 = _ic;
V BE_1446 = default;
V o_1447 = default;
V dec_1448 = default;
V sc_1449 = default;
V props_1450 = default;
BE_1446 = GetC(G_8, "Beach", ref _ic1451[412]);
if (!(Truthy(BE_1446))) {
return ((V)("null"));
}
o_1447 = InvokeC(GV("JSON", ref _ic1451[413]), "parse", ref _mc1453[188], (oJson_1445 is var _t1452 && Truthy(_t1452) ? _t1452 : ((V)("{}"))));
InvokeC(BE_1446, "setSeason", ref _mc1453[189], GetC(o_1447, "season", ref _ic1451[414]));
dec_1448 = Fn((V _self1454, int _argc1455, V u_1461, V _a1458, V _a1459, V _a1460, V[] _rest1456) => {
MC[] _mc1463 = _mc;
IC[] _ic1464 = _ic;
u_1461 = ((V)(ToStrS((u_1461 is var _t1462 && Truthy(_t1462) ? _t1462 : ((V)(""))))));
return (SEqN(InvokeC(u_1461, "indexOf", ref _mc1463[192], ((V)("data:image/svg+xml,"))), 0D) ? Call(GV("decodeURIComponent", ref _ic1464[415]), V.Undef, InvokeC(u_1461, "slice", ref _mc1463[191], ((V)(19D)))) : u_1461);
return default;
}, 1, "", false);
sc_1449 = InvokeC(BE_1446, "scene", ref _mc1453[193], o_1447);
props_1450 = InvokeC(InvokeC(BE_1446, "props", ref _mc1453[194], Lit(ref _sh[72], _ln[72], GetC(o_1447, "season", ref _ic1451[424]))), "map", ref _mc1453[195], Fn((V _self1465, int _argc1466, V q_1472, V _a1469, V _a1470, V _a1471, V[] _rest1467) => {
IC[] _ic1473 = _ic;
return Lit(ref _sh[71], _ln[71], GetC(q_1472, "id", ref _ic1473[416]), GetC(q_1472, "x", ref _ic1473[417]), GetC(q_1472, "y", ref _ic1473[418]), GetC(q_1472, "w", ref _ic1473[419]), GetC(q_1472, "h", ref _ic1473[420]), GetC(q_1472, "ax", ref _ic1473[421]), GetC(q_1472, "ay", ref _ic1473[422]), Call(dec_1448, V.Undef, GetC(q_1472, "src", ref _ic1473[423])));
return default;
}, 1, "", false));
return InvokeC(GV("JSON", ref _ic1451[427]), "stringify", ref _mc1453[198], Lit(ref _sh[73], _ln[73], GetC(sc_1449, "defs", ref _ic1451[425]), GetC(sc_1449, "body", ref _ic1451[426]), props_1450, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _mc1453[197], Fn((V _self1474, int _argc1475, V k_1481, V _a1478, V _a1479, V _a1480, V[] _rest1476) => {
MC[] _mc1482 = _mc;
return Call(dec_1448, V.Undef, InvokeC(BE_1446, "shellSvg", ref _mc1482[196], k_1481));
return default;
}, 1, "", false)), Call(dec_1448, V.Undef, FISHB_30), BOARDH_31, RODH_32));
return default;
}, 1, "beach", false), Fn((V _self1483, int _argc1484, V stJson_1490, V _a1487, V _a1488, V _a1489, V[] _rest1485) => {
MC[] _mc1496 = _mc;
IC[] _ic1495 = _ic;
V st_1491 = default;
V open_1492 = default;
V me_1493 = default;
V v_1494 = default;
st_1491 = InvokeC(GV("JSON", ref _ic1495[428]), "parse", ref _mc1496[199], stJson_1490);
open_1492 = NewObj(0).V;
InvokeC((GetC(st_1491, "open", ref _ic1495[429]) is var _t1505 && Truthy(_t1505) ? _t1505 : Arr()), "forEach", ref _mc1496[200], Fn((V _self1497, int _argc1498, V r_1504, V _a1501, V _a1502, V _a1503, V[] _rest1499) => {
SetK(open_1492, r_1504, ((V)(1D)));
return default;
}, 1, "", false));
me_1493 = Lit(ref _sh[77], _ln[77], X_17, NewObj(0).V, Lit(ref _sh[74], _ln[74], GetC(st_1491, "cur", ref _ic1495[430]), (GetC(st_1491, "mapHov", ref _ic1495[431]) is var _t1506 && Truthy(_t1506) ? _t1506 : V.Null), (GetC(st_1491, "mapGo", ref _ic1495[432]) is var _t1507 && Truthy(_t1507) ? _t1507 : V.Null), (!(!(Truthy(GetC(st_1491, "mapIn", ref _ic1495[433])))) ? V.True : V.False)), (GetC(st_1491, "cs", ref _ic1495[434]) is var _t1508 && Truthy(_t1508) ? _t1508 : Arr()), GetC(mp_53, "_nat", ref _ic1495[435]), Fn((V _self1509, int _argc1510, V _a1512, V _a1513, V _a1514, V _a1515, V[] _rest1511) => {
IC[] _ic1516 = _ic;
return GetC(st_1491, "lvl", ref _ic1516[436]);
return default;
}, 0, "lvl", false), Fn((V _self1517, int _argc1518, V r_1524, V _a1521, V _a1522, V _a1523, V[] _rest1519) => {
return (!(!(Truthy(GetK(open_1492, r_1524)))) ? V.True : V.False);
return default;
}, 1, "isOpen", false), Fn((V _self1525, int _argc1526, V _a1528, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
IC[] _ic1532 = _ic;
return GetC(st_1491, "season", ref _ic1532[437]);
return default;
}, 0, "seasonNow", false), Fn((V _self1533, int _argc1534, V r_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
IC[] _ic1541 = _ic;
return Lit(ref _sh[76], _ln[76], Lit(ref _sh[75], _ln[75], GetK((GetC(st_1491, "b0", ref _ic1541[438]) is var _t1542 && Truthy(_t1542) ? _t1542 : NewObj(0).V), r_1540)));
return default;
}, 1, "shellOf", false), GetC(mp_53, "lowest", ref _ic1495[439]), GetC(mp_53, "lockVals", ref _ic1495[440]));
v_1494 = InvokeC(GetC(mp_53, "mapVals", ref _ic1495[441]), "call", ref _mc1496[201], me_1493, NewObj(0).V);
SetC(mp_53, "_nat", GetC(me_1493, "_nat", ref _ic1495[442]), ref _ic1495[443]);
SetC(GetC(v_1494, "mx", ref _ic1495[445]), "nat", GetC(me_1493, "_nat", ref _ic1495[444]), ref _ic1495[446]);
return InvokeC(GV("JSON", ref _ic1495[447]), "stringify", ref _mc1496[202], Call(plain_54, V.Undef, v_1494));
return default;
}, 1, "map", false), Fn((V _self1543, int _argc1544, V id_1550, V _a1547, V _a1548, V _a1549, V[] _rest1545) => {
MC[] _mc1553 = _mc;
IC[] _ic1552 = _ic;
V A_1551 = default;
A_1551 = Call(reg_23, V.Undef, id_1550);
return (Truthy(A_1551) ? InvokeC(GV("JSON", ref _ic1552[448]), "stringify", ref _mc1553[203], Call(plain_54, V.Undef, A_1551)) : ((V)("null")));
return default;
}, 1, "piece", false)), ref _ic496[449]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
