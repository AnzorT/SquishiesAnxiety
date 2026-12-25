// house4-cat4.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_cat4_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(154);
_mc = NewMC(58);
_sh = new Shape[230];
_ln = new string[][] {
new string[] { "emit", "noOut" },
new string[] { "y", "r", "c" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "x", "z" },
new string[] { "r", "mat" },
new string[] { "sy", "k", "n" },
new string[] { "w", "d", "flat", "noBlock", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "rg", "mat" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "sy", "k", "n" },
new string[] { "r", "soft" },
new string[] { "r", "soft" },
new string[] { "r", "soft" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "round", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "round", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "k", "n", "op" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "w", "d", "round", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "rz", "n" },
new string[] { "rz", "n", "mat" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "w", "d", "flat", "noBlock", "act", "use", "build" },
new string[] { "x", "z" },
new string[] { "r", "mat" },
new string[] { "mat" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "sy", "sz" },
new string[] { "k", "n" },
new string[] { "n", "rg" },
new string[] { "w", "d", "round", "build" },
new string[] { "n", "mat" },
new string[] { "n", "rg", "mat" },
new string[] { "n", "rg", "mat" },
new string[] { "n", "op" },
new string[] { "sx" },
new string[] { "r" },
new string[] { "n" },
new string[] { "w", "d", "round", "build" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "w", "d", "build" },
new string[] { "rz", "n", "mat" },
new string[] { "w", "d", "flat", "noBlock", "build" },
new string[] { "n" },
new string[] { "w", "d", "round", "build" },
new string[] { "n" },
new string[] { "n", "rg", "mat" },
new string[] { "n" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "w", "d", "round", "build" },
new string[] { "y", "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "w", "d", "round", "glow", "build" },
new string[] { "y", "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "w", "d", "glow", "build" },
new string[] { "y", "r", "c" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "w", "d", "mount", "elev", "act", "party", "glow", "build" },
new string[] { "y", "r", "c" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "k", "n" },
new string[] { "op" },
new string[] { "w", "d", "round", "act", "party", "glow", "build" },
new string[] { "y", "r", "c" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "w", "d", "mount", "elev", "act", "party", "glow", "build" },
new string[] { "y", "r", "c" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "emit", "noOut" },
new string[] { "w", "d", "act", "party", "glow", "build" },
new string[] { "y", "r", "c" },
new string[] { "yaw" },
new string[] { "yaw" },
new string[] { "yaw" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "sx", "mat" },
new string[] { "op" },
new string[] { "w", "d", "round", "act", "party", "glow", "build" },
new string[] { "y", "r", "c" },
new string[] { "n" },
new string[] { "n", "soft" },
new string[] { "op" },
new string[] { "w", "d", "round", "act", "party", "glow", "build" },
new string[] { "x", "z", "h" },
new string[] { "y", "r", "c" },
new string[] { "r", "emit" },
new string[] { "r", "op" },
new string[] { "w", "d", "act", "party", "seats", "glow", "build" },
new string[] { "hopscotch", "hoop", "goal", "toss", "ringToss", "tether", "sprinkler", "dome", "golf", "pong", "gnome", "birdbath", "flowerBed", "stones", "spinner", "urn", "tiki", "solar", "ledWall", "laser", "infinity", "ledArch", "spot", "crystal", "gcube" },
new string[] { "W", "H", "z", "elev" },
new string[] { "W", "H", "z", "elev" },
new string[] { "W", "H", "z", "elev" },
new string[] { "W", "H", "z", "elev" },
new string[] { "W", "H", "z", "elev" },
new string[] { "W", "H", "z", "elev" },
new string[] { "card", "chalk", "marq", "neon", "led", "royal" },
new string[] { "ff", "col", "sh", "rot", "cw" },
new string[] { "ff", "col", "sh", "rot", "cw" },
new string[] { "ff", "col", "sh", "rot", "cw" },
new string[] { "ff", "col", "sh", "rot", "cw" },
new string[] { "ff", "col", "sh", "rot", "cw", "ls" },
new string[] { "ff", "col", "sh", "rot", "cw" },
new string[] { "card", "chalk", "marq", "neon", "led", "royal" },
new string[] { "y", "z", "w", "h" },
new string[] { "y", "r", "c" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "r", "op", "mat" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "soft" },
new string[] { "k", "n" },
new string[] { "w", "d", "mount", "elev", "sign", "face", "txt", "glow", "build" },
new string[] { "st" },
new string[] { "st" },
new string[] { "st" },
new string[] { "st" },
new string[] { "st" },
new string[] { "st" },
new string[] { "hopscotch", "sprinkler", "hoop", "gnome", "goal", "stones", "ringToss", "toss", "birdbath", "flowerBed", "tether", "pong", "tiki", "dome", "solar", "golf", "spinner", "urn", "sign", "ledWall", "laser", "gcube", "spot", "infinity", "ledArch", "crystal" },
new string[] { "k" },
new string[] { "n", "cat", "price", "cols", "lv", "band", "arch", "room", "start", "id" },
new string[] { "id", "n", "room", "lv", "band", "arch", "price", "start", "hidden", "surf" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "k" },
new string[] { "l_halo", "l_laser", "l_truss", "l_crys", "yl_fairy", "yl_festoon", "yl_lantern", "yl_torch" },
new string[] { "id", "n", "room", "lv", "band", "arch", "price", "start", "hidden", "surf" },
new string[] { "x", "z" },
new string[] { "x", "z", "h" },
new string[] { "tbToaster", "tbTeapot", "tbJar", "tbCake", "tbFruit", "tbMixer", "tbCup", "tbPerfume", "tbSoap", "tbDuck", "tbBooks", "tbClock", "tbRadio", "tbGlobe", "tbSnow", "tbTrophy", "tbCandles", "tbBox", "tbVase", "miniTV", "handheld" },
new string[] { "bookcase", "wallTV", "aquaCol", "handheld", "dj", "projector", "arcade", "stage", "tv", "pit", "poster" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" }
};
Call(Named(boot_61 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc896 = _mc;
IC[] _ic56 = _ic;
V X_8 = default;
V K_9 = default;
V solid_10 = default;
V box_11 = default;
V cyl_12 = default;
V ball_13 = default;
V slab_14 = default;
V slabX_15 = default;
V arcW_16 = default;
V disc_17 = default;
V prism_18 = default;
V prismZ_19 = default;
V legs4_20 = default;
V shade_21 = default;
V mix_22 = default;
V NE_23 = default;
double PI_24 = 0;
V GOLD_25 = default;
V CH_26 = default;
V CR_27 = default;
V WH_28 = default;
V DK_29 = default;
V INK_30 = default;
V LEAF_31 = default;
V BARK_32 = default;
V em_33 = default;
V neon_34 = default;
V ring_35 = default;
V flame_36 = default;
V A4_37 = default;
V SIGNS_38 = default;
V L_39 = default;
V Dn_40 = default;
V Y_41 = default;
V NEW_42 = default;
V WT_43 = default;
V BK_44 = default;
V rescale_45 = default;
V ramp_46 = default;
V TBF_47 = default;
V topBase_48 = default;
V ELEC_49 = default;
V FLOORA_50 = default;
V GAMES_51 = default;
V GARDEN_52 = default;
V YGLOW_53 = default;
V IN_54 = default;
V OUT_55 = default;
if (_self1.IsNullish) _self1 = GlobalV;
X_8 = GetC(GV("window", ref _ic56[0]), "House3D", ref _ic56[1]);
if (!(Truthy(((((X_8 is var _t57 && !Truthy(_t57) ? _t57 : GetC(X_8, "EXT", ref _ic56[2])) is var _t58 && !Truthy(_t58) ? _t58 : GetC(X_8, "shell", ref _ic56[3])) is var _t59 && !Truthy(_t59) ? _t59 : GetC(X_8, "SPEC", ref _ic56[4])) is var _t60 && !Truthy(_t60) ? _t60 : GetC(X_8, "ITEMS", ref _ic56[5]))))) {
Call(GV("setTimeout", ref _ic56[6]), V.Undef, boot_61.v, ((V)(20D)));
return default;
}
if (Truthy(GetC(X_8, "EXT2", ref _ic56[7]))) {
return default;
}
K_9 = GetC(X_8, "K", ref _ic56[8]);
{ V _t62 = K_9;
if (_t62.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t62));
{ V _t63 = Get(_t62, "solid");
solid_10 = _t63; }
{ V _t64 = Get(_t62, "box");
box_11 = _t64; }
{ V _t65 = Get(_t62, "cyl");
cyl_12 = _t65; }
{ V _t66 = Get(_t62, "ball");
ball_13 = _t66; }
{ V _t67 = Get(_t62, "slab");
slab_14 = _t67; }
{ V _t68 = Get(_t62, "slabX");
slabX_15 = _t68; }
{ V _t69 = Get(_t62, "arcW");
arcW_16 = _t69; }
{ V _t70 = Get(_t62, "disc");
disc_17 = _t70; }
{ V _t71 = Get(_t62, "prism");
prism_18 = _t71; }
{ V _t72 = Get(_t62, "prismZ");
prismZ_19 = _t72; }
{ V _t73 = Get(_t62, "legs4");
legs4_20 = _t73; }
{ V _t74 = Get(_t62, "shade");
shade_21 = _t74; }
{ V _t75 = Get(_t62, "mix");
mix_22 = _t75; } }
NE_23 = GetC(K_9, "NEON", ref _ic56[9]);
PI_24 = System.Math.PI;
GOLD_25 = ((V)("#e2b14a"));
CH_26 = ((V)("#d5dde2"));
CR_27 = ((V)("#fffaf1"));
WH_28 = ((V)("#ffffff"));
DK_29 = ((V)("#36373c"));
INK_30 = ((V)("#3a2a20"));
LEAF_31 = ((V)("#5fa84a"));
BARK_32 = ((V)("#8a5a34"));
em_33 = Fn((V _arrowThis83, int _argc76, V o_82, V _a79, V _a80, V _a81, V[] _rest77) => {
return Object_assign(Lit(ref _sh[0], _ln[0], ((V)(1D)), ((V)(1D))), (o_82 is var _t84 && Truthy(_t84) ? _t84 : NewObj(0).V));
}, 1, "", true);
neon_34 = Lit(ref _sh[1], _ln[1], ((V)(60D)), ((V)(90D)), ((V)("url(#gNeon)")));
ring_35 = Fn((V _arrowThis99, int _argc85, V x_91, V y_92, V z_93, V r_94, V[] _rest86) => {
V t_95 = default;
V h_96 = default;
V col_97 = default;
V o_98 = default;
t_95 = (_argc85 > 4 ? _rest86[0] : V.Undef);
h_96 = (_argc85 > 5 ? _rest86[1] : V.Undef);
col_97 = (_argc85 > 6 ? _rest86[2] : V.Undef);
o_98 = (_argc85 > 7 ? _rest86[3] : V.Undef);
return Call(arcW_16, V.Undef, x_91, y_92, z_93, r_94, r_94, t_95, h_96, ((V)(0D)), ((V)((PI_24 * 2D))), col_97, Object_assign(Lit(ref _sh[2], _ln[2], ((V)(14D))), (o_98 is var _t100 && Truthy(_t100) ? _t100 : NewObj(0).V)));
}, 8, "", true);
flame_36 = FnTup((V _arrowThis111, int _argc101, V x_107, V y_108, V z_109, V s_110, V[] _rest102) => {
return new Tup(Call(ball_13, V.Undef, x_107, y_108, z_109, ((V)((5D * ToNum(s_110)))), ((V)("#ff9d2a")), Call(em_33, V.Undef, Lit(ref _sh[3], _ln[3], ((V)(1.7)), ((V)(4D)), ((V)(10D))))), Call(ball_13, V.Undef, x_107, Add(y_108, ((V)((2D * ToNum(s_110))))), Add(z_109, ((V)(1D))), ((V)((2.8 * ToNum(s_110)))), ((V)("#ffe9a0")), Call(em_33, V.Undef, Lit(ref _sh[4], _ln[4], ((V)(1.6)), ((V)(3D)), ((V)(8D))))));
}, 4, "", true);
A4_37 = Lit(ref _sh[155], _ln[155], Fn((V _arrowThis119, int _argc112, V S_118, V _a115, V _a116, V _a117, V[] _rest113) => {
return Lit(ref _sh[8], _ln[8], ((V)(74D)), ((V)(196D)), ((V)(1D)), ((V)(1D)), ((V)("play")), Lit(ref _sh[5], _ln[5], ((V)(0D)), ((V)(0D))), Fn((V _arrowThis127, int _argc120, V P_126, V _a123, V _a124, V _a125, V[] _rest121) => {
MC[] _mc150 = _mc;
IC[] _ic130 = _ic;
V cs_128 = default;
V o_129 = default;
cs_128 = (SEqS(GetC(S_118, "k", ref _ic130[10]), "candy") ? NE_23 : Arr(((V)("#fffaf1")), ((V)("#ffd66b")), ((V)("#9fd8ff")), ((V)("#ffb3a0")), ((V)("#b8f0a0")), ((V)("#fffaf1"))));
o_129 = Arr();
InvokeC(Arr(Arr(((V)(0D))), Arr(((V)(0D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(0D))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(0D))), Arr(((V)((-1D))), ((V)(1D)))), "forEach", ref _mc150[2], Fn((V _arrowThis139, int _argc131, V r_137, V i_138, V _a135, V _a136, V[] _rest132) => {
MC[] _mc149 = _mc;
return InvokeC(r_137, "forEach", ref _mc149[1], Fn((V _arrowThis147, int _argc140, V c_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc148 = _mc;
return PushC(o_129, ref _mc148[0], Call(box_11, V.Undef, ((V)((ToNum(c_146) * 17D))), ((V)(0D)), ((V)((84D - (ToNum(i_138) * 28D)))), ((V)(32D)), ((V)(0.8)), ((V)(26D)), GetIdx(cs_128, (ToNum(Add(Add(((V)((ToNum(i_138) * 2D))), c_146), ((V)(7D)))) % 6D)), Lit(ref _sh[6], _ln[6], ((V)(3D)), ((V)("paint")))));
}, 1, "", true));
}, 2, "", true));
PushC(o_129, ref _mc150[3], Call(ball_13, V.Undef, ((V)(10D)), ((V)(0.8)), ((V)(66D)), ((V)(4.5)), (SEqS(GetC(S_118, "k", ref _ic130[11]), "royal") ? GOLD_25 : ((V)("#e2554a"))), Lit(ref _sh[7], _ln[7], ((V)(0.4)), ((V)(3D)), ((V)(8D)))));
return o_129;
return default;
}, 1, "build", true));
}, 1, "hopscotch", true), Fn((V _arrowThis158, int _argc151, V S_157, V _a154, V _a155, V _a156, V[] _rest152) => {
return Lit(ref _sh[18], _ln[18], ((V)(72D)), ((V)(60D)), ((V)("play")), Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(92D))), Fn((V _arrowThis166, int _argc159, V P_165, V _a162, V _a163, V _a164, V[] _rest160) => {
MC[] _mc183 = _mc;
IC[] _ic172 = _ic;
V k_167 = default;
V pole_168 = default;
V bd_169 = default;
V rim_170 = default;
V o_171 = default;
k_167 = GetC(S_157, "k", ref _ic172[12]);
pole_168 = (SEqS(k_167, "royal") ? GOLD_25 : (SEqS(k_167, "candy") ? WH_28 : (SEqS(k_167, "junk") ? ((V)("#8a8f94")) : DK_29)));
bd_169 = (SEqS(k_167, "junk") ? ((V)("#c9a46a")) : (SEqS(k_167, "royal") ? ((V)("#7a1e2c")) : WH_28));
rim_170 = (SEqS(k_167, "royal") ? GOLD_25 : ((V)("#ff7a2a")));
o_171 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-16D))), ((V)(46D)), ((V)(8D)), ((V)(34D)), (SEqS(k_167, "junk") ? ((V)("#6b6f74")) : Call(shade_21, V.Undef, pole_168, ((V)(0.85)))), Lit(ref _sh[10], _ln[10], ((V)(4D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)((-16D))), ((V)(3.2)), ((V)(150D)), pole_168, Lit(ref _sh[11], _ln[11], ((V)(8D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(150D)), ((V)((-12D))), ((V)(4D)), ((V)(4D)), ((V)(12D)), pole_168), Call(slab_14, V.Undef, ((V)(0D)), ((V)(128D)), ((V)((-5D))), ((V)(66D)), ((V)(46D)), ((V)(3D)), bd_169, Lit(ref _sh[12], _ln[12], ((V)(3D)))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(136D)), ((V)((-3.2))), ((V)(28D)), ((V)(22D)), ((V)(0.6)), (SEqS(k_167, "royal") ? GOLD_25 : ((V)("#e2554a"))), Lit(ref _sh[13], _ln[13], ((V)(1D)))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(138D)), ((V)((-2.8))), ((V)(23D)), ((V)(17D)), ((V)(0.6)), bd_169, Lit(ref _sh[14], _ln[14], ((V)(1D)))), Call(ring_35, V.Undef, ((V)(0D)), ((V)(132D)), ((V)(9D)), ((V)(11D)), ((V)(1.6)), ((V)(1.8)), rim_170), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(116D)), ((V)(9D)), ((V)(9.5)), ((V)(16D)), ((V)("#f4f1ea")), Lit(ref _sh[15], _ln[15], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.65))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D)))), ((V)("fab")))));
if (SEqS(k_167, "candy")) {
InvokeC(Arr(((V)(30D)), ((V)(60D)), ((V)(90D)), ((V)(120D))), "forEach", ref _mc183[5], Fn((V _arrowThis181, int _argc173, V y_179, V i_180, V _a177, V _a178, V[] _rest174) => {
MC[] _mc182 = _mc;
return PushC(o_171, ref _mc182[4], Call(cyl_12, V.Undef, ((V)(0D)), Add(((V)(8D)), y_179), ((V)((-16D))), ((V)(3.5)), ((V)(7D)), GetK(NE_23, i_180), Lit(ref _sh[16], _ln[16], ((V)(8D)))));
}, 2, "", true));
}
PushC(o_171, ref _mc183[6], Call(ball_13, V.Undef, ((V)(30D)), ((V)(0D)), ((V)(36D)), ((V)(10D)), ((V)("#ff8a3a")), Lit(ref _sh[17], _ln[17], ((V)(5D)), ((V)(12D)))));
return o_171;
return default;
}, 1, "build", true));
}, 1, "hoop", true), Fn((V _arrowThis191, int _argc184, V S_190, V _a187, V _a188, V _a189, V[] _rest185) => {
return Lit(ref _sh[29], _ln[29], ((V)(156D)), ((V)(62D)), ((V)("play")), Lit(ref _sh[19], _ln[19], ((V)(0D)), ((V)(74D))), Fn((V _arrowThis199, int _argc192, V P_198, V _a195, V _a196, V _a197, V[] _rest193) => {
IC[] _ic203 = _ic;
V k_200 = default;
V f_201 = default;
V net_202 = default;
k_200 = GetC(S_190, "k", ref _ic203[13]);
f_201 = (SEqS(k_200, "royal") ? GOLD_25 : WH_28);
net_202 = ((V)((SEqS(k_200, "candy") ? "#fff0fa" : "#e6ecef")));
return Arr(Call(cyl_12, V.Undef, ((V)((-72D))), ((V)(0D)), ((V)(24D)), ((V)(2.8)), ((V)(70D)), f_201, Lit(ref _sh[20], _ln[20], ((V)(8D)))), Call(cyl_12, V.Undef, ((V)(72D)), ((V)(0D)), ((V)(24D)), ((V)(2.8)), ((V)(70D)), f_201, Lit(ref _sh[21], _ln[21], ((V)(8D)))), Call(slabX_15, V.Undef, ((V)(0D)), ((V)(67D)), ((V)(24D)), ((V)(150D)), ((V)(5.4)), ((V)(5.4)), f_201, Lit(ref _sh[22], _ln[22], ((V)(2D)))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-24D))), ((V)(144D)), ((V)(44D)), ((V)(1.2)), net_202, Lit(ref _sh[23], _ln[23], ((V)(2D)), ((V)("fab")))), Call(prism_18, V.Undef, ((V)((-73D))), ((V)((-71D))), Arr(Arr(((V)(24D)), ((V)(0D))), Arr(((V)(24D)), ((V)(68D))), Arr(((V)((-24D))), ((V)(44D))), Arr(((V)((-24D))), ((V)(0D)))), net_202, Lit(ref _sh[24], _ln[24], ((V)("fab")))), Call(prism_18, V.Undef, ((V)(71D)), ((V)(73D)), Arr(Arr(((V)(24D)), ((V)(0D))), Arr(((V)(24D)), ((V)(68D))), Arr(((V)((-24D))), ((V)(44D))), Arr(((V)((-24D))), ((V)(0D)))), net_202, Lit(ref _sh[25], _ln[25], ((V)("fab")))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-24D))), ((V)(150D)), ((V)(3D)), ((V)(4D)), f_201, Lit(ref _sh[26], _ln[26], ((V)(1D)))), Call(ball_13, V.Undef, ((V)(38D)), ((V)(0D)), ((V)(48D)), ((V)(9D)), WH_28, Lit(ref _sh[27], _ln[27], ((V)(5D)), ((V)(12D)))), Call(ball_13, V.Undef, ((V)(36D)), ((V)(12D)), ((V)(54D)), ((V)(2.6)), DK_29, Lit(ref _sh[28], _ln[28], ((V)(0.5)), ((V)(3D)), ((V)(6D)))));
return default;
}, 1, "build", true));
}, 1, "goal", true), Fn((V _arrowThis211, int _argc204, V S_210, V _a207, V _a208, V _a209, V[] _rest205) => {
return Lit(ref _sh[35], _ln[35], ((V)(74D)), ((V)(116D)), ((V)("play")), Lit(ref _sh[30], _ln[30], ((V)(0D)), ((V)(84D))), Fn((V _arrowThis219, int _argc212, V P_218, V _a215, V _a216, V _a217, V[] _rest213) => {
IC[] _ic223 = _ic;
V k_220 = default;
V wd_221 = default;
V st_222 = default;
k_220 = GetC(S_210, "k", ref _ic223[14]);
wd_221 = (SEqS(k_220, "candy") ? GetC(P_218, "a", ref _ic223[15]) : (SEqS(k_220, "royal") ? ((V)("#7a1e2c")) : GetC(P_218, "w", ref _ic223[16])));
st_222 = (SEqS(k_220, "royal") ? GOLD_25 : GetC(P_218, "b", ref _ic223[17]));
return Arr(Call(prism_18, V.Undef, ((V)((-32D))), ((V)(32D)), Arr(Arr(((V)(52D)), ((V)(0D))), Arr(((V)(52D)), ((V)(5D))), Arr(((V)((-52D))), ((V)(26D))), Arr(((V)((-52D))), ((V)(0D)))), wd_221), Call(prism_18, V.Undef, ((V)((-7D))), ((V)(7D)), Arr(Arr(((V)(52.4)), ((V)(5.2))), Arr(((V)((-52.4))), ((V)(26.2))), Arr(((V)((-52.4))), ((V)(27D))), Arr(((V)(52.4)), ((V)(6D)))), st_222), Call(ball_13, V.Undef, ((V)(0D)), ((V)(21.6)), ((V)((-30D))), ((V)(7.5)), ((V)("#2a1c14")), Lit(ref _sh[31], _ln[31], ((V)(0.18)), ((V)(3D)), ((V)(12D)))), Call(box_11, V.Undef, ((V)((-14D))), ((V)(0D)), ((V)(66D)), ((V)(13D)), ((V)(4D)), ((V)(13D)), GetC(P_218, "b", ref _ic223[18]), Lit(ref _sh[32], _ln[32], ((V)(4D)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(14D)), ((V)(0D)), ((V)(72D)), ((V)(13D)), ((V)(4D)), ((V)(13D)), ((V)("#e2554a")), Lit(ref _sh[33], _ln[33], ((V)(4D)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(6D)), ((V)(13D)), ((V)(12D)), ((V)(13D)), ((V)(4D)), ((V)(13D)), GetC(P_218, "b", ref _ic223[19]), Lit(ref _sh[34], _ln[34], ((V)(4D)), ((V)(1D)))));
return default;
}, 1, "build", true));
}, 1, "toss", true), Fn((V _arrowThis231, int _argc224, V S_230, V _a227, V _a228, V _a229, V[] _rest225) => {
return Lit(ref _sh[39], _ln[39], ((V)(64D)), ((V)(64D)), ((V)(1D)), ((V)("play")), Lit(ref _sh[36], _ln[36], ((V)(0D)), ((V)(74D))), Fn((V _arrowThis239, int _argc232, V P_238, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc249 = _mc;
IC[] _ic240 = _ic;
return new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)(5D)), (SEqS(GetC(S_230, "k", ref _ic240[21]), "royal") ? GOLD_25 : GetC(P_238, "w", ref _ic240[20])), Lit(ref _sh[37], _ln[37], ((V)(16D))))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(3D)), ((V)(46D)), GetC(P_238, "a", ref _ic240[22]), Lit(ref _sh[38], _ln[38], ((V)(8D))))).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(4.4)), GetC(P_238, "b", ref _ic240[23]))).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc249[7], Fn((V _arrowThis248, int _argc241, V i_247, V _a244, V _a245, V _a246, V[] _rest242) => {
return Call(ring_35, V.Undef, ((V)(0D)), ((V)((5.4 + (ToNum(i_247) * 3D)))), ((V)(0D)), ((V)((12D - (ToNum(i_247) * 1.3)))), ((V)(3D)), ((V)(2.6)), GetIdx(NE_23, (ToNum(i_247) * 2D)));
}, 1, "", true))).Add(Call(ring_35, V.Undef, ((V)(30D)), ((V)(0D)), ((V)(30D)), ((V)(11D)), ((V)(3D)), ((V)(2.6)), GetI(NE_23, 3))).V;
}, 1, "build", true));
}, 1, "ringToss", true), Fn((V _arrowThis257, int _argc250, V S_256, V _a253, V _a254, V _a255, V[] _rest251) => {
return Lit(ref _sh[43], _ln[43], ((V)(90D)), ((V)(90D)), ((V)(1D)), ((V)("play")), Lit(ref _sh[40], _ln[40], ((V)(46D)), ((V)(46D))), Fn((V _arrowThis265, int _argc258, V P_264, V _a261, V _a262, V _a263, V[] _rest259) => {
IC[] _ic268 = _ic;
V k_266 = default;
V pole_267 = default;
k_266 = GetC(S_256, "k", ref _ic268[24]);
pole_267 = (SEqS(k_266, "royal") ? GOLD_25 : ((V)("#c9d3d8")));
return Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(6D)), ((V)((SEqS(k_266, "royal") ? "#f4f1ea" : "#8a8f94"))), Lit(ref _sh[41], _ln[41], ((V)(14D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(2.4)), ((V)(146D)), pole_267, Lit(ref _sh[42], _ln[42], ((V)(8D)))), Call(ball_13, V.Undef, ((V)(0D)), ((V)(150D)), ((V)(0D)), ((V)(3D)), pole_267), Call(prismZ_19, V.Undef, ((V)((-0.5))), ((V)(0.5)), Arr(Arr(((V)((-0.5))), ((V)(148D))), Arr(((V)(0.5)), ((V)(148D))), Arr(((V)(27D)), ((V)(100D))), Arr(((V)(25.8)), ((V)(100D)))), CR_27), Call(ball_13, V.Undef, ((V)(26D)), ((V)(82D)), ((V)(0D)), ((V)(12D)), (SEqS(k_266, "royal") ? ((V)("#7a1e2c")) : GetC(P_264, "b", ref _ic268[25]))));
return default;
}, 1, "build", true));
}, 1, "tether", true), Fn((V _arrowThis276, int _argc269, V S_275, V _a272, V _a273, V _a274, V[] _rest270) => {
return Lit(ref _sh[49], _ln[49], ((V)(64D)), ((V)(40D)), ((V)("play")), Lit(ref _sh[44], _ln[44], ((V)(0D)), ((V)(54D))), Fn((V _arrowThis284, int _argc277, V P_283, V _a280, V _a281, V _a282, V[] _rest278) => {
MC[] _mc290 = _mc;
IC[] _ic286 = _ic;
V o_285 = default;
o_285 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(5D)), ((V)(18D)), (SEqS(GetC(S_275, "k", ref _ic286[26]), "mod") ? DK_29 : ((V)("#5cb85c"))), Lit(ref _sh[45], _ln[45], ((V)(4D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(2D)), ((V)(8D)), CH_26, Lit(ref _sh[46], _ln[46], ((V)(6D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(13D)), ((V)(0D)), ((V)(46D)), ((V)(3D)), ((V)(4D)), CH_26, Lit(ref _sh[47], _ln[47], ((V)(1.5)))));
{
double i_287 = 0;
i_287 = 0D;
while (true) {
if (!((i_287 <= 12D))) break;
double a_289 = 0;
a_289 = ((PI_24 * i_287) / 12D);
PushC(o_285, ref _mc290[8], Call(ball_13, V.Undef, ((V)(((-48D) * FdLibm.Cos(a_289)))), ((V)((14D + (44D * FdLibm.Sin(a_289))))), ((V)(0D)), ((V)(2.3)), ((V)((NumTruthy((i_287 % 3D)) ? "#bfe9ff" : "#ffffff"))), Call(em_33, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(3D)), ((V)(8D)), ((V)(0.75))))));
i_287++;
}
}
return o_285;
return default;
}, 1, "build", true));
}, 1, "sprinkler", true), Fn((V _arrowThis298, int _argc291, V S_297, V _a294, V _a295, V _a296, V[] _rest292) => {
return Lit(ref _sh[53], _ln[53], ((V)(144D)), ((V)(144D)), ((V)(1D)), ((V)("play")), Lit(ref _sh[50], _ln[50], ((V)(0D)), ((V)(96D))), Fn((V _arrowThis306, int _argc299, V P_305, V _a302, V _a303, V _a304, V[] _rest300) => {
MC[] _mc311 = _mc;
IC[] _ic310 = _ic;
V k_307 = default;
V cs_308 = default;
V o_309 = default;
k_307 = GetC(S_297, "k", ref _ic310[27]);
cs_308 = (SEqS(k_307, "candy") ? NE_23 : (SEqS(k_307, "royal") ? Arr(GOLD_25, ((V)("#f4f1ea")), GOLD_25) : Arr(GetC(P_305, "a", ref _ic310[28]), GetC(P_305, "b", ref _ic310[29]), ((V)("#e2554a")))));
o_309 = Arr();
InvokeC(o_309, "push", ref _mc311[9], Call(solid_10, V.Undef, Lit(ref _sh[51], _ln[51], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)(0D))), ((V)(66D)), ((V)(66D)), ((V)(3.2)), ((V)(0D)), ((V)(PI_24)), ((V)(14D)), Arr(Arr(((V)((-1.6))), ((V)(0D))), Arr(((V)(1.6)), ((V)(0D)))), GetI(cs_308, 0))), Call(solid_10, V.Undef, Lit(ref _sh[52], _ln[52], ((V)("x")), ((V)("arc")), Arr(((V)(0D)), ((V)(0D))), ((V)(66D)), ((V)(66D)), ((V)(3.2)), ((V)(0D)), ((V)(PI_24)), ((V)(14D)), Arr(Arr(((V)((-1.6))), ((V)(0D))), Arr(((V)(1.6)), ((V)(0D)))), GetI(cs_308, 1))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(66D))), Arr(((V)(22D)), ((V)(62D))), Arr(((V)(42D)), ((V)(50D))), Arr(((V)(56D)), ((V)(34D)))), "forEach", ref _mc311[11], Fn((V _arrowThis324, int _argc312, V _a314, V i_318, V _a316, V _a317, V[] _rest313) => {
MC[] _mc325 = _mc;
V y_321 = default;
V r_323 = default;
{ V _t319 = ListOf(_a314);
{ V _t320 = GetIdx(_t319, 0D);
y_321 = _t320; }
{ V _t322 = GetIdx(_t319, 1D);
r_323 = _t322; }
}
return PushC(o_309, ref _mc325[10], Call(ring_35, V.Undef, ((V)(0D)), y_321, ((V)(0D)), r_323, ((V)(3D)), ((V)(3D)), GetIdx(cs_308, (ToNum(Add(i_318, ((V)(2D)))) % ToNum(GetLen(cs_308))))));
}, 2, "", true));
PushC(o_309, ref _mc311[12], Call(ball_13, V.Undef, ((V)(0D)), ((V)(64D)), ((V)(0D)), ((V)(4D)), GetI(cs_308, 0)));
return o_309;
return default;
}, 1, "build", true));
}, 1, "dome", true), Fn((V _arrowThis333, int _argc326, V S_332, V _a329, V _a330, V _a331, V[] _rest327) => {
return Lit(ref _sh[61], _ln[61], ((V)(164D)), ((V)(94D)), ((V)(1D)), ((V)(1D)), ((V)("play")), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0D))), Fn((V _arrowThis341, int _argc334, V P_340, V _a337, V _a338, V _a339, V[] _rest335) => {
MC[] _mc360 = _mc;
IC[] _ic345 = _ic;
V k_342 = default;
V g_343 = default;
V o_344 = default;
k_342 = GetC(S_332, "k", ref _ic345[30]);
g_343 = ((V)((SEqS(k_342, "candy") ? "#9fe0c4" : "#5cb85c")));
o_344 = Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(80D)), ((V)(1.6)), Call(shade_21, V.Undef, g_343, ((V)(0.85))), Lit(ref _sh[55], _ln[55], ((V)(46D)), ((V)(24D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(1.6)), ((V)(0D)), ((V)(75D)), ((V)(0.4)), g_343, Lit(ref _sh[56], _ln[56], ((V)(42D)), ((V)(22D)), ((V)("fab")))), Call(ball_13, V.Undef, ((V)(42D)), ((V)(1.4)), ((V)((-10D))), ((V)(4.4)), ((V)("#20160e")), Lit(ref _sh[57], _ln[57], ((V)(0.15)), ((V)(3D)), ((V)(10D)))), Call(cyl_12, V.Undef, ((V)(42D)), ((V)(1.6)), ((V)((-10D))), ((V)(0.8)), ((V)(42D)), WH_28, Lit(ref _sh[58], _ln[58], ((V)(4D)))), Call(prismZ_19, V.Undef, ((V)((-0.4))), ((V)(0.4)), Arr(Arr(((V)(42.8)), ((V)(44D))), Arr(((V)(60D)), ((V)(37D))), Arr(((V)(42.8)), ((V)(30D)))), (SEqS(k_342, "royal") ? GOLD_25 : ((V)("#e2554a")))), Call(ball_13, V.Undef, ((V)((-34D))), ((V)(2D)), ((V)(16D)), ((V)(3D)), WH_28, Lit(ref _sh[59], _ln[59], ((V)(3D)), ((V)(8D)))));
if (SEqS(k_342, "candy")) {
InvokeC(Arr(Arr(((V)((-6D))), ((V)((-16D)))), Arr(((V)(16D)), ((V)(18D)))), "forEach", ref _mc360[14], Fn((V _arrowThis358, int _argc346, V _a348, V i_352, V _a350, V _a351, V[] _rest347) => {
MC[] _mc359 = _mc;
V x_355 = default;
V z_357 = default;
{ V _t353 = ListOf(_a348);
{ V _t354 = GetIdx(_t353, 0D);
x_355 = _t354; }
{ V _t356 = GetIdx(_t353, 1D);
z_357 = _t356; }
}
return InvokeC(o_344, "push", ref _mc359[13], Call(cyl_12, V.Undef, x_355, ((V)(2D)), z_357, ((V)(1D)), ((V)(14D)), WH_28, Lit(ref _sh[60], _ln[60], ((V)(4D)))), Call(disc_17, V.Undef, x_355, ((V)(18D)), z_357, ((V)(8D)), ((V)(2D)), GetIdx(NE_23, (ToNum(i_352) * 2D))));
}, 2, "", true));
}
return o_344;
return default;
}, 1, "build", true));
}, 1, "golf", true), Fn((V _arrowThis368, int _argc361, V S_367, V _a364, V _a365, V _a366, V[] _rest362) => {
return Lit(ref _sh[67], _ln[67], ((V)(152D)), ((V)(86D)), ((V)("play")), Lit(ref _sh[62], _ln[62], ((V)(0D)), ((V)(74D))), Fn((V _arrowThis376, int _argc369, V P_375, V _a372, V _a373, V _a374, V[] _rest370) => {
IC[] _ic379 = _ic;
V k_377 = default;
V top_378 = default;
k_377 = GetC(S_367, "k", ref _ic379[31]);
top_378 = (SEqS(k_377, "candy") ? GetC(P_375, "a", ref _ic379[32]) : ((V)((SEqS(k_377, "royal") ? "#2f6a4a" : "#2f6f8a"))));
return new ArrBuilder().Spread(Call(legs4_20, V.Undef, ((V)(64D)), ((V)(34D)), ((V)(36D)), (SEqS(k_377, "royal") ? GOLD_25 : DK_29), ((V)(2.6)))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(0D)), ((V)(152D)), ((V)(4D)), ((V)(86D)), top_378, Lit(ref _sh[63], _ln[63], ((V)(2D)), ((V)("paint"))))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(41.6)), ((V)(152D)), ((V)(0.4)), ((V)(1.4)), WH_28)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-41.6))), ((V)(152D)), ((V)(0.4)), ((V)(1.4)), WH_28)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(152D)), ((V)(0.4)), ((V)(1D)), WH_28)).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(2D)), ((V)(10D)), ((V)(90D)), ((V)("#f4f1ea")), Lit(ref _sh[64], _ln[64], ((V)("fab"))))).Add(Call(cyl_12, V.Undef, ((V)((-52D))), ((V)(40D)), ((V)(20D)), ((V)(8D)), ((V)(1.2)), ((V)("#e2554a")), Lit(ref _sh[65], _ln[65], ((V)(12D))))).Add(Call(box_11, V.Undef, ((V)((-52D))), ((V)(40.4)), ((V)(30D)), ((V)(3D)), ((V)(1D)), ((V)(9D)), ((V)("#a86b36")))).Add(Call(ball_13, V.Undef, ((V)(22D)), ((V)(40D)), ((V)((-12D))), ((V)(2.6)), ((V)("#ff9d4a")), Lit(ref _sh[66], _ln[66], ((V)(3D)), ((V)(8D))))).V;
return default;
}, 1, "build", true));
}, 1, "pong", true), Fn((V _arrowThis387, int _argc380, V S_386, V _a383, V _a384, V _a385, V[] _rest381) => {
return Lit(ref _sh[75], _ln[75], ((V)(34D)), ((V)(34D)), ((V)(1D)), Fn((V _arrowThis395, int _argc388, V P_394, V _a391, V _a392, V _a393, V[] _rest389) => {
IC[] _ic399 = _ic;
V k_396 = default;
V hat_397 = default;
V coat_398 = default;
k_396 = GetC(S_386, "k", ref _ic399[33]);
hat_397 = (SEqS(k_396, "royal") ? GOLD_25 : ((V)("#e2554a")));
coat_398 = (SEqS(k_396, "candy") ? GetI(NE_23, 4) : ((V)("#3f7fc4")));
return Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(4D)), ((V)("#8a8f94")), Lit(ref _sh[68], _ln[68], ((V)(12D)))), Call(cyl_12, V.Undef, ((V)((-5D))), ((V)(4D)), ((V)(2D)), ((V)(4D)), ((V)(6D)), ((V)("#5a3a24")), Lit(ref _sh[69], _ln[69], ((V)(8D)))), Call(cyl_12, V.Undef, ((V)(5D)), ((V)(4D)), ((V)(2D)), ((V)(4D)), ((V)(6D)), ((V)("#5a3a24")), Lit(ref _sh[70], _ln[70], ((V)(8D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(9D)), ((V)(0D)), ((V)(11D)), ((V)(18D)), coat_398, Lit(ref _sh[71], _ln[71], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.7)))))), Call(ball_13, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(4D)), ((V)(7.5)), ((V)("#f4f1ea")), Lit(ref _sh[72], _ln[72], ((V)(1.3)), ((V)(0.7)))), Call(ball_13, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(1D)), ((V)(6.5)), ((V)("#f2c7a0"))), Call(ball_13, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(7D)), ((V)(2.6)), ((V)("#e88a7a")), Lit(ref _sh[73], _ln[73], ((V)(3D)), ((V)(8D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(34D)), ((V)(0D)), ((V)(7.4)), ((V)(20D)), hat_397, Lit(ref _sh[74], _ln[74], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.05)))))));
return default;
}, 1, "build", true));
}, 1, "gnome", true), Fn((V _arrowThis407, int _argc400, V S_406, V _a403, V _a404, V _a405, V[] _rest401) => {
return Lit(ref _sh[83], _ln[83], ((V)(60D)), ((V)(60D)), ((V)(1D)), Fn((V _arrowThis415, int _argc408, V P_414, V _a411, V _a412, V _a413, V[] _rest409) => {
IC[] _ic417 = _ic;
V st_416 = default;
st_416 = ((V)((SEqS(GetC(S_406, "k", ref _ic417[34]), "royal") ? "#f4f1ea" : "#c9c3b8")));
return new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(6D)), st_416, Lit(ref _sh[76], _ln[76], ((V)(14D)), ((V)("paint"))))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(6D)), ((V)(40D)), st_416, Lit(ref _sh[77], _ln[77], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(40D)), ((V)(0D)), ((V)(1.2)))), ((V)("paint"))))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(0D)), ((V)(26D)), ((V)(8D)), st_416, Lit(ref _sh[78], _ln[78], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D)))), ((V)("paint"))))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(53D)), ((V)(0D)), ((V)(22D)), ((V)(0.6)), ((V)("#9fd8f2")), Call(em_33, V.Undef, Lit(ref _sh[79], _ln[79], ((V)(18D)), ((V)(0.85)))))).Add(Call(ball_13, V.Undef, ((V)(12D)), ((V)(54D)), ((V)((-6D))), ((V)(5D)), ((V)("#7fa8d8")), Lit(ref _sh[80], _ln[80], ((V)(1.3))))).Add(Call(ball_13, V.Undef, ((V)(17D)), ((V)(59D)), ((V)((-6D))), ((V)(3.4)), ((V)("#7fa8d8")))).Add(Call(box_11, V.Undef, ((V)(21D)), ((V)(60D)), ((V)((-6D))), ((V)(3D)), ((V)(1.4)), ((V)(2D)), ((V)("#ff9d4a")), Lit(ref _sh[81], _ln[81], ((V)(0.5))))).Spread((SEqS(GetC(S_406, "k", ref _ic417[35]), "royal") ? Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(54D)), ((V)(0D)), ((V)(26.4)), ((V)(2D)), GOLD_25, Lit(ref _sh[82], _ln[82], ((V)(18D))))) : Arr())).V;
return default;
}, 1, "build", true));
}, 1, "birdbath", true), Fn((V _arrowThis425, int _argc418, V S_424, V _a421, V _a422, V _a423, V[] _rest419) => {
return Lit(ref _sh[90], _ln[90], ((V)(130D)), ((V)(44D)), Fn((V _arrowThis433, int _argc426, V P_432, V _a429, V _a430, V _a431, V[] _rest427) => {
MC[] _mc444 = _mc;
IC[] _ic437 = _ic;
V k_434 = default;
V ed_435 = default;
V o_436 = default;
k_434 = GetC(S_424, "k", ref _ic437[36]);
ed_435 = (SEqS(k_434, "royal") ? ((V)("#f4f1ea")) : (SEqS(k_434, "candy") ? GetC(P_432, "a", ref _ic437[37]) : ((V)("#a86b36"))));
o_436 = Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(130D)), ((V)(12D)), ((V)(44D)), ed_435, Lit(ref _sh[84], _ln[84], ((V)(3D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(122D)), ((V)(1.6)), ((V)(36D)), ((V)("#5a3a24")), Lit(ref _sh[85], _ln[85], ((V)(2D)), ((V)("paint")))));
{
double i_438 = 0;
i_438 = 0D;
while (true) {
if (!((i_438 < 14D))) break;
double x_440 = 0;
double z_441 = 0;
double h_442 = 0;
V c_443 = default;
x_440 = (((-54D) + ((i_438 % 7D) * 18D)) + ((i_438 > 6D) ? 9D : 0D));
z_441 = ((i_438 > 6D) ? 8D : (-8D));
h_442 = (10D + ((i_438 * 7D) % 9D));
c_443 = (SEqS(k_434, "candy") ? GetIdx(NE_23, (i_438 % 6D)) : GetIdx(Arr(((V)("#e2554a")), ((V)("#ffd23f")), ((V)("#f4f1ea")), ((V)("#c4a0e0")), ((V)("#ff9d4a"))), (i_438 % 5D)));
InvokeC(o_436, "push", ref _mc444[15], Call(cyl_12, V.Undef, ((V)(x_440)), ((V)(13D)), ((V)(z_441)), ((V)(0.9)), ((V)(h_442)), LEAF_31, Lit(ref _sh[86], _ln[86], ((V)(4D)))), Call(ball_13, V.Undef, ((V)((x_440 - 3D))), ((V)((13D + (h_442 * 0.4)))), ((V)(z_441)), ((V)(3.4)), LEAF_31, Lit(ref _sh[87], _ln[87], ((V)(0.5)), ((V)(3D)), ((V)(6D)))), Call(ball_13, V.Undef, ((V)(x_440)), ((V)((13D + h_442))), ((V)(z_441)), ((V)(4.6)), c_443, Lit(ref _sh[88], _ln[88], ((V)(4D)), ((V)(10D)))), Call(ball_13, V.Undef, ((V)(x_440)), ((V)((15D + h_442))), ((V)((z_441 + 3D))), ((V)(1.6)), ((V)("#ffd23f")), Lit(ref _sh[89], _ln[89], ((V)(3D)), ((V)(6D)))));
i_438++;
}
}
return o_436;
return default;
}, 1, "build", true));
}, 1, "flowerBed", true), Fn((V _arrowThis452, int _argc445, V S_451, V _a448, V _a449, V _a450, V[] _rest446) => {
return Lit(ref _sh[92], _ln[92], ((V)(150D)), ((V)(120D)), ((V)(1D)), ((V)(1D)), Fn((V _arrowThis460, int _argc453, V P_459, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc477 = _mc;
return InvokeC(Arr(Arr(((V)((-56D))), ((V)(40D)), ((V)(15D))), Arr(((V)((-22D))), ((V)(18D)), ((V)(13D))), Arr(((V)(12D)), ((V)((-4D))), ((V)(16D))), Arr(((V)(46D)), ((V)((-28D))), ((V)(13D))), Arr(((V)(66D)), ((V)((-50D))), ((V)(11D)))), "map", ref _mc477[16], Fn((V _arrowThis475, int _argc461, V _a463, V i_467, V _a465, V _a466, V[] _rest462) => {
IC[] _ic476 = _ic;
V x_470 = default;
V z_472 = default;
V r_474 = default;
{ V _t468 = ListOf(_a463);
{ V _t469 = GetIdx(_t468, 0D);
x_470 = _t469; }
{ V _t471 = GetIdx(_t468, 1D);
z_472 = _t471; }
{ V _t473 = GetIdx(_t468, 2D);
r_474 = _t473; }
}
return Call(cyl_12, V.Undef, x_470, ((V)(0D)), z_472, r_474, ((V)(2.4)), (SEqS(GetC(S_451, "k", ref _ic476[38]), "royal") ? ((V)((NumTruthy((ToNum(i_467) % 2D)) ? "#f4f1ea" : "#e6dcc8"))) : GetIdx(Arr(((V)("#b9b2a6")), ((V)("#a8a196")), ((V)("#c4beb2"))), (ToNum(i_467) % 3D))), Lit(ref _sh[91], _ln[91], ((V)((ToNum(r_474) * 0.72))), ((V)(14D)), ((V)("paint"))));
}, 2, "", true));
}, 1, "build", true));
}, 1, "stones", true), Fn((V _arrowThis485, int _argc478, V S_484, V _a481, V _a482, V _a483, V[] _rest479) => {
return Lit(ref _sh[94], _ln[94], ((V)(40D)), ((V)(40D)), ((V)(1D)), Fn((V _arrowThis493, int _argc486, V P_492, V _a489, V _a490, V _a491, V[] _rest487) => {
MC[] _mc501 = _mc;
IC[] _ic496 = _ic;
V o_494 = default;
V cs_495 = default;
o_494 = Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(90D)), (SEqS(GetC(S_484, "k", ref _ic496[39]), "royal") ? GOLD_25 : CH_26), Lit(ref _sh[93], _ln[93], ((V)(6D)))));
cs_495 = NE_23;
{
double i_497 = 0;
i_497 = 0D;
while (true) {
if (!((i_497 < 6D))) break;
double a_499 = 0;
double b_500 = 0;
a_499 = (((i_497 / 6D) * PI_24) * 2D);
b_500 = (a_499 + 0.9);
PushC(o_494, ref _mc501[17], Call(prismZ_19, V.Undef, ((V)(5D)), ((V)(6D)), Arr(Arr(((V)(0D)), ((V)(92D))), Arr(((V)((FdLibm.Cos(a_499) * 22D))), ((V)((92D + (FdLibm.Sin(a_499) * 22D))))), Arr(((V)((FdLibm.Cos(b_500) * 14D))), ((V)((92D + (FdLibm.Sin(b_500) * 14D)))))), GetIdx(cs_495, i_497)));
i_497++;
}
}
PushC(o_494, ref _mc501[18], Call(disc_17, V.Undef, ((V)(0D)), ((V)(92D)), ((V)(6D)), ((V)(3D)), ((V)(2D)), WH_28));
return o_494;
return default;
}, 1, "build", true));
}, 1, "spinner", true), Fn((V _arrowThis509, int _argc502, V S_508, V _a505, V _a506, V _a507, V[] _rest503) => {
return Lit(ref _sh[100], _ln[100], ((V)(54D)), ((V)(54D)), ((V)(1D)), Fn((V _arrowThis517, int _argc510, V P_516, V _a513, V _a514, V _a515, V[] _rest511) => {
return Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(6D)), GOLD_25, Lit(ref _sh[95], _ln[95], ((V)(14D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(22D)), ((V)(34D)), ((V)("#f4f1ea")), Lit(ref _sh[96], _ln[96], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(16D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(34D)), ((V)(0D)), ((V)(1.1)))), ((V)("paint")))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(22.6)), ((V)(3D)), GOLD_25, Lit(ref _sh[97], _ln[97], ((V)(16D)))), Call(ball_13, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(24D)), ((V)("#4f9a44")), Lit(ref _sh[98], _ln[98], ((V)("fab")))), Call(ball_13, V.Undef, ((V)((-8D))), ((V)(56D)), ((V)(6D)), ((V)(10D)), ((V)("#6fae50")), Lit(ref _sh[99], _ln[99], ((V)("fab")))));
}, 1, "build", true));
}, 1, "urn", true), Fn((V _arrowThis525, int _argc518, V S_524, V _a521, V _a522, V _a523, V[] _rest519) => {
return Lit(ref _sh[106], _ln[106], ((V)(30D)), ((V)(30D)), ((V)(1D)), Fn((V _arrowThis532, int _argc526, V _a528, V _a529, V _a530, V _a531, V[] _rest527) => {
return Lit(ref _sh[101], _ln[101], ((V)(112D)), ((V)(70D)));
}, 0, "glow", true), Fn((V _arrowThis540, int _argc533, V P_539, V _a536, V _a537, V _a538, V[] _rest534) => {
MC[] _mc552 = _mc;
IC[] _ic543 = _ic;
V k_541 = default;
V c_542 = default;
k_541 = GetC(S_524, "k", ref _ic543[40]);
c_542 = (SEqS(k_541, "royal") ? GOLD_25 : ((V)("#c9a46a")));
return new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(8D)), ((V)(4D)), ((V)("#5a4020")), Lit(ref _sh[102], _ln[102], ((V)(10D))))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(2.6)), ((V)(96D)), c_542, Lit(ref _sh[103], _ln[103], ((V)(8D))))).Spread(InvokeC(Arr(((V)(24D)), ((V)(48D)), ((V)(72D))), "map", ref _mc552[19], Fn((V _arrowThis551, int _argc544, V y_550, V _a547, V _a548, V _a549, V[] _rest545) => {
return Call(cyl_12, V.Undef, ((V)(0D)), y_550, ((V)(0D)), ((V)(3D)), ((V)(2D)), Call(shade_21, V.Undef, c_542, ((V)(0.7))), Lit(ref _sh[104], _ln[104], ((V)(8D))));
}, 1, "", true))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(98D)), ((V)(0D)), ((V)(7D)), ((V)(10D)), (SEqS(k_541, "royal") ? GOLD_25 : ((V)("#8a6a3e"))), Lit(ref _sh[105], _ln[105], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))))))).Spread(Call(flame_36, V.Undef, ((V)(0D)), ((V)(108D)), ((V)(0D)), ((V)(1.4)))).V;
return default;
}, 1, "build", true));
}, 1, "tiki", true), Fn((V _arrowThis560, int _argc553, V S_559, V _a556, V _a557, V _a558, V[] _rest554) => {
return Lit(ref _sh[112], _ln[112], ((V)(140D)), ((V)(30D)), Fn((V _arrowThis567, int _argc561, V _a563, V _a564, V _a565, V _a566, V[] _rest562) => {
return Lit(ref _sh[107], _ln[107], ((V)(30D)), ((V)(90D)));
}, 0, "glow", true), Fn((V _arrowThis575, int _argc568, V P_574, V _a571, V _a572, V _a573, V[] _rest569) => {
MC[] _mc588 = _mc;
IC[] _ic578 = _ic;
V o_576 = default;
V c_577 = default;
o_576 = Arr();
c_577 = (SEqS(GetC(S_559, "k", ref _ic578[41]), "royal") ? GOLD_25 : ((V)("#3a3d44")));
InvokeC(Arr(((V)((-54D))), ((V)((-18D))), ((V)(18D)), ((V)(54D))), "forEach", ref _mc588[21], Fn((V _arrowThis586, int _argc579, V x_585, V _a582, V _a583, V _a584, V[] _rest580) => {
MC[] _mc587 = _mc;
return InvokeC(o_576, "push", ref _mc587[20], Call(cyl_12, V.Undef, x_585, ((V)(0D)), ((V)(0D)), ((V)(1.6)), ((V)(26D)), c_577, Lit(ref _sh[108], _ln[108], ((V)(6D)))), Call(cyl_12, V.Undef, x_585, ((V)(26D)), ((V)(0D)), ((V)(6D)), ((V)(8D)), ((V)("#fff1b8")), Call(em_33, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(10D))))), Call(cyl_12, V.Undef, x_585, ((V)(34D)), ((V)(0D)), ((V)(7.4)), ((V)(2D)), c_577, Lit(ref _sh[110], _ln[110], ((V)(10D)))), Call(box_11, V.Undef, x_585, ((V)(36D)), ((V)(0D)), ((V)(10D)), ((V)(1D)), ((V)(10D)), ((V)("#2c3a5a")), Lit(ref _sh[111], _ln[111], ((V)(1D)), ((V)("metal")))));
}, 1, "", true));
return o_576;
return default;
}, 1, "build", true));
}, 1, "solar", true), Fn((V _arrowThis596, int _argc589, V S_595, V _a592, V _a593, V _a594, V[] _rest590) => {
return Lit(ref _sh[117], _ln[117], ((V)(132D)), ((V)(8D)), ((V)("wall")), ((V)(36D)), ((V)("party")), ((V)(1D)), Fn((V _arrowThis603, int _argc597, V _a599, V _a600, V _a601, V _a602, V[] _rest598) => {
return Lit(ref _sh[113], _ln[113], ((V)(40D)), ((V)(100D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis612, int _argc604, V P_610, V v_611, V _a608, V _a609, V[] _rest605) => {
MC[] _mc623 = _mc;
IC[] _ic621 = _ic;
V on_613 = default;
V o_614 = default;
on_613 = (SEqS(v_611, "on") ? V.True : V.False);
o_614 = Arr(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(126D)), ((V)(82D)), ((V)(4D)), ((V)("#1b1d2a")), Lit(ref _sh[114], _ln[114], ((V)(4D)), ((V)("metal")))));
{
double i_615 = 0;
i_615 = 0D;
while (true) {
if (!((i_615 < 10D))) break;
{
double j_617 = 0;
j_617 = 0D;
while (true) {
if (!((j_617 < 6D))) break;
V c_619 = default;
V lit_620 = default;
c_619 = (SEqS(GetC(S_595, "k", ref _ic621[42]), "candy") ? GetIdx(NE_23, ((i_615 + j_617) % 6D)) : GetIdx(NE_23, (((i_615 * 2D) + (j_617 * 3D)) % 6D)));
lit_620 = (on_613 is var _t622 && Truthy(_t622) ? _t622 : (((((i_615 * 7D) + (j_617 * 3D)) % 4D) != 0D) ? V.True : V.False));
PushC(o_614, ref _mc623[22], Call(box_11, V.Undef, ((V)(((-54D) + (i_615 * 12D)))), ((V)((4D + (j_617 * 12.6)))), ((V)(1.4)), ((V)(9.4)), ((V)(9.4)), ((V)(1D)), (Truthy(lit_620) ? c_619 : Call(shade_21, V.Undef, c_619, ((V)(0.4)))), (Truthy(lit_620) ? Call(em_33, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(2D)))) : Lit(ref _sh[116], _ln[116], ((V)(2D)), ((V)(1D))))));
j_617++;
}
}
i_615++;
}
}
return o_614;
return default;
}, 2, "build", true));
}, 1, "ledWall", true), Fn((V _arrowThis631, int _argc624, V S_630, V _a627, V _a628, V _a629, V[] _rest625) => {
return Lit(ref _sh[125], _ln[125], ((V)(42D)), ((V)(42D)), ((V)(1D)), ((V)("party")), ((V)(1D)), Fn((V _arrowThis638, int _argc632, V _a634, V _a635, V _a636, V _a637, V[] _rest633) => {
return Lit(ref _sh[118], _ln[118], ((V)(150D)), ((V)(90D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis647, int _argc639, V P_645, V v_646, V _a643, V _a644, V[] _rest640) => {
MC[] _mc663 = _mc;
IC[] _ic653 = _ic;
V on_648 = default;
V body_649 = default;
V cs_650 = default;
V o_651 = default;
double n_652 = 0;
on_648 = (SEqS(v_646, "on") ? V.True : V.False);
body_649 = (SEqS(GetC(S_630, "k", ref _ic653[43]), "royal") ? GOLD_25 : ((V)("#23252e")));
cs_650 = Arr(((V)("#ff3b6b")), ((V)("#4fe0d0")), ((V)("#a6f06a")), ((V)("#8f7bff")), ((V)("#ffd66b")));
o_651 = new ArrBuilder().Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(17D)), ((V)(6D)), body_649, Lit(ref _sh[119], _ln[119], ((V)(14D)), ((V)("metal"))))).Add(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(9D)), ((V)(100D)), body_649, Lit(ref _sh[120], _ln[120], ((V)(12D)), ((V)("metal"))))).Spread(InvokeC(Arr(((V)(26D)), ((V)(50D)), ((V)(74D))), "map", ref _mc663[23], Fn((V _arrowThis662, int _argc654, V y_660, V i_661, V _a658, V _a659, V[] _rest655) => {
return Call(cyl_12, V.Undef, ((V)(0D)), y_660, ((V)(0D)), ((V)(9.6)), ((V)(3D)), GetIdx(NE_23, (ToNum(i_661) * 2D)), Call(em_33, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(12D)))));
}, 2, "", true))).Add(Call(box_11, V.Undef, ((V)(0D)), ((V)(106D)), ((V)(0D)), ((V)(24D)), ((V)(15D)), ((V)(24D)), body_649, Lit(ref _sh[122], _ln[122], ((V)(5D)), ((V)("metal"))))).Add(Call(ball_13, V.Undef, ((V)(0D)), ((V)(109D)), ((V)(12D)), ((V)(4.6)), ((V)("#ff4fd8")), Call(em_33, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(3D)), ((V)(8D)))))).V;
n_652 = (Truthy(on_648) ? 5D : 3D);
{
double i_664 = 0;
i_664 = 0D;
while (true) {
if (!((i_664 < n_652))) break;
double a_666 = 0;
double ex_667 = 0;
double ey_668 = 0;
a_666 = ((-0.85) + ((i_664 * 1.7) / (n_652 - 1D)));
ex_667 = (FdLibm.Sin(a_666) * 120D);
ey_668 = (114D + (FdLibm.Cos(a_666) * 100D));
PushC(o_651, ref _mc663[24], Call(prismZ_19, V.Undef, ((V)(12D)), ((V)(13D)), Arr(Arr(((V)((-1D))), ((V)(114D))), Arr(((V)(1D)), ((V)(114D))), Arr(((V)((ex_667 + 2D))), ((V)(ey_668))), Arr(((V)((ex_667 - 2D))), ((V)(ey_668)))), GetIdx(cs_650, i_664), Call(em_33, V.Undef, Lit(ref _sh[124], _ln[124], ((V)(0.7))))));
i_664++;
}
}
return o_651;
return default;
}, 2, "build", true));
}, 1, "laser", true), Fn((V _arrowThis676, int _argc669, V S_675, V _a672, V _a673, V _a674, V[] _rest670) => {
return Lit(ref _sh[131], _ln[131], ((V)(92D)), ((V)(8D)), ((V)("wall")), ((V)(42D)), ((V)("party")), ((V)(1D)), Fn((V _arrowThis683, int _argc677, V _a679, V _a680, V _a681, V _a682, V[] _rest678) => {
return Lit(ref _sh[126], _ln[126], ((V)(40D)), ((V)(80D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis692, int _argc684, V P_690, V v_691, V _a688, V _a689, V[] _rest685) => {
MC[] _mc700 = _mc;
IC[] _ic695 = _ic;
double sh_693 = 0;
V o_694 = default;
sh_693 = (SEqS(v_691, "on") ? 1D : 0D);
o_694 = Arr(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(86D)), ((V)(82D)), ((V)(4D)), (SEqS(GetC(S_675, "k", ref _ic695[44]), "royal") ? GOLD_25 : ((V)("#2a2c38"))), Lit(ref _sh[127], _ln[127], ((V)(12D)), ((V)("metal")))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(1.2)), ((V)(78D)), ((V)(74D)), ((V)(1D)), ((V)("#0b0d18")), Lit(ref _sh[128], _ln[128], ((V)(9D)), ((V)(1D)))));
{
double i_696 = 0;
i_696 = 0D;
while (true) {
if (!((i_696 < 6D))) break;
double s_698 = 0;
double zz_699 = 0;
s_698 = (1D - (i_696 * 0.15));
zz_699 = (2D + (i_696 * 0.7));
InvokeC(o_694, "push", ref _mc700[25], Call(slab_14, V.Undef, ((V)(0D)), ((V)((41D - (35D * s_698)))), ((V)(zz_699)), ((V)((72D * s_698))), ((V)((70D * s_698))), ((V)(0.3)), GetIdx(NE_23, ((i_696 + sh_693) % 6D)), Call(em_33, V.Undef, Lit(ref _sh[129], _ln[129], ((V)((9D * s_698)))))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(((41D - (35D * s_698)) + 2.6))), ((V)((zz_699 + 0.35))), ((V)(((72D * s_698) - 5.2))), ((V)(((70D * s_698) - 5.2))), ((V)(0.3)), ((V)("#0b0d18")), Lit(ref _sh[130], _ln[130], ((V)((8D * s_698))), ((V)(1D)))));
i_696++;
}
}
return o_694;
return default;
}, 2, "build", true));
}, 1, "infinity", true), Fn((V _arrowThis708, int _argc701, V S_707, V _a704, V _a705, V _a706, V[] _rest702) => {
return Lit(ref _sh[135], _ln[135], ((V)(156D)), ((V)(76D)), ((V)("party")), ((V)(1D)), Fn((V _arrowThis715, int _argc709, V _a711, V _a712, V _a713, V _a714, V[] _rest710) => {
return Lit(ref _sh[132], _ln[132], ((V)(70D)), ((V)(110D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis724, int _argc716, V P_722, V v_723, V _a720, V _a721, V[] _rest717) => {
MC[] _mc739 = _mc;
IC[] _ic728 = _ic;
V @base_725 = default;
V cs_726 = default;
V o_727 = default;
@base_725 = (SEqS(GetC(S_707, "k", ref _ic728[45]), "royal") ? GOLD_25 : ((V)("#2a2c38")));
cs_726 = (SEqS(GetC(S_707, "k", ref _ic728[47]), "candy") ? Arr(GetI(NE_23, 0), GetI(NE_23, 2), GetI(NE_23, 4)) : (SEqS(GetC(S_707, "k", ref _ic728[46]), "royal") ? Arr(((V)("#fff1b8")), ((V)("#cdb8f5")), ((V)("#bff0ff"))) : Arr(((V)("#4fe0d0")), ((V)("#8f7bff")), ((V)("#ff4fd8")))));
o_727 = Arr();
InvokeC(Arr(((V)((-30D))), ((V)(0D)), ((V)(30D))), "forEach", ref _mc739[27], Fn((V _arrowThis737, int _argc729, V z_735, V i_736, V _a733, V _a734, V[] _rest730) => {
MC[] _mc738 = _mc;
return InvokeC(o_727, "push", ref _mc738[26], Call(solid_10, V.Undef, Lit(ref _sh[133], _ln[133], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)(0D))), ((V)(72D)), ((V)(94D)), ((V)(7D)), ((V)(0D)), ((V)(PI_24)), ((V)(14D)), Arr(Arr(((V)((ToNum(z_735) - 2.6))), ((V)(0D))), Arr(Add(z_735, ((V)(2.6))), ((V)(0D)))), @base_725)), Call(solid_10, V.Undef, Lit(ref _sh[134], _ln[134], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)(0D))), ((V)(68.4)), ((V)(90.4)), ((V)(2.4)), ((V)(0.05)), ((V)((PI_24 - 0.05))), ((V)(14D)), Arr(Arr(Add(z_735, ((V)(2.7))), ((V)(0D))), Arr(Add(z_735, ((V)(3.3))), ((V)(0D)))), GetIdx(cs_726, (ToNum(Add(i_736, ((V)((SEqS(v_723, "on") ? 1D : 0D))))) % 3D)), ((V)(1D)), ((V)(1D)))), Call(box_11, V.Undef, ((V)((-72D))), ((V)(0D)), z_735, ((V)(12D)), ((V)(4D)), ((V)(9D)), @base_725), Call(box_11, V.Undef, ((V)(72D)), ((V)(0D)), z_735, ((V)(12D)), ((V)(4D)), ((V)(9D)), @base_725));
}, 2, "", true));
return o_727;
return default;
}, 2, "build", true));
}, 1, "ledArch", true), Fn((V _arrowThis747, int _argc740, V S_746, V _a743, V _a744, V _a745, V[] _rest741) => {
return Lit(ref _sh[144], _ln[144], ((V)(62D)), ((V)(62D)), ((V)(1D)), ((V)("party")), ((V)(1D)), Fn((V _arrowThis754, int _argc748, V _a750, V _a751, V _a752, V _a753, V[] _rest749) => {
return Lit(ref _sh[136], _ln[136], ((V)(96D)), ((V)(80D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis763, int _argc755, V P_761, V v_762, V _a759, V _a760, V[] _rest756) => {
IC[] _ic766 = _ic;
V c_764 = default;
V lit_765 = default;
c_764 = (SEqS(GetC(S_746, "k", ref _ic766[48]), "royal") ? GOLD_25 : ((V)("#2a2c38")));
lit_765 = (SEqS(v_762, "on") ? WH_28 : ((V)("#ffe9a0")));
return Arr(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(4D)), ((V)(54D)), c_764, Lit(ref _sh[137], _ln[137], ((V)(0D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(4D)), ((V)(54D)), c_764, Lit(ref _sh[138], _ln[138], ((V)((PI_24 / 3D))))), Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(4D)), ((V)(54D)), c_764, Lit(ref _sh[139], _ln[139], ((V)(((-PI_24) / 3D))))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2.4)), ((V)(72D)), CH_26, Lit(ref _sh[140], _ln[140], ((V)(6D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(72D)), ((V)(0D)), ((V)(28D)), ((V)(6D)), ((V)(16D)), c_764, Lit(ref _sh[141], _ln[141], ((V)(2D)), ((V)("metal")))), Call(box_11, V.Undef, ((V)((-13D))), ((V)(78D)), ((V)(0D)), ((V)(3D)), ((V)(18D)), ((V)(10D)), c_764), Call(box_11, V.Undef, ((V)(13D)), ((V)(78D)), ((V)(0D)), ((V)(3D)), ((V)(18D)), ((V)(10D)), c_764), Call(ball_13, V.Undef, ((V)(0D)), ((V)(78D)), ((V)(0D)), ((V)(12D)), ((V)("#22242e")), Lit(ref _sh[142], _ln[142], ((V)(0.95)), ((V)("metal")))), Call(disc_17, V.Undef, ((V)(0D)), ((V)(90D)), ((V)(10D)), ((V)(7.4)), ((V)(1.6)), lit_765, Call(em_33, V.Undef)), Call(prismZ_19, V.Undef, ((V)(12D)), ((V)(13D)), Arr(Arr(((V)((-6D))), ((V)(92D))), Arr(((V)(6D)), ((V)(92D))), Arr(((V)(36D)), ((V)(176D))), Arr(((V)((-14D))), ((V)(176D)))), ((V)("#fff6c8")), Call(em_33, V.Undef, Lit(ref _sh[143], _ln[143], ((V)(0.35))))));
return default;
}, 2, "build", true));
}, 1, "spot", true), Fn((V _arrowThis774, int _argc767, V S_773, V _a770, V _a771, V _a772, V[] _rest768) => {
return Lit(ref _sh[149], _ln[149], ((V)(62D)), ((V)(62D)), ((V)(1D)), ((V)("party")), ((V)(1D)), Fn((V _arrowThis781, int _argc775, V _a777, V _a778, V _a779, V _a780, V[] _rest776) => {
return Lit(ref _sh[145], _ln[145], ((V)(70D)), ((V)(90D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis790, int _argc782, V P_788, V v_789, V _a786, V _a787, V[] _rest783) => {
MC[] _mc809 = _mc;
V cs_791 = default;
V o_792 = default;
cs_791 = Arr(((V)("#dff2fb")), ((V)("#cdb8f5")), ((V)("#bff0dc")), ((V)("#fff1b8")), ((V)("#ffd6f2")));
o_792 = Arr(Call(cyl_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(25D)), ((V)(10D)), GOLD_25, Lit(ref _sh[146], _ln[146], ((V)(16D)))), Call(cyl_12, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(19D)), ((V)(4D)), ((V)("#7a1e2c")), Lit(ref _sh[147], _ln[147], ((V)(16D)), ((V)(1D)))));
InvokeC(Arr(Arr(((V)((-12D))), ((V)(46D)), ((V)((-4D)))), Arr(((V)(0D)), ((V)(74D)), ((V)(0D))), Arr(((V)(12D)), ((V)(54D)), ((V)(4D))), Arr(((V)((-4D))), ((V)(36D)), ((V)(10D))), Arr(((V)(8D)), ((V)(30D)), ((V)((-10D))))), "forEach", ref _mc809[29], Fn((V _arrowThis807, int _argc793, V _a795, V i_799, V _a797, V _a798, V[] _rest794) => {
MC[] _mc808 = _mc;
V x_802 = default;
V h_804 = default;
V z_806 = default;
{ V _t800 = ListOf(_a795);
{ V _t801 = GetIdx(_t800, 0D);
x_802 = _t801; }
{ V _t803 = GetIdx(_t800, 1D);
h_804 = _t803; }
{ V _t805 = GetIdx(_t800, 2D);
z_806 = _t805; }
}
return PushC(o_792, ref _mc808[28], Call(prismZ_19, V.Undef, ((V)((ToNum(z_806) - 4D))), Add(z_806, ((V)(4D))), Arr(Arr(((V)((ToNum(x_802) - 6D))), ((V)(14D))), Arr(Add(x_802, ((V)(6D))), ((V)(14D))), Arr(Add(x_802, ((V)(4D))), Add(((V)(14D)), h_804)), Arr(x_802, Add(Add(((V)(14D)), h_804), ((V)(10D)))), Arr(((V)((ToNum(x_802) - 4D))), Add(((V)(14D)), h_804))), GetIdx(cs_791, (ToNum(Add(i_799, ((V)((SEqS(v_789, "on") ? 2D : 0D))))) % 5D)), Call(em_33, V.Undef, Lit(ref _sh[148], _ln[148], ((V)(0.88))))));
}, 2, "", true));
return o_792;
return default;
}, 2, "build", true));
}, 1, "crystal", true), Fn((V _arrowThis817, int _argc810, V S_816, V _a813, V _a814, V _a815, V[] _rest811) => {
return Lit(ref _sh[154], _ln[154], ((V)(46D)), ((V)(46D)), ((V)("sit")), ((V)(1D)), Arr(Lit(ref _sh[150], _ln[150], ((V)(0D)), ((V)(0D)), ((V)(42D)))), Fn((V _arrowThis824, int _argc818, V _a820, V _a821, V _a822, V _a823, V[] _rest819) => {
return Lit(ref _sh[151], _ln[151], ((V)(20D)), ((V)(50D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), FnTup((V _arrowThis833, int _argc825, V P_831, V v_832, V _a829, V _a830, V[] _rest826) => {
IC[] _ic835 = _ic;
V c_834 = default;
c_834 = ((V)((SEqS(GetC(S_816, "k", ref _ic835[49]), "candy") ? (SEqS(v_832, "on") ? "#ffd66b" : "#ff9de6") : (SEqS(v_832, "on") ? "#8f7bff" : "#4fe0d0"))));
return new Tup(Call(box_11, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(44D)), ((V)(40D)), ((V)(44D)), c_834, Lit(ref _sh[152], _ln[152], ((V)(6D)), ((V)(1D)))), Call(box_11, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(0D)), ((V)(40D)), ((V)(1.5)), ((V)(40D)), WH_28, Call(em_33, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(6D)), ((V)(0.55))))));
return default;
}, 2, "build", true));
}, 1, "gcube", true));
SIGNS_38 = Lit(ref _sh[162], _ln[162], Lit(ref _sh[156], _ln[156], ((V)(160D)), ((V)(94D)), ((V)(0.4)), ((V)(40D))), Lit(ref _sh[157], _ln[157], ((V)(172D)), ((V)(106D)), ((V)(2.6)), ((V)(44D))), Lit(ref _sh[158], _ln[158], ((V)(196D)), ((V)(100D)), ((V)(4D)), ((V)(44D))), Lit(ref _sh[159], _ln[159], ((V)(212D)), ((V)(92D)), ((V)(2.2)), ((V)(46D))), Lit(ref _sh[160], _ln[160], ((V)(222D)), ((V)(80D)), ((V)(2.8)), ((V)(50D))), Lit(ref _sh[161], _ln[161], ((V)(212D)), ((V)(112D)), ((V)(3D)), ((V)(42D))));
SetC(X_8, "SIGNST", Lit(ref _sh[169], _ln[169], Lit(ref _sh[163], _ln[163], ((V)("'Permanent Marker', 'Comic Sans MS', cursive")), ((V)("#2a1a10")), ((V)("0 0 1px rgba(42,26,16,0.4)")), ((V)((-3D))), ((V)(0.62))), Lit(ref _sh[164], _ln[164], ((V)("'Gochi Hand', 'Comic Sans MS', cursive")), ((V)("#f4f1ea")), ((V)("0 0 1.5px rgba(255,255,255,0.7)")), ((V)(0D)), ((V)(0.55))), Lit(ref _sh[165], _ln[165], ((V)("'Limelight', Georgia, serif")), ((V)("#c4312f")), ((V)("0 1px 0 rgba(255,255,255,0.6)")), ((V)(0D)), ((V)(0.66))), Lit(ref _sh[166], _ln[166], ((V)("'Pacifico', 'Brush Script MT', cursive")), ((V)("#ffffff")), ((V)("0 0 2px #ffffff, 0 0 6px #ff4fd8, 0 0 14px #ff4fd8, 0 0 26px #ff4fd8")), ((V)((-4D))), ((V)(0.6))), Lit(ref _sh[167], _ln[167], ((V)("'VT323', 'Courier New', monospace")), ((V)("#ffcf6a")), ((V)("0 0 3px #ff9d4a, 0 0 9px #ff6a00")), ((V)(0D)), ((V)(0.5)), ((V)("0.08em"))), Lit(ref _sh[168], _ln[168], ((V)("'Cinzel Decorative', Georgia, serif")), ((V)("#ffe9a0")), ((V)("0 1px 0 #4a2c14, 0 0 6px rgba(255,214,107,0.7)")), ((V)(0D)), ((V)(0.72)))), ref _ic56[50]);
SetC(A4_37, "sign", Fn((V _arrowThis843, int _argc836, V S_842, V _a839, V _a840, V _a841, V[] _rest837) => {
IC[] _ic849 = _ic;
V st_844 = default;
V G_845 = default;
V W_846 = default;
V H_847 = default;
V lit_848 = default;
st_844 = GetC(S_842, "st", ref _ic849[51]);
G_845 = GetK(SIGNS_38, st_844);
W_846 = GetC(G_845, "W", ref _ic849[52]);
H_847 = GetC(G_845, "H", ref _ic849[53]);
lit_848 = (((SEqS(st_844, "marq") || SEqS(st_844, "neon")) || SEqS(st_844, "led")) ? V.True : V.False);
return Lit(ref _sh[195], _ln[195], Add(W_846, ((V)(8D))), ((V)(8D)), ((V)("wall")), GetC(G_845, "elev", ref _ic849[54]), st_844, Lit(ref _sh[170], _ln[170], ((V)((ToNum(H_847) / 2D))), GetC(G_845, "z", ref _ic849[55]), ((V)((ToNum(W_846) - (SEqS(st_844, "card") ? 14D : 22D)))), ((V)((ToNum(H_847) - (SEqS(st_844, "card") ? 18D : 24D))))), ((V)("DANCE!")), (Truthy(lit_848) ? Fn((V _arrowThis856, int _argc850, V _a852, V _a853, V _a854, V _a855, V[] _rest851) => {
return Lit(ref _sh[171], _ln[171], ((V)((ToNum(H_847) / 2D))), ((V)((ToNum(W_846) * 0.65))), ((V)("url(#gNeon)")));
}, 0, "", true) : V.Null), Fn((V _arrowThis864, int _argc857, V P_863, V _a860, V _a861, V _a862, V[] _rest858) => {
MC[] _mc868 = _mc;
V o_865 = default;
o_865 = Arr();
if (SEqS(st_844, "card")) {
Invoke(o_865, "push", Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), W_846, H_847, ((V)(2.4)), ((V)("#c99a62")), Lit(ref _sh[172], _ln[172], ((V)(2D)), ((V)("wood")))), Call(slab_14, V.Undef, ((V)(0D)), ((V)((ToNum(H_847) - 6D))), ((V)(0.4)), ((V)((ToNum(W_846) - 4D))), ((V)(2D)), ((V)(0.4)), ((V)("#b88850")), Lit(ref _sh[173], _ln[173], ((V)(0D)), ((V)(1D)))), Call(slab_14, V.Undef, ((V)((((-ToNum(W_846)) / 2D) + 10D))), ((V)((ToNum(H_847) - 10D))), ((V)(0.8)), ((V)(22D)), ((V)(9D)), ((V)(0.4)), ((V)("#f6efc8")), Lit(ref _sh[174], _ln[174], ((V)(0D)), ((V)(0.8)), ((V)(1D)))), Call(slab_14, V.Undef, ((V)(((ToNum(W_846) / 2D) - 12D))), ((V)((-2D))), ((V)(0.8)), ((V)(22D)), ((V)(9D)), ((V)(0.4)), ((V)("#f6efc8")), Lit(ref _sh[175], _ln[175], ((V)(0D)), ((V)(0.8)), ((V)(1D)))), Call(slab_14, V.Undef, ((V)(((ToNum(W_846) / 2D) - 8D))), ((V)((ToNum(H_847) - 12D))), ((V)(0.6)), ((V)(10D)), ((V)(10D)), ((V)(0.4)), ((V)("#a87a44")), Lit(ref _sh[176], _ln[176], ((V)(0D)), ((V)(1D)))));
} else {
if (SEqS(st_844, "chalk")) {
Invoke(o_865, "push", Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), W_846, H_847, ((V)(3.6)), ((V)("#a86b36")), Lit(ref _sh[177], _ln[177], ((V)(3D)), ((V)("wood")))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(1D)), ((V)((ToNum(W_846) - 12D))), ((V)((ToNum(H_847) - 12D))), ((V)(1D)), ((V)("#2f4a3a")), Lit(ref _sh[178], _ln[178], ((V)(2D)), ((V)("paint")))), Call(box_11, V.Undef, ((V)(0D)), ((V)((-4D))), ((V)(3D)), ((V)((ToNum(W_846) - 20D))), ((V)(3D)), ((V)(6D)), ((V)("#a86b36")), Lit(ref _sh[179], _ln[179], ((V)(1D)))), Call(box_11, V.Undef, ((V)((-24D))), ((V)((-1D))), ((V)(4D)), ((V)(12D)), ((V)(2.4)), ((V)(2.4)), WH_28, Lit(ref _sh[180], _ln[180], ((V)(1D)))), Call(box_11, V.Undef, ((V)((-8D))), ((V)((-1D))), ((V)(4.6)), ((V)(9D)), ((V)(2.4)), ((V)(2.4)), ((V)("#ffb3c8")), Lit(ref _sh[181], _ln[181], ((V)(1D)))));
} else {
if (SEqS(st_844, "marq")) {
double n_866 = 0;
double m_867 = 0;
InvokeC(o_865, "push", ref _mc868[30], Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), W_846, H_847, ((V)(6D)), ((V)("#b8282a")), Lit(ref _sh[182], _ln[182], ((V)(6D)), ((V)("metal")))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(2.2)), ((V)((ToNum(W_846) - 16D))), ((V)((ToNum(H_847) - 16D))), ((V)(1D)), ((V)("#fff6e2")), Lit(ref _sh[183], _ln[183], ((V)(4D)), ((V)("paint")))));
n_866 = 9D;
m_867 = 4D;
{
double i_869 = 0;
i_869 = 0D;
while (true) {
if (!((i_869 < n_866))) break;
double x_871 = 0;
x_871 = ((((-ToNum(W_846)) / 2D) + 8D) + ((i_869 * (ToNum(W_846) - 16D)) / (n_866 - 1D)));
InvokeC(o_865, "push", ref _mc868[31], Call(ball_13, V.Undef, ((V)(x_871)), ((V)((ToNum(H_847) - 7D))), ((V)(2.4)), ((V)(2.6)), ((V)("#fff1a8")), Call(em_33, V.Undef, Lit(ref _sh[184], _ln[184], ((V)(3D)), ((V)(8D))))), Call(ball_13, V.Undef, ((V)(x_871)), ((V)(1.8)), ((V)(2.4)), ((V)(2.6)), ((V)("#fff1a8")), Call(em_33, V.Undef, Lit(ref _sh[185], _ln[185], ((V)(3D)), ((V)(8D))))));
i_869++;
}
}
{
double j_872 = 0;
j_872 = 1D;
while (true) {
if (!((j_872 < m_867))) break;
double y_874 = 0;
y_874 = (2D + ((j_872 * (ToNum(H_847) - 10D)) / m_867));
InvokeC(o_865, "push", ref _mc868[32], Call(ball_13, V.Undef, ((V)((((-ToNum(W_846)) / 2D) + 4D))), ((V)(y_874)), ((V)(2.4)), ((V)(2.6)), ((V)("#fff1a8")), Call(em_33, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(3D)), ((V)(8D))))), Call(ball_13, V.Undef, ((V)(((ToNum(W_846) / 2D) - 4D))), ((V)(y_874)), ((V)(2.4)), ((V)(2.6)), ((V)("#fff1a8")), Call(em_33, V.Undef, Lit(ref _sh[187], _ln[187], ((V)(3D)), ((V)(8D))))));
j_872++;
}
}
} else {
if (SEqS(st_844, "neon")) {
InvokeSpread(o_865, "push", new ArrBuilder().Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-0.5))), W_846, H_847, ((V)(2D)), ((V)("#cfe6f7")), Lit(ref _sh[188], _ln[188], ((V)(8D)), ((V)(0.55)), ((V)("cer"))))).Add(Call(slab_14, V.Undef, ((V)(0D)), ((V)(3D)), ((V)((-1.8))), ((V)((ToNum(W_846) - 6D))), ((V)((ToNum(H_847) - 6D))), ((V)(0.6)), ((V)("#1b1030")), Lit(ref _sh[189], _ln[189], ((V)(7D)), ((V)(0.5)), ((V)(1D))))).Spread(InvokeC(Arr(Arr(((V)((((-ToNum(W_846)) / 2D) + 8D))), ((V)((ToNum(H_847) - 8D)))), Arr(((V)(((ToNum(W_846) / 2D) - 8D))), ((V)((ToNum(H_847) - 8D)))), Arr(((V)((((-ToNum(W_846)) / 2D) + 8D))), ((V)(8D))), Arr(((V)(((ToNum(W_846) / 2D) - 8D))), ((V)(8D)))), "map", ref _mc868[33], Fn((V _arrowThis886, int _argc875, V _a877, V _a878, V _a879, V _a880, V[] _rest876) => {
V x_883 = default;
V y_885 = default;
{ V _t881 = ListOf(_a877);
{ V _t882 = GetIdx(_t881, 0D);
x_883 = _t882; }
{ V _t884 = GetIdx(_t881, 1D);
y_885 = _t884; }
}
return Call(disc_17, V.Undef, x_883, y_885, ((V)(0.5)), ((V)(2.6)), ((V)(2.4)), CH_26);
}, 1, "", true))).V);
} else {
if (SEqS(st_844, "led")) {
InvokeC(o_865, "push", ref _mc868[34], Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), W_846, H_847, ((V)(5D)), ((V)("#14151c")), Lit(ref _sh[190], _ln[190], ((V)(4D)), ((V)("metal")))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(1.6)), ((V)((ToNum(W_846) - 10D))), ((V)((ToNum(H_847) - 10D))), ((V)(0.6)), ((V)("#262017")), Lit(ref _sh[191], _ln[191], ((V)(2D)), ((V)(1D)))), Call(box_11, V.Undef, ((V)((((-ToNum(W_846)) / 2D) + 14D))), ((V)((ToNum(H_847) - 4D))), ((V)(1D)), ((V)(4D)), ((V)(6D)), ((V)(4D)), ((V)("#3a3d44"))), Call(box_11, V.Undef, ((V)(((ToNum(W_846) / 2D) - 14D))), ((V)((ToNum(H_847) - 4D))), ((V)(1D)), ((V)(4D)), ((V)(6D)), ((V)(4D)), ((V)("#3a3d44"))));
} else {
if (SEqS(st_844, "royal")) {
InvokeC(o_865, "push", ref _mc868[35], Call(slab_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), W_846, H_847, ((V)(5D)), GOLD_25, Lit(ref _sh[192], _ln[192], ((V)(8D)))), Call(slab_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(1.6)), ((V)((ToNum(W_846) - 12D))), ((V)((ToNum(H_847) - 12D))), ((V)(1D)), ((V)("#7a1e2c")), Lit(ref _sh[193], _ln[193], ((V)(5D)), ((V)(1D)))), Call(prismZ_19, V.Undef, ((V)(0D)), ((V)(4D)), Arr(Arr(((V)((-30D))), H_847), Arr(((V)((-18D))), Add(H_847, ((V)(14D)))), Arr(((V)((-8D))), Add(H_847, ((V)(6D)))), Arr(((V)(0D)), Add(H_847, ((V)(20D)))), Arr(((V)(8D)), Add(H_847, ((V)(6D)))), Arr(((V)(18D)), Add(H_847, ((V)(14D)))), Arr(((V)(30D)), H_847)), GOLD_25), Call(ball_13, V.Undef, ((V)(0D)), Add(H_847, ((V)(20D))), ((V)(2D)), ((V)(4D)), ((V)("#e2554a")), Lit(ref _sh[194], _ln[194], ((V)(3D)), ((V)(8D)))));
}
}
}
}
}
}
return o_865;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic56[56]);
L_39 = ((V)("living"));
Dn_40 = ((V)("dance"));
Y_41 = ((V)("backyard"));
NEW_42 = Arr(Arr(((V)(8D)), ((V)("g_chalkHop")), ((V)("Chalk Hopscotch")), Y_41, ((V)("hopscotch"))), Arr(((V)(8D)), ((V)("g_oldSprk")), ((V)("Garden Sprinkler")), Y_41, ((V)("sprinkler"))), Arr(((V)(9D)), ((V)("g_drvHoop")), ((V)("Driveway Hoop")), Y_41, ((V)("hoop"))), Arr(((V)(9D)), ((V)("y_gnome")), ((V)("Garden Gnome")), Y_41, ((V)("gnome"))), Arr(((V)(10D)), ((V)("g_yGoal")), ((V)("Backyard Goal")), Y_41, ((V)("goal"))), Arr(((V)(10D)), ((V)("y_stones")), ((V)("Stepping Stones")), Y_41, ((V)("stones"))), Arr(((V)(11D)), ((V)("g_ringT")), ((V)("Ring Toss")), Y_41, ((V)("ringToss"))), Arr(((V)(12D)), ((V)("g_toss")), ((V)("Beanbag Toss")), Y_41, ((V)("toss"))), Arr(((V)(12D)), ((V)("y_bath")), ((V)("Stone Bird Bath")), Y_41, ((V)("birdbath"))), Arr(((V)(13D)), ((V)("y_bed")), ((V)("Flower Bed")), Y_41, ((V)("flowerBed"))), Arr(((V)(14D)), ((V)("g_tether")), ((V)("Tetherball")), Y_41, ((V)("tether"))), Arr(((V)(15D)), ((V)("g_pong")), ((V)("Ping-Pong Table")), Y_41, ((V)("pong"))), Arr(((V)(15D)), ((V)("y_tiki")), ((V)("Tiki Torch")), Y_41, ((V)("tiki"))), Arr(((V)(16D)), ((V)("g_dome")), ((V)("Climbing Dome")), Y_41, ((V)("dome"))), Arr(((V)(17D)), ((V)("g_proHoop")), ((V)("Pro Hoop")), Y_41, ((V)("hoop"))), Arr(((V)(17D)), ((V)("y_solar")), ((V)("Solar Path Lights")), Y_41, ((V)("solar"))), Arr(((V)(18D)), ((V)("g_putt")), ((V)("Putting Green")), Y_41, ((V)("golf"))), Arr(((V)(19D)), ((V)("g_proGoal")), ((V)("Pro Soccer Goal")), Y_41, ((V)("goal"))), Arr(((V)(20D)), ((V)("y_spin")), ((V)("Wind Spinner")), Y_41, ((V)("spinner"))), Arr(((V)(21D)), ((V)("g_cPong")), ((V)("Candy Ping-Pong")), Y_41, ((V)("pong"))), Arr(((V)(22D)), ((V)("g_jToss")), ((V)("Jellybean Toss")), Y_41, ((V)("toss"))), Arr(((V)(23D)), ((V)("g_cHop")), ((V)("Rainbow Hopscotch")), Y_41, ((V)("hopscotch"))), Arr(((V)(24D)), ((V)("g_cGolf")), ((V)("Candy Mini Golf")), Y_41, ((V)("golf"))), Arr(((V)(25D)), ((V)("g_gHoop")), ((V)("Gumball Hoop")), Y_41, ((V)("hoop"))), Arr(((V)(26D)), ((V)("g_sky")), ((V)("Sky Climber")), Y_41, ((V)("dome"))), Arr(((V)(27D)), ((V)("y_urn")), ((V)("Royal Garden Urn")), Y_41, ((V)("urn"))), Arr(((V)(28D)), ((V)("g_rTether")), ((V)("Royal Tetherball")), Y_41, ((V)("tether"))), Arr(((V)(28D)), ((V)("y_rTiki")), ((V)("Golden Torch")), Y_41, ((V)("tiki"))), Arr(((V)(29D)), ((V)("g_gHoop2")), ((V)("Golden Hoop")), Y_41, ((V)("hoop"))), Arr(((V)(29D)), ((V)("y_rGnome")), ((V)("Royal Gnome")), Y_41, ((V)("gnome"))), Arr(((V)(11D)), ((V)("x_sgCard")), ((V)("Cardboard Sign")), Dn_40, ((V)("sign")), Lit(ref _sh[196], _ln[196], ((V)("card"))), ((V)(20D))), Arr(((V)(13D)), ((V)("x_sgChalk")), ((V)("Chalkboard Sign")), Dn_40, ((V)("sign")), Lit(ref _sh[197], _ln[197], ((V)("chalk")))), Arr(((V)(16D)), ((V)("x_sgMarq")), ((V)("Marquee Bulb Sign")), Dn_40, ((V)("sign")), Lit(ref _sh[198], _ln[198], ((V)("marq")))), Arr(((V)(20D)), ((V)("x_sgNeon")), ((V)("Neon Script Sign")), Dn_40, ((V)("sign")), Lit(ref _sh[199], _ln[199], ((V)("neon")))), Arr(((V)(24D)), ((V)("x_sgLed")), ((V)("LED Ticker Sign")), Dn_40, ((V)("sign")), Lit(ref _sh[200], _ln[200], ((V)("led")))), Arr(((V)(29D)), ((V)("x_sgRoyal")), ((V)("Royal Gold Marquee")), Dn_40, ((V)("sign")), Lit(ref _sh[201], _ln[201], ((V)("royal")))), Arr(((V)(16D)), ((V)("x_ledWall")), ((V)("LED Light Wall")), Dn_40, ((V)("ledWall"))), Arr(((V)(18D)), ((V)("x_laser")), ((V)("Laser Tower")), Dn_40, ((V)("laser"))), Arr(((V)(19D)), ((V)("x_gcube")), ((V)("Glow Cube Seat")), Dn_40, ((V)("gcube"))), Arr(((V)(20D)), ((V)("x_spot")), ((V)("Moving-Head Spotlight")), Dn_40, ((V)("spot"))), Arr(((V)(21D)), ((V)("x_infin")), ((V)("Infinity Mirror")), Dn_40, ((V)("infinity"))), Arr(((V)(23D)), ((V)("x_cLed")), ((V)("Rainbow LED Wall")), Dn_40, ((V)("ledWall"))), Arr(((V)(24D)), ((V)("x_ledArch")), ((V)("LED Tunnel Arch")), Dn_40, ((V)("ledArch"))), Arr(((V)(25D)), ((V)("x_cCube")), ((V)("Candy Glow Cube")), Dn_40, ((V)("gcube"))), Arr(((V)(27D)), ((V)("x_auArch")), ((V)("Aurora Light Arch")), Dn_40, ((V)("ledArch"))), Arr(((V)(28D)), ((V)("x_crysS")), ((V)("Crystal Light Sculpture")), Dn_40, ((V)("crystal"))), Arr(((V)(29D)), ((V)("x_rLaser")), ((V)("Royal Laser Tower")), Dn_40, ((V)("laser"))), Arr(((V)(30D)), ((V)("x_rInf")), ((V)("Royal Infinity Mirror")), Dn_40, ((V)("infinity"))));
WT_43 = Lit(ref _sh[202], _ln[202], ((V)(0.6)), ((V)(0.6)), ((V)(1.2)), ((V)(0.4)), ((V)(1.3)), ((V)(0.5)), ((V)(0.7)), ((V)(0.9)), ((V)(0.7)), ((V)(0.8)), ((V)(1D)), ((V)(1.6)), ((V)(0.5)), ((V)(1.8)), ((V)(0.6)), ((V)(1.4)), ((V)(0.5)), ((V)(0.9)), ((V)(0.8)), ((V)(1.8)), ((V)(1.6)), ((V)(0.9)), ((V)(1.4)), ((V)(1.6)), ((V)(2.4)), ((V)(2D)));
BK_44 = NewObj(0).V;
InvokeC(GetC(X_8, "BANDS", ref _ic56[58]), "forEach", ref _mc896[36], Fn((V _arrowThis894, int _argc887, V b_893, V _a890, V _a891, V _a892, V[] _rest888) => {
IC[] _ic895 = _ic;
return SetK(BK_44, GetC(b_893, "k", ref _ic895[57]), b_893);
}, 1, "", true));
InvokeC(NEW_42, "forEach", ref _mc896[39], Fn((V _arrowThis918, int _argc897, V _a899, V _a900, V _a901, V _a902, V[] _rest898) => {
MC[] _mc923 = _mc;
IC[] _ic924 = _ic;
V band_919 = default;
V S_920 = default;
V D_921 = default;
V price_922 = default;
V lv_905 = default;
V id_907 = default;
V n_909 = default;
V room_911 = default;
V arch_913 = default;
V ex_915 = default;
V @fixed_917 = default;
{ V _t903 = ListOf(_a899);
{ V _t904 = GetIdx(_t903, 0D);
lv_905 = _t904; }
{ V _t906 = GetIdx(_t903, 1D);
id_907 = _t906; }
{ V _t908 = GetIdx(_t903, 2D);
n_909 = _t908; }
{ V _t910 = GetIdx(_t903, 3D);
room_911 = _t910; }
{ V _t912 = GetIdx(_t903, 4D);
arch_913 = _t912; }
{ V _t914 = GetIdx(_t903, 5D);
ex_915 = _t914; }
{ V _t916 = GetIdx(_t903, 6D);
@fixed_917 = _t916; }
}
band_919 = GetC(InvokeC(X_8, "bandOf", ref _mc923[37], lv_905), "k", ref _ic924[59]);
S_920 = Object_assign(Lit(ref _sh[203], _ln[203], band_919), (ex_915 is var _t925 && Truthy(_t925) ? _t925 : NewObj(0).V));
D_921 = InvokeK(A4_37, arch_913, S_920);
price_922 = (@fixed_917 is var _t927 && Truthy(_t927) ? _t927 : ((V)((Round((((50D + (ToNum(lv_905) * 28D)) * ToNum((GetK(WT_43, arch_913) is var _t926 && Truthy(_t926) ? _t926 : ((V)(1D))))) / 10D)) * 10D))));
Object_assign(D_921, Lit(ref _sh[204], _ln[204], n_909, room_911, price_922, GetC(GetK(BK_44, band_919), "cols", ref _ic924[60]), lv_905, band_919, arch_913, room_911, (false ? V.True : V.False), id_907));
if (Truthy((GetC(D_921, "mount", ref _ic924[61]) is var _t928 && Truthy(_t928) ? _t928 : GetC(D_921, "small", ref _ic924[62])))) {
SetC(D_921, "noBlock", ((V)(1D)), ref _ic924[63]);
}
SetK(GetC(X_8, "CAT", ref _ic924[64]), id_907, D_921);
PushC(GetC(X_8, "ITEMS", ref _ic924[65]), ref _mc923[38], Lit(ref _sh[205], _ln[205], id_907, n_909, room_911, lv_905, band_919, arch_913, price_922, (false ? V.True : V.False), (false ? V.True : V.False), (false ? V.True : V.False)));
return default;
}, 1, "", true));
Object_assign(GetC(X_8, "ARCH", ref _ic56[66]), A4_37);
Object_assign(GetC(X_8, "SPEC", ref _ic56[67]), Lit(ref _sh[214], _ln[214], Lit(ref _sh[206], _ln[206], ((V)("halo"))), Lit(ref _sh[207], _ln[207], ((V)("laser"))), Lit(ref _sh[208], _ln[208], ((V)("truss"))), Lit(ref _sh[209], _ln[209], ((V)("crys"))), Lit(ref _sh[210], _ln[210], ((V)("fairy"))), Lit(ref _sh[211], _ln[211], ((V)("festoon"))), Lit(ref _sh[212], _ln[212], ((V)("lantern"))), Lit(ref _sh[213], _ln[213], ((V)("torch")))));
InvokeC(Arr(Arr(((V)(16D)), ((V)("l_halo")), ((V)("LED Halo Rings")), ((V)("style")), ((V)("light")), ((V)("dance"))), Arr(((V)(19D)), ((V)("l_laser")), ((V)("Laser Light Rig")), ((V)("style")), ((V)("light")), ((V)("dance"))), Arr(((V)(23D)), ((V)("l_truss")), ((V)("Spotlight Truss")), ((V)("style")), ((V)("light")), ((V)("dance"))), Arr(((V)(28D)), ((V)("l_crys")), ((V)("Crystal LED Chandelier")), ((V)("style")), ((V)("light")), ((V)("dance"))), Arr(((V)(10D)), ((V)("yl_fairy")), ((V)("Fairy Lights")), Y_41, ((V)("ylight"))), Arr(((V)(18D)), ((V)("yl_festoon")), ((V)("Festoon Bulbs")), Y_41, ((V)("ylight"))), Arr(((V)(22D)), ((V)("yl_lantern")), ((V)("Paper Lanterns")), Y_41, ((V)("ylight"))), Arr(((V)(27D)), ((V)("yl_torch")), ((V)("Garden Torches")), Y_41, ((V)("ylight")))), "forEach", ref _mc896[42], Fn((V _arrowThis948, int _argc929, V _a931, V _a932, V _a933, V _a934, V[] _rest930) => {
MC[] _mc951 = _mc;
IC[] _ic952 = _ic;
double price_949 = 0;
V m_950 = default;
V lv_937 = default;
V id_939 = default;
V n_941 = default;
V room_943 = default;
V arch_945 = default;
V only_947 = default;
{ V _t935 = ListOf(_a931);
{ V _t936 = GetIdx(_t935, 0D);
lv_937 = _t936; }
{ V _t938 = GetIdx(_t935, 1D);
id_939 = _t938; }
{ V _t940 = GetIdx(_t935, 2D);
n_941 = _t940; }
{ V _t942 = GetIdx(_t935, 3D);
room_943 = _t942; }
{ V _t944 = GetIdx(_t935, 4D);
arch_945 = _t944; }
{ V _t946 = GetIdx(_t935, 5D);
only_947 = _t946; }
}
price_949 = (Round((((50D + (ToNum(lv_937) * 28D)) * (SEqS(arch_945, "light") ? 1.1 : 0.9)) / 10D)) * 10D);
m_950 = Lit(ref _sh[215], _ln[215], id_939, n_941, room_943, lv_937, GetC(InvokeC(X_8, "bandOf", ref _mc951[40], lv_937), "k", ref _ic952[68]), arch_945, ((V)(price_949)), (false ? V.True : V.False), (false ? V.True : V.False), (true ? V.True : V.False));
if (Truthy(only_947)) {
SetC(m_950, "only", only_947, ref _ic952[69]);
}
SetK(GetC(X_8, "SURF", ref _ic952[70]), id_939, m_950);
PushC(GetC(X_8, "ITEMS", ref _ic952[71]), ref _mc951[41], m_950);
return default;
}, 1, "", true));
InvokeC(GetC(X_8, "ITEMS", ref _ic56[74]), "sort", ref _mc896[43], Fn((V _arrowThis961, int _argc953, V a_959, V b_960, V _a957, V _a958, V[] _rest954) => {
IC[] _ic962 = _ic;
return ((V)((ToNum(GetC(a_959, "lv", ref _ic962[72])) - ToNum(GetC(b_960, "lv", ref _ic962[73])))));
}, 2, "", true));
rescale_45 = Fn((V _arrowThis971, int _argc963, V D_969, V f_970, V _a967, V _a968, V[] _rest964) => {
MC[] _mc983 = _mc;
IC[] _ic972 = _ic;
if ((!(Truthy(f_970)) || (System.Math.Abs((ToNum(f_970) - 1D)) < 0.001))) {
return default;
}
SetC(D_969, "zs", ((V)((ToNum((GetC(D_969, "zs", ref _ic972[75]) is var _t973 && Truthy(_t973) ? _t973 : ((V)(1D)))) * ToNum(f_970)))), ref _ic972[76]);
OpSetC(D_969, "w", 2, f_970, ref _ic972[77]);
OpSetC(D_969, "d", 2, f_970, ref _ic972[78]);
if (Truthy(GetC(D_969, "use", ref _ic972[79]))) {
SetC(D_969, "use", Object_assign(NewObj(0).V, GetC(D_969, "use", ref _ic972[80]), Lit(ref _sh[216], _ln[216], ((V)((ToNum(GetC(GetC(D_969, "use", ref _ic972[81]), "x", ref _ic972[82])) * ToNum(f_970)))), ((V)((ToNum(GetC(GetC(D_969, "use", ref _ic972[83]), "z", ref _ic972[84])) * ToNum(f_970)))))), ref _ic972[85]);
}
if (Truthy(GetC(D_969, "seats", ref _ic972[86]))) {
SetC(D_969, "seats", InvokeC(GetC(D_969, "seats", ref _ic972[90]), "map", ref _mc983[44], Fn((V _arrowThis981, int _argc974, V s_980, V _a977, V _a978, V _a979, V[] _rest975) => {
IC[] _ic982 = _ic;
return Object_assign(NewObj(0).V, s_980, Lit(ref _sh[217], _ln[217], ((V)((ToNum(GetC(s_980, "x", ref _ic982[87])) * ToNum(f_970)))), ((V)((ToNum(GetC(s_980, "z", ref _ic982[88])) * ToNum(f_970)))), ((V)((ToNum(GetC(s_980, "h", ref _ic982[89])) * ToNum(f_970))))));
}, 1, "", true)), ref _ic972[91]);
}
return default;
}, 2, "", true);
ramp_46 = Fn((V _arrowThis992, int _argc984, V D_990, V k_991, V _a988, V _a989, V[] _rest985) => {
IC[] _ic993 = _ic;
return ((V)((1D + (Max(0D, Min(1D, ((ToNum((GetC(D_990, "lv", ref _ic993[92]) is var _t994 && Truthy(_t994) ? _t994 : ((V)(1D)))) - 6D) / 24D))) * ToNum(k_991)))));
}, 2, "", true);
InvokeC(Object_values(GetC(X_8, "CAT", ref _ic56[107])), "forEach", ref _mc896[46], Fn((V _arrowThis1002, int _argc995, V D_1001, V _a998, V _a999, V _a1000, V[] _rest996) => {
MC[] _mc1006 = _mc;
IC[] _ic1005 = _ic;
double f_1003 = 0;
double cap_1004 = 0;
if (Truthy(((((!(Truthy(InvokeC(Arr(((V)("tv")), ((V)("tvstand")), ((V)("wallTV")), ((V)("projector"))), "includes", ref _mc1006[45], GetC(D_1001, "arch", ref _ic1005[93])))) ? V.True : V.False) is var _t1007 && Truthy(_t1007) ? _t1007 : GetC(D_1001, "small", ref _ic1005[94])) is var _t1008 && Truthy(_t1008) ? _t1008 : (SEqS(GetC(D_1001, "id", ref _ic1005[95]), "radio") ? V.True : V.False)) is var _t1009 && Truthy(_t1009) ? _t1009 : (!(Truthy(GetC(D_1001, "zs", ref _ic1005[96]))) ? V.True : V.False)))) {
return default;
}
f_1003 = (ToNum(Call(ramp_46, V.Undef, D_1001, ((V)(0.45)))) / ToNum(Call(ramp_46, V.Undef, D_1001, ((V)(0.9)))));
Call(rescale_45, V.Undef, D_1001, ((V)(f_1003)));
if (Truthy((GetC(D_1001, "mount", ref _ic1005[97]) is var _t1010 && !Truthy(_t1010) ? _t1010 : GetC(D_1001, "elev", ref _ic1005[98])))) {
SetC(D_1001, "elev", ((V)(Round((ToNum(GetC(D_1001, "elev", ref _ic1005[99])) / System.Math.Sqrt(f_1003))))), ref _ic1005[100]);
}
cap_1004 = (SEqS(GetC(D_1001, "arch", ref _ic1005[102]), "projector") ? 560D : (SEqS(GetC(D_1001, "arch", ref _ic1005[101]), "wallTV") ? 430D : 0D));
if (Truthy((((V)(cap_1004)) is var _t1011 && !Truthy(_t1011) ? _t1011 : (((ToNum(GetC(D_1001, "w", ref _ic1005[103])) * ToNum(GetC(X_8, "FS", ref _ic1005[104]))) > cap_1004) ? V.True : V.False)))) {
Call(rescale_45, V.Undef, D_1001, ((V)((cap_1004 / (ToNum(GetC(D_1001, "w", ref _ic1005[105])) * ToNum(GetC(X_8, "FS", ref _ic1005[106])))))));
}
return default;
}, 1, "", true));
TBF_47 = Lit(ref _sh[218], _ln[218], ((V)(0.66)), ((V)(0.7)), ((V)(0.66)), ((V)(0.62)), ((V)(0.66)), ((V)(0.64)), ((V)(0.7)), ((V)(0.72)), ((V)(0.72)), ((V)(0.75)), ((V)(0.75)), ((V)(0.7)), ((V)(0.68)), ((V)(0.68)), ((V)(0.72)), ((V)(0.72)), ((V)(0.68)), ((V)(0.72)), ((V)(0.62)), ((V)(0.72)), ((V)(0.6)));
InvokeC(Object_values(GetC(X_8, "CAT", ref _ic56[110])), "forEach", ref _mc896[47], Fn((V _arrowThis1019, int _argc1012, V D_1018, V _a1015, V _a1016, V _a1017, V[] _rest1013) => {
IC[] _ic1021 = _ic;
V f_1020 = default;
f_1020 = GetK(TBF_47, GetC(D_1018, "arch", ref _ic1021[108]));
if (Truthy((f_1020 is var _t1022 && !Truthy(_t1022) ? _t1022 : GetC(D_1018, "small", ref _ic1021[109])))) {
Call(rescale_45, V.Undef, D_1018, f_1020);
}
return default;
}, 1, "", true));
InvokeC(GetC(X_8, "CACHE", ref _ic56[111]), "clear", ref _mc896[48]);
SetC(X_8, "rescale", rescale_45, ref _ic56[112]);
topBase_48 = GetC(X_8, "topOf", ref _ic56[113]);
SetC(X_8, "topOf", Fn((V _arrowThis1030, int _argc1023, V t_1029, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
IC[] _ic1033 = _ic;
V D_1031 = default;
V v_1032 = default;
D_1031 = GetK(GetC(X_8, "CAT", ref _ic1033[114]), t_1029);
if (Truthy((D_1031 is var _t1034 && !Truthy(_t1034) ? _t1034 : (GetC(D_1031, "_tz", ref _ic1033[115]).IsNullish ? V.True : V.False)))) {
SetC(D_1031, "_tz", (GetC(D_1031, "zs", ref _ic1033[116]) is var _t1035 && Truthy(_t1035) ? _t1035 : ((V)(1D))), ref _ic1033[117]);
}
v_1032 = Call(topBase_48, V.Undef, t_1029);
return (Truthy(D_1031) ? ((V)(((ToNum(v_1032) / ToNum(GetC(D_1031, "_tz", ref _ic1033[118]))) * ToNum((GetC(D_1031, "zs", ref _ic1033[119]) is var _t1036 && Truthy(_t1036) ? _t1036 : ((V)(1D))))))) : v_1032);
return default;
}, 1, "", true), ref _ic56[120]);
SetC(X_8, "CRDEF", ((V)(1.09)), ref _ic56[121]);
SetC(X_8, "SZDEF", Lit(ref _sh[219], _ln[219], ((V)(2.15)), ((V)(1.45)), ((V)(0.5)), ((V)(1.05)), ((V)(1.7)), ((V)(1.25)), ((V)(1.05)), ((V)(2.5)), ((V)(1.2)), ((V)(1.35)), ((V)(1.05))), ref _ic56[122]);
Object_assign(GetC(X_8, "SZDEF", ref _ic56[123]), NewObj(89).Put("sofa", ((V)(1.09))).Put("armchair", ((V)(1.09))).Put("lsofa", ((V)(1.15))).Put("usofa", ((V)(1.15))).Put("longSofa", ((V)(1.15))).Put("modEnd", ((V)(1.15))).Put("modMid", ((V)(1.15))).Put("modCorner", ((V)(1.15))).Put("plant", ((V)(1.18))).Put("lamp", ((V)(1.26))).Put("pouf", ((V)(0.8))).Put("beanpile", ((V)(1.22))).Put("tvstand", ((V)(0.83))).Put("monstera", ((V)(1.24))).Put("pottedPalm", ((V)(1.45))).Put("cactus", ((V)(1.18))).Put("flowerPot", ((V)(0.92))).Put("aquaBig", ((V)(1.09))).Put("mushLamp", ((V)(1.21))).Put("lowShelf", ((V)(1.15))).Put("fridge", ((V)(1.5))).Put("hutch", ((V)(1.55))).Put("table", ((V)(0.86))).Put("chair", ((V)(1.16))).Put("stool", ((V)(1.22))).Put("bowl", ((V)(1.25))).Put("tub", ((V)(1.11))).Put("bsink", ((V)(1.45))).Put("basket", ((V)(1.19))).Put("rack", ((V)(1.54))).Put("shower", ((V)(1.49))).Put("bed", ((V)(1.2))).Put("nightstand", ((V)(0.91))).Put("wardrobe", ((V)(1.46))).Put("chest", ((V)(0.85))).Put("dresser", ((V)(1.23))).Put("swing", ((V)(1.23))).Put("pool", ((V)(1.14))).Put("slide", ((V)(1.32))).Put("stand", ((V)(1.29))).Put("grill", ((V)(1.32))).Put("tramp", ((V)(1.25))).Put("house", ((V)(1.58))).Put("merry", ((V)(0.86))).Put("tree", ((V)(1.81))).Put("fountain", ((V)(1.27))).Put("bush", ((V)(1.09))).Put("sunflower", ((V)(1.27))).Put("lantern", ((V)(1.1))).Put("hoop", ((V)(1.48))).Put("goal", ((V)(1.47))).Put("ringToss", ((V)(1.09))).Put("toss", ((V)(1.2))).Put("birdbath", ((V)(1.48))).Put("tether", ((V)(1.37))).Put("pong", ((V)(1.28))).Put("tiki", ((V)(1.3))).Put("dome", ((V)(1.49))).Put("spinner", ((V)(1.25))).Put("urn", ((V)(1.13))).Put("sprinkler", ((V)(0.86))).Put("juke", ((V)(1.16))).Put("pillar", ((V)(1.21))).Put("claw", ((V)(1.21))).Put("spkWall", ((V)(1.24))).Put("spkTower", ((V)(1.31))).Put("gcube", ((V)(1.15))).Put("ledArch", ((V)(2.05))).Put("crystal", ((V)(1.43))).Put("ledWall", ((V)(1.58))).Put("infinity", ((V)(1.32))).Put("gallery", ((V)(1.35))).Put("wallClock", ((V)(0.83))).Put("sconce", ((V)(1.22))).Put("miniTV", ((V)(0.89))).Put("tankSmall", ((V)(0.8))).Put("tbCup", ((V)(0.71))).Put("tbClock", ((V)(0.76))).Put("tbCake", ((V)(0.91))).Put("tbFruit", ((V)(0.87))).Put("tbDuck", ((V)(0.79))).Put("tbPerfume", ((V)(0.77))).Put("tbRadio", ((V)(0.86))).Put("tbVase", ((V)(0.85))).Put("bonsai", ((V)(0.79))).Put("tbSoap", ((V)(0.87))).Put("tbSnow", ((V)(0.86))).Put("tbCandles", ((V)(0.83))).Put("tbBox", ((V)(0.85))).V);
SetC(X_8, "setSize", Fn((V _arrowThis1045, int _argc1037, V arch_1043, V k_1044, V _a1041, V _a1042, V[] _rest1038) => {
MC[] _mc1058 = _mc;
IC[] _ic1057 = _ic;
InvokeC(Object_values(GetC(X_8, "CAT", ref _ic1057[127])), "forEach", ref _mc1058[49], Fn((V _arrowThis1053, int _argc1046, V D_1052, V _a1049, V _a1050, V _a1051, V[] _rest1047) => {
IC[] _ic1055 = _ic;
double f_1054 = 0;
if (!SEq(GetC(D_1052, "arch", ref _ic1055[124]), arch_1043)) {
return default;
}
f_1054 = (ToNum(k_1044) / ToNum((GetC(D_1052, "_uk", ref _ic1055[125]) is var _t1056 && Truthy(_t1056) ? _t1056 : ((V)(1D)))));
if ((System.Math.Abs((f_1054 - 1D)) < 0.0001)) {
return default;
}
Call(rescale_45, V.Undef, D_1052, ((V)(f_1054)));
SetC(D_1052, "_uk", k_1044, ref _ic1055[126]);
return default;
}, 1, "", true));
InvokeC(GetC(X_8, "CACHE", ref _ic1057[128]), "clear", ref _mc1058[50]);
return default;
}, 2, "", true), ref _ic56[129]);
ELEC_49 = New(GV("Set", ref _ic56[130]), Arr(((V)("tv")), ((V)("tvstand")), ((V)("miniTV")), ((V)("wallTV")), ((V)("projector")), ((V)("speaker")), ((V)("spkWall")), ((V)("sub")), ((V)("smokeSpk")), ((V)("partyBox")), ((V)("spkTower")), ((V)("juke")), ((V)("dj")), ((V)("arcade")), ((V)("pinball")), ((V)("claw")), ((V)("racer")), ((V)("consoleSet")), ((V)("handheld")), ((V)("tbRadio")), ((V)("tbToaster")), ((V)("tbMixer")), ((V)("lamp")), ((V)("tableLamp")), ((V)("mushLamp")), ((V)("sconce")), ((V)("neonSign")), ((V)("pillar")), ((V)("fridge")), ((V)("stove")), ((V)("lantern")), ((V)("aquaBig")), ((V)("aquaCol")), ((V)("tankSmall")), ((V)("ledWall")), ((V)("laser")), ((V)("infinity")), ((V)("ledArch")), ((V)("spot")), ((V)("crystal")), ((V)("gcube"))));
FLOORA_50 = New(GV("Set", ref _ic56[131]), Arr(((V)("rug")), ((V)("rug2")), ((V)("mat"))));
GAMES_51 = New(GV("Set", ref _ic56[132]), Arr(((V)("swing")), ((V)("slide")), ((V)("seesaw")), ((V)("sandbox")), ((V)("pool")), ((V)("tramp")), ((V)("merry")), ((V)("house")), ((V)("hopscotch")), ((V)("hoop")), ((V)("goal")), ((V)("toss")), ((V)("ringToss")), ((V)("tether")), ((V)("sprinkler")), ((V)("dome")), ((V)("golf")), ((V)("pong"))));
GARDEN_52 = New(GV("Set", ref _ic56[133]), Arr(((V)("sunflower")), ((V)("tree")), ((V)("bush")), ((V)("fountain")), ((V)("flowerPot")), ((V)("plant")), ((V)("pottedPalm")), ((V)("monstera")), ((V)("cactus")), ((V)("gnome")), ((V)("birdbath")), ((V)("flowerBed")), ((V)("stones")), ((V)("spinner")), ((V)("urn"))));
YGLOW_53 = New(GV("Set", ref _ic56[134]), Arr(((V)("lantern")), ((V)("tiki")), ((V)("solar"))));
IN_54 = Arr(Lit(ref _sh[220], _ln[220], ((V)("furn")), ((V)("Furniture"))), Lit(ref _sh[221], _ln[221], ((V)("walls")), ((V)("Walls"))), Lit(ref _sh[222], _ln[222], ((V)("floors")), ((V)("Floors"))), Lit(ref _sh[223], _ln[223], ((V)("ceil")), ((V)("Ceiling"))), Lit(ref _sh[224], _ln[224], ((V)("elec")), ((V)("Electronics"))));
OUT_55 = Arr(Lit(ref _sh[225], _ln[225], ((V)("patio")), ((V)("Patio"))), Lit(ref _sh[226], _ln[226], ((V)("games")), ((V)("Games"))), Lit(ref _sh[227], _ln[227], ((V)("garden")), ((V)("Garden"))), Lit(ref _sh[228], _ln[228], ((V)("glow")), ((V)("Lights"))), Lit(ref _sh[229], _ln[229], ((V)("lawn")), ((V)("Lawn & Fence"))));
SetC(X_8, "CATS", Fn((V _arrowThis1066, int _argc1059, V rk_1065, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
IC[] _ic1067 = _ic;
return (Truthy((GetK(GetC(X_8, "ROOMS", ref _ic1067[135]), rk_1065) is var _t1068 && !Truthy(_t1068) ? _t1068 : GetC(GetK(GetC(X_8, "ROOMS", ref _ic1067[136]), rk_1065), "out", ref _ic1067[137]))) ? OUT_55 : IN_54);
}, 1, "", true), ref _ic56[138]);
SetC(X_8, "catOf", Fn((V _arrowThis1076, int _argc1069, V id_1075, V _a1072, V _a1073, V _a1074, V[] _rest1070) => {
MC[] _mc1082 = _mc;
IC[] _ic1080 = _ic;
V M_1077 = default;
V D_1078 = default;
V a_1079 = default;
M_1077 = GetK(GetC(X_8, "SURF", ref _ic1080[139]), id_1075);
if (Truthy(M_1077)) {
V a_1081 = default;
a_1081 = GetC(M_1077, "arch", ref _ic1080[140]);
return ((V)((SEqS(a_1081, "floor") ? "floors" : (SEqS(a_1081, "light") ? "ceil" : ((SEqS(a_1081, "fence") || SEqS(a_1081, "ground")) ? "lawn" : (SEqS(a_1081, "ylight") ? "glow" : "walls"))))));
}
D_1078 = GetK(GetC(X_8, "CAT", ref _ic1080[141]), id_1075);
if (!(Truthy(D_1078))) {
return ((V)("furn"));
}
a_1079 = GetC(D_1078, "arch", ref _ic1080[142]);
if (SEqS(GetC(D_1078, "room", ref _ic1080[143]), "backyard")) {
return ((V)((Truthy(InvokeC(GAMES_51, "has", ref _mc1082[53], a_1079)) ? "games" : (Truthy(InvokeC(GARDEN_52, "has", ref _mc1082[52], a_1079)) ? "garden" : (Truthy(InvokeC(YGLOW_53, "has", ref _mc1082[51], a_1079)) ? "glow" : "patio")))));
}
if (Truthy(InvokeC(ELEC_49, "has", ref _mc1082[54], a_1079))) {
return ((V)("elec"));
}
if (Truthy((GetC(D_1078, "flat", ref _ic1080[144]) is var _t1083 && Truthy(_t1083) ? _t1083 : InvokeC(FLOORA_50, "has", ref _mc1082[55], a_1079)))) {
return ((V)("floors"));
}
if (Truthy(GetC(D_1078, "mount", ref _ic1080[145]))) {
return ((V)("walls"));
}
return ((V)("furn"));
return default;
}, 1, "", true), ref _ic56[146]);
SetC(X_8, "surfOk", Fn((V _arrowThis1092, int _argc1084, V id_1090, V rk_1091, V _a1088, V _a1089, V[] _rest1085) => {
MC[] _mc1095 = _mc;
IC[] _ic1094 = _ic;
V M_1093 = default;
M_1093 = GetK(GetC(X_8, "SURF", ref _ic1094[147]), id_1090);
return ((((!(!(Truthy(M_1093))) && !(Truthy(GetC(M_1093, "hidden", ref _ic1094[148])))) ? V.True : V.False) is var _t1096 && !Truthy(_t1096) ? _t1096 : InvokeC(InvokeC(X_8, "slotsOf", ref _mc1095[56], rk_1091), "includes", ref _mc1095[57], GetC(M_1093, "arch", ref _ic1094[149]))) is var _t1097 && !Truthy(_t1097) ? _t1097 : ((!(Truthy(GetC(M_1093, "only", ref _ic1094[150]))) || SEq(GetC(M_1093, "only", ref _ic1094[151]), rk_1091)) ? V.True : V.False));
return default;
}, 2, "", true), ref _ic56[152]);
SetC(X_8, "EXT2", ((V)(1D)), ref _ic56[153]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
