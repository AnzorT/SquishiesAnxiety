// movie-t5.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movie_t5_js
    {

        // so (movie-t5.js:268), called directly
        static double H961(double a_957, double n_958, double u_959) { return (((a_957 + 4D) + (n_958 * 8D)) + u_959); }
        // wrapR (movie-t5.js:10), called directly
        static double H1263(double a_1119) { return ((((a_1119 % 360D) + 540D) % 360D) - 180D); }
        static readonly IC[] _ic = new IC[387];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V SM_8 = default;
V K_9 = default;
V D_10 = default;
V P_11 = default;
V E_12 = default;
V kf_13 = default;
V win_14 = default;
V put_15 = default;
V show_16 = default;
V actor_17 = default;
V pose_18 = default;
V go_19 = default;
V dance_20 = default;
V bub_21 = default;
V lines_22 = default;
V parts_23 = default;
V glow_24 = default;
V film_25 = default;
V snd_26 = default;
V rnd_27 = default;
V cl_28 = default;
V lerp_29 = default;
V stars_30 = default;
V el_31 = default;
V art_32 = default;
V SPIN_33 = default;
double B_34 = 0;
double FY_35 = 0;
double W_36 = 0;
V CH_37 = default;
V seg_38 = default;
V arc_39 = default;
V land_40 = default;
V wrapR_41 = default;
V tw_42 = default;
V bp_43 = default;
V FLAME_44 = default;
V PUFF_45 = default;
V SMOKE_46 = default;
V DROP_47 = default;
V BUB_48 = default;
V RING_49 = default;
V FX_50 = default;
V spray_51 = default;
V sliced_52 = default;
V posA_53 = default;
V toastOf_54 = default;
V tf_55 = default;
double PL_56 = 0;
V SIG_57 = default;
V popPose_58 = default;
V popGlint_59 = default;
V stage_60 = default;
V lyr_61 = default;
V banner_62 = default;
V wash_63 = default;
V beatW_64 = default;
V verse_65 = default;
V guests_66 = default;
V andList_67 = default;
V mk_68 = default;
V POPS_69 = default;
V score_70 = default;
if (_self1.IsNullish) _self1 = GlobalV;
FX_50 = Fn((V _self71, int _argc72, V p_78, V defs_79, V _a76, V _a77, V[] _rest73) => {
V U_80 = default;
V S_81 = default;
V ON_82 = default;
V CHo_83 = default;
V ps_84 = default;
if (_self71.IsNullish) _self71 = GlobalV;
U_80 = ((V)(0D));
S_81 = V.Null;
ON_82 = (false ? V.True : V.False);
CHo_83 = (false ? V.True : V.False);
ps_84 = InvokeC(defs_79, "map", ref _ic[0], Fn((V _arrowThis100, int _argc85, V _a87, V _a88, V _a89, V _a90, V[] _rest86) => {
V n_93 = default;
V css_95 = default;
V html_97 = default;
V f_99 = default;
{ V _t91 = ListOf(_a87);
{ V _t92 = GetIdx(_t91, 0D);
n_93 = _t92; }
{ V _t94 = GetIdx(_t91, 1D);
css_95 = _t94; }
{ V _t96 = GetIdx(_t91, 2D);
html_97 = _t96; }
{ V _t98 = GetIdx(_t91, 3D);
f_99 = _t98; }
}
return Call(parts_23, V.Undef, p_78, n_93, css_95, html_97, Fn((V _arrowThis108, int _argc101, V i_107, V _a104, V _a105, V _a106, V[] _rest102) => {
return (Truthy(ON_82) ? Call(f_99, V.Undef, i_107, U_80, S_81, CHo_83) : V.Null);
}, 1, "", true));
}, 1, "", true));
return Fn((V _arrowThis119, int _argc109, V u_115, V s_116, V on_117, V ch_118, V[] _rest110) => {
U_80 = u_115;
S_81 = s_116;
ON_82 = (!(!(Truthy((on_117 is var _t120 && !Truthy(_t120) ? _t120 : s_116)))) ? V.True : V.False);
CHo_83 = (!(!(Truthy(ch_118))) ? V.True : V.False);
InvokeC(ps_84, "forEach", ref _ic[1], Fn((V _arrowThis128, int _argc121, V q_127, V _a124, V _a125, V _a126, V[] _rest122) => {
return Call(q_127, V.Undef, u_115);
}, 1, "", true));
return default;
}, 4, "", true);
return default;
}, 2, "FX", false);
sliced_52 = Fn((V _self129, int _argc130, V p_136, V k_137, V w_138, V cuts_139, V[] _rest131) => {
V sd_140 = default;
V n_141 = default;
if (_self129.IsNullish) _self129 = GlobalV;
sd_140 = Call(D_10, V.Undef, p_136, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").N((ToNum(w_138) * 0.72)).S("px;height:").N((ToNum(w_138) * 0.12)).S("px;border-radius:50%;background:rgba(10,8,30,0.3);display:none;").End())));
n_141 = Call(D_10, V.Undef, p_136, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").V(w_138).S("px;height:").V(w_138).S("px;transform-origin:50% 94%;display:none;").End())));
Set(n_141, "_k", k_137);
Set(n_141, "_w", w_138);
Set(n_141, "_v", ((V)("")));
Set(n_141, "_sd", sd_140);
Set(n_141, "_sl", InvokeC(InvokeC(cuts_139, "slice", ref _ic[6], ((V)(1D))), "map", ref _ic[7], Fn((V _arrowThis150, int _argc142, V c_148, V j_149, V _a146, V _a147, V[] _rest143) => {
V a_151 = default;
V b_152 = default;
V im_153 = default;
a_151 = GetK(cuts_139, j_149);
b_152 = Call(D_10, V.Undef, n_141, ((V)(JsStrBuf.Begin().S("left:0;top:").V(InvokeC(((V)((ToNum(a_151) * ToNum(w_138)))), "toFixed", ref _ic[2], ((V)(2D)))).S("px;width:").V(w_138).S("px;height:").V(InvokeC(((V)((((ToNum(c_148) - ToNum(a_151)) * ToNum(w_138)) + 0.6))), "toFixed", ref _ic[3], ((V)(2D)))).S("px;overflow:hidden;z-index:").N((ToNum(GetC(cuts_139, "length", ref _ic[4])) - ToNum(j_149))).S(";").End())));
im_153 = Call(el_31, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:").V(InvokeC(((V)(((-ToNum(a_151)) * ToNum(w_138)))), "toFixed", ref _ic[5], ((V)(2D)))).S("px;width:").V(w_138).S("px;height:").V(w_138).S("px;").End())), b_152);
Set(im_153, "alt", ((V)("")));
Set(im_153, "draggable", (false ? V.True : V.False));
return NewObj(2).Put("b", b_152).Put("im", im_153).V;
return default;
}, 2, "", true)));
InvokeC(SPIN_33, "forEach", ref _ic[8], Fn((V _arrowThis161, int _argc154, V v_160, V _a157, V _a158, V _a159, V[] _rest155) => {
V i_162 = default;
i_162 = New(G("Image"));
Set(i_162, "src", Call(art_32, V.Undef, k_137, v_160));
return default;
}, 1, "", true));
return n_141;
return default;
}, 4, "sliced", false);
posA_53 = Fn((V _self163, int _argc164, V n_170, V s_171, V _a168, V _a169, V[] _rest165) => {
if (_self163.IsNullish) _self163 = GlobalV;
if (Truthy((GetC(n_170, "_sl", ref _ic[9]) is var _t172 && !Truthy(_t172) ? _t172 : s_171))) {
V v_173 = default;
V o_174 = default;
v_173 = (GetC(s_171, "v", ref _ic[10]) is var _t175 && Truthy(_t175) ? _t175 : ((V)("front")));
if (!SEq(GetC(n_170, "_sv", ref _ic[11]), v_173)) {
Set(n_170, "_sv", v_173);
InvokeC(GetC(n_170, "_sl", ref _ic[14]), "forEach", ref _ic[15], Fn((V _arrowThis183, int _argc176, V q_182, V _a179, V _a180, V _a181, V[] _rest177) => {
Set(GetC(q_182, "im", ref _ic[13]), "src", Call(art_32, V.Undef, GetC(n_170, "_k", ref _ic[12]), v_173));
return default;
}, 1, "", true));
}
o_174 = (GetC(s_171, "sl", ref _ic[16]) is var _t184 && Truthy(_t184) ? _t184 : Arr());
InvokeC(GetC(n_170, "_sl", ref _ic[21]), "forEach", ref _ic[22], Fn((V _arrowThis193, int _argc185, V q_191, V j_192, V _a189, V _a190, V[] _rest186) => {
V d_194 = default;
d_194 = (GetK(o_174, j_192) is var _t195 && Truthy(_t195) ? _t195 : Arr(((V)(0D)), ((V)(0D))));
Set(GetC(GetC(q_191, "b", ref _ic[19]), "style", ref _ic[20]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(GetIdx(d_194, 0D), "toFixed", ref _ic[17], ((V)(1D)))).S("px,").V(InvokeC(GetIdx(d_194, 1D), "toFixed", ref _ic[18], ((V)(1D)))).S("px)").End())));
return default;
}, 2, "", true));
}
Call(pose_18, V.Undef, n_170, s_171);
return default;
}, 2, "posA", false);
popPose_58 = Fn((V _self196, int _argc197, V p_203, V X_204, V _a201, V _a202, V[] _rest198) => {
V q_205 = default;
if (_self196.IsNullish) _self196 = GlobalV;
if (LtN(p_203, 0.15)) {
V e_206 = default;
e_206 = Call(seg_38, V.Undef, p_203, ((V)(0D)), ((V)(0.15)));
return NewObj(5).Put("x", X_204).Put("y", ((V)(FY_35))).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.12 * ToNum(e_206)))))).Put("sy", ((V)((1D - (0.16 * ToNum(e_206)))))).V;
}
if (LtN(p_203, 0.5)) {
V e_207 = default;
e_207 = InvokeC(E_12, "in", ref _ic[23], Call(seg_38, V.Undef, p_203, ((V)(0.15)), ((V)(0.5))));
return NewObj(7).Put("x", Add(X_204, ((V)((((160D - ToNum(X_204)) * 0.2) * ToNum(e_207)))))).Put("y", ((V)((FY_35 - (150D * ToNum(e_207)))))).Put("gy", ((V)(FY_35))).Put("v", ((V)("front"))).Put("k", ((V)((1D + (1.8 * ToNum(e_207)))))).Put("sx", ((V)(0.94))).Put("sy", ((V)(1.08))).V;
}
if (LtN(p_203, 2D)) {
return V.Null;
}
if (LtN(p_203, 2.4)) {
V e_208 = default;
e_208 = InvokeC(E_12, "in", ref _ic[24], Call(seg_38, V.Undef, p_203, ((V)(2D)), ((V)(2.4))));
return NewObj(7).Put("x", X_204).Put("y", Call(lerp_29, V.Undef, ((V)((-20D))), ((V)(FY_35)), e_208)).Put("gy", ((V)(FY_35))).Put("v", ((V)("front"))).Put("k", ((V)((1.6 - (0.6 * ToNum(e_208)))))).Put("sx", ((V)(0.95))).Put("sy", ((V)(1.06))).V;
}
q_205 = Call(land_40, V.Undef, p_203, ((V)(2.4)));
return NewObj(5).Put("x", X_204).Put("y", ((V)(FY_35))).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.16 * ToNum(q_205)))))).Put("sy", ((V)((1D - (0.2 * ToNum(q_205)))))).V;
return default;
}, 2, "popPose", false);
stage_60 = Fn((V _self209, int _argc210, V L_216, V back_217, V _a214, V _a215, V[] _rest211) => {
V bd_218 = default;
V fl_219 = default;
V fo_220 = default;
V act_221 = default;
V cones_222 = default;
V dark_223 = default;
V cur_224 = default;
V val_225 = default;
V cap_226 = default;
V ct_227 = default;
if (_self209.IsNullish) _self209 = GlobalV;
bd_218 = Call(D_10, V.Undef, L_216, ((V)("inset:0;")));
if (Truthy(back_217)) {
Call(back_217, V.Undef, bd_218);
}
fl_219 = Call(D_10, V.Undef, L_216, ((V)("left:0;top:136px;width:320px;height:44px;background:repeating-linear-gradient(90deg,#8a5a3a 0 26px,#7a4e32 26px 28px);")));
Call(D_10, V.Undef, fl_219, ((V)("left:0;top:0;width:320px;height:4px;background:#c8905a;")));
fo_220 = Array_from(NewObj(1).Put("length", ((V)(9D))).V, Fn((V _arrowThis236, int _argc228, V __234, V i_235, V _a232, V _a233, V[] _rest229) => {
return Call(D_10, V.Undef, L_216, ((V)(JsStrBuf.Begin().S("left:").N((14D + (ToNum(i_235) * 36D))).S("px;top:172px;width:12px;height:6px;border-radius:6px 6px 0 0;background:#ffe9a0;box-shadow:0 0 8px 3px rgba(255,220,140,0.7);").End())));
}, 2, "", true));
act_221 = Call(D_10, V.Undef, L_216, ((V)("inset:0;")));
cones_222 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[25], Fn((V _arrowThis244, int _argc237, V i_243, V _a240, V _a241, V _a242, V[] _rest238) => {
return Call(D_10, V.Undef, L_216, ((V)("left:0;top:-10px;width:90px;height:190px;transform-origin:50% 0;clip-path:polygon(44% 0,56% 0,100% 100%,0 100%);background:linear-gradient(rgba(255,250,220,0.5),rgba(255,250,220,0.08));mix-blend-mode:screen;pointer-events:none;")));
}, 1, "", true));
dark_223 = Call(D_10, V.Undef, L_216, ((V)("inset:0;pointer-events:none;")));
cur_224 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[26], Fn((V _arrowThis252, int _argc245, V i_251, V _a248, V _a249, V _a250, V[] _rest246) => {
return Call(D_10, V.Undef, L_216, ((V)(JsStrBuf.Begin().S("top:0;width:170px;height:180px;").S((Truthy(i_251) ? "right:0;" : "left:0;")).S("background:repeating-linear-gradient(90deg,#a0182a 0 12px,#c8283a 12px 20px,#a0182a 20px 26px);box-shadow:inset ").S((Truthy(i_251) ? "6px" : "-6px")).S(" 0 10px rgba(0,0,0,0.4);z-index:50;").End())));
}, 1, "", true));
val_225 = Call(D_10, V.Undef, L_216, ((V)("left:-10px;top:0;width:340px;height:18px;background:repeating-radial-gradient(circle at 10px 0,#c8283a 0 9px,#a0182a 9px 10px) 0 0/20px 18px;z-index:51;box-shadow:0 3px 4px rgba(0,0,0,0.4);")));
cap_226 = Call(D_10, V.Undef, L_216, ((V)("left:0;bottom:8px;width:320px;text-align:center;font-weight:700;font-size:13px;line-height:1.1;z-index:60;padding:0 10px;box-sizing:border-box;-webkit-text-stroke:3px #2a0f4f;paint-order:stroke fill;color:#fff;")), ((V)("")));
ct_227 = ((V)(""));
return NewObj(3).Put("act", act_221).Put("bd", bd_218).Put("upd", Fn((V _self253, int _argc254, V t_260, V _a257, V _a258, V _a259, V[] _rest255) => {
V c_263 = default;
V sp_264 = default;
V dk_265 = default;
V ds_266 = default;
V tx_267 = default;
V q_262 = default;
if (_self253.IsNullish) _self253 = GlobalV;
{ V _t261 = _a257; if (_t261.IsUndef) _t261 = NewObj(0).V;
q_262 = _t261; }
c_263 = (GetC(q_262, "cur", ref _ic[27]) is var _t268 && !_t268.IsNullish ? _t268 : ((V)(1D)));
Set(GetC(GetIdx(cur_224, 0D), "style", ref _ic[30]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)(((-ToNum(c_263)) * 165D))), "toFixed", ref _ic[28], ((V)(1D)))).S("px) scaleX(").V(InvokeC(((V)((1D - (ToNum(c_263) * 0.35)))), "toFixed", ref _ic[29], ((V)(3D)))).S(")").End())));
Set(GetC(GetIdx(cur_224, 1D), "style", ref _ic[33]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)((ToNum(c_263) * 165D))), "toFixed", ref _ic[31], ((V)(1D)))).S("px) scaleX(").V(InvokeC(((V)((1D - (ToNum(c_263) * 0.35)))), "toFixed", ref _ic[32], ((V)(3D)))).S(")").End())));
Set(GetC(GetIdx(cur_224, 0D), "style", ref _ic[34]), "transformOrigin", ((V)("0 0")));
Set(GetC(GetIdx(cur_224, 1D), "style", ref _ic[35]), "transformOrigin", ((V)("100% 0")));
InvokeC(fo_220, "forEach", ref _ic[38], Fn((V _arrowThis277, int _argc269, V f_275, V i_276, V _a273, V _a274, V[] _rest270) => {
Set(GetC(f_275, "style", ref _ic[37]), "opacity", InvokeC(((V)((0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_260) * 2D))), i_276)))))))), "toFixed", ref _ic[36], ((V)(2D))));
return default;
}, 2, "", true));
sp_264 = (GetC(q_262, "sp", ref _ic[39]) is var _t278 && Truthy(_t278) ? _t278 : Arr());
InvokeC(cones_222, "forEach", ref _ic[45], Fn((V _arrowThis287, int _argc279, V n_285, V i_286, V _a283, V _a284, V[] _rest280) => {
V s_288 = default;
s_288 = GetK(sp_264, i_286);
if (!(Truthy(s_288))) {
Call(show_16, V.Undef, n_285, (false ? V.True : V.False));
return default;
}
Call(show_16, V.Undef, n_285, (true ? V.True : V.False));
Set(GetC(n_285, "style", ref _ic[42]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)((ToNum(GetIdx(s_288, 0D)) - 45D))), "toFixed", ref _ic[40], ((V)(1D)))).S("px) rotate(").V(InvokeC((GetIdx(s_288, 1D) is var _t289 && Truthy(_t289) ? _t289 : ((V)(0D))), "toFixed", ref _ic[41], ((V)(1D)))).S("deg)").End())));
Set(GetC(n_285, "style", ref _ic[44]), "opacity", InvokeC((GetIdx(s_288, 2D) is var _t290 && !_t290.IsNullish ? _t290 : ((V)(1D))), "toFixed", ref _ic[43], ((V)(2D))));
return default;
}, 2, "", true));
dk_265 = (GetC(q_262, "dark", ref _ic[46]) is var _t291 && Truthy(_t291) ? _t291 : ((V)(0D)));
ds_266 = GetC(q_262, "ds", ref _ic[47]);
Set(GetC(dark_223, "style", ref _ic[48]), "background", ((V)((Truthy(ds_266) ? JsStrBuf.Begin().S("radial-gradient(ellipse 60px 80px at ").V(GetIdx(ds_266, 0D)).S("px ").V(GetIdx(ds_266, 1D)).S("px, rgba(8,4,20,0) 60%, rgba(8,4,20,").V(dk_265).S(") 100%)").End() : JsStrBuf.Begin().S("rgba(8,4,20,").V(dk_265).S(")").End()))));
tx_267 = (Truthy(GetC(q_262, "cap", ref _ic[50])) ? GetIdx(GetC(q_262, "cap", ref _ic[49]), 0D) : ((V)("")));
if (!SEq(tx_267, ct_227)) {
ct_227 = tx_267;
Set(cap_226, "textContent", tx_267);
}
Set(GetC(cap_226, "style", ref _ic[54]), "opacity", (Truthy(GetC(q_262, "cap", ref _ic[53])) ? InvokeC(GetIdx(GetC(q_262, "cap", ref _ic[51]), 1D), "toFixed", ref _ic[52], ((V)(3D))) : ((V)("0"))));
if (Truthy(GetC(q_262, "cap", ref _ic[55]))) {
Set(GetC(cap_226, "style", ref _ic[57]), "color", (GetIdx(GetC(q_262, "cap", ref _ic[56]), 2D) is var _t292 && Truthy(_t292) ? _t292 : ((V)("#fff"))));
}
return default;
}, 2, "upd", false)).V;
return default;
}, 2, "stage", false);
verse_65 = Fn((V _self293, int _argc294, V o_300, V _a297, V _a298, V _a299, V[] _rest295) => {
if (_self293.IsNullish) _self293 = GlobalV;
return NewObj(5).Put("a", GetC(o_300, "a", ref _ic[58])).Put("b", Add(GetC(o_300, "a", ref _ic[59]), ((V)(50D)))).Put("rgb", GetC(o_300, "rgb", ref _ic[60])).Put("lit", Fn((V _arrowThis308, int _argc301, V t_307, V _a304, V _a305, V _a306, V[] _rest302) => {
return ((V)((0.85 + (0.15 * FdLibm.Exp(((-((ToNum(t_307) / B_34) % 1D)) * 5D))))));
}, 1, "lit", true)).Put("mk", Fn((V _self309, int _argc310, V L_316, V _a313, V _a314, V _a315, V[] _rest311) => {
V S_317 = default;
V ns_318 = default;
V fxs_319 = default;
V bn_320 = default;
V nm_321 = default;
V wa_322 = default;
V pg_323 = default;
V fx_324 = default;
V X3_325 = default;
if (_self309.IsNullish) _self309 = GlobalV;
S_317 = Call(stage_60, V.Undef, L_316, GetC(o_300, "back", ref _ic[61]));
ns_318 = InvokeC(GetC(o_300, "who", ref _ic[66]), "map", ref _ic[67], Fn((V _arrowThis333, int _argc326, V w_332, V _a329, V _a330, V _a331, V[] _rest327) => {
return (Truthy(GetC(GetK(SIG_57, GetIdx(w_332, 0D)), "sl", ref _ic[65])) ? Call(sliced_52, V.Undef, GetC(S_317, "act", ref _ic[62]), GetIdx(w_332, 0D), ((V)(W_36)), GetC(GetK(SIG_57, GetIdx(w_332, 0D)), "sl", ref _ic[63])) : Call(actor_17, V.Undef, GetC(S_317, "act", ref _ic[64]), GetIdx(w_332, 0D), ((V)(W_36))));
}, 1, "", true));
fxs_319 = InvokeC(GetC(o_300, "who", ref _ic[71]), "map", ref _ic[72], Fn((V _arrowThis341, int _argc334, V w_340, V _a337, V _a338, V _a339, V[] _rest335) => {
return (Truthy(GetC(GetK(SIG_57, GetIdx(w_340, 0D)), "fx", ref _ic[70])) ? InvokeC(GetK(SIG_57, GetIdx(w_340, 0D)), "fx", ref _ic[69], GetC(S_317, "act", ref _ic[68])) : V.Null);
}, 1, "", true));
bn_320 = Call(banner_62, V.Undef, L_316, GetC(o_300, "title", ref _ic[73]), GetC(o_300, "c1", ref _ic[74]), GetC(o_300, "c2", ref _ic[75]));
nm_321 = Call(D_10, V.Undef, L_316, ((V)("left:0;top:22px;width:320px;text-align:center;z-index:40;display:none;font-weight:700;-webkit-text-stroke:3px #2a0f4f;paint-order:stroke fill;color:#fff;")), ((V)("")));
wa_322 = Call(wash_63, V.Undef, L_316, GetC(o_300, "c2", ref _ic[76]));
pg_323 = Call(glow_24, V.Undef, L_316, ((V)("rgba(170,245,255,0.95)")), ((V)(26D)), ((V)("z-index:46;")));
fx_324 = (Truthy(GetC(o_300, "fx", ref _ic[79])) ? InvokeC(o_300, "fx", ref _ic[78], GetC(S_317, "act", ref _ic[77])) : V.Null);
X3_325 = Arr(((V)(74D)), ((V)(160D)), ((V)(246D)));
return Fn((V _arrowThis349, int _argc342, V t_348, V _a345, V _a346, V _a347, V[] _rest343) => {
double sol_350 = 0;
V gr_351 = default;
double shk_352 = 0;
double sw_353 = 0;
sol_350 = ((GeN(t_348, 4D) && LtN(t_348, 28D)) ? System.Math.Floor(((ToNum(t_348) - 4D) / 8D)) : (-1D));
gr_351 = (GeN(t_348, 28D) ? V.True : V.False);
shk_352 = 0D;
Call(put_15, V.Undef, bn_320, ((V)(160D)), ((V)(40D)), ((V)((ToNum(Call(P_11, V.Undef, t_348, ((V)(0.2)), ((V)(0.8)), GetC(E_12, "back", ref _ic[80]))) * (1D + (0.04 * FdLibm.Sin((ToNum(t_348) * 6D))))))), ((V)(0D)), ((V)((LtN(t_348, 4D) ? (1D - ToNum(Call(P_11, V.Undef, t_348, ((V)(3.4)), ((V)(4D))))) : 0D))));
if ((sol_350 >= 0D)) {
V w_354 = default;
double u_355 = 0;
w_354 = GetIdx(GetC(o_300, "who", ref _ic[81]), sol_350);
u_355 = ((ToNum(t_348) - 4D) - (sol_350 * 8D));
Set(nm_321, "innerHTML", ((V)(JsStrBuf.Begin().S("<div style=\"font-size:20px;\">").V(GetIdx(w_354, 1D)).S("</div><div style=\"font-size:11px;color:").V(GetC(o_300, "c1", ref _ic[82])).S(";\">").V(GetIdx(w_354, 2D)).S("</div>").End())));
Call(put_15, V.Undef, nm_321, ((V)(160D)), (GetC(GetK(SIG_57, GetIdx(w_354, 0D)), "nmY", ref _ic[83]) is var _t356 && Truthy(_t356) ? _t356 : ((V)(36D))), ((V)(1D)), ((V)(0D)), ((V)((ToNum(Call(win_14, V.Undef, t_348, ((V)((4D + (sol_350 * 8D)))), ((V)((12D + (sol_350 * 8D)))), ((V)(0.3)))) * ((u_355 < 3.4) ? 1D : (1D - ToNum(Call(P_11, V.Undef, ((V)(u_355)), ((V)(3.4)), ((V)(4D))))))))));
} else {
Call(show_16, V.Undef, nm_321, (false ? V.True : V.False));
}
InvokeC(ns_318, "forEach", ref _ic[93], Fn((V _arrowThis365, int _argc357, V n_363, V i_364, V _a361, V _a362, V[] _rest358) => {
V w_366 = default;
V sg_367 = default;
V X_368 = default;
V s_369 = default;
double u_370 = 0;
V ch_371 = default;
w_366 = GetK(GetC(o_300, "who", ref _ic[84]), i_364);
sg_367 = GetK(SIG_57, GetIdx(w_366, 0D));
X_368 = GetK(X3_325, i_364);
s_369 = V.Undef;
u_370 = (-1D);
ch_371 = (false ? V.True : V.False);
if (LtN(t_348, 3D)) {
s_369 = (Call(go_19, V.Undef, t_348, Arr(Arr(((V)(0D)), ((V)((SEqN(i_364, 0D) ? (-40D) : (SEqN(i_364, 2D) ? 360D : 160D)))), ((V)((SEqN(i_364, 1D) ? 210D : FY_35)))), Arr(((V)((1.6 + (ToNum(i_364) * 0.3)))), X_368, ((V)(FY_35)))), NewObj(3).Put("y", ((V)(FY_35))).Put("f", ((V)("front"))).Put("ph", i_364).V) is var _t372 && Truthy(_t372) ? _t372 : NewObj(3).Put("x", X_368).Put("y", ((V)(FY_35))).Put("v", ((V)("front"))).V);
} else {
if (LtN(t_348, 4D)) {
s_369 = Call(dance_20, V.Undef, t_348, X_368, ((V)(FY_35)), ((V)("bounce")), ((V)(B_34)), ((V)((ToNum(i_364) * 0.3))));
} else {
if (SEqN(i_364, sol_350)) {
double m_373 = 0;
u_370 = ((ToNum(t_348) - 4D) - (sol_350 * 8D));
m_373 = (ToNum(Call(P_11, V.Undef, ((V)(u_370)), ((V)(0D)), ((V)(0.8)))) * (1D - ToNum(Call(P_11, V.Undef, ((V)(u_370)), ((V)(7.2)), ((V)(8D))))));
s_369 = InvokeC(sg_367, "m", ref _ic[85], ((V)(u_370)), Call(lerp_29, V.Undef, X_368, ((V)(160D)), ((V)(m_373))), ((V)(FY_35)), (false ? V.True : V.False));
Set(s_369, "k", ((V)((ToNum((GetC(s_369, "k", ref _ic[86]) is var _t374 && Truthy(_t374) ? _t374 : ((V)(1D)))) * (1D + (0.25 * m_373))))));
} else {
if ((sol_350 >= 0D)) {
V sl_375 = default;
double uu_376 = 0;
double m_377 = 0;
sl_375 = InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "filter", ref _ic[87], Fn((V _arrowThis385, int _argc378, V j_384, V _a381, V _a382, V _a383, V[] _rest379) => {
return (!SEqN(j_384, sol_350) ? V.True : V.False);
}, 1, "", true)), "indexOf", ref _ic[88], i_364);
uu_376 = ((ToNum(t_348) - 4D) - (sol_350 * 8D));
m_377 = (ToNum(Call(P_11, V.Undef, ((V)(uu_376)), ((V)(0D)), ((V)(0.8)))) * (1D - ToNum(Call(P_11, V.Undef, ((V)(uu_376)), ((V)(7.2)), ((V)(8D))))));
s_369 = Call(dance_20, V.Undef, t_348, Call(lerp_29, V.Undef, X_368, ((V)((Truthy(sl_375) ? 268D : 52D))), ((V)(m_377))), ((V)(FY_35)), ((V)("sway")), ((V)(B_34)), i_364);
Set(s_369, "k", ((V)(0.85)));
} else {
double pu_386 = 0;
pu_386 = (ToNum(t_348) - 28D);
if ((SEq(i_364, GetC(o_300, "pop", ref _ic[89])) && (pu_386 < 2.8))) {
s_369 = Call(popPose_58, V.Undef, ((V)(pu_386)), X_368);
Call(popGlint_59, V.Undef, pg_323, ((V)(pu_386)), Add(X_368, ((V)(((160D - ToNum(X_368)) * 0.2)))));
} else {
u_370 = (pu_386 % 8D);
ch_371 = (true ? V.True : V.False);
s_369 = InvokeC(sg_367, "m", ref _ic[90], ((V)(u_370)), X_368, ((V)(FY_35)), (true ? V.True : V.False));
}
}
}
}
}
Call(posA_53, V.Undef, n_363, s_369);
if (Truthy(GetK(fxs_319, i_364))) {
InvokeK(fxs_319, i_364, ((V)(u_370)), s_369, ((u_370 >= 0D) ? V.True : V.False), ch_371);
}
if (Truthy((s_369 is var _t387 && !Truthy(_t387) ? _t387 : GetC(s_369, "shk", ref _ic[91])))) {
shk_352 = Max(shk_352, ToNum(GetC(s_369, "shk", ref _ic[92])));
}
return default;
}, 2, "", true));
if (!(Truthy((gr_351 is var _t388 && !Truthy(_t388) ? _t388 : (((ToNum(t_348) - 28D) < 2.8) ? V.True : V.False))))) {
Call(show_16, V.Undef, pg_323, (false ? V.True : V.False));
}
if (Truthy(fx_324)) {
Call(fx_324, V.Undef, t_348, ((V)(sol_350)));
}
Set(GetC(wa_322, "style", ref _ic[95]), "opacity", InvokeC(((V)(((Truthy(gr_351) ? 0.34 : 0.14) * ToNum(Call(beatW_64, V.Undef, t_348))))), "toFixed", ref _ic[94], ((V)(3D))));
Set(GetC(L_316, "style", ref _ic[98]), "transform", ((V)(((shk_352 > 0.05) ? JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_348) * 90D)) * shk_352))), "toFixed", ref _ic[96], ((V)(1D)))).S("px,").V(InvokeC(((V)(((FdLibm.Cos((ToNum(t_348) * 77D)) * shk_352) * 0.6))), "toFixed", ref _ic[97], ((V)(1D)))).S("px)").End() : ""))));
sw_353 = (FdLibm.Sin((ToNum(t_348) * 1.3)) * 18D);
InvokeC(S_317, "upd", ref _ic[100], t_348, NewObj(4).Put("sp", ((sol_350 >= 0D) ? Arr(Arr(((V)(160D)), ((V)(0D)), ((V)(1D)))) : Arr(Arr(((V)(74D)), ((V)(sw_353)), ((V)(0.8))), Arr(((V)(160D)), ((V)(((-sw_353) * 0.6))), ((V)(0.8))), Arr(((V)(246D)), ((V)((-sw_353))), ((V)(0.8)))))).Put("dark", ((V)(((sol_350 >= 0D) ? 0.35 : 0.1)))).Put("ds", ((sol_350 >= 0D) ? Arr(((V)(160D)), ((V)(120D))) : V.Null)).Put("cap", Call(lyr_61, V.Undef, t_348, GetC(o_300, "lyr", ref _ic[99]))).V);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V;
return default;
}, 1, "verse", false);
mk_68 = Fn((V _self389, int _argc390, V _a392, V _a393, V _a394, V _a395, V[] _rest391) => {
V S_396 = default;
V BK_397 = default;
V FR_398 = default;
if (_self389.IsNullish) _self389 = GlobalV;
S_396 = Arr();
InvokeC(S_396, "push", ref _ic[108], NewObj(5).Put("a", ((V)(0D))).Put("b", ((V)(30D))).Put("rgb", ((V)("255,220,170"))).Put("lit", Fn((V _arrowThis406, int _argc399, V t_405, V _a402, V _a403, V _a404, V[] _rest400) => {
return ((V)((0.5 + (0.4 * ToNum(Call(P_11, V.Undef, t_405, ((V)(2D)), ((V)(5D))))))));
}, 1, "lit", true)).Put("mk", Fn((V _self407, int _argc408, V L_414, V _a411, V _a412, V _a413, V[] _rest409) => {
V St_415 = default;
V mi_416 = default;
V sp_417 = default;
V ti_418 = default;
if (_self407.IsNullish) _self407 = GlobalV;
St_415 = Call(stage_60, V.Undef, L_414, Fn((V _arrowThis426, int _argc419, V bd_425, V _a422, V _a423, V _a424, V[] _rest420) => {
return Call(D_10, V.Undef, bd_425, ((V)("inset:0;background:radial-gradient(ellipse at 50% 30%,#5a2a8a,#1a0a3a 75%);")));
}, 1, "", true));
mi_416 = Call(actor_17, V.Undef, GetC(St_415, "act", ref _ic[101]), ((V)("mittens")), ((V)((W_36 + 8D))));
sp_417 = Call(bub_21, V.Undef, L_414);
ti_418 = Call(D_10, V.Undef, L_414, ((V)("left:0;top:46px;width:320px;text-align:center;font-weight:700;z-index:55;-webkit-text-stroke:4px #2a0f4f;paint-order:stroke fill;color:#ffd66b;")), ((V)("<div style=\"font-size:30px;\">SQUISH SQUAD</div><div style=\"font-size:15px;color:#fff;\">THE MUSICAL</div>")));
return Fn((V _arrowThis434, int _argc427, V t_433, V _a430, V _a431, V _a432, V[] _rest428) => {
V c_435 = default;
c_435 = Call(P_11, V.Undef, t_433, ((V)(3.6)), ((V)(6.4)), GetC(E_12, "io", ref _ic[102]));
Set(GetC(ti_418, "style", ref _ic[104]), "opacity", InvokeC(((V)((ToNum(Call(P_11, V.Undef, t_433, ((V)(0.4)), ((V)(1.2)))) * (1D - ToNum(Call(P_11, V.Undef, t_433, ((V)(3.4)), ((V)(4D)))))))), "toFixed", ref _ic[103], ((V)(3D))));
Set(GetC(ti_418, "style", ref _ic[106]), "transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(((V)((1D + (0.03 * FdLibm.Sin((ToNum(t_433) * 3D)))))), "toFixed", ref _ic[105], ((V)(3D)))).S(")").End())));
Call(pose_18, V.Undef, mi_416, (LtN(t_433, 22D) ? NewObj(2).Spread(Call(dance_20, V.Undef, t_433, ((V)(160D)), ((V)(FY_35)), ((V)((LtN(t_433, 14D) ? "sway" : "bounce"))), ((V)(B_34)))).Put("k", ((V)(1.15))).V : NewObj(2).Spread(Call(dance_20, V.Undef, t_433, ((V)(160D)), ((V)(FY_35)), ((V)("jump")), ((V)(B_34)))).Put("k", ((V)(1.15))).V));
InvokeC(St_415, "upd", ref _ic[107], t_433, NewObj(5).Put("cur", c_435).Put("sp", Arr(Arr(((V)(160D)), ((V)((FdLibm.Sin(ToNum(t_433)) * 4D))), Call(P_11, V.Undef, t_433, ((V)(5D)), ((V)(6D)))))).Put("dark", ((V)((0.55 * (1D - ToNum(Call(P_11, V.Undef, t_433, ((V)(22D)), ((V)(23D))))))))).Put("ds", Arr(((V)(160D)), ((V)(120D)))).Put("cap", Call(lyr_61, V.Undef, t_433, Arr(Arr(((V)(7D)), ((V)(11D)), ((V)("Every friend has got a groove,"))), Arr(((V)(11D)), ((V)(15D)), ((V)("every paw has got a move!"))), Arr(((V)(15D)), ((V)(19D)), ((V)("Squish in close and feel the beat,"))), Arr(((V)(19D)), ((V)(23D)), ((V)("jump up, friends, get on your feet!"))), Arr(((V)(23D)), ((V)(30D)), ((V)("Squish, squish, SQUAD! Everybody move!")), ((V)("#ffd66b")))))).V);
Call(sp_417, V.Undef, V.Null);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
InvokeC(S_396, "push", ref _ic[109], Call(verse_65, V.Undef, NewObj(10).Put("a", ((V)(30D))).Put("rgb", ((V)("255,170,190"))).Put("title", ((V)("SNACK SHACK!"))).Put("c1", ((V)("#ffd66b"))).Put("c2", ((V)("#ff6fa8"))).Put("pop", ((V)(2D))).Put("who", Arr(Arr(((V)("mallow")), ((V)("Mallow")), ((V)("Toasty Twirl"))), Arr(((V)("frybo")), ((V)("Frybo")), ((V)("Fry Shuffle"))), Arr(((V)("bunbun")), ((V)("Bunbun")), ((V)("Stack Attack"))))).Put("back", Fn((V _arrowThis443, int _argc436, V bd_442, V _a439, V _a440, V _a441, V[] _rest437) => {
Call(D_10, V.Undef, bd_442, ((V)("inset:0;background:linear-gradient(#ff9ab8,#ffd0a0);")));
Call(D_10, V.Undef, bd_442, ((V)("left:0;top:60px;width:320px;height:80px;background:repeating-linear-gradient(90deg,#fff 0 16px,#ff6f8a 16px 32px);opacity:0.5;")));
Call(D_10, V.Undef, bd_442, ((V)("left:12px;top:26px;width:78px;height:20px;border-radius:6px;background:#2a0f4f;border:2px solid #ffd66b;box-shadow:0 0 10px #ff6fa8;color:#ffd66b;font-weight:700;font-size:10px;text-align:center;line-height:20px;")), ((V)("SNACK SHACK")));
return default;
}, 1, "back", true)).Put("fx", Fn((V _arrowThis451, int _argc444, V p_450, V _a447, V _a448, V _a449, V[] _rest445) => {
return Call(parts_23, V.Undef, p_450, ((V)(14D)), ((V)("width:5px;height:2px;border-radius:1px;background:#fff6c8;")), V.Null, Fn((V _arrowThis460, int _argc452, V i_458, V t_459, V _a456, V _a457, V[] _rest453) => {
double a_461 = 0;
a_461 = (((ToNum(t_459) * 0.35) + (ToNum(i_458) / 14D)) % 1D);
return NewObj(4).Put("x", ((V)((20D + ((ToNum(i_458) * 47D) % 290D))))).Put("y", ((V)((a_461 * 150D)))).Put("r", ((V)(((ToNum(t_459) * 200D) + (ToNum(i_458) * 40D))))).Put("o", ((V)(0.9))).V;
return default;
}, 2, "", true));
}, 1, "fx", true)).Put("lyr", Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Toast it up and twirl around!"))), Arr(((V)(12D)), ((V)(20D)), ((V)("Fry-shuffle sliding on the ground!"))), Arr(((V)(20D)), ((V)(28D)), ((V)("Stack it, smack it, burger high!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#ffd66b"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Snack Shack in the groove!")), ((V)("#ffd66b"))))).V));
InvokeC(S_396, "push", ref _ic[111], Call(verse_65, V.Undef, NewObj(10).Put("a", ((V)(80D))).Put("rgb", ((V)("110,200,255"))).Put("title", ((V)("UNDER THE SEA!"))).Put("c1", ((V)("#8fe8ff"))).Put("c2", ((V)("#3a8ac8"))).Put("pop", ((V)(0D))).Put("who", Arr(Arr(((V)("finn")), ((V)("Finn")), ((V)("Splash Dance"))), Arr(((V)("octo")), ((V)("Octo")), ((V)("Tentacle Tango"))), Arr(((V)("marina")), ((V)("Marina")), ((V)("Mermaid Splash"))))).Put("back", Fn((V _arrowThis469, int _argc462, V bd_468, V _a465, V _a466, V _a467, V[] _rest463) => {
Call(D_10, V.Undef, bd_468, ((V)("inset:0;background:linear-gradient(#5ac8f0,#1a5aa0);")));
Call(D_10, V.Undef, bd_468, ((V)("left:0;top:0;width:320px;height:140px;background:repeating-linear-gradient(100deg,rgba(255,255,255,0.08) 0 10px,rgba(255,255,255,0) 10px 40px);")));
InvokeC(Arr(((V)(30D)), ((V)(70D)), ((V)(250D)), ((V)(290D))), "forEach", ref _ic[110], Fn((V _arrowThis478, int _argc470, V x_476, V i_477, V _a474, V _a475, V[] _rest471) => {
return Call(D_10, V.Undef, bd_468, ((V)(JsStrBuf.Begin().S("left:").V(x_476).S("px;top:").N((70D + ((ToNum(i_477) % 2D) * 14D))).S("px;width:10px;height:70px;border-radius:10px;background:#3ab07a;transform-origin:50% 100%;transform:rotate(").N((NumTruthy((ToNum(i_477) % 2D)) ? 6D : (-6D))).S("deg);").End())));
}, 2, "", true));
return default;
}, 1, "back", true)).Put("fx", Fn((V _arrowThis486, int _argc479, V p_485, V _a482, V _a483, V _a484, V[] _rest480) => {
return Call(parts_23, V.Undef, p_485, ((V)(16D)), ((V)("width:7px;height:7px;border-radius:50%;border:1.5px solid rgba(255,255,255,0.8);box-sizing:border-box;")), V.Null, Fn((V _arrowThis495, int _argc487, V i_493, V t_494, V _a491, V _a492, V[] _rest488) => {
double a_496 = 0;
a_496 = (((ToNum(t_494) * 0.25) + (ToNum(i_493) / 16D)) % 1D);
return NewObj(4).Put("x", ((V)(((14D + ((ToNum(i_493) * 41D) % 300D)) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_494) * 2D))), i_493))) * 4D))))).Put("y", ((V)((150D - (a_496 * 150D))))).Put("k", ((V)((0.6 + ((ToNum(i_493) % 3D) * 0.4))))).Put("o", ((V)(0.9))).V;
return default;
}, 2, "", true));
}, 1, "fx", true)).Put("lyr", Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Splashing waves and dolphin flips,"))), Arr(((V)(12D)), ((V)(20D)), ((V)("eight arms tango, swirls and dips,"))), Arr(((V)(20D)), ((V)(28D)), ((V)("mermaid tail goes flick-flick-flash!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#8fe8ff"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Make a splash!")), ((V)("#8fe8ff"))))).V));
InvokeC(S_396, "push", ref _ic[113], Call(verse_65, V.Undef, NewObj(10).Put("a", ((V)(130D))).Put("rgb", ((V)("255,220,120"))).Put("title", ((V)("FRUIT PATCH!"))).Put("c1", ((V)("#a6f06a"))).Put("c2", ((V)("#ffb84a"))).Put("pop", ((V)(1D))).Put("who", Arr(Arr(((V)("pina")), ((V)("Pina")), ((V)("Tropical Sway"))), Arr(((V)("berri")), ((V)("Berri")), ((V)("Berry Bop"))), Arr(((V)("peachy")), ((V)("Peachy")), ((V)("Orchard Drop"))))).Put("back", Fn((V _arrowThis504, int _argc497, V bd_503, V _a500, V _a501, V _a502, V[] _rest498) => {
Call(D_10, V.Undef, bd_503, ((V)("inset:0;background:linear-gradient(#8fe0ff,#fff2b0);")));
Call(D_10, V.Undef, bd_503, ((V)("left:250px;top:14px;width:36px;height:36px;border-radius:50%;background:#ffd23a;box-shadow:0 0 20px 8px rgba(255,210,58,0.6);")));
Call(D_10, V.Undef, bd_503, ((V)("left:-20px;top:96px;width:360px;height:44px;border-radius:50% 50% 0 0;background:#7ac85a;")));
InvokeC(Arr(((V)(40D)), ((V)(120D)), ((V)(200D))), "forEach", ref _ic[112], Fn((V _arrowThis512, int _argc505, V x_511, V _a508, V _a509, V _a510, V[] _rest506) => {
return Call(D_10, V.Undef, bd_503, ((V)(JsStrBuf.Begin().S("left:").V(x_511).S("px;top:72px;width:46px;height:40px;border-radius:50%;background:radial-gradient(circle at 30% 40%,#ff5a6a 0 4px,transparent 5px),radial-gradient(circle at 70% 60%,#ffb84a 0 4px,transparent 5px),#4a9a4a;").End())));
}, 1, "", true));
return default;
}, 1, "back", true)).Put("fx", Fn((V _arrowThis520, int _argc513, V p_519, V _a516, V _a517, V _a518, V[] _rest514) => {
return Call(parts_23, V.Undef, p_519, ((V)(8D)), ((V)("width:6px;height:9px;border-radius:50% 0;background:#6ac04a;")), V.Null, Fn((V _arrowThis529, int _argc521, V i_527, V t_528, V _a525, V _a526, V[] _rest522) => {
double a_530 = 0;
a_530 = (((ToNum(t_528) * 0.18) + (ToNum(i_527) / 8D)) % 1D);
return NewObj(4).Put("x", ((V)((((((ToNum(i_527) * 53D) + (ToNum(t_528) * 14D)) % 330D) - 5D) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_528) * 2D))), i_527))) * 8D))))).Put("y", ((V)((a_530 * 140D)))).Put("r", ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_528) * 2D))), i_527))) * 60D)))).Put("o", ((V)(0.8))).V;
return default;
}, 2, "", true));
}, 1, "fx", true)).Put("lyr", Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Tropical sway in the sun,"))), Arr(((V)(12D)), ((V)(20D)), ((V)("berry bop, the fun\u2019s begun,"))), Arr(((V)(20D)), ((V)(28D)), ((V)("peachy drops right off the tree!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#a6f06a"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Fruity and free!")), ((V)("#a6f06a"))))).V));
InvokeC(S_396, "push", ref _ic[115], Call(verse_65, V.Undef, NewObj(10).Put("a", ((V)(180D))).Put("rgb", ((V)("200,150,255"))).Put("title", ((V)("DREAMLAND!"))).Put("c1", ((V)("#c9a6ff"))).Put("c2", ((V)("#ff8fd0"))).Put("pop", ((V)(1D))).Put("who", Arr(Arr(((V)("pixie")), ((V)("Pixie")), ((V)("Pixie Jig"))), Arr(((V)("drako")), ((V)("Drako")), ((V)("Rawr Rumble"))), Arr(((V)("ember")), ((V)("Flicker")), ((V)("Phoenix Inferno"))))).Put("back", Fn((V _arrowThis538, int _argc531, V bd_537, V _a534, V _a535, V _a536, V[] _rest532) => {
Call(D_10, V.Undef, bd_537, ((V)("inset:0;background:linear-gradient(#2a1a6a,#8a5ac8);")));
InvokeC(bd_537, "appendChild", ref _ic[114], Call(stars_30, V.Undef, bd_537, ((V)(60D)), ((V)(320D)), ((V)(120D)), ((V)(9D)), ((V)("#fff")), ((V)(1.3))));
Call(D_10, V.Undef, bd_537, ((V)("left:40px;top:30px;width:240px;height:240px;border-radius:50%;background:radial-gradient(circle,transparent 52%,#ff6f8a 52% 56%,#ffb84a 56% 60%,#ffe66b 60% 64%,#7ae07a 64% 68%,#6ab0ff 68% 72%,#b07aff 72% 76%,transparent 76%);opacity:0.75;")));
return default;
}, 1, "back", true)).Put("fx", Fn((V _arrowThis546, int _argc539, V p_545, V _a542, V _a543, V _a544, V[] _rest540) => {
return Call(parts_23, V.Undef, p_545, ((V)(14D)), ((V)("width:8px;height:8px;color:#fff6a0;")), CH_37, Fn((V _arrowThis555, int _argc547, V i_553, V t_554, V _a551, V _a552, V[] _rest548) => {
double a_556 = 0;
a_556 = (((ToNum(t_554) * 0.3) + (ToNum(i_553) / 14D)) % 1D);
return NewObj(5).Put("x", ((V)(((10D + ((ToNum(i_553) * 61D) % 300D)) + (FdLibm.Sin(ToNum(Add(t_554, i_553))) * 6D))))).Put("y", ((V)((10D + ((ToNum(i_553) * 37D) % 110D))))).Put("r", ((V)(((ToNum(t_554) * 90D) + (ToNum(i_553) * 30D))))).Put("k", ((V)((0.5 + (0.5 * FdLibm.Sin((System.Math.PI * a_556))))))).Put("o", ((V)(FdLibm.Sin((System.Math.PI * a_556))))).V;
return default;
}, 2, "", true));
}, 1, "fx", true)).Put("lyr", Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Pixie jig with sparkly dust,"))), Arr(((V)(12D)), ((V)(20D)), ((V)("dragon rumble, rawr we must,"))), Arr(((V)(20D)), ((V)(28D)), ((V)("phoenix flames light up the night!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#c9a6ff"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Shining bright!")), ((V)("#c9a6ff"))))).V));
InvokeC(S_396, "push", ref _ic[118], NewObj(5).Put("a", ((V)(230D))).Put("b", ((V)(240D))).Put("rgb", ((V)("120,120,200"))).Put("lit", Fn((V _arrowThis564, int _argc557, V t_563, V _a560, V _a561, V _a562, V[] _rest558) => {
return ((V)(0.1));
}, 1, "lit", true)).Put("mk", Fn((V _self565, int _argc566, V L_572, V _a569, V _a570, V _a571, V[] _rest567) => {
V St_573 = default;
V bo_574 = default;
V sp_575 = default;
if (_self565.IsNullish) _self565 = GlobalV;
St_573 = Call(stage_60, V.Undef, L_572, Fn((V _arrowThis583, int _argc576, V bd_582, V _a579, V _a580, V _a581, V[] _rest577) => {
return Call(D_10, V.Undef, bd_582, ((V)("inset:0;background:#120826;")));
}, 1, "", true));
bo_574 = Call(actor_17, V.Undef, GetC(St_573, "act", ref _ic[116]), ((V)("boo")), ((V)(W_36)));
sp_575 = Call(bub_21, V.Undef, L_572);
return Fn((V _arrowThis591, int _argc584, V t_590, V _a587, V _a588, V _a589, V[] _rest585) => {
Call(pose_18, V.Undef, bo_574, Call(go_19, V.Undef, t_590, Arr(Arr(((V)(0D)), ((V)(360D)), ((V)(140D)), NewObj(1).Put("m", ((V)("float"))).V), Arr(((V)(3D)), ((V)(160D)), ((V)(140D)))), NewObj(2).Put("m", ((V)("float"))).Put("gy", ((V)(FY_35))).V));
InvokeC(St_573, "upd", ref _ic[117], t_590, NewObj(3).Put("sp", Arr(Arr(((V)(160D)), ((V)(0D)), ((V)((0.7 * ToNum(Call(P_11, V.Undef, t_590, ((V)(2.5)), ((V)(3.5)))))))))).Put("dark", ((V)(0.85))).Put("ds", Arr(((V)(160D)), ((V)(118D)))).V);
Call(lines_22, V.Undef, sp_575, t_590, Arr(Arr(((V)(4D)), ((V)(9D)), ((V)("...one more time?")), ((V)("b")))), NewObj(1).Put("b", Arr(((V)(160D)), ((V)(84D)))).V);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
BK_397 = Arr(((V)("frybo")), ((V)("octo")), ((V)("pina")), ((V)("pixie")), ((V)("peachy")), ((V)("marina")), ((V)("bunbun")));
FR_398 = Arr(((V)("mallow")), ((V)("finn")), ((V)("berri")), ((V)("mittens")), ((V)("boo")), ((V)("drako")), ((V)("ember")));
InvokeC(S_396, "push", ref _ic[159], NewObj(6).Put("a", ((V)(240D))).Put("b", ((V)(285D))).Put("rgb", ((V)("255,200,240"))).Put("inF", (false ? V.True : V.False)).Put("lit", Fn((V _arrowThis599, int _argc592, V t_598, V _a595, V _a596, V _a597, V[] _rest593) => {
return ((V)((1D + (0.25 * FdLibm.Exp(((-((ToNum(t_598) / B_34) % 1D)) * 5D))))));
}, 1, "lit", true)).Put("mk", Fn((V _self600, int _argc601, V L_607, V _a604, V _a605, V _a606, V[] _rest602) => {
V St_608 = default;
V bn_609 = default;
V fn_610 = default;
V STY_611 = default;
V bg_612 = default;
V G_613 = default;
V gx_614 = default;
V gn_615 = default;
V wa_616 = default;
V pg_617 = default;
V gb_618 = default;
V cf_619 = default;
if (_self600.IsNullish) _self600 = GlobalV;
St_608 = Call(stage_60, V.Undef, L_607, Fn((V _arrowThis627, int _argc620, V bd_626, V _a623, V _a624, V _a625, V[] _rest621) => {
Call(D_10, V.Undef, bd_626, ((V)("inset:0;background:conic-gradient(from 0deg at 50% 100%,#ff6fa8,#ffd66b,#8fe8ff,#a6f06a,#c9a6ff,#ff6fa8);")));
return default;
}, 1, "", true));
bn_609 = InvokeC(BK_397, "map", ref _ic[120], Fn((V _arrowThis635, int _argc628, V k_634, V _a631, V _a632, V _a633, V[] _rest629) => {
return Call(actor_17, V.Undef, GetC(St_608, "act", ref _ic[119]), k_634, ((V)((W_36 - 12D))));
}, 1, "", true));
fn_610 = InvokeC(FR_398, "map", ref _ic[122], Fn((V _arrowThis643, int _argc636, V k_642, V _a639, V _a640, V _a641, V[] _rest637) => {
return Call(actor_17, V.Undef, GetC(St_608, "act", ref _ic[121]), k_642, ((V)((W_36 - 4D))));
}, 1, "", true));
STY_611 = Arr(((V)("bounce")), ((V)("sway")), ((V)("jump")), ((V)("twirl")), ((V)("shuffle")), ((V)("spin")), ((V)("wave")));
bg_612 = GetC(GetC(St_608, "bd", ref _ic[123]), "firstChild", ref _ic[124]);
G_613 = Call(guests_66, V.Undef, InvokeC(BK_397, "concat", ref _ic[125], FR_398));
gx_614 = InvokeC(InvokeC(Arr(((V)(138D)), ((V)(182D)), ((V)(94D)), ((V)(226D))), "slice", ref _ic[127], ((V)(0D)), GetC(G_613, "length", ref _ic[126])), "sort", ref _ic[128], Fn((V _arrowThis652, int _argc644, V a_650, V b_651, V _a648, V _a649, V[] _rest645) => {
return ((V)((ToNum(a_650) - ToNum(b_651))));
}, 2, "", true));
gn_615 = InvokeC(G_613, "map", ref _ic[131], Fn((V _arrowThis660, int _argc653, V c_659, V _a656, V _a657, V _a658, V[] _rest654) => {
return Call(actor_17, V.Undef, GetC(St_608, "act", ref _ic[129]), GetC(c_659, "key", ref _ic[130]), ((V)((W_36 + 2D))));
}, 1, "", true));
wa_616 = Call(wash_63, V.Undef, L_607, ((V)("#ffffff")));
pg_617 = Call(glow_24, V.Undef, L_607, ((V)("rgba(170,245,255,0.95)")), ((V)(26D)), ((V)("z-index:46;")));
gb_618 = Call(D_10, V.Undef, L_607, ((V)("left:0;top:14px;width:320px;text-align:center;font-weight:700;z-index:40;display:none;-webkit-text-stroke:3px #2a0f4f;paint-order:stroke fill;color:#fff;")), ((V)("<div style=\"font-size:22px;color:#ffd66b;text-shadow:0 0 10px #ff6fa8;\">GUEST STARS!</div><div style=\"font-size:12px;\"></div>")));
Set(GetC(gb_618, "lastChild", ref _ic[135]), "textContent", Call(andList_67, V.Undef, InvokeC(G_613, "map", ref _ic[134], Fn((V _arrowThis668, int _argc661, V c_667, V _a664, V _a665, V _a666, V[] _rest662) => {
return (GetC(c_667, "name", ref _ic[132]) is var _t669 && Truthy(_t669) ? _t669 : GetC(c_667, "key", ref _ic[133]));
}, 1, "", true))));
cf_619 = Call(parts_23, V.Undef, GetC(St_608, "act", ref _ic[136]), ((V)(30D)), ((V)("width:5px;height:3px;border-radius:1px;")), V.Null, Fn((V _arrowThis678, int _argc670, V i_676, V t_677, V _a674, V _a675, V[] _rest671) => {
double a_679 = 0;
a_679 = (((ToNum(t_677) * 0.3) + (ToNum(i_676) / 30D)) % 1D);
return NewObj(4).Put("x", ((V)((((ToNum(i_676) * 53D) + (FdLibm.Sin(ToNum(Add(t_677, i_676))) * 20D)) % 320D)))).Put("y", ((V)(((a_679 * 190D) - 10D)))).Put("r", ((V)(((ToNum(t_677) * 300D) + (ToNum(i_676) * 30D))))).Put("o", ((V)(0.95))).V;
return default;
}, 2, "", true));
InvokeC(InvokeC(GetC(St_608, "act", ref _ic[142]), "querySelectorAll", ref _ic[143], ((V)("div"))), "forEach", ref _ic[144], Fn((V _arrowThis688, int _argc680, V n_686, V i_687, V _a684, V _a685, V[] _rest681) => {
if ((SEqS(GetC(GetC(n_686, "style", ref _ic[137]), "width", ref _ic[138]), "5px") && SEqS(GetC(GetC(n_686, "style", ref _ic[139]), "height", ref _ic[140]), "3px"))) {
Set(GetC(n_686, "style", ref _ic[141]), "background", GetIdx(Arr(((V)("#ffd66b")), ((V)("#ff8fb8")), ((V)("#8fe8ff")), ((V)("#a6f06a")), ((V)("#c9a6ff"))), (ToNum(i_687) % 5D)));
}
return default;
}, 2, "", true));
return Fn((V _arrowThis696, int _argc689, V t_695, V _a692, V _a693, V _a694, V[] _rest690) => {
double all_697 = 0;
double pu_698 = 0;
double sw_699 = 0;
V gs_700 = default;
Set(GetC(bg_612, "style", ref _ic[146]), "filter", ((V)(JsStrBuf.Begin().S("hue-rotate(").V(InvokeC(((V)(((ToNum(t_695) * 40D) % 360D))), "toFixed", ref _ic[145], ((V)(0D)))).S("deg) brightness(0.8)").End())));
all_697 = (System.Math.Floor((ToNum(t_695) / 8D)) % 2D);
pu_698 = (ToNum(t_695) - 30D);
InvokeC(bn_609, "forEach", ref _ic[147], Fn((V _arrowThis709, int _argc701, V n_707, V i_708, V _a705, V _a706, V[] _rest702) => {
return Call(pose_18, V.Undef, n_707, Call(dance_20, V.Undef, t_695, ((V)((40D + (ToNum(i_708) * 40D)))), ((V)(132D)), (NumTruthy(all_697) ? ((V)("jump")) : GetK(STY_611, i_708)), ((V)(B_34)), ((V)((ToNum(i_708) * 0.2)))));
}, 2, "", true));
InvokeC(fn_610, "forEach", ref _ic[148], Fn((V _arrowThis718, int _argc710, V n_716, V i_717, V _a714, V _a715, V[] _rest711) => {
double x_719 = 0;
V st_720 = default;
x_719 = (28D + (ToNum(i_717) * 44D));
st_720 = (NumTruthy(all_697) ? GetIdx(STY_611, (ToNum(Add(i_717, ((V)(3D)))) % 7D)) : GetIdx(STY_611, (ToNum(Add(i_717, ((V)(2D)))) % 7D)));
if (((SEqN(i_717, 3D) && (pu_698 >= 0D)) && (pu_698 < 2.8))) {
Call(posA_53, V.Undef, n_716, Call(popPose_58, V.Undef, ((V)(pu_698)), ((V)(x_719))));
Call(popGlint_59, V.Undef, pg_617, ((V)(pu_698)), ((V)(x_719)));
return default;
}
Call(pose_18, V.Undef, n_716, (LtN(t_695, 2.4) ? Call(go_19, V.Undef, t_695, Arr(Arr(((V)(0D)), ((V)((LtN(i_717, 4D) ? (-40D) : 360D)))), Arr(((V)((1.5 + (System.Math.Abs((3D - ToNum(i_717))) * 0.2)))), ((V)(x_719)))), NewObj(3).Put("y", ((V)(FY_35))).Put("f", ((V)("front"))).Put("m", ((V)("run"))).V) : Call(dance_20, V.Undef, t_695, ((V)(x_719)), ((V)(FY_35)), st_720, ((V)(B_34)), ((V)((ToNum(i_717) * 0.3))))));
return default;
}, 2, "", true));
if (!(((pu_698 >= 0D) && (pu_698 < 2.8)))) {
Call(show_16, V.Undef, pg_617, (false ? V.True : V.False));
}
InvokeC(gn_615, "forEach", ref _ic[150], Fn((V _arrowThis729, int _argc721, V n_727, V j_728, V _a725, V _a726, V[] _rest722) => {
double t0_730 = 0;
double y0_731 = 0;
V e_732 = default;
t0_730 = (20D + (ToNum(j_728) * 0.18));
y0_731 = (FY_35 + 12D);
if (LtN(t_695, t0_730)) {
Call(pose_18, V.Undef, n_727, V.Null);
return default;
}
e_732 = Call(seg_38, V.Undef, t_695, ((V)(t0_730)), ((V)((t0_730 + 1.1))));
Call(pose_18, V.Undef, n_727, (LtN(e_732, 1D) ? NewObj(6).Put("x", GetK(gx_614, j_728)).Put("y", ((V)((ToNum(Call(lerp_29, V.Undef, ((V)(232D)), ((V)(y0_731)), InvokeC(E_12, "out", ref _ic[149], e_732))) - (FdLibm.Sin((System.Math.PI * ToNum(e_732))) * 34D))))).Put("gy", ((V)(y0_731))).Put("v", ((V)("front"))).Put("k", ((V)(1.06))).Put("r", ((V)((((NumTruthy((ToNum(j_728) % 2D)) ? 1D : (-1D)) * 10D) * FdLibm.Sin((System.Math.PI * ToNum(e_732))))))).V : NewObj(2).Spread(Call(dance_20, V.Undef, t_695, GetK(gx_614, j_728), ((V)(y0_731)), (NumTruthy(all_697) ? ((V)("jump")) : GetIdx(STY_611, (ToNum(Add(j_728, ((V)(4D)))) % 7D))), ((V)(B_34)), ((V)((ToNum(j_728) * 0.4))))).Put("k", ((V)(1.06))).V));
return default;
}, 2, "", true));
if (Truthy(GetC(G_613, "length", ref _ic[151]))) {
Call(put_15, V.Undef, gb_618, ((V)(160D)), ((V)(34D)), Call(P_11, V.Undef, t_695, ((V)(20.4)), ((V)(21D)), GetC(E_12, "back", ref _ic[152])), ((V)(0D)), Call(win_14, V.Undef, t_695, ((V)(20.4)), ((V)(27.5)), ((V)(0.4))));
} else {
Call(show_16, V.Undef, gb_618, (false ? V.True : V.False));
}
Call(cf_619, V.Undef, t_695);
Set(GetC(wa_616, "style", ref _ic[154]), "opacity", InvokeC(((V)((0.22 * ToNum(Call(beatW_64, V.Undef, t_695))))), "toFixed", ref _ic[153], ((V)(3D))));
sw_699 = (FdLibm.Sin((ToNum(t_695) * 2D)) * 26D);
gs_700 = ((GetC(G_613, "length", ref _ic[155]) is var _t733 && !Truthy(_t733) ? _t733 : (GeN(t_695, 20D) ? V.True : V.False)) is var _t734 && !Truthy(_t734) ? _t734 : (LtN(t_695, 28D) ? V.True : V.False));
InvokeC(St_608, "upd", ref _ic[158], t_695, NewObj(2).Put("sp", (Truthy(gs_700) ? InvokeC(InvokeC(gx_614, "slice", ref _ic[156], ((V)(0D)), ((V)(3D))), "map", ref _ic[157], FnTup((V _arrowThis742, int _argc735, V x_741, V _a738, V _a739, V _a740, V[] _rest736) => {
return new Tup(x_741, ((V)(0D)), ((V)(1D)));
}, 1, "", true)) : Arr(Arr(((V)(70D)), ((V)(sw_699)), ((V)(0.9))), Arr(((V)(160D)), ((V)((-sw_699))), ((V)(0.9))), Arr(((V)(250D)), ((V)(sw_699)), ((V)(0.9)))))).Put("cap", Call(lyr_61, V.Undef, t_695, Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Every friend has got a groove!"))), Arr(((V)(12D)), ((V)(20D)), ((V)("Every paw has got a move!"))), Arr(((V)(22D)), ((V)(30D)), ((V)("Squish, squish, SQUAD!")), ((V)("#ffd66b"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Everybody MOVE!")), ((V)("#ff8fb8"))), Arr(((V)(38D)), ((V)(45D)), ((V)("Squish, squish, SQUAD!")), ((V)("#8fe8ff")))))).V);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
InvokeC(S_396, "push", ref _ic[171], NewObj(6).Put("a", ((V)(285D))).Put("b", ((V)(300D))).Put("rgb", ((V)("255,220,180"))).Put("inF", (false ? V.True : V.False)).Put("outF", (false ? V.True : V.False)).Put("mk", Fn((V _self743, int _argc744, V L_750, V _a747, V _a748, V _a749, V[] _rest745) => {
V St_751 = default;
V G_752 = default;
V ks_753 = default;
V nn_754 = default;
double gap_755 = 0;
double kk_756 = 0;
V ns_757 = default;
V sp_758 = default;
V fl_759 = default;
if (_self743.IsNullish) _self743 = GlobalV;
St_751 = Call(stage_60, V.Undef, L_750, Fn((V _arrowThis767, int _argc760, V bd_766, V _a763, V _a764, V _a765, V[] _rest761) => {
return Call(D_10, V.Undef, bd_766, ((V)("inset:0;background:radial-gradient(ellipse at 50% 40%,#6a2a9a,#1a0a3a 75%);")));
}, 1, "", true));
G_752 = Call(guests_66, V.Undef, InvokeC(BK_397, "concat", ref _ic[160], FR_398));
ks_753 = InvokeC(FR_398, "concat", ref _ic[163], InvokeC(G_752, "map", ref _ic[162], Fn((V _arrowThis775, int _argc768, V c_774, V _a771, V _a772, V _a773, V[] _rest769) => {
return GetC(c_774, "key", ref _ic[161]);
}, 1, "", true)));
nn_754 = GetC(ks_753, "length", ref _ic[164]);
gap_755 = Min(44D, (300D / ToNum(nn_754)));
kk_756 = Max(0.72, Min(1D, (gap_755 / 42D)));
ns_757 = InvokeC(ks_753, "map", ref _ic[166], Fn((V _arrowThis783, int _argc776, V k_782, V _a779, V _a780, V _a781, V[] _rest777) => {
return Call(actor_17, V.Undef, GetC(St_751, "act", ref _ic[165]), k_782, ((V)((W_36 - 4D))));
}, 1, "", true));
sp_758 = Call(bub_21, V.Undef, L_750);
fl_759 = Call(parts_23, V.Undef, GetC(St_751, "act", ref _ic[167]), ((V)(12D)), ((V)("width:9px;height:9px;color:#ff6f8a;")), ((V)("<svg viewBox=\"0 0 10 10\" width=\"9\" height=\"9\"><circle cx=\"5\" cy=\"5\" r=\"2\" fill=\"#ffd66b\"></circle><circle cx=\"5\" cy=\"1.8\" r=\"2\" fill=\"currentColor\"></circle><circle cx=\"8.2\" cy=\"5\" r=\"2\" fill=\"currentColor\"></circle><circle cx=\"5\" cy=\"8.2\" r=\"2\" fill=\"currentColor\"></circle><circle cx=\"1.8\" cy=\"5\" r=\"2\" fill=\"currentColor\"></circle></svg>")), Fn((V _arrowThis792, int _argc784, V i_790, V t_791, V _a788, V _a789, V[] _rest785) => {
double d_793 = 0;
d_793 = ((ToNum(t_791) - 2D) - ((ToNum(i_790) % 6D) * 0.4));
if (((d_793 < 0D) || (d_793 > 2D))) {
return V.Null;
}
return NewObj(4).Put("x", ((V)((20D + (ToNum(i_790) * 26D))))).Put("y", ((V)(((10D + (d_793 * 70D)) + ((d_793 * d_793) * 20D))))).Put("r", ((V)((d_793 * 300D)))).Put("o", ((V)(1D))).V;
return default;
}, 2, "", true));
return Fn((V _arrowThis801, int _argc794, V t_800, V _a797, V _a798, V _a799, V[] _rest795) => {
InvokeC(ns_757, "forEach", ref _ic[168], Fn((V _arrowThis810, int _argc802, V n_808, V i_809, V _a806, V _a807, V[] _rest803) => {
double bw_811 = 0;
bw_811 = (FdLibm.Sin((System.Math.PI * ToNum(Call(cl_28, V.Undef, ((V)(((ToNum(t_800) % 4D) / 1.4))))))) * (LtN(t_800, 10D) ? 1D : 0D));
Call(pose_18, V.Undef, n_808, NewObj(7).Put("x", ((V)((160D + ((ToNum(i_809) - ((ToNum(nn_754) - 1D) / 2D)) * gap_755))))).Put("y", ((V)(FY_35))).Put("v", ((V)("front"))).Put("r", ((V)(0D))).Put("k", ((V)(kk_756))).Put("sy", ((V)((1D - (0.14 * bw_811))))).Put("sx", ((V)((1D + (0.06 * bw_811))))).V);
return default;
}, 2, "", true));
Call(fl_759, V.Undef, t_800);
InvokeC(St_751, "upd", ref _ic[170], t_800, NewObj(3).Put("cur", ((V)((1D - ToNum(Call(P_11, V.Undef, t_800, ((V)(10.5)), ((V)(14D)), GetC(E_12, "io", ref _ic[169]))))))).Put("sp", Arr(Arr(((V)(160D)), ((V)(0D)), ((V)((1D - ToNum(Call(P_11, V.Undef, t_800, ((V)(12D)), ((V)(14D)))))))))).Put("cap", Call(lyr_61, V.Undef, t_800, Arr(Arr(((V)(0.5)), ((V)(4D)), ((V)("Thank you!"))), Arr(((V)(4.4)), ((V)(9.6)), ((V)("Goodnight, Squish Squad!")), ((V)("#ffd66b")))))).V);
Call(sp_758, V.Undef, V.Null);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
return Call(film_25, V.Undef, S_396, NewObj(1).Put("rgb", ((V)("255,200,240"))).V);
return default;
}, 0, "mk", false);
score_70 = Fn((V _self812, int _argc813, V Q_819, V _a816, V _a817, V _a818, V[] _rest814) => {
V I_820 = default;
V PR_821 = default;
V A_822 = default;
V A2_823 = default;
V C_824 = default;
V sing_825 = default;
V band_826 = default;
V V_827 = default;
V so_828 = default;
if (_self812.IsNullish) _self812 = GlobalV;
I_820 = Call(snd_26, V.Undef, Q_819);
PR_821 = Arr(Arr(((V)(48D)), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)))), Arr(((V)(45D)), Arr(((V)(60D)), ((V)(64D)), ((V)(69D)))), Arr(((V)(41D)), Arr(((V)(60D)), ((V)(65D)), ((V)(69D)))), Arr(((V)(43D)), Arr(((V)(59D)), ((V)(62D)), ((V)(67D)))));
A_822 = Arr(Arr(((V)(0D)), ((V)(67D)), ((V)(1D))), Arr(((V)(1D)), ((V)(67D)), ((V)(1D))), Arr(((V)(2D)), ((V)(69D)), ((V)(1D))), Arr(((V)(3D)), ((V)(67D)), ((V)(1D))), Arr(((V)(4D)), ((V)(72D)), ((V)(1.5))), Arr(((V)(5.5)), ((V)(71D)), ((V)(0.5))), Arr(((V)(6D)), ((V)(67D)), ((V)(2D))));
A2_823 = Arr(Arr(((V)(0D)), ((V)(69D)), ((V)(1D))), Arr(((V)(1D)), ((V)(69D)), ((V)(1D))), Arr(((V)(2D)), ((V)(71D)), ((V)(1D))), Arr(((V)(3D)), ((V)(69D)), ((V)(1D))), Arr(((V)(4D)), ((V)(74D)), ((V)(1.5))), Arr(((V)(5.5)), ((V)(72D)), ((V)(0.5))), Arr(((V)(6D)), ((V)(71D)), ((V)(2D))));
C_824 = Arr(Arr(((V)(0D)), ((V)(72D)), ((V)(1D))), Arr(((V)(1D)), ((V)(72D)), ((V)(1D))), Arr(((V)(2D)), ((V)(72D)), ((V)(2D))), Arr(((V)(4D)), ((V)(74D)), ((V)(1D))), Arr(((V)(5D)), ((V)(76D)), ((V)(1D))), Arr(((V)(6D)), ((V)(74D)), ((V)(1D))), Arr(((V)(7D)), ((V)(72D)), ((V)(1D))), Arr(((V)(8D)), ((V)(79D)), ((V)(2D))), Arr(((V)(10D)), ((V)(77D)), ((V)(1D))), Arr(((V)(11D)), ((V)(76D)), ((V)(1D))), Arr(((V)(12D)), ((V)(72D)), ((V)(4D))));
sing_825 = Fn((V _arrowThis843, int _argc829, V t0_835, V ph_836, V _a833, V _a834, V[] _rest830) => {
V tr_838 = default;
V v_840 = default;
V f_842 = default;
{ V _t837 = _a833; if (_t837.IsUndef) _t837 = ((V)(0D));
tr_838 = _t837; }
{ V _t839 = _a834; if (_t839.IsUndef) _t839 = ((V)(0.07));
v_840 = _t839; }
{ V _t841 = (_argc829 > 4 ? _rest830[0] : V.Undef); if (_t841.IsUndef) _t841 = GetC(I_820, "voice", ref _ic[172]);
f_842 = _t841; }
return InvokeC(ph_836, "forEach", ref _ic[173], Fn((V _arrowThis857, int _argc844, V _a846, V _a847, V _a848, V _a849, V[] _rest845) => {
V o_852 = default;
V m_854 = default;
V d_856 = default;
{ V _t850 = ListOf(_a846);
{ V _t851 = GetIdx(_t850, 0D);
o_852 = _t851; }
{ V _t853 = GetIdx(_t850, 1D);
m_854 = _t853; }
{ V _t855 = GetIdx(_t850, 2D);
d_856 = _t855; }
}
return Call(f_842, V.Undef, Add(t0_835, ((V)((ToNum(o_852) * B_34)))), Add(m_854, tr_838), ((V)(((ToNum(d_856) * B_34) * 0.95))), v_840);
}, 1, "", true));
}, 5, "", true);
band_826 = Fn((V _arrowThis869, int _argc858, V t0_864, V t1_865, V sty_866, V _a863, V[] _rest859) => {
V tr_868 = default;
{ V _t867 = _a863; if (_t867.IsUndef) _t867 = ((V)(0D));
tr_868 = _t867; }
return InvokeC(I_820, "beat", ref _ic[192], t0_864, t1_865, ((V)((B_34 / 2D))), Fn((V _arrowThis878, int _argc870, V t_876, V i_877, V _a874, V _a875, V[] _rest871) => {
double bar_879 = 0;
V p_880 = default;
V r_881 = default;
bar_879 = (System.Math.Floor((ToNum(i_877) / 8D)) % 4D);
p_880 = GetIdx(PR_821, bar_879);
r_881 = Add(GetIdx(p_880, 0D), tr_868);
if (((ToNum(i_877) % 4D) == 0D)) {
InvokeC(I_820, "kick", ref _ic[174], t_876, ((V)(0.55)));
}
if (((ToNum(i_877) % 8D) == 4D)) {
InvokeC(I_820, "snare", ref _ic[175], t_876, ((V)(0.18)));
if (SEqS(sty_866, "snack")) {
InvokeC(I_820, "clap", ref _ic[176], t_876, ((V)(0.12)));
}
}
if (NumTruthy((ToNum(i_877) % 2D))) {
InvokeC(I_820, "hat", ref _ic[177], t_876, ((V)(0.03)));
}
if (SEqS(sty_866, "snack")) {
if (((ToNum(i_877) % 2D) == 0D)) {
InvokeC(I_820, "bass", ref _ic[178], t_876, ((V)(((ToNum(r_881) - 12D) + (((ToNum(i_877) % 4D) == 2D) ? 12D : 0D)))), ((V)(0.18)), ((V)(0.13)));
}
if ((((ToNum(i_877) % 8D) == 2D) || ((ToNum(i_877) % 8D) == 6D))) {
Invoke(I_820, "pad", t_876, InvokeC(GetIdx(p_880, 1D), "map", ref _ic[179], Fn((V _arrowThis889, int _argc882, V m_888, V _a885, V _a886, V _a887, V[] _rest883) => {
return Add(m_888, tr_868);
}, 1, "", true)), ((V)((B_34 * 0.4))), ((V)(0.03)), ((V)("square")), ((V)(2000D)));
}
} else {
if (SEqS(sty_866, "sea")) {
InvokeC(I_820, "pluck", ref _ic[180], t_876, Add(Add(GetIdx(GetIdx(p_880, 1D), (ToNum(i_877) % 3D)), ((V)(12D))), tr_868), ((V)(0.3)), ((V)(0.035)));
if (((ToNum(i_877) % 4D) == 0D)) {
InvokeC(I_820, "sub", ref _ic[181], t_876, ((V)((ToNum(r_881) - 12D))), ((V)((B_34 * 2D))), ((V)(0.1)));
}
if (((ToNum(i_877) % 8D) == 0D)) {
Invoke(I_820, "pad", t_876, InvokeC(GetIdx(p_880, 1D), "map", ref _ic[182], Fn((V _arrowThis897, int _argc890, V m_896, V _a893, V _a894, V _a895, V[] _rest891) => {
return Add(m_896, tr_868);
}, 1, "", true)), ((V)((B_34 * 4D))), ((V)(0.015)), ((V)("triangle")), ((V)(1500D)));
}
} else {
if (SEqS(sty_866, "fruit")) {
InvokeC(I_820, "pluck", ref _ic[183], t_876, Add(Add(GetIdx(GetIdx(p_880, 1D), ((ToNum(i_877) * 2D) % 3D)), ((V)(12D))), tr_868), ((V)(0.18)), ((V)(0.05)));
if (((ToNum(i_877) % 2D) == 0D)) {
InvokeC(I_820, "bass", ref _ic[184], t_876, ((V)((ToNum(r_881) - 12D))), ((V)(0.2)), ((V)(0.1)));
}
if (((ToNum(i_877) % 4D) == 3D)) {
InvokeC(I_820, "tone", ref _ic[185], t_876, ((V)(900D)), ((V)(0.05)), NewObj(2).Put("type", ((V)("triangle"))).Put("vol", ((V)(0.03))).V);
}
} else {
if (SEqS(sty_866, "dream")) {
if (((ToNum(i_877) % 2D) == 0D)) {
InvokeC(I_820, "bell", ref _ic[186], t_876, Add(Add(GetIdx(GetIdx(p_880, 1D), ((ToNum(i_877) / 2D) % 3D)), ((V)(24D))), tr_868), ((V)(0.6)), ((V)(0.025)));
}
if (((ToNum(i_877) % 2D) == 0D)) {
InvokeC(I_820, "bass", ref _ic[187], t_876, ((V)((ToNum(r_881) - 12D))), ((V)(0.25)), ((V)(0.12)));
}
if (((ToNum(i_877) % 8D) == 0D)) {
Invoke(I_820, "pad", t_876, InvokeC(GetIdx(p_880, 1D), "map", ref _ic[188], Fn((V _arrowThis905, int _argc898, V m_904, V _a901, V _a902, V _a903, V[] _rest899) => {
return Add(m_904, tr_868);
}, 1, "", true)), ((V)((B_34 * 4D))), ((V)(0.02)), ((V)("sawtooth")), ((V)(1200D)));
}
} else {
if (((ToNum(i_877) % 2D) == 0D)) {
InvokeC(I_820, "bass", ref _ic[189], t_876, ((V)(((ToNum(r_881) - 12D) + (((ToNum(i_877) % 4D) == 2D) ? 12D : 0D)))), ((V)(0.2)), ((V)(0.14)));
}
if (((ToNum(i_877) % 8D) == 0D)) {
Invoke(I_820, "pad", t_876, InvokeC(GetIdx(p_880, 1D), "map", ref _ic[190], Fn((V _arrowThis913, int _argc906, V m_912, V _a909, V _a910, V _a911, V[] _rest907) => {
return Add(m_912, tr_868);
}, 1, "", true)), ((V)((B_34 * 4D))), ((V)(0.022)), ((V)("sawtooth")), ((V)(1600D)));
}
InvokeC(I_820, "pluck", ref _ic[191], t_876, Add(Add(GetIdx(GetIdx(p_880, 1D), (ToNum(i_877) % 3D)), ((V)(12D))), tr_868), ((V)(0.12)), ((V)(0.025)));
}
}
}
}
return default;
}, 2, "", true));
}, 4, "", true);
Invoke(I_820, "pad", ((V)(0D)), Arr(((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D))), ((V)(6D)), ((V)(0.02)), ((V)("sawtooth")), ((V)(700D)));
InvokeC(I_820, "beat", ref _ic[194], ((V)(1D)), ((V)(3.6)), ((V)(0.12)), Fn((V _arrowThis922, int _argc914, V t_920, V i_921, V _a918, V _a919, V[] _rest915) => {
return InvokeC(I_820, "noise", ref _ic[193], t_920, ((V)(0.08)), NewObj(3).Put("ft", ((V)("bandpass"))).Put("f", ((V)((300D + (ToNum(i_921) * 30D))))).Put("vol", ((V)(0.02))).V);
}, 2, "", true));
InvokeC(I_820, "crash", ref _ic[195], ((V)(3.6)), ((V)(0.08)));
InvokeC(Arr(((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D)), ((V)(76D)), ((V)(79D))), "forEach", ref _ic[197], Fn((V _arrowThis931, int _argc923, V m_929, V k_930, V _a927, V _a928, V[] _rest924) => {
return InvokeC(I_820, "bell", ref _ic[196], ((V)((3.8 + (ToNum(k_930) * 0.12)))), Add(m_929, ((V)(12D))), ((V)(0.8)), ((V)(0.04)));
}, 2, "", true));
InvokeC(I_820, "beat", ref _ic[199], ((V)(5D)), ((V)(7D)), ((V)(B_34)), Fn((V _arrowThis940, int _argc932, V t_938, V i_939, V _a936, V _a937, V[] _rest933) => {
return InvokeC(I_820, "kick", ref _ic[198], t_938, ((V)(0.3)));
}, 2, "", true));
Call(band_826, V.Undef, ((V)(7D)), ((V)(30D)), ((V)("pop")));
Call(sing_825, V.Undef, ((V)(7D)), A_822);
Call(sing_825, V.Undef, ((V)(11D)), A2_823);
Call(sing_825, V.Undef, ((V)(15D)), A_822);
Call(sing_825, V.Undef, ((V)(19D)), A2_823);
Call(sing_825, V.Undef, ((V)(23D)), C_824, ((V)(0D)), ((V)(0.08)));
InvokeC(I_820, "crash", ref _ic[200], ((V)(23D)), ((V)(0.1)));
V_827 = Fn((V _arrowThis950, int _argc941, V a_947, V sty_948, V tr_949, V _a946, V[] _rest942) => {
InvokeC(I_820, "crash", ref _ic[201], a_947, ((V)(0.12)));
InvokeC(I_820, "brass", ref _ic[202], a_947, Add(((V)(60D)), tr_949), ((V)(1D)), ((V)(0.04)));
InvokeC(I_820, "brass", ref _ic[203], a_947, Add(((V)(64D)), tr_949), ((V)(1D)), ((V)(0.04)));
Call(band_826, V.Undef, Add(a_947, ((V)(1D))), Add(a_947, ((V)(50D))), sty_948, tr_949);
Call(sing_825, V.Undef, Add(a_947, ((V)(4D))), A_822, tr_949);
Call(sing_825, V.Undef, Add(a_947, ((V)(8D))), A2_823, tr_949, ((V)(0.05)), GetC(I_820, "lead", ref _ic[204]));
Call(sing_825, V.Undef, Add(a_947, ((V)(12D))), A_822, tr_949);
Call(sing_825, V.Undef, Add(a_947, ((V)(16D))), A2_823, tr_949, ((V)(0.05)), GetC(I_820, "lead", ref _ic[205]));
Call(sing_825, V.Undef, Add(a_947, ((V)(20D))), A_822, tr_949);
Call(sing_825, V.Undef, Add(a_947, ((V)(24D))), A2_823, tr_949, ((V)(0.05)), GetC(I_820, "lead", ref _ic[206]));
InvokeC(I_820, "crash", ref _ic[207], Add(a_947, ((V)(30D))), ((V)(0.1)));
Call(sing_825, V.Undef, Add(a_947, ((V)(30D))), C_824, tr_949, ((V)(0.08)));
Call(sing_825, V.Undef, Add(a_947, ((V)(38D))), C_824, tr_949, ((V)(0.08)));
Call(sing_825, V.Undef, Add(a_947, ((V)(38D))), C_824, Add(tr_949, ((V)(12D))), ((V)(0.03)), GetC(I_820, "lead", ref _ic[208]));
return default;
}, 3, "", true);
Call(V_827, V.Undef, ((V)(30D)), ((V)("snack")), ((V)(0D)));
Call(V_827, V.Undef, ((V)(80D)), ((V)("sea")), ((V)(2D)));
Call(V_827, V.Undef, ((V)(130D)), ((V)("fruit")), ((V)((-3D))));
InvokeC(I_820, "crash", ref _ic[209], ((V)(178D)), ((V)(0.2)));
InvokeC(I_820, "boom", ref _ic[210], ((V)(178D)), ((V)(0.25)));
Call(V_827, V.Undef, ((V)(180D)), ((V)("dream")), ((V)(3D)));
so_828 = Fn((V _arrowThis960, int _argc951, V a_957, V n_958, V u_959, V _a956, V[] _rest952) => {
return Add(Add(Add(a_957, ((V)(4D))), ((V)((ToNum(n_958) * 8D)))), u_959);
}, 3, "", true);
InvokeC(I_820, "poof", ref _ic[211], ((V)(H961(30D, 0D, 3.15))), ((V)(0.12)));
InvokeC(I_820, "poof", ref _ic[212], ((V)(H961(30D, 0D, 7.05))), ((V)(0.1)));
InvokeC(I_820, "beat", ref _ic[214], ((V)(H961(30D, 1D, 4D))), ((V)(H961(30D, 1D, 6D))), ((V)(0.065)), Fn((V _arrowThis969, int _argc962, V t_968, V _a965, V _a966, V _a967, V[] _rest963) => {
return InvokeC(I_820, "hat", ref _ic[213], t_968, ((V)(0.035)));
}, 1, "", true));
InvokeC(I_820, "whoosh", ref _ic[215], ((V)(H961(30D, 1D, 7D))), ((V)(0.6)), ((V)(0.06)));
InvokeC(Arr(((V)(2D)), ((V)(3D)), ((V)(6D))), "forEach", ref _ic[217], Fn((V _arrowThis977, int _argc970, V u_976, V _a973, V _a974, V _a975, V[] _rest971) => {
return InvokeC(I_820, "boing", ref _ic[216], Call(so_828, V.Undef, ((V)(30D)), ((V)(2D)), u_976), ((V)(0.05)));
}, 1, "", true));
InvokeC(I_820, "timp", ref _ic[218], ((V)(H961(30D, 2D, 7.2))), ((V)(0.35)));
InvokeC(I_820, "splash", ref _ic[219], ((V)(H961(80D, 0D, 3D))), ((V)(0.12)));
InvokeC(I_820, "splash", ref _ic[220], ((V)(H961(80D, 0D, 5D))), ((V)(0.14)));
InvokeC(I_820, "whoosh", ref _ic[221], ((V)(H961(80D, 1D, 3.5))), ((V)(0.4)), ((V)(0.07)));
InvokeC(I_820, "poof", ref _ic[222], ((V)(H961(80D, 1D, 3.55))), ((V)(0.08)));
InvokeC(I_820, "beat", ref _ic[224], ((V)(H961(80D, 2D, 3D))), ((V)(H961(80D, 2D, 5.5))), ((V)(0.3)), Fn((V _arrowThis985, int _argc978, V t_984, V _a981, V _a982, V _a983, V[] _rest979) => {
return InvokeC(I_820, "pop", ref _ic[223], t_984, ((V)(0.04)));
}, 1, "", true));
InvokeC(I_820, "beat", ref _ic[226], ((V)(H961(80D, 2D, 7D))), ((V)(H961(80D, 2D, 8D))), ((V)(0.2)), Fn((V _arrowThis993, int _argc986, V t_992, V _a989, V _a990, V _a991, V[] _rest987) => {
return InvokeC(I_820, "pop", ref _ic[225], t_992, ((V)(0.05)));
}, 1, "", true));
InvokeC(I_820, "beat", ref _ic[228], ((V)(H961(130D, 0D, 4D))), ((V)(H961(130D, 0D, 5D))), ((V)(0.07)), Fn((V _arrowThis1001, int _argc994, V t_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
return InvokeC(I_820, "noise", ref _ic[227], t_1000, ((V)(0.05)), NewObj(3).Put("ft", ((V)("bandpass"))).Put("f", ((V)(2600D))).Put("vol", ((V)(0.03))).V);
}, 1, "", true));
InvokeC(I_820, "pop", ref _ic[229], ((V)(H961(130D, 1D, 6.4))), ((V)(0.08)));
InvokeC(I_820, "boing", ref _ic[230], ((V)(H961(130D, 1D, 5.6))), ((V)(0.06)));
InvokeC(I_820, "whoosh", ref _ic[231], ((V)(H961(130D, 2D, 3D))), ((V)(0.45)), ((V)(0.05)));
InvokeC(I_820, "pop", ref _ic[232], ((V)(H961(130D, 2D, 3.45))), ((V)(0.1)));
InvokeC(I_820, "pop", ref _ic[233], ((V)(H961(130D, 2D, 3.95))), ((V)(0.06)));
InvokeC(I_820, "sparkle", ref _ic[234], ((V)(H961(180D, 0D, 0.2))), ((V)(88D)), ((V)(0.03)));
InvokeC(I_820, "sparkle", ref _ic[235], ((V)(H961(180D, 0D, 2D))), ((V)(91D)), ((V)(0.03)));
InvokeC(I_820, "whoosh", ref _ic[236], ((V)(H961(180D, 0D, 2D))), ((V)(2D)), ((V)(0.04)));
InvokeC(I_820, "rumble", ref _ic[237], ((V)(H961(180D, 1D, 4.5))), ((V)(1.5)), ((V)(0.12)));
InvokeC(I_820, "tone", ref _ic[238], ((V)(H961(180D, 1D, 4.5))), ((V)(220D)), ((V)(1.2)), NewObj(6).Put("to", ((V)(140D))).Put("slide", ((V)(1.2))).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(1200D))).Put("vol", ((V)(0.06))).Put("vib", Arr(((V)(18D)), ((V)(20D)))).V);
InvokeC(I_820, "noise", ref _ic[239], ((V)(H961(180D, 1D, 4.6))), ((V)(1.3)), NewObj(5).Put("ft", ((V)("bandpass"))).Put("f", ((V)(900D))).Put("q", ((V)(0.6))).Put("vol", ((V)(0.06))).Put("at", ((V)(0.1))).V);
InvokeC(I_820, "whoosh", ref _ic[240], ((V)(H961(180D, 2D, 3D))), ((V)(2D)), ((V)(0.05)));
InvokeC(I_820, "boom", ref _ic[241], ((V)(H961(180D, 2D, 6D))), ((V)(0.22)));
InvokeC(I_820, "sparkle", ref _ic[242], ((V)(H961(180D, 2D, 6.05))), ((V)(84D)), ((V)(0.035)));
InvokeC(POPS_69, "forEach", ref _ic[247], Fn((V _arrowThis1011, int _argc1002, V _a1004, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
V t_1010 = default;
{ V _t1008 = ListOf(_a1004);
{ V _t1009 = GetIdx(_t1008, 0D);
t_1010 = _t1009; }
}
InvokeC(I_820, "whoosh", ref _ic[243], Add(t_1010, ((V)(0.15))), ((V)(0.4)), ((V)(0.07)));
InvokeC(I_820, "sparkle", ref _ic[244], Add(t_1010, ((V)(0.45))), ((V)(88D)), ((V)(0.03)));
InvokeC(I_820, "whoosh", ref _ic[245], Add(t_1010, ((V)(1.9))), ((V)(0.4)), ((V)(0.05)));
InvokeC(I_820, "pop", ref _ic[246], Add(t_1010, ((V)(2.4))), ((V)(0.1)));
return default;
}, 1, "", true));
InvokeC(I_820, "tone", ref _ic[248], ((V)(230D)), ((V)(400D)), ((V)(1.2)), NewObj(5).Put("to", ((V)(80D))).Put("slide", ((V)(1.1))).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(900D))).Put("vol", ((V)(0.06))).V);
Invoke(I_820, "pad", ((V)(231D)), Arr(((V)(48D)), ((V)(51D)), ((V)(55D))), ((V)(8D)), ((V)(0.02)), ((V)("triangle")), ((V)(800D)));
InvokeC(I_820, "voice", ref _ic[249], ((V)(234D)), ((V)(72D)), ((V)(0.6)), ((V)(0.05)));
InvokeC(I_820, "voice", ref _ic[250], ((V)(234.6)), ((V)(71D)), ((V)(0.6)), ((V)(0.05)));
InvokeC(I_820, "voice", ref _ic[251], ((V)(235.4)), ((V)(67D)), ((V)(1.4)), ((V)(0.05)));
InvokeC(I_820, "beat", ref _ic[253], ((V)(236D)), ((V)(240D)), ((V)(0.25)), Fn((V _arrowThis1020, int _argc1012, V t_1018, V i_1019, V _a1016, V _a1017, V[] _rest1013) => {
return InvokeC(I_820, "snare", ref _ic[252], t_1018, ((V)((0.04 + (ToNum(i_1019) * 0.012)))));
}, 2, "", true));
InvokeC(I_820, "crash", ref _ic[254], ((V)(240D)), ((V)(0.2)));
InvokeC(I_820, "boom", ref _ic[255], ((V)(240D)), ((V)(0.3)));
Call(band_826, V.Undef, ((V)(240D)), ((V)(285D)), ((V)("pop")), ((V)(2D)));
Call(sing_825, V.Undef, ((V)(244D)), A_822, ((V)(2D)));
Call(sing_825, V.Undef, ((V)(248D)), A2_823, ((V)(2D)));
Call(sing_825, V.Undef, ((V)(252D)), A_822, ((V)(2D)), ((V)(0.05)), GetC(I_820, "lead", ref _ic[256]));
Call(sing_825, V.Undef, ((V)(256D)), A2_823, ((V)(2D)), ((V)(0.05)), GetC(I_820, "lead", ref _ic[257]));
InvokeC(I_820, "crash", ref _ic[258], ((V)(260D)), ((V)(0.1)));
InvokeC(Arr(((V)(62D)), ((V)(66D)), ((V)(69D)), ((V)(74D))), "forEach", ref _ic[260], Fn((V _arrowThis1029, int _argc1021, V m_1027, V k_1028, V _a1025, V _a1026, V[] _rest1022) => {
return InvokeC(I_820, "brass", ref _ic[259], ((V)((260D + (ToNum(k_1028) * 0.12)))), m_1027, ((V)(0.6)), ((V)(0.035)));
}, 2, "", true));
Call(sing_825, V.Undef, ((V)(262D)), C_824, ((V)(2D)), ((V)(0.09)));
Call(sing_825, V.Undef, ((V)(262D)), C_824, ((V)(14D)), ((V)(0.03)), GetC(I_820, "lead", ref _ic[261]));
InvokeC(I_820, "crash", ref _ic[262], ((V)(262D)), ((V)(0.14)));
Call(sing_825, V.Undef, ((V)(270D)), C_824, ((V)(2D)), ((V)(0.09)));
Call(sing_825, V.Undef, ((V)(278D)), C_824, ((V)(2D)), ((V)(0.09)));
Call(sing_825, V.Undef, ((V)(278D)), C_824, ((V)(14D)), ((V)(0.04)), GetC(I_820, "lead", ref _ic[263]));
InvokeC(I_820, "crash", ref _ic[264], ((V)(278D)), ((V)(0.14)));
InvokeC(I_820, "crash", ref _ic[265], ((V)(285D)), ((V)(0.2)));
InvokeC(Arr(((V)(50D)), ((V)(54D)), ((V)(57D)), ((V)(62D)), ((V)(66D)), ((V)(69D))), "forEach", ref _ic[267], Fn((V _arrowThis1037, int _argc1030, V m_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
return InvokeC(I_820, "brass", ref _ic[266], ((V)(285D)), m_1036, ((V)(3D)), ((V)(0.03)));
}, 1, "", true));
InvokeC(I_820, "timp", ref _ic[268], ((V)(285D)), ((V)(0.4)));
InvokeC(I_820, "beat", ref _ic[271], ((V)(286D)), ((V)(292D)), ((V)(0.1)), Fn((V _arrowThis1046, int _argc1038, V t_1044, V i_1045, V _a1042, V _a1043, V[] _rest1039) => {
return InvokeC(I_820, "clap", ref _ic[270], Add(t_1044, ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[269])) * 0.05)))), ((V)((0.03 + (0.02 * FdLibm.Sin(ToNum(i_1045)))))));
}, 2, "", true));
InvokeC(Arr(((V)(86D)), ((V)(81D)), ((V)(78D)), ((V)(74D))), "forEach", ref _ic[273], Fn((V _arrowThis1055, int _argc1047, V m_1053, V k_1054, V _a1051, V _a1052, V[] _rest1048) => {
return InvokeC(I_820, "bell", ref _ic[272], ((V)((292D + (ToNum(k_1054) * 0.6)))), m_1053, ((V)(1.4)), ((V)(0.04)));
}, 2, "", true));
Invoke(I_820, "pad", ((V)(294D)), Arr(((V)(50D)), ((V)(57D)), ((V)(62D)), ((V)(66D))), ((V)(6D)), ((V)(0.02)), ((V)("triangle")), ((V)(1200D)));
return default;
}, 1, "score", false);
SM_8 = GetC(G("window"), "SquadMovies", ref _ic[274]);
K_9 = GetC(G("window"), "MK", ref _ic[275]);
if (((!(Truthy(SM_8)) || !(Truthy(K_9))) || !(Truthy(GetC(SM_8, "def", ref _ic[276]))))) {
return default;
}
{ V _t1056 = K_9;
if (_t1056.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1056));
{ V _t1057 = Get(_t1056, "D");
D_10 = _t1057; }
{ V _t1058 = Get(_t1056, "P");
P_11 = _t1058; }
{ V _t1059 = Get(_t1056, "E");
E_12 = _t1059; }
{ V _t1060 = Get(_t1056, "kf");
kf_13 = _t1060; }
{ V _t1061 = Get(_t1056, "win");
win_14 = _t1061; }
{ V _t1062 = Get(_t1056, "put");
put_15 = _t1062; }
{ V _t1063 = Get(_t1056, "show");
show_16 = _t1063; }
{ V _t1064 = Get(_t1056, "actor");
actor_17 = _t1064; }
{ V _t1065 = Get(_t1056, "pose");
pose_18 = _t1065; }
{ V _t1066 = Get(_t1056, "go");
go_19 = _t1066; }
{ V _t1067 = Get(_t1056, "dance");
dance_20 = _t1067; }
{ V _t1068 = Get(_t1056, "bub");
bub_21 = _t1068; }
{ V _t1069 = Get(_t1056, "lines");
lines_22 = _t1069; }
{ V _t1070 = Get(_t1056, "parts");
parts_23 = _t1070; }
{ V _t1071 = Get(_t1056, "glow");
glow_24 = _t1071; }
{ V _t1072 = Get(_t1056, "film");
film_25 = _t1072; }
{ V _t1073 = Get(_t1056, "snd");
snd_26 = _t1073; }
{ V _t1074 = Get(_t1056, "rnd");
rnd_27 = _t1074; }
{ V _t1075 = Get(_t1056, "cl");
cl_28 = _t1075; }
{ V _t1076 = Get(_t1056, "lerp");
lerp_29 = _t1076; }
{ V _t1077 = Get(_t1056, "stars");
stars_30 = _t1077; }
{ V _t1078 = Get(_t1056, "el");
el_31 = _t1078; }
{ V _t1079 = Get(_t1056, "art");
art_32 = _t1079; }
{ V _t1080 = Get(_t1056, "SPIN");
SPIN_33 = _t1080; } }
B_34 = 0.5;
FY_35 = 158D;
W_36 = 56D;
CH_37 = ((V)("<svg viewBox=\"0 0 10 10\" width=\"8\" height=\"8\"><path d=\"M5 0 L6 4 L10 5 L6 6 L5 10 L4 6 L0 5 L4 4Z\" fill=\"currentColor\"></path></svg>"));
seg_38 = Fn((V _arrowThis1090, int _argc1081, V u_1087, V a_1088, V b_1089, V _a1086, V[] _rest1082) => {
return Call(cl_28, V.Undef, ((V)(((ToNum(u_1087) - ToNum(a_1088)) / (ToNum(b_1089) - ToNum(a_1088))))));
}, 3, "", true);
arc_39 = Fn((V _arrowThis1101, int _argc1091, V u_1097, V a_1098, V b_1099, V h_1100, V[] _rest1092) => {
return ((V)(((Gt(u_1097, a_1098) && Lt(u_1097, b_1099)) ? (FdLibm.Sin(((System.Math.PI * (ToNum(u_1097) - ToNum(a_1098))) / (ToNum(b_1099) - ToNum(a_1098)))) * ToNum(h_1100)) : 0D)));
}, 4, "", true);
land_40 = Fn((V _arrowThis1112, int _argc1102, V u_1108, V a_1109, V _a1106, V _a1107, V[] _rest1103) => {
V d_1111 = default;
{ V _t1110 = _a1106; if (_t1110.IsUndef) _t1110 = ((V)(8D));
d_1111 = _t1110; }
return ((V)((Ge(u_1108, a_1109) ? FdLibm.Exp(((-(ToNum(u_1108) - ToNum(a_1109))) * ToNum(d_1111))) : 0D)));
}, 3, "", true);
wrapR_41 = Fn((V _arrowThis1120, int _argc1113, V a_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
return ((V)(((((ToNum(a_1119) % 360D) + 540D) % 360D) - 180D)));
}, 1, "", true);
tw_42 = Fn((V _arrowThis1129, int _argc1121, V u_1127, V r_1128, V _a1125, V _a1126, V[] _rest1122) => {
return GetIdx(SPIN_33, (System.Math.Floor((Max(0D, ToNum(u_1127)) * ToNum(r_1128))) % 4D));
}, 2, "", true);
bp_43 = Fn((V _arrowThis1137, int _argc1130, V u_1136, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
double bt_1138 = 0;
double n_1139 = 0;
double f_1140 = 0;
bt_1138 = (ToNum(u_1136) / B_34);
n_1139 = System.Math.Floor(bt_1138);
f_1140 = (bt_1138 - n_1139);
return NewObj(6).Put("bt", ((V)(bt_1138))).Put("n", ((V)(n_1139))).Put("f", ((V)(f_1140))).Put("hp", ((V)(FdLibm.Sin((System.Math.PI * f_1140))))).Put("sq", ((V)(FdLibm.Exp(((-f_1140) * 8D))))).Put("s2", ((V)((NumTruthy((n_1139 % 2D)) ? 1D : (-1D))))).V;
return default;
}, 1, "", true);
FLAME_44 = ((V)("width:9px;height:13px;border-radius:50% 50% 50% 50%/60% 60% 40% 40%;background:radial-gradient(circle at 50% 70%,#fff6c8 0 25%,#ffb84a 55%,#ff5a2a);"));
PUFF_45 = ((V)("width:10px;height:10px;border-radius:50%;background:radial-gradient(circle at 35% 35%,#fff 0 40%,#f1e2ec);"));
SMOKE_46 = ((V)("width:10px;height:10px;border-radius:50%;background:radial-gradient(circle,#d8d0e0 0 40%,rgba(216,208,224,0) 72%);"));
DROP_47 = Fn((V _arrowThis1148, int _argc1141, V c_1147, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
return ((V)(JsStrBuf.Begin().S("width:4px;height:5px;border-radius:50% 50% 50% 50%/60% 60% 40% 40%;background:").V(c_1147).S(";").End()));
}, 1, "", true);
BUB_48 = ((V)("width:7px;height:7px;border-radius:50%;border:1.5px solid rgba(255,255,255,0.85);box-sizing:border-box;background:rgba(200,240,255,0.15);"));
RING_49 = Fn((V _arrowThis1156, int _argc1149, V c_1155, V _a1152, V _a1153, V _a1154, V[] _rest1150) => {
return ((V)(JsStrBuf.Begin().S("width:40px;height:10px;border-radius:50%;border:2px solid ").V(c_1155).S(";box-sizing:border-box;").End()));
}, 1, "", true);
spray_51 = Fn((V _arrowThis1174, int _argc1157, V i_1163, V n_1164, V d_1165, V x_1166, V[] _rest1158) => {
double a_1175 = 0;
V y_1167 = default;
V dur_1169 = default;
V v_1171 = default;
V wd_1173 = default;
y_1167 = (_argc1157 > 4 ? _rest1158[0] : V.Undef);
{ V _t1168 = (_argc1157 > 5 ? _rest1158[1] : V.Undef); if (_t1168.IsUndef) _t1168 = ((V)(0.6));
dur_1169 = _t1168; }
{ V _t1170 = (_argc1157 > 6 ? _rest1158[2] : V.Undef); if (_t1170.IsUndef) _t1170 = ((V)(60D));
v_1171 = _t1170; }
{ V _t1172 = (_argc1157 > 7 ? _rest1158[3] : V.Undef); if (_t1172.IsUndef) _t1172 = ((V)(2.4));
wd_1173 = _t1172; }
if ((LtN(d_1165, 0D) || Gt(d_1165, dur_1169))) {
return V.Null;
}
a_1175 = (((-System.Math.PI) / 2D) + (((ToNum(i_1163) / Max(1D, (ToNum(n_1164) - 1D))) - 0.5) * ToNum(wd_1173)));
return NewObj(3).Put("x", Add(x_1166, ((V)(((FdLibm.Cos(a_1175) * ToNum(v_1171)) * ToNum(d_1165)))))).Put("y", Add(Add(y_1167, ((V)((((FdLibm.Sin(a_1175) * ToNum(v_1171)) * 1.1) * ToNum(d_1165))))), ((V)(((150D * ToNum(d_1165)) * ToNum(d_1165)))))).Put("o", ((V)((1D - (ToNum(d_1165) / ToNum(dur_1169)))))).V;
return default;
}, 8, "", true);
toastOf_54 = Fn((V _arrowThis1183, int _argc1176, V u_1182, V _a1179, V _a1180, V _a1181, V[] _rest1177) => {
return ((V)((LtN(u_1182, 3D) ? (ToNum(u_1182) / 3D) : (LtN(u_1182, 4D) ? (1D - ToNum(Call(seg_38, V.Undef, u_1182, ((V)(3.15)), ((V)(3.5))))) : (LtN(u_1182, 7D) ? ((ToNum(u_1182) - 4D) / 3D) : (1D - ToNum(Call(seg_38, V.Undef, u_1182, ((V)(7D)), ((V)(7.35))))))))));
}, 1, "", true);
tf_55 = Fn((V _arrowThis1191, int _argc1184, V a_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
return ((V)((GtN(a_1190, 0.01) ? JsStrBuf.Begin().S("sepia(").V(InvokeC(((V)((0.6 * ToNum(a_1190)))), "toFixed", ref _ic[277], ((V)(2D)))).S(") saturate(").V(InvokeC(((V)((1D + (0.9 * ToNum(a_1190))))), "toFixed", ref _ic[278], ((V)(2D)))).S(") brightness(").V(InvokeC(((V)((1D - (0.14 * ToNum(a_1190))))), "toFixed", ref _ic[279], ((V)(2D)))).S(")").End() : "")));
}, 1, "", true);
PL_56 = 48D;
SIG_57 = NewObj(12).Put("mallow", NewObj(2).Put("m", Fn((V _self1192, int _argc1193, V u_1199, V x_1200, V y_1201, V _a1198, V[] _rest1194) => {
V bt_1202 = default;
V hp_1203 = default;
V f_1204 = default;
V j_1205 = default;
V q_1206 = default;
if (_self1192.IsNullish) _self1192 = GlobalV;
{ V _t1207 = Call(bp_43, V.Undef, u_1199);
if (_t1207.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1207));
{ V _t1208 = Get(_t1207, "bt");
bt_1202 = _t1208; }
{ V _t1209 = Get(_t1207, "hp");
hp_1203 = _t1209; } }
f_1204 = Call(tf_55, V.Undef, Call(toastOf_54, V.Undef, u_1199));
if (LtN(u_1199, 3D)) {
return NewObj(5).Put("x", Add(x_1200, ((V)((FdLibm.Sin(((ToNum(u_1199) * System.Math.PI) / 1.5)) * 6D))))).Put("y", ((V)((ToNum(y_1201) - (ToNum(hp_1203) * 4D))))).Put("v", Call(tw_42, V.Undef, u_1199, ((V)(4D)))).Put("r", ((V)((FdLibm.Sin((ToNum(bt_1202) * System.Math.PI)) * 5D)))).Put("f", f_1204).V;
}
if (LtN(u_1199, 4D)) {
V j_1210 = default;
V q_1211 = default;
double a_1212 = 0;
j_1210 = Call(arc_39, V.Undef, u_1199, ((V)(3D)), ((V)(3.9)), ((V)(30D)));
q_1211 = Add(Call(land_40, V.Undef, u_1199, ((V)(3.9))), (LtN(u_1199, 3.08) ? Call(seg_38, V.Undef, u_1199, ((V)(3D)), ((V)(3.04))) : ((V)(0D))));
a_1212 = (GtN(j_1210, 2D) ? 1D : 0D);
return NewObj(7).Put("x", x_1200).Put("y", ((V)((ToNum(y_1201) - ToNum(j_1210))))).Put("gy", y_1201).Put("v", ((V)("front"))).Put("sx", ((V)(((1D + (0.12 * ToNum(q_1211))) - (0.05 * a_1212))))).Put("sy", ((V)(((1D - (0.14 * ToNum(q_1211))) + (0.07 * a_1212))))).Put("f", f_1204).V;
}
if (LtN(u_1199, 7D)) {
return NewObj(4).Put("x", Add(x_1200, ((V)((FdLibm.Sin((((ToNum(u_1199) - 4D) * System.Math.PI) / 1.5)) * 10D))))).Put("y", ((V)((ToNum(y_1201) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1202) * System.Math.PI))) * 5D))))).Put("v", Call(tw_42, V.Undef, u_1199, ((V)(8D)))).Put("f", f_1204).V;
}
j_1205 = Call(arc_39, V.Undef, u_1199, ((V)(7D)), ((V)(7.5)), ((V)(18D)));
q_1206 = Call(land_40, V.Undef, u_1199, ((V)(7.5)));
return NewObj(7).Put("x", x_1200).Put("y", ((V)((ToNum(y_1201) - ToNum(j_1205))))).Put("gy", y_1201).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.12 * ToNum(q_1206)))))).Put("sy", ((V)((1D - (0.14 * ToNum(q_1206)))))).Put("f", f_1204).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1220, int _argc1213, V p_1219, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
return Call(FX_50, V.Undef, p_1219, Arr(Arr(((V)(3D)), FLAME_44, V.Null, Fn((V _arrowThis1230, int _argc1221, V i_1227, V u_1228, V s_1229, V _a1226, V[] _rest1222) => {
V a_1231 = default;
a_1231 = Call(toastOf_54, V.Undef, u_1228);
if (((LtN(a_1231, 0.05) || (GeN(u_1228, 3.1) && LtN(u_1228, 4D))) || GeN(u_1228, 7D))) {
return V.Null;
}
return NewObj(4).Put("x", Add(GetC(s_1229, "x", ref _ic[280]), ((V)(((ToNum(i_1227) - 1D) * 11D))))).Put("y", ((V)(((ToNum(GetC(s_1229, "y", ref _ic[281])) - 2D) - (System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(u_1228) * 13D))), i_1227)))) * 2D))))).Put("k", ((V)(((0.6 + (0.5 * ToNum(a_1231))) * (0.85 + (0.15 * FdLibm.Sin(((ToNum(u_1228) * 20D) + (ToNum(i_1227) * 2D))))))))).Put("o", ((V)((0.9 * ToNum(a_1231))))).V;
return default;
}, 3, "", true)), Arr(((V)(8D)), PUFF_45, V.Null, Fn((V _arrowThis1241, int _argc1232, V i_1238, V u_1239, V s_1240, V _a1237, V[] _rest1233) => {
double d_1242 = 0;
double a_1243 = 0;
d_1242 = (ToNum(u_1239) - (LtN(u_1239, 5D) ? 3.15 : 7.05));
if (((d_1242 < 0D) || (d_1242 > 0.8))) {
return V.Null;
}
a_1243 = (((ToNum(i_1238) / 8D) * System.Math.PI) * 2D);
return NewObj(4).Put("x", Add(GetC(s_1240, "x", ref _ic[282]), ((V)((FdLibm.Cos(a_1243) * (10D + (d_1242 * 40D))))))).Put("y", ((V)((((ToNum(GetC(s_1240, "y", ref _ic[283])) - 28D) + (FdLibm.Sin(a_1243) * (8D + (d_1242 * 24D)))) - (d_1242 * 10D))))).Put("k", ((V)((0.6 + (d_1242 * 1.2))))).Put("o", ((V)((1D - (d_1242 / 0.8))))).V;
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("frybo", NewObj(2).Put("m", Fn((V _self1244, int _argc1245, V u_1251, V x_1252, V y_1253, V _a1250, V[] _rest1246) => {
V hp_1254 = default;
V sq_1255 = default;
V j_1256 = default;
V q_1257 = default;
if (_self1244.IsNullish) _self1244 = GlobalV;
{ V _t1258 = Call(bp_43, V.Undef, u_1251);
if (_t1258.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1258));
{ V _t1259 = Get(_t1258, "hp");
hp_1254 = _t1259; }
{ V _t1260 = Get(_t1258, "sq");
sq_1255 = _t1260; } }
if (LtN(u_1251, 4D)) {
double d_1261 = 0;
d_1261 = ((FdLibm.Cos(((ToNum(u_1251) * System.Math.PI) / 2D)) >= 0D) ? 1D : (-1D));
return NewObj(6).Put("x", Add(x_1252, ((V)((16D * FdLibm.Sin(((ToNum(u_1251) * System.Math.PI) / 2D))))))).Put("y", ((V)((ToNum(y_1253) - (ToNum(hp_1254) * 3D))))).Put("v", ((V)(((d_1261 > 0D) ? "right" : "left")))).Put("r", ((V)(((d_1261 * 5D) * ToNum(hp_1254))))).Put("sx", ((V)((1D + (0.05 * ToNum(sq_1255)))))).Put("sy", ((V)((1D - (0.05 * ToNum(sq_1255)))))).V;
}
if (LtN(u_1251, 6D)) {
return NewObj(4).Put("x", x_1252).Put("y", ((V)((ToNum(y_1253) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1251) * 19D))) * 3D))))).Put("v", ((V)("front"))).Put("r", ((V)((FdLibm.Sin((ToNum(u_1251) * 38D)) * 6D)))).V;
}
if (LtN(u_1251, 7D)) {
double e_1262 = 0;
e_1262 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1251, ((V)(6D)), ((V)(7D))))));
return NewObj(4).Put("x", ((V)((ToNum(x_1252) - (8D * e_1262))))).Put("y", Add(y_1253, ((V)((2D * e_1262))))).Put("v", ((V)("front"))).Put("r", ((V)(((-30D) * e_1262)))).V;
}
j_1256 = Call(arc_39, V.Undef, u_1251, ((V)(7D)), ((V)(7.8)), ((V)(30D)));
q_1257 = Call(land_40, V.Undef, u_1251, ((V)(7.8)));
return NewObj(7).Put("x", x_1252).Put("y", ((V)((ToNum(y_1253) - ToNum(j_1256))))).Put("gy", y_1253).Put("v", ((V)("front"))).Put("r", ((V)(H1263((360D * ToNum(InvokeC(E_12, "io", ref _ic[284], Call(seg_38, V.Undef, u_1251, ((V)(7.02)), ((V)(7.78)))))))))).Put("sx", ((V)((1D + (0.12 * ToNum(q_1257)))))).Put("sy", ((V)((1D - (0.14 * ToNum(q_1257)))))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1271, int _argc1264, V p_1270, V _a1267, V _a1268, V _a1269, V[] _rest1265) => {
return Call(FX_50, V.Undef, p_1270, Arr(Arr(((V)(1D)), ((V)("width:10px;height:16px;")), ((V)("<svg viewBox=\"0 0 10 16\" width=\"10\" height=\"16\"><rect x=\"1\" y=\"4\" width=\"8\" height=\"11.5\" rx=\"2\" fill=\"#f4f4f8\" stroke=\"#8a94a6\" stroke-width=\"0.8\"></rect><rect x=\"1.5\" y=\"0.8\" width=\"7\" height=\"4\" rx=\"1.5\" fill=\"#b8c0cc\"></rect><circle cx=\"3.6\" cy=\"2.4\" r=\"0.6\" fill=\"#556\"></circle><circle cx=\"6.4\" cy=\"2.4\" r=\"0.6\" fill=\"#556\"></circle></svg>")), Fn((V _arrowThis1281, int _argc1272, V i_1278, V u_1279, V s_1280, V _a1277, V[] _rest1273) => {
return ((LtN(u_1279, 3.8) || GtN(u_1279, 6.1)) ? V.Null : NewObj(4).Put("x", Add(GetC(s_1280, "x", ref _ic[285]), ((V)(14D)))).Put("y", ((V)(((ToNum(GetC(s_1280, "y", ref _ic[286])) - 70D) + (FdLibm.Sin((ToNum(u_1279) * 38D)) * 3D))))).Put("r", ((V)((180D + (FdLibm.Sin((ToNum(u_1279) * 38D)) * 25D))))).Put("k", ((V)((1.3 * Min(1D, ((ToNum(u_1279) - 3.8) / 0.2), ((6.1 - ToNum(u_1279)) / 0.2)))))).V);
}, 3, "", true)), Arr(((V)(12D)), ((V)("width:2px;height:2px;border-radius:1px;background:#fff;")), V.Null, Fn((V _arrowThis1291, int _argc1282, V i_1288, V u_1289, V s_1290, V _a1287, V[] _rest1283) => {
double a_1292 = 0;
if ((LtN(u_1289, 4D) || GtN(u_1289, 6D))) {
return V.Null;
}
a_1292 = ((((ToNum(u_1289) - 4D) * 2.2) + (ToNum(i_1288) / 12D)) % 1D);
return NewObj(3).Put("x", Add(Add(GetC(s_1290, "x", ref _ic[287]), ((V)(13D))), ((V)((FdLibm.Sin((ToNum(i_1288) * 2.7)) * 7D))))).Put("y", ((V)(((ToNum(GetC(s_1290, "y", ref _ic[288])) - 60D) + (a_1292 * 28D))))).Put("o", ((V)((1D - (a_1292 * 0.5))))).V;
return default;
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:15px;height:10px;border-radius:2px 2px 6px 6px;background:linear-gradient(#e23030 0 40%,#fff 40% 55%,#f4f4f4 55%);box-shadow:0 1px 2px rgba(0,0,0,0.3);")), V.Null, Fn((V _arrowThis1302, int _argc1293, V i_1299, V u_1300, V s_1301, V _a1298, V[] _rest1294) => {
return ((LtN(u_1300, 5.7) || GtN(u_1300, 7.2)) ? V.Null : NewObj(3).Put("x", ((V)((ToNum(GetC(s_1301, "x", ref _ic[289])) - 22D)))).Put("y", ((V)((ToNum(GetC(s_1301, "y", ref _ic[290])) - 5D)))).Put("k", ((V)(Min(1D, ((ToNum(u_1300) - 5.7) / 0.2), ((7.2 - ToNum(u_1300)) / 0.2))))).V);
}, 3, "", true))));
}, 1, "fx", true)).V).Put("bunbun", NewObj(3).Put("sl", Arr(((V)(0D)), ((V)(0.505)), ((V)(0.685)), ((V)(1D)))).Put("m", Fn((V _self1303, int _argc1304, V u_1310, V x_1311, V y_1312, V _a1309, V[] _rest1305) => {
V bt_1313 = default;
V hp_1314 = default;
V sq_1315 = default;
V q_1316 = default;
if (_self1303.IsNullish) _self1303 = GlobalV;
{ V _t1317 = Call(bp_43, V.Undef, u_1310);
if (_t1317.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1317));
{ V _t1318 = Get(_t1317, "bt");
bt_1313 = _t1318; }
{ V _t1319 = Get(_t1317, "hp");
hp_1314 = _t1319; }
{ V _t1320 = Get(_t1317, "sq");
sq_1315 = _t1320; } }
if (LtN(u_1310, 2D)) {
return NewObj(6).Put("x", x_1311).Put("y", ((V)((ToNum(y_1312) - (ToNum(hp_1314) * 6D))))).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.06 * ToNum(sq_1315)))))).Put("sy", ((V)((1D - (0.07 * ToNum(sq_1315)))))).Put("sl", Arr(Arr(((V)(0D)), ((V)(((-ToNum(hp_1314)) * 2.5)))), Arr(((V)(0D)), ((V)((-ToNum(hp_1314))))), Arr(((V)(0D)), ((V)(0D))))).V;
}
if (LtN(u_1310, 4D)) {
double k2_1321 = 0;
double sp_1322 = 0;
double q_1323 = 0;
k2_1321 = ((ToNum(u_1310) - 2D) % 1D);
sp_1322 = FdLibm.Sin((System.Math.PI * k2_1321));
q_1323 = FdLibm.Exp(((-k2_1321) * 9D));
return NewObj(8).Put("x", x_1311).Put("y", ((V)((ToNum(y_1312) - (sp_1322 * 24D))))).Put("gy", y_1312).Put("v", ((V)("front"))).Put("r", ((V)((((NumTruthy((System.Math.Floor((ToNum(u_1310) - 2D)) % 2D)) ? 1D : (-1D)) * 8D) * sp_1322)))).Put("sx", ((V)((1D + (0.12 * q_1323))))).Put("sy", ((V)((1D - (0.14 * q_1323))))).Put("sl", Arr(Arr(((V)(0D)), ((V)(((-sp_1322) * 13D)))), Arr(((V)(0D)), ((V)(((-sp_1322) * 5.5)))), Arr(((V)(0D)), ((V)(0D))))).V;
}
if (LtN(u_1310, 6D)) {
double w_1324 = 0;
w_1324 = FdLibm.Sin((ToNum(bt_1313) * System.Math.PI));
return NewObj(4).Put("x", Add(x_1311, ((V)((w_1324 * 3D))))).Put("y", ((V)((ToNum(y_1312) - (ToNum(hp_1314) * 3D))))).Put("v", ((V)("front"))).Put("sl", Arr(Arr(((V)((w_1324 * 9D))), ((V)(((-1.5) * ToNum(hp_1314))))), Arr(((V)(((-w_1324) * 9D))), ((V)(0D))), Arr(((V)((w_1324 * 4D))), ((V)(0D))))).V;
}
if (LtN(u_1310, 7.2)) {
double sp_1325 = 0;
sp_1325 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1310, ((V)(6D)), ((V)(7.2))))));
return NewObj(5).Put("x", x_1311).Put("y", ((V)((ToNum(y_1312) - (sp_1325 * 34D))))).Put("gy", y_1312).Put("v", Call(tw_42, V.Undef, ((V)((ToNum(u_1310) - 6D))), ((V)(8D)))).Put("sl", Arr(Arr(((V)(0D)), ((V)(((-sp_1325) * 16D)))), Arr(((V)(0D)), ((V)(((-sp_1325) * 7D)))), Arr(((V)(0D)), ((V)(0D))))).V;
}
q_1316 = Call(land_40, V.Undef, u_1310, ((V)(7.2)), ((V)(5D)));
return NewObj(6).Put("x", x_1311).Put("y", y_1312).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.22 * ToNum(q_1316)))))).Put("sy", ((V)((1D - (0.26 * ToNum(q_1316)))))).Put("sl", Arr(Arr(((V)(0D)), ((V)((2D * ToNum(q_1316))))), Arr(((V)(0D)), q_1316), Arr(((V)(0D)), ((V)(0D))))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1333, int _argc1326, V p_1332, V _a1329, V _a1330, V _a1331, V[] _rest1327) => {
return Call(FX_50, V.Undef, p_1332, Arr(Arr(((V)(1D)), Call(RING_49, V.Undef, ((V)("rgba(255,240,200,0.9)"))), V.Null, Fn((V _arrowThis1343, int _argc1334, V i_1340, V u_1341, V s_1342, V _a1339, V[] _rest1335) => {
double d_1344 = 0;
d_1344 = (ToNum(u_1341) - 7.2);
return (((d_1344 < 0D) || (d_1344 > 0.6)) ? V.Null : NewObj(4).Put("x", GetC(s_1342, "x", ref _ic[291])).Put("y", GetC(s_1342, "y", ref _ic[292])).Put("k", ((V)((1D + (d_1344 * 3D))))).Put("o", ((V)((1D - (d_1344 / 0.6))))).V);
return default;
}, 3, "", true)), Arr(((V)(6D)), ((V)("width:4px;height:3px;border-radius:50%;background:#fff3c4;")), V.Null, Fn((V _arrowThis1354, int _argc1345, V i_1351, V u_1352, V s_1353, V _a1350, V[] _rest1346) => {
return Call(spray_51, V.Undef, i_1351, ((V)(6D)), ((V)((ToNum(u_1352) - 7.2))), GetC(s_1353, "x", ref _ic[293]), ((V)((ToNum(GetC(s_1353, "y", ref _ic[294])) - 4D))), ((V)(0.55)), ((V)(70D)), ((V)(2.8)));
}, 3, "", true))));
}, 1, "fx", true)).V).Put("finn", NewObj(2).Put("m", Fn((V _self1355, int _argc1356, V u_1362, V x_1363, V y_1364, V _a1361, V[] _rest1357) => {
V bt_1365 = default;
double e_1366 = 0;
if (_self1355.IsNullish) _self1355 = GlobalV;
{ V _t1367 = Call(bp_43, V.Undef, u_1362);
if (_t1367.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1367));
{ V _t1368 = Get(_t1367, "bt");
bt_1365 = _t1368; } }
if (LtN(u_1362, 3D)) {
double ph_1369 = 0;
ph_1369 = (((ToNum(u_1362) * System.Math.PI) * 2D) / 3D);
return NewObj(4).Put("x", Add(x_1363, ((V)((FdLibm.Sin(ph_1369) * 14D))))).Put("y", ((V)((ToNum(y_1364) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1365) * System.Math.PI))) * 6D))))).Put("v", ((V)(((FdLibm.Cos(ph_1369) >= 0D) ? "right" : "left")))).Put("r", ((V)((FdLibm.Sin((ToNum(bt_1365) * System.Math.PI)) * 10D)))).V;
}
if (LtN(u_1362, 5D)) {
double j_1370 = 0;
V q_1371 = default;
j_1370 = (FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1362, ((V)(3D)), ((V)(5D)))))) * 56D);
q_1371 = (LtN(u_1362, 3.08) ? Call(seg_38, V.Undef, u_1362, ((V)(3D)), ((V)(3.04))) : ((V)(0D)));
return NewObj(7).Put("x", x_1363).Put("y", ((V)((ToNum(y_1364) - j_1370)))).Put("gy", y_1364).Put("v", ((V)("right"))).Put("r", ((V)(H1263(((-360D) * ToNum(InvokeC(E_12, "io", ref _ic[295], Call(seg_38, V.Undef, u_1362, ((V)(3.15)), ((V)(4.85)))))))))).Put("sx", ((V)((1D + (0.12 * ToNum(q_1371)))))).Put("sy", ((V)((1D - (0.14 * ToNum(q_1371)))))).V;
}
if (LtN(u_1362, 7D)) {
double e_1372 = 0;
V q_1373 = default;
e_1372 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1362, ((V)(5D)), ((V)(7D))))));
q_1373 = Call(land_40, V.Undef, u_1362, ((V)(5D)));
return NewObj(7).Put("x", Add(x_1363, ((V)((18D * e_1372))))).Put("y", ((V)(((ToNum(y_1364) - (8D * e_1372)) - ((System.Math.Abs(FdLibm.Sin((ToNum(u_1362) * 16D))) * 3D) * e_1372))))).Put("gy", y_1364).Put("v", ((V)("left"))).Put("r", ((V)(((6D * FdLibm.Sin((ToNum(u_1362) * 16D))) * e_1372)))).Put("sx", ((V)((1D + (0.12 * ToNum(q_1373)))))).Put("sy", ((V)((1D - (0.14 * ToNum(q_1373)))))).V;
}
e_1366 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1362, ((V)(7D)), ((V)(7.9))))));
return NewObj(5).Put("x", x_1363).Put("y", y_1364).Put("v", ((V)("front"))).Put("r", ((V)((20D * e_1366)))).Put("sy", ((V)((1D - (0.05 * e_1366))))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1381, int _argc1374, V p_1380, V _a1377, V _a1378, V _a1379, V[] _rest1375) => {
return Call(FX_50, V.Undef, p_1380, Arr(Arr(((V)(9D)), Call(DROP_47, V.Undef, ((V)("#bff4ff"))), V.Null, Fn((V _arrowThis1391, int _argc1382, V i_1388, V u_1389, V s_1390, V _a1387, V[] _rest1383) => {
return Call(spray_51, V.Undef, i_1388, ((V)(9D)), ((V)((ToNum(u_1389) - (LtN(u_1389, 4.5) ? 3D : 5D)))), GetC(s_1390, "x", ref _ic[296]), ((V)((ToNum((GetC(s_1390, "gy", ref _ic[297]) is var _t1392 && !_t1392.IsNullish ? _t1392 : GetC(s_1390, "y", ref _ic[298]))) - 2D))), ((V)(0.7)), ((V)(64D)));
}, 3, "", true)), Arr(((V)(1D)), Call(RING_49, V.Undef, ((V)("rgba(220,250,255,0.9)"))), V.Null, Fn((V _arrowThis1402, int _argc1393, V i_1399, V u_1400, V s_1401, V _a1398, V[] _rest1394) => {
double d_1403 = 0;
d_1403 = (ToNum(u_1400) - (LtN(u_1400, 4.5) ? 3D : 5D));
return (((d_1403 < 0D) || (d_1403 > 0.6)) ? V.Null : NewObj(4).Put("x", GetC(s_1401, "x", ref _ic[299])).Put("y", (GetC(s_1401, "gy", ref _ic[300]) is var _t1404 && !_t1404.IsNullish ? _t1404 : GetC(s_1401, "y", ref _ic[301]))).Put("k", ((V)((1D + (d_1403 * 2.5))))).Put("o", ((V)((1D - (d_1403 / 0.6))))).V);
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("octo", NewObj(2).Put("m", Fn((V _self1405, int _argc1406, V u_1412, V x_1413, V y_1414, V _a1411, V[] _rest1407) => {
V hp_1415 = default;
double e_1416 = 0;
if (_self1405.IsNullish) _self1405 = GlobalV;
{ V _t1417 = Call(bp_43, V.Undef, u_1412);
if (_t1417.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1417));
{ V _t1418 = Get(_t1417, "hp");
hp_1415 = _t1418; } }
if (LtN(u_1412, 3D)) {
double w_1419 = 0;
double z_1420 = 0;
w_1419 = FdLibm.Sin((ToNum(u_1412) * System.Math.PI));
z_1420 = FdLibm.Sin(((ToNum(u_1412) * 2D) * System.Math.PI));
return NewObj(6).Put("x", Add(x_1413, ((V)((w_1419 * 8D))))).Put("y", ((V)((ToNum(y_1414) - (ToNum(hp_1415) * 2D))))).Put("v", ((V)("front"))).Put("r", ((V)((w_1419 * 16D)))).Put("sx", ((V)((1D + (0.06 * z_1420))))).Put("sy", ((V)((1D - (0.06 * z_1420))))).V;
}
if (LtN(u_1412, 3.5)) {
V e_1421 = default;
e_1421 = Call(seg_38, V.Undef, u_1412, ((V)(3D)), ((V)(3.5)));
return NewObj(5).Put("x", x_1413).Put("y", y_1414).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.16 * ToNum(e_1421)))))).Put("sy", ((V)((1D - (0.22 * ToNum(e_1421)))))).V;
}
if (LtN(u_1412, 4.2)) {
V e_1422 = default;
e_1422 = InvokeC(E_12, "out", ref _ic[302], Call(seg_38, V.Undef, u_1412, ((V)(3.5)), ((V)(4.2))));
return NewObj(6).Put("x", x_1413).Put("y", ((V)((ToNum(y_1414) - (70D * ToNum(e_1422)))))).Put("gy", y_1414).Put("v", ((V)("front"))).Put("sx", ((V)(0.9))).Put("sy", ((V)((1.18 - (0.18 * ToNum(e_1422)))))).V;
}
if (LtN(u_1412, 6.2)) {
V e_1423 = default;
e_1423 = InvokeC(E_12, "io", ref _ic[303], Call(seg_38, V.Undef, u_1412, ((V)(4.2)), ((V)(6.2))));
return NewObj(7).Put("x", Add(x_1413, ((V)((FdLibm.Sin((ToNum(u_1412) * 3D)) * 6D))))).Put("y", ((V)((ToNum(y_1414) - (70D * (1D - ToNum(e_1423))))))).Put("gy", y_1414).Put("v", ((V)("front"))).Put("r", ((V)((FdLibm.Sin((ToNum(u_1412) * 3D)) * 8D)))).Put("sx", ((V)((1.14 - (0.14 * ToNum(e_1423)))))).Put("sy", ((V)((0.9 + (0.1 * ToNum(e_1423)))))).V;
}
if (LtN(u_1412, 7D)) {
V e_1424 = default;
e_1424 = Call(seg_38, V.Undef, u_1412, ((V)(6.2)), ((V)(6.5)));
return NewObj(4).Put("x", ((V)((ToNum(x_1413) - (10D * ToNum(e_1424)))))).Put("y", y_1414).Put("v", ((V)("left"))).Put("r", ((V)(((-18D) * ToNum(e_1424))))).V;
}
e_1416 = (ToNum(Call(seg_38, V.Undef, u_1412, ((V)(7D)), ((V)(7.3)))) * (1D - ToNum(Call(seg_38, V.Undef, u_1412, ((V)(7.7)), ((V)(8D))))));
return NewObj(4).Put("x", ((V)((((ToNum(x_1413) - 10D) + (20D * ToNum(Call(seg_38, V.Undef, u_1412, ((V)(7D)), ((V)(7.3)))))) - (10D * ToNum(Call(seg_38, V.Undef, u_1412, ((V)(7.7)), ((V)(8D))))))))).Put("y", y_1414).Put("v", ((V)((LtN(u_1412, 7.7) ? "right" : "front")))).Put("r", ((V)((18D * e_1416)))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1432, int _argc1425, V p_1431, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
return Call(FX_50, V.Undef, p_1431, Arr(Arr(((V)(7D)), ((V)("width:14px;height:14px;border-radius:50%;background:radial-gradient(circle,#3a2050 0 45%,rgba(58,32,80,0) 70%);")), V.Null, Fn((V _arrowThis1442, int _argc1433, V i_1439, V u_1440, V s_1441, V _a1438, V[] _rest1434) => {
double d_1443 = 0;
double a_1444 = 0;
d_1443 = (ToNum(u_1440) - 3.5);
if (((d_1443 < 0D) || (d_1443 > 1.2))) {
return V.Null;
}
a_1444 = (((ToNum(i_1439) / 7D) * System.Math.PI) * 2D);
return NewObj(4).Put("x", Add(GetC(s_1441, "x", ref _ic[304]), ((V)((FdLibm.Cos(a_1444) * (6D + (d_1443 * 22D))))))).Put("y", ((V)((((ToNum((GetC(s_1441, "gy", ref _ic[305]) is var _t1445 && !_t1445.IsNullish ? _t1445 : GetC(s_1441, "y", ref _ic[306]))) - 10D) + (FdLibm.Sin(a_1444) * (4D + (d_1443 * 12D)))) + (d_1443 * 6D))))).Put("k", ((V)((0.8 + (d_1443 * 1.6))))).Put("o", ((V)(((1D - (d_1443 / 1.2)) * 0.85)))).V;
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("marina", NewObj(2).Put("m", Fn((V _self1446, int _argc1447, V u_1453, V x_1454, V y_1455, V _a1452, V[] _rest1448) => {
V bt_1456 = default;
V f_1457 = default;
if (_self1446.IsNullish) _self1446 = GlobalV;
{ V _t1458 = Call(bp_43, V.Undef, u_1453);
if (_t1458.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1458));
{ V _t1459 = Get(_t1458, "bt");
bt_1456 = _t1459; }
{ V _t1460 = Get(_t1458, "f");
f_1457 = _t1460; } }
if (LtN(u_1453, 3D)) {
double ph_1461 = 0;
ph_1461 = (((ToNum(u_1453) * System.Math.PI) * 2D) / 3D);
return NewObj(4).Put("x", Add(x_1454, ((V)((FdLibm.Sin(ph_1461) * 12D))))).Put("y", ((V)((ToNum(y_1455) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1456) * System.Math.PI))) * 5D))))).Put("v", ((V)("front"))).Put("r", ((V)(((-FdLibm.Sin(ph_1461)) * 10D)))).V;
}
if (LtN(u_1453, 5.5)) {
double e_1462 = 0;
e_1462 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1453, ((V)(3D)), ((V)(5.5))))));
return NewObj(4).Put("x", x_1454).Put("y", ((V)((ToNum(y_1455) - (16D * e_1462))))).Put("gy", y_1455).Put("v", Call(tw_42, V.Undef, ((V)((ToNum(u_1453) - 3D))), ((V)(6D)))).V;
}
if (LtN(u_1453, 7D)) {
double s_1463 = 0;
s_1463 = (NumTruthy((System.Math.Floor(ToNum(bt_1456)) % 2D)) ? 1D : (-1D));
return NewObj(5).Put("x", x_1454).Put("y", ((V)((ToNum(y_1455) - (FdLibm.Sin((System.Math.PI * ToNum(f_1457))) * 8D))))).Put("gy", y_1455).Put("v", ((V)("front"))).Put("r", ((V)(((s_1463 * 14D) * FdLibm.Sin((System.Math.PI * ToNum(f_1457))))))).V;
}
return NewObj(4).Put("x", x_1454).Put("y", ((V)((ToNum(y_1455) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1453) * 4D))) * 2D))))).Put("v", ((V)("front"))).Put("r", ((V)((4D * FdLibm.Sin((ToNum(u_1453) * 3D)))))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1471, int _argc1464, V p_1470, V _a1467, V _a1468, V _a1469, V[] _rest1465) => {
return Call(FX_50, V.Undef, p_1470, Arr(Arr(((V)(8D)), BUB_48, V.Null, Fn((V _arrowThis1481, int _argc1472, V i_1478, V u_1479, V s_1480, V _a1477, V[] _rest1473) => {
double a_1482 = 0;
V fr_1483 = default;
if ((LtN(u_1479, 3D) || GtN(u_1479, 5.5))) {
return V.Null;
}
a_1482 = ((ToNum(u_1479) * 5D) + (((ToNum(i_1478) / 8D) * System.Math.PI) * 2D));
fr_1483 = ((FdLibm.Sin(a_1482) > 0D) ? V.True : V.False);
return NewObj(4).Put("x", Add(GetC(s_1480, "x", ref _ic[307]), ((V)((FdLibm.Cos(a_1482) * 30D))))).Put("y", ((V)((((ToNum(GetC(s_1480, "y", ref _ic[308])) - 22D) + (FdLibm.Sin(a_1482) * 8D)) - ((ToNum(u_1479) - 3D) * 4D))))).Put("k", ((V)(0.9))).Put("o", ((V)(((Truthy(fr_1483) ? 0.95 : 0.4) * Min(1D, ((ToNum(u_1479) - 3D) / 0.3), ((5.5 - ToNum(u_1479)) / 0.3)))))).V;
return default;
}, 3, "", true)), Arr(((V)(6D)), BUB_48, V.Null, Fn((V _arrowThis1493, int _argc1484, V i_1490, V u_1491, V s_1492, V _a1489, V[] _rest1485) => {
double a_1494 = 0;
if (LtN(u_1491, 7D)) {
return V.Null;
}
a_1494 = ((((ToNum(u_1491) - 7D) * 1.3) + (ToNum(i_1490) / 6D)) % 1D);
return NewObj(4).Put("x", Add(Add(GetC(s_1492, "x", ref _ic[309]), ((V)(4D))), ((V)((FdLibm.Sin(((ToNum(i_1490) * 2D) + (ToNum(u_1491) * 4D))) * 4D))))).Put("y", ((V)(((ToNum(GetC(s_1492, "y", ref _ic[310])) - 34D) - (a_1494 * 50D))))).Put("k", ((V)((0.6 + (a_1494 * 0.8))))).Put("o", ((V)(((1D - a_1494) * Min(1D, ((ToNum(u_1491) - 7D) / 0.2)))))).V;
return default;
}, 3, "", true)), Arr(((V)(4D)), Call(DROP_47, V.Undef, ((V)("#bff4ff"))), V.Null, Fn((V _arrowThis1504, int _argc1495, V i_1501, V u_1502, V s_1503, V _a1500, V[] _rest1496) => {
double d_1505 = 0;
double sd_1506 = 0;
if ((LtN(u_1502, 5.5) || GeN(u_1502, 7D))) {
return V.Null;
}
d_1505 = ((ToNum(u_1502) - 5.5) % B_34);
sd_1506 = (NumTruthy((System.Math.Floor(((ToNum(u_1502) - 5.5) / B_34)) % 2D)) ? 1D : (-1D));
return Call(spray_51, V.Undef, i_1501, ((V)(4D)), ((V)(d_1505)), Add(GetC(s_1503, "x", ref _ic[311]), ((V)((sd_1506 * 16D)))), ((V)((ToNum(GetC(s_1503, "y", ref _ic[312])) - 6D))), ((V)(0.45)), ((V)(50D)), ((V)(1.6)));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("pina", NewObj(2).Put("m", Fn((V _self1507, int _argc1508, V u_1514, V x_1515, V y_1516, V _a1513, V[] _rest1509) => {
V bt_1517 = default;
V hp_1518 = default;
V sq_1519 = default;
V j_1520 = default;
V q_1521 = default;
if (_self1507.IsNullish) _self1507 = GlobalV;
{ V _t1522 = Call(bp_43, V.Undef, u_1514);
if (_t1522.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1522));
{ V _t1523 = Get(_t1522, "bt");
bt_1517 = _t1523; }
{ V _t1524 = Get(_t1522, "hp");
hp_1518 = _t1524; }
{ V _t1525 = Get(_t1522, "sq");
sq_1519 = _t1525; } }
if (LtN(u_1514, 4D)) {
double w_1526 = 0;
double z_1527 = 0;
w_1526 = FdLibm.Sin((ToNum(u_1514) * System.Math.PI));
z_1527 = FdLibm.Sin(((ToNum(u_1514) * 2D) * System.Math.PI));
return NewObj(6).Put("x", Add(x_1515, ((V)((w_1526 * 9D))))).Put("y", ((V)((ToNum(y_1516) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1517) * System.Math.PI))) * 2D))))).Put("v", ((V)("front"))).Put("r", ((V)(((-w_1526) * 11D)))).Put("sx", ((V)((1D + (0.04 * z_1527))))).Put("sy", ((V)((1D - (0.03 * z_1527))))).V;
}
if (LtN(u_1514, 5D)) {
return NewObj(4).Put("x", x_1515).Put("y", ((V)((ToNum(y_1516) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1514) * 20D))) * 3D))))).Put("v", ((V)("front"))).Put("r", ((V)((FdLibm.Sin((ToNum(u_1514) * 40D)) * 7D)))).V;
}
if (LtN(u_1514, 7D)) {
return NewObj(5).Put("x", x_1515).Put("y", ((V)((ToNum(y_1516) - (ToNum(hp_1518) * 6D))))).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.1 * ToNum(sq_1519)))))).Put("sy", ((V)((1D - (0.12 * ToNum(sq_1519)))))).V;
}
j_1520 = Call(arc_39, V.Undef, u_1514, ((V)(7D)), ((V)(7.8)), ((V)(30D)));
q_1521 = Call(land_40, V.Undef, u_1514, ((V)(7.8)));
return NewObj(7).Put("x", x_1515).Put("y", ((V)((ToNum(y_1516) - ToNum(j_1520))))).Put("gy", y_1516).Put("v", ((V)("front"))).Put("r", ((V)(H1263((360D * ToNum(InvokeC(E_12, "io", ref _ic[313], Call(seg_38, V.Undef, u_1514, ((V)(7.02)), ((V)(7.78)))))))))).Put("sx", ((V)((1D + (0.12 * ToNum(q_1521)))))).Put("sy", ((V)((1D - (0.14 * ToNum(q_1521)))))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1535, int _argc1528, V p_1534, V _a1531, V _a1532, V _a1533, V[] _rest1529) => {
return Call(FX_50, V.Undef, p_1534, Arr(Arr(((V)(8D)), ((V)("width:6px;height:10px;border-radius:50% 0;background:#4ab04a;")), V.Null, Fn((V _arrowThis1545, int _argc1536, V i_1542, V u_1543, V s_1544, V _a1541, V[] _rest1537) => {
double d_1546 = 0;
double a_1547 = 0;
d_1546 = (ToNum(u_1543) - 4D);
if (((d_1546 < 0D) || (d_1546 > 1.4))) {
return V.Null;
}
a_1547 = (((-System.Math.PI) / 2D) + (((ToNum(i_1542) / 7D) - 0.5) * 2.6));
return NewObj(4).Put("x", Add(GetC(s_1544, "x", ref _ic[314]), ((V)(((FdLibm.Cos(a_1547) * 50D) * d_1546))))).Put("y", ((V)((((ToNum(GetC(s_1544, "y", ref _ic[315])) - (54D * ToNum((GetC(s_1544, "k", ref _ic[316]) is var _t1548 && Truthy(_t1548) ? _t1548 : ((V)(1D)))))) + ((FdLibm.Sin(a_1547) * 55D) * d_1546)) + ((70D * d_1546) * d_1546))))).Put("r", ((V)(((d_1546 * 400D) + (ToNum(i_1542) * 40D))))).Put("o", ((V)((1D - (d_1546 / 1.4))))).V;
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("berri", NewObj(2).Put("m", Fn((V _self1549, int _argc1550, V u_1556, V x_1557, V y_1558, V _a1555, V[] _rest1551) => {
V hp_1559 = default;
V sq_1560 = default;
V s2_1561 = default;
if (_self1549.IsNullish) _self1549 = GlobalV;
{ V _t1562 = Call(bp_43, V.Undef, u_1556);
if (_t1562.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1562));
{ V _t1563 = Get(_t1562, "hp");
hp_1559 = _t1563; }
{ V _t1564 = Get(_t1562, "sq");
sq_1560 = _t1564; }
{ V _t1565 = Get(_t1562, "s2");
s2_1561 = _t1565; } }
if (LtN(u_1556, 3D)) {
return NewObj(7).Put("x", x_1557).Put("y", ((V)((ToNum(y_1558) - (ToNum(hp_1559) * 12D))))).Put("gy", y_1558).Put("v", ((V)("front"))).Put("r", ((V)(((ToNum(s2_1561) * 4D) * ToNum(hp_1559))))).Put("sx", ((V)((1D + (0.15 * ToNum(sq_1560)))))).Put("sy", ((V)((1D - (0.16 * ToNum(sq_1560)))))).V;
}
if (LtN(u_1556, 5D)) {
return NewObj(4).Put("x", x_1557).Put("y", ((V)((ToNum(y_1558) - (6D * FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1556, ((V)(3D)), ((V)(5D))))))))))).Put("gy", y_1558).Put("v", Call(tw_42, V.Undef, ((V)((ToNum(u_1556) - 3D))), ((V)(8D)))).V;
}
if (LtN(u_1556, 5.6)) {
V e_1566 = default;
e_1566 = InvokeC(E_12, "out", ref _ic[317], Call(seg_38, V.Undef, u_1556, ((V)(5D)), ((V)(5.6))));
return NewObj(5).Put("x", x_1557).Put("y", y_1558).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.2 * ToNum(e_1566)))))).Put("sy", ((V)((1D - (0.3 * ToNum(e_1566)))))).V;
}
if (LtN(u_1556, 6.4)) {
return NewObj(6).Put("x", x_1557).Put("y", ((V)((ToNum(y_1558) - ToNum(Call(arc_39, V.Undef, u_1556, ((V)(5.6)), ((V)(6.4)), ((V)(34D)))))))).Put("gy", y_1558).Put("v", ((V)("front"))).Put("sx", ((V)(0.94))).Put("sy", ((V)(1.08))).V;
}
if (LtN(u_1556, 7.2)) {
double e_1567 = 0;
V q_1568 = default;
e_1567 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1556, ((V)(6.4)), ((V)(7.2))))));
q_1568 = Call(land_40, V.Undef, u_1556, ((V)(6.4)));
return NewObj(6).Put("x", x_1557).Put("y", y_1558).Put("v", ((V)("front"))).Put("r", ((V)(((-8D) * e_1567)))).Put("sx", ((V)((1D + (0.15 * ToNum(q_1568)))))).Put("sy", ((V)(((1D - (0.1 * e_1567)) - (0.15 * ToNum(q_1568)))))).V;
}
return NewObj(3).Put("x", x_1557).Put("y", ((V)((ToNum(y_1558) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1556) * 6D))) * 3D))))).Put("v", ((V)("front"))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1576, int _argc1569, V p_1575, V _a1572, V _a1573, V _a1574, V[] _rest1570) => {
return Call(FX_50, V.Undef, p_1575, Arr(Arr(((V)(5D)), Call(DROP_47, V.Undef, ((V)("#ff3a5a"))), V.Null, Fn((V _arrowThis1586, int _argc1577, V i_1583, V u_1584, V s_1585, V _a1582, V[] _rest1578) => {
double d_1587 = 0;
d_1587 = (LtN(u_1584, 3D) ? (ToNum(u_1584) % B_34) : (ToNum(u_1584) - 6.4));
return Call(spray_51, V.Undef, i_1583, ((V)(5D)), ((V)(d_1587)), GetC(s_1585, "x", ref _ic[318]), ((V)((ToNum((GetC(s_1585, "gy", ref _ic[319]) is var _t1588 && !_t1588.IsNullish ? _t1588 : GetC(s_1585, "y", ref _ic[320]))) - 3D))), ((V)(0.42)), ((V)(55D)));
return default;
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:12px;height:11px;")), ((V)("<svg viewBox=\"0 0 10 9\" width=\"12\" height=\"11\"><path d=\"M5 9 L1 5 A2.4 2.4 0 0 1 5 2 A2.4 2.4 0 0 1 9 5Z\" fill=\"#ff4a7a\"></path></svg>")), Fn((V _arrowThis1598, int _argc1589, V i_1595, V u_1596, V s_1597, V _a1594, V[] _rest1590) => {
double d_1599 = 0;
d_1599 = (ToNum(u_1596) - 7.2);
return ((d_1599 < 0D) ? V.Null : NewObj(4).Put("x", GetC(s_1597, "x", ref _ic[321])).Put("y", ((V)(((ToNum(GetC(s_1597, "y", ref _ic[322])) - (62D * ToNum((GetC(s_1597, "k", ref _ic[323]) is var _t1600 && Truthy(_t1600) ? _t1600 : ((V)(1D)))))) - (d_1599 * 20D))))).Put("k", ((V)((0.6 + (d_1599 * 0.9))))).Put("o", ((V)(Min(1D, (d_1599 / 0.15))))).V);
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("peachy", NewObj(3).Put("nmY", ((V)(112D))).Put("m", Fn((V _self1601, int _argc1602, V u_1608, V x_1609, V y_1610, V ch_1611, V[] _rest1603) => {
double e_1612 = 0;
if (_self1601.IsNullish) _self1601 = GlobalV;
if (Truthy(ch_1611)) {
u_1608 = ((V)((3.45 + (ToNum(u_1608) % 4.55))));
}
if (LtN(u_1608, 0.6)) {
V e_1613 = default;
e_1613 = InvokeC(E_12, "out", ref _ic[324], Call(seg_38, V.Undef, u_1608, ((V)(0D)), ((V)(0.6))));
return NewObj(7).Put("x", x_1609).Put("px", x_1609).Put("y", Call(lerp_29, V.Undef, y_1610, ((V)((28D + PL_56))), e_1613)).Put("gy", y_1610).Put("v", ((V)("front"))).Put("sx", ((V)(0.95))).Put("sy", ((V)(1.06))).V;
}
if (LtN(u_1608, 3D)) {
double a_1614 = 0;
double ar_1615 = 0;
V b_1616 = default;
a_1614 = ((FdLibm.Sin(((ToNum(u_1608) - 0.6) * 3.4)) * 16D) * Min(1D, ((ToNum(u_1608) - 0.6) / 0.4)));
ar_1615 = ((a_1614 * System.Math.PI) / 180D);
b_1616 = Call(seg_38, V.Undef, u_1608, ((V)(0.6)), ((V)(3D)));
return NewObj(7).Put("x", ((V)((ToNum(x_1609) - (PL_56 * FdLibm.Sin(ar_1615)))))).Put("px", x_1609).Put("y", ((V)((28D + (PL_56 * FdLibm.Cos(ar_1615)))))).Put("gy", y_1610).Put("v", ((V)("front"))).Put("r", ((V)(a_1614))).Put("f", ((V)(JsStrBuf.Begin().S("saturate(").V(InvokeC(((V)((1D + (0.5 * ToNum(b_1616))))), "toFixed", ref _ic[325], ((V)(2D)))).S(") hue-rotate(").V(InvokeC(((V)(((-12D) * ToNum(b_1616)))), "toFixed", ref _ic[326], ((V)(0D)))).S("deg)").End()))).V;
}
if (LtN(u_1608, 3.45)) {
V e_1617 = default;
e_1617 = InvokeC(E_12, "in", ref _ic[327], Call(seg_38, V.Undef, u_1608, ((V)(3D)), ((V)(3.45))));
return NewObj(7).Put("x", x_1609).Put("px", x_1609).Put("y", Call(lerp_29, V.Undef, ((V)((28D + PL_56))), y_1610, e_1617)).Put("gy", y_1610).Put("v", ((V)("front"))).Put("sx", ((V)(0.94))).Put("sy", ((V)(1.08))).V;
}
if (LtN(u_1608, 5D)) {
V j_1618 = default;
double q_1619 = 0;
j_1618 = ((V)(0D));
q_1619 = 0D;
InvokeC(Arr(Arr(((V)(3.45)), ((V)(3.95)), ((V)(12D))), Arr(((V)(3.95)), ((V)(4.35)), ((V)(6D))), Arr(((V)(4.35)), ((V)(4.65)), ((V)(3D)))), "forEach", ref _ic[328], Fn((V _arrowThis1633, int _argc1620, V _a1622, V _a1623, V _a1624, V _a1625, V[] _rest1621) => {
V a_1628 = default;
V b_1630 = default;
V h_1632 = default;
{ V _t1626 = ListOf(_a1622);
{ V _t1627 = GetIdx(_t1626, 0D);
a_1628 = _t1627; }
{ V _t1629 = GetIdx(_t1626, 1D);
b_1630 = _t1629; }
{ V _t1631 = GetIdx(_t1626, 2D);
h_1632 = _t1631; }
}
j_1618 = Add(j_1618, Call(arc_39, V.Undef, u_1608, a_1628, b_1630, h_1632));
if (Ge(u_1608, a_1628)) {
q_1619 = Max(q_1619, ((FdLibm.Exp(((-(ToNum(u_1608) - ToNum(a_1628))) * 12D)) * ToNum(h_1632)) / 12D));
}
return default;
}, 1, "", true));
return NewObj(7).Put("x", x_1609).Put("px", x_1609).Put("y", ((V)((ToNum(y_1610) - ToNum(j_1618))))).Put("gy", y_1610).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.2 * q_1619))))).Put("sy", ((V)((1D - (0.24 * q_1619))))).V;
}
if (LtN(u_1608, 7D)) {
double w_1634 = 0;
w_1634 = (ToNum(u_1608) - 5D);
return NewObj(5).Put("x", Add(x_1609, ((V)((FdLibm.Sin((w_1634 * System.Math.PI)) * 14D))))).Put("px", x_1609).Put("y", ((V)((ToNum(y_1610) - (System.Math.Abs(FdLibm.Sin(((w_1634 * 2D) * System.Math.PI))) * 4D))))).Put("v", Call(tw_42, V.Undef, ((V)(w_1634)), ((V)(2D)))).Put("r", ((V)((FdLibm.Sin(((w_1634 * 2D) * System.Math.PI)) * 4D)))).V;
}
e_1612 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1608, ((V)(7D)), ((V)(7.9))))));
return NewObj(6).Put("x", x_1609).Put("px", x_1609).Put("y", y_1610).Put("v", ((V)("front"))).Put("r", ((V)(((-6D) * e_1612)))).Put("sy", ((V)((1D - (0.1 * e_1612))))).V;
return default;
}, 4, "m", false)).Put("fx", Fn((V _arrowThis1642, int _argc1635, V p_1641, V _a1638, V _a1639, V _a1640, V[] _rest1636) => {
return Call(FX_50, V.Undef, p_1641, Arr(Arr(((V)(1D)), ((V)("width:80px;height:20px;")), ((V)("<svg viewBox=\"0 0 80 20\" width=\"80\" height=\"20\"><path d=\"M0 9 Q40 4 80 10\" stroke=\"#7a4a2a\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\"></path><ellipse cx=\"14\" cy=\"6\" rx=\"7\" ry=\"3.5\" fill=\"#4a9a4a\" transform=\"rotate(-20 14 6)\"></ellipse><ellipse cx=\"64\" cy=\"7\" rx=\"7\" ry=\"3.5\" fill=\"#4a9a4a\" transform=\"rotate(20 64 7)\"></ellipse></svg>")), Fn((V _arrowThis1653, int _argc1643, V i_1649, V u_1650, V s_1651, V ch_1652, V[] _rest1644) => {
return (Truthy((ch_1652 is var _t1655 && Truthy(_t1655) ? _t1655 : (GtN(u_1650, 3.6) ? V.True : V.False))) ? V.Null : NewObj(4).Put("x", (GetC(s_1651, "px", ref _ic[329]) is var _t1654 && !_t1654.IsNullish ? _t1654 : GetC(s_1651, "x", ref _ic[330]))).Put("y", ((V)(24D))).Put("r", ((V)((FdLibm.Sin((ToNum(u_1650) * 3.4)) * 2D)))).Put("o", ((V)(Min(1D, (ToNum(u_1650) / 0.3), ((3.6 - ToNum(u_1650)) / 0.3))))).V);
}, 4, "", true)), Arr(((V)(1D)), ((V)("width:7px;height:11px;border-radius:50% 0;background:#4a9a4a;")), V.Null, Fn((V _arrowThis1666, int _argc1656, V i_1662, V u_1663, V s_1664, V ch_1665, V[] _rest1657) => {
double d_1667 = 0;
d_1667 = (ToNum(u_1663) - 3D);
return (Truthy(((ch_1665 is var _t1669 && Truthy(_t1669) ? _t1669 : ((d_1667 < 0D) ? V.True : V.False)) is var _t1670 && Truthy(_t1670) ? _t1670 : ((d_1667 > 1.6) ? V.True : V.False))) ? V.Null : NewObj(4).Put("x", Add(Add((GetC(s_1664, "px", ref _ic[331]) is var _t1668 && !_t1668.IsNullish ? _t1668 : GetC(s_1664, "x", ref _ic[332])), ((V)(12D))), ((V)((FdLibm.Sin((d_1667 * 6D)) * 10D))))).Put("y", ((V)((26D + (d_1667 * 70D))))).Put("r", ((V)((FdLibm.Sin((d_1667 * 6D)) * 50D)))).Put("o", ((V)((1D - (d_1667 / 1.6))))).V);
return default;
}, 4, "", true)), Arr(((V)(6D)), Call(DROP_47, V.Undef, ((V)("#ffb07a"))), V.Null, Fn((V _arrowThis1681, int _argc1671, V i_1677, V u_1678, V s_1679, V ch_1680, V[] _rest1672) => {
return Call(spray_51, V.Undef, i_1677, ((V)(6D)), ((V)((ToNum((Truthy(ch_1680) ? ((V)((3.45 + (ToNum(u_1678) % 4.55)))) : u_1678)) - 3.45))), GetC(s_1679, "x", ref _ic[333]), ((V)((ToNum((GetC(s_1679, "gy", ref _ic[334]) is var _t1682 && !_t1682.IsNullish ? _t1682 : GetC(s_1679, "y", ref _ic[335]))) - 3D))), ((V)(0.45)), ((V)(50D)));
}, 4, "", true))));
}, 1, "fx", true)).V).Put("pixie", NewObj(2).Put("m", Fn((V _self1683, int _argc1684, V u_1690, V x_1691, V y_1692, V _a1689, V[] _rest1685) => {
V f_1693 = default;
double e_1694 = 0;
if (_self1683.IsNullish) _self1683 = GlobalV;
{ V _t1695 = Call(bp_43, V.Undef, u_1690);
if (_t1695.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1695));
{ V _t1696 = Get(_t1695, "f");
f_1693 = _t1696; } }
if (LtN(u_1690, 2D)) {
return NewObj(5).Put("x", x_1691).Put("y", ((V)(((ToNum(y_1692) - (10D + (24D * ToNum(InvokeC(E_12, "io", ref _ic[336], Call(seg_38, V.Undef, u_1690, ((V)(0D)), ((V)(2D)))))))) + (FdLibm.Sin((ToNum(u_1690) * 6D)) * 3D))))).Put("gy", y_1692).Put("v", ((V)("front"))).Put("r", ((V)((FdLibm.Sin((ToNum(u_1690) * 3D)) * 5D)))).V;
}
if (LtN(u_1690, 4D)) {
double a_1697 = 0;
a_1697 = ((2D * System.Math.PI) * ToNum(InvokeC(E_12, "io", ref _ic[337], Call(seg_38, V.Undef, u_1690, ((V)(2D)), ((V)(4D))))));
return NewObj(5).Put("x", Add(x_1691, ((V)((FdLibm.Sin(a_1697) * 24D))))).Put("y", ((V)(((ToNum(y_1692) - 34D) - ((1D - FdLibm.Cos(a_1697)) * 24D))))).Put("gy", y_1692).Put("v", ((V)("front"))).Put("r", ((V)(H1263(((a_1697 * 180D) / System.Math.PI))))).V;
}
if (LtN(u_1690, 6D)) {
V h_1698 = default;
double w_1699 = 0;
h_1698 = Call(lerp_29, V.Undef, ((V)(34D)), ((V)(8D)), InvokeC(E_12, "io", ref _ic[338], Call(seg_38, V.Undef, u_1690, ((V)(4D)), ((V)(4.5)))));
w_1699 = (ToNum(u_1690) - 4D);
return NewObj(4).Put("x", Add(x_1691, ((V)((FdLibm.Sin((w_1699 * System.Math.PI)) * 14D))))).Put("y", ((V)(((ToNum(y_1692) - ToNum(h_1698)) - (FdLibm.Sin((System.Math.PI * ToNum(f_1693))) * 10D))))).Put("gy", y_1692).Put("v", ((V)((LtN(u_1690, 4.5) ? "front" : ((FdLibm.Cos((w_1699 * System.Math.PI)) >= 0D) ? "right" : "left"))))).V;
}
if (LtN(u_1690, 7D)) {
return NewObj(4).Put("x", x_1691).Put("y", ((V)(((ToNum(y_1692) - 12D) - (FdLibm.Sin(((ToNum(u_1690) - 6D) * System.Math.PI)) * 6D))))).Put("gy", y_1692).Put("v", Call(tw_42, V.Undef, ((V)((ToNum(u_1690) - 6D))), ((V)(8D)))).V;
}
e_1694 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1690, ((V)(7D)), ((V)(7.9))))));
return NewObj(6).Put("x", x_1691).Put("y", ((V)((ToNum(y_1692) - ToNum(Call(lerp_29, V.Undef, ((V)(12D)), ((V)(4D)), Call(seg_38, V.Undef, u_1690, ((V)(7D)), ((V)(7.3))))))))).Put("gy", y_1692).Put("v", ((V)("front"))).Put("r", ((V)(((-6D) * e_1694)))).Put("sy", ((V)((1D - (0.08 * e_1694))))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1707, int _argc1700, V p_1706, V _a1703, V _a1704, V _a1705, V[] _rest1701) => {
return Call(FX_50, V.Undef, p_1706, Arr(Arr(((V)(12D)), ((V)("width:8px;height:8px;color:#fff6a0;")), CH_37, Fn((V _arrowThis1717, int _argc1708, V i_1714, V u_1715, V s_1716, V _a1713, V[] _rest1709) => {
double a_1718 = 0;
a_1718 = (((ToNum(u_1715) * 1.4) + (ToNum(i_1714) / 12D)) % 1D);
return NewObj(5).Put("x", Add(GetC(s_1716, "x", ref _ic[339]), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(i_1714) * 2.1))), u_1715))) * 12D))))).Put("y", ((V)(((ToNum(GetC(s_1716, "y", ref _ic[340])) - 18D) + (a_1718 * 34D))))).Put("r", ((V)((ToNum(u_1715) * 200D)))).Put("k", ((V)((0.6 + ((1D - a_1718) * 0.5))))).Put("o", ((V)(((1D - a_1718) * 0.95)))).V;
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("drako", NewObj(2).Put("m", Fn((V _self1719, int _argc1720, V u_1726, V x_1727, V y_1728, V _a1725, V[] _rest1721) => {
V hp_1729 = default;
V sq_1730 = default;
V s2_1731 = default;
double e_1732 = 0;
double z_1733 = 0;
if (_self1719.IsNullish) _self1719 = GlobalV;
{ V _t1734 = Call(bp_43, V.Undef, u_1726);
if (_t1734.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1734));
{ V _t1735 = Get(_t1734, "hp");
hp_1729 = _t1735; }
{ V _t1736 = Get(_t1734, "sq");
sq_1730 = _t1736; }
{ V _t1737 = Get(_t1734, "s2");
s2_1731 = _t1737; } }
if (LtN(u_1726, 2D)) {
return NewObj(6).Put("x", x_1727).Put("y", ((V)((ToNum(y_1728) - (ToNum(hp_1729) * 4D))))).Put("v", ((V)("front"))).Put("r", ((V)(((ToNum(s2_1731) * 6D) * ToNum(hp_1729))))).Put("sx", ((V)((1D + (0.1 * ToNum(sq_1730)))))).Put("sy", ((V)((1D - (0.1 * ToNum(sq_1730)))))).V;
}
if (LtN(u_1726, 4D)) {
double k2_1738 = 0;
double q_1739 = 0;
k2_1738 = ((ToNum(u_1726) - 2D) % 1D);
q_1739 = FdLibm.Exp(((-k2_1738) * 9D));
return NewObj(6).Put("x", x_1727).Put("y", ((V)((ToNum(y_1728) - (FdLibm.Sin((System.Math.PI * k2_1738)) * 20D))))).Put("gy", y_1728).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.14 * q_1739))))).Put("sy", ((V)((1D - (0.16 * q_1739))))).V;
}
if (LtN(u_1726, 4.5)) {
V e_1740 = default;
e_1740 = Call(seg_38, V.Undef, u_1726, ((V)(4D)), ((V)(4.5)));
return NewObj(5).Put("x", x_1727).Put("y", y_1728).Put("v", ((V)("front"))).Put("sx", ((V)((1D + (0.08 * ToNum(e_1740)))))).Put("sy", ((V)((1D - (0.14 * ToNum(e_1740)))))).V;
}
if (LtN(u_1726, 6D)) {
V e_1741 = default;
e_1741 = InvokeC(E_12, "back", ref _ic[341], Call(seg_38, V.Undef, u_1726, ((V)(4.5)), ((V)(4.8))));
return NewObj(8).Put("x", x_1727).Put("y", y_1728).Put("v", ((V)("front"))).Put("k", ((V)((1D + (0.12 * ToNum(e_1741)))))).Put("sx", ((V)(1.03))).Put("sy", ((V)(1.06))).Put("r", ((V)((FdLibm.Sin((ToNum(u_1726) * 40D)) * 2D)))).Put("shk", ((V)((2.2 * (1D - ToNum(Call(seg_38, V.Undef, u_1726, ((V)(5.5)), ((V)(6D))))))))).V;
}
if (LtN(u_1726, 7.2)) {
double w_1742 = 0;
w_1742 = ((((ToNum(u_1726) - 6D) / 1.2) * 2D) * System.Math.PI);
return NewObj(3).Put("x", Add(x_1727, ((V)((FdLibm.Sin(w_1742) * 10D))))).Put("y", ((V)((ToNum(y_1728) - (System.Math.Abs(FdLibm.Sin(w_1742)) * 3D))))).Put("v", Call(tw_42, V.Undef, ((V)((ToNum(u_1726) - 6D))), ((V)(10D)))).V;
}
e_1732 = (1D - ToNum(Call(seg_38, V.Undef, u_1726, ((V)(7.2)), ((V)(8D)))));
z_1733 = FdLibm.Sin((ToNum(u_1726) * 9D));
return NewObj(6).Put("x", x_1727).Put("y", y_1728).Put("v", ((V)("front"))).Put("r", ((V)(((z_1733 * 10D) * e_1732)))).Put("sx", ((V)((1D + (0.03 * z_1733))))).Put("sy", ((V)((1D - (0.03 * z_1733))))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1750, int _argc1743, V p_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
return Call(FX_50, V.Undef, p_1749, Arr(Arr(((V)(16D)), FLAME_44, V.Null, Fn((V _arrowThis1760, int _argc1751, V i_1757, V u_1758, V s_1759, V _a1756, V[] _rest1752) => {
double a_1761 = 0;
double g_1762 = 0;
V k_1763 = default;
if ((LtN(u_1758, 4.6) || GtN(u_1758, 6D))) {
return V.Null;
}
a_1761 = ((((ToNum(u_1758) - 4.6) * 2.2) + (ToNum(i_1757) / 16D)) % 1D);
g_1762 = (((-System.Math.PI) / 2D) + 0.35);
k_1763 = (GetC(s_1759, "k", ref _ic[342]) is var _t1764 && Truthy(_t1764) ? _t1764 : ((V)(1D)));
return NewObj(5).Put("x", Add(Add(Add(GetC(s_1759, "x", ref _ic[343]), ((V)(4D))), ((V)(((FdLibm.Cos(g_1762) * a_1761) * 80D)))), ((V)(((FdLibm.Sin((ToNum(i_1757) * 3.1)) * a_1761) * 10D))))).Put("y", ((V)(((ToNum(GetC(s_1759, "y", ref _ic[344])) - (24D * ToNum(k_1763))) + ((FdLibm.Sin(g_1762) * a_1761) * 80D))))).Put("k", ((V)((0.6 + (a_1761 * 1.6))))).Put("r", ((V)(20D))).Put("o", ((V)(((1D - a_1761) * Min(1D, ((ToNum(u_1758) - 4.6) / 0.15), ((6D - ToNum(u_1758)) / 0.2)))))).V;
return default;
}, 3, "", true)), Arr(((V)(3D)), ((V)("width:30px;height:30px;border-radius:50%;border:2px solid rgba(255,255,255,0.8);border-left-color:transparent;border-right-color:transparent;border-bottom-color:transparent;box-sizing:border-box;")), V.Null, Fn((V _arrowThis1774, int _argc1765, V i_1771, V u_1772, V s_1773, V _a1770, V[] _rest1766) => {
double d_1775 = 0;
if ((LtN(u_1772, 4.5) || GtN(u_1772, 6D))) {
return V.Null;
}
d_1775 = ((((ToNum(u_1772) - 4.5) * 2D) + (ToNum(i_1771) / 3D)) % 1D);
return NewObj(4).Put("x", GetC(s_1773, "x", ref _ic[345])).Put("y", ((V)((ToNum(GetC(s_1773, "y", ref _ic[346])) - (30D * ToNum((GetC(s_1773, "k", ref _ic[347]) is var _t1776 && Truthy(_t1776) ? _t1776 : ((V)(1D))))))))).Put("k", ((V)((0.6 + (d_1775 * 2.4))))).Put("o", ((V)((1D - d_1775)))).V;
return default;
}, 3, "", true)), Arr(((V)(3D)), SMOKE_46, V.Null, Fn((V _arrowThis1786, int _argc1777, V i_1783, V u_1784, V s_1785, V _a1782, V[] _rest1778) => {
double d_1787 = 0;
d_1787 = ((ToNum(u_1784) - 7.3) - (ToNum(i_1783) * 0.12));
return (((d_1787 < 0D) || (d_1787 > 0.8)) ? V.Null : NewObj(4).Put("x", Add(GetC(s_1785, "x", ref _ic[348]), ((V)(((ToNum(i_1783) - 1D) * 4D))))).Put("y", ((V)(((ToNum(GetC(s_1785, "y", ref _ic[349])) - 30D) - (d_1787 * 24D))))).Put("k", ((V)((0.6 + (d_1787 * 1.5))))).Put("o", ((V)((1D - (d_1787 / 0.8))))).V);
return default;
}, 3, "", true))));
}, 1, "fx", true)).V).Put("ember", NewObj(2).Put("m", Fn((V _self1788, int _argc1789, V u_1795, V x_1796, V y_1797, V _a1794, V[] _rest1790) => {
V bt_1798 = default;
V hp_1799 = default;
double k2_1800 = 0;
if (_self1788.IsNullish) _self1788 = GlobalV;
{ V _t1801 = Call(bp_43, V.Undef, u_1795);
if (_t1801.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1801));
{ V _t1802 = Get(_t1801, "bt");
bt_1798 = _t1802; }
{ V _t1803 = Get(_t1801, "hp");
hp_1799 = _t1803; } }
if (LtN(u_1795, 3D)) {
return NewObj(4).Put("x", Add(x_1796, ((V)((FdLibm.Sin((((ToNum(u_1795) * System.Math.PI) * 2D) / 3D)) * 8D))))).Put("y", ((V)((ToNum(y_1797) - (ToNum(hp_1799) * 5D))))).Put("v", ((V)("front"))).Put("r", ((V)((FdLibm.Sin((ToNum(bt_1798) * System.Math.PI)) * 4D)))).V;
}
if (LtN(u_1795, 5D)) {
return NewObj(4).Put("x", x_1796).Put("y", ((V)((ToNum(y_1797) - (12D * FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1795, ((V)(3D)), ((V)(5D))))))))))).Put("gy", y_1797).Put("v", Call(tw_42, V.Undef, ((V)((ToNum(u_1795) - 3D))), ((V)(10D)))).V;
}
if (LtN(u_1795, 6D)) {
V e_1804 = default;
e_1804 = Call(seg_38, V.Undef, u_1795, ((V)(5D)), ((V)(5.4)));
return NewObj(6).Put("x", x_1796).Put("y", y_1797).Put("v", ((V)("front"))).Put("sx", ((V)((1D - (0.06 * ToNum(e_1804)))))).Put("sy", ((V)((1D - (0.1 * ToNum(e_1804)))))).Put("f", ((V)(JsStrBuf.Begin().S("brightness(").V(InvokeC(((V)((1D + (0.5 * ToNum(Call(seg_38, V.Undef, u_1795, ((V)(5D)), ((V)(6D)))))))), "toFixed", ref _ic[350], ((V)(2D)))).S(") saturate(1.3)").End()))).V;
}
if (LtN(u_1795, 7D)) {
double b_1805 = 0;
b_1805 = (1D - ToNum(Call(seg_38, V.Undef, u_1795, ((V)(6D)), ((V)(6.7)))));
return NewObj(6).Put("x", x_1796).Put("y", ((V)((ToNum(y_1797) - ToNum(Call(arc_39, V.Undef, u_1795, ((V)(6D)), ((V)(7D)), ((V)(26D)))))))).Put("gy", y_1797).Put("v", ((V)("front"))).Put("k", ((V)((1D + (0.15 * FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1795, ((V)(6D)), ((V)(7D))))))))))).Put("f", ((V)(((b_1805 > 0.01) ? JsStrBuf.Begin().S("brightness(").V(InvokeC(((V)((1D + (1.3 * b_1805)))), "toFixed", ref _ic[351], ((V)(2D)))).S(")").End() : "")))).V;
}
k2_1800 = (((ToNum(u_1795) - 7D) % 0.25) / 0.25);
return NewObj(3).Put("x", Add(x_1796, ((V)((NumTruthy((System.Math.Floor(((ToNum(u_1795) - 7D) * 4D)) % 2D)) ? 3D : (-3D)))))).Put("y", ((V)((ToNum(y_1797) - (FdLibm.Sin((System.Math.PI * k2_1800)) * 6D))))).Put("v", ((V)("front"))).V;
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1813, int _argc1806, V p_1812, V _a1809, V _a1810, V _a1811, V[] _rest1807) => {
return Call(FX_50, V.Undef, p_1812, Arr(Arr(((V)(2D)), ((V)("width:11px;height:11px;border-radius:50%;background:radial-gradient(circle at 40% 40%,#fff6c8 0 25%,#ffb84a 55%,#ff5a2a 80%);box-shadow:0 0 6px 2px rgba(255,140,40,0.7);")), V.Null, Fn((V _arrowThis1823, int _argc1814, V i_1820, V u_1821, V s_1822, V _a1819, V[] _rest1815) => {
double q_1824 = 0;
double d_1825 = 0;
if (GtN(u_1821, 3D)) {
return V.Null;
}
q_1824 = (ToNum(Add(u_1821, ((V)((ToNum(i_1820) * 0.5))))) % 1D);
d_1825 = (NumTruthy((System.Math.Floor(ToNum(Add(u_1821, ((V)((ToNum(i_1820) * 0.5)))))) % 2D)) ? 1D : (-1D));
return NewObj(3).Put("x", Add(GetC(s_1822, "x", ref _ic[352]), ((V)((d_1825 * ((-16D) + (32D * q_1824))))))).Put("y", ((V)(((ToNum(GetC(s_1822, "y", ref _ic[353])) - 44D) - (FdLibm.Sin((System.Math.PI * q_1824)) * 30D))))).Put("o", ((V)(Min(1D, (ToNum(u_1821) / 0.2), ((3D - ToNum(u_1821)) / 0.2))))).V;
return default;
}, 3, "", true)), Arr(((V)(10D)), FLAME_44, V.Null, Fn((V _arrowThis1835, int _argc1826, V i_1832, V u_1833, V s_1834, V _a1831, V[] _rest1827) => {
double a_1836 = 0;
if ((LtN(u_1833, 3D) || GtN(u_1833, 5D))) {
return V.Null;
}
a_1836 = ((ToNum(u_1833) * 9D) + (((ToNum(i_1832) / 10D) * System.Math.PI) * 2D));
return NewObj(4).Put("x", Add(GetC(s_1834, "x", ref _ic[354]), ((V)((FdLibm.Cos(a_1836) * 26D))))).Put("y", ((V)((((ToNum((GetC(s_1834, "gy", ref _ic[355]) is var _t1837 && !_t1837.IsNullish ? _t1837 : GetC(s_1834, "y", ref _ic[356]))) - 6D) - (ToNum(i_1832) * 4.5)) - ((ToNum(u_1833) - 3D) * 4D))))).Put("k", ((V)(0.9))).Put("o", ((V)((((FdLibm.Sin(a_1836) > 0D) ? 0.95 : 0.4) * Min(1D, ((ToNum(u_1833) - 3D) / 0.25), ((5D - ToNum(u_1833)) / 0.25)))))).V;
return default;
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:70px;height:70px;border-radius:50%;background:radial-gradient(circle,rgba(255,200,90,0.9) 0 30%,rgba(255,110,40,0.5) 55%,rgba(255,80,20,0) 72%);")), V.Null, Fn((V _arrowThis1847, int _argc1838, V i_1844, V u_1845, V s_1846, V _a1843, V[] _rest1839) => {
return ((LtN(u_1845, 5D) || GtN(u_1845, 6.2)) ? V.Null : NewObj(4).Put("x", GetC(s_1846, "x", ref _ic[357])).Put("y", ((V)((ToNum(GetC(s_1846, "y", ref _ic[358])) - 26D)))).Put("k", ((V)((0.6 + (ToNum(Call(seg_38, V.Undef, u_1845, ((V)(5D)), ((V)(6D)))) * 0.6))))).Put("o", ((V)(Min(1D, ((ToNum(u_1845) - 5D) / 0.3), ((6.2 - ToNum(u_1845)) / 0.2))))).V);
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:30px;height:30px;border-radius:50%;border:3px solid #ffd66b;box-sizing:border-box;box-shadow:0 0 8px #ff8a2a;")), V.Null, Fn((V _arrowThis1857, int _argc1848, V i_1854, V u_1855, V s_1856, V _a1853, V[] _rest1849) => {
double d_1858 = 0;
d_1858 = (ToNum(u_1855) - 6D);
return (((d_1858 < 0D) || (d_1858 > 0.7)) ? V.Null : NewObj(4).Put("x", GetC(s_1856, "x", ref _ic[359])).Put("y", ((V)((ToNum((GetC(s_1856, "gy", ref _ic[360]) is var _t1859 && !_t1859.IsNullish ? _t1859 : GetC(s_1856, "y", ref _ic[361]))) - 26D)))).Put("k", ((V)((1D + (d_1858 * 6D))))).Put("o", ((V)((1D - (d_1858 / 0.7))))).V);
return default;
}, 3, "", true)), Arr(((V)(10D)), ((V)("width:3px;height:3px;border-radius:50%;background:#ffe9a0;box-shadow:0 0 3px #ffb84a;")), V.Null, Fn((V _arrowThis1869, int _argc1860, V i_1866, V u_1867, V s_1868, V _a1865, V[] _rest1861) => {
return Call(spray_51, V.Undef, i_1866, ((V)(10D)), ((V)((ToNum(u_1867) - 6D))), GetC(s_1868, "x", ref _ic[362]), ((V)((ToNum((GetC(s_1868, "gy", ref _ic[363]) is var _t1870 && !_t1870.IsNullish ? _t1870 : GetC(s_1868, "y", ref _ic[364]))) - 26D))), ((V)(0.7)), ((V)(90D)), ((V)(5.6)));
}, 3, "", true))));
}, 1, "fx", true)).V).V;
popGlint_59 = Fn((V _arrowThis1880, int _argc1871, V g_1877, V p_1878, V X_1879, V _a1876, V[] _rest1872) => {
double o_1881 = 0;
o_1881 = Max(ToNum(Call(win_14, V.Undef, p_1878, ((V)(0.35)), ((V)(0.9)), ((V)(0.15)))), ToNum(Call(win_14, V.Undef, p_1878, ((V)(1.85)), ((V)(2.2)), ((V)(0.12)))));
if ((o_1881 <= 0D)) {
Call(show_16, V.Undef, g_1877, (false ? V.True : V.False));
return default;
}
Call(put_15, V.Undef, g_1877, X_1879, ((V)(2D)), ((V)((1D + (0.3 * FdLibm.Sin((ToNum(p_1878) * 20D)))))), ((V)(0D)), ((V)(o_1881)));
return default;
}, 3, "", true);
lyr_61 = FnTup((V _arrowThis1890, int _argc1882, V t_1888, V L_1889, V _a1886, V _a1887, V[] _rest1883) => {
V q_1891 = default;
q_1891 = InvokeC(L_1889, "find", ref _ic[365], Fn((V _arrowThis1899, int _argc1892, V l_1898, V _a1895, V _a1896, V _a1897, V[] _rest1893) => {
return ((Ge(t_1888, GetIdx(l_1898, 0D)) && Lt(t_1888, GetIdx(l_1898, 1D))) ? V.True : V.False);
}, 1, "", true));
return (Truthy(q_1891) ? new Tup(GetIdx(q_1891, 2D), Call(win_14, V.Undef, t_1888, GetIdx(q_1891, 0D), GetIdx(q_1891, 1D), ((V)(0.2))), GetIdx(q_1891, 3D)) : Tup.Of(V.Null));
return default;
}, 2, "", true);
banner_62 = Fn((V _arrowThis1910, int _argc1900, V p_1906, V txt_1907, V c1_1908, V c2_1909, V[] _rest1901) => {
return Call(D_10, V.Undef, p_1906, ((V)(JsStrBuf.Begin().S("left:0;top:20px;width:320px;text-align:center;font-weight:700;font-size:26px;letter-spacing:1px;z-index:40;-webkit-text-stroke:4px #2a0f4f;paint-order:stroke fill;color:").V(c1_1908).S(";text-shadow:0 0 12px ").V(c2_1909).S(";display:none;").End())), txt_1907);
}, 4, "", true);
wash_63 = Fn((V _arrowThis1919, int _argc1911, V L_1917, V c_1918, V _a1915, V _a1916, V[] _rest1912) => {
return Call(D_10, V.Undef, L_1917, ((V)(JsStrBuf.Begin().S("inset:0;pointer-events:none;mix-blend-mode:screen;z-index:45;opacity:0;background:radial-gradient(ellipse 70% 90% at 50% 100%,").V(c_1918).S(",rgba(0,0,0,0) 72%);").End())));
}, 2, "", true);
beatW_64 = Fn((V _arrowThis1927, int _argc1920, V t_1926, V _a1923, V _a1924, V _a1925, V[] _rest1921) => {
return ((V)(FdLibm.Exp(((-((ToNum(t_1926) / B_34) % 1D)) * 4D))));
}, 1, "", true);
guests_66 = Fn((V _arrowThis1935, int _argc1928, V skip_1934, V _a1931, V _a1932, V _a1933, V[] _rest1929) => {
V C_1936 = default;
V seen_1937 = default;
C_1936 = Arr();
try {
C_1936 = (((GetC(G("window"), "MovieNight", ref _ic[366]) is var _t1938 && !Truthy(_t1938) ? _t1938 : GetC(GetC(G("window"), "MovieNight", ref _ic[367]), "cast", ref _ic[368])) is var _t1939 && !Truthy(_t1939) ? _t1939 : InvokeC(GetC(G("window"), "MovieNight", ref _ic[369]), "cast", ref _ic[370])) is var _t1940 && Truthy(_t1940) ? _t1940 : Arr());
} catch (System.Exception _ex1941) {
V e_1942 = default;
e_1942 = Caught(_ex1941);

}
seen_1937 = NewObj(0).V;
return InvokeC(InvokeC(C_1936, "filter", ref _ic[376], Fn((V _arrowThis1950, int _argc1943, V c_1949, V _a1946, V _a1947, V _a1948, V[] _rest1944) => {
return ((((c_1949 is var _t1951 && !Truthy(_t1951) ? _t1951 : GetC(c_1949, "key", ref _ic[371])) is var _t1952 && !Truthy(_t1952) ? _t1952 : (!(Truthy(InvokeC(skip_1934, "includes", ref _ic[373], GetC(c_1949, "key", ref _ic[372])))) ? V.True : V.False)) is var _t1953 && !Truthy(_t1953) ? _t1953 : (!(Truthy(GetK(seen_1937, GetC(c_1949, "key", ref _ic[374])))) ? V.True : V.False)) is var _t1954 && !Truthy(_t1954) ? _t1954 : SetK(seen_1937, GetC(c_1949, "key", ref _ic[375]), ((V)(1D))));
}, 1, "", true)), "slice", ref _ic[377], ((V)(0D)), ((V)(4D)));
return default;
}, 1, "", true);
andList_67 = Fn((V _arrowThis1962, int _argc1955, V a_1961, V _a1958, V _a1959, V _a1960, V[] _rest1956) => {
return (LtN(GetC(a_1961, "length", ref _ic[382]), 2D) ? InvokeC(a_1961, "join", ref _ic[378], ((V)(""))) : ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(a_1961, "slice", ref _ic[379], ((V)(0D)), ((V)((-1D)))), "join", ref _ic[380], ((V)(", ")))).S(" & ").V(GetIdx(a_1961, (ToNum(GetC(a_1961, "length", ref _ic[381])) - 1D))).End())));
}, 1, "", true);
POPS_69 = Arr(Arr(((V)(58D)), ((V)("bunbun")), ((V)(246D))), Arr(((V)(108D)), ((V)("finn")), ((V)(74D))), Arr(((V)(158D)), ((V)("berri")), ((V)(160D))), Arr(((V)(208D)), ((V)("drako")), ((V)(160D))), Arr(((V)(270D)), ((V)("mittens")), ((V)(160D))));
InvokeC(SM_8, "def", ref _ic[386], ((V)("musical")), NewObj(4).Put("mk", mk_68).Put("score", score_70).Put("beat", Fn((V _arrowThis1970, int _argc1963, V t_1969, V _a1966, V _a1967, V _a1968, V[] _rest1964) => {
V on_1971 = default;
double x_1972 = 0;
on_1971 = (((GeN(t_1969, 7D) && LtN(t_1969, 230D)) || (GeN(t_1969, 240D) && LtN(t_1969, 285D))) ? V.True : V.False);
if (!(Truthy(on_1971))) {
return V.Null;
}
x_1972 = (ToNum(t_1969) / B_34);
return NewObj(3).Put("n", ((V)(System.Math.Floor(x_1972)))).Put("ph", ((V)((x_1972 - System.Math.Floor(x_1972))))).Put("amp", ((V)(1D))).V;
return default;
}, 1, "beat", true)).Put("cues", InvokeC(InvokeC(Arr(Arr(((V)(6D)), ((V)("cheer"))), Arr(((V)(36D)), ((V)("cheer"))), Arr(((V)(57.2)), ((V)("laugh"))), Arr(((V)(60.5)), ((V)("cheer"))), Arr(((V)(87D)), ((V)("gasp"))), Arr(((V)(110.5)), ((V)("cheer"))), Arr(((V)(140D)), ((V)("doze"))), Arr(((V)(160.5)), ((V)("cheer"))), Arr(((V)(178D)), ((V)("wake"))), Arr(((V)(184D)), ((V)("gasp"))), Arr(((V)(196.5)), ((V)("gasp"))), Arr(((V)(206D)), ((V)("cheer"))), Arr(((V)(210.5)), ((V)("cheer"))), Arr(((V)(232D)), ((V)("hide"))), Arr(((V)(240.3)), ((V)("confetti"))), Arr(((V)(241D)), ((V)("cheer"))), Arr(((V)(252D)), ((V)("cheer"))), Arr(((V)(260.5)), ((V)("cheer"))), Arr(((V)(262D)), ((V)("confetti"))), Arr(((V)(272.5)), ((V)("cheer"))), Arr(((V)(278D)), ((V)("confetti"))), Arr(((V)(279D)), ((V)("cheer"))), Arr(((V)(285.6)), ((V)("dance")))), "concat", ref _ic[384], InvokeC(POPS_69, "map", ref _ic[383], Fn((V _arrowThis1995, int _argc1982, V _a1984, V _a1985, V _a1986, V _a1987, V[] _rest1983) => {
V t_1990 = default;
V k_1992 = default;
V x_1994 = default;
{ V _t1988 = ListOf(_a1984);
{ V _t1989 = GetIdx(_t1988, 0D);
t_1990 = _t1989; }
{ V _t1991 = GetIdx(_t1988, 1D);
k_1992 = _t1991; }
{ V _t1993 = GetIdx(_t1988, 2D);
x_1994 = _t1993; }
}
return Arr(t_1990, ((V)("pop")), k_1992, x_1994);
}, 1, "", true))), "sort", ref _ic[385], Fn((V _arrowThis1981, int _argc1973, V a_1979, V b_1980, V _a1977, V _a1978, V[] _rest1974) => {
return ((V)((ToNum(GetIdx(a_1979, 0D)) - ToNum(GetIdx(b_1980, 0D)))));
}, 2, "", true))).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
