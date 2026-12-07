// reno-plus14.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus14_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(171);
_mc = NewMC(183);
_sh = new Shape[44];
_ln = new string[][] {
new string[] { "mat", "tpat", "gl", "olw", "olo", "olc", "edge" },
new string[] { "mat", "pat", "olw", "olo" },
new string[] { "W", "H", "ins", "s" },
new string[] { "W", "H", "ins", "s" },
new string[] { "room", "card" },
new string[] { "pipes", "tile", "coffer", "sky", "neb" },
new string[] { "pipes", "tile", "coffer", "sky", "neb" },
new string[] { "pipes", "tile", "coffer", "sky", "neb" },
new string[] { "w", "d", "mount", "build" },
new string[] { "op" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "build" },
new string[] { "c", "w", "h", "d", "r", "col" },
new string[] { "mat", "cap" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "build" },
new string[] { "mat" },
new string[] { "r2", "op" },
new string[] { "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "build" },
new string[] { "mat" },
new string[] { "c", "w", "h", "d", "r", "col" },
new string[] { "mat" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "q", "s" },
new string[] { "mat" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "build" },
new string[] { "defs", "front", "bb" },
new string[] { "c14", "live", "note" },
new string[] { "c14", "note" },
new string[] { "c14", "note" },
new string[] { "c14", "live", "note" },
new string[] { "c14", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "spec", "s3", "live", "note" },
new string[] { "MOV-009", "MOV-029", "MOV-049", "MOV-069", "MOV-089", "MOV-015", "MOV-035", "MOV-055", "MOV-075", "MOV-095" },
new string[] { "mk", "FRM", "CEIL14" }
};
Call(Named(boot_343 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic336 = _ic;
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
V pth_23 = default;
V P2_24 = default;
V DEF11_25 = default;
V zsort_26 = default;
V box3_27 = default;
V cyl3_28 = default;
V sph_29 = default;
V FRM_30 = default;
V mk_31 = default;
V trim_32 = default;
V light_33 = default;
V doc_34 = default;
V cPipes_35 = default;
V cTile_36 = default;
V cCoffer_37 = default;
V cSky_38 = default;
V cNeb_39 = default;
V WALLC_40 = default;
V CBASE_41 = default;
V CEIL14_42 = default;
V cardOf_43 = default;
V DEF14_44 = default;
V glow_45 = default;
V ring_46 = default;
V swing_47 = default;
V FLK_48 = default;
V draw13_49 = default;
V edit13_50 = default;
if (_self1.IsNullish) _self1 = GlobalV;
cPipes_35 = Fn((V _self51, int _argc52, V G_58, V _a55, V _a56, V _a57, V[] _rest53) => {
MC[] _mc66 = _mc;
IC[] _ic67 = _ic;
V R_59 = default;
double NJ_60 = 0;
double hw_61 = 0;
V y0_62 = default;
JsStrBuf s_63 = null;
V pipe_64 = default;
V web_65 = default;
if (_self51.IsNullish) _self51 = GlobalV;
R_59 = Call(rng_16, V.Undef, ((V)("pipe14")));
NJ_60 = 17D;
hw_61 = 0.0062;
y0_62 = InvokeC(G_58, "y", ref _mc66[0], ((V)(0D)));
s_63 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(GetC(G_58, "tr", ref _ic67[0])).S("\" fill=\"#7c6852\"/>").End());
{
double i_68 = 0;
i_68 = 0D;
while (true) {
if (!((i_68 < 22D))) break;
double t0_70 = 0;
double t1_71 = 0;
t0_70 = (i_68 / 22D);
t1_71 = ((i_68 + 1D) / 22D);
s_63.S("<path d=\"").V(InvokeC(G_58, "quad", ref _mc66[1], ((V)((-0.05))), ((V)(t0_70)), ((V)(1.05)), ((V)(t1_71)))).S("\" fill=\"").V(Call(shade_11, V.Undef, ((V)("#7c6852")), ((V)((0.9 + (ToNum(Call(R_59, V.Undef)) * 0.2)))))).S("\"/><path d=\"").V(InvokeC(G_58, "hl", ref _mc66[3], InvokeC(G_58, "y", ref _mc66[2], ((V)(t1_71))))).S("\" stroke=\"#5c4a37\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(InvokeC(G_58, "z", ref _mc66[5], InvokeC(G_58, "y", ref _mc66[4], ((V)(t1_71)))))))))).S("\"/>");
i_68++;
}
}
{
double i_72 = 0;
i_72 = 0D;
while (true) {
if (!((i_72 < NJ_60))) break;
double u_74 = 0;
double sd_75 = 0;
double dp_76 = 0;
u_74 = ((i_72 + 0.5) / NJ_60);
sd_75 = ((u_74 < 0.5) ? 1D : (-1D));
dp_76 = (0.011 * (System.Math.Abs((u_74 - 0.5)) * 2D));
s_63.S("<path d=\"").V(InvokeC(G_58, "quad", ref _mc66[6], ((V)((u_74 + (sd_75 * hw_61)))), ((V)(0D)), ((V)((u_74 + (sd_75 * (hw_61 + dp_76))))), ((V)(1D)))).S("\" fill=\"#8a6a44\"/><path d=\"").V(InvokeC(G_58, "quad", ref _mc66[7], ((V)((u_74 - hw_61))), ((V)(0D)), ((V)((u_74 + hw_61))), ((V)(1D)))).S("\" fill=\"#b28a5a\"/><path d=\"M").V(InvokeC(G_58, "P", ref _mc66[8], ((V)((u_74 - (hw_61 * 0.4)))), ((V)(0D)))).S("L").V(InvokeC(G_58, "P", ref _mc66[9], ((V)((u_74 - (hw_61 * 0.4)))), ((V)(1D)))).S("\" stroke=\"#d2a874\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(GetC(G_58, "s", ref _ic67[1]))))))).S("\"/>");
i_72++;
}
}
pipe_64 = Fn((V _arrowThis88, int _argc77, V t_83, V th_84, V c0_85, V c1_86, V[] _rest78) => {
MC[] _mc93 = _mc;
IC[] _ic94 = _ic;
V y_89 = default;
V z_90 = default;
double h_91 = 0;
V id_92 = default;
V c2_87 = default;
c2_87 = (_argc77 > 4 ? _rest78[0] : V.Undef);
y_89 = InvokeC(G_58, "y", ref _mc93[10], t_83);
z_90 = InvokeC(G_58, "z", ref _mc93[11], y_89);
h_91 = (ToNum(th_84) * ToNum(z_90));
id_92 = ((V)(JsStrBuf.Begin().S("pp").V(InvokeC(c0_85, "slice", ref _mc93[12], ((V)(1D)))).End()));
return ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(id_92).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(c2_87).S("\"/><stop offset=\"0.35\" stop-color=\"").V(c0_85).S("\"/><stop offset=\"1\" stop-color=\"").V(c1_86).S("\"/></linearGradient></defs><rect x=\"").V(Call(f1_20, V.Undef, InvokeC(G_58, "x", ref _mc93[13], ((V)((-0.05))), y_89))).S("\" y=\"").V(Call(f1_20, V.Undef, Add(y_89, ((V)((1.6 * ToNum(z_90))))))).S("\" width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_58, "W", ref _ic94[2])) * 1.1))))).S("\" height=\"").V(Call(f1_20, V.Undef, ((V)(h_91)))).S("\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#cb1)\"/><rect x=\"").V(Call(f1_20, V.Undef, InvokeC(G_58, "x", ref _mc93[14], ((V)((-0.05))), y_89))).S("\" y=\"").V(Call(f1_20, V.Undef, y_89)).S("\" width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_58, "W", ref _ic94[3])) * 1.1))))).S("\" height=\"").V(Call(f1_20, V.Undef, ((V)(h_91)))).S("\" fill=\"url(#").V(id_92).S(")\"/>").V(InvokeC(Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis102, int _argc95, V k_101, V _a98, V _a99, V _a100, V[] _rest96) => {
MC[] _mc104 = _mc;
double u_103 = 0;
u_103 = (((ToNum(k_101) * 3D) + 1.5) / NJ_60);
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(InvokeC(G_58, "x", ref _mc104[15], ((V)(u_103)), y_89)) - (0.8 * ToNum(z_90))))))).S("\" y=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(y_89) - (1.2 * ToNum(z_90))))))).S("\" width=\"").V(Call(f1_20, V.Undef, ((V)((1.6 * ToNum(z_90)))))).S("\" height=\"").V(Call(f1_20, V.Undef, ((V)((h_91 + (1.6 * ToNum(z_90))))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(z_90)))))).S("\" fill=\"#8e9398\"/>").End()));
return default;
}, 1, "", true)), "join", ref _mc93[16], ((V)("")))).End()));
return default;
}, 5, "", true);
s_63.V(Add(Call(pipe_64, V.Undef, ((V)(0.5)), ((V)(6.4)), ((V)("#d9dde0")), ((V)("#8f969c")), ((V)("#f6f8f9"))), Call(pipe_64, V.Undef, ((V)(0.74)), ((V)(3.2)), ((V)("#d98a4e")), ((V)("#8a4a24")), ((V)("#f2c08c")))));
{
V y_105 = default;
V z_106 = default;
V x_107 = default;
y_105 = InvokeC(G_58, "y", ref _mc66[17], ((V)(0.5)));
z_106 = InvokeC(G_58, "z", ref _mc66[18], y_105);
x_107 = InvokeC(G_58, "x", ref _mc66[19], ((V)(0.71)), y_105);
s_63.S("<rect x=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(x_107) - (3.2 * ToNum(z_106))))))).S("\" y=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(y_105) - (6D * ToNum(z_106))))))).S("\" width=\"").V(Call(f1_20, V.Undef, ((V)((6.4 * ToNum(z_106)))))).S("\" height=\"").V(Call(f1_20, V.Undef, ((V)((6.4 * ToNum(z_106)))))).S("\" fill=\"#c3c8cc\"/><rect x=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(x_107) - (3.8 * ToNum(z_106))))))).S("\" y=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(y_105) - (1.4 * ToNum(z_106))))))).S("\" width=\"").V(Call(f1_20, V.Undef, ((V)((7.6 * ToNum(z_106)))))).S("\" height=\"").V(Call(f1_20, V.Undef, ((V)((2D * ToNum(z_106)))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(z_106)))))).S("\" fill=\"#e6e9eb\" stroke=\"#8f969c\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(GetC(G_58, "s", ref _ic67[4]))))))).S("\"/>");
}
{
V ty_108 = default;
V z_109 = default;
JsStrBuf d_110 = null;
ty_108 = InvokeC(G_58, "y", ref _mc66[20], ((V)(0.8)));
z_109 = InvokeC(G_58, "z", ref _mc66[21], ty_108);
d_110 = JsStrBuf.Local("");
{
double i_111 = 0;
i_111 = 3D;
while (true) {
if (!((i_111 < 9D))) break;
V xa_113 = default;
V xb_114 = default;
xa_113 = InvokeC(G_58, "x", ref _mc66[22], ((V)(((i_111 + 0.5) / NJ_60))), ty_108);
xb_114 = InvokeC(G_58, "x", ref _mc66[23], ((V)(((i_111 + 1.5) / NJ_60))), ty_108);
d_110.S(((i_111 == 3D) ? "M" : "L")).V(Call(f1_20, V.Undef, xa_113)).S(" ").V(Call(f1_20, V.Undef, ty_108)).S("Q").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(xa_113, xb_114)) / 2D))))).S(" ").V(Call(f1_20, V.Undef, Add(ty_108, ((V)((3.2 * ToNum(z_109))))))).S(" ").V(Call(f1_20, V.Undef, xb_114)).S(" ").V(Call(f1_20, V.Undef, ty_108));
i_111++;
}
}
s_63.S("<path d=\"").S(d_110.Str).S("\" stroke=\"#1d1a18\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(z_109)))))).S("\" fill=\"none\"/>");
}
web_65 = Fn((V _arrowThis125, int _argc115, V u_121, V t_122, V r_123, V fl_124, V[] _rest116) => {
MC[] _mc132 = _mc;
IC[] _ic166 = _ic;
V y_126 = default;
V x_127 = default;
double z_128 = 0;
V A_129 = default;
double sx_130 = 0;
V d_131 = default;
y_126 = InvokeC(G_58, "y", ref _mc132[24], t_122);
x_127 = InvokeC(G_58, "x", ref _mc132[25], u_121, y_126);
z_128 = (ToNum(InvokeC(G_58, "z", ref _mc132[26], y_126)) * ToNum(r_123));
A_129 = Call(rep_22, V.Undef, ((V)(6D)), Fn((V _arrowThis140, int _argc133, V k_139, V _a136, V _a137, V _a138, V[] _rest134) => {
return ((V)((((ToNum(k_139) / 5D) * PI_13) / 2D)));
}, 1, "", true));
sx_130 = (Truthy(fl_124) ? (-1D) : 1D);
d_131 = InvokeC(InvokeC(A_129, "map", ref _mc132[27], Fn((V _arrowThis148, int _argc141, V a_147, V _a144, V _a145, V _a146, V[] _rest142) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_20, V.Undef, x_127)).S(" ").V(Call(f1_20, V.Undef, y_126)).S("l").V(Call(f1_20, V.Undef, ((V)((((sx_130 * FdLibm.Cos(ToNum(a_147))) * 9D) * z_128))))).S(" ").V(Call(f1_20, V.Undef, ((V)((((-FdLibm.Sin(ToNum(a_147))) * 5D) * z_128))))).End()));
}, 1, "", true)), "join", ref _mc132[28], ((V)("")));
InvokeC(Arr(((V)(0.35)), ((V)(0.65)), ((V)(0.95))), "forEach", ref _mc132[31], Fn((V _arrowThis156, int _argc149, V k_155, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc165 = _mc;
d_131 = ((V)(JsStrBuf.Begin().V(d_131).S("M").V(InvokeC(InvokeC(A_129, "map", ref _mc165[29], Fn((V _arrowThis164, int _argc157, V a_163, V _a160, V _a161, V _a162, V[] _rest158) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, Add(x_127, ((V)(((((sx_130 * FdLibm.Cos(ToNum(a_163))) * 9D) * z_128) * ToNum(k_155))))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(y_126) - (((FdLibm.Sin(ToNum(a_163)) * 5D) * z_128) * ToNum(k_155))))))).End()));
}, 1, "", true)), "join", ref _mc165[30], ((V)("L")))).End()));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(d_131).S("\" stroke=\"#f4f1ea\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(GetC(G_58, "s", ref _ic166[5]))))))).S("\" fill=\"none\"/>").End()));
return default;
}, 4, "", true);
s_63.V(Add(Add(Call(web_65, V.Undef, ((V)(((4D / NJ_60) + hw_61))), ((V)(1D)), ((V)(1D))), Call(web_65, V.Undef, ((V)(((13D / NJ_60) - hw_61))), ((V)(1D)), ((V)(0.8)), ((V)(1D)))), Call(web_65, V.Undef, ((V)(0.004)), ((V)(0.94)), ((V)(1.1)))));
{
V y_167 = default;
V z_168 = default;
V x_169 = default;
y_167 = InvokeC(G_58, "y", ref _mc66[32], ((V)(1D)));
z_168 = InvokeC(G_58, "z", ref _mc66[33], y_167);
x_169 = InvokeC(G_58, "x", ref _mc66[34], ((V)((4.6 / NJ_60))), y_167);
s_63.S("<g><path d=\"M").V(Call(f1_20, V.Undef, x_169)).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(y_167) - (4D * ToNum(z_168))))))).S("v").V(Call(f1_20, V.Undef, ((V)((3D * ToNum(z_168)))))).S("\" stroke=\"#f4f1ea\" stroke-opacity=\"0.6\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.25 * ToNum(GetC(G_58, "s", ref _ic67[6]))))))).S("\"/><g>").V(Call(at_18, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_20, V.Undef, ((V)(((-2.2) * ToNum(z_168)))))).S(";0 0").End())), ((V)(7D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))).S("<circle cx=\"").V(Call(f1_20, V.Undef, x_169)).S("\" cy=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(y_167) - (0.6 * ToNum(z_168))))))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(z_168)))))).S("\" fill=\"#2a221c\"/><path d=\"M").V(Call(f1_20, V.Undef, ((V)((ToNum(x_169) - (1.6 * ToNum(z_168))))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(y_167) - (1.2 * ToNum(z_168))))))).S("L").V(Call(f1_20, V.Undef, Add(x_169, ((V)((1.6 * ToNum(z_168))))))).S(" ").V(Call(f1_20, V.Undef, y_167)).S("M").V(Call(f1_20, V.Undef, Add(x_169, ((V)((1.6 * ToNum(z_168))))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(y_167) - (1.2 * ToNum(z_168))))))).S("L").V(Call(f1_20, V.Undef, ((V)((ToNum(x_169) - (1.6 * ToNum(z_168))))))).S(" ").V(Call(f1_20, V.Undef, y_167)).S("\" stroke=\"#2a221c\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.3 * ToNum(z_168)))))).S("\"/></g></g>");
}
return ((V)(JsStrBuf.Begin().S(s_63.Str).V(Call(light_33, V.Undef, G_58, ((V)(0.32)), ((V)(0.06)))).V(Call(trim_32, V.Undef, G_58, ((V)(4.2)), ((V)("#a07c52")))).End()));
return default;
}, 1, "cPipes", false);
cTile_36 = Fn((V _self170, int _argc171, V G_177, V _a174, V _a175, V _a176, V[] _rest172) => {
MC[] _mc196 = _mc;
IC[] _ic183 = _ic;
V R_178 = default;
double NU_179 = 0;
double NV_180 = 0;
JsStrBuf s_181 = null;
JsStrBuf grid_182 = null;
if (_self170.IsNullish) _self170 = GlobalV;
R_178 = Call(rng_16, V.Undef, ((V)("tile14")));
NU_179 = 18D;
NV_180 = 6D;
s_181 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(GetC(G_177, "tr", ref _ic183[7])).S("\" fill=\"#26282d\"/>").End());
grid_182 = JsStrBuf.Local("");
{
double v_184 = 0;
v_184 = 0D;
while (true) {
if (!((v_184 < NV_180))) break;
{
double u_186 = 0;
u_186 = 0D;
while (true) {
if (!((u_186 < NU_179))) break;
double t0_188 = 0;
double t1_189 = 0;
double u0_190 = 0;
double u1_191 = 0;
V y1_192 = default;
V z_193 = default;
V odd_194 = default;
V gr_195 = default;
t0_188 = (v_184 / NV_180);
t1_189 = ((v_184 + 1D) / NV_180);
u0_190 = (u_186 / NU_179);
u1_191 = ((u_186 + 1D) / NU_179);
y1_192 = InvokeC(G_177, "y", ref _mc196[35], ((V)(t1_189)));
z_193 = InvokeC(G_177, "z", ref _mc196[36], y1_192);
odd_194 = (((u_186 == 11D) && (v_184 == 4D)) ? V.True : V.False);
gr_195 = (((u_186 == 5D) && (v_184 == 5D)) ? V.True : V.False);
if (Truthy(odd_194)) {
s_181.S("<path d=\"").V(InvokeC(G_177, "quad", ref _mc196[37], ((V)((u0_190 + 0.004))), ((V)((t0_188 + 0.05))), ((V)((u1_191 - 0.01))), ((V)((t1_189 - 0.02))))).S("\" fill=\"#45484f\" transform=\"translate(").V(Call(f1_20, V.Undef, ((V)((1.4 * ToNum(z_193)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((1.2 * ToNum(z_193)))))).S(")\"/>");
goto _cont187;
}
s_181.S("<path d=\"").V(InvokeC(G_177, "quad", ref _mc196[38], ((V)(u0_190)), ((V)(t0_188)), ((V)(u1_191)), ((V)(t1_189)))).S("\" fill=\"").V((Truthy(gr_195) ? ((V)("#5d6168")) : Call(shade_11, V.Undef, ((V)("#3c3f46")), ((V)((0.94 + (ToNum(Call(R_178, V.Undef)) * 0.12))))))).S("\"/>");
if (Truthy(gr_195)) {
Call(rep_22, V.Undef, ((V)(4D)), Fn((V _arrowThis204, int _argc197, V k_203, V _a200, V _a201, V _a202, V[] _rest198) => {
MC[] _mc205 = _mc;
return ((V)(s_181.S("<path d=\"M").V(InvokeC(G_177, "P", ref _mc205[39], ((V)((u0_190 + 0.004))), ((V)((t0_188 + ((ToNum(Add(k_203, ((V)(1D)))) * (t1_189 - t0_188)) / 5D)))))).S("L").V(InvokeC(G_177, "P", ref _mc205[40], ((V)((u1_191 - 0.004))), ((V)((t0_188 + ((ToNum(Add(k_203, ((V)(1D)))) * (t1_189 - t0_188)) / 5D)))))).S("\" stroke=\"#2e3035\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(z_193)))))).S("\"/>").Str));
}, 1, "", true));
} else {
s_181.S("<path d=\"M").V(InvokeC(G_177, "P", ref _mc196[41], ((V)((u0_190 + 0.006))), ((V)((t0_188 + 0.02))))).S("L").V(InvokeC(G_177, "P", ref _mc196[42], ((V)((u1_191 - 0.006))), ((V)((t0_188 + 0.02))))).S("\" stroke=\"#555962\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(z_193)))))).S("\"/>").V(InvokeC(Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis213, int _argc206, V k_212, V _a209, V _a210, V _a211, V[] _rest207) => {
MC[] _mc214 = _mc;
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_20, V.Undef, InvokeC(G_177, "x", ref _mc214[44], ((V)((u0_190 + ((ToNum(Add(k_212, ((V)(0.6)))) * (u1_191 - u0_190)) / 3.2)))), ((V)((ToNum(Add(InvokeC(G_177, "y", ref _mc214[43], ((V)(t0_188))), y1_192)) / 2D)))))).S("\" cy=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(Add(InvokeC(G_177, "y", ref _mc214[45], ((V)(t0_188))), y1_192)) / 2D))))).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.5 * ToNum(z_193)))))).S("\" fill=\"#2a2c31\" opacity=\"0.6\"/>").End()));
}, 1, "", true)), "join", ref _mc196[46], ((V)(""))));
}
_cont187: ;
u_186++;
}
}
v_184++;
}
}
{
double u_215 = 0;
u_215 = 0D;
while (true) {
if (!((u_215 <= NU_179))) break;
grid_182.S("M").V(InvokeC(G_177, "P", ref _mc196[47], ((V)((u_215 / NU_179))), ((V)(0D)))).S("L").V(InvokeC(G_177, "P", ref _mc196[48], ((V)((u_215 / NU_179))), ((V)(1D))));
u_215++;
}
}
{
double v_217 = 0;
v_217 = 1D;
while (true) {
if (!((v_217 <= NV_180))) break;
grid_182.V(InvokeC(G_177, "hl", ref _mc196[50], InvokeC(G_177, "y", ref _mc196[49], ((V)((v_217 / NV_180))))));
v_217++;
}
}
s_181.S("<path d=\"").S(grid_182.Str).S("\" stroke=\"#55595f\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((1.5 * ToNum(GetC(G_177, "s", ref _ic183[8]))))))).S("\" fill=\"none\"/><path d=\"").S(grid_182.Str).S("\" stroke=\"#9aa0a6\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(GetC(G_177, "s", ref _ic183[9]))))))).S("\" fill=\"none\"/>");
return ((V)(JsStrBuf.Begin().S(s_181.Str).V(Call(light_33, V.Undef, G_177, ((V)(0.3)), ((V)(0.05)))).V(Call(trim_32, V.Undef, G_177, ((V)(2.6)), ((V)("#9aa0a6")))).End()));
return default;
}, 1, "cTile", false);
cCoffer_37 = Fn((V _self219, int _argc220, V G_226, V _a223, V _a224, V _a225, V[] _rest221) => {
MC[] _mc245 = _mc;
IC[] _ic233 = _ic;
double NU_227 = 0;
double NV_228 = 0;
double bw_229 = 0;
JsStrBuf s_230 = null;
JsStrBuf ros_231 = null;
JsStrBuf bl_232 = null;
if (_self219.IsNullish) _self219 = GlobalV;
NU_227 = 12D;
NV_228 = 5D;
bw_229 = 0.012;
s_230 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(GetC(G_226, "tr", ref _ic233[10])).S("\" fill=\"#3e2416\"/>").End());
ros_231 = JsStrBuf.Local("");
{
double v_234 = 0;
v_234 = 0D;
while (true) {
if (!((v_234 < NV_228))) break;
{
double u_236 = 0;
u_236 = 0D;
while (true) {
if (!((u_236 < NU_227))) break;
double t0_238 = 0;
double t1_239 = 0;
double u0_240 = 0;
double u1_241 = 0;
V ym_242 = default;
V z_243 = default;
V xm_244 = default;
t0_238 = ((v_234 / NV_228) + 0.03);
t1_239 = (((v_234 + 1D) / NV_228) - 0.03);
u0_240 = ((u_236 / NU_227) + bw_229);
u1_241 = (((u_236 + 1D) / NU_227) - bw_229);
ym_242 = InvokeC(G_226, "y", ref _mc245[51], ((V)(((t0_238 + t1_239) / 2D))));
z_243 = InvokeC(G_226, "z", ref _mc245[52], ym_242);
xm_244 = InvokeC(G_226, "x", ref _mc245[53], ((V)(((u0_240 + u1_241) / 2D))), ym_242);
s_230.S("<path d=\"").V(InvokeC(G_226, "quad", ref _mc245[54], ((V)(u0_240)), ((V)(t0_238)), ((V)(u1_241)), ((V)(t1_239)))).S("\" fill=\"#6e4329\"/><path d=\"").V(InvokeC(G_226, "quad", ref _mc245[55], ((V)((u0_240 + 0.006))), ((V)((t0_238 + 0.04))), ((V)((u1_241 - 0.006))), ((V)((t1_239 - 0.012))))).S("\" fill=\"#5a1a26\"/><path d=\"").V(InvokeC(G_226, "quad", ref _mc245[56], ((V)((u0_240 + 0.006))), ((V)((t0_238 + 0.04))), ((V)((u1_241 - 0.006))), ((V)((t0_238 + 0.07))))).S("\" fill=\"#000000\" opacity=\"0.3\"/>").S("<ellipse cx=\"").V(Call(f1_20, V.Undef, xm_244)).S("\" cy=\"").V(Call(f1_20, V.Undef, ym_242)).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((6D * ToNum(z_243)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(z_243)))))).S("\" fill=\"#ffc27a\" opacity=\"0.35\" filter=\"url(#cb3)\"/><ellipse cx=\"").V(Call(f1_20, V.Undef, xm_244)).S("\" cy=\"").V(Call(f1_20, V.Undef, ym_242)).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((1.6 * ToNum(z_243)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(z_243)))))).S("\" fill=\"#fff0c8\"/>");
u_236++;
}
}
v_234++;
}
}
{
double v_246 = 0;
v_246 = 0D;
while (true) {
if (!((v_246 <= NV_228))) break;
{
double u_248 = 0;
u_248 = 0D;
while (true) {
if (!((u_248 <= NU_227))) break;
V y_250 = default;
V z_251 = default;
y_250 = InvokeC(G_226, "y", ref _mc245[57], ((V)((v_246 / NV_228))));
z_251 = InvokeC(G_226, "z", ref _mc245[58], y_250);
ros_231.S("<circle cx=\"").V(Call(f1_20, V.Undef, InvokeC(G_226, "x", ref _mc245[59], ((V)((u_248 / NU_227))), y_250))).S("\" cy=\"").V(Call(f1_20, V.Undef, y_250)).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)((0.95 * ToNum(z_251)))))).S("\" fill=\"#d9ac4a\"/>");
u_248++;
}
}
v_246++;
}
}
bl_232 = JsStrBuf.Local("");
{
double u_252 = 0;
u_252 = 0D;
while (true) {
if (!((u_252 <= NU_227))) break;
bl_232.S("M").V(InvokeC(G_226, "P", ref _mc245[60], ((V)(((u_252 / NU_227) - (bw_229 * 0.6)))), ((V)(0D)))).S("L").V(InvokeC(G_226, "P", ref _mc245[61], ((V)(((u_252 / NU_227) - (bw_229 * 0.6)))), ((V)(1D))));
u_252++;
}
}
{
double v_254 = 0;
v_254 = 1D;
while (true) {
if (!((v_254 <= NV_228))) break;
bl_232.V(InvokeC(G_226, "hl", ref _mc245[65], ((V)((ToNum(InvokeC(G_226, "y", ref _mc245[62], ((V)((v_254 / NV_228))))) - (0.6 * ToNum(InvokeC(G_226, "z", ref _mc245[64], InvokeC(G_226, "y", ref _mc245[63], ((V)((v_254 / NV_228))))))))))));
v_254++;
}
}
s_230.S("<path d=\"").S(bl_232.Str).S("\" stroke=\"#8a5a36\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(GetC(G_226, "s", ref _ic233[11]))))))).S("\" fill=\"none\" opacity=\"0.8\"/>").S(ros_231.Str);
return ((V)(JsStrBuf.Begin().S(s_230.Str).V(Call(light_33, V.Undef, G_226, ((V)(0.3)), ((V)(0.06)))).V(Call(trim_32, V.Undef, G_226, ((V)(4.6)), ((V)("#4a2b1a")), ((V)(JsStrBuf.Begin().S("<path d=\"").V(InvokeC(G_226, "hl", ref _mc245[67], ((V)(((ToNum(GetC(G_226, "H", ref _ic233[12])) - (4.6 * ToNum(InvokeC(G_226, "z", ref _mc245[66], GetC(G_226, "H", ref _ic233[13]))))) + (0.9 * ToNum(GetC(G_226, "s", ref _ic233[14])))))))).S("\" stroke=\"#d9ac4a\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(GetC(G_226, "s", ref _ic233[15]))))))).S("\"/>").End())))).End()));
return default;
}, 1, "cCoffer", false);
cSky_38 = Fn((V _self256, int _argc257, V G_263, V _a260, V _a261, V _a262, V[] _rest258) => {
MC[] _mc287 = _mc;
IC[] _ic268 = _ic;
V R_264 = default;
JsStrBuf s_265 = null;
V COL_266 = default;
double yb_267 = 0;
if (_self256.IsNullish) _self256 = GlobalV;
R_264 = Call(rng_16, V.Undef, ((V)("sky14")));
s_265 = new JsStrBuf(JsStrBuf.Begin().S("<defs><linearGradient id=\"skg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0b0e26\"/><stop offset=\"1\" stop-color=\"#1c2252\"/></linearGradient></defs><path d=\"").V(GetC(G_263, "tr", ref _ic268[16])).S("\" fill=\"url(#skg)\"/>").End());
s_265.S("<g filter=\"url(#cb6)\" opacity=\"0.5\"><ellipse cx=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "W", ref _ic268[17])) * 0.42))))).S("\" cy=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "H", ref _ic268[18])) * 0.62))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "W", ref _ic268[19])) * 0.38))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "H", ref _ic268[20])) * 0.14))))).S("\" fill=\"#7a76c8\" transform=\"rotate(-2 ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "W", ref _ic268[21])) * 0.42))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "H", ref _ic268[22])) * 0.62))))).S(")\"/><ellipse cx=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "W", ref _ic268[23])) * 0.6))))).S("\" cy=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "H", ref _ic268[24])) * 0.7))))).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "W", ref _ic268[25])) * 0.16))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_263, "H", ref _ic268[26])) * 0.08))))).S("\" fill=\"#b49ad8\"/></g>");
COL_266 = Arr(((V)("#ffffff")), ((V)("#fff2cc")), ((V)("#cfe4ff")), ((V)("#ffffff")), ((V)("#ffd6ef")), ((V)("#bff6ee")));
Call(rep_22, V.Undef, ((V)(170D)), Fn((V _arrowThis276, int _argc269, V i_275, V _a272, V _a273, V _a274, V[] _rest270) => {
MC[] _mc283 = _mc;
V u_277 = default;
double t_278 = 0;
V y_279 = default;
V z_280 = default;
V x_281 = default;
double r_282 = 0;
u_277 = Call(R_264, V.Undef);
t_278 = (0.25 + (ToNum(Call(R_264, V.Undef)) * 0.75));
y_279 = InvokeC(G_263, "y", ref _mc283[68], ((V)(t_278)));
z_280 = InvokeC(G_263, "z", ref _mc283[69], y_279);
x_281 = InvokeC(G_263, "x", ref _mc283[70], u_277, y_279);
r_282 = ((0.45 + (ToNum(Call(R_264, V.Undef)) * 0.7)) * ToNum(z_280));
s_265.S("<circle cx=\"").V(Call(f1_20, V.Undef, x_281)).S("\" cy=\"").V(Call(f1_20, V.Undef, y_279)).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)(r_282)))).S("\" fill=\"").V(GetIdx(COL_266, (ToNum(i_275) % 6D))).S("\">").V(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.25;1;0.25")), Call(n4_21, V.Undef, ((V)((1.6 + (ToNum(Call(R_264, V.Undef)) * 3.2))))), Call(n4_21, V.Undef, ((V)(((-ToNum(Call(R_264, V.Undef))) * 4D)))))).S("</circle>");
return default;
}, 1, "", true));
{
V y_284 = default;
V z_285 = default;
V x_286 = default;
y_284 = InvokeC(G_263, "y", ref _mc287[71], ((V)(0.8)));
z_285 = InvokeC(G_263, "z", ref _mc287[72], y_284);
x_286 = InvokeC(G_263, "x", ref _mc287[73], ((V)(0.3)), y_284);
s_265.S("<g opacity=\"0\"><path d=\"M0 0L").V(Call(f1_20, V.Undef, ((V)(((-26D) * ToNum(z_285)))))).S(" ").V(Call(f1_20, V.Undef, ((V)(((-1D) * ToNum(z_285)))))).S("L").V(Call(f1_20, V.Undef, ((V)(((-26D) * ToNum(z_285)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(z_285)))))).S("Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(f1_20, V.Undef, x_286)).S(" ").V(Call(f1_20, V.Undef, y_284)).S(")\"/>").V(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)(11D)), ((V)((-3D))), ((V)(" keyTimes=\"0;0.86;0.89;0.94;1\"")))).V(Call(at_18, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 0;").V(Call(f1_20, V.Undef, ((V)((60D * ToNum(z_285)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((3D * ToNum(z_285)))))).S(";").V(Call(f1_20, V.Undef, ((V)((110D * ToNum(z_285)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((6D * ToNum(z_285)))))).S(";").V(Call(f1_20, V.Undef, ((V)((110D * ToNum(z_285)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((6D * ToNum(z_285)))))).End())), ((V)(11D)), ((V)((-3D))), ((V)(" keyTimes=\"0;0.86;0.89;0.94;1\"")))).S("</g>");
}
yb_267 = (ToNum(GetC(G_263, "H", ref _ic268[27])) - (4.4 * ToNum(InvokeC(G_263, "z", ref _mc287[74], GetC(G_263, "H", ref _ic268[28])))));
return ((V)(JsStrBuf.Begin().S(s_265.Str).V(Call(light_33, V.Undef, G_263, ((V)(0.25)), ((V)(0.04)))).V(Call(trim_32, V.Undef, G_263, ((V)(4.4)), ((V)("#5e3722")), ((V)(JsStrBuf.Begin().S("<path d=\"").V(InvokeC(G_263, "hl", ref _mc287[75], ((V)((yb_267 - (0.6 * ToNum(GetC(G_263, "s", ref _ic268[29])))))))).S("\" stroke=\"#ffcf7a\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((4D * ToNum(GetC(G_263, "s", ref _ic268[30]))))))).S("\" opacity=\"0.4\" filter=\"url(#cb3)\">").V(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.3;0.55;0.3")), ((V)(4D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))).S("</path><path d=\"").V(InvokeC(G_263, "hl", ref _mc287[76], ((V)((yb_267 - (0.3 * ToNum(GetC(G_263, "s", ref _ic268[31])))))))).S("\" stroke=\"#ffe7b8\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(GetC(G_263, "s", ref _ic268[32]))))))).S("\"/>").End())))).End()));
return default;
}, 1, "cSky", false);
cNeb_39 = Fn((V _self288, int _argc289, V G_295, V _a292, V _a293, V _a294, V[] _rest290) => {
MC[] _mc323 = _mc;
IC[] _ic300 = _ic;
V R_296 = default;
JsStrBuf s_297 = null;
V CL_298 = default;
double yb_299 = 0;
if (_self288.IsNullish) _self288 = GlobalV;
R_296 = Call(rng_16, V.Undef, ((V)("neb14")));
s_297 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(GetC(G_295, "tr", ref _ic300[33])).S("\" fill=\"#0a0818\"/>").End());
CL_298 = Arr(Arr(((V)("#7a3cff")), ((V)(0.2)), ((V)(0.55)), ((V)(0.22))), Arr(((V)("#3fd0ff")), ((V)(0.55)), ((V)(0.7)), ((V)(0.18))), Arr(((V)("#ff5fb4")), ((V)(0.82)), ((V)(0.5)), ((V)(0.16))), Arr(((V)("#a66bff")), ((V)(0.4)), ((V)(0.9)), ((V)(0.2))), Arr(((V)("#3fd0ff")), ((V)(0.05)), ((V)(0.85)), ((V)(0.14))), Arr(((V)("#ff5fb4")), ((V)(0.65)), ((V)(0.95)), ((V)(0.12))), Arr(((V)("#7a3cff")), ((V)(0.95)), ((V)(0.8)), ((V)(0.18))));
s_297.S("<g filter=\"url(#cb6)\">").V(InvokeC(InvokeC(CL_298, "map", ref _mc323[79], Fn((V _arrowThis317, int _argc301, V _a303, V i_307, V _a305, V _a306, V[] _rest302) => {
MC[] _mc321 = _mc;
IC[] _ic322 = _ic;
V y_318 = default;
V x_319 = default;
V dx_320 = default;
V c_310 = default;
V u_312 = default;
V t_314 = default;
V w_316 = default;
{ V _t308 = ListOf(_a303);
{ V _t309 = GetIdx(_t308, 0D);
c_310 = _t309; }
{ V _t311 = GetIdx(_t308, 1D);
u_312 = _t311; }
{ V _t313 = GetIdx(_t308, 2D);
t_314 = _t313; }
{ V _t315 = GetIdx(_t308, 3D);
w_316 = _t315; }
}
y_318 = InvokeC(G_295, "y", ref _mc321[77], t_314);
x_319 = InvokeC(G_295, "x", ref _mc321[78], u_312, y_318);
dx_320 = Call(f1_20, V.Undef, ((V)((((NumTruthy((ToNum(i_307) % 2D)) ? (-1D) : 1D) * ToNum(GetC(G_295, "W", ref _ic322[34]))) * 0.05))));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_20, V.Undef, x_319)).S("\" cy=\"").V(Call(f1_20, V.Undef, y_318)).S("\" rx=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_295, "W", ref _ic322[35])) * ToNum(w_316)))))).S("\" ry=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_295, "H", ref _ic322[36])) * 0.16))))).S("\" fill=\"").V(c_310).S("\" opacity=\"0.55\">").V(Call(at_18, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(dx_320).S(" 0;0 0").End())), ((V)((14D + (ToNum(i_307) * 3D)))), ((V)(((-ToNum(i_307)) * 2D))), Call(SPL_19, V.Undef, ((V)(2D))))).V(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.4;0.7;0.4")), Add(((V)(6D)), i_307), ((V)((-ToNum(i_307)))), Call(SPL_19, V.Undef, ((V)(2D))))).S("</ellipse>").End()));
return default;
}, 2, "", true)), "join", ref _mc323[80], ((V)("")))).S("</g>");
Call(rep_22, V.Undef, ((V)(120D)), Fn((V _arrowThis331, int _argc324, V i_330, V _a327, V _a328, V _a329, V[] _rest325) => {
MC[] _mc335 = _mc;
double t_332 = 0;
V y_333 = default;
V z_334 = default;
t_332 = (0.2 + (ToNum(Call(R_296, V.Undef)) * 0.8));
y_333 = InvokeC(G_295, "y", ref _mc335[81], ((V)(t_332)));
z_334 = InvokeC(G_295, "z", ref _mc335[82], y_333);
s_297.S("<circle cx=\"").V(Call(f1_20, V.Undef, InvokeC(G_295, "x", ref _mc335[83], Call(R_296, V.Undef), y_333))).S("\" cy=\"").V(Call(f1_20, V.Undef, y_333)).S("\" r=\"").V(Call(f1_20, V.Undef, ((V)(((0.4 + (ToNum(Call(R_296, V.Undef)) * 0.6)) * ToNum(z_334)))))).S("\" fill=\"").S((NumTruthy((ToNum(i_330) % 4D)) ? "#ffffff" : "#cfe6ff")).S("\">").V(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), Call(n4_21, V.Undef, ((V)((1.6 + (ToNum(Call(R_296, V.Undef)) * 3D))))), Call(n4_21, V.Undef, ((V)(((-ToNum(Call(R_296, V.Undef))) * 4D)))))).S("</circle>");
return default;
}, 1, "", true));
s_297.S("<defs><linearGradient id=\"nsw\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#e6dcff\" stop-opacity=\"0.14\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><rect x=\"").V(Call(f1_20, V.Undef, ((V)(((-ToNum(GetC(G_295, "W", ref _ic300[37]))) * 0.3))))).S("\" width=\"").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_295, "W", ref _ic300[38])) * 0.2))))).S("\" height=\"").V(GetC(G_295, "H", ref _ic300[39])).S("\" fill=\"url(#nsw)\">").V(Call(at_18, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 0;").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_295, "W", ref _ic300[40])) * 1.5))))).S(" 0").End())), ((V)(9D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.5;1\"")))).S("</rect>");
yb_299 = (ToNum(GetC(G_295, "H", ref _ic300[41])) - (3.6 * ToNum(InvokeC(G_295, "z", ref _mc323[84], GetC(G_295, "H", ref _ic300[42])))));
return ((V)(JsStrBuf.Begin().S(s_297.Str).V(Call(light_33, V.Undef, G_295, ((V)(0.2)), ((V)(0.03)))).V(Call(trim_32, V.Undef, G_295, ((V)(3.6)), ((V)("#0e0b1e")), ((V)(JsStrBuf.Begin().S("<path d=\"").V(InvokeC(G_295, "hl", ref _mc323[85], ((V)((yb_299 - (0.8 * ToNum(GetC(G_295, "s", ref _ic300[43])))))))).S("\" stroke=\"#7a6cff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((4D * ToNum(GetC(G_295, "s", ref _ic300[44]))))))).S("\" opacity=\"0.4\" filter=\"url(#cb3)\">").V(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.2;0.5;0.2")), ((V)(4D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))).S("</path><path d=\"").V(InvokeC(G_295, "hl", ref _mc323[86], ((V)((yb_299 + (0.6 * ToNum(GetC(G_295, "s", ref _ic300[45])))))))).S("\" stroke=\"#a49bff\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(GetC(G_295, "s", ref _ic300[46]))))))).S("\"/>").End())))).End()));
return default;
}, 1, "cNeb", false);
RD_8 = GetC(GV("window", ref _ic336[47]), "RenoDraw", ref _ic336[48]);
X_9 = GetC(GV("window", ref _ic336[49]), "House3D", ref _ic336[50]);
if (!(Truthy(((((((RD_8 is var _t337 && !Truthy(_t337) ? _t337 : GetC(RD_8, "PLUS13", ref _ic336[51])) is var _t338 && !Truthy(_t338) ? _t338 : GetC(RD_8, "H12", ref _ic336[52])) is var _t339 && !Truthy(_t339) ? _t339 : GetC(RD_8, "H11", ref _ic336[53])) is var _t340 && !Truthy(_t340) ? _t340 : GetC(RD_8, "H10", ref _ic336[54])) is var _t341 && !Truthy(_t341) ? _t341 : X_9) is var _t342 && !Truthy(_t342) ? _t342 : GetC(X_9, "K", ref _ic336[55]))))) {
Call(GV("setTimeout", ref _ic336[56]), V.Undef, boot_343.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS14", ref _ic336[57]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic336[58]);
shade_11 = GetC(K_10, "shade", ref _ic336[59]);
N_12 = GetC(RD_8, "N", ref _ic336[60]);
PI_13 = System.Math.PI;
H_14 = GetC(RD_8, "H10", ref _ic336[61]);
{ V _t344 = H_14;
if (_t344.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t344));
{ V _t345 = Get(_t344, "cam");
cam_15 = _t345; }
{ V _t346 = Get(_t344, "rng");
rng_16 = _t346; }
{ V _t347 = Get(_t344, "an");
an_17 = _t347; }
{ V _t348 = Get(_t344, "at");
at_18 = _t348; }
{ V _t349 = Get(_t344, "SPL");
SPL_19 = _t349; }
{ V _t350 = Get(_t344, "f1");
f1_20 = _t350; }
{ V _t351 = Get(_t344, "n4");
n4_21 = _t351; }
{ V _t352 = Get(_t344, "rep");
rep_22 = _t352; }
{ V _t353 = Get(_t344, "pth");
pth_23 = _t353; }
{ V _t354 = Get(_t344, "P2");
P2_24 = _t354; } }
{ V _t355 = GetC(RD_8, "H11", ref _ic336[62]);
if (_t355.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t355));
{ V _t356 = Get(_t355, "DEF11");
DEF11_25 = _t356; }
{ V _t357 = Get(_t355, "zsort");
zsort_26 = _t357; } }
box3_27 = Fn((V _arrowThis366, int _argc358, V C_364, V o_365, V _a362, V _a363, V[] _rest359) => {
MC[] _mc368 = _mc;
IC[] _ic367 = _ic;
return InvokeC(H_14, "box3", ref _mc368[87], C_364, Object_assign(NewObj(0).V, o_365, Lit(ref _sh[0], _ln[0], V.Null, V.Null, ((V)((Truthy(GetC(o_365, "gl", ref _ic367[64])) ? Min(ToNum(GetC(o_365, "gl", ref _ic367[63])), 0.2) : 0D))), ((V)(1D)), ((V)(0.95)), Call(shade_11, V.Undef, GetC(o_365, "col", ref _ic367[65]), ((V)(0.32))), ((V)(0.5)))));
}, 2, "", true);
cyl3_28 = Fn((V _arrowThis381, int _argc369, V C_375, V a_376, V b_377, V r_378, V[] _rest370) => {
IC[] _ic383 = _ic;
V col_379 = default;
V o_380 = default;
col_379 = (_argc369 > 4 ? _rest370[0] : V.Undef);
o_380 = (_argc369 > 5 ? _rest370[1] : V.Undef);
return Invoke(H_14, "cyl3", C_375, a_376, b_377, r_378, col_379, Object_assign(NewObj(0).V, (o_380 is var _t382 && Truthy(_t382) ? _t382 : NewObj(0).V), Lit(ref _sh[1], _ln[1], ((V)((Truthy((o_380 is var _t384 && !Truthy(_t384) ? _t384 : (SEqS(GetC(o_380, "mat", ref _ic383[66]), "gloss") ? V.True : V.False))) ? "gloss" : "plastic"))), V.Null, ((V)(0.8)), ((V)(0.95)))));
}, 6, "", true);
sph_29 = Fn((V _arrowThis396, int _argc385, V C_391, V q_392, V r_393, V col_394, V[] _rest386) => {
MC[] _mc398 = _mc;
IC[] _ic399 = _ic;
V c_397 = default;
V o_395 = default;
o_395 = (_argc385 > 4 ? _rest386[0] : V.Undef);
c_397 = InvokeC(C_391, "P", ref _mc398[88], q_392);
return ((V)(JsStrBuf.Begin().V(Invoke(H_14, "sph", C_391, q_392, r_393, col_394, o_395)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(c_397, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(c_397, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_393) * ToNum(GetC(C_391, "k", ref _ic399[67]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_394, ((V)(0.35)))), "\" stroke-width=\"0.5\"/>")).End()));
return default;
}, 5, "", true);
FRM_30 = Lit(ref _sh[4], _ln[4], Lit(ref _sh[2], _ln[2], ((V)(1259.6)), ((V)(70D)), ((V)(303.8)), ((V)(1D))), Lit(ref _sh[3], _ln[3], ((V)(80D)), ((V)(26D)), ((V)(16D)), ((V)(0.16))));
mk_31 = Fn((V _arrowThis407, int _argc400, V F_406, V _a403, V _a404, V _a405, V[] _rest401) => {
IC[] _ic429 = _ic;
V G_408 = default;
V wk_409 = default;
G_408 = Object_assign(NewObj(0).V, F_406);
wk_409 = Fn((V _arrowThis417, int _argc410, V y_416, V _a413, V _a414, V _a415, V[] _rest411) => {
IC[] _ic418 = _ic;
return ((V)((1D - (((2D * ToNum(GetC(G_408, "ins", ref _ic418[68]))) * ToNum(y_416)) / (ToNum(GetC(G_408, "H", ref _ic418[69])) * ToNum(GetC(G_408, "W", ref _ic418[70])))))));
}, 1, "", true);
SetC(G_408, "x", Fn((V _arrowThis427, int _argc419, V u_425, V y_426, V _a423, V _a424, V[] _rest420) => {
IC[] _ic428 = _ic;
return ((V)((((ToNum(GetC(G_408, "ins", ref _ic428[71])) * ToNum(y_426)) / ToNum(GetC(G_408, "H", ref _ic428[72]))) + ((ToNum(u_425) * ToNum(GetC(G_408, "W", ref _ic428[73]))) * ToNum(Call(wk_409, V.Undef, y_426))))));
}, 2, "", true), ref _ic429[74]);
SetC(G_408, "y", Fn((V _arrowThis437, int _argc430, V t_436, V _a433, V _a434, V _a435, V[] _rest431) => {
IC[] _ic438 = _ic;
return ((V)(((ToNum(GetC(G_408, "H", ref _ic438[75])) * (1D - (1D / (1D + ((2D * ToNum(t_436)) / 3D))))) / 0.4)));
}, 1, "", true), ref _ic429[76]);
SetC(G_408, "z", Fn((V _arrowThis446, int _argc439, V y_445, V _a442, V _a443, V _a444, V[] _rest440) => {
IC[] _ic447 = _ic;
return ((V)(((ToNum(GetC(G_408, "s", ref _ic447[77])) * ToNum(Call(wk_409, V.Undef, y_445))) / 0.6)));
}, 1, "", true), ref _ic429[78]);
SetC(G_408, "P", Fn((V _arrowThis456, int _argc448, V u_454, V t_455, V _a452, V _a453, V[] _rest449) => {
MC[] _mc458 = _mc;
V y_457 = default;
y_457 = InvokeC(G_408, "y", ref _mc458[89], t_455);
return ((V)(JsStrBuf.Begin().V(Call(f1_20, V.Undef, InvokeC(G_408, "x", ref _mc458[90], u_454, y_457))).S(" ").V(Call(f1_20, V.Undef, y_457)).End()));
return default;
}, 2, "", true), ref _ic429[79]);
SetC(G_408, "quad", Fn((V _arrowThis469, int _argc459, V u0_465, V t0_466, V u1_467, V t1_468, V[] _rest460) => {
MC[] _mc470 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(G_408, "P", ref _mc470[91], u0_465, t0_466)).S("L").V(InvokeC(G_408, "P", ref _mc470[92], u1_467, t0_466)).S("L").V(InvokeC(G_408, "P", ref _mc470[93], u1_467, t1_468)).S("L").V(InvokeC(G_408, "P", ref _mc470[94], u0_465, t1_468)).S("Z").End()));
}, 4, "", true), ref _ic429[80]);
SetC(G_408, "tr", ((V)(JsStrBuf.Begin().S("M0 0H").V(GetC(G_408, "W", ref _ic429[81])).S("L").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_408, "W", ref _ic429[82])) - ToNum(GetC(G_408, "ins", ref _ic429[83]))))))).S(" ").V(GetC(G_408, "H", ref _ic429[84])).S("H").V(Call(f1_20, V.Undef, GetC(G_408, "ins", ref _ic429[85]))).S("Z").End())), ref _ic429[86]);
SetC(G_408, "hl", Fn((V _arrowThis479, int _argc471, V y_477, V o_478, V _a475, V _a476, V[] _rest472) => {
MC[] _mc480 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_20, V.Undef, InvokeC(G_408, "x", ref _mc480[95], ((V)((-0.02))), y_477))).S(" ").V(Call(f1_20, V.Undef, y_477)).S("H").V(Call(f1_20, V.Undef, InvokeC(G_408, "x", ref _mc480[96], ((V)(1.02)), y_477))).End()));
}, 2, "", true), ref _ic429[87]);
SetC(G_408, "b", Fn((V _arrowThis488, int _argc481, V sd_487, V _a484, V _a485, V _a486, V[] _rest482) => {
IC[] _ic489 = _ic;
return ((V)(JsStrBuf.Begin().S("<filter id=\"cb").V(sd_487).S("\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"").V(Call(n4_21, V.Undef, ((V)((ToNum(sd_487) * (LtN(GetC(G_408, "s", ref _ic489[88]), 1D) ? 0.35 : 1D)))))).S("\"/></filter>").End()));
}, 1, "", true), ref _ic429[89]);
return G_408;
return default;
}, 1, "", true);
trim_32 = Fn((V _arrowThis500, int _argc490, V G_496, V bw_497, V col_498, V ex_499, V[] _rest491) => {
MC[] _mc525 = _mc;
IC[] _ic524 = _ic;
double n_501 = 0;
V w_502 = default;
V L_503 = default;
V R_504 = default;
V sideIn_505 = default;
V back_506 = default;
V sl_507 = default;
V sr_508 = default;
V lipB_509 = default;
V lipL_510 = default;
V lipR_511 = default;
n_501 = 12D;
w_502 = Fn((V _arrowThis519, int _argc512, V y_518, V _a515, V _a516, V _a517, V[] _rest513) => {
MC[] _mc520 = _mc;
return ((V)((ToNum(bw_497) * ToNum(InvokeC(G_496, "z", ref _mc520[97], y_518)))));
}, 1, "", true);
L_503 = Arr();
R_504 = Arr();
{
double i_521 = 0;
i_521 = 0D;
while (true) {
if (!((i_521 <= n_501))) break;
double y_523 = 0;
y_523 = ((ToNum(GetC(G_496, "H", ref _ic524[90])) * i_521) / n_501);
PushC(L_503, ref _mc525[99], Arr(InvokeC(G_496, "x", ref _mc525[98], ((V)(0D)), ((V)(y_523))), ((V)(y_523))));
PushC(R_504, ref _mc525[101], Arr(InvokeC(G_496, "x", ref _mc525[100], ((V)(1D)), ((V)(y_523))), ((V)(y_523))));
i_521++;
}
}
sideIn_505 = Fn((V _arrowThis534, int _argc526, V P_532, V sg_533, V _a530, V _a531, V[] _rest527) => {
MC[] _mc547 = _mc;
return InvokeC(P_532, "map", ref _mc547[102], FnTup((V _arrowThis546, int _argc535, V _a537, V _a538, V _a539, V _a540, V[] _rest536) => {
V x_543 = default;
V y_545 = default;
{ V _t541 = ListOf(_a537);
{ V _t542 = GetIdx(_t541, 0D);
x_543 = _t542; }
{ V _t544 = GetIdx(_t541, 1D);
y_545 = _t544; }
}
return new Tup(Add(x_543, ((V)(((ToNum(sg_533) * ToNum(Call(w_502, V.Undef, y_545))) * 1.6)))), y_545);
}, 1, "", true));
}, 2, "", true);
back_506 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_20, V.Undef, GetC(G_496, "ins", ref _ic524[91]))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_496, "H", ref _ic524[92])) - ToNum(Call(w_502, V.Undef, GetC(G_496, "H", ref _ic524[93])))))))).S("H").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_496, "W", ref _ic524[94])) - ToNum(GetC(G_496, "ins", ref _ic524[95]))))))).S("V").V(GetC(G_496, "H", ref _ic524[96])).S("H").V(Call(f1_20, V.Undef, GetC(G_496, "ins", ref _ic524[97]))).S("Z").End()));
sl_507 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(L_503, "map", ref _mc525[103], P2_24), "join", ref _mc525[104], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(Call(sideIn_505, V.Undef, L_503, ((V)(1D))), "reverse", ref _mc525[105]), "map", ref _mc525[106], P2_24), "join", ref _mc525[107], ((V)("L")))).S("Z").End()));
sr_508 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(R_504, "map", ref _mc525[108], P2_24), "join", ref _mc525[109], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(Call(sideIn_505, V.Undef, R_504, ((V)((-1D)))), "reverse", ref _mc525[110]), "map", ref _mc525[111], P2_24), "join", ref _mc525[112], ((V)("L")))).S("Z").End()));
lipB_509 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_20, V.Undef, Add(GetC(G_496, "ins", ref _ic524[98]), ((V)((ToNum(Call(w_502, V.Undef, GetC(G_496, "H", ref _ic524[99]))) * 1.6)))))).S(" ").V(Call(f1_20, V.Undef, ((V)((ToNum(GetC(G_496, "H", ref _ic524[100])) - ToNum(Call(w_502, V.Undef, GetC(G_496, "H", ref _ic524[101])))))))).S("H").V(Call(f1_20, V.Undef, ((V)(((ToNum(GetC(G_496, "W", ref _ic524[102])) - ToNum(GetC(G_496, "ins", ref _ic524[103]))) - (ToNum(Call(w_502, V.Undef, GetC(G_496, "H", ref _ic524[104]))) * 1.6)))))).End()));
lipL_510 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(sideIn_505, V.Undef, L_503, ((V)(1D))), "map", ref _mc525[113], P2_24), "join", ref _mc525[114], ((V)("L")))).End()));
lipR_511 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(sideIn_505, V.Undef, R_504, ((V)((-1D)))), "map", ref _mc525[115], P2_24), "join", ref _mc525[116], ((V)("L")))).End()));
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(back_506).S("\" fill=\"").V(col_498).S("\"/><path d=\"").V(sl_507).S("\" fill=\"").V(Call(shade_11, V.Undef, col_498, ((V)(0.88)))).S("\"/><path d=\"").V(sr_508).S("\" fill=\"").V(Call(shade_11, V.Undef, col_498, ((V)(0.8)))).S("\"/>").S("<path d=\"").V(lipB_509).V(lipL_510).V(lipR_511).S("\" stroke=\"").V(Call(shade_11, V.Undef, col_498, ((V)(1.4)))).S("\" stroke-width=\"").V(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(GetC(G_496, "s", ref _ic524[105]))))))).S("\" fill=\"none\"/>").V((ex_499 is var _t548 && Truthy(_t548) ? _t548 : ((V)("")))).End()));
return default;
}, 4, "", true);
light_33 = Fn((V _arrowThis558, int _argc549, V G_555, V a_556, V b_557, V _a554, V[] _rest550) => {
IC[] _ic560 = _ic;
return ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"csh\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"").V(a_556).S("\"/><stop offset=\"0.7\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"0.92\" stop-color=\"#ffffff\" stop-opacity=\"").V((b_557 is var _t559 && Truthy(_t559) ? _t559 : ((V)(0.05)))).S("\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"").V(GetC(G_555, "tr", ref _ic560[106])).S("\" fill=\"url(#csh)\"/>").End()));
}, 3, "", true);
doc_34 = Fn((V _arrowThis569, int _argc561, V G_567, V body_568, V _a565, V _a566, V[] _rest562) => {
MC[] _mc571 = _mc;
IC[] _ic570 = _ic;
return ((V)(JsStrBuf.Begin().S("<defs><clipPath id=\"ctc\"><path d=\"").V(GetC(G_567, "tr", ref _ic570[107])).S("\"/></clipPath>").V(InvokeC(G_567, "b", ref _mc571[117], ((V)(1D)))).V(InvokeC(G_567, "b", ref _mc571[118], ((V)(3D)))).V(InvokeC(G_567, "b", ref _mc571[119], ((V)(6D)))).S("</defs><g clip-path=\"url(#ctc)\">").V(body_568).S("</g>").End()));
}, 2, "", true);
WALLC_40 = Lit(ref _sh[5], _ln[5], ((V)("#c5c3bc")), ((V)("#4a4e57")), ((V)("#951e33")), ((V)("#704329")), ((V)("#27223a")));
CBASE_41 = Lit(ref _sh[6], _ln[6], Arr(((V)("#7c6852")), ((V)("#a07c52"))), Arr(((V)("#26282d")), ((V)("#9aa0a6"))), Arr(((V)("#3e2416")), ((V)("#4a2b1a"))), Arr(((V)("#0b0e26")), ((V)("#5e3722"))), Arr(((V)("#0a0818")), ((V)("#0e0b1e"))));
CEIL14_42 = Lit(ref _sh[7], _ln[7], cPipes_35, cTile_36, cCoffer_37, cSky_38, cNeb_39);
cardOf_43 = Fn((V _arrowThis579, int _argc572, V k_578, V _a575, V _a576, V _a577, V[] _rest573) => {
IC[] _ic582 = _ic;
V G_580 = default;
V w_581 = default;
G_580 = Call(mk_31, V.Undef, GetC(FRM_30, "card", ref _ic582[108]));
w_581 = GetK(WALLC_40, k_578);
return ((V)(JsStrBuf.Begin().S("<path d=\"M16 26H64V56H16Z\" fill=\"").V(w_581).S("\"/><path d=\"M0 0L16 26V56H0Z\" fill=\"").V(Call(shade_11, V.Undef, w_581, ((V)(0.88)))).S("\"/><path d=\"M80 0L64 26V56H80Z\" fill=\"").V(Call(shade_11, V.Undef, w_581, ((V)(0.8)))).S("\"/><path d=\"M16 26V56M64 26V56\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/>").V(Call(doc_34, V.Undef, G_580, InvokeK(CEIL14_42, k_578, G_580))).S("<path d=\"").V(GetC(G_580, "tr", ref _ic582[109])).S("\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.25\" stroke-width=\"0.5\"/>").End()));
return default;
}, 1, "", true);
DEF14_44 = ((V)(JsStrBuf.Begin().V(DEF11_25).S("<filter id=\"l14b1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.8\"/></filter><filter id=\"l14b3\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"3\"/></filter>").S("<radialGradient id=\"l14w\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff0c0\" stop-opacity=\"0.85\"/><stop offset=\"0.35\" stop-color=\"#ffd27a\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffc060\" stop-opacity=\"0\"/></radialGradient>").End()));
glow_45 = Fn((V _arrowThis594, int _argc583, V C_589, V q_590, V r_591, V op_592, V[] _rest584) => {
MC[] _mc596 = _mc;
IC[] _ic597 = _ic;
V c_595 = default;
V A_593 = default;
A_593 = (_argc583 > 4 ? _rest584[0] : V.Undef);
c_595 = InvokeC(C_589, "P", ref _mc596[120], q_590);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(c_595, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(c_595, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(r_591) * ToNum(GetC(C_589, "k", ref _ic597[110]))))))), "\" fill=\"url(#l14w)\" opacity=\"", ToStr(op_592), "\">", ToStr((A_593 is var _t598 && Truthy(_t598) ? _t598 : ((V)("")))), "</circle>")));
return default;
}, 5, "", true);
ring_46 = Fn((V _arrowThis611, int _argc599, V C_605, V y_606, V r_607, V a0_608, V[] _rest600) => {
V a1_609 = default;
V n_610 = default;
a1_609 = (_argc599 > 4 ? _rest600[0] : V.Undef);
n_610 = (_argc599 > 5 ? _rest600[1] : V.Undef);
return Call(rep_22, V.Undef, Add(n_610, ((V)(1D))), Fn((V _arrowThis619, int _argc612, V i_618, V _a615, V _a616, V _a617, V[] _rest613) => {
MC[] _mc621 = _mc;
V a_620 = default;
a_620 = Add(a0_608, ((V)((((ToNum(a1_609) - ToNum(a0_608)) * ToNum(i_618)) / ToNum(n_610)))));
return InvokeC(C_605, "p", ref _mc621[121], ((V)((ToNum(r_607) * FdLibm.Sin(ToNum(a_620))))), y_606, ((V)((ToNum(r_607) * FdLibm.Cos(ToNum(a_620))))));
return default;
}, 1, "", true));
}, 6, "", true);
swing_47 = Fn((V _arrowThis633, int _argc622, V C_628, V q_629, V deg_630, V T_631, V[] _rest623) => {
MC[] _mc635 = _mc;
V c_634 = default;
V b_632 = default;
b_632 = (_argc622 > 4 ? _rest623[0] : V.Undef);
c_634 = InvokeC(C_628, "P", ref _mc635[122], q_629);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"", NumStr((-ToNum(deg_630))), " ", ToStr(Call(P2_24, V.Undef, c_634)), ";", ToStr(deg_630), " ", ToStr(Call(P2_24, V.Undef, c_634)), ";", NumStr((-ToNum(deg_630))), " ", ToStr(Call(P2_24, V.Undef, c_634)), "\" dur=\"", ToStr(Call(n4_21, V.Undef, T_631)), "s\" begin=\"", ToStr(Call(n4_21, V.Undef, (b_632 is var _t636 && Truthy(_t636) ? _t636 : ((V)(0D))))), "s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_19, V.Undef, ((V)(2D)))), "/>")));
return default;
}, 5, "", true);
FLK_48 = Fn((V _arrowThis645, int _argc637, V T_643, V b_644, V _a641, V _a642, V[] _rest638) => {
return Call(an_17, V.Undef, ((V)("opacity")), ((V)("1;0.9;1;0.72;1;1")), T_643, b_644, ((V)(" keyTimes=\"0;0.3;0.45;0.5;0.56;1\"")));
}, 2, "", true);
SetC(N_12, "bulb14", Fn((V _arrowThis653, int _argc646, V S_652, V _a649, V _a650, V _a651, V[] _rest647) => {
IC[] _ic697 = _ic;
double T_654 = 0;
V D_655 = default;
T_654 = 46D;
D_655 = Lit(ref _sh[8], _ln[8], ((V)(16D)), ((V)(16D)), ((V)("ceil")), Fn((V _arrowThis662, int _argc656, V _a658, V _a659, V _a660, V _a661, V[] _rest657) => {
return Arr();
}, 0, "build", true));
SetC(D_655, "fx", Fn((V _arrowThis670, int _argc663, V ctx_669, V _a666, V _a667, V _a668, V[] _rest664) => {
MC[] _mc677 = _mc;
IC[] _ic678 = _ic;
V C_671 = default;
V b_672 = default;
V k_673 = default;
V chain_674 = default;
V fil_675 = default;
V s_676 = default;
C_671 = Call(cam_15, V.Undef, ctx_669);
b_672 = InvokeC(C_671, "P", ref _mc677[123], Arr(((V)(0D)), ((V)(9.5)), ((V)(0D))));
k_673 = GetC(C_671, "k", ref _ic678[111]);
chain_674 = Add(InvokeC(Call(rep_22, V.Undef, ((V)(9D)), Fn((V _arrowThis686, int _argc679, V i_685, V _a682, V _a683, V _a684, V[] _rest680) => {
MC[] _mc688 = _mc;
V q_687 = default;
q_687 = InvokeC(C_671, "p", ref _mc688[124], ((V)((1.3 + (ToNum(i_685) * 0.05)))), ((V)((16D - (ToNum(i_685) * 1.15)))), ((V)(0.6)));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(q_687, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(q_687, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.36 * ToNum(k_673)))))), "\" fill=\"#b9b2a2\" stroke=\"#6e685c\" stroke-width=\"0.2\"/>")));
return default;
}, 1, "", true)), "join", ref _mc677[125], ((V)(""))), Call(Fn((V _arrowThis696, int _argc689, V q_695, V _a692, V _a693, V _a694, V[] _rest690) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(q_695, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(q_695, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.8 * ToNum(k_673)))))), "\" fill=\"#d8cfbc\" stroke=\"#6e685c\" stroke-width=\"0.25\"/>")));
}, 1, "", true), V.Undef, InvokeC(C_671, "p", ref _mc677[126], ((V)(1.75)), ((V)(5.2)), ((V)(0.6)))));
fil_675 = ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 0)) - (1.2 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(b_672, 1), ((V)((1.8 * ToNum(k_673))))))), "L", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 0)) - (0.8 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 1)) - (0.6 * ToNum(k_673))))))), "Q", ToStr(Call(f1_20, V.Undef, GetI(b_672, 0))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 1)) - (1.6 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(b_672, 0), ((V)((0.8 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 1)) - (0.6 * ToNum(k_673))))))), "L", ToStr(Call(f1_20, V.Undef, Add(GetI(b_672, 0), ((V)((1.2 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(b_672, 1), ((V)((1.8 * ToNum(k_673))))))), "\" stroke=\"#ff9a2a\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(k_673)))))), "\" fill=\"none\"/><path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 0)) - (0.8 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 1)) - (0.6 * ToNum(k_673))))))), "Q", ToStr(Call(f1_20, V.Undef, GetI(b_672, 0))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 1)) - (1.6 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(b_672, 0), ((V)((0.8 * ToNum(k_673))))))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 1)) - (0.6 * ToNum(k_673))))))), "\" stroke=\"#fff6d0\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.18 * ToNum(k_673)))))), "\" fill=\"none\"/>")));
s_676 = Call(cyl3_28, V.Undef, C_671, Arr(((V)(0D)), ((V)((T_654 - 2D))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_654)), ((V)(0D))), ((V)(3.2)), ((V)("#efe8d8")));
s_676 = ((V)(JsStrBuf.Begin().V(s_676).S(string.Concat("<g>", ToStr(Call(swing_47, V.Undef, C_671, Arr(((V)(0D)), ((V)((T_654 - 2D))), ((V)(0D))), ((V)(2.6)), ((V)(4.6)))), ToStr(Call(glow_45, V.Undef, C_671, Arr(((V)(0D)), ((V)(9.5)), ((V)(0D))), ((V)(17D)), ((V)(0.9)), Call(FLK_48, V.Undef, ((V)(5.2))))))).V(Call(cyl3_28, V.Undef, C_671, Arr(((V)(0D)), ((V)((T_654 - 2D))), ((V)(0D))), Arr(((V)(0D)), ((V)(20D)), ((V)(0D))), ((V)(0.4)), ((V)("#2c2622")))).V(Call(cyl3_28, V.Undef, C_671, Arr(((V)(0D)), ((V)(20D)), ((V)(0D))), Arr(((V)(0D)), ((V)(15D)), ((V)(0D))), ((V)(1.8)), ((V)("#ddd5c4")))).V(Call(cyl3_28, V.Undef, C_671, Arr(((V)(0D)), ((V)(15D)), ((V)(0D))), Arr(((V)(0D)), ((V)(12.6)), ((V)(0D))), ((V)(1.15)), ((V)("#c9a85a")))).S(string.Concat("<g>", ToStr(Call(swing_47, V.Undef, C_671, Arr(((V)(1.3)), ((V)(16D)), ((V)(0.6))), ((V)(6D)), ((V)(2.3)), ((V)((-0.6))))), ToStr(chain_674), "</g>")).V(Call(sph_29, V.Undef, C_671, Arr(((V)(0D)), ((V)(9.5)), ((V)(0D))), ((V)(3.6)), ((V)("#fff1b8")), Lit(ref _sh[9], _ln[9], ((V)(0.92))))).S(string.Concat("<g>", ToStr(Call(FLK_48, V.Undef, ((V)(5.2)))), ToStr(fil_675), "</g>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 0)) - (1.3 * ToNum(k_673))))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(b_672, 1)) - (1.4 * ToNum(k_673))))))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_673)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(k_673)))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/></g>")).End()));
return Lit(ref _sh[10], _ln[10], DEF14_44, s_676, InvokeC(C_671, "bb", ref _mc677[127], ((V)(4D))));
return default;
}, 1, "", true), ref _ic697[112]);
return D_655;
return default;
}, 1, "", true), ref _ic336[113]);
SetC(N_12, "track14", Fn((V _arrowThis705, int _argc698, V S_704, V _a701, V _a702, V _a703, V[] _rest699) => {
IC[] _ic761 = _ic;
double T_706 = 0;
V HX_707 = default;
V D_708 = default;
T_706 = 34D;
HX_707 = Arr(((V)((-27D))), ((V)((-9D))), ((V)(9D)), ((V)(27D)));
D_708 = Lit(ref _sh[11], _ln[11], ((V)(84D)), ((V)(14D)), ((V)("ceil")), Fn((V _arrowThis715, int _argc709, V _a711, V _a712, V _a713, V _a714, V[] _rest710) => {
return Arr();
}, 0, "build", true));
SetC(D_708, "fx", Fn((V _arrowThis723, int _argc716, V ctx_722, V _a719, V _a720, V _a721, V[] _rest717) => {
MC[] _mc737 = _mc;
IC[] _ic728 = _ic;
V C_724 = default;
V k_725 = default;
JsStrBuf s_726 = null;
JsStrBuf beams_727 = null;
C_724 = Call(cam_15, V.Undef, ctx_722);
k_725 = GetC(C_724, "k", ref _ic728[114]);
s_726 = new JsStrBuf("");
beams_727 = new JsStrBuf("");
InvokeC(Arr(((V)((-30D))), ((V)(30D))), "forEach", ref _mc737[128], Fn((V _arrowThis736, int _argc729, V x_735, V _a732, V _a733, V _a734, V[] _rest730) => {
return ((V)(s_726.V(Add(Call(cyl3_28, V.Undef, C_724, Arr(x_735, ((V)((T_706 - 0.6))), ((V)(0D))), Arr(x_735, ((V)(T_706)), ((V)(0D))), ((V)(2.2)), ((V)("#2a2b30"))), Call(cyl3_28, V.Undef, C_724, Arr(x_735, ((V)((T_706 - 5D))), ((V)(0D))), Arr(x_735, ((V)((T_706 - 0.6))), ((V)(0D))), ((V)(0.55)), ((V)("#3a3c42"))))).Str));
}, 1, "", true));
s_726.V(Call(box3_27, V.Undef, C_724, Lit(ref _sh[12], _ln[12], Arr(((V)(0D)), ((V)((T_706 - 7.6))), ((V)(0D))), ((V)(82D)), ((V)(2.6)), ((V)(3.2)), ((V)(0.6)), ((V)("#1d1e22"))))).S(string.Concat("<path d=\"M", ToStr(Call(P2_24, V.Undef, InvokeC(C_724, "p", ref _mc737[129], ((V)((-40D))), ((V)((T_706 - 6.2))), ((V)(1.62))))), "L", ToStr(Call(P2_24, V.Undef, InvokeC(C_724, "p", ref _mc737[130], ((V)(40D)), ((V)((T_706 - 6.2))), ((V)(1.62))))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.22\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.4 * ToNum(k_725)))))), "\"/>"));
InvokeC(HX_707, "forEach", ref _mc737[135], Fn((V _arrowThis746, int _argc738, V x_744, V i_745, V _a742, V _a743, V[] _rest739) => {
MC[] _mc752 = _mc;
double dx_747 = 0;
V L_748 = default;
V id_749 = default;
Tup F_750 = default;
V dim_751 = default;
dx_747 = (ToNum(x_744) * 0.12);
L_748 = InvokeC(C_724, "P", ref _mc752[131], Arr(Add(x_744, ((V)(dx_747))), ((V)((T_706 - 14.4))), ((V)(4.2))));
id_749 = InvokeC(C_724, "u", ref _mc752[132], ((V)("tb")));
F_750 = new Tup(InvokeC(C_724, "p", ref _mc752[133], ((V)((ToNum(Add(x_744, ((V)((dx_747 * 4D))))) - 12D))), ((V)((-30D))), ((V)(34D))), InvokeC(C_724, "p", ref _mc752[134], Add(Add(x_744, ((V)((dx_747 * 4D)))), ((V)(12D))), ((V)((-30D))), ((V)(34D))));
dim_751 = Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(6D)), ((V)(((-ToNum(i_745)) * 1.5))), Call(SPL_19, V.Undef, ((V)(2D))));
beams_727.S(string.Concat("<defs><linearGradient id=\"", ToStr(id_749), "\" gradientUnits=\"userSpaceOnUse\" x1=\"", ToStr(Call(f1_20, V.Undef, GetI(L_748, 0))), "\" y1=\"", ToStr(Call(f1_20, V.Undef, GetI(L_748, 1))), "\" x2=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(Add(GetI(F_750.Get(0), 0), GetI(F_750.Get(1), 0))) / 2D))))), "\" y2=\"", ToStr(Call(f1_20, V.Undef, GetI(F_750.Get(0), 1))), "\"><stop offset=\"0\" stop-color=\"#ffe2a8\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffd690\" stop-opacity=\"0\"/></linearGradient></defs><g>", ToStr(Call(swing_47, V.Undef, C_724, Arr(x_744, ((V)((T_706 - 9D))), ((V)(0D))), ((V)(5D)), Add(((V)(9D)), i_745), ((V)(((-ToNum(i_745)) * 2D))))), "<g>", ToStr(dim_751), "<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(L_748, 0)) - (1.6 * ToNum(k_725))))))), " ", ToStr(Call(f1_20, V.Undef, GetI(L_748, 1))), "L", ToStr(Call(P2_24, V.Undef, F_750.Get(0))), "L", ToStr(Call(P2_24, V.Undef, F_750.Get(1))), "L", ToStr(Call(f1_20, V.Undef, Add(GetI(L_748, 0), ((V)((1.6 * ToNum(k_725))))))), " ", ToStr(Call(f1_20, V.Undef, GetI(L_748, 1))), "Z\" fill=\"url(#", ToStr(id_749), ")\"/></g></g>"));
s_726.S(string.Concat("<g>", ToStr(Call(swing_47, V.Undef, C_724, Arr(x_744, ((V)((T_706 - 9D))), ((V)(0D))), ((V)(5D)), Add(((V)(9D)), i_745), ((V)(((-ToNum(i_745)) * 2D))))))).V(Call(cyl3_28, V.Undef, C_724, Arr(x_744, ((V)((T_706 - 7.6))), ((V)(0D))), Arr(x_744, ((V)((T_706 - 10D))), ((V)(0D))), ((V)(0.6)), ((V)("#2a2b30")))).V(Call(cyl3_28, V.Undef, C_724, Arr(((V)((ToNum(x_744) - (dx_747 * 0.2)))), ((V)((T_706 - 10.4))), ((V)((-2.2)))), Arr(Add(x_744, ((V)(dx_747))), ((V)((T_706 - 14.4))), ((V)(4.2))), ((V)(2.3)), ((V)("#1b1c20")), Lit(ref _sh[13], _ln[13], ((V)("gloss")), Fn((V _arrowThis760, int _argc753, V cr_759, V _a756, V _a757, V _a758, V[] _rest754) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(cr_759) * 0.8))))), "\" fill=\"#fff2cc\"/><circle r=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(cr_759) * 0.45))))), "\" fill=\"#ffffff\"/>")));
}, 1, "cap", true)))).S(string.Concat("<g>", ToStr(dim_751), ToStr(Call(glow_45, V.Undef, C_724, Arr(Add(x_744, ((V)(dx_747))), ((V)((T_706 - 14.6))), ((V)(4.6))), ((V)(5D)), ((V)(0.8)))), "</g></g>"));
return default;
}, 2, "", true));
return Lit(ref _sh[14], _ln[14], DEF14_44, ((V)(string.Concat(beams_727.Str, s_726.Str))), InvokeC(C_724, "bb", ref _mc737[136], ((V)(4D))));
return default;
}, 1, "", true), ref _ic761[115]);
return D_708;
return default;
}, 1, "", true), ref _ic336[116]);
SetC(N_12, "flush14", Fn((V _arrowThis769, int _argc762, V S_768, V _a765, V _a766, V _a767, V[] _rest763) => {
IC[] _ic825 = _ic;
double T_770 = 0;
V GD_771 = default;
V D_772 = default;
T_770 = 14D;
GD_771 = ((V)("#c9a04a"));
D_772 = Lit(ref _sh[15], _ln[15], ((V)(34D)), ((V)(34D)), ((V)("ceil")), Fn((V _arrowThis779, int _argc773, V _a775, V _a776, V _a777, V _a778, V[] _rest774) => {
return Arr();
}, 0, "build", true));
SetC(D_772, "fx", Fn((V _arrowThis787, int _argc780, V ctx_786, V _a783, V _a784, V _a785, V[] _rest781) => {
MC[] _mc823 = _mc;
IC[] _ic824 = _ic;
V C_788 = default;
JsStrBuf s_789 = null;
V TI_790 = default;
V m_791 = default;
C_788 = Call(cam_15, V.Undef, ctx_786);
s_789 = new JsStrBuf("");
TI_790 = Arr(Arr(((V)((T_770 - 1.2))), ((V)((T_770 - 4.4))), ((V)(13.6)), ((V)(12.4))), Arr(((V)((T_770 - 5.2))), ((V)((T_770 - 8D))), ((V)(11D)), ((V)(8.6))), Arr(((V)((T_770 - 8.8))), ((V)((T_770 - 10.8))), ((V)(7.4)), ((V)(4.2))));
s_789.V(Add(Call(glow_45, V.Undef, C_788, Arr(((V)(0D)), ((V)(T_770)), ((V)(0D))), ((V)(34D)), ((V)(0.6)), Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.45;0.75;0.45")), ((V)(5D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))), Call(cyl3_28, V.Undef, C_788, Arr(((V)(0D)), ((V)((T_770 - 1.2))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_770)), ((V)(0D))), ((V)(15D)), GD_771, Lit(ref _sh[16], _ln[16], ((V)("gloss"))))));
InvokeC(TI_790, "forEach", ref _mc823[140], Fn((V _arrowThis808, int _argc792, V _a794, V i_798, V _a796, V _a797, V[] _rest793) => {
MC[] _mc822 = _mc;
V y0_801 = default;
V y1_803 = default;
V r0_805 = default;
V r1_807 = default;
{ V _t799 = ListOf(_a794);
{ V _t800 = GetIdx(_t799, 0D);
y0_801 = _t800; }
{ V _t802 = GetIdx(_t799, 1D);
y1_803 = _t802; }
{ V _t804 = GetIdx(_t799, 2D);
r0_805 = _t804; }
{ V _t806 = GetIdx(_t799, 3D);
r1_807 = _t806; }
}
s_789.V(Call(cyl3_28, V.Undef, C_788, Arr(((V)(0D)), y0_801, ((V)(0D))), Arr(((V)(0D)), y1_803, ((V)(0D))), r0_805, ((V)("#f6f0e2")), Lit(ref _sh[17], _ln[17], r1_807, ((V)(0.96)))));
s_789.V(InvokeC(Call(rep_22, V.Undef, ((V)(9D)), Fn((V _arrowThis816, int _argc809, V j_815, V _a812, V _a813, V _a814, V[] _rest810) => {
MC[] _mc821 = _mc;
IC[] _ic820 = _ic;
V a_817 = default;
V p_818 = default;
V q_819 = default;
a_817 = Add(GetC(C_788, "thV", ref _ic820[117]), ((V)(((ToNum(j_815) - 4D) * 0.3))));
p_818 = InvokeC(C_788, "p", ref _mc821[137], ((V)((ToNum(r0_805) * FdLibm.Sin(ToNum(a_817))))), y0_801, ((V)((ToNum(r0_805) * FdLibm.Cos(ToNum(a_817))))));
q_819 = InvokeC(C_788, "p", ref _mc821[138], ((V)((ToNum(r1_807) * FdLibm.Sin(ToNum(a_817))))), y1_803, ((V)((ToNum(r1_807) * FdLibm.Cos(ToNum(a_817))))));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_24, V.Undef, p_818)), "L", ToStr(Call(P2_24, V.Undef, q_819)), "\" stroke=\"#d6c7a6\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.22 * ToNum(GetC(C_788, "k", ref _ic820[118]))))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc822[139], ((V)(""))));
if (LtN(i_798, 2D)) {
s_789.V(Call(cyl3_28, V.Undef, C_788, Arr(((V)(0D)), y1_803, ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(y1_803) - 0.8))), ((V)(0D))), r1_807, GD_771, Lit(ref _sh[18], _ln[18], ((V)("gloss")))));
}
return default;
}, 2, "", true));
m_791 = InvokeC(C_788, "P", ref _mc823[141], Arr(((V)(0D)), ((V)((T_770 - 6D))), ((V)(0D))));
s_789.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetI(m_791, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(m_791, 1))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((9D * ToNum(GetC(C_788, "k", ref _ic824[119]))))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((3.4 * ToNum(GetC(C_788, "k", ref _ic824[120]))))))), "\" fill=\"#fff6d8\" opacity=\"0.5\" filter=\"url(#l14b1)\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.35;0.6;0.35")), ((V)(5D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))), "</ellipse>")).V(Call(sph_29, V.Undef, C_788, Arr(((V)(0D)), ((V)((T_770 - 12D))), ((V)(0D))), ((V)(1.4)), GD_771));
return Lit(ref _sh[19], _ln[19], DEF14_44, ((V)(s_789.Str)), InvokeC(C_788, "bb", ref _mc823[142], ((V)(4D))));
return default;
}, 1, "", true), ref _ic825[121]);
return D_772;
return default;
}, 1, "", true), ref _ic336[122]);
SetC(N_12, "chand14", Fn((V _arrowThis833, int _argc826, V S_832, V _a829, V _a830, V _a831, V[] _rest827) => {
IC[] _ic1026 = _ic;
double T_834 = 0;
V GD_835 = default;
V D_836 = default;
T_834 = 60D;
GD_835 = ((V)("#c9a04a"));
D_836 = Lit(ref _sh[20], _ln[20], ((V)(50D)), ((V)(50D)), ((V)("ceil")), Fn((V _arrowThis843, int _argc837, V _a839, V _a840, V _a841, V _a842, V[] _rest838) => {
return Arr();
}, 0, "build", true));
SetC(D_836, "fx", Fn((V _arrowThis851, int _argc844, V ctx_850, V _a847, V _a848, V _a849, V[] _rest845) => {
MC[] _mc876 = _mc;
IC[] _ic874 = _ic;
V C_852 = default;
V k_853 = default;
V v_854 = default;
JsStrBuf top_855 = null;
V L_856 = default;
V ch_857 = default;
double R1_858 = 0;
double Y1_859 = 0;
double R2_860 = 0;
double Y2_861 = 0;
V fr_862 = default;
V rp_863 = default;
V back_864 = default;
V ringB_865 = default;
V ringF_866 = default;
V cand_867 = default;
V drop_868 = default;
V isF_869 = default;
V Lb_870 = default;
V Lf_871 = default;
V arms_872 = default;
V body_873 = default;
C_852 = Call(cam_15, V.Undef, ctx_850);
k_853 = GetC(C_852, "k", ref _ic874[123]);
v_854 = GetC(C_852, "v", ref _ic874[124]);
top_855 = JsStrBuf.Local("");
L_856 = Arr();
top_855.V(Add(Call(cyl3_28, V.Undef, C_852, Arr(((V)(0D)), ((V)((T_834 - 1.6))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_834)), ((V)(0D))), ((V)(4.4)), GD_835, Lit(ref _sh[21], _ln[21], ((V)("gloss")))), Call(box3_27, V.Undef, C_852, Lit(ref _sh[22], _ln[22], Arr(((V)(0D)), ((V)((T_834 - 6D))), ((V)(0D))), ((V)(5D)), ((V)(4.4)), ((V)(5D)), ((V)(0.8)), ((V)("#7a5a24"))))));
{
V q_875 = default;
q_875 = InvokeC(C_852, "p", ref _mc876[143], ((V)(0D)), ((V)((T_834 - 4D))), ((V)(2.55)));
top_855.S(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(q_875, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(q_875, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.45 * ToNum(k_853)))))), "\" fill=\"#6fe39a\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(1.6)))), "</circle>"));
}
ch_857 = InvokeC(Call(rep_22, V.Undef, ((V)(10D)), Fn((V _arrowThis884, int _argc877, V i_883, V _a880, V _a881, V _a882, V[] _rest878) => {
MC[] _mc886 = _mc;
V q_885 = default;
q_885 = InvokeC(C_852, "p", ref _mc886[144], ((V)(0D)), ((V)(((T_834 - 6.6) - (ToNum(i_883) * 1.9)))), ((V)(0D)));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetI(q_885, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(q_885, 1))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(((NumTruthy((ToNum(i_883) % 2D)) ? 0.35 : 0.7) * ToNum(k_853)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.05 * ToNum(k_853)))))), "\" fill=\"none\" stroke=\"", ToStr(GD_835), "\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.35 * ToNum(k_853)))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc876[145], ((V)("")));
R1_858 = 20D;
Y1_859 = 22D;
R2_860 = 11D;
Y2_861 = 30D;
fr_862 = Fn((V _arrowThis894, int _argc887, V a_893, V _a890, V _a891, V _a892, V[] _rest888) => {
return ((((FdLibm.Sin(ToNum(a_893)) * ToNum(GetI(v_854, 0))) + (FdLibm.Cos(ToNum(a_893)) * ToNum(GetI(v_854, 2)))) > 0D) ? V.True : V.False);
}, 1, "", true);
rp_863 = Fn((V _arrowThis903, int _argc895, V P_901, V w_902, V _a899, V _a900, V[] _rest896) => {
MC[] _mc904 = _mc;
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_901, "map", ref _mc904[146], P2_24), "join", ref _mc904[147], ((V)("L")))), "\" stroke=\"", ToStr(GD_835), "\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(w_902) * ToNum(k_853)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M", ToStr(InvokeC(InvokeC(P_901, "map", ref _mc904[148], P2_24), "join", ref _mc904[149], ((V)("L")))), "\" stroke=\"#fff0b8\" stroke-opacity=\"0.5\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(w_902) * 0.3) * ToNum(k_853)))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_20, V.Undef, ((V)((((-ToNum(w_902)) * 0.25) * ToNum(k_853)))))), ")\"/>")));
}, 2, "", true);
back_864 = Add(GetC(C_852, "thV", ref _ic874[125]), ((V)(PI_13)));
ringB_865 = Fn((V _arrowThis914, int _argc905, V r_911, V y_912, V w_913, V _a910, V[] _rest906) => {
return Call(rp_863, V.Undef, Call(ring_46, V.Undef, C_852, y_912, r_911, ((V)((ToNum(back_864) - (PI_13 / 2D)))), Add(back_864, ((V)((PI_13 / 2D)))), ((V)(24D))), w_913);
}, 3, "", true);
ringF_866 = Fn((V _arrowThis924, int _argc915, V r_921, V y_922, V w_923, V _a920, V[] _rest916) => {
IC[] _ic925 = _ic;
return Call(rp_863, V.Undef, Call(ring_46, V.Undef, C_852, y_922, r_921, ((V)((ToNum(GetC(C_852, "thV", ref _ic925[126])) - (PI_13 / 2D)))), Add(GetC(C_852, "thV", ref _ic925[127]), ((V)((PI_13 / 2D)))), ((V)(24D))), w_923);
}, 3, "", true);
cand_867 = Fn((V _arrowThis936, int _argc926, V r_932, V y_933, V a_934, V i_935, V[] _rest927) => {
MC[] _mc940 = _mc;
double x_937 = 0;
double z_938 = 0;
V f_939 = default;
x_937 = (ToNum(r_932) * FdLibm.Sin(ToNum(a_934)));
z_938 = (ToNum(r_932) * FdLibm.Cos(ToNum(a_934)));
f_939 = InvokeC(C_852, "P", ref _mc940[150], Arr(((V)(x_937)), Add(y_933, ((V)(5.4))), ((V)(z_938))));
return ((V)(JsStrBuf.Begin().V(Add(Add(Call(cyl3_28, V.Undef, C_852, Arr(((V)(x_937)), y_933, ((V)(z_938))), Arr(((V)(x_937)), Add(y_933, ((V)(0.6))), ((V)(z_938))), ((V)(1.5)), GD_835, Lit(ref _sh[23], _ln[23], ((V)("gloss")))), Call(cyl3_28, V.Undef, C_852, Arr(((V)(x_937)), Add(y_933, ((V)(0.6))), ((V)(z_938))), Arr(((V)(x_937)), Add(y_933, ((V)(4.4))), ((V)(z_938))), ((V)(0.85)), ((V)("#f6efe0")))), Call(glow_45, V.Undef, C_852, Arr(((V)(x_937)), Add(y_933, ((V)(5.4))), ((V)(z_938))), ((V)(5D)), ((V)(0.8)), Call(FLK_48, V.Undef, ((V)((3D + ((ToNum(i_935) % 3D) * 0.7)))), ((V)(((-ToNum(i_935)) * 0.4))))))).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetI(f_939, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(f_939, 1))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.75 * ToNum(k_853)))))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)((1.25 * ToNum(k_853)))))), "\" fill=\"#fff0c0\"/>")).End()));
return default;
}, 4, "", true);
drop_868 = Fn((V _arrowThis951, int _argc941, V r_947, V y_948, V a_949, V i_950, V[] _rest942) => {
MC[] _mc958 = _mc;
double x_952 = 0;
double z_953 = 0;
V q_954 = default;
V h_955 = default;
double w_956 = 0;
double hh_957 = 0;
x_952 = (ToNum(r_947) * FdLibm.Sin(ToNum(a_949)));
z_953 = (ToNum(r_947) * FdLibm.Cos(ToNum(a_949)));
q_954 = InvokeC(C_852, "P", ref _mc958[151], Arr(((V)(x_952)), ((V)((ToNum(y_948) - 3.4))), ((V)(z_953))));
h_955 = InvokeC(C_852, "P", ref _mc958[152], Arr(((V)(x_952)), y_948, ((V)(z_953))));
w_956 = (1D * ToNum(k_853));
hh_957 = (1.8 * ToNum(k_853));
return ((V)(string.Concat(string.Concat("<path d=\"M", ToStr(Call(P2_24, V.Undef, h_955)), "L", ToStr(Call(f1_20, V.Undef, GetI(q_954, 0))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_954, 1)) - hh_957))))), "\" stroke=\"#d9e8ee\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.15 * ToNum(k_853)))))), "\"/><path d=\"M", ToStr(Call(f1_20, V.Undef, GetI(q_954, 0))), " ", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_954, 1)) - hh_957))))), "L", ToStr(Call(f1_20, V.Undef, Add(GetI(q_954, 0), ((V)(w_956))))), " ", ToStr(Call(f1_20, V.Undef, GetI(q_954, 1))), "L", ToStr(Call(f1_20, V.Undef, GetI(q_954, 0))), " ", ToStr(Call(f1_20, V.Undef, Add(GetI(q_954, 1), ((V)((hh_957 * 1.4)))))), "L", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_954, 0)) - w_956))))), " ", ToStr(Call(f1_20, V.Undef, GetI(q_954, 1))), "Z\" fill=\"#dff3ff\" stroke=\"#9cc6d8\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.15 * ToNum(k_853)))))), "\" opacity=\"0.9\"/>"), string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_954, 0)) - (w_956 * 0.3)))))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_954, 1)) - (hh_957 * 0.3)))))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.55 * ToNum(k_853)))))), "\" fill=\"#ffffff\" opacity=\"0\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)((2.6 + ((ToNum(i_950) % 5D) * 0.5)))), ((V)(((-ToNum(i_950)) * 0.37))), ((V)(" keyTimes=\"0;0.6;0.7;0.8;1\"")))), "</circle>"))));
return default;
}, 4, "", true);
Call(rep_22, V.Undef, ((V)(8D)), Fn((V _arrowThis966, int _argc959, V i_965, V _a962, V _a963, V _a964, V[] _rest960) => {
MC[] _mc968 = _mc;
double a_967 = 0;
a_967 = (((ToNum(i_965) * PI_13) / 4D) + (PI_13 / 8D));
PushC(L_856, ref _mc968[153], Lit(ref _sh[24], _ln[24], Arr(((V)((R1_858 * FdLibm.Sin(a_967)))), ((V)(Y1_859)), ((V)((R1_858 * FdLibm.Cos(a_967))))), Call(cand_867, V.Undef, ((V)(R1_858)), ((V)(Y1_859)), ((V)(a_967)), i_965)));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis976, int _argc969, V i_975, V _a972, V _a973, V _a974, V[] _rest970) => {
MC[] _mc978 = _mc;
double a_977 = 0;
a_977 = (((ToNum(i_975) * 2D) * PI_13) / 5D);
PushC(L_856, ref _mc978[154], Lit(ref _sh[25], _ln[25], Arr(((V)((R2_860 * FdLibm.Sin(a_977)))), ((V)(Y2_861)), ((V)((R2_860 * FdLibm.Cos(a_977))))), Call(cand_867, V.Undef, ((V)(R2_860)), ((V)(Y2_861)), ((V)(a_977)), Add(i_975, ((V)(8D))))));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(16D)), Fn((V _arrowThis986, int _argc979, V i_985, V _a982, V _a983, V _a984, V[] _rest980) => {
MC[] _mc988 = _mc;
double a_987 = 0;
a_987 = ((ToNum(i_985) * PI_13) / 8D);
PushC(L_856, ref _mc988[155], Lit(ref _sh[26], _ln[26], Arr(((V)((R1_858 * FdLibm.Sin(a_987)))), ((V)((Y1_859 - 2D))), ((V)((R1_858 * FdLibm.Cos(a_987))))), Call(drop_868, V.Undef, ((V)(R1_858)), ((V)(Y1_859)), ((V)(a_987)), i_985)));
return default;
}, 1, "", true));
Call(rep_22, V.Undef, ((V)(10D)), Fn((V _arrowThis996, int _argc989, V i_995, V _a992, V _a993, V _a994, V[] _rest990) => {
MC[] _mc998 = _mc;
double a_997 = 0;
a_997 = (((ToNum(i_995) * PI_13) / 5D) + 0.3);
PushC(L_856, ref _mc998[156], Lit(ref _sh[27], _ln[27], Arr(((V)(((R2_860 * 0.9) * FdLibm.Sin(a_997)))), ((V)((Y2_861 - 2D))), ((V)(((R2_860 * 0.9) * FdLibm.Cos(a_997))))), Call(drop_868, V.Undef, ((V)((R2_860 * 0.9))), ((V)((Y2_861 - 0.4))), ((V)(a_997)), Add(i_995, ((V)(16D))))));
return default;
}, 1, "", true));
isF_869 = Fn((V _arrowThis1006, int _argc999, V o_1005, V _a1002, V _a1003, V _a1004, V[] _rest1000) => {
IC[] _ic1007 = _ic;
return ((((ToNum(GetI(GetC(o_1005, "q", ref _ic1007[128]), 0)) * ToNum(GetI(v_854, 0))) + (ToNum(GetI(GetC(o_1005, "q", ref _ic1007[129]), 2)) * ToNum(GetI(v_854, 2)))) > 0D) ? V.True : V.False);
}, 1, "", true);
Lb_870 = InvokeC(L_856, "filter", ref _mc876[157], Fn((V _arrowThis1015, int _argc1008, V o_1014, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
return (!(Truthy(Call(isF_869, V.Undef, o_1014))) ? V.True : V.False);
}, 1, "", true));
Lf_871 = InvokeC(L_856, "filter", ref _mc876[158], isF_869);
arms_872 = InvokeC(Call(rep_22, V.Undef, ((V)(8D)), Fn((V _arrowThis1023, int _argc1016, V i_1022, V _a1019, V _a1020, V _a1021, V[] _rest1017) => {
MC[] _mc1025 = _mc;
double a_1024 = 0;
a_1024 = (((ToNum(i_1022) * PI_13) / 4D) + (PI_13 / 8D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_24, V.Undef, InvokeC(C_852, "p", ref _mc1025[159], ((V)(0D)), ((V)(28D)), ((V)(0D))))), "Q", ToStr(Call(P2_24, V.Undef, InvokeC(C_852, "p", ref _mc1025[160], ((V)(((R1_858 * 0.5) * FdLibm.Sin(a_1024)))), ((V)(18D)), ((V)(((R1_858 * 0.5) * FdLibm.Cos(a_1024))))))), " ", ToStr(Call(P2_24, V.Undef, InvokeC(C_852, "p", ref _mc1025[161], ((V)((R1_858 * FdLibm.Sin(a_1024)))), ((V)(Y1_859)), ((V)((R1_858 * FdLibm.Cos(a_1024))))))), "\" stroke=\"", ToStr(GD_835), "\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.7 * ToNum(k_853)))))), "\" fill=\"none\"/>")));
return default;
}, 1, "", true)), "join", ref _mc876[162], ((V)("")));
body_873 = Add(Add(Add(Add(Add(Add(Add(Add(Add(Add(Add(Call(glow_45, V.Undef, C_852, Arr(((V)(0D)), ((V)(26D)), ((V)(0D))), ((V)(38D)), ((V)(0.55)), Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.45;0.65;0.45")), ((V)(4D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))), ch_857), Call(ringB_865, V.Undef, ((V)(R1_858)), ((V)(Y1_859)), ((V)(1.3)))), Call(ringB_865, V.Undef, ((V)(R2_860)), ((V)(Y2_861)), ((V)(1D)))), Call(zsort_26, V.Undef, C_852, Lb_870)), arms_872), Call(cyl3_28, V.Undef, C_852, Arr(((V)(0D)), ((V)((T_834 - 25D))), ((V)(0D))), Arr(((V)(0D)), ((V)(13D)), ((V)(0D))), ((V)(1.2)), GD_835, Lit(ref _sh[28], _ln[28], ((V)("gloss"))))), Call(sph_29, V.Undef, C_852, Arr(((V)(0D)), ((V)(26D)), ((V)(0D))), ((V)(2.6)), GD_835)), Call(sph_29, V.Undef, C_852, Arr(((V)(0D)), ((V)(12D)), ((V)(0D))), ((V)(1.7)), GD_835)), Call(ringF_866, V.Undef, ((V)(R1_858)), ((V)(Y1_859)), ((V)(1.3)))), Call(ringF_866, V.Undef, ((V)(R2_860)), ((V)(Y2_861)), ((V)(1D)))), Call(zsort_26, V.Undef, C_852, Lf_871));
body_873 = ((V)(string.Concat("<g>", ToStr(Call(swing_47, V.Undef, C_852, Arr(((V)(0D)), ((V)((T_834 - 6D))), ((V)(0D))), ((V)(1.4)), ((V)(7D)))), "<g>", ToStr(Call(at_18, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 ", ToStr(Call(f1_20, V.Undef, ((V)((2.4 * ToNum(k_853)))))), ";0 0"))), ((V)(12D)), ((V)(0D)), Call(SPL_19, V.Undef, ((V)(2D))))), ToStr(body_873), "</g></g>")));
return Lit(ref _sh[29], _ln[29], DEF14_44, ((V)(JsStrBuf.Begin().V(body_873).S(top_855.Str).End())), InvokeC(C_852, "bb", ref _mc876[163], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1026[130]);
return D_836;
return default;
}, 1, "", true), ref _ic336[131]);
SetC(N_12, "halo14", Fn((V _arrowThis1034, int _argc1027, V S_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
IC[] _ic1133 = _ic;
double T_1035 = 0;
double R1_1036 = 0;
double Y1_1037 = 0;
double R2_1038 = 0;
double Y2_1039 = 0;
V D_1040 = default;
T_1035 = 40D;
R1_1036 = 42D;
Y1_1037 = 18D;
R2_1038 = 29D;
Y2_1039 = 22D;
D_1040 = Lit(ref _sh[30], _ln[30], ((V)(96D)), ((V)(96D)), ((V)("ceil")), Fn((V _arrowThis1047, int _argc1041, V _a1043, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
return Arr();
}, 0, "build", true));
SetC(D_1040, "fx", Fn((V _arrowThis1055, int _argc1048, V ctx_1054, V _a1051, V _a1052, V _a1053, V[] _rest1049) => {
MC[] _mc1071 = _mc;
IC[] _ic1070 = _ic;
V C_1056 = default;
V k_1057 = default;
V A_1058 = default;
V B_1059 = default;
V g_1060 = default;
V STO_1061 = default;
double Lg_1062 = 0;
JsStrBuf s_1063 = null;
V path_1064 = default;
V bk_1065 = default;
V rings_1066 = default;
V c_1067 = default;
double rx_1068 = 0;
double ry_1069 = 0;
C_1056 = Call(cam_15, V.Undef, ctx_1054);
k_1057 = GetC(C_1056, "k", ref _ic1070[132]);
A_1058 = InvokeC(C_1056, "P", ref _mc1071[164], Arr(((V)((-R1_1036))), ((V)(Y1_1037)), ((V)(0D))));
B_1059 = InvokeC(C_1056, "P", ref _mc1071[165], Arr(((V)(R1_1036)), ((V)(Y1_1037)), ((V)(0D))));
g_1060 = InvokeC(C_1056, "u", ref _mc1071[166], ((V)("ag")));
STO_1061 = ((V)("<stop offset=\"0\" stop-color=\"#4fe0b0\"/><stop offset=\"0.25\" stop-color=\"#3fb8ff\"/><stop offset=\"0.5\" stop-color=\"#a66bff\"/><stop offset=\"0.75\" stop-color=\"#ff6ad5\"/><stop offset=\"1\" stop-color=\"#4fe0b0\"/>"));
Lg_1062 = (ToNum(GetI(B_1059, 0)) - ToNum(GetI(A_1058, 0)));
s_1063 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"", ToStr(g_1060), "\" gradientUnits=\"userSpaceOnUse\" x1=\"", ToStr(Call(f1_20, V.Undef, GetI(A_1058, 0))), "\" y1=\"0\" x2=\"", ToStr(Call(f1_20, V.Undef, GetI(B_1059, 0))), "\" y2=\"0\" spreadMethod=\"repeat\">", ToStr(STO_1061), "<animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"0 0;", ToStr(Call(f1_20, V.Undef, ((V)(Lg_1062)))), " 0\" dur=\"7s\" repeatCount=\"indefinite\"/></linearGradient></defs>"));
path_1064 = Fn((V _arrowThis1082, int _argc1072, V r_1078, V y_1079, V a0_1080, V a1_1081, V[] _rest1073) => {
MC[] _mc1083 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(ring_46, V.Undef, C_1056, y_1079, r_1078, a0_1080, a1_1081, ((V)(40D))), "map", ref _mc1083[167], P2_24), "join", ref _mc1083[168], ((V)("L")))).End()));
}, 4, "", true);
bk_1065 = Add(GetC(C_1056, "thV", ref _ic1070[133]), ((V)(PI_13)));
Call(rep_22, V.Undef, ((V)(3D)), Fn((V _arrowThis1091, int _argc1084, V i_1090, V _a1087, V _a1088, V _a1089, V[] _rest1085) => {
MC[] _mc1095 = _mc;
double a_1092 = 0;
V top_1093 = default;
V bot_1094 = default;
a_1092 = ((((ToNum(i_1090) * 2D) * PI_13) / 3D) + 0.4);
top_1093 = InvokeC(C_1056, "p", ref _mc1095[169], ((V)(((R1_1036 * 0.6) * FdLibm.Sin(a_1092)))), ((V)(T_1035)), ((V)(((R1_1036 * 0.6) * FdLibm.Cos(a_1092)))));
bot_1094 = InvokeC(C_1056, "p", ref _mc1095[170], ((V)((R1_1036 * FdLibm.Sin(a_1092)))), ((V)(Y1_1037)), ((V)((R1_1036 * FdLibm.Cos(a_1092)))));
s_1063.S(string.Concat("<path d=\"M", ToStr(Call(P2_24, V.Undef, top_1093)), "L", ToStr(Call(P2_24, V.Undef, bot_1094)), "\" stroke=\"#c9cfd8\" stroke-opacity=\"0.7\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.18 * ToNum(k_1057)))))), "\"/>")).S(string.Concat("<circle cx=\"", ToStr(Call(f1_20, V.Undef, GetI(top_1093, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(top_1093, 1))), "\" r=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.9 * ToNum(k_1057)))))), "\" fill=\"#c9cfd8\"/>"));
return default;
}, 1, "", true));
s_1063.S(string.Concat("<g filter=\"url(#l14b3)\" opacity=\"0.5\">", ToStr(InvokeC(Call(rep_22, V.Undef, ((V)(5D)), Fn((V _arrowThis1103, int _argc1096, V i_1102, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
MC[] _mc1107 = _mc;
double a_1104 = 0;
V p_1105 = default;
V q_1106 = default;
a_1104 = ((ToNum(bk_1065) - (PI_13 / 2D)) + ((ToNum(i_1102) * PI_13) / 4D));
p_1105 = InvokeC(C_1056, "p", ref _mc1107[171], ((V)((R1_1036 * FdLibm.Sin(a_1104)))), ((V)(Y1_1037)), ((V)((R1_1036 * FdLibm.Cos(a_1104)))));
q_1106 = InvokeC(C_1056, "p", ref _mc1107[172], ((V)(((R1_1036 * 0.8) * FdLibm.Sin(a_1104)))), ((V)((T_1035 - 4D))), ((V)(((R1_1036 * 0.8) * FdLibm.Cos(a_1104)))));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(p_1105, 0)) - (4D * ToNum(k_1057))))))), " ", ToStr(Call(f1_20, V.Undef, GetI(p_1105, 1))), "L", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(GetI(q_1106, 0)) - (3D * ToNum(k_1057))))))), " ", ToStr(Call(f1_20, V.Undef, GetI(q_1106, 1))), "L", ToStr(Call(f1_20, V.Undef, Add(GetI(q_1106, 0), ((V)((3D * ToNum(k_1057))))))), " ", ToStr(Call(f1_20, V.Undef, GetI(q_1106, 1))), "L", ToStr(Call(f1_20, V.Undef, Add(GetI(p_1105, 0), ((V)((4D * ToNum(k_1057))))))), " ", ToStr(Call(f1_20, V.Undef, GetI(p_1105, 1))), "Z\" fill=\"url(#", ToStr(g_1060), ")\">", ToStr(Call(an_17, V.Undef, ((V)("opacity")), ((V)("0.2;0.7;0.2")), ((V)((4D + (ToNum(i_1102) * 0.9)))), ((V)((-ToNum(i_1102)))))), "</path>")));
return default;
}, 1, "", true)), "join", ref _mc1071[173], ((V)("")))), "</g>"));
rings_1066 = Fn((V _arrowThis1117, int _argc1108, V a0_1114, V a1_1115, V op_1116, V _a1113, V[] _rest1109) => {
MC[] _mc1132 = _mc;
return InvokeC(InvokeC(Arr(Arr(((V)(R1_1036)), ((V)(Y1_1037)), ((V)(2.4))), Arr(((V)(R2_1038)), ((V)(Y2_1039)), ((V)(1.5)))), "map", ref _mc1132[174], Fn((V _arrowThis1131, int _argc1118, V _a1120, V _a1121, V _a1122, V _a1123, V[] _rest1119) => {
V r_1126 = default;
V y_1128 = default;
V w_1130 = default;
{ V _t1124 = ListOf(_a1120);
{ V _t1125 = GetIdx(_t1124, 0D);
r_1126 = _t1125; }
{ V _t1127 = GetIdx(_t1124, 1D);
y_1128 = _t1127; }
{ V _t1129 = GetIdx(_t1124, 2D);
w_1130 = _t1129; }
}
return ((V)(string.Concat("<path d=\"", ToStr(Call(path_1064, V.Undef, r_1126, y_1128, a0_1114, a1_1115)), "\" stroke=\"url(#", ToStr(g_1060), ")\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(w_1130) * 2.6) * ToNum(k_1057)))))), "\" fill=\"none\" opacity=\"", NumStr((ToNum(op_1116) * 0.45)), "\" filter=\"url(#l14b1)\"/><path d=\"", ToStr(Call(path_1064, V.Undef, r_1126, y_1128, a0_1114, a1_1115)), "\" stroke=\"#e8ecf2\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((ToNum(w_1130) * ToNum(k_1057)))))), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"", ToStr(op_1116), "\"/><path d=\"", ToStr(Call(path_1064, V.Undef, r_1126, y_1128, a0_1114, a1_1115)), "\" stroke=\"url(#", ToStr(g_1060), ")\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)(((ToNum(w_1130) * 0.62) * ToNum(k_1057)))))), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"", ToStr(op_1116), "\"/>")));
}, 1, "", true)), "join", ref _mc1132[175], ((V)("")));
}, 3, "", true);
s_1063.V(Call(rings_1066, V.Undef, ((V)((ToNum(bk_1065) - (PI_13 / 2D)))), Add(bk_1065, ((V)((PI_13 / 2D)))), ((V)(0.75))));
c_1067 = InvokeC(C_1056, "P", ref _mc1071[176], Arr(((V)(0D)), ((V)(Y1_1037)), ((V)(0D))));
rx_1068 = (System.Math.Abs((ToNum(GetI(B_1059, 0)) - ToNum(GetI(A_1058, 0)))) / 2D);
ry_1069 = System.Math.Abs((ToNum(GetI(InvokeC(C_1056, "P", ref _mc1071[177], Arr(((V)(0D)), ((V)(Y1_1037)), ((V)(R1_1036)))), 1)) - ToNum(GetI(c_1067, 1))));
s_1063.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_20, V.Undef, GetI(c_1067, 0))), "\" cy=\"", ToStr(Call(f1_20, V.Undef, GetI(c_1067, 1))), "\" rx=\"", ToStr(Call(f1_20, V.Undef, ((V)(rx_1068)))), "\" ry=\"", ToStr(Call(f1_20, V.Undef, ((V)(ry_1069)))), "\" fill=\"none\" stroke=\"#bff6ee\" stroke-width=\"", ToStr(Call(f1_20, V.Undef, ((V)((0.6 * ToNum(k_1057)))))), "\" opacity=\"0\"><animate attributeName=\"rx\" values=\"", ToStr(Call(f1_20, V.Undef, ((V)(rx_1068)))), ";", ToStr(Call(f1_20, V.Undef, ((V)((rx_1068 * 1.3))))), "\" dur=\"3.2s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"", ToStr(Call(f1_20, V.Undef, ((V)(ry_1069)))), ";", ToStr(Call(f1_20, V.Undef, ((V)((ry_1069 * 1.3))))), "\" dur=\"3.2s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.8;0\" dur=\"3.2s\" repeatCount=\"indefinite\"/></ellipse>"));
s_1063.V(Call(rings_1066, V.Undef, ((V)((ToNum(GetC(C_1056, "thV", ref _ic1070[134])) - (PI_13 / 2D)))), Add(GetC(C_1056, "thV", ref _ic1070[135]), ((V)((PI_13 / 2D)))), ((V)(1D))));
return Lit(ref _sh[31], _ln[31], DEF14_44, ((V)(s_1063.Str)), InvokeC(C_1056, "bb", ref _mc1071[178], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1133[136]);
return D_1040;
return default;
}, 1, "", true), ref _ic336[137]);
draw13_49 = GetC(RD_8, "draw", ref _ic336[138]);
SetC(RD_8, "draw", Fn((V _arrowThis1142, int _argc1134, V r_1140, V o_1141, V _a1138, V _a1139, V[] _rest1135) => {
MC[] _mc1150 = _mc;
IC[] _ic1144 = _ic;
V res_1143 = default;
res_1143 = Call(draw13_49, V.Undef, r_1140, o_1141);
if (Truthy(((!(Truthy(res_1143)) ? V.True : V.False) is var _t1145 && Truthy(_t1145) ? _t1145 : GetC(res_1143, "_p14", ref _ic1144[139])))) {
return res_1143;
}
try {
V k_1146 = default;
k_1146 = (GetC(r_1140, "c14", ref _ic1144[140]) is var _t1147 && !Truthy(_t1147) ? _t1147 : GetK(CEIL14_42, GetC(r_1140, "c14", ref _ic1144[141])));
if (Truthy((k_1146 is var _t1148 && !Truthy(_t1148) ? _t1148 : GetC(res_1143, "surf", ref _ic1144[142])))) {
V G_1149 = default;
SetC(res_1143, "_p14", ((V)(1D)), ref _ic1144[143]);
SetC(res_1143, "vb", ((V)("0 0 80 56")), ref _ic1144[144]);
SetC(res_1143, "svg", InvokeC(RD_8, "svgDoc", ref _mc1150[179], ((V)("0 0 80 56")), Arr(), Call(cardOf_43, V.Undef, GetC(r_1140, "c14", ref _ic1144[145]))), ref _ic1144[146]);
SetC(res_1143, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic1144[149]), V.Undef, GetC(res_1143, "svg", ref _ic1144[148]))).End())), ref _ic1144[150]);
G_1149 = Call(mk_31, V.Undef, GetC(FRM_30, "room", ref _ic1144[151]));
SetC(res_1143, "ceilRoom", InvokeC(RD_8, "svgDoc", ref _mc1150[180], ((V)(JsStrBuf.Begin().S("0 0 ").V(GetC(G_1149, "W", ref _ic1144[152])).S(" ").V(GetC(G_1149, "H", ref _ic1144[153])).End())), Arr(), Call(doc_34, V.Undef, G_1149, Call(k_1146, V.Undef, G_1149))), ref _ic1144[154]);
SetC(res_1143, "ceilBase", GetI(GetK(CBASE_41, GetC(r_1140, "c14", ref _ic1144[155])), 0), ref _ic1144[156]);
SetC(res_1143, "ceilTrim", GetI(GetK(CBASE_41, GetC(r_1140, "c14", ref _ic1144[157])), 1), ref _ic1144[158]);
}
} catch (System.Exception _ex1151) {
V e_1152 = default;
e_1152 = Caught(_ex1151);
InvokeC(GV("console", ref _ic1144[160]), "warn", ref _mc1150[181], ((V)("reno plus14")), GetC(r_1140, "id", ref _ic1144[159]), e_1152);
}
return res_1143;
return default;
}, 2, "", true), ref _ic336[161]);
SetC(RD_8, "SET14", Lit(ref _sh[42], _ln[42], Lit(ref _sh[32], _ln[32], ((V)("pipes")), ((V)("Spider on a thread")), ((V)("Bare wooden joists under rough subfloor boards, a grey drain pipe and a copper water line on metal straps, a stapled wire sagging between the joists, and dusty cobwebs in the corners. A tiny spider bobs on its thread."))), Lit(ref _sh[33], _ln[33], ((V)("tile")), ((V)("A light grey T-bar grid holding charcoal acoustic foam tiles that soak up sound. One tile has been knocked a little askew and there is a return-air grille in the back row."))), Lit(ref _sh[34], _ln[34], ((V)("coffer")), ((V)("Deep coffers framed by dark walnut beams, each lined in burgundy to match the velvet walls, with a gold rosette at every crossing and a warm pin light glowing in each coffer."))), Lit(ref _sh[35], _ln[35], ((V)("sky")), ((V)("Twinkling stars")), ((V)("A navy night-sky dome full of fibre-optic stars in warm and cool white that twinkle at their own pace, a faint Milky Way, now and then a shooting star, and a walnut crown with an amber LED cove."))), Lit(ref _sh[36], _ln[36], ((V)("neb")), ((V)("Drifting nebula")), ((V)("A 360-degree projection vault: violet, cyan and pink nebula clouds drift slowly over a field of twinkling stars while a soft projector sweep passes over, edged in obsidian with a violet light line."))), Lit(ref _sh[37], _ln[37], ((V)("bulb14")), V.Null, ((V)("Swaying bulb")), ((V)("A clear utility bulb in a porcelain socket on a short cloth cord, with a glowing filament and a little pull chain. It sways gently, the chain swings and the light flickers now and then."))), Lit(ref _sh[38], _ln[38], ((V)("track14")), V.Null, ((V)("Dimming spots")), ((V)("A black ceiling track on two rods with four spot cans. The cans pan slowly and their warm beams dim up and down like someone is playing with the dimmer."))), Lit(ref _sh[39], _ln[39], ((V)("flush14")), V.Null, ((V)("Soft glow")), ((V)("An Art Deco flush-mount: a brass canopy with three stepped frosted-glass tiers, fluted lines and brass bands, glowing softly and lighting the ceiling around it."))), Lit(ref _sh[40], _ln[40], ((V)("chand14")), V.Null, ((V)("Sparkling crystals")), ((V)("A brass chandelier on a motorized winch: a chain, two rings of candle bulbs and rows of crystal drops that sparkle. The motor slowly lowers and raises it and it sways a little."))), Lit(ref _sh[41], _ln[41], ((V)("halo14")), V.Null, ((V)("Aurora colours")), ((V)("Two floating rings on fine wires with aurora colours flowing round them, soft aurora curtains rising to the ceiling and a pulse ring that ripples out when it hears voices.")))), ref _ic336[162]);
edit13_50 = GetC(RD_8, "edit", ref _ic336[163]);
SetC(RD_8, "edit", Fn((V _arrowThis1160, int _argc1153, V rows_1159, V _a1156, V _a1157, V _a1158, V[] _rest1154) => {
MC[] _mc1170 = _mc;
return InvokeC(Call(edit13_50, V.Undef, rows_1159), "map", ref _mc1170[182], Fn((V _arrowThis1168, int _argc1161, V r_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
IC[] _ic1169 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET14", ref _ic1169[166]), GetC(r_1167, "id", ref _ic1169[167]))) ? Object_assign(NewObj(0).V, r_1167, GetK(GetC(RD_8, "SET14", ref _ic1169[164]), GetC(r_1167, "id", ref _ic1169[165]))) : r_1167);
}, 1, "", true));
}, 1, "", true), ref _ic336[168]);
SetC(RD_8, "H14", Lit(ref _sh[43], _ln[43], mk_31, FRM_30, CEIL14_42), ref _ic336[169]);
SetC(RD_8, "PLUS14", ((V)(1D)), ref _ic336[170]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
