// movie-t3.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movie_t3_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(111);
_mc = NewMC(121);
_sh = new Shape[63];
_ln = new string[][] {
new string[] { "x", "y", "o" },
new string[] { "n" },
new string[] { "x", "y", "v", "r", "sy" },
new string[] { "l" },
new string[] { "n", "px" },
new string[] { "y", "f" },
new string[] { "y", "f" },
new string[] { "y", "f" },
new string[] { "a", "f" },
new string[] { "x", "y", "o" },
new string[] { "n", "px" },
new string[] { "m" },
new string[] { "m" },
new string[] { "y", "m", "ph", "f" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "r" },
new string[] { "a", "f" },
new string[] { "x", "y", "r" },
new string[] { "n", "px" },
new string[] { "x", "y", "v", "r", "sh" },
new string[] { "x", "y", "v", "r", "gy" },
new string[] { "y", "f", "ph" },
new string[] { "t", "f", "a", "l", "T" },
new string[] { "n", "px" },
new string[] { "m" },
new string[] { "y" },
new string[] { "m", "h" },
new string[] { "m", "h" },
new string[] { "y", "f", "ph" },
new string[] { "x", "y", "v", "sx", "sy" },
new string[] { "m", "h" },
new string[] { "m", "h" },
new string[] { "y", "m", "f" },
new string[] { "a", "m", "l" },
new string[] { "n", "px", "flash" },
new string[] { "x", "y", "v", "f", "o", "k", "sh" },
new string[] { "y", "f", "ph" },
new string[] { "t", "a", "x" },
new string[] { "n", "px" },
new string[] { "x", "y", "v", "sy" },
new string[] { "x", "y", "v" },
new string[] { "L", "l" },
new string[] { "x", "y", "k", "o" },
new string[] { "x", "y", "o" },
new string[] { "n", "px", "warm" },
new string[] { "y", "ph", "f" },
new string[] { "y", "f" },
new string[] { "a", "l", "T" },
new string[] { "x", "y", "o" },
new string[] { "n", "px", "warm" },
new string[] { "y", "ph" },
new string[] { "rgb" },
new string[] { "to", "slide", "vol", "type" },
new string[] { "to", "slide", "type", "vol" },
new string[] { "ft", "f", "vol" },
new string[] { "ft", "f", "q", "vol", "at", "sus" },
new string[] { "type", "lp", "vol" },
new string[] { "to", "slide", "type", "lp", "vol", "at" },
new string[] { "ft", "f", "fTo", "vol", "at" },
new string[] { "to", "slide", "type", "lp", "vol", "at" },
new string[] { "y", "ph" },
new string[] { "n", "ph", "amp" },
new string[] { "mk", "score", "beat", "cues" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1017 = _mc;
IC[] _ic937 = _ic;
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
V stars_32 = default;
double FY_33 = 0;
double W_34 = 0;
V forest_35 = default;
V aura_36 = default;
V walkers_37 = default;
V mk_38 = default;
V score_39 = default;
if (_self1.IsNullish) _self1 = GlobalV;
forest_35 = Fn((V _self40, int _argc41, V L_47, V seed_48, V _a45, V _a46, V[] _rest42) => {
IC[] _ic97 = _ic;
V r_51 = default;
V sky_52 = default;
V st_53 = default;
V moon_54 = default;
V lay_55 = default;
V hills_56 = default;
V L1_57 = default;
V L2_58 = default;
V gr_59 = default;
V act_60 = default;
V nite_61 = default;
V fl_62 = default;
V o_50 = default;
if (_self40.IsNullish) _self40 = GlobalV;
{ V _t49 = _a45; if (_t49.IsUndef) _t49 = NewObj(0).V;
o_50 = _t49; }
r_51 = Call(rnd_29, V.Undef, seed_48);
sky_52 = Call(D_10, V.Undef, L_47, ((V)("inset:0;")));
st_53 = Call(stars_32, V.Undef, L_47, ((V)(70D)), ((V)(320D)), ((V)(110D)), Add(seed_48, ((V)(1D))), ((V)("#fffbe0")), ((V)(1.2)));
moon_54 = Call(D_10, V.Undef, L_47, ((V)("left:250px;top:18px;width:18px;height:18px;border-radius:50%;background:#fff8d8;box-shadow:0 0 14px 5px rgba(255,248,216,0.4);display:none;")));
lay_55 = Fn((V _arrowThis75, int _argc63, V n_69, V f_70, V y_71, V hh_72, V[] _rest64) => {
MC[] _mc95 = _mc;
IC[] _ic96 = _ic;
V g_76 = default;
V col_73 = default;
V sz_74 = default;
col_73 = (_argc63 > 4 ? _rest64[0] : V.Undef);
sz_74 = (_argc63 > 5 ? _rest64[1] : V.Undef);
g_76 = Call(D_10, V.Undef, L_47, ((V)("left:0;top:0;width:1280px;height:180px;")));
{
double i_77 = 0;
i_77 = 0D;
while (true) {
if (!(Lt(((V)(i_77)), n_69))) break;
double x_79 = 0;
double s_80 = 0;
x_79 = ((i_77 * (1280D / ToNum(n_69))) + (ToNum(Call(r_51, V.Undef)) * 40D));
s_80 = (ToNum(sz_74) * (0.8 + (ToNum(Call(r_51, V.Undef)) * 0.5)));
Call(D_10, V.Undef, g_76, ((V)(JsStrBuf.Begin().S("left:").N((x_79 + (s_80 * 0.42))).S("px;top:").N((ToNum(y_71) - 4D)).S("px;width:").N((s_80 * 0.16)).S("px;height:").V(Add(hh_72, ((V)(6D)))).S("px;background:").V(GetI(col_73, 1)).S(";").End())));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((-0.28))), ((V)(0.22)), ((V)(0.75))), Arr(((V)(0.3)), ((V)(0.2)), ((V)(0.72)))), "forEach", ref _mc95[0], Fn((V _arrowThis94, int _argc81, V _a83, V _a84, V _a85, V _a86, V[] _rest82) => {
V dx_89 = default;
V dy_91 = default;
V k_93 = default;
{ V _t87 = ListOf(_a83);
{ V _t88 = GetIdx(_t87, 0D);
dx_89 = _t88; }
{ V _t90 = GetIdx(_t87, 1D);
dy_91 = _t90; }
{ V _t92 = GetIdx(_t87, 2D);
k_93 = _t92; }
}
return Call(D_10, V.Undef, g_76, ((V)(JsStrBuf.Begin().S("left:").N(((x_79 + (s_80 * ToNum(Add(((V)(0.5)), dx_89)))) - ((s_80 * ToNum(k_93)) / 2D))).S("px;top:").N(((ToNum(y_71) - (s_80 * 0.9)) + (s_80 * ToNum(dy_91)))).S("px;width:").N((s_80 * ToNum(k_93))).S("px;height:").N(((s_80 * ToNum(k_93)) * 0.95)).S("px;border-radius:50%;background:").V(GetI(col_73, 0)).S(";").End())));
}, 1, "", true));
i_77++;
}
}
SetC(g_76, "_f", f_70, ref _ic96[0]);
return g_76;
return default;
}, 6, "", true);
hills_56 = Call(D_10, V.Undef, L_47, ((V)("left:0;top:84px;width:1280px;height:60px;background:radial-gradient(ellipse 120px 40px at 80px 60px,#6b9a7a 98%,transparent 100%) 0 0/260px 60px repeat-x;")));
SetC(hills_56, "_f", ((V)(0.15)), ref _ic97[1]);
L1_57 = Call(lay_55, V.Undef, ((V)(10D)), ((V)(0.35)), ((V)(118D)), ((V)(22D)), Arr(((V)("#4f8a5a")), ((V)("#5a4030"))), ((V)(46D)));
L2_58 = Call(lay_55, V.Undef, ((V)(7D)), ((V)(0.8)), ((V)(140D)), ((V)(18D)), Arr(((V)("#3d7a48")), ((V)("#4a3424"))), ((V)(62D)));
gr_59 = Call(D_10, V.Undef, L_47, ((V)(JsStrBuf.Begin().S("left:0;top:").N((FY_33 - 4D)).S("px;width:320px;height:").N((184D - FY_33)).S("px;background:linear-gradient(#5aa05a,#3f7a42);").End())));
Call(D_10, V.Undef, gr_59, ((V)("left:0;top:0;width:320px;height:3px;background:#7ec46e;")));
act_60 = Call(D_10, V.Undef, L_47, ((V)("inset:0;")));
nite_61 = Call(D_10, V.Undef, L_47, ((V)("inset:0;pointer-events:none;background:#0a1440;opacity:0;")));
fl_62 = Call(D_10, V.Undef, L_47, ((V)("inset:0;pointer-events:none;background:#eef4ff;opacity:0;")));
return NewObj(3).Put("act", act_60).Put("gr", gr_59).Put("upd", Fn((V _self98, int _argc99, V t_105, V _a102, V _a103, V _a104, V[] _rest100) => {
MC[] _mc115 = _mc;
IC[] _ic111 = _ic;
V n_108 = default;
V px_109 = default;
V w_110 = default;
V q_107 = default;
if (_self98.IsNullish) _self98 = GlobalV;
{ V _t106 = _a102; if (_t106.IsUndef) _t106 = NewObj(0).V;
q_107 = _t106; }
n_108 = (GetC(q_107, "n", ref _ic111[2]) is var _t112 && !_t112.IsNullish ? _t112 : ((V)(0D)));
px_109 = (GetC(q_107, "px", ref _ic111[3]) is var _t113 && Truthy(_t113) ? _t113 : ((V)(0D)));
w_110 = (GetC(q_107, "warm", ref _ic111[4]) is var _t114 && Truthy(_t114) ? _t114 : ((V)(0D)));
SetC(GetC(sky_52, "style", ref _ic111[5]), "background", ((V)(JsStrBuf.Begin().S("linear-gradient(").V(InvokeC(Arr(((V)(JsStrBuf.Begin().S("hsl(").V(Call(lerp_31, V.Undef, ((V)(205D)), ((V)(232D)), n_108)).S(",").V(Call(lerp_31, V.Undef, ((V)(70D)), ((V)(55D)), n_108)).S("%,").V(Call(lerp_31, V.Undef, ((V)(68D)), ((V)(14D)), n_108)).S("%)").End())), ((V)(JsStrBuf.Begin().S("hsl(").V(Call(lerp_31, V.Undef, ((V)(195D)), ((V)(260D)), n_108)).S(",").V(Call(lerp_31, V.Undef, ((V)(70D)), ((V)(40D)), n_108)).S("%,").V(Call(lerp_31, V.Undef, ((V)(84D)), ((V)(24D)), n_108)).S("%)").End()))), "join", ref _mc115[1], ((V)(",")))).S(")").End())), ref _ic111[6]);
if (Truthy(w_110)) {
SetC(GetC(sky_52, "style", ref _ic111[7]), "background", ((V)(JsStrBuf.Begin().S("linear-gradient(hsl(").V(Call(lerp_31, V.Undef, ((V)(232D)), ((V)(280D)), w_110)).S(",60%,").V(Call(lerp_31, V.Undef, ((V)(14D)), ((V)(30D)), w_110)).S("%),hsl(").V(Call(lerp_31, V.Undef, ((V)(260D)), ((V)(40D)), w_110)).S(",80%,").V(Call(lerp_31, V.Undef, ((V)(24D)), ((V)(62D)), w_110)).S("%))").End())), ref _ic111[8]);
}
SetC(GetC(st_53, "style", ref _ic111[9]), "opacity", InvokeC(Call(cl_30, V.Undef, ((V)(((ToNum(n_108) - 0.4) * 2D)))), "toFixed", ref _mc115[2], ((V)(2D))), ref _ic111[10]);
Call(show_16, V.Undef, moon_54, (GtN(n_108, 0.5) ? V.True : V.False));
InvokeC(Arr(hills_56, L1_57, L2_58), "forEach", ref _mc115[4], Fn((V _arrowThis123, int _argc116, V g_122, V _a119, V _a120, V _a121, V[] _rest117) => {
MC[] _mc125 = _mc;
IC[] _ic124 = _ic;
SetC(GetC(g_122, "style", ref _ic124[12]), "transform", ((V)(JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)((-((ToNum(px_109) * ToNum(GetC(g_122, "_f", ref _ic124[11]))) % 640D)))), "toFixed", ref _mc125[3], ((V)(1D)))).S("px)").End())), ref _ic124[13]);
return default;
}, 1, "", true));
SetC(GetC(nite_61, "style", ref _ic111[14]), "opacity", InvokeC(((V)(((ToNum(n_108) * 0.5) * (1D - (ToNum(w_110) * 0.8))))), "toFixed", ref _mc115[5], ((V)(3D))), ref _ic111[15]);
SetC(GetC(fl_62, "style", ref _ic111[17]), "opacity", InvokeC(((V)((ToNum((GetC(q_107, "flash", ref _ic111[16]) is var _t126 && Truthy(_t126) ? _t126 : ((V)(0D)))) * 0.6))), "toFixed", ref _mc115[6], ((V)(3D))), ref _ic111[18]);
return default;
}, 2, "upd", false)).V;
return default;
}, 3, "forest", false);
mk_38 = Fn((V _self127, int _argc128, V _a130, V _a131, V _a132, V _a133, V[] _rest129) => {
MC[] _mc180 = _mc;
V S_134 = default;
if (_self127.IsNullish) _self127 = GlobalV;
S_134 = Arr();
PushC(S_134, ref _mc180[9], NewObj(5).Put("a", ((V)(0D))).Put("b", ((V)(20D))).Put("rgb", ((V)("255,220,150"))).Put("lit", Fn((V _arrowThis142, int _argc135, V t_141, V _a138, V _a139, V _a140, V[] _rest136) => {
return ((V)((0.9 - (ToNum(Call(P_11, V.Undef, t_141, ((V)(6D)), ((V)(13D)))) * 0.6))));
}, 1, "lit", true)).Put("mk", Fn((V _self143, int _argc144, V L_150, V _a147, V _a148, V _a149, V[] _rest145) => {
IC[] _ic157 = _ic;
V F_151 = default;
V lu_152 = default;
V au_153 = default;
V sp_154 = default;
V ti_155 = default;
V ff_156 = default;
if (_self143.IsNullish) _self143 = GlobalV;
F_151 = Call(forest_35, V.Undef, L_150, ((V)(3D)));
lu_152 = Call(actor_17, V.Undef, GetC(F_151, "act", ref _ic157[19]), ((V)("lumi")), ((V)(W_34)));
au_153 = Call(aura_36, V.Undef, GetC(F_151, "act", ref _ic157[20]));
sp_154 = Call(bub_21, V.Undef, L_150);
ti_155 = Call(D_10, V.Undef, L_150, ((V)("left:0;top:30px;width:320px;text-align:center;font-family:Georgia,serif;font-style:italic;font-weight:700;font-size:24px;line-height:1.1;color:#fffbe8;text-shadow:0 0 12px rgba(255,220,120,0.8),0 2px 0 #3a2a10;z-index:40;")), ((V)("The Lantern of<br>Lost Woods")));
ff_156 = Call(parts_23, V.Undef, GetC(F_151, "act", ref _ic157[21]), ((V)(8D)), ((V)("width:3px;height:3px;border-radius:50%;background:#fff6a0;box-shadow:0 0 5px 2px #ffe060;")), V.Null, Fn((V _arrowThis166, int _argc158, V i_164, V t_165, V _a162, V _a163, V[] _rest159) => {
return ((GtN(t_165, 7D) && LtN(t_165, 13D)) ? Lit(ref _sh[0], _ln[0], ((V)(((40D + (ToNum(i_164) * 34D)) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_165) * 0.8))), i_164))) * 14D)))), ((V)(((60D + ((ToNum(i_164) % 3D) * 22D)) + (FdLibm.Cos(ToNum(Add(((V)((ToNum(t_165) * 1.1))), i_164))) * 10D)))), ((V)((0.4 + (0.6 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_165) * 2D))), i_164))))))))) : V.Null);
}, 2, "", true));
return Fn((V _arrowThis174, int _argc167, V t_173, V _a170, V _a171, V _a172, V[] _rest168) => {
MC[] _mc179 = _mc;
IC[] _ic178 = _ic;
V n_175 = default;
double @out_176 = 0;
V s_177 = default;
n_175 = Call(P_11, V.Undef, t_173, ((V)(5D)), ((V)(12D)), GetC(E_12, "io", ref _ic178[22]));
@out_176 = (LtN(t_173, 11D) ? 1D : (LtN(t_173, 13D) ? (((FdLibm.Sin((ToNum(t_173) * 40D)) > 0.2) ? 0.8 : 0.15) * (1D - ToNum(Call(P_11, V.Undef, t_173, ((V)(12.4)), ((V)(13D)))))) : 0D));
InvokeC(F_151, "upd", ref _mc179[7], t_173, Lit(ref _sh[1], _ln[1], n_175));
SetC(GetC(ti_155, "style", ref _ic178[23]), "opacity", InvokeC(((V)((ToNum(Call(P_11, V.Undef, t_173, ((V)(0.8)), ((V)(2.2)))) * (1D - ToNum(Call(P_11, V.Undef, t_173, ((V)(5.5)), ((V)(6.6)))))))), "toFixed", ref _mc179[8], ((V)(3D))), ref _ic178[24]);
s_177 = Lit(ref _sh[2], _ln[2], ((V)(160D)), ((V)(FY_33)), ((V)(((GtN(t_173, 13.4) && LtN(t_173, 15D)) ? "left" : "front"))), ((V)((GtN(t_173, 13D) ? (-4D) : 0D))), ((V)((1D + (0.01 * FdLibm.Sin((ToNum(t_173) * 3D)))))));
Call(pose_18, V.Undef, lu_152, s_177);
Call(put_15, V.Undef, au_153, ((V)(160D)), ((V)((FY_33 - 26D))), ((V)((1D + (0.06 * FdLibm.Sin((ToNum(t_173) * 5D)))))), ((V)(0D)), ((V)(@out_176)));
Call(ff_156, V.Undef, t_173);
Call(lines_22, V.Undef, sp_154, t_173, Arr(Arr(((V)(15D)), ((V)(19.4)), ((V)("My lantern... it went out!")), ((V)("l")))), Lit(ref _sh[3], _ln[3], Arr(((V)(160D)), ((V)((FY_33 - 58D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[13], NewObj(5).Put("a", ((V)(20D))).Put("b", ((V)(40D))).Put("rgb", ((V)("150,170,255"))).Put("lit", Fn((V _arrowThis188, int _argc181, V t_187, V _a184, V _a185, V _a186, V[] _rest182) => {
return ((V)(0.35));
}, 1, "lit", true)).Put("mk", Fn((V _self189, int _argc190, V L_196, V _a193, V _a194, V _a195, V[] _rest191) => {
IC[] _ic203 = _ic;
V F_197 = default;
V lu_198 = default;
V ac_199 = default;
V fa_200 = default;
V sp_201 = default;
V map_202 = default;
if (_self189.IsNullish) _self189 = GlobalV;
F_197 = Call(forest_35, V.Undef, L_196, ((V)(5D)));
lu_198 = Call(actor_17, V.Undef, GetC(F_197, "act", ref _ic203[25]), ((V)("lumi")), ((V)(W_34)));
ac_199 = Call(actor_17, V.Undef, GetC(F_197, "act", ref _ic203[26]), ((V)("acorn")), ((V)((W_34 - 6D))));
fa_200 = Call(actor_17, V.Undef, GetC(F_197, "act", ref _ic203[27]), ((V)("fawn")), ((V)(W_34)));
sp_201 = Call(bub_21, V.Undef, L_196);
map_202 = Call(D_10, V.Undef, L_196, ((V)("left:60px;top:22px;width:200px;height:118px;transform-origin:50% 50%;display:none;z-index:30;border-radius:4px;background:linear-gradient(135deg,#f4e2b4,#e6c98a);box-shadow:0 4px 10px rgba(0,0,0,0.4);")), ((V)("<svg viewBox=\"0 0 200 118\" width=\"200\" height=\"118\"><path d=\"M10 10 L190 10 L190 108 L10 108Z\" fill=\"none\" stroke=\"#a07a3a\" stroke-width=\"2\" stroke-dasharray=\"1 0\"></path><path d=\"M120 86 L150 26 L180 86Z\" fill=\"#8a9a6a\" stroke=\"#5a4a2a\" stroke-width=\"1.4\"></path><path d=\"M142 42 L150 26 L158 42 Q150 46 142 42Z\" fill=\"#ffffff\"></path><circle cx=\"150\" cy=\"34\" r=\"5\" fill=\"#8fe8ff\" stroke=\"#3a7aa0\" stroke-width=\"1\"></circle><path d=\"M22 92 Q50 60 70 84 T112 70 T146 40\" stroke=\"#a0402a\" stroke-width=\"2\" stroke-dasharray=\"4 4\" fill=\"none\"></path><path d=\"M54 70 Q66 74 78 66\" stroke=\"#4a8ac8\" stroke-width=\"5\" fill=\"none\" opacity=\"0.7\"></path><circle cx=\"92\" cy=\"80\" r=\"6\" fill=\"#d9a03a\"></circle><circle cx=\"108\" cy=\"58\" r=\"5\" fill=\"#c84a4a\"></circle><circle cx=\"108\" cy=\"58\" r=\"1.4\" fill=\"#ffffff\"></circle><text x=\"150\" y=\"100\" font-size=\"9\" text-anchor=\"middle\" fill=\"#5a3a1a\" font-family=\"Georgia\" font-style=\"italic\">Glow Spring</text><circle cx=\"22\" cy=\"92\" r=\"3\" fill=\"#5a3a1a\"></circle></svg>")));
return Fn((V _arrowThis211, int _argc204, V t_210, V _a207, V _a208, V _a209, V[] _rest205) => {
MC[] _mc214 = _mc;
IC[] _ic213 = _ic;
double ms_212 = 0;
InvokeC(F_197, "upd", ref _mc214[10], t_210, Lit(ref _sh[4], _ln[4], ((V)(0.72)), ((V)((ToNum(Call(P_11, V.Undef, t_210, ((V)(17D)), ((V)(20D)), GetC(E_12, "in", ref _ic213[28]))) * 120D)))));
ms_212 = (ToNum(Call(P_11, V.Undef, t_210, ((V)(5D)), ((V)(6.2)), GetC(E_12, "out", ref _ic213[29]))) * (1D - ToNum(Call(P_11, V.Undef, t_210, ((V)(11.4)), ((V)(12.2))))));
if ((ms_212 > 0.01)) {
Call(show_16, V.Undef, map_202, (true ? V.True : V.False));
SetC(GetC(map_202, "style", ref _ic213[30]), "transform", ((V)(JsStrBuf.Begin().S("scaleX(").V(InvokeC(((V)(ms_212)), "toFixed", ref _mc214[11], ((V)(3D)))).S(") rotate(").V(InvokeC(((V)(((-2D) + (FdLibm.Sin(ToNum(t_210)) * 0.8)))), "toFixed", ref _mc214[12], ((V)(2D)))).S("deg)").End())), ref _ic213[31]);
} else {
Call(show_16, V.Undef, map_202, (false ? V.True : V.False));
}
Call(pose_18, V.Undef, lu_198, Call(go_19, V.Undef, t_210, Arr(Arr(((V)(0D)), ((V)(160D))), Arr(((V)(17D)), ((V)(160D))), Arr(((V)(20D)), ((V)(360D)))), Lit(ref _sh[5], _ln[5], ((V)(FY_33)), ((V)("front")))));
Call(pose_18, V.Undef, ac_199, Call(go_19, V.Undef, t_210, Arr(Arr(((V)(0D)), ((V)((-30D)))), Arr(((V)(3D)), ((V)(110D))), Arr(((V)(17D)), ((V)(110D))), Arr(((V)(20D)), ((V)(300D)))), Lit(ref _sh[6], _ln[6], ((V)(FY_33)), ((V)("front")))));
Call(pose_18, V.Undef, fa_200, Call(go_19, V.Undef, t_210, Arr(Arr(((V)(0D)), ((V)(360D))), Arr(((V)(3.4)), ((V)(214D))), Arr(((V)(17D)), ((V)(214D))), Arr(((V)(20D)), ((V)(420D)))), Lit(ref _sh[7], _ln[7], ((V)(FY_33)), ((V)("front")))));
Call(lines_22, V.Undef, sp_201, t_210, Arr(Arr(((V)(3.6)), ((V)(5.2)), ((V)("Look, an old map!")), ((V)("f"))), Arr(((V)(12.4)), ((V)(14.6)), ((V)("We\u2019ll help you, Lumi!")), ((V)("a"))), Arr(((V)(14.8)), ((V)(17D)), ((V)("To Mossy Mountain!")), ((V)("f")))), Lit(ref _sh[8], _ln[8], Arr(((V)(110D)), ((V)((FY_33 - 54D)))), Arr(((V)(214D)), ((V)((FY_33 - 58D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[23], NewObj(5).Put("a", ((V)(40D))).Put("b", ((V)(65D))).Put("rgb", ((V)("150,190,255"))).Put("lit", Fn((V _arrowThis222, int _argc215, V t_221, V _a218, V _a219, V _a220, V[] _rest216) => {
return ((V)(0.4));
}, 1, "lit", true)).Put("mk", Fn((V _self223, int _argc224, V L_230, V _a227, V _a228, V _a229, V[] _rest225) => {
MC[] _mc248 = _mc;
IC[] _ic249 = _ic;
V F_231 = default;
V ns_232 = default;
V sp_233 = default;
V rv_234 = default;
V rw_235 = default;
V SX_236 = default;
V spl_237 = default;
if (_self223.IsNullish) _self223 = GlobalV;
F_231 = Call(forest_35, V.Undef, L_230, ((V)(7D)));
ns_232 = InvokeC(Arr(((V)("lumi")), ((V)("acorn")), ((V)("fawn"))), "map", ref _mc248[14], Fn((V _arrowThis246, int _argc238, V k_244, V i_245, V _a242, V _a243, V[] _rest239) => {
IC[] _ic247 = _ic;
return Call(actor_17, V.Undef, GetC(F_231, "act", ref _ic247[32]), k_244, ((V)((SEqN(i_245, 1D) ? (W_34 - 6D) : W_34))));
}, 2, "", true));
sp_233 = Call(bub_21, V.Undef, L_230);
rv_234 = Call(D_10, V.Undef, GetC(F_231, "act", ref _ic249[33]), ((V)(JsStrBuf.Begin().S("left:96px;top:").N((FY_33 - 6D)).S("px;width:150px;height:40px;background:repeating-linear-gradient(90deg,#4a9ad8 0 14px,#5aaae6 14px 22px);").End())), ((V)("")));
rw_235 = Call(D_10, V.Undef, rv_234, ((V)("inset:0;background:repeating-linear-gradient(90deg,rgba(255,255,255,0.35) 0 4px,rgba(255,255,255,0) 4px 26px);")));
SX_236 = Arr(((V)(118D)), ((V)(148D)), ((V)(178D)), ((V)(208D)), ((V)(238D)));
InvokeC(SX_236, "forEach", ref _mc248[15], Fn((V _arrowThis257, int _argc250, V x_256, V _a253, V _a254, V _a255, V[] _rest251) => {
IC[] _ic258 = _ic;
return Call(D_10, V.Undef, GetC(F_231, "act", ref _ic258[34]), ((V)(JsStrBuf.Begin().S("left:").N((ToNum(x_256) - 11D)).S("px;top:").N((FY_33 - 4D)).S("px;width:22px;height:9px;border-radius:50%;background:#8a8a90;box-shadow:inset 0 2px 0 #b0b0b6;").End())));
}, 1, "", true));
spl_237 = Call(parts_23, V.Undef, GetC(F_231, "act", ref _ic249[35]), ((V)(10D)), ((V)("width:4px;height:4px;border-radius:50%;background:#cfeaff;z-index:7;")), V.Null, Fn((V _arrowThis267, int _argc259, V i_265, V t_266, V _a263, V _a264, V[] _rest260) => {
double d_268 = 0;
double a_269 = 0;
d_268 = (ToNum(t_266) - 10.4);
if (((d_268 < 0D) || (d_268 > 0.9))) {
return V.Null;
}
a_269 = ((-System.Math.PI) * (0.2 + (0.6 * (ToNum(i_265) / 9D))));
return Lit(ref _sh[9], _ln[9], ((V)((178D + ((FdLibm.Cos(a_269) * 40D) * d_268)))), ((V)((((FY_33 + 4D) + ((FdLibm.Sin(a_269) * 60D) * d_268)) + ((60D * d_268) * d_268)))), ((V)((1D - (d_268 / 0.9)))));
return default;
}, 2, "", true));
return Fn((V _arrowThis277, int _argc270, V t_276, V _a273, V _a274, V _a275, V[] _rest271) => {
MC[] _mc278 = _mc;
IC[] _ic279 = _ic;
InvokeC(F_231, "upd", ref _mc278[16], t_276, Lit(ref _sh[10], _ln[10], ((V)(0.72)), ((V)((300D + (Min(ToNum(t_276), 4D) * 30D))))));
SetC(GetC(rw_235, "style", ref _ic279[36]), "backgroundPosition", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(t_276) * 30D))), "toFixed", ref _mc278[17], ((V)(1D)))).S("px 0").End())), ref _ic279[37]);
InvokeC(ns_232, "forEach", ref _mc278[22], Fn((V _arrowThis288, int _argc280, V n_286, V i_287, V _a284, V _a285, V[] _rest281) => {
MC[] _mc302 = _mc;
IC[] _ic304 = _ic;
double a_289 = 0;
V hk_290 = default;
V s_291 = default;
a_289 = (4D + (ToNum(i_287) * 1.6));
hk_290 = Arr(Arr(((V)(0D)), ((V)(((-30D) - (ToNum(i_287) * 34D))))), Arr(((V)(a_289)), ((V)(92D))));
InvokeC(SX_236, "forEach", ref _mc302[19], Fn((V _arrowThis300, int _argc292, V x_298, V k_299, V _a296, V _a297, V[] _rest293) => {
MC[] _mc301 = _mc;
return PushC(hk_290, ref _mc301[18], Arr(((V)(((a_289 + 0.6) + (ToNum(k_299) * 0.6)))), x_298, V.Null, Lit(ref _sh[11], _ln[11], ((V)("hop")))));
}, 2, "", true));
PushC(hk_290, ref _mc302[20], Arr(((V)(((a_289 + 0.6) + (5D * 0.6)))), ((V)((270D + (ToNum(i_287) * 10D)))), V.Null, Lit(ref _sh[12], _ln[12], ((V)("hop")))));
PushC(hk_290, ref _mc302[21], Arr(((V)(25D)), ((V)((270D + (ToNum(i_287) * 10D))))));
s_291 = Call(go_19, V.Undef, t_276, hk_290, Lit(ref _sh[13], _ln[13], ((V)(FY_33)), ((V)("walk")), i_287, ((V)("front"))));
if (((SEqN(i_287, 1D) && GtN(t_276, 9.6)) && LtN(t_276, 13.6))) {
double sl_303 = 0;
sl_303 = (ToNum(Call(P_11, V.Undef, t_276, ((V)(9.6)), ((V)(10.3)), GetC(E_12, "in", ref _ic304[38]))) * (1D - ToNum(Call(P_11, V.Undef, t_276, ((V)(12D)), ((V)(12.8)), GetC(E_12, "back", ref _ic304[39])))));
s_291 = Lit(ref _sh[14], _ln[14], ((V)((178D + (6D * sl_303)))), ((V)((FY_33 + (10D * sl_303)))), ((V)((LtN(t_276, 12D) ? "right" : "front"))), ((V)(((40D * sl_303) * (1D + (0.1 * FdLibm.Sin((ToNum(t_276) * 20D))))))));
}
if (((SEqN(i_287, 2D) && GtN(t_276, 10D)) && LtN(t_276, 12.8))) {
s_291 = Lit(ref _sh[15], _ln[15], ((V)(160D)), ((V)(FY_33)), ((V)("right")), ((V)(((18D * ToNum(Call(P_11, V.Undef, t_276, ((V)(10D)), ((V)(10.5))))) * (1D - ToNum(Call(P_11, V.Undef, t_276, ((V)(12D)), ((V)(12.8)))))))));
}
Call(pose_18, V.Undef, n_286, s_291);
return default;
}, 2, "", true));
Call(spl_237, V.Undef, t_276);
Call(lines_22, V.Undef, sp_233, t_276, Arr(Arr(((V)(9.6)), ((V)(11.2)), ((V)("Whoa-whoa-whoa!")), ((V)("a"))), Arr(((V)(12D)), ((V)(14.6)), ((V)("Got you!")), ((V)("f"))), Arr(((V)(17.5)), ((V)(21D)), ((V)("Thank you, Fawn!")), ((V)("a")))), Lit(ref _sh[16], _ln[16], (LtN(t_276, 15D) ? Arr(((V)(178D)), ((V)((FY_33 - 52D)))) : Arr(((V)(280D)), ((V)((FY_33 - 52D))))), Arr(((V)(160D)), ((V)((FY_33 - 58D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[28], NewObj(5).Put("a", ((V)(65D))).Put("b", ((V)(90D))).Put("rgb", ((V)("255,210,120"))).Put("lit", Fn((V _arrowThis312, int _argc305, V t_311, V _a308, V _a309, V _a310, V[] _rest306) => {
return ((V)(0.45));
}, 1, "lit", true)).Put("mk", Fn((V _self313, int _argc314, V L_320, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc341 = _mc;
IC[] _ic330 = _ic;
V F_321 = default;
V tr_322 = default;
V hole_323 = default;
V te_324 = default;
V tc_325 = default;
V drip_326 = default;
V ns_327 = default;
V sp_328 = default;
V bees_329 = default;
if (_self313.IsNullish) _self313 = GlobalV;
F_321 = Call(forest_35, V.Undef, L_320, ((V)(9D)));
tr_322 = Call(D_10, V.Undef, GetC(F_321, "act", ref _ic330[40]), ((V)(JsStrBuf.Begin().S("left:176px;top:20px;width:70px;height:").N((FY_33 - 16D)).S("px;border-radius:30px 30px 4px 4px;background:linear-gradient(90deg,#6a4a2a,#8a6038 50%,#5a3a20);").End())));
Call(D_10, V.Undef, GetC(F_321, "act", ref _ic330[41]), ((V)("left:150px;top:-10px;width:120px;height:60px;border-radius:50%;background:#3d7a48;")));
hole_323 = Call(D_10, V.Undef, GetC(F_321, "act", ref _ic330[42]), ((V)("left:193px;top:72px;width:36px;height:42px;border-radius:50%;background:#2a1a0c;")));
te_324 = Call(actor_17, V.Undef, GetC(F_321, "act", ref _ic330[43]), ((V)("teddy")), ((V)((W_34 + 4D))));
tc_325 = Call(D_10, V.Undef, GetC(F_321, "act", ref _ic330[44]), ((V)("left:186px;top:96px;width:50px;height:60px;border-radius:40% 40% 0 0/14px 14px 0 0;background:linear-gradient(90deg,#6a4a2a,#8a6038 50%,#5a3a20) -10px 0/70px 100%;z-index:4;")));
drip_326 = Call(D_10, V.Undef, GetC(F_321, "act", ref _ic330[45]), ((V)("left:196px;top:110px;width:6px;height:18px;border-radius:0 0 4px 4px;background:#f2b630;z-index:5;")));
ns_327 = InvokeC(Arr(((V)("lumi")), ((V)("acorn")), ((V)("fawn"))), "map", ref _mc341[24], Fn((V _arrowThis339, int _argc331, V k_337, V i_338, V _a335, V _a336, V[] _rest332) => {
IC[] _ic340 = _ic;
return Call(actor_17, V.Undef, GetC(F_321, "act", ref _ic340[46]), k_337, ((V)((SEqN(i_338, 1D) ? (W_34 - 6D) : W_34))));
}, 2, "", true));
sp_328 = Call(bub_21, V.Undef, L_320);
bees_329 = Call(parts_23, V.Undef, GetC(F_321, "act", ref _ic330[47]), ((V)(4D)), ((V)("width:8px;height:6px;border-radius:50%;background:repeating-linear-gradient(90deg,#f2c030 0 2px,#2a1a0c 2px 4px);z-index:8;")), V.Null, Fn((V _arrowThis350, int _argc342, V i_348, V t_349, V _a346, V _a347, V[] _rest343) => {
return Lit(ref _sh[17], _ln[17], ((V)((211D + (FdLibm.Cos(((ToNum(t_349) * 3D) + (ToNum(i_348) * 1.6))) * (26D + (ToNum(i_348) * 4D)))))), ((V)((70D + (FdLibm.Sin(ToNum(Add(((V)((ToNum(t_349) * 4.2))), i_348))) * 14D)))), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_349) * 9D))), i_348))) * 20D))));
}, 2, "", true));
return Fn((V _arrowThis358, int _argc351, V t_357, V _a354, V _a355, V _a356, V[] _rest352) => {
MC[] _mc361 = _mc;
IC[] _ic362 = _ic;
V pop_359 = default;
double heave_360 = 0;
InvokeC(F_321, "upd", ref _mc361[25], t_357, Lit(ref _sh[18], _ln[18], ((V)(0.72)), ((V)(420D))));
Call(bees_329, V.Undef, t_357);
pop_359 = Call(P_11, V.Undef, t_357, ((V)(15D)), ((V)(17.4)), GetC(E_12, "lin", ref _ic362[48]));
heave_360 = ((GtN(t_357, 7D) && LtN(t_357, 15D)) ? Max(0D, FdLibm.Sin((((ToNum(t_357) - 7D) * System.Math.PI) / 2.6))) : 0D);
if (LtN(t_357, 15D)) {
Call(pose_18, V.Undef, te_324, Lit(ref _sh[19], _ln[19], ((V)((211D + ((FdLibm.Sin((ToNum(t_357) * 7D)) * 2D) * (1D - heave_360))))), ((V)((114D - (heave_360 * 6D)))), ((V)("front")), ((V)(((FdLibm.Sin((ToNum(t_357) * 5D)) * 6D) + (heave_360 * (-8D))))), (false ? V.True : V.False)));
Call(show_16, V.Undef, tc_325, (true ? V.True : V.False));
} else {
double h_363 = 0;
Call(show_16, V.Undef, tc_325, (false ? V.True : V.False));
h_363 = (FdLibm.Sin((System.Math.PI * Min(1D, ToNum(pop_359)))) * 50D);
Call(pose_18, V.Undef, te_324, Lit(ref _sh[20], _ln[20], Call(lerp_31, V.Undef, ((V)(211D)), ((V)(150D)), pop_359), ((V)((ToNum(Call(lerp_31, V.Undef, ((V)(114D)), ((V)(FY_33)), pop_359)) - h_363))), ((V)("front")), ((V)((LtN(pop_359, 1D) ? (ToNum(pop_359) * 360D) : 0D))), ((V)(FY_33))));
}
SetC(GetC(drip_326, "style", ref _ic362[49]), "height", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((12D + (6D * FdLibm.Sin((ToNum(t_357) * 2D)))))), "toFixed", ref _mc361[26], ((V)(1D)))).S("px").End())), ref _ic362[50]);
InvokeC(ns_327, "forEach", ref _mc361[27], Fn((V _arrowThis372, int _argc364, V n_370, V i_371, V _a368, V _a369, V[] _rest365) => {
IC[] _ic376 = _ic;
V s_373 = default;
s_373 = Call(go_19, V.Undef, t_357, Arr(Arr(((V)(0D)), ((V)((40D + (ToNum(i_371) * 30D))))), Arr(((V)(6.5)), ((V)((140D - (ToNum(i_371) * 26D))))), Arr(((V)(17.4)), ((V)((140D - (ToNum(i_371) * 26D))))), Arr(((V)(19D)), ((V)((110D - (ToNum(i_371) * 26D)))))), Lit(ref _sh[21], _ln[21], ((V)(FY_33)), ((V)("right")), i_371));
if (Truthy(((s_373 is var _t374 && !Truthy(_t374) ? _t374 : (GtN(t_357, 7D) ? V.True : V.False)) is var _t375 && !Truthy(_t375) ? _t375 : (LtN(t_357, 15D) ? V.True : V.False)))) {
SetC(s_373, "v", ((V)("right")), ref _ic376[51]);
SetC(s_373, "r", ((V)(((-14D) * heave_360))), ref _ic376[52]);
OpSetC(s_373, "x", 1, ((V)((heave_360 * 6D))), ref _ic376[53]);
}
if (Truthy(((s_373 is var _t377 && !Truthy(_t377) ? _t377 : (GtN(t_357, 15D) ? V.True : V.False)) is var _t378 && !Truthy(_t378) ? _t378 : (LtN(t_357, 17.8) ? V.True : V.False)))) {
SetC(s_373, "v", ((V)("front")), ref _ic376[54]);
}
Call(pose_18, V.Undef, n_370, s_373);
return default;
}, 2, "", true));
Call(lines_22, V.Undef, sp_328, t_357, Arr(Arr(((V)(1D)), ((V)(4.6)), ((V)("Help! I\u2019m stuck in the honey tree!")), ((V)("t"))), Arr(((V)(7D)), ((V)(9D)), ((V)("Heave...")), ((V)("f"))), Arr(((V)(9.6)), ((V)(11.6)), ((V)("Ho...")), ((V)("a"))), Arr(((V)(12.2)), ((V)(14.6)), ((V)("HEAVE!")), ((V)("l"))), Arr(((V)(18D)), ((V)(22D)), ((V)("Thanks! I\u2019ll come too!")), ((V)("T")))), Lit(ref _sh[22], _ln[22], Arr(((V)(211D)), ((V)(74D))), Arr(((V)(88D)), ((V)((FY_33 - 58D)))), Arr(((V)(114D)), ((V)((FY_33 - 52D)))), Arr(((V)(140D)), ((V)((FY_33 - 58D)))), Arr(((V)(150D)), ((V)((FY_33 - 60D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[33], NewObj(5).Put("a", ((V)(90D))).Put("b", ((V)(115D))).Put("rgb", ((V)("255,140,160"))).Put("lit", Fn((V _arrowThis386, int _argc379, V t_385, V _a382, V _a383, V _a384, V[] _rest380) => {
return ((V)(0.5));
}, 1, "lit", true)).Put("mk", Fn((V _self387, int _argc388, V L_394, V _a391, V _a392, V _a393, V[] _rest389) => {
MC[] _mc423 = _mc;
IC[] _ic412 = _ic;
V F_395 = default;
V sp_396 = default;
V shroom_397 = default;
V mo_398 = default;
V ns_399 = default;
if (_self387.IsNullish) _self387 = GlobalV;
F_395 = Call(forest_35, V.Undef, L_394, ((V)(11D)));
sp_396 = Call(bub_21, V.Undef, L_394);
shroom_397 = Fn((V _arrowThis410, int _argc400, V x_406, V w_407, V h_408, V c_409, V[] _rest401) => {
IC[] _ic411 = _ic;
Call(D_10, V.Undef, GetC(F_395, "act", ref _ic411[55]), ((V)(JsStrBuf.Begin().S("left:").N((ToNum(x_406) - (ToNum(w_407) * 0.14))).S("px;top:").N((FY_33 - ToNum(h_408))).S("px;width:").N((ToNum(w_407) * 0.28)).S("px;height:").V(h_408).S("px;border-radius:8px 8px 2px 2px;background:#f4ead2;").End())));
Call(D_10, V.Undef, GetC(F_395, "act", ref _ic411[56]), ((V)(JsStrBuf.Begin().S("left:").N((ToNum(x_406) - (ToNum(w_407) / 2D))).S("px;top:").N(((FY_33 - ToNum(h_408)) - (ToNum(w_407) * 0.38))).S("px;width:").V(w_407).S("px;height:").N((ToNum(w_407) * 0.5)).S("px;border-radius:").V(w_407).S("px ").V(w_407).S("px 6px 6px;background:radial-gradient(circle at 30% 40%,#fff 0 5%,transparent 6%),radial-gradient(circle at 66% 30%,#fff 0 6%,transparent 7%),radial-gradient(circle at 50% 70%,#fff 0 4%,transparent 5%),").V(c_409).S(";").End())));
return default;
}, 4, "", true);
Call(shroom_397, V.Undef, ((V)(196D)), ((V)(70D)), ((V)(54D)), ((V)("#d8443a")));
Call(shroom_397, V.Undef, ((V)(250D)), ((V)(54D)), ((V)(34D)), ((V)("#e0603a")));
Call(shroom_397, V.Undef, ((V)(36D)), ((V)(50D)), ((V)(30D)), ((V)("#c8443a")));
mo_398 = Call(actor_17, V.Undef, GetC(F_395, "act", ref _ic412[57]), ((V)("moss")), ((V)((W_34 - 4D))));
ns_399 = InvokeC(Arr(((V)("lumi")), ((V)("acorn")), ((V)("fawn")), ((V)("teddy"))), "map", ref _mc423[29], Fn((V _arrowThis421, int _argc413, V k_419, V i_420, V _a417, V _a418, V[] _rest414) => {
IC[] _ic422 = _ic;
return Call(actor_17, V.Undef, GetC(F_395, "act", ref _ic422[58]), k_419, ((V)((SEqN(i_420, 1D) ? (W_34 - 6D) : W_34))));
}, 2, "", true));
return Fn((V _arrowThis431, int _argc424, V t_430, V _a427, V _a428, V _a429, V[] _rest425) => {
MC[] _mc434 = _mc;
double mb_432 = 0;
V bo_433 = default;
InvokeC(F_395, "upd", ref _mc434[30], t_430, Lit(ref _sh[23], _ln[23], ((V)(0.72)), ((V)(600D))));
mb_432 = (System.Math.Abs(FdLibm.Sin((ToNum(t_430) * 5D))) * (LtN(t_430, 6D) ? 10D : 0D));
Call(pose_18, V.Undef, mo_398, Call(go_19, V.Undef, t_430, Arr(Arr(((V)(0D)), ((V)(150D)), ((V)((FY_33 - mb_432))), Lit(ref _sh[24], _ln[24], ((V)("still"))))), Lit(ref _sh[25], _ln[25], ((V)(FY_33)))));
InvokeC(ns_399, "forEach", ref _mc434[31], Fn((V _arrowThis443, int _argc435, V n_441, V i_442, V _a439, V _a440, V[] _rest436) => {
IC[] _ic449 = _ic;
double a_444 = 0;
V k_445 = default;
V s_446 = default;
a_444 = (7D + (ToNum(i_442) * 2.6));
k_445 = Arr(Arr(((V)(0D)), ((V)((40D - (ToNum(i_442) * 26D))))), Arr(((V)((a_444 - 1D))), ((V)(110D))), Arr(((V)((a_444 - 0.2))), ((V)(150D)), ((V)((FY_33 - 22D))), Lit(ref _sh[26], _ln[26], ((V)("hop")), ((V)(8D)))), Arr(((V)((a_444 + 0.9))), ((V)((280D - (ToNum(i_442) * 18D)))), ((V)(FY_33)), Lit(ref _sh[27], _ln[27], ((V)("hop")), ((V)(92D)))), Arr(((V)(25D)), ((V)((280D - (ToNum(i_442) * 18D))))));
s_446 = Call(go_19, V.Undef, t_430, k_445, Lit(ref _sh[28], _ln[28], ((V)(FY_33)), ((V)("front")), i_442));
if (Truthy(((s_446 is var _t447 && !Truthy(_t447) ? _t447 : (GtN(t_430, a_444) ? V.True : V.False)) is var _t448 && !Truthy(_t448) ? _t448 : (LtN(t_430, (a_444 + 0.9)) ? V.True : V.False)))) {
SetC(s_446, "r", ((V)(((ToNum(Call(P_11, V.Undef, t_430, ((V)(a_444)), ((V)((a_444 + 0.9))))) * 360D) % 360D))), ref _ic449[59]);
}
Call(pose_18, V.Undef, n_441, s_446);
return default;
}, 2, "", true));
bo_433 = InvokeC(ns_399, "some", ref _mc434[32], Fn((V _arrowThis458, int _argc450, V n_456, V i_457, V _a454, V _a455, V[] _rest451) => {
double a_459 = 0;
a_459 = (7D + (ToNum(i_457) * 2.6));
return ((GtN(t_430, (a_459 - 0.3)) && LtN(t_430, (a_459 + 0.1))) ? V.True : V.False);
return default;
}, 2, "", true));
if (Truthy(bo_433)) {
V m_460 = default;
m_460 = mo_398;
}
Call(pose_18, V.Undef, mo_398, Lit(ref _sh[29], _ln[29], ((V)(150D)), ((V)((FY_33 - mb_432))), ((V)("front")), ((V)((Truthy(bo_433) ? 1.15 : 1D))), ((V)((Truthy(bo_433) ? 0.82 : 1D)))));
if (GtN(t_430, 18.4)) {
Call(pose_18, V.Undef, mo_398, Call(go_19, V.Undef, t_430, Arr(Arr(((V)(18.4)), ((V)(150D))), Arr(((V)(19D)), ((V)(220D)), V.Null, Lit(ref _sh[30], _ln[30], ((V)("hop")), ((V)(30D)))), Arr(((V)(19.6)), ((V)(270D)), V.Null, Lit(ref _sh[31], _ln[31], ((V)("hop")), ((V)(30D)))), Arr(((V)(25D)), ((V)(270D)))), Lit(ref _sh[32], _ln[32], ((V)(FY_33)), ((V)("hop")), ((V)("front")))));
}
Call(lines_22, V.Undef, sp_396, t_430, Arr(Arr(((V)(1.2)), ((V)(3.8)), ((V)("The mushroom maze!")), ((V)("a"))), Arr(((V)(4D)), ((V)(6.6)), ((V)("Need a lift? Boing!")), ((V)("m"))), Arr(((V)(20D)), ((V)(23.4)), ((V)("Moss, come with us!")), ((V)("l")))), Lit(ref _sh[33], _ln[33], Arr(((V)(40D)), ((V)((FY_33 - 52D)))), Arr(((V)(150D)), ((V)((FY_33 - 56D)))), Arr(((V)(280D)), ((V)((FY_33 - 58D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[37], NewObj(5).Put("a", ((V)(115D))).Put("b", ((V)(140D))).Put("rgb", ((V)("120,130,220"))).Put("lit", Fn((V _arrowThis468, int _argc461, V t_467, V _a464, V _a465, V _a466, V[] _rest462) => {
return ((V)((0.25 + (ToNum(Call(lightning_25, V.Undef, t_467, Arr(((V)(3D)), ((V)(9.2)), ((V)(18D))))) * 0.8))));
}, 1, "lit", true)).Put("mk", Fn((V _self469, int _argc470, V L_476, V _a473, V _a474, V _a475, V[] _rest471) => {
MC[] _mc493 = _mc;
IC[] _ic482 = _ic;
V F_477 = default;
V rn_478 = default;
V sp_479 = default;
V sh_480 = default;
V ns_481 = default;
if (_self469.IsNullish) _self469 = GlobalV;
F_477 = Call(forest_35, V.Undef, L_476, ((V)(13D)));
rn_478 = Call(rain_24, V.Undef, L_476, ((V)(60D)), ((V)(4D)));
sp_479 = Call(bub_21, V.Undef, L_476);
SetC(GetC(GetC(F_477, "gr", ref _ic482[60]), "style", ref _ic482[61]), "background", ((V)("linear-gradient(#6a6a7a,#4a4a5a)")), ref _ic482[62]);
Call(D_10, V.Undef, GetC(F_477, "act", ref _ic482[63]), ((V)(JsStrBuf.Begin().S("left:0;top:").N((FY_33 + 8D)).S("px;width:320px;height:30px;background:linear-gradient(#3a3a4a,#20202c);").End())));
sh_480 = Call(actor_17, V.Undef, GetC(F_477, "act", ref _ic482[64]), ((V)("leo")), ((V)(150D)));
SetC(GetC(sh_480, "style", ref _ic482[65]), "zIndex", ((V)("1")), ref _ic482[66]);
ns_481 = InvokeC(Arr(((V)("lumi")), ((V)("acorn")), ((V)("fawn")), ((V)("teddy")), ((V)("moss"))), "map", ref _mc493[34], Fn((V _arrowThis491, int _argc483, V k_489, V i_490, V _a487, V _a488, V[] _rest484) => {
IC[] _ic492 = _ic;
return Call(actor_17, V.Undef, GetC(F_477, "act", ref _ic492[67]), k_489, ((V)((SEqN(i_490, 1D) ? (W_34 - 6D) : (W_34 - 2D)))));
}, 2, "", true));
return Fn((V _arrowThis501, int _argc494, V t_500, V _a497, V _a498, V _a499, V[] _rest495) => {
MC[] _mc505 = _mc;
V l_502 = default;
V sc_503 = default;
double cw_504 = 0;
l_502 = Call(lightning_25, V.Undef, t_500, Arr(((V)(3D)), ((V)(9.2)), ((V)(18D))));
InvokeC(F_477, "upd", ref _mc505[35], t_500, Lit(ref _sh[34], _ln[34], ((V)(1D)), ((V)((800D + (Min(ToNum(t_500), 7D) * 25D)))), l_502));
Call(rn_478, V.Undef, t_500);
Call(pose_18, V.Undef, sh_480, (GtN(t_500, 8.6) ? Lit(ref _sh[35], _ln[35], ((V)((220D + (FdLibm.Sin((ToNum(t_500) * 0.7)) * 6D)))), ((V)((FY_33 - 8D))), ((V)("front")), ((V)("brightness(0) blur(1px)")), ((V)((0.82 * ToNum(Call(P_11, V.Undef, t_500, ((V)(8.6)), ((V)(10D))))))), ((V)((1D + (0.06 * FdLibm.Sin((ToNum(t_500) * 1.3)))))), (false ? V.True : V.False)) : V.Null));
sc_503 = (GtN(t_500, 9.6) ? V.True : V.False);
cw_504 = (Truthy(sc_503) ? (FdLibm.Sin((ToNum(t_500) * 40D)) * 1.4) : 0D);
InvokeC(ns_481, "forEach", ref _mc505[36], Fn((V _arrowThis514, int _argc506, V n_512, V i_513, V _a510, V _a511, V[] _rest507) => {
IC[] _ic516 = _ic;
V s_515 = default;
s_515 = Call(go_19, V.Undef, t_500, Arr(Arr(((V)(0D)), ((V)(((-20D) - (ToNum(i_513) * 30D))))), Arr(((V)(7D)), ((V)((170D - (ToNum(i_513) * 30D)))))), Lit(ref _sh[36], _ln[36], ((V)(FY_33)), ((V)("right")), i_513));
if (Truthy(s_515)) {
OpSetC(s_515, "r", 0, ((V)((LtN(t_500, 7D) ? (-6D) : 0D))), ref _ic516[68]);
if (Truthy(sc_503)) {
SetC(s_515, "x", ((V)((((150D - (ToNum(i_513) * 28D)) - (ToNum(Call(P_11, V.Undef, t_500, ((V)(9.6)), ((V)(10.4)))) * 14D)) + cw_504))), ref _ic516[69]);
SetC(s_515, "v", ((V)("front")), ref _ic516[70]);
SetC(s_515, "sy", ((V)(0.92)), ref _ic516[71]);
SetC(s_515, "sx", ((V)(1.06)), ref _ic516[72]);
}
}
Call(pose_18, V.Undef, n_512, s_515);
return default;
}, 2, "", true));
Call(lines_22, V.Undef, sp_479, t_500, Arr(Arr(((V)(1D)), ((V)(4D)), ((V)("Hold on tight!")), ((V)("t"))), Arr(((V)(12.4)), ((V)(15.6)), ((V)("W-what IS that?!")), ((V)("a"))), Arr(((V)(19D)), ((V)(23D)), ((V)("ROAAAR!")), ((V)("x")))), Lit(ref _sh[37], _ln[37], Arr(((V)(80D)), ((V)((FY_33 - 58D)))), Arr(((V)(122D)), ((V)((FY_33 - 52D)))), Arr(((V)(220D)), ((V)(40D)))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[39], NewObj(5).Put("a", ((V)(140D))).Put("b", ((V)(150D))).Put("rgb", ((V)("255,220,150"))).Put("lit", Fn((V _arrowThis524, int _argc517, V t_523, V _a520, V _a521, V _a522, V[] _rest518) => {
return ((V)(0.45));
}, 1, "lit", true)).Put("mk", Fn((V _self525, int _argc526, V L_532, V _a529, V _a530, V _a531, V[] _rest527) => {
IC[] _ic539 = _ic;
V F_533 = default;
V le_534 = default;
V lu_535 = default;
V sp_536 = default;
V bug_537 = default;
V bg2_538 = default;
if (_self525.IsNullish) _self525 = GlobalV;
F_533 = Call(forest_35, V.Undef, L_532, ((V)(15D)));
le_534 = Call(actor_17, V.Undef, GetC(F_533, "act", ref _ic539[73]), ((V)("leo")), ((V)((W_34 + 4D))));
lu_535 = Call(actor_17, V.Undef, GetC(F_533, "act", ref _ic539[74]), ((V)("lumi")), ((V)(W_34)));
sp_536 = Call(bub_21, V.Undef, L_532);
bug_537 = Call(glow_26, V.Undef, GetC(F_533, "act", ref _ic539[75]), ((V)("rgba(255,240,120,0.95)")), ((V)(7D)), ((V)("z-index:9;")));
bg2_538 = Call(glow_26, V.Undef, GetC(F_533, "act", ref _ic539[76]), ((V)("rgba(255,240,120,0.4)")), ((V)(20D)), ((V)("z-index:8;")));
return Fn((V _arrowThis547, int _argc540, V t_546, V _a543, V _a544, V _a545, V[] _rest541) => {
MC[] _mc552 = _mc;
IC[] _ic553 = _ic;
V sm_548 = default;
V u_549 = default;
V bx_550 = default;
double by_551 = 0;
InvokeC(F_533, "upd", ref _mc552[38], t_546, Lit(ref _sh[38], _ln[38], ((V)(1D)), ((V)(980D))));
sm_548 = Call(P_11, V.Undef, t_546, ((V)(8.4)), ((V)(9D)));
Call(pose_18, V.Undef, le_534, Lit(ref _sh[39], _ln[39], ((V)((214D + (LtN(t_546, 7D) ? (FdLibm.Sin((ToNum(t_546) * 40D)) * 1.2) : 0D)))), ((V)((FY_33 - ((GtN(t_546, 8.4) && LtN(t_546, 9D)) ? (FdLibm.Sin((((ToNum(t_546) - 8.4) * System.Math.PI) / 0.6)) * 10D) : 0D)))), ((V)("front")), ((V)((LtN(t_546, 7D) ? 0.94 : 1D)))));
Call(pose_18, V.Undef, lu_535, Lit(ref _sh[40], _ln[40], ((V)(116D)), ((V)(FY_33)), ((V)("right"))));
u_549 = Call(P_11, V.Undef, t_546, ((V)(6D)), ((V)(8.2)), GetC(E_12, "io", ref _ic553[77]));
bx_550 = Call(lerp_31, V.Undef, ((V)(134D)), ((V)(204D)), u_549);
by_551 = ((ToNum(Call(lerp_31, V.Undef, ((V)((FY_33 - 30D))), ((V)((FY_33 - 34D))), u_549)) - (FdLibm.Sin((System.Math.PI * ToNum(u_549))) * 24D)) + (FdLibm.Sin((ToNum(t_546) * 6D)) * 2D));
Call(put_15, V.Undef, bug_537, bx_550, ((V)(by_551)), ((V)(1D)), ((V)(0D)), ((V)((GtN(t_546, 5.6) ? 1D : 0D))));
Call(put_15, V.Undef, bg2_538, bx_550, ((V)(by_551)), ((V)((1D + (0.2 * FdLibm.Sin((ToNum(t_546) * 7D)))))), ((V)(0D)), ((V)((GtN(t_546, 5.6) ? 1D : 0D))));
Call(lines_22, V.Undef, sp_536, t_546, Arr(Arr(((V)(0.4)), ((V)(5D)), ((V)("I only roar because... I\u2019m scared of the dark too.")), ((V)("L"))), Arr(((V)(5.4)), ((V)(8.2)), ((V)("Here, share my glow-bug!")), ((V)("l")))), Lit(ref _sh[41], _ln[41], Arr(((V)(214D)), ((V)((FY_33 - 60D)))), Arr(((V)(116D)), ((V)((FY_33 - 58D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[44], NewObj(5).Put("a", ((V)(150D))).Put("b", ((V)(170D))).Put("rgb", ((V)("255,230,150"))).Put("lit", Fn((V _arrowThis561, int _argc554, V t_560, V _a557, V _a558, V _a559, V[] _rest555) => {
return ((V)((GtN(t_560, 8.5) ? 1.2 : 0.5)));
}, 1, "lit", true)).Put("mk", Fn((V _self562, int _argc563, V L_569, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc590 = _mc;
IC[] _ic579 = _ic;
V F_570 = default;
V sp_571 = default;
V pool_572 = default;
V big_573 = default;
V ns_574 = default;
V lu_575 = default;
V au_576 = default;
V rings_577 = default;
V sp2_578 = default;
if (_self562.IsNullish) _self562 = GlobalV;
F_570 = Call(forest_35, V.Undef, L_569, ((V)(17D)));
sp_571 = Call(bub_21, V.Undef, L_569);
pool_572 = Call(D_10, V.Undef, GetC(F_570, "act", ref _ic579[78]), ((V)(JsStrBuf.Begin().S("left:110px;top:").N((FY_33 - 8D)).S("px;width:100px;height:22px;border-radius:50%;background:radial-gradient(ellipse at 50% 40%,#e8fbff,#8fe8ff 50%,#3a8ac0);box-shadow:0 0 20px 8px rgba(143,232,255,0.6);").End())));
big_573 = Call(glow_26, V.Undef, L_569, ((V)("rgba(255,240,170,0.9)")), ((V)(160D)), ((V)("z-index:20;mix-blend-mode:screen;")));
ns_574 = InvokeC(Arr(((V)("acorn")), ((V)("fawn")), ((V)("teddy")), ((V)("moss")), ((V)("leo"))), "map", ref _mc590[40], Fn((V _arrowThis588, int _argc580, V k_586, V i_587, V _a584, V _a585, V[] _rest581) => {
IC[] _ic589 = _ic;
return Call(actor_17, V.Undef, GetC(F_570, "act", ref _ic589[79]), k_586, ((V)((SEqN(i_587, 0D) ? (W_34 - 6D) : (W_34 - 2D)))));
}, 2, "", true));
lu_575 = Call(actor_17, V.Undef, GetC(F_570, "act", ref _ic579[80]), ((V)("lumi")), ((V)(W_34)));
au_576 = Call(aura_36, V.Undef, GetC(F_570, "act", ref _ic579[81]), ((V)("rgba(255,236,150,0.85)")), ((V)(50D)));
rings_577 = Call(parts_23, V.Undef, L_569, ((V)(3D)), ((V)("width:40px;height:40px;border-radius:50%;border:3px solid #fff6c8;box-sizing:border-box;z-index:21;")), V.Null, Fn((V _arrowThis599, int _argc591, V i_597, V t_598, V _a595, V _a596, V[] _rest592) => {
double d_600 = 0;
d_600 = ((ToNum(t_598) - 8.5) - (ToNum(i_597) * 0.25));
return (((d_600 > 0D) && (d_600 < 1.6)) ? Lit(ref _sh[42], _ln[42], ((V)(160D)), ((V)((FY_33 - 20D))), ((V)((1D + (d_600 * 6D)))), ((V)((1D - (d_600 / 1.6))))) : V.Null);
return default;
}, 2, "", true));
sp2_578 = Call(parts_23, V.Undef, L_569, ((V)(16D)), ((V)("width:4px;height:4px;border-radius:50%;background:#fff6a0;box-shadow:0 0 6px 2px #ffd860;z-index:22;")), V.Null, Fn((V _arrowThis609, int _argc601, V i_607, V t_608, V _a605, V _a606, V[] _rest602) => {
return (GtN(t_608, 8.6) ? Lit(ref _sh[43], _ln[43], ((V)((((ToNum(i_607) * 41D) + ((ToNum(t_608) * 8D) * ((ToNum(i_607) % 3D) + 1D))) % 330D))), ((V)((150D - (((((ToNum(t_608) - 8.6) * 18D) * (1D + (ToNum(i_607) % 4D))) + (ToNum(i_607) * 13D)) % 150D)))), ((V)(0.8))) : V.Null);
}, 2, "", true));
return Fn((V _arrowThis617, int _argc610, V t_616, V _a613, V _a614, V _a615, V[] _rest611) => {
MC[] _mc621 = _mc;
IC[] _ic620 = _ic;
V w_618 = default;
V ls_619 = default;
w_618 = Call(P_11, V.Undef, t_616, ((V)(8.5)), ((V)(12D)), GetC(E_12, "io", ref _ic620[82]));
InvokeC(F_570, "upd", ref _mc621[41], t_616, Lit(ref _sh[44], _ln[44], ((V)(1D)), ((V)(1200D)), w_618));
SetC(GetC(pool_572, "style", ref _ic620[83]), "filter", ((V)(JsStrBuf.Begin().S("brightness(").V(InvokeC(((V)((1D + (ToNum(w_618) * 0.6)))), "toFixed", ref _mc621[42], ((V)(2D)))).S(")").End())), ref _ic620[84]);
InvokeC(ns_574, "forEach", ref _mc621[43], Fn((V _arrowThis630, int _argc622, V n_628, V i_629, V _a626, V _a627, V[] _rest623) => {
return Call(pose_18, V.Undef, n_628, (GtN(t_616, 10D) ? Call(dance_20, V.Undef, t_616, GetK(Arr(((V)(44D)), ((V)(74D)), ((V)(246D)), ((V)(276D)), ((V)(216D))), i_629), ((V)(FY_33)), ((V)((NumTruthy((ToNum(i_629) % 2D)) ? "jump" : "bounce"))), ((V)(0.45)), ((V)((ToNum(i_629) * 0.2)))) : Call(go_19, V.Undef, t_616, Arr(Arr(((V)(0D)), ((V)(((-20D) - (ToNum(i_629) * 30D))))), Arr(((V)(4.5)), ((V)((ToNum(GetK(Arr(((V)(44D)), ((V)(74D)), ((V)(246D)), ((V)(276D)), ((V)(216D))), i_629)) - (GtN(i_629, 1D) ? 0D : 0D)))))), Lit(ref _sh[45], _ln[45], ((V)(FY_33)), i_629, ((V)("front"))))));
}, 2, "", true));
ls_619 = Call(go_19, V.Undef, t_616, Arr(Arr(((V)(0D)), ((V)((-60D)))), Arr(((V)(4.5)), ((V)(100D))), Arr(((V)(6D)), ((V)(100D))), Arr(((V)(7.4)), ((V)(128D))), Arr(((V)(10D)), ((V)(128D)))), Lit(ref _sh[46], _ln[46], ((V)(FY_33)), ((V)("right"))));
if (Truthy(((ls_619 is var _t631 && !Truthy(_t631) ? _t631 : (GtN(t_616, 7.4) ? V.True : V.False)) is var _t632 && !Truthy(_t632) ? _t632 : (LtN(t_616, 8.6) ? V.True : V.False)))) {
SetC(ls_619, "r", ((V)((16D * FdLibm.Sin((System.Math.PI * ToNum(Call(P_11, V.Undef, t_616, ((V)(7.4)), ((V)(8.6)), GetC(E_12, "lin", ref _ic620[85])))))))), ref _ic620[86]);
}
Call(pose_18, V.Undef, lu_575, ls_619);
if (Truthy(ls_619)) {
Call(put_15, V.Undef, au_576, GetC(ls_619, "x", ref _ic620[87]), ((V)((ToNum(GetC(ls_619, "y", ref _ic620[88])) - 26D))), ((V)(((1D + (ToNum(w_618) * 0.8)) + (0.06 * FdLibm.Sin((ToNum(t_616) * 5D)))))), ((V)(0D)), w_618);
}
Call(put_15, V.Undef, big_573, ((V)(160D)), ((V)((FY_33 - 20D))), ((V)((0.2 + (ToNum(w_618) * 1.6)))), ((V)(0D)), ((V)((Max(0D, (1D - (System.Math.Abs((ToNum(t_616) - 9.2)) / 3D))) * 0.9))));
Call(rings_577, V.Undef, t_616);
Call(sp2_578, V.Undef, t_616);
Call(lines_22, V.Undef, sp_571, t_616, Arr(Arr(((V)(1.5)), ((V)(4.5)), ((V)("The Glow Spring!")), ((V)("a"))), Arr(((V)(12D)), ((V)(16D)), ((V)("The whole forest is glowing!")), ((V)("l"))), Arr(((V)(16.4)), ((V)(19.6)), ((V)("Hooray!")), ((V)("T")))), Lit(ref _sh[47], _ln[47], Arr(((V)(44D)), ((V)((FY_33 - 52D)))), Arr(((V)(128D)), ((V)((FY_33 - 58D)))), Arr(((V)(246D)), ((V)((FY_33 - 58D))))));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
PushC(S_134, ref _mc180[50], NewObj(6).Put("a", ((V)(170D))).Put("b", ((V)(180D))).Put("rgb", ((V)("255,220,150"))).Put("lit", Fn((V _arrowThis640, int _argc633, V t_639, V _a636, V _a637, V _a638, V[] _rest634) => {
return ((V)(0.6));
}, 1, "lit", true)).Put("outF", (false ? V.True : V.False)).Put("mk", Fn((V _self641, int _argc642, V L_648, V _a645, V _a646, V _a647, V[] _rest643) => {
MC[] _mc663 = _mc;
IC[] _ic672 = _ic;
V F_649 = default;
V ns_650 = default;
V gl_651 = default;
V cr_652 = default;
V ff_653 = default;
if (_self641.IsNullish) _self641 = GlobalV;
F_649 = Call(forest_35, V.Undef, L_648, ((V)(19D)));
ns_650 = InvokeC(Arr(((V)("leo")), ((V)("moss")), ((V)("teddy")), ((V)("fawn")), ((V)("acorn")), ((V)("lumi"))), "map", ref _mc663[45], Fn((V _arrowThis661, int _argc654, V k_660, V _a657, V _a658, V _a659, V[] _rest655) => {
IC[] _ic662 = _ic;
return Call(actor_17, V.Undef, GetC(F_649, "act", ref _ic662[89]), k_660, ((V)((W_34 - 10D))));
}, 1, "", true));
gl_651 = InvokeC(ns_650, "map", ref _mc663[46], Fn((V _arrowThis670, int _argc664, V _a666, V _a667, V _a668, V _a669, V[] _rest665) => {
IC[] _ic671 = _ic;
return Call(aura_36, V.Undef, GetC(F_649, "act", ref _ic671[90]), ((V)("rgba(255,236,150,0.55)")), ((V)(22D)));
}, 0, "", true));
cr_652 = Call(D_10, V.Undef, L_648, ((V)("left:0;top:22px;width:320px;text-align:center;font-family:Georgia,serif;font-style:italic;color:#fffbe8;text-shadow:0 0 8px rgba(255,220,120,0.8);z-index:40;")), ((V)("<div style=\"font-size:22px;font-weight:700;\">The End</div><div style=\"font-size:8px;margin-top:5px;letter-spacing:1px;font-style:normal;\">STARRING LUMI \u00b7 ACORN \u00b7 FAWN \u00b7 TEDDY \u00b7 MOSS \u00b7 LEO</div>")));
ff_653 = Call(parts_23, V.Undef, GetC(F_649, "act", ref _ic672[91]), ((V)(10D)), ((V)("width:3px;height:3px;border-radius:50%;background:#fff6a0;box-shadow:0 0 5px 2px #ffe060;")), V.Null, Fn((V _arrowThis681, int _argc673, V i_679, V t_680, V _a677, V _a678, V[] _rest674) => {
return Lit(ref _sh[48], _ln[48], ((V)((((ToNum(i_679) * 37D) + (FdLibm.Sin(ToNum(Add(t_680, i_679))) * 12D)) % 320D))), ((V)(((40D + ((ToNum(i_679) % 4D) * 22D)) + (FdLibm.Cos(ToNum(Add(((V)((ToNum(t_680) * 1.2))), i_679))) * 8D)))), ((V)((0.4 + (0.6 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_680) * 2D))), i_679)))))))));
}, 2, "", true));
return Fn((V _arrowThis689, int _argc682, V t_688, V _a685, V _a686, V _a687, V[] _rest683) => {
MC[] _mc690 = _mc;
IC[] _ic691 = _ic;
InvokeC(F_649, "upd", ref _mc690[47], t_688, Lit(ref _sh[49], _ln[49], ((V)(1D)), ((V)((1400D + (ToNum(t_688) * 30D)))), ((V)(0.25))));
Call(ff_653, V.Undef, t_688);
SetC(GetC(cr_652, "style", ref _ic691[92]), "opacity", InvokeC(Call(P_11, V.Undef, t_688, ((V)(2D)), ((V)(3.5))), "toFixed", ref _mc690[48], ((V)(3D))), ref _ic691[93]);
InvokeC(ns_650, "forEach", ref _mc690[49], Fn((V _arrowThis700, int _argc692, V n_698, V i_699, V _a696, V _a697, V[] _rest693) => {
IC[] _ic702 = _ic;
V s_701 = default;
s_701 = Call(go_19, V.Undef, t_688, Arr(Arr(((V)(0D)), ((V)(((-20D) - (ToNum(i_699) * 34D))))), Arr(((V)(10D)), ((V)((300D - (ToNum(i_699) * 34D)))))), Lit(ref _sh[50], _ln[50], ((V)(FY_33)), i_699));
SetC(s_701, "f", ((V)("brightness(0.4) saturate(0.7)")), ref _ic702[94]);
Call(pose_18, V.Undef, n_698, s_701);
Call(put_15, V.Undef, GetK(gl_651, i_699), GetC(s_701, "x", ref _ic702[95]), ((V)((ToNum(GetC(s_701, "y", ref _ic702[96])) - 20D))), ((V)(1D)), ((V)(0D)), ((V)(1D)));
return default;
}, 2, "", true));
return default;
}, 1, "", true);
return default;
}, 1, "mk", false)).V);
return Call(film_27, V.Undef, S_134, Lit(ref _sh[51], _ln[51], ((V)("200,210,255"))));
return default;
}, 0, "mk", false);
score_39 = Fn((V _self703, int _argc704, V Q_710, V _a707, V _a708, V _a709, V[] _rest705) => {
MC[] _mc788 = _mc;
IC[] _ic789 = _ic;
V I_711 = default;
V TH_712 = default;
V TH2_713 = default;
V theme_714 = default;
V chords_715 = default;
V DM_716 = default;
V march_717 = default;
if (_self703.IsNullish) _self703 = GlobalV;
I_711 = Call(snd_28, V.Undef, Q_710);
TH_712 = Arr(Arr(((V)(0D)), ((V)(74D)), ((V)(1D))), Arr(((V)(1D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(78D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(81D)), ((V)(1.5))), Arr(((V)(3.5)), ((V)(79D)), ((V)(0.5))), Arr(((V)(4D)), ((V)(78D)), ((V)(1D))), Arr(((V)(5D)), ((V)(76D)), ((V)(1D))), Arr(((V)(6D)), ((V)(74D)), ((V)(2D))));
TH2_713 = Arr(Arr(((V)(0D)), ((V)(71D)), ((V)(1D))), Arr(((V)(1D)), ((V)(74D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(76D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(78D)), ((V)(1.5))), Arr(((V)(3.5)), ((V)(76D)), ((V)(0.5))), Arr(((V)(4D)), ((V)(74D)), ((V)(1D))), Arr(((V)(5D)), ((V)(73D)), ((V)(1D))), Arr(((V)(6D)), ((V)(74D)), ((V)(2D))));
theme_714 = Fn((V _arrowThis733, int _argc718, V t0_724, V B_725, V _a722, V _a723, V[] _rest719) => {
MC[] _mc748 = _mc;
IC[] _ic727 = _ic;
V f_728 = default;
V v_730 = default;
V tr_732 = default;
{ V _t726 = _a722; if (_t726.IsUndef) _t726 = GetC(I_711, "str", ref _ic727[97]);
f_728 = _t726; }
{ V _t729 = _a723; if (_t729.IsUndef) _t729 = ((V)(0.05));
v_730 = _t729; }
{ V _t731 = (_argc718 > 4 ? _rest719[0] : V.Undef); if (_t731.IsUndef) _t731 = ((V)(0D));
tr_732 = _t731; }
InvokeC(TH_712, "forEach", ref _mc748[51], Fn((V _arrowThis747, int _argc734, V _a736, V _a737, V _a738, V _a739, V[] _rest735) => {
V o_742 = default;
V m_744 = default;
V d_746 = default;
{ V _t740 = ListOf(_a736);
{ V _t741 = GetIdx(_t740, 0D);
o_742 = _t741; }
{ V _t743 = GetIdx(_t740, 1D);
m_744 = _t743; }
{ V _t745 = GetIdx(_t740, 2D);
d_746 = _t745; }
}
return Call(f_728, V.Undef, Add(t0_724, ((V)((ToNum(o_742) * ToNum(B_725))))), Add(m_744, tr_732), ((V)(((ToNum(d_746) * ToNum(B_725)) * 1.05))), v_730);
}, 1, "", true));
InvokeC(TH2_713, "forEach", ref _mc748[52], Fn((V _arrowThis762, int _argc749, V _a751, V _a752, V _a753, V _a754, V[] _rest750) => {
V o_757 = default;
V m_759 = default;
V d_761 = default;
{ V _t755 = ListOf(_a751);
{ V _t756 = GetIdx(_t755, 0D);
o_757 = _t756; }
{ V _t758 = GetIdx(_t755, 1D);
m_759 = _t758; }
{ V _t760 = GetIdx(_t755, 2D);
d_761 = _t760; }
}
return Call(f_728, V.Undef, Add(t0_724, ((V)((ToNum(Add(((V)(8D)), o_757)) * ToNum(B_725))))), Add(m_759, tr_732), ((V)(((ToNum(d_761) * ToNum(B_725)) * 1.05))), v_730);
}, 1, "", true));
return default;
}, 5, "", true);
chords_715 = Fn((V _arrowThis775, int _argc763, V t0_769, V B_770, V n_771, V P0_772, V[] _rest764) => {
V v_774 = default;
{ V _t773 = (_argc763 > 4 ? _rest764[0] : V.Undef); if (_t773.IsUndef) _t773 = ((V)(0.02));
v_774 = _t773; }
{
double k_776 = 0;
k_776 = 0D;
while (true) {
if (!(Lt(((V)(k_776)), n_771))) break;
Invoke(I_711, "pad", Add(t0_769, ((V)(((k_776 * 4D) * ToNum(B_770))))), GetIdx(P0_772, (k_776 % ToNum(GetLen(P0_772)))), ((V)(((4D * ToNum(B_770)) * 1.02))), v_774, ((V)("sawtooth")), ((V)(1100D)));
k_776++;
}
}
return default;
}, 5, "", true);
DM_716 = Arr(Arr(((V)(50D)), ((V)(54D)), ((V)(57D)), ((V)(62D))), Arr(((V)(47D)), ((V)(54D)), ((V)(59D)), ((V)(62D))), Arr(((V)(43D)), ((V)(50D)), ((V)(55D)), ((V)(59D))), Arr(((V)(45D)), ((V)(52D)), ((V)(57D)), ((V)(61D))));
Call(chords_715, V.Undef, ((V)(0D)), ((V)(0.75)), ((V)(4D)), DM_716, ((V)(0.018)));
InvokeC(Arr(((V)(86D)), ((V)(81D)), ((V)(78D)), ((V)(74D)), ((V)(78D)), ((V)(81D))), "forEach", ref _mc788[54], Fn((V _arrowThis786, int _argc778, V m_784, V k_785, V _a782, V _a783, V[] _rest779) => {
MC[] _mc787 = _mc;
return InvokeC(I_711, "bell", ref _mc787[53], ((V)((1D + (ToNum(k_785) * 0.6)))), m_784, ((V)(1.2)), ((V)(0.035)));
}, 2, "", true));
Call(theme_714, V.Undef, ((V)(4.5)), ((V)(0.4)), GetC(I_711, "str", ref _ic789[98]), ((V)(0.035)));
Invoke(I_711, "pad", ((V)(11D)), Arr(((V)(50D)), ((V)(53D)), ((V)(57D))), ((V)(3D)), ((V)(0.02)), ((V)("triangle")), ((V)(900D)));
InvokeC(I_711, "tone", ref _mc788[55], ((V)(12.4)), ((V)(880D)), ((V)(0.6)), Lit(ref _sh[52], _ln[52], ((V)(220D)), ((V)(0.6)), ((V)(0.04)), ((V)("triangle"))));
Invoke(I_711, "pad", ((V)(13.2)), Arr(((V)(46D)), ((V)(50D)), ((V)(53D))), ((V)(6.5)), ((V)(0.022)), ((V)("sawtooth")), ((V)(700D)));
InvokeC(Arr(((V)(69D)), ((V)(67D)), ((V)(65D)), ((V)(62D))), "forEach", ref _mc788[57], Fn((V _arrowThis798, int _argc790, V m_796, V k_797, V _a794, V _a795, V[] _rest791) => {
MC[] _mc799 = _mc;
return InvokeC(I_711, "voice", ref _mc799[56], ((V)((15D + (ToNum(k_797) * 1.1)))), m_796, ((V)(1.1)), ((V)(0.05)));
}, 2, "", true));
InvokeC(I_711, "pad", ref _mc788[58], ((V)(20D)), Arr(((V)(50D)), ((V)(55D)), ((V)(59D))), ((V)(5D)), ((V)(0.018)));
InvokeC(I_711, "tone", ref _mc788[59], ((V)(25D)), ((V)(300D)), ((V)(1D)), Lit(ref _sh[53], _ln[53], ((V)(900D)), ((V)(0.9)), ((V)("triangle")), ((V)(0.02))));
InvokeC(I_711, "noise", ref _mc788[60], ((V)(25D)), ((V)(1D)), Lit(ref _sh[54], _ln[54], ((V)("bandpass")), ((V)(1500D)), ((V)(0.03))));
march_717 = Fn((V _arrowThis811, int _argc800, V t0_806, V t1_807, V B_808, V _a805, V[] _rest801) => {
MC[] _mc830 = _mc;
V tr_810 = default;
{ V _t809 = _a805; if (_t809.IsUndef) _t809 = ((V)(0D));
tr_810 = _t809; }
return InvokeC(I_711, "beat", ref _mc830[66], t0_806, t1_807, B_808, Fn((V _arrowThis820, int _argc812, V t_818, V i_819, V _a816, V _a817, V[] _rest813) => {
MC[] _mc821 = _mc;
InvokeC(I_711, "pluck", ref _mc821[61], t_818, Add(((V)((ToNum(GetIdx(Arr(((V)(50D)), ((V)(57D)), ((V)(54D)), ((V)(57D))), (ToNum(i_819) % 4D))) - 12D))), tr_810), ((V)(0.2)), ((V)(0.08)));
if (((ToNum(i_819) % 4D) == 0D)) {
InvokeC(I_711, "timp", ref _mc821[62], t_818, ((V)(0.12)));
}
if (NumTruthy((ToNum(i_819) % 2D))) {
InvokeC(I_711, "hat", ref _mc821[63], t_818, ((V)(0.02)));
}
if (((ToNum(i_819) % 16D) == 0D)) {
InvokeC(I_711, "pad", ref _mc821[65], t_818, InvokeC(GetIdx(DM_716, ((ToNum(i_819) / 16D) % 4D)), "map", ref _mc821[64], Fn((V _arrowThis829, int _argc822, V m_828, V _a825, V _a826, V _a827, V[] _rest823) => {
return Add(m_828, tr_810);
}, 1, "", true)), ((V)((16D * ToNum(B_808)))), ((V)(0.014)));
}
return default;
}, 2, "", true));
}, 4, "", true);
Call(march_717, V.Undef, ((V)(28D)), ((V)(40D)), ((V)(0.375)));
Call(theme_714, V.Undef, ((V)(32D)), ((V)(0.375)), GetC(I_711, "brass", ref _ic789[99]), ((V)(0.035)));
InvokeC(I_711, "beat", ref _mc788[68], ((V)(40D)), ((V)(49.6)), ((V)(0.1875)), Fn((V _arrowThis839, int _argc831, V t_837, V i_838, V _a835, V _a836, V[] _rest832) => {
MC[] _mc840 = _mc;
return InvokeC(I_711, "pluck", ref _mc840[67], t_837, GetIdx(Arr(((V)(62D)), ((V)(66D)), ((V)(69D)), ((V)(74D)), ((V)(69D)), ((V)(66D))), (ToNum(i_838) % 6D)), ((V)(0.15)), ((V)(0.04)));
}, 2, "", true));
InvokeC(I_711, "noise", ref _mc788[69], ((V)(40D)), ((V)(25D)), Lit(ref _sh[55], _ln[55], ((V)("bandpass")), ((V)(900D)), ((V)(0.5)), ((V)(0.02)), ((V)(2D)), ((V)(1D))));
InvokeC(Arr(((V)(44.6)), ((V)(45.2)), ((V)(45.8)), ((V)(46.4)), ((V)(47D)), ((V)(47.6)), ((V)(48.2))), "forEach", ref _mc788[71], Fn((V _arrowThis848, int _argc841, V t_847, V _a844, V _a845, V _a846, V[] _rest842) => {
MC[] _mc849 = _mc;
return InvokeC(I_711, "boing", ref _mc849[70], t_847, ((V)(0.04)));
}, 1, "", true));
InvokeC(I_711, "beat", ref _mc788[73], ((V)(49.6)), ((V)(52.6)), ((V)(0.07)), Fn((V _arrowThis858, int _argc850, V t_856, V i_857, V _a854, V _a855, V[] _rest851) => {
MC[] _mc859 = _mc;
return InvokeC(I_711, "str", ref _mc859[72], t_856, ((V)((74D + (ToNum(i_857) % 2D)))), ((V)(0.08)), ((V)(0.025)));
}, 2, "", true));
InvokeC(I_711, "splash", ref _mc788[74], ((V)(50.4)));
InvokeC(I_711, "brass", ref _mc788[75], ((V)(52.6)), ((V)(62D)), ((V)(0.4)), ((V)(0.05)));
InvokeC(I_711, "brass", ref _mc788[76], ((V)(52.6)), ((V)(66D)), ((V)(0.4)), ((V)(0.05)));
InvokeC(I_711, "brass", ref _mc788[77], ((V)(53D)), ((V)(69D)), ((V)(1.6)), ((V)(0.05)));
InvokeC(I_711, "crash", ref _mc788[78], ((V)(53D)), ((V)(0.08)));
Call(theme_714, V.Undef, ((V)(54D)), ((V)(0.42)), GetC(I_711, "str", ref _ic789[100]), ((V)(0.04)));
InvokeC(I_711, "beat", ref _mc788[80], ((V)(65D)), ((V)(72D)), ((V)(0.5)), Fn((V _arrowThis868, int _argc860, V t_866, V i_867, V _a864, V _a865, V[] _rest861) => {
MC[] _mc869 = _mc;
return InvokeC(I_711, "tone", ref _mc869[79], t_866, GetIdx(Arr(((V)(110D)), ((V)(130.8)), ((V)(146.8)), ((V)(130.8))), (ToNum(i_867) % 4D)), ((V)(0.3)), Lit(ref _sh[56], _ln[56], ((V)("square")), ((V)(700D)), ((V)(0.05))));
}, 2, "", true));
InvokeC(I_711, "bee", ref _mc788[81], ((V)(65D)), ((V)(25D)), ((V)(0.018)));
InvokeC(Arr(((V)(72D)), ((V)(74.6)), ((V)(77.2))), "forEach", ref _mc788[85], Fn((V _arrowThis877, int _argc870, V t_876, V _a873, V _a874, V _a875, V[] _rest871) => {
MC[] _mc878 = _mc;
InvokeC(I_711, "timp", ref _mc878[82], t_876, ((V)(0.35)));
InvokeC(I_711, "str", ref _mc878[83], t_876, ((V)(50D)), ((V)(1.2)), ((V)(0.05)));
InvokeC(I_711, "str", ref _mc878[84], Add(t_876, ((V)(0.6))), ((V)(57D)), ((V)(0.8)), ((V)(0.04)));
return default;
}, 1, "", true));
InvokeC(I_711, "boing", ref _mc788[86], ((V)(80D)), ((V)(0.12)));
InvokeC(I_711, "pop", ref _mc788[87], ((V)(80.2)), ((V)(0.15)));
InvokeC(I_711, "crash", ref _mc788[88], ((V)(80.3)), ((V)(0.08)));
Call(march_717, V.Undef, ((V)(82D)), ((V)(90D)), ((V)(0.375)), ((V)(2D)));
InvokeC(I_711, "beat", ref _mc788[91], ((V)(90D)), ((V)(115D)), ((V)(0.375)), Fn((V _arrowThis887, int _argc879, V t_885, V i_886, V _a883, V _a884, V[] _rest880) => {
MC[] _mc888 = _mc;
InvokeC(I_711, "pluck", ref _mc888[89], t_885, GetIdx(Arr(((V)(55D)), ((V)(59D)), ((V)(62D)), ((V)(67D))), (ToNum(i_886) % 4D)), ((V)(0.15)), ((V)(0.06)));
if (((ToNum(i_886) % 2D) == 0D)) {
InvokeC(I_711, "hat", ref _mc888[90], t_885, ((V)(0.02)));
}
return default;
}, 2, "", true));
InvokeC(Arr(((V)(96D)), ((V)(98.6)), ((V)(101.2)), ((V)(103.8))), "forEach", ref _mc788[94], Fn((V _arrowThis896, int _argc889, V t_895, V _a892, V _a893, V _a894, V[] _rest890) => {
MC[] _mc897 = _mc;
InvokeC(I_711, "boing", ref _mc897[92], t_895, ((V)(0.12)));
InvokeC(I_711, "whoosh", ref _mc897[93], t_895, ((V)(0.5)), ((V)(0.05)));
return default;
}, 1, "", true));
InvokeC(I_711, "crash", ref _mc788[95], ((V)(108.5)), ((V)(0.08)));
Call(theme_714, V.Undef, ((V)(108.5)), ((V)(0.4)), GetC(I_711, "brass", ref _ic789[101]), ((V)(0.035)), ((V)(5D)));
InvokeC(I_711, "rumble", ref _mc788[96], ((V)(115D)), ((V)(25D)), ((V)(0.06)));
InvokeC(I_711, "thunder", ref _mc788[97], ((V)(118D)));
InvokeC(I_711, "thunder", ref _mc788[98], ((V)(124.2)), ((V)(0.4)));
InvokeC(I_711, "thunder", ref _mc788[99], ((V)(133D)), ((V)(0.4)));
InvokeC(I_711, "beat", ref _mc788[102], ((V)(115D)), ((V)(140D)), ((V)(0.75)), Fn((V _arrowThis906, int _argc898, V t_904, V i_905, V _a902, V _a903, V[] _rest899) => {
MC[] _mc907 = _mc;
InvokeC(I_711, "str", ref _mc907[100], t_904, GetIdx(Arr(((V)(38D)), ((V)(38D)), ((V)(39D)), ((V)(38D))), (ToNum(i_905) % 4D)), ((V)(0.7)), ((V)(0.035)));
if (((ToNum(i_905) % 4D) == 3D)) {
InvokeC(I_711, "timp", ref _mc907[101], t_904, ((V)(0.18)));
}
return default;
}, 2, "", true));
InvokeC(I_711, "tone", ref _mc788[103], ((V)(123.6)), ((V)(90D)), ((V)(2.4)), Lit(ref _sh[57], _ln[57], ((V)(60D)), ((V)(2D)), ((V)("sawtooth")), ((V)(500D)), ((V)(0.16)), ((V)(0.1))));
InvokeC(I_711, "noise", ref _mc788[104], ((V)(123.6)), ((V)(2.2)), Lit(ref _sh[58], _ln[58], ((V)("lowpass")), ((V)(700D)), ((V)(200D)), ((V)(0.18)), ((V)(0.1))));
InvokeC(I_711, "tone", ref _mc788[105], ((V)(134D)), ((V)(110D)), ((V)(1.8)), Lit(ref _sh[59], _ln[59], ((V)(70D)), ((V)(1.6)), ((V)("sawtooth")), ((V)(600D)), ((V)(0.12)), ((V)(0.1))));
Invoke(I_711, "pad", ((V)(140D)), Arr(((V)(50D)), ((V)(54D)), ((V)(57D)), ((V)(62D))), ((V)(10D)), ((V)(0.02)), ((V)("triangle")), ((V)(1400D)));
Call(theme_714, V.Undef, ((V)(141D)), ((V)(0.5)), GetC(I_711, "piano", ref _ic789[102]), ((V)(0.05)));
InvokeC(I_711, "sparkle", ref _mc788[106], ((V)(146D)), ((V)(86D)));
InvokeC(I_711, "beat", ref _mc788[108], ((V)(150D)), ((V)(158.5)), ((V)(0.25)), Fn((V _arrowThis916, int _argc908, V t_914, V i_915, V _a912, V _a913, V[] _rest909) => {
MC[] _mc917 = _mc;
return InvokeC(I_711, "str", ref _mc917[107], t_914, ((V)((50D + System.Math.Floor((ToNum(i_915) / 4D))))), ((V)(0.24)), ((V)((0.02 + (ToNum(i_915) * 0.0008)))));
}, 2, "", true));
InvokeC(I_711, "timp", ref _mc788[109], ((V)(157.8)), ((V)(0.4)));
InvokeC(I_711, "timp", ref _mc788[110], ((V)(158.1)), ((V)(0.45)));
InvokeC(I_711, "crash", ref _mc788[111], ((V)(158.5)), ((V)(0.15)));
InvokeC(I_711, "boom", ref _mc788[112], ((V)(158.5)), ((V)(0.25)));
Call(chords_715, V.Undef, ((V)(158.5)), ((V)(0.5)), ((V)(5D)), DM_716, ((V)(0.03)));
Call(theme_714, V.Undef, ((V)(158.5)), ((V)(0.5)), GetC(I_711, "brass", ref _ic789[103]), ((V)(0.05)));
Call(theme_714, V.Undef, ((V)(158.5)), ((V)(0.5)), GetC(I_711, "str", ref _ic789[104]), ((V)(0.04)), ((V)(12D)));
InvokeC(Arr(((V)(74D)), ((V)(78D)), ((V)(81D)), ((V)(86D)), ((V)(90D))), "forEach", ref _mc788[114], Fn((V _arrowThis926, int _argc918, V m_924, V k_925, V _a922, V _a923, V[] _rest919) => {
MC[] _mc927 = _mc;
return InvokeC(I_711, "bell", ref _mc927[113], ((V)((158.6 + (ToNum(k_925) * 0.08)))), m_924, ((V)(1.4)), ((V)(0.05)));
}, 2, "", true));
InvokeC(Arr(((V)(62D)), ((V)(66D)), ((V)(69D))), "forEach", ref _mc788[116], Fn((V _arrowThis935, int _argc928, V m_934, V _a931, V _a932, V _a933, V[] _rest929) => {
MC[] _mc936 = _mc;
return InvokeC(I_711, "voice", ref _mc936[115], ((V)(158.5)), m_934, ((V)(8D)), ((V)(0.025)));
}, 1, "", true));
Call(theme_714, V.Undef, ((V)(170D)), ((V)(0.55)), GetC(I_711, "piano", ref _ic789[105]), ((V)(0.05)));
Call(chords_715, V.Undef, ((V)(170D)), ((V)(0.55)), ((V)(4D)), DM_716, ((V)(0.014)));
InvokeC(I_711, "bell", ref _mc788[117], ((V)(179D)), ((V)(86D)), ((V)(1.2)), ((V)(0.04)));
return default;
}, 1, "score", false);
SM_8 = GetC(GV("window", ref _ic937[106]), "SquadMovies", ref _ic937[107]);
K_9 = GetC(GV("window", ref _ic937[108]), "MK", ref _ic937[109]);
if (((!(Truthy(SM_8)) || !(Truthy(K_9))) || !(Truthy(GetC(SM_8, "def", ref _ic937[110]))))) {
return default;
}
{ V _t938 = K_9;
if (_t938.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t938));
{ V _t939 = Get(_t938, "D");
D_10 = _t939; }
{ V _t940 = Get(_t938, "P");
P_11 = _t940; }
{ V _t941 = Get(_t938, "E");
E_12 = _t941; }
{ V _t942 = Get(_t938, "kf");
kf_13 = _t942; }
{ V _t943 = Get(_t938, "win");
win_14 = _t943; }
{ V _t944 = Get(_t938, "put");
put_15 = _t944; }
{ V _t945 = Get(_t938, "show");
show_16 = _t945; }
{ V _t946 = Get(_t938, "actor");
actor_17 = _t946; }
{ V _t947 = Get(_t938, "pose");
pose_18 = _t947; }
{ V _t948 = Get(_t938, "go");
go_19 = _t948; }
{ V _t949 = Get(_t938, "dance");
dance_20 = _t949; }
{ V _t950 = Get(_t938, "bub");
bub_21 = _t950; }
{ V _t951 = Get(_t938, "lines");
lines_22 = _t951; }
{ V _t952 = Get(_t938, "parts");
parts_23 = _t952; }
{ V _t953 = Get(_t938, "rain");
rain_24 = _t953; }
{ V _t954 = Get(_t938, "lightning");
lightning_25 = _t954; }
{ V _t955 = Get(_t938, "glow");
glow_26 = _t955; }
{ V _t956 = Get(_t938, "film");
film_27 = _t956; }
{ V _t957 = Get(_t938, "snd");
snd_28 = _t957; }
{ V _t958 = Get(_t938, "rnd");
rnd_29 = _t958; }
{ V _t959 = Get(_t938, "cl");
cl_30 = _t959; }
{ V _t960 = Get(_t938, "lerp");
lerp_31 = _t960; }
{ V _t961 = Get(_t938, "stars");
stars_32 = _t961; } }
FY_33 = 152D;
W_34 = 54D;
aura_36 = Fn((V _arrowThis973, int _argc962, V p_968, V _a965, V _a966, V _a967, V[] _rest963) => {
V c_970 = default;
V r_972 = default;
{ V _t969 = _a965; if (_t969.IsUndef) _t969 = ((V)("rgba(255,236,150,0.75)"));
c_970 = _t969; }
{ V _t971 = _a966; if (_t971.IsUndef) _t971 = ((V)(46D));
r_972 = _t971; }
return Call(glow_26, V.Undef, p_968, c_970, r_972, ((V)("z-index:3;mix-blend-mode:screen;")));
}, 3, "", true);
walkers_37 = Fn((V _arrowThis987, int _argc974, V t_980, V keys_981, V ns_982, V _a979, V[] _rest975) => {
MC[] _mc1006 = _mc;
V gap_984 = default;
V o_986 = default;
{ V _t983 = _a979; if (_t983.IsUndef) _t983 = ((V)(34D));
gap_984 = _t983; }
{ V _t985 = (_argc974 > 4 ? _rest975[0] : V.Undef); if (_t985.IsUndef) _t985 = NewObj(0).V;
o_986 = _t985; }
return InvokeC(ns_982, "map", ref _mc1006[119], Fn((V _arrowThis996, int _argc988, V n_994, V i_995, V _a992, V _a993, V[] _rest989) => {
MC[] _mc1005 = _mc;
return Call(pose_18, V.Undef, n_994, Call(go_19, V.Undef, ((V)((ToNum(t_980) - (ToNum(i_995) * 0.12)))), InvokeC(keys_981, "map", ref _mc1005[118], Fn((V _arrowThis1004, int _argc997, V k_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
return Arr(GetI(k_1003, 0), ((V)((ToNum(GetI(k_1003, 1)) - (ToNum(i_995) * ToNum(gap_984))))), GetI(k_1003, 2), GetI(k_1003, 3));
}, 1, "", true)), Object_assign(Lit(ref _sh[60], _ln[60], ((V)(FY_33)), ((V)((ToNum(i_995) * 1.3)))), o_986)));
}, 2, "", true));
}, 5, "", true);
InvokeC(SM_8, "def", ref _mc1017[120], ((V)("lantern")), Lit(ref _sh[62], _ln[62], mk_38, score_39, Fn((V _arrowThis1014, int _argc1007, V t_1013, V _a1010, V _a1011, V _a1012, V[] _rest1008) => {
V on_1015 = default;
double x_1016 = 0;
on_1015 = ((((GeN(t_1013, 28D) && LtN(t_1013, 40D)) || (GeN(t_1013, 82D) && LtN(t_1013, 115D))) || (GeN(t_1013, 160D) && LtN(t_1013, 170D))) ? V.True : V.False);
if (!(Truthy(on_1015))) {
return V.Null;
}
x_1016 = (ToNum(t_1013) / 0.375);
return Lit(ref _sh[61], _ln[61], ((V)(System.Math.Floor(x_1016))), ((V)((x_1016 - System.Math.Floor(x_1016)))), ((V)(0.6)));
return default;
}, 1, "beat", true), Arr(Arr(((V)(13.3)), ((V)("gasp"))), Arr(((V)(33D)), ((V)("cheer"))), Arr(((V)(50.2)), ((V)("gasp"))), Arr(((V)(53D)), ((V)("cheer"))), Arr(((V)(80.3)), ((V)("laugh"))), Arr(((V)(96.2)), ((V)("laugh"))), Arr(((V)(108.5)), ((V)("cheer"))), Arr(((V)(119D)), ((V)("doze"))), Arr(((V)(125D)), ((V)("hide"))), Arr(((V)(133.2)), ((V)("hide"))), Arr(((V)(146.5)), ((V)("cheer"))), Arr(((V)(158.3)), ((V)("wake"))), Arr(((V)(159D)), ((V)("cheer"))), Arr(((V)(164D)), ((V)("cheer"))))));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
