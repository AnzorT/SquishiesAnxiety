// reno-plus21.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus21_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(333);
_mc = NewMC(200);
_sh = new Shape[50];
_ln = new string[][] {
new string[] { "mat", "tpat", "gl", "olw", "olo", "olc", "edge" },
new string[] { "mat", "pat", "olw", "olo" },
new string[] { "x", "y", "z", "q" },
new string[] { "back", "l", "r", "lip", "wb" },
new string[] { "pop", "cove", "beam", "med", "vault" },
new string[] { "pop", "cove", "beam", "med", "vault" },
new string[] { "pop", "cove", "beam", "med", "vault" },
new string[] { "x", "y", "rx", "ry" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "mat", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "olw" },
new string[] { "r2", "olw" },
new string[] { "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "op" },
new string[] { "q", "s" },
new string[] { "mat", "olw" },
new string[] { "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "y", "r", "n", "h" },
new string[] { "y", "r", "n", "h" },
new string[] { "y", "r", "n", "h" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "q", "s" },
new string[] { "mat", "olw" },
new string[] { "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "zs", "mount", "build" },
new string[] { "q", "s", "A", "T", "b" },
new string[] { "q", "s" },
new string[] { "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "svg", "room" },
new string[] { "c21", "live", "note" },
new string[] { "c21", "live", "note" },
new string[] { "c21", "note" },
new string[] { "c21", "note" },
new string[] { "c21", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "LIV-009", "LIV-029", "LIV-049", "LIV-069", "LIV-089", "LIV-018", "LIV-038", "LIV-058", "LIV-078", "LIV-098" },
new string[] { "CEIL21", "band", "mould", "mkV" }
};
Call(Named(boot_679 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic672 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V shade_11 = default;
V N_12 = default;
double PI_13 = 0;
V H_14 = default;
V cam_15 = default;
V rng_16 = default;
V an_17 = default;
V at_18 = default;
V SPL_19 = default;
V f1_20 = default;
V n4_21 = default;
V rep_22 = default;
V P2_23 = default;
V DEF11_24 = default;
V zsort_25 = default;
V box3_26 = default;
V cyl3_27 = default;
V sph_28 = default;
V mkV_29 = default;
V FRM_30 = default;
V E_31 = default;
V lo_32 = default;
V dot_33 = default;
V band_34 = default;
V mould_35 = default;
V trim_36 = default;
V light_37 = default;
V doc_38 = default;
V blots_39 = default;
V web_40 = default;
V cPop_41 = default;
V cCove_42 = default;
V cBeam_43 = default;
V cMed_44 = default;
V cVault_45 = default;
V WALLC_46 = default;
V CBASE_47 = default;
V CEIL21_48 = default;
V cardOf_49 = default;
V DEF21_50 = default;
V glow_51 = default;
V ring_52 = default;
V swing_53 = default;
V FLK_54 = default;
V ellOf_55 = default;
V draw20_56 = default;
V MEMO_57 = default;
V edit20_58 = default;
if (_self1.IsNullish) _self1 = GlobalV;
cPop_41 = Fn((V _self59, int _argc60, V G_66, V _a63, V _a64, V _a65, V[] _rest61) => {
MC[] _mc96 = _mc;
IC[] _ic76 = _ic;
V R_67 = default;
JsStrBuf s_68 = null;
V T0_69 = default;
JsStrBuf a_70 = null;
JsStrBuf b_71 = null;
V tile_72 = default;
double NB_73 = 0;
JsStrBuf pd_74 = null;
V stain_75 = default;
if (_self59.IsNullish) _self59 = GlobalV;
R_67 = Call(rng_16, V.Undef, ((V)("pop21")));
s_68 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_66, "tr", ref _ic76[0])), "\" fill=\"#e6dbbd\"/>")).V(Call(blots_39, V.Undef, G_66, ((V)("pop21b")), ((V)(10D)), Arr(((V)("#d6c493")), ((V)("#f3ebd5")), ((V)("#dccb9f"))), ((V)(0.55)), ((V)(40D)))).End());
T0_69 = Call(rng_16, V.Undef, ((V)("popT")));
a_70 = new JsStrBuf("");
b_71 = new JsStrBuf("");
{
double i_77 = 0;
i_77 = 0D;
while (true) {
if (!((i_77 < 46D))) break;
double x_79 = 0;
double y_80 = 0;
double r_81 = 0;
x_79 = (ToNum(Call(T0_69, V.Undef)) * 20D);
y_80 = (ToNum(Call(T0_69, V.Undef)) * 20D);
r_81 = (0.7 + (ToNum(Call(T0_69, V.Undef)) * 0.8));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(20D)), ((V)(0D))), Arr(((V)((-20D))), ((V)(0D))), Arr(((V)(0D)), ((V)(20D))), Arr(((V)(0D)), ((V)((-20D))))), "forEach", ref _mc96[0], Fn((V _arrowThis93, int _argc82, V _a84, V _a85, V _a86, V _a87, V[] _rest83) => {
V X2_94 = default;
V Y2_95 = default;
V dx_90 = default;
V dy_92 = default;
{ V _t88 = ListOf(_a84);
{ V _t89 = GetIdx(_t88, 0D);
dx_90 = _t89; }
{ V _t91 = GetIdx(_t88, 1D);
dy_92 = _t91; }
}
X2_94 = Add(((V)(x_79)), dx_90);
Y2_95 = Add(((V)(y_80)), dy_92);
if ((((LtN(X2_94, ((-2D) * r_81)) || GtN(X2_94, (20D + (2D * r_81)))) || LtN(Y2_95, ((-2D) * r_81))) || GtN(Y2_95, (20D + (2D * r_81))))) {
return default;
}
a_70.V(Call(dot_33, V.Undef, Add(X2_94, ((V)((0.32 * r_81)))), Add(Y2_95, ((V)((0.28 * r_81)))), ((V)(r_81)), ((V)(r_81))));
b_71.V(Call(dot_33, V.Undef, ((V)((ToNum(X2_94) - (0.2 * r_81)))), ((V)((ToNum(Y2_95) - (0.2 * r_81)))), ((V)((r_81 * 0.66))), ((V)((r_81 * 0.66)))));
return default;
}, 1, "", true));
i_77++;
}
}
tile_72 = ((V)(string.Concat("<path d=\"", a_70.Str, "\" fill=\"#c2af82\" opacity=\"0.62\"/><path d=\"", b_71.Str, "\" fill=\"#faf5e6\" opacity=\"0.92\"/>")));
NB_73 = 9D;
pd_74 = JsStrBuf.Local("");
{
double j_97 = 0;
j_97 = 0D;
while (true) {
if (!((j_97 < NB_73))) break;
double t0_99 = 0;
double t1_100 = 0;
double z_101 = 0;
t0_99 = (j_97 / NB_73);
t1_100 = ((j_97 + 1D) / NB_73);
z_101 = (ToNum(InvokeC(G_66, "z", ref _mc96[2], InvokeC(G_66, "y", ref _mc96[1], ((V)(((t0_99 + t1_100) / 2D)))))) * 0.55);
pd_74.S(string.Concat("<pattern id=\"pp", NumStr(j_97), "\" patternUnits=\"userSpaceOnUse\" width=\"20\" height=\"20\" patternTransform=\"translate(", NumStr((j_97 * 7D)), " 0) scale(", ToStr(Call(n4_21, V.Undef, ((V)(z_101)))), " ", ToStr(Call(n4_21, V.Undef, ((V)((z_101 * 0.6))))), ")\">", ToStr(tile_72), "</pattern>"));
s_68.S(string.Concat("<path d=\"", ToStr(InvokeC(G_66, "quad", ref _mc96[3], ((V)((-0.05))), ((V)(t0_99)), ((V)(1.05)), ((V)(t1_100)))), "\" fill=\"url(#pp", NumStr(j_97), ")\"/>"));
j_97++;
}
}
s_68.Set(string.Concat(string.Concat("<defs>", pd_74.Str, "</defs>"), s_68.Str));
stain_75 = Fn((V _arrowThis112, int _argc102, V u_108, V t_109, V rw_110, V sd_111, V[] _rest103) => {
MC[] _mc130 = _mc;
IC[] _ic144 = _ic;
V P_113 = default;
V Rr_114 = default;
double n_115 = 0;
V pts_116 = default;
V d_117 = default;
V d2_118 = default;
P_113 = Call(E_31, V.Undef, G_66, u_108, t_109);
Rr_114 = Call(rng_16, V.Undef, sd_111);
n_115 = 22D;
pts_116 = Call(rep_22, V.Undef, ((V)(n_115)), FnTup((V _arrowThis126, int _argc119, V i_125, V _a122, V _a123, V _a124, V[] _rest120) => {
IC[] _ic129 = _ic;
double an__127 = 0;
double k_128 = 0;
an__127 = (((ToNum(i_125) / n_115) * 2D) * PI_13);
k_128 = ((ToNum(rw_110) * ToNum(GetC(P_113, "z", ref _ic129[1]))) * (0.78 + (ToNum(Call(Rr_114, V.Undef)) * 0.4)));
return new Tup(Add(GetC(P_113, "x", ref _ic129[2]), ((V)((FdLibm.Cos(an__127) * k_128)))), Add(GetC(P_113, "y", ref _ic129[3]), ((V)(((FdLibm.Sin(an__127) * k_128) * ToNum(GetC(P_113, "q", ref _ic129[4])))))));
return default;
}, 1, "", true));
d_117 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_116, "map", ref _mc130[4], P2_23), "join", ref _mc130[5], ((V)("L")))).S("Z").End()));
d2_118 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(pts_116, "map", ref _mc130[6], FnTup((V _arrowThis142, int _argc131, V _a133, V _a134, V _a135, V _a136, V[] _rest132) => {
IC[] _ic143 = _ic;
V x_139 = default;
V y_141 = default;
{ V _t137 = ListOf(_a133);
{ V _t138 = GetIdx(_t137, 0D);
x_139 = _t138; }
{ V _t140 = GetIdx(_t137, 1D);
y_141 = _t140; }
}
return new Tup(Add(GetC(P_113, "x", ref _ic143[5]), ((V)(((ToNum(x_139) - ToNum(GetC(P_113, "x", ref _ic143[6]))) * 0.6)))), Add(GetC(P_113, "y", ref _ic143[7]), ((V)(((ToNum(y_141) - ToNum(GetC(P_113, "y", ref _ic143[8]))) * 0.6)))));
}, 1, "", true)), "map", ref _mc130[7], P2_23), "join", ref _mc130[8], ((V)("L")))).S("Z").End()));
return ((V)(string.Concat("<path d=\"", ToStr(d_117), "\" fill=\"#d0b479\" opacity=\"0.4\"/><path d=\"", ToStr(d_117), "\" fill=\"none\" stroke=\"#a37e48\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.1 * ToNum(GetC(P_113, "z", ref _ic144[9]))))))), "\" opacity=\"0.55\"/><path d=\"", ToStr(d2_118), "\" fill=\"#c9a96a\" opacity=\"0.18\"/><path d=\"", ToStr(d2_118), "\" fill=\"none\" stroke=\"#b18c55\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(GetC(P_113, "z", ref _ic144[10]))))))), "\" opacity=\"0.42\"/>")));
return default;
}, 4, "", true);
s_68.V(Add(Add(Call(stain_75, V.Undef, ((V)(0.27)), ((V)(0.55)), ((V)(26D)), ((V)("st1"))), Call(stain_75, V.Undef, ((V)(0.72)), ((V)(0.32)), ((V)(17D)), ((V)("st2")))), Call(stain_75, V.Undef, ((V)(0.6)), ((V)(0.84)), ((V)(11D)), ((V)("st3")))));
{
V P_145 = default;
V z_146 = default;
V Rr_147 = default;
V pts_148 = default;
V d_149 = default;
V ax_150 = default;
V ay_151 = default;
V fl_152 = default;
P_145 = Call(E_31, V.Undef, G_66, ((V)(0.33)), ((V)(0.62)));
z_146 = GetC(P_145, "z", ref _ic76[11]);
Rr_147 = Call(rng_16, V.Undef, ((V)("peel")));
pts_148 = Call(rep_22, V.Undef, ((V)(14D)), FnTup((V _arrowThis160, int _argc153, V i_159, V _a156, V _a157, V _a158, V[] _rest154) => {
IC[] _ic163 = _ic;
double a2_161 = 0;
double k_162 = 0;
a2_161 = (((ToNum(i_159) / 14D) * 2D) * PI_13);
k_162 = ((7D + (ToNum(Call(Rr_147, V.Undef)) * 5D)) * ToNum(z_146));
return new Tup(Add(GetC(P_145, "x", ref _ic163[12]), ((V)(((FdLibm.Cos(a2_161) * k_162) * 1.4)))), Add(GetC(P_145, "y", ref _ic163[13]), ((V)((((FdLibm.Sin(a2_161) * k_162) * ToNum(GetC(P_145, "q", ref _ic163[14]))) * 1.3)))));
return default;
}, 1, "", true));
d_149 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_148, "map", ref _mc96[9], P2_23), "join", ref _mc96[10], ((V)("L")))).S("Z").End()));
s_68.S(string.Concat("<path d=\"", ToStr(d_149), "\" fill=\"#cbc4b2\"/><path d=\"", ToStr(d_149), "\" fill=\"none\" stroke=\"#a89f88\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(z_146)))))), "\"/><path d=\"", ToStr(d_149), "\" fill=\"none\" stroke=\"#fbf6e6\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(z_146)))))), "\" transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)(((-0.6) * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-0.5) * ToNum(z_146)))))), ")\"/>"));
ax_150 = GetI(GetI(pts_148, 3), 0);
ay_151 = GetI(GetI(pts_148, 3), 1);
fl_152 = ((V)(string.Concat("M", ToStr(Call(f1_20, V.Undef, ax_150)), " ", ToStr(Call(f1_20, V.Undef, ay_151)), "q", ToStr(Call(f1_20, V.Undef, ((V)((4D * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-1D) * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((7D * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((1.2 * ToNum(z_146)))))), "q", ToStr(Call(f1_20, V.Undef, ((V)(((-0.6) * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((3.6 * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-4.2) * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((5.4 * ToNum(z_146)))))), "q", ToStr(Call(f1_20, V.Undef, ((V)(((-2.8) * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-1.6) * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-2.8) * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-6.6) * ToNum(z_146)))))), "Z")));
s_68.S(string.Concat("<g>", ToStr(Call(at_18, V.Undef, ((V)("rotate")), ((V)(string.Concat("-9 ", ToStr(Call(f1_20, V.Undef, ax_150)), " ", ToStr(Call(f1_20, V.Undef, ay_151)), ";7 ", ToStr(Call(f1_20, V.Undef, ax_150)), " ", ToStr(Call(f1_20, V.Undef, ay_151)), ";-4 ", ToStr(Call(f1_20, V.Undef, ax_150)), " ", ToStr(Call(f1_20, V.Undef, ay_151)), ";-9 ", ToStr(Call(f1_20, V.Undef, ax_150)), " ", ToStr(Call(f1_20, V.Undef, ay_151))))), ((V)(3.8)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(3D))))), "<path d=\"", ToStr(fl_152), "\" fill=\"#000000\" opacity=\"0.18\" transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((1D * ToNum(z_146)))))), ")\"/><path d=\"", ToStr(fl_152), "\" fill=\"#efe5c8\" stroke=\"#b6a67c\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(z_146)))))), "\"/><path d=\"M", ToStr(Call(f1_20, V.Undef, Add(ax_150, ((V)((1D * ToNum(z_146))))))), " ", ToStr(Call(f1_20, V.Undef, Add(ay_151, ((V)((0.6 * ToNum(z_146))))))), "q", ToStr(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.2 * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((4.6 * ToNum(z_146)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(z_146)))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(z_146)))))), "\" fill=\"none\" opacity=\"0.8\"/></g>"));
}
{
V pts_164 = default;
V br_165 = default;
pts_164 = InvokeC(Arr(Arr(((V)(0.04)), ((V)(0.97))), Arr(((V)(0.07)), ((V)(0.9))), Arr(((V)(0.065)), ((V)(0.84))), Arr(((V)(0.1)), ((V)(0.78))), Arr(((V)(0.12)), ((V)(0.7))), Arr(((V)(0.16)), ((V)(0.66)))), "map", ref _mc96[13], FnTup((V _arrowThis177, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
MC[] _mc179 = _mc;
V y_178 = default;
V u_174 = default;
V t_176 = default;
{ V _t172 = ListOf(_a168);
{ V _t173 = GetIdx(_t172, 0D);
u_174 = _t173; }
{ V _t175 = GetIdx(_t172, 1D);
t_176 = _t175; }
}
y_178 = InvokeC(G_66, "y", ref _mc179[11], t_176);
return new Tup(InvokeC(G_66, "x", ref _mc179[12], u_174, y_178), y_178);
return default;
}, 1, "", true));
br_165 = InvokeC(Arr(Arr(((V)(0.1)), ((V)(0.78))), Arr(((V)(0.135)), ((V)(0.8))), Arr(((V)(0.15)), ((V)(0.86)))), "map", ref _mc96[16], FnTup((V _arrowThis191, int _argc180, V _a182, V _a183, V _a184, V _a185, V[] _rest181) => {
MC[] _mc193 = _mc;
V y_192 = default;
V u_188 = default;
V t_190 = default;
{ V _t186 = ListOf(_a182);
{ V _t187 = GetIdx(_t186, 0D);
u_188 = _t187; }
{ V _t189 = GetIdx(_t186, 1D);
t_190 = _t189; }
}
y_192 = InvokeC(G_66, "y", ref _mc193[14], t_190);
return new Tup(InvokeC(G_66, "x", ref _mc193[15], u_188, y_192), y_192);
return default;
}, 1, "", true));
s_68.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(pts_164, "map", ref _mc96[17], P2_23), "join", ref _mc96[18], ((V)("L")))), "M", ToStr(InvokeC(InvokeC(br_165, "map", ref _mc96[19], P2_23), "join", ref _mc96[20], ((V)("L")))), "\" stroke=\"#9a8a68\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(GetC(G_66, "s", ref _ic76[15]))))))), "\" fill=\"none\" stroke-linejoin=\"round\"/>"));
}
s_68.V(Add(Call(web_40, V.Undef, G_66, ((V)(0.995)), ((V)(1D)), ((V)(1.1)), ((V)(1D))), Call(web_40, V.Undef, G_66, ((V)(0.006)), ((V)(0.99)), ((V)(0.8)))));
return ((V)(JsStrBuf.Begin().S(s_68.Str).V(Call(light_37, V.Undef, G_66, ((V)(0.3)), ((V)(0.05)))).V(Call(trim_36, V.Undef, G_66, ((V)(2.6)), ((V)("#e2d5b2")))).End()));
return default;
}, 1, "cPop", false);
cCove_42 = Fn((V _self194, int _argc195, V G_201, V _a198, V _a199, V _a200, V[] _rest196) => {
MC[] _mc219 = _mc;
IC[] _ic203 = _ic;
JsStrBuf s_202 = null;
if (_self194.IsNullish) _self194 = GlobalV;
s_202 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_201, "tr", ref _ic203[16])), "\" fill=\"#f2eee5\"/>")).V(Call(blots_39, V.Undef, G_201, ((V)("cov21")), ((V)(8D)), Arr(((V)("#ffffff")), ((V)("#e6dfcf"))), ((V)(0.5)), ((V)(90D)))).End());
s_202.S(string.Concat("<defs><linearGradient id=\"sgb\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0.5\" stop-color=\"#9caf8b\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#9caf8b\" stop-opacity=\"0.24\"/></linearGradient></defs><path d=\"", ToStr(GetC(G_201, "tr", ref _ic203[17])), "\" fill=\"url(#sgb)\"/>"));
{
V P_204 = default;
V z_205 = default;
V x_206 = default;
V y_207 = default;
V yb_208 = default;
double r_209 = 0;
double ry_210 = 0;
P_204 = Call(E_31, V.Undef, G_201, ((V)(0.31)), ((V)(0.5)));
z_205 = GetC(P_204, "z", ref _ic203[18]);
x_206 = GetC(P_204, "x", ref _ic203[19]);
y_207 = GetC(P_204, "y", ref _ic203[20]);
yb_208 = Call(lo_32, V.Undef, G_201, y_207, ((V)(0.025)));
r_209 = (6D * ToNum(z_205));
ry_210 = (r_209 * ToNum(GetC(P_204, "q", ref _ic203[21])));
s_202.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, Add(x_206, ((V)((1D * ToNum(z_205))))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, Add(yb_208, ((V)((1.2 * ToNum(z_205))))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((r_209 * 1.05))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((ry_210 * 1.05))))), "\" fill=\"#000000\" opacity=\"0.16\" filter=\"url(#cb1)\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(x_206) - r_209))))), " ", ToStr(Call(f1_20, V.Undef, y_207)), "V", ToStr(Call(f1_20, V.Undef, yb_208)), "H", ToStr(Call(f1_20, V.Undef, Add(x_206, ((V)(r_209))))), "V", ToStr(Call(f1_20, V.Undef, y_207)), "Z\" fill=\"#dcd8cf\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, x_206)), "\" cy=\"", ToStr(Call(f1_20, V.Undef, y_207)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(r_209)))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(ry_210)))), "\" fill=\"#dcd8cf\"/>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, x_206)), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yb_208)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(r_209)))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(ry_210)))), "\" fill=\"#fbfaf6\" stroke=\"#c9c3b6\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(GetC(G_201, "s", ref _ic203[22]))))))), "\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, x_206)), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yb_208)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((r_209 * 0.62))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((ry_210 * 0.62))))), "\" fill=\"#f1eee6\" stroke=\"#d6d0c3\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(GetC(G_201, "s", ref _ic203[23]))))))), "\"/>")).V(InvokeC(Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis218, int _argc211, V i_217, V _a214, V _a215, V _a216, V[] _rest212) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(x_206) - (r_209 * 0.42)))))), " ", ToStr(Call(f1_20, V.Undef, Add(yb_208, ((V)((((ToNum(i_217) - 1.5) * ry_210) * 0.22)))))), "H", ToStr(Call(f1_20, V.Undef, Add(x_206, ((V)((r_209 * 0.42)))))), "\" stroke=\"#c4bdae\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(z_205)))))), "\"/>")));
}, 1, "", true)), "join", ref _mc219[21], ((V)("")))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, Add(x_206, ((V)((r_209 * 0.78)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yb_208)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(z_205)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.42 * ToNum(z_205)))))), "\" fill=\"#7a1a14\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, Add(x_206, ((V)((r_209 * 0.78)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yb_208)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(z_205)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.42 * ToNum(z_205)))))), "\" fill=\"#ff3b30\" opacity=\"0.15\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.15;0.15;1;0.15")), ((V)(4D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.86;0.9;1\"")))), "</ellipse>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, Add(x_206, ((V)((r_209 * 0.78)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yb_208)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(z_205)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(z_205)))))), "\" fill=\"#ff5a4a\" opacity=\"0\" filter=\"url(#cb1)\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0;0;0.6;0")), ((V)(4D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.86;0.9;1\"")))), "</ellipse>"));
}
{
double u0_220 = 0;
double u1_221 = 0;
double t0_222 = 0;
double t1_223 = 0;
JsStrBuf l_224 = null;
u0_220 = 0.75;
u1_221 = 0.81;
t0_222 = 0.27;
t1_223 = 0.34;
l_224 = JsStrBuf.Local("");
{
double i_225 = 0;
i_225 = 1D;
while (true) {
if (!((i_225 < 6D))) break;
double t_227 = 0;
t_227 = (t0_222 + (((t1_223 - t0_222) * i_225) / 6D));
l_224.S("M").V(InvokeC(G_201, "P", ref _mc219[22], ((V)((u0_220 + 0.004))), ((V)(t_227)))).S("L").V(InvokeC(G_201, "P", ref _mc219[23], ((V)((u1_221 - 0.004))), ((V)(t_227))));
i_225++;
}
}
s_202.S(string.Concat("<path d=\"", ToStr(InvokeC(G_201, "quad", ref _mc219[24], ((V)(u0_220)), ((V)(t0_222)), ((V)(u1_221)), ((V)(t1_223)))), "\" fill=\"#000000\" opacity=\"0.12\" filter=\"url(#cb1)\" transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(GetC(G_201, "s", ref _ic203[24]))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((1D * ToNum(GetC(G_201, "s", ref _ic203[25]))))))), ")\"/><path d=\"", ToStr(InvokeC(G_201, "quad", ref _mc219[25], ((V)(u0_220)), ((V)(t0_222)), ((V)(u1_221)), ((V)(t1_223)))), "\" fill=\"#f8f6f0\" stroke=\"#cbc4b5\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(GetC(G_201, "s", ref _ic203[26]))))))), "\"/><path d=\"", ToStr(InvokeC(G_201, "quad", ref _mc219[26], ((V)((u0_220 + 0.004))), ((V)((t0_222 + 0.012))), ((V)((u1_221 - 0.004))), ((V)((t1_223 - 0.012))))), "\" fill=\"#8c877c\"/><path d=\"", l_224.Str, "\" stroke=\"#f3f0e8\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.3 * ToNum(GetC(G_201, "s", ref _ic203[27]))))))), "\"/>"));
}
return ((V)(JsStrBuf.Begin().S(s_202.Str).V(Call(light_37, V.Undef, G_201, ((V)(0.24)), ((V)(0.05)))).V(Call(mould_35, V.Undef, G_201, ((V)(7D)), Arr(((V)("#dbd3c2")), ((V)("#b9ae97")), ((V)("#cfc6b3")), ((V)("#e9e3d6")), ((V)("#fbf9f3"))), ((V)("#ffffff")))).End()));
return default;
}, 1, "cCove", false);
cBeam_43 = Fn((V _self228, int _argc229, V G_235, V _a232, V _a233, V _a234, V[] _rest230) => {
MC[] _mc247 = _mc;
IC[] _ic242 = _ic;
V R_236 = default;
double NU_237 = 0;
V BC_238 = default;
JsStrBuf s_239 = null;
JsStrBuf gr_240 = null;
V beam_241 = default;
if (_self228.IsNullish) _self228 = GlobalV;
R_236 = Call(rng_16, V.Undef, ((V)("bm21")));
NU_237 = 40D;
BC_238 = Arr(((V)("#efe6d5")), ((V)("#e6dcca")), ((V)("#f3ecde")), ((V)("#e0d5c0")));
s_239 = new JsStrBuf(string.Concat("<path d=\"", ToStr(GetC(G_235, "tr", ref _ic242[28])), "\" fill=\"#e9e0cf\"/>"));
gr_240 = JsStrBuf.Local("");
{
double i_243 = 0;
i_243 = 0D;
while (true) {
if (!((i_243 < NU_237))) break;
double u0_245 = 0;
double u1_246 = 0;
u0_245 = (((i_243 / NU_237) * 1.1) - 0.05);
u1_246 = ((((i_243 + 1D) / NU_237) * 1.1) - 0.05);
s_239.S(string.Concat("<path d=\"", ToStr(InvokeC(G_235, "quad", ref _mc247[27], ((V)(u0_245)), ((V)(0D)), ((V)(u1_246)), ((V)(1D)))), "\" fill=\"", ToStr(GetIdx(BC_238, (((i_243 * 5D) + ((double)(ToInt32((ToNum(Call(R_236, V.Undef)) * 2D)) | ToInt32(0D)))) % 4D))), "\"/>"));
gr_240.S("M").V(InvokeC(G_235, "P", ref _mc247[28], ((V)(u0_245)), ((V)(0D)))).S("L").V(InvokeC(G_235, "P", ref _mc247[29], ((V)(u0_245)), ((V)(1D))));
i_243++;
}
}
s_239.S(string.Concat("<path d=\"", gr_240.Str, "\" stroke=\"#c4b596\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(GetC(G_235, "s", ref _ic242[29]))))))), "\" fill=\"none\"/>")).V(InvokeC(Call(rep_22, V.Undef, ((V)(30D)), Fn((V _arrowThis254, int _argc248, V _a250, V _a251, V _a252, V _a253, V[] _rest249) => {
IC[] _ic256 = _ic;
V P_255 = default;
P_255 = Call(E_31, V.Undef, G_235, Call(R_236, V.Undef), Call(R_236, V.Undef));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(P_255, "x", ref _ic256[30]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetC(P_255, "y", ref _ic256[31]))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.1 * ToNum(GetC(P_255, "z", ref _ic256[32]))))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(GetC(P_255, "z", ref _ic256[33]))))))), "\" fill=\"#c9b691\" opacity=\"0.6\"/>")));
return default;
}, 0, "", true)), "join", ref _mc247[30], ((V)(""))));
beam_241 = Fn((V _arrowThis264, int _argc257, V t_263, V _a260, V _a261, V _a262, V[] _rest258) => {
MC[] _mc278 = _mc;
IC[] _ic279 = _ic;
double bt_265 = 0;
double dd_266 = 0;
V y0_267 = default;
V y1_268 = default;
V ya_269 = default;
V yb_270 = default;
V z0_271 = default;
V z1_272 = default;
double XL_273 = 0;
V XW_274 = default;
V Rb_275 = default;
JsStrBuf b_276 = null;
V wav_277 = default;
bt_265 = 0.052;
dd_266 = 0.068;
y0_267 = InvokeC(G_235, "y", ref _mc278[31], t_263);
y1_268 = InvokeC(G_235, "y", ref _mc278[32], Add(t_263, ((V)(bt_265))));
ya_269 = Call(lo_32, V.Undef, G_235, y0_267, ((V)(dd_266)));
yb_270 = Call(lo_32, V.Undef, G_235, y1_268, ((V)(dd_266)));
z0_271 = InvokeC(G_235, "z", ref _mc278[33], y0_267);
z1_272 = InvokeC(G_235, "z", ref _mc278[34], y1_268);
XL_273 = (-12D);
XW_274 = Add(GetC(G_235, "W", ref _ic279[34]), ((V)(24D)));
Rb_275 = Call(rng_16, V.Undef, ((V)(JsStrBuf.Begin().S("bm").V(t_263).End())));
b_276 = new JsStrBuf(string.Concat(string.Concat("<rect x=\"", NumStr(XL_273), "\" y=\"", ToStr(Call(f1_20, V.Undef, y1_268)), "\" width=\"", ToStr(XW_274), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(yb_270) - ToNum(y1_268)) + (4D * ToNum(z1_272))))))), "\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#cb1)\"/>"), string.Concat("<rect x=\"", NumStr(XL_273), "\" y=\"", ToStr(Call(f1_20, V.Undef, y0_267)), "\" width=\"", ToStr(XW_274), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(ya_269) - ToNum(y0_267)))))), "\" fill=\"#95522e\"/><rect x=\"", NumStr(XL_273), "\" y=\"", ToStr(Call(f1_20, V.Undef, ya_269)), "\" width=\"", ToStr(XW_274), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(yb_270) - ToNum(ya_269)))))), "\" fill=\"#bb6d40\"/>")));
wav_277 = Fn((V _arrowThis289, int _argc280, V yy_286, V amp_287, V ph_288, V _a285, V[] _rest281) => {
MC[] _mc298 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_22, V.Undef, ((V)(26D)), Fn((V _arrowThis297, int _argc290, V i_296, V _a293, V _a294, V _a295, V[] _rest291) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, ((V)((XL_273 + ((ToNum(XW_274) * ToNum(i_296)) / 25D)))))).S(" ").V(Call(f1_20, V.Undef, Add(Add(yy_286, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(i_296) * 1.3))), ph_288))) * ToNum(amp_287))))), ((V)(((FdLibm.Sin(((ToNum(i_296) * 0.37) + (ToNum(ph_288) * 2D))) * ToNum(amp_287)) * 0.6)))))).End()));
}, 1, "", true)), "join", ref _mc298[35], ((V)("L")))).End()));
}, 3, "", true);
b_276.S(string.Concat("<path d=\"", ToStr(InvokeC(InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc278[36], Fn((V _arrowThis307, int _argc299, V k_305, V i_306, V _a303, V _a304, V[] _rest300) => {
return Call(wav_277, V.Undef, Add(ya_269, ((V)(((ToNum(yb_270) - ToNum(ya_269)) * ToNum(k_305))))), ((V)((0.25 * ToNum(z1_272)))), Add(((V)((ToNum(t_263) * 9D))), i_306));
}, 2, "", true)), "join", ref _mc278[37], ((V)("")))), "\" stroke=\"#97502b\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(z1_272)))))), "\" fill=\"none\" opacity=\"0.55\"/>")).S(string.Concat("<path d=\"", ToStr(InvokeC(InvokeC(Arr(((V)(0.35)), ((V)(0.7))), "map", ref _mc278[38], Fn((V _arrowThis316, int _argc308, V k_314, V i_315, V _a312, V _a313, V[] _rest309) => {
return Call(wav_277, V.Undef, Add(y0_267, ((V)(((ToNum(ya_269) - ToNum(y0_267)) * ToNum(k_314))))), ((V)((0.3 * ToNum(z0_271)))), ((V)(((ToNum(t_263) * 5D) + (ToNum(i_315) * 2D)))));
}, 2, "", true)), "join", ref _mc278[39], ((V)("")))), "\" stroke=\"#74391b\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.45 * ToNum(z0_271)))))), "\" fill=\"none\" opacity=\"0.5\"/>"));
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis323, int _argc317, V _a319, V _a320, V _a321, V _a322, V[] _rest318) => {
IC[] _ic326 = _ic;
double x_324 = 0;
V yk_325 = default;
x_324 = (ToNum(GetC(G_235, "W", ref _ic326[35])) * (0.05 + (ToNum(Call(Rb_275, V.Undef)) * 0.9)));
yk_325 = Add(ya_269, ((V)(((ToNum(yb_270) - ToNum(ya_269)) * (0.3 + (ToNum(Call(Rb_275, V.Undef)) * 0.4))))));
b_276.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)(x_324)))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yk_325)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((2.2 * ToNum(z1_272)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(yb_270) - ToNum(ya_269)) * 0.2))))), "\" fill=\"#7a3d1e\" opacity=\"0.65\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)(x_324)))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yk_325)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((3.4 * ToNum(z1_272)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(yb_270) - ToNum(ya_269)) * 0.3))))), "\" fill=\"none\" stroke=\"#8a4524\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(z1_272)))))), "\" opacity=\"0.5\"/>"));
return default;
}, 0, "", true));
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis333, int _argc327, V _a329, V _a330, V _a331, V _a332, V[] _rest328) => {
IC[] _ic336 = _ic;
double x_334 = 0;
V yk_335 = default;
x_334 = (ToNum(GetC(G_235, "W", ref _ic336[36])) * (0.05 + (ToNum(Call(Rb_275, V.Undef)) * 0.9)));
yk_335 = Add(y0_267, ((V)(((ToNum(ya_269) - ToNum(y0_267)) * (0.35 + (ToNum(Call(Rb_275, V.Undef)) * 0.3))))));
b_276.S(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)(x_334)))), " ", ToStr(Call(f1_20, V.Undef, yk_335)), "l", ToStr(Call(f1_20, V.Undef, ((V)(((10D + (ToNum(Call(Rb_275, V.Undef)) * 14D)) * ToNum(z0_271)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(z0_271)))))), "\" stroke=\"#4e2410\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.45 * ToNum(z0_271)))))), "\" opacity=\"0.7\"/>"));
return default;
}, 0, "", true));
b_276.S(string.Concat("<path d=\"M", NumStr(XL_273), " ", ToStr(Call(f1_20, V.Undef, ya_269)), "H", ToStr(Add(((V)(XL_273)), XW_274)), "\" stroke=\"#da8f5e\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(z0_271)))))), "\"/>"));
InvokeC(Arr(((V)(0.2)), ((V)(0.8))), "forEach", ref _mc278[43], Fn((V _arrowThis344, int _argc337, V u_343, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc346 = _mc;
V x_345 = default;
x_345 = InvokeC(G_235, "x", ref _mc346[40], u_343, y0_267);
b_276.S(string.Concat("<rect x=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(x_345) - (2.4 * ToNum(z0_271))))))), "\" y=\"", ToStr(Call(f1_20, V.Undef, y0_267)), "\" width=\"", ToStr(Call(f1_20, V.Undef, ((V)((4.8 * ToNum(z0_271)))))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(yb_270) - ToNum(y0_267)))))), "\" fill=\"#2c2724\"/><rect x=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(x_345) - (2.4 * ToNum(z0_271))))))), "\" y=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(ya_269) - (0.3 * ToNum(z0_271))))))), "\" width=\"", ToStr(Call(f1_20, V.Undef, ((V)((4.8 * ToNum(z0_271)))))), "\" height=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(z0_271)))))), "\" fill=\"#5a524b\"/>")).V(InvokeC(InvokeC(Arr(Arr(Add(y0_267, ((V)(((ToNum(ya_269) - ToNum(y0_267)) * 0.5))))), Arr(Add(ya_269, ((V)(((ToNum(yb_270) - ToNum(ya_269)) * 0.5)))))), "map", ref _mc346[41], Fn((V _arrowThis356, int _argc347, V _a349, V _a350, V _a351, V _a352, V[] _rest348) => {
V yy_355 = default;
{ V _t353 = ListOf(_a349);
{ V _t354 = GetIdx(_t353, 0D);
yy_355 = _t354; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, x_345)), "\" cy=\"", ToStr(Call(f1_20, V.Undef, yy_355)), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.75 * ToNum(z0_271)))))), "\" fill=\"#6f665d\" stroke=\"#191614\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.2 * ToNum(z0_271)))))), "\"/>")));
}, 1, "", true)), "join", ref _mc346[42], ((V)(""))));
return default;
}, 1, "", true));
return ((V)(b_276.Str));
return default;
}, 1, "", true);
InvokeC(Arr(((V)(0.86)), ((V)(0.6)), ((V)(0.35)), ((V)(0.1))), "forEach", ref _mc247[44], Fn((V _arrowThis364, int _argc357, V t_363, V _a360, V _a361, V _a362, V[] _rest358) => {
return ((V)(s_239.V(Call(beam_241, V.Undef, t_363)).Str));
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S(s_239.Str).V(Call(light_37, V.Undef, G_235, ((V)(0.26)), ((V)(0.05)))).V(Call(mould_35, V.Undef, G_235, ((V)(5.4)), Arr(((V)("#7f4524")), ((V)("#9c5a33")), ((V)("#b0683c"))), ((V)("#d18a5a")))).End()));
return default;
}, 1, "cBeam", false);
cMed_44 = Fn((V _self365, int _argc366, V G_372, V _a369, V _a370, V _a371, V[] _rest367) => {
MC[] _mc412 = _mc;
IC[] _ic381 = _ic;
JsStrBuf s_373 = null;
V frame_374 = default;
V crown_375 = default;
V B_376 = default;
double y0_377 = 0;
double y1_378 = 0;
double st_379 = 0;
JsStrBuf dn_380 = null;
if (_self365.IsNullish) _self365 = GlobalV;
s_373 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_372, "tr", ref _ic381[37])), "\" fill=\"#f4eee1\"/>")).V(Call(blots_39, V.Undef, G_372, ((V)("md21")), ((V)(8D)), Arr(((V)("#fffcf4")), ((V)("#e9e0cc"))), ((V)(0.45)), ((V)(80D)))).End());
frame_374 = Fn((V _arrowThis394, int _argc382, V u0_388, V t0_389, V u1_390, V t1_391, V[] _rest383) => {
MC[] _mc396 = _mc;
IC[] _ic397 = _ic;
V d_395 = default;
V w_392 = default;
V gold_393 = default;
w_392 = (_argc382 > 4 ? _rest383[0] : V.Undef);
gold_393 = (_argc382 > 5 ? _rest383[1] : V.Undef);
d_395 = InvokeC(G_372, "quad", ref _mc396[45], u0_388, t0_389, u1_390, t1_391);
return ((V)(string.Concat(string.Concat("<path d=\"", ToStr(d_395), "\" fill=\"none\" stroke=\"#d2c6ab\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(w_392) * 1.7) * ToNum(GetC(G_372, "s", ref _ic397[38]))))))), "\" transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(GetC(G_372, "s", ref _ic397[39]))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(GetC(G_372, "s", ref _ic397[40]))))))), ")\"/><path d=\"", ToStr(d_395), "\" fill=\"none\" stroke=\"#fffdf8\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(w_392) * ToNum(GetC(G_372, "s", ref _ic397[41]))))))), "\"/>"), (Truthy(gold_393) ? string.Concat("<path d=\"", ToStr(d_395), "\" fill=\"none\" stroke=\"#c9a35a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(GetC(G_372, "s", ref _ic397[42]))))))), "\"/>") : ""))));
return default;
}, 6, "", true);
s_373.V(Add(Call(frame_374, V.Undef, ((V)(0.045)), ((V)(0.06)), ((V)(0.955)), ((V)(0.965)), ((V)(1.8))), Call(frame_374, V.Undef, ((V)(0.085)), ((V)(0.14)), ((V)(0.915)), ((V)(0.925)), ((V)(1.2)), ((V)(1D)))));
InvokeC(Arr(Arr(((V)(0.085)), ((V)(0.14))), Arr(((V)(0.915)), ((V)(0.14))), Arr(((V)(0.085)), ((V)(0.925))), Arr(((V)(0.915)), ((V)(0.925)))), "forEach", ref _mc412[46], Fn((V _arrowThis409, int _argc398, V _a400, V _a401, V _a402, V _a403, V[] _rest399) => {
IC[] _ic411 = _ic;
V P_410 = default;
V u_406 = default;
V t_408 = default;
{ V _t404 = ListOf(_a400);
{ V _t405 = GetIdx(_t404, 0D);
u_406 = _t405; }
{ V _t407 = GetIdx(_t404, 1D);
t_408 = _t407; }
}
P_410 = Call(E_31, V.Undef, G_372, u_406, t_408);
s_373.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, Add(GetC(P_410, "x", ref _ic411[43]), ((V)((0.5 * ToNum(GetC(P_410, "z", ref _ic411[44])))))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, Add(GetC(P_410, "y", ref _ic411[45]), ((V)((0.6 * ToNum(GetC(P_410, "z", ref _ic411[46])))))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((3.4 * ToNum(GetC(P_410, "z", ref _ic411[47]))))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(((3.4 * ToNum(GetC(P_410, "z", ref _ic411[48]))) * ToNum(GetC(P_410, "q", ref _ic411[49]))))))), "\" fill=\"#cfc2a6\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(P_410, "x", ref _ic411[50]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetC(P_410, "y", ref _ic411[51]))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((3.4 * ToNum(GetC(P_410, "z", ref _ic411[52]))))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(((3.4 * ToNum(GetC(P_410, "z", ref _ic411[53]))) * ToNum(GetC(P_410, "q", ref _ic411[54]))))))), "\" fill=\"#fffaf0\" stroke=\"#d8cdb4\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(GetC(G_372, "s", ref _ic411[55]))))))), "\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(P_410, "x", ref _ic411[56]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetC(P_410, "y", ref _ic411[57]))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.3 * ToNum(GetC(P_410, "z", ref _ic411[58]))))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(((1.3 * ToNum(GetC(P_410, "z", ref _ic411[59]))) * ToNum(GetC(P_410, "q", ref _ic411[60]))))))), "\" fill=\"#c9a35a\"/>"));
return default;
}, 1, "", true));
{
V P_413 = default;
V z_414 = default;
V sq_415 = default;
double R0_416 = 0;
V pt_417 = default;
V PP_418 = default;
JsStrBuf m_419 = null;
double NL_420 = 0;
double hw_421 = 0;
JsStrBuf lv_422 = null;
JsStrBuf ls_423 = null;
JsStrBuf vn_424 = null;
JsStrBuf bd_425 = null;
JsStrBuf bs_426 = null;
JsStrBuf pe_427 = null;
P_413 = Call(E_31, V.Undef, G_372, ((V)(0.5)), ((V)(0.74)));
z_414 = GetC(P_413, "z", ref _ic381[61]);
sq_415 = GetC(P_413, "q", ref _ic381[62]);
R0_416 = 46D;
pt_417 = FnTup((V _arrowThis436, int _argc428, V r_434, V a_435, V _a432, V _a433, V[] _rest429) => {
IC[] _ic437 = _ic;
return new Tup(Add(GetC(P_413, "x", ref _ic437[63]), ((V)((((FdLibm.Cos(ToNum(a_435)) * ToNum(r_434)) * R0_416) * ToNum(z_414))))), Add(GetC(P_413, "y", ref _ic437[64]), ((V)(((((FdLibm.Sin(ToNum(a_435)) * ToNum(r_434)) * R0_416) * ToNum(z_414)) * ToNum(sq_415))))));
}, 2, "", true);
PP_418 = Fn((V _arrowThis446, int _argc438, V r_444, V a_445, V _a442, V _a443, V[] _rest439) => {
return Call(P2_23, V.Undef, Call(pt_417, V.Undef, r_444, a_445));
}, 2, "", true);
m_419 = JsStrBuf.Local(string.Concat("<defs><radialGradient id=\"mdg\" cx=\"0.38\" cy=\"0.3\" r=\"0.75\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#f1e9d8\"/><stop offset=\"1\" stop-color=\"#d2c5a8\"/></radialGradient></defs>", ""));
m_419.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, Add(GetC(P_413, "x", ref _ic381[65]), ((V)((1.2 * ToNum(z_414))))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, Add(GetC(P_413, "y", ref _ic381[66]), ((V)((1.6 * ToNum(z_414))))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(((R0_416 * 1.04) * ToNum(z_414)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((((R0_416 * 1.04) * ToNum(z_414)) * ToNum(sq_415)))))), "\" fill=\"#000000\" opacity=\"0.16\" filter=\"url(#cb3)\"/>"));
NL_420 = 26D;
hw_421 = ((PI_13 / NL_420) * 0.92);
lv_422 = JsStrBuf.Local("");
ls_423 = JsStrBuf.Local("");
vn_424 = JsStrBuf.Local("");
{
double i_447 = 0;
i_447 = 0D;
while (true) {
if (!((i_447 < NL_420))) break;
double a_449 = 0;
V d_450 = default;
double br_451 = 0;
a_449 = (((i_447 / NL_420) * 2D) * PI_13);
d_450 = ((V)(string.Concat("M", ToStr(Call(PP_418, V.Undef, ((V)(0.56)), ((V)((a_449 - hw_421))))), "Q", ToStr(Call(PP_418, V.Undef, ((V)(0.86)), ((V)((a_449 - (hw_421 * 1.15)))))), " ", ToStr(Call(PP_418, V.Undef, ((V)(1D)), ((V)(a_449)))), "Q", ToStr(Call(PP_418, V.Undef, ((V)(0.86)), ((V)((a_449 + (hw_421 * 1.15)))))), " ", ToStr(Call(PP_418, V.Undef, ((V)(0.56)), ((V)((a_449 + hw_421))))), "Z")));
br_451 = (1D - (0.07 * ((FdLibm.Cos(a_449) * 0.5) + (FdLibm.Sin(a_449) * 0.85))));
ls_423.V(d_450);
lv_422.S(string.Concat("<path d=\"", ToStr(d_450), "\" fill=\"", ToStr(Call(shade_11, V.Undef, ((V)("#fbf6ea")), ((V)(br_451)))), "\"/>"));
vn_424.S(string.Concat("M", ToStr(Call(PP_418, V.Undef, ((V)(0.6)), ((V)(a_449)))), "L", ToStr(Call(PP_418, V.Undef, ((V)(0.93)), ((V)(a_449))))));
i_447++;
}
}
m_419.S(string.Concat("<path d=\"", ls_423.Str, "\" fill=\"#cbbd9f\" transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(z_414)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(z_414)))))), ")\"/>")).S(lv_422.Str).S(string.Concat("<path d=\"", vn_424.Str, "\" stroke=\"#d5c8ac\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(z_414)))))), "\" fill=\"none\"/>"));
bd_425 = JsStrBuf.Local("");
bs_426 = JsStrBuf.Local("");
{
double i_452 = 0;
i_452 = 0D;
while (true) {
if (!((i_452 < 34D))) break;
Tup q_454 = default;
q_454 = CallT(pt_417, V.Undef, ((V)(0.53)), ((V)((((i_452 / 34D) * 2D) * PI_13))));
bs_426.V(Call(dot_33, V.Undef, Add(q_454.Get(0), ((V)((0.3 * ToNum(z_414))))), Add(q_454.Get(1), ((V)((0.3 * ToNum(z_414))))), ((V)((0.9 * ToNum(z_414)))), ((V)(((0.9 * ToNum(z_414)) * 0.75)))));
bd_425.V(Call(dot_33, V.Undef, q_454.Get(0), q_454.Get(1), ((V)((0.9 * ToNum(z_414)))), ((V)(((0.9 * ToNum(z_414)) * 0.75)))));
i_452++;
}
}
m_419.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(P_413, "x", ref _ic381[67]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetC(P_413, "y", ref _ic381[68]))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(((R0_416 * 0.5) * ToNum(z_414)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((((R0_416 * 0.5) * ToNum(z_414)) * ToNum(sq_415)))))), "\" fill=\"#e4d9c2\"/><path d=\"", bs_426.Str, "\" fill=\"#c7b999\"/><path d=\"", bd_425.Str, "\" fill=\"#fffaf0\"/>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(P_413, "x", ref _ic381[69]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(P_413, "y", ref _ic381[70])) - (0.5 * ToNum(z_414))))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(((R0_416 * 0.42) * ToNum(z_414)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((((R0_416 * 0.42) * ToNum(z_414)) * ToNum(sq_415)))))), "\" fill=\"url(#mdg)\" stroke=\"#d6cab0\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(GetC(G_372, "s", ref _ic381[71]))))))), "\"/>"));
pe_427 = JsStrBuf.Local("");
{
double i_455 = 0;
i_455 = 0D;
while (true) {
if (!((i_455 < 8D))) break;
double a_457 = 0;
double h2_458 = 0;
a_457 = ((((i_455 / 8D) * 2D) * PI_13) + 0.2);
h2_458 = ((PI_13 / 8D) * 0.8);
pe_427.S(string.Concat("M", ToStr(Call(PP_418, V.Undef, ((V)(0.08)), ((V)(a_457)))), "Q", ToStr(Call(PP_418, V.Undef, ((V)(0.24)), ((V)((a_457 - h2_458))))), " ", ToStr(Call(PP_418, V.Undef, ((V)(0.31)), ((V)(a_457)))), "Q", ToStr(Call(PP_418, V.Undef, ((V)(0.24)), ((V)((a_457 + h2_458))))), " ", ToStr(Call(PP_418, V.Undef, ((V)(0.08)), ((V)(a_457)))), "Z"));
i_455++;
}
}
m_419.S(string.Concat("<g transform=\"translate(0 ", ToStr(Call(f1_20, V.Undef, ((V)(((-0.5) * ToNum(z_414)))))), ")\"><path d=\"", pe_427.Str, "\" fill=\"#efe6d3\" stroke=\"#d0c3a6\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(z_414)))))), "\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(P_413, "x", ref _ic381[72]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetC(P_413, "y", ref _ic381[73]))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(((R0_416 * 0.075) * ToNum(z_414)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((((R0_416 * 0.075) * ToNum(z_414)) * ToNum(sq_415)))))), "\" fill=\"#fffdf8\" stroke=\"#c9a35a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(z_414)))))), "\"/></g>"));
s_373.S(m_419.Str);
}
crown_375 = Call(mould_35, V.Undef, G_372, ((V)(7.5)), Arr(((V)("#e6ddca")), ((V)("#fbf8f1")), ((V)("#d4c9b1")), ((V)("#f6f0e4")), ((V)("#e1d6bf")), ((V)("#fffdf8"))), ((V)("#ffffff")));
B_376 = Call(band_34, V.Undef, G_372, ((V)(7.5)), ((V)(0.33)), ((V)(0.5)));
y0_377 = (ToNum(GetC(G_372, "H", ref _ic381[74])) - (ToNum(GetC(B_376, "wb", ref _ic381[75])) * 0.5));
y1_378 = (ToNum(GetC(G_372, "H", ref _ic381[76])) - (ToNum(GetC(B_376, "wb", ref _ic381[77])) * 0.33));
st_379 = (4.4 * ToNum(InvokeC(G_372, "z", ref _mc412[47], GetC(G_372, "H", ref _ic381[78]))));
dn_380 = JsStrBuf.Local("");
{
V x_459 = default;
x_459 = Add(GetC(G_372, "ins", ref _ic381[79]), ((V)((ToNum(GetC(B_376, "wb", ref _ic381[80])) * 0.8))));
while (true) {
if (!(LtN(x_459, (((ToNum(GetC(G_372, "W", ref _ic381[81])) - ToNum(GetC(G_372, "ins", ref _ic381[82]))) - (ToNum(GetC(B_376, "wb", ref _ic381[83])) * 0.8)) - (st_379 * 0.6))))) break;
dn_380.S(string.Concat("M", ToStr(Call(f1_20, V.Undef, x_459)), " ", ToStr(Call(f1_20, V.Undef, ((V)(y0_377)))), "h", ToStr(Call(f1_20, V.Undef, ((V)((st_379 * 0.62))))), "V", ToStr(Call(f1_20, V.Undef, ((V)(y1_378)))), "h", ToStr(Call(f1_20, V.Undef, ((V)(((-st_379) * 0.62))))), "Z"));
x_459 = Add(x_459, ((V)(st_379)));
}
}
return ((V)(JsStrBuf.Begin().S(s_373.Str).V(Call(light_37, V.Undef, G_372, ((V)(0.24)), ((V)(0.05)))).V(crown_375).S(string.Concat("<path d=\"", ToStr(GetC(B_376, "back", ref _ic381[84])), "\" fill=\"#bfb194\"/><path d=\"", dn_380.Str, "\" fill=\"#fffaf0\"/><path d=\"M", ToStr(Call(f1_20, V.Undef, Add(GetC(G_372, "ins", ref _ic381[85]), GetC(B_376, "wb", ref _ic381[86])))), " ", ToStr(Call(f1_20, V.Undef, ((V)((y1_378 + (0.3 * ToNum(GetC(G_372, "s", ref _ic381[87])))))))), "H", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(G_372, "W", ref _ic381[88])) - ToNum(GetC(G_372, "ins", ref _ic381[89]))) - ToNum(GetC(B_376, "wb", ref _ic381[90]))))))), "\" stroke=\"#c9a35a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(GetC(G_372, "s", ref _ic381[91]))))))), "\"/>")).End()));
return default;
}, 1, "cMed", false);
cVault_45 = Fn((V _self461, int _argc462, V G_468, V _a465, V _a466, V _a467, V[] _rest463) => {
MC[] _mc509 = _mc;
IC[] _ic488 = _ic;
V VY_469 = default;
double u0_470 = 0;
double u1_471 = 0;
double t0_472 = 0;
double t1_473 = 0;
double m0_474 = 0;
double bmp_475 = 0;
V hi_476 = default;
V mu_477 = default;
V O_478 = default;
V TS_479 = default;
V US_480 = default;
JsStrBuf s_481 = null;
JsStrBuf v_482 = null;
V side_483 = default;
JsStrBuf rib_484 = null;
JsStrBuf ribH_485 = null;
V @base_486 = default;
V sw_487 = default;
if (_self461.IsNullish) _self461 = GlobalV;
VY_469 = GetC(G_468, "VY", ref _ic488[92]);
u0_470 = 0.16;
u1_471 = 0.84;
t0_472 = 0.1;
t1_473 = 0.8;
m0_474 = 1.2;
bmp_475 = 0.28;
hi_476 = FnTup((V _arrowThis498, int _argc489, V u_495, V t_496, V m_497, V _a494, V[] _rest490) => {
MC[] _mc500 = _mc;
V y_499 = default;
y_499 = InvokeC(G_468, "y", ref _mc500[48], t_496);
return new Tup(InvokeC(G_468, "x", ref _mc500[49], u_495, y_499), ((V)((ToNum(VY_469) - ((ToNum(VY_469) - ToNum(y_499)) * ToNum(m_497))))));
return default;
}, 3, "", true);
mu_477 = Fn((V _arrowThis508, int _argc501, V u_507, V _a504, V _a505, V _a506, V[] _rest502) => {
return ((V)((m0_474 + (bmp_475 * FdLibm.Sin((PI_13 * Min(1D, Max(0D, ((ToNum(u_507) - u0_470) / (u1_471 - u0_470))))))))));
}, 1, "", true);
O_478 = InvokeC(G_468, "quad", ref _mc509[50], ((V)(u0_470)), ((V)(t0_472)), ((V)(u1_471)), ((V)(t1_473)));
TS_479 = Call(rep_22, V.Undef, ((V)(13D)), Fn((V _arrowThis517, int _argc510, V i_516, V _a513, V _a514, V _a515, V[] _rest511) => {
return ((V)((t0_472 + (((t1_473 - t0_472) * ToNum(i_516)) / 12D))));
}, 1, "", true));
US_480 = Call(rep_22, V.Undef, ((V)(25D)), Fn((V _arrowThis525, int _argc518, V i_524, V _a521, V _a522, V _a523, V[] _rest519) => {
return ((V)((u0_470 + (((u1_471 - u0_470) * ToNum(i_524)) / 24D))));
}, 1, "", true));
s_481 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_468, "tr", ref _ic488[93])), "\" fill=\"#f3f0ea\"/>")).V(Call(blots_39, V.Undef, G_468, ((V)("vt21")), ((V)(6D)), Arr(((V)("#ffffff")), ((V)("#e6e1d8"))), ((V)(0.45)), ((V)(80D)))).S(string.Concat("<path d=\"", ToStr(O_478), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((30D * ToNum(GetC(G_468, "s", ref _ic488[94]))))))), "\" opacity=\"0.6\" filter=\"url(#cb6)\"/>")).End());
v_482 = JsStrBuf.Local(string.Concat(string.Concat("<defs><linearGradient id=\"vsk\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#4a8fd9\"/><stop offset=\"0.65\" stop-color=\"#93c3ee\"/><stop offset=\"1\" stop-color=\"#d9edfb\"/></linearGradient><clipPath id=\"vop\"><path d=\"", ToStr(O_478), "\"/></clipPath>"), string.Concat("<linearGradient id=\"vfw\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f7f4ee\"/><stop offset=\"1\" stop-color=\"#d9d3c8\"/></linearGradient></defs><rect x=\"0\" y=\"0\" width=\"", ToStr(GetC(G_468, "W", ref _ic488[95])), "\" height=\"", ToStr(GetC(G_468, "H", ref _ic488[96])), "\" fill=\"url(#vsk)\"/>")));
v_482.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_468, "W", ref _ic488[97])) * 0.66))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_468, "H", ref _ic488[98])) * 0.22))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_468, "W", ref _ic488[99])) * 0.08))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_468, "H", ref _ic488[100])) * 0.2))))), "\" fill=\"#fffbe6\" opacity=\"0.75\" filter=\"url(#cb6)\"/>"));
v_482.S("<g filter=\"url(#cb3)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(0.3)), ((V)(0.35)), ((V)(1D))), Arr(((V)(0.55)), ((V)(0.5)), ((V)(0.8))), Arr(((V)(0.75)), ((V)(0.3)), ((V)(0.9))), Arr(((V)(0.42)), ((V)(0.62)), ((V)(0.6))), Arr(((V)(0.2)), ((V)(0.55)), ((V)(0.7))), Arr(((V)(0.66)), ((V)(0.66)), ((V)(0.55)))), "map", ref _mc509[51], Fn((V _arrowThis540, int _argc526, V _a528, V i_532, V _a530, V _a531, V[] _rest527) => {
IC[] _ic545 = _ic;
double x_541 = 0;
double y_542 = 0;
double w_543 = 0;
V dx_544 = default;
V u_535 = default;
V h_537 = default;
V sz_539 = default;
{ V _t533 = ListOf(_a528);
{ V _t534 = GetIdx(_t533, 0D);
u_535 = _t534; }
{ V _t536 = GetIdx(_t533, 1D);
h_537 = _t536; }
{ V _t538 = GetIdx(_t533, 2D);
sz_539 = _t538; }
}
x_541 = (ToNum(GetC(G_468, "W", ref _ic545[101])) * ToNum(u_535));
y_542 = (ToNum(GetC(G_468, "H", ref _ic545[102])) * ToNum(h_537));
w_543 = ((ToNum(GetC(G_468, "W", ref _ic545[103])) * 0.05) * ToNum(sz_539));
dx_544 = Call(f1_20, V.Undef, ((V)(((ToNum(GetC(G_468, "W", ref _ic545[104])) * 0.05) * (NumTruthy((ToNum(i_532) % 2D)) ? (-1D) : 1D)))));
return ((V)(string.Concat("<g opacity=\"0.92\">", ToStr(Call(at_18, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;", ToStr(dx_544), " 0;0 0"))), ((V)((40D + (ToNum(i_532) * 7D)))), ((V)(((-ToNum(i_532)) * 6D))), Call(SPL_19, V.Undef, ((V)(2D))))), "<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)(x_541)))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)(y_542)))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(w_543)))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((w_543 * 0.28))))), "\" fill=\"#ffffff\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((x_541 - (w_543 * 0.5)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)((y_542 + (w_543 * 0.05)))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((w_543 * 0.6))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((w_543 * 0.2))))), "\" fill=\"#ffffff\"/><ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((x_541 + (w_543 * 0.4)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)((y_542 - (w_543 * 0.08)))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((w_543 * 0.55))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((w_543 * 0.24))))), "\" fill=\"#f4f8fc\"/></g>")));
return default;
}, 2, "", true)), "join", ref _mc509[52], ((V)("")))).S("</g>");
{
V z_546 = default;
double y_547 = 0;
double x0_548 = 0;
double x1_549 = 0;
V KT_550 = default;
z_546 = InvokeC(G_468, "z", ref _mc509[54], InvokeC(G_468, "y", ref _mc509[53], ((V)(0.5))));
y_547 = (ToNum(GetC(G_468, "H", ref _ic488[105])) * 0.42);
x0_548 = (ToNum(GetC(G_468, "W", ref _ic488[106])) * 0.12);
x1_549 = (ToNum(GetC(G_468, "W", ref _ic488[107])) * 0.9);
KT_550 = ((V)(" keyTimes=\"0;0.5;0.55;0.84;0.88;1\""));
v_482.S(string.Concat("<g opacity=\"0\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0;0;1;1;0;0")), ((V)(19D)), ((V)((-3D))), KT_550)), ToStr(Call(at_18, V.Undef, ((V)("translate")), ((V)(string.Concat(ToStr(Call(f1_20, V.Undef, ((V)(x0_548)))), " ", ToStr(Call(f1_20, V.Undef, ((V)(y_547)))), ";", ToStr(Call(f1_20, V.Undef, ((V)(x0_548)))), " ", ToStr(Call(f1_20, V.Undef, ((V)(y_547)))), ";", ToStr(Call(f1_20, V.Undef, ((V)((x0_548 + ((x1_549 - x0_548) * 0.1)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((y_547 - (2D * ToNum(z_546))))))), ";", ToStr(Call(f1_20, V.Undef, ((V)(x1_549)))), " ", ToStr(Call(f1_20, V.Undef, ((V)((y_547 - (9D * ToNum(z_546))))))), ";", ToStr(Call(f1_20, V.Undef, ((V)(x1_549)))), " ", ToStr(Call(f1_20, V.Undef, ((V)((y_547 - (9D * ToNum(z_546))))))), ";", ToStr(Call(f1_20, V.Undef, ((V)(x1_549)))), " ", ToStr(Call(f1_20, V.Undef, ((V)((y_547 - (9D * ToNum(z_546)))))))))), ((V)(19D)), ((V)((-3D))), KT_550)), "<g transform=\"scale(", ToStr(Call(n4_21, V.Undef, z_546)), ")\"><path d=\"M-3 0Q-1.5 -1.8 0 0Q1.5 -1.8 3 0\" stroke=\"#2c3a4a\" stroke-width=\"0.6\" fill=\"none\">", ToStr(Call(an_17, V.Undef, ((V)("d")), ((V)("M-3 0Q-1.5 -1.8 0 0Q1.5 -1.8 3 0;M-3 -1.2Q-1.5 0.6 0 0Q1.5 0.6 3 -1.2;M-3 0Q-1.5 -1.8 0 0Q1.5 -1.8 3 0")), ((V)(0.5)))), "</path></g></g>"));
}
side_483 = Fn((V _arrowThis559, int _argc551, V u_557, V col_558, V _a555, V _a556, V[] _rest552) => {
MC[] _mc568 = _mc;
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(TS_479, "map", ref _mc568[55], Fn((V _arrowThis567, int _argc560, V t_566, V _a563, V _a564, V _a565, V[] _rest561) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, u_557, t_566, ((V)(1D))));
}, 1, "", true)), "join", ref _mc568[56], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(TS_479, "slice", ref _mc568[57]), "reverse", ref _mc568[58]), "map", ref _mc568[59], Fn((V _arrowThis576, int _argc569, V t_575, V _a572, V _a573, V _a574, V[] _rest570) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, u_557, t_575, ((V)(m0_474))));
}, 1, "", true)), "join", ref _mc568[60], ((V)("L")))), "Z\" fill=\"", ToStr(col_558), "\"/>")));
}, 2, "", true);
v_482.V(Add(Call(side_483, V.Undef, ((V)(u0_470)), ((V)("#ece8e0"))), Call(side_483, V.Undef, ((V)(u1_471)), ((V)("#d6d0c4"))))).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(US_480, "map", ref _mc509[61], Fn((V _arrowThis584, int _argc577, V u_583, V _a580, V _a581, V _a582, V[] _rest578) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, u_583, ((V)(t1_473)), ((V)(1D))));
}, 1, "", true)), "join", ref _mc509[62], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(US_480, "slice", ref _mc509[63]), "reverse", ref _mc509[64]), "map", ref _mc509[65], Fn((V _arrowThis592, int _argc585, V u_591, V _a588, V _a589, V _a590, V[] _rest586) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, u_591, ((V)(t1_473)), ((V)(m0_474))));
}, 1, "", true)), "join", ref _mc509[66], ((V)("L")))), "Z\" fill=\"url(#vfw)\"/>"));
v_482.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(US_480, "map", ref _mc509[67], Fn((V _arrowThis600, int _argc593, V u_599, V _a596, V _a597, V _a598, V[] _rest594) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, u_599, ((V)(t1_473)), ((V)(m0_474))));
}, 1, "", true)), "join", ref _mc509[68], ((V)("L")))), "\" stroke=\"#c9a04a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1D * ToNum(InvokeC(G_468, "z", ref _mc509[69], GetC(G_468, "H", ref _ic488[108])))))))), "\" fill=\"none\"/>"));
v_482.S(string.Concat("<path d=\"M", ToStr(InvokeC(G_468, "P", ref _mc509[70], ((V)(u0_470)), ((V)(t0_472)))), "L", ToStr(InvokeC(G_468, "P", ref _mc509[71], ((V)(u0_470)), ((V)(t1_473)))), "L", ToStr(InvokeC(G_468, "P", ref _mc509[72], ((V)(u1_471)), ((V)(t1_473)))), "L", ToStr(InvokeC(G_468, "P", ref _mc509[73], ((V)(u1_471)), ((V)(t0_472)))), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.12\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((2D * ToNum(GetC(G_468, "s", ref _ic488[109]))))))), "\"/>"));
v_482.S(string.Concat("<rect x=\"", ToStr(Call(f1_20, V.Undef, ((V)(((-ToNum(GetC(G_468, "W", ref _ic488[110]))) * 0.4))))), "\" y=\"0\" width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_468, "W", ref _ic488[111])) * 0.12))))), "\" height=\"", ToStr(GetC(G_468, "H", ref _ic488[112])), "\" fill=\"#ffffff\" opacity=\"0.16\" transform=\"skewX(-25)\">", ToStr(Call(at_18, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_468, "W", ref _ic488[113])) * 1.7))))), " 0"))), ((V)(12D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.55;1\"")))), "</rect>"));
rib_484 = new JsStrBuf("");
ribH_485 = new JsStrBuf("");
InvokeC(InvokeC(TS_479, "filter", ref _mc509[76], Fn((V _arrowThis627, int _argc619, V __625, V i_626, V _a623, V _a624, V[] _rest620) => {
return (((ToNum(i_626) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), "forEach", ref _mc509[77], Fn((V _arrowThis608, int _argc601, V t_607, V _a604, V _a605, V _a606, V[] _rest602) => {
MC[] _mc618 = _mc;
V d_609 = default;
d_609 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(US_480, "map", ref _mc618[74], Fn((V _arrowThis617, int _argc610, V u_616, V _a613, V _a614, V _a615, V[] _rest611) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, u_616, t_607, Call(mu_477, V.Undef, u_616)));
}, 1, "", true)), "join", ref _mc618[75], ((V)("L")))).End()));
rib_484.V(d_609);
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis635, int _argc628, V j_634, V _a631, V _a632, V _a633, V[] _rest629) => {
MC[] _mc647 = _mc;
double u_636 = 0;
V d_637 = default;
V g_638 = default;
u_636 = (u0_470 + (((u1_471 - u0_470) * ToNum(Add(j_634, ((V)(1D))))) / 6D));
d_637 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(TS_479, "map", ref _mc647[78], Fn((V _arrowThis646, int _argc639, V t_645, V _a642, V _a643, V _a644, V[] _rest640) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, ((V)(u_636)), t_645, Call(mu_477, V.Undef, ((V)(u_636)))));
}, 1, "", true)), "join", ref _mc647[79], ((V)("L")))).End()));
g_638 = ((V)(string.Concat("M", ToStr(Call(P2_23, V.Undef, Call(hi_476, V.Undef, ((V)(u_636)), ((V)(t1_473)), ((V)(m0_474))))), "L", ToStr(Call(P2_23, V.Undef, Call(hi_476, V.Undef, ((V)(u_636)), ((V)(t1_473)), Call(mu_477, V.Undef, ((V)(u_636)))))))));
rib_484.V(Add(d_637, g_638));
ribH_485.V(d_637);
return default;
}, 1, "", true));
@base_486 = ((V)(string.Concat("M", ToStr(InvokeC(InvokeC(TS_479, "map", ref _mc509[80], Fn((V _arrowThis655, int _argc648, V t_654, V _a651, V _a652, V _a653, V[] _rest649) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, ((V)(u0_470)), t_654, ((V)(m0_474))));
}, 1, "", true)), "join", ref _mc509[81], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(US_480, "map", ref _mc509[82], Fn((V _arrowThis663, int _argc656, V u_662, V _a659, V _a660, V _a661, V[] _rest657) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, u_662, ((V)(t1_473)), ((V)(m0_474))));
}, 1, "", true)), "join", ref _mc509[83], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(TS_479, "slice", ref _mc509[84]), "reverse", ref _mc509[85]), "map", ref _mc509[86], Fn((V _arrowThis671, int _argc664, V t_670, V _a667, V _a668, V _a669, V[] _rest665) => {
return Call(P2_23, V.Undef, Call(hi_476, V.Undef, ((V)(u1_471)), t_670, ((V)(m0_474))));
}, 1, "", true)), "join", ref _mc509[87], ((V)("L")))))));
sw_487 = InvokeC(G_468, "z", ref _mc509[89], InvokeC(G_468, "y", ref _mc509[88], ((V)(0.6))));
v_482.S(string.Concat("<path d=\"", rib_484.Str, "\" stroke=\"#7d8996\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.7 * ToNum(sw_487)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", rib_484.Str, "\" stroke=\"#f4f6f8\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(sw_487)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ribH_485.Str, "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(sw_487)))))), "\" fill=\"none\" transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)(((-0.3) * ToNum(sw_487)))))), " 0)\"/>")).S(string.Concat("<path d=\"", ToStr(@base_486), "\" stroke=\"#8c96a0\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((2.6 * ToNum(sw_487)))))), "\" fill=\"none\"/><path d=\"", ToStr(@base_486), "\" stroke=\"#fbfbfa\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.6 * ToNum(sw_487)))))), "\" fill=\"none\"/>"));
s_481.S(string.Concat("<g clip-path=\"url(#vop)\">", v_482.Str, "</g>"));
s_481.S(string.Concat("<path d=\"", ToStr(O_478), "\" fill=\"none\" stroke=\"#9e7424\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((3.4 * ToNum(GetC(G_468, "s", ref _ic488[114]))))))), "\"/><path d=\"", ToStr(O_478), "\" fill=\"none\" stroke=\"#e2b552\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((2D * ToNum(GetC(G_468, "s", ref _ic488[115]))))))), "\"/><path d=\"", ToStr(O_478), "\" fill=\"none\" stroke=\"#fff0b8\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(GetC(G_468, "s", ref _ic488[116]))))))), "\" transform=\"translate(0 ", ToStr(Call(f1_20, V.Undef, ((V)(((-0.5) * ToNum(GetC(G_468, "s", ref _ic488[117]))))))), ")\"/>"));
return ((V)(JsStrBuf.Begin().S(s_481.Str).V(Call(light_37, V.Undef, G_468, ((V)(0.16)), ((V)(0.04)))).V(Call(mould_35, V.Undef, G_468, ((V)(4.4)), Arr(((V)("#ddd8cf")), ((V)("#f6f3ee")), ((V)("#ebe7e0"))), ((V)("#ffffff")), ((V)(string.Concat("<path d=\"", ToStr(GetC(Call(band_34, V.Undef, G_468, ((V)(4.4)), ((V)(0D)), ((V)(1D))), "lip", ref _ic488[118])), "\" stroke=\"#d4a548\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(GetC(G_468, "s", ref _ic488[119]))))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(GetC(G_468, "s", ref _ic488[120]))))))), ")\"/>"))))).End()));
return default;
}, 1, "cVault", false);
RD_8 = GetC(GV("window", ref _ic672[121]), "RenoDraw", ref _ic672[122]);
X_9 = GetC(GV("window", ref _ic672[123]), "House3D", ref _ic672[124]);
if (!(Truthy(((((((RD_8 is var _t673 && !Truthy(_t673) ? _t673 : GetC(RD_8, "PLUS20", ref _ic672[125])) is var _t674 && !Truthy(_t674) ? _t674 : GetC(RD_8, "H14", ref _ic672[126])) is var _t675 && !Truthy(_t675) ? _t675 : GetC(RD_8, "H11", ref _ic672[127])) is var _t676 && !Truthy(_t676) ? _t676 : GetC(RD_8, "H10", ref _ic672[128])) is var _t677 && !Truthy(_t677) ? _t677 : X_9) is var _t678 && !Truthy(_t678) ? _t678 : GetC(X_9, "K", ref _ic672[129]))))) {
Call(GV("setTimeout", ref _ic672[130]), V.Undef, boot_679.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS21", ref _ic672[131]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic672[132]);
shade_11 = GetC(K_10, "shade", ref _ic672[133]);
N_12 = GetC(RD_8, "N", ref _ic672[134]);
PI_13 = System.Math.PI;
H_14 = GetC(RD_8, "H10", ref _ic672[135]);
{ V _t680 = H_14;
if (_t680.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t680));
{ V _t681 = Get(_t680, "cam");
cam_15 = _t681; }
{ V _t682 = Get(_t680, "rng");
rng_16 = _t682; }
{ V _t683 = Get(_t680, "an");
an_17 = _t683; }
{ V _t684 = Get(_t680, "at");
at_18 = _t684; }
{ V _t685 = Get(_t680, "SPL");
SPL_19 = _t685; }
{ V _t686 = Get(_t680, "f1");
f1_20 = _t686; }
{ V _t687 = Get(_t680, "n4");
n4_21 = _t687; }
{ V _t688 = Get(_t680, "rep");
rep_22 = _t688; }
{ V _t689 = Get(_t680, "P2");
P2_23 = _t689; } }
{ V _t690 = GetC(RD_8, "H11", ref _ic672[136]);
if (_t690.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t690));
{ V _t691 = Get(_t690, "DEF11");
DEF11_24 = _t691; }
{ V _t692 = Get(_t690, "zsort");
zsort_25 = _t692; } }
box3_26 = Fn((V _arrowThis701, int _argc693, V C_699, V o_700, V _a697, V _a698, V[] _rest694) => {
MC[] _mc703 = _mc;
IC[] _ic702 = _ic;
return InvokeC(H_14, "box3", ref _mc703[90], C_699, Object_assign(NewObj(0).V, o_700, Lit(ref _sh[0], _ln[0], V.Null, V.Null, ((V)((Truthy(GetC(o_700, "gl", ref _ic702[138])) ? Min(ToNum(GetC(o_700, "gl", ref _ic702[137])), 0.2) : 0D))), ((V)(1D)), ((V)(0.95)), Call(shade_11, V.Undef, GetC(o_700, "col", ref _ic702[139]), ((V)(0.32))), ((V)(0.5)))));
}, 2, "", true);
cyl3_27 = Fn((V _arrowThis716, int _argc704, V C_710, V a_711, V b_712, V r_713, V[] _rest705) => {
IC[] _ic718 = _ic;
V col_714 = default;
V o_715 = default;
col_714 = (_argc704 > 4 ? _rest705[0] : V.Undef);
o_715 = (_argc704 > 5 ? _rest705[1] : V.Undef);
return Invoke(H_14, "cyl3", C_710, a_711, b_712, r_713, col_714, Object_assign(NewObj(0).V, (o_715 is var _t717 && Truthy(_t717) ? _t717 : NewObj(0).V), Lit(ref _sh[1], _ln[1], ((V)((Truthy((o_715 is var _t719 && !Truthy(_t719) ? _t719 : (SEqS(GetC(o_715, "mat", ref _ic718[140]), "gloss") ? V.True : V.False))) ? "gloss" : "plastic"))), V.Null, (Truthy((o_715 is var _t720 && !Truthy(_t720) ? _t720 : (!GetC(o_715, "olw", ref _ic718[142]).IsNullish ? V.True : V.False))) ? GetC(o_715, "olw", ref _ic718[141]) : ((V)(0.8))), ((V)(0.95)))));
}, 6, "", true);
sph_28 = Fn((V _arrowThis732, int _argc721, V C_727, V q_728, V r_729, V col_730, V[] _rest722) => {
MC[] _mc734 = _mc;
IC[] _ic735 = _ic;
V c_733 = default;
V o_731 = default;
o_731 = (_argc721 > 4 ? _rest722[0] : V.Undef);
c_733 = InvokeC(C_727, "P", ref _mc734[91], q_728);
return ((V)(JsStrBuf.Begin().V(Invoke(H_14, "sph", C_727, q_728, r_729, col_730, o_731)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(c_733, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(c_733, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_729) * ToNum(GetC(C_727, "k", ref _ic735[143]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_730, ((V)(0.35)))), "\" stroke-width=\"0.5\"/>")).End()));
return default;
}, 5, "", true);
mkV_29 = Fn((V _arrowThis743, int _argc736, V F_742, V _a739, V _a740, V _a741, V[] _rest737) => {
MC[] _mc746 = _mc;
IC[] _ic745 = _ic;
V G_744 = default;
G_744 = InvokeC(GetC(RD_8, "H14", ref _ic745[144]), "mk", ref _mc746[92], F_742);
SetC(G_744, "VY", ((V)(((ToNum(GetC(G_744, "H", ref _ic745[145])) * ToNum(GetC(G_744, "W", ref _ic745[146]))) / (2D * ToNum(GetC(G_744, "ins", ref _ic745[147])))))), ref _ic745[148]);
return G_744;
return default;
}, 1, "", true);
FRM_30 = GetC(GetC(RD_8, "H14", ref _ic672[149]), "FRM", ref _ic672[150]);
E_31 = Fn((V _arrowThis756, int _argc747, V G_753, V u_754, V t_755, V _a752, V[] _rest748) => {
MC[] _mc758 = _mc;
IC[] _ic759 = _ic;
V y_757 = default;
y_757 = InvokeC(G_753, "y", ref _mc758[93], t_755);
return Lit(ref _sh[2], _ln[2], InvokeC(G_753, "x", ref _mc758[94], u_754, y_757), y_757, InvokeC(G_753, "z", ref _mc758[95], y_757), ((V)((0.28 + (0.22 * (1D - (ToNum(y_757) / ToNum(GetC(G_753, "H", ref _ic759[151])))))))));
return default;
}, 3, "", true);
lo_32 = Fn((V _arrowThis769, int _argc760, V G_766, V y_767, V dd_768, V _a765, V[] _rest761) => {
IC[] _ic770 = _ic;
return Add(y_767, ((V)(((ToNum(GetC(G_766, "VY", ref _ic770[152])) - ToNum(y_767)) * ToNum(dd_768)))));
}, 3, "", true);
dot_33 = Fn((V _arrowThis781, int _argc771, V x_777, V y_778, V rx_779, V ry_780, V[] _rest772) => {
return ((V)(string.Concat("M", ToStr(Call(n4_21, V.Undef, ((V)((ToNum(x_777) - ToNum(rx_779)))))), " ", ToStr(Call(n4_21, V.Undef, y_778)), "a", ToStr(Call(n4_21, V.Undef, rx_779)), " ", ToStr(Call(n4_21, V.Undef, ry_780)), " 0 1 0 ", ToStr(Call(n4_21, V.Undef, ((V)((2D * ToNum(rx_779)))))), " 0a", ToStr(Call(n4_21, V.Undef, rx_779)), " ", ToStr(Call(n4_21, V.Undef, ry_780)), " 0 1 0 ", ToStr(Call(n4_21, V.Undef, ((V)(((-2D) * ToNum(rx_779)))))), " 0")));
}, 4, "", true);
band_34 = Fn((V _arrowThis792, int _argc782, V G_788, V bw_789, V a_790, V b_791, V[] _rest783) => {
MC[] _mc812 = _mc;
IC[] _ic811 = _ic;
double n_793 = 0;
V w_794 = default;
V L_795 = default;
V R_796 = default;
V sh_797 = default;
V wb_798 = default;
n_793 = 12D;
w_794 = Fn((V _arrowThis806, int _argc799, V y_805, V _a802, V _a803, V _a804, V[] _rest800) => {
MC[] _mc807 = _mc;
return ((V)((ToNum(bw_789) * ToNum(InvokeC(G_788, "z", ref _mc807[96], y_805)))));
}, 1, "", true);
L_795 = Arr();
R_796 = Arr();
{
double i_808 = 0;
i_808 = 0D;
while (true) {
if (!((i_808 <= n_793))) break;
double y_810 = 0;
y_810 = ((ToNum(GetC(G_788, "H", ref _ic811[153])) * i_808) / n_793);
PushC(L_795, ref _mc812[98], Arr(InvokeC(G_788, "x", ref _mc812[97], ((V)(0D)), ((V)(y_810))), ((V)(y_810))));
PushC(R_796, ref _mc812[100], Arr(InvokeC(G_788, "x", ref _mc812[99], ((V)(1D)), ((V)(y_810))), ((V)(y_810))));
i_808++;
}
}
sh_797 = Fn((V _arrowThis822, int _argc813, V P_819, V sg_820, V f_821, V _a818, V[] _rest814) => {
MC[] _mc835 = _mc;
return InvokeC(P_819, "map", ref _mc835[101], FnTup((V _arrowThis834, int _argc823, V _a825, V _a826, V _a827, V _a828, V[] _rest824) => {
V x_831 = default;
V y_833 = default;
{ V _t829 = ListOf(_a825);
{ V _t830 = GetIdx(_t829, 0D);
x_831 = _t830; }
{ V _t832 = GetIdx(_t829, 1D);
y_833 = _t832; }
}
return new Tup(Add(x_831, ((V)((((ToNum(sg_820) * ToNum(Call(w_794, V.Undef, y_833))) * 1.6) * ToNum(f_821))))), y_833);
}, 1, "", true));
}, 3, "", true);
wb_798 = Call(w_794, V.Undef, GetC(G_788, "H", ref _ic811[154]));
return Lit(ref _sh[3], _ln[3], ((V)(string.Concat("M", ToStr(Call(f1_20, V.Undef, Add(GetC(G_788, "ins", ref _ic811[155]), ((V)(((ToNum(wb_798) * 1.6) * ToNum(a_790))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_788, "H", ref _ic811[156])) - (ToNum(wb_798) * ToNum(b_791))))))), "H", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(G_788, "W", ref _ic811[157])) - ToNum(GetC(G_788, "ins", ref _ic811[158]))) - ((ToNum(wb_798) * 1.6) * ToNum(a_790))))))), "V", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_788, "H", ref _ic811[159])) - (ToNum(wb_798) * ToNum(a_790))))))), "H", ToStr(Call(f1_20, V.Undef, Add(GetC(G_788, "ins", ref _ic811[160]), ((V)(((ToNum(wb_798) * 1.6) * ToNum(a_790))))))), "Z"))), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(sh_797, V.Undef, L_795, ((V)(1D)), a_790), "map", ref _mc812[102], P2_23), "join", ref _mc812[103], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(Call(sh_797, V.Undef, L_795, ((V)(1D)), b_791), "reverse", ref _mc812[104]), "map", ref _mc812[105], P2_23), "join", ref _mc812[106], ((V)("L")))).S("Z").End())), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(sh_797, V.Undef, R_796, ((V)((-1D))), a_790), "map", ref _mc812[107], P2_23), "join", ref _mc812[108], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(Call(sh_797, V.Undef, R_796, ((V)((-1D))), b_791), "reverse", ref _mc812[109]), "map", ref _mc812[110], P2_23), "join", ref _mc812[111], ((V)("L")))).S("Z").End())), ((V)(JsStrBuf.Begin().S(string.Concat("M", ToStr(Call(f1_20, V.Undef, Add(GetC(G_788, "ins", ref _ic811[161]), ((V)(((ToNum(wb_798) * 1.6) * ToNum(b_791))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_788, "H", ref _ic811[162])) - (ToNum(wb_798) * ToNum(b_791))))))), "H", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(G_788, "W", ref _ic811[163])) - ToNum(GetC(G_788, "ins", ref _ic811[164]))) - ((ToNum(wb_798) * 1.6) * ToNum(b_791))))))), "M")).V(InvokeC(InvokeC(Call(sh_797, V.Undef, L_795, ((V)(1D)), b_791), "map", ref _mc812[112], P2_23), "join", ref _mc812[113], ((V)("L")))).S("M").V(InvokeC(InvokeC(Call(sh_797, V.Undef, R_796, ((V)((-1D))), b_791), "map", ref _mc812[114], P2_23), "join", ref _mc812[115], ((V)("L")))).End())), wb_798);
return default;
}, 4, "", true);
mould_35 = Fn((V _arrowThis847, int _argc836, V G_842, V bw_843, V cols_844, V lip_845, V[] _rest837) => {
MC[] _mc861 = _mc;
IC[] _ic862 = _ic;
JsStrBuf s_848 = null;
V B_849 = default;
V ex_846 = default;
ex_846 = (_argc836 > 4 ? _rest837[0] : V.Undef);
s_848 = new JsStrBuf("");
InvokeC(cols_844, "forEach", ref _mc861[116], Fn((V _arrowThis858, int _argc850, V c_856, V i_857, V _a854, V _a855, V[] _rest851) => {
IC[] _ic860 = _ic;
V B_859 = default;
B_859 = Call(band_34, V.Undef, G_842, bw_843, ((V)((ToNum(i_857) / ToNum(GetLen(cols_844))))), ((V)((ToNum(Add(i_857, ((V)(1D)))) / ToNum(GetLen(cols_844))))));
s_848.S(string.Concat("<path d=\"", ToStr(GetC(B_859, "back", ref _ic860[165])), "\" fill=\"", ToStr(c_856), "\"/><path d=\"", ToStr(GetC(B_859, "l", ref _ic860[166])), "\" fill=\"", ToStr(Call(shade_11, V.Undef, c_856, ((V)(0.94)))), "\"/><path d=\"", ToStr(GetC(B_859, "r", ref _ic860[167])), "\" fill=\"", ToStr(Call(shade_11, V.Undef, c_856, ((V)(0.87)))), "\"/>"));
return default;
}, 2, "", true));
B_849 = Call(band_34, V.Undef, G_842, bw_843, ((V)(0D)), ((V)(1D)));
return ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(B_849, "lip", ref _ic862[168])), "\" stroke=\"#000000\" stroke-opacity=\"0.12\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.6 * ToNum(GetC(G_842, "s", ref _ic862[169]))))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(GetC(G_842, "s", ref _ic862[170]))))))), ")\"/>")).S(s_848.Str).S(string.Concat("<path d=\"", ToStr(GetC(B_849, "lip", ref _ic862[171])), "\" stroke=\"", ToStr(lip_845), "\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(GetC(G_842, "s", ref _ic862[172]))))))), "\" fill=\"none\"/>")).V((ex_846 is var _t863 && Truthy(_t863) ? _t863 : ((V)("")))).End()));
return default;
}, 5, "", true);
trim_36 = Fn((V _arrowThis874, int _argc864, V G_870, V bw_871, V col_872, V ex_873, V[] _rest865) => {
return Call(mould_35, V.Undef, G_870, bw_871, Arr(col_872), Call(shade_11, V.Undef, col_872, ((V)(1.4))), ex_873);
}, 4, "", true);
light_37 = Fn((V _arrowThis884, int _argc875, V G_881, V a_882, V b_883, V _a880, V[] _rest876) => {
IC[] _ic886 = _ic;
return ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"csh\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"").V(a_882).S("\"/><stop offset=\"0.7\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"0.92\" stop-color=\"#ffffff\" stop-opacity=\"").V((b_883 is var _t885 && Truthy(_t885) ? _t885 : ((V)(0.05)))).S("\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"").V(GetC(G_881, "tr", ref _ic886[173])).S("\" fill=\"url(#csh)\"/>").End()));
}, 3, "", true);
doc_38 = Fn((V _arrowThis895, int _argc887, V G_893, V body_894, V _a891, V _a892, V[] _rest888) => {
MC[] _mc897 = _mc;
IC[] _ic896 = _ic;
return ((V)(JsStrBuf.Begin().S("<defs><clipPath id=\"ctc\"><path d=\"").V(GetC(G_893, "tr", ref _ic896[174])).S("\"/></clipPath>").V(InvokeC(G_893, "b", ref _mc897[117], ((V)(1D)))).V(InvokeC(G_893, "b", ref _mc897[118], ((V)(3D)))).V(InvokeC(G_893, "b", ref _mc897[119], ((V)(6D)))).S("</defs><g clip-path=\"url(#ctc)\">").V(body_894).S("</g>").End()));
}, 2, "", true);
blots_39 = Fn((V _arrowThis910, int _argc898, V G_904, V sd_905, V n_906, V cols_907, V[] _rest899) => {
MC[] _mc924 = _mc;
V R_911 = default;
V op_908 = default;
V w_909 = default;
op_908 = (_argc898 > 4 ? _rest899[0] : V.Undef);
w_909 = (_argc898 > 5 ? _rest899[1] : V.Undef);
R_911 = Call(rng_16, V.Undef, sd_905);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g filter=\"url(#cb6)\" opacity=\"", ToStr(op_908), "\">")).V(InvokeC(Call(rep_22, V.Undef, n_906, Fn((V _arrowThis919, int _argc912, V i_918, V _a915, V _a916, V _a917, V[] _rest913) => {
MC[] _mc923 = _mc;
double t_920 = 0;
V y_921 = default;
V z_922 = default;
t_920 = (0.05 + (ToNum(Call(R_911, V.Undef)) * 0.92));
y_921 = InvokeC(G_904, "y", ref _mc923[120], ((V)(t_920)));
z_922 = InvokeC(G_904, "z", ref _mc923[121], y_921);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, InvokeC(G_904, "x", ref _mc923[122], ((V)(((ToNum(Call(R_911, V.Undef)) * 1.1) - 0.05))), y_921))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, y_921)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(Add(w_909, ((V)((ToNum(Call(R_911, V.Undef)) * ToNum(w_909)))))) * ToNum(z_922)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(((4D + (ToNum(Call(R_911, V.Undef)) * 5D)) * ToNum(z_922)))))), "\" fill=\"", ToStr(GetIdx(cols_907, (ToNum(i_918) % ToNum(GetLen(cols_907))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc924[123], ((V)("")))).S("</g>").End()));
return default;
}, 6, "", true);
web_40 = Fn((V _arrowThis936, int _argc925, V G_931, V u_932, V t_933, V r_934, V[] _rest926) => {
MC[] _mc943 = _mc;
IC[] _ic977 = _ic;
V y_937 = default;
V x_938 = default;
double z_939 = 0;
V A_940 = default;
double sx_941 = 0;
V d_942 = default;
V fl_935 = default;
fl_935 = (_argc925 > 4 ? _rest926[0] : V.Undef);
y_937 = InvokeC(G_931, "y", ref _mc943[124], t_933);
x_938 = InvokeC(G_931, "x", ref _mc943[125], u_932, y_937);
z_939 = (ToNum(InvokeC(G_931, "z", ref _mc943[126], y_937)) * ToNum(r_934));
A_940 = Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis951, int _argc944, V k_950, V _a947, V _a948, V _a949, V[] _rest945) => {
return ((V)((((ToNum(k_950) / 5D) * PI_13) / 2D)));
}, 1, "", true));
sx_941 = (Truthy(fl_935) ? (-1D) : 1D);
d_942 = InvokeC(InvokeC(A_940, "map", ref _mc943[127], Fn((V _arrowThis959, int _argc952, V a_958, V _a955, V _a956, V _a957, V[] _rest953) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_20, V.Undef, x_938)).S(" ").V(Call(f1_20, V.Undef, y_937)).S("l").V(Call(f1_20, V.Undef, ((V)((((sx_941 * FdLibm.Cos(ToNum(a_958))) * 9D) * z_939))))).S(" ").V(Call(f1_20, V.Undef, ((V)((((-FdLibm.Sin(ToNum(a_958))) * 5D) * z_939))))).End()));
}, 1, "", true)), "join", ref _mc943[128], ((V)("")));
InvokeC(Arr(((V)(0.35)), ((V)(0.65)), ((V)(0.95))), "forEach", ref _mc943[131], Fn((V _arrowThis967, int _argc960, V k_966, V _a963, V _a964, V _a965, V[] _rest961) => {
MC[] _mc976 = _mc;
d_942 = ((V)(JsStrBuf.Begin().V(d_942).S("M").V(InvokeC(InvokeC(A_940, "map", ref _mc976[129], Fn((V _arrowThis975, int _argc968, V a_974, V _a971, V _a972, V _a973, V[] _rest969) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, Add(x_938, ((V)(((((sx_941 * FdLibm.Cos(ToNum(a_974))) * 9D) * z_939) * ToNum(k_966))))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(y_937) - (((FdLibm.Sin(ToNum(a_974)) * 5D) * z_939) * ToNum(k_966))))))).End()));
}, 1, "", true)), "join", ref _mc976[130], ((V)("L")))).End()));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_942).S("\" stroke=\"#fbf8f0\" stroke-opacity=\"0.7\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(GetC(G_931, "s", ref _ic977[175]))))))).S("\" fill=\"none\"/>").End()));
return default;
}, 5, "", true);
WALLC_46 = Lit(ref _sh[4], _ln[4], ((V)("#ebe2ca")), ((V)("#9caf8b")), ((V)("#eee2c6")), ((V)("#b98a58")), ((V)("#f2efea")));
CBASE_47 = Lit(ref _sh[5], _ln[5], Arr(((V)("#e6dbbd")), ((V)("#e2d5b2"))), Arr(((V)("#f2eee5")), ((V)("#efeae0"))), Arr(((V)("#e9e0cf")), ((V)("#9c5a33"))), Arr(((V)("#f4eee1")), ((V)("#f6f0e4"))), Arr(((V)("#f3f0ea")), ((V)("#ebe7e0"))));
CEIL21_48 = Lit(ref _sh[6], _ln[6], cPop_41, cCove_42, cBeam_43, cMed_44, cVault_45);
cardOf_49 = Fn((V _arrowThis985, int _argc978, V k_984, V _a981, V _a982, V _a983, V[] _rest979) => {
IC[] _ic988 = _ic;
V G_986 = default;
V w_987 = default;
G_986 = Call(mkV_29, V.Undef, GetC(FRM_30, "card", ref _ic988[176]));
w_987 = GetK(WALLC_46, k_984);
return ((V)(JsStrBuf.Begin().S("<path d=\"M16 26H64V56H16Z\" fill=\"").V(w_987).S("\"/><path d=\"M0 0L16 26V56H0Z\" fill=\"").V(Call(shade_11, V.Undef, w_987, ((V)(0.88)))).S("\"/><path d=\"M80 0L64 26V56H80Z\" fill=\"").V(Call(shade_11, V.Undef, w_987, ((V)(0.8)))).S("\"/><path d=\"M16 26V56M64 26V56\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/>").V(Call(doc_38, V.Undef, G_986, InvokeK(CEIL21_48, k_984, G_986))).S("<path d=\"").V(GetC(G_986, "tr", ref _ic988[177])).S("\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.25\" stroke-width=\"0.5\"/>").End()));
return default;
}, 1, "", true);
DEF21_50 = ((V)(JsStrBuf.Begin().V(DEF11_24).S("<filter id=\"l21b1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.8\"/></filter><filter id=\"l21b3\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"3\"/></filter>").S("<radialGradient id=\"l21w\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff0c0\" stop-opacity=\"0.85\"/><stop offset=\"0.35\" stop-color=\"#ffd27a\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffc060\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"l21c\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#eef8ff\" stop-opacity=\"0.85\"/><stop offset=\"0.35\" stop-color=\"#9fd6ff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#7ab8ff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"l21m\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.3\"><stop offset=\"0\" stop-color=\"#f3dcb8\" stop-opacity=\"0.85\"/><stop offset=\"0.45\" stop-color=\"#c49a6e\" stop-opacity=\"0.62\"/><stop offset=\"1\" stop-color=\"#6a4c36\" stop-opacity=\"0.8\"/></linearGradient>").End()));
glow_51 = Fn((V _arrowThis1001, int _argc989, V C_995, V q_996, V r_997, V op_998, V[] _rest990) => {
MC[] _mc1003 = _mc;
IC[] _ic1004 = _ic;
V c_1002 = default;
V A_999 = default;
V g_1000 = default;
A_999 = (_argc989 > 4 ? _rest990[0] : V.Undef);
g_1000 = (_argc989 > 5 ? _rest990[1] : V.Undef);
c_1002 = InvokeC(C_995, "P", ref _mc1003[132], q_996);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(c_1002, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(c_1002, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_997) * ToNum(GetC(C_995, "k", ref _ic1004[178]))))))), "\" fill=\"url(#", ToStr((g_1000 is var _t1005 && Truthy(_t1005) ? _t1005 : ((V)("l21w")))), ")\" opacity=\"", ToStr(op_998), "\">", ToStr((A_999 is var _t1006 && Truthy(_t1006) ? _t1006 : ((V)("")))), "</circle>")));
return default;
}, 6, "", true);
ring_52 = Fn((V _arrowThis1019, int _argc1007, V C_1013, V y_1014, V r_1015, V a0_1016, V[] _rest1008) => {
V a1_1017 = default;
V n_1018 = default;
a1_1017 = (_argc1007 > 4 ? _rest1008[0] : V.Undef);
n_1018 = (_argc1007 > 5 ? _rest1008[1] : V.Undef);
return Call(rep_22, V.Undef, Add(n_1018, ((V)(1D))), Fn((V _arrowThis1027, int _argc1020, V i_1026, V _a1023, V _a1024, V _a1025, V[] _rest1021) => {
MC[] _mc1029 = _mc;
V a_1028 = default;
a_1028 = Add(a0_1016, ((V)((((ToNum(a1_1017) - ToNum(a0_1016)) * ToNum(i_1026)) / ToNum(n_1018)))));
return InvokeC(C_1013, "p", ref _mc1029[133], ((V)((ToNum(r_1015) * FdLibm.Sin(ToNum(a_1028))))), y_1014, ((V)((ToNum(r_1015) * FdLibm.Cos(ToNum(a_1028))))));
return default;
}, 1, "", true));
}, 6, "", true);
swing_53 = Fn((V _arrowThis1041, int _argc1030, V C_1036, V q_1037, V deg_1038, V T_1039, V[] _rest1031) => {
MC[] _mc1043 = _mc;
V c_1042 = default;
V b_1040 = default;
b_1040 = (_argc1030 > 4 ? _rest1031[0] : V.Undef);
c_1042 = InvokeC(C_1036, "P", ref _mc1043[134], q_1037);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"", NumStr((-ToNum(deg_1038))), " ", ToStr(Call(P2_23, V.Undef, c_1042)), ";", ToStr(deg_1038), " ", ToStr(Call(P2_23, V.Undef, c_1042)), ";", NumStr((-ToNum(deg_1038))), " ", ToStr(Call(P2_23, V.Undef, c_1042)), "\" dur=\"", ToStr(Call(n4_21, V.Undef, T_1039)), "s\" begin=\"", ToStr(Call(n4_21, V.Undef, (b_1040 is var _t1044 && Truthy(_t1044) ? _t1044 : ((V)(0D))))), "s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_19, V.Undef, ((V)(2D)))), "/>")));
return default;
}, 5, "", true);
FLK_54 = Fn((V _arrowThis1053, int _argc1045, V T_1051, V b_1052, V _a1049, V _a1050, V[] _rest1046) => {
return Call(an_17, V.Undef, ((V)("opacity")), ((V)("1;0.88;1;0.66;1;1")), T_1051, b_1052, ((V)(" keyTimes=\"0;0.3;0.45;0.5;0.56;1\"")));
}, 2, "", true);
ellOf_55 = Fn((V _arrowThis1063, int _argc1054, V C_1060, V y_1061, V r_1062, V _a1059, V[] _rest1055) => {
MC[] _mc1066 = _mc;
IC[] _ic1067 = _ic;
V c_1064 = default;
V f_1065 = default;
c_1064 = InvokeC(C_1060, "P", ref _mc1066[135], Arr(((V)(0D)), y_1061, ((V)(0D))));
f_1065 = InvokeC(C_1060, "P", ref _mc1066[136], Arr(((V)((ToNum(r_1062) * FdLibm.Sin(ToNum(GetC(C_1060, "thV", ref _ic1067[179])))))), y_1061, ((V)((ToNum(r_1062) * FdLibm.Cos(ToNum(GetC(C_1060, "thV", ref _ic1067[180]))))))));
InvokeC(C_1060, "P", ref _mc1066[137], Arr(r_1062, y_1061, ((V)(0D))));
InvokeC(C_1060, "P", ref _mc1066[138], Arr(((V)((-ToNum(r_1062)))), y_1061, ((V)(0D))));
InvokeC(C_1060, "P", ref _mc1066[139], Arr(((V)(0D)), y_1061, r_1062));
InvokeC(C_1060, "P", ref _mc1066[140], Arr(((V)(0D)), y_1061, ((V)((-ToNum(r_1062))))));
return Lit(ref _sh[7], _ln[7], GetI(c_1064, 0), GetI(c_1064, 1), ((V)((ToNum(r_1062) * ToNum(GetC(C_1060, "k", ref _ic1067[181]))))), ((V)(Max(0.3, System.Math.Abs((ToNum(GetI(f_1065, 1)) - ToNum(GetI(c_1064, 1))))))));
return default;
}, 3, "", true);
SetC(N_12, "dome21", Fn((V _arrowThis1075, int _argc1068, V S_1074, V _a1071, V _a1072, V _a1073, V[] _rest1069) => {
IC[] _ic1122 = _ic;
double T_1076 = 0;
V D_1077 = default;
T_1076 = 12D;
D_1077 = Lit(ref _sh[8], _ln[8], ((V)(30D)), ((V)(30D)), ((V)(1.6)), ((V)("ceil")), Fn((V _arrowThis1084, int _argc1078, V _a1080, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
return Arr();
}, 0, "build", true));
SetC(D_1077, "fx", Fn((V _arrowThis1092, int _argc1085, V ctx_1091, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
MC[] _mc1104 = _mc;
IC[] _ic1103 = _ic;
V C_1093 = default;
V k_1094 = default;
double R0_1095 = 0;
double yR_1096 = 0;
V e_1097 = default;
V bot_1098 = default;
double rd_1099 = 0;
V g_1100 = default;
V d_1101 = default;
JsStrBuf s_1102 = null;
C_1093 = Call(cam_15, V.Undef, ctx_1091);
k_1094 = GetC(C_1093, "k", ref _ic1103[182]);
R0_1095 = 12.5;
yR_1096 = (T_1076 - 2.2);
e_1097 = Call(ellOf_55, V.Undef, C_1093, ((V)(yR_1096)), ((V)(R0_1095)));
bot_1098 = InvokeC(C_1093, "P", ref _mc1104[141], Arr(((V)(0D)), ((V)((yR_1096 - 7.5))), ((V)(0D))));
rd_1099 = Max(ToNum(Add(GetC(e_1097, "ry", ref _ic1103[183]), ((V)(1D)))), (ToNum(GetI(bot_1098, 1)) - ToNum(GetC(e_1097, "y", ref _ic1103[184]))));
g_1100 = InvokeC(C_1093, "u", ref _mc1104[142], ((V)("dg")));
d_1101 = ((V)(string.Concat("M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "x", ref _ic1103[185])) - ToNum(GetC(e_1097, "rx", ref _ic1103[186]))))))), " ", ToStr(Call(f1_20, V.Undef, GetC(e_1097, "y", ref _ic1103[187]))), "A", ToStr(Call(f1_20, V.Undef, GetC(e_1097, "rx", ref _ic1103[188]))), " ", ToStr(Call(f1_20, V.Undef, ((V)(rd_1099)))), " 0 0 0 ", ToStr(Call(f1_20, V.Undef, Add(GetC(e_1097, "x", ref _ic1103[189]), GetC(e_1097, "rx", ref _ic1103[190])))), " ", ToStr(Call(f1_20, V.Undef, GetC(e_1097, "y", ref _ic1103[191]))), "A", ToStr(Call(f1_20, V.Undef, GetC(e_1097, "rx", ref _ic1103[192]))), " ", ToStr(Call(f1_20, V.Undef, GetC(e_1097, "ry", ref _ic1103[193]))), " 0 0 0 ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "x", ref _ic1103[194])) - ToNum(GetC(e_1097, "rx", ref _ic1103[195]))))))), " ", ToStr(Call(f1_20, V.Undef, GetC(e_1097, "y", ref _ic1103[196]))), "Z")));
s_1102 = JsStrBuf.Local(string.Concat("<defs><radialGradient id=\"", ToStr(g_1100), "\" gradientUnits=\"userSpaceOnUse\" cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "x", ref _ic1103[197])) - (ToNum(GetC(e_1097, "rx", ref _ic1103[198])) * 0.3)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, Add(GetC(e_1097, "y", ref _ic1103[199]), ((V)((rd_1099 * 0.2)))))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "rx", ref _ic1103[200])) * 1.3))))), "\"><stop offset=\"0\" stop-color=\"#fff7d2\"/><stop offset=\"0.45\" stop-color=\"#f1d98e\"/><stop offset=\"0.85\" stop-color=\"#d6ad56\"/><stop offset=\"1\" stop-color=\"#b08436\"/></radialGradient></defs>"));
s_1102.V(Add(Call(glow_51, V.Undef, C_1093, Arr(((V)(0D)), ((V)(T_1076)), ((V)(0D))), ((V)(30D)), ((V)(0.6)), Call(FLK_54, V.Undef, ((V)(6.1)))), Call(cyl3_27, V.Undef, C_1093, Arr(((V)(0D)), ((V)(yR_1096)), ((V)(0D))), Arr(((V)(0D)), ((V)(T_1076)), ((V)(0D))), ((V)((R0_1095 + 0.7))), ((V)("#dcd6c8")))));
s_1102.S(string.Concat("<path d=\"", ToStr(d_1101), "\" fill=\"url(#", ToStr(g_1100), ")\" stroke=\"#a37a34\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(k_1094)))))), "\"/>"));
s_1102.S(string.Concat("<g opacity=\"0.55\">", ToStr(InvokeC(InvokeC(Arr(Arr(((V)((-3.2))), ((V)(0.62)), ((V)(0.3))), Arr(((V)(1.8)), ((V)(0.7)), ((V)((-0.5)))), Arr(((V)(4.6)), ((V)(0.5)), ((V)(1D)))), "map", ref _mc1104[143], Fn((V _arrowThis1118, int _argc1105, V _a1107, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
IC[] _ic1121 = _ic;
V x_1119 = default;
V y_1120 = default;
V dx_1113 = default;
V f_1115 = default;
V r_1117 = default;
{ V _t1111 = ListOf(_a1107);
{ V _t1112 = GetIdx(_t1111, 0D);
dx_1113 = _t1112; }
{ V _t1114 = GetIdx(_t1111, 1D);
f_1115 = _t1114; }
{ V _t1116 = GetIdx(_t1111, 2D);
r_1117 = _t1116; }
}
x_1119 = Add(GetC(e_1097, "x", ref _ic1121[201]), ((V)((ToNum(dx_1113) * ToNum(k_1094)))));
y_1120 = Add(GetC(e_1097, "y", ref _ic1121[202]), ((V)((rd_1099 * ToNum(f_1115)))));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, x_1119)), "\" cy=\"", ToStr(Call(f1_20, V.Undef, y_1120)), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(k_1094)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.38 * ToNum(k_1094)))))), "\" fill=\"#4e3a1a\" transform=\"rotate(", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_1117) * 40D))))), " ", ToStr(Call(f1_20, V.Undef, x_1119)), " ", ToStr(Call(f1_20, V.Undef, y_1120)), ")\"/><path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(x_1119) - (0.9 * ToNum(k_1094))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(y_1120) - (0.4 * ToNum(k_1094))))))), "l", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1094)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(k_1094)))))), "M", ToStr(Call(f1_20, V.Undef, Add(x_1119, ((V)((0.9 * ToNum(k_1094))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(y_1120) - (0.3 * ToNum(k_1094))))))), "l", ToStr(Call(f1_20, V.Undef, ((V)(((-0.5) * ToNum(k_1094)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(k_1094)))))), "M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(x_1119) - (0.8 * ToNum(k_1094))))))), " ", ToStr(Call(f1_20, V.Undef, Add(y_1120, ((V)((0.5 * ToNum(k_1094))))))), "l", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(k_1094)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-0.3) * ToNum(k_1094)))))), "\" stroke=\"#4e3a1a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.15 * ToNum(k_1094)))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1104[144], ((V)("")))), "</g>"));
s_1102.S(string.Concat("<g>", ToStr(Call(FLK_54, V.Undef, ((V)(6.1)))), "<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(e_1097, "x", ref _ic1103[203]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, Add(GetC(e_1097, "y", ref _ic1103[204]), ((V)((rd_1099 * 0.42)))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "rx", ref _ic1103[205])) * 0.5))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((rd_1099 * 0.32))))), "\" fill=\"#fffbe6\" opacity=\"0.75\" filter=\"url(#l21b1)\"/></g>"));
s_1102.S(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "x", ref _ic1103[206])) - (ToNum(GetC(e_1097, "rx", ref _ic1103[207])) * 0.7)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetC(e_1097, "y", ref _ic1103[208]), ((V)((rd_1099 * 0.25)))))), "Q", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "x", ref _ic1103[209])) - (ToNum(GetC(e_1097, "rx", ref _ic1103[210])) * 0.55)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetC(e_1097, "y", ref _ic1103[211]), ((V)((rd_1099 * 0.7)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetC(e_1097, "x", ref _ic1103[212])) - (ToNum(GetC(e_1097, "rx", ref _ic1103[213])) * 0.15)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetC(e_1097, "y", ref _ic1103[214]), ((V)((rd_1099 * 0.86)))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(k_1094)))))), "\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\"/>"));
s_1102.V(Add(Call(cyl3_27, V.Undef, C_1093, Arr(((V)(0D)), ((V)((yR_1096 - 7.1))), ((V)(0D))), Arr(((V)(0D)), ((V)((yR_1096 - 7.9))), ((V)(0D))), ((V)(1.6)), ((V)("#c9ced2")), Lit(ref _sh[9], _ln[9], ((V)("gloss")), ((V)(0.4)))), Call(sph_28, V.Undef, C_1093, Arr(((V)(0D)), ((V)((yR_1096 - 8.4))), ((V)(0D))), ((V)(0.9)), ((V)("#dfe3e6")))));
return Lit(ref _sh[10], _ln[10], DEF21_50, ((V)(s_1102.Str)), InvokeC(C_1093, "bb", ref _mc1104[145], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1122[215]);
return D_1077;
return default;
}, 1, "", true), ref _ic672[216]);
SetC(N_12, "rattan21", Fn((V _arrowThis1130, int _argc1123, V S_1129, V _a1126, V _a1127, V _a1128, V[] _rest1124) => {
IC[] _ic1253 = _ic;
double T_1131 = 0;
V D_1132 = default;
V prof_1133 = default;
V rr_1134 = default;
T_1131 = 48D;
D_1132 = Lit(ref _sh[11], _ln[11], ((V)(40D)), ((V)(40D)), ((V)(1.6)), ((V)("ceil")), Fn((V _arrowThis1141, int _argc1135, V _a1137, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
return Arr();
}, 0, "build", true));
prof_1133 = Arr(Arr(((V)((T_1131 - 15D))), ((V)(4D))), Arr(((V)((T_1131 - 18D))), ((V)(9.5))), Arr(((V)((T_1131 - 22D))), ((V)(13.5))), Arr(((V)((T_1131 - 30D))), ((V)(16.6))), Arr(((V)((T_1131 - 38D))), ((V)(17.8))), Arr(((V)(6D)), ((V)(18.2))));
rr_1134 = Fn((V _arrowThis1149, int _argc1142, V y_1148, V _a1145, V _a1146, V _a1147, V[] _rest1143) => {
{
double i_1150 = 0;
i_1150 = 1D;
while (true) {
if (!(Lt(((V)(i_1150)), GetLen(prof_1133)))) break;
V ya_1152 = default;
V ra_1153 = default;
V yb_1154 = default;
V rb_1155 = default;
{ V _t1156 = GetIdx(prof_1133, (i_1150 - 1D));
{ V _t1157 = ListOf(_t1156);
{ V _t1158 = GetIdx(_t1157, 0D);
ya_1152 = _t1158; }
{ V _t1159 = GetIdx(_t1157, 1D);
ra_1153 = _t1159; }
} }
{ V _t1160 = GetIdx(prof_1133, i_1150);
{ V _t1161 = ListOf(_t1160);
{ V _t1162 = GetIdx(_t1161, 0D);
yb_1154 = _t1162; }
{ V _t1163 = GetIdx(_t1161, 1D);
rb_1155 = _t1163; }
} }
if (Ge(y_1148, yb_1154)) {
return Add(ra_1153, ((V)((((ToNum(rb_1155) - ToNum(ra_1153)) * (ToNum(ya_1152) - ToNum(y_1148))) / (ToNum(ya_1152) - ToNum(yb_1154))))));
}
i_1150++;
}
}
return ((V)(18.2));
return default;
}, 1, "", true);
SetC(D_1132, "fx", Fn((V _arrowThis1171, int _argc1164, V ctx_1170, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
MC[] _mc1240 = _mc;
IC[] _ic1183 = _ic;
V C_1172 = default;
V k_1173 = default;
V R_1174 = default;
JsStrBuf sp_1175 = null;
JsStrBuf sh_1176 = null;
double NS_1177 = 0;
double NY_1178 = 0;
V ys_1179 = default;
JsStrBuf st_1180 = null;
V arc_1181 = default;
V top_1182 = default;
C_1172 = Call(cam_15, V.Undef, ctx_1170);
k_1173 = GetC(C_1172, "k", ref _ic1183[217]);
R_1174 = Call(rng_16, V.Undef, ((V)("rat21")));
sp_1175 = new JsStrBuf("");
sh_1176 = JsStrBuf.Local("");
Call(rep_22, V.Undef, ((V)(16D)), Fn((V _arrowThis1191, int _argc1184, V i_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
MC[] _mc1195 = _mc;
double a_1192 = 0;
double r_1193 = 0;
V q_1194 = default;
a_1192 = ((((ToNum(i_1190) / 16D) * 2D) * PI_13) + (ToNum(Call(R_1174, V.Undef)) * 0.3));
r_1193 = (12D + (ToNum(Call(R_1174, V.Undef)) * 18D));
q_1194 = InvokeC(C_1172, "p", ref _mc1195[146], ((V)((r_1193 * FdLibm.Sin(a_1192)))), ((V)(T_1131)), ((V)((r_1193 * FdLibm.Cos(a_1192)))));
sp_1175.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetI(q_1194, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(q_1194, 1))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(Add(((V)(1.2)), Call(R_1174, V.Undef))) * ToNum(k_1173)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.55 * ToNum(k_1173)))))), "\" fill=\"#ffe2a6\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.2;0.75;0.2")), Call(n4_21, V.Undef, ((V)((2.6 + (ToNum(Call(R_1174, V.Undef)) * 2.4))))), Call(n4_21, V.Undef, ((V)(((-ToNum(Call(R_1174, V.Undef))) * 3D)))), Call(SPL_19, V.Undef, ((V)(2D))))), "</ellipse>"));
return default;
}, 1, "", true));
sh_1176.V(Add(Call(glow_51, V.Undef, C_1172, Arr(((V)(0D)), ((V)(2D)), ((V)(0D))), ((V)(24D)), ((V)(0.55))), Call(cyl3_27, V.Undef, C_1172, Arr(((V)(0D)), ((V)((T_1131 - 1.6))), ((V)(0D))), Arr(((V)(0D)), ((V)((T_1131 - 15D))), ((V)(0D))), ((V)(0.35)), ((V)("#2a2420")), Lit(ref _sh[12], _ln[12], ((V)(0.3))))));
{
double i_1196 = 0;
i_1196 = 1D;
while (true) {
if (!(Lt(((V)(i_1196)), GetLen(prof_1133)))) break;
sh_1176.V(Call(cyl3_27, V.Undef, C_1172, Arr(((V)(0D)), GetI(GetIdx(prof_1133, (i_1196 - 1D)), 0), ((V)(0D))), Arr(((V)(0D)), GetI(GetIdx(prof_1133, i_1196), 0), ((V)(0D))), GetI(GetIdx(prof_1133, (i_1196 - 1D)), 1), ((V)("#f7cf84")), Lit(ref _sh[13], _ln[13], GetI(GetIdx(prof_1133, i_1196), 1), ((V)(0D)))));
i_1196++;
}
}
NS_1177 = 22D;
NY_1178 = 16D;
ys_1179 = Call(rep_22, V.Undef, ((V)(NY_1178)), Fn((V _arrowThis1205, int _argc1198, V i_1204, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
return ((V)(((T_1131 - 15D) + (((6D - (T_1131 - 15D)) * ToNum(i_1204)) / (NY_1178 - 1D)))));
}, 1, "", true));
st_1180 = new JsStrBuf("");
InvokeC(Arr(((V)(1D)), ((V)((-1D)))), "forEach", ref _mc1240[149], Fn((V _arrowThis1213, int _argc1206, V sg_1212, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
return Call(rep_22, V.Undef, ((V)(NS_1177)), Fn((V _arrowThis1221, int _argc1214, V j_1220, V _a1217, V _a1218, V _a1219, V[] _rest1215) => {
MC[] _mc1239 = _mc;
JsStrBuf d_1222 = null;
V on_1223 = default;
d_1222 = new JsStrBuf("");
on_1223 = (false ? V.True : V.False);
InvokeC(ys_1179, "forEach", ref _mc1239[148], Fn((V _arrowThis1232, int _argc1224, V y_1230, V i_1231, V _a1228, V _a1229, V[] _rest1225) => {
MC[] _mc1238 = _mc;
IC[] _ic1237 = _ic;
double f_1233 = 0;
double a_1234 = 0;
V vis_1235 = default;
V q_1236 = default;
f_1233 = (ToNum(i_1231) / (NY_1178 - 1D));
a_1234 = ((((2D * PI_13) * ToNum(j_1220)) / NS_1177) + ((ToNum(sg_1212) * 1.25) * f_1233));
vis_1235 = ((FdLibm.Cos((a_1234 - ToNum(GetC(C_1172, "thV", ref _ic1237[218])))) > 0.02) ? V.True : V.False);
q_1236 = InvokeC(C_1172, "p", ref _mc1238[147], ((V)((ToNum(Call(rr_1134, V.Undef, y_1230)) * FdLibm.Sin(a_1234)))), y_1230, ((V)((ToNum(Call(rr_1134, V.Undef, y_1230)) * FdLibm.Cos(a_1234)))));
if (Truthy(vis_1235)) {
d_1222.S((Truthy(on_1223) ? "L" : "M")).V(Call(P2_23, V.Undef, q_1236));
on_1223 = (true ? V.True : V.False);
} else {
on_1223 = (false ? V.True : V.False);
}
return default;
}, 2, "", true));
st_1180.S(d_1222.Str);
return default;
}, 1, "", true));
}, 1, "", true));
sh_1176.S(string.Concat("<path d=\"", st_1180.Str, "\" stroke=\"#7e4f22\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.25 * ToNum(k_1173)))))), "\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", st_1180.Str, "\" stroke=\"#c48a4c\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(k_1173)))))), "\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", st_1180.Str, "\" stroke=\"#ebc08a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.25 * ToNum(k_1173)))))), "\" fill=\"none\" transform=\"translate(", ToStr(Call(f1_20, V.Undef, ((V)(((-0.2) * ToNum(k_1173)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)(((-0.2) * ToNum(k_1173)))))), ")\"/>"));
arc_1181 = Fn((V _arrowThis1249, int _argc1241, V y_1247, V w_1248, V _a1245, V _a1246, V[] _rest1242) => {
MC[] _mc1252 = _mc;
IC[] _ic1251 = _ic;
V P_1250 = default;
P_1250 = Call(ring_52, V.Undef, C_1172, y_1247, Add(Call(rr_1134, V.Undef, y_1247), ((V)(0.15))), ((V)((ToNum(GetC(C_1172, "thV", ref _ic1251[219])) - (PI_13 / 2D)))), Add(GetC(C_1172, "thV", ref _ic1251[220]), ((V)((PI_13 / 2D)))), ((V)(22D)));
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_1250, "map", ref _mc1252[150], P2_23), "join", ref _mc1252[151], ((V)("L")))), "\" stroke=\"#6e431c\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(w_1248) * ToNum(k_1173)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M", ToStr(InvokeC(InvokeC(P_1250, "map", ref _mc1252[152], P2_23), "join", ref _mc1252[153], ((V)("L")))), "\" stroke=\"#d29a5a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(w_1248) * 0.45) * ToNum(k_1173)))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_20, V.Undef, ((V)((((-ToNum(w_1248)) * 0.2) * ToNum(k_1173)))))), ")\" stroke-linecap=\"round\"/>")));
return default;
}, 2, "", true);
sh_1176.V(Add(Add(Add(Call(arc_1181, V.Undef, ((V)((T_1131 - 15.4))), ((V)(1.4))), Call(arc_1181, V.Undef, ((V)((T_1131 - 22D))), ((V)(0.9)))), Call(arc_1181, V.Undef, ((V)((T_1131 - 38D))), ((V)(0.9)))), Call(arc_1181, V.Undef, ((V)(6.4)), ((V)(1.9)))));
top_1182 = Call(cyl3_27, V.Undef, C_1172, Arr(((V)(0D)), ((V)((T_1131 - 1.6))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_1131)), ((V)(0D))), ((V)(3.4)), ((V)("#c99a5a")), Lit(ref _sh[14], _ln[14], ((V)(0.5))));
return Lit(ref _sh[15], _ln[15], DEF21_50, ((V)(JsStrBuf.Begin().S(sp_1175.Str).V(top_1182).S(string.Concat("<g>", ToStr(Call(swing_53, V.Undef, C_1172, Arr(((V)(0D)), ((V)((T_1131 - 1.6))), ((V)(0D))), ((V)(2.2)), ((V)(5.6)))), sh_1176.Str, "</g>")).End())), InvokeC(C_1172, "bb", ref _mc1240[154], ((V)(5D))));
return default;
}, 1, "", true), ref _ic1253[221]);
return D_1132;
return default;
}, 1, "", true), ref _ic672[222]);
SetC(N_12, "sput21", Fn((V _arrowThis1261, int _argc1254, V S_1260, V _a1257, V _a1258, V _a1259, V[] _rest1255) => {
MC[] _mc1293 = _mc;
IC[] _ic1351 = _ic;
double T_1262 = 0;
double HY_1263 = 0;
double L_1264 = 0;
V GD_1265 = default;
V D_1266 = default;
double ph_1267 = 0;
V V_1268 = default;
T_1262 = 40D;
HY_1263 = 19D;
L_1264 = 17D;
GD_1265 = ((V)("#c9a04a"));
D_1266 = Lit(ref _sh[16], _ln[16], ((V)(66D)), ((V)(66D)), ((V)(1.5)), ((V)("ceil")), Fn((V _arrowThis1275, int _argc1269, V _a1271, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
return Arr();
}, 0, "build", true));
ph_1267 = ((1D + System.Math.Sqrt(5D)) / 2D);
V_1268 = InvokeC(Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(ph_1267))), Arr(((V)(0D)), ((V)(1D)), ((V)((-ph_1267)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(ph_1267))), Arr(((V)(0D)), ((V)((-1D))), ((V)((-ph_1267)))), Arr(((V)(1D)), ((V)(ph_1267)), ((V)(0D))), Arr(((V)(1D)), ((V)((-ph_1267))), ((V)(0D))), Arr(((V)((-1D))), ((V)(ph_1267)), ((V)(0D))), Arr(((V)((-1D))), ((V)((-ph_1267))), ((V)(0D))), Arr(((V)(ph_1267)), ((V)(0D)), ((V)(1D))), Arr(((V)(ph_1267)), ((V)(0D)), ((V)((-1D)))), Arr(((V)((-ph_1267))), ((V)(0D)), ((V)(1D))), Arr(((V)((-ph_1267))), ((V)(0D)), ((V)((-1D))))), "map", ref _mc1293[155], FnTup((V _arrowThis1283, int _argc1276, V v_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
IC[] _ic1292 = _ic;
V n_1284 = default;
double c_1285 = 0;
double s2_1286 = 0;
double x_1287 = 0;
double y_1288 = 0;
double z_1289 = 0;
double x2_1290 = 0;
double y2_1291 = 0;
n_1284 = InvokeSpread(GV("Math", ref _ic1292[223]), "hypot", new ArrBuilder().Spread(v_1282).V);
c_1285 = FdLibm.Cos(0.35);
s2_1286 = FdLibm.Sin(0.35);
x_1287 = (ToNum(GetI(v_1282, 0)) / ToNum(n_1284));
y_1288 = (ToNum(GetI(v_1282, 1)) / ToNum(n_1284));
z_1289 = (ToNum(GetI(v_1282, 2)) / ToNum(n_1284));
x2_1290 = ((x_1287 * c_1285) - (y_1288 * s2_1286));
y2_1291 = ((x_1287 * s2_1286) + (y_1288 * c_1285));
return new Tup(((V)(x2_1290)), ((V)(y2_1291)), ((V)(z_1289)));
return default;
}, 1, "", true));
SetC(D_1266, "fx", Fn((V _arrowThis1301, int _argc1294, V ctx_1300, V _a1297, V _a1298, V _a1299, V[] _rest1295) => {
MC[] _mc1333 = _mc;
IC[] _ic1309 = _ic;
V C_1302 = default;
V v_1303 = default;
V A_1304 = default;
V isF_1305 = default;
V Ab_1306 = default;
V Af_1307 = default;
V s_1308 = default;
C_1302 = Call(cam_15, V.Undef, ctx_1300);
v_1303 = GetC(C_1302, "v", ref _ic1309[224]);
A_1304 = Arr();
InvokeC(V_1268, "forEach", ref _mc1333[157], Fn((V _arrowThis1318, int _argc1310, V d_1316, V i_1317, V _a1314, V _a1315, V[] _rest1311) => {
MC[] _mc1332 = _mc;
V p_1319 = default;
V e_1320 = default;
V b_1321 = default;
p_1319 = FnTup((V _arrowThis1330, int _argc1322, V r_1328, V o_1329, V _a1326, V _a1327, V[] _rest1323) => {
return new Tup(((V)((ToNum(GetI(d_1316, 0)) * ToNum(r_1328)))), Add(((V)((HY_1263 + (ToNum(GetI(d_1316, 1)) * ToNum(r_1328))))), (o_1329 is var _t1331 && Truthy(_t1331) ? _t1331 : ((V)(0D)))), ((V)((ToNum(GetI(d_1316, 2)) * ToNum(r_1328)))));
}, 2, "", true);
e_1320 = Call(p_1319, V.Undef, ((V)(L_1264)));
b_1321 = Call(p_1319, V.Undef, ((V)((L_1264 + 3.4))));
PushC(A_1304, ref _mc1332[156], Lit(ref _sh[20], _ln[20], e_1320, Add(Add(Add(Call(cyl3_27, V.Undef, C_1302, Call(p_1319, V.Undef, ((V)(3D))), e_1320, ((V)(0.42)), GD_1265, Lit(ref _sh[17], _ln[17], ((V)("gloss")), ((V)(0.35)))), Call(cyl3_27, V.Undef, C_1302, e_1320, Call(p_1319, V.Undef, ((V)((L_1264 + 1.5)))), ((V)(0.95)), ((V)("#a7802f")), Lit(ref _sh[18], _ln[18], ((V)("gloss")), ((V)(0.35))))), Call(glow_51, V.Undef, C_1302, b_1321, ((V)(7D)), ((V)(0.75)), Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.5;0.95;0.5")), ((V)((2.2 + ((ToNum(i_1317) % 4D) * 0.55)))), ((V)(((-ToNum(i_1317)) * 0.37))), Call(SPL_19, V.Undef, ((V)(2D)))))), Call(sph_28, V.Undef, C_1302, b_1321, ((V)(1.9)), ((V)("#fff5d8")), Lit(ref _sh[19], _ln[19], ((V)(0.96)))))));
return default;
}, 2, "", true));
isF_1305 = Fn((V _arrowThis1341, int _argc1334, V o_1340, V _a1337, V _a1338, V _a1339, V[] _rest1335) => {
IC[] _ic1342 = _ic;
return ((((ToNum(GetI(GetC(o_1340, "q", ref _ic1342[225]), 0)) * ToNum(GetI(v_1303, 0))) + (ToNum(GetI(GetC(o_1340, "q", ref _ic1342[226]), 2)) * ToNum(GetI(v_1303, 2)))) > 0D) ? V.True : V.False);
}, 1, "", true);
Ab_1306 = InvokeC(A_1304, "filter", ref _mc1333[158], Fn((V _arrowThis1350, int _argc1343, V o_1349, V _a1346, V _a1347, V _a1348, V[] _rest1344) => {
return (!(Truthy(Call(isF_1305, V.Undef, o_1349))) ? V.True : V.False);
}, 1, "", true));
Af_1307 = InvokeC(A_1304, "filter", ref _mc1333[159], isF_1305);
s_1308 = Add(Add(Add(Add(Call(glow_51, V.Undef, C_1302, Arr(((V)(0D)), ((V)(HY_1263)), ((V)(0D))), ((V)(46D)), ((V)(0.5)), Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.4;0.6;0.4")), ((V)(5D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))), Call(zsort_25, V.Undef, C_1302, Ab_1306)), Call(cyl3_27, V.Undef, C_1302, Arr(((V)(0D)), ((V)((HY_1263 + 3D))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_1262)), ((V)(0D))), ((V)(0.6)), GD_1265, Lit(ref _sh[21], _ln[21], ((V)("gloss")), ((V)(0.35))))), Call(sph_28, V.Undef, C_1302, Arr(((V)(0D)), ((V)(HY_1263)), ((V)(0D))), ((V)(3.8)), GD_1265)), Call(zsort_25, V.Undef, C_1302, Af_1307));
return Lit(ref _sh[23], _ln[23], DEF21_50, ((V)(JsStrBuf.Begin().V(Call(cyl3_27, V.Undef, C_1302, Arr(((V)(0D)), ((V)((T_1262 - 1.2))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_1262)), ((V)(0D))), ((V)(4.4)), GD_1265, Lit(ref _sh[22], _ln[22], ((V)("gloss"))))).S(string.Concat("<g>", ToStr(Call(swing_53, V.Undef, C_1302, Arr(((V)(0D)), ((V)(T_1262)), ((V)(0D))), ((V)(1.2)), ((V)(7D)))), ToStr(s_1308), "</g>")).End())), InvokeC(C_1302, "bb", ref _mc1333[160], ((V)(5D))));
return default;
}, 1, "", true), ref _ic1351[227]);
return D_1266;
return default;
}, 1, "", true), ref _ic672[228]);
SetC(N_12, "mura21", Fn((V _arrowThis1359, int _argc1352, V S_1358, V _a1355, V _a1356, V _a1357, V[] _rest1353) => {
IC[] _ic1500 = _ic;
double T_1360 = 0;
V GD_1361 = default;
V TI_1362 = default;
V D_1363 = default;
T_1360 = 60D;
GD_1361 = ((V)("#c9a04a"));
TI_1362 = Arr(Lit(ref _sh[24], _ln[24], ((V)(45D)), ((V)(8D)), ((V)(8D)), ((V)(8D))), Lit(ref _sh[25], _ln[25], ((V)(33D)), ((V)(13D)), ((V)(11D)), ((V)(10D))), Lit(ref _sh[26], _ln[26], ((V)(20D)), ((V)(18.5)), ((V)(14D)), ((V)(12D))));
D_1363 = Lit(ref _sh[27], _ln[27], ((V)(46D)), ((V)(46D)), ((V)(1.6)), ((V)("ceil")), Fn((V _arrowThis1370, int _argc1364, V _a1366, V _a1367, V _a1368, V _a1369, V[] _rest1365) => {
return Arr();
}, 0, "build", true));
SetC(D_1363, "fx", Fn((V _arrowThis1378, int _argc1371, V ctx_1377, V _a1374, V _a1375, V _a1376, V[] _rest1372) => {
MC[] _mc1434 = _mc;
IC[] _ic1393 = _ic;
V C_1379 = default;
V k_1380 = default;
V v_1381 = default;
V L_1382 = default;
JsStrBuf gl_1383 = null;
V rp_1384 = default;
double n_1385 = 0;
V isF_1386 = default;
V Lb_1387 = default;
V Lf_1388 = default;
V bk_1389 = default;
V rings_1390 = default;
V arms_1391 = default;
V body_1392 = default;
C_1379 = Call(cam_15, V.Undef, ctx_1377);
k_1380 = GetC(C_1379, "k", ref _ic1393[229]);
v_1381 = GetC(C_1379, "v", ref _ic1393[230]);
L_1382 = Arr();
gl_1383 = new JsStrBuf("");
rp_1384 = Fn((V _arrowThis1402, int _argc1394, V P_1400, V w_1401, V _a1398, V _a1399, V[] _rest1395) => {
MC[] _mc1403 = _mc;
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_1400, "map", ref _mc1403[161], P2_23), "join", ref _mc1403[162], ((V)("L")))), "\" stroke=\"", ToStr(GD_1361), "\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(w_1401) * ToNum(k_1380)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M", ToStr(InvokeC(InvokeC(P_1400, "map", ref _mc1403[163], P2_23), "join", ref _mc1403[164], ((V)("L")))), "\" stroke=\"#fff0b8\" stroke-opacity=\"0.5\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(w_1401) * 0.3) * ToNum(k_1380)))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_20, V.Undef, ((V)((((-ToNum(w_1401)) * 0.25) * ToNum(k_1380)))))), ")\"/>")));
}, 2, "", true);
n_1385 = 0D;
InvokeC(TI_1362, "forEach", ref _mc1434[167], Fn((V _arrowThis1412, int _argc1404, V t_1410, V ti_1411, V _a1408, V _a1409, V[] _rest1405) => {
IC[] _ic1413 = _ic;
gl_1383.V(Call(glow_51, V.Undef, C_1379, Arr(((V)(0D)), ((V)((ToNum(GetC(t_1410, "y", ref _ic1413[231])) - (ToNum(GetC(t_1410, "h", ref _ic1413[232])) * 0.4)))), ((V)(0D))), ((V)((ToNum(GetC(t_1410, "r", ref _ic1413[233])) * 1.5))), ((V)(0.6)), Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.45;0.7;0.45")), Add(((V)(4D)), ti_1411), ((V)((-ToNum(ti_1411)))), Call(SPL_19, V.Undef, ((V)(2D))))));
Call(rep_22, V.Undef, GetC(t_1410, "n", ref _ic1413[234]), Fn((V _arrowThis1421, int _argc1414, V i_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
MC[] _mc1433 = _mc;
IC[] _ic1432 = _ic;
double a_1422 = 0;
double x_1423 = 0;
double z_1424 = 0;
V p_1425 = default;
double w_1426 = 0;
double h_1427 = 0;
double id_1428 = 0;
V d_1429 = default;
V sw_1430 = default;
V s_1431 = default;
a_1422 = ((((ToNum(i_1420) / ToNum(GetC(t_1410, "n", ref _ic1432[235]))) * 2D) * PI_13) + (ToNum(ti_1411) * 0.4));
x_1423 = (ToNum(GetC(t_1410, "r", ref _ic1432[236])) * FdLibm.Sin(a_1422));
z_1424 = (ToNum(GetC(t_1410, "r", ref _ic1432[237])) * FdLibm.Cos(a_1422));
p_1425 = InvokeC(C_1379, "P", ref _mc1433[165], Arr(((V)(x_1423)), GetC(t_1410, "y", ref _ic1432[238]), ((V)(z_1424))));
w_1426 = ((ToNum(GetC(t_1410, "h", ref _ic1432[239])) * 0.44) * ToNum(k_1380));
h_1427 = (ToNum(GetC(t_1410, "h", ref _ic1432[240])) * ToNum(k_1380));
id_1428 = n_1385++;
d_1429 = ((V)(string.Concat("M", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 0))), " ", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 1))), "C", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 0), ((V)(w_1426))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.22)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 0), ((V)((w_1426 * 0.75)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.86)))))), " ", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 0))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)(h_1427))))), "C", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(p_1425, 0)) - (w_1426 * 0.75)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.86)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(p_1425, 0)) - w_1426))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.22)))))), " ", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 0))), " ", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 1))), "Z")));
sw_1430 = ((V)(string.Concat(ToStr(Call(f1_20, V.Undef, GetI(p_1425, 0))), " ", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 1))))));
s_1431 = ((V)(string.Concat(string.Concat("<g>", ToStr(Call(at_18, V.Undef, ((V)("rotate")), ((V)(string.Concat("-4 ", ToStr(sw_1430), ";4 ", ToStr(sw_1430), ";-4 ", ToStr(sw_1430)))), ((V)((2.8 + ((id_1428 % 5D) * 0.45)))), ((V)(((-id_1428) * 0.31))), Call(SPL_19, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(d_1429), "\" fill=\"url(#l21m)\" stroke=\"#2e2119\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.22 * ToNum(k_1380)))))), "\"/>"), string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(p_1425, 0)) - (w_1426 * 0.45)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.25)))))), "Q", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(p_1425, 0)) - (w_1426 * 0.55)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.6)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(p_1425, 0)) - (w_1426 * 0.15)))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.85)))))), "\" stroke=\"#fff4dc\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(k_1380)))))), "\" fill=\"none\" opacity=\"0.55\" stroke-linecap=\"round\"/>"), string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(p_1425, 0)) - (w_1426 * 0.3)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1425, 1), ((V)((h_1427 * 0.35)))))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(k_1380)))))), "\" fill=\"#ffffff\" opacity=\"0\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)((3D + ((id_1428 % 6D) * 0.5)))), ((V)(((-id_1428) * 0.41))), ((V)(" keyTimes=\"0;0.6;0.68;0.78;1\"")))), "</circle>"), string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(p_1425, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.45 * ToNum(k_1380)))))), "\" fill=\"", ToStr(GD_1361), "\"/></g>"))));
PushC(L_1382, ref _mc1433[166], Lit(ref _sh[28], _ln[28], Arr(((V)(x_1423)), ((V)((ToNum(GetC(t_1410, "y", ref _ic1432[241])) - (ToNum(GetC(t_1410, "h", ref _ic1432[242])) * 0.5)))), ((V)(z_1424))), s_1431));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
isF_1386 = Fn((V _arrowThis1442, int _argc1435, V o_1441, V _a1438, V _a1439, V _a1440, V[] _rest1436) => {
IC[] _ic1443 = _ic;
return ((((ToNum(GetI(GetC(o_1441, "q", ref _ic1443[243]), 0)) * ToNum(GetI(v_1381, 0))) + (ToNum(GetI(GetC(o_1441, "q", ref _ic1443[244]), 2)) * ToNum(GetI(v_1381, 2)))) > 0D) ? V.True : V.False);
}, 1, "", true);
Lb_1387 = InvokeC(L_1382, "filter", ref _mc1434[168], Fn((V _arrowThis1451, int _argc1444, V o_1450, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
return (!(Truthy(Call(isF_1386, V.Undef, o_1450))) ? V.True : V.False);
}, 1, "", true));
Lf_1388 = InvokeC(L_1382, "filter", ref _mc1434[169], isF_1386);
bk_1389 = Add(GetC(C_1379, "thV", ref _ic1393[245]), ((V)(PI_13)));
rings_1390 = Fn((V _arrowThis1460, int _argc1452, V a0_1458, V a1_1459, V _a1456, V _a1457, V[] _rest1453) => {
MC[] _mc1470 = _mc;
return InvokeC(InvokeC(TI_1362, "map", ref _mc1470[170], Fn((V _arrowThis1468, int _argc1461, V t_1467, V _a1464, V _a1465, V _a1466, V[] _rest1462) => {
IC[] _ic1469 = _ic;
return Call(rp_1384, V.Undef, Call(ring_52, V.Undef, C_1379, GetC(t_1467, "y", ref _ic1469[246]), GetC(t_1467, "r", ref _ic1469[247]), a0_1458, a1_1459, ((V)(24D))), ((V)(0.9)));
}, 1, "", true)), "join", ref _mc1470[171], ((V)("")));
}, 2, "", true);
arms_1391 = InvokeC(InvokeC(TI_1362, "map", ref _mc1434[175], Fn((V _arrowThis1478, int _argc1471, V t_1477, V _a1474, V _a1475, V _a1476, V[] _rest1472) => {
MC[] _mc1490 = _mc;
return InvokeC(Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis1486, int _argc1479, V i_1485, V _a1482, V _a1483, V _a1484, V[] _rest1480) => {
MC[] _mc1489 = _mc;
IC[] _ic1488 = _ic;
double a_1487 = 0;
a_1487 = (((ToNum(i_1485) * PI_13) / 2D) + 0.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_23, V.Undef, InvokeC(C_1379, "p", ref _mc1489[172], ((V)(0D)), Add(GetC(t_1477, "y", ref _ic1488[248]), ((V)(3D))), ((V)(0D))))), "L", ToStr(Call(P2_23, V.Undef, InvokeC(C_1379, "p", ref _mc1489[173], ((V)((ToNum(GetC(t_1477, "r", ref _ic1488[249])) * FdLibm.Sin(a_1487)))), GetC(t_1477, "y", ref _ic1488[250]), ((V)((ToNum(GetC(t_1477, "r", ref _ic1488[251])) * FdLibm.Cos(a_1487))))))), "\" stroke=\"", ToStr(GD_1361), "\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1380)))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1490[174], ((V)("")));
}, 1, "", true)), "join", ref _mc1434[176], ((V)("")));
body_1392 = ((V)(JsStrBuf.Begin().S(gl_1383.Str).V(Call(zsort_25, V.Undef, C_1379, Lb_1387)).V(Call(rings_1390, V.Undef, ((V)((ToNum(bk_1389) - (PI_13 / 2D)))), Add(bk_1389, ((V)((PI_13 / 2D)))))).V(arms_1391).V(Call(cyl3_27, V.Undef, C_1379, Arr(((V)(0D)), ((V)(9D)), ((V)(0D))), Arr(((V)(0D)), ((V)((T_1360 - 1.4))), ((V)(0D))), ((V)(0.8)), GD_1361, Lit(ref _sh[29], _ln[29], ((V)("gloss")), ((V)(0.35))))).V(Call(sph_28, V.Undef, C_1379, Arr(((V)(0D)), ((V)(8.6)), ((V)(0D))), ((V)(1.6)), GD_1361)).V(InvokeC(InvokeC(TI_1362, "map", ref _mc1434[177], Fn((V _arrowThis1498, int _argc1491, V t_1497, V _a1494, V _a1495, V _a1496, V[] _rest1492) => {
IC[] _ic1499 = _ic;
return Call(sph_28, V.Undef, C_1379, Arr(((V)(0D)), Add(GetC(t_1497, "y", ref _ic1499[252]), ((V)(2.6))), ((V)(0D))), ((V)(1.3)), GD_1361);
}, 1, "", true)), "join", ref _mc1434[178], ((V)("")))).V(Call(rings_1390, V.Undef, ((V)((ToNum(GetC(C_1379, "thV", ref _ic1393[253])) - (PI_13 / 2D)))), Add(GetC(C_1379, "thV", ref _ic1393[254]), ((V)((PI_13 / 2D)))))).V(Call(zsort_25, V.Undef, C_1379, Lf_1388)).End()));
return Lit(ref _sh[31], _ln[31], DEF21_50, ((V)(JsStrBuf.Begin().V(Call(cyl3_27, V.Undef, C_1379, Arr(((V)(0D)), ((V)((T_1360 - 1.4))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_1360)), ((V)(0D))), ((V)(5D)), GD_1361, Lit(ref _sh[30], _ln[30], ((V)("gloss"))))).S(string.Concat("<g>", ToStr(Call(swing_53, V.Undef, C_1379, Arr(((V)(0D)), ((V)(T_1360)), ((V)(0D))), ((V)(1D)), ((V)(8D)))), ToStr(body_1392), "</g>")).End())), InvokeC(C_1379, "bb", ref _mc1434[179], ((V)(5D))));
return default;
}, 1, "", true), ref _ic1500[255]);
return D_1363;
return default;
}, 1, "", true), ref _ic672[256]);
SetC(N_12, "const21", Fn((V _arrowThis1508, int _argc1501, V S_1507, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
IC[] _ic1665 = _ic;
double T_1509 = 0;
V D_1510 = default;
T_1509 = 52D;
D_1510 = Lit(ref _sh[32], _ln[32], ((V)(90D)), ((V)(90D)), ((V)(1.4)), ((V)("ceil")), Fn((V _arrowThis1517, int _argc1511, V _a1513, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
return Arr();
}, 0, "build", true));
SetC(D_1510, "fx", Fn((V _arrowThis1525, int _argc1518, V ctx_1524, V _a1521, V _a1522, V _a1523, V[] _rest1519) => {
MC[] _mc1560 = _mc;
IC[] _ic1536 = _ic;
V C_1526 = default;
V k_1527 = default;
V R_1528 = default;
V P_1529 = default;
V bob_1530 = default;
V seen_1531 = default;
JsStrBuf ln_1532 = null;
V CR_1533 = default;
V L_1534 = default;
V s_1535 = default;
C_1526 = Call(cam_15, V.Undef, ctx_1524);
k_1527 = GetC(C_1526, "k", ref _ic1536[257]);
R_1528 = Call(rng_16, V.Undef, ((V)("cst21")));
P_1529 = Arr();
Call(rep_22, V.Undef, ((V)(26D)), Fn((V _arrowThis1544, int _argc1537, V i_1543, V _a1540, V _a1541, V _a1542, V[] _rest1538) => {
MC[] _mc1549 = _mc;
double f_1545 = 0;
double a_1546 = 0;
double rd_1547 = 0;
double y_1548 = 0;
f_1545 = (ToNum(i_1543) / 25D);
a_1546 = (((f_1545 * 4.4) * PI_13) + (ToNum(Call(R_1528, V.Undef)) * 0.3));
rd_1547 = ((4D + (32D * (1D - f_1545))) + (ToNum(Call(R_1528, V.Undef)) * 3D));
y_1548 = (((T_1509 - 9D) - (f_1545 * 34D)) + (ToNum(Call(R_1528, V.Undef)) * 2D));
PushC(P_1529, ref _mc1549[180], Lit(ref _sh[33], _ln[33], Arr(((V)((rd_1547 * FdLibm.Sin(a_1546)))), ((V)(Max(6D, y_1548))), ((V)((rd_1547 * FdLibm.Cos(a_1546))))), ((V)((1.4 + (ToNum(Call(R_1528, V.Undef)) * 1.7)))), ((V)(((0.9 + (ToNum(Call(R_1528, V.Undef)) * 1.3)) * ToNum(k_1527)))), ((V)((3D + (ToNum(Call(R_1528, V.Undef)) * 3.4)))), ((V)(((-ToNum(Call(R_1528, V.Undef))) * 4D)))));
return default;
}, 1, "", true));
InvokeC(P_1529, "forEach", ref _mc1560[182], Fn((V _arrowThis1557, int _argc1550, V o_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
MC[] _mc1559 = _mc;
IC[] _ic1558 = _ic;
SetC(o_1556, "p", InvokeC(C_1526, "P", ref _mc1559[181], GetC(o_1556, "q", ref _ic1558[258])), ref _ic1558[259]);
return default;
}, 1, "", true));
bob_1530 = Fn((V _arrowThis1570, int _argc1561, V o_1567, V at2_1568, V v0_1569, V _a1566, V[] _rest1562) => {
IC[] _ic1571 = _ic;
return ((V)(string.Concat("<animate attributeName=\"", ToStr(at2_1568), "\" values=\"", ToStr(Call(f1_20, V.Undef, v0_1569)), ";", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(v0_1569) - ToNum(GetC(o_1567, "A", ref _ic1571[260]))))))), ";", ToStr(Call(f1_20, V.Undef, v0_1569)), "\" dur=\"", ToStr(Call(n4_21, V.Undef, GetC(o_1567, "T", ref _ic1571[261]))), "s\" begin=\"", ToStr(Call(n4_21, V.Undef, GetC(o_1567, "b", ref _ic1571[262]))), "s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_19, V.Undef, ((V)(2D)))), "/>")));
}, 3, "", true);
seen_1531 = NewObj(0).V;
ln_1532 = new JsStrBuf("");
InvokeC(P_1529, "forEach", ref _mc1560[188], Fn((V _arrowThis1580, int _argc1572, V o_1578, V i_1579, V _a1576, V _a1577, V[] _rest1573) => {
MC[] _mc1625 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(P_1529, "map", ref _mc1625[183], FnTup((V _arrowThis1623, int _argc1615, V q_1621, V j_1622, V _a1619, V _a1620, V[] _rest1616) => {
IC[] _ic1624 = _ic;
return new Tup(j_1622, ((V)(Hypot((ToNum(GetI(GetC(q_1621, "q", ref _ic1624[277]), 0)) - ToNum(GetI(GetC(o_1578, "q", ref _ic1624[278]), 0))), (ToNum(GetI(GetC(q_1621, "q", ref _ic1624[279]), 1)) - ToNum(GetI(GetC(o_1578, "q", ref _ic1624[280]), 1))), (ToNum(GetI(GetC(q_1621, "q", ref _ic1624[281]), 2)) - ToNum(GetI(GetC(o_1578, "q", ref _ic1624[282]), 2)))))));
}, 2, "", true)), "filter", ref _mc1625[184], Fn((V _arrowThis1614, int _argc1605, V _a1607, V _a1608, V _a1609, V _a1610, V[] _rest1606) => {
V j_1613 = default;
{ V _t1611 = ListOf(_a1607);
{ V _t1612 = GetIdx(_t1611, 0D);
j_1613 = _t1612; }
}
return (!SEq(j_1613, i_1579) ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc1625[185], Fn((V _arrowThis1604, int _argc1596, V a_1602, V b_1603, V _a1600, V _a1601, V[] _rest1597) => {
return ((V)((ToNum(GetI(a_1602, 1)) - ToNum(GetI(b_1603, 1)))));
}, 2, "", true)), "slice", ref _mc1625[186], ((V)(0D)), ((V)(2D))), "forEach", ref _mc1625[187], Fn((V _arrowThis1590, int _argc1581, V _a1583, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
IC[] _ic1595 = _ic;
V key_1591 = default;
V q_1592 = default;
double len_1593 = 0;
V A1_1594 = default;
V j_1589 = default;
{ V _t1587 = ListOf(_a1583);
{ V _t1588 = GetIdx(_t1587, 0D);
j_1589 = _t1588; }
}
key_1591 = ((V)(JsStrBuf.Begin().N(Min(ToNum(i_1579), ToNum(j_1589))).S("_").N(Max(ToNum(i_1579), ToNum(j_1589))).End()));
if (Truthy(GetK(seen_1531, key_1591))) {
return default;
}
SetK(seen_1531, key_1591, ((V)(1D)));
q_1592 = GetK(P_1529, j_1589);
len_1593 = (Hypot((ToNum(GetI(GetC(q_1592, "p", ref _ic1595[263]), 0)) - ToNum(GetI(GetC(o_1578, "p", ref _ic1595[264]), 0))), (ToNum(GetI(GetC(q_1592, "p", ref _ic1595[265]), 1)) - ToNum(GetI(GetC(o_1578, "p", ref _ic1595[266]), 1)))) + 1D);
A1_1594 = Add(Call(bob_1530, V.Undef, o_1578, ((V)("y1")), GetI(GetC(o_1578, "p", ref _ic1595[267]), 1)), Call(bob_1530, V.Undef, q_1592, ((V)("y2")), GetI(GetC(q_1592, "p", ref _ic1595[268]), 1)));
ln_1532.S(string.Concat("<line x1=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(o_1578, "p", ref _ic1595[269]), 0))), "\" y1=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(o_1578, "p", ref _ic1595[270]), 1))), "\" x2=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(q_1592, "p", ref _ic1595[271]), 0))), "\" y2=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(q_1592, "p", ref _ic1595[272]), 1))), "\" stroke=\"#bfe8ff\" stroke-opacity=\"0.8\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(k_1527)))))), "\">", ToStr(A1_1594), "</line>"));
if (((ToNum(Add(i_1579, j_1589)) % 3D) == 0D)) {
ln_1532.S(string.Concat("<line x1=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(o_1578, "p", ref _ic1595[273]), 0))), "\" y1=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(o_1578, "p", ref _ic1595[274]), 1))), "\" x2=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(q_1592, "p", ref _ic1595[275]), 0))), "\" y2=\"", ToStr(Call(f1_20, V.Undef, GetI(GetC(q_1592, "p", ref _ic1595[276]), 1))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(k_1527)))))), "\" stroke-linecap=\"round\" stroke-dasharray=\"", ToStr(Call(f1_20, V.Undef, ((V)((2D * ToNum(k_1527)))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((len_1593 * 2D))))), "\">", ToStr(A1_1594), "<animate attributeName=\"stroke-dashoffset\" values=\"", ToStr(Call(f1_20, V.Undef, ((V)(len_1593)))), ";", ToStr(Call(f1_20, V.Undef, ((V)((-len_1593))))), "\" dur=\"", ToStr(Call(n4_21, V.Undef, ((V)((1.8 + ((ToNum(i_1579) % 4D) * 0.4)))))), "s\" begin=\"", ToStr(Call(n4_21, V.Undef, ((V)(((-ToNum(i_1579)) * 0.3))))), "s\" repeatCount=\"indefinite\"/></line>"));
}
return default;
}, 1, "", true));
return default;
}, 2, "", true));
CR_1533 = Arr(((V)("#e8f6ff")), ((V)("#f1e6ff")), ((V)("#e4fff4")), ((V)("#fff4e0")));
L_1534 = InvokeC(P_1529, "map", ref _mc1560[194], Fn((V _arrowThis1634, int _argc1626, V o_1632, V i_1633, V _a1630, V _a1631, V[] _rest1627) => {
MC[] _mc1654 = _mc;
IC[] _ic1643 = _ic;
double s_1635 = 0;
V c_1636 = default;
V tp_1637 = default;
V rt_1638 = default;
V bt_1639 = default;
V lf_1640 = default;
V tri_1641 = default;
V g_1642 = default;
s_1635 = (ToNum(GetC(o_1632, "s", ref _ic1643[283])) * ToNum(k_1527));
c_1636 = Arr(((V)(((-0.2) * s_1635))), ((V)(((-0.25) * s_1635))));
tp_1637 = Arr(((V)(0D)), ((V)(((-1.7) * s_1635))));
rt_1638 = Arr(((V)(s_1635)), ((V)(0D)));
bt_1639 = Arr(((V)(0D)), ((V)((1.7 * s_1635))));
lf_1640 = Arr(((V)((-s_1635))), ((V)(0D)));
tri_1641 = Fn((V _arrowThis1653, int _argc1644, V a_1650, V b_1651, V f_1652, V _a1649, V[] _rest1645) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_23, V.Undef, a_1650)), "L", ToStr(Call(P2_23, V.Undef, b_1651)), "L", ToStr(Call(P2_23, V.Undef, c_1636)), "Z\" fill=\"", ToStr(f_1652), "\"/>")));
}, 3, "", true);
g_1642 = ((V)(JsStrBuf.Begin().V(Add(Add(Add(Call(tri_1641, V.Undef, lf_1640, tp_1637, ((V)("#ffffff"))), Call(tri_1641, V.Undef, tp_1637, rt_1638, ((V)("#cfe6ff")))), Call(tri_1641, V.Undef, rt_1638, bt_1639, ((V)("#86aad0")))), Call(tri_1641, V.Undef, bt_1639, lf_1640, ((V)("#b4d0ee"))))).S(string.Concat("<path d=\"M", ToStr(Call(P2_23, V.Undef, tp_1637)), "L", ToStr(Call(P2_23, V.Undef, rt_1638)), "L", ToStr(Call(P2_23, V.Undef, bt_1639)), "L", ToStr(Call(P2_23, V.Undef, lf_1640)), "Z\" fill=\"", ToStr(GetIdx(CR_1533, (ToNum(i_1633) % 4D))), "\" opacity=\"0.35\">", ToStr(Call(an_17, V.Undef, ((V)("fill")), InvokeC(Call(Fn((V _arrowThis1662, int _argc1655, V m_1661, V _a1658, V _a1659, V _a1660, V[] _rest1656) => {
MC[] _mc1663 = _mc;
return InvokeC(m_1661, "concat", ref _mc1663[192], GetI(m_1661, 0));
}, 1, "", true), V.Undef, InvokeC(InvokeC(CR_1533, "slice", ref _mc1654[190], ((V)((ToNum(i_1633) % 4D)))), "concat", ref _mc1654[191], InvokeC(CR_1533, "slice", ref _mc1654[189], ((V)(0D)), ((V)((ToNum(i_1633) % 4D)))))), "join", ref _mc1654[193], ((V)(";"))), ((V)((9D + ((ToNum(i_1633) % 3D) * 2D)))), ((V)(((-ToNum(i_1633)) * 0.7))))), "</path><path d=\"M", ToStr(Call(P2_23, V.Undef, tp_1637)), "L", ToStr(Call(P2_23, V.Undef, rt_1638)), "L", ToStr(Call(P2_23, V.Undef, bt_1639)), "L", ToStr(Call(P2_23, V.Undef, lf_1640)), "Z\" fill=\"none\" stroke=\"#6f93b8\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.18 * ToNum(k_1527)))))), "\"/>")).S(string.Concat("<path d=\"M0 ", ToStr(Call(f1_20, V.Undef, ((V)(((-2.4) * s_1635))))), "V", ToStr(Call(f1_20, V.Undef, ((V)((2.4 * s_1635))))), "M", ToStr(Call(f1_20, V.Undef, ((V)(((-2.4) * s_1635))))), " 0H", ToStr(Call(f1_20, V.Undef, ((V)((2.4 * s_1635))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.25 * ToNum(k_1527)))))), "\" opacity=\"0\" stroke-linecap=\"round\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)((3.4 + ((ToNum(i_1633) % 5D) * 0.7)))), ((V)(((-ToNum(i_1633)) * 0.53))), ((V)(" keyTimes=\"0;0.7;0.76;0.84;1\"")))), "</path>")).End()));
return Lit(ref _sh[34], _ln[34], GetC(o_1632, "q", ref _ic1643[284]), ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_20, V.Undef, GetI(GetC(o_1632, "p", ref _ic1643[285]), 0))), " ", ToStr(Call(f1_20, V.Undef, GetI(GetC(o_1632, "p", ref _ic1643[286]), 1))), ")\"><g>", ToStr(Call(at_18, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 ", ToStr(Call(f1_20, V.Undef, ((V)((-ToNum(GetC(o_1632, "A", ref _ic1643[287]))))))), ";0 0"))), GetC(o_1632, "T", ref _ic1643[288]), GetC(o_1632, "b", ref _ic1643[289]), Call(SPL_19, V.Undef, ((V)(2D))))), ToStr(g_1642), "</g></g>"))));
return default;
}, 2, "", true));
s_1535 = Add(Add(Call(glow_51, V.Undef, C_1526, Arr(((V)(0D)), ((V)((T_1509 - 2D))), ((V)(0D))), ((V)(40D)), ((V)(0.5)), ((V)("")), ((V)("l21c"))), Call(glow_51, V.Undef, C_1526, Arr(((V)(0D)), ((V)(30D)), ((V)(0D))), ((V)(52D)), ((V)(0.45)), Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.3;0.55;0.3")), ((V)(6D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D)))), ((V)("l21c")))), Call(cyl3_27, V.Undef, C_1526, Arr(((V)(0D)), ((V)((T_1509 - 1.4))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_1509)), ((V)(0D))), ((V)(10D)), ((V)("#eef2f6")), Lit(ref _sh[35], _ln[35], ((V)("gloss")))));
{
V e_1664 = default;
e_1664 = Call(ellOf_55, V.Undef, C_1526, ((V)((T_1509 - 1.5))), ((V)(9.2)));
s_1535 = ((V)(JsStrBuf.Begin().V(s_1535).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetC(e_1664, "x", ref _ic1536[290]))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetC(e_1664, "y", ref _ic1536[291]))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, GetC(e_1664, "rx", ref _ic1536[292]))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, GetC(e_1664, "ry", ref _ic1536[293]))), "\" fill=\"none\" stroke=\"#9fe2ff\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(k_1527)))))), "\">", ToStr(Call(an_17, V.Undef, ((V)("stroke-opacity")), ((V)("0.4;1;0.4")), ((V)(3D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))), "</ellipse>")).End()));
}
s_1535 = ((V)(JsStrBuf.Begin().V(s_1535).S(ln_1532.Str).V(Call(zsort_25, V.Undef, C_1526, L_1534)).End()));
return Lit(ref _sh[36], _ln[36], DEF21_50, s_1535, InvokeC(C_1526, "bb", ref _mc1560[195], ((V)(8D))));
return default;
}, 1, "", true), ref _ic1665[294]);
return D_1510;
return default;
}, 1, "", true), ref _ic672[295]);
draw20_56 = GetC(RD_8, "draw", ref _ic672[296]);
MEMO_57 = NewObj(0).V;
SetC(RD_8, "draw", Fn((V _arrowThis1674, int _argc1666, V r_1672, V o_1673, V _a1670, V _a1671, V[] _rest1667) => {
MC[] _mc1695 = _mc;
IC[] _ic1676 = _ic;
V res_1675 = default;
res_1675 = Call(draw20_56, V.Undef, r_1672, o_1673);
if (Truthy(((!(Truthy(res_1675)) ? V.True : V.False) is var _t1677 && Truthy(_t1677) ? _t1677 : GetC(res_1675, "_p21", ref _ic1676[297])))) {
return res_1675;
}
try {
V k_1678 = default;
k_1678 = (GetC(r_1672, "c21", ref _ic1676[298]) is var _t1679 && !Truthy(_t1679) ? _t1679 : GetK(CEIL21_48, GetC(r_1672, "c21", ref _ic1676[299])));
if (Truthy((k_1678 is var _t1680 && !Truthy(_t1680) ? _t1680 : GetC(res_1675, "surf", ref _ic1676[300])))) {
V M_1681 = default;
SetC(res_1675, "_p21", ((V)(1D)), ref _ic1676[301]);
SetC(res_1675, "vb", ((V)("0 0 80 56")), ref _ic1676[302]);
M_1681 = (GetK(MEMO_57, GetC(r_1672, "c21", ref _ic1676[303])) is var _t1692 && Truthy(_t1692) ? _t1692 : SetK(MEMO_57, GetC(r_1672, "c21", ref _ic1676[308]), Call(Fn((V _arrowThis1688, int _argc1682, V _a1684, V _a1685, V _a1686, V _a1687, V[] _rest1683) => {
MC[] _mc1691 = _mc;
IC[] _ic1690 = _ic;
V G_1689 = default;
G_1689 = Call(mkV_29, V.Undef, GetC(FRM_30, "room", ref _ic1690[304]));
return Lit(ref _sh[37], _ln[37], InvokeC(RD_8, "svgDoc", ref _mc1691[196], ((V)("0 0 80 56")), Arr(), Call(cardOf_49, V.Undef, GetC(r_1672, "c21", ref _ic1690[305]))), InvokeC(RD_8, "svgDoc", ref _mc1691[197], ((V)(JsStrBuf.Begin().S("0 0 ").V(GetC(G_1689, "W", ref _ic1690[306])).S(" ").V(GetC(G_1689, "H", ref _ic1690[307])).End())), Arr(), Call(doc_38, V.Undef, G_1689, Call(k_1678, V.Undef, G_1689))));
return default;
}, 0, "", true), V.Undef)));
SetC(res_1675, "svg", GetC(M_1681, "svg", ref _ic1676[309]), ref _ic1676[310]);
SetC(res_1675, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic1676[313]), V.Undef, GetC(M_1681, "svg", ref _ic1676[312]))).End())), ref _ic1676[314]);
SetC(res_1675, "ceilRoom", GetC(M_1681, "room", ref _ic1676[315]), ref _ic1676[316]);
SetC(res_1675, "ceilBase", GetI(GetK(CBASE_47, GetC(r_1672, "c21", ref _ic1676[317])), 0), ref _ic1676[318]);
SetC(res_1675, "ceilTrim", GetI(GetK(CBASE_47, GetC(r_1672, "c21", ref _ic1676[319])), 1), ref _ic1676[320]);
}
} catch (System.Exception _ex1693) {
V e_1694 = default;
e_1694 = Caught(_ex1693);
InvokeC(GV("console", ref _ic1676[322]), "warn", ref _mc1695[198], ((V)("reno plus21")), GetC(r_1672, "id", ref _ic1676[321]), e_1694);
}
return res_1675;
return default;
}, 2, "", true), ref _ic672[323]);
SetC(RD_8, "SET21", Lit(ref _sh[48], _ln[48], Lit(ref _sh[38], _ln[38], ((V)("pop")), ((V)("Fluttering paint flake")), ((V)("An old popcorn stucco ceiling gone yellow, with brown rings where the roof once leaked, a hairline crack, a cobweb in the corner and a peeled patch where a curl of paint hangs and flutters in the draft."))), Lit(ref _sh[39], _ln[39], ((V)("cove")), ((V)("Blinking smoke alarm")), ((V)("A smooth, freshly skimmed warm-white ceiling with a deep curved cove moulding all round, a soft sage glow from the walls, a white air vent and a smoke alarm whose little red light blinks."))), Lit(ref _sh[40], _ln[40], ((V)("beam")), ((V)("Four heavy cedar beams across the room with real grain, knots and checks, held by black iron straps, over whitewashed pine boards and a cedar wall plate."))), Lit(ref _sh[41], _ln[41], ((V)("med")), ((V)("A cream plaster ceiling with two panel mouldings (the inner one with a thin gilded line), corner rosettes, a carved acanthus medallion right above the light and a deep crown moulding with a dentil row."))), Lit(ref _sh[42], _ln[42], ((V)("vault")), ((V)("Drifting clouds")), ((V)("A brass-rimmed opening in the polished white ceiling rises to a glass barrel vault: steel ribs, blue sky, slow drifting clouds, a sun glint gliding over the glass and now and then a bird flying over."))), Lit(ref _sh[43], _ln[43], ((V)("dome21")), V.Null, ((V)("Flickering")), ((V)("A cheap frosted plastic dome light that has gone yellow, on a metal ring with a chrome nut at the bottom. A few dead bugs sit inside and it flickers now and then."))), Lit(ref _sh[44], _ln[44], ((V)("rattan21")), V.Null, ((V)("Swaying shade")), ((V)("A bell-shaped pendant of criss-cross woven rattan on a black cord. Warm light glows through the gaps and throws dappled spots on the ceiling while it sways gently."))), Lit(ref _sh[45], _ln[45], ((V)("sput21")), V.Null, ((V)("Twinkling bulbs")), ((V)("A brushed-brass Sputnik chandelier: a brass ball on a rod with 12 arms reaching out in every direction, each ending in a round glowing bulb that twinkles softly."))), Lit(ref _sh[46], _ln[46], ((V)("mura21")), V.Null, ((V)("Swinging glass")), ((V)("Three brass rings in tiers hung with hand-blown smoked-amber Murano glass drops. Warm light glows inside, each drop swings on its hook and catches a glint."))), Lit(ref _sh[47], _ln[47], ((V)("const21")), V.Null, ((V)("Floating crystals")), ((V)("A slim glowing disc on the ceiling with 26 cut crystals floating below it on no wires, each bobbing on its own, joined by fine light lines with pulses running along them while the crystals shift colour and sparkle.")))), ref _ic672[324]);
edit20_58 = GetC(RD_8, "edit", ref _ic672[325]);
SetC(RD_8, "edit", Fn((V _arrowThis1703, int _argc1696, V rows_1702, V _a1699, V _a1700, V _a1701, V[] _rest1697) => {
MC[] _mc1713 = _mc;
return InvokeC(Call(edit20_58, V.Undef, rows_1702), "map", ref _mc1713[199], Fn((V _arrowThis1711, int _argc1704, V r_1710, V _a1707, V _a1708, V _a1709, V[] _rest1705) => {
IC[] _ic1712 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET21", ref _ic1712[328]), GetC(r_1710, "id", ref _ic1712[329]))) ? Object_assign(NewObj(0).V, r_1710, GetK(GetC(RD_8, "SET21", ref _ic1712[326]), GetC(r_1710, "id", ref _ic1712[327]))) : r_1710);
}, 1, "", true));
}, 1, "", true), ref _ic672[330]);
SetC(RD_8, "H21", Lit(ref _sh[49], _ln[49], CEIL21_48, band_34, mould_35, mkV_29), ref _ic672[331]);
SetC(RD_8, "PLUS21", ((V)(1D)), ref _ic672[332]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
