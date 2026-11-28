// house-cx.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_cx_js
    {


        static readonly IC[] _ic = new IC[906];
        public static void Run()
        {
Set(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()));
InvokeC(GetC(G("window"), "HouseCreatures", ref _ic[904]), "push", ref _ic[905], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
V R_10 = default;
V REST_11 = default;
V TL_12 = default;
V BEAT_13 = default;
V hand_14 = default;
V both_15 = default;
V SIDE_16 = default;
V SIT0_17 = default;
V PROF_18 = default;
V BB_19 = default;
V ICON_20 = default;
V o_21 = default;
V sitdown_22 = default;
V standup_23 = default;
V gnd_24 = default;
V rside_25 = default;
V G_26 = default;
V facing_27 = default;
V ss_28 = default;
V cl_29 = default;
V r2_30 = default;
V shade_31 = default;
V ci_32 = default;
V pa_33 = default;
V lerp_34 = default;
V okp_35 = default;
V BATH0_36 = default;
V K_37 = default;
V ST0_38 = default;
V S0_39 = default;
V hold_40 = default;
V flyF_41 = default;
V g0_42 = default;
V mid_43 = default;
V hx_44 = default;
V mixC_45 = default;
V push_46 = default;
V cheer_47 = default;
V frown_48 = default;
V COM_49 = default;
V kickCore_50 = default;
V kickMove_51 = default;
V BW0_52 = default;
V BWB_53 = default;
V DS0_54 = default;
V DSB_55 = default;
V PLATE_56 = default;
V SPONGE_57 = default;
V dishProp_58 = default;
V GR0_59 = default;
V GRB_60 = default;
V TONGS_61 = default;
V PATTY_62 = default;
V grillProp_63 = default;
V TW0_64 = default;
V TWB_65 = default;
V TOAST_66 = default;
V toastMove_67 = default;
V POB_68 = default;
V SP0_69 = default;
V SPB_70 = default;
V splashIn_71 = default;
V splashOut_72 = default;
V shellMove_73 = default;
V PF0_74 = default;
V PFB_75 = default;
V MIC_76 = default;
V micProp_77 = default;
V DJ0_78 = default;
V DJB_79 = default;
V phoneProp_80 = default;
V PB0_81 = default;
V PBB_82 = default;
V DC0_83 = default;
V DCB_84 = default;
V HK0_85 = default;
V HKB_86 = default;
V PADDLE_87 = default;
V PPAD_88 = default;
V puckProp_89 = default;
V BL0_90 = default;
V BLB_91 = default;
V cueProp_92 = default;
V ICX_93 = default;
V GOB_94 = default;
V goalProp_95 = default;
V KP0_96 = default;
V dive_97 = default;
V KPB_98 = default;
V keepProp_99 = default;
V HPB_100 = default;
V hoopProp_101 = default;
V GF0_102 = default;
V GFB_103 = default;
V golfProp_104 = default;
V DMU_105 = default;
V DMB_106 = default;
V AGB_107 = default;
V tossB_108 = default;
V aimB_109 = default;
V tossProp_110 = default;
V PG0_111 = default;
V PGB_112 = default;
V TTB_113 = default;
V HSB_114 = default;
V hopProp_115 = default;
V TU0_116 = default;
V TUB_117 = default;
V FRB_118 = default;
V frisbeeProp_119 = default;
V CX_120 = default;
V cBuild_121 = default;
if (_self2.IsNullish) _self2 = GlobalV;
hold_40 = Fn((V _self122, int _argc123, V B_129, V ord_130, V BK_131, V X_132, V[] _rest124) => {
V t_136 = default;
V v_137 = default;
V bt_138 = default;
V rec_139 = default;
V st_140 = default;
V sig_133 = default;
V gaps_134 = default;
V ex_135 = default;
if (_self122.IsNullish) _self122 = GlobalV;
sig_133 = (_argc123 > 4 ? _rest124[0] : V.Undef);
gaps_134 = (_argc123 > 5 ? _rest124[1] : V.Undef);
ex_135 = (_argc123 > 6 ? _rest124[2] : V.Undef);
t_136 = Call(TL_12, V.Undef, B_129);
v_137 = NewObj(0).V;
InvokeC(Call(K_37, V.Undef, B_129), "forEach", ref _ic[1], Fn((V _arrowThis148, int _argc141, V p_147, V _a144, V _a145, V _a146, V[] _rest142) => {
return SetK(v_137, p_147, GetK(B_129, p_147));
}, 1, "", true));
InvokeC(t_136, "to", ref _ic[2], ((V)(10D)), v_137);
Set(t_136, "B", Call(o_21, V.Undef, REST_11, B_129));
bt_138 = Arr();
rec_139 = NewObj(0).V;
InvokeC(ord_130, "forEach", ref _ic[8], Fn((V _arrowThis157, int _argc149, V n_155, V i_156, V _a153, V _a154, V[] _rest150) => {
V a_158 = default;
InvokeC(t_136, "wait", ref _ic[4], GetIdx(gaps_134, (ToNum(i_156) % ToNum(GetC(gaps_134, "length", ref _ic[3])))));
a_158 = GetC(t_136, "t", ref _ic[5]);
if (SEqS(n_155, "sig")) {
if (!(Truthy(sig_133))) {
return default;
}
Call(sig_133, V.Undef, t_136);
} else {
if (Truthy(GetK(BK_131, n_155))) {
InvokeK(BK_131, n_155, t_136, X_132, rec_139);
} else {
if (Truthy(GetK(BEAT_13, n_155))) {
InvokeK(BEAT_13, n_155, t_136);
} else {
return default;
}
}
}
InvokeC(bt_138, "push", ref _ic[7], Arr(n_155, a_158, GetC(t_136, "t", ref _ic[6])));
return default;
}, 2, "", true));
InvokeC(t_136, "wait", ref _ic[9], ((V)(800D)));
st_140 = InvokeC(t_136, "out", ref _ic[10], Call(o_21, V.Undef, NewObj(3).Put("breathe", ((V)(0.5))).Put("look", (false ? V.True : V.False)).Put("blend", ((V)(420D))).V, (ex_135 is var _t159 && Truthy(_t159) ? _t159 : NewObj(0).V)), (true ? V.True : V.False));
Set(st_140, "beats", bt_138);
Set(st_140, "rec", rec_139);
return st_140;
return default;
}, 7, "hold", false);
cheer_47 = Fn((V _self160, int _argc161, V t_167, V X_168, V ex_169, V _a166, V[] _rest162) => {
V B_170 = default;
V L_171 = default;
V Q_172 = default;
if (_self160.IsNullish) _self160 = GlobalV;
B_170 = GetC(t_167, "B", ref _ic[11]);
L_171 = (GetC(B_170, "lift", ref _ic[12]) is var _t173 && Truthy(_t173) ? _t173 : ((V)(0D)));
Q_172 = (GetC(B_170, "sq", ref _ic[13]) is var _t174 && Truthy(_t174) ? _t174 : ((V)(0D)));
InvokeC(t_167, "to", ref _ic[15], ((V)(260D)), Call(o_21, V.Undef, NewObj(13).Put("armL", ((V)(150D))).Put("armR", ((V)(150D))).Put("hLx", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hLy", ((V)((-4D)))).Put("hRy", ((V)((-4D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.5))).Put("mw", ((V)(1D))).Put("wide", ((V)(0.4))).Put("sq", ((V)((ToNum(Q_172) - 0.04)))).Put("frown", ((V)(0D))).V, (ex_169 is var _t175 && Truthy(_t175) ? _t175 : NewObj(0).V), GetC(X_168, "cheer", ref _ic[14])), ((V)("o")));
if (Truthy(GetC(X_168, "cheerFx", ref _ic[16]))) {
InvokeSpread(t_167, "fx", new ArrBuilder().Spread(GetC(X_168, "cheerFx", ref _ic[17])).V);
} else {
InvokeC(t_167, "fx", ref _ic[18], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
Invoke(InvokeC(InvokeC(InvokeC(t_167, "to", ref _ic[19], ((V)(150D)), NewObj(2).Put("lift", Add(L_171, ((V)(5D)))).Put("sq", ((V)((ToNum(Q_172) - 0.08)))).V, ((V)("o"))), "to", ref _ic[20], ((V)(170D)), NewObj(2).Put("lift", L_171).Put("sq", Add(Q_172, ((V)(0.06)))).V, ((V)("i"))), "to", ref _ic[21], ((V)(150D)), NewObj(1).Put("sq", Q_172).V, ((V)("o"))), "osc", ((V)(800D)), ((V)(3D)), NewObj(2).Put("armL", ((V)(130D))).Put("armR", ((V)(165D))).V, NewObj(2).Put("armL", ((V)(165D))).Put("armR", ((V)(130D))).V, ((V)("io")));
return InvokeC(t_167, "back", ref _ic[22], ((V)(420D)));
return default;
}, 3, "cheer", false);
frown_48 = Fn((V _self176, int _argc177, V t_183, V _a180, V _a181, V _a182, V[] _rest178) => {
V B_184 = default;
V Q_185 = default;
if (_self176.IsNullish) _self176 = GlobalV;
B_184 = GetC(t_183, "B", ref _ic[23]);
Q_185 = (GetC(B_184, "sq", ref _ic[24]) is var _t186 && Truthy(_t186) ? _t186 : ((V)(0D)));
Invoke(InvokeC(InvokeC(InvokeC(t_183, "to", ref _ic[26], ((V)(240D)), NewObj(6).Put("frown", ((V)(0.5))).Put("wide", ((V)(0.6))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.5))).Put("sq", Add(Q_185, ((V)(0.05)))).Put("pitch", ((V)((ToNum((GetC(B_184, "pitch", ref _ic[25]) is var _t187 && Truthy(_t187) ? _t187 : ((V)(0D)))) - 0.1)))).V, ((V)("o"))), "wait", ref _ic[27], ((V)(600D))), "to", ref _ic[28], ((V)(260D)), NewObj(7).Put("frown", ((V)(0D))).Put("sqz", ((V)(0.6))).Put("hap", ((V)(0.8))).Put("smile", ((V)(1D))).Put("wide", ((V)(0D))).Put("open", ((V)(0.25))).Put("mw", ((V)(1D))).V, ((V)("o"))), "osc", ((V)(700D)), ((V)(3D)), NewObj(1).Put("sq", Add(Q_185, ((V)(0.03)))).V, NewObj(1).Put("sq", Q_185).V, ((V)("o")));
return InvokeC(t_183, "back", ref _ic[29], ((V)(380D)));
return default;
}, 1, "frown", false);
kickCore_50 = Fn((V _self188, int _argc189, V t_195, V X_196, V _a193, V _a194, V[] _rest190) => {
V ks_197 = default;
V hit_198 = default;
if (_self188.IsNullish) _self188 = GlobalV;
ks_197 = (GetC(X_196, "ks", ref _ic[30]) is var _t199 && Truthy(_t199) ? _t199 : ((V)("foot")));
hit_198 = V.Undef;
if (SEqS(ks_197, "head")) {
InvokeC(InvokeC(t_195, "to", ref _ic[31], ((V)(300D)), NewObj(4).Put("pitch", ((V)(0.12))).Put("lean", ((V)((-1D)))).Put("sq", ((V)(0.08))).Put("lift", ((V)((-0.6)))).V, ((V)("io"))), "to", ref _ic[32], ((V)(140D)), NewObj(5).Put("pitch", ((V)((-0.34)))).Put("lean", ((V)(1.6))).Put("sq", ((V)((-0.06)))).Put("lift", ((V)(2.4))).Put("close", ((V)(1D))).V, ((V)("o")));
hit_198 = GetC(t_195, "t", ref _ic[33]);
InvokeC(InvokeC(t_195, "fx", ref _ic[34], ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _ic[35], ((V)(260D)), NewObj(5).Put("pitch", ((V)(0D))).Put("lean", ((V)(0.4))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.04))).Put("close", ((V)(0D))).V, ((V)("io")));
} else {
if (SEqS(ks_197, "tail")) {
InvokeC(InvokeC(t_195, "to", ref _ic[36], ((V)(320D)), NewObj(4).Put("spin", ((V)((-40D)))).Put("sq", ((V)(0.06))).Put("wag", ((V)((-20D)))).Put("tsw", ((V)((-0.6)))).V, ((V)("io"))), "to", ref _ic[37], ((V)(220D)), NewObj(4).Put("spin", ((V)(150D))).Put("wag", ((V)(34D))).Put("tsw", ((V)(1D))).Put("sq", ((V)((-0.04)))).V, ((V)("o")));
hit_198 = ((V)((ToNum(GetC(t_195, "t", ref _ic[38])) - 80D)));
InvokeC(InvokeC(t_195, "fx", ref _ic[39], ((V)("splash")), ((V)("body")), ((V)(2D))), "to", ref _ic[40], ((V)(420D)), NewObj(4).Put("spin", ((V)(0D))).Put("wag", ((V)(0D))).Put("tsw", ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("io")));
} else {
if (SEqS(ks_197, "body")) {
InvokeC(InvokeC(t_195, "to", ref _ic[41], ((V)(320D)), NewObj(4).Put("x", ((V)((-1.6)))).Put("tilt", ((V)((-6D)))).Put("sq", ((V)(0.1))).Put("lean", ((V)((-0.8)))).V, ((V)("io"))), "to", ref _ic[42], ((V)(150D)), NewObj(5).Put("x", ((V)(2.4))).Put("tilt", ((V)(8D))).Put("sq", ((V)((-0.08)))).Put("lean", ((V)(1.4))).Put("lift", ((V)(2D))).V, ((V)("o")));
hit_198 = GetC(t_195, "t", ref _ic[43]);
InvokeC(InvokeC(t_195, "fx", ref _ic[44], ((V)("dust")), ((V)("belly")), ((V)(3D))), "to", ref _ic[45], ((V)(300D)), NewObj(5).Put("x", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0.04))).Put("lean", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("i")));
} else {
if (SEqS(ks_197, "flip")) {
InvokeC(InvokeC(t_195, "to", ref _ic[46], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-2D)))), NewObj(3).Put("armR", ((V)(70D))).Put("lean", ((V)((-0.8)))).Put("tilt", ((V)((-3D)))).V), ((V)("io"))), "to", ref _ic[47], ((V)(150D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(4D))), NewObj(4).Put("armR", ((V)(18D))).Put("lean", ((V)(1.2))).Put("tilt", ((V)(4D))).Put("sq", ((V)((-0.04)))).V), ((V)("o")));
hit_198 = GetC(t_195, "t", ref _ic[48]);
InvokeC(t_195, "to", ref _ic[49], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), NewObj(4).Put("armR", ((V)(20D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).V), ((V)("io")));
} else {
InvokeC(InvokeC(t_195, "to", ref _ic[50], ((V)(300D)), NewObj(6).Put("lean", ((V)((-1D)))).Put("footR", ((V)(0.4))).Put("armL", ((V)(50D))).Put("armR", ((V)(4D))).Put("sq", ((V)(0.06))).Put("tilt", ((V)((-2D)))).V, ((V)("io"))), "to", ref _ic[51], ((V)(130D)), NewObj(7).Put("lean", ((V)(1.4))).Put("footR", ((V)(3.6))).Put("armL", ((V)(10D))).Put("armR", ((V)(64D))).Put("sq", ((V)((-0.05)))).Put("lift", ((V)(1.4))).Put("tilt", ((V)(3D))).V, ((V)("o")));
hit_198 = ((V)((ToNum(GetC(t_195, "t", ref _ic[52])) - 30D)));
InvokeC(InvokeC(t_195, "fx", ref _ic[53], ((V)("dust")), ((V)("footR")), ((V)(3D))), "to", ref _ic[54], ((V)(280D)), NewObj(7).Put("footR", ((V)(0D))).Put("lean", ((V)(0.3))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.03))).Put("tilt", ((V)(0D))).Put("armL", ((V)(20D))).Put("armR", ((V)(20D))).V, ((V)("io")));
}
}
}
}
return hit_198;
return default;
}, 2, "kickCore", false);
kickMove_51 = Fn((V _self200, int _argc201, V X_207, V _a204, V _a205, V _a206, V[] _rest202) => {
V t_208 = default;
V hit_209 = default;
V st_210 = default;
if (_self200.IsNullish) _self200 = GlobalV;
t_208 = Call(TL_12, V.Undef, REST_11);
Set(t_208, "B", Call(o_21, V.Undef, REST_11));
InvokeC(t_208, "to", ref _ic[55], ((V)(320D)), NewObj(6).Put("lx", ((V)(0.7))).Put("ly", ((V)(0.6))).Put("pitch", ((V)((-0.1)))).Put("sqz", ((V)(0.3))).Put("smile", ((V)(0.8))).Put("hap", ((V)(0.5))).V, ((V)("io")));
hit_209 = Call(kickCore_50, V.Undef, t_208, X_207);
InvokeC(InvokeC(t_208, "to", ref _ic[56], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-15D)))), NewObj(8).Put("armR", ((V)(118D))).Put("lx", ((V)(0.9))).Put("ly", ((V)((-0.3)))).Put("htilt", ((V)(6D))).Put("wide", ((V)(0.5))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.6))).Put("sqz", ((V)(0D))).V), ((V)("io"))), "wait", ref _ic[57], ((V)(700D)));
InvokeC(InvokeC(InvokeC(t_208, "to", ref _ic[59], ((V)(240D)), Call(o_21, V.Undef, NewObj(13).Put("armR", ((V)(150D))).Put("armL", ((V)(150D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)((-4D)))).Put("hLy", ((V)((-4D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("sqz", ((V)(0.7))).Put("open", ((V)(0.4))).Put("mw", ((V)(1D))).Put("htilt", ((V)(0D))).Put("wide", ((V)(0D))).Put("lx", ((V)(0.4))).V, GetC(X_207, "cheer", ref _ic[58])), ((V)("o"))), "to", ref _ic[60], ((V)(140D)), NewObj(2).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.06)))).V, ((V)("o"))), "to", ref _ic[61], ((V)(160D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i")));
InvokeC(t_208, "back", ref _ic[62], ((V)(420D)));
st_210 = InvokeC(t_208, "out", ref _ic[63], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(180D))).V);
Set(st_210, "hit", hit_209);
return st_210;
return default;
}, 1, "kickMove", false);
dishProp_58 = Fn((V _self211, int _argc212, V st_218, V _a215, V _a216, V _a217, V[] _rest213) => {
V R0_219 = default;
if (_self211.IsNullish) _self211 = GlobalV;
R0_219 = GetC(st_218, "rec", ref _ic[64]);
return Fn((V _arrowThis228, int _argc220, V I_226, V tt_227, V _a224, V _a225, V[] _rest221) => {
V W_229 = default;
V f0_230 = default;
double tl_231 = 0;
V gx_232 = default;
V gy_233 = default;
V sx_234 = default;
double sy_235 = 0;
V Sk_236 = default;
V done_237 = default;
V cur_238 = default;
V last_239 = default;
V scr_240 = default;
V dirt_241 = default;
JsStrBuf h_242 = null;
W_229 = GetC(I_226, "W", ref _ic[65]);
if (((!(Truthy(W_229)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_229, "pawL", ref _ic[66]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_229, "pawR", ref _ic[67])))))) {
return ((V)(""));
}
f0_230 = Call(facing_27, V.Undef, I_226);
if (LtN(f0_230, 0.02)) {
return ((V)(""));
}
tl_231 = (ToNum(tt_227) % ToNum(GetC(st_218, "loop", ref _ic[68])));
{ Tup _t243 = CallT(g0_42, V.Undef, I_226).Listed();
gx_232 = _t243.Get(0);
gy_233 = _t243.Get(1);
}
sx_234 = Add(Call(rside_25, V.Undef, I_226, gx_232), ((V)(4D)));
sy_235 = (ToNum(gy_233) - 22D);
Sk_236 = (GetC(R0_219, "st", ref _ic[69]) is var _t244 && Truthy(_t244) ? _t244 : Arr());
done_237 = GetC(InvokeC(Sk_236, "filter", ref _ic[70], Fn((V _arrowThis252, int _argc245, V q_251, V _a248, V _a249, V _a250, V[] _rest246) => {
return (Ge(((V)(tl_231)), GetIdx(q_251, 1D)) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[71]);
cur_238 = InvokeC(Sk_236, "find", ref _ic[72], Fn((V _arrowThis260, int _argc253, V q_259, V _a256, V _a257, V _a258, V[] _rest254) => {
return ((Ge(((V)(tl_231)), GetIdx(q_259, 0D)) && Lt(((V)(tl_231)), Add(GetIdx(q_259, 1D), ((V)(500D))))) ? V.True : V.False);
}, 1, "", true));
last_239 = ((V)(0D));
InvokeC(Sk_236, "forEach", ref _ic[73], Fn((V _arrowThis268, int _argc261, V q_267, V _a264, V _a265, V _a266, V[] _rest262) => {
if (Ge(((V)(tl_231)), GetIdx(q_267, 1D))) {
last_239 = GetIdx(q_267, 1D);
}
return default;
}, 1, "", true));
scr_240 = ((V)(0D));
InvokeC((GetC(R0_219, "sc", ref _ic[74]) is var _t281 && Truthy(_t281) ? _t281 : Arr()), "forEach", ref _ic[75], Fn((V _arrowThis280, int _argc269, V _a271, V _a272, V _a273, V _a274, V[] _rest270) => {
V a_277 = default;
V b_279 = default;
{ V _t275 = ListOf(_a271);
{ V _t276 = GetIdx(_t275, 0D);
a_277 = _t276; }
{ V _t278 = GetIdx(_t275, 1D);
b_279 = _t278; }
}
if ((Gt(b_279, last_239) && LtN(a_277, tl_231))) {
scr_240 = Add(scr_240, Call(cl_29, V.Undef, ((V)(((Min(tl_231, ToNum(b_279)) - Max(ToNum(a_277), ToNum(last_239))) / (ToNum(b_279) - ToNum(a_277))))), ((V)(0D)), ((V)(1D))));
}
return default;
}, 1, "", true));
dirt_241 = Call(cl_29, V.Undef, ((V)((1D - (ToNum(scr_240) * 0.75)))), ((V)(0D)), ((V)(1D)));
h_242 = JsStrBuf.Local("");
{
double i_282 = 0;
i_282 = 0D;
while (true) {
if (!(Lt(((V)(i_282)), done_237))) break;
h_242.V(Call(G_26, V.Undef, sx_234, ((V)((sy_235 - (i_282 * 1.8)))), ((V)(0D)), ((V)(2.3)), Call(PLATE_56, V.Undef, ((V)(0D)))));
i_282++;
}
}
if (Truthy((cur_238 is var _t284 && !Truthy(_t284) ? _t284 : (Lt(((V)(tl_231)), GetIdx(cur_238, 1D)) ? V.True : V.False)))) {
V u_285 = default;
u_285 = Call(ss_28, V.Undef, ((V)(((tl_231 - ToNum(GetIdx(cur_238, 0D))) / (ToNum(GetIdx(cur_238, 1D)) - ToNum(GetIdx(cur_238, 0D)))))));
h_242.V(Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetIdx(GetC(W_229, "pawL", ref _ic[76]), 0D), sx_234, u_285), Call(lerp_34, V.Undef, ((V)((ToNum(GetIdx(GetC(W_229, "pawL", ref _ic[77]), 1D)) - 1D))), ((V)((sy_235 - (ToNum(done_237) * 1.8)))), u_285), ((V)(0D)), ((V)(2.3)), Call(PLATE_56, V.Undef, ((V)(0D))), f0_230));
} else {
V fi_286 = default;
fi_286 = (Truthy(cur_238) ? Call(ss_28, V.Undef, ((V)((((tl_231 - ToNum(GetIdx(cur_238, 1D))) - 200D) / 300D)))) : ((V)(1D)));
if (GtN(fi_286, 0.02)) {
h_242.V(Call(G_26, V.Undef, GetIdx(GetC(W_229, "pawL", ref _ic[78]), 0D), ((V)((ToNum(GetIdx(GetC(W_229, "pawL", ref _ic[79]), 1D)) - 1D))), ((V)((-8D))), ((V)((2.3 * (0.6 + (0.4 * ToNum(fi_286)))))), Call(PLATE_56, V.Undef, dirt_241), ((V)((ToNum(f0_230) * ToNum(fi_286))))));
}
}
return ((V)(JsStrBuf.Begin().S(h_242.Str).V(Call(G_26, V.Undef, GetIdx(GetC(W_229, "pawR", ref _ic[80]), 0D), ((V)((ToNum(GetIdx(GetC(W_229, "pawR", ref _ic[81]), 1D)) - 1D))), ((V)(10D)), ((V)(2.1)), SPONGE_57, f0_230)).End()));
return default;
}, 2, "", true);
return default;
}, 1, "dishProp", false);
grillProp_63 = Fn((V _self287, int _argc288, V st_294, V _a291, V _a292, V _a293, V[] _rest289) => {
V R0_295 = default;
double TL0_296 = 0;
double an_297 = 0;
if (_self287.IsNullish) _self287 = GlobalV;
R0_295 = GetC(st_294, "rec", ref _ic[82]);
TL0_296 = (13D * 1.75);
an_297 = (((-14D) * System.Math.PI) / 180D);
return Fn((V _arrowThis306, int _argc298, V I_304, V tt_305, V _a302, V _a303, V[] _rest299) => {
V W_307 = default;
V f0_308 = default;
double tl_309 = 0;
V p_310 = default;
Tup tip_311 = default;
V gy_312 = default;
V ck_313 = default;
V sv_314 = default;
V fl_315 = default;
V h_316 = default;
W_307 = GetC(I_304, "W", ref _ic[83]);
if ((!(Truthy(W_307)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_307, "pawR", ref _ic[84])))))) {
return ((V)(""));
}
f0_308 = Call(facing_27, V.Undef, I_304);
if (LtN(f0_308, 0.02)) {
return ((V)(""));
}
tl_309 = (ToNum(tt_305) % ToNum(GetC(st_294, "loop", ref _ic[85])));
p_310 = GetC(W_307, "pawR", ref _ic[86]);
tip_311 = new Tup(Add(GetIdx(p_310, 0D), ((V)((TL0_296 * FdLibm.Cos(an_297))))), Add(GetIdx(p_310, 1D), ((V)((TL0_296 * FdLibm.Sin(an_297))))));
gy_312 = Add(GetIdx(p_310, 1D), ((V)(5D)));
ck_313 = Call(cl_29, V.Undef, ((V)((tl_309 / (ToNum(GetC(st_294, "loop", ref _ic[87])) * 0.8)))), ((V)(0D)), ((V)(1D)));
sv_314 = InvokeC((GetC(R0_295, "sv", ref _ic[88]) is var _t325 && Truthy(_t325) ? _t325 : Arr()), "find", ref _ic[89], Fn((V _arrowThis324, int _argc317, V q_323, V _a320, V _a321, V _a322, V[] _rest318) => {
return ((Ge(((V)(tl_309)), GetIdx(q_323, 0D)) && Lt(((V)(tl_309)), Add(GetIdx(q_323, 1D), ((V)(300D))))) ? V.True : V.False);
}, 1, "", true));
fl_315 = InvokeC((GetC(R0_295, "fl", ref _ic[90]) is var _t334 && Truthy(_t334) ? _t334 : Arr()), "find", ref _ic[91], Fn((V _arrowThis333, int _argc326, V a_332, V _a329, V _a330, V _a331, V[] _rest327) => {
return ((Ge(((V)(tl_309)), a_332) && Lt(((V)(tl_309)), Add(a_332, ((V)(800D))))) ? V.True : V.False);
}, 1, "", true));
h_316 = Call(G_26, V.Undef, Add(tip_311.Get(0), ((V)(12D))), gy_312, ((V)(0D)), ((V)(2D)), Call(PATTY_62, V.Undef, ((V)((ToNum(ck_313) * 0.8)))), f0_308);
if (Truthy(sv_314)) {
h_316 = Add(h_316, Call(G_26, V.Undef, tip_311.Get(0), Add(tip_311.Get(1), ((V)(0.6))), ((V)(0D)), ((V)(2D)), Call(PATTY_62, V.Undef, ((V)(1D))), f0_308));
} else {
if (!fl_315.IsNullish) {
double u_335 = 0;
u_335 = ((tl_309 - ToNum(fl_315)) / 800D);
h_316 = Add(h_316, Call(G_26, V.Undef, Add(tip_311.Get(0), ((V)(1D))), ((V)((ToNum(Call(lerp_34, V.Undef, Add(tip_311.Get(1), ((V)(1D))), gy_312, ((V)(u_335)))) - (FdLibm.Sin((System.Math.PI * u_335)) * 16D)))), ((V)((360D * ToNum(Call(ss_28, V.Undef, ((V)(u_335))))))), ((V)(2D)), Call(PATTY_62, V.Undef, ck_313), f0_308));
} else {
h_316 = Add(h_316, Call(G_26, V.Undef, Add(tip_311.Get(0), ((V)(1D))), gy_312, ((V)(0D)), ((V)(2D)), Call(PATTY_62, V.Undef, ck_313), f0_308));
}
}
return Add(Call(G_26, V.Undef, GetIdx(p_310, 0D), GetIdx(p_310, 1D), ((V)((-14D))), ((V)(1.75)), TONGS_61, f0_308), h_316);
return default;
}, 2, "", true);
return default;
}, 1, "grillProp", false);
toastMove_67 = Fn((V _self336, int _argc337, V X_343, V _a340, V _a341, V _a342, V[] _rest338) => {
V t_344 = default;
V c_345 = default;
V st_346 = default;
if (_self336.IsNullish) _self336 = GlobalV;
t_344 = Call(TL_12, V.Undef, TW0_64);
Set(t_344, "B", Call(o_21, V.Undef, REST_11, TW0_64));
InvokeC(InvokeC(t_344, "to", ref _ic[92], ((V)(90D)), NewObj(9).Put("wide", ((V)(1D))).Put("open", ((V)(0.5))).Put("mw", ((V)(0.5))).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.08)))).Put("armL", ((V)(90D))).Put("armR", ((V)(90D))).Put("lx", ((V)(0.9))).Put("ly", ((V)((-0.6)))).V, ((V)("o"))), "to", ref _ic[93], ((V)(200D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i")));
InvokeC(t_344, "to", ref _ic[94], ((V)(260D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)((-11D)))), NewObj(4).Put("armL", ((V)(56D))).Put("armR", ((V)(56D))).Put("ly", ((V)((-0.4)))).Put("lx", ((V)(0.3))).V), ((V)("io")));
c_345 = GetC(t_344, "t", ref _ic[95]);
InvokeC(t_344, "to", ref _ic[96], ((V)(120D)), NewObj(1).Put("sq", ((V)(0.06))).V, ((V)("i")));
InvokeC(Invoke(t_344, "osc", ((V)(1000D)), ((V)(5D)), NewObj(4).Put("hLx", ((V)(12D))).Put("hRx", ((V)((-6D)))).Put("sqz", ((V)(0.8))).Put("tilt", ((V)(2D))).V, NewObj(3).Put("hLx", ((V)(6D))).Put("hRx", ((V)((-12D)))).Put("tilt", ((V)((-2D)))).V, ((V)("l"))), "fx", ref _ic[97], ((V)("sweat")), ((V)("head")), ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[98], ((V)(200D)), NewObj(5).Put("puff", ((V)(0.8))).Put("open", ((V)(0D))).Put("sqz", ((V)(0D))).Put("ly", ((V)(0.3))).Put("lx", ((V)(0D))).V), "to", ref _ic[99], ((V)(160D)), NewObj(3).Put("puff", ((V)(0D))).Put("open", ((V)(0.4))).Put("mw", ((V)(0.45))).V, ((V)("o"))), "fx", ref _ic[100], ((V)("gust")), ((V)("mouth")), ((V)(1D))), "to", ref _ic[101], ((V)(200D)), NewObj(2).Put("puff", ((V)(0.7))).Put("open", ((V)(0D))).V), "to", ref _ic[102], ((V)(160D)), NewObj(2).Put("puff", ((V)(0D))).Put("open", ((V)(0.4))).V, ((V)("o"))), "fx", ref _ic[103], ((V)("gust")), ((V)("mouth")), ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_344, "to", ref _ic[105], ((V)(260D)), Call(o_21, V.Undef, NewObj(7).Put("sqz", ((V)(0.7))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("mw", ((V)(1D))).Put("wide", ((V)(0D))).Put("tilt", ((V)(0D))).V, GetC(X_343, "cheer", ref _ic[104])), ((V)("o"))), "fx", ref _ic[106], ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _ic[107], ((V)(300D)));
st_346 = InvokeC(t_344, "out", ref _ic[108], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(160D))).V);
Set(st_346, "prop", Fn((V _arrowThis355, int _argc347, V I_353, V tt_354, V _a351, V _a352, V[] _rest348) => {
V W_356 = default;
double f0_357 = 0;
Tup m_358 = default;
V gx_359 = default;
Tup s0_360 = default;
V x_361 = default;
double y_362 = 0;
double r_363 = 0;
W_356 = GetC(I_353, "W", ref _ic[109]);
if ((!(Truthy(W_356)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_356, "pawR", ref _ic[110])))))) {
return ((V)(""));
}
f0_357 = Max(0.35, ToNum(Call(facing_27, V.Undef, I_353)));
m_358 = CallT(mid_43, V.Undef, W_356);
{ Tup _t364 = CallT(g0_42, V.Undef, I_353).Listed();
gx_359 = _t364.Get(0);
}
s0_360 = new Tup(Add(Call(rside_25, V.Undef, I_353, gx_359), ((V)(2D))), ((V)((ToNum(GetIdx(GetC(W_356, "pawR", ref _ic[111]), 1D)) - 8D))));
x_361 = m_358.Get(0);
y_362 = (ToNum(m_358.Get(1)) - 3D);
r_363 = 0D;
if (Lt(tt_354, c_345)) {
V u_365 = default;
u_365 = Call(cl_29, V.Undef, ((V)((ToNum(tt_354) / ToNum(c_345)))), ((V)(0D)), ((V)(1D)));
x_361 = Call(lerp_34, V.Undef, s0_360.Get(0), m_358.Get(0), u_365);
y_362 = (ToNum(Call(lerp_34, V.Undef, s0_360.Get(1), ((V)((ToNum(m_358.Get(1)) - 3D))), u_365)) - (FdLibm.Sin((System.Math.PI * ToNum(u_365))) * 24D));
r_363 = (400D * ToNum(u_365));
}
return Call(G_26, V.Undef, x_361, ((V)(y_362)), ((V)(r_363)), ((V)(2.6)), TOAST_66, ((V)(f0_357)));
return default;
}, 2, "", true));
return st_346;
return default;
}, 1, "toastMove", false);
splashIn_71 = Fn((V _self366, int _argc367, V B_373, V P_374, V _a371, V _a372, V[] _rest368) => {
V t_375 = default;
V v_376 = default;
if (_self366.IsNullish) _self366 = GlobalV;
t_375 = Call(TL_12, V.Undef, REST_11);
Set(t_375, "B", Call(o_21, V.Undef, REST_11));
if (SEqS(GetC(P_374, "dn", ref _ic[112]), "float")) {
InvokeC(InvokeC(t_375, "to", ref _ic[113], ((V)(300D)), NewObj(2).Put("lift", ((V)(6D))).Put("sq", ((V)((-0.04)))).V, ((V)("o"))), "to", ref _ic[114], ((V)(500D)), Call(o_21, V.Undef, B_373, NewObj(1).Put("lift", ((V)(0D))).V), ((V)("s")));
} else {
InvokeC(InvokeC(InvokeC(InvokeC(t_375, "to", ref _ic[116], ((V)(160D)), NewObj(3).Put("sq", ((V)(0.12))).Put("armL", ((V)((-6D)))).Put("armR", ((V)((-6D)))).V, ((V)("io"))), "to", ref _ic[117], ((V)(240D)), NewObj(5).Put("lift", ((V)(8D))).Put("sq", ((V)((-0.1)))).Put("footR", ((V)(2.4))).Put("armL", ((V)(50D))).Put("armR", ((V)(50D))).V, ((V)("o"))), "to", ref _ic[118], ((V)(220D)), Call(o_21, V.Undef, B_373, NewObj(2).Put("lift", ((V)(0D))).Put("sq", Add((GetC(B_373, "sq", ref _ic[115]) is var _t377 && Truthy(_t377) ? _t377 : ((V)(0D))), ((V)(0.1)))).V), ((V)("i"))), "fx", ref _ic[119], ((V)("splash")), ((V)("body")), ((V)(7D)));
}
v_376 = NewObj(0).V;
InvokeC(Call(K_37, V.Undef, B_373), "forEach", ref _ic[120], Fn((V _arrowThis385, int _argc378, V p_384, V _a381, V _a382, V _a383, V[] _rest379) => {
return SetK(v_376, p_384, GetK(B_373, p_384));
}, 1, "", true));
InvokeC(t_375, "to", ref _ic[121], ((V)(220D)), v_376, ((V)("io")));
return InvokeC(t_375, "out", ref _ic[122], NewObj(2).Put("next", ((V)("splash"))).Put("blend", ((V)(180D))).V);
return default;
}, 2, "splashIn", false);
splashOut_72 = Fn((V _self386, int _argc387, V B_393, V _a390, V _a391, V _a392, V[] _rest388) => {
V t_394 = default;
V z_395 = default;
if (_self386.IsNullish) _self386 = GlobalV;
t_394 = Call(TL_12, V.Undef, B_393);
Set(t_394, "B", Call(o_21, V.Undef, REST_11, B_393));
InvokeC(InvokeC(InvokeC(t_394, "to", ref _ic[123], ((V)(300D)), NewObj(6).Put("wd", ((V)(0.2))).Put("sk", ((V)(1D))).Put("lift", ((V)(1D))).Put("sq", ((V)((-0.04)))).Put("armL", ((V)(60D))).Put("armR", ((V)(60D))).V, ((V)("io"))), "to", ref _ic[124], ((V)(220D)), NewObj(6).Put("lift", ((V)(8D))).Put("wd", ((V)(0D))).Put("sk", ((V)(0D))).Put("sit", ((V)(0D))).Put("footL", ((V)(2D))).Put("sq", ((V)((-0.08)))).V, ((V)("o"))), "fx", ref _ic[125], ((V)("drop")), ((V)("body")), ((V)(5D)));
z_395 = NewObj(0).V;
InvokeC(Call(K_37, V.Undef, B_393), "forEach", ref _ic[126], Fn((V _arrowThis403, int _argc396, V p_402, V _a399, V _a400, V _a401, V[] _rest397) => {
return SetK(z_395, p_402, (GetK(REST_11, p_402) is var _t404 && Truthy(_t404) ? _t404 : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_394, "to", ref _ic[127], ((V)(240D)), Call(o_21, V.Undef, z_395, NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).V), ((V)("i"))), "to", ref _ic[128], ((V)(140D)), NewObj(1).Put("sq", ((V)(0D))).V, ((V)("io"))), "osc", ((V)(700D)), ((V)(5D)), NewObj(3).Put("x", ((V)(1.2))).Put("tilt", ((V)(5D))).Put("sqz", ((V)(0.8))).V, NewObj(3).Put("x", ((V)((-1.2)))).Put("tilt", ((V)((-5D)))).Put("sqz", ((V)(0.8))).V, ((V)("l"))), "fx", ref _ic[129], ((V)("drop")), ((V)("body")), ((V)(6D))), "to", ref _ic[130], ((V)(200D)), NewObj(5).Put("x", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sqz", ((V)(0D))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.8))).V, ((V)("o")));
InvokeC(t_394, "back", ref _ic[131], ((V)(260D)));
return InvokeC(t_394, "out", ref _ic[132], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(160D))).V);
return default;
}, 1, "splashOut", false);
shellMove_73 = Fn((V _self405, int _argc406, V X_412, V _a409, V _a410, V _a411, V[] _rest407) => {
V t_413 = default;
V g_414 = default;
V k_415 = default;
V st_416 = default;
if (_self405.IsNullish) _self405 = GlobalV;
t_413 = Call(TL_12, V.Undef, REST_11);
Set(t_413, "B", Call(o_21, V.Undef, REST_11));
InvokeC(InvokeC(InvokeC(t_413, "to", ref _ic[133], ((V)(300D)), NewObj(4).Put("lx", ((V)(0.4))).Put("ly", ((V)(0.9))).Put("pitch", ((V)((-0.16)))).Put("wide", ((V)(0.5))).V, ((V)("io"))), "to", ref _ic[134], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(10D))), NewObj(6).Put("pitch", ((V)((-0.42)))).Put("ly", ((V)(1D))).Put("sq", ((V)(0.1))).Put("lean", ((V)(0.5))).Put("armR", ((V)(12D))).Put("tilt", ((V)(2D))).V), ((V)("io"))), "wait", ref _ic[135], ((V)(160D)));
g_414 = GetC(t_413, "t", ref _ic[136]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_413, "to", ref _ic[137], ((V)(160D)), NewObj(1).Put("sqz", ((V)(0.3))).V), "to", ref _ic[138], ((V)(420D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-10D)))), NewObj(12).Put("armR", ((V)(48D))).Put("pitch", ((V)(0.08))).Put("ly", ((V)((-0.1)))).Put("lx", ((V)(0.3))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("wide", ((V)(0.8))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.6))).Put("htilt", ((V)(8D))).Put("sqz", ((V)(0D))).V), ((V)("io"))), "wait", ref _ic[139], ((V)(500D))), "to", ref _ic[140], ((V)(300D)), NewObj(2).Put("htilt", ((V)((-6D)))).Put("lx", ((V)((-0.3)))).V, ((V)("io"))), "wait", ref _ic[141], ((V)(300D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_413, "to", ref _ic[142], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-16D)))), NewObj(7).Put("armR", ((V)(112D))).Put("htilt", ((V)((-12D)))).Put("close", ((V)(0.7))).Put("smile", ((V)(1D))).Put("open", ((V)(0D))).Put("wide", ((V)(0D))).Put("mw", ((V)(1D))).V), ((V)("io"))), "fx", ref _ic[143], ((V)("note")), ((V)("head")), ((V)(1D))), "wait", ref _ic[144], ((V)(900D))), "fx", ref _ic[145], ((V)("bubble")), ((V)("head")), ((V)(1D)));
InvokeC(t_413, "to", ref _ic[147], ((V)(360D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)(3D))), NewObj(7).Put("armL", ((V)(18D))).Put("armR", ((V)(18D))).Put("htilt", ((V)(0D))).Put("close", ((V)(0.4))).Put("blush", ((V)(0.7))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, GetC(X_412, "cheer", ref _ic[146])), ((V)("io")));
k_415 = GetC(t_413, "t", ref _ic[148]);
Invoke(InvokeC(t_413, "fx", ref _ic[149], ((V)("heart")), ((V)("head")), ((V)(2D))), "osc", ((V)(700D)), ((V)(3D)), NewObj(2).Put("sq", ((V)(0.04))).Put("tilt", ((V)(2D))).V, NewObj(2).Put("sq", ((V)(0D))).Put("tilt", ((V)((-2D)))).V, ((V)("s")));
InvokeC(InvokeC(t_413, "to", ref _ic[150], ((V)(140D)), NewObj(2).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.06)))).V, ((V)("o"))), "to", ref _ic[151], ((V)(160D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i")));
InvokeC(t_413, "back", ref _ic[152], ((V)(420D)));
st_416 = InvokeC(t_413, "out", ref _ic[153], NewObj(2).Put("next", ((V)("idle"))).Put("blend", ((V)(180D))).V);
Set(st_416, "prop", Fn((V _arrowThis425, int _argc417, V I_423, V tt_424, V _a421, V _a422, V[] _rest418) => {
V W_426 = default;
double f0_427 = 0;
Tup Bp_428 = default;
V x_429 = default;
V y_430 = default;
double op_431 = 0;
W_426 = GetC(I_423, "W", ref _ic[154]);
if (((!(Truthy(W_426)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_426, "pawR", ref _ic[155]))))) || Lt(tt_424, g_414))) {
return ((V)(""));
}
f0_427 = Max(0.3, ToNum(Call(facing_27, V.Undef, I_423)));
Bp_428 = (Truthy(Call(okp_35, V.Undef, GetC(W_426, "belly", ref _ic[156]))) ? Tup.Of(GetC(W_426, "belly", ref _ic[157])) : new Tup(((V)(50D)), ((V)(80D))));
x_429 = GetIdx(GetC(W_426, "pawR", ref _ic[158]), 0D);
y_430 = ((V)((ToNum(GetIdx(GetC(W_426, "pawR", ref _ic[159]), 1D)) - 2.5)));
op_431 = f0_427;
if (Gt(tt_424, k_415)) {
V u_432 = default;
u_432 = Call(ss_28, V.Undef, ((V)(((ToNum(tt_424) - ToNum(k_415)) / 600D))));
x_429 = Call(lerp_34, V.Undef, x_429, Bp_428.Get(0), u_432);
y_430 = Call(lerp_34, V.Undef, y_430, Bp_428.Get(1), u_432);
op_431 = (op_431 * (1D - ToNum(Call(ss_28, V.Undef, ((V)((((ToNum(tt_424) - ToNum(k_415)) - 400D) / 500D)))))));
}
return ((op_431 < 0.02) ? ((V)("")) : Call(G_26, V.Undef, x_429, y_430, ((V)((-10D))), ((V)(2.4)), (GetC(ICON_20, "shell", ref _ic[160]) is var _t433 && Truthy(_t433) ? _t433 : GetC(ICON_20, "star", ref _ic[161])), ((V)(op_431))));
return default;
}, 2, "", true));
return st_416;
return default;
}, 1, "shellMove", false);
puckProp_89 = Fn((V _self434, int _argc435, V st_441, V col_442, V pong_443, V _a440, V[] _rest436) => {
V R0_444 = default;
V PD_445 = default;
if (_self434.IsNullish) _self434 = GlobalV;
R0_444 = GetC(st_441, "rec", ref _ic[162]);
PD_445 = (Truthy(pong_443) ? Call(PPAD_88, V.Undef, col_442) : Call(PADDLE_87, V.Undef, col_442));
return Fn((V _arrowThis454, int _argc446, V I_452, V tt_453, V _a450, V _a451, V[] _rest447) => {
V W_455 = default;
double f0_456 = 0;
double tl_457 = 0;
V p_458 = default;
V HS_459 = default;
V h0_460 = default;
V h1_461 = default;
double Tm_462 = 0;
double FAR_463 = 0;
double T_464 = 0;
V d_465 = default;
double op_466 = 0;
double u_467 = 0;
JsStrBuf h_468 = null;
W_455 = GetC(I_452, "W", ref _ic[163]);
if ((!(Truthy(W_455)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_455, "pawR", ref _ic[164])))))) {
return ((V)(""));
}
f0_456 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_452)));
tl_457 = (ToNum(tt_453) % ToNum(GetC(st_441, "loop", ref _ic[165])));
p_458 = GetC(W_455, "pawR", ref _ic[166]);
HS_459 = InvokeC(InvokeC((GetC(R0_444, "h", ref _ic[167]) is var _t478 && Truthy(_t478) ? _t478 : Arr()), "slice", ref _ic[168]), "sort", ref _ic[169], Fn((V _arrowThis477, int _argc469, V a_475, V b_476, V _a473, V _a474, V[] _rest470) => {
return ((V)((ToNum(a_475) - ToNum(b_476))));
}, 2, "", true));
h0_460 = V.Null;
h1_461 = V.Null;
InvokeC(HS_459, "forEach", ref _ic[170], Fn((V _arrowThis486, int _argc479, V v_485, V _a482, V _a483, V _a484, V[] _rest480) => {
if (LeN(v_485, tl_457)) {
h0_460 = v_485;
} else {
if (h1_461.IsNullish) {
h1_461 = v_485;
}
}
return default;
}, 1, "", true));
Tm_462 = (Truthy(pong_443) ? 300D : 450D);
FAR_463 = (Truthy(pong_443) ? 34D : 30D);
T_464 = ((!h0_460.IsNullish && !h1_461.IsNullish) ? Min(Tm_462, ((ToNum(h1_461) - ToNum(h0_460)) / 2D)) : Tm_462);
d_465 = ((V)(5D));
op_466 = 1D;
if (!h0_460.IsNullish) {
d_465 = Call(lerp_34, V.Undef, ((V)(5D)), ((V)(FAR_463)), Call(ss_28, V.Undef, ((V)(((tl_457 - ToNum(h0_460)) / T_464)))));
}
if ((!h1_461.IsNullish && (tl_457 > (ToNum(h1_461) - T_464)))) {
d_465 = Call(lerp_34, V.Undef, ((V)(FAR_463)), ((V)(5D)), Call(ss_28, V.Undef, ((V)(((tl_457 - (ToNum(h1_461) - T_464)) / T_464)))));
}
if (((!h0_460.IsNullish && h1_461.IsNullish) && ((tl_457 - ToNum(h0_460)) > 1200D))) {
op_466 = (1D - ToNum(Call(ss_28, V.Undef, ((V)((((tl_457 - ToNum(h0_460)) - 1200D) / 300D))))));
}
u_467 = ((ToNum(d_465) - 5D) / (FAR_463 - 5D));
h_468 = JsStrBuf.Local("");
if ((op_466 > 0.02)) {
h_468.S("<g opacity=\"").V(Call(r2_30, V.Undef, ((V)(op_466)))).S("\">").V((Truthy(pong_443) ? Call(ci_32, V.Undef, Call(r2_30, V.Undef, Add(GetIdx(p_458, 0D), d_465)), Call(r2_30, V.Undef, ((V)(((ToNum(GetIdx(p_458, 1D)) - 2D) - (System.Math.Abs(FdLibm.Sin(((System.Math.PI * 2D) * u_467))) * 5D))))), ((V)(1.6)), ((V)("#ffffff")), ((V)("#c9cfdb"))) : ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_30, V.Undef, Add(GetIdx(p_458, 0D), d_465))).S("\" cy=\"").V(Call(r2_30, V.Undef, Add(GetIdx(p_458, 1D), ((V)(2.5))))).S("\" rx=\"4.2\" ry=\"1.6\" fill=\"#2a2a36\" stroke=\"#111\" stroke-width=\"0.3\"/>").End())))).S("</g>");
}
return ((V)(JsStrBuf.Begin().S(h_468.Str).V(Call(G_26, V.Undef, GetIdx(p_458, 0D), GetIdx(p_458, 1D), ((V)((Truthy(pong_443) ? (-20D) : 0D))), ((V)(2.4)), PD_445, ((V)(f0_456)))).End()));
return default;
}, 2, "", true);
return default;
}, 3, "puckProp", false);
cueProp_92 = Fn((V _self487, int _argc488, V st_494, V _a491, V _a492, V _a493, V[] _rest489) => {
if (_self487.IsNullish) _self487 = GlobalV;
return Fn((V _arrowThis503, int _argc495, V I_501, V tt_502, V _a499, V _a500, V[] _rest496) => {
V W_504 = default;
double f0_505 = 0;
double tl_506 = 0;
V a_507 = default;
V b_508 = default;
double dx_509 = 0;
double dy_510 = 0;
double d_511 = 0;
V s0_512 = default;
V tip_513 = default;
V L_514 = default;
JsStrBuf h_515 = null;
V S_516 = default;
V home_517 = default;
V bp_518 = default;
V op_519 = default;
W_504 = GetC(I_501, "W", ref _ic[171]);
if (((!(Truthy(W_504)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_504, "pawR", ref _ic[172]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_504, "pawL", ref _ic[173])))))) {
return ((V)(""));
}
f0_505 = Max(0.35, ToNum(Call(facing_27, V.Undef, I_501)));
tl_506 = (ToNum(tt_502) % ToNum(GetC(st_494, "loop", ref _ic[174])));
a_507 = GetC(W_504, "pawR", ref _ic[175]);
b_508 = GetC(W_504, "pawL", ref _ic[176]);
dx_509 = (ToNum(GetIdx(b_508, 0D)) - ToNum(GetIdx(a_507, 0D)));
dy_510 = (ToNum(GetIdx(b_508, 1D)) - ToNum(GetIdx(a_507, 1D)));
d_511 = Hypot(dx_509, dy_510);
if ((d_511 < 4D)) {
dx_509 = (-1D);
dy_510 = 0.2;
d_511 = Hypot(dx_509, dy_510);
}
dx_509 = (dx_509 / d_511);
dy_510 = (dy_510 / d_511);
s0_512 = Arr(((V)((ToNum(GetIdx(a_507, 0D)) - (dx_509 * 16D)))), ((V)((ToNum(GetIdx(a_507, 1D)) - (dy_510 * 16D)))));
tip_513 = Arr(Add(GetIdx(b_508, 0D), ((V)((dx_509 * 14D)))), Add(GetIdx(b_508, 1D), ((V)((dy_510 * 14D)))));
L_514 = Fn((V _arrowThis530, int _argc520, V p_526, V q_527, V c_528, V w_529, V[] _rest521) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(r2_30, V.Undef, GetIdx(p_526, 0D))).S(" ").V(Call(r2_30, V.Undef, GetIdx(p_526, 1D))).S("L").V(Call(r2_30, V.Undef, GetIdx(q_527, 0D))).S(" ").V(Call(r2_30, V.Undef, GetIdx(q_527, 1D))).S("\" stroke=\"").V(c_528).S("\" stroke-width=\"").V(w_529).S("\" stroke-linecap=\"round\"/>").End()));
}, 4, "", true);
h_515 = JsStrBuf.Local(JsStrBuf.Begin().S("<g opacity=\"").V(Call(r2_30, V.Undef, ((V)(f0_505)))).S("\">").V(Call(L_514, V.Undef, s0_512, tip_513, ((V)("#8a5a2c")), ((V)(2.6)))).V(Call(L_514, V.Undef, s0_512, tip_513, ((V)("#c98a52")), ((V)(1.7)))).V(Call(L_514, V.Undef, s0_512, Arr(Add(GetIdx(s0_512, 0D), ((V)((dx_509 * 12D)))), Add(GetIdx(s0_512, 1D), ((V)((dy_510 * 12D))))), ((V)("#3b2a24")), ((V)(2.8)))).V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, GetIdx(tip_513, 0D)), Call(r2_30, V.Undef, GetIdx(tip_513, 1D)), ((V)(1.1)), ((V)("#5ab4f0")))).S("</g>").End());
S_516 = InvokeC(InvokeC((GetC(GetC(st_494, "rec", ref _ic[177]), "sh", ref _ic[178]) is var _t539 && Truthy(_t539) ? _t539 : Arr()), "filter", ref _ic[179], Fn((V _arrowThis538, int _argc531, V v_537, V _a534, V _a535, V _a536, V[] _rest532) => {
return (LeN(v_537, tl_506) ? V.True : V.False);
}, 1, "", true)), "pop", ref _ic[180]);
home_517 = Arr(Add(GetIdx(tip_513, 0D), ((V)((dx_509 * 3.6)))), Add(GetIdx(tip_513, 1D), ((V)((dy_510 * 3.6)))));
bp_518 = home_517;
op_519 = ((V)(1D));
if ((!S_516.IsNullish && ((tl_506 - ToNum(S_516)) < 2200D))) {
double e_540 = 0;
e_540 = (tl_506 - ToNum(S_516));
if ((e_540 < 1300D)) {
V u_541 = default;
double v_542 = 0;
u_541 = Call(cl_29, V.Undef, ((V)((e_540 / 900D))), ((V)(0D)), ((V)(1D)));
v_542 = (1D - ((1D - ToNum(u_541)) * (1D - ToNum(u_541))));
bp_518 = Arr(Add(GetIdx(home_517, 0D), ((V)(((dx_509 * 40D) * v_542)))), Add(GetIdx(home_517, 1D), ((V)(((dy_510 * 40D) * v_542)))));
op_519 = ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((e_540 - 900D) / 400D))))))));
} else {
op_519 = Call(ss_28, V.Undef, ((V)(((e_540 - 1700D) / 500D))));
}
}
if (GtN(op_519, 0.02)) {
h_515.S("<g opacity=\"").V(Call(r2_30, V.Undef, op_519)).S("\">").V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, GetIdx(bp_518, 0D)), Call(r2_30, V.Undef, GetIdx(bp_518, 1D)), ((V)(3D)), ((V)("#ffffff")), ((V)("#9aa3b2")))).V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, ((V)((ToNum(GetIdx(bp_518, 0D)) - 1D)))), Call(r2_30, V.Undef, ((V)((ToNum(GetIdx(bp_518, 1D)) - 1D)))), ((V)(0.8)), ((V)("#ffffff")))).S("</g>");
}
return ((V)(h_515.Str));
return default;
}, 2, "", true);
return default;
}, 1, "cueProp", false);
goalProp_95 = Fn((V _self543, int _argc544, V st_550, V _a547, V _a548, V _a549, V[] _rest545) => {
V R0_551 = default;
V HD_552 = default;
if (_self543.IsNullish) _self543 = GlobalV;
R0_551 = GetC(st_550, "rec", ref _ic[181]);
HD_552 = (GetC(R0_551, "hd", ref _ic[182]) is var _t553 && Truthy(_t553) ? _t553 : Arr());
return Fn((V _arrowThis562, int _argc554, V I_560, V tt_561, V _a558, V _a559, V[] _rest555) => {
V W_563 = default;
double tl_564 = 0;
V gx_565 = default;
V gy_566 = default;
V F_567 = default;
Tup Hd_568 = default;
V x_569 = default;
V y_570 = default;
double r_571 = 0;
double s_572 = 0;
V op_573 = default;
V dr_574 = default;
V pre_575 = default;
V f_576 = default;
W_563 = (GetC(I_560, "W", ref _ic[183]) is var _t577 && Truthy(_t577) ? _t577 : NewObj(0).V);
tl_564 = (ToNum(tt_561) % ToNum(GetC(st_550, "loop", ref _ic[184])));
{ Tup _t578 = CallT(g0_42, V.Undef, I_560).Listed();
gx_565 = _t578.Get(0);
gy_566 = _t578.Get(1);
}
F_567 = Arr(Add(gx_565, ((V)(8D))), ((V)((ToNum(gy_566) - 3D))));
Hd_568 = (Truthy(Call(okp_35, V.Undef, GetC(W_563, "head", ref _ic[185]))) ? Tup.Of(GetC(W_563, "head", ref _ic[186])) : new Tup(((V)(50D)), ((V)(20D))));
x_569 = GetIdx(F_567, 0D);
y_570 = GetIdx(F_567, 1D);
r_571 = 0D;
s_572 = 2D;
op_573 = ((V)(1D));
dr_574 = InvokeC((GetC(R0_551, "dr", ref _ic[187]) is var _t587 && Truthy(_t587) ? _t587 : Arr()), "find", ref _ic[188], Fn((V _arrowThis586, int _argc579, V q_585, V _a582, V _a583, V _a584, V[] _rest580) => {
return ((Ge(((V)(tl_564)), GetIdx(q_585, 0D)) && Le(((V)(tl_564)), GetIdx(q_585, 1D))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(dr_574)) {
double ph_588 = 0;
ph_588 = (((tl_564 - ToNum(GetIdx(dr_574, 0D))) / 320D) * System.Math.PI);
x_569 = Add(x_569, Add(((V)((FdLibm.Sin(ph_588) * 2.4))), ((GetC(I_560, "lastP", ref _ic[189]) is var _t589 && !Truthy(_t589) ? _t589 : GetC(GetC(I_560, "lastP", ref _ic[190]), "x", ref _ic[191])) is var _t590 && Truthy(_t590) ? _t590 : ((V)(0D)))));
y_570 = ((V)((ToNum(y_570) - (System.Math.Abs(FdLibm.Sin((ph_588 * 2D))) * 1.6))));
r_571 = ((tl_564 - ToNum(GetIdx(dr_574, 0D))) * 0.5);
}
pre_575 = InvokeC(HD_552, "find", ref _ic[192], Fn((V _arrowThis598, int _argc591, V v_597, V _a594, V _a595, V _a596, V[] _rest592) => {
return (((tl_564 >= (ToNum(v_597) - 500D)) && Lt(((V)(tl_564)), v_597)) ? V.True : V.False);
}, 1, "", true));
f_576 = Call(flyF_41, V.Undef, InvokeC((GetC(R0_551, "k", ref _ic[193]) is var _t599 && Truthy(_t599) ? _t599 : Arr()), "concat", ref _ic[194], HD_552), ((V)(tl_564)), NewObj(3).Put("fly", ((V)(700D))).Put("away", ((V)(1700D))).Put("ret", ((V)(900D))).V);
if (!pre_575.IsNullish) {
V u_600 = default;
u_600 = Call(ss_28, V.Undef, ((V)((((tl_564 - ToNum(pre_575)) + 500D) / 500D))));
x_569 = Call(lerp_34, V.Undef, Add(Hd_568.Get(0), ((V)(6D))), Hd_568.Get(0), u_600);
y_570 = Call(lerp_34, V.Undef, ((V)((ToNum(Hd_568.Get(1)) - 46D))), ((V)((ToNum(Hd_568.Get(1)) - 4D))), u_600);
r_571 = (200D * ToNum(u_600));
} else {
if (Truthy(f_576)) {
V ph_601 = default;
V u_602 = default;
V e_603 = default;
Tup from_604 = default;
{ V _t605 = f_576;
{ V _t606 = ListOf(_t605);
{ V _t607 = GetIdx(_t606, 0D);
ph_601 = _t607; }
{ V _t608 = GetIdx(_t606, 1D);
u_602 = _t608; }
{ V _t609 = GetIdx(_t606, 2D);
e_603 = _t609; }
} }
from_604 = (Truthy(InvokeC(HD_552, "includes", ref _ic[195], e_603)) ? new Tup(Hd_568.Get(0), ((V)((ToNum(Hd_568.Get(1)) - 4D)))) : Tup.Of(F_567));
if (SEqS(ph_601, "fly")) {
x_569 = Add(from_604.Get(0), ((V)((70D * ToNum(u_602)))));
y_570 = ((V)(((ToNum(from_604.Get(1)) - (FdLibm.Sin((System.Math.PI * ToNum(u_602))) * 26D)) + (((ToNum(GetIdx(F_567, 1D)) - 14D) - ToNum(from_604.Get(1))) * ToNum(u_602)))));
s_572 = (2D * (1D - (0.45 * ToNum(u_602))));
r_571 = (720D * ToNum(u_602));
if (GtN(u_602, 0.85)) {
op_573 = ((V)((1D - ((ToNum(u_602) - 0.85) / 0.15))));
}
} else {
if (SEqS(ph_601, "away")) {
op_573 = ((V)(0D));
} else {
x_569 = Call(lerp_34, V.Undef, Add(GetIdx(F_567, 0D), ((V)(60D))), GetIdx(F_567, 0D), Call(ss_28, V.Undef, u_602));
r_571 = ((-600D) * (1D - ToNum(u_602)));
op_573 = Call(ss_28, V.Undef, ((V)((ToNum(u_602) / 0.2))));
}
}
}
}
return (LtN(op_573, 0.02) ? ((V)("")) : Call(G_26, V.Undef, x_569, y_570, ((V)(r_571)), ((V)(s_572)), GetC(ICX_93, "ball", ref _ic[196]), op_573));
return default;
}, 2, "", true);
return default;
}, 1, "goalProp", false);
keepProp_99 = Fn((V _self610, int _argc611, V st_617, V _a614, V _a615, V _a616, V[] _rest612) => {
V R0_618 = default;
if (_self610.IsNullish) _self610 = GlobalV;
R0_618 = GetC(st_617, "rec", ref _ic[197]);
return Fn((V _arrowThis627, int _argc619, V I_625, V tt_626, V _a623, V _a624, V[] _rest620) => {
V W_628 = default;
double tl_629 = 0;
V c_630 = default;
V p_631 = default;
double u_632 = 0;
W_628 = GetC(I_625, "W", ref _ic[198]);
if (((!(Truthy(W_628)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_628, "pawL", ref _ic[199]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_628, "pawR", ref _ic[200])))))) {
return ((V)(""));
}
tl_629 = (ToNum(tt_626) % ToNum(GetC(st_617, "loop", ref _ic[201])));
c_630 = InvokeC((GetC(R0_618, "c", ref _ic[202]) is var _t641 && Truthy(_t641) ? _t641 : Arr()), "find", ref _ic[203], Fn((V _arrowThis640, int _argc633, V q_639, V _a636, V _a637, V _a638, V[] _rest634) => {
return (((tl_629 >= (ToNum(GetIdx(q_639, 0D)) - 250D)) && Le(((V)(tl_629)), GetIdx(q_639, 1D))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(c_630)) {
Tup m_642 = default;
V u_643 = default;
m_642 = CallT(mid_43, V.Undef, W_628);
u_643 = Call(ss_28, V.Undef, ((V)((((tl_629 - ToNum(GetIdx(c_630, 0D))) + 250D) / 250D))));
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, Add(m_642.Get(0), ((V)(10D))), m_642.Get(0), u_643), Call(lerp_34, V.Undef, ((V)((ToNum(m_642.Get(1)) - 14D))), m_642.Get(1), u_643), ((V)(0D)), ((V)((2.2 * (0.6 + (0.4 * ToNum(u_643)))))), GetC(ICX_93, "ball", ref _ic[204]));
}
p_631 = InvokeC((GetC(R0_618, "pu", ref _ic[205]) is var _t652 && Truthy(_t652) ? _t652 : Arr()), "find", ref _ic[206], Fn((V _arrowThis651, int _argc644, V v_650, V _a647, V _a648, V _a649, V[] _rest645) => {
return (((tl_629 >= (ToNum(v_650) - 250D)) && Lt(((V)(tl_629)), Add(v_650, ((V)(600D))))) ? V.True : V.False);
}, 1, "", true));
if (p_631.IsNullish) {
return ((V)(""));
}
if (Lt(((V)(tl_629)), p_631)) {
V v_653 = default;
v_653 = Call(ss_28, V.Undef, ((V)((((tl_629 - ToNum(p_631)) + 250D) / 250D))));
return Call(G_26, V.Undef, Add(GetIdx(GetC(W_628, "pawR", ref _ic[207]), 0D), ((V)((12D * (1D - ToNum(v_653)))))), ((V)((ToNum(GetIdx(GetC(W_628, "pawR", ref _ic[208]), 1D)) - (14D * (1D - ToNum(v_653)))))), ((V)(0D)), ((V)(2D)), GetC(ICX_93, "ball", ref _ic[209]), v_653);
}
u_632 = ((tl_629 - ToNum(p_631)) / 600D);
return Call(G_26, V.Undef, Add(GetIdx(GetC(W_628, "pawR", ref _ic[210]), 0D), ((V)((30D * u_632)))), ((V)((ToNum(GetIdx(GetC(W_628, "pawR", ref _ic[211]), 1D)) - (26D * FdLibm.Sin(((System.Math.PI * u_632) * 0.8)))))), ((V)((500D * u_632))), ((V)((2D * (1D - (0.4 * u_632))))), GetC(ICX_93, "ball", ref _ic[212]), ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((u_632 - 0.7) / 0.3)))))))));
return default;
}, 2, "", true);
return default;
}, 1, "keepProp", false);
hoopProp_101 = Fn((V _self654, int _argc655, V st_661, V _a658, V _a659, V _a660, V[] _rest656) => {
V R0_662 = default;
if (_self654.IsNullish) _self654 = GlobalV;
R0_662 = GetC(st_661, "rec", ref _ic[213]);
return Fn((V _arrowThis671, int _argc663, V I_669, V tt_670, V _a667, V _a668, V[] _rest664) => {
V W_672 = default;
double tl_673 = 0;
V gx_674 = default;
V gy_675 = default;
V p_676 = default;
double f0_677 = 0;
Tup m_678 = default;
Tup mm_679 = default;
V dr_680 = default;
V sp_681 = default;
V f_682 = default;
W_672 = GetC(I_669, "W", ref _ic[214]);
if ((!(Truthy(W_672)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_672, "pawR", ref _ic[215])))))) {
return ((V)(""));
}
tl_673 = (ToNum(tt_670) % ToNum(GetC(st_661, "loop", ref _ic[216])));
{ Tup _t683 = CallT(g0_42, V.Undef, I_669).Listed();
gx_674 = _t683.Get(0);
gy_675 = _t683.Get(1);
}
p_676 = GetC(W_672, "pawR", ref _ic[217]);
f0_677 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_669)));
m_678 = CallT(mid_43, V.Undef, W_672);
mm_679 = new Tup(m_678.Get(0), ((V)((ToNum(m_678.Get(1)) - 3D))));
dr_680 = InvokeC((GetC(R0_662, "dr", ref _ic[218]) is var _t692 && Truthy(_t692) ? _t692 : Arr()), "find", ref _ic[219], Fn((V _arrowThis691, int _argc684, V q_690, V _a687, V _a688, V _a689, V[] _rest685) => {
return ((Ge(((V)(tl_673)), GetIdx(q_690, 0D)) && Le(((V)(tl_673)), GetIdx(q_690, 1D))) ? V.True : V.False);
}, 1, "", true));
sp_681 = InvokeC((GetC(R0_662, "sp", ref _ic[220]) is var _t701 && Truthy(_t701) ? _t701 : Arr()), "find", ref _ic[221], Fn((V _arrowThis700, int _argc693, V q_699, V _a696, V _a697, V _a698, V[] _rest694) => {
return ((Ge(((V)(tl_673)), GetIdx(q_699, 0D)) && Le(((V)(tl_673)), GetIdx(q_699, 1D))) ? V.True : V.False);
}, 1, "", true));
f_682 = Call(flyF_41, V.Undef, GetC(R0_662, "sh", ref _ic[222]), ((V)(tl_673)), NewObj(3).Put("fly", ((V)(900D))).Put("away", ((V)(1500D))).Put("ret", ((V)(600D))).V);
if (Truthy(f_682)) {
V ph_702 = default;
V u_703 = default;
{ V _t704 = f_682;
{ V _t705 = ListOf(_t704);
{ V _t706 = GetIdx(_t705, 0D);
ph_702 = _t706; }
{ V _t707 = GetIdx(_t705, 1D);
u_703 = _t707; }
} }
if (SEqS(ph_702, "fly")) {
return Call(G_26, V.Undef, Add(mm_679.Get(0), ((V)((30D * ToNum(u_703))))), ((V)((((ToNum(mm_679.Get(1)) - (50D * ToNum(u_703))) - (FdLibm.Sin((System.Math.PI * ToNum(u_703))) * 16D)) + ((40D * ToNum(u_703)) * ToNum(u_703))))), ((V)((600D * ToNum(u_703)))), ((V)((2.4 * (1D - (0.4 * ToNum(u_703)))))), GetC(ICX_93, "bball", ref _ic[223]), ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((ToNum(u_703) - 0.8) / 0.2)))))))));
}
if (SEqS(ph_702, "away")) {
return ((V)(""));
}
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, Add(gx_674, ((V)(50D))), mm_679.Get(0), Call(ss_28, V.Undef, u_703)), ((V)((ToNum(Call(lerp_34, V.Undef, ((V)((ToNum(gy_675) - 3D))), mm_679.Get(1), Call(ss_28, V.Undef, u_703))) - (FdLibm.Sin((System.Math.PI * ToNum(u_703))) * 10D)))), ((V)(((-400D) * (1D - ToNum(u_703))))), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic[224]), Call(ss_28, V.Undef, ((V)((ToNum(u_703) / 0.25)))));
}
if (Truthy(sp_681)) {
return Call(G_26, V.Undef, GetIdx(p_676, 0D), ((V)((ToNum(GetIdx(p_676, 1D)) - 7D))), ((V)(((tl_673 - ToNum(GetIdx(sp_681, 0D))) * 1.4))), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic[225]), ((V)(f0_677)));
}
if (Truthy(dr_680)) {
double ph_708 = 0;
ph_708 = System.Math.Abs(FdLibm.Sin((((tl_673 - ToNum(GetIdx(dr_680, 0D))) / 300D) * System.Math.PI)));
return Call(G_26, V.Undef, Add(GetIdx(p_676, 0D), ((V)(1D))), Call(lerp_34, V.Undef, Add(GetIdx(p_676, 1D), ((V)(3.5))), ((V)((ToNum(gy_675) - 3D))), ((V)(ph_708))), ((V)(0D)), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic[226]), ((V)(f0_677)));
}
return Call(G_26, V.Undef, mm_679.Get(0), mm_679.Get(1), ((V)(0D)), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic[227]), ((V)(f0_677)));
return default;
}, 2, "", true);
return default;
}, 1, "hoopProp", false);
golfProp_104 = Fn((V _self709, int _argc710, V st_716, V _a713, V _a714, V _a715, V[] _rest711) => {
if (_self709.IsNullish) _self709 = GlobalV;
return Fn((V _arrowThis725, int _argc717, V I_723, V tt_724, V _a721, V _a722, V[] _rest718) => {
V W_726 = default;
double tl_727 = 0;
V gx_728 = default;
V gy_729 = default;
Tup m_730 = default;
Tup hd_731 = default;
JsStrBuf h_732 = null;
V b0_733 = default;
V f_734 = default;
V bx_735 = default;
V op_736 = default;
W_726 = GetC(I_723, "W", ref _ic[228]);
if (((!(Truthy(W_726)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_726, "pawR", ref _ic[229]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_726, "pawL", ref _ic[230])))))) {
return ((V)(""));
}
tl_727 = (ToNum(tt_724) % ToNum(GetC(st_716, "loop", ref _ic[231])));
{ Tup _t737 = CallT(g0_42, V.Undef, I_723).Listed();
gx_728 = _t737.Get(0);
gy_729 = _t737.Get(1);
}
m_730 = CallT(mid_43, V.Undef, W_726);
hd_731 = new Tup(Add(m_730.Get(0), ((V)(3D))), ((V)((ToNum(gy_729) - 1D))));
h_732 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M").V(Call(r2_30, V.Undef, m_730.Get(0))).S(" ").V(Call(r2_30, V.Undef, m_730.Get(1))).S("L").V(Call(r2_30, V.Undef, hd_731.Get(0))).S(" ").V(Call(r2_30, V.Undef, hd_731.Get(1))).S("\" stroke=\"#6a7080\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><rect x=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(hd_731.Get(0)) - 1.6))))).S("\" y=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(hd_731.Get(1)) - 1.4))))).S("\" width=\"7\" height=\"2.8\" rx=\"0.5\" fill=\"#6a7080\" stroke=\"#3a3a48\" stroke-width=\"0.3\"/>").V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, m_730.Get(0)), Call(r2_30, V.Undef, m_730.Get(1)), ((V)(1.6)), ((V)("#2a2a36")))).End());
b0_733 = Add(gx_728, ((V)(9D)));
f_734 = Call(flyF_41, V.Undef, GetC(GetC(st_716, "rec", ref _ic[232]), "pt", ref _ic[233]), ((V)(tl_727)), NewObj(3).Put("fly", ((V)(1300D))).Put("away", ((V)(2600D))).Put("ret", ((V)(400D))).V);
bx_735 = b0_733;
op_736 = ((V)(1D));
if (Truthy(f_734)) {
V ph_738 = default;
V u_739 = default;
V d_740 = default;
{ V _t741 = f_734;
{ V _t742 = ListOf(_t741);
{ V _t743 = GetIdx(_t742, 0D);
ph_738 = _t743; }
{ V _t744 = GetIdx(_t742, 1D);
u_739 = _t744; }
{ V _t745 = GetIdx(_t742, 3D);
d_740 = _t745; }
} }
if (SEqS(ph_738, "fly")) {
bx_735 = Add(b0_733, ((V)((44D * (1D - ((1D - ToNum(u_739)) * (1D - ToNum(u_739))))))));
} else {
if (SEqS(ph_738, "away")) {
bx_735 = Add(b0_733, ((V)(44D)));
op_736 = ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((ToNum(d_740) - 1500D) / 500D))))))));
} else {
op_736 = Call(ss_28, V.Undef, u_739);
}
}
}
if (GtN(op_736, 0.02)) {
h_732.S("<g opacity=\"").V(Call(r2_30, V.Undef, op_736)).S("\">").V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, bx_735), Call(r2_30, V.Undef, ((V)((ToNum(gy_729) - 1.8)))), ((V)(1.9)), ((V)("#ffffff")), ((V)("#9aa3b2")))).S("</g>");
}
return ((V)(h_732.Str));
return default;
}, 2, "", true);
return default;
}, 1, "golfProp", false);
tossProp_110 = Fn((V _self746, int _argc747, V st_753, V kind_754, V col_755, V _a752, V[] _rest748) => {
V R0_756 = default;
V IC_757 = default;
V Fp_758 = default;
if (_self746.IsNullish) _self746 = GlobalV;
R0_756 = GetC(st_753, "rec", ref _ic[234]);
IC_757 = (SEqS(kind_754, "bag") ? InvokeC(ICX_93, "bag", ref _ic[235], col_755) : (SEqS(kind_754, "shoe") ? GetC(ICX_93, "shoe", ref _ic[236]) : GetC(ICX_93, "bocce", ref _ic[237])));
Fp_758 = (SEqS(kind_754, "bocce") ? NewObj(3).Put("fly", ((V)(1500D))).Put("away", ((V)(2600D))).Put("ret", ((V)(400D))).V : NewObj(3).Put("fly", ((V)(800D))).Put("away", ((V)(2400D))).Put("ret", ((V)(400D))).V);
return Fn((V _arrowThis767, int _argc759, V I_765, V tt_766, V _a763, V _a764, V[] _rest760) => {
V W_768 = default;
double tl_769 = 0;
V gx_770 = default;
V gy_771 = default;
V p_772 = default;
double f0_773 = 0;
V f_774 = default;
double s_775 = 0;
Tup T_776 = default;
V ph_777 = default;
V u_778 = default;
V d_779 = default;
W_768 = GetC(I_765, "W", ref _ic[238]);
if ((!(Truthy(W_768)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_768, "pawR", ref _ic[239])))))) {
return ((V)(""));
}
tl_769 = (ToNum(tt_766) % ToNum(GetC(st_753, "loop", ref _ic[240])));
{ Tup _t780 = CallT(g0_42, V.Undef, I_765).Listed();
gx_770 = _t780.Get(0);
gy_771 = _t780.Get(1);
}
p_772 = GetC(W_768, "pawR", ref _ic[241]);
f0_773 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_765)));
f_774 = Call(flyF_41, V.Undef, GetC(R0_756, "ts", ref _ic[242]), ((V)(tl_769)), Fp_758);
s_775 = 2.8;
T_776 = new Tup(Add(gx_770, ((V)(48D))), ((V)((ToNum(gy_771) - 9D))));
if (!(Truthy(f_774))) {
return Call(G_26, V.Undef, GetIdx(p_772, 0D), ((V)((ToNum(GetIdx(p_772, 1D)) - 1D))), ((V)(0D)), ((V)(s_775)), IC_757, ((V)(f0_773)));
}
{ V _t781 = f_774;
{ V _t782 = ListOf(_t781);
{ V _t783 = GetIdx(_t782, 0D);
ph_777 = _t783; }
{ V _t784 = GetIdx(_t782, 1D);
u_778 = _t784; }
{ V _t785 = GetIdx(_t782, 3D);
d_779 = _t785; }
} }
if (SEqS(ph_777, "ret")) {
return Call(G_26, V.Undef, GetIdx(p_772, 0D), ((V)((ToNum(GetIdx(p_772, 1D)) - 1D))), ((V)(0D)), ((V)(s_775)), IC_757, ((V)((f0_773 * ToNum(Call(ss_28, V.Undef, u_778))))));
}
if (SEqS(ph_777, "away")) {
return Call(G_26, V.Undef, T_776.Get(0), T_776.Get(1), ((V)((SEqS(kind_754, "shoe") ? 0D : 10D))), ((V)((s_775 * 0.75))), IC_757, ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)((((ToNum(d_779) - ToNum(GetC(Fp_758, "away", ref _ic[243]))) + 500D) / 500D)))))))));
}
if (SEqS(kind_754, "bocce")) {
double v_786 = 0;
v_786 = (1D - ((1D - ToNum(u_778)) * (1D - ToNum(u_778))));
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetIdx(p_772, 0D), T_776.Get(0), ((V)(v_786))), ((V)((ToNum(Call(lerp_34, V.Undef, GetIdx(p_772, 1D), T_776.Get(1), ((V)(v_786)))) - (LtN(u_778, 0.12) ? ((1D - (ToNum(u_778) / 0.12)) * 4D) : 0D)))), ((V)((900D * v_786))), ((V)((s_775 * (1D - (0.25 * v_786))))), IC_757);
}
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetIdx(p_772, 0D), T_776.Get(0), u_778), ((V)((ToNum(Call(lerp_34, V.Undef, GetIdx(p_772, 1D), T_776.Get(1), u_778)) - (FdLibm.Sin((System.Math.PI * ToNum(u_778))) * 24D)))), ((V)(((SEqS(kind_754, "shoe") ? 720D : 300D) * ToNum(u_778)))), ((V)((s_775 * (1D - (0.25 * ToNum(u_778)))))), IC_757);
return default;
}, 2, "", true);
return default;
}, 3, "tossProp", false);
hopProp_115 = Fn((V _self787, int _argc788, V st_794, V _a791, V _a792, V _a793, V[] _rest789) => {
V R0_795 = default;
if (_self787.IsNullish) _self787 = GlobalV;
R0_795 = GetC(st_794, "rec", ref _ic[244]);
return Fn((V _arrowThis804, int _argc796, V I_802, V tt_803, V _a800, V _a801, V[] _rest797) => {
V W_805 = default;
double tl_806 = 0;
V gx_807 = default;
V gy_808 = default;
V p_809 = default;
Tup T_810 = default;
V ts_811 = default;
V pk_812 = default;
double f0_813 = 0;
V u_814 = default;
W_805 = GetC(I_802, "W", ref _ic[245]);
if ((!(Truthy(W_805)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_805, "pawR", ref _ic[246])))))) {
return ((V)(""));
}
tl_806 = (ToNum(tt_803) % ToNum(GetC(st_794, "loop", ref _ic[247])));
{ Tup _t815 = CallT(g0_42, V.Undef, I_802).Listed();
gx_807 = _t815.Get(0);
gy_808 = _t815.Get(1);
}
p_809 = GetC(W_805, "pawR", ref _ic[248]);
T_810 = new Tup(Add(gx_807, ((V)(30D))), Add(gy_808, ((V)(1D))));
ts_811 = GetIdx((GetC(R0_795, "ts", ref _ic[249]) is var _t816 && Truthy(_t816) ? _t816 : Arr()), 0D);
pk_812 = GetIdx((GetC(R0_795, "pk", ref _ic[250]) is var _t817 && Truthy(_t817) ? _t817 : Arr()), 0D);
f0_813 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_802)));
if (((ts_811.IsNullish || Lt(((V)(tl_806)), ts_811)) || (!pk_812.IsNullish && Ge(((V)(tl_806)), pk_812)))) {
return Call(G_26, V.Undef, GetIdx(p_809, 0D), GetIdx(p_809, 1D), ((V)(0D)), ((V)(2.6)), GetC(ICX_93, "stone", ref _ic[251]), ((V)(f0_813)));
}
u_814 = Call(cl_29, V.Undef, ((V)(((tl_806 - ToNum(ts_811)) / 600D))), ((V)(0D)), ((V)(1D)));
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetIdx(p_809, 0D), T_810.Get(0), u_814), ((V)((ToNum(Call(lerp_34, V.Undef, GetIdx(p_809, 1D), T_810.Get(1), u_814)) - (FdLibm.Sin((System.Math.PI * ToNum(u_814))) * 14D)))), ((V)(0D)), ((V)(2.6)), GetC(ICX_93, "stone", ref _ic[252]));
return default;
}, 2, "", true);
return default;
}, 1, "hopProp", false);
frisbeeProp_119 = Fn((V _self818, int _argc819, V st_825, V col_826, V _a823, V _a824, V[] _rest820) => {
V R0_827 = default;
V IC_828 = default;
if (_self818.IsNullish) _self818 = GlobalV;
R0_827 = GetC(st_825, "rec", ref _ic[253]);
IC_828 = InvokeC(ICX_93, "disc", ref _ic[254], col_826);
return Fn((V _arrowThis837, int _argc829, V I_835, V tt_836, V _a833, V _a834, V[] _rest830) => {
V W_838 = default;
double tl_839 = 0;
V p_840 = default;
double f0_841 = 0;
Tup m_842 = default;
Tup mm_843 = default;
V th_844 = default;
V ca_845 = default;
V e_846 = default;
W_838 = GetC(I_835, "W", ref _ic[255]);
if ((!(Truthy(W_838)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_838, "pawR", ref _ic[256])))))) {
return ((V)(""));
}
tl_839 = (ToNum(tt_836) % ToNum(GetC(st_825, "loop", ref _ic[257])));
p_840 = GetC(W_838, "pawR", ref _ic[258]);
f0_841 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_835)));
m_842 = CallT(mid_43, V.Undef, W_838);
mm_843 = new Tup(m_842.Get(0), ((V)((ToNum(m_842.Get(1)) - 4D))));
th_844 = (GetC(R0_827, "th", ref _ic[259]) is var _t847 && Truthy(_t847) ? _t847 : Arr());
ca_845 = (GetC(R0_827, "ca", ref _ic[260]) is var _t848 && Truthy(_t848) ? _t848 : Arr());
e_846 = ((V)((-1D)));
InvokeC(th_844, "forEach", ref _ic[261], Fn((V _arrowThis857, int _argc849, V v_855, V i_856, V _a853, V _a854, V[] _rest850) => {
if (((Ge(((V)(tl_839)), v_855) && !GetK(ca_845, i_856).IsNullish) && Lt(((V)(tl_839)), GetK(ca_845, i_856)))) {
e_846 = i_856;
}
return default;
}, 2, "", true));
if (GeN(e_846, 0D)) {
V a_858 = default;
V b_859 = default;
double u_860 = 0;
a_858 = GetK(th_844, e_846);
b_859 = GetK(ca_845, e_846);
u_860 = ((tl_839 - ToNum(a_858)) / (ToNum(b_859) - ToNum(a_858)));
return Call(G_26, V.Undef, Add(Call(lerp_34, V.Undef, GetIdx(p_840, 0D), mm_843.Get(0), ((V)(u_860))), ((V)((FdLibm.Sin((System.Math.PI * u_860)) * 56D)))), ((V)(((ToNum(Call(lerp_34, V.Undef, GetIdx(p_840, 1D), mm_843.Get(1), ((V)(u_860)))) - (FdLibm.Sin((System.Math.PI * u_860)) * 16D)) - (FdLibm.Sin(((System.Math.PI * 2D) * u_860)) * 6D)))), ((V)((FdLibm.Sin(((System.Math.PI * 2D) * u_860)) * 12D))), ((V)((3D * (1D - (0.35 * FdLibm.Sin((System.Math.PI * u_860))))))), IC_828);
}
return (Truthy(InvokeC(ca_845, "some", ref _ic[262], Fn((V _arrowThis868, int _argc861, V v_867, V _a864, V _a865, V _a866, V[] _rest862) => {
return ((Ge(((V)(tl_839)), v_867) && Lt(((V)(tl_839)), Add(v_867, ((V)(1200D))))) ? V.True : V.False);
}, 1, "", true))) ? Call(G_26, V.Undef, mm_843.Get(0), mm_843.Get(1), ((V)(0D)), ((V)(3D)), IC_828, ((V)(f0_841))) : Call(G_26, V.Undef, GetIdx(p_840, 0D), GetIdx(p_840, 1D), ((V)((-10D))), ((V)(3D)), IC_828, ((V)(f0_841))));
return default;
}, 2, "", true);
return default;
}, 2, "frisbeeProp", false);
cBuild_121 = Fn((V _self869, int _argc870, V key_876, V X_877, V _a874, V _a875, V[] _rest871) => {
V P_878 = default;
V nm_879 = default;
V S_880 = default;
V SB_881 = default;
V sig_882 = default;
V pc_883 = default;
V H1_884 = default;
V GM_885 = default;
if (_self869.IsNullish) _self869 = GlobalV;
X_877 = Call(o_21, V.Undef, (GetK(BB_19, key_876) is var _t886 && Truthy(_t886) ? _t886 : NewObj(0).V), (X_877 is var _t887 && Truthy(_t887) ? _t887 : NewObj(0).V));
P_878 = (GetK(PROF_18, key_876) is var _t888 && Truthy(_t888) ? _t888 : NewObj(0).V);
nm_879 = Fn((V _arrowThis896, int _argc889, V n_895, V _a892, V _a893, V _a894, V[] _rest890) => {
return (Truthy(key_876) ? ((V)(JsStrBuf.Begin().V(n_895).S("@").V(key_876).End())) : n_895);
}, 1, "", true);
S_880 = NewObj(0).V;
SB_881 = Call(o_21, V.Undef, SIT0_17, (GetC(P_878, "pose", ref _ic[263]) is var _t897 && Truthy(_t897) ? _t897 : NewObj(0).V));
sig_882 = ((GetC(X_877, "b", ref _ic[264]) is var _t898 && Truthy(_t898) ? _t898 : GetC(X_877, "p", ref _ic[265])) is var _t908 && Truthy(_t908) ? _t908 : InvokeC((GetC(P_878, "f", ref _ic[266]) is var _t907 && Truthy(_t907) ? _t907 : Arr()), "find", ref _ic[267], Fn((V _arrowThis906, int _argc899, V f_905, V _a902, V _a903, V _a904, V[] _rest900) => {
return (string.Equals(Typeof(f_905), "function") ? V.True : V.False);
}, 1, "", true)));
pc_883 = (GetC(X_877, "pc", ref _ic[268]) is var _t909 && Truthy(_t909) ? _t909 : ((V)("#e8483c")));
H1_884 = Fn((V _arrowThis922, int _argc910, V n_916, V B_917, V ord_918, V BK_919, V[] _rest911) => {
V gaps_920 = default;
V e_921 = default;
gaps_920 = (_argc910 > 4 ? _rest911[0] : V.Undef);
e_921 = (_argc910 > 5 ? _rest911[1] : V.Undef);
return SetK(S_880, Call(nm_879, V.Undef, n_916), Call(hold_40, V.Undef, B_917, ord_918, Call(o_21, V.Undef, COM_49, (BK_919 is var _t923 && Truthy(_t923) ? _t923 : NewObj(0).V)), X_877, sig_882, (gaps_920 is var _t924 && Truthy(_t924) ? _t924 : Arr(((V)(500D)), ((V)(700D)), ((V)(600D)), ((V)(800D)))), (e_921 is var _t925 && Truthy(_t925) ? _t925 : NewObj(1).Put("breathe", ((V)(0.4))).V)));
}, 6, "", true);
SetK(S_880, Call(nm_879, V.Undef, ((V)("kick"))), Call(kickMove_51, V.Undef, X_877));
SetK(S_880, Call(nm_879, V.Undef, ((V)("shellpick"))), Call(shellMove_73, V.Undef, X_877));
Call(H1_884, V.Undef, ((V)("bowl")), Call(o_21, V.Undef, BW0_52, (GetC(X_877, "bwp", ref _ic[269]) is var _t926 && Truthy(_t926) ? _t926 : NewObj(0).V)), Arr(((V)("munch")), ((V)("up")), ((V)("munch")), ((V)("slurp")), ((V)("lick")), ((V)("sig")), ((V)("munch")), ((V)("tummy")), ((V)("hic"))), BWB_53, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)), ((V)(600D))));
Set(Call(H1_884, V.Undef, ((V)("dishes")), DS0_54, Arr(((V)("scrub")), ((V)("rinse")), ((V)("squeak")), ((V)("stack")), ((V)("scrub")), ((V)("hum")), ((V)("rinse")), ((V)("stack")), ((V)("bubble")), ((V)("sig")), ((V)("scrub")), ((V)("squeak")), ((V)("stack"))), DSB_55, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)))), "prop", V.Null);
Set(GetK(S_880, Call(nm_879, V.Undef, ((V)("dishes")))), "prop", Call(dishProp_58, V.Undef, GetK(S_880, Call(nm_879, V.Undef, ((V)("dishes"))))));
{
V st_927 = default;
st_927 = Call(H1_884, V.Undef, ((V)("grill")), GR0_59, Arr(((V)("poke")), ((V)("flip")), ((V)("smoke")), ((V)("season")), ((V)("poke")), ((V)("flip")), ((V)("sniff")), ((V)("sig")), ((V)("serve"))), GRB_60, Arr(((V)(400D)), ((V)(600D)), ((V)(500D))));
Set(st_927, "prop", Call(grillProp_63, V.Undef, st_927));
}
Call(H1_884, V.Undef, ((V)("toastwait")), TW0_64, Arr(((V)("tap")), ((V)("peek")), ((V)("rub")), ((V)("hum")), ((V)("look")), ((V)("tap"))), TWB_65, Arr(((V)(600D)), ((V)(900D))));
SetK(S_880, Call(nm_879, V.Undef, ((V)("toast"))), Call(toastMove_67, V.Undef, X_877));
{
V PO_928 = default;
V a_929 = default;
PO_928 = Call(o_21, V.Undef, SB_881, NewObj(1).Put("sq", Add((GetC(SB_881, "sq", ref _ic[270]) is var _t930 && Truthy(_t930) ? _t930 : ((V)(0D))), ((V)(0.04)))).V);
Call(H1_884, V.Undef, ((V)("pouf")), PO_928, Arr(((V)("bounce")), ((V)("look")), ((V)("big")), ((V)("wiggle")), ((V)("rock")), ((V)("bounce")), ((V)("sig")), ((V)("spinb")), ((V)("giggle"))), POB_68, Arr(((V)(500D)), ((V)(900D)), ((V)(700D))));
a_929 = Call(sitdown_22, V.Undef, PO_928, P_878);
Set(a_929, "next", ((V)("pouf")));
SetK(S_880, Call(nm_879, V.Undef, ((V)("poufin"))), a_929);
SetK(S_880, Call(nm_879, V.Undef, ((V)("poufout"))), Call(standup_23, V.Undef, PO_928, P_878));
}
{
V SP_931 = default;
SP_931 = Call(o_21, V.Undef, SP0_69, (SEqS(GetC(P_878, "dn", ref _ic[271]), "float") ? NewObj(2).Put("sit", ((V)(0D))).Put("sk", ((V)(3D))).V : NewObj(0).V), (GetC(X_877, "spp", ref _ic[272]) is var _t932 && Truthy(_t932) ? _t932 : NewObj(0).V));
Call(H1_884, V.Undef, ((V)("splash")), SP_931, Arr(((V)("slap")), ((V)("kick")), ((V)("duck")), ((V)("atyou")), ((V)("soak")), ((V)("sig")), ((V)("slap")), ((V)("wave"))), SPB_70, Arr(((V)(500D)), ((V)(800D)), ((V)(600D))), NewObj(1).Put("breathe", ((V)(0.5))).V);
SetK(S_880, Call(nm_879, V.Undef, ((V)("splashin"))), Call(splashIn_71, V.Undef, SP_931, P_878));
SetK(S_880, Call(nm_879, V.Undef, ((V)("splashout"))), Call(splashOut_72, V.Undef, SP_931));
}
Set(Call(H1_884, V.Undef, ((V)("perform")), PF0_74, Arr(((V)("sing")), ((V)("step")), ((V)("sing")), ((V)("belt")), ((V)("point")), ((V)("spin")), ((V)("sing")), ((V)("sig")), ((V)("belt")), ((V)("bow"))), PFB_75, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)))), "prop", Call(micProp_77, V.Undef, (GetC(X_877, "mc", ref _ic[273]) is var _t933 && Truthy(_t933) ? _t933 : ((V)("#3b3b4a")))));
Set(Call(H1_884, V.Undef, ((V)("dj")), DJ0_78, Arr(((V)("nod")), ((V)("scratch")), ((V)("nod")), ((V)("pump")), ((V)("point")), ((V)("nod")), ((V)("scratch")), ((V)("drop")), ((V)("sig")), ((V)("spin")), ((V)("pump"))), DJB_79, Arr(((V)(200D)), ((V)(300D)))), "prop", Call(phoneProp_80, V.Undef, (GetC(X_877, "hc", ref _ic[274]) is var _t934 && Truthy(_t934) ? _t934 : ((V)("#45189a")))));
Call(H1_884, V.Undef, ((V)("pinball")), PB0_81, Arr(((V)("flip")), ((V)("track")), ((V)("flip")), ((V)("nudge")), ((V)("multi")), ((V)("yay")), ((V)("flip")), ((V)("oops")), ((V)("sig"))), PBB_82, Arr(((V)(200D)), ((V)(400D)), ((V)(300D))));
Call(H1_884, V.Undef, ((V)("dancecab")), DC0_83, Arr(((V)("steps")), ((V)("arrows")), ((V)("steps")), ((V)("jump")), ((V)("combo")), ((V)("spin")), ((V)("steps")), ((V)("freeze")), ((V)("sig"))), DCB_84, Arr(((V)(150D)), ((V)(250D))));
{
V st_935 = default;
st_935 = Call(H1_884, V.Undef, ((V)("hockey")), HK0_85, Arr(((V)("ready")), ((V)("hit")), ((V)("ready")), ((V)("block")), ((V)("hit")), ((V)("yay")), ((V)("ready")), ((V)("hit")), ((V)("oops")), ((V)("sig"))), HKB_86, Arr(((V)(300D)), ((V)(500D)), ((V)(400D))));
Set(st_935, "prop", Call(puckProp_89, V.Undef, st_935, pc_883, ((V)(0D))));
}
{
V st_936 = default;
st_936 = Call(H1_884, V.Undef, ((V)("billiards")), BL0_90, Arr(((V)("chalk")), ((V)("aim")), ((V)("shoot")), ((V)("yay")), ((V)("aim")), ((V)("shoot")), ((V)("miss")), ((V)("circle")), ((V)("sig"))), BLB_91, Arr(((V)(500D)), ((V)(500D)), ((V)(0D))));
Set(st_936, "prop", Call(cueProp_92, V.Undef, st_936));
}
GM_885 = Fn((V _arrowThis949, int _argc937, V n_943, V B_944, V ord_945, V BK_946, V[] _rest938) => {
V st_950 = default;
V gaps_947 = default;
V prop_948 = default;
gaps_947 = (_argc937 > 4 ? _rest938[0] : V.Undef);
prop_948 = (_argc937 > 5 ? _rest938[1] : V.Undef);
st_950 = Call(H1_884, V.Undef, ((V)(JsStrBuf.Begin().S("g_").V(n_943).End())), B_944, ord_945, BK_946, gaps_947);
if (Truthy(prop_948)) {
Set(st_950, "prop", Call(prop_948, V.Undef, st_950));
}
return default;
}, 6, "", true);
Call(GM_885, V.Undef, ((V)("goal")), ST0_38, Arr(((V)("dribble")), ((V)("kick")), ((V)("watch")), ((V)("yay")), ((V)("dribble")), ((V)("header")), ((V)("dribble")), ((V)("kick")), ((V)("sig")), ((V)("yay"))), GOB_94, Arr(((V)(400D)), ((V)(600D)), ((V)(500D))), goalProp_95);
Call(GM_885, V.Undef, ((V)("keep")), KP0_96, Arr(((V)("ready")), ((V)("diveL")), ((V)("ready")), ((V)("catch")), ((V)("ready")), ((V)("diveR")), ((V)("punch")), ((V)("sig")), ((V)("ready")), ((V)("catch"))), KPB_98, Arr(((V)(300D)), ((V)(500D))), keepProp_99);
Call(GM_885, V.Undef, ((V)("hoop")), ST0_38, Arr(((V)("dribble")), ((V)("shoot")), ((V)("yay")), ((V)("dribble")), ((V)("spinball")), ((V)("dribble")), ((V)("shoot")), ((V)("oops")), ((V)("sig")), ((V)("dribble")), ((V)("shoot")), ((V)("yay"))), HPB_100, Arr(((V)(300D)), ((V)(500D)), ((V)(400D))), hoopProp_101);
Call(GM_885, V.Undef, ((V)("golf")), GF0_102, Arr(((V)("line")), ((V)("waggle")), ((V)("putt")), ((V)("yay")), ((V)("line")), ((V)("waggle")), ((V)("putt")), ((V)("oops")), ((V)("sig"))), GFB_103, Arr(((V)(400D)), ((V)(300D)), ((V)(300D))), golfProp_104);
Call(GM_885, V.Undef, ((V)("dome")), ST0_38, Arr(((V)("climb")), ((V)("hang")), ((V)("topwave")), ((V)("peek")), ((V)("hang")), ((V)("down")), ((V)("yay")), ((V)("climb")), ((V)("hang")), ((V)("down")), ((V)("sig"))), DMB_106, Arr(((V)(300D)), ((V)(200D))));
Call(GM_885, V.Undef, ((V)("agility")), ST0_38, Arr(((V)("hurdle")), ((V)("weave")), ((V)("pant")), ((V)("tire")), ((V)("ramp")), ((V)("yay")), ((V)("sig")), ((V)("hurdle")), ((V)("pant"))), AGB_107, Arr(((V)(300D)), ((V)(500D))));
Call(GM_885, V.Undef, ((V)("bocce")), ST0_38, Arr(((V)("aim")), ((V)("roll")), ((V)("watch")), ((V)("yay")), ((V)("aim")), ((V)("roll")), ((V)("watch")), ((V)("oops")), ((V)("sig"))), NewObj(2).Put("aim", aimB_109).Put("roll", Call(tossB_108, V.Undef, ((V)("bocce")))).V, Arr(((V)(500D)), ((V)(300D)), ((V)(200D))), Fn((V _arrowThis958, int _argc951, V st_957, V _a954, V _a955, V _a956, V[] _rest952) => {
return Call(tossProp_110, V.Undef, st_957, ((V)("bocce")));
}, 1, "", true));
Call(GM_885, V.Undef, ((V)("cornhole")), ST0_38, Arr(((V)("aim")), ((V)("toss")), ((V)("yay")), ((V)("aim")), ((V)("toss")), ((V)("watch")), ((V)("oops")), ((V)("sig"))), NewObj(2).Put("aim", aimB_109).Put("toss", Call(tossB_108, V.Undef, ((V)("bag")))).V, Arr(((V)(500D)), ((V)(300D)), ((V)(300D))), Fn((V _arrowThis966, int _argc959, V st_965, V _a962, V _a963, V _a964, V[] _rest960) => {
return Call(tossProp_110, V.Undef, st_965, ((V)("bag")), pc_883);
}, 1, "", true));
Call(GM_885, V.Undef, ((V)("shoe")), ST0_38, Arr(((V)("aim")), ((V)("toss")), ((V)("yay")), ((V)("aim")), ((V)("toss")), ((V)("oops")), ((V)("sig"))), NewObj(2).Put("aim", aimB_109).Put("toss", Call(tossB_108, V.Undef, ((V)("shoe")))).V, Arr(((V)(500D)), ((V)(300D)), ((V)(300D))), Fn((V _arrowThis974, int _argc967, V st_973, V _a970, V _a971, V _a972, V[] _rest968) => {
return Call(tossProp_110, V.Undef, st_973, ((V)("shoe")));
}, 1, "", true));
Call(GM_885, V.Undef, ((V)("pong")), PG0_111, Arr(((V)("serve")), ((V)("rally")), ((V)("smash")), ((V)("yay")), ((V)("serve")), ((V)("rally")), ((V)("oops")), ((V)("sig"))), PGB_112, Arr(((V)(300D)), ((V)(0D)), ((V)(0D)), ((V)(400D))), Fn((V _arrowThis982, int _argc975, V st_981, V _a978, V _a979, V _a980, V[] _rest976) => {
return Call(puckProp_89, V.Undef, st_981, pc_883, ((V)(1D)));
}, 1, "", true));
Call(GM_885, V.Undef, ((V)("tether")), ST0_38, Arr(((V)("punch")), ((V)("track")), ((V)("duck")), ((V)("punch")), ((V)("double")), ((V)("yay")), ((V)("track")), ((V)("sig"))), TTB_113, Arr(((V)(400D)), ((V)(300D))));
Call(GM_885, V.Undef, ((V)("villa")), SB_881, Arr(((V)("look")), ((V)("wave")), ((V)("wiggle")), ((V)("yawn")), ((V)("giggle")), ((V)("sig")), ((V)("doze")), ((V)("nod"))), NewObj(0).V, Arr(((V)(900D)), ((V)(1400D)), ((V)(1100D))));
Call(GM_885, V.Undef, ((V)("hop")), ST0_38, Arr(((V)("toss")), ((V)("hops")), ((V)("twirl")), ((V)("hopback")), ((V)("pick")), ((V)("yay")), ((V)("sig"))), HSB_114, Arr(((V)(400D)), ((V)(200D)), ((V)(200D)), ((V)(200D)), ((V)(300D))));
Call(GM_885, V.Undef, ((V)("tunnel")), TU0_116, Arr(((V)("crawl")), ((V)("peek")), ((V)("crawl")), ((V)("pop")), ((V)("crawl")), ((V)("giggle")), ((V)("sig"))), TUB_117, Arr(((V)(300D)), ((V)(500D))));
Call(GM_885, V.Undef, ((V)("frisbee")), ST0_38, Arr(((V)("throw")), ((V)("catch")), ((V)("yay")), ((V)("throw")), ((V)("catch")), ((V)("sig")), ((V)("throw")), ((V)("catch")), ((V)("clap"))), FRB_118, Arr(((V)(300D)), ((V)(0D)), ((V)(400D))), Fn((V _arrowThis990, int _argc983, V st_989, V _a986, V _a987, V _a988, V[] _rest984) => {
return Call(frisbeeProp_119, V.Undef, st_989, (GetC(X_877, "fc2", ref _ic[275]) is var _t991 && Truthy(_t991) ? _t991 : ((V)("#ffcc3a"))));
}, 1, "", true));
Call(GM_885, V.Undef, ((V)("cheer")), ST0_38, Arr(((V)("clap")), ((V)("watch")), ((V)("yay")), ((V)("look")), ((V)("clap")), ((V)("sig")), ((V)("wave")), ((V)("oops")), ((V)("clap"))), NewObj(0).V, Arr(((V)(500D)), ((V)(800D)), ((V)(600D))));
InvokeC(R_10, "add", ref _ic[276], S_880);
Set(R_10, "HS", Object_assign((GetC(R_10, "HS", ref _ic[277]) is var _t992 && Truthy(_t992) ? _t992 : NewObj(0).V), S_880));
if (Truthy(key_876)) {
SetK(CX_120, key_876, X_877);
}
return default;
}, 2, "cBuild", false);
R_10 = GetC(G("window"), "RiveRig", ref _ic[278]);
REST_11 = GetC(R_10, "REST", ref _ic[279]);
{ V _t993 = H_9;
if (_t993.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t993));
{ V _t994 = Get(_t993, "TL");
TL_12 = _t994; }
{ V _t995 = Get(_t993, "BEAT");
BEAT_13 = _t995; }
{ V _t996 = Get(_t993, "hand");
hand_14 = _t996; }
{ V _t997 = Get(_t993, "both");
both_15 = _t997; }
{ V _t998 = Get(_t993, "SIDE");
SIDE_16 = _t998; }
{ V _t999 = Get(_t993, "SIT0");
SIT0_17 = _t999; }
{ V _t1000 = Get(_t993, "PROF");
PROF_18 = _t1000; }
{ V _t1001 = Get(_t993, "BB");
BB_19 = _t1001; }
{ V _t1002 = Get(_t993, "ICON");
ICON_20 = _t1002; }
{ V _t1003 = Get(_t993, "o");
o_21 = _t1003; }
{ V _t1004 = Get(_t993, "sitdown");
sitdown_22 = _t1004; }
{ V _t1005 = Get(_t993, "standup");
standup_23 = _t1005; }
{ V _t1006 = Get(_t993, "gnd");
gnd_24 = _t1006; }
{ V _t1007 = Get(_t993, "rside");
rside_25 = _t1007; }
{ V _t1008 = Get(_t993, "G");
G_26 = _t1008; }
{ V _t1009 = Get(_t993, "facing");
facing_27 = _t1009; }
{ V _t1010 = Get(_t993, "ss");
ss_28 = _t1010; }
{ V _t1011 = Get(_t993, "cl");
cl_29 = _t1011; }
{ V _t1012 = Get(_t993, "r2");
r2_30 = _t1012; }
{ V _t1013 = Get(_t993, "shade");
shade_31 = _t1013; }
{ V _t1014 = Get(_t993, "ci");
ci_32 = _t1014; }
{ V _t1015 = Get(_t993, "pa");
pa_33 = _t1015; }
{ V _t1016 = Get(_t993, "lerp");
lerp_34 = _t1016; }
{ V _t1017 = Get(_t993, "okp");
okp_35 = _t1017; }
{ V _t1018 = Get(_t993, "BATH0");
BATH0_36 = _t1018; } }
if ((!(Truthy(sitdown_22)) || !(Truthy(G_26)))) {
InvokeC(G("console"), "warn", ref _ic[280], ((V)("house-cx: house-moves.js too old")));
return default;
}
K_37 = GetC(G("Object"), "keys", ref _ic[281]);
ST0_38 = NewObj(31).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("pitch", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("smile", ((V)(0.7))).Put("hap", ((V)(0.3))).Put("armL", ((V)(20D))).Put("armR", ((V)(20D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lean", ((V)(0D))).Put("tilt", ((V)(0D))).Put("x", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("puff", ((V)(0D))).Put("htilt", ((V)(0D))).Put("close", ((V)(0D))).Put("wide", ((V)(0D))).Put("sqz", ((V)(0D))).Put("turn", ((V)(0D))).Put("spin", ((V)(0D))).Put("tongue", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("frown", ((V)(0D))).V;
S0_39 = Fn((V _arrowThis1027, int _argc1019, V x_1025, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
V a_1026 = default;
a_1026 = RestArgs(1, _argc1019, x_1025, _a1022, _a1023, _a1024, _rest1020);
return CallSpread(o_21, V.Undef, new ArrBuilder().Add(ST0_38).Spread(a_1026).Add((x_1025 is var _t1028 && Truthy(_t1028) ? _t1028 : NewObj(0).V)).V);
}, 2, "", true);
flyF_41 = Fn((V _arrowThis1038, int _argc1029, V L_1035, V tl_1036, V F_1037, V _a1034, V[] _rest1030) => {
V e_1039 = default;
double d_1040 = 0;
e_1039 = V.Null;
InvokeC((L_1035 is var _t1049 && Truthy(_t1049) ? _t1049 : Arr()), "forEach", ref _ic[282], Fn((V _arrowThis1048, int _argc1041, V v_1047, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
if (Le(v_1047, tl_1036)) {
e_1039 = v_1047;
}
return default;
}, 1, "", true));
if (e_1039.IsNullish) {
return V.Null;
}
d_1040 = (ToNum(tl_1036) - ToNum(e_1039));
if (Lt(((V)(d_1040)), GetC(F_1037, "fly", ref _ic[283]))) {
return Arr(((V)("fly")), ((V)((d_1040 / ToNum(GetC(F_1037, "fly", ref _ic[284]))))), e_1039, ((V)(d_1040)));
}
if (Lt(((V)(d_1040)), GetC(F_1037, "away", ref _ic[285]))) {
return Arr(((V)("away")), ((V)(1D)), e_1039, ((V)(d_1040)));
}
if (Lt(((V)(d_1040)), Add(GetC(F_1037, "away", ref _ic[286]), GetC(F_1037, "ret", ref _ic[287])))) {
return Arr(((V)("ret")), ((V)(((d_1040 - ToNum(GetC(F_1037, "away", ref _ic[288]))) / ToNum(GetC(F_1037, "ret", ref _ic[289]))))), e_1039, ((V)(d_1040)));
}
return V.Null;
return default;
}, 3, "", true);
g0_42 = FnTup((V _arrowThis1057, int _argc1050, V I_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
V gx_1058 = default;
V gy_1059 = default;
{ Tup _t1060 = CallT(gnd_24, V.Undef, I_1056).Listed();
gx_1058 = _t1060.Get(0);
gy_1059 = _t1060.Get(1);
}
return new Tup(((V)((ToNum(gx_1058) - ToNum(((GetC(I_1056, "lastP", ref _ic[290]) is var _t1061 && !Truthy(_t1061) ? _t1061 : GetC(GetC(I_1056, "lastP", ref _ic[291]), "x", ref _ic[292])) is var _t1062 && Truthy(_t1062) ? _t1062 : ((V)(0D))))))), gy_1059);
return default;
}, 1, "", true);
mid_43 = FnTup((V _arrowThis1070, int _argc1063, V W_1069, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
return (Truthy((Call(okp_35, V.Undef, GetC(W_1069, "pawL", ref _ic[293])) is var _t1071 && !Truthy(_t1071) ? _t1071 : Call(okp_35, V.Undef, GetC(W_1069, "pawR", ref _ic[294])))) ? new Tup(((V)((ToNum(Add(GetIdx(GetC(W_1069, "pawL", ref _ic[295]), 0D), GetIdx(GetC(W_1069, "pawR", ref _ic[296]), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetC(W_1069, "pawL", ref _ic[297]), 1D), GetIdx(GetC(W_1069, "pawR", ref _ic[298]), 1D))) / 2D)))) : Tup.Of(GetC(W_1069, "pawR", ref _ic[299])));
}, 1, "", true);
hx_44 = Fn((V _arrowThis1079, int _argc1072, V h_1078, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
return InvokeC(Arr(((V)(1D)), ((V)(3D)), ((V)(5D))), "map", ref _ic[301], Fn((V _arrowThis1087, int _argc1080, V i_1086, V _a1083, V _a1084, V _a1085, V[] _rest1081) => {
return ((V)(ParseInt(InvokeC(h_1078, "slice", ref _ic[300], i_1086, Add(i_1086, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true));
}, 1, "", true);
mixC_45 = Fn((V _arrowThis1097, int _argc1088, V a_1094, V b_1095, V u_1096, V _a1093, V[] _rest1089) => {
V A_1098 = default;
V B_1099 = default;
A_1098 = Call(hx_44, V.Undef, a_1094);
B_1099 = Call(hx_44, V.Undef, b_1095);
return ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(InvokeC(A_1098, "map", ref _ic[302], Fn((V _arrowThis1108, int _argc1100, V v_1106, V i_1107, V _a1104, V _a1105, V[] _rest1101) => {
return ((V)(Round(ToNum(Add(v_1106, ((V)(((ToNum(GetK(B_1099, i_1107)) - ToNum(v_1106)) * ToNum(Call(cl_29, V.Undef, u_1096, ((V)(0D)), ((V)(1D))))))))))));
}, 2, "", true)), "join", ref _ic[303], ((V)(",")))).S(")").End()));
return default;
}, 3, "", true);
push_46 = Fn((V _arrowThis1118, int _argc1109, V rec_1115, V k_1116, V v_1117, V _a1114, V[] _rest1110) => {
return InvokeC(SetK(rec_1115, k_1116, (GetK(rec_1115, k_1116) is var _t1119 && Truthy(_t1119) ? _t1119 : Arr())), "push", ref _ic[304], v_1117);
}, 3, "", true);
COM_49 = NewObj(5).Put("yay", Fn((V _self1120, int _argc1121, V t_1127, V X_1128, V _a1125, V _a1126, V[] _rest1122) => {
if (_self1120.IsNullish) _self1120 = GlobalV;
Call(cheer_47, V.Undef, t_1127, X_1128);
return t_1127;
return default;
}, 2, "yay", false)).Put("oops", Fn((V _self1129, int _argc1130, V t_1136, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
if (_self1129.IsNullish) _self1129 = GlobalV;
Call(frown_48, V.Undef, t_1136);
return t_1136;
return default;
}, 1, "oops", false)).Put("watch", Fn((V _self1137, int _argc1138, V t_1144, V _a1141, V _a1142, V _a1143, V[] _rest1139) => {
if (_self1137.IsNullish) _self1137 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1144, "to", ref _ic[305], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-15D)))), NewObj(5).Put("armR", ((V)(118D))).Put("lx", ((V)(0.9))).Put("ly", ((V)((-0.2)))).Put("htilt", ((V)(6D))).Put("lean", ((V)(0.4))).V), ((V)("io"))), "wait", ref _ic[306], ((V)(900D))), "to", ref _ic[307], ((V)(240D)), NewObj(2).Put("lx", ((V)(0.6))).Put("ly", ((V)(0.2))).V), "wait", ref _ic[308], ((V)(400D)));
return InvokeC(t_1144, "back", ref _ic[309], ((V)(380D)));
return default;
}, 1, "watch", false)).Put("pant", Fn((V _self1145, int _argc1146, V t_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
V Q_1153 = default;
if (_self1145.IsNullish) _self1145 = GlobalV;
Q_1153 = (GetC(GetC(t_1152, "B", ref _ic[310]), "sq", ref _ic[311]) is var _t1154 && Truthy(_t1154) ? _t1154 : ((V)(0D)));
InvokeC(Invoke(InvokeC(t_1152, "to", ref _ic[312], ((V)(200D)), NewObj(4).Put("open", ((V)(0.45))).Put("mw", ((V)(0.7))).Put("tongue", ((V)(0.4))).Put("close", ((V)(0.3))).V), "osc", ((V)(1200D)), ((V)(8D)), NewObj(1).Put("sq", Add(Q_1153, ((V)(0.03)))).V, NewObj(1).Put("sq", ((V)((ToNum(Q_1153) - 0.01)))).V, ((V)("l"))), "fx", ref _ic[313], ((V)("sweat")), ((V)("head")), ((V)(1D)));
return InvokeC(t_1152, "back", ref _ic[314], ((V)(300D)));
return default;
}, 1, "pant", false)).Put("clap", Fn((V _self1155, int _argc1156, V t_1162, V _a1159, V _a1160, V _a1161, V[] _rest1157) => {
if (_self1155.IsNullish) _self1155 = GlobalV;
InvokeC(t_1162, "to", ref _ic[315], ((V)(240D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(10D)), ((V)((-6D)))), NewObj(5).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V), ((V)("o")));
{
double i_1163 = 0;
i_1163 = 0D;
while (true) {
if (!((i_1163 < 5D))) break;
InvokeC(InvokeC(t_1162, "to", ref _ic[316], ((V)(110D)), NewObj(2).Put("hLx", ((V)(6D))).Put("hRx", ((V)((-6D)))).V, ((V)("l"))), "to", ref _ic[317], ((V)(110D)), NewObj(2).Put("hLx", ((V)(11D))).Put("hRx", ((V)((-11D)))).V, ((V)("l")));
i_1163++;
}
}
return InvokeC(t_1162, "back", ref _ic[318], ((V)(340D)));
return default;
}, 1, "clap", false)).V;
BW0_52 = Call(S0_39, V.Undef, NewObj(7).Put("pitch", ((V)((-0.3)))).Put("ly", ((V)(0.9))).Put("sq", ((V)(0.07))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("smile", ((V)(0.8))).Put("hap", ((V)(0.4))).V, Call(both_15, V.Undef, ((V)(4D)), ((V)(4D))));
BWB_53 = NewObj(6).Put("munch", Fn((V _self1165, int _argc1166, V t_1172, V X_1173, V rec_1174, V _a1171, V[] _rest1167) => {
V B_1175 = default;
if (_self1165.IsNullish) _self1165 = GlobalV;
B_1175 = GetC(t_1172, "B", ref _ic[319]);
InvokeC(t_1172, "to", ref _ic[322], ((V)(260D)), NewObj(4).Put("pitch", ((V)((ToNum(GetC(B_1175, "pitch", ref _ic[320])) - 0.12)))).Put("sq", Add(GetC(B_1175, "sq", ref _ic[321]), ((V)(0.03)))).Put("lift", ((V)((-0.6)))).Put("open", ((V)(0.4))).V, ((V)("io")));
Call(push_46, V.Undef, rec_1174, ((V)("bite")), GetC(t_1172, "t", ref _ic[323]));
Invoke(InvokeC(Invoke(t_1172, "osc", ((V)(1200D)), ((V)(4D)), NewObj(2).Put("open", ((V)(0.42))).Put("puff", ((V)(0.15))).V, NewObj(2).Put("open", ((V)(0D))).Put("puff", ((V)(0.5))).V, ((V)("l"))), "fx", ref _ic[324], ((V)("crumb")), ((V)("mouth")), ((V)(3D))), "osc", ((V)(600D)), ((V)(2D)), NewObj(1).Put("open", ((V)(0.38))).V, NewObj(2).Put("open", ((V)(0D))).Put("puff", ((V)(0.4))).V, ((V)("l")));
return InvokeC(t_1172, "back", ref _ic[325], ((V)(300D)));
return default;
}, 3, "munch", false)).Put("up", Fn((V _self1176, int _argc1177, V t_1183, V _a1180, V _a1181, V _a1182, V[] _rest1178) => {
if (_self1176.IsNullish) _self1176 = GlobalV;
InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_1183, "to", ref _ic[326], ((V)(340D)), NewObj(5).Put("pitch", ((V)(0.04))).Put("ly", ((V)((-0.1)))).Put("lx", ((V)(0.5))).Put("sq", ((V)(0D))).Put("puff", ((V)(0.4))).V, ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), NewObj(1).Put("puff", ((V)(0.55))).V, NewObj(1).Put("puff", ((V)(0.2))).V, ((V)("l"))), "to", ref _ic[327], ((V)(420D)), NewObj(2).Put("lx", ((V)((-0.5)))).Put("htilt", ((V)((-4D)))).V, ((V)("io"))), "osc", ((V)(700D)), ((V)(3D)), NewObj(1).Put("puff", ((V)(0.5))).V, NewObj(1).Put("puff", ((V)(0.15))).V, ((V)("l"))), "to", ref _ic[328], ((V)(200D)), NewObj(1).Put("puff", ((V)(0D))).V);
return InvokeC(t_1183, "back", ref _ic[329], ((V)(380D)));
return default;
}, 1, "up", false)).Put("slurp", Fn((V _self1184, int _argc1185, V t_1191, V _a1188, V _a1189, V _a1190, V[] _rest1186) => {
V B_1192 = default;
if (_self1184.IsNullish) _self1184 = GlobalV;
B_1192 = GetC(t_1191, "B", ref _ic[330]);
InvokeC(InvokeC(Invoke(InvokeC(t_1191, "to", ref _ic[335], ((V)(280D)), NewObj(3).Put("pitch", ((V)((ToNum(GetC(B_1192, "pitch", ref _ic[333])) - 0.16)))).Put("sq", Add(GetC(B_1192, "sq", ref _ic[334]), ((V)(0.04)))).Put("close", ((V)(0.6))).V, ((V)("io"))), "osc", ((V)(1100D)), ((V)(6D)), NewObj(2).Put("tongue", ((V)(0.6))).Put("sq", Add(GetC(B_1192, "sq", ref _ic[331]), ((V)(0.05)))).V, NewObj(2).Put("tongue", ((V)(0.1))).Put("sq", Add(GetC(B_1192, "sq", ref _ic[332]), ((V)(0.03)))).V, ((V)("l"))), "fx", ref _ic[336], ((V)("drop")), ((V)("mouth")), ((V)(3D))), "to", ref _ic[337], ((V)(160D)), NewObj(1).Put("tongue", ((V)(0D))).V);
return InvokeC(t_1191, "back", ref _ic[338], ((V)(320D)));
return default;
}, 1, "slurp", false)).Put("lick", Fn((V _self1193, int _argc1194, V t_1200, V _a1197, V _a1198, V _a1199, V[] _rest1195) => {
if (_self1193.IsNullish) _self1193 = GlobalV;
InvokeC(Invoke(InvokeC(t_1200, "to", ref _ic[339], ((V)(300D)), NewObj(4).Put("pitch", ((V)((-0.04)))).Put("ly", ((V)(0D))).Put("close", ((V)(0.5))).Put("smile", ((V)(1D))).V, ((V)("io"))), "osc", ((V)(1000D)), ((V)(4D)), NewObj(1).Put("tongue", ((V)(0.65))).V, NewObj(1).Put("tongue", ((V)(0.15))).V, ((V)("s"))), "to", ref _ic[340], ((V)(160D)), NewObj(1).Put("tongue", ((V)(0D))).V);
return InvokeC(t_1200, "back", ref _ic[341], ((V)(360D)));
return default;
}, 1, "lick", false)).Put("tummy", Fn((V _self1201, int _argc1202, V t_1208, V X_1209, V _a1206, V _a1207, V[] _rest1203) => {
if (_self1201.IsNullish) _self1201 = GlobalV;
InvokeC(BEAT_13, "belly", ref _ic[342], t_1208, ((V)((-1D))));
InvokeC(InvokeC(InvokeC(t_1208, "to", ref _ic[344], ((V)(240D)), Call(o_21, V.Undef, NewObj(3).Put("smile", ((V)(1D))).Put("hap", ((V)(1D))).Put("sqz", ((V)(0.6))).V, GetC(X_1209, "cheer", ref _ic[343])), ((V)("o"))), "fx", ref _ic[345], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _ic[346], ((V)(300D)));
return InvokeC(t_1208, "back", ref _ic[347], ((V)(380D)));
return default;
}, 2, "tummy", false)).Put("hic", Fn((V _self1210, int _argc1211, V t_1217, V _a1214, V _a1215, V _a1216, V[] _rest1212) => {
V B_1218 = default;
if (_self1210.IsNullish) _self1210 = GlobalV;
B_1218 = GetC(t_1217, "B", ref _ic[348]);
{
double i_1219 = 0;
i_1219 = 0D;
while (true) {
if (!((i_1219 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_1217, "to", ref _ic[351], ((V)(80D)), NewObj(4).Put("sq", ((V)((ToNum(GetC(B_1218, "sq", ref _ic[350])) - 0.07)))).Put("lift", ((V)(1.8))).Put("wide", ((V)(0.9))).Put("open", ((V)(0.2))).V, ((V)("o"))), "to", ref _ic[352], ((V)(160D)), NewObj(2).Put("sq", GetC(B_1218, "sq", ref _ic[349])).Put("lift", ((V)(0D))).V, ((V)("i"))), "fx", ref _ic[353], ((V)("bubble")), ((V)("mouth")), ((V)(1D))), "wait", ref _ic[354], ((V)(420D)));
i_1219++;
}
}
InvokeC(BEAT_13, "giggle", ref _ic[355], t_1217, ((V)((-1D))));
return t_1217;
return default;
}, 1, "hic", false)).V;
DS0_54 = Call(S0_39, V.Undef, NewObj(5).Put("pitch", ((V)((-0.16)))).Put("ly", ((V)(0.7))).Put("armL", ((V)(28D))).Put("armR", ((V)(30D))).Put("smile", ((V)(0.6))).V, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)((-1D)))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(0D))));
DSB_55 = NewObj(5).Put("scrub", Fn((V _self1221, int _argc1222, V t_1228, V X_1229, V rec_1230, V _a1227, V[] _rest1223) => {
V B_1231 = default;
V a_1232 = default;
if (_self1221.IsNullish) _self1221 = GlobalV;
B_1231 = GetC(t_1228, "B", ref _ic[356]);
a_1232 = GetC(t_1228, "t", ref _ic[357]);
InvokeC(t_1228, "to", ref _ic[358], ((V)(200D)), NewObj(2).Put("sqz", ((V)(0.3))).Put("smile", ((V)(0.9))).V);
{
double i_1233 = 0;
i_1233 = 0D;
while (true) {
if (!((i_1233 < 8D))) break;
InvokeC(InvokeC(t_1228, "to", ref _ic[363], ((V)(115D)), NewObj(2).Put("hRx", ((V)((ToNum(GetC(B_1231, "hRx", ref _ic[361])) - 2.4)))).Put("hRy", ((V)((ToNum(GetC(B_1231, "hRy", ref _ic[362])) - 1.6)))).V, ((V)("l"))), "to", ref _ic[364], ((V)(115D)), NewObj(2).Put("hRx", Add(GetC(B_1231, "hRx", ref _ic[359]), ((V)(1D)))).Put("hRy", Add(GetC(B_1231, "hRy", ref _ic[360]), ((V)(1.4)))).V, ((V)("l")));
if (((i_1233 % 3D) == 0D)) {
InvokeC(t_1228, "fx", ref _ic[365], ((V)("foam")), ((V)("pawR")), ((V)(2D)));
}
i_1233++;
}
}
Call(push_46, V.Undef, rec_1230, ((V)("sc")), Arr(a_1232, GetC(t_1228, "t", ref _ic[366])));
return InvokeC(t_1228, "back", ref _ic[367], ((V)(260D)));
return default;
}, 3, "scrub", false)).Put("rinse", Fn((V _self1235, int _argc1236, V t_1242, V _a1239, V _a1240, V _a1241, V[] _rest1237) => {
V B_1243 = default;
if (_self1235.IsNullish) _self1235 = GlobalV;
B_1243 = GetC(t_1242, "B", ref _ic[368]);
InvokeC(InvokeC(Invoke(InvokeC(t_1242, "to", ref _ic[373], ((V)(300D)), NewObj(5).Put("hLy", Add(GetC(B_1243, "hLy", ref _ic[371]), ((V)(3D)))).Put("hRy", Add(GetC(B_1243, "hRy", ref _ic[372]), ((V)(3D)))).Put("armL", ((V)(22D))).Put("armR", ((V)(24D))).Put("ly", ((V)(0.9))).V, ((V)("io"))), "osc", ((V)(1100D)), ((V)(4D)), NewObj(2).Put("tilt", ((V)(3D))).Put("hLx", Add(GetC(B_1243, "hLx", ref _ic[369]), ((V)(1.4)))).V, NewObj(2).Put("tilt", ((V)((-3D)))).Put("hLx", ((V)((ToNum(GetC(B_1243, "hLx", ref _ic[370])) - 1D)))).V, ((V)("s"))), "fx", ref _ic[374], ((V)("drop")), ((V)("pawL")), ((V)(4D))), "fx", ref _ic[375], ((V)("splash")), ((V)("pawL")), ((V)(2D)));
return InvokeC(t_1242, "back", ref _ic[376], ((V)(320D)));
return default;
}, 1, "rinse", false)).Put("squeak", Fn((V _self1244, int _argc1245, V t_1251, V _a1248, V _a1249, V _a1250, V[] _rest1246) => {
V B_1252 = default;
if (_self1244.IsNullish) _self1244 = GlobalV;
B_1252 = GetC(t_1251, "B", ref _ic[377]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1251, "to", ref _ic[379], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-11D)))), NewObj(5).Put("armL", ((V)(54D))).Put("pitch", Add(GetC(B_1252, "pitch", ref _ic[378]), ((V)(0.22)))).Put("ly", ((V)((-0.3)))).Put("lx", ((V)((-0.5)))).Put("wide", ((V)(0.5))).V), ((V)("io"))), "fx", ref _ic[380], ((V)("spark")), ((V)("pawL")), ((V)(4D))), "to", ref _ic[381], ((V)(200D)), NewObj(4).Put("winkR", ((V)(1D))).Put("sqz", ((V)(0.5))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.7))).V, ((V)("o"))), "wait", ref _ic[382], ((V)(500D))), "to", ref _ic[383], ((V)(160D)), NewObj(1).Put("winkR", ((V)(0D))).V);
return InvokeC(t_1251, "back", ref _ic[384], ((V)(400D)));
return default;
}, 1, "squeak", false)).Put("stack", Fn((V _self1253, int _argc1254, V t_1260, V X_1261, V rec_1262, V _a1259, V[] _rest1255) => {
V B_1263 = default;
V a_1264 = default;
if (_self1253.IsNullish) _self1253 = GlobalV;
B_1263 = GetC(t_1260, "B", ref _ic[385]);
a_1264 = GetC(t_1260, "t", ref _ic[386]);
InvokeC(InvokeC(t_1260, "to", ref _ic[388], ((V)(420D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(16D)), ((V)(2D))), NewObj(5).Put("armL", ((V)(34D))).Put("lean", ((V)(0.8))).Put("tilt", ((V)(3D))).Put("lx", ((V)(0.8))).Put("ly", ((V)(0.6))).V), ((V)("io"))), "to", ref _ic[389], ((V)(140D)), NewObj(2).Put("hLy", ((V)(4D))).Put("sq", Add(GetC(B_1263, "sq", ref _ic[387]), ((V)(0.03)))).V, ((V)("i")));
Call(push_46, V.Undef, rec_1262, ((V)("st")), Arr(a_1264, GetC(t_1260, "t", ref _ic[390])));
InvokeC(t_1260, "wait", ref _ic[391], ((V)(200D)));
return InvokeC(t_1260, "back", ref _ic[392], ((V)(420D)));
return default;
}, 3, "stack", false)).Put("bubble", Fn((V _self1265, int _argc1266, V t_1272, V _a1269, V _a1270, V _a1271, V[] _rest1267) => {
if (_self1265.IsNullish) _self1265 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1272, "to", ref _ic[393], ((V)(260D)), NewObj(5).Put("puff", ((V)(0.8))).Put("open", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)((-0.4)))).Put("pitch", ((V)(0.12))).V), "to", ref _ic[394], ((V)(500D)), NewObj(3).Put("puff", ((V)(0.2))).Put("open", ((V)(0.2))).Put("mw", ((V)(0.4))).V, ((V)("s"))), "fx", ref _ic[395], ((V)("bubble")), ((V)("mouth")), ((V)(2D))), "to", ref _ic[396], ((V)(200D)), NewObj(4).Put("wide", ((V)(0.8))).Put("open", ((V)(0.4))).Put("mw", ((V)(1D))).Put("puff", ((V)(0D))).V, ((V)("o"))), "wait", ref _ic[397], ((V)(300D)));
InvokeC(BEAT_13, "giggle", ref _ic[398], t_1272, ((V)(1D)));
return t_1272;
return default;
}, 1, "bubble", false)).V;
PLATE_56 = Fn((V _arrowThis1280, int _argc1273, V d_1279, V _a1276, V _a1277, V _a1278, V[] _rest1274) => {
return ((V)(string.Concat("<ellipse cx=\"0\" cy=\"0\" rx=\"6\" ry=\"2.4\" fill=\"#ffffff\" stroke=\"#9fb4c9\" stroke-width=\"0.45\"/><ellipse cx=\"0\" cy=\"-0.2\" rx=\"3.8\" ry=\"1.3\" fill=\"none\" stroke=\"#5ab4f0\" stroke-width=\"0.4\" opacity=\"0.8\"/>", (GtN(d_1279, 0.03) ? JsStrBuf.Begin().S("<g opacity=\"").V(Call(r2_30, V.Undef, d_1279)).S("\">").V(Call(ci_32, V.Undef, ((V)((-2D))), ((V)((-0.2))), ((V)(0.9)), ((V)("#c9a46a")))).V(Call(ci_32, V.Undef, ((V)(1.6)), ((V)(0.4)), ((V)(0.7)), ((V)("#b9864a")))).V(Call(ci_32, V.Undef, ((V)(0.4)), ((V)((-0.6))), ((V)(0.5)), ((V)("#d9b07a")))).S("</g>").End() : ""))));
}, 1, "", true);
SPONGE_57 = ((V)("<rect x=\"-2.4\" y=\"-1.6\" width=\"4.8\" height=\"3.2\" rx=\"0.7\" fill=\"#ffd24a\" stroke=\"#d9a22a\" stroke-width=\"0.35\"/><rect x=\"-2.4\" y=\"-1.6\" width=\"4.8\" height=\"1.1\" rx=\"0.5\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.3\"/>"));
GR0_59 = Call(S0_39, V.Undef, NewObj(6).Put("pitch", ((V)((-0.12)))).Put("ly", ((V)(0.6))).Put("armR", ((V)(40D))).Put("armL", ((V)(18D))).Put("smile", ((V)(0.8))).Put("hap", ((V)(0.4))).V, Call(hand_14, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-4D)))), Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(2D))));
GRB_60 = NewObj(6).Put("poke", Fn((V _self1281, int _argc1282, V t_1288, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
V B_1289 = default;
if (_self1281.IsNullish) _self1281 = GlobalV;
B_1289 = GetC(t_1288, "B", ref _ic[399]);
InvokeC(Invoke(InvokeC(t_1288, "to", ref _ic[404], ((V)(200D)), NewObj(1).Put("sqz", ((V)(0.2))).V), "osc", ((V)(1000D)), ((V)(4D)), NewObj(2).Put("hRy", Add(GetC(B_1289, "hRy", ref _ic[400]), ((V)(2.4)))).Put("armR", ((V)((ToNum(GetC(B_1289, "armR", ref _ic[401])) - 4D)))).V, NewObj(2).Put("hRy", GetC(B_1289, "hRy", ref _ic[402])).Put("armR", GetC(B_1289, "armR", ref _ic[403])).V, ((V)("io"))), "fx", ref _ic[405], ((V)("gust")), ((V)("pawR")), ((V)(1D)));
return InvokeC(t_1288, "back", ref _ic[406], ((V)(260D)));
return default;
}, 1, "poke", false)).Put("flip", Fn((V _self1290, int _argc1291, V t_1297, V X_1298, V rec_1299, V _a1296, V[] _rest1292) => {
V B_1300 = default;
if (_self1290.IsNullish) _self1290 = GlobalV;
B_1300 = GetC(t_1297, "B", ref _ic[407]);
InvokeC(t_1297, "to", ref _ic[411], ((V)(240D)), NewObj(4).Put("hRy", Add(GetC(B_1300, "hRy", ref _ic[408]), ((V)(3D)))).Put("armR", ((V)((ToNum(GetC(B_1300, "armR", ref _ic[409])) - 8D)))).Put("sq", Add(GetC(B_1300, "sq", ref _ic[410]), ((V)(0.04)))).Put("wide", ((V)(0.3))).V, ((V)("io")));
Call(push_46, V.Undef, rec_1299, ((V)("fl")), GetC(t_1297, "t", ref _ic[412]));
InvokeC(t_1297, "to", ref _ic[417], ((V)(150D)), NewObj(7).Put("hRy", ((V)((ToNum(GetC(B_1300, "hRy", ref _ic[413])) - 7D)))).Put("armR", Add(GetC(B_1300, "armR", ref _ic[414]), ((V)(30D)))).Put("sq", ((V)((ToNum(GetC(B_1300, "sq", ref _ic[415])) - 0.03)))).Put("ly", ((V)((-0.6)))).Put("pitch", Add(GetC(B_1300, "pitch", ref _ic[416]), ((V)(0.2)))).Put("open", ((V)(0.4))).Put("mw", ((V)(0.6))).V, ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1297, "to", ref _ic[423], ((V)(320D)), NewObj(3).Put("ly", ((V)((-0.9)))).Put("pitch", Add(GetC(B_1300, "pitch", ref _ic[422]), ((V)(0.28)))).Put("wide", ((V)(0.7))).V, ((V)("o"))), "to", ref _ic[424], ((V)(330D)), NewObj(4).Put("ly", GetC(B_1300, "ly", ref _ic[418])).Put("pitch", GetC(B_1300, "pitch", ref _ic[419])).Put("hRy", GetC(B_1300, "hRy", ref _ic[420])).Put("armR", GetC(B_1300, "armR", ref _ic[421])).V, ((V)("i"))), "fx", ref _ic[425], ((V)("gust")), ((V)("pawR")), ((V)(1D))), "to", ref _ic[426], ((V)(220D)), NewObj(6).Put("sqz", ((V)(0.7))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("mw", ((V)(1D))).Put("wide", ((V)(0D))).V, ((V)("o"))), "wait", ref _ic[427], ((V)(300D)));
return InvokeC(t_1297, "back", ref _ic[428], ((V)(320D)));
return default;
}, 3, "flip", false)).Put("smoke", Fn((V _self1301, int _argc1302, V t_1308, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
V B_1309 = default;
if (_self1301.IsNullish) _self1301 = GlobalV;
B_1309 = GetC(t_1308, "B", ref _ic[429]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1308, "to", ref _ic[431], ((V)(260D)), NewObj(5).Put("lean", ((V)((-1D)))).Put("pitch", Add(GetC(B_1309, "pitch", ref _ic[430]), ((V)(0.14)))).Put("close", ((V)(0.8))).Put("sqz", ((V)(0.9))).Put("puff", ((V)(0.4))).V, ((V)("o"))), "osc", ((V)(1200D)), ((V)(5D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(2D)), ((V)((-6D)))), NewObj(1).Put("armL", ((V)(72D))).V), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(2D)), ((V)((-4D)))), NewObj(1).Put("armL", ((V)(44D))).V), ((V)("io"))), "fx", ref _ic[432], ((V)("sweat")), ((V)("head")), ((V)(1D))), "to", ref _ic[433], ((V)(220D)), NewObj(3).Put("puff", ((V)(0D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.5))).V, ((V)("o"))), "fx", ref _ic[434], ((V)("gust")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1308, "back", ref _ic[435], ((V)(400D)));
return default;
}, 1, "smoke", false)).Put("season", Fn((V _self1310, int _argc1311, V t_1317, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
if (_self1310.IsNullish) _self1310 = GlobalV;
InvokeC(Invoke(InvokeC(t_1317, "to", ref _ic[436], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(4D)), ((V)((-6D)))), NewObj(2).Put("armL", ((V)(64D))).Put("lx", ((V)(0.4))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(5D)), NewObj(2).Put("hLy", ((V)((-8D)))).Put("tilt", ((V)(1D))).V, NewObj(2).Put("hLy", ((V)((-5D)))).Put("tilt", ((V)((-1D)))).V, ((V)("l"))), "fx", ref _ic[437], ((V)("sand")), ((V)("pawL")), ((V)(4D)));
return InvokeC(t_1317, "back", ref _ic[438], ((V)(320D)));
return default;
}, 1, "season", false)).Put("sniff", Fn((V _self1318, int _argc1319, V t_1325, V _a1322, V _a1323, V _a1324, V[] _rest1320) => {
if (_self1318.IsNullish) _self1318 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1325, "to", ref _ic[439], ((V)(380D)), NewObj(5).Put("pitch", ((V)((-0.04)))).Put("close", ((V)(0.7))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.7))).Put("puff", ((V)(0.2))).V, ((V)("s"))), "fx", ref _ic[440], ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _ic[441], ((V)(600D))), "to", ref _ic[442], ((V)(200D)), NewObj(3).Put("close", ((V)(0D))).Put("wide", ((V)(0.4))).Put("puff", ((V)(0D))).V, ((V)("o")));
return InvokeC(t_1325, "back", ref _ic[443], ((V)(360D)));
return default;
}, 1, "sniff", false)).Put("serve", Fn((V _self1326, int _argc1327, V t_1333, V X_1334, V rec_1335, V _a1332, V[] _rest1328) => {
V a_1336 = default;
if (_self1326.IsNullish) _self1326 = GlobalV;
a_1336 = GetC(t_1333, "t", ref _ic[444]);
InvokeC(t_1333, "to", ref _ic[446], ((V)(320D)), Call(o_21, V.Undef, NewObj(9).Put("armR", ((V)(140D))).Put("hRy", ((V)((-10D)))).Put("hRx", ((V)(2D))).Put("ly", ((V)((-0.6)))).Put("pitch", ((V)(0.12))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.5))).Put("wide", ((V)(0.4))).V, GetC(X_1334, "cheer", ref _ic[445])), ((V)("o")));
if (Truthy(GetC(X_1334, "cheerFx", ref _ic[447]))) {
InvokeSpread(t_1333, "fx", new ArrBuilder().Spread(GetC(X_1334, "cheerFx", ref _ic[448])).V);
} else {
InvokeC(t_1333, "fx", ref _ic[449], ((V)("spark")), ((V)("pawR")), ((V)(3D)));
}
InvokeC(t_1333, "wait", ref _ic[450], ((V)(800D)));
Call(push_46, V.Undef, rec_1335, ((V)("sv")), Arr(a_1336, GetC(t_1333, "t", ref _ic[451])));
return InvokeC(t_1333, "back", ref _ic[452], ((V)(420D)));
return default;
}, 3, "serve", false)).V;
TONGS_61 = ((V)("<path d=\"M0-0.6L13-1.6M0 0.6L13 1.6\" stroke=\"#9aa3b2\" stroke-width=\"0.9\" stroke-linecap=\"round\"/><path d=\"M-2.4-0.8H1V0.8H-2.4Z\" fill=\"#3b2a24\"/><path d=\"M12.4-2.4L14.2-1.2M12.4 2.4L14.2 1.2\" stroke=\"#7a8392\" stroke-width=\"0.7\" stroke-linecap=\"round\"/>"));
PATTY_62 = Fn((V _arrowThis1344, int _argc1337, V k_1343, V _a1340, V _a1341, V _a1342, V[] _rest1338) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"4.4\" ry=\"1.7\" fill=\"").V(Call(mixC_45, V.Undef, ((V)("#e98a8a")), ((V)("#7a4428")), k_1343)).S("\" stroke=\"#5a3018\" stroke-width=\"0.4\"/><path d=\"M-2.6-0.3H2.6M-1.6 0.6H1.8\" stroke=\"#3a1e10\" stroke-width=\"0.45\" opacity=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(k_1343) * 0.8))))).S("\"/><ellipse cx=\"-1.4\" cy=\"-0.7\" rx=\"1.4\" ry=\"0.4\" fill=\"#ffffff\" opacity=\"0.25\"/>").End()));
}, 1, "", true);
TW0_64 = Call(S0_39, V.Undef, NewObj(3).Put("lx", ((V)(0.7))).Put("ly", ((V)(0.4))).Put("pitch", ((V)((-0.04)))).V);
TWB_65 = NewObj(3).Put("tap", Fn((V _self1345, int _argc1346, V t_1352, V _a1349, V _a1350, V _a1351, V[] _rest1347) => {
if (_self1345.IsNullish) _self1345 = GlobalV;
Invoke(InvokeC(t_1352, "to", ref _ic[453], ((V)(300D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(4D)), ((V)(4D))), NewObj(3).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("close", ((V)(0.3))).V)), "osc", ((V)(1500D)), ((V)(6D)), NewObj(1).Put("footR", ((V)(1.4))).V, NewObj(1).Put("footR", ((V)(0D))).V, ((V)("o")));
return InvokeC(t_1352, "back", ref _ic[454], ((V)(300D)));
return default;
}, 1, "tap", false)).Put("peek", Fn((V _self1353, int _argc1354, V t_1360, V _a1357, V _a1358, V _a1359, V[] _rest1355) => {
if (_self1353.IsNullish) _self1353 = GlobalV;
InvokeC(InvokeC(InvokeC(t_1360, "to", ref _ic[455], ((V)(380D)), NewObj(6).Put("lean", ((V)(0.9))).Put("pitch", ((V)((-0.22)))).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.8))).Put("wide", ((V)(0.6))).Put("sq", ((V)(0.04))).V, ((V)("io"))), "wait", ref _ic[456], ((V)(700D))), "to", ref _ic[457], ((V)(200D)), NewObj(1).Put("wide", ((V)(0.2))).V);
return InvokeC(t_1360, "back", ref _ic[458], ((V)(380D)));
return default;
}, 1, "peek", false)).Put("rub", Fn((V _self1361, int _argc1362, V t_1368, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
if (_self1361.IsNullish) _self1361 = GlobalV;
Invoke(InvokeC(t_1368, "to", ref _ic[459], ((V)(300D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)((-5D)))), NewObj(5).Put("armL", ((V)(36D))).Put("armR", ((V)(36D))).Put("sqz", ((V)(0.6))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V), ((V)("io"))), "osc", ((V)(1100D)), ((V)(6D)), NewObj(2).Put("hLx", ((V)(11D))).Put("hRx", ((V)((-7D)))).V, NewObj(2).Put("hLx", ((V)(7D))).Put("hRx", ((V)((-11D)))).V, ((V)("l")));
return InvokeC(t_1368, "back", ref _ic[460], ((V)(340D)));
return default;
}, 1, "rub", false)).V;
TOAST_66 = ((V)("<path d=\"M-3-3Q-3.6-4.6-2-4.8Q0-5.6 2-4.8Q3.6-4.6 3-3V3.2H-3Z\" fill=\"#d9964a\" stroke=\"#9a5a24\" stroke-width=\"0.45\"/><path d=\"M-2.2-2.8Q-2.4-3.8-1.4-3.9Q0-4.5 1.4-3.9Q2.4-3.8 2.2-2.8V2.4H-2.2Z\" fill=\"#f2d08a\"/>"));
POB_68 = NewObj(3).Put("big", Fn((V _self1369, int _argc1370, V t_1376, V X_1377, V _a1374, V _a1375, V[] _rest1371) => {
V B_1378 = default;
V L_1379 = default;
V Q_1380 = default;
if (_self1369.IsNullish) _self1369 = GlobalV;
B_1378 = GetC(t_1376, "B", ref _ic[461]);
L_1379 = (GetC(B_1378, "lift", ref _ic[462]) is var _t1381 && Truthy(_t1381) ? _t1381 : ((V)(0D)));
Q_1380 = (GetC(B_1378, "sq", ref _ic[463]) is var _t1382 && Truthy(_t1382) ? _t1382 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1376, "to", ref _ic[467], ((V)(160D)), NewObj(2).Put("sq", Add(Q_1380, ((V)(0.14)))).Put("lift", ((V)((ToNum(L_1379) - 1D)))).V, ((V)("i"))), "to", ref _ic[468], ((V)(300D)), Call(o_21, V.Undef, NewObj(7).Put("sq", ((V)((ToNum(Q_1380) - 0.1)))).Put("lift", Add(L_1379, ((V)(8D)))).Put("armL", ((V)(130D))).Put("armR", ((V)(130D))).Put("open", ((V)(0.5))).Put("hap", ((V)(1D))).Put("wide", ((V)(0.4))).V, (GetC(X_1377, "tk", ref _ic[466]) is var _t1383 && Truthy(_t1383) ? _t1383 : NewObj(0).V)), ((V)("o"))), "to", ref _ic[469], ((V)(280D)), NewObj(4).Put("lift", L_1379).Put("sq", Add(Q_1380, ((V)(0.22)))).Put("armL", GetC(B_1378, "armL", ref _ic[464])).Put("armR", GetC(B_1378, "armR", ref _ic[465])).V, ((V)("i"))), "to", ref _ic[470], ((V)(200D)), NewObj(1).Put("sq", ((V)((ToNum(Q_1380) - 0.04)))).V, ((V)("o"))), "to", ref _ic[471], ((V)(160D)), NewObj(1).Put("sq", Q_1380).V, ((V)("io")));
return InvokeC(t_1376, "back", ref _ic[472], ((V)(300D)));
return default;
}, 2, "big", false)).Put("rock", Fn((V _self1384, int _argc1385, V t_1391, V _a1388, V _a1389, V _a1390, V[] _rest1386) => {
V L_1392 = default;
if (_self1384.IsNullish) _self1384 = GlobalV;
L_1392 = (GetC(GetC(t_1391, "B", ref _ic[473]), "lift", ref _ic[474]) is var _t1393 && Truthy(_t1393) ? _t1393 : ((V)(0D)));
Invoke(t_1391, "osc", ((V)(1600D)), ((V)(4D)), NewObj(3).Put("tilt", ((V)(6D))).Put("lift", Add(L_1392, ((V)(1.6)))).Put("x", ((V)(1D))).V, NewObj(3).Put("tilt", ((V)((-6D)))).Put("lift", Add(L_1392, ((V)(1.6)))).Put("x", ((V)((-1D)))).V, ((V)("s")));
return InvokeC(t_1391, "back", ref _ic[475], ((V)(300D)));
return default;
}, 1, "rock", false)).Put("spinb", Fn((V _self1394, int _argc1395, V t_1401, V _a1398, V _a1399, V _a1400, V[] _rest1396) => {
V L_1402 = default;
V Q_1403 = default;
if (_self1394.IsNullish) _self1394 = GlobalV;
L_1402 = (GetC(GetC(t_1401, "B", ref _ic[476]), "lift", ref _ic[477]) is var _t1404 && Truthy(_t1404) ? _t1404 : ((V)(0D)));
Q_1403 = (GetC(GetC(t_1401, "B", ref _ic[478]), "sq", ref _ic[479]) is var _t1405 && Truthy(_t1405) ? _t1405 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1401, "to", ref _ic[480], ((V)(140D)), NewObj(1).Put("sq", Add(Q_1403, ((V)(0.12)))).V, ((V)("i"))), "to", ref _ic[481], ((V)(500D)), NewObj(4).Put("spin", ((V)(360D))).Put("lift", Add(L_1402, ((V)(5D)))).Put("sq", ((V)((ToNum(Q_1403) - 0.06)))).Put("hap", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[482], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V), "to", ref _ic[483], ((V)(200D)), NewObj(2).Put("lift", L_1402).Put("sq", Add(Q_1403, ((V)(0.12)))).V, ((V)("i")));
return InvokeC(t_1401, "back", ref _ic[484], ((V)(260D)));
return default;
}, 1, "spinb", false)).V;
SP0_69 = Call(o_21, V.Undef, BATH0_36, NewObj(10).Put("wd", ((V)(0.48))).Put("sk", ((V)(5D))).Put("fm", ((V)(0D))).Put("dk", ((V)(0D))).Put("dkx", ((V)(0D))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).Put("close", ((V)(0D))).V, Call(both_15, V.Undef, ((V)(2D)), ((V)((-2D)))));
SPB_70 = NewObj(6).Put("slap", Fn((V _self1406, int _argc1407, V t_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
V Q_1414 = default;
if (_self1406.IsNullish) _self1406 = GlobalV;
Q_1414 = (GetC(GetC(t_1413, "B", ref _ic[485]), "sq", ref _ic[486]) is var _t1415 && Truthy(_t1415) ? _t1415 : ((V)(0D)));
{
double i_1416 = 0;
i_1416 = 0D;
while (true) {
if (!((i_1416 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_1413, "to", ref _ic[487], ((V)(200D)), NewObj(6).Put("armL", ((V)(96D))).Put("armR", ((V)(96D))).Put("hLy", ((V)((-6D)))).Put("hRy", ((V)((-6D)))).Put("open", ((V)(0.4))).Put("hap", ((V)(1D))).V, ((V)("o"))), "to", ref _ic[488], ((V)(130D)), NewObj(6).Put("armL", ((V)(26D))).Put("armR", ((V)(26D))).Put("hLy", ((V)(3D))).Put("hRy", ((V)(3D))).Put("sq", Add(Q_1414, ((V)(0.05)))).Put("sqz", ((V)(0.6))).V, ((V)("i"))), "fx", ref _ic[489], ((V)("splash")), ((V)("body")), ((V)(5D)));
i_1416++;
}
}
return InvokeC(t_1413, "back", ref _ic[490], ((V)(320D)));
return default;
}, 1, "slap", false)).Put("kick", Fn((V _self1418, int _argc1419, V t_1425, V _a1422, V _a1423, V _a1424, V[] _rest1420) => {
V B_1426 = default;
V Q_1427 = default;
if (_self1418.IsNullish) _self1418 = GlobalV;
B_1426 = GetC(t_1425, "B", ref _ic[491]);
Q_1427 = (GetC(B_1426, "sq", ref _ic[492]) is var _t1428 && Truthy(_t1428) ? _t1428 : ((V)(0D)));
InvokeC(InvokeC(Invoke(InvokeC(t_1425, "to", ref _ic[494], ((V)(200D)), NewObj(2).Put("lean", ((V)((-0.6)))).Put("pitch", Add((GetC(B_1426, "pitch", ref _ic[493]) is var _t1429 && Truthy(_t1429) ? _t1429 : ((V)(0D))), ((V)(0.12)))).V), "osc", ((V)(1200D)), ((V)(6D)), NewObj(3).Put("footL", ((V)(3D))).Put("footR", ((V)(0D))).Put("sq", Add(Q_1427, ((V)(0.02)))).V, NewObj(3).Put("footL", ((V)(0D))).Put("footR", ((V)(3D))).Put("sq", Q_1427).V, ((V)("l"))), "fx", ref _ic[495], ((V)("splash")), ((V)("belly")), ((V)(4D))), "fx", ref _ic[496], ((V)("drop")), ((V)("belly")), ((V)(3D)));
return InvokeC(t_1425, "back", ref _ic[497], ((V)(320D)));
return default;
}, 1, "kick", false)).Put("soak", Fn((V _self1430, int _argc1431, V t_1437, V _a1434, V _a1435, V _a1436, V[] _rest1432) => {
V B_1438 = default;
if (_self1430.IsNullish) _self1430 = GlobalV;
B_1438 = GetC(t_1437, "B", ref _ic[498]);
InvokeC(InvokeC(t_1437, "to", ref _ic[501], ((V)(400D)), NewObj(5).Put("pitch", Add((GetC(B_1438, "pitch", ref _ic[499]) is var _t1439 && Truthy(_t1439) ? _t1439 : ((V)(0D))), ((V)(0.25)))).Put("close", ((V)(0.7))).Put("wd", Add((GetC(B_1438, "wd", ref _ic[500]) is var _t1440 && Truthy(_t1440) ? _t1440 : ((V)(0D))), ((V)(0.18)))).Put("lean", ((V)((-0.6)))).Put("smile", ((V)(1D))).V, ((V)("s"))), "wait", ref _ic[502], ((V)(900D)));
return InvokeC(t_1437, "back", ref _ic[503], ((V)(400D)), V.Null, ((V)("s")));
return default;
}, 1, "soak", false)).Put("atyou", Fn((V _self1441, int _argc1442, V t_1448, V _a1445, V _a1446, V _a1447, V[] _rest1443) => {
if (_self1441.IsNullish) _self1441 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1448, "to", ref _ic[504], ((V)(300D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(10D)), ((V)(2D))), NewObj(7).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("sqz", ((V)(0.5))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).V), ((V)("io"))), "to", ref _ic[505], ((V)(140D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)((-10D)))), NewObj(3).Put("armL", ((V)(80D))).Put("armR", ((V)(80D))).Put("open", ((V)(0.5))).V), ((V)("o"))), "fx", ref _ic[506], ((V)("splash")), ((V)("head")), ((V)(7D))), "fx", ref _ic[507], ((V)("drop")), ((V)("head")), ((V)(4D))), "wait", ref _ic[508], ((V)(200D)));
InvokeC(BEAT_13, "giggle", ref _ic[509], t_1448, ((V)(1D)));
return t_1448;
return default;
}, 1, "atyou", false)).Put("duck", Fn((V _self1449, int _argc1450, V t_1456, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
if (_self1449.IsNullish) _self1449 = GlobalV;
InvokeC(Invoke(InvokeC(t_1456, "to", ref _ic[510], ((V)(300D)), NewObj(5).Put("dk", ((V)(1D))).Put("dkx", ((V)(0.6))).Put("lx", ((V)(0.7))).Put("ly", ((V)(0.6))).Put("smile", ((V)(1D))).V, ((V)("o"))), "osc", ((V)(1600D)), ((V)(2D)), NewObj(2).Put("dkx", ((V)((-0.6)))).Put("lx", ((V)((-0.7)))).V, NewObj(2).Put("dkx", ((V)(0.6))).Put("lx", ((V)(0.7))).V, ((V)("s"))), "to", ref _ic[511], ((V)(300D)), NewObj(2).Put("dk", ((V)(0D))).Put("dkx", ((V)(0D))).V);
return InvokeC(t_1456, "back", ref _ic[512], ((V)(300D)));
return default;
}, 1, "duck", false)).Put("wave", Fn((V _self1457, int _argc1458, V t_1464, V _a1461, V _a1462, V _a1463, V[] _rest1459) => {
if (_self1457.IsNullish) _self1457 = GlobalV;
InvokeC(BEAT_13, "wave", ref _ic[513], t_1464, ((V)(1D)));
return t_1464;
return default;
}, 1, "wave", false)).V;
PF0_74 = Call(S0_39, V.Undef, NewObj(5).Put("armR", ((V)(40D))).Put("armL", ((V)(22D))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.5))).Put("open", ((V)(0.1))).V, Call(hand_14, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-12D)))));
PFB_75 = NewObj(6).Put("sing", Fn((V _self1465, int _argc1466, V t_1472, V _a1469, V _a1470, V _a1471, V[] _rest1467) => {
if (_self1465.IsNullish) _self1465 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(t_1472, "to", ref _ic[514], ((V)(220D)), NewObj(3).Put("close", ((V)(0.4))).Put("open", ((V)(0.4))).Put("mw", ((V)(0.7))).V), "fx", ref _ic[515], ((V)("note")), ((V)("mouth")), ((V)(1D))), "osc", ((V)(2000D)), ((V)(4D)), NewObj(4).Put("htilt", ((V)(6D))).Put("lean", ((V)(0.6))).Put("x", ((V)(0.6))).Put("open", ((V)(0.5))).V, NewObj(4).Put("htilt", ((V)((-6D)))).Put("lean", ((V)((-0.6)))).Put("x", ((V)((-0.6)))).Put("open", ((V)(0.15))).V, ((V)("s"))), "fx", ref _ic[516], ((V)("note")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1472, "back", ref _ic[517], ((V)(360D)));
return default;
}, 1, "sing", false)).Put("belt", Fn((V _self1473, int _argc1474, V t_1480, V _a1477, V _a1478, V _a1479, V[] _rest1475) => {
if (_self1473.IsNullish) _self1473 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_1480, "to", ref _ic[518], ((V)(360D)), NewObj(9).Put("pitch", ((V)(0.24))).Put("ly", ((V)((-0.6)))).Put("armL", ((V)(128D))).Put("hLy", ((V)((-2D)))).Put("open", ((V)(0.75))).Put("mw", ((V)(0.6))).Put("close", ((V)(0.8))).Put("sq", ((V)((-0.05)))).Put("lean", ((V)((-0.4)))).V, ((V)("io"))), "fx", ref _ic[519], ((V)("note")), ((V)("mouth")), ((V)(2D))), "osc", ((V)(1200D)), ((V)(8D)), NewObj(1).Put("sq", ((V)((-0.03)))).V, NewObj(1).Put("sq", ((V)((-0.06)))).V, ((V)("l"))), "fx", ref _ic[520], ((V)("note")), ((V)("mouth")), ((V)(2D))), "to", ref _ic[521], ((V)(240D)), NewObj(1).Put("open", ((V)(0.2))).V);
return InvokeC(t_1480, "back", ref _ic[522], ((V)(420D)));
return default;
}, 1, "belt", false)).Put("point", Fn((V _self1481, int _argc1482, V t_1488, V _a1485, V _a1486, V _a1487, V[] _rest1483) => {
if (_self1481.IsNullish) _self1481 = GlobalV;
InvokeC(InvokeC(InvokeC(t_1488, "to", ref _ic[523], ((V)(300D)), NewObj(8).Put("armL", ((V)(150D))).Put("hLx", ((V)((-5D)))).Put("hLy", ((V)((-2D)))).Put("lx", ((V)((-0.7)))).Put("winkL", ((V)(1D))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.8))).Put("htilt", ((V)((-5D)))).V, ((V)("o"))), "wait", ref _ic[524], ((V)(600D))), "to", ref _ic[525], ((V)(160D)), NewObj(1).Put("winkL", ((V)(0D))).V);
return InvokeC(t_1488, "back", ref _ic[526], ((V)(360D)));
return default;
}, 1, "point", false)).Put("spin", Fn((V _self1489, int _argc1490, V t_1496, V _a1493, V _a1494, V _a1495, V[] _rest1491) => {
if (_self1489.IsNullish) _self1489 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1496, "to", ref _ic[527], ((V)(160D)), NewObj(1).Put("sq", ((V)(0.06))).V), "to", ref _ic[528], ((V)(560D)), NewObj(5).Put("spin", ((V)(360D))).Put("armL", ((V)(110D))).Put("sq", ((V)((-0.04)))).Put("hap", ((V)(1D))).Put("open", ((V)(0.4))).V, ((V)("io"))), "to", ref _ic[529], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V), "to", ref _ic[530], ((V)(160D)), NewObj(1).Put("sq", ((V)(0.05))).V, ((V)("o")));
return InvokeC(t_1496, "back", ref _ic[531], ((V)(300D)));
return default;
}, 1, "spin", false)).Put("step", Fn((V _self1497, int _argc1498, V t_1504, V _a1501, V _a1502, V _a1503, V[] _rest1499) => {
V B_1505 = default;
if (_self1497.IsNullish) _self1497 = GlobalV;
B_1505 = GetC(t_1504, "B", ref _ic[532]);
{
double i_1506 = 0;
i_1506 = 0D;
while (true) {
if (!((i_1506 < 4D))) break;
double s_1508 = 0;
s_1508 = (NumTruthy((i_1506 % 2D)) ? (-1D) : 1D);
InvokeC(t_1504, "to", ref _ic[534], ((V)(260D)), NewObj(5).Put("x", ((V)((s_1508 * 1.8)))).Put("footL", ((V)(((s_1508 > 0D) ? 2D : 0D)))).Put("footR", ((V)(((s_1508 > 0D) ? 0D : 2D)))).Put("tilt", ((V)((s_1508 * 3D)))).Put("armL", Add(GetC(B_1505, "armL", ref _ic[533]), ((V)(20D)))).V, ((V)("io")));
i_1506++;
}
}
InvokeC(t_1504, "fx", ref _ic[535], ((V)("note")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1504, "back", ref _ic[536], ((V)(300D)));
return default;
}, 1, "step", false)).Put("bow", Fn((V _self1509, int _argc1510, V t_1516, V _a1513, V _a1514, V _a1515, V[] _rest1511) => {
V B_1517 = default;
if (_self1509.IsNullish) _self1509 = GlobalV;
B_1517 = GetC(t_1516, "B", ref _ic[537]);
InvokeC(InvokeC(InvokeC(t_1516, "to", ref _ic[539], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(9D)), ((V)(6D))), NewObj(6).Put("armL", ((V)(14D))).Put("pitch", ((V)((-0.42)))).Put("ly", ((V)(0.8))).Put("sq", ((V)(0.1))).Put("close", ((V)(0.6))).Put("smile", ((V)(1D))).V), ((V)("io"))), "wait", ref _ic[540], ((V)(700D))), "to", ref _ic[541], ((V)(320D)), NewObj(4).Put("pitch", GetC(B_1517, "pitch", ref _ic[538])).Put("ly", ((V)(0D))).Put("sq", ((V)(0D))).Put("close", ((V)(0D))).V, ((V)("io")));
InvokeC(BEAT_13, "wave", ref _ic[542], t_1516, ((V)((-1D))));
InvokeC(t_1516, "fx", ref _ic[543], ((V)("heart")), ((V)("head")), ((V)(3D)));
return t_1516;
return default;
}, 1, "bow", false)).V;
MIC_76 = Fn((V _arrowThis1525, int _argc1518, V c_1524, V _a1521, V _a1522, V _a1523, V[] _rest1519) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-1\" y=\"-1.1\" width=\"9\" height=\"2.2\" rx=\"1.1\" fill=\"").V(c_1524).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1524, ((V)(0.6)))).S("\" stroke-width=\"0.4\"/><circle cx=\"10\" cy=\"0\" r=\"2.6\" fill=\"#c9cfdb\" stroke=\"#6a7080\" stroke-width=\"0.45\"/><path d=\"M8.6-1.6L11.4 1.6M8.6 1.6L11.4-1.6M10-2.4V2.4\" stroke=\"#8a90a0\" stroke-width=\"0.3\"/><path d=\"M8.8-1.4Q9.6-2.2 10.8-1.8\" stroke=\"#fff\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.8\"/>").End()));
}, 1, "", true);
micProp_77 = Fn((V _arrowThis1533, int _argc1526, V col_1532, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
return Fn((V _arrowThis1541, int _argc1534, V I_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
V W_1542 = default;
V f0_1543 = default;
V p_1544 = default;
Tup M_1545 = default;
double d_1546 = 0;
W_1542 = GetC(I_1540, "W", ref _ic[544]);
if ((!(Truthy(W_1542)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_1542, "pawR", ref _ic[545])))))) {
return ((V)(""));
}
f0_1543 = Call(facing_27, V.Undef, I_1540);
if (LtN(f0_1543, 0.02)) {
return ((V)(""));
}
p_1544 = GetC(W_1542, "pawR", ref _ic[546]);
M_1545 = (Truthy(Call(okp_35, V.Undef, GetC(W_1542, "mouth", ref _ic[547]))) ? Tup.Of(GetC(W_1542, "mouth", ref _ic[548])) : new Tup(((V)((ToNum(GetIdx(p_1544, 0D)) - 8D))), ((V)((ToNum(GetIdx(p_1544, 1D)) - 3D)))));
d_1546 = Hypot((ToNum(M_1545.Get(0)) - ToNum(GetIdx(p_1544, 0D))), (ToNum(M_1545.Get(1)) - ToNum(GetIdx(p_1544, 1D))));
return Call(G_26, V.Undef, GetIdx(p_1544, 0D), GetIdx(p_1544, 1D), ((V)(((FdLibm.Atan2((ToNum(M_1545.Get(1)) - ToNum(GetIdx(p_1544, 1D))), (ToNum(M_1545.Get(0)) - ToNum(GetIdx(p_1544, 0D)))) * 180D) / System.Math.PI))), ((V)((ToNum(Call(cl_29, V.Undef, ((V)(((d_1546 - 2D) / 12.6))), ((V)(0.8)), ((V)(1.25)))) * 1.3))), Call(MIC_76, V.Undef, col_1532), f0_1543);
return default;
}, 1, "", true);
}, 1, "", true);
DJ0_78 = Call(S0_39, V.Undef, NewObj(6).Put("armL", ((V)(74D))).Put("armR", ((V)(26D))).Put("smile", ((V)(0.9))).Put("hap", ((V)(0.5))).Put("pitch", ((V)((-0.05)))).Put("ly", ((V)(0.3))).V, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-15D)))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(2D))));
DJB_79 = NewObj(6).Put("nod", Fn((V _self1547, int _argc1548, V t_1554, V _a1551, V _a1552, V _a1553, V[] _rest1549) => {
V B_1555 = default;
if (_self1547.IsNullish) _self1547 = GlobalV;
B_1555 = GetC(t_1554, "B", ref _ic[549]);
InvokeC(Invoke(t_1554, "osc", ((V)(2000D)), ((V)(8D)), NewObj(3).Put("pitch", ((V)((ToNum(GetC(B_1555, "pitch", ref _ic[550])) - 0.14)))).Put("sq", Add(GetC(B_1555, "sq", ref _ic[551]), ((V)(0.04)))).Put("lift", ((V)((-0.4)))).V, NewObj(3).Put("pitch", Add(GetC(B_1555, "pitch", ref _ic[552]), ((V)(0.03)))).Put("sq", ((V)((ToNum(GetC(B_1555, "sq", ref _ic[553])) - 0.01)))).Put("lift", ((V)(0D))).V, ((V)("io"))), "fx", ref _ic[554], ((V)("note")), ((V)("head")), ((V)(1D)));
return InvokeC(t_1554, "back", ref _ic[555], ((V)(240D)));
return default;
}, 1, "nod", false)).Put("scratch", Fn((V _self1556, int _argc1557, V t_1563, V _a1560, V _a1561, V _a1562, V[] _rest1558) => {
V B_1564 = default;
if (_self1556.IsNullish) _self1556 = GlobalV;
B_1564 = GetC(t_1563, "B", ref _ic[556]);
InvokeC(t_1563, "to", ref _ic[558], ((V)(200D)), NewObj(4).Put("sqz", ((V)(0.5))).Put("lean", ((V)(0.4))).Put("pitch", ((V)((ToNum(GetC(B_1564, "pitch", ref _ic[557])) - 0.1)))).Put("ly", ((V)(0.7))).V);
{
double i_1565 = 0;
i_1565 = 0D;
while (true) {
if (!((i_1565 < 6D))) break;
InvokeC(InvokeC(t_1563, "to", ref _ic[561], ((V)(110D)), NewObj(1).Put("hRx", ((V)((ToNum(GetC(B_1564, "hRx", ref _ic[560])) - 3.2)))).V, ((V)("l"))), "to", ref _ic[562], ((V)(110D)), NewObj(1).Put("hRx", Add(GetC(B_1564, "hRx", ref _ic[559]), ((V)(1.6)))).V, ((V)("l")));
i_1565++;
}
}
InvokeC(t_1563, "fx", ref _ic[563], ((V)("note")), ((V)("pawR")), ((V)(1D)));
return InvokeC(t_1563, "back", ref _ic[564], ((V)(260D)));
return default;
}, 1, "scratch", false)).Put("pump", Fn((V _self1567, int _argc1568, V t_1574, V _a1571, V _a1572, V _a1573, V[] _rest1569) => {
V B_1575 = default;
if (_self1567.IsNullish) _self1567 = GlobalV;
B_1575 = GetC(t_1574, "B", ref _ic[565]);
InvokeC(t_1574, "to", ref _ic[566], ((V)(200D)), NewObj(4).Put("armR", ((V)(150D))).Put("hRy", ((V)((-4D)))).Put("open", ((V)(0.4))).Put("hap", ((V)(1D))).V, ((V)("o")));
{
double i_1576 = 0;
i_1576 = 0D;
while (true) {
if (!((i_1576 < 4D))) break;
InvokeC(InvokeC(t_1574, "to", ref _ic[569], ((V)(250D)), NewObj(3).Put("armR", ((V)(112D))).Put("sq", Add(GetC(B_1575, "sq", ref _ic[568]), ((V)(0.05)))).Put("lift", ((V)((-0.5)))).V, ((V)("i"))), "to", ref _ic[570], ((V)(250D)), NewObj(3).Put("armR", ((V)(160D))).Put("sq", ((V)((ToNum(GetC(B_1575, "sq", ref _ic[567])) - 0.03)))).Put("lift", ((V)(1D))).V, ((V)("o")));
i_1576++;
}
}
return InvokeC(t_1574, "back", ref _ic[571], ((V)(320D)));
return default;
}, 1, "pump", false)).Put("point", Fn((V _self1578, int _argc1579, V t_1585, V X_1586, V _a1583, V _a1584, V[] _rest1580) => {
if (_self1578.IsNullish) _self1578 = GlobalV;
InvokeC(InvokeC(InvokeC(t_1585, "to", ref _ic[573], ((V)(300D)), Call(o_21, V.Undef, NewObj(7).Put("armR", ((V)(140D))).Put("hRx", ((V)(5D))).Put("hRy", ((V)((-2D)))).Put("lx", ((V)(0.6))).Put("winkR", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, GetC(X_1586, "cheer", ref _ic[572])), ((V)("o"))), "wait", ref _ic[574], ((V)(600D))), "to", ref _ic[575], ((V)(160D)), NewObj(1).Put("winkR", ((V)(0D))).V);
return InvokeC(t_1585, "back", ref _ic[576], ((V)(340D)));
return default;
}, 2, "point", false)).Put("drop", Fn((V _self1587, int _argc1588, V t_1594, V X_1595, V _a1592, V _a1593, V[] _rest1589) => {
V B_1596 = default;
if (_self1587.IsNullish) _self1587 = GlobalV;
B_1596 = GetC(t_1594, "B", ref _ic[577]);
InvokeC(InvokeC(t_1594, "to", ref _ic[580], ((V)(500D)), NewObj(4).Put("sq", Add(GetC(B_1596, "sq", ref _ic[579]), ((V)(0.1)))).Put("armR", ((V)(10D))).Put("lift", ((V)((-1D)))).Put("wide", ((V)(0.5))).V, ((V)("i"))), "to", ref _ic[581], ((V)(200D)), Call(o_21, V.Undef, NewObj(10).Put("armR", ((V)(165D))).Put("armL", ((V)(165D))).Put("hLy", ((V)((-4D)))).Put("hRy", ((V)((-4D)))).Put("hLx", ((V)(0D))).Put("lift", ((V)(7D))).Put("sq", ((V)((-0.08)))).Put("open", ((V)(0.7))).Put("wide", ((V)(0.6))).Put("hap", ((V)(1D))).V, (GetC(X_1595, "tk", ref _ic[578]) is var _t1597 && Truthy(_t1597) ? _t1597 : NewObj(0).V)), ((V)("o")));
if (Truthy(GetC(X_1595, "cheerFx", ref _ic[582]))) {
InvokeSpread(t_1594, "fx", new ArrBuilder().Spread(GetC(X_1595, "cheerFx", ref _ic[583])).V);
} else {
InvokeC(t_1594, "fx", ref _ic[584], ((V)("spark")), ((V)("body")), ((V)(5D)));
}
Invoke(InvokeC(t_1594, "to", ref _ic[589], ((V)(220D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).V, ((V)("i"))), "osc", ((V)(900D)), ((V)(4D)), NewObj(2).Put("sq", Add(GetC(B_1596, "sq", ref _ic[585]), ((V)(0.05)))).Put("pitch", ((V)((ToNum(GetC(B_1596, "pitch", ref _ic[586])) - 0.12)))).V, NewObj(2).Put("sq", GetC(B_1596, "sq", ref _ic[587])).Put("pitch", Add(GetC(B_1596, "pitch", ref _ic[588]), ((V)(0.03)))).V, ((V)("io")));
return InvokeC(t_1594, "back", ref _ic[590], ((V)(400D)));
return default;
}, 2, "drop", false)).Put("spin", Fn((V _self1598, int _argc1599, V t_1605, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
if (_self1598.IsNullish) _self1598 = GlobalV;
InvokeC(InvokeC(t_1605, "to", ref _ic[591], ((V)(560D)), NewObj(3).Put("spin", ((V)(360D))).Put("sq", ((V)((-0.03)))).Put("hap", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[592], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V);
return InvokeC(t_1605, "back", ref _ic[593], ((V)(240D)));
return default;
}, 1, "spin", false)).V;
phoneProp_80 = Fn((V _arrowThis1613, int _argc1606, V col_1612, V _a1609, V _a1610, V _a1611, V[] _rest1607) => {
return Fn((V _arrowThis1621, int _argc1614, V I_1620, V _a1617, V _a1618, V _a1619, V[] _rest1615) => {
V W_1622 = default;
V f0_1623 = default;
V a_1624 = default;
V b_1625 = default;
double mx_1626 = 0;
double my_1627 = 0;
double d_1628 = 0;
double hw_1629 = 0;
double top_1630 = 0;
double an_1631 = 0;
V arc_1632 = default;
V cup_1633 = default;
W_1622 = (GetC(I_1620, "W", ref _ic[594]) is var _t1634 && Truthy(_t1634) ? _t1634 : NewObj(0).V);
f0_1623 = Call(facing_27, V.Undef, I_1620);
if (LtN(f0_1623, 0.05)) {
return ((V)(""));
}
a_1624 = GetC(W_1622, "eyeL", ref _ic[595]);
b_1625 = GetC(W_1622, "eyeR", ref _ic[596]);
if ((!(Truthy(Call(okp_35, V.Undef, a_1624))) && !(Truthy(Call(okp_35, V.Undef, b_1625))))) {
return ((V)(""));
}
if (!(Truthy(Call(okp_35, V.Undef, a_1624)))) {
a_1624 = b_1625;
}
if (!(Truthy(Call(okp_35, V.Undef, b_1625)))) {
b_1625 = a_1624;
}
mx_1626 = (ToNum(Add(GetIdx(a_1624, 0D), GetIdx(b_1625, 0D))) / 2D);
my_1627 = (ToNum(Add(GetIdx(a_1624, 1D), GetIdx(b_1625, 1D))) / 2D);
d_1628 = Max(Hypot((ToNum(GetIdx(b_1625, 0D)) - ToNum(GetIdx(a_1624, 0D))), (ToNum(GetIdx(b_1625, 1D)) - ToNum(GetIdx(a_1624, 1D)))), 6D);
hw_1629 = ((d_1628 * 1.15) + 5D);
top_1630 = (Truthy(Call(okp_35, V.Undef, GetC(W_1622, "head", ref _ic[598]))) ? Min(((ToNum(GetIdx(GetC(W_1622, "head", ref _ic[597]), 1D)) - my_1627) + 1D), (-6D)) : (((-d_1628) * 1.4) - 5D));
an_1631 = ((FdLibm.Atan2((ToNum(GetIdx(b_1625, 1D)) - ToNum(GetIdx(a_1624, 1D))), (ToNum(GetIdx(b_1625, 0D)) - ToNum(GetIdx(a_1624, 0D)))) * 180D) / System.Math.PI);
arc_1632 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_30, V.Undef, ((V)((-hw_1629))))).S(" 0C").V(Call(r2_30, V.Undef, ((V)((-hw_1629))))).S(" ").V(Call(r2_30, V.Undef, ((V)((top_1630 * 1.3))))).S(" ").V(Call(r2_30, V.Undef, ((V)(hw_1629)))).S(" ").V(Call(r2_30, V.Undef, ((V)((top_1630 * 1.3))))).S(" ").V(Call(r2_30, V.Undef, ((V)(hw_1629)))).S(" 0").End()));
cup_1633 = Fn((V _arrowThis1642, int _argc1635, V x_1641, V _a1638, V _a1639, V _a1640, V[] _rest1636) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(x_1641) - 2.2))))).S("\" y=\"-2\" width=\"4.4\" height=\"7\" rx=\"2\" fill=\"#2a2440\" stroke=\"#111\" stroke-width=\"0.35\"/><rect x=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(x_1641) - 1.3))))).S("\" y=\"-0.8\" width=\"2.6\" height=\"4.6\" rx=\"1.2\" fill=\"").V(col_1612).S("\"/>").End()));
}, 1, "", true);
return Call(G_26, V.Undef, ((V)(mx_1626)), ((V)((my_1627 + 1D))), ((V)(an_1631)), ((V)(1D)), ((V)(JsStrBuf.Begin().S("<path d=\"").V(arc_1632).S("\" fill=\"none\" stroke=\"#2a2440\" stroke-width=\"2\"/><path d=\"").V(arc_1632).S("\" fill=\"none\" stroke=\"").V(col_1612).S("\" stroke-width=\"0.9\"/>").V(Call(cup_1633, V.Undef, ((V)((-hw_1629))))).V(Call(cup_1633, V.Undef, ((V)(hw_1629)))).End())), ((V)(Min(1D, (ToNum(f0_1623) * 1.3)))));
return default;
}, 1, "", true);
}, 1, "", true);
PB0_81 = Call(S0_39, V.Undef, NewObj(5).Put("pitch", ((V)((-0.12)))).Put("ly", ((V)(0.6))).Put("armL", ((V)(44D))).Put("armR", ((V)(44D))).Put("wide", ((V)(0.2))).V, Call(both_15, V.Undef, ((V)(4D)), ((V)((-4D)))));
PBB_82 = NewObj(4).Put("flip", Fn((V _self1643, int _argc1644, V t_1650, V _a1647, V _a1648, V _a1649, V[] _rest1645) => {
V B_1651 = default;
if (_self1643.IsNullish) _self1643 = GlobalV;
B_1651 = GetC(t_1650, "B", ref _ic[599]);
{
double i_1652 = 0;
i_1652 = 0D;
while (true) {
if (!((i_1652 < 8D))) break;
V s_1654 = default;
s_1654 = ((V)((NumTruthy((i_1652 % 2D)) ? "armL" : "armR")));
InvokeC(InvokeC(t_1650, "to", ref _ic[602], ((V)(90D)), NewObj(2).PutK(s_1654, Add(GetK(B_1651, s_1654), ((V)(14D)))).Put("sq", Add(GetC(B_1651, "sq", ref _ic[601]), ((V)(0.015)))).V, ((V)("o"))), "to", ref _ic[603], ((V)(120D)), NewObj(2).PutK(s_1654, GetK(B_1651, s_1654)).Put("sq", GetC(B_1651, "sq", ref _ic[600])).V, ((V)("i")));
i_1652++;
}
}
return InvokeC(t_1650, "back", ref _ic[604], ((V)(260D)));
return default;
}, 1, "flip", false)).Put("track", Fn((V _self1655, int _argc1656, V t_1662, V _a1659, V _a1660, V _a1661, V[] _rest1657) => {
if (_self1655.IsNullish) _self1655 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1662, "to", ref _ic[605], ((V)(300D)), NewObj(3).Put("lx", ((V)((-0.8)))).Put("turn", ((V)((-0.12)))).Put("wide", ((V)(0.5))).V, ((V)("io"))), "to", ref _ic[606], ((V)(300D)), NewObj(2).Put("lx", ((V)(0.8))).Put("turn", ((V)(0.12))).V, ((V)("io"))), "to", ref _ic[607], ((V)(260D)), NewObj(2).Put("lx", ((V)((-0.4)))).Put("ly", ((V)(0.9))).V, ((V)("io"))), "to", ref _ic[608], ((V)(300D)), NewObj(2).Put("lx", ((V)(0.6))).Put("ly", ((V)(0.3))).V, ((V)("io")));
return InvokeC(t_1662, "back", ref _ic[609], ((V)(300D)));
return default;
}, 1, "track", false)).Put("nudge", Fn((V _self1663, int _argc1664, V t_1670, V _a1667, V _a1668, V _a1669, V[] _rest1665) => {
V Q_1671 = default;
if (_self1663.IsNullish) _self1663 = GlobalV;
Q_1671 = GetC(GetC(t_1670, "B", ref _ic[610]), "sq", ref _ic[611]);
InvokeC(InvokeC(InvokeC(InvokeC(t_1670, "to", ref _ic[612], ((V)(140D)), NewObj(4).Put("tilt", ((V)(7D))).Put("x", ((V)(1.4))).Put("sq", Add(Q_1671, ((V)(0.05)))).Put("sqz", ((V)(0.6))).V, ((V)("o"))), "to", ref _ic[613], ((V)(200D)), NewObj(2).Put("tilt", ((V)((-3D)))).Put("x", ((V)((-0.4)))).V, ((V)("io"))), "to", ref _ic[614], ((V)(140D)), NewObj(2).Put("tilt", ((V)(6D))).Put("x", ((V)(1.2))).V, ((V)("o"))), "to", ref _ic[615], ((V)(240D)), NewObj(3).Put("tilt", ((V)(0D))).Put("x", ((V)(0D))).Put("sqz", ((V)(0D))).V, ((V)("io")));
return InvokeC(t_1670, "back", ref _ic[616], ((V)(260D)));
return default;
}, 1, "nudge", false)).Put("multi", Fn((V _self1672, int _argc1673, V t_1679, V _a1676, V _a1677, V _a1678, V[] _rest1674) => {
V B_1680 = default;
if (_self1672.IsNullish) _self1672 = GlobalV;
B_1680 = GetC(t_1679, "B", ref _ic[617]);
InvokeC(t_1679, "to", ref _ic[619], ((V)(200D)), NewObj(4).Put("wide", ((V)(1D))).Put("open", ((V)(0.5))).Put("mw", ((V)(0.6))).Put("pitch", Add(GetC(B_1680, "pitch", ref _ic[618]), ((V)(0.06)))).V, ((V)("o")));
{
double i_1681 = 0;
i_1681 = 0D;
while (true) {
if (!((i_1681 < 10D))) break;
InvokeC(t_1679, "to", ref _ic[622], ((V)(70D)), NewObj(3).Put("armL", Add(GetC(B_1680, "armL", ref _ic[620]), ((V)((NumTruthy((i_1681 % 2D)) ? 14D : 0D))))).Put("armR", Add(GetC(B_1680, "armR", ref _ic[621]), ((V)((NumTruthy((i_1681 % 2D)) ? 0D : 14D))))).Put("lx", ((V)((NumTruthy((i_1681 % 2D)) ? 0.7 : (-0.7))))).V, ((V)("l")));
i_1681++;
}
}
InvokeC(InvokeC(t_1679, "fx", ref _ic[623], ((V)("spark")), ((V)("head")), ((V)(3D))), "fx", ref _ic[624], ((V)("sweat")), ((V)("head")), ((V)(1D)));
return InvokeC(t_1679, "back", ref _ic[625], ((V)(300D)));
return default;
}, 1, "multi", false)).V;
DC0_83 = Call(S0_39, V.Undef, NewObj(4).Put("armL", ((V)(36D))).Put("armR", ((V)(36D))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.6))).V);
DCB_84 = NewObj(6).Put("steps", Fn((V _self1683, int _argc1684, V t_1690, V _a1687, V _a1688, V _a1689, V[] _rest1685) => {
if (_self1683.IsNullish) _self1683 = GlobalV;
{
double i_1691 = 0;
i_1691 = 0D;
while (true) {
if (!((i_1691 < 8D))) break;
double s_1693 = 0;
s_1693 = (NumTruthy((i_1691 % 2D)) ? (-1D) : 1D);
InvokeC(InvokeC(t_1690, "to", ref _ic[626], ((V)(115D)), NewObj(7).Put("footL", ((V)(((s_1693 > 0D) ? 2.6 : 0D)))).Put("footR", ((V)(((s_1693 > 0D) ? 0D : 2.6)))).Put("x", ((V)((s_1693 * 1.2)))).Put("armL", ((V)(((s_1693 > 0D) ? 60D : 20D)))).Put("armR", ((V)(((s_1693 > 0D) ? 20D : 60D)))).Put("sq", ((V)(0.03))).Put("tilt", ((V)((s_1693 * 2D)))).V, ((V)("o"))), "to", ref _ic[627], ((V)(115D)), NewObj(3).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("i")));
i_1691++;
}
}
return InvokeC(t_1690, "back", ref _ic[628], ((V)(240D)));
return default;
}, 1, "steps", false)).Put("arrows", Fn((V _self1694, int _argc1695, V t_1701, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
if (_self1694.IsNullish) _self1694 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1701, "to", ref _ic[629], ((V)(160D)), NewObj(4).Put("x", ((V)((-2.6)))).Put("footL", ((V)(2.4))).Put("tilt", ((V)((-5D)))).Put("armL", ((V)(90D))).V, ((V)("o"))), "to", ref _ic[630], ((V)(160D)), NewObj(2).Put("footL", ((V)(0D))).Put("armL", ((V)(36D))).V, ((V)("i"))), "to", ref _ic[631], ((V)(160D)), NewObj(4).Put("x", ((V)(2.6))).Put("footR", ((V)(2.4))).Put("tilt", ((V)(5D))).Put("armR", ((V)(90D))).V, ((V)("o"))), "to", ref _ic[632], ((V)(160D)), NewObj(2).Put("footR", ((V)(0D))).Put("armR", ((V)(36D))).V, ((V)("i"))), "to", ref _ic[633], ((V)(160D)), NewObj(6).Put("x", ((V)(0D))).Put("tilt", ((V)(0D))).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.06)))).Put("armL", ((V)(120D))).Put("armR", ((V)(120D))).V, ((V)("o"))), "to", ref _ic[634], ((V)(160D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).V, ((V)("i"))), "to", ref _ic[635], ((V)(160D)), NewObj(4).Put("sq", ((V)(0.14))).Put("lift", ((V)((-1D)))).Put("armL", ((V)(10D))).Put("armR", ((V)(10D))).V, ((V)("o"))), "to", ref _ic[636], ((V)(160D)), NewObj(2).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).V, ((V)("io")));
return InvokeC(t_1701, "back", ref _ic[637], ((V)(240D)));
return default;
}, 1, "arrows", false)).Put("jump", Fn((V _self1702, int _argc1703, V t_1709, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
if (_self1702.IsNullish) _self1702 = GlobalV;
{
double i_1710 = 0;
i_1710 = 0D;
while (true) {
if (!((i_1710 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_1709, "to", ref _ic[638], ((V)(110D)), NewObj(1).Put("sq", ((V)(0.12))).V, ((V)("i"))), "to", ref _ic[639], ((V)(220D)), NewObj(7).Put("sq", ((V)((-0.08)))).Put("lift", ((V)(8D))).Put("footL", ((V)(1.6))).Put("footR", ((V)(1.6))).Put("armL", ((V)(130D))).Put("armR", ((V)(130D))).Put("open", ((V)(0.4))).V, ((V)("o"))), "to", ref _ic[640], ((V)(220D)), NewObj(6).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).V, ((V)("i")));
i_1710++;
}
}
return InvokeC(t_1709, "back", ref _ic[641], ((V)(240D)));
return default;
}, 1, "jump", false)).Put("combo", Fn((V _self1712, int _argc1713, V t_1719, V X_1720, V _a1717, V _a1718, V[] _rest1714) => {
if (_self1712.IsNullish) _self1712 = GlobalV;
{
double i_1721 = 0;
i_1721 = 0D;
while (true) {
if (!((i_1721 < 12D))) break;
double s_1723 = 0;
s_1723 = (NumTruthy((i_1721 % 2D)) ? (-1D) : 1D);
InvokeC(t_1719, "to", ref _ic[642], ((V)(80D)), NewObj(6).Put("footL", ((V)(((s_1723 > 0D) ? 2.4 : 0D)))).Put("footR", ((V)(((s_1723 > 0D) ? 0D : 2.4)))).Put("x", ((V)((s_1723 * 1.6)))).Put("armL", ((V)(((s_1723 > 0D) ? 90D : 30D)))).Put("armR", ((V)(((s_1723 > 0D) ? 30D : 90D)))).Put("sqz", ((V)(0.5))).V, ((V)("l")));
i_1721++;
}
}
InvokeC(t_1719, "fx", ref _ic[643], ((V)("sweat")), ((V)("head")), ((V)(1D)));
Call(cheer_47, V.Undef, t_1719, X_1720, NewObj(4).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("x", ((V)(0D))).Put("sqz", ((V)(0D))).V);
return t_1719;
return default;
}, 2, "combo", false)).Put("spin", Fn((V _self1724, int _argc1725, V t_1731, V _a1728, V _a1729, V _a1730, V[] _rest1726) => {
if (_self1724.IsNullish) _self1724 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1731, "to", ref _ic[644], ((V)(120D)), NewObj(1).Put("sq", ((V)(0.08))).V), "to", ref _ic[645], ((V)(600D)), NewObj(5).Put("spin", ((V)(360D))).Put("armL", ((V)(100D))).Put("armR", ((V)(100D))).Put("sq", ((V)((-0.04)))).Put("lift", ((V)(2D))).V, ((V)("io"))), "to", ref _ic[646], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V), "to", ref _ic[647], ((V)(160D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.04))).V, ((V)("i")));
return InvokeC(t_1731, "back", ref _ic[648], ((V)(260D)));
return default;
}, 1, "spin", false)).Put("freeze", Fn((V _self1732, int _argc1733, V t_1739, V X_1740, V _a1737, V _a1738, V[] _rest1734) => {
if (_self1732.IsNullish) _self1732 = GlobalV;
InvokeC(t_1739, "to", ref _ic[650], ((V)(200D)), Call(o_21, V.Undef, NewObj(10).Put("armL", ((V)(165D))).Put("armR", ((V)(18D))).Put("hLy", ((V)((-4D)))).Put("tilt", ((V)(7D))).Put("x", ((V)(1D))).Put("footR", ((V)(2D))).Put("winkR", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).Put("hap", ((V)(1D))).V, (GetC(X_1740, "tk", ref _ic[649]) is var _t1741 && Truthy(_t1741) ? _t1741 : NewObj(0).V)), ((V)("o")));
if (Truthy(GetC(X_1740, "cheerFx", ref _ic[651]))) {
InvokeSpread(t_1739, "fx", new ArrBuilder().Spread(GetC(X_1740, "cheerFx", ref _ic[652])).V);
} else {
InvokeC(t_1739, "fx", ref _ic[653], ((V)("spark")), ((V)("body")), ((V)(3D)));
}
InvokeC(InvokeC(t_1739, "wait", ref _ic[654], ((V)(900D))), "to", ref _ic[655], ((V)(160D)), NewObj(1).Put("winkR", ((V)(0D))).V);
return InvokeC(t_1739, "back", ref _ic[656], ((V)(360D)));
return default;
}, 2, "freeze", false)).V;
HK0_85 = Call(S0_39, V.Undef, NewObj(5).Put("pitch", ((V)((-0.16)))).Put("ly", ((V)(0.7))).Put("armR", ((V)(34D))).Put("armL", ((V)(24D))).Put("wide", ((V)(0.2))).V, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D)))), Call(hand_14, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)(2D))));
HKB_86 = NewObj(3).Put("ready", Fn((V _self1742, int _argc1743, V t_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
V B_1750 = default;
if (_self1742.IsNullish) _self1742 = GlobalV;
B_1750 = GetC(t_1749, "B", ref _ic[657]);
Invoke(InvokeC(t_1749, "to", ref _ic[659], ((V)(260D)), NewObj(3).Put("sq", Add(GetC(B_1750, "sq", ref _ic[658]), ((V)(0.06)))).Put("lift", ((V)((-0.6)))).Put("sqz", ((V)(0.3))).V, ((V)("io"))), "osc", ((V)(1000D)), ((V)(2D)), NewObj(2).Put("lx", ((V)((-0.6)))).Put("x", ((V)((-0.6)))).V, NewObj(2).Put("lx", ((V)(0.6))).Put("x", ((V)(0.6))).V, ((V)("s")));
return InvokeC(t_1749, "back", ref _ic[660], ((V)(260D)));
return default;
}, 1, "ready", false)).Put("hit", Fn((V _self1751, int _argc1752, V t_1758, V X_1759, V rec_1760, V _a1757, V[] _rest1753) => {
V B_1761 = default;
if (_self1751.IsNullish) _self1751 = GlobalV;
B_1761 = GetC(t_1758, "B", ref _ic[661]);
InvokeC(InvokeC(t_1758, "to", ref _ic[667], ((V)(200D)), NewObj(3).Put("armR", Add(GetC(B_1761, "armR", ref _ic[665]), ((V)(16D)))).Put("hRx", Add(GetC(B_1761, "hRx", ref _ic[666]), ((V)(4D)))).Put("lean", ((V)((-0.5)))).V, ((V)("io"))), "to", ref _ic[668], ((V)(110D)), NewObj(6).Put("armR", ((V)((ToNum(GetC(B_1761, "armR", ref _ic[662])) - 10D)))).Put("hRx", ((V)((ToNum(GetC(B_1761, "hRx", ref _ic[663])) - 7D)))).Put("lean", ((V)(1D))).Put("sq", ((V)((ToNum(GetC(B_1761, "sq", ref _ic[664])) - 0.03)))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.6))).V, ((V)("o")));
Call(push_46, V.Undef, rec_1760, ((V)("h")), GetC(t_1758, "t", ref _ic[669]));
InvokeC(t_1758, "to", ref _ic[670], ((V)(300D)), NewObj(3).Put("lean", ((V)(0.3))).Put("lx", ((V)(0.8))).Put("ly", ((V)(0.4))).V, ((V)("io")));
return InvokeC(t_1758, "back", ref _ic[671], ((V)(300D)));
return default;
}, 3, "hit", false)).Put("block", Fn((V _self1762, int _argc1763, V t_1769, V X_1770, V rec_1771, V _a1768, V[] _rest1764) => {
V B_1772 = default;
if (_self1762.IsNullish) _self1762 = GlobalV;
B_1772 = GetC(t_1769, "B", ref _ic[672]);
InvokeC(t_1769, "to", ref _ic[674], ((V)(120D)), NewObj(5).Put("x", ((V)((-1.6)))).Put("lean", ((V)((-1D)))).Put("hRx", Add(GetC(B_1772, "hRx", ref _ic[673]), ((V)(3D)))).Put("wide", ((V)(0.9))).Put("open", ((V)(0.4))).V, ((V)("o")));
Call(push_46, V.Undef, rec_1771, ((V)("h")), GetC(t_1769, "t", ref _ic[675]));
InvokeC(t_1769, "wait", ref _ic[676], ((V)(250D)));
return InvokeC(t_1769, "back", ref _ic[677], ((V)(300D)));
return default;
}, 3, "block", false)).V;
PADDLE_87 = Fn((V _arrowThis1780, int _argc1773, V c_1779, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"1\" rx=\"4.2\" ry=\"2\" fill=\"").V(c_1779).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1779, ((V)(0.65)))).S("\" stroke-width=\"0.45\"/><ellipse cx=\"0\" cy=\"-0.4\" rx=\"1.5\" ry=\"1.1\" fill=\"").V(Call(shade_31, V.Undef, c_1779, ((V)(1.2)))).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1779, ((V)(0.65)))).S("\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true);
PPAD_88 = Fn((V _arrowThis1788, int _argc1781, V c_1787, V _a1784, V _a1785, V _a1786, V[] _rest1782) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M-0.6 0H0.6V4H-0.6Z\" fill=\"#c98a52\" stroke=\"#8a5a2c\" stroke-width=\"0.3\"/><circle cx=\"0\" cy=\"-2.6\" r=\"3.2\" fill=\"").V(c_1787).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1787, ((V)(0.65)))).S("\" stroke-width=\"0.45\"/>").End()));
}, 1, "", true);
BL0_90 = Call(S0_39, V.Undef, NewObj(6).Put("pitch", ((V)((-0.2)))).Put("ly", ((V)(0.7))).Put("armL", ((V)(30D))).Put("armR", ((V)(22D))).Put("lean", ((V)(0.3))).Put("tilt", ((V)(3D))).V, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)((-2D)))), Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(2D))));
BLB_91 = NewObj(5).Put("chalk", Fn((V _self1789, int _argc1790, V t_1796, V _a1793, V _a1794, V _a1795, V[] _rest1791) => {
if (_self1789.IsNullish) _self1789 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1796, "to", ref _ic[678], ((V)(340D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(4D)), ((V)((-8D)))), NewObj(4).Put("armL", ((V)(56D))).Put("ly", ((V)(0.2))).Put("lx", ((V)(0.4))).Put("pitch", ((V)((-0.04)))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), NewObj(2).Put("hLx", ((V)(6D))).Put("tilt", ((V)(2D))).V, NewObj(2).Put("hLx", ((V)(3D))).Put("tilt", ((V)(4D))).V, ((V)("s"))), "fx", ref _ic[679], ((V)("dust")), ((V)("pawL")), ((V)(2D))), "to", ref _ic[680], ((V)(200D)), NewObj(1).Put("puff", ((V)(0.6))).V), "to", ref _ic[681], ((V)(200D)), NewObj(3).Put("puff", ((V)(0D))).Put("open", ((V)(0.3))).Put("mw", ((V)(0.5))).V, ((V)("o"))), "fx", ref _ic[682], ((V)("gust")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1796, "back", ref _ic[683], ((V)(360D)));
return default;
}, 1, "chalk", false)).Put("aim", Fn((V _self1797, int _argc1798, V t_1804, V _a1801, V _a1802, V _a1803, V[] _rest1799) => {
V B_1805 = default;
if (_self1797.IsNullish) _self1797 = GlobalV;
B_1805 = GetC(t_1804, "B", ref _ic[684]);
Invoke(InvokeC(t_1804, "to", ref _ic[689], ((V)(420D)), NewObj(7).Put("sq", Add(GetC(B_1805, "sq", ref _ic[687]), ((V)(0.1)))).Put("pitch", ((V)((ToNum(GetC(B_1805, "pitch", ref _ic[688])) - 0.12)))).Put("lift", ((V)((-1D)))).Put("winkL", ((V)(1D))).Put("lx", ((V)(0.6))).Put("ly", ((V)(0.8))).Put("tongue", ((V)(0.3))).V, ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), NewObj(1).Put("hRx", Add(GetC(B_1805, "hRx", ref _ic[685]), ((V)(2.4)))).V, NewObj(1).Put("hRx", ((V)((ToNum(GetC(B_1805, "hRx", ref _ic[686])) - 1D)))).V, ((V)("io")));
return t_1804;
return default;
}, 1, "aim", false)).Put("shoot", Fn((V _self1806, int _argc1807, V t_1813, V X_1814, V rec_1815, V _a1812, V[] _rest1808) => {
V B_1816 = default;
if (_self1806.IsNullish) _self1806 = GlobalV;
B_1816 = GetC(t_1813, "B", ref _ic[690]);
InvokeC(InvokeC(t_1813, "to", ref _ic[696], ((V)(300D)), NewObj(2).Put("hRx", Add(GetC(B_1816, "hRx", ref _ic[694]), ((V)(4.4)))).Put("armR", Add(GetC(B_1816, "armR", ref _ic[695]), ((V)(6D)))).V, ((V)("io"))), "to", ref _ic[697], ((V)(90D)), NewObj(3).Put("hRx", ((V)((ToNum(GetC(B_1816, "hRx", ref _ic[691])) - 6D)))).Put("armR", ((V)((ToNum(GetC(B_1816, "armR", ref _ic[692])) - 4D)))).Put("sq", Add(GetC(B_1816, "sq", ref _ic[693]), ((V)(0.1)))).V, ((V)("o")));
Call(push_46, V.Undef, rec_1815, ((V)("sh")), GetC(t_1813, "t", ref _ic[698]));
InvokeC(InvokeC(t_1813, "to", ref _ic[700], ((V)(400D)), NewObj(6).Put("winkL", ((V)(0D))).Put("wide", ((V)(0.6))).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.5))).Put("tongue", ((V)(0D))).Put("pitch", ((V)((ToNum(GetC(B_1816, "pitch", ref _ic[699])) - 0.04)))).V, ((V)("io"))), "wait", ref _ic[701], ((V)(500D)));
return InvokeC(t_1813, "back", ref _ic[702], ((V)(420D)));
return default;
}, 3, "shoot", false)).Put("miss", Fn((V _self1817, int _argc1818, V t_1824, V _a1821, V _a1822, V _a1823, V[] _rest1819) => {
if (_self1817.IsNullish) _self1817 = GlobalV;
InvokeC(Invoke(InvokeC(t_1824, "to", ref _ic[703], ((V)(260D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-18D)))), NewObj(4).Put("armR", ((V)(128D))).Put("frown", ((V)(0.4))).Put("htilt", ((V)(8D))).Put("lx", ((V)(0.7))).V), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), NewObj(1).Put("hRx", ((V)((-3D)))).V, NewObj(1).Put("hRx", ((V)((-7D)))).V, ((V)("s"))), "to", ref _ic[704], ((V)(240D)), NewObj(4).Put("frown", ((V)(0D))).Put("sqz", ((V)(0.6))).Put("hap", ((V)(0.7))).Put("smile", ((V)(1D))).V, ((V)("o")));
return InvokeC(t_1824, "back", ref _ic[705], ((V)(400D)));
return default;
}, 1, "miss", false)).Put("circle", Fn((V _self1825, int _argc1826, V t_1832, V _a1829, V _a1830, V _a1831, V[] _rest1827) => {
if (_self1825.IsNullish) _self1825 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1832, "to", ref _ic[706], ((V)(500D)), NewObj(5).Put("turn", ((V)(0.3))).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.6))).Put("htilt", ((V)(6D))).Put("tilt", ((V)(0D))).V, ((V)("io"))), "wait", ref _ic[707], ((V)(700D))), "to", ref _ic[708], ((V)(600D)), NewObj(3).Put("turn", ((V)((-0.3)))).Put("lx", ((V)((-0.9)))).Put("htilt", ((V)((-6D)))).V, ((V)("io"))), "wait", ref _ic[709], ((V)(600D)));
return InvokeC(t_1832, "back", ref _ic[710], ((V)(500D)));
return default;
}, 1, "circle", false)).V;
ICX_93 = NewObj(7).Put("ball", ((V)("<circle cx=\"0\" cy=\"0\" r=\"3\" fill=\"#ffffff\" stroke=\"#3a3a48\" stroke-width=\"0.45\"/><path d=\"M0-1.2L1.15-0.35L0.7 1H-0.7L-1.15-0.35Z\" fill=\"#2a2a36\"/><path d=\"M0-1.2V-3M1.15-0.35L2.85-0.9M0.7 1L1.7 2.4M-0.7 1L-1.7 2.4M-1.15-0.35L-2.85-0.9\" stroke=\"#3a3a48\" stroke-width=\"0.35\"/>"))).Put("bball", Add(Add(Call(ci_32, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)("#f28a2e")), ((V)("#b8561a"))), Call(pa_33, V.Undef, ((V)("M-3 0H3M0-3V3M-2.1-2.1Q0 0-2.1 2.1M2.1-2.1Q0 0 2.1 2.1")), V.Null, ((V)("#7a3a10")), ((V)(0.35)))), Call(ci_32, V.Undef, ((V)((-1.1))), ((V)((-1.2))), ((V)(0.7)), ((V)("rgba(255,255,255,0.45)"))))).Put("bocce", Add(Add(Call(ci_32, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2.4)), ((V)("#c0392b")), ((V)("#7a1e14"))), Call(pa_33, V.Undef, ((V)("M-2.2-0.6Q0 0.6 2.2-0.6")), V.Null, ((V)("#ffd24a")), ((V)(0.5)))), Call(ci_32, V.Undef, ((V)((-0.8))), ((V)((-0.9))), ((V)(0.6)), ((V)("#ffffff"))))).Put("bag", Fn((V _arrowThis1840, int _argc1833, V c_1839, V _a1836, V _a1837, V _a1838, V[] _rest1834) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-2.6\" y=\"-2\" width=\"5.2\" height=\"4\" rx=\"1.2\" fill=\"").V(c_1839).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1839, ((V)(0.65)))).S("\" stroke-width=\"0.4\"/><path d=\"M-1.8-1.2H1.8\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.5\"/>").End()));
}, 1, "bag", true)).Put("shoe", Add(Call(pa_33, V.Undef, ((V)("M-2.6 2.4V-0.4A2.6 2.6 0 0 1 2.6-0.4V2.4")), V.Null, ((V)("#6a7080")), ((V)(1.3))), Call(pa_33, V.Undef, ((V)("M-2.6 2.4V-0.4A2.6 2.6 0 0 1 2.6-0.4V2.4")), V.Null, ((V)("#c9cfdb")), ((V)(0.45))))).Put("disc", Fn((V _arrowThis1848, int _argc1841, V c_1847, V _a1844, V _a1845, V _a1846, V[] _rest1842) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"4.4\" ry=\"1.5\" fill=\"").V(c_1847).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1847, ((V)(0.65)))).S("\" stroke-width=\"0.4\"/><ellipse cx=\"0\" cy=\"-0.3\" rx=\"2.4\" ry=\"0.7\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.6\"/>").End()));
}, 1, "disc", true)).Put("stone", Call(pa_33, V.Undef, ((V)("M-1.8 0.6Q-1.6-1.2 0-1.3Q1.8-1.2 1.9 0.4Q1.6 1.3 0 1.3Q-1.6 1.3-1.8 0.6Z")), ((V)("#a9a39a")), ((V)("#6a645a")))).V;
GOB_94 = NewObj(3).Put("dribble", Fn((V _self1849, int _argc1850, V t_1856, V X_1857, V rec_1858, V _a1855, V[] _rest1851) => {
V a_1859 = default;
if (_self1849.IsNullish) _self1849 = GlobalV;
a_1859 = GetC(t_1856, "t", ref _ic[711]);
{
double i_1860 = 0;
i_1860 = 0D;
while (true) {
if (!((i_1860 < 6D))) break;
V s_1862 = default;
s_1862 = ((V)((NumTruthy((i_1860 % 2D)) ? "footL" : "footR")));
InvokeC(InvokeC(t_1856, "to", ref _ic[712], ((V)(160D)), NewObj(6).PutK(s_1862, ((V)(1.8))).Put("x", ((V)((NumTruthy((i_1860 % 2D)) ? (-0.6) : 0.6)))).Put("lx", ((V)(0.3))).Put("ly", ((V)(0.8))).Put("pitch", ((V)((-0.12)))).Put("tilt", ((V)((NumTruthy((i_1860 % 2D)) ? (-2D) : 2D)))).V, ((V)("o"))), "to", ref _ic[713], ((V)(160D)), NewObj(1).PutK(s_1862, ((V)(0D))).V, ((V)("i")));
i_1860++;
}
}
Call(push_46, V.Undef, rec_1858, ((V)("dr")), Arr(a_1859, GetC(t_1856, "t", ref _ic[714])));
return InvokeC(t_1856, "back", ref _ic[715], ((V)(240D)));
return default;
}, 3, "dribble", false)).Put("kick", Fn((V _self1863, int _argc1864, V t_1870, V X_1871, V rec_1872, V _a1869, V[] _rest1865) => {
V h_1873 = default;
if (_self1863.IsNullish) _self1863 = GlobalV;
h_1873 = Call(kickCore_50, V.Undef, t_1870, X_1871);
Call(push_46, V.Undef, rec_1872, ((V)("k")), h_1873);
return InvokeC(t_1870, "back", ref _ic[716], ((V)(300D)));
return default;
}, 3, "kick", false)).Put("header", Fn((V _self1874, int _argc1875, V t_1881, V X_1882, V rec_1883, V _a1880, V[] _rest1876) => {
if (_self1874.IsNullish) _self1874 = GlobalV;
InvokeC(InvokeC(t_1881, "to", ref _ic[717], ((V)(400D)), NewObj(4).Put("ly", ((V)((-0.9)))).Put("pitch", ((V)(0.25))).Put("wide", ((V)(0.5))).Put("lean", ((V)((-0.3)))).V, ((V)("io"))), "to", ref _ic[718], ((V)(140D)), NewObj(4).Put("pitch", ((V)((-0.14)))).Put("lift", ((V)(3D))).Put("close", ((V)(1D))).Put("sq", ((V)((-0.05)))).V, ((V)("o")));
Call(push_46, V.Undef, rec_1883, ((V)("hd")), GetC(t_1881, "t", ref _ic[719]));
InvokeC(InvokeC(t_1881, "fx", ref _ic[720], ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _ic[721], ((V)(260D)), NewObj(4).Put("lift", ((V)(0D))).Put("close", ((V)(0D))).Put("sq", ((V)(0.05))).Put("pitch", ((V)(0D))).V, ((V)("i")));
return InvokeC(t_1881, "back", ref _ic[722], ((V)(300D)));
return default;
}, 3, "header", false)).V;
KP0_96 = Call(S0_39, V.Undef, NewObj(8).Put("sq", ((V)(0.1))).Put("lift", ((V)((-1D)))).Put("armL", ((V)(70D))).Put("armR", ((V)(70D))).Put("pitch", ((V)((-0.04)))).Put("wide", ((V)(0.3))).Put("footL", ((V)(0.6))).Put("footR", ((V)(0.6))).V, Call(both_15, V.Undef, ((V)((-2D))), ((V)((-4D)))));
dive_97 = Fn((V _arrowThis1892, int _argc1884, V t_1890, V s_1891, V _a1888, V _a1889, V[] _rest1885) => {
V Kk_1893 = default;
Kk_1893 = Call(SIDE_16, V.Undef, s_1891);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1890, "to", ref _ic[725], ((V)(160D)), NewObj(2).Put("sq", ((V)(0.16))).Put("lift", ((V)((-1.4)))).V, ((V)("i"))), "to", ref _ic[726], ((V)(260D)), NewObj(8).PutK(GetC(Kk_1893, "arm", ref _ic[723]), ((V)(165D))).PutK(GetC(Kk_1893, "hy", ref _ic[724]), ((V)((-6D)))).Put("tilt", ((V)((ToNum(s_1891) * 34D)))).Put("x", ((V)((ToNum(s_1891) * 6D)))).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.06)))).Put("wide", ((V)(1D))).Put("open", ((V)(0.5))).V, ((V)("o"))), "to", ref _ic[727], ((V)(200D)), NewObj(3).Put("lift", ((V)(0D))).Put("sq", ((V)(0.18))).Put("tilt", ((V)((ToNum(s_1891) * 40D)))).V, ((V)("i"))), "fx", ref _ic[728], ((V)("dust")), ((V)("body")), ((V)(4D))), "wait", ref _ic[729], ((V)(300D))), "to", ref _ic[730], ((V)(400D)), NewObj(3).Put("tilt", ((V)(0D))).Put("x", ((V)(0D))).Put("sq", ((V)(0.1))).V, ((V)("io"))), "fx", ref _ic[731], ((V)("sweat")), ((V)("head")), ((V)(1D)));
return InvokeC(t_1890, "back", ref _ic[732], ((V)(300D)));
return default;
}, 2, "", true);
KPB_98 = NewObj(5).Put("ready", Fn((V _self1894, int _argc1895, V t_1901, V _a1898, V _a1899, V _a1900, V[] _rest1896) => {
if (_self1894.IsNullish) _self1894 = GlobalV;
Invoke(t_1901, "osc", ((V)(1400D)), ((V)(4D)), NewObj(3).Put("x", ((V)((-2.2)))).Put("tilt", ((V)((-3D)))).Put("footL", ((V)(1.4))).V, NewObj(3).Put("x", ((V)(2.2))).Put("tilt", ((V)(3D))).Put("footR", ((V)(1.4))).V, ((V)("s")));
return InvokeC(t_1901, "back", ref _ic[733], ((V)(260D)));
return default;
}, 1, "ready", false)).Put("diveL", Fn((V _self1902, int _argc1903, V t_1909, V _a1906, V _a1907, V _a1908, V[] _rest1904) => {
if (_self1902.IsNullish) _self1902 = GlobalV;
return Call(dive_97, V.Undef, t_1909, ((V)((-1D))));
return default;
}, 1, "diveL", false)).Put("diveR", Fn((V _self1910, int _argc1911, V t_1917, V _a1914, V _a1915, V _a1916, V[] _rest1912) => {
if (_self1910.IsNullish) _self1910 = GlobalV;
return Call(dive_97, V.Undef, t_1917, ((V)(1D)));
return default;
}, 1, "diveR", false)).Put("catch", Fn((V _self1918, int _argc1919, V t_1925, V X_1926, V rec_1927, V _a1924, V[] _rest1920) => {
if (_self1918.IsNullish) _self1918 = GlobalV;
InvokeC(InvokeC(t_1925, "to", ref _ic[734], ((V)(200D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)((-9D)))), NewObj(5).Put("armL", ((V)(56D))).Put("armR", ((V)(56D))).Put("wide", ((V)(0.9))).Put("open", ((V)(0.4))).Put("lift", ((V)(2D))).V), ((V)("o"))), "to", ref _ic[735], ((V)(200D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(10D)), ((V)(2D))), NewObj(9).Put("armL", ((V)(20D))).Put("armR", ((V)(20D))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.14))).Put("sqz", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("wide", ((V)(0D))).Put("open", ((V)(0.2))).V), ((V)("i")));
Call(push_46, V.Undef, rec_1927, ((V)("c")), Arr(((V)((ToNum(GetC(t_1925, "t", ref _ic[736])) - 200D))), Add(GetC(t_1925, "t", ref _ic[737]), ((V)(900D)))));
InvokeC(t_1925, "wait", ref _ic[738], ((V)(900D)));
return InvokeC(t_1925, "back", ref _ic[739], ((V)(320D)));
return default;
}, 3, "catch", false)).Put("punch", Fn((V _self1928, int _argc1929, V t_1935, V X_1936, V rec_1937, V _a1934, V[] _rest1930) => {
if (_self1928.IsNullish) _self1928 = GlobalV;
InvokeC(t_1935, "to", ref _ic[740], ((V)(160D)), NewObj(5).Put("armR", ((V)(165D))).Put("hRy", ((V)((-8D)))).Put("lift", ((V)(5D))).Put("sq", ((V)((-0.06)))).Put("open", ((V)(0.5))).V, ((V)("o")));
Call(push_46, V.Undef, rec_1937, ((V)("pu")), GetC(t_1935, "t", ref _ic[741]));
InvokeC(InvokeC(t_1935, "fx", ref _ic[742], ((V)("spark")), ((V)("pawR")), ((V)(3D))), "to", ref _ic[743], ((V)(240D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).V, ((V)("i")));
return InvokeC(t_1935, "back", ref _ic[744], ((V)(300D)));
return default;
}, 3, "punch", false)).V;
HPB_100 = NewObj(3).Put("dribble", Fn((V _self1938, int _argc1939, V t_1945, V X_1946, V rec_1947, V _a1944, V[] _rest1940) => {
V a_1948 = default;
if (_self1938.IsNullish) _self1938 = GlobalV;
a_1948 = GetC(t_1945, "t", ref _ic[745]);
InvokeC(t_1945, "to", ref _ic[746], ((V)(200D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(4D))), NewObj(4).Put("armR", ((V)(30D))).Put("pitch", ((V)((-0.08)))).Put("ly", ((V)(0.6))).Put("sq", ((V)(0.03))).V), ((V)("io")));
{
double i_1949 = 0;
i_1949 = 0D;
while (true) {
if (!((i_1949 < 5D))) break;
InvokeC(InvokeC(t_1945, "to", ref _ic[747], ((V)(150D)), NewObj(3).Put("hRy", ((V)(8D))).Put("armR", ((V)(22D))).Put("sq", ((V)(0.05))).V, ((V)("i"))), "to", ref _ic[748], ((V)(150D)), NewObj(3).Put("hRy", ((V)(3D))).Put("armR", ((V)(32D))).Put("sq", ((V)(0.02))).V, ((V)("o")));
i_1949++;
}
}
Call(push_46, V.Undef, rec_1947, ((V)("dr")), Arr(a_1948, GetC(t_1945, "t", ref _ic[749])));
return InvokeC(t_1945, "back", ref _ic[750], ((V)(240D)));
return default;
}, 3, "dribble", false)).Put("shoot", Fn((V _self1951, int _argc1952, V t_1958, V X_1959, V rec_1960, V _a1957, V[] _rest1953) => {
if (_self1951.IsNullish) _self1951 = GlobalV;
InvokeC(InvokeC(t_1958, "to", ref _ic[751], ((V)(260D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D)))), NewObj(7).Put("armL", ((V)(60D))).Put("armR", ((V)(60D))).Put("sq", ((V)(0.12))).Put("lift", ((V)((-1D)))).Put("ly", ((V)((-0.6)))).Put("pitch", ((V)(0.12))).Put("sqz", ((V)(0.3))).V), ((V)("io"))), "to", ref _ic[752], ((V)(240D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-14D)))), NewObj(7).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).Put("sq", ((V)((-0.08)))).Put("lift", ((V)(9D))).Put("footL", ((V)(1.4))).Put("footR", ((V)(1.4))).Put("sqz", ((V)(0D))).V), ((V)("o")));
Call(push_46, V.Undef, rec_1960, ((V)("sh")), GetC(t_1958, "t", ref _ic[753]));
InvokeC(InvokeC(InvokeC(InvokeC(t_1958, "to", ref _ic[754], ((V)(160D)), NewObj(2).Put("armR", ((V)(170D))).Put("hRy", ((V)((-16D)))).V, ((V)("o"))), "to", ref _ic[755], ((V)(260D)), NewObj(4).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).V, ((V)("i"))), "to", ref _ic[756], ((V)(300D)), NewObj(4).Put("sq", ((V)(0D))).Put("ly", ((V)((-0.8)))).Put("pitch", ((V)(0.2))).Put("wide", ((V)(0.6))).V, ((V)("io"))), "wait", ref _ic[757], ((V)(300D)));
return InvokeC(t_1958, "back", ref _ic[758], ((V)(300D)));
return default;
}, 3, "shoot", false)).Put("spinball", Fn((V _self1961, int _argc1962, V t_1968, V X_1969, V rec_1970, V _a1967, V[] _rest1963) => {
V a_1971 = default;
if (_self1961.IsNullish) _self1961 = GlobalV;
a_1971 = GetC(t_1968, "t", ref _ic[759]);
Invoke(InvokeC(t_1968, "to", ref _ic[760], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-16D)))), NewObj(5).Put("armR", ((V)(150D))).Put("ly", ((V)((-0.8)))).Put("pitch", ((V)(0.16))).Put("tongue", ((V)(0.5))).Put("sqz", ((V)(0.4))).V), ((V)("io"))), "osc", ((V)(1600D)), ((V)(4D)), NewObj(2).Put("tilt", ((V)(2D))).Put("x", ((V)(0.5))).V, NewObj(2).Put("tilt", ((V)((-2D)))).Put("x", ((V)((-0.5)))).V, ((V)("s")));
Call(push_46, V.Undef, rec_1970, ((V)("sp")), Arr(a_1971, GetC(t_1968, "t", ref _ic[761])));
InvokeC(t_1968, "to", ref _ic[762], ((V)(200D)), NewObj(3).Put("tongue", ((V)(0D))).Put("smile", ((V)(1D))).Put("hap", ((V)(0.8))).V, ((V)("o")));
return InvokeC(t_1968, "back", ref _ic[763], ((V)(360D)));
return default;
}, 3, "spinball", false)).V;
GF0_102 = Call(S0_39, V.Undef, NewObj(5).Put("pitch", ((V)((-0.2)))).Put("ly", ((V)(0.8))).Put("armL", ((V)(26D))).Put("armR", ((V)(26D))).Put("lean", ((V)(0.2))).V, Call(both_15, V.Undef, ((V)(9D)), ((V)(4D))));
GFB_103 = NewObj(3).Put("line", Fn((V _self1972, int _argc1973, V t_1979, V _a1976, V _a1977, V _a1978, V[] _rest1974) => {
if (_self1972.IsNullish) _self1972 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1979, "to", ref _ic[764], ((V)(400D)), NewObj(6).Put("sq", ((V)(0.1))).Put("lift", ((V)((-1.2)))).Put("pitch", ((V)((-0.3)))).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.9))).Put("winkL", ((V)(1D))).V, ((V)("io"))), "wait", ref _ic[765], ((V)(700D))), "to", ref _ic[766], ((V)(300D)), NewObj(1).Put("lx", ((V)(0.2))).V, ((V)("io"))), "wait", ref _ic[767], ((V)(300D))), "to", ref _ic[768], ((V)(300D)), NewObj(5).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("winkL", ((V)(0D))).Put("pitch", ((V)((-0.2)))).Put("lx", ((V)(0D))).V, ((V)("io")));
return InvokeC(t_1979, "back", ref _ic[769], ((V)(200D)));
return default;
}, 1, "line", false)).Put("waggle", Fn((V _self1980, int _argc1981, V t_1987, V _a1984, V _a1985, V _a1986, V[] _rest1982) => {
V B_1988 = default;
if (_self1980.IsNullish) _self1980 = GlobalV;
B_1988 = GetC(t_1987, "B", ref _ic[770]);
Invoke(t_1987, "osc", ((V)(1000D)), ((V)(3D)), NewObj(3).Put("hLx", ((V)((ToNum(GetC(B_1988, "hLx", ref _ic[771])) - 1.6)))).Put("hRx", ((V)((ToNum(GetC(B_1988, "hRx", ref _ic[772])) - 1.6)))).Put("tilt", ((V)(1D))).V, NewObj(3).Put("hLx", Add(GetC(B_1988, "hLx", ref _ic[773]), ((V)(1.2)))).Put("hRx", Add(GetC(B_1988, "hRx", ref _ic[774]), ((V)(1.2)))).Put("tilt", ((V)((-1D)))).V, ((V)("io")));
return InvokeC(t_1987, "back", ref _ic[775], ((V)(200D)));
return default;
}, 1, "waggle", false)).Put("putt", Fn((V _self1989, int _argc1990, V t_1996, V X_1997, V rec_1998, V _a1995, V[] _rest1991) => {
V B_1999 = default;
if (_self1989.IsNullish) _self1989 = GlobalV;
B_1999 = GetC(t_1996, "B", ref _ic[776]);
InvokeC(InvokeC(t_1996, "to", ref _ic[781], ((V)(500D)), NewObj(4).Put("hLx", Add(GetC(B_1999, "hLx", ref _ic[779]), ((V)(3D)))).Put("hRx", Add(GetC(B_1999, "hRx", ref _ic[780]), ((V)(3D)))).Put("tilt", ((V)((-2D)))).Put("sqz", ((V)(0.4))).V, ((V)("io"))), "to", ref _ic[782], ((V)(200D)), NewObj(3).Put("hLx", ((V)((ToNum(GetC(B_1999, "hLx", ref _ic[777])) - 3.4)))).Put("hRx", ((V)((ToNum(GetC(B_1999, "hRx", ref _ic[778])) - 3.4)))).Put("tilt", ((V)(2D))).V, ((V)("o")));
Call(push_46, V.Undef, rec_1998, ((V)("pt")), ((V)((ToNum(GetC(t_1996, "t", ref _ic[783])) - 120D))));
InvokeC(InvokeC(t_1996, "to", ref _ic[784], ((V)(500D)), NewObj(6).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.8))).Put("lean", ((V)(0.8))).Put("wide", ((V)(0.6))).Put("sqz", ((V)(0D))).Put("tongue", ((V)(0.4))).V, ((V)("io"))), "wait", ref _ic[785], ((V)(700D)));
return InvokeC(t_1996, "back", ref _ic[786], ((V)(360D)));
return default;
}, 3, "putt", false)).V;
DMU_105 = Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)((-3D))), ((V)((-6D)))), NewObj(9).Put("lift", ((V)(15D))).Put("armL", ((V)(158D))).Put("armR", ((V)(158D))).Put("sq", ((V)((-0.04)))).Put("footL", ((V)(1.4))).Put("footR", ((V)(1.4))).Put("pitch", ((V)(0.06))).Put("ly", ((V)((-0.2)))).Put("tilt", ((V)(0D))).V);
DMB_106 = NewObj(5).Put("climb", Fn((V _self2000, int _argc2001, V t_2007, V _a2004, V _a2005, V _a2006, V[] _rest2002) => {
if (_self2000.IsNullish) _self2000 = GlobalV;
{
double i_2008 = 0;
i_2008 = 0D;
while (true) {
if (!((i_2008 < 4D))) break;
double s_2010 = 0;
s_2010 = (NumTruthy((i_2008 % 2D)) ? (-1D) : 1D);
InvokeC(t_2007, "to", ref _ic[787], ((V)(300D)), NewObj(9).Put("armL", ((V)(((s_2010 > 0D) ? 165D : 120D)))).Put("armR", ((V)(((s_2010 > 0D) ? 120D : 165D)))).Put("footL", ((V)(((s_2010 > 0D) ? 2.6 : 0.6)))).Put("footR", ((V)(((s_2010 > 0D) ? 0.6 : 2.6)))).Put("lift", ((V)((3.75 * (i_2008 + 1D))))).Put("tilt", ((V)((s_2010 * 3D)))).Put("pitch", ((V)(0.1))).Put("ly", ((V)((-0.4)))).Put("sqz", ((V)(0.3))).V, ((V)("io")));
i_2008++;
}
}
InvokeC(t_2007, "to", ref _ic[788], ((V)(240D)), Call(o_21, V.Undef, DMU_105, NewObj(1).Put("sqz", ((V)(0D))).V), ((V)("io")));
return t_2007;
return default;
}, 1, "climb", false)).Put("hang", Fn((V _self2011, int _argc2012, V t_2018, V _a2015, V _a2016, V _a2017, V[] _rest2013) => {
if (_self2011.IsNullish) _self2011 = GlobalV;
InvokeC(Invoke(t_2018, "osc", ((V)(2000D)), ((V)(4D)), NewObj(3).Put("footL", ((V)(3D))).Put("footR", ((V)(0.4))).Put("tilt", ((V)(3D))).V, NewObj(3).Put("footL", ((V)(0.4))).Put("footR", ((V)(3D))).Put("tilt", ((V)((-3D)))).V, ((V)("s"))), "to", ref _ic[789], ((V)(240D)), DMU_105, ((V)("io")));
return t_2018;
return default;
}, 1, "hang", false)).Put("topwave", Fn((V _self2019, int _argc2020, V t_2026, V X_2027, V _a2024, V _a2025, V[] _rest2021) => {
if (_self2019.IsNullish) _self2019 = GlobalV;
InvokeC(Invoke(InvokeC(t_2026, "to", ref _ic[791], ((V)(300D)), Call(o_21, V.Undef, NewObj(5).Put("armR", ((V)(150D))).Put("hRy", ((V)((-2D)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.4))).V, GetC(X_2027, "cheer", ref _ic[790])), ((V)("o"))), "osc", ((V)(1200D)), ((V)(3D)), NewObj(1).Put("armR", ((V)(120D))).V, NewObj(1).Put("armR", ((V)(165D))).V, ((V)("io"))), "to", ref _ic[792], ((V)(300D)), Call(o_21, V.Undef, DMU_105, NewObj(3).Put("hap", ((V)(0.3))).Put("smile", ((V)(0.7))).Put("open", ((V)(0D))).V), ((V)("io")));
return t_2026;
return default;
}, 2, "topwave", false)).Put("peek", Fn((V _self2028, int _argc2029, V t_2035, V _a2032, V _a2033, V _a2034, V[] _rest2030) => {
if (_self2028.IsNullish) _self2028 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2035, "to", ref _ic[793], ((V)(400D)), NewObj(4).Put("lx", ((V)((-0.9)))).Put("ly", ((V)(0.9))).Put("pitch", ((V)((-0.2)))).Put("htilt", ((V)((-6D)))).V, ((V)("io"))), "wait", ref _ic[794], ((V)(600D))), "to", ref _ic[795], ((V)(400D)), NewObj(2).Put("lx", ((V)(0.9))).Put("htilt", ((V)(6D))).V, ((V)("io"))), "wait", ref _ic[796], ((V)(500D))), "to", ref _ic[797], ((V)(300D)), Call(o_21, V.Undef, DMU_105, NewObj(2).Put("lx", ((V)(0D))).Put("htilt", ((V)(0D))).V), ((V)("io")));
return t_2035;
return default;
}, 1, "peek", false)).Put("down", Fn((V _self2036, int _argc2037, V t_2043, V _a2040, V _a2041, V _a2042, V[] _rest2038) => {
if (_self2036.IsNullish) _self2036 = GlobalV;
{
double i_2044 = 0;
i_2044 = 3D;
while (true) {
if (!((i_2044 >= 0D))) break;
double s_2046 = 0;
s_2046 = (NumTruthy((i_2044 % 2D)) ? (-1D) : 1D);
InvokeC(t_2043, "to", ref _ic[798], ((V)(260D)), NewObj(6).Put("armL", ((V)(((s_2046 > 0D) ? 160D : 110D)))).Put("armR", ((V)(((s_2046 > 0D) ? 110D : 160D)))).Put("lift", ((V)((3.75 * i_2044)))).Put("footL", ((V)(((s_2046 > 0D) ? 2D : 0D)))).Put("footR", ((V)(((s_2046 > 0D) ? 0D : 2D)))).Put("tilt", ((V)((s_2046 * 3D)))).V, ((V)("io")));
i_2044--;
}
}
InvokeC(t_2043, "to", ref _ic[799], ((V)(200D)), NewObj(1).Put("sq", ((V)(0.1))).V, ((V)("i")));
return InvokeC(t_2043, "back", ref _ic[800], ((V)(320D)));
return default;
}, 1, "down", false)).V;
AGB_107 = NewObj(4).Put("hurdle", Fn((V _self2047, int _argc2048, V t_2054, V _a2051, V _a2052, V _a2053, V[] _rest2049) => {
if (_self2047.IsNullish) _self2047 = GlobalV;
{
double i_2055 = 0;
i_2055 = 0D;
while (true) {
if (!((i_2055 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_2054, "to", ref _ic[801], ((V)(120D)), NewObj(3).Put("sq", ((V)(0.12))).Put("lift", ((V)((-0.6)))).Put("pitch", ((V)((-0.04)))).V, ((V)("i"))), "to", ref _ic[802], ((V)(240D)), NewObj(7).Put("sq", ((V)((-0.08)))).Put("lift", ((V)(9D))).Put("footL", ((V)(3D))).Put("footR", ((V)(3D))).Put("armL", ((V)(120D))).Put("armR", ((V)(60D))).Put("lean", ((V)(1D))).V, ((V)("o"))), "to", ref _ic[803], ((V)(220D)), NewObj(7).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("lean", ((V)(0.4))).V, ((V)("i")));
i_2055++;
}
}
InvokeC(t_2054, "fx", ref _ic[804], ((V)("dust")), ((V)("belly")), ((V)(3D)));
return InvokeC(t_2054, "back", ref _ic[805], ((V)(260D)));
return default;
}, 1, "hurdle", false)).Put("weave", Fn((V _self2057, int _argc2058, V t_2064, V _a2061, V _a2062, V _a2063, V[] _rest2059) => {
if (_self2057.IsNullish) _self2057 = GlobalV;
Invoke(t_2064, "osc", ((V)(1800D)), ((V)(4D)), NewObj(4).Put("x", ((V)(3D))).Put("tilt", ((V)(7D))).Put("lean", ((V)(1D))).Put("footL", ((V)(1.6))).V, NewObj(4).Put("x", ((V)((-3D)))).Put("tilt", ((V)((-7D)))).Put("lean", ((V)((-1D)))).Put("footR", ((V)(1.6))).V, ((V)("s")));
return InvokeC(t_2064, "back", ref _ic[806], ((V)(300D)));
return default;
}, 1, "weave", false)).Put("tire", Fn((V _self2065, int _argc2066, V t_2072, V X_2073, V _a2070, V _a2071, V[] _rest2067) => {
if (_self2065.IsNullish) _self2065 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2072, "to", ref _ic[808], ((V)(260D)), NewObj(5).Put("sq", ((V)(0.16))).Put("lift", ((V)((-1.4)))).Put("armL", ((V)(10D))).Put("armR", ((V)(10D))).Put("pitch", ((V)((-0.1)))).V, ((V)("io"))), "to", ref _ic[809], ((V)(300D)), Call(o_21, V.Undef, NewObj(11).Put("sq", ((V)((-0.12)))).Put("lift", ((V)(13D))).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).Put("hLy", ((V)((-6D)))).Put("hRy", ((V)((-6D)))).Put("footL", ((V)(3D))).Put("footR", ((V)(3D))).Put("open", ((V)(0.5))).Put("wide", ((V)(0.5))).Put("hap", ((V)(1D))).V, (GetC(X_2073, "tk", ref _ic[807]) is var _t2074 && Truthy(_t2074) ? _t2074 : NewObj(0).V)), ((V)("o"))), "to", ref _ic[810], ((V)(300D)), NewObj(8).Put("lift", ((V)(0D))).Put("sq", ((V)(0.14))).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("hLy", ((V)(0D))).Put("hRy", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).V, ((V)("i"))), "fx", ref _ic[811], ((V)("dust")), ((V)("belly")), ((V)(4D))), "to", ref _ic[812], ((V)(200D)), NewObj(1).Put("sq", ((V)(0D))).V, ((V)("o")));
return InvokeC(t_2072, "back", ref _ic[813], ((V)(300D)));
return default;
}, 2, "tire", false)).Put("ramp", Fn((V _self2075, int _argc2076, V t_2082, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
if (_self2075.IsNullish) _self2075 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2082, "to", ref _ic[814], ((V)(700D)), NewObj(6).Put("lift", ((V)(10D))).Put("pitch", ((V)(0.1))).Put("lean", ((V)(1D))).Put("footL", ((V)(1.6))).Put("armL", ((V)(70D))).Put("armR", ((V)(70D))).V, ((V)("io"))), "to", ref _ic[815], ((V)(200D)), NewObj(1).Put("pitch", ((V)((-0.1)))).V, ((V)("io"))), "to", ref _ic[816], ((V)(500D)), NewObj(6).Put("lift", ((V)(0D))).Put("pitch", ((V)((-0.2)))).Put("lean", ((V)(0.6))).Put("sq", ((V)(0.06))).Put("open", ((V)(0.5))).Put("wide", ((V)(0.6))).V, ((V)("i"))), "to", ref _ic[817], ((V)(200D)), NewObj(2).Put("sq", ((V)(0D))).Put("pitch", ((V)(0D))).V, ((V)("o")));
return InvokeC(t_2082, "back", ref _ic[818], ((V)(300D)));
return default;
}, 1, "ramp", false)).V;
tossB_108 = Fn((V _arrowThis2090, int _argc2083, V kind_2089, V _a2086, V _a2087, V _a2088, V[] _rest2084) => {
return Fn((V _self2091, int _argc2092, V t_2098, V X_2099, V rec_2100, V _a2097, V[] _rest2093) => {
V bo_2101 = default;
if (_self2091.IsNullish) _self2091 = GlobalV;
bo_2101 = (SEqS(kind_2089, "bocce") ? V.True : V.False);
InvokeC(InvokeC(t_2098, "to", ref _ic[819], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(4D))), NewObj(6).Put("armR", ((V)((Truthy(bo_2101) ? (-8D) : 6D)))).Put("lean", ((V)((-0.5)))).Put("lx", ((V)(0.8))).Put("ly", ((V)((Truthy(bo_2101) ? 0.6 : (-0.1))))).Put("sqz", ((V)(0.3))).Put("sq", ((V)((Truthy(bo_2101) ? 0.1 : 0.04)))).V), ((V)("io"))), "to", ref _ic[820], ((V)((SEqS(kind_2089, "shoe") ? 200D : 240D))), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-4D)))), NewObj(6).Put("armR", ((V)((Truthy(bo_2101) ? 60D : (SEqS(kind_2089, "shoe") ? 120D : 100D))))).Put("lean", ((V)(0.8))).Put("footL", ((V)(2D))).Put("sq", ((V)((-0.03)))).Put("sqz", ((V)(0D))).Put("open", ((V)(0.3))).V), ((V)("o")));
Call(push_46, V.Undef, rec_2100, ((V)("ts")), GetC(t_2098, "t", ref _ic[821]));
InvokeC(InvokeC(InvokeC(t_2098, "to", ref _ic[822], ((V)(300D)), NewObj(2).Put("footL", ((V)(0D))).Put("lean", ((V)(0.4))).V, ((V)("io"))), "to", ref _ic[823], ((V)(400D)), NewObj(4).Put("lx", ((V)(0.9))).Put("ly", ((V)((Truthy(bo_2101) ? 0.7 : 0.3)))).Put("wide", ((V)(0.6))).Put("open", ((V)(0.2))).V, ((V)("io"))), "wait", ref _ic[824], ((V)(500D)));
return InvokeC(t_2098, "back", ref _ic[825], ((V)(360D)));
return default;
}, 3, "", false);
}, 1, "", true);
aimB_109 = Fn((V _arrowThis2109, int _argc2102, V t_2108, V _a2105, V _a2106, V _a2107, V[] _rest2103) => {
V B_2110 = default;
B_2110 = GetC(t_2108, "B", ref _ic[826]);
InvokeC(Invoke(InvokeC(t_2108, "to", ref _ic[829], ((V)(300D)), NewObj(5).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.3))).Put("htilt", ((V)(5D))).Put("winkL", ((V)(0.8))).Put("tongue", ((V)(0.3))).V, ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), NewObj(1).Put("armR", Add(GetC(B_2110, "armR", ref _ic[827]), ((V)(18D)))).V, NewObj(1).Put("armR", ((V)((ToNum(GetC(B_2110, "armR", ref _ic[828])) - 6D)))).V, ((V)("io"))), "to", ref _ic[830], ((V)(200D)), NewObj(2).Put("winkL", ((V)(0D))).Put("tongue", ((V)(0D))).V);
return InvokeC(t_2108, "back", ref _ic[831], ((V)(300D)));
return default;
}, 1, "", true);
PG0_111 = Call(S0_39, V.Undef, NewObj(3).Put("armR", ((V)(44D))).Put("pitch", ((V)((-0.06)))).Put("ly", ((V)(0.3))).V, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)((-4D)))));
PGB_112 = NewObj(3).Put("serve", Fn((V _self2111, int _argc2112, V t_2118, V X_2119, V rec_2120, V _a2117, V[] _rest2113) => {
if (_self2111.IsNullish) _self2111 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2118, "to", ref _ic[832], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-12D)))), NewObj(2).Put("armL", ((V)(70D))).Put("ly", ((V)((-0.6)))).V), ((V)("io"))), "to", ref _ic[833], ((V)(300D)), NewObj(3).Put("hLy", ((V)((-18D)))).Put("armL", ((V)(110D))).Put("ly", ((V)((-0.9)))).V, ((V)("o"))), "to", ref _ic[834], ((V)(200D)), NewObj(2).Put("armR", ((V)(120D))).Put("hRy", ((V)((-8D)))).V, ((V)("io"))), "to", ref _ic[835], ((V)(110D)), NewObj(3).Put("armR", ((V)(40D))).Put("hRy", ((V)((-2D)))).Put("lean", ((V)(0.6))).V, ((V)("o")));
Call(push_46, V.Undef, rec_2120, ((V)("h")), GetC(t_2118, "t", ref _ic[836]));
return InvokeC(t_2118, "back", ref _ic[837], ((V)(300D)));
return default;
}, 3, "serve", false)).Put("rally", Fn((V _self2121, int _argc2122, V t_2128, V X_2129, V rec_2130, V _a2127, V[] _rest2123) => {
if (_self2121.IsNullish) _self2121 = GlobalV;
{
double i_2131 = 0;
i_2131 = 0D;
while (true) {
if (!((i_2131 < 6D))) break;
V fh_2133 = default;
fh_2133 = (((i_2131 % 2D) == 0D) ? V.True : V.False);
InvokeC(InvokeC(t_2128, "wait", ref _ic[838], ((V)(160D))), "to", ref _ic[839], ((V)(140D)), (Truthy(fh_2133) ? NewObj(4).Put("armR", ((V)(70D))).Put("hRx", ((V)((-4D)))).Put("lean", ((V)(0.6))).Put("x", ((V)(0.8))).V : NewObj(4).Put("armR", ((V)(30D))).Put("hRx", ((V)(6D))).Put("lean", ((V)((-0.4)))).Put("x", ((V)((-0.8)))).V), ((V)("o")));
Call(push_46, V.Undef, rec_2130, ((V)("h")), GetC(t_2128, "t", ref _ic[840]));
i_2131++;
}
}
return InvokeC(t_2128, "back", ref _ic[841], ((V)(300D)));
return default;
}, 3, "rally", false)).Put("smash", Fn((V _self2134, int _argc2135, V t_2141, V X_2142, V rec_2143, V _a2140, V[] _rest2136) => {
if (_self2134.IsNullish) _self2134 = GlobalV;
InvokeC(InvokeC(t_2141, "to", ref _ic[842], ((V)(220D)), NewObj(6).Put("armR", ((V)(160D))).Put("hRy", ((V)((-10D)))).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.06)))).Put("open", ((V)(0.4))).Put("wide", ((V)(0.5))).V, ((V)("o"))), "to", ref _ic[843], ((V)(100D)), NewObj(5).Put("armR", ((V)(30D))).Put("hRy", ((V)(2D))).Put("lift", ((V)(0D))).Put("sq", ((V)(0.06))).Put("lean", ((V)(1D))).V, ((V)("i")));
Call(push_46, V.Undef, rec_2143, ((V)("h")), GetC(t_2141, "t", ref _ic[844]));
InvokeC(InvokeC(t_2141, "fx", ref _ic[845], ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _ic[846], ((V)(300D)));
return InvokeC(t_2141, "back", ref _ic[847], ((V)(300D)));
return default;
}, 3, "smash", false)).V;
TTB_113 = NewObj(4).Put("punch", Fn((V _self2144, int _argc2145, V t_2151, V _a2148, V _a2149, V _a2150, V[] _rest2146) => {
if (_self2144.IsNullish) _self2144 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2151, "to", ref _ic[848], ((V)(160D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-10D)))), NewObj(3).Put("armR", ((V)(90D))).Put("lean", ((V)((-0.4)))).Put("turn", ((V)((-0.15)))).V), ((V)("io"))), "to", ref _ic[849], ((V)(140D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-14D)))), NewObj(5).Put("armR", ((V)(160D))).Put("lean", ((V)(0.8))).Put("turn", ((V)(0.15))).Put("sq", ((V)((-0.04)))).Put("open", ((V)(0.4))).V), ((V)("o"))), "fx", ref _ic[850], ((V)("spark")), ((V)("pawR")), ((V)(2D))), "to", ref _ic[851], ((V)(300D)), NewObj(4).Put("turn", ((V)(0D))).Put("lean", ((V)(0D))).Put("lx", ((V)(0.9))).Put("ly", ((V)((-0.6)))).V, ((V)("io")));
return InvokeC(t_2151, "back", ref _ic[852], ((V)(300D)));
return default;
}, 1, "punch", false)).Put("duck", Fn((V _self2152, int _argc2153, V t_2159, V _a2156, V _a2157, V _a2158, V[] _rest2154) => {
if (_self2152.IsNullish) _self2152 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2159, "to", ref _ic[853], ((V)(200D)), NewObj(8).Put("sq", ((V)(0.2))).Put("lift", ((V)((-2.4)))).Put("close", ((V)(1D))).Put("sqz", ((V)(0.8))).Put("armL", ((V)(100D))).Put("armR", ((V)(100D))).Put("hLy", ((V)((-4D)))).Put("hRy", ((V)((-4D)))).V, ((V)("o"))), "wait", ref _ic[854], ((V)(400D))), "to", ref _ic[855], ((V)(260D)), NewObj(5).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).Put("close", ((V)(0D))).Put("sqz", ((V)(0D))).Put("wide", ((V)(0.8))).V, ((V)("o"))), "fx", ref _ic[856], ((V)("gust")), ((V)("head")), ((V)(1D)));
return InvokeC(t_2159, "back", ref _ic[857], ((V)(300D)));
return default;
}, 1, "duck", false)).Put("track", Fn((V _self2160, int _argc2161, V t_2167, V _a2164, V _a2165, V _a2166, V[] _rest2162) => {
if (_self2160.IsNullish) _self2160 = GlobalV;
Invoke(t_2167, "osc", ((V)(2400D)), ((V)(2D)), NewObj(3).Put("lx", ((V)(0.9))).Put("turn", ((V)(0.2))).Put("ly", ((V)((-0.5)))).V, NewObj(3).Put("lx", ((V)((-0.9)))).Put("turn", ((V)((-0.2)))).Put("ly", ((V)((-0.3)))).V, ((V)("s")));
return InvokeC(t_2167, "back", ref _ic[858], ((V)(300D)));
return default;
}, 1, "track", false)).Put("double", Fn((V _self2168, int _argc2169, V t_2175, V _a2172, V _a2173, V _a2174, V[] _rest2170) => {
if (_self2168.IsNullish) _self2168 = GlobalV;
InvokeC(TTB_113, "punch", ref _ic[859], t_2175);
InvokeC(InvokeC(t_2175, "to", ref _ic[860], ((V)(140D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)((-6D))), ((V)((-14D)))), NewObj(3).Put("armL", ((V)(160D))).Put("lean", ((V)((-0.8)))).Put("sq", ((V)((-0.04)))).V), ((V)("o"))), "fx", ref _ic[861], ((V)("spark")), ((V)("pawL")), ((V)(2D)));
return InvokeC(t_2175, "back", ref _ic[862], ((V)(300D)));
return default;
}, 1, "double", false)).V;
HSB_114 = NewObj(5).Put("toss", Fn((V _self2176, int _argc2177, V t_2183, V X_2184, V rec_2185, V _a2182, V[] _rest2178) => {
if (_self2176.IsNullish) _self2176 = GlobalV;
InvokeC(InvokeC(t_2183, "to", ref _ic[863], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)(6D))), NewObj(4).Put("armR", ((V)(10D))).Put("lean", ((V)((-0.4)))).Put("lx", ((V)(0.8))).Put("ly", ((V)(0.8))).V), ((V)("io"))), "to", ref _ic[864], ((V)(200D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D)))), NewObj(2).Put("armR", ((V)(70D))).Put("lean", ((V)(0.4))).V), ((V)("o")));
Call(push_46, V.Undef, rec_2185, ((V)("ts")), GetC(t_2183, "t", ref _ic[865]));
InvokeC(t_2183, "to", ref _ic[866], ((V)(500D)), NewObj(2).Put("lx", ((V)(0.9))).Put("ly", ((V)(0.9))).V, ((V)("io")));
return InvokeC(t_2183, "back", ref _ic[867], ((V)(300D)));
return default;
}, 3, "toss", false)).Put("hops", Fn((V _self2186, int _argc2187, V t_2193, V _a2190, V _a2191, V _a2192, V[] _rest2188) => {
if (_self2186.IsNullish) _self2186 = GlobalV;
{
double i_2194 = 0;
i_2194 = 0D;
while (true) {
if (!((i_2194 < 6D))) break;
V one_2196 = default;
double s_2197 = 0;
one_2196 = (((i_2194 % 3D) != 2D) ? V.True : V.False);
s_2197 = (NumTruthy((i_2194 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_2193, "to", ref _ic[868], ((V)(110D)), NewObj(2).Put("sq", ((V)(0.1))).Put("lift", ((V)((-0.5)))).V, ((V)("i"))), "to", ref _ic[869], ((V)(200D)), NewObj(8).Put("sq", ((V)((-0.06)))).Put("lift", ((V)(6D))).Put("footL", ((V)((Truthy(one_2196) ? 3D : 0D)))).Put("footR", ((V)(0D))).Put("armL", ((V)(90D))).Put("armR", ((V)(90D))).Put("x", ((V)(((i_2194 + 1D) * 0.8)))).Put("tilt", ((V)((Truthy(one_2196) ? (s_2197 * 2D) : 0D)))).V, ((V)("o"))), "to", ref _ic[870], ((V)(180D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i")));
i_2194++;
}
}
InvokeC(t_2193, "to", ref _ic[871], ((V)(200D)), NewObj(2).Put("footL", ((V)(0D))).Put("tilt", ((V)(0D))).V);
return t_2193;
return default;
}, 1, "hops", false)).Put("twirl", Fn((V _self2198, int _argc2199, V t_2205, V _a2202, V _a2203, V _a2204, V[] _rest2200) => {
if (_self2198.IsNullish) _self2198 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2205, "to", ref _ic[872], ((V)(160D)), NewObj(1).Put("sq", ((V)(0.1))).V, ((V)("i"))), "to", ref _ic[873], ((V)(600D)), NewObj(4).Put("spin", ((V)(360D))).Put("lift", ((V)(5D))).Put("sq", ((V)((-0.05)))).Put("hap", ((V)(1D))).V, ((V)("io"))), "to", ref _ic[874], ((V)(10D)), NewObj(1).Put("spin", ((V)(0D))).V), "to", ref _ic[875], ((V)(200D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i")));
return t_2205;
return default;
}, 1, "twirl", false)).Put("hopback", Fn((V _self2206, int _argc2207, V t_2213, V _a2210, V _a2211, V _a2212, V[] _rest2208) => {
if (_self2206.IsNullish) _self2206 = GlobalV;
{
double i_2214 = 0;
i_2214 = 5D;
while (true) {
if (!((i_2214 >= 0D))) break;
InvokeC(InvokeC(InvokeC(t_2213, "to", ref _ic[876], ((V)(110D)), NewObj(1).Put("sq", ((V)(0.1))).V, ((V)("i"))), "to", ref _ic[877], ((V)(200D)), NewObj(6).Put("sq", ((V)((-0.06)))).Put("lift", ((V)(6D))).Put("footR", ((V)(3D))).Put("armL", ((V)(90D))).Put("armR", ((V)(90D))).Put("x", ((V)((i_2214 * 0.8)))).V, ((V)("o"))), "to", ref _ic[878], ((V)(180D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.05))).V, ((V)("i")));
i_2214--;
}
}
return InvokeC(t_2213, "back", ref _ic[879], ((V)(300D)));
return default;
}, 1, "hopback", false)).Put("pick", Fn((V _self2216, int _argc2217, V t_2223, V X_2224, V rec_2225, V _a2222, V[] _rest2218) => {
if (_self2216.IsNullish) _self2216 = GlobalV;
InvokeC(t_2223, "to", ref _ic[880], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(10D))), NewObj(4).Put("pitch", ((V)((-0.4)))).Put("ly", ((V)(1D))).Put("sq", ((V)(0.1))).Put("armR", ((V)(12D))).V), ((V)("io")));
Call(push_46, V.Undef, rec_2225, ((V)("pk")), GetC(t_2223, "t", ref _ic[881]));
InvokeC(t_2223, "wait", ref _ic[882], ((V)(200D)));
return InvokeC(t_2223, "back", ref _ic[883], ((V)(400D)));
return default;
}, 3, "pick", false)).V;
TU0_116 = Call(S0_39, V.Undef, NewObj(6).Put("sq", ((V)(0.16))).Put("lift", ((V)((-2.4)))).Put("pitch", ((V)((-0.22)))).Put("ly", ((V)(0.8))).Put("armL", ((V)(60D))).Put("armR", ((V)(60D))).V, Call(both_15, V.Undef, ((V)((-4D))), ((V)(6D))));
TUB_117 = NewObj(3).Put("crawl", Fn((V _self2226, int _argc2227, V t_2233, V _a2230, V _a2231, V _a2232, V[] _rest2228) => {
if (_self2226.IsNullish) _self2226 = GlobalV;
{
double i_2234 = 0;
i_2234 = 0D;
while (true) {
if (!((i_2234 < 6D))) break;
double s_2236 = 0;
s_2236 = (NumTruthy((i_2234 % 2D)) ? (-1D) : 1D);
InvokeC(t_2233, "to", ref _ic[884], ((V)(220D)), NewObj(6).Put("armL", ((V)(((s_2236 > 0D) ? 82D : 46D)))).Put("armR", ((V)(((s_2236 > 0D) ? 46D : 82D)))).Put("footL", ((V)(((s_2236 > 0D) ? 0D : 1.6)))).Put("footR", ((V)(((s_2236 > 0D) ? 1.6 : 0D)))).Put("tilt", ((V)((s_2236 * 3D)))).Put("x", ((V)((s_2236 * 0.5)))).V, ((V)("io")));
i_2234++;
}
}
return InvokeC(t_2233, "back", ref _ic[885], ((V)(260D)));
return default;
}, 1, "crawl", false)).Put("peek", Fn((V _self2237, int _argc2238, V t_2244, V _a2241, V _a2242, V _a2243, V[] _rest2239) => {
if (_self2237.IsNullish) _self2237 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2244, "to", ref _ic[886], ((V)(300D)), NewObj(5).Put("pitch", ((V)(0.12))).Put("ly", ((V)((-0.2)))).Put("sq", ((V)(0.06))).Put("wide", ((V)(0.6))).Put("lx", ((V)((-0.8)))).V, ((V)("io"))), "wait", ref _ic[887], ((V)(400D))), "to", ref _ic[888], ((V)(400D)), NewObj(1).Put("lx", ((V)(0.8))).V, ((V)("io"))), "wait", ref _ic[889], ((V)(300D)));
return InvokeC(t_2244, "back", ref _ic[890], ((V)(300D)));
return default;
}, 1, "peek", false)).Put("pop", Fn((V _self2245, int _argc2246, V t_2252, V X_2253, V _a2250, V _a2251, V[] _rest2247) => {
if (_self2245.IsNullish) _self2245 = GlobalV;
InvokeC(t_2252, "to", ref _ic[891], ((V)(200D)), NewObj(2).Put("sq", ((V)(0.2))).Put("lift", ((V)((-3D)))).V, ((V)("i")));
Call(cheer_47, V.Undef, t_2252, X_2253, NewObj(2).Put("pitch", ((V)(0.06))).Put("ly", ((V)(0D))).V);
return t_2252;
return default;
}, 2, "pop", false)).V;
FRB_118 = NewObj(2).Put("throw", Fn((V _self2254, int _argc2255, V t_2261, V X_2262, V rec_2263, V _a2260, V[] _rest2256) => {
if (_self2254.IsNullish) _self2254 = GlobalV;
InvokeC(InvokeC(t_2261, "to", ref _ic[892], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(0D))), NewObj(4).Put("armR", ((V)(30D))).Put("turn", ((V)((-0.2)))).Put("lean", ((V)((-0.4)))).Put("lx", ((V)(0.6))).V), ((V)("io"))), "to", ref _ic[893], ((V)(160D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-4D)))), NewObj(4).Put("armR", ((V)(96D))).Put("turn", ((V)(0.2))).Put("lean", ((V)(0.8))).Put("open", ((V)(0.3))).V), ((V)("o")));
Call(push_46, V.Undef, rec_2263, ((V)("th")), GetC(t_2261, "t", ref _ic[894]));
InvokeC(InvokeC(t_2261, "to", ref _ic[895], ((V)(400D)), NewObj(4).Put("turn", ((V)(0D))).Put("lean", ((V)(0.2))).Put("lx", ((V)(0.9))).Put("ly", ((V)((-0.3)))).V, ((V)("io"))), "to", ref _ic[896], ((V)(600D)), NewObj(2).Put("lx", ((V)((-0.2)))).Put("ly", ((V)((-0.6)))).V, ((V)("io")));
return t_2261;
return default;
}, 3, "throw", false)).Put("catch", Fn((V _self2264, int _argc2265, V t_2271, V X_2272, V rec_2273, V _a2270, V[] _rest2266) => {
if (_self2264.IsNullish) _self2264 = GlobalV;
InvokeC(InvokeC(t_2271, "to", ref _ic[897], ((V)(200D)), NewObj(2).Put("sq", ((V)(0.12))).Put("lift", ((V)((-1D)))).V, ((V)("i"))), "to", ref _ic[898], ((V)(240D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-14D)))), NewObj(6).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).Put("lift", ((V)(10D))).Put("sq", ((V)((-0.08)))).Put("wide", ((V)(0.6))).Put("open", ((V)(0.5))).V), ((V)("o")));
Call(push_46, V.Undef, rec_2273, ((V)("ca")), GetC(t_2271, "t", ref _ic[899]));
InvokeC(InvokeC(t_2271, "to", ref _ic[901], ((V)(260D)), NewObj(2).Put("lift", ((V)(0D))).Put("sq", ((V)(0.08))).V, ((V)("i"))), "to", ref _ic[902], ((V)(200D)), Call(o_21, V.Undef, NewObj(4).Put("sq", ((V)(0D))).Put("sqz", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, GetC(X_2272, "cheer", ref _ic[900])), ((V)("o")));
return InvokeC(t_2271, "back", ref _ic[903], ((V)(360D)));
return default;
}, 3, "catch", false)).V;
CX_120 = NewObj(0).V;
Call(cBuild_121, V.Undef, V.Null, NewObj(0).V);
Object_assign(H_9, NewObj(3).Put("cBuild", cBuild_121).Put("CX", CX_120).Put("ST0", ST0_38).V);
return default;
}, 1, "", false));
        }
    }
}
