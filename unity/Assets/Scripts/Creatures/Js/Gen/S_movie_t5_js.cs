// movie-t5.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movie_t5_js
    {

        // so (movie-t5.js:268), called directly
        static double H1026(double a_1022, double n_1023, double u_1024) { return (((a_1022 + 4D) + (n_1023 * 8D)) + u_1024); }
        // wrapR (movie-t5.js:10), called directly
        static double H1346(double a_1198) { return ((((a_1198 % 360D) + 540D) % 360D) - 180D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(216);
_mc = NewMC(204);
_sh = new Shape[122];
_ln = new string[][] {
new string[] { "b", "im" },
new string[] { "x", "y", "v", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "k", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "k", "sx", "sy" },
new string[] { "x", "y", "v", "sx", "sy" },
new string[] { "length" },
new string[] { "y", "f", "ph" },
new string[] { "x", "y", "v" },
new string[] { "sp", "dark", "ds", "cap" },
new string[] { "cur", "sp", "dark", "ds", "cap" },
new string[] { "x", "y", "r", "o" },
new string[] { "a", "rgb", "title", "c1", "c2", "pop", "who", "back", "fx", "lyr" },
new string[] { "x", "y", "k", "o" },
new string[] { "a", "rgb", "title", "c1", "c2", "pop", "who", "back", "fx", "lyr" },
new string[] { "x", "y", "r", "o" },
new string[] { "a", "rgb", "title", "c1", "c2", "pop", "who", "back", "fx", "lyr" },
new string[] { "x", "y", "r", "k", "o" },
new string[] { "a", "rgb", "title", "c1", "c2", "pop", "who", "back", "fx", "lyr" },
new string[] { "m" },
new string[] { "m", "gy" },
new string[] { "sp", "dark", "ds" },
new string[] { "b" },
new string[] { "x", "y", "r", "o" },
new string[] { "y", "f", "m" },
new string[] { "x", "y", "gy", "v", "k", "r" },
new string[] { "sp", "cap" },
new string[] { "x", "y", "r", "o" },
new string[] { "x", "y", "v", "r", "k", "sy", "sx" },
new string[] { "cur", "sp", "cap" },
new string[] { "rgb" },
new string[] { "type", "vol" },
new string[] { "ft", "f", "vol" },
new string[] { "ft", "f", "vol" },
new string[] { "to", "slide", "type", "lp", "vol", "vib" },
new string[] { "ft", "f", "q", "vol", "at" },
new string[] { "to", "slide", "type", "lp", "vol" },
new string[] { "bt", "n", "f", "hp", "sq", "s2" },
new string[] { "x", "y", "o" },
new string[] { "x", "y", "v", "r", "f" },
new string[] { "x", "y", "gy", "v", "sx", "sy", "f" },
new string[] { "x", "y", "v", "f" },
new string[] { "x", "y", "gy", "v", "sx", "sy", "f" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "gy", "v", "r", "sx", "sy" },
new string[] { "x", "y", "r", "k" },
new string[] { "x", "y", "o" },
new string[] { "x", "y", "k" },
new string[] { "x", "y", "v", "sx", "sy", "sl" },
new string[] { "x", "y", "gy", "v", "r", "sx", "sy", "sl" },
new string[] { "x", "y", "v", "sl" },
new string[] { "x", "y", "gy", "v", "sl" },
new string[] { "x", "y", "v", "sx", "sy", "sl" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "gy", "v", "r", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "r", "sy" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "gy", "v" },
new string[] { "x", "y", "gy", "v", "r" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "r", "sx", "sy" },
new string[] { "x", "y", "r", "o" },
new string[] { "x", "y", "gy", "v", "r", "sx", "sy" },
new string[] { "x", "y", "gy", "v" },
new string[] { "x", "y", "v", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "sx", "sy" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "px", "y", "gy", "v", "sx", "sy" },
new string[] { "x", "px", "y", "gy", "v", "r", "f" },
new string[] { "x", "px", "y", "gy", "v", "sx", "sy" },
new string[] { "x", "px", "y", "gy", "v", "sx", "sy" },
new string[] { "x", "px", "y", "v", "r" },
new string[] { "x", "px", "y", "v", "r", "sy" },
new string[] { "x", "y", "r", "o" },
new string[] { "x", "y", "r", "o" },
new string[] { "x", "y", "gy", "v", "r" },
new string[] { "x", "y", "gy", "v", "r" },
new string[] { "x", "y", "gy", "v" },
new string[] { "x", "y", "gy", "v" },
new string[] { "x", "y", "gy", "v", "r", "sy" },
new string[] { "x", "y", "r", "k", "o" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "gy", "v", "sx", "sy" },
new string[] { "x", "y", "v", "sx", "sy" },
new string[] { "x", "y", "v", "k", "sx", "sy", "r", "shk" },
new string[] { "x", "y", "v" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "k", "r", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "gy", "v" },
new string[] { "x", "y", "v", "sx", "sy", "f" },
new string[] { "x", "y", "gy", "v", "k", "f" },
new string[] { "x", "y", "v" },
new string[] { "x", "y", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "mallow", "frybo", "bunbun", "finn", "octo", "marina", "pina", "berri", "peachy", "pixie", "drako", "ember" },
new string[] { "n", "ph", "amp" },
new string[] { "mk", "score", "beat", "cues" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc2119 = _mc;
IC[] _ic1134 = _ic;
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
MC[] _mc109 = _mc;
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
ps_84 = InvokeC(defs_79, "map", ref _mc109[0], Fn((V _arrowThis100, int _argc85, V _a87, V _a88, V _a89, V _a90, V[] _rest86) => {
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
return Fn((V _arrowThis120, int _argc110, V u_116, V s_117, V on_118, V ch_119, V[] _rest111) => {
MC[] _mc130 = _mc;
U_80 = u_116;
S_81 = s_117;
ON_82 = (!(!(Truthy((on_118 is var _t121 && !Truthy(_t121) ? _t121 : s_117)))) ? V.True : V.False);
CHo_83 = (!(!(Truthy(ch_119))) ? V.True : V.False);
InvokeC(ps_84, "forEach", ref _mc130[1], Fn((V _arrowThis129, int _argc122, V q_128, V _a125, V _a126, V _a127, V[] _rest123) => {
return Call(q_128, V.Undef, u_116);
}, 1, "", true));
return default;
}, 4, "", true);
return default;
}, 2, "FX", false);
sliced_52 = Fn((V _self131, int _argc132, V p_138, V k_139, V w_140, V cuts_141, V[] _rest133) => {
MC[] _mc159 = _mc;
IC[] _ic144 = _ic;
V sd_142 = default;
V n_143 = default;
if (_self131.IsNullish) _self131 = GlobalV;
sd_142 = Call(D_10, V.Undef, p_138, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").N((ToNum(w_140) * 0.72)).S("px;height:").N((ToNum(w_140) * 0.12)).S("px;border-radius:50%;background:rgba(10,8,30,0.3);display:none;").End())));
n_143 = Call(D_10, V.Undef, p_138, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").V(w_140).S("px;height:").V(w_140).S("px;transform-origin:50% 94%;display:none;").End())));
SetC(n_143, "_k", k_139, ref _ic144[0]);
SetC(n_143, "_w", w_140, ref _ic144[1]);
SetC(n_143, "_v", ((V)("")), ref _ic144[2]);
SetC(n_143, "_sd", sd_142, ref _ic144[3]);
SetC(n_143, "_sl", InvokeC(InvokeC(cuts_141, "slice", ref _mc159[5], ((V)(1D))), "map", ref _mc159[6], Fn((V _arrowThis153, int _argc145, V c_151, V j_152, V _a149, V _a150, V[] _rest146) => {
MC[] _mc157 = _mc;
IC[] _ic158 = _ic;
V a_154 = default;
V b_155 = default;
V im_156 = default;
a_154 = GetK(cuts_141, j_152);
b_155 = Call(D_10, V.Undef, n_143, ((V)(JsStrBuf.Begin().S("left:0;top:").V(InvokeC(((V)((ToNum(a_154) * ToNum(w_140)))), "toFixed", ref _mc157[2], ((V)(2D)))).S("px;width:").V(w_140).S("px;height:").V(InvokeC(((V)((((ToNum(c_151) - ToNum(a_154)) * ToNum(w_140)) + 0.6))), "toFixed", ref _mc157[3], ((V)(2D)))).S("px;overflow:hidden;z-index:").N((ToNum(GetLen(cuts_141)) - ToNum(j_152))).S(";").End())));
im_156 = Call(el_31, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:").V(InvokeC(((V)(((-ToNum(a_154)) * ToNum(w_140)))), "toFixed", ref _mc157[4], ((V)(2D)))).S("px;width:").V(w_140).S("px;height:").V(w_140).S("px;").End())), b_155);
SetC(im_156, "alt", ((V)("")), ref _ic158[4]);
SetC(im_156, "draggable", (false ? V.True : V.False), ref _ic158[5]);
return Lit(ref _sh[0], _ln[0], b_155, im_156);
return default;
}, 2, "", true)), ref _ic144[6]);
InvokeC(SPIN_33, "forEach", ref _mc159[7], Fn((V _arrowThis167, int _argc160, V v_166, V _a163, V _a164, V _a165, V[] _rest161) => {
IC[] _ic169 = _ic;
V i_168 = default;
i_168 = New(GV("Image", ref _ic169[7]));
SetC(i_168, "src", Call(art_32, V.Undef, k_139, v_166), ref _ic169[8]);
return default;
}, 1, "", true));
return n_143;
return default;
}, 4, "sliced", false);
posA_53 = Fn((V _self170, int _argc171, V n_177, V s_178, V _a175, V _a176, V[] _rest172) => {
MC[] _mc193 = _mc;
IC[] _ic179 = _ic;
if (_self170.IsNullish) _self170 = GlobalV;
if (Truthy((GetC(n_177, "_sl", ref _ic179[9]) is var _t180 && !Truthy(_t180) ? _t180 : s_178))) {
V v_181 = default;
V o_182 = default;
v_181 = (GetC(s_178, "v", ref _ic179[10]) is var _t183 && Truthy(_t183) ? _t183 : ((V)("front")));
if (!SEq(GetC(n_177, "_sv", ref _ic179[11]), v_181)) {
SetC(n_177, "_sv", v_181, ref _ic179[12]);
InvokeC(GetC(n_177, "_sl", ref _ic179[16]), "forEach", ref _mc193[8], Fn((V _arrowThis191, int _argc184, V q_190, V _a187, V _a188, V _a189, V[] _rest185) => {
IC[] _ic192 = _ic;
SetC(GetC(q_190, "im", ref _ic192[14]), "src", Call(art_32, V.Undef, GetC(n_177, "_k", ref _ic192[13]), v_181), ref _ic192[15]);
return default;
}, 1, "", true));
}
o_182 = (GetC(s_178, "sl", ref _ic179[17]) is var _t194 && Truthy(_t194) ? _t194 : Arr());
InvokeC(GetC(n_177, "_sl", ref _ic179[21]), "forEach", ref _mc193[11], Fn((V _arrowThis203, int _argc195, V q_201, V j_202, V _a199, V _a200, V[] _rest196) => {
MC[] _mc206 = _mc;
IC[] _ic207 = _ic;
V d_204 = default;
d_204 = (GetK(o_182, j_202) is var _t205 && Truthy(_t205) ? _t205 : Arr(((V)(0D)), ((V)(0D))));
SetC(GetC(GetC(q_201, "b", ref _ic207[18]), "style", ref _ic207[19]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(GetI(d_204, 0), "toFixed", ref _mc206[9], ((V)(1D)))).S("px,").V(InvokeC(GetI(d_204, 1), "toFixed", ref _mc206[10], ((V)(1D)))).S("px)").End())), ref _ic207[20]);
return default;
}, 2, "", true));
}
Call(pose_18, V.Undef, n_177, s_178);
return default;
}, 2, "posA", false);
popPose_58 = Fn((V _self208, int _argc209, V p_215, V X_216, V _a213, V _a214, V[] _rest210) => {
MC[] _mc220 = _mc;
V q_217 = default;
if (_self208.IsNullish) _self208 = GlobalV;
if (LtN(p_215, 0.15)) {
V e_218 = default;
e_218 = Call(seg_38, V.Undef, p_215, ((V)(0D)), ((V)(0.15)));
return Lit(ref _sh[1], _ln[1], X_216, ((V)(FY_35)), ((V)("front")), ((V)((1D + (0.12 * ToNum(e_218))))), ((V)((1D - (0.16 * ToNum(e_218))))));
}
if (LtN(p_215, 0.5)) {
V e_219 = default;
e_219 = InvokeC(E_12, "in", ref _mc220[12], Call(seg_38, V.Undef, p_215, ((V)(0.15)), ((V)(0.5))));
return Lit(ref _sh[2], _ln[2], Add(X_216, ((V)((((160D - ToNum(X_216)) * 0.2) * ToNum(e_219))))), ((V)((FY_35 - (150D * ToNum(e_219))))), ((V)(FY_35)), ((V)("front")), ((V)((1D + (1.8 * ToNum(e_219))))), ((V)(0.94)), ((V)(1.08)));
}
if (LtN(p_215, 2D)) {
return V.Null;
}
if (LtN(p_215, 2.4)) {
V e_221 = default;
e_221 = InvokeC(E_12, "in", ref _mc220[13], Call(seg_38, V.Undef, p_215, ((V)(2D)), ((V)(2.4))));
return Lit(ref _sh[3], _ln[3], X_216, Call(lerp_29, V.Undef, ((V)((-20D))), ((V)(FY_35)), e_221), ((V)(FY_35)), ((V)("front")), ((V)((1.6 - (0.6 * ToNum(e_221))))), ((V)(0.95)), ((V)(1.06)));
}
q_217 = Call(land_40, V.Undef, p_215, ((V)(2.4)));
return Lit(ref _sh[4], _ln[4], X_216, ((V)(FY_35)), ((V)("front")), ((V)((1D + (0.16 * ToNum(q_217))))), ((V)((1D - (0.2 * ToNum(q_217))))));
return default;
}, 2, "popPose", false);
stage_60 = Fn((V _self222, int _argc223, V L_229, V back_230, V _a227, V _a228, V[] _rest224) => {
MC[] _mc258 = _mc;
V bd_231 = default;
V fl_232 = default;
V fo_233 = default;
V act_234 = default;
V cones_235 = default;
V dark_236 = default;
V cur_237 = default;
V val_238 = default;
V cap_239 = default;
V ct_240 = default;
if (_self222.IsNullish) _self222 = GlobalV;
bd_231 = Call(D_10, V.Undef, L_229, ((V)("inset:0;")));
if (Truthy(back_230)) {
Call(back_230, V.Undef, bd_231);
}
fl_232 = Call(D_10, V.Undef, L_229, ((V)("left:0;top:136px;width:320px;height:44px;background:repeating-linear-gradient(90deg,#8a5a3a 0 26px,#7a4e32 26px 28px);")));
Call(D_10, V.Undef, fl_232, ((V)("left:0;top:0;width:320px;height:4px;background:#c8905a;")));
fo_233 = Array_from(Lit(ref _sh[5], _ln[5], ((V)(9D))), Fn((V _arrowThis249, int _argc241, V __247, V i_248, V _a245, V _a246, V[] _rest242) => {
return Call(D_10, V.Undef, L_229, ((V)(JsStrBuf.Begin().S("left:").N((14D + (ToNum(i_248) * 36D))).S("px;top:172px;width:12px;height:6px;border-radius:6px 6px 0 0;background:#ffe9a0;box-shadow:0 0 8px 3px rgba(255,220,140,0.7);").End())));
}, 2, "", true));
act_234 = Call(D_10, V.Undef, L_229, ((V)("inset:0;")));
cones_235 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc258[14], Fn((V _arrowThis257, int _argc250, V i_256, V _a253, V _a254, V _a255, V[] _rest251) => {
return Call(D_10, V.Undef, L_229, ((V)("left:0;top:-10px;width:90px;height:190px;transform-origin:50% 0;clip-path:polygon(44% 0,56% 0,100% 100%,0 100%);background:linear-gradient(rgba(255,250,220,0.5),rgba(255,250,220,0.08));mix-blend-mode:screen;pointer-events:none;")));
}, 1, "", true));
dark_236 = Call(D_10, V.Undef, L_229, ((V)("inset:0;pointer-events:none;")));
cur_237 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc258[15], Fn((V _arrowThis266, int _argc259, V i_265, V _a262, V _a263, V _a264, V[] _rest260) => {
return Call(D_10, V.Undef, L_229, ((V)(JsStrBuf.Begin().S("top:0;width:170px;height:180px;").S((Truthy(i_265) ? "right:0;" : "left:0;")).S("background:repeating-linear-gradient(90deg,#a0182a 0 12px,#c8283a 12px 20px,#a0182a 20px 26px);box-shadow:inset ").S((Truthy(i_265) ? "6px" : "-6px")).S(" 0 10px rgba(0,0,0,0.4);z-index:50;").End())));
}, 1, "", true));
val_238 = Call(D_10, V.Undef, L_229, ((V)("left:-10px;top:0;width:340px;height:18px;background:repeating-radial-gradient(circle at 10px 0,#c8283a 0 9px,#a0182a 9px 10px) 0 0/20px 18px;z-index:51;box-shadow:0 3px 4px rgba(0,0,0,0.4);")));
cap_239 = Call(D_10, V.Undef, L_229, ((V)("left:0;bottom:8px;width:320px;text-align:center;font-weight:700;font-size:13px;line-height:1.1;z-index:60;padding:0 10px;box-sizing:border-box;-webkit-text-stroke:3px #2a0f4f;paint-order:stroke fill;color:#fff;")), ((V)("")));
ct_240 = ((V)(""));
return NewObj(3).Put("act", act_234).Put("bd", bd_231).Put("upd", Fn((V _self267, int _argc268, V t_274, V _a271, V _a272, V _a273, V[] _rest269) => {
MC[] _mc284 = _mc;
IC[] _ic282 = _ic;
V c_277 = default;
V sp_278 = default;
V dk_279 = default;
V ds_280 = default;
V tx_281 = default;
V q_276 = default;
if (_self267.IsNullish) _self267 = GlobalV;
{ V _t275 = _a271; if (_t275.IsUndef) _t275 = NewObj(0).V;
q_276 = _t275; }
c_277 = (GetC(q_276, "cur", ref _ic282[22]) is var _t283 && !_t283.IsNullish ? _t283 : ((V)(1D)));
SetC(GetC(GetI(cur_237, 0), "style", ref _ic282[23]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)(((-ToNum(c_277)) * 165D))), "toFixed", ref _mc284[16], ((V)(1D)))).S("px) scaleX(").V(InvokeC(((V)((1D - (ToNum(c_277) * 0.35)))), "toFixed", ref _mc284[17], ((V)(3D)))).S(")").End())), ref _ic282[24]);
SetC(GetC(GetI(cur_237, 1), "style", ref _ic282[25]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)((ToNum(c_277) * 165D))), "toFixed", ref _mc284[18], ((V)(1D)))).S("px) scaleX(").V(InvokeC(((V)((1D - (ToNum(c_277) * 0.35)))), "toFixed", ref _mc284[19], ((V)(3D)))).S(")").End())), ref _ic282[26]);
SetC(GetC(GetI(cur_237, 0), "style", ref _ic282[27]), "transformOrigin", ((V)("0 0")), ref _ic282[28]);
SetC(GetC(GetI(cur_237, 1), "style", ref _ic282[29]), "transformOrigin", ((V)("100% 0")), ref _ic282[30]);
InvokeC(fo_233, "forEach", ref _mc284[21], Fn((V _arrowThis293, int _argc285, V f_291, V i_292, V _a289, V _a290, V[] _rest286) => {
MC[] _mc294 = _mc;
IC[] _ic295 = _ic;
SetC(GetC(f_291, "style", ref _ic295[31]), "opacity", InvokeC(((V)((0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_274) * 2D))), i_292)))))))), "toFixed", ref _mc294[20], ((V)(2D))), ref _ic295[32]);
return default;
}, 2, "", true));
sp_278 = (GetC(q_276, "sp", ref _ic282[33]) is var _t296 && Truthy(_t296) ? _t296 : Arr());
InvokeC(cones_235, "forEach", ref _mc284[25], Fn((V _arrowThis305, int _argc297, V n_303, V i_304, V _a301, V _a302, V[] _rest298) => {
MC[] _mc307 = _mc;
IC[] _ic309 = _ic;
V s_306 = default;
s_306 = GetK(sp_278, i_304);
if (!(Truthy(s_306))) {
Call(show_16, V.Undef, n_303, (false ? V.True : V.False));
return default;
}
Call(show_16, V.Undef, n_303, (true ? V.True : V.False));
SetC(GetC(n_303, "style", ref _ic309[34]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)((ToNum(GetI(s_306, 0)) - 45D))), "toFixed", ref _mc307[22], ((V)(1D)))).S("px) rotate(").V(InvokeC((GetI(s_306, 1) is var _t308 && Truthy(_t308) ? _t308 : ((V)(0D))), "toFixed", ref _mc307[23], ((V)(1D)))).S("deg)").End())), ref _ic309[35]);
SetC(GetC(n_303, "style", ref _ic309[36]), "opacity", InvokeC((GetI(s_306, 2) is var _t310 && !_t310.IsNullish ? _t310 : ((V)(1D))), "toFixed", ref _mc307[24], ((V)(2D))), ref _ic309[37]);
return default;
}, 2, "", true));
dk_279 = (GetC(q_276, "dark", ref _ic282[38]) is var _t311 && Truthy(_t311) ? _t311 : ((V)(0D)));
ds_280 = GetC(q_276, "ds", ref _ic282[39]);
SetC(GetC(dark_236, "style", ref _ic282[40]), "background", ((V)((Truthy(ds_280) ? JsStrBuf.Begin().S("radial-gradient(ellipse 60px 80px at ").V(GetI(ds_280, 0)).S("px ").V(GetI(ds_280, 1)).S("px, rgba(8,4,20,0) 60%, rgba(8,4,20,").V(dk_279).S(") 100%)").End() : JsStrBuf.Begin().S("rgba(8,4,20,").V(dk_279).S(")").End()))), ref _ic282[41]);
tx_281 = (Truthy(GetC(q_276, "cap", ref _ic282[43])) ? GetI(GetC(q_276, "cap", ref _ic282[42]), 0) : ((V)("")));
if (!SEq(tx_281, ct_240)) {
ct_240 = tx_281;
SetC(cap_239, "textContent", tx_281, ref _ic282[44]);
}
SetC(GetC(cap_239, "style", ref _ic282[47]), "opacity", (Truthy(GetC(q_276, "cap", ref _ic282[46])) ? InvokeC(GetI(GetC(q_276, "cap", ref _ic282[45]), 1), "toFixed", ref _mc284[26], ((V)(3D))) : ((V)("0"))), ref _ic282[48]);
if (Truthy(GetC(q_276, "cap", ref _ic282[49]))) {
SetC(GetC(cap_239, "style", ref _ic282[51]), "color", (GetI(GetC(q_276, "cap", ref _ic282[50]), 2) is var _t312 && Truthy(_t312) ? _t312 : ((V)("#fff"))), ref _ic282[52]);
}
return default;
}, 2, "upd", false)).V;
return default;
}, 2, "stage", false);
verse_65 = Fn((V _self313, int _argc314, V o_320, V _a317, V _a318, V _a319, V[] _rest315) => {
IC[] _ic321 = _ic;
if (_self313.IsNullish) _self313 = GlobalV;
return NewObj(5).Put("a", GetC(o_320, "a", ref _ic321[53])).Put("b", Add(GetC(o_320, "a", ref _ic321[54]), ((V)(50D)))).Put("rgb", GetC(o_320, "rgb", ref _ic321[55])).Put("lit", Fn((V _arrowThis329, int _argc322, V t_328, V _a325, V _a326, V _a327, V[] _rest323) => {
return ((V)((0.85 + (0.15 * FdLibm.Exp(((-((ToNum(t_328) / B_34) % 1D)) * 5D))))));
}, 1, "lit", true)).Put("mk", Fn((V _self330, int _argc331, V L_337, V _a334, V _a335, V _a336, V[] _rest332) => {
MC[] _mc357 = _mc;
IC[] _ic347 = _ic;
V S_338 = default;
V ns_339 = default;
V fxs_340 = default;
V bn_341 = default;
V nm_342 = default;
V wa_343 = default;
V pg_344 = default;
V fx_345 = default;
V X3_346 = default;
if (_self330.IsNullish) _self330 = GlobalV;
S_338 = Call(stage_60, V.Undef, L_337, GetC(o_320, "back", ref _ic347[56]));
ns_339 = InvokeC(GetC(o_320, "who", ref _ic347[61]), "map", ref _mc357[27], Fn((V _arrowThis355, int _argc348, V w_354, V _a351, V _a352, V _a353, V[] _rest349) => {
IC[] _ic356 = _ic;
return (Truthy(GetC(GetK(SIG_57, GetI(w_354, 0)), "sl", ref _ic356[60])) ? Call(sliced_52, V.Undef, GetC(S_338, "act", ref _ic356[57]), GetI(w_354, 0), ((V)(W_36)), GetC(GetK(SIG_57, GetI(w_354, 0)), "sl", ref _ic356[58])) : Call(actor_17, V.Undef, GetC(S_338, "act", ref _ic356[59]), GetI(w_354, 0), ((V)(W_36))));
}, 1, "", true));
fxs_340 = InvokeC(GetC(o_320, "who", ref _ic347[64]), "map", ref _mc357[29], Fn((V _arrowThis365, int _argc358, V w_364, V _a361, V _a362, V _a363, V[] _rest359) => {
MC[] _mc367 = _mc;
IC[] _ic366 = _ic;
return (Truthy(GetC(GetK(SIG_57, GetI(w_364, 0)), "fx", ref _ic366[63])) ? InvokeC(GetK(SIG_57, GetI(w_364, 0)), "fx", ref _mc367[28], GetC(S_338, "act", ref _ic366[62])) : V.Null);
}, 1, "", true));
bn_341 = Call(banner_62, V.Undef, L_337, GetC(o_320, "title", ref _ic347[65]), GetC(o_320, "c1", ref _ic347[66]), GetC(o_320, "c2", ref _ic347[67]));
nm_342 = Call(D_10, V.Undef, L_337, ((V)("left:0;top:22px;width:320px;text-align:center;z-index:40;display:none;font-weight:700;-webkit-text-stroke:3px #2a0f4f;paint-order:stroke fill;color:#fff;")), ((V)("")));
wa_343 = Call(wash_63, V.Undef, L_337, GetC(o_320, "c2", ref _ic347[68]));
pg_344 = Call(glow_24, V.Undef, L_337, ((V)("rgba(170,245,255,0.95)")), ((V)(26D)), ((V)("z-index:46;")));
fx_345 = (Truthy(GetC(o_320, "fx", ref _ic347[70])) ? InvokeC(o_320, "fx", ref _mc357[30], GetC(S_338, "act", ref _ic347[69])) : V.Null);
X3_346 = Arr(((V)(74D)), ((V)(160D)), ((V)(246D)));
return Fn((V _arrowThis375, int _argc368, V t_374, V _a371, V _a372, V _a373, V[] _rest369) => {
MC[] _mc417 = _mc;
IC[] _ic380 = _ic;
double sol_376 = 0;
V gr_377 = default;
double shk_378 = 0;
double sw_379 = 0;
sol_376 = ((GeN(t_374, 4D) && LtN(t_374, 28D)) ? System.Math.Floor(((ToNum(t_374) - 4D) / 8D)) : (-1D));
gr_377 = (GeN(t_374, 28D) ? V.True : V.False);
shk_378 = 0D;
Call(put_15, V.Undef, bn_341, ((V)(160D)), ((V)(40D)), ((V)((ToNum(Call(P_11, V.Undef, t_374, ((V)(0.2)), ((V)(0.8)), GetC(E_12, "back", ref _ic380[71]))) * (1D + (0.04 * FdLibm.Sin((ToNum(t_374) * 6D))))))), ((V)(0D)), ((V)((LtN(t_374, 4D) ? (1D - ToNum(Call(P_11, V.Undef, t_374, ((V)(3.4)), ((V)(4D))))) : 0D))));
if ((sol_376 >= 0D)) {
V w_381 = default;
double u_382 = 0;
w_381 = GetIdx(GetC(o_320, "who", ref _ic380[72]), sol_376);
u_382 = ((ToNum(t_374) - 4D) - (sol_376 * 8D));
SetC(nm_342, "innerHTML", ((V)(JsStrBuf.Begin().S("<div style=\"font-size:20px;\">").V(GetI(w_381, 1)).S("</div><div style=\"font-size:11px;color:").V(GetC(o_320, "c1", ref _ic380[73])).S(";\">").V(GetI(w_381, 2)).S("</div>").End())), ref _ic380[74]);
Call(put_15, V.Undef, nm_342, ((V)(160D)), (GetC(GetK(SIG_57, GetI(w_381, 0)), "nmY", ref _ic380[75]) is var _t383 && Truthy(_t383) ? _t383 : ((V)(36D))), ((V)(1D)), ((V)(0D)), ((V)((ToNum(Call(win_14, V.Undef, t_374, ((V)((4D + (sol_376 * 8D)))), ((V)((12D + (sol_376 * 8D)))), ((V)(0.3)))) * ((u_382 < 3.4) ? 1D : (1D - ToNum(Call(P_11, V.Undef, ((V)(u_382)), ((V)(3.4)), ((V)(4D))))))))));
} else {
Call(show_16, V.Undef, nm_342, (false ? V.True : V.False));
}
InvokeC(ns_339, "forEach", ref _mc417[35], Fn((V _arrowThis392, int _argc384, V n_390, V i_391, V _a388, V _a389, V[] _rest385) => {
MC[] _mc402 = _mc;
IC[] _ic399 = _ic;
V w_393 = default;
V sg_394 = default;
V X_395 = default;
V s_396 = default;
double u_397 = 0;
V ch_398 = default;
w_393 = GetK(GetC(o_320, "who", ref _ic399[76]), i_391);
sg_394 = GetK(SIG_57, GetI(w_393, 0));
X_395 = GetK(X3_346, i_391);
s_396 = V.Undef;
u_397 = (-1D);
ch_398 = (false ? V.True : V.False);
if (LtN(t_374, 3D)) {
s_396 = (Call(go_19, V.Undef, t_374, Arr(Arr(((V)(0D)), ((V)((SEqN(i_391, 0D) ? (-40D) : (SEqN(i_391, 2D) ? 360D : 160D)))), ((V)((SEqN(i_391, 1D) ? 210D : FY_35)))), Arr(((V)((1.6 + (ToNum(i_391) * 0.3)))), X_395, ((V)(FY_35)))), Lit(ref _sh[6], _ln[6], ((V)(FY_35)), ((V)("front")), i_391)) is var _t400 && Truthy(_t400) ? _t400 : Lit(ref _sh[7], _ln[7], X_395, ((V)(FY_35)), ((V)("front"))));
} else {
if (LtN(t_374, 4D)) {
s_396 = Call(dance_20, V.Undef, t_374, X_395, ((V)(FY_35)), ((V)("bounce")), ((V)(B_34)), ((V)((ToNum(i_391) * 0.3))));
} else {
if (SEqN(i_391, sol_376)) {
double m_401 = 0;
u_397 = ((ToNum(t_374) - 4D) - (sol_376 * 8D));
m_401 = (ToNum(Call(P_11, V.Undef, ((V)(u_397)), ((V)(0D)), ((V)(0.8)))) * (1D - ToNum(Call(P_11, V.Undef, ((V)(u_397)), ((V)(7.2)), ((V)(8D))))));
s_396 = InvokeC(sg_394, "m", ref _mc402[31], ((V)(u_397)), Call(lerp_29, V.Undef, X_395, ((V)(160D)), ((V)(m_401))), ((V)(FY_35)), (false ? V.True : V.False));
SetC(s_396, "k", ((V)((ToNum((GetC(s_396, "k", ref _ic399[77]) is var _t403 && Truthy(_t403) ? _t403 : ((V)(1D)))) * (1D + (0.25 * m_401))))), ref _ic399[78]);
} else {
if ((sol_376 >= 0D)) {
V sl_404 = default;
double uu_405 = 0;
double m_406 = 0;
sl_404 = InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "filter", ref _mc402[32], Fn((V _arrowThis414, int _argc407, V j_413, V _a410, V _a411, V _a412, V[] _rest408) => {
return (!SEqN(j_413, sol_376) ? V.True : V.False);
}, 1, "", true)), "indexOf", ref _mc402[33], i_391);
uu_405 = ((ToNum(t_374) - 4D) - (sol_376 * 8D));
m_406 = (ToNum(Call(P_11, V.Undef, ((V)(uu_405)), ((V)(0D)), ((V)(0.8)))) * (1D - ToNum(Call(P_11, V.Undef, ((V)(uu_405)), ((V)(7.2)), ((V)(8D))))));
s_396 = Call(dance_20, V.Undef, t_374, Call(lerp_29, V.Undef, X_395, ((V)((Truthy(sl_404) ? 268D : 52D))), ((V)(m_406))), ((V)(FY_35)), ((V)("sway")), ((V)(B_34)), i_391);
SetC(s_396, "k", ((V)(0.85)), ref _ic399[79]);
} else {
double pu_415 = 0;
pu_415 = (ToNum(t_374) - 28D);
if ((SEq(i_391, GetC(o_320, "pop", ref _ic399[80])) && (pu_415 < 2.8))) {
s_396 = Call(popPose_58, V.Undef, ((V)(pu_415)), X_395);
Call(popGlint_59, V.Undef, pg_344, ((V)(pu_415)), Add(X_395, ((V)(((160D - ToNum(X_395)) * 0.2)))));
} else {
u_397 = (pu_415 % 8D);
ch_398 = (true ? V.True : V.False);
s_396 = InvokeC(sg_394, "m", ref _mc402[34], ((V)(u_397)), X_395, ((V)(FY_35)), (true ? V.True : V.False));
}
}
}
}
}
Call(posA_53, V.Undef, n_390, s_396);
if (Truthy(GetK(fxs_340, i_391))) {
InvokeK(fxs_340, i_391, ((V)(u_397)), s_396, ((u_397 >= 0D) ? V.True : V.False), ch_398);
}
if (Truthy((s_396 is var _t416 && !Truthy(_t416) ? _t416 : GetC(s_396, "shk", ref _ic399[81])))) {
shk_378 = Max(shk_378, ToNum(GetC(s_396, "shk", ref _ic399[82])));
}
return default;
}, 2, "", true));
if (!(Truthy((gr_377 is var _t418 && !Truthy(_t418) ? _t418 : (((ToNum(t_374) - 28D) < 2.8) ? V.True : V.False))))) {
Call(show_16, V.Undef, pg_344, (false ? V.True : V.False));
}
if (Truthy(fx_345)) {
Call(fx_345, V.Undef, t_374, ((V)(sol_376)));
}
SetC(GetC(wa_343, "style", ref _ic380[83]), "opacity", InvokeC(((V)(((Truthy(gr_377) ? 0.34 : 0.14) * ToNum(Call(beatW_64, V.Undef, t_374))))), "toFixed", ref _mc417[36], ((V)(3D))), ref _ic380[84]);
SetC(GetC(L_337, "style", ref _ic380[85]), "transform", ((V)(((shk_378 > 0.05) ? JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_374) * 90D)) * shk_378))), "toFixed", ref _mc417[37], ((V)(1D)))).S("px,").V(InvokeC(((V)(((FdLibm.Cos((ToNum(t_374) * 77D)) * shk_378) * 0.6))), "toFixed", ref _mc417[38], ((V)(1D)))).S("px)").End() : ""))), ref _ic380[86]);
sw_379 = (FdLibm.Sin((ToNum(t_374) * 1.3)) * 18D);
InvokeC(S_338, "upd", ref _mc417[39], t_374, Lit(ref _sh[8], _ln[8], ((sol_376 >= 0D) ? Arr(Arr(((V)(160D)), ((V)(0D)), ((V)(1D)))) : Arr(Arr(((V)(74D)), ((V)(sw_379)), ((V)(0.8))), Arr(((V)(160D)), ((V)(((-sw_379) * 0.6))), ((V)(0.8))), Arr(((V)(246D)), ((V)((-sw_379))), ((V)(0.8))))), ((V)(((sol_376 >= 0D) ? 0.35 : 0.1))), ((sol_376 >= 0D) ? Arr(((V)(160D)), ((V)(120D))) : V.Null), Call(lyr_61, V.Undef, t_374, GetC(o_320, "lyr", ref _ic380[87]))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V;
return default;
}, 1, "verse", false);
mk_68 = Fn((V _self419, int _argc420, V _a422, V _a423, V _a424, V _a425, V[] _rest421) => {
MC[] _mc469 = _mc;
V S_426 = default;
V BK_427 = default;
V FR_428 = default;
if (_self419.IsNullish) _self419 = GlobalV;
S_426 = Arr();
PushC(S_426, ref _mc469[43], NewObj(5).Put("a", ((V)(0D))).Put("b", ((V)(30D))).Put("rgb", ((V)("255,220,170"))).Put("lit", Fn((V _arrowThis436, int _argc429, V t_435, V _a432, V _a433, V _a434, V[] _rest430) => {
return ((V)((0.5 + (0.4 * ToNum(Call(P_11, V.Undef, t_435, ((V)(2D)), ((V)(5D))))))));
}, 1, "lit", true)).Put("mk", Fn((V _self437, int _argc438, V L_444, V _a441, V _a442, V _a443, V[] _rest439) => {
IC[] _ic457 = _ic;
V St_445 = default;
V mi_446 = default;
V sp_447 = default;
V ti_448 = default;
if (_self437.IsNullish) _self437 = GlobalV;
St_445 = Call(stage_60, V.Undef, L_444, Fn((V _arrowThis456, int _argc449, V bd_455, V _a452, V _a453, V _a454, V[] _rest450) => {
return Call(D_10, V.Undef, bd_455, ((V)("inset:0;background:radial-gradient(ellipse at 50% 30%,#5a2a8a,#1a0a3a 75%);")));
}, 1, "", true));
mi_446 = Call(actor_17, V.Undef, GetC(St_445, "act", ref _ic457[88]), ((V)("mittens")), ((V)((W_36 + 8D))));
sp_447 = Call(bub_21, V.Undef, L_444);
ti_448 = Call(D_10, V.Undef, L_444, ((V)("left:0;top:46px;width:320px;text-align:center;font-weight:700;z-index:55;-webkit-text-stroke:4px #2a0f4f;paint-order:stroke fill;color:#ffd66b;")), ((V)("<div style=\"font-size:30px;\">SQUISH SQUAD</div><div style=\"font-size:15px;color:#fff;\">THE MUSICAL</div>")));
return Fn((V _arrowThis465, int _argc458, V t_464, V _a461, V _a462, V _a463, V[] _rest459) => {
MC[] _mc468 = _mc;
IC[] _ic467 = _ic;
V c_466 = default;
c_466 = Call(P_11, V.Undef, t_464, ((V)(3.6)), ((V)(6.4)), GetC(E_12, "io", ref _ic467[89]));
SetC(GetC(ti_448, "style", ref _ic467[90]), "opacity", InvokeC(((V)((ToNum(Call(P_11, V.Undef, t_464, ((V)(0.4)), ((V)(1.2)))) * (1D - ToNum(Call(P_11, V.Undef, t_464, ((V)(3.4)), ((V)(4D)))))))), "toFixed", ref _mc468[40], ((V)(3D))), ref _ic467[91]);
SetC(GetC(ti_448, "style", ref _ic467[92]), "transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(((V)((1D + (0.03 * FdLibm.Sin((ToNum(t_464) * 3D)))))), "toFixed", ref _mc468[41], ((V)(3D)))).S(")").End())), ref _ic467[93]);
Call(pose_18, V.Undef, mi_446, (LtN(t_464, 22D) ? NewObj(2).Spread(Call(dance_20, V.Undef, t_464, ((V)(160D)), ((V)(FY_35)), ((V)((LtN(t_464, 14D) ? "sway" : "bounce"))), ((V)(B_34)))).Put("k", ((V)(1.15))).V : NewObj(2).Spread(Call(dance_20, V.Undef, t_464, ((V)(160D)), ((V)(FY_35)), ((V)("jump")), ((V)(B_34)))).Put("k", ((V)(1.15))).V));
InvokeC(St_445, "upd", ref _mc468[42], t_464, Lit(ref _sh[9], _ln[9], c_466, Arr(Arr(((V)(160D)), ((V)((FdLibm.Sin(ToNum(t_464)) * 4D))), Call(P_11, V.Undef, t_464, ((V)(5D)), ((V)(6D))))), ((V)((0.55 * (1D - ToNum(Call(P_11, V.Undef, t_464, ((V)(22D)), ((V)(23D)))))))), Arr(((V)(160D)), ((V)(120D))), Call(lyr_61, V.Undef, t_464, Arr(Arr(((V)(7D)), ((V)(11D)), ((V)("Every friend has got a groove,"))), Arr(((V)(11D)), ((V)(15D)), ((V)("every paw has got a move!"))), Arr(((V)(15D)), ((V)(19D)), ((V)("Squish in close and feel the beat,"))), Arr(((V)(19D)), ((V)(23D)), ((V)("jump up, friends, get on your feet!"))), Arr(((V)(23D)), ((V)(30D)), ((V)("Squish, squish, SQUAD! Everybody move!")), ((V)("#ffd66b")))))));
Call(sp_447, V.Undef, V.Null);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_426, ref _mc469[44], Call(verse_65, V.Undef, Lit(ref _sh[11], _ln[11], ((V)(30D)), ((V)("255,170,190")), ((V)("SNACK SHACK!")), ((V)("#ffd66b")), ((V)("#ff6fa8")), ((V)(2D)), Arr(Arr(((V)("mallow")), ((V)("Mallow")), ((V)("Toasty Twirl"))), Arr(((V)("frybo")), ((V)("Frybo")), ((V)("Fry Shuffle"))), Arr(((V)("bunbun")), ((V)("Bunbun")), ((V)("Stack Attack")))), Fn((V _arrowThis477, int _argc470, V bd_476, V _a473, V _a474, V _a475, V[] _rest471) => {
Call(D_10, V.Undef, bd_476, ((V)("inset:0;background:linear-gradient(#ff9ab8,#ffd0a0);")));
Call(D_10, V.Undef, bd_476, ((V)("left:0;top:60px;width:320px;height:80px;background:repeating-linear-gradient(90deg,#fff 0 16px,#ff6f8a 16px 32px);opacity:0.5;")));
Call(D_10, V.Undef, bd_476, ((V)("left:12px;top:26px;width:78px;height:20px;border-radius:6px;background:#2a0f4f;border:2px solid #ffd66b;box-shadow:0 0 10px #ff6fa8;color:#ffd66b;font-weight:700;font-size:10px;text-align:center;line-height:20px;")), ((V)("SNACK SHACK")));
return default;
}, 1, "back", true), Fn((V _arrowThis485, int _argc478, V p_484, V _a481, V _a482, V _a483, V[] _rest479) => {
return Call(parts_23, V.Undef, p_484, ((V)(14D)), ((V)("width:5px;height:2px;border-radius:1px;background:#fff6c8;")), V.Null, Fn((V _arrowThis494, int _argc486, V i_492, V t_493, V _a490, V _a491, V[] _rest487) => {
double a_495 = 0;
a_495 = (((ToNum(t_493) * 0.35) + (ToNum(i_492) / 14D)) % 1D);
return Lit(ref _sh[10], _ln[10], ((V)((20D + ((ToNum(i_492) * 47D) % 290D)))), ((V)((a_495 * 150D))), ((V)(((ToNum(t_493) * 200D) + (ToNum(i_492) * 40D)))), ((V)(0.9)));
return default;
}, 2, "", true));
}, 1, "fx", true), Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Toast it up and twirl around!"))), Arr(((V)(12D)), ((V)(20D)), ((V)("Fry-shuffle sliding on the ground!"))), Arr(((V)(20D)), ((V)(28D)), ((V)("Stack it, smack it, burger high!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#ffd66b"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Snack Shack in the groove!")), ((V)("#ffd66b")))))));
PushC(S_426, ref _mc469[46], Call(verse_65, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(80D)), ((V)("110,200,255")), ((V)("UNDER THE SEA!")), ((V)("#8fe8ff")), ((V)("#3a8ac8")), ((V)(0D)), Arr(Arr(((V)("finn")), ((V)("Finn")), ((V)("Splash Dance"))), Arr(((V)("octo")), ((V)("Octo")), ((V)("Tentacle Tango"))), Arr(((V)("marina")), ((V)("Marina")), ((V)("Mermaid Splash")))), Fn((V _arrowThis503, int _argc496, V bd_502, V _a499, V _a500, V _a501, V[] _rest497) => {
MC[] _mc513 = _mc;
Call(D_10, V.Undef, bd_502, ((V)("inset:0;background:linear-gradient(#5ac8f0,#1a5aa0);")));
Call(D_10, V.Undef, bd_502, ((V)("left:0;top:0;width:320px;height:140px;background:repeating-linear-gradient(100deg,rgba(255,255,255,0.08) 0 10px,rgba(255,255,255,0) 10px 40px);")));
InvokeC(Arr(((V)(30D)), ((V)(70D)), ((V)(250D)), ((V)(290D))), "forEach", ref _mc513[45], Fn((V _arrowThis512, int _argc504, V x_510, V i_511, V _a508, V _a509, V[] _rest505) => {
return Call(D_10, V.Undef, bd_502, ((V)(JsStrBuf.Begin().S("left:").V(x_510).S("px;top:").N((70D + ((ToNum(i_511) % 2D) * 14D))).S("px;width:10px;height:70px;border-radius:10px;background:#3ab07a;transform-origin:50% 100%;transform:rotate(").N((NumTruthy((ToNum(i_511) % 2D)) ? 6D : (-6D))).S("deg);").End())));
}, 2, "", true));
return default;
}, 1, "back", true), Fn((V _arrowThis521, int _argc514, V p_520, V _a517, V _a518, V _a519, V[] _rest515) => {
return Call(parts_23, V.Undef, p_520, ((V)(16D)), ((V)("width:7px;height:7px;border-radius:50%;border:1.5px solid rgba(255,255,255,0.8);box-sizing:border-box;")), V.Null, Fn((V _arrowThis530, int _argc522, V i_528, V t_529, V _a526, V _a527, V[] _rest523) => {
double a_531 = 0;
a_531 = (((ToNum(t_529) * 0.25) + (ToNum(i_528) / 16D)) % 1D);
return Lit(ref _sh[12], _ln[12], ((V)(((14D + ((ToNum(i_528) * 41D) % 300D)) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_529) * 2D))), i_528))) * 4D)))), ((V)((150D - (a_531 * 150D)))), ((V)((0.6 + ((ToNum(i_528) % 3D) * 0.4)))), ((V)(0.9)));
return default;
}, 2, "", true));
}, 1, "fx", true), Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Splashing waves and dolphin flips,"))), Arr(((V)(12D)), ((V)(20D)), ((V)("eight arms tango, swirls and dips,"))), Arr(((V)(20D)), ((V)(28D)), ((V)("mermaid tail goes flick-flick-flash!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#8fe8ff"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Make a splash!")), ((V)("#8fe8ff")))))));
PushC(S_426, ref _mc469[48], Call(verse_65, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(130D)), ((V)("255,220,120")), ((V)("FRUIT PATCH!")), ((V)("#a6f06a")), ((V)("#ffb84a")), ((V)(1D)), Arr(Arr(((V)("pina")), ((V)("Pina")), ((V)("Tropical Sway"))), Arr(((V)("berri")), ((V)("Berri")), ((V)("Berry Bop"))), Arr(((V)("peachy")), ((V)("Peachy")), ((V)("Orchard Drop")))), Fn((V _arrowThis539, int _argc532, V bd_538, V _a535, V _a536, V _a537, V[] _rest533) => {
MC[] _mc548 = _mc;
Call(D_10, V.Undef, bd_538, ((V)("inset:0;background:linear-gradient(#8fe0ff,#fff2b0);")));
Call(D_10, V.Undef, bd_538, ((V)("left:250px;top:14px;width:36px;height:36px;border-radius:50%;background:#ffd23a;box-shadow:0 0 20px 8px rgba(255,210,58,0.6);")));
Call(D_10, V.Undef, bd_538, ((V)("left:-20px;top:96px;width:360px;height:44px;border-radius:50% 50% 0 0;background:#7ac85a;")));
InvokeC(Arr(((V)(40D)), ((V)(120D)), ((V)(200D))), "forEach", ref _mc548[47], Fn((V _arrowThis547, int _argc540, V x_546, V _a543, V _a544, V _a545, V[] _rest541) => {
return Call(D_10, V.Undef, bd_538, ((V)(JsStrBuf.Begin().S("left:").V(x_546).S("px;top:72px;width:46px;height:40px;border-radius:50%;background:radial-gradient(circle at 30% 40%,#ff5a6a 0 4px,transparent 5px),radial-gradient(circle at 70% 60%,#ffb84a 0 4px,transparent 5px),#4a9a4a;").End())));
}, 1, "", true));
return default;
}, 1, "back", true), Fn((V _arrowThis556, int _argc549, V p_555, V _a552, V _a553, V _a554, V[] _rest550) => {
return Call(parts_23, V.Undef, p_555, ((V)(8D)), ((V)("width:6px;height:9px;border-radius:50% 0;background:#6ac04a;")), V.Null, Fn((V _arrowThis565, int _argc557, V i_563, V t_564, V _a561, V _a562, V[] _rest558) => {
double a_566 = 0;
a_566 = (((ToNum(t_564) * 0.18) + (ToNum(i_563) / 8D)) % 1D);
return Lit(ref _sh[14], _ln[14], ((V)((((((ToNum(i_563) * 53D) + (ToNum(t_564) * 14D)) % 330D) - 5D) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_564) * 2D))), i_563))) * 8D)))), ((V)((a_566 * 140D))), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_564) * 2D))), i_563))) * 60D))), ((V)(0.8)));
return default;
}, 2, "", true));
}, 1, "fx", true), Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Tropical sway in the sun,"))), Arr(((V)(12D)), ((V)(20D)), ((V)("berry bop, the fun\u2019s begun,"))), Arr(((V)(20D)), ((V)(28D)), ((V)("peachy drops right off the tree!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#a6f06a"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Fruity and free!")), ((V)("#a6f06a")))))));
PushC(S_426, ref _mc469[50], Call(verse_65, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(180D)), ((V)("200,150,255")), ((V)("DREAMLAND!")), ((V)("#c9a6ff")), ((V)("#ff8fd0")), ((V)(1D)), Arr(Arr(((V)("pixie")), ((V)("Pixie")), ((V)("Pixie Jig"))), Arr(((V)("drako")), ((V)("Drako")), ((V)("Rawr Rumble"))), Arr(((V)("ember")), ((V)("Flicker")), ((V)("Phoenix Inferno")))), Fn((V _arrowThis574, int _argc567, V bd_573, V _a570, V _a571, V _a572, V[] _rest568) => {
MC[] _mc575 = _mc;
Call(D_10, V.Undef, bd_573, ((V)("inset:0;background:linear-gradient(#2a1a6a,#8a5ac8);")));
InvokeC(bd_573, "appendChild", ref _mc575[49], Call(stars_30, V.Undef, bd_573, ((V)(60D)), ((V)(320D)), ((V)(120D)), ((V)(9D)), ((V)("#fff")), ((V)(1.3))));
Call(D_10, V.Undef, bd_573, ((V)("left:40px;top:30px;width:240px;height:240px;border-radius:50%;background:radial-gradient(circle,transparent 52%,#ff6f8a 52% 56%,#ffb84a 56% 60%,#ffe66b 60% 64%,#7ae07a 64% 68%,#6ab0ff 68% 72%,#b07aff 72% 76%,transparent 76%);opacity:0.75;")));
return default;
}, 1, "back", true), Fn((V _arrowThis583, int _argc576, V p_582, V _a579, V _a580, V _a581, V[] _rest577) => {
return Call(parts_23, V.Undef, p_582, ((V)(14D)), ((V)("width:8px;height:8px;color:#fff6a0;")), CH_37, Fn((V _arrowThis592, int _argc584, V i_590, V t_591, V _a588, V _a589, V[] _rest585) => {
double a_593 = 0;
a_593 = (((ToNum(t_591) * 0.3) + (ToNum(i_590) / 14D)) % 1D);
return Lit(ref _sh[16], _ln[16], ((V)(((10D + ((ToNum(i_590) * 61D) % 300D)) + (FdLibm.Sin(ToNum(Add(t_591, i_590))) * 6D)))), ((V)((10D + ((ToNum(i_590) * 37D) % 110D)))), ((V)(((ToNum(t_591) * 90D) + (ToNum(i_590) * 30D)))), ((V)((0.5 + (0.5 * FdLibm.Sin((System.Math.PI * a_593)))))), ((V)(FdLibm.Sin((System.Math.PI * a_593)))));
return default;
}, 2, "", true));
}, 1, "fx", true), Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Pixie jig with sparkly dust,"))), Arr(((V)(12D)), ((V)(20D)), ((V)("dragon rumble, rawr we must,"))), Arr(((V)(20D)), ((V)(28D)), ((V)("phoenix flames light up the night!"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Squish, squish, SQUAD!")), ((V)("#c9a6ff"))), Arr(((V)(38D)), ((V)(46D)), ((V)("Shining bright!")), ((V)("#c9a6ff")))))));
PushC(S_426, ref _mc469[52], NewObj(5).Put("a", ((V)(230D))).Put("b", ((V)(240D))).Put("rgb", ((V)("120,120,200"))).Put("lit", Fn((V _arrowThis601, int _argc594, V t_600, V _a597, V _a598, V _a599, V[] _rest595) => {
return ((V)(0.1));
}, 1, "lit", true)).Put("mk", Fn((V _self602, int _argc603, V L_609, V _a606, V _a607, V _a608, V[] _rest604) => {
IC[] _ic621 = _ic;
V St_610 = default;
V bo_611 = default;
V sp_612 = default;
if (_self602.IsNullish) _self602 = GlobalV;
St_610 = Call(stage_60, V.Undef, L_609, Fn((V _arrowThis620, int _argc613, V bd_619, V _a616, V _a617, V _a618, V[] _rest614) => {
return Call(D_10, V.Undef, bd_619, ((V)("inset:0;background:#120826;")));
}, 1, "", true));
bo_611 = Call(actor_17, V.Undef, GetC(St_610, "act", ref _ic621[94]), ((V)("boo")), ((V)(W_36)));
sp_612 = Call(bub_21, V.Undef, L_609);
return Fn((V _arrowThis629, int _argc622, V t_628, V _a625, V _a626, V _a627, V[] _rest623) => {
MC[] _mc630 = _mc;
Call(pose_18, V.Undef, bo_611, Call(go_19, V.Undef, t_628, Arr(Arr(((V)(0D)), ((V)(360D)), ((V)(140D)), Lit(ref _sh[18], _ln[18], ((V)("float")))), Arr(((V)(3D)), ((V)(160D)), ((V)(140D)))), Lit(ref _sh[19], _ln[19], ((V)("float")), ((V)(FY_35)))));
InvokeC(St_610, "upd", ref _mc630[51], t_628, Lit(ref _sh[20], _ln[20], Arr(Arr(((V)(160D)), ((V)(0D)), ((V)((0.7 * ToNum(Call(P_11, V.Undef, t_628, ((V)(2.5)), ((V)(3.5))))))))), ((V)(0.85)), Arr(((V)(160D)), ((V)(118D)))));
Call(lines_22, V.Undef, sp_612, t_628, Arr(Arr(((V)(4D)), ((V)(9D)), ((V)("...one more time?")), ((V)("b")))), Lit(ref _sh[21], _ln[21], Arr(((V)(160D)), ((V)(84D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
BK_427 = Arr(((V)("frybo")), ((V)("octo")), ((V)("pina")), ((V)("pixie")), ((V)("peachy")), ((V)("marina")), ((V)("bunbun")));
FR_428 = Arr(((V)("mallow")), ((V)("finn")), ((V)("berri")), ((V)("mittens")), ((V)("boo")), ((V)("drako")), ((V)("ember")));
PushC(S_426, ref _mc469[71], NewObj(6).Put("a", ((V)(240D))).Put("b", ((V)(285D))).Put("rgb", ((V)("255,200,240"))).Put("inF", (false ? V.True : V.False)).Put("lit", Fn((V _arrowThis638, int _argc631, V t_637, V _a634, V _a635, V _a636, V[] _rest632) => {
return ((V)((1D + (0.25 * FdLibm.Exp(((-((ToNum(t_637) / B_34) % 1D)) * 5D))))));
}, 1, "lit", true)).Put("mk", Fn((V _self639, int _argc640, V L_646, V _a643, V _a644, V _a645, V[] _rest641) => {
MC[] _mc676 = _mc;
IC[] _ic686 = _ic;
V St_647 = default;
V bn_648 = default;
V fn_649 = default;
V STY_650 = default;
V bg_651 = default;
V G_652 = default;
V gx_653 = default;
V gn_654 = default;
V wa_655 = default;
V pg_656 = default;
V gb_657 = default;
V cf_658 = default;
if (_self639.IsNullish) _self639 = GlobalV;
St_647 = Call(stage_60, V.Undef, L_646, Fn((V _arrowThis666, int _argc659, V bd_665, V _a662, V _a663, V _a664, V[] _rest660) => {
Call(D_10, V.Undef, bd_665, ((V)("inset:0;background:conic-gradient(from 0deg at 50% 100%,#ff6fa8,#ffd66b,#8fe8ff,#a6f06a,#c9a6ff,#ff6fa8);")));
return default;
}, 1, "", true));
bn_648 = InvokeC(BK_427, "map", ref _mc676[53], Fn((V _arrowThis674, int _argc667, V k_673, V _a670, V _a671, V _a672, V[] _rest668) => {
IC[] _ic675 = _ic;
return Call(actor_17, V.Undef, GetC(St_647, "act", ref _ic675[95]), k_673, ((V)((W_36 - 12D))));
}, 1, "", true));
fn_649 = InvokeC(FR_428, "map", ref _mc676[54], Fn((V _arrowThis684, int _argc677, V k_683, V _a680, V _a681, V _a682, V[] _rest678) => {
IC[] _ic685 = _ic;
return Call(actor_17, V.Undef, GetC(St_647, "act", ref _ic685[96]), k_683, ((V)((W_36 - 4D))));
}, 1, "", true));
STY_650 = Arr(((V)("bounce")), ((V)("sway")), ((V)("jump")), ((V)("twirl")), ((V)("shuffle")), ((V)("spin")), ((V)("wave")));
bg_651 = GetC(GetC(St_647, "bd", ref _ic686[97]), "firstChild", ref _ic686[98]);
G_652 = Call(guests_66, V.Undef, InvokeC(BK_427, "concat", ref _mc676[55], FR_428));
gx_653 = InvokeC(InvokeC(Arr(((V)(138D)), ((V)(182D)), ((V)(94D)), ((V)(226D))), "slice", ref _mc676[56], ((V)(0D)), GetLen(G_652)), "sort", ref _mc676[57], Fn((V _arrowThis695, int _argc687, V a_693, V b_694, V _a691, V _a692, V[] _rest688) => {
return ((V)((ToNum(a_693) - ToNum(b_694))));
}, 2, "", true));
gn_654 = InvokeC(G_652, "map", ref _mc676[58], Fn((V _arrowThis703, int _argc696, V c_702, V _a699, V _a700, V _a701, V[] _rest697) => {
IC[] _ic704 = _ic;
return Call(actor_17, V.Undef, GetC(St_647, "act", ref _ic704[99]), GetC(c_702, "key", ref _ic704[100]), ((V)((W_36 + 2D))));
}, 1, "", true));
wa_655 = Call(wash_63, V.Undef, L_646, ((V)("#ffffff")));
pg_656 = Call(glow_24, V.Undef, L_646, ((V)("rgba(170,245,255,0.95)")), ((V)(26D)), ((V)("z-index:46;")));
gb_657 = Call(D_10, V.Undef, L_646, ((V)("left:0;top:14px;width:320px;text-align:center;font-weight:700;z-index:40;display:none;-webkit-text-stroke:3px #2a0f4f;paint-order:stroke fill;color:#fff;")), ((V)("<div style=\"font-size:22px;color:#ffd66b;text-shadow:0 0 10px #ff6fa8;\">GUEST STARS!</div><div style=\"font-size:12px;\"></div>")));
SetC(GetC(gb_657, "lastChild", ref _ic686[103]), "textContent", Call(andList_67, V.Undef, InvokeC(G_652, "map", ref _mc676[59], Fn((V _arrowThis712, int _argc705, V c_711, V _a708, V _a709, V _a710, V[] _rest706) => {
IC[] _ic713 = _ic;
return (GetC(c_711, "name", ref _ic713[101]) is var _t714 && Truthy(_t714) ? _t714 : GetC(c_711, "key", ref _ic713[102]));
}, 1, "", true))), ref _ic686[104]);
cf_658 = Call(parts_23, V.Undef, GetC(St_647, "act", ref _ic686[105]), ((V)(30D)), ((V)("width:5px;height:3px;border-radius:1px;")), V.Null, Fn((V _arrowThis723, int _argc715, V i_721, V t_722, V _a719, V _a720, V[] _rest716) => {
double a_724 = 0;
a_724 = (((ToNum(t_722) * 0.3) + (ToNum(i_721) / 30D)) % 1D);
return Lit(ref _sh[22], _ln[22], ((V)((((ToNum(i_721) * 53D) + (FdLibm.Sin(ToNum(Add(t_722, i_721))) * 20D)) % 320D))), ((V)(((a_724 * 190D) - 10D))), ((V)(((ToNum(t_722) * 300D) + (ToNum(i_721) * 30D)))), ((V)(0.95)));
return default;
}, 2, "", true));
InvokeC(InvokeC(GetC(St_647, "act", ref _ic686[112]), "querySelectorAll", ref _mc676[60], ((V)("div"))), "forEach", ref _mc676[61], Fn((V _arrowThis733, int _argc725, V n_731, V i_732, V _a729, V _a730, V[] _rest726) => {
IC[] _ic734 = _ic;
if ((SEqS(GetC(GetC(n_731, "style", ref _ic734[106]), "width", ref _ic734[107]), "5px") && SEqS(GetC(GetC(n_731, "style", ref _ic734[108]), "height", ref _ic734[109]), "3px"))) {
SetC(GetC(n_731, "style", ref _ic734[110]), "background", GetIdx(Arr(((V)("#ffd66b")), ((V)("#ff8fb8")), ((V)("#8fe8ff")), ((V)("#a6f06a")), ((V)("#c9a6ff"))), (ToNum(i_732) % 5D)), ref _ic734[111]);
}
return default;
}, 2, "", true));
return Fn((V _arrowThis742, int _argc735, V t_741, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc747 = _mc;
IC[] _ic748 = _ic;
double all_743 = 0;
double pu_744 = 0;
double sw_745 = 0;
V gs_746 = default;
SetC(GetC(bg_651, "style", ref _ic748[113]), "filter", ((V)(JsStrBuf.Begin().S("hue-rotate(").V(InvokeC(((V)(((ToNum(t_741) * 40D) % 360D))), "toFixed", ref _mc747[62], ((V)(0D)))).S("deg) brightness(0.8)").End())), ref _ic748[114]);
all_743 = (System.Math.Floor((ToNum(t_741) / 8D)) % 2D);
pu_744 = (ToNum(t_741) - 30D);
InvokeC(bn_648, "forEach", ref _mc747[63], Fn((V _arrowThis757, int _argc749, V n_755, V i_756, V _a753, V _a754, V[] _rest750) => {
return Call(pose_18, V.Undef, n_755, Call(dance_20, V.Undef, t_741, ((V)((40D + (ToNum(i_756) * 40D)))), ((V)(132D)), (NumTruthy(all_743) ? ((V)("jump")) : GetK(STY_650, i_756)), ((V)(B_34)), ((V)((ToNum(i_756) * 0.2)))));
}, 2, "", true));
InvokeC(fn_649, "forEach", ref _mc747[64], Fn((V _arrowThis766, int _argc758, V n_764, V i_765, V _a762, V _a763, V[] _rest759) => {
double x_767 = 0;
V st_768 = default;
x_767 = (28D + (ToNum(i_765) * 44D));
st_768 = (NumTruthy(all_743) ? GetIdx(STY_650, (ToNum(Add(i_765, ((V)(3D)))) % 7D)) : GetIdx(STY_650, (ToNum(Add(i_765, ((V)(2D)))) % 7D)));
if (((SEqN(i_765, 3D) && (pu_744 >= 0D)) && (pu_744 < 2.8))) {
Call(posA_53, V.Undef, n_764, Call(popPose_58, V.Undef, ((V)(pu_744)), ((V)(x_767))));
Call(popGlint_59, V.Undef, pg_656, ((V)(pu_744)), ((V)(x_767)));
return default;
}
Call(pose_18, V.Undef, n_764, (LtN(t_741, 2.4) ? Call(go_19, V.Undef, t_741, Arr(Arr(((V)(0D)), ((V)((LtN(i_765, 4D) ? (-40D) : 360D)))), Arr(((V)((1.5 + (System.Math.Abs((3D - ToNum(i_765))) * 0.2)))), ((V)(x_767)))), Lit(ref _sh[23], _ln[23], ((V)(FY_35)), ((V)("front")), ((V)("run")))) : Call(dance_20, V.Undef, t_741, ((V)(x_767)), ((V)(FY_35)), st_768, ((V)(B_34)), ((V)((ToNum(i_765) * 0.3))))));
return default;
}, 2, "", true));
if (!(((pu_744 >= 0D) && (pu_744 < 2.8)))) {
Call(show_16, V.Undef, pg_656, (false ? V.True : V.False));
}
InvokeC(gn_654, "forEach", ref _mc747[66], Fn((V _arrowThis777, int _argc769, V n_775, V j_776, V _a773, V _a774, V[] _rest770) => {
MC[] _mc781 = _mc;
double t0_778 = 0;
double y0_779 = 0;
V e_780 = default;
t0_778 = (20D + (ToNum(j_776) * 0.18));
y0_779 = (FY_35 + 12D);
if (LtN(t_741, t0_778)) {
Call(pose_18, V.Undef, n_775, V.Null);
return default;
}
e_780 = Call(seg_38, V.Undef, t_741, ((V)(t0_778)), ((V)((t0_778 + 1.1))));
Call(pose_18, V.Undef, n_775, (LtN(e_780, 1D) ? Lit(ref _sh[24], _ln[24], GetK(gx_653, j_776), ((V)((ToNum(Call(lerp_29, V.Undef, ((V)(232D)), ((V)(y0_779)), InvokeC(E_12, "out", ref _mc781[65], e_780))) - (FdLibm.Sin((System.Math.PI * ToNum(e_780))) * 34D)))), ((V)(y0_779)), ((V)("front")), ((V)(1.06)), ((V)((((NumTruthy((ToNum(j_776) % 2D)) ? 1D : (-1D)) * 10D) * FdLibm.Sin((System.Math.PI * ToNum(e_780))))))) : NewObj(2).Spread(Call(dance_20, V.Undef, t_741, GetK(gx_653, j_776), ((V)(y0_779)), (NumTruthy(all_743) ? ((V)("jump")) : GetIdx(STY_650, (ToNum(Add(j_776, ((V)(4D)))) % 7D))), ((V)(B_34)), ((V)((ToNum(j_776) * 0.4))))).Put("k", ((V)(1.06))).V));
return default;
}, 2, "", true));
if (Truthy(GetLen(G_652))) {
Call(put_15, V.Undef, gb_657, ((V)(160D)), ((V)(34D)), Call(P_11, V.Undef, t_741, ((V)(20.4)), ((V)(21D)), GetC(E_12, "back", ref _ic748[115])), ((V)(0D)), Call(win_14, V.Undef, t_741, ((V)(20.4)), ((V)(27.5)), ((V)(0.4))));
} else {
Call(show_16, V.Undef, gb_657, (false ? V.True : V.False));
}
Call(cf_658, V.Undef, t_741);
SetC(GetC(wa_655, "style", ref _ic748[116]), "opacity", InvokeC(((V)((0.22 * ToNum(Call(beatW_64, V.Undef, t_741))))), "toFixed", ref _mc747[67], ((V)(3D))), ref _ic748[117]);
sw_745 = (FdLibm.Sin((ToNum(t_741) * 2D)) * 26D);
gs_746 = ((GetLen(G_652) is var _t782 && !Truthy(_t782) ? _t782 : (GeN(t_741, 20D) ? V.True : V.False)) is var _t783 && !Truthy(_t783) ? _t783 : (LtN(t_741, 28D) ? V.True : V.False));
InvokeC(St_647, "upd", ref _mc747[70], t_741, Lit(ref _sh[25], _ln[25], (Truthy(gs_746) ? InvokeC(InvokeC(gx_653, "slice", ref _mc747[68], ((V)(0D)), ((V)(3D))), "map", ref _mc747[69], FnTup((V _arrowThis791, int _argc784, V x_790, V _a787, V _a788, V _a789, V[] _rest785) => {
return new Tup(x_790, ((V)(0D)), ((V)(1D)));
}, 1, "", true)) : Arr(Arr(((V)(70D)), ((V)(sw_745)), ((V)(0.9))), Arr(((V)(160D)), ((V)((-sw_745))), ((V)(0.9))), Arr(((V)(250D)), ((V)(sw_745)), ((V)(0.9))))), Call(lyr_61, V.Undef, t_741, Arr(Arr(((V)(4D)), ((V)(12D)), ((V)("Every friend has got a groove!"))), Arr(((V)(12D)), ((V)(20D)), ((V)("Every paw has got a move!"))), Arr(((V)(22D)), ((V)(30D)), ((V)("Squish, squish, SQUAD!")), ((V)("#ffd66b"))), Arr(((V)(30D)), ((V)(38D)), ((V)("Everybody MOVE!")), ((V)("#ff8fb8"))), Arr(((V)(38D)), ((V)(45D)), ((V)("Squish, squish, SQUAD!")), ((V)("#8fe8ff")))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_426, ref _mc469[78], NewObj(6).Put("a", ((V)(285D))).Put("b", ((V)(300D))).Put("rgb", ((V)("255,220,180"))).Put("inF", (false ? V.True : V.False)).Put("outF", (false ? V.True : V.False)).Put("mk", Fn((V _self792, int _argc793, V L_799, V _a796, V _a797, V _a798, V[] _rest794) => {
MC[] _mc817 = _mc;
IC[] _ic836 = _ic;
V St_800 = default;
V G_801 = default;
V ks_802 = default;
V nn_803 = default;
double gap_804 = 0;
double kk_805 = 0;
V ns_806 = default;
V sp_807 = default;
V fl_808 = default;
if (_self792.IsNullish) _self792 = GlobalV;
St_800 = Call(stage_60, V.Undef, L_799, Fn((V _arrowThis816, int _argc809, V bd_815, V _a812, V _a813, V _a814, V[] _rest810) => {
return Call(D_10, V.Undef, bd_815, ((V)("inset:0;background:radial-gradient(ellipse at 50% 40%,#6a2a9a,#1a0a3a 75%);")));
}, 1, "", true));
G_801 = Call(guests_66, V.Undef, InvokeC(BK_427, "concat", ref _mc817[72], FR_428));
ks_802 = InvokeC(FR_428, "concat", ref _mc817[74], InvokeC(G_801, "map", ref _mc817[73], Fn((V _arrowThis825, int _argc818, V c_824, V _a821, V _a822, V _a823, V[] _rest819) => {
IC[] _ic826 = _ic;
return GetC(c_824, "key", ref _ic826[118]);
}, 1, "", true)));
nn_803 = GetLen(ks_802);
gap_804 = Min(44D, (300D / ToNum(nn_803)));
kk_805 = Max(0.72, Min(1D, (gap_804 / 42D)));
ns_806 = InvokeC(ks_802, "map", ref _mc817[75], Fn((V _arrowThis834, int _argc827, V k_833, V _a830, V _a831, V _a832, V[] _rest828) => {
IC[] _ic835 = _ic;
return Call(actor_17, V.Undef, GetC(St_800, "act", ref _ic835[119]), k_833, ((V)((W_36 - 4D))));
}, 1, "", true));
sp_807 = Call(bub_21, V.Undef, L_799);
fl_808 = Call(parts_23, V.Undef, GetC(St_800, "act", ref _ic836[120]), ((V)(12D)), ((V)("width:9px;height:9px;color:#ff6f8a;")), ((V)("<svg viewBox=\"0 0 10 10\" width=\"9\" height=\"9\"><circle cx=\"5\" cy=\"5\" r=\"2\" fill=\"#ffd66b\"></circle><circle cx=\"5\" cy=\"1.8\" r=\"2\" fill=\"currentColor\"></circle><circle cx=\"8.2\" cy=\"5\" r=\"2\" fill=\"currentColor\"></circle><circle cx=\"5\" cy=\"8.2\" r=\"2\" fill=\"currentColor\"></circle><circle cx=\"1.8\" cy=\"5\" r=\"2\" fill=\"currentColor\"></circle></svg>")), Fn((V _arrowThis845, int _argc837, V i_843, V t_844, V _a841, V _a842, V[] _rest838) => {
double d_846 = 0;
d_846 = ((ToNum(t_844) - 2D) - ((ToNum(i_843) % 6D) * 0.4));
if (((d_846 < 0D) || (d_846 > 2D))) {
return V.Null;
}
return Lit(ref _sh[26], _ln[26], ((V)((20D + (ToNum(i_843) * 26D)))), ((V)(((10D + (d_846 * 70D)) + ((d_846 * d_846) * 20D)))), ((V)((d_846 * 300D))), ((V)(1D)));
return default;
}, 2, "", true));
return Fn((V _arrowThis854, int _argc847, V t_853, V _a850, V _a851, V _a852, V[] _rest848) => {
MC[] _mc865 = _mc;
IC[] _ic866 = _ic;
InvokeC(ns_806, "forEach", ref _mc865[76], Fn((V _arrowThis863, int _argc855, V n_861, V i_862, V _a859, V _a860, V[] _rest856) => {
double bw_864 = 0;
bw_864 = (FdLibm.Sin((System.Math.PI * ToNum(Call(cl_28, V.Undef, ((V)(((ToNum(t_853) % 4D) / 1.4))))))) * (LtN(t_853, 10D) ? 1D : 0D));
Call(pose_18, V.Undef, n_861, Lit(ref _sh[27], _ln[27], ((V)((160D + ((ToNum(i_862) - ((ToNum(nn_803) - 1D) / 2D)) * gap_804)))), ((V)(FY_35)), ((V)("front")), ((V)(0D)), ((V)(kk_805)), ((V)((1D - (0.14 * bw_864)))), ((V)((1D + (0.06 * bw_864))))));
return default;
}, 2, "", true));
Call(fl_808, V.Undef, t_853);
InvokeC(St_800, "upd", ref _mc865[77], t_853, Lit(ref _sh[28], _ln[28], ((V)((1D - ToNum(Call(P_11, V.Undef, t_853, ((V)(10.5)), ((V)(14D)), GetC(E_12, "io", ref _ic866[121])))))), Arr(Arr(((V)(160D)), ((V)(0D)), ((V)((1D - ToNum(Call(P_11, V.Undef, t_853, ((V)(12D)), ((V)(14D))))))))), Call(lyr_61, V.Undef, t_853, Arr(Arr(((V)(0.5)), ((V)(4D)), ((V)("Thank you!"))), Arr(((V)(4.4)), ((V)(9.6)), ((V)("Goodnight, Squish Squad!")), ((V)("#ffd66b")))))));
Call(sp_807, V.Undef, V.Null);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
return Call(film_25, V.Undef, S_426, Lit(ref _sh[29], _ln[29], ((V)("255,200,240"))));
return default;
}, 0, "mk", false);
score_70 = Fn((V _self867, int _argc868, V Q_874, V _a871, V _a872, V _a873, V[] _rest869) => {
MC[] _mc983 = _mc;
IC[] _ic1093 = _ic;
V I_875 = default;
V PR_876 = default;
V A_877 = default;
V A2_878 = default;
V C_879 = default;
V sing_880 = default;
V band_881 = default;
V V_882 = default;
V so_883 = default;
if (_self867.IsNullish) _self867 = GlobalV;
I_875 = Call(snd_26, V.Undef, Q_874);
PR_876 = Arr(Arr(((V)(48D)), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)))), Arr(((V)(45D)), Arr(((V)(60D)), ((V)(64D)), ((V)(69D)))), Arr(((V)(41D)), Arr(((V)(60D)), ((V)(65D)), ((V)(69D)))), Arr(((V)(43D)), Arr(((V)(59D)), ((V)(62D)), ((V)(67D)))));
A_877 = Arr(Arr(((V)(0D)), ((V)(67D)), ((V)(1D))), Arr(((V)(1D)), ((V)(67D)), ((V)(1D))), Arr(((V)(2D)), ((V)(69D)), ((V)(1D))), Arr(((V)(3D)), ((V)(67D)), ((V)(1D))), Arr(((V)(4D)), ((V)(72D)), ((V)(1.5))), Arr(((V)(5.5)), ((V)(71D)), ((V)(0.5))), Arr(((V)(6D)), ((V)(67D)), ((V)(2D))));
A2_878 = Arr(Arr(((V)(0D)), ((V)(69D)), ((V)(1D))), Arr(((V)(1D)), ((V)(69D)), ((V)(1D))), Arr(((V)(2D)), ((V)(71D)), ((V)(1D))), Arr(((V)(3D)), ((V)(69D)), ((V)(1D))), Arr(((V)(4D)), ((V)(74D)), ((V)(1.5))), Arr(((V)(5.5)), ((V)(72D)), ((V)(0.5))), Arr(((V)(6D)), ((V)(71D)), ((V)(2D))));
C_879 = Arr(Arr(((V)(0D)), ((V)(72D)), ((V)(1D))), Arr(((V)(1D)), ((V)(72D)), ((V)(1D))), Arr(((V)(2D)), ((V)(72D)), ((V)(2D))), Arr(((V)(4D)), ((V)(74D)), ((V)(1D))), Arr(((V)(5D)), ((V)(76D)), ((V)(1D))), Arr(((V)(6D)), ((V)(74D)), ((V)(1D))), Arr(((V)(7D)), ((V)(72D)), ((V)(1D))), Arr(((V)(8D)), ((V)(79D)), ((V)(2D))), Arr(((V)(10D)), ((V)(77D)), ((V)(1D))), Arr(((V)(11D)), ((V)(76D)), ((V)(1D))), Arr(((V)(12D)), ((V)(72D)), ((V)(4D))));
sing_880 = Fn((V _arrowThis899, int _argc884, V t0_890, V ph_891, V _a888, V _a889, V[] _rest885) => {
MC[] _mc914 = _mc;
IC[] _ic897 = _ic;
V tr_893 = default;
V v_895 = default;
V f_898 = default;
{ V _t892 = _a888; if (_t892.IsUndef) _t892 = ((V)(0D));
tr_893 = _t892; }
{ V _t894 = _a889; if (_t894.IsUndef) _t894 = ((V)(0.07));
v_895 = _t894; }
{ V _t896 = (_argc884 > 4 ? _rest885[0] : V.Undef); if (_t896.IsUndef) _t896 = GetC(I_875, "voice", ref _ic897[122]);
f_898 = _t896; }
return InvokeC(ph_891, "forEach", ref _mc914[79], Fn((V _arrowThis913, int _argc900, V _a902, V _a903, V _a904, V _a905, V[] _rest901) => {
V o_908 = default;
V m_910 = default;
V d_912 = default;
{ V _t906 = ListOf(_a902);
{ V _t907 = GetIdx(_t906, 0D);
o_908 = _t907; }
{ V _t909 = GetIdx(_t906, 1D);
m_910 = _t909; }
{ V _t911 = GetIdx(_t906, 2D);
d_912 = _t911; }
}
return Call(f_898, V.Undef, Add(t0_890, ((V)((ToNum(o_908) * B_34)))), Add(m_910, tr_893), ((V)(((ToNum(d_912) * B_34) * 0.95))), v_895);
}, 1, "", true));
}, 5, "", true);
band_881 = Fn((V _arrowThis926, int _argc915, V t0_921, V t1_922, V sty_923, V _a920, V[] _rest916) => {
MC[] _mc972 = _mc;
V tr_925 = default;
{ V _t924 = _a920; if (_t924.IsUndef) _t924 = ((V)(0D));
tr_925 = _t924; }
return InvokeC(I_875, "beat", ref _mc972[98], t0_921, t1_922, ((V)((B_34 / 2D))), Fn((V _arrowThis935, int _argc927, V t_933, V i_934, V _a931, V _a932, V[] _rest928) => {
MC[] _mc939 = _mc;
double bar_936 = 0;
V p_937 = default;
V r_938 = default;
bar_936 = (System.Math.Floor((ToNum(i_934) / 8D)) % 4D);
p_937 = GetIdx(PR_876, bar_936);
r_938 = Add(GetI(p_937, 0), tr_925);
if (((ToNum(i_934) % 4D) == 0D)) {
InvokeC(I_875, "kick", ref _mc939[80], t_933, ((V)(0.55)));
}
if (((ToNum(i_934) % 8D) == 4D)) {
InvokeC(I_875, "snare", ref _mc939[81], t_933, ((V)(0.18)));
if (SEqS(sty_923, "snack")) {
InvokeC(I_875, "clap", ref _mc939[82], t_933, ((V)(0.12)));
}
}
if (NumTruthy((ToNum(i_934) % 2D))) {
InvokeC(I_875, "hat", ref _mc939[83], t_933, ((V)(0.03)));
}
if (SEqS(sty_923, "snack")) {
if (((ToNum(i_934) % 2D) == 0D)) {
InvokeC(I_875, "bass", ref _mc939[84], t_933, ((V)(((ToNum(r_938) - 12D) + (((ToNum(i_934) % 4D) == 2D) ? 12D : 0D)))), ((V)(0.18)), ((V)(0.13)));
}
if ((((ToNum(i_934) % 8D) == 2D) || ((ToNum(i_934) % 8D) == 6D))) {
Invoke(I_875, "pad", t_933, InvokeC(GetI(p_937, 1), "map", ref _mc939[85], Fn((V _arrowThis947, int _argc940, V m_946, V _a943, V _a944, V _a945, V[] _rest941) => {
return Add(m_946, tr_925);
}, 1, "", true)), ((V)((B_34 * 0.4))), ((V)(0.03)), ((V)("square")), ((V)(2000D)));
}
} else {
if (SEqS(sty_923, "sea")) {
InvokeC(I_875, "pluck", ref _mc939[86], t_933, Add(Add(GetIdx(GetI(p_937, 1), (ToNum(i_934) % 3D)), ((V)(12D))), tr_925), ((V)(0.3)), ((V)(0.035)));
if (((ToNum(i_934) % 4D) == 0D)) {
InvokeC(I_875, "sub", ref _mc939[87], t_933, ((V)((ToNum(r_938) - 12D))), ((V)((B_34 * 2D))), ((V)(0.1)));
}
if (((ToNum(i_934) % 8D) == 0D)) {
Invoke(I_875, "pad", t_933, InvokeC(GetI(p_937, 1), "map", ref _mc939[88], Fn((V _arrowThis955, int _argc948, V m_954, V _a951, V _a952, V _a953, V[] _rest949) => {
return Add(m_954, tr_925);
}, 1, "", true)), ((V)((B_34 * 4D))), ((V)(0.015)), ((V)("triangle")), ((V)(1500D)));
}
} else {
if (SEqS(sty_923, "fruit")) {
InvokeC(I_875, "pluck", ref _mc939[89], t_933, Add(Add(GetIdx(GetI(p_937, 1), ((ToNum(i_934) * 2D) % 3D)), ((V)(12D))), tr_925), ((V)(0.18)), ((V)(0.05)));
if (((ToNum(i_934) % 2D) == 0D)) {
InvokeC(I_875, "bass", ref _mc939[90], t_933, ((V)((ToNum(r_938) - 12D))), ((V)(0.2)), ((V)(0.1)));
}
if (((ToNum(i_934) % 4D) == 3D)) {
InvokeC(I_875, "tone", ref _mc939[91], t_933, ((V)(900D)), ((V)(0.05)), Lit(ref _sh[30], _ln[30], ((V)("triangle")), ((V)(0.03))));
}
} else {
if (SEqS(sty_923, "dream")) {
if (((ToNum(i_934) % 2D) == 0D)) {
InvokeC(I_875, "bell", ref _mc939[92], t_933, Add(Add(GetIdx(GetI(p_937, 1), ((ToNum(i_934) / 2D) % 3D)), ((V)(24D))), tr_925), ((V)(0.6)), ((V)(0.025)));
}
if (((ToNum(i_934) % 2D) == 0D)) {
InvokeC(I_875, "bass", ref _mc939[93], t_933, ((V)((ToNum(r_938) - 12D))), ((V)(0.25)), ((V)(0.12)));
}
if (((ToNum(i_934) % 8D) == 0D)) {
Invoke(I_875, "pad", t_933, InvokeC(GetI(p_937, 1), "map", ref _mc939[94], Fn((V _arrowThis963, int _argc956, V m_962, V _a959, V _a960, V _a961, V[] _rest957) => {
return Add(m_962, tr_925);
}, 1, "", true)), ((V)((B_34 * 4D))), ((V)(0.02)), ((V)("sawtooth")), ((V)(1200D)));
}
} else {
if (((ToNum(i_934) % 2D) == 0D)) {
InvokeC(I_875, "bass", ref _mc939[95], t_933, ((V)(((ToNum(r_938) - 12D) + (((ToNum(i_934) % 4D) == 2D) ? 12D : 0D)))), ((V)(0.2)), ((V)(0.14)));
}
if (((ToNum(i_934) % 8D) == 0D)) {
Invoke(I_875, "pad", t_933, InvokeC(GetI(p_937, 1), "map", ref _mc939[96], Fn((V _arrowThis971, int _argc964, V m_970, V _a967, V _a968, V _a969, V[] _rest965) => {
return Add(m_970, tr_925);
}, 1, "", true)), ((V)((B_34 * 4D))), ((V)(0.022)), ((V)("sawtooth")), ((V)(1600D)));
}
InvokeC(I_875, "pluck", ref _mc939[97], t_933, Add(Add(GetIdx(GetI(p_937, 1), (ToNum(i_934) % 3D)), ((V)(12D))), tr_925), ((V)(0.12)), ((V)(0.025)));
}
}
}
}
return default;
}, 2, "", true));
}, 4, "", true);
Invoke(I_875, "pad", ((V)(0D)), Arr(((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D))), ((V)(6D)), ((V)(0.02)), ((V)("sawtooth")), ((V)(700D)));
InvokeC(I_875, "beat", ref _mc983[100], ((V)(1D)), ((V)(3.6)), ((V)(0.12)), Fn((V _arrowThis981, int _argc973, V t_979, V i_980, V _a977, V _a978, V[] _rest974) => {
MC[] _mc982 = _mc;
return InvokeC(I_875, "noise", ref _mc982[99], t_979, ((V)(0.08)), Lit(ref _sh[31], _ln[31], ((V)("bandpass")), ((V)((300D + (ToNum(i_980) * 30D)))), ((V)(0.02))));
}, 2, "", true));
InvokeC(I_875, "crash", ref _mc983[101], ((V)(3.6)), ((V)(0.08)));
InvokeC(Arr(((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D)), ((V)(76D)), ((V)(79D))), "forEach", ref _mc983[103], Fn((V _arrowThis992, int _argc984, V m_990, V k_991, V _a988, V _a989, V[] _rest985) => {
MC[] _mc993 = _mc;
return InvokeC(I_875, "bell", ref _mc993[102], ((V)((3.8 + (ToNum(k_991) * 0.12)))), Add(m_990, ((V)(12D))), ((V)(0.8)), ((V)(0.04)));
}, 2, "", true));
InvokeC(I_875, "beat", ref _mc983[105], ((V)(5D)), ((V)(7D)), ((V)(B_34)), Fn((V _arrowThis1002, int _argc994, V t_1000, V i_1001, V _a998, V _a999, V[] _rest995) => {
MC[] _mc1003 = _mc;
return InvokeC(I_875, "kick", ref _mc1003[104], t_1000, ((V)(0.3)));
}, 2, "", true));
Call(band_881, V.Undef, ((V)(7D)), ((V)(30D)), ((V)("pop")));
Call(sing_880, V.Undef, ((V)(7D)), A_877);
Call(sing_880, V.Undef, ((V)(11D)), A2_878);
Call(sing_880, V.Undef, ((V)(15D)), A_877);
Call(sing_880, V.Undef, ((V)(19D)), A2_878);
Call(sing_880, V.Undef, ((V)(23D)), C_879, ((V)(0D)), ((V)(0.08)));
InvokeC(I_875, "crash", ref _mc983[106], ((V)(23D)), ((V)(0.1)));
V_882 = Fn((V _arrowThis1013, int _argc1004, V a_1010, V sty_1011, V tr_1012, V _a1009, V[] _rest1005) => {
MC[] _mc1014 = _mc;
IC[] _ic1015 = _ic;
InvokeC(I_875, "crash", ref _mc1014[107], a_1010, ((V)(0.12)));
InvokeC(I_875, "brass", ref _mc1014[108], a_1010, Add(((V)(60D)), tr_1012), ((V)(1D)), ((V)(0.04)));
InvokeC(I_875, "brass", ref _mc1014[109], a_1010, Add(((V)(64D)), tr_1012), ((V)(1D)), ((V)(0.04)));
Call(band_881, V.Undef, Add(a_1010, ((V)(1D))), Add(a_1010, ((V)(50D))), sty_1011, tr_1012);
Call(sing_880, V.Undef, Add(a_1010, ((V)(4D))), A_877, tr_1012);
Call(sing_880, V.Undef, Add(a_1010, ((V)(8D))), A2_878, tr_1012, ((V)(0.05)), GetC(I_875, "lead", ref _ic1015[123]));
Call(sing_880, V.Undef, Add(a_1010, ((V)(12D))), A_877, tr_1012);
Call(sing_880, V.Undef, Add(a_1010, ((V)(16D))), A2_878, tr_1012, ((V)(0.05)), GetC(I_875, "lead", ref _ic1015[124]));
Call(sing_880, V.Undef, Add(a_1010, ((V)(20D))), A_877, tr_1012);
Call(sing_880, V.Undef, Add(a_1010, ((V)(24D))), A2_878, tr_1012, ((V)(0.05)), GetC(I_875, "lead", ref _ic1015[125]));
InvokeC(I_875, "crash", ref _mc1014[110], Add(a_1010, ((V)(30D))), ((V)(0.1)));
Call(sing_880, V.Undef, Add(a_1010, ((V)(30D))), C_879, tr_1012, ((V)(0.08)));
Call(sing_880, V.Undef, Add(a_1010, ((V)(38D))), C_879, tr_1012, ((V)(0.08)));
Call(sing_880, V.Undef, Add(a_1010, ((V)(38D))), C_879, Add(tr_1012, ((V)(12D))), ((V)(0.03)), GetC(I_875, "lead", ref _ic1015[126]));
return default;
}, 3, "", true);
Call(V_882, V.Undef, ((V)(30D)), ((V)("snack")), ((V)(0D)));
Call(V_882, V.Undef, ((V)(80D)), ((V)("sea")), ((V)(2D)));
Call(V_882, V.Undef, ((V)(130D)), ((V)("fruit")), ((V)((-3D))));
InvokeC(I_875, "crash", ref _mc983[111], ((V)(178D)), ((V)(0.2)));
InvokeC(I_875, "boom", ref _mc983[112], ((V)(178D)), ((V)(0.25)));
Call(V_882, V.Undef, ((V)(180D)), ((V)("dream")), ((V)(3D)));
so_883 = Fn((V _arrowThis1025, int _argc1016, V a_1022, V n_1023, V u_1024, V _a1021, V[] _rest1017) => {
return Add(Add(Add(a_1022, ((V)(4D))), ((V)((ToNum(n_1023) * 8D)))), u_1024);
}, 3, "", true);
InvokeC(I_875, "poof", ref _mc983[113], ((V)(H1026(30D, 0D, 3.15))), ((V)(0.12)));
InvokeC(I_875, "poof", ref _mc983[114], ((V)(H1026(30D, 0D, 7.05))), ((V)(0.1)));
InvokeC(I_875, "beat", ref _mc983[116], ((V)(H1026(30D, 1D, 4D))), ((V)(H1026(30D, 1D, 6D))), ((V)(0.065)), Fn((V _arrowThis1034, int _argc1027, V t_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
MC[] _mc1035 = _mc;
return InvokeC(I_875, "hat", ref _mc1035[115], t_1033, ((V)(0.035)));
}, 1, "", true));
InvokeC(I_875, "whoosh", ref _mc983[117], ((V)(H1026(30D, 1D, 7D))), ((V)(0.6)), ((V)(0.06)));
InvokeC(Arr(((V)(2D)), ((V)(3D)), ((V)(6D))), "forEach", ref _mc983[119], Fn((V _arrowThis1043, int _argc1036, V u_1042, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
MC[] _mc1044 = _mc;
return InvokeC(I_875, "boing", ref _mc1044[118], Call(so_883, V.Undef, ((V)(30D)), ((V)(2D)), u_1042), ((V)(0.05)));
}, 1, "", true));
InvokeC(I_875, "timp", ref _mc983[120], ((V)(H1026(30D, 2D, 7.2))), ((V)(0.35)));
InvokeC(I_875, "splash", ref _mc983[121], ((V)(H1026(80D, 0D, 3D))), ((V)(0.12)));
InvokeC(I_875, "splash", ref _mc983[122], ((V)(H1026(80D, 0D, 5D))), ((V)(0.14)));
InvokeC(I_875, "whoosh", ref _mc983[123], ((V)(H1026(80D, 1D, 3.5))), ((V)(0.4)), ((V)(0.07)));
InvokeC(I_875, "poof", ref _mc983[124], ((V)(H1026(80D, 1D, 3.55))), ((V)(0.08)));
InvokeC(I_875, "beat", ref _mc983[126], ((V)(H1026(80D, 2D, 3D))), ((V)(H1026(80D, 2D, 5.5))), ((V)(0.3)), Fn((V _arrowThis1052, int _argc1045, V t_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
MC[] _mc1053 = _mc;
return InvokeC(I_875, "pop", ref _mc1053[125], t_1051, ((V)(0.04)));
}, 1, "", true));
InvokeC(I_875, "beat", ref _mc983[128], ((V)(H1026(80D, 2D, 7D))), ((V)(H1026(80D, 2D, 8D))), ((V)(0.2)), Fn((V _arrowThis1061, int _argc1054, V t_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
MC[] _mc1062 = _mc;
return InvokeC(I_875, "pop", ref _mc1062[127], t_1060, ((V)(0.05)));
}, 1, "", true));
InvokeC(I_875, "beat", ref _mc983[130], ((V)(H1026(130D, 0D, 4D))), ((V)(H1026(130D, 0D, 5D))), ((V)(0.07)), Fn((V _arrowThis1070, int _argc1063, V t_1069, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
MC[] _mc1071 = _mc;
return InvokeC(I_875, "noise", ref _mc1071[129], t_1069, ((V)(0.05)), Lit(ref _sh[32], _ln[32], ((V)("bandpass")), ((V)(2600D)), ((V)(0.03))));
}, 1, "", true));
InvokeC(I_875, "pop", ref _mc983[131], ((V)(H1026(130D, 1D, 6.4))), ((V)(0.08)));
InvokeC(I_875, "boing", ref _mc983[132], ((V)(H1026(130D, 1D, 5.6))), ((V)(0.06)));
InvokeC(I_875, "whoosh", ref _mc983[133], ((V)(H1026(130D, 2D, 3D))), ((V)(0.45)), ((V)(0.05)));
InvokeC(I_875, "pop", ref _mc983[134], ((V)(H1026(130D, 2D, 3.45))), ((V)(0.1)));
InvokeC(I_875, "pop", ref _mc983[135], ((V)(H1026(130D, 2D, 3.95))), ((V)(0.06)));
InvokeC(I_875, "sparkle", ref _mc983[136], ((V)(H1026(180D, 0D, 0.2))), ((V)(88D)), ((V)(0.03)));
InvokeC(I_875, "sparkle", ref _mc983[137], ((V)(H1026(180D, 0D, 2D))), ((V)(91D)), ((V)(0.03)));
InvokeC(I_875, "whoosh", ref _mc983[138], ((V)(H1026(180D, 0D, 2D))), ((V)(2D)), ((V)(0.04)));
InvokeC(I_875, "rumble", ref _mc983[139], ((V)(H1026(180D, 1D, 4.5))), ((V)(1.5)), ((V)(0.12)));
InvokeC(I_875, "tone", ref _mc983[140], ((V)(H1026(180D, 1D, 4.5))), ((V)(220D)), ((V)(1.2)), Lit(ref _sh[33], _ln[33], ((V)(140D)), ((V)(1.2)), ((V)("sawtooth")), ((V)(1200D)), ((V)(0.06)), Arr(((V)(18D)), ((V)(20D)))));
InvokeC(I_875, "noise", ref _mc983[141], ((V)(H1026(180D, 1D, 4.6))), ((V)(1.3)), Lit(ref _sh[34], _ln[34], ((V)("bandpass")), ((V)(900D)), ((V)(0.6)), ((V)(0.06)), ((V)(0.1))));
InvokeC(I_875, "whoosh", ref _mc983[142], ((V)(H1026(180D, 2D, 3D))), ((V)(2D)), ((V)(0.05)));
InvokeC(I_875, "boom", ref _mc983[143], ((V)(H1026(180D, 2D, 6D))), ((V)(0.22)));
InvokeC(I_875, "sparkle", ref _mc983[144], ((V)(H1026(180D, 2D, 6.05))), ((V)(84D)), ((V)(0.035)));
InvokeC(POPS_69, "forEach", ref _mc983[149], Fn((V _arrowThis1081, int _argc1072, V _a1074, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
MC[] _mc1082 = _mc;
V t_1080 = default;
{ V _t1078 = ListOf(_a1074);
{ V _t1079 = GetIdx(_t1078, 0D);
t_1080 = _t1079; }
}
InvokeC(I_875, "whoosh", ref _mc1082[145], Add(t_1080, ((V)(0.15))), ((V)(0.4)), ((V)(0.07)));
InvokeC(I_875, "sparkle", ref _mc1082[146], Add(t_1080, ((V)(0.45))), ((V)(88D)), ((V)(0.03)));
InvokeC(I_875, "whoosh", ref _mc1082[147], Add(t_1080, ((V)(1.9))), ((V)(0.4)), ((V)(0.05)));
InvokeC(I_875, "pop", ref _mc1082[148], Add(t_1080, ((V)(2.4))), ((V)(0.1)));
return default;
}, 1, "", true));
InvokeC(I_875, "tone", ref _mc983[150], ((V)(230D)), ((V)(400D)), ((V)(1.2)), Lit(ref _sh[35], _ln[35], ((V)(80D)), ((V)(1.1)), ((V)("sawtooth")), ((V)(900D)), ((V)(0.06))));
Invoke(I_875, "pad", ((V)(231D)), Arr(((V)(48D)), ((V)(51D)), ((V)(55D))), ((V)(8D)), ((V)(0.02)), ((V)("triangle")), ((V)(800D)));
InvokeC(I_875, "voice", ref _mc983[151], ((V)(234D)), ((V)(72D)), ((V)(0.6)), ((V)(0.05)));
InvokeC(I_875, "voice", ref _mc983[152], ((V)(234.6)), ((V)(71D)), ((V)(0.6)), ((V)(0.05)));
InvokeC(I_875, "voice", ref _mc983[153], ((V)(235.4)), ((V)(67D)), ((V)(1.4)), ((V)(0.05)));
InvokeC(I_875, "beat", ref _mc983[155], ((V)(236D)), ((V)(240D)), ((V)(0.25)), Fn((V _arrowThis1091, int _argc1083, V t_1089, V i_1090, V _a1087, V _a1088, V[] _rest1084) => {
MC[] _mc1092 = _mc;
return InvokeC(I_875, "snare", ref _mc1092[154], t_1089, ((V)((0.04 + (ToNum(i_1090) * 0.012)))));
}, 2, "", true));
InvokeC(I_875, "crash", ref _mc983[156], ((V)(240D)), ((V)(0.2)));
InvokeC(I_875, "boom", ref _mc983[157], ((V)(240D)), ((V)(0.3)));
Call(band_881, V.Undef, ((V)(240D)), ((V)(285D)), ((V)("pop")), ((V)(2D)));
Call(sing_880, V.Undef, ((V)(244D)), A_877, ((V)(2D)));
Call(sing_880, V.Undef, ((V)(248D)), A2_878, ((V)(2D)));
Call(sing_880, V.Undef, ((V)(252D)), A_877, ((V)(2D)), ((V)(0.05)), GetC(I_875, "lead", ref _ic1093[127]));
Call(sing_880, V.Undef, ((V)(256D)), A2_878, ((V)(2D)), ((V)(0.05)), GetC(I_875, "lead", ref _ic1093[128]));
InvokeC(I_875, "crash", ref _mc983[158], ((V)(260D)), ((V)(0.1)));
InvokeC(Arr(((V)(62D)), ((V)(66D)), ((V)(69D)), ((V)(74D))), "forEach", ref _mc983[160], Fn((V _arrowThis1102, int _argc1094, V m_1100, V k_1101, V _a1098, V _a1099, V[] _rest1095) => {
MC[] _mc1103 = _mc;
return InvokeC(I_875, "brass", ref _mc1103[159], ((V)((260D + (ToNum(k_1101) * 0.12)))), m_1100, ((V)(0.6)), ((V)(0.035)));
}, 2, "", true));
Call(sing_880, V.Undef, ((V)(262D)), C_879, ((V)(2D)), ((V)(0.09)));
Call(sing_880, V.Undef, ((V)(262D)), C_879, ((V)(14D)), ((V)(0.03)), GetC(I_875, "lead", ref _ic1093[129]));
InvokeC(I_875, "crash", ref _mc983[161], ((V)(262D)), ((V)(0.14)));
Call(sing_880, V.Undef, ((V)(270D)), C_879, ((V)(2D)), ((V)(0.09)));
Call(sing_880, V.Undef, ((V)(278D)), C_879, ((V)(2D)), ((V)(0.09)));
Call(sing_880, V.Undef, ((V)(278D)), C_879, ((V)(14D)), ((V)(0.04)), GetC(I_875, "lead", ref _ic1093[130]));
InvokeC(I_875, "crash", ref _mc983[162], ((V)(278D)), ((V)(0.14)));
InvokeC(I_875, "crash", ref _mc983[163], ((V)(285D)), ((V)(0.2)));
InvokeC(Arr(((V)(50D)), ((V)(54D)), ((V)(57D)), ((V)(62D)), ((V)(66D)), ((V)(69D))), "forEach", ref _mc983[165], Fn((V _arrowThis1111, int _argc1104, V m_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
MC[] _mc1112 = _mc;
return InvokeC(I_875, "brass", ref _mc1112[164], ((V)(285D)), m_1110, ((V)(3D)), ((V)(0.03)));
}, 1, "", true));
InvokeC(I_875, "timp", ref _mc983[166], ((V)(285D)), ((V)(0.4)));
InvokeC(I_875, "beat", ref _mc983[169], ((V)(286D)), ((V)(292D)), ((V)(0.1)), Fn((V _arrowThis1121, int _argc1113, V t_1119, V i_1120, V _a1117, V _a1118, V[] _rest1114) => {
MC[] _mc1123 = _mc;
IC[] _ic1122 = _ic;
return InvokeC(I_875, "clap", ref _mc1123[168], Add(t_1119, ((V)((ToNum(InvokeC(GV("Math", ref _ic1122[131]), "random", ref _mc1123[167])) * 0.05)))), ((V)((0.03 + (0.02 * FdLibm.Sin(ToNum(i_1120)))))));
}, 2, "", true));
InvokeC(Arr(((V)(86D)), ((V)(81D)), ((V)(78D)), ((V)(74D))), "forEach", ref _mc983[171], Fn((V _arrowThis1132, int _argc1124, V m_1130, V k_1131, V _a1128, V _a1129, V[] _rest1125) => {
MC[] _mc1133 = _mc;
return InvokeC(I_875, "bell", ref _mc1133[170], ((V)((292D + (ToNum(k_1131) * 0.6)))), m_1130, ((V)(1.4)), ((V)(0.04)));
}, 2, "", true));
Invoke(I_875, "pad", ((V)(294D)), Arr(((V)(50D)), ((V)(57D)), ((V)(62D)), ((V)(66D))), ((V)(6D)), ((V)(0.02)), ((V)("triangle")), ((V)(1200D)));
return default;
}, 1, "score", false);
SM_8 = GetC(GV("window", ref _ic1134[132]), "SquadMovies", ref _ic1134[133]);
K_9 = GetC(GV("window", ref _ic1134[134]), "MK", ref _ic1134[135]);
if (((!(Truthy(SM_8)) || !(Truthy(K_9))) || !(Truthy(GetC(SM_8, "def", ref _ic1134[136]))))) {
return default;
}
{ V _t1135 = K_9;
if (_t1135.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1135));
{ V _t1136 = Get(_t1135, "D");
D_10 = _t1136; }
{ V _t1137 = Get(_t1135, "P");
P_11 = _t1137; }
{ V _t1138 = Get(_t1135, "E");
E_12 = _t1138; }
{ V _t1139 = Get(_t1135, "kf");
kf_13 = _t1139; }
{ V _t1140 = Get(_t1135, "win");
win_14 = _t1140; }
{ V _t1141 = Get(_t1135, "put");
put_15 = _t1141; }
{ V _t1142 = Get(_t1135, "show");
show_16 = _t1142; }
{ V _t1143 = Get(_t1135, "actor");
actor_17 = _t1143; }
{ V _t1144 = Get(_t1135, "pose");
pose_18 = _t1144; }
{ V _t1145 = Get(_t1135, "go");
go_19 = _t1145; }
{ V _t1146 = Get(_t1135, "dance");
dance_20 = _t1146; }
{ V _t1147 = Get(_t1135, "bub");
bub_21 = _t1147; }
{ V _t1148 = Get(_t1135, "lines");
lines_22 = _t1148; }
{ V _t1149 = Get(_t1135, "parts");
parts_23 = _t1149; }
{ V _t1150 = Get(_t1135, "glow");
glow_24 = _t1150; }
{ V _t1151 = Get(_t1135, "film");
film_25 = _t1151; }
{ V _t1152 = Get(_t1135, "snd");
snd_26 = _t1152; }
{ V _t1153 = Get(_t1135, "rnd");
rnd_27 = _t1153; }
{ V _t1154 = Get(_t1135, "cl");
cl_28 = _t1154; }
{ V _t1155 = Get(_t1135, "lerp");
lerp_29 = _t1155; }
{ V _t1156 = Get(_t1135, "stars");
stars_30 = _t1156; }
{ V _t1157 = Get(_t1135, "el");
el_31 = _t1157; }
{ V _t1158 = Get(_t1135, "art");
art_32 = _t1158; }
{ V _t1159 = Get(_t1135, "SPIN");
SPIN_33 = _t1159; } }
B_34 = 0.5;
FY_35 = 158D;
W_36 = 56D;
CH_37 = ((V)("<svg viewBox=\"0 0 10 10\" width=\"8\" height=\"8\"><path d=\"M5 0 L6 4 L10 5 L6 6 L5 10 L4 6 L0 5 L4 4Z\" fill=\"currentColor\"></path></svg>"));
seg_38 = Fn((V _arrowThis1169, int _argc1160, V u_1166, V a_1167, V b_1168, V _a1165, V[] _rest1161) => {
return Call(cl_28, V.Undef, ((V)(((ToNum(u_1166) - ToNum(a_1167)) / (ToNum(b_1168) - ToNum(a_1167))))));
}, 3, "", true);
arc_39 = Fn((V _arrowThis1180, int _argc1170, V u_1176, V a_1177, V b_1178, V h_1179, V[] _rest1171) => {
return ((V)(((Gt(u_1176, a_1177) && Lt(u_1176, b_1178)) ? (FdLibm.Sin(((System.Math.PI * (ToNum(u_1176) - ToNum(a_1177))) / (ToNum(b_1178) - ToNum(a_1177)))) * ToNum(h_1179)) : 0D)));
}, 4, "", true);
land_40 = Fn((V _arrowThis1191, int _argc1181, V u_1187, V a_1188, V _a1185, V _a1186, V[] _rest1182) => {
V d_1190 = default;
{ V _t1189 = _a1185; if (_t1189.IsUndef) _t1189 = ((V)(8D));
d_1190 = _t1189; }
return ((V)((Ge(u_1187, a_1188) ? FdLibm.Exp(((-(ToNum(u_1187) - ToNum(a_1188))) * ToNum(d_1190))) : 0D)));
}, 3, "", true);
wrapR_41 = Fn((V _arrowThis1199, int _argc1192, V a_1198, V _a1195, V _a1196, V _a1197, V[] _rest1193) => {
return ((V)(((((ToNum(a_1198) % 360D) + 540D) % 360D) - 180D)));
}, 1, "", true);
tw_42 = Fn((V _arrowThis1208, int _argc1200, V u_1206, V r_1207, V _a1204, V _a1205, V[] _rest1201) => {
return GetIdx(SPIN_33, (System.Math.Floor((Max(0D, ToNum(u_1206)) * ToNum(r_1207))) % 4D));
}, 2, "", true);
bp_43 = Fn((V _arrowThis1216, int _argc1209, V u_1215, V _a1212, V _a1213, V _a1214, V[] _rest1210) => {
double bt_1217 = 0;
double n_1218 = 0;
double f_1219 = 0;
bt_1217 = (ToNum(u_1215) / B_34);
n_1218 = System.Math.Floor(bt_1217);
f_1219 = (bt_1217 - n_1218);
return Lit(ref _sh[36], _ln[36], ((V)(bt_1217)), ((V)(n_1218)), ((V)(f_1219)), ((V)(FdLibm.Sin((System.Math.PI * f_1219)))), ((V)(FdLibm.Exp(((-f_1219) * 8D)))), ((V)((NumTruthy((n_1218 % 2D)) ? 1D : (-1D)))));
return default;
}, 1, "", true);
FLAME_44 = ((V)("width:9px;height:13px;border-radius:50% 50% 50% 50%/60% 60% 40% 40%;background:radial-gradient(circle at 50% 70%,#fff6c8 0 25%,#ffb84a 55%,#ff5a2a);"));
PUFF_45 = ((V)("width:10px;height:10px;border-radius:50%;background:radial-gradient(circle at 35% 35%,#fff 0 40%,#f1e2ec);"));
SMOKE_46 = ((V)("width:10px;height:10px;border-radius:50%;background:radial-gradient(circle,#d8d0e0 0 40%,rgba(216,208,224,0) 72%);"));
DROP_47 = Fn((V _arrowThis1227, int _argc1220, V c_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
return ((V)(JsStrBuf.Begin().S("width:4px;height:5px;border-radius:50% 50% 50% 50%/60% 60% 40% 40%;background:").V(c_1226).S(";").End()));
}, 1, "", true);
BUB_48 = ((V)("width:7px;height:7px;border-radius:50%;border:1.5px solid rgba(255,255,255,0.85);box-sizing:border-box;background:rgba(200,240,255,0.15);"));
RING_49 = Fn((V _arrowThis1235, int _argc1228, V c_1234, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
return ((V)(JsStrBuf.Begin().S("width:40px;height:10px;border-radius:50%;border:2px solid ").V(c_1234).S(";box-sizing:border-box;").End()));
}, 1, "", true);
spray_51 = Fn((V _arrowThis1253, int _argc1236, V i_1242, V n_1243, V d_1244, V x_1245, V[] _rest1237) => {
double a_1254 = 0;
V y_1246 = default;
V dur_1248 = default;
V v_1250 = default;
V wd_1252 = default;
y_1246 = (_argc1236 > 4 ? _rest1237[0] : V.Undef);
{ V _t1247 = (_argc1236 > 5 ? _rest1237[1] : V.Undef); if (_t1247.IsUndef) _t1247 = ((V)(0.6));
dur_1248 = _t1247; }
{ V _t1249 = (_argc1236 > 6 ? _rest1237[2] : V.Undef); if (_t1249.IsUndef) _t1249 = ((V)(60D));
v_1250 = _t1249; }
{ V _t1251 = (_argc1236 > 7 ? _rest1237[3] : V.Undef); if (_t1251.IsUndef) _t1251 = ((V)(2.4));
wd_1252 = _t1251; }
if ((LtN(d_1244, 0D) || Gt(d_1244, dur_1248))) {
return V.Null;
}
a_1254 = (((-System.Math.PI) / 2D) + (((ToNum(i_1242) / Max(1D, (ToNum(n_1243) - 1D))) - 0.5) * ToNum(wd_1252)));
return Lit(ref _sh[37], _ln[37], Add(x_1245, ((V)(((FdLibm.Cos(a_1254) * ToNum(v_1250)) * ToNum(d_1244))))), Add(Add(y_1246, ((V)((((FdLibm.Sin(a_1254) * ToNum(v_1250)) * 1.1) * ToNum(d_1244))))), ((V)(((150D * ToNum(d_1244)) * ToNum(d_1244))))), ((V)((1D - (ToNum(d_1244) / ToNum(dur_1248))))));
return default;
}, 8, "", true);
toastOf_54 = Fn((V _arrowThis1262, int _argc1255, V u_1261, V _a1258, V _a1259, V _a1260, V[] _rest1256) => {
return ((V)((LtN(u_1261, 3D) ? (ToNum(u_1261) / 3D) : (LtN(u_1261, 4D) ? (1D - ToNum(Call(seg_38, V.Undef, u_1261, ((V)(3.15)), ((V)(3.5))))) : (LtN(u_1261, 7D) ? ((ToNum(u_1261) - 4D) / 3D) : (1D - ToNum(Call(seg_38, V.Undef, u_1261, ((V)(7D)), ((V)(7.35))))))))));
}, 1, "", true);
tf_55 = Fn((V _arrowThis1270, int _argc1263, V a_1269, V _a1266, V _a1267, V _a1268, V[] _rest1264) => {
MC[] _mc1271 = _mc;
return ((V)((GtN(a_1269, 0.01) ? JsStrBuf.Begin().S("sepia(").V(InvokeC(((V)((0.6 * ToNum(a_1269)))), "toFixed", ref _mc1271[172], ((V)(2D)))).S(") saturate(").V(InvokeC(((V)((1D + (0.9 * ToNum(a_1269))))), "toFixed", ref _mc1271[173], ((V)(2D)))).S(") brightness(").V(InvokeC(((V)((1D - (0.14 * ToNum(a_1269))))), "toFixed", ref _mc1271[174], ((V)(2D)))).S(")").End() : "")));
}, 1, "", true);
PL_56 = 48D;
SIG_57 = Lit(ref _sh[119], _ln[119], NewObj(2).Put("m", Fn((V _self1272, int _argc1273, V u_1279, V x_1280, V y_1281, V _a1278, V[] _rest1274) => {
V bt_1282 = default;
V hp_1283 = default;
V f_1284 = default;
V j_1285 = default;
V q_1286 = default;
if (_self1272.IsNullish) _self1272 = GlobalV;
{ V _t1287 = Call(bp_43, V.Undef, u_1279);
if (_t1287.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1287));
{ V _t1288 = Get(_t1287, "bt");
bt_1282 = _t1288; }
{ V _t1289 = Get(_t1287, "hp");
hp_1283 = _t1289; } }
f_1284 = Call(tf_55, V.Undef, Call(toastOf_54, V.Undef, u_1279));
if (LtN(u_1279, 3D)) {
return Lit(ref _sh[38], _ln[38], Add(x_1280, ((V)((FdLibm.Sin(((ToNum(u_1279) * System.Math.PI) / 1.5)) * 6D)))), ((V)((ToNum(y_1281) - (ToNum(hp_1283) * 4D)))), Call(tw_42, V.Undef, u_1279, ((V)(4D))), ((V)((FdLibm.Sin((ToNum(bt_1282) * System.Math.PI)) * 5D))), f_1284);
}
if (LtN(u_1279, 4D)) {
V j_1290 = default;
V q_1291 = default;
double a_1292 = 0;
j_1290 = Call(arc_39, V.Undef, u_1279, ((V)(3D)), ((V)(3.9)), ((V)(30D)));
q_1291 = Add(Call(land_40, V.Undef, u_1279, ((V)(3.9))), (LtN(u_1279, 3.08) ? Call(seg_38, V.Undef, u_1279, ((V)(3D)), ((V)(3.04))) : ((V)(0D))));
a_1292 = (GtN(j_1290, 2D) ? 1D : 0D);
return Lit(ref _sh[39], _ln[39], x_1280, ((V)((ToNum(y_1281) - ToNum(j_1290)))), y_1281, ((V)("front")), ((V)(((1D + (0.12 * ToNum(q_1291))) - (0.05 * a_1292)))), ((V)(((1D - (0.14 * ToNum(q_1291))) + (0.07 * a_1292)))), f_1284);
}
if (LtN(u_1279, 7D)) {
return Lit(ref _sh[40], _ln[40], Add(x_1280, ((V)((FdLibm.Sin((((ToNum(u_1279) - 4D) * System.Math.PI) / 1.5)) * 10D)))), ((V)((ToNum(y_1281) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1282) * System.Math.PI))) * 5D)))), Call(tw_42, V.Undef, u_1279, ((V)(8D))), f_1284);
}
j_1285 = Call(arc_39, V.Undef, u_1279, ((V)(7D)), ((V)(7.5)), ((V)(18D)));
q_1286 = Call(land_40, V.Undef, u_1279, ((V)(7.5)));
return Lit(ref _sh[41], _ln[41], x_1280, ((V)((ToNum(y_1281) - ToNum(j_1285)))), y_1281, ((V)("front")), ((V)((1D + (0.12 * ToNum(q_1286))))), ((V)((1D - (0.14 * ToNum(q_1286))))), f_1284);
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1300, int _argc1293, V p_1299, V _a1296, V _a1297, V _a1298, V[] _rest1294) => {
return Call(FX_50, V.Undef, p_1299, Arr(Arr(((V)(3D)), FLAME_44, V.Null, Fn((V _arrowThis1310, int _argc1301, V i_1307, V u_1308, V s_1309, V _a1306, V[] _rest1302) => {
IC[] _ic1312 = _ic;
V a_1311 = default;
a_1311 = Call(toastOf_54, V.Undef, u_1308);
if (((LtN(a_1311, 0.05) || (GeN(u_1308, 3.1) && LtN(u_1308, 4D))) || GeN(u_1308, 7D))) {
return V.Null;
}
return Lit(ref _sh[42], _ln[42], Add(GetC(s_1309, "x", ref _ic1312[137]), ((V)(((ToNum(i_1307) - 1D) * 11D)))), ((V)(((ToNum(GetC(s_1309, "y", ref _ic1312[138])) - 2D) - (System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(u_1308) * 13D))), i_1307)))) * 2D)))), ((V)(((0.6 + (0.5 * ToNum(a_1311))) * (0.85 + (0.15 * FdLibm.Sin(((ToNum(u_1308) * 20D) + (ToNum(i_1307) * 2D)))))))), ((V)((0.9 * ToNum(a_1311)))));
return default;
}, 3, "", true)), Arr(((V)(8D)), PUFF_45, V.Null, Fn((V _arrowThis1322, int _argc1313, V i_1319, V u_1320, V s_1321, V _a1318, V[] _rest1314) => {
IC[] _ic1325 = _ic;
double d_1323 = 0;
double a_1324 = 0;
d_1323 = (ToNum(u_1320) - (LtN(u_1320, 5D) ? 3.15 : 7.05));
if (((d_1323 < 0D) || (d_1323 > 0.8))) {
return V.Null;
}
a_1324 = (((ToNum(i_1319) / 8D) * System.Math.PI) * 2D);
return Lit(ref _sh[43], _ln[43], Add(GetC(s_1321, "x", ref _ic1325[139]), ((V)((FdLibm.Cos(a_1324) * (10D + (d_1323 * 40D)))))), ((V)((((ToNum(GetC(s_1321, "y", ref _ic1325[140])) - 28D) + (FdLibm.Sin(a_1324) * (8D + (d_1323 * 24D)))) - (d_1323 * 10D)))), ((V)((0.6 + (d_1323 * 1.2)))), ((V)((1D - (d_1323 / 0.8)))));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1326, int _argc1327, V u_1333, V x_1334, V y_1335, V _a1332, V[] _rest1328) => {
MC[] _mc1345 = _mc;
V hp_1336 = default;
V sq_1337 = default;
V j_1338 = default;
V q_1339 = default;
if (_self1326.IsNullish) _self1326 = GlobalV;
{ V _t1340 = Call(bp_43, V.Undef, u_1333);
if (_t1340.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1340));
{ V _t1341 = Get(_t1340, "hp");
hp_1336 = _t1341; }
{ V _t1342 = Get(_t1340, "sq");
sq_1337 = _t1342; } }
if (LtN(u_1333, 4D)) {
double d_1343 = 0;
d_1343 = ((FdLibm.Cos(((ToNum(u_1333) * System.Math.PI) / 2D)) >= 0D) ? 1D : (-1D));
return Lit(ref _sh[44], _ln[44], Add(x_1334, ((V)((16D * FdLibm.Sin(((ToNum(u_1333) * System.Math.PI) / 2D)))))), ((V)((ToNum(y_1335) - (ToNum(hp_1336) * 3D)))), ((V)(((d_1343 > 0D) ? "right" : "left"))), ((V)(((d_1343 * 5D) * ToNum(hp_1336)))), ((V)((1D + (0.05 * ToNum(sq_1337))))), ((V)((1D - (0.05 * ToNum(sq_1337))))));
}
if (LtN(u_1333, 6D)) {
return Lit(ref _sh[45], _ln[45], x_1334, ((V)((ToNum(y_1335) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1333) * 19D))) * 3D)))), ((V)("front")), ((V)((FdLibm.Sin((ToNum(u_1333) * 38D)) * 6D))));
}
if (LtN(u_1333, 7D)) {
double e_1344 = 0;
e_1344 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1333, ((V)(6D)), ((V)(7D))))));
return Lit(ref _sh[46], _ln[46], ((V)((ToNum(x_1334) - (8D * e_1344)))), Add(y_1335, ((V)((2D * e_1344)))), ((V)("front")), ((V)(((-30D) * e_1344))));
}
j_1338 = Call(arc_39, V.Undef, u_1333, ((V)(7D)), ((V)(7.8)), ((V)(30D)));
q_1339 = Call(land_40, V.Undef, u_1333, ((V)(7.8)));
return Lit(ref _sh[47], _ln[47], x_1334, ((V)((ToNum(y_1335) - ToNum(j_1338)))), y_1335, ((V)("front")), ((V)(H1346((360D * ToNum(InvokeC(E_12, "io", ref _mc1345[175], Call(seg_38, V.Undef, u_1333, ((V)(7.02)), ((V)(7.78))))))))), ((V)((1D + (0.12 * ToNum(q_1339))))), ((V)((1D - (0.14 * ToNum(q_1339))))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1354, int _argc1347, V p_1353, V _a1350, V _a1351, V _a1352, V[] _rest1348) => {
return Call(FX_50, V.Undef, p_1353, Arr(Arr(((V)(1D)), ((V)("width:10px;height:16px;")), ((V)("<svg viewBox=\"0 0 10 16\" width=\"10\" height=\"16\"><rect x=\"1\" y=\"4\" width=\"8\" height=\"11.5\" rx=\"2\" fill=\"#f4f4f8\" stroke=\"#8a94a6\" stroke-width=\"0.8\"></rect><rect x=\"1.5\" y=\"0.8\" width=\"7\" height=\"4\" rx=\"1.5\" fill=\"#b8c0cc\"></rect><circle cx=\"3.6\" cy=\"2.4\" r=\"0.6\" fill=\"#556\"></circle><circle cx=\"6.4\" cy=\"2.4\" r=\"0.6\" fill=\"#556\"></circle></svg>")), Fn((V _arrowThis1364, int _argc1355, V i_1361, V u_1362, V s_1363, V _a1360, V[] _rest1356) => {
IC[] _ic1365 = _ic;
return ((LtN(u_1362, 3.8) || GtN(u_1362, 6.1)) ? V.Null : Lit(ref _sh[48], _ln[48], Add(GetC(s_1363, "x", ref _ic1365[141]), ((V)(14D))), ((V)(((ToNum(GetC(s_1363, "y", ref _ic1365[142])) - 70D) + (FdLibm.Sin((ToNum(u_1362) * 38D)) * 3D)))), ((V)((180D + (FdLibm.Sin((ToNum(u_1362) * 38D)) * 25D)))), ((V)((1.3 * Min(1D, ((ToNum(u_1362) - 3.8) / 0.2), ((6.1 - ToNum(u_1362)) / 0.2)))))));
}, 3, "", true)), Arr(((V)(12D)), ((V)("width:2px;height:2px;border-radius:1px;background:#fff;")), V.Null, Fn((V _arrowThis1375, int _argc1366, V i_1372, V u_1373, V s_1374, V _a1371, V[] _rest1367) => {
IC[] _ic1377 = _ic;
double a_1376 = 0;
if ((LtN(u_1373, 4D) || GtN(u_1373, 6D))) {
return V.Null;
}
a_1376 = ((((ToNum(u_1373) - 4D) * 2.2) + (ToNum(i_1372) / 12D)) % 1D);
return Lit(ref _sh[49], _ln[49], Add(Add(GetC(s_1374, "x", ref _ic1377[143]), ((V)(13D))), ((V)((FdLibm.Sin((ToNum(i_1372) * 2.7)) * 7D)))), ((V)(((ToNum(GetC(s_1374, "y", ref _ic1377[144])) - 60D) + (a_1376 * 28D)))), ((V)((1D - (a_1376 * 0.5)))));
return default;
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:15px;height:10px;border-radius:2px 2px 6px 6px;background:linear-gradient(#e23030 0 40%,#fff 40% 55%,#f4f4f4 55%);box-shadow:0 1px 2px rgba(0,0,0,0.3);")), V.Null, Fn((V _arrowThis1387, int _argc1378, V i_1384, V u_1385, V s_1386, V _a1383, V[] _rest1379) => {
IC[] _ic1388 = _ic;
return ((LtN(u_1385, 5.7) || GtN(u_1385, 7.2)) ? V.Null : Lit(ref _sh[50], _ln[50], ((V)((ToNum(GetC(s_1386, "x", ref _ic1388[145])) - 22D))), ((V)((ToNum(GetC(s_1386, "y", ref _ic1388[146])) - 5D))), ((V)(Min(1D, ((ToNum(u_1385) - 5.7) / 0.2), ((7.2 - ToNum(u_1385)) / 0.2))))));
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(3).Put("sl", Arr(((V)(0D)), ((V)(0.505)), ((V)(0.685)), ((V)(1D)))).Put("m", Fn((V _self1389, int _argc1390, V u_1396, V x_1397, V y_1398, V _a1395, V[] _rest1391) => {
V bt_1399 = default;
V hp_1400 = default;
V sq_1401 = default;
V q_1402 = default;
if (_self1389.IsNullish) _self1389 = GlobalV;
{ V _t1403 = Call(bp_43, V.Undef, u_1396);
if (_t1403.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1403));
{ V _t1404 = Get(_t1403, "bt");
bt_1399 = _t1404; }
{ V _t1405 = Get(_t1403, "hp");
hp_1400 = _t1405; }
{ V _t1406 = Get(_t1403, "sq");
sq_1401 = _t1406; } }
if (LtN(u_1396, 2D)) {
return Lit(ref _sh[51], _ln[51], x_1397, ((V)((ToNum(y_1398) - (ToNum(hp_1400) * 6D)))), ((V)("front")), ((V)((1D + (0.06 * ToNum(sq_1401))))), ((V)((1D - (0.07 * ToNum(sq_1401))))), Arr(Arr(((V)(0D)), ((V)(((-ToNum(hp_1400)) * 2.5)))), Arr(((V)(0D)), ((V)((-ToNum(hp_1400))))), Arr(((V)(0D)), ((V)(0D)))));
}
if (LtN(u_1396, 4D)) {
double k2_1407 = 0;
double sp_1408 = 0;
double q_1409 = 0;
k2_1407 = ((ToNum(u_1396) - 2D) % 1D);
sp_1408 = FdLibm.Sin((System.Math.PI * k2_1407));
q_1409 = FdLibm.Exp(((-k2_1407) * 9D));
return Lit(ref _sh[52], _ln[52], x_1397, ((V)((ToNum(y_1398) - (sp_1408 * 24D)))), y_1398, ((V)("front")), ((V)((((NumTruthy((System.Math.Floor((ToNum(u_1396) - 2D)) % 2D)) ? 1D : (-1D)) * 8D) * sp_1408))), ((V)((1D + (0.12 * q_1409)))), ((V)((1D - (0.14 * q_1409)))), Arr(Arr(((V)(0D)), ((V)(((-sp_1408) * 13D)))), Arr(((V)(0D)), ((V)(((-sp_1408) * 5.5)))), Arr(((V)(0D)), ((V)(0D)))));
}
if (LtN(u_1396, 6D)) {
double w_1410 = 0;
w_1410 = FdLibm.Sin((ToNum(bt_1399) * System.Math.PI));
return Lit(ref _sh[53], _ln[53], Add(x_1397, ((V)((w_1410 * 3D)))), ((V)((ToNum(y_1398) - (ToNum(hp_1400) * 3D)))), ((V)("front")), Arr(Arr(((V)((w_1410 * 9D))), ((V)(((-1.5) * ToNum(hp_1400))))), Arr(((V)(((-w_1410) * 9D))), ((V)(0D))), Arr(((V)((w_1410 * 4D))), ((V)(0D)))));
}
if (LtN(u_1396, 7.2)) {
double sp_1411 = 0;
sp_1411 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1396, ((V)(6D)), ((V)(7.2))))));
return Lit(ref _sh[54], _ln[54], x_1397, ((V)((ToNum(y_1398) - (sp_1411 * 34D)))), y_1398, Call(tw_42, V.Undef, ((V)((ToNum(u_1396) - 6D))), ((V)(8D))), Arr(Arr(((V)(0D)), ((V)(((-sp_1411) * 16D)))), Arr(((V)(0D)), ((V)(((-sp_1411) * 7D)))), Arr(((V)(0D)), ((V)(0D)))));
}
q_1402 = Call(land_40, V.Undef, u_1396, ((V)(7.2)), ((V)(5D)));
return Lit(ref _sh[55], _ln[55], x_1397, y_1398, ((V)("front")), ((V)((1D + (0.22 * ToNum(q_1402))))), ((V)((1D - (0.26 * ToNum(q_1402))))), Arr(Arr(((V)(0D)), ((V)((2D * ToNum(q_1402))))), Arr(((V)(0D)), q_1402), Arr(((V)(0D)), ((V)(0D)))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1419, int _argc1412, V p_1418, V _a1415, V _a1416, V _a1417, V[] _rest1413) => {
return Call(FX_50, V.Undef, p_1418, Arr(Arr(((V)(1D)), Call(RING_49, V.Undef, ((V)("rgba(255,240,200,0.9)"))), V.Null, Fn((V _arrowThis1429, int _argc1420, V i_1426, V u_1427, V s_1428, V _a1425, V[] _rest1421) => {
IC[] _ic1431 = _ic;
double d_1430 = 0;
d_1430 = (ToNum(u_1427) - 7.2);
return (((d_1430 < 0D) || (d_1430 > 0.6)) ? V.Null : Lit(ref _sh[56], _ln[56], GetC(s_1428, "x", ref _ic1431[147]), GetC(s_1428, "y", ref _ic1431[148]), ((V)((1D + (d_1430 * 3D)))), ((V)((1D - (d_1430 / 0.6))))));
return default;
}, 3, "", true)), Arr(((V)(6D)), ((V)("width:4px;height:3px;border-radius:50%;background:#fff3c4;")), V.Null, Fn((V _arrowThis1441, int _argc1432, V i_1438, V u_1439, V s_1440, V _a1437, V[] _rest1433) => {
IC[] _ic1442 = _ic;
return Call(spray_51, V.Undef, i_1438, ((V)(6D)), ((V)((ToNum(u_1439) - 7.2))), GetC(s_1440, "x", ref _ic1442[149]), ((V)((ToNum(GetC(s_1440, "y", ref _ic1442[150])) - 4D))), ((V)(0.55)), ((V)(70D)), ((V)(2.8)));
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1443, int _argc1444, V u_1450, V x_1451, V y_1452, V _a1449, V[] _rest1445) => {
MC[] _mc1460 = _mc;
V bt_1453 = default;
double e_1454 = 0;
if (_self1443.IsNullish) _self1443 = GlobalV;
{ V _t1455 = Call(bp_43, V.Undef, u_1450);
if (_t1455.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1455));
{ V _t1456 = Get(_t1455, "bt");
bt_1453 = _t1456; } }
if (LtN(u_1450, 3D)) {
double ph_1457 = 0;
ph_1457 = (((ToNum(u_1450) * System.Math.PI) * 2D) / 3D);
return Lit(ref _sh[57], _ln[57], Add(x_1451, ((V)((FdLibm.Sin(ph_1457) * 14D)))), ((V)((ToNum(y_1452) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1453) * System.Math.PI))) * 6D)))), ((V)(((FdLibm.Cos(ph_1457) >= 0D) ? "right" : "left"))), ((V)((FdLibm.Sin((ToNum(bt_1453) * System.Math.PI)) * 10D))));
}
if (LtN(u_1450, 5D)) {
double j_1458 = 0;
V q_1459 = default;
j_1458 = (FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1450, ((V)(3D)), ((V)(5D)))))) * 56D);
q_1459 = (LtN(u_1450, 3.08) ? Call(seg_38, V.Undef, u_1450, ((V)(3D)), ((V)(3.04))) : ((V)(0D)));
return Lit(ref _sh[58], _ln[58], x_1451, ((V)((ToNum(y_1452) - j_1458))), y_1452, ((V)("right")), ((V)(H1346(((-360D) * ToNum(InvokeC(E_12, "io", ref _mc1460[176], Call(seg_38, V.Undef, u_1450, ((V)(3.15)), ((V)(4.85))))))))), ((V)((1D + (0.12 * ToNum(q_1459))))), ((V)((1D - (0.14 * ToNum(q_1459))))));
}
if (LtN(u_1450, 7D)) {
double e_1461 = 0;
V q_1462 = default;
e_1461 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1450, ((V)(5D)), ((V)(7D))))));
q_1462 = Call(land_40, V.Undef, u_1450, ((V)(5D)));
return Lit(ref _sh[59], _ln[59], Add(x_1451, ((V)((18D * e_1461)))), ((V)(((ToNum(y_1452) - (8D * e_1461)) - ((System.Math.Abs(FdLibm.Sin((ToNum(u_1450) * 16D))) * 3D) * e_1461)))), y_1452, ((V)("left")), ((V)(((6D * FdLibm.Sin((ToNum(u_1450) * 16D))) * e_1461))), ((V)((1D + (0.12 * ToNum(q_1462))))), ((V)((1D - (0.14 * ToNum(q_1462))))));
}
e_1454 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1450, ((V)(7D)), ((V)(7.9))))));
return Lit(ref _sh[60], _ln[60], x_1451, y_1452, ((V)("front")), ((V)((20D * e_1454))), ((V)((1D - (0.05 * e_1454)))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1470, int _argc1463, V p_1469, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
return Call(FX_50, V.Undef, p_1469, Arr(Arr(((V)(9D)), Call(DROP_47, V.Undef, ((V)("#bff4ff"))), V.Null, Fn((V _arrowThis1480, int _argc1471, V i_1477, V u_1478, V s_1479, V _a1476, V[] _rest1472) => {
IC[] _ic1481 = _ic;
return Call(spray_51, V.Undef, i_1477, ((V)(9D)), ((V)((ToNum(u_1478) - (LtN(u_1478, 4.5) ? 3D : 5D)))), GetC(s_1479, "x", ref _ic1481[151]), ((V)((ToNum((GetC(s_1479, "gy", ref _ic1481[152]) is var _t1482 && !_t1482.IsNullish ? _t1482 : GetC(s_1479, "y", ref _ic1481[153]))) - 2D))), ((V)(0.7)), ((V)(64D)));
}, 3, "", true)), Arr(((V)(1D)), Call(RING_49, V.Undef, ((V)("rgba(220,250,255,0.9)"))), V.Null, Fn((V _arrowThis1492, int _argc1483, V i_1489, V u_1490, V s_1491, V _a1488, V[] _rest1484) => {
IC[] _ic1494 = _ic;
double d_1493 = 0;
d_1493 = (ToNum(u_1490) - (LtN(u_1490, 4.5) ? 3D : 5D));
return (((d_1493 < 0D) || (d_1493 > 0.6)) ? V.Null : Lit(ref _sh[61], _ln[61], GetC(s_1491, "x", ref _ic1494[154]), (GetC(s_1491, "gy", ref _ic1494[155]) is var _t1495 && !_t1495.IsNullish ? _t1495 : GetC(s_1491, "y", ref _ic1494[156])), ((V)((1D + (d_1493 * 2.5)))), ((V)((1D - (d_1493 / 0.6))))));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1496, int _argc1497, V u_1503, V x_1504, V y_1505, V _a1502, V[] _rest1498) => {
MC[] _mc1514 = _mc;
V hp_1506 = default;
double e_1507 = 0;
if (_self1496.IsNullish) _self1496 = GlobalV;
{ V _t1508 = Call(bp_43, V.Undef, u_1503);
if (_t1508.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1508));
{ V _t1509 = Get(_t1508, "hp");
hp_1506 = _t1509; } }
if (LtN(u_1503, 3D)) {
double w_1510 = 0;
double z_1511 = 0;
w_1510 = FdLibm.Sin((ToNum(u_1503) * System.Math.PI));
z_1511 = FdLibm.Sin(((ToNum(u_1503) * 2D) * System.Math.PI));
return Lit(ref _sh[62], _ln[62], Add(x_1504, ((V)((w_1510 * 8D)))), ((V)((ToNum(y_1505) - (ToNum(hp_1506) * 2D)))), ((V)("front")), ((V)((w_1510 * 16D))), ((V)((1D + (0.06 * z_1511)))), ((V)((1D - (0.06 * z_1511)))));
}
if (LtN(u_1503, 3.5)) {
V e_1512 = default;
e_1512 = Call(seg_38, V.Undef, u_1503, ((V)(3D)), ((V)(3.5)));
return Lit(ref _sh[63], _ln[63], x_1504, y_1505, ((V)("front")), ((V)((1D + (0.16 * ToNum(e_1512))))), ((V)((1D - (0.22 * ToNum(e_1512))))));
}
if (LtN(u_1503, 4.2)) {
V e_1513 = default;
e_1513 = InvokeC(E_12, "out", ref _mc1514[177], Call(seg_38, V.Undef, u_1503, ((V)(3.5)), ((V)(4.2))));
return Lit(ref _sh[64], _ln[64], x_1504, ((V)((ToNum(y_1505) - (70D * ToNum(e_1513))))), y_1505, ((V)("front")), ((V)(0.9)), ((V)((1.18 - (0.18 * ToNum(e_1513))))));
}
if (LtN(u_1503, 6.2)) {
V e_1515 = default;
e_1515 = InvokeC(E_12, "io", ref _mc1514[178], Call(seg_38, V.Undef, u_1503, ((V)(4.2)), ((V)(6.2))));
return Lit(ref _sh[65], _ln[65], Add(x_1504, ((V)((FdLibm.Sin((ToNum(u_1503) * 3D)) * 6D)))), ((V)((ToNum(y_1505) - (70D * (1D - ToNum(e_1515)))))), y_1505, ((V)("front")), ((V)((FdLibm.Sin((ToNum(u_1503) * 3D)) * 8D))), ((V)((1.14 - (0.14 * ToNum(e_1515))))), ((V)((0.9 + (0.1 * ToNum(e_1515))))));
}
if (LtN(u_1503, 7D)) {
V e_1516 = default;
e_1516 = Call(seg_38, V.Undef, u_1503, ((V)(6.2)), ((V)(6.5)));
return Lit(ref _sh[66], _ln[66], ((V)((ToNum(x_1504) - (10D * ToNum(e_1516))))), y_1505, ((V)("left")), ((V)(((-18D) * ToNum(e_1516)))));
}
e_1507 = (ToNum(Call(seg_38, V.Undef, u_1503, ((V)(7D)), ((V)(7.3)))) * (1D - ToNum(Call(seg_38, V.Undef, u_1503, ((V)(7.7)), ((V)(8D))))));
return Lit(ref _sh[67], _ln[67], ((V)((((ToNum(x_1504) - 10D) + (20D * ToNum(Call(seg_38, V.Undef, u_1503, ((V)(7D)), ((V)(7.3)))))) - (10D * ToNum(Call(seg_38, V.Undef, u_1503, ((V)(7.7)), ((V)(8D)))))))), y_1505, ((V)((LtN(u_1503, 7.7) ? "right" : "front"))), ((V)((18D * e_1507))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1524, int _argc1517, V p_1523, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
return Call(FX_50, V.Undef, p_1523, Arr(Arr(((V)(7D)), ((V)("width:14px;height:14px;border-radius:50%;background:radial-gradient(circle,#3a2050 0 45%,rgba(58,32,80,0) 70%);")), V.Null, Fn((V _arrowThis1534, int _argc1525, V i_1531, V u_1532, V s_1533, V _a1530, V[] _rest1526) => {
IC[] _ic1537 = _ic;
double d_1535 = 0;
double a_1536 = 0;
d_1535 = (ToNum(u_1532) - 3.5);
if (((d_1535 < 0D) || (d_1535 > 1.2))) {
return V.Null;
}
a_1536 = (((ToNum(i_1531) / 7D) * System.Math.PI) * 2D);
return Lit(ref _sh[68], _ln[68], Add(GetC(s_1533, "x", ref _ic1537[157]), ((V)((FdLibm.Cos(a_1536) * (6D + (d_1535 * 22D)))))), ((V)((((ToNum((GetC(s_1533, "gy", ref _ic1537[158]) is var _t1538 && !_t1538.IsNullish ? _t1538 : GetC(s_1533, "y", ref _ic1537[159]))) - 10D) + (FdLibm.Sin(a_1536) * (4D + (d_1535 * 12D)))) + (d_1535 * 6D)))), ((V)((0.8 + (d_1535 * 1.6)))), ((V)(((1D - (d_1535 / 1.2)) * 0.85))));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1539, int _argc1540, V u_1546, V x_1547, V y_1548, V _a1545, V[] _rest1541) => {
V bt_1549 = default;
V f_1550 = default;
if (_self1539.IsNullish) _self1539 = GlobalV;
{ V _t1551 = Call(bp_43, V.Undef, u_1546);
if (_t1551.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1551));
{ V _t1552 = Get(_t1551, "bt");
bt_1549 = _t1552; }
{ V _t1553 = Get(_t1551, "f");
f_1550 = _t1553; } }
if (LtN(u_1546, 3D)) {
double ph_1554 = 0;
ph_1554 = (((ToNum(u_1546) * System.Math.PI) * 2D) / 3D);
return Lit(ref _sh[69], _ln[69], Add(x_1547, ((V)((FdLibm.Sin(ph_1554) * 12D)))), ((V)((ToNum(y_1548) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1549) * System.Math.PI))) * 5D)))), ((V)("front")), ((V)(((-FdLibm.Sin(ph_1554)) * 10D))));
}
if (LtN(u_1546, 5.5)) {
double e_1555 = 0;
e_1555 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1546, ((V)(3D)), ((V)(5.5))))));
return Lit(ref _sh[70], _ln[70], x_1547, ((V)((ToNum(y_1548) - (16D * e_1555)))), y_1548, Call(tw_42, V.Undef, ((V)((ToNum(u_1546) - 3D))), ((V)(6D))));
}
if (LtN(u_1546, 7D)) {
double s_1556 = 0;
s_1556 = (NumTruthy((System.Math.Floor(ToNum(bt_1549)) % 2D)) ? 1D : (-1D));
return Lit(ref _sh[71], _ln[71], x_1547, ((V)((ToNum(y_1548) - (FdLibm.Sin((System.Math.PI * ToNum(f_1550))) * 8D)))), y_1548, ((V)("front")), ((V)(((s_1556 * 14D) * FdLibm.Sin((System.Math.PI * ToNum(f_1550)))))));
}
return Lit(ref _sh[72], _ln[72], x_1547, ((V)((ToNum(y_1548) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1546) * 4D))) * 2D)))), ((V)("front")), ((V)((4D * FdLibm.Sin((ToNum(u_1546) * 3D))))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1564, int _argc1557, V p_1563, V _a1560, V _a1561, V _a1562, V[] _rest1558) => {
return Call(FX_50, V.Undef, p_1563, Arr(Arr(((V)(8D)), BUB_48, V.Null, Fn((V _arrowThis1574, int _argc1565, V i_1571, V u_1572, V s_1573, V _a1570, V[] _rest1566) => {
IC[] _ic1577 = _ic;
double a_1575 = 0;
V fr_1576 = default;
if ((LtN(u_1572, 3D) || GtN(u_1572, 5.5))) {
return V.Null;
}
a_1575 = ((ToNum(u_1572) * 5D) + (((ToNum(i_1571) / 8D) * System.Math.PI) * 2D));
fr_1576 = ((FdLibm.Sin(a_1575) > 0D) ? V.True : V.False);
return Lit(ref _sh[73], _ln[73], Add(GetC(s_1573, "x", ref _ic1577[160]), ((V)((FdLibm.Cos(a_1575) * 30D)))), ((V)((((ToNum(GetC(s_1573, "y", ref _ic1577[161])) - 22D) + (FdLibm.Sin(a_1575) * 8D)) - ((ToNum(u_1572) - 3D) * 4D)))), ((V)(0.9)), ((V)(((Truthy(fr_1576) ? 0.95 : 0.4) * Min(1D, ((ToNum(u_1572) - 3D) / 0.3), ((5.5 - ToNum(u_1572)) / 0.3))))));
return default;
}, 3, "", true)), Arr(((V)(6D)), BUB_48, V.Null, Fn((V _arrowThis1587, int _argc1578, V i_1584, V u_1585, V s_1586, V _a1583, V[] _rest1579) => {
IC[] _ic1589 = _ic;
double a_1588 = 0;
if (LtN(u_1585, 7D)) {
return V.Null;
}
a_1588 = ((((ToNum(u_1585) - 7D) * 1.3) + (ToNum(i_1584) / 6D)) % 1D);
return Lit(ref _sh[74], _ln[74], Add(Add(GetC(s_1586, "x", ref _ic1589[162]), ((V)(4D))), ((V)((FdLibm.Sin(((ToNum(i_1584) * 2D) + (ToNum(u_1585) * 4D))) * 4D)))), ((V)(((ToNum(GetC(s_1586, "y", ref _ic1589[163])) - 34D) - (a_1588 * 50D)))), ((V)((0.6 + (a_1588 * 0.8)))), ((V)(((1D - a_1588) * Min(1D, ((ToNum(u_1585) - 7D) / 0.2))))));
return default;
}, 3, "", true)), Arr(((V)(4D)), Call(DROP_47, V.Undef, ((V)("#bff4ff"))), V.Null, Fn((V _arrowThis1599, int _argc1590, V i_1596, V u_1597, V s_1598, V _a1595, V[] _rest1591) => {
IC[] _ic1602 = _ic;
double d_1600 = 0;
double sd_1601 = 0;
if ((LtN(u_1597, 5.5) || GeN(u_1597, 7D))) {
return V.Null;
}
d_1600 = ((ToNum(u_1597) - 5.5) % B_34);
sd_1601 = (NumTruthy((System.Math.Floor(((ToNum(u_1597) - 5.5) / B_34)) % 2D)) ? 1D : (-1D));
return Call(spray_51, V.Undef, i_1596, ((V)(4D)), ((V)(d_1600)), Add(GetC(s_1598, "x", ref _ic1602[164]), ((V)((sd_1601 * 16D)))), ((V)((ToNum(GetC(s_1598, "y", ref _ic1602[165])) - 6D))), ((V)(0.45)), ((V)(50D)), ((V)(1.6)));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1603, int _argc1604, V u_1610, V x_1611, V y_1612, V _a1609, V[] _rest1605) => {
MC[] _mc1624 = _mc;
V bt_1613 = default;
V hp_1614 = default;
V sq_1615 = default;
V j_1616 = default;
V q_1617 = default;
if (_self1603.IsNullish) _self1603 = GlobalV;
{ V _t1618 = Call(bp_43, V.Undef, u_1610);
if (_t1618.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1618));
{ V _t1619 = Get(_t1618, "bt");
bt_1613 = _t1619; }
{ V _t1620 = Get(_t1618, "hp");
hp_1614 = _t1620; }
{ V _t1621 = Get(_t1618, "sq");
sq_1615 = _t1621; } }
if (LtN(u_1610, 4D)) {
double w_1622 = 0;
double z_1623 = 0;
w_1622 = FdLibm.Sin((ToNum(u_1610) * System.Math.PI));
z_1623 = FdLibm.Sin(((ToNum(u_1610) * 2D) * System.Math.PI));
return Lit(ref _sh[75], _ln[75], Add(x_1611, ((V)((w_1622 * 9D)))), ((V)((ToNum(y_1612) - (System.Math.Abs(FdLibm.Sin((ToNum(bt_1613) * System.Math.PI))) * 2D)))), ((V)("front")), ((V)(((-w_1622) * 11D))), ((V)((1D + (0.04 * z_1623)))), ((V)((1D - (0.03 * z_1623)))));
}
if (LtN(u_1610, 5D)) {
return Lit(ref _sh[76], _ln[76], x_1611, ((V)((ToNum(y_1612) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1610) * 20D))) * 3D)))), ((V)("front")), ((V)((FdLibm.Sin((ToNum(u_1610) * 40D)) * 7D))));
}
if (LtN(u_1610, 7D)) {
return Lit(ref _sh[77], _ln[77], x_1611, ((V)((ToNum(y_1612) - (ToNum(hp_1614) * 6D)))), ((V)("front")), ((V)((1D + (0.1 * ToNum(sq_1615))))), ((V)((1D - (0.12 * ToNum(sq_1615))))));
}
j_1616 = Call(arc_39, V.Undef, u_1610, ((V)(7D)), ((V)(7.8)), ((V)(30D)));
q_1617 = Call(land_40, V.Undef, u_1610, ((V)(7.8)));
return Lit(ref _sh[78], _ln[78], x_1611, ((V)((ToNum(y_1612) - ToNum(j_1616)))), y_1612, ((V)("front")), ((V)(H1346((360D * ToNum(InvokeC(E_12, "io", ref _mc1624[179], Call(seg_38, V.Undef, u_1610, ((V)(7.02)), ((V)(7.78))))))))), ((V)((1D + (0.12 * ToNum(q_1617))))), ((V)((1D - (0.14 * ToNum(q_1617))))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1632, int _argc1625, V p_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
return Call(FX_50, V.Undef, p_1631, Arr(Arr(((V)(8D)), ((V)("width:6px;height:10px;border-radius:50% 0;background:#4ab04a;")), V.Null, Fn((V _arrowThis1642, int _argc1633, V i_1639, V u_1640, V s_1641, V _a1638, V[] _rest1634) => {
IC[] _ic1645 = _ic;
double d_1643 = 0;
double a_1644 = 0;
d_1643 = (ToNum(u_1640) - 4D);
if (((d_1643 < 0D) || (d_1643 > 1.4))) {
return V.Null;
}
a_1644 = (((-System.Math.PI) / 2D) + (((ToNum(i_1639) / 7D) - 0.5) * 2.6));
return Lit(ref _sh[79], _ln[79], Add(GetC(s_1641, "x", ref _ic1645[166]), ((V)(((FdLibm.Cos(a_1644) * 50D) * d_1643)))), ((V)((((ToNum(GetC(s_1641, "y", ref _ic1645[167])) - (54D * ToNum((GetC(s_1641, "k", ref _ic1645[168]) is var _t1646 && Truthy(_t1646) ? _t1646 : ((V)(1D)))))) + ((FdLibm.Sin(a_1644) * 55D) * d_1643)) + ((70D * d_1643) * d_1643)))), ((V)(((d_1643 * 400D) + (ToNum(i_1639) * 40D)))), ((V)((1D - (d_1643 / 1.4)))));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1647, int _argc1648, V u_1654, V x_1655, V y_1656, V _a1653, V[] _rest1649) => {
MC[] _mc1665 = _mc;
V hp_1657 = default;
V sq_1658 = default;
V s2_1659 = default;
if (_self1647.IsNullish) _self1647 = GlobalV;
{ V _t1660 = Call(bp_43, V.Undef, u_1654);
if (_t1660.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1660));
{ V _t1661 = Get(_t1660, "hp");
hp_1657 = _t1661; }
{ V _t1662 = Get(_t1660, "sq");
sq_1658 = _t1662; }
{ V _t1663 = Get(_t1660, "s2");
s2_1659 = _t1663; } }
if (LtN(u_1654, 3D)) {
return Lit(ref _sh[80], _ln[80], x_1655, ((V)((ToNum(y_1656) - (ToNum(hp_1657) * 12D)))), y_1656, ((V)("front")), ((V)(((ToNum(s2_1659) * 4D) * ToNum(hp_1657)))), ((V)((1D + (0.15 * ToNum(sq_1658))))), ((V)((1D - (0.16 * ToNum(sq_1658))))));
}
if (LtN(u_1654, 5D)) {
return Lit(ref _sh[81], _ln[81], x_1655, ((V)((ToNum(y_1656) - (6D * FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1654, ((V)(3D)), ((V)(5D)))))))))), y_1656, Call(tw_42, V.Undef, ((V)((ToNum(u_1654) - 3D))), ((V)(8D))));
}
if (LtN(u_1654, 5.6)) {
V e_1664 = default;
e_1664 = InvokeC(E_12, "out", ref _mc1665[180], Call(seg_38, V.Undef, u_1654, ((V)(5D)), ((V)(5.6))));
return Lit(ref _sh[82], _ln[82], x_1655, y_1656, ((V)("front")), ((V)((1D + (0.2 * ToNum(e_1664))))), ((V)((1D - (0.3 * ToNum(e_1664))))));
}
if (LtN(u_1654, 6.4)) {
return Lit(ref _sh[83], _ln[83], x_1655, ((V)((ToNum(y_1656) - ToNum(Call(arc_39, V.Undef, u_1654, ((V)(5.6)), ((V)(6.4)), ((V)(34D))))))), y_1656, ((V)("front")), ((V)(0.94)), ((V)(1.08)));
}
if (LtN(u_1654, 7.2)) {
double e_1666 = 0;
V q_1667 = default;
e_1666 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1654, ((V)(6.4)), ((V)(7.2))))));
q_1667 = Call(land_40, V.Undef, u_1654, ((V)(6.4)));
return Lit(ref _sh[84], _ln[84], x_1655, y_1656, ((V)("front")), ((V)(((-8D) * e_1666))), ((V)((1D + (0.15 * ToNum(q_1667))))), ((V)(((1D - (0.1 * e_1666)) - (0.15 * ToNum(q_1667))))));
}
return Lit(ref _sh[85], _ln[85], x_1655, ((V)((ToNum(y_1656) - (System.Math.Abs(FdLibm.Sin((ToNum(u_1654) * 6D))) * 3D)))), ((V)("front")));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1675, int _argc1668, V p_1674, V _a1671, V _a1672, V _a1673, V[] _rest1669) => {
return Call(FX_50, V.Undef, p_1674, Arr(Arr(((V)(5D)), Call(DROP_47, V.Undef, ((V)("#ff3a5a"))), V.Null, Fn((V _arrowThis1685, int _argc1676, V i_1682, V u_1683, V s_1684, V _a1681, V[] _rest1677) => {
IC[] _ic1687 = _ic;
double d_1686 = 0;
d_1686 = (LtN(u_1683, 3D) ? (ToNum(u_1683) % B_34) : (ToNum(u_1683) - 6.4));
return Call(spray_51, V.Undef, i_1682, ((V)(5D)), ((V)(d_1686)), GetC(s_1684, "x", ref _ic1687[169]), ((V)((ToNum((GetC(s_1684, "gy", ref _ic1687[170]) is var _t1688 && !_t1688.IsNullish ? _t1688 : GetC(s_1684, "y", ref _ic1687[171]))) - 3D))), ((V)(0.42)), ((V)(55D)));
return default;
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:12px;height:11px;")), ((V)("<svg viewBox=\"0 0 10 9\" width=\"12\" height=\"11\"><path d=\"M5 9 L1 5 A2.4 2.4 0 0 1 5 2 A2.4 2.4 0 0 1 9 5Z\" fill=\"#ff4a7a\"></path></svg>")), Fn((V _arrowThis1698, int _argc1689, V i_1695, V u_1696, V s_1697, V _a1694, V[] _rest1690) => {
IC[] _ic1700 = _ic;
double d_1699 = 0;
d_1699 = (ToNum(u_1696) - 7.2);
return ((d_1699 < 0D) ? V.Null : Lit(ref _sh[86], _ln[86], GetC(s_1697, "x", ref _ic1700[172]), ((V)(((ToNum(GetC(s_1697, "y", ref _ic1700[173])) - (62D * ToNum((GetC(s_1697, "k", ref _ic1700[174]) is var _t1701 && Truthy(_t1701) ? _t1701 : ((V)(1D)))))) - (d_1699 * 20D)))), ((V)((0.6 + (d_1699 * 0.9)))), ((V)(Min(1D, (d_1699 / 0.15))))));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(3).Put("nmY", ((V)(112D))).Put("m", Fn((V _self1702, int _argc1703, V u_1709, V x_1710, V y_1711, V ch_1712, V[] _rest1704) => {
MC[] _mc1715 = _mc;
double e_1713 = 0;
if (_self1702.IsNullish) _self1702 = GlobalV;
if (Truthy(ch_1712)) {
u_1709 = ((V)((3.45 + (ToNum(u_1709) % 4.55))));
}
if (LtN(u_1709, 0.6)) {
V e_1714 = default;
e_1714 = InvokeC(E_12, "out", ref _mc1715[181], Call(seg_38, V.Undef, u_1709, ((V)(0D)), ((V)(0.6))));
return Lit(ref _sh[87], _ln[87], x_1710, x_1710, Call(lerp_29, V.Undef, y_1711, ((V)((28D + PL_56))), e_1714), y_1711, ((V)("front")), ((V)(0.95)), ((V)(1.06)));
}
if (LtN(u_1709, 3D)) {
double a_1716 = 0;
double ar_1717 = 0;
V b_1718 = default;
a_1716 = ((FdLibm.Sin(((ToNum(u_1709) - 0.6) * 3.4)) * 16D) * Min(1D, ((ToNum(u_1709) - 0.6) / 0.4)));
ar_1717 = ((a_1716 * System.Math.PI) / 180D);
b_1718 = Call(seg_38, V.Undef, u_1709, ((V)(0.6)), ((V)(3D)));
return Lit(ref _sh[88], _ln[88], ((V)((ToNum(x_1710) - (PL_56 * FdLibm.Sin(ar_1717))))), x_1710, ((V)((28D + (PL_56 * FdLibm.Cos(ar_1717))))), y_1711, ((V)("front")), ((V)(a_1716)), ((V)(JsStrBuf.Begin().S("saturate(").V(InvokeC(((V)((1D + (0.5 * ToNum(b_1718))))), "toFixed", ref _mc1715[182], ((V)(2D)))).S(") hue-rotate(").V(InvokeC(((V)(((-12D) * ToNum(b_1718)))), "toFixed", ref _mc1715[183], ((V)(0D)))).S("deg)").End())));
}
if (LtN(u_1709, 3.45)) {
V e_1719 = default;
e_1719 = InvokeC(E_12, "in", ref _mc1715[184], Call(seg_38, V.Undef, u_1709, ((V)(3D)), ((V)(3.45))));
return Lit(ref _sh[89], _ln[89], x_1710, x_1710, Call(lerp_29, V.Undef, ((V)((28D + PL_56))), y_1711, e_1719), y_1711, ((V)("front")), ((V)(0.94)), ((V)(1.08)));
}
if (LtN(u_1709, 5D)) {
V j_1720 = default;
double q_1721 = 0;
j_1720 = ((V)(0D));
q_1721 = 0D;
InvokeC(Arr(Arr(((V)(3.45)), ((V)(3.95)), ((V)(12D))), Arr(((V)(3.95)), ((V)(4.35)), ((V)(6D))), Arr(((V)(4.35)), ((V)(4.65)), ((V)(3D)))), "forEach", ref _mc1715[185], Fn((V _arrowThis1735, int _argc1722, V _a1724, V _a1725, V _a1726, V _a1727, V[] _rest1723) => {
V a_1730 = default;
V b_1732 = default;
V h_1734 = default;
{ V _t1728 = ListOf(_a1724);
{ V _t1729 = GetIdx(_t1728, 0D);
a_1730 = _t1729; }
{ V _t1731 = GetIdx(_t1728, 1D);
b_1732 = _t1731; }
{ V _t1733 = GetIdx(_t1728, 2D);
h_1734 = _t1733; }
}
j_1720 = Add(j_1720, Call(arc_39, V.Undef, u_1709, a_1730, b_1732, h_1734));
if (Ge(u_1709, a_1730)) {
q_1721 = Max(q_1721, ((FdLibm.Exp(((-(ToNum(u_1709) - ToNum(a_1730))) * 12D)) * ToNum(h_1734)) / 12D));
}
return default;
}, 1, "", true));
return Lit(ref _sh[90], _ln[90], x_1710, x_1710, ((V)((ToNum(y_1711) - ToNum(j_1720)))), y_1711, ((V)("front")), ((V)((1D + (0.2 * q_1721)))), ((V)((1D - (0.24 * q_1721)))));
}
if (LtN(u_1709, 7D)) {
double w_1736 = 0;
w_1736 = (ToNum(u_1709) - 5D);
return Lit(ref _sh[91], _ln[91], Add(x_1710, ((V)((FdLibm.Sin((w_1736 * System.Math.PI)) * 14D)))), x_1710, ((V)((ToNum(y_1711) - (System.Math.Abs(FdLibm.Sin(((w_1736 * 2D) * System.Math.PI))) * 4D)))), Call(tw_42, V.Undef, ((V)(w_1736)), ((V)(2D))), ((V)((FdLibm.Sin(((w_1736 * 2D) * System.Math.PI)) * 4D))));
}
e_1713 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1709, ((V)(7D)), ((V)(7.9))))));
return Lit(ref _sh[92], _ln[92], x_1710, x_1710, y_1711, ((V)("front")), ((V)(((-6D) * e_1713))), ((V)((1D - (0.1 * e_1713)))));
return default;
}, 4, "m", false)).Put("fx", Fn((V _arrowThis1744, int _argc1737, V p_1743, V _a1740, V _a1741, V _a1742, V[] _rest1738) => {
return Call(FX_50, V.Undef, p_1743, Arr(Arr(((V)(1D)), ((V)("width:80px;height:20px;")), ((V)("<svg viewBox=\"0 0 80 20\" width=\"80\" height=\"20\"><path d=\"M0 9 Q40 4 80 10\" stroke=\"#7a4a2a\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\"></path><ellipse cx=\"14\" cy=\"6\" rx=\"7\" ry=\"3.5\" fill=\"#4a9a4a\" transform=\"rotate(-20 14 6)\"></ellipse><ellipse cx=\"64\" cy=\"7\" rx=\"7\" ry=\"3.5\" fill=\"#4a9a4a\" transform=\"rotate(20 64 7)\"></ellipse></svg>")), Fn((V _arrowThis1755, int _argc1745, V i_1751, V u_1752, V s_1753, V ch_1754, V[] _rest1746) => {
IC[] _ic1756 = _ic;
return (Truthy((ch_1754 is var _t1758 && Truthy(_t1758) ? _t1758 : (GtN(u_1752, 3.6) ? V.True : V.False))) ? V.Null : Lit(ref _sh[93], _ln[93], (GetC(s_1753, "px", ref _ic1756[175]) is var _t1757 && !_t1757.IsNullish ? _t1757 : GetC(s_1753, "x", ref _ic1756[176])), ((V)(24D)), ((V)((FdLibm.Sin((ToNum(u_1752) * 3.4)) * 2D))), ((V)(Min(1D, (ToNum(u_1752) / 0.3), ((3.6 - ToNum(u_1752)) / 0.3))))));
}, 4, "", true)), Arr(((V)(1D)), ((V)("width:7px;height:11px;border-radius:50% 0;background:#4a9a4a;")), V.Null, Fn((V _arrowThis1769, int _argc1759, V i_1765, V u_1766, V s_1767, V ch_1768, V[] _rest1760) => {
IC[] _ic1771 = _ic;
double d_1770 = 0;
d_1770 = (ToNum(u_1766) - 3D);
return (Truthy(((ch_1768 is var _t1773 && Truthy(_t1773) ? _t1773 : ((d_1770 < 0D) ? V.True : V.False)) is var _t1774 && Truthy(_t1774) ? _t1774 : ((d_1770 > 1.6) ? V.True : V.False))) ? V.Null : Lit(ref _sh[94], _ln[94], Add(Add((GetC(s_1767, "px", ref _ic1771[177]) is var _t1772 && !_t1772.IsNullish ? _t1772 : GetC(s_1767, "x", ref _ic1771[178])), ((V)(12D))), ((V)((FdLibm.Sin((d_1770 * 6D)) * 10D)))), ((V)((26D + (d_1770 * 70D)))), ((V)((FdLibm.Sin((d_1770 * 6D)) * 50D))), ((V)((1D - (d_1770 / 1.6))))));
return default;
}, 4, "", true)), Arr(((V)(6D)), Call(DROP_47, V.Undef, ((V)("#ffb07a"))), V.Null, Fn((V _arrowThis1785, int _argc1775, V i_1781, V u_1782, V s_1783, V ch_1784, V[] _rest1776) => {
IC[] _ic1786 = _ic;
return Call(spray_51, V.Undef, i_1781, ((V)(6D)), ((V)((ToNum((Truthy(ch_1784) ? ((V)((3.45 + (ToNum(u_1782) % 4.55)))) : u_1782)) - 3.45))), GetC(s_1783, "x", ref _ic1786[179]), ((V)((ToNum((GetC(s_1783, "gy", ref _ic1786[180]) is var _t1787 && !_t1787.IsNullish ? _t1787 : GetC(s_1783, "y", ref _ic1786[181]))) - 3D))), ((V)(0.45)), ((V)(50D)));
}, 4, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1788, int _argc1789, V u_1795, V x_1796, V y_1797, V _a1794, V[] _rest1790) => {
MC[] _mc1802 = _mc;
V f_1798 = default;
double e_1799 = 0;
if (_self1788.IsNullish) _self1788 = GlobalV;
{ V _t1800 = Call(bp_43, V.Undef, u_1795);
if (_t1800.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1800));
{ V _t1801 = Get(_t1800, "f");
f_1798 = _t1801; } }
if (LtN(u_1795, 2D)) {
return Lit(ref _sh[95], _ln[95], x_1796, ((V)(((ToNum(y_1797) - (10D + (24D * ToNum(InvokeC(E_12, "io", ref _mc1802[186], Call(seg_38, V.Undef, u_1795, ((V)(0D)), ((V)(2D)))))))) + (FdLibm.Sin((ToNum(u_1795) * 6D)) * 3D)))), y_1797, ((V)("front")), ((V)((FdLibm.Sin((ToNum(u_1795) * 3D)) * 5D))));
}
if (LtN(u_1795, 4D)) {
double a_1803 = 0;
a_1803 = ((2D * System.Math.PI) * ToNum(InvokeC(E_12, "io", ref _mc1802[187], Call(seg_38, V.Undef, u_1795, ((V)(2D)), ((V)(4D))))));
return Lit(ref _sh[96], _ln[96], Add(x_1796, ((V)((FdLibm.Sin(a_1803) * 24D)))), ((V)(((ToNum(y_1797) - 34D) - ((1D - FdLibm.Cos(a_1803)) * 24D)))), y_1797, ((V)("front")), ((V)(H1346(((a_1803 * 180D) / System.Math.PI)))));
}
if (LtN(u_1795, 6D)) {
V h_1804 = default;
double w_1805 = 0;
h_1804 = Call(lerp_29, V.Undef, ((V)(34D)), ((V)(8D)), InvokeC(E_12, "io", ref _mc1802[188], Call(seg_38, V.Undef, u_1795, ((V)(4D)), ((V)(4.5)))));
w_1805 = (ToNum(u_1795) - 4D);
return Lit(ref _sh[97], _ln[97], Add(x_1796, ((V)((FdLibm.Sin((w_1805 * System.Math.PI)) * 14D)))), ((V)(((ToNum(y_1797) - ToNum(h_1804)) - (FdLibm.Sin((System.Math.PI * ToNum(f_1798))) * 10D)))), y_1797, ((V)((LtN(u_1795, 4.5) ? "front" : ((FdLibm.Cos((w_1805 * System.Math.PI)) >= 0D) ? "right" : "left")))));
}
if (LtN(u_1795, 7D)) {
return Lit(ref _sh[98], _ln[98], x_1796, ((V)(((ToNum(y_1797) - 12D) - (FdLibm.Sin(((ToNum(u_1795) - 6D) * System.Math.PI)) * 6D)))), y_1797, Call(tw_42, V.Undef, ((V)((ToNum(u_1795) - 6D))), ((V)(8D))));
}
e_1799 = FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1795, ((V)(7D)), ((V)(7.9))))));
return Lit(ref _sh[99], _ln[99], x_1796, ((V)((ToNum(y_1797) - ToNum(Call(lerp_29, V.Undef, ((V)(12D)), ((V)(4D)), Call(seg_38, V.Undef, u_1795, ((V)(7D)), ((V)(7.3)))))))), y_1797, ((V)("front")), ((V)(((-6D) * e_1799))), ((V)((1D - (0.08 * e_1799)))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1813, int _argc1806, V p_1812, V _a1809, V _a1810, V _a1811, V[] _rest1807) => {
return Call(FX_50, V.Undef, p_1812, Arr(Arr(((V)(12D)), ((V)("width:8px;height:8px;color:#fff6a0;")), CH_37, Fn((V _arrowThis1823, int _argc1814, V i_1820, V u_1821, V s_1822, V _a1819, V[] _rest1815) => {
IC[] _ic1825 = _ic;
double a_1824 = 0;
a_1824 = (((ToNum(u_1821) * 1.4) + (ToNum(i_1820) / 12D)) % 1D);
return Lit(ref _sh[100], _ln[100], Add(GetC(s_1822, "x", ref _ic1825[182]), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(i_1820) * 2.1))), u_1821))) * 12D)))), ((V)(((ToNum(GetC(s_1822, "y", ref _ic1825[183])) - 18D) + (a_1824 * 34D)))), ((V)((ToNum(u_1821) * 200D))), ((V)((0.6 + ((1D - a_1824) * 0.5)))), ((V)(((1D - a_1824) * 0.95))));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1826, int _argc1827, V u_1833, V x_1834, V y_1835, V _a1832, V[] _rest1828) => {
MC[] _mc1849 = _mc;
V hp_1836 = default;
V sq_1837 = default;
V s2_1838 = default;
double e_1839 = 0;
double z_1840 = 0;
if (_self1826.IsNullish) _self1826 = GlobalV;
{ V _t1841 = Call(bp_43, V.Undef, u_1833);
if (_t1841.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1841));
{ V _t1842 = Get(_t1841, "hp");
hp_1836 = _t1842; }
{ V _t1843 = Get(_t1841, "sq");
sq_1837 = _t1843; }
{ V _t1844 = Get(_t1841, "s2");
s2_1838 = _t1844; } }
if (LtN(u_1833, 2D)) {
return Lit(ref _sh[101], _ln[101], x_1834, ((V)((ToNum(y_1835) - (ToNum(hp_1836) * 4D)))), ((V)("front")), ((V)(((ToNum(s2_1838) * 6D) * ToNum(hp_1836)))), ((V)((1D + (0.1 * ToNum(sq_1837))))), ((V)((1D - (0.1 * ToNum(sq_1837))))));
}
if (LtN(u_1833, 4D)) {
double k2_1845 = 0;
double q_1846 = 0;
k2_1845 = ((ToNum(u_1833) - 2D) % 1D);
q_1846 = FdLibm.Exp(((-k2_1845) * 9D));
return Lit(ref _sh[102], _ln[102], x_1834, ((V)((ToNum(y_1835) - (FdLibm.Sin((System.Math.PI * k2_1845)) * 20D)))), y_1835, ((V)("front")), ((V)((1D + (0.14 * q_1846)))), ((V)((1D - (0.16 * q_1846)))));
}
if (LtN(u_1833, 4.5)) {
V e_1847 = default;
e_1847 = Call(seg_38, V.Undef, u_1833, ((V)(4D)), ((V)(4.5)));
return Lit(ref _sh[103], _ln[103], x_1834, y_1835, ((V)("front")), ((V)((1D + (0.08 * ToNum(e_1847))))), ((V)((1D - (0.14 * ToNum(e_1847))))));
}
if (LtN(u_1833, 6D)) {
V e_1848 = default;
e_1848 = InvokeC(E_12, "back", ref _mc1849[189], Call(seg_38, V.Undef, u_1833, ((V)(4.5)), ((V)(4.8))));
return Lit(ref _sh[104], _ln[104], x_1834, y_1835, ((V)("front")), ((V)((1D + (0.12 * ToNum(e_1848))))), ((V)(1.03)), ((V)(1.06)), ((V)((FdLibm.Sin((ToNum(u_1833) * 40D)) * 2D))), ((V)((2.2 * (1D - ToNum(Call(seg_38, V.Undef, u_1833, ((V)(5.5)), ((V)(6D)))))))));
}
if (LtN(u_1833, 7.2)) {
double w_1850 = 0;
w_1850 = ((((ToNum(u_1833) - 6D) / 1.2) * 2D) * System.Math.PI);
return Lit(ref _sh[105], _ln[105], Add(x_1834, ((V)((FdLibm.Sin(w_1850) * 10D)))), ((V)((ToNum(y_1835) - (System.Math.Abs(FdLibm.Sin(w_1850)) * 3D)))), Call(tw_42, V.Undef, ((V)((ToNum(u_1833) - 6D))), ((V)(10D))));
}
e_1839 = (1D - ToNum(Call(seg_38, V.Undef, u_1833, ((V)(7.2)), ((V)(8D)))));
z_1840 = FdLibm.Sin((ToNum(u_1833) * 9D));
return Lit(ref _sh[106], _ln[106], x_1834, y_1835, ((V)("front")), ((V)(((z_1840 * 10D) * e_1839))), ((V)((1D + (0.03 * z_1840)))), ((V)((1D - (0.03 * z_1840)))));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1858, int _argc1851, V p_1857, V _a1854, V _a1855, V _a1856, V[] _rest1852) => {
return Call(FX_50, V.Undef, p_1857, Arr(Arr(((V)(16D)), FLAME_44, V.Null, Fn((V _arrowThis1868, int _argc1859, V i_1865, V u_1866, V s_1867, V _a1864, V[] _rest1860) => {
IC[] _ic1872 = _ic;
double a_1869 = 0;
double g_1870 = 0;
V k_1871 = default;
if ((LtN(u_1866, 4.6) || GtN(u_1866, 6D))) {
return V.Null;
}
a_1869 = ((((ToNum(u_1866) - 4.6) * 2.2) + (ToNum(i_1865) / 16D)) % 1D);
g_1870 = (((-System.Math.PI) / 2D) + 0.35);
k_1871 = (GetC(s_1867, "k", ref _ic1872[184]) is var _t1873 && Truthy(_t1873) ? _t1873 : ((V)(1D)));
return Lit(ref _sh[107], _ln[107], Add(Add(Add(GetC(s_1867, "x", ref _ic1872[185]), ((V)(4D))), ((V)(((FdLibm.Cos(g_1870) * a_1869) * 80D)))), ((V)(((FdLibm.Sin((ToNum(i_1865) * 3.1)) * a_1869) * 10D)))), ((V)(((ToNum(GetC(s_1867, "y", ref _ic1872[186])) - (24D * ToNum(k_1871))) + ((FdLibm.Sin(g_1870) * a_1869) * 80D)))), ((V)((0.6 + (a_1869 * 1.6)))), ((V)(20D)), ((V)(((1D - a_1869) * Min(1D, ((ToNum(u_1866) - 4.6) / 0.15), ((6D - ToNum(u_1866)) / 0.2))))));
return default;
}, 3, "", true)), Arr(((V)(3D)), ((V)("width:30px;height:30px;border-radius:50%;border:2px solid rgba(255,255,255,0.8);border-left-color:transparent;border-right-color:transparent;border-bottom-color:transparent;box-sizing:border-box;")), V.Null, Fn((V _arrowThis1883, int _argc1874, V i_1880, V u_1881, V s_1882, V _a1879, V[] _rest1875) => {
IC[] _ic1885 = _ic;
double d_1884 = 0;
if ((LtN(u_1881, 4.5) || GtN(u_1881, 6D))) {
return V.Null;
}
d_1884 = ((((ToNum(u_1881) - 4.5) * 2D) + (ToNum(i_1880) / 3D)) % 1D);
return Lit(ref _sh[108], _ln[108], GetC(s_1882, "x", ref _ic1885[187]), ((V)((ToNum(GetC(s_1882, "y", ref _ic1885[188])) - (30D * ToNum((GetC(s_1882, "k", ref _ic1885[189]) is var _t1886 && Truthy(_t1886) ? _t1886 : ((V)(1D)))))))), ((V)((0.6 + (d_1884 * 2.4)))), ((V)((1D - d_1884))));
return default;
}, 3, "", true)), Arr(((V)(3D)), SMOKE_46, V.Null, Fn((V _arrowThis1896, int _argc1887, V i_1893, V u_1894, V s_1895, V _a1892, V[] _rest1888) => {
IC[] _ic1898 = _ic;
double d_1897 = 0;
d_1897 = ((ToNum(u_1894) - 7.3) - (ToNum(i_1893) * 0.12));
return (((d_1897 < 0D) || (d_1897 > 0.8)) ? V.Null : Lit(ref _sh[109], _ln[109], Add(GetC(s_1895, "x", ref _ic1898[190]), ((V)(((ToNum(i_1893) - 1D) * 4D)))), ((V)(((ToNum(GetC(s_1895, "y", ref _ic1898[191])) - 30D) - (d_1897 * 24D)))), ((V)((0.6 + (d_1897 * 1.5)))), ((V)((1D - (d_1897 / 0.8))))));
return default;
}, 3, "", true))));
}, 1, "fx", true)).V, NewObj(2).Put("m", Fn((V _self1899, int _argc1900, V u_1906, V x_1907, V y_1908, V _a1905, V[] _rest1901) => {
MC[] _mc1916 = _mc;
V bt_1909 = default;
V hp_1910 = default;
double k2_1911 = 0;
if (_self1899.IsNullish) _self1899 = GlobalV;
{ V _t1912 = Call(bp_43, V.Undef, u_1906);
if (_t1912.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1912));
{ V _t1913 = Get(_t1912, "bt");
bt_1909 = _t1913; }
{ V _t1914 = Get(_t1912, "hp");
hp_1910 = _t1914; } }
if (LtN(u_1906, 3D)) {
return Lit(ref _sh[110], _ln[110], Add(x_1907, ((V)((FdLibm.Sin((((ToNum(u_1906) * System.Math.PI) * 2D) / 3D)) * 8D)))), ((V)((ToNum(y_1908) - (ToNum(hp_1910) * 5D)))), ((V)("front")), ((V)((FdLibm.Sin((ToNum(bt_1909) * System.Math.PI)) * 4D))));
}
if (LtN(u_1906, 5D)) {
return Lit(ref _sh[111], _ln[111], x_1907, ((V)((ToNum(y_1908) - (12D * FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1906, ((V)(3D)), ((V)(5D)))))))))), y_1908, Call(tw_42, V.Undef, ((V)((ToNum(u_1906) - 3D))), ((V)(10D))));
}
if (LtN(u_1906, 6D)) {
V e_1915 = default;
e_1915 = Call(seg_38, V.Undef, u_1906, ((V)(5D)), ((V)(5.4)));
return Lit(ref _sh[112], _ln[112], x_1907, y_1908, ((V)("front")), ((V)((1D - (0.06 * ToNum(e_1915))))), ((V)((1D - (0.1 * ToNum(e_1915))))), ((V)(JsStrBuf.Begin().S("brightness(").V(InvokeC(((V)((1D + (0.5 * ToNum(Call(seg_38, V.Undef, u_1906, ((V)(5D)), ((V)(6D)))))))), "toFixed", ref _mc1916[190], ((V)(2D)))).S(") saturate(1.3)").End())));
}
if (LtN(u_1906, 7D)) {
double b_1917 = 0;
b_1917 = (1D - ToNum(Call(seg_38, V.Undef, u_1906, ((V)(6D)), ((V)(6.7)))));
return Lit(ref _sh[113], _ln[113], x_1907, ((V)((ToNum(y_1908) - ToNum(Call(arc_39, V.Undef, u_1906, ((V)(6D)), ((V)(7D)), ((V)(26D))))))), y_1908, ((V)("front")), ((V)((1D + (0.15 * FdLibm.Sin((System.Math.PI * ToNum(Call(seg_38, V.Undef, u_1906, ((V)(6D)), ((V)(7D)))))))))), ((V)(((b_1917 > 0.01) ? JsStrBuf.Begin().S("brightness(").V(InvokeC(((V)((1D + (1.3 * b_1917)))), "toFixed", ref _mc1916[191], ((V)(2D)))).S(")").End() : ""))));
}
k2_1911 = (((ToNum(u_1906) - 7D) % 0.25) / 0.25);
return Lit(ref _sh[114], _ln[114], Add(x_1907, ((V)((NumTruthy((System.Math.Floor(((ToNum(u_1906) - 7D) * 4D)) % 2D)) ? 3D : (-3D))))), ((V)((ToNum(y_1908) - (FdLibm.Sin((System.Math.PI * k2_1911)) * 6D)))), ((V)("front")));
return default;
}, 3, "m", false)).Put("fx", Fn((V _arrowThis1925, int _argc1918, V p_1924, V _a1921, V _a1922, V _a1923, V[] _rest1919) => {
return Call(FX_50, V.Undef, p_1924, Arr(Arr(((V)(2D)), ((V)("width:11px;height:11px;border-radius:50%;background:radial-gradient(circle at 40% 40%,#fff6c8 0 25%,#ffb84a 55%,#ff5a2a 80%);box-shadow:0 0 6px 2px rgba(255,140,40,0.7);")), V.Null, Fn((V _arrowThis1935, int _argc1926, V i_1932, V u_1933, V s_1934, V _a1931, V[] _rest1927) => {
IC[] _ic1938 = _ic;
double q_1936 = 0;
double d_1937 = 0;
if (GtN(u_1933, 3D)) {
return V.Null;
}
q_1936 = (ToNum(Add(u_1933, ((V)((ToNum(i_1932) * 0.5))))) % 1D);
d_1937 = (NumTruthy((System.Math.Floor(ToNum(Add(u_1933, ((V)((ToNum(i_1932) * 0.5)))))) % 2D)) ? 1D : (-1D));
return Lit(ref _sh[115], _ln[115], Add(GetC(s_1934, "x", ref _ic1938[192]), ((V)((d_1937 * ((-16D) + (32D * q_1936)))))), ((V)(((ToNum(GetC(s_1934, "y", ref _ic1938[193])) - 44D) - (FdLibm.Sin((System.Math.PI * q_1936)) * 30D)))), ((V)(Min(1D, (ToNum(u_1933) / 0.2), ((3D - ToNum(u_1933)) / 0.2)))));
return default;
}, 3, "", true)), Arr(((V)(10D)), FLAME_44, V.Null, Fn((V _arrowThis1948, int _argc1939, V i_1945, V u_1946, V s_1947, V _a1944, V[] _rest1940) => {
IC[] _ic1950 = _ic;
double a_1949 = 0;
if ((LtN(u_1946, 3D) || GtN(u_1946, 5D))) {
return V.Null;
}
a_1949 = ((ToNum(u_1946) * 9D) + (((ToNum(i_1945) / 10D) * System.Math.PI) * 2D));
return Lit(ref _sh[116], _ln[116], Add(GetC(s_1947, "x", ref _ic1950[194]), ((V)((FdLibm.Cos(a_1949) * 26D)))), ((V)((((ToNum((GetC(s_1947, "gy", ref _ic1950[195]) is var _t1951 && !_t1951.IsNullish ? _t1951 : GetC(s_1947, "y", ref _ic1950[196]))) - 6D) - (ToNum(i_1945) * 4.5)) - ((ToNum(u_1946) - 3D) * 4D)))), ((V)(0.9)), ((V)((((FdLibm.Sin(a_1949) > 0D) ? 0.95 : 0.4) * Min(1D, ((ToNum(u_1946) - 3D) / 0.25), ((5D - ToNum(u_1946)) / 0.25))))));
return default;
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:70px;height:70px;border-radius:50%;background:radial-gradient(circle,rgba(255,200,90,0.9) 0 30%,rgba(255,110,40,0.5) 55%,rgba(255,80,20,0) 72%);")), V.Null, Fn((V _arrowThis1961, int _argc1952, V i_1958, V u_1959, V s_1960, V _a1957, V[] _rest1953) => {
IC[] _ic1962 = _ic;
return ((LtN(u_1959, 5D) || GtN(u_1959, 6.2)) ? V.Null : Lit(ref _sh[117], _ln[117], GetC(s_1960, "x", ref _ic1962[197]), ((V)((ToNum(GetC(s_1960, "y", ref _ic1962[198])) - 26D))), ((V)((0.6 + (ToNum(Call(seg_38, V.Undef, u_1959, ((V)(5D)), ((V)(6D)))) * 0.6)))), ((V)(Min(1D, ((ToNum(u_1959) - 5D) / 0.3), ((6.2 - ToNum(u_1959)) / 0.2))))));
}, 3, "", true)), Arr(((V)(1D)), ((V)("width:30px;height:30px;border-radius:50%;border:3px solid #ffd66b;box-sizing:border-box;box-shadow:0 0 8px #ff8a2a;")), V.Null, Fn((V _arrowThis1972, int _argc1963, V i_1969, V u_1970, V s_1971, V _a1968, V[] _rest1964) => {
IC[] _ic1974 = _ic;
double d_1973 = 0;
d_1973 = (ToNum(u_1970) - 6D);
return (((d_1973 < 0D) || (d_1973 > 0.7)) ? V.Null : Lit(ref _sh[118], _ln[118], GetC(s_1971, "x", ref _ic1974[199]), ((V)((ToNum((GetC(s_1971, "gy", ref _ic1974[200]) is var _t1975 && !_t1975.IsNullish ? _t1975 : GetC(s_1971, "y", ref _ic1974[201]))) - 26D))), ((V)((1D + (d_1973 * 6D)))), ((V)((1D - (d_1973 / 0.7))))));
return default;
}, 3, "", true)), Arr(((V)(10D)), ((V)("width:3px;height:3px;border-radius:50%;background:#ffe9a0;box-shadow:0 0 3px #ffb84a;")), V.Null, Fn((V _arrowThis1985, int _argc1976, V i_1982, V u_1983, V s_1984, V _a1981, V[] _rest1977) => {
IC[] _ic1986 = _ic;
return Call(spray_51, V.Undef, i_1982, ((V)(10D)), ((V)((ToNum(u_1983) - 6D))), GetC(s_1984, "x", ref _ic1986[202]), ((V)((ToNum((GetC(s_1984, "gy", ref _ic1986[203]) is var _t1987 && !_t1987.IsNullish ? _t1987 : GetC(s_1984, "y", ref _ic1986[204]))) - 26D))), ((V)(0.7)), ((V)(90D)), ((V)(5.6)));
}, 3, "", true))));
}, 1, "fx", true)).V);
popGlint_59 = Fn((V _arrowThis1997, int _argc1988, V g_1994, V p_1995, V X_1996, V _a1993, V[] _rest1989) => {
double o_1998 = 0;
o_1998 = Max(ToNum(Call(win_14, V.Undef, p_1995, ((V)(0.35)), ((V)(0.9)), ((V)(0.15)))), ToNum(Call(win_14, V.Undef, p_1995, ((V)(1.85)), ((V)(2.2)), ((V)(0.12)))));
if ((o_1998 <= 0D)) {
Call(show_16, V.Undef, g_1994, (false ? V.True : V.False));
return default;
}
Call(put_15, V.Undef, g_1994, X_1996, ((V)(2D)), ((V)((1D + (0.3 * FdLibm.Sin((ToNum(p_1995) * 20D)))))), ((V)(0D)), ((V)(o_1998)));
return default;
}, 3, "", true);
lyr_61 = FnTup((V _arrowThis2007, int _argc1999, V t_2005, V L_2006, V _a2003, V _a2004, V[] _rest2000) => {
MC[] _mc2017 = _mc;
V q_2008 = default;
q_2008 = InvokeC(L_2006, "find", ref _mc2017[192], Fn((V _arrowThis2016, int _argc2009, V l_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
return ((Ge(t_2005, GetI(l_2015, 0)) && Lt(t_2005, GetI(l_2015, 1))) ? V.True : V.False);
}, 1, "", true));
return (Truthy(q_2008) ? new Tup(GetI(q_2008, 2), Call(win_14, V.Undef, t_2005, GetI(q_2008, 0), GetI(q_2008, 1), ((V)(0.2))), GetI(q_2008, 3)) : Tup.Of(V.Null));
return default;
}, 2, "", true);
banner_62 = Fn((V _arrowThis2028, int _argc2018, V p_2024, V txt_2025, V c1_2026, V c2_2027, V[] _rest2019) => {
return Call(D_10, V.Undef, p_2024, ((V)(JsStrBuf.Begin().S("left:0;top:20px;width:320px;text-align:center;font-weight:700;font-size:26px;letter-spacing:1px;z-index:40;-webkit-text-stroke:4px #2a0f4f;paint-order:stroke fill;color:").V(c1_2026).S(";text-shadow:0 0 12px ").V(c2_2027).S(";display:none;").End())), txt_2025);
}, 4, "", true);
wash_63 = Fn((V _arrowThis2037, int _argc2029, V L_2035, V c_2036, V _a2033, V _a2034, V[] _rest2030) => {
return Call(D_10, V.Undef, L_2035, ((V)(JsStrBuf.Begin().S("inset:0;pointer-events:none;mix-blend-mode:screen;z-index:45;opacity:0;background:radial-gradient(ellipse 70% 90% at 50% 100%,").V(c_2036).S(",rgba(0,0,0,0) 72%);").End())));
}, 2, "", true);
beatW_64 = Fn((V _arrowThis2045, int _argc2038, V t_2044, V _a2041, V _a2042, V _a2043, V[] _rest2039) => {
return ((V)(FdLibm.Exp(((-((ToNum(t_2044) / B_34) % 1D)) * 4D))));
}, 1, "", true);
guests_66 = Fn((V _arrowThis2053, int _argc2046, V skip_2052, V _a2049, V _a2050, V _a2051, V[] _rest2047) => {
MC[] _mc2058 = _mc;
IC[] _ic2056 = _ic;
V C_2054 = default;
V seen_2055 = default;
C_2054 = Arr();
try {
C_2054 = (((GetC(GV("window", ref _ic2056[205]), "MovieNight", ref _ic2056[206]) is var _t2057 && !Truthy(_t2057) ? _t2057 : GetC(GetC(GV("window", ref _ic2056[207]), "MovieNight", ref _ic2056[208]), "cast", ref _ic2056[209])) is var _t2059 && !Truthy(_t2059) ? _t2059 : InvokeC(GetC(GV("window", ref _ic2056[210]), "MovieNight", ref _ic2056[211]), "cast", ref _mc2058[193])) is var _t2060 && Truthy(_t2060) ? _t2060 : Arr());
} catch (System.Exception _ex2061) {
V e_2062 = default;
e_2062 = Caught(_ex2061);

}
seen_2055 = NewObj(0).V;
return InvokeC(InvokeC(C_2054, "filter", ref _mc2058[195], Fn((V _arrowThis2070, int _argc2063, V c_2069, V _a2066, V _a2067, V _a2068, V[] _rest2064) => {
MC[] _mc2073 = _mc;
IC[] _ic2071 = _ic;
return ((((c_2069 is var _t2072 && !Truthy(_t2072) ? _t2072 : GetC(c_2069, "key", ref _ic2071[212])) is var _t2074 && !Truthy(_t2074) ? _t2074 : (!(Truthy(InvokeC(skip_2052, "includes", ref _mc2073[194], GetC(c_2069, "key", ref _ic2071[213])))) ? V.True : V.False)) is var _t2075 && !Truthy(_t2075) ? _t2075 : (!(Truthy(GetK(seen_2055, GetC(c_2069, "key", ref _ic2071[214])))) ? V.True : V.False)) is var _t2076 && !Truthy(_t2076) ? _t2076 : SetK(seen_2055, GetC(c_2069, "key", ref _ic2071[215]), ((V)(1D))));
}, 1, "", true)), "slice", ref _mc2058[196], ((V)(0D)), ((V)(4D)));
return default;
}, 1, "", true);
andList_67 = Fn((V _arrowThis2084, int _argc2077, V a_2083, V _a2080, V _a2081, V _a2082, V[] _rest2078) => {
MC[] _mc2085 = _mc;
return (LtN(GetLen(a_2083), 2D) ? InvokeC(a_2083, "join", ref _mc2085[197], ((V)(""))) : ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(a_2083, "slice", ref _mc2085[198], ((V)(0D)), ((V)((-1D)))), "join", ref _mc2085[199], ((V)(", ")))).S(" & ").V(GetIdx(a_2083, (ToNum(GetLen(a_2083)) - 1D))).End())));
}, 1, "", true);
POPS_69 = Arr(Arr(((V)(58D)), ((V)("bunbun")), ((V)(246D))), Arr(((V)(108D)), ((V)("finn")), ((V)(74D))), Arr(((V)(158D)), ((V)("berri")), ((V)(160D))), Arr(((V)(208D)), ((V)("drako")), ((V)(160D))), Arr(((V)(270D)), ((V)("mittens")), ((V)(160D))));
InvokeC(SM_8, "def", ref _mc2119[203], ((V)("musical")), Lit(ref _sh[121], _ln[121], mk_68, score_70, Fn((V _arrowThis2093, int _argc2086, V t_2092, V _a2089, V _a2090, V _a2091, V[] _rest2087) => {
V on_2094 = default;
double x_2095 = 0;
on_2094 = (((GeN(t_2092, 7D) && LtN(t_2092, 230D)) || (GeN(t_2092, 240D) && LtN(t_2092, 285D))) ? V.True : V.False);
if (!(Truthy(on_2094))) {
return V.Null;
}
x_2095 = (ToNum(t_2092) / B_34);
return Lit(ref _sh[120], _ln[120], ((V)(System.Math.Floor(x_2095))), ((V)((x_2095 - System.Math.Floor(x_2095)))), ((V)(1D)));
return default;
}, 1, "beat", true), InvokeC(InvokeC(Arr(Arr(((V)(6D)), ((V)("cheer"))), Arr(((V)(36D)), ((V)("cheer"))), Arr(((V)(57.2)), ((V)("laugh"))), Arr(((V)(60.5)), ((V)("cheer"))), Arr(((V)(87D)), ((V)("gasp"))), Arr(((V)(110.5)), ((V)("cheer"))), Arr(((V)(140D)), ((V)("doze"))), Arr(((V)(160.5)), ((V)("cheer"))), Arr(((V)(178D)), ((V)("wake"))), Arr(((V)(184D)), ((V)("gasp"))), Arr(((V)(196.5)), ((V)("gasp"))), Arr(((V)(206D)), ((V)("cheer"))), Arr(((V)(210.5)), ((V)("cheer"))), Arr(((V)(232D)), ((V)("hide"))), Arr(((V)(240.3)), ((V)("confetti"))), Arr(((V)(241D)), ((V)("cheer"))), Arr(((V)(252D)), ((V)("cheer"))), Arr(((V)(260.5)), ((V)("cheer"))), Arr(((V)(262D)), ((V)("confetti"))), Arr(((V)(272.5)), ((V)("cheer"))), Arr(((V)(278D)), ((V)("confetti"))), Arr(((V)(279D)), ((V)("cheer"))), Arr(((V)(285.6)), ((V)("dance")))), "concat", ref _mc2119[201], InvokeC(POPS_69, "map", ref _mc2119[200], Fn((V _arrowThis2118, int _argc2105, V _a2107, V _a2108, V _a2109, V _a2110, V[] _rest2106) => {
V t_2113 = default;
V k_2115 = default;
V x_2117 = default;
{ V _t2111 = ListOf(_a2107);
{ V _t2112 = GetIdx(_t2111, 0D);
t_2113 = _t2112; }
{ V _t2114 = GetIdx(_t2111, 1D);
k_2115 = _t2114; }
{ V _t2116 = GetIdx(_t2111, 2D);
x_2117 = _t2116; }
}
return Arr(t_2113, ((V)("pop")), k_2115, x_2117);
}, 1, "", true))), "sort", ref _mc2119[202], Fn((V _arrowThis2104, int _argc2096, V a_2102, V b_2103, V _a2100, V _a2101, V[] _rest2097) => {
return ((V)((ToNum(GetI(a_2102, 0)) - ToNum(GetI(b_2103, 0)))));
}, 2, "", true))));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
