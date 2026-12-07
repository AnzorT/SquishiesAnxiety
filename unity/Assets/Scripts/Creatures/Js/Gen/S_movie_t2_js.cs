// movie-t2.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movie_t2_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(123);
_mc = NewMC(102);
_sh = new Shape[70];
_ln = new string[][] {
new string[] { "flash", "dark", "spot", "cam" },
new string[] { "m" },
new string[] { "m", "gy", "f" },
new string[] { "m" },
new string[] { "m" },
new string[] { "m" },
new string[] { "m" },
new string[] { "y", "m", "f" },
new string[] { "lens" },
new string[] { "dark", "spot" },
new string[] { "b", "h" },
new string[] { "x", "y", "k", "o" },
new string[] { "m" },
new string[] { "m", "gy" },
new string[] { "lens" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "sx", "sy", "r" },
new string[] { "dark", "spot" },
new string[] { "b", "m", "h" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "k", "o" },
new string[] { "m" },
new string[] { "m", "gy" },
new string[] { "lens" },
new string[] { "m" },
new string[] { "m" },
new string[] { "y", "m", "f" },
new string[] { "x", "y", "v", "r", "sx", "sy", "sh" },
new string[] { "dark", "spot" },
new string[] { "b", "p" },
new string[] { "m" },
new string[] { "m", "gy" },
new string[] { "x", "y", "v" },
new string[] { "dark", "spot" },
new string[] { "b", "h" },
new string[] { "x", "y", "k", "r", "o" },
new string[] { "m" },
new string[] { "m", "h" },
new string[] { "y", "f" },
new string[] { "m" },
new string[] { "m", "gy" },
new string[] { "lens" },
new string[] { "x", "y", "v" },
new string[] { "flash", "dark" },
new string[] { "c", "h", "b" },
new string[] { "length" },
new string[] { "m" },
new string[] { "m", "gy" },
new string[] { "lens" },
new string[] { "y", "m", "f" },
new string[] { "dark", "spot", "cam" },
new string[] { "b", "h" },
new string[] { "x", "y", "k", "o" },
new string[] { "m" },
new string[] { "m", "gy", "f" },
new string[] { "x", "y", "v", "gy", "r" },
new string[] { "x", "y", "v" },
new string[] { "flash", "dark" },
new string[] { "j", "b" },
new string[] { "x", "y", "k", "r", "o" },
new string[] { "tip" },
new string[] { "x", "y", "v", "gy" },
new string[] { "dark" },
new string[] { "j", "b" },
new string[] { "rgb" },
new string[] { "to", "slide", "vol", "type" },
new string[] { "to", "slide", "vol" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "n", "ph", "amp" },
new string[] { "mk", "score", "beat", "cues" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc692 = _mc;
IC[] _ic606 = _ic;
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
V rain_24 = default;
V lightning_25 = default;
V glow_26 = default;
V film_27 = default;
V snd_28 = default;
V rnd_29 = default;
V cl_30 = default;
V lerp_31 = default;
double FY_32 = 0;
double W_33 = 0;
V HAT_34 = default;
V LENS_35 = default;
V LANT_36 = default;
V LAMP_37 = default;
V PIE_38 = default;
V bakery_39 = default;
V boo_40 = default;
V hoot_41 = default;
V mk_42 = default;
V score_43 = default;
if (_self1.IsNullish) _self1 = GlobalV;
bakery_39 = Fn((V _self44, int _argc45, V L_51, V seed_52, V _a49, V _a50, V[] _rest46) => {
MC[] _mc85 = _mc;
V cam_53 = default;
V w_54 = default;
V moon_55 = default;
V rn_56 = default;
V wf_57 = default;
V ctr_58 = default;
V plate_59 = default;
V lamp_60 = default;
V act_61 = default;
V dark_62 = default;
V fl_63 = default;
if (_self44.IsNullish) _self44 = GlobalV;
cam_53 = Call(D_10, V.Undef, L_51, ((V)("left:0;top:0;width:320px;height:180px;transform-origin:160px 110px;")));
Call(D_10, V.Undef, cam_53, ((V)("left:-40px;top:0;width:800px;height:142px;background:linear-gradient(#141a42,#26306a 70%,#2e3a78);")));
Call(D_10, V.Undef, cam_53, ((V)("left:-40px;top:96px;width:800px;height:46px;background:repeating-linear-gradient(90deg,#3a2f5e 0 18px,#342a56 18px 20px);border-top:3px solid #4b3f78;")));
w_54 = Call(D_10, V.Undef, cam_53, ((V)("left:228px;top:18px;width:66px;height:54px;overflow:hidden;border:4px solid #4b3f78;background:linear-gradient(#0b1030,#1c2a62);")));
moon_55 = Call(D_10, V.Undef, w_54, ((V)("left:38px;top:6px;width:16px;height:16px;border-radius:50%;background:#fff6c8;box-shadow:0 0 12px 4px rgba(255,246,200,0.5);")));
Call(D_10, V.Undef, w_54, ((V)("left:31px;top:0;width:3px;height:100%;background:#4b3f78;")));
Call(D_10, V.Undef, w_54, ((V)("left:0;top:24px;width:100%;height:3px;background:#4b3f78;")));
rn_56 = Call(rain_24, V.Undef, w_54, ((V)(26D)), seed_52);
wf_57 = Call(D_10, V.Undef, w_54, ((V)("inset:0;background:#dfe8ff;opacity:0;")));
InvokeC(Arr(Arr(((V)(20D)), ((V)(26D))), Arr(((V)(20D)), ((V)(58D)))), "forEach", ref _mc85[1], Fn((V _arrowThis75, int _argc64, V _a66, V _a67, V _a68, V _a69, V[] _rest65) => {
MC[] _mc84 = _mc;
V x_72 = default;
V y_74 = default;
{ V _t70 = ListOf(_a66);
{ V _t71 = GetIdx(_t70, 0D);
x_72 = _t71; }
{ V _t73 = GetIdx(_t70, 1D);
y_74 = _t73; }
}
Call(D_10, V.Undef, cam_53, ((V)(JsStrBuf.Begin().S("left:").V(x_72).S("px;top:").V(y_74).S("px;width:70px;height:4px;background:#5a4a86;").End())));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc84[0], Fn((V _arrowThis83, int _argc76, V k_82, V _a79, V _a80, V _a81, V[] _rest77) => {
return Call(D_10, V.Undef, cam_53, ((V)(JsStrBuf.Begin().S("left:").V(Add(Add(x_72, ((V)(6D))), ((V)((ToNum(k_82) * 22D))))).S("px;top:").N(((ToNum(y_74) - 14D) + ((ToNum(k_82) % 2D) * 3D))).S("px;width:13px;height:").N((14D - ((ToNum(k_82) % 2D) * 3D))).S("px;border-radius:3px 3px 2px 2px;background:").V(GetK(Arr(((V)("#6a5aa6")), ((V)("#8a6ab6")), ((V)("#5a7ab6"))), k_82)).S(";border:1px solid #2a2050;").End())));
}, 1, "", true));
return default;
}, 1, "", true));
Call(D_10, V.Undef, cam_53, ((V)("left:-40px;top:142px;width:800px;height:40px;background:repeating-conic-gradient(#1e1a40 0% 25%,#2c2856 0% 50%) 0 0/28px 14px;")));
ctr_58 = Call(D_10, V.Undef, cam_53, ((V)("left:96px;top:106px;width:128px;height:44px;")));
Call(D_10, V.Undef, ctr_58, ((V)("left:0;top:6px;width:128px;height:38px;border-radius:2px;background:linear-gradient(#5a4a8a,#3e3270);")));
Call(D_10, V.Undef, ctr_58, ((V)("left:-4px;top:0;width:136px;height:7px;border-radius:3px;background:#8a7ac0;")));
Call(D_10, V.Undef, ctr_58, ((V)("left:10px;top:16px;width:50px;height:20px;border:2px solid #6a5aa0;border-radius:2px;box-sizing:border-box;")));
Call(D_10, V.Undef, ctr_58, ((V)("left:68px;top:16px;width:50px;height:20px;border:2px solid #6a5aa0;border-radius:2px;box-sizing:border-box;")));
plate_59 = Call(D_10, V.Undef, cam_53, ((V)("left:140px;top:96px;width:40px;height:12px;")), ((V)("<svg viewBox=\"0 0 40 12\" width=\"40\" height=\"12\"><ellipse cx=\"20\" cy=\"8\" rx=\"19\" ry=\"3.6\" fill=\"#dfe6ff\" stroke=\"#8a90c0\" stroke-width=\"0.8\"></ellipse><path d=\"M17 11 L23 11 L22 6 L18 6Z\" fill=\"#c2c8ee\"></path><circle cx=\"14\" cy=\"7\" r=\"0.9\" fill=\"#a8743a\"></circle><circle cx=\"25\" cy=\"7.6\" r=\"0.8\" fill=\"#a8743a\"></circle><circle cx=\"20\" cy=\"6.6\" r=\"0.7\" fill=\"#a8743a\"></circle></svg>")));
Call(D_10, V.Undef, cam_53, ((V)("left:186px;top:91px;width:26px;height:16px;border-radius:2px;background:#fff6dc;border:1px solid #8a7050;font-size:5.2px;line-height:7px;color:#5a3420;text-align:center;padding-top:1px;box-sizing:border-box;")), ((V)("MOON<br>PIE")));
lamp_60 = Call(D_10, V.Undef, cam_53, ((V)("left:150px;top:0;width:20px;height:26px;")), ((V)("<svg viewBox=\"0 0 20 26\" width=\"20\" height=\"26\"><path d=\"M10 0 L10 12\" stroke=\"#4b3f78\" stroke-width=\"1.5\"></path><path d=\"M3 20 L6 12 L14 12 L17 20Z\" fill=\"#6a5aa6\"></path></svg>")));
act_61 = Call(D_10, V.Undef, cam_53, ((V)("left:0;top:0;width:320px;height:180px;")));
dark_62 = Call(D_10, V.Undef, L_51, ((V)("inset:0;pointer-events:none;")));
fl_63 = Call(D_10, V.Undef, L_51, ((V)("inset:0;background:#e6eeff;opacity:0;pointer-events:none;")));
return NewObj(6).Put("cam", cam_53).Put("act", act_61).Put("ctr", ctr_58).Put("plate", plate_59).Put("lamp", lamp_60).Put("upd", Fn((V _self86, int _argc87, V t_93, V _a90, V _a91, V _a92, V[] _rest88) => {
MC[] _mc101 = _mc;
IC[] _ic99 = _ic;
V l_96 = default;
V d_97 = default;
V sp_98 = default;
V o_95 = default;
if (_self86.IsNullish) _self86 = GlobalV;
{ V _t94 = _a90; if (_t94.IsUndef) _t94 = NewObj(0).V;
o_95 = _t94; }
Call(rn_56, V.Undef, t_93);
l_96 = (GetC(o_95, "flash", ref _ic99[0]) is var _t100 && Truthy(_t100) ? _t100 : ((V)(0D)));
SetC(GetC(wf_57, "style", ref _ic99[1]), "opacity", InvokeC(((V)((ToNum(l_96) * 0.8))), "toFixed", ref _mc101[2], ((V)(3D))), ref _ic99[2]);
SetC(GetC(fl_63, "style", ref _ic99[3]), "opacity", InvokeC(((V)((ToNum(l_96) * 0.55))), "toFixed", ref _mc101[3], ((V)(3D))), ref _ic99[4]);
d_97 = (GetC(o_95, "dark", ref _ic99[5]) is var _t102 && !_t102.IsNullish ? _t102 : ((V)(0.55)));
sp_98 = GetC(o_95, "spot", ref _ic99[6]);
SetC(GetC(dark_62, "style", ref _ic99[7]), "background", ((V)((Truthy(sp_98) ? JsStrBuf.Begin().S("radial-gradient(circle at ").V(GetI(sp_98, 0)).S("px ").V(GetI(sp_98, 1)).S("px, rgba(6,8,28,0) ").V(GetI(sp_98, 2)).S("px, rgba(6,8,28,").V(d_97).S(") ").N((ToNum(GetI(sp_98, 2)) * 1.8)).S("px)").End() : JsStrBuf.Begin().S("rgba(6,8,28,").V(d_97).S(")").End()))), ref _ic99[8]);
if (Truthy(GetC(o_95, "cam", ref _ic99[9]))) {
SetC(GetC(cam_53, "style", ref _ic99[13]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC((GetI(GetC(o_95, "cam", ref _ic99[10]), 0) is var _t103 && Truthy(_t103) ? _t103 : ((V)(0D))), "toFixed", ref _mc101[4], ((V)(1D)))).S("px,").V(InvokeC((GetI(GetC(o_95, "cam", ref _ic99[11]), 1) is var _t104 && Truthy(_t104) ? _t104 : ((V)(0D))), "toFixed", ref _mc101[5], ((V)(1D)))).S("px) scale(").V(InvokeC((GetI(GetC(o_95, "cam", ref _ic99[12]), 2) is var _t105 && Truthy(_t105) ? _t105 : ((V)(1D))), "toFixed", ref _mc101[6], ((V)(3D)))).S(")").End())), ref _ic99[14]);
}
return default;
}, 2, "upd", false)).V;
return default;
}, 2, "bakery", false);
mk_42 = Fn((V _self106, int _argc107, V _a109, V _a110, V _a111, V _a112, V[] _rest108) => {
MC[] _mc145 = _mc;
V S_113 = default;
if (_self106.IsNullish) _self106 = GlobalV;
S_113 = Arr();
PushC(S_113, ref _mc145[10], NewObj(5).Put("a", ((V)(0D))).Put("b", ((V)(14D))).Put("rgb", ((V)("120,140,255"))).Put("lit", Fn((V _arrowThis121, int _argc114, V t_120, V _a117, V _a118, V _a119, V[] _rest115) => {
return ((V)((0.4 + (ToNum(Call(lightning_25, V.Undef, t_120, Arr(((V)(8.5)), ((V)(11.2))))) * 0.8))));
}, 1, "lit", true)).Put("mk", Fn((V _self122, int _argc123, V L_129, V _a126, V _a127, V _a128, V[] _rest124) => {
V B_130 = default;
V ti_131 = default;
if (_self122.IsNullish) _self122 = GlobalV;
B_130 = Call(bakery_39, V.Undef, L_129, ((V)(3D)));
ti_131 = Call(D_10, V.Undef, L_129, ((V)("left:0;top:34px;width:320px;text-align:center;font-family:'Creepster',cursive;font-size:30px;line-height:1.05;color:#c8f08a;text-shadow:0 0 10px rgba(150,255,120,0.6),0 3px 0 #1a1040;letter-spacing:1px;z-index:40;")), ((V)("WHO ATE THE<br>MOON PIE?")));
return Fn((V _arrowThis139, int _argc132, V t_138, V _a135, V _a136, V _a137, V[] _rest133) => {
MC[] _mc143 = _mc;
IC[] _ic144 = _ic;
V l_140 = default;
V z_141 = default;
double cx_142 = 0;
l_140 = Call(lightning_25, V.Undef, t_138, Arr(((V)(8.5)), ((V)(11.2))));
SetC(GetC(ti_131, "style", ref _ic144[15]), "opacity", InvokeC(((V)((ToNum(Call(P_11, V.Undef, t_138, ((V)(0.6)), ((V)(2D)))) * (1D - ToNum(Call(P_11, V.Undef, t_138, ((V)(6D)), ((V)(7D)))))))), "toFixed", ref _mc143[7], ((V)(3D))), ref _ic144[16]);
SetC(GetC(ti_131, "style", ref _ic144[17]), "transform", ((V)(JsStrBuf.Begin().S("translateY(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_138) * 2D)) * 2D))), "toFixed", ref _mc143[8], ((V)(1D)))).S("px)").End())), ref _ic144[18]);
z_141 = Call(kf_13, V.Undef, t_138, Arr(Arr(((V)(6.5)), ((V)(1D))), Arr(((V)(12D)), ((V)(1.9)))));
cx_142 = ((1D - ToNum(z_141)) * 0D);
InvokeC(B_130, "upd", ref _mc143[9], t_138, Lit(ref _sh[0], _ln[0], l_140, ((V)((0.5 + (0.2 * ToNum(Call(P_11, V.Undef, t_138, ((V)(6D)), ((V)(8D)))))))), Arr(((V)(160D)), ((V)(100D)), ((V)((30D + (25D * ToNum(l_140)))))), Arr(((V)(cx_142)), ((V)(((ToNum(z_141) - 1D) * 10D))), z_141)));
SetC(GetC(GetC(B_130, "cam", ref _ic144[19]), "style", ref _ic144[20]), "transformOrigin", ((V)("160px 102px")), ref _ic144[21]);
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[14], NewObj(4).Put("a", ((V)(14D))).Put("b", ((V)(26D))).Put("rgb", ((V)("120,140,255"))).Put("mk", Fn((V _self146, int _argc147, V L_153, V _a150, V _a151, V _a152, V[] _rest148) => {
IC[] _ic158 = _ic;
V B_154 = default;
V b_155 = default;
V h_156 = default;
V sp_157 = default;
if (_self146.IsNullish) _self146 = GlobalV;
B_154 = Call(bakery_39, V.Undef, L_153, ((V)(5D)));
b_155 = Call(boo_40, V.Undef, GetC(B_154, "act", ref _ic158[22]));
h_156 = Call(hoot_41, V.Undef, GetC(B_154, "act", ref _ic158[23]));
sp_157 = Call(bub_21, V.Undef, L_153);
return Fn((V _arrowThis166, int _argc159, V t_165, V _a162, V _a163, V _a164, V[] _rest160) => {
MC[] _mc171 = _mc;
IC[] _ic169 = _ic;
V bs_167 = default;
V hs_168 = default;
bs_167 = Call(go_19, V.Undef, t_165, Arr(Arr(((V)(0D)), ((V)((-30D))), ((V)(150D)), Lit(ref _sh[1], _ln[1], ((V)("float")))), Arr(((V)(3D)), ((V)(118D)), ((V)(150D)))), Lit(ref _sh[2], _ln[2], ((V)("float")), ((V)(FY_32)), ((V)("front"))));
hs_168 = Call(go_19, V.Undef, t_165, Arr(Arr(((V)(0.8)), ((V)(350D))), Arr(((V)(1.3)), ((V)(320D)), V.Null, Lit(ref _sh[3], _ln[3], ((V)("hop")))), Arr(((V)(1.8)), ((V)(290D)), V.Null, Lit(ref _sh[4], _ln[4], ((V)("hop")))), Arr(((V)(2.3)), ((V)(260D)), V.Null, Lit(ref _sh[5], _ln[5], ((V)("hop")))), Arr(((V)(2.8)), ((V)(232D)), V.Null, Lit(ref _sh[6], _ln[6], ((V)("hop")))), Arr(((V)(3.3)), ((V)(206D)))), Lit(ref _sh[7], _ln[7], ((V)(FY_32)), ((V)("hop")), ((V)("front"))));
InvokeC(b_155, "put", ref _mc171[11], bs_167, Lit(ref _sh[8], _ln[8], (Truthy((bs_167 is var _t170 && !Truthy(_t170) ? _t170 : (GtN(t_165, 3D) ? V.True : V.False))) ? Arr(Add(GetC(bs_167, "x", ref _ic169[24]), ((V)(22D))), ((V)(((ToNum(GetC(bs_167, "y", ref _ic169[25])) - 30D) + (FdLibm.Sin((ToNum(t_165) * 3D)) * 2D)))), ((V)((-10D)))) : V.Null)));
InvokeC(h_156, "put", ref _mc171[12], hs_168);
InvokeC(B_154, "upd", ref _mc171[13], t_165, Lit(ref _sh[9], _ln[9], ((V)(0.42)), (Truthy(hs_168) ? Arr(Add(GetC(hs_168, "x", ref _ic169[26]), ((V)(19D))), ((V)((ToNum(GetC(hs_168, "y", ref _ic169[27])) - 24D))), ((V)(50D))) : V.Null)));
Call(lines_22, V.Undef, sp_157, t_165, Arr(Arr(((V)(2.6)), ((V)(5.4)), ((V)("A crime... at the bakery!")), ((V)("b"))), Arr(((V)(5.8)), ((V)(8.6)), ((V)("Hoo... who did this?")), ((V)("h"))), Arr(((V)(9D)), ((V)(11.8)), ((V)("Line up the suspects!")), ((V)("b")))), Lit(ref _sh[10], _ln[10], (bs_167 is var _t172 && !Truthy(_t172) ? _t172 : Arr(GetC(bs_167, "x", ref _ic169[28]), ((V)((ToNum(GetC(bs_167, "y", ref _ic169[29])) - 60D))))), (hs_168 is var _t173 && !Truthy(_t173) ? _t173 : Arr(GetC(hs_168, "x", ref _ic169[30]), ((V)((ToNum(GetC(hs_168, "y", ref _ic169[31])) - 54D)))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[18], NewObj(4).Put("a", ((V)(26D))).Put("b", ((V)(46D))).Put("rgb", ((V)("150,160,255"))).Put("mk", Fn((V _self174, int _argc175, V L_181, V _a178, V _a179, V _a180, V[] _rest176) => {
IC[] _ic189 = _ic;
V B_182 = default;
V b_183 = default;
V h_184 = default;
V m_185 = default;
V sp_186 = default;
V cone_187 = default;
V fl_188 = default;
if (_self174.IsNullish) _self174 = GlobalV;
B_182 = Call(bakery_39, V.Undef, L_181, ((V)(7D)));
b_183 = Call(boo_40, V.Undef, GetC(B_182, "act", ref _ic189[32]));
h_184 = Call(hoot_41, V.Undef, GetC(B_182, "act", ref _ic189[33]));
m_185 = Call(actor_17, V.Undef, GetC(B_182, "act", ref _ic189[34]), ((V)("mochi")), ((V)(W_33)));
sp_186 = Call(bub_21, V.Undef, L_181);
cone_187 = Call(D_10, V.Undef, GetC(B_182, "act", ref _ic189[35]), ((V)("left:118px;top:20px;width:84px;height:140px;background:linear-gradient(rgba(255,240,180,0.35),rgba(255,240,180,0.04));clip-path:polygon(40% 0,60% 0,100% 100%,0 100%);")));
fl_188 = Call(parts_23, V.Undef, GetC(B_182, "act", ref _ic189[36]), ((V)(22D)), ((V)("width:10px;height:10px;border-radius:50%;background:#ffffff;z-index:8;")), V.Null, Fn((V _arrowThis198, int _argc190, V i_196, V t_197, V _a194, V _a195, V[] _rest191) => {
double d_199 = 0;
V r_200 = default;
double a_201 = 0;
double s_202 = 0;
double e_203 = 0;
d_199 = (ToNum(t_197) - 10.2);
if (((d_199 < 0D) || (d_199 > 2.6))) {
return V.Null;
}
r_200 = Call(rnd_29, V.Undef, ((V)(((ToNum(i_196) * 7D) + 1D))));
a_201 = (System.Math.PI * (0.65 + (ToNum(Call(r_200, V.Undef)) * 0.7)));
s_202 = (40D + (ToNum(Call(r_200, V.Undef)) * 70D));
e_203 = (1D - FdLibm.Exp(((-d_199) * 3D)));
return Lit(ref _sh[11], _ln[11], ((V)((160D + ((FdLibm.Cos(a_201) * s_202) * e_203)))), ((V)(((128D + (((FdLibm.Sin(a_201) * s_202) * 0.5) * e_203)) - (d_199 * 6D)))), ((V)((0.8 + (d_199 * 1.2)))), ((V)((0.9 * (1D - (d_199 / 2.6))))));
return default;
}, 2, "", true));
return Fn((V _arrowThis211, int _argc204, V t_210, V _a207, V _a208, V _a209, V[] _rest205) => {
MC[] _mc218 = _mc;
IC[] _ic217 = _ic;
double blow_212 = 0;
V bs_213 = default;
V sn_214 = default;
double lx_215 = 0;
V lens_216 = default;
blow_212 = (ToNum(Call(P_11, V.Undef, t_210, ((V)(10.2)), ((V)(10.5)))) * (1D - ToNum(Call(P_11, V.Undef, t_210, ((V)(12D)), ((V)(13.5))))));
bs_213 = Call(go_19, V.Undef, t_210, Arr(Arr(((V)(0D)), ((V)(100D)), ((V)(150D)), Lit(ref _sh[12], _ln[12], ((V)("float"))))), Lit(ref _sh[13], _ln[13], ((V)("float")), ((V)(FY_32))));
sn_214 = ((GtN(t_210, 8.5) && LtN(t_210, 10.2)) ? Call(P_11, V.Undef, t_210, ((V)(8.5)), ((V)(10.1)), GetC(E_12, "in", ref _ic217[37])) : ((V)(((GeN(t_210, 10.2) && LtN(t_210, 10.6)) ? (1D - ToNum(Call(P_11, V.Undef, t_210, ((V)(10.2)), ((V)(10.45))))) : 0D))));
if (Truthy(bs_213)) {
OpSetC(bs_213, "x", 1, ((V)((blow_212 * 34D))), ref _ic217[38]);
OpSetC(bs_213, "r", 0, ((V)((blow_212 * (-30D)))), ref _ic217[39]);
}
lx_215 = (LtN(t_210, 9D) ? (140D + (FdLibm.Sin((ToNum(t_210) * 1.6)) * 14D)) : (120D - (blow_212 * 30D)));
lens_216 = Arr(((V)(lx_215)), ((V)((118D + (FdLibm.Cos((ToNum(t_210) * 1.3)) * 6D)))), ((V)((-20D))));
InvokeC(b_183, "put", ref _mc218[15], bs_213, Lit(ref _sh[14], _ln[14], lens_216));
InvokeC(h_184, "put", ref _mc218[16], Lit(ref _sh[15], _ln[15], ((V)(250D)), ((V)(FY_32)), ((V)("front")), ((V)((FdLibm.Sin((ToNum(t_210) * 2D)) * 2D)))));
Call(pose_18, V.Undef, m_185, Lit(ref _sh[16], _ln[16], ((V)(160D)), ((V)(FY_32)), ((V)("front")), ((V)(((1D - (0.1 * ToNum(sn_214))) + (0.14 * ((GeN(t_210, 10.2) && LtN(t_210, 10.5)) ? 1D : 0D))))), ((V)(((1D + (0.14 * ToNum(sn_214))) - (0.2 * ((GeN(t_210, 10.2) && LtN(t_210, 10.5)) ? 1D : 0D))))), ((V)(((GtN(t_210, 10.5) && LtN(t_210, 12D)) ? (FdLibm.Sin((ToNum(t_210) * 20D)) * 4D) : 0D)))));
Call(fl_188, V.Undef, t_210);
InvokeC(B_182, "upd", ref _mc218[17], t_210, Lit(ref _sh[17], _ln[17], ((V)(0.6)), Arr(((V)(160D)), ((V)(120D)), ((V)(38D)))));
SetC(GetC(cone_187, "style", ref _ic217[40]), "opacity", ((V)("1")), ref _ic217[41]);
Call(lines_22, V.Undef, sp_186, t_210, Arr(Arr(((V)(2D)), ((V)(5D)), ((V)("Powder on your face, Mochi?")), ((V)("b"))), Arr(((V)(5.5)), ((V)(8D)), ((V)("I... I...")), ((V)("m"))), Arr(((V)(8.4)), ((V)(10.1)), ((V)("A... a... a...")), ((V)("m"))), Arr(((V)(10.2)), ((V)(11.4)), ((V)("ACHOO!")), ((V)("m"))), Arr(((V)(11.8)), ((V)(14.6)), ((V)("Just flour! Sorry!")), ((V)("m"))), Arr(((V)(15D)), ((V)(18.6)), ((V)("Not our pie thief.")), ((V)("h")))), Lit(ref _sh[18], _ln[18], (bs_213 is var _t219 && !Truthy(_t219) ? _t219 : Arr(GetC(bs_213, "x", ref _ic217[42]), ((V)((ToNum(GetC(bs_213, "y", ref _ic217[43])) - 60D))))), Arr(((V)(160D)), ((V)(104D))), Arr(((V)(250D)), ((V)(104D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[22], NewObj(4).Put("a", ((V)(46D))).Put("b", ((V)(62D))).Put("rgb", ((V)("150,160,255"))).Put("mk", Fn((V _self220, int _argc221, V L_227, V _a224, V _a225, V _a226, V[] _rest222) => {
IC[] _ic236 = _ic;
V B_228 = default;
V b_229 = default;
V h_230 = default;
V pu_231 = default;
V sp_232 = default;
V tray_233 = default;
V zz_234 = default;
V gl_235 = default;
if (_self220.IsNullish) _self220 = GlobalV;
B_228 = Call(bakery_39, V.Undef, L_227, ((V)(9D)));
b_229 = Call(boo_40, V.Undef, GetC(B_228, "act", ref _ic236[44]));
h_230 = Call(hoot_41, V.Undef, GetC(B_228, "act", ref _ic236[45]));
pu_231 = Call(actor_17, V.Undef, GetC(B_228, "act", ref _ic236[46]), ((V)("puddi")), ((V)((W_33 - 6D))));
sp_232 = Call(bub_21, V.Undef, L_227);
tray_233 = Call(D_10, V.Undef, GetC(B_228, "act", ref _ic236[47]), ((V)("left:198px;top:101px;width:60px;height:7px;border-radius:3px;background:linear-gradient(#cfd4ee,#8a90c0);")));
zz_234 = Call(parts_23, V.Undef, GetC(B_228, "act", ref _ic236[48]), ((V)(3D)), ((V)("font-family:'Fredoka',sans-serif;font-weight:700;font-size:11px;color:#c9d4ff;z-index:8;")), ((V)("z")), Fn((V _arrowThis245, int _argc237, V i_243, V t_244, V _a241, V _a242, V[] _rest238) => {
double a_246 = 0;
if (GtN(t_244, 7D)) {
return V.Null;
}
a_246 = (((ToNum(t_244) * 0.45) + (ToNum(i_243) / 3D)) % 1D);
return Lit(ref _sh[19], _ln[19], ((V)(((236D + (a_246 * 16D)) + (FdLibm.Sin((a_246 * 6D)) * 3D)))), ((V)((70D - (a_246 * 30D)))), ((V)((0.7 + (a_246 * 0.8)))), ((V)(FdLibm.Sin((System.Math.PI * a_246)))));
return default;
}, 2, "", true));
gl_235 = Call(parts_23, V.Undef, GetC(B_228, "act", ref _ic236[49]), ((V)(2D)), ((V)("width:6px;height:6px;border-radius:50%;background:#ffd88a;box-shadow:0 0 6px 2px #ffb84a;z-index:8;")), V.Null, Fn((V _arrowThis255, int _argc247, V i_253, V t_254, V _a251, V _a252, V[] _rest248) => {
return (LtN(t_254, 5.5) ? Lit(ref _sh[20], _ln[20], ((V)((222D + (ToNum(i_253) * 9D)))), ((V)((86D + (ToNum(i_253) * 2D)))), ((V)((0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_254) * 4D))), i_253)))))))), ((V)(0.8))) : V.Null);
}, 2, "", true));
return Fn((V _arrowThis263, int _argc256, V t_262, V _a259, V _a260, V _a261, V[] _rest257) => {
MC[] _mc267 = _mc;
IC[] _ic266 = _ic;
V up_264 = default;
V hs_265 = default;
up_264 = Call(P_11, V.Undef, t_262, ((V)(7D)), ((V)(7.35)), GetC(E_12, "back", ref _ic266[50]));
InvokeC(b_229, "put", ref _mc267[19], Call(go_19, V.Undef, t_262, Arr(Arr(((V)(0D)), ((V)(118D)), ((V)(150D)), Lit(ref _sh[21], _ln[21], ((V)("float"))))), Lit(ref _sh[22], _ln[22], ((V)("float")), ((V)(FY_32)))), Lit(ref _sh[23], _ln[23], ((GtN(t_262, 2D) && LtN(t_262, 6D)) ? Arr(((V)(226D)), ((V)(92D)), ((V)((-10D)))) : V.Null)));
hs_265 = Call(go_19, V.Undef, t_262, Arr(Arr(((V)(0D)), ((V)(290D))), Arr(((V)(1.5)), ((V)(290D)), V.Null, Lit(ref _sh[24], _ln[24], ((V)("hop")))), Arr(((V)(2.2)), ((V)(262D)), V.Null, Lit(ref _sh[25], _ln[25], ((V)("hop")))), Arr(((V)(2.9)), ((V)(252D)))), Lit(ref _sh[26], _ln[26], ((V)(FY_32)), ((V)("hop")), ((V)("left"))));
if (Truthy(((hs_265 is var _t268 && !Truthy(_t268) ? _t268 : (GtN(t_262, 5.6) ? V.True : V.False)) is var _t269 && !Truthy(_t269) ? _t269 : (LtN(t_262, 7D) ? V.True : V.False)))) {
SetC(hs_265, "v", ((V)("left")), ref _ic266[51]);
SetC(hs_265, "r", ((V)((FdLibm.Sin(((ToNum(t_262) - 5.6) * 14D)) * 12D))), ref _ic266[52]);
}
InvokeC(h_230, "put", ref _mc267[20], hs_265);
Call(pose_18, V.Undef, pu_231, Lit(ref _sh[27], _ln[27], ((V)(228D)), ((V)(((103D - (ToNum(up_264) * 6D)) - ((GtN(t_262, 7D) && LtN(t_262, 7.6)) ? (FdLibm.Sin((((ToNum(t_262) - 7D) * System.Math.PI) / 0.6)) * 14D) : 0D)))), ((V)("front")), ((V)((LtN(t_262, 7D) ? ((-8D) + (FdLibm.Sin((ToNum(t_262) * 1.5)) * 2D)) : 0D))), ((V)((1D + ((0.03 * FdLibm.Sin((ToNum(t_262) * 2.5))) * (1D - ToNum(up_264)))))), ((V)((1D - ((0.05 * FdLibm.Sin((ToNum(t_262) * 2.5))) * (1D - ToNum(up_264)))))), (false ? V.True : V.False)));
Call(zz_234, V.Undef, t_262);
Call(gl_235, V.Undef, t_262);
InvokeC(B_228, "upd", ref _mc267[21], t_262, Lit(ref _sh[28], _ln[28], ((V)(0.5)), Arr(((V)(228D)), ((V)(100D)), ((V)(40D)))));
Call(show_16, V.Undef, tray_233, (true ? V.True : V.False));
Call(lines_22, V.Undef, sp_232, t_262, Arr(Arr(((V)(1D)), ((V)(3.8)), ((V)("Caramel on the counter...")), ((V)("b"))), Arr(((V)(7.4)), ((V)(11D)), ((V)("Huh?! I was only napping!")), ((V)("p"))), Arr(((V)(11.4)), ((V)(15.4)), ((V)("Hmm... not him either.")), ((V)("b")))), Lit(ref _sh[29], _ln[29], Arr(((V)(118D)), ((V)(92D))), Arr(((V)(228D)), ((V)(52D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[27], NewObj(5).Put("a", ((V)(62D))).Put("b", ((V)(72D))).Put("rgb", ((V)("60,70,160"))).Put("lit", Fn((V _arrowThis277, int _argc270, V t_276, V _a273, V _a274, V _a275, V[] _rest271) => {
return ((V)(0.08));
}, 1, "lit", true)).Put("mk", Fn((V _self278, int _argc279, V L_285, V _a282, V _a283, V _a284, V[] _rest280) => {
IC[] _ic291 = _ic;
V B_286 = default;
V b_287 = default;
V h_288 = default;
V sp_289 = default;
V eyes_290 = default;
if (_self278.IsNullish) _self278 = GlobalV;
B_286 = Call(bakery_39, V.Undef, L_285, ((V)(11D)));
b_287 = Call(boo_40, V.Undef, GetC(B_286, "act", ref _ic291[53]));
h_288 = Call(hoot_41, V.Undef, GetC(B_286, "act", ref _ic291[54]));
sp_289 = Call(bub_21, V.Undef, L_285);
eyes_290 = Call(D_10, V.Undef, L_285, ((V)("left:0;top:0;width:30px;height:10px;display:none;z-index:50;")), ((V)("<svg viewBox=\"0 0 30 10\" width=\"30\" height=\"10\"><ellipse cx=\"6\" cy=\"5\" rx=\"4.5\" ry=\"3.4\" fill=\"#f6ff8a\"></ellipse><ellipse cx=\"24\" cy=\"5\" rx=\"4.5\" ry=\"3.4\" fill=\"#f6ff8a\"></ellipse><circle cx=\"7\" cy=\"5\" r=\"1.6\" fill=\"#1a1040\"></circle><circle cx=\"25\" cy=\"5\" r=\"1.6\" fill=\"#1a1040\"></circle></svg>")));
return Fn((V _arrowThis299, int _argc292, V t_298, V _a295, V _a296, V _a297, V[] _rest293) => {
MC[] _mc306 = _mc;
IC[] _ic305 = _ic;
double sh_300 = 0;
V bs_301 = default;
V hs_302 = default;
V dk_303 = default;
double bl_304 = 0;
sh_300 = (GtN(t_298, 4D) ? (FdLibm.Sin((ToNum(t_298) * 50D)) * 1.5) : 0D);
bs_301 = Call(go_19, V.Undef, t_298, Arr(Arr(((V)(0D)), ((V)(120D)), ((V)(150D)), Lit(ref _sh[30], _ln[30], ((V)("float"))))), Lit(ref _sh[31], _ln[31], ((V)("float")), ((V)(FY_32))));
if (Truthy(bs_301)) {
OpSetC(bs_301, "x", 0, ((V)(sh_300)), ref _ic305[55]);
}
InvokeC(b_287, "put", ref _mc306[23], bs_301);
hs_302 = Lit(ref _sh[32], _ln[32], ((V)((214D + sh_300))), ((V)(FY_32)), ((V)("front")));
InvokeC(h_288, "put", ref _mc306[25], hs_302, ((V)((LtN(t_298, 1.4) ? (LtN(InvokeC(GV("Math", ref _ic305[56]), "random", ref _mc306[24]), 0.5) ? 1D : 0.2) : 0D))));
dk_303 = Call(P_11, V.Undef, t_298, ((V)(0.2)), ((V)(0.6)));
InvokeC(B_286, "upd", ref _mc306[26], t_298, Lit(ref _sh[33], _ln[33], ((V)((0.55 + (0.4 * ToNum(dk_303))))), (LtN(t_298, 1.4) ? Arr(((V)(233D)), ((V)(136D)), ((V)(40D))) : V.Null)));
bl_304 = (((ToNum(t_298) % 2.4) > 2.25) ? 0.15 : 1D);
if (GtN(t_298, 2.8)) {
Call(put_15, V.Undef, eyes_290, ((V)((168D + (FdLibm.Sin((ToNum(t_298) * 0.9)) * 26D)))), ((V)((128D + (FdLibm.Sin((ToNum(t_298) * 1.4)) * 4D)))), ((V)(1D)), ((V)(0D)), Call(P_11, V.Undef, t_298, ((V)(2.8)), ((V)(3.4))));
OpSetC(GetC(eyes_290, "style", ref _ic305[57]), "transform", 0, ((V)(JsStrBuf.Begin().S(" scaleY(").N(bl_304).S(")").End())), ref _ic305[58]);
} else {
Call(show_16, V.Undef, eyes_290, (false ? V.True : V.False));
}
Call(lines_22, V.Undef, sp_289, t_298, Arr(Arr(((V)(1D)), ((V)(2.8)), ((V)("Uh-oh...")), ((V)("h"))), Arr(((V)(4.6)), ((V)(8.6)), ((V)("W-w-who\u2019s there?!")), ((V)("b")))), Lit(ref _sh[34], _ln[34], (bs_301 is var _t307 && !Truthy(_t307) ? _t307 : Arr(GetC(bs_301, "x", ref _ic305[59]), ((V)((ToNum(GetC(bs_301, "y", ref _ic305[60])) - 60D))))), Arr(((V)(214D)), ((V)(104D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[31], NewObj(5).Put("a", ((V)(72D))).Put("b", ((V)(86D))).Put("rgb", ((V)("150,160,255"))).Put("inF", (false ? V.True : V.False)).Put("mk", Fn((V _self308, int _argc309, V L_315, V _a312, V _a313, V _a314, V[] _rest310) => {
IC[] _ic322 = _ic;
V B_316 = default;
V b_317 = default;
V h_318 = default;
V ch_319 = default;
V sp_320 = default;
V sp2_321 = default;
if (_self308.IsNullish) _self308 = GlobalV;
B_316 = Call(bakery_39, V.Undef, L_315, ((V)(13D)));
b_317 = Call(boo_40, V.Undef, GetC(B_316, "act", ref _ic322[61]));
h_318 = Call(hoot_41, V.Undef, GetC(B_316, "act", ref _ic322[62]));
ch_319 = Call(actor_17, V.Undef, GetC(B_316, "act", ref _ic322[63]), ((V)("chip")), ((V)(W_33)));
sp_320 = Call(bub_21, V.Undef, L_315);
sp2_321 = Call(parts_23, V.Undef, GetC(B_316, "act", ref _ic322[64]), ((V)(6D)), ((V)("width:7px;height:7px;z-index:8;")), ((V)("<svg viewBox=\"0 0 10 10\" width=\"7\" height=\"7\"><path d=\"M5 0 L6 4 L10 5 L6 6 L5 10 L4 6 L0 5 L4 4Z\" fill=\"#fff3b0\"></path></svg>")), Fn((V _arrowThis331, int _argc323, V i_329, V t_330, V _a327, V _a328, V[] _rest324) => {
double a_332 = 0;
a_332 = (((ToNum(t_330) * 0.8) + (ToNum(i_329) / 6D)) % 1D);
return (LtN(t_330, 9D) ? Lit(ref _sh[35], _ln[35], ((V)((160D + (FdLibm.Cos((ToNum(i_329) * 1.7)) * 18D)))), ((V)((128D + (FdLibm.Sin((ToNum(i_329) * 2.3)) * 14D)))), ((V)((FdLibm.Sin((System.Math.PI * a_332)) * 1.3))), ((V)((a_332 * 90D))), ((V)(1D))) : V.Null);
return default;
}, 2, "", true));
return Fn((V _arrowThis340, int _argc333, V t_339, V _a336, V _a337, V _a338, V[] _rest334) => {
MC[] _mc343 = _mc;
IC[] _ic344 = _ic;
V cs_341 = default;
V bs_342 = default;
cs_341 = Call(go_19, V.Undef, t_339, Arr(Arr(((V)(0D)), ((V)(160D)), ((V)(172D)), Lit(ref _sh[36], _ln[36], ((V)("still")))), Arr(((V)(1D)), ((V)(160D)), ((V)(172D))), Arr(((V)(1.5)), ((V)(160D)), ((V)(FY_32)), Lit(ref _sh[37], _ln[37], ((V)("hop")), ((V)(10D)))), Arr(((V)(2D)), ((V)(160D)), ((V)(FY_32)))), Lit(ref _sh[38], _ln[38], ((V)(FY_32)), ((V)("front"))));
Call(pose_18, V.Undef, ch_319, cs_341);
Call(sp2_321, V.Undef, t_339);
bs_342 = Call(go_19, V.Undef, t_339, Arr(Arr(((V)(0D)), ((V)(112D)), ((V)(150D)), Lit(ref _sh[39], _ln[39], ((V)("float")))), Arr(((V)(10D)), ((V)(112D)), ((V)(150D))), Arr(((V)(12D)), ((V)(92D)), ((V)(150D)))), Lit(ref _sh[40], _ln[40], ((V)("float")), ((V)(FY_32))));
InvokeC(b_317, "put", ref _mc343[28], bs_342, Lit(ref _sh[41], _ln[41], (GtN(t_339, 10.4) ? Arr(((V)(80D)), ((V)(150D)), ((V)(40D))) : V.Null)));
InvokeC(h_318, "put", ref _mc343[29], Lit(ref _sh[42], _ln[42], ((V)(222D)), ((V)((FY_32 - ((GtN(t_339, 6D) && LtN(t_339, 6.4)) ? (FdLibm.Sin((((ToNum(t_339) - 6D) * System.Math.PI) / 0.4)) * 8D) : 0D)))), ((V)("front"))), ((V)(1D)));
InvokeC(B_316, "upd", ref _mc343[30], t_339, Lit(ref _sh[43], _ln[43], ((V)((1D - ToNum(Call(P_11, V.Undef, t_339, ((V)(0D)), ((V)(0.5))))))), ((V)(0.38))));
Call(lines_22, V.Undef, sp_320, t_339, Arr(Arr(((V)(2.2)), ((V)(5.6)), ((V)("Hi! It\u2019s just my chips!")), ((V)("c"))), Arr(((V)(6D)), ((V)(9.4)), ((V)("Phew!")), ((V)("h"))), Arr(((V)(10D)), ((V)(13.6)), ((V)("Wait... crumbs!")), ((V)("b")))), Lit(ref _sh[44], _ln[44], Arr(((V)(160D)), ((V)(104D))), Arr(((V)(222D)), ((V)(104D))), (bs_342 is var _t345 && !Truthy(_t345) ? _t345 : Arr(GetC(bs_342, "x", ref _ic344[65]), ((V)((ToNum(GetC(bs_342, "y", ref _ic344[66])) - 60D)))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[35], NewObj(4).Put("a", ((V)(86D))).Put("b", ((V)(100D))).Put("rgb", ((V)("150,160,255"))).Put("mk", Fn((V _self346, int _argc347, V L_353, V _a350, V _a351, V _a352, V[] _rest348) => {
IC[] _ic360 = _ic;
V B_354 = default;
V b_355 = default;
V h_356 = default;
V sp_357 = default;
V lamp_358 = default;
V cr_359 = default;
if (_self346.IsNullish) _self346 = GlobalV;
B_354 = Call(bakery_39, V.Undef, L_353, ((V)(15D)));
b_355 = Call(boo_40, V.Undef, GetC(B_354, "act", ref _ic360[67]));
h_356 = Call(hoot_41, V.Undef, GetC(B_354, "act", ref _ic360[68]));
sp_357 = Call(bub_21, V.Undef, L_353);
lamp_358 = Call(D_10, V.Undef, GetC(B_354, "act", ref _ic360[69]), ((V)("left:0;top:0;display:none;z-index:5;")), LAMP_37);
cr_359 = Array_from(Lit(ref _sh[45], _ln[45], ((V)(14D))), Fn((V _arrowThis369, int _argc361, V __367, V i_368, V _a365, V _a366, V[] _rest362) => {
IC[] _ic370 = _ic;
return Call(D_10, V.Undef, GetC(B_354, "act", ref _ic370[70]), ((V)(JsStrBuf.Begin().S("left:").N(((60D + (ToNum(i_368) * 26D)) + ((ToNum(i_368) % 2D) * 5D))).S("px;top:").N((163D + ((ToNum(i_368) % 3D) * 2D))).S("px;width:3.5px;height:3px;border-radius:50%;background:#c98a4a;").End())));
}, 2, "", true));
return Fn((V _arrowThis378, int _argc371, V t_377, V _a374, V _a375, V _a376, V[] _rest372) => {
MC[] _mc384 = _mc;
IC[] _ic383 = _ic;
V px_379 = default;
V bs_380 = default;
V hs_381 = default;
double sh_382 = 0;
px_379 = Call(kf_13, V.Undef, t_377, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(10D)), ((V)((-190D))))), GetC(E_12, "io", ref _ic383[71]));
bs_380 = Call(go_19, V.Undef, t_377, Arr(Arr(((V)(0D)), ((V)(70D)), ((V)(150D)), Lit(ref _sh[46], _ln[46], ((V)("float")))), Arr(((V)(10D)), ((V)(270D)), ((V)(150D)))), Lit(ref _sh[47], _ln[47], ((V)("float")), ((V)(FY_32))));
if (Truthy(bs_380)) {
SetC(bs_380, "v", ((V)("right")), ref _ic383[72]);
}
InvokeC(b_355, "put", ref _mc384[32], bs_380, Lit(ref _sh[48], _ln[48], (Truthy(bs_380) ? Arr(Add(GetC(bs_380, "x", ref _ic383[73]), ((V)(26D))), ((V)(156D)), ((V)(30D))) : V.Null)));
hs_381 = Call(go_19, V.Undef, t_377, Arr(Arr(((V)(0D)), ((V)(30D))), Arr(((V)(10D)), ((V)(236D)))), Lit(ref _sh[49], _ln[49], ((V)(FY_32)), ((V)("walk")), ((V)("right"))));
InvokeC(h_356, "put", ref _mc384[33], hs_381);
sh_382 = (GtN(t_377, 8D) ? ((FdLibm.Sin((ToNum(t_377) * 46D)) * 2.5) * (0.5 + (0.5 * FdLibm.Sin((ToNum(t_377) * 3D))))) : 0D);
Call(put_15, V.Undef, lamp_358, ((V)((420D + sh_382))), ((V)(152D)), ((V)(1.2)), ((V)((sh_382 * 2D))), ((V)(1D)));
InvokeC(B_354, "upd", ref _mc384[34], t_377, Lit(ref _sh[50], _ln[50], ((V)(0.6)), (Truthy(hs_381) ? Arr(Add(Add(GetC(hs_381, "x", ref _ic383[74]), ((V)(19D))), px_379), ((V)((ToNum(GetC(hs_381, "y", ref _ic383[75])) - 24D))), ((V)(60D))) : V.Null), Arr(px_379, ((V)(0D)), ((V)(1D)))));
SetC(GetC(GetC(B_354, "cam", ref _ic383[76]), "style", ref _ic383[77]), "transformOrigin", ((V)("0 0")), ref _ic383[78]);
Call(lines_22, V.Undef, sp_357, t_377, Arr(Arr(((V)(3D)), ((V)(6.6)), ((V)("Follow the crumbs...")), ((V)("b"))), Arr(((V)(8.2)), ((V)(12D)), ((V)("It ends at... a lamp?")), ((V)("h")))), Lit(ref _sh[51], _ln[51], (bs_380 is var _t385 && !Truthy(_t385) ? _t385 : Arr(Add(GetC(bs_380, "x", ref _ic383[79]), px_379), ((V)((ToNum(GetC(bs_380, "y", ref _ic383[80])) - 60D))))), (hs_381 is var _t386 && !Truthy(_t386) ? _t386 : Arr(Add(GetC(hs_381, "x", ref _ic383[81]), px_379), ((V)((ToNum(GetC(hs_381, "y", ref _ic383[82])) - 54D)))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[39], NewObj(5).Put("a", ((V)(100D))).Put("b", ((V)(110D))).Put("rgb", ((V)("190,140,255"))).Put("inF", (false ? V.True : V.False)).Put("mk", Fn((V _self387, int _argc388, V L_394, V _a391, V _a392, V _a393, V[] _rest389) => {
IC[] _ic403 = _ic;
V B_395 = default;
V b_396 = default;
V h_397 = default;
V j_398 = default;
V sp_399 = default;
V lamp_400 = default;
V sm_401 = default;
V cb_402 = default;
if (_self387.IsNullish) _self387 = GlobalV;
B_395 = Call(bakery_39, V.Undef, L_394, ((V)(17D)));
b_396 = Call(boo_40, V.Undef, GetC(B_395, "act", ref _ic403[83]));
h_397 = Call(hoot_41, V.Undef, GetC(B_395, "act", ref _ic403[84]));
j_398 = Call(actor_17, V.Undef, GetC(B_395, "act", ref _ic403[85]), ((V)("jinni")), ((V)((W_33 + 6D))));
sp_399 = Call(bub_21, V.Undef, L_394);
lamp_400 = Call(D_10, V.Undef, GetC(B_395, "act", ref _ic403[86]), ((V)("left:0;top:0;z-index:5;")), LAMP_37);
sm_401 = Call(parts_23, V.Undef, GetC(B_395, "act", ref _ic403[87]), ((V)(16D)), ((V)("width:22px;height:22px;border-radius:50%;background:#b98aff;z-index:7;")), V.Null, Fn((V _arrowThis412, int _argc404, V i_410, V t_411, V _a408, V _a409, V[] _rest405) => {
IC[] _ic416 = _ic;
V r_413 = default;
double a_414 = 0;
double d_415 = 0;
if (GtN(t_411, 2.4)) {
return V.Null;
}
r_413 = Call(rnd_29, V.Undef, Add(i_410, ((V)(40D))));
a_414 = ((ToNum(Call(r_413, V.Undef)) * System.Math.PI) * 2D);
d_415 = (ToNum(Call(P_11, V.Undef, t_411, ((V)(0D)), ((V)(1.4)))) * (14D + (ToNum(Call(r_413, V.Undef)) * 26D)));
return Lit(ref _sh[52], _ln[52], ((V)((208D + (FdLibm.Cos(a_414) * d_415)))), ((V)(((120D + ((FdLibm.Sin(a_414) * d_415) * 0.7)) - (ToNum(t_411) * 8D)))), ((V)((0.6 + (ToNum(t_411) * 0.7)))), ((V)((0.85 * (1D - ToNum(Call(P_11, V.Undef, t_411, ((V)(1D)), ((V)(2.4)), GetC(E_12, "lin", ref _ic416[88]))))))));
return default;
}, 2, "", true));
cb_402 = Call(parts_23, V.Undef, GetC(B_395, "act", ref _ic403[89]), ((V)(3D)), ((V)("width:3px;height:3px;border-radius:50%;background:#c98a4a;z-index:9;")), V.Null, Fn((V _arrowThis426, int _argc417, V i_423, V t_424, V s_425, V _a422, V[] _rest418) => {
return V.Null;
}, 3, "", true));
return Fn((V _arrowThis434, int _argc427, V t_433, V _a430, V _a431, V _a432, V[] _rest428) => {
MC[] _mc437 = _mc;
IC[] _ic436 = _ic;
V js_435 = default;
Call(put_15, V.Undef, lamp_400, ((V)(230D)), ((V)(152D)), ((V)(1.2)), ((V)(0D)), ((V)(1D)));
js_435 = (GtN(t_433, 0.4) ? Call(go_19, V.Undef, t_433, Arr(Arr(((V)(0.4)), ((V)(210D)), ((V)(150D)), Lit(ref _sh[53], _ln[53], ((V)("float")))), Arr(((V)(1.2)), ((V)(210D)), ((V)(118D)))), Lit(ref _sh[54], _ln[54], ((V)("float")), ((V)(150D)), ((V)("front")))) : V.Null);
if (Truthy(js_435)) {
SetC(js_435, "k", Call(P_11, V.Undef, t_433, ((V)(0.4)), ((V)(1D)), GetC(E_12, "back", ref _ic436[90])), ref _ic436[91]);
}
Call(pose_18, V.Undef, j_398, js_435);
Call(sm_401, V.Undef, t_433);
InvokeC(b_396, "put", ref _mc437[36], Lit(ref _sh[55], _ln[55], ((V)(80D)), ((V)(((150D - (FdLibm.Sin((ToNum(t_433) * 2.4)) * 3D)) - (LtN(t_433, 1.2) ? (ToNum(Call(P_11, V.Undef, t_433, ((V)(0.2)), ((V)(0.5)))) * 10D) : 0D)))), ((V)("front")), ((V)(FY_32)), ((V)(((GtN(t_433, 3D) && LtN(t_433, 5D)) ? (FdLibm.Sin((ToNum(t_433) * 14D)) * 5D) : 0D)))));
InvokeC(h_397, "put", ref _mc437[37], Lit(ref _sh[56], _ln[56], ((V)(46D)), ((V)((FY_32 - ((GtN(t_433, 0.3) && LtN(t_433, 0.7)) ? 8D : 0D)))), ((V)("front"))));
InvokeC(B_395, "upd", ref _mc437[38], t_433, Lit(ref _sh[57], _ln[57], ((V)(((1D - ToNum(Call(P_11, V.Undef, t_433, ((V)(0D)), ((V)(0.4))))) * 0.6))), ((V)(0.32))));
Call(lines_22, V.Undef, sp_399, t_433, Arr(Arr(((V)(2D)), ((V)(6D)), ((V)("Oops! I wished for a snack!")), ((V)("j"))), Arr(((V)(6.4)), ((V)(9.6)), ((V)("You?!")), ((V)("b")))), Lit(ref _sh[58], _ln[58], (js_435 is var _t438 && !Truthy(_t438) ? _t438 : Arr(GetC(js_435, "x", ref _ic436[92]), ((V)((ToNum(GetC(js_435, "y", ref _ic436[93])) - 66D))))), Arr(((V)(80D)), ((V)(92D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_113, ref _mc145[46], NewObj(5).Put("a", ((V)(110D))).Put("b", ((V)(120D))).Put("rgb", ((V)("255,210,150"))).Put("outF", (false ? V.True : V.False)).Put("mk", Fn((V _self439, int _argc440, V L_446, V _a443, V _a444, V _a445, V[] _rest441) => {
MC[] _mc466 = _mc;
IC[] _ic456 = _ic;
V B_447 = default;
V sp_448 = default;
V pie_449 = default;
V b_450 = default;
V h_451 = default;
V cast_452 = default;
V j_453 = default;
V swirl_454 = default;
V end_455 = default;
if (_self439.IsNullish) _self439 = GlobalV;
B_447 = Call(bakery_39, V.Undef, L_446, ((V)(19D)));
sp_448 = Call(bub_21, V.Undef, L_446);
pie_449 = Call(D_10, V.Undef, GetC(B_447, "act", ref _ic456[94]), ((V)("left:0;top:0;display:none;z-index:4;")), PIE_38);
b_450 = Call(boo_40, V.Undef, GetC(B_447, "act", ref _ic456[95]));
h_451 = Call(hoot_41, V.Undef, GetC(B_447, "act", ref _ic456[96]));
cast_452 = InvokeC(Arr(((V)("mochi")), ((V)("puddi")), ((V)("chip"))), "map", ref _mc466[40], Fn((V _arrowThis464, int _argc457, V k_463, V _a460, V _a461, V _a462, V[] _rest458) => {
IC[] _ic465 = _ic;
return Call(actor_17, V.Undef, GetC(B_447, "act", ref _ic465[97]), k_463, ((V)((W_33 - 8D))));
}, 1, "", true));
j_453 = Call(actor_17, V.Undef, GetC(B_447, "act", ref _ic456[98]), ((V)("jinni")), ((V)(W_33)));
swirl_454 = Call(parts_23, V.Undef, GetC(B_447, "act", ref _ic456[99]), ((V)(12D)), ((V)("width:8px;height:8px;z-index:9;")), ((V)("<svg viewBox=\"0 0 10 10\" width=\"8\" height=\"8\"><path d=\"M5 0 L6 4 L10 5 L6 6 L5 10 L4 6 L0 5 L4 4Z\" fill=\"#fff3b0\"></path></svg>")), Fn((V _arrowThis475, int _argc467, V i_473, V t_474, V _a471, V _a472, V[] _rest468) => {
double a_476 = 0;
double r_477 = 0;
if (GtN(t_474, 3.5)) {
return V.Null;
}
a_476 = ((ToNum(t_474) * 5D) + (ToNum(i_473) * 0.52));
r_477 = (40D * (1D - ToNum(Call(P_11, V.Undef, t_474, ((V)(0D)), ((V)(3D))))));
return Lit(ref _sh[59], _ln[59], ((V)((160D + (FdLibm.Cos(a_476) * r_477)))), ((V)((104D + ((FdLibm.Sin(a_476) * r_477) * 0.5)))), ((V)(1D)), ((V)((a_476 * 50D))), ((V)((1D - ToNum(Call(P_11, V.Undef, t_474, ((V)(2.6)), ((V)(3.5))))))));
return default;
}, 2, "", true));
end_455 = Call(D_10, V.Undef, L_446, ((V)("left:0;top:16px;width:320px;text-align:center;font-family:'Creepster',cursive;font-size:22px;color:#c8f08a;text-shadow:0 2px 0 #1a1040;z-index:60;")), ((V)("THE END")));
return Fn((V _arrowThis485, int _argc478, V t_484, V _a481, V _a482, V _a483, V[] _rest479) => {
MC[] _mc489 = _mc;
IC[] _ic488 = _ic;
V pk_486 = default;
double tip_487 = 0;
pk_486 = Call(P_11, V.Undef, t_484, ((V)(1.4)), ((V)(2.2)), GetC(E_12, "back", ref _ic488[100]));
Call(put_15, V.Undef, pie_449, ((V)(160D)), ((V)(108D)), ((V)((1.05 * ToNum(pk_486)))), ((V)(0D)), ((V)((GtN(pk_486, 0.01) ? 1D : 0D))));
Call(swirl_454, V.Undef, t_484);
tip_487 = ((GtN(t_484, 6D) && LtN(t_484, 9D)) ? (8D * FdLibm.Sin((System.Math.PI * ToNum(Call(P_11, V.Undef, t_484, ((V)(6D)), ((V)(9D)), GetC(E_12, "lin", ref _ic488[101])))))) : 0D);
InvokeC(b_450, "put", ref _mc489[41], NewObj(2).Spread(Call(dance_20, V.Undef, t_484, ((V)(60D)), ((V)(150D)), ((V)("bounce")), ((V)(0.5)), ((V)(0.2)))).Put("gy", ((V)(FY_32))).V, Lit(ref _sh[60], _ln[60], ((V)(tip_487))));
InvokeC(h_451, "put", ref _mc489[42], NewObj(1).Spread(Call(dance_20, V.Undef, t_484, ((V)(280D)), ((V)(FY_32)), ((V)("bounce")), ((V)(0.5)), ((V)(0.5)))).V);
InvokeC(cast_452, "forEach", ref _mc489[43], Fn((V _arrowThis498, int _argc490, V n_496, V i_497, V _a494, V _a495, V[] _rest491) => {
return Call(pose_18, V.Undef, n_496, Call(dance_20, V.Undef, t_484, GetK(Arr(((V)(96D)), ((V)(128D)), ((V)(200D))), i_497), ((V)((FY_32 + 4D))), ((V)((SEqN(i_497, 1D) ? "sway" : "bounce"))), ((V)(0.5)), ((V)((ToNum(i_497) * 0.3)))));
}, 2, "", true));
Call(pose_18, V.Undef, j_453, Lit(ref _sh[61], _ln[61], ((V)(240D)), ((V)((140D + (FdLibm.Sin((ToNum(t_484) * 2.4)) * 3D)))), ((V)("front")), ((V)((FY_32 + 4D)))));
InvokeC(B_447, "upd", ref _mc489[44], t_484, Lit(ref _sh[62], _ln[62], ((V)(0.2))));
SetC(GetC(end_455, "style", ref _ic488[102]), "opacity", InvokeC(Call(P_11, V.Undef, t_484, ((V)(8D)), ((V)(8.8))), "toFixed", ref _mc489[45], ((V)(3D))), ref _ic488[103]);
Call(lines_22, V.Undef, sp_448, t_484, Arr(Arr(((V)(2.4)), ((V)(5.6)), ((V)("A new Moon Pie for everyone!")), ((V)("j"))), Arr(((V)(6D)), ((V)(9.2)), ((V)("Case closed!")), ((V)("b")))), Lit(ref _sh[63], _ln[63], Arr(((V)(240D)), ((V)(76D))), Arr(((V)(60D)), ((V)(90D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
return Call(film_27, V.Undef, S_113, Lit(ref _sh[64], _ln[64], ((V)("120,140,255"))));
return default;
}, 0, "mk", false);
score_43 = Fn((V _self499, int _argc500, V Q_506, V _a503, V _a504, V _a505, V[] _rest501) => {
MC[] _mc511 = _mc;
V I_507 = default;
double B_508 = 0;
V WALK_509 = default;
V walk_510 = default;
if (_self499.IsNullish) _self499 = GlobalV;
I_507 = Call(snd_28, V.Undef, Q_506);
B_508 = 0.5;
InvokeC(I_507, "thunder", ref _mc511[47], ((V)(0.1)), ((V)(0.25)));
Invoke(I_507, "pad", ((V)(0D)), Arr(((V)(38D)), ((V)(45D)), ((V)(50D))), ((V)(7D)), ((V)(0.025)), ((V)("sawtooth")), ((V)(500D)));
InvokeC(I_507, "theremin", ref _mc511[48], ((V)(1D)), ((V)(440D)), ((V)(660D)), ((V)(2.4)));
InvokeC(I_507, "theremin", ref _mc511[49], ((V)(3.6)), ((V)(620D)), ((V)(415D)), ((V)(2.6)));
InvokeC(I_507, "thunder", ref _mc511[50], ((V)(8.5)));
InvokeC(I_507, "thunder", ref _mc511[51], ((V)(11.2)), ((V)(0.3)));
Invoke(I_507, "pad", ((V)(7D)), Arr(((V)(37D)), ((V)(44D)), ((V)(49D))), ((V)(7D)), ((V)(0.025)), ((V)("sawtooth")), ((V)(500D)));
Invoke(I_507, "theremin", ((V)(9.2)), ((V)(330D)), ((V)(523D)), ((V)(3.2)), ((V)(0.07)));
WALK_509 = Arr(((V)(50D)), ((V)(53D)), ((V)(57D)), ((V)(56D)), ((V)(55D)), ((V)(53D)), ((V)(52D)), ((V)(49D)), ((V)(50D)), ((V)(57D)), ((V)(53D)), ((V)(50D)), ((V)(45D)), ((V)(48D)), ((V)(49D)), ((V)(52D)));
walk_510 = Fn((V _arrowThis524, int _argc512, V t0_518, V t1_519, V _a516, V _a517, V[] _rest513) => {
MC[] _mc535 = _mc;
V up_521 = default;
V v_523 = default;
{ V _t520 = _a516; if (_t520.IsUndef) _t520 = ((V)(0D));
up_521 = _t520; }
{ V _t522 = _a517; if (_t522.IsUndef) _t522 = ((V)(0.09));
v_523 = _t522; }
return InvokeC(I_507, "beat", ref _mc535[54], t0_518, t1_519, ((V)(B_508)), Fn((V _arrowThis533, int _argc525, V t_531, V i_532, V _a529, V _a530, V[] _rest526) => {
MC[] _mc534 = _mc;
InvokeC(I_507, "pluck", ref _mc534[52], t_531, Add(((V)((ToNum(GetIdx(WALK_509, (ToNum(i_532) % 16D))) - 12D))), up_521), ((V)(0.22)), v_523);
if (NumTruthy((ToNum(i_532) % 2D))) {
InvokeC(I_507, "hat", ref _mc534[53], Add(t_531, ((V)((B_508 / 2D)))), ((V)(0.025)));
}
if (((ToNum(i_532) % 8D) == 0D)) {
Invoke(I_507, "pad", t_531, Arr(Add(((V)(62D)), up_521), Add(((V)(65D)), up_521), Add(((V)(69D)), up_521)), ((V)((B_508 * 8D))), ((V)(0.012)), ((V)("triangle")), ((V)(1200D)));
}
return default;
}, 2, "", true));
}, 4, "", true);
Call(walk_510, V.Undef, ((V)(14D)), ((V)(36D)));
InvokeC(I_507, "bell", ref _mc511[55], ((V)(16.5)), ((V)(86D)), ((V)(1D)), ((V)(0.04)));
InvokeC(I_507, "bell", ref _mc511[56], ((V)(16.8)), ((V)(81D)), ((V)(1D)), ((V)(0.04)));
InvokeC(I_507, "hoot", ref _mc511[57], ((V)(20.2)));
InvokeC(I_507, "sneeze", ref _mc511[58], ((V)(34.4)));
InvokeC(I_507, "poof", ref _mc511[59], ((V)(36.2)), ((V)(0.25)));
InvokeC(I_507, "boing", ref _mc511[60], ((V)(36.7)));
Call(walk_510, V.Undef, ((V)(37D)), ((V)(62D)));
InvokeC(I_507, "chirp", ref _mc511[61], ((V)(53.1)), ((V)(0.06)));
InvokeC(I_507, "boing", ref _mc511[62], ((V)(53D)), ((V)(0.08)));
InvokeC(I_507, "tone", ref _mc511[63], ((V)(62.2)), ((V)(240D)), ((V)(0.4)), Lit(ref _sh[65], _ln[65], ((V)(60D)), ((V)(0.35)), ((V)(0.12)), ((V)("triangle"))));
Invoke(I_507, "pad", ((V)(62.4)), Arr(((V)(34D)), ((V)(41D))), ((V)(9.5)), ((V)(0.03)), ((V)("sawtooth")), ((V)(300D)));
InvokeC(I_507, "beat", ref _mc511[66], ((V)(63D)), ((V)(72D)), ((V)(0.75)), Fn((V _arrowThis544, int _argc536, V t_542, V i_543, V _a540, V _a541, V[] _rest537) => {
MC[] _mc545 = _mc;
InvokeC(I_507, "kick", ref _mc545[64], t_542, ((V)(0.25)));
InvokeC(I_507, "kick", ref _mc545[65], Add(t_542, ((V)(0.18))), ((V)(0.18)));
return default;
}, 2, "", true));
Invoke(I_507, "theremin", ((V)(65D)), ((V)(300D)), ((V)(390D)), ((V)(2.5)), ((V)(0.06)));
Invoke(I_507, "theremin", ((V)(67.6)), ((V)(390D)), ((V)(280D)), ((V)(3.4)), ((V)(0.06)));
InvokeC(I_507, "tone", ref _mc511[67], ((V)(72D)), ((V)(400D)), ((V)(0.2)), Lit(ref _sh[66], _ln[66], ((V)(1200D)), ((V)(0.15)), ((V)(0.06))));
InvokeC(I_507, "sparkle", ref _mc511[68], ((V)(72.1)), ((V)(79D)));
InvokeC(I_507, "pluck", ref _mc511[69], ((V)(74.2)), ((V)(72D)), ((V)(0.2)));
InvokeC(I_507, "pluck", ref _mc511[70], ((V)(74.4)), ((V)(76D)), ((V)(0.2)));
InvokeC(I_507, "pluck", ref _mc511[71], ((V)(74.6)), ((V)(79D)), ((V)(0.3)));
Call(walk_510, V.Undef, ((V)(76D)), ((V)(86D)), ((V)(5D)), ((V)(0.08)));
InvokeC(I_507, "beat", ref _mc511[74], ((V)(86D)), ((V)(100D)), ((V)(B_508)), Fn((V _arrowThis554, int _argc546, V t_552, V i_553, V _a550, V _a551, V[] _rest547) => {
MC[] _mc555 = _mc;
InvokeC(I_507, "pluck", ref _mc555[72], t_552, ((V)((ToNum(GetIdx(WALK_509, (ToNum(i_553) % 16D))) - 7D))), ((V)(0.2)), ((V)(0.08)));
if (NumTruthy((ToNum(i_553) % 2D))) {
InvokeC(I_507, "hat", ref _mc555[73], Add(t_552, ((V)((B_508 / 2D)))), ((V)(0.02)));
}
return default;
}, 2, "", true));
Invoke(I_507, "theremin", ((V)(88D)), ((V)(392D)), ((V)(466D)), ((V)(3D)), ((V)(0.05)));
InvokeC(I_507, "beat", ref _mc511[76], ((V)(94D)), ((V)(100D)), ((V)(0.07)), Fn((V _arrowThis564, int _argc556, V t_562, V i_563, V _a560, V _a561, V[] _rest557) => {
MC[] _mc565 = _mc;
return InvokeC(I_507, "noise", ref _mc565[75], t_562, ((V)(0.03)), Lit(ref _sh[67], _ln[67], ((V)("bandpass")), ((V)(2600D)), ((V)(2D)), ((V)((0.02 + (0.02 * ((ToNum(t_562) - 94D) / 6D)))))));
}, 2, "", true));
InvokeC(I_507, "poof", ref _mc511[77], ((V)(100.3)), ((V)(0.3)));
InvokeC(I_507, "crash", ref _mc511[78], ((V)(100.3)), ((V)(0.08)));
InvokeC(Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(83D)), ((V)(86D)), ((V)(91D))), "forEach", ref _mc511[80], Fn((V _arrowThis574, int _argc566, V m_572, V k_573, V _a570, V _a571, V[] _rest567) => {
MC[] _mc575 = _mc;
return InvokeC(I_507, "bell", ref _mc575[79], ((V)((100.5 + (ToNum(k_573) * 0.07)))), m_572, ((V)(0.7)), ((V)(0.05)));
}, 2, "", true));
InvokeC(I_507, "pluck", ref _mc511[81], ((V)(102D)), ((V)(64D)), ((V)(0.2)));
InvokeC(I_507, "pluck", ref _mc511[82], ((V)(102.25)), ((V)(67D)), ((V)(0.2)));
InvokeC(I_507, "pluck", ref _mc511[83], ((V)(102.5)), ((V)(71D)), ((V)(0.4)));
InvokeC(I_507, "timp", ref _mc511[84], ((V)(106.4)), ((V)(0.3)));
InvokeC(I_507, "brass", ref _mc511[85], ((V)(106.4)), ((V)(57D)), ((V)(1.2)), ((V)(0.04)));
InvokeC(I_507, "sparkle", ref _mc511[86], ((V)(110.4)), ((V)(79D)));
InvokeC(I_507, "sparkle", ref _mc511[87], ((V)(111.2)), ((V)(84D)));
InvokeC(I_507, "crash", ref _mc511[88], ((V)(111.4)), ((V)(0.1)));
InvokeC(I_507, "beat", ref _mc511[95], ((V)(111.4)), ((V)(119.4)), ((V)(B_508)), Fn((V _arrowThis584, int _argc576, V t_582, V i_583, V _a580, V _a581, V[] _rest577) => {
MC[] _mc585 = _mc;
if (((ToNum(i_583) % 2D) == 0D)) {
InvokeC(I_507, "kick", ref _mc585[89], t_582, ((V)(0.4)));
} else {
InvokeC(I_507, "snare", ref _mc585[90], t_582, ((V)(0.12)));
}
InvokeC(I_507, "hat", ref _mc585[91], Add(t_582, ((V)((B_508 / 2D)))), ((V)(0.03)));
InvokeC(I_507, "bass", ref _mc585[92], t_582, ((V)((ToNum(GetIdx(Arr(((V)(50D)), ((V)(50D)), ((V)(55D)), ((V)(55D)), ((V)(57D)), ((V)(57D)), ((V)(50D)), ((V)(50D))), (ToNum(i_583) % 8D))) - 12D))));
if (((ToNum(i_583) % 4D) == 0D)) {
V c_586 = default;
c_586 = GetIdx(Arr(Arr(((V)(62D)), ((V)(66D)), ((V)(69D))), Arr(((V)(67D)), ((V)(71D)), ((V)(74D))), Arr(((V)(69D)), ((V)(73D)), ((V)(76D))), Arr(((V)(62D)), ((V)(66D)), ((V)(69D)))), ((ToNum(i_583) / 4D) % 4D));
InvokeC(c_586, "forEach", ref _mc585[94], Fn((V _arrowThis594, int _argc587, V m_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc595 = _mc;
return InvokeC(I_507, "brass", ref _mc595[93], t_582, m_593, ((V)((B_508 * 3.6))), ((V)(0.025)));
}, 1, "", true));
}
return default;
}, 2, "", true));
InvokeC(Arr(((V)(74D)), ((V)(78D)), ((V)(81D)), ((V)(86D))), "forEach", ref _mc511[97], Fn((V _arrowThis604, int _argc596, V m_602, V k_603, V _a600, V _a601, V[] _rest597) => {
MC[] _mc605 = _mc;
return InvokeC(I_507, "lead", ref _mc605[96], ((V)((111.4 + (ToNum(k_603) * 2D)))), m_602, ((V)(1.6)), ((V)(0.04)));
}, 2, "", true));
InvokeC(I_507, "crash", ref _mc511[98], ((V)(119.4)), ((V)(0.12)));
InvokeC(I_507, "brass", ref _mc511[99], ((V)(119.4)), ((V)(62D)), ((V)(0.6)), ((V)(0.05)));
return default;
}, 1, "score", false);
SM_8 = GetC(GV("window", ref _ic606[104]), "SquadMovies", ref _ic606[105]);
K_9 = GetC(GV("window", ref _ic606[106]), "MK", ref _ic606[107]);
if (((!(Truthy(SM_8)) || !(Truthy(K_9))) || !(Truthy(GetC(SM_8, "def", ref _ic606[108]))))) {
return default;
}
{ V _t607 = K_9;
if (_t607.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t607));
{ V _t608 = Get(_t607, "D");
D_10 = _t608; }
{ V _t609 = Get(_t607, "P");
P_11 = _t609; }
{ V _t610 = Get(_t607, "E");
E_12 = _t610; }
{ V _t611 = Get(_t607, "kf");
kf_13 = _t611; }
{ V _t612 = Get(_t607, "win");
win_14 = _t612; }
{ V _t613 = Get(_t607, "put");
put_15 = _t613; }
{ V _t614 = Get(_t607, "show");
show_16 = _t614; }
{ V _t615 = Get(_t607, "actor");
actor_17 = _t615; }
{ V _t616 = Get(_t607, "pose");
pose_18 = _t616; }
{ V _t617 = Get(_t607, "go");
go_19 = _t617; }
{ V _t618 = Get(_t607, "dance");
dance_20 = _t618; }
{ V _t619 = Get(_t607, "bub");
bub_21 = _t619; }
{ V _t620 = Get(_t607, "lines");
lines_22 = _t620; }
{ V _t621 = Get(_t607, "parts");
parts_23 = _t621; }
{ V _t622 = Get(_t607, "rain");
rain_24 = _t622; }
{ V _t623 = Get(_t607, "lightning");
lightning_25 = _t623; }
{ V _t624 = Get(_t607, "glow");
glow_26 = _t624; }
{ V _t625 = Get(_t607, "film");
film_27 = _t625; }
{ V _t626 = Get(_t607, "snd");
snd_28 = _t626; }
{ V _t627 = Get(_t607, "rnd");
rnd_29 = _t627; }
{ V _t628 = Get(_t607, "cl");
cl_30 = _t628; }
{ V _t629 = Get(_t607, "lerp");
lerp_31 = _t629; } }
FY_32 = 160D;
W_33 = 58D;
HAT_34 = ((V)("<svg viewBox=\"0 0 30 14\" width=\"30\" height=\"14\"><path d=\"M3 11 Q15 15 27 11 L27 12.6 Q15 16.6 3 12.6Z\" fill=\"#3a2a22\"></path><path d=\"M8 11 L9.5 3 Q15 0 20.5 3 L22 11Z\" fill=\"#5a4030\"></path><path d=\"M8.6 8.4 L21.4 8.4 L21.8 10.6 L8.2 10.6Z\" fill=\"#2a1a12\"></path><path d=\"M12 3.5 Q15 5 18 3.5\" stroke=\"#3a2a22\" stroke-width=\"1\" fill=\"none\"></path></svg>"));
LENS_35 = ((V)("<svg viewBox=\"0 0 30 30\" width=\"30\" height=\"30\"><path d=\"M19 19 L28 28\" stroke=\"#6a4a2a\" stroke-width=\"4\" stroke-linecap=\"round\"></path><circle cx=\"12\" cy=\"12\" r=\"9\" fill=\"rgba(200,230,255,0.35)\" stroke=\"#c9a24a\" stroke-width=\"3\"></circle><path d=\"M7 9 Q9 6 12 6\" stroke=\"#ffffff\" stroke-width=\"1.5\" fill=\"none\" opacity=\"0.8\"></path></svg>"));
LANT_36 = ((V)("<svg viewBox=\"0 0 16 22\" width=\"16\" height=\"22\"><path d=\"M5 3 Q8 0 11 3\" stroke=\"#3a2a22\" stroke-width=\"1.4\" fill=\"none\"></path><rect x=\"3\" y=\"4\" width=\"10\" height=\"3\" rx=\"1\" fill=\"#5a4030\"></rect><rect x=\"4\" y=\"7\" width=\"8\" height=\"10\" rx=\"2\" fill=\"#ffe28a\" stroke=\"#5a4030\" stroke-width=\"1.2\"></rect><rect x=\"3\" y=\"17\" width=\"10\" height=\"3\" rx=\"1\" fill=\"#5a4030\"></rect></svg>"));
LAMP_37 = ((V)("<svg viewBox=\"0 0 60 30\" width=\"60\" height=\"30\"><path d=\"M8 18 Q4 10 12 10 L40 10 Q50 10 58 4 Q54 14 46 18 Q46 26 30 27 Q14 26 14 20Z\" fill=\"#e2b14a\" stroke=\"#7a5414\" stroke-width=\"1.4\"></path><ellipse cx=\"27\" cy=\"10\" rx=\"10\" ry=\"3\" fill=\"#f6d36a\" stroke=\"#7a5414\" stroke-width=\"1.2\"></ellipse><circle cx=\"27\" cy=\"6\" r=\"2.6\" fill=\"#f6d36a\" stroke=\"#7a5414\" stroke-width=\"1\"></circle><path d=\"M8 18 Q2 18 3 13 Q4 10 9 12\" fill=\"none\" stroke=\"#7a5414\" stroke-width=\"2\"></path><path d=\"M18 18 Q28 22 40 17\" stroke=\"#fff3c0\" stroke-width=\"1.6\" fill=\"none\" opacity=\"0.8\"></path></svg>"));
PIE_38 = ((V)("<svg viewBox=\"0 0 80 40\" width=\"80\" height=\"40\"><ellipse cx=\"40\" cy=\"30\" rx=\"38\" ry=\"9\" fill=\"#c98a4a\"></ellipse><path d=\"M2 30 L2 22 Q40 4 78 22 L78 30 Q40 40 2 30Z\" fill=\"#b8763a\"></path><ellipse cx=\"40\" cy=\"21\" rx=\"36\" ry=\"12\" fill=\"#5a3420\"></ellipse><path d=\"M34 12 A10 10 0 1 0 50 26 A8 8 0 1 1 34 12Z\" fill=\"#fff2b8\"></path><circle cx=\"22\" cy=\"20\" r=\"1.6\" fill=\"#ffffff\" opacity=\"0.8\"></circle><circle cx=\"58\" cy=\"17\" r=\"1.3\" fill=\"#ffffff\" opacity=\"0.8\"></circle><circle cx=\"27\" cy=\"26\" r=\"1\" fill=\"#ffffff\" opacity=\"0.8\"></circle></svg>"));
boo_40 = Fn((V _arrowThis637, int _argc630, V p_636, V _a633, V _a634, V _a635, V[] _rest631) => {
V a_638 = default;
V h_639 = default;
V g_640 = default;
a_638 = Call(actor_17, V.Undef, p_636, ((V)("boo")), ((V)(W_33)));
h_639 = Call(D_10, V.Undef, p_636, ((V)("left:0;top:0;display:none;z-index:6;")), HAT_34);
g_640 = Call(D_10, V.Undef, p_636, ((V)("left:0;top:0;display:none;z-index:6;")), LENS_35);
return NewObj(2).Put("a", a_638).Put("put", Fn((V _self641, int _argc642, V s_648, V _a645, V _a646, V _a647, V[] _rest643) => {
IC[] _ic651 = _ic;
V o_650 = default;
if (_self641.IsNullish) _self641 = GlobalV;
{ V _t649 = _a645; if (_t649.IsUndef) _t649 = NewObj(0).V;
o_650 = _t649; }
Call(pose_18, V.Undef, a_638, s_648);
if (!(Truthy(s_648))) {
Call(show_16, V.Undef, h_639, (false ? V.True : V.False));
Call(show_16, V.Undef, g_640, (false ? V.True : V.False));
return default;
}
Call(put_15, V.Undef, h_639, Add(Add(GetC(s_648, "x", ref _ic651[109]), ((V)(1D))), ((V)((ToNum((GetC(s_648, "r", ref _ic651[110]) is var _t652 && Truthy(_t652) ? _t652 : ((V)(0D)))) * 0.5)))), ((V)(((ToNum(GetC(s_648, "y", ref _ic651[111])) - (W_33 * 0.86)) - ToNum((GetC(o_650, "tip", ref _ic651[112]) is var _t653 && Truthy(_t653) ? _t653 : ((V)(0D))))))), ((V)(1D)), Add((GetC(s_648, "r", ref _ic651[113]) is var _t654 && Truthy(_t654) ? _t654 : ((V)(0D))), ((V)((Truthy(GetC(o_650, "tip", ref _ic651[114])) ? (-14D) : (-6D))))), ((V)(1D)));
if (Truthy(GetC(o_650, "lens", ref _ic651[115]))) {
Call(put_15, V.Undef, g_640, GetI(GetC(o_650, "lens", ref _ic651[116]), 0), GetI(GetC(o_650, "lens", ref _ic651[117]), 1), ((V)(1D)), (GetI(GetC(o_650, "lens", ref _ic651[118]), 2) is var _t655 && Truthy(_t655) ? _t655 : ((V)(0D))), ((V)(1D)));
} else {
Call(show_16, V.Undef, g_640, (false ? V.True : V.False));
}
return default;
}, 2, "put", false)).V;
return default;
}, 1, "", true);
hoot_41 = Fn((V _arrowThis663, int _argc656, V p_662, V _a659, V _a660, V _a661, V[] _rest657) => {
V a_664 = default;
V l_665 = default;
V gl_666 = default;
a_664 = Call(actor_17, V.Undef, p_662, ((V)("hoot")), ((V)((W_33 - 4D))));
l_665 = Call(D_10, V.Undef, p_662, ((V)("left:0;top:0;display:none;z-index:6;")), LANT_36);
gl_666 = Call(glow_26, V.Undef, p_662, ((V)("rgba(255,226,140,0.55)")), ((V)(40D)), ((V)("z-index:2;")));
return NewObj(2).Put("a", a_664).Put("put", Fn((V _self667, int _argc668, V s_674, V _a671, V _a672, V _a673, V[] _rest669) => {
MC[] _mc681 = _mc;
IC[] _ic679 = _ic;
V x_677 = default;
double y_678 = 0;
V on_676 = default;
if (_self667.IsNullish) _self667 = GlobalV;
{ V _t675 = _a671; if (_t675.IsUndef) _t675 = ((V)(1D));
on_676 = _t675; }
Call(pose_18, V.Undef, a_664, s_674);
if (!(Truthy(s_674))) {
Call(show_16, V.Undef, l_665, (false ? V.True : V.False));
Call(show_16, V.Undef, gl_666, (false ? V.True : V.False));
return default;
}
x_677 = Add(GetC(s_674, "x", ref _ic679[119]), ((V)(19D)));
y_678 = ((ToNum(GetC(s_674, "y", ref _ic679[120])) - 24D) + (FdLibm.Sin(ToNum((GetC(s_674, "r", ref _ic679[121]) is var _t680 && Truthy(_t680) ? _t680 : ((V)(0D))))) * 2D));
Call(put_15, V.Undef, l_665, x_677, ((V)(y_678)), ((V)(1D)), ((V)((FdLibm.Sin((ToNum(InvokeC(GV("Date", ref _ic679[122]), "now", ref _mc681[100])) / 300D)) * 4D))), ((V)(1D)));
Call(put_15, V.Undef, gl_666, x_677, ((V)(y_678)), ((V)(1D)), ((V)(0D)), on_676);
return default;
}, 2, "put", false)).V;
return default;
}, 1, "", true);
InvokeC(SM_8, "def", ref _mc692[101], ((V)("moonpie")), Lit(ref _sh[69], _ln[69], mk_42, score_43, Fn((V _arrowThis689, int _argc682, V t_688, V _a685, V _a686, V _a687, V[] _rest683) => {
V on_690 = default;
double x_691 = 0;
on_690 = ((((GeN(t_688, 14D) && LtN(t_688, 62D)) || (GeN(t_688, 76D) && LtN(t_688, 100D))) || (GeN(t_688, 111.4) && LtN(t_688, 119.4))) ? V.True : V.False);
if (!(Truthy(on_690))) {
return V.Null;
}
x_691 = (ToNum(t_688) / 0.5);
return Lit(ref _sh[68], _ln[68], ((V)(System.Math.Floor(x_691))), ((V)((x_691 - System.Math.Floor(x_691)))), ((V)(0.6)));
return default;
}, 1, "beat", true), Arr(Arr(((V)(9D)), ((V)("gasp"))), Arr(((V)(36.6)), ((V)("laugh"))), Arr(((V)(54D)), ((V)("laugh"))), Arr(((V)(66D)), ((V)("hide"))), Arr(((V)(74.5)), ((V)("laugh"))), Arr(((V)(95D)), ((V)("hide"))), Arr(((V)(100.6)), ((V)("gasp"))), Arr(((V)(103D)), ((V)("laugh"))), Arr(((V)(112.5)), ((V)("cheer"))), Arr(((V)(117D)), ((V)("cheer"))))));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
