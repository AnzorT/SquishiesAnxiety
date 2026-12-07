// app/rig-look.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_app_rig_look_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(69);
_mc = NewMC(21);
_sh = new Shape[12];
_ln = new string[][] {
new string[] { "w", "col" },
new string[] { "id", "x", "y", "width", "height", "color-interpolation-filters" },
new string[] { "in", "result" },
new string[] { "type", "slope", "intercept" },
new string[] { "in", "operator", "radius", "result" },
new string[] { "flood-color" },
new string[] { "in2", "operator", "result" },
new string[] { "in" },
new string[] { "in" },
new string[] { "c", "k" },
new string[] { "apply", "lineOf", "WIDTH" },
new string[] { "configurable", "enumerable", "get", "set" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc221 = _mc;
IC[] _ic199 = _ic;
V NS_8 = default;
V WIDTH_9 = default;
V uid_10 = default;
V lineOf_11 = default;
V body_12 = default;
V mk_13 = default;
V filterFor_14 = default;
V paint_15 = default;
V apply_16 = default;
V App_17 = default;
V lookFor_18 = default;
V live_19 = default;
V alive_20 = default;
V track_21 = default;
V last_22 = default;
V rig_23 = default;
V wrap_24 = default;
if (_self1.IsNullish) _self1 = GlobalV;
lineOf_11 = Fn((V _self25, int _argc26, V key_32, V n_33, V _a30, V _a31, V[] _rest27) => {
IC[] _ic35 = _ic;
V c_34 = default;
if (_self25.IsNullish) _self25 = GlobalV;
c_34 = GetK((GetC(GV("window", ref _ic35[0]), "SQ_LOOK_LINES", ref _ic35[1]) is var _t36 && Truthy(_t36) ? _t36 : NewObj(0).V), key_32);
if ((!(Truthy(c_34)) || !(Truthy(GetK(WIDTH_9, n_33))))) {
return V.Null;
}
return Lit(ref _sh[0], _ln[0], GetK(WIDTH_9, n_33), (SEqN(n_33, 4D) ? GetI(c_34, 1) : GetI(c_34, 0)));
return default;
}, 2, "lineOf", false);
body_12 = Fn((V _self37, int _argc38, V I_44, V _a41, V _a42, V _a43, V[] _rest39) => {
IC[] _ic47 = _ic;
V sh_45 = default;
V g_46 = default;
if (_self37.IsNullish) _self37 = GlobalV;
sh_45 = (I_44 is var _t48 && !Truthy(_t48) ? _t48 : GetC(I_44, "shadow", ref _ic47[2]));
g_46 = (Truthy((sh_45 is var _t49 && !Truthy(_t49) ? _t49 : GetC(sh_45, "parentNode", ref _ic47[4]))) ? GetC(sh_45, "nextElementSibling", ref _ic47[3]) : V.Null);
return (Truthy((g_46 is var _t50 && !Truthy(_t50) ? _t50 : (SEqS(GetC(g_46, "tagName", ref _ic47[5]), "g") ? V.True : V.False))) ? g_46 : V.Null);
return default;
}, 1, "body", false);
mk_13 = Fn((V _self51, int _argc52, V tag_58, V attrs_59, V parent_60, V _a57, V[] _rest53) => {
MC[] _mc64 = _mc;
IC[] _ic63 = _ic;
V e_61 = default;
V a_62 = default;
if (_self51.IsNullish) _self51 = GlobalV;
e_61 = InvokeC(GV("document", ref _ic63[6]), "createElementNS", ref _mc64[0], NS_8, tag_58);
{
foreach (V _k65 in ForInKeys(attrs_59)) {
a_62 = _k65;
InvokeC(e_61, "setAttribute", ref _mc64[1], a_62, GetK(attrs_59, a_62));
}
}
if (Truthy(parent_60)) {
InvokeC(parent_60, "appendChild", ref _mc64[2], e_61);
}
return e_61;
return default;
}, 3, "mk", false);
filterFor_14 = Fn((V _self66, int _argc67, V g_73, V _a70, V _a71, V _a72, V[] _rest68) => {
MC[] _mc81 = _mc;
IC[] _ic79 = _ic;
V f_74 = default;
V svg_75 = default;
V defs_76 = default;
V a_77 = default;
V m_78 = default;
if (_self66.IsNullish) _self66 = GlobalV;
f_74 = GetC(g_73, "__sqLook", ref _ic79[7]);
if (Truthy((f_74 is var _t80 && !Truthy(_t80) ? _t80 : GetC(f_74, "isConnected", ref _ic79[8])))) {
return f_74;
}
svg_75 = GetC(g_73, "ownerSVGElement", ref _ic79[9]);
defs_76 = (InvokeC(svg_75, "querySelector", ref _mc81[3], ((V)("defs"))) is var _t82 && Truthy(_t82) ? _t82 : InvokeC(svg_75, "insertBefore", ref _mc81[5], InvokeC(GV("document", ref _ic79[10]), "createElementNS", ref _mc81[4], NS_8, ((V)("defs"))), GetC(svg_75, "firstChild", ref _ic79[11])));
f_74 = Call(mk_13, V.Undef, ((V)("filter")), Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("sqlook").N(PreInc(ref uid_10, 1D)).End())), ((V)("-15%")), ((V)("-15%")), ((V)("130%")), ((V)("130%")), ((V)("sRGB"))), defs_76);
a_77 = Call(mk_13, V.Undef, ((V)("feComponentTransfer")), Lit(ref _sh[2], _ln[2], ((V)("SourceAlpha")), ((V)("a"))), f_74);
Call(mk_13, V.Undef, ((V)("feFuncA")), Lit(ref _sh[3], _ln[3], ((V)("linear")), ((V)("2.5")), ((V)("-0.5"))), a_77);
SetC(f_74, "__m", Call(mk_13, V.Undef, ((V)("feMorphology")), Lit(ref _sh[4], _ln[4], ((V)("a")), ((V)("dilate")), ((V)("0.8")), ((V)("d"))), f_74), ref _ic79[12]);
SetC(f_74, "__c", Call(mk_13, V.Undef, ((V)("feFlood")), Lit(ref _sh[5], _ln[5], ((V)("#3f2f26"))), f_74), ref _ic79[13]);
Call(mk_13, V.Undef, ((V)("feComposite")), Lit(ref _sh[6], _ln[6], ((V)("d")), ((V)("in")), ((V)("o"))), f_74);
m_78 = Call(mk_13, V.Undef, ((V)("feMerge")), NewObj(0).V, f_74);
Call(mk_13, V.Undef, ((V)("feMergeNode")), Lit(ref _sh[7], _ln[7], ((V)("o"))), m_78);
Call(mk_13, V.Undef, ((V)("feMergeNode")), Lit(ref _sh[8], _ln[8], ((V)("SourceGraphic"))), m_78);
SetC(g_73, "__sqLook", f_74, ref _ic79[14]);
return f_74;
return default;
}, 1, "filterFor", false);
paint_15 = Fn((V _self83, int _argc84, V ctrl_90, V key_91, V n_92, V _a89, V[] _rest85) => {
MC[] _mc100 = _mc;
IC[] _ic98 = _ic;
V I_93 = default;
V g_94 = default;
V L_95 = default;
V f_96 = default;
V own_97 = default;
if (_self83.IsNullish) _self83 = GlobalV;
I_93 = (ctrl_90 is var _t99 && !Truthy(_t99) ? _t99 : GetC(ctrl_90, "_I", ref _ic98[15]));
g_94 = Call(body_12, V.Undef, I_93);
if (!(Truthy(g_94))) {
return (false ? V.True : V.False);
}
L_95 = Call(lineOf_11, V.Undef, key_91, n_92);
if (!(Truthy(L_95))) {
SetC(GetC(g_94, "style", ref _ic98[16]), "filter", ((V)("")), ref _ic98[17]);
return (true ? V.True : V.False);
}
f_96 = Call(filterFor_14, V.Undef, g_94);
InvokeC(GetC(f_96, "__m", ref _ic98[19]), "setAttribute", ref _mc100[6], ((V)("radius")), GetC(L_95, "w", ref _ic98[18]));
InvokeC(GetC(f_96, "__c", ref _ic98[21]), "setAttribute", ref _mc100[7], ((V)("flood-color")), GetC(L_95, "col", ref _ic98[20]));
own_97 = InvokeC(g_94, "getAttribute", ref _mc100[8], ((V)("filter")));
if (SEqS(own_97, "none")) {
own_97 = ((V)(""));
}
SetC(GetC(g_94, "style", ref _ic98[23]), "filter", ((V)(JsStrBuf.Begin().S((Truthy(own_97) ? JsStrBuf.Begin().V(own_97).S(" ").End() : "")).S("url(#").V(GetC(f_96, "id", ref _ic98[22])).S(")").End())), ref _ic98[24]);
return (true ? V.True : V.False);
return default;
}, 3, "paint", false);
apply_16 = Fn((V _self101, int _argc102, V ctrl_108, V key_109, V n_110, V _a107, V[] _rest103) => {
IC[] _ic112 = _ic;
V tries_111 = default;
if (_self101.IsNullish) _self101 = GlobalV;
if (!(Truthy(ctrl_108))) {
return default;
}
SetC(ctrl_108, "__sqLookN", n_110, ref _ic112[25]);
tries_111 = ((V)(0D));
Call(Named(go_121 => Fn((V _self113, int _argc114, V _a116, V _a117, V _a118, V _a119, V[] _rest115) => {
IC[] _ic120 = _ic;
if (_self113.IsNullish) _self113 = GlobalV;
if (!SEq(GetC(ctrl_108, "__sqLookN", ref _ic120[26]), n_110)) {
return default;
}
if ((!(Truthy(Call(paint_15, V.Undef, ctrl_108, key_109, n_110))) && (PreInc(ref tries_111, 1D) < 270D))) {
Call(GV("setTimeout", ref _ic120[27]), V.Undef, go_121.v, ((V)(30D)));
}
return default;
}, 0, "go", false)), V.Undef);
return default;
}, 3, "apply", false);
lookFor_18 = Fn((V _self122, int _argc123, V key_129, V _a126, V _a127, V _a128, V[] _rest124) => {
MC[] _mc133 = _mc;
IC[] _ic131 = _ic;
V L_130 = default;
if (_self122.IsNullish) _self122 = GlobalV;
L_130 = (GetC(App_17, "state", ref _ic131[28]) is var _t132 && !Truthy(_t132) ? _t132 : GetC(GetC(App_17, "state", ref _ic131[29]), "looks", ref _ic131[30]));
if (((!(Truthy(L_130)) || !(Truthy(GetC(L_130, "keys", ref _ic131[31])))) || LtN(InvokeC(GetC(L_130, "keys", ref _ic131[32]), "indexOf", ref _mc133[9], key_129), 0D))) {
return ((V)(0D));
}
return (Truthy((GetC(L_130, "over", ref _ic131[35]) is var _t134 && !Truthy(_t134) ? _t134 : (!GetK(GetC(L_130, "over", ref _ic131[36]), key_129).IsNullish ? V.True : V.False))) ? GetK(GetC(L_130, "over", ref _ic131[33]), key_129) : GetC(L_130, "n", ref _ic131[34]));
return default;
}, 1, "lookFor", false);
alive_20 = Fn((V _self135, int _argc136, V r_142, V _a139, V _a140, V _a141, V[] _rest137) => {
IC[] _ic144 = _ic;
V I_143 = default;
if (_self135.IsNullish) _self135 = GlobalV;
I_143 = GetC(GetC(r_142, "c", ref _ic144[37]), "_I", ref _ic144[38]);
return ((!(!(Truthy(I_143))) ? V.True : V.False) is var _t146 && !Truthy(_t146) ? _t146 : ((!(Truthy(GetC(I_143, "shadow", ref _ic144[39]))) ? V.True : V.False) is var _t145 && Truthy(_t145) ? _t145 : GetC(GetC(I_143, "shadow", ref _ic144[40]), "isConnected", ref _ic144[41])));
return default;
}, 1, "alive", false);
track_21 = Fn((V _self147, int _argc148, V ctrl_154, V key_155, V _a152, V _a153, V[] _rest149) => {
MC[] _mc166 = _mc;
if (_self147.IsNullish) _self147 = GlobalV;
if ((!(Truthy(ctrl_154)) || !(Truthy(key_155)))) {
return default;
}
live_19 = InvokeC(live_19, "filter", ref _mc166[10], Fn((V _self156, int _argc157, V r_163, V _a160, V _a161, V _a162, V[] _rest158) => {
IC[] _ic164 = _ic;
if (_self156.IsNullish) _self156 = GlobalV;
return ((!SEq(GetC(r_163, "c", ref _ic164[42]), ctrl_154) ? V.True : V.False) is var _t165 && !Truthy(_t165) ? _t165 : Call(alive_20, V.Undef, r_163));
return default;
}, 1, "", false));
PushC(live_19, ref _mc166[11], Lit(ref _sh[9], _ln[9], ctrl_154, key_155));
Call(apply_16, V.Undef, ctrl_154, key_155, Call(lookFor_18, V.Undef, key_155));
return default;
}, 2, "track", false);
wrap_24 = Fn((V _self167, int _argc168, V R_174, V _a171, V _a172, V _a173, V[] _rest169) => {
MC[] _mc179 = _mc;
IC[] _ic176 = _ic;
V mount_175 = default;
if (_self167.IsNullish) _self167 = GlobalV;
if (Truthy((((!(Truthy(R_174)) ? V.True : V.False) is var _t177 && Truthy(_t177) ? _t177 : GetC(R_174, "__sqLook", ref _ic176[43])) is var _t178 && Truthy(_t178) ? _t178 : (!string.Equals(Typeof(GetC(R_174, "mount", ref _ic176[44])), "function") ? V.True : V.False)))) {
return R_174;
}
if (string.Equals(Typeof(GetC(R_174, "setLook", ref _ic176[45])), "function")) {
try {
InvokeC(R_174, "setLook", ref _mc179[12], ((V)(0D)));
} catch (System.Exception _ex180) {
V e_181 = default;
e_181 = Caught(_ex180);
InvokeC(GV("console", ref _ic176[46]), "error", ref _mc179[13], ((V)("[RigLook]")), e_181);
}
}
mount_175 = GetC(R_174, "mount", ref _ic176[47]);
SetC(R_174, "mount", Fn((V _self182, int _argc183, V host_189, V key_190, V o_191, V _a188, V[] _rest184) => {
MC[] _mc194 = _mc;
IC[] _ic195 = _ic;
V c_193 = default;
if (_self182.IsNullish) _self182 = GlobalV;
V _arguments192 = Arguments(_argc183, host_189, key_190, o_191, _a188, _rest184);
c_193 = InvokeC(mount_175, "apply", ref _mc194[14], _self182, _arguments192);
try {
if (!(Truthy((o_191 is var _t196 && !Truthy(_t196) ? _t196 : (!GetC(o_191, "look", ref _ic195[48]).IsNullish ? V.True : V.False))))) {
Call(track_21, V.Undef, c_193, key_190);
}
} catch (System.Exception _ex197) {
V e_198 = default;
e_198 = Caught(_ex197);
InvokeC(GV("console", ref _ic195[49]), "error", ref _mc194[15], ((V)("[RigLook]")), e_198);
}
return c_193;
return default;
}, 3, "", false), ref _ic176[50]);
SetC(R_174, "__sqLook", (true ? V.True : V.False), ref _ic176[51]);
return R_174;
return default;
}, 1, "wrap", false);
if (Truthy(GetC(GV("window", ref _ic199[52]), "RigLook", ref _ic199[53]))) {
return default;
}
NS_8 = ((V)("http://www.w3.org/2000/svg"));
WIDTH_9 = NewObj(3).Put("2", ((V)(0.6))).Put("3", ((V)(1D))).Put("4", ((V)(1D))).V;
uid_10 = ((V)(0D));
SetC(GV("window", ref _ic199[54]), "RigLook", Lit(ref _sh[10], _ln[10], apply_16, lineOf_11, WIDTH_9), ref _ic199[55]);
App_17 = GetC(GV("window", ref _ic199[56]), "SquishApp", ref _ic199[57]);
if (!(Truthy(App_17))) {
return default;
}
live_19 = Arr();
last_22 = ((V)(""));
InvokeC(App_17, "on", ref _mc221[19], ((V)("state")), Fn((V _self200, int _argc201, V _a203, V _a204, V _a205, V _a206, V[] _rest202) => {
MC[] _mc211 = _mc;
IC[] _ic208 = _ic;
V now_207 = default;
if (_self200.IsNullish) _self200 = GlobalV;
now_207 = InvokeC(GV("JSON", ref _ic208[61]), "stringify", ref _mc211[16], ((GetC(App_17, "state", ref _ic208[58]) is var _t209 && !Truthy(_t209) ? _t209 : GetC(GetC(App_17, "state", ref _ic208[59]), "looks", ref _ic208[60])) is var _t210 && Truthy(_t210) ? _t210 : V.Null));
if (SEq(now_207, last_22)) {
return default;
}
last_22 = now_207;
live_19 = InvokeC(live_19, "filter", ref _mc211[17], alive_20);
InvokeC(live_19, "forEach", ref _mc211[18], Fn((V _self212, int _argc213, V r_219, V _a216, V _a217, V _a218, V[] _rest214) => {
IC[] _ic220 = _ic;
if (_self212.IsNullish) _self212 = GlobalV;
Call(apply_16, V.Undef, GetC(r_219, "c", ref _ic220[62]), GetC(r_219, "k", ref _ic220[63]), Call(lookFor_18, V.Undef, GetC(r_219, "k", ref _ic220[64])));
return default;
}, 1, "", false));
return default;
}, 0, "", false));
rig_23 = GetC(GV("window", ref _ic199[65]), "RiveRig", ref _ic199[66]);
try {
Object_defineProperty(GV("window", ref _ic199[67]), ((V)("RiveRig")), Lit(ref _sh[11], _ln[11], (true ? V.True : V.False), (true ? V.True : V.False), Fn((V _self222, int _argc223, V _a225, V _a226, V _a227, V _a228, V[] _rest224) => {
if (_self222.IsNullish) _self222 = GlobalV;
return rig_23;
return default;
}, 0, "get", false), Fn((V _self229, int _argc230, V R_236, V _a233, V _a234, V _a235, V[] _rest231) => {
if (_self229.IsNullish) _self229 = GlobalV;
rig_23 = Call(wrap_24, V.Undef, R_236);
return default;
}, 1, "set", false)));
if (Truthy(rig_23)) {
Call(wrap_24, V.Undef, rig_23);
}
} catch (System.Exception _ex237) {
V e_238 = default;
e_238 = Caught(_ex237);
InvokeC(GV("console", ref _ic199[68]), "error", ref _mc221[20], ((V)("[RigLook]")), e_238);
}
return default;
}, 0, "", false), V.Undef);
        }
    }
}
