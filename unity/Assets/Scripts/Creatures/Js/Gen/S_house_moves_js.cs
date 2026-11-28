// house-moves.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_moves_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^#[0-9a-f]{6}$", "i");
        // cl (house-moves.js:173), called directly
        static double H686(double v_689, double a_687, double b_688) { return ((v_689 < a_687) ? a_687 : ((v_689 > b_688) ? b_688 : v_689)); }
        // r2 (house-moves.js:173), called directly
        static double H692(double v_693) { return (Round((v_693 * 100D)) / 100D); }
        // ss (house-moves.js:95), called directly
        static double H1338(double x_1339) { return ((x_1339 <= 0D) ? 0D : ((x_1339 >= 1D) ? 1D : ((x_1339 * x_1339) * (3D - (2D * x_1339))))); }
        // win (house-moves.js:476), called directly
        static double H1334(double tl_1335, double a_1336, double b_1340, double e_1337) { return Min(H1338(((tl_1335 - a_1336) / e_1337)), H1338(((b_1340 - tl_1335) / e_1337))); }
        // lerp (house-moves.js:532), called directly
        static double H1689(double a_1690, double b_1691, double u_1692) { return (a_1690 + ((b_1691 - a_1690) * u_1692)); }
        static readonly IC[] _ic = new IC[2017];
        public static void Run()
        {
Call(Named(boot_2276 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V R_8 = default;
V REST_9 = default;
V o_10 = default;
V TL_11 = default;
V hand_12 = default;
V both_13 = default;
V SIDE_14 = default;
V keysOf_15 = default;
V BEAT_16 = default;
V SIT0_17 = default;
V LNG0_18 = default;
V seq_19 = default;
V sitdown_20 = default;
V enterMove_21 = default;
V exitMove_22 = default;
V standup_23 = default;
V hold_24 = default;
V ss_25 = default;
V TWO_26 = default;
V LAP_27 = default;
V RIGID_28 = default;
V WX_29 = default;
V WBEAT_30 = default;
V BUCKET_31 = default;
V popProp_32 = default;
V watchHold_33 = default;
V snug_34 = default;
V PROF_35 = default;
V build_36 = default;
double TAU_37 = 0;
V r2_38 = default;
V cl_39 = default;
V LIE0_40 = default;
V CURL0_41 = default;
V shade_42 = default;
V ci_43 = default;
V pa_44 = default;
V ICON_45 = default;
V quilt_46 = default;
V sleepFx_47 = default;
V ZB_48 = default;
V SORD_49 = default;
V sleepHold_50 = default;
V bedIn_51 = default;
V wakeUp_52 = default;
V bedOut_53 = default;
V BED_54 = default;
V bedBuild_55 = default;
V BATH0_56 = default;
V SHOW0_57 = default;
V SWIM0_58 = default;
V SWS_59 = default;
V stroke_60 = default;
V shakeDry_61 = default;
V TB_62 = default;
V SB0_63 = default;
V WB0_64 = default;
V WORD_65 = default;
V wHold_66 = default;
V tubIn_67 = default;
V tubOut_68 = default;
V showerIn_69 = default;
V showerOut_70 = default;
V swimIn_71 = default;
V swimOut_72 = default;
V WAT_73 = default;
V waterBuild_74 = default;
V SWG0_75 = default;
V RID0_76 = default;
V CK0_77 = default;
V PB_78 = default;
V RB_79 = default;
V PORD_80 = default;
V playHold_81 = default;
V playIn_82 = default;
V playOut_83 = default;
V CB_84 = default;
V SPOON_85 = default;
V PAN_86 = default;
V facing_87 = default;
V win_88 = default;
V cookProp_89 = default;
V cookIn_90 = default;
V cookHold_91 = default;
V fridgeMove_92 = default;
V PLY_93 = default;
V playBuild_94 = default;
V okp_95 = default;
V gnd_96 = default;
V rside_97 = default;
V cnt_98 = default;
V lerp_99 = default;
V G_100 = default;
V bHold_101 = default;
V SK0_102 = default;
V SKB_103 = default;
V BR0_104 = default;
V BRB_105 = default;
V brushProp_106 = default;
V DNB_107 = default;
V dineProp_108 = default;
V SF0_109 = default;
V SFB_110 = default;
V FS0_111 = default;
V FB_112 = default;
V fishProp_113 = default;
V SUNB_114 = default;
V SHADES_115 = default;
V sunProp_116 = default;
V sunIn_117 = default;
V sunOut_118 = default;
V slideMove_119 = default;
V TB0_120 = default;
V TBB_121 = default;
V bounceIn_122 = default;
V bounceOut_123 = default;
V DGB_124 = default;
V SAND_125 = default;
V SANDK_126 = default;
V SANDL_127 = default;
V PAIL_128 = default;
V SPADE_129 = default;
V digProp_130 = default;
V BLC_131 = default;
V BLL_132 = default;
V BLK_133 = default;
V BLB_134 = default;
V blocksProp_135 = default;
V CAN_136 = default;
V waterMove_137 = default;
V RSB_138 = default;
V roastProp_139 = default;
V BB_140 = default;
V bBuild_141 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TL_11 = Fn((V _self142, int _argc143, V @base_149, V _a146, V _a147, V _a148, V[] _rest144) => {
V k_150 = default;
V ev_151 = default;
V em_152 = default;
V t_153 = default;
V bv_154 = default;
V T_155 = default;
if (_self142.IsNullish) _self142 = GlobalV;
k_150 = NewObj(0).V;
ev_151 = Arr();
em_152 = Arr();
t_153 = ((V)(0D));
@base_149 = (@base_149 is var _t156 && Truthy(_t156) ? _t156 : NewObj(0).V);
bv_154 = Fn((V _arrowThis164, int _argc157, V p_163, V _a160, V _a161, V _a162, V[] _rest158) => {
return (!GetK(@base_149, p_163).IsNullish ? GetK(@base_149, p_163) : (GetK(REST_9, p_163) is var _t165 && Truthy(_t165) ? _t165 : ((V)(0D))));
}, 1, "", true);
T_155 = NewObj(10).Put("B", @base_149).Getter("t", Fn((V _self166, int _argc167, V _a169, V _a170, V _a171, V _a172, V[] _rest168) => {
if (_self166.IsNullish) _self166 = GlobalV;
return t_153;
return default;
}, 0, "t", false)).Put("to", Fn((V _self173, int _argc174, V dt_180, V v_181, V ez_182, V _a179, V[] _rest175) => {
if (_self173.IsNullish) _self173 = GlobalV;
{
foreach (V _k183 in ForInKeys(v_181)) {
V p_184 = default;
p_184 = _k183;
V L_185 = default;
L_185 = (GetK(k_150, p_184) is var _t186 && Truthy(_t186) ? _t186 : SetK(k_150, p_184, Arr(Arr(((V)(0D)), Call(bv_154, V.Undef, p_184)))));
if (Lt(GetIdx(GetIdx(L_185, (ToNum(GetC(L_185, "length", ref _ic[0])) - 1D)), 0D), t_153)) {
InvokeC(L_185, "push", ref _ic[2], Arr(t_153, GetIdx(GetIdx(L_185, (ToNum(GetC(L_185, "length", ref _ic[1])) - 1D)), 1D), ((V)("l"))));
}
}
}
t_153 = Add(t_153, dt_180);
{
foreach (V _k187 in ForInKeys(v_181)) {
V p_188 = default;
p_188 = _k187;
InvokeC(GetK(k_150, p_188), "push", ref _ic[3], Arr(t_153, GetK(v_181, p_188), (ez_182 is var _t189 && Truthy(_t189) ? _t189 : ((V)("io")))));
}
}
return T_155;
return default;
}, 3, "to", false)).Put("wait", Fn((V _self190, int _argc191, V dt_197, V _a194, V _a195, V _a196, V[] _rest192) => {
if (_self190.IsNullish) _self190 = GlobalV;
t_153 = Add(t_153, dt_197);
return T_155;
return default;
}, 1, "wait", false)).Put("at", Fn((V _self198, int _argc199, V x_205, V _a202, V _a203, V _a204, V[] _rest200) => {
if (_self198.IsNullish) _self198 = GlobalV;
t_153 = x_205;
return T_155;
return default;
}, 1, "at", false)).Put("e", Fn((V _self206, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {
V a_213 = default;
if (_self206.IsNullish) _self206 = GlobalV;
a_213 = RestArgs(0, _argc207, _a209, _a210, _a211, _a212, _rest208);
InvokeC(ev_151, "push", ref _ic[4], new ArrBuilder().Add(t_153).Spread(a_213).V);
return T_155;
return default;
}, 1, "e", false)).Put("fx", Fn((V _self214, int _argc215, V n_221, V w_222, V c_223, V _a220, V[] _rest216) => {
if (_self214.IsNullish) _self214 = GlobalV;
InvokeC(ev_151, "push", ref _ic[5], Arr(t_153, ((V)("emit")), n_221, (w_222 is var _t224 && Truthy(_t224) ? _t224 : ((V)("body"))), c_223));
return T_155;
return default;
}, 3, "fx", false)).Put("osc", Fn((V _self225, int _argc226, V dt_232, V n_233, V A_234, V Bv_235, V[] _rest227) => {
double h_237 = 0;
V ez_236 = default;
if (_self225.IsNullish) _self225 = GlobalV;
ez_236 = (_argc226 > 4 ? _rest227[0] : V.Undef);
h_237 = ((ToNum(dt_232) / ToNum(n_233)) / 2D);
{
double i_238 = 0;
i_238 = 0D;
while (true) {
if (!(Lt(((V)(i_238)), n_233))) break;
InvokeC(InvokeC(T_155, "to", ref _ic[6], ((V)(h_237)), A_234, (ez_236 is var _t241 && Truthy(_t241) ? _t241 : ((V)("io")))), "to", ref _ic[7], ((V)(h_237)), Bv_235, (ez_236 is var _t240 && Truthy(_t240) ? _t240 : ((V)("io"))));
i_238++;
}
}
return T_155;
return default;
}, 5, "osc", false)).Put("back", Fn((V _self242, int _argc243, V dt_249, V keys_250, V ez_251, V _a248, V[] _rest244) => {
V v_252 = default;
if (_self242.IsNullish) _self242 = GlobalV;
v_252 = NewObj(0).V;
InvokeC((keys_250 is var _t261 && Truthy(_t261) ? _t261 : Object_keys(k_150)), "forEach", ref _ic[8], Fn((V _arrowThis260, int _argc253, V p_259, V _a256, V _a257, V _a258, V[] _rest254) => {
return SetK(v_252, p_259, Call(bv_154, V.Undef, p_259));
}, 1, "", true));
return InvokeC(T_155, "to", ref _ic[9], (dt_249 is var _t262 && Truthy(_t262) ? _t262 : ((V)(400D))), v_252, ez_251);
return default;
}, 3, "back", false)).Put("out", Fn((V _self263, int _argc264, V x_270, V loop_271, V _a268, V _a269, V[] _rest265) => {
if (_self263.IsNullish) _self263 = GlobalV;
{
foreach (V _k272 in ForInKeys(k_150)) {
V p_273 = default;
p_273 = _k272;
InvokeC(GetK(k_150, p_273), "sort", ref _ic[10], Fn((V _arrowThis282, int _argc274, V a_280, V b_281, V _a278, V _a279, V[] _rest275) => {
return ((V)((ToNum(GetIdx(a_280, 0D)) - ToNum(GetIdx(b_281, 0D)))));
}, 2, "", true));
if (Truthy(loop_271)) {
V L_283 = default;
L_283 = GetK(k_150, p_273);
if (Lt(GetIdx(GetIdx(L_283, (ToNum(GetC(L_283, "length", ref _ic[11])) - 1D)), 0D), t_153)) {
InvokeC(L_283, "push", ref _ic[12], Arr(t_153, GetIdx(GetIdx(L_283, 0D), 1D), ((V)("io"))));
}
}
}
}
InvokeC(ev_151, "sort", ref _ic[13], Fn((V _arrowThis292, int _argc284, V a_290, V b_291, V _a288, V _a289, V[] _rest285) => {
return ((V)((ToNum(GetIdx(a_290, 0D)) - ToNum(GetIdx(b_291, 0D)))));
}, 2, "", true));
return Object_assign((Truthy(loop_271) ? NewObj(1).Put("loop", t_153).V : NewObj(1).Put("dur", t_153).V), NewObj(3).Put("k", k_150).Put("ev", ev_151).Put("emit", em_152).V, (x_270 is var _t293 && Truthy(_t293) ? _t293 : NewObj(0).V));
return default;
}, 2, "out", false)).V;
return T_155;
return default;
}, 1, "TL", false);
seq_19 = Fn((V _self294, int _argc295, V t_301, V list_302, V gap_303, V _a300, V[] _rest296) => {
if (_self294.IsNullish) _self294 = GlobalV;
InvokeC(list_302, "forEach", ref _ic[16], Fn((V _arrowThis312, int _argc304, V b_310, V i_311, V _a308, V _a309, V[] _rest305) => {
InvokeC(t_301, "wait", ref _ic[15], GetIdx(gap_303, (ToNum(i_311) % ToNum(GetC(gap_303, "length", ref _ic[14])))));
if (string.Equals(Typeof(b_310), "function")) {
Call(b_310, V.Undef, t_301);
} else {
V n_313 = default;
V a_314 = default;
{ Tup _t315 = ((b_310.O is JsArray) ? Tup.Of(b_310) : new Tup(b_310)).Listed();
n_313 = _t315.Get(0);
a_314 = _t315.Get(1);
}
InvokeK(BEAT_16, n_313, t_301, a_314);
}
return default;
}, 2, "", true));
return t_301;
return default;
}, 3, "seq", false);
sitdown_20 = Fn((V _self316, int _argc317, V B_323, V P_324, V _a321, V _a322, V[] _rest318) => {
V t_325 = default;
V all_326 = default;
V v_327 = default;
if (_self316.IsNullish) _self316 = GlobalV;
t_325 = Call(TL_11, V.Undef, REST_9);
all_326 = Call(keysOf_15, V.Undef, B_323);
Call(enterMove_21, V.Undef, t_325, B_323, (GetC(P_324, "dn", ref _ic[17]) is var _t328 && Truthy(_t328) ? _t328 : ((V)("hop"))));
if (Truthy(GetC(P_324, "dnX", ref _ic[18]))) {
InvokeC(P_324, "dnX", ref _ic[19], t_325, B_323);
}
v_327 = NewObj(0).V;
InvokeC(all_326, "forEach", ref _ic[20], Fn((V _arrowThis336, int _argc329, V p_335, V _a332, V _a333, V _a334, V[] _rest330) => {
return SetK(v_327, p_335, GetK(B_323, p_335));
}, 1, "", true));
InvokeC(t_325, "to", ref _ic[21], ((V)(140D)), v_327, ((V)("io")));
return InvokeC(t_325, "out", ref _ic[22], NewObj(3).Put("next", ((V)("sit"))).Put("blend", ((V)(220D))).Put("look", (true ? V.True : V.False)).V);
return default;
}, 2, "sitdown", false);
enterMove_21 = Fn((V _self337, int _argc338, V t_344, V B_345, V st_346, V _a343, V[] _rest339) => {
V L_347 = default;
V Q_348 = default;
if (_self337.IsNullish) _self337 = GlobalV;
L_347 = (GetC(B_345, "lift", ref _ic[23]) is var _t349 && Truthy(_t349) ? _t349 : ((V)(0D)));
Q_348 = (GetC(B_345, "sq", ref _ic[24]) is var _t350 && Truthy(_t350) ? _t350 : ((V)(0D)));
if (SEqS(st_346, "float")) {
InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[25], ((V)(260D)), NewObj(3).Put("lift", ((V)(3D))).Put("sq", ((V)((-0.04)))).Put("hap", ((V)(0.4))).V, ((V)("o"))), "to", ref _ic[26], ((V)(900D)), Call(o_10, V.Undef, B_345, NewObj(1).Put("lift", Add(L_347, ((V)(0.6)))).V), ((V)("s"))), "to", ref _ic[27], ((V)(320D)), NewObj(2).Put("lift", L_347).Put("sq", Q_348).V, ((V)("io")));
} else {
if (SEqS(st_346, "flop")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[29], ((V)(200D)), NewObj(2).Put("sq", ((V)(0.1))).Put("tilt", ((V)((-4D)))).V), "to", ref _ic[30], ((V)(260D)), NewObj(4).Put("lift", ((V)(6D))).Put("sq", ((V)((-0.08)))).Put("tilt", ((V)(6D))).Put("open", ((V)(0.4))).V, ((V)("o"))), "to", ref _ic[31], ((V)(220D)), Call(o_10, V.Undef, B_345, NewObj(3).Put("lift", ((V)((ToNum(L_347) - 1D)))).Put("sq", Add(Q_348, ((V)(0.16)))).Put("tilt", ((V)(0D))).V), ((V)("i"))), "to", ref _ic[32], ((V)(200D)), NewObj(2).Put("sq", ((V)((ToNum(Q_348) - 0.03)))).Put("lift", Add(L_347, ((V)(0.6)))).V, ((V)("o"))), "to", ref _ic[33], ((V)(240D)), NewObj(3).Put("sq", Q_348).Put("lift", L_347).Put("open", (GetC(B_345, "open", ref _ic[28]) is var _t351 && Truthy(_t351) ? _t351 : ((V)(0D)))).V, ((V)("io")));
} else {
if (SEqS(st_346, "bounce")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[34], ((V)(160D)), NewObj(1).Put("sq", ((V)(0.14))).V), "to", ref _ic[35], ((V)(240D)), NewObj(2).Put("lift", ((V)(8D))).Put("sq", ((V)((-0.14)))).V, ((V)("o"))), "to", ref _ic[36], ((V)(200D)), Call(o_10, V.Undef, B_345, NewObj(2).Put("lift", L_347).Put("sq", Add(Q_348, ((V)(0.2)))).V), ((V)("i"))), "to", ref _ic[37], ((V)(180D)), NewObj(2).Put("lift", Add(L_347, ((V)(3D)))).Put("sq", ((V)((ToNum(Q_348) - 0.08)))).V, ((V)("o"))), "to", ref _ic[38], ((V)(170D)), NewObj(2).Put("lift", L_347).Put("sq", Add(Q_348, ((V)(0.1)))).V, ((V)("i"))), "to", ref _ic[39], ((V)(160D)), NewObj(2).Put("lift", Add(L_347, ((V)(0.8)))).Put("sq", ((V)((ToNum(Q_348) - 0.02)))).V, ((V)("o"))), "to", ref _ic[40], ((V)(160D)), NewObj(2).Put("lift", L_347).Put("sq", Q_348).V, ((V)("io")));
} else {
if (SEqS(st_346, "spin")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[41], ((V)(160D)), NewObj(1).Put("sq", ((V)(0.12))).V), "to", ref _ic[42], ((V)(380D)), NewObj(5).Put("lift", ((V)(9D))).Put("sq", ((V)((-0.12)))).Put("spin", ((V)(360D))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).V, ((V)("o"))), "to", ref _ic[43], ((V)(220D)), Call(o_10, V.Undef, B_345, NewObj(3).Put("lift", ((V)((ToNum(L_347) - 0.4)))).Put("sq", Add(Q_348, ((V)(0.12)))).Put("spin", ((V)(360D))).V), ((V)("i"))), "to", ref _ic[44], ((V)(200D)), NewObj(1).Put("sq", ((V)((ToNum(Q_348) - 0.02)))).V, ((V)("o"))), "to", ref _ic[45], ((V)(180D)), NewObj(3).Put("sq", Q_348).Put("spin", ((V)(360D))).Put("lift", L_347).V, ((V)("io")));
} else {
if (SEqS(st_346, "climb")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[46], ((V)(220D)), NewObj(4).Put("footL", ((V)(3D))).Put("lift", ((V)(1.5))).Put("tilt", ((V)(2D))).Put("armL", ((V)(30D))).V, ((V)("io"))), "to", ref _ic[47], ((V)(220D)), NewObj(6).Put("footL", ((V)(0D))).Put("footR", ((V)(3D))).Put("lift", ((V)(4D))).Put("tilt", ((V)((-2D)))).Put("armL", ((V)(0D))).Put("armR", ((V)(30D))).V, ((V)("io"))), "to", ref _ic[48], ((V)(200D)), NewObj(5).Put("footR", ((V)(0D))).Put("lift", ((V)(5.5))).Put("tilt", ((V)(0D))).Put("armR", ((V)(0D))).Put("sq", ((V)((-0.04)))).V, ((V)("o"))), "to", ref _ic[49], ((V)(240D)), Call(o_10, V.Undef, B_345, NewObj(2).Put("lift", ((V)((ToNum(L_347) - 0.4)))).Put("sq", Add(Q_348, ((V)(0.1)))).V), ((V)("i"))), "to", ref _ic[50], ((V)(200D)), NewObj(2).Put("sq", Q_348).Put("lift", L_347).V, ((V)("io")));
} else {
if (SEqS(st_346, "slide")) {
InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[51], ((V)(200D)), NewObj(2).Put("sq", ((V)(0.08))).Put("lean", ((V)(2D))).V), "to", ref _ic[52], ((V)(420D)), Call(o_10, V.Undef, B_345, NewObj(3).Put("lift", Add(L_347, ((V)(2D)))).Put("lean", ((V)((-1.5)))).Put("sq", ((V)((ToNum(Q_348) - 0.03)))).V), ((V)("o"))), "to", ref _ic[53], ((V)(300D)), NewObj(3).Put("lift", L_347).Put("lean", ((V)(0D))).Put("sq", Add(Q_348, ((V)(0.05)))).V, ((V)("io"))), "to", ref _ic[54], ((V)(220D)), NewObj(1).Put("sq", Q_348).V, ((V)("io")));
} else {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[55], ((V)(160D)), NewObj(5).Put("sq", ((V)(0.12))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)((-8D)))).Put("armR", ((V)((-8D)))).V, ((V)("io"))), "to", ref _ic[56], ((V)(240D)), NewObj(6).Put("lift", ((V)(7D))).Put("sq", ((V)((-0.12)))).Put("footL", ((V)(2.2))).Put("footR", ((V)(2.2))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).V, ((V)("o"))), "to", ref _ic[57], ((V)(200D)), Call(o_10, V.Undef, B_345, NewObj(2).Put("lift", ((V)((ToNum(L_347) - 0.6)))).Put("sq", Add(Q_348, ((V)(0.12)))).V), ((V)("i"))), "to", ref _ic[58], ((V)(200D)), NewObj(2).Put("sq", ((V)((ToNum(Q_348) - 0.025)))).Put("lift", Add(L_347, ((V)(0.4)))).V, ((V)("o"))), "to", ref _ic[59], ((V)(200D)), NewObj(2).Put("sq", Q_348).Put("lift", L_347).V, ((V)("io")));
}
}
}
}
}
}
return t_344;
return default;
}, 3, "enterMove", false);
exitMove_22 = Fn((V _self352, int _argc353, V t_359, V B_360, V st_361, V _a358, V[] _rest354) => {
V z_362 = default;
if (_self352.IsNullish) _self352 = GlobalV;
z_362 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_360), "forEach", ref _ic[60], Fn((V _arrowThis370, int _argc363, V p_369, V _a366, V _a367, V _a368, V[] _rest364) => {
return SetK(z_362, p_369, (GetK(REST_9, p_369) is var _t371 && Truthy(_t371) ? _t371 : ((V)(0D))));
}, 1, "", true));
if (SEqS(st_361, "float")) {
InvokeC(InvokeC(t_359, "to", ref _ic[63], ((V)(260D)), NewObj(2).Put("lift", Add((GetC(B_360, "lift", ref _ic[61]) is var _t372 && Truthy(_t372) ? _t372 : ((V)(0D))), ((V)(1D)))).Put("sq", Add((GetC(B_360, "sq", ref _ic[62]) is var _t373 && Truthy(_t373) ? _t373 : ((V)(0D))), ((V)(0.04)))).V, ((V)("io"))), "to", ref _ic[64], ((V)(360D)), Call(o_10, V.Undef, z_362, NewObj(2).Put("lift", ((V)(3D))).Put("sq", ((V)((-0.03)))).V), ((V)("o")));
} else {
if (SEqS(st_361, "flop")) {
InvokeC(InvokeC(InvokeC(t_359, "to", ref _ic[66], ((V)(180D)), NewObj(2).Put("sq", Add((GetC(B_360, "sq", ref _ic[65]) is var _t374 && Truthy(_t374) ? _t374 : ((V)(0D))), ((V)(0.06)))).Put("tilt", ((V)(4D))).V, ((V)("io"))), "to", ref _ic[67], ((V)(240D)), Call(o_10, V.Undef, z_362, NewObj(3).Put("lift", ((V)(5D))).Put("sq", ((V)((-0.1)))).Put("tilt", ((V)((-3D)))).V), ((V)("o"))), "to", ref _ic[68], ((V)(200D)), NewObj(3).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).Put("tilt", ((V)(0D))).V, ((V)("i")));
} else {
InvokeC(InvokeC(InvokeC(t_359, "to", ref _ic[70], ((V)(200D)), NewObj(4).Put("sq", Add((GetC(B_360, "sq", ref _ic[69]) is var _t375 && Truthy(_t375) ? _t375 : ((V)(0D))), ((V)(0.05)))).Put("pitch", ((V)((-0.12)))).Put("lean", ((V)(0.8))).Put("sit", ((V)(0.6))).V, ((V)("io"))), "to", ref _ic[71], ((V)(220D)), Call(o_10, V.Undef, z_362, NewObj(6).Put("lift", ((V)(5D))).Put("sq", ((V)((-0.1)))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).V), ((V)("o"))), "to", ref _ic[72], ((V)(200D)), NewObj(6).Put("lift", ((V)(0D))).Put("sq", ((V)(0.09))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).V, ((V)("i")));
}
}
return t_359;
return default;
}, 3, "exitMove", false);
standup_23 = Fn((V _self376, int _argc377, V B_383, V P_384, V _a381, V _a382, V[] _rest378) => {
V t_385 = default;
V st_386 = default;
V z_387 = default;
if (_self376.IsNullish) _self376 = GlobalV;
t_385 = Call(TL_11, V.Undef, B_383);
st_386 = (GetC(P_384, "up", ref _ic[73]) is var _t388 && Truthy(_t388) ? _t388 : ((V)("hop")));
z_387 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_383), "forEach", ref _ic[74], Fn((V _arrowThis396, int _argc389, V p_395, V _a392, V _a393, V _a394, V[] _rest390) => {
return SetK(z_387, p_395, (GetK(REST_9, p_395) is var _t397 && Truthy(_t397) ? _t397 : ((V)(0D))));
}, 1, "", true));
if (SEqS(st_386, "float")) {
InvokeC(InvokeC(t_385, "to", ref _ic[77], ((V)(260D)), NewObj(2).Put("lift", Add((GetC(B_383, "lift", ref _ic[75]) is var _t398 && Truthy(_t398) ? _t398 : ((V)(0D))), ((V)(1D)))).Put("sq", Add((GetC(B_383, "sq", ref _ic[76]) is var _t399 && Truthy(_t399) ? _t399 : ((V)(0D))), ((V)(0.04)))).V, ((V)("io"))), "to", ref _ic[78], ((V)(360D)), Call(o_10, V.Undef, z_387, NewObj(2).Put("lift", ((V)(3D))).Put("sq", ((V)((-0.03)))).V), ((V)("o")));
} else {
if (SEqS(st_386, "flop")) {
InvokeC(InvokeC(InvokeC(t_385, "to", ref _ic[80], ((V)(180D)), NewObj(2).Put("sq", Add((GetC(B_383, "sq", ref _ic[79]) is var _t400 && Truthy(_t400) ? _t400 : ((V)(0D))), ((V)(0.06)))).Put("tilt", ((V)(4D))).V, ((V)("io"))), "to", ref _ic[81], ((V)(240D)), Call(o_10, V.Undef, z_387, NewObj(3).Put("lift", ((V)(5D))).Put("sq", ((V)((-0.1)))).Put("tilt", ((V)((-3D)))).V), ((V)("o"))), "to", ref _ic[82], ((V)(200D)), NewObj(3).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).Put("tilt", ((V)(0D))).V, ((V)("i")));
} else {
InvokeC(InvokeC(InvokeC(t_385, "to", ref _ic[84], ((V)(200D)), NewObj(4).Put("sq", Add((GetC(B_383, "sq", ref _ic[83]) is var _t401 && Truthy(_t401) ? _t401 : ((V)(0D))), ((V)(0.05)))).Put("pitch", ((V)((-0.12)))).Put("lean", ((V)(0.8))).Put("sit", ((V)(0.6))).V, ((V)("io"))), "to", ref _ic[85], ((V)(220D)), Call(o_10, V.Undef, z_387, NewObj(6).Put("lift", ((V)(5D))).Put("sq", ((V)((-0.1)))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).V), ((V)("o"))), "to", ref _ic[86], ((V)(200D)), NewObj(6).Put("lift", ((V)(0D))).Put("sq", ((V)(0.09))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).V, ((V)("i")));
}
}
if (Truthy(GetC(P_384, "upX", ref _ic[87]))) {
InvokeC(P_384, "upX", ref _ic[88], t_385, B_383);
}
InvokeC(t_385, "to", ref _ic[89], ((V)(160D)), NewObj(2).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io")));
return InvokeC(t_385, "out", ref _ic[90], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(160D))).V);
return default;
}, 2, "standup", false);
hold_24 = Fn((V _self402, int _argc403, V B_409, V beats_410, V gaps_411, V extra_412, V[] _rest404) => {
V t_413 = default;
V v_414 = default;
if (_self402.IsNullish) _self402 = GlobalV;
t_413 = Call(TL_11, V.Undef, B_409);
v_414 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_409), "forEach", ref _ic[91], Fn((V _arrowThis422, int _argc415, V p_421, V _a418, V _a419, V _a420, V[] _rest416) => {
return SetK(v_414, p_421, GetK(B_409, p_421));
}, 1, "", true));
InvokeC(t_413, "to", ref _ic[92], ((V)(10D)), v_414);
Call(seq_19, V.Undef, t_413, beats_410, gaps_411);
InvokeC(t_413, "wait", ref _ic[93], ((V)(1400D)));
return InvokeC(t_413, "out", ref _ic[94], Call(o_10, V.Undef, NewObj(3).Put("breathe", ((V)(1D))).Put("look", (true ? V.True : V.False)).Put("blend", ((V)(520D))).V, (extra_412 is var _t423 && Truthy(_t423) ? _t423 : NewObj(0).V)), (true ? V.True : V.False));
return default;
}, 4, "hold", false);
watchHold_33 = Fn((V _self424, int _argc425, V B_431, V P_432, V key_433, V _a430, V[] _rest426) => {
V X_434 = default;
V two_435 = default;
V t_436 = default;
V v_437 = default;
V sig_438 = default;
V win_439 = default;
V bt_440 = default;
V gaps_441 = default;
V st_442 = default;
if (_self424.IsNullish) _self424 = GlobalV;
X_434 = (GetK(WX_29, key_433) is var _t443 && Truthy(_t443) ? _t443 : NewObj(0).V);
two_435 = (Truthy(GetK(LAP_27, key_433)) ? ((V)("lap")) : GetK(TWO_26, key_433));
t_436 = Call(TL_11, V.Undef, B_431);
v_437 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_431), "forEach", ref _ic[95], Fn((V _arrowThis451, int _argc444, V p_450, V _a447, V _a448, V _a449, V[] _rest445) => {
return SetK(v_437, p_450, GetK(B_431, p_450));
}, 1, "", true));
InvokeC(t_436, "to", ref _ic[96], ((V)(10D)), v_437);
sig_438 = InvokeC((GetC(P_432, "f", ref _ic[97]) is var _t460 && Truthy(_t460) ? _t460 : Arr()), "find", ref _ic[98], Fn((V _arrowThis459, int _argc452, V f_458, V _a455, V _a456, V _a457, V[] _rest453) => {
return (string.Equals(Typeof(f_458), "function") ? V.True : V.False);
}, 1, "", true));
win_439 = Arr();
bt_440 = Arr();
gaps_441 = (GetC(P_432, "gap", ref _ic[99]) is var _t461 && Truthy(_t461) ? _t461 : Arr(((V)(1600D)), ((V)(2400D)), ((V)(1900D)), ((V)(2600D)), ((V)(2100D))));
InvokeC((GetC(X_434, "order", ref _ic[107]) is var _t472 && Truthy(_t472) ? _t472 : Arr(((V)("leanin")), ((V)("laugh")), ((V)("popcorn")), ((V)("gasp")), ((V)("sig")), ((V)("clap")), ((V)("popcorn")), ((V)("aww")), ((V)("cheer")))), "forEach", ref _ic[108], Fn((V _arrowThis470, int _argc462, V n_468, V i_469, V _a466, V _a467, V[] _rest463) => {
V a_471 = default;
InvokeC(t_436, "wait", ref _ic[101], GetIdx(gaps_441, (ToNum(i_469) % ToNum(GetC(gaps_441, "length", ref _ic[100])))));
if (SEqS(n_468, "sig")) {
if (Truthy(sig_438)) {
Call(sig_438, V.Undef, t_436);
}
return default;
}
a_471 = GetC(t_436, "t", ref _ic[102]);
InvokeK(WBEAT_30, n_468, t_436, X_434, two_435);
InvokeC(bt_440, "push", ref _ic[104], Arr(n_468, a_471, GetC(t_436, "t", ref _ic[103])));
if (SEqS(n_468, "popcorn")) {
InvokeC(win_439, "push", ref _ic[106], Arr(a_471, GetC(t_436, "t", ref _ic[105])));
}
return default;
}, 2, "", true));
InvokeC(t_436, "wait", ref _ic[109], ((V)(1400D)));
st_442 = InvokeC(t_436, "out", ref _ic[110], NewObj(3).Put("breathe", ((V)(1D))).Put("look", (false ? V.True : V.False)).Put("blend", ((V)(520D))).V, (true ? V.True : V.False));
Set(st_442, "prop", Call(popProp_32, V.Undef, win_439, GetC(st_442, "loop", ref _ic[111]), two_435));
Set(st_442, "beats", bt_440);
return st_442;
return default;
}, 3, "watchHold", false);
snug_34 = Fn((V _self473, int _argc474, V B_480, V P_481, V s_482, V key_483, V[] _rest475) => {
V X_484 = default;
V K_485 = default;
V J_486 = default;
V la_487 = default;
V @short_488 = default;
double rg_489 = 0;
V SB_490 = default;
V t_491 = default;
V v_492 = default;
V NB_493 = default;
V bt_494 = default;
V st_495 = default;
if (_self473.IsNullish) _self473 = GlobalV;
X_484 = (GetK(WX_29, key_483) is var _t496 && Truthy(_t496) ? _t496 : NewObj(0).V);
K_485 = Call(SIDE_14, V.Undef, s_482);
J_486 = Call(SIDE_14, V.Undef, ((V)((-ToNum(s_482)))));
la_487 = ((GetC(P_481, "lpose", ref _ic[112]) is var _t497 && !Truthy(_t497) ? _t497 : GetC(GetC(P_481, "lpose", ref _ic[113]), "armL", ref _ic[114])) is var _t498 && Truthy(_t498) ? _t498 : ((V)(34D)));
@short_488 = (LeN(la_487, 14D) ? V.True : V.False);
rg_489 = (Truthy(GetK(RIGID_28, key_483)) ? 0.45 : 1D);
SB_490 = Call(o_10, V.Undef, B_480, NewObj(8).Put("tilt", Add((GetC(B_480, "tilt", ref _ic[115]) is var _t499 && Truthy(_t499) ? _t499 : ((V)(0D))), ((V)(((ToNum(s_482) * 5D) * rg_489))))).Put("lean", ((V)(((ToNum(s_482) * 2.4) * rg_489)))).Put("x", ((V)((ToNum(s_482) * 1.8)))).Put("htilt", ((V)(((ToNum(s_482) * 11D) * ((rg_489 < 1D) ? 0.6 : 1D))))).Put("close", ((V)(0.5))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.35))).Put("blush", ((V)(0.55))).V, (Truthy(@short_488) ? Call(hand_12, V.Undef, s_482, ((V)(3D)), ((V)(2D))) : Call(hand_12, V.Undef, s_482, ((V)(0D)), ((V)((-3D))))), NewObj(1).PutK(GetC(K_485, "arm", ref _ic[116]), ((V)((Truthy(@short_488) ? 12D : Min(ToNum(la_487), 30D))))).V, Call(hand_12, V.Undef, ((V)((-ToNum(s_482)))), ((V)(7D)), ((V)(4D))), NewObj(1).PutK(GetC(J_486, "arm", ref _ic[117]), ((V)(6D))).V, (GetC(X_484, "snug", ref _ic[118]) is var _t500 && Truthy(_t500) ? _t500 : NewObj(0).V));
t_491 = Call(TL_11, V.Undef, SB_490);
v_492 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, SB_490), "forEach", ref _ic[119], Fn((V _arrowThis508, int _argc501, V p_507, V _a504, V _a505, V _a506, V[] _rest502) => {
return SetK(v_492, p_507, GetK(SB_490, p_507));
}, 1, "", true));
InvokeC(t_491, "to", ref _ic[120], ((V)(10D)), v_492);
NB_493 = NewObj(8).Put("nuzzle", Fn((V _self509, int _argc510, V t_516, V _a513, V _a514, V _a515, V[] _rest511) => {
if (_self509.IsNullish) _self509 = GlobalV;
Invoke(InvokeC(t_516, "to", ref _ic[130], ((V)(300D)), NewObj(1).Put("close", ((V)(0.8))).V), "osc", ((V)(1800D)), ((V)(4D)), Call(o_10, V.Undef, NewObj(3).Put("htilt", Add(GetC(SB_490, "htilt", ref _ic[121]), ((V)((ToNum(s_482) * 6D))))).Put("x", ((V)((ToNum(s_482) * 2.6)))).Put("sq", Add(GetC(SB_490, "sq", ref _ic[122]), ((V)(0.015)))).V, GetC(X_484, "nz", ref _ic[123])), Call(o_10, V.Undef, NewObj(3).Put("htilt", ((V)((ToNum(GetC(SB_490, "htilt", ref _ic[124])) - (ToNum(s_482) * 2D))))).Put("x", ((V)((ToNum(s_482) * 1.5)))).Put("sq", GetC(SB_490, "sq", ref _ic[125])).V, (Truthy(GetC(X_484, "nz", ref _ic[129])) ? Object_fromEntries(InvokeC(Object_keys(GetC(X_484, "nz", ref _ic[127])), "map", ref _ic[128], FnTup((V _arrowThis524, int _argc517, V k_523, V _a520, V _a521, V _a522, V[] _rest518) => {
return new Tup(k_523, ((V)(((-ToNum(GetK(GetC(X_484, "nz", ref _ic[126]), k_523))) * (SEqS(k_523, "wag") ? 1D : 0D)))));
}, 1, "", true))) : NewObj(0).V)), ((V)("s")));
return InvokeC(t_516, "back", ref _ic[131], ((V)(500D)));
return default;
}, 1, "nuzzle", false)).Put("heart", Fn((V _self525, int _argc526, V t_532, V _a529, V _a530, V _a531, V[] _rest527) => {
if (_self525.IsNullish) _self525 = GlobalV;
InvokeC(InvokeC(InvokeC(t_532, "to", ref _ic[132], ((V)(300D)), NewObj(4).Put("blush", ((V)(1D))).Put("sqz", ((V)(0.6))).Put("hap", ((V)(1D))).Put("close", ((V)(0D))).V, ((V)("o"))), "fx", ref _ic[133], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _ic[134], ((V)(900D)));
return InvokeC(t_532, "back", ref _ic[135], ((V)(500D)));
return default;
}, 1, "heart", false)).Put("pat", Fn((V _self533, int _argc534, V t_540, V _a537, V _a538, V _a539, V[] _rest535) => {
if (_self533.IsNullish) _self533 = GlobalV;
Invoke(t_540, "osc", ((V)(1500D)), ((V)(3D)), NewObj(2).PutK(GetC(K_485, "hy", ref _ic[137]), ((V)((ToNum(GetK(SB_490, GetC(K_485, "hy", ref _ic[136]))) - 5D)))).PutK(GetC(K_485, "arm", ref _ic[139]), Add(GetK(SB_490, GetC(K_485, "arm", ref _ic[138])), ((V)(6D)))).V, NewObj(2).PutK(GetC(K_485, "hy", ref _ic[141]), GetK(SB_490, GetC(K_485, "hy", ref _ic[140]))).PutK(GetC(K_485, "arm", ref _ic[143]), GetK(SB_490, GetC(K_485, "arm", ref _ic[142]))).V, ((V)("o")));
return InvokeC(t_540, "back", ref _ic[144], ((V)(400D)));
return default;
}, 1, "pat", false)).Put("squeeze", Fn((V _self541, int _argc542, V t_548, V _a545, V _a546, V _a547, V[] _rest543) => {
if (_self541.IsNullish) _self541 = GlobalV;
InvokeC(InvokeC(t_548, "to", ref _ic[148], ((V)(320D)), NewObj(5).Put("sq", Add(GetC(SB_490, "sq", ref _ic[145]), ((V)(0.06)))).Put("x", ((V)((ToNum(s_482) * 3.2)))).Put("close", ((V)(1D))).Put("hap", ((V)(1D))).PutK(GetC(K_485, "arm", ref _ic[147]), Add(GetK(SB_490, GetC(K_485, "arm", ref _ic[146])), ((V)(10D)))).V, ((V)("o"))), "wait", ref _ic[149], ((V)(700D)));
return InvokeC(t_548, "back", ref _ic[150], ((V)(520D)));
return default;
}, 1, "squeeze", false)).Put("giggle", Fn((V _self549, int _argc550, V t_556, V _a553, V _a554, V _a555, V[] _rest551) => {
if (_self549.IsNullish) _self549 = GlobalV;
InvokeC(BEAT_16, "giggle", ref _ic[151], t_556, ((V)((-ToNum(s_482)))));
return t_556;
return default;
}, 1, "giggle", false)).Put("sigh", Fn((V _self557, int _argc558, V t_564, V _a561, V _a562, V _a563, V[] _rest559) => {
if (_self557.IsNullish) _self557 = GlobalV;
InvokeC(BEAT_16, "sigh", ref _ic[152], t_564);
return t_564;
return default;
}, 1, "sigh", false)).Put("doze", Fn((V _self565, int _argc566, V t_572, V _a569, V _a570, V _a571, V[] _rest567) => {
if (_self565.IsNullish) _self565 = GlobalV;
InvokeC(BEAT_16, "doze", ref _ic[153], t_572);
return t_572;
return default;
}, 1, "doze", false)).Put("ears", Fn((V _self573, int _argc574, V t_580, V _a577, V _a578, V _a579, V[] _rest575) => {
if (_self573.IsNullish) _self573 = GlobalV;
InvokeC(BEAT_16, "ears", ref _ic[154], t_580);
return t_580;
return default;
}, 1, "ears", false)).V;
bt_494 = Arr();
InvokeC((GetC(X_484, "snugOrder", ref _ic[161]) is var _t593 && Truthy(_t593) ? _t593 : Arr(((V)("nuzzle")), ((V)("sigh")), ((V)("heart")), ((V)("pat")), ((V)("doze")), ((V)("ears")), ((V)("squeeze")), ((V)("giggle")))), "forEach", ref _ic[162], Fn((V _arrowThis589, int _argc581, V n_587, V i_588, V _a585, V _a586, V[] _rest582) => {
V g_590 = default;
V a_591 = default;
g_590 = (GetC(P_481, "lgap", ref _ic[155]) is var _t592 && Truthy(_t592) ? _t592 : Arr(((V)(1800D)), ((V)(2600D)), ((V)(2200D)), ((V)(3000D))));
InvokeC(t_491, "wait", ref _ic[157], GetIdx(g_590, (ToNum(i_588) % ToNum(GetC(g_590, "length", ref _ic[156])))));
a_591 = GetC(t_491, "t", ref _ic[158]);
InvokeK(NB_493, n_587, t_491);
InvokeC(bt_494, "push", ref _ic[160], Arr(n_587, a_591, GetC(t_491, "t", ref _ic[159])));
return default;
}, 2, "", true));
InvokeC(t_491, "wait", ref _ic[163], ((V)(1400D)));
st_495 = InvokeC(t_491, "out", ref _ic[164], NewObj(3).Put("breathe", ((V)(1D))).Put("look", (false ? V.True : V.False)).Put("blend", ((V)(620D))).V, (true ? V.True : V.False));
Set(st_495, "beats", bt_494);
return st_495;
return default;
}, 4, "snug", false);
build_36 = Fn((V _self594, int _argc595, V key_601, V P_602, V _a599, V _a600, V[] _rest596) => {
V B_603 = default;
V LB_604 = default;
V fid_605 = default;
V lf_606 = default;
V S_607 = default;
V dl_608 = default;
V WB_609 = default;
V nm_610 = default;
V dw_611 = default;
if (_self594.IsNullish) _self594 = GlobalV;
P_602 = (P_602 is var _t612 && Truthy(_t612) ? _t612 : NewObj(0).V);
B_603 = Call(o_10, V.Undef, SIT0_17, (GetC(P_602, "pose", ref _ic[165]) is var _t613 && Truthy(_t613) ? _t613 : NewObj(0).V));
LB_604 = Call(o_10, V.Undef, B_603, LNG0_18, (GetC(P_602, "lpose", ref _ic[166]) is var _t614 && Truthy(_t614) ? _t614 : NewObj(0).V));
fid_605 = (GetC(P_602, "f", ref _ic[167]) is var _t615 && Truthy(_t615) ? _t615 : Arr(((V)("look")), ((V)("swing")), ((V)("pat")), ((V)("yawn"))));
lf_606 = (GetC(P_602, "lf", ref _ic[168]) is var _t616 && Truthy(_t616) ? _t616 : Arr(((V)("sigh")), ((V)("stretch")), ((V)("doze")), ((V)("belly"))));
S_607 = NewObj(0).V;
SetK(S_607, ((V)((Truthy(key_601) ? JsStrBuf.Begin().S("sitdown@").V(key_601).End() : "sitdown"))), Call(sitdown_20, V.Undef, B_603, P_602));
SetK(S_607, ((V)((Truthy(key_601) ? JsStrBuf.Begin().S("sit@").V(key_601).End() : "sit"))), Call(hold_24, V.Undef, B_603, fid_605, (GetC(P_602, "gap", ref _ic[169]) is var _t617 && Truthy(_t617) ? _t617 : Arr(((V)(1600D)), ((V)(2400D)), ((V)(1900D)), ((V)(2600D)), ((V)(2100D))))));
SetK(S_607, ((V)((Truthy(key_601) ? JsStrBuf.Begin().S("standup@").V(key_601).End() : "standup"))), Call(standup_23, V.Undef, B_603, P_602));
SetK(S_607, ((V)((Truthy(key_601) ? JsStrBuf.Begin().S("lounge@").V(key_601).End() : "lounge"))), Call(hold_24, V.Undef, LB_604, lf_606, (GetC(P_602, "lgap", ref _ic[170]) is var _t618 && Truthy(_t618) ? _t618 : Arr(((V)(1800D)), ((V)(2600D)), ((V)(2200D)), ((V)(3000D))))));
dl_608 = Call(sitdown_20, V.Undef, LB_604, Call(o_10, V.Undef, P_602, NewObj(1).Put("dnX", (GetC(P_602, "ldnX", ref _ic[171]) is var _t619 && Truthy(_t619) ? _t619 : GetC(P_602, "dnX", ref _ic[172]))).V));
Set(dl_608, "next", ((V)("lounge")));
SetK(S_607, ((V)((Truthy(key_601) ? JsStrBuf.Begin().S("sitdown_lounge@").V(key_601).End() : "sitdown_lounge"))), dl_608);
WB_609 = Call(o_10, V.Undef, B_603, NewObj(1).Put("pitch", ((V)((ToNum((GetC(B_603, "pitch", ref _ic[173]) is var _t620 && Truthy(_t620) ? _t620 : ((V)(0D)))) - 0.03)))).V, (GetC(P_602, "wpose", ref _ic[174]) is var _t621 && Truthy(_t621) ? _t621 : NewObj(0).V));
nm_610 = Fn((V _arrowThis629, int _argc622, V n_628, V _a625, V _a626, V _a627, V[] _rest623) => {
return (Truthy(key_601) ? ((V)(JsStrBuf.Begin().V(n_628).S("@").V(key_601).End())) : n_628);
}, 1, "", true);
SetK(S_607, Call(nm_610, V.Undef, ((V)("watch"))), Call(watchHold_33, V.Undef, WB_609, P_602, key_601));
dw_611 = Call(sitdown_20, V.Undef, WB_609, P_602);
Set(dw_611, "next", ((V)("watch")));
SetK(S_607, Call(nm_610, V.Undef, ((V)("sitdown_watch"))), dw_611);
SetK(S_607, Call(nm_610, V.Undef, ((V)("snuggleL"))), Call(snug_34, V.Undef, B_603, P_602, ((V)((-1D))), key_601));
SetK(S_607, Call(nm_610, V.Undef, ((V)("snuggleR"))), Call(snug_34, V.Undef, B_603, P_602, ((V)(1D)), key_601));
InvokeC(R_8, "add", ref _ic[175], S_607);
Set(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic[176]) is var _t630 && Truthy(_t630) ? _t630 : NewObj(0).V), S_607));
if (Truthy(key_601)) {
SetK(PROF_35, key_601, P_602);
}
return default;
}, 2, "build", false);
quilt_46 = Fn((V _self631, int _argc632, V I_638, V P_639, V W_640, V qk_641, V[] _rest633) => {
V ok_642 = default;
V hx_643 = default;
double a_644 = 0;
Tup ux_645 = default;
Tup uy_646 = default;
V L_647 = default;
V Rr_648 = default;
V sp_649 = default;
double hw_650 = 0;
double mx_651 = 0;
double my_652 = 0;
V M_653 = default;
double mz_654 = 0;
V tg_655 = default;
double y1_656 = 0;
double y0_657 = 0;
V col_658 = default;
V dk_659 = default;
V lt_660 = default;
double hh_661 = 0;
double w2_662 = 0;
V top_663 = default;
V body_664 = default;
JsStrBuf h_665 = null;
if (_self631.IsNullish) _self631 = GlobalV;
ok_642 = Fn((V _arrowThis673, int _argc666, V p_672, V _a669, V _a670, V _a671, V[] _rest667) => {
return ((p_672 is var _t674 && !Truthy(_t674) ? _t674 : (IsFiniteV(GetIdx(p_672, 0D)) ? V.True : V.False)) is var _t675 && !Truthy(_t675) ? _t675 : (IsFiniteV(GetIdx(p_672, 1D)) ? V.True : V.False));
}, 1, "", true);
hx_643 = (GetC(I_638, "hq", ref _ic[177]) is var _t676 && Truthy(_t676) ? _t676 : NewObj(0).V);
a_644 = ((ToNum((GetC(P_639, "tilt", ref _ic[178]) is var _t677 && Truthy(_t677) ? _t677 : ((V)(0D)))) * System.Math.PI) / 180D);
ux_645 = new Tup(((V)(FdLibm.Cos(a_644))), ((V)(FdLibm.Sin(a_644))));
uy_646 = new Tup(((V)((-FdLibm.Sin(a_644)))), ((V)(FdLibm.Cos(a_644))));
L_647 = GetC(W_640, "sideL", ref _ic[179]);
Rr_648 = GetC(W_640, "sideR", ref _ic[180]);
if ((!(Truthy(Call(ok_642, V.Undef, L_647))) || !(Truthy(Call(ok_642, V.Undef, Rr_648))))) {
V fl_678 = default;
V fr_679 = default;
V c_680 = default;
double hs_681 = 0;
fl_678 = GetC(W_640, "footL", ref _ic[181]);
fr_679 = GetC(W_640, "footR", ref _ic[182]);
c_680 = (Truthy((Call(ok_642, V.Undef, fl_678) is var _t682 && !Truthy(_t682) ? _t682 : Call(ok_642, V.Undef, fr_679))) ? Arr(((V)(((ToNum(Add(GetIdx(fl_678, 0D), GetIdx(fr_679, 0D))) / 2D) - (ToNum(uy_646.Get(0)) * 11D)))), ((V)(((ToNum(Add(GetIdx(fl_678, 1D), GetIdx(fr_679, 1D))) / 2D) - (ToNum(uy_646.Get(1)) * 11D))))) : (Truthy(Call(ok_642, V.Undef, GetC(W_640, "belly", ref _ic[186]))) ? GetC(W_640, "belly", ref _ic[183]) : (Truthy(Call(ok_642, V.Undef, GetC(W_640, "body", ref _ic[185]))) ? GetC(W_640, "body", ref _ic[184]) : V.Null)));
if (!(Truthy(c_680))) {
return ((V)(""));
}
hs_681 = (Truthy((Call(ok_642, V.Undef, fl_678) is var _t683 && !Truthy(_t683) ? _t683 : Call(ok_642, V.Undef, fr_679))) ? Max(((Hypot((ToNum(GetIdx(fr_679, 0D)) - ToNum(GetIdx(fl_678, 0D))), (ToNum(GetIdx(fr_679, 1D)) - ToNum(GetIdx(fl_678, 1D)))) * 1.15) + 9D), 18D) : 20D);
L_647 = Arr(((V)((ToNum(GetIdx(c_680, 0D)) - (ToNum(ux_645.Get(0)) * hs_681)))), ((V)((ToNum(GetIdx(c_680, 1D)) - (ToNum(ux_645.Get(1)) * hs_681)))));
Rr_648 = Arr(Add(GetIdx(c_680, 0D), ((V)((ToNum(ux_645.Get(0)) * hs_681)))), Add(GetIdx(c_680, 1D), ((V)((ToNum(ux_645.Get(1)) * hs_681)))));
}
sp_649 = (((V)(Hypot((ToNum(GetIdx(Rr_648, 0D)) - ToNum(GetIdx(L_647, 0D))), (ToNum(GetIdx(Rr_648, 1D)) - ToNum(GetIdx(L_647, 1D)))))) is var _t684 && Truthy(_t684) ? _t684 : ((V)(30D)));
Set(I_638, "_qs", ((V)(Max(ToNum((GetC(I_638, "_qs", ref _ic[187]) is var _t685 && Truthy(_t685) ? _t685 : ((V)(0D)))), ToNum(sp_649)))));
hw_650 = Min(((ToNum(GetC(I_638, "_qs", ref _ic[188])) * 0.56) + 4D), 40D);
mx_651 = (ToNum(Add(GetIdx(L_647, 0D), GetIdx(Rr_648, 0D))) / 2D);
my_652 = (ToNum(Add(GetIdx(L_647, 1D), GetIdx(Rr_648, 1D))) / 2D);
M_653 = GetC(W_640, "mouth", ref _ic[189]);
mz_654 = (Truthy(Call(ok_642, V.Undef, M_653)) ? (((ToNum(GetIdx(M_653, 0D)) - mx_651) * ToNum(uy_646.Get(0))) + ((ToNum(GetIdx(M_653, 1D)) - my_652) * ToNum(uy_646.Get(1)))) : (-16D));
tg_655 = Add(((V)(H686((mz_654 + 6.5), (-24D), 2D))), (GetC(I_638, "_qy", ref _ic[190]) is var _t690 && Truthy(_t690) ? _t690 : ((V)(0D))));
Set(I_638, "_qt", (GetC(I_638, "_qt", ref _ic[193]).IsNullish ? tg_655 : Add(GetC(I_638, "_qt", ref _ic[191]), ((V)(((ToNum(tg_655) - ToNum(GetC(I_638, "_qt", ref _ic[192]))) * 0.12))))));
y1_656 = 17D;
y0_657 = (y1_656 - ((y1_656 - ToNum(GetC(I_638, "_qt", ref _ic[194]))) * ToNum(Call(cl_39, V.Undef, qk_641, ((V)(0D)), ((V)(1D))))));
if (((y1_656 - y0_657) < 1.2)) {
return ((V)(""));
}
col_658 = (GetC(hx_643, "quilt", ref _ic[195]) is var _t691 && Truthy(_t691) ? _t691 : ((V)("#7f9fd0")));
dk_659 = Call(shade_42, V.Undef, col_658, ((V)(0.7)));
lt_660 = Call(shade_42, V.Undef, col_658, ((V)(1.35)));
hh_661 = (y1_656 - y0_657);
w2_662 = (hw_650 / 2D);
top_663 = ((V)(JsStrBuf.Begin().S("M").N(H692((-hw_650))).S(" ").N(H692(y0_657)).S("Q").N(H692((-w2_662))).S(" ").N(H692((y0_657 - 1.6))).S(" 0 ").N(H692((y0_657 - 0.4))).S("Q").N(H692(w2_662)).S(" ").N(H692((y0_657 - 1.6))).S(" ").N(H692(hw_650)).S(" ").N(H692(y0_657)).End()));
body_664 = ((V)(JsStrBuf.Begin().V(top_663).S("L").N(H692((hw_650 + 1.5))).S(" ").N(H692((y1_656 - 3D))).S("Q").N(H692((hw_650 + 1.5))).S(" ").N(H692((y1_656 + 1D))).S(" ").N(H692((hw_650 - 3D))).S(" ").N(H692((y1_656 + 1D))).S("L").N(H692(((-hw_650) + 3D))).S(" ").N(H692((y1_656 + 1D))).S("Q").N(H692(((-hw_650) - 1.5))).S(" ").N(H692((y1_656 + 1D))).S(" ").N(H692(((-hw_650) - 1.5))).S(" ").N(H692((y1_656 - 3D))).S("Z").End()));
h_665 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"matrix(").N(H692(ToNum(ux_645.Get(0)))).S(" ").N(H692(ToNum(ux_645.Get(1)))).S(" ").N(H692(ToNum(uy_646.Get(0)))).S(" ").N(H692(ToNum(uy_646.Get(1)))).S(" ").N(H692(mx_651)).S(" ").N(H692(my_652)).S(")\">").V(Call(pa_44, V.Undef, body_664, col_658, dk_659, ((V)(0.7)))).End());
h_665.S("<ellipse cx=\"").N(H692(((-hw_650) * 0.38))).S("\" cy=\"").N(H692((y0_657 + (hh_661 * 0.34)))).S("\" rx=\"").N(H692((hw_650 * 0.42))).S("\" ry=\"").N(H692((hh_661 * 0.22))).S("\" fill=\"").V(lt_660).S("\" opacity=\"0.45\"/>");
h_665.V(InvokeC(Call(pa_44, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(H692(((-hw_650) - 1.5))).S(" ").N(H692((y1_656 - 3D))).S("Q0 ").N(H692((y1_656 - 5.5))).S(" ").N(H692((hw_650 + 1.5))).S(" ").N(H692((y1_656 - 3D))).S("Q").N(H692((hw_650 + 1.5))).S(" ").N(H692((y1_656 + 1D))).S(" ").N(H692((hw_650 - 3D))).S(" ").N(H692((y1_656 + 1D))).S("L").N(H692(((-hw_650) + 3D))).S(" ").N(H692((y1_656 + 1D))).S("Q").N(H692(((-hw_650) - 1.5))).S(" ").N(H692((y1_656 + 1D))).S(" ").N(H692(((-hw_650) - 1.5))).S(" ").N(H692((y1_656 - 3D))).S("Z").End())), dk_659), "replace", ref _ic[196], ((V)("/>")), ((V)(" opacity=\"0.35\"/>"))));
if ((hh_661 > 7D)) {
double ym_694 = 0;
ym_694 = H692((y0_657 + (hh_661 * 0.55)));
h_665.S("<path d=\"M").N(H692(((-hw_650) / 3D))).S(" ").N(H692((y0_657 + 3.4))).S("V").N(H692((y1_656 - 0.6))).S("M").N(H692((hw_650 / 3D))).S(" ").N(H692((y0_657 + 3.4))).S("V").N(H692((y1_656 - 0.6))).S("M").N(H692(((-hw_650) + 1D))).S(" ").N(ym_694).S("H").N(H692((hw_650 - 1D))).S("\" stroke=\"").V(dk_659).S("\" stroke-width=\"0.45\" stroke-dasharray=\"1.2 1\" opacity=\"0.7\" fill=\"none\"/>");
}
h_665.V(Call(pa_44, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(H692(((-hw_650) - 0.8))).S(" ").N(H692((y0_657 - 0.2))).S("Q").N(H692((-w2_662))).S(" ").N(H692((y0_657 - 1.8))).S(" 0 ").N(H692((y0_657 - 0.6))).S("Q").N(H692(w2_662)).S(" ").N(H692((y0_657 - 1.8))).S(" ").N(H692((hw_650 + 0.8))).S(" ").N(H692((y0_657 - 0.2))).S("L").N(H692((hw_650 + 0.6))).S(" ").N(H692((y0_657 + 2.6))).S("Q").N(H692(w2_662)).S(" ").N(H692((y0_657 + 1.4))).S(" 0 ").N(H692((y0_657 + 2.2))).S("Q").N(H692((-w2_662))).S(" ").N(H692((y0_657 + 1.4))).S(" ").N(H692(((-hw_650) - 0.6))).S(" ").N(H692((y0_657 + 2.6))).S("Z").End())), ((V)("#fffaf1")), ((V)("#d6cbb8")), ((V)(0.45))));
h_665.V(Call(pa_44, V.Undef, ((V)(JsStrBuf.Begin().S("M").N(H692(((-hw_650) * 0.7))).S(" ").N(H692((y0_657 + 0.4))).S("Q").N(H692((-w2_662))).S(" ").N(H692((y0_657 - 0.6))).S(" ").N(H692(((-hw_650) * 0.2))).S(" ").N(H692((y0_657 - 0.1))).End())), V.Null, ((V)("#ffffff")), ((V)(0.6))));
return ((V)(string.Concat(h_665.Str, "</g>")));
return default;
}, 4, "quilt", false);
sleepFx_47 = Fn((V _self695, int _argc696, V icon_702, V zc_703, V qy_704, V _a701, V[] _rest697) => {
V IC_705 = default;
if (_self695.IsNullish) _self695 = GlobalV;
IC_705 = (GetK(ICON_45, icon_702) is var _t706 && Truthy(_t706) ? _t706 : GetC(ICON_45, "star", ref _ic[197]));
return Fn((V _arrowThis715, int _argc707, V I_713, V tt_714, V _a711, V _a712, V[] _rest708) => {
V P_716 = default;
V W_717 = default;
JsStrBuf h_718 = null;
V qk_719 = default;
V H_720 = default;
V zz_721 = default;
V dm_722 = default;
P_716 = (GetC(I_713, "lastP", ref _ic[198]) is var _t723 && Truthy(_t723) ? _t723 : NewObj(0).V);
W_717 = (GetC(I_713, "W", ref _ic[199]) is var _t724 && Truthy(_t724) ? _t724 : NewObj(0).V);
h_718 = JsStrBuf.Local("");
Set(I_713, "_qy", (qy_704 is var _t725 && Truthy(_t725) ? _t725 : ((V)(0D))));
qk_719 = (GetC(P_716, "qk", ref _ic[200]) is var _t726 && Truthy(_t726) ? _t726 : ((V)(0D)));
if (GtN(qk_719, 0.02)) {
h_718.V(Call(quilt_46, V.Undef, I_713, P_716, W_717, qk_719));
}
H_720 = (GetC(W_717, "head", ref _ic[201]) is var _t727 && Truthy(_t727) ? _t727 : GetC(I_713, "topW", ref _ic[202]));
if (((!(Truthy(H_720)) || !(IsFiniteV(GetIdx(H_720, 0D)))) || !(IsFiniteV(GetIdx(H_720, 1D))))) {
return ((V)(h_718.Str));
}
zz_721 = (GetC(P_716, "zz", ref _ic[203]) is var _t728 && Truthy(_t728) ? _t728 : ((V)(0D)));
if (GtN(zz_721, 0.03)) {
{
double i_729 = 0;
i_729 = 0D;
while (true) {
if (!((i_729 < 3D))) break;
double u_731 = 0;
double big_732 = 0;
V x_733 = default;
double y_734 = 0;
u_731 = (((ToNum(tt_714) / 2600D) + (i_729 / 3D)) % 1D);
big_732 = H686((ToNum(zz_721) - 1D), 0D, 1D);
x_733 = Add(Add(Add(GetIdx(H_720, 0D), ((V)(11D))), ((V)((u_731 * 13D)))), ((V)((FdLibm.Sin((u_731 * TAU_37)) * 2D))));
y_734 = ((ToNum(Add(GetIdx(H_720, 1D), ((V)(3D)))) - (u_731 * 21D)) - (big_732 * 2D));
h_718.S("<text x=\"").N(H692(ToNum(x_733))).S("\" y=\"").N(H692(y_734)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H692(((4.5 + (u_731 * 4.8)) * (1D + (big_732 * 0.55))))).S("\" fill=\"").V((zc_703 is var _t735 && Truthy(_t735) ? _t735 : ((V)("#8f3cf2")))).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H692((FdLibm.Sin((System.Math.PI * u_731)) * ToNum(Call(cl_39, V.Undef, zz_721, ((V)(0D)), ((V)(1D))))))).S("\">").S(((big_732 > 0.4) ? "Z" : "z")).S("</text>");
i_729++;
}
}
}
dm_722 = Call(cl_39, V.Undef, (GetC(P_716, "drm", ref _ic[205]) is var _t737 && Truthy(_t737) ? _t737 : ((V)(0D))), ((V)(0D)), ((V)(1D)));
if (GtN(dm_722, 0.02)) {
double s_738 = 0;
double bx_739 = 0;
double by_740 = 0;
s_738 = (0.55 + (0.45 * ToNum(dm_722)));
bx_739 = (ToNum(GetIdx(H_720, 0D)) - 15D);
by_740 = ((ToNum(GetIdx(H_720, 1D)) - 13D) + (FdLibm.Sin((ToNum(tt_714) / 700D)) * 1.2));
h_718.S("<g opacity=\"").N(H692(ToNum(dm_722))).S("\">").V(Call(ci_43, V.Undef, ((V)(H692((ToNum(GetIdx(H_720, 0D)) - 5D)))), ((V)(H692((ToNum(GetIdx(H_720, 1D)) - 2D)))), ((V)(1.1)), ((V)("#ffffff")), ((V)("#b9a6e0")))).V(Call(ci_43, V.Undef, ((V)(H692((ToNum(GetIdx(H_720, 0D)) - 9D)))), ((V)(H692((ToNum(GetIdx(H_720, 1D)) - 6.5)))), ((V)(1.7)), ((V)("#ffffff")), ((V)("#b9a6e0")))).S("<g transform=\"translate(").N(H692(bx_739)).S(" ").N(H692(by_740)).S(") scale(").N(H692(s_738)).S(")\"><circle r=\"8\" fill=\"#ffffff\" stroke=\"#b9a6e0\" stroke-width=\"0.7\"/><circle cx=\"-3\" cy=\"-4\" r=\"2.2\" fill=\"#f2ecff\"/><g transform=\"scale(1.05) rotate(").N(H692((FdLibm.Sin((ToNum(tt_714) / 520D)) * 8D))).S(")\">").V(IC_705).S("</g></g></g>");
}
return ((V)(h_718.Str));
return default;
}, 2, "", true);
return default;
}, 3, "sleepFx", false);
sleepHold_50 = Fn((V _self741, int _argc742, V LB_748, V X_749, V kind_750, V fx_751, V[] _rest743) => {
V t_752 = default;
V v_753 = default;
V bt_754 = default;
V g_755 = default;
V st_756 = default;
if (_self741.IsNullish) _self741 = GlobalV;
t_752 = Call(TL_11, V.Undef, LB_748);
v_753 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, LB_748), "forEach", ref _ic[206], Fn((V _arrowThis764, int _argc757, V p_763, V _a760, V _a761, V _a762, V[] _rest758) => {
return SetK(v_753, p_763, GetK(LB_748, p_763));
}, 1, "", true));
InvokeC(t_752, "to", ref _ic[207], ((V)(10D)), v_753);
bt_754 = Arr();
g_755 = (GetC(X_749, "gap", ref _ic[208]) is var _t765 && Truthy(_t765) ? _t765 : Arr(((V)(2200D)), ((V)(3000D)), ((V)(2600D)), ((V)(3400D))));
InvokeC((GetK(X_749, ((V)(JsStrBuf.Begin().V(kind_750).S("Ord").End()))) is var _t779 && Truthy(_t779) ? _t779 : GetK(SORD_49, kind_750)), "forEach", ref _ic[216], Fn((V _arrowThis774, int _argc766, V b_772, V i_773, V _a770, V _a771, V[] _rest767) => {
V n_775 = default;
V a_776 = default;
V a0_777 = default;
InvokeC(t_752, "wait", ref _ic[210], GetIdx(g_755, (ToNum(i_773) % ToNum(GetC(g_755, "length", ref _ic[209])))));
{ Tup _t778 = ((b_772.O is JsArray) ? Tup.Of(b_772) : new Tup(b_772)).Listed();
n_775 = _t778.Get(0);
a_776 = _t778.Get(1);
}
a0_777 = GetC(t_752, "t", ref _ic[211]);
if (SEqS(n_775, "sig")) {
if (!(Truthy(GetC(X_749, "s", ref _ic[212])))) {
return default;
}
InvokeC(X_749, "s", ref _ic[213], t_752);
} else {
InvokeK(ZB_48, n_775, t_752, a_776, X_749);
}
InvokeC(bt_754, "push", ref _ic[215], Arr(n_775, a0_777, GetC(t_752, "t", ref _ic[214])));
return default;
}, 2, "", true));
InvokeC(t_752, "wait", ref _ic[217], ((V)(1600D)));
st_756 = InvokeC(t_752, "out", ref _ic[218], NewObj(5).Put("breathe", ((V)(0.6))).Put("look", (false ? V.True : V.False)).Put("blend", ((V)(650D))).Put("noBlink", (true ? V.True : V.False)).Put("fx", fx_751).V, (true ? V.True : V.False));
Set(st_756, "beats", bt_754);
return st_756;
return default;
}, 4, "sleepHold", false);
bedIn_51 = Fn((V _self780, int _argc781, V B_787, V LB_788, V P_789, V X_790, V[] _rest782) => {
V t_793 = default;
V dn_794 = default;
V v_795 = default;
V v2_796 = default;
V kind_791 = default;
V fx_792 = default;
if (_self780.IsNullish) _self780 = GlobalV;
kind_791 = (_argc781 > 4 ? _rest782[0] : V.Undef);
fx_792 = (_argc781 > 5 ? _rest782[1] : V.Undef);
t_793 = Call(TL_11, V.Undef, REST_9);
dn_794 = (GetC(X_790, "dn", ref _ic[219]) is var _t798 && Truthy(_t798) ? _t798 : (SEqS(kind_791, "bean") ? ((V)((SEqS(GetC(P_789, "dn", ref _ic[220]), "float") ? "float" : "flop"))) : (GetC(P_789, "dn", ref _ic[221]) is var _t797 && Truthy(_t797) ? _t797 : ((V)("hop")))));
Call(enterMove_21, V.Undef, t_793, B_787, dn_794);
if (Truthy(GetC(P_789, "dnX", ref _ic[222]))) {
InvokeC(P_789, "dnX", ref _ic[223], t_793, B_787);
}
v_795 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_787), "forEach", ref _ic[224], Fn((V _arrowThis806, int _argc799, V p_805, V _a802, V _a803, V _a804, V[] _rest800) => {
return SetK(v_795, p_805, GetK(B_787, p_805));
}, 1, "", true));
InvokeC(t_793, "to", ref _ic[225], ((V)(140D)), v_795, ((V)("io")));
if (SEqS(kind_791, "bean")) {
InvokeC(InvokeC(t_793, "to", ref _ic[230], ((V)(240D)), NewObj(2).Put("sq", Add(GetC(B_787, "sq", ref _ic[228]), ((V)(0.2)))).Put("lift", ((V)((ToNum(GetC(B_787, "lift", ref _ic[229])) - 2.4)))).V, ((V)("i"))), "to", ref _ic[231], ((V)(320D)), NewObj(2).Put("sq", Add(GetC(B_787, "sq", ref _ic[226]), ((V)(0.07)))).Put("lift", ((V)((ToNum(GetC(B_787, "lift", ref _ic[227])) - 1.2)))).V, ((V)("o")));
InvokeC(InvokeC(t_793, "to", ref _ic[236], ((V)(700D)), NewObj(4).Put("spin", ((V)(180D))).Put("footL", Add((GetC(B_787, "footL", ref _ic[234]) is var _t809 && Truthy(_t809) ? _t809 : ((V)(0D))), ((V)(1.6)))).Put("footR", (GetC(B_787, "footR", ref _ic[235]) is var _t810 && Truthy(_t810) ? _t810 : ((V)(0D)))).Put("x", ((V)(0.8))).V, ((V)("io"))), "to", ref _ic[237], ((V)(700D)), NewObj(4).Put("spin", ((V)(360D))).Put("footL", (GetC(B_787, "footL", ref _ic[232]) is var _t807 && Truthy(_t807) ? _t807 : ((V)(0D)))).Put("footR", Add((GetC(B_787, "footR", ref _ic[233]) is var _t808 && Truthy(_t808) ? _t808 : ((V)(0D))), ((V)(1.6)))).Put("x", ((V)(0D))).V, ((V)("io")));
InvokeC(InvokeC(InvokeC(t_793, "to", ref _ic[239], ((V)(1000D)), Call(o_10, V.Undef, LB_788, NewObj(4).Put("spin", ((V)(360D))).Put("close", ((V)(0.6))).Put("zz", ((V)(0D))).Put("smile", ((V)(0.6))).V), ((V)("s"))), "to", ref _ic[240], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V), "to", ref _ic[241], ((V)(900D)), NewObj(3).Put("close", ((V)(1D))).Put("zz", ((V)(1D))).Put("smile", GetC(LB_788, "smile", ref _ic[238])).V, ((V)("s")));
} else {
InvokeC(Invoke(InvokeC(t_793, "to", ref _ic[248], ((V)(300D)), NewObj(3).Put("lx", ((V)((-0.5)))).Put("ly", ((V)(0.6))).Put("turn", ((V)((-0.2)))).V, ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), NewObj(3).Put("hLy", Add((GetC(B_787, "hLy", ref _ic[244]) is var _t813 && Truthy(_t813) ? _t813 : ((V)(0D))), ((V)(6D)))).Put("armL", ((V)(16D))).Put("sq", Add(GetC(B_787, "sq", ref _ic[245]), ((V)(0.015)))).V, NewObj(3).Put("hLy", Add((GetC(B_787, "hLy", ref _ic[246]) is var _t814 && Truthy(_t814) ? _t814 : ((V)(0D))), ((V)(2D)))).Put("armL", ((V)(10D))).Put("sq", GetC(B_787, "sq", ref _ic[247])).V, ((V)("o"))), "to", ref _ic[249], ((V)(300D)), NewObj(5).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("turn", ((V)(0D))).Put("hLy", (GetC(B_787, "hLy", ref _ic[242]) is var _t811 && Truthy(_t811) ? _t811 : ((V)(0D)))).Put("armL", (GetC(B_787, "armL", ref _ic[243]) is var _t812 && Truthy(_t812) ? _t812 : ((V)(0D)))).V, ((V)("io")));
InvokeC(InvokeC(InvokeC(t_793, "to", ref _ic[252], ((V)(900D)), Call(o_10, V.Undef, LB_788, NewObj(5).Put("qk", ((V)(0D))).Put("zz", ((V)(0D))).Put("drm", ((V)(0D))).Put("close", ((V)(0.3))).Put("smile", ((V)(0.5))).V), ((V)("s"))), "to", ref _ic[253], ((V)(260D)), NewObj(1).Put("sq", Add(GetC(LB_788, "sq", ref _ic[251]), ((V)(0.06)))).V, ((V)("o"))), "to", ref _ic[254], ((V)(320D)), NewObj(1).Put("sq", GetC(LB_788, "sq", ref _ic[250])).V, ((V)("io")));
if (SEqS(kind_791, "bed")) {
InvokeC(InvokeC(InvokeC(InvokeC(t_793, "to", ref _ic[261], ((V)(320D)), NewObj(5).Put("hLy", ((V)(9D))).Put("hRy", ((V)(9D))).Put("armL", ((V)((-2D)))).Put("armR", ((V)((-2D)))).Put("ly", ((V)(0.7))).V, ((V)("io"))), "to", ref _ic[262], ((V)(900D)), NewObj(6).Put("hLy", GetC(LB_788, "hLy", ref _ic[257])).Put("hRy", GetC(LB_788, "hRy", ref _ic[258])).Put("armL", GetC(LB_788, "armL", ref _ic[259])).Put("armR", GetC(LB_788, "armR", ref _ic[260])).Put("qk", ((V)(1D))).Put("ly", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[263], ((V)(240D)), NewObj(2).Put("sq", Add(GetC(LB_788, "sq", ref _ic[256]), ((V)(0.05)))).Put("smile", ((V)(0.8))).V, ((V)("o"))), "to", ref _ic[264], ((V)(400D)), NewObj(1).Put("sq", GetC(LB_788, "sq", ref _ic[255])).V, ((V)("io")));
} else {
Invoke(t_793, "osc", ((V)(900D)), ((V)(2D)), NewObj(2).Put("x", ((V)(0.8))).Put("tilt", Add(GetC(LB_788, "tilt", ref _ic[265]), ((V)(2D)))).V, NewObj(2).Put("x", ((V)((-0.8)))).Put("tilt", ((V)((ToNum(GetC(LB_788, "tilt", ref _ic[266])) - 2D)))).V, ((V)("s")));
}
InvokeC(InvokeC(InvokeC(t_793, "to", ref _ic[268], ((V)(700D)), NewObj(1).Put("close", ((V)(0.75))).V, ((V)("s"))), "to", ref _ic[269], ((V)(260D)), NewObj(1).Put("close", ((V)(0.45))).V), "to", ref _ic[270], ((V)(1000D)), NewObj(3).Put("close", ((V)(1D))).Put("zz", ((V)(1D))).Put("smile", GetC(LB_788, "smile", ref _ic[267])).V, ((V)("s")));
}
v2_796 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, LB_788), "forEach", ref _ic[271], Fn((V _arrowThis822, int _argc815, V p_821, V _a818, V _a819, V _a820, V[] _rest816) => {
return SetK(v2_796, p_821, GetK(LB_788, p_821));
}, 1, "", true));
InvokeC(t_793, "to", ref _ic[272], ((V)(220D)), v2_796, ((V)("io")));
return InvokeC(t_793, "out", ref _ic[273], NewObj(3).Put("next", kind_791).Put("blend", ((V)(220D))).Put("fx", fx_792).V);
return default;
}, 6, "bedIn", false);
wakeUp_52 = Fn((V _self823, int _argc824, V LB_830, V SB_831, V P_832, V X_833, V[] _rest825) => {
V t_836 = default;
V up_837 = default;
V W_838 = default;
V rs_839 = default;
V kind_834 = default;
V fx_835 = default;
if (_self823.IsNullish) _self823 = GlobalV;
kind_834 = (_argc824 > 4 ? _rest825[0] : V.Undef);
fx_835 = (_argc824 > 5 ? _rest825[1] : V.Undef);
t_836 = Call(TL_11, V.Undef, LB_830);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_836, "wait", ref _ic[274], ((V)(120D))), "to", ref _ic[275], ((V)(200D)), NewObj(3).Put("close", ((V)(0.5))).Put("zz", ((V)(0D))).Put("drm", ((V)(0D))).V), "to", ref _ic[276], ((V)(220D)), NewObj(1).Put("close", ((V)(1D))).V), "wait", ref _ic[277], ((V)(160D))), "to", ref _ic[278], ((V)(180D)), NewObj(2).Put("close", ((V)(0.25))).Put("wide", ((V)(0.2))).V);
up_837 = NewObj(16).Put("pitch", (GetC(SB_831, "pitch", ref _ic[279]) is var _t840 && Truthy(_t840) ? _t840 : ((V)(0D)))).Put("sq", (GetC(SB_831, "sq", ref _ic[280]) is var _t841 && Truthy(_t841) ? _t841 : ((V)(0D)))).Put("lift", (GetC(SB_831, "lift", ref _ic[281]) is var _t842 && Truthy(_t842) ? _t842 : ((V)(0D)))).Put("tilt", ((V)(0D))).Put("htilt", ((V)(0D))).Put("turn", ((V)(0D))).Put("curl", (GetC(SB_831, "curl", ref _ic[282]) is var _t843 && Truthy(_t843) ? _t843 : ((V)(0D)))).Put("lean", ((V)(0D))).Put("x", ((V)(0D))).Put("footL", (GetC(SB_831, "footL", ref _ic[283]) is var _t844 && Truthy(_t844) ? _t844 : ((V)(0D)))).Put("footR", (GetC(SB_831, "footR", ref _ic[284]) is var _t845 && Truthy(_t845) ? _t845 : ((V)(0D)))).Put("qk", ((V)((SEqS(kind_834, "bed") ? 0.55 : 0D)))).Put("close", ((V)(0.2))).Put("smile", ((V)(0.3))).Put("mw", ((V)(1D))).Put("winkL", ((V)(0D))).V;
InvokeC(t_836, "to", ref _ic[285], ((V)(650D)), up_837, ((V)("io")));
W_838 = Call(o_10, V.Undef, NewObj(13).Put("armL", ((V)(165D))).Put("armR", ((V)(165D))).Put("hLy", ((V)((-5D)))).Put("hRy", ((V)((-5D)))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("sq", ((V)((ToNum((GetC(SB_831, "sq", ref _ic[286]) is var _t846 && Truthy(_t846) ? _t846 : ((V)(0D)))) - 0.08)))).Put("close", ((V)(0.9))).Put("open", ((V)(0.9))).Put("mw", ((V)(0.8))).Put("tongue", ((V)(0.18))).Put("pitch", Add((GetC(SB_831, "pitch", ref _ic[287]) is var _t847 && Truthy(_t847) ? _t847 : ((V)(0D))), ((V)(0.3)))).Put("wide", ((V)(0D))).V, (GetC(X_833, "wk", ref _ic[288]) is var _t848 && Truthy(_t848) ? _t848 : NewObj(0).V));
InvokeC(t_836, "to", ref _ic[289], ((V)(700D)), W_838, ((V)("io")));
if (Truthy(GetC(X_833, "wfx", ref _ic[290]))) {
InvokeSpread(t_836, "fx", new ArrBuilder().Spread(GetC(X_833, "wfx", ref _ic[291])).V);
}
Invoke(t_836, "osc", ((V)(560D)), ((V)(2D)), NewObj(1).Put("tilt", ((V)(1.6))).V, NewObj(1).Put("tilt", ((V)((-1.6)))).V, ((V)("s")));
rs_839 = NewObj(13).Put("armL", (GetC(SB_831, "armL", ref _ic[292]) is var _t849 && Truthy(_t849) ? _t849 : ((V)(0D)))).Put("armR", (GetC(SB_831, "armR", ref _ic[293]) is var _t850 && Truthy(_t850) ? _t850 : ((V)(0D)))).Put("hLy", (GetC(SB_831, "hLy", ref _ic[294]) is var _t851 && Truthy(_t851) ? _t851 : ((V)(0D)))).Put("hRy", (GetC(SB_831, "hRy", ref _ic[295]) is var _t852 && Truthy(_t852) ? _t852 : ((V)(0D)))).Put("hLx", (GetC(SB_831, "hLx", ref _ic[296]) is var _t853 && Truthy(_t853) ? _t853 : ((V)(0D)))).Put("hRx", (GetC(SB_831, "hRx", ref _ic[297]) is var _t854 && Truthy(_t854) ? _t854 : ((V)(0D)))).Put("sq", (GetC(SB_831, "sq", ref _ic[298]) is var _t855 && Truthy(_t855) ? _t855 : ((V)(0D)))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("tongue", ((V)(0D))).Put("pitch", (GetC(SB_831, "pitch", ref _ic[299]) is var _t856 && Truthy(_t856) ? _t856 : ((V)(0D)))).Put("close", ((V)(0.4))).Put("tilt", ((V)(0D))).V;
InvokeC(Call(keysOf_15, V.Undef, (GetC(X_833, "wk", ref _ic[300]) is var _t866 && Truthy(_t866) ? _t866 : NewObj(0).V)), "forEach", ref _ic[301], Fn((V _arrowThis864, int _argc857, V p_863, V _a860, V _a861, V _a862, V[] _rest858) => {
if (GetK(rs_839, p_863).IsNullish) {
SetK(rs_839, p_863, (!GetK(SB_831, p_863).IsNullish ? GetK(SB_831, p_863) : (GetK(REST_9, p_863) is var _t865 && Truthy(_t865) ? _t865 : ((V)(0D)))));
}
return default;
}, 1, "", true));
InvokeC(InvokeC(t_836, "to", ref _ic[302], ((V)(520D)), rs_839, ((V)("io"))), "e", ref _ic[303], ((V)("blink")));
InvokeC(InvokeC(Invoke(InvokeC(t_836, "to", ref _ic[310], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-15D)))), NewObj(3).Put("armL", ((V)(36D))).Put("armR", ((V)(36D))).Put("close", ((V)(1D))).V), ((V)("io"))), "osc", ((V)(720D)), ((V)(3D)), NewObj(4).Put("hLx", ((V)(11D))).Put("hRx", ((V)((-11D)))).Put("hLy", ((V)((-14D)))).Put("hRy", ((V)((-14D)))).V, NewObj(4).Put("hLx", ((V)(8D))).Put("hRx", ((V)((-8D)))).Put("hLy", ((V)((-16D)))).Put("hRy", ((V)((-16D)))).V, ((V)("s"))), "to", ref _ic[311], ((V)(360D)), NewObj(7).Put("hLx", (GetC(SB_831, "hLx", ref _ic[304]) is var _t867 && Truthy(_t867) ? _t867 : ((V)(0D)))).Put("hRx", (GetC(SB_831, "hRx", ref _ic[305]) is var _t868 && Truthy(_t868) ? _t868 : ((V)(0D)))).Put("hLy", (GetC(SB_831, "hLy", ref _ic[306]) is var _t869 && Truthy(_t869) ? _t869 : ((V)(0D)))).Put("hRy", (GetC(SB_831, "hRy", ref _ic[307]) is var _t870 && Truthy(_t870) ? _t870 : ((V)(0D)))).Put("armL", (GetC(SB_831, "armL", ref _ic[308]) is var _t871 && Truthy(_t871) ? _t871 : ((V)(0D)))).Put("armR", (GetC(SB_831, "armR", ref _ic[309]) is var _t872 && Truthy(_t872) ? _t872 : ((V)(0D)))).Put("close", ((V)(0D))).V, ((V)("io"))), "e", ref _ic[312], ((V)("blink2")));
InvokeC(InvokeC(t_836, "to", ref _ic[313], ((V)(240D)), NewObj(2).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V, ((V)("o"))), "wait", ref _ic[314], ((V)(160D)));
return InvokeC(t_836, "out", ref _ic[315], NewObj(3).Put("next", ((V)(JsStrBuf.Begin().V(kind_834).S("out").End()))).Put("blend", ((V)(320D))).Put("fx", fx_835).V);
return default;
}, 6, "wakeUp", false);
bedOut_53 = Fn((V _self873, int _argc874, V SB_880, V P_881, V X_882, V kind_883, V[] _rest875) => {
V B_885 = default;
V t_886 = default;
V fL_887 = default;
V fR_888 = default;
V hop_889 = default;
V st_890 = default;
V fx_884 = default;
if (_self873.IsNullish) _self873 = GlobalV;
fx_884 = (_argc874 > 4 ? _rest875[0] : V.Undef);
B_885 = Call(o_10, V.Undef, SB_880, NewObj(3).Put("qk", ((V)((SEqS(kind_883, "bed") ? 0.55 : 0D)))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V);
t_886 = Call(TL_11, V.Undef, B_885);
fL_887 = (GetC(SB_880, "footL", ref _ic[316]) is var _t891 && Truthy(_t891) ? _t891 : ((V)(0D)));
fR_888 = (GetC(SB_880, "footR", ref _ic[317]) is var _t892 && Truthy(_t892) ? _t892 : ((V)(0D)));
if (SEqS(kind_883, "bed")) {
InvokeC(InvokeC(Invoke(t_886, "osc", ((V)(660D)), ((V)(3D)), NewObj(3).Put("footL", Add(fL_887, ((V)(3D)))).Put("footR", fR_888).Put("qk", ((V)(0.42))).V, NewObj(3).Put("footL", fL_887).Put("footR", Add(fR_888, ((V)(3D)))).Put("qk", ((V)(0.32))).V, ((V)("o"))), "to", ref _ic[318], ((V)(240D)), NewObj(4).Put("qk", ((V)(0D))).Put("footL", Add(fL_887, ((V)(3.6)))).Put("footR", Add(fR_888, ((V)(3.6)))).Put("open", ((V)(0.3))).V, ((V)("o"))), "to", ref _ic[319], ((V)(220D)), NewObj(3).Put("footL", fL_887).Put("footR", fR_888).Put("open", ((V)(0D))).V);
} else {
if (SEqS(kind_883, "bean")) {
InvokeC(Invoke(InvokeC(t_886, "to", ref _ic[324], ((V)(300D)), NewObj(2).Put("sq", Add((GetC(SB_880, "sq", ref _ic[322]) is var _t895 && Truthy(_t895) ? _t895 : ((V)(0D))), ((V)(0.12)))).Put("lift", ((V)((ToNum((GetC(SB_880, "lift", ref _ic[323]) is var _t896 && Truthy(_t896) ? _t896 : ((V)(0D)))) - 1D)))).V, ((V)("io"))), "osc", ((V)(640D)), ((V)(3D)), NewObj(2).Put("x", ((V)(1D))).Put("tilt", ((V)(3D))).V, NewObj(2).Put("x", ((V)((-1D)))).Put("tilt", ((V)((-3D)))).V, ((V)("s"))), "to", ref _ic[325], ((V)(200D)), NewObj(4).Put("x", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", (GetC(SB_880, "sq", ref _ic[320]) is var _t893 && Truthy(_t893) ? _t893 : ((V)(0D)))).Put("lift", (GetC(SB_880, "lift", ref _ic[321]) is var _t894 && Truthy(_t894) ? _t894 : ((V)(0D)))).V, ((V)("io")));
} else {
Invoke(t_886, "osc", ((V)(600D)), ((V)(2D)), NewObj(1).Put("x", ((V)(0.8))).V, NewObj(1).Put("x", ((V)((-0.8)))).V, ((V)("s")));
}
}
hop_889 = GetC(t_886, "t", ref _ic[326]);
Call(exitMove_22, V.Undef, t_886, B_885, (GetC(P_881, "up", ref _ic[327]) is var _t897 && Truthy(_t897) ? _t897 : ((V)("hop"))));
InvokeC(t_886, "to", ref _ic[328], ((V)(160D)), NewObj(2).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io")));
st_890 = InvokeC(t_886, "out", ref _ic[329], NewObj(3).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).Put("fx", fx_884).V);
Set(st_890, "hop", hop_889);
return st_890;
return default;
}, 5, "bedOut", false);
bedBuild_55 = Fn((V _self898, int _argc899, V key_905, V X_906, V _a903, V _a904, V[] _rest900) => {
V P_907 = default;
V SB_908 = default;
V nm_909 = default;
V fx_910 = default;
V fl_911 = default;
V sea_912 = default;
V adj_913 = default;
V LB_914 = default;
V LN_915 = default;
V CB_916 = default;
V S_917 = default;
if (_self898.IsNullish) _self898 = GlobalV;
X_906 = (X_906 is var _t918 && Truthy(_t918) ? _t918 : NewObj(0).V);
P_907 = (GetK(PROF_35, key_905) is var _t919 && Truthy(_t919) ? _t919 : NewObj(0).V);
SB_908 = Call(o_10, V.Undef, SIT0_17, (GetC(P_907, "pose", ref _ic[330]) is var _t920 && Truthy(_t920) ? _t920 : NewObj(0).V));
nm_909 = Fn((V _arrowThis928, int _argc921, V n_927, V _a924, V _a925, V _a926, V[] _rest922) => {
return (Truthy(key_905) ? ((V)(JsStrBuf.Begin().V(n_927).S("@").V(key_905).End())) : n_927);
}, 1, "", true);
fx_910 = Call(sleepFx_47, V.Undef, GetC(X_906, "dr", ref _ic[331]), GetC(X_906, "zc", ref _ic[332]), GetC(X_906, "qy", ref _ic[333]));
fl_911 = (SEqS(GetC(P_907, "dn", ref _ic[334]), "float") ? V.True : V.False);
sea_912 = ((SEqS(GetC(P_907, "dn", ref _ic[335]), "flop") && SEqN(GetC((GetC(P_907, "pose", ref _ic[336]) is var _t929 && Truthy(_t929) ? _t929 : NewObj(0).V), "sit", ref _ic[337]), 0D)) ? V.True : V.False);
adj_913 = (Truthy(fl_911) ? NewObj(2).Put("sit", ((V)(0D))).Put("lift", ((V)(1.2))).V : (Truthy(sea_912) ? NewObj(4).Put("sit", ((V)(0D))).Put("pitch", ((V)((-0.1)))).Put("htilt", ((V)(4D))).Put("lift", ((V)((-1.6)))).V : NewObj(0).V));
LB_914 = Call(o_10, V.Undef, SB_908, LIE0_40, adj_913, (GetC(X_906, "lp", ref _ic[338]) is var _t930 && Truthy(_t930) ? _t930 : NewObj(0).V));
LN_915 = Call(o_10, V.Undef, LB_914, NewObj(1).Put("qk", ((V)(0D))).V, (GetC(X_906, "np", ref _ic[339]) is var _t931 && Truthy(_t931) ? _t931 : NewObj(0).V));
CB_916 = Call(o_10, V.Undef, SB_908, CURL0_41, (Truthy(fl_911) ? NewObj(2).Put("sit", ((V)(0D))).Put("lift", ((V)(0.4))).V : NewObj(0).V), (GetC(X_906, "bp", ref _ic[340]) is var _t932 && Truthy(_t932) ? _t932 : NewObj(0).V));
S_917 = NewObj(0).V;
InvokeC(Arr(Arr(((V)("bed")), LB_914), Arr(((V)("lie")), LN_915), Arr(((V)("bean")), CB_916)), "forEach", ref _ic[341], Fn((V _arrowThis944, int _argc933, V _a935, V _a936, V _a937, V _a938, V[] _rest934) => {
V k_941 = default;
V @base_943 = default;
{ V _t939 = ListOf(_a935);
{ V _t940 = GetIdx(_t939, 0D);
k_941 = _t940; }
{ V _t942 = GetIdx(_t939, 1D);
@base_943 = _t942; }
}
SetK(S_917, Call(nm_909, V.Undef, ((V)(JsStrBuf.Begin().V(k_941).S("in").End()))), Call(bedIn_51, V.Undef, SB_908, @base_943, P_907, X_906, k_941, fx_910));
SetK(S_917, Call(nm_909, V.Undef, k_941), Call(sleepHold_50, V.Undef, @base_943, X_906, k_941, fx_910));
SetK(S_917, Call(nm_909, V.Undef, ((V)(JsStrBuf.Begin().V(k_941).S("wake").End()))), Call(wakeUp_52, V.Undef, @base_943, SB_908, P_907, X_906, k_941, fx_910));
SetK(S_917, Call(nm_909, V.Undef, ((V)(JsStrBuf.Begin().V(k_941).S("out").End()))), Call(bedOut_53, V.Undef, SB_908, P_907, X_906, k_941, fx_910));
return default;
}, 1, "", true));
InvokeC(R_8, "add", ref _ic[342], S_917);
Set(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic[343]) is var _t945 && Truthy(_t945) ? _t945 : NewObj(0).V), S_917));
if (Truthy(key_905)) {
SetK(BED_54, key_905, X_906);
}
return default;
}, 2, "bedBuild", false);
stroke_60 = Fn((V _self946, int _argc947, V t_953, V d_954, V B_955, V sw_956, V[] _rest948) => {
double n_958 = 0;
double h_959 = 0;
V L_960 = default;
V Q_961 = default;
V xa_962 = default;
V xb_963 = default;
V X_957 = default;
if (_self946.IsNullish) _self946 = GlobalV;
X_957 = (_argc947 > 4 ? _rest948[0] : V.Undef);
n_958 = Max(1D, Round((ToNum(d_954) / (SEqS(sw_956, "glide") ? 1400D : (SEqS(sw_956, "float") ? 1600D : (SEqS(sw_956, "bob") ? 1300D : 900D))))));
h_959 = ((ToNum(d_954) / n_958) / 2D);
L_960 = (GetC(B_955, "lift", ref _ic[344]) is var _t964 && Truthy(_t964) ? _t964 : ((V)(0D)));
Q_961 = (GetC(B_955, "sq", ref _ic[345]) is var _t965 && Truthy(_t965) ? _t965 : ((V)(0D)));
xa_962 = (GetC(X_957, "ka", ref _ic[346]) is var _t966 && Truthy(_t966) ? _t966 : NewObj(0).V);
xb_963 = (GetC(X_957, "kb", ref _ic[347]) is var _t967 && Truthy(_t967) ? _t967 : NewObj(0).V);
{
double i_968 = 0;
i_968 = 0D;
while (true) {
if (!((i_968 < n_958))) break;
if (SEqS(sw_956, "glide")) {
InvokeC(InvokeC(t_953, "to", ref _ic[350], ((V)(h_959)), Call(o_10, V.Undef, NewObj(5).Put("wag", ((V)(18D))).Put("tilt", ((V)(1.6))).Put("x", ((V)(0.6))).Put("lift", Add(L_960, ((V)(0.6)))).Put("htilt", ((V)((-1.5)))).V, GetC(X_957, "sa", ref _ic[349])), ((V)("s"))), "to", ref _ic[351], ((V)(h_959)), Call(o_10, V.Undef, NewObj(5).Put("wag", ((V)((-18D)))).Put("tilt", ((V)((-1.6)))).Put("x", ((V)((-0.6)))).Put("lift", ((V)((ToNum(L_960) - 0.3)))).Put("htilt", ((V)(1.5))).V, GetC(X_957, "sb", ref _ic[348])), ((V)("s")));
} else {
if (SEqS(sw_956, "float")) {
InvokeC(InvokeC(t_953, "to", ref _ic[358], ((V)(h_959)), Call(o_10, V.Undef, NewObj(5).Put("lift", Add(L_960, ((V)(1.6)))).Put("sq", ((V)((ToNum(Q_961) - 0.03)))).Put("tilt", ((V)(2D))).Put("armL", Add((GetC(B_955, "armL", ref _ic[355]) is var _t972 && Truthy(_t972) ? _t972 : ((V)(0D))), ((V)(14D)))).Put("armR", ((V)((ToNum((GetC(B_955, "armR", ref _ic[356]) is var _t973 && Truthy(_t973) ? _t973 : ((V)(0D)))) - 6D)))).V, GetC(X_957, "sa", ref _ic[357])), ((V)("s"))), "to", ref _ic[359], ((V)(h_959)), Call(o_10, V.Undef, NewObj(5).Put("lift", ((V)((ToNum(L_960) - 0.4)))).Put("sq", Add(Q_961, ((V)(0.03)))).Put("tilt", ((V)((-2D)))).Put("armL", ((V)((ToNum((GetC(B_955, "armL", ref _ic[352]) is var _t970 && Truthy(_t970) ? _t970 : ((V)(0D)))) - 6D)))).Put("armR", Add((GetC(B_955, "armR", ref _ic[353]) is var _t971 && Truthy(_t971) ? _t971 : ((V)(0D))), ((V)(14D)))).V, GetC(X_957, "sb", ref _ic[354])), ((V)("s")));
} else {
if (SEqS(sw_956, "bob")) {
InvokeC(InvokeC(t_953, "to", ref _ic[362], ((V)(h_959)), Call(o_10, V.Undef, NewObj(4).Put("lift", Add(L_960, ((V)(1.3)))).Put("sq", ((V)((ToNum(Q_961) - 0.04)))).Put("turn", ((V)(0.14))).Put("tilt", ((V)(1.5))).V, GetC(X_957, "sa", ref _ic[361])), ((V)("s"))), "to", ref _ic[363], ((V)(h_959)), Call(o_10, V.Undef, NewObj(4).Put("lift", ((V)((ToNum(L_960) - 0.5)))).Put("sq", Add(Q_961, ((V)(0.04)))).Put("turn", ((V)((-0.14)))).Put("tilt", ((V)((-1.5)))).V, GetC(X_957, "sb", ref _ic[360])), ((V)("s")));
} else {
InvokeC(InvokeC(t_953, "to", ref _ic[370], ((V)(h_959)), Call(o_10, V.Undef, NewObj(8).Put("armL", Add((GetC(B_955, "armL", ref _ic[367]) is var _t976 && Truthy(_t976) ? _t976 : ((V)(0D))), ((V)(26D)))).Put("armR", ((V)((ToNum((GetC(B_955, "armR", ref _ic[368]) is var _t977 && Truthy(_t977) ? _t977 : ((V)(0D)))) - 16D)))).Put("tilt", ((V)(2.6))).Put("x", ((V)(0.5))).Put("lift", Add(L_960, ((V)(0.8)))).Put("htilt", ((V)((-2.2)))).Put("footL", ((V)(1.4))).Put("footR", ((V)(0D))).V, GetC(X_957, "sa", ref _ic[369])), ((V)("s"))), "to", ref _ic[371], ((V)(h_959)), Call(o_10, V.Undef, NewObj(8).Put("armL", ((V)((ToNum((GetC(B_955, "armL", ref _ic[364]) is var _t974 && Truthy(_t974) ? _t974 : ((V)(0D)))) - 16D)))).Put("armR", Add((GetC(B_955, "armR", ref _ic[365]) is var _t975 && Truthy(_t975) ? _t975 : ((V)(0D))), ((V)(26D)))).Put("tilt", ((V)((-2.6)))).Put("x", ((V)((-0.5)))).Put("lift", ((V)((ToNum(L_960) - 0.3)))).Put("htilt", ((V)(2.2))).Put("footL", ((V)(0D))).Put("footR", ((V)(1.4))).V, GetC(X_957, "sb", ref _ic[366])), ((V)("s")));
}
}
}
if (NumTruthy((i_968 % 2D))) {
InvokeC(t_953, "fx", ref _ic[372], ((V)("drop")), ((V)((((i_968 % 4D) == 1D) ? "sideL" : "sideR"))), ((V)(2D)));
}
i_968++;
}
}
return InvokeC(t_953, "back", ref _ic[373], ((V)(260D)), Arr(((V)("armL")), ((V)("armR")), ((V)("tilt")), ((V)("x")), ((V)("lift")), ((V)("htilt")), ((V)("footL")), ((V)("footR")), ((V)("wag")), ((V)("sq")), ((V)("turn"))));
return default;
}, 5, "stroke", false);
shakeDry_61 = Fn((V _self978, int _argc979, V t_985, V X_986, V _a983, V _a984, V[] _rest980) => {
V k_987 = default;
V A_988 = default;
V Bv_989 = default;
V z_990 = default;
if (_self978.IsNullish) _self978 = GlobalV;
k_987 = (GetC(X_986, "k", ref _ic[374]) is var _t991 && Truthy(_t991) ? _t991 : NewObj(0).V);
A_988 = Call(o_10, V.Undef, NewObj(8).Put("x", ((V)(1.7))).Put("tilt", ((V)(8D))).Put("htilt", ((V)((-7D)))).Put("earL", ((V)((-14D)))).Put("earR", ((V)(12D))).Put("sq", ((V)(0.03))).Put("close", ((V)(0.7))).Put("open", ((V)(0.2))).V, GetC(k_987, "a", ref _ic[375]));
Bv_989 = Call(o_10, V.Undef, NewObj(8).Put("x", ((V)((-1.7)))).Put("tilt", ((V)((-8D)))).Put("htilt", ((V)(7D))).Put("earL", ((V)(12D))).Put("earR", ((V)((-14D)))).Put("sq", ((V)((-0.02)))).Put("close", ((V)(0.7))).Put("open", ((V)(0.2))).V, GetC(k_987, "b", ref _ic[376]));
InvokeC(t_985, "to", ref _ic[377], ((V)(220D)), NewObj(4).Put("sq", ((V)(0.08))).Put("close", ((V)(0.5))).Put("wet", ((V)(1D))).Put("lift", ((V)(0D))).V, ((V)("io")));
{
double j_992 = 0;
j_992 = 0D;
while (true) {
if (!((j_992 < 3D))) break;
Invoke(t_985, "osc", ((V)(340D)), ((V)(3D)), A_988, Bv_989, ((V)("l")));
InvokeC(InvokeC(t_985, "fx", ref _ic[378], ((V)("splash")), ((V)(((j_992 == 1D) ? "head" : "body"))), ((V)(((j_992 == 1D) ? 5D : 7D)))), "fx", ref _ic[379], ((V)("drop")), ((V)((NumTruthy((j_992 % 2D)) ? "sideL" : "sideR"))), ((V)(4D)));
j_992++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_985, "to", ref _ic[381], ((V)(160D)), NewObj(6).Put("x", ((V)(0D))).Put("tilt", ((V)(0D))).Put("htilt", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wet", ((V)(0.2))).V, ((V)("io"))), "to", ref _ic[382], ((V)(220D)), Call(o_10, V.Undef, NewObj(8).Put("sq", ((V)((-0.09)))).Put("lift", ((V)(2D))).Put("wide", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.35))).Put("close", ((V)(0D))).Put("wet", ((V)(0D))).V, GetC(k_987, "f", ref _ic[380])), ((V)("o"))), "to", ref _ic[383], ((V)(240D)), NewObj(2).Put("sq", ((V)(0.03))).Put("lift", ((V)(0D))).V, ((V)("i"))), "e", ref _ic[384], ((V)("blink2")));
z_990 = NewObj(7).Put("wide", ((V)(0D))).Put("hap", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("close", ((V)(0D))).V;
InvokeC(Object_keys(Call(o_10, V.Undef, GetC(k_987, "a", ref _ic[385]), GetC(k_987, "f", ref _ic[386]))), "forEach", ref _ic[387], Fn((V _arrowThis1001, int _argc994, V p_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
return SetK(z_990, p_1000, (GetK(REST_9, p_1000) is var _t1002 && Truthy(_t1002) ? _t1002 : ((V)(0D))));
}, 1, "", true));
return InvokeC(t_985, "to", ref _ic[388], ((V)(320D)), z_990, ((V)("io")));
return default;
}, 2, "shakeDry", false);
wHold_66 = Fn((V _self1003, int _argc1004, V B_1010, V X_1011, V kind_1012, V sw_1013, V[] _rest1005) => {
V t_1014 = default;
V v_1015 = default;
V bt_1016 = default;
V g_1017 = default;
V L_1018 = default;
V BK_1019 = default;
V sig_1020 = default;
V st_1021 = default;
if (_self1003.IsNullish) _self1003 = GlobalV;
t_1014 = Call(TL_11, V.Undef, B_1010);
v_1015 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1010), "forEach", ref _ic[389], Fn((V _arrowThis1029, int _argc1022, V p_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
return SetK(v_1015, p_1028, GetK(B_1010, p_1028));
}, 1, "", true));
InvokeC(t_1014, "to", ref _ic[390], ((V)(10D)), v_1015);
bt_1016 = Arr();
g_1017 = (GetC(X_1011, "gap", ref _ic[391]) is var _t1030 && Truthy(_t1030) ? _t1030 : (SEqS(kind_1012, "swim") ? Arr(((V)(1800D)), ((V)(2400D)), ((V)(2000D)), ((V)(2600D))) : Arr(((V)(1700D)), ((V)(2300D)), ((V)(1900D)), ((V)(2500D)))));
L_1018 = (GetK(X_1011, ((V)(JsStrBuf.Begin().V(kind_1012).S("Ord").End()))) is var _t1031 && Truthy(_t1031) ? _t1031 : GetK(WORD_65, kind_1012));
BK_1019 = (SEqS(kind_1012, "tub") ? TB_62 : (SEqS(kind_1012, "shower") ? SB0_63 : WB0_64));
sig_1020 = (SEqS(kind_1012, "swim") ? (GetC(X_1011, "ws", ref _ic[392]) is var _t1032 && Truthy(_t1032) ? _t1032 : GetC(X_1011, "s", ref _ic[393])) : (SEqS(kind_1012, "shower") ? (GetC(X_1011, "ss", ref _ic[394]) is var _t1033 && Truthy(_t1033) ? _t1033 : GetC(X_1011, "s", ref _ic[395])) : GetC(X_1011, "s", ref _ic[396])));
InvokeC(L_1018, "forEach", ref _ic[403], Fn((V _arrowThis1042, int _argc1034, V n_1040, V i_1041, V _a1038, V _a1039, V[] _rest1035) => {
V a_1043 = default;
if (SEqS(kind_1012, "swim")) {
Call(stroke_60, V.Undef, t_1014, GetIdx(g_1017, (ToNum(i_1041) % ToNum(GetC(g_1017, "length", ref _ic[397])))), B_1010, sw_1013, X_1011);
} else {
InvokeC(t_1014, "wait", ref _ic[399], GetIdx(g_1017, (ToNum(i_1041) % ToNum(GetC(g_1017, "length", ref _ic[398])))));
}
a_1043 = GetC(t_1014, "t", ref _ic[400]);
if (SEqS(n_1040, "sig")) {
if (!(Truthy(sig_1020))) {
return default;
}
Call(sig_1020, V.Undef, t_1014);
} else {
InvokeK(BK_1019, n_1040, t_1014);
}
InvokeC(bt_1016, "push", ref _ic[402], Arr(n_1040, a_1043, GetC(t_1014, "t", ref _ic[401])));
return default;
}, 2, "", true));
if (SEqS(kind_1012, "swim")) {
Call(stroke_60, V.Undef, t_1014, ((V)(1600D)), B_1010, sw_1013, X_1011);
} else {
InvokeC(t_1014, "wait", ref _ic[404], ((V)(1400D)));
}
st_1021 = InvokeC(t_1014, "out", ref _ic[405], NewObj(3).Put("breathe", ((V)((SEqS(kind_1012, "swim") ? 0.4 : 0.8)))).Put("look", (!SEqS(kind_1012, "shower") ? V.True : V.False)).Put("blend", ((V)(520D))).V, (true ? V.True : V.False));
Set(st_1021, "beats", bt_1016);
return st_1021;
return default;
}, 4, "wHold", false);
tubIn_67 = Fn((V _self1044, int _argc1045, V B_1051, V P_1052, V X_1053, V _a1050, V[] _rest1046) => {
V t_1054 = default;
V fl_1055 = default;
V v_1056 = default;
if (_self1044.IsNullish) _self1044 = GlobalV;
t_1054 = Call(TL_11, V.Undef, REST_9);
fl_1055 = (SEqS(GetC(P_1052, "dn", ref _ic[406]), "float") ? V.True : V.False);
if (Truthy(fl_1055)) {
InvokeC(InvokeC(t_1054, "to", ref _ic[407], ((V)(300D)), NewObj(3).Put("lift", ((V)(6D))).Put("sq", ((V)((-0.04)))).Put("hap", ((V)(0.4))).V, ((V)("o"))), "to", ref _ic[408], ((V)(500D)), NewObj(3).Put("lift", ((V)(9D))).Put("wd", ((V)(0.25))).Put("fm", ((V)(1D))).V, ((V)("s")));
} else {
InvokeC(InvokeC(InvokeC(t_1054, "to", ref _ic[409], ((V)(160D)), NewObj(3).Put("sq", ((V)(0.12))).Put("armL", ((V)((-8D)))).Put("armR", ((V)((-8D)))).V, ((V)("io"))), "to", ref _ic[410], ((V)(260D)), NewObj(7).Put("lift", ((V)(9D))).Put("sq", ((V)((-0.12)))).Put("footL", ((V)(2.4))).Put("footR", ((V)(2.4))).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).Put("open", ((V)(0.3))).V, ((V)("o"))), "to", ref _ic[411], ((V)(10D)), NewObj(2).Put("wd", ((V)(0.25))).Put("fm", ((V)(1D))).V);
}
InvokeC(InvokeC(InvokeC(InvokeC(t_1054, "to", ref _ic[412], ((V)(230D)), NewObj(8).Put("lift", ((V)(0D))).Put("sq", ((V)(0.14))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("sit", ((V)(1D))).Put("wd", ((V)(0.45))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).V, ((V)("i"))), "fx", ref _ic[413], ((V)("splash")), ((V)("belly")), ((V)(9D))), "fx", ref _ic[414], ((V)("drop")), ((V)("sideL")), ((V)(3D))), "fx", ref _ic[415], ((V)("drop")), ((V)("sideR")), ((V)(3D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1054, "to", ref _ic[417], ((V)(220D)), NewObj(3).Put("sq", ((V)(0.02))).Put("wide", ((V)(0.6))).Put("open", ((V)(0.4))).V, ((V)("o"))), "to", ref _ic[418], ((V)(1000D)), Call(o_10, V.Undef, B_1051, NewObj(4).Put("close", ((V)(0.65))).Put("open", ((V)(0.3))).Put("smile", ((V)(1D))).Put("dk", ((V)(0D))).V), ((V)("s"))), "to", ref _ic[419], ((V)(450D)), NewObj(3).Put("dk", ((V)(1D))).Put("close", GetC(B_1051, "close", ref _ic[416])).Put("open", ((V)(0D))).V, ((V)("o"))), "fx", ref _ic[420], ((V)("bubble")), ((V)("belly")), ((V)(2D)));
if (Truthy(GetC(X_1053, "inX", ref _ic[421]))) {
InvokeC(X_1053, "inX", ref _ic[422], t_1054, B_1051);
}
v_1056 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1051), "forEach", ref _ic[423], Fn((V _arrowThis1064, int _argc1057, V p_1063, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
return SetK(v_1056, p_1063, GetK(B_1051, p_1063));
}, 1, "", true));
InvokeC(t_1054, "to", ref _ic[424], ((V)(200D)), v_1056, ((V)("io")));
return InvokeC(t_1054, "out", ref _ic[425], NewObj(2).Put("next", ((V)("tub"))).Put("blend", ((V)(240D))).V);
return default;
}, 3, "tubIn", false);
tubOut_68 = Fn((V _self1065, int _argc1066, V B_1072, V P_1073, V X_1074, V _a1071, V[] _rest1067) => {
V t_1075 = default;
V hop_1076 = default;
V z_1077 = default;
V st_1078 = default;
if (_self1065.IsNullish) _self1065 = GlobalV;
t_1075 = Call(TL_11, V.Undef, B_1072);
InvokeC(InvokeC(t_1075, "to", ref _ic[426], ((V)(400D)), NewObj(3).Put("dk", ((V)(0D))).Put("fh", ((V)(0D))).Put("spg", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[427], ((V)(520D)), NewObj(7).Put("sk", ((V)(0D))).Put("wd", ((V)(0.5))).Put("lift", ((V)(1.5))).Put("sq", ((V)((-0.03)))).Put("open", ((V)(0.15))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).V, ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1075, "to", ref _ic[428], ((V)(160D)), NewObj(3).Put("sq", ((V)(0.1))).Put("armL", ((V)((-6D)))).Put("armR", ((V)((-6D)))).V, ((V)("io"))), "to", ref _ic[429], ((V)(250D)), NewObj(8).Put("lift", ((V)(9D))).Put("sq", ((V)((-0.12)))).Put("wd", ((V)(0.12))).Put("sit", ((V)(0D))).Put("footL", ((V)(2.4))).Put("footR", ((V)(2.4))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).V, ((V)("o"))), "to", ref _ic[430], ((V)(10D)), NewObj(3).Put("wd", ((V)(0D))).Put("fm", ((V)(0D))).Put("wet", ((V)(1D))).V);
hop_1076 = GetC(t_1075, "t", ref _ic[431]);
InvokeC(t_1075, "to", ref _ic[432], ((V)(210D)), NewObj(6).Put("lift", ((V)(0D))).Put("sq", ((V)(0.1))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).V, ((V)("i")));
Call(shakeDry_61, V.Undef, t_1075, X_1074);
z_1077 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1072), "forEach", ref _ic[433], Fn((V _arrowThis1086, int _argc1079, V p_1085, V _a1082, V _a1083, V _a1084, V[] _rest1080) => {
return SetK(z_1077, p_1085, (GetK(REST_9, p_1085) is var _t1087 && Truthy(_t1087) ? _t1087 : ((V)(0D))));
}, 1, "", true));
InvokeC(t_1075, "to", ref _ic[434], ((V)(200D)), z_1077, ((V)("io")));
st_1078 = InvokeC(t_1075, "out", ref _ic[435], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).V);
Set(st_1078, "hop", hop_1076);
return st_1078;
return default;
}, 3, "tubOut", false);
showerIn_69 = Fn((V _self1088, int _argc1089, V B_1095, V X_1096, V _a1093, V _a1094, V[] _rest1090) => {
V t_1097 = default;
V v_1098 = default;
if (_self1088.IsNullish) _self1088 = GlobalV;
t_1097 = Call(TL_11, V.Undef, REST_9);
InvokeC(InvokeC(InvokeC(InvokeC(t_1097, "to", ref _ic[436], ((V)(220D)), NewObj(3).Put("footL", ((V)(2D))).Put("lift", ((V)(1.2))).Put("tilt", ((V)(2D))).V, ((V)("io"))), "to", ref _ic[437], ((V)(220D)), NewObj(4).Put("footL", ((V)(0D))).Put("footR", ((V)(2D))).Put("lift", ((V)(0.4))).Put("tilt", ((V)((-2D)))).V, ((V)("io"))), "to", ref _ic[438], ((V)(200D)), NewObj(5).Put("footR", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("ly", ((V)((-0.9)))).Put("pitch", ((V)((-0.1)))).V, ((V)("io"))), "to", ref _ic[439], ((V)(300D)), NewObj(1).Put("shw", ((V)(1D))).V, ((V)("o")));
InvokeC(InvokeC(Invoke(InvokeC(t_1097, "to", ref _ic[440], ((V)(110D)), NewObj(7).Put("wide", ((V)(1D))).Put("sq", ((V)((-0.07)))).Put("open", ((V)(0.45))).Put("mw", ((V)(0.5))).Put("armL", ((V)(34D))).Put("armR", ((V)(34D))).Put("wet", ((V)(1D))).V, ((V)("o"))), "osc", ((V)(560D)), ((V)(6D)), NewObj(1).Put("x", ((V)(0.7))).V, NewObj(1).Put("x", ((V)((-0.7)))).V, ((V)("l"))), "to", ref _ic[441], ((V)(260D)), NewObj(2).Put("sqz", ((V)(0.7))).Put("wide", ((V)(0D))).V), "fx", ref _ic[442], ((V)("splash")), ((V)("head")), ((V)(4D)));
v_1098 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1095), "forEach", ref _ic[443], Fn((V _arrowThis1106, int _argc1099, V p_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
return SetK(v_1098, p_1105, GetK(B_1095, p_1105));
}, 1, "", true));
InvokeC(InvokeC(t_1097, "to", ref _ic[445], ((V)(700D)), Call(o_10, V.Undef, v_1098, NewObj(4).Put("sqz", ((V)(0D))).Put("ly", ((V)(0D))).Put("x", ((V)(0D))).Put("open", ((V)(0.2))).V), ((V)("io"))), "to", ref _ic[446], ((V)(300D)), NewObj(2).Put("stm", GetC(B_1095, "stm", ref _ic[444])).Put("open", ((V)(0D))).V, ((V)("s")));
if (Truthy(GetC(X_1096, "inX", ref _ic[447]))) {
InvokeC(X_1096, "inX", ref _ic[448], t_1097, B_1095);
}
return InvokeC(t_1097, "out", ref _ic[449], NewObj(2).Put("next", ((V)("shower"))).Put("blend", ((V)(220D))).V);
return default;
}, 2, "showerIn", false);
showerOut_70 = Fn((V _self1107, int _argc1108, V B_1114, V X_1115, V _a1112, V _a1113, V[] _rest1109) => {
V t_1116 = default;
V z_1117 = default;
if (_self1107.IsNullish) _self1107 = GlobalV;
t_1116 = Call(TL_11, V.Undef, B_1114);
InvokeC(InvokeC(t_1116, "to", ref _ic[450], ((V)(320D)), NewObj(2).Put("shw", ((V)(0D))).Put("fh", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[451], ((V)(300D)), NewObj(3).Put("stm", ((V)(0D))).Put("close", ((V)(0D))).Put("pitch", ((V)(0D))).V, ((V)("io")));
Call(shakeDry_61, V.Undef, t_1116, X_1115);
InvokeC(InvokeC(InvokeC(t_1116, "to", ref _ic[452], ((V)(220D)), NewObj(2).Put("footL", ((V)(2D))).Put("lift", ((V)(1.2))).V, ((V)("io"))), "to", ref _ic[453], ((V)(220D)), NewObj(3).Put("footL", ((V)(0D))).Put("footR", ((V)(2D))).Put("lift", ((V)(0.4))).V, ((V)("io"))), "to", ref _ic[454], ((V)(180D)), NewObj(2).Put("footR", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io")));
z_1117 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1114), "forEach", ref _ic[455], Fn((V _arrowThis1125, int _argc1118, V p_1124, V _a1121, V _a1122, V _a1123, V[] _rest1119) => {
return SetK(z_1117, p_1124, (GetK(REST_9, p_1124) is var _t1126 && Truthy(_t1126) ? _t1126 : ((V)(0D))));
}, 1, "", true));
InvokeC(t_1116, "to", ref _ic[456], ((V)(200D)), z_1117, ((V)("io")));
return InvokeC(t_1116, "out", ref _ic[457], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).V);
return default;
}, 2, "showerOut", false);
swimIn_71 = Fn((V _self1127, int _argc1128, V B_1134, V X_1135, V _a1132, V _a1133, V[] _rest1129) => {
V t_1136 = default;
double n_1137 = 0;
V v_1138 = default;
if (_self1127.IsNullish) _self1127 = GlobalV;
t_1136 = Call(TL_11, V.Undef, REST_9);
n_1137 = 4D;
{
double i_1139 = 0;
i_1139 = 0D;
while (true) {
if (!((i_1139 < n_1137))) break;
double u_1141 = 0;
u_1141 = ((i_1139 + 1D) / n_1137);
InvokeC(InvokeC(t_1136, "to", ref _ic[461], ((V)(300D)), NewObj(9).Put("footL", ((V)((NumTruthy((i_1139 % 2D)) ? 0D : 2.2)))).Put("footR", ((V)((NumTruthy((i_1139 % 2D)) ? 2.2 : 0D)))).Put("tilt", ((V)((NumTruthy((i_1139 % 2D)) ? (-2D) : 2D)))).Put("wd", ((V)((ToNum(GetC(B_1134, "wd", ref _ic[458])) * u_1141)))).Put("sk", ((V)((ToNum(GetC(B_1134, "sk", ref _ic[459])) * u_1141)))).Put("armL", ((V)((22D + (20D * u_1141))))).Put("armR", ((V)((22D + (20D * u_1141))))).Put("sit", ((V)((ToNum(GetC(B_1134, "sit", ref _ic[460])) * u_1141)))).Put("open", ((V)(0.2))).V, ((V)("io"))), "fx", ref _ic[462], ((V)("drop")), ((V)((NumTruthy((i_1139 % 2D)) ? "sideR" : "sideL"))), ((V)(3D)));
i_1139++;
}
}
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1136, "to", ref _ic[463], ((V)(120D)), NewObj(5).Put("wide", ((V)(0.9))).Put("sq", ((V)((-0.05)))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("o"))), "osc", ((V)(500D)), ((V)(5D)), NewObj(1).Put("x", ((V)(0.6))).V, NewObj(1).Put("x", ((V)((-0.6)))).V, ((V)("l"))), "to", ref _ic[464], ((V)(240D)), NewObj(4).Put("wide", ((V)(0D))).Put("sqz", ((V)(0.5))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.8))).V), "fx", ref _ic[465], ((V)("splash")), ((V)("sideL")), ((V)(4D))), "fx", ref _ic[466], ((V)("splash")), ((V)("sideR")), ((V)(4D)));
v_1138 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1134), "forEach", ref _ic[467], Fn((V _arrowThis1149, int _argc1142, V p_1148, V _a1145, V _a1146, V _a1147, V[] _rest1143) => {
return SetK(v_1138, p_1148, GetK(B_1134, p_1148));
}, 1, "", true));
InvokeC(t_1136, "to", ref _ic[468], ((V)(500D)), Call(o_10, V.Undef, v_1138, NewObj(2).Put("sqz", ((V)(0D))).Put("x", ((V)(0D))).V), ((V)("io")));
if (Truthy(GetC(X_1135, "inX", ref _ic[469]))) {
InvokeC(X_1135, "inX", ref _ic[470], t_1136, B_1134);
}
return InvokeC(t_1136, "out", ref _ic[471], NewObj(2).Put("next", ((V)("swim"))).Put("blend", ((V)(220D))).V);
return default;
}, 2, "swimIn", false);
swimOut_72 = Fn((V _self1150, int _argc1151, V B_1157, V X_1158, V _a1155, V _a1156, V[] _rest1152) => {
V t_1159 = default;
double n_1160 = 0;
V z_1161 = default;
if (_self1150.IsNullish) _self1150 = GlobalV;
t_1159 = Call(TL_11, V.Undef, B_1157);
n_1160 = 4D;
{
double i_1162 = 0;
i_1162 = 0D;
while (true) {
if (!((i_1162 < n_1160))) break;
double u_1164 = 0;
u_1164 = (1D - ((i_1162 + 1D) / n_1160));
InvokeC(InvokeC(t_1159, "to", ref _ic[475], ((V)(300D)), NewObj(11).Put("footL", ((V)((NumTruthy((i_1162 % 2D)) ? 0D : 2.2)))).Put("footR", ((V)((NumTruthy((i_1162 % 2D)) ? 2.2 : 0D)))).Put("tilt", ((V)((NumTruthy((i_1162 % 2D)) ? (-2D) : 2D)))).Put("wd", ((V)((ToNum(GetC(B_1157, "wd", ref _ic[472])) * u_1164)))).Put("sk", ((V)((ToNum(GetC(B_1157, "sk", ref _ic[473])) * u_1164)))).Put("dv", ((V)(0D))).Put("armL", ((V)((10D + (20D * u_1164))))).Put("armR", ((V)((10D + (20D * u_1164))))).Put("sit", ((V)((ToNum((GetC(B_1157, "sit", ref _ic[474]) is var _t1165 && Truthy(_t1165) ? _t1165 : ((V)(0D)))) * u_1164)))).Put("pitch", ((V)(0D))).Put("wet", ((V)(1D))).V, ((V)("io"))), "fx", ref _ic[476], ((V)("drop")), ((V)((NumTruthy((i_1162 % 2D)) ? "sideR" : "sideL"))), ((V)(3D)));
i_1162++;
}
}
InvokeC(t_1159, "to", ref _ic[477], ((V)(160D)), NewObj(4).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("tilt", ((V)(0D))).Put("wd", ((V)(0D))).V, ((V)("io")));
Call(shakeDry_61, V.Undef, t_1159, X_1158);
z_1161 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1157), "forEach", ref _ic[478], Fn((V _arrowThis1173, int _argc1166, V p_1172, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
return SetK(z_1161, p_1172, (GetK(REST_9, p_1172) is var _t1174 && Truthy(_t1174) ? _t1174 : ((V)(0D))));
}, 1, "", true));
InvokeC(t_1159, "to", ref _ic[479], ((V)(200D)), z_1161, ((V)("io")));
return InvokeC(t_1159, "out", ref _ic[480], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).V);
return default;
}, 2, "swimOut", false);
waterBuild_74 = Fn((V _self1175, int _argc1176, V key_1182, V X_1183, V _a1180, V _a1181, V[] _rest1177) => {
V P_1184 = default;
V nm_1185 = default;
V sw_1186 = default;
V S_1187 = default;
V TBp_1188 = default;
V SHp_1189 = default;
V SWp_1190 = default;
V sk_1191 = default;
if (_self1175.IsNullish) _self1175 = GlobalV;
X_1183 = (X_1183 is var _t1192 && Truthy(_t1192) ? _t1192 : NewObj(0).V);
P_1184 = (GetK(PROF_35, key_1182) is var _t1193 && Truthy(_t1193) ? _t1193 : NewObj(0).V);
nm_1185 = Fn((V _arrowThis1201, int _argc1194, V n_1200, V _a1197, V _a1198, V _a1199, V[] _rest1195) => {
return (Truthy(key_1182) ? ((V)(JsStrBuf.Begin().V(n_1200).S("@").V(key_1182).End())) : n_1200);
}, 1, "", true);
sw_1186 = (GetC(X_1183, "sw", ref _ic[481]) is var _t1202 && Truthy(_t1202) ? _t1202 : ((V)((SEqS(GetC(P_1184, "dn", ref _ic[482]), "float") ? "float" : "paddle"))));
S_1187 = NewObj(0).V;
TBp_1188 = Call(o_10, V.Undef, BATH0_56, (SEqS(GetC(P_1184, "dn", ref _ic[483]), "float") ? NewObj(2).Put("sit", ((V)(0D))).Put("sk", ((V)(4D))).V : NewObj(0).V), (GetC(X_1183, "bp", ref _ic[484]) is var _t1203 && Truthy(_t1203) ? _t1203 : NewObj(0).V));
SHp_1189 = Call(o_10, V.Undef, SHOW0_57, (GetC(X_1183, "hp", ref _ic[485]) is var _t1204 && Truthy(_t1204) ? _t1204 : NewObj(0).V));
SWp_1190 = Call(o_10, V.Undef, SWIM0_58, (GetK(SWS_59, sw_1186) is var _t1205 && Truthy(_t1205) ? _t1205 : NewObj(0).V), (GetC(X_1183, "wp", ref _ic[486]) is var _t1206 && Truthy(_t1206) ? _t1206 : NewObj(0).V));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("tubin"))), Call(tubIn_67, V.Undef, TBp_1188, P_1184, X_1183));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("tub"))), Call(wHold_66, V.Undef, TBp_1188, X_1183, ((V)("tub")), sw_1186));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("tubout"))), Call(tubOut_68, V.Undef, TBp_1188, P_1184, X_1183));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("showerin"))), Call(showerIn_69, V.Undef, SHp_1189, X_1183));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("shower"))), Call(wHold_66, V.Undef, SHp_1189, X_1183, ((V)("shower")), sw_1186));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("showerout"))), Call(showerOut_70, V.Undef, SHp_1189, X_1183));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("swimin"))), Call(swimIn_71, V.Undef, SWp_1190, X_1183));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("swim"))), Call(wHold_66, V.Undef, SWp_1190, X_1183, ((V)("swim")), sw_1186));
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("swimout"))), Call(swimOut_72, V.Undef, SWp_1190, X_1183));
sk_1191 = Call(TL_11, V.Undef, Call(o_10, V.Undef, REST_9, NewObj(1).Put("wet", ((V)(1D))).V));
Call(shakeDry_61, V.Undef, sk_1191, X_1183);
SetK(S_1187, Call(nm_1185, V.Undef, ((V)("shake"))), InvokeC(sk_1191, "out", ref _ic[487], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).V));
InvokeC(R_8, "add", ref _ic[488], S_1187);
Set(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic[489]) is var _t1207 && Truthy(_t1207) ? _t1207 : NewObj(0).V), S_1187));
if (Truthy(key_1182)) {
SetK(WAT_73, key_1182, X_1183);
}
return default;
}, 2, "waterBuild", false);
playHold_81 = Fn((V _self1208, int _argc1209, V B_1215, V X_1216, V kind_1217, V sig_1218, V[] _rest1210) => {
V t_1219 = default;
V v_1220 = default;
V bt_1221 = default;
V g_1222 = default;
V BK_1223 = default;
V st_1224 = default;
if (_self1208.IsNullish) _self1208 = GlobalV;
t_1219 = Call(TL_11, V.Undef, B_1215);
v_1220 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1215), "forEach", ref _ic[490], Fn((V _arrowThis1232, int _argc1225, V p_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
return SetK(v_1220, p_1231, GetK(B_1215, p_1231));
}, 1, "", true));
InvokeC(t_1219, "to", ref _ic[491], ((V)(10D)), v_1220);
bt_1221 = Arr();
g_1222 = (GetC(X_1216, "pgap", ref _ic[492]) is var _t1233 && Truthy(_t1233) ? _t1233 : Arr(((V)(1500D)), ((V)(2100D)), ((V)(1700D)), ((V)(2300D))));
BK_1223 = (SEqS(kind_1217, "swing") ? PB_78 : RB_79);
InvokeC((GetK(X_1216, ((V)(JsStrBuf.Begin().V(kind_1217).S("Ord").End()))) is var _t1244 && Truthy(_t1244) ? _t1244 : GetK(PORD_80, kind_1217)), "forEach", ref _ic[499], Fn((V _arrowThis1242, int _argc1234, V n_1240, V i_1241, V _a1238, V _a1239, V[] _rest1235) => {
V a_1243 = default;
InvokeC(t_1219, "wait", ref _ic[494], GetIdx(g_1222, (ToNum(i_1241) % ToNum(GetC(g_1222, "length", ref _ic[493])))));
a_1243 = GetC(t_1219, "t", ref _ic[495]);
if (SEqS(n_1240, "sig")) {
if (!(Truthy(sig_1218))) {
return default;
}
Call(sig_1218, V.Undef, t_1219);
} else {
if (SEqS(n_1240, "kick")) {
InvokeC(BEAT_16, "kick", ref _ic[496], t_1219);
} else {
InvokeK(BK_1223, n_1240, t_1219, X_1216);
}
}
InvokeC(bt_1221, "push", ref _ic[498], Arr(n_1240, a_1243, GetC(t_1219, "t", ref _ic[497])));
return default;
}, 2, "", true));
InvokeC(t_1219, "wait", ref _ic[500], ((V)(1200D)));
st_1224 = InvokeC(t_1219, "out", ref _ic[501], NewObj(3).Put("breathe", ((V)(0.6))).Put("look", (SEqS(kind_1217, "swing") ? V.True : V.False)).Put("blend", ((V)(520D))).V, (true ? V.True : V.False));
Set(st_1224, "beats", bt_1221);
Set(st_1224, "sync", Call(o_10, V.Undef, NewObj(2).Put("ear", ((V)(14D))).Put("wag", ((V)(20D))).V, (GetC(X_1216, "sy", ref _ic[502]) is var _t1245 && Truthy(_t1245) ? _t1245 : NewObj(0).V)));
return st_1224;
return default;
}, 4, "playHold", false);
playIn_82 = Fn((V _self1246, int _argc1247, V B_1253, V P_1254, V kind_1255, V _a1252, V[] _rest1248) => {
V t_1256 = default;
V dn_1257 = default;
V v_1258 = default;
if (_self1246.IsNullish) _self1246 = GlobalV;
t_1256 = Call(TL_11, V.Undef, REST_9);
dn_1257 = (SEqS(kind_1255, "ride") ? ((SEqS(GetC(P_1254, "dn", ref _ic[504]), "float") || SEqS(GetC(P_1254, "dn", ref _ic[505]), "flop")) ? GetC(P_1254, "dn", ref _ic[503]) : ((V)("climb"))) : (GetC(P_1254, "dn", ref _ic[506]) is var _t1259 && Truthy(_t1259) ? _t1259 : ((V)("hop"))));
Call(enterMove_21, V.Undef, t_1256, B_1253, dn_1257);
v_1258 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1253), "forEach", ref _ic[507], Fn((V _arrowThis1267, int _argc1260, V p_1266, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
return SetK(v_1258, p_1266, GetK(B_1253, p_1266));
}, 1, "", true));
InvokeC(t_1256, "to", ref _ic[508], ((V)(160D)), v_1258, ((V)("io")));
if (SEqS(kind_1255, "swing")) {
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1256, "to", ref _ic[522], ((V)(260D)), NewObj(2).Put("ly", ((V)((-0.8)))).Put("pitch", Add((GetC(B_1253, "pitch", ref _ic[521]) is var _t1275 && Truthy(_t1275) ? _t1275 : ((V)(0D))), ((V)(0.12)))).V, ((V)("io"))), "to", ref _ic[523], ((V)(200D)), NewObj(4).Put("sq", Add((GetC(B_1253, "sq", ref _ic[518]) is var _t1274 && Truthy(_t1274) ? _t1274 : ((V)(0D))), ((V)(0.05)))).Put("sqz", ((V)(0.5))).Put("hLy", Add(GetC(B_1253, "hLy", ref _ic[519]), ((V)(1D)))).Put("hRy", Add(GetC(B_1253, "hRy", ref _ic[520]), ((V)(1D)))).V, ((V)("o"))), "to", ref _ic[524], ((V)(280D)), NewObj(8).Put("ly", ((V)(0D))).Put("pitch", (GetC(B_1253, "pitch", ref _ic[514]) is var _t1272 && Truthy(_t1272) ? _t1272 : ((V)(0D)))).Put("sq", (GetC(B_1253, "sq", ref _ic[515]) is var _t1273 && Truthy(_t1273) ? _t1273 : ((V)(0D)))).Put("sqz", ((V)(0D))).Put("hLy", GetC(B_1253, "hLy", ref _ic[516])).Put("hRy", GetC(B_1253, "hRy", ref _ic[517])).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[525], ((V)(360D)), NewObj(3).Put("footL", ((V)((ToNum((GetC(B_1253, "footL", ref _ic[512]) is var _t1270 && Truthy(_t1270) ? _t1270 : ((V)(0D)))) - 0.6)))).Put("footR", ((V)((ToNum((GetC(B_1253, "footR", ref _ic[513]) is var _t1271 && Truthy(_t1271) ? _t1271 : ((V)(0D)))) - 0.6)))).Put("lean", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[526], ((V)(300D)), NewObj(4).Put("footL", (GetC(B_1253, "footL", ref _ic[509]) is var _t1268 && Truthy(_t1268) ? _t1268 : ((V)(0D)))).Put("footR", (GetC(B_1253, "footR", ref _ic[510]) is var _t1269 && Truthy(_t1269) ? _t1269 : ((V)(0D)))).Put("lean", ((V)(0D))).Put("hap", GetC(B_1253, "hap", ref _ic[511])).V, ((V)("io")));
} else {
InvokeC(Invoke(InvokeC(InvokeC(t_1256, "to", ref _ic[534], ((V)(240D)), NewObj(3).Put("sqz", ((V)(0.4))).Put("hLx", Add(GetC(B_1253, "hLx", ref _ic[532]), ((V)(1.5)))).Put("hRx", ((V)((ToNum(GetC(B_1253, "hRx", ref _ic[533])) - 1.5)))).V, ((V)("o"))), "to", ref _ic[535], ((V)(300D)), NewObj(6).Put("sqz", ((V)(0D))).Put("hLx", GetC(B_1253, "hLx", ref _ic[530])).Put("hRx", GetC(B_1253, "hRx", ref _ic[531])).Put("hap", ((V)(1D))).Put("open", ((V)(0.4))).Put("smile", ((V)(1D))).V, ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), NewObj(2).Put("lean", ((V)(1D))).Put("sq", Add((GetC(B_1253, "sq", ref _ic[528]) is var _t1276 && Truthy(_t1276) ? _t1276 : ((V)(0D))), ((V)(0.03)))).V, NewObj(2).Put("lean", ((V)((-0.5)))).Put("sq", (GetC(B_1253, "sq", ref _ic[529]) is var _t1277 && Truthy(_t1277) ? _t1277 : ((V)(0D)))).V, ((V)("s"))), "to", ref _ic[536], ((V)(260D)), NewObj(3).Put("open", ((V)(0D))).Put("hap", GetC(B_1253, "hap", ref _ic[527])).Put("lean", ((V)(0D))).V, ((V)("io")));
}
return InvokeC(t_1256, "out", ref _ic[537], NewObj(2).Put("next", kind_1255).Put("blend", ((V)(220D))).V);
return default;
}, 3, "playIn", false);
playOut_83 = Fn((V _self1278, int _argc1279, V B_1285, V P_1286, V kind_1287, V _a1284, V[] _rest1280) => {
V t_1288 = default;
V f_1289 = default;
V g_1290 = default;
V hop_1291 = default;
V st_1292 = default;
if (_self1278.IsNullish) _self1278 = GlobalV;
t_1288 = Call(TL_11, V.Undef, B_1285);
f_1289 = (GetC(B_1285, "footL", ref _ic[538]) is var _t1293 && Truthy(_t1293) ? _t1293 : ((V)(0D)));
g_1290 = (GetC(B_1285, "footR", ref _ic[539]) is var _t1294 && Truthy(_t1294) ? _t1294 : ((V)(0D)));
if (SEqS(kind_1287, "swing")) {
InvokeC(Invoke(InvokeC(t_1288, "to", ref _ic[542], ((V)(360D)), NewObj(5).Put("footL", ((V)((ToNum(f_1289) - 0.8)))).Put("footR", ((V)((ToNum(g_1290) - 0.8)))).Put("sq", Add((GetC(B_1285, "sq", ref _ic[540]) is var _t1295 && Truthy(_t1295) ? _t1295 : ((V)(0D))), ((V)(0.04)))).Put("pitch", ((V)((ToNum((GetC(B_1285, "pitch", ref _ic[541]) is var _t1296 && Truthy(_t1296) ? _t1296 : ((V)(0D)))) - 0.1)))).Put("wide", ((V)(0.3))).V, ((V)("io"))), "osc", ((V)(700D)), ((V)(4D)), NewObj(1).Put("x", ((V)(0.4))).V, NewObj(1).Put("x", ((V)((-0.4)))).V, ((V)("l"))), "to", ref _ic[543], ((V)(200D)), NewObj(2).Put("x", ((V)(0D))).Put("wide", ((V)(0D))).V);
} else {
InvokeC(InvokeC(InvokeC(t_1288, "to", ref _ic[548], ((V)(400D)), NewObj(4).Put("pitch", Add((GetC(B_1285, "pitch", ref _ic[545]) is var _t1298 && Truthy(_t1298) ? _t1298 : ((V)(0D))), ((V)(0.18)))).Put("hLy", Add(GetC(B_1285, "hLy", ref _ic[546]), ((V)(4D)))).Put("hRy", Add(GetC(B_1285, "hRy", ref _ic[547]), ((V)(4D)))).Put("open", ((V)(0.3))).V, ((V)("io"))), "wait", ref _ic[549], ((V)(500D))), "to", ref _ic[550], ((V)(200D)), NewObj(2).Put("open", ((V)(0D))).Put("pitch", (GetC(B_1285, "pitch", ref _ic[544]) is var _t1297 && Truthy(_t1297) ? _t1297 : ((V)(0D)))).V);
}
hop_1291 = GetC(t_1288, "t", ref _ic[551]);
Call(exitMove_22, V.Undef, t_1288, B_1285, ((SEqS(GetC(P_1286, "up", ref _ic[553]), "float") || SEqS(GetC(P_1286, "up", ref _ic[554]), "flop")) ? GetC(P_1286, "up", ref _ic[552]) : ((V)("hop"))));
InvokeC(InvokeC(InvokeC(t_1288, "to", ref _ic[557], ((V)(160D)), NewObj(2).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[558], ((V)(200D)), NewObj(2).Put("hap", ((V)(0.8))).Put("smile", ((V)(1D))).V, ((V)("o"))), "to", ref _ic[559], ((V)(240D)), NewObj(2).Put("hap", (GetC(REST_9, "hap", ref _ic[555]) is var _t1299 && Truthy(_t1299) ? _t1299 : ((V)(0D)))).Put("smile", (GetC(REST_9, "smile", ref _ic[556]) is var _t1300 && Truthy(_t1300) ? _t1300 : ((V)(0D)))).V, ((V)("io")));
st_1292 = InvokeC(t_1288, "out", ref _ic[560], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).V);
Set(st_1292, "hop", hop_1291);
return st_1292;
return default;
}, 3, "playOut", false);
cookProp_89 = Fn((V _self1301, int _argc1302, V bt_1308, V rec_1309, V loop_1310, V _a1307, V[] _rest1303) => {
if (_self1301.IsNullish) _self1301 = GlobalV;
return Fn((V _arrowThis1319, int _argc1311, V I_1317, V tt_1318, V _a1315, V _a1316, V[] _rest1312) => {
V W_1320 = default;
double tl_1321 = 0;
V f_1322 = default;
V x_1323 = default;
V y_1324 = default;
W_1320 = GetC(I_1317, "W", ref _ic[561]);
if (((!(Truthy(W_1320)) || !(Truthy(GetC(W_1320, "pawR", ref _ic[562])))) || !(IsFiniteV(GetIdx(GetC(W_1320, "pawR", ref _ic[563]), 0D))))) {
return ((V)(""));
}
tl_1321 = (ToNum(tt_1318) % ToNum(loop_1310));
f_1322 = Call(facing_87, V.Undef, I_1317);
if (LtN(f_1322, 0.02)) {
return ((V)(""));
}
x_1323 = GetIdx(GetC(W_1320, "pawR", ref _ic[564]), 0D);
y_1324 = GetIdx(GetC(W_1320, "pawR", ref _ic[565]), 1D);
{
foreach (V _k1325 in new JsIter(bt_1308)) {
V n_1326 = default;
V a_1327 = default;
V b_1328 = default;
{ V _t1329 = ListOf(_k1325);
{ V _t1330 = GetIdx(_t1329, 0D);
n_1326 = _t1330; }
{ V _t1331 = GetIdx(_t1329, 1D);
a_1327 = _t1331; }
{ V _t1332 = GetIdx(_t1329, 2D);
b_1328 = _t1332; }
}
double k_1333 = 0;
if ((Lt(((V)(tl_1321)), a_1327) || Gt(((V)(tl_1321)), b_1328))) {
continue;
}
k_1333 = (H1334(tl_1321, ToNum(a_1327), ToNum(b_1328), 220D) * ToNum(f_1322));
if ((k_1333 < 0.02)) {
return ((V)(""));
}
if ((SEqS(n_1326, "stir") || SEqS(n_1326, "taste"))) {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H692(ToNum(x_1323))).S(" ").N(H692(ToNum(y_1324))).S(") rotate(").N(H692((SEqS(n_1326, "stir") ? (18D + (FdLibm.Sin((tl_1321 / 110D)) * 8D)) : 150D))).S(") scale(").N(H692((k_1333 * 1.5))).S(")\">").V(SPOON_85).S("</g>").End()));
}
if ((SEqS(n_1326, "shake") || SEqS(n_1326, "flip"))) {
JsStrBuf cake_1341 = null;
V r0_1342 = default;
cake_1341 = JsStrBuf.Local("<ellipse cx=\"13\" cy=\"0.9\" rx=\"4.3\" ry=\"2\" fill=\"#f2c26a\" stroke=\"#c98a3a\" stroke-width=\"0.35\"/><ellipse cx=\"11.8\" cy=\"0.4\" rx=\"1.6\" ry=\"0.6\" fill=\"#fff0c0\" opacity=\"0.7\"/>");
r0_1342 = InvokeC(rec_1309, "find", ref _ic[566], Fn((V _arrowThis1350, int _argc1343, V q_1349, V _a1346, V _a1347, V _a1348, V[] _rest1344) => {
return ((Ge(q_1349, a_1327) && Le(q_1349, b_1328)) ? V.True : V.False);
}, 1, "", true));
if ((SEqS(n_1326, "flip") && !r0_1342.IsNullish)) {
double u_1351 = 0;
u_1351 = ((tl_1321 - ToNum(r0_1342)) / 980D);
if (((u_1351 > 0D) && (u_1351 < 1D))) {
double th_1352 = 0;
double ry_1353 = 0;
th_1352 = (System.Math.PI * u_1351);
ry_1353 = Max(0.35, System.Math.Abs(((1.5 * FdLibm.Cos(th_1352)) + (4.3 * FdLibm.Sin(th_1352)))));
cake_1341.Set(JsStrBuf.Begin().S("<ellipse cx=\"13\" cy=\"").N(H692((0.4 - (22D * FdLibm.Sin((System.Math.PI * u_1351)))))).S("\" rx=\"4.3\" ry=\"").N(H692(ry_1353)).S("\" fill=\"").S(((u_1351 > 0.5) ? "#e0a24a" : "#f2c26a")).S("\" stroke=\"#c98a3a\" stroke-width=\"0.35\"/>").End());
}
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H692(ToNum(x_1323))).S(" ").N(H692(ToNum(y_1324))).S(") scale(").N(H692((k_1333 * 1.45))).S(")\">").V(PAN_86).S(cake_1341.Str).S("</g>").End()));
}
return ((V)(""));
}
}
return ((V)(""));
return default;
}, 2, "", true);
return default;
}, 3, "cookProp", false);
cookIn_90 = Fn((V _self1354, int _argc1355, V B_1361, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
V t_1362 = default;
V v_1363 = default;
if (_self1354.IsNullish) _self1354 = GlobalV;
t_1362 = Call(TL_11, V.Undef, REST_9);
InvokeC(InvokeC(InvokeC(t_1362, "to", ref _ic[567], ((V)(220D)), NewObj(2).Put("footL", ((V)(2D))).Put("lift", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[568], ((V)(220D)), NewObj(2).Put("footL", ((V)(0D))).Put("footR", ((V)(2D))).V, ((V)("io"))), "to", ref _ic[569], ((V)(180D)), NewObj(2).Put("footR", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io")));
Invoke(InvokeC(t_1362, "to", ref _ic[570], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(11D)), ((V)((-2D)))), NewObj(5).Put("armL", ((V)(24D))).Put("armR", ((V)(24D))).Put("hap", ((V)(0.8))).Put("smile", ((V)(1D))).Put("sqz", ((V)(0.5))).V), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), NewObj(2).Put("hLx", ((V)(13D))).Put("hRx", ((V)((-13D)))).V, NewObj(2).Put("hLx", ((V)(9D))).Put("hRx", ((V)((-9D)))).V, ((V)("l")));
v_1363 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1361), "forEach", ref _ic[571], Fn((V _arrowThis1371, int _argc1364, V p_1370, V _a1367, V _a1368, V _a1369, V[] _rest1365) => {
return SetK(v_1363, p_1370, GetK(B_1361, p_1370));
}, 1, "", true));
InvokeC(t_1362, "to", ref _ic[572], ((V)(420D)), Call(o_10, V.Undef, v_1363, NewObj(1).Put("sqz", ((V)(0D))).V), ((V)("io")));
return InvokeC(t_1362, "out", ref _ic[573], NewObj(2).Put("next", ((V)("cook"))).Put("blend", ((V)(200D))).V);
return default;
}, 1, "cookIn", false);
cookHold_91 = Fn((V _self1372, int _argc1373, V B_1379, V X_1380, V sig_1381, V _a1378, V[] _rest1374) => {
V t_1382 = default;
V v_1383 = default;
V bt_1384 = default;
V rec_1385 = default;
V g_1386 = default;
V st_1387 = default;
if (_self1372.IsNullish) _self1372 = GlobalV;
t_1382 = Call(TL_11, V.Undef, B_1379);
v_1383 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1379), "forEach", ref _ic[574], Fn((V _arrowThis1395, int _argc1388, V p_1394, V _a1391, V _a1392, V _a1393, V[] _rest1389) => {
return SetK(v_1383, p_1394, GetK(B_1379, p_1394));
}, 1, "", true));
InvokeC(t_1382, "to", ref _ic[575], ((V)(10D)), v_1383);
bt_1384 = Arr();
rec_1385 = Arr();
g_1386 = (GetC(X_1380, "cgap", ref _ic[576]) is var _t1396 && Truthy(_t1396) ? _t1396 : Arr(((V)(500D)), ((V)(700D)), ((V)(600D)), ((V)(800D))));
InvokeC((GetC(X_1380, "cOrd", ref _ic[582]) is var _t1407 && Truthy(_t1407) ? _t1407 : Arr(((V)("stir")), ((V)("season")), ((V)("shake")), ((V)("flip")), ((V)("sig")), ((V)("stir")), ((V)("taste")), ((V)("kiss")))), "forEach", ref _ic[583], Fn((V _arrowThis1405, int _argc1397, V n_1403, V i_1404, V _a1401, V _a1402, V[] _rest1398) => {
V a_1406 = default;
InvokeC(t_1382, "wait", ref _ic[578], GetIdx(g_1386, (ToNum(i_1404) % ToNum(GetC(g_1386, "length", ref _ic[577])))));
a_1406 = GetC(t_1382, "t", ref _ic[579]);
if (SEqS(n_1403, "sig")) {
if (!(Truthy(sig_1381))) {
return default;
}
Call(sig_1381, V.Undef, t_1382);
} else {
InvokeK(CB_84, n_1403, t_1382, X_1380, rec_1385);
}
InvokeC(bt_1384, "push", ref _ic[581], Arr(n_1403, a_1406, GetC(t_1382, "t", ref _ic[580])));
return default;
}, 2, "", true));
InvokeC(t_1382, "wait", ref _ic[584], ((V)(900D)));
st_1387 = InvokeC(t_1382, "out", ref _ic[585], NewObj(3).Put("breathe", ((V)(0.6))).Put("look", (false ? V.True : V.False)).Put("blend", ((V)(420D))).V, (true ? V.True : V.False));
Set(st_1387, "beats", bt_1384);
Set(st_1387, "prop", Call(cookProp_89, V.Undef, bt_1384, rec_1385, GetC(st_1387, "loop", ref _ic[586])));
return st_1387;
return default;
}, 3, "cookHold", false);
fridgeMove_92 = Fn((V _self1408, int _argc1409, V X_1415, V icon_1416, V _a1413, V _a1414, V[] _rest1410) => {
V t_1417 = default;
V IC_1418 = default;
V found_1419 = default;
V turn_1420 = default;
V a_1421 = default;
V b_1422 = default;
V st_1423 = default;
if (_self1408.IsNullish) _self1408 = GlobalV;
t_1417 = Call(TL_11, V.Undef, REST_9);
IC_1418 = (GetK(ICON_45, icon_1416) is var _t1424 && Truthy(_t1424) ? _t1424 : GetC(ICON_45, "cookie", ref _ic[587]));
InvokeC(InvokeC(InvokeC(t_1417, "to", ref _ic[588], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)((-6D)))), NewObj(3).Put("armR", ((V)(62D))).Put("lx", ((V)(0.3))).Put("ly", ((V)((-0.2)))).V), ((V)("io"))), "to", ref _ic[589], ((V)(260D)), NewObj(5).Put("lean", ((V)((-1D)))).Put("tilt", ((V)((-3D)))).Put("sq", ((V)(0.04))).Put("armR", ((V)(46D))).Put("pitch", ((V)(0.06))).V, ((V)("o"))), "to", ref _ic[590], ((V)(240D)), NewObj(4).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("armR", ((V)(30D))).V, ((V)("io")));
InvokeC(Invoke(InvokeC(InvokeC(t_1417, "to", ref _ic[591], ((V)(110D)), NewObj(5).Put("wide", ((V)(1D))).Put("sq", ((V)((-0.05)))).Put("open", ((V)(0.4))).Put("mw", ((V)(0.5))).Put("armR", ((V)(20D))).V, ((V)("o"))), "fx", ref _ic[592], ((V)("gust")), ((V)("head"))), "osc", ((V)(520D)), ((V)(6D)), NewObj(1).Put("x", ((V)(0.6))).V, NewObj(1).Put("x", ((V)((-0.6)))).V, ((V)("l"))), "to", ref _ic[593], ((V)(200D)), NewObj(4).Put("wide", ((V)(0D))).Put("sqz", ((V)(0.5))).Put("open", ((V)(0D))).Put("x", ((V)(0D))).V);
InvokeC(t_1417, "to", ref _ic[594], ((V)(360D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(6D)), ((V)((-6D)))), NewObj(7).Put("pitch", ((V)((-0.22)))).Put("ly", ((V)(0.5))).Put("sq", ((V)(0.05))).Put("armL", ((V)(58D))).Put("armR", ((V)(58D))).Put("sqz", ((V)(0D))).Put("mw", ((V)(1D))).V), ((V)("io")));
{
double i_1425 = 0;
i_1425 = 0D;
while (true) {
if (!((i_1425 < 4D))) break;
InvokeC(InvokeC(t_1417, "to", ref _ic[595], ((V)(170D)), NewObj(4).Put("armL", ((V)(74D))).Put("armR", ((V)(44D))).Put("htilt", ((V)(5D))).Put("x", ((V)(0.6))).V, ((V)("io"))), "to", ref _ic[596], ((V)(170D)), NewObj(4).Put("armL", ((V)(44D))).Put("armR", ((V)(74D))).Put("htilt", ((V)((-5D)))).Put("x", ((V)((-0.6)))).V, ((V)("io")));
if ((i_1425 == 1D)) {
InvokeC(t_1417, "fx", ref _ic[597], ((V)("crumb")), ((V)("head")), ((V)(3D)));
}
i_1425++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_1417, "to", ref _ic[598], ((V)(220D)), NewObj(6).Put("armL", ((V)(58D))).Put("armR", ((V)(58D))).Put("htilt", ((V)(0D))).Put("x", ((V)(0D))).Put("lx", ((V)((-0.6)))).Put("ly", ((V)(0.3))).V, ((V)("io"))), "wait", ref _ic[599], ((V)(260D))), "to", ref _ic[600], ((V)(220D)), NewObj(1).Put("lx", ((V)(0.6))).V, ((V)("io"))), "wait", ref _ic[601], ((V)(240D)));
found_1419 = GetC(t_1417, "t", ref _ic[602]);
InvokeC(InvokeC(t_1417, "to", ref _ic[603], ((V)(200D)), NewObj(9).Put("wide", ((V)(0.9))).Put("open", ((V)(0.35))).Put("mw", ((V)(0.6))).Put("armL", ((V)(22D))).Put("armR", ((V)(40D))).Put("pitch", ((V)(0D))).Put("ly", ((V)(0D))).Put("lx", ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("o"))), "wait", ref _ic[604], ((V)(320D)));
turn_1420 = GetC(t_1417, "t", ref _ic[605]);
InvokeC(t_1417, "to", ref _ic[607], ((V)(380D)), Call(o_10, V.Undef, NewObj(12).Put("armR", ((V)(150D))).Put("hRx", ((V)(1D))).Put("hRy", ((V)((-4D)))).Put("armL", ((V)(20D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("lift", ((V)(2.4))).Put("sq", ((V)((-0.06)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.5))).Put("wide", ((V)(0.5))).V, GetC(X_1415, "cheer", ref _ic[606])), ((V)("o")));
if (Truthy(GetC(X_1415, "cheerFx", ref _ic[608]))) {
InvokeSpread(t_1417, "fx", new ArrBuilder().Spread(GetC(X_1415, "cheerFx", ref _ic[609])).V);
} else {
InvokeC(t_1417, "fx", ref _ic[610], ((V)("spark")), ((V)("pawR")), ((V)(4D)));
}
InvokeC(InvokeC(InvokeC(t_1417, "to", ref _ic[611], ((V)(200D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.04))).V, ((V)("i"))), "to", ref _ic[612], ((V)(200D)), NewObj(1).Put("sq", ((V)(0D))).V), "wait", ref _ic[613], ((V)(500D)));
InvokeC(InvokeC(InvokeC(t_1417, "to", ref _ic[614], ((V)(220D)), NewObj(4).Put("x", ((V)((-1.4)))).Put("tilt", ((V)((-6D)))).Put("armR", ((V)(110D))).Put("open", ((V)(0.3))).V, ((V)("o"))), "to", ref _ic[615], ((V)(260D)), NewObj(2).Put("x", ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("io"))), "wait", ref _ic[616], ((V)(200D)));
a_1421 = Add(found_1419, ((V)(150D)));
b_1422 = Add(GetC(t_1417, "t", ref _ic[617]), ((V)(200D)));
InvokeC(t_1417, "back", ref _ic[618], ((V)(320D)));
st_1423 = InvokeC(t_1417, "out", ref _ic[619], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(180D))).V);
Set(st_1423, "turn", turn_1420);
Set(st_1423, "prop", Fn((V _arrowThis1435, int _argc1427, V I_1433, V tt_1434, V _a1431, V _a1432, V[] _rest1428) => {
V W_1436 = default;
double k_1437 = 0;
W_1436 = GetC(I_1433, "W", ref _ic[620]);
if (((!(Truthy(W_1436)) || !(Truthy(GetC(W_1436, "pawR", ref _ic[621])))) || !(IsFiniteV(GetIdx(GetC(W_1436, "pawR", ref _ic[622]), 0D))))) {
return ((V)(""));
}
k_1437 = (H1334(ToNum(tt_1434), ToNum(a_1421), ToNum(b_1422), 200D) * ToNum(Call(facing_87, V.Undef, I_1433)));
if ((k_1437 < 0.02)) {
return ((V)(""));
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H692(ToNum(GetIdx(GetC(W_1436, "pawR", ref _ic[623]), 0D)))).S(" ").N(H692((ToNum(GetIdx(GetC(W_1436, "pawR", ref _ic[624]), 1D)) - 3D))).S(") scale(").N(H692((k_1437 * 3.2))).S(")\">").V(IC_1418).S("</g>").End()));
return default;
}, 2, "", true));
return st_1423;
return default;
}, 2, "fridgeMove", false);
playBuild_94 = Fn((V _self1438, int _argc1439, V key_1445, V X_1446, V _a1443, V _a1444, V[] _rest1440) => {
V P_1447 = default;
V nm_1448 = default;
V S_1449 = default;
V SB_1450 = default;
V sig_1451 = default;
V ksig_1452 = default;
V SW_1453 = default;
V RD_1454 = default;
V CK_1455 = default;
if (_self1438.IsNullish) _self1438 = GlobalV;
X_1446 = Call(o_10, V.Undef, (GetK(WX_29, key_1445) is var _t1456 && Truthy(_t1456) ? _t1456 : NewObj(0).V), (X_1446 is var _t1457 && Truthy(_t1457) ? _t1457 : NewObj(0).V));
P_1447 = (GetK(PROF_35, key_1445) is var _t1458 && Truthy(_t1458) ? _t1458 : NewObj(0).V);
nm_1448 = Fn((V _arrowThis1466, int _argc1459, V n_1465, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
return (Truthy(key_1445) ? ((V)(JsStrBuf.Begin().V(n_1465).S("@").V(key_1445).End())) : n_1465);
}, 1, "", true);
S_1449 = NewObj(0).V;
SB_1450 = Call(o_10, V.Undef, SIT0_17, (GetC(P_1447, "pose", ref _ic[625]) is var _t1467 && Truthy(_t1467) ? _t1467 : NewObj(0).V));
sig_1451 = (GetC(X_1446, "p", ref _ic[626]) is var _t1477 && Truthy(_t1477) ? _t1477 : InvokeC((GetC(P_1447, "f", ref _ic[627]) is var _t1476 && Truthy(_t1476) ? _t1476 : Arr()), "find", ref _ic[628], Fn((V _arrowThis1475, int _argc1468, V f_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
return (string.Equals(Typeof(f_1474), "function") ? V.True : V.False);
}, 1, "", true)));
ksig_1452 = (GetC(X_1446, "k", ref _ic[629]) is var _t1478 && Truthy(_t1478) ? _t1478 : sig_1451);
SW_1453 = Call(o_10, V.Undef, SB_1450, SWG0_75, (GetC(X_1446, "sp", ref _ic[630]) is var _t1479 && Truthy(_t1479) ? _t1479 : NewObj(0).V));
RD_1454 = Call(o_10, V.Undef, SB_1450, RID0_76, (GetC(X_1446, "rp", ref _ic[631]) is var _t1480 && Truthy(_t1480) ? _t1480 : NewObj(0).V));
CK_1455 = Call(o_10, V.Undef, CK0_77, (GetC(X_1446, "cp", ref _ic[632]) is var _t1481 && Truthy(_t1481) ? _t1481 : NewObj(0).V));
InvokeC(Arr(Arr(((V)("swing")), SW_1453), Arr(((V)("ride")), RD_1454)), "forEach", ref _ic[633], Fn((V _arrowThis1493, int _argc1482, V _a1484, V _a1485, V _a1486, V _a1487, V[] _rest1483) => {
V k_1490 = default;
V B_1492 = default;
{ V _t1488 = ListOf(_a1484);
{ V _t1489 = GetIdx(_t1488, 0D);
k_1490 = _t1489; }
{ V _t1491 = GetIdx(_t1488, 1D);
B_1492 = _t1491; }
}
SetK(S_1449, Call(nm_1448, V.Undef, ((V)(JsStrBuf.Begin().V(k_1490).S("in").End()))), Call(playIn_82, V.Undef, B_1492, P_1447, k_1490));
SetK(S_1449, Call(nm_1448, V.Undef, k_1490), Call(playHold_81, V.Undef, B_1492, X_1446, k_1490, sig_1451));
SetK(S_1449, Call(nm_1448, V.Undef, ((V)(JsStrBuf.Begin().V(k_1490).S("out").End()))), Call(playOut_83, V.Undef, B_1492, P_1447, k_1490));
return default;
}, 1, "", true));
SetK(S_1449, Call(nm_1448, V.Undef, ((V)("cookin"))), Call(cookIn_90, V.Undef, CK_1455));
SetK(S_1449, Call(nm_1448, V.Undef, ((V)("cook"))), Call(cookHold_91, V.Undef, CK_1455, X_1446, ksig_1452));
SetK(S_1449, Call(nm_1448, V.Undef, ((V)("fridge"))), Call(fridgeMove_92, V.Undef, X_1446, (GetC(X_1446, "sn", ref _ic[634]) is var _t1494 && Truthy(_t1494) ? _t1494 : ((V)("cookie")))));
InvokeC(R_8, "add", ref _ic[635], S_1449);
Set(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic[636]) is var _t1495 && Truthy(_t1495) ? _t1495 : NewObj(0).V), S_1449));
if (Truthy(key_1445)) {
SetK(PLY_93, key_1445, X_1446);
}
return default;
}, 2, "playBuild", false);
bHold_101 = Fn((V _self1496, int _argc1497, V B_1503, V ord_1504, V BK_1505, V X_1506, V[] _rest1498) => {
V t_1510 = default;
V v_1511 = default;
V bt_1512 = default;
V rec_1513 = default;
V st_1514 = default;
V sig_1507 = default;
V gaps_1508 = default;
V ex_1509 = default;
if (_self1496.IsNullish) _self1496 = GlobalV;
sig_1507 = (_argc1497 > 4 ? _rest1498[0] : V.Undef);
gaps_1508 = (_argc1497 > 5 ? _rest1498[1] : V.Undef);
ex_1509 = (_argc1497 > 6 ? _rest1498[2] : V.Undef);
t_1510 = Call(TL_11, V.Undef, B_1503);
v_1511 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, B_1503), "forEach", ref _ic[637], Fn((V _arrowThis1522, int _argc1515, V p_1521, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
return SetK(v_1511, p_1521, GetK(B_1503, p_1521));
}, 1, "", true));
InvokeC(t_1510, "to", ref _ic[638], ((V)(10D)), v_1511);
bt_1512 = Arr();
rec_1513 = NewObj(0).V;
InvokeC(ord_1504, "forEach", ref _ic[644], Fn((V _arrowThis1531, int _argc1523, V n_1529, V i_1530, V _a1527, V _a1528, V[] _rest1524) => {
V a_1532 = default;
InvokeC(t_1510, "wait", ref _ic[640], GetIdx(gaps_1508, (ToNum(i_1530) % ToNum(GetC(gaps_1508, "length", ref _ic[639])))));
a_1532 = GetC(t_1510, "t", ref _ic[641]);
if (SEqS(n_1529, "sig")) {
if (!(Truthy(sig_1507))) {
return default;
}
Call(sig_1507, V.Undef, t_1510);
} else {
if (Truthy(GetK(BK_1505, n_1529))) {
InvokeK(BK_1505, n_1529, t_1510, X_1506, rec_1513);
} else {
InvokeK(BEAT_16, n_1529, t_1510);
}
}
InvokeC(bt_1512, "push", ref _ic[643], Arr(n_1529, a_1532, GetC(t_1510, "t", ref _ic[642])));
return default;
}, 2, "", true));
InvokeC(t_1510, "wait", ref _ic[645], ((V)(900D)));
st_1514 = InvokeC(t_1510, "out", ref _ic[646], Call(o_10, V.Undef, NewObj(3).Put("breathe", ((V)(0.6))).Put("look", (false ? V.True : V.False)).Put("blend", ((V)(460D))).V, (ex_1509 is var _t1533 && Truthy(_t1533) ? _t1533 : NewObj(0).V)), (true ? V.True : V.False));
Set(st_1514, "beats", bt_1512);
Set(st_1514, "rec", rec_1513);
return st_1514;
return default;
}, 7, "bHold", false);
brushProp_106 = Fn((V _self1534, int _argc1535, V st_1541, V col_1542, V _a1539, V _a1540, V[] _rest1536) => {
V BRU_1543 = default;
if (_self1534.IsNullish) _self1534 = GlobalV;
BRU_1543 = Fn((V _arrowThis1551, int _argc1544, V L_1550, V _a1547, V _a1548, V _a1549, V[] _rest1545) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-3\" y=\"-1.2\" width=\"").N(H692(ToNum(Add(L_1550, ((V)(3D)))))).S("\" height=\"2.4\" rx=\"1.2\" fill=\"").V(col_1542).S("\" stroke=\"").V(Call(shade_42, V.Undef, col_1542, ((V)(0.7)))).S("\" stroke-width=\"0.45\"/><path d=\"M-1.6-0.5H").N(H692((ToNum(L_1550) - 6D))).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.45\" stroke-linecap=\"round\"/><rect x=\"").N(H692((ToNum(L_1550) - 4.6))).S("\" y=\"-4.4\" width=\"4.6\" height=\"3.4\" rx=\"0.8\" fill=\"#ffffff\" stroke=\"#b9c6d6\" stroke-width=\"0.45\"/><path d=\"M").N(H692((ToNum(L_1550) - 3.6))).S(" -4.2V-1.4M").N(H692((ToNum(L_1550) - 2.3))).S(" -4.2V-1.4M").N(H692((ToNum(L_1550) - 1D))).S(" -4.2V-1.4\" stroke=\"#d6e2ee\" stroke-width=\"0.4\"/>").End()));
}, 1, "", true);
return Fn((V _arrowThis1560, int _argc1552, V I_1558, V tt_1559, V _a1556, V _a1557, V[] _rest1553) => {
V W_1561 = default;
V f0_1562 = default;
double tl_1563 = 0;
V p_1564 = default;
Tup M_1565 = default;
double fm_1566 = 0;
double dx_1567 = 0;
double dy_1568 = 0;
V d_1569 = default;
V h_1570 = default;
W_1561 = GetC(I_1558, "W", ref _ic[647]);
if ((!(Truthy(W_1561)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1561, "pawR", ref _ic[648])))))) {
return ((V)(""));
}
f0_1562 = Call(facing_87, V.Undef, I_1558);
if (LtN(f0_1562, 0.02)) {
return ((V)(""));
}
tl_1563 = (ToNum(tt_1559) % ToNum(GetC(st_1541, "loop", ref _ic[649])));
p_1564 = GetC(W_1561, "pawR", ref _ic[650]);
M_1565 = (Truthy(Call(okp_95, V.Undef, GetC(W_1561, "mouth", ref _ic[651]))) ? Tup.Of(GetC(W_1561, "mouth", ref _ic[652])) : new Tup(((V)((ToNum(GetIdx(p_1564, 0D)) - 8D))), GetIdx(p_1564, 1D)));
fm_1566 = 0D;
{
foreach (V _k1571 in new JsIter(GetC(st_1541, "beats", ref _ic[653]))) {
V n_1572 = default;
V a_1573 = default;
V b_1574 = default;
{ V _t1575 = ListOf(_k1571);
{ V _t1576 = GetIdx(_t1575, 0D);
n_1572 = _t1576; }
{ V _t1577 = GetIdx(_t1575, 1D);
a_1573 = _t1577; }
{ V _t1578 = GetIdx(_t1575, 2D);
b_1574 = _t1578; }
}
double u_1579 = 0;
if (Lt(((V)(tl_1563)), a_1573)) {
break;
}
u_1579 = Min(1D, ((Min(tl_1563, ToNum(b_1574)) - ToNum(a_1573)) / 900D));
if ((SEqS(n_1572, "brush") || SEqS(n_1572, "side"))) {
fm_1566 = Max(fm_1566, u_1579);
} else {
if (SEqS(n_1572, "spit")) {
fm_1566 = (fm_1566 * (1D - H1338((((tl_1563 - ToNum(a_1573)) - 300D) / 180D))));
}
}
}
}
dx_1567 = (ToNum(M_1565.Get(0)) - ToNum(GetIdx(p_1564, 0D)));
dy_1568 = (ToNum(M_1565.Get(1)) - ToNum(GetIdx(p_1564, 1D)));
d_1569 = (((V)(Hypot(dx_1567, dy_1568))) is var _t1580 && Truthy(_t1580) ? _t1580 : ((V)(1D)));
h_1570 = Call(G_100, V.Undef, GetIdx(p_1564, 0D), GetIdx(p_1564, 1D), ((V)(((FdLibm.Atan2(dy_1568, dx_1567) * 180D) / System.Math.PI))), ((V)(1D)), Call(BRU_1543, V.Undef, Call(cl_39, V.Undef, Add(d_1569, ((V)(2D))), ((V)(9D)), ((V)(17D)))), f0_1562);
if ((fm_1566 > 0.03)) {
JsStrBuf fo_1581 = null;
fo_1581 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.6))), Arr(((V)((-1.8))), ((V)(0.7)), ((V)(1.2))), Arr(((V)(1.9)), ((V)(0.5)), ((V)(1.3))), Arr(((V)((-0.6))), ((V)(1.6)), ((V)(1D))), Arr(((V)(0.9)), ((V)((-0.9))), ((V)(0.9)))), "forEach", ref _ic[654], Fn((V _arrowThis1596, int _argc1582, V _a1584, V i_1588, V _a1586, V _a1587, V[] _rest1583) => {
double rr_1597 = 0;
V x_1591 = default;
V y_1593 = default;
V r_1595 = default;
{ V _t1589 = ListOf(_a1584);
{ V _t1590 = GetIdx(_t1589, 0D);
x_1591 = _t1590; }
{ V _t1592 = GetIdx(_t1589, 1D);
y_1593 = _t1592; }
{ V _t1594 = GetIdx(_t1589, 2D);
r_1595 = _t1594; }
}
rr_1597 = (((1.8 * ToNum(r_1595)) * fm_1566) * (0.9 + (0.12 * FdLibm.Sin(((ToNum(tt_1559) / 90D) + (ToNum(i_1588) * 2D))))));
if ((rr_1597 > 0.2)) {
fo_1581.V(Call(ci_43, V.Undef, ((V)(H692(ToNum(Add(M_1565.Get(0), ((V)(((1.8 * ToNum(x_1591)) * (0.6 + (fm_1566 * 0.5)))))))))), ((V)(H692(ToNum(Add(Add(M_1565.Get(1), ((V)(1.4))), ((V)((1.6 * ToNum(y_1593))))))))), ((V)(H692(rr_1597))), ((V)("#ffffff")), ((V)("#cfe6f6"))));
}
return default;
}, 2, "", true));
h_1570 = ((V)(JsStrBuf.Begin().V(h_1570).S("<g opacity=\"").N(H692((0.95 * ToNum(f0_1562)))).S("\">").S(fo_1581.Str).S("</g>").End()));
}
return h_1570;
return default;
}, 2, "", true);
return default;
}, 2, "brushProp", false);
dineProp_108 = Fn((V _self1598, int _argc1599, V st_1605, V icon_1606, V md_1607, V _a1604, V[] _rest1600) => {
V IC_1608 = default;
if (_self1598.IsNullish) _self1598 = GlobalV;
IC_1608 = (GetK(ICON_45, icon_1606) is var _t1609 && Truthy(_t1609) ? _t1609 : GetC(ICON_45, "cookie", ref _ic[655]));
return Fn((V _arrowThis1618, int _argc1610, V I_1616, V tt_1617, V _a1614, V _a1615, V[] _rest1611) => {
V W_1619 = default;
V f0_1620 = default;
double tl_1621 = 0;
double k_1622 = 0;
V x_1623 = default;
V y_1624 = default;
V h_1625 = default;
V sb_1626 = default;
W_1619 = GetC(I_1616, "W", ref _ic[656]);
if (((!(Truthy(W_1619)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1619, "pawR", ref _ic[657]))))) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1619, "pawL", ref _ic[658])))))) {
return ((V)(""));
}
f0_1620 = Call(facing_87, V.Undef, I_1616);
if (LtN(f0_1620, 0.02)) {
return ((V)(""));
}
tl_1621 = (ToNum(tt_1617) % ToNum(GetC(st_1605, "loop", ref _ic[659])));
k_1622 = Max(0.35, (1D - (ToNum(Call(cnt_98, V.Undef, GetC(GetC(st_1605, "rec", ref _ic[660]), "bite", ref _ic[661]), ((V)(0D)), ((V)(tl_1621)))) * 0.2)));
x_1623 = V.Undef;
y_1624 = V.Undef;
if (SEqS(md_1607, "lap")) {
V B_1627 = default;
B_1627 = (Truthy(Call(okp_95, V.Undef, GetC(W_1619, "belly", ref _ic[664]))) ? GetC(W_1619, "belly", ref _ic[662]) : (GetC(W_1619, "body", ref _ic[663]) is var _t1628 && Truthy(_t1628) ? _t1628 : Arr(((V)(50D)), ((V)(80D)))));
x_1623 = GetIdx(B_1627, 0D);
y_1624 = Add(GetIdx(B_1627, 1D), ((V)(3D)));
} else {
if (Truthy(((SEqS(md_1607, "two") ? V.True : V.False) is var _t1629 && Truthy(_t1629) ? _t1629 : GetC(I_1616, "foodMid", ref _ic[665])))) {
x_1623 = ((V)((ToNum(Add(GetIdx(GetC(W_1619, "pawL", ref _ic[666]), 0D), GetIdx(GetC(W_1619, "pawR", ref _ic[667]), 0D))) / 2D)));
y_1624 = ((V)(((ToNum(Add(GetIdx(GetC(W_1619, "pawL", ref _ic[668]), 1D), GetIdx(GetC(W_1619, "pawR", ref _ic[669]), 1D))) / 2D) - 2D)));
} else {
x_1623 = GetIdx(GetC(W_1619, "pawR", ref _ic[670]), 0D);
y_1624 = ((V)((ToNum(GetIdx(GetC(W_1619, "pawR", ref _ic[671]), 1D)) - 2.5)));
}
}
h_1625 = Call(G_100, V.Undef, x_1623, ((V)((ToNum(y_1624) - 2D))), ((V)(0D)), ((V)((4D * k_1622))), IC_1608, f0_1620);
sb_1626 = InvokeC(GetC(st_1605, "beats", ref _ic[672]), "find", ref _ic[673], Fn((V _arrowThis1637, int _argc1630, V b_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
return (((SEqS(GetIdx(b_1636, 0D), "sip") && Ge(((V)(tl_1621)), GetIdx(b_1636, 1D))) && Le(((V)(tl_1621)), GetIdx(b_1636, 2D))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(sb_1626)) {
double u_1638 = 0;
u_1638 = H1334(tl_1621, ToNum(GetIdx(sb_1626, 1D)), ToNum(GetIdx(sb_1626, 2D)), 220D);
if ((u_1638 > 0.02)) {
h_1625 = Add(h_1625, Call(G_100, V.Undef, GetIdx(GetC(W_1619, "pawL", ref _ic[674]), 0D), ((V)((ToNum(GetIdx(GetC(W_1619, "pawL", ref _ic[675]), 1D)) - 4D))), ((V)((-10D))), ((V)((3.8 * u_1638))), GetC(ICON_45, "cup", ref _ic[676]), f0_1620));
}
}
return h_1625;
return default;
}, 2, "", true);
return default;
}, 3, "dineProp", false);
fishProp_113 = Fn((V _self1639, int _argc1640, V st_1646, V icon_1647, V _a1644, V _a1645, V[] _rest1641) => {
V IC_1648 = default;
V R0_1649 = default;
if (_self1639.IsNullish) _self1639 = GlobalV;
IC_1648 = (GetK(ICON_45, icon_1647) is var _t1650 && Truthy(_t1650) ? _t1650 : GetC(ICON_45, "fish", ref _ic[677]));
R0_1649 = GetC(st_1646, "rec", ref _ic[678]);
return Fn((V _arrowThis1659, int _argc1651, V I_1657, V tt_1658, V _a1655, V _a1656, V[] _rest1652) => {
V W_1660 = default;
double tl_1661 = 0;
V p_1662 = default;
V gx_1663 = default;
V gy_1664 = default;
Tup Wp_1665 = default;
double ang_1666 = 0;
double bend_1667 = 0;
JsStrBuf mode_1668 = null;
V E_1669 = default;
double fly_1670 = 0;
double cat_1671 = 0;
V C_1672 = default;
V Rl_1673 = default;
V Ct_1674 = default;
double an_1675 = 0;
double Ln_1676 = 0;
Tup tip_1677 = default;
double nx_1678 = 0;
double ny_1679 = 0;
Tup cp_1680 = default;
V hang_1681 = default;
JsStrBuf h_1682 = null;
double sag_1683 = 0;
W_1660 = GetC(I_1657, "W", ref _ic[679]);
if ((!(Truthy(W_1660)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1660, "pawR", ref _ic[680])))))) {
return ((V)(""));
}
tl_1661 = (ToNum(tt_1658) % ToNum(GetC(st_1646, "loop", ref _ic[681])));
p_1662 = GetC(W_1660, "pawR", ref _ic[682]);
{ Tup _t1684 = CallT(gnd_96, V.Undef, I_1657).Listed();
gx_1663 = _t1684.Get(0);
gy_1664 = _t1684.Get(1);
}
Wp_1665 = new Tup(Add(Call(rside_97, V.Undef, I_1657, gx_1663), ((V)(22D))), ((V)(((ToNum(gy_1664) - 2D) + (FdLibm.Sin((ToNum(tt_1658) / 420D)) * 0.6)))));
ang_1666 = (-40D);
bend_1667 = 0D;
mode_1668 = JsStrBuf.Local("tip");
E_1669 = V.Null;
fly_1670 = 0D;
cat_1671 = 0D;
C_1672 = GetIdx((GetC(R0_1649, "cast", ref _ic[683]) is var _t1685 && Truthy(_t1685) ? _t1685 : Arr()), 0D);
Rl_1673 = GetIdx((GetC(R0_1649, "reel", ref _ic[684]) is var _t1686 && Truthy(_t1686) ? _t1686 : Arr()), 0D);
Ct_1674 = GetIdx((GetC(R0_1649, "catch", ref _ic[685]) is var _t1687 && Truthy(_t1687) ? _t1687 : Arr()), 0D);
if (Truthy((C_1672 is var _t1688 && !Truthy(_t1688) ? _t1688 : (Ge(((V)(tl_1661)), GetIdx(C_1672, 0D)) ? V.True : V.False)))) {
if (Lt(((V)(tl_1661)), GetIdx(C_1672, 1D))) {
ang_1666 = H1689((-40D), (-122D), H1338(((tl_1661 - ToNum(GetIdx(C_1672, 0D))) / (ToNum(GetIdx(C_1672, 1D)) - ToNum(GetIdx(C_1672, 0D))))));
} else {
ang_1666 = H1689((-122D), (-30D), H1338(((tl_1661 - ToNum(GetIdx(C_1672, 1D))) / 180D)));
fly_1670 = H686(((tl_1661 - ToNum(GetIdx(C_1672, 1D))) / 650D), 0D, 1D);
mode_1668.Set(((fly_1670 < 1D) ? "fly" : "water"));
}
}
if (Truthy((Rl_1673 is var _t1693 && !Truthy(_t1693) ? _t1693 : (Ge(((V)(tl_1661)), GetIdx(Rl_1673, 0D)) ? V.True : V.False)))) {
double u_1694 = 0;
u_1694 = H686(((tl_1661 - ToNum(GetIdx(Rl_1673, 0D))) / (ToNum(GetIdx(Rl_1673, 1D)) - ToNum(GetIdx(Rl_1673, 0D)))), 0D, 1D);
ang_1666 = ((-52D) + (FdLibm.Sin((tl_1661 / 90D)) * 3D));
bend_1667 = (4D + FdLibm.Sin((tl_1661 / 70D)));
mode_1668.Set("reel");
fly_1670 = u_1694;
}
if (Truthy((Rl_1673 is var _t1695 && !Truthy(_t1695) ? _t1695 : (Gt(((V)(tl_1661)), GetIdx(Rl_1673, 1D)) ? V.True : V.False)))) {
ang_1666 = (-60D);
bend_1667 = 3D;
mode_1668.Set("tip");
}
if (Truthy((Ct_1674 is var _t1696 && !Truthy(_t1696) ? _t1696 : (Ge(((V)(tl_1661)), GetIdx(Ct_1674, 0D)) ? V.True : V.False)))) {
ang_1666 = H1689((-60D), (-84D), H1338(((tl_1661 - ToNum(GetIdx(Ct_1674, 0D))) / 300D)));
bend_1667 = 1.5;
mode_1668.Set((Lt(((V)(tl_1661)), GetIdx(Ct_1674, 1D)) ? "catch" : "tip"));
cat_1671 = H1334(tl_1661, ToNum(Add(GetIdx(Ct_1674, 0D), ((V)(120D)))), ToNum(GetIdx(Ct_1674, 1D)), 260D);
if (Gt(((V)(tl_1661)), GetIdx(Ct_1674, 1D))) {
ang_1666 = H1689((-84D), (-40D), H1338(((tl_1661 - ToNum(GetIdx(Ct_1674, 1D))) / 400D)));
}
}
an_1675 = ((ang_1666 * System.Math.PI) / 180D);
Ln_1676 = 42D;
tip_1677 = new Tup(Add(GetIdx(p_1662, 0D), ((V)((FdLibm.Cos(an_1675) * Ln_1676)))), Add(GetIdx(p_1662, 1D), ((V)((FdLibm.Sin(an_1675) * Ln_1676)))));
nx_1678 = (-FdLibm.Sin(an_1675));
ny_1679 = FdLibm.Cos(an_1675);
cp_1680 = new Tup(((V)(((ToNum(Add(GetIdx(p_1662, 0D), tip_1677.Get(0))) / 2D) + (nx_1678 * bend_1667)))), ((V)(((ToNum(Add(GetIdx(p_1662, 1D), tip_1677.Get(1))) / 2D) + (ny_1679 * bend_1667)))));
hang_1681 = Arr(tip_1677.Get(0), Add(tip_1677.Get(1), ((V)(10D))));
if (string.Equals(mode_1668.Str, "fly")) {
E_1669 = Arr(Call(lerp_99, V.Undef, tip_1677.Get(0), Wp_1665.Get(0), ((V)(fly_1670))), ((V)((ToNum(Call(lerp_99, V.Undef, tip_1677.Get(1), Wp_1665.Get(1), ((V)(fly_1670)))) - (FdLibm.Sin((System.Math.PI * fly_1670)) * 22D)))));
} else {
if (string.Equals(mode_1668.Str, "water")) {
V nb_1697 = default;
E_1669 = Arr(Wp_1665.Get(0), Wp_1665.Get(1));
nb_1697 = InvokeC((GetC(R0_1649, "nib", ref _ic[686]) is var _t1706 && Truthy(_t1706) ? _t1706 : Arr()), "find", ref _ic[687], Fn((V _arrowThis1705, int _argc1698, V n_1704, V _a1701, V _a1702, V _a1703, V[] _rest1699) => {
return ((Ge(((V)(tl_1661)), n_1704) && Lt(((V)(tl_1661)), Add(n_1704, ((V)(700D))))) ? V.True : V.False);
}, 1, "", true));
if (!nb_1697.IsNullish) {
OpSetK(E_1669, ((V)(1D)), 0, ((V)((3D * System.Math.Abs(FdLibm.Sin(((tl_1661 - ToNum(nb_1697)) / 115D)))))));
}
} else {
if (string.Equals(mode_1668.Str, "reel")) {
E_1669 = Arr(Call(lerp_99, V.Undef, Wp_1665.Get(0), GetIdx(hang_1681, 0D), ((V)(fly_1670))), Call(lerp_99, V.Undef, Wp_1665.Get(1), GetIdx(hang_1681, 1D), ((V)(fly_1670))));
} else {
E_1669 = hang_1681;
}
}
}
h_1682 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M").N(H692(ToNum(GetIdx(p_1662, 0D)))).S(" ").N(H692(ToNum(GetIdx(p_1662, 1D)))).S("Q").N(H692(ToNum(cp_1680.Get(0)))).S(" ").N(H692(ToNum(cp_1680.Get(1)))).S(" ").N(H692(ToNum(tip_1677.Get(0)))).S(" ").N(H692(ToNum(tip_1677.Get(1)))).S("\" stroke=\"#8a5a2c\" stroke-width=\"1.7\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M").N(H692(ToNum(Add(GetIdx(p_1662, 0D), ((V)((FdLibm.Cos(an_1675) * 30D))))))).S(" ").N(H692(ToNum(Add(GetIdx(p_1662, 1D), ((V)((FdLibm.Sin(an_1675) * 30D))))))).S("L").N(H692(ToNum(tip_1677.Get(0)))).S(" ").N(H692(ToNum(tip_1677.Get(1)))).S("\" stroke=\"#b07a42\" stroke-width=\"1\" fill=\"none\" stroke-linecap=\"round\"/>").End());
h_1682.V(Call(ci_43, V.Undef, ((V)(H692(ToNum(Add(Add(GetIdx(p_1662, 0D), ((V)((FdLibm.Cos(an_1675) * 4D)))), ((V)((nx_1678 * 2.6)))))))), ((V)(H692(ToNum(Add(Add(GetIdx(p_1662, 1D), ((V)((FdLibm.Sin(an_1675) * 4D)))), ((V)((ny_1679 * 2.6)))))))), ((V)(2.2)), ((V)("#c9c9d6")), ((V)("#6a6a80"))));
sag_1683 = (string.Equals(mode_1668.Str, "water") ? 8D : 2D);
h_1682.S("<path d=\"M").N(H692(ToNum(tip_1677.Get(0)))).S(" ").N(H692(ToNum(tip_1677.Get(1)))).S("Q").N(H692((ToNum(Add(tip_1677.Get(0), GetIdx(E_1669, 0D))) / 2D))).S(" ").N(H692(((ToNum(Add(tip_1677.Get(1), GetIdx(E_1669, 1D))) / 2D) + sag_1683))).S(" ").N(H692(ToNum(GetIdx(E_1669, 0D)))).S(" ").N(H692(ToNum(GetIdx(E_1669, 1D)))).S("\" stroke=\"#5a6a7a\" stroke-width=\"0.45\" fill=\"none\" opacity=\"0.85\"/>");
if (string.Equals(mode_1668.Str, "water")) {
h_1682.S("<ellipse cx=\"").N(H692(ToNum(GetIdx(E_1669, 0D)))).S("\" cy=\"").N(H692(ToNum(Add(Wp_1665.Get(1), ((V)(2D)))))).S("\" rx=\"").N(H692((5D + (FdLibm.Sin((ToNum(tt_1658) / 300D)) * 1.5)))).S("\" ry=\"1.5\" fill=\"none\" stroke=\"#8fd3ff\" stroke-width=\"0.6\" opacity=\"0.9\"/>");
}
if ((cat_1671 > 0.02)) {
h_1682.V(Call(G_100, V.Undef, GetIdx(E_1669, 0D), Add(GetIdx(E_1669, 1D), ((V)(5D))), ((V)(((FdLibm.Sin((ToNum(tt_1658) / 110D)) * 18D) + 70D))), ((V)((4D * cat_1671))), IC_1648));
}
if ((!string.Equals(mode_1668.Str, "catch") || (cat_1671 < 0.5))) {
h_1682.S("<path d=\"M").N(H692((ToNum(GetIdx(E_1669, 0D)) - 2.1))).S(" ").N(H692(ToNum(GetIdx(E_1669, 1D)))).S("A2.1 2.1 0 0 1 ").N(H692(ToNum(Add(GetIdx(E_1669, 0D), ((V)(2.1)))))).S(" ").N(H692(ToNum(GetIdx(E_1669, 1D)))).S("Z\" fill=\"#e8483c\" stroke=\"#b8302a\" stroke-width=\"0.35\"/><path d=\"M").N(H692((ToNum(GetIdx(E_1669, 0D)) - 2.1))).S(" ").N(H692(ToNum(GetIdx(E_1669, 1D)))).S("A2.1 2.1 0 0 0 ").N(H692(ToNum(Add(GetIdx(E_1669, 0D), ((V)(2.1)))))).S(" ").N(H692(ToNum(GetIdx(E_1669, 1D)))).S("Z\" fill=\"#ffffff\" stroke=\"#c9c9d6\" stroke-width=\"0.35\"/>");
}
return ((V)(h_1682.Str));
return default;
}, 2, "", true);
return default;
}, 2, "fishProp", false);
sunProp_116 = Fn((V _self1707, int _argc1708, V st_1714, V _a1711, V _a1712, V _a1713, V[] _rest1709) => {
if (_self1707.IsNullish) _self1707 = GlobalV;
return Fn((V _arrowThis1723, int _argc1715, V I_1721, V tt_1722, V _a1719, V _a1720, V[] _rest1716) => {
V P_1724 = default;
V W_1725 = default;
V k_1726 = default;
JsStrBuf h_1727 = null;
V f0_1728 = default;
P_1724 = (GetC(I_1721, "lastP", ref _ic[688]) is var _t1729 && Truthy(_t1729) ? _t1729 : NewObj(0).V);
W_1725 = (GetC(I_1721, "W", ref _ic[689]) is var _t1730 && Truthy(_t1730) ? _t1730 : NewObj(0).V);
k_1726 = Call(cl_39, V.Undef, (GetC(P_1724, "shd", ref _ic[691]) is var _t1732 && Truthy(_t1732) ? _t1732 : ((V)(0D))), ((V)(0D)), ((V)(1D)));
h_1727 = JsStrBuf.Local("");
f0_1728 = Call(facing_87, V.Undef, I_1721);
if ((GtN(k_1726, 0.02) && GtN(f0_1728, 0.05))) {
V a_1733 = default;
V b_1734 = default;
a_1733 = GetC(W_1725, "eyeL", ref _ic[692]);
b_1734 = GetC(W_1725, "eyeR", ref _ic[693]);
if (Truthy((Call(okp_95, V.Undef, a_1733) is var _t1735 && Truthy(_t1735) ? _t1735 : Call(okp_95, V.Undef, b_1734)))) {
double mx_1736 = 0;
double my_1737 = 0;
double d_1738 = 0;
double s_1739 = 0;
double dn_1740 = 0;
if (!(Truthy(Call(okp_95, V.Undef, a_1733)))) {
a_1733 = b_1734;
}
if (!(Truthy(Call(okp_95, V.Undef, b_1734)))) {
b_1734 = a_1733;
}
mx_1736 = (ToNum(Add(GetIdx(a_1733, 0D), GetIdx(b_1734, 0D))) / 2D);
my_1737 = (ToNum(Add(GetIdx(a_1733, 1D), GetIdx(b_1734, 1D))) / 2D);
d_1738 = Max(Hypot((ToNum(GetIdx(b_1734, 0D)) - ToNum(GetIdx(a_1733, 0D))), (ToNum(GetIdx(b_1734, 1D)) - ToNum(GetIdx(a_1733, 1D)))), 5D);
s_1739 = (d_1738 / 10D);
dn_1740 = (ToNum(Call(cl_39, V.Undef, (GetC(P_1724, "shu", ref _ic[695]) is var _t1742 && Truthy(_t1742) ? _t1742 : ((V)(0D))), ((V)(0D)), ((V)(1D)))) * 2.8);
h_1727.V(Call(G_100, V.Undef, ((V)(mx_1736)), ((V)((my_1737 + (dn_1740 * s_1739)))), ((V)(((FdLibm.Atan2((ToNum(GetIdx(b_1734, 1D)) - ToNum(GetIdx(a_1733, 1D))), (ToNum(GetIdx(b_1734, 0D)) - ToNum(GetIdx(a_1733, 0D)))) * 180D) / System.Math.PI))), ((V)((s_1739 * (0.6 + (0.4 * ToNum(k_1726)))))), SHADES_115, ((V)((ToNum(k_1726) * Min(1D, (ToNum(f0_1728) * 1.3)))))));
}
}
if (Truthy((st_1714 is var _t1743 && !Truthy(_t1743) ? _t1743 : Call(okp_95, V.Undef, GetC(W_1725, "pawR", ref _ic[696]))))) {
double tl_1744 = 0;
V sb_1745 = default;
tl_1744 = (ToNum(tt_1722) % ToNum(GetC(st_1714, "loop", ref _ic[697])));
sb_1745 = InvokeC(GetC(st_1714, "beats", ref _ic[698]), "find", ref _ic[699], Fn((V _arrowThis1753, int _argc1746, V q_1752, V _a1749, V _a1750, V _a1751, V[] _rest1747) => {
return (((SEqS(GetIdx(q_1752, 0D), "sip") && Ge(((V)(tl_1744)), GetIdx(q_1752, 1D))) && Le(((V)(tl_1744)), GetIdx(q_1752, 2D))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(sb_1745)) {
double u_1754 = 0;
u_1754 = H1334(tl_1744, ToNum(GetIdx(sb_1745, 1D)), ToNum(GetIdx(sb_1745, 2D)), 220D);
if ((u_1754 > 0.02)) {
h_1727.V(Call(G_100, V.Undef, GetIdx(GetC(W_1725, "pawR", ref _ic[700]), 0D), ((V)((ToNum(GetIdx(GetC(W_1725, "pawR", ref _ic[701]), 1D)) - 4D))), ((V)(0D)), ((V)((3.8 * u_1754))), GetC(ICON_45, "cup", ref _ic[702]), f0_1728));
}
}
}
return ((V)(h_1727.Str));
return default;
}, 2, "", true);
return default;
}, 1, "sunProp", false);
sunIn_117 = Fn((V _self1755, int _argc1756, V SB_1762, V SN_1763, V P_1764, V _a1761, V[] _rest1757) => {
V t_1765 = default;
V v_1766 = default;
V v2_1767 = default;
if (_self1755.IsNullish) _self1755 = GlobalV;
t_1765 = Call(TL_11, V.Undef, REST_9);
Call(enterMove_21, V.Undef, t_1765, SB_1762, (GetC(P_1764, "dn", ref _ic[703]) is var _t1768 && Truthy(_t1768) ? _t1768 : ((V)("hop"))));
v_1766 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, SB_1762), "forEach", ref _ic[704], Fn((V _arrowThis1776, int _argc1769, V p_1775, V _a1772, V _a1773, V _a1774, V[] _rest1770) => {
return SetK(v_1766, p_1775, GetK(SB_1762, p_1775));
}, 1, "", true));
InvokeC(t_1765, "to", ref _ic[705], ((V)(140D)), v_1766, ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1765, "to", ref _ic[707], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-14D)))), NewObj(3).Put("armR", ((V)(40D))).Put("shd", ((V)(0D))).Put("smile", ((V)(0.8))).V), ((V)("io"))), "to", ref _ic[708], ((V)(220D)), NewObj(3).Put("shd", ((V)(1D))).Put("sqz", ((V)(0.5))).Put("smile", ((V)(1D))).V, ((V)("o"))), "wait", ref _ic[709], ((V)(200D))), "to", ref _ic[710], ((V)(240D)), NewObj(1).Put("sqz", ((V)(0D))).V), "to", ref _ic[711], ((V)(900D)), Call(o_10, V.Undef, SN_1763, NewObj(1).Put("shd", ((V)(1D))).V), ((V)("s"))), "to", ref _ic[712], ((V)(260D)), NewObj(1).Put("sq", Add(GetC(SN_1763, "sq", ref _ic[706]), ((V)(0.05)))).V, ((V)("o")));
v2_1767 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, SN_1763), "forEach", ref _ic[713], Fn((V _arrowThis1784, int _argc1777, V p_1783, V _a1780, V _a1781, V _a1782, V[] _rest1778) => {
return SetK(v2_1767, p_1783, GetK(SN_1763, p_1783));
}, 1, "", true));
InvokeC(t_1765, "to", ref _ic[714], ((V)(300D)), v2_1767, ((V)("io")));
return InvokeC(t_1765, "out", ref _ic[715], NewObj(2).Put("next", ((V)("sun"))).Put("blend", ((V)(220D))).V);
return default;
}, 3, "sunIn", false);
sunOut_118 = Fn((V _self1785, int _argc1786, V SN_1792, V SB_1793, V P_1794, V _a1791, V[] _rest1787) => {
V t_1795 = default;
V hop_1796 = default;
V st_1797 = default;
if (_self1785.IsNullish) _self1785 = GlobalV;
t_1795 = Call(TL_11, V.Undef, SN_1792);
InvokeC(InvokeC(InvokeC(t_1795, "to", ref _ic[716], ((V)(550D)), Call(o_10, V.Undef, SB_1793, NewObj(3).Put("shd", ((V)(1D))).Put("shu", ((V)(0D))).Put("close", ((V)(0.2))).V), ((V)("io"))), "to", ref _ic[717], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-16D)))), NewObj(1).Put("armR", ((V)(44D))).V), ((V)("io"))), "to", ref _ic[718], ((V)(200D)), NewObj(2).Put("shd", ((V)(0D))).Put("wide", ((V)(0.4))).V, ((V)("o")));
InvokeC(InvokeC(t_1795, "to", ref _ic[729], ((V)(600D)), NewObj(11).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).Put("hLy", ((V)((-5D)))).Put("hRy", ((V)((-5D)))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("sq", ((V)((ToNum((GetC(SB_1793, "sq", ref _ic[727]) is var _t1802 && Truthy(_t1802) ? _t1802 : ((V)(0D)))) - 0.08)))).Put("close", ((V)(0.9))).Put("open", ((V)(0.6))).Put("pitch", Add((GetC(SB_1793, "pitch", ref _ic[728]) is var _t1803 && Truthy(_t1803) ? _t1803 : ((V)(0D))), ((V)(0.3)))).Put("wide", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[730], ((V)(420D)), NewObj(11).Put("armL", (GetC(SB_1793, "armL", ref _ic[719]) is var _t1798 && Truthy(_t1798) ? _t1798 : ((V)(0D)))).Put("armR", (GetC(SB_1793, "armR", ref _ic[720]) is var _t1799 && Truthy(_t1799) ? _t1799 : ((V)(0D)))).Put("hLy", GetC(SB_1793, "hLy", ref _ic[721])).Put("hRy", GetC(SB_1793, "hRy", ref _ic[722])).Put("hLx", GetC(SB_1793, "hLx", ref _ic[723])).Put("hRx", GetC(SB_1793, "hRx", ref _ic[724])).Put("sq", (GetC(SB_1793, "sq", ref _ic[725]) is var _t1800 && Truthy(_t1800) ? _t1800 : ((V)(0D)))).Put("close", ((V)(0D))).Put("open", ((V)(0D))).Put("pitch", (GetC(SB_1793, "pitch", ref _ic[726]) is var _t1801 && Truthy(_t1801) ? _t1801 : ((V)(0D)))).Put("smile", ((V)(1D))).V, ((V)("io")));
hop_1796 = GetC(t_1795, "t", ref _ic[731]);
Call(exitMove_22, V.Undef, t_1795, SB_1793, (GetC(P_1794, "up", ref _ic[732]) is var _t1804 && Truthy(_t1804) ? _t1804 : ((V)("hop"))));
InvokeC(t_1795, "to", ref _ic[733], ((V)(160D)), NewObj(2).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io")));
st_1797 = InvokeC(t_1795, "out", ref _ic[734], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).V);
Set(st_1797, "hop", hop_1796);
return st_1797;
return default;
}, 3, "sunOut", false);
slideMove_119 = Fn((V _self1805, int _argc1806, V P_1812, V X_1813, V _a1810, V _a1811, V[] _rest1807) => {
V t_1814 = default;
V w0_1815 = default;
V st_1816 = default;
if (_self1805.IsNullish) _self1805 = GlobalV;
t_1814 = Call(TL_11, V.Undef, REST_9);
{
double i_1817 = 0;
i_1817 = 0D;
while (true) {
if (!((i_1817 < 4D))) break;
double s_1819 = 0;
s_1819 = (NumTruthy((i_1817 % 2D)) ? (-1D) : 1D);
InvokeC(t_1814, "to", ref _ic[735], ((V)(230D)), NewObj(8).Put("footL", ((V)(((s_1819 > 0D) ? 3D : 0D)))).Put("footR", ((V)(((s_1819 > 0D) ? 0D : 3D)))).Put("lift", ((V)((1.5 + (i_1817 * 3.4))))).Put("tilt", ((V)((s_1819 * 2D)))).Put("armL", ((V)(((s_1819 > 0D) ? 64D : 22D)))).Put("armR", ((V)(((s_1819 > 0D) ? 22D : 64D)))).Put("pitch", ((V)(0.12))).Put("ly", ((V)((-0.4)))).V, ((V)("io")));
i_1817++;
}
}
InvokeC(t_1814, "to", ref _ic[736], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(6D)), ((V)(3D))), NewObj(10).Put("sit", ((V)(1D))).Put("sq", ((V)(0.1))).Put("lift", ((V)(13.5))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).Put("tilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("pitch", ((V)(0D))).Put("ly", ((V)(0D))).V), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1814, "to", ref _ic[737], ((V)(320D)), NewObj(5).Put("pitch", ((V)((-0.2)))).Put("ly", ((V)(0.9))).Put("wide", ((V)(0.7))).Put("open", ((V)(0.25))).Put("mw", ((V)(0.5))).V, ((V)("io"))), "wait", ref _ic[738], ((V)(420D))), "e", ref _ic[739], ((V)("blink")));
InvokeC(t_1814, "to", ref _ic[741], ((V)(260D)), Call(o_10, V.Undef, NewObj(13).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).Put("hLx", ((V)((-6D)))).Put("hRx", ((V)(6D))).Put("hLy", ((V)((-6D)))).Put("hRy", ((V)((-6D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.6))).Put("mw", ((V)(0.8))).Put("pitch", ((V)(0.12))).Put("ly", ((V)((-0.3)))).Put("wide", ((V)(0.5))).V, GetC(X_1813, "cheer", ref _ic[740])), ((V)("o")));
if (Truthy(GetC(X_1813, "cheerFx", ref _ic[742]))) {
InvokeSpread(t_1814, "fx", new ArrBuilder().Spread(GetC(X_1813, "cheerFx", ref _ic[743])).V);
} else {
InvokeC(t_1814, "fx", ref _ic[744], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
w0_1815 = GetC(t_1814, "t", ref _ic[745]);
InvokeC(t_1814, "to", ref _ic[746], ((V)(720D)), NewObj(9).Put("lift", ((V)(0.6))).Put("x", ((V)(5D))).Put("lean", ((V)((-1.6)))).Put("pitch", ((V)(0.28))).Put("earL", ((V)(16D))).Put("earR", ((V)((-16D)))).Put("footL", ((V)(3.4))).Put("footR", ((V)(3.4))).Put("sq", ((V)(0.04))).V, ((V)("i")));
InvokeC(InvokeC(t_1814, "to", ref _ic[747], ((V)(140D)), NewObj(4).Put("lift", ((V)(0D))).Put("sq", ((V)(0.16))).Put("x", ((V)(6D))).Put("lean", ((V)(0D))).V, ((V)("o"))), "fx", ref _ic[748], ((V)("dust")), ((V)("belly")), ((V)(4D)));
InvokeC(InvokeC(t_1814, "to", ref _ic[749], ((V)(220D)), NewObj(10).Put("sit", ((V)(0D))).Put("sq", ((V)((-0.06)))).Put("lift", ((V)(3.2))).Put("armL", ((V)(110D))).Put("armR", ((V)(110D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("pitch", ((V)(0D))).V, ((V)("o"))), "to", ref _ic[750], ((V)(200D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).V, ((V)("i")));
Invoke(InvokeC(t_1814, "to", ref _ic[751], ((V)(260D)), NewObj(12).Put("sqz", ((V)(0.8))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("wide", ((V)(0D))).Put("mw", ((V)(1D))).V, ((V)("o"))), "osc", ((V)(700D)), ((V)(4D)), NewObj(1).Put("sq", ((V)(0.03))).V, NewObj(1).Put("sq", ((V)(0D))).V, ((V)("o")));
InvokeC(t_1814, "back", ref _ic[752], ((V)(500D)));
st_1816 = InvokeC(t_1814, "out", ref _ic[753], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(180D))).V);
Set(st_1816, "whee", w0_1815);
return st_1816;
return default;
}, 2, "slideMove", false);
bounceIn_122 = Fn((V _self1820, int _argc1821, V TB_1827, V P_1828, V _a1825, V _a1826, V[] _rest1822) => {
V t_1829 = default;
V v_1830 = default;
if (_self1820.IsNullish) _self1820 = GlobalV;
t_1829 = Call(TL_11, V.Undef, REST_9);
Call(enterMove_21, V.Undef, t_1829, TB_1827, ((V)((SEqS(GetC(P_1828, "dn", ref _ic[754]), "float") ? "float" : "hop"))));
v_1830 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, TB_1827), "forEach", ref _ic[755], Fn((V _arrowThis1838, int _argc1831, V p_1837, V _a1834, V _a1835, V _a1836, V[] _rest1832) => {
return SetK(v_1830, p_1837, GetK(TB_1827, p_1837));
}, 1, "", true));
InvokeC(t_1829, "to", ref _ic[756], ((V)(160D)), v_1830, ((V)("io")));
{
double i_1839 = 0;
i_1839 = 0D;
while (true) {
if (!((i_1839 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_1829, "to", ref _ic[759], ((V)(110D)), NewObj(2).Put("sq", ((V)(0.1))).Put("lift", ((V)((-1D)))).V, ((V)("i"))), "to", ref _ic[760], ((V)(200D)), NewObj(4).Put("sq", ((V)((-0.05)))).Put("lift", ((V)(5D))).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).V, ((V)("o"))), "to", ref _ic[761], ((V)(200D)), NewObj(4).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("armL", GetC(TB_1827, "armL", ref _ic[757])).Put("armR", GetC(TB_1827, "armR", ref _ic[758])).V, ((V)("i")));
i_1839++;
}
}
return InvokeC(t_1829, "out", ref _ic[762], NewObj(2).Put("next", ((V)("bounce"))).Put("blend", ((V)(200D))).V);
return default;
}, 2, "bounceIn", false);
bounceOut_123 = Fn((V _self1841, int _argc1842, V TB_1848, V P_1849, V _a1846, V _a1847, V[] _rest1843) => {
V t_1850 = default;
V hop_1851 = default;
V st_1852 = default;
if (_self1841.IsNullish) _self1841 = GlobalV;
t_1850 = Call(TL_11, V.Undef, TB_1848);
InvokeC(InvokeC(InvokeC(InvokeC(t_1850, "to", ref _ic[763], ((V)(130D)), NewObj(2).Put("sq", ((V)(0.15))).Put("lift", ((V)((-1.4)))).V, ((V)("i"))), "to", ref _ic[764], ((V)(300D)), NewObj(4).Put("sq", ((V)((-0.1)))).Put("lift", ((V)(12D))).Put("armL", ((V)(110D))).Put("armR", ((V)(110D))).V, ((V)("o"))), "to", ref _ic[765], ((V)(300D)), NewObj(4).Put("sq", ((V)(0.1))).Put("lift", ((V)(0D))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).V, ((V)("i"))), "to", ref _ic[766], ((V)(200D)), NewObj(1).Put("sq", ((V)(0D))).V, ((V)("o")));
hop_1851 = GetC(t_1850, "t", ref _ic[767]);
Call(exitMove_22, V.Undef, t_1850, TB_1848, ((V)((SEqS(GetC(P_1849, "up", ref _ic[768]), "float") ? "float" : "hop"))));
InvokeC(InvokeC(t_1850, "to", ref _ic[769], ((V)(160D)), NewObj(2).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[770], ((V)(200D)), NewObj(2).Put("hap", ((V)(0.8))).Put("smile", ((V)(1D))).V, ((V)("o")));
st_1852 = InvokeC(t_1850, "out", ref _ic[771], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(200D))).V);
Set(st_1852, "hop", hop_1851);
return st_1852;
return default;
}, 2, "bounceOut", false);
digProp_130 = Fn((V _self1853, int _argc1854, V st_1860, V _a1857, V _a1858, V _a1859, V[] _rest1855) => {
V R0_1861 = default;
double K_1862 = 0;
if (_self1853.IsNullish) _self1853 = GlobalV;
R0_1861 = GetC(st_1860, "rec", ref _ic[772]);
K_1862 = 2D;
return Fn((V _arrowThis1871, int _argc1863, V I_1869, V tt_1870, V _a1867, V _a1868, V[] _rest1864) => {
V W_1872 = default;
double tl_1873 = 0;
V gx_1874 = default;
V gy_1875 = default;
V cx_1876 = default;
V cy_1877 = default;
V f0_1878 = default;
double pile_1879 = 0;
double tw_1880 = 0;
double fl_1881 = 0;
double sl_1882 = 0;
double pk_1883 = 0;
double ph_1884 = 0;
JsStrBuf c_1885 = null;
V tower_1886 = default;
double th_1887 = 0;
V h_1888 = default;
Tup B0_1889 = default;
V cur_1890 = default;
double PK_1891 = 0;
W_1872 = GetC(I_1869, "W", ref _ic[773]);
if ((!(Truthy(W_1872)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1872, "pawR", ref _ic[774])))))) {
return ((V)(""));
}
tl_1873 = (ToNum(tt_1870) % ToNum(GetC(st_1860, "loop", ref _ic[775])));
{ Tup _t1892 = CallT(gnd_96, V.Undef, I_1869).Listed();
gx_1874 = _t1892.Get(0);
gy_1875 = _t1892.Get(1);
}
cx_1876 = Add(gx_1874, ((V)(2D)));
cy_1877 = Add(gy_1875, ((V)(5D)));
f0_1878 = Call(facing_87, V.Undef, I_1869);
pile_1879 = 0D;
tw_1880 = 0D;
fl_1881 = 0D;
sl_1882 = 0D;
{
foreach (V _k1893 in new JsIter(GetC(st_1860, "beats", ref _ic[776]))) {
V n_1894 = default;
V a_1895 = default;
V b_1896 = default;
{ V _t1897 = ListOf(_k1893);
{ V _t1898 = GetIdx(_t1897, 0D);
n_1894 = _t1898; }
{ V _t1899 = GetIdx(_t1897, 1D);
a_1895 = _t1899; }
{ V _t1900 = GetIdx(_t1897, 2D);
b_1896 = _t1900; }
}
double u_1901 = 0;
if (Lt(((V)(tl_1873)), a_1895)) {
break;
}
u_1901 = H686(((tl_1873 - ToNum(a_1895)) / Max(1D, (ToNum(b_1896) - ToNum(a_1895)))), 0D, 1D);
if (SEqS(n_1894, "scoop")) {
pile_1879 = Max(pile_1879, (0.25 + (0.3 * u_1901)));
} else {
if (SEqS(n_1894, "pile")) {
pile_1879 = Max(pile_1879, (0.55 + (0.45 * u_1901)));
} else {
if (SEqS(n_1894, "crumble")) {
sl_1882 = H1338((((tl_1873 - ToNum(a_1895)) - 120D) / 700D));
}
}
}
}
}
InvokeC((GetC(R0_1861, "bk", ref _ic[777]) is var _t1910 && Truthy(_t1910) ? _t1910 : Arr()), "forEach", ref _ic[778], Fn((V _arrowThis1909, int _argc1902, V q_1908, V _a1905, V _a1906, V _a1907, V[] _rest1903) => {
if (Ge(((V)(tl_1873)), GetIdx(q_1908, 2D))) {
tw_1880++;
}
return default;
}, 1, "", true));
InvokeC((GetC(R0_1861, "flag", ref _ic[779]) is var _t1919 && Truthy(_t1919) ? _t1919 : Arr()), "forEach", ref _ic[780], Fn((V _arrowThis1918, int _argc1911, V q_1917, V _a1914, V _a1915, V _a1916, V[] _rest1912) => {
if (Ge(((V)(tl_1873)), q_1917)) {
fl_1881 = 1D;
}
return default;
}, 1, "", true));
pk_1883 = (pile_1879 * (1D + (sl_1882 * 0.25)));
ph_1884 = ((3.6 * pile_1879) * (1D - (sl_1882 * 0.4)));
c_1885 = JsStrBuf.Local("");
if ((pile_1879 > 0.02)) {
c_1885.S("<ellipse cx=\"0\" cy=\"0\" rx=\"").N(H692((10D * pk_1883))).S("\" ry=\"").N(H692(Max(0.6, ph_1884))).S("\" fill=\"").V(SAND_125).S("\" stroke=\"").V(SANDK_126).S("\" stroke-width=\"0.35\"/><ellipse cx=\"").N(H692(((-2.4) * pk_1883))).S("\" cy=\"").N(H692(((-ph_1884) * 0.45))).S("\" rx=\"").N(H692((4D * pk_1883))).S("\" ry=\"").N(H692(Max(0.3, (ph_1884 * 0.35)))).S("\" fill=\"").V(SANDL_127).S("\" opacity=\"0.7\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-6D))), ((V)(0.4))), Arr(((V)(4D)), ((V)((-0.6)))), Arr(((V)(7D)), ((V)(0.8)))), "map", ref _ic[781], Fn((V _arrowThis1931, int _argc1920, V _a1922, V _a1923, V _a1924, V _a1925, V[] _rest1921) => {
V x_1928 = default;
V y_1930 = default;
{ V _t1926 = ListOf(_a1922);
{ V _t1927 = GetIdx(_t1926, 0D);
x_1928 = _t1927; }
{ V _t1929 = GetIdx(_t1926, 1D);
y_1930 = _t1929; }
}
return Call(ci_43, V.Undef, ((V)(H692((ToNum(x_1928) * pk_1883)))), ((V)(H692(((ToNum(y_1930) * ph_1884) * 0.4)))), ((V)(H692((0.35 * pk_1883)))), SANDK_126);
}, 1, "", true)), "join", ref _ic[782], ((V)(""))));
}
tower_1886 = Fn((V _arrowThis1940, int _argc1932, V x_1938, V hh_1939, V _a1936, V _a1937, V[] _rest1933) => {
double y0_1941 = 0;
double y1_1942 = 0;
y0_1941 = ((-ph_1884) * 0.6);
y1_1942 = (y0_1941 - ToNum(hh_1939));
if (LtN(hh_1939, 0.4)) {
return ((V)(""));
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(H692((ToNum(x_1938) - 2.8))).S(" ").N(H692(y0_1941)).S("L").N(H692((ToNum(x_1938) - 2.4))).S(" ").N(H692(y1_1942)).S("H").N(H692((ToNum(x_1938) - 1.4))).S("V").N(H692((y1_1942 - 1.1))).S("H").N(H692((ToNum(x_1938) - 0.5))).S("V").N(H692(y1_1942)).S("H").N(H692(ToNum(Add(x_1938, ((V)(0.5)))))).S("V").N(H692((y1_1942 - 1.1))).S("H").N(H692(ToNum(Add(x_1938, ((V)(1.4)))))).S("V").N(H692(y1_1942)).S("H").N(H692(ToNum(Add(x_1938, ((V)(2.4)))))).S("L").N(H692(ToNum(Add(x_1938, ((V)(2.8)))))).S(" ").N(H692(y0_1941)).S("Z\" fill=\"").V(SAND_125).S("\" stroke=\"").V(SANDK_126).S("\" stroke-width=\"0.35\"/><path d=\"M").N(H692(ToNum(Add(x_1938, ((V)(1.2)))))).S(" ").N(H692((y0_1941 - 0.2))).S("L").N(H692(ToNum(Add(x_1938, ((V)(1.2)))))).S(" ").N(H692((y1_1942 + 0.4))).S("H").N(H692(ToNum(Add(x_1938, ((V)(2.3)))))).S("L").N(H692(ToNum(Add(x_1938, ((V)(2.7)))))).S(" ").N(H692((y0_1941 - 0.2))).S("Z\" fill=\"").V(SANDK_126).S("\" opacity=\"0.35\"/><path d=\"M").N(H692((ToNum(x_1938) - 0.7))).S(" ").N(H692((y0_1941 - (ToNum(hh_1939) * 0.35)))).S("h1.4v-1.6a0.7 0.7 0 0 0-1.4 0Z\" fill=\"").V(SANDK_126).S("\" opacity=\"0.6\"/>").End()));
return default;
}, 2, "", true);
th_1887 = (6.5 * (1D - sl_1882));
if ((tw_1880 > 0D)) {
c_1885.V(Call(tower_1886, V.Undef, ((V)((-3.2))), ((V)(th_1887))));
}
if ((tw_1880 > 1D)) {
c_1885.V(Call(tower_1886, V.Undef, ((V)(3.4)), ((V)((th_1887 * 0.82)))));
}
if (Truthy((((V)(fl_1881)) is var _t1943 && !Truthy(_t1943) ? _t1943 : ((sl_1882 < 0.6) ? V.True : V.False)))) {
double fy0_1944 = 0;
double wv_1945 = 0;
fy0_1944 = ((((-ph_1884) * 0.6) - th_1887) - 1D);
wv_1945 = (FdLibm.Sin((ToNum(tt_1870) / 160D)) * 0.8);
c_1885.S("<g opacity=\"").N(H692((1D - (sl_1882 / 0.6)))).S("\"><path d=\"M-3.2 ").N(H692(fy0_1944)).S("V").N(H692((fy0_1944 - 6D))).S("\" stroke=\"#8a5a2c\" stroke-width=\"0.4\"/><path d=\"M-3.2 ").N(H692((fy0_1944 - 6D))).S("Q-1.2 ").N(H692(((fy0_1944 - 5.6) + wv_1945))).S(" 0.6 ").N(H692(((fy0_1944 - 4.9) + wv_1945))).S("L-3.2 ").N(H692((fy0_1944 - 3.8))).S("Z\" fill=\"#e8483c\"/></g>");
}
h_1888 = Call(G_100, V.Undef, cx_1876, cy_1877, ((V)(0D)), ((V)(K_1862)), ((V)(c_1885.Str)));
B0_1889 = new Tup(Add(Call(rside_97, V.Undef, I_1869, gx_1874), ((V)(6D))), Add(gy_1875, ((V)(2D))));
cur_1890 = InvokeC((GetC(R0_1861, "bk", ref _ic[783]) is var _t1954 && Truthy(_t1954) ? _t1954 : Arr()), "find", ref _ic[784], Fn((V _arrowThis1953, int _argc1946, V q_1952, V _a1949, V _a1950, V _a1951, V[] _rest1947) => {
return ((Ge(((V)(tl_1873)), GetIdx(q_1952, 0D)) && Lt(((V)(tl_1873)), GetIdx(q_1952, 3D))) ? V.True : V.False);
}, 1, "", true));
PK_1891 = 2.3;
if (Truthy(cur_1890)) {
V g_1955 = default;
V s_1956 = default;
V l_1957 = default;
V e_1958 = default;
{ V _t1959 = cur_1890;
{ V _t1960 = ListOf(_t1959);
{ V _t1961 = GetIdx(_t1960, 0D);
g_1955 = _t1961; }
{ V _t1962 = GetIdx(_t1960, 1D);
s_1956 = _t1962; }
{ V _t1963 = GetIdx(_t1960, 2D);
l_1957 = _t1963; }
{ V _t1964 = GetIdx(_t1960, 3D);
e_1958 = _t1964; }
} }
if (Lt(((V)(tl_1873)), s_1956)) {
double u_1965 = 0;
u_1965 = H1338(((tl_1873 - ToNum(g_1955)) / (ToNum(s_1956) - ToNum(g_1955))));
h_1888 = Add(h_1888, Call(G_100, V.Undef, GetIdx(GetC(W_1872, "pawR", ref _ic[785]), 0D), Add(GetIdx(GetC(W_1872, "pawR", ref _ic[786]), 1D), ((V)(4D))), ((V)((180D * u_1965))), ((V)(PK_1891)), PAIL_128));
} else {
if (Lt(((V)(tl_1873)), l_1957)) {
h_1888 = Add(h_1888, Call(G_100, V.Undef, Add(cx_1876, ((V)((K_1862 * (NumTruthy(tw_1880) ? 3.4 : (-3.2)))))), ((V)((ToNum(cy_1877) - (K_1862 * ((ph_1884 * 0.6) + 3.4))))), ((V)(180D)), ((V)(PK_1891)), PAIL_128));
} else {
double u_1966 = 0;
u_1966 = H1338(((tl_1873 - ToNum(l_1957)) / (ToNum(e_1958) - ToNum(l_1957))));
h_1888 = Add(h_1888, Call(G_100, V.Undef, GetIdx(GetC(W_1872, "pawR", ref _ic[787]), 0D), Add(GetIdx(GetC(W_1872, "pawR", ref _ic[788]), 1D), ((V)(4D))), ((V)((180D * (1D - u_1966)))), ((V)(PK_1891)), PAIL_128));
}
}
} else {
h_1888 = Add(h_1888, Call(G_100, V.Undef, B0_1889.Get(0), ((V)((ToNum(B0_1889.Get(1)) - 6D))), ((V)(0D)), ((V)(PK_1891)), PAIL_128));
}
if (!(Truthy(cur_1890))) {
h_1888 = Add(h_1888, Call(G_100, V.Undef, GetIdx(GetC(W_1872, "pawR", ref _ic[789]), 0D), GetIdx(GetC(W_1872, "pawR", ref _ic[790]), 1D), ((V)((Truthy(InvokeC(GetC(st_1860, "beats", ref _ic[791]), "some", ref _ic[792], Fn((V _arrowThis1974, int _argc1967, V b_1973, V _a1970, V _a1971, V _a1972, V[] _rest1968) => {
return (((SEqS(GetIdx(b_1973, 0D), "scoop") && Ge(((V)(tl_1873)), GetIdx(b_1973, 1D))) && Le(((V)(tl_1873)), GetIdx(b_1973, 2D))) ? V.True : V.False);
}, 1, "", true))) ? (20D + (FdLibm.Sin((tl_1873 / 130D)) * 26D)) : 18D))), ((V)(2D)), SPADE_129, ((V)(Max(0.3, ToNum(f0_1878))))));
} else {
h_1888 = Add(h_1888, Call(G_100, V.Undef, ((V)((ToNum(gx_1874) - 26D))), Add(gy_1875, ((V)(2D))), ((V)(80D)), ((V)(2D)), SPADE_129));
}
return h_1888;
return default;
}, 2, "", true);
return default;
}, 1, "digProp", false);
blocksProp_135 = Fn((V _self1975, int _argc1976, V st_1982, V _a1979, V _a1980, V _a1981, V[] _rest1977) => {
V R0_1983 = default;
double BS_1984 = 0;
double Z_1985 = 0;
if (_self1975.IsNullish) _self1975 = GlobalV;
R0_1983 = GetC(st_1982, "rec", ref _ic[793]);
BS_1984 = 1.45;
Z_1985 = (5.6 * BS_1984);
return Fn((V _arrowThis1994, int _argc1986, V I_1992, V tt_1993, V _a1990, V _a1991, V[] _rest1987) => {
V W_1995 = default;
double tl_1996 = 0;
V gx_1997 = default;
V gy_1998 = default;
V tx_1999 = default;
double ty_2000 = 0;
V PL_2001 = default;
V SC_2002 = default;
V pk_2003 = default;
V pl_2004 = default;
V T0_2005 = default;
V Td_2006 = default;
V TdE_2007 = default;
V Wb_2008 = default;
double rot_2009 = 0;
double cs_2010 = 0;
double sn_2011 = 0;
JsStrBuf h_2012 = null;
W_1995 = GetC(I_1992, "W", ref _ic[794]);
if ((!(Truthy(W_1995)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_1995, "pawR", ref _ic[795])))))) {
return ((V)(""));
}
tl_1996 = (ToNum(tt_1993) % ToNum(GetC(st_1982, "loop", ref _ic[796])));
{ Tup _t2013 = CallT(gnd_96, V.Undef, I_1992).Listed();
gx_1997 = _t2013.Get(0);
gy_1998 = _t2013.Get(1);
}
tx_1999 = Add(Call(rside_97, V.Undef, I_1992, gx_1997), ((V)(10D)));
ty_2000 = (ToNum(gy_1998) - (Z_1985 / 2D));
PL_2001 = Arr(Arr(((V)((ToNum(tx_1999) - 19D))), ((V)((ToNum(gy_1998) - 2D)))), Arr(((V)((ToNum(tx_1999) - 11D))), ((V)((ToNum(gy_1998) - 2D)))), Arr(((V)((ToNum(tx_1999) - 23D))), Add(gy_1998, ((V)(6D)))), Arr(((V)((ToNum(tx_1999) - 15D))), Add(gy_1998, ((V)(6D)))), Arr(((V)((ToNum(tx_1999) - 7D))), Add(gy_1998, ((V)(6D)))));
SC_2002 = Arr(Arr(((V)((ToNum(tx_1999) - 2D))), Add(gy_1998, ((V)(3D))), ((V)(20D))), Arr(Add(tx_1999, ((V)(8D))), Add(gy_1998, ((V)(1D))), ((V)((-35D)))), Arr(((V)((ToNum(tx_1999) - 10D))), Add(gy_1998, ((V)(8D))), ((V)(60D))), Arr(Add(tx_1999, ((V)(15D))), Add(gy_1998, ((V)(6D))), ((V)(15D))), Arr(((V)((ToNum(tx_1999) - 20D))), Add(gy_1998, ((V)(9D))), ((V)((-50D)))));
pk_2003 = (GetC(R0_1983, "pick", ref _ic[797]) is var _t2014 && Truthy(_t2014) ? _t2014 : Arr());
pl_2004 = (GetC(R0_1983, "place", ref _ic[798]) is var _t2015 && Truthy(_t2015) ? _t2015 : Arr());
T0_2005 = GetIdx((GetC(R0_1983, "top", ref _ic[799]) is var _t2016 && Truthy(_t2016) ? _t2016 : Arr()), 0D);
Td_2006 = GetIdx((GetC(R0_1983, "tidy", ref _ic[800]) is var _t2017 && Truthy(_t2017) ? _t2017 : Arr()), 0D);
TdE_2007 = (GetC(R0_1983, "tidyE", ref _ic[801]) is var _t2018 && Truthy(_t2018) ? _t2018 : ((V)(0D)));
Wb_2008 = GetIdx((GetC(R0_1983, "wob", ref _ic[802]) is var _t2019 && Truthy(_t2019) ? _t2019 : Arr()), 0D);
rot_2009 = 0D;
if (((!Wb_2008.IsNullish && Gt(((V)(tl_1996)), Wb_2008)) && Lt(((V)(tl_1996)), Add(Wb_2008, ((V)(1500D)))))) {
rot_2009 = ((7D * FdLibm.Sin(((tl_1996 - ToNum(Wb_2008)) / 110D))) * (1D - ((tl_1996 - ToNum(Wb_2008)) / 1500D)));
}
if (((!T0_2005.IsNullish && Gt(((V)(tl_1996)), T0_2005)) && Lt(((V)(tl_1996)), Add(T0_2005, ((V)(260D)))))) {
rot_2009 = (14D * H1338(((tl_1996 - ToNum(T0_2005)) / 260D)));
}
cs_2010 = FdLibm.Cos(((rot_2009 * System.Math.PI) / 180D));
sn_2011 = FdLibm.Sin(((rot_2009 * System.Math.PI) / 180D));
h_2012 = JsStrBuf.Local("");
{
double i_2020 = 0;
i_2020 = 0D;
while (true) {
if (!((i_2020 < 5D))) break;
V x_2022 = default;
V y_2023 = default;
V r_2024 = default;
Tup slot_2025 = default;
V tow_2026 = default;
x_2022 = V.Undef;
y_2023 = V.Undef;
r_2024 = ((V)(0D));
slot_2025 = new Tup(tx_1999, ((V)((ty_2000 - (i_2020 * Z_1985)))));
tow_2026 = FnTup((V _arrowThis2033, int _argc2027, V _a2029, V _a2030, V _a2031, V _a2032, V[] _rest2028) => {
double dy_2034 = 0;
dy_2034 = (ToNum(slot_2025.Get(1)) - ToNum(gy_1998));
return new Tup(((V)((ToNum(tx_1999) - (dy_2034 * sn_2011)))), Add(gy_1998, ((V)((dy_2034 * cs_2010)))), ((V)(rot_2009)));
return default;
}, 0, "", true);
if (((!T0_2005.IsNullish && Ge(((V)(tl_1996)), Add(T0_2005, ((V)(260D))))) && (Td_2006.IsNullish || Lt(((V)(tl_1996)), Td_2006)))) {
double u_2035 = 0;
Tup q_2036 = default;
u_2035 = H1338((((tl_1996 - ToNum(T0_2005)) - 260D) / 520D));
q_2036 = CallT(tow_2026, V.Undef);
x_2022 = Call(lerp_99, V.Undef, q_2036.Get(0), GetIdx(GetIdx(SC_2002, i_2020), 0D), ((V)(u_2035)));
y_2023 = ((V)((ToNum(Call(lerp_99, V.Undef, q_2036.Get(1), GetIdx(GetIdx(SC_2002, i_2020), 1D), ((V)(u_2035)))) - (FdLibm.Sin((System.Math.PI * u_2035)) * (6D + (i_2020 * 2.5))))));
r_2024 = Call(lerp_99, V.Undef, q_2036.Get(2), GetIdx(GetIdx(SC_2002, i_2020), 2D), ((V)(u_2035)));
} else {
if ((!Td_2006.IsNullish && Ge(((V)(tl_1996)), Td_2006))) {
double u_2037 = 0;
u_2037 = H1338(((tl_1996 - ToNum(Td_2006)) / Max(1D, (ToNum(TdE_2007) - ToNum(Td_2006)))));
x_2022 = Call(lerp_99, V.Undef, GetIdx(GetIdx(SC_2002, i_2020), 0D), GetIdx(GetIdx(PL_2001, i_2020), 0D), ((V)(u_2037)));
y_2023 = ((V)((ToNum(Call(lerp_99, V.Undef, GetIdx(GetIdx(SC_2002, i_2020), 1D), GetIdx(GetIdx(PL_2001, i_2020), 1D), ((V)(u_2037)))) - (FdLibm.Sin((System.Math.PI * u_2037)) * 3D))));
r_2024 = Call(lerp_99, V.Undef, GetIdx(GetIdx(SC_2002, i_2020), 2D), ((V)(0D)), ((V)(u_2037)));
} else {
if ((!GetIdx(pl_2004, i_2020).IsNullish && Ge(((V)(tl_1996)), GetIdx(pl_2004, i_2020)))) {
{ Tup _t2038 = CallT(tow_2026, V.Undef).Listed();
x_2022 = _t2038.Get(0);
y_2023 = _t2038.Get(1);
r_2024 = _t2038.Get(2);
}
} else {
if ((!GetIdx(pk_2003, i_2020).IsNullish && Ge(((V)(tl_1996)), GetIdx(pk_2003, i_2020)))) {
Tup pw_2039 = default;
double u_2040 = 0;
pw_2039 = new Tup(GetIdx(GetC(W_1995, "pawR", ref _ic[803]), 0D), ((V)((ToNum(GetIdx(GetC(W_1995, "pawR", ref _ic[804]), 1D)) - 4D))));
u_2040 = H1338(((tl_1996 - (ToNum(GetIdx(pl_2004, i_2020)) - 320D)) / 320D));
x_2022 = Call(lerp_99, V.Undef, pw_2039.Get(0), slot_2025.Get(0), ((V)(u_2040)));
y_2023 = Call(lerp_99, V.Undef, pw_2039.Get(1), slot_2025.Get(1), ((V)(u_2040)));
} else {
x_2022 = GetIdx(GetIdx(PL_2001, i_2020), 0D);
y_2023 = GetIdx(GetIdx(PL_2001, i_2020), 1D);
}
}
}
}
h_2012.V(Call(G_100, V.Undef, x_2022, y_2023, r_2024, ((V)(BS_1984)), Call(BLK_133, V.Undef, ((V)(i_2020)))));
i_2020++;
}
}
return ((V)(h_2012.Str));
return default;
}, 2, "", true);
return default;
}, 1, "blocksProp", false);
waterMove_137 = Fn((V _self2041, int _argc2042, V X_2048, V _a2045, V _a2046, V _a2047, V[] _rest2043) => {
V t_2049 = default;
V a_2050 = default;
V p0_2051 = default;
V p1_2052 = default;
V b_2053 = default;
V st_2054 = default;
V e_2055 = default;
if (_self2041.IsNullish) _self2041 = GlobalV;
t_2049 = Call(TL_11, V.Undef, REST_9);
InvokeC(t_2049, "to", ref _ic[805], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-3D))), ((V)((-1D)))), NewObj(5).Put("armR", ((V)(46D))).Put("lx", ((V)(0.6))).Put("ly", ((V)(0.5))).Put("pitch", ((V)((-0.08)))).Put("smile", ((V)(0.8))).V), ((V)("io")));
a_2050 = GetC(t_2049, "t", ref _ic[806]);
InvokeC(t_2049, "to", ref _ic[807], ((V)(420D)), NewObj(4).Put("armR", ((V)(64D))).Put("hRy", ((V)((-5D)))).Put("tilt", ((V)(3D))).Put("lean", ((V)(0.5))).V, ((V)("io")));
p0_2051 = GetC(t_2049, "t", ref _ic[808]);
Invoke(t_2049, "osc", ((V)(1800D)), ((V)(4D)), NewObj(2).Put("hRy", ((V)((-4D)))).Put("htilt", ((V)(3D))).V, NewObj(2).Put("hRy", ((V)((-6D)))).Put("htilt", ((V)((-3D)))).V, ((V)("s")));
p1_2052 = GetC(t_2049, "t", ref _ic[809]);
InvokeC(t_2049, "to", ref _ic[810], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)(2D))), NewObj(3).Put("armR", ((V)(18D))).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).V), ((V)("io")));
b_2053 = GetC(t_2049, "t", ref _ic[811]);
InvokeC(t_2049, "to", ref _ic[813], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-7D)))), NewObj(7).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("sqz", ((V)(0.6))).Put("htilt", ((V)(6D))).Put("ly", ((V)(0.4))).V, GetC(X_2048, "cheer", ref _ic[812])), ((V)("o")));
if (Truthy(GetC(X_2048, "cheerFx", ref _ic[814]))) {
InvokeSpread(t_2049, "fx", new ArrBuilder().Spread(GetC(X_2048, "cheerFx", ref _ic[815])).V);
}
InvokeC(InvokeC(InvokeC(InvokeC(t_2049, "fx", ref _ic[816], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _ic[817], ((V)(900D))), "to", ref _ic[818], ((V)(300D)), NewObj(2).Put("sqz", ((V)(0D))).Put("close", ((V)(0.5))).V), "wait", ref _ic[819], ((V)(300D)));
InvokeC(t_2049, "back", ref _ic[820], ((V)(420D)));
st_2054 = InvokeC(t_2049, "out", ref _ic[821], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(180D))).V);
e_2055 = GetC(st_2054, "dur", ref _ic[822]);
Set(st_2054, "prop", Fn((V _arrowThis2064, int _argc2056, V I_2062, V tt_2063, V _a2060, V _a2061, V[] _rest2057) => {
V W_2065 = default;
V gx_2066 = default;
V gy_2067 = default;
V sx_2068 = default;
V sy_2069 = default;
V f0_2070 = default;
double CK_2071 = 0;
V h_2072 = default;
double gr_2073 = 0;
double bl_2074 = 0;
double fade_2075 = 0;
double sh_2076 = 0;
double ang_2077 = 0;
double vis_2078 = 0;
W_2065 = GetC(I_2062, "W", ref _ic[823]);
if ((!(Truthy(W_2065)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_2065, "pawR", ref _ic[824])))))) {
return ((V)(""));
}
{ Tup _t2079 = CallT(gnd_96, V.Undef, I_2062).Listed();
gx_2066 = _t2079.Get(0);
gy_2067 = _t2079.Get(1);
}
sx_2068 = Add(Call(rside_97, V.Undef, I_2062, gx_2066), ((V)(10D)));
sy_2069 = Add(gy_2067, ((V)(1D)));
f0_2070 = Call(facing_87, V.Undef, I_2062);
CK_2071 = 1.9;
h_2072 = ((V)(""));
gr_2073 = H1338(((ToNum(tt_2063) - ToNum(p0_2051)) / (ToNum(p1_2052) - ToNum(p0_2051))));
bl_2074 = H1338((((ToNum(tt_2063) - ToNum(b_2053)) - 200D) / 500D));
fade_2075 = (1D - H1338((((ToNum(tt_2063) - ToNum(e_2055)) + 500D) / 500D)));
sh_2076 = ((3D + (13D * gr_2073)) * fade_2075);
if ((sh_2076 > 0.3)) {
double lf_2080 = 0;
lf_2080 = ((0.4 + (gr_2073 * 0.8)) * fade_2075);
h_2072 = ((V)(JsStrBuf.Begin().V(h_2072).S("<path d=\"M").N(H692(ToNum(sx_2068))).S(" ").N(H692(ToNum(sy_2069))).S("Q").N(H692((ToNum(sx_2068) - 0.8))).S(" ").N(H692((ToNum(sy_2069) - (sh_2076 * 0.5)))).S(" ").N(H692(ToNum(sx_2068))).S(" ").N(H692((ToNum(sy_2069) - sh_2076))).S("\" stroke=\"#4f8f3a\" stroke-width=\"1.3\" fill=\"none\"/>").V(Call(G_100, V.Undef, sx_2068, ((V)((ToNum(sy_2069) - (sh_2076 * 0.55)))), ((V)(((-30D) + (FdLibm.Sin((ToNum(tt_2063) / 400D)) * 6D)))), ((V)((lf_2080 * 1.8))), ((V)("<path d=\"M0 0Q-4-0.6-5-3Q-1.6-3.2 0 0Z\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.35\"/>")))).V(Call(G_100, V.Undef, sx_2068, ((V)((ToNum(sy_2069) - (sh_2076 * 0.75)))), ((V)((20D - (FdLibm.Sin((ToNum(tt_2063) / 400D)) * 6D)))), ((V)((lf_2080 * 1.8))), ((V)("<path d=\"M0 0Q4-0.6 5-3Q1.6-3.2 0 0Z\" fill=\"#8fd06a\" stroke=\"#4f8f3a\" stroke-width=\"0.35\"/>")))).End()));
if ((bl_2074 > 0.02)) {
h_2072 = Add(h_2072, Call(G_100, V.Undef, sx_2068, ((V)((ToNum(sy_2069) - sh_2076))), ((V)(0D)), ((V)((bl_2074 * fade_2075))), GetC(ICON_45, "flower", ref _ic[825])));
}
h_2072 = ((V)(JsStrBuf.Begin().V(h_2072).S("<ellipse cx=\"").N(H692(ToNum(sx_2068))).S("\" cy=\"").N(H692(ToNum(Add(sy_2069, ((V)(0.4)))))).S("\" rx=\"6\" ry=\"1.6\" fill=\"#8a6a4a\" opacity=\"").N(H692((0.5 * fade_2075))).S("\"/>").End()));
}
ang_2077 = (Lt(tt_2063, a_2050) ? 0D : (Lt(tt_2063, p0_2051) ? (45D * H1338(((ToNum(tt_2063) - ToNum(a_2050)) / (ToNum(p0_2051) - ToNum(a_2050))))) : (Lt(tt_2063, p1_2052) ? (45D + (FdLibm.Sin((ToNum(tt_2063) / 200D)) * 5D)) : (45D * (1D - H1338(((ToNum(tt_2063) - ToNum(p1_2052)) / (ToNum(b_2053) - ToNum(p1_2052)))))))));
vis_2078 = (1D - H1338(((ToNum(tt_2063) - ToNum(b_2053)) / 300D)));
if ((vis_2078 > 0.02)) {
V p_2081 = default;
double an_2082 = 0;
double lx_2083 = 0;
double ly_2084 = 0;
Tup sp_2085 = default;
p_2081 = GetC(W_2065, "pawR", ref _ic[826]);
an_2082 = ((ang_2077 * System.Math.PI) / 180D);
lx_2083 = (12.4 * CK_2071);
ly_2084 = ((-1.2) * CK_2071);
sp_2085 = new Tup(((V)((ToNum(Add(GetIdx(p_2081, 0D), ((V)((lx_2083 * FdLibm.Cos(an_2082)))))) - (ly_2084 * FdLibm.Sin(an_2082))))), Add(Add(Add(GetIdx(p_2081, 1D), ((V)(2D))), ((V)((lx_2083 * FdLibm.Sin(an_2082))))), ((V)((ly_2084 * FdLibm.Cos(an_2082))))));
if ((GtN(tt_2063, (ToNum(p0_2051) - 80D)) && Lt(tt_2063, Add(p1_2052, ((V)(80D)))))) {
{
double i_2086 = 0;
i_2086 = 0D;
while (true) {
if (!((i_2086 < 7D))) break;
double u_2088 = 0;
V x_2089 = default;
double y_2090 = 0;
u_2088 = (((ToNum(tt_2063) / 260D) + (i_2086 / 7D)) % 1D);
x_2089 = Call(lerp_99, V.Undef, sp_2085.Get(0), sx_2068, ((V)(u_2088)));
y_2090 = ((ToNum(Call(lerp_99, V.Undef, sp_2085.Get(1), ((V)((ToNum(sy_2069) - sh_2076))), ((V)(u_2088)))) - (FdLibm.Sin((System.Math.PI * u_2088)) * 2.6)) + ((u_2088 * u_2088) * 2D));
h_2072 = ((V)(JsStrBuf.Begin().V(h_2072).S("<ellipse cx=\"").N(H692(ToNum(x_2089))).S("\" cy=\"").N(H692(y_2090)).S("\" rx=\"0.9\" ry=\"1.3\" fill=\"#8fd3ff\" stroke=\"#5ab4f0\" stroke-width=\"0.2\" opacity=\"0.9\"/>").End()));
i_2086++;
}
}
}
h_2072 = Add(Call(G_100, V.Undef, GetIdx(p_2081, 0D), Add(GetIdx(p_2081, 1D), ((V)(2D))), ((V)(ang_2077)), ((V)(CK_2071)), CAN_136, ((V)((vis_2078 * Max(0.35, ToNum(f0_2070)))))), h_2072);
}
return h_2072;
return default;
}, 2, "", true));
return st_2054;
return default;
}, 1, "waterMove", false);
roastProp_139 = Fn((V _self2091, int _argc2092, V st_2098, V _a2095, V _a2096, V _a2097, V[] _rest2093) => {
if (_self2091.IsNullish) _self2091 = GlobalV;
return Fn((V _arrowThis2107, int _argc2099, V I_2105, V tt_2106, V _a2103, V _a2104, V[] _rest2100) => {
V W_2108 = default;
double tl_2109 = 0;
V p_2110 = default;
Tup M_2111 = default;
double f0_2112 = 0;
double tst_2113 = 0;
double burnt_2114 = 0;
double fire_2115 = 0;
double gone_2116 = 0;
double eat_2117 = 0;
double smk_2118 = 0;
double nw_2119 = 0;
double d_2120 = 0;
double a0_2121 = 0;
double a1_2122 = 0;
double an_2123 = 0;
double L_2124 = 0;
Tup tip_2125 = default;
JsStrBuf h_2126 = null;
W_2108 = GetC(I_2105, "W", ref _ic[827]);
if ((!(Truthy(W_2108)) || !(Truthy(Call(okp_95, V.Undef, GetC(W_2108, "pawR", ref _ic[828])))))) {
return ((V)(""));
}
tl_2109 = (ToNum(tt_2106) % ToNum(GetC(st_2098, "loop", ref _ic[829])));
p_2110 = GetC(W_2108, "pawR", ref _ic[830]);
M_2111 = (Truthy(Call(okp_95, V.Undef, GetC(W_2108, "mouth", ref _ic[831]))) ? Tup.Of(GetC(W_2108, "mouth", ref _ic[832])) : new Tup(((V)((ToNum(GetIdx(p_2110, 0D)) - 8D))), ((V)((ToNum(GetIdx(p_2110, 1D)) - 4D)))));
f0_2112 = Max(0.3, ToNum(Call(facing_87, V.Undef, I_2105)));
tst_2113 = 0D;
burnt_2114 = 0D;
fire_2115 = 0D;
gone_2116 = 0D;
eat_2117 = 0D;
smk_2118 = (-1D);
nw_2119 = 1D;
{
foreach (V _k2127 in new JsIter(GetC(st_2098, "beats", ref _ic[833]))) {
V n_2128 = default;
V a_2129 = default;
V b_2130 = default;
{ V _t2131 = ListOf(_k2127);
{ V _t2132 = GetIdx(_t2131, 0D);
n_2128 = _t2132; }
{ V _t2133 = GetIdx(_t2131, 1D);
a_2129 = _t2133; }
{ V _t2134 = GetIdx(_t2131, 2D);
b_2130 = _t2134; }
}
double u_2135 = 0;
if (Lt(((V)(tl_2109)), a_2129)) {
break;
}
u_2135 = H686(((tl_2109 - ToNum(a_2129)) / Max(1D, (ToNum(b_2130) - ToNum(a_2129)))), 0D, 1D);
if ((SEqS(n_2128, "hold") || SEqS(n_2128, "turn"))) {
tst_2113 = Min(1D, (tst_2113 + (0.5 * u_2135)));
} else {
if (SEqS(n_2128, "fire")) {
fire_2115 = H1338((u_2135 / 0.15));
burnt_2114 = u_2135;
} else {
if (SEqS(n_2128, "blow")) {
fire_2115 = (1D - H1338((((tl_2109 - ToNum(a_2129)) - 350D) / 250D)));
if (Gt(((V)(tl_2109)), Add(a_2129, ((V)(400D))))) {
smk_2118 = ((tl_2109 - ToNum(a_2129)) - 400D);
}
burnt_2114 = 1D;
} else {
if (SEqS(n_2128, "eat")) {
eat_2117 = H1334(tl_2109, ToNum(a_2129), ToNum(b_2130), 380D);
if ((u_2135 > 0.3)) {
gone_2116 = 1D;
}
} else {
if (SEqS(n_2128, "new")) {
nw_2119 = H1338(((u_2135 - 0.35) / 0.25));
if ((u_2135 > 0.35)) {
tst_2113 = 0D;
burnt_2114 = 0D;
gone_2116 = 0D;
fire_2115 = 0D;
smk_2118 = (-1D);
}
}
}
}
}
}
}
}
d_2120 = Hypot((ToNum(M_2111.Get(0)) - ToNum(GetIdx(p_2110, 0D))), (ToNum(M_2111.Get(1)) - ToNum(GetIdx(p_2110, 1D))));
a0_2121 = (((-22D) * System.Math.PI) / 180D);
a1_2122 = FdLibm.Atan2((ToNum(M_2111.Get(1)) - ToNum(GetIdx(p_2110, 1D))), (ToNum(M_2111.Get(0)) - ToNum(GetIdx(p_2110, 0D))));
an_2123 = H1689(a0_2121, a1_2122, eat_2117);
L_2124 = H1689(32D, Max(7D, d_2120), eat_2117);
tip_2125 = new Tup(Add(GetIdx(p_2110, 0D), ((V)((FdLibm.Cos(an_2123) * L_2124)))), Add(GetIdx(p_2110, 1D), ((V)((FdLibm.Sin(an_2123) * L_2124)))));
h_2126 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M").N(H692((ToNum(GetIdx(p_2110, 0D)) - (FdLibm.Cos(an_2123) * 2D)))).S(" ").N(H692((ToNum(GetIdx(p_2110, 1D)) - (FdLibm.Sin(an_2123) * 2D)))).S("L").N(H692(ToNum(tip_2125.Get(0)))).S(" ").N(H692(ToNum(tip_2125.Get(1)))).S("\" stroke=\"#9a6a3a\" stroke-width=\"1.4\" stroke-linecap=\"round\" opacity=\"").N(H692(f0_2112)).S("\"/>").End());
if (!(NumTruthy(gone_2116))) {
V c0_2136 = default;
V c1_2137 = default;
V c2_2138 = default;
V mix_2139 = default;
V c_2140 = default;
V col_2141 = default;
double k_2142 = 0;
c0_2136 = Arr(((V)(246D)), ((V)(241D)), ((V)(230D)));
c1_2137 = Arr(((V)(224D)), ((V)(162D)), ((V)(74D)));
c2_2138 = Arr(((V)(70D)), ((V)(46D)), ((V)(34D)));
mix_2139 = Fn((V _arrowThis2152, int _argc2143, V x_2149, V y_2150, V u_2151, V _a2148, V[] _rest2144) => {
return InvokeC(x_2149, "map", ref _ic[834], Fn((V _arrowThis2161, int _argc2153, V v_2159, V i_2160, V _a2157, V _a2158, V[] _rest2154) => {
return ((V)(Round(ToNum(Call(lerp_99, V.Undef, v_2159, GetK(y_2150, i_2160), u_2151)))));
}, 2, "", true));
}, 3, "", true);
c_2140 = ((burnt_2114 > 0D) ? Call(mix_2139, V.Undef, Call(mix_2139, V.Undef, c0_2136, c1_2137, ((V)(tst_2113))), c2_2138, ((V)(H1338((burnt_2114 / 0.6))))) : Call(mix_2139, V.Undef, c0_2136, c1_2137, ((V)(tst_2113))));
col_2141 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(c_2140, "join", ref _ic[835], ((V)(",")))).S(")").End()));
k_2142 = ((0.4 + (0.6 * nw_2119)) * 1.8);
h_2126.V(Call(G_100, V.Undef, tip_2125.Get(0), tip_2125.Get(1), ((V)(((an_2123 * 180D) / System.Math.PI))), ((V)(k_2142)), ((V)(JsStrBuf.Begin().S("<rect x=\"-0.6\" y=\"-2.2\" width=\"5.2\" height=\"4.4\" rx=\"1.8\" fill=\"").V(col_2141).S("\" stroke=\"").S(((burnt_2114 > 0.3) ? "#2a1a10" : "#c9a46a")).S("\" stroke-width=\"0.35\"/><ellipse cx=\"1.4\" cy=\"-1\" rx=\"1.4\" ry=\"0.6\" fill=\"#ffffff\" opacity=\"").N(H692((0.6 * (1D - burnt_2114)))).S("\"/>").S(((burnt_2114 > 0.5) ? "<path d=\"M0.4 1.6Q2 0.4 3.8 1.4\" stroke=\"#ff8a2a\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.7\"/>" : "")).End())), ((V)(f0_2112))));
if ((fire_2115 > 0.02)) {
h_2126.V(Call(G_100, V.Undef, Add(tip_2125.Get(0), ((V)(3D))), ((V)((ToNum(tip_2125.Get(1)) - 6D))), ((V)((FdLibm.Sin((ToNum(tt_2106) / 80D)) * 6D))), ((V)((fire_2115 * (2D + (FdLibm.Sin((ToNum(tt_2106) / 60D)) * 0.15))))), GetC(ICON_45, "fire", ref _ic[836])));
}
if (((smk_2118 >= 0D) && (smk_2118 < 1800D))) {
{
double i_2162 = 0;
i_2162 = 0D;
while (true) {
if (!((i_2162 < 3D))) break;
double u_2164 = 0;
u_2164 = H686(((smk_2118 - (i_2162 * 280D)) / 1300D), 0D, 1D);
if (((u_2164 > 0D) && (u_2164 < 1D))) {
h_2126.V(Call(ci_43, V.Undef, ((V)(H692(ToNum(Add(Add(tip_2125.Get(0), ((V)(3D))), ((V)((FdLibm.Sin(((u_2164 * 5D) + i_2162)) * 2.4)))))))), ((V)(H692(((ToNum(tip_2125.Get(1)) - 5D) - (u_2164 * 18D))))), ((V)(H692((2D + (u_2164 * 3.6))))), ((V)(JsStrBuf.Begin().S("rgba(150,150,150,").N(H692((0.55 * (1D - u_2164)))).S(")").End()))));
}
i_2162++;
}
}
}
}
return ((V)(h_2126.Str));
return default;
}, 2, "", true);
return default;
}, 1, "roastProp", false);
bBuild_141 = Fn((V _self2165, int _argc2166, V key_2172, V X_2173, V _a2170, V _a2171, V[] _rest2167) => {
V P_2174 = default;
V nm_2175 = default;
V S_2176 = default;
V SB_2177 = default;
V BX_2178 = default;
V sig_2179 = default;
V md_2180 = default;
if (_self2165.IsNullish) _self2165 = GlobalV;
X_2173 = Call(o_10, V.Undef, (GetK(WX_29, key_2172) is var _t2181 && Truthy(_t2181) ? _t2181 : NewObj(0).V), (GetK(PLY_93, key_2172) is var _t2182 && Truthy(_t2182) ? _t2182 : NewObj(0).V), (X_2173 is var _t2183 && Truthy(_t2183) ? _t2183 : NewObj(0).V));
P_2174 = (GetK(PROF_35, key_2172) is var _t2184 && Truthy(_t2184) ? _t2184 : NewObj(0).V);
nm_2175 = Fn((V _arrowThis2192, int _argc2185, V n_2191, V _a2188, V _a2189, V _a2190, V[] _rest2186) => {
return (Truthy(key_2172) ? ((V)(JsStrBuf.Begin().V(n_2191).S("@").V(key_2172).End())) : n_2191);
}, 1, "", true);
S_2176 = NewObj(0).V;
SB_2177 = Call(o_10, V.Undef, SIT0_17, (GetC(P_2174, "pose", ref _ic[837]) is var _t2193 && Truthy(_t2193) ? _t2193 : NewObj(0).V));
BX_2178 = (GetK(BED_54, key_2172) is var _t2194 && Truthy(_t2194) ? _t2194 : NewObj(0).V);
sig_2179 = ((GetC(X_2173, "b", ref _ic[838]) is var _t2195 && Truthy(_t2195) ? _t2195 : GetC(X_2173, "p", ref _ic[839])) is var _t2205 && Truthy(_t2205) ? _t2205 : InvokeC((GetC(P_2174, "f", ref _ic[840]) is var _t2204 && Truthy(_t2204) ? _t2204 : Arr()), "find", ref _ic[841], Fn((V _arrowThis2203, int _argc2196, V f_2202, V _a2199, V _a2200, V _a2201, V[] _rest2197) => {
return (string.Equals(Typeof(f_2202), "function") ? V.True : V.False);
}, 1, "", true)));
md_2180 = ((V)((Truthy(GetK(LAP_27, key_2172)) ? "lap" : (Truthy(GetK(TWO_26, key_2172)) ? "two" : ""))));
Set(X_2173, "_dm", md_2180);
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("sinkwash"))), Call(bHold_101, V.Undef, Call(o_10, V.Undef, SK0_102, (GetC(X_2173, "skp", ref _ic[842]) is var _t2206 && Truthy(_t2206) ? _t2206 : NewObj(0).V)), (GetC(X_2173, "skOrd", ref _ic[843]) is var _t2207 && Truthy(_t2207) ? _t2207 : Arr(((V)("scrub")), ((V)("rinse")), ((V)("splash")), ((V)("sig")), ((V)("shake")), ((V)("mirror")), ((V)("scrub")), ((V)("dry")))), SKB_103, X_2173, sig_2179, Arr(((V)(400D)), ((V)(600D)), ((V)(500D)), ((V)(700D)))));
{
V st_2208 = default;
st_2208 = Call(bHold_101, V.Undef, Call(o_10, V.Undef, BR0_104, (GetC(X_2173, "brp", ref _ic[844]) is var _t2209 && Truthy(_t2209) ? _t2209 : NewObj(0).V)), (GetC(X_2173, "brOrd", ref _ic[845]) is var _t2210 && Truthy(_t2210) ? _t2210 : Arr(((V)("brush")), ((V)("side")), ((V)("brush")), ((V)("gargle")), ((V)("spit")), ((V)("grin")), ((V)("sig")))), BRB_105, X_2173, sig_2179, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)), ((V)(600D))));
Set(st_2208, "prop", Call(brushProp_106, V.Undef, st_2208, (GetC(X_2173, "tb", ref _ic[846]) is var _t2211 && Truthy(_t2211) ? _t2211 : ((V)("#5fb8e8")))));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("brush"))), st_2208);
}
{
V DN_2212 = default;
V st_2213 = default;
V di_2214 = default;
DN_2212 = Call(o_10, V.Undef, SB_2177, Call(both_13, V.Undef, ((V)(8D)), ((V)((-3D)))), NewObj(6).Put("armL", ((V)(22D))).Put("armR", ((V)(22D))).Put("pitch", ((V)((ToNum((GetC(SB_2177, "pitch", ref _ic[847]) is var _t2215 && Truthy(_t2215) ? _t2215 : ((V)(0D)))) - 0.06)))).Put("ly", ((V)(0.5))).Put("smile", ((V)(0.6))).Put("puff", ((V)(0D))).V, (GetC(X_2173, "dnp", ref _ic[848]) is var _t2216 && Truthy(_t2216) ? _t2216 : NewObj(0).V));
st_2213 = Call(bHold_101, V.Undef, DN_2212, (GetC(X_2173, "dnOrd", ref _ic[849]) is var _t2217 && Truthy(_t2217) ? _t2217 : (Truthy(md_2180) ? Arr(((V)("bite")), ((V)("chew")), ((V)("bite")), ((V)("crumbs")), ((V)("bite")), ((V)("sig")), ((V)("yum"))) : Arr(((V)("bite")), ((V)("chew")), ((V)("bite")), ((V)("sip")), ((V)("crumbs")), ((V)("bite")), ((V)("lick")), ((V)("sig")), ((V)("yum"))))), DNB_107, X_2173, sig_2179, Arr(((V)(700D)), ((V)(1100D)), ((V)(900D)), ((V)(1300D))));
Set(st_2213, "prop", Call(dineProp_108, V.Undef, st_2213, (GetC(X_2173, "sn", ref _ic[850]) is var _t2218 && Truthy(_t2218) ? _t2218 : ((V)("cookie"))), md_2180));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("dine"))), st_2213);
di_2214 = Call(sitdown_20, V.Undef, DN_2212, P_2174);
Set(di_2214, "next", ((V)("dine")));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("dinein"))), di_2214);
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("dineout"))), Call(standup_23, V.Undef, DN_2212, P_2174));
}
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("surf"))), Call(bHold_101, V.Undef, Call(o_10, V.Undef, SF0_109, (GetC(X_2173, "sfp", ref _ic[851]) is var _t2219 && Truthy(_t2219) ? _t2219 : NewObj(0).V)), (GetC(X_2173, "sfOrd", ref _ic[852]) is var _t2220 && Truthy(_t2220) ? _t2220 : Arr(((V)("wobble")), ((V)("carve")), ((V)("bump")), ((V)("hang10")), ((V)("sig")), ((V)("crouch")), ((V)("wipe")))), SFB_110, X_2173, sig_2179, Arr(((V)(500D)), ((V)(800D)), ((V)(600D)), ((V)(900D))), NewObj(1).Put("breathe", ((V)(0.3))).V));
{
V st_2221 = default;
st_2221 = Call(bHold_101, V.Undef, Call(o_10, V.Undef, FS0_111, (GetC(X_2173, "fsp", ref _ic[853]) is var _t2222 && Truthy(_t2222) ? _t2222 : NewObj(0).V)), (GetC(X_2173, "fsOrd", ref _ic[854]) is var _t2223 && Truthy(_t2223) ? _t2223 : Arr(((V)("cast")), ((V)("look")), ((V)("nibble")), ((V)("hum")), ((V)("nibble")), ((V)("reel")), ((V)("catch")), ((V)("sig")))), FB_112, X_2173, sig_2179, Arr(((V)(600D)), ((V)(900D)), ((V)(700D)), ((V)(1000D))));
Set(st_2221, "prop", Call(fishProp_113, V.Undef, st_2221, (GetC(X_2173, "fc", ref _ic[855]) is var _t2224 && Truthy(_t2224) ? _t2224 : ((V)("fish")))));
Set(st_2221, "catchEnd", GetIdx((GetIdx((GetC(GetC(st_2221, "rec", ref _ic[856]), "catch", ref _ic[857]) is var _t2225 && Truthy(_t2225) ? _t2225 : Arr()), 0D) is var _t2226 && Truthy(_t2226) ? _t2226 : Arr(((V)(0D)), GetC(st_2221, "loop", ref _ic[858]))), 1D));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("fishing"))), st_2221);
}
{
V fl_2227 = default;
V sea_2228 = default;
V adj_2229 = default;
V SN_2230 = default;
V a_2231 = default;
V st_2232 = default;
V b_2233 = default;
fl_2227 = (SEqS(GetC(P_2174, "dn", ref _ic[859]), "float") ? V.True : V.False);
sea_2228 = ((SEqS(GetC(P_2174, "dn", ref _ic[860]), "flop") && SEqN(GetC((GetC(P_2174, "pose", ref _ic[861]) is var _t2234 && Truthy(_t2234) ? _t2234 : NewObj(0).V), "sit", ref _ic[862]), 0D)) ? V.True : V.False);
adj_2229 = (Truthy(fl_2227) ? NewObj(2).Put("sit", ((V)(0D))).Put("lift", ((V)(1.2))).V : (Truthy(sea_2228) ? NewObj(4).Put("sit", ((V)(0D))).Put("pitch", ((V)((-0.1)))).Put("htilt", ((V)(4D))).Put("lift", ((V)((-1.6)))).V : NewObj(0).V));
SN_2230 = Call(o_10, V.Undef, SB_2177, LIE0_40, adj_2229, (GetC(BX_2178, "lp", ref _ic[863]) is var _t2235 && Truthy(_t2235) ? _t2235 : NewObj(0).V), (GetC(BX_2178, "np", ref _ic[864]) is var _t2236 && Truthy(_t2236) ? _t2236 : NewObj(0).V), NewObj(11).Put("qk", ((V)(0D))).Put("zz", ((V)(0D))).Put("drm", ((V)(0D))).Put("close", ((V)(0.3))).Put("mw", ((V)(1D))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.3))).Put("open", ((V)(0D))).Put("shd", ((V)(1D))).Put("shu", ((V)(0D))).Put("puff", ((V)(0D))).V, (GetC(X_2173, "snp", ref _ic[865]) is var _t2237 && Truthy(_t2237) ? _t2237 : NewObj(0).V));
a_2231 = Call(sunIn_117, V.Undef, SB_2177, SN_2230, P_2174);
Set(a_2231, "prop", Call(sunProp_116, V.Undef, V.Null));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("sunin"))), a_2231);
st_2232 = Call(bHold_101, V.Undef, SN_2230, (GetC(X_2173, "snOrd", ref _ic[866]) is var _t2238 && Truthy(_t2238) ? _t2238 : Arr(((V)("sigh")), ((V)("toes")), ((V)("sip")), ((V)("sig")), ((V)("lotion")), ((V)("peek")), ((V)("doze")))), SUNB_114, X_2173, (GetC(X_2173, "ss", ref _ic[867]) is var _t2239 && Truthy(_t2239) ? _t2239 : GetC(BX_2178, "s", ref _ic[868])), Arr(((V)(1400D)), ((V)(2000D)), ((V)(1700D)), ((V)(2300D))), NewObj(2).Put("breathe", ((V)(0.6))).Put("noBlink", (false ? V.True : V.False)).V);
Set(st_2232, "prop", Call(sunProp_116, V.Undef, st_2232));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("sun"))), st_2232);
b_2233 = Call(sunOut_118, V.Undef, SN_2230, SB_2177, P_2174);
Set(b_2233, "prop", Call(sunProp_116, V.Undef, V.Null));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("sunout"))), b_2233);
}
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("slide"))), Call(slideMove_119, V.Undef, P_2174, X_2173));
{
V TB_2240 = default;
TB_2240 = Call(o_10, V.Undef, TB0_120, (GetC(X_2173, "tbp", ref _ic[869]) is var _t2241 && Truthy(_t2241) ? _t2241 : NewObj(0).V));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("bouncein"))), Call(bounceIn_122, V.Undef, TB_2240, P_2174));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("bounce"))), Call(bHold_101, V.Undef, TB_2240, (GetC(X_2173, "tbOrd", ref _ic[870]) is var _t2242 && Truthy(_t2242) ? _t2242 : Arr(((V)("hop")), ((V)("jumps")), ((V)("star")), ((V)("hop")), ((V)("tuck")), ((V)("seat")), ((V)("hop")), ((V)("spin")), ((V)("sig")), ((V)("jumps")))), TBB_121, X_2173, sig_2179, Arr(((V)(150D)), ((V)(250D)), ((V)(200D))), NewObj(1).Put("breathe", ((V)(0.2))).V));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("bounceout"))), Call(bounceOut_123, V.Undef, TB_2240, P_2174));
}
{
V DG_2243 = default;
V din_2244 = default;
DG_2243 = Call(o_10, V.Undef, SB_2177, Call(hand_12, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(3D))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)(4D))), NewObj(6).Put("armL", ((V)(20D))).Put("armR", ((V)(26D))).Put("pitch", ((V)((ToNum((GetC(SB_2177, "pitch", ref _ic[871]) is var _t2245 && Truthy(_t2245) ? _t2245 : ((V)(0D)))) - 0.16)))).Put("ly", ((V)(0.6))).Put("smile", ((V)(0.7))).Put("hap", ((V)(0.3))).V, (GetC(X_2173, "dgp", ref _ic[872]) is var _t2246 && Truthy(_t2246) ? _t2246 : NewObj(0).V));
din_2244 = Fn((V _arrowThis2254, int _argc2247, V nx_2253, V _a2250, V _a2251, V _a2252, V[] _rest2248) => {
V t_2255 = default;
V v_2256 = default;
t_2255 = Call(TL_11, V.Undef, REST_9);
InvokeC(t_2255, "to", ref _ic[873], ((V)(200D)), NewObj(3).Put("sq", ((V)(0.12))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).V, ((V)("io")));
v_2256 = NewObj(0).V;
InvokeC(Call(keysOf_15, V.Undef, DG_2243), "forEach", ref _ic[874], Fn((V _arrowThis2264, int _argc2257, V p_2263, V _a2260, V _a2261, V _a2262, V[] _rest2258) => {
return SetK(v_2256, p_2263, GetK(DG_2243, p_2263));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_2255, "to", ref _ic[878], ((V)(320D)), Call(o_10, V.Undef, v_2256, NewObj(1).Put("sq", Add(GetC(DG_2243, "sq", ref _ic[877]), ((V)(0.1)))).V), ((V)("i"))), "to", ref _ic[879], ((V)(180D)), NewObj(1).Put("sq", ((V)((ToNum(GetC(DG_2243, "sq", ref _ic[876])) - 0.02)))).V, ((V)("o"))), "to", ref _ic[880], ((V)(200D)), NewObj(1).Put("sq", GetC(DG_2243, "sq", ref _ic[875])).V, ((V)("io")));
return InvokeC(t_2255, "out", ref _ic[881], NewObj(2).Put("next", nx_2253).Put("blend", ((V)(200D))).V);
return default;
}, 1, "", true);
{
V st_2265 = default;
st_2265 = Call(bHold_101, V.Undef, DG_2243, (GetC(X_2173, "dgOrd", ref _ic[882]) is var _t2266 && Truthy(_t2266) ? _t2266 : Arr(((V)("scoop")), ((V)("pile")), ((V)("bucket")), ((V)("pat")), ((V)("scoop")), ((V)("bucket")), ((V)("flag")), ((V)("admire")), ((V)("sig")), ((V)("crumble")))), DGB_124, X_2173, sig_2179, Arr(((V)(400D)), ((V)(600D)), ((V)(500D)), ((V)(700D))));
Set(st_2265, "prop", Call(digProp_130, V.Undef, st_2265));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("dig"))), st_2265);
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("digin"))), Call(din_2244, V.Undef, ((V)("dig"))));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("digout"))), Call(standup_23, V.Undef, DG_2243, P_2174));
}
{
V st_2267 = default;
st_2267 = Call(bHold_101, V.Undef, DG_2243, (GetC(X_2173, "blOrd", ref _ic[883]) is var _t2268 && Truthy(_t2268) ? _t2268 : Arr(((V)("stack")), ((V)("stack")), ((V)("stack")), ((V)("wobble")), ((V)("stack")), ((V)("stack")), ((V)("topple")), ((V)("giggle")), ((V)("sig")), ((V)("tidy")))), BLB_134, X_2173, sig_2179, Arr(((V)(500D)), ((V)(700D)), ((V)(600D))));
Set(st_2267, "prop", Call(blocksProp_135, V.Undef, st_2267));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("blocks"))), st_2267);
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("blocksin"))), Call(din_2244, V.Undef, ((V)("blocks"))));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("blocksout"))), Call(standup_23, V.Undef, DG_2243, P_2174));
}
}
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("water"))), Call(waterMove_137, V.Undef, X_2173));
{
V RS_2269 = default;
V st_2270 = default;
V ri_2271 = default;
RS_2269 = Call(o_10, V.Undef, SB_2177, Call(hand_12, V.Undef, ((V)(1D)), ((V)(1D)), ((V)((-2D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(3D))), NewObj(7).Put("armR", ((V)(42D))).Put("armL", ((V)(16D))).Put("pitch", ((V)((ToNum((GetC(SB_2177, "pitch", ref _ic[884]) is var _t2272 && Truthy(_t2272) ? _t2272 : ((V)(0D)))) - 0.02)))).Put("ly", ((V)(0.2))).Put("lx", ((V)(0.5))).Put("smile", ((V)(0.7))).Put("puff", ((V)(0D))).V, (GetC(X_2173, "rsp", ref _ic[885]) is var _t2273 && Truthy(_t2273) ? _t2273 : NewObj(0).V));
st_2270 = Call(bHold_101, V.Undef, RS_2269, (GetC(X_2173, "rsOrd", ref _ic[886]) is var _t2274 && Truthy(_t2274) ? _t2274 : Arr(((V)("hold")), ((V)("turn")), ((V)("hold")), ((V)("eat")), ((V)("new")), ((V)("hold")), ((V)("turn")), ((V)("fire")), ((V)("blow")), ((V)("eat")), ((V)("new")), ((V)("sig")))), RSB_138, X_2173, sig_2179, Arr(((V)(600D)), ((V)(900D)), ((V)(700D)), ((V)(1000D))));
Set(st_2270, "prop", Call(roastProp_139, V.Undef, st_2270));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("roast"))), st_2270);
ri_2271 = Call(sitdown_20, V.Undef, RS_2269, P_2174);
Set(ri_2271, "next", ((V)("roast")));
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("roastin"))), ri_2271);
SetK(S_2176, Call(nm_2175, V.Undef, ((V)("roastout"))), Call(standup_23, V.Undef, RS_2269, P_2174));
}
InvokeC(R_8, "add", ref _ic[887], S_2176);
Set(R_8, "HS", Object_assign((GetC(R_8, "HS", ref _ic[888]) is var _t2275 && Truthy(_t2275) ? _t2275 : NewObj(0).V), S_2176));
if (Truthy(key_2172)) {
SetK(BB_140, key_2172, X_2173);
}
return default;
}, 2, "bBuild", false);
R_8 = GetC(G("window"), "RiveRig", ref _ic[889]);
if (((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "REST", ref _ic[890])))) || !(Truthy(GetC(R_8, "movesV", ref _ic[891]))))) {
Call(G("setTimeout"), V.Undef, boot_2276.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(R_8, "houseV", ref _ic[892]))) {
return default;
}
Set(R_8, "houseV", ((V)(1D)));
REST_9 = GetC(R_8, "REST", ref _ic[893]);
o_10 = Fn((V _arrowThis2284, int _argc2277, V _a2279, V _a2280, V _a2281, V _a2282, V[] _rest2278) => {
V a_2283 = default;
a_2283 = RestArgs(0, _argc2277, _a2279, _a2280, _a2281, _a2282, _rest2278);
return InvokeSpread(G("Object"), "assign", new ArrBuilder().Add(NewObj(0).V).Spread(a_2283).V);
}, 1, "", true);
hand_12 = Fn((V _arrowThis2294, int _argc2285, V s_2291, V inX_2292, V y_2293, V _a2290, V[] _rest2286) => {
return (LtN(s_2291, 0D) ? NewObj(2).Put("hLx", inX_2292).Put("hLy", y_2293).V : NewObj(2).Put("hRx", ((V)((-ToNum(inX_2292))))).Put("hRy", y_2293).V);
}, 3, "", true);
both_13 = Fn((V _arrowThis2303, int _argc2295, V inX_2301, V y_2302, V _a2299, V _a2300, V[] _rest2296) => {
return Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), inX_2301, y_2302), Call(hand_12, V.Undef, ((V)(1D)), inX_2301, y_2302));
}, 2, "", true);
SIDE_14 = Fn((V _arrowThis2311, int _argc2304, V s_2310, V _a2307, V _a2308, V _a2309, V[] _rest2305) => {
return (LtN(s_2310, 0D) ? NewObj(6).Put("arm", ((V)("armL"))).Put("hx", ((V)("hLx"))).Put("hy", ((V)("hLy"))).Put("ear", ((V)("earL"))).Put("foot", ((V)("footL"))).Put("wink", ((V)("winkL"))).V : NewObj(6).Put("arm", ((V)("armR"))).Put("hx", ((V)("hRx"))).Put("hy", ((V)("hRy"))).Put("ear", ((V)("earR"))).Put("foot", ((V)("footR"))).Put("wink", ((V)("winkR"))).V);
}, 1, "", true);
keysOf_15 = Fn((V _arrowThis2319, int _argc2312, V v_2318, V _a2315, V _a2316, V _a2317, V[] _rest2313) => {
return Object_keys(v_2318);
}, 1, "", true);
BEAT_16 = NewObj(17).Put("swing", Fn((V _self2320, int _argc2321, V t_2327, V _a2324, V _a2325, V _a2326, V[] _rest2322) => {
V B_2328 = default;
V a_2329 = default;
if (_self2320.IsNullish) _self2320 = GlobalV;
B_2328 = GetC(t_2327, "B", ref _ic[894]);
a_2329 = (GetC(B_2328, "footL", ref _ic[895]) is var _t2330 && Truthy(_t2330) ? _t2330 : ((V)(0D)));
Invoke(t_2327, "osc", ((V)(2600D)), ((V)(4D)), NewObj(3).Put("footL", Add(a_2329, ((V)(1.8)))).Put("footR", ((V)((ToNum(a_2329) - 0.6)))).Put("lean", ((V)(0.5))).V, NewObj(3).Put("footL", ((V)((ToNum(a_2329) - 0.6)))).Put("footR", Add(a_2329, ((V)(1.8)))).Put("lean", ((V)((-0.5)))).V, ((V)("s")));
return InvokeC(t_2327, "back", ref _ic[896], ((V)(380D)), Arr(((V)("footL")), ((V)("footR")), ((V)("lean"))));
return default;
}, 1, "swing", false)).Put("look", Fn((V _self2331, int _argc2332, V t_2338, V _a2335, V _a2336, V _a2337, V[] _rest2333) => {
if (_self2331.IsNullish) _self2331 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2338, "e", ref _ic[897], ((V)("blink"))), "to", ref _ic[898], ((V)(420D)), NewObj(3).Put("lx", ((V)((-0.9)))).Put("turn", ((V)((-0.22)))).Put("htilt", ((V)((-4D)))).V, ((V)("io"))), "wait", ref _ic[899], ((V)(1000D))), "to", ref _ic[900], ((V)(560D)), NewObj(3).Put("lx", ((V)(0.9))).Put("turn", ((V)(0.22))).Put("htilt", ((V)(4D))).V, ((V)("io"))), "wait", ref _ic[901], ((V)(1000D)));
return InvokeC(t_2338, "back", ref _ic[902], ((V)(480D)), Arr(((V)("lx")), ((V)("turn")), ((V)("htilt"))));
return default;
}, 1, "look", false)).Put("pat", Fn((V _self2339, int _argc2340, V t_2346, V s_2347, V _a2344, V _a2345, V[] _rest2341) => {
V K_2348 = default;
V B_2349 = default;
if (_self2339.IsNullish) _self2339 = GlobalV;
s_2347 = (s_2347 is var _t2350 && Truthy(_t2350) ? _t2350 : ((V)(1D)));
K_2348 = Call(SIDE_14, V.Undef, s_2347);
B_2349 = GetC(t_2346, "B", ref _ic[903]);
InvokeC(t_2346, "to", ref _ic[905], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, s_2347, ((V)((-11D))), ((V)(9D))), NewObj(4).PutK(GetC(K_2348, "arm", ref _ic[904]), ((V)(18D))).Put("turn", ((V)((ToNum(s_2347) * 0.12)))).Put("lx", ((V)((ToNum(s_2347) * 0.6)))).Put("ly", ((V)(0.4))).V), ((V)("io")));
Invoke(t_2346, "osc", ((V)(1200D)), ((V)(3D)), NewObj(2).PutK(GetC(K_2348, "hy", ref _ic[906]), ((V)(11D))).Put("sq", Add((GetC(B_2349, "sq", ref _ic[907]) is var _t2351 && Truthy(_t2351) ? _t2351 : ((V)(0D))), ((V)(0.012)))).V, NewObj(2).PutK(GetC(K_2348, "hy", ref _ic[908]), ((V)(7D))).Put("sq", (GetC(B_2349, "sq", ref _ic[909]) is var _t2352 && Truthy(_t2352) ? _t2352 : ((V)(0D)))).V, ((V)("o")));
return InvokeC(t_2346, "back", ref _ic[913], ((V)(420D)), Arr(GetC(K_2348, "hx", ref _ic[910]), GetC(K_2348, "hy", ref _ic[911]), GetC(K_2348, "arm", ref _ic[912]), ((V)("turn")), ((V)("lx")), ((V)("ly")), ((V)("sq"))));
return default;
}, 2, "pat", false)).Put("yawn", Fn((V _self2353, int _argc2354, V t_2360, V _a2357, V _a2358, V _a2359, V[] _rest2355) => {
V B_2361 = default;
if (_self2353.IsNullish) _self2353 = GlobalV;
B_2361 = GetC(t_2360, "B", ref _ic[914]);
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_2360, "to", ref _ic[923], ((V)(320D)), NewObj(2).Put("sq", Add((GetC(B_2361, "sq", ref _ic[922]) is var _t2369 && Truthy(_t2369) ? _t2369 : ((V)(0D))), ((V)(0.03)))).Put("close", ((V)(0.35))).V), "to", ref _ic[924], ((V)(620D)), NewObj(10).Put("sq", ((V)((ToNum((GetC(B_2361, "sq", ref _ic[921]) is var _t2368 && Truthy(_t2368) ? _t2368 : ((V)(0D)))) - 0.06)))).Put("pitch", ((V)(0.4))).Put("open", ((V)(0.9))).Put("mw", ((V)(0.8))).Put("close", ((V)(0.85))).Put("armL", ((V)(120D))).Put("armR", ((V)(120D))).Put("hLy", ((V)((-3D)))).Put("hRy", ((V)((-3D)))).Put("tongue", ((V)(0.2))).V, ((V)("io"))), "osc", ((V)(700D)), ((V)(2D)), NewObj(1).Put("tilt", ((V)(1.4))).V, NewObj(1).Put("tilt", ((V)((-1.4)))).V, ((V)("s"))), "to", ref _ic[925], ((V)(520D)), NewObj(11).Put("sq", (GetC(B_2361, "sq", ref _ic[915]) is var _t2362 && Truthy(_t2362) ? _t2362 : ((V)(0D)))).Put("pitch", (GetC(B_2361, "pitch", ref _ic[916]) is var _t2363 && Truthy(_t2363) ? _t2363 : ((V)(0D)))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("close", ((V)(0.3))).Put("armL", (GetC(B_2361, "armL", ref _ic[917]) is var _t2364 && Truthy(_t2364) ? _t2364 : ((V)(0D)))).Put("armR", (GetC(B_2361, "armR", ref _ic[918]) is var _t2365 && Truthy(_t2365) ? _t2365 : ((V)(0D)))).Put("hLy", (GetC(B_2361, "hLy", ref _ic[919]) is var _t2366 && Truthy(_t2366) ? _t2366 : ((V)(0D)))).Put("hRy", (GetC(B_2361, "hRy", ref _ic[920]) is var _t2367 && Truthy(_t2367) ? _t2367 : ((V)(0D)))).Put("tongue", ((V)(0D))).Put("tilt", ((V)(0D))).V, ((V)("io"))), "e", ref _ic[926], ((V)("blink2")));
return InvokeC(t_2360, "back", ref _ic[927], ((V)(300D)), Arr(((V)("close"))));
return default;
}, 1, "yawn", false)).Put("kick", Fn((V _self2370, int _argc2371, V t_2377, V _a2374, V _a2375, V _a2376, V[] _rest2372) => {
V a_2378 = default;
if (_self2370.IsNullish) _self2370 = GlobalV;
a_2378 = (GetC(GetC(t_2377, "B", ref _ic[928]), "footL", ref _ic[929]) is var _t2379 && Truthy(_t2379) ? _t2379 : ((V)(0D)));
Invoke(InvokeC(t_2377, "to", ref _ic[934], ((V)(200D)), NewObj(2).Put("hap", ((V)(0.8))).Put("smile", ((V)(1D))).V), "osc", ((V)(1100D)), ((V)(3D)), NewObj(3).Put("footL", Add(a_2378, ((V)(3D)))).Put("footR", Add(a_2378, ((V)(3D)))).Put("sq", ((V)((ToNum((GetC(GetC(t_2377, "B", ref _ic[930]), "sq", ref _ic[931]) is var _t2380 && Truthy(_t2380) ? _t2380 : ((V)(0D)))) - 0.02)))).V, NewObj(3).Put("footL", a_2378).Put("footR", a_2378).Put("sq", (GetC(GetC(t_2377, "B", ref _ic[932]), "sq", ref _ic[933]) is var _t2381 && Truthy(_t2381) ? _t2381 : ((V)(0D)))).V, ((V)("o")));
return InvokeC(t_2377, "back", ref _ic[935], ((V)(360D)), Arr(((V)("hap")), ((V)("smile")), ((V)("footL")), ((V)("footR")), ((V)("sq"))));
return default;
}, 1, "kick", false)).Put("wiggle", Fn((V _self2382, int _argc2383, V t_2389, V _a2386, V _a2387, V _a2388, V[] _rest2384) => {
if (_self2382.IsNullish) _self2382 = GlobalV;
Invoke(InvokeC(t_2389, "to", ref _ic[936], ((V)(200D)), NewObj(2).Put("hap", ((V)(0.6))).Put("smile", ((V)(0.8))).V), "osc", ((V)(1500D)), ((V)(3D)), NewObj(2).Put("x", ((V)(1.2))).Put("tilt", ((V)(2.4))).V, NewObj(2).Put("x", ((V)((-1.2)))).Put("tilt", ((V)((-2.4)))).V, ((V)("s")));
return InvokeC(t_2389, "back", ref _ic[937], ((V)(360D)), Arr(((V)("x")), ((V)("tilt")), ((V)("hap")), ((V)("smile"))));
return default;
}, 1, "wiggle", false)).Put("hum", Fn((V _self2390, int _argc2391, V t_2397, V _a2394, V _a2395, V _a2396, V[] _rest2392) => {
if (_self2390.IsNullish) _self2390 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(t_2397, "to", ref _ic[938], ((V)(260D)), NewObj(3).Put("smile", ((V)(0.9))).Put("close", ((V)(0.5))).Put("hap", ((V)(0.5))).V), "fx", ref _ic[939], ((V)("note")), ((V)("head"))), "osc", ((V)(2400D)), ((V)(4D)), NewObj(2).Put("htilt", ((V)(6D))).Put("lean", ((V)(0.6))).V, NewObj(2).Put("htilt", ((V)((-6D)))).Put("lean", ((V)((-0.6)))).V, ((V)("s"))), "fx", ref _ic[940], ((V)("note")), ((V)("head")));
return InvokeC(t_2397, "back", ref _ic[941], ((V)(400D)), Arr(((V)("smile")), ((V)("close")), ((V)("hap")), ((V)("htilt")), ((V)("lean"))));
return default;
}, 1, "hum", false)).Put("ears", Fn((V _self2398, int _argc2399, V t_2405, V _a2402, V _a2403, V _a2404, V[] _rest2400) => {
if (_self2398.IsNullish) _self2398 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2405, "to", ref _ic[942], ((V)(90D)), NewObj(1).Put("earR", ((V)((-10D)))).V, ((V)("o"))), "to", ref _ic[943], ((V)(160D)), NewObj(1).Put("earR", ((V)(4D))).V), "to", ref _ic[944], ((V)(140D)), NewObj(1).Put("earR", ((V)(0D))).V), "wait", ref _ic[945], ((V)(500D))), "to", ref _ic[946], ((V)(90D)), NewObj(1).Put("earL", ((V)((-10D)))).V, ((V)("o"))), "to", ref _ic[947], ((V)(160D)), NewObj(1).Put("earL", ((V)(4D))).V);
return InvokeC(t_2405, "back", ref _ic[948], ((V)(160D)), Arr(((V)("earL")), ((V)("earR"))));
return default;
}, 1, "ears", false)).Put("wag", Fn((V _self2406, int _argc2407, V t_2413, V _a2410, V _a2411, V _a2412, V[] _rest2408) => {
if (_self2406.IsNullish) _self2406 = GlobalV;
Invoke(InvokeC(t_2413, "to", ref _ic[949], ((V)(200D)), NewObj(2).Put("hap", ((V)(0.5))).Put("smile", ((V)(0.7))).V), "osc", ((V)(1800D)), ((V)(5D)), NewObj(1).Put("wag", ((V)(20D))).V, NewObj(1).Put("wag", ((V)((-20D)))).V, ((V)("io")));
return InvokeC(t_2413, "back", ref _ic[950], ((V)(300D)), Arr(((V)("wag")), ((V)("hap")), ((V)("smile"))));
return default;
}, 1, "wag", false)).Put("giggle", Fn((V _self2414, int _argc2415, V t_2421, V s_2422, V _a2419, V _a2420, V[] _rest2416) => {
V K_2423 = default;
if (_self2414.IsNullish) _self2414 = GlobalV;
s_2422 = (s_2422 is var _t2424 && Truthy(_t2424) ? _t2424 : ((V)(1D)));
K_2423 = Call(SIDE_14, V.Undef, s_2422);
Invoke(InvokeC(t_2421, "to", ref _ic[956], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, s_2422, ((V)(9D)), ((V)((-12D)))), NewObj(6).PutK(GetC(K_2423, "arm", ref _ic[955]), ((V)(30D))).Put("blush", ((V)(0.8))).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.6))).Put("smile", ((V)(1D))).Put("htilt", ((V)((ToNum(s_2422) * 4D)))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), NewObj(1).Put("sq", Add((GetC(GetC(t_2421, "B", ref _ic[951]), "sq", ref _ic[952]) is var _t2425 && Truthy(_t2425) ? _t2425 : ((V)(0D))), ((V)(0.025)))).V, NewObj(1).Put("sq", (GetC(GetC(t_2421, "B", ref _ic[953]), "sq", ref _ic[954]) is var _t2426 && Truthy(_t2426) ? _t2426 : ((V)(0D)))).V, ((V)("o")));
return InvokeC(t_2421, "back", ref _ic[960], ((V)(420D)), Arr(GetC(K_2423, "hx", ref _ic[957]), GetC(K_2423, "hy", ref _ic[958]), GetC(K_2423, "arm", ref _ic[959]), ((V)("blush")), ((V)("hap")), ((V)("sqz")), ((V)("smile")), ((V)("htilt")), ((V)("sq"))));
return default;
}, 2, "giggle", false)).Put("bounce", Fn((V _self2427, int _argc2428, V t_2434, V _a2431, V _a2432, V _a2433, V[] _rest2429) => {
V L_2435 = default;
V Q_2436 = default;
if (_self2427.IsNullish) _self2427 = GlobalV;
L_2435 = (GetC(GetC(t_2434, "B", ref _ic[961]), "lift", ref _ic[962]) is var _t2437 && Truthy(_t2437) ? _t2437 : ((V)(0D)));
Q_2436 = (GetC(GetC(t_2434, "B", ref _ic[963]), "sq", ref _ic[964]) is var _t2438 && Truthy(_t2438) ? _t2438 : ((V)(0D)));
InvokeC(t_2434, "to", ref _ic[965], ((V)(180D)), NewObj(3).Put("hap", ((V)(0.8))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V);
{
double i_2439 = 0;
i_2439 = 0D;
while (true) {
if (!((i_2439 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_2434, "to", ref _ic[966], ((V)(130D)), NewObj(2).Put("sq", Add(Q_2436, ((V)(0.08)))).Put("lift", L_2435).V, ((V)("i"))), "to", ref _ic[967], ((V)(200D)), NewObj(2).Put("sq", ((V)((ToNum(Q_2436) - 0.05)))).Put("lift", Add(L_2435, ((V)(2.6)))).V, ((V)("o"))), "to", ref _ic[968], ((V)(170D)), NewObj(2).Put("sq", Q_2436).Put("lift", L_2435).V, ((V)("i")));
i_2439++;
}
}
return InvokeC(t_2434, "back", ref _ic[969], ((V)(300D)), Arr(((V)("hap")), ((V)("smile")), ((V)("open")), ((V)("sq")), ((V)("lift"))));
return default;
}, 1, "bounce", false)).Put("wave", Fn((V _self2441, int _argc2442, V t_2448, V s_2449, V _a2446, V _a2447, V[] _rest2443) => {
V K_2450 = default;
if (_self2441.IsNullish) _self2441 = GlobalV;
s_2449 = (s_2449 is var _t2451 && Truthy(_t2451) ? _t2451 : ((V)(1D)));
K_2450 = Call(SIDE_14, V.Undef, s_2449);
Invoke(InvokeC(t_2448, "to", ref _ic[974], ((V)(380D)), NewObj(6).PutK(GetC(K_2450, "arm", ref _ic[972]), ((V)(145D))).PutK(GetC(K_2450, "hy", ref _ic[973]), ((V)((-3D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("htilt", ((V)((ToNum(s_2449) * 4D)))).V, ((V)("o"))), "osc", ((V)(1400D)), ((V)(3D)), NewObj(1).PutK(GetC(K_2450, "arm", ref _ic[970]), ((V)(118D))).V, NewObj(1).PutK(GetC(K_2450, "arm", ref _ic[971]), ((V)(160D))).V, ((V)("io")));
return InvokeC(t_2448, "back", ref _ic[977], ((V)(420D)), Arr(GetC(K_2450, "arm", ref _ic[975]), GetC(K_2450, "hy", ref _ic[976]), ((V)("hap")), ((V)("smile")), ((V)("open")), ((V)("htilt"))));
return default;
}, 2, "wave", false)).Put("nod", Fn((V _self2452, int _argc2453, V t_2459, V _a2456, V _a2457, V _a2458, V[] _rest2454) => {
if (_self2452.IsNullish) _self2452 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2459, "to", ref _ic[978], ((V)(600D)), NewObj(2).Put("close", ((V)(0.75))).Put("pitch", ((V)((-0.18)))).V, ((V)("io"))), "wait", ref _ic[979], ((V)(500D))), "to", ref _ic[980], ((V)(140D)), NewObj(3).Put("pitch", ((V)(0.05))).Put("close", ((V)(0D))).Put("wide", ((V)(0.5))).V, ((V)("o"))), "e", ref _ic[981], ((V)("blink2")));
return InvokeC(t_2459, "back", ref _ic[982], ((V)(380D)), Arr(((V)("close")), ((V)("pitch")), ((V)("wide"))));
return default;
}, 1, "nod", false)).Put("stretch", Fn((V _self2460, int _argc2461, V t_2467, V _a2464, V _a2465, V _a2466, V[] _rest2462) => {
V B_2468 = default;
if (_self2460.IsNullish) _self2460 = GlobalV;
B_2468 = GetC(t_2467, "B", ref _ic[983]);
Invoke(InvokeC(InvokeC(t_2467, "to", ref _ic[987], ((V)(700D)), NewObj(10).Put("armL", ((V)(165D))).Put("armR", ((V)(165D))).Put("hLy", ((V)((-5D)))).Put("hRy", ((V)((-5D)))).Put("sq", ((V)((ToNum((GetC(B_2468, "sq", ref _ic[984]) is var _t2469 && Truthy(_t2469) ? _t2469 : ((V)(0D)))) - 0.09)))).Put("close", ((V)(0.9))).Put("open", ((V)(0.45))).Put("pitch", ((V)(0.35))).Put("footL", Add((GetC(B_2468, "footL", ref _ic[985]) is var _t2470 && Truthy(_t2470) ? _t2470 : ((V)(0D))), ((V)(2D)))).Put("footR", Add((GetC(B_2468, "footR", ref _ic[986]) is var _t2471 && Truthy(_t2471) ? _t2471 : ((V)(0D))), ((V)(2D)))).V, ((V)("io"))), "wait", ref _ic[988], ((V)(500D))), "osc", ((V)(500D)), ((V)(2D)), NewObj(1).Put("tilt", ((V)(1.2))).V, NewObj(1).Put("tilt", ((V)((-1.2)))).V, ((V)("s")));
return InvokeC(t_2467, "back", ref _ic[989], ((V)(650D)), Arr(((V)("armL")), ((V)("armR")), ((V)("hLy")), ((V)("hRy")), ((V)("sq")), ((V)("close")), ((V)("open")), ((V)("pitch")), ((V)("footL")), ((V)("footR")), ((V)("tilt"))));
return default;
}, 1, "stretch", false)).Put("sigh", Fn((V _self2472, int _argc2473, V t_2479, V _a2476, V _a2477, V _a2478, V[] _rest2474) => {
V B_2480 = default;
if (_self2472.IsNullish) _self2472 = GlobalV;
B_2480 = GetC(t_2479, "B", ref _ic[990]);
InvokeC(InvokeC(InvokeC(t_2479, "to", ref _ic[995], ((V)(900D)), NewObj(4).Put("sq", ((V)((ToNum((GetC(B_2480, "sq", ref _ic[993]) is var _t2483 && Truthy(_t2483) ? _t2483 : ((V)(0D)))) - 0.05)))).Put("lift", Add((GetC(B_2480, "lift", ref _ic[994]) is var _t2484 && Truthy(_t2484) ? _t2484 : ((V)(0D))), ((V)(0.8)))).Put("close", ((V)(0.6))).Put("open", ((V)(0.2))).V, ((V)("s"))), "to", ref _ic[996], ((V)(1300D)), NewObj(5).Put("sq", Add((GetC(B_2480, "sq", ref _ic[991]) is var _t2481 && Truthy(_t2481) ? _t2481 : ((V)(0D))), ((V)(0.07)))).Put("lift", (GetC(B_2480, "lift", ref _ic[992]) is var _t2482 && Truthy(_t2482) ? _t2482 : ((V)(0D)))).Put("close", ((V)(0.8))).Put("open", ((V)(0.1))).Put("smile", ((V)(0.9))).V, ((V)("s"))), "wait", ref _ic[997], ((V)(400D)));
return InvokeC(t_2479, "back", ref _ic[998], ((V)(700D)), Arr(((V)("sq")), ((V)("lift")), ((V)("close")), ((V)("open")), ((V)("smile"))));
return default;
}, 1, "sigh", false)).Put("doze", Fn((V _self2485, int _argc2486, V t_2492, V _a2489, V _a2490, V _a2491, V[] _rest2487) => {
if (_self2485.IsNullish) _self2485 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_2492, "to", ref _ic[1007], ((V)(900D)), NewObj(3).Put("close", ((V)(1D))).Put("pitch", ((V)((ToNum((GetC(GetC(t_2492, "B", ref _ic[1005]), "pitch", ref _ic[1006]) is var _t2496 && Truthy(_t2496) ? _t2496 : ((V)(0D)))) - 0.2)))).Put("htilt", ((V)(5D))).V, ((V)("s"))), "osc", ((V)(2400D)), ((V)(2D)), NewObj(1).Put("pitch", ((V)((ToNum((GetC(GetC(t_2492, "B", ref _ic[1001]), "pitch", ref _ic[1002]) is var _t2494 && Truthy(_t2494) ? _t2494 : ((V)(0D)))) - 0.3)))).V, NewObj(1).Put("pitch", ((V)((ToNum((GetC(GetC(t_2492, "B", ref _ic[1003]), "pitch", ref _ic[1004]) is var _t2495 && Truthy(_t2495) ? _t2495 : ((V)(0D)))) - 0.16)))).V, ((V)("s"))), "to", ref _ic[1008], ((V)(160D)), NewObj(4).Put("close", ((V)(0D))).Put("wide", ((V)(0.6))).Put("pitch", (GetC(GetC(t_2492, "B", ref _ic[999]), "pitch", ref _ic[1000]) is var _t2493 && Truthy(_t2493) ? _t2493 : ((V)(0D)))).Put("htilt", ((V)(0D))).V, ((V)("o"))), "e", ref _ic[1009], ((V)("blink2")));
return InvokeC(t_2492, "back", ref _ic[1010], ((V)(420D)), Arr(((V)("close")), ((V)("pitch")), ((V)("htilt")), ((V)("wide"))));
return default;
}, 1, "doze", false)).Put("belly", Fn((V _self2497, int _argc2498, V t_2504, V s_2505, V _a2502, V _a2503, V[] _rest2499) => {
V K_2506 = default;
if (_self2497.IsNullish) _self2497 = GlobalV;
s_2505 = (s_2505 is var _t2507 && Truthy(_t2507) ? _t2507 : ((V)((-1D))));
K_2506 = Call(SIDE_14, V.Undef, s_2505);
InvokeC(Invoke(InvokeC(t_2504, "to", ref _ic[1014], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, s_2505, ((V)(6D)), ((V)(6D))), NewObj(1).PutK(GetC(K_2506, "arm", ref _ic[1013]), ((V)(10D))).V), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), NewObj(1).PutK(GetC(K_2506, "hy", ref _ic[1011]), ((V)(8D))).V, NewObj(1).PutK(GetC(K_2506, "hy", ref _ic[1012]), ((V)(5D))).V, ((V)("o"))), "to", ref _ic[1015], ((V)(200D)), NewObj(2).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V);
return InvokeC(t_2504, "back", ref _ic[1019], ((V)(460D)), Arr(GetC(K_2506, "hx", ref _ic[1016]), GetC(K_2506, "hy", ref _ic[1017]), GetC(K_2506, "arm", ref _ic[1018]), ((V)("smile")), ((V)("hap"))));
return default;
}, 2, "belly", false)).V;
SIT0_17 = Call(o_10, V.Undef, NewObj(4).Put("sit", ((V)(1D))).Put("sq", ((V)(0.1))).Put("lift", ((V)((-2.6)))).Put("pitch", ((V)(0.06))).V, Call(both_13, V.Undef, ((V)(6D)), ((V)(3D))));
LNG0_18 = Call(o_10, V.Undef, NewObj(14).Put("sit", ((V)(1D))).Put("sq", ((V)(0.14))).Put("lift", ((V)((-3.6)))).Put("pitch", ((V)(0.3))).Put("close", ((V)(0.5))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.25))).Put("armL", ((V)(34D))).Put("armR", ((V)(34D))).Put("footL", ((V)(2D))).Put("footR", ((V)(0.3))).Put("tilt", ((V)((-3.5)))).Put("htilt", ((V)(6D))).Put("lean", ((V)((-0.7)))).V, Call(both_13, V.Undef, ((V)((-2D))), ((V)((-1D)))));
ss_25 = Fn((V _arrowThis2514, int _argc2508, V x_1339, V _a2511, V _a2512, V _a2513, V[] _rest2509) => {
return ((V)((LeN(x_1339, 0D) ? 0D : (GeN(x_1339, 1D) ? 1D : ((ToNum(x_1339) * ToNum(x_1339)) * (3D - (2D * ToNum(x_1339))))))));
}, 1, "", true);
TWO_26 = NewObj(3).Put("pip", ((V)(1D))).Put("puff", ((V)(1D))).Put("pearl", ((V)(1D))).V;
LAP_27 = NewObj(8).Put("bubbly", ((V)(1D))).Put("twinkle", ((V)(1D))).Put("jelli", ((V)(1D))).Put("finn", ((V)(1D))).Put("aurora", ((V)(1D))).Put("sealy", ((V)(1D))).Put("shelly", ((V)(1D))).Put("batty", ((V)(1D))).V;
RIGID_28 = NewObj(19).Put("puddi", ((V)(1D))).Put("cakey", ((V)(1D))).Put("maca", ((V)(1D))).Put("melo", ((V)(1D))).Put("choco", ((V)(1D))).Put("chip", ((V)(1D))).Put("twisty", ((V)(1D))).Put("crois", ((V)(1D))).Put("mochi", ((V)(1D))).Put("frybo", ((V)(1D))).Put("boba", ((V)(1D))).Put("bunbun", ((V)(1D))).Put("mallow", ((V)(1D))).Put("dunkie", ((V)(1D))).Put("scoop", ((V)(1D))).Put("cuppy", ((V)(1D))).Put("kernel", ((V)(1D))).Put("bao", ((V)(1D))).Put("chefbun", ((V)(1D))).V;
WX_29 = NewObj(78).Put("mittens", NewObj(2).Put("laughA", NewObj(1).Put("curl", ((V)(0.5))).V).Put("nz", NewObj(1).Put("curl", ((V)(0.7))).V).V).Put("biscuit", NewObj(4).Put("laughA", NewObj(1).Put("wag", ((V)(26D))).V).Put("laughB", NewObj(1).Put("wag", ((V)((-26D)))).V).Put("cheer", NewObj(2).Put("earL", ((V)((-14D)))).Put("earR", ((V)((-14D)))).V).Put("nz", NewObj(1).Put("wag", ((V)(18D))).V).V).Put("prickle", NewObj(1).Put("gasp", NewObj(9).Put("curl", ((V)(1D))).Put("sq", ((V)(0.24))).Put("close", ((V)(1D))).Put("armL", ((V)((-10D)))).Put("armR", ((V)((-10D)))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).V).V).Put("nibbles", NewObj(2).Put("laugh", NewObj(1).Put("puff", ((V)(0.8))).V).Put("gasp", NewObj(1).Put("puff", ((V)(1D))).V).V).Put("quill", NewObj(1).Put("gasp", NewObj(1).Put("blush", ((V)(1D))).V).V).Put("poppy", NewObj(1).Put("cheer", NewObj(2).Put("earL", ((V)((-16D)))).Put("earR", ((V)((-16D)))).V).V).Put("duchess", NewObj(2).Put("laugh", NewObj(3).Put("sqz", ((V)(0.3))).Put("close", ((V)(0.5))).Put("open", ((V)(0.25))).V).Put("aww", NewObj(1).Put("tongue", ((V)(0D))).V).V).Put("mamapaws", NewObj(2).Put("aww", NewObj(1).Put("close", ((V)(0.7))).V).Put("nz", NewObj(1).Put("wag", ((V)(12D))).V).V).Put("nimbo", NewObj(2).Put("awwFx", Arr(((V)("drop")), ((V)("body")), ((V)(4D)))).Put("gasp", NewObj(1).Put("sq", ((V)(0.24))).V).V).Put("lumi", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("head")), ((V)(5D)))).V).Put("bubbly", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("body")), ((V)(4D)))).V).Put("twinkle", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("body")), ((V)(6D)))).V).Put("zappi", NewObj(3).Put("gasp", NewObj(1).Put("zap", ((V)(1D))).V).Put("cheer", NewObj(1).Put("zap", ((V)(0.7))).V).Put("cheerFx", Arr(((V)("spark")), ((V)("body")), ((V)(6D)))).V).Put("plip", NewObj(1).Put("awwFx", Arr(((V)("drop")), ((V)("head")), ((V)(2D)))).V).Put("breeze", NewObj(2).Put("gasp", NewObj(1).Put("puff", ((V)(0.6))).V).Put("cheerFx", Arr(((V)("gust")), ((V)("head")))).V).Put("dusty", NewObj(1).Put("cheerFx", Arr(((V)("dust")), ((V)("body")), ((V)(4D)))).V).Put("aurora", NewObj(2).Put("cheer", NewObj(1).Put("spout", ((V)(1D))).V).Put("cheerFx", Arr(((V)("drop")), ((V)("head")), ((V)(4D)))).V).Put("mallow", NewObj(1).Put("aww", NewObj(1).Put("sq", ((V)(0.26))).V).V).Put("bao", NewObj(1).Put("cheerFx", Arr(((V)("steam")), ((V)("head")))).V).Put("dunkie", NewObj(1).Put("cheerFx", Arr(((V)("sprinkle")), ((V)("head")))).V).Put("frybo", NewObj(2).Put("cheer", NewObj(1).Put("fw", ((V)(1D))).V).Put("gasp", NewObj(1).Put("fw", ((V)(0.6))).V).V).Put("bunbun", NewObj(2).Put("gasp", NewObj(1).Put("split", ((V)(0.5))).V).Put("cheer", NewObj(1).Put("split", ((V)(0.3))).V).V).Put("choco", NewObj(1).Put("aww", NewObj(1).Put("melt", ((V)(0.4))).V).V).Put("scoop", NewObj(2).Put("laughA", NewObj(1).Put("chb", ((V)(1D))).V).Put("laughB", NewObj(1).Put("chb", ((V)(0D))).V).V).Put("boba", NewObj(1).Put("cheer", NewObj(1).Put("slurp", ((V)(0.6))).V).V).Put("chefbun", NewObj(0).V).Put("pip", NewObj(0).V).Put("jelli", NewObj(2).Put("laughA", NewObj(1).Put("sq", ((V)(0.2))).V).Put("laughB", NewObj(1).Put("sq", ((V)(0.02))).V).V).Put("finn", NewObj(3).Put("laughA", NewObj(1).Put("wag", ((V)(24D))).V).Put("laughB", NewObj(1).Put("wag", ((V)((-24D)))).V).Put("cheerFx", Arr(((V)("drop")), ((V)("body")), ((V)(4D)))).V).Put("sealy", NewObj(1).Put("clap", NewObj(1).Put("open", ((V)(0.5))).V).V).Put("puff", NewObj(1).Put("gasp", NewObj(2).Put("blo", ((V)(0.8))).Put("puff", ((V)(0.8))).V).V).Put("shelly", NewObj(1).Put("gasp", NewObj(1).Put("hid", ((V)(0.85))).V).V).Put("octo", NewObj(2).Put("gasp", NewObj(1).Put("ocl", ((V)(1D))).V).Put("cheer", NewObj(1).Put("osp", ((V)(1D))).V).V).Put("marina", NewObj(1).Put("cheer", NewObj(1).Put("tlf", ((V)(0.7))).V).V).Put("pearl", NewObj(2).Put("cheer", NewObj(1).Put("glow", ((V)(1D))).V).Put("cheerFx", Arr(((V)("spark")), ((V)("head")), ((V)(4D)))).V).Put("pina", NewObj(1).Put("cheer", NewObj(1).Put("crw", ((V)(1D))).V).V).Put("avo", NewObj(1).Put("gasp", NewObj(1).Put("pp", ((V)(0.4))).V).V).Put("berri", NewObj(1).Put("gasp", NewObj(1).Put("stw", ((V)(1D))).V).V).Put("lemmy", NewObj(1).Put("aww", NewObj(1).Put("sqz", ((V)(1D))).V).V).Put("kiwi", NewObj(1).Put("gasp", NewObj(1).Put("fzz", ((V)(1D))).V).V).Put("melo", NewObj(2).Put("laughA", NewObj(1).Put("sdj", ((V)(1D))).V).Put("laughB", NewObj(1).Put("sdj", ((V)(0D))).V).V).Put("peachy", NewObj(1).Put("aww", NewObj(1).Put("blush", ((V)(1D))).V).V).Put("pitaya", NewObj(1).Put("gasp", NewObj(2).Put("brf", ((V)(1D))).Put("wsp", ((V)(0.8))).V).V).Put("tutti", NewObj(2).Put("cheer", NewObj(1).Put("wfl", ((V)(1D))).V).Put("cheerFx", Arr(((V)("dust")), ((V)("body")), ((V)(3D)))).V).Put("kiko", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("head")), ((V)(3D)))).V).Put("teddy", NewObj(1).Put("aww", NewObj(1).Put("close", ((V)(0.6))).V).V).Put("hoot", NewObj(1).Put("gasp", NewObj(2).Put("tfl", ((V)(1D))).Put("wide", ((V)(1D))).V).V).Put("leo", NewObj(2).Put("gasp", NewObj(1).Put("mfl", ((V)(1D))).V).Put("cheer", NewObj(1).Put("mfl", ((V)(0.7))).V).V).Put("panko", NewObj(0).V).Put("acorn", NewObj(1).Put("gasp", NewObj(1).Put("tfl", ((V)(1D))).V).V).Put("fawn", NewObj(1).Put("gasp", NewObj(2).Put("earL", ((V)((-14D)))).Put("earR", ((V)((-14D)))).V).V).Put("moss", NewObj(2).Put("laughA", NewObj(1).Put("cb", ((V)(1D))).V).Put("laughB", NewObj(1).Put("cb", ((V)(0D))).V).V).Put("sprout", NewObj(1).Put("cheer", NewObj(1).Put("blm", ((V)(1D))).V).V).Put("hana", NewObj(1).Put("gasp", NewObj(2).Put("flL", ((V)(1D))).Put("flR", ((V)(1D))).V).V).Put("boo", NewObj(1).Put("gasp", NewObj(1).Put("gho", ((V)(0.5))).V).V).Put("pixie", NewObj(2).Put("cheer", NewObj(1).Put("wfl", ((V)(1D))).V).Put("cheerFx", Arr(((V)("dust")), ((V)("body")), ((V)(4D)))).V).Put("floof", NewObj(1).Put("gasp", NewObj(1).Put("fzz", ((V)(1D))).V).V).Put("unibun", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("head")), ((V)(5D)))).V).Put("gumdrop", NewObj(2).Put("laughA", NewObj(1).Put("jig", ((V)(1D))).V).Put("laughB", NewObj(1).Put("jig", ((V)(0.3))).V).V).Put("ember", NewObj(2).Put("gasp", NewObj(1).Put("cfl", ((V)(1D))).V).Put("cheer", NewObj(1).Put("cfl", ((V)(1D))).V).V).Put("drako", NewObj(2).Put("gasp", NewObj(1).Put("wsp", ((V)(1D))).V).Put("cheer", NewObj(2).Put("wsp", ((V)(1D))).Put("wfl", ((V)(1D))).V).V).Put("jinni", NewObj(1).Put("cheer", NewObj(2).Put("glo", ((V)(1D))).Put("gwh", ((V)(1D))).V).V).Put("cuppy", NewObj(1).Put("cheerFx", Arr(((V)("sprinkle")), ((V)("head")))).V).Put("chip", NewObj(0).V).Put("twisty", NewObj(0).V).Put("crois", NewObj(0).V).Put("maca", NewObj(0).V).Put("puddi", NewObj(1).Put("laughA", NewObj(1).Put("sq", ((V)(0.2))).V).V).Put("mochi", NewObj(1).Put("aww", NewObj(1).Put("sq", ((V)(0.24))).V).V).Put("cakey", NewObj(0).V).Put("sugarplum", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("head")), ((V)(3D)))).V).Put("gourdy", NewObj(0).V).Put("batty", NewObj(1).Put("gasp", NewObj(2).Put("armL", ((V)(70D))).Put("armR", ((V)(70D))).V).V).Put("kernel", NewObj(0).V).Put("hexie", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("head")), ((V)(4D)))).V).Put("mumbles", NewObj(0).V).Put("hocus", NewObj(1).Put("cheerFx", Arr(((V)("spark")), ((V)("body")), ((V)(4D)))).V).Put("countsquishula", NewObj(1).Put("gasp", NewObj(3).Put("armL", ((V)(90D))).Put("hLy", ((V)((-10D)))).Put("hLx", ((V)(6D))).V).V).V;
WBEAT_30 = NewObj(7).Put("leanin", Fn((V _self2515, int _argc2516, V t_2522, V X_2523, V _a2520, V _a2521, V[] _rest2517) => {
V B_2524 = default;
if (_self2515.IsNullish) _self2515 = GlobalV;
B_2524 = GetC(t_2522, "B", ref _ic[1020]);
InvokeC(InvokeC(InvokeC(InvokeC(t_2522, "to", ref _ic[1024], ((V)(700D)), Call(o_10, V.Undef, NewObj(6).Put("pitch", ((V)((ToNum((GetC(B_2524, "pitch", ref _ic[1021]) is var _t2525 && Truthy(_t2525) ? _t2525 : ((V)(0D)))) - 0.14)))).Put("sq", Add((GetC(B_2524, "sq", ref _ic[1022]) is var _t2526 && Truthy(_t2526) ? _t2526 : ((V)(0D))), ((V)(0.03)))).Put("wide", ((V)(0.5))).Put("mw", ((V)(0.6))).Put("open", ((V)(0.12))).Put("ly", ((V)(0.1))).V, GetC(X_2523, "lean", ref _ic[1023])), ((V)("io"))), "wait", ref _ic[1025], ((V)(1300D))), "to", ref _ic[1026], ((V)(240D)), NewObj(2).Put("wide", ((V)(0.9))).Put("open", ((V)(0.3))).V, ((V)("o"))), "wait", ref _ic[1027], ((V)(500D)));
return InvokeC(t_2522, "back", ref _ic[1028], ((V)(600D)));
return default;
}, 2, "leanin", false)).Put("laugh", Fn((V _self2527, int _argc2528, V t_2534, V X_2535, V _a2532, V _a2533, V[] _rest2529) => {
V B_2536 = default;
V L_2537 = default;
V Q_2538 = default;
if (_self2527.IsNullish) _self2527 = GlobalV;
B_2536 = GetC(t_2534, "B", ref _ic[1029]);
L_2537 = (GetC(B_2536, "lift", ref _ic[1030]) is var _t2539 && Truthy(_t2539) ? _t2539 : ((V)(0D)));
Q_2538 = (GetC(B_2536, "sq", ref _ic[1031]) is var _t2540 && Truthy(_t2540) ? _t2540 : ((V)(0D)));
Invoke(InvokeC(t_2534, "to", ref _ic[1035], ((V)(220D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)(5D))), NewObj(4).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.55))).Put("sqz", ((V)(0.8))).V, GetC(X_2535, "laugh", ref _ic[1034])), ((V)("o"))), "osc", ((V)(1500D)), ((V)(7D)), Call(o_10, V.Undef, NewObj(3).Put("sq", Add(Q_2538, ((V)(0.045)))).Put("lift", Add(L_2537, ((V)(0.6)))).Put("htilt", ((V)(4D))).V, GetC(X_2535, "laughA", ref _ic[1032])), Call(o_10, V.Undef, NewObj(3).Put("sq", ((V)((ToNum(Q_2538) - 0.01)))).Put("lift", L_2537).Put("htilt", ((V)((-4D)))).V, GetC(X_2535, "laughB", ref _ic[1033])), ((V)("o")));
return InvokeC(t_2534, "back", ref _ic[1036], ((V)(450D)));
return default;
}, 2, "laugh", false)).Put("gasp", Fn((V _self2541, int _argc2542, V t_2548, V X_2549, V _a2546, V _a2547, V[] _rest2543) => {
V B_2550 = default;
V L_2551 = default;
V Q_2552 = default;
if (_self2541.IsNullish) _self2541 = GlobalV;
B_2550 = GetC(t_2548, "B", ref _ic[1037]);
L_2551 = (GetC(B_2550, "lift", ref _ic[1038]) is var _t2553 && Truthy(_t2553) ? _t2553 : ((V)(0D)));
Q_2552 = (GetC(B_2550, "sq", ref _ic[1039]) is var _t2554 && Truthy(_t2554) ? _t2554 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_2548, "to", ref _ic[1042], ((V)(170D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-12D)))), NewObj(8).Put("armL", ((V)(34D))).Put("armR", ((V)(34D))).Put("wide", ((V)(1D))).Put("open", ((V)(0.6))).Put("mw", ((V)(0.5))).Put("lift", Add(L_2551, ((V)(1.4)))).Put("sq", ((V)((ToNum(Q_2552) - 0.05)))).Put("pitch", Add((GetC(B_2550, "pitch", ref _ic[1040]) is var _t2555 && Truthy(_t2555) ? _t2555 : ((V)(0D))), ((V)(0.1)))).V, GetC(X_2549, "gasp", ref _ic[1041])), ((V)("o"))), "wait", ref _ic[1043], ((V)(1000D))), "to", ref _ic[1044], ((V)(500D)), NewObj(3).Put("wide", ((V)(0.4))).Put("open", ((V)(0.2))).Put("lift", L_2551).V, ((V)("io"))), "wait", ref _ic[1045], ((V)(300D)));
return InvokeC(t_2548, "back", ref _ic[1046], ((V)(520D)));
return default;
}, 2, "gasp", false)).Put("popcorn", Fn((V _self2556, int _argc2557, V t_2563, V X_2564, V two_2565, V _a2562, V[] _rest2558) => {
V B_2566 = default;
V p0_2567 = default;
if (_self2556.IsNullish) _self2556 = GlobalV;
B_2566 = GetC(t_2563, "B", ref _ic[1047]);
p0_2567 = (GetC(B_2566, "pitch", ref _ic[1048]) is var _t2568 && Truthy(_t2568) ? _t2568 : ((V)(0D)));
if (SEqS(two_2565, "lap")) {
{
double i_2569 = 0;
i_2569 = 0D;
while (true) {
if (!((i_2569 < 3D))) break;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_2563, "to", ref _ic[1051], ((V)(340D)), NewObj(4).Put("pitch", ((V)((ToNum(p0_2567) - 0.24)))).Put("ly", ((V)(0.7))).Put("open", ((V)(0.3))).Put("sq", Add((GetC(B_2566, "sq", ref _ic[1050]) is var _t2572 && Truthy(_t2572) ? _t2572 : ((V)(0D))), ((V)(0.03)))).V, ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), NewObj(2).Put("open", ((V)(0.25))).Put("puff", ((V)(0.5))).V, NewObj(2).Put("open", ((V)(0D))).Put("puff", ((V)(0.2))).V, ((V)("l"))), "fx", ref _ic[1052], ((V)("crumb")), ((V)("mouth"))), "to", ref _ic[1053], ((V)(320D)), NewObj(5).Put("pitch", p0_2567).Put("ly", ((V)(0D))).Put("open", ((V)(0D))).Put("puff", ((V)(0D))).Put("sq", (GetC(B_2566, "sq", ref _ic[1049]) is var _t2571 && Truthy(_t2571) ? _t2571 : ((V)(0D)))).V, ((V)("io"))), "wait", ref _ic[1054], ((V)(300D)));
i_2569++;
}
}
} else {
if (Truthy(two_2565)) {
InvokeC(t_2563, "to", ref _ic[1055], ((V)(320D)), Call(both_13, V.Undef, ((V)(7D)), ((V)((-1D)))));
{
double i_2573 = 0;
i_2573 = 0D;
while (true) {
if (!((i_2573 < 3D))) break;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_2563, "to", ref _ic[1056], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-12D)))), NewObj(4).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("open", ((V)(0.35))).Put("pitch", ((V)((ToNum(p0_2567) - 0.05)))).V), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), NewObj(2).Put("open", ((V)(0.25))).Put("puff", ((V)(0.5))).V, NewObj(2).Put("open", ((V)(0D))).Put("puff", ((V)(0.2))).V, ((V)("l"))), "fx", ref _ic[1057], ((V)("crumb")), ((V)("mouth"))), "to", ref _ic[1058], ((V)(300D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)((-1D)))), NewObj(5).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("open", ((V)(0D))).Put("puff", ((V)(0D))).Put("pitch", p0_2567).V), ((V)("io"))), "wait", ref _ic[1059], ((V)(240D)));
i_2573++;
}
}
} else {
InvokeC(t_2563, "to", ref _ic[1060], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(5D)), ((V)(1D))), NewObj(1).Put("armL", ((V)(8D))).V));
{
double i_2575 = 0;
i_2575 = 0D;
while (true) {
if (!((i_2575 < 3D))) break;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_2563, "to", ref _ic[1061], ((V)(240D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(13D)), ((V)(1D))), NewObj(2).Put("armR", ((V)(6D))).Put("ly", ((V)(0.5))).V), ((V)("io"))), "to", ref _ic[1062], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-14D)))), NewObj(3).Put("armR", ((V)(36D))).Put("open", ((V)(0.35))).Put("ly", ((V)(0D))).V), ((V)("io"))), "osc", ((V)(600D)), ((V)(3D)), NewObj(2).Put("open", ((V)(0.25))).Put("puff", ((V)(0.5))).V, NewObj(2).Put("open", ((V)(0D))).Put("puff", ((V)(0.2))).V, ((V)("l"))), "fx", ref _ic[1063], ((V)("crumb")), ((V)("mouth"))), "to", ref _ic[1064], ((V)(260D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(3D))), NewObj(3).Put("armR", ((V)(0D))).Put("puff", ((V)(0D))).Put("open", ((V)(0D))).V), ((V)("io"))), "wait", ref _ic[1065], ((V)(200D)));
i_2575++;
}
}
}
}
InvokeC(t_2563, "to", ref _ic[1066], ((V)(200D)), NewObj(2).Put("smile", ((V)(1D))).Put("hap", ((V)(0.5))).V);
return InvokeC(t_2563, "back", ref _ic[1067], ((V)(420D)));
return default;
}, 3, "popcorn", false)).Put("clap", Fn((V _self2577, int _argc2578, V t_2584, V X_2585, V _a2582, V _a2583, V[] _rest2579) => {
if (_self2577.IsNullish) _self2577 = GlobalV;
InvokeC(Invoke(InvokeC(t_2584, "to", ref _ic[1069], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(11D)), ((V)((-5D)))), NewObj(5).Put("armL", ((V)(28D))).Put("armR", ((V)(28D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).V, GetC(X_2585, "clap", ref _ic[1068])), ((V)("o"))), "osc", ((V)(1300D)), ((V)(6D)), NewObj(2).Put("hLx", ((V)(14D))).Put("hRx", ((V)((-14D)))).V, NewObj(2).Put("hLx", ((V)(8D))).Put("hRx", ((V)((-8D)))).V, ((V)("io"))), "fx", ref _ic[1070], ((V)("spark")), ((V)("head")), ((V)(3D)));
return InvokeC(t_2584, "back", ref _ic[1071], ((V)(420D)));
return default;
}, 2, "clap", false)).Put("aww", Fn((V _self2586, int _argc2587, V t_2593, V X_2594, V _a2591, V _a2592, V[] _rest2588) => {
if (_self2586.IsNullish) _self2586 = GlobalV;
InvokeC(InvokeC(t_2593, "to", ref _ic[1073], ((V)(600D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(8D)), ((V)((-5D)))), NewObj(7).Put("armL", ((V)(18D))).Put("armR", ((V)(18D))).Put("close", ((V)(0.35))).Put("frown", ((V)(0.5))).Put("teary", ((V)(0.6))).Put("htilt", ((V)(7D))).Put("mw", ((V)(0.6))).V, GetC(X_2594, "aww", ref _ic[1072])), ((V)("io"))), "wait", ref _ic[1074], ((V)(700D)));
if (Truthy(GetC(X_2594, "awwFx", ref _ic[1075]))) {
InvokeSpread(t_2593, "fx", new ArrBuilder().Spread(GetC(X_2594, "awwFx", ref _ic[1076])).V);
}
InvokeC(InvokeC(t_2593, "wait", ref _ic[1077], ((V)(600D))), "to", ref _ic[1078], ((V)(400D)), NewObj(3).Put("teary", ((V)(0.2))).Put("frown", ((V)(0D))).Put("smile", ((V)(0.6))).V, ((V)("io")));
return InvokeC(t_2593, "back", ref _ic[1079], ((V)(600D)));
return default;
}, 2, "aww", false)).Put("cheer", Fn((V _self2595, int _argc2596, V t_2602, V X_2603, V _a2600, V _a2601, V[] _rest2597) => {
V B_2604 = default;
V L_2605 = default;
V Q_2606 = default;
if (_self2595.IsNullish) _self2595 = GlobalV;
B_2604 = GetC(t_2602, "B", ref _ic[1080]);
L_2605 = (GetC(B_2604, "lift", ref _ic[1081]) is var _t2607 && Truthy(_t2607) ? _t2607 : ((V)(0D)));
Q_2606 = (GetC(B_2604, "sq", ref _ic[1082]) is var _t2608 && Truthy(_t2608) ? _t2608 : ((V)(0D)));
InvokeC(t_2602, "to", ref _ic[1084], ((V)(260D)), Call(o_10, V.Undef, NewObj(10).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).Put("hLx", ((V)((-6D)))).Put("hRx", ((V)(6D))).Put("hLy", ((V)((-6D)))).Put("hRy", ((V)((-6D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.55))).Put("wide", ((V)(0.3))).V, GetC(X_2603, "cheer", ref _ic[1083])), ((V)("o")));
if (Truthy(GetC(X_2603, "cheerFx", ref _ic[1085]))) {
InvokeSpread(t_2602, "fx", new ArrBuilder().Spread(GetC(X_2603, "cheerFx", ref _ic[1086])).V);
}
{
double i_2609 = 0;
i_2609 = 0D;
while (true) {
if (!((i_2609 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_2602, "to", ref _ic[1087], ((V)(140D)), NewObj(2).Put("sq", Add(Q_2606, ((V)(0.08)))).Put("lift", L_2605).V, ((V)("i"))), "to", ref _ic[1088], ((V)(200D)), NewObj(2).Put("sq", ((V)((ToNum(Q_2606) - 0.05)))).Put("lift", Add(L_2605, ((V)(2.6)))).V, ((V)("o"))), "to", ref _ic[1089], ((V)(170D)), NewObj(2).Put("sq", Q_2606).Put("lift", L_2605).V, ((V)("i")));
i_2609++;
}
}
return InvokeC(t_2602, "back", ref _ic[1090], ((V)(450D)));
return default;
}, 2, "cheer", false)).V;
BUCKET_31 = ((V)(JsStrBuf.Begin().S("<path d=\"M-4.6 -2.4L4.6 -2.4L3.5 5.2L-3.5 5.2Z\" fill=\"#fffaf0\" stroke=\"#c9b9a0\" stroke-width=\"0.35\"/><path d=\"M-2.6 -2.4L-1.2 -2.4L-1 5.2L-2.1 5.2Z M1.2 -2.4L2.6 -2.4L2.1 5.2L1 5.2Z\" fill=\"#e8483c\"/><path d=\"M1.6 -2.4L4.6 -2.4L3.5 5.2L1.3 5.2Z\" fill=\"#3a1d10\" opacity=\"0.12\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-3D))), ((V)((-3D))), ((V)(1.6))), Arr(((V)((-0.8))), ((V)((-3.9))), ((V)(1.8))), Arr(((V)(1.6)), ((V)((-3.2))), ((V)(1.6))), Arr(((V)(3.4)), ((V)((-2.7))), ((V)(1.2))), Arr(((V)(0.6)), ((V)((-5.2))), ((V)(1.3))), Arr(((V)((-2.2))), ((V)((-4.7))), ((V)(1.2)))), "map", ref _ic[1091], Fn((V _arrowThis2624, int _argc2611, V _a2613, V _a2614, V _a2615, V _a2616, V[] _rest2612) => {
V x_2619 = default;
V y_2621 = default;
V r_2623 = default;
{ V _t2617 = ListOf(_a2613);
{ V _t2618 = GetIdx(_t2617, 0D);
x_2619 = _t2618; }
{ V _t2620 = GetIdx(_t2617, 1D);
y_2621 = _t2620; }
{ V _t2622 = GetIdx(_t2617, 2D);
r_2623 = _t2622; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_2619).S("\" cy=\"").V(y_2621).S("\" r=\"").V(r_2623).S("\" fill=\"#fff4cf\" stroke=\"#e2b85e\" stroke-width=\"0.3\"/>").End()));
}, 1, "", true)), "join", ref _ic[1092], ((V)("")))).S("<path d=\"M-4.9 -2.6L4.9 -2.6L4.7 -1.6L-4.7 -1.6Z\" fill=\"#e8483c\"/>").End()));
popProp_32 = Fn((V _arrowThis2634, int _argc2625, V win_2631, V loop_2632, V two_2633, V _a2630, V[] _rest2626) => {
return Fn((V _arrowThis2643, int _argc2635, V I_2641, V tt_2642, V _a2639, V _a2640, V[] _rest2636) => {
V W_2644 = default;
double tl_2645 = 0;
double k_2646 = 0;
V mid_2647 = default;
V x_2648 = default;
V y_2649 = default;
W_2644 = GetC(I_2641, "W", ref _ic[1093]);
if (((!(Truthy(W_2644)) || !(Truthy(GetC(W_2644, "pawL", ref _ic[1094])))) || !(Truthy(GetC(win_2631, "length", ref _ic[1095]))))) {
return ((V)(""));
}
tl_2645 = (ToNum(tt_2642) % ToNum(loop_2632));
k_2646 = 0D;
InvokeC(win_2631, "forEach", ref _ic[1096], Fn((V _arrowThis2661, int _argc2650, V _a2652, V _a2653, V _a2654, V _a2655, V[] _rest2651) => {
V a_2658 = default;
V b_2660 = default;
{ V _t2656 = ListOf(_a2652);
{ V _t2657 = GetIdx(_t2656, 0D);
a_2658 = _t2657; }
{ V _t2659 = GetIdx(_t2656, 1D);
b_2660 = _t2659; }
}
if ((Gt(((V)(tl_2645)), a_2658) && Lt(((V)(tl_2645)), b_2660))) {
k_2646 = Max(k_2646, Min(H1338(((tl_2645 - ToNum(a_2658)) / 260D)), H1338(((ToNum(b_2660) - tl_2645) / 260D))));
}
return default;
}, 1, "", true));
if ((k_2646 < 0.01)) {
return ((V)(""));
}
mid_2647 = (two_2633 is var _t2662 && Truthy(_t2662) ? _t2662 : GetC(I_2641, "foodMid", ref _ic[1097]));
x_2648 = (Truthy(mid_2647) ? ((V)((ToNum(Add(GetIdx(GetC(W_2644, "pawL", ref _ic[1098]), 0D), GetIdx(GetC(W_2644, "pawR", ref _ic[1099]), 0D))) / 2D))) : GetIdx(GetC(W_2644, "pawL", ref _ic[1100]), 0D));
y_2649 = Add((Truthy(mid_2647) ? ((V)((ToNum(Add(GetIdx(GetC(W_2644, "pawL", ref _ic[1101]), 1D), GetIdx(GetC(W_2644, "pawR", ref _ic[1102]), 1D))) / 2D))) : GetIdx(GetC(W_2644, "pawL", ref _ic[1103]), 1D)), ((V)((SEqS(two_2633, "lap") ? 5D : 0D))));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(InvokeC(x_2648, "toFixed", ref _ic[1104], ((V)(2D)))).S(" ").V(InvokeC(((V)((ToNum(y_2649) - 4D))), "toFixed", ref _ic[1105], ((V)(2D)))).S(") scale(").V(InvokeC(((V)((k_2646 * 2.3))), "toFixed", ref _ic[1106], ((V)(3D)))).S(")\">").V(BUCKET_31).S("</g>").End()));
return default;
}, 2, "", true);
}, 3, "", true);
PROF_35 = NewObj(0).V;
TAU_37 = (System.Math.PI * 2D);
r2_38 = Fn((V _arrowThis2669, int _argc2663, V v_693, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
return ((V)((Round((ToNum(v_693) * 100D)) / 100D)));
}, 1, "", true);
cl_39 = Fn((V _arrowThis2676, int _argc2670, V v_689, V a_687, V b_688, V _a2675, V[] _rest2671) => {
return (Lt(v_689, a_687) ? a_687 : (Gt(v_689, b_688) ? b_688 : v_689));
}, 3, "", true);
LIE0_40 = Call(o_10, V.Undef, NewObj(19).Put("sit", ((V)(1D))).Put("sq", ((V)(0.15))).Put("lift", ((V)((-2.6)))).Put("pitch", ((V)(0.34))).Put("close", ((V)(1D))).Put("mw", ((V)(0.7))).Put("smile", ((V)(0.2))).Put("htilt", ((V)(7D))).Put("tilt", ((V)((-3D)))).Put("armL", ((V)(6D))).Put("armR", ((V)(6D))).Put("footL", ((V)(0.6))).Put("footR", ((V)(0.6))).Put("lean", ((V)(0D))).Put("hap", ((V)(0D))).Put("open", ((V)(0D))).Put("qk", ((V)(1D))).Put("zz", ((V)(1D))).Put("drm", ((V)(0D))).V, Call(both_13, V.Undef, ((V)(5D)), ((V)((-2D)))));
CURL0_41 = Call(o_10, V.Undef, NewObj(20).Put("sit", ((V)(1D))).Put("sq", ((V)(0.24))).Put("lift", ((V)((-5.2)))).Put("pitch", ((V)((-0.26)))).Put("close", ((V)(1D))).Put("mw", ((V)(0.7))).Put("smile", ((V)(0.25))).Put("htilt", ((V)(12D))).Put("tilt", ((V)(6D))).Put("turn", ((V)(0.26))).Put("curl", ((V)(0.9))).Put("lean", ((V)(0.6))).Put("armL", ((V)((-4D)))).Put("armR", ((V)((-4D)))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).Put("hap", ((V)(0D))).Put("open", ((V)(0D))).Put("zz", ((V)(1D))).Put("drm", ((V)(0D))).V, Call(both_13, V.Undef, ((V)(7D)), ((V)(4D))));
shade_42 = Fn((V _arrowThis2685, int _argc2677, V h_2683, V k_2684, V _a2681, V _a2682, V[] _rest2678) => {
double n_2686 = 0;
if (!(Truthy(InvokeC(NewRegExp(RX0, "^#[0-9a-f]{6}$", "i"), "test", ref _ic[1107], (h_2683 is var _t2687 && Truthy(_t2687) ? _t2687 : ((V)(""))))))) {
return ((V)((LtN(k_2684, 1D) ? "#56709a" : "#a9c2e8")));
}
n_2686 = ParseInt(InvokeC(h_2683, "slice", ref _ic[1108], ((V)(1D))), ((V)(16D)));
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(((V)(((double)(ToInt32(n_2686) >> (int)(ToUint32(16D) & 31))))), ((V)(((double)(ToInt32(((double)(ToInt32(n_2686) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(n_2686) & ToInt32(255D)))))), "map", ref _ic[1111], Fn((V _arrowThis2695, int _argc2688, V c_2694, V _a2691, V _a2692, V _a2693, V[] _rest2689) => {
return InvokeC(InvokeC(((V)(Round(ToNum(Call(cl_39, V.Undef, (LtN(k_2684, 1D) ? ((V)((ToNum(c_2694) * ToNum(k_2684)))) : Add(c_2694, ((V)(((255D - ToNum(c_2694)) * (ToNum(k_2684) - 1D)))))), ((V)(0D)), ((V)(255D))))))), "toString", ref _ic[1109], ((V)(16D))), "padStart", ref _ic[1110], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _ic[1112], ((V)("")))).End()));
return default;
}, 2, "", true);
ci_43 = Fn((V _arrowThis2707, int _argc2696, V x_2702, V y_2703, V r_2704, V f_2705, V[] _rest2697) => {
V s_2706 = default;
s_2706 = (_argc2696 > 4 ? _rest2697[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_2702).S("\" cy=\"").V(y_2703).S("\" r=\"").V(r_2704).S("\" fill=\"").V(f_2705).S("\"").S((Truthy(s_2706) ? JsStrBuf.Begin().S(" stroke=\"").V(s_2706).S("\" stroke-width=\"0.4\"").End() : "")).S("/>").End()));
}, 5, "", true);
pa_44 = Fn((V _arrowThis2718, int _argc2708, V d_2714, V f_2715, V s_2716, V w_2717, V[] _rest2709) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_2714).S("\" fill=\"").V((f_2715 is var _t2719 && Truthy(_t2719) ? _t2719 : ((V)("none")))).S("\"").S((Truthy(s_2716) ? JsStrBuf.Begin().S(" stroke=\"").V(s_2716).S("\" stroke-width=\"").V((w_2717 is var _t2720 && Truthy(_t2720) ? _t2720 : ((V)(0.4)))).S("\" stroke-linecap=\"round\" stroke-linejoin=\"round\"").End() : "")).S("/>").End()));
}, 4, "", true);
ICON_45 = NewObj(31).Put("fish", Add(Add(Call(pa_44, V.Undef, ((V)("M-4 0Q-1-3.2 2.4 0Q-1 3.2-4 0Z")), ((V)("#f2924a")), ((V)("#c96a2a"))), Call(pa_44, V.Undef, ((V)("M2 0L4.6-2.2V2.2Z")), ((V)("#f2924a")), ((V)("#c96a2a")))), Call(ci_43, V.Undef, ((V)((-2.2))), ((V)((-0.5))), ((V)(0.5)), ((V)("#3a2a20"))))).Put("bone", Add(Add(Call(pa_44, V.Undef, ((V)("M-2.6-0.9H2.6V0.9H-2.6Z")), ((V)("#fff4dc"))), InvokeC(InvokeC(Arr(Arr(((V)((-3D))), ((V)((-0.9)))), Arr(((V)((-3D))), ((V)(0.9))), Arr(((V)(3D)), ((V)((-0.9)))), Arr(((V)(3D)), ((V)(0.9)))), "map", ref _ic[1113], Fn((V _arrowThis2732, int _argc2721, V _a2723, V _a2724, V _a2725, V _a2726, V[] _rest2722) => {
V x_2729 = default;
V y_2731 = default;
{ V _t2727 = ListOf(_a2723);
{ V _t2728 = GetIdx(_t2727, 0D);
x_2729 = _t2728; }
{ V _t2730 = GetIdx(_t2727, 1D);
y_2731 = _t2730; }
}
return Call(ci_43, V.Undef, x_2729, y_2731, ((V)(1.2)), ((V)("#fff4dc")), ((V)("#c9b48a")));
}, 1, "", true)), "join", ref _ic[1114], ((V)("")))), Call(pa_44, V.Undef, ((V)("M-2.6-0.9H2.6M-2.6 0.9H2.6")), V.Null, ((V)("#c9b48a"))))).Put("apple", Add(Add(Add(Call(ci_43, V.Undef, ((V)(0D)), ((V)(0.8)), ((V)(3.2)), ((V)("#e8483c")), ((V)("#b8302a"))), Call(pa_44, V.Undef, ((V)("M0-2.2Q0.4-3.6 1-4")), V.Null, ((V)("#6a4a2a")), ((V)(0.6)))), Call(pa_44, V.Undef, ((V)("M0.4-3Q2.4-4.2 3-2.6Q1.6-2 0.4-3Z")), ((V)("#7cc35a")))), Call(ci_43, V.Undef, ((V)((-1.2))), ((V)((-0.4))), ((V)(0.8)), ((V)("#fff"))))).Put("nut", Add(Add(Call(pa_44, V.Undef, ((V)("M-3-0.4Q0-3.4 3-0.4Z")), ((V)("#8a5a2c"))), Call(pa_44, V.Undef, ((V)("M-2.6-0.4Q-2.4 3.6 0 4Q2.4 3.6 2.6-0.4Z")), ((V)("#d39a5a")), ((V)("#a86b36")))), Call(pa_44, V.Undef, ((V)("M0-2.4V-3.6")), V.Null, ((V)("#6a4a2a")), ((V)(0.6))))).Put("flower", Add(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[1115], Fn((V _arrowThis2740, int _argc2733, V i_2739, V _a2736, V _a2737, V _a2738, V[] _rest2734) => {
return Call(ci_43, V.Undef, ((V)(H692((FdLibm.Cos(((ToNum(i_2739) * 1.2566) - 1.57)) * 2.3)))), ((V)(H692((FdLibm.Sin(((ToNum(i_2739) * 1.2566) - 1.57)) * 2.3)))), ((V)(1.6)), ((V)("#f7a8c4")), ((V)("#d9789a")));
}, 1, "", true)), "join", ref _ic[1116], ((V)(""))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1.3)), ((V)("#ffd84a")), ((V)("#d9a62a"))))).Put("carrot", Add(Call(pa_44, V.Undef, ((V)("M-1.9-1.6L1.9-1.6L0 4.4Z")), ((V)("#f28a1e")), ((V)("#c96a10"))), Call(pa_44, V.Undef, ((V)("M0-1.6L-1.4-4.2M0-1.6L0-4.6M0-1.6L1.4-4.2")), V.Null, ((V)("#5fae4a")), ((V)(0.9))))).Put("crown", Add(Call(pa_44, V.Undef, ((V)("M-4 2.4L-4-1.6L-2-0.2L0-2.8L2-0.2L4-1.6L4 2.4Z")), ((V)("#ffd24a")), ((V)("#c9962a"))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0.8)), ((V)(0.8)), ((V)("#e8483c"))))).Put("heart", Call(pa_44, V.Undef, ((V)("M0 3.4C-4.6 0.4-4-3.6-1.6-3.2C-0.6-3 0-2.2 0-1.6C0-2.2 0.6-3 1.6-3.2C4-3.6 4.6 0.4 0 3.4Z")), ((V)("#ff6f86")), ((V)("#d9485e")))).Put("sun", Add(Call(pa_44, V.Undef, InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D)), ((V)(5D)), ((V)(6D)), ((V)(7D))), "map", ref _ic[1117], Fn((V _arrowThis2748, int _argc2741, V i_2747, V _a2744, V _a2745, V _a2746, V[] _rest2742) => {
double a_2749 = 0;
a_2749 = (ToNum(i_2747) * 0.785);
return ((V)(JsStrBuf.Begin().S("M").N(H692((FdLibm.Cos(a_2749) * 3D))).S(" ").N(H692((FdLibm.Sin(a_2749) * 3D))).S("L").N(H692((FdLibm.Cos(a_2749) * 4.4))).S(" ").N(H692((FdLibm.Sin(a_2749) * 4.4))).End()));
return default;
}, 1, "", true)), "join", ref _ic[1118], ((V)(""))), V.Null, ((V)("#f2a81e")), ((V)(0.8))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2.3)), ((V)("#ffcc3a")), ((V)("#e2961e"))))).Put("star", Call(pa_44, V.Undef, ((V)("M0-4.2L1.2-1.4L4.2-1.2L1.9 0.8L2.6 3.8L0 2.2L-2.6 3.8L-1.9 0.8L-4.2-1.2L-1.2-1.4Z")), ((V)("#ffd24a")), ((V)("#d9a22a")))).Put("bubble", Add(Add(Call(ci_43, V.Undef, ((V)((-1D))), ((V)(0.6)), ((V)(2.6)), ((V)("rgba(160,220,255,0.35)")), ((V)("#5ab4f0"))), Call(ci_43, V.Undef, ((V)(2.4)), ((V)((-2D))), ((V)(1.3)), ((V)("rgba(160,220,255,0.35)")), ((V)("#5ab4f0")))), Call(ci_43, V.Undef, ((V)((-1.9))), ((V)((-0.4))), ((V)(0.6)), ((V)("#fff"))))).Put("moon", Call(pa_44, V.Undef, ((V)("M1.2-3.6A3.8 3.8 0 1 0 1.2 3.6A3 3 0 1 1 1.2-3.6Z")), ((V)("#ffe08a")), ((V)("#d9b24a")))).Put("bolt", Call(pa_44, V.Undef, ((V)("M0.8-4.2L-2.4 0.6H-0.2L-1 4.2L2.4-0.8H0.2Z")), ((V)("#ffd42a")), ((V)("#c9962a")))).Put("rainbow", Add(Add(Call(pa_44, V.Undef, ((V)("M-4 2.4A4 4 0 0 1 4 2.4")), V.Null, ((V)("#ff6a5a")), ((V)(1.1))), Call(pa_44, V.Undef, ((V)("M-2.9 2.4A2.9 2.9 0 0 1 2.9 2.4")), V.Null, ((V)("#ffd24a")), ((V)(1.1)))), Call(pa_44, V.Undef, ((V)("M-1.8 2.4A1.8 1.8 0 0 1 1.8 2.4")), V.Null, ((V)("#5ab4f0")), ((V)(1.1))))).Put("cloud", Add(Add(Add(Call(ci_43, V.Undef, ((V)((-1.8))), ((V)(0.8)), ((V)(1.9)), ((V)("#fff")), ((V)("#a9b9d0"))), Call(ci_43, V.Undef, ((V)(1.8)), ((V)(0.8)), ((V)(1.9)), ((V)("#fff")), ((V)("#a9b9d0")))), Call(ci_43, V.Undef, ((V)(0D)), ((V)((-0.4))), ((V)(2.4)), ((V)("#fff")), ((V)("#a9b9d0")))), Call(pa_44, V.Undef, ((V)("M-3.2 1.4Q0 3.2 3.2 1.4")), ((V)("#fff"))))).Put("cup", Add(Add(Call(pa_44, V.Undef, ((V)("M-2.8-1.2H2L1.6 3.2H-2.4Z")), ((V)("#c98a52")), ((V)("#8a5a2c"))), Call(pa_44, V.Undef, ((V)("M2-0.4Q3.6-0.4 3.4 1Q3.2 2 1.8 2")), V.Null, ((V)("#8a5a2c")), ((V)(0.7)))), Call(pa_44, V.Undef, ((V)("M-1.2-2.2Q-1.8-3.2-1.1-4M0.6-2.2Q0-3.2 0.7-4")), V.Null, ((V)("#b9a6c9")), ((V)(0.5))))).Put("ketchup", Add(Add(Call(pa_44, V.Undef, ((V)("M-1.8-1.2H1.8V3.8Q0 4.4-1.8 3.8Z")), ((V)("#e8483c")), ((V)("#b8302a"))), Call(pa_44, V.Undef, ((V)("M-0.8-3.8H0.8V-1.2H-0.8Z")), ((V)("#fffaf0")), ((V)("#c9b9a0")))), Call(pa_44, V.Undef, ((V)("M-1.8 0.6H1.8V1.8H-1.8Z")), ((V)("#ffd24a"))))).Put("cheese", Add(Add(Call(pa_44, V.Undef, ((V)("M-4 2.6L3.8 2.6L3.8-1.4L-4 0.4Z")), ((V)("#ffd24a")), ((V)("#d9a22a"))), Call(ci_43, V.Undef, ((V)((-1D))), ((V)(1.4)), ((V)(0.6)), ((V)("#e8b22a")))), Call(ci_43, V.Undef, ((V)(1.8)), ((V)(0.2)), ((V)(0.8)), ((V)("#e8b22a"))))).Put("cherry", Add(Add(Add(Call(pa_44, V.Undef, ((V)("M-1.6 0.6Q-0.6-2.8 1-4M1.8 1Q1.6-2 1-4")), V.Null, ((V)("#5fae4a")), ((V)(0.6))), Call(ci_43, V.Undef, ((V)((-1.8))), ((V)(1.6)), ((V)(1.8)), ((V)("#e8283c")), ((V)("#a81a2a")))), Call(ci_43, V.Undef, ((V)(2D)), ((V)(1.8)), ((V)(1.8)), ((V)("#e8283c")), ((V)("#a81a2a")))), Call(ci_43, V.Undef, ((V)((-2.4))), ((V)(1D)), ((V)(0.5)), ((V)("#fff"))))).Put("pearl", Add(Add(Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)("#fff8f0")), ((V)("#c9b8d8"))), Call(ci_43, V.Undef, ((V)((-1D))), ((V)((-1D))), ((V)(0.9)), ((V)("#ffffff")))), Call(pa_44, V.Undef, ((V)("M1.2 1.6Q2.2 0.6 2 -0.6")), V.Null, ((V)("#e6d6ee")), ((V)(0.5))))).Put("cake", Add(Add(Call(pa_44, V.Undef, ((V)("M-3.8 3V-0.4L3.6-2.2V3Z")), ((V)("#f6dca8")), ((V)("#c9a46a"))), Call(pa_44, V.Undef, ((V)("M-3.8-0.4L3.6-2.2V-0.8L-3.8 1Z")), ((V)("#ff9fb6")))), Call(ci_43, V.Undef, ((V)(1.6)), ((V)((-2.8))), ((V)(0.9)), ((V)("#e8283c"))))).Put("shell", Add(Call(pa_44, V.Undef, ((V)("M0 3.2L-3.8-1Q0-4.8 3.8-1Z")), ((V)("#ffc9a8")), ((V)("#d98a6a"))), Call(pa_44, V.Undef, ((V)("M0 3.2L-1.6-3.4M0 3.2L0-3.6M0 3.2L1.6-3.4")), V.Null, ((V)("#d98a6a")), ((V)(0.35))))).Put("leaf", Add(Call(pa_44, V.Undef, ((V)("M-3.6 3Q-3.6-3.6 3.6-3.6Q3.6 3-3.6 3Z")), ((V)("#7cc35a")), ((V)("#4f8f3a"))), Call(pa_44, V.Undef, ((V)("M-3.6 3L2.4-2.4")), V.Null, ((V)("#4f8f3a"))))).Put("honey", Add(Add(Call(pa_44, V.Undef, ((V)("M-2.8-1.4H2.8V2.6Q2.8 3.8 1.6 3.8H-1.6Q-2.8 3.8-2.8 2.6Z")), ((V)("#f2b43a")), ((V)("#c9861a"))), Call(pa_44, V.Undef, ((V)("M-3-2.8H3V-1.4H-3Z")), ((V)("#a86b36")))), Call(pa_44, V.Undef, ((V)("M-1.6 0.6H1.6")), V.Null, ((V)("#fff2c0")), ((V)(0.6))))).Put("bamboo", Add(Add(Call(pa_44, V.Undef, ((V)("M-0.9-4.2H0.9V4.2H-0.9Z")), ((V)("#8fc86a")), ((V)("#5f9a4a"))), Call(pa_44, V.Undef, ((V)("M-0.9-1.2H0.9M-0.9 1.8H0.9")), V.Null, ((V)("#5f9a4a")), ((V)(0.5)))), Call(pa_44, V.Undef, ((V)("M0.9-1.2Q3.4-2.6 3.8-0.8Q2.2-0.2 0.9-1.2Z")), ((V)("#7cc35a"))))).Put("acorn", Add(Add(Call(pa_44, V.Undef, ((V)("M-3-0.6Q0-3.6 3-0.6Z")), ((V)("#8a5a2c")), ((V)("#6a4220"))), Call(pa_44, V.Undef, ((V)("M-2.6-0.6Q-2.6 3.4 0 4Q2.6 3.4 2.6-0.6Z")), ((V)("#d39a5a")), ((V)("#a86b36")))), Call(pa_44, V.Undef, ((V)("M0-2.4L0.6-3.8")), V.Null, ((V)("#6a4220")), ((V)(0.6))))).Put("drop", Add(Call(pa_44, V.Undef, ((V)("M0-4Q3 0.2 2.4 1.6A2.6 2.6 0 0 1-2.4 1.6Q-3 0.2 0-4Z")), ((V)("#5ab4f0")), ((V)("#2e86c8"))), Call(ci_43, V.Undef, ((V)((-0.9))), ((V)(0.8)), ((V)(0.6)), ((V)("#fff"))))).Put("snow", Call(pa_44, V.Undef, ((V)("M0-4V4M-3.5-2L3.5 2M-3.5 2L3.5-2M-0.9-3.2L0-2.3L0.9-3.2M-0.9 3.2L0 2.3L0.9 3.2")), V.Null, ((V)("#6aaee6")), ((V)(0.7)))).Put("candy", Add(Add(Call(pa_44, V.Undef, ((V)("M-2.2 0L-4.2-1.8V1.8Z M2.2 0L4.2-1.8V1.8Z")), ((V)("#ffb84a")), ((V)("#d9861a"))), Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2.2)), ((V)("#ff8a4a")), ((V)("#d95a2a")))), Call(pa_44, V.Undef, ((V)("M-1.4-1Q0 0.4 1.4-1")), V.Null, ((V)("#fff2d8")), ((V)(0.5))))).Put("fire", Add(Call(pa_44, V.Undef, ((V)("M0 4Q-3.4 3.4-3 0Q-2.6-2 -1-2.6Q-1.4-1 0-0.6Q0.2-3 1.8-4.2Q1.6-2 2.8-0.8Q3.6 3.2 0 4Z")), ((V)("#ff8a2a")), ((V)("#d95a10"))), Call(pa_44, V.Undef, ((V)("M0 3.4Q-1.6 3-1.3 1.2Q-1 0.4 0 0.2Q0.4 1 1.2 1.2Q1.6 3 0 3.4Z")), ((V)("#ffd24a"))))).Put("berry", Add(Add(Call(pa_44, V.Undef, ((V)("M-3-1Q0-2 3-1Q2.4 3 0 4.2Q-2.4 3-3-1Z")), ((V)("#e8483c")), ((V)("#b8302a"))), Call(pa_44, V.Undef, ((V)("M-2.4-1.2L-1-2.6L0-1.6L1-2.6L2.4-1.2Q0-0.4-2.4-1.2Z")), ((V)("#5fae4a")))), InvokeC(InvokeC(Arr(Arr(((V)((-1.2))), ((V)(0.6))), Arr(((V)(1D)), ((V)(0.4))), Arr(((V)(0D)), ((V)(2D))), Arr(((V)((-1.4))), ((V)(2.2))), Arr(((V)(1.3)), ((V)(2D)))), "map", ref _ic[1119], Fn((V _arrowThis2761, int _argc2750, V _a2752, V _a2753, V _a2754, V _a2755, V[] _rest2751) => {
V x_2758 = default;
V y_2760 = default;
{ V _t2756 = ListOf(_a2752);
{ V _t2757 = GetIdx(_t2756, 0D);
x_2758 = _t2757; }
{ V _t2759 = GetIdx(_t2756, 1D);
y_2760 = _t2759; }
}
return Call(ci_43, V.Undef, x_2758, y_2760, ((V)(0.3)), ((V)("#ffe9a0")));
}, 1, "", true)), "join", ref _ic[1120], ((V)(""))))).V;
ZB_48 = NewObj(10).Put("breathe", Fn((V _self2762, int _argc2763, V t_2769, V _a2766, V _a2767, V _a2768, V[] _rest2764) => {
V B_2770 = default;
if (_self2762.IsNullish) _self2762 = GlobalV;
B_2770 = GetC(t_2769, "B", ref _ic[1121]);
Invoke(t_2769, "osc", ((V)(5600D)), ((V)(2D)), NewObj(2).Put("sq", Add(GetC(B_2770, "sq", ref _ic[1122]), ((V)(0.05)))).Put("lift", Add(GetC(B_2770, "lift", ref _ic[1123]), ((V)(0.5)))).V, NewObj(2).Put("sq", ((V)((ToNum(GetC(B_2770, "sq", ref _ic[1124])) - 0.015)))).Put("lift", GetC(B_2770, "lift", ref _ic[1125])).V, ((V)("s")));
return InvokeC(t_2769, "back", ref _ic[1126], ((V)(300D)), Arr(((V)("sq")), ((V)("lift"))));
return default;
}, 1, "breathe", false)).Put("snore", Fn((V _self2771, int _argc2772, V t_2778, V a_2779, V X_2780, V _a2777, V[] _rest2773) => {
V B_2781 = default;
if (_self2771.IsNullish) _self2771 = GlobalV;
B_2781 = GetC(t_2778, "B", ref _ic[1127]);
InvokeC(t_2778, "to", ref _ic[1128], ((V)(300D)), NewObj(1).Put("zz", ((V)(1.8))).V);
{
double i_2782 = 0;
i_2782 = 0D;
while (true) {
if (!((i_2782 < 3D))) break;
InvokeC(InvokeC(t_2778, "to", ref _ic[1134], ((V)(1000D)), NewObj(4).Put("sq", ((V)((ToNum(GetC(B_2781, "sq", ref _ic[1132])) - 0.03)))).Put("lift", Add(GetC(B_2781, "lift", ref _ic[1133]), ((V)(0.6)))).Put("open", ((V)(0.08))).Put("puff", ((V)(0D))).V, ((V)("s"))), "to", ref _ic[1135], ((V)(700D)), Call(o_10, V.Undef, NewObj(5).Put("sq", Add(GetC(B_2781, "sq", ref _ic[1129]), ((V)(0.08)))).Put("lift", GetC(B_2781, "lift", ref _ic[1130])).Put("open", ((V)(0.45))).Put("mw", ((V)(0.55))).Put("puff", ((V)(0.5))).V, GetC(X_2780, "snore", ref _ic[1131])), ((V)("o")));
i_2782++;
}
}
InvokeC(t_2778, "to", ref _ic[1136], ((V)(400D)), NewObj(1).Put("zz", ((V)(1D))).V);
return InvokeC(t_2778, "back", ref _ic[1137], ((V)(500D)));
return default;
}, 3, "snore", false)).Put("dream", Fn((V _self2784, int _argc2785, V t_2791, V a_2792, V X_2793, V _a2790, V[] _rest2786) => {
if (_self2784.IsNullish) _self2784 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_2791, "to", ref _ic[1141], ((V)(700D)), Call(o_10, V.Undef, NewObj(4).Put("drm", ((V)(1D))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.3))).Put("htilt", Add((GetC(GetC(t_2791, "B", ref _ic[1138]), "htilt", ref _ic[1139]) is var _t2794 && Truthy(_t2794) ? _t2794 : ((V)(0D))), ((V)(3D)))).V, GetC(X_2793, "dream", ref _ic[1140])), ((V)("s"))), "osc", ((V)(1800D)), ((V)(3D)), NewObj(1).Put("open", ((V)(0.14))).V, NewObj(1).Put("open", ((V)(0D))).V, ((V)("s"))), "wait", ref _ic[1142], ((V)(1600D))), "to", ref _ic[1143], ((V)(600D)), NewObj(1).Put("drm", ((V)(0D))).V, ((V)("io")));
return InvokeC(t_2791, "back", ref _ic[1144], ((V)(600D)));
return default;
}, 3, "dream", false)).Put("roll", Fn((V _self2795, int _argc2796, V t_2802, V s_2803, V _a2800, V _a2801, V[] _rest2797) => {
V B_2804 = default;
if (_self2795.IsNullish) _self2795 = GlobalV;
B_2804 = GetC(t_2802, "B", ref _ic[1145]);
s_2803 = (s_2803 is var _t2805 && Truthy(_t2805) ? _t2805 : ((V)(1D)));
InvokeC(InvokeC(Invoke(InvokeC(t_2802, "to", ref _ic[1152], ((V)(1000D)), NewObj(6).Put("turn", Add((GetC(B_2804, "turn", ref _ic[1148]) is var _t2806 && Truthy(_t2806) ? _t2806 : ((V)(0D))), ((V)((ToNum(s_2803) * 0.5))))).Put("tilt", Add((GetC(B_2804, "tilt", ref _ic[1149]) is var _t2807 && Truthy(_t2807) ? _t2807 : ((V)(0D))), ((V)((ToNum(s_2803) * 12D))))).Put("x", ((V)((ToNum(s_2803) * 2.2)))).Put("htilt", ((V)((ToNum(s_2803) * 12D)))).Put("sq", Add(GetC(B_2804, "sq", ref _ic[1150]), ((V)(0.03)))).PutK(((V)((LtN(s_2803, 0D) ? "armL" : "armR"))), Add((GetC(B_2804, "armL", ref _ic[1151]) is var _t2808 && Truthy(_t2808) ? _t2808 : ((V)(0D))), ((V)(12D)))).V, ((V)("s"))), "osc", ((V)(4400D)), ((V)(2D)), NewObj(1).Put("sq", Add(GetC(B_2804, "sq", ref _ic[1146]), ((V)(0.07)))).V, NewObj(1).Put("sq", Add(GetC(B_2804, "sq", ref _ic[1147]), ((V)(0.02)))).V, ((V)("s"))), "to", ref _ic[1153], ((V)(260D)), NewObj(1).Put("sqz", ((V)(0.4))).V, ((V)("o"))), "to", ref _ic[1154], ((V)(300D)), NewObj(1).Put("sqz", ((V)(0D))).V);
return InvokeC(t_2802, "back", ref _ic[1155], ((V)(1000D)));
return default;
}, 2, "roll", false)).Put("twitch", Fn((V _self2809, int _argc2810, V t_2816, V _a2813, V _a2814, V _a2815, V[] _rest2811) => {
V B_2817 = default;
if (_self2809.IsNullish) _self2809 = GlobalV;
B_2817 = GetC(t_2816, "B", ref _ic[1156]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2816, "to", ref _ic[1159], ((V)(90D)), NewObj(1).Put("earR", ((V)((-10D)))).V, ((V)("o"))), "to", ref _ic[1160], ((V)(160D)), NewObj(1).Put("earR", ((V)(4D))).V), "to", ref _ic[1161], ((V)(140D)), NewObj(1).Put("earR", ((V)(0D))).V), "wait", ref _ic[1162], ((V)(400D))), "to", ref _ic[1163], ((V)(110D)), NewObj(1).Put("footL", Add((GetC(B_2817, "footL", ref _ic[1158]) is var _t2819 && Truthy(_t2819) ? _t2819 : ((V)(0D))), ((V)(2.4)))).V, ((V)("o"))), "to", ref _ic[1164], ((V)(300D)), NewObj(1).Put("footL", (GetC(B_2817, "footL", ref _ic[1157]) is var _t2818 && Truthy(_t2818) ? _t2818 : ((V)(0D)))).V), "wait", ref _ic[1165], ((V)(300D))), "to", ref _ic[1166], ((V)(200D)), NewObj(1).Put("sqz", ((V)(0.35))).V, ((V)("o"))), "to", ref _ic[1167], ((V)(300D)), NewObj(1).Put("sqz", ((V)(0D))).V);
return InvokeC(t_2816, "back", ref _ic[1168], ((V)(300D)));
return default;
}, 1, "twitch", false)).Put("nuzzle", Fn((V _self2820, int _argc2821, V t_2827, V _a2824, V _a2825, V _a2826, V[] _rest2822) => {
V B_2828 = default;
if (_self2820.IsNullish) _self2820 = GlobalV;
B_2828 = GetC(t_2827, "B", ref _ic[1169]);
Invoke(InvokeC(t_2827, "to", ref _ic[1173], ((V)(600D)), NewObj(4).Put("htilt", Add((GetC(B_2828, "htilt", ref _ic[1170]) is var _t2829 && Truthy(_t2829) ? _t2829 : ((V)(0D))), ((V)(6D)))).Put("pitch", Add((GetC(B_2828, "pitch", ref _ic[1171]) is var _t2830 && Truthy(_t2830) ? _t2830 : ((V)(0D))), ((V)(0.08)))).Put("sq", Add(GetC(B_2828, "sq", ref _ic[1172]), ((V)(0.04)))).Put("smile", ((V)(0.7))).V, ((V)("s"))), "osc", ((V)(1500D)), ((V)(3D)), NewObj(1).Put("x", ((V)(0.8))).V, NewObj(1).Put("x", ((V)((-0.8)))).V, ((V)("s")));
return InvokeC(t_2827, "back", ref _ic[1174], ((V)(700D)));
return default;
}, 1, "nuzzle", false)).Put("curl", Fn((V _self2831, int _argc2832, V t_2838, V _a2835, V _a2836, V _a2837, V[] _rest2833) => {
V B_2839 = default;
if (_self2831.IsNullish) _self2831 = GlobalV;
B_2839 = GetC(t_2838, "B", ref _ic[1175]);
InvokeC(InvokeC(t_2838, "to", ref _ic[1181], ((V)(1000D)), NewObj(6).Put("curl", ((V)(1D))).Put("sq", Add(GetC(B_2839, "sq", ref _ic[1176]), ((V)(0.05)))).Put("pitch", ((V)((ToNum((GetC(B_2839, "pitch", ref _ic[1177]) is var _t2840 && Truthy(_t2840) ? _t2840 : ((V)(0D)))) - 0.08)))).Put("htilt", Add((GetC(B_2839, "htilt", ref _ic[1178]) is var _t2841 && Truthy(_t2841) ? _t2841 : ((V)(0D))), ((V)(3D)))).Put("footL", Add((GetC(B_2839, "footL", ref _ic[1179]) is var _t2842 && Truthy(_t2842) ? _t2842 : ((V)(0D))), ((V)(0.6)))).Put("footR", Add((GetC(B_2839, "footR", ref _ic[1180]) is var _t2843 && Truthy(_t2843) ? _t2843 : ((V)(0D))), ((V)(0.6)))).V, ((V)("s"))), "wait", ref _ic[1182], ((V)(2000D)));
return InvokeC(t_2838, "back", ref _ic[1183], ((V)(900D)));
return default;
}, 1, "curl", false)).Put("peek", Fn((V _self2844, int _argc2845, V t_2851, V _a2848, V _a2849, V _a2850, V[] _rest2846) => {
if (_self2844.IsNullish) _self2844 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2851, "to", ref _ic[1184], ((V)(300D)), NewObj(5).Put("close", ((V)(0D))).Put("winkL", ((V)(1D))).Put("lx", ((V)(0.5))).Put("ly", ((V)(0.3))).Put("zz", ((V)(0D))).V, ((V)("o"))), "wait", ref _ic[1185], ((V)(1300D))), "to", ref _ic[1186], ((V)(500D)), NewObj(4).Put("close", ((V)(1D))).Put("winkL", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[1187], ((V)(500D)), NewObj(1).Put("zz", ((V)(1D))).V);
return InvokeC(t_2851, "back", ref _ic[1188], ((V)(300D)));
return default;
}, 1, "peek", false)).Put("knead", Fn((V _self2852, int _argc2853, V t_2859, V _a2856, V _a2857, V _a2858, V[] _rest2854) => {
V B_2860 = default;
if (_self2852.IsNullish) _self2852 = GlobalV;
B_2860 = GetC(t_2859, "B", ref _ic[1189]);
Invoke(InvokeC(t_2859, "to", ref _ic[1196], ((V)(300D)), NewObj(1).Put("smile", ((V)(0.7))).V), "osc", ((V)(2400D)), ((V)(6D)), NewObj(3).Put("hLy", Add(GetC(B_2860, "hLy", ref _ic[1190]), ((V)(3D)))).Put("hRy", GetC(B_2860, "hRy", ref _ic[1191])).Put("sq", Add(GetC(B_2860, "sq", ref _ic[1192]), ((V)(0.01)))).V, NewObj(3).Put("hLy", GetC(B_2860, "hLy", ref _ic[1193])).Put("hRy", Add(GetC(B_2860, "hRy", ref _ic[1194]), ((V)(3D)))).Put("sq", GetC(B_2860, "sq", ref _ic[1195])).V, ((V)("s")));
return InvokeC(t_2859, "back", ref _ic[1197], ((V)(400D)));
return default;
}, 1, "knead", false)).Put("shift", Fn((V _self2861, int _argc2862, V t_2868, V _a2865, V _a2866, V _a2867, V[] _rest2863) => {
V B_2869 = default;
if (_self2861.IsNullish) _self2861 = GlobalV;
B_2869 = GetC(t_2868, "B", ref _ic[1198]);
Invoke(InvokeC(t_2868, "to", ref _ic[1206], ((V)(1100D)), NewObj(5).Put("turn", ((V)((-ToNum((GetC(B_2869, "turn", ref _ic[1201]) is var _t2870 && Truthy(_t2870) ? _t2870 : ((V)(0D)))))))).Put("tilt", ((V)((-ToNum((GetC(B_2869, "tilt", ref _ic[1202]) is var _t2871 && Truthy(_t2871) ? _t2871 : ((V)(0D)))))))).Put("htilt", ((V)((-ToNum((GetC(B_2869, "htilt", ref _ic[1203]) is var _t2872 && Truthy(_t2872) ? _t2872 : ((V)(0D)))))))).Put("lean", ((V)((-ToNum((GetC(B_2869, "lean", ref _ic[1204]) is var _t2873 && Truthy(_t2873) ? _t2873 : ((V)(0D)))))))).Put("sq", Add(GetC(B_2869, "sq", ref _ic[1205]), ((V)(0.05)))).V, ((V)("s"))), "osc", ((V)(4000D)), ((V)(2D)), NewObj(1).Put("sq", Add(GetC(B_2869, "sq", ref _ic[1199]), ((V)(0.07)))).V, NewObj(1).Put("sq", Add(GetC(B_2869, "sq", ref _ic[1200]), ((V)(0.03)))).V, ((V)("s")));
return InvokeC(t_2868, "back", ref _ic[1207], ((V)(1100D)));
return default;
}, 1, "shift", false)).V;
SORD_49 = NewObj(3).Put("bed", Arr(((V)("breathe")), ((V)("dream")), ((V)("snore")), Arr(((V)("roll")), ((V)(1D))), ((V)("twitch")), ((V)("sig")), ((V)("breathe")), Arr(((V)("roll")), ((V)((-1D)))), ((V)("snore")), ((V)("nuzzle")))).Put("lie", Arr(((V)("breathe")), ((V)("dream")), Arr(((V)("roll")), ((V)((-1D)))), ((V)("snore")), ((V)("sig")), ((V)("twitch")), Arr(((V)("roll")), ((V)(1D))), ((V)("nuzzle")))).Put("bean", Arr(((V)("breathe")), ((V)("dream")), ((V)("curl")), ((V)("peek")), ((V)("sig")), ((V)("snore")), ((V)("knead")), ((V)("shift")))).V;
BED_54 = NewObj(0).V;
BATH0_56 = Call(o_10, V.Undef, NewObj(18).Put("sit", ((V)(1D))).Put("sq", ((V)(0.08))).Put("lift", ((V)(0D))).Put("sk", ((V)(9D))).Put("wd", ((V)(0.74))).Put("fm", ((V)(1D))).Put("dk", ((V)(1D))).Put("dkx", ((V)(0D))).Put("smile", ((V)(0.85))).Put("hap", ((V)(0.35))).Put("close", ((V)(0.2))).Put("pitch", ((V)(0.05))).Put("armL", ((V)(26D))).Put("armR", ((V)(26D))).Put("wet", ((V)(0D))).Put("fh", ((V)(0D))).Put("spg", ((V)(0D))).Put("dv", ((V)(0D))).V, Call(both_13, V.Undef, ((V)(3D)), ((V)((-3D)))));
SHOW0_57 = NewObj(19).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("sk", ((V)(0D))).Put("tilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("shw", ((V)(1D))).Put("stm", ((V)(0.7))).Put("wet", ((V)(1D))).Put("close", ((V)(0.5))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.4))).Put("pitch", ((V)((-0.1)))).Put("fh", ((V)(0D))).Put("spg", ((V)(0D))).V;
SWIM0_58 = Call(o_10, V.Undef, NewObj(14).Put("sit", ((V)(0D))).Put("sq", ((V)(0.03))).Put("lift", ((V)(0D))).Put("sk", ((V)(7D))).Put("wd", ((V)(0.8))).Put("pitch", ((V)((-0.1)))).Put("smile", ((V)(0.7))).Put("hap", ((V)(0.3))).Put("armL", ((V)(38D))).Put("armR", ((V)(38D))).Put("wet", ((V)(0D))).Put("dv", ((V)(0D))).Put("fm", ((V)(0D))).Put("dk", ((V)(0D))).V, Call(both_13, V.Undef, ((V)(1D)), ((V)((-4D)))));
SWS_59 = NewObj(4).Put("paddle", NewObj(0).V).Put("glide", NewObj(5).Put("sk", ((V)(9D))).Put("wd", ((V)(0.86))).Put("armL", ((V)(24D))).Put("armR", ((V)(24D))).Put("pitch", ((V)((-0.04)))).V).Put("float", NewObj(4).Put("sk", ((V)(2D))).Put("wd", ((V)(0.55))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).V).Put("bob", NewObj(5).Put("sk", ((V)(5D))).Put("wd", ((V)(0.7))).Put("armL", ((V)(20D))).Put("armR", ((V)(20D))).Put("sq", ((V)(0.05))).V).V;
TB_62 = NewObj(7).Put("soak", Fn((V _self2874, int _argc2875, V t_2881, V _a2878, V _a2879, V _a2880, V[] _rest2876) => {
V B_2882 = default;
if (_self2874.IsNullish) _self2874 = GlobalV;
B_2882 = GetC(t_2881, "B", ref _ic[1208]);
InvokeC(InvokeC(InvokeC(InvokeC(t_2881, "to", ref _ic[1211], ((V)(900D)), NewObj(5).Put("sk", Add(GetC(B_2882, "sk", ref _ic[1209]), ((V)(2.5)))).Put("close", ((V)(0.85))).Put("smile", ((V)(1D))).Put("open", ((V)(0.15))).Put("sq", Add(GetC(B_2882, "sq", ref _ic[1210]), ((V)(0.04)))).V, ((V)("s"))), "wait", ref _ic[1212], ((V)(1300D))), "to", ref _ic[1213], ((V)(700D)), NewObj(1).Put("open", ((V)(0D))).V), "wait", ref _ic[1214], ((V)(400D)));
return InvokeC(t_2881, "back", ref _ic[1215], ((V)(700D)));
return default;
}, 1, "soak", false)).Put("scrub", Fn((V _self2883, int _argc2884, V t_2890, V _a2887, V _a2888, V _a2889, V[] _rest2885) => {
V B_2891 = default;
if (_self2883.IsNullish) _self2883 = GlobalV;
B_2891 = GetC(t_2890, "B", ref _ic[1216]);
InvokeC(Invoke(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_2890, "to", ref _ic[1217], ((V)(300D)), NewObj(1).Put("spg", ((V)(1D))).V, ((V)("o"))), "to", ref _ic[1218], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-17D)))), NewObj(3).Put("armR", ((V)(118D))).Put("htilt", ((V)(5D))).Put("close", ((V)(0.6))).V), ((V)("io"))), "osc", ((V)(1500D)), ((V)(6D)), NewObj(3).Put("hRx", ((V)(2D))).Put("htilt", ((V)(7D))).Put("fh", ((V)(0.5))).V, NewObj(3).Put("hRx", ((V)((-4D)))).Put("htilt", ((V)(3D))).Put("fh", ((V)(0.8))).V, ((V)("s"))), "fx", ref _ic[1219], ((V)("foam")), ((V)("head")), ((V)(2D))), "to", ref _ic[1220], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-9D)))), NewObj(2).Put("armR", ((V)(40D))).Put("fh", ((V)(1D))).V), ((V)("io"))), "osc", ((V)(1000D)), ((V)(4D)), NewObj(2).Put("hRy", ((V)((-7D)))).Put("sqz", ((V)(0.5))).V, NewObj(2).Put("hRy", ((V)((-10D)))).Put("sqz", ((V)(0.2))).V, ((V)("s"))), "to", ref _ic[1221], ((V)(260D)), NewObj(2).Put("spg", ((V)(0D))).Put("sqz", ((V)(0D))).V);
return InvokeC(t_2890, "back", ref _ic[1222], ((V)(500D)), Arr(((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("htilt")), ((V)("close")), ((V)("sqz"))));
return default;
}, 1, "scrub", false)).Put("bubbles", Fn((V _self2892, int _argc2893, V t_2899, V _a2896, V _a2897, V _a2898, V[] _rest2894) => {
if (_self2892.IsNullish) _self2892 = GlobalV;
{
double i_2900 = 0;
i_2900 = 0D;
while (true) {
if (!((i_2900 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_2899, "to", ref _ic[1223], ((V)(320D)), NewObj(3).Put("puff", ((V)(0.75))).Put("open", ((V)(0D))).Put("close", ((V)(0.2))).V, ((V)("io"))), "to", ref _ic[1224], ((V)(260D)), NewObj(3).Put("puff", ((V)(0D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.45))).V, ((V)("o"))), "fx", ref _ic[1225], ((V)((NumTruthy(i_2900) ? "bigbubble" : "bubble"))), ((V)("mouth")), ((V)(2D))), "to", ref _ic[1226], ((V)(700D)), NewObj(5).Put("ly", ((V)((-0.9)))).Put("lx", ((V)(0.5))).Put("wide", ((V)(0.5))).Put("open", ((V)(0.1))).Put("mw", ((V)(1D))).V, ((V)("s")));
i_2900++;
}
}
InvokeC(InvokeC(t_2899, "to", ref _ic[1227], ((V)(300D)), NewObj(4).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.6))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, ((V)("o"))), "wait", ref _ic[1228], ((V)(400D)));
return InvokeC(t_2899, "back", ref _ic[1229], ((V)(500D)));
return default;
}, 1, "bubbles", false)).Put("duck", Fn((V _self2902, int _argc2903, V t_2909, V _a2906, V _a2907, V _a2908, V[] _rest2904) => {
if (_self2902.IsNullish) _self2902 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2909, "to", ref _ic[1230], ((V)(500D)), NewObj(4).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.5))).Put("turn", ((V)(0.22))).Put("htilt", ((V)(4D))).V, ((V)("io"))), "to", ref _ic[1231], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(13D)), ((V)(0D))), NewObj(1).Put("armR", ((V)(30D))).V), ((V)("io"))), "to", ref _ic[1232], ((V)(160D)), NewObj(1).Put("dkx", ((V)((-0.25)))).V, ((V)("o"))), "to", ref _ic[1233], ((V)(500D)), NewObj(5).Put("dkx", ((V)(0.35))).Put("hRx", ((V)((-8D)))).Put("wide", ((V)(0.7))).Put("open", ((V)(0.45))).Put("hap", ((V)(1D))).V, ((V)("o"))), "fx", ref _ic[1234], ((V)("note")), ((V)("head"))), "to", ref _ic[1235], ((V)(400D)), NewObj(2).Put("sqz", ((V)(0.7))).Put("smile", ((V)(1D))).V), "wait", ref _ic[1236], ((V)(500D))), "to", ref _ic[1237], ((V)(900D)), NewObj(1).Put("dkx", ((V)(0D))).V, ((V)("s")));
return InvokeC(t_2909, "back", ref _ic[1238], ((V)(500D)), Arr(((V)("lx")), ((V)("ly")), ((V)("turn")), ((V)("htilt")), ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("wide")), ((V)("open")), ((V)("hap")), ((V)("sqz")), ((V)("smile"))));
return default;
}, 1, "duck", false)).Put("splash", Fn((V _self2910, int _argc2911, V t_2917, V _a2914, V _a2915, V _a2916, V[] _rest2912) => {
V B_2918 = default;
if (_self2910.IsNullish) _self2910 = GlobalV;
B_2918 = GetC(t_2917, "B", ref _ic[1239]);
InvokeC(t_2917, "to", ref _ic[1240], ((V)(200D)), NewObj(3).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).V);
{
double i_2919 = 0;
i_2919 = 0D;
while (true) {
if (!((i_2919 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2917, "to", ref _ic[1243], ((V)(220D)), NewObj(5).Put("armL", ((V)(75D))).Put("armR", ((V)(75D))).Put("hLy", ((V)((-8D)))).Put("hRy", ((V)((-8D)))).Put("lift", ((V)(0.8))).V, ((V)("o"))), "to", ref _ic[1244], ((V)(150D)), NewObj(6).Put("armL", ((V)(18D))).Put("armR", ((V)(18D))).Put("hLy", GetC(B_2918, "hLy", ref _ic[1241])).Put("hRy", GetC(B_2918, "hRy", ref _ic[1242])).Put("lift", ((V)(0D))).Put("sqz", ((V)(0.8))).V, ((V)("i"))), "fx", ref _ic[1245], ((V)("splash")), ((V)("sideL")), ((V)(5D))), "fx", ref _ic[1246], ((V)("splash")), ((V)("sideR")), ((V)(5D))), "to", ref _ic[1247], ((V)(180D)), NewObj(1).Put("sqz", ((V)(0.3))).V);
i_2919++;
}
}
return InvokeC(t_2917, "back", ref _ic[1248], ((V)(420D)));
return default;
}, 1, "splash", false)).Put("foamhat", Fn((V _self2921, int _argc2922, V t_2928, V _a2925, V _a2926, V _a2927, V[] _rest2923) => {
if (_self2921.IsNullish) _self2921 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2928, "to", ref _ic[1249], ((V)(1400D)), NewObj(4).Put("fh", ((V)(1.7))).Put("ly", ((V)((-1D)))).Put("pitch", ((V)(0.18))).Put("wide", ((V)(0.5))).V, ((V)("s"))), "to", ref _ic[1250], ((V)(300D)), NewObj(4).Put("sqz", ((V)(0.7))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, ((V)("o"))), "wait", ref _ic[1251], ((V)(400D))), "to", ref _ic[1252], ((V)(320D)), NewObj(3).Put("puff", ((V)(0.8))).Put("ly", ((V)((-0.6)))).Put("open", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[1253], ((V)(260D)), NewObj(4).Put("puff", ((V)(0D))).Put("open", ((V)(0.35))).Put("fh", ((V)(0D))).Put("pitch", ((V)((-0.05)))).V, ((V)("o"))), "fx", ref _ic[1254], ((V)("foam")), ((V)("head")), ((V)(4D))), "fx", ref _ic[1255], ((V)("bubble")), ((V)("head")), ((V)(3D))), "wait", ref _ic[1256], ((V)(300D)));
return InvokeC(t_2928, "back", ref _ic[1257], ((V)(500D)));
return default;
}, 1, "foamhat", false)).Put("sing", Fn((V _self2929, int _argc2930, V t_2936, V _a2933, V _a2934, V _a2935, V[] _rest2931) => {
if (_self2929.IsNullish) _self2929 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(t_2936, "to", ref _ic[1258], ((V)(300D)), NewObj(4).Put("close", ((V)(0.6))).Put("smile", ((V)(0.9))).Put("open", ((V)(0.35))).Put("mw", ((V)(0.6))).V), "fx", ref _ic[1259], ((V)("note")), ((V)("head"))), "osc", ((V)(2400D)), ((V)(4D)), NewObj(3).Put("htilt", ((V)(7D))).Put("x", ((V)(0.8))).Put("open", ((V)(0.45))).V, NewObj(3).Put("htilt", ((V)((-7D)))).Put("x", ((V)((-0.8)))).Put("open", ((V)(0.25))).V, ((V)("s"))), "fx", ref _ic[1260], ((V)("note")), ((V)("head")));
return InvokeC(t_2936, "back", ref _ic[1261], ((V)(450D)));
return default;
}, 1, "sing", false)).V;
SB0_63 = NewObj(5).Put("lather", Fn((V _self2937, int _argc2938, V t_2944, V _a2941, V _a2942, V _a2943, V[] _rest2939) => {
if (_self2937.IsNullish) _self2937 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_2944, "to", ref _ic[1274], ((V)(380D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(4D)), ((V)((-18D)))), NewObj(4).Put("armL", ((V)(120D))).Put("armR", ((V)(120D))).Put("close", ((V)(0.9))).Put("smile", ((V)(1D))).V), ((V)("io"))), "osc", ((V)(1800D)), ((V)(6D)), NewObj(4).Put("hLx", ((V)(6D))).Put("hRx", ((V)((-1D)))).Put("fh", ((V)(0.6))).Put("htilt", ((V)(4D))).V, NewObj(4).Put("hLx", ((V)(1D))).Put("hRx", ((V)((-6D)))).Put("fh", ((V)(1D))).Put("htilt", ((V)((-4D)))).V, ((V)("s"))), "fx", ref _ic[1275], ((V)("foam")), ((V)("head")), ((V)(3D))), "to", ref _ic[1276], ((V)(420D)), NewObj(7).Put("armL", (GetC(GetC(t_2944, "B", ref _ic[1262]), "armL", ref _ic[1263]) is var _t2945 && Truthy(_t2945) ? _t2945 : ((V)(0D)))).Put("armR", (GetC(GetC(t_2944, "B", ref _ic[1264]), "armR", ref _ic[1265]) is var _t2946 && Truthy(_t2946) ? _t2946 : ((V)(0D)))).Put("hLx", (GetC(GetC(t_2944, "B", ref _ic[1266]), "hLx", ref _ic[1267]) is var _t2947 && Truthy(_t2947) ? _t2947 : ((V)(0D)))).Put("hRx", (GetC(GetC(t_2944, "B", ref _ic[1268]), "hRx", ref _ic[1269]) is var _t2948 && Truthy(_t2948) ? _t2948 : ((V)(0D)))).Put("hLy", (GetC(GetC(t_2944, "B", ref _ic[1270]), "hLy", ref _ic[1271]) is var _t2949 && Truthy(_t2949) ? _t2949 : ((V)(0D)))).Put("hRy", (GetC(GetC(t_2944, "B", ref _ic[1272]), "hRy", ref _ic[1273]) is var _t2950 && Truthy(_t2950) ? _t2950 : ((V)(0D)))).Put("fh", ((V)(1.1))).V, ((V)("io")));
return InvokeC(t_2944, "back", ref _ic[1277], ((V)(300D)), Arr(((V)("close")), ((V)("smile")), ((V)("htilt"))));
return default;
}, 1, "lather", false)).Put("rinse", Fn((V _self2951, int _argc2952, V t_2958, V _a2955, V _a2956, V _a2957, V[] _rest2953) => {
if (_self2951.IsNullish) _self2951 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_2958, "to", ref _ic[1278], ((V)(500D)), NewObj(4).Put("pitch", ((V)((-0.32)))).Put("close", ((V)(1D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.6))).V, ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), NewObj(2).Put("open", ((V)(0.45))).Put("puff", ((V)(0.3))).V, NewObj(2).Put("open", ((V)(0.15))).Put("puff", ((V)(0D))).V, ((V)("s"))), "to", ref _ic[1279], ((V)(900D)), NewObj(1).Put("fh", ((V)(0D))).V, ((V)("io"))), "fx", ref _ic[1280], ((V)("drop")), ((V)("head")), ((V)(5D))), "to", ref _ic[1281], ((V)(240D)), NewObj(4).Put("pitch", ((V)((-0.05)))).Put("close", ((V)(0D))).Put("wide", ((V)(0.5))).Put("open", ((V)(0.2))).V, ((V)("o"))), "e", ref _ic[1282], ((V)("blink2")));
return InvokeC(t_2958, "back", ref _ic[1283], ((V)(500D)));
return default;
}, 1, "rinse", false)).Put("sing", Fn((V _self2959, int _argc2960, V t_2966, V _a2963, V _a2964, V _a2965, V[] _rest2961) => {
if (_self2959.IsNullish) _self2959 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_2966, "to", ref _ic[1284], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-12D)))), NewObj(4).Put("armR", ((V)(34D))).Put("close", ((V)(0.55))).Put("open", ((V)(0.45))).Put("mw", ((V)(0.6))).V), ((V)("io"))), "fx", ref _ic[1285], ((V)("note")), ((V)("head"))), "osc", ((V)(2600D)), ((V)(4D)), NewObj(3).Put("htilt", ((V)(8D))).Put("lean", ((V)(0.8))).Put("open", ((V)(0.55))).V, NewObj(3).Put("htilt", ((V)((-8D)))).Put("lean", ((V)((-0.8)))).Put("open", ((V)(0.3))).V, ((V)("s"))), "fx", ref _ic[1286], ((V)("note")), ((V)("head"))), "fx", ref _ic[1287], ((V)("note")), ((V)("head")));
return InvokeC(t_2966, "back", ref _ic[1288], ((V)(500D)));
return default;
}, 1, "sing", false)).Put("turn", Fn((V _self2967, int _argc2968, V t_2974, V _a2971, V _a2972, V _a2973, V[] _rest2969) => {
if (_self2967.IsNullish) _self2967 = GlobalV;
InvokeC(InvokeC(t_2974, "to", ref _ic[1289], ((V)(1800D)), NewObj(2).Put("spin", ((V)(360D))).Put("close", ((V)(0.8))).V, ((V)("io"))), "to", ref _ic[1290], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V);
return InvokeC(t_2974, "back", ref _ic[1291], ((V)(300D)), Arr(((V)("close"))));
return default;
}, 1, "turn", false)).Put("shiver", Fn((V _self2975, int _argc2976, V t_2982, V _a2979, V _a2980, V _a2981, V[] _rest2977) => {
if (_self2975.IsNullish) _self2975 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(t_2982, "to", ref _ic[1294], ((V)(120D)), NewObj(6).Put("wide", ((V)(1D))).Put("sq", ((V)((ToNum((GetC(GetC(t_2982, "B", ref _ic[1292]), "sq", ref _ic[1293]) is var _t2983 && Truthy(_t2983) ? _t2983 : ((V)(0D)))) - 0.05)))).Put("open", ((V)(0.4))).Put("mw", ((V)(0.5))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).V, ((V)("o"))), "osc", ((V)(600D)), ((V)(6D)), NewObj(1).Put("x", ((V)(0.6))).V, NewObj(1).Put("x", ((V)((-0.6)))).V, ((V)("l"))), "to", ref _ic[1295], ((V)(240D)), NewObj(2).Put("sqz", ((V)(0.6))).Put("wide", ((V)(0D))).V), "to", ref _ic[1296], ((V)(300D)), NewObj(2).Put("sqz", ((V)(0D))).Put("smile", ((V)(1D))).V);
return InvokeC(t_2982, "back", ref _ic[1297], ((V)(420D)));
return default;
}, 1, "shiver", false)).V;
WB0_64 = NewObj(5).Put("back", Fn((V _self2984, int _argc2985, V t_2991, V _a2988, V _a2989, V _a2990, V[] _rest2986) => {
V B_2992 = default;
if (_self2984.IsNullish) _self2984 = GlobalV;
B_2992 = GetC(t_2991, "B", ref _ic[1298]);
Invoke(InvokeC(t_2991, "to", ref _ic[1303], ((V)(800D)), NewObj(10).Put("pitch", ((V)(0.45))).Put("sk", ((V)((ToNum(GetC(B_2992, "sk", ref _ic[1301])) - 2.5)))).Put("wd", ((V)((ToNum(GetC(B_2992, "wd", ref _ic[1302])) * 0.85)))).Put("close", ((V)(0.75))).Put("smile", ((V)(1D))).Put("armL", ((V)(96D))).Put("armR", ((V)(96D))).Put("hLy", ((V)((-2D)))).Put("hRy", ((V)((-2D)))).Put("tilt", ((V)(0D))).V, ((V)("s"))), "osc", ((V)(2600D)), ((V)(2D)), NewObj(2).Put("lift", Add((GetC(B_2992, "lift", ref _ic[1299]) is var _t2993 && Truthy(_t2993) ? _t2993 : ((V)(0D))), ((V)(0.8)))).Put("tilt", ((V)(2D))).V, NewObj(2).Put("lift", (GetC(B_2992, "lift", ref _ic[1300]) is var _t2994 && Truthy(_t2994) ? _t2994 : ((V)(0D)))).Put("tilt", ((V)((-2D)))).V, ((V)("s")));
return InvokeC(t_2991, "back", ref _ic[1304], ((V)(800D)));
return default;
}, 1, "back", false)).Put("dive", Fn((V _self2995, int _argc2996, V t_3002, V _a2999, V _a3000, V _a3001, V[] _rest2997) => {
if (_self2995.IsNullish) _self2995 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3002, "to", ref _ic[1315], ((V)(300D)), NewObj(3).Put("puff", ((V)(0.7))).Put("close", ((V)(1D))).Put("wide", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[1316], ((V)(420D)), NewObj(2).Put("dv", ((V)(1D))).Put("sq", ((V)((ToNum((GetC(GetC(t_3002, "B", ref _ic[1313]), "sq", ref _ic[1314]) is var _t3007 && Truthy(_t3007) ? _t3007 : ((V)(0D)))) - 0.05)))).V, ((V)("i"))), "fx", ref _ic[1317], ((V)("splash")), ((V)("head")), ((V)(5D))), "wait", ref _ic[1318], ((V)(300D))), "fx", ref _ic[1319], ((V)("bubble")), ((V)("head")), ((V)(3D))), "wait", ref _ic[1320], ((V)(600D))), "fx", ref _ic[1321], ((V)("bubble")), ((V)("head")), ((V)(2D))), "wait", ref _ic[1322], ((V)(300D))), "to", ref _ic[1323], ((V)(240D)), NewObj(7).Put("dv", ((V)(0D))).Put("puff", ((V)(0D))).Put("lift", Add((GetC(GetC(t_3002, "B", ref _ic[1309]), "lift", ref _ic[1310]) is var _t3005 && Truthy(_t3005) ? _t3005 : ((V)(0D))), ((V)(3D)))).Put("sq", ((V)((ToNum((GetC(GetC(t_3002, "B", ref _ic[1311]), "sq", ref _ic[1312]) is var _t3006 && Truthy(_t3006) ? _t3006 : ((V)(0D)))) - 0.08)))).Put("close", ((V)(0D))).Put("wide", ((V)(0.8))).Put("open", ((V)(0.4))).V, ((V)("o"))), "fx", ref _ic[1324], ((V)("splash")), ((V)("head")), ((V)(7D))), "to", ref _ic[1325], ((V)(240D)), NewObj(2).Put("lift", (GetC(GetC(t_3002, "B", ref _ic[1305]), "lift", ref _ic[1306]) is var _t3003 && Truthy(_t3003) ? _t3003 : ((V)(0D)))).Put("sq", (GetC(GetC(t_3002, "B", ref _ic[1307]), "sq", ref _ic[1308]) is var _t3004 && Truthy(_t3004) ? _t3004 : ((V)(0D)))).V, ((V)("i"))), "osc", ((V)(500D)), ((V)(4D)), NewObj(1).Put("htilt", ((V)(9D))).V, NewObj(1).Put("htilt", ((V)((-9D)))).V, ((V)("l"))), "fx", ref _ic[1326], ((V)("drop")), ((V)("head")), ((V)(4D)));
return InvokeC(t_3002, "back", ref _ic[1327], ((V)(400D)));
return default;
}, 1, "dive", false)).Put("splash", Fn((V _self3008, int _argc3009, V t_3015, V _a3012, V _a3013, V _a3014, V[] _rest3010) => {
if (_self3008.IsNullish) _self3008 = GlobalV;
InvokeC(TB_62, "splash", ref _ic[1328], t_3015);
return t_3015;
return default;
}, 1, "splash", false)).Put("spout", Fn((V _self3016, int _argc3017, V t_3023, V _a3020, V _a3021, V _a3022, V[] _rest3018) => {
if (_self3016.IsNullish) _self3016 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3023, "to", ref _ic[1329], ((V)(300D)), NewObj(2).Put("puff", ((V)(0.8))).Put("open", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[1330], ((V)(160D)), NewObj(3).Put("puff", ((V)(0D))).Put("open", ((V)(0.45))).Put("mw", ((V)(0.5))).V, ((V)("o"))), "fx", ref _ic[1331], ((V)("gush")), ((V)("mouth")), ((V)(4D))), "fx", ref _ic[1332], ((V)("splash")), ((V)("mouth")), ((V)(4D))), "wait", ref _ic[1333], ((V)(260D))), "to", ref _ic[1334], ((V)(200D)), NewObj(3).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.6))).Put("smile", ((V)(1D))).V), "wait", ref _ic[1335], ((V)(300D)));
return InvokeC(t_3023, "back", ref _ic[1336], ((V)(400D)));
return default;
}, 1, "spout", false)).Put("wave", Fn((V _self3024, int _argc3025, V t_3031, V _a3028, V _a3029, V _a3030, V[] _rest3026) => {
if (_self3024.IsNullish) _self3024 = GlobalV;
InvokeC(BEAT_16, "wave", ref _ic[1337], t_3031, ((V)(1D)));
return t_3031;
return default;
}, 1, "wave", false)).V;
WORD_65 = NewObj(3).Put("tub", Arr(((V)("soak")), ((V)("scrub")), ((V)("bubbles")), ((V)("duck")), ((V)("sig")), ((V)("splash")), ((V)("foamhat")), ((V)("sing")))).Put("shower", Arr(((V)("lather")), ((V)("rinse")), ((V)("sing")), ((V)("sig")), ((V)("turn")), ((V)("shiver")))).Put("swim", Arr(((V)("back")), ((V)("splash")), ((V)("dive")), ((V)("sig")), ((V)("spout")), ((V)("wave")))).V;
WAT_73 = NewObj(0).V;
Set(ICON_45, "cookie", Add(Add(Add(Add(Add(Call(ci_43, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3.6)), ((V)("#e2a85a")), ((V)("#a8702e"))), Call(ci_43, V.Undef, ((V)((-1.2))), ((V)((-1.1))), ((V)(0.6)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)(1.4)), ((V)((-0.3))), ((V)(0.7)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)((-0.3))), ((V)(1.5)), ((V)(0.6)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)(1.7)), ((V)(1.9)), ((V)(0.4)), ((V)("#5a3420")))), Call(ci_43, V.Undef, ((V)((-1.9))), ((V)(0.9)), ((V)(0.4)), ((V)("#5a3420")))));
SWG0_75 = NewObj(8).Put("armL", ((V)(118D))).Put("armR", ((V)(118D))).Put("hLx", ((V)((-1D)))).Put("hRx", ((V)(1D))).Put("hLy", ((V)((-3D)))).Put("hRy", ((V)((-3D)))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.4))).V;
RID0_76 = Call(o_10, V.Undef, NewObj(6).Put("armL", ((V)(26D))).Put("armR", ((V)(26D))).Put("smile", ((V)(0.85))).Put("hap", ((V)(0.4))).Put("footL", ((V)(0.8))).Put("footR", ((V)(0.8))).V, Call(both_13, V.Undef, ((V)(10D)), ((V)((-3D)))));
CK0_77 = Call(o_10, V.Undef, NewObj(8).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("pitch", ((V)((-0.12)))).Put("ly", ((V)(0.6))).Put("smile", ((V)(0.6))).Put("hap", ((V)(0.2))).Put("armR", ((V)(40D))).Put("armL", ((V)(14D))).V, Call(hand_12, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-3D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(2D))));
PB_78 = NewObj(6).Put("wheee", Fn((V _self3032, int _argc3033, V t_3039, V X_3040, V _a3037, V _a3038, V[] _rest3034) => {
V B_3041 = default;
if (_self3032.IsNullish) _self3032 = GlobalV;
B_3041 = GetC(t_3039, "B", ref _ic[1338]);
InvokeC(t_3039, "to", ref _ic[1343], ((V)(300D)), Call(o_10, V.Undef, NewObj(8).Put("open", ((V)(0.6))).Put("mw", ((V)(0.6))).Put("wide", ((V)(0.8))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("pitch", Add((GetC(B_3041, "pitch", ref _ic[1339]) is var _t3042 && Truthy(_t3042) ? _t3042 : ((V)(0D))), ((V)(0.16)))).Put("footL", Add((GetC(B_3041, "footL", ref _ic[1340]) is var _t3043 && Truthy(_t3043) ? _t3043 : ((V)(0D))), ((V)(3D)))).Put("footR", Add((GetC(B_3041, "footR", ref _ic[1341]) is var _t3044 && Truthy(_t3044) ? _t3044 : ((V)(0D))), ((V)(3D)))).V, GetC(X_3040, "cheer", ref _ic[1342])), ((V)("o")));
if (Truthy(GetC(X_3040, "cheerFx", ref _ic[1344]))) {
InvokeSpread(t_3039, "fx", new ArrBuilder().Spread(GetC(X_3040, "cheerFx", ref _ic[1345])).V);
} else {
InvokeC(t_3039, "fx", ref _ic[1346], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
InvokeC(t_3039, "wait", ref _ic[1347], ((V)(1300D)));
return InvokeC(t_3039, "back", ref _ic[1348], ((V)(500D)));
return default;
}, 2, "wheee", false)).Put("breeze", Fn((V _self3045, int _argc3046, V t_3052, V _a3049, V _a3050, V _a3051, V[] _rest3047) => {
V B_3053 = default;
if (_self3045.IsNullish) _self3045 = GlobalV;
B_3053 = GetC(t_3052, "B", ref _ic[1349]);
InvokeC(InvokeC(t_3052, "to", ref _ic[1353], ((V)(800D)), NewObj(7).Put("pitch", Add((GetC(B_3053, "pitch", ref _ic[1350]) is var _t3054 && Truthy(_t3054) ? _t3054 : ((V)(0D))), ((V)(0.3)))).Put("close", ((V)(0.85))).Put("smile", ((V)(1D))).Put("open", ((V)(0.15))).Put("footL", Add((GetC(B_3053, "footL", ref _ic[1351]) is var _t3055 && Truthy(_t3055) ? _t3055 : ((V)(0D))), ((V)(2.4)))).Put("footR", Add((GetC(B_3053, "footR", ref _ic[1352]) is var _t3056 && Truthy(_t3056) ? _t3056 : ((V)(0D))), ((V)(2.4)))).Put("htilt", ((V)(5D))).V, ((V)("s"))), "wait", ref _ic[1354], ((V)(1800D)));
return InvokeC(t_3052, "back", ref _ic[1355], ((V)(700D)));
return default;
}, 1, "breeze", false)).Put("peek", Fn((V _self3057, int _argc3058, V t_3064, V _a3061, V _a3062, V _a3063, V[] _rest3059) => {
V B_3065 = default;
if (_self3057.IsNullish) _self3057 = GlobalV;
B_3065 = GetC(t_3064, "B", ref _ic[1356]);
Invoke(InvokeC(InvokeC(InvokeC(t_3064, "to", ref _ic[1361], ((V)(380D)), NewObj(6).Put("pitch", ((V)((ToNum((GetC(B_3065, "pitch", ref _ic[1359]) is var _t3068 && Truthy(_t3068) ? _t3068 : ((V)(0D)))) - 0.24)))).Put("ly", ((V)(0.9))).Put("wide", ((V)(1D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.5))).Put("sq", ((V)((ToNum((GetC(B_3065, "sq", ref _ic[1360]) is var _t3069 && Truthy(_t3069) ? _t3069 : ((V)(0D)))) - 0.03)))).V, ((V)("io"))), "wait", ref _ic[1362], ((V)(700D))), "to", ref _ic[1363], ((V)(220D)), NewObj(6).Put("sqz", ((V)(0.8))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("wide", ((V)(0D))).Put("ly", ((V)(0.3))).Put("open", ((V)(0.35))).V, ((V)("o"))), "osc", ((V)(700D)), ((V)(4D)), NewObj(1).Put("sq", Add((GetC(B_3065, "sq", ref _ic[1357]) is var _t3066 && Truthy(_t3066) ? _t3066 : ((V)(0D))), ((V)(0.03)))).V, NewObj(1).Put("sq", (GetC(B_3065, "sq", ref _ic[1358]) is var _t3067 && Truthy(_t3067) ? _t3067 : ((V)(0D)))).V, ((V)("o")));
return InvokeC(t_3064, "back", ref _ic[1364], ((V)(450D)));
return default;
}, 1, "peek", false)).Put("onehand", Fn((V _self3070, int _argc3071, V t_3077, V _a3074, V _a3075, V _a3076, V[] _rest3072) => {
if (_self3070.IsNullish) _self3070 = GlobalV;
Invoke(InvokeC(t_3077, "to", ref _ic[1365], ((V)(380D)), NewObj(7).Put("armR", ((V)(152D))).Put("hRx", ((V)(3D))).Put("hRy", ((V)((-5D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.35))).Put("htilt", ((V)(5D))).V, ((V)("o"))), "osc", ((V)(1300D)), ((V)(3D)), NewObj(1).Put("armR", ((V)(136D))).V, NewObj(1).Put("armR", ((V)(168D))).V, ((V)("io")));
return InvokeC(t_3077, "back", ref _ic[1366], ((V)(480D)));
return default;
}, 1, "onehand", false)).Put("higher", Fn((V _self3078, int _argc3079, V t_3085, V _a3082, V _a3083, V _a3084, V[] _rest3080) => {
V B_3086 = default;
V f_3087 = default;
V g_3088 = default;
V p0_3089 = default;
if (_self3078.IsNullish) _self3078 = GlobalV;
B_3086 = GetC(t_3085, "B", ref _ic[1367]);
f_3087 = (GetC(B_3086, "footL", ref _ic[1368]) is var _t3090 && Truthy(_t3090) ? _t3090 : ((V)(0D)));
g_3088 = (GetC(B_3086, "footR", ref _ic[1369]) is var _t3091 && Truthy(_t3091) ? _t3091 : ((V)(0D)));
p0_3089 = (GetC(B_3086, "pitch", ref _ic[1370]) is var _t3092 && Truthy(_t3092) ? _t3092 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_3085, "to", ref _ic[1371], ((V)(260D)), NewObj(4).Put("sqz", ((V)(0.3))).Put("smile", ((V)(1D))).Put("mw", ((V)(0.7))).Put("open", ((V)(0.2))).V), "osc", ((V)(1800D)), ((V)(4D)), NewObj(4).Put("footL", Add(f_3087, ((V)(3.4)))).Put("footR", Add(g_3088, ((V)(3.4)))).Put("lean", ((V)(1.2))).Put("pitch", Add(p0_3089, ((V)(0.12)))).V, NewObj(4).Put("footL", ((V)((ToNum(f_3087) - 0.4)))).Put("footR", ((V)((ToNum(g_3088) - 0.4)))).Put("lean", ((V)((-1.2)))).Put("pitch", ((V)((ToNum(p0_3089) - 0.06)))).V, ((V)("s"))), "to", ref _ic[1372], ((V)(260D)), NewObj(4).Put("sqz", ((V)(0D))).Put("wide", ((V)(0.6))).Put("hap", ((V)(1D))).Put("open", ((V)(0.45))).V, ((V)("o"))), "fx", ref _ic[1373], ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _ic[1374], ((V)(400D)));
return InvokeC(t_3085, "back", ref _ic[1375], ((V)(500D)));
return default;
}, 1, "higher", false)).Put("giggle", Fn((V _self3093, int _argc3094, V t_3100, V _a3097, V _a3098, V _a3099, V[] _rest3095) => {
V B_3101 = default;
if (_self3093.IsNullish) _self3093 = GlobalV;
B_3101 = GetC(t_3100, "B", ref _ic[1376]);
Invoke(InvokeC(t_3100, "to", ref _ic[1379], ((V)(260D)), NewObj(5).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.7))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).Put("blush", ((V)(0.5))).V, ((V)("o"))), "osc", ((V)(1000D)), ((V)(5D)), NewObj(2).Put("sq", Add((GetC(B_3101, "sq", ref _ic[1377]) is var _t3102 && Truthy(_t3102) ? _t3102 : ((V)(0D))), ((V)(0.03)))).Put("htilt", ((V)(4D))).V, NewObj(2).Put("sq", (GetC(B_3101, "sq", ref _ic[1378]) is var _t3103 && Truthy(_t3103) ? _t3103 : ((V)(0D)))).Put("htilt", ((V)((-4D)))).V, ((V)("o")));
return InvokeC(t_3100, "back", ref _ic[1380], ((V)(450D)));
return default;
}, 1, "giggle", false)).V;
RB_79 = NewObj(6).Put("gallop", Fn((V _self3104, int _argc3105, V t_3111, V _a3108, V _a3109, V _a3110, V[] _rest3106) => {
V B_3112 = default;
V L_3113 = default;
V Q_3114 = default;
V f_3115 = default;
V g_3116 = default;
if (_self3104.IsNullish) _self3104 = GlobalV;
B_3112 = GetC(t_3111, "B", ref _ic[1381]);
L_3113 = (GetC(B_3112, "lift", ref _ic[1382]) is var _t3117 && Truthy(_t3117) ? _t3117 : ((V)(0D)));
Q_3114 = (GetC(B_3112, "sq", ref _ic[1383]) is var _t3118 && Truthy(_t3118) ? _t3118 : ((V)(0D)));
f_3115 = (GetC(B_3112, "footL", ref _ic[1384]) is var _t3119 && Truthy(_t3119) ? _t3119 : ((V)(0D)));
g_3116 = (GetC(B_3112, "footR", ref _ic[1385]) is var _t3120 && Truthy(_t3120) ? _t3120 : ((V)(0D)));
Invoke(InvokeC(t_3111, "to", ref _ic[1386], ((V)(200D)), NewObj(3).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.35))).V), "osc", ((V)(1500D)), ((V)(6D)), NewObj(4).Put("footL", Add(f_3115, ((V)(2.6)))).Put("footR", Add(g_3116, ((V)(2.6)))).Put("sq", Add(Q_3114, ((V)(0.05)))).Put("lift", L_3113).V, NewObj(4).Put("footL", f_3115).Put("footR", g_3116).Put("sq", ((V)((ToNum(Q_3114) - 0.02)))).Put("lift", Add(L_3113, ((V)(1.4)))).V, ((V)("o")));
return InvokeC(t_3111, "back", ref _ic[1387], ((V)(400D)));
return default;
}, 1, "gallop", false)).Put("yeehaw", Fn((V _self3121, int _argc3122, V t_3128, V X_3129, V _a3126, V _a3127, V[] _rest3123) => {
if (_self3121.IsNullish) _self3121 = GlobalV;
InvokeC(t_3128, "to", ref _ic[1389], ((V)(320D)), Call(o_10, V.Undef, NewObj(9).Put("armR", ((V)(158D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)((-8D)))).Put("open", ((V)(0.55))).Put("mw", ((V)(0.7))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("wide", ((V)(0.4))).Put("htilt", ((V)((-4D)))).V, GetC(X_3129, "cheer", ref _ic[1388])), ((V)("o")));
{
double i_3130 = 0;
i_3130 = 0D;
while (true) {
if (!((i_3130 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3128, "to", ref _ic[1390], ((V)(150D)), NewObj(2).Put("hRx", ((V)(4D))).Put("hRy", ((V)((-10D)))).V, ((V)("l"))), "to", ref _ic[1391], ((V)(150D)), NewObj(2).Put("hRx", ((V)(0D))).Put("hRy", ((V)((-13D)))).V, ((V)("l"))), "to", ref _ic[1392], ((V)(150D)), NewObj(2).Put("hRx", ((V)((-4D)))).Put("hRy", ((V)((-10D)))).V, ((V)("l"))), "to", ref _ic[1393], ((V)(150D)), NewObj(2).Put("hRx", ((V)(0D))).Put("hRy", ((V)((-7D)))).V, ((V)("l")));
i_3130++;
}
}
InvokeC(t_3128, "fx", ref _ic[1394], ((V)("note")), ((V)("head")));
return InvokeC(t_3128, "back", ref _ic[1395], ((V)(450D)));
return default;
}, 2, "yeehaw", false)).Put("race", Fn((V _self3132, int _argc3133, V t_3139, V _a3136, V _a3137, V _a3138, V[] _rest3134) => {
V B_3140 = default;
if (_self3132.IsNullish) _self3132 = GlobalV;
B_3140 = GetC(t_3139, "B", ref _ic[1396]);
Invoke(InvokeC(t_3139, "to", ref _ic[1401], ((V)(500D)), NewObj(8).Put("pitch", ((V)((ToNum((GetC(B_3140, "pitch", ref _ic[1397]) is var _t3141 && Truthy(_t3141) ? _t3141 : ((V)(0D)))) - 0.2)))).Put("sq", Add((GetC(B_3140, "sq", ref _ic[1398]) is var _t3142 && Truthy(_t3142) ? _t3142 : ((V)(0D))), ((V)(0.03)))).Put("wide", ((V)(0.6))).Put("sqz", ((V)(0.25))).Put("smile", ((V)(1D))).Put("mw", ((V)(0.7))).Put("hLy", Add((GetC(B_3140, "hLy", ref _ic[1399]) is var _t3143 && Truthy(_t3143) ? _t3143 : ((V)(0D))), ((V)(3D)))).Put("hRy", Add((GetC(B_3140, "hRy", ref _ic[1400]) is var _t3144 && Truthy(_t3144) ? _t3144 : ((V)(0D))), ((V)(3D)))).V, ((V)("io"))), "osc", ((V)(1400D)), ((V)(4D)), NewObj(1).Put("lean", ((V)(0.8))).V, NewObj(1).Put("lean", ((V)((-0.4)))).V, ((V)("s")));
return InvokeC(t_3139, "back", ref _ic[1402], ((V)(500D)));
return default;
}, 1, "race", false)).Put("whoa", Fn((V _self3145, int _argc3146, V t_3152, V _a3149, V _a3150, V _a3151, V[] _rest3147) => {
V B_3153 = default;
if (_self3145.IsNullish) _self3145 = GlobalV;
B_3153 = GetC(t_3152, "B", ref _ic[1403]);
InvokeC(InvokeC(InvokeC(InvokeC(t_3152, "to", ref _ic[1409], ((V)(300D)), NewObj(8).Put("pitch", Add((GetC(B_3153, "pitch", ref _ic[1404]) is var _t3154 && Truthy(_t3154) ? _t3154 : ((V)(0D))), ((V)(0.26)))).Put("hLy", Add((GetC(B_3153, "hLy", ref _ic[1405]) is var _t3155 && Truthy(_t3155) ? _t3155 : ((V)(0D))), ((V)(5D)))).Put("hRy", Add((GetC(B_3153, "hRy", ref _ic[1406]) is var _t3156 && Truthy(_t3156) ? _t3156 : ((V)(0D))), ((V)(5D)))).Put("hLx", ((V)((ToNum((GetC(B_3153, "hLx", ref _ic[1407]) is var _t3157 && Truthy(_t3157) ? _t3157 : ((V)(0D)))) - 3D)))).Put("hRx", Add((GetC(B_3153, "hRx", ref _ic[1408]) is var _t3158 && Truthy(_t3158) ? _t3158 : ((V)(0D))), ((V)(3D)))).Put("wide", ((V)(0.8))).Put("open", ((V)(0.45))).Put("mw", ((V)(0.5))).V, ((V)("o"))), "wait", ref _ic[1410], ((V)(700D))), "to", ref _ic[1411], ((V)(240D)), NewObj(5).Put("sqz", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("wide", ((V)(0D))).V, ((V)("o"))), "wait", ref _ic[1412], ((V)(300D)));
return InvokeC(t_3152, "back", ref _ic[1413], ((V)(500D)));
return default;
}, 1, "whoa", false)).Put("pat", Fn((V _self3159, int _argc3160, V t_3166, V _a3163, V _a3164, V _a3165, V[] _rest3161) => {
if (_self3159.IsNullish) _self3159 = GlobalV;
InvokeC(Invoke(InvokeC(t_3166, "to", ref _ic[1414], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(14D)), ((V)(4D))), NewObj(6).Put("armR", ((V)(16D))).Put("htilt", ((V)(5D))).Put("lx", ((V)(0.4))).Put("ly", ((V)(0.5))).Put("smile", ((V)(1D))).Put("close", ((V)(0.3))).V), ((V)("io"))), "osc", ((V)(1100D)), ((V)(3D)), NewObj(1).Put("hRy", ((V)(7D))).V, NewObj(1).Put("hRy", ((V)(3D))).V, ((V)("o"))), "fx", ref _ic[1415], ((V)("heart")), ((V)("head")));
return InvokeC(t_3166, "back", ref _ic[1416], ((V)(450D)));
return default;
}, 1, "pat", false)).Put("cheer", Fn((V _self3167, int _argc3168, V t_3174, V X_3175, V _a3172, V _a3173, V[] _rest3169) => {
if (_self3167.IsNullish) _self3167 = GlobalV;
InvokeC(WBEAT_30, "cheer", ref _ic[1417], t_3174, X_3175);
return t_3174;
return default;
}, 2, "cheer", false)).V;
PORD_80 = NewObj(2).Put("swing", Arr(((V)("wheee")), ((V)("peek")), ((V)("sig")), ((V)("breeze")), ((V)("onehand")), ((V)("higher")), ((V)("giggle")), ((V)("kick")))).Put("ride", Arr(((V)("gallop")), ((V)("yeehaw")), ((V)("pat")), ((V)("sig")), ((V)("race")), ((V)("whoa")), ((V)("cheer")))).V;
CB_84 = NewObj(6).Put("stir", Fn((V _self3176, int _argc3177, V t_3183, V _a3180, V _a3181, V _a3182, V[] _rest3178) => {
V B_3184 = default;
V x0_3185 = default;
V y0_3186 = default;
if (_self3176.IsNullish) _self3176 = GlobalV;
B_3184 = GetC(t_3183, "B", ref _ic[1418]);
x0_3185 = (GetC(B_3184, "hRx", ref _ic[1419]) is var _t3187 && Truthy(_t3187) ? _t3187 : ((V)(0D)));
y0_3186 = (GetC(B_3184, "hRy", ref _ic[1420]) is var _t3188 && Truthy(_t3188) ? _t3188 : ((V)(0D)));
InvokeC(t_3183, "to", ref _ic[1421], ((V)(200D)), NewObj(1).Put("ly", ((V)(0.8))).V);
{
double i_3189 = 0;
i_3189 = 0D;
while (true) {
if (!((i_3189 < 4D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3183, "to", ref _ic[1422], ((V)(170D)), NewObj(3).Put("hRx", ((V)((ToNum(x0_3185) - 3D)))).Put("hRy", Add(y0_3186, ((V)(1.5)))).Put("htilt", ((V)(3D))).V, ((V)("l"))), "to", ref _ic[1423], ((V)(170D)), NewObj(2).Put("hRx", x0_3185).Put("hRy", Add(y0_3186, ((V)(3D)))).V, ((V)("l"))), "to", ref _ic[1424], ((V)(170D)), NewObj(3).Put("hRx", Add(x0_3185, ((V)(3D)))).Put("hRy", Add(y0_3186, ((V)(1.5)))).Put("htilt", ((V)((-3D)))).V, ((V)("l"))), "to", ref _ic[1425], ((V)(170D)), NewObj(2).Put("hRx", x0_3185).Put("hRy", y0_3186).V, ((V)("l")));
i_3189++;
}
}
InvokeC(t_3183, "fx", ref _ic[1426], ((V)("steam")), ((V)("pawR")));
return InvokeC(t_3183, "back", ref _ic[1427], ((V)(300D)));
return default;
}, 1, "stir", false)).Put("season", Fn((V _self3191, int _argc3192, V t_3198, V _a3195, V _a3196, V _a3197, V[] _rest3193) => {
if (_self3191.IsNullish) _self3191 = GlobalV;
InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_3198, "to", ref _ic[1428], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(12D)), ((V)((-10D)))), NewObj(3).Put("armL", ((V)(44D))).Put("htilt", ((V)((-5D)))).Put("close", ((V)(0.3))).V), ((V)("io"))), "osc", ((V)(450D)), ((V)(3D)), NewObj(2).Put("hLy", ((V)((-12D)))).Put("hLx", ((V)(13D))).V, NewObj(2).Put("hLy", ((V)((-9D)))).Put("hLx", ((V)(11D))).V, ((V)("l"))), "fx", ref _ic[1429], ((V)("salt")), ((V)("pawL")), ((V)(3D))), "osc", ((V)(450D)), ((V)(3D)), NewObj(2).Put("hLy", ((V)((-12D)))).Put("hLx", ((V)(13D))).V, NewObj(2).Put("hLy", ((V)((-9D)))).Put("hLx", ((V)(11D))).V, ((V)("l"))), "fx", ref _ic[1430], ((V)("salt")), ((V)("pawL")), ((V)(3D)));
return InvokeC(t_3198, "back", ref _ic[1431], ((V)(400D)));
return default;
}, 1, "season", false)).Put("shake", Fn((V _self3199, int _argc3200, V t_3206, V _a3203, V _a3204, V _a3205, V[] _rest3201) => {
if (_self3199.IsNullish) _self3199 = GlobalV;
InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_3206, "to", ref _ic[1432], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-2D)))), NewObj(3).Put("armR", ((V)(44D))).Put("ly", ((V)(0.7))).Put("lx", ((V)(0.5))).V), ((V)("io"))), "osc", ((V)(600D)), ((V)(4D)), NewObj(2).Put("hRx", ((V)((-4D)))).Put("hRy", ((V)((-3D)))).V, NewObj(2).Put("hRx", ((V)(0D))).Put("hRy", ((V)((-1D)))).V, ((V)("l"))), "fx", ref _ic[1433], ((V)("steam")), ((V)("pawR"))), "osc", ((V)(600D)), ((V)(4D)), NewObj(2).Put("hRx", ((V)((-4D)))).Put("hRy", ((V)((-3D)))).V, NewObj(2).Put("hRx", ((V)(0D))).Put("hRy", ((V)((-1D)))).V, ((V)("l"))), "fx", ref _ic[1434], ((V)("steam")), ((V)("pawR")));
return InvokeC(t_3206, "back", ref _ic[1435], ((V)(350D)));
return default;
}, 1, "shake", false)).Put("flip", Fn((V _self3207, int _argc3208, V t_3214, V X_3215, V rec_3216, V _a3213, V[] _rest3209) => {
V B_3217 = default;
V Q_3218 = default;
V p0_3219 = default;
if (_self3207.IsNullish) _self3207 = GlobalV;
B_3217 = GetC(t_3214, "B", ref _ic[1436]);
Q_3218 = (GetC(B_3217, "sq", ref _ic[1437]) is var _t3220 && Truthy(_t3220) ? _t3220 : ((V)(0D)));
p0_3219 = (GetC(B_3217, "pitch", ref _ic[1438]) is var _t3221 && Truthy(_t3221) ? _t3221 : ((V)(0D)));
InvokeC(InvokeC(t_3214, "to", ref _ic[1439], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-1D)))), NewObj(2).Put("armR", ((V)(42D))).Put("lx", ((V)(0.5))).V), ((V)("io"))), "to", ref _ic[1440], ((V)(200D)), NewObj(2).Put("hRy", ((V)(2D))).Put("sq", Add(Q_3218, ((V)(0.04)))).V, ((V)("io")));
InvokeC(rec_3216, "push", ref _ic[1442], GetC(t_3214, "t", ref _ic[1441]));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3214, "to", ref _ic[1443], ((V)(160D)), NewObj(8).Put("armR", ((V)(66D))).Put("hRy", ((V)((-6D)))).Put("sq", ((V)((ToNum(Q_3218) - 0.04)))).Put("lx", ((V)(0.6))).Put("ly", ((V)((-0.9)))).Put("pitch", Add(p0_3219, ((V)(0.24)))).Put("wide", ((V)(0.7))).Put("open", ((V)(0.35))).V, ((V)("o"))), "to", ref _ic[1444], ((V)(520D)), NewObj(3).Put("armR", ((V)(48D))).Put("hRy", ((V)((-2D)))).Put("ly", ((V)((-1D)))).V, ((V)("io"))), "to", ref _ic[1445], ((V)(320D)), NewObj(2).Put("ly", ((V)(0.7))).Put("pitch", ((V)((ToNum(p0_3219) - 0.06)))).V, ((V)("i"))), "to", ref _ic[1446], ((V)(140D)), NewObj(2).Put("sq", Add(Q_3218, ((V)(0.05)))).Put("hRy", ((V)(1D))).V, ((V)("o"))), "to", ref _ic[1447], ((V)(260D)), NewObj(6).Put("sq", Q_3218).Put("sqz", ((V)(0.7))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("wide", ((V)(0D))).V, ((V)("o"))), "wait", ref _ic[1448], ((V)(400D)));
return InvokeC(t_3214, "back", ref _ic[1449], ((V)(450D)));
return default;
}, 3, "flip", false)).Put("taste", Fn((V _self3222, int _argc3223, V t_3229, V X_3230, V _a3227, V _a3228, V[] _rest3224) => {
V B_3231 = default;
if (_self3222.IsNullish) _self3222 = GlobalV;
B_3231 = GetC(t_3229, "B", ref _ic[1450]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3229, "to", ref _ic[1453], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), NewObj(4).Put("armR", ((V)(36D))).Put("ly", ((V)(0D))).Put("lx", ((V)(0D))).Put("pitch", Add((GetC(B_3231, "pitch", ref _ic[1452]) is var _t3232 && Truthy(_t3232) ? _t3232 : ((V)(0D))), ((V)(0.04)))).V), ((V)("io"))), "to", ref _ic[1454], ((V)(300D)), NewObj(2).Put("puff", ((V)(0.6))).Put("open", ((V)(0D))).V), "to", ref _ic[1455], ((V)(260D)), NewObj(3).Put("puff", ((V)(0D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.5))).V, ((V)("o"))), "fx", ref _ic[1456], ((V)("steam")), ((V)("pawR"))), "to", ref _ic[1457], ((V)(300D)), NewObj(3).Put("open", ((V)(0.25))).Put("close", ((V)(0.7))).Put("mw", ((V)(0.8))).V), "osc", ((V)(600D)), ((V)(3D)), NewObj(1).Put("open", ((V)(0.15))).V, NewObj(1).Put("open", ((V)(0D))).V, ((V)("l"))), "to", ref _ic[1458], ((V)(400D)), NewObj(6).Put("lx", ((V)(0.6))).Put("ly", ((V)((-0.6)))).Put("htilt", ((V)(7D))).Put("close", ((V)(0D))).Put("hRy", ((V)((-6D)))).Put("armR", ((V)(24D))).V, ((V)("io"))), "wait", ref _ic[1459], ((V)(500D))), "to", ref _ic[1460], ((V)(260D)), Call(o_10, V.Undef, NewObj(5).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("sqz", ((V)(0.7))).Put("open", ((V)(0.4))).Put("htilt", ((V)(0D))).V, GetC(X_3230, "cheer", ref _ic[1451])), ((V)("o")));
if (Truthy(GetC(X_3230, "cheerFx", ref _ic[1461]))) {
InvokeSpread(t_3229, "fx", new ArrBuilder().Spread(GetC(X_3230, "cheerFx", ref _ic[1462])).V);
} else {
InvokeC(t_3229, "fx", ref _ic[1463], ((V)("heart")), ((V)("head")));
}
InvokeC(t_3229, "wait", ref _ic[1464], ((V)(500D)));
return InvokeC(t_3229, "back", ref _ic[1465], ((V)(500D)));
return default;
}, 2, "taste", false)).Put("kiss", Fn((V _self3233, int _argc3234, V t_3240, V _a3237, V _a3238, V _a3239, V[] _rest3235) => {
if (_self3233.IsNullish) _self3233 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3240, "to", ref _ic[1466], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(7D)), ((V)((-14D)))), NewObj(6).Put("armR", ((V)(38D))).Put("puff", ((V)(0.3))).Put("mw", ((V)(0.4))).Put("close", ((V)(0.6))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).V), ((V)("io"))), "wait", ref _ic[1467], ((V)(200D))), "to", ref _ic[1468], ((V)(200D)), NewObj(10).Put("armR", ((V)(118D))).Put("hRx", ((V)(4D))).Put("hRy", ((V)((-6D)))).Put("open", ((V)(0.35))).Put("mw", ((V)(0.6))).Put("puff", ((V)(0D))).Put("sqz", ((V)(0.8))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("close", ((V)(0D))).V, ((V)("o"))), "fx", ref _ic[1469], ((V)("heart")), ((V)("head")), ((V)(2D))), "fx", ref _ic[1470], ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _ic[1471], ((V)(600D)));
return InvokeC(t_3240, "back", ref _ic[1472], ((V)(500D)));
return default;
}, 1, "kiss", false)).V;
SPOON_85 = ((V)("<path d=\"M-0.55 -3L0.55 -3L0.5 9.5L-0.5 9.5Z\" fill=\"#c98a52\" stroke=\"#8a5a2c\" stroke-width=\"0.3\"/><ellipse cx=\"0\" cy=\"12\" rx=\"2\" ry=\"2.8\" fill=\"#d9a066\" stroke=\"#8a5a2c\" stroke-width=\"0.35\"/><ellipse cx=\"-0.5\" cy=\"11.2\" rx=\"0.7\" ry=\"1.1\" fill=\"#f2c890\" opacity=\"0.8\"/>"));
PAN_86 = ((V)("<path d=\"M1 -0.9L7.5 -0.4L7.5 1.2L1 1.4Z\" fill=\"#3b2a24\" stroke=\"#1e1410\" stroke-width=\"0.3\"/><ellipse cx=\"13\" cy=\"1.6\" rx=\"7\" ry=\"3.6\" fill=\"#55556a\" stroke=\"#24242c\" stroke-width=\"0.45\"/><ellipse cx=\"13\" cy=\"1\" rx=\"6\" ry=\"2.8\" fill=\"#34343f\"/><path d=\"M7.6 0.4Q10 -0.8 13 -0.9\" stroke=\"#8a8a9a\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.7\"/>"));
facing_87 = Fn((V _arrowThis3248, int _argc3241, V I_3247, V _a3244, V _a3245, V _a3246, V[] _rest3242) => {
double s_3249 = 0;
s_3249 = ((ToNum(((GetC(I_3247, "lastP", ref _ic[1473]) is var _t3250 && !Truthy(_t3250) ? _t3250 : GetC(GetC(I_3247, "lastP", ref _ic[1474]), "spin", ref _ic[1475])) is var _t3251 && Truthy(_t3251) ? _t3251 : ((V)(0D)))) * System.Math.PI) / 180D);
return ((V)(H1338(((FdLibm.Cos(s_3249) + 0.15) / 0.4))));
return default;
}, 1, "", true);
win_88 = Fn((V _arrowThis3258, int _argc3252, V tl_1335, V a_1336, V b_1340, V e_1337, V[] _rest3253) => {
return ((V)(Min(H1338(((ToNum(tl_1335) - ToNum(a_1336)) / ToNum(e_1337))), H1338(((ToNum(b_1340) - ToNum(tl_1335)) / ToNum(e_1337))))));
}, 4, "", true);
PLY_93 = NewObj(0).V;
if (Truthy(GetC(R_8, "PRE", ref _ic[1476]))) {
Set(GetC(R_8, "PRE", ref _ic[1477]), "sand", NewObj(8).Put("n", ((V)(4D))).Put("sp", ((V)(12D))).Put("vy", ((V)((-16D)))).Put("g", ((V)(85D))).Put("life", ((V)(700D))).Put("r", Arr(((V)(0.5)), ((V)(0.95)))).Put("col", Arr(((V)("#e9cf94")), ((V)("#d8b874")), ((V)("#f3e2b0")))).Put("kind", ((V)("dot"))).V);
}
Set(ICON_45, "boot", Add(Add(Add(Call(pa_44, V.Undef, ((V)("M-2.6-4H1V0.6L4 1.4Q4.6 1.8 4.4 3.2H-2.6Z")), ((V)("#8a6a4a")), ((V)("#5a4028"))), Call(pa_44, V.Undef, ((V)("M-2.6 2.4H4.4")), V.Null, ((V)("#5a4028")), ((V)(0.5)))), Call(pa_44, V.Undef, ((V)("M-1.4-2.4L0.2-2.4M-1.4-1L0.2-1")), V.Null, ((V)("#d9c8a8")), ((V)(0.45)))), Call(ci_43, V.Undef, ((V)(3.6)), ((V)((-2.6))), ((V)(0.7)), ((V)("rgba(160,220,255,0.6)")), ((V)("#5ab4f0")))));
Set(ICON_45, "crab", Add(Add(Add(Add(Add(Call(pa_44, V.Undef, ((V)("M-3.4 0.6Q-3.4-2.6 0-2.6Q3.4-2.6 3.4 0.6Q3.4 2.4 0 2.4Q-3.4 2.4-3.4 0.6Z")), ((V)("#f2604a")), ((V)("#b8382a"))), Call(pa_44, V.Undef, ((V)("M-3.2-1Q-5-2.4-4.4-4M3.2-1Q5-2.4 4.4-4")), V.Null, ((V)("#b8382a")), ((V)(0.7)))), Call(ci_43, V.Undef, ((V)((-4.4))), ((V)((-4.2))), ((V)(0.9)), ((V)("#f2604a")), ((V)("#b8382a")))), Call(ci_43, V.Undef, ((V)(4.4)), ((V)((-4.2))), ((V)(0.9)), ((V)("#f2604a")), ((V)("#b8382a")))), Call(ci_43, V.Undef, ((V)((-1.1))), ((V)((-1.2))), ((V)(0.45)), ((V)("#2a1a10")))), Call(ci_43, V.Undef, ((V)(1.1)), ((V)((-1.2))), ((V)(0.45)), ((V)("#2a1a10")))));
okp_95 = Fn((V _arrowThis3266, int _argc3259, V p_3265, V _a3262, V _a3263, V _a3264, V[] _rest3260) => {
return ((p_3265 is var _t3267 && !Truthy(_t3267) ? _t3267 : (IsFiniteV(GetIdx(p_3265, 0D)) ? V.True : V.False)) is var _t3268 && !Truthy(_t3268) ? _t3268 : (IsFiniteV(GetIdx(p_3265, 1D)) ? V.True : V.False));
}, 1, "", true);
gnd_96 = FnTup((V _arrowThis3276, int _argc3269, V I_3275, V _a3272, V _a3273, V _a3274, V[] _rest3270) => {
V W_3277 = default;
V a_3278 = default;
V b_3279 = default;
Tup B_3280 = default;
W_3277 = (GetC(I_3275, "W", ref _ic[1478]) is var _t3281 && Truthy(_t3281) ? _t3281 : NewObj(0).V);
a_3278 = GetC(W_3277, "footL", ref _ic[1479]);
b_3279 = GetC(W_3277, "footR", ref _ic[1480]);
if (Truthy((Call(okp_95, V.Undef, a_3278) is var _t3282 && !Truthy(_t3282) ? _t3282 : Call(okp_95, V.Undef, b_3279)))) {
return new Tup(((V)((ToNum(Add(GetIdx(a_3278, 0D), GetIdx(b_3279, 0D))) / 2D))), ((V)((Max(ToNum(GetIdx(a_3278, 1D)), ToNum(GetIdx(b_3279, 1D))) + 2.5))));
}
B_3280 = (Truthy(Call(okp_95, V.Undef, GetC(W_3277, "belly", ref _ic[1481]))) ? Tup.Of(GetC(W_3277, "belly", ref _ic[1482])) : new Tup(((V)(50D)), ((V)(83D))));
return new Tup(B_3280.Get(0), Add(B_3280.Get(1), ((V)(13D))));
return default;
}, 1, "", true);
rside_97 = Fn((V _arrowThis3291, int _argc3283, V I_3289, V gx_3290, V _a3287, V _a3288, V[] _rest3284) => {
V s_3292 = default;
s_3292 = (GetC(I_3289, "W", ref _ic[1483]) is var _t3293 && !Truthy(_t3293) ? _t3293 : GetC(GetC(I_3289, "W", ref _ic[1484]), "sideR", ref _ic[1485]));
return (Truthy(Call(okp_95, V.Undef, s_3292)) ? ((V)(Max(ToNum(Add(gx_3290, ((V)(18D)))), ToNum(Add(GetIdx(s_3292, 0D), ((V)(6D))))))) : Add(gx_3290, ((V)(24D))));
return default;
}, 2, "", true);
cnt_98 = Fn((V _arrowThis3303, int _argc3294, V L_3300, V a_3301, V b_3302, V _a3299, V[] _rest3295) => {
return GetC(InvokeC((L_3300 is var _t3312 && Truthy(_t3312) ? _t3312 : Arr()), "filter", ref _ic[1486], Fn((V _arrowThis3311, int _argc3304, V x_3310, V _a3307, V _a3308, V _a3309, V[] _rest3305) => {
return ((Ge(x_3310, a_3301) && Le(x_3310, b_3302)) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[1487]);
}, 3, "", true);
lerp_99 = Fn((V _arrowThis3319, int _argc3313, V a_1690, V b_1691, V u_1692, V _a3318, V[] _rest3314) => {
return Add(a_1690, ((V)(((ToNum(b_1691) - ToNum(a_1690)) * ToNum(u_1692)))));
}, 3, "", true);
G_100 = Fn((V _arrowThis3332, int _argc3320, V x_3326, V y_3327, V r_3328, V s_3329, V[] _rest3321) => {
V body_3330 = default;
V op_3331 = default;
body_3330 = (_argc3320 > 4 ? _rest3321[0] : V.Undef);
op_3331 = (_argc3320 > 5 ? _rest3321[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(H692(ToNum(x_3326))).S(" ").N(H692(ToNum(y_3327))).S(")").S((Truthy(r_3328) ? JsStrBuf.Begin().S(" rotate(").N(H692(ToNum(r_3328))).S(")").End() : "")).S(((!s_3329.IsNullish && !SEqN(s_3329, 1D)) ? JsStrBuf.Begin().S(" scale(").N(H692(ToNum(s_3329))).S(")").End() : "")).S("\"").S(((!op_3331.IsNullish && LtN(op_3331, 0.99)) ? JsStrBuf.Begin().S(" opacity=\"").N(H692(Max(0D, ToNum(op_3331)))).S("\"").End() : "")).S(">").V(body_3330).S("</g>").End()));
}, 6, "", true);
SK0_102 = Call(o_10, V.Undef, NewObj(13).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("pitch", ((V)((-0.14)))).Put("ly", ((V)(0.7))).Put("lx", ((V)(0D))).Put("smile", ((V)(0.5))).Put("hap", ((V)(0.2))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).V, Call(both_13, V.Undef, ((V)(9D)), ((V)((-2D)))));
SKB_103 = NewObj(6).Put("scrub", Fn((V _self3333, int _argc3334, V t_3340, V _a3337, V _a3338, V _a3339, V[] _rest3335) => {
V B_3341 = default;
if (_self3333.IsNullish) _self3333 = GlobalV;
B_3341 = GetC(t_3340, "B", ref _ic[1488]);
InvokeC(t_3340, "to", ref _ic[1489], ((V)(220D)), NewObj(2).Put("sqz", ((V)(0.3))).Put("smile", ((V)(0.8))).V);
{
double i_3342 = 0;
i_3342 = 0D;
while (true) {
if (!((i_3342 < 6D))) break;
InvokeC(InvokeC(t_3340, "to", ref _ic[1498], ((V)(140D)), NewObj(4).Put("hLx", Add(GetC(B_3341, "hLx", ref _ic[1494]), ((V)(2.6)))).Put("hRx", ((V)((ToNum(GetC(B_3341, "hRx", ref _ic[1495])) - 2.6)))).Put("hLy", ((V)((ToNum(GetC(B_3341, "hLy", ref _ic[1496])) - 1.4)))).Put("hRy", Add(GetC(B_3341, "hRy", ref _ic[1497]), ((V)(1.4)))).V, ((V)("l"))), "to", ref _ic[1499], ((V)(140D)), NewObj(4).Put("hLx", ((V)((ToNum(GetC(B_3341, "hLx", ref _ic[1490])) - 0.6)))).Put("hRx", Add(GetC(B_3341, "hRx", ref _ic[1491]), ((V)(0.6)))).Put("hLy", Add(GetC(B_3341, "hLy", ref _ic[1492]), ((V)(1.4)))).Put("hRy", ((V)((ToNum(GetC(B_3341, "hRy", ref _ic[1493])) - 1.4)))).V, ((V)("l")));
if (((i_3342 % 2D) == 0D)) {
InvokeC(t_3340, "fx", ref _ic[1500], ((V)("foam")), ((V)((NumTruthy((i_3342 % 4D)) ? "pawL" : "pawR"))), ((V)(2D)));
}
i_3342++;
}
}
return InvokeC(t_3340, "back", ref _ic[1501], ((V)(300D)));
return default;
}, 1, "scrub", false)).Put("rinse", Fn((V _self3344, int _argc3345, V t_3351, V _a3348, V _a3349, V _a3350, V[] _rest3346) => {
V B_3352 = default;
if (_self3344.IsNullish) _self3344 = GlobalV;
B_3352 = GetC(t_3351, "B", ref _ic[1502]);
InvokeC(t_3351, "to", ref _ic[1505], ((V)(300D)), NewObj(5).Put("hLy", ((V)((ToNum(GetC(B_3352, "hLy", ref _ic[1503])) - 2D)))).Put("hRy", ((V)((ToNum(GetC(B_3352, "hRy", ref _ic[1504])) - 2D)))).Put("armL", ((V)(38D))).Put("armR", ((V)(38D))).Put("ly", ((V)(0.5))).V, ((V)("io")));
{
double i_3353 = 0;
i_3353 = 0D;
while (true) {
if (!((i_3353 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3351, "to", ref _ic[1510], ((V)(200D)), NewObj(2).Put("hLx", Add(GetC(B_3352, "hLx", ref _ic[1508]), ((V)(1.5)))).Put("hRx", Add(GetC(B_3352, "hRx", ref _ic[1509]), ((V)(1.5)))).V, ((V)("io"))), "fx", ref _ic[1511], ((V)("drop")), ((V)("pawL")), ((V)(3D))), "to", ref _ic[1512], ((V)(200D)), NewObj(2).Put("hLx", ((V)((ToNum(GetC(B_3352, "hLx", ref _ic[1506])) - 1.5)))).Put("hRx", ((V)((ToNum(GetC(B_3352, "hRx", ref _ic[1507])) - 1.5)))).V, ((V)("io"))), "fx", ref _ic[1513], ((V)("drop")), ((V)("pawR")), ((V)(3D)));
i_3353++;
}
}
return InvokeC(t_3351, "back", ref _ic[1514], ((V)(300D)));
return default;
}, 1, "rinse", false)).Put("splash", Fn((V _self3355, int _argc3356, V t_3362, V X_3363, V _a3360, V _a3361, V[] _rest3357) => {
V B_3364 = default;
if (_self3355.IsNullish) _self3355 = GlobalV;
B_3364 = GetC(t_3362, "B", ref _ic[1515]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(InvokeC(t_3362, "to", ref _ic[1520], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-13D)))), NewObj(5).Put("armL", ((V)(44D))).Put("armR", ((V)(44D))).Put("pitch", Add(GetC(B_3364, "pitch", ref _ic[1519]), ((V)(0.12)))).Put("ly", ((V)(0.2))).Put("close", ((V)(0.5))).V), ((V)("io"))), "to", ref _ic[1521], ((V)(110D)), NewObj(4).Put("close", ((V)(1D))).Put("sqz", ((V)(1D))).Put("open", ((V)(0.25))).Put("sq", ((V)((ToNum(GetC(B_3364, "sq", ref _ic[1518])) - 0.05)))).V, ((V)("o"))), "fx", ref _ic[1522], ((V)("splash")), ((V)("head")), ((V)(6D))), "osc", ((V)(560D)), ((V)(4D)), NewObj(2).Put("htilt", ((V)(7D))).Put("x", ((V)(0.4))).V, NewObj(2).Put("htilt", ((V)((-7D)))).Put("x", ((V)((-0.4)))).V, ((V)("l"))), "fx", ref _ic[1523], ((V)("drop")), ((V)("head")), ((V)(4D))), "to", ref _ic[1524], ((V)(220D)), Call(o_10, V.Undef, NewObj(9).Put("sqz", ((V)(0D))).Put("close", ((V)(0D))).Put("wide", ((V)(0.7))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.35))).Put("sq", GetC(B_3364, "sq", ref _ic[1516])).Put("htilt", ((V)(0D))).Put("x", ((V)(0D))).V, GetC(X_3363, "wash", ref _ic[1517])), ((V)("o"))), "wait", ref _ic[1525], ((V)(400D)));
return InvokeC(t_3362, "back", ref _ic[1526], ((V)(420D)));
return default;
}, 2, "splash", false)).Put("shake", Fn((V _self3365, int _argc3366, V t_3372, V _a3369, V _a3370, V _a3371, V[] _rest3367) => {
V B_3373 = default;
if (_self3365.IsNullish) _self3365 = GlobalV;
B_3373 = GetC(t_3372, "B", ref _ic[1527]);
InvokeC(InvokeC(Invoke(InvokeC(t_3372, "to", ref _ic[1534], ((V)(200D)), NewObj(4).Put("hLy", Add(GetC(B_3373, "hLy", ref _ic[1532]), ((V)(2D)))).Put("hRy", Add(GetC(B_3373, "hRy", ref _ic[1533]), ((V)(2D)))).Put("armL", ((V)(22D))).Put("armR", ((V)(22D))).V, ((V)("io"))), "osc", ((V)(720D)), ((V)(6D)), NewObj(4).Put("armL", ((V)(36D))).Put("armR", ((V)(12D))).Put("hLx", Add(GetC(B_3373, "hLx", ref _ic[1528]), ((V)(2D)))).Put("hRx", GetC(B_3373, "hRx", ref _ic[1529])).V, NewObj(4).Put("armL", ((V)(12D))).Put("armR", ((V)(36D))).Put("hLx", GetC(B_3373, "hLx", ref _ic[1530])).Put("hRx", ((V)((ToNum(GetC(B_3373, "hRx", ref _ic[1531])) - 2D)))).V, ((V)("l"))), "fx", ref _ic[1535], ((V)("drop")), ((V)("pawL")), ((V)(3D))), "fx", ref _ic[1536], ((V)("drop")), ((V)("pawR")), ((V)(3D)));
return InvokeC(t_3372, "back", ref _ic[1537], ((V)(300D)));
return default;
}, 1, "shake", false)).Put("mirror", Fn((V _self3374, int _argc3375, V t_3381, V _a3378, V _a3379, V _a3380, V[] _rest3376) => {
V B_3382 = default;
if (_self3374.IsNullish) _self3374 = GlobalV;
B_3382 = GetC(t_3381, "B", ref _ic[1538]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3381, "to", ref _ic[1540], ((V)(420D)), NewObj(5).Put("pitch", Add(GetC(B_3382, "pitch", ref _ic[1539]), ((V)(0.22)))).Put("ly", ((V)((-0.5)))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).Put("htilt", ((V)(4D))).V, ((V)("io"))), "wait", ref _ic[1541], ((V)(350D))), "to", ref _ic[1542], ((V)(150D)), NewObj(2).Put("winkR", ((V)(1D))).Put("sqz", ((V)(0.3))).V, ((V)("o"))), "fx", ref _ic[1543], ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _ic[1544], ((V)(380D))), "to", ref _ic[1545], ((V)(200D)), NewObj(2).Put("winkR", ((V)(0D))).Put("sqz", ((V)(0D))).V), "e", ref _ic[1546], ((V)("blink"))), "wait", ref _ic[1547], ((V)(200D)));
return InvokeC(t_3381, "back", ref _ic[1548], ((V)(420D)));
return default;
}, 1, "mirror", false)).Put("dry", Fn((V _self3383, int _argc3384, V t_3390, V _a3387, V _a3388, V _a3389, V[] _rest3385) => {
V B_3391 = default;
if (_self3383.IsNullish) _self3383 = GlobalV;
B_3391 = GetC(t_3390, "B", ref _ic[1549]);
InvokeC(Invoke(InvokeC(t_3390, "to", ref _ic[1551], ((V)(320D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)(5D))), NewObj(4).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("ly", ((V)(0.8))).Put("pitch", ((V)((ToNum(GetC(B_3391, "pitch", ref _ic[1550])) - 0.04)))).V), ((V)("io"))), "osc", ((V)(1100D)), ((V)(5D)), NewObj(2).Put("hLy", ((V)(8D))).Put("hRy", ((V)(2D))).V, NewObj(2).Put("hLy", ((V)(2D))).Put("hRy", ((V)(8D))).V, ((V)("o"))), "to", ref _ic[1552], ((V)(200D)), NewObj(2).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V);
return InvokeC(t_3390, "back", ref _ic[1553], ((V)(380D)));
return default;
}, 1, "dry", false)).V;
BR0_104 = Call(o_10, V.Undef, NewObj(16).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("pitch", ((V)((-0.04)))).Put("ly", ((V)(0.2))).Put("lx", ((V)(0D))).Put("armR", ((V)(36D))).Put("armL", ((V)(16D))).Put("open", ((V)(0.28))).Put("mw", ((V)(1.35))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.2))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("puff", ((V)(0D))).V, Call(hand_12, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(5D)), ((V)(3D))));
BRB_105 = NewObj(5).Put("brush", Fn((V _self3392, int _argc3393, V t_3399, V _a3396, V _a3397, V _a3398, V[] _rest3394) => {
V B_3400 = default;
if (_self3392.IsNullish) _self3392 = GlobalV;
B_3400 = GetC(t_3399, "B", ref _ic[1554]);
InvokeC(t_3399, "to", ref _ic[1555], ((V)(160D)), NewObj(1).Put("sqz", ((V)(0.25))).V);
{
double i_3401 = 0;
i_3401 = 0D;
while (true) {
if (!((i_3401 < 9D))) break;
InvokeC(InvokeC(t_3399, "to", ref _ic[1558], ((V)(110D)), NewObj(2).Put("hRx", ((V)((ToNum(GetC(B_3400, "hRx", ref _ic[1557])) - 2.4)))).Put("htilt", ((V)(2.5))).V, ((V)("l"))), "to", ref _ic[1559], ((V)(110D)), NewObj(2).Put("hRx", Add(GetC(B_3400, "hRx", ref _ic[1556]), ((V)(2.4)))).Put("htilt", ((V)((-2.5)))).V, ((V)("l")));
if (((i_3401 % 3D) == 1D)) {
InvokeC(t_3399, "fx", ref _ic[1560], ((V)("foam")), ((V)("mouth")), ((V)(1D)));
}
i_3401++;
}
}
return InvokeC(t_3399, "back", ref _ic[1561], ((V)(260D)));
return default;
}, 1, "brush", false)).Put("side", Fn((V _self3403, int _argc3404, V t_3410, V _a3407, V _a3408, V _a3409, V[] _rest3405) => {
V B_3411 = default;
if (_self3403.IsNullish) _self3403 = GlobalV;
B_3411 = GetC(t_3410, "B", ref _ic[1562]);
InvokeC(t_3410, "to", ref _ic[1566], ((V)(300D)), NewObj(6).Put("lx", ((V)((-0.6)))).Put("htilt", ((V)((-7D)))).Put("armR", Add(GetC(B_3411, "armR", ref _ic[1563]), ((V)(8D)))).Put("hRy", ((V)((ToNum(GetC(B_3411, "hRy", ref _ic[1564])) - 1D)))).Put("hRx", Add(GetC(B_3411, "hRx", ref _ic[1565]), ((V)(2D)))).Put("mw", ((V)(1.1))).V, ((V)("io")));
{
double i_3412 = 0;
i_3412 = 0D;
while (true) {
if (!((i_3412 < 7D))) break;
InvokeC(InvokeC(t_3410, "to", ref _ic[1569], ((V)(110D)), NewObj(1).Put("hRy", ((V)((ToNum(GetC(B_3411, "hRy", ref _ic[1568])) - 3.4)))).V, ((V)("l"))), "to", ref _ic[1570], ((V)(110D)), NewObj(1).Put("hRy", ((V)((ToNum(GetC(B_3411, "hRy", ref _ic[1567])) - 0.4)))).V, ((V)("l")));
i_3412++;
}
}
InvokeC(t_3410, "fx", ref _ic[1571], ((V)("foam")), ((V)("mouth")), ((V)(2D)));
return InvokeC(t_3410, "back", ref _ic[1572], ((V)(300D)));
return default;
}, 1, "side", false)).Put("gargle", Fn((V _self3414, int _argc3415, V t_3421, V _a3418, V _a3419, V _a3420, V[] _rest3416) => {
V B_3422 = default;
if (_self3414.IsNullish) _self3414 = GlobalV;
B_3422 = GetC(t_3421, "B", ref _ic[1573]);
InvokeC(InvokeC(Invoke(InvokeC(t_3421, "to", ref _ic[1577], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(1D))), NewObj(6).Put("armR", ((V)(16D))).Put("pitch", Add(GetC(B_3422, "pitch", ref _ic[1576]), ((V)(0.34)))).Put("ly", ((V)((-0.8)))).Put("open", ((V)(0.38))).Put("mw", ((V)(0.7))).Put("close", ((V)(0.6))).V), ((V)("io"))), "osc", ((V)(1000D)), ((V)(9D)), NewObj(2).Put("sq", Add(GetC(B_3422, "sq", ref _ic[1574]), ((V)(0.025)))).Put("puff", ((V)(0.5))).V, NewObj(2).Put("sq", GetC(B_3422, "sq", ref _ic[1575])).Put("puff", ((V)(0.2))).V, ((V)("l"))), "fx", ref _ic[1578], ((V)("bubble")), ((V)("mouth")), ((V)(3D))), "to", ref _ic[1579], ((V)(200D)), NewObj(2).Put("puff", ((V)(0.7))).Put("open", ((V)(0D))).V);
return t_3421;
return default;
}, 1, "gargle", false)).Put("spit", Fn((V _self3423, int _argc3424, V t_3430, V _a3427, V _a3428, V _a3429, V[] _rest3425) => {
V B_3431 = default;
if (_self3423.IsNullish) _self3423 = GlobalV;
B_3431 = GetC(t_3430, "B", ref _ic[1580]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3430, "to", ref _ic[1584], ((V)(320D)), NewObj(5).Put("pitch", ((V)((ToNum(GetC(B_3431, "pitch", ref _ic[1583])) - 0.3)))).Put("ly", ((V)(0.9))).Put("puff", ((V)(0.9))).Put("open", ((V)(0D))).Put("close", ((V)(0.3))).V, ((V)("io"))), "to", ref _ic[1585], ((V)(120D)), NewObj(4).Put("puff", ((V)(0D))).Put("open", ((V)(0.5))).Put("mw", ((V)(0.45))).Put("sq", Add(GetC(B_3431, "sq", ref _ic[1582]), ((V)(0.04)))).V, ((V)("o"))), "fx", ref _ic[1586], ((V)("drop")), ((V)("mouth")), ((V)(5D))), "wait", ref _ic[1587], ((V)(260D))), "to", ref _ic[1588], ((V)(200D)), NewObj(2).Put("open", ((V)(0.1))).Put("sq", GetC(B_3431, "sq", ref _ic[1581])).V);
return InvokeC(t_3430, "back", ref _ic[1589], ((V)(380D)));
return default;
}, 1, "spit", false)).Put("grin", Fn((V _self3432, int _argc3433, V t_3439, V X_3440, V _a3437, V _a3438, V[] _rest3434) => {
V B_3441 = default;
if (_self3432.IsNullish) _self3432 = GlobalV;
B_3441 = GetC(t_3439, "B", ref _ic[1590]);
InvokeC(InvokeC(InvokeC(t_3439, "to", ref _ic[1593], ((V)(300D)), Call(o_10, V.Undef, NewObj(7).Put("smile", ((V)(1D))).Put("hap", ((V)(0.7))).Put("open", ((V)(0.3))).Put("mw", ((V)(1.55))).Put("wide", ((V)(0.4))).Put("pitch", Add(GetC(B_3441, "pitch", ref _ic[1591]), ((V)(0.06)))).Put("ly", ((V)(0D))).V, GetC(X_3440, "cheer", ref _ic[1592])), ((V)("o"))), "fx", ref _ic[1594], ((V)("spark")), ((V)("mouth")), ((V)(4D))), "wait", ref _ic[1595], ((V)(900D)));
return InvokeC(t_3439, "back", ref _ic[1596], ((V)(420D)));
return default;
}, 2, "grin", false)).V;
DNB_107 = NewObj(6).Put("bite", Fn((V _self3442, int _argc3443, V t_3449, V X_3450, V rec_3451, V _a3448, V[] _rest3444) => {
V B_3452 = default;
V p0_3453 = default;
V Q_3454 = default;
V md_3455 = default;
if (_self3442.IsNullish) _self3442 = GlobalV;
B_3452 = GetC(t_3449, "B", ref _ic[1597]);
p0_3453 = (GetC(B_3452, "pitch", ref _ic[1598]) is var _t3456 && Truthy(_t3456) ? _t3456 : ((V)(0D)));
Q_3454 = (GetC(B_3452, "sq", ref _ic[1599]) is var _t3457 && Truthy(_t3457) ? _t3457 : ((V)(0D)));
md_3455 = GetC(X_3450, "_dm", ref _ic[1600]);
if (SEqS(md_3455, "lap")) {
InvokeC(t_3449, "to", ref _ic[1601], ((V)(340D)), NewObj(4).Put("pitch", ((V)((ToNum(p0_3453) - 0.24)))).Put("ly", ((V)(0.7))).Put("open", ((V)(0.3))).Put("sq", Add(Q_3454, ((V)(0.03)))).V, ((V)("io")));
} else {
if (SEqS(md_3455, "two")) {
InvokeC(t_3449, "to", ref _ic[1602], ((V)(340D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(9D)), ((V)((-12D)))), NewObj(5).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("open", ((V)(0.35))).Put("pitch", Add(p0_3453, ((V)(0.02)))).Put("ly", ((V)(0D))).V), ((V)("io")));
} else {
InvokeC(t_3449, "to", ref _ic[1603], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-13D)))), NewObj(4).Put("armR", ((V)(34D))).Put("open", ((V)(0.35))).Put("pitch", Add(p0_3453, ((V)(0.02)))).Put("ly", ((V)(0D))).V), ((V)("io")));
}
}
InvokeC(t_3449, "to", ref _ic[1604], ((V)(120D)), NewObj(3).Put("open", ((V)(0D))).Put("puff", ((V)(0.55))).Put("sq", Add(Q_3454, ((V)(0.02)))).V, ((V)("o")));
InvokeC(Set(rec_3451, "bite", (GetC(rec_3451, "bite", ref _ic[1606]) is var _t3458 && Truthy(_t3458) ? _t3458 : Arr())), "push", ref _ic[1607], GetC(t_3449, "t", ref _ic[1605]));
Invoke(InvokeC(t_3449, "fx", ref _ic[1608], ((V)("crumb")), ((V)("mouth")), ((V)(3D))), "osc", ((V)(900D)), ((V)(5D)), NewObj(2).Put("puff", ((V)(0.6))).Put("open", ((V)(0.12))).V, NewObj(2).Put("puff", ((V)(0.2))).Put("open", ((V)(0D))).V, ((V)("l")));
return InvokeC(t_3449, "back", ref _ic[1609], ((V)(320D)));
return default;
}, 3, "bite", false)).Put("chew", Fn((V _self3459, int _argc3460, V t_3466, V _a3463, V _a3464, V _a3465, V[] _rest3461) => {
if (_self3459.IsNullish) _self3459 = GlobalV;
InvokeC(BEAT_16, "hum", ref _ic[1610], t_3466);
return t_3466;
return default;
}, 1, "chew", false)).Put("sip", Fn((V _self3467, int _argc3468, V t_3474, V _a3471, V _a3472, V _a3473, V[] _rest3469) => {
V B_3475 = default;
if (_self3467.IsNullish) _self3467 = GlobalV;
B_3475 = GetC(t_3474, "B", ref _ic[1611]);
InvokeC(InvokeC(Invoke(InvokeC(t_3474, "to", ref _ic[1613], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(9D)), ((V)((-13D)))), NewObj(3).Put("armL", ((V)(34D))).Put("pitch", Add(GetC(B_3475, "pitch", ref _ic[1612]), ((V)(0.12)))).Put("ly", ((V)((-0.2)))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), NewObj(2).Put("puff", ((V)(0.3))).Put("close", ((V)(0.5))).V, NewObj(2).Put("puff", ((V)(0D))).Put("close", ((V)(0.3))).V, ((V)("l"))), "to", ref _ic[1614], ((V)(240D)), NewObj(4).Put("close", ((V)(0D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.6))).V, ((V)("o"))), "wait", ref _ic[1615], ((V)(300D)));
return InvokeC(t_3474, "back", ref _ic[1616], ((V)(380D)));
return default;
}, 1, "sip", false)).Put("crumbs", Fn((V _self3476, int _argc3477, V t_3483, V _a3480, V _a3481, V _a3482, V[] _rest3478) => {
V B_3484 = default;
if (_self3476.IsNullish) _self3476 = GlobalV;
B_3484 = GetC(t_3483, "B", ref _ic[1617]);
InvokeC(Invoke(InvokeC(t_3483, "to", ref _ic[1619], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(7D))), NewObj(3).Put("armL", ((V)(10D))).Put("ly", ((V)(0.8))).Put("pitch", ((V)((ToNum(GetC(B_3484, "pitch", ref _ic[1618])) - 0.08)))).V), ((V)("io"))), "osc", ((V)(800D)), ((V)(4D)), NewObj(1).Put("hLx", ((V)(9D))).V, NewObj(1).Put("hLx", ((V)(4D))).V, ((V)("l"))), "fx", ref _ic[1620], ((V)("crumb")), ((V)("belly")), ((V)(4D)));
return InvokeC(t_3483, "back", ref _ic[1621], ((V)(320D)));
return default;
}, 1, "crumbs", false)).Put("lick", Fn((V _self3485, int _argc3486, V t_3492, V _a3489, V _a3490, V _a3491, V[] _rest3487) => {
if (_self3485.IsNullish) _self3485 = GlobalV;
InvokeC(Invoke(InvokeC(t_3492, "to", ref _ic[1622], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)((-12D)))), NewObj(2).Put("armL", ((V)(32D))).Put("close", ((V)(0.5))).V), ((V)("io"))), "osc", ((V)(1100D)), ((V)(5D)), NewObj(1).Put("tongue", ((V)(0.6))).V, NewObj(1).Put("tongue", ((V)(0.1))).V, ((V)("s"))), "to", ref _ic[1623], ((V)(160D)), NewObj(1).Put("tongue", ((V)(0D))).V);
return InvokeC(t_3492, "back", ref _ic[1624], ((V)(380D)));
return default;
}, 1, "lick", false)).Put("yum", Fn((V _self3493, int _argc3494, V t_3500, V X_3501, V _a3498, V _a3499, V[] _rest3495) => {
if (_self3493.IsNullish) _self3493 = GlobalV;
InvokeC(BEAT_16, "belly", ref _ic[1625], t_3500, ((V)((-1D))));
InvokeC(InvokeC(InvokeC(t_3500, "to", ref _ic[1627], ((V)(240D)), Call(o_10, V.Undef, NewObj(3).Put("smile", ((V)(1D))).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.6))).V, GetC(X_3501, "cheer", ref _ic[1626])), ((V)("o"))), "fx", ref _ic[1628], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _ic[1629], ((V)(400D)));
return InvokeC(t_3500, "back", ref _ic[1630], ((V)(400D)));
return default;
}, 2, "yum", false)).V;
SF0_109 = NewObj(17).Put("sq", ((V)(0.08))).Put("lift", ((V)((-1.2)))).Put("pitch", ((V)(0.04))).Put("armL", ((V)(82D))).Put("armR", ((V)(82D))).Put("hLx", ((V)((-9D)))).Put("hRx", ((V)(9D))).Put("hLy", ((V)((-1D)))).Put("hRy", ((V)((-1D)))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("x", ((V)(0D))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.4))).Put("wide", ((V)(0.2))).V;
SFB_110 = NewObj(6).Put("wobble", Fn((V _self3502, int _argc3503, V t_3509, V _a3506, V _a3507, V _a3508, V[] _rest3504) => {
V B_3510 = default;
if (_self3502.IsNullish) _self3502 = GlobalV;
B_3510 = GetC(t_3509, "B", ref _ic[1631]);
Invoke(InvokeC(t_3509, "to", ref _ic[1632], ((V)(160D)), NewObj(1).Put("wide", ((V)(0.6))).V), "osc", ((V)(1600D)), ((V)(3D)), NewObj(4).Put("tilt", ((V)(7D))).Put("armL", ((V)(98D))).Put("armR", ((V)(58D))).Put("x", ((V)(0.8))).V, NewObj(4).Put("tilt", ((V)((-7D)))).Put("armL", ((V)(58D))).Put("armR", ((V)(98D))).Put("x", ((V)((-0.8)))).V, ((V)("s")));
return InvokeC(t_3509, "back", ref _ic[1633], ((V)(400D)));
return default;
}, 1, "wobble", false)).Put("crouch", Fn((V _self3511, int _argc3512, V t_3518, V _a3515, V _a3516, V _a3517, V[] _rest3513) => {
V B_3519 = default;
if (_self3511.IsNullish) _self3511 = GlobalV;
B_3519 = GetC(t_3518, "B", ref _ic[1634]);
InvokeC(InvokeC(InvokeC(t_3518, "to", ref _ic[1640], ((V)(400D)), NewObj(8).Put("sq", Add(GetC(B_3519, "sq", ref _ic[1637]), ((V)(0.1)))).Put("lift", ((V)((ToNum(GetC(B_3519, "lift", ref _ic[1638])) - 1.6)))).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).Put("hLy", ((V)(2D))).Put("hRy", ((V)(2D))).Put("pitch", ((V)((ToNum(GetC(B_3519, "pitch", ref _ic[1639])) - 0.08)))).Put("sqz", ((V)(0.3))).V, ((V)("io"))), "wait", ref _ic[1641], ((V)(600D))), "to", ref _ic[1642], ((V)(300D)), NewObj(4).Put("sq", ((V)((ToNum(GetC(B_3519, "sq", ref _ic[1635])) - 0.06)))).Put("lift", Add(GetC(B_3519, "lift", ref _ic[1636]), ((V)(1.5)))).Put("sqz", ((V)(0D))).Put("open", ((V)(0.4))).V, ((V)("o")));
return InvokeC(t_3518, "back", ref _ic[1643], ((V)(400D)));
return default;
}, 1, "crouch", false)).Put("carve", Fn((V _self3520, int _argc3521, V t_3527, V _a3524, V _a3525, V _a3526, V[] _rest3522) => {
if (_self3520.IsNullish) _self3520 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3527, "to", ref _ic[1644], ((V)(500D)), NewObj(6).Put("tilt", ((V)(9D))).Put("lean", ((V)(1.4))).Put("armL", ((V)(110D))).Put("armR", ((V)(40D))).Put("htilt", ((V)((-6D)))).Put("smile", ((V)(1D))).V, ((V)("s"))), "fx", ref _ic[1645], ((V)("gust")), ((V)("head"))), "wait", ref _ic[1646], ((V)(700D))), "to", ref _ic[1647], ((V)(600D)), NewObj(5).Put("tilt", ((V)((-9D)))).Put("lean", ((V)((-1.4)))).Put("armL", ((V)(40D))).Put("armR", ((V)(110D))).Put("htilt", ((V)(6D))).V, ((V)("s"))), "fx", ref _ic[1648], ((V)("splash")), ((V)("belly")), ((V)(4D))), "wait", ref _ic[1649], ((V)(500D)));
return InvokeC(t_3527, "back", ref _ic[1650], ((V)(500D)));
return default;
}, 1, "carve", false)).Put("bump", Fn((V _self3528, int _argc3529, V t_3535, V _a3532, V _a3533, V _a3534, V[] _rest3530) => {
V B_3536 = default;
if (_self3528.IsNullish) _self3528 = GlobalV;
B_3536 = GetC(t_3535, "B", ref _ic[1651]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3535, "to", ref _ic[1659], ((V)(200D)), NewObj(2).Put("sq", Add(GetC(B_3536, "sq", ref _ic[1657]), ((V)(0.08)))).Put("lift", ((V)((ToNum(GetC(B_3536, "lift", ref _ic[1658])) - 1D)))).V, ((V)("i"))), "to", ref _ic[1660], ((V)(260D)), NewObj(6).Put("sq", ((V)((ToNum(GetC(B_3536, "sq", ref _ic[1655])) - 0.08)))).Put("lift", Add(GetC(B_3536, "lift", ref _ic[1656]), ((V)(5D)))).Put("armL", ((V)(110D))).Put("armR", ((V)(110D))).Put("open", ((V)(0.4))).Put("hap", ((V)(1D))).V, ((V)("o"))), "fx", ref _ic[1661], ((V)("splash")), ((V)("belly")), ((V)(6D))), "to", ref _ic[1662], ((V)(260D)), NewObj(2).Put("sq", Add(GetC(B_3536, "sq", ref _ic[1653]), ((V)(0.1)))).Put("lift", GetC(B_3536, "lift", ref _ic[1654])).V, ((V)("i"))), "to", ref _ic[1663], ((V)(200D)), NewObj(1).Put("sq", GetC(B_3536, "sq", ref _ic[1652])).V, ((V)("io")));
return InvokeC(t_3535, "back", ref _ic[1664], ((V)(300D)));
return default;
}, 1, "bump", false)).Put("hang10", Fn((V _self3537, int _argc3538, V t_3544, V X_3545, V _a3542, V _a3543, V[] _rest3539) => {
if (_self3537.IsNullish) _self3537 = GlobalV;
InvokeC(t_3544, "to", ref _ic[1666], ((V)(320D)), Call(o_10, V.Undef, NewObj(6).Put("armR", ((V)(158D))).Put("hRy", ((V)((-6D)))).Put("open", ((V)(0.5))).Put("mw", ((V)(0.7))).Put("hap", ((V)(1D))).Put("wide", ((V)(0.4))).V, GetC(X_3545, "cheer", ref _ic[1665])), ((V)("o")));
if (Truthy(GetC(X_3545, "cheerFx", ref _ic[1667]))) {
InvokeSpread(t_3544, "fx", new ArrBuilder().Spread(GetC(X_3545, "cheerFx", ref _ic[1668])).V);
} else {
InvokeC(t_3544, "fx", ref _ic[1669], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
Invoke(t_3544, "osc", ((V)(1000D)), ((V)(3D)), NewObj(1).Put("armR", ((V)(140D))).V, NewObj(1).Put("armR", ((V)(165D))).V, ((V)("io")));
return InvokeC(t_3544, "back", ref _ic[1670], ((V)(420D)));
return default;
}, 2, "hang10", false)).Put("wipe", Fn((V _self3546, int _argc3547, V t_3553, V _a3550, V _a3551, V _a3552, V[] _rest3548) => {
if (_self3546.IsNullish) _self3546 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_3553, "to", ref _ic[1671], ((V)(150D)), NewObj(5).Put("wide", ((V)(1D))).Put("open", ((V)(0.6))).Put("mw", ((V)(0.5))).Put("tilt", ((V)(12D))).Put("x", ((V)(1.5))).V, ((V)("o"))), "osc", ((V)(900D)), ((V)(6D)), NewObj(2).Put("armL", ((V)(150D))).Put("armR", ((V)(30D))).V, NewObj(2).Put("armL", ((V)(30D))).Put("armR", ((V)(150D))).V, ((V)("l"))), "to", ref _ic[1672], ((V)(300D)), NewObj(2).Put("tilt", ((V)((-4D)))).Put("x", ((V)((-0.5)))).V), "to", ref _ic[1673], ((V)(300D)), NewObj(3).Put("tilt", ((V)(0D))).Put("x", ((V)(0D))).Put("wide", ((V)(0.3))).V), "fx", ref _ic[1674], ((V)("sweat")), ((V)("head"))), "to", ref _ic[1675], ((V)(300D)), NewObj(4).Put("sqz", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, ((V)("o")));
return InvokeC(t_3553, "back", ref _ic[1676], ((V)(420D)));
return default;
}, 1, "wipe", false)).V;
FS0_111 = Call(o_10, V.Undef, NewObj(11).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("pitch", ((V)(0.02))).Put("armL", ((V)(24D))).Put("armR", ((V)(30D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("smile", ((V)(0.6))).Put("hap", ((V)(0.2))).V, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-4D)))), Call(hand_12, V.Undef, ((V)((-1D))), ((V)(9D)), ((V)((-2D)))));
FB_112 = NewObj(4).Put("cast", Fn((V _self3554, int _argc3555, V t_3561, V X_3562, V rec_3563, V _a3560, V[] _rest3556) => {
V B_3564 = default;
V a_3565 = default;
V f_3566 = default;
if (_self3554.IsNullish) _self3554 = GlobalV;
B_3564 = GetC(t_3561, "B", ref _ic[1677]);
InvokeC(t_3561, "to", ref _ic[1678], ((V)(160D)), NewObj(2).Put("sqz", ((V)(0.3))).Put("ly", ((V)((-0.2)))).V);
a_3565 = GetC(t_3561, "t", ref _ic[1679]);
InvokeC(t_3561, "to", ref _ic[1681], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-10D)))), NewObj(5).Put("armR", ((V)(128D))).Put("armL", ((V)(60D))).Put("lean", ((V)((-1D)))).Put("tilt", ((V)((-4D)))).Put("pitch", Add(GetC(B_3564, "pitch", ref _ic[1680]), ((V)(0.1)))).V), ((V)("io")));
f_3566 = GetC(t_3561, "t", ref _ic[1682]);
InvokeC(t_3561, "to", ref _ic[1684], ((V)(180D)), NewObj(8).Put("armR", ((V)(44D))).Put("hRy", ((V)((-5D)))).Put("armL", ((V)(32D))).Put("lean", ((V)(1.2))).Put("tilt", ((V)(3D))).Put("sqz", ((V)(0D))).Put("open", ((V)(0.35))).Put("pitch", ((V)((ToNum(GetC(B_3564, "pitch", ref _ic[1683])) - 0.04)))).V, ((V)("o")));
InvokeC(Set(rec_3563, "cast", (GetC(rec_3563, "cast", ref _ic[1685]) is var _t3567 && Truthy(_t3567) ? _t3567 : Arr())), "push", ref _ic[1686], Arr(a_3565, f_3566));
InvokeC(InvokeC(t_3561, "to", ref _ic[1687], ((V)(420D)), NewObj(3).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("open", ((V)(0D))).V, ((V)("io"))), "wait", ref _ic[1688], ((V)(400D)));
return InvokeC(t_3561, "back", ref _ic[1689], ((V)(400D)));
return default;
}, 3, "cast", false)).Put("nibble", Fn((V _self3568, int _argc3569, V t_3575, V X_3576, V rec_3577, V _a3574, V[] _rest3570) => {
V B_3578 = default;
if (_self3568.IsNullish) _self3568 = GlobalV;
B_3578 = GetC(t_3575, "B", ref _ic[1690]);
InvokeC(t_3575, "to", ref _ic[1692], ((V)(200D)), NewObj(6).Put("wide", ((V)(0.8))).Put("pitch", ((V)((ToNum(GetC(B_3578, "pitch", ref _ic[1691])) - 0.1)))).Put("ly", ((V)(0.7))).Put("lean", ((V)(0.6))).Put("earL", ((V)((-8D)))).Put("earR", ((V)((-8D)))).V, ((V)("o")));
InvokeC(Set(rec_3577, "nib", (GetC(rec_3577, "nib", ref _ic[1694]) is var _t3579 && Truthy(_t3579) ? _t3579 : Arr())), "push", ref _ic[1695], GetC(t_3575, "t", ref _ic[1693]));
InvokeC(Invoke(t_3575, "osc", ((V)(700D)), ((V)(2D)), NewObj(1).Put("hRy", Add(GetC(B_3578, "hRy", ref _ic[1696]), ((V)(1.5)))).V, NewObj(1).Put("hRy", GetC(B_3578, "hRy", ref _ic[1697])).V, ((V)("l"))), "wait", ref _ic[1698], ((V)(400D)));
return InvokeC(t_3575, "back", ref _ic[1699], ((V)(380D)));
return default;
}, 3, "nibble", false)).Put("reel", Fn((V _self3580, int _argc3581, V t_3587, V X_3588, V rec_3589, V _a3586, V[] _rest3582) => {
V B_3590 = default;
V a_3591 = default;
if (_self3580.IsNullish) _self3580 = GlobalV;
B_3590 = GetC(t_3587, "B", ref _ic[1700]);
a_3591 = GetC(t_3587, "t", ref _ic[1701]);
InvokeC(t_3587, "to", ref _ic[1703], ((V)(150D)), NewObj(7).Put("armR", ((V)(66D))).Put("hRy", ((V)((ToNum(GetC(B_3590, "hRy", ref _ic[1702])) - 4D)))).Put("lean", ((V)((-1D)))).Put("tilt", ((V)((-3D)))).Put("wide", ((V)(1D))).Put("open", ((V)(0.5))).Put("mw", ((V)(0.5))).V, ((V)("o")));
{
double i_3592 = 0;
i_3592 = 0D;
while (true) {
if (!((i_3592 < 6D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3587, "to", ref _ic[1712], ((V)(140D)), NewObj(3).Put("hLx", Add(GetC(B_3590, "hLx", ref _ic[1710]), ((V)(2D)))).Put("hLy", ((V)((ToNum(GetC(B_3590, "hLy", ref _ic[1711])) - 2D)))).Put("tilt", ((V)((-4D)))).V, ((V)("l"))), "to", ref _ic[1713], ((V)(140D)), NewObj(2).Put("hLx", GetC(B_3590, "hLx", ref _ic[1708])).Put("hLy", ((V)((ToNum(GetC(B_3590, "hLy", ref _ic[1709])) - 4D)))).V, ((V)("l"))), "to", ref _ic[1714], ((V)(140D)), NewObj(3).Put("hLx", ((V)((ToNum(GetC(B_3590, "hLx", ref _ic[1706])) - 2D)))).Put("hLy", ((V)((ToNum(GetC(B_3590, "hLy", ref _ic[1707])) - 2D)))).Put("tilt", ((V)((-2D)))).V, ((V)("l"))), "to", ref _ic[1715], ((V)(140D)), NewObj(2).Put("hLx", GetC(B_3590, "hLx", ref _ic[1704])).Put("hLy", GetC(B_3590, "hLy", ref _ic[1705])).V, ((V)("l")));
i_3592++;
}
}
InvokeC(t_3587, "fx", ref _ic[1716], ((V)("sweat")), ((V)("head")));
InvokeC(Set(rec_3589, "reel", (GetC(rec_3589, "reel", ref _ic[1718]) is var _t3594 && Truthy(_t3594) ? _t3594 : Arr())), "push", ref _ic[1719], Arr(a_3591, GetC(t_3587, "t", ref _ic[1717])));
return t_3587;
return default;
}, 3, "reel", false)).Put("catch", Fn((V _self3595, int _argc3596, V t_3602, V X_3603, V rec_3604, V _a3601, V[] _rest3597) => {
V a_3605 = default;
if (_self3595.IsNullish) _self3595 = GlobalV;
a_3605 = GetC(t_3602, "t", ref _ic[1720]);
InvokeC(t_3602, "to", ref _ic[1722], ((V)(240D)), Call(o_10, V.Undef, NewObj(14).Put("armR", ((V)(150D))).Put("hRy", ((V)((-10D)))).Put("hRx", ((V)(0D))).Put("armL", ((V)(124D))).Put("hLy", ((V)((-8D)))).Put("hLx", ((V)(0D))).Put("lift", ((V)(2.4))).Put("sq", ((V)((-0.06)))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.5))).Put("wide", ((V)(0.5))).V, GetC(X_3603, "cheer", ref _ic[1721])), ((V)("o")));
if (Truthy(GetC(X_3603, "cheerFx", ref _ic[1723]))) {
InvokeSpread(t_3602, "fx", new ArrBuilder().Spread(GetC(X_3603, "cheerFx", ref _ic[1724])).V);
} else {
InvokeC(t_3602, "fx", ref _ic[1725], ((V)("spark")), ((V)("head")), ((V)(4D)));
}
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3602, "to", ref _ic[1726], ((V)(200D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.04))).V, ((V)("i"))), "to", ref _ic[1727], ((V)(200D)), NewObj(1).Put("sq", ((V)(0D))).V), "wait", ref _ic[1728], ((V)(600D))), "to", ref _ic[1729], ((V)(400D)), NewObj(5).Put("htilt", ((V)(8D))).Put("lx", ((V)(0.6))).Put("ly", ((V)((-0.6)))).Put("armR", ((V)(128D))).Put("open", ((V)(0.2))).V, ((V)("io"))), "wait", ref _ic[1730], ((V)(800D)));
InvokeC(Set(rec_3604, "catch", (GetC(rec_3604, "catch", ref _ic[1732]) is var _t3606 && Truthy(_t3606) ? _t3606 : Arr())), "push", ref _ic[1733], Arr(a_3605, GetC(t_3602, "t", ref _ic[1731])));
return InvokeC(t_3602, "back", ref _ic[1734], ((V)(450D)));
return default;
}, 3, "catch", false)).V;
SUNB_114 = NewObj(6).Put("sigh", Fn((V _self3607, int _argc3608, V t_3614, V _a3611, V _a3612, V _a3613, V[] _rest3609) => {
if (_self3607.IsNullish) _self3607 = GlobalV;
InvokeC(BEAT_16, "sigh", ref _ic[1735], t_3614);
return t_3614;
return default;
}, 1, "sigh", false)).Put("doze", Fn((V _self3615, int _argc3616, V t_3622, V _a3619, V _a3620, V _a3621, V[] _rest3617) => {
if (_self3615.IsNullish) _self3615 = GlobalV;
InvokeC(BEAT_16, "doze", ref _ic[1736], t_3622);
return t_3622;
return default;
}, 1, "doze", false)).Put("toes", Fn((V _self3623, int _argc3624, V t_3630, V _a3627, V _a3628, V _a3629, V[] _rest3625) => {
V B_3631 = default;
if (_self3623.IsNullish) _self3623 = GlobalV;
B_3631 = GetC(t_3630, "B", ref _ic[1737]);
InvokeC(Invoke(t_3630, "osc", ((V)(1600D)), ((V)(4D)), NewObj(2).Put("footL", Add(GetC(B_3631, "footL", ref _ic[1738]), ((V)(1.6)))).Put("footR", ((V)((ToNum(GetC(B_3631, "footR", ref _ic[1739])) - 0.4)))).V, NewObj(2).Put("footL", ((V)((ToNum(GetC(B_3631, "footL", ref _ic[1740])) - 0.4)))).Put("footR", Add(GetC(B_3631, "footR", ref _ic[1741]), ((V)(1.6)))).V, ((V)("s"))), "to", ref _ic[1742], ((V)(200D)), NewObj(1).Put("smile", ((V)(1D))).V);
return InvokeC(t_3630, "back", ref _ic[1743], ((V)(360D)));
return default;
}, 1, "toes", false)).Put("sip", Fn((V _self3632, int _argc3633, V t_3639, V _a3636, V _a3637, V _a3638, V[] _rest3634) => {
V B_3640 = default;
if (_self3632.IsNullish) _self3632 = GlobalV;
B_3640 = GetC(t_3639, "B", ref _ic[1744]);
InvokeC(InvokeC(Invoke(InvokeC(t_3639, "to", ref _ic[1746], ((V)(400D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-12D)))), NewObj(2).Put("armR", ((V)(40D))).Put("pitch", ((V)((ToNum(GetC(B_3640, "pitch", ref _ic[1745])) - 0.06)))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), NewObj(1).Put("puff", ((V)(0.35))).V, NewObj(1).Put("puff", ((V)(0D))).V, ((V)("l"))), "to", ref _ic[1747], ((V)(240D)), NewObj(3).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.6))).V, ((V)("o"))), "wait", ref _ic[1748], ((V)(300D)));
return InvokeC(t_3639, "back", ref _ic[1749], ((V)(420D)));
return default;
}, 1, "sip", false)).Put("lotion", Fn((V _self3641, int _argc3642, V t_3648, V _a3645, V _a3646, V _a3647, V[] _rest3643) => {
if (_self3641.IsNullish) _self3641 = GlobalV;
InvokeC(Invoke(InvokeC(t_3648, "to", ref _ic[1750], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(6D))), NewObj(1).Put("armL", ((V)(10D))).V), ((V)("io"))), "osc", ((V)(1400D)), ((V)(4D)), NewObj(2).Put("hLx", ((V)(9D))).Put("hLy", ((V)(4D))).V, NewObj(2).Put("hLx", ((V)(4D))).Put("hLy", ((V)(8D))).V, ((V)("s"))), "fx", ref _ic[1751], ((V)("spark")), ((V)("belly")), ((V)(2D)));
return InvokeC(t_3648, "back", ref _ic[1752], ((V)(380D)));
return default;
}, 1, "lotion", false)).Put("peek", Fn((V _self3649, int _argc3650, V t_3656, V _a3653, V _a3654, V _a3655, V[] _rest3651) => {
V B_3657 = default;
if (_self3649.IsNullish) _self3649 = GlobalV;
B_3657 = GetC(t_3656, "B", ref _ic[1753]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3656, "to", ref _ic[1757], ((V)(300D)), NewObj(7).Put("shu", ((V)(1D))).Put("wide", ((V)(0.7))).Put("lx", ((V)(0.6))).Put("ly", ((V)((-0.3)))).Put("pitch", ((V)((ToNum(GetC(B_3657, "pitch", ref _ic[1755])) - 0.1)))).Put("htilt", ((V)((ToNum(GetC(B_3657, "htilt", ref _ic[1756])) - 3D)))).Put("close", ((V)(0D))).V, ((V)("io"))), "wait", ref _ic[1758], ((V)(900D))), "to", ref _ic[1759], ((V)(200D)), NewObj(3).Put("sqz", ((V)(0.5))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V, ((V)("o"))), "wait", ref _ic[1760], ((V)(300D))), "to", ref _ic[1761], ((V)(300D)), NewObj(6).Put("shu", ((V)(0D))).Put("wide", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("sqz", ((V)(0D))).Put("hap", GetC(B_3657, "hap", ref _ic[1754])).V, ((V)("io")));
return InvokeC(t_3656, "back", ref _ic[1762], ((V)(300D)));
return default;
}, 1, "peek", false)).V;
SHADES_115 = ((V)(JsStrBuf.Begin().S("<path d=\"M-9.4-1.2L-12.8-2.6M9.4-1.2L12.8-2.6\" stroke=\"#2a1a30\" stroke-width=\"0.7\" stroke-linecap=\"round\"/><path d=\"M-1.4-0.6Q0-1.8 1.4-0.6\" stroke=\"#2a1a30\" stroke-width=\"0.8\" fill=\"none\"/>").V(InvokeC(InvokeC(Arr(((V)((-5D))), ((V)(5D))), "map", ref _ic[1763], Fn((V _arrowThis3665, int _argc3658, V x_3664, V _a3661, V _a3662, V _a3663, V[] _rest3659) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_3664).S("\" cy=\"0\" rx=\"4.1\" ry=\"3.2\" fill=\"#2a2440\" stroke=\"#e8483c\" stroke-width=\"0.6\"/><path d=\"M").N((ToNum(x_3664) - 2.4)).S(" -1.2Q").N((ToNum(x_3664) - 1D)).S(" -2.4 ").V(Add(x_3664, ((V)(1D)))).S(" -2\" stroke=\"#ffffff\" stroke-width=\"0.7\" fill=\"none\" opacity=\"0.7\" stroke-linecap=\"round\"/>").End()));
}, 1, "", true)), "join", ref _ic[1764], ((V)("")))).End()));
TB0_120 = NewObj(14).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("pitch", ((V)(0D))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.5))).Put("open", ((V)(0.1))).V;
TBB_121 = NewObj(6).Put("hop", Fn((V _self3666, int _argc3667, V t_3673, V _a3670, V _a3671, V _a3672, V[] _rest3668) => {
V B_3674 = default;
if (_self3666.IsNullish) _self3666 = GlobalV;
B_3674 = GetC(t_3673, "B", ref _ic[1765]);
{
double i_3675 = 0;
i_3675 = 0D;
while (true) {
if (!((i_3675 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_3673, "to", ref _ic[1774], ((V)(110D)), NewObj(2).Put("sq", Add(GetC(B_3674, "sq", ref _ic[1772]), ((V)(0.1)))).Put("lift", ((V)((ToNum(GetC(B_3674, "lift", ref _ic[1773])) - 1D)))).V, ((V)("i"))), "to", ref _ic[1775], ((V)(200D)), NewObj(4).Put("sq", ((V)((ToNum(GetC(B_3674, "sq", ref _ic[1770])) - 0.05)))).Put("lift", Add(GetC(B_3674, "lift", ref _ic[1771]), ((V)(5D)))).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).V, ((V)("o"))), "to", ref _ic[1776], ((V)(200D)), NewObj(4).Put("sq", GetC(B_3674, "sq", ref _ic[1766])).Put("lift", GetC(B_3674, "lift", ref _ic[1767])).Put("armL", GetC(B_3674, "armL", ref _ic[1768])).Put("armR", GetC(B_3674, "armR", ref _ic[1769])).V, ((V)("i")));
i_3675++;
}
}
return t_3673;
return default;
}, 1, "hop", false)).Put("jumps", Fn((V _self3677, int _argc3678, V t_3684, V _a3681, V _a3682, V _a3683, V[] _rest3679) => {
V B_3685 = default;
if (_self3677.IsNullish) _self3677 = GlobalV;
B_3685 = GetC(t_3684, "B", ref _ic[1777]);
InvokeC(t_3684, "to", ref _ic[1778], ((V)(160D)), NewObj(2).Put("hap", ((V)(1D))).Put("open", ((V)(0.4))).V);
{
double i_3686 = 0;
i_3686 = 0D;
while (true) {
if (!((i_3686 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_3684, "to", ref _ic[1785], ((V)(120D)), NewObj(4).Put("sq", Add(GetC(B_3685, "sq", ref _ic[1783]), ((V)(0.16)))).Put("lift", ((V)((ToNum(GetC(B_3685, "lift", ref _ic[1784])) - 1.6)))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).V, ((V)("i"))), "to", ref _ic[1786], ((V)(300D)), NewObj(6).Put("sq", ((V)((ToNum(GetC(B_3685, "sq", ref _ic[1781])) - 0.1)))).Put("lift", Add(Add(GetC(B_3685, "lift", ref _ic[1782]), ((V)(11D))), ((V)((i_3686 * 2D))))).Put("armL", ((V)(112D))).Put("armR", ((V)(112D))).Put("footL", ((V)(1.4))).Put("footR", ((V)(1.4))).V, ((V)("o"))), "to", ref _ic[1787], ((V)(300D)), NewObj(6).Put("sq", Add(GetC(B_3685, "sq", ref _ic[1779]), ((V)(0.02)))).Put("lift", GetC(B_3685, "lift", ref _ic[1780])).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).V, ((V)("i")));
i_3686++;
}
}
return InvokeC(t_3684, "back", ref _ic[1788], ((V)(200D)));
return default;
}, 1, "jumps", false)).Put("star", Fn((V _self3688, int _argc3689, V t_3695, V X_3696, V _a3693, V _a3694, V[] _rest3690) => {
V B_3697 = default;
if (_self3688.IsNullish) _self3688 = GlobalV;
B_3697 = GetC(t_3695, "B", ref _ic[1789]);
InvokeC(InvokeC(InvokeC(t_3695, "to", ref _ic[1797], ((V)(140D)), NewObj(2).Put("sq", Add(GetC(B_3697, "sq", ref _ic[1795]), ((V)(0.18)))).Put("lift", ((V)((ToNum(GetC(B_3697, "lift", ref _ic[1796])) - 2D)))).V, ((V)("i"))), "to", ref _ic[1798], ((V)(340D)), NewObj(2).Put("sq", ((V)((ToNum(GetC(B_3697, "sq", ref _ic[1793])) - 0.12)))).Put("lift", Add(GetC(B_3697, "lift", ref _ic[1794]), ((V)(16D)))).V, ((V)("o"))), "to", ref _ic[1799], ((V)(180D)), Call(o_10, V.Undef, NewObj(13).Put("lift", Add(GetC(B_3697, "lift", ref _ic[1790]), ((V)(18D)))).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).Put("hLx", ((V)((-7D)))).Put("hRx", ((V)(7D))).Put("hLy", ((V)((-4D)))).Put("hRy", ((V)((-4D)))).Put("footL", ((V)(3D))).Put("footR", ((V)(3D))).Put("open", ((V)(0.6))).Put("wide", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, (GetC(X_3696, "tk", ref _ic[1791]) is var _t3698 && Truthy(_t3698) ? _t3698 : GetC(X_3696, "cheer", ref _ic[1792]))), ((V)("o")));
if (Truthy(GetC(X_3696, "cheerFx", ref _ic[1800]))) {
InvokeSpread(t_3695, "fx", new ArrBuilder().Spread(GetC(X_3696, "cheerFx", ref _ic[1801])).V);
} else {
InvokeC(t_3695, "fx", ref _ic[1802], ((V)("spark")), ((V)("body")), ((V)(4D)));
}
InvokeC(InvokeC(InvokeC(t_3695, "to", ref _ic[1807], ((V)(200D)), NewObj(10).Put("lift", Add(GetC(B_3697, "lift", ref _ic[1806]), ((V)(15D)))).Put("armL", ((V)(60D))).Put("armR", ((V)(60D))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("wide", ((V)(0D))).V, ((V)("io"))), "to", ref _ic[1808], ((V)(280D)), NewObj(2).Put("lift", GetC(B_3697, "lift", ref _ic[1804])).Put("sq", Add(GetC(B_3697, "sq", ref _ic[1805]), ((V)(0.14)))).V, ((V)("i"))), "to", ref _ic[1809], ((V)(200D)), NewObj(1).Put("sq", GetC(B_3697, "sq", ref _ic[1803])).V, ((V)("o")));
return InvokeC(t_3695, "back", ref _ic[1810], ((V)(250D)));
return default;
}, 2, "star", false)).Put("tuck", Fn((V _self3699, int _argc3700, V t_3706, V _a3703, V _a3704, V _a3705, V[] _rest3701) => {
V B_3707 = default;
if (_self3699.IsNullish) _self3699 = GlobalV;
B_3707 = GetC(t_3706, "B", ref _ic[1811]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3706, "to", ref _ic[1823], ((V)(140D)), NewObj(2).Put("sq", Add(GetC(B_3707, "sq", ref _ic[1821]), ((V)(0.18)))).Put("lift", ((V)((ToNum(GetC(B_3707, "lift", ref _ic[1822])) - 2D)))).V, ((V)("i"))), "to", ref _ic[1824], ((V)(320D)), NewObj(4).Put("sq", ((V)((ToNum(GetC(B_3707, "sq", ref _ic[1819])) - 0.1)))).Put("lift", Add(GetC(B_3707, "lift", ref _ic[1820]), ((V)(15D)))).Put("armL", ((V)(120D))).Put("armR", ((V)(120D))).V, ((V)("o"))), "to", ref _ic[1825], ((V)(180D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(7D)), ((V)(6D))), NewObj(8).Put("lift", Add(GetC(B_3707, "lift", ref _ic[1817]), ((V)(17D)))).Put("sq", Add(GetC(B_3707, "sq", ref _ic[1818]), ((V)(0.12)))).Put("armL", ((V)((-4D)))).Put("armR", ((V)((-4D)))).Put("footL", ((V)(4D))).Put("footR", ((V)(4D))).Put("close", ((V)(1D))).Put("sqz", ((V)(0.8))).V), ((V)("io"))), "to", ref _ic[1826], ((V)(180D)), NewObj(14).Put("lift", Add(GetC(B_3707, "lift", ref _ic[1815]), ((V)(14D)))).Put("sq", ((V)((ToNum(GetC(B_3707, "sq", ref _ic[1816])) - 0.06)))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("armL", ((V)(70D))).Put("armR", ((V)(70D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("close", ((V)(0D))).Put("sqz", ((V)(0D))).Put("wide", ((V)(0.6))).Put("open", ((V)(0.45))).V, ((V)("io"))), "to", ref _ic[1827], ((V)(280D)), NewObj(2).Put("lift", GetC(B_3707, "lift", ref _ic[1813])).Put("sq", Add(GetC(B_3707, "sq", ref _ic[1814]), ((V)(0.14)))).V, ((V)("i"))), "to", ref _ic[1828], ((V)(200D)), NewObj(2).Put("sq", GetC(B_3707, "sq", ref _ic[1812])).Put("wide", ((V)(0D))).V, ((V)("o")));
return InvokeC(t_3706, "back", ref _ic[1829], ((V)(250D)));
return default;
}, 1, "tuck", false)).Put("seat", Fn((V _self3708, int _argc3709, V t_3715, V _a3712, V _a3713, V _a3714, V[] _rest3710) => {
V B_3716 = default;
if (_self3708.IsNullish) _self3708 = GlobalV;
B_3716 = GetC(t_3715, "B", ref _ic[1830]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3715, "to", ref _ic[1844], ((V)(130D)), NewObj(2).Put("sq", Add(GetC(B_3716, "sq", ref _ic[1842]), ((V)(0.14)))).Put("lift", ((V)((ToNum(GetC(B_3716, "lift", ref _ic[1843])) - 1.4)))).V, ((V)("i"))), "to", ref _ic[1845], ((V)(280D)), NewObj(4).Put("sq", ((V)((ToNum(GetC(B_3716, "sq", ref _ic[1840])) - 0.08)))).Put("lift", Add(GetC(B_3716, "lift", ref _ic[1841]), ((V)(10D)))).Put("armL", ((V)(90D))).Put("armR", ((V)(90D))).V, ((V)("o"))), "to", ref _ic[1846], ((V)(260D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(4D)), ((V)(2D))), NewObj(8).Put("sit", ((V)(1D))).Put("sq", Add(GetC(B_3716, "sq", ref _ic[1838]), ((V)(0.06)))).Put("lift", Add(GetC(B_3716, "lift", ref _ic[1839]), ((V)(4D)))).Put("footL", ((V)(2.4))).Put("footR", ((V)(2.4))).Put("armL", ((V)(20D))).Put("armR", ((V)(20D))).Put("open", ((V)(0.4))).V), ((V)("io"))), "to", ref _ic[1847], ((V)(160D)), NewObj(2).Put("lift", ((V)((ToNum(GetC(B_3716, "lift", ref _ic[1836])) - 1.5)))).Put("sq", Add(GetC(B_3716, "sq", ref _ic[1837]), ((V)(0.2)))).V, ((V)("i"))), "to", ref _ic[1848], ((V)(300D)), NewObj(13).Put("sit", ((V)(0D))).Put("lift", Add(GetC(B_3716, "lift", ref _ic[1834]), ((V)(9D)))).Put("sq", ((V)((ToNum(GetC(B_3716, "sq", ref _ic[1835])) - 0.08)))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)(110D))).Put("armR", ((V)(110D))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.6))).V, ((V)("o"))), "to", ref _ic[1849], ((V)(280D)), NewObj(2).Put("lift", GetC(B_3716, "lift", ref _ic[1832])).Put("sq", Add(GetC(B_3716, "sq", ref _ic[1833]), ((V)(0.1)))).V, ((V)("i"))), "to", ref _ic[1850], ((V)(200D)), NewObj(2).Put("sq", GetC(B_3716, "sq", ref _ic[1831])).Put("sqz", ((V)(0D))).V, ((V)("o")));
return InvokeC(t_3715, "back", ref _ic[1851], ((V)(250D)));
return default;
}, 1, "seat", false)).Put("spin", Fn((V _self3717, int _argc3718, V t_3724, V _a3721, V _a3722, V _a3723, V[] _rest3719) => {
V B_3725 = default;
if (_self3717.IsNullish) _self3717 = GlobalV;
B_3725 = GetC(t_3724, "B", ref _ic[1852]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3724, "to", ref _ic[1860], ((V)(140D)), NewObj(2).Put("sq", Add(GetC(B_3725, "sq", ref _ic[1858]), ((V)(0.16)))).Put("lift", ((V)((ToNum(GetC(B_3725, "lift", ref _ic[1859])) - 1.8)))).V, ((V)("i"))), "to", ref _ic[1861], ((V)(380D)), NewObj(7).Put("sq", ((V)((ToNum(GetC(B_3725, "sq", ref _ic[1856])) - 0.12)))).Put("lift", Add(GetC(B_3725, "lift", ref _ic[1857]), ((V)(16D)))).Put("spin", ((V)(180D))).Put("armL", ((V)(150D))).Put("armR", ((V)(150D))).Put("hap", ((V)(1D))).Put("open", ((V)(0.5))).V, ((V)("o"))), "to", ref _ic[1862], ((V)(380D)), NewObj(5).Put("spin", ((V)(360D))).Put("lift", GetC(B_3725, "lift", ref _ic[1854])).Put("sq", Add(GetC(B_3725, "sq", ref _ic[1855]), ((V)(0.12)))).Put("armL", ((V)(60D))).Put("armR", ((V)(60D))).V, ((V)("i"))), "to", ref _ic[1863], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V), "to", ref _ic[1864], ((V)(200D)), NewObj(1).Put("sq", GetC(B_3725, "sq", ref _ic[1853])).V, ((V)("o")));
return InvokeC(t_3724, "back", ref _ic[1865], ((V)(250D)));
return default;
}, 1, "spin", false)).V;
DGB_124 = NewObj(7).Put("scoop", Fn((V _self3726, int _argc3727, V t_3733, V _a3730, V _a3731, V _a3732, V[] _rest3728) => {
V B_3734 = default;
if (_self3726.IsNullish) _self3726 = GlobalV;
B_3734 = GetC(t_3733, "B", ref _ic[1866]);
{
double i_3735 = 0;
i_3735 = 0D;
while (true) {
if (!((i_3735 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_3733, "to", ref _ic[1867], ((V)(240D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-5D))), ((V)(9D))), NewObj(5).Put("armR", ((V)(14D))).Put("lean", ((V)(0.4))).Put("tilt", ((V)(2D))).Put("lx", ((V)(0.6))).Put("ly", ((V)(0.8))).V), ((V)("i"))), "to", ref _ic[1868], ((V)(260D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(2D))), NewObj(5).Put("armR", ((V)(26D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0.7))).V), ((V)("o"))), "fx", ref _ic[1869], ((V)("sand")), ((V)("pawR")), ((V)(4D))), "wait", ref _ic[1870], ((V)(100D)));
i_3735++;
}
}
return InvokeC(t_3733, "back", ref _ic[1871], ((V)(300D)));
return default;
}, 1, "scoop", false)).Put("pile", Fn((V _self3737, int _argc3738, V t_3744, V _a3741, V _a3742, V _a3743, V[] _rest3739) => {
V B_3745 = default;
if (_self3737.IsNullish) _self3737 = GlobalV;
B_3745 = GetC(t_3744, "B", ref _ic[1872]);
InvokeC(Invoke(InvokeC(t_3744, "to", ref _ic[1875], ((V)(300D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(8D)), ((V)(7D))), NewObj(3).Put("armL", ((V)(18D))).Put("armR", ((V)(18D))).Put("ly", ((V)(0.8))).V), ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), NewObj(3).Put("hLy", ((V)(10D))).Put("hRy", ((V)(10D))).Put("sq", Add(GetC(B_3745, "sq", ref _ic[1873]), ((V)(0.02)))).V, NewObj(3).Put("hLy", ((V)(6D))).Put("hRy", ((V)(6D))).Put("sq", GetC(B_3745, "sq", ref _ic[1874])).V, ((V)("o"))), "fx", ref _ic[1876], ((V)("sand")), ((V)("pawL")), ((V)(3D)));
return InvokeC(t_3744, "back", ref _ic[1877], ((V)(320D)));
return default;
}, 1, "pile", false)).Put("bucket", Fn((V _self3746, int _argc3747, V t_3753, V X_3754, V rec_3755, V _a3752, V[] _rest3748) => {
V B_3756 = default;
V g_3757 = default;
V s_3758 = default;
V l_3759 = default;
V e_3760 = default;
if (_self3746.IsNullish) _self3746 = GlobalV;
B_3756 = GetC(t_3753, "B", ref _ic[1878]);
InvokeC(t_3753, "to", ref _ic[1879], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-9D))), ((V)(7D))), NewObj(4).Put("armR", ((V)(20D))).Put("lx", ((V)(0.7))).Put("ly", ((V)(0.7))).Put("tilt", ((V)(2D))).V), ((V)("io")));
g_3757 = GetC(t_3753, "t", ref _ic[1880]);
InvokeC(t_3753, "to", ref _ic[1881], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-4D)))), NewObj(4).Put("armR", ((V)(44D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0.4))).Put("tilt", ((V)(0D))).V), ((V)("io")));
InvokeC(t_3753, "to", ref _ic[1883], ((V)(260D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(5D))), NewObj(2).Put("armR", ((V)(22D))).Put("sq", Add(GetC(B_3756, "sq", ref _ic[1882]), ((V)(0.04)))).V), ((V)("i")));
s_3758 = GetC(t_3753, "t", ref _ic[1884]);
InvokeC(InvokeC(t_3753, "fx", ref _ic[1885], ((V)("sand")), ((V)("pawR")), ((V)(5D))), "wait", ref _ic[1886], ((V)(300D)));
InvokeC(t_3753, "to", ref _ic[1888], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-6D)))), NewObj(4).Put("armR", ((V)(48D))).Put("wide", ((V)(0.6))).Put("open", ((V)(0.3))).Put("sq", GetC(B_3756, "sq", ref _ic[1887])).V), ((V)("o")));
l_3759 = GetC(t_3753, "t", ref _ic[1889]);
InvokeC(InvokeC(t_3753, "to", ref _ic[1890], ((V)(200D)), NewObj(5).Put("sqz", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("wide", ((V)(0D))).V, ((V)("o"))), "to", ref _ic[1891], ((V)(380D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-9D))), ((V)(7D))), NewObj(2).Put("armR", ((V)(20D))).Put("lx", ((V)(0.7))).V), ((V)("io")));
e_3760 = GetC(t_3753, "t", ref _ic[1892]);
InvokeC(Set(rec_3755, "bk", (GetC(rec_3755, "bk", ref _ic[1893]) is var _t3761 && Truthy(_t3761) ? _t3761 : Arr())), "push", ref _ic[1894], Arr(g_3757, s_3758, l_3759, e_3760));
return InvokeC(t_3753, "back", ref _ic[1895], ((V)(380D)));
return default;
}, 3, "bucket", false)).Put("pat", Fn((V _self3762, int _argc3763, V t_3769, V _a3766, V _a3767, V _a3768, V[] _rest3764) => {
if (_self3762.IsNullish) _self3762 = GlobalV;
InvokeC(Invoke(InvokeC(t_3769, "to", ref _ic[1896], ((V)(280D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(8D)), ((V)(2D))), NewObj(3).Put("armL", ((V)(22D))).Put("armR", ((V)(22D))).Put("ly", ((V)(0.6))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(5D)), NewObj(2).Put("hLy", ((V)(3D))).Put("hRy", ((V)(3D))).V, NewObj(2).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).V, ((V)("o"))), "fx", ref _ic[1897], ((V)("sand")), ((V)("pawR")), ((V)(2D)));
return InvokeC(t_3769, "back", ref _ic[1898], ((V)(300D)));
return default;
}, 1, "pat", false)).Put("flag", Fn((V _self3770, int _argc3771, V t_3777, V X_3778, V rec_3779, V _a3776, V[] _rest3772) => {
if (_self3770.IsNullish) _self3770 = GlobalV;
InvokeC(InvokeC(t_3777, "to", ref _ic[1899], ((V)(340D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(5D)), ((V)((-6D)))), NewObj(2).Put("armR", ((V)(40D))).Put("ly", ((V)(0.3))).V), ((V)("io"))), "to", ref _ic[1900], ((V)(200D)), NewObj(1).Put("hRy", ((V)((-2D)))).V, ((V)("i")));
InvokeC(Set(rec_3779, "flag", (GetC(rec_3779, "flag", ref _ic[1902]) is var _t3780 && Truthy(_t3780) ? _t3780 : Arr())), "push", ref _ic[1903], GetC(t_3777, "t", ref _ic[1901]));
InvokeC(t_3777, "to", ref _ic[1905], ((V)(260D)), Call(o_10, V.Undef, NewObj(5).Put("hRy", ((V)((-7D)))).Put("armR", ((V)(60D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).V, GetC(X_3778, "cheer", ref _ic[1904])), ((V)("o")));
if (Truthy(GetC(X_3778, "cheerFx", ref _ic[1906]))) {
InvokeSpread(t_3777, "fx", new ArrBuilder().Spread(GetC(X_3778, "cheerFx", ref _ic[1907])).V);
} else {
InvokeC(t_3777, "fx", ref _ic[1908], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
InvokeC(t_3777, "wait", ref _ic[1909], ((V)(500D)));
return InvokeC(t_3777, "back", ref _ic[1910], ((V)(400D)));
return default;
}, 3, "flag", false)).Put("admire", Fn((V _self3781, int _argc3782, V t_3788, V _a3785, V _a3786, V _a3787, V[] _rest3783) => {
V B_3789 = default;
if (_self3781.IsNullish) _self3781 = GlobalV;
B_3789 = GetC(t_3788, "B", ref _ic[1911]);
InvokeC(InvokeC(InvokeC(t_3788, "to", ref _ic[1913], ((V)(400D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-6D)))), NewObj(8).Put("armL", ((V)(28D))).Put("armR", ((V)(28D))).Put("pitch", Add(GetC(B_3789, "pitch", ref _ic[1912]), ((V)(0.14)))).Put("ly", ((V)(0.2))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).Put("close", ((V)(0.4))).Put("htilt", ((V)(6D))).V), ((V)("io"))), "fx", ref _ic[1914], ((V)("heart")), ((V)("head"))), "wait", ref _ic[1915], ((V)(900D)));
return InvokeC(t_3788, "back", ref _ic[1916], ((V)(420D)));
return default;
}, 1, "admire", false)).Put("crumble", Fn((V _self3790, int _argc3791, V t_3797, V X_3798, V rec_3799, V _a3796, V[] _rest3792) => {
V B_3800 = default;
if (_self3790.IsNullish) _self3790 = GlobalV;
B_3800 = GetC(t_3797, "B", ref _ic[1917]);
InvokeC(Set(rec_3799, "cr", (GetC(rec_3799, "cr", ref _ic[1919]) is var _t3801 && Truthy(_t3801) ? _t3801 : Arr())), "push", ref _ic[1920], GetC(t_3797, "t", ref _ic[1918]));
Invoke(InvokeC(InvokeC(InvokeC(t_3797, "to", ref _ic[1924], ((V)(200D)), NewObj(6).Put("wide", ((V)(1D))).Put("open", ((V)(0.55))).Put("mw", ((V)(0.5))).Put("pitch", ((V)((ToNum(GetC(B_3800, "pitch", ref _ic[1923])) - 0.08)))).Put("lean", ((V)((-0.6)))).Put("frown", ((V)(0.4))).V, ((V)("o"))), "wait", ref _ic[1925], ((V)(700D))), "to", ref _ic[1926], ((V)(240D)), NewObj(7).Put("frown", ((V)(0D))).Put("sqz", ((V)(0.8))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).Put("wide", ((V)(0D))).Put("lean", ((V)(0D))).V, ((V)("o"))), "osc", ((V)(900D)), ((V)(4D)), NewObj(1).Put("sq", Add(GetC(B_3800, "sq", ref _ic[1921]), ((V)(0.03)))).V, NewObj(1).Put("sq", GetC(B_3800, "sq", ref _ic[1922])).V, ((V)("o")));
return InvokeC(t_3797, "back", ref _ic[1927], ((V)(420D)));
return default;
}, 3, "crumble", false)).V;
SAND_125 = ((V)("#e6c682"));
SANDK_126 = ((V)("#b8954e"));
SANDL_127 = ((V)("#f5e0b0"));
PAIL_128 = ((V)("<path d=\"M-3-2.6H3L2.3 3H-2.3Z\" fill=\"#5ab4f0\" stroke=\"#2e86c8\" stroke-width=\"0.4\"/><path d=\"M-3-2.6H3V-1.6H-3Z\" fill=\"#ffd24a\" stroke=\"#d9a22a\" stroke-width=\"0.3\"/><path d=\"M-2.6-2.6Q0-6 2.6-2.6\" stroke=\"#2e86c8\" stroke-width=\"0.4\" fill=\"none\"/>"));
SPADE_129 = ((V)("<path d=\"M-0.45 0H0.45V7H-0.45Z\" fill=\"#ffd24a\" stroke=\"#d9a22a\" stroke-width=\"0.25\"/><path d=\"M-2 7H2V9.6Q0 12-2 9.6Z\" fill=\"#e8483c\" stroke=\"#b8302a\" stroke-width=\"0.35\"/>"));
BLC_131 = Arr(((V)("#ff6f6f")), ((V)("#ffcc3a")), ((V)("#5ab4f0")), ((V)("#7cc35a")), ((V)("#b98ae8")));
BLL_132 = ((V)("ABCDE"));
BLK_133 = Fn((V _arrowThis3809, int _argc3802, V i_3808, V _a3805, V _a3806, V _a3807, V[] _rest3803) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-2.8\" y=\"-2.8\" width=\"5.6\" height=\"5.6\" rx=\"0.9\" fill=\"").V(GetK(BLC_131, i_3808)).S("\" stroke=\"").V(Call(shade_42, V.Undef, GetK(BLC_131, i_3808), ((V)(0.7)))).S("\" stroke-width=\"0.4\"/><path d=\"M-2.2-2.2H2.2\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.5\" stroke-linecap=\"round\"/><text x=\"0\" y=\"1.6\" text-anchor=\"middle\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"4.3\" fill=\"#ffffff\" stroke=\"").V(Call(shade_42, V.Undef, GetK(BLC_131, i_3808), ((V)(0.6)))).S("\" stroke-width=\"0.45\" paint-order=\"stroke\">").V(GetK(BLL_132, i_3808)).S("</text>").End()));
}, 1, "", true);
BLB_134 = NewObj(5).Put("stack", Fn((V _self3810, int _argc3811, V t_3817, V X_3818, V rec_3819, V _a3816, V[] _rest3812) => {
double n_3820 = 0;
double top_3821 = 0;
if (_self3810.IsNullish) _self3810 = GlobalV;
n_3820 = (ToNum(Set(rec_3819, "n", Add((GetC(rec_3819, "n", ref _ic[1928]) is var _t3822 && Truthy(_t3822) ? _t3822 : ((V)(0D))), ((V)(1D))))) - 1D);
top_3821 = (4D + (n_3820 * 8.1));
InvokeC(t_3817, "to", ref _ic[1929], ((V)(320D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)(8D))), NewObj(4).Put("armR", ((V)(22D))).Put("lean", ((V)(0.5))).Put("lx", ((V)(0.6))).Put("ly", ((V)(0.8))).V), ((V)("io")));
InvokeC(Set(rec_3819, "pick", (GetC(rec_3819, "pick", ref _ic[1931]) is var _t3823 && Truthy(_t3823) ? _t3823 : Arr())), "push", ref _ic[1932], GetC(t_3817, "t", ref _ic[1930]));
Invoke(InvokeC(t_3817, "to", ref _ic[1933], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-14D))), ((V)((-top_3821)))), NewObj(3).Put("armR", ((V)(H686((34D + (n_3820 * 19D)), 34D, 118D)))).Put("lean", ((V)(0D))).Put("ly", ((V)(((-0.2) - (n_3820 * 0.12))))).V), ((V)("io"))), "osc", ((V)(300D)), ((V)(2D)), NewObj(1).Put("hRy", ((V)(((-top_3821) - 0.6)))).V, NewObj(1).Put("hRy", ((V)((-top_3821)))).V, ((V)("l")));
InvokeC(Set(rec_3819, "place", (GetC(rec_3819, "place", ref _ic[1935]) is var _t3824 && Truthy(_t3824) ? _t3824 : Arr())), "push", ref _ic[1936], GetC(t_3817, "t", ref _ic[1934]));
InvokeC(t_3817, "to", ref _ic[1937], ((V)(200D)), NewObj(2).Put("sqz", ((V)(0.4))).Put("smile", ((V)(1D))).V, ((V)("o")));
return InvokeC(t_3817, "back", ref _ic[1938], ((V)(380D)));
return default;
}, 3, "stack", false)).Put("wobble", Fn((V _self3825, int _argc3826, V t_3832, V X_3833, V rec_3834, V _a3831, V[] _rest3827) => {
if (_self3825.IsNullish) _self3825 = GlobalV;
InvokeC(Set(rec_3834, "wob", (GetC(rec_3834, "wob", ref _ic[1940]) is var _t3835 && Truthy(_t3835) ? _t3835 : Arr())), "push", ref _ic[1941], GetC(t_3832, "t", ref _ic[1939]));
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_3832, "to", ref _ic[1942], ((V)(200D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-9D)))), NewObj(6).Put("armL", ((V)(34D))).Put("armR", ((V)(34D))).Put("wide", ((V)(1D))).Put("open", ((V)(0.45))).Put("mw", ((V)(0.5))).Put("lean", ((V)((-0.8)))).V), ((V)("o"))), "osc", ((V)(900D)), ((V)(3D)), NewObj(1).Put("tilt", ((V)(2D))).V, NewObj(1).Put("tilt", ((V)((-2D)))).V, ((V)("s"))), "fx", ref _ic[1943], ((V)("sweat")), ((V)("head"))), "to", ref _ic[1944], ((V)(400D)), NewObj(3).Put("wide", ((V)(0.3))).Put("open", ((V)(0.1))).Put("tilt", ((V)(0D))).V), "to", ref _ic[1945], ((V)(200D)), NewObj(3).Put("sqz", ((V)(0.5))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V, ((V)("o")));
return InvokeC(t_3832, "back", ref _ic[1946], ((V)(380D)));
return default;
}, 3, "wobble", false)).Put("topple", Fn((V _self3836, int _argc3837, V t_3843, V X_3844, V rec_3845, V _a3842, V[] _rest3838) => {
V B_3846 = default;
if (_self3836.IsNullish) _self3836 = GlobalV;
B_3846 = GetC(t_3843, "B", ref _ic[1947]);
InvokeC(Set(rec_3845, "top", (GetC(rec_3845, "top", ref _ic[1949]) is var _t3847 && Truthy(_t3847) ? _t3847 : Arr())), "push", ref _ic[1950], GetC(t_3843, "t", ref _ic[1948]));
InvokeC(InvokeC(InvokeC(t_3843, "wait", ref _ic[1952], ((V)(250D))), "to", ref _ic[1953], ((V)(220D)), Call(o_10, V.Undef, Call(both_13, V.Undef, ((V)(10D)), ((V)((-13D)))), NewObj(6).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("wide", ((V)(1D))).Put("open", ((V)(0.6))).Put("mw", ((V)(0.5))).Put("pitch", Add(GetC(B_3846, "pitch", ref _ic[1951]), ((V)(0.1)))).V), ((V)("o"))), "wait", ref _ic[1954], ((V)(700D)));
return InvokeC(t_3843, "back", ref _ic[1955], ((V)(400D)));
return default;
}, 3, "topple", false)).Put("giggle", Fn((V _self3848, int _argc3849, V t_3855, V _a3852, V _a3853, V _a3854, V[] _rest3850) => {
if (_self3848.IsNullish) _self3848 = GlobalV;
InvokeC(BEAT_16, "giggle", ref _ic[1956], t_3855, ((V)((-1D))));
return t_3855;
return default;
}, 1, "giggle", false)).Put("tidy", Fn((V _self3856, int _argc3857, V t_3863, V X_3864, V rec_3865, V _a3862, V[] _rest3858) => {
V B_3866 = default;
if (_self3856.IsNullish) _self3856 = GlobalV;
B_3866 = GetC(t_3863, "B", ref _ic[1957]);
InvokeC(Set(rec_3865, "tidy", (GetC(rec_3865, "tidy", ref _ic[1959]) is var _t3867 && Truthy(_t3867) ? _t3867 : Arr())), "push", ref _ic[1960], GetC(t_3863, "t", ref _ic[1958]));
Invoke(InvokeC(t_3863, "to", ref _ic[1963], ((V)(300D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)((-12D))), ((V)(8D))), NewObj(4).Put("armR", ((V)(22D))).Put("lean", ((V)(0.6))).Put("lx", ((V)(0.8))).Put("ly", ((V)(0.7))).V), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), NewObj(1).Put("hRx", Add(GetC(B_3866, "hRx", ref _ic[1961]), ((V)(4D)))).V, NewObj(1).Put("hRx", ((V)((ToNum(GetC(B_3866, "hRx", ref _ic[1962])) - 1D)))).V, ((V)("s")));
Set(rec_3865, "tidyE", GetC(t_3863, "t", ref _ic[1964]));
InvokeC(t_3863, "to", ref _ic[1965], ((V)(200D)), NewObj(2).Put("smile", ((V)(1D))).Put("hap", ((V)(0.5))).V);
return InvokeC(t_3863, "back", ref _ic[1966], ((V)(380D)));
return default;
}, 3, "tidy", false)).V;
CAN_136 = ((V)("<path d=\"M-1.2 0H6.8L6.2 6.4Q2.8 7.4-0.6 6.4Z\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.45\"/><path d=\"M0 0Q2.8-3.6 5.6 0\" stroke=\"#4f8f3a\" stroke-width=\"0.7\" fill=\"none\"/><path d=\"M6.6 2.2L11.6-1.2L12.2-0.2L7 3.6Z\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.4\"/><ellipse cx=\"12.1\" cy=\"-0.9\" rx=\"0.9\" ry=\"1.4\" transform=\"rotate(-35 12.1 -0.9)\" fill=\"#a8d88a\" stroke=\"#4f8f3a\" stroke-width=\"0.35\"/><path d=\"M0.4 1.4H5.8\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.4\"/>"));
RSB_138 = NewObj(6).Put("hold", Fn((V _self3868, int _argc3869, V t_3875, V _a3872, V _a3873, V _a3874, V[] _rest3870) => {
V B_3876 = default;
if (_self3868.IsNullish) _self3868 = GlobalV;
B_3876 = GetC(t_3875, "B", ref _ic[1967]);
Invoke(InvokeC(t_3875, "to", ref _ic[1970], ((V)(300D)), NewObj(4).Put("lx", ((V)(0.8))).Put("ly", ((V)(0.2))).Put("wide", ((V)(0.3))).Put("smile", ((V)(0.8))).V, ((V)("io"))), "osc", ((V)(1800D)), ((V)(3D)), NewObj(2).Put("hRy", ((V)((ToNum(GetC(B_3876, "hRy", ref _ic[1968])) - 0.8)))).Put("htilt", ((V)(2D))).V, NewObj(2).Put("hRy", Add(GetC(B_3876, "hRy", ref _ic[1969]), ((V)(0.4)))).Put("htilt", ((V)((-2D)))).V, ((V)("s")));
return InvokeC(t_3875, "back", ref _ic[1971], ((V)(300D)));
return default;
}, 1, "hold", false)).Put("turn", Fn((V _self3877, int _argc3878, V t_3884, V _a3881, V _a3882, V _a3883, V[] _rest3879) => {
V B_3885 = default;
if (_self3877.IsNullish) _self3877 = GlobalV;
B_3885 = GetC(t_3884, "B", ref _ic[1972]);
Invoke(InvokeC(t_3884, "to", ref _ic[1975], ((V)(200D)), NewObj(2).Put("sqz", ((V)(0.3))).Put("smile", ((V)(1D))).V), "osc", ((V)(1400D)), ((V)(4D)), NewObj(2).Put("hRx", ((V)((ToNum(GetC(B_3885, "hRx", ref _ic[1973])) - 1.2)))).Put("tilt", ((V)(1D))).V, NewObj(2).Put("hRx", Add(GetC(B_3885, "hRx", ref _ic[1974]), ((V)(0.6)))).Put("tilt", ((V)((-1D)))).V, ((V)("s")));
return InvokeC(t_3884, "back", ref _ic[1976], ((V)(300D)));
return default;
}, 1, "turn", false)).Put("fire", Fn((V _self3886, int _argc3887, V t_3893, V _a3890, V _a3891, V _a3892, V[] _rest3888) => {
V B_3894 = default;
if (_self3886.IsNullish) _self3886 = GlobalV;
B_3894 = GetC(t_3893, "B", ref _ic[1977]);
InvokeC(InvokeC(Invoke(InvokeC(t_3893, "to", ref _ic[1980], ((V)(160D)), NewObj(7).Put("armR", ((V)(74D))).Put("hRy", ((V)((ToNum(GetC(B_3894, "hRy", ref _ic[1978])) - 5D)))).Put("wide", ((V)(1D))).Put("open", ((V)(0.6))).Put("mw", ((V)(0.5))).Put("lean", ((V)((-0.8)))).Put("sq", ((V)((ToNum(GetC(B_3894, "sq", ref _ic[1979])) - 0.04)))).V, ((V)("o"))), "osc", ((V)(600D)), ((V)(4D)), NewObj(1).Put("x", ((V)(0.6))).V, NewObj(1).Put("x", ((V)((-0.6)))).V, ((V)("l"))), "to", ref _ic[1981], ((V)(100D)), NewObj(1).Put("x", ((V)(0D))).V), "wait", ref _ic[1982], ((V)(200D)));
return t_3893;
return default;
}, 1, "fire", false)).Put("blow", Fn((V _self3895, int _argc3896, V t_3902, V _a3899, V _a3900, V _a3901, V[] _rest3897) => {
if (_self3895.IsNullish) _self3895 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_3902, "to", ref _ic[1983], ((V)(260D)), NewObj(3).Put("puff", ((V)(0.9))).Put("open", ((V)(0D))).Put("lx", ((V)(0.8))).V), "to", ref _ic[1984], ((V)(160D)), NewObj(3).Put("puff", ((V)(0D))).Put("open", ((V)(0.4))).Put("mw", ((V)(0.45))).V, ((V)("o"))), "fx", ref _ic[1985], ((V)("gust")), ((V)("mouth"))), "to", ref _ic[1986], ((V)(200D)), NewObj(2).Put("puff", ((V)(0.8))).Put("open", ((V)(0D))).V), "to", ref _ic[1987], ((V)(160D)), NewObj(2).Put("puff", ((V)(0D))).Put("open", ((V)(0.4))).V, ((V)("o"))), "fx", ref _ic[1988], ((V)("gust")), ((V)("mouth"))), "wait", ref _ic[1989], ((V)(300D))), "to", ref _ic[1990], ((V)(240D)), NewObj(5).Put("sqz", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.2))).Put("wide", ((V)(0D))).V, ((V)("o"))), "fx", ref _ic[1991], ((V)("sweat")), ((V)("head"))), "wait", ref _ic[1992], ((V)(300D)));
return InvokeC(t_3902, "back", ref _ic[1993], ((V)(420D)));
return default;
}, 1, "blow", false)).Put("eat", Fn((V _self3903, int _argc3904, V t_3910, V X_3911, V _a3908, V _a3909, V[] _rest3905) => {
V B_3912 = default;
if (_self3903.IsNullish) _self3903 = GlobalV;
B_3912 = GetC(t_3910, "B", ref _ic[1994]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_3910, "to", ref _ic[1997], ((V)(420D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), NewObj(5).Put("armR", ((V)(36D))).Put("pitch", Add((GetC(B_3912, "pitch", ref _ic[1996]) is var _t3913 && Truthy(_t3913) ? _t3913 : ((V)(0D))), ((V)(0.02)))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("open", ((V)(0.4))).V), ((V)("io"))), "to", ref _ic[1998], ((V)(160D)), NewObj(2).Put("open", ((V)(0D))).Put("puff", ((V)(0.6))).V, ((V)("o"))), "osc", ((V)(900D)), ((V)(5D)), NewObj(2).Put("puff", ((V)(0.6))).Put("open", ((V)(0.1))).V, NewObj(2).Put("puff", ((V)(0.2))).Put("open", ((V)(0D))).V, ((V)("l"))), "to", ref _ic[1999], ((V)(260D)), Call(o_10, V.Undef, NewObj(4).Put("smile", ((V)(1D))).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.7))).Put("puff", ((V)(0D))).V, GetC(X_3911, "cheer", ref _ic[1995])), ((V)("o"))), "fx", ref _ic[2000], ((V)("heart")), ((V)("head"))), "wait", ref _ic[2001], ((V)(300D)));
return InvokeC(t_3910, "back", ref _ic[2002], ((V)(420D)));
return default;
}, 2, "eat", false)).Put("new", Fn((V _self3914, int _argc3915, V t_3921, V _a3918, V _a3919, V _a3920, V[] _rest3916) => {
if (_self3914.IsNullish) _self3914 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_3921, "to", ref _ic[2003], ((V)(360D)), Call(o_10, V.Undef, Call(hand_12, V.Undef, ((V)((-1D))), ((V)((-10D))), ((V)((-3D)))), NewObj(2).Put("armL", ((V)(54D))).Put("lx", ((V)(0.6))).V), ((V)("io"))), "wait", ref _ic[2004], ((V)(200D))), "to", ref _ic[2005], ((V)(160D)), NewObj(1).Put("sqz", ((V)(0.4))).V, ((V)("o"))), "to", ref _ic[2006], ((V)(300D)), NewObj(1).Put("sqz", ((V)(0D))).V);
return InvokeC(t_3921, "back", ref _ic[2007], ((V)(380D)));
return default;
}, 1, "new", false)).V;
BB_140 = NewObj(0).V;
Call(build_36, V.Undef, V.Null, NewObj(0).V);
Call(bedBuild_55, V.Undef, V.Null, NewObj(0).V);
Call(waterBuild_74, V.Undef, V.Null, NewObj(0).V);
Call(playBuild_94, V.Undef, V.Null, NewObj(0).V);
Call(bBuild_141, V.Undef, V.Null, NewObj(0).V);
Set(R_8, "HOUSE", NewObj(49).Put("TL", TL_11).Put("BEAT", BEAT_16).Put("ZB", ZB_48).Put("TB", TB_62).Put("SB0", SB0_63).Put("WB0", WB0_64).Put("PB", PB_78).Put("RB", RB_79).Put("CB", CB_84).Put("build", build_36).Put("bedBuild", bedBuild_55).Put("waterBuild", waterBuild_74).Put("playBuild", playBuild_94).Put("bBuild", bBuild_141).Put("hand", hand_12).Put("both", both_13).Put("SIDE", SIDE_14).Put("SIT0", SIT0_17).Put("LNG0", LNG0_18).Put("LIE0", LIE0_40).Put("CURL0", CURL0_41).Put("PROF", PROF_35).Put("BED", BED_54).Put("WAT", WAT_73).Put("PLY", PLY_93).Put("BB", BB_140).Put("ICON", ICON_45).Put("o", o_10).Put("sitdown", sitdown_20).Put("standup", standup_23).Put("enterMove", enterMove_21).Put("exitMove", exitMove_22).Put("bHold", bHold_101).Put("gnd", gnd_96).Put("rside", rside_97).Put("G", G_100).Put("facing", facing_87).Put("win", win_88).Put("ss", ss_25).Put("cl", cl_39).Put("r2", r2_38).Put("shade", shade_42).Put("ci", ci_43).Put("pa", pa_44).Put("lerp", lerp_99).Put("okp", okp_95).Put("LAP", LAP_27).Put("TWO", TWO_26).Put("BATH0", BATH0_56).V);
if (Truthy(GetC(G("window"), "SquishLazy", ref _ic[2008]))) {
InvokeC(GetC(G("window"), "SquishLazy", ref _ic[2010]), "house", ref _ic[2011], GetC(R_8, "HOUSE", ref _ic[2009]));
}
if (Truthy(GetC(G("window"), "HouseCreatures", ref _ic[2012]))) {
InvokeC(GetC(G("window"), "HouseCreatures", ref _ic[2014]), "forEach", ref _ic[2015], Fn((V _arrowThis3929, int _argc3922, V f_3928, V _a3925, V _a3926, V _a3927, V[] _rest3923) => {
return Call(f_3928, V.Undef, GetC(R_8, "HOUSE", ref _ic[2013]));
}, 1, "", true));
}
Set(G("window"), "HouseCreatures", NewObj(1).Put("push", Fn((V _arrowThis3937, int _argc3930, V f_3936, V _a3933, V _a3934, V _a3935, V[] _rest3931) => {
return Call(f_3936, V.Undef, GetC(R_8, "HOUSE", ref _ic[2016]));
}, 1, "push", true)).V);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
