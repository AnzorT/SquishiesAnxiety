// reno-plus4.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus4_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(119);
_mc = NewMC(51);
_sh = new Shape[78];
_ln = new string[][] {
new string[] { "d", "c", "p", "s" },
new string[] { "s", "T" },
new string[] { "s", "clip" },
new string[] { "vb", "body" },
new string[] { "d", "c", "p", "s" },
new string[] { "d", "c", "p", "s" },
new string[] { "d", "c", "p", "s" },
new string[] { "env", "F", "cols", "rows", "dt" },
new string[] { "vb", "body" },
new string[] { "foil", "mirror" },
new string[] { "w", "d", "round" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "shine" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "noOut" },
new string[] { "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "d", "c", "p", "s" },
new string[] { "d", "c", "p", "s" },
new string[] { "d", "c", "p", "s" },
new string[] { "d", "c", "p", "s" },
new string[] { "F", "cols", "rows", "dt", "base", "env" },
new string[] { "n", "c0", "sp", "L", "sw", "dur", "ci", "ph", "blink", "bd" },
new string[] { "n", "c0", "sp", "L", "sw", "dur", "ci", "ph", "blink", "bd" },
new string[] { "n", "c0", "sp", "L", "sw", "dur", "ci", "ph", "blink", "bd" },
new string[] { "n", "c0", "sp", "L", "sw", "dur", "ci", "ph", "blink", "bd" },
new string[] { "n", "c0", "sp", "L", "ci", "ph" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "k", "sy" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "n", "shine" },
new string[] { "n" },
new string[] { "k" },
new string[] { "n", "amp", "strike", "sd", "w" },
new string[] { "n", "amp", "strike", "sd", "b", "w" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "noOut" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "w", "d", "mount", "build", "fx" },
new string[] { "w", "d" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "c0", "sp", "L", "sw", "dur", "ph", "cols", "cd", "blink", "bd" },
new string[] { "defs", "under", "front", "bb" },
new string[] { "s4", "live", "note" },
new string[] { "s4", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "CLB-006", "CLB-026", "CLB-066", "CLB-086", "CLB-101", "CLB-104" }
};
Call(Named(boot_276 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic271 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V box_11 = default;
V cyl_12 = default;
V ball_13 = default;
V slab_14 = default;
V slabX_15 = default;
V arcW_16 = default;
V disc_17 = default;
V mix_18 = default;
V f1_19 = default;
V rep_20 = default;
V rng_21 = default;
V n4_22 = default;
V P2_23 = default;
V plane_24 = default;
V planeH_25 = default;
V an_26 = default;
V atS_27 = default;
V BLUR_28 = default;
V bbOf_29 = default;
V mt_30 = default;
V cer_31 = default;
V pt_32 = default;
V N_33 = default;
V em_34 = default;
V NE_35 = default;
double PI_36 = 0;
V CH_37 = default;
V WH_38 = default;
V SA_39 = default;
V MODES_40 = default;
V B_41 = default;
V anD_42 = default;
V anK_43 = default;
V nrm_44 = default;
V cyc_45 = default;
double UID_46 = 0;
V mball_47 = default;
V specks_48 = default;
V foilBall_49 = default;
V foilLight_50 = default;
V mirrorLight_51 = default;
V SURF4_52 = default;
V RGB_53 = default;
V fan_54 = default;
V jag_55 = default;
V bolt_56 = default;
V draw3_57 = default;
V edit3_58 = default;
if (_self1.IsNullish) _self1 = GlobalV;
mball_47 = Fn((V _self59, int _argc60, V cx_66, V cy_67, V R_68, V o_69, V[] _rest61) => {
MC[] _mc146 = _mc;
IC[] _ic90 = _ic;
V F_70 = default;
V cols_71 = default;
V rows_72 = default;
V dt_73 = default;
V e_74 = default;
double ce_75 = 0;
double se_76 = 0;
V env_77 = default;
V @base_78 = default;
V hi_79 = default;
V id_80 = default;
V pr_81 = default;
V sc_82 = default;
double gp_83 = 0;
double dph_84 = 0;
double dth_85 = 0;
JsStrBuf fr_86 = null;
V C_87 = default;
V s_88 = default;
if (_self59.IsNullish) _self59 = GlobalV;
o_69 = (o_69 is var _t89 && Truthy(_t89) ? _t89 : NewObj(0).V);
F_70 = (GetC(o_69, "F", ref _ic90[0]) is var _t91 && Truthy(_t91) ? _t91 : ((V)(6D)));
cols_71 = (GetC(o_69, "cols", ref _ic90[1]) is var _t92 && Truthy(_t92) ? _t92 : ((V)(18D)));
rows_72 = (GetC(o_69, "rows", ref _ic90[2]) is var _t93 && Truthy(_t93) ? _t93 : ((V)(10D)));
dt_73 = (GetC(o_69, "dt", ref _ic90[3]) is var _t94 && Truthy(_t94) ? _t94 : ((V)(0.09)));
e_74 = (GetC(o_69, "e", ref _ic90[5]).IsNullish ? ((V)(0.38)) : GetC(o_69, "e", ref _ic90[4]));
ce_75 = FdLibm.Cos(ToNum(e_74));
se_76 = FdLibm.Sin(ToNum(e_74));
env_77 = (GetC(o_69, "env", ref _ic90[6]) is var _t95 && Truthy(_t95) ? _t95 : Arr(Lit(ref _sh[0], _ln[0], Call(nrm_44, V.Undef, ((V)((-0.6))), ((V)(0.55)), ((V)(0.6))), ((V)("#ffffff")), ((V)(26D)), ((V)(1.3)))));
@base_78 = (GetC(o_69, "base", ref _ic90[7]) is var _t96 && Truthy(_t96) ? _t96 : ((V)("#2e335c")));
hi_79 = (GetC(o_69, "hi", ref _ic90[8]) is var _t97 && Truthy(_t97) ? _t97 : ((V)("#eef2ff")));
id_80 = ((V)(JsStrBuf.Begin().S("mb").N(++UID_46).End()));
pr_81 = FnTup((V _arrowThis106, int _argc98, V ph_104, V th_105, V _a102, V _a103, V[] _rest99) => {
double x_107 = 0;
double y_108 = 0;
double z_109 = 0;
x_107 = (FdLibm.Cos(ToNum(ph_104)) * FdLibm.Sin(ToNum(th_105)));
y_108 = FdLibm.Sin(ToNum(ph_104));
z_109 = (FdLibm.Cos(ToNum(ph_104)) * FdLibm.Cos(ToNum(th_105)));
return new Tup(((V)(x_107)), ((V)(((y_108 * ce_75) - (z_109 * se_76)))), ((V)(((y_108 * se_76) + (z_109 * ce_75)))));
return default;
}, 2, "", true);
sc_82 = Fn((V _arrowThis117, int _argc110, V v_116, V _a113, V _a114, V _a115, V[] _rest111) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_19, V.Undef, Add(cx_66, ((V)((ToNum(R_68) * ToNum(GetI(v_116, 0)))))))).S(" ").V(Call(f1_19, V.Undef, ((V)((ToNum(cy_67) - (ToNum(R_68) * ToNum(GetI(v_116, 1)))))))).End()));
}, 1, "", true);
gp_83 = 0.11;
dph_84 = (PI_36 / ToNum(rows_72));
dth_85 = ((2D * PI_36) / ToNum(cols_71));
fr_86 = JsStrBuf.Local("");
{
V f_118 = default;
f_118 = ((V)(0D));
while (true) {
V f_118_it = f_118;
if (!(Lt(f_118_it, F_70))) break;
JsStrBuf g_120 = null;
g_120 = JsStrBuf.Local("");
{
double i_121 = 0;
i_121 = 0D;
while (true) {
if (!(Lt(((V)(i_121)), rows_72))) break;
double p0_123 = 0;
double pa_124 = 0;
double pb_125 = 0;
double pc_126 = 0;
p0_123 = (((-PI_36) / 2D) + (i_121 * dph_84));
pa_124 = (p0_123 + (dph_84 * gp_83));
pb_125 = (p0_123 + (dph_84 * (1D - gp_83)));
pc_126 = (p0_123 + (dph_84 / 2D));
{
double j_127 = 0;
j_127 = 0D;
while (true) {
if (!(Lt(((V)(j_127)), cols_71))) break;
double t0_129 = 0;
double ta_130 = 0;
double tb_131 = 0;
Tup n_132 = default;
Tup r_133 = default;
V col_134 = default;
t0_129 = ((j_127 * dth_85) + ((ToNum(f_118_it) * dth_85) / ToNum(F_70)));
ta_130 = (t0_129 + (dth_85 * gp_83));
tb_131 = (t0_129 + (dth_85 * (1D - gp_83)));
n_132 = CallT(pr_81, V.Undef, ((V)(pc_126)), ((V)((t0_129 + (dth_85 / 2D)))));
if (LtN(n_132.Get(2), 0.05)) {
goto _cont128;
}
r_133 = new Tup(((V)(((2D * ToNum(n_132.Get(2))) * ToNum(n_132.Get(0))))), ((V)(((2D * ToNum(n_132.Get(2))) * ToNum(n_132.Get(1))))), ((V)((((2D * ToNum(n_132.Get(2))) * ToNum(n_132.Get(2))) - 1D))));
col_134 = Call(mix_18, V.Undef, @base_78, hi_79, ((V)(Max(0D, Min(1D, ((0.14 + ((0.3 * ToNum(Add(n_132.Get(1), ((V)(1D))))) / 2D)) + (0.14 * ToNum(n_132.Get(2)))))))));
InvokeC(env_77, "forEach", ref _mc146[0], Fn((V _arrowThis142, int _argc135, V L_141, V _a138, V _a139, V _a140, V[] _rest136) => {
IC[] _ic145 = _ic;
double v_143 = 0;
double s_144 = 0;
v_143 = Max(0D, (((ToNum(r_133.Get(0)) * ToNum(GetI(GetC(L_141, "d", ref _ic145[9]), 0))) + (ToNum(r_133.Get(1)) * ToNum(GetI(GetC(L_141, "d", ref _ic145[10]), 1)))) + (ToNum(r_133.Get(2)) * ToNum(GetI(GetC(L_141, "d", ref _ic145[11]), 2)))));
s_144 = Min(1D, (Pow(v_143, ToNum(GetC(L_141, "p", ref _ic145[12]))) * ToNum(GetC(L_141, "s", ref _ic145[13]))));
if ((s_144 > 0.02)) {
col_134 = Call(mix_18, V.Undef, col_134, GetC(L_141, "c", ref _ic145[14]), ((V)(s_144)));
}
return default;
}, 1, "", true));
g_120.S("<path d=\"M").V(Call(sc_82, V.Undef, Call(pr_81, V.Undef, ((V)(pa_124)), ((V)(ta_130))))).S("L").V(Call(sc_82, V.Undef, Call(pr_81, V.Undef, ((V)(pa_124)), ((V)(tb_131))))).S("L").V(Call(sc_82, V.Undef, Call(pr_81, V.Undef, ((V)(pb_125)), ((V)(tb_131))))).S("L").V(Call(sc_82, V.Undef, Call(pr_81, V.Undef, ((V)(pb_125)), ((V)(ta_130))))).S("Z\" fill=\"").V(col_134).S("\"/>");
_cont128: ;
j_127++;
}
}
i_121++;
}
}
fr_86.S("<g opacity=\"").N((Truthy(f_118_it) ? 0D : 1D)).S("\">").V((GtN(F_70, 1D) ? Call(anD_42, V.Undef, ((V)("opacity")), InvokeC(Call(rep_20, V.Undef, F_70, Fn((V _arrowThis154, int _argc147, V m_153, V _a150, V _a151, V _a152, V[] _rest148) => {
return ((V)((SEq(m_153, f_118_it) ? 1D : 0D)));
}, 1, "", true)), "join", ref _mc146[1], ((V)(";"))), Call(n4_22, V.Undef, ((V)((ToNum(F_70) * ToNum(dt_73)))))) : ((V)("")))).S(g_120.Str).S("</g>");
f_118 = f_118_it;
PostInc(ref f_118, 1D);
}
}
C_87 = ((V)(JsStrBuf.Begin().S(" cx=\"").V(Call(f1_19, V.Undef, cx_66)).S("\" cy=\"").V(Call(f1_19, V.Undef, cy_67)).S("\" r=\"").V(Call(f1_19, V.Undef, R_68)).S("\"").End()));
s_88 = ((V)(JsStrBuf.Begin().S("<defs><radialGradient id=\"").V(id_80).S("r\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0.6\" stop-color=\"#000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#0a0c20\" stop-opacity=\"0.6\"/></radialGradient>").S("<radialGradient id=\"").V(id_80).S("h\" cx=\"32%\" cy=\"27%\" r=\"42%\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient><clipPath id=\"").V(id_80).S("c\"><circle").V(C_87).S("/></clipPath></defs>").S("<circle").V(C_87).S(" fill=\"#181b38\"/><g clip-path=\"url(#").V(id_80).S("c)\">").S(fr_86.Str).S("</g><circle").V(C_87).S(" fill=\"url(#").V(id_80).S("r)\"/><circle").V(C_87).S(" fill=\"url(#").V(id_80).S("h)\"/><circle").V(C_87).S(" fill=\"none\" stroke=\"#151830\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((ToNum(R_68) * 0.035))))).S("\"/>").End()));
return Lit(ref _sh[1], _ln[1], s_88, ((V)(((ToNum(cols_71) * ToNum(F_70)) * ToNum(dt_73)))));
return default;
}, 4, "mball", false);
foilBall_49 = Fn((V _self155, int _argc156, V cx_162, V cy_163, V R_164, V seed_165, V[] _rest157) => {
MC[] _mc183 = _mc;
V Rn_166 = default;
double n_167 = 0;
V id_168 = default;
V pts_169 = default;
V outl_170 = default;
JsStrBuf s_171 = null;
JsStrBuf d_172 = null;
if (_self155.IsNullish) _self155 = GlobalV;
Rn_166 = Call(rng_21, V.Undef, seed_165);
n_167 = 15D;
id_168 = ((V)(JsStrBuf.Begin().S("fb").N(++UID_46).End()));
pts_169 = Call(rep_20, V.Undef, ((V)(n_167)), FnTup((V _arrowThis180, int _argc173, V i_179, V _a176, V _a177, V _a178, V[] _rest174) => {
double a_181 = 0;
double r_182 = 0;
a_181 = (((ToNum(i_179) / n_167) * 2D) * PI_36);
r_182 = (ToNum(R_164) * (0.86 + (ToNum(Call(Rn_166, V.Undef)) * 0.22)));
return new Tup(Add(cx_162, ((V)((FdLibm.Cos(a_181) * r_182)))), Add(cy_163, ((V)((FdLibm.Sin(a_181) * r_182)))));
return default;
}, 1, "", true));
outl_170 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_169, "map", ref _mc183[2], P2_23), "join", ref _mc183[3], ((V)("L")))).S("Z").End()));
s_171 = new JsStrBuf(JsStrBuf.Begin().S("<defs><radialGradient id=\"").V(id_168).S("g\" cx=\"34%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#fbfcfe\"/><stop offset=\"0.5\" stop-color=\"#c3c9d2\"/><stop offset=\"1\" stop-color=\"#737a86\"/></radialGradient><clipPath id=\"").V(id_168).S("c\"><path d=\"").V(outl_170).S("\"/></clipPath></defs>").End());
s_171.S("<path d=\"").V(outl_170).S("\" fill=\"url(#").V(id_168).S("g)\"/><g clip-path=\"url(#").V(id_168).S("c)\">");
Call(rep_20, V.Undef, ((V)(18D)), Fn((V _arrowThis191, int _argc184, V i_190, V _a187, V _a188, V _a189, V[] _rest185) => {
MC[] _mc207 = _mc;
double a_192 = 0;
double rr_193 = 0;
V x_194 = default;
V y_195 = default;
double s2_196 = 0;
double b_197 = 0;
V lit_198 = default;
a_192 = ((ToNum(Call(Rn_166, V.Undef)) * 2D) * PI_36);
rr_193 = ((ToNum(Call(Rn_166, V.Undef)) * ToNum(R_164)) * 0.8);
x_194 = Add(cx_162, ((V)((FdLibm.Cos(a_192) * rr_193))));
y_195 = Add(cy_163, ((V)((FdLibm.Sin(a_192) * rr_193))));
s2_196 = (ToNum(R_164) * (0.18 + (ToNum(Call(Rn_166, V.Undef)) * 0.22)));
b_197 = (ToNum(Call(Rn_166, V.Undef)) * PI_36);
lit_198 = ((((ToNum(x_194) - ToNum(cx_162)) + (ToNum(y_195) - ToNum(cy_163))) < 0D) ? V.True : V.False);
s_171.S("<path d=\"M").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(2.1)), ((V)(4.2))), "map", ref _mc207[4], Fn((V _arrowThis206, int _argc199, V k2_205, V _a202, V _a203, V _a204, V[] _rest200) => {
return Call(P2_23, V.Undef, Arr(Add(x_194, ((V)((FdLibm.Cos(ToNum(Add(((V)(b_197)), k2_205))) * s2_196)))), Add(y_195, ((V)(((FdLibm.Sin(ToNum(Add(((V)(b_197)), k2_205))) * s2_196) * 0.8))))));
}, 1, "", true)), "join", ref _mc207[5], ((V)("L")))).S("Z\" fill=\"").S((((ToNum(i_190) % 4D) == 0D) ? "#ffffff" : (Truthy(lit_198) ? "#e8ecf2" : "#858c97"))).S("\" opacity=\"").N((((ToNum(i_190) % 4D) == 0D) ? 0.85 : 0.5)).S("\"/>");
return default;
}, 1, "", true));
d_172 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(11D)), Fn((V _arrowThis214, int _argc208, V _a210, V _a211, V _a212, V _a213, V[] _rest209) => {
V x_215 = default;
V y_216 = default;
x_215 = Add(cx_162, ((V)((((ToNum(Call(Rn_166, V.Undef)) - 0.5) * ToNum(R_164)) * 1.4))));
y_216 = Add(cy_163, ((V)((((ToNum(Call(Rn_166, V.Undef)) - 0.5) * ToNum(R_164)) * 1.4))));
d_172.S("M").V(Call(f1_19, V.Undef, x_215)).S(" ").V(Call(f1_19, V.Undef, y_216));
Call(rep_20, V.Undef, ((V)(3D)), Fn((V _arrowThis223, int _argc217, V _a219, V _a220, V _a221, V _a222, V[] _rest218) => {
x_215 = Add(x_215, ((V)((((ToNum(Call(Rn_166, V.Undef)) - 0.5) * ToNum(R_164)) * 0.55))));
y_216 = Add(y_216, ((V)((((ToNum(Call(Rn_166, V.Undef)) - 0.5) * ToNum(R_164)) * 0.55))));
d_172.S("L").V(Call(f1_19, V.Undef, x_215)).S(" ").V(Call(f1_19, V.Undef, y_216));
return default;
}, 0, "", true));
return default;
}, 0, "", true));
s_171.S("<path d=\"").S(d_172.Str).S("\" fill=\"none\" stroke=\"#565c66\" stroke-width=\"0.32\" opacity=\"0.6\"/><path d=\"").S(d_172.Str).S("\" transform=\"translate(0.3 0.3)\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.22\" opacity=\"0.5\"/></g>");
return Lit(ref _sh[2], _ln[2], ((V)(JsStrBuf.Begin().S(s_171.Str).S("<path d=\"").V(outl_170).S("\" fill=\"none\" stroke=\"#5f6670\" stroke-width=\"0.45\"/>").End())), ((V)(JsStrBuf.Begin().V(id_168).S("c").End())));
return default;
}, 4, "foilBall", false);
foilLight_50 = Fn((V _self224, int _argc225, V _a227, V _a228, V _a229, V _a230, V[] _rest226) => {
IC[] _ic234 = _ic;
V BC_231 = default;
V fb_232 = default;
JsStrBuf s_233 = null;
if (_self224.IsNullish) _self224 = GlobalV;
BC_231 = ((V)("#5aa0ff"));
fb_232 = Call(foilBall_49, V.Undef, ((V)(9D)), ((V)(29D)), ((V)(7.4)), ((V)("foil6")));
s_233 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><radialGradient id=\"pbG\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"").V(BC_231).S("\" stop-opacity=\"0.75\"/><stop offset=\"0.35\" stop-color=\"").V(BC_231).S("\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"").V(BC_231).S("\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"pbC\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(BC_231).S("\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"").V(BC_231).S("\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"pbB\" cx=\"45%\" cy=\"40%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#eef6ff\"/><stop offset=\"0.45\" stop-color=\"#9cc8ff\"/><stop offset=\"1\" stop-color=\"").V(BC_231).S("\"/></radialGradient></defs>").End());
s_233.S("<g>").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.86;1;0.86")), ((V)(3.4)))).S("<path d=\"M-23.5 17L-36 60H-4L-16.5 17Z\" fill=\"url(#pbC)\"/><circle cx=\"-20\" cy=\"14\" r=\"24\" fill=\"url(#pbG)\"/></g>");
s_233.S("<rect x=\"-36\" y=\"-3.4\" width=\"34\" height=\"3.4\" rx=\"1.7\" fill=\"#a3a9b1\" stroke=\"#5f646c\" stroke-width=\"0.5\"/><path d=\"M-35 -2.6H-3\" stroke=\"#e4e8ee\" stroke-width=\"0.6\" opacity=\"0.8\"/>");
s_233.S("<path d=\"M-27 -5L-23.5 -3.6M-27 1.4L-23.5 0.2\" stroke=\"#2a2b30\" stroke-width=\"1.4\" stroke-linecap=\"round\"/><rect x=\"-23.5\" y=\"-4.6\" width=\"7\" height=\"1.8\" rx=\"0.6\" fill=\"#2a2b30\"/><rect x=\"-23.5\" y=\"-0.6\" width=\"7\" height=\"1.8\" rx=\"0.6\" fill=\"#2a2b30\"/><circle cx=\"-24.6\" cy=\"-1.7\" r=\"1.3\" fill=\"none\" stroke=\"#8a8f98\" stroke-width=\"0.6\"/>");
s_233.S("<rect x=\"-22.4\" y=\"1.2\" width=\"4.8\" height=\"6\" rx=\"1\" fill=\"#2a2b30\"/><rect x=\"-23\" y=\"6.6\" width=\"6\" height=\"1.7\" rx=\"0.5\" fill=\"#b8bcc4\"/>");
s_233.S("<path d=\"M-22.4 8.3C-25.6 10 -26.2 15.6 -20 19.6C-13.8 15.6 -14.4 10 -17.6 8.3Z\" fill=\"url(#pbB)\" stroke=\"#3f7fd8\" stroke-width=\"0.4\"/><ellipse cx=\"-21.6\" cy=\"12\" rx=\"1\" ry=\"2.2\" fill=\"#ffffff\" opacity=\"0.75\"/>");
s_233.S("<path d=\"M9 -4V22.4\" stroke=\"#d8d2c4\" stroke-width=\"0.5\"/><rect x=\"5.6\" y=\"-4\" width=\"6.8\" height=\"3\" rx=\"0.4\" fill=\"#efe3b8\" opacity=\"0.92\" transform=\"rotate(-6 9 -2.5)\"/>").V(GetC(fb_232, "s", ref _ic234[15]));
s_233.S("<g clip-path=\"url(#").V(GetC(fb_232, "clip", ref _ic234[16])).S(")\"><circle cx=\"2\" cy=\"27\" r=\"7.2\" fill=\"").V(BC_231).S("\" opacity=\"0.4\">").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.32;0.45;0.32")), ((V)(3.4)))).S("</circle><circle cx=\"4.6\" cy=\"26\" r=\"1.1\" fill=\"#dff0ff\"/></g>");
return Lit(ref _sh[3], _ln[3], ((V)("-46 -4 92 64")), ((V)(s_233.Str)));
return default;
}, 0, "foilLight", false);
mirrorLight_51 = Fn((V _self235, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
MC[] _mc270 = _mc;
IC[] _ic259 = _ic;
double cx_242 = 0;
double cy_243 = 0;
double R_244 = 0;
V ENV_245 = default;
V MB_246 = default;
V T_247 = default;
double Lr_248 = 0;
double sx_249 = 0;
double sy_250 = 0;
double a_251 = 0;
double ca_252 = 0;
double sa_253 = 0;
double lx_254 = 0;
double ly_255 = 0;
double px_256 = 0;
double py_257 = 0;
JsStrBuf s_258 = null;
if (_self235.IsNullish) _self235 = GlobalV;
cx_242 = 0D;
cy_243 = 34D;
R_244 = 19D;
ENV_245 = Arr(Lit(ref _sh[4], _ln[4], Call(nrm_44, V.Undef, ((V)((-0.62))), ((V)(0.5)), ((V)(0.6))), ((V)("#ffffff")), ((V)(22D)), ((V)(1.5))), Lit(ref _sh[5], _ln[5], Call(nrm_44, V.Undef, ((V)(0.75)), ((V)(0.15)), ((V)(0.62))), ((V)("#9cc4ff")), ((V)(16D)), ((V)(0.8))), Lit(ref _sh[6], _ln[6], Call(nrm_44, V.Undef, ((V)(0.15)), ((V)((-0.65))), ((V)(0.74))), ((V)("#ffe08a")), ((V)(16D)), ((V)(0.6))));
MB_246 = Call(mball_47, V.Undef, ((V)(cx_242)), ((V)(cy_243)), ((V)(R_244)), Lit(ref _sh[7], _ln[7], ENV_245, ((V)(6D)), ((V)(18D)), ((V)(10D)), ((V)(0.09))));
T_247 = GetC(MB_246, "T", ref _ic259[17]);
Lr_248 = 50D;
sx_249 = (-46D);
sy_250 = 4D;
a_251 = FdLibm.Atan2((cy_243 - sy_250), (cx_242 - sx_249));
ca_252 = FdLibm.Cos(a_251);
sa_253 = FdLibm.Sin(a_251);
lx_254 = (sx_249 + (ca_252 * 6.5));
ly_255 = (sy_250 + (sa_253 * 6.5));
px_256 = (-sa_253);
py_257 = ca_252;
s_258 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs><radialGradient id=\"mrH\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe8\" stop-opacity=\"0.75\"/><stop offset=\"0.4\" stop-color=\"#fffbe8\" stop-opacity=\"0.28\"/><stop offset=\"1\" stop-color=\"#fffbe8\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"mrR\" gradientUnits=\"userSpaceOnUse\" cx=\"0\" cy=\"0\" r=\"").N(Lr_248).S("\"><stop offset=\"0.25\" stop-color=\"#ffffff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"mrB\" gradientUnits=\"userSpaceOnUse\" x1=\"").V(Call(f1_19, V.Undef, ((V)(lx_254)))).S("\" y1=\"").V(Call(f1_19, V.Undef, ((V)(ly_255)))).S("\" x2=\"").V(Call(f1_19, V.Undef, ((V)(cx_242)))).S("\" y2=\"").V(Call(f1_19, V.Undef, ((V)(cy_243)))).S("\"><stop offset=\"0\" stop-color=\"#fffbe8\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#fffbe8\" stop-opacity=\"0.3\"/></linearGradient>").V(Call(BLUR_28, V.Undef, ((V)("mrS")), ((V)(0.8)))).S("</defs>").End());
s_258.S("<circle cx=\"").N(cx_242).S("\" cy=\"").N(cy_243).S("\" r=\"46\" fill=\"url(#mrH)\">").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.8;1;0.8")), ((V)(1.6)))).S("</circle>");
s_258.S("<g transform=\"translate(").N(cx_242).S(" ").N(cy_243).S(")\"><g>").S("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"0;360\" dur=\"").V(Call(n4_22, V.Undef, ((V)((ToNum(T_247) * 1.5))))).S("s\" repeatCount=\"indefinite\"/>").V(InvokeC(Call(rep_20, V.Undef, ((V)(12D)), Fn((V _arrowThis267, int _argc260, V i_266, V _a263, V _a264, V _a265, V[] _rest261) => {
double b_268 = 0;
double w_269 = 0;
b_268 = ((ToNum(i_266) * PI_36) / 6D);
w_269 = 0.09;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(Call(f1_19, V.Undef, ((V)((FdLibm.Cos((b_268 - w_269)) * Lr_248))))).S(" ").V(Call(f1_19, V.Undef, ((V)((FdLibm.Sin((b_268 - w_269)) * Lr_248))))).S("L").V(Call(f1_19, V.Undef, ((V)((FdLibm.Cos((b_268 + w_269)) * Lr_248))))).S(" ").V(Call(f1_19, V.Undef, ((V)((FdLibm.Sin((b_268 + w_269)) * Lr_248))))).S("Z\" fill=\"url(#mrR)\" opacity=\"").N((NumTruthy((ToNum(i_266) % 2D)) ? 0.55 : 0.9)).S("\">").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)((NumTruthy((ToNum(i_266) % 2D)) ? "0.35;0.7;0.35" : "0.9;0.55;0.9"))), ((V)((1.3 + ((ToNum(i_266) % 3D) * 0.3)))))).S("</path>").End()));
return default;
}, 1, "", true)), "join", ref _mc270[6], ((V)("")))).S("</g></g>");
s_258.S("<g filter=\"url(#mrS)\" opacity=\"0.6\">").V(Call(specks_48, V.Undef, ((V)(cx_242)), ((V)(cy_243)), ((V)(48D)), ((V)(25D)), ((V)(9D)), T_247, Arr(((V)("#ffffff")), ((V)("#cfe0ff"))), ((V)(2.2)))).S("</g>").V(Call(specks_48, V.Undef, ((V)(cx_242)), ((V)(cy_243)), ((V)(48D)), ((V)(25D)), ((V)(16D)), T_247, Arr(((V)("#ffffff")), ((V)("#dbe8ff")), ((V)("#fff4c8"))), ((V)(1.9))));
s_258.S("<path d=\"M").V(Call(f1_19, V.Undef, ((V)((lx_254 + (px_256 * 2.2)))))).S(" ").V(Call(f1_19, V.Undef, ((V)((ly_255 + (py_257 * 2.2)))))).S("L").V(Call(f1_19, V.Undef, ((V)((cx_242 + ((px_256 * R_244) * 0.8)))))).S(" ").V(Call(f1_19, V.Undef, ((V)((cy_243 + ((py_257 * R_244) * 0.8)))))).S("L").V(Call(f1_19, V.Undef, ((V)((cx_242 - ((px_256 * R_244) * 0.8)))))).S(" ").V(Call(f1_19, V.Undef, ((V)((cy_243 - ((py_257 * R_244) * 0.8)))))).S("L").V(Call(f1_19, V.Undef, ((V)((lx_254 - (px_256 * 2.2)))))).S(" ").V(Call(f1_19, V.Undef, ((V)((ly_255 - (py_257 * 2.2)))))).S("Z\" fill=\"url(#mrB)\">").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.9;1;0.9")), ((V)(1.6)))).S("</path>");
s_258.S("<path d=\"M0 -4V8\" stroke=\"#9aa0ae\" stroke-width=\"1.6\"/><rect x=\"-5.5\" y=\"6.5\" width=\"11\" height=\"7\" rx=\"2\" fill=\"#2c2e38\" stroke=\"#16171d\" stroke-width=\"0.5\"/><rect x=\"-4\" y=\"8\" width=\"8\" height=\"1.2\" rx=\"0.6\" fill=\"#4a4d5a\"/><path d=\"M0 13.5V15.6\" stroke=\"#c9cde8\" stroke-width=\"1.2\"/><circle cx=\"3\" cy=\"10.8\" r=\"0.8\" fill=\"#6fe39a\">").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1D)))).S("</circle>");
s_258.V(GetC(MB_246, "s", ref _ic259[18]));
s_258.S("<path d=\"M").N(sx_249).S(" -4V").N((sy_250 - 3D)).S("\" stroke=\"#5f646c\" stroke-width=\"1.2\"/><path d=\"M").N((sx_249 - 4D)).S(" ").N((sy_250 - 3D)).S("H").N((sx_249 + 4D)).S("\" stroke=\"#5f646c\" stroke-width=\"1.2\" stroke-linecap=\"round\"/>");
s_258.S("<g transform=\"translate(").N(sx_249).S(" ").N(sy_250).S(") rotate(").V(Call(f1_19, V.Undef, ((V)(((a_251 * 180D) / PI_36))))).S(")\"><rect x=\"-6\" y=\"-3.6\" width=\"12\" height=\"7.2\" rx=\"1.6\" fill=\"#2a2b30\" stroke=\"#121317\" stroke-width=\"0.5\"/><rect x=\"-4\" y=\"-3.6\" width=\"1\" height=\"7.2\" fill=\"#3e4048\"/><rect x=\"5.4\" y=\"-3\" width=\"1.6\" height=\"6\" rx=\"0.5\" fill=\"#fffbe8\"/><circle cx=\"7\" cy=\"0\" r=\"2.4\" fill=\"#fffbe8\" opacity=\"0.6\"/></g>");
return Lit(ref _sh[8], _ln[8], ((V)("-58 -4 116 84")), ((V)(s_258.Str)));
return default;
}, 0, "mirrorLight", false);
RD_8 = GetC(GV("window", ref _ic271[19]), "RenoDraw", ref _ic271[20]);
X_9 = GetC(GV("window", ref _ic271[21]), "House3D", ref _ic271[22]);
if (!(Truthy(((((RD_8 is var _t272 && !Truthy(_t272) ? _t272 : GetC(RD_8, "PLUS3", ref _ic271[23])) is var _t273 && !Truthy(_t273) ? _t273 : GetC(RD_8, "H3", ref _ic271[24])) is var _t274 && !Truthy(_t274) ? _t274 : X_9) is var _t275 && !Truthy(_t275) ? _t275 : GetC(X_9, "K", ref _ic271[25]))))) {
Call(GV("setTimeout", ref _ic271[26]), V.Undef, boot_276.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS4", ref _ic271[27]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic271[28]);
{ V _t277 = K_10;
if (_t277.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t277));
{ V _t278 = Get(_t277, "box");
box_11 = _t278; }
{ V _t279 = Get(_t277, "cyl");
cyl_12 = _t279; }
{ V _t280 = Get(_t277, "ball");
ball_13 = _t280; }
{ V _t281 = Get(_t277, "slab");
slab_14 = _t281; }
{ V _t282 = Get(_t277, "slabX");
slabX_15 = _t282; }
{ V _t283 = Get(_t277, "arcW");
arcW_16 = _t283; }
{ V _t284 = Get(_t277, "disc");
disc_17 = _t284; }
{ V _t285 = Get(_t277, "mix");
mix_18 = _t285; }
{ V _t286 = Get(_t277, "f1");
f1_19 = _t286; } }
{ V _t287 = GetC(RD_8, "H3", ref _ic271[29]);
if (_t287.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t287));
{ V _t288 = Get(_t287, "rep");
rep_20 = _t288; }
{ V _t289 = Get(_t287, "rng");
rng_21 = _t289; }
{ V _t290 = Get(_t287, "n4");
n4_22 = _t290; }
{ V _t291 = Get(_t287, "P2");
P2_23 = _t291; }
{ V _t292 = Get(_t287, "plane");
plane_24 = _t292; }
{ V _t293 = Get(_t287, "planeH");
planeH_25 = _t293; }
{ V _t294 = Get(_t287, "an");
an_26 = _t294; }
{ V _t295 = Get(_t287, "atS");
atS_27 = _t295; }
{ V _t296 = Get(_t287, "BLUR");
BLUR_28 = _t296; }
{ V _t297 = Get(_t287, "bbOf");
bbOf_29 = _t297; }
{ V _t298 = Get(_t287, "mt");
mt_30 = _t298; }
{ V _t299 = Get(_t287, "cer");
cer_31 = _t299; }
{ V _t300 = Get(_t287, "pt");
pt_32 = _t300; } }
N_33 = GetC(RD_8, "N", ref _ic271[30]);
em_34 = GetC(GetC(RD_8, "H", ref _ic271[31]), "em", ref _ic271[32]);
NE_35 = GetC(K_10, "NEON", ref _ic271[33]);
PI_36 = System.Math.PI;
CH_37 = ((V)("#d5dde2"));
WH_38 = ((V)("#ffffff"));
SA_39 = GetC(X_9, "SA", ref _ic271[34]);
MODES_40 = (GetC(RD_8, "MODES", ref _ic271[35]) is var _t301 && Truthy(_t301) ? _t301 : Arr(((V)("Wave")), ((V)("Pulse")), ((V)("Rainbow")), ((V)("Chase"))));
B_41 = Fn((V _arrowThis309, int _argc302, V b_308, V _a305, V _a306, V _a307, V[] _rest303) => {
return ((V)((Truthy(b_308) ? JsStrBuf.Begin().S(" begin=\"").V(Call(n4_22, V.Undef, b_308)).S("s\"").End() : "")));
}, 1, "", true);
anD_42 = Fn((V _arrowThis320, int _argc310, V a_316, V v_317, V d_318, V b_319, V[] _rest311) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_316).S("\" values=\"").V(v_317).S("\" dur=\"").V(d_318).S("s\" calcMode=\"discrete\"").V(Call(B_41, V.Undef, b_319)).S(" repeatCount=\"indefinite\"/>").End()));
}, 4, "", true);
anK_43 = Fn((V _arrowThis332, int _argc321, V a_327, V v_328, V d_329, V kts_330, V[] _rest322) => {
V b_331 = default;
b_331 = (_argc321 > 4 ? _rest322[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_327).S("\" values=\"").V(v_328).S("\" keyTimes=\"").V(kts_330).S("\" dur=\"").V(d_329).S("s\"").V(Call(B_41, V.Undef, b_331)).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
nrm_44 = FnTup((V _arrowThis342, int _argc333, V x_339, V y_340, V z_341, V _a338, V[] _rest334) => {
V l_343 = default;
l_343 = (((V)(Hypot(ToNum(x_339), ToNum(y_340), ToNum(z_341)))) is var _t344 && Truthy(_t344) ? _t344 : ((V)(1D)));
return new Tup(((V)((ToNum(x_339) / ToNum(l_343)))), ((V)((ToNum(y_340) / ToNum(l_343)))), ((V)((ToNum(z_341) / ToNum(l_343)))));
return default;
}, 3, "", true);
cyc_45 = Fn((V _arrowThis353, int _argc345, V arr_351, V k_352, V _a349, V _a350, V[] _rest346) => {
MC[] _mc354 = _mc;
k_352 = ((V)((ToNum(Add(((V)((ToNum(k_352) % ToNum(GetLen(arr_351))))), GetLen(arr_351))) % ToNum(GetLen(arr_351)))));
return InvokeC(InvokeC(InvokeC(arr_351, "slice", ref _mc354[8], k_352), "concat", ref _mc354[9], InvokeC(arr_351, "slice", ref _mc354[7], ((V)(0D)), k_352), Arr(GetK(arr_351, k_352))), "join", ref _mc354[10], ((V)(";")));
return default;
}, 2, "", true);
UID_46 = 0D;
specks_48 = Fn((V _arrowThis369, int _argc355, V cx_361, V cy_362, V rx_363, V ry_364, V[] _rest356) => {
MC[] _mc383 = _mc;
V path_370 = default;
V n_365 = default;
V T_366 = default;
V cols_367 = default;
V sz_368 = default;
n_365 = (_argc355 > 4 ? _rest356[0] : V.Undef);
T_366 = (_argc355 > 5 ? _rest356[1] : V.Undef);
cols_367 = (_argc355 > 6 ? _rest356[2] : V.Undef);
sz_368 = (_argc355 > 7 ? _rest356[3] : V.Undef);
path_370 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_19, V.Undef, ((V)((ToNum(cx_361) - ToNum(rx_363)))))).S(" ").V(Call(f1_19, V.Undef, cy_362)).S("A").V(Call(f1_19, V.Undef, rx_363)).S(" ").V(Call(f1_19, V.Undef, ry_364)).S(" 0 1 0 ").V(Call(f1_19, V.Undef, Add(cx_361, rx_363))).S(" ").V(Call(f1_19, V.Undef, cy_362)).S("A").V(Call(f1_19, V.Undef, rx_363)).S(" ").V(Call(f1_19, V.Undef, ry_364)).S(" 0 1 0 ").V(Call(f1_19, V.Undef, ((V)((ToNum(cx_361) - ToNum(rx_363)))))).S(" ").V(Call(f1_19, V.Undef, cy_362)).End()));
return InvokeC(Call(rep_20, V.Undef, n_365, Fn((V _arrowThis378, int _argc371, V i_377, V _a374, V _a375, V _a376, V[] _rest372) => {
double b_379 = 0;
V c_380 = default;
double s_381 = 0;
double q_382 = 0;
b_379 = (-ToNum(Call(n4_22, V.Undef, ((V)(((ToNum(T_366) * ToNum(i_377)) / ToNum(n_365)))))));
c_380 = GetIdx(cols_367, (ToNum(i_377) % ToNum(GetLen(cols_367))));
s_381 = (ToNum(sz_368) * (0.7 + (((ToNum(i_377) * 37D) % 10D) / 18D)));
q_382 = (s_381 * 0.28);
return ((V)(JsStrBuf.Begin().S("<g>").S("<circle r=\"").V(Call(f1_19, V.Undef, ((V)((s_381 * 1.1))))).S("\" fill=\"").V(c_380).S("\" opacity=\"0.3\"/><path d=\"M0 ").V(Call(f1_19, V.Undef, ((V)((-s_381))))).S("L").V(Call(f1_19, V.Undef, ((V)(q_382)))).S(" ").V(Call(f1_19, V.Undef, ((V)((-q_382))))).S("L").V(Call(f1_19, V.Undef, ((V)(s_381)))).S(" 0L").V(Call(f1_19, V.Undef, ((V)(q_382)))).S(" ").V(Call(f1_19, V.Undef, ((V)(q_382)))).S("L0 ").V(Call(f1_19, V.Undef, ((V)(s_381)))).S("L").V(Call(f1_19, V.Undef, ((V)((-q_382))))).S(" ").V(Call(f1_19, V.Undef, ((V)(q_382)))).S("L").V(Call(f1_19, V.Undef, ((V)((-s_381))))).S(" 0L").V(Call(f1_19, V.Undef, ((V)((-q_382))))).S(" ").V(Call(f1_19, V.Undef, ((V)((-q_382))))).S("Z\" fill=\"").V(c_380).S("\"/>").S("<animateMotion dur=\"").V(Call(n4_22, V.Undef, T_366)).S("s\" begin=\"").N(b_379).S("s\" repeatCount=\"indefinite\" path=\"").V(path_370).S("\"/>").V(Call(anK_43, V.Undef, ((V)("opacity")), ((V)("1;1;0.12;0.12;1")), Call(n4_22, V.Undef, T_366), ((V)("0;0.44;0.54;0.94;1")), ((V)(b_379)))).S("</g>").End()));
return default;
}, 1, "", true)), "join", ref _mc383[11], ((V)("")));
return default;
}, 8, "", true);
SURF4_52 = Lit(ref _sh[9], _ln[9], foilLight_50, mirrorLight_51);
RGB_53 = Arr(((V)("#ff3b3b")), ((V)("#3bff6a")), ((V)("#3b8bff")), ((V)("#ffe23b")), ((V)("#3bf0ff")), ((V)("#b04bff")));
fan_54 = Fn((V _arrowThis393, int _argc384, V o_390, V k_391, V F_392, V _a389, V[] _rest385) => {
MC[] _mc427 = _mc;
IC[] _ic407 = _ic;
V n_394 = default;
V cols_395 = default;
V vals_396 = default;
V ang_397 = default;
double L_398 = 0;
V E_399 = default;
V c0_400 = default;
V ph_401 = default;
JsStrBuf glow_402 = null;
JsStrBuf core_403 = null;
JsStrBuf dots_404 = null;
V sheet_405 = default;
V rot_406 = default;
n_394 = GetC(F_392, "n", ref _ic407[36]);
cols_395 = (GetC(F_392, "cols", ref _ic407[37]) is var _t408 && Truthy(_t408) ? _t408 : RGB_53);
vals_396 = Call(cyc_45, V.Undef, cols_395, (GetC(F_392, "ci", ref _ic407[38]) is var _t409 && Truthy(_t409) ? _t409 : ((V)(0D))));
ang_397 = Call(rep_20, V.Undef, n_394, Fn((V _arrowThis417, int _argc410, V i_416, V _a413, V _a414, V _a415, V[] _rest411) => {
IC[] _ic418 = _ic;
return ((V)(((ToNum(Add(GetC(F_392, "c0", ref _ic418[39]), ((V)((GtN(n_394, 1D) ? ((((ToNum(i_416) / (ToNum(n_394) - 1D)) - 0.5) * 2D) * ToNum(GetC(F_392, "sp", ref _ic418[40]))) : 0D))))) * PI_36) / 180D)));
}, 1, "", true));
L_398 = (ToNum(GetC(F_392, "L", ref _ic407[41])) * ToNum(k_391));
E_399 = InvokeC(ang_397, "map", ref _mc427[12], FnTup((V _arrowThis426, int _argc419, V a_425, V _a422, V _a423, V _a424, V[] _rest420) => {
return new Tup(Add(GetI(o_390, 0), ((V)((FdLibm.Sin(ToNum(a_425)) * L_398)))), ((V)((ToNum(GetI(o_390, 1)) - (FdLibm.Cos(ToNum(a_425)) * L_398)))));
}, 1, "", true));
c0_400 = GetIdx(cols_395, (ToNum((GetC(F_392, "ci", ref _ic407[42]) is var _t428 && Truthy(_t428) ? _t428 : ((V)(0D)))) % ToNum(GetLen(cols_395))));
ph_401 = (GetC(F_392, "ph", ref _ic407[43]) is var _t429 && Truthy(_t429) ? _t429 : ((V)(0D)));
glow_402 = new JsStrBuf("");
core_403 = new JsStrBuf("");
dots_404 = new JsStrBuf("");
InvokeC(E_399, "forEach", ref _mc427[13], Fn((V _arrowThis438, int _argc430, V e_436, V i_437, V _a434, V _a435, V[] _rest431) => {
IC[] _ic440 = _ic;
V d_439 = default;
d_439 = ((V)(JsStrBuf.Begin().S("M").V(Call(P2_23, V.Undef, o_390)).S("L").V(Call(P2_23, V.Undef, e_436)).End()));
glow_402.S("<path d=\"").V(d_439).S("\"/>");
core_403.S("<path d=\"").V(d_439).S("\"/>");
dots_404.S("<circle cx=\"").V(Call(f1_19, V.Undef, GetI(e_436, 0))).S("\" cy=\"").V(Call(f1_19, V.Undef, GetI(e_436, 1))).S("\" r=\"").V(Call(f1_19, V.Undef, ((V)((1.5 * ToNum(k_391)))))).S("\" fill=\"").V(c0_400).S("\">").V(Call(an_26, V.Undef, ((V)("fill")), vals_396, (GetC(F_392, "cd", ref _ic440[44]) is var _t441 && Truthy(_t441) ? _t441 : ((V)(4D))), ((V)((-ToNum(ph_401)))))).S("</circle>");
return default;
}, 2, "", true));
sheet_405 = ((V)((GtN(n_394, 1D) ? JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_23, V.Undef, o_390)).S("L").V(Call(P2_23, V.Undef, GetI(E_399, 0))).S("L").V(Call(P2_23, V.Undef, GetIdx(E_399, (ToNum(n_394) - 1D)))).S("Z\" fill=\"").V(c0_400).S("\" opacity=\"0.07\">").V(Call(an_26, V.Undef, ((V)("fill")), vals_396, (GetC(F_392, "cd", ref _ic407[45]) is var _t442 && Truthy(_t442) ? _t442 : ((V)(4D))), ((V)((-ToNum(ph_401)))))).S("</path>").End() : "")));
rot_406 = (Truthy(GetC(F_392, "sw", ref _ic407[50])) ? Call(atS_27, V.Undef, ((V)("rotate")), InvokeC(InvokeC(Arr(((V)((-ToNum(GetC(F_392, "sw", ref _ic407[46]))))), GetC(F_392, "sw", ref _ic407[47]), ((V)((-ToNum(GetC(F_392, "sw", ref _ic407[48])))))), "map", ref _mc427[14], Fn((V _arrowThis450, int _argc443, V v_449, V _a446, V _a447, V _a448, V[] _rest444) => {
return ((V)(JsStrBuf.Begin().V(v_449).S(" ").V(Call(P2_23, V.Undef, o_390)).End()));
}, 1, "", true)), "join", ref _mc427[15], ((V)(";"))), (GetC(F_392, "dur", ref _ic407[49]) is var _t451 && Truthy(_t451) ? _t451 : ((V)(3D))), ((V)((-ToNum(ph_401))))) : ((V)("")));
return ((V)(JsStrBuf.Begin().S("<g>").V((Truthy(GetC(F_392, "blink", ref _ic407[53])) ? Call(anD_42, V.Undef, ((V)("opacity")), GetC(F_392, "blink", ref _ic407[51]), (GetC(F_392, "bd", ref _ic407[52]) is var _t452 && Truthy(_t452) ? _t452 : ((V)(2.4))), ((V)((-ToNum(ph_401))))) : ((V)("")))).S("<g>").V(rot_406).V(sheet_405).S("<g stroke=\"").V(c0_400).S("\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((2.8 * ToNum(k_391)))))).S("\" opacity=\"0.4\" filter=\"url(#lzb)\" stroke-linecap=\"round\">").V(Call(an_26, V.Undef, ((V)("stroke")), vals_396, (GetC(F_392, "cd", ref _ic407[54]) is var _t453 && Truthy(_t453) ? _t453 : ((V)(4D))), ((V)((-ToNum(ph_401)))))).S(glow_402.Str).S("</g>").S("<g stroke=\"").V(c0_400).S("\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((0.75 * ToNum(k_391)))))).S("\" stroke-linecap=\"round\">").V(Call(an_26, V.Undef, ((V)("stroke")), vals_396, (GetC(F_392, "cd", ref _ic407[55]) is var _t454 && Truthy(_t454) ? _t454 : ((V)(4D))), ((V)((-ToNum(ph_401)))))).S(core_403.Str).S("</g>").S("<g stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((0.22 * ToNum(k_391)))))).S("\" opacity=\"0.8\">").S(core_403.Str).S("</g>").S(dots_404.Str).S("</g></g>").End()));
return default;
}, 3, "", true);
SetC(N_33, "laserSphere", Fn((V _arrowThis462, int _argc455, V S_461, V _a458, V _a459, V _a460, V[] _rest456) => {
IC[] _ic475 = _ic;
V G_463 = default;
double SY_464 = 0;
double SR_465 = 0;
V D_466 = default;
G_463 = ((V)("#23252e"));
SY_464 = 152D;
SR_465 = 24D;
D_466 = Lit(ref _sh[10], _ln[10], ((V)(60D)), ((V)(60D)), ((V)(1D)));
SetC(D_466, "build", Fn((V _arrowThis474, int _argc467, V P_473, V _a470, V _a471, V _a472, V[] _rest468) => {
return Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(4D)), ((V)("#16171c")), Call(mt_30, V.Undef, Lit(ref _sh[11], _ln[11], ((V)(20D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(15D)), ((V)(3D)), G_463, Call(mt_30, V.Undef, Lit(ref _sh[12], _ln[12], ((V)(18D))))), Call(arcW_16, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(0D)), ((V)(15D)), ((V)(15D)), ((V)(0.9)), ((V)(0.7)), ((V)(0D)), ((V)((2D * PI_36))), ((V)("#6ac8ff")), Call(em_34, V.Undef, Lit(ref _sh[13], _ln[13], ((V)(18D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(0D)), ((V)(3.4)), ((V)(82D)), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[14], _ln[14], ((V)(10D)), ((V)(1D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D)), ((V)(4.8)), ((V)(3D)), G_463, Call(mt_30, V.Undef, Lit(ref _sh[15], _ln[15], ((V)(12D))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(89D)), ((V)(0D)), ((V)(32D)), ((V)(15D)), ((V)(22D)), ((V)("#454a58")), Call(mt_30, V.Undef, Lit(ref _sh[16], _ln[16], ((V)(3D))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(103.4)), ((V)(0D)), ((V)(33D)), ((V)(1.4)), ((V)(23D)), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[17], _ln[17], ((V)(3D))))), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(92D)), ((V)(11.2)), ((V)(22D)), ((V)(0.8)), ((V)(0.4)), ((V)("#3a3d48")), Lit(ref _sh[18], _ln[18], ((V)(1D)))), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(100D)), ((V)(11.2)), ((V)(22D)), ((V)(0.8)), ((V)(0.4)), ((V)("#3a3d48")), Lit(ref _sh[19], _ln[19], ((V)(1D)))), Call(disc_17, V.Undef, ((V)(0D)), ((V)(96.5)), ((V)(11D)), ((V)(5.2)), ((V)(1.2)), ((V)("#0b0c10")), Call(mt_30, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(16D))))), Call(disc_17, V.Undef, ((V)(0D)), ((V)(96.5)), ((V)(12.2)), ((V)(3.2)), ((V)(0.5)), ((V)("#e8fdff")), Call(em_34, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(14D))))), Call(disc_17, V.Undef, ((V)((-11D))), ((V)(101D)), ((V)(11D)), ((V)(1.1)), ((V)(0.5)), ((V)("#3bff6a")), Call(em_34, V.Undef)), Call(disc_17, V.Undef, ((V)((-8D))), ((V)(101D)), ((V)(11D)), ((V)(1.1)), ((V)(0.5)), ((V)("#ff3b3b")), Call(em_34, V.Undef)), Call(disc_17, V.Undef, ((V)((-5D))), ((V)(101D)), ((V)(11D)), ((V)(1.1)), ((V)(0.5)), ((V)("#3b8bff")), Call(em_34, V.Undef)), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(104D)), ((V)(0D)), ((V)(4.5)), ((V)(5D)), G_463, Call(mt_30, V.Undef, Lit(ref _sh[22], _ln[22], ((V)(12D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(109D)), ((V)(0D)), ((V)(1.3)), ((V)(20D)), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(8D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(126D)), ((V)(0D)), ((V)(3.2)), ((V)(3D)), G_463, Call(mt_30, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(10D))))));
}, 1, "", true), ref _ic475[56]);
SetC(D_466, "fx", Fn((V _arrowThis483, int _argc476, V c_482, V _a479, V _a480, V _a481, V[] _rest477) => {
IC[] _ic494 = _ic;
V p_484 = default;
V k_485 = default;
V o_486 = default;
Tup sc_487 = default;
double R_488 = 0;
V MB_489 = default;
JsStrBuf f_490 = null;
Tup fl_491 = default;
V un_492 = default;
double L_493 = 0;
p_484 = GetC(c_482, "p", ref _ic494[57]);
k_485 = GetC(c_482, "k", ref _ic494[58]);
o_486 = Call(p_484, V.Undef, ((V)(0D)), ((V)(96.5)), ((V)(12.8)));
sc_487 = CallT(p_484, V.Undef, ((V)(0D)), ((V)(SY_464)), ((V)(0D)));
R_488 = (SR_465 * ToNum(k_485));
MB_489 = Call(mball_47, V.Undef, sc_487.Get(0), sc_487.Get(1), ((V)(R_488)), Lit(ref _sh[29], _ln[29], ((V)(6D)), ((V)(20D)), ((V)(11D)), ((V)(0.08)), ((V)("#262a4c")), Arr(Lit(ref _sh[25], _ln[25], Call(nrm_44, V.Undef, ((V)((-0.6))), ((V)(0.55)), ((V)(0.6))), ((V)("#ffffff")), ((V)(24D)), ((V)(1.4))), Lit(ref _sh[26], _ln[26], Call(nrm_44, V.Undef, ((V)(0.7)), ((V)(0.2)), ((V)(0.68))), ((V)("#ff5a5a")), ((V)(14D)), ((V)(0.9))), Lit(ref _sh[27], _ln[27], Call(nrm_44, V.Undef, ((V)(0.05)), ((V)((-0.7))), ((V)(0.72))), ((V)("#3bff6a")), ((V)(14D)), ((V)(0.9))), Lit(ref _sh[28], _ln[28], Call(nrm_44, V.Undef, ((V)((-0.75))), ((V)((-0.25))), ((V)(0.6))), ((V)("#3b8bff")), ((V)(14D)), ((V)(0.9))))));
f_490 = JsStrBuf.Local("");
f_490.V(Call(fan_54, V.Undef, o_486, k_485, Lit(ref _sh[30], _ln[30], ((V)(7D)), ((V)((-40D))), ((V)(26D)), ((V)(104D)), ((V)(22D)), ((V)(3.2)), ((V)(1D)), ((V)(0D)), ((V)("1;1;1;0.15;1;1;0.15;1")), ((V)(3.2)))));
f_490.V(Call(fan_54, V.Undef, o_486, k_485, Lit(ref _sh[31], _ln[31], ((V)(7D)), ((V)(40D)), ((V)(26D)), ((V)(104D)), ((V)(22D)), ((V)(3.2)), ((V)(0D)), ((V)(1.6)), ((V)("1;0.15;1;1;1;0.15;1;1")), ((V)(3.2)))));
f_490.V(Call(fan_54, V.Undef, o_486, k_485, Lit(ref _sh[32], _ln[32], ((V)(4D)), ((V)((-96D))), ((V)(12D)), ((V)(78D)), ((V)(14D)), ((V)(2.2)), ((V)(4D)), ((V)(0.7)), ((V)("0;1;1;0;1;1")), ((V)(2.4)))));
f_490.V(Call(fan_54, V.Undef, o_486, k_485, Lit(ref _sh[33], _ln[33], ((V)(4D)), ((V)(96D)), ((V)(12D)), ((V)(78D)), ((V)(14D)), ((V)(2.2)), ((V)(3D)), ((V)(1.9)), ((V)("1;0;1;1;0;1")), ((V)(2.4)))));
f_490.V(Call(fan_54, V.Undef, o_486, k_485, Lit(ref _sh[34], _ln[34], ((V)(2D)), ((V)(0D)), ((V)(9D)), ((V)((((SY_464 - 96.5) - (SR_465 * 0.6)) * ToNum(GetC(X_9, "CA", ref _ic494[59]))))), ((V)(2D)), ((V)(0D)))));
f_490.V(Add(GetC(MB_489, "s", ref _ic494[60]), Call(specks_48, V.Undef, sc_487.Get(0), sc_487.Get(1), ((V)((R_488 * 2.6))), ((V)((R_488 * 1.15))), ((V)(18D)), GetC(MB_489, "T", ref _ic494[61]), RGB_53, ((V)((1.7 * ToNum(k_485)))))));
fl_491 = CallT(p_484, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(14D)));
un_492 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_19, V.Undef, fl_491.Get(0))).S("\" cy=\"").V(Call(f1_19, V.Undef, fl_491.Get(1))).S("\" rx=\"").V(Call(f1_19, V.Undef, ((V)((64D * ToNum(k_485)))))).S("\" ry=\"").V(Call(f1_19, V.Undef, ((V)((((64D * ToNum(k_485)) * ToNum(SA_39)) * 0.6))))).S("\" fill=\"").V(GetI(RGB_53, 1)).S("\" opacity=\"0.18\">").V(Call(an_26, V.Undef, ((V)("fill")), Call(cyc_45, V.Undef, RGB_53, ((V)(0D))), ((V)(4D)))).S("</ellipse>").End()));
L_493 = (108D * ToNum(k_485));
return Lit(ref _sh[35], _ln[35], Call(BLUR_28, V.Undef, ((V)("lzb")), ((V)(1.3))), un_492, ((V)(f_490.Str)), Call(bbOf_29, V.Undef, Arr(Arr(((V)((ToNum(GetI(o_486, 0)) - L_493))), ((V)((ToNum(GetI(o_486, 1)) - L_493)))), Arr(Add(GetI(o_486, 0), ((V)(L_493))), Add(GetI(o_486, 1), ((V)((30D * ToNum(k_485)))))), Arr(((V)((ToNum(sc_487.Get(0)) - (R_488 * 2.7)))), ((V)((ToNum(sc_487.Get(1)) - (R_488 * 1.3))))), Arr(Add(sc_487.Get(0), ((V)((R_488 * 2.7)))), Add(sc_487.Get(1), ((V)((R_488 * 1.3)))))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic475[62]);
return D_466;
return default;
}, 1, "", true), ref _ic271[63]);
jag_55 = Fn((V _arrowThis507, int _argc495, V a_501, V b_502, V bend_503, V R_504, V[] _rest496) => {
double dx_508 = 0;
double dy_509 = 0;
V L_510 = default;
double nx_511 = 0;
double ny_512 = 0;
double cx_513 = 0;
double cy_514 = 0;
JsStrBuf d_515 = null;
V n_505 = default;
V amp_506 = default;
n_505 = (_argc495 > 4 ? _rest496[0] : V.Undef);
amp_506 = (_argc495 > 5 ? _rest496[1] : V.Undef);
dx_508 = (ToNum(GetI(b_502, 0)) - ToNum(GetI(a_501, 0)));
dy_509 = (ToNum(GetI(b_502, 1)) - ToNum(GetI(a_501, 1)));
L_510 = (((V)(Hypot(dx_508, dy_509))) is var _t516 && Truthy(_t516) ? _t516 : ((V)(1D)));
nx_511 = ((-dy_509) / ToNum(L_510));
ny_512 = (dx_508 / ToNum(L_510));
cx_513 = ((ToNum(Add(GetI(a_501, 0), GetI(b_502, 0))) / 2D) + (nx_511 * ToNum(bend_503)));
cy_514 = ((ToNum(Add(GetI(a_501, 1), GetI(b_502, 1))) / 2D) + (ny_512 * ToNum(bend_503)));
d_515 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_23, V.Undef, a_501)).End());
{
double i_517 = 0;
i_517 = 1D;
while (true) {
if (!(Lt(((V)(i_517)), n_505))) break;
double t_519 = 0;
double x_520 = 0;
double y_521 = 0;
double j_522 = 0;
t_519 = (i_517 / ToNum(n_505));
x_520 = (((((1D - t_519) * (1D - t_519)) * ToNum(GetI(a_501, 0))) + (((2D * (1D - t_519)) * t_519) * cx_513)) + ((t_519 * t_519) * ToNum(GetI(b_502, 0))));
y_521 = (((((1D - t_519) * (1D - t_519)) * ToNum(GetI(a_501, 1))) + (((2D * (1D - t_519)) * t_519) * cy_514)) + ((t_519 * t_519) * ToNum(GetI(b_502, 1))));
j_522 = (((ToNum(Call(R_504, V.Undef)) - 0.5) * 2D) * ToNum(amp_506));
d_515.S("L").V(Call(f1_19, V.Undef, ((V)((x_520 + (nx_511 * j_522)))))).S(" ").V(Call(f1_19, V.Undef, ((V)((y_521 + (ny_512 * j_522))))));
i_517++;
}
}
return ((V)(JsStrBuf.Begin().S(d_515.Str).S("L").V(Call(P2_23, V.Undef, b_502)).End()));
return default;
}, 6, "", true);
bolt_56 = Fn((V _arrowThis535, int _argc523, V a_529, V b_530, V bend_531, V seed_532, V[] _rest524) => {
MC[] _mc550 = _mc;
IC[] _ic551 = _ic;
V R_536 = default;
V V_537 = default;
V vs_538 = default;
V dd_539 = default;
V k_533 = default;
V o_534 = default;
k_533 = (_argc523 > 4 ? _rest524[0] : V.Undef);
o_534 = (_argc523 > 5 ? _rest524[1] : V.Undef);
R_536 = Call(rng_21, V.Undef, seed_532);
V_537 = Call(rep_20, V.Undef, ((V)(4D)), Fn((V _arrowThis546, int _argc540, V _a542, V _a543, V _a544, V _a545, V[] _rest541) => {
IC[] _ic547 = _ic;
return Call(jag_55, V.Undef, a_529, b_530, ((V)((ToNum(bend_531) * (0.75 + (ToNum(Call(R_536, V.Undef)) * 0.5))))), R_536, (GetC(o_534, "n", ref _ic547[64]) is var _t548 && Truthy(_t548) ? _t548 : ((V)(9D))), ((V)((ToNum((GetC(o_534, "amp", ref _ic547[65]) is var _t549 && Truthy(_t549) ? _t549 : ((V)(3.5)))) * ToNum(k_533)))));
}, 0, "", true));
vs_538 = InvokeC(V_537, "join", ref _mc550[16], ((V)(";")));
dd_539 = (GetC(o_534, "dd", ref _ic551[66]) is var _t552 && Truthy(_t552) ? _t552 : ((V)(0.28)));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(anD_42, V.Undef, ((V)("opacity")), (GetC(o_534, "strike", ref _ic551[67]) is var _t553 && Truthy(_t553) ? _t553 : ((V)("1;0;1;1;0;1;0;0"))), (GetC(o_534, "sd", ref _ic551[68]) is var _t554 && Truthy(_t554) ? _t554 : ((V)(1.3))), GetC(o_534, "b", ref _ic551[69]))).S("<path d=\"").V(GetI(V_537, 0)).S("\" fill=\"none\" stroke=\"#b48cff\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)(((ToNum((GetC(o_534, "w", ref _ic551[70]) is var _t555 && Truthy(_t555) ? _t555 : ((V)(1D)))) * 2.6) * ToNum(k_533)))))).S("\" opacity=\"0.6\" filter=\"url(#hdb)\">").V(Call(anD_42, V.Undef, ((V)("d")), vs_538, dd_539, GetC(o_534, "b", ref _ic551[71]))).S("</path>").S("<path d=\"").V(GetI(V_537, 0)).S("\" fill=\"none\" stroke=\"#f6f0ff\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)(((ToNum((GetC(o_534, "w", ref _ic551[72]) is var _t556 && Truthy(_t556) ? _t556 : ((V)(1D)))) * 0.6) * ToNum(k_533)))))).S("\" stroke-linejoin=\"round\">").V(Call(anD_42, V.Undef, ((V)("d")), vs_538, dd_539, GetC(o_534, "b", ref _ic551[73]))).S("</path></g>").End()));
return default;
}, 6, "", true);
SetC(N_33, "holoDancer", Fn((V _arrowThis564, int _argc557, V S_563, V _a560, V _a561, V _a562, V[] _rest558) => {
IC[] _ic600 = _ic;
V CY_565 = default;
V LT_566 = default;
double TX_567 = 0;
double TZ_568 = 0;
double TY_569 = 0;
V D_570 = default;
CY_565 = ((V)("#7ff0ff"));
LT_566 = ((V)("#e8fdff"));
TX_567 = 44D;
TZ_568 = (-4D);
TY_569 = 57.5;
D_570 = Lit(ref _sh[36], _ln[36], ((V)(120D)), ((V)(50D)));
SetC(D_570, "build", Fn((V _arrowThis578, int _argc571, V P_577, V _a574, V _a575, V _a576, V[] _rest572) => {
MC[] _mc599 = _mc;
V o_579 = default;
o_579 = Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(4D)), ((V)("#1c1d22")), Call(mt_30, V.Undef, Lit(ref _sh[37], _ln[37], ((V)(24D))))), Call(arcW_16, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(26D)), ((V)(26D)), ((V)(1.2)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_36))), CY_565, Call(em_34, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(24D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(18D)), ((V)(4D)), ((V)("#2b2e36")), Call(mt_30, V.Undef, Lit(ref _sh[39], _ln[39], ((V)(22D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(12D)), ((V)(2D)), ((V)("#14151a")), Call(mt_30, V.Undef, Lit(ref _sh[40], _ln[40], ((V)(20D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(7D)), ((V)(1.6)), ((V)("#bfefff")), Call(cer_31, V.Undef, Lit(ref _sh[41], _ln[41], ((V)(18D)), ((V)(0.7))))), Call(ball_13, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(0D)), ((V)(3D)), CY_565, Call(em_34, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(4D)), ((V)(0.5))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc599[20], Fn((V _arrowThis587, int _argc580, V s_586, V _a583, V _a584, V _a585, V[] _rest581) => {
MC[] _mc589 = _mc;
double x_588 = 0;
x_588 = (ToNum(s_586) * TX_567);
InvokeC(o_579, "push", ref _mc589[17], Call(box_11, V.Undef, ((V)(x_588)), ((V)(0D)), ((V)(TZ_568)), ((V)(16D)), ((V)(6D)), ((V)(16D)), ((V)("#2b2e36")), Call(mt_30, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(2D))))), Call(cyl_12, V.Undef, ((V)(x_588)), ((V)(6D)), ((V)(TZ_568)), ((V)(4.2)), ((V)(38D)), ((V)("#c87a46")), Call(mt_30, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(14D))))));
Call(rep_20, V.Undef, ((V)(7D)), Fn((V _arrowThis597, int _argc590, V i_596, V _a593, V _a594, V _a595, V[] _rest591) => {
MC[] _mc598 = _mc;
return PushC(o_579, ref _mc598[18], Call(cyl_12, V.Undef, ((V)(x_588)), ((V)((9D + (ToNum(i_596) * 5D)))), ((V)(TZ_568)), ((V)(4.5)), ((V)(1D)), ((V)("#8a4f2c")), Call(mt_30, V.Undef, Lit(ref _sh[45], _ln[45], ((V)(14D))))));
}, 1, "", true));
InvokeC(o_579, "push", ref _mc589[19], Call(cyl_12, V.Undef, ((V)(x_588)), ((V)(44D)), ((V)(TZ_568)), ((V)(2D)), ((V)(3.4)), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[46], _ln[46], ((V)(10D))))), Call(ball_13, V.Undef, ((V)(x_588)), ((V)(46.6)), ((V)(TZ_568)), ((V)(10D)), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[47], _ln[47], ((V)(0.36)), ((V)(20D)), ((V)(1D))))), Call(cyl_12, V.Undef, ((V)(x_588)), ((V)(53D)), ((V)(TZ_568)), ((V)(0.7)), ((V)(3.4)), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(6D))))), Call(ball_13, V.Undef, ((V)(x_588)), ((V)(56D)), ((V)(TZ_568)), ((V)(1.5)), ((V)("#e9dcff")), Call(em_34, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(4D))))));
return default;
}, 1, "", true));
return o_579;
return default;
}, 1, "", true), ref _ic600[74]);
SetC(D_570, "fx", Fn((V _arrowThis608, int _argc601, V c_607, V _a604, V _a605, V _a606, V[] _rest602) => {
MC[] _mc663 = _mc;
IC[] _ic622 = _ic;
V p_609 = default;
V k_610 = default;
V ft_611 = default;
Tup ln_612 = default;
Tup top_613 = default;
V tL_614 = default;
V tR_615 = default;
V limb_616 = default;
V fig_617 = default;
JsStrBuf f_618 = null;
V brs_619 = default;
V un_620 = default;
V defs_621 = default;
p_609 = GetC(c_607, "p", ref _ic622[75]);
k_610 = GetC(c_607, "k", ref _ic622[76]);
ft_611 = Call(p_609, V.Undef, ((V)(0D)), ((V)(15D)), ((V)(0D)));
ln_612 = CallT(p_609, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)));
top_613 = CallT(p_609, V.Undef, ((V)(0D)), ((V)(84D)), ((V)(0D)));
tL_614 = Call(p_609, V.Undef, ((V)((-TX_567))), ((V)(TY_569)), ((V)(TZ_568)));
tR_615 = Call(p_609, V.Undef, ((V)(TX_567)), ((V)(TY_569)), ((V)(TZ_568)));
limb_616 = Fn((V _arrowThis632, int _argc623, V d_629, V pv_630, V vals_631, V _a628, V[] _rest624) => {
MC[] _mc641 = _mc;
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(atS_27, V.Undef, ((V)("rotate")), InvokeC(InvokeC(InvokeC(vals_631, "split", ref _mc641[21], ((V)(";"))), "map", ref _mc641[22], Fn((V _arrowThis640, int _argc633, V v_639, V _a636, V _a637, V _a638, V[] _rest634) => {
return ((V)(JsStrBuf.Begin().V(v_639).S(" ").V(pv_630).End()));
}, 1, "", true)), "join", ref _mc641[23], ((V)(";"))), ((V)(1.2)))).S("<path d=\"").V(d_629).S("\" fill=\"none\" stroke=\"").V(CY_565).S("\" stroke-width=\"3.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" opacity=\"0.75\"/><path d=\"").V(d_629).S("\" fill=\"none\" stroke=\"").V(LT_566).S("\" stroke-width=\"0.9\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>").End()));
}, 3, "", true);
fig_617 = ((V)(JsStrBuf.Begin().S("<g id=\"hdF\">").V(Call(atS_27, V.Undef, ((V)("rotate")), ((V)("-5 0 0;5 0 0;-5 0 0")), ((V)(2.4)))).S("<g>").V(Call(atS_27, V.Undef, ((V)("translate")), ((V)("0 0;0 -2.6;0 0;0 -2.6;0 0")), ((V)(1.2)))).V(Call(limb_616, V.Undef, ((V)("M-2 -26L-5 -13L-6 0")), ((V)("-2 -26")), ((V)("0;-14;0;6;0")))).V(Call(limb_616, V.Undef, ((V)("M2 -26L5 -13L6 0")), ((V)("2 -26")), ((V)("0;-6;0;14;0")))).V(Call(limb_616, V.Undef, ((V)("M5 -40L10 -32L12 -24")), ((V)("5 -40")), ((V)("-20;-70;-25;-135;-20")))).S("<ellipse cx=\"0\" cy=\"-33\" rx=\"6.4\" ry=\"9\" fill=\"").V(CY_565).S("\" fill-opacity=\"0.42\" stroke=\"").V(LT_566).S("\" stroke-width=\"0.9\"/><ellipse cx=\"0\" cy=\"-33\" rx=\"6.4\" ry=\"9\" fill=\"url(#hdS)\"/>").V(Call(limb_616, V.Undef, ((V)("M-5 -40L-10 -32L-12 -24")), ((V)("-5 -40")), ((V)("20;110;160;110;20")))).S("<g>").V(Call(atS_27, V.Undef, ((V)("rotate")), ((V)("-9 0 -44;9 0 -44;-9 0 -44")), ((V)(1.2)))).S("<circle cx=\"-5.2\" cy=\"-56\" r=\"2.7\" fill=\"").V(CY_565).S("\" fill-opacity=\"0.5\" stroke=\"").V(LT_566).S("\" stroke-width=\"0.8\"/><circle cx=\"5.2\" cy=\"-56\" r=\"2.7\" fill=\"").V(CY_565).S("\" fill-opacity=\"0.5\" stroke=\"").V(LT_566).S("\" stroke-width=\"0.8\"/>").S("<circle cx=\"0\" cy=\"-50\" r=\"6.8\" fill=\"").V(CY_565).S("\" fill-opacity=\"0.45\" stroke=\"").V(LT_566).S("\" stroke-width=\"0.9\"/><circle cx=\"0\" cy=\"-50\" r=\"6.8\" fill=\"url(#hdS)\"/><path d=\"M-3.4 -50.6q1-1.2 2 0M1.4 -50.6q1-1.2 2 0M-1.6 -47.4q1.6 1.4 3.2 0\" fill=\"none\" stroke=\"").V(LT_566).S("\" stroke-width=\"0.8\" stroke-linecap=\"round\"/></g>").S("</g></g>").End()));
f_618 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_19, V.Undef, ((V)((ToNum(ln_612.Get(0)) - (4D * ToNum(k_610))))))).S(" ").V(Call(f1_19, V.Undef, ln_612.Get(1))).S("L").V(Call(f1_19, V.Undef, ((V)((ToNum(top_613.Get(0)) - (26D * ToNum(k_610))))))).S(" ").V(Call(f1_19, V.Undef, top_613.Get(1))).S("L").V(Call(f1_19, V.Undef, Add(top_613.Get(0), ((V)((26D * ToNum(k_610))))))).S(" ").V(Call(f1_19, V.Undef, top_613.Get(1))).S("L").V(Call(f1_19, V.Undef, Add(ln_612.Get(0), ((V)((4D * ToNum(k_610))))))).S(" ").V(Call(f1_19, V.Undef, ln_612.Get(1))).S("Z\" fill=\"url(#hdC)\">").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.75;0.95;0.7")), ((V)(2.2)))).S("</path>").End());
f_618.S("<g>").V(Call(anD_42, V.Undef, ((V)("opacity")), ((V)("0.95;0.95;0.95;0.45;0.95;0.95;0.95;0.95;0.2;0.9")), ((V)(3.1)))).S("<g>").S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 0;").V(Call(f1_19, V.Undef, ((V)((1.4 * ToNum(k_610)))))).S(" 0;0 0;0 0;").V(Call(f1_19, V.Undef, ((V)(((-1D) * ToNum(k_610)))))).S(" 0;0 0\" dur=\"2.7s\" calcMode=\"discrete\" repeatCount=\"indefinite\"/>").S("<g transform=\"translate(").V(Call(P2_23, V.Undef, ft_611)).S(") scale(").V(Call(n4_22, V.Undef, k_610)).S(")\"><use href=\"#hdF\" filter=\"url(#hdg)\" opacity=\"0.7\"/>").V(fig_617).S("</g></g></g>");
Call(rep_20, V.Undef, ((V)(8D)), Fn((V _arrowThis649, int _argc642, V i_648, V _a645, V _a646, V _a647, V[] _rest643) => {
MC[] _mc653 = _mc;
double x_650 = 0;
Tup e0_651 = default;
V d_652 = default;
x_650 = (((ToNum(i_648) % 4D) - 1.5) * 10D);
e0_651 = CallT(p_609, V.Undef, ((V)(x_650)), ((V)(14D)), ((V)((NumTruthy((ToNum(i_648) % 2D)) ? 5D : (-5D)))));
d_652 = InvokeC(((V)((2.2 + ((ToNum(i_648) % 3D) * 0.5)))), "toFixed", ref _mc653[24], ((V)(1D)));
f_618.S("<circle cx=\"").V(Call(f1_19, V.Undef, e0_651.Get(0))).S("\" cy=\"").V(Call(f1_19, V.Undef, e0_651.Get(1))).S("\" r=\"").V(Call(f1_19, V.Undef, ((V)((0.7 * ToNum(k_610)))))).S("\" fill=\"#e8fdff\">").V(Call(an_26, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_19, V.Undef, e0_651.Get(1))).S(";").V(Call(f1_19, V.Undef, ((V)((ToNum(e0_651.Get(1)) - (66D * ToNum(k_610))))))).End())), d_652, ((V)(((-ToNum(i_648)) * 0.41))))).V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_652, ((V)(((-ToNum(i_648)) * 0.41))))).S("</circle>");
return default;
}, 1, "", true));
InvokeC(Arr(tL_614, tR_615), "forEach", ref _mc663[25], Fn((V _arrowThis662, int _argc654, V t_660, V i_661, V _a658, V _a659, V[] _rest655) => {
f_618.S("<circle cx=\"").V(Call(f1_19, V.Undef, GetI(t_660, 0))).S("\" cy=\"").V(Call(f1_19, V.Undef, GetI(t_660, 1))).S("\" r=\"").V(Call(f1_19, V.Undef, ((V)((6D * ToNum(k_610)))))).S("\" fill=\"#b48cff\" opacity=\"0.45\" filter=\"url(#hdb)\">").V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.25;0.6;0.3;0.55;0.25")), ((V)(0.9)), ((V)(((-ToNum(i_661)) * 0.3))))).V(Call(an_26, V.Undef, ((V)("r")), ((V)(JsStrBuf.Begin().V(Call(f1_19, V.Undef, ((V)((5D * ToNum(k_610)))))).S(";").V(Call(f1_19, V.Undef, ((V)((8D * ToNum(k_610)))))).S(";").V(Call(f1_19, V.Undef, ((V)((5D * ToNum(k_610)))))).End())), ((V)(1.3)), ((V)(((-ToNum(i_661)) * 0.4))))).S("</circle>");
return default;
}, 2, "", true));
f_618.V(Call(bolt_56, V.Undef, tL_614, tR_615, ((V)(((-34D) * ToNum(k_610)))), ((V)("hdx")), k_610, Lit(ref _sh[50], _ln[50], ((V)(14D)), ((V)(4D)), ((V)("1;0;1;1;0;0;0;1;0;0")), ((V)(1.6)), ((V)(1.2)))));
brs_619 = Arr(Arr(((V)((-1D))), ((V)((-26D))), ((V)((-14D)))), Arr(((V)((-1D))), ((V)((-14D))), ((V)((-26D)))), Arr(((V)((-1D))), ((V)((-30D))), ((V)(4D))), Arr(((V)(1D)), ((V)(26D)), ((V)((-14D)))), Arr(((V)(1D)), ((V)(14D)), ((V)((-26D)))), Arr(((V)(1D)), ((V)(30D)), ((V)(4D))));
InvokeC(brs_619, "forEach", ref _mc663[26], Fn((V _arrowThis678, int _argc664, V _a666, V i_670, V _a668, V _a669, V[] _rest665) => {
V t_679 = default;
V s_673 = default;
V dx_675 = default;
V dy_677 = default;
{ V _t671 = ListOf(_a666);
{ V _t672 = GetIdx(_t671, 0D);
s_673 = _t672; }
{ V _t674 = GetIdx(_t671, 1D);
dx_675 = _t674; }
{ V _t676 = GetIdx(_t671, 2D);
dy_677 = _t676; }
}
t_679 = (LtN(s_673, 0D) ? tL_614 : tR_615);
f_618.V(Call(bolt_56, V.Undef, t_679, Arr(Add(GetI(t_679, 0), ((V)((ToNum(dx_675) * ToNum(k_610))))), Add(GetI(t_679, 1), ((V)((ToNum(dy_677) * ToNum(k_610)))))), ((V)(((NumTruthy((ToNum(i_670) % 2D)) ? 5D : (-5D)) * ToNum(k_610)))), ((V)(JsStrBuf.Begin().S("hdb").V(i_670).End())), k_610, Lit(ref _sh[51], _ln[51], ((V)(6D)), ((V)(3D)), GetIdx(Arr(((V)("0;1;0;1;1;0;0")), ((V)("1;0;0;1;0;1;0")), ((V)("0;0;1;0;1;1;0"))), (ToNum(i_670) % 3D)), ((V)((1D + ((ToNum(i_670) % 3D) * 0.25)))), ((V)(((-ToNum(i_670)) * 0.17))), ((V)(0.8)))));
return default;
}, 2, "", true));
un_620 = ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_25, V.Undef, p_609, ((V)(4.4)))).S("\">").V(InvokeC(Call(rep_20, V.Undef, ((V)(3D)), Fn((V _arrowThis687, int _argc680, V j_686, V _a683, V _a684, V _a685, V[] _rest681) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"10\" ry=\"10\" fill=\"none\" stroke=\"#7ff0ff\" stroke-width=\"0.9\">").V(Call(an_26, V.Undef, ((V)("rx")), ((V)("10;34")), ((V)(2.4)), ((V)(((-ToNum(j_686)) * 0.8))))).V(Call(an_26, V.Undef, ((V)("ry")), ((V)("10;34")), ((V)(2.4)), ((V)(((-ToNum(j_686)) * 0.8))))).V(Call(an_26, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(2.4)), ((V)(((-ToNum(j_686)) * 0.8))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc663[27], ((V)("")))).S("</g>").End()));
defs_621 = ((V)(JsStrBuf.Begin().V(Add(Call(BLUR_28, V.Undef, ((V)("hdb")), ((V)(1.3))), Call(BLUR_28, V.Undef, ((V)("hdg")), ((V)(2.2))))).S("<linearGradient id=\"hdC\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8fe8ff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#8fe8ff\" stop-opacity=\"0.02\"/></linearGradient>").S("<pattern id=\"hdS\" width=\"4\" height=\"2.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"0.7\" fill=\"#ffffff\" opacity=\"0.35\"/><animateTransform attributeName=\"patternTransform\" type=\"translate\" values=\"0 0;0 -2.4\" dur=\"0.6s\" repeatCount=\"indefinite\"/></pattern>").End()));
return Lit(ref _sh[52], _ln[52], defs_621, un_620, ((V)(f_618.Str)), Call(bbOf_29, V.Undef, Arr(Arr(((V)((ToNum(GetI(tL_614, 0)) - (34D * ToNum(k_610))))), ((V)((ToNum(GetI(tL_614, 1)) - (30D * ToNum(k_610)))))), Arr(Add(GetI(tR_615, 0), ((V)((34D * ToNum(k_610))))), ((V)((ToNum(GetI(tR_615, 1)) - (30D * ToNum(k_610)))))), Arr(((V)((ToNum(Add(GetI(tL_614, 0), GetI(tR_615, 0))) / 2D))), ((V)((Min(ToNum(GetI(tL_614, 1)), ToNum(GetI(tR_615, 1))) - (40D * ToNum(k_610)))))), Arr(((V)((ToNum(top_613.Get(0)) - (28D * ToNum(k_610))))), top_613.Get(1)), Call(p_609, V.Undef, ((V)(0D)), ((V)(80D)), ((V)(0D)))), ((V)(4D))));
return default;
}, 1, "", true), ref _ic600[77]);
return D_570;
return default;
}, 1, "", true), ref _ic271[78]);
SetC(N_33, "ledCove", Fn((V _arrowThis695, int _argc688, V S_694, V _a691, V _a692, V _a693, V[] _rest689) => {
MC[] _mc705 = _mc;
IC[] _ic703 = _ic;
V pal_696 = default;
V mode_697 = default;
V vals_698 = default;
double W_699 = 0;
double Y_700 = 0;
V off_701 = default;
V flick_702 = default;
pal_696 = (GetC(S_694, "pal", ref _ic703[79]) is var _t704 && Truthy(_t704) ? _t704 : NE_35);
mode_697 = (Truthy(InvokeC(MODES_40, "includes", ref _mc705[28], GetC(S_694, "st", ref _ic703[81]))) ? GetC(S_694, "st", ref _ic703[80]) : ((V)("Wave")));
vals_698 = InvokeC(InvokeC(pal_696, "concat", ref _mc705[29], GetI(pal_696, 0)), "join", ref _mc705[30], ((V)(";")));
W_699 = 150D;
Y_700 = 58D;
off_701 = Fn((V _arrowThis713, int _argc706, V i_712, V _a709, V _a710, V _a711, V[] _rest707) => {
return ((V)((SEqS(mode_697, "Wave") ? ((-ToNum(i_712)) * 0.22) : (SEqS(mode_697, "Rainbow") ? (((-ToNum(i_712)) * 3D) / 12D) : (SEqS(mode_697, "Chase") ? ((-ToNum(i_712)) * 0.1) : 0D)))));
}, 1, "", true);
flick_702 = Fn((V _arrowThis721, int _argc714, V i_720, V _a717, V _a718, V _a719, V[] _rest715) => {
return (SEqS(mode_697, "Pulse") ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.25;1")), ((V)(1.6))) : (SEqS(mode_697, "Chase") ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.15;1")), ((V)(1.2)), Call(off_701, V.Undef, i_720)) : ((V)(""))));
}, 1, "", true);
return Lit(ref _sh[61], _ln[61], ((V)(176D)), ((V)(14D)), ((V)("wall")), Fn((V _arrowThis729, int _argc722, V P_728, V _a725, V _a726, V _a727, V[] _rest723) => {
return Arr(Call(slabX_15, V.Undef, ((V)(0D)), ((V)(Y_700)), ((V)(1D)), ((V)(W_699)), ((V)(12D)), ((V)(2D)), ((V)("#e4ded2")), Call(pt_32, V.Undef, Lit(ref _sh[53], _ln[53], ((V)(1D))))), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(Y_700)), ((V)(5D)), ((V)(W_699)), ((V)(2D)), ((V)(8D)), ((V)("#f1ece2")), Call(pt_32, V.Undef, Lit(ref _sh[54], _ln[54], ((V)(1D))))), Call(slabX_15, V.Undef, ((V)(0D)), ((V)((Y_700 + 2D))), ((V)(8.6)), ((V)(W_699)), ((V)(7D)), ((V)(1.6)), ((V)("#fbf8f2")), Call(pt_32, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(1D))))), Call(box_11, V.Undef, ((V)((((-W_699) / 2D) - 1D))), ((V)(Y_700)), ((V)(4.6)), ((V)(2.4)), ((V)(9D)), ((V)(8D)), ((V)("#e4ded2")), Call(pt_32, V.Undef, Lit(ref _sh[56], _ln[56], ((V)(1D))))), Call(box_11, V.Undef, ((V)(((W_699 / 2D) + 1D))), ((V)(Y_700)), ((V)(4.6)), ((V)(2.4)), ((V)(9D)), ((V)(8D)), ((V)("#e4ded2")), Call(pt_32, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(1D))))), Call(box_11, V.Undef, ((V)(((W_699 / 2D) + 11D))), ((V)((Y_700 - 2D))), ((V)(4D)), ((V)(13D)), ((V)(14D)), ((V)(7D)), ((V)("#2c2d31")), Call(mt_30, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(2D))))), Call(slabX_15, V.Undef, ((V)(((W_699 / 2D) + 4D))), ((V)((Y_700 + 4D))), ((V)(3D)), ((V)(6D)), ((V)(1D)), ((V)(1D)), ((V)("#2c2d31")), Lit(ref _sh[59], _ln[59], ((V)(1D)))));
}, 1, "build", true), Fn((V _arrowThis737, int _argc730, V c_736, V _a733, V _a734, V _a735, V[] _rest731) => {
IC[] _ic752 = _ic;
V p_738 = default;
V k_739 = default;
double NS_740 = 0;
double sw_741 = 0;
V defs_742 = default;
JsStrBuf wash_743 = null;
JsStrBuf fr_744 = null;
V un_745 = default;
double n_746 = 0;
JsStrBuf gl_747 = null;
JsStrBuf dt_748 = null;
V a_749 = default;
V b_750 = default;
JsStrBuf wh_751 = null;
p_738 = GetC(c_736, "p", ref _ic752[82]);
k_739 = GetC(c_736, "k", ref _ic752[83]);
NS_740 = 12D;
sw_741 = (W_699 / NS_740);
defs_742 = Add(Call(BLUR_28, V.Undef, ((V)("lcb")), ((V)(3D))), Call(BLUR_28, V.Undef, ((V)("lcg")), ((V)(0.9))));
wash_743 = new JsStrBuf("");
fr_744 = JsStrBuf.Local("");
Call(rep_20, V.Undef, ((V)(NS_740)), Fn((V _arrowThis760, int _argc753, V i_759, V _a756, V _a757, V _a758, V[] _rest754) => {
V gid_761 = default;
V sc_762 = default;
gid_761 = ((V)(JsStrBuf.Begin().S("lcw").V(i_759).End()));
sc_762 = Call(an_26, V.Undef, ((V)("stop-color")), vals_698, ((V)(3D)), Call(off_701, V.Undef, i_759));
defs_742 = ((V)(JsStrBuf.Begin().V(defs_742).S("<linearGradient id=\"").V(gid_761).S("\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"").V(GetI(pal_696, 0)).S("\" stop-opacity=\"0.9\">").V(sc_762).S("</stop><stop offset=\"0.4\" stop-color=\"").V(GetI(pal_696, 0)).S("\" stop-opacity=\"0.38\">").V(sc_762).S("</stop><stop offset=\"1\" stop-color=\"").V(GetI(pal_696, 0)).S("\" stop-opacity=\"0\"/></linearGradient>").End()));
wash_743.S("<rect x=\"").V(Call(f1_19, V.Undef, ((V)(((((-W_699) / 2D) + (ToNum(i_759) * sw_741)) - 1.5))))).S("\" y=\"0\" width=\"").V(Call(f1_19, V.Undef, ((V)((sw_741 + 3D))))).S("\" height=\"52\" fill=\"url(#").V(gid_761).S(")\">").V(Call(flick_702, V.Undef, i_759)).S("</rect>");
return default;
}, 1, "", true));
defs_742 = ((V)(JsStrBuf.Begin().V(defs_742).S("<linearGradient id=\"lcd\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(GetI(pal_696, 0)).S("\" stop-opacity=\"0.55\">").V(Call(an_26, V.Undef, ((V)("stop-color")), vals_698, ((V)(3D)))).S("</stop><stop offset=\"1\" stop-color=\"").V(GetI(pal_696, 0)).S("\" stop-opacity=\"0\"/></linearGradient>").End()));
un_745 = ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_24, V.Undef, p_738, ((V)((-0.3))), ((V)(((Y_700 + 12D) + 52D))))).S("\" filter=\"url(#lcb)\">").S(wash_743.Str).S("</g><g transform=\"").V(Call(plane_24, V.Undef, p_738, ((V)((-0.3))), ((V)(Y_700)))).S("\"><rect x=\"").V(Call(f1_19, V.Undef, ((V)(((-W_699) / 2D))))).S("\" y=\"0\" width=\"").N(W_699).S("\" height=\"12\" fill=\"url(#lcd)\" opacity=\"0.6\"/></g>").End()));
n_746 = 32D;
gl_747 = new JsStrBuf("");
dt_748 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(n_746)), Fn((V _arrowThis770, int _argc763, V i_769, V _a766, V _a767, V _a768, V[] _rest764) => {
double x_771 = 0;
Tup q_772 = default;
double j_773 = 0;
V fa_774 = default;
x_771 = ((((-W_699) / 2D) + 2.5) + ((ToNum(i_769) * (W_699 - 5D)) / (n_746 - 1D)));
q_772 = CallT(p_738, V.Undef, ((V)(x_771)), ((V)((Y_700 + 9.6))), ((V)(5.4)));
j_773 = ((ToNum(i_769) * NS_740) / n_746);
fa_774 = Add(Call(an_26, V.Undef, ((V)("fill")), vals_698, ((V)(3D)), Call(off_701, V.Undef, ((V)(j_773)))), Call(flick_702, V.Undef, ((V)(j_773))));
gl_747.S("<circle cx=\"").V(Call(f1_19, V.Undef, q_772.Get(0))).S("\" cy=\"").V(Call(f1_19, V.Undef, q_772.Get(1))).S("\" r=\"").V(Call(f1_19, V.Undef, ((V)((2.4 * ToNum(k_739)))))).S("\" fill=\"").V(GetIdx(pal_696, (ToNum(i_769) % ToNum(GetLen(pal_696))))).S("\">").V(fa_774).S("</circle>");
dt_748.S("<circle cx=\"").V(Call(f1_19, V.Undef, q_772.Get(0))).S("\" cy=\"").V(Call(f1_19, V.Undef, q_772.Get(1))).S("\" r=\"").V(Call(f1_19, V.Undef, ((V)((0.95 * ToNum(k_739)))))).S("\" fill=\"").V(GetIdx(pal_696, (ToNum(i_769) % ToNum(GetLen(pal_696))))).S("\">").V(fa_774).S("</circle><circle cx=\"").V(Call(f1_19, V.Undef, q_772.Get(0))).S("\" cy=\"").V(Call(f1_19, V.Undef, q_772.Get(1))).S("\" r=\"").V(Call(f1_19, V.Undef, ((V)((0.4 * ToNum(k_739)))))).S("\" fill=\"#ffffff\" opacity=\"0.85\"/>");
return default;
}, 1, "", true));
a_749 = Call(p_738, V.Undef, ((V)(((-W_699) / 2D))), ((V)((Y_700 + 9.1))), ((V)(9.5)));
b_750 = Call(p_738, V.Undef, ((V)((W_699 / 2D))), ((V)((Y_700 + 9.1))), ((V)(9.5)));
fr_744.S("<path d=\"M").V(Call(P2_23, V.Undef, a_749)).S("L").V(Call(P2_23, V.Undef, b_750)).S("\" stroke=\"").V(GetI(pal_696, 0)).S("\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((0.8 * ToNum(k_739)))))).S("\" opacity=\"0.75\">").V(Call(an_26, V.Undef, ((V)("stroke")), vals_698, ((V)(3D)))).S("</path><g filter=\"url(#lcg)\" opacity=\"0.7\">").S(gl_747.Str).S("</g>").S(dt_748.Str);
wh_751 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(6D)), Fn((V _arrowThis782, int _argc775, V i_781, V _a778, V _a779, V _a780, V[] _rest776) => {
double a0_783 = 0;
double a1_784 = 0;
double r_785 = 0;
a0_783 = ((((ToNum(i_781) / 6D) * 2D) * PI_36) - (PI_36 / 2D));
a1_784 = ((((ToNum(Add(i_781, ((V)(1D)))) / 6D) * 2D) * PI_36) - (PI_36 / 2D));
r_785 = 3.6;
wh_751.S("<path d=\"M0 0L").V(Call(f1_19, V.Undef, ((V)((FdLibm.Cos(a0_783) * r_785))))).S(" ").V(Call(f1_19, V.Undef, ((V)((FdLibm.Sin(a0_783) * r_785))))).S("A").N(r_785).S(" ").N(r_785).S(" 0 0 1 ").V(Call(f1_19, V.Undef, ((V)((FdLibm.Cos(a1_784) * r_785))))).S(" ").V(Call(f1_19, V.Undef, ((V)((FdLibm.Sin(a1_784) * r_785))))).S("Z\" fill=\"").V(GetK(NE_35, i_781)).S("\"/>");
return default;
}, 1, "", true));
fr_744.S("<g transform=\"").V(Call(plane_24, V.Undef, p_738, ((V)(7.6)), ((V)((Y_700 + 10.5))), ((V)(((W_699 / 2D) + 11D))))).S("\"><g transform=\"translate(0 4.8)\">").S(wh_751.Str).S("<circle r=\"1.5\" fill=\"#ffffff\"/><circle r=\"4.4\" fill=\"none\" stroke=\"").V(GetI(pal_696, 0)).S("\" stroke-width=\"0.7\">").V(Call(an_26, V.Undef, ((V)("stroke")), vals_698, ((V)(3D)))).S("</circle></g><rect x=\"-3.6\" y=\"10\" width=\"7.2\" height=\"1.4\" rx=\"0.7\" fill=\"#4a4d5a\"/></g>");
return Lit(ref _sh[60], _ln[60], defs_742, un_745, ((V)(fr_744.Str)), Call(bbOf_29, V.Undef, Arr(Call(p_738, V.Undef, ((V)((((-W_699) / 2D) - 4D))), ((V)((Y_700 + 66D))), ((V)(0D))), Call(p_738, V.Undef, ((V)(((W_699 / 2D) + 18D))), ((V)((Y_700 + 66D))), ((V)(0D))), Call(p_738, V.Undef, ((V)((((-W_699) / 2D) - 4D))), ((V)((Y_700 - 6D))), ((V)(10D))), Call(p_738, V.Undef, ((V)(((W_699 / 2D) + 18D))), ((V)((Y_700 - 6D))), ((V)(10D)))), ((V)(2D))));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic271[84]);
SetC(N_33, "ledShow", Fn((V _arrowThis793, int _argc786, V S_792, V _a789, V _a790, V _a791, V[] _rest787) => {
MC[] _mc805 = _mc;
IC[] _ic803 = _ic;
V pal_794 = default;
V mode_795 = default;
V vals_796 = default;
double TX_797 = 0;
double TH_798 = 0;
V HX_799 = default;
double RC_800 = 0;
V RR_801 = default;
V D_802 = default;
pal_794 = (GetC(S_792, "pal", ref _ic803[85]) is var _t804 && Truthy(_t804) ? _t804 : NE_35);
mode_795 = (Truthy(InvokeC(MODES_40, "includes", ref _mc805[31], GetC(S_792, "st", ref _ic803[87]))) ? GetC(S_792, "st", ref _ic803[86]) : ((V)("Wave")));
vals_796 = InvokeC(InvokeC(pal_794, "concat", ref _mc805[32], GetI(pal_794, 0)), "join", ref _mc805[33], ((V)(";")));
TX_797 = 84D;
TH_798 = 160D;
HX_799 = Arr(((V)((-54D))), ((V)((-18D))), ((V)(18D)), ((V)(54D)));
RC_800 = 84D;
RR_801 = Arr(((V)(54D)), ((V)(40D)), ((V)(26D)));
D_802 = Lit(ref _sh[62], _ln[62], ((V)(190D)), ((V)(44D)));
SetC(D_802, "build", Fn((V _arrowThis813, int _argc806, V P_812, V _a809, V _a810, V _a811, V[] _rest807) => {
MC[] _mc852 = _mc;
V o_814 = default;
o_814 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc852[39], Fn((V _arrowThis822, int _argc815, V s_821, V _a818, V _a819, V _a820, V[] _rest816) => {
MC[] _mc824 = _mc;
double x_823 = 0;
x_823 = (ToNum(s_821) * TX_797);
PushC(o_814, ref _mc824[34], Call(box_11, V.Undef, ((V)(x_823)), ((V)(0D)), ((V)(0D)), ((V)(18D)), ((V)(5D)), ((V)(24D)), ((V)("#2c2d31")), Call(mt_30, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(2D))))));
InvokeC(Arr(((V)((-5D))), ((V)(5D))), "forEach", ref _mc824[37], Fn((V _arrowThis832, int _argc825, V dx_831, V _a828, V _a829, V _a830, V[] _rest826) => {
MC[] _mc842 = _mc;
return InvokeC(Arr(((V)((-5D))), ((V)(5D))), "forEach", ref _mc842[36], Fn((V _arrowThis840, int _argc833, V dz_839, V _a836, V _a837, V _a838, V[] _rest834) => {
MC[] _mc841 = _mc;
return PushC(o_814, ref _mc841[35], Call(cyl_12, V.Undef, Add(((V)(x_823)), dx_831), ((V)(5D)), dz_839, ((V)(1.1)), ((V)((TH_798 - 5D))), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(6D))))));
}, 1, "", true));
}, 1, "", true));
Call(rep_20, V.Undef, ((V)(8D)), Fn((V _arrowThis850, int _argc843, V i_849, V _a846, V _a847, V _a848, V[] _rest844) => {
MC[] _mc851 = _mc;
return PushC(o_814, ref _mc851[38], Call(box_11, V.Undef, ((V)(x_823)), ((V)((14D + (ToNum(i_849) * 19D)))), ((V)(0D)), ((V)(11D)), ((V)(1.2)), ((V)(11D)), CH_37, Call(mt_30, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(0D))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_814, "push", ref _mc852[40], Call(slabX_15, V.Undef, ((V)(0D)), ((V)(TH_798)), ((V)(0D)), ((V)(((2D * TX_797) + 14D))), ((V)(8D)), ((V)(11D)), ((V)("#3a3c48")), Call(mt_30, V.Undef, Lit(ref _sh[66], _ln[66], ((V)(1D))))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(14D)), ((V)((-11D))), ((V)(150D)), ((V)(134D)), ((V)(3D)), ((V)("#0e0f14")), Call(mt_30, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(3D))))));
InvokeC(HX_799, "forEach", ref _mc852[42], Fn((V _arrowThis860, int _argc853, V x_859, V _a856, V _a857, V _a858, V[] _rest854) => {
MC[] _mc861 = _mc;
return InvokeC(o_814, "push", ref _mc861[41], Call(box_11, V.Undef, x_859, ((V)((TH_798 - 7D))), ((V)(5D)), ((V)(9D)), ((V)(7D)), ((V)(9D)), ((V)("#1e2028")), Call(mt_30, V.Undef, Lit(ref _sh[68], _ln[68], ((V)(2D))))), Call(disc_17, V.Undef, x_859, ((V)((TH_798 - 3.5))), ((V)(9.5)), ((V)(2.1)), ((V)(0.6)), ((V)("#e8fdff")), Call(em_34, V.Undef)));
}, 1, "", true));
return o_814;
return default;
}, 1, "", true), ref _ic803[88]);
SetC(D_802, "fx", Fn((V _arrowThis869, int _argc862, V c_868, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc908 = _mc;
IC[] _ic887 = _ic;
V p_870 = default;
V k_871 = default;
JsStrBuf un_872 = null;
V f_873 = default;
double nx_874 = 0;
double ny_875 = 0;
double cw_876 = 0;
double chh_877 = 0;
JsStrBuf g_878 = null;
V z0_879 = default;
V zr_880 = default;
JsStrBuf rg_881 = null;
JsStrBuf rgG_882 = null;
double cm_883 = 0;
V ends_884 = default;
JsStrBuf tz_885 = null;
Tup fl_886 = default;
p_870 = GetC(c_868, "p", ref _ic887[89]);
k_871 = GetC(c_868, "k", ref _ic887[90]);
un_872 = JsStrBuf.Local("");
f_873 = ((V)(""));
nx_874 = 15D;
ny_875 = 13D;
cw_876 = 9.6;
chh_877 = 9.8;
g_878 = JsStrBuf.Local("");
{
double j_888 = 0;
j_888 = 0D;
while (true) {
if (!((j_888 < ny_875))) break;
{
double i_890 = 0;
i_890 = 0D;
while (true) {
if (!((i_890 < nx_874))) break;
double dc_892 = 0;
double b_893 = 0;
dc_892 = Hypot((i_890 - ((nx_874 - 1D) / 2D)), ((j_888 - ((ny_875 - 1D) / 2D)) * 1.05));
b_893 = (SEqS(mode_795, "Wave") ? ((-dc_892) * 0.3) : (SEqS(mode_795, "Rainbow") ? ((-(i_890 + j_888)) * 0.14) : (SEqS(mode_795, "Chase") ? ((-i_890) * 0.12) : 0D)));
g_878.S("<rect x=\"").V(Call(f1_19, V.Undef, ((V)((((((-nx_874) * cw_876) / 2D) + (i_890 * cw_876)) + 0.8))))).S("\" y=\"").V(Call(f1_19, V.Undef, ((V)(((j_888 * chh_877) + 0.8))))).S("\" width=\"").V(Call(f1_19, V.Undef, ((V)((cw_876 - 1.6))))).S("\" height=\"").V(Call(f1_19, V.Undef, ((V)((chh_877 - 1.6))))).S("\" rx=\"1.4\" fill=\"").V(GetIdx(pal_794, ((i_890 + j_888) % ToNum(GetLen(pal_794))))).S("\">").V(Call(an_26, V.Undef, ((V)("fill")), vals_796, ((V)(3D)), ((V)(b_893)))).V((SEqS(mode_795, "Pulse") ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(1.2)), ((V)(((-((i_890 + j_888) % 2D)) * 0.6)))) : (SEqS(mode_795, "Chase") ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.15;0.15;1")), ((V)(1.5)), ((V)(b_893))) : Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.55;1")), ((V)(2.2)), ((V)(b_893)))))).S("</rect>");
i_890++;
}
}
j_888++;
}
}
f_873 = ((V)(JsStrBuf.Begin().V(f_873).S("<g transform=\"").V(Call(plane_24, V.Undef, p_870, ((V)((-9.4))), ((V)(((14D + 134D) - 4D))))).S("\" opacity=\"0.88\"><g filter=\"url(#lsg)\" opacity=\"0.55\">").S(g_878.Str).S("</g>").S(g_878.Str).S("</g>").End()));
z0_879 = Call(p_870, V.Undef, ((V)(0D)), ((V)(TH_798)), ((V)(6D)));
zr_880 = Call(p_870, V.Undef, ((V)(0D)), Add(((V)(RC_800)), GetI(RR_801, 0)), ((V)(6D)));
f_873 = ((V)(JsStrBuf.Begin().V(f_873).S("<path d=\"M").V(Call(P2_23, V.Undef, z0_879)).S("L").V(Call(P2_23, V.Undef, zr_880)).S("\" stroke=\"#9aa3a8\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((0.5 * ToNum(k_871)))))).S("\"/>").End()));
rg_881 = new JsStrBuf("");
rgG_882 = new JsStrBuf("");
InvokeC(RR_801, "forEach", ref _mc908[43], Fn((V _arrowThis902, int _argc894, V r_900, V i_901, V _a898, V _a899, V[] _rest895) => {
double L_903 = 0;
V ca_904 = default;
V da_905 = default;
V dan_906 = default;
V op_907 = default;
L_903 = ((2D * PI_36) * ToNum(r_900));
ca_904 = Call(an_26, V.Undef, ((V)("stroke")), vals_796, ((V)(3D)), ((V)((SEqS(mode_795, "Rainbow") ? (-ToNum(i_901)) : ((-ToNum(i_901)) * 0.3)))));
da_905 = ((V)((SEqS(mode_795, "Chase") ? JsStrBuf.Begin().S(" stroke-dasharray=\"").V(Call(f1_19, V.Undef, ((V)(((L_903 / 12D) * 0.62))))).S(" ").V(Call(f1_19, V.Undef, ((V)(((L_903 / 12D) * 0.38))))).S("\"").End() : "")));
dan_906 = (SEqS(mode_795, "Chase") ? Call(an_26, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;").S((NumTruthy((ToNum(i_901) % 2D)) ? "" : "-")).V(Call(f1_19, V.Undef, ((V)((L_903 / 6D))))).End())), ((V)(1.6))) : ((V)("")));
op_907 = (SEqS(mode_795, "Pulse") ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(1.2)), ((V)(((-ToNum(i_901)) * 0.25)))) : (SEqS(mode_795, "Wave") ? Call(an_26, V.Undef, ((V)("opacity")), ((V)("1;0.45;1")), ((V)(1.8)), ((V)(((-ToNum(i_901)) * 0.4)))) : ((V)(""))));
rgG_882.S("<circle r=\"").V(r_900).S("\" fill=\"none\" stroke=\"").V(GetIdx(pal_794, (ToNum(i_901) % ToNum(GetLen(pal_794))))).S("\" stroke-width=\"5\"").V(da_905).S(">").V(ca_904).V(dan_906).V(op_907).S("</circle>");
rg_881.S("<circle r=\"").V(r_900).S("\" fill=\"none\" stroke=\"").V(GetIdx(pal_794, (ToNum(i_901) % ToNum(GetLen(pal_794))))).S("\" stroke-width=\"2\"").V(da_905).S(">").V(ca_904).V(dan_906).V(op_907).S("</circle><circle r=\"").V(r_900).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.8\"").V(da_905).S(">").V(dan_906).V(op_907).S("</circle>");
return default;
}, 2, "", true));
cm_883 = ((2D * PI_36) * ToNum(GetI(RR_801, 0)));
rg_881.S("<circle r=\"").V(GetI(RR_801, 0)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-dasharray=\"").V(Call(f1_19, V.Undef, ((V)((cm_883 * 0.07))))).S(" ").V(Call(f1_19, V.Undef, ((V)((cm_883 * 0.93))))).S("\">").V(Call(an_26, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;").V(Call(f1_19, V.Undef, ((V)((-cm_883))))).End())), ((V)(2.4)))).S("</circle>");
rg_881.S("<circle r=\"").V(GetI(RR_801, 2)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-dasharray=\"").V(Call(f1_19, V.Undef, ((V)((((2D * PI_36) * ToNum(GetI(RR_801, 2))) * 0.1))))).S(" ").V(Call(f1_19, V.Undef, ((V)((((2D * PI_36) * ToNum(GetI(RR_801, 2))) * 0.9))))).S("\">").V(Call(an_26, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;").V(Call(f1_19, V.Undef, ((V)(((2D * PI_36) * ToNum(GetI(RR_801, 2))))))).End())), ((V)(1.8)))).S("</circle>");
f_873 = ((V)(JsStrBuf.Begin().V(f_873).S("<g transform=\"").V(Call(plane_24, V.Undef, p_870, ((V)(6D)), ((V)(RC_800)))).S("\"><g filter=\"url(#lsg)\" opacity=\"0.6\">").S(rgG_882.Str).S("</g>").S(rg_881.Str).S("</g>").End()));
ends_884 = Arr();
InvokeC(HX_799, "forEach", ref _mc908[45], Fn((V _arrowThis917, int _argc909, V x_915, V i_916, V _a913, V _a914, V[] _rest910) => {
MC[] _mc928 = _mc;
V o_918 = default;
V cols_919 = default;
o_918 = Call(p_870, V.Undef, x_915, ((V)((TH_798 - 3.5))), ((V)(10.2)));
cols_919 = Call(rep_20, V.Undef, GetLen(pal_794), Fn((V _arrowThis927, int _argc920, V m_926, V _a923, V _a924, V _a925, V[] _rest921) => {
return GetIdx(pal_794, (ToNum(Add(m_926, i_916)) % ToNum(GetLen(pal_794))));
}, 1, "", true));
f_873 = Add(f_873, Call(fan_54, V.Undef, o_918, k_871, Lit(ref _sh[69], _ln[69], ((V)(4D)), ((V)((180D + ((ToNum(i_916) - 1.5) * 14D)))), ((V)(20D)), ((V)(116D)), ((V)(18D)), ((V)((2.4 + (ToNum(i_916) * 0.35)))), ((V)((ToNum(i_916) * 0.6))), cols_919, ((V)(3D)), ((V)((NumTruthy((ToNum(i_916) % 2D)) ? "1;1;0;1;1;0" : "1;0;1;1;0;1"))), ((V)(2.6)))));
InvokeC(ends_884, "push", ref _mc928[44], Arr(((V)((ToNum(GetI(o_918, 0)) - (66D * ToNum(k_871))))), Add(GetI(o_918, 1), ((V)((118D * ToNum(k_871)))))), Arr(Add(GetI(o_918, 0), ((V)((66D * ToNum(k_871))))), Add(GetI(o_918, 1), ((V)((118D * ToNum(k_871)))))));
return default;
}, 2, "", true));
tz_885 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc908[46], Fn((V _arrowThis936, int _argc929, V s_935, V _a932, V _a933, V _a934, V[] _rest930) => {
JsStrBuf d_937 = null;
d_937 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(16D)), Fn((V _arrowThis945, int _argc938, V i_944, V _a941, V _a942, V _a943, V[] _rest939) => {
V q_946 = default;
q_946 = Call(p_870, V.Undef, ((V)(((ToNum(s_935) * TX_797) + (NumTruthy((ToNum(i_944) % 2D)) ? 5D : (-5D))))), ((V)((6D + (ToNum(i_944) * 9.6)))), ((V)(5.3)));
d_937.S((Truthy(i_944) ? "L" : "M")).V(Call(P2_23, V.Undef, q_946));
return default;
}, 1, "", true));
tz_885.S("<path d=\"").S(d_937.Str).S("\" fill=\"none\" stroke=\"").V(CH_37).S("\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((0.6 * ToNum(k_871)))))).S("\"/>");
return default;
}, 1, "", true));
{
JsStrBuf d_947 = null;
d_947 = new JsStrBuf("");
Call(rep_20, V.Undef, ((V)(36D)), Fn((V _arrowThis955, int _argc948, V i_954, V _a951, V _a952, V _a953, V[] _rest949) => {
V q_956 = default;
q_956 = Call(p_870, V.Undef, ((V)((((-TX_797) - 6D) + ((ToNum(i_954) * ((2D * TX_797) + 12D)) / 35D)))), ((V)((TH_798 + (NumTruthy((ToNum(i_954) % 2D)) ? 7D : 1D)))), ((V)(5.6)));
d_947.S((Truthy(i_954) ? "L" : "M")).V(Call(P2_23, V.Undef, q_956));
return default;
}, 1, "", true));
tz_885.S("<path d=\"").S(d_947.Str).S("\" fill=\"none\" stroke=\"#6a6f80\" stroke-width=\"").V(Call(f1_19, V.Undef, ((V)((0.5 * ToNum(k_871)))))).S("\"/>");
}
f_873 = ((V)(JsStrBuf.Begin().S(tz_885.Str).V(f_873).End()));
fl_886 = CallT(p_870, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(22D)));
un_872.S("<ellipse cx=\"").V(Call(f1_19, V.Undef, fl_886.Get(0))).S("\" cy=\"").V(Call(f1_19, V.Undef, fl_886.Get(1))).S("\" rx=\"").V(Call(f1_19, V.Undef, ((V)((96D * ToNum(k_871)))))).S("\" ry=\"").V(Call(f1_19, V.Undef, ((V)((((96D * ToNum(k_871)) * ToNum(SA_39)) * 0.55))))).S("\" fill=\"").V(GetI(pal_794, 0)).S("\" opacity=\"0.22\">").V(Call(an_26, V.Undef, ((V)("fill")), vals_796, ((V)(3D)))).S("</ellipse>");
return Lit(ref _sh[70], _ln[70], Add(Call(BLUR_28, V.Undef, ((V)("lzb")), ((V)(1.2))), Call(BLUR_28, V.Undef, ((V)("lsg")), ((V)(2.2)))), ((V)(un_872.Str)), f_873, Call(bbOf_29, V.Undef, InvokeC(ends_884, "concat", ref _mc908[47], Arr(Call(p_870, V.Undef, ((V)(((-TX_797) - 10D))), ((V)((TH_798 + 10D))), ((V)(0D))), Call(p_870, V.Undef, ((V)((TX_797 + 10D))), ((V)((TH_798 + 10D))), ((V)(0D))))), ((V)(2D))));
return default;
}, 1, "", true), ref _ic803[91]);
return D_802;
return default;
}, 1, "", true), ref _ic271[92]);
draw3_57 = GetC(RD_8, "draw", ref _ic271[93]);
SetC(RD_8, "draw", Fn((V _arrowThis965, int _argc957, V r_963, V o_964, V _a961, V _a962, V[] _rest958) => {
MC[] _mc973 = _mc;
IC[] _ic967 = _ic;
V res_966 = default;
res_966 = Call(draw3_57, V.Undef, r_963, o_964);
if (Truthy(((!(Truthy(res_966)) ? V.True : V.False) is var _t968 && Truthy(_t968) ? _t968 : GetC(res_966, "_p4", ref _ic967[94])))) {
return res_966;
}
SetC(res_966, "_p4", ((V)(1D)), ref _ic967[95]);
try {
V f_969 = default;
f_969 = (GetC(r_963, "s4", ref _ic967[96]) is var _t970 && !Truthy(_t970) ? _t970 : GetK(SURF4_52, GetC(r_963, "s4", ref _ic967[97])));
if (Truthy((f_969 is var _t971 && !Truthy(_t971) ? _t971 : GetC(res_966, "surf", ref _ic967[98])))) {
V A_972 = default;
A_972 = Call(f_969, V.Undef);
SetC(res_966, "vb", GetC(A_972, "vb", ref _ic967[99]), ref _ic967[100]);
SetC(res_966, "svg", InvokeC(RD_8, "svgDoc", ref _mc973[48], GetC(A_972, "vb", ref _ic967[101]), Arr(), GetC(A_972, "body", ref _ic967[102])), ref _ic967[103]);
SetC(res_966, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic967[106]), V.Undef, GetC(res_966, "svg", ref _ic967[105]))).End())), ref _ic967[107]);
}
} catch (System.Exception _ex974) {
V e_975 = default;
e_975 = Caught(_ex974);
InvokeC(GV("console", ref _ic967[109]), "warn", ref _mc973[49], ((V)("reno plus4")), GetC(r_963, "id", ref _ic967[108]), e_975);
}
return res_966;
return default;
}, 2, "", true), ref _ic271[110]);
SetC(RD_8, "SET4", Lit(ref _sh[77], _ln[77], Lit(ref _sh[71], _ln[71], ((V)("foil")), ((V)("Soft glow")), ((V)("A small crumpled tin-foil ball on a string, lit by one clip-on blue party bulb. It just glows."))), Lit(ref _sh[72], _ln[72], ((V)("mirror")), ((V)("Spinning ball")), ((V)("A bigger glass mirror ball that turns on its motor under a strong pinspot. Light rays and sparkles circle the room as it spins."))), Lit(ref _sh[73], _ln[73], ((V)("laserSphere")), ((V)("Laser show")), ((V)("An RGB laser projector fires sweeping beam fans in changing colours. The giant mirror sphere above it spins and throws coloured sparkles round the room."))), Lit(ref _sh[74], _ln[74], ((V)("holoDancer")), ((V)("Live hologram")), ((V)("A hologram dancer grooves on the emitter with a glitchy flicker, while two plasma coils throw lightning across the stage."))), Lit(ref _sh[75], _ln[75], ((V)("ledCove")), ((V)("An LED strip hidden in a wall cove washes the wall with colour. Pick a colour set and a pattern."))), Lit(ref _sh[76], _ln[76], ((V)("ledShow")), ((V)("A truss arch with a pixel wall, three halo rings and four sweeping laser heads, all in one colour set and pattern.")))), ref _ic271[111]);
edit3_58 = GetC(RD_8, "edit", ref _ic271[112]);
SetC(RD_8, "edit", Fn((V _arrowThis983, int _argc976, V rows_982, V _a979, V _a980, V _a981, V[] _rest977) => {
MC[] _mc993 = _mc;
return InvokeC(Call(edit3_58, V.Undef, rows_982), "map", ref _mc993[50], Fn((V _arrowThis991, int _argc984, V r_990, V _a987, V _a988, V _a989, V[] _rest985) => {
IC[] _ic992 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET4", ref _ic992[115]), GetC(r_990, "id", ref _ic992[116]))) ? Object_assign(NewObj(0).V, r_990, GetK(GetC(RD_8, "SET4", ref _ic992[113]), GetC(r_990, "id", ref _ic992[114]))) : r_990);
}, 1, "", true));
}, 1, "", true), ref _ic271[117]);
SetC(RD_8, "PLUS4", ((V)(1D)), ref _ic271[118]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
