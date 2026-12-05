// house-cx.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_cx_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(391);
_mc = NewMC(538);
_sh = new Shape[393];
_ln = new string[][] {
new string[] { "breathe", "look", "blend" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy", "hap", "smile", "open", "mw", "wide", "sq", "frown" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "frown", "sqz", "hap", "smile", "wide", "open", "mw" },
new string[] { "frown", "wide", "open", "mw", "sq", "pitch" },
new string[] { "pitch", "lean", "sq", "lift", "close" },
new string[] { "pitch", "lean", "sq", "lift" },
new string[] { "pitch", "lean", "lift", "sq", "close" },
new string[] { "spin", "wag", "tsw", "sq" },
new string[] { "spin", "sq", "wag", "tsw" },
new string[] { "spin", "wag", "tsw", "sq" },
new string[] { "x", "tilt", "sq", "lean", "lift" },
new string[] { "x", "tilt", "sq", "lean" },
new string[] { "x", "tilt", "sq", "lean", "lift" },
new string[] { "armR", "lean", "tilt", "sq" },
new string[] { "armR", "lean", "tilt" },
new string[] { "armR", "lean", "tilt", "sq" },
new string[] { "lean", "footR", "armL", "armR", "sq", "lift", "tilt" },
new string[] { "lean", "footR", "armL", "armR", "sq", "tilt" },
new string[] { "footR", "lean", "lift", "sq", "tilt", "armL", "armR" },
new string[] { "lx", "ly", "pitch", "sqz", "smile", "hap" },
new string[] { "armR", "lx", "ly", "htilt", "wide", "open", "mw", "sqz" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "armR", "armL", "hRx", "hRy", "hLy", "hap", "smile", "sqz", "open", "mw", "htilt", "wide", "lx" },
new string[] { "next", "blend" },
new string[] { "lift", "sq" },
new string[] { "wide", "open", "mw", "lift", "sq", "armL", "armR", "lx", "ly" },
new string[] { "armL", "armR", "ly", "lx" },
new string[] { "sq" },
new string[] { "hLx", "hRx", "sqz", "tilt" },
new string[] { "hLx", "hRx", "tilt" },
new string[] { "puff", "open" },
new string[] { "puff", "open" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "open", "sqz", "ly", "lx" },
new string[] { "sqz", "hap", "smile", "open", "mw", "wide", "tilt" },
new string[] { "next", "blend" },
new string[] { "lift" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "footR", "armL", "armR" },
new string[] { "sq", "armL", "armR" },
new string[] { "next", "blend" },
new string[] { "lift", "wd", "sk", "sit", "footL", "sq" },
new string[] { "wd", "sk", "lift", "sq", "armL", "armR" },
new string[] { "x", "tilt", "sqz", "smile", "hap" },
new string[] { "x", "tilt", "sqz" },
new string[] { "x", "tilt", "sqz" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "next", "blend" },
new string[] { "pitch", "ly", "sq", "lean", "armR", "tilt" },
new string[] { "lx", "ly", "pitch", "wide" },
new string[] { "htilt", "lx" },
new string[] { "armR", "pitch", "ly", "lx", "sq", "lean", "tilt", "wide", "open", "mw", "htilt", "sqz" },
new string[] { "sqz" },
new string[] { "armR", "htilt", "close", "smile", "open", "wide", "mw" },
new string[] { "armL", "armR", "htilt", "close", "blush", "hap", "smile" },
new string[] { "sq", "tilt" },
new string[] { "sq", "tilt" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "next", "blend" },
new string[] { "fly", "away", "ret" },
new string[] { "fly", "away", "ret" },
new string[] { "fly", "away", "ret" },
new string[] { "fly", "away", "ret" },
new string[] { "fly", "away", "ret" },
new string[] { "breathe" },
new string[] { "sq" },
new string[] { "sit", "sk" },
new string[] { "breathe" },
new string[] { "aim", "roll" },
new string[] { "aim", "toss" },
new string[] { "aim", "toss" },
new string[] { "sq", "lift", "pitch", "lx", "ly", "smile", "hap", "armL", "armR", "hLx", "hLy", "hRx", "hRy", "footL", "footR", "lean", "tilt", "x", "open", "mw", "puff", "htilt", "close", "wide", "sqz", "turn", "spin", "tongue", "winkL", "winkR", "frown" },
new string[] { "lx", "ly" },
new string[] { "armR", "lx", "ly", "htilt", "lean" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "open", "mw", "tongue", "close" },
new string[] { "armL", "armR", "hap", "smile", "open" },
new string[] { "hLx", "hRx" },
new string[] { "hLx", "hRx" },
new string[] { "pitch", "ly", "sq", "armL", "armR", "smile", "hap" },
new string[] { "pitch", "sq", "lift", "open" },
new string[] { "open" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "lx", "htilt" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "pitch", "ly", "lx", "sq", "puff" },
new string[] { "tongue" },
new string[] { "tongue", "sq" },
new string[] { "tongue", "sq" },
new string[] { "pitch", "sq", "close" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "pitch", "ly", "close", "smile" },
new string[] { "smile", "hap", "sqz" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift", "wide", "open" },
new string[] { "pitch", "ly", "armL", "armR", "smile" },
new string[] { "sqz", "smile" },
new string[] { "hRx", "hRy" },
new string[] { "hRx", "hRy" },
new string[] { "tilt", "hLx" },
new string[] { "tilt", "hLx" },
new string[] { "hLy", "hRy", "armL", "armR", "ly" },
new string[] { "winkR" },
new string[] { "winkR", "sqz", "smile", "hap" },
new string[] { "armL", "pitch", "ly", "lx", "wide" },
new string[] { "hLy", "sq" },
new string[] { "armL", "lean", "tilt", "lx", "ly" },
new string[] { "wide", "open", "mw", "puff" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "open", "lx", "ly", "pitch" },
new string[] { "pitch", "ly", "armR", "armL", "smile", "hap" },
new string[] { "hRy", "armR" },
new string[] { "hRy", "armR" },
new string[] { "sqz" },
new string[] { "hRy", "armR", "sq", "wide" },
new string[] { "hRy", "armR", "sq", "ly", "pitch", "open", "mw" },
new string[] { "sqz", "hap", "smile", "open", "mw", "wide" },
new string[] { "ly", "pitch", "hRy", "armR" },
new string[] { "ly", "pitch", "wide" },
new string[] { "puff", "open", "mw" },
new string[] { "armL" },
new string[] { "armL" },
new string[] { "lean", "pitch", "close", "sqz", "puff" },
new string[] { "hLy", "tilt" },
new string[] { "hLy", "tilt" },
new string[] { "armL", "lx" },
new string[] { "close", "wide", "puff" },
new string[] { "pitch", "close", "smile", "hap", "puff" },
new string[] { "armR", "hRy", "hRx", "ly", "pitch", "hap", "smile", "open", "wide" },
new string[] { "lx", "ly", "pitch" },
new string[] { "footR" },
new string[] { "footR" },
new string[] { "armL", "armR", "close" },
new string[] { "wide" },
new string[] { "lean", "pitch", "lx", "ly", "wide", "sq" },
new string[] { "hLx", "hRx" },
new string[] { "hLx", "hRx" },
new string[] { "armL", "armR", "sqz", "smile", "hap" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "sq", "lift", "armL", "armR", "open", "hap", "wide" },
new string[] { "sq", "lift" },
new string[] { "tilt", "lift", "x" },
new string[] { "tilt", "lift", "x" },
new string[] { "lift", "sq" },
new string[] { "spin" },
new string[] { "spin", "lift", "sq", "hap" },
new string[] { "sq" },
new string[] { "wd", "sk", "fm", "dk", "dkx", "armL", "armR", "smile", "hap", "close" },
new string[] { "armL", "armR", "hLy", "hRy", "sq", "sqz" },
new string[] { "armL", "armR", "hLy", "hRy", "open", "hap" },
new string[] { "footL", "footR", "sq" },
new string[] { "footL", "footR", "sq" },
new string[] { "lean", "pitch" },
new string[] { "pitch", "close", "wd", "lean", "smile" },
new string[] { "armL", "armR", "open" },
new string[] { "armL", "armR", "sqz", "hap", "smile", "lx", "ly" },
new string[] { "dk", "dkx" },
new string[] { "dkx", "lx" },
new string[] { "dkx", "lx" },
new string[] { "dk", "dkx", "lx", "ly", "smile" },
new string[] { "armR", "armL", "smile", "hap", "open" },
new string[] { "htilt", "lean", "x", "open" },
new string[] { "htilt", "lean", "x", "open" },
new string[] { "close", "open", "mw" },
new string[] { "open" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "pitch", "ly", "armL", "hLy", "open", "mw", "close", "sq", "lean" },
new string[] { "winkL" },
new string[] { "armL", "hLx", "hLy", "lx", "winkL", "smile", "hap", "htilt" },
new string[] { "sq" },
new string[] { "spin" },
new string[] { "spin", "armL", "sq", "hap", "open" },
new string[] { "sq" },
new string[] { "x", "footL", "footR", "tilt", "armL" },
new string[] { "pitch", "ly", "sq", "close" },
new string[] { "armL", "pitch", "ly", "sq", "close", "smile" },
new string[] { "armL", "armR", "smile", "hap", "pitch", "ly" },
new string[] { "pitch", "sq", "lift" },
new string[] { "pitch", "sq", "lift" },
new string[] { "sqz", "lean", "pitch", "ly" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "hRy", "open", "hap" },
new string[] { "armR", "sq", "lift" },
new string[] { "armR", "sq", "lift" },
new string[] { "winkR" },
new string[] { "armR", "hRx", "hRy", "lx", "winkR", "smile", "open" },
new string[] { "armR", "armL", "hLy", "hRy", "hLx", "lift", "sq", "open", "wide", "hap" },
new string[] { "sq", "armR", "lift", "wide" },
new string[] { "sq", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "lift", "sq" },
new string[] { "spin" },
new string[] { "spin", "sq", "hap" },
new string[] { "pitch", "ly", "armL", "armR", "wide" },
new string[] { "lx", "ly" },
new string[] { "lx", "ly" },
new string[] { "lx", "turn" },
new string[] { "lx", "turn", "wide" },
new string[] { "tilt", "x", "sqz" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x", "sq", "sqz" },
new string[] { "wide", "open", "mw", "pitch" },
new string[] { "armL", "armR", "lx" },
new string[] { "armL", "armR", "smile", "hap" },
new string[] { "footL", "footR", "sq" },
new string[] { "footL", "footR", "x", "armL", "armR", "sq", "tilt" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift", "armL", "armR" },
new string[] { "lift", "sq" },
new string[] { "x", "tilt", "lift", "sq", "armL", "armR" },
new string[] { "footR", "armR" },
new string[] { "x", "footR", "tilt", "armR" },
new string[] { "footL", "armL" },
new string[] { "x", "footL", "tilt", "armL" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR" },
new string[] { "sq", "lift", "footL", "footR", "armL", "armR", "open" },
new string[] { "sq" },
new string[] { "footL", "footR", "x", "armL", "armR", "sqz" },
new string[] { "footL", "footR", "x", "sqz" },
new string[] { "lift", "sq" },
new string[] { "spin" },
new string[] { "spin", "armL", "armR", "sq", "lift" },
new string[] { "sq" },
new string[] { "armL", "armR", "hLy", "tilt", "x", "footR", "winkR", "smile", "open", "hap" },
new string[] { "winkR" },
new string[] { "pitch", "ly", "armR", "armL", "wide" },
new string[] { "lx", "x" },
new string[] { "lx", "x" },
new string[] { "sq", "lift", "sqz" },
new string[] { "armR", "hRx", "lean", "sq", "open", "mw" },
new string[] { "armR", "hRx", "lean" },
new string[] { "lean", "lx", "ly" },
new string[] { "x", "lean", "hRx", "wide", "open" },
new string[] { "pitch", "ly", "armL", "armR", "lean", "tilt" },
new string[] { "puff", "open", "mw" },
new string[] { "puff" },
new string[] { "hLx", "tilt" },
new string[] { "hLx", "tilt" },
new string[] { "armL", "ly", "lx", "pitch" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "sq", "pitch", "lift", "winkL", "lx", "ly", "tongue" },
new string[] { "hRx", "armR", "sq" },
new string[] { "hRx", "armR" },
new string[] { "winkL", "wide", "lx", "ly", "tongue", "pitch" },
new string[] { "frown", "sqz", "hap", "smile" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "frown", "htilt", "lx" },
new string[] { "turn", "lx", "htilt" },
new string[] { "turn", "lx", "ly", "htilt", "tilt" },
new string[] { "ball", "bball", "bocce", "bag", "shoe", "disc", "stone" },
new string[] { "pitch", "lift", "close", "sq" },
new string[] { "ly", "pitch", "wide", "lean" },
new string[] { "lift", "close", "sq", "pitch" },
new string[] { "sq", "lift", "armL", "armR", "pitch", "wide", "footL", "footR" },
new string[] { "tilt", "x", "sq" },
new string[] { "lift", "sq", "tilt" },
new string[] { "sq", "lift" },
new string[] { "x", "tilt", "footL" },
new string[] { "x", "tilt", "footR" },
new string[] { "armL", "armR", "lift", "sq", "sqz", "hap", "smile", "wide", "open" },
new string[] { "armL", "armR", "wide", "open", "lift" },
new string[] { "armR", "hRy", "lift", "sq", "open" },
new string[] { "lift", "sq" },
new string[] { "armR", "pitch", "ly", "sq" },
new string[] { "hRy", "armR", "sq" },
new string[] { "hRy", "armR", "sq" },
new string[] { "armL", "armR", "sq", "lift", "footL", "footR", "sqz" },
new string[] { "armL", "armR", "sq", "lift", "ly", "pitch", "sqz" },
new string[] { "sq", "ly", "pitch", "wide" },
new string[] { "lift", "sq", "footL", "footR" },
new string[] { "armR", "hRy" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "armR", "ly", "pitch", "tongue", "sqz" },
new string[] { "tongue", "smile", "hap" },
new string[] { "pitch", "ly", "armL", "armR", "lean" },
new string[] { "sq", "lift", "winkL", "pitch", "lx" },
new string[] { "lx" },
new string[] { "sq", "lift", "pitch", "lx", "ly", "winkL" },
new string[] { "hLx", "hRx", "tilt" },
new string[] { "hLx", "hRx", "tilt" },
new string[] { "hLx", "hRx", "tilt" },
new string[] { "hLx", "hRx", "tilt", "sqz" },
new string[] { "lx", "ly", "lean", "wide", "sqz", "tongue" },
new string[] { "lift", "armL", "armR", "sq", "footL", "footR", "pitch", "ly", "tilt" },
new string[] { "armL", "armR", "footL", "footR", "lift", "tilt", "pitch", "ly", "sqz" },
new string[] { "sqz" },
new string[] { "footL", "footR", "tilt" },
new string[] { "footL", "footR", "tilt" },
new string[] { "hap", "smile", "open" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "armR", "hRy", "hap", "smile", "open" },
new string[] { "lx", "htilt" },
new string[] { "lx", "htilt" },
new string[] { "lx", "ly", "pitch", "htilt" },
new string[] { "armL", "armR", "lift", "footL", "footR", "tilt" },
new string[] { "sq" },
new string[] { "lift", "sq", "footL", "footR", "armL", "armR", "lean" },
new string[] { "sq", "lift", "footL", "footR", "armL", "armR", "lean" },
new string[] { "sq", "lift", "pitch" },
new string[] { "x", "tilt", "lean", "footL" },
new string[] { "x", "tilt", "lean", "footR" },
new string[] { "sq" },
new string[] { "lift", "sq", "armL", "armR", "hLy", "hRy", "footL", "footR" },
new string[] { "sq", "lift", "armL", "armR", "hLy", "hRy", "footL", "footR", "open", "wide", "hap" },
new string[] { "sq", "lift", "armL", "armR", "pitch" },
new string[] { "sq", "pitch" },
new string[] { "lift", "pitch", "lean", "sq", "open", "wide" },
new string[] { "pitch" },
new string[] { "lift", "pitch", "lean", "footL", "armL", "armR" },
new string[] { "armR", "lean", "footL", "sq", "sqz", "open" },
new string[] { "armR", "lean", "lx", "ly", "sqz", "sq" },
new string[] { "lx", "ly", "wide", "open" },
new string[] { "footL", "lean" },
new string[] { "winkL", "tongue" },
new string[] { "armR" },
new string[] { "armR" },
new string[] { "lx", "ly", "htilt", "winkL", "tongue" },
new string[] { "armR", "pitch", "ly" },
new string[] { "armR", "hRy", "lean" },
new string[] { "armR", "hRy" },
new string[] { "hLy", "armL", "ly" },
new string[] { "armL", "ly" },
new string[] { "armR", "hRx", "lean", "x" },
new string[] { "armR", "hRx", "lean", "x" },
new string[] { "armR", "hRy", "lift", "sq", "lean" },
new string[] { "armR", "hRy", "lift", "sq", "open", "wide" },
new string[] { "turn", "lean", "lx", "ly" },
new string[] { "armR", "lean", "turn", "sq", "open" },
new string[] { "armR", "lean", "turn" },
new string[] { "sq", "lift", "close", "sqz", "wide" },
new string[] { "sq", "lift", "close", "sqz", "armL", "armR", "hLy", "hRy" },
new string[] { "lx", "turn", "ly" },
new string[] { "lx", "turn", "ly" },
new string[] { "armL", "lean", "sq" },
new string[] { "armR", "lean" },
new string[] { "armR", "lean", "lx", "ly" },
new string[] { "lx", "ly" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift", "footL", "footR", "armL", "armR", "x", "tilt" },
new string[] { "sq", "lift" },
new string[] { "footL", "tilt" },
new string[] { "lift", "sq" },
new string[] { "spin" },
new string[] { "spin", "lift", "sq", "hap" },
new string[] { "sq" },
new string[] { "lift", "sq" },
new string[] { "sq", "lift", "footR", "armL", "armR", "x" },
new string[] { "sq" },
new string[] { "pitch", "ly", "sq", "armR" },
new string[] { "sq", "lift", "pitch", "ly", "armL", "armR" },
new string[] { "armL", "armR", "footL", "footR", "tilt", "x" },
new string[] { "lx" },
new string[] { "pitch", "ly", "sq", "wide", "lx" },
new string[] { "sq", "lift" },
new string[] { "pitch", "ly" },
new string[] { "armR", "turn", "lean", "open" },
new string[] { "armR", "turn", "lean", "lx" },
new string[] { "lx", "ly" },
new string[] { "turn", "lean", "lx", "ly" },
new string[] { "armL", "armR", "lift", "sq", "wide", "open" },
new string[] { "sq", "lift" },
new string[] { "sq", "sqz", "hap", "smile" },
new string[] { "lift", "sq" },
new string[] { "cBuild", "CX", "ST0" }
};
SetC(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()), ref _ic[1]);
PushC(GetC(G("window"), "HouseCreatures", ref _ic[390]), ref _mc[537], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
MC[] _mc1076 = _mc;
IC[] _ic1049 = _ic;
V R_10 = default;
V REST_11 = default;
V TL_12 = default;
V BEAT_13 = default;
V hand_14 = default;
V both_15 = default;
V SIDE_16 = default;
V SIT0_17 = default;
V PROF_18 = default;
V BB_19 = default;
V ICON_20 = default;
V o_21 = default;
V sitdown_22 = default;
V standup_23 = default;
V gnd_24 = default;
V rside_25 = default;
V G_26 = default;
V facing_27 = default;
V ss_28 = default;
V cl_29 = default;
V r2_30 = default;
V shade_31 = default;
V ci_32 = default;
V pa_33 = default;
V lerp_34 = default;
V okp_35 = default;
V BATH0_36 = default;
V K_37 = default;
V ST0_38 = default;
V S0_39 = default;
V hold_40 = default;
V flyF_41 = default;
V g0_42 = default;
V mid_43 = default;
V hx_44 = default;
V mixC_45 = default;
V push_46 = default;
V cheer_47 = default;
V frown_48 = default;
V COM_49 = default;
V kickCore_50 = default;
V kickMove_51 = default;
V BW0_52 = default;
V BWB_53 = default;
V DS0_54 = default;
V DSB_55 = default;
V PLATE_56 = default;
V SPONGE_57 = default;
V dishProp_58 = default;
V GR0_59 = default;
V GRB_60 = default;
V TONGS_61 = default;
V PATTY_62 = default;
V grillProp_63 = default;
V TW0_64 = default;
V TWB_65 = default;
V TOAST_66 = default;
V toastMove_67 = default;
V POB_68 = default;
V SP0_69 = default;
V SPB_70 = default;
V splashIn_71 = default;
V splashOut_72 = default;
V shellMove_73 = default;
V PF0_74 = default;
V PFB_75 = default;
V MIC_76 = default;
V micProp_77 = default;
V DJ0_78 = default;
V DJB_79 = default;
V phoneProp_80 = default;
V PB0_81 = default;
V PBB_82 = default;
V DC0_83 = default;
V DCB_84 = default;
V HK0_85 = default;
V HKB_86 = default;
V PADDLE_87 = default;
V PPAD_88 = default;
V puckProp_89 = default;
V BL0_90 = default;
V BLB_91 = default;
V cueProp_92 = default;
V ICX_93 = default;
V GOB_94 = default;
V goalProp_95 = default;
V KP0_96 = default;
V dive_97 = default;
V KPB_98 = default;
V keepProp_99 = default;
V HPB_100 = default;
V hoopProp_101 = default;
V GF0_102 = default;
V GFB_103 = default;
V golfProp_104 = default;
V DMU_105 = default;
V DMB_106 = default;
V AGB_107 = default;
V tossB_108 = default;
V aimB_109 = default;
V tossProp_110 = default;
V PG0_111 = default;
V PGB_112 = default;
V TTB_113 = default;
V HSB_114 = default;
V hopProp_115 = default;
V TU0_116 = default;
V TUB_117 = default;
V FRB_118 = default;
V frisbeeProp_119 = default;
V CX_120 = default;
V cBuild_121 = default;
if (_self2.IsNullish) _self2 = GlobalV;
hold_40 = Fn((V _self122, int _argc123, V B_129, V ord_130, V BK_131, V X_132, V[] _rest124) => {
MC[] _mc149 = _mc;
IC[] _ic150 = _ic;
V t_136 = default;
V v_137 = default;
V bt_138 = default;
V rec_139 = default;
V st_140 = default;
V sig_133 = default;
V gaps_134 = default;
V ex_135 = default;
if (_self122.IsNullish) _self122 = GlobalV;
sig_133 = (_argc123 > 4 ? _rest124[0] : V.Undef);
gaps_134 = (_argc123 > 5 ? _rest124[1] : V.Undef);
ex_135 = (_argc123 > 6 ? _rest124[2] : V.Undef);
t_136 = Call(TL_12, V.Undef, B_129);
v_137 = NewObj(0).V;
InvokeC(Call(K_37, V.Undef, B_129), "forEach", ref _mc149[0], Fn((V _arrowThis148, int _argc141, V p_147, V _a144, V _a145, V _a146, V[] _rest142) => {
return SetK(v_137, p_147, GetK(B_129, p_147));
}, 1, "", true));
InvokeC(t_136, "to", ref _mc149[1], ((V)(10D)), v_137);
SetC(t_136, "B", Call(o_21, V.Undef, REST_11, B_129), ref _ic150[2]);
bt_138 = Arr();
rec_139 = NewObj(0).V;
InvokeC(ord_130, "forEach", ref _mc149[4], Fn((V _arrowThis159, int _argc151, V n_157, V i_158, V _a155, V _a156, V[] _rest152) => {
MC[] _mc161 = _mc;
IC[] _ic162 = _ic;
V a_160 = default;
InvokeC(t_136, "wait", ref _mc161[2], GetIdx(gaps_134, (ToNum(i_158) % ToNum(GetLen(gaps_134)))));
a_160 = GetC(t_136, "t", ref _ic162[3]);
if (SEqS(n_157, "sig")) {
if (!(Truthy(sig_133))) {
return default;
}
Call(sig_133, V.Undef, t_136);
} else {
if (Truthy(GetK(BK_131, n_157))) {
InvokeK(BK_131, n_157, t_136, X_132, rec_139);
} else {
if (Truthy(GetK(BEAT_13, n_157))) {
InvokeK(BEAT_13, n_157, t_136);
} else {
return default;
}
}
}
PushC(bt_138, ref _mc161[3], Arr(n_157, a_160, GetC(t_136, "t", ref _ic162[4])));
return default;
}, 2, "", true));
InvokeC(t_136, "wait", ref _mc149[5], ((V)(800D)));
st_140 = InvokeC(t_136, "out", ref _mc149[6], Call(o_21, V.Undef, Lit(ref _sh[0], _ln[0], ((V)(0.5)), (false ? V.True : V.False), ((V)(420D))), (ex_135 is var _t163 && Truthy(_t163) ? _t163 : NewObj(0).V)), (true ? V.True : V.False));
SetC(st_140, "beats", bt_138, ref _ic150[5]);
SetC(st_140, "rec", rec_139, ref _ic150[6]);
return st_140;
return default;
}, 7, "hold", false);
cheer_47 = Fn((V _self164, int _argc165, V t_171, V X_172, V ex_173, V _a170, V[] _rest166) => {
MC[] _mc181 = _mc;
IC[] _ic177 = _ic;
V B_174 = default;
V L_175 = default;
V Q_176 = default;
if (_self164.IsNullish) _self164 = GlobalV;
B_174 = GetC(t_171, "B", ref _ic177[7]);
L_175 = (GetC(B_174, "lift", ref _ic177[8]) is var _t178 && Truthy(_t178) ? _t178 : ((V)(0D)));
Q_176 = (GetC(B_174, "sq", ref _ic177[9]) is var _t179 && Truthy(_t179) ? _t179 : ((V)(0D)));
InvokeC(t_171, "to", ref _mc181[7], ((V)(260D)), Call(o_21, V.Undef, Lit(ref _sh[1], _ln[1], ((V)(150D)), ((V)(150D)), ((V)(0D)), ((V)(0D)), ((V)((-4D))), ((V)((-4D))), ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(1D)), ((V)(0.4)), ((V)((ToNum(Q_176) - 0.04))), ((V)(0D))), (ex_173 is var _t180 && Truthy(_t180) ? _t180 : NewObj(0).V), GetC(X_172, "cheer", ref _ic177[10])), ((V)("o")));
if (Truthy(GetC(X_172, "cheerFx", ref _ic177[11]))) {
InvokeSpread(t_171, "fx", new ArrBuilder().Spread(GetC(X_172, "cheerFx", ref _ic177[12])).V);
} else {
InvokeC(t_171, "fx", ref _mc181[8], ((V)("spark")), ((V)("head")), ((V)(3D)));
}
Invoke(InvokeC(InvokeC(InvokeC(t_171, "to", ref _mc181[9], ((V)(150D)), Lit(ref _sh[6], _ln[6], Add(L_175, ((V)(5D))), ((V)((ToNum(Q_176) - 0.08)))), ((V)("o"))), "to", ref _mc181[10], ((V)(170D)), Lit(ref _sh[5], _ln[5], L_175, Add(Q_176, ((V)(0.06)))), ((V)("i"))), "to", ref _mc181[11], ((V)(150D)), Lit(ref _sh[4], _ln[4], Q_176), ((V)("o"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[2], _ln[2], ((V)(130D)), ((V)(165D))), Lit(ref _sh[3], _ln[3], ((V)(165D)), ((V)(130D))), ((V)("io")));
return InvokeC(t_171, "back", ref _mc181[12], ((V)(420D)));
return default;
}, 3, "cheer", false);
frown_48 = Fn((V _self182, int _argc183, V t_189, V _a186, V _a187, V _a188, V[] _rest184) => {
MC[] _mc195 = _mc;
IC[] _ic192 = _ic;
V B_190 = default;
V Q_191 = default;
if (_self182.IsNullish) _self182 = GlobalV;
B_190 = GetC(t_189, "B", ref _ic192[13]);
Q_191 = (GetC(B_190, "sq", ref _ic192[14]) is var _t193 && Truthy(_t193) ? _t193 : ((V)(0D)));
Invoke(InvokeC(InvokeC(InvokeC(t_189, "to", ref _mc195[13], ((V)(240D)), Lit(ref _sh[10], _ln[10], ((V)(0.5)), ((V)(0.6)), ((V)(0.3)), ((V)(0.5)), Add(Q_191, ((V)(0.05))), ((V)((ToNum((GetC(B_190, "pitch", ref _ic192[15]) is var _t194 && Truthy(_t194) ? _t194 : ((V)(0D)))) - 0.1)))), ((V)("o"))), "wait", ref _mc195[14], ((V)(600D))), "to", ref _mc195[15], ((V)(260D)), Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0.6)), ((V)(0.8)), ((V)(1D)), ((V)(0D)), ((V)(0.25)), ((V)(1D))), ((V)("o"))), "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[7], _ln[7], Add(Q_191, ((V)(0.03)))), Lit(ref _sh[8], _ln[8], Q_191), ((V)("o")));
return InvokeC(t_189, "back", ref _mc195[16], ((V)(380D)));
return default;
}, 1, "frown", false);
kickCore_50 = Fn((V _self196, int _argc197, V t_203, V X_204, V _a201, V _a202, V[] _rest198) => {
MC[] _mc209 = _mc;
IC[] _ic207 = _ic;
V ks_205 = default;
V hit_206 = default;
if (_self196.IsNullish) _self196 = GlobalV;
ks_205 = (GetC(X_204, "ks", ref _ic207[16]) is var _t208 && Truthy(_t208) ? _t208 : ((V)("foot")));
hit_206 = V.Undef;
if (SEqS(ks_205, "head")) {
InvokeC(InvokeC(t_203, "to", ref _mc209[17], ((V)(300D)), Lit(ref _sh[12], _ln[12], ((V)(0.12)), ((V)((-1D))), ((V)(0.08)), ((V)((-0.6)))), ((V)("io"))), "to", ref _mc209[18], ((V)(140D)), Lit(ref _sh[11], _ln[11], ((V)((-0.34))), ((V)(1.6)), ((V)((-0.06))), ((V)(2.4)), ((V)(1D))), ((V)("o")));
hit_206 = GetC(t_203, "t", ref _ic207[17]);
InvokeC(InvokeC(t_203, "fx", ref _mc209[19], ((V)("spark")), ((V)("head")), ((V)(3D))), "to", ref _mc209[20], ((V)(260D)), Lit(ref _sh[13], _ln[13], ((V)(0D)), ((V)(0.4)), ((V)(0D)), ((V)(0.04)), ((V)(0D))), ((V)("io")));
} else {
if (SEqS(ks_205, "tail")) {
InvokeC(InvokeC(t_203, "to", ref _mc209[21], ((V)(320D)), Lit(ref _sh[15], _ln[15], ((V)((-40D))), ((V)(0.06)), ((V)((-20D))), ((V)((-0.6)))), ((V)("io"))), "to", ref _mc209[22], ((V)(220D)), Lit(ref _sh[14], _ln[14], ((V)(150D)), ((V)(34D)), ((V)(1D)), ((V)((-0.04)))), ((V)("o")));
hit_206 = ((V)((ToNum(GetC(t_203, "t", ref _ic207[18])) - 80D)));
InvokeC(InvokeC(t_203, "fx", ref _mc209[23], ((V)("splash")), ((V)("body")), ((V)(2D))), "to", ref _mc209[24], ((V)(420D)), Lit(ref _sh[16], _ln[16], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
} else {
if (SEqS(ks_205, "body")) {
InvokeC(InvokeC(t_203, "to", ref _mc209[25], ((V)(320D)), Lit(ref _sh[18], _ln[18], ((V)((-1.6))), ((V)((-6D))), ((V)(0.1)), ((V)((-0.8)))), ((V)("io"))), "to", ref _mc209[26], ((V)(150D)), Lit(ref _sh[17], _ln[17], ((V)(2.4)), ((V)(8D)), ((V)((-0.08))), ((V)(1.4)), ((V)(2D))), ((V)("o")));
hit_206 = GetC(t_203, "t", ref _ic207[19]);
InvokeC(InvokeC(t_203, "fx", ref _mc209[27], ((V)("dust")), ((V)("belly")), ((V)(3D))), "to", ref _mc209[28], ((V)(300D)), Lit(ref _sh[19], _ln[19], ((V)(0D)), ((V)(0D)), ((V)(0.04)), ((V)(0D)), ((V)(0D))), ((V)("i")));
} else {
if (SEqS(ks_205, "flip")) {
InvokeC(InvokeC(t_203, "to", ref _mc209[29], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-2D)))), Lit(ref _sh[21], _ln[21], ((V)(70D)), ((V)((-0.8))), ((V)((-3D))))), ((V)("io"))), "to", ref _mc209[30], ((V)(150D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(4D))), Lit(ref _sh[20], _ln[20], ((V)(18D)), ((V)(1.2)), ((V)(4D)), ((V)((-0.04))))), ((V)("o")));
hit_206 = GetC(t_203, "t", ref _ic207[20]);
InvokeC(t_203, "to", ref _mc209[31], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[22], _ln[22], ((V)(20D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
} else {
InvokeC(InvokeC(t_203, "to", ref _mc209[32], ((V)(300D)), Lit(ref _sh[24], _ln[24], ((V)((-1D))), ((V)(0.4)), ((V)(50D)), ((V)(4D)), ((V)(0.06)), ((V)((-2D)))), ((V)("io"))), "to", ref _mc209[33], ((V)(130D)), Lit(ref _sh[23], _ln[23], ((V)(1.4)), ((V)(3.6)), ((V)(10D)), ((V)(64D)), ((V)((-0.05))), ((V)(1.4)), ((V)(3D))), ((V)("o")));
hit_206 = ((V)((ToNum(GetC(t_203, "t", ref _ic207[21])) - 30D)));
InvokeC(InvokeC(t_203, "fx", ref _mc209[34], ((V)("dust")), ((V)("footR")), ((V)(3D))), "to", ref _mc209[35], ((V)(280D)), Lit(ref _sh[25], _ln[25], ((V)(0D)), ((V)(0.3)), ((V)(0D)), ((V)(0.03)), ((V)(0D)), ((V)(20D)), ((V)(20D))), ((V)("io")));
}
}
}
}
return hit_206;
return default;
}, 2, "kickCore", false);
kickMove_51 = Fn((V _self210, int _argc211, V X_217, V _a214, V _a215, V _a216, V[] _rest212) => {
MC[] _mc222 = _mc;
IC[] _ic221 = _ic;
V t_218 = default;
V hit_219 = default;
V st_220 = default;
if (_self210.IsNullish) _self210 = GlobalV;
t_218 = Call(TL_12, V.Undef, REST_11);
SetC(t_218, "B", Call(o_21, V.Undef, REST_11), ref _ic221[22]);
InvokeC(t_218, "to", ref _mc222[36], ((V)(320D)), Lit(ref _sh[26], _ln[26], ((V)(0.7)), ((V)(0.6)), ((V)((-0.1))), ((V)(0.3)), ((V)(0.8)), ((V)(0.5))), ((V)("io")));
hit_219 = Call(kickCore_50, V.Undef, t_218, X_217);
InvokeC(InvokeC(t_218, "to", ref _mc222[37], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-15D)))), Lit(ref _sh[27], _ln[27], ((V)(118D)), ((V)(0.9)), ((V)((-0.3))), ((V)(6D)), ((V)(0.5)), ((V)(0.3)), ((V)(0.6)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc222[38], ((V)(700D)));
InvokeC(InvokeC(InvokeC(t_218, "to", ref _mc222[39], ((V)(240D)), Call(o_21, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(150D)), ((V)(150D)), ((V)(0D)), ((V)((-4D))), ((V)((-4D))), ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0.4))), GetC(X_217, "cheer", ref _ic221[23])), ((V)("o"))), "to", ref _mc222[40], ((V)(140D)), Lit(ref _sh[29], _ln[29], ((V)(4D)), ((V)((-0.06)))), ((V)("o"))), "to", ref _mc222[41], ((V)(160D)), Lit(ref _sh[28], _ln[28], ((V)(0D)), ((V)(0.05))), ((V)("i")));
InvokeC(t_218, "back", ref _mc222[42], ((V)(420D)));
st_220 = InvokeC(t_218, "out", ref _mc222[43], Lit(ref _sh[31], _ln[31], ((V)("idle")), ((V)(180D))));
SetC(st_220, "hit", hit_219, ref _ic221[24]);
return st_220;
return default;
}, 1, "kickMove", false);
dishProp_58 = Fn((V _self223, int _argc224, V st_230, V _a227, V _a228, V _a229, V[] _rest225) => {
IC[] _ic232 = _ic;
V R0_231 = default;
if (_self223.IsNullish) _self223 = GlobalV;
R0_231 = GetC(st_230, "rec", ref _ic232[25]);
return Fn((V _arrowThis241, int _argc233, V I_239, V tt_240, V _a237, V _a238, V[] _rest234) => {
MC[] _mc267 = _mc;
IC[] _ic256 = _ic;
V W_242 = default;
V f0_243 = default;
double tl_244 = 0;
V gx_245 = default;
V gy_246 = default;
V sx_247 = default;
double sy_248 = 0;
V Sk_249 = default;
V done_250 = default;
V cur_251 = default;
V last_252 = default;
V scr_253 = default;
V dirt_254 = default;
JsStrBuf h_255 = null;
W_242 = GetC(I_239, "W", ref _ic256[26]);
if (((!(Truthy(W_242)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_242, "pawL", ref _ic256[27]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_242, "pawR", ref _ic256[28])))))) {
return ((V)(""));
}
f0_243 = Call(facing_27, V.Undef, I_239);
if (LtN(f0_243, 0.02)) {
return ((V)(""));
}
tl_244 = (ToNum(tt_240) % ToNum(GetC(st_230, "loop", ref _ic256[29])));
{ Tup _t257 = CallT(g0_42, V.Undef, I_239).Listed();
gx_245 = _t257.Get(0);
gy_246 = _t257.Get(1);
}
sx_247 = Add(Call(rside_25, V.Undef, I_239, gx_245), ((V)(4D)));
sy_248 = (ToNum(gy_246) - 22D);
Sk_249 = (GetC(R0_231, "st", ref _ic256[30]) is var _t258 && Truthy(_t258) ? _t258 : Arr());
done_250 = GetLen(InvokeC(Sk_249, "filter", ref _mc267[44], Fn((V _arrowThis266, int _argc259, V q_265, V _a262, V _a263, V _a264, V[] _rest260) => {
return (Ge(((V)(tl_244)), GetI(q_265, 1)) ? V.True : V.False);
}, 1, "", true)));
cur_251 = InvokeC(Sk_249, "find", ref _mc267[45], Fn((V _arrowThis275, int _argc268, V q_274, V _a271, V _a272, V _a273, V[] _rest269) => {
return ((Ge(((V)(tl_244)), GetI(q_274, 0)) && Lt(((V)(tl_244)), Add(GetI(q_274, 1), ((V)(500D))))) ? V.True : V.False);
}, 1, "", true));
last_252 = ((V)(0D));
InvokeC(Sk_249, "forEach", ref _mc267[46], Fn((V _arrowThis283, int _argc276, V q_282, V _a279, V _a280, V _a281, V[] _rest277) => {
if (Ge(((V)(tl_244)), GetI(q_282, 1))) {
last_252 = GetI(q_282, 1);
}
return default;
}, 1, "", true));
scr_253 = ((V)(0D));
InvokeC((GetC(R0_231, "sc", ref _ic256[31]) is var _t296 && Truthy(_t296) ? _t296 : Arr()), "forEach", ref _mc267[47], Fn((V _arrowThis295, int _argc284, V _a286, V _a287, V _a288, V _a289, V[] _rest285) => {
V a_292 = default;
V b_294 = default;
{ V _t290 = ListOf(_a286);
{ V _t291 = GetIdx(_t290, 0D);
a_292 = _t291; }
{ V _t293 = GetIdx(_t290, 1D);
b_294 = _t293; }
}
if ((Gt(b_294, last_252) && LtN(a_292, tl_244))) {
scr_253 = Add(scr_253, Call(cl_29, V.Undef, ((V)(((Min(tl_244, ToNum(b_294)) - Max(ToNum(a_292), ToNum(last_252))) / (ToNum(b_294) - ToNum(a_292))))), ((V)(0D)), ((V)(1D))));
}
return default;
}, 1, "", true));
dirt_254 = Call(cl_29, V.Undef, ((V)((1D - (ToNum(scr_253) * 0.75)))), ((V)(0D)), ((V)(1D)));
h_255 = JsStrBuf.Local("");
{
double i_297 = 0;
i_297 = 0D;
while (true) {
if (!(Lt(((V)(i_297)), done_250))) break;
h_255.V(Call(G_26, V.Undef, sx_247, ((V)((sy_248 - (i_297 * 1.8)))), ((V)(0D)), ((V)(2.3)), Call(PLATE_56, V.Undef, ((V)(0D)))));
i_297++;
}
}
if (Truthy((cur_251 is var _t299 && !Truthy(_t299) ? _t299 : (Lt(((V)(tl_244)), GetI(cur_251, 1)) ? V.True : V.False)))) {
V u_300 = default;
u_300 = Call(ss_28, V.Undef, ((V)(((tl_244 - ToNum(GetI(cur_251, 0))) / (ToNum(GetI(cur_251, 1)) - ToNum(GetI(cur_251, 0)))))));
h_255.V(Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetI(GetC(W_242, "pawL", ref _ic256[32]), 0), sx_247, u_300), Call(lerp_34, V.Undef, ((V)((ToNum(GetI(GetC(W_242, "pawL", ref _ic256[33]), 1)) - 1D))), ((V)((sy_248 - (ToNum(done_250) * 1.8)))), u_300), ((V)(0D)), ((V)(2.3)), Call(PLATE_56, V.Undef, ((V)(0D))), f0_243));
} else {
V fi_301 = default;
fi_301 = (Truthy(cur_251) ? Call(ss_28, V.Undef, ((V)((((tl_244 - ToNum(GetI(cur_251, 1))) - 200D) / 300D)))) : ((V)(1D)));
if (GtN(fi_301, 0.02)) {
h_255.V(Call(G_26, V.Undef, GetI(GetC(W_242, "pawL", ref _ic256[34]), 0), ((V)((ToNum(GetI(GetC(W_242, "pawL", ref _ic256[35]), 1)) - 1D))), ((V)((-8D))), ((V)((2.3 * (0.6 + (0.4 * ToNum(fi_301)))))), Call(PLATE_56, V.Undef, dirt_254), ((V)((ToNum(f0_243) * ToNum(fi_301))))));
}
}
return ((V)(JsStrBuf.Begin().S(h_255.Str).V(Call(G_26, V.Undef, GetI(GetC(W_242, "pawR", ref _ic256[36]), 0), ((V)((ToNum(GetI(GetC(W_242, "pawR", ref _ic256[37]), 1)) - 1D))), ((V)(10D)), ((V)(2.1)), SPONGE_57, f0_243)).End()));
return default;
}, 2, "", true);
return default;
}, 1, "dishProp", false);
grillProp_63 = Fn((V _self302, int _argc303, V st_309, V _a306, V _a307, V _a308, V[] _rest304) => {
IC[] _ic313 = _ic;
V R0_310 = default;
double TL0_311 = 0;
double an_312 = 0;
if (_self302.IsNullish) _self302 = GlobalV;
R0_310 = GetC(st_309, "rec", ref _ic313[38]);
TL0_311 = (13D * 1.75);
an_312 = (((-14D) * System.Math.PI) / 180D);
return Fn((V _arrowThis322, int _argc314, V I_320, V tt_321, V _a318, V _a319, V[] _rest315) => {
MC[] _mc343 = _mc;
IC[] _ic333 = _ic;
V W_323 = default;
V f0_324 = default;
double tl_325 = 0;
V p_326 = default;
Tup tip_327 = default;
V gy_328 = default;
V ck_329 = default;
V sv_330 = default;
V fl_331 = default;
V h_332 = default;
W_323 = GetC(I_320, "W", ref _ic333[39]);
if ((!(Truthy(W_323)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_323, "pawR", ref _ic333[40])))))) {
return ((V)(""));
}
f0_324 = Call(facing_27, V.Undef, I_320);
if (LtN(f0_324, 0.02)) {
return ((V)(""));
}
tl_325 = (ToNum(tt_321) % ToNum(GetC(st_309, "loop", ref _ic333[41])));
p_326 = GetC(W_323, "pawR", ref _ic333[42]);
tip_327 = new Tup(Add(GetI(p_326, 0), ((V)((TL0_311 * FdLibm.Cos(an_312))))), Add(GetI(p_326, 1), ((V)((TL0_311 * FdLibm.Sin(an_312))))));
gy_328 = Add(GetI(p_326, 1), ((V)(5D)));
ck_329 = Call(cl_29, V.Undef, ((V)((tl_325 / (ToNum(GetC(st_309, "loop", ref _ic333[43])) * 0.8)))), ((V)(0D)), ((V)(1D)));
sv_330 = InvokeC((GetC(R0_310, "sv", ref _ic333[44]) is var _t342 && Truthy(_t342) ? _t342 : Arr()), "find", ref _mc343[48], Fn((V _arrowThis341, int _argc334, V q_340, V _a337, V _a338, V _a339, V[] _rest335) => {
return ((Ge(((V)(tl_325)), GetI(q_340, 0)) && Lt(((V)(tl_325)), Add(GetI(q_340, 1), ((V)(300D))))) ? V.True : V.False);
}, 1, "", true));
fl_331 = InvokeC((GetC(R0_310, "fl", ref _ic333[45]) is var _t352 && Truthy(_t352) ? _t352 : Arr()), "find", ref _mc343[49], Fn((V _arrowThis351, int _argc344, V a_350, V _a347, V _a348, V _a349, V[] _rest345) => {
return ((Ge(((V)(tl_325)), a_350) && Lt(((V)(tl_325)), Add(a_350, ((V)(800D))))) ? V.True : V.False);
}, 1, "", true));
h_332 = Call(G_26, V.Undef, Add(tip_327.Get(0), ((V)(12D))), gy_328, ((V)(0D)), ((V)(2D)), Call(PATTY_62, V.Undef, ((V)((ToNum(ck_329) * 0.8)))), f0_324);
if (Truthy(sv_330)) {
h_332 = Add(h_332, Call(G_26, V.Undef, tip_327.Get(0), Add(tip_327.Get(1), ((V)(0.6))), ((V)(0D)), ((V)(2D)), Call(PATTY_62, V.Undef, ((V)(1D))), f0_324));
} else {
if (!fl_331.IsNullish) {
double u_353 = 0;
u_353 = ((tl_325 - ToNum(fl_331)) / 800D);
h_332 = Add(h_332, Call(G_26, V.Undef, Add(tip_327.Get(0), ((V)(1D))), ((V)((ToNum(Call(lerp_34, V.Undef, Add(tip_327.Get(1), ((V)(1D))), gy_328, ((V)(u_353)))) - (FdLibm.Sin((System.Math.PI * u_353)) * 16D)))), ((V)((360D * ToNum(Call(ss_28, V.Undef, ((V)(u_353))))))), ((V)(2D)), Call(PATTY_62, V.Undef, ck_329), f0_324));
} else {
h_332 = Add(h_332, Call(G_26, V.Undef, Add(tip_327.Get(0), ((V)(1D))), gy_328, ((V)(0D)), ((V)(2D)), Call(PATTY_62, V.Undef, ck_329), f0_324));
}
}
return Add(Call(G_26, V.Undef, GetI(p_326, 0), GetI(p_326, 1), ((V)((-14D))), ((V)(1.75)), TONGS_61, f0_324), h_332);
return default;
}, 2, "", true);
return default;
}, 1, "grillProp", false);
toastMove_67 = Fn((V _self354, int _argc355, V X_361, V _a358, V _a359, V _a360, V[] _rest356) => {
MC[] _mc366 = _mc;
IC[] _ic365 = _ic;
V t_362 = default;
V c_363 = default;
V st_364 = default;
if (_self354.IsNullish) _self354 = GlobalV;
t_362 = Call(TL_12, V.Undef, TW0_64);
SetC(t_362, "B", Call(o_21, V.Undef, REST_11, TW0_64), ref _ic365[46]);
InvokeC(InvokeC(t_362, "to", ref _mc366[50], ((V)(90D)), Lit(ref _sh[33], _ln[33], ((V)(1D)), ((V)(0.5)), ((V)(0.5)), ((V)(4D)), ((V)((-0.08))), ((V)(90D)), ((V)(90D)), ((V)(0.9)), ((V)((-0.6)))), ((V)("o"))), "to", ref _mc366[51], ((V)(200D)), Lit(ref _sh[32], _ln[32], ((V)(0D)), ((V)(0.05))), ((V)("i")));
InvokeC(t_362, "to", ref _mc366[52], ((V)(260D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)((-11D)))), Lit(ref _sh[34], _ln[34], ((V)(56D)), ((V)(56D)), ((V)((-0.4))), ((V)(0.3)))), ((V)("io")));
c_363 = GetC(t_362, "t", ref _ic365[47]);
InvokeC(t_362, "to", ref _mc366[53], ((V)(120D)), Lit(ref _sh[35], _ln[35], ((V)(0.06))), ((V)("i")));
InvokeC(Invoke(t_362, "osc", ((V)(1000D)), ((V)(5D)), Lit(ref _sh[36], _ln[36], ((V)(12D)), ((V)((-6D))), ((V)(0.8)), ((V)(2D))), Lit(ref _sh[37], _ln[37], ((V)(6D)), ((V)((-12D))), ((V)((-2D)))), ((V)("l"))), "fx", ref _mc366[54], ((V)("sweat")), ((V)("head")), ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_362, "to", ref _mc366[55], ((V)(200D)), Lit(ref _sh[41], _ln[41], ((V)(0.8)), ((V)(0D)), ((V)(0D)), ((V)(0.3)), ((V)(0D)))), "to", ref _mc366[56], ((V)(160D)), Lit(ref _sh[40], _ln[40], ((V)(0D)), ((V)(0.4)), ((V)(0.45))), ((V)("o"))), "fx", ref _mc366[57], ((V)("gust")), ((V)("mouth")), ((V)(1D))), "to", ref _mc366[58], ((V)(200D)), Lit(ref _sh[39], _ln[39], ((V)(0.7)), ((V)(0D)))), "to", ref _mc366[59], ((V)(160D)), Lit(ref _sh[38], _ln[38], ((V)(0D)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc366[60], ((V)("gust")), ((V)("mouth")), ((V)(1D)));
InvokeC(InvokeC(InvokeC(t_362, "to", ref _mc366[61], ((V)(260D)), Call(o_21, V.Undef, Lit(ref _sh[42], _ln[42], ((V)(0.7)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(1D)), ((V)(0D)), ((V)(0D))), GetC(X_361, "cheer", ref _ic365[48])), ((V)("o"))), "fx", ref _mc366[62], ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc366[63], ((V)(300D)));
st_364 = InvokeC(t_362, "out", ref _mc366[64], Lit(ref _sh[43], _ln[43], ((V)("idle")), ((V)(160D))));
SetC(st_364, "prop", Fn((V _arrowThis375, int _argc367, V I_373, V tt_374, V _a371, V _a372, V[] _rest368) => {
IC[] _ic384 = _ic;
V W_376 = default;
double f0_377 = 0;
Tup m_378 = default;
V gx_379 = default;
Tup s0_380 = default;
V x_381 = default;
double y_382 = 0;
double r_383 = 0;
W_376 = GetC(I_373, "W", ref _ic384[49]);
if ((!(Truthy(W_376)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_376, "pawR", ref _ic384[50])))))) {
return ((V)(""));
}
f0_377 = Max(0.35, ToNum(Call(facing_27, V.Undef, I_373)));
m_378 = CallT(mid_43, V.Undef, W_376);
{ Tup _t385 = CallT(g0_42, V.Undef, I_373).Listed();
gx_379 = _t385.Get(0);
}
s0_380 = new Tup(Add(Call(rside_25, V.Undef, I_373, gx_379), ((V)(2D))), ((V)((ToNum(GetI(GetC(W_376, "pawR", ref _ic384[51]), 1)) - 8D))));
x_381 = m_378.Get(0);
y_382 = (ToNum(m_378.Get(1)) - 3D);
r_383 = 0D;
if (Lt(tt_374, c_363)) {
V u_386 = default;
u_386 = Call(cl_29, V.Undef, ((V)((ToNum(tt_374) / ToNum(c_363)))), ((V)(0D)), ((V)(1D)));
x_381 = Call(lerp_34, V.Undef, s0_380.Get(0), m_378.Get(0), u_386);
y_382 = (ToNum(Call(lerp_34, V.Undef, s0_380.Get(1), ((V)((ToNum(m_378.Get(1)) - 3D))), u_386)) - (FdLibm.Sin((System.Math.PI * ToNum(u_386))) * 24D));
r_383 = (400D * ToNum(u_386));
}
return Call(G_26, V.Undef, x_381, ((V)(y_382)), ((V)(r_383)), ((V)(2.6)), TOAST_66, ((V)(f0_377)));
return default;
}, 2, "", true), ref _ic365[52]);
return st_364;
return default;
}, 1, "toastMove", false);
splashIn_71 = Fn((V _self387, int _argc388, V B_394, V P_395, V _a392, V _a393, V[] _rest389) => {
MC[] _mc399 = _mc;
IC[] _ic398 = _ic;
V t_396 = default;
V v_397 = default;
if (_self387.IsNullish) _self387 = GlobalV;
t_396 = Call(TL_12, V.Undef, REST_11);
SetC(t_396, "B", Call(o_21, V.Undef, REST_11), ref _ic398[53]);
if (SEqS(GetC(P_395, "dn", ref _ic398[54]), "float")) {
InvokeC(InvokeC(t_396, "to", ref _mc399[65], ((V)(300D)), Lit(ref _sh[45], _ln[45], ((V)(6D)), ((V)((-0.04)))), ((V)("o"))), "to", ref _mc399[66], ((V)(500D)), Call(o_21, V.Undef, B_394, Lit(ref _sh[44], _ln[44], ((V)(0D)))), ((V)("s")));
} else {
InvokeC(InvokeC(InvokeC(InvokeC(t_396, "to", ref _mc399[67], ((V)(160D)), Lit(ref _sh[48], _ln[48], ((V)(0.12)), ((V)((-6D))), ((V)((-6D)))), ((V)("io"))), "to", ref _mc399[68], ((V)(240D)), Lit(ref _sh[47], _ln[47], ((V)(8D)), ((V)((-0.1))), ((V)(2.4)), ((V)(50D)), ((V)(50D))), ((V)("o"))), "to", ref _mc399[69], ((V)(220D)), Call(o_21, V.Undef, B_394, Lit(ref _sh[46], _ln[46], ((V)(0D)), Add((GetC(B_394, "sq", ref _ic398[55]) is var _t400 && Truthy(_t400) ? _t400 : ((V)(0D))), ((V)(0.1))))), ((V)("i"))), "fx", ref _mc399[70], ((V)("splash")), ((V)("body")), ((V)(7D)));
}
v_397 = NewObj(0).V;
InvokeC(Call(K_37, V.Undef, B_394), "forEach", ref _mc399[71], Fn((V _arrowThis408, int _argc401, V p_407, V _a404, V _a405, V _a406, V[] _rest402) => {
return SetK(v_397, p_407, GetK(B_394, p_407));
}, 1, "", true));
InvokeC(t_396, "to", ref _mc399[72], ((V)(220D)), v_397, ((V)("io")));
return InvokeC(t_396, "out", ref _mc399[73], Lit(ref _sh[49], _ln[49], ((V)("splash")), ((V)(180D))));
return default;
}, 2, "splashIn", false);
splashOut_72 = Fn((V _self409, int _argc410, V B_416, V _a413, V _a414, V _a415, V[] _rest411) => {
MC[] _mc420 = _mc;
IC[] _ic419 = _ic;
V t_417 = default;
V z_418 = default;
if (_self409.IsNullish) _self409 = GlobalV;
t_417 = Call(TL_12, V.Undef, B_416);
SetC(t_417, "B", Call(o_21, V.Undef, REST_11, B_416), ref _ic419[56]);
InvokeC(InvokeC(InvokeC(t_417, "to", ref _mc420[74], ((V)(300D)), Lit(ref _sh[51], _ln[51], ((V)(0.2)), ((V)(1D)), ((V)(1D)), ((V)((-0.04))), ((V)(60D)), ((V)(60D))), ((V)("io"))), "to", ref _mc420[75], ((V)(220D)), Lit(ref _sh[50], _ln[50], ((V)(8D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)((-0.08)))), ((V)("o"))), "fx", ref _mc420[76], ((V)("drop")), ((V)("body")), ((V)(5D)));
z_418 = NewObj(0).V;
InvokeC(Call(K_37, V.Undef, B_416), "forEach", ref _mc420[77], Fn((V _arrowThis428, int _argc421, V p_427, V _a424, V _a425, V _a426, V[] _rest422) => {
return SetK(z_418, p_427, (GetK(REST_11, p_427) is var _t429 && Truthy(_t429) ? _t429 : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_417, "to", ref _mc420[78], ((V)(240D)), Call(o_21, V.Undef, z_418, Lit(ref _sh[56], _ln[56], ((V)(0D)), ((V)(0.08)))), ((V)("i"))), "to", ref _mc420[79], ((V)(140D)), Lit(ref _sh[55], _ln[55], ((V)(0D))), ((V)("io"))), "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[53], _ln[53], ((V)(1.2)), ((V)(5D)), ((V)(0.8))), Lit(ref _sh[54], _ln[54], ((V)((-1.2))), ((V)((-5D))), ((V)(0.8))), ((V)("l"))), "fx", ref _mc420[80], ((V)("drop")), ((V)("body")), ((V)(6D))), "to", ref _mc420[81], ((V)(200D)), Lit(ref _sh[52], _ln[52], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8))), ((V)("o")));
InvokeC(t_417, "back", ref _mc420[82], ((V)(260D)));
return InvokeC(t_417, "out", ref _mc420[83], Lit(ref _sh[57], _ln[57], ((V)("idle")), ((V)(160D))));
return default;
}, 1, "splashOut", false);
shellMove_73 = Fn((V _self430, int _argc431, V X_437, V _a434, V _a435, V _a436, V[] _rest432) => {
MC[] _mc443 = _mc;
IC[] _ic442 = _ic;
V t_438 = default;
V g_439 = default;
V k_440 = default;
V st_441 = default;
if (_self430.IsNullish) _self430 = GlobalV;
t_438 = Call(TL_12, V.Undef, REST_11);
SetC(t_438, "B", Call(o_21, V.Undef, REST_11), ref _ic442[57]);
InvokeC(InvokeC(InvokeC(t_438, "to", ref _mc443[84], ((V)(300D)), Lit(ref _sh[59], _ln[59], ((V)(0.4)), ((V)(0.9)), ((V)((-0.16))), ((V)(0.5))), ((V)("io"))), "to", ref _mc443[85], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(10D))), Lit(ref _sh[58], _ln[58], ((V)((-0.42))), ((V)(1D)), ((V)(0.1)), ((V)(0.5)), ((V)(12D)), ((V)(2D)))), ((V)("io"))), "wait", ref _mc443[86], ((V)(160D)));
g_439 = GetC(t_438, "t", ref _ic442[58]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_438, "to", ref _mc443[87], ((V)(160D)), Lit(ref _sh[62], _ln[62], ((V)(0.3)))), "to", ref _mc443[88], ((V)(420D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-10D)))), Lit(ref _sh[61], _ln[61], ((V)(48D)), ((V)(0.08)), ((V)((-0.1))), ((V)(0.3)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(0.3)), ((V)(0.6)), ((V)(8D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc443[89], ((V)(500D))), "to", ref _mc443[90], ((V)(300D)), Lit(ref _sh[60], _ln[60], ((V)((-6D))), ((V)((-0.3)))), ((V)("io"))), "wait", ref _mc443[91], ((V)(300D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_438, "to", ref _mc443[92], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(3D)), ((V)((-16D)))), Lit(ref _sh[63], _ln[63], ((V)(112D)), ((V)((-12D))), ((V)(0.7)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(1D)))), ((V)("io"))), "fx", ref _mc443[93], ((V)("note")), ((V)("head")), ((V)(1D))), "wait", ref _mc443[94], ((V)(900D))), "fx", ref _mc443[95], ((V)("bubble")), ((V)("head")), ((V)(1D)));
InvokeC(t_438, "to", ref _mc443[96], ((V)(360D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)(3D))), Lit(ref _sh[64], _ln[64], ((V)(18D)), ((V)(18D)), ((V)(0D)), ((V)(0.4)), ((V)(0.7)), ((V)(1D)), ((V)(1D))), GetC(X_437, "cheer", ref _ic442[59])), ((V)("io")));
k_440 = GetC(t_438, "t", ref _ic442[60]);
Invoke(InvokeC(t_438, "fx", ref _mc443[97], ((V)("heart")), ((V)("head")), ((V)(2D))), "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[65], _ln[65], ((V)(0.04)), ((V)(2D))), Lit(ref _sh[66], _ln[66], ((V)(0D)), ((V)((-2D)))), ((V)("s")));
InvokeC(InvokeC(t_438, "to", ref _mc443[98], ((V)(140D)), Lit(ref _sh[68], _ln[68], ((V)(4D)), ((V)((-0.06)))), ((V)("o"))), "to", ref _mc443[99], ((V)(160D)), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)(0.05))), ((V)("i")));
InvokeC(t_438, "back", ref _mc443[100], ((V)(420D)));
st_441 = InvokeC(t_438, "out", ref _mc443[101], Lit(ref _sh[69], _ln[69], ((V)("idle")), ((V)(180D))));
SetC(st_441, "prop", Fn((V _arrowThis452, int _argc444, V I_450, V tt_451, V _a448, V _a449, V[] _rest445) => {
IC[] _ic459 = _ic;
V W_453 = default;
double f0_454 = 0;
Tup Bp_455 = default;
V x_456 = default;
V y_457 = default;
double op_458 = 0;
W_453 = GetC(I_450, "W", ref _ic459[61]);
if (((!(Truthy(W_453)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_453, "pawR", ref _ic459[62]))))) || Lt(tt_451, g_439))) {
return ((V)(""));
}
f0_454 = Max(0.3, ToNum(Call(facing_27, V.Undef, I_450)));
Bp_455 = (Truthy(Call(okp_35, V.Undef, GetC(W_453, "belly", ref _ic459[63]))) ? Tup.Of(GetC(W_453, "belly", ref _ic459[64])) : new Tup(((V)(50D)), ((V)(80D))));
x_456 = GetI(GetC(W_453, "pawR", ref _ic459[65]), 0);
y_457 = ((V)((ToNum(GetI(GetC(W_453, "pawR", ref _ic459[66]), 1)) - 2.5)));
op_458 = f0_454;
if (Gt(tt_451, k_440)) {
V u_460 = default;
u_460 = Call(ss_28, V.Undef, ((V)(((ToNum(tt_451) - ToNum(k_440)) / 600D))));
x_456 = Call(lerp_34, V.Undef, x_456, Bp_455.Get(0), u_460);
y_457 = Call(lerp_34, V.Undef, y_457, Bp_455.Get(1), u_460);
op_458 = (op_458 * (1D - ToNum(Call(ss_28, V.Undef, ((V)((((ToNum(tt_451) - ToNum(k_440)) - 400D) / 500D)))))));
}
return ((op_458 < 0.02) ? ((V)("")) : Call(G_26, V.Undef, x_456, y_457, ((V)((-10D))), ((V)(2.4)), (GetC(ICON_20, "shell", ref _ic459[67]) is var _t461 && Truthy(_t461) ? _t461 : GetC(ICON_20, "star", ref _ic459[68])), ((V)(op_458))));
return default;
}, 2, "", true), ref _ic442[69]);
return st_441;
return default;
}, 1, "shellMove", false);
puckProp_89 = Fn((V _self462, int _argc463, V st_469, V col_470, V pong_471, V _a468, V[] _rest464) => {
IC[] _ic474 = _ic;
V R0_472 = default;
V PD_473 = default;
if (_self462.IsNullish) _self462 = GlobalV;
R0_472 = GetC(st_469, "rec", ref _ic474[70]);
PD_473 = (Truthy(pong_471) ? Call(PPAD_88, V.Undef, col_470) : Call(PADDLE_87, V.Undef, col_470));
return Fn((V _arrowThis483, int _argc475, V I_481, V tt_482, V _a479, V _a480, V[] _rest476) => {
MC[] _mc509 = _mc;
IC[] _ic498 = _ic;
V W_484 = default;
double f0_485 = 0;
double tl_486 = 0;
V p_487 = default;
V HS_488 = default;
V h0_489 = default;
V h1_490 = default;
double Tm_491 = 0;
double FAR_492 = 0;
double T_493 = 0;
V d_494 = default;
double op_495 = 0;
double u_496 = 0;
JsStrBuf h_497 = null;
W_484 = GetC(I_481, "W", ref _ic498[71]);
if ((!(Truthy(W_484)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_484, "pawR", ref _ic498[72])))))) {
return ((V)(""));
}
f0_485 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_481)));
tl_486 = (ToNum(tt_482) % ToNum(GetC(st_469, "loop", ref _ic498[73])));
p_487 = GetC(W_484, "pawR", ref _ic498[74]);
HS_488 = InvokeC(InvokeC((GetC(R0_472, "h", ref _ic498[75]) is var _t508 && Truthy(_t508) ? _t508 : Arr()), "slice", ref _mc509[102]), "sort", ref _mc509[103], Fn((V _arrowThis507, int _argc499, V a_505, V b_506, V _a503, V _a504, V[] _rest500) => {
return ((V)((ToNum(a_505) - ToNum(b_506))));
}, 2, "", true));
h0_489 = V.Null;
h1_490 = V.Null;
InvokeC(HS_488, "forEach", ref _mc509[104], Fn((V _arrowThis517, int _argc510, V v_516, V _a513, V _a514, V _a515, V[] _rest511) => {
if (LeN(v_516, tl_486)) {
h0_489 = v_516;
} else {
if (h1_490.IsNullish) {
h1_490 = v_516;
}
}
return default;
}, 1, "", true));
Tm_491 = (Truthy(pong_471) ? 300D : 450D);
FAR_492 = (Truthy(pong_471) ? 34D : 30D);
T_493 = ((!h0_489.IsNullish && !h1_490.IsNullish) ? Min(Tm_491, ((ToNum(h1_490) - ToNum(h0_489)) / 2D)) : Tm_491);
d_494 = ((V)(5D));
op_495 = 1D;
if (!h0_489.IsNullish) {
d_494 = Call(lerp_34, V.Undef, ((V)(5D)), ((V)(FAR_492)), Call(ss_28, V.Undef, ((V)(((tl_486 - ToNum(h0_489)) / T_493)))));
}
if ((!h1_490.IsNullish && (tl_486 > (ToNum(h1_490) - T_493)))) {
d_494 = Call(lerp_34, V.Undef, ((V)(FAR_492)), ((V)(5D)), Call(ss_28, V.Undef, ((V)(((tl_486 - (ToNum(h1_490) - T_493)) / T_493)))));
}
if (((!h0_489.IsNullish && h1_490.IsNullish) && ((tl_486 - ToNum(h0_489)) > 1200D))) {
op_495 = (1D - ToNum(Call(ss_28, V.Undef, ((V)((((tl_486 - ToNum(h0_489)) - 1200D) / 300D))))));
}
u_496 = ((ToNum(d_494) - 5D) / (FAR_492 - 5D));
h_497 = JsStrBuf.Local("");
if ((op_495 > 0.02)) {
h_497.S("<g opacity=\"").V(Call(r2_30, V.Undef, ((V)(op_495)))).S("\">").V((Truthy(pong_471) ? Call(ci_32, V.Undef, Call(r2_30, V.Undef, Add(GetI(p_487, 0), d_494)), Call(r2_30, V.Undef, ((V)(((ToNum(GetI(p_487, 1)) - 2D) - (System.Math.Abs(FdLibm.Sin(((System.Math.PI * 2D) * u_496))) * 5D))))), ((V)(1.6)), ((V)("#ffffff")), ((V)("#c9cfdb"))) : ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_30, V.Undef, Add(GetI(p_487, 0), d_494))).S("\" cy=\"").V(Call(r2_30, V.Undef, Add(GetI(p_487, 1), ((V)(2.5))))).S("\" rx=\"4.2\" ry=\"1.6\" fill=\"#2a2a36\" stroke=\"#111\" stroke-width=\"0.3\"/>").End())))).S("</g>");
}
return ((V)(JsStrBuf.Begin().S(h_497.Str).V(Call(G_26, V.Undef, GetI(p_487, 0), GetI(p_487, 1), ((V)((Truthy(pong_471) ? (-20D) : 0D))), ((V)(2.4)), PD_473, ((V)(f0_485)))).End()));
return default;
}, 2, "", true);
return default;
}, 3, "puckProp", false);
cueProp_92 = Fn((V _self518, int _argc519, V st_525, V _a522, V _a523, V _a524, V[] _rest520) => {
if (_self518.IsNullish) _self518 = GlobalV;
return Fn((V _arrowThis534, int _argc526, V I_532, V tt_533, V _a530, V _a531, V[] _rest527) => {
MC[] _mc572 = _mc;
IC[] _ic551 = _ic;
V W_535 = default;
double f0_536 = 0;
double tl_537 = 0;
V a_538 = default;
V b_539 = default;
double dx_540 = 0;
double dy_541 = 0;
double d_542 = 0;
V s0_543 = default;
V tip_544 = default;
V L_545 = default;
JsStrBuf h_546 = null;
V S_547 = default;
V home_548 = default;
V bp_549 = default;
V op_550 = default;
W_535 = GetC(I_532, "W", ref _ic551[76]);
if (((!(Truthy(W_535)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_535, "pawR", ref _ic551[77]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_535, "pawL", ref _ic551[78])))))) {
return ((V)(""));
}
f0_536 = Max(0.35, ToNum(Call(facing_27, V.Undef, I_532)));
tl_537 = (ToNum(tt_533) % ToNum(GetC(st_525, "loop", ref _ic551[79])));
a_538 = GetC(W_535, "pawR", ref _ic551[80]);
b_539 = GetC(W_535, "pawL", ref _ic551[81]);
dx_540 = (ToNum(GetI(b_539, 0)) - ToNum(GetI(a_538, 0)));
dy_541 = (ToNum(GetI(b_539, 1)) - ToNum(GetI(a_538, 1)));
d_542 = Hypot(dx_540, dy_541);
if ((d_542 < 4D)) {
dx_540 = (-1D);
dy_541 = 0.2;
d_542 = Hypot(dx_540, dy_541);
}
dx_540 = (dx_540 / d_542);
dy_541 = (dy_541 / d_542);
s0_543 = Arr(((V)((ToNum(GetI(a_538, 0)) - (dx_540 * 16D)))), ((V)((ToNum(GetI(a_538, 1)) - (dy_541 * 16D)))));
tip_544 = Arr(Add(GetI(b_539, 0), ((V)((dx_540 * 14D)))), Add(GetI(b_539, 1), ((V)((dy_541 * 14D)))));
L_545 = Fn((V _arrowThis562, int _argc552, V p_558, V q_559, V c_560, V w_561, V[] _rest553) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(r2_30, V.Undef, GetI(p_558, 0))).S(" ").V(Call(r2_30, V.Undef, GetI(p_558, 1))).S("L").V(Call(r2_30, V.Undef, GetI(q_559, 0))).S(" ").V(Call(r2_30, V.Undef, GetI(q_559, 1))).S("\" stroke=\"").V(c_560).S("\" stroke-width=\"").V(w_561).S("\" stroke-linecap=\"round\"/>").End()));
}, 4, "", true);
h_546 = JsStrBuf.Local(JsStrBuf.Begin().S("<g opacity=\"").V(Call(r2_30, V.Undef, ((V)(f0_536)))).S("\">").V(Call(L_545, V.Undef, s0_543, tip_544, ((V)("#8a5a2c")), ((V)(2.6)))).V(Call(L_545, V.Undef, s0_543, tip_544, ((V)("#c98a52")), ((V)(1.7)))).V(Call(L_545, V.Undef, s0_543, Arr(Add(GetI(s0_543, 0), ((V)((dx_540 * 12D)))), Add(GetI(s0_543, 1), ((V)((dy_541 * 12D))))), ((V)("#3b2a24")), ((V)(2.8)))).V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, GetI(tip_544, 0)), Call(r2_30, V.Undef, GetI(tip_544, 1)), ((V)(1.1)), ((V)("#5ab4f0")))).S("</g>").End());
S_547 = InvokeC(InvokeC((GetC(GetC(st_525, "rec", ref _ic551[82]), "sh", ref _ic551[83]) is var _t571 && Truthy(_t571) ? _t571 : Arr()), "filter", ref _mc572[105], Fn((V _arrowThis570, int _argc563, V v_569, V _a566, V _a567, V _a568, V[] _rest564) => {
return (LeN(v_569, tl_537) ? V.True : V.False);
}, 1, "", true)), "pop", ref _mc572[106]);
home_548 = Arr(Add(GetI(tip_544, 0), ((V)((dx_540 * 3.6)))), Add(GetI(tip_544, 1), ((V)((dy_541 * 3.6)))));
bp_549 = home_548;
op_550 = ((V)(1D));
if ((!S_547.IsNullish && ((tl_537 - ToNum(S_547)) < 2200D))) {
double e_573 = 0;
e_573 = (tl_537 - ToNum(S_547));
if ((e_573 < 1300D)) {
V u_574 = default;
double v_575 = 0;
u_574 = Call(cl_29, V.Undef, ((V)((e_573 / 900D))), ((V)(0D)), ((V)(1D)));
v_575 = (1D - ((1D - ToNum(u_574)) * (1D - ToNum(u_574))));
bp_549 = Arr(Add(GetI(home_548, 0), ((V)(((dx_540 * 40D) * v_575)))), Add(GetI(home_548, 1), ((V)(((dy_541 * 40D) * v_575)))));
op_550 = ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((e_573 - 900D) / 400D))))))));
} else {
op_550 = Call(ss_28, V.Undef, ((V)(((e_573 - 1700D) / 500D))));
}
}
if (GtN(op_550, 0.02)) {
h_546.S("<g opacity=\"").V(Call(r2_30, V.Undef, op_550)).S("\">").V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, GetI(bp_549, 0)), Call(r2_30, V.Undef, GetI(bp_549, 1)), ((V)(3D)), ((V)("#ffffff")), ((V)("#9aa3b2")))).V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, ((V)((ToNum(GetI(bp_549, 0)) - 1D)))), Call(r2_30, V.Undef, ((V)((ToNum(GetI(bp_549, 1)) - 1D)))), ((V)(0.8)), ((V)("#ffffff")))).S("</g>");
}
return ((V)(h_546.Str));
return default;
}, 2, "", true);
return default;
}, 1, "cueProp", false);
goalProp_95 = Fn((V _self576, int _argc577, V st_583, V _a580, V _a581, V _a582, V[] _rest578) => {
IC[] _ic586 = _ic;
V R0_584 = default;
V HD_585 = default;
if (_self576.IsNullish) _self576 = GlobalV;
R0_584 = GetC(st_583, "rec", ref _ic586[84]);
HD_585 = (GetC(R0_584, "hd", ref _ic586[85]) is var _t587 && Truthy(_t587) ? _t587 : Arr());
return Fn((V _arrowThis596, int _argc588, V I_594, V tt_595, V _a592, V _a593, V[] _rest589) => {
MC[] _mc623 = _mc;
IC[] _ic611 = _ic;
V W_597 = default;
double tl_598 = 0;
V gx_599 = default;
V gy_600 = default;
V F_601 = default;
Tup Hd_602 = default;
V x_603 = default;
V y_604 = default;
double r_605 = 0;
double s_606 = 0;
V op_607 = default;
V dr_608 = default;
V pre_609 = default;
V f_610 = default;
W_597 = (GetC(I_594, "W", ref _ic611[86]) is var _t612 && Truthy(_t612) ? _t612 : NewObj(0).V);
tl_598 = (ToNum(tt_595) % ToNum(GetC(st_583, "loop", ref _ic611[87])));
{ Tup _t613 = CallT(g0_42, V.Undef, I_594).Listed();
gx_599 = _t613.Get(0);
gy_600 = _t613.Get(1);
}
F_601 = Arr(Add(gx_599, ((V)(8D))), ((V)((ToNum(gy_600) - 3D))));
Hd_602 = (Truthy(Call(okp_35, V.Undef, GetC(W_597, "head", ref _ic611[88]))) ? Tup.Of(GetC(W_597, "head", ref _ic611[89])) : new Tup(((V)(50D)), ((V)(20D))));
x_603 = GetI(F_601, 0);
y_604 = GetI(F_601, 1);
r_605 = 0D;
s_606 = 2D;
op_607 = ((V)(1D));
dr_608 = InvokeC((GetC(R0_584, "dr", ref _ic611[90]) is var _t622 && Truthy(_t622) ? _t622 : Arr()), "find", ref _mc623[107], Fn((V _arrowThis621, int _argc614, V q_620, V _a617, V _a618, V _a619, V[] _rest615) => {
return ((Ge(((V)(tl_598)), GetI(q_620, 0)) && Le(((V)(tl_598)), GetI(q_620, 1))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(dr_608)) {
double ph_624 = 0;
ph_624 = (((tl_598 - ToNum(GetI(dr_608, 0))) / 320D) * System.Math.PI);
x_603 = Add(x_603, Add(((V)((FdLibm.Sin(ph_624) * 2.4))), ((GetC(I_594, "lastP", ref _ic611[91]) is var _t625 && !Truthy(_t625) ? _t625 : GetC(GetC(I_594, "lastP", ref _ic611[92]), "x", ref _ic611[93])) is var _t626 && Truthy(_t626) ? _t626 : ((V)(0D)))));
y_604 = ((V)((ToNum(y_604) - (System.Math.Abs(FdLibm.Sin((ph_624 * 2D))) * 1.6))));
r_605 = ((tl_598 - ToNum(GetI(dr_608, 0))) * 0.5);
}
pre_609 = InvokeC(HD_585, "find", ref _mc623[108], Fn((V _arrowThis634, int _argc627, V v_633, V _a630, V _a631, V _a632, V[] _rest628) => {
return (((tl_598 >= (ToNum(v_633) - 500D)) && Lt(((V)(tl_598)), v_633)) ? V.True : V.False);
}, 1, "", true));
f_610 = Call(flyF_41, V.Undef, InvokeC((GetC(R0_584, "k", ref _ic611[94]) is var _t635 && Truthy(_t635) ? _t635 : Arr()), "concat", ref _mc623[109], HD_585), ((V)(tl_598)), Lit(ref _sh[70], _ln[70], ((V)(700D)), ((V)(1700D)), ((V)(900D))));
if (!pre_609.IsNullish) {
V u_636 = default;
u_636 = Call(ss_28, V.Undef, ((V)((((tl_598 - ToNum(pre_609)) + 500D) / 500D))));
x_603 = Call(lerp_34, V.Undef, Add(Hd_602.Get(0), ((V)(6D))), Hd_602.Get(0), u_636);
y_604 = Call(lerp_34, V.Undef, ((V)((ToNum(Hd_602.Get(1)) - 46D))), ((V)((ToNum(Hd_602.Get(1)) - 4D))), u_636);
r_605 = (200D * ToNum(u_636));
} else {
if (Truthy(f_610)) {
V ph_637 = default;
V u_638 = default;
V e_639 = default;
Tup from_640 = default;
{ V _t641 = f_610;
{ V _t642 = ListOf(_t641);
{ V _t643 = GetIdx(_t642, 0D);
ph_637 = _t643; }
{ V _t644 = GetIdx(_t642, 1D);
u_638 = _t644; }
{ V _t645 = GetIdx(_t642, 2D);
e_639 = _t645; }
} }
from_640 = (Truthy(InvokeC(HD_585, "includes", ref _mc623[110], e_639)) ? new Tup(Hd_602.Get(0), ((V)((ToNum(Hd_602.Get(1)) - 4D)))) : Tup.Of(F_601));
if (SEqS(ph_637, "fly")) {
x_603 = Add(from_640.Get(0), ((V)((70D * ToNum(u_638)))));
y_604 = ((V)(((ToNum(from_640.Get(1)) - (FdLibm.Sin((System.Math.PI * ToNum(u_638))) * 26D)) + (((ToNum(GetI(F_601, 1)) - 14D) - ToNum(from_640.Get(1))) * ToNum(u_638)))));
s_606 = (2D * (1D - (0.45 * ToNum(u_638))));
r_605 = (720D * ToNum(u_638));
if (GtN(u_638, 0.85)) {
op_607 = ((V)((1D - ((ToNum(u_638) - 0.85) / 0.15))));
}
} else {
if (SEqS(ph_637, "away")) {
op_607 = ((V)(0D));
} else {
x_603 = Call(lerp_34, V.Undef, Add(GetI(F_601, 0), ((V)(60D))), GetI(F_601, 0), Call(ss_28, V.Undef, u_638));
r_605 = ((-600D) * (1D - ToNum(u_638)));
op_607 = Call(ss_28, V.Undef, ((V)((ToNum(u_638) / 0.2))));
}
}
}
}
return (LtN(op_607, 0.02) ? ((V)("")) : Call(G_26, V.Undef, x_603, y_604, ((V)(r_605)), ((V)(s_606)), GetC(ICX_93, "ball", ref _ic611[95]), op_607));
return default;
}, 2, "", true);
return default;
}, 1, "goalProp", false);
keepProp_99 = Fn((V _self646, int _argc647, V st_653, V _a650, V _a651, V _a652, V[] _rest648) => {
IC[] _ic655 = _ic;
V R0_654 = default;
if (_self646.IsNullish) _self646 = GlobalV;
R0_654 = GetC(st_653, "rec", ref _ic655[96]);
return Fn((V _arrowThis664, int _argc656, V I_662, V tt_663, V _a660, V _a661, V[] _rest657) => {
MC[] _mc680 = _mc;
IC[] _ic670 = _ic;
V W_665 = default;
double tl_666 = 0;
V c_667 = default;
V p_668 = default;
double u_669 = 0;
W_665 = GetC(I_662, "W", ref _ic670[97]);
if (((!(Truthy(W_665)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_665, "pawL", ref _ic670[98]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_665, "pawR", ref _ic670[99])))))) {
return ((V)(""));
}
tl_666 = (ToNum(tt_663) % ToNum(GetC(st_653, "loop", ref _ic670[100])));
c_667 = InvokeC((GetC(R0_654, "c", ref _ic670[101]) is var _t679 && Truthy(_t679) ? _t679 : Arr()), "find", ref _mc680[111], Fn((V _arrowThis678, int _argc671, V q_677, V _a674, V _a675, V _a676, V[] _rest672) => {
return (((tl_666 >= (ToNum(GetI(q_677, 0)) - 250D)) && Le(((V)(tl_666)), GetI(q_677, 1))) ? V.True : V.False);
}, 1, "", true));
if (Truthy(c_667)) {
Tup m_681 = default;
V u_682 = default;
m_681 = CallT(mid_43, V.Undef, W_665);
u_682 = Call(ss_28, V.Undef, ((V)((((tl_666 - ToNum(GetI(c_667, 0))) + 250D) / 250D))));
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, Add(m_681.Get(0), ((V)(10D))), m_681.Get(0), u_682), Call(lerp_34, V.Undef, ((V)((ToNum(m_681.Get(1)) - 14D))), m_681.Get(1), u_682), ((V)(0D)), ((V)((2.2 * (0.6 + (0.4 * ToNum(u_682)))))), GetC(ICX_93, "ball", ref _ic670[102]));
}
p_668 = InvokeC((GetC(R0_654, "pu", ref _ic670[103]) is var _t691 && Truthy(_t691) ? _t691 : Arr()), "find", ref _mc680[112], Fn((V _arrowThis690, int _argc683, V v_689, V _a686, V _a687, V _a688, V[] _rest684) => {
return (((tl_666 >= (ToNum(v_689) - 250D)) && Lt(((V)(tl_666)), Add(v_689, ((V)(600D))))) ? V.True : V.False);
}, 1, "", true));
if (p_668.IsNullish) {
return ((V)(""));
}
if (Lt(((V)(tl_666)), p_668)) {
V v_692 = default;
v_692 = Call(ss_28, V.Undef, ((V)((((tl_666 - ToNum(p_668)) + 250D) / 250D))));
return Call(G_26, V.Undef, Add(GetI(GetC(W_665, "pawR", ref _ic670[104]), 0), ((V)((12D * (1D - ToNum(v_692)))))), ((V)((ToNum(GetI(GetC(W_665, "pawR", ref _ic670[105]), 1)) - (14D * (1D - ToNum(v_692)))))), ((V)(0D)), ((V)(2D)), GetC(ICX_93, "ball", ref _ic670[106]), v_692);
}
u_669 = ((tl_666 - ToNum(p_668)) / 600D);
return Call(G_26, V.Undef, Add(GetI(GetC(W_665, "pawR", ref _ic670[107]), 0), ((V)((30D * u_669)))), ((V)((ToNum(GetI(GetC(W_665, "pawR", ref _ic670[108]), 1)) - (26D * FdLibm.Sin(((System.Math.PI * u_669) * 0.8)))))), ((V)((500D * u_669))), ((V)((2D * (1D - (0.4 * u_669))))), GetC(ICX_93, "ball", ref _ic670[109]), ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((u_669 - 0.7) / 0.3)))))))));
return default;
}, 2, "", true);
return default;
}, 1, "keepProp", false);
hoopProp_101 = Fn((V _self693, int _argc694, V st_700, V _a697, V _a698, V _a699, V[] _rest695) => {
IC[] _ic702 = _ic;
V R0_701 = default;
if (_self693.IsNullish) _self693 = GlobalV;
R0_701 = GetC(st_700, "rec", ref _ic702[110]);
return Fn((V _arrowThis711, int _argc703, V I_709, V tt_710, V _a707, V _a708, V[] _rest704) => {
MC[] _mc734 = _mc;
IC[] _ic723 = _ic;
V W_712 = default;
double tl_713 = 0;
V gx_714 = default;
V gy_715 = default;
V p_716 = default;
double f0_717 = 0;
Tup m_718 = default;
Tup mm_719 = default;
V dr_720 = default;
V sp_721 = default;
V f_722 = default;
W_712 = GetC(I_709, "W", ref _ic723[111]);
if ((!(Truthy(W_712)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_712, "pawR", ref _ic723[112])))))) {
return ((V)(""));
}
tl_713 = (ToNum(tt_710) % ToNum(GetC(st_700, "loop", ref _ic723[113])));
{ Tup _t724 = CallT(g0_42, V.Undef, I_709).Listed();
gx_714 = _t724.Get(0);
gy_715 = _t724.Get(1);
}
p_716 = GetC(W_712, "pawR", ref _ic723[114]);
f0_717 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_709)));
m_718 = CallT(mid_43, V.Undef, W_712);
mm_719 = new Tup(m_718.Get(0), ((V)((ToNum(m_718.Get(1)) - 3D))));
dr_720 = InvokeC((GetC(R0_701, "dr", ref _ic723[115]) is var _t733 && Truthy(_t733) ? _t733 : Arr()), "find", ref _mc734[113], Fn((V _arrowThis732, int _argc725, V q_731, V _a728, V _a729, V _a730, V[] _rest726) => {
return ((Ge(((V)(tl_713)), GetI(q_731, 0)) && Le(((V)(tl_713)), GetI(q_731, 1))) ? V.True : V.False);
}, 1, "", true));
sp_721 = InvokeC((GetC(R0_701, "sp", ref _ic723[116]) is var _t743 && Truthy(_t743) ? _t743 : Arr()), "find", ref _mc734[114], Fn((V _arrowThis742, int _argc735, V q_741, V _a738, V _a739, V _a740, V[] _rest736) => {
return ((Ge(((V)(tl_713)), GetI(q_741, 0)) && Le(((V)(tl_713)), GetI(q_741, 1))) ? V.True : V.False);
}, 1, "", true));
f_722 = Call(flyF_41, V.Undef, GetC(R0_701, "sh", ref _ic723[117]), ((V)(tl_713)), Lit(ref _sh[71], _ln[71], ((V)(900D)), ((V)(1500D)), ((V)(600D))));
if (Truthy(f_722)) {
V ph_744 = default;
V u_745 = default;
{ V _t746 = f_722;
{ V _t747 = ListOf(_t746);
{ V _t748 = GetIdx(_t747, 0D);
ph_744 = _t748; }
{ V _t749 = GetIdx(_t747, 1D);
u_745 = _t749; }
} }
if (SEqS(ph_744, "fly")) {
return Call(G_26, V.Undef, Add(mm_719.Get(0), ((V)((30D * ToNum(u_745))))), ((V)((((ToNum(mm_719.Get(1)) - (50D * ToNum(u_745))) - (FdLibm.Sin((System.Math.PI * ToNum(u_745))) * 16D)) + ((40D * ToNum(u_745)) * ToNum(u_745))))), ((V)((600D * ToNum(u_745)))), ((V)((2.4 * (1D - (0.4 * ToNum(u_745)))))), GetC(ICX_93, "bball", ref _ic723[118]), ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((ToNum(u_745) - 0.8) / 0.2)))))))));
}
if (SEqS(ph_744, "away")) {
return ((V)(""));
}
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, Add(gx_714, ((V)(50D))), mm_719.Get(0), Call(ss_28, V.Undef, u_745)), ((V)((ToNum(Call(lerp_34, V.Undef, ((V)((ToNum(gy_715) - 3D))), mm_719.Get(1), Call(ss_28, V.Undef, u_745))) - (FdLibm.Sin((System.Math.PI * ToNum(u_745))) * 10D)))), ((V)(((-400D) * (1D - ToNum(u_745))))), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic723[119]), Call(ss_28, V.Undef, ((V)((ToNum(u_745) / 0.25)))));
}
if (Truthy(sp_721)) {
return Call(G_26, V.Undef, GetI(p_716, 0), ((V)((ToNum(GetI(p_716, 1)) - 7D))), ((V)(((tl_713 - ToNum(GetI(sp_721, 0))) * 1.4))), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic723[120]), ((V)(f0_717)));
}
if (Truthy(dr_720)) {
double ph_750 = 0;
ph_750 = System.Math.Abs(FdLibm.Sin((((tl_713 - ToNum(GetI(dr_720, 0))) / 300D) * System.Math.PI)));
return Call(G_26, V.Undef, Add(GetI(p_716, 0), ((V)(1D))), Call(lerp_34, V.Undef, Add(GetI(p_716, 1), ((V)(3.5))), ((V)((ToNum(gy_715) - 3D))), ((V)(ph_750))), ((V)(0D)), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic723[121]), ((V)(f0_717)));
}
return Call(G_26, V.Undef, mm_719.Get(0), mm_719.Get(1), ((V)(0D)), ((V)(2.4)), GetC(ICX_93, "bball", ref _ic723[122]), ((V)(f0_717)));
return default;
}, 2, "", true);
return default;
}, 1, "hoopProp", false);
golfProp_104 = Fn((V _self751, int _argc752, V st_758, V _a755, V _a756, V _a757, V[] _rest753) => {
if (_self751.IsNullish) _self751 = GlobalV;
return Fn((V _arrowThis767, int _argc759, V I_765, V tt_766, V _a763, V _a764, V[] _rest760) => {
IC[] _ic779 = _ic;
V W_768 = default;
double tl_769 = 0;
V gx_770 = default;
V gy_771 = default;
Tup m_772 = default;
Tup hd_773 = default;
JsStrBuf h_774 = null;
V b0_775 = default;
V f_776 = default;
V bx_777 = default;
V op_778 = default;
W_768 = GetC(I_765, "W", ref _ic779[123]);
if (((!(Truthy(W_768)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_768, "pawR", ref _ic779[124]))))) || !(Truthy(Call(okp_35, V.Undef, GetC(W_768, "pawL", ref _ic779[125])))))) {
return ((V)(""));
}
tl_769 = (ToNum(tt_766) % ToNum(GetC(st_758, "loop", ref _ic779[126])));
{ Tup _t780 = CallT(g0_42, V.Undef, I_765).Listed();
gx_770 = _t780.Get(0);
gy_771 = _t780.Get(1);
}
m_772 = CallT(mid_43, V.Undef, W_768);
hd_773 = new Tup(Add(m_772.Get(0), ((V)(3D))), ((V)((ToNum(gy_771) - 1D))));
h_774 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"M").V(Call(r2_30, V.Undef, m_772.Get(0))).S(" ").V(Call(r2_30, V.Undef, m_772.Get(1))).S("L").V(Call(r2_30, V.Undef, hd_773.Get(0))).S(" ").V(Call(r2_30, V.Undef, hd_773.Get(1))).S("\" stroke=\"#6a7080\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><rect x=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(hd_773.Get(0)) - 1.6))))).S("\" y=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(hd_773.Get(1)) - 1.4))))).S("\" width=\"7\" height=\"2.8\" rx=\"0.5\" fill=\"#6a7080\" stroke=\"#3a3a48\" stroke-width=\"0.3\"/>").V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, m_772.Get(0)), Call(r2_30, V.Undef, m_772.Get(1)), ((V)(1.6)), ((V)("#2a2a36")))).End());
b0_775 = Add(gx_770, ((V)(9D)));
f_776 = Call(flyF_41, V.Undef, GetC(GetC(st_758, "rec", ref _ic779[127]), "pt", ref _ic779[128]), ((V)(tl_769)), Lit(ref _sh[72], _ln[72], ((V)(1300D)), ((V)(2600D)), ((V)(400D))));
bx_777 = b0_775;
op_778 = ((V)(1D));
if (Truthy(f_776)) {
V ph_781 = default;
V u_782 = default;
V d_783 = default;
{ V _t784 = f_776;
{ V _t785 = ListOf(_t784);
{ V _t786 = GetIdx(_t785, 0D);
ph_781 = _t786; }
{ V _t787 = GetIdx(_t785, 1D);
u_782 = _t787; }
{ V _t788 = GetIdx(_t785, 3D);
d_783 = _t788; }
} }
if (SEqS(ph_781, "fly")) {
bx_777 = Add(b0_775, ((V)((44D * (1D - ((1D - ToNum(u_782)) * (1D - ToNum(u_782))))))));
} else {
if (SEqS(ph_781, "away")) {
bx_777 = Add(b0_775, ((V)(44D)));
op_778 = ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)(((ToNum(d_783) - 1500D) / 500D))))))));
} else {
op_778 = Call(ss_28, V.Undef, u_782);
}
}
}
if (GtN(op_778, 0.02)) {
h_774.S("<g opacity=\"").V(Call(r2_30, V.Undef, op_778)).S("\">").V(Call(ci_32, V.Undef, Call(r2_30, V.Undef, bx_777), Call(r2_30, V.Undef, ((V)((ToNum(gy_771) - 1.8)))), ((V)(1.9)), ((V)("#ffffff")), ((V)("#9aa3b2")))).S("</g>");
}
return ((V)(h_774.Str));
return default;
}, 2, "", true);
return default;
}, 1, "golfProp", false);
tossProp_110 = Fn((V _self789, int _argc790, V st_796, V kind_797, V col_798, V _a795, V[] _rest791) => {
MC[] _mc803 = _mc;
IC[] _ic802 = _ic;
V R0_799 = default;
V IC_800 = default;
V Fp_801 = default;
if (_self789.IsNullish) _self789 = GlobalV;
R0_799 = GetC(st_796, "rec", ref _ic802[129]);
IC_800 = (SEqS(kind_797, "bag") ? InvokeC(ICX_93, "bag", ref _mc803[115], col_798) : (SEqS(kind_797, "shoe") ? GetC(ICX_93, "shoe", ref _ic802[130]) : GetC(ICX_93, "bocce", ref _ic802[131])));
Fp_801 = (SEqS(kind_797, "bocce") ? Lit(ref _sh[73], _ln[73], ((V)(1500D)), ((V)(2600D)), ((V)(400D))) : Lit(ref _sh[74], _ln[74], ((V)(800D)), ((V)(2400D)), ((V)(400D))));
return Fn((V _arrowThis812, int _argc804, V I_810, V tt_811, V _a808, V _a809, V[] _rest805) => {
IC[] _ic825 = _ic;
V W_813 = default;
double tl_814 = 0;
V gx_815 = default;
V gy_816 = default;
V p_817 = default;
double f0_818 = 0;
V f_819 = default;
double s_820 = 0;
Tup T_821 = default;
V ph_822 = default;
V u_823 = default;
V d_824 = default;
W_813 = GetC(I_810, "W", ref _ic825[132]);
if ((!(Truthy(W_813)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_813, "pawR", ref _ic825[133])))))) {
return ((V)(""));
}
tl_814 = (ToNum(tt_811) % ToNum(GetC(st_796, "loop", ref _ic825[134])));
{ Tup _t826 = CallT(g0_42, V.Undef, I_810).Listed();
gx_815 = _t826.Get(0);
gy_816 = _t826.Get(1);
}
p_817 = GetC(W_813, "pawR", ref _ic825[135]);
f0_818 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_810)));
f_819 = Call(flyF_41, V.Undef, GetC(R0_799, "ts", ref _ic825[136]), ((V)(tl_814)), Fp_801);
s_820 = 2.8;
T_821 = new Tup(Add(gx_815, ((V)(48D))), ((V)((ToNum(gy_816) - 9D))));
if (!(Truthy(f_819))) {
return Call(G_26, V.Undef, GetI(p_817, 0), ((V)((ToNum(GetI(p_817, 1)) - 1D))), ((V)(0D)), ((V)(s_820)), IC_800, ((V)(f0_818)));
}
{ V _t827 = f_819;
{ V _t828 = ListOf(_t827);
{ V _t829 = GetIdx(_t828, 0D);
ph_822 = _t829; }
{ V _t830 = GetIdx(_t828, 1D);
u_823 = _t830; }
{ V _t831 = GetIdx(_t828, 3D);
d_824 = _t831; }
} }
if (SEqS(ph_822, "ret")) {
return Call(G_26, V.Undef, GetI(p_817, 0), ((V)((ToNum(GetI(p_817, 1)) - 1D))), ((V)(0D)), ((V)(s_820)), IC_800, ((V)((f0_818 * ToNum(Call(ss_28, V.Undef, u_823))))));
}
if (SEqS(ph_822, "away")) {
return Call(G_26, V.Undef, T_821.Get(0), T_821.Get(1), ((V)((SEqS(kind_797, "shoe") ? 0D : 10D))), ((V)((s_820 * 0.75))), IC_800, ((V)((1D - ToNum(Call(ss_28, V.Undef, ((V)((((ToNum(d_824) - ToNum(GetC(Fp_801, "away", ref _ic825[137]))) + 500D) / 500D)))))))));
}
if (SEqS(kind_797, "bocce")) {
double v_832 = 0;
v_832 = (1D - ((1D - ToNum(u_823)) * (1D - ToNum(u_823))));
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetI(p_817, 0), T_821.Get(0), ((V)(v_832))), ((V)((ToNum(Call(lerp_34, V.Undef, GetI(p_817, 1), T_821.Get(1), ((V)(v_832)))) - (LtN(u_823, 0.12) ? ((1D - (ToNum(u_823) / 0.12)) * 4D) : 0D)))), ((V)((900D * v_832))), ((V)((s_820 * (1D - (0.25 * v_832))))), IC_800);
}
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetI(p_817, 0), T_821.Get(0), u_823), ((V)((ToNum(Call(lerp_34, V.Undef, GetI(p_817, 1), T_821.Get(1), u_823)) - (FdLibm.Sin((System.Math.PI * ToNum(u_823))) * 24D)))), ((V)(((SEqS(kind_797, "shoe") ? 720D : 300D) * ToNum(u_823)))), ((V)((s_820 * (1D - (0.25 * ToNum(u_823)))))), IC_800);
return default;
}, 2, "", true);
return default;
}, 3, "tossProp", false);
hopProp_115 = Fn((V _self833, int _argc834, V st_840, V _a837, V _a838, V _a839, V[] _rest835) => {
IC[] _ic842 = _ic;
V R0_841 = default;
if (_self833.IsNullish) _self833 = GlobalV;
R0_841 = GetC(st_840, "rec", ref _ic842[138]);
return Fn((V _arrowThis851, int _argc843, V I_849, V tt_850, V _a847, V _a848, V[] _rest844) => {
IC[] _ic862 = _ic;
V W_852 = default;
double tl_853 = 0;
V gx_854 = default;
V gy_855 = default;
V p_856 = default;
Tup T_857 = default;
V ts_858 = default;
V pk_859 = default;
double f0_860 = 0;
V u_861 = default;
W_852 = GetC(I_849, "W", ref _ic862[139]);
if ((!(Truthy(W_852)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_852, "pawR", ref _ic862[140])))))) {
return ((V)(""));
}
tl_853 = (ToNum(tt_850) % ToNum(GetC(st_840, "loop", ref _ic862[141])));
{ Tup _t863 = CallT(g0_42, V.Undef, I_849).Listed();
gx_854 = _t863.Get(0);
gy_855 = _t863.Get(1);
}
p_856 = GetC(W_852, "pawR", ref _ic862[142]);
T_857 = new Tup(Add(gx_854, ((V)(30D))), Add(gy_855, ((V)(1D))));
ts_858 = GetI((GetC(R0_841, "ts", ref _ic862[143]) is var _t864 && Truthy(_t864) ? _t864 : Arr()), 0);
pk_859 = GetI((GetC(R0_841, "pk", ref _ic862[144]) is var _t865 && Truthy(_t865) ? _t865 : Arr()), 0);
f0_860 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_849)));
if (((ts_858.IsNullish || Lt(((V)(tl_853)), ts_858)) || (!pk_859.IsNullish && Ge(((V)(tl_853)), pk_859)))) {
return Call(G_26, V.Undef, GetI(p_856, 0), GetI(p_856, 1), ((V)(0D)), ((V)(2.6)), GetC(ICX_93, "stone", ref _ic862[145]), ((V)(f0_860)));
}
u_861 = Call(cl_29, V.Undef, ((V)(((tl_853 - ToNum(ts_858)) / 600D))), ((V)(0D)), ((V)(1D)));
return Call(G_26, V.Undef, Call(lerp_34, V.Undef, GetI(p_856, 0), T_857.Get(0), u_861), ((V)((ToNum(Call(lerp_34, V.Undef, GetI(p_856, 1), T_857.Get(1), u_861)) - (FdLibm.Sin((System.Math.PI * ToNum(u_861))) * 14D)))), ((V)(0D)), ((V)(2.6)), GetC(ICX_93, "stone", ref _ic862[146]));
return default;
}, 2, "", true);
return default;
}, 1, "hopProp", false);
frisbeeProp_119 = Fn((V _self866, int _argc867, V st_873, V col_874, V _a871, V _a872, V[] _rest868) => {
MC[] _mc878 = _mc;
IC[] _ic877 = _ic;
V R0_875 = default;
V IC_876 = default;
if (_self866.IsNullish) _self866 = GlobalV;
R0_875 = GetC(st_873, "rec", ref _ic877[147]);
IC_876 = InvokeC(ICX_93, "disc", ref _mc878[116], col_874);
return Fn((V _arrowThis887, int _argc879, V I_885, V tt_886, V _a883, V _a884, V[] _rest880) => {
MC[] _mc909 = _mc;
IC[] _ic897 = _ic;
V W_888 = default;
double tl_889 = 0;
V p_890 = default;
double f0_891 = 0;
Tup m_892 = default;
Tup mm_893 = default;
V th_894 = default;
V ca_895 = default;
V e_896 = default;
W_888 = GetC(I_885, "W", ref _ic897[148]);
if ((!(Truthy(W_888)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_888, "pawR", ref _ic897[149])))))) {
return ((V)(""));
}
tl_889 = (ToNum(tt_886) % ToNum(GetC(st_873, "loop", ref _ic897[150])));
p_890 = GetC(W_888, "pawR", ref _ic897[151]);
f0_891 = Max(0.4, ToNum(Call(facing_27, V.Undef, I_885)));
m_892 = CallT(mid_43, V.Undef, W_888);
mm_893 = new Tup(m_892.Get(0), ((V)((ToNum(m_892.Get(1)) - 4D))));
th_894 = (GetC(R0_875, "th", ref _ic897[152]) is var _t898 && Truthy(_t898) ? _t898 : Arr());
ca_895 = (GetC(R0_875, "ca", ref _ic897[153]) is var _t899 && Truthy(_t899) ? _t899 : Arr());
e_896 = ((V)((-1D)));
InvokeC(th_894, "forEach", ref _mc909[117], Fn((V _arrowThis908, int _argc900, V v_906, V i_907, V _a904, V _a905, V[] _rest901) => {
if (((Ge(((V)(tl_889)), v_906) && !GetK(ca_895, i_907).IsNullish) && Lt(((V)(tl_889)), GetK(ca_895, i_907)))) {
e_896 = i_907;
}
return default;
}, 2, "", true));
if (GeN(e_896, 0D)) {
V a_910 = default;
V b_911 = default;
double u_912 = 0;
a_910 = GetK(th_894, e_896);
b_911 = GetK(ca_895, e_896);
u_912 = ((tl_889 - ToNum(a_910)) / (ToNum(b_911) - ToNum(a_910)));
return Call(G_26, V.Undef, Add(Call(lerp_34, V.Undef, GetI(p_890, 0), mm_893.Get(0), ((V)(u_912))), ((V)((FdLibm.Sin((System.Math.PI * u_912)) * 56D)))), ((V)(((ToNum(Call(lerp_34, V.Undef, GetI(p_890, 1), mm_893.Get(1), ((V)(u_912)))) - (FdLibm.Sin((System.Math.PI * u_912)) * 16D)) - (FdLibm.Sin(((System.Math.PI * 2D) * u_912)) * 6D)))), ((V)((FdLibm.Sin(((System.Math.PI * 2D) * u_912)) * 12D))), ((V)((3D * (1D - (0.35 * FdLibm.Sin((System.Math.PI * u_912))))))), IC_876);
}
return (Truthy(InvokeC(ca_895, "some", ref _mc909[118], Fn((V _arrowThis920, int _argc913, V v_919, V _a916, V _a917, V _a918, V[] _rest914) => {
return ((Ge(((V)(tl_889)), v_919) && Lt(((V)(tl_889)), Add(v_919, ((V)(1200D))))) ? V.True : V.False);
}, 1, "", true))) ? Call(G_26, V.Undef, mm_893.Get(0), mm_893.Get(1), ((V)(0D)), ((V)(3D)), IC_876, ((V)(f0_891))) : Call(G_26, V.Undef, GetI(p_890, 0), GetI(p_890, 1), ((V)((-10D))), ((V)(3D)), IC_876, ((V)(f0_891))));
return default;
}, 2, "", true);
return default;
}, 2, "frisbeeProp", false);
cBuild_121 = Fn((V _self921, int _argc922, V key_928, V X_929, V _a926, V _a927, V[] _rest923) => {
MC[] _mc961 = _mc;
IC[] _ic949 = _ic;
V P_930 = default;
V nm_931 = default;
V S_932 = default;
V SB_933 = default;
V sig_934 = default;
V pc_935 = default;
V H1_936 = default;
V GM_937 = default;
if (_self921.IsNullish) _self921 = GlobalV;
X_929 = Call(o_21, V.Undef, (GetK(BB_19, key_928) is var _t938 && Truthy(_t938) ? _t938 : NewObj(0).V), (X_929 is var _t939 && Truthy(_t939) ? _t939 : NewObj(0).V));
P_930 = (GetK(PROF_18, key_928) is var _t940 && Truthy(_t940) ? _t940 : NewObj(0).V);
nm_931 = Fn((V _arrowThis948, int _argc941, V n_947, V _a944, V _a945, V _a946, V[] _rest942) => {
return (Truthy(key_928) ? ((V)(JsStrBuf.Begin().V(n_947).S("@").V(key_928).End())) : n_947);
}, 1, "", true);
S_932 = NewObj(0).V;
SB_933 = Call(o_21, V.Undef, SIT0_17, (GetC(P_930, "pose", ref _ic949[154]) is var _t950 && Truthy(_t950) ? _t950 : NewObj(0).V));
sig_934 = ((GetC(X_929, "b", ref _ic949[155]) is var _t951 && Truthy(_t951) ? _t951 : GetC(X_929, "p", ref _ic949[156])) is var _t962 && Truthy(_t962) ? _t962 : InvokeC((GetC(P_930, "f", ref _ic949[157]) is var _t960 && Truthy(_t960) ? _t960 : Arr()), "find", ref _mc961[119], Fn((V _arrowThis959, int _argc952, V f_958, V _a955, V _a956, V _a957, V[] _rest953) => {
return (string.Equals(Typeof(f_958), "function") ? V.True : V.False);
}, 1, "", true)));
pc_935 = (GetC(X_929, "pc", ref _ic949[158]) is var _t963 && Truthy(_t963) ? _t963 : ((V)("#e8483c")));
H1_936 = Fn((V _arrowThis976, int _argc964, V n_970, V B_971, V ord_972, V BK_973, V[] _rest965) => {
V gaps_974 = default;
V e_975 = default;
gaps_974 = (_argc964 > 4 ? _rest965[0] : V.Undef);
e_975 = (_argc964 > 5 ? _rest965[1] : V.Undef);
return SetK(S_932, Call(nm_931, V.Undef, n_970), Call(hold_40, V.Undef, B_971, ord_972, Call(o_21, V.Undef, COM_49, (BK_973 is var _t977 && Truthy(_t977) ? _t977 : NewObj(0).V)), X_929, sig_934, (gaps_974 is var _t978 && Truthy(_t978) ? _t978 : Arr(((V)(500D)), ((V)(700D)), ((V)(600D)), ((V)(800D)))), (e_975 is var _t979 && Truthy(_t979) ? _t979 : Lit(ref _sh[75], _ln[75], ((V)(0.4))))));
}, 6, "", true);
SetK(S_932, Call(nm_931, V.Undef, ((V)("kick"))), Call(kickMove_51, V.Undef, X_929));
SetK(S_932, Call(nm_931, V.Undef, ((V)("shellpick"))), Call(shellMove_73, V.Undef, X_929));
Call(H1_936, V.Undef, ((V)("bowl")), Call(o_21, V.Undef, BW0_52, (GetC(X_929, "bwp", ref _ic949[159]) is var _t980 && Truthy(_t980) ? _t980 : NewObj(0).V)), Arr(((V)("munch")), ((V)("up")), ((V)("munch")), ((V)("slurp")), ((V)("lick")), ((V)("sig")), ((V)("munch")), ((V)("tummy")), ((V)("hic"))), BWB_53, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)), ((V)(600D))));
SetC(Call(H1_936, V.Undef, ((V)("dishes")), DS0_54, Arr(((V)("scrub")), ((V)("rinse")), ((V)("squeak")), ((V)("stack")), ((V)("scrub")), ((V)("hum")), ((V)("rinse")), ((V)("stack")), ((V)("bubble")), ((V)("sig")), ((V)("scrub")), ((V)("squeak")), ((V)("stack"))), DSB_55, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)))), "prop", V.Null, ref _ic949[160]);
SetC(GetK(S_932, Call(nm_931, V.Undef, ((V)("dishes")))), "prop", Call(dishProp_58, V.Undef, GetK(S_932, Call(nm_931, V.Undef, ((V)("dishes"))))), ref _ic949[161]);
{
V st_981 = default;
st_981 = Call(H1_936, V.Undef, ((V)("grill")), GR0_59, Arr(((V)("poke")), ((V)("flip")), ((V)("smoke")), ((V)("season")), ((V)("poke")), ((V)("flip")), ((V)("sniff")), ((V)("sig")), ((V)("serve"))), GRB_60, Arr(((V)(400D)), ((V)(600D)), ((V)(500D))));
SetC(st_981, "prop", Call(grillProp_63, V.Undef, st_981), ref _ic949[162]);
}
Call(H1_936, V.Undef, ((V)("toastwait")), TW0_64, Arr(((V)("tap")), ((V)("peek")), ((V)("rub")), ((V)("hum")), ((V)("look")), ((V)("tap"))), TWB_65, Arr(((V)(600D)), ((V)(900D))));
SetK(S_932, Call(nm_931, V.Undef, ((V)("toast"))), Call(toastMove_67, V.Undef, X_929));
{
V PO_982 = default;
V a_983 = default;
PO_982 = Call(o_21, V.Undef, SB_933, Lit(ref _sh[76], _ln[76], Add((GetC(SB_933, "sq", ref _ic949[163]) is var _t984 && Truthy(_t984) ? _t984 : ((V)(0D))), ((V)(0.04)))));
Call(H1_936, V.Undef, ((V)("pouf")), PO_982, Arr(((V)("bounce")), ((V)("look")), ((V)("big")), ((V)("wiggle")), ((V)("rock")), ((V)("bounce")), ((V)("sig")), ((V)("spinb")), ((V)("giggle"))), POB_68, Arr(((V)(500D)), ((V)(900D)), ((V)(700D))));
a_983 = Call(sitdown_22, V.Undef, PO_982, P_930);
SetC(a_983, "next", ((V)("pouf")), ref _ic949[164]);
SetK(S_932, Call(nm_931, V.Undef, ((V)("poufin"))), a_983);
SetK(S_932, Call(nm_931, V.Undef, ((V)("poufout"))), Call(standup_23, V.Undef, PO_982, P_930));
}
{
V SP_985 = default;
SP_985 = Call(o_21, V.Undef, SP0_69, (SEqS(GetC(P_930, "dn", ref _ic949[165]), "float") ? Lit(ref _sh[77], _ln[77], ((V)(0D)), ((V)(3D))) : NewObj(0).V), (GetC(X_929, "spp", ref _ic949[166]) is var _t986 && Truthy(_t986) ? _t986 : NewObj(0).V));
Call(H1_936, V.Undef, ((V)("splash")), SP_985, Arr(((V)("slap")), ((V)("kick")), ((V)("duck")), ((V)("atyou")), ((V)("soak")), ((V)("sig")), ((V)("slap")), ((V)("wave"))), SPB_70, Arr(((V)(500D)), ((V)(800D)), ((V)(600D))), Lit(ref _sh[78], _ln[78], ((V)(0.5))));
SetK(S_932, Call(nm_931, V.Undef, ((V)("splashin"))), Call(splashIn_71, V.Undef, SP_985, P_930));
SetK(S_932, Call(nm_931, V.Undef, ((V)("splashout"))), Call(splashOut_72, V.Undef, SP_985));
}
SetC(Call(H1_936, V.Undef, ((V)("perform")), PF0_74, Arr(((V)("sing")), ((V)("step")), ((V)("sing")), ((V)("belt")), ((V)("point")), ((V)("spin")), ((V)("sing")), ((V)("sig")), ((V)("belt")), ((V)("bow"))), PFB_75, Arr(((V)(300D)), ((V)(500D)), ((V)(400D)))), "prop", Call(micProp_77, V.Undef, (GetC(X_929, "mc", ref _ic949[167]) is var _t987 && Truthy(_t987) ? _t987 : ((V)("#3b3b4a")))), ref _ic949[168]);
SetC(Call(H1_936, V.Undef, ((V)("dj")), DJ0_78, Arr(((V)("nod")), ((V)("scratch")), ((V)("nod")), ((V)("pump")), ((V)("point")), ((V)("nod")), ((V)("scratch")), ((V)("drop")), ((V)("sig")), ((V)("spin")), ((V)("pump"))), DJB_79, Arr(((V)(200D)), ((V)(300D)))), "prop", Call(phoneProp_80, V.Undef, (GetC(X_929, "hc", ref _ic949[169]) is var _t988 && Truthy(_t988) ? _t988 : ((V)("#45189a")))), ref _ic949[170]);
Call(H1_936, V.Undef, ((V)("pinball")), PB0_81, Arr(((V)("flip")), ((V)("track")), ((V)("flip")), ((V)("nudge")), ((V)("multi")), ((V)("yay")), ((V)("flip")), ((V)("oops")), ((V)("sig"))), PBB_82, Arr(((V)(200D)), ((V)(400D)), ((V)(300D))));
Call(H1_936, V.Undef, ((V)("dancecab")), DC0_83, Arr(((V)("steps")), ((V)("arrows")), ((V)("steps")), ((V)("jump")), ((V)("combo")), ((V)("spin")), ((V)("steps")), ((V)("freeze")), ((V)("sig"))), DCB_84, Arr(((V)(150D)), ((V)(250D))));
{
V st_989 = default;
st_989 = Call(H1_936, V.Undef, ((V)("hockey")), HK0_85, Arr(((V)("ready")), ((V)("hit")), ((V)("ready")), ((V)("block")), ((V)("hit")), ((V)("yay")), ((V)("ready")), ((V)("hit")), ((V)("oops")), ((V)("sig"))), HKB_86, Arr(((V)(300D)), ((V)(500D)), ((V)(400D))));
SetC(st_989, "prop", Call(puckProp_89, V.Undef, st_989, pc_935, ((V)(0D))), ref _ic949[171]);
}
{
V st_990 = default;
st_990 = Call(H1_936, V.Undef, ((V)("billiards")), BL0_90, Arr(((V)("chalk")), ((V)("aim")), ((V)("shoot")), ((V)("yay")), ((V)("aim")), ((V)("shoot")), ((V)("miss")), ((V)("circle")), ((V)("sig"))), BLB_91, Arr(((V)(500D)), ((V)(500D)), ((V)(0D))));
SetC(st_990, "prop", Call(cueProp_92, V.Undef, st_990), ref _ic949[172]);
}
GM_937 = Fn((V _arrowThis1003, int _argc991, V n_997, V B_998, V ord_999, V BK_1000, V[] _rest992) => {
IC[] _ic1005 = _ic;
V st_1004 = default;
V gaps_1001 = default;
V prop_1002 = default;
gaps_1001 = (_argc991 > 4 ? _rest992[0] : V.Undef);
prop_1002 = (_argc991 > 5 ? _rest992[1] : V.Undef);
st_1004 = Call(H1_936, V.Undef, ((V)(JsStrBuf.Begin().S("g_").V(n_997).End())), B_998, ord_999, BK_1000, gaps_1001);
if (Truthy(prop_1002)) {
SetC(st_1004, "prop", Call(prop_1002, V.Undef, st_1004), ref _ic1005[173]);
}
return default;
}, 6, "", true);
Call(GM_937, V.Undef, ((V)("goal")), ST0_38, Arr(((V)("dribble")), ((V)("kick")), ((V)("watch")), ((V)("yay")), ((V)("dribble")), ((V)("header")), ((V)("dribble")), ((V)("kick")), ((V)("sig")), ((V)("yay"))), GOB_94, Arr(((V)(400D)), ((V)(600D)), ((V)(500D))), goalProp_95);
Call(GM_937, V.Undef, ((V)("keep")), KP0_96, Arr(((V)("ready")), ((V)("diveL")), ((V)("ready")), ((V)("catch")), ((V)("ready")), ((V)("diveR")), ((V)("punch")), ((V)("sig")), ((V)("ready")), ((V)("catch"))), KPB_98, Arr(((V)(300D)), ((V)(500D))), keepProp_99);
Call(GM_937, V.Undef, ((V)("hoop")), ST0_38, Arr(((V)("dribble")), ((V)("shoot")), ((V)("yay")), ((V)("dribble")), ((V)("spinball")), ((V)("dribble")), ((V)("shoot")), ((V)("oops")), ((V)("sig")), ((V)("dribble")), ((V)("shoot")), ((V)("yay"))), HPB_100, Arr(((V)(300D)), ((V)(500D)), ((V)(400D))), hoopProp_101);
Call(GM_937, V.Undef, ((V)("golf")), GF0_102, Arr(((V)("line")), ((V)("waggle")), ((V)("putt")), ((V)("yay")), ((V)("line")), ((V)("waggle")), ((V)("putt")), ((V)("oops")), ((V)("sig"))), GFB_103, Arr(((V)(400D)), ((V)(300D)), ((V)(300D))), golfProp_104);
Call(GM_937, V.Undef, ((V)("dome")), ST0_38, Arr(((V)("climb")), ((V)("hang")), ((V)("topwave")), ((V)("peek")), ((V)("hang")), ((V)("down")), ((V)("yay")), ((V)("climb")), ((V)("hang")), ((V)("down")), ((V)("sig"))), DMB_106, Arr(((V)(300D)), ((V)(200D))));
Call(GM_937, V.Undef, ((V)("agility")), ST0_38, Arr(((V)("hurdle")), ((V)("weave")), ((V)("pant")), ((V)("tire")), ((V)("ramp")), ((V)("yay")), ((V)("sig")), ((V)("hurdle")), ((V)("pant"))), AGB_107, Arr(((V)(300D)), ((V)(500D))));
Call(GM_937, V.Undef, ((V)("bocce")), ST0_38, Arr(((V)("aim")), ((V)("roll")), ((V)("watch")), ((V)("yay")), ((V)("aim")), ((V)("roll")), ((V)("watch")), ((V)("oops")), ((V)("sig"))), Lit(ref _sh[79], _ln[79], aimB_109, Call(tossB_108, V.Undef, ((V)("bocce")))), Arr(((V)(500D)), ((V)(300D)), ((V)(200D))), Fn((V _arrowThis1013, int _argc1006, V st_1012, V _a1009, V _a1010, V _a1011, V[] _rest1007) => {
return Call(tossProp_110, V.Undef, st_1012, ((V)("bocce")));
}, 1, "", true));
Call(GM_937, V.Undef, ((V)("cornhole")), ST0_38, Arr(((V)("aim")), ((V)("toss")), ((V)("yay")), ((V)("aim")), ((V)("toss")), ((V)("watch")), ((V)("oops")), ((V)("sig"))), Lit(ref _sh[80], _ln[80], aimB_109, Call(tossB_108, V.Undef, ((V)("bag")))), Arr(((V)(500D)), ((V)(300D)), ((V)(300D))), Fn((V _arrowThis1021, int _argc1014, V st_1020, V _a1017, V _a1018, V _a1019, V[] _rest1015) => {
return Call(tossProp_110, V.Undef, st_1020, ((V)("bag")), pc_935);
}, 1, "", true));
Call(GM_937, V.Undef, ((V)("shoe")), ST0_38, Arr(((V)("aim")), ((V)("toss")), ((V)("yay")), ((V)("aim")), ((V)("toss")), ((V)("oops")), ((V)("sig"))), Lit(ref _sh[81], _ln[81], aimB_109, Call(tossB_108, V.Undef, ((V)("shoe")))), Arr(((V)(500D)), ((V)(300D)), ((V)(300D))), Fn((V _arrowThis1029, int _argc1022, V st_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
return Call(tossProp_110, V.Undef, st_1028, ((V)("shoe")));
}, 1, "", true));
Call(GM_937, V.Undef, ((V)("pong")), PG0_111, Arr(((V)("serve")), ((V)("rally")), ((V)("smash")), ((V)("yay")), ((V)("serve")), ((V)("rally")), ((V)("oops")), ((V)("sig"))), PGB_112, Arr(((V)(300D)), ((V)(0D)), ((V)(0D)), ((V)(400D))), Fn((V _arrowThis1037, int _argc1030, V st_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
return Call(puckProp_89, V.Undef, st_1036, pc_935, ((V)(1D)));
}, 1, "", true));
Call(GM_937, V.Undef, ((V)("tether")), ST0_38, Arr(((V)("punch")), ((V)("track")), ((V)("duck")), ((V)("punch")), ((V)("double")), ((V)("yay")), ((V)("track")), ((V)("sig"))), TTB_113, Arr(((V)(400D)), ((V)(300D))));
Call(GM_937, V.Undef, ((V)("villa")), SB_933, Arr(((V)("look")), ((V)("wave")), ((V)("wiggle")), ((V)("yawn")), ((V)("giggle")), ((V)("sig")), ((V)("doze")), ((V)("nod"))), NewObj(0).V, Arr(((V)(900D)), ((V)(1400D)), ((V)(1100D))));
Call(GM_937, V.Undef, ((V)("hop")), ST0_38, Arr(((V)("toss")), ((V)("hops")), ((V)("twirl")), ((V)("hopback")), ((V)("pick")), ((V)("yay")), ((V)("sig"))), HSB_114, Arr(((V)(400D)), ((V)(200D)), ((V)(200D)), ((V)(200D)), ((V)(300D))));
Call(GM_937, V.Undef, ((V)("tunnel")), TU0_116, Arr(((V)("crawl")), ((V)("peek")), ((V)("crawl")), ((V)("pop")), ((V)("crawl")), ((V)("giggle")), ((V)("sig"))), TUB_117, Arr(((V)(300D)), ((V)(500D))));
Call(GM_937, V.Undef, ((V)("frisbee")), ST0_38, Arr(((V)("throw")), ((V)("catch")), ((V)("yay")), ((V)("throw")), ((V)("catch")), ((V)("sig")), ((V)("throw")), ((V)("catch")), ((V)("clap"))), FRB_118, Arr(((V)(300D)), ((V)(0D)), ((V)(400D))), Fn((V _arrowThis1045, int _argc1038, V st_1044, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
IC[] _ic1046 = _ic;
return Call(frisbeeProp_119, V.Undef, st_1044, (GetC(X_929, "fc2", ref _ic1046[174]) is var _t1047 && Truthy(_t1047) ? _t1047 : ((V)("#ffcc3a"))));
}, 1, "", true));
Call(GM_937, V.Undef, ((V)("cheer")), ST0_38, Arr(((V)("clap")), ((V)("watch")), ((V)("yay")), ((V)("look")), ((V)("clap")), ((V)("sig")), ((V)("wave")), ((V)("oops")), ((V)("clap"))), NewObj(0).V, Arr(((V)(500D)), ((V)(800D)), ((V)(600D))));
InvokeC(R_10, "add", ref _mc961[120], S_932);
SetC(R_10, "HS", Object_assign((GetC(R_10, "HS", ref _ic949[175]) is var _t1048 && Truthy(_t1048) ? _t1048 : NewObj(0).V), S_932), ref _ic949[176]);
if (Truthy(key_928)) {
SetK(CX_120, key_928, X_929);
}
return default;
}, 2, "cBuild", false);
R_10 = GetC(GV("window", ref _ic1049[177]), "RiveRig", ref _ic1049[178]);
REST_11 = GetC(R_10, "REST", ref _ic1049[179]);
{ V _t1050 = H_9;
if (_t1050.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1050));
{ V _t1051 = Get(_t1050, "TL");
TL_12 = _t1051; }
{ V _t1052 = Get(_t1050, "BEAT");
BEAT_13 = _t1052; }
{ V _t1053 = Get(_t1050, "hand");
hand_14 = _t1053; }
{ V _t1054 = Get(_t1050, "both");
both_15 = _t1054; }
{ V _t1055 = Get(_t1050, "SIDE");
SIDE_16 = _t1055; }
{ V _t1056 = Get(_t1050, "SIT0");
SIT0_17 = _t1056; }
{ V _t1057 = Get(_t1050, "PROF");
PROF_18 = _t1057; }
{ V _t1058 = Get(_t1050, "BB");
BB_19 = _t1058; }
{ V _t1059 = Get(_t1050, "ICON");
ICON_20 = _t1059; }
{ V _t1060 = Get(_t1050, "o");
o_21 = _t1060; }
{ V _t1061 = Get(_t1050, "sitdown");
sitdown_22 = _t1061; }
{ V _t1062 = Get(_t1050, "standup");
standup_23 = _t1062; }
{ V _t1063 = Get(_t1050, "gnd");
gnd_24 = _t1063; }
{ V _t1064 = Get(_t1050, "rside");
rside_25 = _t1064; }
{ V _t1065 = Get(_t1050, "G");
G_26 = _t1065; }
{ V _t1066 = Get(_t1050, "facing");
facing_27 = _t1066; }
{ V _t1067 = Get(_t1050, "ss");
ss_28 = _t1067; }
{ V _t1068 = Get(_t1050, "cl");
cl_29 = _t1068; }
{ V _t1069 = Get(_t1050, "r2");
r2_30 = _t1069; }
{ V _t1070 = Get(_t1050, "shade");
shade_31 = _t1070; }
{ V _t1071 = Get(_t1050, "ci");
ci_32 = _t1071; }
{ V _t1072 = Get(_t1050, "pa");
pa_33 = _t1072; }
{ V _t1073 = Get(_t1050, "lerp");
lerp_34 = _t1073; }
{ V _t1074 = Get(_t1050, "okp");
okp_35 = _t1074; }
{ V _t1075 = Get(_t1050, "BATH0");
BATH0_36 = _t1075; } }
if ((!(Truthy(sitdown_22)) || !(Truthy(G_26)))) {
InvokeC(GV("console", ref _ic1049[180]), "warn", ref _mc1076[121], ((V)("house-cx: house-moves.js too old")));
return default;
}
K_37 = GetC(GV("Object", ref _ic1049[181]), "keys", ref _ic1049[182]);
ST0_38 = Lit(ref _sh[82], _ln[82], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.7)), ((V)(0.3)), ((V)(20D)), ((V)(20D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
S0_39 = Fn((V _arrowThis1085, int _argc1077, V x_1083, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
V a_1084 = default;
a_1084 = RestArgs(1, _argc1077, x_1083, _a1080, _a1081, _a1082, _rest1078);
return CallSpread(o_21, V.Undef, new ArrBuilder().Add(ST0_38).Spread(a_1084).Add((x_1083 is var _t1086 && Truthy(_t1086) ? _t1086 : NewObj(0).V)).V);
}, 2, "", true);
flyF_41 = Fn((V _arrowThis1096, int _argc1087, V L_1093, V tl_1094, V F_1095, V _a1092, V[] _rest1088) => {
MC[] _mc1108 = _mc;
IC[] _ic1109 = _ic;
V e_1097 = default;
double d_1098 = 0;
e_1097 = V.Null;
InvokeC((L_1093 is var _t1107 && Truthy(_t1107) ? _t1107 : Arr()), "forEach", ref _mc1108[122], Fn((V _arrowThis1106, int _argc1099, V v_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
if (Le(v_1105, tl_1094)) {
e_1097 = v_1105;
}
return default;
}, 1, "", true));
if (e_1097.IsNullish) {
return V.Null;
}
d_1098 = (ToNum(tl_1094) - ToNum(e_1097));
if (Lt(((V)(d_1098)), GetC(F_1095, "fly", ref _ic1109[183]))) {
return Arr(((V)("fly")), ((V)((d_1098 / ToNum(GetC(F_1095, "fly", ref _ic1109[184]))))), e_1097, ((V)(d_1098)));
}
if (Lt(((V)(d_1098)), GetC(F_1095, "away", ref _ic1109[185]))) {
return Arr(((V)("away")), ((V)(1D)), e_1097, ((V)(d_1098)));
}
if (Lt(((V)(d_1098)), Add(GetC(F_1095, "away", ref _ic1109[186]), GetC(F_1095, "ret", ref _ic1109[187])))) {
return Arr(((V)("ret")), ((V)(((d_1098 - ToNum(GetC(F_1095, "away", ref _ic1109[188]))) / ToNum(GetC(F_1095, "ret", ref _ic1109[189]))))), e_1097, ((V)(d_1098)));
}
return V.Null;
return default;
}, 3, "", true);
g0_42 = FnTup((V _arrowThis1117, int _argc1110, V I_1116, V _a1113, V _a1114, V _a1115, V[] _rest1111) => {
IC[] _ic1121 = _ic;
V gx_1118 = default;
V gy_1119 = default;
{ Tup _t1120 = CallT(gnd_24, V.Undef, I_1116).Listed();
gx_1118 = _t1120.Get(0);
gy_1119 = _t1120.Get(1);
}
return new Tup(((V)((ToNum(gx_1118) - ToNum(((GetC(I_1116, "lastP", ref _ic1121[190]) is var _t1122 && !Truthy(_t1122) ? _t1122 : GetC(GetC(I_1116, "lastP", ref _ic1121[191]), "x", ref _ic1121[192])) is var _t1123 && Truthy(_t1123) ? _t1123 : ((V)(0D))))))), gy_1119);
return default;
}, 1, "", true);
mid_43 = FnTup((V _arrowThis1131, int _argc1124, V W_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
IC[] _ic1132 = _ic;
return (Truthy((Call(okp_35, V.Undef, GetC(W_1130, "pawL", ref _ic1132[193])) is var _t1133 && !Truthy(_t1133) ? _t1133 : Call(okp_35, V.Undef, GetC(W_1130, "pawR", ref _ic1132[194])))) ? new Tup(((V)((ToNum(Add(GetI(GetC(W_1130, "pawL", ref _ic1132[195]), 0), GetI(GetC(W_1130, "pawR", ref _ic1132[196]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(W_1130, "pawL", ref _ic1132[197]), 1), GetI(GetC(W_1130, "pawR", ref _ic1132[198]), 1))) / 2D)))) : Tup.Of(GetC(W_1130, "pawR", ref _ic1132[199])));
}, 1, "", true);
hx_44 = Fn((V _arrowThis1141, int _argc1134, V h_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
MC[] _mc1151 = _mc;
return InvokeC(Arr(((V)(1D)), ((V)(3D)), ((V)(5D))), "map", ref _mc1151[124], Fn((V _arrowThis1149, int _argc1142, V i_1148, V _a1145, V _a1146, V _a1147, V[] _rest1143) => {
MC[] _mc1150 = _mc;
return ((V)(ParseInt(InvokeC(h_1140, "slice", ref _mc1150[123], i_1148, Add(i_1148, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true));
}, 1, "", true);
mixC_45 = Fn((V _arrowThis1161, int _argc1152, V a_1158, V b_1159, V u_1160, V _a1157, V[] _rest1153) => {
MC[] _mc1173 = _mc;
V A_1162 = default;
V B_1163 = default;
A_1162 = Call(hx_44, V.Undef, a_1158);
B_1163 = Call(hx_44, V.Undef, b_1159);
return ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(InvokeC(A_1162, "map", ref _mc1173[125], Fn((V _arrowThis1172, int _argc1164, V v_1170, V i_1171, V _a1168, V _a1169, V[] _rest1165) => {
return ((V)(Round(ToNum(Add(v_1170, ((V)(((ToNum(GetK(B_1163, i_1171)) - ToNum(v_1170)) * ToNum(Call(cl_29, V.Undef, u_1160, ((V)(0D)), ((V)(1D))))))))))));
}, 2, "", true)), "join", ref _mc1173[126], ((V)(",")))).S(")").End()));
return default;
}, 3, "", true);
push_46 = Fn((V _arrowThis1183, int _argc1174, V rec_1180, V k_1181, V v_1182, V _a1179, V[] _rest1175) => {
MC[] _mc1185 = _mc;
return PushC(SetK(rec_1180, k_1181, (GetK(rec_1180, k_1181) is var _t1184 && Truthy(_t1184) ? _t1184 : Arr())), ref _mc1185[127], v_1182);
}, 3, "", true);
COM_49 = NewObj(5).Put("yay", Fn((V _self1186, int _argc1187, V t_1193, V X_1194, V _a1191, V _a1192, V[] _rest1188) => {
if (_self1186.IsNullish) _self1186 = GlobalV;
Call(cheer_47, V.Undef, t_1193, X_1194);
return t_1193;
return default;
}, 2, "yay", false)).Put("oops", Fn((V _self1195, int _argc1196, V t_1202, V _a1199, V _a1200, V _a1201, V[] _rest1197) => {
if (_self1195.IsNullish) _self1195 = GlobalV;
Call(frown_48, V.Undef, t_1202);
return t_1202;
return default;
}, 1, "oops", false)).Put("watch", Fn((V _self1203, int _argc1204, V t_1210, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
MC[] _mc1211 = _mc;
if (_self1203.IsNullish) _self1203 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1210, "to", ref _mc1211[128], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-15D)))), Lit(ref _sh[84], _ln[84], ((V)(118D)), ((V)(0.9)), ((V)((-0.2))), ((V)(6D)), ((V)(0.4)))), ((V)("io"))), "wait", ref _mc1211[129], ((V)(900D))), "to", ref _mc1211[130], ((V)(240D)), Lit(ref _sh[83], _ln[83], ((V)(0.6)), ((V)(0.2)))), "wait", ref _mc1211[131], ((V)(400D)));
return InvokeC(t_1210, "back", ref _mc1211[132], ((V)(380D)));
return default;
}, 1, "watch", false)).Put("pant", Fn((V _self1212, int _argc1213, V t_1219, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
MC[] _mc1223 = _mc;
IC[] _ic1221 = _ic;
V Q_1220 = default;
if (_self1212.IsNullish) _self1212 = GlobalV;
Q_1220 = (GetC(GetC(t_1219, "B", ref _ic1221[200]), "sq", ref _ic1221[201]) is var _t1222 && Truthy(_t1222) ? _t1222 : ((V)(0D)));
InvokeC(Invoke(InvokeC(t_1219, "to", ref _mc1223[133], ((V)(200D)), Lit(ref _sh[87], _ln[87], ((V)(0.45)), ((V)(0.7)), ((V)(0.4)), ((V)(0.3)))), "osc", ((V)(1200D)), ((V)(8D)), Lit(ref _sh[85], _ln[85], Add(Q_1220, ((V)(0.03)))), Lit(ref _sh[86], _ln[86], ((V)((ToNum(Q_1220) - 0.01)))), ((V)("l"))), "fx", ref _mc1223[134], ((V)("sweat")), ((V)("head")), ((V)(1D)));
return InvokeC(t_1219, "back", ref _mc1223[135], ((V)(300D)));
return default;
}, 1, "pant", false)).Put("clap", Fn((V _self1224, int _argc1225, V t_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
MC[] _mc1232 = _mc;
if (_self1224.IsNullish) _self1224 = GlobalV;
InvokeC(t_1231, "to", ref _mc1232[136], ((V)(240D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(10D)), ((V)((-6D)))), Lit(ref _sh[88], _ln[88], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)))), ((V)("o")));
{
double i_1233 = 0;
i_1233 = 0D;
while (true) {
if (!((i_1233 < 5D))) break;
InvokeC(InvokeC(t_1231, "to", ref _mc1232[137], ((V)(110D)), Lit(ref _sh[90], _ln[90], ((V)(6D)), ((V)((-6D)))), ((V)("l"))), "to", ref _mc1232[138], ((V)(110D)), Lit(ref _sh[89], _ln[89], ((V)(11D)), ((V)((-11D)))), ((V)("l")));
i_1233++;
}
}
return InvokeC(t_1231, "back", ref _mc1232[139], ((V)(340D)));
return default;
}, 1, "clap", false)).V;
BW0_52 = Call(S0_39, V.Undef, Lit(ref _sh[91], _ln[91], ((V)((-0.3))), ((V)(0.9)), ((V)(0.07)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(0.4))), Call(both_15, V.Undef, ((V)(4D)), ((V)(4D))));
BWB_53 = NewObj(6).Put("munch", Fn((V _self1235, int _argc1236, V t_1242, V X_1243, V rec_1244, V _a1241, V[] _rest1237) => {
MC[] _mc1247 = _mc;
IC[] _ic1246 = _ic;
V B_1245 = default;
if (_self1235.IsNullish) _self1235 = GlobalV;
B_1245 = GetC(t_1242, "B", ref _ic1246[202]);
InvokeC(t_1242, "to", ref _mc1247[140], ((V)(260D)), Lit(ref _sh[92], _ln[92], ((V)((ToNum(GetC(B_1245, "pitch", ref _ic1246[203])) - 0.12))), Add(GetC(B_1245, "sq", ref _ic1246[204]), ((V)(0.03))), ((V)((-0.6))), ((V)(0.4))), ((V)("io")));
Call(push_46, V.Undef, rec_1244, ((V)("bite")), GetC(t_1242, "t", ref _ic1246[205]));
Invoke(InvokeC(Invoke(t_1242, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[95], _ln[95], ((V)(0.42)), ((V)(0.15))), Lit(ref _sh[96], _ln[96], ((V)(0D)), ((V)(0.5))), ((V)("l"))), "fx", ref _mc1247[141], ((V)("crumb")), ((V)("mouth")), ((V)(3D))), "osc", ((V)(600D)), ((V)(2D)), Lit(ref _sh[93], _ln[93], ((V)(0.38))), Lit(ref _sh[94], _ln[94], ((V)(0D)), ((V)(0.4))), ((V)("l")));
return InvokeC(t_1242, "back", ref _mc1247[142], ((V)(300D)));
return default;
}, 3, "munch", false)).Put("up", Fn((V _self1248, int _argc1249, V t_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
MC[] _mc1256 = _mc;
if (_self1248.IsNullish) _self1248 = GlobalV;
InvokeC(Invoke(InvokeC(Invoke(InvokeC(t_1255, "to", ref _mc1256[143], ((V)(340D)), Lit(ref _sh[103], _ln[103], ((V)(0.04)), ((V)((-0.1))), ((V)(0.5)), ((V)(0D)), ((V)(0.4))), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[101], _ln[101], ((V)(0.55))), Lit(ref _sh[102], _ln[102], ((V)(0.2))), ((V)("l"))), "to", ref _mc1256[144], ((V)(420D)), Lit(ref _sh[100], _ln[100], ((V)((-0.5))), ((V)((-4D)))), ((V)("io"))), "osc", ((V)(700D)), ((V)(3D)), Lit(ref _sh[98], _ln[98], ((V)(0.5))), Lit(ref _sh[99], _ln[99], ((V)(0.15))), ((V)("l"))), "to", ref _mc1256[145], ((V)(200D)), Lit(ref _sh[97], _ln[97], ((V)(0D))));
return InvokeC(t_1255, "back", ref _mc1256[146], ((V)(380D)));
return default;
}, 1, "up", false)).Put("slurp", Fn((V _self1257, int _argc1258, V t_1264, V _a1261, V _a1262, V _a1263, V[] _rest1259) => {
MC[] _mc1267 = _mc;
IC[] _ic1266 = _ic;
V B_1265 = default;
if (_self1257.IsNullish) _self1257 = GlobalV;
B_1265 = GetC(t_1264, "B", ref _ic1266[206]);
InvokeC(InvokeC(Invoke(InvokeC(t_1264, "to", ref _mc1267[147], ((V)(280D)), Lit(ref _sh[107], _ln[107], ((V)((ToNum(GetC(B_1265, "pitch", ref _ic1266[209])) - 0.16))), Add(GetC(B_1265, "sq", ref _ic1266[210]), ((V)(0.04))), ((V)(0.6))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(6D)), Lit(ref _sh[105], _ln[105], ((V)(0.6)), Add(GetC(B_1265, "sq", ref _ic1266[207]), ((V)(0.05)))), Lit(ref _sh[106], _ln[106], ((V)(0.1)), Add(GetC(B_1265, "sq", ref _ic1266[208]), ((V)(0.03)))), ((V)("l"))), "fx", ref _mc1267[148], ((V)("drop")), ((V)("mouth")), ((V)(3D))), "to", ref _mc1267[149], ((V)(160D)), Lit(ref _sh[104], _ln[104], ((V)(0D))));
return InvokeC(t_1264, "back", ref _mc1267[150], ((V)(320D)));
return default;
}, 1, "slurp", false)).Put("lick", Fn((V _self1268, int _argc1269, V t_1275, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
MC[] _mc1276 = _mc;
if (_self1268.IsNullish) _self1268 = GlobalV;
InvokeC(Invoke(InvokeC(t_1275, "to", ref _mc1276[151], ((V)(300D)), Lit(ref _sh[111], _ln[111], ((V)((-0.04))), ((V)(0D)), ((V)(0.5)), ((V)(1D))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[109], _ln[109], ((V)(0.65))), Lit(ref _sh[110], _ln[110], ((V)(0.15))), ((V)("s"))), "to", ref _mc1276[152], ((V)(160D)), Lit(ref _sh[108], _ln[108], ((V)(0D))));
return InvokeC(t_1275, "back", ref _mc1276[153], ((V)(360D)));
return default;
}, 1, "lick", false)).Put("tummy", Fn((V _self1277, int _argc1278, V t_1284, V X_1285, V _a1282, V _a1283, V[] _rest1279) => {
MC[] _mc1286 = _mc;
IC[] _ic1287 = _ic;
if (_self1277.IsNullish) _self1277 = GlobalV;
InvokeC(BEAT_13, "belly", ref _mc1286[154], t_1284, ((V)((-1D))));
InvokeC(InvokeC(InvokeC(t_1284, "to", ref _mc1286[155], ((V)(240D)), Call(o_21, V.Undef, Lit(ref _sh[112], _ln[112], ((V)(1D)), ((V)(1D)), ((V)(0.6))), GetC(X_1285, "cheer", ref _ic1287[211])), ((V)("o"))), "fx", ref _mc1286[156], ((V)("heart")), ((V)("head")), ((V)(2D))), "wait", ref _mc1286[157], ((V)(300D)));
return InvokeC(t_1284, "back", ref _mc1286[158], ((V)(380D)));
return default;
}, 2, "tummy", false)).Put("hic", Fn((V _self1288, int _argc1289, V t_1295, V _a1292, V _a1293, V _a1294, V[] _rest1290) => {
MC[] _mc1300 = _mc;
IC[] _ic1297 = _ic;
V B_1296 = default;
if (_self1288.IsNullish) _self1288 = GlobalV;
B_1296 = GetC(t_1295, "B", ref _ic1297[212]);
{
double i_1298 = 0;
i_1298 = 0D;
while (true) {
if (!((i_1298 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_1295, "to", ref _mc1300[159], ((V)(80D)), Lit(ref _sh[114], _ln[114], ((V)((ToNum(GetC(B_1296, "sq", ref _ic1297[214])) - 0.07))), ((V)(1.8)), ((V)(0.9)), ((V)(0.2))), ((V)("o"))), "to", ref _mc1300[160], ((V)(160D)), Lit(ref _sh[113], _ln[113], GetC(B_1296, "sq", ref _ic1297[213]), ((V)(0D))), ((V)("i"))), "fx", ref _mc1300[161], ((V)("bubble")), ((V)("mouth")), ((V)(1D))), "wait", ref _mc1300[162], ((V)(420D)));
i_1298++;
}
}
InvokeC(BEAT_13, "giggle", ref _mc1300[163], t_1295, ((V)((-1D))));
return t_1295;
return default;
}, 1, "hic", false)).V;
DS0_54 = Call(S0_39, V.Undef, Lit(ref _sh[115], _ln[115], ((V)((-0.16))), ((V)(0.7)), ((V)(28D)), ((V)(30D)), ((V)(0.6))), Call(hand_14, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)((-1D)))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(0D))));
DSB_55 = NewObj(5).Put("scrub", Fn((V _self1301, int _argc1302, V t_1308, V X_1309, V rec_1310, V _a1307, V[] _rest1303) => {
MC[] _mc1314 = _mc;
IC[] _ic1313 = _ic;
V B_1311 = default;
V a_1312 = default;
if (_self1301.IsNullish) _self1301 = GlobalV;
B_1311 = GetC(t_1308, "B", ref _ic1313[215]);
a_1312 = GetC(t_1308, "t", ref _ic1313[216]);
InvokeC(t_1308, "to", ref _mc1314[164], ((V)(200D)), Lit(ref _sh[116], _ln[116], ((V)(0.3)), ((V)(0.9))));
{
double i_1315 = 0;
i_1315 = 0D;
while (true) {
if (!((i_1315 < 8D))) break;
InvokeC(InvokeC(t_1308, "to", ref _mc1314[165], ((V)(115D)), Lit(ref _sh[118], _ln[118], ((V)((ToNum(GetC(B_1311, "hRx", ref _ic1313[219])) - 2.4))), ((V)((ToNum(GetC(B_1311, "hRy", ref _ic1313[220])) - 1.6)))), ((V)("l"))), "to", ref _mc1314[166], ((V)(115D)), Lit(ref _sh[117], _ln[117], Add(GetC(B_1311, "hRx", ref _ic1313[217]), ((V)(1D))), Add(GetC(B_1311, "hRy", ref _ic1313[218]), ((V)(1.4)))), ((V)("l")));
if (((i_1315 % 3D) == 0D)) {
InvokeC(t_1308, "fx", ref _mc1314[167], ((V)("foam")), ((V)("pawR")), ((V)(2D)));
}
i_1315++;
}
}
Call(push_46, V.Undef, rec_1310, ((V)("sc")), Arr(a_1312, GetC(t_1308, "t", ref _ic1313[221])));
return InvokeC(t_1308, "back", ref _mc1314[168], ((V)(260D)));
return default;
}, 3, "scrub", false)).Put("rinse", Fn((V _self1317, int _argc1318, V t_1324, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
MC[] _mc1327 = _mc;
IC[] _ic1326 = _ic;
V B_1325 = default;
if (_self1317.IsNullish) _self1317 = GlobalV;
B_1325 = GetC(t_1324, "B", ref _ic1326[222]);
InvokeC(InvokeC(Invoke(InvokeC(t_1324, "to", ref _mc1327[169], ((V)(300D)), Lit(ref _sh[121], _ln[121], Add(GetC(B_1325, "hLy", ref _ic1326[225]), ((V)(3D))), Add(GetC(B_1325, "hRy", ref _ic1326[226]), ((V)(3D))), ((V)(22D)), ((V)(24D)), ((V)(0.9))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(4D)), Lit(ref _sh[119], _ln[119], ((V)(3D)), Add(GetC(B_1325, "hLx", ref _ic1326[223]), ((V)(1.4)))), Lit(ref _sh[120], _ln[120], ((V)((-3D))), ((V)((ToNum(GetC(B_1325, "hLx", ref _ic1326[224])) - 1D)))), ((V)("s"))), "fx", ref _mc1327[170], ((V)("drop")), ((V)("pawL")), ((V)(4D))), "fx", ref _mc1327[171], ((V)("splash")), ((V)("pawL")), ((V)(2D)));
return InvokeC(t_1324, "back", ref _mc1327[172], ((V)(320D)));
return default;
}, 1, "rinse", false)).Put("squeak", Fn((V _self1328, int _argc1329, V t_1335, V _a1332, V _a1333, V _a1334, V[] _rest1330) => {
MC[] _mc1338 = _mc;
IC[] _ic1337 = _ic;
V B_1336 = default;
if (_self1328.IsNullish) _self1328 = GlobalV;
B_1336 = GetC(t_1335, "B", ref _ic1337[227]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1335, "to", ref _mc1338[173], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-11D)))), Lit(ref _sh[124], _ln[124], ((V)(54D)), Add(GetC(B_1336, "pitch", ref _ic1337[228]), ((V)(0.22))), ((V)((-0.3))), ((V)((-0.5))), ((V)(0.5)))), ((V)("io"))), "fx", ref _mc1338[174], ((V)("spark")), ((V)("pawL")), ((V)(4D))), "to", ref _mc1338[175], ((V)(200D)), Lit(ref _sh[123], _ln[123], ((V)(1D)), ((V)(0.5)), ((V)(1D)), ((V)(0.7))), ((V)("o"))), "wait", ref _mc1338[176], ((V)(500D))), "to", ref _mc1338[177], ((V)(160D)), Lit(ref _sh[122], _ln[122], ((V)(0D))));
return InvokeC(t_1335, "back", ref _mc1338[178], ((V)(400D)));
return default;
}, 1, "squeak", false)).Put("stack", Fn((V _self1339, int _argc1340, V t_1346, V X_1347, V rec_1348, V _a1345, V[] _rest1341) => {
MC[] _mc1352 = _mc;
IC[] _ic1351 = _ic;
V B_1349 = default;
V a_1350 = default;
if (_self1339.IsNullish) _self1339 = GlobalV;
B_1349 = GetC(t_1346, "B", ref _ic1351[229]);
a_1350 = GetC(t_1346, "t", ref _ic1351[230]);
InvokeC(InvokeC(t_1346, "to", ref _mc1352[179], ((V)(420D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(16D)), ((V)(2D))), Lit(ref _sh[126], _ln[126], ((V)(34D)), ((V)(0.8)), ((V)(3D)), ((V)(0.8)), ((V)(0.6)))), ((V)("io"))), "to", ref _mc1352[180], ((V)(140D)), Lit(ref _sh[125], _ln[125], ((V)(4D)), Add(GetC(B_1349, "sq", ref _ic1351[231]), ((V)(0.03)))), ((V)("i")));
Call(push_46, V.Undef, rec_1348, ((V)("st")), Arr(a_1350, GetC(t_1346, "t", ref _ic1351[232])));
InvokeC(t_1346, "wait", ref _mc1352[181], ((V)(200D)));
return InvokeC(t_1346, "back", ref _mc1352[182], ((V)(420D)));
return default;
}, 3, "stack", false)).Put("bubble", Fn((V _self1353, int _argc1354, V t_1360, V _a1357, V _a1358, V _a1359, V[] _rest1355) => {
MC[] _mc1361 = _mc;
if (_self1353.IsNullish) _self1353 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1360, "to", ref _mc1361[183], ((V)(260D)), Lit(ref _sh[129], _ln[129], ((V)(0.8)), ((V)(0D)), ((V)(0D)), ((V)((-0.4))), ((V)(0.12)))), "to", ref _mc1361[184], ((V)(500D)), Lit(ref _sh[128], _ln[128], ((V)(0.2)), ((V)(0.2)), ((V)(0.4))), ((V)("s"))), "fx", ref _mc1361[185], ((V)("bubble")), ((V)("mouth")), ((V)(2D))), "to", ref _mc1361[186], ((V)(200D)), Lit(ref _sh[127], _ln[127], ((V)(0.8)), ((V)(0.4)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc1361[187], ((V)(300D)));
InvokeC(BEAT_13, "giggle", ref _mc1361[188], t_1360, ((V)(1D)));
return t_1360;
return default;
}, 1, "bubble", false)).V;
PLATE_56 = Fn((V _arrowThis1369, int _argc1362, V d_1368, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
return ((V)(string.Concat("<ellipse cx=\"0\" cy=\"0\" rx=\"6\" ry=\"2.4\" fill=\"#ffffff\" stroke=\"#9fb4c9\" stroke-width=\"0.45\"/><ellipse cx=\"0\" cy=\"-0.2\" rx=\"3.8\" ry=\"1.3\" fill=\"none\" stroke=\"#5ab4f0\" stroke-width=\"0.4\" opacity=\"0.8\"/>", (GtN(d_1368, 0.03) ? JsStrBuf.Begin().S("<g opacity=\"").V(Call(r2_30, V.Undef, d_1368)).S("\">").V(Call(ci_32, V.Undef, ((V)((-2D))), ((V)((-0.2))), ((V)(0.9)), ((V)("#c9a46a")))).V(Call(ci_32, V.Undef, ((V)(1.6)), ((V)(0.4)), ((V)(0.7)), ((V)("#b9864a")))).V(Call(ci_32, V.Undef, ((V)(0.4)), ((V)((-0.6))), ((V)(0.5)), ((V)("#d9b07a")))).S("</g>").End() : ""))));
}, 1, "", true);
SPONGE_57 = ((V)("<rect x=\"-2.4\" y=\"-1.6\" width=\"4.8\" height=\"3.2\" rx=\"0.7\" fill=\"#ffd24a\" stroke=\"#d9a22a\" stroke-width=\"0.35\"/><rect x=\"-2.4\" y=\"-1.6\" width=\"4.8\" height=\"1.1\" rx=\"0.5\" fill=\"#7cc35a\" stroke=\"#4f8f3a\" stroke-width=\"0.3\"/>"));
GR0_59 = Call(S0_39, V.Undef, Lit(ref _sh[130], _ln[130], ((V)((-0.12))), ((V)(0.6)), ((V)(40D)), ((V)(18D)), ((V)(0.8)), ((V)(0.4))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-4D)))), Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(2D))));
GRB_60 = NewObj(6).Put("poke", Fn((V _self1370, int _argc1371, V t_1377, V _a1374, V _a1375, V _a1376, V[] _rest1372) => {
MC[] _mc1380 = _mc;
IC[] _ic1379 = _ic;
V B_1378 = default;
if (_self1370.IsNullish) _self1370 = GlobalV;
B_1378 = GetC(t_1377, "B", ref _ic1379[233]);
InvokeC(Invoke(InvokeC(t_1377, "to", ref _mc1380[189], ((V)(200D)), Lit(ref _sh[133], _ln[133], ((V)(0.2)))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[131], _ln[131], Add(GetC(B_1378, "hRy", ref _ic1379[234]), ((V)(2.4))), ((V)((ToNum(GetC(B_1378, "armR", ref _ic1379[235])) - 4D)))), Lit(ref _sh[132], _ln[132], GetC(B_1378, "hRy", ref _ic1379[236]), GetC(B_1378, "armR", ref _ic1379[237])), ((V)("io"))), "fx", ref _mc1380[190], ((V)("gust")), ((V)("pawR")), ((V)(1D)));
return InvokeC(t_1377, "back", ref _mc1380[191], ((V)(260D)));
return default;
}, 1, "poke", false)).Put("flip", Fn((V _self1381, int _argc1382, V t_1388, V X_1389, V rec_1390, V _a1387, V[] _rest1383) => {
MC[] _mc1393 = _mc;
IC[] _ic1392 = _ic;
V B_1391 = default;
if (_self1381.IsNullish) _self1381 = GlobalV;
B_1391 = GetC(t_1388, "B", ref _ic1392[238]);
InvokeC(t_1388, "to", ref _mc1393[192], ((V)(240D)), Lit(ref _sh[134], _ln[134], Add(GetC(B_1391, "hRy", ref _ic1392[239]), ((V)(3D))), ((V)((ToNum(GetC(B_1391, "armR", ref _ic1392[240])) - 8D))), Add(GetC(B_1391, "sq", ref _ic1392[241]), ((V)(0.04))), ((V)(0.3))), ((V)("io")));
Call(push_46, V.Undef, rec_1390, ((V)("fl")), GetC(t_1388, "t", ref _ic1392[242]));
InvokeC(t_1388, "to", ref _mc1393[193], ((V)(150D)), Lit(ref _sh[135], _ln[135], ((V)((ToNum(GetC(B_1391, "hRy", ref _ic1392[243])) - 7D))), Add(GetC(B_1391, "armR", ref _ic1392[244]), ((V)(30D))), ((V)((ToNum(GetC(B_1391, "sq", ref _ic1392[245])) - 0.03))), ((V)((-0.6))), Add(GetC(B_1391, "pitch", ref _ic1392[246]), ((V)(0.2))), ((V)(0.4)), ((V)(0.6))), ((V)("o")));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1388, "to", ref _mc1393[194], ((V)(320D)), Lit(ref _sh[138], _ln[138], ((V)((-0.9))), Add(GetC(B_1391, "pitch", ref _ic1392[251]), ((V)(0.28))), ((V)(0.7))), ((V)("o"))), "to", ref _mc1393[195], ((V)(330D)), Lit(ref _sh[137], _ln[137], GetC(B_1391, "ly", ref _ic1392[247]), GetC(B_1391, "pitch", ref _ic1392[248]), GetC(B_1391, "hRy", ref _ic1392[249]), GetC(B_1391, "armR", ref _ic1392[250])), ((V)("i"))), "fx", ref _mc1393[196], ((V)("gust")), ((V)("pawR")), ((V)(1D))), "to", ref _mc1393[197], ((V)(220D)), Lit(ref _sh[136], _ln[136], ((V)(0.7)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc1393[198], ((V)(300D)));
return InvokeC(t_1388, "back", ref _mc1393[199], ((V)(320D)));
return default;
}, 3, "flip", false)).Put("smoke", Fn((V _self1394, int _argc1395, V t_1401, V _a1398, V _a1399, V _a1400, V[] _rest1396) => {
MC[] _mc1404 = _mc;
IC[] _ic1403 = _ic;
V B_1402 = default;
if (_self1394.IsNullish) _self1394 = GlobalV;
B_1402 = GetC(t_1401, "B", ref _ic1403[252]);
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1401, "to", ref _mc1404[200], ((V)(260D)), Lit(ref _sh[142], _ln[142], ((V)((-1D))), Add(GetC(B_1402, "pitch", ref _ic1403[253]), ((V)(0.14))), ((V)(0.8)), ((V)(0.9)), ((V)(0.4))), ((V)("o"))), "osc", ((V)(1200D)), ((V)(5D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(2D)), ((V)((-6D)))), Lit(ref _sh[140], _ln[140], ((V)(72D)))), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(2D)), ((V)((-4D)))), Lit(ref _sh[141], _ln[141], ((V)(44D)))), ((V)("io"))), "fx", ref _mc1404[201], ((V)("sweat")), ((V)("head")), ((V)(1D))), "to", ref _mc1404[202], ((V)(220D)), Lit(ref _sh[139], _ln[139], ((V)(0D)), ((V)(0.3)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc1404[203], ((V)("gust")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1401, "back", ref _mc1404[204], ((V)(400D)));
return default;
}, 1, "smoke", false)).Put("season", Fn((V _self1405, int _argc1406, V t_1412, V _a1409, V _a1410, V _a1411, V[] _rest1407) => {
MC[] _mc1413 = _mc;
if (_self1405.IsNullish) _self1405 = GlobalV;
InvokeC(Invoke(InvokeC(t_1412, "to", ref _mc1413[205], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(4D)), ((V)((-6D)))), Lit(ref _sh[145], _ln[145], ((V)(64D)), ((V)(0.4)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(5D)), Lit(ref _sh[143], _ln[143], ((V)((-8D))), ((V)(1D))), Lit(ref _sh[144], _ln[144], ((V)((-5D))), ((V)((-1D)))), ((V)("l"))), "fx", ref _mc1413[206], ((V)("sand")), ((V)("pawL")), ((V)(4D)));
return InvokeC(t_1412, "back", ref _mc1413[207], ((V)(320D)));
return default;
}, 1, "season", false)).Put("sniff", Fn((V _self1414, int _argc1415, V t_1421, V _a1418, V _a1419, V _a1420, V[] _rest1416) => {
MC[] _mc1422 = _mc;
if (_self1414.IsNullish) _self1414 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1421, "to", ref _mc1422[208], ((V)(380D)), Lit(ref _sh[147], _ln[147], ((V)((-0.04))), ((V)(0.7)), ((V)(1D)), ((V)(0.7)), ((V)(0.2))), ((V)("s"))), "fx", ref _mc1422[209], ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc1422[210], ((V)(600D))), "to", ref _mc1422[211], ((V)(200D)), Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(0.4)), ((V)(0D))), ((V)("o")));
return InvokeC(t_1421, "back", ref _mc1422[212], ((V)(360D)));
return default;
}, 1, "sniff", false)).Put("serve", Fn((V _self1423, int _argc1424, V t_1430, V X_1431, V rec_1432, V _a1429, V[] _rest1425) => {
MC[] _mc1435 = _mc;
IC[] _ic1434 = _ic;
V a_1433 = default;
if (_self1423.IsNullish) _self1423 = GlobalV;
a_1433 = GetC(t_1430, "t", ref _ic1434[254]);
InvokeC(t_1430, "to", ref _mc1435[213], ((V)(320D)), Call(o_21, V.Undef, Lit(ref _sh[148], _ln[148], ((V)(140D)), ((V)((-10D))), ((V)(2D)), ((V)((-0.6))), ((V)(0.12)), ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(0.4))), GetC(X_1431, "cheer", ref _ic1434[255])), ((V)("o")));
if (Truthy(GetC(X_1431, "cheerFx", ref _ic1434[256]))) {
InvokeSpread(t_1430, "fx", new ArrBuilder().Spread(GetC(X_1431, "cheerFx", ref _ic1434[257])).V);
} else {
InvokeC(t_1430, "fx", ref _mc1435[214], ((V)("spark")), ((V)("pawR")), ((V)(3D)));
}
InvokeC(t_1430, "wait", ref _mc1435[215], ((V)(800D)));
Call(push_46, V.Undef, rec_1432, ((V)("sv")), Arr(a_1433, GetC(t_1430, "t", ref _ic1434[258])));
return InvokeC(t_1430, "back", ref _mc1435[216], ((V)(420D)));
return default;
}, 3, "serve", false)).V;
TONGS_61 = ((V)("<path d=\"M0-0.6L13-1.6M0 0.6L13 1.6\" stroke=\"#9aa3b2\" stroke-width=\"0.9\" stroke-linecap=\"round\"/><path d=\"M-2.4-0.8H1V0.8H-2.4Z\" fill=\"#3b2a24\"/><path d=\"M12.4-2.4L14.2-1.2M12.4 2.4L14.2 1.2\" stroke=\"#7a8392\" stroke-width=\"0.7\" stroke-linecap=\"round\"/>"));
PATTY_62 = Fn((V _arrowThis1443, int _argc1436, V k_1442, V _a1439, V _a1440, V _a1441, V[] _rest1437) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"4.4\" ry=\"1.7\" fill=\"").V(Call(mixC_45, V.Undef, ((V)("#e98a8a")), ((V)("#7a4428")), k_1442)).S("\" stroke=\"#5a3018\" stroke-width=\"0.4\"/><path d=\"M-2.6-0.3H2.6M-1.6 0.6H1.8\" stroke=\"#3a1e10\" stroke-width=\"0.45\" opacity=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(k_1442) * 0.8))))).S("\"/><ellipse cx=\"-1.4\" cy=\"-0.7\" rx=\"1.4\" ry=\"0.4\" fill=\"#ffffff\" opacity=\"0.25\"/>").End()));
}, 1, "", true);
TW0_64 = Call(S0_39, V.Undef, Lit(ref _sh[149], _ln[149], ((V)(0.7)), ((V)(0.4)), ((V)((-0.04)))));
TWB_65 = NewObj(3).Put("tap", Fn((V _self1444, int _argc1445, V t_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
MC[] _mc1452 = _mc;
if (_self1444.IsNullish) _self1444 = GlobalV;
Invoke(InvokeC(t_1451, "to", ref _mc1452[217], ((V)(300D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(4D)), ((V)(4D))), Lit(ref _sh[152], _ln[152], ((V)(30D)), ((V)(30D)), ((V)(0.3))))), "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[150], _ln[150], ((V)(1.4))), Lit(ref _sh[151], _ln[151], ((V)(0D))), ((V)("o")));
return InvokeC(t_1451, "back", ref _mc1452[218], ((V)(300D)));
return default;
}, 1, "tap", false)).Put("peek", Fn((V _self1453, int _argc1454, V t_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
MC[] _mc1461 = _mc;
if (_self1453.IsNullish) _self1453 = GlobalV;
InvokeC(InvokeC(InvokeC(t_1460, "to", ref _mc1461[219], ((V)(380D)), Lit(ref _sh[154], _ln[154], ((V)(0.9)), ((V)((-0.22))), ((V)(0.9)), ((V)(0.8)), ((V)(0.6)), ((V)(0.04))), ((V)("io"))), "wait", ref _mc1461[220], ((V)(700D))), "to", ref _mc1461[221], ((V)(200D)), Lit(ref _sh[153], _ln[153], ((V)(0.2))));
return InvokeC(t_1460, "back", ref _mc1461[222], ((V)(380D)));
return default;
}, 1, "peek", false)).Put("rub", Fn((V _self1462, int _argc1463, V t_1469, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
MC[] _mc1470 = _mc;
if (_self1462.IsNullish) _self1462 = GlobalV;
Invoke(InvokeC(t_1469, "to", ref _mc1470[223], ((V)(300D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)((-5D)))), Lit(ref _sh[157], _ln[157], ((V)(36D)), ((V)(36D)), ((V)(0.6)), ((V)(1D)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(1100D)), ((V)(6D)), Lit(ref _sh[155], _ln[155], ((V)(11D)), ((V)((-7D)))), Lit(ref _sh[156], _ln[156], ((V)(7D)), ((V)((-11D)))), ((V)("l")));
return InvokeC(t_1469, "back", ref _mc1470[224], ((V)(340D)));
return default;
}, 1, "rub", false)).V;
TOAST_66 = ((V)("<path d=\"M-3-3Q-3.6-4.6-2-4.8Q0-5.6 2-4.8Q3.6-4.6 3-3V3.2H-3Z\" fill=\"#d9964a\" stroke=\"#9a5a24\" stroke-width=\"0.45\"/><path d=\"M-2.2-2.8Q-2.4-3.8-1.4-3.9Q0-4.5 1.4-3.9Q2.4-3.8 2.2-2.8V2.4H-2.2Z\" fill=\"#f2d08a\"/>"));
POB_68 = NewObj(3).Put("big", Fn((V _self1471, int _argc1472, V t_1478, V X_1479, V _a1476, V _a1477, V[] _rest1473) => {
MC[] _mc1487 = _mc;
IC[] _ic1483 = _ic;
V B_1480 = default;
V L_1481 = default;
V Q_1482 = default;
if (_self1471.IsNullish) _self1471 = GlobalV;
B_1480 = GetC(t_1478, "B", ref _ic1483[259]);
L_1481 = (GetC(B_1480, "lift", ref _ic1483[260]) is var _t1484 && Truthy(_t1484) ? _t1484 : ((V)(0D)));
Q_1482 = (GetC(B_1480, "sq", ref _ic1483[261]) is var _t1485 && Truthy(_t1485) ? _t1485 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1478, "to", ref _mc1487[225], ((V)(160D)), Lit(ref _sh[162], _ln[162], Add(Q_1482, ((V)(0.14))), ((V)((ToNum(L_1481) - 1D)))), ((V)("i"))), "to", ref _mc1487[226], ((V)(300D)), Call(o_21, V.Undef, Lit(ref _sh[161], _ln[161], ((V)((ToNum(Q_1482) - 0.1))), Add(L_1481, ((V)(8D))), ((V)(130D)), ((V)(130D)), ((V)(0.5)), ((V)(1D)), ((V)(0.4))), (GetC(X_1479, "tk", ref _ic1483[264]) is var _t1486 && Truthy(_t1486) ? _t1486 : NewObj(0).V)), ((V)("o"))), "to", ref _mc1487[227], ((V)(280D)), Lit(ref _sh[160], _ln[160], L_1481, Add(Q_1482, ((V)(0.22))), GetC(B_1480, "armL", ref _ic1483[262]), GetC(B_1480, "armR", ref _ic1483[263])), ((V)("i"))), "to", ref _mc1487[228], ((V)(200D)), Lit(ref _sh[159], _ln[159], ((V)((ToNum(Q_1482) - 0.04)))), ((V)("o"))), "to", ref _mc1487[229], ((V)(160D)), Lit(ref _sh[158], _ln[158], Q_1482), ((V)("io")));
return InvokeC(t_1478, "back", ref _mc1487[230], ((V)(300D)));
return default;
}, 2, "big", false)).Put("rock", Fn((V _self1488, int _argc1489, V t_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
MC[] _mc1499 = _mc;
IC[] _ic1497 = _ic;
V L_1496 = default;
if (_self1488.IsNullish) _self1488 = GlobalV;
L_1496 = (GetC(GetC(t_1495, "B", ref _ic1497[265]), "lift", ref _ic1497[266]) is var _t1498 && Truthy(_t1498) ? _t1498 : ((V)(0D)));
Invoke(t_1495, "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[163], _ln[163], ((V)(6D)), Add(L_1496, ((V)(1.6))), ((V)(1D))), Lit(ref _sh[164], _ln[164], ((V)((-6D))), Add(L_1496, ((V)(1.6))), ((V)((-1D)))), ((V)("s")));
return InvokeC(t_1495, "back", ref _mc1499[231], ((V)(300D)));
return default;
}, 1, "rock", false)).Put("spinb", Fn((V _self1500, int _argc1501, V t_1507, V _a1504, V _a1505, V _a1506, V[] _rest1502) => {
MC[] _mc1513 = _mc;
IC[] _ic1510 = _ic;
V L_1508 = default;
V Q_1509 = default;
if (_self1500.IsNullish) _self1500 = GlobalV;
L_1508 = (GetC(GetC(t_1507, "B", ref _ic1510[267]), "lift", ref _ic1510[268]) is var _t1511 && Truthy(_t1511) ? _t1511 : ((V)(0D)));
Q_1509 = (GetC(GetC(t_1507, "B", ref _ic1510[269]), "sq", ref _ic1510[270]) is var _t1512 && Truthy(_t1512) ? _t1512 : ((V)(0D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_1507, "to", ref _mc1513[232], ((V)(140D)), Lit(ref _sh[168], _ln[168], Add(Q_1509, ((V)(0.12)))), ((V)("i"))), "to", ref _mc1513[233], ((V)(500D)), Lit(ref _sh[167], _ln[167], ((V)(360D)), Add(L_1508, ((V)(5D))), ((V)((ToNum(Q_1509) - 0.06))), ((V)(1D))), ((V)("io"))), "to", ref _mc1513[234], ((V)(10D)), Lit(ref _sh[166], _ln[166], ((V)(0D)))), "to", ref _mc1513[235], ((V)(200D)), Lit(ref _sh[165], _ln[165], L_1508, Add(Q_1509, ((V)(0.12)))), ((V)("i")));
return InvokeC(t_1507, "back", ref _mc1513[236], ((V)(260D)));
return default;
}, 1, "spinb", false)).V;
SP0_69 = Call(o_21, V.Undef, BATH0_36, Lit(ref _sh[169], _ln[169], ((V)(0.48)), ((V)(5D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(0.6)), ((V)(0D))), Call(both_15, V.Undef, ((V)(2D)), ((V)((-2D)))));
SPB_70 = NewObj(6).Put("slap", Fn((V _self1514, int _argc1515, V t_1521, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
MC[] _mc1527 = _mc;
IC[] _ic1523 = _ic;
V Q_1522 = default;
if (_self1514.IsNullish) _self1514 = GlobalV;
Q_1522 = (GetC(GetC(t_1521, "B", ref _ic1523[271]), "sq", ref _ic1523[272]) is var _t1524 && Truthy(_t1524) ? _t1524 : ((V)(0D)));
{
double i_1525 = 0;
i_1525 = 0D;
while (true) {
if (!((i_1525 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_1521, "to", ref _mc1527[237], ((V)(200D)), Lit(ref _sh[171], _ln[171], ((V)(96D)), ((V)(96D)), ((V)((-6D))), ((V)((-6D))), ((V)(0.4)), ((V)(1D))), ((V)("o"))), "to", ref _mc1527[238], ((V)(130D)), Lit(ref _sh[170], _ln[170], ((V)(26D)), ((V)(26D)), ((V)(3D)), ((V)(3D)), Add(Q_1522, ((V)(0.05))), ((V)(0.6))), ((V)("i"))), "fx", ref _mc1527[239], ((V)("splash")), ((V)("body")), ((V)(5D)));
i_1525++;
}
}
return InvokeC(t_1521, "back", ref _mc1527[240], ((V)(320D)));
return default;
}, 1, "slap", false)).Put("kick", Fn((V _self1528, int _argc1529, V t_1535, V _a1532, V _a1533, V _a1534, V[] _rest1530) => {
MC[] _mc1541 = _mc;
IC[] _ic1538 = _ic;
V B_1536 = default;
V Q_1537 = default;
if (_self1528.IsNullish) _self1528 = GlobalV;
B_1536 = GetC(t_1535, "B", ref _ic1538[273]);
Q_1537 = (GetC(B_1536, "sq", ref _ic1538[274]) is var _t1539 && Truthy(_t1539) ? _t1539 : ((V)(0D)));
InvokeC(InvokeC(Invoke(InvokeC(t_1535, "to", ref _mc1541[241], ((V)(200D)), Lit(ref _sh[174], _ln[174], ((V)((-0.6))), Add((GetC(B_1536, "pitch", ref _ic1538[275]) is var _t1540 && Truthy(_t1540) ? _t1540 : ((V)(0D))), ((V)(0.12))))), "osc", ((V)(1200D)), ((V)(6D)), Lit(ref _sh[172], _ln[172], ((V)(3D)), ((V)(0D)), Add(Q_1537, ((V)(0.02)))), Lit(ref _sh[173], _ln[173], ((V)(0D)), ((V)(3D)), Q_1537), ((V)("l"))), "fx", ref _mc1541[242], ((V)("splash")), ((V)("belly")), ((V)(4D))), "fx", ref _mc1541[243], ((V)("drop")), ((V)("belly")), ((V)(3D)));
return InvokeC(t_1535, "back", ref _mc1541[244], ((V)(320D)));
return default;
}, 1, "kick", false)).Put("soak", Fn((V _self1542, int _argc1543, V t_1549, V _a1546, V _a1547, V _a1548, V[] _rest1544) => {
MC[] _mc1554 = _mc;
IC[] _ic1551 = _ic;
V B_1550 = default;
if (_self1542.IsNullish) _self1542 = GlobalV;
B_1550 = GetC(t_1549, "B", ref _ic1551[276]);
InvokeC(InvokeC(t_1549, "to", ref _mc1554[245], ((V)(400D)), Lit(ref _sh[175], _ln[175], Add((GetC(B_1550, "pitch", ref _ic1551[277]) is var _t1552 && Truthy(_t1552) ? _t1552 : ((V)(0D))), ((V)(0.25))), ((V)(0.7)), Add((GetC(B_1550, "wd", ref _ic1551[278]) is var _t1553 && Truthy(_t1553) ? _t1553 : ((V)(0D))), ((V)(0.18))), ((V)((-0.6))), ((V)(1D))), ((V)("s"))), "wait", ref _mc1554[246], ((V)(900D)));
return InvokeC(t_1549, "back", ref _mc1554[247], ((V)(400D)), V.Null, ((V)("s")));
return default;
}, 1, "soak", false)).Put("atyou", Fn((V _self1555, int _argc1556, V t_1562, V _a1559, V _a1560, V _a1561, V[] _rest1557) => {
MC[] _mc1563 = _mc;
if (_self1555.IsNullish) _self1555 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1562, "to", ref _mc1563[248], ((V)(300D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(10D)), ((V)(2D))), Lit(ref _sh[177], _ln[177], ((V)(30D)), ((V)(30D)), ((V)(0.5)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "to", ref _mc1563[249], ((V)(140D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(8D)), ((V)((-10D)))), Lit(ref _sh[176], _ln[176], ((V)(80D)), ((V)(80D)), ((V)(0.5)))), ((V)("o"))), "fx", ref _mc1563[250], ((V)("splash")), ((V)("head")), ((V)(7D))), "fx", ref _mc1563[251], ((V)("drop")), ((V)("head")), ((V)(4D))), "wait", ref _mc1563[252], ((V)(200D)));
InvokeC(BEAT_13, "giggle", ref _mc1563[253], t_1562, ((V)(1D)));
return t_1562;
return default;
}, 1, "atyou", false)).Put("duck", Fn((V _self1564, int _argc1565, V t_1571, V _a1568, V _a1569, V _a1570, V[] _rest1566) => {
MC[] _mc1572 = _mc;
if (_self1564.IsNullish) _self1564 = GlobalV;
InvokeC(Invoke(InvokeC(t_1571, "to", ref _mc1572[254], ((V)(300D)), Lit(ref _sh[181], _ln[181], ((V)(1D)), ((V)(0.6)), ((V)(0.7)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[179], _ln[179], ((V)((-0.6))), ((V)((-0.7)))), Lit(ref _sh[180], _ln[180], ((V)(0.6)), ((V)(0.7))), ((V)("s"))), "to", ref _mc1572[255], ((V)(300D)), Lit(ref _sh[178], _ln[178], ((V)(0D)), ((V)(0D))));
return InvokeC(t_1571, "back", ref _mc1572[256], ((V)(300D)));
return default;
}, 1, "duck", false)).Put("wave", Fn((V _self1573, int _argc1574, V t_1580, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
MC[] _mc1581 = _mc;
if (_self1573.IsNullish) _self1573 = GlobalV;
InvokeC(BEAT_13, "wave", ref _mc1581[257], t_1580, ((V)(1D)));
return t_1580;
return default;
}, 1, "wave", false)).V;
PF0_74 = Call(S0_39, V.Undef, Lit(ref _sh[182], _ln[182], ((V)(40D)), ((V)(22D)), ((V)(0.9)), ((V)(0.5)), ((V)(0.1))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-12D)))));
PFB_75 = NewObj(6).Put("sing", Fn((V _self1582, int _argc1583, V t_1589, V _a1586, V _a1587, V _a1588, V[] _rest1584) => {
MC[] _mc1590 = _mc;
if (_self1582.IsNullish) _self1582 = GlobalV;
InvokeC(Invoke(InvokeC(InvokeC(t_1589, "to", ref _mc1590[258], ((V)(220D)), Lit(ref _sh[185], _ln[185], ((V)(0.4)), ((V)(0.4)), ((V)(0.7)))), "fx", ref _mc1590[259], ((V)("note")), ((V)("mouth")), ((V)(1D))), "osc", ((V)(2000D)), ((V)(4D)), Lit(ref _sh[183], _ln[183], ((V)(6D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.5))), Lit(ref _sh[184], _ln[184], ((V)((-6D))), ((V)((-0.6))), ((V)((-0.6))), ((V)(0.15))), ((V)("s"))), "fx", ref _mc1590[260], ((V)("note")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1589, "back", ref _mc1590[261], ((V)(360D)));
return default;
}, 1, "sing", false)).Put("belt", Fn((V _self1591, int _argc1592, V t_1598, V _a1595, V _a1596, V _a1597, V[] _rest1593) => {
MC[] _mc1599 = _mc;
if (_self1591.IsNullish) _self1591 = GlobalV;
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_1598, "to", ref _mc1599[262], ((V)(360D)), Lit(ref _sh[189], _ln[189], ((V)(0.24)), ((V)((-0.6))), ((V)(128D)), ((V)((-2D))), ((V)(0.75)), ((V)(0.6)), ((V)(0.8)), ((V)((-0.05))), ((V)((-0.4)))), ((V)("io"))), "fx", ref _mc1599[263], ((V)("note")), ((V)("mouth")), ((V)(2D))), "osc", ((V)(1200D)), ((V)(8D)), Lit(ref _sh[187], _ln[187], ((V)((-0.03)))), Lit(ref _sh[188], _ln[188], ((V)((-0.06)))), ((V)("l"))), "fx", ref _mc1599[264], ((V)("note")), ((V)("mouth")), ((V)(2D))), "to", ref _mc1599[265], ((V)(240D)), Lit(ref _sh[186], _ln[186], ((V)(0.2))));
return InvokeC(t_1598, "back", ref _mc1599[266], ((V)(420D)));
return default;
}, 1, "belt", false)).Put("point", Fn((V _self1600, int _argc1601, V t_1607, V _a1604, V _a1605, V _a1606, V[] _rest1602) => {
MC[] _mc1608 = _mc;
if (_self1600.IsNullish) _self1600 = GlobalV;
InvokeC(InvokeC(InvokeC(t_1607, "to", ref _mc1608[267], ((V)(300D)), Lit(ref _sh[191], _ln[191], ((V)(150D)), ((V)((-5D))), ((V)((-2D))), ((V)((-0.7))), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)((-5D)))), ((V)("o"))), "wait", ref _mc1608[268], ((V)(600D))), "to", ref _mc1608[269], ((V)(160D)), Lit(ref _sh[190], _ln[190], ((V)(0D))));
return InvokeC(t_1607, "back", ref _mc1608[270], ((V)(360D)));
return default;
}, 1, "point", false)).Put("spin", Fn((V _self1609, int _argc1610, V t_1616, V _a1613, V _a1614, V _a1615, V[] _rest1611) => {
MC[] _mc1617 = _mc;
if (_self1609.IsNullish) _self1609 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1616, "to", ref _mc1617[271], ((V)(160D)), Lit(ref _sh[195], _ln[195], ((V)(0.06)))), "to", ref _mc1617[272], ((V)(560D)), Lit(ref _sh[194], _ln[194], ((V)(360D)), ((V)(110D)), ((V)((-0.04))), ((V)(1D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1617[273], ((V)(10D)), Lit(ref _sh[193], _ln[193], ((V)(0D)))), "to", ref _mc1617[274], ((V)(160D)), Lit(ref _sh[192], _ln[192], ((V)(0.05))), ((V)("o")));
return InvokeC(t_1616, "back", ref _mc1617[275], ((V)(300D)));
return default;
}, 1, "spin", false)).Put("step", Fn((V _self1618, int _argc1619, V t_1625, V _a1622, V _a1623, V _a1624, V[] _rest1620) => {
MC[] _mc1631 = _mc;
IC[] _ic1627 = _ic;
V B_1626 = default;
if (_self1618.IsNullish) _self1618 = GlobalV;
B_1626 = GetC(t_1625, "B", ref _ic1627[279]);
{
double i_1628 = 0;
i_1628 = 0D;
while (true) {
if (!((i_1628 < 4D))) break;
double s_1630 = 0;
s_1630 = (NumTruthy((i_1628 % 2D)) ? (-1D) : 1D);
InvokeC(t_1625, "to", ref _mc1631[276], ((V)(260D)), Lit(ref _sh[196], _ln[196], ((V)((s_1630 * 1.8))), ((V)(((s_1630 > 0D) ? 2D : 0D))), ((V)(((s_1630 > 0D) ? 0D : 2D))), ((V)((s_1630 * 3D))), Add(GetC(B_1626, "armL", ref _ic1627[280]), ((V)(20D)))), ((V)("io")));
i_1628++;
}
}
InvokeC(t_1625, "fx", ref _mc1631[277], ((V)("note")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1625, "back", ref _mc1631[278], ((V)(300D)));
return default;
}, 1, "step", false)).Put("bow", Fn((V _self1632, int _argc1633, V t_1639, V _a1636, V _a1637, V _a1638, V[] _rest1634) => {
MC[] _mc1642 = _mc;
IC[] _ic1641 = _ic;
V B_1640 = default;
if (_self1632.IsNullish) _self1632 = GlobalV;
B_1640 = GetC(t_1639, "B", ref _ic1641[281]);
InvokeC(InvokeC(InvokeC(t_1639, "to", ref _mc1642[279], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(9D)), ((V)(6D))), Lit(ref _sh[198], _ln[198], ((V)(14D)), ((V)((-0.42))), ((V)(0.8)), ((V)(0.1)), ((V)(0.6)), ((V)(1D)))), ((V)("io"))), "wait", ref _mc1642[280], ((V)(700D))), "to", ref _mc1642[281], ((V)(320D)), Lit(ref _sh[197], _ln[197], GetC(B_1640, "pitch", ref _ic1641[282]), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
InvokeC(BEAT_13, "wave", ref _mc1642[282], t_1639, ((V)((-1D))));
InvokeC(t_1639, "fx", ref _mc1642[283], ((V)("heart")), ((V)("head")), ((V)(3D)));
return t_1639;
return default;
}, 1, "bow", false)).V;
MIC_76 = Fn((V _arrowThis1650, int _argc1643, V c_1649, V _a1646, V _a1647, V _a1648, V[] _rest1644) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-1\" y=\"-1.1\" width=\"9\" height=\"2.2\" rx=\"1.1\" fill=\"").V(c_1649).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1649, ((V)(0.6)))).S("\" stroke-width=\"0.4\"/><circle cx=\"10\" cy=\"0\" r=\"2.6\" fill=\"#c9cfdb\" stroke=\"#6a7080\" stroke-width=\"0.45\"/><path d=\"M8.6-1.6L11.4 1.6M8.6 1.6L11.4-1.6M10-2.4V2.4\" stroke=\"#8a90a0\" stroke-width=\"0.3\"/><path d=\"M8.8-1.4Q9.6-2.2 10.8-1.8\" stroke=\"#fff\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.8\"/>").End()));
}, 1, "", true);
micProp_77 = Fn((V _arrowThis1658, int _argc1651, V col_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
return Fn((V _arrowThis1666, int _argc1659, V I_1665, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
IC[] _ic1672 = _ic;
V W_1667 = default;
V f0_1668 = default;
V p_1669 = default;
Tup M_1670 = default;
double d_1671 = 0;
W_1667 = GetC(I_1665, "W", ref _ic1672[283]);
if ((!(Truthy(W_1667)) || !(Truthy(Call(okp_35, V.Undef, GetC(W_1667, "pawR", ref _ic1672[284])))))) {
return ((V)(""));
}
f0_1668 = Call(facing_27, V.Undef, I_1665);
if (LtN(f0_1668, 0.02)) {
return ((V)(""));
}
p_1669 = GetC(W_1667, "pawR", ref _ic1672[285]);
M_1670 = (Truthy(Call(okp_35, V.Undef, GetC(W_1667, "mouth", ref _ic1672[286]))) ? Tup.Of(GetC(W_1667, "mouth", ref _ic1672[287])) : new Tup(((V)((ToNum(GetI(p_1669, 0)) - 8D))), ((V)((ToNum(GetI(p_1669, 1)) - 3D)))));
d_1671 = Hypot((ToNum(M_1670.Get(0)) - ToNum(GetI(p_1669, 0))), (ToNum(M_1670.Get(1)) - ToNum(GetI(p_1669, 1))));
return Call(G_26, V.Undef, GetI(p_1669, 0), GetI(p_1669, 1), ((V)(((FdLibm.Atan2((ToNum(M_1670.Get(1)) - ToNum(GetI(p_1669, 1))), (ToNum(M_1670.Get(0)) - ToNum(GetI(p_1669, 0)))) * 180D) / System.Math.PI))), ((V)((ToNum(Call(cl_29, V.Undef, ((V)(((d_1671 - 2D) / 12.6))), ((V)(0.8)), ((V)(1.25)))) * 1.3))), Call(MIC_76, V.Undef, col_1657), f0_1668);
return default;
}, 1, "", true);
}, 1, "", true);
DJ0_78 = Call(S0_39, V.Undef, Lit(ref _sh[199], _ln[199], ((V)(74D)), ((V)(26D)), ((V)(0.9)), ((V)(0.5)), ((V)((-0.05))), ((V)(0.3))), Call(hand_14, V.Undef, ((V)((-1D))), ((V)(3D)), ((V)((-15D)))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)(2D))));
DJB_79 = NewObj(6).Put("nod", Fn((V _self1673, int _argc1674, V t_1680, V _a1677, V _a1678, V _a1679, V[] _rest1675) => {
MC[] _mc1683 = _mc;
IC[] _ic1682 = _ic;
V B_1681 = default;
if (_self1673.IsNullish) _self1673 = GlobalV;
B_1681 = GetC(t_1680, "B", ref _ic1682[288]);
InvokeC(Invoke(t_1680, "osc", ((V)(2000D)), ((V)(8D)), Lit(ref _sh[200], _ln[200], ((V)((ToNum(GetC(B_1681, "pitch", ref _ic1682[289])) - 0.14))), Add(GetC(B_1681, "sq", ref _ic1682[290]), ((V)(0.04))), ((V)((-0.4)))), Lit(ref _sh[201], _ln[201], Add(GetC(B_1681, "pitch", ref _ic1682[291]), ((V)(0.03))), ((V)((ToNum(GetC(B_1681, "sq", ref _ic1682[292])) - 0.01))), ((V)(0D))), ((V)("io"))), "fx", ref _mc1683[284], ((V)("note")), ((V)("head")), ((V)(1D)));
return InvokeC(t_1680, "back", ref _mc1683[285], ((V)(240D)));
return default;
}, 1, "nod", false)).Put("scratch", Fn((V _self1684, int _argc1685, V t_1691, V _a1688, V _a1689, V _a1690, V[] _rest1686) => {
MC[] _mc1694 = _mc;
IC[] _ic1693 = _ic;
V B_1692 = default;
if (_self1684.IsNullish) _self1684 = GlobalV;
B_1692 = GetC(t_1691, "B", ref _ic1693[293]);
InvokeC(t_1691, "to", ref _mc1694[286], ((V)(200D)), Lit(ref _sh[202], _ln[202], ((V)(0.5)), ((V)(0.4)), ((V)((ToNum(GetC(B_1692, "pitch", ref _ic1693[294])) - 0.1))), ((V)(0.7))));
{
double i_1695 = 0;
i_1695 = 0D;
while (true) {
if (!((i_1695 < 6D))) break;
InvokeC(InvokeC(t_1691, "to", ref _mc1694[287], ((V)(110D)), Lit(ref _sh[204], _ln[204], ((V)((ToNum(GetC(B_1692, "hRx", ref _ic1693[296])) - 3.2)))), ((V)("l"))), "to", ref _mc1694[288], ((V)(110D)), Lit(ref _sh[203], _ln[203], Add(GetC(B_1692, "hRx", ref _ic1693[295]), ((V)(1.6)))), ((V)("l")));
i_1695++;
}
}
InvokeC(t_1691, "fx", ref _mc1694[289], ((V)("note")), ((V)("pawR")), ((V)(1D)));
return InvokeC(t_1691, "back", ref _mc1694[290], ((V)(260D)));
return default;
}, 1, "scratch", false)).Put("pump", Fn((V _self1697, int _argc1698, V t_1704, V _a1701, V _a1702, V _a1703, V[] _rest1699) => {
MC[] _mc1707 = _mc;
IC[] _ic1706 = _ic;
V B_1705 = default;
if (_self1697.IsNullish) _self1697 = GlobalV;
B_1705 = GetC(t_1704, "B", ref _ic1706[297]);
InvokeC(t_1704, "to", ref _mc1707[291], ((V)(200D)), Lit(ref _sh[205], _ln[205], ((V)(150D)), ((V)((-4D))), ((V)(0.4)), ((V)(1D))), ((V)("o")));
{
double i_1708 = 0;
i_1708 = 0D;
while (true) {
if (!((i_1708 < 4D))) break;
InvokeC(InvokeC(t_1704, "to", ref _mc1707[292], ((V)(250D)), Lit(ref _sh[207], _ln[207], ((V)(112D)), Add(GetC(B_1705, "sq", ref _ic1706[299]), ((V)(0.05))), ((V)((-0.5)))), ((V)("i"))), "to", ref _mc1707[293], ((V)(250D)), Lit(ref _sh[206], _ln[206], ((V)(160D)), ((V)((ToNum(GetC(B_1705, "sq", ref _ic1706[298])) - 0.03))), ((V)(1D))), ((V)("o")));
i_1708++;
}
}
return InvokeC(t_1704, "back", ref _mc1707[294], ((V)(320D)));
return default;
}, 1, "pump", false)).Put("point", Fn((V _self1710, int _argc1711, V t_1717, V X_1718, V _a1715, V _a1716, V[] _rest1712) => {
MC[] _mc1720 = _mc;
IC[] _ic1719 = _ic;
if (_self1710.IsNullish) _self1710 = GlobalV;
InvokeC(InvokeC(InvokeC(t_1717, "to", ref _mc1720[295], ((V)(300D)), Call(o_21, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(140D)), ((V)(5D)), ((V)((-2D))), ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.3))), GetC(X_1718, "cheer", ref _ic1719[300])), ((V)("o"))), "wait", ref _mc1720[296], ((V)(600D))), "to", ref _mc1720[297], ((V)(160D)), Lit(ref _sh[208], _ln[208], ((V)(0D))));
return InvokeC(t_1717, "back", ref _mc1720[298], ((V)(340D)));
return default;
}, 2, "point", false)).Put("drop", Fn((V _self1721, int _argc1722, V t_1728, V X_1729, V _a1726, V _a1727, V[] _rest1723) => {
MC[] _mc1733 = _mc;
IC[] _ic1731 = _ic;
V B_1730 = default;
if (_self1721.IsNullish) _self1721 = GlobalV;
B_1730 = GetC(t_1728, "B", ref _ic1731[301]);
InvokeC(InvokeC(t_1728, "to", ref _mc1733[299], ((V)(500D)), Lit(ref _sh[211], _ln[211], Add(GetC(B_1730, "sq", ref _ic1731[303]), ((V)(0.1))), ((V)(10D)), ((V)((-1D))), ((V)(0.5))), ((V)("i"))), "to", ref _mc1733[300], ((V)(200D)), Call(o_21, V.Undef, Lit(ref _sh[210], _ln[210], ((V)(165D)), ((V)(165D)), ((V)((-4D))), ((V)((-4D))), ((V)(0D)), ((V)(7D)), ((V)((-0.08))), ((V)(0.7)), ((V)(0.6)), ((V)(1D))), (GetC(X_1729, "tk", ref _ic1731[302]) is var _t1732 && Truthy(_t1732) ? _t1732 : NewObj(0).V)), ((V)("o")));
if (Truthy(GetC(X_1729, "cheerFx", ref _ic1731[304]))) {
InvokeSpread(t_1728, "fx", new ArrBuilder().Spread(GetC(X_1729, "cheerFx", ref _ic1731[305])).V);
} else {
InvokeC(t_1728, "fx", ref _mc1733[301], ((V)("spark")), ((V)("body")), ((V)(5D)));
}
Invoke(InvokeC(t_1728, "to", ref _mc1733[302], ((V)(220D)), Lit(ref _sh[214], _ln[214], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[212], _ln[212], Add(GetC(B_1730, "sq", ref _ic1731[306]), ((V)(0.05))), ((V)((ToNum(GetC(B_1730, "pitch", ref _ic1731[307])) - 0.12)))), Lit(ref _sh[213], _ln[213], GetC(B_1730, "sq", ref _ic1731[308]), Add(GetC(B_1730, "pitch", ref _ic1731[309]), ((V)(0.03)))), ((V)("io")));
return InvokeC(t_1728, "back", ref _mc1733[303], ((V)(400D)));
return default;
}, 2, "drop", false)).Put("spin", Fn((V _self1734, int _argc1735, V t_1741, V _a1738, V _a1739, V _a1740, V[] _rest1736) => {
MC[] _mc1742 = _mc;
if (_self1734.IsNullish) _self1734 = GlobalV;
InvokeC(InvokeC(t_1741, "to", ref _mc1742[304], ((V)(560D)), Lit(ref _sh[216], _ln[216], ((V)(360D)), ((V)((-0.03))), ((V)(1D))), ((V)("io"))), "to", ref _mc1742[305], ((V)(10D)), Lit(ref _sh[215], _ln[215], ((V)(0D))));
return InvokeC(t_1741, "back", ref _mc1742[306], ((V)(240D)));
return default;
}, 1, "spin", false)).V;
phoneProp_80 = Fn((V _arrowThis1750, int _argc1743, V col_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
return Fn((V _arrowThis1758, int _argc1751, V I_1757, V _a1754, V _a1755, V _a1756, V[] _rest1752) => {
IC[] _ic1771 = _ic;
V W_1759 = default;
V f0_1760 = default;
V a_1761 = default;
V b_1762 = default;
double mx_1763 = 0;
double my_1764 = 0;
double d_1765 = 0;
double hw_1766 = 0;
double top_1767 = 0;
double an_1768 = 0;
V arc_1769 = default;
V cup_1770 = default;
W_1759 = (GetC(I_1757, "W", ref _ic1771[310]) is var _t1772 && Truthy(_t1772) ? _t1772 : NewObj(0).V);
f0_1760 = Call(facing_27, V.Undef, I_1757);
if (LtN(f0_1760, 0.05)) {
return ((V)(""));
}
a_1761 = GetC(W_1759, "eyeL", ref _ic1771[311]);
b_1762 = GetC(W_1759, "eyeR", ref _ic1771[312]);
if ((!(Truthy(Call(okp_35, V.Undef, a_1761))) && !(Truthy(Call(okp_35, V.Undef, b_1762))))) {
return ((V)(""));
}
if (!(Truthy(Call(okp_35, V.Undef, a_1761)))) {
a_1761 = b_1762;
}
if (!(Truthy(Call(okp_35, V.Undef, b_1762)))) {
b_1762 = a_1761;
}
mx_1763 = (ToNum(Add(GetI(a_1761, 0), GetI(b_1762, 0))) / 2D);
my_1764 = (ToNum(Add(GetI(a_1761, 1), GetI(b_1762, 1))) / 2D);
d_1765 = Max(Hypot((ToNum(GetI(b_1762, 0)) - ToNum(GetI(a_1761, 0))), (ToNum(GetI(b_1762, 1)) - ToNum(GetI(a_1761, 1)))), 6D);
hw_1766 = ((d_1765 * 1.15) + 5D);
top_1767 = (Truthy(Call(okp_35, V.Undef, GetC(W_1759, "head", ref _ic1771[314]))) ? Min(((ToNum(GetI(GetC(W_1759, "head", ref _ic1771[313]), 1)) - my_1764) + 1D), (-6D)) : (((-d_1765) * 1.4) - 5D));
an_1768 = ((FdLibm.Atan2((ToNum(GetI(b_1762, 1)) - ToNum(GetI(a_1761, 1))), (ToNum(GetI(b_1762, 0)) - ToNum(GetI(a_1761, 0)))) * 180D) / System.Math.PI);
arc_1769 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_30, V.Undef, ((V)((-hw_1766))))).S(" 0C").V(Call(r2_30, V.Undef, ((V)((-hw_1766))))).S(" ").V(Call(r2_30, V.Undef, ((V)((top_1767 * 1.3))))).S(" ").V(Call(r2_30, V.Undef, ((V)(hw_1766)))).S(" ").V(Call(r2_30, V.Undef, ((V)((top_1767 * 1.3))))).S(" ").V(Call(r2_30, V.Undef, ((V)(hw_1766)))).S(" 0").End()));
cup_1770 = Fn((V _arrowThis1780, int _argc1773, V x_1779, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(x_1779) - 2.2))))).S("\" y=\"-2\" width=\"4.4\" height=\"7\" rx=\"2\" fill=\"#2a2440\" stroke=\"#111\" stroke-width=\"0.35\"/><rect x=\"").V(Call(r2_30, V.Undef, ((V)((ToNum(x_1779) - 1.3))))).S("\" y=\"-0.8\" width=\"2.6\" height=\"4.6\" rx=\"1.2\" fill=\"").V(col_1749).S("\"/>").End()));
}, 1, "", true);
return Call(G_26, V.Undef, ((V)(mx_1763)), ((V)((my_1764 + 1D))), ((V)(an_1768)), ((V)(1D)), ((V)(JsStrBuf.Begin().S("<path d=\"").V(arc_1769).S("\" fill=\"none\" stroke=\"#2a2440\" stroke-width=\"2\"/><path d=\"").V(arc_1769).S("\" fill=\"none\" stroke=\"").V(col_1749).S("\" stroke-width=\"0.9\"/>").V(Call(cup_1770, V.Undef, ((V)((-hw_1766))))).V(Call(cup_1770, V.Undef, ((V)(hw_1766)))).End())), ((V)(Min(1D, (ToNum(f0_1760) * 1.3)))));
return default;
}, 1, "", true);
}, 1, "", true);
PB0_81 = Call(S0_39, V.Undef, Lit(ref _sh[217], _ln[217], ((V)((-0.12))), ((V)(0.6)), ((V)(44D)), ((V)(44D)), ((V)(0.2))), Call(both_15, V.Undef, ((V)(4D)), ((V)((-4D)))));
PBB_82 = NewObj(4).Put("flip", Fn((V _self1781, int _argc1782, V t_1788, V _a1785, V _a1786, V _a1787, V[] _rest1783) => {
MC[] _mc1794 = _mc;
IC[] _ic1790 = _ic;
V B_1789 = default;
if (_self1781.IsNullish) _self1781 = GlobalV;
B_1789 = GetC(t_1788, "B", ref _ic1790[315]);
{
double i_1791 = 0;
i_1791 = 0D;
while (true) {
if (!((i_1791 < 8D))) break;
V s_1793 = default;
s_1793 = ((V)((NumTruthy((i_1791 % 2D)) ? "armL" : "armR")));
InvokeC(InvokeC(t_1788, "to", ref _mc1794[307], ((V)(90D)), NewObj(2).PutK(s_1793, Add(GetK(B_1789, s_1793), ((V)(14D)))).Put("sq", Add(GetC(B_1789, "sq", ref _ic1790[317]), ((V)(0.015)))).V, ((V)("o"))), "to", ref _mc1794[308], ((V)(120D)), NewObj(2).PutK(s_1793, GetK(B_1789, s_1793)).Put("sq", GetC(B_1789, "sq", ref _ic1790[316])).V, ((V)("i")));
i_1791++;
}
}
return InvokeC(t_1788, "back", ref _mc1794[309], ((V)(260D)));
return default;
}, 1, "flip", false)).Put("track", Fn((V _self1795, int _argc1796, V t_1802, V _a1799, V _a1800, V _a1801, V[] _rest1797) => {
MC[] _mc1803 = _mc;
if (_self1795.IsNullish) _self1795 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1802, "to", ref _mc1803[310], ((V)(300D)), Lit(ref _sh[221], _ln[221], ((V)((-0.8))), ((V)((-0.12))), ((V)(0.5))), ((V)("io"))), "to", ref _mc1803[311], ((V)(300D)), Lit(ref _sh[220], _ln[220], ((V)(0.8)), ((V)(0.12))), ((V)("io"))), "to", ref _mc1803[312], ((V)(260D)), Lit(ref _sh[219], _ln[219], ((V)((-0.4))), ((V)(0.9))), ((V)("io"))), "to", ref _mc1803[313], ((V)(300D)), Lit(ref _sh[218], _ln[218], ((V)(0.6)), ((V)(0.3))), ((V)("io")));
return InvokeC(t_1802, "back", ref _mc1803[314], ((V)(300D)));
return default;
}, 1, "track", false)).Put("nudge", Fn((V _self1804, int _argc1805, V t_1811, V _a1808, V _a1809, V _a1810, V[] _rest1806) => {
MC[] _mc1814 = _mc;
IC[] _ic1813 = _ic;
V Q_1812 = default;
if (_self1804.IsNullish) _self1804 = GlobalV;
Q_1812 = GetC(GetC(t_1811, "B", ref _ic1813[318]), "sq", ref _ic1813[319]);
InvokeC(InvokeC(InvokeC(InvokeC(t_1811, "to", ref _mc1814[315], ((V)(140D)), Lit(ref _sh[225], _ln[225], ((V)(7D)), ((V)(1.4)), Add(Q_1812, ((V)(0.05))), ((V)(0.6))), ((V)("o"))), "to", ref _mc1814[316], ((V)(200D)), Lit(ref _sh[224], _ln[224], ((V)((-3D))), ((V)((-0.4)))), ((V)("io"))), "to", ref _mc1814[317], ((V)(140D)), Lit(ref _sh[223], _ln[223], ((V)(6D)), ((V)(1.2))), ((V)("o"))), "to", ref _mc1814[318], ((V)(240D)), Lit(ref _sh[222], _ln[222], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(t_1811, "back", ref _mc1814[319], ((V)(260D)));
return default;
}, 1, "nudge", false)).Put("multi", Fn((V _self1815, int _argc1816, V t_1822, V _a1819, V _a1820, V _a1821, V[] _rest1817) => {
MC[] _mc1825 = _mc;
IC[] _ic1824 = _ic;
V B_1823 = default;
if (_self1815.IsNullish) _self1815 = GlobalV;
B_1823 = GetC(t_1822, "B", ref _ic1824[320]);
InvokeC(t_1822, "to", ref _mc1825[320], ((V)(200D)), Lit(ref _sh[226], _ln[226], ((V)(1D)), ((V)(0.5)), ((V)(0.6)), Add(GetC(B_1823, "pitch", ref _ic1824[321]), ((V)(0.06)))), ((V)("o")));
{
double i_1826 = 0;
i_1826 = 0D;
while (true) {
if (!((i_1826 < 10D))) break;
InvokeC(t_1822, "to", ref _mc1825[321], ((V)(70D)), Lit(ref _sh[227], _ln[227], Add(GetC(B_1823, "armL", ref _ic1824[322]), ((V)((NumTruthy((i_1826 % 2D)) ? 14D : 0D)))), Add(GetC(B_1823, "armR", ref _ic1824[323]), ((V)((NumTruthy((i_1826 % 2D)) ? 0D : 14D)))), ((V)((NumTruthy((i_1826 % 2D)) ? 0.7 : (-0.7))))), ((V)("l")));
i_1826++;
}
}
InvokeC(InvokeC(t_1822, "fx", ref _mc1825[322], ((V)("spark")), ((V)("head")), ((V)(3D))), "fx", ref _mc1825[323], ((V)("sweat")), ((V)("head")), ((V)(1D)));
return InvokeC(t_1822, "back", ref _mc1825[324], ((V)(300D)));
return default;
}, 1, "multi", false)).V;
DC0_83 = Call(S0_39, V.Undef, Lit(ref _sh[228], _ln[228], ((V)(36D)), ((V)(36D)), ((V)(1D)), ((V)(0.6))));
DCB_84 = NewObj(6).Put("steps", Fn((V _self1828, int _argc1829, V t_1835, V _a1832, V _a1833, V _a1834, V[] _rest1830) => {
MC[] _mc1839 = _mc;
if (_self1828.IsNullish) _self1828 = GlobalV;
{
double i_1836 = 0;
i_1836 = 0D;
while (true) {
if (!((i_1836 < 8D))) break;
double s_1838 = 0;
s_1838 = (NumTruthy((i_1836 % 2D)) ? (-1D) : 1D);
InvokeC(InvokeC(t_1835, "to", ref _mc1839[325], ((V)(115D)), Lit(ref _sh[230], _ln[230], ((V)(((s_1838 > 0D) ? 2.6 : 0D))), ((V)(((s_1838 > 0D) ? 0D : 2.6))), ((V)((s_1838 * 1.2))), ((V)(((s_1838 > 0D) ? 60D : 20D))), ((V)(((s_1838 > 0D) ? 20D : 60D))), ((V)(0.03)), ((V)((s_1838 * 2D)))), ((V)("o"))), "to", ref _mc1839[326], ((V)(115D)), Lit(ref _sh[229], _ln[229], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i")));
i_1836++;
}
}
return InvokeC(t_1835, "back", ref _mc1839[327], ((V)(240D)));
return default;
}, 1, "steps", false)).Put("arrows", Fn((V _self1840, int _argc1841, V t_1847, V _a1844, V _a1845, V _a1846, V[] _rest1842) => {
MC[] _mc1848 = _mc;
if (_self1840.IsNullish) _self1840 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1847, "to", ref _mc1848[328], ((V)(160D)), Lit(ref _sh[238], _ln[238], ((V)((-2.6))), ((V)(2.4)), ((V)((-5D))), ((V)(90D))), ((V)("o"))), "to", ref _mc1848[329], ((V)(160D)), Lit(ref _sh[237], _ln[237], ((V)(0D)), ((V)(36D))), ((V)("i"))), "to", ref _mc1848[330], ((V)(160D)), Lit(ref _sh[236], _ln[236], ((V)(2.6)), ((V)(2.4)), ((V)(5D)), ((V)(90D))), ((V)("o"))), "to", ref _mc1848[331], ((V)(160D)), Lit(ref _sh[235], _ln[235], ((V)(0D)), ((V)(36D))), ((V)("i"))), "to", ref _mc1848[332], ((V)(160D)), Lit(ref _sh[234], _ln[234], ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)((-0.06))), ((V)(120D)), ((V)(120D))), ((V)("o"))), "to", ref _mc1848[333], ((V)(160D)), Lit(ref _sh[233], _ln[233], ((V)(0D)), ((V)(0.06))), ((V)("i"))), "to", ref _mc1848[334], ((V)(160D)), Lit(ref _sh[232], _ln[232], ((V)(0.14)), ((V)((-1D))), ((V)(10D)), ((V)(10D))), ((V)("o"))), "to", ref _mc1848[335], ((V)(160D)), Lit(ref _sh[231], _ln[231], ((V)(0D)), ((V)(0D))), ((V)("io")));
return InvokeC(t_1847, "back", ref _mc1848[336], ((V)(240D)));
return default;
}, 1, "arrows", false)).Put("jump", Fn((V _self1849, int _argc1850, V t_1856, V _a1853, V _a1854, V _a1855, V[] _rest1851) => {
MC[] _mc1859 = _mc;
if (_self1849.IsNullish) _self1849 = GlobalV;
{
double i_1857 = 0;
i_1857 = 0D;
while (true) {
if (!((i_1857 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_1856, "to", ref _mc1859[337], ((V)(110D)), Lit(ref _sh[241], _ln[241], ((V)(0.12))), ((V)("i"))), "to", ref _mc1859[338], ((V)(220D)), Lit(ref _sh[240], _ln[240], ((V)((-0.08))), ((V)(8D)), ((V)(1.6)), ((V)(1.6)), ((V)(130D)), ((V)(130D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc1859[339], ((V)(220D)), Lit(ref _sh[239], _ln[239], ((V)(0D)), ((V)(0.06)), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(40D))), ((V)("i")));
i_1857++;
}
}
return InvokeC(t_1856, "back", ref _mc1859[340], ((V)(240D)));
return default;
}, 1, "jump", false)).Put("combo", Fn((V _self1860, int _argc1861, V t_1867, V X_1868, V _a1865, V _a1866, V[] _rest1862) => {
MC[] _mc1872 = _mc;
if (_self1860.IsNullish) _self1860 = GlobalV;
{
double i_1869 = 0;
i_1869 = 0D;
while (true) {
if (!((i_1869 < 12D))) break;
double s_1871 = 0;
s_1871 = (NumTruthy((i_1869 % 2D)) ? (-1D) : 1D);
InvokeC(t_1867, "to", ref _mc1872[341], ((V)(80D)), Lit(ref _sh[242], _ln[242], ((V)(((s_1871 > 0D) ? 2.4 : 0D))), ((V)(((s_1871 > 0D) ? 0D : 2.4))), ((V)((s_1871 * 1.6))), ((V)(((s_1871 > 0D) ? 90D : 30D))), ((V)(((s_1871 > 0D) ? 30D : 90D))), ((V)(0.5))), ((V)("l")));
i_1869++;
}
}
InvokeC(t_1867, "fx", ref _mc1872[342], ((V)("sweat")), ((V)("head")), ((V)(1D)));
Call(cheer_47, V.Undef, t_1867, X_1868, Lit(ref _sh[243], _ln[243], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
return t_1867;
return default;
}, 2, "combo", false)).Put("spin", Fn((V _self1873, int _argc1874, V t_1880, V _a1877, V _a1878, V _a1879, V[] _rest1875) => {
MC[] _mc1881 = _mc;
if (_self1873.IsNullish) _self1873 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1880, "to", ref _mc1881[343], ((V)(120D)), Lit(ref _sh[247], _ln[247], ((V)(0.08)))), "to", ref _mc1881[344], ((V)(600D)), Lit(ref _sh[246], _ln[246], ((V)(360D)), ((V)(100D)), ((V)(100D)), ((V)((-0.04))), ((V)(2D))), ((V)("io"))), "to", ref _mc1881[345], ((V)(10D)), Lit(ref _sh[245], _ln[245], ((V)(0D)))), "to", ref _mc1881[346], ((V)(160D)), Lit(ref _sh[244], _ln[244], ((V)(0D)), ((V)(0.04))), ((V)("i")));
return InvokeC(t_1880, "back", ref _mc1881[347], ((V)(260D)));
return default;
}, 1, "spin", false)).Put("freeze", Fn((V _self1882, int _argc1883, V t_1889, V X_1890, V _a1887, V _a1888, V[] _rest1884) => {
MC[] _mc1893 = _mc;
IC[] _ic1891 = _ic;
if (_self1882.IsNullish) _self1882 = GlobalV;
InvokeC(t_1889, "to", ref _mc1893[348], ((V)(200D)), Call(o_21, V.Undef, Lit(ref _sh[248], _ln[248], ((V)(165D)), ((V)(18D)), ((V)((-4D))), ((V)(7D)), ((V)(1D)), ((V)(2D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(1D))), (GetC(X_1890, "tk", ref _ic1891[324]) is var _t1892 && Truthy(_t1892) ? _t1892 : NewObj(0).V)), ((V)("o")));
if (Truthy(GetC(X_1890, "cheerFx", ref _ic1891[325]))) {
InvokeSpread(t_1889, "fx", new ArrBuilder().Spread(GetC(X_1890, "cheerFx", ref _ic1891[326])).V);
} else {
InvokeC(t_1889, "fx", ref _mc1893[349], ((V)("spark")), ((V)("body")), ((V)(3D)));
}
InvokeC(InvokeC(t_1889, "wait", ref _mc1893[350], ((V)(900D))), "to", ref _mc1893[351], ((V)(160D)), Lit(ref _sh[249], _ln[249], ((V)(0D))));
return InvokeC(t_1889, "back", ref _mc1893[352], ((V)(360D)));
return default;
}, 2, "freeze", false)).V;
HK0_85 = Call(S0_39, V.Undef, Lit(ref _sh[250], _ln[250], ((V)((-0.16))), ((V)(0.7)), ((V)(34D)), ((V)(24D)), ((V)(0.2))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D)))), Call(hand_14, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)(2D))));
HKB_86 = NewObj(3).Put("ready", Fn((V _self1894, int _argc1895, V t_1901, V _a1898, V _a1899, V _a1900, V[] _rest1896) => {
MC[] _mc1904 = _mc;
IC[] _ic1903 = _ic;
V B_1902 = default;
if (_self1894.IsNullish) _self1894 = GlobalV;
B_1902 = GetC(t_1901, "B", ref _ic1903[327]);
Invoke(InvokeC(t_1901, "to", ref _mc1904[353], ((V)(260D)), Lit(ref _sh[253], _ln[253], Add(GetC(B_1902, "sq", ref _ic1903[328]), ((V)(0.06))), ((V)((-0.6))), ((V)(0.3))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(2D)), Lit(ref _sh[251], _ln[251], ((V)((-0.6))), ((V)((-0.6)))), Lit(ref _sh[252], _ln[252], ((V)(0.6)), ((V)(0.6))), ((V)("s")));
return InvokeC(t_1901, "back", ref _mc1904[354], ((V)(260D)));
return default;
}, 1, "ready", false)).Put("hit", Fn((V _self1905, int _argc1906, V t_1912, V X_1913, V rec_1914, V _a1911, V[] _rest1907) => {
MC[] _mc1917 = _mc;
IC[] _ic1916 = _ic;
V B_1915 = default;
if (_self1905.IsNullish) _self1905 = GlobalV;
B_1915 = GetC(t_1912, "B", ref _ic1916[329]);
InvokeC(InvokeC(t_1912, "to", ref _mc1917[355], ((V)(200D)), Lit(ref _sh[255], _ln[255], Add(GetC(B_1915, "armR", ref _ic1916[333]), ((V)(16D))), Add(GetC(B_1915, "hRx", ref _ic1916[334]), ((V)(4D))), ((V)((-0.5)))), ((V)("io"))), "to", ref _mc1917[356], ((V)(110D)), Lit(ref _sh[254], _ln[254], ((V)((ToNum(GetC(B_1915, "armR", ref _ic1916[330])) - 10D))), ((V)((ToNum(GetC(B_1915, "hRx", ref _ic1916[331])) - 7D))), ((V)(1D)), ((V)((ToNum(GetC(B_1915, "sq", ref _ic1916[332])) - 0.03))), ((V)(0.3)), ((V)(0.6))), ((V)("o")));
Call(push_46, V.Undef, rec_1914, ((V)("h")), GetC(t_1912, "t", ref _ic1916[335]));
InvokeC(t_1912, "to", ref _mc1917[357], ((V)(300D)), Lit(ref _sh[256], _ln[256], ((V)(0.3)), ((V)(0.8)), ((V)(0.4))), ((V)("io")));
return InvokeC(t_1912, "back", ref _mc1917[358], ((V)(300D)));
return default;
}, 3, "hit", false)).Put("block", Fn((V _self1918, int _argc1919, V t_1925, V X_1926, V rec_1927, V _a1924, V[] _rest1920) => {
MC[] _mc1930 = _mc;
IC[] _ic1929 = _ic;
V B_1928 = default;
if (_self1918.IsNullish) _self1918 = GlobalV;
B_1928 = GetC(t_1925, "B", ref _ic1929[336]);
InvokeC(t_1925, "to", ref _mc1930[359], ((V)(120D)), Lit(ref _sh[257], _ln[257], ((V)((-1.6))), ((V)((-1D))), Add(GetC(B_1928, "hRx", ref _ic1929[337]), ((V)(3D))), ((V)(0.9)), ((V)(0.4))), ((V)("o")));
Call(push_46, V.Undef, rec_1927, ((V)("h")), GetC(t_1925, "t", ref _ic1929[338]));
InvokeC(t_1925, "wait", ref _mc1930[360], ((V)(250D)));
return InvokeC(t_1925, "back", ref _mc1930[361], ((V)(300D)));
return default;
}, 3, "block", false)).V;
PADDLE_87 = Fn((V _arrowThis1938, int _argc1931, V c_1937, V _a1934, V _a1935, V _a1936, V[] _rest1932) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"1\" rx=\"4.2\" ry=\"2\" fill=\"").V(c_1937).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1937, ((V)(0.65)))).S("\" stroke-width=\"0.45\"/><ellipse cx=\"0\" cy=\"-0.4\" rx=\"1.5\" ry=\"1.1\" fill=\"").V(Call(shade_31, V.Undef, c_1937, ((V)(1.2)))).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1937, ((V)(0.65)))).S("\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true);
PPAD_88 = Fn((V _arrowThis1946, int _argc1939, V c_1945, V _a1942, V _a1943, V _a1944, V[] _rest1940) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M-0.6 0H0.6V4H-0.6Z\" fill=\"#c98a52\" stroke=\"#8a5a2c\" stroke-width=\"0.3\"/><circle cx=\"0\" cy=\"-2.6\" r=\"3.2\" fill=\"").V(c_1945).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_1945, ((V)(0.65)))).S("\" stroke-width=\"0.45\"/>").End()));
}, 1, "", true);
BL0_90 = Call(S0_39, V.Undef, Lit(ref _sh[258], _ln[258], ((V)((-0.2))), ((V)(0.7)), ((V)(30D)), ((V)(22D)), ((V)(0.3)), ((V)(3D))), Call(hand_14, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)((-2D)))), Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(2D))));
BLB_91 = NewObj(5).Put("chalk", Fn((V _self1947, int _argc1948, V t_1954, V _a1951, V _a1952, V _a1953, V[] _rest1949) => {
MC[] _mc1955 = _mc;
if (_self1947.IsNullish) _self1947 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_1954, "to", ref _mc1955[362], ((V)(340D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(4D)), ((V)((-8D)))), Lit(ref _sh[263], _ln[263], ((V)(56D)), ((V)(0.2)), ((V)(0.4)), ((V)((-0.04))))), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[261], _ln[261], ((V)(6D)), ((V)(2D))), Lit(ref _sh[262], _ln[262], ((V)(3D)), ((V)(4D))), ((V)("s"))), "fx", ref _mc1955[363], ((V)("dust")), ((V)("pawL")), ((V)(2D))), "to", ref _mc1955[364], ((V)(200D)), Lit(ref _sh[260], _ln[260], ((V)(0.6)))), "to", ref _mc1955[365], ((V)(200D)), Lit(ref _sh[259], _ln[259], ((V)(0D)), ((V)(0.3)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc1955[366], ((V)("gust")), ((V)("mouth")), ((V)(1D)));
return InvokeC(t_1954, "back", ref _mc1955[367], ((V)(360D)));
return default;
}, 1, "chalk", false)).Put("aim", Fn((V _self1956, int _argc1957, V t_1963, V _a1960, V _a1961, V _a1962, V[] _rest1958) => {
MC[] _mc1966 = _mc;
IC[] _ic1965 = _ic;
V B_1964 = default;
if (_self1956.IsNullish) _self1956 = GlobalV;
B_1964 = GetC(t_1963, "B", ref _ic1965[339]);
Invoke(InvokeC(t_1963, "to", ref _mc1966[368], ((V)(420D)), Lit(ref _sh[266], _ln[266], Add(GetC(B_1964, "sq", ref _ic1965[342]), ((V)(0.1))), ((V)((ToNum(GetC(B_1964, "pitch", ref _ic1965[343])) - 0.12))), ((V)((-1D))), ((V)(1D)), ((V)(0.6)), ((V)(0.8)), ((V)(0.3))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[264], _ln[264], Add(GetC(B_1964, "hRx", ref _ic1965[340]), ((V)(2.4)))), Lit(ref _sh[265], _ln[265], ((V)((ToNum(GetC(B_1964, "hRx", ref _ic1965[341])) - 1D)))), ((V)("io")));
return t_1963;
return default;
}, 1, "aim", false)).Put("shoot", Fn((V _self1967, int _argc1968, V t_1974, V X_1975, V rec_1976, V _a1973, V[] _rest1969) => {
MC[] _mc1979 = _mc;
IC[] _ic1978 = _ic;
V B_1977 = default;
if (_self1967.IsNullish) _self1967 = GlobalV;
B_1977 = GetC(t_1974, "B", ref _ic1978[344]);
InvokeC(InvokeC(t_1974, "to", ref _mc1979[369], ((V)(300D)), Lit(ref _sh[268], _ln[268], Add(GetC(B_1977, "hRx", ref _ic1978[348]), ((V)(4.4))), Add(GetC(B_1977, "armR", ref _ic1978[349]), ((V)(6D)))), ((V)("io"))), "to", ref _mc1979[370], ((V)(90D)), Lit(ref _sh[267], _ln[267], ((V)((ToNum(GetC(B_1977, "hRx", ref _ic1978[345])) - 6D))), ((V)((ToNum(GetC(B_1977, "armR", ref _ic1978[346])) - 4D))), Add(GetC(B_1977, "sq", ref _ic1978[347]), ((V)(0.1)))), ((V)("o")));
Call(push_46, V.Undef, rec_1976, ((V)("sh")), GetC(t_1974, "t", ref _ic1978[350]));
InvokeC(InvokeC(t_1974, "to", ref _mc1979[371], ((V)(400D)), Lit(ref _sh[269], _ln[269], ((V)(0D)), ((V)(0.6)), ((V)(0.9)), ((V)(0.5)), ((V)(0D)), ((V)((ToNum(GetC(B_1977, "pitch", ref _ic1978[351])) - 0.04)))), ((V)("io"))), "wait", ref _mc1979[372], ((V)(500D)));
return InvokeC(t_1974, "back", ref _mc1979[373], ((V)(420D)));
return default;
}, 3, "shoot", false)).Put("miss", Fn((V _self1980, int _argc1981, V t_1987, V _a1984, V _a1985, V _a1986, V[] _rest1982) => {
MC[] _mc1988 = _mc;
if (_self1980.IsNullish) _self1980 = GlobalV;
InvokeC(Invoke(InvokeC(t_1987, "to", ref _mc1988[374], ((V)(260D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-18D)))), Lit(ref _sh[273], _ln[273], ((V)(128D)), ((V)(0.4)), ((V)(8D)), ((V)(0.7)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[271], _ln[271], ((V)((-3D)))), Lit(ref _sh[272], _ln[272], ((V)((-7D)))), ((V)("s"))), "to", ref _mc1988[375], ((V)(240D)), Lit(ref _sh[270], _ln[270], ((V)(0D)), ((V)(0.6)), ((V)(0.7)), ((V)(1D))), ((V)("o")));
return InvokeC(t_1987, "back", ref _mc1988[376], ((V)(400D)));
return default;
}, 1, "miss", false)).Put("circle", Fn((V _self1989, int _argc1990, V t_1996, V _a1993, V _a1994, V _a1995, V[] _rest1991) => {
MC[] _mc1997 = _mc;
if (_self1989.IsNullish) _self1989 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_1996, "to", ref _mc1997[377], ((V)(500D)), Lit(ref _sh[275], _ln[275], ((V)(0.3)), ((V)(0.9)), ((V)(0.6)), ((V)(6D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1997[378], ((V)(700D))), "to", ref _mc1997[379], ((V)(600D)), Lit(ref _sh[274], _ln[274], ((V)((-0.3))), ((V)((-0.9))), ((V)((-6D)))), ((V)("io"))), "wait", ref _mc1997[380], ((V)(600D)));
return InvokeC(t_1996, "back", ref _mc1997[381], ((V)(500D)));
return default;
}, 1, "circle", false)).V;
ICX_93 = Lit(ref _sh[276], _ln[276], ((V)("<circle cx=\"0\" cy=\"0\" r=\"3\" fill=\"#ffffff\" stroke=\"#3a3a48\" stroke-width=\"0.45\"/><path d=\"M0-1.2L1.15-0.35L0.7 1H-0.7L-1.15-0.35Z\" fill=\"#2a2a36\"/><path d=\"M0-1.2V-3M1.15-0.35L2.85-0.9M0.7 1L1.7 2.4M-0.7 1L-1.7 2.4M-1.15-0.35L-2.85-0.9\" stroke=\"#3a3a48\" stroke-width=\"0.35\"/>")), Add(Add(Call(ci_32, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(3D)), ((V)("#f28a2e")), ((V)("#b8561a"))), Call(pa_33, V.Undef, ((V)("M-3 0H3M0-3V3M-2.1-2.1Q0 0-2.1 2.1M2.1-2.1Q0 0 2.1 2.1")), V.Null, ((V)("#7a3a10")), ((V)(0.35)))), Call(ci_32, V.Undef, ((V)((-1.1))), ((V)((-1.2))), ((V)(0.7)), ((V)("rgba(255,255,255,0.45)")))), Add(Add(Call(ci_32, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2.4)), ((V)("#c0392b")), ((V)("#7a1e14"))), Call(pa_33, V.Undef, ((V)("M-2.2-0.6Q0 0.6 2.2-0.6")), V.Null, ((V)("#ffd24a")), ((V)(0.5)))), Call(ci_32, V.Undef, ((V)((-0.8))), ((V)((-0.9))), ((V)(0.6)), ((V)("#ffffff")))), Fn((V _arrowThis2005, int _argc1998, V c_2004, V _a2001, V _a2002, V _a2003, V[] _rest1999) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"-2.6\" y=\"-2\" width=\"5.2\" height=\"4\" rx=\"1.2\" fill=\"").V(c_2004).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_2004, ((V)(0.65)))).S("\" stroke-width=\"0.4\"/><path d=\"M-1.8-1.2H1.8\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.5\"/>").End()));
}, 1, "bag", true), Add(Call(pa_33, V.Undef, ((V)("M-2.6 2.4V-0.4A2.6 2.6 0 0 1 2.6-0.4V2.4")), V.Null, ((V)("#6a7080")), ((V)(1.3))), Call(pa_33, V.Undef, ((V)("M-2.6 2.4V-0.4A2.6 2.6 0 0 1 2.6-0.4V2.4")), V.Null, ((V)("#c9cfdb")), ((V)(0.45)))), Fn((V _arrowThis2013, int _argc2006, V c_2012, V _a2009, V _a2010, V _a2011, V[] _rest2007) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"4.4\" ry=\"1.5\" fill=\"").V(c_2012).S("\" stroke=\"").V(Call(shade_31, V.Undef, c_2012, ((V)(0.65)))).S("\" stroke-width=\"0.4\"/><ellipse cx=\"0\" cy=\"-0.3\" rx=\"2.4\" ry=\"0.7\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.6\"/>").End()));
}, 1, "disc", true), Call(pa_33, V.Undef, ((V)("M-1.8 0.6Q-1.6-1.2 0-1.3Q1.8-1.2 1.9 0.4Q1.6 1.3 0 1.3Q-1.6 1.3-1.8 0.6Z")), ((V)("#a9a39a")), ((V)("#6a645a"))));
GOB_94 = NewObj(3).Put("dribble", Fn((V _self2014, int _argc2015, V t_2021, V X_2022, V rec_2023, V _a2020, V[] _rest2016) => {
MC[] _mc2029 = _mc;
IC[] _ic2025 = _ic;
V a_2024 = default;
if (_self2014.IsNullish) _self2014 = GlobalV;
a_2024 = GetC(t_2021, "t", ref _ic2025[352]);
{
double i_2026 = 0;
i_2026 = 0D;
while (true) {
if (!((i_2026 < 6D))) break;
V s_2028 = default;
s_2028 = ((V)((NumTruthy((i_2026 % 2D)) ? "footL" : "footR")));
InvokeC(InvokeC(t_2021, "to", ref _mc2029[382], ((V)(160D)), NewObj(6).PutK(s_2028, ((V)(1.8))).Put("x", ((V)((NumTruthy((i_2026 % 2D)) ? (-0.6) : 0.6)))).Put("lx", ((V)(0.3))).Put("ly", ((V)(0.8))).Put("pitch", ((V)((-0.12)))).Put("tilt", ((V)((NumTruthy((i_2026 % 2D)) ? (-2D) : 2D)))).V, ((V)("o"))), "to", ref _mc2029[383], ((V)(160D)), NewObj(1).PutK(s_2028, ((V)(0D))).V, ((V)("i")));
i_2026++;
}
}
Call(push_46, V.Undef, rec_2023, ((V)("dr")), Arr(a_2024, GetC(t_2021, "t", ref _ic2025[353])));
return InvokeC(t_2021, "back", ref _mc2029[384], ((V)(240D)));
return default;
}, 3, "dribble", false)).Put("kick", Fn((V _self2030, int _argc2031, V t_2037, V X_2038, V rec_2039, V _a2036, V[] _rest2032) => {
MC[] _mc2041 = _mc;
V h_2040 = default;
if (_self2030.IsNullish) _self2030 = GlobalV;
h_2040 = Call(kickCore_50, V.Undef, t_2037, X_2038);
Call(push_46, V.Undef, rec_2039, ((V)("k")), h_2040);
return InvokeC(t_2037, "back", ref _mc2041[385], ((V)(300D)));
return default;
}, 3, "kick", false)).Put("header", Fn((V _self2042, int _argc2043, V t_2049, V X_2050, V rec_2051, V _a2048, V[] _rest2044) => {
MC[] _mc2052 = _mc;
IC[] _ic2053 = _ic;
if (_self2042.IsNullish) _self2042 = GlobalV;
InvokeC(InvokeC(t_2049, "to", ref _mc2052[386], ((V)(400D)), Lit(ref _sh[278], _ln[278], ((V)((-0.9))), ((V)(0.25)), ((V)(0.5)), ((V)((-0.3)))), ((V)("io"))), "to", ref _mc2052[387], ((V)(140D)), Lit(ref _sh[277], _ln[277], ((V)((-0.14))), ((V)(3D)), ((V)(1D)), ((V)((-0.05)))), ((V)("o")));
Call(push_46, V.Undef, rec_2051, ((V)("hd")), GetC(t_2049, "t", ref _ic2053[354]));
InvokeC(InvokeC(t_2049, "fx", ref _mc2052[388], ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc2052[389], ((V)(260D)), Lit(ref _sh[279], _ln[279], ((V)(0D)), ((V)(0D)), ((V)(0.05)), ((V)(0D))), ((V)("i")));
return InvokeC(t_2049, "back", ref _mc2052[390], ((V)(300D)));
return default;
}, 3, "header", false)).V;
KP0_96 = Call(S0_39, V.Undef, Lit(ref _sh[280], _ln[280], ((V)(0.1)), ((V)((-1D))), ((V)(70D)), ((V)(70D)), ((V)((-0.04))), ((V)(0.3)), ((V)(0.6)), ((V)(0.6))), Call(both_15, V.Undef, ((V)((-2D))), ((V)((-4D)))));
dive_97 = Fn((V _arrowThis2062, int _argc2054, V t_2060, V s_2061, V _a2058, V _a2059, V[] _rest2055) => {
MC[] _mc2065 = _mc;
IC[] _ic2064 = _ic;
V Kk_2063 = default;
Kk_2063 = Call(SIDE_16, V.Undef, s_2061);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2060, "to", ref _mc2065[391], ((V)(160D)), Lit(ref _sh[283], _ln[283], ((V)(0.16)), ((V)((-1.4)))), ((V)("i"))), "to", ref _mc2065[392], ((V)(260D)), NewObj(8).PutK(GetC(Kk_2063, "arm", ref _ic2064[355]), ((V)(165D))).PutK(GetC(Kk_2063, "hy", ref _ic2064[356]), ((V)((-6D)))).Put("tilt", ((V)((ToNum(s_2061) * 34D)))).Put("x", ((V)((ToNum(s_2061) * 6D)))).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.06)))).Put("wide", ((V)(1D))).Put("open", ((V)(0.5))).V, ((V)("o"))), "to", ref _mc2065[393], ((V)(200D)), Lit(ref _sh[282], _ln[282], ((V)(0D)), ((V)(0.18)), ((V)((ToNum(s_2061) * 40D)))), ((V)("i"))), "fx", ref _mc2065[394], ((V)("dust")), ((V)("body")), ((V)(4D))), "wait", ref _mc2065[395], ((V)(300D))), "to", ref _mc2065[396], ((V)(400D)), Lit(ref _sh[281], _ln[281], ((V)(0D)), ((V)(0D)), ((V)(0.1))), ((V)("io"))), "fx", ref _mc2065[397], ((V)("sweat")), ((V)("head")), ((V)(1D)));
return InvokeC(t_2060, "back", ref _mc2065[398], ((V)(300D)));
return default;
}, 2, "", true);
KPB_98 = NewObj(5).Put("ready", Fn((V _self2066, int _argc2067, V t_2073, V _a2070, V _a2071, V _a2072, V[] _rest2068) => {
MC[] _mc2074 = _mc;
if (_self2066.IsNullish) _self2066 = GlobalV;
Invoke(t_2073, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[284], _ln[284], ((V)((-2.2))), ((V)((-3D))), ((V)(1.4))), Lit(ref _sh[285], _ln[285], ((V)(2.2)), ((V)(3D)), ((V)(1.4))), ((V)("s")));
return InvokeC(t_2073, "back", ref _mc2074[399], ((V)(260D)));
return default;
}, 1, "ready", false)).Put("diveL", Fn((V _self2075, int _argc2076, V t_2082, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
if (_self2075.IsNullish) _self2075 = GlobalV;
return Call(dive_97, V.Undef, t_2082, ((V)((-1D))));
return default;
}, 1, "diveL", false)).Put("diveR", Fn((V _self2083, int _argc2084, V t_2090, V _a2087, V _a2088, V _a2089, V[] _rest2085) => {
if (_self2083.IsNullish) _self2083 = GlobalV;
return Call(dive_97, V.Undef, t_2090, ((V)(1D)));
return default;
}, 1, "diveR", false)).Put("catch", Fn((V _self2091, int _argc2092, V t_2098, V X_2099, V rec_2100, V _a2097, V[] _rest2093) => {
MC[] _mc2101 = _mc;
IC[] _ic2102 = _ic;
if (_self2091.IsNullish) _self2091 = GlobalV;
InvokeC(InvokeC(t_2098, "to", ref _mc2101[400], ((V)(200D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(9D)), ((V)((-9D)))), Lit(ref _sh[287], _ln[287], ((V)(56D)), ((V)(56D)), ((V)(0.9)), ((V)(0.4)), ((V)(2D)))), ((V)("o"))), "to", ref _mc2101[401], ((V)(200D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(10D)), ((V)(2D))), Lit(ref _sh[286], _ln[286], ((V)(20D)), ((V)(20D)), ((V)(0D)), ((V)(0.14)), ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0.2)))), ((V)("i")));
Call(push_46, V.Undef, rec_2100, ((V)("c")), Arr(((V)((ToNum(GetC(t_2098, "t", ref _ic2102[357])) - 200D))), Add(GetC(t_2098, "t", ref _ic2102[358]), ((V)(900D)))));
InvokeC(t_2098, "wait", ref _mc2101[402], ((V)(900D)));
return InvokeC(t_2098, "back", ref _mc2101[403], ((V)(320D)));
return default;
}, 3, "catch", false)).Put("punch", Fn((V _self2103, int _argc2104, V t_2110, V X_2111, V rec_2112, V _a2109, V[] _rest2105) => {
MC[] _mc2113 = _mc;
IC[] _ic2114 = _ic;
if (_self2103.IsNullish) _self2103 = GlobalV;
InvokeC(t_2110, "to", ref _mc2113[404], ((V)(160D)), Lit(ref _sh[288], _ln[288], ((V)(165D)), ((V)((-8D))), ((V)(5D)), ((V)((-0.06))), ((V)(0.5))), ((V)("o")));
Call(push_46, V.Undef, rec_2112, ((V)("pu")), GetC(t_2110, "t", ref _ic2114[359]));
InvokeC(InvokeC(t_2110, "fx", ref _mc2113[405], ((V)("spark")), ((V)("pawR")), ((V)(3D))), "to", ref _mc2113[406], ((V)(240D)), Lit(ref _sh[289], _ln[289], ((V)(0D)), ((V)(0.08))), ((V)("i")));
return InvokeC(t_2110, "back", ref _mc2113[407], ((V)(300D)));
return default;
}, 3, "punch", false)).V;
HPB_100 = NewObj(3).Put("dribble", Fn((V _self2115, int _argc2116, V t_2122, V X_2123, V rec_2124, V _a2121, V[] _rest2117) => {
MC[] _mc2127 = _mc;
IC[] _ic2126 = _ic;
V a_2125 = default;
if (_self2115.IsNullish) _self2115 = GlobalV;
a_2125 = GetC(t_2122, "t", ref _ic2126[360]);
InvokeC(t_2122, "to", ref _mc2127[408], ((V)(200D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(4D))), Lit(ref _sh[290], _ln[290], ((V)(30D)), ((V)((-0.08))), ((V)(0.6)), ((V)(0.03)))), ((V)("io")));
{
double i_2128 = 0;
i_2128 = 0D;
while (true) {
if (!((i_2128 < 5D))) break;
InvokeC(InvokeC(t_2122, "to", ref _mc2127[409], ((V)(150D)), Lit(ref _sh[292], _ln[292], ((V)(8D)), ((V)(22D)), ((V)(0.05))), ((V)("i"))), "to", ref _mc2127[410], ((V)(150D)), Lit(ref _sh[291], _ln[291], ((V)(3D)), ((V)(32D)), ((V)(0.02))), ((V)("o")));
i_2128++;
}
}
Call(push_46, V.Undef, rec_2124, ((V)("dr")), Arr(a_2125, GetC(t_2122, "t", ref _ic2126[361])));
return InvokeC(t_2122, "back", ref _mc2127[411], ((V)(240D)));
return default;
}, 3, "dribble", false)).Put("shoot", Fn((V _self2130, int _argc2131, V t_2137, V X_2138, V rec_2139, V _a2136, V[] _rest2132) => {
MC[] _mc2140 = _mc;
IC[] _ic2141 = _ic;
if (_self2130.IsNullish) _self2130 = GlobalV;
InvokeC(InvokeC(t_2137, "to", ref _mc2140[412], ((V)(260D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-6D)))), Lit(ref _sh[294], _ln[294], ((V)(60D)), ((V)(60D)), ((V)(0.12)), ((V)((-1D))), ((V)((-0.6))), ((V)(0.12)), ((V)(0.3)))), ((V)("io"))), "to", ref _mc2140[413], ((V)(240D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-14D)))), Lit(ref _sh[293], _ln[293], ((V)(160D)), ((V)(160D)), ((V)((-0.08))), ((V)(9D)), ((V)(1.4)), ((V)(1.4)), ((V)(0D)))), ((V)("o")));
Call(push_46, V.Undef, rec_2139, ((V)("sh")), GetC(t_2137, "t", ref _ic2141[362]));
InvokeC(InvokeC(InvokeC(InvokeC(t_2137, "to", ref _mc2140[414], ((V)(160D)), Lit(ref _sh[297], _ln[297], ((V)(170D)), ((V)((-16D)))), ((V)("o"))), "to", ref _mc2140[415], ((V)(260D)), Lit(ref _sh[296], _ln[296], ((V)(0D)), ((V)(0.08)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc2140[416], ((V)(300D)), Lit(ref _sh[295], _ln[295], ((V)(0D)), ((V)((-0.8))), ((V)(0.2)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc2140[417], ((V)(300D)));
return InvokeC(t_2137, "back", ref _mc2140[418], ((V)(300D)));
return default;
}, 3, "shoot", false)).Put("spinball", Fn((V _self2142, int _argc2143, V t_2149, V X_2150, V rec_2151, V _a2148, V[] _rest2144) => {
MC[] _mc2154 = _mc;
IC[] _ic2153 = _ic;
V a_2152 = default;
if (_self2142.IsNullish) _self2142 = GlobalV;
a_2152 = GetC(t_2149, "t", ref _ic2153[363]);
Invoke(InvokeC(t_2149, "to", ref _mc2154[419], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-16D)))), Lit(ref _sh[300], _ln[300], ((V)(150D)), ((V)((-0.8))), ((V)(0.16)), ((V)(0.5)), ((V)(0.4)))), ((V)("io"))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[298], _ln[298], ((V)(2D)), ((V)(0.5))), Lit(ref _sh[299], _ln[299], ((V)((-2D))), ((V)((-0.5)))), ((V)("s")));
Call(push_46, V.Undef, rec_2151, ((V)("sp")), Arr(a_2152, GetC(t_2149, "t", ref _ic2153[364])));
InvokeC(t_2149, "to", ref _mc2154[420], ((V)(200D)), Lit(ref _sh[301], _ln[301], ((V)(0D)), ((V)(1D)), ((V)(0.8))), ((V)("o")));
return InvokeC(t_2149, "back", ref _mc2154[421], ((V)(360D)));
return default;
}, 3, "spinball", false)).V;
GF0_102 = Call(S0_39, V.Undef, Lit(ref _sh[302], _ln[302], ((V)((-0.2))), ((V)(0.8)), ((V)(26D)), ((V)(26D)), ((V)(0.2))), Call(both_15, V.Undef, ((V)(9D)), ((V)(4D))));
GFB_103 = NewObj(3).Put("line", Fn((V _self2155, int _argc2156, V t_2162, V _a2159, V _a2160, V _a2161, V[] _rest2157) => {
MC[] _mc2163 = _mc;
if (_self2155.IsNullish) _self2155 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2162, "to", ref _mc2163[422], ((V)(400D)), Lit(ref _sh[305], _ln[305], ((V)(0.1)), ((V)((-1.2))), ((V)((-0.3))), ((V)(0.9)), ((V)(0.9)), ((V)(1D))), ((V)("io"))), "wait", ref _mc2163[423], ((V)(700D))), "to", ref _mc2163[424], ((V)(300D)), Lit(ref _sh[304], _ln[304], ((V)(0.2))), ((V)("io"))), "wait", ref _mc2163[425], ((V)(300D))), "to", ref _mc2163[426], ((V)(300D)), Lit(ref _sh[303], _ln[303], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.2))), ((V)(0D))), ((V)("io")));
return InvokeC(t_2162, "back", ref _mc2163[427], ((V)(200D)));
return default;
}, 1, "line", false)).Put("waggle", Fn((V _self2164, int _argc2165, V t_2171, V _a2168, V _a2169, V _a2170, V[] _rest2166) => {
MC[] _mc2174 = _mc;
IC[] _ic2173 = _ic;
V B_2172 = default;
if (_self2164.IsNullish) _self2164 = GlobalV;
B_2172 = GetC(t_2171, "B", ref _ic2173[365]);
Invoke(t_2171, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[306], _ln[306], ((V)((ToNum(GetC(B_2172, "hLx", ref _ic2173[366])) - 1.6))), ((V)((ToNum(GetC(B_2172, "hRx", ref _ic2173[367])) - 1.6))), ((V)(1D))), Lit(ref _sh[307], _ln[307], Add(GetC(B_2172, "hLx", ref _ic2173[368]), ((V)(1.2))), Add(GetC(B_2172, "hRx", ref _ic2173[369]), ((V)(1.2))), ((V)((-1D)))), ((V)("io")));
return InvokeC(t_2171, "back", ref _mc2174[428], ((V)(200D)));
return default;
}, 1, "waggle", false)).Put("putt", Fn((V _self2175, int _argc2176, V t_2182, V X_2183, V rec_2184, V _a2181, V[] _rest2177) => {
MC[] _mc2187 = _mc;
IC[] _ic2186 = _ic;
V B_2185 = default;
if (_self2175.IsNullish) _self2175 = GlobalV;
B_2185 = GetC(t_2182, "B", ref _ic2186[370]);
InvokeC(InvokeC(t_2182, "to", ref _mc2187[429], ((V)(500D)), Lit(ref _sh[309], _ln[309], Add(GetC(B_2185, "hLx", ref _ic2186[373]), ((V)(3D))), Add(GetC(B_2185, "hRx", ref _ic2186[374]), ((V)(3D))), ((V)((-2D))), ((V)(0.4))), ((V)("io"))), "to", ref _mc2187[430], ((V)(200D)), Lit(ref _sh[308], _ln[308], ((V)((ToNum(GetC(B_2185, "hLx", ref _ic2186[371])) - 3.4))), ((V)((ToNum(GetC(B_2185, "hRx", ref _ic2186[372])) - 3.4))), ((V)(2D))), ((V)("o")));
Call(push_46, V.Undef, rec_2184, ((V)("pt")), ((V)((ToNum(GetC(t_2182, "t", ref _ic2186[375])) - 120D))));
InvokeC(InvokeC(t_2182, "to", ref _mc2187[431], ((V)(500D)), Lit(ref _sh[310], _ln[310], ((V)(0.9)), ((V)(0.8)), ((V)(0.8)), ((V)(0.6)), ((V)(0D)), ((V)(0.4))), ((V)("io"))), "wait", ref _mc2187[432], ((V)(700D)));
return InvokeC(t_2182, "back", ref _mc2187[433], ((V)(360D)));
return default;
}, 3, "putt", false)).V;
DMU_105 = Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)((-3D))), ((V)((-6D)))), Lit(ref _sh[311], _ln[311], ((V)(15D)), ((V)(158D)), ((V)(158D)), ((V)((-0.04))), ((V)(1.4)), ((V)(1.4)), ((V)(0.06)), ((V)((-0.2))), ((V)(0D))));
DMB_106 = NewObj(5).Put("climb", Fn((V _self2188, int _argc2189, V t_2195, V _a2192, V _a2193, V _a2194, V[] _rest2190) => {
MC[] _mc2199 = _mc;
if (_self2188.IsNullish) _self2188 = GlobalV;
{
double i_2196 = 0;
i_2196 = 0D;
while (true) {
if (!((i_2196 < 4D))) break;
double s_2198 = 0;
s_2198 = (NumTruthy((i_2196 % 2D)) ? (-1D) : 1D);
InvokeC(t_2195, "to", ref _mc2199[434], ((V)(300D)), Lit(ref _sh[312], _ln[312], ((V)(((s_2198 > 0D) ? 165D : 120D))), ((V)(((s_2198 > 0D) ? 120D : 165D))), ((V)(((s_2198 > 0D) ? 2.6 : 0.6))), ((V)(((s_2198 > 0D) ? 0.6 : 2.6))), ((V)((3.75 * (i_2196 + 1D)))), ((V)((s_2198 * 3D))), ((V)(0.1)), ((V)((-0.4))), ((V)(0.3))), ((V)("io")));
i_2196++;
}
}
InvokeC(t_2195, "to", ref _mc2199[435], ((V)(240D)), Call(o_21, V.Undef, DMU_105, Lit(ref _sh[313], _ln[313], ((V)(0D)))), ((V)("io")));
return t_2195;
return default;
}, 1, "climb", false)).Put("hang", Fn((V _self2200, int _argc2201, V t_2207, V _a2204, V _a2205, V _a2206, V[] _rest2202) => {
MC[] _mc2208 = _mc;
if (_self2200.IsNullish) _self2200 = GlobalV;
InvokeC(Invoke(t_2207, "osc", ((V)(2000D)), ((V)(4D)), Lit(ref _sh[314], _ln[314], ((V)(3D)), ((V)(0.4)), ((V)(3D))), Lit(ref _sh[315], _ln[315], ((V)(0.4)), ((V)(3D)), ((V)((-3D)))), ((V)("s"))), "to", ref _mc2208[436], ((V)(240D)), DMU_105, ((V)("io")));
return t_2207;
return default;
}, 1, "hang", false)).Put("topwave", Fn((V _self2209, int _argc2210, V t_2216, V X_2217, V _a2214, V _a2215, V[] _rest2211) => {
MC[] _mc2219 = _mc;
IC[] _ic2218 = _ic;
if (_self2209.IsNullish) _self2209 = GlobalV;
InvokeC(Invoke(InvokeC(t_2216, "to", ref _mc2219[437], ((V)(300D)), Call(o_21, V.Undef, Lit(ref _sh[319], _ln[319], ((V)(150D)), ((V)((-2D))), ((V)(1D)), ((V)(1D)), ((V)(0.4))), GetC(X_2217, "cheer", ref _ic2218[376])), ((V)("o"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[317], _ln[317], ((V)(120D))), Lit(ref _sh[318], _ln[318], ((V)(165D))), ((V)("io"))), "to", ref _mc2219[438], ((V)(300D)), Call(o_21, V.Undef, DMU_105, Lit(ref _sh[316], _ln[316], ((V)(0.3)), ((V)(0.7)), ((V)(0D)))), ((V)("io")));
return t_2216;
return default;
}, 2, "topwave", false)).Put("peek", Fn((V _self2220, int _argc2221, V t_2227, V _a2224, V _a2225, V _a2226, V[] _rest2222) => {
MC[] _mc2228 = _mc;
if (_self2220.IsNullish) _self2220 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2227, "to", ref _mc2228[439], ((V)(400D)), Lit(ref _sh[322], _ln[322], ((V)((-0.9))), ((V)(0.9)), ((V)((-0.2))), ((V)((-6D)))), ((V)("io"))), "wait", ref _mc2228[440], ((V)(600D))), "to", ref _mc2228[441], ((V)(400D)), Lit(ref _sh[321], _ln[321], ((V)(0.9)), ((V)(6D))), ((V)("io"))), "wait", ref _mc2228[442], ((V)(500D))), "to", ref _mc2228[443], ((V)(300D)), Call(o_21, V.Undef, DMU_105, Lit(ref _sh[320], _ln[320], ((V)(0D)), ((V)(0D)))), ((V)("io")));
return t_2227;
return default;
}, 1, "peek", false)).Put("down", Fn((V _self2229, int _argc2230, V t_2236, V _a2233, V _a2234, V _a2235, V[] _rest2231) => {
MC[] _mc2240 = _mc;
if (_self2229.IsNullish) _self2229 = GlobalV;
{
double i_2237 = 0;
i_2237 = 3D;
while (true) {
if (!((i_2237 >= 0D))) break;
double s_2239 = 0;
s_2239 = (NumTruthy((i_2237 % 2D)) ? (-1D) : 1D);
InvokeC(t_2236, "to", ref _mc2240[444], ((V)(260D)), Lit(ref _sh[323], _ln[323], ((V)(((s_2239 > 0D) ? 160D : 110D))), ((V)(((s_2239 > 0D) ? 110D : 160D))), ((V)((3.75 * i_2237))), ((V)(((s_2239 > 0D) ? 2D : 0D))), ((V)(((s_2239 > 0D) ? 0D : 2D))), ((V)((s_2239 * 3D)))), ((V)("io")));
i_2237--;
}
}
InvokeC(t_2236, "to", ref _mc2240[445], ((V)(200D)), Lit(ref _sh[324], _ln[324], ((V)(0.1))), ((V)("i")));
return InvokeC(t_2236, "back", ref _mc2240[446], ((V)(320D)));
return default;
}, 1, "down", false)).V;
AGB_107 = NewObj(4).Put("hurdle", Fn((V _self2241, int _argc2242, V t_2248, V _a2245, V _a2246, V _a2247, V[] _rest2243) => {
MC[] _mc2251 = _mc;
if (_self2241.IsNullish) _self2241 = GlobalV;
{
double i_2249 = 0;
i_2249 = 0D;
while (true) {
if (!((i_2249 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_2248, "to", ref _mc2251[447], ((V)(120D)), Lit(ref _sh[327], _ln[327], ((V)(0.12)), ((V)((-0.6))), ((V)((-0.04)))), ((V)("i"))), "to", ref _mc2251[448], ((V)(240D)), Lit(ref _sh[326], _ln[326], ((V)((-0.08))), ((V)(9D)), ((V)(3D)), ((V)(3D)), ((V)(120D)), ((V)(60D)), ((V)(1D))), ((V)("o"))), "to", ref _mc2251[449], ((V)(220D)), Lit(ref _sh[325], _ln[325], ((V)(0D)), ((V)(0.06)), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(40D)), ((V)(0.4))), ((V)("i")));
i_2249++;
}
}
InvokeC(t_2248, "fx", ref _mc2251[450], ((V)("dust")), ((V)("belly")), ((V)(3D)));
return InvokeC(t_2248, "back", ref _mc2251[451], ((V)(260D)));
return default;
}, 1, "hurdle", false)).Put("weave", Fn((V _self2252, int _argc2253, V t_2259, V _a2256, V _a2257, V _a2258, V[] _rest2254) => {
MC[] _mc2260 = _mc;
if (_self2252.IsNullish) _self2252 = GlobalV;
Invoke(t_2259, "osc", ((V)(1800D)), ((V)(4D)), Lit(ref _sh[328], _ln[328], ((V)(3D)), ((V)(7D)), ((V)(1D)), ((V)(1.6))), Lit(ref _sh[329], _ln[329], ((V)((-3D))), ((V)((-7D))), ((V)((-1D))), ((V)(1.6))), ((V)("s")));
return InvokeC(t_2259, "back", ref _mc2260[452], ((V)(300D)));
return default;
}, 1, "weave", false)).Put("tire", Fn((V _self2261, int _argc2262, V t_2268, V X_2269, V _a2266, V _a2267, V[] _rest2263) => {
MC[] _mc2272 = _mc;
IC[] _ic2270 = _ic;
if (_self2261.IsNullish) _self2261 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_2268, "to", ref _mc2272[453], ((V)(260D)), Lit(ref _sh[333], _ln[333], ((V)(0.16)), ((V)((-1.4))), ((V)(10D)), ((V)(10D)), ((V)((-0.1)))), ((V)("io"))), "to", ref _mc2272[454], ((V)(300D)), Call(o_21, V.Undef, Lit(ref _sh[332], _ln[332], ((V)((-0.12))), ((V)(13D)), ((V)(160D)), ((V)(160D)), ((V)((-6D))), ((V)((-6D))), ((V)(3D)), ((V)(3D)), ((V)(0.5)), ((V)(0.5)), ((V)(1D))), (GetC(X_2269, "tk", ref _ic2270[377]) is var _t2271 && Truthy(_t2271) ? _t2271 : NewObj(0).V)), ((V)("o"))), "to", ref _mc2272[455], ((V)(300D)), Lit(ref _sh[331], _ln[331], ((V)(0D)), ((V)(0.14)), ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "fx", ref _mc2272[456], ((V)("dust")), ((V)("belly")), ((V)(4D))), "to", ref _mc2272[457], ((V)(200D)), Lit(ref _sh[330], _ln[330], ((V)(0D))), ((V)("o")));
return InvokeC(t_2268, "back", ref _mc2272[458], ((V)(300D)));
return default;
}, 2, "tire", false)).Put("ramp", Fn((V _self2273, int _argc2274, V t_2280, V _a2277, V _a2278, V _a2279, V[] _rest2275) => {
MC[] _mc2281 = _mc;
if (_self2273.IsNullish) _self2273 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2280, "to", ref _mc2281[459], ((V)(700D)), Lit(ref _sh[337], _ln[337], ((V)(10D)), ((V)(0.1)), ((V)(1D)), ((V)(1.6)), ((V)(70D)), ((V)(70D))), ((V)("io"))), "to", ref _mc2281[460], ((V)(200D)), Lit(ref _sh[336], _ln[336], ((V)((-0.1)))), ((V)("io"))), "to", ref _mc2281[461], ((V)(500D)), Lit(ref _sh[335], _ln[335], ((V)(0D)), ((V)((-0.2))), ((V)(0.6)), ((V)(0.06)), ((V)(0.5)), ((V)(0.6))), ((V)("i"))), "to", ref _mc2281[462], ((V)(200D)), Lit(ref _sh[334], _ln[334], ((V)(0D)), ((V)(0D))), ((V)("o")));
return InvokeC(t_2280, "back", ref _mc2281[463], ((V)(300D)));
return default;
}, 1, "ramp", false)).V;
tossB_108 = Fn((V _arrowThis2289, int _argc2282, V kind_2288, V _a2285, V _a2286, V _a2287, V[] _rest2283) => {
return Fn((V _self2290, int _argc2291, V t_2297, V X_2298, V rec_2299, V _a2296, V[] _rest2292) => {
MC[] _mc2301 = _mc;
IC[] _ic2302 = _ic;
V bo_2300 = default;
if (_self2290.IsNullish) _self2290 = GlobalV;
bo_2300 = (SEqS(kind_2288, "bocce") ? V.True : V.False);
InvokeC(InvokeC(t_2297, "to", ref _mc2301[464], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(4D))), Lit(ref _sh[339], _ln[339], ((V)((Truthy(bo_2300) ? (-8D) : 6D))), ((V)((-0.5))), ((V)(0.8)), ((V)((Truthy(bo_2300) ? 0.6 : (-0.1)))), ((V)(0.3)), ((V)((Truthy(bo_2300) ? 0.1 : 0.04))))), ((V)("io"))), "to", ref _mc2301[465], ((V)((SEqS(kind_2288, "shoe") ? 200D : 240D))), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-4D)))), Lit(ref _sh[338], _ln[338], ((V)((Truthy(bo_2300) ? 60D : (SEqS(kind_2288, "shoe") ? 120D : 100D)))), ((V)(0.8)), ((V)(2D)), ((V)((-0.03))), ((V)(0D)), ((V)(0.3)))), ((V)("o")));
Call(push_46, V.Undef, rec_2299, ((V)("ts")), GetC(t_2297, "t", ref _ic2302[378]));
InvokeC(InvokeC(InvokeC(t_2297, "to", ref _mc2301[466], ((V)(300D)), Lit(ref _sh[341], _ln[341], ((V)(0D)), ((V)(0.4))), ((V)("io"))), "to", ref _mc2301[467], ((V)(400D)), Lit(ref _sh[340], _ln[340], ((V)(0.9)), ((V)((Truthy(bo_2300) ? 0.7 : 0.3))), ((V)(0.6)), ((V)(0.2))), ((V)("io"))), "wait", ref _mc2301[468], ((V)(500D)));
return InvokeC(t_2297, "back", ref _mc2301[469], ((V)(360D)));
return default;
}, 3, "", false);
}, 1, "", true);
aimB_109 = Fn((V _arrowThis2310, int _argc2303, V t_2309, V _a2306, V _a2307, V _a2308, V[] _rest2304) => {
MC[] _mc2313 = _mc;
IC[] _ic2312 = _ic;
V B_2311 = default;
B_2311 = GetC(t_2309, "B", ref _ic2312[379]);
InvokeC(Invoke(InvokeC(t_2309, "to", ref _mc2313[470], ((V)(300D)), Lit(ref _sh[345], _ln[345], ((V)(0.9)), ((V)(0.3)), ((V)(5D)), ((V)(0.8)), ((V)(0.3))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[343], _ln[343], Add(GetC(B_2311, "armR", ref _ic2312[380]), ((V)(18D)))), Lit(ref _sh[344], _ln[344], ((V)((ToNum(GetC(B_2311, "armR", ref _ic2312[381])) - 6D)))), ((V)("io"))), "to", ref _mc2313[471], ((V)(200D)), Lit(ref _sh[342], _ln[342], ((V)(0D)), ((V)(0D))));
return InvokeC(t_2309, "back", ref _mc2313[472], ((V)(300D)));
return default;
}, 1, "", true);
PG0_111 = Call(S0_39, V.Undef, Lit(ref _sh[346], _ln[346], ((V)(44D)), ((V)((-0.06))), ((V)(0.3))), Call(hand_14, V.Undef, ((V)(1D)), ((V)(0D)), ((V)((-4D)))));
PGB_112 = NewObj(3).Put("serve", Fn((V _self2314, int _argc2315, V t_2321, V X_2322, V rec_2323, V _a2320, V[] _rest2316) => {
MC[] _mc2324 = _mc;
IC[] _ic2325 = _ic;
if (_self2314.IsNullish) _self2314 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2321, "to", ref _mc2324[473], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)((-12D)))), Lit(ref _sh[350], _ln[350], ((V)(70D)), ((V)((-0.6))))), ((V)("io"))), "to", ref _mc2324[474], ((V)(300D)), Lit(ref _sh[349], _ln[349], ((V)((-18D))), ((V)(110D)), ((V)((-0.9)))), ((V)("o"))), "to", ref _mc2324[475], ((V)(200D)), Lit(ref _sh[348], _ln[348], ((V)(120D)), ((V)((-8D)))), ((V)("io"))), "to", ref _mc2324[476], ((V)(110D)), Lit(ref _sh[347], _ln[347], ((V)(40D)), ((V)((-2D))), ((V)(0.6))), ((V)("o")));
Call(push_46, V.Undef, rec_2323, ((V)("h")), GetC(t_2321, "t", ref _ic2325[382]));
return InvokeC(t_2321, "back", ref _mc2324[477], ((V)(300D)));
return default;
}, 3, "serve", false)).Put("rally", Fn((V _self2326, int _argc2327, V t_2333, V X_2334, V rec_2335, V _a2332, V[] _rest2328) => {
MC[] _mc2339 = _mc;
IC[] _ic2340 = _ic;
if (_self2326.IsNullish) _self2326 = GlobalV;
{
double i_2336 = 0;
i_2336 = 0D;
while (true) {
if (!((i_2336 < 6D))) break;
V fh_2338 = default;
fh_2338 = (((i_2336 % 2D) == 0D) ? V.True : V.False);
InvokeC(InvokeC(t_2333, "wait", ref _mc2339[478], ((V)(160D))), "to", ref _mc2339[479], ((V)(140D)), (Truthy(fh_2338) ? Lit(ref _sh[351], _ln[351], ((V)(70D)), ((V)((-4D))), ((V)(0.6)), ((V)(0.8))) : Lit(ref _sh[352], _ln[352], ((V)(30D)), ((V)(6D)), ((V)((-0.4))), ((V)((-0.8))))), ((V)("o")));
Call(push_46, V.Undef, rec_2335, ((V)("h")), GetC(t_2333, "t", ref _ic2340[383]));
i_2336++;
}
}
return InvokeC(t_2333, "back", ref _mc2339[480], ((V)(300D)));
return default;
}, 3, "rally", false)).Put("smash", Fn((V _self2341, int _argc2342, V t_2348, V X_2349, V rec_2350, V _a2347, V[] _rest2343) => {
MC[] _mc2351 = _mc;
IC[] _ic2352 = _ic;
if (_self2341.IsNullish) _self2341 = GlobalV;
InvokeC(InvokeC(t_2348, "to", ref _mc2351[481], ((V)(220D)), Lit(ref _sh[354], _ln[354], ((V)(160D)), ((V)((-10D))), ((V)(4D)), ((V)((-0.06))), ((V)(0.4)), ((V)(0.5))), ((V)("o"))), "to", ref _mc2351[482], ((V)(100D)), Lit(ref _sh[353], _ln[353], ((V)(30D)), ((V)(2D)), ((V)(0D)), ((V)(0.06)), ((V)(1D))), ((V)("i")));
Call(push_46, V.Undef, rec_2350, ((V)("h")), GetC(t_2348, "t", ref _ic2352[384]));
InvokeC(InvokeC(t_2348, "fx", ref _mc2351[483], ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _mc2351[484], ((V)(300D)));
return InvokeC(t_2348, "back", ref _mc2351[485], ((V)(300D)));
return default;
}, 3, "smash", false)).V;
TTB_113 = NewObj(4).Put("punch", Fn((V _self2353, int _argc2354, V t_2360, V _a2357, V _a2358, V _a2359, V[] _rest2355) => {
MC[] _mc2361 = _mc;
if (_self2353.IsNullish) _self2353 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2360, "to", ref _mc2361[486], ((V)(160D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(6D)), ((V)((-10D)))), Lit(ref _sh[357], _ln[357], ((V)(90D)), ((V)((-0.4))), ((V)((-0.15))))), ((V)("io"))), "to", ref _mc2361[487], ((V)(140D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-14D)))), Lit(ref _sh[356], _ln[356], ((V)(160D)), ((V)(0.8)), ((V)(0.15)), ((V)((-0.04))), ((V)(0.4)))), ((V)("o"))), "fx", ref _mc2361[488], ((V)("spark")), ((V)("pawR")), ((V)(2D))), "to", ref _mc2361[489], ((V)(300D)), Lit(ref _sh[355], _ln[355], ((V)(0D)), ((V)(0D)), ((V)(0.9)), ((V)((-0.6)))), ((V)("io")));
return InvokeC(t_2360, "back", ref _mc2361[490], ((V)(300D)));
return default;
}, 1, "punch", false)).Put("duck", Fn((V _self2362, int _argc2363, V t_2369, V _a2366, V _a2367, V _a2368, V[] _rest2364) => {
MC[] _mc2370 = _mc;
if (_self2362.IsNullish) _self2362 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2369, "to", ref _mc2370[491], ((V)(200D)), Lit(ref _sh[359], _ln[359], ((V)(0.2)), ((V)((-2.4))), ((V)(1D)), ((V)(0.8)), ((V)(100D)), ((V)(100D)), ((V)((-4D))), ((V)((-4D)))), ((V)("o"))), "wait", ref _mc2370[492], ((V)(400D))), "to", ref _mc2370[493], ((V)(260D)), Lit(ref _sh[358], _ln[358], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.8))), ((V)("o"))), "fx", ref _mc2370[494], ((V)("gust")), ((V)("head")), ((V)(1D)));
return InvokeC(t_2369, "back", ref _mc2370[495], ((V)(300D)));
return default;
}, 1, "duck", false)).Put("track", Fn((V _self2371, int _argc2372, V t_2378, V _a2375, V _a2376, V _a2377, V[] _rest2373) => {
MC[] _mc2379 = _mc;
if (_self2371.IsNullish) _self2371 = GlobalV;
Invoke(t_2378, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[360], _ln[360], ((V)(0.9)), ((V)(0.2)), ((V)((-0.5)))), Lit(ref _sh[361], _ln[361], ((V)((-0.9))), ((V)((-0.2))), ((V)((-0.3)))), ((V)("s")));
return InvokeC(t_2378, "back", ref _mc2379[496], ((V)(300D)));
return default;
}, 1, "track", false)).Put("double", Fn((V _self2380, int _argc2381, V t_2387, V _a2384, V _a2385, V _a2386, V[] _rest2382) => {
MC[] _mc2388 = _mc;
if (_self2380.IsNullish) _self2380 = GlobalV;
InvokeC(TTB_113, "punch", ref _mc2388[497], t_2387);
InvokeC(InvokeC(t_2387, "to", ref _mc2388[498], ((V)(140D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)((-1D))), ((V)((-6D))), ((V)((-14D)))), Lit(ref _sh[362], _ln[362], ((V)(160D)), ((V)((-0.8))), ((V)((-0.04))))), ((V)("o"))), "fx", ref _mc2388[499], ((V)("spark")), ((V)("pawL")), ((V)(2D)));
return InvokeC(t_2387, "back", ref _mc2388[500], ((V)(300D)));
return default;
}, 1, "double", false)).V;
HSB_114 = NewObj(5).Put("toss", Fn((V _self2389, int _argc2390, V t_2396, V X_2397, V rec_2398, V _a2395, V[] _rest2391) => {
MC[] _mc2399 = _mc;
IC[] _ic2400 = _ic;
if (_self2389.IsNullish) _self2389 = GlobalV;
InvokeC(InvokeC(t_2396, "to", ref _mc2399[501], ((V)(300D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)(6D))), Lit(ref _sh[364], _ln[364], ((V)(10D)), ((V)((-0.4))), ((V)(0.8)), ((V)(0.8)))), ((V)("io"))), "to", ref _mc2399[502], ((V)(200D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-2D)))), Lit(ref _sh[363], _ln[363], ((V)(70D)), ((V)(0.4)))), ((V)("o")));
Call(push_46, V.Undef, rec_2398, ((V)("ts")), GetC(t_2396, "t", ref _ic2400[385]));
InvokeC(t_2396, "to", ref _mc2399[503], ((V)(500D)), Lit(ref _sh[365], _ln[365], ((V)(0.9)), ((V)(0.9))), ((V)("io")));
return InvokeC(t_2396, "back", ref _mc2399[504], ((V)(300D)));
return default;
}, 3, "toss", false)).Put("hops", Fn((V _self2401, int _argc2402, V t_2408, V _a2405, V _a2406, V _a2407, V[] _rest2403) => {
MC[] _mc2413 = _mc;
if (_self2401.IsNullish) _self2401 = GlobalV;
{
double i_2409 = 0;
i_2409 = 0D;
while (true) {
if (!((i_2409 < 6D))) break;
V one_2411 = default;
double s_2412 = 0;
one_2411 = (((i_2409 % 3D) != 2D) ? V.True : V.False);
s_2412 = (NumTruthy((i_2409 % 2D)) ? 1D : (-1D));
InvokeC(InvokeC(InvokeC(t_2408, "to", ref _mc2413[505], ((V)(110D)), Lit(ref _sh[368], _ln[368], ((V)(0.1)), ((V)((-0.5)))), ((V)("i"))), "to", ref _mc2413[506], ((V)(200D)), Lit(ref _sh[367], _ln[367], ((V)((-0.06))), ((V)(6D)), ((V)((Truthy(one_2411) ? 3D : 0D))), ((V)(0D)), ((V)(90D)), ((V)(90D)), ((V)(((i_2409 + 1D) * 0.8))), ((V)((Truthy(one_2411) ? (s_2412 * 2D) : 0D)))), ((V)("o"))), "to", ref _mc2413[507], ((V)(180D)), Lit(ref _sh[366], _ln[366], ((V)(0D)), ((V)(0.05))), ((V)("i")));
i_2409++;
}
}
InvokeC(t_2408, "to", ref _mc2413[508], ((V)(200D)), Lit(ref _sh[369], _ln[369], ((V)(0D)), ((V)(0D))));
return t_2408;
return default;
}, 1, "hops", false)).Put("twirl", Fn((V _self2414, int _argc2415, V t_2421, V _a2418, V _a2419, V _a2420, V[] _rest2416) => {
MC[] _mc2422 = _mc;
if (_self2414.IsNullish) _self2414 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2421, "to", ref _mc2422[509], ((V)(160D)), Lit(ref _sh[373], _ln[373], ((V)(0.1))), ((V)("i"))), "to", ref _mc2422[510], ((V)(600D)), Lit(ref _sh[372], _ln[372], ((V)(360D)), ((V)(5D)), ((V)((-0.05))), ((V)(1D))), ((V)("io"))), "to", ref _mc2422[511], ((V)(10D)), Lit(ref _sh[371], _ln[371], ((V)(0D)))), "to", ref _mc2422[512], ((V)(200D)), Lit(ref _sh[370], _ln[370], ((V)(0D)), ((V)(0.05))), ((V)("i")));
return t_2421;
return default;
}, 1, "twirl", false)).Put("hopback", Fn((V _self2423, int _argc2424, V t_2430, V _a2427, V _a2428, V _a2429, V[] _rest2425) => {
MC[] _mc2433 = _mc;
if (_self2423.IsNullish) _self2423 = GlobalV;
{
double i_2431 = 0;
i_2431 = 5D;
while (true) {
if (!((i_2431 >= 0D))) break;
InvokeC(InvokeC(InvokeC(t_2430, "to", ref _mc2433[513], ((V)(110D)), Lit(ref _sh[376], _ln[376], ((V)(0.1))), ((V)("i"))), "to", ref _mc2433[514], ((V)(200D)), Lit(ref _sh[375], _ln[375], ((V)((-0.06))), ((V)(6D)), ((V)(3D)), ((V)(90D)), ((V)(90D)), ((V)((i_2431 * 0.8)))), ((V)("o"))), "to", ref _mc2433[515], ((V)(180D)), Lit(ref _sh[374], _ln[374], ((V)(0D)), ((V)(0.05))), ((V)("i")));
i_2431--;
}
}
return InvokeC(t_2430, "back", ref _mc2433[516], ((V)(300D)));
return default;
}, 1, "hopback", false)).Put("pick", Fn((V _self2434, int _argc2435, V t_2441, V X_2442, V rec_2443, V _a2440, V[] _rest2436) => {
MC[] _mc2444 = _mc;
IC[] _ic2445 = _ic;
if (_self2434.IsNullish) _self2434 = GlobalV;
InvokeC(t_2441, "to", ref _mc2444[517], ((V)(380D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-2D))), ((V)(10D))), Lit(ref _sh[377], _ln[377], ((V)((-0.4))), ((V)(1D)), ((V)(0.1)), ((V)(12D)))), ((V)("io")));
Call(push_46, V.Undef, rec_2443, ((V)("pk")), GetC(t_2441, "t", ref _ic2445[386]));
InvokeC(t_2441, "wait", ref _mc2444[518], ((V)(200D)));
return InvokeC(t_2441, "back", ref _mc2444[519], ((V)(400D)));
return default;
}, 3, "pick", false)).V;
TU0_116 = Call(S0_39, V.Undef, Lit(ref _sh[378], _ln[378], ((V)(0.16)), ((V)((-2.4))), ((V)((-0.22))), ((V)(0.8)), ((V)(60D)), ((V)(60D))), Call(both_15, V.Undef, ((V)((-4D))), ((V)(6D))));
TUB_117 = NewObj(3).Put("crawl", Fn((V _self2446, int _argc2447, V t_2453, V _a2450, V _a2451, V _a2452, V[] _rest2448) => {
MC[] _mc2457 = _mc;
if (_self2446.IsNullish) _self2446 = GlobalV;
{
double i_2454 = 0;
i_2454 = 0D;
while (true) {
if (!((i_2454 < 6D))) break;
double s_2456 = 0;
s_2456 = (NumTruthy((i_2454 % 2D)) ? (-1D) : 1D);
InvokeC(t_2453, "to", ref _mc2457[520], ((V)(220D)), Lit(ref _sh[379], _ln[379], ((V)(((s_2456 > 0D) ? 82D : 46D))), ((V)(((s_2456 > 0D) ? 46D : 82D))), ((V)(((s_2456 > 0D) ? 0D : 1.6))), ((V)(((s_2456 > 0D) ? 1.6 : 0D))), ((V)((s_2456 * 3D))), ((V)((s_2456 * 0.5)))), ((V)("io")));
i_2454++;
}
}
return InvokeC(t_2453, "back", ref _mc2457[521], ((V)(260D)));
return default;
}, 1, "crawl", false)).Put("peek", Fn((V _self2458, int _argc2459, V t_2465, V _a2462, V _a2463, V _a2464, V[] _rest2460) => {
MC[] _mc2466 = _mc;
if (_self2458.IsNullish) _self2458 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(t_2465, "to", ref _mc2466[522], ((V)(300D)), Lit(ref _sh[381], _ln[381], ((V)(0.12)), ((V)((-0.2))), ((V)(0.06)), ((V)(0.6)), ((V)((-0.8)))), ((V)("io"))), "wait", ref _mc2466[523], ((V)(400D))), "to", ref _mc2466[524], ((V)(400D)), Lit(ref _sh[380], _ln[380], ((V)(0.8))), ((V)("io"))), "wait", ref _mc2466[525], ((V)(300D)));
return InvokeC(t_2465, "back", ref _mc2466[526], ((V)(300D)));
return default;
}, 1, "peek", false)).Put("pop", Fn((V _self2467, int _argc2468, V t_2474, V X_2475, V _a2472, V _a2473, V[] _rest2469) => {
MC[] _mc2476 = _mc;
if (_self2467.IsNullish) _self2467 = GlobalV;
InvokeC(t_2474, "to", ref _mc2476[527], ((V)(200D)), Lit(ref _sh[382], _ln[382], ((V)(0.2)), ((V)((-3D)))), ((V)("i")));
Call(cheer_47, V.Undef, t_2474, X_2475, Lit(ref _sh[383], _ln[383], ((V)(0.06)), ((V)(0D))));
return t_2474;
return default;
}, 2, "pop", false)).V;
FRB_118 = NewObj(2).Put("throw", Fn((V _self2477, int _argc2478, V t_2484, V X_2485, V rec_2486, V _a2483, V[] _rest2479) => {
MC[] _mc2487 = _mc;
IC[] _ic2488 = _ic;
if (_self2477.IsNullish) _self2477 = GlobalV;
InvokeC(InvokeC(t_2484, "to", ref _mc2487[528], ((V)(320D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(0D))), Lit(ref _sh[385], _ln[385], ((V)(30D)), ((V)((-0.2))), ((V)((-0.4))), ((V)(0.6)))), ((V)("io"))), "to", ref _mc2487[529], ((V)(160D)), Call(o_21, V.Undef, Call(hand_14, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-4D)))), Lit(ref _sh[384], _ln[384], ((V)(96D)), ((V)(0.2)), ((V)(0.8)), ((V)(0.3)))), ((V)("o")));
Call(push_46, V.Undef, rec_2486, ((V)("th")), GetC(t_2484, "t", ref _ic2488[387]));
InvokeC(InvokeC(t_2484, "to", ref _mc2487[530], ((V)(400D)), Lit(ref _sh[387], _ln[387], ((V)(0D)), ((V)(0.2)), ((V)(0.9)), ((V)((-0.3)))), ((V)("io"))), "to", ref _mc2487[531], ((V)(600D)), Lit(ref _sh[386], _ln[386], ((V)((-0.2))), ((V)((-0.6)))), ((V)("io")));
return t_2484;
return default;
}, 3, "throw", false)).Put("catch", Fn((V _self2489, int _argc2490, V t_2496, V X_2497, V rec_2498, V _a2495, V[] _rest2491) => {
MC[] _mc2499 = _mc;
IC[] _ic2500 = _ic;
if (_self2489.IsNullish) _self2489 = GlobalV;
InvokeC(InvokeC(t_2496, "to", ref _mc2499[532], ((V)(200D)), Lit(ref _sh[389], _ln[389], ((V)(0.12)), ((V)((-1D)))), ((V)("i"))), "to", ref _mc2499[533], ((V)(240D)), Call(o_21, V.Undef, Call(both_15, V.Undef, ((V)(6D)), ((V)((-14D)))), Lit(ref _sh[388], _ln[388], ((V)(160D)), ((V)(160D)), ((V)(10D)), ((V)((-0.08))), ((V)(0.6)), ((V)(0.5)))), ((V)("o")));
Call(push_46, V.Undef, rec_2498, ((V)("ca")), GetC(t_2496, "t", ref _ic2500[388]));
InvokeC(InvokeC(t_2496, "to", ref _mc2499[534], ((V)(260D)), Lit(ref _sh[391], _ln[391], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "to", ref _mc2499[535], ((V)(200D)), Call(o_21, V.Undef, Lit(ref _sh[390], _ln[390], ((V)(0D)), ((V)(0.6)), ((V)(1D)), ((V)(1D))), GetC(X_2497, "cheer", ref _ic2500[389])), ((V)("o")));
return InvokeC(t_2496, "back", ref _mc2499[536], ((V)(360D)));
return default;
}, 3, "catch", false)).V;
CX_120 = NewObj(0).V;
Call(cBuild_121, V.Undef, V.Null, NewObj(0).V);
Object_assign(H_9, Lit(ref _sh[392], _ln[392], cBuild_121, CX_120, ST0_38));
return default;
}, 1, "", false));
        }
    }
}
