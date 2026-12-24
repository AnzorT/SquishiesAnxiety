// movie-t4.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movie_t4_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(136);
_mc = NewMC(137);
_sh = new Shape[62];
_ln = new string[][] {
new string[] { "length" },
new string[] { "x", "y", "k", "o" },
new string[] { "y", "o" },
new string[] { "z" },
new string[] { "seed" },
new string[] { "x", "y", "v" },
new string[] { "x", "y", "v" },
new string[] { "x", "y", "v", "gy" },
new string[] { "x", "y", "v", "sx", "sh" },
new string[] { "z", "p" },
new string[] { "seed" },
new string[] { "length" },
new string[] { "x", "y", "v" },
new string[] { "x", "y", "v" },
new string[] { "x", "y", "v" },
new string[] { "t", "p", "z" },
new string[] { "length" },
new string[] { "t0", "y", "s", "v", "hit" },
new string[] { "x", "y", "r", "o" },
new string[] { "z", "p" },
new string[] { "seed" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "o" },
new string[] { "alarm" },
new string[] { "m" },
new string[] { "m", "gy" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v" },
new string[] { "z", "n", "p" },
new string[] { "seed" },
new string[] { "length" },
new string[] { "x", "y", "k", "o" },
new string[] { "sp" },
new string[] { "x", "y", "v", "r", "sh" },
new string[] { "t", "p", "z" },
new string[] { "length" },
new string[] { "x", "y", "v", "f", "o", "k", "sh" },
new string[] { "z", "p" },
new string[] { "x", "y", "v", "sy" },
new string[] { "o", "z" },
new string[] { "bg" },
new string[] { "x", "y", "v", "r", "sh", "f" },
new string[] { "p", "o" },
new string[] { "length" },
new string[] { "z", "t" },
new string[] { "x", "y", "v", "r", "sh" },
new string[] { "rgb" },
new string[] { "vol" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "to", "slide", "type", "lp", "vol", "at" },
new string[] { "ft", "f", "q", "vol", "at" },
new string[] { "to", "slide", "vol", "type" },
new string[] { "to", "slide", "vol", "type" },
new string[] { "to", "slide", "type", "lp", "vol", "at", "vib" },
new string[] { "to", "slide", "vol" },
new string[] { "to", "slide", "vol", "at", "vib" },
new string[] { "to", "slide", "vol", "at", "vib" },
new string[] { "to", "slide", "type", "lp", "vol", "at" },
new string[] { "x", "y", "r", "o" },
new string[] { "n", "ph", "amp" },
new string[] { "mk", "score", "beat", "cues" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1083 = _mc;
IC[] _ic959 = _ic;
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
double W_31 = 0;
V SPR_32 = default;
V SHIP_33 = default;
V FLAME_34 = default;
V shipN_35 = default;
V ship_36 = default;
V space_37 = default;
V planet_38 = default;
V bridge_39 = default;
V burst_40 = default;
V paint_41 = default;
V mk_42 = default;
V score_43 = default;
if (_self1.IsNullish) _self1 = GlobalV;
space_37 = Fn((V _self44, int _argc45, V L_51, V seed_52, V _a49, V _a50, V[] _rest46) => {
MC[] _mc79 = _mc;
IC[] _ic57 = _ic;
V ly_55 = default;
V streak_56 = default;
V o_54 = default;
if (_self44.IsNullish) _self44 = GlobalV;
{ V _t53 = _a49; if (_t53.IsUndef) _t53 = NewObj(0).V;
o_54 = _t53; }
Call(D_10, V.Undef, L_51, ((V)(JsStrBuf.Begin().S("inset:0;background:").V((GetC(o_54, "bg", ref _ic57[0]) is var _t58 && Truthy(_t58) ? _t58 : ((V)("radial-gradient(ellipse at 70% 40%,#1a1446,#070618 70%)")))).S(";").End())));
ly_55 = InvokeC(Arr(Arr(((V)(90D)), ((V)(0.15)), ((V)(1D))), Arr(((V)(60D)), ((V)(0.4)), ((V)(1.4))), Arr(((V)(30D)), ((V)(1D)), ((V)(1.8)))), "map", ref _mc79[2], Fn((V _arrowThis73, int _argc59, V _a61, V i_65, V _a63, V _a64, V[] _rest60) => {
MC[] _mc78 = _mc;
IC[] _ic77 = _ic;
V a_74 = default;
V b_75 = default;
V g_76 = default;
V n_68 = default;
V f_70 = default;
V s_72 = default;
{ V _t66 = ListOf(_a61);
{ V _t67 = GetIdx(_t66, 0D);
n_68 = _t67; }
{ V _t69 = GetIdx(_t66, 1D);
f_70 = _t69; }
{ V _t71 = GetIdx(_t66, 2D);
s_72 = _t71; }
}
a_74 = Call(stars_30, V.Undef, L_51, n_68, ((V)(640D)), ((V)(180D)), Add(seed_52, i_65), ((V)((Truthy(i_65) ? "#ffffff" : "#c9d4ff"))), s_72);
SetC(a_74, "_f", f_70, ref _ic77[1]);
b_75 = Call(stars_30, V.Undef, L_51, n_68, ((V)(640D)), ((V)(180D)), Add(seed_52, i_65), ((V)((Truthy(i_65) ? "#ffffff" : "#c9d4ff"))), s_72);
SetC(b_75, "_f", f_70, ref _ic77[2]);
SetC(GetC(b_75, "style", ref _ic77[3]), "left", ((V)("640px")), ref _ic77[4]);
g_76 = Call(D_10, V.Undef, L_51, ((V)("left:0;top:0;width:1280px;height:180px;")));
InvokeC(g_76, "appendChild", ref _mc78[0], a_74);
InvokeC(g_76, "appendChild", ref _mc78[1], b_75);
SetC(g_76, "_f", f_70, ref _ic77[5]);
return g_76;
return default;
}, 2, "", true));
streak_56 = Call(D_10, V.Undef, L_51, ((V)("inset:0;opacity:0;background:repeating-linear-gradient(0deg,rgba(255,255,255,0) 0 7px,rgba(220,230,255,0.6) 7px 8px,rgba(255,255,255,0) 8px 17px);")));
return NewObj(1).Put("upd", Fn((V _self80, int _argc81, V t_87, V _a84, V _a85, V _a86, V[] _rest82) => {
MC[] _mc102 = _mc;
IC[] _ic103 = _ic;
V sp_89 = default;
V wp_91 = default;
if (_self80.IsNullish) _self80 = GlobalV;
{ V _t88 = _a84; if (_t88.IsUndef) _t88 = ((V)(60D));
sp_89 = _t88; }
{ V _t90 = _a85; if (_t90.IsUndef) _t90 = ((V)(0D));
wp_91 = _t90; }
InvokeC(ly_55, "forEach", ref _mc102[4], Fn((V _arrowThis99, int _argc92, V g_98, V _a95, V _a96, V _a97, V[] _rest93) => {
MC[] _mc101 = _mc;
IC[] _ic100 = _ic;
SetC(GetC(g_98, "style", ref _ic100[7]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)((-(((ToNum(t_87) * ToNum(sp_89)) * ToNum(GetC(g_98, "_f", ref _ic100[6]))) % 640D)))), "toFixed", ref _mc101[3], ((V)(1D)))).S("px)").End())), ref _ic100[8]);
return default;
}, 1, "", true));
SetC(GetC(streak_56, "style", ref _ic103[9]), "opacity", InvokeC(((V)((ToNum(wp_91) * 0.8))), "toFixed", ref _mc102[5], ((V)(3D))), ref _ic103[10]);
SetC(GetC(streak_56, "style", ref _ic103[11]), "transform", ((V)(JsStrBuf.Begin().S("scaleX(").N((1D + (ToNum(wp_91) * 3D))).S(")").End())), ref _ic103[12]);
return default;
}, 3, "upd", false)).V;
return default;
}, 3, "space", false);
bridge_39 = Fn((V _self104, int _argc105, V L_111, V _a108, V _a109, V _a110, V[] _rest106) => {
IC[] _ic119 = _ic;
V wn_114 = default;
V sp_115 = default;
V lt_116 = default;
V act_117 = default;
V alarm_118 = default;
V o_113 = default;
if (_self104.IsNullish) _self104 = GlobalV;
{ V _t112 = _a108; if (_t112.IsUndef) _t112 = NewObj(0).V;
o_113 = _t112; }
Call(D_10, V.Undef, L_111, ((V)("inset:0;background:linear-gradient(#3a4070,#252a50);")));
wn_114 = Call(D_10, V.Undef, L_111, ((V)("left:40px;top:14px;width:240px;height:88px;border-radius:44px 44px 10px 10px;overflow:hidden;border:5px solid #8a94c8;box-sizing:border-box;")));
sp_115 = Call(space_37, V.Undef, wn_114, (GetC(o_113, "seed", ref _ic119[13]) is var _t120 && Truthy(_t120) ? _t120 : ((V)(3D))));
Call(D_10, V.Undef, L_111, ((V)("left:0;top:100px;width:320px;height:80px;background:linear-gradient(#4a5290,#2e3466);")));
Call(D_10, V.Undef, L_111, ((V)("left:0;top:100px;width:320px;height:4px;background:#9aa4d8;")));
lt_116 = Array_from(Lit(ref _sh[0], _ln[0], ((V)(12D))), Fn((V _arrowThis129, int _argc121, V __127, V i_128, V _a125, V _a126, V[] _rest122) => {
return Call(D_10, V.Undef, L_111, ((V)(JsStrBuf.Begin().S("left:").N((14D + (ToNum(i_128) * 26D))).S("px;top:112px;width:6px;height:6px;border-radius:50%;background:").V(GetIdx(SPR_32, (ToNum(i_128) % 5D))).S(";").End())));
}, 2, "", true));
act_117 = Call(D_10, V.Undef, L_111, ((V)("inset:0;")));
alarm_118 = Call(D_10, V.Undef, L_111, ((V)("inset:0;background:#ff2a4a;opacity:0;pointer-events:none;")));
return NewObj(3).Put("wn", wn_114).Put("act", act_117).Put("upd", Fn((V _self130, int _argc131, V t_137, V _a134, V _a135, V _a136, V[] _rest132) => {
MC[] _mc143 = _mc;
IC[] _ic140 = _ic;
V q_139 = default;
if (_self130.IsNullish) _self130 = GlobalV;
{ V _t138 = _a134; if (_t138.IsUndef) _t138 = NewObj(0).V;
q_139 = _t138; }
InvokeC(sp_115, "upd", ref _mc143[6], t_137, (GetC(q_139, "sp", ref _ic140[14]) is var _t141 && !_t141.IsNullish ? _t141 : ((V)(40D))), (GetC(q_139, "wp", ref _ic140[15]) is var _t142 && Truthy(_t142) ? _t142 : ((V)(0D))));
InvokeC(lt_116, "forEach", ref _mc143[8], Fn((V _arrowThis152, int _argc144, V l_150, V i_151, V _a148, V _a149, V[] _rest145) => {
MC[] _mc153 = _mc;
IC[] _ic154 = _ic;
SetC(GetC(l_150, "style", ref _ic154[16]), "opacity", InvokeC(((V)(((FdLibm.Sin(((ToNum(t_137) * 3D) + (ToNum(i_151) * 1.7))) > 0D) ? 1D : 0.3))), "toFixed", ref _mc153[7], ((V)(2D))), ref _ic154[17]);
return default;
}, 2, "", true));
SetC(GetC(alarm_118, "style", ref _ic140[19]), "opacity", InvokeC(((V)((ToNum((GetC(q_139, "alarm", ref _ic140[18]) is var _t155 && Truthy(_t155) ? _t155 : ((V)(0D)))) * (0.18 + (0.14 * FdLibm.Sin((ToNum(t_137) * 8D))))))), "toFixed", ref _mc143[9], ((V)(3D))), ref _ic140[20]);
return default;
}, 2, "upd", false)).V;
return default;
}, 2, "bridge", false);
mk_42 = Fn((V _self156, int _argc157, V _a159, V _a160, V _a161, V _a162, V[] _rest158) => {
MC[] _mc234 = _mc;
V S_163 = default;
if (_self156.IsNullish) _self156 = GlobalV;
S_163 = Arr();
PushC(S_163, ref _mc234[15], NewObj(5).Put("a", ((V)(0D))).Put("b", ((V)(25D))).Put("rgb", ((V)("255,190,140"))).Put("lit", Fn((V _arrowThis171, int _argc164, V t_170, V _a167, V _a168, V _a169, V[] _rest165) => {
return ((V)((0.7 + ((GtN(t_170, 9D) && LtN(t_170, 14D)) ? 0.4 : 0D))));
}, 1, "lit", true)).Put("mk", Fn((V _self172, int _argc173, V L_179, V _a176, V _a177, V _a178, V[] _rest174) => {
MC[] _mc197 = _mc;
V sky_180 = default;
V st_181 = default;
V cam_182 = default;
V gnd_183 = default;
V sh_184 = default;
V cnt_185 = default;
V crew_186 = default;
V sp_187 = default;
V smoke_188 = default;
if (_self172.IsNullish) _self172 = GlobalV;
sky_180 = Call(D_10, V.Undef, L_179, ((V)("inset:0;")));
st_181 = Call(stars_30, V.Undef, L_179, ((V)(80D)), ((V)(320D)), ((V)(180D)), ((V)(5D)), ((V)("#fff")), ((V)(1.2)));
cam_182 = Call(D_10, V.Undef, L_179, ((V)("inset:0;")));
gnd_183 = Call(D_10, V.Undef, cam_182, ((V)("left:-20px;top:150px;width:360px;height:60px;background:linear-gradient(#6a5a8a,#3a2e5a);")));
Call(D_10, V.Undef, cam_182, ((V)("left:200px;top:40px;width:14px;height:112px;background:repeating-linear-gradient(45deg,#c8443a 0 6px,#e8e0d8 6px 12px);")));
Call(D_10, V.Undef, cam_182, ((V)("left:186px;top:60px;width:30px;height:4px;background:#8a8a9a;")));
sh_184 = Call(shipN_35, V.Undef, cam_182);
cnt_185 = Call(D_10, V.Undef, L_179, ((V)("left:0;top:18px;width:320px;text-align:center;font-size:44px;font-weight:700;color:#fff;text-shadow:0 3px 0 #3a1a5c;z-index:40;")), ((V)("")));
crew_186 = InvokeC(Arr(((V)("zappi")), ((V)("twinkle")), ((V)("nimbo"))), "map", ref _mc197[10], Fn((V _arrowThis196, int _argc189, V k_195, V _a192, V _a193, V _a194, V[] _rest190) => {
return Call(actor_17, V.Undef, cam_182, k_195, ((V)((W_31 - 8D))));
}, 1, "", true));
sp_187 = Call(bub_21, V.Undef, L_179);
smoke_188 = Call(parts_23, V.Undef, cam_182, ((V)(14D)), ((V)("width:30px;height:30px;border-radius:50%;background:#e8e4f0;z-index:9;")), V.Null, Fn((V _arrowThis206, int _argc198, V i_204, V t_205, V _a202, V _a203, V[] _rest199) => {
double d_207 = 0;
double s_208 = 0;
d_207 = ((ToNum(t_205) - 9D) - ((ToNum(i_204) % 7D) * 0.1));
if ((d_207 < 0D)) {
return V.Null;
}
s_208 = (NumTruthy((ToNum(i_204) % 2D)) ? 1D : (-1D));
return Lit(ref _sh[1], _ln[1], ((V)((160D + (s_208 * (10D + ((d_207 * 40D) * (1D + ((ToNum(i_204) % 3D) * 0.4)))))))), ((V)((148D - (d_207 * 4D)))), ((V)((0.6 + (d_207 * 0.6)))), ((V)((0.9 * (1D - ToNum(Call(P_11, V.Undef, ((V)(d_207)), ((V)(1D)), ((V)(5D)))))))));
return default;
}, 2, "", true));
return Fn((V _arrowThis216, int _argc209, V t_215, V _a212, V _a213, V _a214, V[] _rest210) => {
MC[] _mc223 = _mc;
IC[] _ic222 = _ic;
V up_217 = default;
V sk_218 = default;
double shk_219 = 0;
V c_220 = default;
double f_221 = 0;
up_217 = Call(kf_13, V.Undef, t_215, Arr(Arr(((V)(10D)), ((V)(0D))), Arr(((V)(16D)), ((V)(260D))), Arr(((V)(25D)), ((V)(600D)))), GetC(E_12, "in", ref _ic222[21]));
sk_218 = Call(P_11, V.Undef, t_215, ((V)(12D)), ((V)(22D)));
SetC(GetC(sky_180, "style", ref _ic222[22]), "background", ((V)(JsStrBuf.Begin().S("linear-gradient(hsl(").V(Call(lerp_29, V.Undef, ((V)(220D)), ((V)(240D)), sk_218)).S(",60%,").V(Call(lerp_29, V.Undef, ((V)(62D)), ((V)(6D)), sk_218)).S("%),hsl(").V(Call(lerp_29, V.Undef, ((V)(25D)), ((V)(250D)), sk_218)).S(",").V(Call(lerp_29, V.Undef, ((V)(80D)), ((V)(40D)), sk_218)).S("%,").V(Call(lerp_29, V.Undef, ((V)(78D)), ((V)(10D)), sk_218)).S("%))").End())), ref _ic222[23]);
SetC(GetC(st_181, "style", ref _ic222[24]), "opacity", InvokeC(sk_218, "toFixed", ref _mc223[11], ((V)(2D))), ref _ic222[25]);
SetC(GetC(cam_182, "style", ref _ic222[26]), "transform", ((V)(JsStrBuf.Begin().S("translateY(").V(InvokeC(((V)(Min(ToNum(up_217), 220D))), "toFixed", ref _mc223[12], ((V)(1D)))).S("px)").End())), ref _ic222[27]);
shk_219 = ((GtN(t_215, 9D) && LtN(t_215, 18D)) ? (FdLibm.Sin((ToNum(t_215) * 60D)) * 1.2) : 0D);
Call(ship_36, V.Undef, sh_184, ((V)((160D + shk_219))), ((V)(((110D - Min(ToNum(up_217), 220D)) - (Max(0D, (ToNum(up_217) - 220D)) * 0.2)))), ((V)(1D)), ((V)((-90D))), ((V)((GtN(t_215, 8.6) ? 1D : 0D))), t_215);
Call(smoke_188, V.Undef, t_215);
InvokeC(crew_186, "forEach", ref _mc223[13], Fn((V _arrowThis232, int _argc224, V n_230, V i_231, V _a228, V _a229, V[] _rest225) => {
double a_233 = 0;
a_233 = (0.6 + (ToNum(i_231) * 1.2));
Call(pose_18, V.Undef, n_230, (LtN(t_215, (a_233 + 2.2)) ? Call(go_19, V.Undef, t_215, Arr(Arr(((V)(0D)), ((V)(((-20D) - (ToNum(i_231) * 30D))))), Arr(((V)((a_233 + 1.6))), ((V)((150D + (ToNum(i_231) * 4D))))), Arr(((V)((a_233 + 2.2))), ((V)(158D)), ((V)(140D)))), Lit(ref _sh[2], _ln[2], ((V)(150D)), ((V)((GtN(t_215, (a_233 + 1.6)) ? (1D - ToNum(Call(P_11, V.Undef, t_215, ((V)((a_233 + 1.6))), ((V)((a_233 + 2.2)))))) : 1D))))) : V.Null));
return default;
}, 2, "", true));
c_220 = ((V)(((GeN(t_215, 5.6) && LtN(t_215, 8.6)) ? ToStrS(((V)((3D - System.Math.Floor((ToNum(t_215) - 5.6)))))) : ((GeN(t_215, 8.6) && LtN(t_215, 10D)) ? "BLAST OFF!" : ""))));
if (!SEq(GetC(cnt_185, "textContent", ref _ic222[28]), c_220)) {
SetC(cnt_185, "textContent", c_220, ref _ic222[29]);
}
SetC(GetC(cnt_185, "style", ref _ic222[30]), "fontSize", ((V)((GtN(GetLen(c_220), 2D) ? "30px" : "44px"))), ref _ic222[31]);
f_221 = ((ToNum(t_215) - 5.6) % 1D);
SetC(GetC(cnt_185, "style", ref _ic222[32]), "transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(((V)((1D + (0.3 * FdLibm.Exp(((-f_221) * 6D)))))), "toFixed", ref _mc223[14], ((V)(3D)))).S(")").End())), ref _ic222[33]);
Call(lines_22, V.Undef, sp_187, t_215, Arr(Arr(((V)(0.4)), ((V)(3.2)), ((V)("All aboard, crew!")), ((V)("z")))), Lit(ref _sh[3], _ln[3], Arr(((V)(60D)), ((V)(100D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[19], NewObj(4).Put("a", ((V)(25D))).Put("b", ((V)(50D))).Put("rgb", ((V)("150,170,255"))).Put("mk", Fn((V _self235, int _argc236, V L_242, V _a239, V _a240, V _a241, V[] _rest237) => {
IC[] _ic257 = _ic;
V @out_243 = default;
V sp0_244 = default;
V pl_245 = default;
V pl2_246 = default;
V sh_247 = default;
V inn_248 = default;
V B_249 = default;
V z_250 = default;
V tw_251 = default;
V nb_252 = default;
V pp_253 = default;
V sp_254 = default;
V box_255 = default;
V lid_256 = default;
if (_self235.IsNullish) _self235 = GlobalV;
@out_243 = Call(D_10, V.Undef, L_242, ((V)("inset:0;")));
sp0_244 = Call(space_37, V.Undef, @out_243, ((V)(7D)));
pl_245 = Call(planet_38, V.Undef, @out_243, ((V)(60D)), ((V)("radial-gradient(circle at 35% 35%,#ffd0a0,#e0703a 70%)")), ((V)("#ffe0b0")));
pl2_246 = Call(planet_38, V.Undef, @out_243, ((V)(26D)), ((V)("radial-gradient(circle at 35% 35%,#c0f0ff,#3a8ac0 70%)")));
sh_247 = Call(shipN_35, V.Undef, @out_243);
inn_248 = Call(D_10, V.Undef, L_242, ((V)("inset:0;display:none;")));
B_249 = Call(bridge_39, V.Undef, inn_248, Lit(ref _sh[4], _ln[4], ((V)(9D))));
z_250 = Call(actor_17, V.Undef, GetC(B_249, "act", ref _ic257[34]), ((V)("zappi")), ((V)((W_31 + 4D))));
tw_251 = Call(actor_17, V.Undef, GetC(B_249, "act", ref _ic257[35]), ((V)("twinkle")), ((V)(W_31)));
nb_252 = Call(actor_17, V.Undef, GetC(B_249, "act", ref _ic257[36]), ((V)("nimbo")), ((V)(W_31)));
pp_253 = Call(actor_17, V.Undef, GetC(B_249, "act", ref _ic257[37]), ((V)("pip")), ((V)((W_31 - 4D))));
sp_254 = Call(bub_21, V.Undef, L_242);
box_255 = Call(D_10, V.Undef, GetC(B_249, "act", ref _ic257[38]), ((V)("left:236px;top:120px;width:44px;height:36px;z-index:6;background:repeating-linear-gradient(90deg,#c8a06a 0 10px,#b8905a 10px 12px);border:2px solid #6a4a2a;box-sizing:border-box;")));
lid_256 = Call(D_10, V.Undef, GetC(B_249, "act", ref _ic257[39]), ((V)("left:0;top:0;width:48px;height:8px;background:#a8804a;border:2px solid #6a4a2a;box-sizing:border-box;z-index:7;display:none;")));
return Fn((V _arrowThis265, int _argc258, V t_264, V _a261, V _a262, V _a263, V[] _rest259) => {
MC[] _mc270 = _mc;
IC[] _ic271 = _ic;
V io_266 = default;
double u_267 = 0;
double rat_268 = 0;
V op_269 = default;
io_266 = (GeN(t_264, 7D) ? V.True : V.False);
Call(show_16, V.Undef, @out_243, (!(Truthy(io_266)) ? V.True : V.False));
Call(show_16, V.Undef, inn_248, io_266);
if (!(Truthy(io_266))) {
InvokeC(sp0_244, "upd", ref _mc270[16], t_264, ((V)(90D)));
Call(put_15, V.Undef, pl_245, ((V)((300D - (ToNum(t_264) * 22D)))), ((V)(50D)), ((V)(1D)), ((V)(0D)), ((V)(1D)));
Call(put_15, V.Undef, pl2_246, ((V)((360D - (ToNum(t_264) * 40D)))), ((V)(130D)), ((V)(1D)), ((V)(0D)), ((V)(1D)));
Call(ship_36, V.Undef, sh_247, ((V)((90D + (ToNum(t_264) * 8D)))), ((V)((92D + (FdLibm.Sin((ToNum(t_264) * 1.5)) * 6D)))), ((V)(0.9)), ((V)((FdLibm.Sin((ToNum(t_264) * 1.5)) * 3D))), ((V)(1D)), t_264);
return default;
}
u_267 = (ToNum(t_264) - 7D);
InvokeC(B_249, "upd", ref _mc270[17], t_264);
Call(pose_18, V.Undef, z_250, Lit(ref _sh[5], _ln[5], ((V)(160D)), ((V)(158D)), ((V)("front"))));
Call(pose_18, V.Undef, tw_251, Lit(ref _sh[6], _ln[6], ((V)(82D)), ((V)(158D)), ((V)((((u_267 > 8.4) && (u_267 < 11D)) ? "right" : "front")))));
Call(pose_18, V.Undef, nb_252, Lit(ref _sh[7], _ln[7], ((V)(112D)), ((V)((140D + (FdLibm.Sin((ToNum(t_264) * 2D)) * 3D)))), ((V)((((u_267 > 8.4) && (u_267 < 11D)) ? "right" : "front"))), ((V)(158D))));
rat_268 = (((u_267 > 3D) && (u_267 < 8.6)) ? ((FdLibm.Sin((ToNum(t_264) * 50D)) * 2D) * (0.4 + (0.6 * System.Math.Abs(FdLibm.Sin((ToNum(t_264) * 2D)))))) : 0D);
SetC(GetC(box_255, "style", ref _ic271[40]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)(rat_268)), "toFixed", ref _mc270[18], ((V)(1D)))).S("px)").End())), ref _ic271[41]);
op_269 = Call(P_11, V.Undef, ((V)(u_267)), ((V)(8.6)), ((V)(9D)));
if (GtN(op_269, 0D)) {
double d_272 = 0;
d_272 = (u_267 - 8.6);
Call(put_15, V.Undef, lid_256, ((V)((258D + (d_272 * 30D)))), ((V)(((120D - (d_272 * 60D)) + ((d_272 * d_272) * 60D)))), ((V)(1D)), ((V)((d_272 * 300D))), ((V)((1D - ToNum(Call(P_11, V.Undef, ((V)(d_272)), ((V)(1.2)), ((V)(1.6))))))));
} else {
Call(show_16, V.Undef, lid_256, (false ? V.True : V.False));
}
Call(pose_18, V.Undef, pp_253, ((u_267 > 8.6) ? Lit(ref _sh[8], _ln[8], ((V)(258D)), ((V)((132D - (FdLibm.Sin((System.Math.PI * ToNum(Call(P_11, V.Undef, ((V)(u_267)), ((V)(8.6)), ((V)(9.4)))))) * 14D)))), ((V)("front")), ((V)((1D + (0.08 * FdLibm.Sin((u_267 * 9D)))))), (false ? V.True : V.False)) : V.Null));
Call(lines_22, V.Undef, sp_254, ((V)(u_267)), Arr(Arr(((V)(0.6)), ((V)(3.6)), ((V)("Course set for Planet Sprinkle.")), ((V)("z"))), Arr(((V)(8.9)), ((V)(11D)), ((V)("Surprise!")), ((V)("p"))), Arr(((V)(11.4)), ((V)(14D)), ((V)("A stowaway?!")), ((V)("z"))), Arr(((V)(14.4)), ((V)(17.6)), ((V)("Can I come? Pleeease?")), ((V)("p")))), Lit(ref _sh[9], _ln[9], Arr(((V)(160D)), ((V)(104D))), Arr(((V)(258D)), ((V)(86D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[25], NewObj(4).Put("a", ((V)(50D))).Put("b", ((V)(70D))).Put("rgb", ((V)("255,160,210"))).Put("mk", Fn((V _self273, int _argc274, V L_280, V _a277, V _a278, V _a279, V[] _rest275) => {
IC[] _ic292 = _ic;
V inn_281 = default;
V B_282 = default;
V z_283 = default;
V tw_284 = default;
V pp_285 = default;
V sp_286 = default;
V holo_287 = default;
V sl_288 = default;
V @out_289 = default;
V sp0_290 = default;
V sh_291 = default;
if (_self273.IsNullish) _self273 = GlobalV;
inn_281 = Call(D_10, V.Undef, L_280, ((V)("inset:0;")));
B_282 = Call(bridge_39, V.Undef, inn_281, Lit(ref _sh[10], _ln[10], ((V)(11D))));
z_283 = Call(actor_17, V.Undef, GetC(B_282, "act", ref _ic292[42]), ((V)("zappi")), ((V)((W_31 + 4D))));
tw_284 = Call(actor_17, V.Undef, GetC(B_282, "act", ref _ic292[43]), ((V)("twinkle")), ((V)(W_31)));
pp_285 = Call(actor_17, V.Undef, GetC(B_282, "act", ref _ic292[44]), ((V)("pip")), ((V)((W_31 - 8D))));
sp_286 = Call(bub_21, V.Undef, L_280);
holo_287 = Call(D_10, V.Undef, GetC(B_282, "wn", ref _ic292[45]), ((V)("left:84px;top:8px;width:62px;height:62px;border-radius:50%;")));
sl_288 = Array_from(Lit(ref _sh[11], _ln[11], ((V)(14D))), Fn((V _arrowThis301, int _argc293, V __299, V i_300, V _a297, V _a298, V[] _rest294) => {
return Call(D_10, V.Undef, holo_287, ((V)(JsStrBuf.Begin().S("left:").N((10D + ((ToNum(i_300) * 37D) % 42D))).S("px;top:").N((8D + ((ToNum(i_300) * 23D) % 44D))).S("px;width:5px;height:2px;border-radius:1px;background:").V(GetIdx(SPR_32, (ToNum(i_300) % 5D))).S(";transform:rotate(").N((ToNum(i_300) * 47D)).S("deg);").End())));
}, 2, "", true));
@out_289 = Call(D_10, V.Undef, L_280, ((V)("inset:0;display:none;")));
sp0_290 = Call(space_37, V.Undef, @out_289, ((V)(13D)));
sh_291 = Call(shipN_35, V.Undef, @out_289);
return Fn((V _arrowThis309, int _argc302, V t_308, V _a305, V _a306, V _a307, V[] _rest303) => {
MC[] _mc314 = _mc;
IC[] _ic315 = _ic;
V w_310 = default;
double u_311 = 0;
V wp_312 = default;
w_310 = (GeN(t_308, 11D) ? V.True : V.False);
Call(show_16, V.Undef, inn_281, (!(Truthy(w_310)) ? V.True : V.False));
Call(show_16, V.Undef, @out_289, w_310);
if (!(Truthy(w_310))) {
double fd_313 = 0;
InvokeC(B_282, "upd", ref _mc314[20], t_308);
fd_313 = (0.35 + (0.25 * FdLibm.Sin((ToNum(t_308) * 3D))));
SetC(GetC(holo_287, "style", ref _ic315[46]), "background", ((V)(JsStrBuf.Begin().S("radial-gradient(circle at 35% 35%,hsl(330,").N((30D * fd_313)).S("%,").N((60D + (10D * fd_313))).S("%),hsl(330,").N((20D * fd_313)).S("%,30%) 75%)").End())), ref _ic315[47]);
SetC(GetC(holo_287, "style", ref _ic315[48]), "boxShadow", ((V)(JsStrBuf.Begin().S("0 0 14px 3px rgba(255,150,210,").V(InvokeC(((V)((0.3 * fd_313))), "toFixed", ref _mc314[21], ((V)(2D)))).S(")").End())), ref _ic315[49]);
InvokeC(sl_288, "forEach", ref _mc314[23], Fn((V _arrowThis324, int _argc316, V s_322, V i_323, V _a320, V _a321, V[] _rest317) => {
MC[] _mc325 = _mc;
IC[] _ic326 = _ic;
SetC(GetC(s_322, "style", ref _ic326[50]), "opacity", InvokeC(((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_308) * 5D))), i_323))) > 0.3) ? 0.9 : 0.15))), "toFixed", ref _mc325[22], ((V)(2D))), ref _ic326[51]);
return default;
}, 2, "", true));
Call(pose_18, V.Undef, z_283, Lit(ref _sh[12], _ln[12], ((V)(160D)), ((V)(158D)), ((V)(((GtN(t_308, 6.5) && LtN(t_308, 7.5)) ? "front" : "back")))));
Call(pose_18, V.Undef, tw_284, Lit(ref _sh[13], _ln[13], ((V)(92D)), ((V)(158D)), ((V)("front"))));
Call(pose_18, V.Undef, pp_285, Lit(ref _sh[14], _ln[14], ((V)(236D)), ((V)(158D)), ((V)("front"))));
Call(lines_22, V.Undef, sp_286, t_308, Arr(Arr(((V)(1D)), ((V)(5.2)), ((V)("Planet Sprinkle\u2019s candy core is fading!")), ((V)("t"))), Arr(((V)(5.6)), ((V)(7.4)), ((V)("Oh no!")), ((V)("p"))), Arr(((V)(7.6)), ((V)(10.6)), ((V)("Full speed ahead!")), ((V)("z")))), Lit(ref _sh[15], _ln[15], Arr(((V)(92D)), ((V)(104D))), Arr(((V)(236D)), ((V)(108D))), Arr(((V)(160D)), ((V)(104D)))));
return default;
}
u_311 = (ToNum(t_308) - 11D);
wp_312 = Call(P_11, V.Undef, ((V)(u_311)), ((V)(0.5)), ((V)(3D)));
InvokeC(sp0_290, "upd", ref _mc314[24], t_308, ((V)((90D + (ToNum(wp_312) * 900D)))), wp_312);
Call(ship_36, V.Undef, sh_291, ((V)((160D + ((FdLibm.Sin((u_311 * 30D)) * ToNum(wp_312)) * 1.5)))), ((V)(90D)), ((V)((1D + (ToNum(wp_312) * 0.1)))), ((V)(0D)), ((V)(1D)), t_308);
Call(sp_286, V.Undef, V.Null);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[30], NewObj(5).Put("a", ((V)(70D))).Put("b", ((V)(105D))).Put("rgb", ((V)("170,180,255"))).Put("lit", Fn((V _arrowThis334, int _argc327, V t_333, V _a330, V _a331, V _a332, V[] _rest328) => {
return ((V)(0.6));
}, 1, "lit", true)).Put("mk", Fn((V _self335, int _argc336, V L_342, V _a339, V _a340, V _a341, V[] _rest337) => {
MC[] _mc368 = _mc;
V sp0_343 = default;
V sh_344 = default;
V sp_345 = default;
V r_346 = default;
V AS_347 = default;
V zz_348 = default;
if (_self335.IsNullish) _self335 = GlobalV;
sp0_343 = Call(space_37, V.Undef, L_342, ((V)(17D)));
sh_344 = Call(shipN_35, V.Undef, L_342);
sp_345 = Call(bub_21, V.Undef, L_342);
r_346 = Call(rnd_27, V.Undef, ((V)(99D)));
AS_347 = Array_from(Lit(ref _sh[16], _ln[16], ((V)(12D))), Fn((V _arrowThis357, int _argc349, V __355, V i_356, V _a353, V _a354, V[] _rest350) => {
return Lit(ref _sh[17], _ln[17], ((V)((2D + (ToNum(i_356) * 2.6)))), ((V)((30D + (ToNum(Call(r_346, V.Undef)) * 120D)))), ((V)((18D + (ToNum(Call(r_346, V.Undef)) * 22D)))), ((V)((90D + (ToNum(Call(r_346, V.Undef)) * 60D)))), ((V)((GeN(i_356, 4D) ? ((2D + (ToNum(i_356) * 2.6)) + (((330D - 160D) / (90D + (ToNum(Call(r_346, V.Undef)) * 0D))) * 0D)) : (-1D)))));
}, 2, "", true));
InvokeC(AS_347, "forEach", ref _mc368[26], Fn((V _arrowThis366, int _argc358, V a_364, V i_365, V _a362, V _a363, V[] _rest359) => {
IC[] _ic367 = _ic;
SetC(a_364, "n", Call(D_10, V.Undef, L_342, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").V(GetC(a_364, "s", ref _ic367[52])).S("px;height:").V(GetC(a_364, "s", ref _ic367[53])).S("px;border-radius:46% 54% 50% 50%/52% 46% 54% 48%;background:radial-gradient(circle at 35% 30%,#b0a8b8,#6a6070 60%,#4a4252);box-shadow:inset -3px -3px 0 rgba(0,0,0,0.25);display:none;z-index:8;").End()))), ref _ic367[54]);
SetC(a_364, "hx", ((V)((210D + ((ToNum(i_365) % 3D) * 30D)))), ref _ic367[55]);
SetC(a_364, "th", Add(GetC(a_364, "t0", ref _ic367[56]), ((V)(((340D - ToNum(GetC(a_364, "hx", ref _ic367[57]))) / ToNum(GetC(a_364, "v", ref _ic367[58])))))), ref _ic367[59]);
SetC(a_364, "b", (GeN(i_365, 4D) ? Call(burst_40, V.Undef, L_342, ((V)(16D)), GetC(a_364, "hx", ref _ic367[60]), GetC(a_364, "y", ref _ic367[61]), GetC(a_364, "th", ref _ic367[62]), ((V)((ToNum(GetC(a_364, "s", ref _ic367[63])) / 30D)))) : V.Null), ref _ic367[64]);
return default;
}, 2, "", true));
Call(paint_41, V.Undef, L_342);
zz_348 = Call(parts_23, V.Undef, L_342, ((V)(6D)), ((V)("width:26px;height:2px;border-radius:1px;background:#a6f06a;box-shadow:0 0 4px #a6f06a;z-index:9;")), V.Null, Fn((V _arrowThis377, int _argc369, V i_375, V t_376, V _a373, V _a374, V[] _rest370) => {
IC[] _ic382 = _ic;
V a_378 = default;
double d_379 = 0;
double u_380 = 0;
double sy_381 = 0;
a_378 = GetIdx(AS_347, (4D + (ToNum(i_375) * 1D)));
if (!(Truthy(a_378))) {
return V.Null;
}
d_379 = (ToNum(GetC(a_378, "th", ref _ic382[65])) - ToNum(t_376));
if (((d_379 < 0D) || (d_379 > 0.35))) {
return V.Null;
}
u_380 = (1D - (d_379 / 0.35));
sy_381 = (90D + (FdLibm.Sin((ToNum(GetC(a_378, "th", ref _ic382[66])) * 1.3)) * 26D));
return Lit(ref _sh[18], _ln[18], Call(lerp_29, V.Undef, ((V)(200D)), GetC(a_378, "hx", ref _ic382[67]), ((V)(u_380))), Call(lerp_29, V.Undef, ((V)(sy_381)), GetC(a_378, "y", ref _ic382[68]), ((V)(u_380))), ((V)((FdLibm.Atan2((ToNum(GetC(a_378, "y", ref _ic382[69])) - sy_381), (ToNum(GetC(a_378, "hx", ref _ic382[70])) - 200D)) * 57D))), ((V)(1D)));
return default;
}, 2, "", true));
return Fn((V _arrowThis390, int _argc383, V t_389, V _a386, V _a387, V _a388, V[] _rest384) => {
MC[] _mc392 = _mc;
double sy_391 = 0;
InvokeC(sp0_343, "upd", ref _mc392[27], t_389, ((V)(120D)));
sy_391 = ((90D + (FdLibm.Sin((ToNum(t_389) * 1.3)) * 26D)) + ((GtN(t_389, 4.6) && LtN(t_389, 5.6)) ? ((-FdLibm.Sin(((ToNum(t_389) - 4.6) * System.Math.PI))) * 24D) : 0D));
Call(ship_36, V.Undef, sh_344, ((V)(150D)), ((V)(sy_391)), ((V)(0.9)), ((V)((FdLibm.Cos((ToNum(t_389) * 1.3)) * 8D))), ((V)(1D)), t_389);
InvokeC(AS_347, "forEach", ref _mc392[29], Fn((V _arrowThis400, int _argc393, V a_399, V _a396, V _a397, V _a398, V[] _rest394) => {
MC[] _mc407 = _mc;
IC[] _ic403 = _ic;
double d_401 = 0;
double x_402 = 0;
d_401 = (ToNum(t_389) - ToNum(GetC(a_399, "t0", ref _ic403[71])));
x_402 = (340D - (d_401 * ToNum(GetC(a_399, "v", ref _ic403[72]))));
if (Truthy(((((d_401 < 0D) ? V.True : V.False) is var _t405 && Truthy(_t405) ? _t405 : (GetC(a_399, "b", ref _ic403[73]) is var _t404 && !Truthy(_t404) ? _t404 : (Ge(t_389, GetC(a_399, "th", ref _ic403[74])) ? V.True : V.False))) is var _t406 && Truthy(_t406) ? _t406 : ((x_402 < (-40D)) ? V.True : V.False)))) {
Call(show_16, V.Undef, GetC(a_399, "n", ref _ic403[75]), (false ? V.True : V.False));
} else {
Call(put_15, V.Undef, GetC(a_399, "n", ref _ic403[76]), ((V)(x_402)), GetC(a_399, "y", ref _ic403[77]), ((V)(1D)), ((V)((d_401 * 60D))), ((V)(1D)));
}
if (Truthy(GetC(a_399, "b", ref _ic403[78]))) {
InvokeC(a_399, "b", ref _mc407[28], t_389);
}
return default;
}, 1, "", true));
Call(zz_348, V.Undef, t_389);
Call(lines_22, V.Undef, sp_345, t_389, Arr(Arr(((V)(10D)), ((V)(13.6)), ((V)("Zap \u2019em into sprinkles!")), ((V)("z"))), Arr(((V)(30D)), ((V)(33.6)), ((V)("Yeah! We made it!")), ((V)("p")))), Lit(ref _sh[19], _ln[19], Arr(((V)(150D)), ((V)((sy_391 - 34D)))), Arr(((V)(150D)), ((V)((sy_391 - 34D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[35], NewObj(4).Put("a", ((V)(105D))).Put("b", ((V)(130D))).Put("rgb", ((V)("255,120,120"))).Put("mk", Fn((V _self408, int _argc409, V L_415, V _a412, V _a413, V _a414, V[] _rest410) => {
MC[] _mc435 = _mc;
IC[] _ic426 = _ic;
V B_416 = default;
V eng_417 = default;
V gau_418 = default;
V smoke_419 = default;
V stm_420 = default;
V nb_421 = default;
V z_422 = default;
V pp_423 = default;
V sp_424 = default;
V drz_425 = default;
if (_self408.IsNullish) _self408 = GlobalV;
B_416 = Call(bridge_39, V.Undef, L_415, Lit(ref _sh[20], _ln[20], ((V)(21D))));
SetC(GetC(GetC(B_416, "wn", ref _ic426[79]), "style", ref _ic426[80]), "display", ((V)("none")), ref _ic426[81]);
Call(D_10, V.Undef, L_415, ((V)("left:0;top:0;width:320px;height:100px;background:repeating-linear-gradient(90deg,#3a4070 0 30px,#343a66 30px 32px);")));
eng_417 = Call(D_10, V.Undef, L_415, ((V)("left:186px;top:50px;width:90px;height:106px;border-radius:20px 20px 6px 6px;background:linear-gradient(90deg,#8a94c8,#c8d0f0 40%,#6a74a8);border:3px solid #3a4070;box-sizing:border-box;")));
gau_418 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc435[31], Fn((V _arrowThis434, int _argc427, V i_433, V _a430, V _a431, V _a432, V[] _rest428) => {
return Call(D_10, V.Undef, eng_417, ((V)(JsStrBuf.Begin().S("left:").N((12D + (ToNum(i_433) * 24D))).S("px;top:18px;width:16px;height:16px;border-radius:50%;border:2px solid #3a4070;box-sizing:border-box;").End())));
}, 1, "", true));
smoke_419 = Call(parts_23, V.Undef, L_415, ((V)(10D)), ((V)("width:18px;height:18px;border-radius:50%;background:#5a5a6a;z-index:6;")), V.Null, Fn((V _arrowThis444, int _argc436, V i_442, V t_443, V _a440, V _a441, V[] _rest437) => {
double a_445 = 0;
if (GtN(t_443, 15D)) {
return V.Null;
}
a_445 = (((ToNum(t_443) * 0.6) + (ToNum(i_442) / 10D)) % 1D);
return Lit(ref _sh[21], _ln[21], ((V)((231D + (FdLibm.Sin(ToNum(Add(((V)((a_445 * 6D))), i_442))) * 10D)))), ((V)((48D - (a_445 * 50D)))), ((V)((0.6 + a_445))), ((V)((0.7 * FdLibm.Sin((System.Math.PI * a_445))))));
return default;
}, 2, "", true));
stm_420 = Call(parts_23, V.Undef, L_415, ((V)(12D)), ((V)("width:16px;height:16px;border-radius:50%;background:#ffffff;z-index:7;")), V.Null, Fn((V _arrowThis454, int _argc446, V i_452, V t_453, V _a450, V _a451, V[] _rest447) => {
double d_455 = 0;
double a_456 = 0;
d_455 = ((ToNum(t_453) - 10D) - ((ToNum(i_452) % 6D) * 0.15));
if (((d_455 < 0D) || (d_455 > 6D))) {
return V.Null;
}
a_456 = ((d_455 * 0.5) % 1D);
return Lit(ref _sh[22], _ln[22], ((V)((231D + (FdLibm.Sin(ToNum(Add(((V)((a_456 * 5D))), i_452))) * 18D)))), ((V)((60D - (a_456 * 60D)))), ((V)((0.5 + (a_456 * 1.4)))), ((V)((0.75 * (1D - a_456)))));
return default;
}, 2, "", true));
nb_421 = Call(actor_17, V.Undef, GetC(B_416, "act", ref _ic426[82]), ((V)("nimbo")), ((V)((W_31 + 4D))));
z_422 = Call(actor_17, V.Undef, GetC(B_416, "act", ref _ic426[83]), ((V)("zappi")), ((V)(W_31)));
pp_423 = Call(actor_17, V.Undef, GetC(B_416, "act", ref _ic426[84]), ((V)("pip")), ((V)((W_31 - 6D))));
sp_424 = Call(bub_21, V.Undef, L_415);
drz_425 = Call(parts_23, V.Undef, GetC(B_416, "act", ref _ic426[85]), ((V)(14D)), ((V)("width:1.5px;height:7px;border-radius:1px;background:#8fd4ff;z-index:9;")), V.Null, Fn((V _arrowThis465, int _argc457, V i_463, V t_464, V _a461, V _a462, V[] _rest458) => {
return ((GtN(t_464, 9.6) && LtN(t_464, 15.4)) ? Lit(ref _sh[23], _ln[23], ((V)((214D + ((ToNum(i_463) * 9D) % 38D)))), ((V)((66D + (((ToNum(t_464) * 120D) + (ToNum(i_463) * 11D)) % 34D)))), ((V)(0.9))) : V.Null);
}, 2, "", true));
return Fn((V _arrowThis473, int _argc466, V t_472, V _a469, V _a470, V _a471, V[] _rest467) => {
MC[] _mc475 = _mc;
IC[] _ic486 = _ic;
V fix_474 = default;
fix_474 = Call(P_11, V.Undef, t_472, ((V)(14.4)), ((V)(15.2)));
InvokeC(B_416, "upd", ref _mc475[32], t_472, Lit(ref _sh[24], _ln[24], ((V)((1D - ToNum(fix_474))))));
Call(smoke_419, V.Undef, t_472);
Call(stm_420, V.Undef, t_472);
Call(drz_425, V.Undef, t_472);
InvokeC(gau_418, "forEach", ref _mc475[33], Fn((V _arrowThis484, int _argc476, V g_482, V i_483, V _a480, V _a481, V[] _rest477) => {
IC[] _ic485 = _ic;
SetC(GetC(g_482, "style", ref _ic485[86]), "background", ((V)((GtN(fix_474, 0.5) ? "#6fe39a" : ((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_472) * 9D))), i_483))) > 0D) ? "#ff4a5a" : "#8a2a3a")))), ref _ic485[87]);
return default;
}, 2, "", true));
SetC(GetC(eng_417, "style", ref _ic486[88]), "transform", ((V)((LtN(fix_474, 1D) ? JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_472) * 40D)) * 1.2))), "toFixed", ref _mc475[34], ((V)(1D)))).S("px)").End() : ""))), ref _ic486[89]);
Call(pose_18, V.Undef, nb_421, Call(go_19, V.Undef, t_472, Arr(Arr(((V)(0D)), ((V)(60D)), ((V)(130D)), Lit(ref _sh[25], _ln[25], ((V)("float")))), Arr(((V)(7D)), ((V)(60D)), ((V)(130D))), Arr(((V)(9.4)), ((V)(231D)), ((V)(74D))), Arr(((V)(15.6)), ((V)(231D)), ((V)(74D))), Arr(((V)(17.6)), ((V)(130D)), ((V)(110D)))), Lit(ref _sh[26], _ln[26], ((V)("float")), ((V)(158D)))));
Call(pose_18, V.Undef, z_422, Lit(ref _sh[27], _ln[27], ((V)(92D)), ((V)(158D)), ((V)("front")), ((V)((LtN(fix_474, 1D) ? (FdLibm.Sin((ToNum(t_472) * 7D)) * 3D) : 0D)))));
Call(pose_18, V.Undef, pp_423, Lit(ref _sh[28], _ln[28], ((V)(128D)), ((V)((158D - ((GtN(t_472, 15.6) && LtN(t_472, 16.2)) ? (FdLibm.Sin((((ToNum(t_472) - 15.6) * System.Math.PI) / 0.6)) * 12D) : 0D)))), ((V)("front"))));
Call(lines_22, V.Undef, sp_424, t_472, Arr(Arr(((V)(1.4)), ((V)(4.8)), ((V)("The engine\u2019s overheating!")), ((V)("z"))), Arr(((V)(5.4)), ((V)(8.4)), ((V)("Leave it to me!")), ((V)("n"))), Arr(((V)(15.8)), ((V)(19D)), ((V)("Ha! Steamy!")), ((V)("p"))), Arr(((V)(19.6)), ((V)(23D)), ((V)("Engine back online!")), ((V)("z")))), Lit(ref _sh[29], _ln[29], Arr(((V)(92D)), ((V)(104D))), Arr(((V)(60D)), ((V)(76D))), Arr(((V)(128D)), ((V)(106D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[40], NewObj(4).Put("a", ((V)(130D))).Put("b", ((V)(160D))).Put("rgb", ((V)("200,170,255"))).Put("mk", Fn((V _self487, int _argc488, V L_494, V _a491, V _a492, V _a493, V[] _rest489) => {
MC[] _mc511 = _mc;
IC[] _ic522 = _ic;
V B_495 = default;
V sp_496 = default;
V ks_497 = default;
V ns_498 = default;
V r_499 = default;
V blobs_500 = default;
V zz_501 = default;
if (_self487.IsNullish) _self487 = GlobalV;
B_495 = Call(bridge_39, V.Undef, L_494, Lit(ref _sh[30], _ln[30], ((V)(25D))));
sp_496 = Call(bub_21, V.Undef, L_494);
ks_497 = Arr(((V)("zappi")), ((V)("twinkle")), ((V)("nimbo")), ((V)("pip")));
ns_498 = InvokeC(ks_497, "map", ref _mc511[36], Fn((V _arrowThis509, int _argc502, V k_508, V _a505, V _a506, V _a507, V[] _rest503) => {
IC[] _ic510 = _ic;
return Call(actor_17, V.Undef, GetC(B_495, "act", ref _ic510[90]), k_508, ((V)((W_31 - 4D))));
}, 1, "", true));
r_499 = Call(rnd_27, V.Undef, ((V)(5D)));
blobs_500 = Array_from(Lit(ref _sh[31], _ln[31], ((V)(6D))), Fn((V _arrowThis520, int _argc512, V __518, V i_519, V _a516, V _a517, V[] _rest513) => {
IC[] _ic521 = _ic;
return Call(D_10, V.Undef, GetC(B_495, "act", ref _ic521[91]), ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").N((12D + ((ToNum(i_519) % 3D) * 4D))).S("px;height:").N((10D + ((ToNum(i_519) % 3D) * 3D))).S("px;border-radius:50%;background:").V(GetIdx(Arr(((V)("#ffc6d8")), ((V)("#ffe08a")), ((V)("#c9f0b0"))), (ToNum(i_519) % 3D))).S(";border:1.5px solid rgba(90,40,80,0.4);box-sizing:border-box;z-index:8;display:none;").End())));
}, 2, "", true));
zz_501 = Call(parts_23, V.Undef, GetC(B_495, "act", ref _ic522[92]), ((V)(3D)), ((V)("font-weight:700;font-size:10px;color:#c9d4ff;z-index:9;")), ((V)("z")), Fn((V _arrowThis531, int _argc523, V i_529, V t_530, V _a527, V _a528, V[] _rest524) => {
double a_532 = 0;
if (LtN(t_530, 15D)) {
return V.Null;
}
a_532 = (((ToNum(t_530) * 0.45) + (ToNum(i_529) / 3D)) % 1D);
return Lit(ref _sh[32], _ln[32], ((V)((92D + (a_532 * 14D)))), ((V)((42D - (a_532 * 26D)))), ((V)((0.7 + (a_532 * 0.8)))), ((V)(FdLibm.Sin((System.Math.PI * a_532)))));
return default;
}, 2, "", true));
return Fn((V _arrowThis540, int _argc533, V t_539, V _a536, V _a537, V _a538, V[] _rest534) => {
MC[] _mc541 = _mc;
InvokeC(B_495, "upd", ref _mc541[37], t_539, Lit(ref _sh[33], _ln[33], ((V)(25D))));
InvokeC(ns_498, "forEach", ref _mc541[38], Fn((V _arrowThis550, int _argc542, V n_548, V i_549, V _a546, V _a547, V[] _rest543) => {
IC[] _ic552 = _ic;
V s_551 = default;
s_551 = Lit(ref _sh[34], _ln[34], Add(GetK(Arr(((V)(90D)), ((V)(120D)), ((V)(220D)), ((V)(250D))), i_549), ((V)((FdLibm.Sin(((ToNum(t_539) * 0.5) + (ToNum(i_549) * 2D))) * 16D)))), ((V)((96D + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_539) * 0.7))), i_549))) * 18D)))), ((V)((SEqN(i_549, 3D) ? (LtN(t_539, 10D) ? "right" : "front") : "front"))), ((V)(((((ToNum(t_539) * 14D) * (NumTruthy((ToNum(i_549) % 2D)) ? 1D : (-1D))) + (ToNum(i_549) * 40D)) % 360D))), (false ? V.True : V.False));
if (SEqN(i_549, 3D)) {
SetC(s_551, "x", Call(kf_13, V.Undef, t_539, Arr(Arr(((V)(0D)), ((V)(250D))), Arr(((V)(4D)), ((V)(180D))), Arr(((V)(10D)), ((V)(150D))), Arr(((V)(11D)), ((V)(150D))), Arr(((V)(20D)), ((V)(230D))))), ref _ic552[93]);
SetC(s_551, "y", Call(kf_13, V.Undef, t_539, Arr(Arr(((V)(0D)), ((V)(96D))), Arr(((V)(4D)), ((V)(80D))), Arr(((V)(10D)), ((V)(74D))), Arr(((V)(20D)), ((V)(100D))))), ref _ic552[94]);
SetC(s_551, "r", ((V)(((GtN(t_539, 10D) && LtN(t_539, 12D)) ? 0D : ((ToNum(t_539) * 30D) % 360D)))), ref _ic552[95]);
}
if ((SEqN(i_549, 1D) && GtN(t_539, 15D))) {
SetC(s_551, "r", ((V)((20D + (FdLibm.Sin(ToNum(t_539)) * 6D)))), ref _ic552[96]);
SetC(s_551, "x", ((V)(92D)), ref _ic552[97]);
SetC(s_551, "y", ((V)(82D)), ref _ic552[98]);
}
Call(pose_18, V.Undef, n_548, s_551);
return default;
}, 2, "", true));
InvokeC(blobs_500, "forEach", ref _mc541[39], Fn((V _arrowThis561, int _argc553, V b_559, V i_560, V _a557, V _a558, V[] _rest554) => {
V x_562 = default;
V y_563 = default;
if ((SEqN(i_560, 0D) && GtN(t_539, 10D))) {
if (LtN(t_539, 11.2)) {
Call(put_15, V.Undef, b_559, ((V)(150D)), ((V)(60D)), ((V)((1D - ToNum(Call(P_11, V.Undef, t_539, ((V)(10.4)), ((V)(11D))))))), ((V)(0D)), ((V)(1D)));
} else {
Call(show_16, V.Undef, b_559, (false ? V.True : V.False));
}
return default;
}
x_562 = (SEqN(i_560, 0D) ? Call(kf_13, V.Undef, t_539, Arr(Arr(((V)(0D)), ((V)(210D))), Arr(((V)(4D)), ((V)(170D))), Arr(((V)(10D)), ((V)(150D))))) : ((V)((40D + ((((ToNum(i_560) * 53D) + ((ToNum(t_539) * 9D) * (NumTruthy((ToNum(i_560) % 2D)) ? 1D : (-1D)))) + 600D) % 240D)))));
y_563 = (SEqN(i_560, 0D) ? Call(kf_13, V.Undef, t_539, Arr(Arr(((V)(0D)), ((V)(62D))), Arr(((V)(10D)), ((V)(60D))))) : ((V)((40D + (((ToNum(i_560) * 29D) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_539) * 0.6))), i_560))) * 20D)) % 80D)))));
Call(put_15, V.Undef, b_559, x_562, y_563, ((V)((1D + (0.12 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_539) * 6D))), i_560))))))), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_539) * 2D))), i_560))) * 30D))), ((V)(1D)));
return default;
}, 2, "", true));
Call(zz_501, V.Undef, t_539);
Call(lines_22, V.Undef, sp_496, t_539, Arr(Arr(((V)(1D)), ((V)(4D)), ((V)("Zero-g snack time!")), ((V)("t"))), Arr(((V)(5D)), ((V)(8.4)), ((V)("Come back, pudding!")), ((V)("p"))), Arr(((V)(10.4)), ((V)(12.4)), ((V)("Nom!")), ((V)("p"))), Arr(((V)(20D)), ((V)(24D)), ((V)("Twinkle fell asleep upside down!")), ((V)("z")))), Lit(ref _sh[35], _ln[35], Arr(((V)(120D)), ((V)(62D))), Arr(((V)(150D)), ((V)(44D))), Arr(((V)(90D)), ((V)(58D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[44], NewObj(5).Put("a", ((V)(160D))).Put("b", ((V)(180D))).Put("rgb", ((V)("120,255,150"))).Put("lit", Fn((V _arrowThis571, int _argc564, V t_570, V _a567, V _a568, V _a569, V[] _rest565) => {
return ((V)((LtN(t_570, 8D) ? 0.6 : 0.12)));
}, 1, "lit", true)).Put("mk", Fn((V _self572, int _argc573, V L_579, V _a576, V _a577, V _a578, V[] _rest574) => {
V sp0_580 = default;
V sh_581 = default;
V sp_582 = default;
V dark_583 = default;
V ufo_584 = default;
V lights_585 = default;
V beam_586 = default;
V oc_587 = default;
if (_self572.IsNullish) _self572 = GlobalV;
sp0_580 = Call(space_37, V.Undef, L_579, ((V)(29D)));
sh_581 = Call(shipN_35, V.Undef, L_579);
sp_582 = Call(bub_21, V.Undef, L_579);
dark_583 = Call(D_10, V.Undef, L_579, ((V)("inset:0;background:#05040e;display:none;z-index:30;")));
ufo_584 = Call(D_10, V.Undef, L_579, ((V)("left:0;top:0;width:220px;height:70px;z-index:12;")), ((V)("<svg viewBox=\"0 0 220 70\" width=\"220\" height=\"70\"><ellipse cx=\"110\" cy=\"24\" rx=\"44\" ry=\"22\" fill=\"rgba(160,255,200,0.5)\" stroke=\"#3a7a5a\" stroke-width=\"2\"></ellipse><ellipse cx=\"110\" cy=\"40\" rx=\"108\" ry=\"24\" fill=\"#6a5aa6\" stroke=\"#2a1a50\" stroke-width=\"2.5\"></ellipse><ellipse cx=\"110\" cy=\"36\" rx=\"96\" ry=\"10\" fill=\"#8a7ac8\"></ellipse></svg>")));
lights_585 = Array_from(Lit(ref _sh[36], _ln[36], ((V)(7D))), Fn((V _arrowThis596, int _argc588, V __594, V i_595, V _a592, V _a593, V[] _rest589) => {
return Call(D_10, V.Undef, ufo_584, ((V)(JsStrBuf.Begin().S("left:").N((26D + (ToNum(i_595) * 28D))).S("px;top:44px;width:8px;height:8px;border-radius:50%;").End())));
}, 2, "", true));
beam_586 = Call(D_10, V.Undef, L_579, ((V)("left:110px;top:56px;width:100px;height:130px;z-index:9;background:linear-gradient(rgba(140,255,160,0.55),rgba(140,255,160,0.15));clip-path:polygon(38% 0,62% 0,100% 100%,0 100%);display:none;")));
oc_587 = Call(actor_17, V.Undef, dark_583, ((V)("octo")), ((V)(170D)));
return Fn((V _arrowThis604, int _argc597, V t_603, V _a600, V _a601, V _a602, V[] _rest598) => {
MC[] _mc607 = _mc;
IC[] _ic618 = _ic;
V u_605 = default;
V pull_606 = default;
InvokeC(sp0_580, "upd", ref _mc607[41], t_603, ((V)(40D)));
u_605 = Call(P_11, V.Undef, t_603, ((V)(2D)), ((V)(4D)));
Call(put_15, V.Undef, ufo_584, ((V)(160D)), ((V)(((-40D) + (ToNum(u_605) * 76D)))), ((V)(1D)), ((V)(0D)), ((V)(1D)));
InvokeC(lights_585, "forEach", ref _mc607[42], Fn((V _arrowThis616, int _argc608, V l_614, V i_615, V _a612, V _a613, V[] _rest609) => {
IC[] _ic617 = _ic;
SetC(GetC(l_614, "style", ref _ic617[99]), "background", ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_603) * 6D))), i_615))) > 0D) ? "#ffd66b" : "#a6f06a"))), ref _ic617[100]);
return default;
}, 2, "", true));
Call(show_16, V.Undef, beam_586, (GtN(t_603, 4D) ? V.True : V.False));
SetC(GetC(beam_586, "style", ref _ic618[101]), "opacity", InvokeC(((V)((0.7 + (0.3 * FdLibm.Sin((ToNum(t_603) * 9D)))))), "toFixed", ref _mc607[43], ((V)(2D))), ref _ic618[102]);
pull_606 = Call(P_11, V.Undef, t_603, ((V)(5D)), ((V)(8D)), GetC(E_12, "in", ref _ic618[103]));
Call(ship_36, V.Undef, sh_581, Call(lerp_29, V.Undef, ((V)(110D)), ((V)(160D)), Call(P_11, V.Undef, t_603, ((V)(0D)), ((V)(4D)))), Call(lerp_29, V.Undef, ((V)(120D)), ((V)(50D)), pull_606), ((V)((0.8 - (ToNum(pull_606) * 0.5)))), ((V)((GtN(t_603, 5D) ? (ToNum(t_603) * 160D) : 0D))), ((V)((LtN(t_603, 5D) ? 1D : 0.3))), t_603);
Call(show_16, V.Undef, dark_583, (GtN(t_603, 8D) ? V.True : V.False));
if (GtN(t_603, 8D)) {
Call(pose_18, V.Undef, oc_587, Lit(ref _sh[37], _ln[37], ((V)(160D)), ((V)(196D)), ((V)("front")), ((V)("brightness(0.12) saturate(0)")), Call(P_11, V.Undef, t_603, ((V)(8.2)), ((V)(9.4))), ((V)((1D + (0.04 * FdLibm.Sin((ToNum(t_603) * 1.4)))))), (false ? V.True : V.False)));
}
Call(lines_22, V.Undef, sp_582, t_603, Arr(Arr(((V)(1.6)), ((V)(5D)), ((V)("We\u2019re caught in a tractor beam!")), ((V)("z"))), Arr(((V)(12D)), ((V)(15.6)), ((V)("W-who\u2019s there?")), ((V)("p")))), Lit(ref _sh[38], _ln[38], Arr(((V)(150D)), ((V)(96D))), Arr(((V)(160D)), ((V)(150D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[47], NewObj(5).Put("a", ((V)(180D))).Put("b", ((V)(200D))).Put("rgb", ((V)("200,140,255"))).Put("inF", (false ? V.True : V.False)).Put("mk", Fn((V _self619, int _argc620, V L_626, V _a623, V _a624, V _a625, V[] _rest621) => {
MC[] _mc639 = _mc;
V oc_627 = default;
V ks_628 = default;
V sp_629 = default;
V map_630 = default;
if (_self619.IsNullish) _self619 = GlobalV;
Call(D_10, V.Undef, L_626, ((V)("inset:0;background:radial-gradient(ellipse at 50% 30%,#8a6ad8,#3a2a70 70%);")));
Call(D_10, V.Undef, L_626, ((V)("left:0;top:140px;width:320px;height:40px;background:#2a1e56;")));
oc_627 = Call(actor_17, V.Undef, L_626, ((V)("octo")), ((V)(74D)));
ks_628 = InvokeC(Arr(((V)("zappi")), ((V)("twinkle")), ((V)("nimbo")), ((V)("pip"))), "map", ref _mc639[45], Fn((V _arrowThis638, int _argc631, V k_637, V _a634, V _a635, V _a636, V[] _rest632) => {
return Call(actor_17, V.Undef, L_626, k_637, ((V)((W_31 - 6D))));
}, 1, "", true));
sp_629 = Call(bub_21, V.Undef, L_626);
map_630 = Call(D_10, V.Undef, L_626, ((V)("left:118px;top:14px;width:84px;height:58px;border-radius:10px;z-index:9;display:none;background:radial-gradient(circle at 30% 50%,#ff8fd0,rgba(0,0,0,0) 40%),radial-gradient(circle at 70% 40%,#8fe8ff,rgba(0,0,0,0) 44%),rgba(40,20,80,0.6);border:2px solid #c9a6ff;")), ((V)("<svg viewBox=\"0 0 84 58\" width=\"84\" height=\"58\"><path d=\"M8 46 Q30 10 50 30 T78 12\" stroke=\"#ffd66b\" stroke-width=\"2\" stroke-dasharray=\"3 3\" fill=\"none\"></path><circle cx=\"78\" cy=\"12\" r=\"5\" fill=\"#ff6fa8\"></circle></svg>")));
return Fn((V _arrowThis647, int _argc640, V t_646, V _a643, V _a644, V _a645, V[] _rest641) => {
MC[] _mc658 = _mc;
IC[] _ic659 = _ic;
double m_648 = 0;
Call(pose_18, V.Undef, oc_627, Call(dance_20, V.Undef, t_646, ((V)(190D)), ((V)(146D)), ((V)("wave")), ((V)(0.8))));
_ = GetLen(Arr(((V)("x"))));
InvokeC(ks_628, "forEach", ref _mc658[46], Fn((V _arrowThis657, int _argc649, V n_655, V i_656, V _a653, V _a654, V[] _rest650) => {
return Call(pose_18, V.Undef, n_655, Lit(ref _sh[39], _ln[39], ((V)((50D + (ToNum(i_656) * 30D)))), ((V)(146D)), ((V)("right")), ((V)((1D + (0.01 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_646) * 3D))), i_656)))))))));
}, 2, "", true));
m_648 = (ToNum(Call(P_11, V.Undef, t_646, ((V)(11D)), ((V)(11.8)), GetC(E_12, "back", ref _ic659[104]))) * (1D - ToNum(Call(P_11, V.Undef, t_646, ((V)(17.4)), ((V)(18D))))));
if ((m_648 > 0.01)) {
Call(put_15, V.Undef, map_630, ((V)(160D)), ((V)(43D)), ((V)(m_648)), ((V)(0D)), ((V)(1D)));
} else {
Call(show_16, V.Undef, map_630, (false ? V.True : V.False));
}
Call(lines_22, V.Undef, sp_629, t_646, Arr(Arr(((V)(1D)), ((V)(5D)), ((V)("Hi! I\u2019m Octo... I was so lonely out here.")), ((V)("o"))), Arr(((V)(5.6)), ((V)(9D)), ((V)("Want to come with us?")), ((V)("z"))), Arr(((V)(9.4)), ((V)(13D)), ((V)("Yes! I know a shortcut!")), ((V)("o"))), Arr(((V)(13.4)), ((V)(17.6)), ((V)("Through the nebula!")), ((V)("o")))), Lit(ref _sh[40], _ln[40], Arr(((V)(190D)), ((V)(82D))), Arr(((V)(50D)), ((V)(100D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[50], NewObj(4).Put("a", ((V)(200D))).Put("b", ((V)(220D))).Put("rgb", ((V)("255,140,220"))).Put("mk", Fn((V _self660, int _argc661, V L_667, V _a664, V _a665, V _a666, V[] _rest662) => {
V sp0_668 = default;
V au_669 = default;
V sh_670 = default;
V sp_671 = default;
if (_self660.IsNullish) _self660 = GlobalV;
sp0_668 = Call(space_37, V.Undef, L_667, ((V)(33D)), Lit(ref _sh[41], _ln[41], ((V)("radial-gradient(ellipse at 30% 40%,#ff6fb0 0,rgba(0,0,0,0) 40%),radial-gradient(ellipse at 70% 60%,#6a8aff 0,rgba(0,0,0,0) 45%),radial-gradient(ellipse at 50% 20%,#a06aff 0,rgba(0,0,0,0) 40%),#140a30"))));
au_669 = Call(actor_17, V.Undef, L_667, ((V)("aurora")), ((V)(150D)));
sh_670 = Call(shipN_35, V.Undef, L_667, ((V)(12D)));
sp_671 = Call(bub_21, V.Undef, L_667);
return Fn((V _arrowThis679, int _argc672, V t_678, V _a675, V _a676, V _a677, V[] _rest673) => {
MC[] _mc682 = _mc;
IC[] _ic683 = _ic;
V x_680 = default;
double y_681 = 0;
InvokeC(sp0_668, "upd", ref _mc682[48], t_678, ((V)(30D)));
x_680 = Call(kf_13, V.Undef, t_678, Arr(Arr(((V)(0D)), ((V)((-100D)))), Arr(((V)(10D)), ((V)(150D))), Arr(((V)(20D)), ((V)(420D)))), GetC(E_12, "lin", ref _ic683[105]));
y_681 = (166D + (FdLibm.Sin((ToNum(t_678) * 0.9)) * 8D));
Call(pose_18, V.Undef, au_669, Lit(ref _sh[42], _ln[42], x_680, ((V)(y_681)), ((V)("right")), ((V)((FdLibm.Sin((ToNum(t_678) * 0.9)) * 4D))), (false ? V.True : V.False), ((V)(JsStrBuf.Begin().S("hue-rotate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_678) * 0.5)) * 30D))), "toFixed", ref _mc682[49], ((V)(0D)))).S("deg)").End()))));
Call(ship_36, V.Undef, sh_670, ((V)((ToNum(x_680) - 6D))), ((V)((y_681 - 112D))), ((V)(0.6)), ((V)((FdLibm.Sin((ToNum(t_678) * 0.9)) * 4D))), ((V)(0.2)), t_678);
Call(lines_22, V.Undef, sp_671, t_678, Arr(Arr(((V)(3D)), ((V)(6.6)), ((V)("A space whale!")), ((V)("p"))), Arr(((V)(7D)), ((V)(11D)), ((V)("Hold on, she\u2019ll give us a ride!")), ((V)("o")))), Lit(ref _sh[43], _ln[43], Arr(((V)((ToNum(x_680) - 6D))), ((V)((y_681 - 128D)))), Arr(((V)((ToNum(x_680) - 6D))), ((V)((y_681 - 128D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[60], NewObj(5).Put("a", ((V)(220D))).Put("b", ((V)(235D))).Put("rgb", ((V)("255,170,220"))).Put("lit", Fn((V _arrowThis691, int _argc684, V t_690, V _a687, V _a688, V _a689, V[] _rest685) => {
return ((V)((0.6 + (ToNum(Call(P_11, V.Undef, t_690, ((V)(4D)), ((V)(6D)))) * 0.6))));
}, 1, "lit", true)).Put("mk", Fn((V _self692, int _argc693, V L_699, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc727 = _mc;
V sp0_700 = default;
V pl_701 = default;
V rr_702 = default;
V dots_703 = default;
V sh_704 = default;
V ray_705 = default;
V sp_706 = default;
V fw_707 = default;
if (_self692.IsNullish) _self692 = GlobalV;
sp0_700 = Call(space_37, V.Undef, L_699, ((V)(37D)));
pl_701 = Call(D_10, V.Undef, L_699, ((V)("left:110px;top:40px;width:120px;height:120px;border-radius:50%;")));
rr_702 = Call(rnd_27, V.Undef, ((V)(77D)));
dots_703 = Array_from(Lit(ref _sh[44], _ln[44], ((V)(26D))), Fn((V _arrowThis716, int _argc708, V __714, V i_715, V _a712, V _a713, V[] _rest709) => {
MC[] _mc717 = _mc;
return Call(D_10, V.Undef, pl_701, ((V)(JsStrBuf.Begin().S("left:").V(InvokeC(((V)((18D + (ToNum(Call(rr_702, V.Undef)) * 80D)))), "toFixed", ref _mc717[51], ((V)(0D)))).S("px;top:").V(InvokeC(((V)((16D + (ToNum(Call(rr_702, V.Undef)) * 84D)))), "toFixed", ref _mc717[52], ((V)(0D)))).S("px;width:9px;height:3px;border-radius:2px;background:").V(GetIdx(SPR_32, (ToNum(i_715) % 5D))).S(";transform:rotate(").N((ToNum(i_715) * 61D)).S("deg);").End())));
}, 2, "", true));
sh_704 = Call(shipN_35, V.Undef, L_699, ((V)(12D)));
ray_705 = Call(D_10, V.Undef, L_699, ((V)("left:0;top:0;width:100px;height:6px;border-radius:3px;background:linear-gradient(90deg,#fff6c8,#ffd66b);box-shadow:0 0 10px 4px rgba(255,214,107,0.7);display:none;z-index:11;transform-origin:0 50%;")));
sp_706 = Call(bub_21, V.Undef, L_699);
fw_707 = InvokeC(Arr(((V)(6D)), ((V)(7.2)), ((V)(8.4)), ((V)(9.6)), ((V)(10.8)), ((V)(12D))), "map", ref _mc727[53], Fn((V _arrowThis726, int _argc718, V t0_724, V i_725, V _a722, V _a723, V[] _rest719) => {
return Call(burst_40, V.Undef, L_699, ((V)(18D)), ((V)((60D + ((ToNum(i_725) * 83D) % 200D)))), ((V)((30D + ((ToNum(i_725) * 37D) % 60D)))), t0_724, ((V)(1.2)));
}, 2, "", true));
Call(paint_41, V.Undef, L_699);
return Fn((V _arrowThis735, int _argc728, V t_734, V _a731, V _a732, V _a733, V[] _rest729) => {
MC[] _mc737 = _mc;
IC[] _ic738 = _ic;
V g_736 = default;
InvokeC(sp0_700, "upd", ref _mc737[54], t_734, ((V)(20D)));
g_736 = Call(P_11, V.Undef, t_734, ((V)(4D)), ((V)(6D)));
SetC(GetC(pl_701, "style", ref _ic738[106]), "background", ((V)(JsStrBuf.Begin().S("radial-gradient(circle at 35% 35%,hsl(330,").V(Call(lerp_29, V.Undef, ((V)(15D)), ((V)(90D)), g_736)).S("%,").V(Call(lerp_29, V.Undef, ((V)(55D)), ((V)(80D)), g_736)).S("%),hsl(320,").V(Call(lerp_29, V.Undef, ((V)(10D)), ((V)(70D)), g_736)).S("%,").V(Call(lerp_29, V.Undef, ((V)(28D)), ((V)(50D)), g_736)).S("%) 75%)").End())), ref _ic738[107]);
SetC(GetC(pl_701, "style", ref _ic738[108]), "boxShadow", ((V)(JsStrBuf.Begin().S("0 0 ").N((10D + (30D * ToNum(g_736)))).S("px ").N((4D + (10D * ToNum(g_736)))).S("px rgba(255,150,210,").V(InvokeC(((V)((0.2 + (0.5 * ToNum(g_736))))), "toFixed", ref _mc737[55], ((V)(2D)))).S(")").End())), ref _ic738[109]);
InvokeC(dots_703, "forEach", ref _mc737[57], Fn((V _arrowThis747, int _argc739, V d_745, V i_746, V _a743, V _a744, V[] _rest740) => {
MC[] _mc748 = _mc;
IC[] _ic749 = _ic;
SetC(GetC(d_745, "style", ref _ic749[110]), "opacity", InvokeC(((V)((0.2 + (0.8 * ToNum(g_736))))), "toFixed", ref _mc748[56], ((V)(2D))), ref _ic749[111]);
return default;
}, 2, "", true));
Call(ship_36, V.Undef, sh_704, ((V)(50D)), ((V)(130D)), ((V)(0.6)), ((V)((-20D))), ((V)(1D)), t_734);
if ((GtN(t_734, 3D) && LtN(t_734, 6D))) {
Call(put_15, V.Undef, ray_705, ((V)(64D)), ((V)(122D)), ((V)(1D)), ((V)((-26D))), ((V)(1D)));
SetC(GetC(ray_705, "style", ref _ic738[112]), "transform", ((V)(JsStrBuf.Begin().S("translate(64px,122px) rotate(-26deg) scaleX(").V(InvokeC(((V)((ToNum(Call(P_11, V.Undef, t_734, ((V)(3D)), ((V)(3.6)))) * 1.2))), "toFixed", ref _mc737[58], ((V)(2D)))).S(")").End())), ref _ic738[113]);
} else {
Call(show_16, V.Undef, ray_705, (false ? V.True : V.False));
}
InvokeC(fw_707, "forEach", ref _mc737[59], Fn((V _arrowThis757, int _argc750, V f_756, V _a753, V _a754, V _a755, V[] _rest751) => {
return Call(f_756, V.Undef, t_734);
}, 1, "", true));
Call(lines_22, V.Undef, sp_706, t_734, Arr(Arr(((V)(0.4)), ((V)(3D)), ((V)("Charge the core!")), ((V)("z"))), Arr(((V)(8D)), ((V)(12D)), ((V)("Planet Sprinkle is saved!")), ((V)("t")))), Lit(ref _sh[45], _ln[45], Arr(((V)(50D)), ((V)(104D))), Arr(((V)(50D)), ((V)(104D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_163, ref _mc234[63], NewObj(5).Put("a", ((V)(235D))).Put("b", ((V)(240D))).Put("rgb", ((V)("180,170,255"))).Put("outF", (false ? V.True : V.False)).Put("mk", Fn((V _self758, int _argc759, V L_765, V _a762, V _a763, V _a764, V[] _rest760) => {
V sp0_766 = default;
V sh_767 = default;
V oc_768 = default;
V tx_769 = default;
if (_self758.IsNullish) _self758 = GlobalV;
sp0_766 = Call(space_37, V.Undef, L_765, ((V)(41D)));
sh_767 = Call(shipN_35, V.Undef, L_765, ((V)(12D)));
oc_768 = Call(actor_17, V.Undef, L_765, ((V)("octo")), ((V)(50D)));
tx_769 = Call(D_10, V.Undef, L_765, ((V)("left:0;top:22px;width:320px;text-align:center;font-size:20px;font-weight:700;color:#ffd66b;text-shadow:0 2px 0 #3a1a5c;z-index:40;")), ((V)("To be continued...?")));
return Fn((V _arrowThis777, int _argc770, V t_776, V _a773, V _a774, V _a775, V[] _rest771) => {
MC[] _mc778 = _mc;
IC[] _ic779 = _ic;
InvokeC(sp0_766, "upd", ref _mc778[61], t_776, ((V)(30D)));
Call(ship_36, V.Undef, sh_767, ((V)((160D - (ToNum(t_776) * 40D)))), ((V)((110D - (ToNum(t_776) * 6D)))), ((V)((0.7 - (ToNum(t_776) * 0.08)))), ((V)(180D)), ((V)(1D)), t_776);
OpSetC(GetC(sh_767, "style", ref _ic779[114]), "transform", 0, ((V)(" scaleY(-1)")), ref _ic779[115]);
Call(pose_18, V.Undef, oc_768, Lit(ref _sh[46], _ln[46], ((V)(250D)), ((V)((150D + (FdLibm.Sin((ToNum(t_776) * 2D)) * 3D)))), ((V)("front")), ((V)((FdLibm.Sin((ToNum(t_776) * 6D)) * 10D))), (false ? V.True : V.False)));
SetC(GetC(tx_769, "style", ref _ic779[116]), "opacity", InvokeC(Call(P_11, V.Undef, t_776, ((V)(1D)), ((V)(2D))), "toFixed", ref _mc778[62], ((V)(3D))), ref _ic779[117]);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
return Call(film_25, V.Undef, S_163, Lit(ref _sh[47], _ln[47], ((V)("150,170,255"))));
return default;
}, 0, "mk", false);
score_43 = Fn((V _self780, int _argc781, V Q_787, V _a784, V _a785, V _a786, V[] _rest782) => {
MC[] _mc861 = _mc;
V I_788 = default;
double B_789 = 0;
V PR_790 = default;
V MEL_791 = default;
V synth_792 = default;
V theme_793 = default;
if (_self780.IsNullish) _self780 = GlobalV;
I_788 = Call(snd_26, V.Undef, Q_787);
B_789 = 0.5;
PR_790 = Arr(Arr(((V)(45D)), Arr(((V)(57D)), ((V)(60D)), ((V)(64D)))), Arr(((V)(41D)), Arr(((V)(57D)), ((V)(60D)), ((V)(65D)))), Arr(((V)(43D)), Arr(((V)(55D)), ((V)(59D)), ((V)(62D)))), Arr(((V)(40D)), Arr(((V)(55D)), ((V)(59D)), ((V)(64D)))));
MEL_791 = Arr(((V)(76D)), ((V)(79D)), ((V)(81D)), ((V)(79D)), ((V)(76D)), ((V)(74D)), ((V)(72D)), ((V)(74D)));
synth_792 = Fn((V _arrowThis806, int _argc794, V t0_800, V t1_801, V _a798, V _a799, V[] _rest795) => {
MC[] _mc828 = _mc;
V lv_803 = default;
V tr_805 = default;
{ V _t802 = _a798; if (_t802.IsUndef) _t802 = ((V)(1D));
lv_803 = _t802; }
{ V _t804 = _a799; if (_t804.IsUndef) _t804 = ((V)(0D));
tr_805 = _t804; }
return InvokeC(I_788, "beat", ref _mc828[70], t0_800, t1_801, ((V)((B_789 / 2D))), Fn((V _arrowThis815, int _argc807, V t_813, V i_814, V _a811, V _a812, V[] _rest808) => {
MC[] _mc818 = _mc;
double bar_816 = 0;
V p_817 = default;
bar_816 = (System.Math.Floor((ToNum(i_814) / 8D)) % 4D);
p_817 = GetIdx(PR_790, bar_816);
InvokeC(I_788, "bass", ref _mc818[64], t_813, Add(Add(((V)((ToNum(GetI(p_817, 0)) - 12D))), tr_805), ((V)((NumTruthy((ToNum(i_814) % 2D)) ? 12D : 0D)))), ((V)(0.2)), ((V)(0.12)));
if ((GtN(lv_803, 0D) && ((ToNum(i_814) % 4D) == 0D))) {
InvokeC(I_788, "kick", ref _mc818[65], t_813, ((V)(0.5)));
}
if ((GtN(lv_803, 0D) && ((ToNum(i_814) % 8D) == 4D))) {
InvokeC(I_788, "snare", ref _mc818[66], t_813, ((V)(0.16)));
}
if (Truthy(((GtN(lv_803, 1D) ? V.True : V.False) is var _t819 && !Truthy(_t819) ? _t819 : ((V)((ToNum(i_814) % 2D)))))) {
InvokeC(I_788, "hat", ref _mc818[67], t_813, ((V)(0.03)));
}
if (((ToNum(i_814) % 8D) == 0D)) {
Invoke(I_788, "pad", t_813, InvokeC(GetI(p_817, 1), "map", ref _mc818[68], Fn((V _arrowThis827, int _argc820, V m_826, V _a823, V _a824, V _a825, V[] _rest821) => {
return Add(m_826, tr_805);
}, 1, "", true)), ((V)((B_789 * 4D))), ((V)(0.018)), ((V)("sawtooth")), ((V)(1400D)));
}
if ((GtN(lv_803, 1D) && ((ToNum(i_814) % 2D) == 0D))) {
InvokeC(I_788, "pluck", ref _mc818[69], t_813, Add(Add(GetIdx(GetI(p_817, 1), ((ToNum(i_814) / 2D) % 3D)), ((V)(12D))), tr_805), ((V)(0.15)), ((V)(0.035)));
}
return default;
}, 2, "", true));
}, 4, "", true);
theme_793 = Fn((V _arrowThis840, int _argc829, V t0_835, V _a832, V _a833, V _a834, V[] _rest830) => {
MC[] _mc851 = _mc;
V tr_837 = default;
V v_839 = default;
{ V _t836 = _a832; if (_t836.IsUndef) _t836 = ((V)(0D));
tr_837 = _t836; }
{ V _t838 = _a833; if (_t838.IsUndef) _t838 = ((V)(0.05));
v_839 = _t838; }
return InvokeC(MEL_791, "forEach", ref _mc851[72], Fn((V _arrowThis849, int _argc841, V m_847, V k_848, V _a845, V _a846, V[] _rest842) => {
MC[] _mc850 = _mc;
return InvokeC(I_788, "lead", ref _mc850[71], Add(t0_835, ((V)((ToNum(k_848) * B_789)))), Add(m_847, tr_837), ((V)((B_789 * (((ToNum(k_848) % 4D) == 3D) ? 1.8 : 0.9)))), v_839);
}, 2, "", true));
}, 3, "", true);
Invoke(I_788, "pad", ((V)(0D)), Arr(((V)(57D)), ((V)(60D)), ((V)(64D))), ((V)(5.6)), ((V)(0.02)), ((V)("sawtooth")), ((V)(900D)));
InvokeC(Arr(((V)(5.6)), ((V)(6.6)), ((V)(7.6))), "forEach", ref _mc861[75], Fn((V _arrowThis859, int _argc852, V t_858, V _a855, V _a856, V _a857, V[] _rest853) => {
MC[] _mc860 = _mc;
InvokeC(I_788, "bell", ref _mc860[73], t_858, ((V)(81D)), ((V)(0.5)), ((V)(0.06)));
InvokeC(I_788, "tone", ref _mc860[74], t_858, ((V)(880D)), ((V)(0.15)), Lit(ref _sh[48], _ln[48], ((V)(0.05))));
return default;
}, 1, "", true));
InvokeC(I_788, "boom", ref _mc861[76], ((V)(8.6)), ((V)(0.5)));
InvokeC(I_788, "rumble", ref _mc861[77], ((V)(8.6)), ((V)(10D)), ((V)(0.14)));
InvokeC(I_788, "crash", ref _mc861[78], ((V)(9D)), ((V)(0.12)));
Call(synth_792, V.Undef, ((V)(10D)), ((V)(25D)), ((V)(2D)));
Call(theme_793, V.Undef, ((V)(14D)));
Call(theme_793, V.Undef, ((V)(18D)), ((V)(0D)), ((V)(0.045)));
Call(synth_792, V.Undef, ((V)(25D)), ((V)(32D)), ((V)(1D)));
Invoke(I_788, "pad", ((V)(32D)), Arr(((V)(57D)), ((V)(60D)), ((V)(64D)), ((V)(67D))), ((V)(10D)), ((V)(0.02)), ((V)("triangle")), ((V)(1500D)));
InvokeC(I_788, "beat", ref _mc861[80], ((V)(35D)), ((V)(40.5)), ((V)(0.12)), Fn((V _arrowThis870, int _argc862, V t_868, V i_869, V _a866, V _a867, V[] _rest863) => {
MC[] _mc871 = _mc;
return InvokeC(I_788, "noise", ref _mc871[79], t_868, ((V)(0.05)), Lit(ref _sh[49], _ln[49], ((V)("bandpass")), ((V)(600D)), ((V)(1D)), ((V)(0.05))));
}, 2, "", true));
InvokeC(I_788, "pop", ref _mc861[81], ((V)(40.5)), ((V)(0.2)));
InvokeC(I_788, "boing", ref _mc861[82], ((V)(40.6)), ((V)(0.12)));
InvokeC(I_788, "sparkle", ref _mc861[83], ((V)(40.8)), ((V)(84D)));
Invoke(I_788, "pad", ((V)(50D)), Arr(((V)(56D)), ((V)(60D)), ((V)(63D))), ((V)(10D)), ((V)(0.022)), ((V)("sawtooth")), ((V)(800D)));
InvokeC(I_788, "alarm", ref _mc861[84], ((V)(52D)), ((V)(3D)), ((V)(0.03)));
InvokeC(I_788, "brass", ref _mc861[85], ((V)(57.6)), ((V)(57D)), ((V)(1.5)), ((V)(0.05)));
InvokeC(I_788, "brass", ref _mc861[86], ((V)(57.6)), ((V)(64D)), ((V)(1.5)), ((V)(0.04)));
InvokeC(I_788, "tone", ref _mc861[87], ((V)(61.5)), ((V)(200D)), ((V)(3D)), Lit(ref _sh[50], _ln[50], ((V)(2400D)), ((V)(3D)), ((V)("sawtooth")), ((V)(3000D)), ((V)(0.05)), ((V)(0.5))));
InvokeC(I_788, "whoosh", ref _mc861[88], ((V)(62D)), ((V)(3D)), ((V)(0.12)));
InvokeC(I_788, "boom", ref _mc861[89], ((V)(64.5)), ((V)(0.3)));
Call(synth_792, V.Undef, ((V)(64.5)), ((V)(70D)), ((V)(2D)), ((V)(2D)));
Call(synth_792, V.Undef, ((V)(70D)), ((V)(105D)), ((V)(2D)));
Call(theme_793, V.Undef, ((V)(76D)));
Call(theme_793, V.Undef, ((V)(90D)), ((V)(5D)));
{
double k_872 = 0;
k_872 = 4D;
while (true) {
if (!((k_872 < 12D))) break;
double th_874 = 0;
th_874 = ((72D + (k_872 * 2.6)) + ((340D - (210D + ((k_872 % 3D) * 30D))) / 90D));
InvokeC(I_788, "zap", ref _mc861[90], ((V)((th_874 - 0.35))));
InvokeC(I_788, "pop", ref _mc861[91], ((V)(th_874)), ((V)(0.1)));
InvokeC(I_788, "sparkle", ref _mc861[92], ((V)((th_874 + 0.05))), ((V)(88D)), ((V)(0.02)));
k_872++;
}
}
InvokeC(I_788, "whoosh", ref _mc861[93], ((V)(74.6)), ((V)(0.6)), ((V)(0.12)));
InvokeC(I_788, "crash", ref _mc861[94], ((V)(100D)), ((V)(0.1)));
InvokeC(I_788, "alarm", ref _mc861[95], ((V)(105D)), ((V)(18D)), ((V)(0.04)));
InvokeC(I_788, "rumble", ref _mc861[96], ((V)(105D)), ((V)(10D)), ((V)(0.08)));
InvokeC(I_788, "beat", ref _mc861[99], ((V)(105D)), ((V)(119D)), ((V)(B_789)), Fn((V _arrowThis883, int _argc875, V t_881, V i_882, V _a879, V _a880, V[] _rest876) => {
MC[] _mc884 = _mc;
InvokeC(I_788, "bass", ref _mc884[97], t_881, ((V)(40D)), ((V)(0.3)), ((V)(0.1)));
if (((ToNum(i_882) % 2D) == 0D)) {
InvokeC(I_788, "timp", ref _mc884[98], t_881, ((V)(0.1)));
}
return default;
}, 2, "", true));
InvokeC(I_788, "noise", ref _mc861[100], ((V)(114.6)), ((V)(5D)), Lit(ref _sh[51], _ln[51], ((V)("bandpass")), ((V)(3000D)), ((V)(0.5)), ((V)(0.03)), ((V)(0.5))));
InvokeC(I_788, "steam", ref _mc861[101], ((V)(115D)), ((V)(5D)), ((V)(0.06)));
InvokeC(I_788, "tone", ref _mc861[102], ((V)(119.4)), ((V)(300D)), ((V)(0.6)), Lit(ref _sh[52], _ln[52], ((V)(900D)), ((V)(0.5)), ((V)(0.06)), ((V)("triangle"))));
InvokeC(I_788, "sparkle", ref _mc861[103], ((V)(120D)), ((V)(79D)));
Call(synth_792, V.Undef, ((V)(121D)), ((V)(130D)), ((V)(1D)));
InvokeC(I_788, "beat", ref _mc861[107], ((V)(130D)), ((V)(160D)), ((V)(1D)), Fn((V _arrowThis893, int _argc885, V t_891, V i_892, V _a889, V _a890, V[] _rest886) => {
MC[] _mc902 = _mc;
Invoke(I_788, "pad", t_891, InvokeC(GetI(GetIdx(PR_790, (ToNum(i_892) % 4D)), 1), "map", ref _mc902[104], Fn((V _arrowThis901, int _argc894, V m_900, V _a897, V _a898, V _a899, V[] _rest895) => {
return Add(m_900, ((V)(12D)));
}, 1, "", true)), ((V)(1.05)), ((V)(0.012)), ((V)("triangle")), ((V)(2000D)));
InvokeC(I_788, "bell", ref _mc902[105], Add(t_891, ((V)(0.5))), GetIdx(Arr(((V)(88D)), ((V)(86D)), ((V)(84D)), ((V)(83D))), (ToNum(i_892) % 4D)), ((V)(0.8)), ((V)(0.025)));
InvokeC(I_788, "sub", ref _mc902[106], t_891, ((V)((ToNum(GetI(GetIdx(PR_790, (ToNum(i_892) % 4D)), 0)) - 12D))), ((V)(0.9)), ((V)(0.08)));
return default;
}, 2, "", true));
InvokeC(Arr(((V)(134D)), ((V)(136.4)), ((V)(138D))), "forEach", ref _mc861[109], Fn((V _arrowThis910, int _argc903, V t_909, V _a906, V _a907, V _a908, V[] _rest904) => {
MC[] _mc911 = _mc;
return InvokeC(I_788, "boing", ref _mc911[108], t_909, ((V)(0.05)));
}, 1, "", true));
InvokeC(I_788, "tone", ref _mc861[110], ((V)(140.4)), ((V)(500D)), ((V)(0.15)), Lit(ref _sh[53], _ln[53], ((V)(200D)), ((V)(0.1)), ((V)(0.12)), ((V)("triangle"))));
InvokeC(I_788, "tone", ref _mc861[111], ((V)(162D)), ((V)(120D)), ((V)(8D)), Lit(ref _sh[54], _ln[54], ((V)(240D)), ((V)(6D)), ((V)("sawtooth")), ((V)(800D)), ((V)(0.06)), ((V)(1D)), Arr(((V)(8D)), ((V)(10D)))));
InvokeC(I_788, "beat", ref _mc861[113], ((V)(164D)), ((V)(168D)), ((V)(0.25)), Fn((V _arrowThis919, int _argc912, V t_918, V _a915, V _a916, V _a917, V[] _rest913) => {
MC[] _mc920 = _mc;
return InvokeC(I_788, "tone", ref _mc920[112], t_918, ((V)(640D)), ((V)(0.1)), Lit(ref _sh[55], _ln[55], ((V)(900D)), ((V)(0.08)), ((V)(0.03))));
}, 1, "", true));
Invoke(I_788, "pad", ((V)(168D)), Arr(((V)(38D)), ((V)(39D)), ((V)(45D))), ((V)(12D)), ((V)(0.035)), ((V)("sawtooth")), ((V)(400D)));
InvokeC(I_788, "boom", ref _mc861[114], ((V)(168.2)), ((V)(0.4)));
InvokeC(I_788, "beat", ref _mc861[117], ((V)(169D)), ((V)(180D)), ((V)(0.8)), Fn((V _arrowThis928, int _argc921, V t_927, V _a924, V _a925, V _a926, V[] _rest922) => {
MC[] _mc929 = _mc;
InvokeC(I_788, "kick", ref _mc929[115], t_927, ((V)(0.25)));
InvokeC(I_788, "kick", ref _mc929[116], Add(t_927, ((V)(0.2))), ((V)(0.2)));
return default;
}, 1, "", true));
InvokeC(I_788, "sparkle", ref _mc861[118], ((V)(180D)), ((V)(84D)));
Call(synth_792, V.Undef, ((V)(181D)), ((V)(200D)), ((V)(1D)), ((V)(3D)));
Invoke(I_788, "pad", ((V)(181D)), Arr(((V)(60D)), ((V)(64D)), ((V)(67D))), ((V)(19D)), ((V)(0.015)), ((V)("triangle")), ((V)(1600D)));
InvokeC(Arr(((V)(72D)), ((V)(74D)), ((V)(76D)), ((V)(79D))), "forEach", ref _mc861[120], Fn((V _arrowThis938, int _argc930, V m_936, V k_937, V _a934, V _a935, V[] _rest931) => {
MC[] _mc939 = _mc;
return InvokeC(I_788, "voice", ref _mc939[119], ((V)((189D + (ToNum(k_937) * 0.6)))), m_936, ((V)(0.6)), ((V)(0.05)));
}, 2, "", true));
Invoke(I_788, "pad", ((V)(200D)), Arr(((V)(50D)), ((V)(57D)), ((V)(62D)), ((V)(66D))), ((V)(10D)), ((V)(0.025)), ((V)("sawtooth")), ((V)(1100D)));
Invoke(I_788, "pad", ((V)(210D)), Arr(((V)(52D)), ((V)(59D)), ((V)(64D)), ((V)(67D))), ((V)(10D)), ((V)(0.025)), ((V)("sawtooth")), ((V)(1100D)));
InvokeC(I_788, "tone", ref _mc861[121], ((V)(201D)), ((V)(160D)), ((V)(3.5)), Lit(ref _sh[56], _ln[56], ((V)(120D)), ((V)(3D)), ((V)(0.12)), ((V)(0.6)), Arr(((V)(3D)), ((V)(8D)))));
InvokeC(I_788, "tone", ref _mc861[122], ((V)(208D)), ((V)(220D)), ((V)(3D)), Lit(ref _sh[57], _ln[57], ((V)(150D)), ((V)(3D)), ((V)(0.1)), ((V)(0.6)), Arr(((V)(3D)), ((V)(8D)))));
Call(theme_793, V.Undef, ((V)(203D)), ((V)((-2D))), ((V)(0.04)));
Call(theme_793, V.Undef, ((V)(212D)), ((V)(0D)), ((V)(0.04)));
InvokeC(I_788, "tone", ref _mc861[123], ((V)(223D)), ((V)(300D)), ((V)(3D)), Lit(ref _sh[58], _ln[58], ((V)(1500D)), ((V)(3D)), ((V)("sawtooth")), ((V)(2500D)), ((V)(0.05)), ((V)(0.4))));
InvokeC(I_788, "crash", ref _mc861[124], ((V)(226D)), ((V)(0.15)));
InvokeC(I_788, "boom", ref _mc861[125], ((V)(226D)), ((V)(0.3)));
Call(synth_792, V.Undef, ((V)(226D)), ((V)(235D)), ((V)(2D)), ((V)(5D)));
Call(theme_793, V.Undef, ((V)(226D)), ((V)(5D)));
InvokeC(Arr(((V)(6D)), ((V)(7.2)), ((V)(8.4)), ((V)(9.6)), ((V)(10.8)), ((V)(12D))), "forEach", ref _mc861[128], Fn((V _arrowThis947, int _argc940, V d_946, V _a943, V _a944, V _a945, V[] _rest941) => {
MC[] _mc948 = _mc;
InvokeC(I_788, "pop", ref _mc948[126], Add(((V)(220D)), d_946), ((V)(0.12)));
InvokeC(I_788, "sparkle", ref _mc948[127], Add(Add(((V)(220D)), d_946), ((V)(0.05))), ((V)((84D + ((ToNum(d_946) * 3D) % 7D)))), ((V)(0.03)));
return default;
}, 1, "", true));
Invoke(I_788, "pad", ((V)(235D)), Arr(((V)(57D)), ((V)(60D)), ((V)(64D)), ((V)(71D))), ((V)(5D)), ((V)(0.02)), ((V)("triangle")), ((V)(1500D)));
InvokeC(Arr(((V)(81D)), ((V)(79D)), ((V)(76D)), ((V)(74D)), ((V)(76D))), "forEach", ref _mc861[130], Fn((V _arrowThis957, int _argc949, V m_955, V k_956, V _a953, V _a954, V[] _rest950) => {
MC[] _mc958 = _mc;
return InvokeC(I_788, "bell", ref _mc958[129], ((V)((235.4 + (ToNum(k_956) * 0.5)))), m_955, ((V)(1D)), ((V)(0.04)));
}, 2, "", true));
return default;
}, 1, "score", false);
SM_8 = GetC(GV("window", ref _ic959[118]), "SquadMovies", ref _ic959[119]);
K_9 = GetC(GV("window", ref _ic959[120]), "MK", ref _ic959[121]);
if (((!(Truthy(SM_8)) || !(Truthy(K_9))) || !(Truthy(GetC(SM_8, "def", ref _ic959[122]))))) {
return default;
}
{ V _t960 = K_9;
if (_t960.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t960));
{ V _t961 = Get(_t960, "D");
D_10 = _t961; }
{ V _t962 = Get(_t960, "P");
P_11 = _t962; }
{ V _t963 = Get(_t960, "E");
E_12 = _t963; }
{ V _t964 = Get(_t960, "kf");
kf_13 = _t964; }
{ V _t965 = Get(_t960, "win");
win_14 = _t965; }
{ V _t966 = Get(_t960, "put");
put_15 = _t966; }
{ V _t967 = Get(_t960, "show");
show_16 = _t967; }
{ V _t968 = Get(_t960, "actor");
actor_17 = _t968; }
{ V _t969 = Get(_t960, "pose");
pose_18 = _t969; }
{ V _t970 = Get(_t960, "go");
go_19 = _t970; }
{ V _t971 = Get(_t960, "dance");
dance_20 = _t971; }
{ V _t972 = Get(_t960, "bub");
bub_21 = _t972; }
{ V _t973 = Get(_t960, "lines");
lines_22 = _t973; }
{ V _t974 = Get(_t960, "parts");
parts_23 = _t974; }
{ V _t975 = Get(_t960, "glow");
glow_24 = _t975; }
{ V _t976 = Get(_t960, "film");
film_25 = _t976; }
{ V _t977 = Get(_t960, "snd");
snd_26 = _t977; }
{ V _t978 = Get(_t960, "rnd");
rnd_27 = _t978; }
{ V _t979 = Get(_t960, "cl");
cl_28 = _t979; }
{ V _t980 = Get(_t960, "lerp");
lerp_29 = _t980; }
{ V _t981 = Get(_t960, "stars");
stars_30 = _t981; } }
W_31 = 52D;
SPR_32 = Arr(((V)("#ff6fa8")), ((V)("#ffd66b")), ((V)("#8fe8ff")), ((V)("#a6f06a")), ((V)("#c9a6ff")), ((V)("#ffffff")));
SHIP_33 = ((V)("<svg viewBox=\"0 0 100 60\" width=\"100\" height=\"60\"><path d=\"M14 30 Q2 18 8 10 Q14 14 22 22Z\" fill=\"#ff8fb8\" stroke=\"#5a2a5a\" stroke-width=\"1.6\"></path><path d=\"M14 34 Q2 46 8 54 Q14 50 22 42Z\" fill=\"#ff8fb8\" stroke=\"#5a2a5a\" stroke-width=\"1.6\"></path><path d=\"M70 26 Q84 24 96 12 L98 16 Q88 30 72 36Z\" fill=\"#dfe8ff\" stroke=\"#5a2a5a\" stroke-width=\"1.6\"></path><ellipse cx=\"44\" cy=\"33\" rx=\"32\" ry=\"20\" fill=\"#eef4ff\" stroke=\"#5a2a5a\" stroke-width=\"1.8\"></ellipse><path d=\"M14 36 Q44 46 76 36\" stroke=\"#8fd4ff\" stroke-width=\"5\" fill=\"none\"></path><path d=\"M28 15 Q44 4 60 15Z\" fill=\"#c9d8ff\" stroke=\"#5a2a5a\" stroke-width=\"1.6\"></path><circle cx=\"44\" cy=\"7\" r=\"3.4\" fill=\"#ffd66b\" stroke=\"#5a2a5a\" stroke-width=\"1.2\"></circle><circle cx=\"50\" cy=\"29\" r=\"8\" fill=\"#8fe8ff\" stroke=\"#5a2a5a\" stroke-width=\"2\"></circle><path d=\"M46 25 Q49 23 52 24\" stroke=\"#fff\" stroke-width=\"1.6\" fill=\"none\"></path><ellipse cx=\"30\" cy=\"24\" rx=\"6\" ry=\"3\" fill=\"#ffffff\" opacity=\"0.7\"></ellipse></svg>"));
FLAME_34 = ((V)("<svg viewBox=\"0 0 40 20\" width=\"40\" height=\"20\"><path d=\"M40 10 Q20 -2 0 10 Q20 22 40 10Z\" fill=\"#ffb84a\"></path><path d=\"M40 10 Q26 3 12 10 Q26 17 40 10Z\" fill=\"#fff3b0\"></path></svg>"));
shipN_35 = Fn((V _arrowThis991, int _argc982, V p_988, V _a985, V _a986, V _a987, V[] _rest983) => {
IC[] _ic994 = _ic;
V g_992 = default;
V f_993 = default;
V z_990 = default;
{ V _t989 = _a985; if (_t989.IsUndef) _t989 = ((V)(10D));
z_990 = _t989; }
g_992 = Call(D_10, V.Undef, p_988, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:100px;height:60px;display:none;z-index:").V(z_990).S(";transform-origin:50% 50%;").End())));
f_993 = Call(D_10, V.Undef, g_992, ((V)("left:-30px;top:23px;width:40px;height:20px;transform-origin:100% 50%;")), FLAME_34);
Call(D_10, V.Undef, g_992, ((V)("left:0;top:0;")), SHIP_33);
SetC(g_992, "_f", f_993, ref _ic994[123]);
return g_992;
return default;
}, 2, "", true);
ship_36 = Fn((V _arrowThis1012, int _argc995, V g_1001, V x_1002, V y_1003, V _a1000, V[] _rest996) => {
MC[] _mc1013 = _mc;
IC[] _ic1014 = _ic;
V k_1005 = default;
V r_1007 = default;
V fl_1009 = default;
V t_1011 = default;
{ V _t1004 = _a1000; if (_t1004.IsUndef) _t1004 = ((V)(1D));
k_1005 = _t1004; }
{ V _t1006 = (_argc995 > 4 ? _rest996[0] : V.Undef); if (_t1006.IsUndef) _t1006 = ((V)(0D));
r_1007 = _t1006; }
{ V _t1008 = (_argc995 > 5 ? _rest996[1] : V.Undef); if (_t1008.IsUndef) _t1008 = ((V)(1D));
fl_1009 = _t1008; }
{ V _t1010 = (_argc995 > 6 ? _rest996[2] : V.Undef); if (_t1010.IsUndef) _t1010 = ((V)(0D));
t_1011 = _t1010; }
Call(put_15, V.Undef, g_1001, x_1002, y_1003, k_1005, r_1007, ((V)(1D)));
SetC(GetC(GetC(g_1001, "_f", ref _ic1014[124]), "style", ref _ic1014[125]), "opacity", InvokeC(fl_1009, "toFixed", ref _mc1013[131], ((V)(2D))), ref _ic1014[126]);
SetC(GetC(GetC(g_1001, "_f", ref _ic1014[127]), "style", ref _ic1014[128]), "transform", ((V)(JsStrBuf.Begin().S("scaleX(").V(InvokeC(((V)(((0.7 + (0.4 * ToNum(fl_1009))) + (0.15 * FdLibm.Sin((ToNum(t_1011) * 40D)))))), "toFixed", ref _mc1013[132], ((V)(3D)))).S(") scaleY(").V(InvokeC(((V)((0.9 + (0.1 * FdLibm.Sin((ToNum(t_1011) * 31D)))))), "toFixed", ref _mc1013[133], ((V)(3D)))).S(")").End())), ref _ic1014[129]);
return default;
}, 7, "", true);
planet_38 = Fn((V _arrowThis1025, int _argc1015, V p_1021, V d_1022, V bg_1023, V ring_1024, V[] _rest1016) => {
V n_1026 = default;
n_1026 = Call(D_10, V.Undef, p_1021, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").V(d_1022).S("px;height:").V(d_1022).S("px;border-radius:50%;background:").V(bg_1023).S(";display:none;").End())));
if (Truthy(ring_1024)) {
Call(D_10, V.Undef, n_1026, ((V)(JsStrBuf.Begin().S("left:").N(((-ToNum(d_1022)) * 0.3)).S("px;top:").N((ToNum(d_1022) * 0.42)).S("px;width:").N((ToNum(d_1022) * 1.6)).S("px;height:").N((ToNum(d_1022) * 0.16)).S("px;border-radius:50%;border:2px solid ").V(ring_1024).S(";box-sizing:border-box;transform:rotate(-12deg);").End())));
}
return n_1026;
return default;
}, 4, "", true);
burst_40 = Fn((V _arrowThis1040, int _argc1027, V p_1033, V n_1034, V x0_1035, V y0_1036, V[] _rest1028) => {
V t0_1037 = default;
V sz_1039 = default;
t0_1037 = (_argc1027 > 4 ? _rest1028[0] : V.Undef);
{ V _t1038 = (_argc1027 > 5 ? _rest1028[1] : V.Undef); if (_t1038.IsUndef) _t1038 = ((V)(1D));
sz_1039 = _t1038; }
return Call(parts_23, V.Undef, p_1033, n_1034, ((V)("width:4px;height:2px;border-radius:1px;z-index:12;")), V.Null, Fn((V _arrowThis1049, int _argc1041, V i_1047, V t_1048, V _a1045, V _a1046, V[] _rest1042) => {
double d_1050 = 0;
V r_1051 = default;
double a_1052 = 0;
double s_1053 = 0;
d_1050 = (ToNum(t_1048) - ToNum(t0_1037));
if (((d_1050 < 0D) || (d_1050 > 1.6))) {
return V.Null;
}
r_1051 = Call(rnd_27, V.Undef, ((V)(((ToNum(i_1047) * 13D) + Round(ToNum(x0_1035))))));
a_1052 = ((ToNum(Call(r_1051, V.Undef)) * System.Math.PI) * 2D);
s_1053 = ((30D + (ToNum(Call(r_1051, V.Undef)) * 50D)) * ToNum(sz_1039));
return Lit(ref _sh[59], _ln[59], Add(x0_1035, ((V)(((FdLibm.Cos(a_1052) * s_1053) * (1D - FdLibm.Exp(((-d_1050) * 4D))))))), Add(Add(y0_1036, ((V)(((FdLibm.Sin(a_1052) * s_1053) * (1D - FdLibm.Exp(((-d_1050) * 4D))))))), ((V)(((d_1050 * d_1050) * 10D)))), ((V)(((a_1052 * 57D) + (d_1050 * 400D)))), ((V)((1D - (d_1050 / 1.6)))));
return default;
}, 2, "", true));
}, 6, "", true);
paint_41 = Fn((V _arrowThis1061, int _argc1054, V L_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
MC[] _mc1072 = _mc;
InvokeC(new ArrBuilder().Spread(InvokeC(L_1060, "querySelectorAll", ref _mc1072[134], ((V)("div")))).V, "forEach", ref _mc1072[135], Fn((V _arrowThis1070, int _argc1062, V n_1068, V i_1069, V _a1066, V _a1067, V[] _rest1063) => {
IC[] _ic1071 = _ic;
if ((SEqS(GetC(GetC(n_1068, "style", ref _ic1071[130]), "width", ref _ic1071[131]), "4px") && SEqS(GetC(GetC(n_1068, "style", ref _ic1071[132]), "height", ref _ic1071[133]), "2px"))) {
SetC(GetC(n_1068, "style", ref _ic1071[134]), "background", GetIdx(SPR_32, (ToNum(i_1069) % 6D)), ref _ic1071[135]);
}
return default;
}, 2, "", true));
return default;
}, 1, "", true);
InvokeC(SM_8, "def", ref _mc1083[136], ((V)("trek")), Lit(ref _sh[61], _ln[61], mk_42, score_43, Fn((V _arrowThis1080, int _argc1073, V t_1079, V _a1076, V _a1077, V _a1078, V[] _rest1074) => {
V on_1081 = default;
double x_1082 = 0;
on_1081 = ((((((GeN(t_1079, 10D) && LtN(t_1079, 32D)) || (GeN(t_1079, 64.5) && LtN(t_1079, 105D))) || (GeN(t_1079, 121D) && LtN(t_1079, 130D))) || (GeN(t_1079, 181D) && LtN(t_1079, 200D))) || (GeN(t_1079, 226D) && LtN(t_1079, 235D))) ? V.True : V.False);
if (!(Truthy(on_1081))) {
return V.Null;
}
x_1082 = (ToNum(t_1079) / 0.5);
return Lit(ref _sh[60], _ln[60], ((V)(System.Math.Floor(x_1082))), ((V)((x_1082 - System.Math.Floor(x_1082)))), ((V)(0.8)));
return default;
}, 1, "beat", true), Arr(Arr(((V)(10.5)), ((V)("cheer"))), Arr(((V)(41D)), ((V)("laugh"))), Arr(((V)(74.8)), ((V)("gasp"))), Arr(((V)(85D)), ((V)("cheer"))), Arr(((V)(100.5)), ((V)("cheer"))), Arr(((V)(120D)), ((V)("laugh"))), Arr(((V)(140.5)), ((V)("laugh"))), Arr(((V)(145D)), ((V)("doze"))), Arr(((V)(168.4)), ((V)("hide"))), Arr(((V)(183D)), ((V)("laugh"))), Arr(((V)(201D)), ((V)("wake"))), Arr(((V)(202D)), ((V)("gasp"))), Arr(((V)(224D)), ((V)("cheer"))), Arr(((V)(230D)), ((V)("cheer"))))));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
