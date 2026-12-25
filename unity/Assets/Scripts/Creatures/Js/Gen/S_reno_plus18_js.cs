// reno-plus18.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus18_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("noise", "");
RX1 = JsRegExp.Compile("ch(\\d)", "");
RX2 = JsRegExp.Compile("out", "");
_ic = NewIC(101);
_mc = NewMC(117);
_sh = new Shape[114];
_ln = new string[][] {
new string[] { "on", "ch", "nz" },
new string[] { "on", "ch" },
new string[] { "on", "ch" },
new string[] { "scr", "r", "emit", "noOut", "op" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "u" },
new string[] { "r2" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "r2" },
new string[] { "f", "t", "r", "l" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "mount", "elev", "act", "use", "build" },
new string[] { "u" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use", "topH", "build" },
new string[] { "u" },
new string[] { "r2" },
new string[] { "mat" },
new string[] { "q", "s" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "mat" },
new string[] { "c", "w", "h", "d", "r", "col" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "op" },
new string[] { "mat" },
new string[] { "f", "r", "l", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "u" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "f", "l" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "mat" },
new string[] { "u" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "build" },
new string[] { "f", "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "f", "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "f" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "c", "ax", "w", "h", "d", "r", "col" },
new string[] { "c", "ax", "w", "h", "d", "r", "col" },
new string[] { "f", "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "r2" },
new string[] { "f", "t", "r" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "c", "ax", "w", "h", "d", "r", "col" },
new string[] { "f", "t", "r", "l" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "build" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "q", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "noCap" },
new string[] { "capCol" },
new string[] { "w", "d", "zs", "noBlock", "build" },
new string[] { "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "f", "t", "r", "l" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "src", "bb", "home" },
new string[] { "defs", "front", "bb" },
new string[] { "role", "play", "playL", "stopL", "playS" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "name", "spec", "note" },
new string[] { "spec", "note" },
new string[] { "name", "spec", "note" },
new string[] { "LIV-011", "LIV-031", "LIV-051", "LIV-071", "LIV-091" },
new string[] { "id", "slot", "slotName", "name", "spec", "cost", "note", "role", "add", "play", "playL", "stopL", "playS", "live" },
new string[] { "id", "slot", "slotName", "catO", "name", "spec", "cost", "vac", "role", "play", "playL", "stopL", "playS", "live", "add", "note" },
new string[] { "sw18" },
new string[] { "sw18" },
new string[] { "DEF18", "toon", "robot" }
};
Call(Named(boot_69 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc129 = _mc;
IC[] _ic61 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V shade_11 = default;
V slab_12 = default;
V N_13 = default;
V H_14 = default;
double PI_15 = 0;
V cam_16 = default;
V FR_17 = default;
V an_18 = default;
V at_19 = default;
V SPL_20 = default;
V f1_21 = default;
V n4_22 = default;
V rep_23 = default;
V P2_24 = default;
V FONT_25 = default;
V shadow_26 = default;
V isPlay_27 = default;
V yawA_28 = default;
V sph_29 = default;
V ext_30 = default;
V zsort_31 = default;
V WD_32 = default;
V DEF15_33 = default;
V cone_34 = default;
V curve_35 = default;
V box3_36 = default;
V cyl3_37 = default;
V NZ_38 = default;
V DEF18__39 = default;
V DEF18_40 = default;
V ONCE_41 = default;
V note_42 = default;
V toon_43 = default;
V noise_44 = default;
V tvState_45 = default;
V tvPic_46 = default;
V glass_47 = default;
V scr_48 = default;
V knob_49 = default;
V led_50 = default;
double UID_51 = 0;
V artPic_52 = default;
V mascot_53 = default;
V notes_54 = default;
V waves_55 = default;
V robot_56 = default;
V draw0_57 = default;
V TV_58 = default;
V ADD18_59 = default;
V edit17_60 = default;
if (_self1.IsNullish) _self1 = GlobalV;
RD_8 = GetC(GV("window", ref _ic61[0]), "RenoDraw", ref _ic61[1]);
X_9 = GetC(GV("window", ref _ic61[2]), "House3D", ref _ic61[3]);
if (!(Truthy((((((((RD_8 is var _t62 && !Truthy(_t62) ? _t62 : GetC(RD_8, "PLUS17", ref _ic61[4])) is var _t63 && !Truthy(_t63) ? _t63 : GetC(RD_8, "H15", ref _ic61[5])) is var _t64 && !Truthy(_t64) ? _t64 : GetC(RD_8, "H12", ref _ic61[6])) is var _t65 && !Truthy(_t65) ? _t65 : GetC(RD_8, "H11", ref _ic61[7])) is var _t66 && !Truthy(_t66) ? _t66 : GetC(RD_8, "H10", ref _ic61[8])) is var _t67 && !Truthy(_t67) ? _t67 : X_9) is var _t68 && !Truthy(_t68) ? _t68 : GetC(X_9, "K", ref _ic61[9]))))) {
Call(GV("setTimeout", ref _ic61[10]), V.Undef, boot_69.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS18", ref _ic61[11]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic61[12]);
shade_11 = GetC(K_10, "shade", ref _ic61[13]);
slab_12 = GetC(K_10, "slab", ref _ic61[14]);
N_13 = GetC(RD_8, "N", ref _ic61[15]);
H_14 = GetC(RD_8, "H10", ref _ic61[16]);
PI_15 = System.Math.PI;
{ V _t70 = H_14;
if (_t70.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t70));
{ V _t71 = Get(_t70, "cam");
cam_16 = _t71; }
{ V _t72 = Get(_t70, "FR");
FR_17 = _t72; }
{ V _t73 = Get(_t70, "an");
an_18 = _t73; }
{ V _t74 = Get(_t70, "at");
at_19 = _t74; }
{ V _t75 = Get(_t70, "SPL");
SPL_20 = _t75; }
{ V _t76 = Get(_t70, "f1");
f1_21 = _t76; }
{ V _t77 = Get(_t70, "n4");
n4_22 = _t77; }
{ V _t78 = Get(_t70, "rep");
rep_23 = _t78; }
{ V _t79 = Get(_t70, "P2");
P2_24 = _t79; }
{ V _t80 = Get(_t70, "FONT");
FONT_25 = _t80; }
{ V _t81 = Get(_t70, "shadow");
shadow_26 = _t81; }
{ V _t82 = Get(_t70, "isPlay");
isPlay_27 = _t82; }
{ V _t83 = Get(_t70, "yawA");
yawA_28 = _t83; }
{ V _t84 = Get(_t70, "sph");
sph_29 = _t84; } }
{ V _t85 = GetC(RD_8, "H11", ref _ic61[17]);
if (_t85.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t85));
{ V _t86 = Get(_t85, "ext");
ext_30 = _t86; }
{ V _t87 = Get(_t85, "zsort");
zsort_31 = _t87; } }
{ V _t88 = GetC(RD_8, "H12", ref _ic61[18]);
if (_t88.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t88));
{ V _t89 = Get(_t88, "WD");
WD_32 = _t89; } }
{ V _t90 = GetC(RD_8, "H15", ref _ic61[19]);
if (_t90.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t90));
{ V _t91 = Get(_t90, "DEF15");
DEF15_33 = _t91; }
{ V _t92 = Get(_t90, "cone");
cone_34 = _t92; }
{ V _t93 = Get(_t90, "curve");
curve_35 = _t93; }
{ V _t94 = Get(_t90, "box3");
box3_36 = _t94; }
{ V _t95 = Get(_t90, "cyl3");
cyl3_37 = _t95; } }
NZ_38 = ((V)(""));
DEF18__39 = Fn((V _arrowThis102, int _argc96, V _a98, V _a99, V _a100, V _a101, V[] _rest97) => {
return ((V)(JsStrBuf.Begin().V(DEF15_33).S("<linearGradient id=\"q18gl\" x1=\"0\" y1=\"0\" x2=\"0.5\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a4150\"/><stop offset=\"0.55\" stop-color=\"#14171f\"/><stop offset=\"1\" stop-color=\"#07080c\"/></linearGradient>").S("<radialGradient id=\"q18crt\" cx=\"42%\" cy=\"38%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#5d6f68\"/><stop offset=\"0.6\" stop-color=\"#2c3733\"/><stop offset=\"1\" stop-color=\"#121815\"/></radialGradient>").S("<radialGradient id=\"q18vg\" cx=\"50%\" cy=\"50%\" r=\"70%\"><stop offset=\"0.55\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.55\"/></radialGradient>").S("<linearGradient id=\"q18sky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#78cdfc\"/><stop offset=\"1\" stop-color=\"#e6f8ff\"/></linearGradient>").S("<linearGradient id=\"q18rf\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.62\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"q18glw\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffb347\" stop-opacity=\"0.95\"/><stop offset=\"0.5\" stop-color=\"#ff7a1a\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#ff7a1a\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"q18cy\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.9\"/><stop offset=\"0.5\" stop-color=\"#3fd0ff\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#3fd0ff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"q18bm\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8ff6ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#8ff6ff\" stop-opacity=\"0.04\"/></linearGradient>").S("<pattern id=\"q18cl\" width=\"1.6\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><rect width=\"1.6\" height=\"1.6\" fill=\"#d9772e\"/><path d=\"M0 0.4H1.6M0 1.2H1.6\" stroke=\"#a9521a\" stroke-width=\"0.35\"/><path d=\"M0.4 0V1.6M1.2 0V1.6\" stroke=\"#f0a050\" stroke-width=\"0.25\" stroke-opacity=\"0.7\"/></pattern>").S("<pattern id=\"q18gr\" width=\"1.4\" height=\"1.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"1.4\" height=\"1.4\" fill=\"#6a4a30\"/><circle cx=\"0.7\" cy=\"0.7\" r=\"0.42\" fill=\"#3a2614\"/></pattern>").S("<pattern id=\"q18mg\" width=\"1.2\" height=\"1.2\" patternUnits=\"userSpaceOnUse\"><rect width=\"1.2\" height=\"1.2\" fill=\"#1d1f24\"/><circle cx=\"0.6\" cy=\"0.6\" r=\"0.36\" fill=\"#3a3d45\"/></pattern>").S("<pattern id=\"q18sl\" width=\"2\" height=\"2\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.5H2\" stroke=\"#000000\" stroke-opacity=\"0.28\" stroke-width=\"0.7\"/></pattern>").S("<pattern id=\"q18fl\" width=\"3\" height=\"4\" patternUnits=\"userSpaceOnUse\"><rect width=\"3\" height=\"4\" fill=\"#ffffff\" fill-opacity=\"0.06\"/><rect x=\"2.2\" width=\"0.8\" height=\"4\" fill=\"#000000\" fill-opacity=\"0.28\"/></pattern>").End()));
}, 0, "", true);
{
double h_103 = 0;
V rnd_104 = default;
h_103 = 9D;
rnd_104 = Fn((V _arrowThis111, int _argc105, V _a107, V _a108, V _a109, V _a110, V[] _rest106) => {
h_103 = ((double)(ToInt32(((h_103 * 1103515245D) + 12345D)) | ToInt32(0D)));
return ((V)((((double)(ToInt32(((double)(ToUint32(h_103) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
NZ_38 = InvokeC(Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis119, int _argc112, V i_118, V _a115, V _a116, V _a117, V[] _rest113) => {
MC[] _mc128 = _mc;
return ((V)(JsStrBuf.Begin().S("<pattern id=\"q18n").V(i_118).S("\" width=\"12\" height=\"12\" patternUnits=\"userSpaceOnUse\">").V(InvokeC(Call(rep_23, V.Undef, ((V)(46D)), Fn((V _arrowThis126, int _argc120, V _a122, V _a123, V _a124, V _a125, V[] _rest121) => {
double g_127 = 0;
g_127 = Round((40D + (ToNum(Call(rnd_104, V.Undef)) * 215D)));
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_21, V.Undef, ((V)((ToNum(Call(rnd_104, V.Undef)) * 12D))))).S("\" y=\"").V(Call(f1_21, V.Undef, ((V)((ToNum(Call(rnd_104, V.Undef)) * 12D))))).S("\" width=\"").V(Call(f1_21, V.Undef, ((V)((0.5 + (ToNum(Call(rnd_104, V.Undef)) * 1.2)))))).S("\" height=\"0.7\" fill=\"rgb(").N(g_127).S(",").N(g_127).S(",").N(g_127).S(")\"/>").End()));
return default;
}, 0, "", true)), "join", ref _mc128[0], ((V)("")))).S("</pattern>").End()));
}, 1, "", true)), "join", ref _mc129[1], ((V)("")));
}
DEF18_40 = Add(Call(DEF18__39, V.Undef), NZ_38);
ONCE_41 = Fn((V _arrowThis139, int _argc130, V v_136, V d_137, V b_138, V _a135, V[] _rest131) => {
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"", ToStr(v_136), "\" dur=\"", ToStr(Call(n4_22, V.Undef, d_137)), "s\" begin=\"", ToStr(Call(n4_22, V.Undef, (b_138 is var _t140 && Truthy(_t140) ? _t140 : ((V)(0D))))), "s\" fill=\"freeze\" calcMode=\"spline\" keyTimes=\"0;1\" keySplines=\"0.3 0 0.2 1\"/>")));
}, 3, "", true);
note_42 = Fn((V _arrowThis153, int _argc141, V C_147, V x_148, V y_149, V z_150, V[] _rest142) => {
MC[] _mc158 = _mc;
IC[] _ic159 = _ic;
V q_154 = default;
V k_155 = default;
double d_156 = 0;
V b_157 = default;
V i_151 = default;
V col_152 = default;
i_151 = (_argc141 > 4 ? _rest142[0] : V.Undef);
col_152 = (_argc141 > 5 ? _rest142[1] : V.Undef);
q_154 = InvokeC(C_147, "p", ref _mc158[2], x_148, y_149, z_150);
k_155 = GetC(C_147, "k", ref _ic159[20]);
d_156 = (2.4 + ((ToNum(i_151) % 3D) * 0.4));
b_157 = Call(n4_22, V.Undef, ((V)(((-ToNum(i_151)) * 0.8))));
return ((V)(string.Concat("<text x=\"", ToStr(Call(f1_21, V.Undef, GetI(q_154, 0))), "\" y=\"", ToStr(Call(f1_21, V.Undef, GetI(q_154, 1))), "\" font-size=\"", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_155)))))), "\" ", ToStr(FONT_25), " fill=\"", ToStr((col_152 is var _t160 && Truthy(_t160) ? _t160 : ((V)("#5a3a8a")))), "\" opacity=\"0\">", (NumTruthy((ToNum(i_151) % 2D)) ? "\u266b" : "\u266a"), ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)(d_156)), b_157)), ToStr(Call(an_18, V.Undef, ((V)("y")), ((V)(JsStrBuf.Begin().V(Call(f1_21, V.Undef, GetI(q_154, 1))).S(";").V(Call(f1_21, V.Undef, ((V)((ToNum(GetI(q_154, 1)) - (16D * ToNum(k_155))))))).End())), ((V)(d_156)), b_157)), ToStr(Call(an_18, V.Undef, ((V)("x")), ((V)(JsStrBuf.Begin().V(Call(f1_21, V.Undef, GetI(q_154, 0))).S(";").V(Call(f1_21, V.Undef, Add(GetI(q_154, 0), ((V)(((NumTruthy((ToNum(i_151) % 2D)) ? 5D : (-5D)) * ToNum(k_155))))))).End())), ((V)(d_156)), b_157)), "</text>")));
return default;
}, 6, "", true);
toon_43 = Fn((V _arrowThis173, int _argc161, V C_167, V W_168, V Hh_169, V look_170, V[] _rest162) => {
MC[] _mc189 = _mc;
V cid_174 = default;
double sx_175 = 0;
double sy_176 = 0;
double T_177 = 0;
V hop_178 = default;
V sq_179 = default;
V cloud_180 = default;
V flower_181 = default;
V eyes_182 = default;
V SC1_183 = default;
V SC2_184 = default;
V SC3_185 = default;
V CHN_186 = default;
V n_187 = default;
JsStrBuf s_188 = null;
V R_171 = default;
V ch_172 = default;
R_171 = (_argc161 > 4 ? _rest162[0] : V.Undef);
ch_172 = (_argc161 > 5 ? _rest162[1] : V.Undef);
cid_174 = InvokeC(C_167, "u", ref _mc189[3], ((V)("tc")));
sx_175 = (ToNum(W_168) / 160D);
sy_176 = (ToNum(Hh_169) / 90D);
T_177 = 8D;
hop_178 = ((V)(string.Concat(ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("0 0;0 -15;0 0")), ((V)(1D)), ((V)(0D)), ((V)(" calcMode=\"spline\" keyTimes=\"0;0.45;1\" keySplines=\"0.2 0.6 0.4 1;0.6 0 0.8 0.4\"")))), "")));
sq_179 = ((V)(string.Concat(ToStr(Call(at_19, V.Undef, ((V)("scale")), ((V)("1.18 0.82;0.9 1.12;1 1;1.18 0.82")), ((V)(1D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.2;0.55;1\"")))), "")));
cloud_180 = Fn((V _arrowThis200, int _argc190, V y_196, V s_197, V d_198, V b_199, V[] _rest191) => {
return ((V)(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)(string.Concat("-50 ", ToStr(y_196), ";190 ", ToStr(y_196)))), d_198, b_199)), "<g transform=\"scale(", ToStr(s_197), ")\"><ellipse cx=\"0\" cy=\"0\" rx=\"12\" ry=\"5\" fill=\"#ffffff\"/><circle cx=\"-4\" cy=\"-3\" r=\"5\" fill=\"#ffffff\"/><circle cx=\"4\" cy=\"-4\" r=\"6\" fill=\"#ffffff\"/></g></g>")));
}, 4, "", true);
flower_181 = Fn((V _arrowThis209, int _argc201, V x_207, V c_208, V _a205, V _a206, V[] _rest202) => {
MC[] _mc218 = _mc;
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_207), " 78)\"><path d=\"M0 0V-6\" stroke=\"#3f9a3a\" stroke-width=\"0.8\"/><g transform=\"translate(0 -7)\">", ToStr(Call(at_19, V.Undef, ((V)("rotate")), ((V)("-8;8;-8")), ((V)(2.2)), ((V)(((-ToNum(x_207)) / 40D))))), ToStr(InvokeC(Call(rep_23, V.Undef, ((V)(5D)), Fn((V _arrowThis217, int _argc210, V i_216, V _a213, V _a214, V _a215, V[] _rest211) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Cos((ToNum(i_216) * 1.2566)) * 1.8))))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Sin((ToNum(i_216) * 1.2566)) * 1.8))))), "\" r=\"1.3\" fill=\"", ToStr(c_208), "\"/>")));
}, 1, "", true)), "join", ref _mc218[4], ((V)("")))), "<circle r=\"1\" fill=\"#ffd34a\"/></g></g>")));
}, 2, "", true);
eyes_182 = Fn((V _arrowThis227, int _argc219, V dx_225, V dy_226, V _a223, V _a224, V[] _rest220) => {
return ((V)(string.Concat("<g>", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("1;1;0;1;1")), ((V)(3.1)), ((V)(0D)), ((V)(" keyTimes=\"0;0.9;0.93;0.96;1\"")))), "<ellipse cx=\"", NumStr((-ToNum(dx_225))), "\" cy=\"", ToStr(dy_226), "\" rx=\"1.2\" ry=\"1.9\" fill=\"#2a1a2a\"/><ellipse cx=\"", ToStr(dx_225), "\" cy=\"", ToStr(dy_226), "\" rx=\"1.2\" ry=\"1.9\" fill=\"#2a1a2a\"/><circle cx=\"", NumStr(((-ToNum(dx_225)) + 0.4)), "\" cy=\"", NumStr((ToNum(dy_226) - 0.8)), "\" r=\"0.45\" fill=\"#ffffff\"/><circle cx=\"", ToStr(Add(dx_225, ((V)(0.4)))), "\" cy=\"", NumStr((ToNum(dy_226) - 0.8)), "\" r=\"0.45\" fill=\"#ffffff\"/></g>")));
}, 2, "", true);
SC1_183 = Fn((V _arrowThis234, int _argc228, V _a230, V _a231, V _a232, V _a233, V[] _rest229) => {
MC[] _mc243 = _mc;
return ((V)(JsStrBuf.Begin().S("").S(string.Concat("<rect width=\"160\" height=\"90\" fill=\"url(#q18sky)\"/>", "")).S(string.Concat("<g transform=\"translate(134 20)\"><g>", ToStr(Call(at_19, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(14D)))), ToStr(InvokeC(Call(rep_23, V.Undef, ((V)(8D)), Fn((V _arrowThis242, int _argc235, V i_241, V _a238, V _a239, V _a240, V[] _rest236) => {
return ((V)(string.Concat("<path d=\"M-1.8 -11L0 -16.5L1.8 -11Z\" fill=\"#ffc93a\" transform=\"rotate(", NumStr((ToNum(i_241) * 45D)), ")\"/>")));
}, 1, "", true)), "join", ref _mc243[5], ((V)("")))), "</g><circle r=\"8.4\" fill=\"#ffd84a\" stroke=\"#f0a92a\" stroke-width=\"0.8\"/><circle cx=\"-2.8\" cy=\"-1\" r=\"0.95\" fill=\"#5a3a10\"/><circle cx=\"2.8\" cy=\"-1\" r=\"0.95\" fill=\"#5a3a10\"/><path d=\"M-2.8 2.4Q0 4.8 2.8 2.4\" stroke=\"#5a3a10\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/></g>")).V(Call(cloud_180, V.Undef, ((V)(16D)), ((V)(1D)), ((V)(16D)), ((V)(0D)))).V(Call(cloud_180, V.Undef, ((V)(30D)), ((V)(0.7)), ((V)(22D)), ((V)((-11D))))).V(Call(cloud_180, V.Undef, ((V)(12D)), ((V)(0.55)), ((V)(19D)), ((V)((-6D))))).S(string.Concat("<path d=\"M0 62Q30 46 62 58T124 54T160 56V90H0Z\" fill=\"#9adf7a\"/><path d=\"M0 72Q42 60 84 70T160 68V90H0Z\" fill=\"#63c25a\"/><path d=\"M0 80Q60 74 160 80V90H0Z\" fill=\"#4fae4c\"/>", "")).V(Call(flower_181, V.Undef, ((V)(18D)), ((V)("#ff7aa8")))).V(Call(flower_181, V.Undef, ((V)(58D)), ((V)("#ffffff")))).V(Call(flower_181, V.Undef, ((V)(104D)), ((V)("#b88aff")))).V(Call(flower_181, V.Undef, ((V)(146D)), ((V)("#ff9a4a")))).S(string.Concat("<g transform=\"translate(118 79)\"><ellipse cy=\"0.6\" rx=\"9\" ry=\"1.6\" fill=\"#000000\" opacity=\"0.15\"/><g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("0 0;0 -1.2;0 0")), ((V)(0.9)))), "<path d=\"M-8 0Q-9 -16 0 -16Q9 -16 8 0Z\" fill=\"#7ab8ff\" stroke=\"#3f7fc8\" stroke-width=\"0.8\"/><g transform=\"translate(7 -9)\"><g>", ToStr(Call(at_19, V.Undef, ((V)("rotate")), ((V)("-20;-80;-20")), ((V)(0.7)))), "<ellipse cx=\"0\" cy=\"-4\" rx=\"2\" ry=\"4.4\" fill=\"#7ab8ff\" stroke=\"#3f7fc8\" stroke-width=\"0.7\"/></g></g>", ToStr(Call(eyes_182, V.Undef, ((V)(2.8)), ((V)((-9D))))), "<path d=\"M-2.4 -4.6Q0 -2.4 2.4 -4.6\" stroke=\"#2a1a2a\" stroke-width=\"0.7\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"-5\" cy=\"-5.6\" r=\"1.2\" fill=\"#ff8fb4\" opacity=\"0.7\"/><circle cx=\"5\" cy=\"-5.6\" r=\"1.2\" fill=\"#ff8fb4\" opacity=\"0.7\"/></g></g>")).S(string.Concat("<g transform=\"translate(0 80)\"><g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("-24 0;184 0")), ((V)(T_177)))), "<ellipse cy=\"0.6\" rx=\"8\" ry=\"1.5\" fill=\"#000000\" opacity=\"0.15\"/><g>", ToStr(hop_178), "<g>", ToStr(sq_179), "<path d=\"M-10 0Q-11 -18 0 -18Q11 -18 10 0Z\" fill=\"#ff9cc8\" stroke=\"#d25a90\" stroke-width=\"0.8\"/><path d=\"M-6 -16Q-8 -22 -4 -21Q-3 -18 -3 -17Z\" fill=\"#ff9cc8\" stroke=\"#d25a90\" stroke-width=\"0.6\"/><path d=\"M6 -16Q8 -22 4 -21Q3 -18 3 -17Z\" fill=\"#ff9cc8\" stroke=\"#d25a90\" stroke-width=\"0.6\"/>", ToStr(Call(eyes_182, V.Undef, ((V)(3.4)), ((V)((-10D))))), "<path d=\"M-3 -5.6Q0 -2 3 -5.6Z\" fill=\"#7a1f3a\"/><circle cx=\"-6.4\" cy=\"-6.6\" r=\"1.4\" fill=\"#ff5f8f\" opacity=\"0.6\"/><circle cx=\"6.4\" cy=\"-6.6\" r=\"1.4\" fill=\"#ff5f8f\" opacity=\"0.6\"/></g></g></g></g>")).S(string.Concat("<g transform=\"translate(6 11)\"><g>", ToStr(Call(at_19, V.Undef, ((V)("scale")), ((V)("1;1.06;1")), ((V)(1.6)))), "<text x=\"0\" y=\"0\" font-size=\"7\" font-family=\"'Fredoka','Comic Sans MS',sans-serif\" font-weight=\"700\" fill=\"#ffffff\" stroke=\"#d25a90\" stroke-width=\"1.4\" paint-order=\"stroke\">SQUISH TOONS</text></g></g>")).End()));
}, 0, "", true);
SC2_184 = Fn((V _arrowThis250, int _argc244, V _a246, V _a247, V _a248, V _a249, V[] _rest245) => {
MC[] _mc262 = _mc;
V KT_251 = default;
KT_251 = ((V)(" keyTimes=\"0;0.45;0.62;0.7;1\""));
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"160\" height=\"90\" fill=\"#6fc0ff\"/><rect width=\"160\" height=\"26\" fill=\"#3a3f6a\"/>", "")).V(InvokeC(Call(rep_23, V.Undef, ((V)(22D)), Fn((V _arrowThis259, int _argc252, V i_258, V _a255, V _a256, V _a257, V[] _rest253) => {
V c_260 = default;
double x_261 = 0;
c_260 = GetIdx(Arr(((V)("#ff9a4a")), ((V)("#7ab8ff")), ((V)("#ffd84a")), ((V)("#ff7aa8")), ((V)("#9adf7a"))), (ToNum(i_258) % 5D));
x_261 = (4D + (ToNum(i_258) * 7.2));
return ((V)(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0 -3.5;0 0;0 -3.5;0 0")), ((V)(T_177)), ((V)(0D)), ((V)(" keyTimes=\"0;0.62;0.68;0.74;0.8;1\"")))), "<circle cx=\"", ToStr(Call(f1_21, V.Undef, ((V)(x_261)))), "\" cy=\"", NumStr((18D + ((ToNum(i_258) % 2D) * 3D))), "\" r=\"2.6\" fill=\"", ToStr(c_260), "\"/><circle cx=\"", ToStr(Call(f1_21, V.Undef, ((V)((x_261 - 0.8))))), "\" cy=\"", NumStr((17.6 + ((ToNum(i_258) % 2D) * 3D))), "\" r=\"0.4\" fill=\"#2a1a2a\"/><circle cx=\"", ToStr(Call(f1_21, V.Undef, ((V)((x_261 + 0.8))))), "\" cy=\"", NumStr((17.6 + ((ToNum(i_258) % 2D) * 3D))), "\" r=\"0.4\" fill=\"#2a1a2a\"/></g>")));
return default;
}, 1, "", true)), "join", ref _mc262[6], ((V)("")))).S(string.Concat("<rect y=\"26\" width=\"160\" height=\"64\" fill=\"#5cbf4a\"/>", "")).V(InvokeC(Call(rep_23, V.Undef, ((V)(6D)), Fn((V _arrowThis270, int _argc263, V i_269, V _a266, V _a267, V _a268, V[] _rest264) => {
return ((V)(string.Concat("<rect x=\"", NumStr((ToNum(i_269) * 28D)), "\" y=\"26\" width=\"14\" height=\"64\" fill=\"#52b040\"/>")));
}, 1, "", true)), "join", ref _mc262[7], ((V)("")))).S(string.Concat("<path d=\"M0 30H160M80 30V90\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.8\"/><ellipse cx=\"80\" cy=\"60\" rx=\"16\" ry=\"9\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.8\"/>", "")).S(string.Concat("<g transform=\"translate(140 40)\"><path d=\"M0 0H14V38\" stroke=\"#ffffff\" stroke-width=\"1.6\" fill=\"none\"/><path d=\"M0 0V38\" stroke=\"#ffffff\" stroke-width=\"1.6\"/><rect x=\"1\" y=\"1\" width=\"12\" height=\"36\" fill=\"url(#q18sl)\" opacity=\"0.5\"/></g>", "")).S(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0 -9;0 -2;0 0")), ((V)(T_177)), ((V)(0D)), KT_251)), "<g transform=\"translate(138 74)\"><path d=\"M-7 0Q-8 -14 0 -14Q8 -14 7 0Z\" fill=\"#7ab8ff\" stroke=\"#3f7fc8\" stroke-width=\"0.8\"/>", ToStr(Call(eyes_182, V.Undef, ((V)(2.6)), ((V)((-8D))))), "<path d=\"M-2 -3.6Q0 -4.6 2 -3.6\" stroke=\"#2a1a2a\" stroke-width=\"0.6\" fill=\"none\"/><path d=\"M-9 -9L-7 -7M9 -9L7 -7\" stroke=\"#3f7fc8\" stroke-width=\"1.4\" stroke-linecap=\"round\"/></g></g>")).S(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("-20 0;72 0;72 0;72 0;-20 0")), ((V)(T_177)), ((V)(0D)), ((V)(" keyTimes=\"0;0.4;0.7;0.95;1\"")))), "<g transform=\"translate(20 80)\"><ellipse cy=\"0.6\" rx=\"8\" ry=\"1.5\" fill=\"#000000\" opacity=\"0.15\"/><g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("0 0;0 -3;0 0")), ((V)(0.5)))), "<path d=\"M-9 0Q-10 -17 0 -17Q10 -17 9 0Z\" fill=\"#ff9a4a\" stroke=\"#d2692a\" stroke-width=\"0.8\"/>", ToStr(Call(eyes_182, V.Undef, ((V)(3.2)), ((V)((-10D))))), "<path d=\"M-2.6 -5Q0 -2.4 2.6 -5Z\" fill=\"#7a1f3a\"/><text x=\"0\" y=\"-1.6\" text-anchor=\"middle\" font-size=\"4\" ", ToStr(FONT_25), " fill=\"#ffffff\">9</text></g></g></g>")).S(string.Concat("<g><animateMotion dur=\"", NumStr(T_177), "s\" repeatCount=\"indefinite\" keyPoints=\"0;0.42;0.62;0.62;1\" keyTimes=\"0;0.4;0.6;0.95;1\" calcMode=\"linear\" path=\"M8 84L92 84Q118 70 146 62L146 62\"/>", ToStr(Call(at_19, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.6)))), "<circle r=\"2.6\" fill=\"#ffffff\" stroke=\"#2a2a2a\" stroke-width=\"0.4\"/><path d=\"M0 -1.2L1.1 -0.4L0.7 0.9H-0.7L-1.1 -0.4Z\" fill=\"#2a2a2a\"/></g>")).S(string.Concat("<g opacity=\"0\">", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0;0;1;1;0;0")), ((V)(T_177)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;0.63;0.88;0.92;1\"")))), "<g transform=\"translate(80 44)\"><g>", ToStr(Call(at_19, V.Undef, ((V)("scale")), ((V)("0.4;1.15;1")), ((V)(0.5)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;1\"")))), "<text x=\"0\" y=\"0\" text-anchor=\"middle\" font-size=\"16\" font-family=\"'Fredoka','Comic Sans MS',sans-serif\" font-weight=\"700\" fill=\"#ffd84a\" stroke=\"#d2692a\" stroke-width=\"2\" paint-order=\"stroke\">GOAL!</text></g></g></g>")).S(string.Concat("<g transform=\"translate(4 4)\"><rect width=\"38\" height=\"8\" rx=\"2\" fill=\"#1d1f2a\" opacity=\"0.9\"/><circle cx=\"5\" cy=\"4\" r=\"2.2\" fill=\"#ff9a4a\"/><circle cx=\"33\" cy=\"4\" r=\"2.2\" fill=\"#7ab8ff\"/><text x=\"19\" y=\"6.2\" text-anchor=\"middle\" font-size=\"5.4\" ", ToStr(FONT_25), " fill=\"#ffffff\">0 - 0", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("1;1;0;0")), ((V)(T_177)), ((V)(0D)), ((V)(" keyTimes=\"0;0.62;0.63;1\"")))), "</text><text x=\"19\" y=\"6.2\" text-anchor=\"middle\" font-size=\"5.4\" ", ToStr(FONT_25), " fill=\"#ffd84a\" opacity=\"0\">1 - 0", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0;0;1;1")), ((V)(T_177)), ((V)(0D)), ((V)(" keyTimes=\"0;0.62;0.63;1\"")))), "</text></g>")).End()));
return default;
}, 0, "", true);
SC3_185 = Fn((V _arrowThis277, int _argc271, V _a273, V _a274, V _a275, V _a276, V[] _rest272) => {
MC[] _mc289 = _mc;
return ((V)(JsStrBuf.Begin().S("<rect width=\"160\" height=\"90\" fill=\"#141a3e\"/><rect width=\"160\" height=\"90\" fill=\"#3a2a7a\" opacity=\"0.45\"/>").V(InvokeC(Call(rep_23, V.Undef, ((V)(36D)), Fn((V _arrowThis285, int _argc278, V i_284, V _a281, V _a282, V _a283, V[] _rest279) => {
double x_286 = 0;
double y_287 = 0;
double r_288 = 0;
x_286 = ((ToNum(i_284) * 47D) % 160D);
y_287 = (((ToNum(i_284) * 29D) + 7D) % 90D);
r_288 = (0.35 + ((ToNum(i_284) % 3D) * 0.25));
return ((V)(string.Concat("<circle cx=\"", NumStr(x_286), "\" cy=\"", NumStr(y_287), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)(r_288)))), "\" fill=\"#ffffff\">", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)((1.6 + ((ToNum(i_284) % 5D) * 0.4)))), ((V)(((-ToNum(i_284)) * 0.3))))), "</circle>")));
return default;
}, 1, "", true)), "join", ref _mc289[8], ((V)("")))).S(string.Concat("<g transform=\"translate(118 62)\"><circle r=\"17\" fill=\"#ff9cc8\"/><path d=\"M-17 0A17 17 0 0 0 17 0\" fill=\"#e86fa8\" opacity=\"0.6\"/><g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("-6 0;6 0;-6 0")), ((V)(8D)))), "<ellipse cx=\"-4\" cy=\"-6\" rx=\"4\" ry=\"2.2\" fill=\"#ffd0e6\" opacity=\"0.7\"/><ellipse cx=\"5\" cy=\"5\" rx=\"3\" ry=\"1.6\" fill=\"#c9508a\" opacity=\"0.6\"/></g><ellipse rx=\"27\" ry=\"6\" fill=\"none\" stroke=\"#ffd84a\" stroke-width=\"2.2\" transform=\"rotate(-14)\"/><path d=\"M-17 -2A17 17 0 0 1 17 -2\" fill=\"#ff9cc8\" transform=\"rotate(-14)\"/></g>")).S(string.Concat("<g transform=\"translate(24 20)\"><circle r=\"7\" fill=\"#d9dde2\"/><circle cx=\"-2\" cy=\"-1.6\" r=\"1.6\" fill=\"#b9bec6\"/><circle cx=\"2.4\" cy=\"2\" r=\"1.1\" fill=\"#b9bec6\"/></g>", "")).S(string.Concat("<path d=\"M0 0L-14 -4\" stroke=\"#ffffff\" stroke-width=\"0.8\" stroke-linecap=\"round\" opacity=\"0\">", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)(T_177)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.34;0.42;1\"")))), "<animateMotion dur=\"", NumStr(T_177), "s\" repeatCount=\"indefinite\" path=\"M150 6L90 26\"/></path>")).S(string.Concat("<g><animateMotion dur=\"", NumStr(T_177), "s\" repeatCount=\"indefinite\" rotate=\"auto\" path=\"M-20 60C30 20 70 80 110 40S170 10 190 30\"/><g transform=\"rotate(90)\"><path d=\"M-4 6L-8 12H-2Z M4 6L8 12H2Z\" fill=\"#ff5a5a\"/><path d=\"M0 -12Q6 -6 5 8H-5Q-6 -6 0 -12Z\" fill=\"#f4f6fa\" stroke=\"#9aa0a6\" stroke-width=\"0.6\"/><circle cy=\"-2\" r=\"3\" fill=\"#7ab8ff\" stroke=\"#3f7fc8\" stroke-width=\"0.6\"/><circle cy=\"-2\" r=\"2\" fill=\"#ffb26a\"/><path d=\"M-1.4 -3.6L-1 -2.6M1.4 -3.6L1 -2.6\" stroke=\"#2a1a2a\" stroke-width=\"0.4\"/><path d=\"M-3 8Q0 ", ToStr(Call(f1_21, V.Undef, ((V)(16D)))), " 3 8\" fill=\"#ffd84a\">", ToStr(Call(an_18, V.Undef, ((V)("d")), ((V)("M-3 8Q0 16 3 8;M-3 8Q0 13 3 8;M-3 8Q0 16 3 8")), ((V)(0.25)))), "</path></g></g>")).S(string.Concat("<g transform=\"translate(6 11)\"><g>", ToStr(Call(at_19, V.Undef, ((V)("scale")), ((V)("1;1.06;1")), ((V)(1.6)))), "<text x=\"0\" y=\"0\" font-size=\"7\" font-family=\"'Fredoka','Comic Sans MS',sans-serif\" font-weight=\"700\" fill=\"#ffffff\" stroke=\"#6a4ad8\" stroke-width=\"1.4\" paint-order=\"stroke\">SPACE TRIP</text></g></g>")).End()));
}, 0, "", true);
CHN_186 = Arr(((V)("")), ((V)("SQUISH TOONS")), ((V)("SQUISH CUP")), ((V)("SPACE TRIP")));
n_187 = ((SEqN(ch_172, 2D) || SEqN(ch_172, 3D)) ? ch_172 : ((V)(1D)));
s_188 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<defs><clipPath id=\"", ToStr(cid_174), "\"><rect width=\"", ToStr(Call(f1_21, V.Undef, W_168)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_169)), "\" rx=\"", ToStr((R_171 is var _t290 && Truthy(_t290) ? _t290 : ((V)(0D)))), "\"/></clipPath></defs><g clip-path=\"url(#", ToStr(cid_174), ")\"><g transform=\"scale(", ToStr(Call(n4_22, V.Undef, ((V)(sx_175)))), " ", ToStr(Call(n4_22, V.Undef, ((V)(sy_176)))), ")\">")).V((SEqN(n_187, 2D) ? Call(SC2_184, V.Undef) : (SEqN(n_187, 3D) ? Call(SC3_185, V.Undef) : Call(SC1_183, V.Undef)))).S(string.Concat("<g opacity=\"0\">", "<animate attributeName=\"opacity\" values=\"1;1;0\" keyTimes=\"0;0.8;1\" dur=\"2.6s\" fill=\"freeze\"/>", "<rect x=\"122\" y=\"4\" width=\"34\" height=\"9\" rx=\"1.6\" fill=\"#000000\" opacity=\"0.45\"/><text x=\"139\" y=\"10.6\" text-anchor=\"middle\" font-size=\"5.6\" ", ToStr(FONT_25), " fill=\"#7dff9e\">CH ", ToStr(n_187), "</text></g>")).End());
if (SEqS(look_170, "crt")) {
s_188.S(string.Concat("<rect width=\"160\" height=\"90\" fill=\"#7dffb0\" opacity=\"0.1\"/><rect width=\"160\" height=\"90\" fill=\"url(#q18sl)\"/><rect y=\"-20\" width=\"160\" height=\"12\" fill=\"#ffffff\" opacity=\"0.1\">", ToStr(Call(an_18, V.Undef, ((V)("y")), ((V)("-20;100")), ((V)(3.6)))), "</rect><rect width=\"160\" height=\"90\" fill=\"#ffffff\" opacity=\"0\">", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0;0;0.2;0;0")), ((V)(5.3)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;0.62;0.65;1\"")))), "</rect>"));
}
if (SEqS(look_170, "vint")) {
s_188.S(string.Concat("<rect width=\"160\" height=\"90\" fill=\"#ffae5a\" opacity=\"0.16\"/><rect width=\"160\" height=\"90\" fill=\"url(#q18sl)\" opacity=\"0.5\"/>", ""));
}
if (SEqS(look_170, "holo")) {
s_188.S(string.Concat("<rect width=\"160\" height=\"90\" fill=\"#3fe6ff\" opacity=\"0.2\"/><rect width=\"160\" height=\"90\" fill=\"url(#q18sl)\" opacity=\"0.6\"/><rect y=\"-10\" width=\"160\" height=\"5\" fill=\"#bffaff\" opacity=\"0.35\">", ToStr(Call(an_18, V.Undef, ((V)("y")), ((V)("-10;95")), ((V)(2.6)))), "</rect>"));
}
s_188.S(string.Concat("</g>", "")).S(((SEqS(look_170, "crt") || SEqS(look_170, "vint")) ? string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, W_168)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_169)), "\" fill=\"url(#q18vg)\"/>") : "")).S(string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, W_168)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_169)), "\" fill=\"url(#q18rf)\"/></g>"));
return ((V)((SEqS(look_170, "holo") ? string.Concat("<g opacity=\"0.88\">", s_188.Str, "</g>") : s_188.Str)));
return default;
}, 6, "", true);
noise_44 = Fn((V _arrowThis302, int _argc291, V C_297, V W_298, V Hh_299, V R_300, V[] _rest292) => {
MC[] _mc304 = _mc;
V cid_303 = default;
V look_301 = default;
look_301 = (_argc291 > 4 ? _rest292[0] : V.Undef);
cid_303 = InvokeC(C_297, "u", ref _mc304[9], ((V)("nz")));
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><clipPath id=\"", ToStr(cid_303), "\"><rect width=\"", ToStr(Call(f1_21, V.Undef, W_298)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_299)), "\" rx=\"", ToStr((R_300 is var _t305 && Truthy(_t305) ? _t305 : ((V)(0D)))), "\"/></clipPath></defs><g clip-path=\"url(#", ToStr(cid_303), ")\"><rect width=\"", ToStr(Call(f1_21, V.Undef, W_298)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_299)), "\" fill=\"#8a8f96\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis313, int _argc306, V i_312, V _a309, V _a310, V _a311, V[] _rest307) => {
return ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, W_298)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_299)), "\" fill=\"url(#q18n", ToStr(i_312), ")\" opacity=\"", NumStr((Truthy(i_312) ? 0D : 1D)), "\"><animate attributeName=\"opacity\" values=\"", ToStr(GetK(Arr(((V)("1;0;0")), ((V)("0;1;0")), ((V)("0;0;1"))), i_312)), "\" dur=\"0.18s\" calcMode=\"discrete\" repeatCount=\"indefinite\"/></rect>")));
}, 1, "", true)), "join", ref _mc304[10], ((V)("")))).S(string.Concat("<rect y=\"-10\" width=\"", ToStr(Call(f1_21, V.Undef, W_298)), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(Hh_299) * 0.18))))), "\" fill=\"#ffffff\" opacity=\"0.18\">", ToStr(Call(an_18, V.Undef, ((V)("y")), ((V)(string.Concat(ToStr(Call(f1_21, V.Undef, ((V)(((-ToNum(Hh_299)) * 0.2))))), ";", ToStr(Call(f1_21, V.Undef, Hh_299))))), ((V)(1.4)))), "</rect><rect width=\"", ToStr(Call(f1_21, V.Undef, W_298)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_299)), "\" fill=\"url(#q18sl)\" opacity=\"0.5\"/>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(W_298) / 2D))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(Hh_299) / 2D))))), ") scale(", ToStr(Call(n4_22, V.Undef, ((V)(Min((ToNum(W_298) / 160D), (ToNum(Hh_299) / 90D)))))), ")\"><rect x=\"-38\" y=\"-9\" width=\"76\" height=\"18\" rx=\"3\" fill=\"#000000\" opacity=\"0.55\"/><text x=\"0\" y=\"-1\" text-anchor=\"middle\" font-size=\"7\" ", ToStr(FONT_25), " fill=\"#ffffff\">NO SOUND</text><text x=\"0\" y=\"6\" text-anchor=\"middle\" font-size=\"4.4\" ", ToStr(FONT_25), " fill=\"#ffd84a\">add speakers to watch</text></g>")).S(((SEqS(look_301, "crt") || SEqS(look_301, "vint")) ? string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, W_298)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_299)), "\" fill=\"url(#q18vg)\"/>") : "")).S("</g>").End()));
return default;
}, 5, "", true);
tvState_45 = Fn((V _arrowThis321, int _argc314, V S_320, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc326 = _mc;
IC[] _ic324 = _ic;
V st_322 = default;
V m_323 = default;
st_322 = (GetC(S_320, "st", ref _ic324[21]) is var _t325 && Truthy(_t325) ? _t325 : ((V)("")));
if (Truthy(InvokeC(NewRegExp(RX0, "noise", ""), "test", ref _mc326[11], st_322))) {
return Lit(ref _sh[0], _ln[0], ((V)(1D)), ((V)(0D)), ((V)(1D)));
}
if (!(Truthy(Call(isPlay_27, V.Undef, S_320)))) {
return Lit(ref _sh[1], _ln[1], ((V)(0D)), ((V)(0D)));
}
m_323 = InvokeC(NewRegExp(RX1, "ch(\\d)", ""), "exec", ref _mc326[12], st_322);
return Lit(ref _sh[2], _ln[2], ((V)(1D)), ((V)((Truthy(m_323) ? ToNum(GetI(m_323, 1)) : 1D))));
return default;
}, 1, "", true);
tvPic_46 = Fn((V _arrowThis340, int _argc327, V C_333, V W_334, V Hh_335, V look_336, V[] _rest328) => {
IC[] _ic341 = _ic;
V R_337 = default;
V T_338 = default;
V off_339 = default;
R_337 = (_argc327 > 4 ? _rest328[0] : V.Undef);
T_338 = (_argc327 > 5 ? _rest328[1] : V.Undef);
off_339 = (_argc327 > 6 ? _rest328[2] : V.Undef);
return (Truthy(GetC(T_338, "nz", ref _ic341[24])) ? Call(noise_44, V.Undef, C_333, W_334, Hh_335, R_337, look_336) : (Truthy(GetC(T_338, "ch", ref _ic341[23])) ? Call(toon_43, V.Undef, C_333, W_334, Hh_335, look_336, R_337, GetC(T_338, "ch", ref _ic341[22])) : off_339));
}, 7, "", true);
glass_47 = Fn((V _arrowThis352, int _argc342, V W_348, V Hh_349, V R_350, V fill_351, V[] _rest343) => {
return ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, W_348)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_349)), "\" rx=\"", ToStr((R_350 is var _t353 && Truthy(_t353) ? _t353 : ((V)(0D)))), "\" fill=\"", ToStr((fill_351 is var _t354 && Truthy(_t354) ? _t354 : ((V)("url(#q18gl)")))), "\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(W_348) * 0.56))))), " 0H", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(W_348) * 0.74))))), "L", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(W_348) * 0.46))))), " ", ToStr(Call(f1_21, V.Undef, Hh_349)), "H", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(W_348) * 0.28))))), "Z\" fill=\"#ffffff\" opacity=\"0.06\"/><rect x=\"0.3\" y=\"0.3\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(W_348) - 0.6))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(Hh_349) - 0.6))))), "\" rx=\"", ToStr((R_350 is var _t355 && Truthy(_t355) ? _t355 : ((V)(0D)))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.1\" stroke-width=\"0.5\"/>")));
}, 4, "", true);
scr_48 = Fn((V _arrowThis367, int _argc356, V x_362, V y_363, V z_364, V w_365, V[] _rest357) => {
V h_366 = default;
h_366 = (_argc356 > 4 ? _rest357[0] : V.Undef);
return Call(slab_12, V.Undef, x_362, y_363, z_364, w_365, h_366, ((V)(0.2)), ((V)("#000000")), Lit(ref _sh[3], _ln[3], ((V)(1D)), ((V)(0.3)), ((V)(1D)), ((V)(1D)), ((V)(0D))));
}, 5, "", true);
knob_49 = Fn((V _arrowThis378, int _argc368, V x_374, V y_375, V r_376, V on_377, V[] _rest369) => {
MC[] _mc387 = _mc;
return ((V)(string.Concat("<circle cx=\"", ToStr(x_374), "\" cy=\"", ToStr(y_375), "\" r=\"", ToStr(Call(f1_21, V.Undef, r_376)), "\" fill=\"#2a2622\"/><circle cx=\"", ToStr(x_374), "\" cy=\"", ToStr(y_375), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(r_376) * 0.78))))), "\" fill=\"#c9c2b0\"/>", ToStr(InvokeC(Call(rep_23, V.Undef, ((V)(8D)), Fn((V _arrowThis386, int _argc379, V i_385, V _a382, V _a383, V _a384, V[] _rest380) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_21, V.Undef, Add(x_374, ((V)(((FdLibm.Cos((ToNum(i_385) * 0.785)) * ToNum(r_376)) * 0.78)))))), " ", ToStr(Call(f1_21, V.Undef, Add(y_375, ((V)(((FdLibm.Sin((ToNum(i_385) * 0.785)) * ToNum(r_376)) * 0.78)))))), "L", ToStr(Call(f1_21, V.Undef, Add(x_374, ((V)(((FdLibm.Cos((ToNum(i_385) * 0.785)) * ToNum(r_376)) * 0.55)))))), " ", ToStr(Call(f1_21, V.Undef, Add(y_375, ((V)(((FdLibm.Sin((ToNum(i_385) * 0.785)) * ToNum(r_376)) * 0.55)))))), "\" stroke=\"#7a7262\" stroke-width=\"0.3\"/>")));
}, 1, "", true)), "join", ref _mc387[13], ((V)("")))), "<path d=\"M", ToStr(x_374), " ", ToStr(y_375), "L", ToStr(Call(f1_21, V.Undef, Add(x_374, ((V)((ToNum(r_376) * 0.4)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(y_375) - (ToNum(r_376) * 0.6)))))), "\" stroke=\"#3a342a\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(r_376) * 0.2))))), "\" stroke-linecap=\"round\"/><circle cx=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(x_374) - (ToNum(r_376) * 0.3)))))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(y_375) - (ToNum(r_376) * 0.35)))))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(r_376) * 0.2))))), "\" fill=\"#ffffff\" opacity=\"0.5\"/>")));
}, 4, "", true);
led_50 = Fn((V _arrowThis398, int _argc388, V x_394, V y_395, V on_396, V c_397, V[] _rest389) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(x_394), "\" cy=\"", ToStr(y_395), "\" r=\"0.6\" fill=\"", ToStr((Truthy(on_396) ? (c_397 is var _t399 && Truthy(_t399) ? _t399 : ((V)("#5dff7a"))) : ((V)("#ff5a4a")))), "\"/><circle cx=\"", ToStr(x_394), "\" cy=\"", ToStr(y_395), "\" r=\"1.5\" fill=\"", ToStr((Truthy(on_396) ? (c_397 is var _t400 && Truthy(_t400) ? _t400 : ((V)("#5dff7a"))) : ((V)("#ff5a4a")))), "\" opacity=\"0.25\"/>")));
}, 4, "", true);
SetC(N_13, "rabbit18", Fn((V _arrowThis408, int _argc401, V S_407, V _a404, V _a405, V _a406, V[] _rest402) => {
MC[] _mc446 = _mc;
IC[] _ic422 = _ic;
V T_409 = default;
V on_410 = default;
V mu_411 = default;
V TB_412 = default;
double TW_413 = 0;
double TH_414 = 0;
double TD_415 = 0;
double SY_416 = 0;
double ST_417 = 0;
V D_418 = default;
V face_419 = default;
V top_420 = default;
V side_421 = default;
T_409 = Call(tvState_45, V.Undef, S_407);
on_410 = GetC(T_409, "on", ref _ic422[25]);
mu_411 = (GtN(GetC(T_409, "ch", ref _ic422[26]), 0D) ? V.True : V.False);
TB_412 = ((V)("#a9d3c2"));
TW_413 = 44D;
TH_414 = 32D;
TD_415 = 30D;
SY_416 = 34D;
ST_417 = 3.2;
D_418 = Lit(ref _sh[5], _ln[5], ((V)(46D)), ((V)(40D)), ((V)("watch")), Lit(ref _sh[4], _ln[4], ((V)(0D)), ((V)(100D))), FnTup((V _arrowThis429, int _argc423, V _a425, V _a426, V _a427, V _a428, V[] _rest424) => {
return new Tup(Call(scr_48, V.Undef, ((V)((-5D))), ((V)((SY_416 + 5D))), ((V)(((TD_415 / 2D) + 0.3))), ((V)(30D)), ((V)(22D))));
}, 0, "build", true));
face_419 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"1.4\" y=\"1.4\" width=\"", NumStr((TW_413 - 2.8)), "\" height=\"", NumStr((TH_414 - 2.8)), "\" rx=\"3\" fill=\"", ToStr(Call(shade_11, V.Undef, TB_412, ((V)(0.92)))), "\"/>")).S(string.Concat("<rect x=\"2.2\" y=\"2.4\" width=\"32\" height=\"24\" rx=\"5\" fill=\"#2a2e2a\"/><g transform=\"translate(3.2 3.4)\">", ToStr(Call(tvPic_46, V.Undef, Lit(ref _sh[6], _ln[6], Fn((V _arrowThis437, int _argc430, V s_436, V _a433, V _a434, V _a435, V[] _rest431) => {
return ((V)(JsStrBuf.Begin().S("q18").V(s_436).N(++UID_51).End()));
}, 1, "u", true)), ((V)(30D)), ((V)(22D)), ((V)("crt")), ((V)(4D)), T_409, Call(glass_47, V.Undef, ((V)(30D)), ((V)(22D)), ((V)(4D)), ((V)("url(#q18crt)"))))), "</g>")).S(string.Concat("<rect x=\"36\" y=\"2.4\" width=\"6.2\" height=\"24\" rx=\"1.2\" fill=\"", ToStr(Call(shade_11, V.Undef, TB_412, ((V)(0.8)))), "\"/>")).V(Call(knob_49, V.Undef, ((V)(39.1)), ((V)(7.2)), ((V)(2.5)))).V(Call(knob_49, V.Undef, ((V)(39.1)), ((V)(14.2)), ((V)(2D)))).V(InvokeC(Call(rep_23, V.Undef, ((V)(5D)), Fn((V _arrowThis445, int _argc438, V i_444, V _a441, V _a442, V _a443, V[] _rest439) => {
return ((V)(string.Concat("<rect x=\"36.9\" y=\"", ToStr(Call(f1_21, V.Undef, ((V)((18.6 + (ToNum(i_444) * 1.5)))))), "\" width=\"4.4\" height=\"0.7\" rx=\"0.35\" fill=\"#3d4a44\"/>")));
}, 1, "", true)), "join", ref _mc446[14], ((V)("")))).V(Call(led_50, V.Undef, ((V)(39.1)), ((V)(28.4)), on_410)).S(string.Concat("<text x=\"18.2\" y=\"30\" text-anchor=\"middle\" ", ToStr(FONT_25), " font-size=\"2.1\" letter-spacing=\"0.6\" fill=\"#4a6a5c\">SQUISH\u00b7TV</text>")).S(string.Concat("<g transform=\"rotate(-38 3 3)\"><rect x=\"-4\" y=\"1.6\" width=\"13\" height=\"3.4\" fill=\"#b9bcc1\" opacity=\"0.92\"/><path d=\"M-4 2.2H9M-4 3.2H9M-4 4.2H9\" stroke=\"#8e9298\" stroke-width=\"0.15\"/></g>", "")).End()));
top_420 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M3 4H", NumStr((TW_413 - 3D)), "M3 ", NumStr((TD_415 - 4D)), "H", NumStr((TW_413 - 3D)), "\" stroke=\"#000000\" stroke-opacity=\"0.1\" stroke-width=\"0.5\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(6D)), Fn((V _arrowThis454, int _argc447, V i_453, V _a450, V _a451, V _a452, V[] _rest448) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((20D + (ToNum(i_453) * 2.6)))))), "\" y=\"", NumStr((TD_415 - 9D)), "\" width=\"1.2\" height=\"6\" rx=\"0.6\" fill=\"#000000\" fill-opacity=\"0.22\"/>")));
}, 1, "", true)), "join", ref _mc446[15], ((V)("")))).End()));
side_421 = InvokeC(Call(rep_23, V.Undef, ((V)(5D)), Fn((V _arrowThis462, int _argc455, V i_461, V _a458, V _a459, V _a460, V[] _rest456) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((6D + (ToNum(i_461) * 3.6)))))), "\" y=\"20\" width=\"1.4\" height=\"8\" rx=\"0.7\" fill=\"#000000\" fill-opacity=\"0.22\"/>")));
}, 1, "", true)), "join", ref _mc446[16], ((V)("")));
SetC(D_418, "fx", Fn((V _arrowThis470, int _argc463, V ctx_469, V _a466, V _a467, V _a468, V[] _rest464) => {
MC[] _mc507 = _mc;
IC[] _ic508 = _ic;
V C_471 = default;
V L_472 = default;
V s_473 = default;
V ab_474 = default;
V tip1_475 = default;
V tip2_476 = default;
V ears_477 = default;
V ap_478 = default;
V tv_479 = default;
C_471 = Call(cam_16, V.Undef, ctx_469);
L_472 = Arr();
s_473 = Call(shadow_26, V.Undef, C_471, ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(18D)), ((V)(0.8)));
Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis487, int _argc480, V i_486, V _a483, V _a484, V _a485, V[] _rest481) => {
MC[] _mc493 = _mc;
double t_488 = 0;
double bx_489 = 0;
double bz_490 = 0;
double tx_491 = 0;
double tz_492 = 0;
t_488 = (((PI_15 / 2D) + (((ToNum(i_486) * 2D) * PI_15) / 3D)) + PI_15);
bx_489 = (FdLibm.Cos(t_488) * 17D);
bz_490 = (FdLibm.Sin(t_488) * 17D);
tx_491 = (FdLibm.Cos(t_488) * 11D);
tz_492 = (FdLibm.Sin(t_488) * 11D);
PushC(L_472, ref _mc493[17], Lit(ref _sh[8], _ln[8], Arr(((V)(bx_489)), ((V)(10D)), ((V)(bz_490))), Add(Call(cyl3_37, V.Undef, C_471, Arr(((V)(bx_489)), ((V)(0D)), ((V)(bz_490))), Arr(((V)(tx_491)), ((V)((SY_416 - ST_417))), ((V)(tz_492))), ((V)(1.6)), ((V)("#b8834d")), Lit(ref _sh[7], _ln[7], ((V)(2D)))), Call(cyl3_37, V.Undef, C_471, Arr(((V)(bx_489)), ((V)((-0.1))), ((V)(bz_490))), Arr(((V)((bx_489 * 1.02))), ((V)(1.2)), ((V)((bz_490 * 1.02)))), ((V)(1.9)), ((V)("#3a3d44"))))));
return default;
}, 1, "", true));
Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis501, int _argc494, V i_500, V _a497, V _a498, V _a499, V[] _rest495) => {
MC[] _mc506 = _mc;
double t0_502 = 0;
double t1_503 = 0;
double r_504 = 0;
double y_505 = 0;
t0_502 = (((PI_15 / 2D) + (((ToNum(i_500) * 2D) * PI_15) / 3D)) + PI_15);
t1_503 = (t0_502 + ((2D * PI_15) / 3D));
r_504 = 14.6;
y_505 = 13D;
PushC(L_472, ref _mc506[18], Lit(ref _sh[9], _ln[9], Arr(((V)((((FdLibm.Cos(t0_502) + FdLibm.Cos(t1_503)) * r_504) / 2D))), ((V)(y_505)), ((V)((((FdLibm.Sin(t0_502) + FdLibm.Sin(t1_503)) * r_504) / 2D)))), Call(cyl3_37, V.Undef, C_471, Arr(((V)((FdLibm.Cos(t0_502) * r_504))), ((V)(y_505)), ((V)((FdLibm.Sin(t0_502) * r_504)))), Arr(((V)((FdLibm.Cos(t1_503) * r_504))), ((V)(y_505)), ((V)((FdLibm.Sin(t1_503) * r_504)))), ((V)(0.9)), ((V)("#a8743f")))));
return default;
}, 1, "", true));
s_473 = Add(s_473, Call(zsort_31, V.Undef, C_471, L_472));
s_473 = ((V)(JsStrBuf.Begin().V(s_473).V(Call(cyl3_37, V.Undef, C_471, Arr(((V)(0D)), ((V)((SY_416 - ST_417))), ((V)(0D))), Arr(((V)(0D)), ((V)(SY_416)), ((V)(0D))), ((V)(17D)), ((V)("#c99257")), Lit(ref _sh[10], _ln[10], ((V)(17D))))).S(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_471, Arr(((V)(0D)), ((V)((SY_416 + 0.03))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><circle r=\"15.5\" fill=\"none\" stroke=\"#a8743f\" stroke-width=\"0.4\"/><circle r=\"10\" fill=\"none\" stroke=\"#a8743f\" stroke-width=\"0.3\" stroke-opacity=\"0.6\"/><path d=\"M-12 -3Q-2 -6 12 -2\" stroke=\"#e8b47a\" stroke-width=\"0.4\" fill=\"none\"/></g>")).End()));
ab_474 = Arr(((V)(5D)), ((V)((SY_416 + TH_414))), ((V)((-3D))));
tip1_475 = Arr(((V)((-14D))), ((V)(((SY_416 + TH_414) + 34D))), ((V)((-9D))));
tip2_476 = Arr(((V)(24D)), ((V)(((SY_416 + TH_414) + 30D))), ((V)((-6D))));
ears_477 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Add(Add(Add(Call(sph_29, V.Undef, C_471, ab_474, ((V)(4D)), ((V)("#33363d"))), Call(cyl3_37, V.Undef, C_471, ab_474, tip1_475, ((V)(0.5)), ((V)("#d9dde2")))), Call(cyl3_37, V.Undef, C_471, Arr(((V)((ToNum(Add(GetI(ab_474, 0), GetI(tip1_475, 0))) * 0.5))), ((V)((ToNum(Add(GetI(ab_474, 1), GetI(tip1_475, 1))) * 0.5))), ((V)((-6D)))), tip1_475, ((V)(0.35)), ((V)("#eef0f2")))), Call(sph_29, V.Undef, C_471, tip1_475, ((V)(1D)), ((V)("#c9ced3")))), Call(cyl3_37, V.Undef, C_471, ab_474, Arr(((V)(16D)), ((V)(((SY_416 + TH_414) + 18D))), ((V)((-4D)))), ((V)(0.5)), ((V)("#d9dde2")))), Call(cyl3_37, V.Undef, C_471, Arr(((V)(16D)), ((V)(((SY_416 + TH_414) + 18D))), ((V)((-4D)))), tip2_476, ((V)(0.4)), ((V)("#eef0f2")))), Call(sph_29, V.Undef, C_471, tip2_476, ((V)(2.8)), ((V)("#dfe3e8")), NewObj(0).V))).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_24, V.Undef, InvokeC(C_471, "p", ref _mc507[19], GetI(tip2_476, 0), GetI(tip2_476, 1), GetI(tip2_476, 2)))), ")\"><path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)(((-1.6) * ToNum(GetC(C_471, "k", ref _ic508[27]))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-0.6) * ToNum(GetC(C_471, "k", ref _ic508[28]))))))), "l", ToStr(Call(f1_21, V.Undef, ((V)((1.2 * ToNum(GetC(C_471, "k", ref _ic508[29]))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((0.8 * ToNum(GetC(C_471, "k", ref _ic508[30]))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((1.4 * ToNum(GetC(C_471, "k", ref _ic508[31]))))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-1D) * ToNum(GetC(C_471, "k", ref _ic508[32]))))))), "\" stroke=\"#9aa0a6\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((0.3 * ToNum(GetC(C_471, "k", ref _ic508[33]))))))), "\" fill=\"none\"/></g>")).End()));
ap_478 = InvokeC(C_471, "p", ref _mc507[20], GetI(ab_474, 0), GetI(ab_474, 1), GetI(ab_474, 2));
tv_479 = Call(box3_36, V.Undef, C_471, Lit(ref _sh[12], _ln[12], Arr(((V)(0D)), ((V)(SY_416)), ((V)(0D))), ((V)(TW_413)), ((V)(TH_414)), ((V)(TD_415)), ((V)(4D)), TB_412, Lit(ref _sh[11], _ln[11], face_419, top_420, side_421, side_421)));
s_473 = ((V)(JsStrBuf.Begin().V(s_473).V(tv_479).S(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("rotate")), ((V)(string.Concat("-1.6 ", ToStr(Call(P2_24, V.Undef, ap_478)), ";1.8 ", ToStr(Call(P2_24, V.Undef, ap_478)), ";-1.6 ", ToStr(Call(P2_24, V.Undef, ap_478))))), ((V)(4.2)), ((V)(0D)), Call(SPL_20, V.Undef, ((V)(2D))))), ToStr(ears_477), "</g>")).End()));
s_473 = Add(s_473, Call(curve_35, V.Undef, C_471, Arr(Arr(((V)(16D)), ((V)((SY_416 + 6D))), ((V)(((-TD_415) / 2D)))), Arr(((V)(24D)), ((V)((SY_416 - 10D))), ((V)((-20D)))), Arr(((V)(20D)), ((V)(4D)), ((V)((-24D)))), Arr(((V)(30D)), ((V)(0.3)), ((V)((-18D))))), ((V)("#2a2a2e")), ((V)(1.2))));
if (Truthy(mu_411)) {
s_473 = Add(s_473, InvokeC(Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis516, int _argc509, V i_515, V _a512, V _a513, V _a514, V[] _rest510) => {
return Call(note_42, V.Undef, C_471, ((V)((24D + (ToNum(i_515) * 3D)))), ((V)(((SY_416 + TH_414) + 4D))), ((V)(8D)), i_515, ((V)("#3a7a5c")));
}, 1, "", true)), "join", ref _mc507[21], ((V)(""))));
}
Call(ext_30, V.Undef, C_471, Arr(Arr(((V)((ToNum(GetI(tip1_475, 0)) - 4D))), Add(GetI(tip1_475, 1), ((V)(4D))), GetI(tip1_475, 2)), Arr(Add(GetI(tip2_476, 0), ((V)(4D))), Add(GetI(tip2_476, 1), ((V)(4D))), GetI(tip2_476, 2))));
return Lit(ref _sh[13], _ln[13], DEF18_40, s_473, InvokeC(C_471, "bb", ref _mc507[22], ((V)(4D))));
return default;
}, 1, "", true), ref _ic422[34]);
return D_418;
return default;
}, 1, "", true), ref _ic61[35]);
UID_51 = 0D;
artPic_52 = Fn((V _arrowThis526, int _argc517, V W_523, V Hh_524, V id_525, V _a522, V[] _rest518) => {
MC[] _mc535 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><clipPath id=\"", ToStr(id_525), "\"><rect width=\"", ToStr(Call(f1_21, V.Undef, W_523)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_524)), "\"/></clipPath></defs><g clip-path=\"url(#", ToStr(id_525), ")\"><g transform=\"scale(", ToStr(Call(n4_22, V.Undef, ((V)((ToNum(W_523) / 160D))))), " ", ToStr(Call(n4_22, V.Undef, ((V)((ToNum(Hh_524) / 90D))))), ")\">")).S(string.Concat("<rect width=\"160\" height=\"90\" fill=\"#f6ead3\"/><circle cx=\"104\" cy=\"36\" r=\"17\" fill=\"#f08a6a\"/><circle cx=\"104\" cy=\"36\" r=\"24\" fill=\"#f08a6a\" opacity=\"0.18\"/>", "")).S(string.Concat("<path d=\"M0 60Q34 38 72 54T160 48V90H0Z\" fill=\"#8fb39a\"/><path d=\"M0 70Q48 54 96 66T160 62V90H0Z\" fill=\"#3f7f78\"/><path d=\"M0 80Q60 70 120 78T160 76V90H0Z\" fill=\"#e3b24f\"/>", "")).S(string.Concat("<path d=\"M30 26l3 2 3 -2M44 20l2.4 1.6 2.4 -1.6M52 30l2 1.4 2 -1.4\" stroke=\"#5a4a3a\" stroke-width=\"0.9\" fill=\"none\" stroke-linecap=\"round\"/>", "")).V(InvokeC(Call(rep_23, V.Undef, ((V)(16D)), Fn((V _arrowThis534, int _argc527, V i_533, V _a530, V _a531, V _a532, V[] _rest528) => {
return ((V)(string.Concat("<path d=\"M", NumStr(((ToNum(i_533) * 37D) % 160D)), " ", NumStr(((ToNum(i_533) * 23D) % 90D)), "l2 1\" stroke=\"#8a7050\" stroke-opacity=\"0.18\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc535[23], ((V)("")))).S(string.Concat("</g><rect x=\"-60\" width=\"34\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_524)), "\" fill=\"url(#p15shn)\" opacity=\"0.28\" transform=\"skewX(-16)\">", ToStr(Call(an_18, V.Undef, ((V)("x")), ((V)(string.Concat("-60;", ToStr(Call(f1_21, V.Undef, Add(W_523, ((V)(80D)))))))), ((V)(11D)))), "</rect></g>")).End()));
}, 3, "", true);
SetC(N_13, "frame18", Fn((V _arrowThis543, int _argc536, V S_542, V _a539, V _a540, V _a541, V[] _rest537) => {
IC[] _ic555 = _ic;
V T_544 = default;
V on_545 = default;
double SW_546 = 0;
double SH_547 = 0;
double MT_548 = 0;
double FB_549 = 0;
double FW_550 = 0;
double FH_551 = 0;
double ZF_552 = 0;
V OAK_553 = default;
V D_554 = default;
T_544 = Call(tvState_45, V.Undef, S_542);
on_545 = GetC(T_544, "on", ref _ic555[36]);
SW_546 = 120D;
SH_547 = 67.5;
MT_548 = 3.4;
FB_549 = 5.6;
FW_550 = (SW_546 + (2D * (MT_548 + FB_549)));
FH_551 = (SH_547 + (2D * (MT_548 + FB_549)));
ZF_552 = 3.6;
OAK_553 = ((V)("#d2a66c"));
D_554 = Lit(ref _sh[15], _ln[15], ((V)((FW_550 + 6D))), ((V)(8D)), ((V)("wall")), ((V)(40D)), ((V)("watch")), Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(150D))), FnTup((V _arrowThis562, int _argc556, V _a558, V _a559, V _a560, V _a561, V[] _rest557) => {
return new Tup(Call(scr_48, V.Undef, ((V)(0D)), ((V)((FB_549 + MT_548))), ((V)((ZF_552 + 0.3))), ((V)(SW_546)), ((V)(SH_547))));
}, 0, "build", true));
SetC(D_554, "fx", Fn((V _arrowThis570, int _argc563, V ctx_569, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc577 = _mc;
IC[] _ic602 = _ic;
V C_571 = default;
V sid_572 = default;
JsStrBuf s_573 = null;
V pic_574 = default;
V f_575 = default;
V lp_576 = default;
C_571 = Call(cam_16, V.Undef, ctx_569);
sid_572 = InvokeC(C_571, "u", ref _mc577[24], ((V)("ar")));
s_573 = JsStrBuf.Local("");
s_573.V(Call(WD_32, V.Undef, C_571, ((V)((((-FW_550) / 2D) + 1.6))), ((V)((FH_551 - 3D))), ((V)(0.1)), ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, ((V)((FW_550 + 4D))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 + 5D))))), "\" rx=\"2\" fill=\"#000000\" opacity=\"0.1\"/><rect x=\"1.6\" y=\"1.6\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)(FW_550)))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 + 1.6))))), "\" rx=\"1.4\" fill=\"#000000\" opacity=\"0.14\"/>"))), ((V)(FW_550)), ((V)(FH_551))));
pic_574 = Call(tvPic_46, V.Undef, Lit(ref _sh[16], _ln[16], Fn((V _arrowThis585, int _argc578, V q_584, V _a581, V _a582, V _a583, V[] _rest579) => {
return Add(Add(sid_572, q_584), ((V)(++UID_51)));
}, 1, "u", true)), ((V)(SW_546)), ((V)(SH_547)), ((V)("clean")), ((V)(0D)), T_544, Call(artPic_52, V.Undef, ((V)(SW_546)), ((V)(SH_547)), sid_572));
f_575 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, ((V)(FW_550)))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)(FH_551)))), "\" fill=\"", ToStr(OAK_553), "\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(7D)), Fn((V _arrowThis593, int _argc586, V i_592, V _a589, V _a590, V _a591, V[] _rest587) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_21, V.Undef, ((V)((1D + (ToNum(i_592) * 0.7)))))), "H", ToStr(Call(f1_21, V.Undef, ((V)(FW_550)))), "\" stroke=\"#b5864e\" stroke-opacity=\"0.35\" stroke-width=\"0.25\"/>")));
}, 1, "", true)), "join", ref _mc577[25], ((V)("")))).S(string.Concat("<path d=\"M0 0H", ToStr(Call(f1_21, V.Undef, ((V)(FW_550)))), "V", ToStr(Call(f1_21, V.Undef, ((V)(FH_551)))), "H0Z M", NumStr(FB_549), " ", NumStr(FB_549), "V", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 - FB_549))))), "H", ToStr(Call(f1_21, V.Undef, ((V)((FW_550 - FB_549))))), "V", NumStr(FB_549), "Z\" fill=\"#000000\" fill-opacity=\"0\" stroke=\"#8a5e2e\" stroke-opacity=\"0.5\" stroke-width=\"0.4\"/>")).S(string.Concat("<path d=\"M", NumStr(FB_549), " ", NumStr(FB_549), "L", ToStr(Call(f1_21, V.Undef, ((V)((FB_549 - 1.2))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FB_549 - 1.2))))), "M", ToStr(Call(f1_21, V.Undef, ((V)((FW_550 - FB_549))))), " ", NumStr(FB_549), "L", ToStr(Call(f1_21, V.Undef, ((V)(((FW_550 - FB_549) + 1.2))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FB_549 - 1.2))))), "M", NumStr(FB_549), " ", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 - FB_549))))), "L", ToStr(Call(f1_21, V.Undef, ((V)((FB_549 - 1.2))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((FH_551 - FB_549) + 1.2))))), "M", ToStr(Call(f1_21, V.Undef, ((V)((FW_550 - FB_549))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 - FB_549))))), "L", ToStr(Call(f1_21, V.Undef, ((V)(((FW_550 - FB_549) + 1.2))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((FH_551 - FB_549) + 1.2))))), "\" stroke=\"#8a5e2e\" stroke-opacity=\"0.45\" stroke-width=\"0.3\"/>")).S(string.Concat("<rect x=\"", NumStr(FB_549), "\" y=\"", NumStr(FB_549), "\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((FW_550 - (2D * FB_549)))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 - (2D * FB_549)))))), "\" fill=\"#fbf7ee\"/><rect x=\"", NumStr(FB_549), "\" y=\"", NumStr(FB_549), "\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((FW_550 - (2D * FB_549)))))), "\" height=\"1.2\" fill=\"#000000\" opacity=\"0.08\"/><rect x=\"", NumStr(FB_549), "\" y=\"", NumStr(FB_549), "\" width=\"1\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 - (2D * FB_549)))))), "\" fill=\"#000000\" opacity=\"0.06\"/>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_21, V.Undef, ((V)((FB_549 + MT_548))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FB_549 + MT_548))))), ")\">", ToStr(pic_574), "<rect width=\"", NumStr(SW_546), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)(SH_547)))), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.18\" stroke-width=\"0.4\"/></g>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((FW_550 - 2D))))), " 1H1V", ToStr(Call(f1_21, V.Undef, ((V)((FH_551 - 2D))))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.35\" stroke-width=\"0.5\" fill=\"none\"/>")).End()));
s_573.V(Call(box3_36, V.Undef, C_571, Lit(ref _sh[18], _ln[18], Arr(((V)(0D)), ((V)(0D)), ((V)((ZF_552 / 2D)))), ((V)(FW_550)), ((V)(FH_551)), ((V)(ZF_552)), ((V)(0.6)), OAK_553, Lit(ref _sh[17], _ln[17], f_575, InvokeC(Call(rep_23, V.Undef, ((V)(5D)), Fn((V _arrowThis601, int _argc594, V i_600, V _a597, V _a598, V _a599, V[] _rest595) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_21, V.Undef, ((V)((0.5 + (ToNum(i_600) * 0.6)))))), "H", ToStr(Call(f1_21, V.Undef, ((V)(FW_550)))), "\" stroke=\"#b5864e\" stroke-opacity=\"0.4\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _mc577[26], ((V)("")))))));
lp_576 = InvokeC(C_571, "p", ref _mc577[27], ((V)(0D)), ((V)((-1.6))), ((V)(ZF_552)));
s_573.S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, GetI(lp_576, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, GetI(lp_576, 1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((0.6 * ToNum(GetC(C_571, "k", ref _ic602[37]))))))), "\" fill=\"", (Truthy(on_545) ? "#9dffb8" : "#fff4d6"), "\">", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)((Truthy(on_545) ? "1;1" : "0.35;0.9;0.35"))), ((V)(3.2)))), "</circle>"));
return Lit(ref _sh[19], _ln[19], DEF18_40, ((V)(s_573.Str)), InvokeC(C_571, "bb", ref _mc577[28], ((V)(4D))));
return default;
}, 1, "", true), ref _ic555[38]);
return D_554;
return default;
}, 1, "", true), ref _ic61[39]);
SetC(N_13, "console18", Fn((V _arrowThis610, int _argc603, V S_609, V _a606, V _a607, V _a608, V[] _rest604) => {
MC[] _mc665 = _mc;
IC[] _ic631 = _ic;
V T_611 = default;
V on_612 = default;
V nz_613 = default;
V WAL_614 = default;
double CW_615 = 0;
double CH_616 = 0;
double CD_617 = 0;
double LG_618 = 0;
double TY_619 = 0;
V CRM_620 = default;
double TW_621 = 0;
double TH_622 = 0;
double TD_623 = 0;
double PY_624 = 0;
V D_625 = default;
V grill_626 = default;
V front_627 = default;
V topD_628 = default;
V tvF_629 = default;
V tvS_630 = default;
T_611 = Call(tvState_45, V.Undef, S_609);
on_612 = (GtN(GetC(T_611, "ch", ref _ic631[40]), 0D) ? V.True : V.False);
nz_613 = (!(!(Truthy(GetC(T_611, "nz", ref _ic631[41])))) ? V.True : V.False);
WAL_614 = ((V)("#8b5a34"));
CW_615 = 152D;
CH_616 = 30D;
CD_617 = 34D;
LG_618 = 12D;
TY_619 = (LG_618 + CH_616);
CRM_620 = ((V)("#efe3c4"));
TW_621 = 64D;
TH_622 = 44D;
TD_623 = 26D;
PY_624 = (TY_619 + 2.6);
D_625 = Lit(ref _sh[21], _ln[21], ((V)((CW_615 + 4D))), ((V)((CD_617 + 6D))), ((V)("watch")), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)(110D))), ((V)(TY_619)), FnTup((V _arrowThis638, int _argc632, V _a634, V _a635, V _a636, V _a637, V[] _rest633) => {
return new Tup(Call(scr_48, V.Undef, ((V)((-6D))), ((V)((PY_624 + 4.4))), ((V)(((TD_623 / 2D) + 0.3))), ((V)(46D)), ((V)(32D))));
}, 0, "build", true));
grill_626 = Fn((V _arrowThis647, int _argc639, V x0_645, V w_646, V _a643, V _a644, V[] _rest640) => {
MC[] _mc656 = _mc;
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", ToStr(x0_645), "\" y=\"3\" width=\"", ToStr(w_646), "\" height=\"", NumStr((CH_616 - 6D)), "\" rx=\"1.6\" fill=\"url(#q18cl)\"/><rect x=\"", ToStr(x0_645), "\" y=\"3\" width=\"", ToStr(w_646), "\" height=\"", NumStr((CH_616 - 6D)), "\" rx=\"1.6\" fill=\"none\" stroke=\"#5a3a1c\" stroke-width=\"0.6\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(5D)), Fn((V _arrowThis655, int _argc648, V i_654, V _a651, V _a652, V _a653, V[] _rest649) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_21, V.Undef, Add(x0_645, ((V)(2D))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((6D + (ToNum(i_654) * 4.4)))))), "H", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(Add(x0_645, w_646)) - 2D))))), "\" stroke=\"#7a3d12\" stroke-opacity=\"0.35\" stroke-width=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc656[29], ((V)("")))).End()));
}, 2, "", true);
front_627 = ((V)(JsStrBuf.Begin().V(Add(Call(grill_626, V.Undef, ((V)(4D)), ((V)(42D))), Call(grill_626, V.Undef, ((V)((CW_615 - 46D))), ((V)(42D))))).S(string.Concat("<rect x=\"50\" y=\"3\" width=\"25\" height=\"", NumStr((CH_616 - 6D)), "\" rx=\"1\" fill=\"", ToStr(Call(shade_11, V.Undef, WAL_614, ((V)(1.08)))), "\" stroke=\"#5a3a1c\" stroke-width=\"0.4\"/><rect x=\"77\" y=\"3\" width=\"25\" height=\"", NumStr((CH_616 - 6D)), "\" rx=\"1\" fill=\"", ToStr(Call(shade_11, V.Undef, WAL_614, ((V)(1.08)))), "\" stroke=\"#5a3a1c\" stroke-width=\"0.4\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(9D)), Fn((V _arrowThis664, int _argc657, V i_663, V _a660, V _a661, V _a662, V[] _rest658) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((52D + (ToNum(i_663) * 2.6)))))), " 4.5V", NumStr((CH_616 - 4.5)), "M", ToStr(Call(f1_21, V.Undef, ((V)((79D + (ToNum(i_663) * 2.6)))))), " 4.5V", NumStr((CH_616 - 4.5)), "\" stroke=\"#5a3a1c\" stroke-opacity=\"0.35\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc665[30], ((V)("")))).S(string.Concat("<circle cx=\"73\" cy=\"15\" r=\"1.5\" fill=\"#d9b25a\" stroke=\"#8a6420\" stroke-width=\"0.4\"/><circle cx=\"79\" cy=\"15\" r=\"1.5\" fill=\"#d9b25a\" stroke=\"#8a6420\" stroke-width=\"0.4\"/>", "")).S(string.Concat("<path d=\"M2 ", NumStr((CH_616 - 1.4)), "H", NumStr((CW_615 - 2D)), "\" stroke=\"#d9b25a\" stroke-width=\"0.7\"/>")).End()));
topD_628 = InvokeC(Call(rep_23, V.Undef, ((V)(6D)), Fn((V _arrowThis673, int _argc666, V i_672, V _a669, V _a670, V _a671, V[] _rest667) => {
return ((V)(string.Concat("<path d=\"M2 ", ToStr(Call(f1_21, V.Undef, ((V)((3D + (ToNum(i_672) * 5.4)))))), "Q", NumStr((CW_615 / 2D)), " ", ToStr(Call(f1_21, V.Undef, ((V)(((1D + (ToNum(i_672) * 5.4)) + ((ToNum(i_672) % 2D) * 2D)))))), " ", NumStr((CW_615 - 2D)), " ", ToStr(Call(f1_21, V.Undef, ((V)((3D + (ToNum(i_672) * 5.4)))))), "\" stroke=\"#5a3a1c\" stroke-opacity=\"0.25\" stroke-width=\"0.35\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc665[31], ((V)("")));
tvF_629 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"2.4\" y=\"2.4\" width=\"", NumStr((TW_621 - 4.8)), "\" height=\"", NumStr((TH_622 - 4.8)), "\" rx=\"6\" fill=\"", ToStr(Call(shade_11, V.Undef, CRM_620, ((V)(0.94)))), "\"/><rect x=\"3.4\" y=\"3.4\" width=\"48\" height=\"34\" rx=\"7\" fill=\"#3a3226\"/>")).S(string.Concat("<g transform=\"translate(4.4 4.4)\">", ToStr(Call(tvPic_46, V.Undef, Lit(ref _sh[22], _ln[22], Fn((V _arrowThis681, int _argc674, V q_680, V _a677, V _a678, V _a679, V[] _rest675) => {
return ((V)(JsStrBuf.Begin().S("cv").V(q_680).N(++UID_51).End()));
}, 1, "u", true)), ((V)(46D)), ((V)(32D)), ((V)("vint")), ((V)(6D)), T_611, Call(glass_47, V.Undef, ((V)(46D)), ((V)(32D)), ((V)(6D)), ((V)("url(#q18crt)"))))), "</g>")).S(string.Concat("<rect x=\"53.4\" y=\"3.4\" width=\"8\" height=\"34\" rx=\"2\" fill=\"", ToStr(WAL_614), "\"/>")).V(Call(knob_49, V.Undef, ((V)(57.4)), ((V)(9D)), ((V)(2.6)))).V(Call(knob_49, V.Undef, ((V)(57.4)), ((V)(17D)), ((V)(2.1)))).V(InvokeC(Call(rep_23, V.Undef, ((V)(6D)), Fn((V _arrowThis689, int _argc682, V i_688, V _a685, V _a686, V _a687, V[] _rest683) => {
return ((V)(string.Concat("<rect x=\"54.8\" y=\"", ToStr(Call(f1_21, V.Undef, ((V)((22.4 + (ToNum(i_688) * 1.9)))))), "\" width=\"5.2\" height=\"0.9\" rx=\"0.45\" fill=\"#3a2614\"/>")));
}, 1, "", true)), "join", ref _mc665[32], ((V)("")))).S(string.Concat("<text x=\"27.4\" y=\"41.2\" text-anchor=\"middle\" font-size=\"2.3\" font-family=\"'Fredoka','Comic Sans MS',sans-serif\" font-weight=\"700\" letter-spacing=\"0.5\" fill=\"#8b5a34\">Squish-o-Vision</text>", "")).V(Call(led_50, V.Undef, ((V)(50.6)), ((V)(40.4)), on_612, ((V)("#ffb347")))).End()));
tvS_630 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"", NumStr(TD_623), "\" height=\"", NumStr(TH_622), "\" fill=\"", ToStr(WAL_614), "\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(5D)), Fn((V _arrowThis697, int _argc690, V i_696, V _a693, V _a694, V _a695, V[] _rest691) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_21, V.Undef, ((V)((4D + (ToNum(i_696) * 8D)))))), "Q", NumStr((TD_623 / 2D)), " ", ToStr(Call(f1_21, V.Undef, ((V)((2D + (ToNum(i_696) * 8D)))))), " ", NumStr(TD_623), " ", ToStr(Call(f1_21, V.Undef, ((V)((5D + (ToNum(i_696) * 8D)))))), "\" stroke=\"#5a3a1c\" stroke-opacity=\"0.35\" stroke-width=\"0.35\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc665[33], ((V)("")))).End()));
SetC(D_625, "fx", Fn((V _arrowThis705, int _argc698, V ctx_704, V _a701, V _a702, V _a703, V[] _rest699) => {
MC[] _mc734 = _mc;
V C_706 = default;
V L_707 = default;
V s_708 = default;
double tx_709 = 0;
double tz_710 = 0;
double ty_711 = 0;
V rec_712 = default;
V pv_713 = default;
V hd_714 = default;
double ax_715 = 0;
double az_716 = 0;
V vu_717 = default;
V a0_718 = default;
C_706 = Call(cam_16, V.Undef, ctx_704);
L_707 = Arr();
s_708 = Call(shadow_26, V.Undef, C_706, ((V)(0D)), ((V)(0D)), ((V)(((CW_615 / 2D) + 4D))), ((V)(((CD_617 / 2D) + 4D))), ((V)(0.75)));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc734[35], Fn((V _arrowThis730, int _argc719, V _a721, V _a722, V _a723, V _a724, V[] _rest720) => {
MC[] _mc733 = _mc;
double x_731 = 0;
double z_732 = 0;
V sx_727 = default;
V sz_729 = default;
{ V _t725 = ListOf(_a721);
{ V _t726 = GetIdx(_t725, 0D);
sx_727 = _t726; }
{ V _t728 = GetIdx(_t725, 1D);
sz_729 = _t728; }
}
x_731 = (ToNum(sx_727) * ((CW_615 / 2D) - 8D));
z_732 = (ToNum(sz_729) * ((CD_617 / 2D) - 5D));
PushC(L_707, ref _mc733[34], Lit(ref _sh[25], _ln[25], Arr(((V)(x_731)), ((V)(4D)), ((V)(z_732))), Add(Call(cyl3_37, V.Undef, C_706, Arr(((V)((x_731 + (ToNum(sx_727) * 3D)))), ((V)(0D)), ((V)((z_732 + (ToNum(sz_729) * 2D))))), Arr(((V)(x_731)), ((V)(LG_618)), ((V)(z_732))), ((V)(1.1)), WAL_614, Lit(ref _sh[23], _ln[23], ((V)(2.2)))), Call(cyl3_37, V.Undef, C_706, Arr(((V)((x_731 + (ToNum(sx_727) * 3D)))), ((V)(0D)), ((V)((z_732 + (ToNum(sz_729) * 2D))))), Arr(((V)((x_731 + (ToNum(sx_727) * 2.8)))), ((V)(1.8)), ((V)((z_732 + (ToNum(sz_729) * 1.9))))), ((V)(1.25)), ((V)("#d9b25a")), Lit(ref _sh[24], _ln[24], ((V)("gloss")))))));
return default;
}, 1, "", true));
s_708 = Add(s_708, Call(zsort_31, V.Undef, C_706, L_707));
s_708 = Add(s_708, Call(box3_36, V.Undef, C_706, Lit(ref _sh[27], _ln[27], Arr(((V)(0D)), ((V)(LG_618)), ((V)(0D))), ((V)(CW_615)), ((V)(CH_616)), ((V)(CD_617)), ((V)(2D)), WAL_614, Lit(ref _sh[26], _ln[26], front_627, topD_628))));
tx_709 = (-50D);
tz_710 = 1D;
ty_711 = (TY_619 + 4D);
s_708 = Add(s_708, Call(box3_36, V.Undef, C_706, Lit(ref _sh[29], _ln[29], Arr(((V)(tx_709)), ((V)(TY_619)), ((V)(tz_710))), ((V)(40D)), ((V)(4D)), ((V)(30D)), ((V)(1.4)), ((V)("#c79a64")), Lit(ref _sh[28], _ln[28], ((V)(string.Concat("<circle cx=\"34\" cy=\"2\" r=\"0.8\" fill=\"", (Truthy(on_612) ? "#ff5a4a" : "#5a3a1c"), "\"/><text x=\"6\" y=\"2.8\" ", ToStr(FONT_25), " font-size=\"1.6\" fill=\"#5a3a1c\">33 \u00b7 45</text>")))))));
s_708 = Add(s_708, Call(cyl3_37, V.Undef, C_706, Arr(((V)((tx_709 - 4D))), ((V)(ty_711)), ((V)(tz_710))), Arr(((V)((tx_709 - 4D))), ((V)((ty_711 + 1.3))), ((V)(tz_710))), ((V)(13D)), ((V)("#c9ced6")), Lit(ref _sh[30], _ln[30], ((V)("gloss")))));
rec_712 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"12\" fill=\"#17161a\"/>", "")).V(InvokeC(Call(rep_23, V.Undef, ((V)(6D)), Fn((V _arrowThis742, int _argc735, V i_741, V _a738, V _a739, V _a740, V[] _rest736) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_21, V.Undef, ((V)((5.6 + (ToNum(i_741) * 1.05)))))), "\" fill=\"none\" stroke=\"#2c2b31\" stroke-width=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc734[36], ((V)("")))).S(string.Concat("<path d=\"M-9 -6A11 11 0 0 1 -2 -11\" stroke=\"#ffffff\" stroke-opacity=\"0.22\" stroke-width=\"0.7\" fill=\"none\"/>", "")).S(string.Concat("<circle r=\"4.2\" fill=\"#e8504a\"/><path d=\"M-2.6 -0.6H2.6\" stroke=\"#ffffff\" stroke-width=\"0.6\"/><circle r=\"0.6\" fill=\"#d9dde2\"/>", "")).End()));
s_708 = ((V)(JsStrBuf.Begin().V(s_708).S(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_706, Arr(((V)((tx_709 - 4D))), ((V)((ty_711 + 1.35))), ((V)(tz_710))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><g>", ToStr((Truthy(on_612) ? Call(at_19, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(1.8))) : ((V)("")))), ToStr(rec_712), "</g></g>")).End()));
pv_713 = Arr(((V)((tx_709 + 14D))), ((V)((ty_711 + 1.5))), ((V)((tz_710 - 10D))));
hd_714 = (Truthy(on_612) ? Arr(((V)((tx_709 - 1D))), ((V)((ty_711 + 2.4))), ((V)((tz_710 + 2D)))) : Arr(((V)((tx_709 + 15D))), ((V)((ty_711 + 2D))), ((V)((tz_710 + 8D)))));
s_708 = Add(s_708, Add(Add(Call(cyl3_37, V.Undef, C_706, Arr(GetI(pv_713, 0), ((V)(ty_711)), GetI(pv_713, 2)), pv_713, ((V)(1.6)), ((V)("#9aa0a6"))), Call(cyl3_37, V.Undef, C_706, pv_713, hd_714, ((V)(0.4)), ((V)("#e4e7ea")))), Call(box3_36, V.Undef, C_706, Lit(ref _sh[31], _ln[31], Arr(GetI(hd_714, 0), ((V)((ToNum(GetI(hd_714, 1)) - 1D))), GetI(hd_714, 2)), ((V)(2.2)), ((V)(1.2)), ((V)(3D)), ((V)(0.3)), ((V)("#3a3d44"))))));
ax_715 = 52D;
az_716 = (-1D);
vu_717 = Fn((V _arrowThis751, int _argc743, V x_749, V ph_750, V _a747, V _a748, V[] _rest744) => {
return ((V)(string.Concat("<rect x=\"", ToStr(x_749), "\" y=\"1.6\" width=\"9\" height=\"5\" rx=\"0.6\" fill=\"#f4e6c0\" stroke=\"#5a4a2a\" stroke-width=\"0.3\"/><path d=\"M", ToStr(Add(x_749, ((V)(1.2)))), " 5.6A3.6 3.6 0 0 1 ", ToStr(Add(x_749, ((V)(7.8)))), " 5.6\" stroke=\"#c0392b\" stroke-width=\"0.25\" fill=\"none\"/><g transform=\"translate(", ToStr(Add(x_749, ((V)(4.5)))), " 6.2)\"><path d=\"M0 0L0 -3.8\" stroke=\"#2a2a2a\" stroke-width=\"0.35\">", ToStr((Truthy(on_612) ? Call(at_19, V.Undef, ((V)("rotate")), ((V)("-40;30;-10;40;-30;-40")), ((V)(1.3)), ph_750, ((V)(""))) : ((V)("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"-42;-42\" dur=\"1s\"/>")))), "</path></g>")));
}, 2, "", true);
s_708 = Add(s_708, Call(box3_36, V.Undef, C_706, Lit(ref _sh[33], _ln[33], Arr(((V)(ax_715)), ((V)(TY_619)), ((V)(az_716))), ((V)(34D)), ((V)(9D)), ((V)(22D)), ((V)(1.2)), ((V)("#2f2a26")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().V(Add(Add(Call(vu_717, V.Undef, ((V)(3D)), ((V)(0D))), Call(vu_717, V.Undef, ((V)(13D)), ((V)((-0.4))))), Call(knob_49, V.Undef, ((V)(27.5)), ((V)(4.5)), ((V)(2.2))))).S(string.Concat("<path d=\"M2 8.2H32\" stroke=\"#d9b25a\" stroke-width=\"0.4\"/>", "")).End()))))));
Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis759, int _argc752, V i_758, V _a755, V _a756, V _a757, V[] _rest753) => {
MC[] _mc764 = _mc;
IC[] _ic765 = _ic;
double x_760 = 0;
double z_761 = 0;
double y0_762 = 0;
V gp_763 = default;
x_760 = ((ax_715 - 9D) + (ToNum(i_758) * 9D));
z_761 = (az_716 - 4D);
y0_762 = (TY_619 + 9D);
gp_763 = InvokeC(C_706, "p", ref _mc764[37], ((V)(x_760)), ((V)((y0_762 + 4.4))), ((V)(z_761)));
s_708 = ((V)(JsStrBuf.Begin().V(s_708).V(Call(cyl3_37, V.Undef, C_706, Arr(((V)(x_760)), ((V)(y0_762)), ((V)(z_761))), Arr(((V)(x_760)), ((V)((y0_762 + 1.6))), ((V)(z_761))), ((V)(2.4)), ((V)("#1d1e22")))).S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, GetI(gp_763, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, GetI(gp_763, 1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((3.4 * ToNum(GetC(C_706, "k", ref _ic765[42]))))))), "\" fill=\"url(#q18glw)\" opacity=\"", NumStr((Truthy(on_612) ? 0.9 : 0.35)), "\">", ToStr((Truthy(on_612) ? Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.8;0.95;0.7")), ((V)((1.1 + (ToNum(i_758) * 0.2))))) : ((V)("")))), "</circle>")).V(Call(cyl3_37, V.Undef, C_706, Arr(((V)(x_760)), ((V)((y0_762 + 1.6))), ((V)(z_761))), Arr(((V)(x_760)), ((V)((y0_762 + 8.4))), ((V)(z_761))), ((V)(2D)), ((V)("#fff1d6")), Lit(ref _sh[34], _ln[34], ((V)(0.55))))).V(InvokeC(Call(sph_29, V.Undef, C_706, Arr(((V)(x_760)), ((V)((y0_762 + 8.4))), ((V)(z_761))), ((V)(2D)), ((V)("#fff1d6")), NewObj(0).V), "replace", ref _mc764[38], ((V)("<circle")), ((V)("<circle opacity=\"0.55\"")))).End()));
return default;
}, 1, "", true));
s_708 = Add(s_708, Call(cyl3_37, V.Undef, C_706, Arr(((V)(0D)), ((V)(TY_619)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(PY_624)), ((V)((-1D)))), ((V)(7D)), ((V)("#d9b25a")), Lit(ref _sh[35], _ln[35], ((V)("gloss")))));
s_708 = Add(s_708, Call(box3_36, V.Undef, C_706, Lit(ref _sh[37], _ln[37], Arr(((V)(0D)), ((V)(PY_624)), ((V)((-1D)))), ((V)(TW_621)), ((V)(TH_622)), ((V)(TD_623)), ((V)(7D)), CRM_620, Lit(ref _sh[36], _ln[36], tvF_629, tvS_630, tvS_630, ((V)(string.Concat("<path d=\"M8 6H", NumStr((TW_621 - 8D)), "\" stroke=\"#000000\" stroke-opacity=\"0.08\" stroke-width=\"0.6\"/>")))))));
a0_718 = Arr(((V)(6D)), ((V)((PY_624 + TH_622))), ((V)((-4D))));
s_708 = Add(s_708, Add(Add(Add(Add(Call(sph_29, V.Undef, C_706, a0_718, ((V)(2.4)), ((V)("#d9b25a"))), Call(cyl3_37, V.Undef, C_706, a0_718, Arr(((V)((-10D))), ((V)(((PY_624 + TH_622) + 18D))), ((V)((-8D)))), ((V)(0.4)), ((V)("#e4e7ea")))), Call(cyl3_37, V.Undef, C_706, a0_718, Arr(((V)(20D)), ((V)(((PY_624 + TH_622) + 16D))), ((V)((-8D)))), ((V)(0.4)), ((V)("#e4e7ea")))), Call(sph_29, V.Undef, C_706, Arr(((V)((-10D))), ((V)(((PY_624 + TH_622) + 18D))), ((V)((-8D)))), ((V)(0.9)), ((V)("#d9b25a")))), Call(sph_29, V.Undef, C_706, Arr(((V)(20D)), ((V)(((PY_624 + TH_622) + 16D))), ((V)((-8D)))), ((V)(0.9)), ((V)("#d9b25a")))));
if (Truthy(on_612)) {
s_708 = Add(s_708, InvokeC(Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis773, int _argc766, V i_772, V _a769, V _a770, V _a771, V[] _rest767) => {
return Call(note_42, V.Undef, C_706, ((V)(((-60D) + (ToNum(i_772) * 7D)))), ((V)((TY_619 + 18D))), ((V)(6D)), i_772, ((V)("#8b4a1a")));
}, 1, "", true)), "join", ref _mc734[39], ((V)(""))));
}
return Lit(ref _sh[38], _ln[38], DEF18_40, s_708, InvokeC(C_706, "bb", ref _mc734[40], ((V)(4D))));
return default;
}, 1, "", true), ref _ic631[43]);
return D_625;
return default;
}, 1, "", true), ref _ic61[44]);
SetC(N_13, "oled18", Fn((V _arrowThis781, int _argc774, V S_780, V _a777, V _a778, V _a779, V[] _rest775) => {
MC[] _mc827 = _mc;
IC[] _ic802 = _ic;
V T_782 = default;
V on_783 = default;
double CW_784 = 0;
double CH_785 = 0;
double CD_786 = 0;
double PH_787 = 0;
double TY_788 = 0;
double SW_789 = 0;
double SH_790 = 0;
double BZ_791 = 0;
double PW_792 = 0;
double PB_793 = 0;
double SZ_794 = 0;
V WAL_795 = default;
V GOLD_796 = default;
V D_797 = default;
V flutes_798 = default;
double pw_799 = 0;
V front_800 = default;
V topD_801 = default;
T_782 = Call(tvState_45, V.Undef, S_780);
on_783 = GetC(T_782, "on", ref _ic802[45]);
CW_784 = 216D;
CH_785 = 30D;
CD_786 = 38D;
PH_787 = 4D;
TY_788 = (PH_787 + CH_785);
SW_789 = 200D;
SH_790 = 112.5;
BZ_791 = 1.3;
PW_792 = (SW_789 + (2D * BZ_791));
PB_793 = (TY_788 - 1.2);
SZ_794 = (-10D);
WAL_795 = ((V)("#3e2b22"));
GOLD_796 = ((V)("#d4af5a"));
D_797 = Lit(ref _sh[40], _ln[40], ((V)((CW_784 + 4D))), ((V)((CD_786 + 6D))), ((V)("watch")), Lit(ref _sh[39], _ln[39], ((V)(0D)), ((V)(150D))), FnTup((V _arrowThis809, int _argc803, V _a805, V _a806, V _a807, V _a808, V[] _rest804) => {
return new Tup(Call(scr_48, V.Undef, ((V)(0D)), ((V)((PB_793 + BZ_791))), ((V)((SZ_794 + 1D))), ((V)(SW_789)), ((V)(SH_790))));
}, 0, "build", true));
flutes_798 = Fn((V _arrowThis818, int _argc810, V x0_816, V w_817, V _a814, V _a815, V[] _rest811) => {
return ((V)(string.Concat("<rect x=\"", ToStr(x0_816), "\" y=\"2\" width=\"", ToStr(w_817), "\" height=\"", NumStr((CH_785 - 5D)), "\" fill=\"url(#q18fl)\"/><rect x=\"", ToStr(x0_816), "\" y=\"2\" width=\"", ToStr(w_817), "\" height=\"", NumStr((CH_785 - 5D)), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.35\" stroke-width=\"0.4\"/>")));
}, 2, "", true);
pw_799 = ((CW_784 - 10D) / 4D);
front_800 = ((V)(JsStrBuf.Begin().V(Add(Add(InvokeC(Call(rep_23, V.Undef, ((V)(4D)), Fn((V _arrowThis826, int _argc819, V i_825, V _a822, V _a823, V _a824, V[] _rest820) => {
return Call(flutes_798, V.Undef, ((V)((2D + (ToNum(i_825) * (pw_799 + 2D))))), ((V)(pw_799)));
}, 1, "", true)), "join", ref _mc827[41], ((V)(""))), InvokeC(Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis835, int _argc828, V i_834, V _a831, V _a832, V _a833, V[] _rest829) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)(((1D + (ToNum(Add(i_834, ((V)(1D)))) * (pw_799 + 2D))) - 0.4))))), "\" y=\"1\" width=\"1.2\" height=\"", NumStr((CH_785 - 2.6)), "\" fill=\"", ToStr(GOLD_796), "\"/>")));
}, 1, "", true)), "join", ref _mc827[42], ((V)("")))), InvokeC(InvokeC(Arr(((V)(1D)), ((V)(2D))), "map", ref _mc827[43], Fn((V _arrowThis843, int _argc836, V i_842, V _a839, V _a840, V _a841, V[] _rest837) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)(((ToNum(i_842) * (pw_799 + 2D)) - 1.6))))), "\" y=\"10\" width=\"0.9\" height=\"8\" rx=\"0.45\" fill=\"", ToStr(GOLD_796), "\"/><rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)(((ToNum(i_842) * (pw_799 + 2D)) + 2.5))))), "\" y=\"10\" width=\"0.9\" height=\"8\" rx=\"0.45\" fill=\"", ToStr(GOLD_796), "\"/>")));
}, 1, "", true)), "join", ref _mc827[44], ((V)(""))))).S(string.Concat("<path d=\"M0 0.6H", NumStr(CW_784), "\" stroke=\"", ToStr(GOLD_796), "\" stroke-width=\"0.8\"/>")).S(string.Concat("<circle cx=\"", NumStr((CW_784 / 2D)), "\" cy=\"", NumStr((CH_785 - 1.6)), "\" r=\"0.55\" fill=\"", (Truthy(on_783) ? "#9dffb8" : "#ffffff"), "\">", ToStr((Truthy(on_783) ? ((V)("")) : Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.25;0.9;0.25")), ((V)(3.4))))), "</circle>")).End()));
topD_801 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((((CW_784 - PW_792) / 2D) - 1.6))))), "\" y=\"", ToStr(Call(f1_21, V.Undef, ((V)((((CD_786 / 2D) + SZ_794) - 2.2))))), "\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((PW_792 + 3.2))))), "\" height=\"4.4\" rx=\"1.4\" fill=\"#0d0b0a\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((((CW_784 - PW_792) / 2D) - 1.6))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((((CD_786 / 2D) + SZ_794) + 2.2))))), "H", ToStr(Call(f1_21, V.Undef, ((V)((((CW_784 + PW_792) / 2D) + 1.6))))), "\" stroke=\"", ToStr(GOLD_796), "\" stroke-width=\"0.5\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(6D)), Fn((V _arrowThis851, int _argc844, V i_850, V _a847, V _a848, V _a849, V[] _rest845) => {
return ((V)(string.Concat("<path d=\"M2 ", ToStr(Call(f1_21, V.Undef, ((V)((4D + (ToNum(i_850) * 5.6)))))), "Q", NumStr((CW_784 / 2D)), " ", ToStr(Call(f1_21, V.Undef, ((V)((2D + (ToNum(i_850) * 5.6)))))), " ", NumStr((CW_784 - 2D)), " ", ToStr(Call(f1_21, V.Undef, ((V)((4D + (ToNum(i_850) * 5.6)))))), "\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.35\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc827[45], ((V)("")))).End()));
SetC(D_797, "fx", Fn((V _arrowThis859, int _argc852, V ctx_858, V _a855, V _a856, V _a857, V[] _rest853) => {
MC[] _mc880 = _mc;
IC[] _ic865 = _ic;
V C_860 = default;
V k_861 = default;
V s_862 = default;
V panel_863 = default;
V scrS_864 = default;
C_860 = Call(cam_16, V.Undef, ctx_858);
k_861 = GetC(C_860, "k", ref _ic865[46]);
s_862 = Call(shadow_26, V.Undef, C_860, ((V)(0D)), ((V)(0D)), ((V)(((CW_784 / 2D) + 6D))), ((V)(((CD_786 / 2D) + 6D))), ((V)(0.8)));
if (Truthy(on_783)) {
s_862 = ((V)(JsStrBuf.Begin().V(s_862).S(string.Concat("<g opacity=\"0.55\">", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.4;0.65;0.4")), ((V)(4D)))), ToStr(Call(WD_32, V.Undef, C_860, ((V)((((-PW_792) / 2D) - 24D))), ((V)(((PB_793 + SH_790) + 30D))), ((V)((SZ_794 - 6D))), ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, ((V)((PW_792 + 48D))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((SH_790 + 40D))))), "\" rx=\"30\" fill=\"url(#q18cy)\"/>"))))), "</g>")).End()));
}
panel_863 = ((V)(string.Concat(string.Concat("<rect width=\"", ToStr(Call(f1_21, V.Undef, ((V)(PW_792)))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)((SH_790 + (2D * BZ_791)))))), "\" rx=\"0.8\" fill=\"#08080b\"/><g transform=\"translate(", NumStr(BZ_791), " ", NumStr(BZ_791), ")\">", ToStr((Truthy(GetC(T_782, "on", ref _ic865[47])) ? Call(tvPic_46, V.Undef, Lit(ref _sh[41], _ln[41], Fn((V _arrowThis873, int _argc866, V q_872, V _a869, V _a870, V _a871, V[] _rest867) => {
return ((V)(JsStrBuf.Begin().S("ol").V(q_872).N(++UID_51).End()));
}, 1, "u", true)), ((V)(SW_789)), ((V)(SH_790)), ((V)("clean")), ((V)(0.4)), T_782, ((V)(""))) : Call(glass_47, V.Undef, ((V)(SW_789)), ((V)(SH_790)), ((V)(0.4))))), "</g>"), (Truthy(on_783) ? "" : string.Concat("<rect x=\"-60\" y=\"", NumStr(BZ_791), "\" width=\"40\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)(SH_790)))), "\" fill=\"url(#p15shn)\" opacity=\"0.12\" transform=\"skewX(-14)\">", ToStr(Call(an_18, V.Undef, ((V)("x")), ((V)(string.Concat("-60;", ToStr(Call(f1_21, V.Undef, ((V)((PW_792 + 80D)))))))), ((V)(10D)))), "</rect>")), string.Concat("<rect x=\"0.25\" y=\"0.25\" width=\"", ToStr(Call(f1_21, V.Undef, ((V)((PW_792 - 0.5))))), "\" height=\"", ToStr(Call(f1_21, V.Undef, ((V)(((SH_790 + (2D * BZ_791)) - 0.5))))), "\" rx=\"0.8\" fill=\"none\" stroke=\"", ToStr(GOLD_796), "\" stroke-width=\"0.5\" stroke-opacity=\"0.85\"/>"))));
scrS_864 = Call(box3_36, V.Undef, C_860, Lit(ref _sh[43], _ln[43], Arr(((V)(0D)), ((V)(PB_793)), ((V)(SZ_794))), ((V)(PW_792)), ((V)((SH_790 + (2D * BZ_791)))), ((V)(1.6)), ((V)(0.3)), ((V)("#141418")), Lit(ref _sh[42], _ln[42], panel_863, ((V)(string.Concat("<path d=\"M0 0.5H", ToStr(Call(f1_21, V.Undef, ((V)(PW_792)))), "\" stroke=\"", ToStr(GOLD_796), "\" stroke-width=\"0.6\"/>"))))));
if (Truthy((on_783 is var _t875 && !Truthy(_t875) ? _t875 : ((SEqN(GetC(T_782, "ch", ref _ic865[48]), 1D) ? V.True : V.False) is var _t874 && Truthy(_t874) ? _t874 : GetC(T_782, "nz", ref _ic865[49]))))) {
V a_876 = default;
V b_877 = default;
V cid_878 = default;
double up_879 = 0;
a_876 = InvokeC(C_860, "p", ref _mc880[46], ((V)((((-CW_784) / 2D) - 4D))), ((V)(TY_788)), ((V)(SZ_794)));
b_877 = InvokeC(C_860, "p", ref _mc880[47], ((V)(((CW_784 / 2D) + 4D))), ((V)(TY_788)), ((V)(SZ_794)));
cid_878 = InvokeC(C_860, "u", ref _mc880[48], ((V)("rc")));
up_879 = 400D;
s_862 = ((V)(JsStrBuf.Begin().V(s_862).S(string.Concat("<defs><clipPath id=\"", ToStr(cid_878), "\"><path d=\"M", ToStr(Call(P2_24, V.Undef, a_876)), "L", ToStr(Call(P2_24, V.Undef, b_877)), "L", ToStr(Call(f1_21, V.Undef, GetI(b_877, 0))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(b_877, 1)) - up_879))))), "L", ToStr(Call(f1_21, V.Undef, GetI(a_876, 0))), " ", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(a_876, 1)) - up_879))))), "Z\"/></clipPath></defs><g clip-path=\"url(#", ToStr(cid_878), ")\"><g>", ToStr(Call(ONCE_41, V.Undef, ((V)(string.Concat("0 ", ToStr(Call(f1_21, V.Undef, ((V)(((SH_790 + 4D) * ToNum(k_861)))))), ";0 0"))), ((V)(2.2)))), ToStr(scrS_864), "</g></g>")).End()));
} else {
s_862 = Add(s_862, scrS_864);
}
s_862 = Add(s_862, Call(box3_36, V.Undef, C_860, Lit(ref _sh[44], _ln[44], Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)((CW_784 - 8D))), ((V)(PH_787)), ((V)((CD_786 - 6D))), ((V)(1D)), GOLD_796, NewObj(0).V)));
s_862 = Add(s_862, Call(box3_36, V.Undef, C_860, Lit(ref _sh[46], _ln[46], Arr(((V)(0D)), ((V)(PH_787)), ((V)(0D))), ((V)(CW_784)), ((V)(CH_785)), ((V)(CD_786)), ((V)(2D)), WAL_795, Lit(ref _sh[45], _ln[45], front_800, topD_801))));
return Lit(ref _sh[47], _ln[47], DEF18_40, s_862, InvokeC(C_860, "bb", ref _mc880[49], ((V)(4D))));
return default;
}, 1, "", true), ref _ic802[50]);
return D_797;
return default;
}, 1, "", true), ref _ic61[51]);
mascot_53 = Fn((V _arrowThis890, int _argc881, V W_887, V Hh_888, V id_889, V _a886, V[] _rest882) => {
MC[] _mc902 = _mc;
double cx_891 = 0;
double by_892 = 0;
double sc_893 = 0;
cx_891 = (ToNum(W_887) / 2D);
by_892 = (ToNum(Hh_888) * 0.86);
sc_893 = (ToNum(Hh_888) / 70D);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><clipPath id=\"", ToStr(id_889), "\"><rect width=\"", ToStr(Call(f1_21, V.Undef, W_887)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_888)), "\"/></clipPath></defs><g clip-path=\"url(#", ToStr(id_889), ")\"><rect width=\"", ToStr(Call(f1_21, V.Undef, W_887)), "\" height=\"", ToStr(Call(f1_21, V.Undef, Hh_888)), "\" fill=\"#0a2a3a\" opacity=\"0.35\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(9D)), Fn((V _arrowThis901, int _argc894, V i_900, V _a897, V _a898, V _a899, V[] _rest895) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_21, V.Undef, ((V)(((ToNum(Hh_888) * ToNum(Add(i_900, ((V)(1D))))) / 10D))))), "H", ToStr(Call(f1_21, V.Undef, W_887)), "\" stroke=\"#8ff6ff\" stroke-opacity=\"0.12\" stroke-width=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc902[50], ((V)("")))).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_21, V.Undef, ((V)(cx_891)))), " ", ToStr(Call(f1_21, V.Undef, ((V)(by_892)))), ") scale(", ToStr(Call(n4_22, V.Undef, ((V)(sc_893)))), ")\"><ellipse rx=\"22\" ry=\"4\" fill=\"none\" stroke=\"#8ff6ff\" stroke-width=\"0.8\" opacity=\"0.7\">", ToStr(Call(an_18, V.Undef, ((V)("rx")), ((V)("18;24;18")), ((V)(2D)))), "</ellipse>")).S(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)("0 0;0 -6;0 0")), ((V)(1.2)), ((V)(0D)), Call(SPL_20, V.Undef, ((V)(2D))))), "<g>", ToStr(Call(at_19, V.Undef, ((V)("rotate")), ((V)("-8;8;-8")), ((V)(2.4)), ((V)(0D)), Call(SPL_20, V.Undef, ((V)(2D))))), "<path d=\"M-16 0Q-18 -34 0 -34Q18 -34 16 0Z\" fill=\"#8ff6ff\" fill-opacity=\"0.45\" stroke=\"#c9fbff\" stroke-width=\"1\"/>")).S(string.Concat("<path d=\"M-10 -30Q-14 -42 -6 -40Q-5 -34 -5 -32Z M10 -30Q14 -42 6 -40Q5 -34 5 -32Z\" fill=\"#8ff6ff\" fill-opacity=\"0.45\" stroke=\"#c9fbff\" stroke-width=\"0.8\"/>", "")).S(string.Concat("<g>", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("1;1;0;1;1")), ((V)(3D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.9;0.93;0.96;1\"")))), "<ellipse cx=\"-6\" cy=\"-18\" rx=\"2\" ry=\"3\" fill=\"#0a3a4a\"/><ellipse cx=\"6\" cy=\"-18\" rx=\"2\" ry=\"3\" fill=\"#0a3a4a\"/></g><path d=\"M-5 -9Q0 -4 5 -9\" stroke=\"#0a3a4a\" stroke-width=\"1.4\" fill=\"none\" stroke-linecap=\"round\"/>")).S(string.Concat("<g transform=\"translate(15 -16)\"><g>", ToStr(Call(at_19, V.Undef, ((V)("rotate")), ((V)("10;-60;10")), ((V)(0.8)))), "<ellipse cy=\"-5\" rx=\"3\" ry=\"6\" fill=\"#8ff6ff\" fill-opacity=\"0.45\" stroke=\"#c9fbff\" stroke-width=\"0.8\"/></g></g></g></g>")).S(string.Concat("<text x=\"0\" y=\"-48\" text-anchor=\"middle\" font-size=\"7\" ", ToStr(FONT_25), " fill=\"#c9fbff\" opacity=\"0.8\">HELLO!", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0;0.9;0.9;0")), ((V)(3D)))), "</text></g>")).S(string.Concat("<rect y=\"-6\" width=\"", ToStr(Call(f1_21, V.Undef, W_887)), "\" height=\"4\" fill=\"#bffaff\" opacity=\"0.25\">", ToStr(Call(an_18, V.Undef, ((V)("y")), ((V)(string.Concat("-6;", ToStr(Call(f1_21, V.Undef, Add(Hh_888, ((V)(4D)))))))), ((V)(3D)))), "</rect></g>")).End()));
return default;
}, 3, "", true);
SetC(N_13, "holo18", Fn((V _arrowThis910, int _argc903, V S_909, V _a906, V _a907, V _a908, V[] _rest904) => {
IC[] _ic921 = _ic;
V T_911 = default;
V on_912 = default;
V mu_913 = default;
double PR_914 = 0;
double PHt_915 = 0;
double SW_916 = 0;
double SH_917 = 0;
double Y0_918 = 0;
double FINR_919 = 0;
V D_920 = default;
T_911 = Call(tvState_45, V.Undef, S_909);
on_912 = GetC(T_911, "on", ref _ic921[52]);
mu_913 = (GtN(GetC(T_911, "ch", ref _ic921[53]), 0D) ? V.True : V.False);
PR_914 = 64D;
PHt_915 = 7D;
SW_916 = 208D;
SH_917 = 117D;
Y0_918 = 30D;
FINR_919 = 82D;
D_920 = Lit(ref _sh[49], _ln[49], ((V)((Max(SW_916, (FINR_919 * 2D)) + 10D))), ((V)(((PR_914 * 2D) + 10D))), ((V)("watch")), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)(170D))), FnTup((V _arrowThis928, int _argc922, V _a924, V _a925, V _a926, V _a927, V[] _rest923) => {
return new Tup(Call(scr_48, V.Undef, ((V)(0D)), ((V)(Y0_918)), ((V)(1D)), ((V)(SW_916)), ((V)(SH_917))));
}, 0, "build", true));
SetC(D_920, "fx", Fn((V _arrowThis936, int _argc929, V ctx_935, V _a932, V _a933, V _a934, V[] _rest930) => {
MC[] _mc973 = _mc;
IC[] _ic949 = _ic;
V C_937 = default;
V k_938 = default;
V L_939 = default;
V s_940 = default;
V e0_941 = default;
V e1_942 = default;
V b0_943 = default;
V b1_944 = default;
V sid_945 = default;
V pic_946 = default;
V o0_947 = default;
V scrG_948 = default;
C_937 = Call(cam_16, V.Undef, ctx_935);
k_938 = GetC(C_937, "k", ref _ic949[54]);
L_939 = Arr();
s_940 = Call(shadow_26, V.Undef, C_937, ((V)(0D)), ((V)(0D)), ((V)((PR_914 + 12D))), ((V)((PR_914 + 8D))), ((V)(0.7)));
Call(rep_23, V.Undef, ((V)(13D)), Fn((V _arrowThis957, int _argc950, V i_956, V _a953, V _a954, V _a955, V[] _rest951) => {
MC[] _mc972 = _mc;
double t_958 = 0;
double x_959 = 0;
double z_960 = 0;
double h_961 = 0;
double yaw_962 = 0;
V tip_963 = default;
t_958 = (PI_15 * (1.04 + ((0.92 * ToNum(i_956)) / 12D)));
x_959 = (FdLibm.Cos(t_958) * FINR_919);
z_960 = (((FdLibm.Sin(t_958) * FINR_919) * 0.62) - 6D);
h_961 = ((70D + (70D * Pow(FdLibm.Sin(((PI_15 * ToNum(Add(i_956, ((V)(0.5))))) / 13D)), 1.3))) + ((ToNum(i_956) % 2D) * 8D));
yaw_962 = (-(t_958 + (PI_15 / 2D)));
tip_963 = ((V)(string.Concat("<rect x=\"0\" y=\"0\" width=\"4\" height=\"1.6\" fill=\"#8ff6ff\">", ToStr((Truthy(on_912) ? Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), ((V)((0.48 * (1D + ((ToNum(i_956) % 3D) * 0.5))))), ((V)(((-ToNum(i_956)) * 0.11)))) : Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.5;0.9;0.5")), ((V)(3D)), ((V)(((-ToNum(i_956)) * 0.2)))))), "</rect>")));
PushC(L_939, ref _mc972[52], Lit(ref _sh[52], _ln[52], Arr(((V)(x_959)), ((V)((h_961 / 2D))), ((V)(z_960))), Call(box3_36, V.Undef, C_937, Lit(ref _sh[51], _ln[51], Arr(((V)(x_959)), ((V)(0D)), ((V)(z_960))), Call(yawA_28, V.Undef, ((V)(yaw_962))), ((V)(5D)), ((V)(h_961)), ((V)(11D)), ((V)(0.8)), ((V)((NumTruthy((ToNum(i_956) % 2D)) ? "#8b5a34" : "#a06a3e"))), Lit(ref _sh[50], _ln[50], tip_963, InvokeC(Call(rep_23, V.Undef, ((V)(4D)), Fn((V _arrowThis971, int _argc964, V j_970, V _a967, V _a968, V _a969, V[] _rest965) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((1D + (ToNum(j_970) * 2.6)))))), " 2V", ToStr(Call(f1_21, V.Undef, ((V)((h_961 - 2D))))), "\" stroke=\"#5a3a1c\" stroke-opacity=\"0.3\" stroke-width=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc972[51], ((V)(""))))))));
return default;
}, 1, "", true));
s_940 = Add(s_940, Call(zsort_31, V.Undef, C_937, L_939));
s_940 = Add(s_940, Call(cyl3_37, V.Undef, C_937, Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(PHt_915)), ((V)(0D))), ((V)(PR_914)), ((V)("#1f2129")), Lit(ref _sh[53], _ln[53], ((V)("gloss")))));
s_940 = ((V)(JsStrBuf.Begin().V(s_940).S(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_937, Arr(((V)(0D)), ((V)((PHt_915 + 0.04))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><circle r=\"", NumStr((PR_914 - 3D)), "\" fill=\"#15161c\"/><circle r=\"", NumStr((PR_914 - 6D)), "\" fill=\"none\" stroke=\"#3fd0ff\" stroke-width=\"1.2\" stroke-dasharray=\"3 5\">", ToStr(Call(an_18, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-32")), ((V)((Truthy(on_912) ? 1.2 : 4D))))), "</circle>")).S(string.Concat("<circle r=\"", NumStr((PR_914 - 12D)), "\" fill=\"none\" stroke=\"#8ff6ff\" stroke-width=\"0.6\" stroke-opacity=\"0.6\"/><circle r=\"20\" fill=\"url(#q18cy)\">", ToStr(Call(an_18, V.Undef, ((V)("r")), ((V)("18;24;18")), ((V)((Truthy(on_912) ? 0.96 : 3D))))), "</circle><circle r=\"9\" fill=\"#0c3a4a\" stroke=\"#8ff6ff\" stroke-width=\"0.8\"/><circle r=\"4\" fill=\"#dffcff\"/></g>")).End()));
e0_941 = InvokeC(C_937, "p", ref _mc973[53], ((V)((-12D))), ((V)(PHt_915)), ((V)(0D)));
e1_942 = InvokeC(C_937, "p", ref _mc973[54], ((V)(12D)), ((V)(PHt_915)), ((V)(0D)));
b0_943 = InvokeC(C_937, "p", ref _mc973[55], ((V)(((-SW_916) / 2D))), ((V)(Y0_918)), ((V)(0D)));
b1_944 = InvokeC(C_937, "p", ref _mc973[56], ((V)((SW_916 / 2D))), ((V)(Y0_918)), ((V)(0D)));
s_940 = ((V)(JsStrBuf.Begin().V(s_940).S(string.Concat("<path d=\"M", ToStr(Call(P2_24, V.Undef, e0_941)), "L", ToStr(Call(P2_24, V.Undef, b0_943)), "L", ToStr(Call(P2_24, V.Undef, b1_944)), "L", ToStr(Call(P2_24, V.Undef, e1_942)), "Z\" fill=\"url(#q18bm)\">", ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.6;1;0.7;0.9;0.6")), ((V)(2.6)))), "</path>")).End()));
sid_945 = InvokeC(C_937, "u", ref _mc973[57], ((V)("hm")));
pic_946 = Call(tvPic_46, V.Undef, Lit(ref _sh[54], _ln[54], Fn((V _arrowThis981, int _argc974, V q_980, V _a977, V _a978, V _a979, V[] _rest975) => {
return ((V)(JsStrBuf.Begin().S("hs").V(q_980).N(++UID_51).End()));
}, 1, "u", true)), ((V)(SW_916)), ((V)(SH_917)), ((V)("holo")), ((V)(1D)), T_911, Call(mascot_53, V.Undef, ((V)(SW_916)), ((V)(SH_917)), sid_945));
o0_947 = InvokeC(C_937, "p", ref _mc973[58], ((V)(((-SW_916) / 2D))), ((V)((Y0_918 + SH_917))), ((V)(0D)));
scrG_948 = ((V)(string.Concat(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_937, Arr(((V)(((-SW_916) / 2D))), ((V)((Y0_918 + SH_917))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(SW_916), "\" height=\"", NumStr(SH_917), "\" rx=\"1.4\" fill=\"#06202c\" opacity=\"0.55\"/>", ToStr(pic_946)), string.Concat("<rect width=\"", NumStr(SW_916), "\" height=\"", NumStr(SH_917), "\" rx=\"1.4\" fill=\"none\" stroke=\"#8ff6ff\" stroke-width=\"1.2\">", ToStr(Call(an_18, V.Undef, ((V)("stroke-opacity")), ((V)("0.5;1;0.5")), ((V)(2.2)))), "</rect><path d=\"M0 8V0H8M", NumStr((SW_916 - 8D)), " 0H", NumStr(SW_916), "V8M0 ", NumStr((SH_917 - 8D)), "V", NumStr(SH_917), "H8M", NumStr((SW_916 - 8D)), " ", NumStr(SH_917), "H", NumStr(SW_916), "V", NumStr((SH_917 - 8D)), "\" stroke=\"#dffcff\" stroke-width=\"1.6\" fill=\"none\"/></g>"))));
s_940 = ((V)(JsStrBuf.Begin().V(s_940).S(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 ", ToStr(Call(f1_21, V.Undef, ((V)(((-2D) * ToNum(k_938)))))), ";0 0"))), ((V)(3.6)), ((V)(0D)), Call(SPL_20, V.Undef, ((V)(2D))))), ToStr(scrG_948), "</g>")).End()));
Call(ext_30, V.Undef, C_937, Arr(Arr(((V)(((-SW_916) / 2D))), ((V)(((Y0_918 + SH_917) + 3D))), ((V)(0D))), Arr(((V)((SW_916 / 2D))), ((V)(((Y0_918 + SH_917) + 3D))), ((V)(0D)))));
s_940 = Add(s_940, InvokeC(Call(rep_23, V.Undef, ((V)(10D)), Fn((V _arrowThis989, int _argc982, V i_988, V _a985, V _a986, V _a987, V[] _rest983) => {
MC[] _mc993 = _mc;
double x_990 = 0;
V p_991 = default;
double d_992 = 0;
x_990 = (((-SW_916) / 2D) + ((SW_916 * ToNum(Add(i_988, ((V)(0.5))))) / 10D));
p_991 = InvokeC(C_937, "p", ref _mc993[59], ((V)(x_990)), ((V)(((Y0_918 + SH_917) + 1D))), ((V)(0D)));
d_992 = (2.8 + (((ToNum(i_988) * 7D) % 5D) * 0.5));
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_21, V.Undef, ((V)((0.8 * ToNum(k_938)))))), "\" fill=\"#dffcff\" opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;0.95;0\" dur=\"", ToStr(Call(n4_22, V.Undef, ((V)(d_992)))), "s\" begin=\"", ToStr(Call(n4_22, V.Undef, ((V)(((-ToNum(i_988)) * 0.41))))), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"", ToStr(Call(n4_22, V.Undef, ((V)(d_992)))), "s\" begin=\"", ToStr(Call(n4_22, V.Undef, ((V)(((-ToNum(i_988)) * 0.41))))), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_24, V.Undef, p_991)), "l", ToStr(Call(f1_21, V.Undef, ((V)(((((ToNum(i_988) % 3D) - 1D) * 2D) * ToNum(k_938)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)(((-16D) * ToNum(k_938)))))), "\"/></circle>")));
return default;
}, 1, "", true)), "join", ref _mc973[60], ((V)(""))));
if (Truthy(mu_913)) {
s_940 = Add(s_940, InvokeC(Call(rep_23, V.Undef, ((V)(4D)), Fn((V _arrowThis1001, int _argc994, V i_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
return Call(note_42, V.Undef, C_937, ((V)(((((-SW_916) / 2D) + 20D) + (ToNum(i_1000) * 54D)))), ((V)(((Y0_918 + SH_917) + 6D))), ((V)(0D)), i_1000, ((V)("#3fd0ff")));
}, 1, "", true)), "join", ref _mc973[61], ((V)(""))));
}
_ = o0_947;
return Lit(ref _sh[55], _ln[55], DEF18_40, s_940, InvokeC(C_937, "bb", ref _mc973[62], ((V)(4D))));
return default;
}, 1, "", true), ref _ic921[55]);
return D_920;
return default;
}, 1, "", true), ref _ic61[56]);
notes_54 = Fn((V _arrowThis1012, int _argc1002, V C_1008, V on_1009, V P_1010, V col_1011, V[] _rest1003) => {
MC[] _mc1022 = _mc;
return (Truthy(on_1009) ? InvokeC(InvokeC(P_1010, "map", ref _mc1022[63], Fn((V _arrowThis1021, int _argc1013, V q_1019, V i_1020, V _a1017, V _a1018, V[] _rest1014) => {
return Call(note_42, V.Undef, C_1008, GetI(q_1019, 0), GetI(q_1019, 1), GetI(q_1019, 2), i_1020, col_1011);
}, 2, "", true)), "join", ref _mc1022[64], ((V)(""))) : ((V)("")));
}, 4, "", true);
waves_55 = Fn((V _arrowThis1033, int _argc1023, V C_1029, V on_1030, V P_1031, V col_1032, V[] _rest1024) => {
MC[] _mc1064 = _mc;
return (Truthy(on_1030) ? InvokeC(InvokeC(P_1031, "map", ref _mc1064[67], Fn((V _arrowThis1050, int _argc1034, V _a1036, V j_1040, V _a1038, V _a1039, V[] _rest1035) => {
MC[] _mc1053 = _mc;
IC[] _ic1054 = _ic;
V q_1051 = default;
V k_1052 = default;
V x_1043 = default;
V y_1045 = default;
V z_1047 = default;
V r0_1049 = default;
{ V _t1041 = ListOf(_a1036);
{ V _t1042 = GetIdx(_t1041, 0D);
x_1043 = _t1042; }
{ V _t1044 = GetIdx(_t1041, 1D);
y_1045 = _t1044; }
{ V _t1046 = GetIdx(_t1041, 2D);
z_1047 = _t1046; }
{ V _t1048 = GetIdx(_t1041, 3D);
r0_1049 = _t1048; }
}
q_1051 = InvokeC(C_1029, "p", ref _mc1053[65], x_1043, y_1045, z_1047);
k_1052 = GetC(C_1029, "k", ref _ic1054[57]);
Call(ext_30, V.Undef, C_1029, Arr(Arr(((V)(((ToNum(x_1043) - ToNum(r0_1049)) - 14D))), y_1045, z_1047), Arr(Add(Add(x_1043, r0_1049), ((V)(14D))), y_1045, z_1047)));
return InvokeC(Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis1062, int _argc1055, V i_1061, V _a1058, V _a1059, V _a1060, V[] _rest1056) => {
V b_1063 = default;
b_1063 = Call(n4_22, V.Undef, ((V)((((-ToNum(i_1061)) * 0.5) - (ToNum(j_1040) * 0.17)))));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, GetI(q_1051, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, GetI(q_1051, 1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(r0_1049) * ToNum(k_1052)))))), "\" fill=\"none\" stroke=\"", ToStr(col_1032), "\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((1.1 * ToNum(k_1052)))))), "\" opacity=\"0\">", ToStr(Call(an_18, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_21, V.Undef, ((V)((ToNum(r0_1049) * ToNum(k_1052)))))).S(";").V(Call(f1_21, V.Undef, ((V)((ToNum(Add(r0_1049, ((V)(13D)))) * ToNum(k_1052)))))).End())), ((V)(1.5)), b_1063)), ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.85;0")), ((V)(1.5)), b_1063)), ToStr(Call(an_18, V.Undef, ((V)("stroke-width")), ((V)(JsStrBuf.Begin().V(Call(f1_21, V.Undef, ((V)((1.3 * ToNum(k_1052)))))).S(";").V(Call(f1_21, V.Undef, ((V)((0.3 * ToNum(k_1052)))))).End())), ((V)(1.5)), b_1063)), "</circle>")));
return default;
}, 1, "", true)), "join", ref _mc1053[66], ((V)("")));
return default;
}, 2, "", true)), "join", ref _mc1064[68], ((V)(""))) : ((V)("")));
}, 4, "", true);
SetC(N_13, "spkJunk18", Fn((V _arrowThis1072, int _argc1065, V S_1071, V _a1068, V _a1069, V _a1070, V[] _rest1066) => {
IC[] _ic1106 = _ic;
V on_1073 = default;
V D_1074 = default;
on_1073 = Call(isPlay_27, V.Undef, S_1071);
D_1074 = Lit(ref _sh[56], _ln[56], ((V)(52D)), ((V)(20D)), ((V)(1.3)), Fn((V _arrowThis1081, int _argc1075, V _a1077, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
return Arr();
}, 0, "build", true));
SetC(D_1074, "fx", Fn((V _arrowThis1089, int _argc1082, V ctx_1088, V _a1085, V _a1086, V _a1087, V[] _rest1083) => {
MC[] _mc1105 = _mc;
V C_1090 = default;
V L_1091 = default;
V brick_1092 = default;
V wood_1093 = default;
V plas_1094 = default;
V s_1095 = default;
C_1090 = Call(cam_16, V.Undef, ctx_1088);
L_1091 = Arr();
brick_1092 = Fn((V _arrowThis1104, int _argc1096, V x_1102, V yaw_1103, V _a1100, V _a1101, V[] _rest1097) => {
return Call(box3_36, V.Undef, C_1090, Lit(ref _sh[58], _ln[58], Arr(x_1102, ((V)(0D)), ((V)(0D))), Call(yawA_28, V.Undef, yaw_1103), ((V)(18D)), ((V)(6D)), ((V)(10D)), ((V)(0.4)), ((V)("#b5523b")), Lit(ref _sh[57], _ln[57], ((V)(string.Concat("<path d=\"M0 3H18M9 0V3M4.5 3V6M13.5 3V6\" stroke=\"#7a2e1e\" stroke-width=\"0.4\"/>", ""))), ((V)(string.Concat("<rect x=\"3\" y=\"3\" width=\"3.4\" height=\"4\" rx=\"0.6\" fill=\"#7a2e1e\"/><rect x=\"7.3\" y=\"3\" width=\"3.4\" height=\"4\" rx=\"0.6\" fill=\"#7a2e1e\"/><rect x=\"11.6\" y=\"3\" width=\"3.4\" height=\"4\" rx=\"0.6\" fill=\"#7a2e1e\"/>", ""))))));
}, 2, "", true);
wood_1093 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"1.2\" y=\"1.2\" width=\"13.6\" height=\"20.6\" rx=\"1\" fill=\"url(#q18gr)\"/>", "")).V(Call(cone_34, V.Undef, ((V)(8D)), ((V)(7D)), ((V)(3D)), on_1073, ((V)(0.1)))).V(Call(cone_34, V.Undef, ((V)(8D)), ((V)(15.4)), ((V)(4.6)), on_1073, ((V)(0D)))).S(string.Concat("<circle cx=\"13\" cy=\"20.4\" r=\"0.5\" fill=\"", (Truthy(on_1073) ? "#5dff7a" : "#553311"), "\"/>")).End()));
plas_1094 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"1\" y=\"1\" width=\"12\" height=\"16\" rx=\"1.4\" fill=\"#26272b\"/>", "")).V(Call(cone_34, V.Undef, ((V)(7D)), ((V)(5.4)), ((V)(2.6)), on_1073, ((V)(0.2)))).V(Call(cone_34, V.Undef, ((V)(7D)), ((V)(12D)), ((V)(3.6)), on_1073, ((V)(0.15)))).S(string.Concat("<path d=\"M12.6 1.4L10 4.4L11.6 5.4L9.4 8\" stroke=\"#e9e9ee\" stroke-width=\"0.35\" fill=\"none\"/><g transform=\"rotate(35 3 14)\"><rect x=\"-1\" y=\"12.8\" width=\"9\" height=\"2.6\" fill=\"#b9bcc1\" opacity=\"0.95\"/></g><g transform=\"rotate(-35 3 14)\"><rect x=\"-1\" y=\"12.8\" width=\"9\" height=\"2.6\" fill=\"#b9bcc1\" opacity=\"0.95\"/></g>", "")).End()));
PushC(L_1091, ref _mc1105[69], Lit(ref _sh[61], _ln[61], Arr(((V)((-15D))), ((V)(6D)), ((V)(0D))), Add(Add(Call(shadow_26, V.Undef, C_1090, ((V)((-15D))), ((V)(0D)), ((V)(11D)), ((V)(8D)), ((V)(0.8))), Call(brick_1092, V.Undef, ((V)((-15D))), ((V)(0.1)))), Call(box3_36, V.Undef, C_1090, Lit(ref _sh[60], _ln[60], Arr(((V)((-15D))), ((V)(6D)), ((V)(0D))), Call(yawA_28, V.Undef, ((V)(0.24))), ((V)(16D)), ((V)(23D)), ((V)(13D)), ((V)(1D)), ((V)("#b07a45")), Lit(ref _sh[59], _ln[59], wood_1093, ((V)(string.Concat("<path d=\"M2 6H14\" stroke=\"#7a4e25\" stroke-width=\"0.3\"/>", "")))))))));
PushC(L_1091, ref _mc1105[70], Lit(ref _sh[64], _ln[64], Arr(((V)(15D)), ((V)(6D)), ((V)(1D))), ((V)(JsStrBuf.Begin().V(Add(Call(shadow_26, V.Undef, C_1090, ((V)(15D)), ((V)(1D)), ((V)(10D)), ((V)(8D)), ((V)(0.8))), Call(brick_1092, V.Undef, ((V)(15D)), ((V)((-0.12)))))).S(string.Concat("<g>", ToStr((Truthy(on_1073) ? ((V)("")) : Call(at_19, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0.3 0;-0.3 0;0 0;0 0")), ((V)(3.2)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;0.64;0.68;0.72;1\""))))), ToStr(Call(box3_36, V.Undef, C_1090, Lit(ref _sh[63], _ln[63], Arr(((V)(15D)), ((V)(6D)), ((V)(1D))), Call(yawA_28, V.Undef, ((V)((-0.26)))), ((V)(14D)), ((V)(18D)), ((V)(12D)), ((V)(1.4)), ((V)("#2f3035")), Lit(ref _sh[62], _ln[62], plas_1094)))), "</g>")).End()))));
s_1095 = Add(Add(Add(Call(curve_35, V.Undef, C_1090, Arr(Arr(((V)((-9D))), ((V)(12D)), ((V)((-6D)))), Arr(((V)((-4D))), ((V)(0.3)), ((V)((-12D)))), Arr(((V)(6D)), ((V)(0.3)), ((V)((-12D)))), Arr(((V)(10D)), ((V)(10D)), ((V)((-5D))))), ((V)("#d9c2a0")), ((V)(0.9))), Call(zsort_31, V.Undef, C_1090, L_1091)), Call(waves_55, V.Undef, C_1090, on_1073, Arr(Arr(((V)((-15D))), ((V)(13.6)), ((V)(7D)), ((V)(4.6))), Arr(((V)(15D)), ((V)(12D)), ((V)(8D)), ((V)(3.6)))), ((V)("#ffffff")))), Call(notes_54, V.Undef, C_1090, on_1073, Arr(Arr(((V)((-15D))), ((V)(34D)), ((V)(4D))), Arr(((V)(14D)), ((V)(30D)), ((V)(4D))), Arr(((V)(0D)), ((V)(36D)), ((V)(6D)))), ((V)("#8a4a1a"))));
Call(ext_30, V.Undef, C_1090, Arr(Arr(((V)(0D)), ((V)(44D)), ((V)(0D)))));
return Lit(ref _sh[65], _ln[65], DEF18_40, s_1095, InvokeC(C_1090, "bb", ref _mc1105[71], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1106[58]);
return D_1074;
return default;
}, 1, "", true), ref _ic61[59]);
SetC(N_13, "spkShelf18", Fn((V _arrowThis1114, int _argc1107, V S_1113, V _a1110, V _a1111, V _a1112, V[] _rest1108) => {
IC[] _ic1157 = _ic;
V on_1115 = default;
V D_1116 = default;
on_1115 = Call(isPlay_27, V.Undef, S_1113);
D_1116 = Lit(ref _sh[66], _ln[66], ((V)(64D)), ((V)(22D)), Fn((V _arrowThis1123, int _argc1117, V _a1119, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
return Arr();
}, 0, "build", true));
SetC(D_1116, "fx", Fn((V _arrowThis1131, int _argc1124, V ctx_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
MC[] _mc1156 = _mc;
V C_1132 = default;
V L_1133 = default;
V s_1134 = default;
C_1132 = Call(cam_16, V.Undef, ctx_1130);
L_1133 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1156[74], Fn((V _arrowThis1142, int _argc1135, V sg_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
MC[] _mc1155 = _mc;
double x_1143 = 0;
double yaw_1144 = 0;
double SY_1145 = 0;
V f_1146 = default;
x_1143 = (ToNum(sg_1141) * 22D);
yaw_1144 = ((-ToNum(sg_1141)) * 0.2);
SY_1145 = 30D;
f_1146 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"0.8\" y=\"0.8\" width=\"13.4\" height=\"21.4\" rx=\"1.2\" fill=\"#d6ad78\"/>", "")).V(InvokeC(Call(rep_23, V.Undef, ((V)(4D)), Fn((V _arrowThis1154, int _argc1147, V i_1153, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
return ((V)(string.Concat("<path d=\"M1 ", ToStr(Call(f1_21, V.Undef, ((V)((3D + (ToNum(i_1153) * 5D)))))), "Q7 ", ToStr(Call(f1_21, V.Undef, ((V)((2D + (ToNum(i_1153) * 5D)))))), " 14 ", ToStr(Call(f1_21, V.Undef, ((V)((3.4 + (ToNum(i_1153) * 5D)))))), "\" stroke=\"#b5864e\" stroke-opacity=\"0.45\" stroke-width=\"0.3\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc1155[72], ((V)("")))).V(Call(cone_34, V.Undef, ((V)(7.5)), ((V)(5.4)), ((V)(2.4)), on_1115, ((V)((GtN(sg_1141, 0D) ? 0.2 : 0D))))).V(Call(cone_34, V.Undef, ((V)(7.5)), ((V)(14.4)), ((V)(5D)), on_1115, ((V)((GtN(sg_1141, 0D) ? 0.1 : 0D))))).V((LtN(sg_1141, 0D) ? Call(led_50, V.Undef, ((V)(12.6)), ((V)(20.6)), (true ? V.True : V.False), ((V)((Truthy(on_1115) ? "#5ab8ff" : "#ffffff")))) : ((V)("")))).End()));
PushC(L_1133, ref _mc1155[73], Lit(ref _sh[71], _ln[71], Arr(((V)(x_1143)), ((V)(15D)), ((V)(0D))), Add(Add(Add(Add(Call(shadow_26, V.Undef, C_1132, ((V)(x_1143)), ((V)(0D)), ((V)(9D)), ((V)(8D)), ((V)(0.8))), Call(box3_36, V.Undef, C_1132, Lit(ref _sh[67], _ln[67], Arr(((V)(x_1143)), ((V)(0D)), ((V)(0D))), Call(yawA_28, V.Undef, ((V)(yaw_1144))), ((V)(14D)), ((V)(1.6)), ((V)(14D)), ((V)(1D)), ((V)("#2a2b30"))))), Call(cyl3_37, V.Undef, C_1132, Arr(((V)(x_1143)), ((V)(1.6)), ((V)(0D))), Arr(((V)(x_1143)), ((V)((SY_1145 - 1.4))), ((V)(0D))), ((V)(1.5)), ((V)("#2a2b30")))), Call(box3_36, V.Undef, C_1132, Lit(ref _sh[68], _ln[68], Arr(((V)(x_1143)), ((V)((SY_1145 - 1.4))), ((V)(0D))), Call(yawA_28, V.Undef, ((V)(yaw_1144))), ((V)(12D)), ((V)(1.4)), ((V)(12D)), ((V)(0.8)), ((V)("#2a2b30"))))), Call(box3_36, V.Undef, C_1132, Lit(ref _sh[70], _ln[70], Arr(((V)(x_1143)), ((V)(SY_1145)), ((V)(0D))), Call(yawA_28, V.Undef, ((V)(yaw_1144))), ((V)(15D)), ((V)(23D)), ((V)(15D)), ((V)(1.6)), ((V)("#f4f1ea")), Lit(ref _sh[69], _ln[69], f_1146, ((V)(string.Concat("<circle cx=\"7.5\" cy=\"10\" r=\"0.6\" fill=\"#c9c2b0\"/>", "")))))))));
return default;
}, 1, "", true));
s_1134 = Add(Add(Add(Call(zsort_31, V.Undef, C_1132, L_1133), Call(curve_35, V.Undef, C_1132, Arr(Arr(((V)((-20D))), ((V)(2D)), ((V)((-6D)))), Arr(((V)((-8D))), ((V)(0.3)), ((V)((-10D)))), Arr(((V)(8D)), ((V)(0.3)), ((V)((-10D)))), Arr(((V)(20D)), ((V)(2D)), ((V)((-6D))))), ((V)("#3a3b40")), ((V)(0.7)))), Call(waves_55, V.Undef, C_1132, on_1115, Arr(Arr(((V)((-22D))), ((V)(38.6)), ((V)(8D)), ((V)(5D))), Arr(((V)(22D)), ((V)(38.6)), ((V)(8D)), ((V)(5D)))), ((V)("#7ab8ff")))), Call(notes_54, V.Undef, C_1132, on_1115, Arr(Arr(((V)((-22D))), ((V)(60D)), ((V)(4D))), Arr(((V)(22D)), ((V)(58D)), ((V)(4D))), Arr(((V)(0D)), ((V)(62D)), ((V)(4D)))), ((V)("#3f7fc8"))));
Call(ext_30, V.Undef, C_1132, Arr(Arr(((V)(0D)), ((V)(66D)), ((V)(0D)))));
return Lit(ref _sh[72], _ln[72], DEF18_40, s_1134, InvokeC(C_1132, "bb", ref _mc1156[75], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1157[60]);
return D_1116;
return default;
}, 1, "", true), ref _ic61[61]);
SetC(N_13, "spkTower18", Fn((V _arrowThis1165, int _argc1158, V S_1164, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
IC[] _ic1233 = _ic;
V on_1166 = default;
V WAL_1167 = default;
V D_1168 = default;
on_1166 = Call(isPlay_27, V.Undef, S_1164);
WAL_1167 = ((V)("#8b5a34"));
D_1168 = Lit(ref _sh[73], _ln[73], ((V)(68D)), ((V)(26D)), Fn((V _arrowThis1175, int _argc1169, V _a1171, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
return Arr();
}, 0, "build", true));
SetC(D_1168, "fx", Fn((V _arrowThis1183, int _argc1176, V ctx_1182, V _a1179, V _a1180, V _a1181, V[] _rest1177) => {
MC[] _mc1232 = _mc;
V C_1184 = default;
V L_1185 = default;
V s_1186 = default;
C_1184 = Call(cam_16, V.Undef, ctx_1182);
L_1185 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1232[81], Fn((V _arrowThis1194, int _argc1187, V sg_1193, V _a1190, V _a1191, V _a1192, V[] _rest1188) => {
MC[] _mc1211 = _mc;
double x_1195 = 0;
double yaw_1196 = 0;
double LY_1197 = 0;
double TH_1198 = 0;
double ph_1199 = 0;
V f_1200 = default;
V g_1201 = default;
x_1195 = (ToNum(sg_1193) * 24D);
yaw_1196 = ((-ToNum(sg_1193)) * 0.18);
LY_1197 = 7D;
TH_1198 = 92D;
ph_1199 = (GtN(sg_1193, 0D) ? 0.12 : 0D);
f_1200 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"1.4\" y=\"1.4\" width=\"17.2\" height=\"", NumStr((TH_1198 - 2.8)), "\" rx=\"1.6\" fill=\"", ToStr(Call(shade_11, V.Undef, WAL_1167, ((V)(0.82)))), "\"/><rect x=\"2.6\" y=\"2.6\" width=\"14.8\" height=\"30\" rx=\"1.4\" fill=\"url(#q18cl)\"/><rect x=\"2.6\" y=\"2.6\" width=\"14.8\" height=\"30\" rx=\"1.4\" fill=\"none\" stroke=\"#5a3a1c\" stroke-width=\"0.4\"/>")).S(string.Concat("<circle cx=\"10\" cy=\"39\" r=\"2.6\" fill=\"none\" stroke=\"#d9b25a\" stroke-width=\"0.6\"/>", "")).V(Call(cone_34, V.Undef, ((V)(10D)), ((V)(39D)), ((V)(2.2)), on_1166, ((V)(ph_1199)))).V(InvokeC(InvokeC(Arr(((V)(51D)), ((V)(64D)), ((V)(77D))), "map", ref _mc1211[76], Fn((V _arrowThis1210, int _argc1202, V y_1208, V j_1209, V _a1206, V _a1207, V[] _rest1203) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"10\" cy=\"", ToStr(y_1208), "\" r=\"5.6\" fill=\"none\" stroke=\"#d9b25a\" stroke-width=\"0.7\"/>")).V(Call(cone_34, V.Undef, ((V)(10D)), y_1208, ((V)(5D)), on_1166, ((V)((ph_1199 + (0.05 * ToNum(Add(j_1209, ((V)(1D)))))))))).End()));
}, 2, "", true)), "join", ref _mc1211[77], ((V)("")))).S(string.Concat("<text x=\"10\" y=\"", NumStr((TH_1198 - 2.6)), "\" text-anchor=\"middle\" font-size=\"1.5\" ", ToStr(FONT_25), " fill=\"#d9b25a\">SQUISH</text>")).End()));
g_1201 = Call(shadow_26, V.Undef, C_1184, ((V)(x_1195)), ((V)(0D)), ((V)(12D)), ((V)(10D)), ((V)(0.8)));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1211[78], Fn((V _arrowThis1223, int _argc1212, V _a1214, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
V a_1220 = default;
V b_1222 = default;
{ V _t1218 = ListOf(_a1214);
{ V _t1219 = GetIdx(_t1218, 0D);
a_1220 = _t1219; }
{ V _t1221 = GetIdx(_t1218, 1D);
b_1222 = _t1221; }
}
g_1201 = Add(g_1201, Call(cyl3_37, V.Undef, C_1184, Arr(((V)((x_1195 + (ToNum(a_1220) * 7.4)))), ((V)(0D)), ((V)((ToNum(b_1222) * 6.4)))), Arr(((V)((x_1195 + (ToNum(a_1220) * 6D)))), ((V)(LY_1197)), ((V)((ToNum(b_1222) * 5.4)))), ((V)(0.8)), WAL_1167, Lit(ref _sh[74], _ln[74], ((V)(1.4)))));
return default;
}, 1, "", true));
g_1201 = Add(g_1201, Call(box3_36, V.Undef, C_1184, Lit(ref _sh[76], _ln[76], Arr(((V)(x_1195)), ((V)(LY_1197)), ((V)(0D))), Call(yawA_28, V.Undef, ((V)(yaw_1196))), ((V)(20D)), ((V)(TH_1198)), ((V)(20D)), ((V)(2.2)), WAL_1167, Lit(ref _sh[75], _ln[75], f_1200, ((V)(string.Concat("<path d=\"M2 4H18M2 16H18\" stroke=\"#5a3a1c\" stroke-opacity=\"0.3\" stroke-width=\"0.3\"/>", ""))), InvokeC(Call(rep_23, V.Undef, ((V)(5D)), Fn((V _arrowThis1231, int _argc1224, V i_1230, V _a1227, V _a1228, V _a1229, V[] _rest1225) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_21, V.Undef, ((V)((8D + (ToNum(i_1230) * 12D)))))), "Q10 ", ToStr(Call(f1_21, V.Undef, ((V)((6D + (ToNum(i_1230) * 12D)))))), " 20 ", ToStr(Call(f1_21, V.Undef, ((V)((9D + (ToNum(i_1230) * 12D)))))), "\" stroke=\"#5a3a1c\" stroke-opacity=\"0.3\" stroke-width=\"0.35\" fill=\"none\"/>")));
}, 1, "", true)), "join", ref _mc1211[79], ((V)("")))))));
PushC(L_1185, ref _mc1211[80], Lit(ref _sh[77], _ln[77], Arr(((V)(x_1195)), ((V)(30D)), ((V)(0D))), g_1201));
return default;
}, 1, "", true));
s_1186 = Add(Add(Call(zsort_31, V.Undef, C_1184, L_1185), Call(waves_55, V.Undef, C_1184, on_1166, Arr(Arr(((V)((-24D))), ((V)(35D)), ((V)(11D)), ((V)(5D))), Arr(((V)(24D)), ((V)(35D)), ((V)(11D)), ((V)(5D))), Arr(((V)((-24D))), ((V)(61D)), ((V)(11D)), ((V)(5D))), Arr(((V)(24D)), ((V)(61D)), ((V)(11D)), ((V)(5D)))), ((V)("#ffd28a")))), Call(notes_54, V.Undef, C_1184, on_1166, Arr(Arr(((V)((-24D))), ((V)(108D)), ((V)(4D))), Arr(((V)(24D)), ((V)(106D)), ((V)(4D))), Arr(((V)(0D)), ((V)(110D)), ((V)(4D)))), ((V)("#8b4a1a"))));
Call(ext_30, V.Undef, C_1184, Arr(Arr(((V)(0D)), ((V)(114D)), ((V)(0D)))));
return Lit(ref _sh[78], _ln[78], DEF18_40, s_1186, InvokeC(C_1184, "bb", ref _mc1232[82], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1233[62]);
return D_1168;
return default;
}, 1, "", true), ref _ic61[63]);
SetC(N_13, "spkPiano18", Fn((V _arrowThis1241, int _argc1234, V S_1240, V _a1237, V _a1238, V _a1239, V[] _rest1235) => {
IC[] _ic1293 = _ic;
V on_1242 = default;
V GOLD_1243 = default;
V BK_1244 = default;
V D_1245 = default;
V drv_1246 = default;
on_1242 = Call(isPlay_27, V.Undef, S_1240);
GOLD_1243 = ((V)("#d4af5a"));
BK_1244 = ((V)("#16161a"));
D_1245 = Lit(ref _sh[79], _ln[79], ((V)(104D)), ((V)(30D)), Fn((V _arrowThis1253, int _argc1247, V _a1249, V _a1250, V _a1251, V _a1252, V[] _rest1248) => {
return Arr();
}, 0, "build", true));
drv_1246 = Fn((V _arrowThis1264, int _argc1254, V cx_1260, V cy_1261, V r_1262, V ph_1263, V[] _rest1255) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"", ToStr(cx_1260), "\" cy=\"", ToStr(cy_1261), "\" r=\"", ToStr(Call(f1_21, V.Undef, Add(r_1262, ((V)(1.1))))), "\" fill=\"", ToStr(GOLD_1243), "\"/><circle cx=\"", ToStr(cx_1260), "\" cy=\"", ToStr(cy_1261), "\" r=\"", ToStr(Call(f1_21, V.Undef, Add(r_1262, ((V)(0.4))))), "\" fill=\"#0a0a0c\"/>")).V(Call(cone_34, V.Undef, cx_1260, cy_1261, r_1262, on_1242, ph_1263)).End()));
}, 4, "", true);
SetC(D_1245, "fx", Fn((V _arrowThis1272, int _argc1265, V ctx_1271, V _a1268, V _a1269, V _a1270, V[] _rest1266) => {
MC[] _mc1292 = _mc;
V C_1273 = default;
V L_1274 = default;
V sf_1275 = default;
V s_1276 = default;
C_1273 = Call(cam_16, V.Undef, ctx_1271);
L_1274 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1292[84], Fn((V _arrowThis1284, int _argc1277, V sg_1283, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
MC[] _mc1291 = _mc;
double x_1285 = 0;
double yaw_1286 = 0;
double TH_1287 = 0;
double ph_1288 = 0;
V f_1289 = default;
V g_1290 = default;
x_1285 = (ToNum(sg_1283) * 40D);
yaw_1286 = ((-ToNum(sg_1283)) * 0.16);
TH_1287 = 116D;
ph_1288 = (GtN(sg_1283, 0D) ? 0.1 : 0D);
f_1289 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"0.8\" y=\"0.8\" width=\"20.4\" height=\"", NumStr((TH_1287 - 1.6)), "\" rx=\"1.4\" fill=\"#0f0f12\"/>")).V(Call(drv_1246, V.Undef, ((V)(11D)), ((V)(10D)), ((V)(2.6)), ((V)(ph_1288)))).V(Call(drv_1246, V.Undef, ((V)(11D)), ((V)(21D)), ((V)(2.6)), ((V)(ph_1288)))).V(Call(drv_1246, V.Undef, ((V)(11D)), ((V)(38D)), ((V)(6.4)), ((V)(ph_1288)))).V(Call(drv_1246, V.Undef, ((V)(11D)), ((V)(57D)), ((V)(6.4)), ((V)((ph_1288 + 0.05))))).V(Call(drv_1246, V.Undef, ((V)(11D)), ((V)(76D)), ((V)(6.4)), ((V)((ph_1288 + 0.1))))).V(Call(drv_1246, V.Undef, ((V)(11D)), ((V)(95D)), ((V)(6.4)), ((V)((ph_1288 + 0.15))))).S(string.Concat("<path d=\"M3 0.8L9 0.8L3 ", NumStr((TH_1287 * 0.5)), "Z\" fill=\"#ffffff\" opacity=\"0.06\"/><rect x=\"5\" y=\"", NumStr((TH_1287 - 6D)), "\" width=\"12\" height=\"2.6\" rx=\"0.6\" fill=\"", ToStr(GOLD_1243), "\"/><text x=\"11\" y=\"", NumStr((TH_1287 - 4.1)), "\" text-anchor=\"middle\" font-size=\"1.6\" ", ToStr(FONT_25), " fill=\"#16161a\">SQUISH</text>")).End()));
g_1290 = Add(Call(shadow_26, V.Undef, C_1273, ((V)(x_1285)), ((V)(0D)), ((V)(14D)), ((V)(12D)), ((V)(0.85))), Call(box3_36, V.Undef, C_1273, Lit(ref _sh[80], _ln[80], Arr(((V)(x_1285)), ((V)(0D)), ((V)(0D))), Call(yawA_28, V.Undef, ((V)(yaw_1286))), ((V)(24D)), ((V)(3D)), ((V)(24D)), ((V)(1.2)), GOLD_1243)));
g_1290 = Add(g_1290, Call(box3_36, V.Undef, C_1273, Lit(ref _sh[82], _ln[82], Arr(((V)(x_1285)), ((V)(3D)), ((V)(0D))), Call(yawA_28, V.Undef, ((V)(yaw_1286))), ((V)(22D)), ((V)(TH_1287)), ((V)(22D)), ((V)(2.6)), BK_1244, Lit(ref _sh[81], _ln[81], f_1289, ((V)(string.Concat("<path d=\"M1 1H21\" stroke=\"", ToStr(GOLD_1243), "\" stroke-width=\"0.6\"/>"))), ((V)(string.Concat("<path d=\"M3 2L8 2L3 ", NumStr((TH_1287 * 0.6)), "Z\" fill=\"#ffffff\" opacity=\"0.07\"/>"))), ((V)(string.Concat("<path d=\"M3 2L8 2L3 ", NumStr((TH_1287 * 0.6)), "Z\" fill=\"#ffffff\" opacity=\"0.07\"/>")))))));
PushC(L_1274, ref _mc1291[83], Lit(ref _sh[83], _ln[83], Arr(((V)(x_1285)), ((V)(56D)), ((V)(0D))), g_1290));
return default;
}, 1, "", true));
sf_1275 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"1\" y=\"1\" width=\"28\" height=\"28\" rx=\"2\" fill=\"#0f0f12\"/>", "")).V(Call(drv_1246, V.Undef, ((V)(15D)), ((V)(15D)), ((V)(10D)), ((V)(0.2)))).S(string.Concat("<text x=\"15\" y=\"28\" text-anchor=\"middle\" font-size=\"1.4\" ", ToStr(FONT_25), " fill=\"", ToStr(GOLD_1243), "\">SUB</text>")).End()));
PushC(L_1274, ref _mc1292[85], Lit(ref _sh[86], _ln[86], Arr(((V)(0D)), ((V)(14D)), ((V)((-4D)))), ((V)(JsStrBuf.Begin().V(Call(shadow_26, V.Undef, C_1273, ((V)(0D)), ((V)((-4D))), ((V)(18D)), ((V)(16D)), ((V)(0.85)))).S(string.Concat("<g>", ToStr(Call(box3_36, V.Undef, C_1273, Lit(ref _sh[85], _ln[85], Arr(((V)(0D)), ((V)(0D)), ((V)((-4D)))), ((V)(30D)), ((V)(30D)), ((V)(30D)), ((V)(2.4)), BK_1244, Lit(ref _sh[84], _ln[84], sf_1275, ((V)(string.Concat("<path d=\"M2 2H28\" stroke=\"", ToStr(GOLD_1243), "\" stroke-width=\"0.5\"/>"))))))), "</g>")).End()))));
s_1276 = Add(Add(Call(zsort_31, V.Undef, C_1273, L_1274), Call(waves_55, V.Undef, C_1273, on_1242, Arr(Arr(((V)((-40D))), ((V)(62D)), ((V)(12D)), ((V)(6.4))), Arr(((V)(40D)), ((V)(62D)), ((V)(12D)), ((V)(6.4))), Arr(((V)((-40D))), ((V)(43D)), ((V)(12D)), ((V)(6.4))), Arr(((V)(40D)), ((V)(43D)), ((V)(12D)), ((V)(6.4))), Arr(((V)(0D)), ((V)(15D)), ((V)(12D)), ((V)(10D)))), ((V)("#ffe29a")))), Call(notes_54, V.Undef, C_1273, on_1242, Arr(Arr(((V)((-40D))), ((V)(130D)), ((V)(4D))), Arr(((V)(40D)), ((V)(128D)), ((V)(4D))), Arr(((V)(0D)), ((V)(44D)), ((V)(12D)))), ((V)("#b8872a"))));
Call(ext_30, V.Undef, C_1273, Arr(Arr(((V)(0D)), ((V)(134D)), ((V)(0D)))));
return Lit(ref _sh[87], _ln[87], DEF18_40, s_1276, InvokeC(C_1273, "bb", ref _mc1292[86], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1293[64]);
return D_1245;
return default;
}, 1, "", true), ref _ic61[65]);
SetC(N_13, "spkOrb18", Fn((V _arrowThis1301, int _argc1294, V S_1300, V _a1297, V _a1298, V _a1299, V[] _rest1295) => {
IC[] _ic1354 = _ic;
V on_1302 = default;
V D_1303 = default;
on_1302 = Call(isPlay_27, V.Undef, S_1300);
D_1303 = Lit(ref _sh[88], _ln[88], ((V)(70D)), ((V)(24D)), ((V)(1.6)), Fn((V _arrowThis1310, int _argc1304, V _a1306, V _a1307, V _a1308, V _a1309, V[] _rest1305) => {
return Arr();
}, 0, "build", true));
SetC(D_1303, "fx", Fn((V _arrowThis1318, int _argc1311, V ctx_1317, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
MC[] _mc1353 = _mc;
IC[] _ic1323 = _ic;
V C_1319 = default;
V k_1320 = default;
V L_1321 = default;
V s_1322 = default;
C_1319 = Call(cam_16, V.Undef, ctx_1317);
k_1320 = GetC(C_1319, "k", ref _ic1323[66]);
L_1321 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1353[90], Fn((V _arrowThis1331, int _argc1324, V sg_1330, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
MC[] _mc1341 = _mc;
double x_1332 = 0;
double OY_1333 = 0;
double R_1334 = 0;
double ph_1335 = 0;
V cp_1336 = default;
JsStrBuf g_1337 = null;
V lp_1338 = default;
V orb_1339 = default;
V ring_1340 = default;
x_1332 = (ToNum(sg_1330) * 26D);
OY_1333 = 34D;
R_1334 = 11D;
ph_1335 = (GtN(sg_1330, 0D) ? (-1.1) : 0D);
cp_1336 = InvokeC(C_1319, "p", ref _mc1341[87], ((V)(x_1332)), ((V)(OY_1333)), ((V)(0D)));
g_1337 = JsStrBuf.Local(JsStrBuf.Begin().V(Add(Add(Call(shadow_26, V.Undef, C_1319, ((V)(x_1332)), ((V)(0D)), ((V)(10D)), ((V)(9D)), ((V)(0.7))), Call(cyl3_37, V.Undef, C_1319, Arr(((V)(x_1332)), ((V)(0D)), ((V)(0D))), Arr(((V)(x_1332)), ((V)(2D)), ((V)(0D))), ((V)(9D)), ((V)("#c9ced6")), Lit(ref _sh[89], _ln[89], ((V)("gloss"))))), Call(cyl3_37, V.Undef, C_1319, Arr(((V)(x_1332)), ((V)(2D)), ((V)(0D))), Arr(((V)(x_1332)), ((V)(5D)), ((V)(0D))), ((V)(6D)), ((V)("#e4e7ec")), Lit(ref _sh[90], _ln[90], ((V)("gloss")))))).S(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_1319, Arr(((V)(x_1332)), ((V)(5.05)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><circle r=\"4.4\" fill=\"url(#q18cy)\">", ToStr(Call(an_18, V.Undef, ((V)("r")), ((V)("3.6;5.4;3.6")), ((V)((Truthy(on_1302) ? 0.48 : 2.6))), ((V)(ph_1335)))), "</circle><circle r=\"2\" fill=\"#dffcff\"/></g>")).End());
lp_1338 = InvokeC(C_1319, "p", ref _mc1341[88], ((V)(x_1332)), ((V)(5D)), ((V)(0D)));
g_1337.S(string.Concat("<path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(lp_1338, 0)) - (3D * ToNum(k_1320))))))), " ", ToStr(Call(f1_21, V.Undef, GetI(lp_1338, 1))), "L", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(GetI(cp_1336, 0)) - (8D * ToNum(k_1320))))))), " ", ToStr(Call(f1_21, V.Undef, Add(GetI(cp_1336, 1), ((V)((6D * ToNum(k_1320))))))), "L", ToStr(Call(f1_21, V.Undef, Add(GetI(cp_1336, 0), ((V)((8D * ToNum(k_1320))))))), " ", ToStr(Call(f1_21, V.Undef, Add(GetI(cp_1336, 1), ((V)((6D * ToNum(k_1320))))))), "L", ToStr(Call(f1_21, V.Undef, Add(GetI(lp_1338, 0), ((V)((3D * ToNum(k_1320))))))), " ", ToStr(Call(f1_21, V.Undef, GetI(lp_1338, 1))), "Z\" fill=\"url(#q18bm)\" opacity=\"0.6\"/>"));
orb_1339 = ((V)(JsStrBuf.Begin().V(Call(sph_29, V.Undef, C_1319, Arr(((V)(x_1332)), ((V)(OY_1333)), ((V)(0D))), ((V)(R_1334)), ((V)("#e9eef8")))).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_24, V.Undef, cp_1336)), ")\"><ellipse rx=\"", ToStr(Call(f1_21, V.Undef, ((V)(((R_1334 * 0.9) * ToNum(k_1320)))))), "\" ry=\"", ToStr(Call(f1_21, V.Undef, ((V)(((R_1334 * 0.9) * ToNum(k_1320)))))), "\" fill=\"url(#q18mg)\" opacity=\"0.55\" transform=\"scale(0.55 1)\"/>")).V(Call(cone_34, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((R_1334 * 0.4) * ToNum(k_1320)))), on_1302, ((V)(ph_1335)))).S(string.Concat("</g>", "")).End()));
ring_1340 = Fn((V _arrowThis1352, int _argc1342, V r_1348, V tilt_1349, V d_1350, V op_1351, V[] _rest1343) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_24, V.Undef, cp_1336)), ") rotate(", ToStr(tilt_1349), ")\"><ellipse rx=\"", ToStr(Call(f1_21, V.Undef, ((V)((ToNum(r_1348) * ToNum(k_1320)))))), "\" ry=\"", ToStr(Call(f1_21, V.Undef, ((V)(((ToNum(r_1348) * 0.3) * ToNum(k_1320)))))), "\" fill=\"none\" stroke=\"#5ff0ff\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((0.8 * ToNum(k_1320)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_21, V.Undef, ((V)((6D * ToNum(k_1320)))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((4D * ToNum(k_1320)))))), "\" opacity=\"", ToStr(op_1351), "\">", ToStr(Call(an_18, V.Undef, ((V)("stroke-dashoffset")), ((V)(string.Concat("0;", ToStr(Call(f1_21, V.Undef, ((V)(((-40D) * ToNum(k_1320))))))))), d_1350)), ToStr(Call(an_18, V.Undef, ((V)("stroke")), ((V)("#5ff0ff;#b98aff;#ff7ac8;#5ff0ff")), ((V)(6D)), ((V)(ph_1335)))), "</ellipse></g>")));
}, 4, "", true);
orb_1339 = Add(Call(ring_1340, V.Undef, ((V)((R_1334 + 4D))), ((V)((ToNum(sg_1330) * (-12D)))), ((V)((Truthy(on_1302) ? 0.9 : 3D))), ((V)(0.9))), orb_1339);
if (Truthy(on_1302)) {
orb_1339 = ((V)(JsStrBuf.Begin().V(orb_1339).S(string.Concat("<circle cx=\"", ToStr(Call(f1_21, V.Undef, GetI(cp_1336, 0))), "\" cy=\"", ToStr(Call(f1_21, V.Undef, GetI(cp_1336, 1))), "\" r=\"", ToStr(Call(f1_21, V.Undef, ((V)((R_1334 * ToNum(k_1320)))))), "\" fill=\"none\" stroke=\"#8ff6ff\" stroke-width=\"", ToStr(Call(f1_21, V.Undef, ((V)((0.6 * ToNum(k_1320)))))), "\" opacity=\"0\">", ToStr(Call(an_18, V.Undef, ((V)("r")), ((V)(string.Concat(ToStr(Call(f1_21, V.Undef, ((V)((R_1334 * ToNum(k_1320)))))), ";", ToStr(Call(f1_21, V.Undef, ((V)(((R_1334 + 14D) * ToNum(k_1320))))))))), ((V)(0.96)), ((V)((ph_1335 * 0.3))))), ToStr(Call(an_18, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(0.96)), ((V)((ph_1335 * 0.3))))), "</circle>")).End()));
}
g_1337.S(string.Concat("<g>", ToStr(Call(at_19, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 ", ToStr(Call(f1_21, V.Undef, ((V)(((-2.4) * ToNum(k_1320)))))), ";0 0"))), ((V)(3D)), ((V)(ph_1335)), Call(SPL_20, V.Undef, ((V)(2D))))), ToStr(orb_1339), "</g>"));
PushC(L_1321, ref _mc1341[89], Lit(ref _sh[91], _ln[91], Arr(((V)(x_1332)), ((V)(20D)), ((V)(0D))), ((V)(g_1337.Str))));
return default;
}, 1, "", true));
s_1322 = Add(Call(zsort_31, V.Undef, C_1319, L_1321), Call(notes_54, V.Undef, C_1319, on_1302, Arr(Arr(((V)((-26D))), ((V)(56D)), ((V)(4D))), Arr(((V)(26D)), ((V)(54D)), ((V)(4D))), Arr(((V)(0D)), ((V)(60D)), ((V)(4D)))), ((V)("#3fb8e0"))));
Call(ext_30, V.Undef, C_1319, Arr(Arr(((V)(0D)), ((V)(62D)), ((V)(0D))), Arr(((V)((-44D))), ((V)(34D)), ((V)(0D))), Arr(((V)(44D)), ((V)(34D)), ((V)(0D)))));
return Lit(ref _sh[92], _ln[92], DEF18_40, s_1322, InvokeC(C_1319, "bb", ref _mc1353[91], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1354[67]);
return D_1303;
return default;
}, 1, "", true), ref _ic61[68]);
robot_56 = Fn((V _arrowThis1367, int _argc1355, V C_1361, V x_1362, V y_1363, V z_1364, V[] _rest1356) => {
MC[] _mc1392 = _mc;
IC[] _ic1372 = _ic;
V k_1368 = default;
double R_1369 = 0;
V BL_1370 = default;
V s_1371 = default;
V mv_1365 = default;
V dk_1366 = default;
mv_1365 = (_argc1355 > 4 ? _rest1356[0] : V.Undef);
dk_1366 = (_argc1355 > 5 ? _rest1356[1] : V.Undef);
k_1368 = GetC(C_1361, "k", ref _ic1372[69]);
R_1369 = 15D;
BL_1370 = (mv_1365 is var _t1373 && Truthy(_t1373) ? _t1373 : (SEqN(dk_1366, 2D) ? V.True : V.False));
s_1371 = Call(shadow_26, V.Undef, C_1361, x_1362, z_1364, ((V)((R_1369 + 1.5))), ((V)(R_1369)), ((V)(0.85)), ((V)(0.05)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1392[93], Fn((V _arrowThis1381, int _argc1374, V sg_1380, V _a1377, V _a1378, V _a1379, V[] _rest1375) => {
MC[] _mc1391 = _mc;
s_1371 = ((V)(JsStrBuf.Begin().V(s_1371).S(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_1361, Arr(Add(x_1362, ((V)((ToNum(sg_1380) * 9.4)))), ((V)(0.35)), Add(z_1364, ((V)(9.6)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><g>", ToStr((Truthy(mv_1365) ? Call(at_19, V.Undef, ((V)("rotate")), ((V)((LtN(sg_1380, 0D) ? "0;-360" : "0;360"))), ((V)(0.4))) : ((V)("")))), ToStr(InvokeC(Call(rep_23, V.Undef, ((V)(3D)), Fn((V _arrowThis1389, int _argc1382, V i_1388, V _a1385, V _a1386, V _a1387, V[] _rest1383) => {
double t_1390 = 0;
t_1390 = ((ToNum(i_1388) * 2.094) + (ToNum(sg_1380) * 0.4));
return ((V)(string.Concat("<path d=\"M0 0L", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Cos(t_1390) * 8D))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Sin(t_1390) * 8D))))), "\" stroke=\"#3a3f4a\" stroke-width=\"0.7\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Cos(t_1390) * 5D))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Sin(t_1390) * 5D))))), "L", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Cos((t_1390 + 0.18)) * 8.2))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Sin((t_1390 + 0.18)) * 8.2))))), "M", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Cos(t_1390) * 5D))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Sin(t_1390) * 5D))))), "L", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Cos((t_1390 - 0.18)) * 8.2))))), " ", ToStr(Call(f1_21, V.Undef, ((V)((FdLibm.Sin((t_1390 - 0.18)) * 8.2))))), "\" stroke=\"#5a606c\" stroke-width=\"0.35\" stroke-linecap=\"round\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1391[92], ((V)("")))), "<circle r=\"1.4\" fill=\"#3fb8ff\"/></g></g>")).End()));
return default;
}, 1, "", true));
s_1371 = Add(s_1371, Call(cyl3_37, V.Undef, C_1361, Arr(x_1362, Add(y_1363, ((V)(0.4))), z_1364), Arr(x_1362, Add(y_1363, ((V)(1.6))), z_1364), ((V)((R_1369 - 1D))), ((V)("#2a2e38"))));
s_1371 = Add(s_1371, Add(Call(cyl3_37, V.Undef, C_1361, Arr(x_1362, Add(y_1363, ((V)(1.6))), z_1364), Arr(x_1362, Add(y_1363, ((V)(3.8))), z_1364), ((V)(R_1369)), ((V)("#9fb4cc")), Lit(ref _sh[93], _ln[93], ((V)(1D)))), Call(cyl3_37, V.Undef, C_1361, Arr(x_1362, Add(y_1363, ((V)(3.8))), z_1364), Arr(x_1362, Add(y_1363, ((V)(6.4))), z_1364), ((V)(R_1369)), ((V)("#ffffff")), Lit(ref _sh[94], _ln[94], ((V)("#fbfcfe"))))));
s_1371 = ((V)(JsStrBuf.Begin().V(s_1371).S(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_1361, Arr(x_1362, Add(y_1363, ((V)(6.45))), z_1364), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><circle r=\"", NumStr((R_1369 - 1.6)), "\" fill=\"none\" stroke=\"#dde2ea\" stroke-width=\"0.5\"/><path d=\"M", NumStr(((-R_1369) + 2D)), " 3A", NumStr((R_1369 - 2D)), " ", NumStr((R_1369 - 2D)), " 0 0 0 ", NumStr((R_1369 - 2D)), " 3\" stroke=\"#e6eaf0\" stroke-width=\"0.9\" fill=\"none\"/>")).S(string.Concat("<rect x=\"-6\" y=\"4.4\" width=\"12\" height=\"5.4\" rx=\"2.7\" fill=\"#161a22\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-2.6))), ((V)(2.6))), "map", ref _mc1392[94], Fn((V _arrowThis1400, int _argc1393, V ex_1399, V _a1396, V _a1397, V _a1398, V[] _rest1394) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(ex_1399), "\" cy=\"6.6\" rx=\"0.95\" ry=\"1.25\" fill=\"", (Truthy(BL_1370) ? "#7ff0ff" : "#7dffb0"), "\"><animate attributeName=\"ry\" values=\"1.25;1.25;0.2;1.25;1.25\" keyTimes=\"0;0.9;0.94;0.98;1\" dur=\"3.6s\" repeatCount=\"indefinite\"/></ellipse>")));
}, 1, "", true)), "join", ref _mc1392[95], ((V)("")))), "<path d=\"M-1.4 8.2Q0 9.2 1.4 8.2\" stroke=\"", (Truthy(BL_1370) ? "#7ff0ff" : "#7dffb0"), "\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/>")).S(string.Concat("<circle cx=\"0\" cy=\"-11\" r=\"1.6\" fill=\"#e6eaf0\" stroke=\"#aab2be\" stroke-width=\"0.35\"/><circle cx=\"0\" cy=\"-11\" r=\"0.9\" fill=\"none\" stroke=\"", (SEqN(dk_1366, 1D) ? "#5dff7a" : "#3fb8ff"), "\" stroke-width=\"0.45\">", ToStr(Call(an_18, V.Undef, ((V)("stroke-opacity")), ((V)((Truthy(mv_1365) ? "1;0.4;1" : "0.3;1;0.3"))), ((V)((Truthy(mv_1365) ? 0.8 : 2.2))))), "</circle></g>")).End()));
s_1371 = Add(s_1371, Call(cyl3_37, V.Undef, C_1361, Arr(x_1362, Add(y_1363, ((V)(6.4))), ((V)((ToNum(z_1364) - 4.6)))), Arr(x_1362, Add(y_1363, ((V)(9.4))), ((V)((ToNum(z_1364) - 4.6)))), ((V)(4.8)), ((V)("#2a2e38"))));
s_1371 = ((V)(JsStrBuf.Begin().V(s_1371).S(string.Concat("<g transform=\"", ToStr(Call(FR_17, V.Undef, C_1361, Arr(x_1362, Add(y_1363, ((V)(9.45))), ((V)((ToNum(z_1364) - 4.6)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><circle r=\"4.2\" fill=\"#1a1d24\"/><g>", ToStr((Truthy(mv_1365) ? Call(at_19, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(1.2))) : ((V)("")))), "<path d=\"M0 0L0 -4.2A4.2 4.2 0 0 1 3 -2.9Z\" fill=\"#3fb8ff\" opacity=\"", NumStr((Truthy(mv_1365) ? 0.55 : 0.2)), "\"/></g><circle r=\"1.6\" fill=\"#3a3f4a\"/><path d=\"M-0.9 -0.9A1.3 1.3 0 0 1 0.9 -0.9\" stroke=\"#ffffff\" stroke-opacity=\"0.4\" stroke-width=\"0.35\" fill=\"none\"/></g>")).End()));
_ = k_1368;
return s_1371;
return default;
}, 6, "", true);
SetC(N_13, "vac18", Fn((V _arrowThis1408, int _argc1401, V S_1407, V _a1404, V _a1405, V _a1406, V[] _rest1402) => {
MC[] _mc1425 = _mc;
IC[] _ic1423 = _ic;
V st_1409 = default;
V play_1410 = default;
V @out_1411 = default;
double RZ_1412 = 0;
double RY_1413 = 0;
double TW_1414 = 0;
double TH_1415 = 0;
double TD_1416 = 0;
double TZ_1417 = 0;
V D_1418 = default;
V LC_1419 = default;
V dockF_1420 = default;
V dockT_1421 = default;
V side_1422 = default;
st_1409 = (GetC(S_1407, "st", ref _ic1423[70]) is var _t1424 && Truthy(_t1424) ? _t1424 : ((V)("")));
play_1410 = Call(isPlay_27, V.Undef, S_1407);
@out_1411 = InvokeC(NewRegExp(RX2, "out", ""), "test", ref _mc1425[96], st_1409);
RZ_1412 = 15D;
RY_1413 = 1.2;
TW_1414 = 38D;
TH_1415 = 46D;
TD_1416 = 16D;
TZ_1417 = (-9D);
D_1418 = Lit(ref _sh[95], _ln[95], ((V)(44D)), ((V)(50D)), ((V)(1.5)), ((V)(1D)), Fn((V _arrowThis1432, int _argc1426, V _a1428, V _a1429, V _a1430, V _a1431, V[] _rest1427) => {
return Arr();
}, 0, "build", true));
LC_1419 = ((V)((Truthy(@out_1411) ? "#3fb8ff" : "#5dff7a")));
dockF_1420 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"5\" y=\"4\" width=\"", NumStr((TW_1414 - 10D)), "\" height=\"15\" rx=\"4\" fill=\"#1c2230\"/><rect x=\"6.4\" y=\"12\" width=\"", NumStr((TW_1414 - 12.8)), "\" height=\"5.6\" rx=\"2.4\" fill=\"#5a5f6a\" opacity=\"0.7\"/><path d=\"M8 12.6Q12 10.6 16 12.4T24 12T30 12.6\" stroke=\"#8a8f98\" stroke-width=\"0.4\" fill=\"none\"/>")).S(string.Concat("<path d=\"M6.4 5.4H", NumStr((TW_1414 - 6.4)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.25\" stroke-width=\"0.7\"/><text x=\"", NumStr((TW_1414 / 2D)), "\" y=\"9.6\" text-anchor=\"middle\" font-size=\"3\" font-family=\"'Fredoka','Comic Sans MS',sans-serif\" font-weight=\"700\" fill=\"#8fe0ff\">SQUISH VAC</text>")).S(string.Concat("<circle cx=\"", NumStr((TW_1414 / 2D)), "\" cy=\"25.6\" r=\"3.6\" fill=\"#e6eaf0\" stroke=\"#b9c0cc\" stroke-width=\"0.4\"/><circle cx=\"", NumStr((TW_1414 / 2D)), "\" cy=\"25.6\" r=\"2.4\" fill=\"none\" stroke=\"", ToStr(LC_1419), "\" stroke-width=\"0.8\">", ToStr(Call(an_18, V.Undef, ((V)("stroke-opacity")), ((V)("0.25;1;0.25")), ((V)((Truthy(@out_1411) ? 1D : 2.4))))), "</circle>")).S(string.Concat("<path d=\"M", NumStr(((TW_1414 / 2D) + 0.5)), " 23.8L", NumStr(((TW_1414 / 2D) - 1D)), " 26H", NumStr(((TW_1414 / 2D) + 0.2)), "L", NumStr(((TW_1414 / 2D) - 0.5)), " 27.6L", NumStr(((TW_1414 / 2D) + 1.1)), " 25.2H", NumStr(((TW_1414 / 2D) - 0.1)), "Z\" fill=\"", ToStr(LC_1419), "\"/>")).S(string.Concat("<path d=\"M5 ", NumStr((TH_1415 - 3D)), "V", NumStr((TH_1415 - 10D)), "Q5 ", NumStr((TH_1415 - 15D)), " 10 ", NumStr((TH_1415 - 15D)), "H", NumStr((TW_1414 - 10D)), "Q", NumStr((TW_1414 - 5D)), " ", NumStr((TH_1415 - 15D)), " ", NumStr((TW_1414 - 5D)), " ", NumStr((TH_1415 - 10D)), "V", NumStr((TH_1415 - 3D)), "Z\" fill=\"#2a2e38\"/><path d=\"M8 ", NumStr((TH_1415 - 3D)), "V", NumStr((TH_1415 - 9D)), "Q8 ", NumStr((TH_1415 - 12D)), " 11 ", NumStr((TH_1415 - 12D)), "H", NumStr((TW_1414 - 11D)), "Q", NumStr((TW_1414 - 8D)), " ", NumStr((TH_1415 - 12D)), " ", NumStr((TW_1414 - 8D)), " ", NumStr((TH_1415 - 9D)), "V", NumStr((TH_1415 - 3D)), "Z\" fill=\"#14171e\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(2D)), Fn((V _arrowThis1440, int _argc1433, V i_1439, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((((TW_1414 / 2D) - 6D) + (ToNum(i_1439) * 9D)))))), "\" y=\"", NumStr((TH_1415 - 6D)), "\" width=\"3\" height=\"1.6\" rx=\"0.6\" fill=\"#c9ced6\"/>")));
}, 1, "", true)), "join", ref _mc1425[97], ((V)("")))).End()));
dockT_1421 = ((V)(string.Concat("<rect x=\"9\" y=\"4\" width=\"", NumStr((TW_1414 - 18D)), "\" height=\"5\" rx=\"2.5\" fill=\"#d6dbe3\"/><rect x=\"12\" y=\"5.2\" width=\"", NumStr((TW_1414 - 24D)), "\" height=\"2.6\" rx=\"1.3\" fill=\"#b9c0cc\"/>")));
side_1422 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M3 6V", NumStr((TH_1415 - 4D)), "\" stroke=\"#d6dbe3\" stroke-width=\"0.6\"/>")).V(InvokeC(Call(rep_23, V.Undef, ((V)(4D)), Fn((V _arrowThis1448, int _argc1441, V i_1447, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_21, V.Undef, ((V)((5D + (ToNum(i_1447) * 2.2)))))), "\" y=\"30\" width=\"1\" height=\"8\" rx=\"0.5\" fill=\"#c3cad5\"/>")));
}, 1, "", true)), "join", ref _mc1425[98], ((V)("")))).End()));
SetC(D_1418, "fx", Fn((V _arrowThis1456, int _argc1449, V ctx_1455, V _a1452, V _a1453, V _a1454, V[] _rest1450) => {
MC[] _mc1467 = _mc;
IC[] _ic1478 = _ic;
V C_1457 = default;
V s_1458 = default;
V C2_1459 = default;
V body_1460 = default;
V hm_1461 = default;
V b_1462 = default;
V vb_1463 = default;
V svg_1464 = default;
C_1457 = Call(cam_16, V.Undef, ctx_1455);
s_1458 = Call(shadow_26, V.Undef, C_1457, ((V)(0D)), ((V)(6D)), ((V)(28D)), ((V)(22D)), ((V)(0.75)));
s_1458 = Add(s_1458, Call(box3_36, V.Undef, C_1457, Lit(ref _sh[97], _ln[97], Arr(((V)(0D)), ((V)(0D)), ((V)(9D))), ((V)(44D)), ((V)(RY_1413)), ((V)(34D)), ((V)(5D)), ((V)("#d3d9e2")), Lit(ref _sh[96], _ln[96], ((V)(string.Concat("<rect x=\"15.4\" y=\"16\" width=\"4\" height=\"7\" rx=\"1.2\" fill=\"#aeb6c2\"/><rect x=\"24.6\" y=\"16\" width=\"4\" height=\"7\" rx=\"1.2\" fill=\"#aeb6c2\"/><path d=\"M6 31H38\" stroke=\"#b9c0cc\" stroke-width=\"0.5\"/><path d=\"M19 27L22 29.4L25 27\" stroke=\"#9aa4b4\" stroke-width=\"0.7\" fill=\"none\" stroke-linecap=\"round\"/>", "")))))));
s_1458 = Add(s_1458, Call(box3_36, V.Undef, C_1457, Lit(ref _sh[99], _ln[99], Arr(((V)(0D)), ((V)(0D)), ((V)(TZ_1417))), ((V)(TW_1414)), ((V)(TH_1415)), ((V)(TD_1416)), ((V)(5D)), ((V)("#f3f5f8")), Lit(ref _sh[98], _ln[98], dockF_1420, dockT_1421, side_1422, side_1422))));
if (!(Truthy(@out_1411))) {
if (Truthy(play_1410)) {
V h_1465 = default;
V P_1466 = default;
h_1465 = InvokeC(C_1457, "p", ref _mc1467[99], ((V)(0D)), ((V)(RY_1413)), ((V)(RZ_1412)));
P_1466 = InvokeC(Arr(Arr(((V)((-34D))), ((V)(0D)), ((V)(38D))), Arr(((V)(0D)), ((V)(0D)), ((V)(60D))), Arr(((V)(34D)), ((V)(0D)), ((V)(38D))), Arr(((V)(0D)), ((V)(0D)), ((V)(RZ_1412)))), "map", ref _mc1467[101], Fn((V _arrowThis1475, int _argc1468, V q_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
MC[] _mc1477 = _mc;
V v_1476 = default;
v_1476 = InvokeC(C_1457, "p", ref _mc1477[100], GetI(q_1474, 0), GetI(q_1474, 1), GetI(q_1474, 2));
return ((V)(JsStrBuf.Begin().V(Call(f1_21, V.Undef, ((V)((ToNum(GetI(v_1476, 0)) - ToNum(GetI(h_1465, 0))))))).S(" ").V(Call(f1_21, V.Undef, ((V)((ToNum(GetI(v_1476, 1)) - ToNum(GetI(h_1465, 1))))))).End()));
return default;
}, 1, "", true));
s_1458 = ((V)(JsStrBuf.Begin().V(s_1458).S(string.Concat("<g><animateMotion dur=\"9s\" repeatCount=\"indefinite\" path=\"M0 0C", ToStr(GetI(P_1466, 0)), " ", ToStr(GetI(P_1466, 1)), " ", ToStr(GetI(P_1466, 1)), "S", ToStr(GetI(P_1466, 2)), " ", ToStr(GetI(P_1466, 3)), "\"/>", ToStr(Call(robot_56, V.Undef, C_1457, ((V)(0D)), ((V)(RY_1413)), ((V)(RZ_1412)), ((V)(1D)), ((V)(0D)))), "</g>")).End()));
} else {
s_1458 = Add(s_1458, Call(robot_56, V.Undef, C_1457, ((V)(0D)), ((V)(RY_1413)), ((V)(RZ_1412)), ((V)(0D)), ((V)(1D))));
}
}
C2_1459 = Call(cam_16, V.Undef, ctx_1455);
body_1460 = Call(robot_56, V.Undef, C2_1459, ((V)(0D)), ((V)(RY_1413)), ((V)(RZ_1412)), ((V)(1D)), ((V)(0D)));
hm_1461 = InvokeC(C2_1459, "p", ref _mc1467[102], ((V)(0D)), ((V)(0D)), ((V)(RZ_1412)));
b_1462 = InvokeC(C2_1459, "bb", ref _mc1467[103], ((V)(2D)));
vb_1463 = Arr(((V)((ToNum(GetI(b_1462, 0)) - ToNum(GetI(hm_1461, 0))))), ((V)((ToNum(GetI(b_1462, 1)) - ToNum(GetI(hm_1461, 1))))), ((V)((ToNum(GetI(b_1462, 2)) - ToNum(GetI(b_1462, 0))))), ((V)((ToNum(GetI(b_1462, 3)) - ToNum(GetI(b_1462, 1))))));
svg_1464 = ((V)(string.Concat("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"", ToStr(Call(f1_21, V.Undef, GetI(b_1462, 0))), " ", ToStr(Call(f1_21, V.Undef, GetI(b_1462, 1))), " ", ToStr(Call(f1_21, V.Undef, GetI(vb_1463, 2))), " ", ToStr(Call(f1_21, V.Undef, GetI(vb_1463, 3))), "\"><defs>", ToStr(DEF18_40), "</defs>", ToStr(body_1460), "</svg>")));
SetC(RD_8, "_vac", Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic1478[71]), V.Undef, svg_1464)).End())), InvokeC(vb_1463, "map", ref _mc1467[104], Fn((V _arrowThis1486, int _argc1479, V v_1485, V _a1482, V _a1483, V _a1484, V[] _rest1480) => {
return ((V)(ToNum(Call(f1_21, V.Undef, v_1485))));
}, 1, "", true)), Arr(((V)(ToNum(Call(f1_21, V.Undef, GetI(hm_1461, 0))))), ((V)(ToNum(Call(f1_21, V.Undef, GetI(hm_1461, 1))))))), ref _ic1478[72]);
Call(ext_30, V.Undef, C_1457, Arr(Arr(((V)((-38D))), ((V)(0D)), ((V)(62D))), Arr(((V)(38D)), ((V)(0D)), ((V)(62D)))));
return Lit(ref _sh[101], _ln[101], DEF18_40, s_1458, InvokeC(C_1457, "bb", ref _mc1467[105], ((V)(3D))));
return default;
}, 1, "", true), ref _ic1423[73]);
return D_1418;
return default;
}, 1, "", true), ref _ic61[74]);
draw0_57 = GetC(RD_8, "draw", ref _ic61[75]);
SetC(RD_8, "draw", Fn((V _arrowThis1495, int _argc1487, V r_1493, V o_1494, V _a1491, V _a1492, V[] _rest1488) => {
IC[] _ic1497 = _ic;
V res_1496 = default;
SetC(RD_8, "_vac", V.Null, ref _ic1497[76]);
res_1496 = Call(draw0_57, V.Undef, r_1493, o_1494);
if (Truthy(((GetC(RD_8, "_vac", ref _ic1497[77]) is var _t1498 && !Truthy(_t1498) ? _t1498 : res_1496) is var _t1499 && !Truthy(_t1499) ? _t1499 : (!(Truthy(GetC(res_1496, "vac", ref _ic1497[78]))) ? V.True : V.False)))) {
SetC(res_1496, "vac", GetC(RD_8, "_vac", ref _ic1497[79]), ref _ic1497[80]);
}
SetC(RD_8, "_vac", V.Null, ref _ic1497[81]);
return res_1496;
return default;
}, 2, "", true), ref _ic61[82]);
TV_58 = Lit(ref _sh[102], _ln[102], ((V)("tv")), ((V)("show")), ((V)("Turn on the TV")), ((V)("Turn off the TV")), ((V)("Squish Toons is on \u00b7 tap to turn it off")));
SetC(RD_8, "SET18", Lit(ref _sh[108], _ln[108], Object_assign(Lit(ref _sh[103], _ln[103], ((V)("rabbit18")), ((V)("Needs speakers in the room for sound: without them it only shows static. With speakers, tap to flip through 3 channels (Squish Toons, Squish Cup football, Space Trip) and off. A chunky mint CRT with two channel dials sits on a three-legged pine stool. The rabbit-ear antenna sways a little, one ear has a tinfoil ball on the tip, and a strip of duct tape holds a corner together. Tap it: Squish Toons comes on with fuzzy scanlines and a rolling bar."))), TV_58), Object_assign(Lit(ref _sh[104], _ln[104], ((V)("frame18")), ((V)("A slim TV in a light oak picture frame with a white mat. When it is off it shows a sunrise painting (art mode) with a soft sheen sweeping over it; tap it and the painting turns into Squish Toons."))), TV_58), Object_assign(Lit(ref _sh[105], _ln[105], ((V)("Retro Walnut TV Console & Turntable")), ((V)("console18")), ((V)("A mid-century walnut console on brass-capped legs with orange grille-cloth speakers, a cream Squish-o-Vision TV on a brass swivel, a turntable and a little tube amp. Tap it: the TV warms up, the record spins, the tubes glow and the VU needles dance."))), TV_58), Object_assign(Lit(ref _sh[106], _ln[106], ((V)("oled18")), ((V)("A smoked-walnut credenza with fluted doors and gold trim. Its huge 200-unit OLED screen (the biggest TV in the house) rolls up out of the slot on top when you turn it on, and the wall behind it glows."))), TV_58), Object_assign(Lit(ref _sh[107], _ln[107], ((V)("Floating Holo-Screen & Acoustic Sculpture")), ((V)("holo18")), ((V)("A giant see-through holo-screen floats over a glowing emitter, wrapped by a ring of walnut acoustic fins with cyan tips. When it is off a little hologram mascot waves hello; tap it for Squish Toons in holo colour."))), TV_58)), ref _ic61[83]);
ADD18_59 = Arr(Arr(((V)(131D)), ((V)(1D)), ((V)("Mismatched Garage-Sale Speakers")), ((V)("spkJunk18")), ((V)(80D)), ((V)("One wooden speaker and one cracked plastic one held together with duct tape, each propped on a brick. The plastic one buzzes now and then. They give the TV its sound: when a TV in the room is on, sound waves pulse out of them."))), Arr(((V)(132D)), ((V)(2D)), ((V)("Bookshelf Speakers on Stands")), ((V)("spkShelf18")), ((V)(360D)), ((V)("Two white bookshelf speakers with oak fronts on slim black stands, toed in toward the sofa. They give the TV its sound: when a TV in the room is on, sound waves pulse out of them."))), Arr(((V)(133D)), ((V)(3D)), ((V)("Walnut Tower Speakers")), ((V)("spkTower18")), ((V)(1400D)), ((V)("Tall walnut towers on tapered legs with orange grille cloth and brass-ringed drivers. They give the TV its sound: when a TV in the room is on, sound waves pulse out of them."))), Arr(((V)(134D)), ((V)(4D)), ((V)("Piano-Black Towers & Subwoofer")), ((V)("spkPiano18")), ((V)(5200D)), ((V)("Glossy piano-black floor speakers on gold plinths with gold-ringed drivers, plus a subwoofer cube that thumps in the middle. They give the TV its sound: when a TV in the room is on, sound waves pulse out of them."))), Arr(((V)(135D)), ((V)(5D)), ((V)("Levitating Orb Speakers")), ((V)("spkOrb18")), ((V)(26000D)), ((V)("Two pearl orb speakers float over glowing pedestals inside colour-shifting light rings; when music plays, sound rings pulse out of them. They give the TV its sound: when a TV in the room is on, sound waves pulse out of them."))));
edit17_60 = GetC(RD_8, "edit", ref _ic61[84]);
SetC(RD_8, "edit", Fn((V _arrowThis1507, int _argc1500, V rows_1506, V _a1503, V _a1504, V _a1505, V[] _rest1501) => {
MC[] _mc1520 = _mc;
V R_1508 = default;
V @base_1509 = default;
V TF_1510 = default;
R_1508 = InvokeC(Call(edit17_60, V.Undef, rows_1506), "map", ref _mc1520[106], Fn((V _arrowThis1518, int _argc1511, V r_1517, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
IC[] _ic1519 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET18", ref _ic1519[87]), GetC(r_1517, "id", ref _ic1519[88]))) ? Object_assign(NewObj(0).V, r_1517, GetK(GetC(RD_8, "SET18", ref _ic1519[85]), GetC(r_1517, "id", ref _ic1519[86]))) : r_1517);
}, 1, "", true));
if (Truthy(InvokeC(R_1508, "some", ref _mc1520[107], Fn((V _arrowThis1528, int _argc1521, V r_1527, V _a1524, V _a1525, V _a1526, V[] _rest1522) => {
IC[] _ic1529 = _ic;
return (SEqS(GetC(r_1527, "id", ref _ic1529[89]), "LIV-131") ? V.True : V.False);
}, 1, "", true)))) {
return R_1508;
}
@base_1509 = Fn((V _arrowThis1537, int _argc1530, V t_1536, V _a1533, V _a1534, V _a1535, V[] _rest1531) => {
MC[] _mc1547 = _mc;
return (InvokeC(R_1508, "find", ref _mc1547[108], Fn((V _arrowThis1545, int _argc1538, V r_1544, V _a1541, V _a1542, V _a1543, V[] _rest1539) => {
IC[] _ic1546 = _ic;
return (((SEqS(GetC(r_1544, "room", ref _ic1546[90]), "LIV") && SEq(GetC(r_1544, "tier", ref _ic1546[91]), t_1536)) && SEqN(GetC(r_1544, "slot", ref _ic1546[92]), 15D)) ? V.True : V.False);
}, 1, "", true)) is var _t1557 && Truthy(_t1557) ? _t1557 : InvokeC(R_1508, "find", ref _mc1547[109], Fn((V _arrowThis1555, int _argc1548, V r_1554, V _a1551, V _a1552, V _a1553, V[] _rest1549) => {
IC[] _ic1556 = _ic;
return ((SEqS(GetC(r_1554, "room", ref _ic1556[93]), "LIV") && SEq(GetC(r_1554, "tier", ref _ic1556[94]), t_1536)) ? V.True : V.False);
}, 1, "", true)));
}, 1, "", true);
InvokeC(ADD18_59, "forEach", ref _mc1520[111], Fn((V _arrowThis1577, int _argc1558, V _a1560, V _a1561, V _a1562, V _a1563, V[] _rest1559) => {
MC[] _mc1579 = _mc;
V b_1578 = default;
V n_1566 = default;
V t_1568 = default;
V name_1570 = default;
V spec_1572 = default;
V cost_1574 = default;
V note_1576 = default;
{ V _t1564 = ListOf(_a1560);
{ V _t1565 = GetIdx(_t1564, 0D);
n_1566 = _t1565; }
{ V _t1567 = GetIdx(_t1564, 1D);
t_1568 = _t1567; }
{ V _t1569 = GetIdx(_t1564, 2D);
name_1570 = _t1569; }
{ V _t1571 = GetIdx(_t1564, 3D);
spec_1572 = _t1571; }
{ V _t1573 = GetIdx(_t1564, 4D);
cost_1574 = _t1573; }
{ V _t1575 = GetIdx(_t1564, 5D);
note_1576 = _t1575; }
}
b_1578 = Call(@base_1509, V.Undef, t_1568);
if (Truthy(b_1578)) {
PushC(R_1508, ref _mc1579[110], Object_assign(NewObj(0).V, b_1578, Lit(ref _sh[109], _ln[109], ((V)(JsStrBuf.Begin().S("LIV-").V(n_1566).End())), ((V)(21D)), ((V)("Speakers")), name_1570, spec_1572, cost_1574, note_1576, ((V)("tvspk")), ((V)(1D)), V.Undef, V.Undef, V.Undef, V.Undef, V.Undef)));
}
return default;
}, 1, "", true));
{
V b_1580 = default;
b_1580 = Call(@base_1509, V.Undef, ((V)(3D)));
if (Truthy(b_1580)) {
PushC(R_1508, ref _mc1520[112], Object_assign(NewObj(0).V, b_1580, Lit(ref _sh[110], _ln[110], ((V)("LIV-136")), ((V)(22D)), ((V)("Robot Vacuum")), ((V)("Electronics")), ((V)("Robo-Vac & Charging Dock")), ((V)("vac18")), ((V)(1450D)), ((V)(1D)), V.Undef, ((V)("show")), ((V)("Start cleaning")), ((V)("Send it home")), ((V)("Cleaning\u2026 tap to send it home")), V.Undef, ((V)(1D)), ((V)("A little white robot vacuum with blinking LED eyes, a spinning lidar puck and a side brush, parked on its charging dock. Tap it: it rolls out and cleans the whole room by itself, then after 5 minutes it drives back into the dock to charge.")))));
}
}
TF_1510 = Arr(((V)("tier")), ((V)("tierName")), ((V)("rarity")), ((V)("lv")), ((V)("cost")), ((V)("bonus")), ((V)("statVal")));
InvokeC(Arr(Arr(((V)("LIV-031")), ((V)("LIV-051"))), Arr(((V)("LIV-132")), ((V)("LIV-133")))), "forEach", ref _mc1520[116], Fn((V _arrowThis1592, int _argc1581, V _a1583, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
MC[] _mc1608 = _mc;
IC[] _ic1618 = _ic;
V i_1593 = default;
V j_1594 = default;
V A_1595 = default;
V B_1596 = default;
V pa_1597 = default;
V pb_1598 = default;
V x_1589 = default;
V y_1591 = default;
{ V _t1587 = ListOf(_a1583);
{ V _t1588 = GetIdx(_t1587, 0D);
x_1589 = _t1588; }
{ V _t1590 = GetIdx(_t1587, 1D);
y_1591 = _t1590; }
}
i_1593 = InvokeC(R_1508, "findIndex", ref _mc1608[113], Fn((V _arrowThis1606, int _argc1599, V r_1605, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
IC[] _ic1607 = _ic;
return (SEq(GetC(r_1605, "id", ref _ic1607[95]), x_1589) ? V.True : V.False);
}, 1, "", true));
j_1594 = InvokeC(R_1508, "findIndex", ref _mc1608[114], Fn((V _arrowThis1616, int _argc1609, V r_1615, V _a1612, V _a1613, V _a1614, V[] _rest1610) => {
IC[] _ic1617 = _ic;
return (SEq(GetC(r_1615, "id", ref _ic1617[96]), y_1591) ? V.True : V.False);
}, 1, "", true));
if (Truthy((((LtN(i_1593, 0D) || LtN(j_1594, 0D)) ? V.True : V.False) is var _t1619 && Truthy(_t1619) ? _t1619 : GetC(GetK(R_1508, i_1593), "sw18", ref _ic1618[97])))) {
return default;
}
A_1595 = GetK(R_1508, i_1593);
B_1596 = GetK(R_1508, j_1594);
pa_1597 = NewObj(0).V;
pb_1598 = NewObj(0).V;
InvokeC(TF_1510, "forEach", ref _mc1608[115], Fn((V _arrowThis1627, int _argc1620, V f_1626, V _a1623, V _a1624, V _a1625, V[] _rest1621) => {
if (HasProperty(B_1596, f_1626)) {
SetK(pa_1597, f_1626, GetK(B_1596, f_1626));
}
if (HasProperty(A_1595, f_1626)) {
SetK(pb_1598, f_1626, GetK(A_1595, f_1626));
}
return default;
}, 1, "", true));
SetK(R_1508, i_1593, Object_assign(NewObj(0).V, A_1595, pa_1597, Lit(ref _sh[111], _ln[111], ((V)(1D)))));
SetK(R_1508, j_1594, Object_assign(NewObj(0).V, B_1596, pb_1598, Lit(ref _sh[112], _ln[112], ((V)(1D)))));
return default;
}, 1, "", true));
return R_1508;
return default;
}, 1, "", true), ref _ic61[98]);
SetC(RD_8, "H18", Lit(ref _sh[113], _ln[113], DEF18_40, toon_43, robot_56), ref _ic61[99]);
SetC(RD_8, "PLUS18", ((V)(1D)), ref _ic61[100]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
